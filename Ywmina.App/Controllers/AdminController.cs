using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.Enum;
using Ywmina.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Calendar.v3;
using Google.Apis.Services;
using Ywmina.Infrastructure.DTOS.ManageAgentDTO;
using Ywmina.Core.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Ywmina.Infrastructure.Entites;
using System.Text.Json;
using Newtonsoft.Json;
using RestSharp;
using System.Text;
using Microsoft.Identity.Client;
using System.Net.Http.Headers;
using Ywmina.Infrastructure.DTOS;
using Ywmina.Infrastructure.DTOS.ManageCompanyDTO;
using System.Net.Mail;
using System.Net;
using System.Security.Claims;
using Org.BouncyCastle.Utilities;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Ywmina.App.Controllers
{
    [Authorize(Roles = "Admin")]
    //  [Route("admin/agents")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IAgentService _agentService;
        private readonly IWebHostEnvironment _env;
        private readonly UserManager<AppUser> _userManager;
        private readonly ICompanyService _companyService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly SignInManager<AppUser> _signInManager;



        private readonly string AccountId = "LBuy0U6ARNadr-q7pFfEcQ";       // ضع الـ Account ID هنا
        private readonly string ClientId = "dK60nLLbS0mEH7bw_vlxbA";         // ضع الـ Client ID هنا
        private readonly string ClientSecret = "m2N7Uor7m87GbxL6QxcuWtZRVkBQFcJN"; // ضع الـ Client Secret هنا

        public AdminController(AppDbContext db, IAgentService agentService, IWebHostEnvironment env, UserManager<AppUser> userManager, ICompanyService companyService, IHttpContextAccessor httpContextAccessor, SignInManager<AppUser> signInManager)
        {
            _db = db;
            _agentService = agentService;
            _env = env;
            _userManager = userManager;
            _companyService = companyService;
            _httpContextAccessor = httpContextAccessor;
            _signInManager = signInManager;
        }


        public async Task<IActionResult> Index(string? search = null, int page = 1, int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var query = _db.CompanyRequests
                .Include(x => x.Company)
                .ThenInclude(x => x.AppUser)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(x =>
                    x.Code.ToLower().Contains(search) ||
                    x.Company.AppUser.FullName.ToLower().Contains(search) ||
                    x.Company.AppUser.Email.ToLower().Contains(search) ||
                    x.Title.ToLower().Contains(search));
            }

            var totalCount = await query.CountAsync();

            var pagedRequests = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new AllRequestDtos
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Company.AppUser.FullName,
                    Email = x.Company.AppUser.Email,
                    Title = x.Title,
                    NumAgents = x.TeamSize,
                    Languages = x.Languages,
                    Status = x.Status.ToString(),
                })
                .ToListAsync();


            var totalRequests = await _db.CompanyRequests.CountAsync();
            var completedRequests = await _db.CompanyRequests.CountAsync(x => x.Status == RequestStatus.Assigned); // تأكد من اسم الـ enum
            var totalCompanies = await _db.Companies.Where(x => x.Status == CompanyStatus.Approved).CountAsync();

            var totalAgents = await _db.AgentProfiles.Where(x => x.Status == AgentStatus.Active).CountAsync();

            var assignedAgents = await _db.CompanyAgents
                .Select(ca => ca.AgentId)
                .Distinct()
                .CountAsync();

            var AvailableAgents = totalAgents - assignedAgents;


            var earlyAccessSubscribers = await _db.Subscriptions
       .OrderByDescending(x => x.SubscribedAt)
       .ToListAsync();



            var today = DateTime.UtcNow;
            var lastWeek = today.AddDays(-7);
            var lastTwoWeeks = today.AddDays(-14);

            // الشركات اللي اتعملت هذا الأسبوع
            var thisWeekCompanies = _db.Companies.
                Include(x=>x.AppUser)
                .Where(c => c.AppUser.CreatedAt >= lastWeek)
                .Count();

            // الشركات اللي اتعملت الأسبوع اللي قبله
            var previousWeekCompanies = _db.Companies.
                 Include(x => x.AppUser)
                .Where(c => c.AppUser.CreatedAt >= lastTwoWeeks && c.AppUser.CreatedAt < lastWeek)
                .Count();

            ViewBag.CompaniesGrowth = previousWeekCompanies == 0
    ? 100
    : Math.Round(((double)(thisWeekCompanies - previousWeekCompanies) / previousWeekCompanies) * 100, 1);




            ViewBag.EarlyAccessSubscribers = earlyAccessSubscribers;

            ViewBag.TotalCount = totalCount;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRequests = totalRequests;
            ViewBag.CompletedRequests = completedRequests;
            ViewBag.TotalCompanies = totalCompanies;
            ViewBag.AssignedAgents = assignedAgents;
            ViewBag.AvailableAgents = AvailableAgents;
            ViewBag.SearchTerm = search;

            return View(pagedRequests);
        }

        private async Task<string> GetAccessTokenAsync()
        {
            using var http = new HttpClient();

            // Basic auth header
            var creds = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{ClientId}:{ClientSecret}"));
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", creds);

            // Zoom expects grant_type and account_id as query or form; we'll use query (as docs show)
            var tokenUrl = $"https://zoom.us/oauth/token?grant_type=account_credentials&account_id={AccountId}";

            var resp = await http.PostAsync(tokenUrl, null); // no body needed for this grant; header has Basic
            var content = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                // رجع رسالة واضحة للـ log أو للفرونت (مفيد للتصحيح)
                throw new Exception($"Error getting token: {resp.StatusCode} - {content}");
            }

            dynamic json = JsonConvert.DeserializeObject(content);
            return (string)json.access_token;
        }
        [HttpPost]
        public async Task<JsonResult> ScheduleInterview([FromBody] InterviewDTO model)
        {
            try
            {
                var start = model.InterviewDate.Date + model.InterviewTime;

                // 1) Get token
                var token = await GetAccessTokenAsync();

                // 2) Create meeting
                using var http = new HttpClient();
                http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var meetingBody = new
                {
                    topic = $"Interview with {model.AgentId}",
                    type = 2,
                    start_time = start.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ"),
                    duration = 30,
                    timezone = "Africa/Cairo",
                    settings = new
                    {
                        join_before_host = false,
                        waiting_room = true
                    }
                };

                var jsonBody = JsonConvert.SerializeObject(meetingBody);
                var httpContent = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                var createUrl = "https://api.zoom.us/v2/users/me/meetings";
                var createResp = await http.PostAsync(createUrl, httpContent);
                var createContent = await createResp.Content.ReadAsStringAsync();

                if (!createResp.IsSuccessStatusCode)
                {
                    return Json(new { success = false, message = $"Create meeting failed: {createResp.StatusCode} - {createContent}" });
                }

                dynamic meetingJson = JsonConvert.DeserializeObject(createContent);
                string joinUrl = meetingJson.join_url;
                string startUrl = meetingJson.start_url;

                var agentProfile = _db.AgentProfiles.FirstOrDefault(a => a.UserId == model.AgentId);

                if (agentProfile == null)
                {
                    agentProfile = new AgentProfile
                    {
                        UserId = model.AgentId,
                        MeetLink = joinUrl,
                        InterviewDate = start,
                        Status = AgentStatus.InterviewPending
                    };

                    _db.AgentProfiles.Add(agentProfile);
                }
                else
                {
                    agentProfile.MeetLink = joinUrl;
                    agentProfile.InterviewDate = start;
                    agentProfile.Status = AgentStatus.InterviewPending;
                    _db.AgentProfiles.Update(agentProfile);
                }

                await _db.SaveChangesAsync();

                // 3) Send email to user
                var user = await _db.Users.FindAsync(model.AgentId);
                if (user != null)
                {
                    await SendInterviewEmailAsync(user.Email, user.FullName, start, joinUrl);
                }

                return Json(new { success = true, meetingUrl = joinUrl, startUrl = startUrl });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private async Task SendInterviewEmailAsync(string toEmail, string userName, DateTime interviewTime, string meetingLink)
        {
            var smtpClient = new SmtpClient("smtp.office365.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("info@ywmina.com", "wrgfggrkjtbzqwvm"),
                EnableSsl = true,
            };

            var formattedDate = interviewTime.ToString("dddd, dd MMMM yyyy hh:mm tt");

            var mail = new MailMessage
            {
                From = new MailAddress("info@ywmina.com", "Ywmina Team"),
                Subject = "Your Interview Schedule",
                IsBodyHtml = true,
                Body = $@"
        <div style='font-family:Arial,sans-serif;background-color:#f9f9f9;padding:30px;'>
            <div style='max-width:600px;margin:auto;background:#fff;border-radius:10px;padding:25px;box-shadow:0 2px 8px rgba(0,0,0,0.1);'>
                <h2 style='color:#333;text-align:center;'>Interview Scheduled</h2>
                <p style='font-size:16px;color:#555;'>Hello <strong>{userName}</strong>,</p>
                <p style='font-size:16px;color:#555;'>
                    Your interview has been scheduled successfully.
                </p>
                <p style='font-size:16px;color:#555;'>
                    <strong>Date & Time:</strong> {formattedDate}<br/>
                    <strong>Meeting Link:</strong> <a href='{meetingLink}'>{meetingLink}</a>
                </p>

                <div style='text-align:center;margin-top:30px;'>
                    <a href='{meetingLink}' style='background-color:#5AE0C5;color:white;text-decoration:none;padding:12px 25px;border-radius:8px;font-size:16px;'>Join Meeting</a>
                </div>

                <p style='font-size:14px;color:#777;margin-top:30px;'>
                    Please make sure to join on time. If you have any issues, contact our support team.
                </p>

                <hr style='border:none;border-top:1px solid #eee;margin:30px 0;'/>

                <p style='font-size:12px;color:#aaa;text-align:center;'>
                    © {DateTime.Now.Year} Ywmina Support. All rights reserved.
                </p>
            </div>
        </div>"
            };

            mail.To.Add(toEmail);
            await Task.Run(() => smtpClient.SendMailAsync(mail));
        }


        [HttpGet]
        public IActionResult All() => Ok(_db.AgentProfiles.Include(a => a.AppUser).ToList());

     

        [HttpGet]
        public async Task<IActionResult> ManageAgent(string status = "all", int page = 1, int pageSize = 10)
        {
            var agents = await _agentService.GetAllAsync();

            // فلترة حسب الـ Status
            if (!string.IsNullOrEmpty(status) && status != "all")
            {
                agents = agents.Where(a => a.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            // حساب العدد الكلي
            var totalCount = agents.Count;

            // الباجينيشن
            var pagedAgents = agents
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalCount = totalCount;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Status = status;

            return View(pagedAgents);
        }

        [HttpGet]
        public async Task<IActionResult> AgentDetails(string id)
        {
            if (id == null)
                return NotFound("User Not Exist!");
            var data = await _agentService.GetAgentDetailsAsync(id);
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(string id, string actionType)
        {
            var agent = await _db.AgentProfiles.FindAsync(id);
            if (agent == null) return NotFound();

            if (actionType == "accept")
                agent.Status = AgentStatus.Active;
            else if (actionType == "reject")
                agent.Status = AgentStatus.Rejected;

            _db.AgentProfiles.Update(agent);
            await _db.SaveChangesAsync();

            return Redirect(Request.Headers["Referer"].ToString());
        }



        // Company

        [HttpGet]
        public async Task<IActionResult> ManageCompany(string status = "all", int page = 1, int pageSize = 10)
        {
            var comp = await _companyService.GetAllAsync();

            // فلترة حسب الـ Status
            if (!string.IsNullOrEmpty(status) && status != "all")
            {
                comp = comp.Where(a => a.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            // حساب العدد الكلي
            var totalCount = comp.Count;

            // الباجينيشن
            var pagedAgents = comp
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalCount = totalCount;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.Status = status;

            return View(pagedAgents);

        }


        [Authorize(Roles = "Admin,Company")]
        public async Task<IActionResult> GetDetails(string? id)
        {
            // لو المستخدم الحالي شركة، نجيب بياناته مباشرة
            var currentUserId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var targetUserId = id ?? currentUserId; // لو الادمن مرر id نستخدمه، غير كده نستخدم الحالي

            var company = await _db.Companies
                .Include(c => c.AppUser)
                .FirstOrDefaultAsync(c => c.UserId == targetUserId);

            if (company == null)
                return NotFound("الشركة غير موجودة.");

            var dto = new CompanyDetailsDto
            {
                UserId = company.UserId,
                FullName = company.AppUser.FullName,
                Email = company.AppUser.Email,
                ProfilePicture = company.AppUser.ProfilePictureUrl,
                Industry = company.Industry,
                City = company.City,
                Country = company.Country,
                About = company.About,
                //OwnerFullName = company.OwnerFullName,
                //OwnerPhone = company.OwnerPhone,
                CompanyLegalName = company.CompanyLegalName,
                StreetAddress = company.StreetAddress,
                PostalCode = company.PostalCode,
                LegalCity = company.LegalCity,
                LegalCountry = company.LegalCountry,
                LinkedInUrl = company.LinkedInUrl,
                WebsiteUrl = company.WebsiteUrl,
                VATNumber = company.VATNumber,
                Status = company.Status.ToString()
            };

            return View(dto);
        }


        [HttpPost]
        public async Task<IActionResult> UpdateStatusComp(string id, string actionType)
        {
            var comp = await _db.Companies.FindAsync(id);
            if (comp == null) return NotFound();

            if (actionType == "accept")
            {
                comp.Status = CompanyStatus.Approved;
            }
            else if (actionType == "reject")
            {
                comp.Status = CompanyStatus.Rejected;

                var user = comp.AppUser;
                if (user != null)
                {
                    // طريقة أكيدة لتسجيل الخروج
                    await _userManager.UpdateSecurityStampAsync(user);

                    // البحث عن الجلسات النشطة وتسجيل الخروج
                    var signInManager = HttpContext.RequestServices.GetService<SignInManager<AppUser>>();
                    await signInManager.SignOutAsync();
                }
            }

            _db.Companies.Update(comp);
            await _db.SaveChangesAsync();

            return RedirectToAction("ManageCompany");
        }
        // Contact Us

        public async Task<IActionResult> Inquiries(int page = 1, int pageSize = 10)
        {
            var inquiries = await _db.Contacts.
                OrderByDescending(x => x.CreatedAt).
                Select(x => new AllContactUsDTo
                {
                    Id = x.Id,
                    Name = x.Name,
                    Phone = x.PhoneNumber,
                    Email = x.Email,
                    Message = x.Message,
                    Date = x.CreatedAt,
                    Status = x.Status.ToString(),
                    PersonType = x.Type.ToString(),
                })
                .ToListAsync();
            // حساب العدد الكلي
            var totalCount = inquiries.Count;

            // الباجينيشن
            var pagedAgents = inquiries
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalCount = totalCount;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            //   ViewBag.Status = status;


            return View(pagedAgents);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatusContact(int id, string actionType)
        {
            if (actionType != "resolved")
                return BadRequest("Invalid action.");

            var contact = await _db.Contacts.FindAsync(id); // غيّر "Contacts" لاسم جدولك
            if (contact == null)
                return NotFound();

            contact.Status = ContactStatus.Resolved;
            _db.Update(contact);
            await _db.SaveChangesAsync();

            return Json(new { success = true, message = "Status updated successfully." });
        }

        public async Task<IActionResult> Assignments(int page = 1, int pageSize = 10)
        {
            var comp = await _companyService.GetAllActiveCompAsync();

            // حساب العدد الكلي
            var totalCount = comp.Count;

            // الباجينيشن
            var pagedAgents = comp
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalCount = totalCount;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;

            return View(pagedAgents);
        }
        public async Task<IActionResult> Assign(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            // الشركة
            var company = await _db.Companies
                .Include(c => c.AppUser)
                .FirstOrDefaultAsync(c => c.UserId == id);

            if (company == null)
                return NotFound();

            // جميع الوكلاء
            var agents = await _db.AgentProfiles
                .Include(a => a.AppUser)
                .ToListAsync();

            // الوكلاء المرتبطين بالشركة دي من جدول CompanyAgents
            var assignedAgentIds = await _db.CompanyAgents
                .Where(ca => ca.CompanyId == id)
                .Select(ca => ca.AgentId)
                .ToListAsync();

            // Assigned (الوكلاء المسندين للشركة)
            var assignedAgents = agents
                .Where(a => assignedAgentIds.Contains(a.UserId))
                .Select(a => new AgentDto
                {
                    Id = a.UserId,
                    FullName = a.AppUser.FullName,
                    Experience = a.YearsOfExperience ?? 0,
                    ProfilePicture = a.AppUser.ProfilePictureUrl,
                    Languages = a.Languages?.Split(',').ToList() ?? new List<string>()
                })
                .ToList();

            // Available (الوكلاء اللي مش مرتبطين بالشركة دي)
            var availableAgents = agents
                .Where(a => !assignedAgentIds.Contains(a.UserId))
                .Select(a => new AgentDto
                {
                    Id = a.UserId,
                    FullName = a.AppUser.FullName,
                    Experience = a.YearsOfExperience ?? 0,
                    ProfilePicture = a.AppUser.ProfilePictureUrl,
                    Languages = a.Languages?.Split(',').ToList() ?? new List<string>()
                })
                .ToList();

            // تجهيز DTO للعرض في الـ View
            var dto = new AssignAgentsDto
            {
                CompanyId = company.UserId,
                CompanyName = company.AppUser.FullName,
                Industry = company.Industry,
                AvailableAgents = availableAgents,
                AssignedAgents = assignedAgents
            };

            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> AssignAgentAjax([FromBody] AssignRequest req)
        {
            var agent = await _db.AgentProfiles.FindAsync(req.AgentId);
            if (agent != null)
            {
                agent.CompanyId = req.CompanyId;
                await _db.SaveChangesAsync();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public async Task<IActionResult> AssignAgent(string companyId, string agentId)
        {
            var exists = await _db.CompanyAgents
                .AnyAsync(x => x.CompanyId == companyId && x.AgentId == agentId);

            if (!exists)
            {
                var companyAgent = new CompanyAgent
                {
                    CompanyId = companyId,
                    AgentId = agentId
                };
                _db.CompanyAgents.Add(companyAgent);
                await _db.SaveChangesAsync();
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        public async Task<IActionResult> UnassignAgent(string companyId, string agentId)
        {
            var companyAgent = await _db.CompanyAgents
                .FirstOrDefaultAsync(ca => ca.CompanyId == companyId && ca.AgentId == agentId);

            if (companyAgent != null)
            {
                _db.CompanyAgents.Remove(companyAgent);
                await _db.SaveChangesAsync();
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }




        // Hiring Requests

        public async Task<IActionResult> HiringRequests(int page = 1, int pageSize = 10)
        {
            var allRequests = await _db.CompanyRequests.OrderByDescending(x => x.CreatedAt)
                .Include(x => x.Company)
                .ThenInclude(x => x.AppUser)
                .Select(x => new AllRequestDtos
                {
                    Id = x.Id,
                    Code = x.Code,
                    Name = x.Company.AppUser.FullName,
                    Email = x.Company.AppUser.Email,
                    Title = x.Title,
                    NumAgents = x.TeamSize,
                    Languages = x.Languages,
                    Status = x.Status.ToString(),
                }).ToListAsync();

            // حساب العدد الكلي
            var totalCount = allRequests.Count;

            // الباجينيشن
            var pagedAgents = allRequests
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalCount = totalCount;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;

            return View(pagedAgents);
        }

        public async Task<IActionResult> Requests(int id)
        {
            var request = await _companyService.GetByIdRequestsAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            return View(request);

        }
        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id, string status)
        {
            var request = await _db.CompanyRequests.FindAsync(id);
            if (request == null)
                return NotFound();

            request.Status = Enum.Parse<RequestStatus>(status, true);
            await _db.SaveChangesAsync();

            TempData["Message"] = "تم تحديث حالة الطلب بنجاح ✅";
            return RedirectToAction(nameof(Requests), new { id });
        }

        [HttpPost]
        public async Task<IActionResult> ToggleAgentStatus(string agentId)
        {
            if (string.IsNullOrEmpty(agentId))
                return NotFound();

            var agent = await _db.AgentProfiles.FirstOrDefaultAsync(a => a.UserId == agentId);
            if (agent == null)
                return NotFound();

            // تبديل الحالة
            agent.JopStatus = agent.JopStatus == AgentJopStatus.Active
                ? AgentJopStatus.Training
                : AgentJopStatus.Active;

            _db.AgentProfiles.Update(agent);
            await _db.SaveChangesAsync();

            TempData["SuccessMessage"] = "Agent status updated successfully!";
            return Redirect(Request.Headers["Referer"].ToString());
        }



        //Shifts

        public IActionResult Shifts(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            ViewBag.CompanyId = id;
            return View();
        }

        // API: جلب الشيفتات
        [HttpGet]
        public async Task<IActionResult> GetShifts(string companyId)
        {
            if (string.IsNullOrEmpty(companyId))
                return BadRequest();

            var shifts = await _db.Shifts
                .Where(s => s.CompanyId == companyId)
                .Select(s => new
                {
                    s.Id,
                    ShiftDate = s.ShiftDate.ToString("yyyy-MM-dd"),
                    StartTime = s.StartTime.ToString(@"hh\:mm"),
                    EndTime = s.EndTime.ToString(@"hh\:mm"),
                    RequiredCount = s.RequiredCount,
                    AvailableCount = s.AvailableCount
                })
                .ToListAsync();

            return Json(shifts);
        }

        // API: إضافة شيفت
        [HttpPost]
        public async Task<IActionResult> AddShift([FromBody] ShiftDto dto)
        {
            if (!ModelState.IsValid || string.IsNullOrEmpty(dto.CompanyId))
                return BadRequest("Invalid data.");

            var shift = new Shift
            {
                CompanyId = dto.CompanyId,
                ShiftDate = DateTime.Parse(dto.ShiftDate),
                StartTime = TimeSpan.Parse(dto.StartTime),
                EndTime = TimeSpan.Parse(dto.EndTime),
                RequiredCount = dto.RequiredCount,
                AvailableCount = dto.AvailableCount
            };

            _db.Shifts.Add(shift);
            await _db.SaveChangesAsync();
            return Ok(new { shift.Id });
        }

        // API: تحديث شيفت
        [HttpPut]
        public async Task<IActionResult> UpdateShift(int id, [FromBody] ShiftDto dto)
        {
            var shift = await _db.Shifts.FindAsync(id);
            if (shift == null) return NotFound();

            shift.ShiftDate = DateTime.Parse(dto.ShiftDate);
            shift.StartTime = TimeSpan.Parse(dto.StartTime);
            shift.EndTime = TimeSpan.Parse(dto.EndTime);
            shift.RequiredCount = dto.RequiredCount;
            shift.AvailableCount = dto.AvailableCount;

            await _db.SaveChangesAsync();
            return Ok();
        }

        // API: حذف شيفت
        [HttpDelete]
        public async Task<IActionResult> DeleteShift(int id)
        {
            var shift = await _db.Shifts.FindAsync(id);
            if (shift == null) return NotFound();

            _db.Shifts.Remove(shift);
            await _db.SaveChangesAsync();
            return Ok();
        }





    }

}

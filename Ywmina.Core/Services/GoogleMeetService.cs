using Google;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Calendar.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;
using Ywmina.Core.Interface;

namespace Ywmina.Core.Services
{
    public class GoogleMeetService : IGoogleMeetService
    {

        private readonly CalendarService _service;


        public GoogleMeetService(IConfiguration config)
        {
            var credentialsPath = Path.Combine(Directory.GetCurrentDirectory(),
                config["GoogleServiceAccount:CredentialsFile"]); // Keys/...json

            GoogleCredential credential = GoogleCredential
                .FromFile(credentialsPath)
                .CreateScoped(new[]
                {
                CalendarService.Scope.Calendar,
                CalendarService.Scope.CalendarEvents
                });

            _service = new CalendarService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "Ywmina",
            });
        }
        public string CreateMeeting(DateTime start, DateTime end, string title)
        {
            try
            {
                var myEvent = new Event()
                {
                    Summary = title,
                    Start = new EventDateTime() { DateTime = start, TimeZone = "Africa/Cairo" },
                    End = new EventDateTime() { DateTime = end, TimeZone = "Africa/Cairo" },
                    ConferenceData = new ConferenceData()
                    {
                        CreateRequest = new CreateConferenceRequest()
                        {
                            RequestId = Guid.NewGuid().ToString()
                            // سيب ConferenceSolutionKey فاضي هنا
                        }
                    }
                };

                var request = _service.Events.Insert(myEvent, "primary");
                request.ConferenceDataVersion = 1;

                var createdEvent = request.Execute();
                string meetLink = createdEvent.HangoutLink;
                return meetLink;
            }
            catch (Google.GoogleApiException ex)
            {
                // هنا هتشوف الرسالة الحقيقية من Google API
                Console.WriteLine("Google API Error: " + ex.Error.Message);
                throw; // أو ترجعها للـ Controller
            }
            catch (Exception ex)
            {
                Console.WriteLine("General Error: " + ex.Message);
                throw;
            }
        }

    }
}
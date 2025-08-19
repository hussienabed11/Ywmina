using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ywmina.Core.Interface;
using Ywmina.Infrastructure.Data;
using Ywmina.Infrastructure.DTOS;
using Ywmina.Infrastructure.Entites;
using Ywmina.Infrastructure.Enum;

namespace Ywmina.Core.Services
{
    public class ContactService : IContactService
    {
        private readonly AppDbContext _context;

        public ContactService(AppDbContext context)
        {
            _context = context;
        }

        // Get all contacts
        public async Task<List<ContactDTO>> GetAllContacts()
        {
           
            return await _context.Contacts
                .Select(x=> new ContactDTO
                {
                    Name = x.Name,
                    Email = x.Email,
                    PersonType = x.Type.ToString(),
                    Message = x.Message,
                    Phone =x.PhoneNumber
                })
                .ToListAsync();
        }

        // Add a new contact
        public async Task<string> AddContact(ContactDTO dto)
        {
            if (dto == null)
                return "Not Found!";
            var contact = new Contact
            {
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.Phone,
                Type = dto.PersonType == "Company" ? ContactType.Company : ContactType.Agent,
                Message = dto.Message,
                CreatedAt = DateTime.Now
            };

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            return "Contact added successfully";
        }

        // Delete a contact by Id
        public async Task DeleteContact(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact != null)
            {
                _context.Contacts.Remove(contact);
                await _context.SaveChangesAsync();
            }
        }
    }
}

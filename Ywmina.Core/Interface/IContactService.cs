using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Ywmina.Infrastructure.Entites;
using Ywmina.Infrastructure.DTOS;



namespace Ywmina.Core.Interface
{
    public interface IContactService
    {
        Task<List<ContactDTO>> GetAllContacts();
        Task<string> AddContact(ContactDTO dto);
        Task DeleteContact(int id);
    }
}

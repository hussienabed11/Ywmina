using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ywmina.Infrastructure.DTOS;
using Ywmina.Infrastructure.DTOS.ManageCompanyDTO;
using Ywmina.Infrastructure.Entites;

namespace Ywmina.Core.Mapper
{
    public class DomainProfile : Profile
    {
        public DomainProfile()
        {
            #region Subscription
            CreateMap<Subscription, SubscriptionDto>()
           .ReverseMap()
           .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            #endregion

            #region Company Request
            CreateMap<CompanyRequest, CompanyRequestDto>()
           .ReverseMap()
           .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
            #endregion
        }
    }
}

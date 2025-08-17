using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ywmina.Infrastructure.DTOS;

namespace Ywmina.Core.Interface
{
    public interface IHeaderServers
    {
        Task<string> add(HeaderDTO name);
    }
}

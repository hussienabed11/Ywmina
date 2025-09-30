using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ywmina.Core.Interface
{
    public interface IGoogleMeetService
    {
        // Task<string> CreateGoogleMeetEvent(string accessToken, DateTime start, DateTime end, string email);
        //     Task<string> CreateMeetEvent(DateTime start, DateTime end);
        string CreateMeeting(DateTime start, DateTime end, string title);
    }
}

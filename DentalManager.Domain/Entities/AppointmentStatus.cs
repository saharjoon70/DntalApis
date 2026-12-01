using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DentalManager.Domain.Entities
{
    public static class AppointmentStatus
    {
        public const short Scheduled = 0;
        public const short Completed = 1;
        public const short Cancelled = 2;
        public const short NoShow = 3;
    }
}

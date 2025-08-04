using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DeviceManagerAPI.Models
{
    public class ReservationRequest
    {
        public int ClientId { get; set; }
        public int PhoneNumberId { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DeviceManagerAPI.Models
{
    public class PhoneNumberDto
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string Number { get; set; }
        public int? DeviceId { get; set; }
        public string DeviceName { get; set; }
    }
}


using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DeviceManager.Models
{
    public class PhoneNumberStatusReport
    {
        public string Device { get; set; }
        public string Status { get; set; } 
        public int Count { get; set; }
    }
}
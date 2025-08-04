using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DeviceManager.Models
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Type { get; set; } 
        public DateTime? BirthDate { get; set; }
    }

}
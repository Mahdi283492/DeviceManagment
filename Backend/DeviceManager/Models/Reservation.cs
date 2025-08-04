using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DeviceManager.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public int ClientId { get; set; } 
        public string ClientName { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime BeginEffectiveDate { get; set; }
        public DateTime? EndEffectiveDate { get; set; }
    }


}
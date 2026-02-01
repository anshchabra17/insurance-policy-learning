using System;
using System.Collections.Generic;
using System.Text;

namespace Insurance.Policy.Api.Models
{
    public class CreatePolicyRequest
    {
        public int? Age { get; set; }
        public int PolicyDurationDays { get; set; }
        public DateTime? PolicyEndDate { get; set; }


    }
}

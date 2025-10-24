using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace contractclaim_system
{

namespace ContractClaimSystem.Models
    {
        public class Claim
        {
            public int Id { get; set; }
            public string LecturerName { get; set; }
            public DateTime ClaimDate { get; set; }
            public string Description { get; set; }
            public decimal TotalAmount { get; set; }
            public string DocumentPath { get; set; }
            public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;
            public DateTime SubmittedDate { get; set; } = DateTime.Now;
        }
    }
}


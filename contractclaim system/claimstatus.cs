using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace contractclaim_system
{

    
    namespace ContractClaimSystem.Models
    {
        public enum ClaimStatus
        {
            Submitted,
            UnderReview,
            ApprovedByCoordinator,
            ApprovedByManager,
            Rejected,
            Paid
        }
    }
}

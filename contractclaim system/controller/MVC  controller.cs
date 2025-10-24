using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspN



namespace contractclaim_system.controller
{
    internal class MVC__controller
    using Microsoft.AspNetCore.Mvc;

namespace ContractClaimSystem.Controllers
    {
        public class ClaimController : Controller
        {
            public IActionResult Index()
            {
                return View();
            }

            public IActionResult Submit()
            {
                return View();
            }

            [HttpPost]
            public IActionResult Submit(Claim model)
            {
                // Non-functional - just redirects
                return RedirectToAction(nameof(Index));
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace ProgressHub.Controllers
{
    /*
        [Route("/")] on the controller means all actions default to /. Since you have only one action, that’s fine.
    */

    [Route("/")]
    public class rootReDirectController : Controller
    {

        public IActionResult Root()
        {
            return RedirectToAction("Index", "Goals"); // Index has [HttpGet("goalsmain")]
        }

    }

}

using ProgressHub.Factories;
using ProgressHub.Models;
using Microsoft.AspNetCore.Mvc;



namespace ProgressHub.Controllers
{

    // [Route("Goals")]
    public class GoalsController : Controller
    {
        private readonly ILogger<GoalsController> _logger;
        private readonly IUnitOfWork _myUnit;


        public GoalsController(ILogger<GoalsController> logger, IUnitOfWork myUnit)
        {
            _logger = logger;
            _myUnit = myUnit;
        }

        /*
        Your Index() method is now accessible via URL /Goals/goalsmain because of [HttpGet("goalsmain")].
        */

        IEnumerable<Goal> selectGoals()
        {
            // if (User.Identity?.IsAuthenticated == true)
            // {
            //     return Empty();
            // }
            // else
            {
                var visitorId = Request.Cookies["VisitorId"];

                if (!string.IsNullOrEmpty(visitorId))
                {
                    return _myUnit.goals.SelectAll(x => x.VisitorId == visitorId);
                }
                else
                {
                    return _myUnit.goals.SelectAll(x => x.VisitorId == visitorId);
                }

            }

        }


        public async Task<IActionResult> Index()
        {
            IEnumerable<Goal> goalsli = selectGoals();

            return View(goalsli);
        }

        // public IActionResult Index() => View();

        // [HttpGet("addnewgoal")]  // GET /Goals/Create
        public IActionResult addnew() => View();


        [HttpPost]
        public IActionResult AddNew(Goal goal)
        {
            // if (!ModelState.IsValid)
            // {
            //     return View(goal);
            // }

            /*
            Exactly. In an ASP.NET Core controller, User comes from the current HTTP context and represents the authenticated user principal.
            User.Identity?.IsAuthenticated tells you whether the visitor is logged in.
            User.Identity.Name or claims give you the user’s ID if they are signed in.
            If not authenticated, you fall back to the VisitorId from cookies.
            This way, your goal creation logic can choose AchieverID for logged-in users or VisitorId for guests.
            */

            if (User.Identity?.IsAuthenticated == true)
            {
                // goal.AchieverId = userId;
            }
            else
            {
                var visitorId = Request.Cookies["VisitorId"];

                if (visitorId != null)
                {
                    goal.VisitorId = visitorId;
                    goal.AchieverId = null;
                }

            }

            _myUnit.goals.AddOne(goal);

            return View("Index", selectGoals());
        }


        [HttpGet("Delete/{goalId}")]
        public IActionResult Delete(int? goalId)
        {
            if (goalId == null || goalId <= 0)
            {
                return BadRequest();
            }

            var goal = _myUnit.goals.FindById(goalId);

            if (goal == null)
                return NotFound();


            return View(goal);
        }


        [HttpPost("Delete/{goalId}")]
        public IActionResult DeleteConfirmed(int goalId)
        {
            var goal = _myUnit.goals.FindById(goalId);

            if (goal == null)
                return NotFound();

            _myUnit.goals.DeleteOne(goal);

            return View("Index", selectGoals());
        }


        [HttpGet("Edit/{goalId}")]

        public IActionResult Edit(int? goalId)
        {
            if (goalId <= 0 || goalId == null)
            { return BadRequest(); }

            Goal goal = _myUnit.goals.FindById(goalId);

            if (goal == null)
            { return NotFound(); }

            return View(goal);
        }

        [HttpPost]
        public IActionResult EditConfirm(Goal goal)
        {
            _myUnit.goals.UpdateOne(goal);

            return RedirectToAction("Index", "goals");
        }


    }

}


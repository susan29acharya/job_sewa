using job_portals.Services;
using Microsoft.AspNetCore.Mvc;

namespace job_portals.Controllers
{
    public class JobseekerController : Controller
    {
        private readonly IJobseeker _IJobseeker;

		public JobseekerController(IJobseeker IJobseeker)
		{
            _IJobseeker = IJobseeker;
		}
		public IActionResult Jobseekerdash()
        {
            return View();
        }
        public IActionResult FetchingJob()
        {
            var response = _IJobseeker.FetchingJob();
            return Json(response);
        }

	}
}

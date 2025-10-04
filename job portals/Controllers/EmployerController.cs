using job_portals.Models;
using job_portals.services;
using Microsoft.AspNetCore.Mvc;

namespace job_portals.Controllers
{
    public class EmployerController : Controller
    {
        private readonly IEmployer _IEmployer;
		public EmployerController(IEmployer IEmployer)
		{
            _IEmployer = IEmployer;
		}
		public IActionResult EmployerDashboard()
        {
            return View();
        }
		public IActionResult Employer_Job_Post(Employer_Job_Post Jobdtls)
		{
            var response = _IEmployer.Employer_Job_Post(Jobdtls);
            return Json(response);
        }
        public IActionResult FetchingJob()
        {
            var response = _IEmployer.FetchingJob();
            return Json(response);
        }
        public IActionResult Delete_Posted_Job(Employer_Job_Post Jobdtls)
        {
            var response = _IEmployer.Delete_Posted_Job(Jobdtls);
            return Json(response);
        }
        public IActionResult FetchingjobById(int jobid)
        {
            var response = _IEmployer.FetchingjobById(jobid);
            return Json(response);
        }
        public IActionResult Updatedjob(Employer_Job_Post Jobdtls)
        {
            var response = _IEmployer.Updatedjob(Jobdtls);
            return Json(response);
        }

	}
}

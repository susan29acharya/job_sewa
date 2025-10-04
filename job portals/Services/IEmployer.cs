using job_portals.Models;

namespace job_portals.services
{
	public interface IEmployer
	{
		public string constring();
		public bool Employer_Job_Post(Employer_Job_Post Jobdtls);
		public List<Employer_Job_Post> FetchingJob();
		public bool Delete_Posted_Job(Employer_Job_Post Jobdtls);
		public List<Employer_Job_Post> FetchingjobById(int jobid);
		public bool Updatedjob(Employer_Job_Post Jobdtls);
	}
}

using job_portals.Models;

namespace job_portals.Services
{
	public interface IJobseeker
	{
		public string Constring();
		public List<Jobseekers> FetchingJob();
	}
}

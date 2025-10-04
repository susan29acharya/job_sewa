namespace job_portals.Models
{
	public class Employer_Job_Post
	{
		public int Job_Id { get; set; }
		public string Job_Title { get; set; }
		public string Company_Name { get; set; }
		public string Location { get; set; }
		public string Job_Type { get; set; }
		public string Salary_Range { get; set; }
		public string Application_Deadline { get; set; }
		public string Contact_Email { get; set; }
		public string Job_Description { get; set; }
	}
	public class Jobseekers:Employer_Job_Post
	{

	}
}

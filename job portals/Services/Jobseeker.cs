using System.Data.SqlClient;
using System.Data;
using job_portals.Models;
namespace job_portals.Services
{
	public class Jobseeker:IJobseeker
	{
		private readonly IConfiguration _Configuration;

		public Jobseeker(IConfiguration Configuration)
		{
			_Configuration = Configuration;
		}
		public string Constring()
		{
			var constring = _Configuration.GetConnectionString("dbcs");
			return constring;
		}
		public List<Jobseekers> FetchingJob()
		{
			using (SqlConnection conn = new SqlConnection(Constring()))
			{
				 List<Jobseekers> joblist = new List<Jobseekers>();
				SqlCommand cmd = new SqlCommand("SP_Jobseeker", conn);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@flag", "fetchjob");

				conn.Open();
				SqlDataAdapter sadapter = new SqlDataAdapter(cmd);
				DataTable dtable = new DataTable();
				sadapter.Fill(dtable);

				foreach (DataRow dr in dtable.Rows)
				{
					Jobseekers jobdtls = new Jobseekers {
						Job_Id = (int)dr["Job_Id"],
						Job_Title = dr["Job_Title"].ToString(),
						Company_Name = dr["Company_Name"].ToString(),
						Location = dr["Location"].ToString(),
						Contact_Email = dr["Contact_Email"].ToString(),
						Application_Deadline = dr["Application_Deadline"].ToString(),
						Job_Type = dr["Job_Type"].ToString(),
						Salary_Range = dr["Salary_Range"].ToString(),
						Job_Description = dr["Job_Description"].ToString()
					};
					joblist.Add(jobdtls);
				}
				return joblist;
			}
		}
	}
}

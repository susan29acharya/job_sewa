using System.Data;
using System.Data.SqlClient;
using job_portals.Models;

namespace job_portals.services
{
	public class Employer:IEmployer
	{
		private readonly IConfiguration _configuration;
		public Employer(IConfiguration configuration)
		{
			_configuration = configuration;
		}
		public string constring()
		{
			var constrr = _configuration.GetConnectionString("dbcs");
			return constrr;
		}
		public bool Employer_Job_Post(Employer_Job_Post Jobdtls)
		{
			using (SqlConnection conn = new SqlConnection(constring()))
			{
				SqlCommand cmd = new SqlCommand("SP_Employer", conn);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@Job_Title", Jobdtls.Job_Title);
				cmd.Parameters.AddWithValue("@Company_Name", Jobdtls.Company_Name);
				cmd.Parameters.AddWithValue("@Location", Jobdtls.Location);
				cmd.Parameters.AddWithValue("@Job_Type", Jobdtls.Job_Type);
				cmd.Parameters.AddWithValue("@Salary_Range", Jobdtls.Salary_Range);
				cmd.Parameters.AddWithValue("@Application_Deadline", Jobdtls.Application_Deadline);
				cmd.Parameters.AddWithValue("@Contact_Email", Jobdtls.Contact_Email);
				cmd.Parameters.AddWithValue("@Job_Description", Jobdtls.Job_Description);
				cmd.Parameters.AddWithValue("@flag", "jobPosting");
				conn.Open();
				int res = cmd.ExecuteNonQuery();
				if(res > 0)
				{
					return true;
				}
				else
				{
					return false;
				}
				
			}
		}
		public List<Employer_Job_Post> FetchingJob()
		{
			//code for deadline expired 
			using (SqlConnection conn = new SqlConnection(constring()))
			{
				SqlCommand deleteCmd = new SqlCommand("SP_Employer", conn);
				deleteCmd.CommandType = CommandType.StoredProcedure;
				deleteCmd.Parameters.AddWithValue("@flag", "jobexpired");

				conn.Open();
				deleteCmd.ExecuteNonQuery();
				conn.Close();
			}

			//fetching all data from database
			using (SqlConnection conn = new SqlConnection(constring()))
			{
				List<Employer_Job_Post> joblist = new List<Employer_Job_Post>();
				SqlCommand cmd = new SqlCommand("SP_Employer", conn);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@flag", "fetchjob");

				conn.Open();
				SqlDataAdapter sadapter = new SqlDataAdapter(cmd);
				DataTable dtable = new DataTable();
				sadapter.Fill(dtable);

				foreach(DataRow dr in dtable.Rows)
				{
					Employer_Job_Post jobdetails = new Employer_Job_Post
					{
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
					joblist.Add(jobdetails);
				}
				return joblist;
			}
		}
		public bool Delete_Posted_Job(Employer_Job_Post Jobdtls)
		{
			using(SqlConnection conn = new SqlConnection(constring()))
			{
				SqlCommand cmd = new SqlCommand("SP_Employer", conn);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@Job_Id", Jobdtls.Job_Id);
				cmd.Parameters.AddWithValue("@flag", "DeleteJob");
				conn.Open();
				int res = cmd.ExecuteNonQuery();
				if(res > 0)
				{
					return true;
				}
				else
				{
					return false;
				}
			}
		}
		public List<Employer_Job_Post> FetchingjobById(int jobid)
		{
			using(SqlConnection conn = new SqlConnection(constring()))
			{
				List<Employer_Job_Post> JobdtlsbyId = new List<Employer_Job_Post>();
				SqlCommand cmd = new SqlCommand("SP_Employer", conn);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@Job_Id", jobid);
				cmd.Parameters.AddWithValue("@flag", "Fetchdatabyid");
				conn.Open();

				SqlDataAdapter sadapter = new SqlDataAdapter(cmd);
				DataTable dtable = new DataTable();
				sadapter.Fill(dtable);

				foreach(DataRow dr in dtable.Rows)
				{
					Employer_Job_Post Jobdtls = new Employer_Job_Post {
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
					JobdtlsbyId.Add(Jobdtls);
				}
				return JobdtlsbyId;				
			}
		}
		public bool Updatedjob(Employer_Job_Post Jobdtls)
		{
			using (SqlConnection conn = new SqlConnection(constring()))
			{
				SqlCommand cmd = new SqlCommand("SP_Employer", conn);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.AddWithValue("@Job_Id", Jobdtls.Job_Id);
				cmd.Parameters.AddWithValue("@Job_Title", Jobdtls.Job_Title);
				cmd.Parameters.AddWithValue("@Company_Name", Jobdtls.Company_Name);
				cmd.Parameters.AddWithValue("@Location", Jobdtls.Location);
				cmd.Parameters.AddWithValue("@Job_Type", Jobdtls.Job_Type);
				cmd.Parameters.AddWithValue("@Salary_Range", Jobdtls.Salary_Range);
				cmd.Parameters.AddWithValue("@Application_Deadline", Jobdtls.Application_Deadline);
				cmd.Parameters.AddWithValue("@Contact_Email", Jobdtls.Contact_Email);
				cmd.Parameters.AddWithValue("@Job_Description", Jobdtls.Job_Description);
				cmd.Parameters.AddWithValue("@flag", "updatejob");
				conn.Open();
				int res = cmd.ExecuteNonQuery();
				if (res > 0)
				{
					return true;
				}
				else
				{
					return false;
				}

			}
		}
	}
}

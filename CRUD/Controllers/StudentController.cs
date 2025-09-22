using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Data.SqlClient;

namespace CRUD.Controllers
{
    public class StudentController : Controller
    {
        private readonly IConfiguration configuration;
        public StudentController(IConfiguration _configuration)
        {
            configuration = _configuration;
        }
        public IActionResult Index()        
        {
            string connectionString = this.configuration.GetConnectionString("ConnectionString");
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "PR_Student_SelectAll";

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }

            return View("Students_List", dt);          
        }
        public IActionResult StudentAddEdit(int? StudentID)
        {
            if (StudentID.HasValue)
            {
                string connectionString = this.configuration.GetConnectionString("ConnectionString");
                DataTable dt = new DataTable();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = connection.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "PR_Student_SelectByPK";

                        cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = StudentID;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    Students model = new Students();

                    foreach (DataRow row in dt.Rows)
                    {
                        model.StudentID = Convert.ToInt32(row["StudentID"]);
                        model.Name = row["Name"].ToString();
                        model.Email = row["Email"].ToString();
                        model.Age = Convert.ToInt32(row["Age"]);
                    }

                    return View("StudentAddEdit", model);
                }
            }

            return View("StudentAddEdit");
        }

        [HttpPost]
        public IActionResult Save(Students StudentModel)
        {
            if (ModelState.IsValid)
            {
                string connectionString = this.configuration.GetConnectionString("ConnectionString");

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = connection.CreateCommand())
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        if (StudentModel.StudentID == null)
                        {
                            cmd.CommandText = "PR_Student_Insert";
                        }
                        else
                        {
                            cmd.CommandText = "PR_Student_UpdateByPK";
                            cmd.Parameters.Add("@StudentID", SqlDbType.Int).Value = StudentModel.StudentID;
                        }

                        cmd.Parameters.Add("@Name", SqlDbType.NVarChar).Value = StudentModel.Name;
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = StudentModel.Email;
                        cmd.Parameters.Add("@Age", SqlDbType.Int).Value = StudentModel.Age;

                        cmd.ExecuteNonQuery();
                    }
                }

                return RedirectToAction("Index");
            }

            return View("StudentAddEdit", StudentModel);
        }
        public IActionResult Delete(int? StudentID)
        {
            string connectionString = this.configuration.GetConnectionString("ConnectionString");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "PR_Student_DeleteByPK";
                    cmd.Parameters.AddWithValue("@StudentID", StudentID);
                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Index");
        }

    }
}

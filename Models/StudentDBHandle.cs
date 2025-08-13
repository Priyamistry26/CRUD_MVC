using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CRUD_MVC.Models
{
    public class StudentDBHandle
    {
        public SqlConnection con;
        public void connection()
        {
            string constring = ConfigurationManager.ConnectionStrings["StudentCon"].ToString();
            con = new SqlConnection(constring);
        }
        public bool AddStudent(Student smodel)
        {
            connection();
            SqlCommand cmd = new SqlCommand("Sp_Student", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "INSERT");
            cmd.Parameters.AddWithValue("@Stud_name", smodel.Stud_name);
            cmd.Parameters.AddWithValue("@Email", smodel.Email);
            cmd.Parameters.AddWithValue("@Phone", smodel.Phone);

            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();

            if (i >= 1)
                return true;
            else
                return false;
        }

        public List<Student> GetStudent()
        {
            connection();
            List<Student> studentList = new List<Student>();

            SqlCommand cmd = new SqlCommand("Sp_Student", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "SELECT");

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();

            con.Open();
            da.Fill(dt);
            con.Close();

            foreach (DataRow dr in dt.Rows)
            {
                studentList.Add(new Student
                {
                    Stud_ID = Convert.ToInt32(dr["Stud_ID"]),
                    Stud_name = Convert.ToString(dr["Stud_name"]),
                    Email = Convert.ToString(dr["Email"]),
                    Phone = Convert.ToString(dr["Phone"])
                });
            }

            return studentList;
        }
        public bool UpdateDetails(Student smodel)
        {
            string spName = "Sp_Student";

            connection();
            SqlCommand cmd = new SqlCommand(spName, con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Action", "UPDATE");

            cmd.Parameters.AddWithValue("@Stud_ID", smodel.Stud_ID);
            cmd.Parameters.AddWithValue("@Stud_name", smodel.Stud_name);
            cmd.Parameters.AddWithValue("@Email", smodel.Email);
            cmd.Parameters.AddWithValue("@Phone", smodel.Phone);
            //cmd.Parameters.AddWithValue("@Dept_id", smodel.Dept_id);
            //cmd.Parameters.AddWithValue("@Course_id", smodel.Course_id);

            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();

            if (i >= 1)
                return true;
            else
                return false;
        }
        public bool DeleteStudent(int id)
        {
            string spName = "Sp_Student";
            connection();
            SqlCommand cmd = new SqlCommand(spName, con);
            cmd.Parameters.AddWithValue("@Action", "DELETE");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Stud_ID", id);

            con.Open();
            int i = cmd.ExecuteNonQuery();
            con.Close();

            if (i >= 1)
                return true;
            else
                return false;
        }
        public List<SelectListItem> GetDepartments()
        {
            connection();
            List<SelectListItem> list = new List<SelectListItem>();

            string query = "SELECT Dept_id, Dept_name FROM Tbl_Dept";
            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new SelectListItem
                {
                    Value = reader["Dept_id"].ToString(),
                    Text = reader["Dept_name"].ToString()
                });
            }
            con.Close();

            return list;
        }

        public List<SelectListItem> GetCoursesByDepartment(int deptId)
        {
            connection();
            List<SelectListItem> list = new List<SelectListItem>();

            string query = "SELECT Course_id, Course_name FROM Tbl_Course WHERE Dept_id = @Dept_id";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Dept_id", deptId);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new SelectListItem
                {
                    Value = reader["Course_id"].ToString(),
                    Text = reader["Course_name"].ToString()
                });
            }
            con.Close();

            return list;
        }

    }
}
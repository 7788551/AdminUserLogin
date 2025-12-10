using AdminUserLogin.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AdminUserLogin.Controllers
{
    public class HomeController : Controller
    {
        private readonly string connection = ConfigurationManager.ConnectionStrings["connection"].ConnectionString;

        [HttpGet]
        public ActionResult Registration()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registration(Regist register)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connection))
                {
                    string InsQuery = "INSERT INTO tbl_RegisterLogin (ID,Name, RoleID, Email, Password, CreatedDate) VALUES (@ID,@Name,2, @Email, @Password, @CreatedDate)";
                    using (SqlCommand command = new SqlCommand(InsQuery, con))
                    {
                        command.Parameters.AddWithValue("@ID", register.ID);
                        command.Parameters.AddWithValue("@Name", register.Name);
                        command.Parameters.AddWithValue("@RoleID", register.RoleID);
                        command.Parameters.AddWithValue("@Email", register.Email);
                        command.Parameters.AddWithValue("@Password", register.Password);
                        command.Parameters.AddWithValue("@CreatedDate", register.CreatedDate);

                        con.Open(); 
                        command.ExecuteNonQuery();                                                                  
                    }
                }
                TempData["SuccessMessage"] = "You have been successfully registered!";
                return RedirectToAction("Registration"); // Or wherever appropriate
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred: " + ex.Message;
                return RedirectToAction("Registration");
            }
        }
        public ActionResult UserDashboard()
        {
            return View();
        }

    }
}
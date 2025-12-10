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
    public class AccountController : Controller
    {
        private readonly string connection = ConfigurationManager.ConnectionStrings["connection"].ConnectionString;


        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginModel model)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connection))
                {
                    string query = "SELECT ID, Name, RoleID, Email FROM tbl_RegisterLogin WHERE Email=@Email AND Password=@Password";

                    using (SqlCommand command = new SqlCommand(query, con))
                    {
                        command.Parameters.AddWithValue("@Email", model.Email);
                        command.Parameters.AddWithValue("@Password", model.Password);

                        con.Open();
                        SqlDataReader reader = command.ExecuteReader();

                        if (reader.HasRows)
                        {
                            reader.Read();

                            Session["UserID"] = reader["ID"].ToString();
                            Session["UserName"] = reader["Name"].ToString();
                            Session["Email"] = reader["Email"].ToString();
                            Session["RoleID"] = reader["RoleID"].ToString();

                           
                            int roleId = Convert.ToInt32(reader["RoleID"]);

                            if (roleId == 1) // Admin
                            {
                                return RedirectToAction("AdminDashboard", "Admin");
                            }
                            else // User (roleId = 2)
                            {
                                return RedirectToAction("UserDashboard", "Home");
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("", "Invalid email or password");
                            return View(model);
                        }
                     
                    }

                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred: " + ex.Message);
                return View(model);
            }
        }
        
       
      
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AdminUserLogin.Controllers
{
    public class AdminController : Controller
    {
       
        public ActionResult AdminDashboard()
        {
            return View();
        }
    }
}
using book_data_mgmt.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace book_data_mgmt.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            if (Session["Email"] != null)
            {
                ViewBag.Welcome = "Welcome, " + Session["Email"];
            }
            return View();
        }

        // GET: Login/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Login/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Login/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                tbl_author auth = new tbl_author();
                auth.author_email = collection["author_email"];
                auth.password = collection["password"];
                if (auth.author_email == null)
                {
                    ViewBag.error = "Please enter the email";
                }
                else if (auth.author_email == null)
                {
                    ViewBag.error = "Please enter the password";
                }
                else
                {
                    string connectionString = ConfigurationManager.ConnectionStrings["dbconnection"].ToString();
                    SqlConnection connection = new SqlConnection(connectionString);
                    SqlCommand cmd = new SqlCommand("Auth_log", connection);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    connection.Open();
                    cmd.Parameters.AddWithValue("@author_email", auth.author_email);
                    cmd.Parameters.AddWithValue("@password", auth.password);
                    int i = Convert.ToInt32(cmd.ExecuteScalar());
                    if (i > 0)
                    {
                        Session["Email"] = auth.author_email;
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ViewBag.error = "Invalid Email or Password";
                        return View(auth);
                    }
                }
                return View();
            }
            catch (Exception ex)
            {
                {
                    ViewBag.error = ex + "Error";
                    return View();

                }
            }
        }
        // GET: Login/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Login/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Login/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Login/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Policy;
using System.Web.Http;
using System.Web.UI.WebControls;
using POS.Models;

namespace POS.Controllers
{
    public class UsersController : ApiController
    {
        POSEntities1 db = new POSEntities1();

        [HttpGet]

        public HttpResponseMessage Allusers()
        {
            try
            {

                List<User> obj = db.Users.OrderBy(b => b.UserID).ToList();
                return Request.CreateResponse(HttpStatusCode.OK, obj);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

        [HttpPost]
        public HttpResponseMessage Addusers(User user)
        {
            try
            {
                db.Users.Add(user);
                db.SaveChanges();
                return Request.CreateResponse(HttpStatusCode.OK, user.UserID);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
            }
        }

       [HttpGet]
        public HttpResponseMessage UserLogin(string UserId, string password)
        {
            try
            {
                var user = db.Users.FirstOrDefault(u => u.UserID == UserId && u.Password == password);
                if (user == null)
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Invalid User Name OR Password");
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.OK, user);
                }

            }
            catch (Exception ex)
            {
                //Console.WriteLine("");
                return Request.CreateResponse(HttpStatusCode.InternalServerError, ex.Message);
                //return Request.CreateResponse("In exception");
            }
        }


    }
}

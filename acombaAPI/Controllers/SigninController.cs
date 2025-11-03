using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Net.Http;
using System.Web.Http;
using System.Web;
using System.Configuration;

using acombaAPI.Class;
using acombaAPI.Models;
using Newtonsoft.Json;

namespace acombaAPI.Controllers
{
    public class SigninController : ApiController
    {
        Token token = new Token();
        
        // POST api/signin
        public HttpResponseMessage Post([FromBody]UserModel user)
        {
            Dictionary<string, object> respond = new Dictionary<string, object>();
            try{
                string clientAddress = HttpContext.Current.Request.UserHostAddress;
                if (clientAddress == ConfigurationManager.AppSettings["WhiteIP"] || ConfigurationManager.AppSettings["WhiteIP"] == "none")
                {
                    Token token = new Token();
                    // GET api/<controller>

                    string rc = "";
                    var sofware = ConfigurationManager.AppSettings["software"];
                    if (sofware == "Acomba")
                    {
                        rc = Acomba.Signin(user);
                    }
                    else
                    {
                        rc = "Set sofware name Acomba";
                    }
                    if (rc == "OK")
                    {
                        var payload = new Dictionary<string, object>
                        {
                            { "userName", token.EncryptString(user.userName)},
                            { "password", token.EncryptString(user.password)},
                            { "Enterprise", token.EncryptString(user.enterprise)}
                        };
                        respond.Add("success", true);
                        respond.Add("token", token.Encode(payload));
                        respond.Add("version", "GN1.0.10");
                        return Request.CreateResponse<string>(HttpStatusCode.OK, JsonConvert.SerializeObject(respond));
                    }
                    else
                    {
                        respond.Add("success", false);
                        respond.Add("message", rc);
                        return Request.CreateResponse<string>(HttpStatusCode.NotAcceptable, JsonConvert.SerializeObject(respond));
                    }
                }
                else
                {
                    respond.Add("success", true);
                    respond.Add("message", "IP restriction");
                    return Request.CreateResponse<string>(HttpStatusCode.OK, JsonConvert.SerializeObject(respond));
                }
            }
            catch (Exception err)
            {
                respond.Add("success", false);
                respond.Add("message", err);
                return Request.CreateResponse<string>(HttpStatusCode.OK, JsonConvert.SerializeObject(respond));
            }
        }
    }
}

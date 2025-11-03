using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

using acombaAPI.Models;
using acombaAPI.Class;
using Newtonsoft.Json;


namespace acombaAPI.Controllers
{
    public class CustomerController : ApiController
    {
        private Token token = new Token();
        // POST api/<controller>
        [HttpPost]
        [Route("api/customer")]
        public HttpResponseMessage Post([FromBody]CustomerModel value)
        {
            Dictionary<string, object> respond = new Dictionary<string, object>();
            try{
                var reqToken = Request.Headers.Authorization;
                string[] rc = token.Decode(reqToken.ToString());
                char[] charsToTrim = { ' ' };
                if (rc[0] == "OK"){

                    UserModel user = UserModel.stringToModel(rc[1]);
                    rc = CustomerModel.SetCustomer(value, user);
                    if (rc[0] == "Modif OK")
                    {
                        respond.Add("success", true);
                        respond.Add("result", "Customer modified!");
                        respond.Add("code", rc[1].Trim(charsToTrim));
                        return Request.CreateResponse<string>(HttpStatusCode.OK, JsonConvert.SerializeObject(respond));
                    }
                    else if (rc[0] == "Add OK")
                    {
                        respond.Add("success", true);
                        respond.Add("result", "New customer added!");
                        respond.Add("code", rc[1].Trim(charsToTrim));
                        return Request.CreateResponse<string>(HttpStatusCode.OK, JsonConvert.SerializeObject(respond));
                    }
                    else
                    {
                        respond.Add("success", false);
                        respond.Add("message", rc[0]);
                        return Request.CreateResponse<string>(HttpStatusCode.NotAcceptable, JsonConvert.SerializeObject(respond));
                    }
                }
                else{
                    respond.Add("success", false);
                    respond.Add("message", rc[0]);
                    return Request.CreateResponse<string>(HttpStatusCode.Unauthorized, JsonConvert.SerializeObject(respond));
                }
            }
            catch(Exception err){
                respond.Add("success", false);
                respond.Add("message", err);
                return Request.CreateResponse<string>(HttpStatusCode.InternalServerError, JsonConvert.SerializeObject(respond));
            }
        }

    }
}
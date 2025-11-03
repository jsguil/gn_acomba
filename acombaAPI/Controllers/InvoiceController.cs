using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

using acombaAPI.Models;
using acombaAPI.Class;
using Newtonsoft.Json;

namespace acombaAPI.Controllers
{
    public class InvoiceController : ApiController
    {
        private Token token = new Token();
        // POST api/<controller>
        [HttpPost]
        [Route("api/invoice")]
        public HttpResponseMessage InvoiceSale([FromBody]InvoiceModel value)
        {
            Dictionary<string, object> respond = new Dictionary<string, object>();
            try
            {
                var reqToken = Request.Headers.Authorization;
                string[] rc = token.Decode(reqToken.ToString());
                if (rc[0] == "OK")
                {

                    if (value.Code == null)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "Code needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }
                    if (value.Date == -1)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "Date needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }
                    if (value.ProductLines == null && value.GroupLines == null)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "ProductLines or GroupLines need to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }
                    if (value.QuantityLines == null)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "QuantityLines needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }
                    if (value.DescriptionLines == null)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "DescriptionLines needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }
                    if (value.PriceLines == null)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "PriceLines needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }

                    UserModel user = UserModel.stringToModel(rc[1]);
                    rc = value.startTransaction(value, user,"sale");
                    if (rc[0] == "OK")
                    {
                        respond.Add("success", true);
                        respond.Add("result", rc[1]);
                        return Request.CreateResponse<string>(HttpStatusCode.OK, JsonConvert.SerializeObject(respond));
                    }
                    else
                    {
                        respond.Add("success", false);
                        respond.Add("message", rc[0]);
                        return Request.CreateResponse<string>(HttpStatusCode.NotAcceptable, JsonConvert.SerializeObject(respond));
                    }
                }
                else
                {
                    respond.Add("success", false);
                    respond.Add("message", rc[0]);
                    return Request.CreateResponse<string>(HttpStatusCode.Unauthorized, JsonConvert.SerializeObject(respond));
                }
            }
            catch (Exception err)
            {
                respond.Add("success", false);
                respond.Add("message", err);
                return Request.CreateResponse<string>(HttpStatusCode.InternalServerError, JsonConvert.SerializeObject(respond));
            }
        }

        [HttpPost]
        [Route("api/order")]
        public HttpResponseMessage order([FromBody]InvoiceModel value)
        {
            Dictionary<string, object> respond = new Dictionary<string, object>();
            try
            {
                var reqToken = Request.Headers.Authorization;
                string[] rc = token.Decode(reqToken.ToString());
                if (rc[0] == "OK")
                {

                    if (value.Code == null)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "Code needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }
                    if (value.Date == -1)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "Date needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }
                    if (value.ProductLines == null && value.GroupLines == null)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "ProductLines or GroupLines need to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }
                    if (value.QuantityLines == null)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "QuantityLines needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }
                    if (value.DescriptionLines == null)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "DescriptionLines needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }
                    if (value.PriceLines == null)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "PriceLines needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }

                    UserModel user = UserModel.stringToModel(rc[1]);
                    value.IsOrder = 1;
                    rc = value.startTransaction(value, user, "sale");
                    if (rc[0] == "OK")
                    {
                        respond.Add("success", true);
                        respond.Add("result", rc[1]);
                        return Request.CreateResponse<string>(HttpStatusCode.OK, JsonConvert.SerializeObject(respond));
                    }
                    else
                    {
                        respond.Add("success", false);
                        respond.Add("message", rc[0]);
                        return Request.CreateResponse<string>(HttpStatusCode.NotAcceptable, JsonConvert.SerializeObject(respond));
                    }
                }
                else
                {
                    respond.Add("success", false);
                    respond.Add("message", rc[0]);
                    return Request.CreateResponse<string>(HttpStatusCode.Unauthorized, JsonConvert.SerializeObject(respond));
                }
            }
            catch (Exception err)
            {
                respond.Add("success", false);
                respond.Add("message", err);
                return Request.CreateResponse<string>(HttpStatusCode.InternalServerError, JsonConvert.SerializeObject(respond));
            }
        }

        [HttpPost]
        [Route("api/payment")]
        public HttpResponseMessage glpayment([FromBody]InvoiceModel value)
        {
            Dictionary<string, object> respond = new Dictionary<string, object>();
            try
            {
                var reqToken = Request.Headers.Authorization;
                string[] rc = token.Decode(reqToken.ToString());
                if (rc[0] == "OK")
                {

                    if (value.InvoiceCode == null)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "InvoiceCode needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }
                    if (value.Date == -1)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "Date needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }
                    if (value.PayType == null)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "PayType needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }
                    if (value.PayAmount == null)
                    {
                        respond.Add("success", false);
                        respond.Add("message", "PayAmount needs to be present.");
                        return Request.CreateResponse<string>(HttpStatusCode.BadRequest, JsonConvert.SerializeObject(respond));
                    }

                    UserModel user = UserModel.stringToModel(rc[1]);
                    rc[0] = InvoiceModel.startPayment(value, user);
                    if (rc[0] == "OK")
                    {
                        respond.Add("success", true);
                        respond.Add("result", "Payment completed!");
                        return Request.CreateResponse<string>(HttpStatusCode.OK, JsonConvert.SerializeObject(respond));
                    }
                    else
                    {
                        respond.Add("success", false);
                        respond.Add("message", rc[0]);
                        return Request.CreateResponse<string>(HttpStatusCode.NotAcceptable, JsonConvert.SerializeObject(respond));
                    }
                }
                else
                {
                    respond.Add("success", false);
                    respond.Add("message", rc[0]);
                    return Request.CreateResponse<string>(HttpStatusCode.Unauthorized, JsonConvert.SerializeObject(respond));
                }
            }
            catch (Exception err)
            {
                respond.Add("success", false);
                respond.Add("message", err);
                return Request.CreateResponse<string>(HttpStatusCode.InternalServerError, JsonConvert.SerializeObject(respond));
            }
        }
    }
}

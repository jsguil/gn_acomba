using AcoSDK;
using acombaAPI.Models;
using System.Configuration;

namespace acombaAPI.Class
{
    public class Acomba
    {

        public static string Signin(UserModel user, AcombaX acom = null)
        {
            string respond = "";
            int Error;
            int Version;
            string AcombaPath = @"" + ConfigurationManager.AppSettings["AcombaPath"];
            AcoSDKX MySdk = new AcoSDKX();
            string CompanyPath = @"" + ConfigurationManager.AppSettings["CompanyPath"] + user.enterprise;
            Version = MySdk.VaVersionSDK;
            Error = MySdk.Start(Version);
            User Usr = new User();
            bool newConnection = false;
            if (acom == null)
            {
                newConnection = true;
                acom = new AcombaX();
            }
            if (Error == 0)
            {
                Error = acom.CompanyExists(CompanyPath);
                if (Error != 0)
                {
                    Error = acom.OpenCompany(AcombaPath, CompanyPath);
                    if (Error == 0)
                    {
                        Usr.PKey_UsNumber = user.userName;
                        Error = Usr.FindKey(1, false);
                        if (Error == 0)
                        {
                            Error = acom.LogCurrentUser(Usr.Key_UsCardPos, user.password);
                            if (Error == 0)
                            {
                                respond = "OK";
                            }
                            else
                            {
                                respond = acom.GetErrorMessage(Error);
                            }
                        }
                        else
                        {
                            respond = acom.GetErrorMessage(Error);
                        }
                    }
                    else
                    {
                        respond = acom.GetErrorMessage(Error);
                    }
                }
                else
                {
                    respond = "Folder of the enterprise not valide";
                }
            }
            else
            {
                respond = acom.GetErrorMessage(Error);
            }
            if(newConnection){
                acom.CloseCompany();
            }
            return respond;
        }




    }
}
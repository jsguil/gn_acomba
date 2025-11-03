using acombaAPI.Class;
using System.Configuration;

namespace acombaAPI.Models
{
    public class GLDepositModel
    {
        public string Code;
        public string Reference;
        public string Description;
        public long Date;
        public double Amount;
        public int Mode;

        public GLDepositModel()
        {
            this.Date = -1;
            this.Amount = -1;
            this.Mode = -1;
        }

        public static string TransDepot(GLDepositModel model, UserModel user)
        {
            var sofware = ConfigurationManager.AppSettings["software"];
            if (sofware == "Acomba")
            {
                return AcoGLDeposit.TransDepot(model, user);
            }
            else
            {
                return "";
            }
        }

    }
}
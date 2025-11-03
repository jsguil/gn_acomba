using Newtonsoft.Json;
using acombaAPI.Class;

namespace acombaAPI.Models
{
    public class UserModel
    {
        public string userName { get; set; }
        public string password { get; set; }
        public string enterprise { get; set; }

        public static UserModel stringToModel(string json){
            var token = new Token();
            UserModel model = JsonConvert.DeserializeObject<UserModel>(json);
            model.userName = token.DecryptString(model.userName);
            model.password = token.DecryptString(model.password);
            model.enterprise = token.DecryptString(model.enterprise);
            return model;
        }
    }
}
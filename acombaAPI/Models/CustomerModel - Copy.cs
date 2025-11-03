using acombaAPI.Class;
using System.Configuration;


namespace acombaAPI.Models
{
    public class CustomerModel
    {
        public string Code { get; set; }
        public int Active { get; set; }
        public string Name { get; set; }
        public string SortKey { get; set; }
        public string Contact { get; set; }
        public string Address { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string Province { get; set; }
        public string Postal { get; set; }
        public string ZipCode { get; set; }
        public string Country { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneNumber2 { get; set; }
        public string PhoneNumberOther { get; set; }
        public string MobileNumber { get; set; }
        public string PhoneExtension { get; set; }
        public string FaxNumber { get; set; }
        public string[] PhoneCustomDescription { get; set; }
        public string[] PhoneCustomNumber { get; set; }
        public string[] PhoneCustomExtension { get; set; }
        public string MailAddress { get; set; }
        public string WebAddress { get; set; }
        public int EmailStatement { get; set; }
        public int Language { get; set; }
        public int MarginType { get; set; }
        public double MarginLimit { get; set; }
        public int PaymentCondition { get; set; }
        public int PaymentDay { get; set; }
        public int PaymentTerm { get; set; }
        public string TaxGroup { get; set; }
        public int TaxGroupInt { get; set; }
        public int Salesman { get; set; }
        public int Territory { get; set; }
        public int ReceivableAccount { get; set; }
        public string CurrencyCode { get; set; }
        public int OrderAllowed { get; set; }
        public long OpeningDate { get; set; }
        public string Comment { get; set; }
        public string InvoiceToCode { get; set; }
        public double DiscPercent { get; set; }
        public int DiscDay { get; set; }
        public int DiscNet { get; set; }
        public double CreditLimit { get; set; }
        public double CreditLimitHm { get; set; }
        public string DateFormat { get; set; }

        public CustomerModel()
        {
            this.Active = -1;
            this.Language = -1;
            this.EmailStatement = -1;
            this.PaymentCondition = -1;
            this.PaymentDay = -1;
            this.PaymentTerm = -1;
            this.TaxGroupInt = -1;
            this.Salesman = -1;
            this.Territory = -1;
            this.ReceivableAccount = -1;
            this.MarginType = -1;
            this.MarginLimit = -1;
            this.OrderAllowed = -1;
            this.OpeningDate = -1;
            this.DiscPercent = -1;
            this.DiscDay = -1;
            this.DiscNet = -1;
            this.CreditLimit = -1;
            this.CreditLimitHm = -1;
        }

        public static string[] SetCustomer(CustomerModel model, UserModel user)
        {
            var sofware = ConfigurationManager.AppSettings["software"];
            return AcoCustomer.SetCustomer(model, user);
        }

    }
}
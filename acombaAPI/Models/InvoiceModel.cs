using acombaAPI.Class;
using System.Configuration;


namespace acombaAPI.Models
{
    public class InvoiceModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string OrderNumber { get; set; }
        public string InvoiceCode { get; set; }
        public string InvoiceToCode { get; set; }
        public int DepotMode { get; set; }
        public double DepotAmount { get; set; }
        public long DepotDate { get; set; }
        public int IsOrder { get; set; }
        public int AcoOrder { get; set; }
        public string NoOrderClient { get; set; }
        public string Reference { get; set; }
        public string Description { get; set; }
        public long Date { get; set; }
        public long ExpirationDate { get; set; }
        public string Project { get; set; }
        public string TaxGroup { get; set; }
        public int IsShip { get; set; }
        public int Salesman { get; set; }
        public string ShipName { get; set; }
        public string ShipContact { get; set; }
        public string ShipAddress { get; set; }
        public string ShipPhone { get; set; }
        public string[] ShipAddressArray { get; set; }
        public string ShipCity { get; set; }
        public string ShipPostal { get; set; }
        public string ShipCountry { get; set; }
        public string BillName { get; set; }
        public string BillContact { get; set; }
        public string BillAddress { get; set; }
        public string BillPhone { get; set; }
        public string BillCity { get; set; }
        public string BillPostal { get; set; }
        public string BillCountry { get; set; }
        public long ShipAmount { get; set; }
        public long ShipDate { get; set; }
        public string[] ProductLines { get; set; }
        public int[] GroupLines { get; set; }
        public double[] QuantityLines { get; set; }
        public double[] OrderLines { get; set; }
        public string[] DescriptionLines { get; set; }
        public double[] PriceLines { get; set; }
        public double[] SalePriceLines { get; set; }
        public double[] AmountLines { get; set; }
        public string[] GroupTaxLines { get; set; }
        public string[] AccountLines { get; set; }
        public string[] FTaxLines { get; set; }
        public string[] PTaxLines { get; set; }
        public int[] PayType { get; set; }
        public string PayTypeStr { get; set; }
        public double[] PayAmount { get; set; }
        public string ChequeNumber { get; set; }
        public string NoEstimate { get; set; }
        public string Comment { get; set; }
        public string Language { get; set; }
        public string DateFormat { get; set; }

        public InvoiceModel()
        {
            this.IsShip = -1;
            this.Date = -1;
            this.DepotDate = -1;
            this.ExpirationDate = -1;
            this.Salesman = -1;
            this.ShipDate = -1;
            this.ShipAmount = -1;
            this.DepotMode = -1;
            this.DepotAmount = -1;
            this.IsOrder = -1;
        }

        public string[] startTransaction(InvoiceModel model, UserModel user, string type)
        {

            var sofware = ConfigurationManager.AppSettings["software"];
            if (sofware == "Acomba")
            {
                AcoInvoice invoice = new AcoInvoice();
                return invoice.startTransaction(model, user, type);
            }
            else
            {
                return new string[] { "Set sofware name Acomba", "" };
            }
        }

        static public string startPayment(InvoiceModel model, UserModel user)
        {
            return AcoInvoice.startPayment(model, user);
        }

        
    }
}
using System;

using AcoSDK;
using acombaAPI.Models;

namespace acombaAPI.Class
{

    public class AcoInvoice
    {
        private int FirstProductGroupAR { get; set; }
        private PriceLevel PriceLvl { get; set; }
        private int PriceList { get; set; }
        private double RateExchange { get; set; }
        private bool OkCustomerKeepsBO { get; set; }
        private CalcDiscountType TypeCostDiscount { get; set; }
        private int[] GrpDiscount { get; set; }
        private int[] TaxExceptionList { get; set; }
        private TTaxInfo[,] VTaxInfo { get; set; }
        private TTaxExempt[] TaxExemptedList { get; set; }

        public AcoInvoice()
        {
            TaxExceptionList = new int[9999];
        }

        public string[] startTransaction(InvoiceModel model, UserModel user, string type)
        {
            AcombaX acom = new AcombaX();
            string rc = Acomba.Signin(user, acom);
            string invoiceNumber = "";
            string[] array = new string[2];
            if (rc == "OK")
            {

                int Error = 0 ;

                Transaction transaction = new Transaction();

                bool modif = false;

                if (model.IsOrder == 1)
                {

                    transaction.PKey_InInvoiceType = (int)InvoicingType.ITp_Order;
                    transaction.PKey_InInvoiceNumber = model.OrderNumber;
                    Error = transaction.GetFromPrimaryKey();

                    if (Error == 0)
                    {
                        Error = transaction.ReserveCard(transaction.CardPos);
                        if(Error != 0)
                        {
                            Error = transaction.FreeCard();
                            //Error = transaction.ReserveCard(transaction.CardPos);
                        }
                        modif = true;
                    }

                }

                ControlCustomer controlCustomer = new ControlCustomer();
                ControlInv controlInv = new ControlInv();
                Tax tax = new Tax();

                if (!modif)
                {
                    transaction.BlankCard();
                    Error = 0;
                }

                //Recherche du client pour obtenir son CardPos
                if(Error == 0)
                {
                    if (type == "sale")
                    {
                        Error = controlCustomer.GetCard(1);
                    }
                }
 
                if (Error == 0)
                {

                    //Initialiser les propriéFype facture
                    transaction.InReference = model.Reference;
                    transaction.InDescription = model.Description;
                    transaction.InCurrentDay = 1;
                    transaction.InTransactionActive = 1;

                    DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(model.Date);
                    DateTime dateTime = dateTimeOffset.LocalDateTime;
                    transaction.InDate = dateTime;

                    if (model.ExpirationDate > -1)
                    {
                        dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(model.ExpirationDate);
                        dateTime = dateTimeOffset.LocalDateTime;
                        transaction.InDateMax = dateTime;
                    }

                    if (model.Project != null)
                    {
                        transaction.InProjectNumber = model.Project;
                    }
                    if (model.Description != null)
                    {
                        transaction.InReference = model.Reference;
                    }
                    if (model.Reference != null)
                    {
                        transaction.InDescription = model.Description;
                    }
                    if (model.InvoiceToCode != null)
                    {
                        transaction.InInvoicedToNumber = model.InvoiceToCode;
                    }

                    //Numéro du client associé à la facture
                    if (type == "sale")
                    {
                        if (model.IsOrder == 1)
                        {
                            transaction.InInvoiceType = InvoicingType.ITp_Order;
                        }
                        else{
                            transaction.InInvoiceType = InvoicingType.ITp_Invoice;
                        }
                        transaction.InCustomerSupplierCP = GetCustomerCardPos(model.Code);
                    }
                    else
                    {
                        transaction.InCustomerSupplierCP = 0;
                    }

                    if (transaction.InCustomerSupplierCP > 0)
                    {
                        if (type == "sale")
                        {
                            Error = GetCustomerInfo(transaction, model, controlCustomer, controlInv);
                        }

                        if (Error == 0)
                        {
                            transaction.TANumLines = 0;
                            Error = AddProducts(transaction, model, false);
                            if (Error == 0)
                            {
                                if (model.IsShip == 1)
                                {
                                    transaction.TANumLines += 1;
                                    transaction.set_ILLineNumber(transaction.TANumLines, 991);
                                    transaction.set_ILType(transaction.TANumLines, InvoicingLineType.IL_Shipping);
                                    if (model.ShipAmount <= 0)
                                    {
                                        transaction.set_ILTotalAmount(transaction.TANumLines, 0);
                                    }
                                    else
                                    {
                                        transaction.set_ILTotalAmount(transaction.TANumLines, model.ShipAmount);
                                    }


                                    if (type == "sale")
                                    {
                                        transaction.set_ILCharterCP(transaction.TANumLines, controlCustomer.get_CCARCharterCP(transaction.InReceivableOffset, 13));
                                        TaxExceptionList[transaction.TANumLines] = controlCustomer.get_CCARShippingTaxExceptionCP(transaction.InReceivableOffset);
                                    }
                                }

                                Error = CalculateTaxes(transaction, type, model);
                                if(model.IsOrder == 1)
                                {
                                    if (!modif)
                                    {
                                        transaction.PKey_InInvoiceType = (int)transaction.InInvoiceType;
                                        transaction.PKey_InReceivable = transaction.InReceivableOffset;
                                        transaction.PKey_InInvoiceNumber = model.OrderNumber;

                                        Error = transaction.ReserveCardNumber();
                                    }

                                }
                                if (Error == 0)
                                {
                                    if (type == "sale")
                                    {
                                        if (model.IsOrder == 1)
                                        {
                                            transaction.InInvoiceNumber = model.OrderNumber;
                                            if (modif)
                                            {
                                                Error = transaction.ModifyCard(true);
                                                if(Error != 0)
                                                {

                                                    transaction.FreeCardNumber();
                                                    transaction.FreeCard();
                                                    rc = acom.GetErrorMessage(Error);
                                                }
                                            }
                                            else
                                            {
                                                Error = transaction.AddCard();
                                            }
                                        }
                                        else
                                        {

                                            if (model.AcoOrder != 1)
                                            {
                                                if (model.OrderNumber != null)
                                                {
                                                    transaction.InAssociatedOrder = model.OrderNumber;
                                                }
                                                Error = transaction.AddCard();
                                            }
                                            else
                                            {
                                                var order = new Transaction();
                                                var OrderCardPos = GetOrderCPByNumber(model.OrderNumber);
                                                Error = order.ReserveCard(OrderCardPos);
                                                if (Error == 0)
                                                {
                                                    Error = transaction.OrderToInvoice(OrderCardPos);
                                                    order.FreeCard();
                                                }
                                            }
                                        }
                                        if (Error == 0)
                                        {
                                            if(model.IsOrder == 1)
                                            {
                                                if (model.DepotAmount > 0 && !modif)
                                                {
                                                    rc = addDepot(model, rc, acom, transaction);
                                                }
                                                else
                                                {
                                                    rc = "OK";
                                                }
                                                invoiceNumber = transaction.InInvoiceNumber;
                                            }
                                            else
                                            {
                                                controlCustomer.GetCard(1);
                                                invoiceNumber = controlCustomer.get_CCARInvoicePrefix(transaction.InReceivableOffset) + controlCustomer.get_CCARInvoiceNumber(0);
                                                var invoiceNumberForDepot = controlCustomer.get_CCARInvoiceNumber(0);
                                                //rc = "OK";
                                                if (model.AcoOrder == 1 && model.DepotAmount > 0)
                                                {
                                                    CustomerPayment payment = new CustomerPayment();
                                                    payment.CPCustomerCP = transaction.InCustomerSupplierCP;
                                                    payment.CPReceivable = transaction.InReceivableOffset;
                                                    payment.CPPaymentType = PaymentARType.PM_Payment;

                                                    if (model.DepotDate != -1)
                                                    {
                                                        dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(model.DepotDate);
                                                    }
                                                    else
                                                    {
                                                        dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(model.Date);
                                                    }

                                                    dateTime = dateTimeOffset.LocalDateTime;
                                                    payment.CPPaymentDate = dateTime;
                                                    payment.CPCurrentDay = -1;

                                                    var OrderCardPos = GetOrderCPByNumber(model.OrderNumber);
                                                    Error = payment.GetDepositBalance(OrderCardPos);
                                                    if (Error == 0)
                                                    {

                                                        /*if (model.DepotMode == 0)
                                                        {
                                                            payment.set_CPPaymentMode(1, PaymentARMode.PAR_ToReceive);
                                                        }
                                                        else if (model.DepotMode == 1)
                                                        {
                                                            payment.set_CPPaymentMode(1, PaymentARMode.PAR_Cash);
                                                        }
                                                        else if (model.DepotMode == 2)
                                                        {
                                                            payment.set_CPPaymentMode(1, PaymentARMode.PAR_DirectPayment);
                                                        }
                                                        else if (model.DepotMode == 3)
                                                        {
                                                            payment.set_CPPaymentMode(1, PaymentARMode.PAR_Check);
                                                        }
                                                        else if (model.DepotMode == 4)
                                                        {
                                                            payment.set_CPPaymentMode(1, PaymentARMode.PAR_Card1);
                                                        }
                                                        else if (model.DepotMode == 5)
                                                        {
                                                            payment.set_CPPaymentMode(1, PaymentARMode.PAR_Card2);
                                                        }
                                                        else if (model.DepotMode == 6)
                                                        {
                                                            payment.set_CPPaymentMode(1, PaymentARMode.PAR_Card3);
                                                        }
                                                        else if (model.DepotMode == 7)
                                                        {
                                                            payment.set_CPPaymentMode(1, PaymentARMode.PAR_Card4);
                                                        }
                                                        else if (model.DepotMode == 8)
                                                        {
                                                            payment.set_CPPaymentMode(1, PaymentARMode.PAR_Card5);
                                                        }
                                                        else if (model.DepotMode == 9)
                                                        {
                                                            payment.set_CPPaymentMode(1, PaymentARMode.PAR_Card6);
                                                        }*/

                                                       // payment.set_CPReceivedAmount(1, model.DepotAmount);

                                                        Invoicing invoicing = new Invoicing();

                                                        invoicing.Key_InInvoiceNumber = invoiceNumberForDepot;
                                                        invoicing.Key_InInvoiceType = InvoicingType.ITp_Invoice;
                
                                                        Error = invoicing.SearchKey(1, true);
                                                        if (Error == 0)
                                                        {
                                                            var cardPos = invoicing.CardPos;
                                                            var total = invoicing.InInvoiceTotal;
                                                            //payment.set_CPReceivedAmount(1, model.DepotAmount);
                                                            payment.set_CPPaymentMode(1, PaymentARMode.PAR_ToReceive);
                                                            payment.set_CPReceivedAmount(1, invoicing.InInvoiceTotal - model.DepotAmount);
                                                            Error = payment.AddInvoicingPayment(cardPos, OrderCardPos, model.DepotAmount);
                                                            if (Error == 0)
                                                            {
                                                                rc = "OK";
                                                            }
                                                            else
                                                            {
                                                                rc = acom.GetErrorMessage(Error);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            rc = acom.GetErrorMessage(Error);
                                                        }
                                                    }
                                                    else
                                                    {
                                                        rc = acom.GetErrorMessage(Error);
                                                    }
                                                }
                                                else
                                                {
                                                    rc = "OK";
                                                }
                                            }

                                        }
                                        else
                                        {
                                            if (model.IsOrder == 1)
                                            {
                                                transaction.FreeCardNumber();
                                            }
                                            rc = acom.GetErrorMessage(Error);
                                        }
                                    }
                                }
                                else
                                {
                                    rc = acom.GetErrorMessage(Error);
                                }
                            }
                            else
                            {
                                rc = acom.GetErrorMessage(Error);
                            }
                        }
                        else
                        {
                            rc = acom.GetErrorMessage(Error);
                        }

                    }
                    else
                    {
                        rc = "this Supplier doesn't exist.";
                    }

                }
                else
                {
                    rc = acom.GetErrorMessage(Error);
                }
            }

            acom.CloseCompany();
            array[0] = rc;
            array[1] = invoiceNumber;
            return array;
        }

        private int CalculateTaxes(Transaction transaction, string type, InvoiceModel model)
        {
            Tax029 tax = new Tax029();
            TaxGroup taxGroup = new TaxGroup();
            int Error = 0;
            int noLine;
            int IndexLine;
            double taxable;
            double totalTax;
            string[] noExemption = new string[5];

            if (transaction.InTaxGroupCP > 0 && transaction.TANumLines > 0)
            {
                Error = taxGroup.GetCard(transaction.InTaxGroupCP);
                if (Error == 0)
                {
                    IndexLine = transaction.TANumLines;
                    noLine = transaction.get_ILLineNumber(transaction.TANumLines);

                    if (noLine < 991)
                    {
                        noLine = 990;
                    }

                    for (int count = 0; count < 5; count++)
                    {
                        noExemption[count] = "";
                    }

                    if (type == "sale")
                    {
                        for (int count = 0; count < 5; count++)
                        {
                            for (int count2 = 0; count2 < 5; count2++)
                            {
                                if (taxGroup.get_TGTaxCP(count + 1) == TaxExemptedList[count2].TExTaxCP && TaxExemptedList[count2].TExTaxNo != null)
                                {
                                    noExemption[count] = TaxExemptedList[count2].TExTaxNo;
                                }
                            }
                        }
                    }

                    for (int count = 1; count <= transaction.TANumLines; count++)
                    {
                        if (transaction.get_ILLineNumber(count) < 991 && TaxExceptionList[count - 1] == 0)
                        {
                            this.TaxExceptionList[count - 1] = GetGroupTaxExceptionAR(transaction.ILProductGroupCP[count]);
                        }
                    }

                    VTaxInfo = new TTaxInfo[999, 5];
                    for (int count = 0; count < 999; count++)
                    {
                        for (int count2 = 0; count2 < 5; count2++)
                        {
                            VTaxInfo[count, count2] = new TTaxInfo();
                            VTaxInfo[count, count2].TEType = 0;
                            VTaxInfo[count, count2].TEAmount = 0;
                            VTaxInfo[count, count2].TERate = 0;
                        }
                    }

                    for (int count = 0; count < transaction.TANumLines; count++)
                    {
                        for (int count2 = 0; count2 < 5; count2++)
                        {
                            VTaxInfo[count, count2].TEType = taxGroup.TGTaxType[count2 + 1];
                            VTaxInfo[count, count2].TEAmount = taxGroup.TGFixedAmount[count2 + 1];
                            VTaxInfo[count, count2].TERate = taxGroup.TGDefaultTaxRate[count2 + 1];
                            GetTaxExceptionInfo(TaxExceptionList[count], taxGroup.TGTaxCP[count2 + 1], VTaxInfo[count, count2]);
                            transaction.set_ILTaxLineRate(count + 1, count2 + 1, VTaxInfo[count, count2].TERate);
                        }
                    }

                    for (int count = 0; count < 5; count++)
                    {
                        if (taxGroup.TGTaxCP[count + 1] > 0)
                        {
                            Error = tax.GetCard(taxGroup.TGTaxCP[count + 1]);
                            if (Error == 0)
                            {
                                IndexLine += 1;
                                noLine += 1;

                                transaction.ILType[IndexLine] = InvoicingLineType.IL_Tax;
                                transaction.ILProductNumber[IndexLine] = tax.TaNumber;
                                transaction.ILLineNumber[IndexLine] = noLine;
                                transaction.ILProductCP[IndexLine] = taxGroup.TGTaxCP[count + 1];
                                transaction.ILTotalAmount[IndexLine] = 0;

                                if (noExemption[count] == "")
                                {
                                    transaction.ILCharterCP[IndexLine] = taxGroup.TGCollectedTaxesCharterCP[count + 1];
                                }
                                else
                                {
                                    transaction.ILDescription[IndexLine] = noExemption[count];
                                    for (int count2 = 0; count2 < transaction.TANumLines; count2++)
                                    {
                                        transaction.set_ILTaxLineRate(count2 + 1, count + 1, 0);
                                    }
                                }
                            }

                            if (noExemption[count] == "")
                            {
                                for (int count2 = 0; count2 < transaction.TANumLines; count2++)
                                {
                                    if (transaction.ILLineNumber[count2 + 1] < 991)
                                    {
                                        taxable = transaction.ILSellingPrice[count2 + 1];
                                        //taxable = transaction.ILTotalAmount[count2 + 1];
                                    }
                                    else
                                    {
                                        taxable = transaction.ILTotalAmount[count2 + 1];
                                    }

                                    for (int count3 = 0; count3 < (count - 1); count3++)
                                    {
                                        if (VTaxInfo[count2, count3].TEType == TaxType.TT_TaxableTax || VTaxInfo[count2, count3].TEType == TaxType.TT_TaxableFixedAmount)
                                        {
                                            taxable = taxable + transaction.get_ILUnitTaxAmount(count2 + 1, count3 + 1);
                                        }
                                    }

                                    if (transaction.ILLineNumber[count2 + 1] < 991)
                                    {
                                        if (model.IsOrder == 1)
                                        {
                                            taxable = taxable * model.OrderLines[count2];
                                        }
                                        else
                                        {
                                            taxable = taxable * model.QuantityLines[count2];
                                        }
                                    }

                                    if (VTaxInfo[count2, count].TEType == TaxType.TT_FixedAmount || VTaxInfo[count2, count].TEType == TaxType.TT_TaxableFixedAmount)
                                    {
                                        if (model.IsOrder == 1)
                                        {
                                            totalTax = SymbolOf(model.OrderLines[count2] * VTaxInfo[count2, count].TEAmount);
                                        }
                                        else
                                        {
                                            totalTax = SymbolOf(model.QuantityLines[count2] * VTaxInfo[count2, count].TEAmount);
                                        }
                                    }
                                    else
                                    {
                                        totalTax = (tax.TaCompleteTaxRate[transaction.get_ILTaxLineRate(count2 + 1, count + 1)] / 100) * taxable;
                                    }

                                    if (transaction.ILLineNumber[count2 + 1] < 991 && transaction.ILInvoicedQty[count2 + 1] != 0)
                                    {
                                        if (model.IsOrder == 1)
                                        {
                                            transaction.set_ILUnitTaxAmount(count2 + 1, count + 1, totalTax / model.OrderLines[count2]);
                                        }
                                        else
                                        {
                                            transaction.set_ILUnitTaxAmount(count2 + 1, count + 1, totalTax / model.QuantityLines[count2]);
                                        }
                                    }
                                    else
                                    {
                                        transaction.set_ILUnitTaxAmount(count2 + 1, count + 1, totalTax);
                                    }

                                    transaction.ILTotalAmount[IndexLine] = transaction.ILTotalAmount[IndexLine] + totalTax;
                                }
                            }
                        }
                    }
                    transaction.TANumLines = IndexLine;
                }
            }

            return Error;

        }

        static public string startPayment(InvoiceModel model, UserModel user)
        {
            AcombaX acom = new AcombaX();
            string rc = Acomba.Signin(user, acom);
            string[] array = new string[2];
            if (rc == "OK")
            {

                int Error = 0;

                Invoicing invoicing = new Invoicing();
                Customer costo = new Customer();
                CustomerPayment payment = new CustomerPayment();

                //Recherche du client pour obtenir son CardPos

                invoicing.Key_InInvoiceNumber = model.InvoiceCode;
                invoicing.Key_InInvoiceType = InvoicingType.ITp_Invoice;
                Error = invoicing.SearchKey(1, true);
                if (Error == 0)
                {
                    payment.CPCustomerCP = invoicing.InCustomerSupplierCP;
                    payment.CPReceivable = invoicing.InReceivableOffset;
                    payment.CPPaymentType = PaymentARType.PM_Payment;

                    DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(model.Date);
                    DateTime dateTime = dateTimeOffset.LocalDateTime;
                    payment.CPPaymentDate = dateTime;
                    payment.CPCurrentDay = -1;

                    for (int count = 0; count < model.PayType.Length; count++)
                    {
                        if (model.PayType[count] == 0)
                        {
                            payment.set_CPPaymentMode(count + 1, PaymentARMode.PAR_ToReceive);
                        }
                        else if (model.PayType[count] == 1)
                        {
                            payment.set_CPPaymentMode(count + 1, PaymentARMode.PAR_Cash);
                        }
                        else if (model.PayType[count] == 2)
                        {
                            payment.set_CPPaymentMode(count + 1, PaymentARMode.PAR_DirectPayment);
                        }
                        else if (model.PayType[count] == 3)
                        {
                            payment.set_CPPaymentMode(count + 1, PaymentARMode.PAR_Check);
                        }
                        else if (model.PayType[count] == 4)
                        {
                            payment.set_CPPaymentMode(count + 1, PaymentARMode.PAR_Card1);
                        }
                        else if (model.PayType[count] == 5)
                        {
                            payment.set_CPPaymentMode(count + 1, PaymentARMode.PAR_Card2);
                        }
                        else if (model.PayType[count] == 6)
                        {
                            payment.set_CPPaymentMode(count + 1, PaymentARMode.PAR_Card3);
                        }
                        else if (model.PayType[count] == 7)
                        {
                            payment.set_CPPaymentMode(count + 1, PaymentARMode.PAR_Card4);
                        }
                        else if (model.PayType[count] == 8)
                        {
                            payment.set_CPPaymentMode(count + 1, PaymentARMode.PAR_Card5);
                        }
                        else if (model.PayType[count] == 9)
                        {
                            payment.set_CPPaymentMode(count + 1, PaymentARMode.PAR_Card6);
                        }

                        payment.set_CPReceivedAmount(count + 1, model.PayAmount[count]);
                    }

                    Error = payment.AddInvoicingPayment(invoicing.CardPos, 0, 0);
                    if (Error == 0)
                    {
                        rc = "OK";
                    }
                    else
                    {
                        rc = acom.GetErrorMessage(Error);
                    }
                }
                else
                {
                    rc = acom.GetErrorMessage(Error);
                }
            }

            acom.CloseCompany();
            return rc;
        }



        private int AddProducts(Transaction transaction, InvoiceModel model, bool DiscountAllowed)
        {
            int Error = 0;
            for (int count = 0; count < model.ProductLines.Length; count++)
            {
                Product product = new Product();
                product.BlankKey();
                product.PKey_PrNumber = model.ProductLines[count];

                /*if (model.ProductLines[count] != ""){
                    Error = product.FindKey(1, true);
                }*/
                if (Error == 0)
                {
                    transaction.TANumLines = transaction.TANumLines + 1;
                    transaction.set_ILLineNumber(transaction.TANumLines, transaction.TANumLines);
                    if(model.IsOrder == 1)
                    {
                        transaction.set_ILType(transaction.TANumLines, InvoicingLineType.IL_Order);
                    }
                    else
                    {
                        transaction.set_ILType(transaction.TANumLines, InvoicingLineType.IL_Invoice);
                    }
                    
                    if (model.ProductLines[count] != "")
                    {
                        //transaction.set_ILProductCP(transaction.TANumLines, product.Key_PrCardPos);
                        transaction.set_ILProductNumber(transaction.TANumLines, model.ProductLines[count]);
                        //transaction.set_ILProductGroupCP(transaction.TANumLines, product.PrProductGroupCP);
                    }
                    if(model.GroupLines[count] != -1)
                    {
                        transaction.set_ILProductGroupNumber(transaction.TANumLines, model.GroupLines[count]);
                    }
                    else
                    {
                        transaction.set_ILProductGroupCP(transaction.TANumLines, 1);
                    }
                    transaction.set_ILPriceBeforeDiscount(transaction.TANumLines, model.PriceLines[count]);
                    transaction.set_ILSellingPrice(transaction.TANumLines, model.SalePriceLines[count]);
                    transaction.set_ILDescription(transaction.TANumLines, model.DescriptionLines[count]);
                    transaction.set_ILOrderedQty(transaction.TANumLines, model.OrderLines[count]);
                    transaction.set_ILInvoicedQty(transaction.TANumLines, model.QuantityLines[count]);

                    if (DiscountAllowed)
                    {
                        int grpEnr = 0;
                        if (model.ProductLines[count] != "")
                        {
                            grpEnr = transaction.get_ILProductGroupCP(transaction.TANumLines);
                        }
                        double price = transaction.get_ILPriceBeforeDiscount(transaction.TANumLines);
                        double prc;
                        double esc = 0;

                        if (grpEnr >= 1 && grpEnr <= 9999)
                        {
                            if (this.PriceLvl >= PriceLevel.PL_Min && this.PriceLvl <= PriceLevel.PL_Max)
                            {
                                prc = GrpDiscount[grpEnr] / 10000;

                                if (this.PriceLvl == PriceLevel.PL_AverageCost || this.PriceLvl == PriceLevel.PL_LastCost || this.PriceLvl == PriceLevel.PL_NextCost)
                                {

                                    switch (this.TypeCostDiscount)
                                    {
                                        case CalcDiscountType.CDT_Additionnal:
                                            esc = prc * price;
                                            break;
                                        case CalcDiscountType.CDT_ProfitOnCostPrice:
                                            esc = -(price * prc);
                                            break;
                                        case CalcDiscountType.CDT_ProfitOnSalePrice:
                                            if (prc == 1)
                                            {
                                                GrpDiscount[grpEnr] = 9999;
                                                prc = 0.9999;
                                            }
                                            esc = -((price / (1 - prc)) - price);
                                            break;
                                        default:
                                            break;
                                    }
                                }
                                else
                                {
                                    esc = prc * price;
                                }
                            }
                        }

                        transaction.set_ILDiscountPercent(transaction.TANumLines, GrpDiscount[grpEnr]);
                        transaction.set_ILSellingPrice(transaction.TANumLines, price - esc);
                    }

                    if (model.ProductLines[count] != "" && product.PrProductTaxException != 0)
                    {

                        TaxExceptionList[transaction.TANumLines] = product.PrTaxExceptionCP;
                    }

                }
                else
                {
                    break;
                }

            }

            return Error;
        }

        private int GetCustomerInfo(Transaction transaction, InvoiceModel model, ControlCustomer controlCustomer, ControlInv controlInv)
        {
            int Error;
            Customer custo = new Customer();

            //Consultation de la fiche du client
            Error = custo.GetCard(transaction.InCustomerSupplierCP);
            if (Error == 0)
            {

                if (model.Salesman != -1)
                {
                    transaction.InSalesRepNumber = model.Salesman;
                }
                else
                {
                    transaction.InSalesRepCP = custo.CuSalesRepCP;
                }

                transaction.InTerritoryCP = custo.CuTerritoryCP;
                transaction.InShippingCP = custo.CuShippingCP;
                transaction.InCustomerLanguage = custo.CuLanguage;
                transaction.InReceivableOffset = custo.CuReceivable;

                GetCustomerTermInfo(transaction, custo.CuTermCP);

                GetCustomerDiscountInfo(custo.CuDiscountCP);
                PriceLvl = custo.CuPriceLevel;
                PriceList = (int)controlCustomer.get_CCARPriceListToUse(transaction.InReceivableOffset);

                if (PriceList != 0 && controlInv.get_CIPriceListActive(PriceList) != 0)
                {
                    RateExchange = controlInv.get_CIPriceListRate(PriceList);
                }
                else
                {
                    RateExchange = 1;
                }

                OkCustomerKeepsBO = (custo.CuBoAllowed != 0);

                this.TaxExemptedList = new TTaxExempt[5];
                for (int count = 0; count < 5; count++)
                {
                    this.TaxExemptedList[count] = new TTaxExempt();
                }

                for (int count = 0; count < 5; count++)
                {
                    TaxExemptedList[count].TExTaxCP = custo.get_CuExemptedTaxCP(count + 1);
                    TaxExemptedList[count].TExTaxNo = custo.get_CuExemptionNumber(count + 1);
                }

                if (model.InvoiceToCode != null)
                {
                    custo.BlankCard();
                    custo.PKey_CuNumber = model.InvoiceToCode;
                    Error = custo.FindKey(1, true);
                }

                if (Error == 0)
                {
                    if (model.BillAddress != null)
                    {
                        transaction.InName = model.BillName;
                        transaction.InCareOf = model.BillContact;
                        transaction.InAddress = model.BillAddress;
                        transaction.InCity = model.BillCity;
                        transaction.InPostalCode = model.BillPostal;
                        transaction.InISOCountryCode = model.BillCountry;
                        transaction.InPhoneNumber[PhoneType.Ph_Number] = model.BillPhone;
                    }
                    else
                    {
                        transaction.InName = custo.CuName;
                        transaction.InCareOf = custo.CuCareOf;
                        transaction.InAddress = custo.CuAddress;
                        transaction.InCity = custo.CuCity;
                        transaction.InPostalCode = custo.CuPostalCode;
                        transaction.InISOCountryCode = custo.CuISOCountryCode;
                        transaction.InPhoneNumber[PhoneType.Ph_Number] = custo.CuPhoneNumber[PhoneType.Ph_Number];
                    }

                    transaction.set_InPhoneDescription(PhoneType.Ph_Number, custo.get_CuPhoneDescription(PhoneType.Ph_Number));
                    transaction.set_InPhoneDescription(PhoneType.Ph_Fax, custo.get_CuPhoneDescription(PhoneType.Ph_Fax));
                    transaction.set_InPhoneDescription(PhoneType.Ph_User1, custo.get_CuPhoneDescription(PhoneType.Ph_User1));
                    transaction.set_InPhoneDescription(PhoneType.Ph_User2, custo.get_CuPhoneDescription(PhoneType.Ph_User2));

                }

                if (model.TaxGroup == null)
                {
                    transaction.InTaxGroupCP = custo.CuTaxGroupCP;

                    if (transaction.InTaxGroupCP == 0)
                    {
                        transaction.InTaxGroupCP = controlCustomer.get_CCARTaxGroupCP(custo.CuReceivable);
                    }
                }
                else
                {
                    TaxGroup tax = new TaxGroup();
                    tax.BlankCard();
                    tax.PKey_TGNumber = model.TaxGroup;

                    Error = tax.FindKey(1, false);
                    if (Error == 0)
                    {
                        transaction.InTaxGroupCP = tax.Key_TGCardPos;
                    }
                }

                if (model.IsShip == 1)
                {
                    if (model.ShipContact != null)
                    {
                        transaction.InShipCareOf = model.ShipContact;
                    }
                    else
                    {
                        transaction.InShipCareOf = custo.CuCareOf;
                    }

                    if (model.ShipName != null)
                    {
                        transaction.InShipName = model.ShipName;
                    }
                    else
                    {
                        transaction.InShipName = custo.CuName;
                    }

                    if (model.ShipAddress != null)
                    {
                        transaction.InShipAddress = model.ShipAddress;
                    }
                    else
                    {
                        transaction.InShipAddress = custo.CuAddress;
                    }

                    if (model.ShipCity != null)
                    {
                        transaction.InShipCity = model.ShipCity;
                    }
                    else
                    {
                        transaction.InShipCity = custo.CuCity;
                    }

                    if (model.ShipPostal != null)
                    {
                        transaction.InShipPostalCode = model.ShipPostal;
                    }
                    else
                    {
                        transaction.InShipPostalCode = custo.CuPostalCode;
                    }

                    if (model.ShipCountry != null)
                    {
                        transaction.InShipISOCountryCode = model.ShipCountry;
                    }
                    else
                    {
                        transaction.InShipISOCountryCode = custo.CuISOCountryCode;
                    }

                    if (model.ShipPhone != null)
                    {
                        transaction.InShipPhoneNumber[PhoneType.Ph_Number] = model.ShipPhone;
                    }
                    else
                    {
                        transaction.InShipPhoneNumber[PhoneType.Ph_Number] = custo.CuPhoneNumber[PhoneType.Ph_Number];
                    }


                }
            }
            return Error;
        }

        private int GetSupplierInfo(Transaction transaction, InvoiceModel model, ControlInv controlInv)
        {
            int Error;
            Supplier supplier = new Supplier();

            //Consultation de la fiche du client
            Error = supplier.GetCard(transaction.InCustomerSupplierCP);
            if (Error == 0)
            {
                transaction.InCustomerLanguage = supplier.SuLanguage;
                transaction.InReceivableOffset = supplier.SuReceivable;

                //GetCustomerTermInfo(transaction, supplier.SuPaymentTermCP);

                //GetCustomerDiscountInfo(supplier.SuD);
                //PriceLevel = (int)supplier.SuPr;
                /*PriceList = (int)controlCustomer.get_CCARPriceListToUse(transaction.InReceivableOffset);

                if (PriceList != 0 && controlInv.get_CIPriceListActive(PriceList) != 0)
                {
                    RateExchange = controlInv.get_CIPriceListRate(PriceList);
                }
                else
                {
                    RateExchange = 1;
                }*/

                //OkCustomerKeepsBO = (supplier.SuB != 0);

                /*this.TaxExemptedList = new TTaxExempt[5];
                for (int count = 0; count < 1; count++)
                {
                    TaxExemptedList[count].TExTaxCP = supplier.SuTaxExceptionCP;
                    TaxExemptedList[count].TExTaxNo = supplier.SuTaxExceptionNumber;
                }*/

                if (model.InvoiceToCode != null)
                {
                    Customer custo = new Customer();
                    custo.BlankCard();
                    custo.PKey_CuNumber = model.InvoiceToCode;
                    Error = custo.FindKey(1, true);
                

                    if (Error == 0)
                    {
                        transaction.InName = custo.CuName;
                        transaction.InCareOf = custo.CuCareOf;
                        transaction.InAddress = custo.CuAddress;
                        transaction.InCity = custo.CuCity;
                        transaction.InPostalCode = custo.CuPostalCode;
                        transaction.InISOCountryCode = custo.CuISOCountryCode;
                        transaction.InPhoneNumber[PhoneType.Ph_Number] = custo.CuPhoneNumber[PhoneType.Ph_Number];

                        transaction.set_InPhoneDescription(PhoneType.Ph_Number, custo.get_CuPhoneDescription(PhoneType.Ph_Number));
                        transaction.set_InPhoneDescription(PhoneType.Ph_Fax, custo.get_CuPhoneDescription(PhoneType.Ph_Fax));
                        transaction.set_InPhoneDescription(PhoneType.Ph_User1, custo.get_CuPhoneDescription(PhoneType.Ph_User1));
                        transaction.set_InPhoneDescription(PhoneType.Ph_User2, custo.get_CuPhoneDescription(PhoneType.Ph_User2));

                    }
                }

                if (model.TaxGroup == null)
                {
                    transaction.InTaxGroupCP = supplier.SuTaxGroupCP;
                }
                else
                {
                    Tax tax = new Tax();
                    tax.BlankCard();
                    tax.PKey_TaNumber = model.TaxGroup;

                    Error = tax.FindKey(1, false);
                    if (Error == 0)
                    {
                        transaction.InTaxGroupCP = tax.Key_TaCardPos;
                    }
                }

                if (model.IsShip == 1)
                {
                    if (model.ShipContact != null)
                    {
                        transaction.InShipCareOf = model.ShipContact;
                    }

                    if (model.ShipName != null)
                    {
                        transaction.InShipName = model.ShipName;
                    }

                    if (model.ShipAddress != null)
                    {
                        transaction.InShipAddress = model.ShipAddress;
                    }

                    if (model.ShipCity != null)
                    {
                        transaction.InShipCity = model.ShipCity;
                    }

                    if (model.ShipPostal != null)
                    {
                        transaction.InShipPostalCode = model.ShipPostal;
                    }

                    if (model.ShipCountry != null)
                    {
                        transaction.InShipISOCountryCode = model.ShipCountry;
                    }

                    if (model.ShipPhone != null)
                    {
                        transaction.InShipPhoneNumber[PhoneType.Ph_Number] = model.ShipPhone;
                    }

                }
            }
            return Error;
        }

        private static int GetCustomerTermInfo(Transaction transaction, int cardPos)
        {
            int Error;
            CustomerTerm term = new CustomerTerm();

            //Consultation de la fiche du client
            Error = term.GetCard(cardPos);
            if (Error == 0)
            {
                transaction.InTermType = term.CTType;
                transaction.InTermPercent = term.CTPercent;
                transaction.InTermDescription = term.CTDescription;
                transaction.InNumberOfDays = term.CTNumberOfDays;
                transaction.InDueDays = term.CTDueDays;
                transaction.InNumberOfPayments = term.CTNumberOfPayments;
                transaction.InPeriodicity = term.CTPeriodicity;
                transaction.InDaysBetweenPayments = term.CTDaysBetweenPayments;
                transaction.InFirstPayment = term.CTFirstPayment;
                transaction.InNumberOfSchedules = term.CTNumberOfSchedules;
                for (int count = 0; count < term.CTNumberOfSchedules; count++)
                {
                    transaction.set_InScheduleDate(count + 1, term.get_CTScheduleDate(count + 1));
                    transaction.set_InSchedulePercent(count + 1, term.get_CTSchedulePercent(count + 1));
                }
                transaction.InEqualPayments = term.CTEqualPayments;
            }
            return Error;
        }

        private int GetGroupTaxExceptionAR(int cardPos)
        {
            ProductGroup productGroup = new ProductGroup();
            int Error;

            if (cardPos > 0)
            {
                Error = productGroup.GetCard(cardPos);
                if (Error == 0)
                {
                    return productGroup.PGTaxExceptionCP;
                }
            }

            return 0;
        }

        private int SymbolOf(double nbr)
        {
            if (nbr < 0)
            {
                return -1;
            }
            return 1;
        }

        private void GetTaxExceptionInfo(int cardPos, int taxCP, TTaxInfo taxInfo)
        {
            TaxException taxExeption = new TaxException();
            int Error;

            if (cardPos > 0)
            {
                Error = taxExeption.GetCard(cardPos);
                if (Error == 0)
                {
                    for (int count = 1000; count > 0; count--)
                    {
                        if (taxExeption.TETaxBaseCP[count] != taxCP)
                        {
                            taxInfo.TEType = taxExeption.TETaxType[count];
                            taxInfo.TERate = taxExeption.TETaxRateLine[count];
                            taxInfo.TEAmount = taxExeption.TETaxAmount[count];
                        }
                    }
                }

            }

        }

        private int GetCustomerDiscountInfo(int cardPos)
        {
            int Error = 0;
            Discount discount = new Discount();

            if (cardPos > 0)
            {
                this.TypeCostDiscount = 0;

                this.GrpDiscount = new int[9999];
                for (int count = 0; count < 9999; count++)
                {
                    GrpDiscount[count] = 0;
                }

                Error = discount.GetCard(cardPos);
                if (Error == 0)
                {
                    TypeCostDiscount = discount.DiCostDiscount;

                    for (int count = 0; count < 9999; count++)
                    {
                        if (discount.get_DiProductGroupDiscountActive(count + 1) != 0)
                        {
                            GrpDiscount[count] = discount.get_DiProductGroupDiscount(count + 1);
                        }
                        else
                        {
                            GrpDiscount[count] = discount.get_DiProductGroupDiscount(0);
                        }
                    }
                }
            }

            return Error;
        }

        private static int GetCustomerCardPos(string number)
        {
            int Error;
            int cardPos;
            Customer custo = new Customer();

            //Initialiser la propriété PKey_CuNumber
            custo.PKey_CuNumber = number;

            Error = custo.FindKey(1, false);
            if (Error == 0)
            {
                cardPos = custo.Key_CuCardPos;
            }
            else
            {
                cardPos = 0;
            }

            return cardPos;
        }

        private static int GetSupplierCardPos(string number)
        {
            int Error;
            int cardPos;
            Supplier supplier = new Supplier();

            //Initialiser la propriété PKey_CuNumber
            supplier.PKey_SuNumber = number;

            Error = supplier.FindKey(1, false);
            if (Error == 0)
            {
                cardPos = supplier.Key_SuCardPos;
            }
            else
            {
                cardPos = 0;
            }

            return cardPos;
        }

        private static int GetProductCardPos(string number)
        {
            int Error;
            int cardPos;
            Supplier supplier = new Supplier();

            //Initialiser la propriété PKey_CuNumber
            supplier.PKey_SuNumber = number;

            Error = supplier.FindKey(1, false);
            if (Error == 0)
            {
                cardPos = supplier.Key_SuCardPos;
            }
            else
            {
                cardPos = 0;
            }

            return cardPos;
        }

        public string addDepot(InvoiceModel model, string rc, AcombaX acom, Transaction trans)
        {
            ControlCustomer controlCustomer = new ControlCustomer();
            TransAR transAR = new TransAR();
            Customer custo = new Customer();

            int Error;

            Error = controlCustomer.GetCard(1);
            if (Error == 0)
            {
                transAR.BlankCard();
                custo.PKey_CuNumber = model.Code;
                Error = custo.FindKey(1, true);
                if (Error == 0)
                {
                    transAR.InCustomerSupplierCP = custo.Key_CuCardPos;
                    transAR.InReceivableOffset = custo.CuReceivable;
                    transAR.PKey_InTransactionType = TransARType.TA_Deposit;
                    transAR.PKey_InReceivableOffset = transAR.InReceivableOffset;
                    transAR.InTransactionType = transAR.PKey_InTransactionType;
                    transAR.InReference = model.Reference;
                    transAR.TANumPosts = 1;
                    transAR.InOrderCP = GetOrderCPByNumber(trans.PKey_InInvoiceNumber);

                    if (model.DepotMode == 0)
                    {
                        transAR.InDepositPaymentMode = PaymentARMode.PAR_ToReceive;
                    }
                    else if (model.DepotMode == 1)
                    {
                        transAR.InDepositPaymentMode = PaymentARMode.PAR_Cash;
                    }
                    else if (model.DepotMode == 2)
                    {
                        transAR.InDepositPaymentMode = PaymentARMode.PAR_DirectPayment;
                    }
                    else if (model.DepotMode == 3)
                    {
                        transAR.InDepositPaymentMode = PaymentARMode.PAR_Check;
                    }
                    else if (model.DepotMode == 4)
                    {
                        transAR.InDepositPaymentMode = PaymentARMode.PAR_Card1;
                    }
                    else if (model.DepotMode == 5)
                    {
                        transAR.InDepositPaymentMode = PaymentARMode.PAR_Card2;
                    }
                    else if (model.DepotMode == 6)
                    {
                        transAR.InDepositPaymentMode = PaymentARMode.PAR_Card3;
                    }
                    else if (model.DepotMode == 7)
                    {
                        transAR.InDepositPaymentMode = PaymentARMode.PAR_Card4;
                    }
                    else if (model.DepotMode == 8)
                    {
                        transAR.InDepositPaymentMode = PaymentARMode.PAR_Card5;
                    }
                    else if (model.DepotMode == 9)
                    {
                        transAR.InDepositPaymentMode = PaymentARMode.PAR_Card6;
                    }

                    transAR.InTransactionTotal = model.DepotAmount;

                    DateTimeOffset dateTimeOffset;
                    if (model.DepotDate != -1)
                    {
                        dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(model.DepotDate);
                    }
                    else
                    {
                        dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(model.Date);
                    }
                    DateTime dateTime = dateTimeOffset.LocalDateTime;
                    transAR.InDate = dateTime;

                    transAR.InCurrentDay = 1;


                    trans.BlankCard();
                    Error = trans.ReserveCard(transAR.InOrderCP);
                    if (Error == 0)
                    {
                        trans.InDepositIsPresent = 1;

                        for (var i = 0; i < model.PriceLines.Length; i++)
                        {
                            trans.ILDepositPresent[i] = 1;

                        }
                        Error = transAR.AddDeposit(0);
                        if (Error == 0)
                        {
                            Error = trans.ModifyOrder(transAR.InOrderCP, true);
                            if (Error == 0)
                            {
                                rc = "OK";
                            }
                            else
                            {
                                trans.FreeCard();
                                rc = acom.GetErrorMessage(Error);
                                //transAR.FreeCardNumber();
                            }
                        }
                        else
                        {
                            trans.FreeCard();
                            rc = acom.GetErrorMessage(Error);
                            //transAR.FreeCardNumber();
                        }
                    }
                    else
                    {
                        rc = acom.GetErrorMessage(Error);
                    }
                }
                else
                {
                    rc = acom.GetErrorMessage(Error);
                }

            }
            else
            {
                rc = acom.GetErrorMessage(Error);
            }
            return rc;
           
        }

        private int GetOrderCPByNumber(string number)
        {
            Invoicing invoicing = new Invoicing();
            invoicing.BlankKey();
            invoicing.Key_InInvoiceType = InvoicingType.ITp_Order;
            invoicing.Key_InInvoiceNumber = number;
            int error = invoicing.SearchKey(1, true);
            if (error == 0) {
                int cp = invoicing.CardPos;
                return cp;
            } 
            return 0;
        }
    }

    public class TTaxExempt
    {
        public int TExTaxCP { get; set; }
        public string TExTaxNo { get; set; }
    }

    public class TTaxInfo
    {
        public TaxType TEType { get; set; }
        public int TERate { get; set; }
        public double TEAmount { get; set; }
    }


    
}
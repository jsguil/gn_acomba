using System;
using System.Text.RegularExpressions;
using AcoSDK;
using acombaAPI.Models;

namespace acombaAPI.Class
{
    public class AcoCustomer
    {
        public static string[] SetCustomer(CustomerModel model, UserModel user)
        {
            AcombaX acom = new AcombaX();
            string[] array = new string[2];
            string rc = Acomba.Signin(user, acom);
            if (rc == "OK")
            {

                int Error, CardPos;

                Customer custo = new Customer();

                //Numéro de l'index des clients classés selon leur numéro
                int noIndex = 1;

                //Met les propriétés de clé à vide
                custo.BlankKey();

                if(model.Code != null)
                {
                    //Assignation du numéro du client à consulter à la propriété CuNumber
                    custo.PKey_CuNumber = model.Code;

                    //Recherche du client pour obtenir son CardPos
                    Error = custo.FindKey(1, false);
                }
                else
                {
                    Error = custo.LastKey(8, true);
                    if (Error == 0)
                    {
                        string lastnumber = custo.CuNumber;
                        int numberOnly = int.Parse(Regex.Replace(lastnumber, "[^0-9.]", ""));
                        numberOnly = numberOnly + 1;
                        lastnumber = numberOnly.ToString();
                        custo = new Customer();
                        custo.BlankKey();
                        custo.PKey_CuNumber = lastnumber;
                        Error = 10;
                    }
                }

                array[1] = custo.PKey_CuNumber;
                if (Error == 0)
                {
                    CardPos = custo.Key_CuCardPos;
                    //Consultation de la fiche du client trouvé
                    Error = custo.ReserveCard(CardPos);
                    //Error = custo.FreeCard();
                    if (Error == 0)
                    {

                        InsertInfo(custo, model);

                        Error = custo.ModifyCard(true);

                        if (Error == 0)
                        {
                            rc = "Modif OK";
                        }
                        else
                        {
                            rc = acom.GetErrorMessage(Error);
                            Error = custo.FreeCard();
                            if (Error != 0)
                            {
                                rc += " : " + acom.GetErrorMessage(Error);
                            }
                        }

                    }
                    else
                    {
                        rc = acom.GetErrorMessage(Error);
                    }
                }
                else if (Error == 10)
                {
                    Error = custo.ReserveCardNumber();
                    if (Error == 0)
                    {
                        custo.CuNumber = custo.PKey_CuNumber;

                        InsertInfo(custo, model);

                        Error = custo.AddCard();

                        if (Error == 0)
                        {
                            rc = "Add OK";
                        }
                        else
                        {
                            rc = acom.GetErrorMessage(Error);
                            Error = custo.FreeCardNumber();
                            if (Error != 0)
                            {
                                rc += " : " + acom.GetErrorMessage(Error);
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

            acom.CloseCompany();
            array[0] = rc;
            return array;
        }

        private static void InsertInfo(Customer custo, CustomerModel model)
        {
            if (model.SortKey != null)
            {
                custo.CuSortKey = model.SortKey;
            }
            if (model.Name != null)
            {
                custo.CuName = model.Name;
            }
            if (model.Active > -1)
            {
                custo.CuActive = model.Active;
            }
            if (model.Contact != null)
            {
                custo.CuCareOf = model.Contact;
            }
            if (model.Address != null)
            {
                custo.CuAddress = model.Address;
            }
            if (model.City != null)
            {
                custo.CuCity = model.City;
            }
            if (model.Postal != null)
            {
                custo.CuPostalCode = model.Postal;
            }
            if (model.Country != null)
            {
                custo.CuISOCountryCode = model.Country;
            }
            if (model.PhoneNumber != null)
            {
                custo.set_CuPhoneNumber(PhoneType.Ph_Number, model.PhoneNumber);
            }
            if (model.PhoneExtension != null)
            {
                custo.set_CuPhoneExtention(PhoneType.Ph_Number, model.PhoneExtension);
            }
            if (model.FaxNumber != null)
            {
                custo.set_CuPhoneNumber(PhoneType.Ph_Fax, model.FaxNumber);
            }
            if (model.PhoneCustomDescription != null)
            {
                for (int count = 0; count < model.PhoneCustomDescription.Length; count++)
                {
                    if (count == 0)
                    {
                        custo.set_CuPhoneDescription(PhoneType.Ph_User1, model.PhoneCustomDescription[count]);
                    }
                    else if (count == 1)
                    {
                        custo.set_CuPhoneDescription(PhoneType.Ph_User2, model.PhoneCustomDescription[count]);
                    }
                }
            }
            if (model.PhoneCustomNumber != null)
            {
                for (int count = 0; count < model.PhoneCustomNumber.Length; count++)
                {
                    if (count == 0)
                    {
                        custo.set_CuPhoneNumber(PhoneType.Ph_User1, model.PhoneCustomNumber[count]);
                    }
                    else if (count == 1)
                    {
                        custo.set_CuPhoneNumber(PhoneType.Ph_User2, model.PhoneCustomNumber[count]);
                    }
                }
            }
            if (model.PhoneCustomExtension != null)
            {
                for (int count = 0; count < model.PhoneCustomExtension.Length; count++)
                {
                    if (count == 0)
                    {
                        custo.set_CuPhoneExtention(PhoneType.Ph_User1, model.PhoneCustomExtension[count]);
                    }
                    else if (count == 1)
                    {
                        custo.set_CuPhoneExtention(PhoneType.Ph_User2, model.PhoneCustomExtension[count]);
                    }
                }
            }
            if (model.MailAddress != null)
            {
                custo.set_CuEMail(EMailType.EMail_Min, model.MailAddress);
            }
            if (model.WebAddress != null)
            {
                custo.CuWebAddress = model.WebAddress;
            }
            if (model.EmailStatement > -1)
            {
                custo.set_CuBatchEMailActive(CustomerBatchEMailType.CBE_AccountStatement, EMailType.EMail_Min, model.EmailStatement);
            }
            if (model.Language > -1)
            {
                custo.CuLanguage = model.Language;
            }
            if (model.MarginType > -1)
            {
                if (model.MarginType == 0)
                {
                    custo.CuMarginType = AcoSDK.MarginType.MT_NoMargin;
                }
                else if (model.MarginType == 1)
                {
                    custo.CuMarginType = AcoSDK.MarginType.MT_AuthorizationNeeded;
                }
                else if (model.MarginType == 2)
                {
                    custo.CuMarginType = AcoSDK.MarginType.MT_CheckLimit;
                }
                else if (model.MarginType == 3)
                {
                    custo.CuMarginType = AcoSDK.MarginType.MT_Unlimited;
                }
            }
            if (model.MarginLimit > -1)
            {
                custo.CuMarginLimit = model.MarginLimit;
            }
            if (model.PaymentTerm > -1)
            {
                custo.CuTermNumber = model.PaymentTerm;
            }
            if (model.TaxGroup != null)
            {
                custo.CuTaxGroupNumber = model.TaxGroup;
            }
            if (model.Salesman > -1)
            {
                custo.CuSalesRepNumber = model.Salesman;
            }
            if (model.Territory > -1)
            {
                custo.CuTerritoryNumber = model.Territory;
            }
            if (model.ReceivableAccount > -1)
            {
                custo.CuReceivable = model.ReceivableAccount;
            }
            if (model.CurrencyCode != null)
            {
                //PriceLevel.
                //custo.CuPriceLevel = model.CurrencyCode;
            }
            if (model.OrderAllowed > -1)
            {
                custo.CuOrderAllowed = model.OrderAllowed;
            }
            if (model.OpeningDate > -1)
            {
                DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(model.OpeningDate);
                DateTime dateTime = dateTimeOffset.LocalDateTime;
                custo.CuOpeningDate = dateTime;
            }
            if (model.Comment != null)
            {
                custo.CuComment = model.Comment;
            }
            if (model.InvoiceToCode != null)
            {
                custo.CuInvoicedToNumber = model.InvoiceToCode;
            }
        }
    }
}
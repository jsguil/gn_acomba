using System;

using AcoSDK;
using acombaAPI.Models;

namespace acombaAPI.Class
{
    public class AcoGLDeposit
    {
        public static string TransDepot(GLDepositModel model, UserModel user)
        {
            AcombaX acom = new AcombaX();
            string rc = Acomba.Signin(user, acom);
            if (rc == "OK")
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
                        transAR.InDescription = model.Description;
                        transAR.TANumPosts = 1;

                        if (model.Mode == 0)
                        {
                            transAR.InDepositPaymentMode = PaymentARMode.PAR_ToReceive;
                        }
                        else if (model.Mode == 1)
                        {
                            transAR.InDepositPaymentMode = PaymentARMode.PAR_Cash;
                        }
                        else if (model.Mode == 2)
                        {
                            transAR.InDepositPaymentMode = PaymentARMode.PAR_DirectPayment;
                        }
                        else if (model.Mode == 3)
                        {
                            transAR.InDepositPaymentMode = PaymentARMode.PAR_Check;
                        }
                        else if (model.Mode == 4)
                        {
                            transAR.InDepositPaymentMode = PaymentARMode.PAR_Card1;
                        }
                        else if (model.Mode == 5)
                        {
                            transAR.InDepositPaymentMode = PaymentARMode.PAR_Card2;
                        }
                        else if (model.Mode == 6)
                        {
                            transAR.InDepositPaymentMode = PaymentARMode.PAR_Card3;
                        }
                        else if (model.Mode == 7)
                        {
                            transAR.InDepositPaymentMode = PaymentARMode.PAR_Card4;
                        }
                        else if (model.Mode == 8)
                        {
                            transAR.InDepositPaymentMode = PaymentARMode.PAR_Card5;
                        }
                        else if (model.Mode == 9)
                        {
                            transAR.InDepositPaymentMode = PaymentARMode.PAR_Card6;
                        }

                        transAR.InTransactionTotal = model.Amount;

                        DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(model.Date);
                        DateTime dateTime = dateTimeOffset.LocalDateTime;
                        transAR.InDate = dateTime;

                        transAR.InCurrentDay = 1;

                        Error = transAR.AddDeposit(0);
                        if (Error == 0)
                        {
                            rc = "OK";
                        }
                        else
                        {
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

            acom.CloseCompany();
            return rc;
        }
    }
}
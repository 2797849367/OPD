







namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
	using System;
	using System.Collections;
	using System.Collections.Generic;
	using System.ServiceModel;
	using System.Runtime.Serialization;
	using System.IO;
	using UFSoft.UBF.Util.Context;
	using UFSoft.UBF;
	using UFSoft.UBF.Exceptions;
	using UFSoft.UBF.Service.Base ;

    /// <summary>
    ///  ICreateSupplier Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateSupplier
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String code, System.String name, System.String shortName, System.String category, System.String department, System.String purchaser, System.String searchCode, System.String corpUnifyCode, System.String status, System.String tradeCurrency, System.String payCurrency, System.String taxSchedule, System.String stateTaxNo, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String paymentTerm, System.String aPConfirmTerm, System.String receiptRule, System.String isSendObj, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.SupplierSitesMDTOData> lines, System.String isTaxPrice);
    }

    /// <summary>
    ///  CreateSupplierStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateSupplierStub : ISVStubBase, ICreateSupplier
    {
        #region ICreateSupplier Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String code, System.String name, System.String shortName, System.String category, System.String department, System.String purchaser, System.String searchCode, System.String corpUnifyCode, System.String status, System.String tradeCurrency, System.String payCurrency, System.String taxSchedule, System.String stateTaxNo, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String paymentTerm, System.String aPConfirmTerm, System.String receiptRule, System.String isSendObj, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.SupplierSitesMDTOData> lines, System.String isTaxPrice)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, code, name, shortName, category, department, purchaser, searchCode, corpUnifyCode, status, tradeCurrency, payCurrency, taxSchedule, stateTaxNo, isEffective, effectiveDate, disableDate, paymentTerm, aPConfirmTerm, receiptRule, isSendObj, srcID, descFlexFieldInfo, lines, isTaxPrice);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String code, System.String name, System.String shortName, System.String category, System.String department, System.String purchaser, System.String searchCode, System.String corpUnifyCode, System.String status, System.String tradeCurrency, System.String payCurrency, System.String taxSchedule, System.String stateTaxNo, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String paymentTerm, System.String aPConfirmTerm, System.String receiptRule, System.String isSendObj, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, List<UFIDA.U9.Cust.HanYu.InterfaceSV.SupplierSitesMDTOData> lines, System.String isTaxPrice)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateSupplier");                
                CreateSupplier objectRef = new CreateSupplier();
				objectRef.Code = code;
				objectRef.Name = name;
				objectRef.ShortName = shortName;
				objectRef.Category = category;
				objectRef.Department = department;
				objectRef.Purchaser = purchaser;
				objectRef.SearchCode = searchCode;
				objectRef.CorpUnifyCode = corpUnifyCode;
				objectRef.Status = status;
				objectRef.TradeCurrency = tradeCurrency;
				objectRef.PayCurrency = payCurrency;
				objectRef.TaxSchedule = taxSchedule;
				objectRef.StateTaxNo = stateTaxNo;
				objectRef.IsEffective = isEffective;
				objectRef.EffectiveDate = effectiveDate;
				objectRef.DisableDate = disableDate;
				objectRef.PaymentTerm = paymentTerm;
				objectRef.APConfirmTerm = aPConfirmTerm;
				objectRef.ReceiptRule = receiptRule;
				objectRef.IsSendObj = isSendObj;
				objectRef.SrcID = srcID;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
				objectRef.Lines = lines;
				objectRef.IsTaxPrice = isTaxPrice;

				//处理返回类型.
				UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = objectRef.Do();
				return result ;

	        }
			catch (System.Exception e)
            {
				DealException(e);
				throw;
            }
            finally
            {
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateSupplier");
            }
        }
	#endregion
    }
}

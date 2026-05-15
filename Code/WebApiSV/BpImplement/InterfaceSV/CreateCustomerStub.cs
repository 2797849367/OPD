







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
    ///  ICreateCustomer Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateCustomer
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String code, System.String department, System.String name, System.String shortName, System.String customerCategory, System.String saleser, System.String searchCode, System.String status, System.String isCreditCheck, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String tradeCurrency, System.String payCurrency, System.String taxSchedule, System.String shippmentRule, System.String recervalTerm, System.String aRConfirmTerm, System.String supplySource, System.String defaultContact, System.String priceListCode, System.String whCode, System.String stateTaxNo, System.String isSendObj, System.String corpUnifyCode, List<UFIDA.U9.Cust.HanYu.InterfaceSV.CustomerSitesMDTOData> lines, System.String isTaxPrice);
    }

    /// <summary>
    ///  CreateCustomerStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateCustomerStub : ISVStubBase, ICreateCustomer
    {
        #region ICreateCustomer Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String code, System.String department, System.String name, System.String shortName, System.String customerCategory, System.String saleser, System.String searchCode, System.String status, System.String isCreditCheck, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String tradeCurrency, System.String payCurrency, System.String taxSchedule, System.String shippmentRule, System.String recervalTerm, System.String aRConfirmTerm, System.String supplySource, System.String defaultContact, System.String priceListCode, System.String whCode, System.String stateTaxNo, System.String isSendObj, System.String corpUnifyCode, List<UFIDA.U9.Cust.HanYu.InterfaceSV.CustomerSitesMDTOData> lines, System.String isTaxPrice)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, code, department, name, shortName, customerCategory, saleser, searchCode, status, isCreditCheck, srcID, descFlexFieldInfo, isEffective, effectiveDate, disableDate, tradeCurrency, payCurrency, taxSchedule, shippmentRule, recervalTerm, aRConfirmTerm, supplySource, defaultContact, priceListCode, whCode, stateTaxNo, isSendObj, corpUnifyCode, lines, isTaxPrice);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String code, System.String department, System.String name, System.String shortName, System.String customerCategory, System.String saleser, System.String searchCode, System.String status, System.String isCreditCheck, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String tradeCurrency, System.String payCurrency, System.String taxSchedule, System.String shippmentRule, System.String recervalTerm, System.String aRConfirmTerm, System.String supplySource, System.String defaultContact, System.String priceListCode, System.String whCode, System.String stateTaxNo, System.String isSendObj, System.String corpUnifyCode, List<UFIDA.U9.Cust.HanYu.InterfaceSV.CustomerSitesMDTOData> lines, System.String isTaxPrice)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateCustomer");                
                CreateCustomer objectRef = new CreateCustomer();
				objectRef.Code = code;
				objectRef.Department = department;
				objectRef.Name = name;
				objectRef.ShortName = shortName;
				objectRef.CustomerCategory = customerCategory;
				objectRef.Saleser = saleser;
				objectRef.SearchCode = searchCode;
				objectRef.Status = status;
				objectRef.IsCreditCheck = isCreditCheck;
				objectRef.SrcID = srcID;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
				objectRef.IsEffective = isEffective;
				objectRef.EffectiveDate = effectiveDate;
				objectRef.DisableDate = disableDate;
				objectRef.TradeCurrency = tradeCurrency;
				objectRef.PayCurrency = payCurrency;
				objectRef.TaxSchedule = taxSchedule;
				objectRef.ShippmentRule = shippmentRule;
				objectRef.RecervalTerm = recervalTerm;
				objectRef.ARConfirmTerm = aRConfirmTerm;
				objectRef.SupplySource = supplySource;
				objectRef.DefaultContact = defaultContact;
				objectRef.PriceListCode = priceListCode;
				objectRef.WhCode = whCode;
				objectRef.StateTaxNo = stateTaxNo;
				objectRef.IsSendObj = isSendObj;
				objectRef.CorpUnifyCode = corpUnifyCode;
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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateCustomer");
            }
        }
	#endregion
    }
}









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
    ///  IUpdateDefineValue Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface IUpdateDefineValue
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String code, System.String name, System.String validateType, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String srcID, List<UFIDA.U9.Cust.HanYu.InterfaceSV.DefineValuLineMDOTData> lines);
    }

    /// <summary>
    ///  UpdateDefineValueStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class UpdateDefineValueStub : ISVStubBase, IUpdateDefineValue
    {
        #region IUpdateDefineValue Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String code, System.String name, System.String validateType, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String srcID, List<UFIDA.U9.Cust.HanYu.InterfaceSV.DefineValuLineMDOTData> lines)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, code, name, validateType, isEffective, effectiveDate, disableDate, srcID, lines);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String code, System.String name, System.String validateType, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String srcID, List<UFIDA.U9.Cust.HanYu.InterfaceSV.DefineValuLineMDOTData> lines)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.UpdateDefineValue");                
                UpdateDefineValue objectRef = new UpdateDefineValue();
				objectRef.Code = code;
				objectRef.Name = name;
				objectRef.ValidateType = validateType;
				objectRef.IsEffective = isEffective;
				objectRef.EffectiveDate = effectiveDate;
				objectRef.DisableDate = disableDate;
				objectRef.SrcID = srcID;
				objectRef.Lines = lines;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.UpdateDefineValue");
            }
        }
	#endregion
    }
}

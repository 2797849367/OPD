







namespace UFIDA.U9.Cust.HanYu.CreateDocSV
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
    ///  ICteateSaleReturn Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.CreateDocSV")]
    public interface ICteateSaleReturn
    {
	[OperationContract()]
        System.Int32 Do(UFSoft.UBF.Service.ISVContext context ,System.String type);
    }

    /// <summary>
    ///  CteateSaleReturnStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CteateSaleReturnStub : ISVStubBase, ICteateSaleReturn
    {
        #region ICteateSaleReturn Members

        //[OperationBehavior]
        public System.Int32 Do(UFSoft.UBF.Service.ISVContext context , System.String type)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, type);
        }
        
        //[OperationBehavior]
        public System.Int32 DoEx(ICommonDataContract commonData, System.String type)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.CreateDocSV.CteateSaleReturn");                
                CteateSaleReturn objectRef = new CteateSaleReturn();
				objectRef.Type = type;

				//处理返回类型.
				System.Int32 result = objectRef.Do();
				return result ;

	        }
			catch (System.Exception e)
            {
				DealException(e);
				throw;
            }
            finally
            {
				FinallyInvoke("UFIDA.U9.Cust.HanYu.CreateDocSV.CteateSaleReturn");
            }
        }
	#endregion
    }
}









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
    ///  ITestInterface Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ITestInterface
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String data, List<UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData> descFlexField, System.String sql);
    }

    /// <summary>
    ///  TestInterfaceStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class TestInterfaceStub : ISVStubBase, ITestInterface
    {
        #region ITestInterface Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String data, List<UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData> descFlexField, System.String sql)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, data, descFlexField, sql);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String data, List<UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData> descFlexField, System.String sql)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.TestInterface");                
                TestInterface objectRef = new TestInterface();
				objectRef.Data = data;
				objectRef.DescFlexField = descFlexField;
				objectRef.Sql = sql;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.TestInterface");
            }
        }
	#endregion
    }
}

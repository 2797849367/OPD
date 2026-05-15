







namespace UFIDA.U9.Cust.HanYu.InterfaceLogBP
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

    [System.ServiceModel.ServiceContractAttribute(Namespace = "http://www.UFIDA.org", Name="UFIDA.U9.Cust.HanYu.InterfaceLogBP.IQueryInterfaceLogBP")]
    public interface IQueryInterfaceLogBP
    {
		[ServiceKnownType(typeof(ApplicationContext))]
		[ServiceKnownType(typeof(PlatformContext))]
		[ServiceKnownType(typeof(ThreadContext))]
		[ServiceKnownType(typeof( UFSoft.UBF.Business.BusinessException))]
		[ServiceKnownType(typeof( UFSoft.UBF.Business.EntityNotExistException))]
		[ServiceKnownType(typeof( UFSoft.UBF.Business.AttributeInValidException))]
		[ServiceKnownType(typeof(UFSoft.UBF.Business.AttrsContainerException))]
		[ServiceKnownType(typeof(UFSoft.UBF.Exceptions.MessageBase))]
			[FaultContract(typeof(UFSoft.UBF.Service.ServiceLostException))]
		[FaultContract(typeof(UFSoft.UBF.Service.ServiceException))]
		[FaultContract(typeof(UFSoft.UBF.Service.ServiceExceptionDetail))]
		[FaultContract(typeof(ExceptionBase))]
		[FaultContract(typeof(Exception))]
		[OperationContract()]
        List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData> Do(IContext context ,out IList<MessageBase> outMessages ,UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData queryData);
    }

    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class QueryInterfaceLogBPStub : ServiceStubBase, IQueryInterfaceLogBP
    {
        #region IQueryInterfaceLogBP Members

        //[OperationBehavior]
        public List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData> Do(IContext context ,out IList<MessageBase> outMessages, UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData queryData)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context, out outMessages);
			return DoEx(commonData, queryData);
        }
        
        //[OperationBehavior]
        public List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData> DoEx(ICommonDataContract commonData, UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData queryData)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceLogBP.QueryInterfaceLogBP");                
                QueryInterfaceLogBP objectRef = new QueryInterfaceLogBP();
	
				if (queryData != null)
				{
					DeSerializeKey(queryData);
					UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData temp = new UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData();
					temp.FromEntityData(queryData);
					objectRef.QueryData = temp;
				}

				//处理返回类型.
				List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData> result = objectRef.Do();

				if (result == null)
					return null ;
		
				List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData> list = new List<UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData>();
				foreach (UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData obj in result)
				{
					if (obj == null)
						continue;

					UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData resultdata = obj.ToEntityData();
					list.Add(resultdata);
				}
				DoSerializeKey(list, "UFIDA.U9.Cust.HanYu.InterfaceLogBP.QueryInterfaceLogBP");
				return list;

	        }
			catch (System.Exception e)
            {
				DealException(e);
				throw;
            }
            finally
            {
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceLogBP.QueryInterfaceLogBP");
            }
        }
	#endregion
    }
}

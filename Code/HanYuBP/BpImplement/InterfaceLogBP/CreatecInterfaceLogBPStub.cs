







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

    [System.ServiceModel.ServiceContractAttribute(Namespace = "http://www.UFIDA.org", Name="UFIDA.U9.Cust.HanYu.InterfaceLogBP.ICreatecInterfaceLogBP")]
    public interface ICreatecInterfaceLogBP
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
        System.Int64 Do(IContext context ,out IList<MessageBase> outMessages ,UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData date);
    }

    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreatecInterfaceLogBPStub : ServiceStubBase, ICreatecInterfaceLogBP
    {
        #region ICreatecInterfaceLogBP Members

        //[OperationBehavior]
        public System.Int64 Do(IContext context ,out IList<MessageBase> outMessages, UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData date)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context, out outMessages);
			return DoEx(commonData, date);
        }
        
        //[OperationBehavior]
        public System.Int64 DoEx(ICommonDataContract commonData, UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogDataData date)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceLogBP.CreatecInterfaceLogBP");                
                CreatecInterfaceLogBP objectRef = new CreatecInterfaceLogBP();
	
				if (date != null)
				{
					DeSerializeKey(date);
					UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData temp = new UFIDA.U9.Cust.HanYu.InterfaceLogBP.InterfaceLogData();
					temp.FromEntityData(date);
					objectRef.Date = temp;
				}

				//处理返回类型.
				System.Int64 result = objectRef.Do();
				return result ;
						return result;

	        }
			catch (System.Exception e)
            {
				DealException(e);
				throw;
            }
            finally
            {
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceLogBP.CreatecInterfaceLogBP");
            }
        }
	#endregion
    }
}

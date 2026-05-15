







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
    ///  ICreateStdWorkingHours Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateStdWorkingHours
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String fromDate, System.String toDate, System.String dept, System.String itemCode, System.String productionLine, System.String uOMCode, System.String runLaborHours, System.String runMachineHours, System.String setupLaborHours, System.String setupMachineHours, System.String idleHours, System.String srcID);
    }

    /// <summary>
    ///  CreateStdWorkingHoursStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateStdWorkingHoursStub : ISVStubBase, ICreateStdWorkingHours
    {
        #region ICreateStdWorkingHours Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String fromDate, System.String toDate, System.String dept, System.String itemCode, System.String productionLine, System.String uOMCode, System.String runLaborHours, System.String runMachineHours, System.String setupLaborHours, System.String setupMachineHours, System.String idleHours, System.String srcID)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, fromDate, toDate, dept, itemCode, productionLine, uOMCode, runLaborHours, runMachineHours, setupLaborHours, setupMachineHours, idleHours, srcID);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String fromDate, System.String toDate, System.String dept, System.String itemCode, System.String productionLine, System.String uOMCode, System.String runLaborHours, System.String runMachineHours, System.String setupLaborHours, System.String setupMachineHours, System.String idleHours, System.String srcID)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateStdWorkingHours");                
                CreateStdWorkingHours objectRef = new CreateStdWorkingHours();
				objectRef.FromDate = fromDate;
				objectRef.ToDate = toDate;
				objectRef.Dept = dept;
				objectRef.ItemCode = itemCode;
				objectRef.ProductionLine = productionLine;
				objectRef.UOMCode = uOMCode;
				objectRef.RunLaborHours = runLaborHours;
				objectRef.RunMachineHours = runMachineHours;
				objectRef.SetupLaborHours = setupLaborHours;
				objectRef.SetupMachineHours = setupMachineHours;
				objectRef.IdleHours = idleHours;
				objectRef.SrcID = srcID;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateStdWorkingHours");
            }
        }
	#endregion
    }
}

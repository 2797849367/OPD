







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
    ///  ICreateProject Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateProject
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String code, System.String name, System.String projextMaster, System.String department, System.String customer, System.String projectType, System.String startDate, System.String endDate, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String currency, System.String description, System.String status, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String costORG, System.String isAccepted, System.String acceptDate, System.String accepter);
    }

    /// <summary>
    ///  CreateProjectStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateProjectStub : ISVStubBase, ICreateProject
    {
        #region ICreateProject Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String code, System.String name, System.String projextMaster, System.String department, System.String customer, System.String projectType, System.String startDate, System.String endDate, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String currency, System.String description, System.String status, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String costORG, System.String isAccepted, System.String acceptDate, System.String accepter)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, code, name, projextMaster, department, customer, projectType, startDate, endDate, isEffective, effectiveDate, disableDate, currency, description, status, srcID, descFlexFieldInfo, costORG, isAccepted, acceptDate, accepter);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String code, System.String name, System.String projextMaster, System.String department, System.String customer, System.String projectType, System.String startDate, System.String endDate, System.String isEffective, System.String effectiveDate, System.String disableDate, System.String currency, System.String description, System.String status, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String costORG, System.String isAccepted, System.String acceptDate, System.String accepter)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateProject");                
                CreateProject objectRef = new CreateProject();
				objectRef.Code = code;
				objectRef.Name = name;
				objectRef.ProjextMaster = projextMaster;
				objectRef.Department = department;
				objectRef.Customer = customer;
				objectRef.ProjectType = projectType;
				objectRef.StartDate = startDate;
				objectRef.EndDate = endDate;
				objectRef.IsEffective = isEffective;
				objectRef.EffectiveDate = effectiveDate;
				objectRef.DisableDate = disableDate;
				objectRef.Currency = currency;
				objectRef.Description = description;
				objectRef.Status = status;
				objectRef.SrcID = srcID;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
				objectRef.CostORG = costORG;
				objectRef.IsAccepted = isAccepted;
				objectRef.AcceptDate = acceptDate;
				objectRef.Accepter = accepter;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateProject");
            }
        }
	#endregion
    }
}

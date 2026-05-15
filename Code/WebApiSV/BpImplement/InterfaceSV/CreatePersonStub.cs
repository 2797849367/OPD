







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
    ///  ICreatePerson Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreatePerson
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String firstName, System.String nationality, System.String certificateType, System.String personID, System.String occupationDate, System.String workingOrg, System.String businessOrg, System.String personCategory, System.String employeeCode, System.String entranceDate, System.String dept, System.String job, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String lastName, System.String position, System.String sex, System.String dimissionDate);
    }

    /// <summary>
    ///  CreatePersonStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreatePersonStub : ISVStubBase, ICreatePerson
    {
        #region ICreatePerson Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String firstName, System.String nationality, System.String certificateType, System.String personID, System.String occupationDate, System.String workingOrg, System.String businessOrg, System.String personCategory, System.String employeeCode, System.String entranceDate, System.String dept, System.String job, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String lastName, System.String position, System.String sex, System.String dimissionDate)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, firstName, nationality, certificateType, personID, occupationDate, workingOrg, businessOrg, personCategory, employeeCode, entranceDate, dept, job, srcID, descFlexFieldInfo, lastName, position, sex, dimissionDate);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String firstName, System.String nationality, System.String certificateType, System.String personID, System.String occupationDate, System.String workingOrg, System.String businessOrg, System.String personCategory, System.String employeeCode, System.String entranceDate, System.String dept, System.String job, System.String srcID, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String lastName, System.String position, System.String sex, System.String dimissionDate)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreatePerson");                
                CreatePerson objectRef = new CreatePerson();
				objectRef.FirstName = firstName;
				objectRef.Nationality = nationality;
				objectRef.CertificateType = certificateType;
				objectRef.PersonID = personID;
				objectRef.OccupationDate = occupationDate;
				objectRef.WorkingOrg = workingOrg;
				objectRef.BusinessOrg = businessOrg;
				objectRef.PersonCategory = personCategory;
				objectRef.EmployeeCode = employeeCode;
				objectRef.EntranceDate = entranceDate;
				objectRef.Dept = dept;
				objectRef.Job = job;
				objectRef.SrcID = srcID;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
				objectRef.LastName = lastName;
				objectRef.Position = position;
				objectRef.Sex = sex;
				objectRef.DimissionDate = dimissionDate;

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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreatePerson");
            }
        }
	#endregion
    }
}

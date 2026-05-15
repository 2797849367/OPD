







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
    ///  ICreateProductPackagingMain Interface
    /// </summary>
    [System.ServiceModel.ServiceContractAttribute(Namespace = "UFIDA.U9.Cust.HanYu.InterfaceSV")]
    public interface ICreateProductPackagingMain
    {
	[OperationContract()]
        UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context ,System.String itemCode, System.String uomCode, System.String weight, System.String status, System.String memo, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String srcID, List<UFIDA.U9.Cust.HanYu.InterfaceSV.ProductPackagingLineData> lines);
    }

    /// <summary>
    ///  CreateProductPackagingMainStub Class
    /// </summary>
    [UFSoft.UBF.Service.ServiceImplement]
    [ServiceBehavior(IncludeExceptionDetailInFaults = true)]
    public class CreateProductPackagingMainStub : ISVStubBase, ICreateProductPackagingMain
    {
        #region ICreateProductPackagingMain Members

        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData Do(UFSoft.UBF.Service.ISVContext context , System.String itemCode, System.String uomCode, System.String weight, System.String status, System.String memo, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String srcID, List<UFIDA.U9.Cust.HanYu.InterfaceSV.ProductPackagingLineData> lines)
        {
			
			ICommonDataContract commonData = CommonDataContractFactory.GetCommonData(context);
			return DoEx(commonData, itemCode, uomCode, weight, status, memo, descFlexFieldInfo, srcID, lines);
        }
        
        //[OperationBehavior]
        public UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData DoEx(ICommonDataContract commonData, System.String itemCode, System.String uomCode, System.String weight, System.String status, System.String memo, UFIDA.U9.Cust.HanYu.InterfaceSV.DescFlexSegmentsDTOData descFlexFieldInfo, System.String srcID, List<UFIDA.U9.Cust.HanYu.InterfaceSV.ProductPackagingLineData> lines)
        {
			this.CommonData = commonData ;
            try
            {
                BeforeInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateProductPackagingMain");                
                CreateProductPackagingMain objectRef = new CreateProductPackagingMain();
				objectRef.ItemCode = itemCode;
				objectRef.UomCode = uomCode;
				objectRef.Weight = weight;
				objectRef.Status = status;
				objectRef.Memo = memo;
				objectRef.DescFlexFieldInfo = descFlexFieldInfo;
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
				FinallyInvoke("UFIDA.U9.Cust.HanYu.InterfaceSV.CreateProductPackagingMain");
            }
        }
	#endregion
    }
}

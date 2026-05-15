using System;
using System.Collections.Generic;
using System.Text;
using UFSoft.UBF.Report;
using System.Data;
using UFIDA.U9.Cust.Demo.Report.DataCommand.Test;
using NUnit.Framework;
using UFIDA.UBF.Report.App.Data.Util;
using UFSoft.UBF.Business;
namespace UFIDA.U9.Cust.Demo.Report.DataCommand.Test
{

    [NUnit.Framework.TestFixture]
    public class SaleOrderDCTest
    {
		//在这里声明实体类型
		//如：private Receivement Rcv1 = null;
        [NUnit.Framework.Test]
        public void ReportTest()
        {
            SetUp();

            using (ReportTestUtil rtu = new ReportTestUtil())
            {
				try
				{
					rtu.DataCmd = new SaleOrderDC();
					//在这里设置查询控制参数
					rtu.CreateQueryParameter("ShowMode", enuOperatorType.Equal, ReportDataType.Number, "1");
					//在这里设置查询条件

					IDataReader reader = rtu.ExecReader();
				}
				catch(Exception ex)
				{
					NUnit.Framework.Assert.Fail(ex.Message);
					throw ex;
				}
				finally
				{
					TearDown();
				}
			}
        }

        private void SetUp()
        {
            try
            {
				//调用实体的CreateDefault()来创建需要的数据
                 //UFIDA.U9.MO.MO.DiscreteMO.CreateDefault();
            }
            catch (Exception e)
            {
                while (e != null)
                {
                    Console.WriteLine(e.Message);
                    e = e.InnerException;
                }
                Console.ReadLine();
            }

        }

        private void TearDown()
        {
			 using (ISession session = Session.Open())
            {
                //if (RcvSubLine1 != null)
                //{
                //    Rcv1.Remove();
                //}
            }
        }
    }
}



namespace UFIDA.U9.Cust.HanYu.CreateBaseSV
{
	using System;
	using System.Collections.Generic;
	using System.Text;
	using System.IO;
	using NUnit.Framework;
	
	/// <summary>
	/// Business operation test
	/// </summary> 
	[TestFixture]		
	public class CreateSupplierTest
	{
		private Proxy.CreateSupplierProxy obj = new Proxy.CreateSupplierProxy();

		public CreateSupplierTest()
		{
		}
		#region AutoTestCode ...
		[Test]
		public void TestDo()
		{
			obj.Do() ;  
		
		}
		#endregion 				
	}
	
}
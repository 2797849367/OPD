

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
	public class CreateItemMasterTest
	{
		private Proxy.CreateItemMasterProxy obj = new Proxy.CreateItemMasterProxy();

		public CreateItemMasterTest()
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
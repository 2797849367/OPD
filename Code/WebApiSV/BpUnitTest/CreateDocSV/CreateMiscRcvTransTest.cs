

namespace UFIDA.U9.Cust.HanYu.CreateDocSV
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
	public class CreateMiscRcvTransTest
	{
		private Proxy.CreateMiscRcvTransProxy obj = new Proxy.CreateMiscRcvTransProxy();

		public CreateMiscRcvTransTest()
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


namespace FIDA.U9.Cust.HanYu.InterfaceLogBP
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
	public class CreatecInterfaceLogBPTest
	{
		private Proxy.CreatecInterfaceLogBPProxy obj = new Proxy.CreatecInterfaceLogBPProxy();

		public CreatecInterfaceLogBPTest()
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
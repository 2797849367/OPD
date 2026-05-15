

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
	public class SubmitInterfaceLogBPTest
	{
		private Proxy.SubmitInterfaceLogBPProxy obj = new Proxy.SubmitInterfaceLogBPProxy();

		public SubmitInterfaceLogBPTest()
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
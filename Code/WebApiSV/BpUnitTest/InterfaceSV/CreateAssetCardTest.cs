

namespace UFIDA.U9.Cust.HanYu.InterfaceSV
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
	public class CreateAssetCardTest
	{
		private Proxy.CreateAssetCardProxy obj = new Proxy.CreateAssetCardProxy();

		public CreateAssetCardTest()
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
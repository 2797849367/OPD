
copy .\BpImplement\bin\Debug\UFIDA.U9.Cust.HanYu.HanYuBP.Deploy.dll  D:\Project\BuildTool\HYFiles\Files
copy .\BpImplement\bin\Debug\UFIDA.U9.Cust.HanYu.HanYuBP.Deploy.pdb  D:\Project\BuildTool\HYFiles\Files
copy .\BpAgent\bin\Debug\UFIDA.U9.Cust.HanYu.HanYuBP.Agent.dll  D:\Project\BuildTool\HYFiles\Files
copy .\BpAgent\bin\Debug\UFIDA.U9.Cust.HanYu.HanYuBP.Agent.pdb  D:\Project\BuildTool\HYFiles\Files

copy .\BpImplement\bin\Debug\UFIDA.U9.Cust.HanYu.HanYuBP.Deploy.dll  D:\Project\BuildTool\HYFiles\Files
copy .\BpImplement\bin\Debug\UFIDA.U9.Cust.HanYu.HanYuBP.Deploy.pdb  D:\Project\BuildTool\HYFiles\Files
copy .\BpAgent\bin\Debug\UFIDA.U9.Cust.HanYu.HanYuBP.Agent.dll  D:\Project\BuildTool\HYFiles\Files
copy .\BpAgent\bin\Debug\UFIDA.U9.Cust.HanYu.HanYuBP.Agent.pdb  D:\Project\BuildTool\HYFiles\Files
copy .\BpImplement\bin\Debug\UFIDA.U9.Cust.HanYu.HanYuBP.dll  D:\Project\BuildTool\HYFiles\Files
copy .\BpImplement\bin\Debug\UFIDA.U9.Cust.HanYu.HanYuBP.pdb  D:\Project\BuildTool\HYFiles\Files
copy .\BpImplement\bin\Debug\UFIDA.U9.Cust.HanYu.HanYuBP.ubfsvc  D:\Project\BuildTool\HYFiles\Files


copy .\BpImplement\UFIDA.U9.Cust.HanYu.InterfaceLogBP.ICreatecInterfaceLogBP.svc  D:\Project\BuildTool\HYFiles\Files
copy .\BpImplement\UFIDA.U9.Cust.HanYu.InterfaceLogBP.IQueryInterfaceLogBP.svc  D:\Project\BuildTool\HYFiles\Files
copy .\BpImplement\UFIDA.U9.Cust.HanYu.InterfaceLogBP.ISubmitDataBP.svc  D:\Project\BuildTool\HYFiles\Files
copy .\BpImplement\UFIDA.U9.Cust.HanYu.InterfaceLogBP.ISubmitInterfaceLogBP.svc  D:\Project\BuildTool\HYFiles\Files

echo 请手工将该bat文件打开，将下面这段内容与D:\yonyou\U9CE\Portal\RestServices\web.config进行合并。
	<service name="{type.FullName}Stub"  behaviorConfiguration="U9SrvTypeBehaviors">
		<endpoint address="" behaviorConfiguration="U9RestSrvBehaviors" binding="basicHttpBinding" contract="{type.Namespace.FullName}.ICreatecInterfaceLogBP" /> 
	</service>
	<service name="{type.FullName}Stub"  behaviorConfiguration="U9SrvTypeBehaviors">
		<endpoint address="" behaviorConfiguration="U9RestSrvBehaviors" binding="basicHttpBinding" contract="{type.Namespace.FullName}.IQueryInterfaceLogBP" /> 
	</service>
	<service name="{type.FullName}Stub"  behaviorConfiguration="U9SrvTypeBehaviors">
		<endpoint address="" behaviorConfiguration="U9RestSrvBehaviors" binding="basicHttpBinding" contract="{type.Namespace.FullName}.ISubmitDataBP" /> 
	</service>
	<service name="{type.FullName}Stub"  behaviorConfiguration="U9SrvTypeBehaviors">
		<endpoint address="" behaviorConfiguration="U9RestSrvBehaviors" binding="basicHttpBinding" contract="{type.Namespace.FullName}.ISubmitInterfaceLogBP" /> 
	</service>


pause
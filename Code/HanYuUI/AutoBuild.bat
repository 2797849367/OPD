
echo reset IIS
echo iisreset

echo beging copy UI dll to portal

copy .\bin\Debug\UFIDA.U9.Cust.HanYu.HanYuUI.WebPart.dll  D:\Project\OPD\Portal\UILib
copy .\bin\Debug\UFIDA.U9.Cust.HanYu.HanYuUI.WebPart.pdb  D:\Project\OPD\Portal\UILib

echo begin run build UI Script
echo 目录：.\..\..\bulk\\u_ui\UIScript\

echo D:\yonyou\UBFCE\U9.VOB.Product.UBF\UBFStudio\Runtime\..\DBScriptExecutor.exe -connStr "User Id=sa;Password=123456;Data Source=127.0.0.1;Initial Catalog=U9CDB;packet size=4096;Max Pool size=1500;persist security info=True" -NotDropDB -NotWriteLog -ExecuteDelete .\..\..\..\..\Project\OPD\bulk\\u_ui\UIScript\

echo ui buid end
pause



echo reset IIS
echo iisreset

echo beging copy UI dll to portal

copy .\bin\Debug\UDIDA.U9.Cust.ZLG.ZLGLockShipUI.WebPart.dll  D:\Project\ZLG\Portal\UILib
copy .\bin\Debug\UDIDA.U9.Cust.ZLG.ZLGLockShipUI.WebPart.pdb  D:\Project\ZLG\Portal\UILib

echo begin run build UI Script
echo 目录：D:\Project\OPD\sql\

echo D:\yonyou\UBFV60\U9.VOB.Product.UBF\UBFStudio\Runtime\..\DBScriptExecutor.exe -connStr "User Id=sa;Password=123456;Data Source=127.0.0.1;Initial Catalog=AnBao;packet size=4096;Max Pool size=1500;persist security info=True" -NotDropDB -NotWriteLog -ExecuteDelete .\..\..\..\Project\ZLG\锁货和报关\锁货\bulk\\u_ui\UIScript\

echo ui buid end
pause


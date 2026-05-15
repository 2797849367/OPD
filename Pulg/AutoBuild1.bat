
echo reset IIS
echo iisreset

echo beging copy componet dll to portal and appserver

copy D:\Project\OPD\Pulg\UFIDA.U9.Cust.OPD.PulgBE\UFIDA.U9.Cust.OPD.PulgBE\bin\Debug\UFIDA.U9.Cust.OPD.PlugBE.dll  D:\yonyou\U9CE\Portal\ApplicationServer\Libs
copy D:\Project\OPD\Pulg\UFIDA.U9.Cust.OPD.PulgBE\UFIDA.U9.Cust.OPD.PulgBE\bin\Debug\UFIDA.U9.Cust.OPD.PlugBE.pdb  D:\yonyou\U9CE\Portal\ApplicationServer\Libs

copy D:\Project\OPD\Pulg\UFIDA.U9.Cust.OPD.PulgBE\UFIDA.U9.Cust.OPD.PulgBE\bin\Debug\UFIDA.U9.Cust.OPD.PlugBE.dll  D:\Project\OPD\Portal\ApplicationServer\Libs
copy D:\Project\OPD\Pulg\UFIDA.U9.Cust.OPD.PulgBE\UFIDA.U9.Cust.OPD.PulgBE\bin\Debug\UFIDA.U9.Cust.OPD.PlugBE.pdb  D:\Project\OPD\Portal\ApplicationServer\Libs

copy D:\Project\OPD\Plug\UFIDA.U9.Cust.OPD.PulgBE\UFIDA.U9.Cust.OPD.PulgBE\UFIDA.U9.Cust.OPD.PlugBE.sub.xml  D:\yonyou\U9CE\Portal\bin

copy D:\Project\OPD\Plug\UFIDA.U9.Cust.OPD.PulgBE\UFIDA.U9.Cust.OPD.PulgBE\UFIDA.U9.Cust.OPD.PlugBE.sub.xml  D:\Project\OPD\Portal\bin
 


echo begin run build component Script
echo DIR1: .\..\..\bulk\\Unconfiged\MetadataScript\
echo DIR2: .\..\..\bulk\\Unconfiged\DBScript\
echo D:\yonyou\UBFV60\U9.VOB.Product.UBF\UBFStudio\Runtime\..\DBScriptExecutor.exe -connStr "User Id=sa;Password=123456;Data Source=DESKTOP-CJ3TI7K;Initial Catalog=AnBao;packet size=4096;Max Pool size=500;Connection Timeout=5;persist security info=True;MultipleActiveResultSets=true;" -NotDropDB -NotWriteLog -ExecuteDelete .\..\..\..\Project\OPD\bulk\\Unconfiged\MetadataScript\ .\..\..\..\Project\OPD\bulk\\Unconfiged\DBScript\

echo componet  buid end
pause


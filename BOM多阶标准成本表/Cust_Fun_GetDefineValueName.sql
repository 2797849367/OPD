 
/****** Object:  UserDefinedFunction [dbo].[Cust_Fun_GetDefineValueName]    Script Date: 2024-08-29 14:44:27 ******/
DROP FUNCTION [dbo].[Cust_Fun_GetDefineValueName]
GO

/****** Object:  UserDefinedFunction [dbo].[Cust_Fun_GetDefineValueName]    Script Date: 2024-08-29 14:44:27 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


/*获取值集值名称 @ValueSetDefCode：值集定义，@DefineValueCode：值集 ，@SysMLFlag:语言*/
CREATE function [dbo].[Cust_Fun_GetDefineValueName](@ValueSetDefCode nvarchar(255), @DefineValueCode nvarchar(255), @SysMLFlag nvarchar(255))
	returns nvarchar(255)
AS 
begin 
    declare @r nvarchar(255)
	SET @r='';
	SELECT top 1 @r = B.Name 
	FROM Base_DefineValue AS A
	INNER JOIN Base_DefineValue_Trl AS B ON A.ID=B.ID 
	INNER JOIN Base_ValueSetDef AS C ON A.ValueSetDef=C.ID
	WHERE C.Code=@ValueSetDefCode AND A.Code=@DefineValueCode AND B.SysMLFlag = @SysMLFlag;
    return @r
end


GO



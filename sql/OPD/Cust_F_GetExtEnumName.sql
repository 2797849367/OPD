 

/****** Object:  UserDefinedFunction [dbo].[Cust_F_GetExtEnumName]    Script Date: 2021/11/19 11:16:28 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	获取枚举名称
-- =============================================
CREATE FUNCTION [dbo].[Cust_F_GetExtEnumName]
(
  @EnumType nvarchar(255),
  @EValue nvarchar(255)
)
RETURNS nvarchar(255)
AS
BEGIN
	declare @EnumName nvarchar(255)
	SET @EnumName = '';

	SELECT @EnumName = D.Name
	FROM UBF_Sys_ExtEnumType AS A
	INNER JOIN UBF_Sys_ExtEnumType_Trl AS B ON A.ID = B.ID AND B.SysMLFlag='zh-CN'
	INNER JOIN UBF_Sys_ExtEnumValue AS C ON A.ID = C.ExtEnumType
	INNER JOIN UBF_Sys_ExtEnumValue_Trl AS D ON D.ID = C.ID AND D.SysMLFlag='zh-CN'
	WHERE A.Code=@EnumType and C.EValue=@EValue;

return @EnumName
--=================================================处理==============================================--
END


GO



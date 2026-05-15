 
/****** Object:  Trigger [Tr_CBO_BOMComponent_1]    Script Date: 2022/1/6 11:15:04 ******/
DROP TRIGGER [dbo].[Tr_CBO_BOMComponent_1]
GO

/****** Object:  Trigger [dbo].[Tr_CBO_BOMComponent_1]    Script Date: 2022/1/6 11:15:04 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
CREATE TRIGGER [dbo].[Tr_CBO_BOMComponent_1]
   ON  [dbo].[CBO_BOMComponent]
   AFTER INSERT 
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for trigger here
	
	UPDATE A SET A.IssueStyle = convert(int,B.DescFlexField_PrivateDescSeg1)
	,A.SetChkAtComplete=case convert(int,B.DescFlexField_PrivateDescSeg1) when 0 then 1 else 0 end
	,A.IsWholeSetIssue=case convert(int,B.DescFlexField_PrivateDescSeg1) when 0 then 1 else 0 end
	FROM CBO_BOMComponent A
	INNER JOIN CBO_ItemMaster AS B ON A.ItemMaster=B.ID 
	INNER JOIN INSERTED AS I ON A.ID = I.ID 
	WHERE B.DescFlexField_PrivateDescSeg1!='' and A.IssueStyle = 0; 
END


GO

ALTER TABLE [dbo].[CBO_BOMComponent] ENABLE TRIGGER [Tr_CBO_BOMComponent_1]
GO



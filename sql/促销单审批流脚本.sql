------------促销单-------------------------
--删除审批维度子表
DELETE FROM [Approval_DimensionFeature] WHERE [ID] in (3015110)
--删除审批维度
DELETE FROM [Approval_Dimension] WHERE [ID] in (3015110)
DELETE FROM [Approval_Dimension_Trl] WHERE [ID] in (3015110)
--删除审批对象
DELETE FROM [Approval_DocumentType] WHERE [ID] =3015110
DELETE FROM [Approval_DocumentType_Trl] WHERE [ID] =3015110


INSERT [Approval_DocumentType] 
( [ID] , [SysVersion] , [EntityType] , [HROrgExpr] , [PositionExpr] , [Code] , [Uri] , [DisplayNameExpr] ) 
VALUES (3015110, 0 , 'UFIDA.U9.Cust.Demo.SaleOrderDocBE.SaleOrderDoc' , 'SaleOrderDoc.Org' , 'GetEmployeeByCreateBy(SaleOrderDoc.CreatedBy)'  , 'SaleOrderDoc' , '7e3d5680-2e8c-4fea-99db-c64e6bc7cab9' , 'SaleOrderDoc.DocNo' )
INSERT [Approval_DocumentType_Trl] ([ID] , [Name] , SysMLFlag) VALUES (3015110, '促销单' , 'zh-CN')

INSERT INTO Approval_Dimension 
( ID,CreatedOn,CreatedBy,DimensionType,Reference,Code,EntityType ) 
VALUES(3015110,'',Host_Name(),1,'98a655de-d396-4f26-bb63-96effede9b8a','AD3015110','UFIDA.U9.Cust.Demo.SaleOrderDocTypeBE.SaleOrderDocType' )
INSERT INTO Approval_Dimension_Trl ( ID,SysMLFlag,Name ) VALUES(90007110,'zh-CN','促销单单据类型' )

INSERT [Approval_DimensionFeature] ( [ID] , [SysVersion] , [ApprovalColumn] , [Dimension] , [DocumentType]) VALUES (3015110, 0 , 'SaleOrderDoc.DocumentType.Code' , 3015110, 3015110)

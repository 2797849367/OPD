namespace UFIDA.U9.Cust.HanYu.InterfaceSV
{
    using Base.Location;
    using Base.Organization;
    using CBO.HR.Department;
    using CBO.HR.Enums;
    using CBO.HR.Operator;
    using CBO.HR.Person;
    using CBO.HR.Position;
    using CBO.Pub.Controller;
    using CBO.SCM.Supplier;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Text;
    using UFIDA.U9.InvDoc.PrdEndCheck;
    using UFSoft.UBF.AopFrame;
    using UFSoft.UBF.Business;
    using UFSoft.UBF.PL;
    using UFSoft.UBF.Transactions;
    using UFSoft.UBF.Util.Context;
    using WebApiSV.InterfaceSV;

    /// <summary>
    /// CreatePerson partial 
    /// </summary>	
    public partial class CreatePerson
    {
        internal BaseStrategy Select()
        {
            return new CreatePersonImpementStrategy();
        }
    }

    #region  implement strategy	
    /// <summary>
    /// Impement Implement
    /// 
    /// </summary>	
    internal partial class CreatePersonImpementStrategy : BaseStrategy
    {
        public CreatePersonImpementStrategy() { }

        public override object Do(object obj)
        {
            CreatePerson bpObj = (CreatePerson)obj;


            UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData result = new UFIDA.U9.Cust.HanYu.InterfaceSV.ResultDTOData();
            result.Status = "";
            result.Msg = "";
            result.DocNo = "";
            result.ID = "0";
            long orgID = UFIDA.U9.Base.Context.LoginOrg.ID;
            string orgCode = UFIDA.U9.Base.Context.LoginOrg.Code;
            string userCode = UFIDA.U9.Base.Context.LoginUser;
            Organization org = Organization.Finder.FindByID(FunSV.uLong(orgID));
            string guid1 = Guid.NewGuid().ToString();
            DateTime timeB = DateTime.Now;
            string StackTrace = "";
            FunSV.SetLog("调用U9接口开始, Guid: " + guid1 + "，创建组织:[" + orgCode + "] 创建用户:[" + userCode + "],接囗功能点:[增加人员基本信息服务],传送原始Json:" + JsonConvert.SerializeObject(bpObj), this.GetType());

            #region 增加人员基本信息服务服务

            try
            {
                if (bpObj == null)
                {
                    throw new Exception("参数传递不正确!");
                }
                else
                {
                    #region 检查字段缺
                    string chkFields = FunSV.ForeachClassProperties<CreatePerson>(bpObj);

                    if (!FunSV.uIsNullOrEmpty(chkFields))
                    {
                        throw new Exception(chkFields);
                    }
                    #endregion 检查字段缺

                    #region 调用增加人员基本信息服务的服务
                    using (UBFTransactionScope scope = new UBFTransactionScope(TransactionOption.Required))
                    {

                        string str = "";
                        long num = 0L;

                        CBO.HR.CBOHRSV.PersonDTO data = new CBO.HR.CBOHRSV.PersonDTO();
                        //人事组织
                        data.HROrgCode = org.Code;
                        //员工类别代码 
                        if (!FunSV.uIsNull(bpObj.PersonCategory))
                        {
                            data.EmployeeCategoryCode = bpObj.PersonCategory;
                        }
                        else
                        {
                            throw new Exception("员工类别编号不为空!");
                        }
                        //员工编号	
                        if (!FunSV.uIsNullOrEmpty(bpObj.EmployeeCode))
                        {
                            data.PersonCode = bpObj.EmployeeCode;
                        }
                        else
                        {
                            throw new Exception("员工编号不为空!");
                        }
                        //姓
                        data.LastName = !FunSV.uIsNullOrEmpty(bpObj.LastName) ? bpObj.LastName : "姓";
                        //名
                        data.FirstName = !FunSV.uIsNullOrEmpty(bpObj.FirstName) ? bpObj.FirstName : "名";
                        //现任业务组织
                        data.BusinessOrgCode = org.Code;
                        //现任部门
                        data.DeptCode = !FunSV.uIsNullOrEmpty(bpObj.Dept) ? bpObj.Dept : "";
                        //现任岗位
                        data.PositionCode = !FunSV.uIsNullOrEmpty(bpObj.Position) ? bpObj.Position : "";
                        //现任职务
                        data.JobCode = !FunSV.uIsNullOrEmpty(bpObj.Job) ? bpObj.Job : "";
                        //性别
                        data.Sex = !FunSV.uIsNullOrEmpty(bpObj.Sex) ? bpObj.Sex : "2";
                        //证件类别
                        data.CertificateType = !FunSV.uIsNullOrEmpty(bpObj.CertificateType) ? bpObj.CertificateType : "";
                        //	国籍
                        data.Country = !FunSV.uIsNullOrEmpty(bpObj.Nationality) ? bpObj.Nationality : "101";
                        //现身份起始日期
                        data.StartDate = FunSV.uDateTime(bpObj.OccupationDate);
                        //离职日期
                        if (!string.IsNullOrWhiteSpace(bpObj.DimissionDate))
                        {
                            data.DimissionDate = FunSV.uDateTime(bpObj.DimissionDate);
                        }
                        //人事归属中心
                        data.OwnerOrgCode = org.Code;
                        //创建组织
                        data.CreateOrgCode = org.Code;
                        //工作人事组织
                        data.WorkingOrgCode = org.Code;
                        //入职日期
                        data.AssgnBeginDate = FunSV.uDateTime(bpObj.EntranceDate);
                        //任职类型 全职	0
                        data.ResponsibilityType = "0";
                        //上级职位代码
                        data.SuperiorPositionCode = "";
                        //上级组织代码
                        data.SuperiorWorkOrgCode = "";


                        try
                        {

                            UFIDA.U9.CBO.HR.Person.EmployeeArchive doc = UFIDA.U9.CBO.HR.Person.EmployeeArchive.Finder.Find("EmployeeCode=@EmployeeCode", new OqlParam(bpObj.EmployeeCode));
                            if (doc == null)
                            {
                                using (ISession session = Session.Open())
                                {
                                    str = data.PersonCode;
                                    this.AddPersonArchiveForSendPersonToOtherOrg(data);
                                    if (!this.IsHasPersons)
                                    {
                                        Base.Contact.Contact contact = this.CreateContact(data);
                                        num = contact.ID;
                                        Person person = this.CreatePerson(data, contact);
                                        EmployeeArchive employeeArchive = this.CreateEmployeeArchive(data, person);
                                        this.WorkRecordID = employeeArchive.ID.ToString();
                                        if (!string.IsNullOrEmpty(data.SuperiorPositionCode))
                                        {
                                            EmployeeJobRelation employeeJobRelation = this.CreateEmloyeeJobRelation(data, person, this.WorkRecordID);
                                        }
                                    }
                                    session.Commit();
                                }
                            }
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            doc = UFIDA.U9.CBO.HR.Person.EmployeeArchive.Finder.Find("EmployeeCode=@EmployeeCode", new OqlParam(bpObj.EmployeeCode));
                            if (doc == null || doc.Person == null)
                            {
                                throw new Exception("员工编号:" + bpObj.EmployeeCode + "生成员工信息失败，无法捕捉异常信息,请重试");
                            }
                            #region 人员修改
                            using (ISession session = Session.Open())
                            {
                                UFIDA.U9.CBO.HR.Person.Person Person = UFIDA.U9.CBO.HR.Person.Person.Finder.FindByID(doc.Person.ID);

                                #region 证件类别
                                if (FunSV.uInt(bpObj.CertificateType) == 0)
                                {
                                    //居民身份证   0 
                                    Person.CertificateType = UFIDA.U9.CBO.HR.Enums.CertificateTypeEnum.PIDCard;
                                }
                                else if (FunSV.uInt(bpObj.CertificateType) == 1)
                                {
                                    //护照  1  
                                    Person.CertificateType = UFIDA.U9.CBO.HR.Enums.CertificateTypeEnum.PassPort;
                                }
                                else if (FunSV.uInt(bpObj.CertificateType) == 2)
                                {
                                    // 驾照  2 
                                    Person.CertificateType = UFIDA.U9.CBO.HR.Enums.CertificateTypeEnum.DrivePermit;
                                }
                                else if (FunSV.uInt(bpObj.CertificateType) == 3)
                                {
                                    //工作证 3 
                                    Person.CertificateType = UFIDA.U9.CBO.HR.Enums.CertificateTypeEnum.EmployeeCard;
                                }
                                else if (FunSV.uInt(bpObj.CertificateType) == 4)
                                {
                                    //	资格证件	4 
                                    Person.CertificateType = UFIDA.U9.CBO.HR.Enums.CertificateTypeEnum.Qualification;
                                }
                                else if (FunSV.uInt(bpObj.CertificateType) == 5)
                                {
                                    //   技能证件    5
                                    Person.CertificateType = UFIDA.U9.CBO.HR.Enums.CertificateTypeEnum.Skill;
                                }
                                else if (FunSV.uInt(bpObj.CertificateType) == 6)
                                {
                                    //   学历学位证件    6
                                    Person.CertificateType = UFIDA.U9.CBO.HR.Enums.CertificateTypeEnum.Degree;
                                }
                                Person.PersonID = !FunSV.uIsNullOrEmpty(bpObj.PersonID) ? bpObj.PersonID : bpObj.EmployeeCode;

                                #endregion 证件类别

                                #region 员工工作记录
                                if (!string.IsNullOrWhiteSpace(bpObj.DimissionDate))
                                {
                                    //离职日期
                                    foreach (EmployeeArchive employeeArchive in Person.EmployeeArchives)
                                    {
                                        employeeArchive.DimissionDate = FunSV.uDateTime(bpObj.DimissionDate);
                                        session.InList(employeeArchive);
                                    }
                                    //离职日期
                                    foreach (EmployeeAssignment employeeAssignment in Person.EmployeeAssignments)
                                    {
                                        employeeAssignment.IsMain = false;
                                        employeeAssignment.AssgnEndDate = FunSV.uDateTime(bpObj.EntranceDate);
                                        session.InList(employeeAssignment);
                                    }
                                }
                                #endregion 员工任职记录

                                session.Commit();
                            }
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.DataCache.FlushCache();
                            UFSoft.UBF.PL.Engine.Cache.PLCacheManager.ObjectCache.FlushCache();
                            doc = UFIDA.U9.CBO.HR.Person.EmployeeArchive.Finder.Find("EmployeeCode=@EmployeeCode", new OqlParam(bpObj.EmployeeCode));
                            #endregion 人员修改
                            //ApproveDoc.ApproveRcv(Rvc1, FunSV.uInt(bpObj.Status));
                            result.Status = "1"; //1.成功 .0.失败
                            result.Msg = "";
                            result.DocNo = string.Format(doc.EmployeeCode);
                            result.ID = string.Format(FunSV.uStr(doc.Person.ID));
                        }
                        catch (Exception ex)
                        {
                            //using (ISession session2 = Session.Open())
                            //{
                            //    Base.Contact.Contact contact2 = Base.Contact.Contact.Finder.FindByID(num);
                            //    if (contact2 != null)
                            //    {
                            //        Person person2 = Person.Finder.Find("LinkMan =" + contact2.ID, new OqlParam[0]);
                            //        if (person2 != null)
                            //        {
                            //            person2.Remove();
                            //        }
                            //    }
                            //    contact2.Remove();
                            //    session2.Commit();
                            //}
                            throw new Exception("员工编码[" + str + "]有数据错误，错误信息为：" + ex.Message + ",请重试");
                        }


                        scope.Commit();
                    }
                    #endregion

                }
            }
            catch (System.Exception ex)
            {
                result.Status = "0";
                result.Msg = "U9服务错误: " + ex.Message;
                result.DocNo = "";
                result.ID = "0";
                StackTrace = ex.StackTrace;

            }
            #endregion 增加人员基本信息服务服务

            DateTime timeE = DateTime.Now;
            TimeSpan ts = timeE.Subtract(timeB);
            string sec = "\r\n【耗时】:" + ts.TotalSeconds.ToString() + "秒";
            FunSV.SetLog("调用U9接口出错位置: " + StackTrace, this.GetType());
            FunSV.SetLog("调用U9接口结束, Guid: " + guid1 + "，返回原始结果:" + result.Msg + sec, this.GetType());
            FunSV.SetLog("调用U9接口返回信息: " + JsonConvert.SerializeObject(result), this.GetType());
            Tools.WriteLogs("接收日志\\人员基本信息", timeB, "增加人员基本信息服务", guid1, JsonConvert.SerializeObject(bpObj), StackTrace + sec, JsonConvert.SerializeObject(result));
            //Tools.InsertU9Log(orgCode, "", "增加人员基本信息服务", Base.Context.LoginUser, JsonConvert.SerializeObject(bpObj), "", result.Status, result.Msg, StackTrace+sec, JsonConvert.SerializeObject(result), result.DocNo, result.ID);

            return result;
        }


        /// <summary>
        /// 添加用于将人员发送到其他组织的人员存档
        /// </summary>
        /// <param name="personDto"></param>
        /// <returns></returns>
        private Person AddPersonArchiveForSendPersonToOtherOrg(CBO.HR.CBOHRSV.PersonDTO personDto)
        {
            string certificateType = personDto.CertificateType;
            long id;
            if (!string.IsNullOrEmpty(personDto.Country))
            {
                if (Country.FindByCode(personDto.Country) != null)
                {
                    id = Country.FindByCode(personDto.Country).ID;
                }
                else
                {
                    id = Country.FindByCode("142").ID;
                }
            }
            else
            {
                id = Country.FindByCode("142").ID;
            }
            Person person = Person.Finder.Find(string.Concat(new object[]
            {
                //"CertificateType = 0 and Nationality =",
                "Nationality =",
                id,
                " and PersonID ='",
                certificateType,
                "'"
            }), new OqlParam[0]);
            Person result;
            if (person != null)
            {
                EmployeeArchive employeeArchive = EmployeeArchive.Finder.Find(string.Concat(new object[]
                {
                    "OwnerOrg =",
                    this.getOrg(personDto.OwnerOrgCode).ID,
                    " and WorkingOrg =",
                    this.getOrg(personDto.WorkingOrgCode).ID,
                    " and Person =",
                    person.ID
                }), new OqlParam[0]);
                if (employeeArchive == null)
                {
                    this.WorkRecordID = this.CreateEmployeeArchive(personDto, person).ID.ToString();
                    if (!string.IsNullOrEmpty(personDto.SuperiorPositionCode))
                    {
                        EmployeeJobRelation employeeJobRelation = this.CreateEmloyeeJobRelation(personDto, person, this.WorkRecordID);
                    }
                }
                else
                {
                    employeeArchive.InnerAge = 20000m;
                    new CBO.HR.CBOHRSV.PersonModifySV
                    {
                        PersonDTOs = new List<CBO.HR.CBOHRSV.PersonDTO>
                        {
                            personDto
                        }
                    }.Do();
                }
                this.IsHasPersons = true;
                result = person;
            }
            else
            {
                this.IsHasPersons = false;
                result = null;
            }
            return result;
        }

        /// <summary>
        /// 是否联系对象
        /// </summary>
        /// <param name="EmployeeCode"></param>
        /// <returns></returns>
        private Base.Contact.Contact IsHasContact(string EmployeeCode)
        {
            Base.Contact.Contact contact = Base.Contact.Contact.FindByCode(EmployeeCode);
            Base.Contact.Contact result;
            if (contact != null)
            {
                result = contact;
            }
            else
            {
                result = null;
            }
            return result;
        }

        /// <summary>
        /// 创建联系对象
        /// </summary>
        /// <param name="personDto"></param>
        /// <returns></returns>
        private Base.Contact.Contact CreateContact(CBO.HR.CBOHRSV.PersonDTO personDto)
        {
            string text = personDto.PersonCode;
            Base.Contact.Contact contact = this.IsHasContact(text);
            int num = 0;
            while (contact != null)
            {
                return contact;
                text += "1";
                contact = this.IsHasContact(text);
                num++;
            }
            Base.Contact.Contact contact2 = Base.Contact.Contact.Create();
            contact2.Code = text;
            contact2.Name = personDto.LastName + personDto.FirstName;
            contact2.ContactType = Base.Contact.ContactTypeEnum.Person;
            contact2.IsEmployeeContact = true;
            if (!string.IsNullOrEmpty(personDto.FirstName))
            {
                contact2.PersonName.FirstName = personDto.FirstName;
            }
            else
            {
                contact2.PersonName.FirstName = "NULL";
            }
            if (!string.IsNullOrEmpty(personDto.LastName))
            {
                contact2.PersonName.LastName = personDto.LastName;
            }
            else
            {
                contact2.PersonName.LastName = "NULL";
            }
            contact2.Gender = Base.Contact.GenderEnum.GetFromValue(int.Parse(personDto.Sex));
            contact2.Effective.IsEffective = true;
            contact2.Effective.EffectiveDate = Base.Context.LoginDate;
            return contact2;
        }

        /// <summary>
        /// 是否人员基本信息
        /// </summary>
        /// <param name="contact"></param>
        private void IsHasPerson(Base.Contact.Contact contact)
        {
            string opath = "LinkMan =" + contact.ID;
            if (Person.Finder.FindAll(opath, new OqlParam[0]).Count > 0)
            {
                throw new Exception("已经存在对应的人员信息，不能新建此员工的人员信息否则新建人员");
            }
        }

        /// <summary>
        /// 创建人员基本信息
        /// </summary>
        /// <param name="personDto"></param>
        /// <param name="contact"></param>
        /// <returns></returns>
        private Person CreatePerson(CBO.HR.CBOHRSV.PersonDTO personDto, Base.Contact.Contact contact)
        {
            Person person = Person.Create();
            person.LinkMan = contact;
            if (!string.IsNullOrEmpty(personDto.Country))
            {
                if (Country.FindByCode(personDto.Country) != null)
                {
                    person.Nationality = Country.FindByCode(personDto.Country);
                }
                else
                {
                    person.Nationality = Country.FindByCode("142");
                }
            }
            else
            {
                person.Nationality = Country.FindByCode("142");
            }
            person.CertificateType = CertificateTypeEnum.PIDCard;
            person.PersonID = personDto.CertificateType;
            person.Name = personDto.LastName + personDto.FirstName;
            if (!string.IsNullOrEmpty(personDto.FirstName))
            {
                person.FirstName = personDto.FirstName;
            }
            else
            {
                person.FirstName = "NULL";
            }
            if (!string.IsNullOrEmpty(personDto.LastName))
            {
                person.LastName = personDto.LastName;
            }
            else
            {
                person.LastName = "NULL";
            }
            person.Sex = contact.Gender;
            person.OccupationDate = personDto.StartDate;
            return person;
        }

        /// <summary>
        /// 创建员工工作记录
        /// </summary>
        /// <param name="personDto"></param>
        /// <param name="person"></param>
        /// <returns></returns>
        private EmployeeArchive CreateEmployeeArchive(CBO.HR.CBOHRSV.PersonDTO personDto, Person person)
        {
            EmployeeArchive employeeArchive = EmployeeArchive.Create(person);
            employeeArchive.CreateOrg = this.getOrg(personDto.CreateOrgCode);
            employeeArchive.OwnerOrg = this.getOrg(personDto.OwnerOrgCode);
            employeeArchive.WorkingOrg = this.getOrg(personDto.WorkingOrgCode);
            employeeArchive.EmployeeCode = personDto.PersonCode;
            employeeArchive.BusinessOrg = this.getOrg(personDto.BusinessOrgCode);
            employeeArchive.PersonCategory = CBO.HR.EmploymentCategory.EmployCategory.Finder.Find(string.Concat(new object[]
            {
                "Code = '",
                personDto.EmployeeCategoryCode,
                "' and Org=",
                employeeArchive.WorkingOrg.ID
            }), new OqlParam[0]);
            if (!string.IsNullOrEmpty(personDto.PositionCode))
            {
                employeeArchive.Position = Position.FindByCode(employeeArchive.BusinessOrg, personDto.PositionCode);
                if (employeeArchive.Position != null && employeeArchive.Position.ID > 0L)
                {
                    employeeArchive.Dept = employeeArchive.Position.Department;
                    employeeArchive.Job = employeeArchive.Position.Job;
                }
                else
                {
                    if (!string.IsNullOrEmpty(personDto.DeptCode))
                    {
                        employeeArchive.Dept = Department.FindByCode(employeeArchive.BusinessOrg, personDto.DeptCode);
                    }
                    if (!string.IsNullOrEmpty(personDto.JobCode))
                    {
                        employeeArchive.Job = CBO.HR.Job.Job.FindByCode(employeeArchive.WorkingOrg, personDto.JobCode);
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(personDto.DeptCode))
                {
                    employeeArchive.Dept = Department.FindByCode(employeeArchive.BusinessOrg, personDto.DeptCode);
                }
                if (!string.IsNullOrEmpty(personDto.JobCode))
                {
                    employeeArchive.Job = CBO.HR.Job.Job.FindByCode(employeeArchive.WorkingOrg, personDto.JobCode);
                }
            }
            employeeArchive.EntranceDate = personDto.AssgnBeginDate;
            employeeArchive.DimissionDate = personDto.DimissionDate;
            employeeArchive.AssignType = AssngTypeEnum.Normal;
            return employeeArchive;
        }

        /// <summary>
        /// 创建员工任职记录
        /// </summary>
        /// <param name="personDto"></param>
        /// <param name="person"></param>
        /// <param name="WorkRecordID"></param>
        /// <returns></returns>
        private EmployeeAssignment CreateEmployeeAssignment(CBO.HR.CBOHRSV.PersonDTO personDto, Person person, string WorkRecordID)
        {
            EmployeeAssignment employeeAssignment = EmployeeAssignment.Create(person);
            employeeAssignment.Sequence = 10;
            employeeAssignment.BusinessOrg = this.getOrg(personDto.BusinessOrgCode);
            employeeAssignment.Employee = EmployeeArchive.Finder.FindByID(long.Parse(WorkRecordID));
            employeeAssignment.PositionStatus = EmPositonStatusEnum.OnPosition;
            employeeAssignment.AssgnBeginDate = personDto.AssgnBeginDate;
            employeeAssignment.CreateOrg = this.getOrg(personDto.CreateOrgCode);
            employeeAssignment.OwnerOrg = this.getOrg(personDto.OwnerOrgCode);
            employeeAssignment.WorkOrg = this.getOrg(personDto.WorkingOrgCode);
            if (!string.IsNullOrEmpty(personDto.PositionCode))
            {
                employeeAssignment.Position = Position.FindByCode(employeeAssignment.BusinessOrg, personDto.PositionCode);
                if (employeeAssignment.Position != null && employeeAssignment.Position.ID > 0L)
                {
                    employeeAssignment.Dept = employeeAssignment.Position.Department;
                    employeeAssignment.Job = employeeAssignment.Position.Job;
                }
                else
                {
                    if (!string.IsNullOrEmpty(personDto.DeptCode))
                    {
                        employeeAssignment.Dept = Department.FindByCode(employeeAssignment.BusinessOrg, personDto.DeptCode);
                    }
                    if (!string.IsNullOrEmpty(personDto.JobCode))
                    {
                        employeeAssignment.Job = CBO.HR.Job.Job.FindByCode(employeeAssignment.WorkOrg, personDto.JobCode);
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(personDto.DeptCode))
                {
                    employeeAssignment.Dept = Department.FindByCode(employeeAssignment.BusinessOrg, personDto.DeptCode);
                }
                if (!string.IsNullOrEmpty(personDto.JobCode))
                {
                    employeeAssignment.Job = CBO.HR.Job.Job.FindByCode(employeeAssignment.WorkOrg, personDto.JobCode);
                }
            }
            employeeAssignment.IsMain = true;
            return employeeAssignment;
        }

        /// <summary>
        /// 创建员工工作汇报关系
        /// </summary>
        /// <param name="personDto"></param>
        /// <param name="person"></param>
        /// <param name="WorkRecordID"></param>
        /// <returns></returns>
        private EmployeeJobRelation CreateEmloyeeJobRelation(CBO.HR.CBOHRSV.PersonDTO personDto, Person person, string WorkRecordID)
        {
            EmployeeJobRelation employeeJobRelation = EmployeeJobRelation.Create(person);
            if (personDto.ResponsibilityType == null)
            {
                employeeJobRelation.ResponsibilityType = ResponsibilityTypeEnum.Administration;
            }
            else
            {
                employeeJobRelation.ResponsibilityType = ResponsibilityTypeEnum.GetFromValue(int.Parse(personDto.ResponsibilityType));
            }
            employeeJobRelation.BeginDate = personDto.AssgnBeginDate;
            employeeJobRelation.SuperiorType = SuperiorTypeEnum.Position;
            employeeJobRelation.SuperiorWorkOrg = this.getOrg(personDto.SuperiorWorkOrgCode);
            employeeJobRelation.SuperiorBusinessOrg = this.getOrg(personDto.BusinessOrgCode);
            if (!string.IsNullOrEmpty(personDto.SuperiorPositionCode))
            {
                employeeJobRelation.SuperiorPosition = CBO.HR.Position.Position.FindByCode(employeeJobRelation.SuperiorBusinessOrg, personDto.SuperiorPositionCode);
            }
            employeeJobRelation.CreateOrg = this.getOrg(personDto.CreateOrgCode);
            employeeJobRelation.OwnerOrg = this.getOrg(personDto.OwnerOrgCode);
            employeeJobRelation.WorkOrg = this.getOrg(personDto.WorkingOrgCode);
            employeeJobRelation.Employee = EmployeeArchive.Finder.FindByID(long.Parse(WorkRecordID));
            return employeeJobRelation;
        }

        /// <summary>
        /// 组织
        /// </summary>
        /// <param name="OrgCode"></param>
        /// <returns></returns>
        private Organization getOrg(string OrgCode)
        {
            return Organization.FindByCode(OrgCode);
        }

        /// <summary>
        /// 工作记录ID
        /// </summary>
        private string WorkRecordID = "";
        /// <summary>
        /// 是否人员基本信息
        /// </summary>
        private bool IsHasPersons = false;
    }

    #endregion


}
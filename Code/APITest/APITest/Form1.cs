using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace APITest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CreateDocWebService.CreateSaleOrderStub clinet = new CreateDocWebService.CreateSaleOrderStub();
            CreateDocWebService.ISVContext context = new CreateDocWebService.ISVContext();
            context.EntCode = "002";
            context.OrgCode = "110";
            context.UserCode = "admin";
            List<CreateDocWebService.UFIDAU9CustDemoSaleeOrderDocBPSODataDTOData> soList = new List<CreateDocWebService.UFIDAU9CustDemoSaleeOrderDocBPSODataDTOData>();
            CreateDocWebService.UFIDAU9CustDemoSaleeOrderDocBPSODataDTOData so = new CreateDocWebService.UFIDAU9CustDemoSaleeOrderDocBPSODataDTOData();
            so.m_customerCode = txtCustomerCode.Text.Trim();
            so.m_moneySpecified = true;
            so.m_money = decimal.Parse(txtMoney.Text);
            soList.Add(so);
            try
            {
                CreateDocWebService.UFIDAU9CustDemoSaleOrderDocSVResultDTOData result =clinet.Do(context, soList.ToArray());
                if (result.m_isSucess)
                    MessageBox.Show("创建成功单号" + result.m_docNo);
                else
                    MessageBox.Show("创建失败：" + result.m_errorMessage);
            }
            catch (Exception ex)
            {

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            CreateSaleOrderSevice.UFIDAU9CustDemoSaleOrderDocSVICreateSaleOrderClient clinet = new CreateSaleOrderSevice.UFIDAU9CustDemoSaleOrderDocSVICreateSaleOrderClient();
            CreateSaleOrderSevice.ISVContext context = new CreateSaleOrderSevice.ISVContext();
            context.EntCode = "002";
            context.OrgCode = "110";
            context.UserCode = "admin";
            List<CreateSaleOrderSevice.UFIDAU9CustDemoSaleeOrderDocBPSODataDTOData> soList = new List<CreateSaleOrderSevice.UFIDAU9CustDemoSaleeOrderDocBPSODataDTOData>();
            CreateSaleOrderSevice.UFIDAU9CustDemoSaleeOrderDocBPSODataDTOData so = new CreateSaleOrderSevice.UFIDAU9CustDemoSaleeOrderDocBPSODataDTOData();
            so.m_customerCode = txtCustomerCode.Text.Trim();
            so.m_money = decimal.Parse(txtMoney.Text);
            soList.Add(so);
            try
            {
                CreateSaleOrderSevice.UFIDAU9CustDemoSaleOrderDocSVResultDTOData result = clinet.Do(context, soList.ToArray());
                if (result.m_isSucess)
                    MessageBox.Show("创建成功单号" + result.m_docNo);
                else
                    MessageBox.Show("创建失败：" + result.m_errorMessage);
            }
            catch (Exception ex)
            {

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CreatePOSevice.CreatePOSRVStub clinet = new CreatePOSevice.CreatePOSRVStub();
            CreatePOSevice.MessageBase[] messageBase = null;
            clinet.Do(GetContext(), null,  out messageBase);
            
        }

        object GetContext()
        {
            List<CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType> sslist = new List<CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType>();

            CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType ss = new CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType();
            ss.Key = "OrgID";
            ss.Value = "1001603185476163";//组织ID;必须填写正确。
            sslist.Add(ss);

            CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType ss0 = new CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType();
            ss0.Key = "UserID";
            ss0.Value = "1001603185478171";//用户ID;必须填写正确。
            sslist.Add(ss0);

            CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType _ss1 = new CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType();
            _ss1.Key = "UserName";
            _ss1.Value = "XXX";//对应单据的制单人
            sslist.Add(_ss1);

            CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType ss2 = new CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType();
            ss2.Key = "CultureName";
            ss2.Value = "zh-CN";
            sslist.Add(ss2);

            CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType ss3 = new CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType();
            ss3.Key = "DefaultCultureName";
            ss3.Value = "zh-CN";
            sslist.Add(ss3);

            CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType ss4 = new CreatePOSevice.ArrayOfKeyValueOfanyTypeanyTypeKeyValueOfanyTypeanyType();
            ss4.Key = "EnterpriseID";
            ss4.Value = "002";//企业编码;必须填写正确。
            sslist.Add(ss4);

            CreatePOSevice.ThreadContext context = new CreatePOSevice.ThreadContext();
            context.nameValueHas = sslist.ToArray();
            return context;
        }
    }
}

using System;
using System.Windows.Forms;
using SAPbobsCOM;

//  SAP MANAGE DI API 2007 SDK Sample
//****************************************************************************
//
//  File:      ChooseCompany.vb
//
//  Copyright (c) SAP MANAGE
//
// THIS CODE AND INFORMATION IS PROVIDED "AS IS" WITHOUT WARRANTY OF
// ANY KIND, EITHER EXPRESSED OR IMPLIED, INCLUDING BUT NOT LIMITED TO
// THE IMPLIED WARRANTIES OF MERCHANTABILITY AND/OR FITNESS FOR A
// PARTICULAR PURPOSE.
//
//****************************************************************************

namespace ProjectTestCompanyDBConnection
{
	public class TestCompanyDBConnection : System.Windows.Forms.Form
	{
        [STAThread]
        static void Main()
        {
            Application.Run(new TestCompanyDBConnection());
        }

        #region "Windows Form Designer generated code "
        public TestCompanyDBConnection() {
			if (m_vb6FormDefInstance == null)
			{
				if (m_InitializingDefInstance)
				{
					m_vb6FormDefInstance = this;
				}
				else
				{
					try
					{
						//For the start-up form, the first instance created is the default instance.
						if (System.Reflection.Assembly.GetExecutingAssembly().EntryPoint.DeclaringType == this.GetType())
						{
							m_vb6FormDefInstance = this;
						}
					}
					catch
					{
					}
				}
			}
			//This call is required by the Windows Form Designer.
			InitializeComponent();
		}
		//Form overrides dispose to clean up the component list.
		protected override void Dispose (bool Disposing)
		{
			if (Disposing)
			{
				if (components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose(Disposing);
		}

		private System.ComponentModel.IContainer components;
		public ToolTip ToolTip1;
		public TextBox Text2;
		public TextBox Text1;
		public Label Label3;
		public Label Label2;
		public GroupBox Frame2;
		public ComboBox Combo1;
		public Label Label1;
		public GroupBox Frame1;
		public Button btnConnect;
		//NOTE: The following procedure is required by the Windows Form Designer
		//It can be modified using the Windows Form Designer.
		//Do not modify it using the code editor.
		public ComboBox cmbDBType;
		public Label Label4;
		public GroupBox GroupBox1;
		public TextBox txtDBPass;
		public TextBox txtDBUser;
		public Label Label5;
		public Label Label6;
        public TextBox txtSLDServer;
        public Label lblSLDServer;
        public TextBox txtB1Server;
        public Label lblB1Server;
        private TextBox txtBoxInfo;
        public Label lblBPCode;
        public TextBox txtBPCode;
        public Label lblItemCode;
        public TextBox txtItemCode;
        public Button btnItem;
        public Button btnBP;
        public TextBox txtLicenseServer;
        public Label lblLicenseServer;
        private GroupBox groupBox2;
        internal Button cmdGetCompanyList;
		[System.Diagnostics.DebuggerStepThrough()]private void InitializeComponent ()
		{
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TestCompanyDBConnection));
            this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.Frame2 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblBPCode = new System.Windows.Forms.Label();
            this.txtBPCode = new System.Windows.Forms.TextBox();
            this.lblItemCode = new System.Windows.Forms.Label();
            this.txtItemCode = new System.Windows.Forms.TextBox();
            this.txtLicenseServer = new System.Windows.Forms.TextBox();
            this.lblLicenseServer = new System.Windows.Forms.Label();
            this.Text2 = new System.Windows.Forms.TextBox();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label3 = new System.Windows.Forms.Label();
            this.Text1 = new System.Windows.Forms.TextBox();
            this.txtSLDServer = new System.Windows.Forms.TextBox();
            this.lblSLDServer = new System.Windows.Forms.Label();
            this.txtB1Server = new System.Windows.Forms.TextBox();
            this.lblB1Server = new System.Windows.Forms.Label();
            this.Frame1 = new System.Windows.Forms.GroupBox();
            this.GroupBox1 = new System.Windows.Forms.GroupBox();
            this.txtDBPass = new System.Windows.Forms.TextBox();
            this.txtDBUser = new System.Windows.Forms.TextBox();
            this.Label5 = new System.Windows.Forms.Label();
            this.Label6 = new System.Windows.Forms.Label();
            this.cmdGetCompanyList = new System.Windows.Forms.Button();
            this.cmbDBType = new System.Windows.Forms.ComboBox();
            this.Label4 = new System.Windows.Forms.Label();
            this.Combo1 = new System.Windows.Forms.ComboBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.btnConnect = new System.Windows.Forms.Button();
            this.txtBoxInfo = new System.Windows.Forms.TextBox();
            this.btnItem = new System.Windows.Forms.Button();
            this.btnBP = new System.Windows.Forms.Button();
            this.Frame2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.Frame1.SuspendLayout();
            this.GroupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Frame2
            // 
            this.Frame2.BackColor = System.Drawing.SystemColors.Control;
            this.Frame2.Controls.Add(this.groupBox2);
            this.Frame2.Controls.Add(this.txtLicenseServer);
            this.Frame2.Controls.Add(this.lblLicenseServer);
            this.Frame2.Controls.Add(this.Text2);
            this.Frame2.Controls.Add(this.Label2);
            this.Frame2.Controls.Add(this.Label3);
            this.Frame2.Controls.Add(this.Text1);
            this.Frame2.Controls.Add(this.txtSLDServer);
            this.Frame2.Controls.Add(this.lblSLDServer);
            this.Frame2.Controls.Add(this.txtB1Server);
            this.Frame2.Controls.Add(this.lblB1Server);
            this.Frame2.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame2.Location = new System.Drawing.Point(267, 12);
            this.Frame2.Name = "Frame2";
            this.Frame2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame2.Size = new System.Drawing.Size(598, 217);
            this.Frame2.TabIndex = 4;
            this.Frame2.TabStop = false;
            this.Frame2.Text = "Application Login Info";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblBPCode);
            this.groupBox2.Controls.Add(this.txtBPCode);
            this.groupBox2.Controls.Add(this.lblItemCode);
            this.groupBox2.Controls.Add(this.txtItemCode);
            this.groupBox2.Location = new System.Drawing.Point(151, 164);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(436, 43);
            this.groupBox2.TabIndex = 27;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Test BO";
            // 
            // lblBPCode
            // 
            this.lblBPCode.BackColor = System.Drawing.SystemColors.Control;
            this.lblBPCode.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblBPCode.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBPCode.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblBPCode.Location = new System.Drawing.Point(221, 17);
            this.lblBPCode.Name = "lblBPCode";
            this.lblBPCode.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblBPCode.Size = new System.Drawing.Size(97, 17);
            this.lblBPCode.TabIndex = 23;
            this.lblBPCode.Text = "BP Code:";
            // 
            // txtBPCode
            // 
            this.txtBPCode.AcceptsReturn = true;
            this.txtBPCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtBPCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBPCode.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBPCode.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtBPCode.Location = new System.Drawing.Point(324, 14);
            this.txtBPCode.MaxLength = 0;
            this.txtBPCode.Name = "txtBPCode";
            this.txtBPCode.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtBPCode.Size = new System.Drawing.Size(103, 20);
            this.txtBPCode.TabIndex = 24;
            this.txtBPCode.Text = "C001";
            // 
            // lblItemCode
            // 
            this.lblItemCode.BackColor = System.Drawing.SystemColors.Control;
            this.lblItemCode.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblItemCode.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemCode.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblItemCode.Location = new System.Drawing.Point(14, 17);
            this.lblItemCode.Name = "lblItemCode";
            this.lblItemCode.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblItemCode.Size = new System.Drawing.Size(97, 17);
            this.lblItemCode.TabIndex = 21;
            this.lblItemCode.Text = "Item Code:";
            // 
            // txtItemCode
            // 
            this.txtItemCode.AcceptsReturn = true;
            this.txtItemCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtItemCode.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtItemCode.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemCode.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtItemCode.Location = new System.Drawing.Point(109, 14);
            this.txtItemCode.MaxLength = 0;
            this.txtItemCode.Name = "txtItemCode";
            this.txtItemCode.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtItemCode.Size = new System.Drawing.Size(103, 20);
            this.txtItemCode.TabIndex = 22;
            this.txtItemCode.Text = "A001";
            // 
            // txtLicenseServer
            // 
            this.txtLicenseServer.AcceptsReturn = true;
            this.txtLicenseServer.BackColor = System.Drawing.SystemColors.Window;
            this.txtLicenseServer.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLicenseServer.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLicenseServer.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtLicenseServer.Location = new System.Drawing.Point(137, 53);
            this.txtLicenseServer.MaxLength = 0;
            this.txtLicenseServer.Name = "txtLicenseServer";
            this.txtLicenseServer.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtLicenseServer.Size = new System.Drawing.Size(441, 20);
            this.txtLicenseServer.TabIndex = 26;
            this.txtLicenseServer.Text = "CNSBOINFRA011.sme.c.ap-cn-1.cloud.xxx:30000";
            // 
            // lblLicenseServer
            // 
            this.lblLicenseServer.BackColor = System.Drawing.SystemColors.Control;
            this.lblLicenseServer.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblLicenseServer.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLicenseServer.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblLicenseServer.Location = new System.Drawing.Point(8, 53);
            this.lblLicenseServer.Name = "lblLicenseServer";
            this.lblLicenseServer.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblLicenseServer.Size = new System.Drawing.Size(116, 17);
            this.lblLicenseServer.TabIndex = 25;
            this.lblLicenseServer.Text = "License Server:";
            // 
            // Text2
            // 
            this.Text2.AcceptsReturn = true;
            this.Text2.BackColor = System.Drawing.SystemColors.Window;
            this.Text2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Text2.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Text2.ForeColor = System.Drawing.SystemColors.WindowText;
            this.Text2.Location = new System.Drawing.Point(412, 124);
            this.Text2.MaxLength = 0;
            this.Text2.Name = "Text2";
            this.Text2.PasswordChar = '*';
            this.Text2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Text2.Size = new System.Drawing.Size(166, 20);
            this.Text2.TabIndex = 8;
            this.Text2.Text = "***";
            // 
            // Label2
            // 
            this.Label2.BackColor = System.Drawing.SystemColors.Control;
            this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label2.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label2.Location = new System.Drawing.Point(8, 124);
            this.Label2.Name = "Label2";
            this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label2.Size = new System.Drawing.Size(116, 17);
            this.Label2.TabIndex = 5;
            this.Label2.Text = "B1 User Name:";
            // 
            // Label3
            // 
            this.Label3.BackColor = System.Drawing.SystemColors.Control;
            this.Label3.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label3.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label3.Location = new System.Drawing.Point(283, 124);
            this.Label3.Name = "Label3";
            this.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label3.Size = new System.Drawing.Size(116, 17);
            this.Label3.TabIndex = 7;
            this.Label3.Text = "B1 User Password:";
            // 
            // Text1
            // 
            this.Text1.AcceptsReturn = true;
            this.Text1.BackColor = System.Drawing.SystemColors.Window;
            this.Text1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.Text1.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Text1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.Text1.Location = new System.Drawing.Point(137, 124);
            this.Text1.MaxLength = 0;
            this.Text1.Name = "Text1";
            this.Text1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Text1.Size = new System.Drawing.Size(125, 20);
            this.Text1.TabIndex = 6;
            this.Text1.Text = "manager";
            // 
            // txtSLDServer
            // 
            this.txtSLDServer.AcceptsReturn = true;
            this.txtSLDServer.BackColor = System.Drawing.SystemColors.Window;
            this.txtSLDServer.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSLDServer.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSLDServer.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtSLDServer.Location = new System.Drawing.Point(137, 83);
            this.txtSLDServer.MaxLength = 0;
            this.txtSLDServer.Name = "txtSLDServer";
            this.txtSLDServer.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSLDServer.Size = new System.Drawing.Size(441, 20);
            this.txtSLDServer.TabIndex = 12;
            // 
            // lblSLDServer
            // 
            this.lblSLDServer.BackColor = System.Drawing.SystemColors.Control;
            this.lblSLDServer.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblSLDServer.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSLDServer.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSLDServer.Location = new System.Drawing.Point(8, 83);
            this.lblSLDServer.Name = "lblSLDServer";
            this.lblSLDServer.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSLDServer.Size = new System.Drawing.Size(116, 17);
            this.lblSLDServer.TabIndex = 11;
            this.lblSLDServer.Text = "SLD Server:";
            // 
            // txtB1Server
            // 
            this.txtB1Server.AcceptsReturn = true;
            this.txtB1Server.BackColor = System.Drawing.SystemColors.Window;
            this.txtB1Server.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtB1Server.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtB1Server.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtB1Server.Location = new System.Drawing.Point(137, 19);
            this.txtB1Server.MaxLength = 0;
            this.txtB1Server.Name = "txtB1Server";
            this.txtB1Server.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtB1Server.Size = new System.Drawing.Size(441, 20);
            this.txtB1Server.TabIndex = 10;
            this.txtB1Server.Text = "CNSBOINFRA011.sme.c.ap-cn-1.cloud.xxx";
            // 
            // lblB1Server
            // 
            this.lblB1Server.BackColor = System.Drawing.SystemColors.Control;
            this.lblB1Server.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblB1Server.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblB1Server.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblB1Server.Location = new System.Drawing.Point(8, 19);
            this.lblB1Server.Name = "lblB1Server";
            this.lblB1Server.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblB1Server.Size = new System.Drawing.Size(116, 17);
            this.lblB1Server.TabIndex = 9;
            this.lblB1Server.Text = "B1 Server:";
            // 
            // Frame1
            // 
            this.Frame1.BackColor = System.Drawing.SystemColors.Control;
            this.Frame1.Controls.Add(this.GroupBox1);
            this.Frame1.Controls.Add(this.cmdGetCompanyList);
            this.Frame1.Controls.Add(this.cmbDBType);
            this.Frame1.Controls.Add(this.Label4);
            this.Frame1.Controls.Add(this.Combo1);
            this.Frame1.Controls.Add(this.Label1);
            this.Frame1.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Frame1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Frame1.Location = new System.Drawing.Point(12, 12);
            this.Frame1.Name = "Frame1";
            this.Frame1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Frame1.Size = new System.Drawing.Size(249, 217);
            this.Frame1.TabIndex = 1;
            this.Frame1.TabStop = false;
            // 
            // GroupBox1
            // 
            this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.GroupBox1.Controls.Add(this.txtDBPass);
            this.GroupBox1.Controls.Add(this.txtDBUser);
            this.GroupBox1.Controls.Add(this.Label5);
            this.GroupBox1.Controls.Add(this.Label6);
            this.GroupBox1.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GroupBox1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.GroupBox1.Location = new System.Drawing.Point(8, 48);
            this.GroupBox1.Name = "GroupBox1";
            this.GroupBox1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.GroupBox1.Size = new System.Drawing.Size(224, 81);
            this.GroupBox1.TabIndex = 11;
            this.GroupBox1.TabStop = false;
            this.GroupBox1.Text = "DB Login Info";
            // 
            // txtDBPass
            // 
            this.txtDBPass.AcceptsReturn = true;
            this.txtDBPass.BackColor = System.Drawing.SystemColors.Window;
            this.txtDBPass.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDBPass.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDBPass.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtDBPass.Location = new System.Drawing.Point(104, 48);
            this.txtDBPass.MaxLength = 0;
            this.txtDBPass.Name = "txtDBPass";
            this.txtDBPass.PasswordChar = '*';
            this.txtDBPass.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDBPass.Size = new System.Drawing.Size(112, 20);
            this.txtDBPass.TabIndex = 8;
            // 
            // txtDBUser
            // 
            this.txtDBUser.AcceptsReturn = true;
            this.txtDBUser.BackColor = System.Drawing.SystemColors.Window;
            this.txtDBUser.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDBUser.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDBUser.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtDBUser.Location = new System.Drawing.Point(104, 16);
            this.txtDBUser.MaxLength = 0;
            this.txtDBUser.Name = "txtDBUser";
            this.txtDBUser.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDBUser.Size = new System.Drawing.Size(112, 20);
            this.txtDBUser.TabIndex = 6;
            // 
            // Label5
            // 
            this.Label5.BackColor = System.Drawing.SystemColors.Control;
            this.Label5.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label5.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label5.Location = new System.Drawing.Point(8, 48);
            this.Label5.Name = "Label5";
            this.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label5.Size = new System.Drawing.Size(89, 17);
            this.Label5.TabIndex = 7;
            this.Label5.Text = "Password:";
            // 
            // Label6
            // 
            this.Label6.BackColor = System.Drawing.SystemColors.Control;
            this.Label6.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label6.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label6.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label6.Location = new System.Drawing.Point(8, 16);
            this.Label6.Name = "Label6";
            this.Label6.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label6.Size = new System.Drawing.Size(73, 17);
            this.Label6.TabIndex = 5;
            this.Label6.Text = "User Name:";
            // 
            // cmdGetCompanyList
            // 
            this.cmdGetCompanyList.Location = new System.Drawing.Point(8, 136);
            this.cmdGetCompanyList.Name = "cmdGetCompanyList";
            this.cmdGetCompanyList.Size = new System.Drawing.Size(224, 23);
            this.cmdGetCompanyList.TabIndex = 6;
            this.cmdGetCompanyList.Text = "Get Company List";
            this.cmdGetCompanyList.Click += new System.EventHandler(this.cmdGetCompanyList_Click);
            // 
            // cmbDBType
            // 
            this.cmbDBType.BackColor = System.Drawing.SystemColors.Window;
            this.cmbDBType.Cursor = System.Windows.Forms.Cursors.Default;
            this.cmbDBType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDBType.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDBType.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cmbDBType.Items.AddRange(new object[] {
            "MSSQL",
            "DB_2",
            "SYBASE",
            "MSSQL2005",
            "MAXDB",
            "MSSQL2008",
            "MSSQL2012",
            "MSSQL2014",
            "HANADB",
            "MSSQL2016",
            "MSSQL2017 = 11",
            "Blank12",
            "Blank13",
            "Blank14",
            "MSSQL2019 = 15",
            "Blank16",
            "MSSQL2022 = 17"});
            this.cmbDBType.Location = new System.Drawing.Point(104, 16);
            this.cmbDBType.Name = "cmbDBType";
            this.cmbDBType.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmbDBType.Size = new System.Drawing.Size(137, 22);
            this.cmbDBType.TabIndex = 4;
            // 
            // Label4
            // 
            this.Label4.BackColor = System.Drawing.SystemColors.Control;
            this.Label4.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label4.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label4.Location = new System.Drawing.Point(8, 16);
            this.Label4.Name = "Label4";
            this.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label4.Size = new System.Drawing.Size(89, 17);
            this.Label4.TabIndex = 5;
            this.Label4.Text = "DB Type";
            // 
            // Combo1
            // 
            this.Combo1.BackColor = System.Drawing.SystemColors.Window;
            this.Combo1.Cursor = System.Windows.Forms.Cursors.Default;
            this.Combo1.Enabled = false;
            this.Combo1.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Combo1.ForeColor = System.Drawing.SystemColors.WindowText;
            this.Combo1.Location = new System.Drawing.Point(104, 176);
            this.Combo1.Name = "Combo1";
            this.Combo1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Combo1.Size = new System.Drawing.Size(137, 22);
            this.Combo1.TabIndex = 2;
            this.Combo1.Text = "TestCN";
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.SystemColors.Control;
            this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label1.Enabled = false;
            this.Label1.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label1.Location = new System.Drawing.Point(8, 176);
            this.Label1.Name = "Label1";
            this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label1.Size = new System.Drawing.Size(89, 17);
            this.Label1.TabIndex = 3;
            this.Label1.Text = "Company DB:";
            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.SystemColors.Control;
            this.btnConnect.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnConnect.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConnect.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnConnect.Location = new System.Drawing.Point(267, 235);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnConnect.Size = new System.Drawing.Size(145, 33);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // txtBoxInfo
            // 
            this.txtBoxInfo.Location = new System.Drawing.Point(13, 274);
            this.txtBoxInfo.Multiline = true;
            this.txtBoxInfo.Name = "txtBoxInfo";
            this.txtBoxInfo.ReadOnly = true;
            this.txtBoxInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtBoxInfo.Size = new System.Drawing.Size(852, 256);
            this.txtBoxInfo.TabIndex = 5;
            this.txtBoxInfo.Text = resources.GetString("txtBoxInfo.Text");
            // 
            // btnItem
            // 
            this.btnItem.BackColor = System.Drawing.SystemColors.Control;
            this.btnItem.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnItem.Enabled = false;
            this.btnItem.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnItem.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnItem.Location = new System.Drawing.Point(485, 235);
            this.btnItem.Name = "btnItem";
            this.btnItem.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnItem.Size = new System.Drawing.Size(145, 33);
            this.btnItem.TabIndex = 6;
            this.btnItem.Text = "Get Item Info";
            this.btnItem.UseVisualStyleBackColor = false;
            this.btnItem.Click += new System.EventHandler(this.btnItem_Click);
            // 
            // btnBP
            // 
            this.btnBP.BackColor = System.Drawing.SystemColors.Control;
            this.btnBP.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnBP.Enabled = false;
            this.btnBP.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBP.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnBP.Location = new System.Drawing.Point(700, 235);
            this.btnBP.Name = "btnBP";
            this.btnBP.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnBP.Size = new System.Drawing.Size(145, 33);
            this.btnBP.TabIndex = 7;
            this.btnBP.Text = "Get BP Info";
            this.btnBP.UseVisualStyleBackColor = false;
            this.btnBP.Click += new System.EventHandler(this.btnBP_Click);
            // 
            // TestCompanyDBConnection
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(877, 542);
            this.Controls.Add(this.btnBP);
            this.Controls.Add(this.btnItem);
            this.Controls.Add(this.txtBoxInfo);
            this.Controls.Add(this.Frame2);
            this.Controls.Add(this.Frame1);
            this.Controls.Add(this.btnConnect);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(184, 250);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TestCompanyDBConnection";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Test SAP Business One Company DB Connection";
            this.Load += new System.EventHandler(this.TestCompanyDBConnection_Load);
            this.Frame2.ResumeLayout(false);
            this.Frame2.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.Frame1.ResumeLayout(false);
            this.GroupBox1.ResumeLayout(false);
            this.GroupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

		}
		#endregion
		#region "Upgrade Support "
		private static TestCompanyDBConnection m_vb6FormDefInstance;
		private static bool m_InitializingDefInstance;
		public static TestCompanyDBConnection DefInstance
		{
			get{
				TestCompanyDBConnection returnValue;
				if (m_vb6FormDefInstance == null || m_vb6FormDefInstance.IsDisposed)
				{
					m_InitializingDefInstance = true;
					m_vb6FormDefInstance = new TestCompanyDBConnection();
					m_InitializingDefInstance = false;
				}
				returnValue = m_vb6FormDefInstance;
				return returnValue;
			}
			set
			{
				m_vb6FormDefInstance = value;
			}
		}
		#endregion
		
		
		
		//****************************************************************************
		// The Recordset is a non-business object.
		// it is an auxiliary object for querying the DB
		//****************************************************************************
		private SAPbobsCOM.Recordset oRecordSet;


        private void TestCompanyDBConnection_Load(object eventSender, EventArgs eventArgs)
        {
            globals_Renamed.InitializeCompany();
            cmbDBType.SelectedIndex = 16;
        }

        private void btnConnect_Click(Object eventSender, EventArgs eventArgs)
		{
            txtBoxInfo.Text =  ("\r\n========================================");
            txtBoxInfo.Text = txtBoxInfo.Text + ("\r\n=== Try to connect B1DI ===");
            txtBoxInfo.Text = txtBoxInfo.Text + ($"时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            // setting the rest of the mandatory properties

            globals_Renamed.oCompany.DbServerType = (BoDataServerTypes)(cmbDBType.SelectedIndex + 1);
            globals_Renamed.oCompany.CompanyDB = Combo1.Text;
			globals_Renamed.oCompany.UserName = Text1.Text;
			globals_Renamed.oCompany.Password = Text2.Text;
            //DBUserName and DBPassword are not necessary while DI connection
            globals_Renamed.oCompany.DbUserName = txtDBUser.Text;
            globals_Renamed.oCompany.DbPassword = txtDBPass.Text;
            globals_Renamed.oCompany.Server = txtB1Server.Text;
            globals_Renamed.oCompany.SLDServer = txtSLDServer.Text;
            globals_Renamed.oCompany.LicenseServer = txtLicenseServer.Text;

            /*
            // ========================================
            // 关键：信任所有 SSL 证书
            // ========================================
            globals_Renamed.oCompany.UseTrusted = false;

            // 选项1：信任所有证书（不验证）
            globals_Renamed.oCompany.Server = globals_Renamed.oCompany.Server + ",TrustServerCertificate=True";

            // 或者使用 SLD 连接时的证书信任设置
            // globals_Renamed.oCompany.SLDServer = globals_Renamed.oCompany.SLDServer + ",TrustServerCertificate=True";
            */



            globals_Renamed.oCompany.UseTrusted = false;

            /*
            // 设置 B1 服务器
            //globals_Renamed.oCompany.Server = txtB1Server.Text;
            if (!string.IsNullOrEmpty(txtB1Server.Text))
            {
                // 构建服务器连接字符串
                string serverString = txtB1Server.Text;
                // 如果需要信任服务器证书
                if (txtTrustB1ServerCertificate.Text.ToLower().Equals("true"))
                {
                    if (!serverString.Contains("TrustServerCertificate"))
                    {
                        serverString += ";TrustServerCertificate=True";
                    }
                }
                // 设置加密连接（如果需要）
                if (txtB1ServerUseSSL.Text.ToLower().Equals("true"))
                {
                    if (!serverString.Contains("Encrypt"))
                    {
                        serverString += ";Encrypt=Yes";
                    }
                }
                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nB1 Server is: " + serverString;
                globals_Renamed.oCompany.Server = serverString;
            }


            // 设置 SLD 服务器
            //globals_Renamed.oCompany.SLDServer = txtSLDServer.Text;
            if (!string.IsNullOrEmpty(txtSLDServer.Text))
            {
                string sldServer = txtSLDServer.Text;

                // SLD 服务器也需要信任证书
                if ((txtTrustSLDServerCertificate.Text.ToLower().Equals("true")) && !sldServer.Contains("TrustServerCertificate"))
                {
                    // 如果 SLD 服务器是 URL 格式，不添加参数
                    if (!sldServer.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    {
                        sldServer += ";TrustServerCertificate=True";
                    }
                }

                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nSLD Server is: " + sldServer;
                globals_Renamed.oCompany.SLDServer = sldServer;
            }
            */

            // Connecting to a company DB
            globals_Renamed.lRetCode = globals_Renamed.oCompany.Connect();
			
			if (globals_Renamed.lRetCode != 0)
			{
				int temp_int = globals_Renamed.lErrCode;
				string temp_string = globals_Renamed.sErrMsg;
				globals_Renamed.oCompany.GetLastError(out temp_int, out temp_string);
				//MessageBox.Show(globals_Renamed.sErrMsg);
                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nError: " + temp_int + temp_string;
			}
			else
			{
                //MessageBox.Show("Connected to " + globals_Renamed.oCompany.CompanyName);

                this.Text = this.Text + ": Connected";
                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nConnected to " + globals_Renamed.oCompany.CompanyName;
                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nInput DB User is: " + txtDBUser.Text;
                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nDB User is: " + globals_Renamed.oCompany.DbUserName;
                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nInput B1 Server is: " + txtB1Server.Text;
                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nB1 Server is: " + globals_Renamed.oCompany.Server;
                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nInput License Server is: " + txtLicenseServer.Text;
                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nLicense Server is: " + globals_Renamed.oCompany.LicenseServer;
                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nInput SLD Server is: " + txtSLDServer.Text;
                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nSLD Server is: " + globals_Renamed.oCompany.SLDServer;

                btnItem.Enabled = true;
                btnBP.Enabled = true;

                /*
				// Disable controls
				Label1.Enabled = false;
				Label2.Enabled = false;
				Label3.Enabled = false;
				Combo1.Enabled = false;
				Text1.Enabled = false;
				Text2.Enabled = false;
				Command1.Enabled = false;
				cmbDBType.Enabled = false;
				cmdGetCompanyList.Enabled = false;
                lblB1Server.Enabled = false;
                lblSLDServer.Enabled = false;
                txtB1Server.Enabled=false;
                txtSLDServer.Enabled=false;

                lblUseSSL.Enabled = false;
                lblTrustServerCertificate.Enabled = false;
                txtUseSSL.Enabled = false;
                txtTrustServerCertificate.Enabled = false;
                */
            }
			
		}
		
		private void cmdGetCompanyList_Click (Object sender, EventArgs e)
		{
			//			int i; // to be used as an index
			
			globals_Renamed.oCompany.DbServerType = (BoDataServerTypes) (cmbDBType.SelectedIndex + 1);
		    globals_Renamed.oCompany.UseTrusted = false;
			globals_Renamed.oCompany.DbUserName = txtDBUser.Text;
			globals_Renamed.oCompany.DbPassword = txtDBPass.Text;

			// once the Server property of the Company is set
			// we may query for a list of companies to choose from
			// this method returns a Recordset object
			try
			{
				oRecordSet = globals_Renamed.oCompany.GetCompanyList();
				
				// Use GetLastError method directly after a function
				// which doesn't have a return code
				// you may also use the On Error GoTo.
				// functions with no return codes throws exceptions
				
				int temp_int = globals_Renamed.lErrCode;
				string temp_string = globals_Renamed.sErrMsg;
				globals_Renamed.oCompany.GetLastError(out temp_int, out temp_string);
				
				if (globals_Renamed.lErrCode != 0)
				{
					MessageBox.Show(globals_Renamed.sErrMsg);
				}
				else
				{
					if (globals_Renamed.oCompany.Connected == false)
					{
						// Load the available company DB names to the combo box
						// the returned Recordset contains 4 fields:
						// dbName - represents the database name
						// cmpName - represents the company name
						// versStr - represents the version number of the company database
						// dbUser - represents the database owner
						// we are interested in the first filed (mandatory property)
						
						// Clear the company list
						Combo1.Items.Clear();
						// Go through the Recordset and extract the db name
						while (!(oRecordSet.EoF == true))
						{
							// add the value of the first field of the Recordset
							Combo1.Items.Add(oRecordSet.Fields.Item(0).Value);
							// move the record pointer to the next row
							oRecordSet.MoveNext();
						}

						// Enable controls
						Label1.Enabled = true;
						Combo1.Enabled = true;
                        btnConnect.Enabled = true;

                        txtBoxInfo.Text = "Get the company list Successfully";
                        /*
						Label2.Enabled = true;
						Label3.Enabled = true;
						Text1.Enabled = true;
						Text2.Enabled = true;
                        lblB1Server.Enabled = true;
                        lblSLDServer.Enabled = true;
                        txtB1Server.Enabled = true;
                        txtSLDServer.Enabled = true;

                        lblUseSSL.Enabled = true;
                        lblTrustServerCertificate.Enabled = true;
                        txtUseSSL.Enabled = true;
                        txtTrustServerCertificate.Enabled = true;
                        */
                    }

                }
				
				if (globals_Renamed.oCompany.Connected == true)
				{
					// if the company object is already connected to a DB
					// you must first Disconnect it before connecting it
					// to a different DB
					// bare in mind that by disconnecting the company object
					// you lose all of the properties (Server, Language)
					btnConnect.Enabled = false;
					Combo1.SelectedText = globals_Renamed.oCompany.CompanyDB;
					Text1.Text = globals_Renamed.oCompany.UserName;
					Text2.Text = globals_Renamed.oCompany.Password;
					this.Text = this.Text + ": Connected";
                    txtBoxInfo.Text = "Already connected to the company "+ globals_Renamed.oCompany.CompanyName + "\r\nwith name of" + globals_Renamed.oCompany.CompanyName;
                }
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				globals_Renamed.InitializeCompany();
			}	
		}

        private void btnItem_Click(object sender, EventArgs e)
        {
            try
            {
                Items oItem = (Items)globals_Renamed.oCompany.GetBusinessObject(BoObjectTypes.oItems);
                String ItemCode = txtItemCode.Text.Trim();
                oItem.GetByKey(ItemCode);
                if (oItem is null) {
                    txtBoxInfo.Text = txtBoxInfo.Text + "\r\nNo recording of the Item Name of "+ ItemCode; } 
                else {
                    txtBoxInfo.Text = txtBoxInfo.Text + "\r\nThe Item Name of " + ItemCode + " is: " + oItem.ItemName;
                }
            }
            catch (Exception ex) {
                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nError occur when retrieving Item: " + ex;
            }

        }
        private void btnBP_Click(object sender, EventArgs e)
        {
            try { 
                BusinessPartners oBP = (BusinessPartners)globals_Renamed.oCompany.GetBusinessObject(BoObjectTypes.oBusinessPartners);
                String BPCode = txtBPCode.Text.Trim();
                oBP.GetByKey(BPCode);
                if (oBP is null)
                {
                    txtBoxInfo.Text = txtBoxInfo.Text + "\r\nNo recording of the BP Name of " + BPCode;
                }
                else
                {
                    txtBoxInfo.Text = txtBoxInfo.Text + "\r\nThe BP Name of " + BPCode + " is: " + oBP.CardName;
                }
            }
            catch (Exception ex)
            {
                txtBoxInfo.Text = txtBoxInfo.Text + "\r\nError occur when retrieving BP: " + ex;
            }
        }

    }
}

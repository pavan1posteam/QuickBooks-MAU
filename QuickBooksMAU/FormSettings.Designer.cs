namespace QuickBooksMAU
{
    partial class FormSettings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lblPosStatus = new System.Windows.Forms.Label();
            this.btnPosSave = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label12 = new System.Windows.Forms.Label();
            this.txtAppName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtAppId = new System.Windows.Forms.TextBox();
            this.chkIsWebItem = new System.Windows.Forms.CheckBox();
            this.txtVersion = new System.Windows.Forms.TextBox();
            this.txtCompanyName = new System.Windows.Forms.TextBox();
            this.txtDbServer = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lblFtpStatus = new System.Windows.Forms.Label();
            this.btnFtpSave = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtUploadTimer = new System.Windows.Forms.NumericUpDown();
            this.txtStoreId = new System.Windows.Forms.TextBox();
            this.txtUploadFolder = new System.Windows.Forms.TextBox();
            this.txtFtpPassword = new System.Windows.Forms.TextBox();
            this.txtFtpUserName = new System.Windows.Forms.TextBox();
            this.txtServer = new System.Windows.Forms.TextBox();
            this.chkStocked = new System.Windows.Forms.CheckBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lblCatstatus = new System.Windows.Forms.Label();
            this.btnCatSave = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnExit = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtUploadTimer)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(639, 461);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lblPosStatus);
            this.tabPage1.Controls.Add(this.btnPosSave);
            this.tabPage1.Controls.Add(this.panel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage1.Size = new System.Drawing.Size(631, 428);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Database Settings";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblPosStatus
            // 
            this.lblPosStatus.AutoSize = true;
            this.lblPosStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPosStatus.Location = new System.Drawing.Point(39, 371);
            this.lblPosStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPosStatus.Name = "lblPosStatus";
            this.lblPosStatus.Size = new System.Drawing.Size(217, 20);
            this.lblPosStatus.TabIndex = 10;
            this.lblPosStatus.Text = "POS Saved Successfully";
            this.lblPosStatus.Visible = false;
            // 
            // btnPosSave
            // 
            this.btnPosSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPosSave.Image = global::QuickBooksMAU.Properties.Resources.C_Users_KONDI_AppData_Local_Packages_Microsoft_SkypeApp_kzf8qxf38zg5c_LocalState_a0985f9c_c564_4cdc_9feb_4c8dba17a80b;
            this.btnPosSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPosSave.Location = new System.Drawing.Point(341, 349);
            this.btnPosSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnPosSave.Name = "btnPosSave";
            this.btnPosSave.Size = new System.Drawing.Size(267, 66);
            this.btnPosSave.TabIndex = 9;
            this.btnPosSave.Text = "Save POS Setting";
            this.btnPosSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPosSave.UseVisualStyleBackColor = true;
            this.btnPosSave.Click += new System.EventHandler(this.btnDbSave_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.txtAppName);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtAppId);
            this.panel1.Controls.Add(this.chkIsWebItem);
            this.panel1.Controls.Add(this.txtVersion);
            this.panel1.Controls.Add(this.txtCompanyName);
            this.panel1.Controls.Add(this.txtDbServer);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 35);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(606, 284);
            this.panel1.TabIndex = 0;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(36, 220);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(87, 20);
            this.label12.TabIndex = 12;
            this.label12.Text = "AppName";
            // 
            // txtAppName
            // 
            this.txtAppName.Location = new System.Drawing.Point(188, 214);
            this.txtAppName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAppName.Name = "txtAppName";
            this.txtAppName.Size = new System.Drawing.Size(329, 26);
            this.txtAppName.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(27, 176);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 20);
            this.label4.TabIndex = 10;
            this.label4.Text = "AppId";
            // 
            // txtAppId
            // 
            this.txtAppId.Location = new System.Drawing.Point(188, 170);
            this.txtAppId.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtAppId.Name = "txtAppId";
            this.txtAppId.Size = new System.Drawing.Size(329, 26);
            this.txtAppId.TabIndex = 9;
            // 
            // chkIsWebItem
            // 
            this.chkIsWebItem.AutoSize = true;
            this.chkIsWebItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsWebItem.Location = new System.Drawing.Point(174, 250);
            this.chkIsWebItem.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chkIsWebItem.Name = "chkIsWebItem";
            this.chkIsWebItem.Size = new System.Drawing.Size(123, 24);
            this.chkIsWebItem.TabIndex = 8;
            this.chkIsWebItem.Text = "IsWebItem";
            this.chkIsWebItem.UseVisualStyleBackColor = true;
            // 
            // txtVersion
            // 
            this.txtVersion.Location = new System.Drawing.Point(188, 129);
            this.txtVersion.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtVersion.Name = "txtVersion";
            this.txtVersion.Size = new System.Drawing.Size(329, 26);
            this.txtVersion.TabIndex = 6;
            // 
            // txtCompanyName
            // 
            this.txtCompanyName.Location = new System.Drawing.Point(188, 75);
            this.txtCompanyName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.Size = new System.Drawing.Size(329, 26);
            this.txtCompanyName.TabIndex = 5;
            // 
            // txtDbServer
            // 
            this.txtDbServer.Location = new System.Drawing.Point(188, 19);
            this.txtDbServer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtDbServer.Name = "txtDbServer";
            this.txtDbServer.Size = new System.Drawing.Size(329, 26);
            this.txtDbServer.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(27, 138);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(78, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Version";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(27, 82);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 22);
            this.label2.TabIndex = 1;
            this.label2.Text = "Company Name";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(27, 26);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Server";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.lblFtpStatus);
            this.tabPage2.Controls.Add(this.btnFtpSave);
            this.tabPage2.Controls.Add(this.panel2);
            this.tabPage2.Location = new System.Drawing.Point(4, 29);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage2.Size = new System.Drawing.Size(631, 428);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "FTP";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // lblFtpStatus
            // 
            this.lblFtpStatus.AutoSize = true;
            this.lblFtpStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFtpStatus.Location = new System.Drawing.Point(44, 382);
            this.lblFtpStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFtpStatus.Name = "lblFtpStatus";
            this.lblFtpStatus.Size = new System.Drawing.Size(271, 20);
            this.lblFtpStatus.TabIndex = 15;
            this.lblFtpStatus.Text = "FtpSetting Saved Successfully!";
            this.lblFtpStatus.Visible = false;
            // 
            // btnFtpSave
            // 
            this.btnFtpSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFtpSave.Image = global::QuickBooksMAU.Properties.Resources.FTP;
            this.btnFtpSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFtpSave.Location = new System.Drawing.Point(388, 358);
            this.btnFtpSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnFtpSave.Name = "btnFtpSave";
            this.btnFtpSave.Size = new System.Drawing.Size(230, 71);
            this.btnFtpSave.TabIndex = 14;
            this.btnFtpSave.Text = "Save Ftp Setting";
            this.btnFtpSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnFtpSave.UseVisualStyleBackColor = true;
            this.btnFtpSave.Click += new System.EventHandler(this.btnFtpSave_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.txtUploadTimer);
            this.panel2.Controls.Add(this.txtStoreId);
            this.panel2.Controls.Add(this.txtUploadFolder);
            this.panel2.Controls.Add(this.txtFtpPassword);
            this.panel2.Controls.Add(this.txtFtpUserName);
            this.panel2.Controls.Add(this.txtServer);
            this.panel2.Controls.Add(this.chkStocked);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(12, 25);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(606, 322);
            this.panel2.TabIndex = 0;
            // 
            // txtUploadTimer
            // 
            this.txtUploadTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUploadTimer.Location = new System.Drawing.Point(270, 274);
            this.txtUploadTimer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUploadTimer.Name = "txtUploadTimer";
            this.txtUploadTimer.Size = new System.Drawing.Size(180, 26);
            this.txtUploadTimer.TabIndex = 13;
            // 
            // txtStoreId
            // 
            this.txtStoreId.Location = new System.Drawing.Point(262, 18);
            this.txtStoreId.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtStoreId.Name = "txtStoreId";
            this.txtStoreId.Size = new System.Drawing.Size(314, 26);
            this.txtStoreId.TabIndex = 12;
            // 
            // txtUploadFolder
            // 
            this.txtUploadFolder.Location = new System.Drawing.Point(262, 195);
            this.txtUploadFolder.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtUploadFolder.Name = "txtUploadFolder";
            this.txtUploadFolder.Size = new System.Drawing.Size(314, 26);
            this.txtUploadFolder.TabIndex = 11;
            // 
            // txtFtpPassword
            // 
            this.txtFtpPassword.Location = new System.Drawing.Point(262, 151);
            this.txtFtpPassword.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFtpPassword.Name = "txtFtpPassword";
            this.txtFtpPassword.Size = new System.Drawing.Size(314, 26);
            this.txtFtpPassword.TabIndex = 10;
            // 
            // txtFtpUserName
            // 
            this.txtFtpUserName.Location = new System.Drawing.Point(262, 106);
            this.txtFtpUserName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFtpUserName.Name = "txtFtpUserName";
            this.txtFtpUserName.Size = new System.Drawing.Size(314, 26);
            this.txtFtpUserName.TabIndex = 9;
            // 
            // txtServer
            // 
            this.txtServer.Location = new System.Drawing.Point(262, 61);
            this.txtServer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtServer.Name = "txtServer";
            this.txtServer.Size = new System.Drawing.Size(314, 26);
            this.txtServer.TabIndex = 8;
            // 
            // chkStocked
            // 
            this.chkStocked.AutoSize = true;
            this.chkStocked.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.chkStocked.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkStocked.Location = new System.Drawing.Point(262, 235);
            this.chkStocked.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.chkStocked.Name = "chkStocked";
            this.chkStocked.Size = new System.Drawing.Size(208, 26);
            this.chkStocked.TabIndex = 7;
            this.chkStocked.Text = "Stocked Items Only";
            this.chkStocked.UseVisualStyleBackColor = true;
            this.chkStocked.CheckedChanged += new System.EventHandler(this.chkStocked_CheckedChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(490, 278);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(81, 20);
            this.label11.TabIndex = 6;
            this.label11.Text = "(MINUS)";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(32, 285);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(195, 22);
            this.label10.TabIndex = 5;
            this.label10.Text = "Upload Time Interval";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(32, 202);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(180, 22);
            this.label9.TabIndex = 4;
            this.label9.Text = "Upload Folder FTP";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(32, 159);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(97, 22);
            this.label8.TabIndex = 3;
            this.label8.Text = "Password";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(32, 114);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(109, 22);
            this.label7.TabIndex = 2;
            this.label7.Text = "User Name";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(32, 69);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 22);
            this.label6.TabIndex = 1;
            this.label6.Text = "Server";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(32, 25);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 22);
            this.label5.TabIndex = 0;
            this.label5.Text = "Store Id";
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.lblCatstatus);
            this.tabPage3.Controls.Add(this.btnCatSave);
            this.tabPage3.Controls.Add(this.dataGridView1);
            this.tabPage3.Location = new System.Drawing.Point(4, 29);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tabPage3.Size = new System.Drawing.Size(631, 428);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Categories";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // lblCatstatus
            // 
            this.lblCatstatus.AutoSize = true;
            this.lblCatstatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCatstatus.Location = new System.Drawing.Point(46, 379);
            this.lblCatstatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCatstatus.Name = "lblCatstatus";
            this.lblCatstatus.Size = new System.Drawing.Size(260, 20);
            this.lblCatstatus.TabIndex = 2;
            this.lblCatstatus.Text = "Category Saved Successfully!";
            this.lblCatstatus.Visible = false;
            // 
            // btnCatSave
            // 
            this.btnCatSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCatSave.Image = global::QuickBooksMAU.Properties.Resources.FTP;
            this.btnCatSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCatSave.Location = new System.Drawing.Point(374, 355);
            this.btnCatSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnCatSave.Name = "btnCatSave";
            this.btnCatSave.Size = new System.Drawing.Size(244, 60);
            this.btnCatSave.TabIndex = 1;
            this.btnCatSave.Text = "Save Categories";
            this.btnCatSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCatSave.UseVisualStyleBackColor = true;
            this.btnCatSave.Click += new System.EventHandler(this.btnCatSave_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 9);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.Size = new System.Drawing.Size(606, 338);
            this.dataGridView1.TabIndex = 0;
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Image = global::QuickBooksMAU.Properties.Resources.C_Users_KONDI_AppData_Local_Packages_Microsoft_SkypeApp_kzf8qxf38zg5c_LocalState_165609b1_08da_4e25_be4b_91570a19c2aa;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(424, 471);
            this.btnExit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(201, 64);
            this.btnExit.TabIndex = 10;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // FormSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(644, 551);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.tabControl1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FormSettings";
            this.Text = "FormSettings";
            this.Load += new System.EventHandler(this.FormSettings_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtUploadTimer)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtVersion;
        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.TextBox txtDbServer;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnPosSave;
        private System.Windows.Forms.CheckBox chkIsWebItem;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblPosStatus;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.NumericUpDown txtUploadTimer;
        private System.Windows.Forms.TextBox txtStoreId;
        private System.Windows.Forms.TextBox txtUploadFolder;
        private System.Windows.Forms.TextBox txtFtpPassword;
        private System.Windows.Forms.TextBox txtFtpUserName;
        private System.Windows.Forms.TextBox txtServer;
        private System.Windows.Forms.CheckBox chkStocked;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnFtpSave;
        private System.Windows.Forms.Label lblFtpStatus;
        private System.Windows.Forms.Label lblCatstatus;
        private System.Windows.Forms.Button btnCatSave;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtAppName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAppId;
    }
}
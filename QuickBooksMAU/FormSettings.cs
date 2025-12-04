using QuickBooksMAU.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.IO;

namespace QuickBooksMAU
{
    public partial class FormSettings : Form
    {
        public FormSettings()
        {
            
            InitializeComponent();
        
            ClsSetting sobj=new ClsSetting();
            EncryptDecrypt eobj = new EncryptDecrypt();
            sobj.LoadSettings();
            
            txtDbServer.Text = sobj.DbServer;
            txtCompanyName.Text = sobj.POSCompanyName;
            txtVersion.Text = sobj.PosVersion;
            txtAppId.Text = sobj.AppId;
            txtAppName.Text = sobj.AppName;
            chkIsWebItem.Checked = sobj.IsWebItem;
   
            txtServer.Text = sobj.FTPServer;
            txtStoreId.Text = sobj.StoreId;
            txtFtpUserName.Text = sobj.FtpUserName;
            txtFtpPassword.Text =sobj.FtpPassword==null?"": eobj.Decrypt(sobj.FtpPassword,"ASI");       
            txtUploadFolder.Text = sobj.FTPUpFolder;           
            chkStocked.Checked = Convert.ToBoolean(sobj.StockedItems);

            DataTable dt = new DataTable();
            string jsoncats;
            if (File.Exists(@"config\cats.txt"))
            {
                var FileStream = new FileStream(@"config\cats.txt", FileMode.Open, FileAccess.Read);
                using (var StreamReader = new StreamReader(FileStream, Encoding.UTF8))
                {
                    jsoncats = StreamReader.ReadToEnd();
                }
                if (jsoncats != "null")
                {
                    dt = JsonConvert.DeserializeObject<DataTable>(jsoncats);
                }
                
            }       
     
            clsQuickBooks obj = new clsQuickBooks();
            
           var list= obj.GetCategory(sobj.AppId, sobj.AppName, sobj.PosVersion, sobj.ConnectionString);
           
            var cats=loadcats();
           
            if (cats != null)
            {            
                var catlist = (from l in list
                               join c in cats on l.CategoryId equals c.CategoryId into rt
                               from tr in rt.DefaultIfEmpty() 
                               select new clscategories
                               {
                                   CategoryId=l.CategoryId,
                                   CategoryName =l.CategoryName,
                                   TaxCode =l.TaxCode,
                                  Select = tr == null ? false : tr.Select
                               }).ToList();
                var bindingList = new BindingList<clscategories>(catlist);

                var source = new BindingSource(bindingList,null);
                dataGridView1.DataSource = source;
             
            }
            else 
            {             
                var catlist = list;
                if (catlist != null)
                {
                    var bindingList = new BindingList<PosCategoryModel>(catlist);

                    var source = new BindingSource(bindingList, null);
                    dataGridView1.DataSource = source;
                }
            } 
            
            foreach (DataRow dr in dt.Rows)
            {
                foreach (DataGridViewRow dgvr in dataGridView1.Rows)
                {
                    if (dgvr.Cells["CategoryId"].FormattedValue.ToString().ToUpper()==dr["CategoryId"].ToString().ToUpper())
                    {
                        dgvr.Cells["Select"].Value = "True";
                        break;
                    }
                }
            }
        }
        public clscategories[] loadcats()
        {
           
            string jsoncats="";
            if (File.Exists(@"config\cats.txt"))
            {
                var fileStream = new FileStream(@"config\cats.txt", FileMode.Open, FileAccess.Read);
                using (var streamReader = new StreamReader(fileStream, Encoding.UTF8))
                {
                    jsoncats = streamReader.ReadToEnd();
                }
                
            }            
            else
            {
                JsonSerializer serializer = new JsonSerializer();
                if (!File.Exists(@"config\cats.txt"))
                {
                    var mfile = File.Create(@"config\cats.txt");
                    mfile.Close();
                }
                using (StreamWriter sw = new StreamWriter(@"config\cats.txt"))
                using (JsonTextWriter writer = new JsonTextWriter(sw))
                {
                    serializer.Serialize(writer,null);
                    sw.Close();
                    writer.Close();
                }
            }
            clscategories[] clscat = JsonConvert.DeserializeObject<clscategories[]>(jsoncats);
          
            return clscat;
        }
        private void btnDbSave_Click(object sender, EventArgs e)//Save DB or POS Setting Button
        {
      
            if (txtDbServer.Text.Length == 0 || txtCompanyName.Text.Length == 0 || txtVersion.Text.Length == 0 || txtAppId.Text.Length == 0 || txtAppName.Text.Length == 0)
            {

                MessageBox.Show("All fields are mandatory!!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else {
                clsDBsettings obj = new clsDBsettings();
                obj.server = txtDbServer.Text;
                obj.companyName = txtCompanyName.Text;
                obj.version =txtVersion.Text;
                obj.AppId = txtAppId.Text;
                obj.AppName = txtAppName.Text;
                obj.IsWebItem = chkIsWebItem.Checked;
                JsonSerializer serializer = new JsonSerializer();
                if (!File.Exists(@"config\dbsettings.txt"))
                {
                    var mfile = File.Create(@"config\dbsettings.txt"); 
                    mfile.Close(); 
                }
                using (StreamWriter sw = new StreamWriter(@"config\dbsettings.txt"))
                using (JsonTextWriter writer = new JsonTextWriter(sw))
                {
                    serializer.Serialize(writer, obj);
                    sw.Close();
                    writer.Close();
                    lblPosStatus.Visible = true;
                }            
            }
        }

        private void btnFtpSave_Click(object sender, EventArgs e)//Save FTP Settings Button
        {           
            if (txtStoreId.Text.Length == 0 || txtServer.Text.Length == 0 || txtFtpUserName.Text.Length == 0 || txtFtpPassword.Text.Length == 0 || txtUploadFolder.Text.Length == 0)
            {
                MessageBox.Show("All fields are mandatory!!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {              
                EncryptDecrypt ed = new EncryptDecrypt();
                ClsFtpSettings ftpsetting = new ClsFtpSettings();
                ftpsetting.StoreID = txtStoreId.Text;
                ftpsetting.FtpServer = txtServer.Text;
                ftpsetting.FtpUserName = txtFtpUserName.Text;
                ftpsetting.FtpPassword =ed.Encrypt(txtFtpPassword.Text,"ASI");
                ftpsetting.UpFolder = txtUploadFolder.Text;
                ftpsetting.StockedItems = chkStocked.Checked;
                ftpsetting.UpTime = (int)txtUploadTimer.Value;

                JsonSerializer serializer = new JsonSerializer();
                using (StreamWriter sw = new StreamWriter(@"config\ftpsettings.txt"))
                using (JsonTextWriter writer = new JsonTextWriter(sw))
                {
                    serializer.Serialize(writer, ftpsetting);
                    sw.Close();
                    writer.Close();
                }
            }
            lblFtpStatus.Visible = true;
        }

        private void btnCatSave_Click(object sender, EventArgs e)//Save Categories Button
        {
            DataTable dt = new DataTable();

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                dt.Columns.Add(col.Name);
            }
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["Select"].FormattedValue.ToString().ToUpper() == "TRUE")
                {
                    DataRow dRow = dt.NewRow();
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        dRow[cell.ColumnIndex] = cell.Value;
                    }
                    dt.Rows.Add(dRow);
                }
            }

            if (dt.Rows.Count <= 0)
            {
                MessageBox.Show(" Select Categories ", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            dt.TableName="dt";
            DataView dv = new DataView(dt);
            DataTable dt1 = dv.ToTable("dt", false, "Select", "CategoryId", "CategoryName", "TaxCode");
            string JSONresult;
            JSONresult = JsonConvert.SerializeObject(dt1);
            
            if (File.Exists(@"config\cats.txt"))
            {
                var fcat = File.Create(@"config\cats.txt"); 
                fcat.Close();
            }
            using (StreamWriter sw = new StreamWriter(@"config\cats.txt"))
            {
                sw.Write(JSONresult);
                sw.Dispose();
                sw.Close();
            }
            lblCatstatus.Visible = true;
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        CheckBox HeaderCheckBox = null;
        bool IsHeaderCheckBoxClicked = false;

        private void AddHeaderCheckBox()
        {
            HeaderCheckBox = new CheckBox();
            HeaderCheckBox.Size = new Size(15, 15);
            // Add the checkBox into the DataGridView
            this.dataGridView1.Controls.Add(HeaderCheckBox);
        }
        // Now HeaderCheckBox Click Event

        private void HeaderCheckBoxClick(CheckBox HCheckBox)
        {
            IsHeaderCheckBoxClicked = true;
            foreach (DataGridViewRow dgvr in dataGridView1.Rows)
            {
                ((DataGridViewCheckBoxCell)dgvr.Cells["Select"]).Value = HCheckBox.Checked;
                dataGridView1.RefreshEdit();
                IsHeaderCheckBoxClicked = false;
            }
        }
        private void HeaderCheckBox_MouseClick(object sender, MouseEventArgs e)
        {
            HeaderCheckBoxClick((CheckBox)sender);
        }

        private void FormSettings_Load(object sender, EventArgs e)
        {
            AddHeaderCheckBox();
            HeaderCheckBox.MouseClick += new MouseEventHandler(HeaderCheckBox_MouseClick);
        }

        private void chkStocked_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}

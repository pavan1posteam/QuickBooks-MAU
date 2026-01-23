using QuickBooksMAU.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuickBooksMAU;
namespace QuickBooksMAU
{
    public partial class FormMain : Form
    {
        ClsSetting setting = new ClsSetting();
        private static string Argsprams { get; set; }
        public FormMain() { }
        public FormMain( string [] args)
        {
            InitializeComponent();
            if (args.Length > 0)
            {
                Argsprams = args[0];
            }
            else
            {
                Argsprams = "";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (File.Exists("config//dbsettings.txt") & File.Exists("config//ftpsettings.txt"))
            {
                setting.LoadSettings();
                btnUpload.Enabled = true;
            }
            else
            {
                btnUpload.Enabled = false;
            }
            //if (!string.IsNullOrEmpty(Argsprams))
            //{
            //    await Task.Run(() => Uploading());
            //    Environment.Exit(0);
            //}
        }

        private void btnUpload_Click(object sender, EventArgs e)//Upload Button
        {
            Uploading();
        }
        public void showstatus(string str)
        {
            var itm = str;
            listBox1.Items.Add(itm);
            listBox1.Refresh();
        }
        private void Uploading()
        {
            showstatus("Loading Settings...");
            clsQuickBooks qobj = new clsQuickBooks();
            ClsSetting sobj = new ClsSetting();
            sobj.LoadSettings();

            showstatus("Connecting to the POS " + sobj.POSCompanyName + " Company...");
            var taxlist= qobj.GetTax(sobj.AppId, sobj.AppName, sobj.PosVersion, sobj.ConnectionString);
            var poslist= qobj.GetItem(sobj.AppId,sobj.AppName,sobj.PosVersion,sobj.ConnectionString);
            showstatus("Generating Product File.....");
            showstatus("Inventory Count: "+poslist.Count);
            var prodlist = qobj.GenerateProductList(poslist,taxlist,sobj.IsWebItem,sobj.StockedItems,Convert.ToInt32(sobj.StoreId));
            //MessageBox.Show(prodlist.Count.ToString());
            showstatus("Generating Csv File........");
            string filename=GenerateCSV.GenerateCSVFile(prodlist, "PRODUCT", Convert.ToInt32(sobj.StoreId));
            showstatus("Uploading file to FTP server...");
            Upload(@"Upload//"+filename);
            File.Delete(@"Upload//" + filename);
        }
        public string Upload(string filename, string location = "")
        {
            setting.LoadSettings(); 
            EncryptDecrypt ed = new EncryptDecrypt();

            string FtpServerIP = setting.FTPServer;
            string FtpUserName = setting.FtpUserName;
            string FtpPassword = ed.Decrypt(setting.FtpPassword,"ASI");
            FileInfo file = new FileInfo(filename);
            FtpWebRequest reqFTP;
            if(string.IsNullOrEmpty(location))
                reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri("ftp://" + FtpServerIP + "/" + setting.FTPUpFolder + "/" + file.Name));
            else
                reqFTP = (FtpWebRequest)FtpWebRequest.Create(new Uri("ftp://" + FtpServerIP + "/" + location + "/" + file.Name));
            // Provide the Web Permission Credentials
            reqFTP.Credentials = new NetworkCredential(FtpUserName, FtpPassword);

            //By defalut KeepAlive is true, where the control connection is not closed after a command is executed
            reqFTP.KeepAlive = false;

            // Specify the command to be executed
            reqFTP.Method = WebRequestMethods.Ftp.UploadFile;

            // Specify the Data Transfer Type
            reqFTP.UseBinary = true;

            // Notify the server about the size of the upload file
            reqFTP.ContentLength = file.Length;

            // The buffer size is set to 2KB
            int buffLength = 2048;
            byte[] buff = new byte[buffLength];
            int ContentLen;

            // Open a FileStream(System.IO.FileStream) to read  the file to be uploaded
            FileStream fs = file.OpenRead();
            try 
            {
                // Stream to which the file to be upload is written
                Stream strm = reqFTP.GetRequestStream();

                // Read from the file stream 2kb at a time
                ContentLen = fs.Read(buff, 0, buffLength);

                // Till Stream content ends
                while (ContentLen != 0)
                {
                    // Write Content from the file stream to the 
                    // FTP Upload Stream
                    strm.Write(buff, 0, ContentLen);
                    ContentLen = fs.Read(buff, 0, buffLength);
                }

                // Close the file stream and the Request Stream
                strm.Close();
                fs.Close();
                if (string.IsNullOrEmpty(location))
                    showstatus(" Upload " + filename + " completed");
                return "SUCCESS";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Upload Error");
            }
            return "Failed";
        }
        private void btnSetting_Click(object sender, EventArgs e)//Setting Button
        {
            FormSettings fs = new FormSettings();
            fs.ShowDialog();
            Cursor.Current = Cursors.WaitCursor;
            Cursor.Current = Cursors.Default;
        }

        private void btnExit_Click(object sender, EventArgs e)//Exit Button
        {
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            if (Argsprams != "")
            {
                //btnSetting.PerformClick();
                btnUpload.PerformClick();
                Environment.Exit(Environment.ExitCode);
            }
            
        }
    }
}

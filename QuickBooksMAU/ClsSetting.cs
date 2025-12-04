using Newtonsoft.Json;
using QuickBooksMAU.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickBooksMAU
{
    public class ClsSetting
    {
        public string ConnectionString = "";
        public string StoreId { get; set; }
        public string FTPServer { get; set; }
        public string FtpUserName { get; set; }
        public string FtpPassword { get; set; }
        public string FTPUpFolder { get; set; }
        public bool StockedItems { get; set; }
        public int UpTime { set; get; }
        public string DbServer { set; get; }
        public string POSCompanyName { set; get; }
        public string PosVersion { set; get; }
        public bool IsWebItem { set; get; }
        public string AppId { get; set; }
        public string AppName { get; set; }

        public void LoadSettings()
        {
            string jsoncats;
            if (File.Exists("config//dbsettings.txt") & File.Exists("config//ftpsettings.txt"))
            {
                var FileStream = new FileStream(@"config\dbsettings.txt", FileMode.Open, FileAccess.Read);
                using (var StreamReader = new StreamReader(FileStream, Encoding.UTF8))
                {
                    jsoncats = StreamReader.ReadToEnd();
                }
                clsDBsettings clsdb = JsonConvert.DeserializeObject<clsDBsettings>(jsoncats);
            
                if (clsdb != null)
                {
                    DbServer = clsdb.server;
                    PosVersion = clsdb.version;
                    POSCompanyName = clsdb.companyName;
                    IsWebItem = clsdb.IsWebItem;
                    AppId = clsdb.AppId;
                    AppName = clsdb.AppName;

                    ConnectionString = "Computer Name=" + DbServer + ";Company Data=" + POSCompanyName + ";Version=" + PosVersion;
                }

                FileStream = new FileStream(@"config\ftpsettings.txt", FileMode.Open, FileAccess.Read);
                using (var StreamReader = new StreamReader(FileStream, Encoding.UTF8))
                {
                    jsoncats = StreamReader.ReadToEnd();
                }

                ClsFtpSettings clsftp = JsonConvert.DeserializeObject<ClsFtpSettings>(jsoncats);
                if (clsftp != null)
                {
                    StoreId = clsftp.StoreID;
                    FTPServer = clsftp.FtpServer;
                    FtpUserName = clsftp.FtpUserName;
                    FtpPassword = clsftp.FtpPassword;
                    FTPUpFolder = clsftp.UpFolder;
                    StockedItems = clsftp.StockedItems;
                    UpTime = clsftp.UpTime;
                }
            }
        }
    }

    
    public class clsDBsettings
    {
        public string server { set; get; }
        public string companyName { set; get; }
        public string version { get; set; }
        public bool IsWebItem { get; set; }
        public string AppId { get; set; }
        public string AppName { get; set; }

    }

       
}

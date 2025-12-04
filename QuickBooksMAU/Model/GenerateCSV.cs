using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace QuickBooksMAU.Model
{
    public class GenerateCSV
    {
        public string GenerateCSVFile(DataTable dt,string Name)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                int count = 1;
                int totalColumns = dt.Columns.Count;
                foreach (DataColumn dr in dt.Columns)
                {
                    sb.Append(dr.ColumnName);
                    if (count != totalColumns)
                    {
                        sb.Append(",");
                    }
                    count++;
                }
                sb.AppendLine();

                string value = string.Empty;
                foreach (DataRow dr in dt.Rows)
                {
                    for (int x = 0; x < totalColumns; x++)
                    {
                        value = dr[x].ToString();

                        if (value.Contains(",") || value.Contains("\""))
                        {
                            value = '"' + value.Replace("\"", "\"\"") + '"';
                        }
                        sb.Append(value);

                        if (x != (totalColumns - 1))
                        {
                            sb.Append(",");
                        }
                    }
                    sb.AppendLine();
                }
                ClsSetting setting = new ClsSetting();
                string filename = Name + setting.StoreId + DateTime.Now.ToString("yyyyMMddhhmmss") + ".csv";

                File.WriteAllText("Upload\\" + filename, sb.ToString());

                return filename;
            }
            catch (Exception)
            {
              
            }
            return "";
        }
        public static string GenerateCSVFile(List<Product> list, string Name, int StoreId)
        {
            StringBuilder csvData = null;
            try
            {
                csvData = new StringBuilder();
                //Get the properties for type T for the headers
                PropertyInfo[] propInfos = typeof(Product).GetProperties();
                for (int i = 0; i <= propInfos.Length - 1; i++)
                {
                    csvData.Append(propInfos[i].Name);
                    if (i < propInfos.Length - 1)
                    {
                        csvData.Append(",");
                    }
                }
                csvData.AppendLine();

                //Loop through the collection, then the properties and add the values
                for (int i = 0; i <= list.Count - 1; i++)
                {
                    Product item = list[i];
                    for (int j = 0; j <= propInfos.Length - 1; j++)
                    {
                        object csvProperty = item.GetType().GetProperty(propInfos[j].Name).GetValue(item, null);
                        if (csvProperty != null)
                        {
                            string value = csvProperty.ToString();
                            //Check if the value contans a comma and place it in quotes if so
                            if (value.Contains(","))
                            {
                                value = string.Concat("\"", value, "\"");
                            }
                            //Replace any \r or \n special characters from a new line with a space
                            if (value.Contains("\r"))
                            {
                                value = value.Replace("\r", " ");
                            }
                            if (value.Contains("\n"))
                            {
                                value = value.Replace("\n", " ");
                            }
                            csvData.Append(value);
                        }
                        if (j < propInfos.Length - 1)
                        {
                            csvData.Append(",");
                        }
                    }
                    csvData.AppendLine();
                }

                if (!Directory.Exists("Upload\\")) { Directory.CreateDirectory("Upload\\"); }
                string filename = Name + StoreId + DateTime.Now.ToString("yyyyMMddhhmmss") + ".csv";
                File.WriteAllText("Upload\\" + filename, csvData.ToString());
                return filename;
            }
            catch (Exception ex)
            {
                return ex.ToString();
                // Do something
            }

        }
        
    }
}

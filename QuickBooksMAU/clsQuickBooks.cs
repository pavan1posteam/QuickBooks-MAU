using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Interop.qbposfc3;
using QuickBooksMAU.Model;
using System.Xml.Serialization;
using System.Xml;
using System.Xml.Linq;
using System.Windows.Forms;
using System.IO;
using System.Data;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

namespace QuickBooksMAU
{
    class clsQuickBooks
    {
        bool sessionBegun = false;
        bool connectionOpen = false;
        QBPOSSessionManager sessionManager = null;
        //public string TestConnection()
        //{
        //    try
        //    {
        //        QBPOSXMLRPClass session = new QBPOSXMLRPClass();

        //        string requestXML =
        //        @"<?xml version=""1.0""?>
        //           <?qbposxml version=""3.0""?>
        //            <QBPOSXML>
        //                <QBPOSXMLMsgsRq onError=""stopOnError"">
        //                    <CustomerQueryRq>
        //                    <MaxReturned>1</MaxReturned>
        //                    </CustomerQueryRq>
        //                </QBPOSXMLMsgsRq>
        //            </QBPOSXML>";

        //        string responseXML = session.ProcessRequest("", requestXML);
        //        return responseXML;
        //    }
        //    catch (Exception ex)
        //    {
        //        return "Error: " + ex.Message;
        //    }
        //}
        public List<PosTaxModel> GetTax(string AppId, string AppName, string Version, string ConnectionStr)
        {
            string connection = ConnectionStr;
            sessionManager = new QBPOSSessionManager();
            try
            {
                //Connect to the Quickbooks Database              
                sessionManager.OpenConnection(AppId, AppName); 

                IMsgSetRequest setrequest = sessionManager.CreateMsgSetRequest(3, 0);
                
                setrequest.AppendCompanyQueryRq(); //Item Request Query          
                setrequest.Attributes.OnError = ENRqOnError.roeContinue;// Error Return 
                sessionManager.BeginSession(connection); // Begin of Session 

                IMsgSetResponse response = sessionManager.DoRequests(setrequest); //Getting response
                var obj = response.ResponseList;
                var s = response.ToXMLString(); // convert result to xml string
                //var path = @"C:\Bottlecapps\Inventory_Tax(" + DateTime.Now.ToString("MM-dd-yyyy") + ").txt";
                var path = @"C:\Bottlecapps\Inventory_Tax.txt";
                File.WriteAllText(path, s);                               // File.WriteAllText("tax.json", JsonConvert.SerializeObject(s));
                var firstelement = obj.GetAt(0);
                if (firstelement.StatusCode == 0)
                {
                    var doc = XDocument.Parse(s);
                    var nodes = doc.Descendants("ItemInventoryQueryRs"); //Generating Product list
                    // xmlDoc.Descendants("");
                   // int qtyout = 0;
                    var taxlist = (from l in doc.Descendants("TaxRecord")
                                   where l.Element("TaxPercent") != null
                                   select new PosTaxModel
                                   {
                                       TaxCategory = l.Element("TaxCategory")?.Value ?? "",
                                       POSTaxCodeListID = l.Element("POSTaxCodeListID")?.Value ?? "",
                                       POSTaxCode = l.Element("POSTaxCode")?.Value ?? "",
                                       TaxPercent = Convert.ToDecimal(l.Element("TaxPercent").Value == null ? "" : l.Element("TaxPercent").Value)

                                   }).ToList();
                    return taxlist;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
            finally
            {
                sessionManager.EndSession();
                sessionManager.CloseConnection();
            }
            return null;

        }
        public List<PosCategoryModel> GetCategory(string AppId, string AppName, string Version, string ConnectionStr)
        {
            string connection = ConnectionStr;

            sessionManager = new QBPOSSessionManager();

            try
            {
                //Connect to the Quickbooks Database              
                sessionManager.OpenConnection(AppId, AppName); // Open a Connection session 

                //sessionManager.OpenConnection("test","test");
                IMsgSetRequest setrequest = sessionManager.CreateMsgSetRequest(3, 0);

                setrequest.AppendDepartmentQueryRq(); //Item Request Query          

                setrequest.Attributes.OnError = ENRqOnError.roeContinue;// Error Return 

                sessionManager.BeginSession(connection); // Begin of Session 

                IMsgSetResponse response = sessionManager.DoRequests(setrequest); //Getting response

                var obj = response.ResponseList;
                var s = response.ToXMLString();
                //var path = @"C:\Bottlecapps\Inventory_Cat(" + DateTime.Now.ToString("MM-dd-yyyy") + ").txt";
                var path = @"C:\Bottlecapps\Inventory_Cat.txt";
                File.WriteAllText(path, s);
                // convert result to xml string
                //File.WriteAllText("cat.json", JsonConvert.SerializeObject(s));
                var firstelement = obj.GetAt(0);
                if (firstelement.StatusCode == 0)
                {
                    var doc = XDocument.Parse(s);

                    var catlist = (from l in doc.Descendants("DepartmentRet")
                                   where l.Element("DepartmentCode") != null
                                   select new PosCategoryModel
                                   {
                                       CategoryId = l.Element("DepartmentCode").Value == null ? "" : l.Element("DepartmentCode").Value,
                                       CategoryName = l.Element("DepartmentName").Value == null ? "" : l.Element("DepartmentName").Value,
                                       TaxCode = l.Element("TaxCode").Value,

                                   }).ToList();

                    return catlist;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
            return null;

        }
        public List<POSProductModel> GetItem(string AppId, string AppName, string Version, string connectionstr)
        {

            string connection = connectionstr;
            sessionManager = new QBPOSSessionManager();
            try
            {
                //Connect to the Quickbooks Database              
                sessionManager.OpenConnection(AppId, AppName); // Open a Connection session 
                //sessionManager.OpenConnection("test","test");
                IMsgSetRequest setrequest = sessionManager.CreateMsgSetRequest(3, 0);
                setrequest.AppendItemInventoryQueryRq(); //Item Request Query          
                setrequest.Attributes.OnError = ENRqOnError.roeContinue;// Error Return 
                sessionManager.BeginSession(connection); // Begin of Session 
                IMsgSetResponse response = sessionManager.DoRequests(setrequest); //Getting response
                var obj = response.ResponseList;
                var s = response.ToXMLString(); // convert result to xml string
                //File.WriteAllText("item.json", JsonConvert.SerializeObject(s));
                //var path = @"C:\Bottlecapps\Inventory_Data(" + DateTime.Now.ToString("MM-dd-yyyy")+").txt";
                var path = @"C:\Bottlecapps\Inventory_Data.txt";
                File.WriteAllText(path, s);
                //FormMain main1 = new FormMain();
                //main1.Upload("Inventory_Data(" + DateTime.Now.ToString("MM-dd-yyyy") + ").txt", "Raw");
                //File.Delete(@"Upload//" + "Inventory_Data(" + DateTime.Now.ToString("MM-dd-yyyy") + ").txt");
                var firstelement = obj.GetAt(0);
                if (firstelement.StatusCode == 0) //check the result status code
                {
                    var doc = XDocument.Parse(s);
                    var nodes = doc.Descendants("ItemInventoryQueryRs"); //Generating Product list


                    //int qtyout = 0;
                    var val = doc.Descendants("ItemInventoryRet");

                    var list = (from l in doc.Descendants("ItemInventoryRet")
                                where l.Element("UPC") != null
                                select new POSProductModel
                                {
                                    StoreProductName = l.Element("Desc1") == null ? l.Element("Desc2").Value.Trim() : l.Element("Desc2") == null ? l.Element("Desc1").Value.Trim() : l.Element("Desc1").Value.Trim() + " " + l.Element("Desc2").Value.Trim(),
                                    StoreDescription = l.Element("Desc1") == null ? l.Element("Desc2").Value.Trim() : l.Element("Desc2") == null ? l.Element("Desc1").Value.Trim() : l.Element("Desc1").Value.Trim() + " " + l.Element("Desc2").Value.Trim(),
                                    Upc = l.Element("UPC") == null ? "" : l.Element("UPC").Value,
                                    TaxCode = l.Element("TaxCode") == null ? "0.0775" : l.Element("TaxCode").Value,
                                    Sku = l.Element("ItemNumber") == null ? "" : l.Element("ItemNumber").Value,
                                    Price = Convert.ToDecimal(l.Element("Price1") == null ? "0.0" : l.Element("Price1").Value),
                                    //SalePrice = Convert.ToDecimal(l.Element("Price2") == null ? "0.0" : l.Element("Price2").Value),
                                    SalePrice = "",
                                    IsWebItem = Convert.ToBoolean(l.Element("IsWebItem") == null ? "false" : l.Element("IsWebItem").Value),
                                    Size = l.Element("Size") == null ? "" : l.Element("Size").Value,
                                    Weight = l.Element("Weight") == null ? "" : l.Element("Weight").Value,
                                    WebPrice = l.Element("WebPrice") == null ? "" : l.Element("WebPrice").Value,
                                    Pack = (l.Element("UnitOfMeasure1") == null ? "0" : l.Element("UnitOfMeasure1").Descendants("NumberOfBaseUnits").Single().Value),
                                    Category = l.Element("DepartmentCode") == null ? "" : l.Element("DepartmentCode").Value,
                                    CategoryId = l.Element("DepartmentListID") == null ? "" : l.Element("DepartmentListID").Value,
                                    QuantityOnHand = l.Element("QuantityOnHand").Value == null ? "" : l.Element("QuantityOnHand").Value
                                }).ToList();

                    //File.WriteAllText("data1.txt", JsonConvert.SerializeObject(list));

                    sessionManager.EndSession();
                    sessionManager.CloseConnection();

                    return list;
                }
                sessionManager.EndSession();
                sessionManager.CloseConnection();
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                sessionManager.EndSession();
                sessionManager.CloseConnection();
            }
            return null;
        }
        public List<Product> GenerateProductList(List<POSProductModel> list, List<PosTaxModel> tax, bool IsWebItem, bool InStock, int storeid)
        {
            List<Product> items = new List<Product>();
            var clist = (from l in list
                         join p in tax on l.TaxCode equals p.POSTaxCode
                         where p.TaxPercent > 0
                         select new
                         {
                             TaxCodeId = p.POSTaxCode,
                             TaxPercent = p.TaxPercent,
                             TaxCat = p.TaxCategory,
                             l
                         }).ToList();
            //MessageBox.Show(clist.Count.ToString());

            try
            {
                if (!IsWebItem && !InStock)
                {
                    //MessageBox.Show("1");
                    var itemlist = (from p in clist
                                    where p.l.Price > 0 && (p.l.Category.ToUpper() != "CIG" || p.l.Category != "CIGAR" || p.l.CategoryId != "Cig" || p.l.CategoryId != "Cigar")
                                    select new Product
                                    {
                                        StoreId = storeid,
                                        Upc = p.l.Upc == null ? "".Replace("#", "") : "#" + p.l.Upc,
                                        Sku = p.l.Sku == null ? "".Replace("#", "") : "#" + p.l.Sku,
                                        StoreProductName = p.l.StoreProductName,
                                        StoreDescription = p.l.StoreDescription,
                                        Price = p.l.Price,
                                        //SPrice = p.l.SalePrice,
                                        SPrice = 0,
                                        Qty = Convert.ToInt32(Convert.ToDecimal(p.l.QuantityOnHand)),
                                        Tax = (decimal)p.TaxPercent / 100,
                                        Start = "",
                                        End = "",
                                        altupc1 = "",
                                        altupc2 = "",
                                        altupc3 = "",
                                        altupc4 = "",
                                        altupc5 = "",
                                        Pack = Convert.ToInt32(Convert.ToDecimal(p.l.Pack)) == 1? getpack(p.l.StoreProductName) : Convert.ToInt32(Convert.ToDecimal(p.l.Pack)),
                                        uom = p.l.Size
                                    }).ToList();
                    items.AddRange(itemlist);
                }
                else if (!IsWebItem && InStock)
                {
                    //MessageBox.Show("2");
                    decimal val;
                    var itemlist = (from p in clist
                                    where decimal.TryParse(p.l.QuantityOnHand, out val) && val > 0 && p.l.Price > 0 && p.l.Category.ToUpper() != "CIG" && p.l.Category != "CIGAR" && p.l.CategoryId != "Cig" && p.l.CategoryId != "Cigar"
                                    select new Product
                                    {
                                        StoreId = storeid,
                                        Upc = p.l.Upc == null ? "" : "#" + p.l.Upc,
                                        Sku = p.l.Sku == null ? "" : "#" + p.l.Sku,
                                        StoreProductName = p.l.StoreProductName,
                                        StoreDescription = p.l.StoreDescription,
                                        Price = p.l.Price,
                                        //SPrice = p.l.SalePrice,
                                        SPrice = 0,
                                        Qty = Convert.ToInt32(Convert.ToDecimal(p.l.QuantityOnHand)),
                                        Tax = (decimal)p.TaxPercent / 100,
                                        Start = "",
                                        End = "",
                                        altupc1 = "",
                                        altupc2 = "",
                                        altupc3 = "",
                                        altupc4 = "",
                                        altupc5 = "",
                                        Pack = Convert.ToInt32(Convert.ToDecimal(p.l.Pack)) == 1 ? getpack(p.l.StoreProductName) : Convert.ToInt32(Convert.ToDecimal(p.l.Pack)),
                                        uom = p.l.Size
                                    }).ToList();
                    items.AddRange(itemlist);

                }
                else if (IsWebItem && !InStock)
                {
                    //MessageBox.Show("3");
                    var itemlist = (from p in clist
                                    where p.l.IsWebItem && p.l.Price > 0 && p.l.Category.ToUpper() != "CIG" && p.l.Category != "CIGAR" && p.l.CategoryId != "Cig" && p.l.CategoryId != "Cigar"
                                    select new Product
                                    {
                                        StoreId = storeid,
                                        Upc = p.l.Upc == null ? "" : "#" + p.l.Upc,
                                        Sku = p.l.Sku == null ? "" : "#" + p.l.Sku,
                                        StoreProductName = p.l.StoreProductName,
                                        StoreDescription = p.l.StoreDescription,
                                        Price = p.l.Price,
                                        //SPrice = p.l.SalePrice,
                                        SPrice = 0,
                                        Qty = Convert.ToInt32(Convert.ToDecimal(p.l.QuantityOnHand)),
                                        Tax = (decimal)p.TaxPercent / 100,
                                        Start = "",
                                        End = "",
                                        altupc1 = "",
                                        altupc2 = "",
                                        altupc3 = "",
                                        altupc4 = "",
                                        altupc5 = "",
                                        Pack = Convert.ToInt32(Convert.ToDecimal(p.l.Pack)) == 1 ? getpack(p.l.StoreProductName) : Convert.ToInt32(Convert.ToDecimal(p.l.Pack)),
                                        uom = p.l.Size

                                    }).ToList();
                    items.AddRange(itemlist);
                }
                else if (IsWebItem && InStock)
                {
                    //MessageBox.Show("4");
                    decimal val;
                    var itemlist = (from p in clist
                                    where p.l.IsWebItem && decimal.TryParse(p.l.QuantityOnHand, out val) && val > 0 && p.l.Price > 0 && p.l.Category.ToUpper() != "CIG" && p.l.Category != "CIGAR" && p.l.CategoryId != "Cig" && p.l.CategoryId != "Cigar"
                                    select new Product
                                    {
                                        StoreId = storeid,
                                        Upc = p.l.Upc == null ? "" : "#" + p.l.Upc,
                                        Sku = p.l.Sku == null ? "" : "#" + p.l.Sku,
                                        StoreProductName = p.l.StoreProductName,
                                        StoreDescription = p.l.StoreDescription,
                                        Price = p.l.Price,
                                        //SPrice = p.l.SalePrice,
                                        SPrice = 0,
                                        Qty = Convert.ToInt32(Convert.ToDecimal(p.l.QuantityOnHand)),
                                        Tax = (decimal)p.TaxPercent / 100,
                                        Start = "",
                                        End = "",
                                        altupc1 = "",
                                        altupc2 = "",
                                        altupc3 = "",
                                        altupc4 = "",
                                        altupc5 = "",
                                        Pack = Convert.ToInt32(Convert.ToDecimal(p.l.Pack)) == 1 ? getpack(p.l.StoreProductName) : Convert.ToInt32(Convert.ToDecimal(p.l.Pack)),
                                        uom = p.l.Size
                                    }).ToList();
                    items.AddRange(itemlist);

                }
                else
                {
                    //MessageBox.Show("5");
                    var itemlist = (from p in clist
                                    where p.l.Price > 0 && p.l.Category.ToUpper() != "CIG" && p.l.Category != "CIGAR" && p.l.CategoryId != "Cig" && p.l.CategoryId != "Cigar"

                                    select new Product
                                    {
                                        StoreId = storeid,
                                        Upc = p.l.Upc == null ? "" : "#" + p.l.Upc,
                                        Sku = p.l.Sku == null ? "" : "#" + p.l.Sku,
                                        StoreProductName = p.l.StoreProductName,
                                        StoreDescription = p.l.StoreDescription,
                                        Price = p.l.Price,
                                        //SPrice = p.l.SalePrice,
                                        SPrice = 0,
                                        Qty = Convert.ToInt32(Convert.ToDecimal(p.l.QuantityOnHand)),
                                        Tax = (decimal)p.TaxPercent / 100,
                                        Start = "",
                                        End = "",
                                        altupc1 = "",
                                        altupc2 = "",
                                        altupc3 = "",
                                        altupc4 = "",
                                        altupc5 = "",
                                        Pack = Convert.ToInt32(Convert.ToDecimal(p.l.Pack)) == 1 ? getpack(p.l.StoreProductName) : Convert.ToInt32(Convert.ToDecimal(p.l.Pack)),
                                        uom = p.l.Size
                                    }).ToList();
                    items.AddRange(itemlist);
                }
                var Litems = items.GroupBy(x => x.Upc).Select(y => y.FirstOrDefault());
                items = Litems.ToList();
                return items;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }

        }
        public void GetPriceList(string AppId, string AppName, string Version, string ConnectionStr)
        {
            string connection = ConnectionStr;
            sessionManager = new QBPOSSessionManager();
            try
            {
                //Connect to the Quickbooks Database              
                sessionManager.OpenConnection(AppId, AppName); // Open a Connection session 
                //sessionManager.OpenConnection("test","test");
                IMsgSetRequest setrequest = sessionManager.CreateMsgSetRequest(3, 0);
                setrequest.AppendPriceAdjustmentQueryRq(); //Item Request Query          
                setrequest.Attributes.OnError = ENRqOnError.roeContinue;// Error Return 
                sessionManager.BeginSession(connection); // Begin of Session 
                IMsgSetResponse response = sessionManager.DoRequests(setrequest); //Getting response
                var obj = response.ResponseList;
                var s = response.ToXMLString(); // convert result to xml string
                //File.WriteAllText("price.json", JsonConvert.SerializeObject(s));
                var firstelement = obj.GetAt(0);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
        public int getpack(string prodName)
        {
            prodName = prodName.ToUpper();
            var regexMatch = Regex.Match(prodName, @"(?<Result>\d+)PK | (?<Result>\d+)\sPK");
            var prodPack = regexMatch.Groups["Result"].Value;
            if (prodPack.Length > 0)
            {
                int outVal = 0;
                int.TryParse(prodPack.Replace("$", ""), out outVal);
                return outVal;
            }
            return 1;
        }
    }
}


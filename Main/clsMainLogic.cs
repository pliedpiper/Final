// Main/clsMainLogic.cs
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Reflection;
using CoffeeShopInvoice.Common;

namespace CoffeeShopInvoice.Main
{
    public class clsMainLogic
    {
        /// <summary>
        /// data access object
        /// </summary>
        private clsDataAccess db;

        /// <summary>
        /// sql statements object
        /// </summary>
        private clsMainSQL sql;

        /// <summary>
        /// constructor
        /// </summary>
        public clsMainLogic()
        {
            try
            {
                db = new clsDataAccess();
                sql = new clsMainSQL();
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// get all items
        /// </summary>
        /// <returns>list of items</returns>
        public List<Item> GetAllItems()
        {
            try
            {
                List<Item> items = new List<Item>();
                int iRet = 0;
                DataSet ds = db.ExecuteSQLStatement(sql.SelectAllItems(), ref iRet);

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    items.Add(new Item
                    {
                        ItemCode = row["ItemCode"].ToString(),
                        ItemDesc = row["ItemDesc"].ToString(),
                        Cost = Convert.ToDecimal(row["Cost"])
                    });
                }

                return items;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// create new invoice
        /// </summary>
        /// <param name="invoiceDate">invoice date</param>
        /// <param name="items">invoice items</param>
        /// <returns>new invoice number</returns>
        public int CreateInvoice(DateTime invoiceDate, ObservableCollection<InvoiceItem> items)
        {
            try
            {
                // calculate the total cost of all items
                decimal totalCost = 0;
                foreach (var item in items)
                {
                    totalCost += item.Cost;
                }

                // insert the invoice
                string sInvoiceDate = invoiceDate.ToString("yyyy-MM-dd");
                string sTotalCost = totalCost.ToString();
                db.ExecuteNonQuery(sql.InsertInvoice(sInvoiceDate, sTotalCost));
                
                // get the new invoice number
                string maxNum = db.ExecuteScalarSQL(sql.GetMaxInvoiceNum());
                int invoiceNum = Convert.ToInt32(maxNum);

                // insert the line items
                int lineItemNum = 1;
                foreach (var item in items)
                {
                    db.ExecuteNonQuery(sql.InsertLineItem(invoiceNum.ToString(), lineItemNum.ToString(), item.ItemCode));
                    lineItemNum++;
                }

                return invoiceNum;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// update existing invoice
        /// </summary>
        /// <param name="invoiceNum">invoice number</param>
        /// <param name="invoiceDate">invoice date</param>
        /// <param name="items">invoice items</param>
        public void UpdateInvoice(int invoiceNum, DateTime invoiceDate, ObservableCollection<InvoiceItem> items)
        {
            try
            {
                // calculate the total cost
                decimal totalCost = 0;
                foreach (var item in items)
                {
                    totalCost += item.Cost;
                }

                // update the invoice total
                string sInvoiceDate = invoiceDate.ToString("yyyy-MM-dd");
                string sTotalCost = totalCost.ToString();
                string sInvoiceID = invoiceNum.ToString();
                db.ExecuteNonQuery(sql.UpdateInvoiceTotal(sTotalCost, sInvoiceID, sInvoiceDate));
                
                // delete existing line items
                db.ExecuteNonQuery(sql.DeleteInvoiceLineItems(sInvoiceID));
                
                // insert new line items
                int lineItemNum = 1;
                foreach (var item in items)
                {
                    db.ExecuteNonQuery(sql.InsertLineItem(sInvoiceID, lineItemNum.ToString(), item.ItemCode));
                    lineItemNum++;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// get invoice by number
        /// </summary>
        /// <param name="invoiceNum">invoice number</param>
        /// <returns>invoice object</returns>
        public Invoice GetInvoice(int invoiceNum)
        {
            try
            {
                int iRet = 0;
                string sInvoiceID = invoiceNum.ToString();
                DataSet ds = db.ExecuteSQLStatement(sql.SelectInvoiceData(sInvoiceID), ref iRet);

                if (iRet > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    Invoice invoice = new Invoice
                    {
                        InvoiceNum = Convert.ToInt32(row["InvoiceNum"]),
                        InvoiceDate = Convert.ToDateTime(row["InvoiceDate"]),
                        TotalCost = Convert.ToDecimal(row["TotalCost"]),
                        Items = new ObservableCollection<InvoiceItem>()
                    };

                    // get the line items
                    ds = db.ExecuteSQLStatement(sql.SelectLineItems(sInvoiceID), ref iRet);
                    foreach (DataRow itemRow in ds.Tables[0].Rows)
                    {
                        invoice.Items.Add(new InvoiceItem
                        {
                            ItemCode = itemRow["ItemCode"].ToString(),
                            ItemDesc = itemRow["ItemDesc"].ToString(),
                            Cost = Convert.ToDecimal(itemRow["Cost"])
                        });
                    }

                    return invoice;
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }
    }

    /// <summary>
    /// item class
    /// </summary>
    public class Item
    {
        public string ItemCode { get; set; }
        public string ItemDesc { get; set; }
        public decimal Cost { get; set; }
    }

    /// <summary>
    /// invoice item class
    /// </summary>
    public class InvoiceItem
    {
        public string ItemCode { get; set; }
        public string ItemDesc { get; set; }
        public decimal Cost { get; set; }
    }

    /// <summary>
    /// invoice class
    /// </summary>
    public class Invoice
    {
        public int InvoiceNum { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalCost { get; set; }
        public ObservableCollection<InvoiceItem> Items { get; set; }
    }
}
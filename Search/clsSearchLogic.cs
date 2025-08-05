using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using CoffeeShopInvoice.Common;

namespace CoffeeShopInvoice.Search
{
    /// <summary>
    /// Business logic for search window
    /// </summary>
    public class clsSearchLogic
    {
        /// <summary>
        /// Data access object
        /// </summary>
        private clsDataAccess db;

        /// <summary>
        /// SQL statements object
        /// </summary>
        private clsSearchSQL sql;

        /// <summary>
        /// Constructor
        /// </summary>
        public clsSearchLogic()
        {
            try
            {
                db = new clsDataAccess();
                sql = new clsSearchSQL();
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Get all invoices
        /// </summary>
        /// <returns>List of invoice search results</returns>
        public List<InvoiceSearchResult> GetAllInvoices()
        {
            try
            {
                List<InvoiceSearchResult> invoices = new List<InvoiceSearchResult>();
                int iRet = 0;
                DataSet ds = db.ExecuteSQLStatement(sql.GetAllInvoices(), ref iRet);

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    int invoiceNum = Convert.ToInt32(row["InvoiceNum"]);
                    
                    InvoiceSearchResult invoice = new InvoiceSearchResult
                    {
                        InvoiceNum = invoiceNum,
                        InvoiceDate = Convert.ToDateTime(row["InvoiceDate"]),
                        TotalCost = Convert.ToDecimal(row["TotalCost"]),
                        NumItems = GetItemCount(invoiceNum)
                    };
                    
                    invoices.Add(invoice);
                }

                return invoices;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Get item count for invoice
        /// </summary>
        /// <param name="invoiceNum">Invoice number</param>
        /// <returns>Number of items</returns>
        private int GetItemCount(int invoiceNum)
        {
            try
            {
                string count = db.ExecuteScalarSQL(sql.GetInvoiceItemCount(invoiceNum));
                return string.IsNullOrEmpty(count) ? 0 : Convert.ToInt32(count);
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }
    }

    /// <summary>
    /// Invoice search result class
    /// </summary>
    public class InvoiceSearchResult
    {
        /// <summary>
        /// Invoice number
        /// </summary>
        public int InvoiceNum { get; set; }

        /// <summary>
        /// Invoice date
        /// </summary>
        public DateTime InvoiceDate { get; set; }

        /// <summary>
        /// Total cost
        /// </summary>
        public decimal TotalCost { get; set; }

        /// <summary>
        /// Number of items
        /// </summary>
        public int NumItems { get; set; }
    }
}
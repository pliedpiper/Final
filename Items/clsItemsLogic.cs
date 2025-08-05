using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using CoffeeShopInvoice.Common;
using CoffeeShopInvoice.Main;

namespace CoffeeShopInvoice.Items
{
    /// <summary>
    /// Business logic for items window
    /// </summary>
    public class clsItemsLogic
    {
        /// <summary>
        /// Data access object
        /// </summary>
        private clsDataAccess db;

        /// <summary>
        /// SQL statements object
        /// </summary>
        private clsItemsSQL sql;

        /// <summary>
        /// Constructor
        /// </summary>
        public clsItemsLogic()
        {
            try
            {
                db = new clsDataAccess();
                sql = new clsItemsSQL();
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Get all items
        /// </summary>
        /// <returns>List of items</returns>
        public List<Item> GetAllItems()
        {
            try
            {
                List<Item> items = new List<Item>();
                int iRet = 0;
                DataSet ds = db.ExecuteSQLStatement(sql.GetAllItems(), ref iRet);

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
        /// Check if item exists
        /// </summary>
        /// <param name="itemCode">Item code</param>
        /// <returns>True if exists</returns>
        public bool ItemExists(string itemCode)
        {
            try
            {
                string count = db.ExecuteScalarSQL(sql.ItemExists(itemCode));
                return Convert.ToInt32(count) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Add new item
        /// </summary>
        /// <param name="itemCode">Item code</param>
        /// <param name="itemDesc">Item description</param>
        /// <param name="cost">Item cost</param>
        public void AddItem(string itemCode, string itemDesc, decimal cost)
        {
            try
            {
                db.ExecuteNonQuery(sql.InsertItem(itemCode, itemDesc, cost));
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Update existing item
        /// </summary>
        /// <param name="itemCode">Item code</param>
        /// <param name="itemDesc">Item description</param>
        /// <param name="cost">Item cost</param>
        public void UpdateItem(string itemCode, string itemDesc, decimal cost)
        {
            try
            {
                db.ExecuteNonQuery(sql.UpdateItem(itemCode, itemDesc, cost));
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Delete item
        /// </summary>
        /// <param name="itemCode">Item code</param>
        public void DeleteItem(string itemCode)
        {
            try
            {
                db.ExecuteNonQuery(sql.DeleteItem(itemCode));
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Get invoices using item
        /// </summary>
        /// <param name="itemCode">Item code</param>
        /// <returns>List of invoice numbers</returns>
        public List<int> GetInvoicesUsingItem(string itemCode)
        {
            try
            {
                List<int> invoices = new List<int>();
                int iRet = 0;
                DataSet ds = db.ExecuteSQLStatement(sql.GetInvoicesUsingItem(itemCode), ref iRet);

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    invoices.Add(Convert.ToInt32(row["InvoiceNum"]));
                }

                return invoices;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }
    }
}
using System;
using System.Reflection;

namespace CoffeeShopInvoice.Items
{
    /// <summary>
    /// SQL statements for items window
    /// </summary>
    public class clsItemsSQL
    {
        /// <summary>
        /// Get all items
        /// </summary>
        /// <returns>SQL string</returns>
        public string GetAllItems()
        {
            try
            {
                return "SELECT ItemCode, ItemDesc, Cost FROM ItemDesc ORDER BY ItemCode";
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
        /// <returns>SQL string</returns>
        public string ItemExists(string itemCode)
        {
            try
            {
                return $"SELECT COUNT(*) FROM ItemDesc WHERE ItemCode = '{itemCode}'";
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Insert new item
        /// </summary>
        /// <param name="itemCode">Item code</param>
        /// <param name="itemDesc">Item description</param>
        /// <param name="cost">Item cost</param>
        /// <returns>SQL string</returns>
        public string InsertItem(string itemCode, string itemDesc, decimal cost)
        {
            try
            {
                return $"INSERT INTO ItemDesc (ItemCode, ItemDesc, Cost) VALUES ('{itemCode}', '{itemDesc}', {cost})";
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
        /// <returns>SQL string</returns>
        public string UpdateItem(string itemCode, string itemDesc, decimal cost)
        {
            try
            {
                return $"UPDATE ItemDesc SET ItemDesc = '{itemDesc}', Cost = {cost} WHERE ItemCode = '{itemCode}'";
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
        /// <returns>SQL string</returns>
        public string DeleteItem(string itemCode)
        {
            try
            {
                return $"DELETE FROM ItemDesc WHERE ItemCode = '{itemCode}'";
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
        /// <returns>SQL string</returns>
        public string GetInvoicesUsingItem(string itemCode)
        {
            try
            {
                return $"SELECT DISTINCT InvoiceNum FROM LineItems WHERE ItemCode = '{itemCode}' ORDER BY InvoiceNum";
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }
    }
}
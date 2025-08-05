// Main/clsMainSQL.cs
using System;
using System.Reflection;

namespace CoffeeShopInvoice.Main
{
    public class clsMainSQL
    {
        /// <summary>
        /// this sql gets all data for a given invoice
        /// </summary>
        /// <param name="sInvoiceID">the invoice id for the invoice to retrieve</param>
        /// <returns>sql string to get all data for the given invoice</returns>
        public string SelectInvoiceData(string sInvoiceID)
        {
            try
            {
                string sSQL = "SELECT InvoiceNum, InvoiceDate, TotalCost FROM Invoices WHERE InvoiceNum = " + sInvoiceID;
                return sSQL;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// this sql gets all line items for a given invoice
        /// </summary>
        /// <param name="sInvoiceID">the invoice id for the invoice</param>
        /// <returns>sql string to get all line items for the invoice</returns>
        public string SelectLineItems(string sInvoiceID)
        {
            try
            {
                string sSQL = "SELECT LineItems.ItemCode, ItemDesc.ItemDesc, ItemDesc.Cost " +
                              "FROM LineItems, ItemDesc " +
                              "WHERE LineItems.ItemCode = ItemDesc.ItemCode AND LineItems.InvoiceNum = " + sInvoiceID;
                return sSQL;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// this sql gets all items from the itemdesc table to populate the dropdown
        /// </summary>
        /// <returns>sql string to get all items</returns>
        public string SelectAllItems()
        {
            try
            {
                return "SELECT ItemCode, ItemDesc, Cost FROM ItemDesc ORDER BY ItemDesc";
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// this sql inserts a new invoice
        /// </summary>
        /// <param name="sInvoiceDate">the invoice date</param>
        /// <param name="sTotalCost">the total cost</param>
        /// <returns>an sql insert statement</returns>
        public string InsertInvoice(string sInvoiceDate, string sTotalCost)
        {
            try
            {
                return "INSERT INTO Invoices (InvoiceDate, TotalCost) VALUES (#" + sInvoiceDate + "#, " + sTotalCost + ")";
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// get max invoice number
        /// </summary>
        /// <returns>sql string</returns>
        public string GetMaxInvoiceNum()
        {
            try
            {
                return "SELECT MAX(InvoiceNum) FROM Invoices";
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// this sql inserts a new line item for an invoice
        /// </summary>
        /// <param name="sInvoiceID">the invoice id</param>
        /// <param name="sLineItemNum">the line item number</param>
        /// <param name="sItemCode">the item code</param>
        /// <returns>an sql insert statement</returns>
        public string InsertLineItem(string sInvoiceID, string sLineItemNum, string sItemCode)
        {
            try
            {
                return "INSERT INTO LineItems (InvoiceNum, LineItemNum, ItemCode) VALUES (" + sInvoiceID + ", " + sLineItemNum + ", '" + sItemCode + "')";
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// this sql updates an existing invoice's total cost
        /// </summary>
        /// <param name="sTotalCost">the new total cost</param>
        /// <param name="sInvoiceID">the id of the invoice to update</param>
        /// <param name="sInvoiceDate">the invoice date</param>
        /// <returns>an sql update statement</returns>
        public string UpdateInvoiceTotal(string sTotalCost, string sInvoiceID, string sInvoiceDate)
        {
            try
            {
                return "UPDATE Invoices SET InvoiceDate = #" + sInvoiceDate + "#, TotalCost = " + sTotalCost + " WHERE InvoiceNum = " + sInvoiceID;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// this sql deletes all line items for a given invoice before re inserting them
        /// </summary>
        /// <param name="sInvoiceID">the invoice id</param>
        /// <returns>an sql delete statement</returns>
        public string DeleteInvoiceLineItems(string sInvoiceID)
        {
            try
            {
                return "DELETE FROM LineItems WHERE InvoiceNum = " + sInvoiceID;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }
    }
}
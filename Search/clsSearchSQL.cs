using System;
using System.Reflection;

namespace CoffeeShopInvoice.Search
{
    /// <summary>
    /// SQL statements for search window
    /// </summary>
    public class clsSearchSQL
    {
        /// <summary>
        /// Get all invoices
        /// </summary>
        /// <returns>SQL string</returns>
        public string GetAllInvoices()
        {
            try
            {
                return "SELECT InvoiceNum, InvoiceDate, TotalCost FROM Invoices ORDER BY InvoiceNum DESC";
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
        /// <returns>SQL string</returns>
        public string GetInvoiceItemCount(int invoiceNum)
        {
            try
            {
                return $"SELECT COUNT(*) FROM LineItems WHERE InvoiceNum = {invoiceNum}";
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }
    }
}
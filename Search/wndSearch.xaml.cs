// Search/wndSearch.xaml.cs
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace CoffeeShopInvoice.Search
{
    public partial class wndSearch : Window
    {
        /// <summary>
        /// public property that the main window will access to get the selected invoice's id
        /// initialize to -1 to indicate no selection was made
        /// </summary>
        public int SelectedInvoiceID { get; private set; } = -1;

        // business logic class
        private clsSearchLogic searchLogic;

        // all invoices list
        private List<InvoiceSearchResult> allInvoices;

        public wndSearch()
        {
            try
            {
                InitializeComponent();
                searchLogic = new clsSearchLogic();
                LoadInvoices();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// load all invoices and populate filters
        /// </summary>
        private void LoadInvoices()
        {
            try
            {
                allInvoices = searchLogic.GetAllInvoices();
                dgInvoices.ItemsSource = allInvoices;

                // populate invoice number combo box
                cbInvoiceNumber.Items.Clear();
                cbInvoiceNumber.Items.Add("");
                foreach (var num in allInvoices.Select(i => i.InvoiceNum).Distinct().OrderBy(n => n))
                {
                    cbInvoiceNumber.Items.Add(num);
                }

                // populate invoice date combo box
                cbInvoiceDate.Items.Clear();
                cbInvoiceDate.Items.Add("");
                foreach (var date in allInvoices.Select(i => i.InvoiceDate).Distinct().OrderBy(d => d))
                {
                    cbInvoiceDate.Items.Add(date.ToShortDateString());
                }

                // populate total charge combo box
                cbInvoiceTotal.Items.Clear();
                cbInvoiceTotal.Items.Add("");
                foreach (var charge in allInvoices.Select(i => i.TotalCost).Distinct().OrderBy(c => c))
                {
                    cbInvoiceTotal.Items.Add(charge.ToString("C"));
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// filter changed event
        /// </summary>
        private void FilterChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                ApplyFilters();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// apply filters to invoice list
        /// </summary>
        private void ApplyFilters()
        {
            try
            {
                var filtered = allInvoices.AsEnumerable();

                // filter by invoice number
                if (cbInvoiceNumber.SelectedItem != null && cbInvoiceNumber.SelectedItem.ToString() != "")
                {
                    int invoiceNum = Convert.ToInt32(cbInvoiceNumber.SelectedItem);
                    filtered = filtered.Where(i => i.InvoiceNum == invoiceNum);
                }

                // filter by invoice date
                if (cbInvoiceDate.SelectedItem != null && cbInvoiceDate.SelectedItem.ToString() != "")
                {
                    DateTime date = DateTime.Parse(cbInvoiceDate.SelectedItem.ToString());
                    filtered = filtered.Where(i => i.InvoiceDate.Date == date.Date);
                }

                // filter by total charge
                if (cbInvoiceTotal.SelectedItem != null && cbInvoiceTotal.SelectedItem.ToString() != "")
                {
                    string chargeStr = cbInvoiceTotal.SelectedItem.ToString().Replace("$", "").Replace(",", "");
                    decimal charge = decimal.Parse(chargeStr);
                    filtered = filtered.Where(i => i.TotalCost == charge);
                }

                dgInvoices.ItemsSource = filtered.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// clear selection button click
        /// </summary>
        private void btnClearSelection_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                cbInvoiceNumber.SelectedIndex = 0;
                cbInvoiceDate.SelectedIndex = 0;
                cbInvoiceTotal.SelectedIndex = 0;
                dgInvoices.ItemsSource = allInvoices;
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        private void btnSelect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // **********************************************************************************
                // when the user selects an invoice from the datagrid and clicks "select"
                // this method will retrieve the invoice id from the selected row
                // it will then store that id in the public property `SelectedInvoiceID`
                // the main window which opened this window will then be able to access
                // this public property after this window is closed
                // **********************************************************************************

                if (dgInvoices.SelectedItem is InvoiceSearchResult selected)
                {
                    this.SelectedInvoiceID = selected.InvoiceNum;

                    // close this window
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Please select an invoice.", "No Selection", 
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // the user canceled so we do not set the id
                // the id remains -1
                this.Close();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// handle errors
        /// </summary>
        private void HandleError(string sClass, string sMethod, string sMessage)
        {
            try
            {
                MessageBox.Show(sClass + "." + sMethod + " -> " + sMessage);
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText("C:\\Error.txt", Environment.NewLine + 
                    "HandleError Exception: " + ex.Message);
            }
        }
    }
}
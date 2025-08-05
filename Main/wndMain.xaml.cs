// Main/wndMain.xaml.cs
using System;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using CoffeeShopInvoice.Items;
using CoffeeShopInvoice.Search;

namespace CoffeeShopInvoice.Main
{
    public partial class wndMain : Window
    {
        // handle to the search and items windows
        wndSearch searchWindow;
        wndItems itemsWindow;

        // business logic class
        private clsMainLogic mainLogic;

        // current invoice items collection
        private ObservableCollection<InvoiceItem> invoiceItems;

        // current invoice number
        private int currentInvoiceNum = 0;

        // flag for edit mode
        private bool isEditMode = false;

        // flag for new invoice mode
        private bool isNewInvoice = false;

        public wndMain()
        {
            try
            {
                InitializeComponent();
                mainLogic = new clsMainLogic();
                invoiceItems = new ObservableCollection<InvoiceItem>();
                dgLineItems.ItemsSource = invoiceItems;
                LoadItems();
                dpInvoiceDate.SelectedDate = DateTime.Today;
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// load items into combo box
        /// </summary>
        private void LoadItems()
        {
            try
            {
                cbItems.ItemsSource = mainLogic.GetAllItems();
                cbItems.DisplayMemberPath = "ItemDesc";
                cbItems.SelectedValuePath = "ItemCode";
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        private void SearchInvoice_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // **********************************************************************************
                // make sure we're not in the middle of editing/creating an invoice
                // if we are, warn the user they need to save or cancel first
                // **********************************************************************************
                if (isEditMode || isNewInvoice)
                {
                    MessageBox.Show("Please save or cancel the current invoice before searching.", 
                                   "Invoice In Progress", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // instantiate the search window
                searchWindow = new wndSearch();

                // open the search window
                searchWindow.ShowDialog();

                // **********************************************************************************
                // after the search window is closed this code will execute
                // the main window will access a public property on the `searchWindow` object
                // to retrieve the id of the invoice that the user selected
                // if the id is valid this window will then use that id to load the invoice data
                // **********************************************************************************

                if (searchWindow.SelectedInvoiceID != -1)
                {
                    int selectedId = searchWindow.SelectedInvoiceID;
                    LoadInvoice(selectedId);
                }
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        private void UpdateItems_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // **********************************************************************************
                // make sure we're not in the middle of editing/creating an invoice
                // if we are, warn the user they need to save or cancel first
                // **********************************************************************************
                if (isEditMode || isNewInvoice)
                {
                    MessageBox.Show("Please save or cancel the current invoice before managing items.", 
                                   "Invoice In Progress", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                itemsWindow = new wndItems();

                itemsWindow.ShowDialog();

                // **********************************************************************************
                // interface requirement comment
                // after the items window is closed this main window will check a public
                // boolean flag on the `itemsWindow` object 
                // if that flag is true it means items were added updated or deleted
                // the main window will then call a method to refresh the data in the
                // items combo box (cbItems) to reflect these changes
                // **********************************************************************************

                if (itemsWindow.ItemsHaveChanged)
                {
                    LoadItems();
                    
                    // **********************************************************************************
                    // if we have a current invoice loaded, we need to refresh it too
                    // because item descriptions or costs might have changed
                    // **********************************************************************************
                    if (currentInvoiceNum > 0)
                    {
                        LoadInvoice(currentInvoiceNum);
                    }
                }
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// new invoice button click
        /// </summary>
        private void btnNewInvoice_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                isNewInvoice = true;
                isEditMode = false;
                currentInvoiceNum = 0;
                
                txtInvoiceNum.Text = "TBD";
                dpInvoiceDate.SelectedDate = DateTime.Today;
                dpInvoiceDate.IsEnabled = true;
                
                invoiceItems.Clear();
                UpdateTotal();
                
                EnableEditMode(true);
                btnEditInvoice.IsEnabled = false;
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// edit invoice button click
        /// </summary>
        private void btnEditInvoice_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (currentInvoiceNum == 0) return;
                
                isEditMode = true;
                isNewInvoice = false;
                
                dpInvoiceDate.IsEnabled = true;
                EnableEditMode(true);
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// save invoice button click
        /// </summary>
        private void btnSaveInvoice_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!dpInvoiceDate.SelectedDate.HasValue)
                {
                    MessageBox.Show("Please select an invoice date.", "Missing Date", 
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (invoiceItems.Count == 0)
                {
                    MessageBox.Show("Please add at least one item to the invoice.", "No Items", 
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (isNewInvoice)
                {
                    currentInvoiceNum = mainLogic.CreateInvoice(dpInvoiceDate.SelectedDate.Value, invoiceItems);
                    txtInvoiceNum.Text = currentInvoiceNum.ToString();
                }
                else
                {
                    mainLogic.UpdateInvoice(currentInvoiceNum, dpInvoiceDate.SelectedDate.Value, invoiceItems);
                }

                isNewInvoice = false;
                isEditMode = false;
                EnableEditMode(false);
                btnEditInvoice.IsEnabled = true;
                
                MessageBox.Show("Invoice saved successfully!", "Success", 
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// item selection changed
        /// </summary>
        private void cbItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (cbItems.SelectedItem is Item selectedItem)
                {
                    txtItemCost.Text = selectedItem.Cost.ToString("C");
                }
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// add item button click
        /// </summary>
        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cbItems.SelectedItem is Item selectedItem)
                {
                    var invoiceItem = new InvoiceItem
                    {
                        ItemCode = selectedItem.ItemCode,
                        ItemDesc = selectedItem.ItemDesc,
                        Cost = selectedItem.Cost
                    };
                    
                    invoiceItems.Add(invoiceItem);
                    UpdateTotal();
                }
                else
                {
                    MessageBox.Show("Please select an item to add.", "No Item Selected", 
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// load invoice by number
        /// </summary>
        private void LoadInvoice(int invoiceNum)
        {
            try
            {
                var invoice = mainLogic.GetInvoice(invoiceNum);
                if (invoice != null)
                {
                    currentInvoiceNum = invoice.InvoiceNum;
                    txtInvoiceNum.Text = invoice.InvoiceNum.ToString();
                    dpInvoiceDate.SelectedDate = invoice.InvoiceDate;
                    
                    invoiceItems.Clear();
                    foreach (var item in invoice.Items)
                    {
                        invoiceItems.Add(item);
                    }
                    
                    UpdateTotal();
                    EnableEditMode(false);
                    btnEditInvoice.IsEnabled = true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// enable or disable edit mode
        /// </summary>
        private void EnableEditMode(bool enable)
        {
            try
            {
                btnAddItem.IsEnabled = enable;
                btnSaveInvoice.IsEnabled = enable;
                btnNewInvoice.IsEnabled = !enable;
                cbItems.IsEnabled = enable;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// update total cost display
        /// </summary>
        private void UpdateTotal()
        {
            try
            {
                decimal total = 0;
                foreach (var item in invoiceItems)
                {
                    total += item.Cost;
                }
                txtTotalCost.Text = total.ToString("C");
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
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
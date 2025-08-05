// Items/wndItems.xaml.cs
using System;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CoffeeShopInvoice.Main;

namespace CoffeeShopInvoice.Items
{
    public partial class wndItems : Window
    {
        /// <summary>
        /// public property that the main window will check to see if the items list
        /// needs to be refreshed
        /// </summary>
        public bool ItemsHaveChanged { get; private set; } = false;

        // business logic class
        private clsItemsLogic itemsLogic;

        public wndItems()
        {
            try
            {
                InitializeComponent();
                itemsLogic = new clsItemsLogic();
                LoadItems();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// load items into DataGrid
        /// </summary>
        private void LoadItems()
        {
            try
            {
                dgItems.ItemsSource = itemsLogic.GetAllItems();
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// DataGrid selection changed
        /// </summary>
        private void dgItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (dgItems.SelectedItem is Item selected)
                {
                    txtItemCode.Text = selected.ItemCode;
                    txtItemDesc.Text = selected.ItemDesc;
                    txtCost.Text = selected.Cost.ToString("0.00");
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
                // **********************************************************************************
                // interface requirement comment
                // when the user adds edits or deletes an item this method will set a
                // boolean flag ItemsHaveChanged to true this public property can be accessed 
                // by the main window after this window closes signaling that
                // the items list has been modified and the dropdown on the main window
                // needs to be refreshed
                // **********************************************************************************

                if (!ValidateInput()) return;

                string itemCode = txtItemCode.Text.Trim();
                string itemDesc = txtItemDesc.Text.Trim();
                decimal cost = decimal.Parse(txtCost.Text);

                if (itemsLogic.ItemExists(itemCode))
                {
                    MessageBox.Show("An item with this code already exists.", "Duplicate Item Code", 
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                itemsLogic.AddItem(itemCode, itemDesc, cost);
                this.ItemsHaveChanged = true;
                LoadItems();
                ClearInputs();
                
                MessageBox.Show("Item added successfully!", "Success", 
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// update item button click
        /// </summary>
        private void btnUpdateItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // **********************************************************************************
                // interface requirement comment
                // when the user adds edits or deletes an item this method will set a
                // boolean flag ItemsHaveChanged to true this public property can be accessed 
                // by the main window after this window closes signaling that
                // the items list has been modified and the dropdown on the main window
                // needs to be refreshed
                // **********************************************************************************

                if (dgItems.SelectedItem is Item selected)
                {
                    if (!ValidateInput()) return;

                    string itemDesc = txtItemDesc.Text.Trim();
                    decimal cost = decimal.Parse(txtCost.Text);

                    itemsLogic.UpdateItem(selected.ItemCode, itemDesc, cost);
                    this.ItemsHaveChanged = true;
                    LoadItems();
                    ClearInputs();
                    
                    MessageBox.Show("Item updated successfully!", "Success", 
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Please select an item to update.", "No Selection", 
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
        /// delete item button click
        /// </summary>
        private void btnDeleteItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // **********************************************************************************
                // interface requirement comment
                // when the user adds edits or deletes an item this method will set a
                // boolean flag ItemsHaveChanged to true this public property can be accessed 
                // by the main window after this window closes signaling that
                // the items list has been modified and the dropdown on the main window
                // needs to be refreshed
                // **********************************************************************************

                if (dgItems.SelectedItem is Item selected)
                {
                    var invoices = itemsLogic.GetInvoicesUsingItem(selected.ItemCode);
                    
                    if (invoices.Count > 0)
                    {
                        string invoiceList = string.Join(", ", invoices);
                        MessageBox.Show($"Cannot delete this item. It is used on the following invoices: {invoiceList}", 
                                       "Item In Use", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (MessageBox.Show($"Are you sure you want to delete '{selected.ItemDesc}'?", 
                                       "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    {
                        itemsLogic.DeleteItem(selected.ItemCode);
                        this.ItemsHaveChanged = true;
                        LoadItems();
                        ClearInputs();
                        
                        MessageBox.Show("Item deleted successfully!", "Success", 
                                       MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Please select an item to delete.", "No Selection", 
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
        /// close button click
        /// </summary>
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// validate cost input for numbers only
        /// </summary>
        private void txtCost_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            try
            {
                e.Handled = !IsTextAllowed(e.Text);
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod().DeclaringType.Name,
                           MethodInfo.GetCurrentMethod().Name, ex.Message);
            }
        }

        /// <summary>
        /// check if text is valid decimal
        /// </summary>
        private bool IsTextAllowed(string text)
        {
            try
            {
                return Regex.IsMatch(text, @"^[0-9]*\.?[0-9]*$");
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// validate input fields
        /// </summary>
        private bool ValidateInput()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtItemCode.Text))
                {
                    MessageBox.Show("Please enter an item code.", "Missing Item Code", 
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtItemDesc.Text))
                {
                    MessageBox.Show("Please enter an item description.", "Missing Description", 
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtCost.Text))
                {
                    MessageBox.Show("Please enter a cost.", "Missing Cost", 
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                if (!decimal.TryParse(txtCost.Text, out decimal cost) || cost < 0)
                {
                    MessageBox.Show("Please enter a valid cost.", "Invalid Cost", 
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                if (txtItemCode.Text.Length > 10)
                {
                    MessageBox.Show("Item code must be 10 characters or less.", "Invalid Item Code", 
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                if (txtItemDesc.Text.Length > 50)
                {
                    MessageBox.Show("Item description must be 50 characters or less.", "Invalid Description", 
                                   MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod().DeclaringType.Name + "." +
                                   MethodInfo.GetCurrentMethod().Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// clear input fields
        /// </summary>
        private void ClearInputs()
        {
            try
            {
                txtItemCode.Clear();
                txtItemDesc.Clear();
                txtCost.Clear();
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
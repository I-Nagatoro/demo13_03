using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using demo13_03.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Cryptography.X509Certificates;

namespace demo13_03;

public partial class CatalogWindow : Window
{
    public List<Product> _products;
    public List<Product> listForSort;
    User _user;
    public CatalogWindow()
    {
        InitializeComponent();
        var context = new DbContext1();
        _products = context.Products.Include(x => x.Manufacturer)
                                       .Include(x => x.Category)
                                       .Include(x => x.Supplier)
                                       .Include(x => x.ProductName).ToList();

        DataContext = new { Products = _products };
    }

    public CatalogWindow(User user)
    {
        InitializeComponent();
        var context = new DbContext1();
        _products = context.Products.Include(x => x.Manufacturer)
                                       .Include(x => x.Category)
                                       .Include(x => x.Supplier)
                                       .Include(x => x.ProductName).ToList();

        DataContext = new { Products = _products };
        usernameTxt.Text = user.Fio;
        _user = user;

        if (user.RoleId == 3)
        {
            usernameTxt.IsVisible = true;
        }
        if (user.RoleId == 2)
        {
            usernameTxt.IsVisible = true;
            CountWHBox.IsVisible = true;
            SupBox.IsVisible = true;
            SearchTxt.IsVisible = true;
            OrderBtn.IsVisible = true;
        }
        if(user.RoleId == 1)
        {
            usernameTxt.IsVisible = true;
            CountWHBox.IsVisible = true;
            SupBox.IsVisible = true;
            SearchTxt.IsVisible = true;
            OrderBtn.IsVisible = true;
            AddBtn.IsVisible = true;
        }


        LoadSuppliers();
    }

    public void LoadSuppliers()
    {
        SupBox.Items.Add("Все поставщики");
        var context = new DbContext1();
        var suppliers = context.Suppliers.Select(x => x.SupplierName).ToList();
        foreach (var supplier in suppliers)
        {
            SupBox.Items.Add(supplier);
        }
    }

    private void Exit_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new MainWindow();
        win.Show();
        Close();
    }

    private void Search_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        ApplyFilters();
    }

    private void CountWHBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void SupBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        ApplyFilters();
    }

    public void ApplyFilters()
    {
        var context = new DbContext1();
        var products = context.Products
            .Include(x => x.Manufacturer)
            .Include(x => x.Supplier)
            .Include(x => x.ProductName)
            .Include(x => x.Category)
            .AsEnumerable()
            .ToList();

        var supplier = SupBox.SelectionBoxItem;
        if (supplier != "Все поставщики" && supplier != null)
        {
            var supplierId = context.Suppliers.Where(x => x.SupplierName == supplier)
                .Select(x => x.SupplierId)
                .FirstOrDefault();
            if (supplierId != null)
            {
                products = products.Where(x => x.SupplierId == supplierId).ToList();
            }
        }

        switch (CountWHBox.SelectedIndex)
        {
            case 0:
                products = products.OrderBy(x => x.CountInWarehouse).ToList();
                break;
            case 1:
                products = products.OrderByDescending(x => x.CountInWarehouse).ToList();
                break;
        }

        var search = SearchTxt.Text?.ToLower() ?? "";
        if (!string.IsNullOrEmpty(search))
        {
            products = products.Where(x =>
                    x.Article.ToLower().Contains(search) ||
                    x.ProductName.ProductName1.ToLower().Contains(search) ||
                    x.Unit.ToLower().Contains(search) ||
                    x.Supplier.SupplierName.ToLower().Contains(search) ||
                    x.Manufacturer.ManufacturerName.ToLower().Contains(search) ||
                    x.Category.CategoryName.ToLower().Contains(search) ||
                    x.Description.ToLower().Contains(search)
                ).ToList();
        }
        ProductList.ItemsSource = products;
    }

    private void Add_Product(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var newProduct = new Product
        {
            ImagePath = "images/picture.png"
        };
        var win = new AddOrEditWindow(_user, newProduct);
        win.Show();
        Close();
    }

    private void ListSelectChanged(object? sender, SelectionChangedEventArgs e)
    {
        var select = ProductList.SelectedItem as Product;
        var win = new AddOrEditWindow(_user, select);
        win.Show();
        Close();
    }

    private void OrderClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new OrderWindow(_user);
        win.Show();
        Close();
    }
}
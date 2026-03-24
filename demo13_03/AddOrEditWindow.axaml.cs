using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using demo13_03.Models;
using System;
using System.IO;
using System.Linq;

namespace demo13_03;

public partial class AddOrEditWindow : Window
{
    User _user;
    Product _product;
    private readonly DbContext1 context;
    public AddOrEditWindow()
    {
        InitializeComponent();
    }

    public AddOrEditWindow(User user, Product product)
    {
        InitializeComponent();
        _user = user;
        _product = product;
        context = new DbContext1();
        DataContext = product;
        FioTxt.Text = user.Fio;
        if (product.ProductId > 0)
        {
            IdTxt.IsVisible = true;
            IdLabel.IsVisible = true;
        }
        LoadData();
    }
    public void LoadData()
    {
        var productNames = context.ProductNames.ToList();
        var categories = context.Categories.ToList();
        var manufacturers = context.Manufacturers.ToList();
        var suppliers = context.Suppliers.ToList();

        ProductNameBox.ItemsSource = productNames;
        CategoryBox.ItemsSource = categories;
        ManufacturerBox.ItemsSource = manufacturers;
        SupplierBox.ItemsSource = suppliers;
    }

    private void AddOrEditClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_product.ProductId>0 && _product.ProductId != null)
        {
            var EditProduct = DataContext as Product;
            EditProduct.Category = CategoryBox.SelectedItem as Category;
            EditProduct.ProductName = ProductNameBox.SelectedItem as ProductName;
            EditProduct.Manufacturer = ManufacturerBox.SelectedItem as Manufacturer;
            EditProduct.Supplier = SupplierBox.SelectedItem as Supplier;
            context.Products.Update(EditProduct);
            context.SaveChanges();
        }
        else
        {
            var newProduct = DataContext as Product;
            newProduct.ProductId = context.Products.Max(x => x.ProductId) + 1;
            newProduct.Category = CategoryBox.SelectedItem as Category;
            newProduct.ProductName = ProductNameBox.SelectedItem as ProductName;
            newProduct.Manufacturer = ManufacturerBox.SelectedItem as Manufacturer;
            newProduct.Supplier = SupplierBox.SelectedItem as Supplier;
            context.Products.Add(newProduct);
            context.SaveChanges();
        }
    }

    private void BackClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new CatalogWindow(_user);
        win.Show();
        Close();
    }

    private async void EditImage(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new Avalonia.Platform.Storage.FilePickerOpenOptions
        {
            Title = "Выберите изображение",
            AllowMultiple = false
        });
        if (files.Count() > 0)
        {
            var file = files[0].Path.LocalPath;
            var imageFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");
            var newFileName = $"{Guid.NewGuid()}{Path.GetExtension(file)}";
            var destPath = Path.Combine(imageFolder, newFileName);

            File.Copy(file, destPath);
            ProductImage.Source = new Bitmap(destPath);
            if (DataContext is Product)
            {
                _product.ImagePath = "images/" + newFileName;
            }
        }
    }
}
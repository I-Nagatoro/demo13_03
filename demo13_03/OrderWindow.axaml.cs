using Avalonia;
using Avalonia.Collections;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using demo13_03.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace demo13_03;

public partial class OrderWindow : Window
{
    User _user;
    private DbContext1 context;
    public OrderWindow()
    {
        InitializeComponent();
    }
    public OrderWindow(User user)
    {
        InitializeComponent();
        context = new DbContext1();
        _user = user;
        DataContext = new { Orders = context.Orders.Include(x => x.Pvz).Include(x => x.Status).ToList(), allStatus = context.Statuses.ToList() };

        if (user.RoleId == 1)
        {
            AddOrderBtn.IsVisible = true;
        }
        FioTxt.Text = user.Fio;
    }


    private void BackClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new CatalogWindow(_user);
        win.Show();
        Close();
    }

    private void StatusUpdateClick(object? sender, SelectionChangedEventArgs e)
    {
        var select = OrderList.SelectedItem as Order;
        if (select != null)
        {
            context.Orders.Update(select);
            context.SaveChanges();
        }
    }

    private void OrderSelect(object? sender, SelectionChangedEventArgs e)
    {
        if (e.Source is ComboBox)
        {
            return;
        }
        var select = OrderList.SelectedItem as Order;
        var win = new AddOrEditOrderWindow(_user, select);
        win.Show();
        Close();
    }

    private void AddOrderClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new AddOrEditOrderWindow(_user, null);
        win.Show();
        Close();
    }
}
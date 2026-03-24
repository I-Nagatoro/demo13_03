using Avalonia;
using Avalonia.Controls;
using Avalonia.Data.Converters;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using demo13_03.Models;
using MsBox.Avalonia;
using System;
using System.Globalization;
using System.Linq;
using Tmds.DBus.Protocol;

namespace demo13_03;

public partial class AddOrEditOrderWindow : Window
{
    Order _order;
    User _user;
    private DbContext1 context;
    private bool _isNew;
    public AddOrEditOrderWindow()
    {
        InitializeComponent();
    }
    public AddOrEditOrderWindow(User user, Order order = null)
    {
        InitializeComponent();
        context = new DbContext1();
        _user = user;
        _isNew = order == null || order.OrderId == 0;
        FioTxt.Text = user.Fio;
       
        _order = order ?? new Order
        {
            UserId = _user.UserId,
            Code = GenerateCode(),
            DateOrder = DateOnly.FromDateTime(DateTime.Today),
            DateDelivery = DateOnly.FromDateTime(DateTime.Today.AddDays(3)),
            StatusId = 1,
            PvzId = 1
        };

        DataContext = new
        {
            Order = _order,
            Statuses = context.Statuses.ToList(),
            Pvzs = context.Pvzs.ToList()
        };

        if (_order.DateOrder > DateOnly.MinValue)
            DateOrder.SelectedDate = new DateTimeOffset(_order.DateOrder.ToDateTime(TimeOnly.MinValue));

        if (_order.DateDelivery > DateOnly.MinValue)
            DateDelivery.SelectedDate = new DateTimeOffset(_order.DateDelivery.ToDateTime(TimeOnly.MinValue));
    }

    private string GenerateCode()
    {
        return $"{new Random().Next(1000, 9999)}";
    }

    private async void SaveClick(object? sender, RoutedEventArgs e)
    {

        if (_isNew)
        {
            _order.OrderId = context.Orders.Max(x => x.OrderId) + 1;
            _order.DateOrder = DateOrder.SelectedDate.HasValue
                ? DateOnly.FromDateTime(DateOrder.SelectedDate.Value.DateTime)
                : DateOnly.FromDateTime(DateTime.Today);

            _order.DateDelivery = DateDelivery.SelectedDate.HasValue
                ? DateOnly.FromDateTime(DateDelivery.SelectedDate.Value.DateTime)
                : DateOnly.FromDateTime(DateTime.Today.AddDays(3));

            var selectedPvz = PvzBox.SelectedItem as Pvz;
            if (selectedPvz != null)
                _order.PvzId = selectedPvz.PvzId;

            var selectedStatus = StatusBox.SelectedItem as Status;
            if (selectedStatus != null)
                _order.StatusId = selectedStatus.StatusId;
            context.Orders.Add(_order);
        }
        else
        {
            var existingOrder = context.Orders.Find(_order.OrderId);
            if (existingOrder == null)
            {
                var msg = MessageBoxManager.GetMessageBoxStandard("Error", "Заказ не найден!", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                msg.ShowAsPopupAsync(this);
                return;
            }

            if (DateOrder.SelectedDate.HasValue)
                existingOrder.DateOrder = DateOnly.FromDateTime(DateOrder.SelectedDate.Value.DateTime);

            if (DateDelivery.SelectedDate.HasValue)
                existingOrder.DateDelivery = DateOnly.FromDateTime(DateDelivery.SelectedDate.Value.DateTime);

            var selectedPvz = PvzBox.SelectedItem as Pvz;
            if (selectedPvz != null)
                existingOrder.PvzId = selectedPvz.PvzId;

            var selectedStatus = StatusBox.SelectedItem as Status;
            if (selectedStatus != null)
                existingOrder.StatusId = selectedStatus.StatusId;
        }

        await context.SaveChangesAsync();
        var win = new OrderWindow(_user);
        win.Show();
        Close();
    }

    private void DeleteClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var deleteOrder = context.Orders.Where(x => x.OrderId == _order.OrderId).FirstOrDefault();
        context.Orders.Remove(deleteOrder);
        var RecordForDelete = context.OrderProducts.Where(x => x.OrderId == _order.OrderId).ToList();
        foreach (var record in RecordForDelete)
        {
            context.OrderProducts.Remove(record);
        }
        context.SaveChanges();
        var win = new OrderWindow(_user);
        win.Show();
        Close();
    }

    private void BackClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var win = new OrderWindow(_user);
        win.Show();
        Close();
    }
}
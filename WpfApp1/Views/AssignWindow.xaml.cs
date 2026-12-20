using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Ksd.BLL.DTO;

namespace WpfApp1.Views;

public partial class AssignWindow : Window
{
    public long CourierId { get; private set; }
    public long TransportId { get; private set; }

    public AssignWindow(long orderId, List<CourierPickDto> couriers, List<TransportPickDto> transports)
    {
        InitializeComponent();
        TitleText.Text = $"Заказ №{orderId}";
        CourierBox.ItemsSource = couriers;
        TransportBox.ItemsSource = transports;
    }

    private void Confirm_Click(object sender, RoutedEventArgs e) { 
    if(CourierBox.SelectedValue is not long courierId || TransportBox.SelectedValue is not long transportId)
        {
            ErrorText.Text = "Выберите курьера и транспорт";
            return;
        }

    CourierId = courierId;
    TransportId = transportId;
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) { 
    DialogResult = false;
    }
}

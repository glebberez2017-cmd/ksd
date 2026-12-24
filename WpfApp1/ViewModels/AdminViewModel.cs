using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ksd.BLL.Services;
using Ksd.PL.Infrastructure;

namespace Ksd.PL.ViewModels
{
    public class AdminViewModel : ViewModelBase
    {
        private readonly OrderService _orders;
        private decimal _kmRate;
        private string _message = "";

        public AdminViewModel(OrderService orders)
        {
            _orders = orders;
            KmRate = _orders.GetKmRate();
            SaveRateCommand = new RelayCommand(_ => SaveRate());
        }

        public decimal KmRate
        {
            get => _kmRate;
            set => Set(ref _kmRate, value);
        }

        public string Message
        {
            get => _message;
            set => Set(ref _message, value);
        }

        public RelayCommand SaveRateCommand { get; }

        private void SaveRate()
        {
            if (KmRate <= 0)
            {
                Message = "Ставка должна быть больше нуля";
                return;
            }
            _orders.SetKmRate(KmRate);
            Message = "Ставка сохранена";
        }
    }
}

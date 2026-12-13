using Ksd.PL.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ksd.PL.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private object? _currentPage;

        public MainViewModel()
        {
            ShowClientCommand = new RelayCommand(_ => CurrentPage = new ClientViewModel());
            ShowCourierCommand = new RelayCommand(_ => CurrentPage = new CourierViewModel());
            ShowOperatorCommand = new RelayCommand(_ => CurrentPage = new OperatorViewModel());
            ShowAdminCommand = new RelayCommand(_ => CurrentPage = new AdminViewModel());
            CurrentPage = new ClientViewModel();
        }

        public string UserName => AppSession.Current?.FullName ?? "";

        public object? CurrentPage
        {
            get => _currentPage;
            set => Set(ref _currentPage, value);
        }

        public RelayCommand ShowClientCommand { get; }
        public RelayCommand ShowCourierCommand { get; }
        public RelayCommand ShowOperatorCommand { get; }
        public RelayCommand ShowAdminCommand { get; }
    }
}

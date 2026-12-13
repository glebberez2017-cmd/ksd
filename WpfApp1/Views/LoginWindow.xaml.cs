using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Ksd.BLL.Services;
using Ksd.PL;
using Ksd.PL.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace WpfApp1;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();

        var auth = App.Services.GetRequiredService<AuthService>();
        var vm = new LoginViewModel(auth);
        vm.PropertyChanged += OnViewModelPropertyChanged;
        vm.LoggedIn += user =>
        {
            AppSession.Current = user;
            new MainWindow().Show();
            Close();
        };
        DataContext = vm;
        ShowRegister(vm.IsRegisterMode);
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(LoginViewModel.IsRegisterMode) && sender is LoginViewModel vm)
            ShowRegister(vm.IsRegisterMode);
    }

    private void ShowRegister(bool show)
    {
        RegisterPanel.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
    }

    private void PasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
            vm.Password = PasswordInput.Password;
    }
}
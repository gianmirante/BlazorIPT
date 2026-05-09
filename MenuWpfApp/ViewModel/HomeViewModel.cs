using MenuWpf.Commands;
using MenuWpfApp;
using MenuWpfApp.Views;
using System;
using System.Windows.Input;

namespace MenuWpf.ViewModel
{
    public class HomeViewModel : BaseViewModel
    {
        public ICommand GotoMenuCommand { get; }

        public HomeViewModel()
        {
            GotoMenuCommand = new RelayCommand(GotoMenu);
        }

        private void GotoMenu(object parameter)
        {
            var menuWindow = new MenuViews();

            menuWindow.DataContext = App.ServiceProvider.GetService(typeof(MenuViewModel));
            menuWindow.Show();


            foreach (var window in System.Windows.Application.Current.Windows)
            {
                if (window is HomeViews)
                {
                    ((System.Windows.Window)window).Close();
                    break;
                }
            }
        }
    }
}
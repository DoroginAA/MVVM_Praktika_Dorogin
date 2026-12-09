using HomeLibrary.Services.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace HomeLibrary.Services
{
    public class WpfDialogService : IDialogService
    {
        public void ShowMessage(string message, string title = "Сообщение")
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}

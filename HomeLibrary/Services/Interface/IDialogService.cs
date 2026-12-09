using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.Services.Interface
{
    public interface IDialogService
    {
        void ShowMessage(string message, string title = "Сообщение");
    }
}

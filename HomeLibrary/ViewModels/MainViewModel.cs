using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HomeLibrary.Models;
using HomeLibrary.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeLibrary.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IDataService _dataService;

        [ObservableProperty]
        private ObservableObject? _currentViewModel;

        public MainViewModel(IDataService dataService)
        {
            _dataService = dataService;
            NavigateToBooksList();
        }

        [RelayCommand]
        public void NavigateToBooksList()
        {
            CurrentViewModel = new BooksListViewModel(_dataService, this);
        }

        [RelayCommand]
        public void NavigateToAddBook()
        {
            CurrentViewModel = new BookEditViewModel(_dataService, this, null);
        }

        public void NavigateToEditBook(int bookId)
        {
            CurrentViewModel = new BookEditViewModel(_dataService, this, bookId);
        }

        [RelayCommand]
        public void NavigateBack()
        {
            NavigateToBooksList();
        }
    }
}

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
    public partial class BooksListViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly MainViewModel _main;

        public ObservableCollection<Book> Books { get; } = new();

        [ObservableProperty]
        private Book? _selectedBook;

        public int TotalBooks => Books.Count;
        public int TotalPagesRead => Books.Where(b => b.IsRead).Sum(b => b.Pages);

        public BooksListViewModel(IDataService dataService, MainViewModel main)
        {
            _dataService = dataService;
            _main = main;
            LoadBooks();
        }

        private void LoadBooks()
        {
            Books.Clear();
            foreach (var book in _dataService.GetBooks())
                Books.Add(book);
            OnPropertyChanged(nameof(TotalBooks));
            OnPropertyChanged(nameof(TotalPagesRead));
        }

        [RelayCommand]
        private void Add() => _main.NavigateToAddBook();

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private void Edit()
        {
            if (SelectedBook is not null)
                _main.NavigateToEditBook(SelectedBook.Id);
        }

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private void Delete()
        {
            if (SelectedBook is null) return;
            _dataService.DeleteBook(SelectedBook.Id);
            LoadBooks();
        }

        private bool CanEditOrDelete() => SelectedBook is not null;

        partial void OnSelectedBookChanged(Book? value)
        {
            EditCommand.NotifyCanExecuteChanged();
            DeleteCommand.NotifyCanExecuteChanged();
        }
    }
}

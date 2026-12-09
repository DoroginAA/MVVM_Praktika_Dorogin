using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HomeLibrary.Models;
using HomeLibrary.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace HomeLibrary.ViewModels
{
    public partial class BookEditViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly MainViewModel _main;
        private readonly int? _bookId;

        [ObservableProperty] private string _title = string.Empty;
        [ObservableProperty] private string _author = string.Empty;
        [ObservableProperty] private int _year;
        [ObservableProperty] private int _pages;
        [ObservableProperty] private bool _isRead;

        public string Header => _bookId is null ? "Добавить книгу" : "Редактировать книгу";

        public BookEditViewModel(IDataService dataService, MainViewModel main, int? bookId)
        {
            _dataService = dataService;
            _main = main;
            _bookId = bookId;

            if (bookId is not null)
            {
                var book = _dataService.GetBookById(bookId.Value);
                if (book is not null)
                {
                    Title = book.Title;
                    Author = book.Author;
                    Year = book.Year;
                    Pages = book.Pages;
                    IsRead = book.IsRead;
                }
            }
        }

        [RelayCommand(CanExecute = nameof(CanSave))]
        private void Save()
        {
            var book = new Book
            {
                Title = Title,
                Author = Author,
                Year = Year,
                Pages = Pages,
                IsRead = IsRead
            };

            if (_bookId is null)
                _dataService.AddBook(book);
            else
            {
                book.Id = _bookId.Value;
                _dataService.UpdateBook(book);
            }

            _main.NavigateToBooksList();
        }

        private bool CanSave() =>
            !string.IsNullOrWhiteSpace(Title) &&
            !string.IsNullOrWhiteSpace(Author) &&
            Year > 0 && Pages > 0;

        [RelayCommand]
        private void Back() => _main.NavigateToBooksList();

        partial void OnTitleChanged(string value) => SaveCommand.NotifyCanExecuteChanged();
        partial void OnAuthorChanged(string value) => SaveCommand.NotifyCanExecuteChanged();
        partial void OnYearChanged(int value) => SaveCommand.NotifyCanExecuteChanged();
        partial void OnPagesChanged(int value) => SaveCommand.NotifyCanExecuteChanged();
    }
}

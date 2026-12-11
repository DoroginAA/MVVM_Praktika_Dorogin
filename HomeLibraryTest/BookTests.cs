using HomeLibrary.Models;
using HomeLibrary.Services;
using HomeLibrary.ViewModels;
using Moq;
using Xunit;

namespace HomeLibraryTest
{
    public class BookTests
    {
        // Валидация (нельзя добавить книгу с пустым названием)
        [Fact]
        public void CanSave_WhenTitleIsEmpty_ReturnsFalse()
        {
            // Создаем "фальшивый" сервис данных
            var mockService = new Mock<IDataService>();

            // Создаем ViewModel редактирования. 
            // Вместо MainViewModel передаем null (он нам не нужен для проверки валидации)
            var vm = new BookEditViewModel(mockService.Object, null!, null);

            // Устанавливаем неверные данные: название пустое, автор есть, страницы есть.
            vm.Title = "";
            vm.Author = "Лев Толстой";
            vm.Year = 2020;
            vm.Pages = 100;

            // Act
            // Спрашиваем у команды сохранения: "Ты можешь выполниться?"
            var canExecute = vm.SaveCommand.CanExecute(null);

            // Assert
            // Утверждаем, что команда НЕ может выполниться
            Assert.False(canExecute);
        }

        // Граничные значения (нельзя добавить книгу с отрицательными страницами)
        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-500)]
        public void CanSave_WhenPagesAreNotPositive_ReturnsFalse(int invalidPages)
        {
            // Arrange
            var mockService = new Mock<IDataService>();
            var vm = new BookEditViewModel(mockService.Object, null!, null);

            // Заполняем всё правильно, КРОМЕ страниц
            vm.Title = "Война и мир";
            vm.Author = "Лев Толстой";
            vm.Year = 1869;
            vm.Pages = invalidPages; // Подставляем плохое значение

            // Act
            var canExecute = vm.SaveCommand.CanExecute(null);

            // Assert
            Assert.False(canExecute); // Сохранять нельзя
        }

        // Изоляция зависимостей (проверяем, что при сохранении вызывается сервис)
        [Fact]
        public void Save_WhenDataIsValid_CallsAddBookOnService()
        {
            // Создаем фальшивый сервис
            var mockService = new Mock<IDataService>();

            // Настраиваем фальшивый сервис, чтобы он возвращал пустой список книг (чтобы не было ошибки при возврате назад)
            mockService.Setup(s => s.GetBooks()).Returns(new List<Book>());
            mockService.Setup(s => s.GetBookById(It.IsAny<int>())).Returns((Book?)null);

            // Передаем null в качестве MainViewModel
            var mockMainVm = new Mock<MainViewModel>(mockService.Object);
            var vm = new BookEditViewModel(mockService.Object, mockMainVm.Object, null);

            // Заполняем форму правильными данными
            vm.Title = "Новая книга";
            vm.Author = "Автор";
            vm.Year = 2024;
            vm.Pages = 300;

            // Выполняем команду сохранения
            vm.SaveCommand.Execute(null);

            // Проверяем (Verify): был ли вызван метод AddBook у фальшивого сервиса ровно 1 раз?
            // Если да - значит ViewModel правильно передала данные в сервис.
            mockService.Verify(s => s.AddBook(It.IsAny<Book>()), Times.Once);
        }
    }
}
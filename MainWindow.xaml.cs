using BookStore.Models;
using BookStore.Services;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BookStore
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Store _store;
        StoreService _storeService;
        AuthService _authService;
        Registration _registration;
        public MainWindow()
        {
            _store = new(new Storage()); 
            _storeService = new (_store); 
            _authService = new AuthService(new AgePolicy(),_storeService);
            _registration = new Registration(_authService);

            InitializeComponent();
            _authService.SuccessfulReg += MainWindow_SuccessfulRegMessage;
            Loaded += MainWindow_Loaded;          
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await _store.LoadUsers();         
        }

        private void MainWindow_SuccessfulRegMessage(object? sender, EventArgs e)
        {
            MessageBox.Show("Пользователь зарегистрирован", "Успешная регистрация!", MessageBoxButton.OK, MessageBoxImage.Information);
            _registration.Close();
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {           
            _registration.Show();
        }
    }
}
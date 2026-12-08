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

namespace ListazasEsFelvetel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int seletecMovieId;
        public MainWindow()
        {
            InitializeComponent();

            try
            {
                dgMovies.ItemsSource = Database.GetMovies();
            }
            catch(Exception ex)
            {
                MessageBox.Show("nem sikerült kapcsolódni az adatbázishoz\n" + ex.Message, "adatbázishiba", MessageBoxButton.OK, MessageBoxImage.Error);
                Application.Current.Shutdown();
            }
        }

        private void dgMovies_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(dgMovies.SelectedItem is Movie film)
            {
                seletecMovieId = film.Id;
                tbTitle.Text = film.Title;
                tbGenre.Text = film.Genre;
                tbYear.Text = film.Year.ToString();
                tbRating.Text = film.Rating.ToString();
            }

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if(dgMovies.SelectedItem is Movie film)
            {
                if(string.IsNullOrWhiteSpace(tbTitle.Text) || string.IsNullOrWhiteSpace(tbGenre.Text) || string.IsNullOrWhiteSpace(tbYear.Text) || string.IsNullOrWhiteSpace(tbRating.Text))
                {
                    MessageBox.Show("minden mező kitöltése kötelező", "üres mezők", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;

                }
                else if(!int.TryParse(tbYear.Text, out int year))
                {
                    MessageBox.Show("a megjelenés éve csak szám lehet", "hibás számmező", MessageBoxButton.OK, MessageBoxImage.Warning);

                }
                else if (!double.TryParse(tbRating.Text, out double rating))
                {
                    MessageBox.Show("az értékelés csak szám lehet", "hibás értékelés mező", MessageBoxButton.OK, MessageBoxImage.Warning);

                }
                else
                {
                    try
                    {
                        Database.UpdateMovie(seletecMovieId, tbTitle.Text, tbGenre.Text, year, rating);
                        dgMovies.ItemsSource = Database.GetMovies();
                        MessageBox.Show("film adatai sikeresen módosítva", "siker", MessageBoxButton.OK, MessageBoxImage.Information);
                    }catch(Exception ex)
                    {
                        MessageBox.Show("hiba a módosítás során\n" + ex.Message, "hiba", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                    tbTitle.Clear();
                    tbGenre.Clear();
                    tbYear.Clear();
                    tbRating.Clear();

                }
            }
            else
            {
                MessageBox.Show("válassz ki filmet", "figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

        }
    }
}
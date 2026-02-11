using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace PlanLekcjiApp
{
    public partial class MainWindow : Window
    {
        // Kolekcja, która "powiadamia" tabelę o zmianach
        public ObservableCollection<Lesson> ListaLekcji { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            // Inicjalizacja listy
            ListaLekcji = new ObservableCollection<Lesson>();

            // Połączenie listy z DataGrid
            DataGridPlan.ItemsSource = ListaLekcji;
        }

        // Obsługa dodawania
        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtNazwa.Text))
            {
                MessageBox.Show("Podaj nazwę przedmiotu!", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Pobieramy tekst z ComboBoxa
            string wybranyDzien = ((ComboBoxItem)ComboDzien.SelectedItem).Content.ToString();

            // Dodajemy nowy obiekt do kolekcji
            ListaLekcji.Add(new Lesson
            {
                Nazwa = TxtNazwa.Text,
                Godzina = TxtGodzina.Text,
                Sala = TxtSala.Text,
                DzienTygodnia = wybranyDzien
            });

            // Czyszczenie pól po sukcesie
            WyczyscPola();
        }

        // Obsługa usuwania
        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (DataGridPlan.SelectedItem is Lesson wybranaLekcja)
            {
                var wynik = MessageBox.Show($"Czy na pewno usunąć: {wybranaLekcja.Nazwa}?", "Potwierdzenie", MessageBoxButton.YesNo);
                if (wynik == MessageBoxResult.Yes)
                {
                    ListaLekcji.Remove(wybranaLekcja);
                }
            }
            else
            {
                MessageBox.Show("Najpierw zaznacz przedmiot w tabeli!");
            }
        }

        private void WyczyscPola()
        {
            TxtNazwa.Clear();
            TxtGodzina.Clear();
            TxtSala.Clear();
        }
    }
}
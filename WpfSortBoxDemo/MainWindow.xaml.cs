using System.Windows;

namespace WpfSortBoxDemo
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MySortBox_SelectedSortChanged(object sender, RoutedEventArgs e)
        {
            Title = $"선택된 정렬: {MySortBox.SelectedSort}";
        }
    }
}

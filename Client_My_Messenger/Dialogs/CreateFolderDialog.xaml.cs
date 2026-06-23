using System.Windows;

namespace Client_My_Messenger.Dialogs
{
    public partial class CreateFolderDialog : Window
    {
        public string FolderName { get; private set; } = string.Empty;

        public CreateFolderDialog()
        {
            InitializeComponent();
        }

        private void Create_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FolderNameBox.Text))
            {
                MessageBox.Show("Введите название папки", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            FolderName = FolderNameBox.Text.Trim();
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
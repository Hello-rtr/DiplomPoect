using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Client_My_Messenger.Models;

namespace Client_My_Messenger.Dialogs
{
    public partial class AddChatsToFolderDialog : Window, INotifyPropertyChanged
    {
        private List<ChatSelectionItem> _chats = new();
        public List<ChatSelectionItem> Chats
        {
            get => _chats;
            set { _chats = value; OnPropertyChanged(); }
        }

        public List<int> SelectedChatIds => Chats.Where(c => c.IsSelected).Select(c => c.ChatId).ToList();

        public AddChatsToFolderDialog(List<Chat> allChats, List<int> alreadyInFolder)
        {
            InitializeComponent();
            DataContext = this;

            Chats = allChats.Select(c => new ChatSelectionItem
            {
                ChatId = c.Id,
                ChatName = c.Name,
                IsSelected = alreadyInFolder.Contains(c.Id)
            }).ToList();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class ChatSelectionItem : INotifyPropertyChanged
    {
        public int ChatId { get; set; }
        public string ChatName { get; set; } = string.Empty;

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
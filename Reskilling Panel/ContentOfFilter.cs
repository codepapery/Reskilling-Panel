using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Reskilling_Panel
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>

    public class ContentOfFilter : INotifyPropertyChanged
    {
        string _Text;
        public string Text
        {
            get { return _Text; }
            set
            {
                _Text = value;
                OnPropertyChanged();
            }
        }

        bool _IsSelected;
        public bool IsSelected
        {
            get { return _IsSelected; }
            set
            {
                _IsSelected = value;
                OnPropertyChanged();
            }
        }

        public ContentOfFilter()
        {
            IsSelected = true;
        }

        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            ContentOfFilter item = obj as ContentOfFilter;
            if (item as ContentOfFilter == null) return false;
            return item.IsSelected == this.IsSelected && item.Text == this.Text;
        }

        public override int GetHashCode()
        {
            int HashCode = 0;
            if (this.IsSelected) HashCode = 1;
            return this.Text.Length + HashCode;
        }

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}

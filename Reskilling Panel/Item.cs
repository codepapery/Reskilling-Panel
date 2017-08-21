using System.ComponentModel;

namespace Reskilling_Panel
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>

    public class Item : INotifyPropertyChanged
    {
        string _Text;
        public string Text
        {
            get { return _Text; }
            set
            {
                _Text = value;
                if (PropertyChanged != null)
                    PropertyChanged(this, new PropertyChangedEventArgs("Text"));
            }
        }

        bool _IsSelected;
        public bool IsSelected
        {
            get { return _IsSelected; }
            set
            {
                _IsSelected = value;
                if (PropertyChanged != null)
                    PropertyChanged(this, new PropertyChangedEventArgs("IsSelected"));
            }
        }

        public override bool Equals(object obj)
        {
            if (obj == null) return false;
            Item item = obj as Item;
            if (item as Item == null) return false;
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

        #endregion
    }
}

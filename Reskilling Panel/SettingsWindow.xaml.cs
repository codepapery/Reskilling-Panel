using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Reskilling_Panel
{
    /// <summary>
    /// Логика взаимодействия для SettingsWindow.xaml
    /// </summary>
    public partial class SettingsWindow : Window
    {
        public SettingsStruct InternalSet;

        public SettingsWindow(SettingsStruct ExternSet)
        {
            InitializeComponent();
            InternalSet = ExternSet;
            tbSchedule.Text = ExternSet.sNameList[0];
            tbNameListS.Text = ExternSet.sNameList[1];
            tbArea.Text = ExternSet.sNameList[2];
            tbLogins.Text = ExternSet.sNameList[3];
            tbNameListL.Text = ExternSet.sNameList[4];
        }

        private void Accept_Click(object sender, RoutedEventArgs e)
        {
            InternalSet.sNameList[0] = tbSchedule.Text;
            InternalSet.sNameList[1] = tbNameListS.Text;
            InternalSet.sNameList[2] = tbArea.Text;
            InternalSet.sNameList[3] = tbLogins.Text;
            InternalSet.sNameList[4] = tbNameListL.Text;
            this.DialogResult = true;
        }
    }
}

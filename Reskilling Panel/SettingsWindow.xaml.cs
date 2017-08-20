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
            tbNameScheduleList.Text = ExternSet.sNameList[1];
            tbStatistica.Text = ExternSet.sNameList[2];
            tbNameList.Text = ExternSet.sNameList[3];
            tbNameTrain.Text = ExternSet.sNameList[4];
            tbAgSkillGroup.Text = ExternSet.sNameList[5];
            tbAgTeam29.Text = ExternSet.sNameList[6];
        }

        private void Accept_Click(object sender, RoutedEventArgs e)
        {
            InternalSet.sNameList[0] = tbSchedule.Text;
            InternalSet.sNameList[1] = tbNameScheduleList.Text;
            InternalSet.sNameList[2] = tbStatistica.Text;
            InternalSet.sNameList[3] = tbNameList.Text;
            InternalSet.sNameList[4] = tbNameTrain.Text;
            InternalSet.sNameList[5] = tbAgSkillGroup.Text;
            InternalSet.sNameList[6] = tbAgTeam29.Text;
            this.DialogResult = true;
        }
    }
}

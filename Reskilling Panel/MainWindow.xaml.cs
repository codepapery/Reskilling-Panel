using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;

namespace Reskilling_Panel
{
    public partial class MainWindow : Window
    {
        private int idxRowChanged = -1;
        private int idxColumnChanged = -1;
        private MainViewModel mainViewModel;
        private TextBox EditValueDirection = null;
        private Label SaveLabel = null;

        public MainWindow()
        {
            InitializeComponent();
            Workers _workers = (Workers)this.Resources["workers"];
            CollectionViewSource cvsWrk = (CollectionViewSource)this.Resources["cvsWorkers"];
            mainViewModel = new MainViewModel(cvsWrk, _workers);
            this.DataContext = mainViewModel;
            
            int minutesFile1 = FileOperation.GetLastUpdateFileInMinutes(mainViewModel.SettingsAppView.AgTeam29FileName);
            int minutesFile2 = FileOperation.GetLastUpdateFileInMinutes(mainViewModel.SettingsAppView.AgentSkillFileName);
            LLastUpdateMinute1.Content = minutesFile1.ToString() + " минут назад";
            LLastUpdateMinute2.Content = minutesFile2.ToString() + " минут назад";

            DispatcherTimer dtimer = new DispatcherTimer();
            dtimer.Tick += new EventHandler(DispatcherTimer_Tick);
            dtimer.Interval = new TimeSpan(0, 0, 10);
            dtimer.Start();
        }

        private void DispatcherTimer_Tick(object sender, EventArgs e)
        {
            int minutesFile1 = FileOperation.GetLastUpdateFileInMinutes(mainViewModel.SettingsAppView.AgTeam29FileName);
            int minutesFile2 = FileOperation.GetLastUpdateFileInMinutes(mainViewModel.SettingsAppView.AgentSkillFileName);
            LLastUpdateMinute1.Content = minutesFile1.ToString() + " минут назад";
            LLastUpdateMinute2.Content = minutesFile2.ToString() + " минут назад";
        }

        private void CB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = e.Source as ComboBox;
            if (cmb != null) cmb.Text = null;
        }

        private void Label_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Label label = e.Source as Label;
            if (label != null)
                if (EditValueDirection == null)
                {
                    object RowPos = label.GetValue(Grid.RowProperty);
                    object ColPos = label.GetValue(Grid.ColumnProperty);
                    SaveLabel = label;
                    idxRowChanged = (int)RowPos - 1;
                    idxColumnChanged = (int)ColPos;
                    EditValueDirection = new TextBox();
                    EditValueDirection.Margin = new Thickness(5, 5, 5, 5);
                    EditValueDirection.VerticalContentAlignment = VerticalAlignment.Center;
                    EditValueDirection.Name = "TBLabel";
                    EditValueDirection.KeyUp += TextBox_KeyUp;
                    EditValueDirection.PreviewTextInput += TextValidation;
                    Grid4Label.Children.Add(EditValueDirection);
                    Grid4Label.RegisterName(EditValueDirection.Name, EditValueDirection);
                    EditValueDirection.SetValue(Grid.RowProperty, RowPos);
                    EditValueDirection.SetValue(Grid.ColumnProperty, ColPos);
                    EditValueDirection.Focus();
                }
        }

        private void TextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                TextBox txtBox = e.Source as TextBox;
                double dcount;
                int d;
                if (txtBox != null)
                {
                    if (txtBox.Name == "TBLabel")
                    {
                        if (txtBox.Text == "")
                        {
                            if (idxColumnChanged == 2) mainViewModel.SettingsAppView.RecommendedNumberOfWorkerDay[idxRowChanged] = "0";
                            if (idxColumnChanged == 3) mainViewModel.SettingsAppView.RecommendedNumberOfWorkerEvening[idxRowChanged] = "0";
                        }
                        else
                        {
                            if (idxColumnChanged == 2) mainViewModel.SettingsAppView.RecommendedNumberOfWorkerDay[idxRowChanged] = txtBox.Text;
                            if (idxColumnChanged == 3) mainViewModel.SettingsAppView.RecommendedNumberOfWorkerEvening[idxRowChanged] = txtBox.Text;
                        }
                        Grid4Label.UnregisterName(EditValueDirection.Name);
                        Grid4Label.Children.Remove(EditValueDirection);
                        EditValueDirection = null;
                        if(SaveLabel.Name == "LSiberia09")
                        {
                            dcount = Convert.ToDouble(LSiberia09.Content) * 0.3;
                            d = Convert.ToInt32(dcount);
                            mainViewModel.SettingsAppView.RecommendedNumberOfWorkerDay[1] = d.ToString();//LCentr09
                            mainViewModel.SettingsAppView.RecommendedNumberOfWorkerDay[7] = d.ToString();//LUral09.Content = d.ToString();
                            mainViewModel.SettingsAppView.RecommendedNumberOfWorkerDay[9] = d.ToString();//LVolga09.Content = d.ToString();
                            dcount = Convert.ToDouble(LSiberia09.Content) * 0.55;
                            d = Convert.ToInt32(dcount);
                            mainViewModel.SettingsAppView.RecommendedNumberOfWorkerDay[11] = d.ToString();//LSouth09.Content = d.ToString();
                        }
                        SaveLabel = null;
                        mainViewModel.StatusOfExecution = FileOperation.SaveSetFile(mainViewModel.SettingsAppView);
                    }
                }
            }
        }

        private void TextValidation(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !new Regex("^[0-9]").IsMatch(e.Text);
        }

        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton radioButton = e.Source as RadioButton;
            if (radioButton.Name == "RBDay")
            {
                if (RBEvening != null) RBEvening.IsChecked = false;
            }
            else
                RBDay.IsChecked = false;
        }
    }
}

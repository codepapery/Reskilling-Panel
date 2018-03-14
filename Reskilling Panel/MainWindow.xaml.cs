using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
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
        private DateTime SelectedDate;
        private int idxRowChanged = -1;
        private int idxColumnChanged = -1;
        private MainViewModel mainViewModel;
        private CreateListOfWorkers createListOfWorkers;
        private TextBox TBDirectionEdit = null;
        private Label SaveLabel = null;
        private Workers _workers;
        private CollectionViewSource cvsWrk;
        private CheckBox checkedContent = null;
        private Stack<int> stackFilter;
        private int IndexToSkip
        {
            get
            {
                if (checkedContent == null) return -1;
                else return (int)Enum.Parse(typeof(Filters), checkedContent.Name);
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            _workers = (Workers)this.Resources["workers"];
            cvsWrk = (CollectionViewSource)this.Resources["cvsWorkers"];
            cvsWrk.Filter += CvsWrk_Filter;
            stackFilter = new Stack<int>();
            mainViewModel = new MainViewModel();
            this.DataContext = mainViewModel;

            createListOfWorkers = new CreateListOfWorkers();
            createListOfWorkers.ImportDataError += mainViewModel.OnImportDataError;
            createListOfWorkers.ImportDataComplete += mainViewModel.OnImportDataComplete;

            
            int minutesFile1 = FileOperation.GetLastUpdateFileInMinutes(mainViewModel.SettingsAppView.AgTeam29FileName);
            int minutesFile2 = FileOperation.GetLastUpdateFileInMinutes(mainViewModel.SettingsAppView.AgentSkillFileName);
            LLastUpdateMinute1.Content = minutesFile1.ToString() + " минут назад";
            LLastUpdateMinute2.Content = minutesFile2.ToString() + " минут назад";

            DispatcherTimer dtimer = new DispatcherTimer();
            dtimer.Tick += new EventHandler(DispatcherTimer_Tick);
            dtimer.Interval = new TimeSpan(0, 0, 10);
            dtimer.Start();
            _workers.CollectionChanged += (sender, e) =>
            {
                checkedContent = null;
                mainViewModel.EnableUpdateMenuItem = true;
                stackFilter.Clear();
                Worker.RefillingContentForFilterComplete(-1);
            };
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            string headerMenuItem = ((MenuItem)sender).Header.ToString();
            switch (headerMenuItem)
            {
                case "Настройки":
                    SettingsWindow wSettings = new SettingsWindow(mainViewModel.SettingsAppView);
                    wSettings.ShowDialog();
                    if (wSettings.DialogResult == true)
                    {
                        mainViewModel.SettingsAppView = (SettingsAppView)wSettings.CachedSettings.Clone();
                        mainViewModel.StatusOfExecution = FileOperation.SaveSetFile(mainViewModel.SettingsAppView);
                    }
                    break;
                case "Выход":
                    Application.Current.Shutdown();
                    break;
                case "О программе":
                    MessageBox.Show("Панель рескиллинга для 09/009.\nАвтор: Маторыкин С.А.", "О программе");
                    break;
                case "Извлечь данные":
                    SelectedDate = DateTime.Now;
                    LSelectedDate.Content = DateTime.Now.ToShortDateString();
                    createListOfWorkers.DataImport(mainViewModel.SettingsAppView.ConvertSettingsToDictionary());
                    break;
                case "На сегодня":
                    SelectedDate = DateTime.Now;
                    LSelectedDate.Content = DateTime.Now.ToShortDateString();
                    _workers.AddNewRange(createListOfWorkers.WorkersWhoAreWorkingToday);
                    break;
                case "На завтра":
                    SelectedDate = DateTime.Now.AddDays(1);
                    LSelectedDate.Content = DateTime.Now.AddDays(1).ToShortDateString();
                    _workers.AddNewRange(createListOfWorkers.WorkersWhoAreWorkingTomorrow);
                    break;
                case "Обновить данные":
                    createListOfWorkers.DataImport(mainViewModel.SettingsAppView.ConvertSettingsToDictionary());
                    if (SelectedDate.ToShortDateString() == DateTime.Now.ToShortDateString())
                        _workers.AddNewRange(createListOfWorkers.WorkersWhoAreWorkingToday);
                    else
                        _workers.AddNewRange(createListOfWorkers.WorkersWhoAreWorkingTomorrow);
                    break;
                case "Применить повторно":
                    ApplyNewFilter();
                    break;
                case "Сбросить":
                    stackFilter.Clear();
                    ApplyNewFilter();
                    break;
            }
        }

        private void DGWorker_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DGWorker.SelectedItem == null) return;
            int index;
            try
            {
                index = DGWorker.CurrentCell.Column.DisplayIndex;
            }
            catch (NullReferenceException)
            {
                return;
            }
            Worker SelectedWorker = (Worker)DGWorker.SelectedItem;
            if (SelectedWorker.AgentName != "NULL")
            {
                Clipboard.SetText(SelectedWorker.AgentName);
                mainViewModel.StatusOfExecution = SelectedWorker.AgentName + " скопирован в буфер обмена.";
            }
            Filters filter = (Filters)index;
            switch (filter)
            {
                case Filters.ckCentr009:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.Centr009);
                    break;
                case Filters.ckCentr09:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.Centr09);
                    break;
                case Filters.ckSZ009:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.SZ009);
                    break;
                case Filters.ckSZ09:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.SZ09);
                    break;
                case Filters.ckSiberia009:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.Siberia009);
                    break;
                case Filters.ckSiberia09:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.Siberia09);
                    break;
                case Filters.ckUral009:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.Ural009);
                    break;
                case Filters.ckUral09:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.Ural09);
                    break;
                case Filters.ckVolga009:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.Volga009);
                    break;
                case Filters.ckVolga09:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.Volga09);
                    break;
                case Filters.ckSouth009:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.South009);
                    break;
                case Filters.ckSouth09:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.South09);
                    break;
                case Filters.ckDV009:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.DV009);
                    break;
                case Filters.ckDV09:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.DV09);
                    break;
                case Filters.ckTopaz:
                    SelectedWorker.ChangeContentInDirections(DirectionsEnum.Topaz);
                    break;
            }
        }

        private void DispatcherTimer_Tick(object sender, EventArgs e)
        {
            int minutesFile1 = FileOperation.GetLastUpdateFileInMinutes(mainViewModel.SettingsAppView.AgTeam29FileName);
            int minutesFile2 = FileOperation.GetLastUpdateFileInMinutes(mainViewModel.SettingsAppView.AgentSkillFileName);
            LLastUpdateMinute1.Content = minutesFile1.ToString() + " минут назад";
            LLastUpdateMinute2.Content = minutesFile2.ToString() + " минут назад";
        }

        private void CheckBox_Click(object sender, RoutedEventArgs e)
        {
            if (e.Source is CheckBox cb)
            {
                checkedContent = cb;
                if (cb.IsChecked == false)
                {
                    stackFilter.Push(IndexToSkip);
                    ContentOfFilter contentOfFilter = new ContentOfFilter { Text = cb.Content.ToString() };
                    int idx = Worker.OriginalInputFilter[IndexToSkip].IndexOf(contentOfFilter);
                    if (idx != -1) Worker.OriginalInputFilter[IndexToSkip][idx].IsSelected = false;
                }
                else
                {
                    stackFilter.Pop();
                    ContentOfFilter contentOfFilter = new ContentOfFilter { Text = cb.Content.ToString(), IsSelected = false };
                    int idx = Worker.OriginalInputFilter[IndexToSkip].IndexOf(contentOfFilter);
                    if (idx != -1) Worker.OriginalInputFilter[IndexToSkip][idx].IsSelected = true;
                }
            }
            ApplyNewFilter();
        }

        private void ApplyNewFilter()
        {
            //var s1 = Stopwatch.StartNew();
            cvsWrk.View.Refresh();
            Worker.RefillingContentForFilterComplete(IndexToSkip);
            //s1.Stop();
            //Debug.WriteLine("Time elapsed: {0}", s1.Elapsed);
        }

        private void CB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = e.Source as ComboBox;
            if (cmb != null) cmb.Text = null;
        }

        private void CvsWrk_Filter(object sender, FilterEventArgs e)
        {
            Worker _wkr = (Worker)e.Item;
            int count = -1;
            HashSet<int> filterSet = new HashSet<int>(stackFilter);
            foreach(int i in filterSet)
            {
                if (count == 0) break;
                Filters filter = (Filters)i;
                switch (filter)
                {
                    case Filters.ckOnline:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == (_wkr.IsOnline == true ? "Online" : "Offline"));
                        break;
                    case Filters.ckCentr009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Centr009]);
                        break;
                    case Filters.ckCentr09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Centr09]);
                        break;
                    case Filters.ckSZ009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.SZ009]);
                        break;
                    case Filters.ckSZ09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.SZ09]);
                        break;
                    case Filters.ckSiberia009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Siberia009]);
                        break;
                    case Filters.ckSiberia09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Siberia09]);
                        break;
                    case Filters.ckUral009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Ural009]);
                        break;
                    case Filters.ckUral09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Ural09]);
                        break;
                    case Filters.ckVolga009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Volga009]);
                        break;
                    case Filters.ckVolga09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Volga09]);
                        break;
                    case Filters.ckSouth009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.South009]);
                        break;
                    case Filters.ckSouth09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.South09]);
                        break;
                    case Filters.ckDV009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.DV009]);
                        break;
                    case Filters.ckDV09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.DV09]);
                        break;
                    case Filters.ckTopaz:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.Directions[DirectionsEnum.Topaz]);
                        break;
                    case Filters.ckAll09:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.CountAllDirections[1].ToString());
                        break;
                    case Filters.ckAll009:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.CountAllDirections[0].ToString());
                        break;
                    case Filters.ckStartSchedule:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.StartSchedule);
                        break;
                    case Filters.ckEndSchedule:
                        count = Worker.OriginalInputFilter[i].Where(w => w.IsSelected).Count(w => w.Text == _wkr.EndSchedule);
                        break;
                }
            }
            if (count == 0)
            {
                e.Accepted = false;
                return;
            }
            _wkr.RefillingContentForFilter(IndexToSkip);
            e.Accepted = true;
        }

        private void Label_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Label label = e.Source as Label;
            if (label != null)
                if (TBDirectionEdit == null)
                {
                    object RowPos = label.GetValue(Grid.RowProperty);
                    object ColPos = label.GetValue(Grid.ColumnProperty);
                    SaveLabel = label;
                    idxRowChanged = (int)RowPos - 1;
                    idxColumnChanged = (int)ColPos;
                    TBDirectionEdit = new TextBox();
                    TBDirectionEdit.Margin = new Thickness(5, 5, 5, 5);
                    TBDirectionEdit.VerticalContentAlignment = VerticalAlignment.Center;
                    TBDirectionEdit.Name = "TBLabel";
                    TBDirectionEdit.KeyUp += TextBox_KeyUp;
                    TBDirectionEdit.PreviewTextInput += TextValidation;
                    Grid4Label.Children.Add(TBDirectionEdit);
                    Grid4Label.RegisterName(TBDirectionEdit.Name, TBDirectionEdit);
                    TBDirectionEdit.SetValue(Grid.RowProperty, RowPos);
                    TBDirectionEdit.SetValue(Grid.ColumnProperty, ColPos);
                    TBDirectionEdit.Focus();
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
                        Grid4Label.UnregisterName(TBDirectionEdit.Name);
                        Grid4Label.Children.Remove(TBDirectionEdit);
                        TBDirectionEdit = null;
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

using System;
using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace Reskilling_Panel
{
    public partial class MainWindow : Window
    {
        private SettingsStruct CSettings;
        private List<Worker> ListWorker;
        private List<Worker> FilteredListWorker;
        private ExcelDataImport importSchedule;
        private ExcelDataImport importStatistica;
        private ExcelDataImport importAgSkill;
        private ExcelDataImport importAgTeam29;
        private TextBox TBDirectionsCount = null;
        private Label SaveLabel = null;
        private List<ComboBox> listApplyFilter;

        public MainWindow()
        {
            InitializeComponent();
            CSettings.Init();
            MIUpdate.IsEnabled = false;
            listApplyFilter = new List<ComboBox>();
            lefttxtblock.Text = FileOperation.LoadingSettings(CSettings);
            importSchedule = new ExcelDataImport(CSettings.sNameList[0]);
            importStatistica = new ExcelDataImport(CSettings.sNameList[2]);
            importAgSkill = new ExcelDataImport(CSettings.sNameList[5]);
            importAgTeam29 = new ExcelDataImport(CSettings.sNameList[6]);
            righttxtblock.Text = "Сегодня: " + DateTime.Today.ToShortDateString();
            DispatcherTimer dtimer = new DispatcherTimer();
            dtimer.Tick += new EventHandler(dispatcherTimer_Tick);
            dtimer.Interval = new TimeSpan(0, 1, 0);
            dtimer.Start();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (((MenuItem)sender).Header.ToString() == "Настройки")
            {
                SettingsWindow wSettings = new SettingsWindow(CSettings);
                wSettings.ShowDialog();
                if (wSettings.DialogResult == true)
                {
                    CSettings = wSettings.InternalSet;
                    importSchedule.ChangeFile(CSettings.sNameList[0]);
                    importStatistica.ChangeFile(CSettings.sNameList[2]);
                    importAgSkill.ChangeFile(CSettings.sNameList[5]);
                    importAgTeam29.ChangeFile(CSettings.sNameList[6]);
                    lefttxtblock.Text = FileOperation.SaveSettings(CSettings);
                }
            }

            if (((MenuItem)sender).Header.ToString() == "Выход")
                Application.Current.Shutdown();

            if (((MenuItem)sender).Header.ToString() == "О программе")
                MessageBox.Show("Панель рескиллинга для 09/009.\nАвтор: Маторыкин С.А.", "О программе");

            if (((MenuItem)sender).Header.ToString() == "На сегодня")
            {
                EjectData(DateTime.Now.Day);
            }

            if (((MenuItem)sender).Header.ToString() == "На завтра")
            {
                DateTime Tomorrow = DateTime.Now.AddDays(1);
                EjectData(Tomorrow.Day);
            }

            if (((MenuItem)sender).Header.ToString() == "Оба отчета")
            {
                EjectData(0, Constants.AgSkillAndAgTeam29DataEject);
            }

            if (((MenuItem)sender).Header.ToString() == "Отчет Agent Skill Group")
            {
                EjectData(0, Constants.AgSkillDataEject);
            }

            if (((MenuItem)sender).Header.ToString() == "Отчет Agteam29")
            {
                EjectData(0, Constants.AgTeam29DataEject);
            }

            if (((MenuItem)sender).Header.ToString() == "Применить повторно")
            {
                if (listApplyFilter.Count != 0)
                {
                    foreach (ComboBox cb in listApplyFilter)
                        ApplyNewFilter(cb);
                }
            }

            if (((MenuItem)sender).Header.ToString() == "Сбросить")
            {
                if (ListWorker == null) return;
                listApplyFilter.Clear();
                Worker.ClearFilterMask();
                foreach (Worker w in ListWorker)
                    w.ToDirections(true);
                Worker.SortFilterMask();
                FillLabelCountDirections();
                CreateFilters();
                FilteredListWorker = ListWorker;
                DGWorker.ItemsSource = null;
                DGWorker.ItemsSource = FilteredListWorker;
            }
        }

        private void DGWorker_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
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
            switch (index)
            {
                case 0:
                    if (SelectedWorker.AgentName != "NULL")
                    {
                        Clipboard.SetText(SelectedWorker.AgentName);
                        lefttxtblock.Text = SelectedWorker.AgentName + " скопирован в буфер обмена.";
                    }
                    break;
                case 2:
                    SelectedWorker.ChangeContentInDirections(6);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 3:
                    SelectedWorker.ChangeContentInDirections(7);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 4:
                    SelectedWorker.ChangeContentInDirections(8);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 5:
                    SelectedWorker.ChangeContentInDirections(9);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 6:
                    SelectedWorker.ChangeContentInDirections(0);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 7:
                    SelectedWorker.ChangeContentInDirections(1);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 8:
                    SelectedWorker.ChangeContentInDirections(2);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 9:
                    SelectedWorker.ChangeContentInDirections(3);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 10:
                    SelectedWorker.ChangeContentInDirections(4);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 11:
                    SelectedWorker.ChangeContentInDirections(5);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 12:
                    SelectedWorker.ChangeContentInDirections(13);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 13:
                    SelectedWorker.ChangeContentInDirections(14);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 14:
                    SelectedWorker.ChangeContentInDirections(10);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 15:
                    SelectedWorker.ChangeContentInDirections(11);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
                case 16:
                    SelectedWorker.ChangeContentInDirections(12);
                    //DGWorker.Items.Refresh();
                    FillLabelCountDirections();
                    break;
            }
        }

        private void SearchAndAddWorker(DataRow row)
        {
            string name = row[4].ToString();
            name = name.ToLower();
            if (name.StartsWith("вакансия")) return;
            int curday = DateTime.Now.Day;
            int offsetday = 5 + curday;
            try
            {
                string schema = row[offsetday].ToString();
                if (schema.IndexOf(':') != -1)
                    ListWorker.Add(new Worker(row[4].ToString(), row[offsetday].ToString()));
            }
            catch (IndexOutOfRangeException)
            {
                lefttxtblock.Text = $"Ошибка! Нет данных за {DateTime.Today.ToShortDateString()}";
            }
        }

        private void CreateFilters()
        {
            cbOnline.ItemsSource = Worker.FilterMask_Online;
            cbSiberia009.ItemsSource = Worker.FilterMask_009_MRF_Siberia;
            cbSiberia09.ItemsSource = Worker.FilterMask_09_MRF_Siberia;
            cbUral009.ItemsSource = Worker.FilterMask_009_MRF_Ural;
            cbUral09.ItemsSource = Worker.FilterMask_09_MRF_Ural;
            cbVolga009.ItemsSource = Worker.FilterMask_009_MRF_Volga;
            cbVolga09.ItemsSource = Worker.FilterMask_09_MRF_Volga;
            cbCentr009.ItemsSource = Worker.FilterMask_009_MRF_Centr;
            cbCentr09.ItemsSource = Worker.FilterMask_09_MRF_Centr;
            cbSZ009.ItemsSource = Worker.FilterMask_009_MRF_SZ;
            cbSZ09.ItemsSource = Worker.FilterMask_09_MRF_SZ;
            cbDV009.ItemsSource = Worker.FilterMask_009_MRF_DV;
            cbDV09.ItemsSource = Worker.FilterMask_09_MRF_DV;
            cbSouth009.ItemsSource = Worker.FilterMask_009_MRF_South;
            cbSouth09.ItemsSource = Worker.FilterMask_09_MRF_South;
            cbTopaz.ItemsSource = Worker.FilterMask_TOPAZ;
            cbAll009.ItemsSource = Worker.FilterMask_All009;
            cbAll09.ItemsSource = Worker.FilterMask_All09;
            cbStartSchedule.ItemsSource = Worker.FilterMask_StartSchedule;
            cbEndSchedule.ItemsSource = Worker.FilterMask_EndSchedule;
        }

        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            int minutesFile1 = FileOperation.GetLastUpdateFileInMinutes("agteam29.xlsx");
            int minutesFile2 = FileOperation.GetLastUpdateFileInMinutes("agentskill.xlsx");
            righttxtblock.Text = "Файл agteam29.xlsx: " + minutesFile1.ToString() + " минут назад";
            righttxtblock.Text += "\nФайл agentskill.xlsx: " + minutesFile2.ToString() + " минут назад";
        }

        private void CheckBox_Click(object sender, RoutedEventArgs e)
        {
            CheckBox ckb = e.Source as CheckBox;
            if (ckb != null)
                switch (ckb.Name)
                {
                    case "ckOnline":
                        ApplyNewFilter(cbOnline);
                        break;
                    case "ckTopaz":
                        listApplyFilter.Add(cbTopaz);
                        ApplyNewFilter(cbTopaz);
                        break;
                    case "ckSiberia009":
                        listApplyFilter.Add(cbSiberia009);
                        ApplyNewFilter(cbSiberia009);
                        break;
                    case "ckSiberia09":
                        listApplyFilter.Add(cbSiberia09);
                        ApplyNewFilter(cbSiberia09);
                        break;
                    case "ckUral009":
                        listApplyFilter.Add(cbUral009);
                        ApplyNewFilter(cbUral009);
                        break;
                    case "ckUral09":
                        listApplyFilter.Add(cbUral09);
                        ApplyNewFilter(cbUral09);
                        break;
                    case "ckVolga009":
                        listApplyFilter.Add(cbVolga009);
                        ApplyNewFilter(cbVolga009);
                        break;
                    case "ckVolga09":
                        listApplyFilter.Add(cbVolga09);
                        ApplyNewFilter(cbVolga09);
                        break;
                    case "ckCentr009":
                        listApplyFilter.Add(cbCentr009);
                        ApplyNewFilter(cbCentr009);
                        break;
                    case "ckCentr09":
                        listApplyFilter.Add(cbCentr09);
                        ApplyNewFilter(cbCentr09);
                        break;
                    case "ckSZ009":
                        listApplyFilter.Add(cbSZ009);
                        ApplyNewFilter(cbSZ009);
                        break;
                    case "ckSZ09":
                        listApplyFilter.Add(cbSZ09);
                        ApplyNewFilter(cbSZ09);
                        break;
                    case "ckDV009":
                        listApplyFilter.Add(cbDV009);
                        ApplyNewFilter(cbDV009);
                        break;
                    case "ckDV09":
                        listApplyFilter.Add(cbDV09);
                        ApplyNewFilter(cbDV09);
                        break;
                    case "ckSouth009":
                        listApplyFilter.Add(cbSouth009);
                        ApplyNewFilter(cbSouth009);
                        break;
                    case "ckSouth09":
                        listApplyFilter.Add(cbSouth09);
                        ApplyNewFilter(cbSouth09);
                        break;
                    case "ckAll009":
                        listApplyFilter.Add(cbAll009);
                        ApplyNewFilter(cbAll009);
                        break;
                    case "ckAll09":
                        listApplyFilter.Add(cbAll09);
                        ApplyNewFilter(cbAll09);
                        break;
                    case "ckStartSchedule":
                        ApplyNewFilter(cbStartSchedule);
                        break;
                    case "ckEndSchedule":
                        ApplyNewFilter(cbEndSchedule);
                        break;
                }
        }

        private void ApplyNewFilter(ComboBox cbb)
        {
            List<string> selectedItemsCaption = new List<string>();
            List<Worker> wrkTemp = new List<Worker>();
            foreach (Item item in cbb.Items)
                if (item.IsSelected)
                    selectedItemsCaption.Add(item.Text);
            foreach (string s in selectedItemsCaption)
            {
                switch (cbb.Name)
                {
                    case "cbOnline":
                        bool online = false;
                        if (s == "Online") online = true;
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.IsOnline == online));
                        break;
                    case "cbSiberia009":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[0] == s));
                        break;
                    case "cbSiberia09":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[1] == s));
                        break;
                    case "cbUral009":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[2] == s));
                        break;
                    case "cbUral09":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[3] == s));
                        break;
                    case "cbVolga009":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[4] == s));
                        break;
                    case "cbVolga09":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[5] == s));
                        break;
                    case "cbCentr009":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[6] == s));
                        break;
                    case "cbCentr09":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[7] == s));
                        break;
                    case "cbSZ009":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[8] == s));
                        break;
                    case "cbSZ09":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[9] == s));
                        break;
                    case "cbDV009":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[10] == s));
                        break;
                    case "cbDV09":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[11] == s));
                        break;
                    case "cbTopaz":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[12] == s));
                        break;
                    case "cbSouth009":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[13] == s));
                        break;
                    case "cbSouth09":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.Directions[14] == s));
                        break;
                    case "cbAll009":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.CountAllDirections[0] == Convert.ToInt32(s)));
                        break;
                    case "cbAll09":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.CountAllDirections[1] == Convert.ToInt32(s)));
                        break;
                    case "cbStartSchedule":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.StartSchedule == s));
                        break;
                    case "cbEndSchedule":
                        wrkTemp.AddRange(FilteredListWorker.FindAll(x => x.EndSchedule == s));
                        break;
                }
            }
            Worker.ClearFilterMask();
            foreach (Worker w in wrkTemp)
                w.ToDirections(true);
            Worker.SortFilterMask();
            FillLabelCountDirections();
            CreateFilters();
            FilteredListWorker = wrkTemp;
            DGWorker.ItemsSource = null;
            DGWorker.ItemsSource = FilteredListWorker;
        }

        private void CB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = e.Source as ComboBox;
            if (cmb != null) cmb.Text = null;
        }

        private void EjectData(int date, int type_eject = 100)
        {
            if (type_eject == Constants.AllDataEject)
            {
                if (!importSchedule.Connection())
                {
                    lefttxtblock.Text = importSchedule.ErrorMessage;
                    return;
                }
                if (!importSchedule.ImportTable(CSettings.sNameList[1]))
                {
                    lefttxtblock.Text = importSchedule.ErrorMessage;
                    return;
                }
                ListWorker = new List<Worker>();
                foreach (DataRow row in importSchedule.tb.Rows)
                    SearchAndAddWorker(row);

                if (!importStatistica.Connection())
                {
                    lefttxtblock.Text = importStatistica.ErrorMessage;
                    return;
                }
                if (!importStatistica.ImportTable(CSettings.sNameList[3]))
                {
                    lefttxtblock.Text = importStatistica.ErrorMessage;
                    return;
                }
                DataColumnCollection dcc = importStatistica.tb.Columns;
                int idxColName = dcc.IndexOf("ФИО"), idxColLogins = dcc.IndexOf("Login Name");
                foreach (DataRow row in importStatistica.tb.Rows)
                {
                    int idx = ListWorker.FindIndex(x => x.FullName == row[idxColName].ToString());
                    if (idx != -1)
                        ListWorker[idx].AgentName = row[idxColLogins].ToString();
                }

                if (!importStatistica.Connection())
                {
                    lefttxtblock.Text = importStatistica.ErrorMessage;
                    return;
                }
                if (!importStatistica.ImportTable(CSettings.sNameList[4]))
                {
                    lefttxtblock.Text = importStatistica.ErrorMessage;
                    return;
                }
                foreach (DataRow row in importStatistica.tb.Rows)
                {
                    int idx = ListWorker.FindIndex(x => x.FullName == row[1].ToString());
                    if (idx != -1)
                    {
                        for (int i = 3; i < 18; i++)
                            ListWorker[idx].AddTraining(row[i].ToString());
                        ListWorker[idx].ToDirections();
                    }
                }
            }

            if (type_eject == Constants.AllDataEject ||
                type_eject == Constants.AgSkillAndAgTeam29DataEject || type_eject == Constants.AgTeam29DataEject)
            {
                if (!importAgTeam29.Connection())
                {
                    lefttxtblock.Text = importAgTeam29.ErrorMessage;
                    return;
                }
                if (!importAgTeam29.ImportTable())
                {
                    lefttxtblock.Text = importAgTeam29.ErrorMessage;
                    return;
                }
                foreach (DataRow row in importAgTeam29.tb.Rows)
                {
                    int idx = ListWorker.FindIndex(x => x.AgentName == row[2].ToString());
                    if (idx != -1) ListWorker[idx].ToInDirections(row[3].ToString());
                }
            }

            if (type_eject == Constants.AllDataEject ||
                type_eject == Constants.AgSkillAndAgTeam29DataEject || type_eject == Constants.AgSkillDataEject)
            {
                if (!importAgSkill.Connection())
                {
                    lefttxtblock.Text = importAgSkill.ErrorMessage;
                    return;
                }
                if (!importAgSkill.ImportTable())
                {
                    lefttxtblock.Text = importAgSkill.ErrorMessage;
                    return;
                }
                foreach (Worker w in ListWorker)
                    w.IsOnline = false;
                foreach (DataRow row in importAgSkill.tb.Rows)
                {
                    int idx = ListWorker.FindIndex(x => x.AgentName == row[1].ToString());
                    if (idx != -1)
                    {
                        ListWorker[idx].IsOnline = true;
                        ListWorker[idx].ClearInDirections();
                    }
                }
                foreach (DataRow row in importAgSkill.tb.Rows)
                {
                    int idx = ListWorker.FindIndex(x => x.AgentName == row[1].ToString());
                    if (idx != -1) ListWorker[idx].ToInDirections(row[0].ToString());
                }
            }

            foreach (Worker w in ListWorker)
                w.ToDirections(true);
            Worker.SortFilterMask();
            FillLabelCountDirections();
            listApplyFilter.Clear();
            FilteredListWorker = ListWorker;
            DGWorker.ItemsSource = FilteredListWorker;
            CreateFilters();
            MIUpdate.IsEnabled = true;
        }

        private void Label_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            Label label = e.Source as Label;
            if (label != null)
                if (TBDirectionsCount == null)
                {
                    object RowPos = label.GetValue(Grid.RowProperty);
                    object ColPos = label.GetValue(Grid.ColumnProperty);
                    SaveLabel = label;
                    TBDirectionsCount = new TextBox();
                    TBDirectionsCount.Margin = new Thickness(0, 5, 0, 10);
                    TBDirectionsCount.VerticalContentAlignment = VerticalAlignment.Center;
                    TBDirectionsCount.Name = "TBLabel";
                    TBDirectionsCount.KeyUp += TextBox_KeyUp;
                    TBDirectionsCount.PreviewTextInput += TextValidation;
                    Grid4Label.Children.Add(TBDirectionsCount);
                    Grid4Label.RegisterName(TBDirectionsCount.Name, TBDirectionsCount);
                    TBDirectionsCount.SetValue(Grid.RowProperty, RowPos);
                    TBDirectionsCount.SetValue(Grid.ColumnProperty, ColPos);
                    TBDirectionsCount.Focus();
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
                        if (txtBox.Text == "") SaveLabel.Content = "0";
                        else SaveLabel.Content = txtBox.Text;
                        Grid4Label.UnregisterName(TBDirectionsCount.Name);
                        Grid4Label.Children.Remove(TBDirectionsCount);
                        TBDirectionsCount = null;
                        if(SaveLabel.Name == "LSiberia09")
                        {
                            dcount = Convert.ToDouble(LSiberia09.Content) * 0.3;
                            d = Convert.ToInt32(dcount);
                            LUral09.Content = d.ToString();
                            LVolga09.Content = d.ToString();
                            dcount = Convert.ToDouble(LSiberia09.Content) * 0.55;
                            d = Convert.ToInt32(dcount);
                            LSouth09.Content = d.ToString();
                        }
                        SaveLabel = null;
                    }
                }
            }
        }

        private void TextValidation(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !new Regex("^[0-9]").IsMatch(e.Text);
        }

        private void FillLabelCountDirections()
        {
            LC009Centr.Content = Worker.CountInDirections[6].ToString();
            LC09Centr.Content = Worker.CountInDirections[7].ToString();
            LC009SZ.Content = Worker.CountInDirections[8].ToString();
            LC09SZ.Content = Worker.CountInDirections[9].ToString();
            LC009Siberia.Content = Worker.CountInDirections[0].ToString();
            LC09Siberia.Content = Worker.CountInDirections[1].ToString();
            LC009Ural.Content = Worker.CountInDirections[2].ToString();
            LC09Ural.Content = Worker.CountInDirections[3].ToString();
            LC009Volga.Content = Worker.CountInDirections[4].ToString();
            LC09Volga.Content = Worker.CountInDirections[5].ToString();
            LC009South.Content = Worker.CountInDirections[13].ToString();
            LC09South.Content = Worker.CountInDirections[14].ToString();
            LC009DV.Content = Worker.CountInDirections[10].ToString();
            LC09DV.Content = Worker.CountInDirections[11].ToString();
        }
    }
}

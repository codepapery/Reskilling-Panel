using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Reskilling_Panel
{
    class CreateListOfWorkers
    {
        public delegate void ImportDataStateHandler(object sender, ImportDataEventArgs e);
        public event ImportDataStateHandler ImportDataError;
        public event ImportDataStateHandler ImportDataComplete;

        public List<Worker> WorkersWhoAreWorkingToday { get; protected set; }
        public List<Worker> WorkersWhoAreWorkingTomorrow { get; protected set; }

        private ExcelDataImport dataImport;
        private Dictionary<string, List<string>> dLoginFullName;

        public CreateListOfWorkers()
        {
            dataImport = new ExcelDataImport();
            WorkersWhoAreWorkingToday = new List<Worker>();
            WorkersWhoAreWorkingTomorrow = new List<Worker>();
            dLoginFullName = new Dictionary<string, List<string>>();
        }

        public void DataImport(Dictionary<string, List<string>> SourceForImportData)
        {
            WorkersWhoAreWorkingToday.Clear();
            WorkersWhoAreWorkingTomorrow.Clear();
            dLoginFullName.Clear();
            if (!dataImport.ImportDataTables(SourceForImportData))
                ImportDataError?.Invoke(this, new ImportDataEventArgs(dataImport.ErrorMessage));
            else
            {
                //Формируем список Логин - ФИО + данные по обучению и проверяем его на дубликаты
                foreach (DataRow row in dataImport.dicDataTable[1][1].Rows)
                {
                    string _login = row[2].ToString();
                    if (!_login.StartsWith("09")) continue;
                    string _fullName = row[1].ToString();
                    if (dLoginFullName.ContainsKey(_login))
                    {
                        if (dLoginFullName[_login].IndexOf(_fullName) != -1)
                        {
                            Clipboard.SetText(_fullName);
                            ImportDataError?.Invoke(this, new ImportDataEventArgs($"Ошибка! Найдены дубликаты: {_login} и {_fullName}(скопирован в буфер обмена) " + "в {mainViewModel.settingsAppView.ST_LeaningList}."));
                            return;
                        }
                        else
                        {
                            dLoginFullName[_login].Add(_fullName);
                            dLoginFullName[_login].Add("Training");
                            for (int i = 3; i < 18; i++)
                                dLoginFullName[_login].Add(row[i].ToString());
                        }
                    }
                    else
                    {
                        dLoginFullName[_login] = new List<string>
                    {
                        _fullName,
                        "Training"
                    };
                        for (int i = 3; i < 18; i++)
                            dLoginFullName[_login].Add(row[i].ToString());
                    }
                }
                if (CreateListOfWorkersForToday() && CreateListOfWorkersForTomorrow())
                    ImportDataComplete?.Invoke(this, new ImportDataEventArgs("Import data successful."));
            }
        }

        private bool CreateListOfWorkersForToday()
        {
            //Отмечаем тех кто онлайн и отмечаем подключенные направления
            foreach (DataRow row in dataImport.dicDataTable[2][0].Rows) // 2 - AgentSkillFileName
            {
                string _login = row[1].ToString();
                if (_login == "EnterpriseName" || _login == "") continue;
                int idx = WorkersWhoAreWorkingToday.FindIndex(x => x.AgentName == _login);
                if (idx != -1) WorkersWhoAreWorkingToday[idx].ToInDirections(row[0].ToString());
                else
                {
                    List<string> _workerInfo = null;
                    if (dLoginFullName.ContainsKey(_login)) _workerInfo = dLoginFullName[_login];
                    WorkersWhoAreWorkingToday.Add(new Worker(_login, _workerInfo, true));
                    idx = WorkersWhoAreWorkingToday.Count - 1;
                    WorkersWhoAreWorkingToday[idx].ToInDirections(row[0].ToString());
                }
            }
            //Заполняем время смены согласно графику и добавляем тех, кто еще будет работать сегодня
            foreach (DataRow row in dataImport.dicDataTable[0][0].Rows)  // 0 - ScheduleFileName
            {
                int offsetday = 5 + DateTime.Now.Day;
                string _fullName = row[4].ToString().TrimEnd('.');
                string schema = row[offsetday].ToString();
                if (_fullName.ToLower().StartsWith("вакансия")) continue;
                if (schema.IndexOf(':') == -1) continue;
                else
                {
                    int idx = WorkersWhoAreWorkingToday.FindIndex(x => x.FullName == _fullName); //Есть такой сотрудник в онлайне?
                    //Если нет, то добавляем
                    if (idx == -1)
                    {
                        string _login = dLoginFullName.FirstOrDefault(x => x.Value.Contains(_fullName)).Key;
                        List<string> _workerInfo = new List<string>
                        {
                            _fullName
                        };
                        if (_login == null) _login = "NULL";
                        else _workerInfo = dLoginFullName[_login];
                        WorkersWhoAreWorkingToday.Add(new Worker(_login, _workerInfo));
                        idx = WorkersWhoAreWorkingToday.Count - 1;
                    }
                    int offset = schema.IndexOf('-');
                    if (!TimeSpan.TryParse(schema.Substring(0, offset), out TimeSpan timeSpan))
                    {
                        ImportDataError?.Invoke(this, new ImportDataEventArgs($"Ошибка! Некорректная дата для {_fullName}." +" Файл: {mainViewModel.settingsAppView.ScheduleFileName}, лист: " +
                            "{mainViewModel.settingsAppView.ScheduleNameContentList} за {SelectedDate.ToShortDateString()}"));
                        return false;
                    }
                    WorkersWhoAreWorkingToday[idx].StartSchedule = timeSpan.ToString(@"hh\:mm");
                    string end = schema.Substring(offset + 1).TrimEnd(',', '.');
                    if (end == "24:00") WorkersWhoAreWorkingToday[idx].EndSchedule = end;
                    else
                    {
                        if (!TimeSpan.TryParse(end, out timeSpan))
                        {
                            ImportDataError?.Invoke(this, new ImportDataEventArgs($"Ошибка! Некорректная дата для {_fullName}." + " Файл: {mainViewModel.settingsAppView.ScheduleFileName}, лист: " +
                                "{mainViewModel.settingsAppView.ScheduleNameContentList} за {SelectedDate.ToShortDateString()}"));
                            return false;
                        }
                        WorkersWhoAreWorkingToday[idx].EndSchedule = timeSpan.ToString(@"hh\:mm");
                    }
                }
            }

            //Добавляем подключенные направления для тех кто работает сегодня, но не онлайн
            foreach (DataRow row in dataImport.dicDataTable[3][0].Rows) // 3 - AgTeam29FileName
            {
                if (!row[2].ToString().StartsWith("09")) continue;
                int idx = WorkersWhoAreWorkingToday.FindIndex(x => x.AgentName == row[2].ToString());
                if (idx != -1)
                {
                    if (WorkersWhoAreWorkingToday[idx].IsOnline) continue;
                    WorkersWhoAreWorkingToday[idx].ToInDirections(row[3].ToString());
                }
            }
            return true;
        }

        private bool CreateListOfWorkersForTomorrow()
        {
            //Заполняем время смены согласно графику и добавляем тех, кто еще будет работать сегодня
            foreach (DataRow row in dataImport.dicDataTable[0][0].Rows)  // 0 - ScheduleFileName
            {
                int offsetday = 5 + DateTime.Now.AddDays(1).Day;
                string _fullName = row[4].ToString().TrimEnd('.');
                string schema = row[offsetday].ToString();
                if (_fullName.ToLower().StartsWith("вакансия")) continue;
                if (schema.IndexOf(':') == -1) continue;
                else
                {
                    int idx = WorkersWhoAreWorkingTomorrow.FindIndex(x => x.FullName == _fullName); //Есть такой сотрудник?
                    //Если нет, то добавляем
                    if (idx == -1)
                    {
                        string _login = dLoginFullName.FirstOrDefault(x => x.Value.Contains(_fullName)).Key;
                        List<string> _workerInfo = new List<string>
                        {
                            _fullName
                        };
                        if (_login == null) _login = "NULL";
                        else _workerInfo = dLoginFullName[_login];
                        WorkersWhoAreWorkingTomorrow.Add(new Worker(_login, _workerInfo));
                        idx = WorkersWhoAreWorkingTomorrow.Count - 1;
                        int offset = schema.IndexOf('-');
                        if (!TimeSpan.TryParse(schema.Substring(0, offset), out TimeSpan timeSpan))
                        {
                            ImportDataError?.Invoke(this, new ImportDataEventArgs($"Ошибка! Некорректная дата для {_fullName}." + " Файл: {mainViewModel.settingsAppView.ScheduleFileName}, лист: " +
                                "{mainViewModel.settingsAppView.ScheduleNameContentList} за {SelectedDate.ToShortDateString()}"));
                            return false;
                        }
                        WorkersWhoAreWorkingTomorrow[idx].StartSchedule = timeSpan.ToString(@"hh\:mm");
                        string end = schema.Substring(offset + 1).TrimEnd(',', '.');
                        if (end == "24:00") WorkersWhoAreWorkingTomorrow[idx].EndSchedule = end;
                        else
                        {
                            if (!TimeSpan.TryParse(end, out timeSpan))
                            {
                                ImportDataError?.Invoke(this, new ImportDataEventArgs($"Ошибка! Некорректная дата для {_fullName}." + " Файл: {mainViewModel.settingsAppView.ScheduleFileName}, лист: " +
                                    "{mainViewModel.settingsAppView.ScheduleNameContentList} за {SelectedDate.ToShortDateString()}"));
                                return false;
                            }
                            WorkersWhoAreWorkingTomorrow[idx].EndSchedule = timeSpan.ToString(@"hh\:mm");
                        }
                    }
                }
            }
            //Отмечаем тех кто онлайн и отмечаем подключенные направления
            foreach (DataRow row in dataImport.dicDataTable[2][0].Rows) // 2 - AgentSkillFileName
            {
                if (row[1].ToString() == "EnterpriseName" || row[1].ToString() == "") continue;
                int idx = WorkersWhoAreWorkingTomorrow.FindIndex(x => x.AgentName == row[1].ToString());
                if (idx != -1)
                {
                    WorkersWhoAreWorkingTomorrow[idx].IsOnline = true;
                    WorkersWhoAreWorkingTomorrow[idx].ToInDirections(row[0].ToString());
                }
            }
            //Формируем список: Логин - Направления
            foreach (DataRow row in dataImport.dicDataTable[3][0].Rows) // 3 - AgTeam29FileName
            {
                if (!row[2].ToString().StartsWith("09")) continue;
                int idx = WorkersWhoAreWorkingTomorrow.FindIndex(x => x.AgentName == row[2].ToString());
                if (idx != -1)
                {
                    if (WorkersWhoAreWorkingTomorrow[idx].IsOnline) continue;
                    WorkersWhoAreWorkingTomorrow[idx].ToInDirections(row[3].ToString());
                }
            }
            return true;
        }
    }
}

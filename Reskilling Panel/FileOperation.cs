using System;
using System.IO;

namespace Reskilling_Panel
{
    public static class FileOperation
    {
        public static string LoadingSettings(SettingsStruct set)
        {
            try
            {
                StreamReader rdSettings = new StreamReader(@"Reskilling.INI", System.Text.Encoding.Default);
                set.sNameList.Clear();
                while (!rdSettings.EndOfStream)
                {
                    set.sNameList.Add(rdSettings.ReadLine());
                }
                rdSettings.Close();
                if (set.sNameList.Count == 12)
                {
                    return "";
                }
                else
                {
                    set = new SettingsStruct();
                    set.Init();
                    StreamWriter wrSettings = new StreamWriter(@"Reskilling.INI", false, System.Text.Encoding.Default);
                    foreach (string str in set.sNameList)
                        wrSettings.WriteLine(str);
                    wrSettings.Close();
                    return "Создан новый файл: Reskilling.INI";
                }
            }
            catch (FileNotFoundException)
            {
                set = new SettingsStruct();
                set.Init();
                StreamWriter wrSettings = new StreamWriter(@"Reskilling.INI", false, System.Text.Encoding.Default);
                foreach (string str in set.sNameList)
                    wrSettings.WriteLine(str);
                wrSettings.Close();
                return "Создан новый файл: Reskilling.INI";
            }
        }

        public static string SaveSettings(SettingsStruct set)
        {
            StreamWriter wrSettings = new StreamWriter(@"Reskilling.INI", false, System.Text.Encoding.Default);
            foreach (string str in set.sNameList)
                wrSettings.WriteLine(str);
            wrSettings.Close();
            return "Настройки сохранены в файл: Reskilling.INI";
        }

        public static int GetLastUpdateFileInMinutes(string filename)
        {
            DateTime creation = File.GetCreationTime(filename);
            DateTime current = DateTime.Now;
            TimeSpan lastupdate = current - creation;
            return (int)lastupdate.TotalMinutes;
        }
    }
}

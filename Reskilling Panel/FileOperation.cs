using Microsoft.WindowsAPICodePack.Shell;
using Microsoft.WindowsAPICodePack.Shell.PropertySystem;
using System;
using System.IO;
using System.Xml.Serialization;

namespace Reskilling_Panel
{
    public static class FileOperation
    {
        public static SettingsAppView LoadingSetFile()
        {
            XmlSerializer formatter = new XmlSerializer(typeof(SettingsAppView));
            SettingsAppView set;
            try
            {
                using (FileStream fs = new FileStream("Reskilling.xml", FileMode.OpenOrCreate))
                {
                    set = (SettingsAppView)formatter.Deserialize(fs);
                }
                return set;
            }
            catch (InvalidOperationException)
            {
                set = new SettingsAppView(true);
                SaveSetFile(set);
                return set;
            }

        }

        public static string SaveSetFile(SettingsAppView set)
        {
            XmlSerializer formatter = new XmlSerializer(typeof(SettingsAppView));
            using (FileStream fs = new FileStream("Reskilling.xml", FileMode.Create))
            {
                formatter.Serialize(fs, set);
            }
            return "Настройки сохранены в файл: Reskilling.xml";
        }

        public static int GetLastUpdateFileInMinutes(string filename)
        {
            /*DateTime creation = File.GetLastWriteTime(filename);
            DateTime current = DateTime.Now;
            TimeSpan lastupdate = current - creation;
            return (int)lastupdate.TotalMinutes;*/
            string fullPath = Path.GetFullPath(filename);
            string dateSavedValue = "";
            try
            {
                using (ShellObject shellObject = ShellObject.FromParsingName(@fullPath))
                {
                    IShellProperty p = shellObject.Properties.GetProperty("System.Document.DateSaved");
                    if (p != null && p.ValueAsObject != null)
                    {
                        dateSavedValue = p.ValueAsObject.ToString();
                    }
                }
            }
            catch (ShellException)
            {
                return -1;
            }
            DateTime lastSave = DateTime.Parse(dateSavedValue);
            DateTime current = DateTime.Now;
            TimeSpan lastUpdate = current - lastSave;
            return (int)lastUpdate.TotalMinutes;
        }
    }
}

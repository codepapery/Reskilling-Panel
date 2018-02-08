using Microsoft.WindowsAPICodePack.Shell;
using Microsoft.WindowsAPICodePack.Shell.PropertySystem;
using System;
using System.IO;
using System.Xml.Serialization;

namespace Reskilling_Panel
{
    public static class FileOperation
    {
        public static bool LoadingSetFile(ref MainViewModel set)
        {
            XmlSerializer formatter = new XmlSerializer(typeof(MainViewModel));
            try
            {
                using (FileStream fs = new FileStream("Reskilling.xml", FileMode.OpenOrCreate))
                {
                    set = (MainViewModel)formatter.Deserialize(fs);
                }
                return true;
            }
            catch (InvalidOperationException)
            {
                return false;
            }

        }

        public static string SaveSetFile(MainViewModel set)
        {
            XmlSerializer formatter = new XmlSerializer(typeof(MainViewModel));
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
            using (ShellObject shellObject = ShellObject.FromParsingName(@fullPath))
            {
                IShellProperty p = shellObject.Properties.GetProperty("System.Document.DateSaved");
                if (p != null && p.ValueAsObject != null)
                {
                    dateSavedValue = p.ValueAsObject.ToString();
                }
            }
            DateTime lastSave = DateTime.Parse(dateSavedValue);
            DateTime current = DateTime.Now;
            TimeSpan lastUpdate = current - lastSave;
            return (int)lastUpdate.TotalMinutes;
        }
    }
}

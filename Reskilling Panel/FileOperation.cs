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
            DateTime creation = File.GetLastWriteTime(filename);
            DateTime current = DateTime.Now;
            TimeSpan lastupdate = current - creation;
            return (int)lastupdate.TotalMinutes;
        }
    }
}

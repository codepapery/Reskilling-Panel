using System.Collections.Generic;

namespace Reskilling_Panel
{
    public struct SettingsStruct
    {
        public List<string> sNameList;

        public void Init()
        {
            if (sNameList == null)
            {
                string[] sDefault = { "График.xlsx", "График$", "Оффлайн", "logins.xlsx", "Списки$",
                "Тип 1", "Тип 2", "Тип 3", "Тип 4", "Тип 5", "Тип 6", "Тип 7" };
                sNameList = new List<string>();
                sNameList.AddRange(sDefault);
            }
        }

        public List<string> ToFile()
        {
            return sNameList;
        }

        public void FromFile(List<string> data)
        {
            sNameList = data;
        }
    }
}

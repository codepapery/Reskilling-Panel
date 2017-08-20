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
                string[] sDefault = { "График 09 Август Рабочий.xlsx", "График$", "Статистика дня_Август.xlsx",
                    "Списки$", "Обучение$", "agentskill.xlsx", "agteam29.xlsx" };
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

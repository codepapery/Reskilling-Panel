using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;

namespace Reskilling_Panel
{
    public static class ExcelDataImport
    {
        private static DataSet ds;
        private static OleDbConnection cn;
        private static DataTable tb;
        public static string ErrorMessage;
        public static Dictionary<int, List<DataTable>> dicDataTable = new Dictionary<int, List<DataTable>>();

        public static void ImportDataTables(Dictionary<string, List<string>> dictionary)
        {
            ICollection<string> keys_fn = dictionary.Keys;
            int count = 0;
            foreach (string fn in keys_fn)
            {
                string ConnectionString;
                if (fn.EndsWith("xls"))
                    ConnectionString = String.Format($"Provider=Microsoft.Jet.OLEDB.4.0; Data Source={fn}; Extended Properties=Excel 8.0;");
                else ConnectionString = String.Format($"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={fn};Extended Properties=\"Excel 12.0;HDR=YES;\"");
                cn = new OleDbConnection(ConnectionString);
                cn.Open();
                foreach (string ns in dictionary[fn])
                {
                    DataSet ds = new DataSet();
                    string NameSheet = ns;
                    if(NameSheet == "")
                    {
                        DataTable sheets = GetSchemaTable(ConnectionString);
                        NameSheet = sheets.Rows[0].ItemArray[2].ToString();
                    }
                    string query = "SELECT * FROM [" + NameSheet + "]";
                    OleDbDataAdapter data = new OleDbDataAdapter(query, cn);
                    data.Fill(ds);
                    tb = ds.Tables[0];
                    if (dicDataTable.ContainsKey(count))
                        dicDataTable[count].Add(tb);
                    else
                    {
                        dicDataTable[count] = new List<DataTable>
                        {
                            tb
                        };
                    }
                }
                count++;
                cn.Close();
            }
        }

        static DataTable GetSchemaTable(string connectionString)
        {
                DataTable schemaTable = cn.GetOleDbSchemaTable(
                    OleDbSchemaGuid.Tables,
                    new object[] { null, null, null, "TABLE" });
                return schemaTable;
        }

        public static bool Connection(Dictionary<string, List<string>> dictionary)
        {
            // Строка подключения
            string ConnectionString;
            ICollection<string> keys_fn = dictionary.Keys;
            int count = 0;
            foreach(string fn in keys_fn)
            {
                if (fn.EndsWith("xls"))
                    ConnectionString = String.Format($"Provider=Microsoft.Jet.OLEDB.4.0; Data Source={fn}; Extended Properties=Excel 8.0;");
                else ConnectionString = String.Format($"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={fn};Extended Properties=\"Excel 12.0;HDR=YES;\"");
                // Открываем соединение
                ds = new DataSet("EXCEL");
                cn = new OleDbConnection(ConnectionString);
                try
                {
                    cn.Open();
                }
                catch (OleDbException e)
                {
                    ErrorMessage = "";
                    for (int i = 0; i < e.Errors.Count; i++)
                    {
                        ErrorMessage += "Message: " + e.Errors[i].Message +
                                         " Source: " + e.Errors[i].Source +
                                         " SQLState: " + e.Errors[i].SQLState;
                    }
                    return false;
                }
                catch (InvalidOperationException)
                {
                    ErrorMessage = "Ошибка! Поставщик \"Microsoft.ACE.OLEDB.12.0\" не зарегистрирован на локальном компьютере.";
                    return false;
                }
           
                if (!ImportTable(count, fn, dictionary[fn])) return false;
                count++;
            }
            return true;
        }

        private static bool ImportTable(int CountFN, string FileName, List<string> NameSheets)
        {
            foreach(string ns in NameSheets)
            {
                string NameSheet = ns;
                if (NameSheet == "")
                {
                    // Получаем спискок листов в файле
                    DataTable schemaTable =
                        cn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables,
                                new object[] { null, null, null, "TABLE" });
                    NameSheet = schemaTable.Rows[0].ItemArray[2].ToString();
                }
                // Выбираем все данные с листа
                string select = $"SELECT * FROM [{NameSheet}]";   //$"SELECT * FROM [{NameSheet}A5:AE7]"
                OleDbDataAdapter ad = new OleDbDataAdapter(select, cn);
                try
                {
                    ad.Fill(ds);
                }
                catch (OleDbException)
                {
                    ErrorMessage = $"Ошибка! Проверьте имя файла {FileName} и название листа {NameSheet}.";
                    return false;
                }
                tb = ds.Tables[0];
                if (dicDataTable.ContainsKey(CountFN))
                    dicDataTable[CountFN].Add(tb);
                else
                {
                    dicDataTable[CountFN] = new List<DataTable>
                    {
                        tb
                    };
                }
            }
            cn.Close();
            return true;
        }
    }
}

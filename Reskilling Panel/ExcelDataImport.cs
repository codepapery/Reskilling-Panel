using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Runtime.ExceptionServices;

namespace Reskilling_Panel
{
    public static class ExcelDataImport
    {
        private static OleDbConnection cn;
        private static DataTable tb;
        public static string ErrorMessage;
        public static Dictionary<int, List<DataTable>> dicDataTable = new Dictionary<int, List<DataTable>>();

        [HandleProcessCorruptedStateExceptions]
        public static bool ImportDataTables(Dictionary<string, List<string>> dictionary)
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
                    cn.Close();
                    return false;
                }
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
                    try
                    {
                        data.Fill(ds);
                    }
                    catch (OleDbException)
                    {
                        ErrorMessage = $"Ошибка! Проверьте имя файла {fn} и название листа {NameSheet}.";
                        cn.Close();
                        return false;
                    }
                    catch (AccessViolationException)
                    {
                        ErrorMessage = $"Ошибка! Необходимо закрыть файл {fn} перед использованием программы. Перезапустите программу.";
                        cn.Close();
                        return false;
                    }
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
            return true;
        }

        private static DataTable GetSchemaTable(string connectionString)
        {
            DataTable schemaTable = cn.GetOleDbSchemaTable(
                OleDbSchemaGuid.Tables,
                new object[] { null, null, null, "TABLE" });
            return schemaTable;
        }
    }
}

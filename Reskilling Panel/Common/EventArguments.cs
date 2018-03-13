namespace Reskilling_Panel
{
    public class ImportDataEventArgs
    {
        public string Message { get; }

        public ImportDataEventArgs(string mes)
        {
            Message = mes;
        }
    }
}


namespace Perro
{
    internal class XLWorkbook : IDisposable
    {
        public object Worksheets { get; internal set; }

        internal object AddWorksheet(string v)
        {
            throw new NotImplementedException();
        }

        internal void SaveAs(string ruta)
        {
            throw new NotImplementedException();
        }
    }
}
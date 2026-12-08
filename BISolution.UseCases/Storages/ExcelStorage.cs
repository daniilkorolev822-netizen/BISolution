using BISolution.UseCases.Common;
using BISolution.Domain.Attributes;
using BISolution.Domain.Common;
using ExcelDataReader;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using BISolution.Infrastructure;
using System.Threading.Tasks;

namespace BISolution.UseCases.Storages
{
    public class ExcelStorage<T> where T: IEntity, new()
    {
        private string ExcelFile { get; set; }

        public ExcelStorage(string path)
        {
            ExcelFile = path;
        }

        public List<T> Get()
        {
            Logger.Write($"Получение данных из файла Excel {Path.GetFileNameWithoutExtension(ExcelFile)}: ");
            var firstRow = typeof(T).GetCustomAttribute<RowRangeAttribute>()?.FirstRow ?? 1;

            var skipRows = typeof(T).GetCustomAttribute<RowRangeAttribute>()?.SkipRows ?? 0;
            
            var list = new List<List<string>>();

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            using (var stream = File.Open(ExcelFile, FileMode.Open, FileAccess.Read))
            {
                using var reader = ExcelReaderFactory.CreateReader(stream, new ExcelReaderConfiguration() { FallbackEncoding = Encoding.GetEncoding(1251) });

                while (reader.Read())
                {
                    var columns = new List<string>();
                    for(int c = 0; c < reader.FieldCount; c++)
                    {
                        var value = reader.GetValue(c);
                        columns.Add(value?.ToString());
                    }
                    list.Add(columns);
                }
            }
            int st = firstRow - 1;
            int count = list.Count - firstRow - skipRows + 1;
            count = count < 0 ? 0 : count;
            var result = EntityMapper<T>.FromExcelRows(list.GetRange(st, count));

            Logger.WriteLine(result.Count.ToString());
            return result;
        }
    }
}

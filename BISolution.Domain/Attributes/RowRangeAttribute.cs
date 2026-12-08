using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISolution.Domain.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public class RowRangeAttribute : Attribute
    {
        private int _firstRow;
        private int _skipRows;
        /// <summary>
        /// Initializes a new instance of <see cref="ColumnValueAttribute"/> with the specified column name.
        /// </summary>
        /// <param firstRow="firstRow">Номер первой строки для чтения excel</param>
        /// <param skipRows="skipRows">Количество строк с конца для пропуска чтения</param>
        public RowRangeAttribute(int firstRow, int skipRows)
        {
            CheckLessOne(firstRow, nameof(firstRow));
            CheckNegative(skipRows, nameof(skipRows));
            _firstRow = firstRow;
            _skipRows = skipRows;
        }
        /// <summary>
        /// Номер первой строки для чтения excel
        /// </summary>
        public int FirstRow
        {
            get => _firstRow;
            set
            {
                CheckLessOne(value, nameof(value));
                _firstRow = value;
            }
        }

        /// <summary>
        /// Количество строк с конца для пропуска чтения 
        /// </summary>
        public int SkipRows
        {
            get => _skipRows;
            set
            {
                CheckNegative(value, nameof(value));
                _skipRows = value;
            }
        }

        private static void CheckNegative(int value, string paramName)
        {
            if (value<0) throw new ArgumentException(paramName);
        }
        private static void CheckLessOne(int value, string paramName)
        {
            if (value < 1) throw new ArgumentException(paramName);
        }
    }

}

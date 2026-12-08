using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BISolution.Domain.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class ColumnValueAttribute : Attribute
    {
        private int _number;

        /// <summary>
        /// Initializes a new instance of <see cref="ColumnValueAttribute"/> with the specified column name.
        /// </summary>
        /// <param number="number">The number of the column.</param>
        public ColumnValueAttribute(int number)
        {
            CheckNumberNegative(number, nameof(number));
            Number = number;
        }

        /// <summary>
        /// The number of the column.
        /// </summary>
        public int Number
        {
            get => _number;
            set
            {
                CheckNumberNegative(value, nameof(value));
                _number = value;
            }
        }

        private static void CheckNumberNegative(int number, string paramName)
        {
            if (number<0) throw new ArgumentException(paramName);
        }
    }

}

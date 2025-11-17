using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public class Calculator
    {
        private readonly float _num1;
        private readonly float _num2;

        public Calculator(float num1, float num2)
        {
            _num1 = num1;
            _num2 = num2;
        }

        public float Sum() => _num1 + _num2;

        public float Difference() => _num1 - _num2;

        public float Product() => _num1 * _num2;

        public float Quotient()
        {
            if (_num2 == 0)
                throw new DivideByZeroException("Делить на ноль нельзя!");
            return _num1 / _num2;
        }
    }
}

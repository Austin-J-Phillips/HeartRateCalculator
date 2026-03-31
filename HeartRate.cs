using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeartRateCalculator
{
    internal class HeartRate
    {
        private int _birthYear;
        public int BirthYear
        {
            get { return _birthYear; }
            set { _birthYear = value; }
        }

        // Constructor
        public HeartRate(int birthYear)
        {
            _birthYear = birthYear;
        }

        // Following methods on calculations to be returned to Main
        public int GetAge()
        {
            int currentYear = DateTime.Now.Year;
            return currentYear - _birthYear;
        }

        public int GetMaxHeartRate()
        {
            return 220 - GetAge();
        }

        public double GetMinTargetHeartRate()
        {
            return 0.5 * GetMaxHeartRate();
        }

        public double GetMaxTargetHeartRate()
        {
            return 0.85 * GetMaxHeartRate();
        }
    }
}

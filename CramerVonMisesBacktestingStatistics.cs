using System;
using System.ComponentModel;

using SunGard.Adaptiv.Analytics.Framework;

namespace SunGard.Adaptiv.Analytics.Models
{
    /// <summary>
    /// Implements a BacktestingStatisticsTest based on the Cramér–von Mises goodness of fit test with wight function w(x) = 1.
    /// It measures the distance between an empirical distribution and the expected uniform distribution expected in the 
    /// backtesting framework.
    /// </summary>
    [DisplayName("Cramér–von Mises")]
    public class CramerVonMisesBacktestingStatistics : BacktestingStatistic
    {
        /// <summary>
        /// Calculate goodness of fit against a uniform distribution.
        /// </summary>
        public override double CalculateD(double[] f)
        {
            int length = f.Length;
            double twoLength = 2.0 * length;

            var sortedF = new double[length];
            Array.Copy(f, sortedF, length);

            // Sorted in ascending order.
            Array.Sort(sortedF);
            double sum = 0.0;

            for (int index = 0; index < length; ++index)
            {
                var expression = ((2.0 * index + 1.0) / twoLength - sortedF[index]);
                sum += expression * expression;
            }

            return (1.0 / (6.0 * twoLength)) + sum;
        }
    }
}

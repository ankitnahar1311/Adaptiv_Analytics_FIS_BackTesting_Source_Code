using System;
using System.ComponentModel;

using SunGard.Adaptiv.Analytics.Framework;

namespace SunGard.Adaptiv.Analytics.Models
{
    /// <summary>
    /// Implements a BacktestingStatisticsTest based on the Anderson-Darling goodness of fit test which places 
    /// more weight on observations in the tails of the distribution. It measures the distance between an empirical 
    /// distribution and the expected uniform distribution expected in the backtesting framework.
    /// </summary>
    [DisplayName("Anderson-Darling")]
    public class AndersonDarlingBacktestingStatistics : BacktestingStatistic
    {
        /// <summary>
        /// Calculate goodness of fit against a uniform distribution.
        /// </summary>
        public override double CalculateD(double[] f)
        {
            int length = f.Length;

            var sortedF = new double[length];
            Array.Copy(f, sortedF, length);

            // Sorted in ascending order.
            Array.Sort(sortedF);
            double sum = 0.0;

            for (int index = 0; index < length; ++index)
            {
                // TODO: Get rid of these caps and floors when percentile calculation is fixed and doesn't generate 0 or 1.
                sortedF[index] = sortedF[index] == 0.0 ? 1.0 / (length + 1.0) : sortedF[index];
                sortedF[index] = sortedF[index] == 1.0 ? 1 - 1.0 / (length + 1.0) : sortedF[index];

                sum += (2 * index + 1) * Math.Log(sortedF[index] * (1 - sortedF[length - index - 1]));
            }

            return -length - sum / length;
        }
    }
}

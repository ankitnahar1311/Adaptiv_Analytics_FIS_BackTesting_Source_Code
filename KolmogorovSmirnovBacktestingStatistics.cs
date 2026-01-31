using System;
using System.Collections.Generic;
using System.ComponentModel;

using SunGard.Adaptiv.Analytics.Framework;

namespace SunGard.Adaptiv.Analytics.Models
{
    /// <summary>
    /// Implements a BacktestingStatisticsTest based on the Kolmogorov-Smirnov goodness of fit test which calculates
    /// the supremum between an empirical distribution against the expected uniform distribution expected in the 
    /// backtesting framework.
    /// </summary>
    [DisplayName("Kolmogorov-Smirnov")]
    public class KolmogorovSmirnovBacktestingStatistics : BacktestingStatistic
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

            double sup = Double.MinValue;
            for (int index = 0; index < length; ++index)
            {
                // From the observed empirical distribution.
                double probF = sortedF[index];

                // From an ideal uniform distribution.
                double probFe = (index + 1) / (double)(length + 1);

                sup = Math.Max(sup, Math.Abs(probF - probFe));
            }

            return sup;
        }
    }
}

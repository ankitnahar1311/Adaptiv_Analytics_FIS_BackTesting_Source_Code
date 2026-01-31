using System;
using System.ComponentModel;

using SunGard.Adaptiv.Analytics.Framework;

namespace SunGard.Adaptiv.Analytics.Models
{
    /// <summary>
    /// Implements a BacktestingStatisticsTest based on an exception counting methodology.
    /// </summary>
    public abstract class ExceptionCountingBacktestingStatistics : IBacktestingStatistic
    {
        /// <summary>
        /// Calculates D as the number of elements in the given distribution of percentiles that exceed the
        /// threshold percentile.
        /// </summary>
        /// <returns>A count of the number of elements in the given array of percentiles that exceed the threshold percentile.</returns>
        public double CalculateD(double[] f)
        {
            if (f == null)
                throw new ArgumentNullException("f");

            if (f.Length == 0)
                throw new ArgumentOutOfRangeException("f");

            int length = f.Length;
            int exceptions = 0;

            for (int index = 0; index < length; ++index)
            {
                if (f[index] > Percentile())
                    ++exceptions;
            }

            return exceptions;
        }

        /// <summary>
        /// Calculate a distribution of D (distance) with the assumption that predictions are independent.
        /// </summary>
        /// <param name="numScenarios">The number of samples used to calculate the distribution.  The returned distribution array is expected to be of this length.</param>
        /// <param name="numPredictionPeriods">The number of prediction periods used to calculate the distribution.</param>
        /// <param name="randomSeed">A seed value for the random numbers generated during the calculation of the distribution using a numerical method.</param>
        /// <returns>An array representing the calculated distribution of D values.</returns>
        public double[] IndependentDistribution(int numScenarios, int numPredictionPeriods, int randomSeed)
        {
            if (numScenarios <= 0)
                throw new ArgumentOutOfRangeException("numScenarios");

            if (numPredictionPeriods <= 0)
                throw new ArgumentOutOfRangeException("numPredictionPeriods");

            double probabilityIncrement = 1.0 / (double)numScenarios; // I know this is not dividing the probability space quite perfectly, but close enough..
            int probabilityBucketIndex = 0;
            var distribution = new double[numScenarios];

            // populate with N evenly distribute scenarios
            double probability = 0.0;
            for (int exceptions = 0; exceptions < numPredictionPeriods && probabilityBucketIndex < distribution.Length; ++exceptions)
            {
                probability += Math.Pow(Percentile(), numPredictionPeriods - exceptions) * Math.Pow(1.0 - Percentile(), exceptions) * BinomialCoefficient(numPredictionPeriods, exceptions);
                while (probabilityBucketIndex * probabilityIncrement < probability && probabilityBucketIndex < distribution.Length)
                {
                    distribution[probabilityBucketIndex++] = exceptions;
                }
            }

            return distribution;
        }

        /// <summary>
        /// Percentiles in the given distribution that exceed this threshold will be
        /// considered exceptions.
        /// </summary>
        protected abstract double Percentile();

        // n! / k!(n-k)!
        private double BinomialCoefficient(int n, int k)
        {
            double result = 1.0;
            int smaller = Math.Min(k, n - k);
            for (int i = 1; i <= smaller; ++i)
            {
                result *= (double)(n - i + 1) / (double)i;
            }

            return result;
        }
    }

    /// <summary>
    /// Implements a BacktestingStatisticsTest based on an exception counting methodology.
    /// </summary>
    [DisplayName("Exception Counting (99%)")]
    public class ExceptionCountingBacktestingStatistics99 : ExceptionCountingBacktestingStatistics
    {
        /// <summary>
        /// Percentiles in the given distribution that exceed this threshold will be
        /// considered exceptions.
        /// </summary>
        protected override double Percentile()
        {
            return 0.99;
        } 
    }

    /// <summary>
    /// Implements a BacktestingStatisticsTest based on an exception counting methodology.
    /// </summary>
    [DisplayName("Exception Counting (95%)")]
    public class ExceptionCountingBacktestingStatistics95 : ExceptionCountingBacktestingStatistics
    {
        /// <summary>
        /// Percentiles in the given distribution that exceed this threshold will be
        /// considered exceptions.
        /// </summary>
        protected override double Percentile()
        {
            return 0.95;
        }
    }

    /// <summary>
    /// Implements a BacktestingStatisticsTest based on an exception counting methodology.
    /// </summary>
    [DisplayName("Exception Counting (90%)")]
    public class ExceptionCountingBacktestingStatistics90 : ExceptionCountingBacktestingStatistics
    {
        /// <summary>
        /// Percentiles in the given distribution that exceed this threshold will be
        /// considered exceptions.
        /// </summary>
        protected override double Percentile()
        {
            return 0.90;
        }
    }
}

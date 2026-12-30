/*
 Copyright (C) 2008-2026 Andrea Maggiulli (a.maggiulli@gmail.com)

 This file is part of QLNet Project https://github.com/amaggiulli/qlnet

 QLNet is free software: you can redistribute it and/or modify it
 under the terms of the QLNet license.  You should have received a
 copy of the license along with this program; if not, license is
 available at <https://github.com/amaggiulli/QLNet/blob/develop/LICENSE>.

 QLNet is a based on QuantLib, a free-software/open-source library
 for financial quantitative analysts and developers - http://quantlib.org/
 The QuantLib license is available online at http://quantlib.org/license.shtml.

 This program is distributed in the hope that it will be useful, but WITHOUT
 ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS
 FOR A PARTICULAR PURPOSE.  See the license for more details.
*/

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using QLNet;

namespace TestSuite
{
   /// <summary>
   /// Concurrency tests: QLNet used from several threads at once, e.g. pricing many bonds
   /// with Parallel.For, one pricing graph per worker. Each test compares the results
   /// computed concurrently with the ones computed sequentially on the test thread; they
   /// must be exactly equal.
   /// </summary>
   /// <remarks>
   /// The tests in this class only cover usage patterns that are already safe. Tests for the
   /// known thread-safety issues (shared term structures on first use, index fixings, async
   /// batch functions, ...) are added together with the corresponding fixes.
   /// <para/>
   /// Settings are thread-static, but the list of their observers is shared by all threads:
   /// setting the evaluation date on a thread notifies the graphs built on every thread.
   /// Workers therefore set their evaluation date with notifications suppressed.
   /// </remarks>
   [Collection("QLNet CI Tests")]
   public class T_Concurrency : IDisposable
   {
      #region Initialize&Cleanup

      private readonly SavedSettings backup;

      public T_Concurrency()
      {
         backup = new SavedSettings();
      }

      public void Dispose()
      {
         backup.Dispose();
         GC.SuppressFinalize(this);
      }

      #endregion Initialize&Cleanup

      #region Helpers

      /// <summary>Number of worker threads used by the tests (at least 4, even on small machines).</summary>
      internal static int Workers => Math.Min(Math.Max(Environment.ProcessorCount, 4), 16);

      /// <summary>
      /// Runs <paramref name="body"/> on <paramref name="workers"/> dedicated threads, passing
      /// each one its worker index. The threads wait on a barrier so that they all start
      /// together, maximising the overlap between them. Exceptions thrown by the workers are
      /// collected and rethrown as an <see cref="AggregateException"/>.
      /// </summary>
      /// <remarks>
      /// Dedicated threads (rather than the thread pool) guarantee that all the workers run at
      /// the same time, so the barrier cannot deadlock, and that no thread-static state (such as
      /// the evaluation date) leaks to or from other tests.
      /// </remarks>
      internal static void RunConcurrently(int workers, Action<int> body, int timeoutMilliseconds = 300000)
      {
         var errors = new ConcurrentQueue<Exception>();
         using (var barrier = new System.Threading.Barrier(workers))
         {
            var threads = new Thread[workers];
            for (int w = 0; w < workers; ++w)
            {
               int worker = w;
               threads[w] = new Thread(() =>
               {
                  try
                  {
                     if (!barrier.SignalAndWait(timeoutMilliseconds))
                        throw new TimeoutException("worker " + worker + " timed out waiting for the others to start");
                     body(worker);
                  }
                  catch (Exception e)
                  {
                     errors.Enqueue(e);
                  }
               })
               {
                  IsBackground = true,
                  Name = "T_Concurrency worker " + worker
               };
            }

            foreach (var t in threads)
               t.Start();
            foreach (var t in threads)
               if (!t.Join(timeoutMilliseconds))
                  errors.Enqueue(new TimeoutException(t.Name + " did not complete in time"));
         }

         if (!errors.IsEmpty)
            throw new AggregateException(errors.Count + " worker(s) failed", errors);
      }

      /// <summary>
      /// Computes <paramref name="price"/> for every item, spreading the items over
      /// <paramref name="workers"/> concurrent workers (worker w takes items w, w + workers, ...).
      /// <paramref name="initWorker"/> runs once on each worker thread before its first item.
      /// </summary>
      internal static T[] ComputeConcurrently<T>(int items, int workers, Action<int> initWorker, Func<int, T> price)
      {
         var results = new T[items];
         RunConcurrently(workers, w =>
         {
            initWorker?.Invoke(w);
            for (int i = w; i < items; i += workers)
               results[i] = price(i);
         });
         return results;
      }

      /// <summary>
      /// Sets the evaluation date for the current thread without notifying the observers:
      /// the observer list is shared by all threads, so a notification would reach the
      /// pricing graphs that other workers are using.
      /// </summary>
      internal static void SetEvaluationDateQuietly(Date d)
      {
         using (WeakEventSource.SuppressNotifications())
            Settings.setEvaluationDate(d);
      }

      private static void CheckSameResults(string what, double[][] expected, double[][] calculated)
      {
         var failures = new List<string>();
         for (int i = 0; i < expected.Length; ++i)
         {
            if (calculated[i] == null)
            {
               failures.Add(what + " #" + i + ": no result");
               continue;
            }
            for (int j = 0; j < expected[i].Length; ++j)
            {
               // same code, same inputs: the results must be bitwise identical
               if (calculated[i][j].CompareTo(expected[i][j]) != 0)
                  failures.Add(what + " #" + i + ", value " + j + ": " + calculated[i][j] + " instead of " + expected[i][j]);
            }
         }
         if (failures.Count > 0)
            QAssert.Fail(failures.Count + " mismatches between sequential and concurrent results, e.g.\n"
                         + string.Join("\n", failures.Take(5)));
      }

      #endregion Helpers

      #region Fixed-rate bonds

      private static readonly Date fixedToday = new Date(15, Month.March, 2026);

      // builds a complete graph (curve, engine, bond) and returns some results
      private static double[] PriceFixedRateBond(int i)
      {
         Calendar calendar = new UnitedStates(UnitedStates.Market.GovernmentBond);
         DayCounter dc = new ActualActual(ActualActual.Convention.Bond);
         Date issue = new Date(15, Month.January, 2025) + new Period(i % 7, TimeUnit.Months);
         Date maturity = issue + new Period(3 + i % 12, TimeUnit.Years);
         var schedule = new Schedule(issue, maturity, new Period(Frequency.Semiannual), calendar,
                                     BusinessDayConvention.Unadjusted, BusinessDayConvention.Unadjusted,
                                     DateGeneration.Rule.Backward, false);
         var bond = new FixedRateBond(2, 100.0, schedule, new List<double> { 0.02 + 0.0025 * (i % 9) }, dc,
                                      BusinessDayConvention.Following, 100.0, issue);
         var curve = new Handle<YieldTermStructure>(
            new FlatForward(Settings.evaluationDate(), 0.025 + 0.0005 * i, new Actual365Fixed()));
         bond.setPricingEngine(new DiscountingBondEngine(curve));

         double clean = bond.cleanPrice();
         double yield = bond.yield(clean, dc, Compounding.Compounded, Frequency.Semiannual);
         var rate = new InterestRate(yield, dc, Compounding.Compounded, Frequency.Semiannual);
         return new[]
         {
            bond.NPV(), clean, bond.accruedAmount(), yield,
            BondFunctions.duration(bond, rate, Duration.Type.Modified),
            BondFunctions.convexity(bond, rate)
         };
      }

      [Fact]
      public void testFixedRateBondsOneGraphPerWorker()
      {
         // Testing fixed-rate bonds priced concurrently, one graph per worker
         const int bonds = 200;
         Settings.setEvaluationDate(fixedToday);
         var expected = Enumerable.Range(0, bonds).Select(PriceFixedRateBond).ToArray();

         var calculated = ComputeConcurrently(bonds, Workers, w => SetEvaluationDateQuietly(fixedToday),
                                              PriceFixedRateBond);
         CheckSameResults("fixed-rate bond", expected, calculated);
      }

      [Fact]
      public void testFixedRateBondsParallelFor()
      {
         // Testing fixed-rate bonds priced with Parallel.For, one graph per iteration
         const int bonds = 200;
         Settings.setEvaluationDate(fixedToday);
         var expected = Enumerable.Range(0, bonds).Select(PriceFixedRateBond).ToArray();

         var calculated = new double[bonds][];
         Parallel.For(0, bonds, new ParallelOptions { MaxDegreeOfParallelism = Workers }, i =>
         {
            // pool threads: set the date for this iteration, and put back the previous one
            Date previous = Settings.evaluationDate();
            SetEvaluationDateQuietly(fixedToday);
            try
            {
               calculated[i] = PriceFixedRateBond(i);
            }
            finally
            {
               SetEvaluationDateQuietly(previous);
            }
         });
         CheckSameResults("fixed-rate bond", expected, calculated);
      }

      #endregion Fixed-rate bonds

      #region Callable bonds

      private static readonly Date callableToday = new Date(15, Month.January, 2024);

      private static double[] PriceCallableBond(int i)
      {
         Calendar calendar = new UnitedStates(UnitedStates.Market.GovernmentBond);
         DayCounter dc = new ActualActual(ActualActual.Convention.Bond);
         Date issue = new Date(15, Month.January, 2024);
         Date maturity = issue + new Period(8 + i % 5, TimeUnit.Years);
         var schedule = new Schedule(issue, maturity, new Period(Frequency.Semiannual), calendar,
                                     BusinessDayConvention.Unadjusted, BusinessDayConvention.Unadjusted,
                                     DateGeneration.Rule.Backward, false);

         var callSchedule = new CallabilitySchedule();
         for (Date callDate = issue + new Period(2, TimeUnit.Years); callDate < maturity;
              callDate = callDate + new Period(1, TimeUnit.Years))
            callSchedule.Add(new Callability(new Bond.Price(100.0, Bond.Price.Type.Clean), Callability.Type.Call, callDate));

         var bond = new CallableFixedRateBond(2, 100.0, schedule, new List<double> { 0.04 + 0.002 * (i % 6) }, dc,
                                              BusinessDayConvention.Unadjusted, 100.0, issue, callSchedule);
         var curve = new Handle<YieldTermStructure>(
            new FlatForward(Settings.evaluationDate(), 0.035 + 0.0005 * (i % 10), new Actual365Fixed()));
         var model = new HullWhite(curve, 0.03, 0.008 + 0.0005 * (i % 4));
         bond.setPricingEngine(new TreeCallableFixedRateBondEngine(model, 40, curve));

         double clean = bond.cleanPrice();
         double oas = bond.OAS(clean - 1.0, curve, dc, Compounding.Continuous, Frequency.NoFrequency);
         return new[]
         {
            bond.NPV(), clean, oas,
            bond.cleanPriceOAS(0.005, curve, dc, Compounding.Continuous, Frequency.NoFrequency)
         };
      }

      [Fact]
      public void testCallableBondsOneGraphPerWorker()
      {
         // Testing callable bonds (tree engine, OAS) priced concurrently, one graph per worker
         const int bonds = 32;
         Settings.setEvaluationDate(callableToday);
         var expected = Enumerable.Range(0, bonds).Select(PriceCallableBond).ToArray();

         var calculated = ComputeConcurrently(bonds, Workers, w => SetEvaluationDateQuietly(callableToday),
                                              PriceCallableBond);
         CheckSameResults("callable bond", expected, calculated);
      }

      #endregion Callable bonds

      #region Floating-rate bonds

      private static readonly Date floatingToday = new Date(3, Month.January, 2005);

      private static double[] PriceFloatingRateBond(int i)
      {
         var forecast = new Handle<YieldTermStructure>(
            new FlatForward(Settings.evaluationDate(), 0.025 + 0.0005 * (i % 8), new Actual360()));
         var discount = new Handle<YieldTermStructure>(
            new FlatForward(Settings.evaluationDate(), 0.03 + 0.0005 * (i % 5), new Actual360()));
         IborIndex index = new USDLibor(new Period(6, TimeUnit.Months), forecast);

         var schedule = new Schedule(new Date(30, Month.November, 2004), new Date(30, Month.November, 2008 + i % 4),
                                     new Period(Frequency.Semiannual), new UnitedStates(UnitedStates.Market.GovernmentBond),
                                     BusinessDayConvention.ModifiedFollowing, BusinessDayConvention.ModifiedFollowing,
                                     DateGeneration.Rule.Backward, false);
         var bond = new FloatingRateBond(1, 100.0, schedule, index, new ActualActual(ActualActual.Convention.ISMA),
                                         BusinessDayConvention.ModifiedFollowing, 1,
                                         new List<double>(), new List<double> { 0.001 * (i % 3) },
                                         new List<double?>(), new List<double?>(), false,
                                         100.0, new Date(30, Month.November, 2004));
         bond.setPricingEngine(new DiscountingBondEngine(discount));
         Utils.setCouponPricer(bond.cashflows(), new BlackIborCouponPricer(new Handle<OptionletVolatilityStructure>()));

         return new[] { bond.NPV(), bond.cleanPrice(), bond.accruedAmount(), bond.nextCouponRate() };
      }

      [Fact]
      public void testFloatingRateBondsOneGraphPerWorker()
      {
         // Testing floating-rate bonds priced concurrently, one graph per worker, fixings loaded beforehand
         using (new IndexHistoryCleaner())
         {
            const int bonds = 100;
            Settings.setEvaluationDate(floatingToday);

            // The fixings (and the index entry in the IndexManager) are created before the parallel
            // section; the workers only read them.
            USDLibor index = new USDLibor(new Period(6, TimeUnit.Months), new Handle<YieldTermStructure>());
            index.addFixing(new Date(29, Month.November, 2004), 0.0242);

            var expected = Enumerable.Range(0, bonds).Select(PriceFloatingRateBond).ToArray();

            var calculated = ComputeConcurrently(bonds, Workers, w => SetEvaluationDateQuietly(floatingToday),
                                                 PriceFloatingRateBond);
            CheckSameResults("floating-rate bond", expected, calculated);
         }
      }

      #endregion Floating-rate bonds

      #region Evaluation dates

      private static double[] PriceWithMovingCurve(Date today)
      {
         // curve and bond both depend on the evaluation date of the current thread
         Calendar calendar = new TARGET();
         DayCounter dc = new Thirty360(Thirty360.Thirty360Convention.BondBasis);
         var curve = new Handle<YieldTermStructure>(new FlatForward(2, calendar, 0.03, new Actual365Fixed()));
         var schedule = new Schedule(new Date(10, Month.June, 2020), new Date(10, Month.June, 2035),
                                     new Period(Frequency.Annual), calendar,
                                     BusinessDayConvention.Unadjusted, BusinessDayConvention.Unadjusted,
                                     DateGeneration.Rule.Backward, false);
         var bond = new FixedRateBond(2, 100.0, schedule, new List<double> { 0.04 }, dc,
                                      BusinessDayConvention.Following, 100.0, schedule.startDate());
         bond.setPricingEngine(new DiscountingBondEngine(curve));
         return new[]
         {
            bond.settlementDate().serialNumber(), curve.link.referenceDate().serialNumber(),
            bond.cleanPrice(), bond.accruedAmount()
         };
      }

      [Fact]
      public void testDifferentEvaluationDatePerThread()
      {
         // Testing different evaluation dates on different threads
         int workers = Workers;
         const int rounds = 20;
         Date baseDate = new Date(2, Month.March, 2026);
         Func<int, Date> dateOf = w => baseDate + 37 * w;

         var expected = new double[workers][];
         for (int w = 0; w < workers; ++w)
         {
            Settings.setEvaluationDate(dateOf(w));
            expected[w] = PriceWithMovingCurve(dateOf(w));
         }

         var errors = new ConcurrentQueue<string>();
         RunConcurrently(workers, w =>
         {
            Date today = dateOf(w);
            SetEvaluationDateQuietly(today);
            for (int round = 0; round < rounds; ++round)
            {
               double[] result = PriceWithMovingCurve(today);
               for (int j = 0; j < result.Length; ++j)
                  if (result[j].CompareTo(expected[w][j]) != 0)
                     errors.Enqueue("worker " + w + ", round " + round + ", value " + j + ": "
                                    + result[j] + " instead of " + expected[w][j]);
               if (Settings.evaluationDate() != today)
                  errors.Enqueue("worker " + w + ", round " + round + ": evaluation date changed to "
                                 + Settings.evaluationDate());
               Thread.Yield();
            }
         });

         if (!errors.IsEmpty)
            QAssert.Fail(errors.Count + " failures, e.g.\n" + string.Join("\n", errors.Take(5)));
      }

      #endregion Evaluation dates

      #region Monte Carlo

      private static readonly Date mcToday = new Date(15, Month.May, 2026);

      private static double[] PriceWithMonteCarlo(int i)
      {
         DayCounter dc = new Actual365Fixed();
         var spot = new Handle<Quote>(new SimpleQuote(100.0));
         var riskFree = new Handle<YieldTermStructure>(new FlatForward(Settings.evaluationDate(), 0.04, dc));
         var dividend = new Handle<YieldTermStructure>(new FlatForward(Settings.evaluationDate(), 0.01, dc));
         var vol = new Handle<BlackVolTermStructure>(
            new BlackConstantVol(Settings.evaluationDate(), new TARGET(), 0.2 + 0.01 * (i % 5), dc));
         var process = new BlackScholesMertonProcess(spot, dividend, riskFree, vol);

         var option = new VanillaOption(new PlainVanillaPayoff(Option.Type.Call, 90.0 + 2.5 * (i % 9)),
                                        new EuropeanExercise(Settings.evaluationDate() + new Period(1, TimeUnit.Years)));
         option.setPricingEngine(new MakeMCEuropeanEngine<PseudoRandom>(process)
                                 .withSteps(1)
                                 .withSamples(4095)
                                 .withSeed((ulong)(42 + i))   // a seed per item, so that the order does not matter
                                 .value());
         return new[] { option.NPV(), option.errorEstimate() };
      }

      [Fact]
      public void testMonteCarloWithPerWorkerSeeds()
      {
         // Testing Monte Carlo pricing on concurrent workers with their own seeds
         const int options = 32;
         Settings.setEvaluationDate(mcToday);
         var expected = Enumerable.Range(0, options).Select(PriceWithMonteCarlo).ToArray();

         var calculated = ComputeConcurrently(options, Workers, w => SetEvaluationDateQuietly(mcToday),
                                              PriceWithMonteCarlo);
         CheckSameResults("Monte Carlo option", expected, calculated);
      }

      #endregion Monte Carlo
   }
}

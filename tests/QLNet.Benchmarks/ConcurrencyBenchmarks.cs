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

using BenchmarkDotNet.Attributes;

namespace QLNet.Benchmarks
{
    /// <summary>
    /// Baseline for the thread-safety work on the lazy-object and observer patterns:
    /// <list type="bullet">
    /// <item>the LazyObject fast path, i.e. reading results from an object that is already calculated;</item>
    /// <item>the cost of the observer pattern when building and pricing one-off graphs, with and
    /// without <see cref="WeakEventSource.SuppressNotifications"/>;</item>
    /// <item>a quote change propagated through the graph and the following recalculation.</item>
    /// </list>
    /// Run with: dotnet run -c Release --project tests/QLNet.Benchmarks -- --filter *Concurrency*
    /// </summary>
    [Config(typeof(BenchmarkConfig))]
    public class ConcurrencyBenchmarks
    {
        private const int CachedCalls = 10000;
        private const int Graphs = 100;
        private const int QuoteUpdates = 1000;

        private static readonly Date Today = new Date(15, Month.March, 2026);
        private static readonly Calendar Calendar = new UnitedStates(UnitedStates.Market.GovernmentBond);
        private static readonly DayCounter BondDayCounter = new ActualActual(ActualActual.Convention.Bond);

        private Schedule schedule = null!;
        private FixedRateBond cachedBond = null!;
        private YieldTermStructure cachedCurve = null!;
        private SimpleQuote rate = null!;
        private FixedRateBond observedBond = null!;

        [GlobalSetup]
        public void Setup()
        {
            Settings.setEvaluationDate(Today);
            schedule = new Schedule(new Date(15, Month.January, 2025), new Date(15, Month.January, 2035),
                                    new Period(Frequency.Semiannual), Calendar,
                                    BusinessDayConvention.Unadjusted, BusinessDayConvention.Unadjusted,
                                    DateGeneration.Rule.Backward, false);

            // already calculated objects, for the fast path
            cachedCurve = new FlatForward(Today, 0.03, new Actual365Fixed());
            cachedCurve.discount(1.0);
            cachedBond = NewBond(new Handle<YieldTermStructure>(cachedCurve));
            cachedBond.NPV();

            // a graph observing a quote
            rate = new SimpleQuote(0.03);
            var curve = new FlatForward(Today, new Handle<Quote>(rate), new Actual365Fixed());
            observedBond = NewBond(new Handle<YieldTermStructure>(curve));
            observedBond.NPV();
        }

        private FixedRateBond NewBond(Handle<YieldTermStructure> curve)
        {
            var bond = new FixedRateBond(2, 100.0, schedule, new List<double> { 0.04 }, BondDayCounter,
                                         BusinessDayConvention.Following, 100.0, schedule.startDate());
            bond.setPricingEngine(new DiscountingBondEngine(curve));
            return bond;
        }

        [Benchmark(OperationsPerInvoke = CachedCalls, Description = "LazyObject fast path: Instrument.NPV() on a calculated bond")]
        public double CachedInstrumentNpv()
        {
            double sum = 0.0;
            for (int i = 0; i < CachedCalls; ++i)
                sum += cachedBond.NPV();
            return sum;
        }

        [Benchmark(OperationsPerInvoke = CachedCalls, Description = "LazyObject fast path: FlatForward.discount() on a calculated curve")]
        public double CachedCurveDiscount()
        {
            double sum = 0.0;
            for (int i = 0; i < CachedCalls; ++i)
                sum += cachedCurve.discount(1.0 + (i & 7));
            return sum;
        }

        private double BuildAndPrice()
        {
            double sum = 0.0;
            for (int i = 0; i < Graphs; ++i)
            {
                var curve = new FlatForward(Today, 0.03 + 0.0001 * i, new Actual365Fixed());
                sum += NewBond(new Handle<YieldTermStructure>(curve)).cleanPrice();
            }
            return sum;
        }

        [Benchmark(OperationsPerInvoke = Graphs, Description = "Observer: build and price a one-off bond graph")]
        public double BuildAndPriceWithNotifications()
        {
            return BuildAndPrice();
        }

        [Benchmark(OperationsPerInvoke = Graphs, Description = "Observer: build and price a one-off bond graph, notifications suppressed")]
        public double BuildAndPriceSuppressed()
        {
            using (WeakEventSource.SuppressNotifications())
                return BuildAndPrice();
        }

        [Benchmark(OperationsPerInvoke = QuoteUpdates, Description = "Observer: quote change notified through the graph + NPV")]
        public double QuoteUpdateAndRecalculate()
        {
            double sum = 0.0;
            for (int i = 0; i < QuoteUpdates; ++i)
            {
                rate.setValue(0.03 + 0.00001 * (i & 63) + 0.000001);
                sum += observedBond.NPV();
            }
            return sum;
        }
    }
}

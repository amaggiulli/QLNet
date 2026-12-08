/*
 Copyright (C) 2008 Siarhei Novik (snovik@gmail.com)
 Copyright (C) 2008-2022 Andrea Maggiulli (a.maggiulli@gmail.com)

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
using System.Threading.Tasks;
using Xunit;
using QLNet;

namespace TestSuite
{
   [Collection("QLNet CI Tests")]
   public class T_TermStructures : IDisposable
   {
      private double sub(double x, double y)
      { return x - y; }

      #region Initialize&Cleanup

      private SavedSettings backup;

      public T_TermStructures()
      {
         backup = new SavedSettings();
      }

      public void Dispose()
      {
         backup.Dispose();
      }

      #endregion Initialize&Cleanup

      public class CommonVars
      {
         #region Values

         public struct Datum
         {
            public int n;
            public TimeUnit units;
            public double rate;
         }

         public Datum[] depositData = new Datum[]
         {
            new Datum { n = 1, units = TimeUnit.Months, rate = 4.581 },
            new Datum { n = 2, units = TimeUnit.Months, rate = 4.573 },
            new Datum { n = 3, units = TimeUnit.Months, rate = 4.557 },
            new Datum { n = 6, units = TimeUnit.Months, rate = 4.496 },
            new Datum { n = 9, units = TimeUnit.Months, rate = 4.490 }
         };

         public Datum[] swapData = new Datum[]
         {
            new Datum { n =  1, units = TimeUnit.Years, rate = 4.54 },
            new Datum { n =  5, units = TimeUnit.Years, rate = 4.99 },
            new Datum { n = 10, units = TimeUnit.Years, rate = 5.47 },
            new Datum { n = 20, units = TimeUnit.Years, rate = 5.89 },
            new Datum { n = 30, units = TimeUnit.Years, rate = 5.96 }
         };

         #endregion Values

         // common data
         public Calendar calendar;

         public int settlementDays;
         public YieldTermStructure termStructure;
         public YieldTermStructure dummyTermStructure;

         // setup
         public CommonVars()
         {
            calendar = new TARGET();
            settlementDays = 2;
            Date today = calendar.adjust(Date.Today);
            Settings.setEvaluationDate(today);
            Date settlement = calendar.advance(today, settlementDays, TimeUnit.Days);

            int deposits = depositData.Length,
                swaps = swapData.Length;

            var instruments = new List<RateHelper>(deposits + swaps);
            for (int i = 0; i < deposits; i++)
            {
               instruments.Add(new DepositRateHelper(depositData[i].rate / 100, new Period(depositData[i].n, depositData[i].units),
                                                     settlementDays, calendar, BusinessDayConvention.ModifiedFollowing, true, new Actual360()));
            }

            IborIndex index = new IborIndex("dummy", new Period(6, TimeUnit.Months), settlementDays, new Currency(),
                                            calendar, BusinessDayConvention.ModifiedFollowing, false, new Actual360());
            for (int i = 0; i < swaps; ++i)
            {
               instruments.Add(new SwapRateHelper(swapData[i].rate / 100, new Period(swapData[i].n, swapData[i].units),
                                                  calendar, Frequency.Annual, BusinessDayConvention.Unadjusted, new Thirty360(Thirty360.Thirty360Convention.BondBasis), index));
            }
            termStructure = new PiecewiseYieldCurve<Discount, LogLinear>(settlement, instruments, new Actual360());
            dummyTermStructure = new PiecewiseYieldCurve<Discount, LogLinear>(settlement, instruments, new Actual360());
         }
      }

      [Fact]
      public void testReferenceChange()
      {
         // Testing term structure against evaluation date change
         CommonVars vars = new CommonVars();

         SimpleQuote flatRate = new SimpleQuote();
         Handle<Quote> flatRateHandle = new Handle<Quote>(flatRate);
         vars.termStructure = new FlatForward(vars.settlementDays, new NullCalendar(), flatRateHandle, new Actual360());
         flatRate.setValue(.03);

         int[] days = new int[] { 10, 30, 60, 120, 360, 720 };

         Date today = Settings.evaluationDate();
         List<double> expected = new InitializedList<double>(days.Length);
         for (int i = 0; i < days.Length; i++)
            expected[i] = vars.termStructure.discount(today + days[i]);

         Settings.setEvaluationDate(today + 30);
         List<double> calculated = new InitializedList<double>(days.Length);
         for (int i = 0; i < days.Length; i++)
            calculated[i] = vars.termStructure.discount(today + 30 + days[i]);

         for (int i = 0; i < days.Length; i++)
         {
            if (!Utils.close(expected[i], calculated[i]))
               QAssert.Fail("\n  Discount at " + days[i] + " days:\n"
                            + "    before date change: " + expected[i] + "\n"
                            + "    after date change:  " + calculated[i]);
         }
      }

      [Fact]
      public void testImplied()
      {
         // Testing consistency of implied term structure
         CommonVars vars = new CommonVars();

         double tolerance = 1.0e-10;
         Date today = Settings.evaluationDate();
         Date newToday = today + new Period(3, TimeUnit.Years);
         Date newSettlement = vars.calendar.advance(newToday, vars.settlementDays, TimeUnit.Days);
         Date testDate = newSettlement + new Period(5, TimeUnit.Years);
         YieldTermStructure implied = new ImpliedTermStructure(new Handle<YieldTermStructure>(vars.termStructure), newSettlement);
         double baseDiscount = vars.termStructure.discount(newSettlement);
         double discount = vars.termStructure.discount(testDate);
         double impliedDiscount = implied.discount(testDate);
         if (Math.Abs(discount - baseDiscount * impliedDiscount) > tolerance)
            QAssert.Fail("unable to reproduce discount from implied curve\n"
                         + "    calculated: " + baseDiscount * impliedDiscount + "\n"
                         + "    expected:   " + discount);
      }

      [Fact]
      public void testImpliedObs()
      {
         // Testing observability of implied term structure
         CommonVars vars = new CommonVars();

         Date today = Settings.evaluationDate();
         Date newToday = today + new Period(3, TimeUnit.Years);
         Date newSettlement = vars.calendar.advance(newToday, vars.settlementDays, TimeUnit.Days);
         RelinkableHandle<YieldTermStructure> h = new RelinkableHandle<YieldTermStructure>();
         YieldTermStructure implied = new ImpliedTermStructure(h, newSettlement);
         Flag flag = new Flag();
         implied.registerWith(flag.update);
         h.linkTo(vars.termStructure);
         if (!flag.isUp())
            QAssert.Fail("Observer was not notified of term structure change");
      }

      [Fact]
      public void testFSpreaded()
      {
         // Testing consistency of forward-spreaded term structure
         CommonVars vars = new CommonVars();

         double tolerance = 1.0e-10;
         Quote me = new SimpleQuote(0.01);
         Handle<Quote> mh = new Handle<Quote>(me);
         YieldTermStructure spreaded = new ForwardSpreadedTermStructure(new Handle<YieldTermStructure>(vars.termStructure), mh);
         Date testDate = vars.termStructure.referenceDate() + new Period(5, TimeUnit.Years);
         DayCounter tsdc = vars.termStructure.dayCounter();
         DayCounter sprdc = spreaded.dayCounter();
         double forward = vars.termStructure.forwardRate(testDate, testDate, tsdc, Compounding.Continuous,
                                                         Frequency.NoFrequency).rate();
         double spreadedForward = spreaded.forwardRate(testDate, testDate, sprdc, Compounding.Continuous,
                                                       Frequency.NoFrequency).rate();
         if (Math.Abs(forward - (spreadedForward - me.value())) > tolerance)
            QAssert.Fail("unable to reproduce forward from spreaded curve\n"
                         + "    calculated: "
                         + (spreadedForward - me.value()) + "\n"
                         + "    expected:   " + forward);
      }

      [Fact]
      public void testFSpreadedObs()
      {
         // Testing observability of forward-spreaded term structure
         CommonVars vars = new CommonVars();

         SimpleQuote me = new SimpleQuote(0.01);
         Handle<Quote> mh = new Handle<Quote>(me);
         RelinkableHandle<YieldTermStructure> h = new RelinkableHandle<YieldTermStructure>(); //(vars.dummyTermStructure);
         YieldTermStructure spreaded = new ForwardSpreadedTermStructure(h, mh);
         Flag flag = new Flag();
         spreaded.registerWith(flag.update);
         h.linkTo(vars.termStructure);
         if (!flag.isUp())
            QAssert.Fail("Observer was not notified of term structure change");
         flag.lower();
         me.setValue(0.005);
         if (!flag.isUp())
            QAssert.Fail("Observer was not notified of spread change");
      }

      [Fact]
      public void testZSpreaded()
      {
         // Testing consistency of zero-spreaded term structure
         CommonVars vars = new CommonVars();

         double tolerance = 1.0e-10;
         Quote me = new SimpleQuote(0.01);
         Handle<Quote> mh = new Handle<Quote>(me);
         YieldTermStructure spreaded = new ZeroSpreadedTermStructure(new Handle<YieldTermStructure>(vars.termStructure), mh);
         Date testDate = vars.termStructure.referenceDate() + new Period(5, TimeUnit.Years);
         DayCounter rfdc = vars.termStructure.dayCounter();
         double zero = vars.termStructure.zeroRate(testDate, rfdc, Compounding.Continuous, Frequency.NoFrequency).rate();
         double spreadedZero = spreaded.zeroRate(testDate, rfdc, Compounding.Continuous, Frequency.NoFrequency).rate();
         if (Math.Abs(zero - (spreadedZero - me.value())) > tolerance)
            QAssert.Fail("unable to reproduce zero yield from spreaded curve\n"
                         + "    calculated: " + (spreadedZero - me.value()) + "\n"
                         + "    expected:   " + zero);
      }

      [Fact]
      public void testZSpreadedObs()
      {
         // Testing observability of zero-spreaded term structure
         CommonVars vars = new CommonVars();

         SimpleQuote me = new SimpleQuote(0.01);
         Handle<Quote> mh = new Handle<Quote>(me);
         RelinkableHandle<YieldTermStructure> h = new RelinkableHandle<YieldTermStructure>(vars.dummyTermStructure);

         YieldTermStructure spreaded = new ZeroSpreadedTermStructure(h, mh);
         Flag flag = new Flag();
         spreaded.registerWith(flag.update);
         h.linkTo(vars.termStructure);
         if (!flag.isUp())
            QAssert.Fail("Observer was not notified of term structure change");
         flag.lower();
         me.setValue(0.005);
         if (!flag.isUp())
            QAssert.Fail("Observer was not notified of spread change");
      }

      [Fact]
      public void testCompositeZeroYieldStructures()
      {
         // Testing composite zero yield structures...

         Settings.setEvaluationDate(new Date(10, Month.Nov, 2017));

         // First curve
         var dates = new List<Date>
         {
            new Date(10, Month.Nov, 2017),
            new Date(13, Month.Nov, 2017),
            new Date(12, Month.Feb, 2018),
            new Date(10, Month.May, 2018),
            new Date(10, Month.Aug, 2018),
            new Date(12, Month.Nov, 2018),
            new Date(21, Month.Dec, 2018),
            new Date(15, Month.Jan, 2020),
            new Date(31, Month.Mar, 2021),
            new Date(28, Month.Feb, 2023),
            new Date(21, Month.Dec, 2026),
            new Date(31, Month.Jan, 2030),
            new Date(28, Month.Feb, 2031),
            new Date(31, Month.Mar, 2036),
            new Date(28, Month.Feb, 2041),
            new Date(28, Month.Feb, 2048),
            new Date(31, Month.Dec, 2141)
         };

         var rates = new List<double>
         {
            0.0655823213132524,
            0.0655823213132524,
            0.0699455024156877,
            0.0799107139233497,
            0.0813931951022577,
            0.0841615820666691,
            0.0501297919004145,
            0.0823483583439658,
            0.0860720030924466,
            0.0922887604375688,
            0.10588902278996,
            0.117021968693922,
            0.109824660896137,
            0.109231572878364,
            0.119218123236241,
            0.128647300167664,
            0.0506086995288751
         };

         var termStructure1 = new InterpolatedForwardCurve<BackwardFlat>(dates, rates, new Actual365Fixed(), new NullCalendar());

         // Second curve
         dates = new List<Date>();
         rates = new List<double>();

         dates.Add(new Date(10, Month.Nov, 2017));
         dates.Add(new Date(13, Month.Nov, 2017));
         dates.Add(new Date(11, Month.Dec, 2017));
         dates.Add(new Date(12, Month.Feb, 2018));
         dates.Add(new Date(10, Month.May, 2018));
         dates.Add(new Date(31, Month.Jan, 2022));
         dates.Add(new Date(7, Month.Dec, 2023));
         dates.Add(new Date(31, Month.Jan, 2025));
         dates.Add(new Date(31, Month.Mar, 2028));
         dates.Add(new Date(7, Month.Dec, 2033));
         dates.Add(new Date(1, Month.Feb, 2038));
         dates.Add(new Date(2, Month.Apr, 2046));
         dates.Add(new Date(2, Month.Jan, 2051));
         dates.Add(new Date(31, Month.Dec, 2141));

         rates.Add(0.056656806197189);
         rates.Add(0.056656806197189);
         rates.Add(0.0419541633454473);
         rates.Add(0.0286681050019797);
         rates.Add(0.0148840226959593);
         rates.Add(0.0246680238374363);
         rates.Add(0.0255349067810599);
         rates.Add(0.0298907184711927);
         rates.Add(0.0263943927922053);
         rates.Add(0.0291924526539802);
         rates.Add(0.0270049276163556);
         rates.Add(0.028775807327614);
         rates.Add(0.0293567711641792);
         rates.Add(0.010518655099659);

         var termStructure2 = new InterpolatedForwardCurve<BackwardFlat>(dates, rates, new Actual365Fixed(), new NullCalendar());

         var compoundCurve = new CompositeZeroYieldStructure
         (
            new Handle<YieldTermStructure>(termStructure1),
            new Handle<YieldTermStructure>(termStructure2),
            sub
         );

         // Expected values
         dates = new List<Date>();
         rates = new List<double>();

         dates.Add(new Date(10, Month.Nov, 2017));
         dates.Add(new Date(15, Month.Dec, 2017));
         dates.Add(new Date(15, Month.Jun, 2018));
         dates.Add(new Date(15, Month.Sep, 2029));
         dates.Add(new Date(15, Month.Sep, 2038));
         dates.Add(new Date(15, Month.Mar, 2046));
         dates.Add(new Date(15, Month.Dec, 2141));

         rates.Add(0.00892551511527986);
         rates.Add(0.0278755322562788);
         rates.Add(0.0512001768603456);
         rates.Add(0.0729941474263546);
         rates.Add(0.0778333309498459);
         rates.Add(0.0828451659139004);
         rates.Add(0.0503573807521742);

         double tolerance = 1.0e-10;
         for (var i = 0; i < dates.Count; ++i)
         {
            double actual = compoundCurve.zeroRate(dates[i], new Actual365Fixed(), Compounding.Continuous).rate();
            double expected = rates[i];

            QAssert.IsTrue(Math.Abs(actual - expected) <= tolerance,
                           "unable to reproduce zero yield rate from composite input curve\n"
                           + "    calculated: " + actual + "\n"
                           + "    expected:   " + expected);
         }
      }

      [Fact]
      public void testInterpolatedZeroCurveWithRefDateAndTenorDates()
      {
         CommonVars vars = new CommonVars();

         // Create the interpolated curve
         var refDate = new Date(1, 10, 2015);
         var dates = new List<Date>()
         {
            new Date(30, 12, 2015),
                new Date(30, 3, 2016),
                new Date(30, 9, 2016),
                new Date(29, 9, 2017),
                new Date(28, 9, 2018),
                new Date(30, 9, 2019),
                new Date(30, 9, 2020),
                new Date(30, 9, 2021),
                new Date(30, 9, 2022),
                new Date(29, 9, 2023),
                new Date(30, 9, 2024),
                new Date(30, 9, 2025),
                new Date(30, 9, 2030),
                new Date(28, 9, 2035),
                new Date(29, 9, 2045),
         };

         var yields = new List<double>()
         {
            -0.002558362,
               -0.002478462,
               -0.00248845,
               -0.002498437,
               -0.00196903,
               -0.001219628,
               -0.000209989,
               0.000940221,
               0.00220121,
               0.003493045,
               0.004785712,
               0.00602906,
               0.010909594,
               0.013132837,
               0.01403893
            };

         var curve = new InterpolatedZeroCurve<Linear>(dates,
                                                       yields,
                                                       new ActualActual(ActualActual.Convention.ISMA),
                                                       new Linear(),
                                                       Compounding.Continuous,
                                                       Frequency.Annual, refDate);

         Dictionary<Date, double> tenors2 = new Dictionary<Date, double>
         {
            {new Date(30, 12, 2015), -0.002558362},
            {new Date(30, 3, 2016), -0.002478462},
            {new Date(30, 9, 2016), -0.00248845},
            {new Date(29, 9, 2017), -0.002498437},
            {new Date(28, 9, 2018), -0.00196903},
            {new Date(30, 9, 2019), -0.001219628},
            {new Date(30, 9, 2020), -0.000209989},
            {new Date(30, 9, 2021), 0.000940221},
            {new Date(30, 9, 2022), 0.00220121},
            {new Date(29, 9, 2023), 0.003493045},
            {new Date(30, 9, 2024), 0.004785712},
            {new Date(30, 9, 2025), 0.00602906},
            {new Date(30, 9, 2030), 0.010909594},
            {new Date(28, 9, 2035), 0.013132837},
            {new Date(29, 9, 2045), 0.01403893}
         };

         // Make sure the points come back as expected
         var tenors = new[] { 0.25, 0.5, 1.0, 2.0, 3.0, 4.0, 5.0, 6.0, 7.0, 8.0, 9.0, 10.0, 15.0, 20.0, 30.0 };

         for (int i = 0; i < tenors.Length; i++)
         {
            var test = curve.interpolation_.value(tenors[i], true);
            QAssert.AreEqual(yields[i], test);
         }
         QAssert.AreNotEqual(yields[0], curve.interpolation_.value(0.0, true));
      }

      [Fact]
      public void testSpliced()
      {
         // Testing consistency of spliced term structure
         Date today = Settings.evaluationDate();
         SimpleQuote rate1 = new SimpleQuote();
         SimpleQuote rate2 = new SimpleQuote();

         YieldTermStructure curve1 = new FlatForward(today, rate1, new Actual360());
         YieldTermStructure curve2 = new FlatForward(today + new Period(1, TimeUnit.Years), rate2, new Actual360());

         Date switchDate = today + new Period(2, TimeUnit.Years);
         YieldTermStructure spliced = new SplicedYieldTermStructure(new Handle<YieldTermStructure>(curve1),
                                                                    new Handle<YieldTermStructure>(curve2),
                                                                    switchDate);

         double tolerance = 1e-10;
         foreach (double r1 in new[] { 0.01, 0.02, 0.03 })
         {
            foreach (double r2 in new[] { 0.01, 0.02, 0.03 })
            {
               rate1.setValue(r1);
               rate2.setValue(r2);
               Date d = today + new Period(1, TimeUnit.Years);
               QAssert.AreEqual(curve1.discount(d), spliced.discount(d), tolerance);
               double adj = curve1.discount(switchDate) / curve2.discount(switchDate);
               d = today + new Period(3, TimeUnit.Years);
               QAssert.AreEqual(adj * curve2.discount(d), spliced.discount(d), tolerance);

               double fwdBefore = spliced.forwardRate(switchDate - 1, switchDate, new Actual360(), Compounding.Continuous).value();
               double fwdAfter = spliced.forwardRate(switchDate, switchDate + 1, new Actual360(), Compounding.Continuous).value();
               QAssert.AreEqual(r1, fwdBefore, tolerance);
               QAssert.AreEqual(r2, fwdAfter, tolerance);
               QAssert.AreEqual(curve1.discount(switchDate), spliced.discount(switchDate), tolerance);
            }
         }
      }

      [Fact]
      public void testSplicedFlatZeroBeyondLastNode()
      {
         // Testing spliced term structure used to keep the zero rate flat beyond the last node of a zero curve
         Date today = new Date(15, Month.March, 2026);
         Settings.setEvaluationDate(today);
         DayCounter dc = new Actual365Fixed();

         // steep long end, so that the default extrapolation (flat instantaneous forward)
         // would differ noticeably from a flat zero rate
         List<Date> dates = new List<Date>
         {
            today,
            today + new Period(1, TimeUnit.Years),
            today + new Period(5, TimeUnit.Years),
            today + new Period(10, TimeUnit.Years),
            today + new Period(20, TimeUnit.Years),
            today + new Period(30, TimeUnit.Years)
         };
         List<double> zeros = new List<double> { 0.030, 0.031, 0.033, 0.036, 0.040, 0.055 };

         var zeroCurve = new InterpolatedZeroCurve<Linear>(dates, zeros, dc, new Linear());
         zeroCurve.enableExtrapolation();
         Date lastDate = dates[dates.Count - 1];
         double zMax = zeros[zeros.Count - 1];

         YieldTermStructure flat = new FlatForward(today, zMax, dc, Compounding.Continuous, Frequency.NoFrequency);
         YieldTermStructure spliced = new SplicedYieldTermStructure(new Handle<YieldTermStructure>(zeroCurve),
                                                                    new Handle<YieldTermStructure>(flat),
                                                                    lastDate);

         // up to (and including) the last node the spliced curve is the zero curve
         for (Date d = today + 1; d <= lastDate; d += new Period(1, TimeUnit.Months))
         {
            QAssert.AreEqual(zeroCurve.discount(d), spliced.discount(d), 1e-15);
            QAssert.AreEqual(zeroCurve.zeroRate(d, dc, Compounding.Continuous, Frequency.NoFrequency).value(),
                             spliced.zeroRate(d, dc, Compounding.Continuous, Frequency.NoFrequency).value(), 1e-14);
         }
         QAssert.AreEqual(zeroCurve.discount(lastDate), spliced.discount(lastDate), 1e-15);

         // beyond the last node the zero rate stays flat at zMax
         bool forwardDiffers = false;
         for (int months = 1; months <= 20 * 12; ++months)
         {
            Date d = lastDate + new Period(months, TimeUnit.Months);
            double t = dc.yearFraction(today, d);
            QAssert.AreEqual(zMax, spliced.zeroRate(d, dc, Compounding.Continuous, Frequency.NoFrequency).value(), 1e-12);
            QAssert.AreEqual(Math.Exp(-zMax * t), spliced.discount(d), 1e-14);
            if (Math.Abs(zeroCurve.zeroRate(d, dc, Compounding.Continuous, Frequency.NoFrequency, true).value() - zMax) > 1e-4)
               forwardDiffers = true;
         }
         // sanity check: the default extrapolation of the zero curve is not flat in the zero rate
         QAssert.IsTrue(forwardDiffers, "zero curve extrapolation unexpectedly flat in the zero rate");
      }

      [Fact]
      public void testSplicedObs()
      {
         // Testing observability of spliced term structure
         Date today = new Date(15, Month.March, 2026);
         Settings.setEvaluationDate(today);
         DayCounter dc = new Actual365Fixed();
         Date switchDate = today + new Period(30, TimeUnit.Years);
         Date testDate = today + new Period(40, TimeUnit.Years);

         RelinkableHandle<YieldTermStructure> h1 = new RelinkableHandle<YieldTermStructure>();
         SimpleQuote z2 = new SimpleQuote(0.04);
         YieldTermStructure curve2 = new FlatForward(today, z2, dc);
         YieldTermStructure spliced = new SplicedYieldTermStructure(h1, new Handle<YieldTermStructure>(curve2), switchDate);

         Flag flag = new Flag();
         spliced.registerWith(flag.update);

         // relinking curve1
         SimpleQuote z1 = new SimpleQuote(0.03);
         YieldTermStructure curve1 = new FlatForward(today, z1, dc);
         h1.linkTo(curve1);
         if (!flag.isUp())
            QAssert.Fail("Observer was not notified of curve1 relinking");

         double t = dc.yearFraction(today, testDate);
         double tSwitch = dc.yearFraction(today, switchDate);
         double expected = Math.Exp(-0.03 * tSwitch - 0.04 * (t - tSwitch));
         QAssert.AreEqual(expected, spliced.discount(testDate), 1e-14);

         // quote change in curve1: the cached anchor must be reset
         flag.lower();
         z1.setValue(0.05);
         if (!flag.isUp())
            QAssert.Fail("Observer was not notified of curve1 quote change");
         expected = Math.Exp(-0.05 * tSwitch - 0.04 * (t - tSwitch));
         QAssert.AreEqual(expected, spliced.discount(testDate), 1e-14);
         QAssert.AreEqual(Math.Exp(-0.05 * 10.0), spliced.discount(10.0), 1e-14);

         // quote change in curve2
         flag.lower();
         z2.setValue(0.06);
         if (!flag.isUp())
            QAssert.Fail("Observer was not notified of curve2 quote change");
         expected = Math.Exp(-0.05 * tSwitch - 0.06 * (t - tSwitch));
         QAssert.AreEqual(expected, spliced.discount(testDate), 1e-14);

         // relinking curve1 to a different curve
         flag.lower();
         h1.linkTo(new FlatForward(today, 0.02, dc));
         if (!flag.isUp())
            QAssert.Fail("Observer was not notified of curve1 relinking");
         expected = Math.Exp(-0.02 * tSwitch - 0.06 * (t - tSwitch));
         QAssert.AreEqual(expected, spliced.discount(testDate), 1e-14);
      }

      [Fact]
      public void testSplicedDayCounterMismatch()
      {
         // Testing that spliced term structure requires curves with the same day counter
         Date today = Settings.evaluationDate();
         YieldTermStructure curve1 = new FlatForward(today, 0.03, new Actual365Fixed());
         YieldTermStructure curve2 = new FlatForward(today, 0.04, new Actual360());
         YieldTermStructure spliced = new SplicedYieldTermStructure(new Handle<YieldTermStructure>(curve1),
                                                                    new Handle<YieldTermStructure>(curve2),
                                                                    today + new Period(10, TimeUnit.Years));
         Assert.ThrowsAny<Exception>(() => spliced.discount(today + new Period(1, TimeUnit.Years)));
      }

      [Fact]
      public void testSplicedThreadSafety()
      {
         // Testing concurrent first use of spliced term structure
         Date today = new Date(15, Month.March, 2026);
         Settings.setEvaluationDate(today);
         DayCounter dc = new Actual365Fixed();
         YieldTermStructure curve1 = new FlatForward(today, 0.03, dc);
         // a slow reference date widens the window in which the lazy state is being built
         YieldTermStructure curve2 = new SlowReferenceFlatForward(today, 0.05, dc);
         Date switchDate = today + new Period(30, TimeUnit.Years);

         const int points = 64;
         double[] times = new double[points];
         double[] expected = new double[points];
         var reference = new SplicedYieldTermStructure(new Handle<YieldTermStructure>(curve1),
                                                       new Handle<YieldTermStructure>(curve2),
                                                       switchDate);
         for (int i = 0; i < points; ++i)
         {
            times[i] = 30.5 + 0.25 * i;   // all past the switch date
            expected[i] = reference.discount(times[i]);
         }

         var errors = new ConcurrentQueue<string>();
         for (int batch = 0; batch < 50; ++batch)
         {
            // a fresh curve per batch, so that the lazy state is built concurrently
            var spliced = new SplicedYieldTermStructure(new Handle<YieldTermStructure>(curve1),
                                                        new Handle<YieldTermStructure>(curve2),
                                                        switchDate);
            Parallel.For(0, points, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, i =>
            {
               try
               {
                  double df = spliced.discount(times[i]);
                  if (df != expected[i])
                     errors.Enqueue("batch " + batch + ", t = " + times[i] + ": " + df + " instead of " + expected[i]);
               }
               catch (Exception e)
               {
                  errors.Enqueue("batch " + batch + ", t = " + times[i] + ": " + e.GetType().Name + " " + e.Message);
               }
            });
         }
         if (!errors.IsEmpty)
            QAssert.Fail(errors.Count + " failures in concurrent calls, e.g. " + string.Join("\n", errors.ToArray(), 0, Math.Min(5, errors.Count)));
      }

      private class SlowReferenceFlatForward : FlatForward
      {
         public SlowReferenceFlatForward(Date referenceDate, double forward, DayCounter dayCounter)
            : base(referenceDate, forward, dayCounter) { }

         public override Date referenceDate()
         {
            System.Threading.Thread.SpinWait(20000);
            return base.referenceDate();
         }
      }
   }
}

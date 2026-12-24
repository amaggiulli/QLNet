/*
 Copyright (C) 2008-2013  Andrea Maggiulli (a.maggiulli@gmail.com)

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

using Xunit;
using QLNet;
using System;
using System.Collections.Generic;

namespace TestSuite
{
   [Collection("QLNet CI Tests")]
   public class T_DividendOption
   {
      internal void REPORT_FAILURE(string greekName, StrikedTypePayoff payoff, Exercise exercise, double s, double q,
                                 double r, Date today, double v, double expected, double calculated, double error,
                                 double tolerance)
      {
         QAssert.Fail(exercise + " "
                      + payoff.optionType() + " option with "
                      + payoff + " payoff:\n"
                      + "    spot value:       " + s + "\n"
                      + "    strike:           " + payoff.strike() + "\n"
                      + "    dividend yield:   " + q + "\n"
                      + "    risk-free rate:   " + r + "\n"
                      + "    reference date:   " + today + "\n"
                      + "    maturity:         " + exercise.lastDate() + "\n"
                      + "    volatility:       " + v + "\n\n"
                      + "    expected " + greekName + ":   " + expected + "\n"
                      + "    calculated " + greekName + ": " + calculated + "\n"
                      + "    error:            " + error + "\n"
                      + "    tolerance:        " + tolerance);
      }

      private void testFdGreeks<Engine>(Date today, Exercise exercise) where Engine : IFDEngine, new ()
      {
         Dictionary<string, double> calculated = new Dictionary<string, double>(),
         expected = new Dictionary<string, double>(),
         tolerance = new Dictionary<string, double>();
         tolerance.Add("delta", 5.0e-3);
         tolerance.Add("gamma", 7.0e-3);
         // tolerance["theta"] = 1.0e-2;

         Option.Type[] types = { Option.Type.Call, Option.Type.Put };
         double[] strikes = { 50.0, 99.5, 100.0, 100.5, 150.0 };
         double[] underlyings = { 100.0 };
         double[] qRates = { 0.00, 0.10, 0.20 };
         double[] rRates = { 0.01, 0.05, 0.15 };
         double[] vols = { 0.05, 0.20, 0.50 };

         DayCounter dc = new Actual360();

         SimpleQuote spot = new SimpleQuote(0.0);
         SimpleQuote qRate = new SimpleQuote(0.0);
         Handle<YieldTermStructure> qTS = new Handle<YieldTermStructure>(Utilities.flatRate(qRate, dc));
         SimpleQuote rRate = new SimpleQuote(0.0);
         Handle<YieldTermStructure> rTS = new Handle<YieldTermStructure>(Utilities.flatRate(rRate, dc));
         SimpleQuote vol = new SimpleQuote(0.0);
         Handle<BlackVolTermStructure> volTS = new Handle<BlackVolTermStructure>(Utilities.flatVol(vol, dc));

         for (int i = 0; i < types.Length; i++)
         {
            for (int j = 0; j < strikes.Length; j++)
            {
               List<Date> dividendDates = new List<Date>();
               List<double> dividends = new List<double>();
               for (Date d = today + new Period(3, TimeUnit.Months);
                    d < exercise.lastDate();
                    d += new Period(6, TimeUnit.Months))
               {
                  dividendDates.Add(d);
                  dividends.Add(5.0);
               }

               StrikedTypePayoff payoff = new PlainVanillaPayoff(types[i], strikes[j]);

               BlackScholesMertonProcess stochProcess = new BlackScholesMertonProcess(new Handle<Quote>(spot),
                                                                                      qTS, rTS, volTS);

               IPricingEngine engine = FastActivator<Engine>.Create().factory(stochProcess);
               DividendVanillaOption option = new DividendVanillaOption(payoff, exercise, dividendDates, dividends);
               option.setPricingEngine(engine);

               for (int l = 0; l < underlyings.Length; l++)
               {
                  for (int m = 0; m < qRates.Length; m++)
                  {
                     for (int n = 0; n < rRates.Length; n++)
                     {
                        for (int p = 0; p < vols.Length; p++)
                        {
                           double u = underlyings[l];
                           double q = qRates[m],
                                  r = rRates[n];
                           double v = vols[p];
                           spot.setValue(u);
                           qRate.setValue(q);
                           rRate.setValue(r);
                           vol.setValue(v);

                           // FLOATING_POINT_EXCEPTION
                           double value = option.NPV();
                           calculated["delta"] = option.delta();
                           calculated["gamma"] = option.gamma();
                           // calculated["theta"]  = option.theta();

                           if (value > spot.value() * 1.0e-5)
                           {
                              // perturb spot and get delta and gamma
                              double du = u * 1.0e-4;
                              spot.setValue(u + du);
                              double value_p = option.NPV(),
                                     delta_p = option.delta();
                              spot.setValue(u - du);
                              double value_m = option.NPV(),
                                     delta_m = option.delta();
                              spot.setValue(u);
                              expected["delta"] = (value_p - value_m) / (2 * du);
                              expected["gamma"] = (delta_p - delta_m) / (2 * du);

                              // perturb date and get theta
                              /*
                                 Time dT = dc.yearFraction(today-1, today+1);
                                 Settings::instance().evaluationDate() = today-1;
                                 value_m = option.NPV();
                                 Settings::instance().evaluationDate() = today+1;
                                 value_p = option.NPV();
                                 Settings::instance().evaluationDate() = today;
                                 expected["theta"] = (value_p - value_m)/dT;
                              */

                              // compare
                              foreach (string greek in calculated.Keys)
                              {
                                 double expct = expected[greek],
                                        calcl = calculated[greek],
                                        tol = tolerance[greek];
                                 double error = Utilities.relativeError(expct, calcl, u);
                                 if (error > tol)
                                 {
                                    REPORT_FAILURE(greek, payoff, exercise,
                                                   u, q, r, today, v,
                                                   expct, calcl, error, tol);
                                 }
                              }
                           }
                        }
                     }
                  }
               }
            }
         }
      }

      private void testFdDegenerate<Engine>(Date today, Exercise exercise) where Engine : IFDEngine, new ()
      {
         DayCounter dc = new Actual360();
         SimpleQuote spot = new SimpleQuote(54.625);
         Handle<YieldTermStructure> rTS = new Handle<YieldTermStructure>(Utilities.flatRate(0.052706, dc));
         Handle<YieldTermStructure> qTS = new Handle<YieldTermStructure>(Utilities.flatRate(0.0, dc));
         Handle<BlackVolTermStructure> volTS = new Handle<BlackVolTermStructure>(Utilities.flatVol(0.282922, dc));

         BlackScholesMertonProcess process = new BlackScholesMertonProcess(new Handle<Quote>(spot),
                                                                           qTS, rTS, volTS);

         int timeSteps = 300;
         int gridPoints = 300;

         IPricingEngine engine = FastActivator<Engine>.Create().factory(process, timeSteps, gridPoints);

         StrikedTypePayoff payoff = new PlainVanillaPayoff(Option.Type.Call, 55.0);

         double tolerance = 3.0e-3;

         List<double> dividends = new List<double>();
         List<Date> dividendDates = new List<Date>();

         DividendVanillaOption option1 = new DividendVanillaOption(payoff, exercise, dividendDates, dividends);
         option1.setPricingEngine(engine);

         // FLOATING_POINT_EXCEPTION
         double refValue = option1.NPV();

         for (int i = 0; i <= 6; i++)
         {
            dividends.Add(0.0);
            dividendDates.Add(today + i);

            DividendVanillaOption option = new DividendVanillaOption(payoff, exercise, dividendDates, dividends);
            option.setPricingEngine(engine);
            double value = option.NPV();

            if (Math.Abs(refValue - value) > tolerance)
               QAssert.Fail("NPV changed by null dividend :\n"
                            + "    previous value: " + value + "\n"
                            + "    current value:  " + refValue + "\n"
                            + "    change:         " + (value - refValue));
         }
      }

      [Fact]
      public void testEuropeanValues()
      {
         // Testing dividend European option values with no dividends...
         using (SavedSettings backup = new SavedSettings())
         {
            double tolerance = 1.0e-5;

            Option.Type[] types = { Option.Type.Call, Option.Type.Put };
            double[] strikes = { 50.0, 99.5, 100.0, 100.5, 150.0 };
            double[] underlyings = { 100.0 };
            double[] qRates = { 0.00, 0.10, 0.30 };
            double[] rRates = { 0.01, 0.05, 0.15 };
            int[] lengths = { 1, 2 };
            double[] vols = { 0.05, 0.20, 0.70 };

            DayCounter dc = new Actual360();
            Date today = Date.Today;
            Settings.setEvaluationDate(today);

            SimpleQuote spot = new SimpleQuote(0.0);
            SimpleQuote qRate = new SimpleQuote(0.0);
            Handle<YieldTermStructure> qTS = new Handle<YieldTermStructure>(Utilities.flatRate(qRate, dc));
            SimpleQuote rRate = new SimpleQuote(0.0);
            Handle<YieldTermStructure> rTS = new Handle<YieldTermStructure>(Utilities.flatRate(rRate, dc));
            SimpleQuote vol = new SimpleQuote(0.0);
            Handle<BlackVolTermStructure> volTS = new Handle<BlackVolTermStructure>(Utilities.flatVol(vol, dc));

            for (int i = 0; i < types.Length; i++)
            {
               for (int j = 0; j < strikes.Length; j++)
               {
                  for (int k = 0; k < lengths.Length; k++)
                  {
                     Date exDate = today + new Period(lengths[k], TimeUnit.Years);
                     Exercise exercise = new EuropeanExercise(exDate);

                     List<Date> dividendDates = new List<Date>();
                     List<double> dividends = new List<double>();
                     for (Date d = today + new Period(3, TimeUnit.Months);
                          d < exercise.lastDate();
                          d += new Period(6, TimeUnit.Months))

                     {
                        dividendDates.Add(d);
                        dividends.Add(0.0);
                     }

                     StrikedTypePayoff payoff = new PlainVanillaPayoff(types[i], strikes[j]);

                     BlackScholesMertonProcess stochProcess = new BlackScholesMertonProcess(new Handle<Quote>(spot),
                                                                                            qTS, rTS, volTS);

                     IPricingEngine ref_engine = new AnalyticEuropeanEngine(stochProcess);

                     IPricingEngine engine = new AnalyticDividendEuropeanEngine(stochProcess);

                     DividendVanillaOption option = new DividendVanillaOption(payoff, exercise, dividendDates, dividends);
                     option.setPricingEngine(engine);

                     VanillaOption ref_option = new VanillaOption(payoff, exercise);
                     ref_option.setPricingEngine(ref_engine);

                     for (int l = 0; l < underlyings.Length; l++)
                     {
                        for (int m = 0; m < qRates.Length; m++)
                        {
                           for (int n = 0; n < rRates.Length; n++)
                           {
                              for (int p = 0; p < vols.Length; p++)
                              {
                                 double u = underlyings[l];
                                 double q = qRates[m],
                                        r = rRates[n];
                                 double v = vols[p];
                                 spot.setValue(u);
                                 qRate.setValue(q);
                                 rRate.setValue(r);
                                 vol.setValue(v);

                                 double calculated = option.NPV();
                                 double expected = ref_option.NPV();
                                 double error = Math.Abs(calculated - expected);
                                 if (error > tolerance)
                                 {
                                    REPORT_FAILURE("value start limit",
                                                   payoff, exercise,
                                                   u, q, r, today, v,
                                                   expected, calculated,
                                                   error, tolerance);
                                 }
                              }
                           }
                        }
                     }
                  }
               }
            }
         }
      }

      [Theory]
      [InlineData(Option.Type.Put, 16.6830)]
      [InlineData(Option.Type.Call, 5.5882)]
      public void testEuropeanValuesWithDividendYield(Option.Type type, double expectedValue)
      {
         // Testing dividend European option with cash dividends and dividend yield...
         using (SavedSettings backup = new SavedSettings())
         {
            DayCounter dc = new Actual365Fixed();
            Date today = new Date(12, Month.October, 2019);
            Settings.setEvaluationDate(today);

            const double s = 100.0, q = 0.063, r = 0.094, v = 0.3;
            var spot = new SimpleQuote(s);
            var rRate = new SimpleQuote(r);
            var vol = new SimpleQuote(v);
            var qTS = new Handle<YieldTermStructure>(Utilities.flatRate(q, dc));
            var rTS = new Handle<YieldTermStructure>(Utilities.flatRate(rRate, dc));
            var volTS = new Handle<BlackVolTermStructure>(Utilities.flatVol(vol, dc));
            var process = new BlackScholesMertonProcess(new Handle<Quote>(spot), qTS, rTS, volTS);

            Date maturity = today + new Period(1, TimeUnit.Years);
            var payoff = new PlainVanillaPayoff(type, 100.0);
            var exercise = new EuropeanExercise(maturity);
            var dividendDates = new List<Date> { today + new Period(3, TimeUnit.Months), today + new Period(9, TimeUnit.Months) };
            var dividends = new List<double> { 8.3, 6.8 };

            var option = new DividendVanillaOption(payoff, exercise, dividendDates, dividends);
            option.setPricingEngine(new AnalyticDividendEuropeanEngine(process));

            // independent reference: no cash dividends, spot net of their present value. A dividend
            // paid at t lowers the forward by its amount, i.e. the spot by D * Pr(t) / Pq(t).
            Func<double> reference = () =>
            {
               double netSpot = spot.value();
               for (int i = 0; i < dividendDates.Count; i++)
                  netSpot -= dividends[i] * rTS.link.discount(dividendDates[i]) / qTS.link.discount(dividendDates[i]);

               var netProcess = new BlackScholesMertonProcess(new Handle<Quote>(new SimpleQuote(netSpot)), qTS, rTS, volTS);
               var netOption = new VanillaOption(payoff, exercise);
               netOption.setPricingEngine(new AnalyticEuropeanEngine(netProcess));
               return netOption.NPV();
            };

            Func<SimpleQuote, double, double> slope = (quote, h) =>
            {
               double x = quote.value();
               quote.setValue(x + h);
               double up = reference();
               quote.setValue(x - h);
               double down = reference();
               quote.setValue(x);
               return (up - down) / (2 * h);
            };

            double value = reference();
            var expected = new Dictionary<string, double>
            {
               ["value"] = value,
               ["delta"] = slope(spot, 1e-2),
               ["rho"] = slope(rRate, 1e-5),
               ["vega"] = slope(vol, 1e-5)
            };
            spot.setValue(s + 1e-2);
            double valueUp = reference();
            spot.setValue(s - 1e-2);
            double valueDown = reference();
            spot.setValue(s);
            expected["gamma"] = (valueUp - 2 * value + valueDown) / 1e-4;

            Settings.setEvaluationDate(today + 1);
            double tomorrow = reference();
            Settings.setEvaluationDate(today - 1);
            double yesterday = reference();
            Settings.setEvaluationDate(today);
            expected["theta"] = (tomorrow - yesterday) / dc.yearFraction(today - 1, today + 1);

            var calculated = new Dictionary<string, double>
            {
               ["value"] = option.NPV(),
               ["delta"] = option.delta(),
               ["gamma"] = option.gamma(),
               ["theta"] = option.theta(),
               ["rho"] = option.rho(),
               ["vega"] = option.vega()
            };

            var failures = new List<string>();
            if (Math.Abs(calculated["value"] - expectedValue) > 5e-5)
               failures.Add("value: calculated " + calculated["value"] + ", expected " + expectedValue);
            foreach (KeyValuePair<string, double> it in expected)
            {
               double tolerance = it.Key == "value" ? 1e-10 : 1e-5;
               double error = it.Key == "value"
                              ? Math.Abs(calculated[it.Key] - it.Value)
                              : Utilities.relativeError(it.Value, calculated[it.Key], s);
               if (!(error <= tolerance))
                  failures.Add(it.Key + ": calculated " + calculated[it.Key] + ", expected " + it.Value + ", error " + error);
            }

            // implied volatility relies on the same engine
            double impliedVol = option.impliedVolatility(value, process, 1e-8);
            if (Math.Abs(impliedVol - v) > 1e-6)
               failures.Add("implied volatility: calculated " + impliedVol + ", expected " + v);

            QAssert.IsTrue(failures.Count == 0, type + " with cash dividends and dividend yield:\n" + string.Join("\n", failures));
         }
      }

      // Reference pg. 253 - Hull - Options, Futures, and Other Derivatives 5th ed
      // Exercise 12.8
      // Doesn't quite work.  Need to deal with date conventions
      private void testEuropeanKnownValue()
      {
         // Testing dividend European option values with known value...
         using (SavedSettings backup = new SavedSettings())
         {
            double tolerance = 1.0e-2;
            double expected = 3.67;

            DayCounter dc = new Actual360();
            Date today = Date.Today;
            Settings.setEvaluationDate(today);

            SimpleQuote spot = new SimpleQuote(0.0);
            SimpleQuote qRate = new SimpleQuote(0.0);
            Handle<YieldTermStructure> qTS = new Handle<YieldTermStructure>(Utilities.flatRate(qRate, dc));
            SimpleQuote rRate = new SimpleQuote(0.0);
            Handle<YieldTermStructure> rTS = new Handle<YieldTermStructure>(Utilities.flatRate(rRate, dc));
            SimpleQuote vol = new SimpleQuote(0.0);
            Handle<BlackVolTermStructure> volTS = new Handle<BlackVolTermStructure>(Utilities.flatVol(vol, dc));

            Date exDate = today + new Period(6, TimeUnit.Months);
            Exercise exercise = new EuropeanExercise(exDate);

            List<Date> dividendDates = new List<Date>();
            List<double> dividends = new List<double>();
            dividendDates.Add(today + new Period(2, TimeUnit.Months));
            dividends.Add(0.50);
            dividendDates.Add(today + new Period(5, TimeUnit.Months));
            dividends.Add(0.50);

            StrikedTypePayoff payoff = new PlainVanillaPayoff(Option.Type.Call, 40.0);

            BlackScholesMertonProcess stochProcess = new BlackScholesMertonProcess(new Handle<Quote>(spot),
                                                                                   qTS, rTS, volTS);

            IPricingEngine engine = new AnalyticDividendEuropeanEngine(stochProcess);

            DividendVanillaOption option = new DividendVanillaOption(payoff, exercise, dividendDates, dividends);
            option.setPricingEngine(engine);

            double u = 40.0;
            double q = 0.0, r = 0.09;
            double v = 0.30;
            spot.setValue(u);
            qRate.setValue(q);
            rRate.setValue(r);
            vol.setValue(v);

            double calculated = option.NPV();
            double error = Math.Abs(calculated - expected);
            if (error > tolerance)
            {
               REPORT_FAILURE("value start limit",
                              payoff, exercise,
                              u, q, r, today, v,
                              expected, calculated,
                              error, tolerance);
            }
         }
      }

      [Fact]
      public void testEuropeanStartLimit()
      {
         // Testing dividend European option with a dividend on today's date...
         using (SavedSettings backup = new SavedSettings())
         {
            double tolerance = 1.0e-5;
            double dividendValue = 10.0;

            Option.Type[] types = { Option.Type.Call, Option.Type.Put };
            double[] strikes = { 50.0, 99.5, 100.0, 100.5, 150.0 };
            double[] underlyings = { 100.0 };
            double[] qRates = { 0.00, 0.10, 0.30 };
            double[] rRates = { 0.01, 0.05, 0.15 };
            int[] lengths = { 1, 2 };
            double[] vols = { 0.05, 0.20, 0.70 };

            DayCounter dc = new Actual360();
            Date today = Date.Today;
            Settings.setEvaluationDate(today);

            SimpleQuote spot = new SimpleQuote(0.0);
            SimpleQuote qRate = new SimpleQuote(0.0);
            Handle<YieldTermStructure> qTS = new Handle<YieldTermStructure>(Utilities.flatRate(qRate, dc));
            SimpleQuote rRate = new SimpleQuote(0.0);
            Handle<YieldTermStructure> rTS = new Handle<YieldTermStructure>(Utilities.flatRate(rRate, dc));
            SimpleQuote vol = new SimpleQuote(0.0);
            Handle<BlackVolTermStructure> volTS = new Handle<BlackVolTermStructure>(Utilities.flatVol(vol, dc));

            for (int i = 0; i < types.Length; i++)
            {
               for (int j = 0; j < strikes.Length; j++)
               {
                  for (int k = 0; k < lengths.Length; k++)
                  {
                     Date exDate = today + new Period(lengths[k], TimeUnit.Years);
                     Exercise exercise = new EuropeanExercise(exDate);

                     List<Date> dividendDates = new List<Date>();
                     List<double> dividends = new List<double>();
                     dividendDates.Add(today);
                     dividends.Add(dividendValue);

                     StrikedTypePayoff payoff = new PlainVanillaPayoff(types[i], strikes[j]);

                     BlackScholesMertonProcess stochProcess = new BlackScholesMertonProcess(new Handle<Quote>(spot),
                                                                                            qTS, rTS, volTS);

                     IPricingEngine engine = new AnalyticDividendEuropeanEngine(stochProcess);

                     IPricingEngine ref_engine = new AnalyticEuropeanEngine(stochProcess);

                     DividendVanillaOption option = new DividendVanillaOption(payoff, exercise, dividendDates, dividends);
                     option.setPricingEngine(engine);

                     VanillaOption ref_option = new VanillaOption(payoff, exercise);
                     ref_option.setPricingEngine(ref_engine);

                     for (int l = 0; l < underlyings.Length; l++)
                     {
                        for (int m = 0; m < qRates.Length; m++)
                        {
                           for (int n = 0; n < rRates.Length; n++)
                           {
                              for (int p = 0; p < vols.Length; p++)
                              {
                                 double u = underlyings[l];
                                 double q = qRates[m],
                                        r = rRates[n];
                                 double v = vols[p];
                                 spot.setValue(u);
                                 qRate.setValue(q);
                                 rRate.setValue(r);
                                 vol.setValue(v);

                                 double calculated = option.NPV();
                                 spot.setValue(u - dividendValue);
                                 double expected = ref_option.NPV();
                                 double error = Math.Abs(calculated - expected);
                                 if (error > tolerance)
                                 {
                                    REPORT_FAILURE("value", payoff, exercise,
                                                   u, q, r, today, v,
                                                   expected, calculated,
                                                   error, tolerance);
                                 }
                              }
                           }
                        }
                     }
                  }
               }
            }
         }
      }

      [Fact]
      public void testEuropeanGreeks()
      {
         // Testing dividend European option greeks...
         using (SavedSettings backup = new SavedSettings())
         {
            Dictionary<string, double> calculated = new Dictionary<string, double>(),
            expected = new Dictionary<string, double>(),
            tolerance = new Dictionary<string, double>();
            tolerance["delta"] = 1.0e-5;
            tolerance["gamma"] = 1.0e-5;
            tolerance["theta"] = 1.0e-5;
            tolerance["rho"] = 1.0e-5;
            tolerance["vega"] = 1.0e-5;

            Option.Type[] types = { Option.Type.Call, Option.Type.Put };
            double[] strikes = { 50.0, 99.5, 100.0, 100.5, 150.0 };
            double[] underlyings = { 100.0 };
            double[] qRates = { 0.00, 0.10, 0.30 };
            double[] rRates = { 0.01, 0.05, 0.15 };
            int[] lengths = { 1, 2 };
            double[] vols = { 0.05, 0.20, 0.40 };

            DayCounter dc = new Actual360();
            Date today = Date.Today;
            Settings.setEvaluationDate(today);

            SimpleQuote spot = new SimpleQuote(0.0);
            SimpleQuote qRate = new SimpleQuote(0.0);
            Handle<YieldTermStructure> qTS = new Handle<YieldTermStructure>(Utilities.flatRate(qRate, dc));
            SimpleQuote rRate = new SimpleQuote(0.0);
            Handle<YieldTermStructure> rTS = new Handle<YieldTermStructure>(Utilities.flatRate(rRate, dc));
            SimpleQuote vol = new SimpleQuote(0.0);
            Handle<BlackVolTermStructure> volTS = new Handle<BlackVolTermStructure>(Utilities.flatVol(vol, dc));

            for (int i = 0; i < types.Length; i++)
            {
               for (int j = 0; j < strikes.Length; j++)
               {
                  for (int k = 0; k < lengths.Length; k++)
                  {
                     Date exDate = today + new Period(lengths[k], TimeUnit.Years);
                     Exercise exercise = new EuropeanExercise(exDate);

                     List<Date> dividendDates = new List<Date>();
                     List<double> dividends = new List<double>();
                     for (Date d = today + new Period(3, TimeUnit.Months);
                          d < exercise.lastDate();
                          d += new Period(6, TimeUnit.Months))
                     {
                        dividendDates.Add(d);
                        dividends.Add(5.0);
                     }

                     StrikedTypePayoff payoff = new PlainVanillaPayoff(types[i], strikes[j]);

                     BlackScholesMertonProcess stochProcess = new BlackScholesMertonProcess(new Handle<Quote>(spot),
                                                                                            qTS, rTS, volTS);

                     IPricingEngine engine = new AnalyticDividendEuropeanEngine(stochProcess);

                     DividendVanillaOption option = new DividendVanillaOption(payoff, exercise, dividendDates,
                                                                              dividends);
                     option.setPricingEngine(engine);

                     for (int l = 0; l < underlyings.Length; l++)
                     {
                        for (int m = 0; m < qRates.Length; m++)
                        {
                           for (int n = 0; n < rRates.Length; n++)
                           {
                              for (int p = 0; p < vols.Length; p++)
                              {
                                 double u = underlyings[l];
                                 double q = qRates[m],
                                        r = rRates[n];
                                 double v = vols[p];
                                 spot.setValue(u);
                                 qRate.setValue(q);
                                 rRate.setValue(r);
                                 vol.setValue(v);

                                 double value = option.NPV();
                                 calculated["delta"] = option.delta();
                                 calculated["gamma"] = option.gamma();
                                 calculated["theta"] = option.theta();
                                 calculated["rho"] = option.rho();
                                 calculated["vega"] = option.vega();

                                 if (value > spot.value() * 1.0e-5)
                                 {
                                    // perturb spot and get delta and gamma
                                    double du = u * 1.0e-4;
                                    spot.setValue(u + du);
                                    double value_p = option.NPV(),
                                           delta_p = option.delta();
                                    spot.setValue(u - du);
                                    double value_m = option.NPV(),
                                           delta_m = option.delta();
                                    spot.setValue(u);
                                    expected["delta"] = (value_p - value_m) / (2 * du);
                                    expected["gamma"] = (delta_p - delta_m) / (2 * du);

                                    // perturb risk-free rate and get rho
                                    double dr = r * 1.0e-4;
                                    rRate.setValue(r + dr);
                                    value_p = option.NPV();
                                    rRate.setValue(r - dr);
                                    value_m = option.NPV();
                                    rRate.setValue(r);
                                    expected["rho"] = (value_p - value_m) / (2 * dr);

                                    // perturb volatility and get vega
                                    double dv = v * 1.0e-4;
                                    vol.setValue(v + dv);
                                    value_p = option.NPV();
                                    vol.setValue(v - dv);
                                    value_m = option.NPV();
                                    vol.setValue(v);
                                    expected["vega"] = (value_p - value_m) / (2 * dv);

                                    // perturb date and get theta
                                    double dT = dc.yearFraction(today - 1, today + 1);
                                    Settings.setEvaluationDate(today - 1);
                                    value_m = option.NPV();
                                    Settings.setEvaluationDate(today + 1);
                                    value_p = option.NPV();
                                    Settings.setEvaluationDate(today);
                                    expected["theta"] = (value_p - value_m) / dT;

                                    // compare
                                    foreach (KeyValuePair<string, double> it in calculated)
                                    {
                                       string greek = it.Key;
                                       double expct = expected[greek],
                                              calcl = calculated[greek],
                                              tol = tolerance[greek];
                                       double error = Utilities.relativeError(expct, calcl, u);
                                       if (error > tol)
                                       {
                                          REPORT_FAILURE(greek, payoff, exercise,
                                                         u, q, r, today, v,
                                                         expct, calcl, error, tol);
                                       }
                                    }
                                 }
                              }
                           }
                        }
                     }
                  }
               }
            }
         }
      }

      [Fact]
      public void testFdEuropeanValues()
      {
         // Testing finite-difference dividend European option values...
         using (SavedSettings backup = new SavedSettings())
         {
            double tolerance = 1.0e-2;
            int gridPoints = 300;
            int timeSteps = 40;

            Option.Type[] types = { Option.Type.Call, Option.Type.Put };
            double[] strikes = { 50.0, 99.5, 100.0, 100.5, 150.0 };
            double[] underlyings = { 100.0 };
            // Rate qRates[] = { 0.00, 0.10, 0.30 };
            // Analytic dividend may not be handling q correctly
            double[] qRates = { 0.00 };
            double[] rRates = { 0.01, 0.05, 0.15 };
            int[] lengths = { 1, 2 };
            double[] vols = { 0.05, 0.20, 0.40 };

            DayCounter dc = new Actual360();
            Date today = Date.Today;
            Settings.setEvaluationDate(today);

            SimpleQuote spot = new SimpleQuote(0.0);
            SimpleQuote qRate = new SimpleQuote(0.0);
            Handle<YieldTermStructure> qTS = new Handle<YieldTermStructure>(Utilities.flatRate(qRate, dc));
            SimpleQuote rRate = new SimpleQuote(0.0);
            Handle<YieldTermStructure> rTS = new Handle<YieldTermStructure>(Utilities.flatRate(rRate, dc));
            SimpleQuote vol = new SimpleQuote(0.0);
            Handle<BlackVolTermStructure> volTS = new Handle<BlackVolTermStructure>(Utilities.flatVol(vol, dc));

            for (int i = 0; i < types.Length; i++)
            {
               for (int j = 0; j < strikes.Length; j++)
               {
                  for (int k = 0; k < lengths.Length; k++)
                  {
                     Date exDate = today + new Period(lengths[k], TimeUnit.Years);
                     Exercise exercise = new EuropeanExercise(exDate);

                     List<Date> dividendDates = new List<Date>();
                     List<double> dividends = new List<double>();
                     for (Date d = today + new Period(3, TimeUnit.Months);
                          d < exercise.lastDate();
                          d += new Period(6, TimeUnit.Months))
                     {
                        dividendDates.Add(d);
                        dividends.Add(5.0);
                     }

                     StrikedTypePayoff payoff = new PlainVanillaPayoff(types[i], strikes[j]);

                     BlackScholesMertonProcess stochProcess = new BlackScholesMertonProcess(new Handle<Quote>(spot),
                                                                                            qTS, rTS, volTS);

                     IPricingEngine engine = new FDDividendEuropeanEngine(stochProcess, timeSteps, gridPoints);

                     IPricingEngine ref_engine = new AnalyticDividendEuropeanEngine(stochProcess);

                     DividendVanillaOption option = new DividendVanillaOption(payoff, exercise, dividendDates, dividends);
                     option.setPricingEngine(engine);

                     DividendVanillaOption ref_option = new DividendVanillaOption(payoff, exercise, dividendDates, dividends);
                     ref_option.setPricingEngine(ref_engine);

                     for (int l = 0; l < underlyings.Length; l++)
                     {
                        for (int m = 0; m < qRates.Length; m++)
                        {
                           for (int n = 0; n < rRates.Length; n++)
                           {
                              for (int p = 0; p < vols.Length; p++)
                              {
                                 double u = underlyings[l];
                                 double q = qRates[m],
                                        r = rRates[n];
                                 double v = vols[p];
                                 spot.setValue(u);
                                 qRate.setValue(q);
                                 rRate.setValue(r);
                                 vol.setValue(v);
                                 // FLOATING_POINT_EXCEPTION
                                 double calculated = option.NPV();
                                 if (calculated > spot.value() * 1.0e-5)
                                 {
                                    double expected = ref_option.NPV();
                                    double error = Math.Abs(calculated - expected);
                                    if (error > tolerance)
                                    {
                                       REPORT_FAILURE("value", payoff, exercise,
                                                      u, q, r, today, v,
                                                      expected, calculated,
                                                      error, tolerance);
                                    }
                                 }
                              }
                           }
                        }
                     }
                  }
               }
            }
         }
      }

      [Fact]
      public void testFdEuropeanGreeks()
      {
         // Testing finite-differences dividend European option greeks...
         using (SavedSettings backup = new SavedSettings())
         {
            Date today = Date.Today;
            Settings.setEvaluationDate(today);
            int[] lengths = { 1, 2 };

            for (int i = 0; i < lengths.Length; i++)
            {
               Date exDate = today + new Period(lengths[i], TimeUnit.Years);
               Exercise exercise = new EuropeanExercise(exDate);
               testFdGreeks<FDDividendEuropeanEngine>(today, exercise);
            }
         }
      }

      [Fact]
      public void testFdAmericanGreeks()
      {
         // Testing finite-differences dividend American option greeks...
         using (SavedSettings backup = new SavedSettings())
         {
            Date today = Date.Today;
            Settings.setEvaluationDate(today);
            int[] lengths = { 1, 2 };

            for (int i = 0; i < lengths.Length; i++)
            {
               Date exDate = today + new Period(lengths[i], TimeUnit.Years);
               Exercise exercise = new AmericanExercise(exDate);
               testFdGreeks<FDDividendAmericanEngine>(today, exercise);
            }
         }
      }

      [Fact]
      public void testFdEuropeanDegenerate()
      {
         // Testing degenerate finite-differences dividend European option...
         using (SavedSettings backup = new SavedSettings())
         {
            Date today = new Date(27, Month.February, 2005);
            Settings.setEvaluationDate(today);
            Date exDate = new Date(13, Month.April, 2005);

            Exercise exercise = new EuropeanExercise(exDate);

            testFdDegenerate<FDDividendEuropeanEngine>(today, exercise);
         }
      }

      [Fact]
      public void testFdAmericanDegenerate()
      {
         // Testing degenerate finite-differences dividend American option...
         using (SavedSettings backup = new SavedSettings())
         {
            Date today = new Date(27, Month.February, 2005);
            Settings.setEvaluationDate(today);
            Date exDate = new Date(13, Month.April, 2005);

            Exercise exercise = new AmericanExercise(exDate);

            testFdDegenerate<FDDividendAmericanEngine>(today, exercise);
         }
      }

      // European price in the escrowed dividend model: Black-Scholes on the spot net of the
      // present value of the dividends. AnalyticDividendEuropeanEngine is not used because it
      // does not take the dividend yield into account when discounting the dividends.
      private static VanillaOption escrowedEuropeanOption(StrikedTypePayoff payoff, Date maturity,
                                                          GeneralizedBlackScholesProcess process,
                                                          List<Date> dividendDates, List<double> dividends)
      {
         double spot = process.x0();
         for (int i = 0; i < dividendDates.Count; i++)
            spot -= dividends[i] * process.riskFreeRate().link.discount(dividendDates[i])
                    / process.dividendYield().link.discount(dividendDates[i]);

         var escrowedProcess = new BlackScholesMertonProcess(new Handle<Quote>(new SimpleQuote(spot)),
                                                             process.dividendYield(), process.riskFreeRate(),
                                                             process.blackVolatility());
         var option = new VanillaOption(payoff, new EuropeanExercise(maturity));
         option.setPricingEngine(new AnalyticEuropeanEngine(escrowedProcess));
         return option;
      }

      private static IPricingEngine fdEngine(GeneralizedBlackScholesProcess process, int tGrid, int xGrid,
                                             FdBlackScholesVanillaEngine.CashDividendModel model,
                                             int dampingSteps = 0)
      {
         return new MakeFdBlackScholesVanillaEngine(process)
                .withTGrid(tGrid)
                .withXGrid(xGrid)
                .withDampingSteps(dampingSteps)
                .withCashDividendModel(model)
                .getAsPricingEngine();
      }

      private static BlackScholesMertonProcess flatProcess(Date today, double spot, double q, double r,
                                                           Quote vol, DayCounter dc)
      {
         return new BlackScholesMertonProcess(new Handle<Quote>(new SimpleQuote(spot)),
                                              new Handle<YieldTermStructure>(Utilities.flatRate(today, q, dc)),
                                              new Handle<YieldTermStructure>(Utilities.flatRate(today, r, dc)),
                                              new Handle<BlackVolTermStructure>(Utilities.flatVol(today, vol, dc)));
      }

      private static void checkClose(string what, double calculated, double expected, double tolerance)
      {
         double error = Math.Abs(calculated - expected);
         if (!(error <= tolerance))
            QAssert.Fail("Failed to reproduce " + what
                         + "\n    calculated: " + calculated
                         + "\n    expected:   " + expected
                         + "\n    difference: " + error
                         + "\n    tolerance:  " + tolerance);
      }

      [Theory]
      [InlineData(Option.Type.Put)]
      [InlineData(Option.Type.Call)]
      public void testEscrowedDividendModel(Option.Type type)
      {
         // Testing finite-difference European engine with the escrowed dividend model...
         using (SavedSettings backup = new SavedSettings())
         {
            Date today = new Date(12, Month.October, 2019);
            Settings.setEvaluationDate(today);
            var process = flatProcess(today, 100.0, 0.063, 0.094, new SimpleQuote(0.3), new Actual365Fixed());

            Date maturity = today + new Period(1, TimeUnit.Years);
            var payoff = new PlainVanillaPayoff(type, 100.0);
            var dividendDates = new List<Date> { today + new Period(3, TimeUnit.Months), today + new Period(9, TimeUnit.Months) };
            var dividends = new List<double> { 8.3, 6.8 };

            var reference = escrowedEuropeanOption(payoff, maturity, process, dividendDates, dividends);

            var option = new DividendVanillaOption(payoff, new EuropeanExercise(maturity), dividendDates, dividends);

            // both the builder and the two constructors must honour the dividend model
            const FdBlackScholesVanillaEngine.CashDividendModel escrowed = FdBlackScholesVanillaEngine.CashDividendModel.Escrowed;
            var engines = new List<IPricingEngine>
            {
               fdEngine(process, 50, 200, escrowed, 1),
               new FdBlackScholesVanillaEngine(process, 50, 200, 1, cashDividendModel: escrowed),
               new FdBlackScholesVanillaEngine(process, null, 50, 200, 1, cashDividendModel: escrowed)
            };

            const double tol = 0.0025;
            foreach (IPricingEngine engine in engines)
            {
               option.setPricingEngine(engine);
               checkClose("escrowed European value", option.NPV(), reference.NPV(), tol);
               checkClose("escrowed European delta", option.delta(), reference.delta(), tol);
            }
         }
      }

      [Fact]
      public void testFdEuropeanValuesWithEscrowedDividends()
      {
         // Testing finite-difference European option values with the escrowed dividend model...
         using (SavedSettings backup = new SavedSettings())
         {
            Date today = new Date(12, Month.October, 2019);
            Settings.setEvaluationDate(today);
            DayCounter dc = new Actual360();

            foreach (Option.Type type in new[] { Option.Type.Call, Option.Type.Put })
            foreach (double strike in new[] { 50.0, 99.5, 100.0, 100.5, 150.0 })
            foreach (int length in new[] { 1, 2 })
            {
               Date maturity = today + new Period(length, TimeUnit.Years);
               var dividendDates = new List<Date>();
               var dividends = new List<double>();
               for (Date d = today + new Period(3, TimeUnit.Months); d < maturity; d += new Period(6, TimeUnit.Months))
               {
                  dividendDates.Add(d);
                  dividends.Add(5.0);
               }

               var payoff = new PlainVanillaPayoff(type, strike);
               var option = new DividendVanillaOption(payoff, new EuropeanExercise(maturity), dividendDates, dividends);

               foreach (double q in new[] { 0.00, 0.10, 0.30 })
               foreach (double r in new[] { 0.01, 0.05, 0.15 })
               foreach (double v in new[] { 0.05, 0.20, 0.40 })
               {
                  var process = flatProcess(today, 100.0, q, r, new SimpleQuote(v), dc);
                  option.setPricingEngine(fdEngine(process, 40, 400, FdBlackScholesVanillaEngine.CashDividendModel.Escrowed));
                  double calculated = option.NPV();
                  if (calculated > 100.0 * 1.0e-5)
                  {
                     double expected = escrowedEuropeanOption(payoff, maturity, process, dividendDates, dividends).NPV();
                     double error = Math.Abs(calculated - expected);
                     if (error > 1.0e-2)
                        REPORT_FAILURE("value", payoff, option.exercise(), 100.0, q, r, today, v,
                                       expected, calculated, error, 1.0e-2);
                  }
               }
            }
         }
      }

      [Theory]
      [InlineData(FdBlackScholesVanillaEngine.CashDividendModel.Spot)]
      [InlineData(FdBlackScholesVanillaEngine.CashDividendModel.Escrowed)]
      public void testFdEuropeanWithDividendToday(FdBlackScholesVanillaEngine.CashDividendModel model)
      {
         // Testing finite-differences dividend European option with dividend on today's date...
         using (SavedSettings backup = new SavedSettings())
         {
            Date today = new Date(27, Month.February, 2005);
            Settings.setEvaluationDate(today);
            Date maturity = new Date(13, Month.April, 2005);
            var process = flatProcess(today, 54.625, 0.0, 0.0, new SimpleQuote(0.282922), new Actual360());

            // today's dividend must be taken into account
            var dividendDates = new List<Date> { today };
            var dividends = new List<double> { 1.0 };
            var payoff = new PlainVanillaPayoff(Option.Type.Call, 55.0);

            var option = new DividendVanillaOption(payoff, new EuropeanExercise(maturity), dividendDates, dividends);
            option.setPricingEngine(fdEngine(process, 50, 400, model));

            double expected = escrowedEuropeanOption(payoff, maturity, process, dividendDates, dividends).NPV();
            checkClose("European value with a dividend today", option.NPV(), expected, 1e-4);

            if (model == FdBlackScholesVanillaEngine.CashDividendModel.Spot)
               Assert.Equal("theta not provided", Assert.Throws<ArgumentException>(() => option.theta()).Message);
            else
               option.theta(); // must not throw
         }
      }

      [Theory]
      [InlineData(FdBlackScholesVanillaEngine.CashDividendModel.Spot, false)]
      [InlineData(FdBlackScholesVanillaEngine.CashDividendModel.Spot, true)]
      [InlineData(FdBlackScholesVanillaEngine.CashDividendModel.Escrowed, false)]
      [InlineData(FdBlackScholesVanillaEngine.CashDividendModel.Escrowed, true)]
      public void testFdPastDividendsAreIgnored(FdBlackScholesVanillaEngine.CashDividendModel model, bool futureDividend)
      {
         // Testing that finite-differences engines ignore dividends already paid...
         using (SavedSettings backup = new SavedSettings())
         {
            Date today = new Date(26, Month.October, 2025);
            Settings.setEvaluationDate(today);
            var process = flatProcess(today, 100.0, 0.063, 0.094, new SimpleQuote(0.3), new Actual365Fixed());
            Date maturity = today + 365;

            var dates = new List<Date>();
            var amounts = new List<double>();
            if (futureDividend)
            {
               dates.Add(today + 90);
               amounts.Add(8.3);
            }
            var datesWithPast = new List<Date> { today - 30, today - 1 };
            var amountsWithPast = new List<double> { 6.8, 5.0 };
            datesWithPast.AddRange(dates);
            amountsWithPast.AddRange(amounts);

            var exercises = new List<Exercise>
            {
               new EuropeanExercise(maturity),
               new AmericanExercise(today, maturity),
               new BermudanExercise(new List<Date> { today + 100, today + 200, maturity })
            };

            foreach (Exercise exercise in exercises)
            {
               foreach (Option.Type type in new[] { Option.Type.Call, Option.Type.Put })
               {
                  var payoff = new PlainVanillaPayoff(type, 100.0);
                  var expected = new DividendVanillaOption(payoff, exercise, dates, amounts);
                  var calculated = new DividendVanillaOption(payoff, exercise, datesWithPast, amountsWithPast);
                  expected.setPricingEngine(fdEngine(process, 50, 100, model));
                  calculated.setPricingEngine(fdEngine(process, 50, 100, model));

                  Assert.Equal(expected.NPV(), calculated.NPV());
                  Assert.Equal(expected.delta(), calculated.delta());
                  Assert.Equal(expected.gamma(), calculated.gamma());
                  Assert.Equal(expected.theta(), calculated.theta());
               }
            }
         }
      }

      [Theory]
      [InlineData(0)]
      [InlineData(67)]
      [InlineData(365)]
      public void testZeroStrikeCallWithCashDividends(int dividendDay)
      {
         // Testing zero strike call with cash dividend model...
         using (SavedSettings backup = new SavedSettings())
         {
            Date today = new Date(26, Month.October, 2025);
            Settings.setEvaluationDate(today);
            var process = flatProcess(today, 100.0, 0.063, 0.094, new SimpleQuote(0.3), new Actual365Fixed());
            Date maturity = today + new Period(1, TimeUnit.Years);
            Date dividendDate = today + dividendDay;

            var payoff = new PlainVanillaPayoff(Option.Type.Call, 0.0);
            var dividendDates = new List<Date> { dividendDate };
            var dividends = new List<double> { 5.0 };
            IPricingEngine engine = fdEngine(process, 100, 400, FdBlackScholesVanillaEngine.CashDividendModel.Escrowed);

            YieldTermStructure qTS = process.dividendYield().link;
            YieldTermStructure rTS = process.riskFreeRate().link;
            const double tol = 1e-3;

            var european = new DividendVanillaOption(payoff, new EuropeanExercise(maturity), dividendDates, dividends);
            european.setPricingEngine(engine);
            checkClose("zero strike European call", european.NPV(),
                       process.x0() * qTS.discount(maturity)
                       - 5.0 * rTS.discount(dividendDate) / qTS.discount(dividendDate) * qTS.discount(maturity), tol);

            var american = new DividendVanillaOption(payoff, new AmericanExercise(maturity), dividendDates, dividends);
            american.setPricingEngine(engine);
            checkClose("zero strike American call", american.NPV(), process.x0(), tol);

            // exercising today pays the full spot, not the spot net of the dividends
            var bermudan = new DividendVanillaOption(payoff, new BermudanExercise(new List<Date> { today, maturity }),
                                                     dividendDates, dividends);
            bermudan.setPricingEngine(engine);
            checkClose("zero strike Bermudan call", bermudan.NPV(), process.x0(), tol);
         }
      }

      [Theory]
      [InlineData(Option.Type.Call)]
      [InlineData(Option.Type.Put)]
      public void testAmericanOptionsWithEscrowedDividends(Option.Type type)
      {
         // Testing American option with escrowed dividend model...
         using (SavedSettings backup = new SavedSettings())
         {
            Date today = new Date(26, Month.October, 2025);
            Settings.setEvaluationDate(today);
            DayCounter dc = new Actual365Fixed();
            const double v = 0.3, dividend = 5.0, spot = 100.0;
            var vol = new SimpleQuote(v);
            var process = flatProcess(today, spot, 0.05, 0.15, vol, dc);
            Date maturity = today + new Period(18, TimeUnit.Months);

            foreach (Date dividendDate in new[] { today, new Date(1, Month.January, 2026), new Date(1, Month.January, 2027), maturity })
            {
               var option = new DividendVanillaOption(new PlainVanillaPayoff(type, 95.0), new AmericanExercise(maturity),
                                                      new List<Date> { dividendDate }, new List<double> { dividend });

               vol.setValue(v);
               option.setPricingEngine(fdEngine(process, 100, 400, FdBlackScholesVanillaEngine.CashDividendModel.Escrowed));
               double escrowedNPV = option.NPV();

               double scale = (spot - dividend) / spot;
               vol.setValue(Math.Sqrt((v * v * dc.yearFraction(today, dividendDate) * scale * scale
                                       + v * v * dc.yearFraction(dividendDate, maturity)) / dc.yearFraction(today, maturity)));
               option.setPricingEngine(fdEngine(process, 100, 400, FdBlackScholesVanillaEngine.CashDividendModel.Spot));

               checkClose("American " + type + " with a dividend on " + dividendDate, escrowedNPV, option.NPV(), 0.1);
            }
         }
      }

      [Theory]
      [InlineData(Option.Type.Call)]
      [InlineData(Option.Type.Put)]
      public void testBermudanOptionsWithEscrowedDividends(Option.Type type)
      {
         // Testing Bermudan option with escrowed dividend model...
         using (SavedSettings backup = new SavedSettings())
         {
            Date today = new Date(26, Month.October, 2025);
            Settings.setEvaluationDate(today);
            var process = flatProcess(today, 100.0, 0.05, 0.10, new SimpleQuote(0.3), new Actual365Fixed());
            Date maturity = today + new Period(6, TimeUnit.Months);
            var payoff = new PlainVanillaPayoff(type, 95.0);
            var dividendDates = new List<Date> { today + new Period(2, TimeUnit.Months), today + new Period(5, TimeUnit.Months) };
            var dividends = new List<double> { 5.0, 4.0 };
            IPricingEngine engine = fdEngine(process, 100, 400, FdBlackScholesVanillaEngine.CashDividendModel.Escrowed);

            Func<Exercise, double> price = exercise =>
            {
               var option = new DividendVanillaOption(payoff, exercise, dividendDates, dividends);
               option.setPricingEngine(engine);
               return option.NPV();
            };

            // exercise at maturity only is a European option
            double european = escrowedEuropeanOption(payoff, maturity, process, dividendDates, dividends).NPV();
            checkClose("Bermudan option with one exercise date",
                       price(new BermudanExercise(new List<Date> { maturity })), european, 1e-2);

            // daily exercise is close to an American option
            var allDates = new List<Date>();
            for (Date d = today; d <= maturity; d += 1)
               allDates.Add(d);
            double american = price(new AmericanExercise(today, maturity));
            checkClose("Bermudan option with daily exercise", price(new BermudanExercise(allDates)), american, 1e-2);

            // the call is worth exercising just before a dividend is paid, the put just after the last one
            Date early = type == Option.Type.Call ? dividendDates[0] : dividendDates[1] + 1;
            double bermudan = price(new BermudanExercise(new List<Date> { early, maturity }));
            QAssert.IsTrue(bermudan > european + 0.05 && bermudan < american,
                           "Bermudan " + type + " value " + bermudan + " not between the European value " + european
                           + " and the American value " + american);
         }
      }

      [Fact]
      public void testEscrowedDividendAdjustmentInvariance()
      {
         // Testing escrowed dividend model with past and unsorted dividends...
         using (SavedSettings backup = new SavedSettings())
         {
            Date today = new Date(26, Month.October, 2025);
            Settings.setEvaluationDate(today);
            var process = flatProcess(today, 100.0, 0.05, 0.10, new SimpleQuote(0.3), new Actual365Fixed());
            Date maturity = today + new Period(1, TimeUnit.Years);
            Date first = today + 100, second = today + 200;

            foreach (Exercise exercise in new Exercise[]
               {
                  new EuropeanExercise(maturity),
                  new AmericanExercise(today, maturity),
                  new BermudanExercise(new List<Date> { today + 99, today + 199, maturity })
               })
            {
               var expected = new DividendVanillaOption(new PlainVanillaPayoff(Option.Type.Call, 90.0), exercise,
                                                        new List<Date> { first, second }, new List<double> { 5.0, 3.0 });
               var calculated = new DividendVanillaOption(new PlainVanillaPayoff(Option.Type.Call, 90.0), exercise,
                                                          new List<Date> { second, today - 30, first }, new List<double> { 3.0, 7.0, 5.0 });
               IPricingEngine engine = fdEngine(process, 50, 200, FdBlackScholesVanillaEngine.CashDividendModel.Escrowed);
               expected.setPricingEngine(engine);
               double expectedNPV = expected.NPV();
               calculated.setPricingEngine(engine);
               checkClose("value with past and unsorted dividends", calculated.NPV(), expectedNPV, 1e-10);
            }
         }
      }

      [Fact]
      public void testEscrowedDividendModelFailures()
      {
         // Testing the cases refused by the escrowed dividend model...
         using (SavedSettings backup = new SavedSettings())
         {
            Date today = new Date(26, Month.October, 2025);
            Settings.setEvaluationDate(today);
            DayCounter dc = new Actual365Fixed();
            var process = flatProcess(today, 100.0, 0.05, 0.10, new SimpleQuote(0.3), dc);
            Date maturity = today + new Period(1, TimeUnit.Years);
            var payoff = new PlainVanillaPayoff(Option.Type.Call, 100.0);

            var quantoHelper = new FdmQuantoHelper(Utilities.flatRate(today, 0.10, dc), Utilities.flatRate(today, 0.02, dc),
                                                   Utilities.flatVol(today, 0.1, dc), 0.3, 1.0);
            var option = new DividendVanillaOption(payoff, new EuropeanExercise(maturity),
                                                   new List<Date> { today + 100 }, new List<double> { 5.0 });
            option.setPricingEngine(new MakeFdBlackScholesVanillaEngine(process)
                                    .withQuantoHelper(quantoHelper)
                                    .withCashDividendModel(FdBlackScholesVanillaEngine.CashDividendModel.Escrowed)
                                    .getAsPricingEngine());
            Assert.Equal("Escrowed dividend model is not supported for Quanto-Options",
                         Assert.Throws<ArgumentException>(() => option.NPV()).Message);

            var tooLarge = new DividendVanillaOption(payoff, new EuropeanExercise(maturity),
                                                     new List<Date> { today + 100 }, new List<double> { 150.0 });
            tooLarge.setPricingEngine(fdEngine(process, 50, 100, FdBlackScholesVanillaEngine.CashDividendModel.Escrowed));
            Assert.Equal("spot minus dividends becomes negative",
                         Assert.Throws<ArgumentException>(() => tooLarge.NPV()).Message);
         }
      }
   }
}

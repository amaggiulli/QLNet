/*
 Copyright (C) 2009 Philippe Real (ph_real@hotmail.com)
 Copyright (C) 2008-2025 Andrea Maggiulli (a.maggiulli@gmail.com)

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
using System.Collections.Generic;
using System.Linq;
using Xunit;
using QLNet;

namespace TestSuite
{
   [Collection("QLNet CI Tests")]
   public class T_AsianOptions
   {
      private readonly Date today_ = new(16, 09, 2015);

      internal void REPORT_FAILURE(string greekName, Average.Type averageType,
                                 double? runningAccumulator, int? pastFixings,
                                 List<Date> fixingDates, StrikedTypePayoff payoff,
                                 Exercise exercise, double s, double q, double r,
                                 Date today, double v, double expected,
                                 double calculated, double tolerance)
      {
         QAssert.Fail(exercise + " "
                      + exercise
                      + " Asian option with "
                      + averageType + " and "
                      + payoff + " payoff:\n"
                      + "    running variable: "
                      + runningAccumulator + "\n"
                      + "    past fixings:     "
                      + pastFixings + "\n"
                      + "    future fixings:   " + fixingDates.Count() + "\n"
                      + "    underlying value: " + s + "\n"
                      + "    strike:           " + payoff.strike() + "\n"
                      + "    dividend yield:   " + q + "\n"
                      + "    risk-free rate:   " + r + "\n"
                      + "    reference date:   " + today + "\n"
                      + "    maturity:         " + exercise.lastDate() + "\n"
                      + "    volatility:       " + v + "\n\n"
                      + "    expected   " + greekName + ": " + expected + "\n"
                      + "    calculated " + greekName + ": " + calculated + "\n"
                      + "    error:            " + Math.Abs(expected - calculated)
                      + "\n"
                      + "    tolerance:        " + tolerance);
      }

      public string averageTypeToString(Average.Type averageType)
      {

         if (averageType == Average.Type.Geometric)
            return "Geometric Averaging";
         else if (averageType == Average.Type.Arithmetic)
            return "Arithmetic Averaging";
         else
            Utils.QL_FAIL("unknown averaging");

         return String.Empty;
      }

      public struct DiscreteAverageData(
         Option.Type Type,
         double Underlying,
         double Strike,
         double DividendYield,
         double RiskFreeRate,
         double First,
         double Length,
         int Fixings,
         double Volatility,
         bool ControlVariate,
         double Result)
      {
         public Option.Type type = Type;
         public double underlying = Underlying;
         public double strike = Strike;
         public double dividendYield = DividendYield;
         public double riskFreeRate = RiskFreeRate;
         public double first = First;
         public double length = Length;
         public int fixings = Fixings;
         public double volatility = Volatility;
         public bool controlVariate = ControlVariate;
         public double result = Result;
      }

      public struct ContinuousAverageData(
         Option.Type Type,
         double Spot,
         double CurrentAverage,
         double Strike,
         double DividendYield,
         double RiskFreeRate,
         double Volatility,
         int Length,
         double Elapsed,
         double Result)
      {
         public Option.Type type = Type;
         public double spot = Spot;
         public double currentAverage = CurrentAverage;
         public double strike = Strike;
         public double dividendYield = DividendYield;
         public double riskFreeRate = RiskFreeRate;
         public double volatility = Volatility;
         public int length = Length;
         public double elapsed = Elapsed;
         public double result = Result;
      }

      public struct DiscreteAverageDataTermStructure (
            Option.Type Type,
            double Underlying,
            double Strike,
            double B,
            double RiskFreeRate,
            double First,
            double Expiry,
            int Fixing,
            double Volatility,
            string Slope,
            double Result)
      {
         public Option.Type type = Type;
         public double underlying = Underlying;
         public double strike = Strike;
         public double b = B;
         public double riskFreeRate = RiskFreeRate;
         public double first = First; // t1
         public double expiry= Expiry;
         public int fixings = Fixing;
         public double volatility = Volatility;
         public string slope = Slope;
         public double result = Result;
      }

      public struct VecerData (
         double Spot,
         double RiskFreeRate,
         double Volatility,
         double Strike,
         int Length,
         double Result,
         double Tolerance)
      {
         public double spot = Spot;
         public double riskFreeRate = RiskFreeRate;
         public double volatility = Volatility;
         public double strike = Strike;
         public int length = Length;
         public double result = Result;
         public double tolerance = Tolerance;
      }


      [Fact]
      public void testAnalyticContinuousGeometricAveragePrice()
      {
         // Testing analytic continuous geometric average-price Asians
         // data from "Option Pricing Formulas", Haug, pag.96-97

         DayCounter dc = new Actual360();
         Date today = Date.Today;

         SimpleQuote spot = new SimpleQuote(80.0);
         SimpleQuote qRate = new SimpleQuote(-0.03);
         YieldTermStructure qTS = Utilities.flatRate(today, qRate, dc);
         SimpleQuote rRate = new SimpleQuote(0.05);
         YieldTermStructure rTS = Utilities.flatRate(today, rRate, dc);
         SimpleQuote vol = new SimpleQuote(0.20);
         BlackVolTermStructure volTS = Utilities.flatVol(today, vol, dc);

         BlackScholesMertonProcess stochProcess = new
         BlackScholesMertonProcess(new Handle<Quote>(spot),
                                   new Handle<YieldTermStructure>(qTS),
                                   new Handle<YieldTermStructure>(rTS),
                                   new Handle<BlackVolTermStructure>(volTS));

         IPricingEngine engine = new
         AnalyticContinuousGeometricAveragePriceAsianEngine(stochProcess);

         Average.Type averageType = Average.Type.Geometric;
         Option.Type type = Option.Type.Put;
         double strike = 85.0;
         Date exerciseDate = today + 90;

         int? pastFixings = null;
         double? runningAccumulator = null;

         StrikedTypePayoff payoff = new PlainVanillaPayoff(type, strike);

         Exercise exercise = new EuropeanExercise(exerciseDate);

         ContinuousAveragingAsianOption option = new ContinuousAveragingAsianOption(averageType, payoff, exercise);
         option.setPricingEngine(engine);

         double calculated = option.NPV();
         double expected = 4.6922;
         double tolerance = 1.0e-4;
         if (Math.Abs(calculated - expected) > tolerance)
         {
            REPORT_FAILURE("value", averageType, runningAccumulator, pastFixings,
                           new List<Date>(), payoff, exercise, spot.value(),
                           qRate.value(), rRate.value(), today,
                           vol.value(), expected, calculated, tolerance);
         }

         // trying to approximate the continuous version with the discrete version
         runningAccumulator = 1.0;
         pastFixings = 0;
         List<Date> fixingDates = new InitializedList<Date>(exerciseDate - today + 1);
         for (int i = 0; i < fixingDates.Count; i++)
         {
            fixingDates[i] = today + i;
         }
         IPricingEngine engine2 = new AnalyticDiscreteGeometricAveragePriceAsianEngine(stochProcess);

         DiscreteAveragingAsianOption option2 = new DiscreteAveragingAsianOption(averageType, runningAccumulator,
                                                                                 pastFixings, fixingDates, payoff, exercise);

         option2.setPricingEngine(engine2);

         calculated = option2.NPV();
         tolerance = 3.0e-3;
         if (Math.Abs(calculated - expected) > tolerance)
         {
            REPORT_FAILURE("value", averageType, runningAccumulator, pastFixings,
                           fixingDates, payoff, exercise, spot.value(),
                           qRate.value(), rRate.value(), today,
                           vol.value(), expected, calculated, tolerance);
         }

      }

      [Fact]
      public void testAnalyticContinuousGeometricAveragePriceGreeks()
      {
         // Testing analytic continuous geometric average-price Asian greeks
         using (SavedSettings backup = new SavedSettings())
         {
            Dictionary<string, double> calculated, expected, tolerance;
            calculated = new Dictionary<string, double>(6);
            expected = new Dictionary<string, double>(6);
            tolerance = new Dictionary<string, double>(6);
            tolerance["delta"]  = 1.0e-5;
            tolerance["gamma"]  = 1.0e-5;
            tolerance["theta"]  = 1.0e-5;
            tolerance["rho"]    = 1.0e-5;
            tolerance["divRho"] = 1.0e-5;
            tolerance["vega"]   = 1.0e-5;

            Option.Type[] types = { Option.Type.Call, Option.Type.Put };
            double[] underlyings = { 100.0 };
            double[] strikes = { 90.0, 100.0, 110.0 };
            double[] qRates = { 0.04, 0.05, 0.06 };
            double[] rRates = { 0.01, 0.05, 0.15 };
            int[] lengths = { 1, 2 };
            double[] vols = { 0.11, 0.50, 1.20 };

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

            BlackScholesMertonProcess process = new BlackScholesMertonProcess(new Handle<Quote>(spot), qTS, rTS, volTS);

            for (int i = 0; i < types.Length; i++)
            {
               for (int j = 0; j < strikes.Length; j++)
               {
                  for (int k = 0; k < lengths.Length; k++)
                  {

                     EuropeanExercise maturity = new EuropeanExercise(today + new Period(lengths[k], TimeUnit.Years));
                     PlainVanillaPayoff payoff = new PlainVanillaPayoff(types[i], strikes[j]);

                     IPricingEngine engine = new AnalyticContinuousGeometricAveragePriceAsianEngine(process);

                     ContinuousAveragingAsianOption option = new ContinuousAveragingAsianOption(Average.Type.Geometric,
                                                                                                payoff, maturity);
                     option.setPricingEngine(engine);

                     int? pastFixings = null;
                     double? runningAverage = null;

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
                                 calculated["divRho"] = option.dividendRho();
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

                                    // perturb rates and get rho and dividend rho
                                    double dr = r * 1.0e-4;
                                    rRate.setValue(r + dr);
                                    value_p = option.NPV();
                                    rRate.setValue(r - dr);
                                    value_m = option.NPV();
                                    rRate.setValue(r);
                                    expected["rho"] = (value_p - value_m) / (2 * dr);

                                    double dq = q * 1.0e-4;
                                    qRate.setValue(q + dq);
                                    value_p = option.NPV();
                                    qRate.setValue(q - dq);
                                    value_m = option.NPV();
                                    qRate.setValue(q);
                                    expected["divRho"] = (value_p - value_m) / (2 * dq);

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
                                    foreach (KeyValuePair<string, double> kvp in calculated)
                                    {
                                       string greek = kvp.Key;
                                       double expct = expected[greek],
                                              calcl = calculated[greek],
                                              tol = tolerance[greek];
                                       double error = Utilities.relativeError(expct, calcl, u);
                                       if (error > tol)
                                       {
                                          REPORT_FAILURE(greek, Average.Type.Geometric,
                                                         runningAverage, pastFixings,
                                                         new List<Date>(),
                                                         payoff, maturity,
                                                         u, q, r, today, v,
                                                         expct, calcl, tol);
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
      public void testAnalyticDiscreteGeometricAveragePrice()
      {
         // Testing analytic discrete geometric average-price Asians
         // data from "Implementing Derivatives Model",
         // Clewlow, Strickland, p.118-123

         DayCounter dc = new Actual360();
         Date today = Date.Today;

         SimpleQuote spot = new SimpleQuote(100.0);
         SimpleQuote qRate = new SimpleQuote(0.03);
         YieldTermStructure qTS = Utilities.flatRate(today, qRate, dc);
         SimpleQuote rRate = new SimpleQuote(0.06);
         YieldTermStructure rTS = Utilities.flatRate(today, rRate, dc);
         SimpleQuote vol = new SimpleQuote(0.20);
         BlackVolTermStructure volTS = Utilities.flatVol(today, vol, dc);

         BlackScholesMertonProcess stochProcess = new
         BlackScholesMertonProcess(new Handle<Quote>(spot),
                                   new Handle<YieldTermStructure>(qTS),
                                   new Handle<YieldTermStructure>(rTS),
                                   new Handle<BlackVolTermStructure>(volTS));

         IPricingEngine engine = new AnalyticDiscreteGeometricAveragePriceAsianEngine(stochProcess);

         Average.Type averageType = Average.Type.Geometric;
         double runningAccumulator = 1.0;
         int pastFixings = 0;
         int futureFixings = 10;
         Option.Type type = Option.Type.Call;
         double strike = 100.0;
         StrikedTypePayoff payoff = new PlainVanillaPayoff(type, strike);

         Date exerciseDate = today + 360;
         Exercise exercise = new EuropeanExercise(exerciseDate);

         List<Date> fixingDates = new InitializedList<Date>(futureFixings);
         int dt = (int)(360 / futureFixings + 0.5);
         fixingDates[0] = today + dt;
         for (int j = 1; j < futureFixings; j++)
            fixingDates[j] = fixingDates[j - 1] + dt;

         DiscreteAveragingAsianOption option = new DiscreteAveragingAsianOption(averageType, runningAccumulator,
                                                                                pastFixings, fixingDates, payoff, exercise);
         option.setPricingEngine(engine);

         double calculated = option.NPV();
         double expected = 5.3425606635;
         double tolerance = 1e-10;
         if (Math.Abs(calculated - expected) > tolerance)
         {
            REPORT_FAILURE("value", averageType, runningAccumulator, pastFixings,
                           fixingDates, payoff, exercise, spot.value(),
                           qRate.value(), rRate.value(), today,
                           vol.value(), expected, calculated, tolerance);
         }
      }

      [Fact]
      public void testAnalyticDiscreteGeometricAverageStrike()
      {
         // Testing analytic discrete geometric average-strike Asians

         DayCounter dc = new Actual360();
         Date today = Date.Today;

         SimpleQuote spot  = new SimpleQuote(100.0);
         SimpleQuote qRate = new SimpleQuote(0.03);
         YieldTermStructure qTS = Utilities.flatRate(today, qRate, dc);
         SimpleQuote rRate = new SimpleQuote(0.06);
         YieldTermStructure rTS = Utilities.flatRate(today, rRate, dc);
         SimpleQuote vol = new SimpleQuote(0.20);
         BlackVolTermStructure volTS = Utilities.flatVol(today, vol, dc);

         BlackScholesMertonProcess stochProcess = new BlackScholesMertonProcess(new Handle<Quote>(spot),
                                                                                new Handle<YieldTermStructure>(qTS),
                                                                                new Handle<YieldTermStructure>(rTS),
                                                                                new Handle<BlackVolTermStructure>(volTS));

         IPricingEngine engine = new AnalyticDiscreteGeometricAverageStrikeAsianEngine(stochProcess);

         Average.Type averageType = Average.Type.Geometric;
         double runningAccumulator = 1.0;
         int pastFixings = 0;
         int futureFixings = 10;
         Option.Type type = Option.Type.Call;
         double strike = 100.0;
         StrikedTypePayoff payoff = new PlainVanillaPayoff(type, strike);

         Date exerciseDate = today + 360;
         Exercise exercise = new EuropeanExercise(exerciseDate);

         List<Date> fixingDates = new InitializedList<Date>(futureFixings);
         int dt = (int)(360 / futureFixings + 0.5);
         fixingDates[0] = today + dt;
         for (int j = 1; j < futureFixings; j++)
            fixingDates[j] = fixingDates[j - 1] + dt;

         DiscreteAveragingAsianOption option = new DiscreteAveragingAsianOption(averageType, runningAccumulator,
                                                                                pastFixings, fixingDates, payoff, exercise);
         option.setPricingEngine(engine);

         double calculated = option.NPV();
         double expected = 4.97109;
         double tolerance = 1e-5;
         if (Math.Abs(calculated - expected) > tolerance)
         {
            REPORT_FAILURE("value", averageType, runningAccumulator, pastFixings,
                           fixingDates, payoff, exercise, spot.value(),
                           qRate.value(), rRate.value(), today,
                           vol.value(), expected, calculated, tolerance);
         }

      }

      [Fact]
      public void testMCDiscreteGeometricAveragePrice()
      {
         // Testing Monte Carlo discrete geometric average-price Asians
         // data from "Implementing Derivatives Model",
         // Clewlow, Strickland, p.118-123

         DayCounter dc = new Actual360();
         Date today = Date.Today;

         SimpleQuote spot = new SimpleQuote(100.0);
         SimpleQuote qRate = new SimpleQuote(0.03);
         YieldTermStructure qTS = Utilities.flatRate(today, qRate, dc);
         SimpleQuote rRate = new SimpleQuote(0.06);
         YieldTermStructure rTS = Utilities.flatRate(today, rRate, dc);
         SimpleQuote vol = new SimpleQuote(0.20);
         BlackVolTermStructure volTS = Utilities.flatVol(today, vol, dc);

         BlackScholesMertonProcess stochProcess =
            new BlackScholesMertonProcess(new Handle<Quote>(spot),
                                          new Handle<YieldTermStructure>(qTS),
                                          new Handle<YieldTermStructure>(rTS),
                                          new Handle<BlackVolTermStructure>(volTS));

         double tolerance = 4.0e-3;

         IPricingEngine engine =
            new MakeMCDiscreteGeometricAPEngine
         <LowDiscrepancy, Statistics>(stochProcess)
         .withSamples(8191)
         .value();

         Average.Type averageType = Average.Type.Geometric;
         double runningAccumulator = 1.0;
         int pastFixings = 0;
         int futureFixings = 10;
         Option.Type type = Option.Type.Call;
         double strike = 100.0;
         StrikedTypePayoff payoff = new PlainVanillaPayoff(type, strike);

         Date exerciseDate = today + 360;
         Exercise exercise = new EuropeanExercise(exerciseDate);

         List<Date> fixingDates = new InitializedList<Date>(futureFixings);
         int dt = (int)(360 / futureFixings + 0.5);
         fixingDates[0] = today + dt;
         for (int j = 1; j < futureFixings; j++)
            fixingDates[j] = fixingDates[j - 1] + dt;

         DiscreteAveragingAsianOption option =
            new DiscreteAveragingAsianOption(averageType, runningAccumulator,
                                             pastFixings, fixingDates,
                                             payoff, exercise);
         option.setPricingEngine(engine);

         double calculated = option.NPV();

         IPricingEngine engine2 = new AnalyticDiscreteGeometricAveragePriceAsianEngine(stochProcess);
         option.setPricingEngine(engine2);
         double expected = option.NPV();

         if (Math.Abs(calculated - expected) > tolerance)
         {
            REPORT_FAILURE("value", averageType, runningAccumulator, pastFixings,
                           fixingDates, payoff, exercise, spot.value(),
                           qRate.value(), rRate.value(), today,
                           vol.value(), expected, calculated, tolerance);
         }
      }

      private void testDiscreteGeometricAveragePriceHeston(IPricingEngine engine, double[] tol)
      {
         // data from "A Recursive Method for Discretely Monitored Geometric Asian Option
         // Prices", Kim, Kim, Kim & Wee, Bull. Korean Math. Soc. 53, 733-749, 2016
         int[] days = [
           30, 91, 182, 365, 730, 1095,
           30, 91, 182, 365, 730, 1095,
           30, 91, 182, 365, 730, 1095
         ];
         double[] strikes = [
           90, 90, 90, 90, 90, 90,
           100, 100, 100, 100, 100, 100,
           110, 110, 110, 110, 110, 110
         ];

         // Prices from Tables 1, 2 and 3
         double[] prices = [
           10.2732, 10.9554, 11.9916, 13.6950, 16.1773, 18.0146,
           2.4389, 3.7881, 5.2132, 7.2243, 9.9948, 12.0639,
           0.1012, 0.5949, 1.4444, 2.9479, 5.3531, 7.3315
         ];

         DayCounter dc = new Actual365Fixed();
         Settings. setEvaluationDate(today_);


         var spot = new SimpleQuote(100);
         var qRate = new SimpleQuote(0.0);
         var rRate = new SimpleQuote(0.05);

         var v0 = 0.09;

         var type = Option.Type.Call;
         var averageType = Average.Type.Geometric;

         var runningAccumulator = 1.0;
         var pastFixings = 0;

         for (var i=0; i<strikes.Length; i++)
         {
           var strike = strikes[i];
           var day = days[i];
           var expected = prices[i];
           var tolerance = tol[i];

           var futureFixings = (int)Math.Floor(day/7.0);
           List<Date> fixingDates = new InitializedList<Date>(futureFixings);

           var expiryDate = today_ + new Period(day,TimeUnit.Days);

           // I suppose "weekly fixings" roughly means this?
           for (var j=futureFixings-1; j>=0; j--)
           {
               fixingDates[j] = expiryDate - j * 7;
           }

           var europeanExercise = new EuropeanExercise(expiryDate);
           var payoff = new PlainVanillaPayoff(type, strike);

           var  option = new DiscreteAveragingAsianOption(averageType, runningAccumulator, pastFixings,
              fixingDates, payoff, europeanExercise);
           option.setPricingEngine(engine);

           var calculated = option.NPV();

           if (Math.Abs(calculated-expected) > tolerance)
           {
               REPORT_FAILURE("value", averageType, 1.0, (int?)0.0,
                          [], payoff, europeanExercise, spot.value(),
                          qRate.value(), rRate.value(), today_,
                          Math.Sqrt(v0), expected, calculated, tolerance);
           }
         }
      }

      [Fact]
      public void testMCDiscreteGeometricAveragePriceHeston()
      {
         // Testing MC discrete geometric average-price Asians under Heston

         // 30-day options need wider tolerance due to uncertainty around what "weekly
         // fixing" dates mean over a 30-day month!
         double[] tol = [
            4.0e-2, 2.0e-2, 2.0e-2, 4.0e-2, 8.0e-2, 2.0e-1,
            1.0e-1, 4.0e-2, 3.0e-2, 2.0e-2, 9.0e-2, 2.0e-1,
            2.0e-2, 1.0e-2, 2.0e-2, 2.0e-2, 7.0e-2, 2.0e-1
         ];

         DayCounter dc = new Actual365Fixed();
         Settings.setEvaluationDate(today_);

         var spot = new Handle<Quote>(new SimpleQuote(100));
         var qRate = new SimpleQuote(0.0);
         var qTS = Utilities.flatRate(today_, qRate, dc);
         var rRate = new SimpleQuote(0.05);
         var rTS = Utilities.flatRate(today_, rRate, dc);

         var v0 = 0.09;
         var kappa = 1.15;
         var theta = 0.0348;
         var sigma = 0.39;
         var rho = -0.64;

         var hestonProcess = new HestonProcess(new Handle<YieldTermStructure>(rTS), new Handle<YieldTermStructure>(qTS),
               spot, v0, kappa, theta, sigma, rho);

         IPricingEngine engine = new MakeMCDiscreteGeometricAPHestonEngine<LowDiscrepancy, Statistics>(hestonProcess)
               .withSamples(8191)
               .withSeed(43)
               .value();

         testDiscreteGeometricAveragePriceHeston(engine, tol);
      }

      [Fact]
      public void testMCDiscreteArithmeticAveragePriceHeston()
      {
         // "Testing Monte Carlo discrete arithmetic average-price Asians in Heston model

         // data from "A numerical method to price exotic path-dependent
         // options on an underlying described by the Heston stochastic
         // volatility model", Ballestra, Pacelli and Zirilli, Journal
         // of Banking & Finance, 2007 (section 4 - Numerical Results)

         // nb. for Heston, the volatility param below is ignored
         DiscreteAverageData[] cases =
            [new(Option.Type.Call, 120.0, 100.0, 0.0, 0.05, 1.0 / 12.0, 11.0 / 12.0, 12, 0.1, false, 22.50)];

         var vol = 0.3;
         var v0 = vol*vol;
         var kappa = 11.35;
         var theta = 0.022;
         var sigma = 0.618;
         var rho = -0.5;

         DayCounter dc = new Actual360();
         Settings.setEvaluationDate(today_);

         var spot = new SimpleQuote(100.0);
         var qRate = new SimpleQuote(0.03);
         var qTS = Utilities.flatRate(today_, qRate, dc);
         var rRate = new SimpleQuote(0.06);
         var rTS = Utilities.flatRate(today_, rRate, dc);

         var averageType = Average.Type.Arithmetic;
         var runningSum = 0.0;
         var pastFixings = 0;

         foreach (var l in cases)
         {
            var payoff = new PlainVanillaPayoff(l.type, l.strike);
            var dt = l.length / (l.fixings - 1);
            var timeIncrements = new InitializedList<double>(l.fixings);
            var fixingDates = new InitializedList<Date>(l.fixings);
            timeIncrements[0] = l.first;
            fixingDates[0] = today_ + (int)(timeIncrements[0] * 365.25);
            for (var i = 1; i < l.fixings; i++)
            {
               timeIncrements[i] = i * dt + l.first;
               fixingDates[i] = today_ + (int)(timeIncrements[i] * 365.25);
            }

            var exercise = new EuropeanExercise(fixingDates[l.fixings - 1]);

            spot.setValue(l.underlying);
            qRate.setValue(l.dividendYield);
            rRate.setValue(l.riskFreeRate);

            var hestonProcess = new HestonProcess(new Handle<YieldTermStructure>(rTS),
               new Handle<YieldTermStructure>(qTS), new Handle<Quote>(spot),
               v0, kappa, theta, sigma, rho);

            var engine = new MakeMCDiscreteArithmeticAPHestonEngine<LowDiscrepancy, Statistics>(hestonProcess)
               .withSeed(42)
               .withSamples(4095).value();

            var option =
               new DiscreteAveragingAsianOption(averageType, runningSum, pastFixings, fixingDates, payoff, exercise);
            option.setPricingEngine(engine);

            var calculated = option.NPV();
            var expected = l.result;
            // Bounds given in paper, "22.48 to 22.52"
            var tolerance = 5.0e-2;

            if (Math.Abs(calculated - expected) > tolerance)
            {
               REPORT_FAILURE("value", averageType, runningSum, pastFixings,
                  fixingDates, payoff, exercise, spot.value(),
                  qRate.value(), rRate.value(), today_,
                  vol, expected, calculated, tolerance);
            }

            // Also test the control variate version of the pricer
            var engine2 = new MakeMCDiscreteArithmeticAPHestonEngine<LowDiscrepancy, Statistics>(hestonProcess)
               .withSeed(42)
               .withSteps(48)
               .withSamples(4095)
               .withControlVariate(true).value();

            option.setPricingEngine(engine2);

            var calculatedCV = option.NPV();
            var expectedCV = l.result;
            tolerance = 3.0e-2;

            if (Math.Abs(calculatedCV - expectedCV) > tolerance)
            {
               REPORT_FAILURE("value", averageType, runningSum, pastFixings,
                  fixingDates, payoff, exercise, spot.value(),
                  qRate.value(), rRate.value(), today_,
                  vol, expectedCV, calculatedCV, tolerance);
            }
         }
      }

      [Fact]
      public void testAnalyticDiscreteGeometricAveragePriceGreeks()
      {
         // Testing discrete-averaging geometric Asian greeks

         using (SavedSettings backup = new SavedSettings())
         {
            Dictionary<string, double> calculated, expected, tolerance;
            calculated = new Dictionary<string, double>(6);
            expected = new Dictionary<string, double>(6);
            tolerance = new Dictionary<string, double>(6);
            tolerance["delta"]  = 1.0e-5;
            tolerance["gamma"]  = 1.0e-5;
            tolerance["theta"]  = 1.0e-5;
            tolerance["rho"]    = 1.0e-5;
            tolerance["divRho"] = 1.0e-5;
            tolerance["vega"]   = 1.0e-5;

            Option.Type[] types = { Option.Type.Call, Option.Type.Put };
            double[] underlyings = { 100.0 };
            double[] strikes = { 90.0, 100.0, 110.0 };
            double[] qRates = { 0.04, 0.05, 0.06 };
            double[] rRates = { 0.01, 0.05, 0.15 };
            int[] lengths = { 1, 2 };
            double[] vols = { 0.11, 0.50, 1.20 };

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

            BlackScholesMertonProcess process = new BlackScholesMertonProcess(new Handle<Quote>(spot), qTS, rTS, volTS);

            for (int i = 0; i < types.Length; i++)
            {
               for (int j = 0; j < strikes.Length; j++)
               {
                  for (int k = 0; k < lengths.Length; k++)
                  {
                     EuropeanExercise maturity = new EuropeanExercise(today + new Period(lengths[k], TimeUnit.Years));

                     PlainVanillaPayoff payoff = new PlainVanillaPayoff(types[i], strikes[j]);

                     double runningAverage = 120;
                     int pastFixings = 1;

                     List<Date> fixingDates = new List<Date>();
                     for (Date d = today + new Period(3, TimeUnit.Months);
                          d <= maturity.lastDate();
                          d += new Period(3, TimeUnit.Months))
                        fixingDates.Add(d);


                     IPricingEngine engine = new AnalyticDiscreteGeometricAveragePriceAsianEngine(process);

                     DiscreteAveragingAsianOption option = new DiscreteAveragingAsianOption(Average.Type.Geometric,
                                                                                            runningAverage, pastFixings, fixingDates, payoff, maturity);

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
                                 calculated["divRho"] = option.dividendRho();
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

                                    // perturb rates and get rho and dividend rho
                                    double dr = r * 1.0e-4;
                                    rRate.setValue(r + dr);
                                    value_p = option.NPV();
                                    rRate.setValue(r - dr);
                                    value_m = option.NPV();
                                    rRate.setValue(r);
                                    expected["rho"] = (value_p - value_m) / (2 * dr);

                                    double dq = q * 1.0e-4;
                                    qRate.setValue(q + dq);
                                    value_p = option.NPV();
                                    qRate.setValue(q - dq);
                                    value_m = option.NPV();
                                    qRate.setValue(q);
                                    expected["divRho"] = (value_p - value_m) / (2 * dq);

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
                                    foreach (KeyValuePair<string, double> kvp in calculated)
                                    {
                                       string greek = kvp.Key;
                                       double expct = expected[greek],
                                              calcl = calculated[greek],
                                              tol = tolerance[greek];
                                       double error = Utilities.relativeError(expct, calcl, u);
                                       if (error > tol)
                                       {
                                          REPORT_FAILURE(greek, Average.Type.Geometric,
                                                         runningAverage, pastFixings,
                                                         new List<Date>(),
                                                         payoff, maturity,
                                                         u, q, r, today, v,
                                                         expct, calcl, tol);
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
      public void testMCDiscreteArithmeticAveragePrice()
      {
         // Testing Monte Carlo discrete arithmetic average-price Asians

         // data from "Asian Option", Levy, 1997
         // in "Exotic Options: The State of the Art",
         // edited by Clewlow, Strickland

         DiscreteAverageData[] cases4 =
         [
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 0.0,11.0/12.0, 2,0.13, true, 1.3942835683),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 0.0,11.0/12.0, 4,0.13, true, 1.5852442983),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 0.0,11.0/12.0, 8,0.13, true, 1.66970673),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 0.0,11.0/12.0, 12,0.13, true, 1.6980019214),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 0.0,11.0/12.0, 26,0.13, true, 1.7255070456),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 0.0,11.0/12.0, 52,0.13, true, 1.7401553533),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 0.0,11.0/12.0, 100,0.13, true, 1.7478303712),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 0.0,11.0/12.0, 250,0.13, true, 1.7490291943),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 0.0,11.0/12.0, 500,0.13, true, 1.7515113291),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 0.0,11.0/12.0, 1000,0.13, true, 1.7537344885),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 1.0/12.0,11.0/12.0, 2,0.13, true, 1.8496053697),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 1.0/12.0,11.0/12.0, 4,0.13, true, 2.0111495205),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 1.0/12.0,11.0/12.0, 8,0.13, true, 2.0852138818),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 1.0/12.0,11.0/12.0, 12,0.13, true, 2.1105094397),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 1.0/12.0,11.0/12.0, 26,0.13, true, 2.1346526695),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 1.0/12.0,11.0/12.0, 52,0.13, true, 2.147489651),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 1.0/12.0,11.0/12.0, 100,0.13, true, 2.154728109),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 1.0/12.0,11.0/12.0, 250,0.13, true, 2.1564276565),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 1.0/12.0,11.0/12.0, 500,0.13, true, 2.1594238588),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 1.0/12.0,11.0/12.0, 1000,0.13, true, 2.1595367326),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 3.0/12.0,11.0/12.0, 2,0.13, true, 2.63315092584),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 3.0/12.0,11.0/12.0, 4,0.13, true, 2.76723962361),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 3.0/12.0,11.0/12.0, 8,0.13, true, 2.83124836881),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 3.0/12.0,11.0/12.0, 12,0.13, true, 2.84290301412),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 3.0/12.0,11.0/12.0, 26,0.13, true, 2.88179560417),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 3.0/12.0,11.0/12.0, 52,0.13, true, 2.88447044543),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 3.0/12.0,11.0/12.0, 100,0.13, true, 2.89985329603),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 3.0/12.0,11.0/12.0, 250,0.13, true, 2.90047296063),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 3.0/12.0,11.0/12.0, 500,0.13, true, 2.89813412160),
              new(Option.Type.Put, 90.0, 87.0, 0.06, 0.025, 3.0/12.0,11.0/12.0, 1000,0.13, true, 2.89703362437)
         ];

         DayCounter dc = new Actual360();
         Settings. setEvaluationDate(today_);
         var spot = new SimpleQuote(100.0);
         var qRate = new SimpleQuote(0.03);
         var qTS = Utilities.flatRate(today_, qRate, dc);
         var rRate = new SimpleQuote(0.06);
         var rTS = Utilities.flatRate(today_, rRate, dc);
         var vol = new SimpleQuote(0.20);
         var volTS = Utilities.flatVol(today_, vol, dc);

         var averageType = Average.Type.Arithmetic;
         var runningSum = 0.0;
         var pastFixings = 0;

         foreach (var l in cases4)
         {
            StrikedTypePayoff payoff = new PlainVanillaPayoff(l.type, l.strike);

            var dt = l.length / (l.fixings - 1);
            List<double> timeIncrements = new InitializedList<double>(l.fixings);
            List<Date> fixingDates = new InitializedList<Date>(l.fixings);
            timeIncrements[0] = l.first;
            fixingDates[0] = today_ + Utilities.timeToDays(timeIncrements[0]);
            for (var i = 1; i < l.fixings; i++)
            {
               timeIncrements[i] = i * dt + l.first;
               fixingDates[i] = today_ + Utilities.timeToDays(timeIncrements[i]);
            }
            Exercise exercise = new EuropeanExercise(fixingDates[l.fixings - 1]);

            spot.setValue(l.underlying);
            qRate.setValue(l.dividendYield);
            rRate.setValue(l.riskFreeRate);
            vol.setValue(l.volatility);

            var stochProcess = new BlackScholesMertonProcess(new Handle<Quote>(spot),
               new Handle<YieldTermStructure>(qTS),
               new Handle<YieldTermStructure>(rTS),
               new Handle<BlackVolTermStructure>(volTS));

            IPricingEngine engine =
                new MakeMCDiscreteArithmeticAPEngine<LowDiscrepancy, Statistics>(stochProcess)
                    .withSamples(2047)
                    .withControlVariate(l.controlVariate)
                    .value();
            var option = new DiscreteAveragingAsianOption(averageType, runningSum, pastFixings, fixingDates, payoff, exercise);
            option.setPricingEngine(engine);

            double calculated = option.NPV();
            double expected = l.result;
            double tolerance = 2.0e-2;
            if (Math.Abs(calculated - expected) > tolerance)
            {
               REPORT_FAILURE("value", averageType, runningSum, pastFixings,
                           fixingDates, payoff, exercise, spot.value(),
                           qRate.value(), rRate.value(), today_,
                           vol.value(), expected, calculated, tolerance);
            }

            if (l.fixings < 100)
            {
               // consistency check of the PDE engine
               option.setPricingEngine(new FdBlackScholesAsianEngine(stochProcess, 100, 100, 100));
               calculated = option.NPV();
               if (Math.Abs(calculated - expected) > tolerance)
               {
                  REPORT_FAILURE("FD value", averageType, runningSum, pastFixings,
                              fixingDates, payoff, exercise, spot.value(),
                              qRate.value(), rRate.value(), today_,
                              vol.value(), expected, calculated, tolerance);
               }
            }
         }
      }

      [Theory]
      [InlineData(0, 1)]
      [InlineData(0, 2)]
      [InlineData(0, 3)]
      [InlineData(1, 1)]
      [InlineData(3, 1)]
      [InlineData(3, 2)]
      public void testFdArithmeticAverageWithFixingsAtMaturity(int pastFixings, int fixingsAtMaturity)
      {
         // Testing the finite-difference arithmetic average-price engine against the Black-Scholes formula

         // When all the remaining fixings are on the exercise date, the average is
         // (A + m S) / (n + m) and the option is a scaled European option on S with an adjusted strike.
         Settings.setEvaluationDate(today_);
         DayCounter dc = new Actual360();
         var process = new BlackScholesMertonProcess(
            new Handle<Quote>(new SimpleQuote(100.0)),
            new Handle<YieldTermStructure>(Utilities.flatRate(today_, 0.03, dc)),
            new Handle<YieldTermStructure>(Utilities.flatRate(today_, 0.06, dc)),
            new Handle<BlackVolTermStructure>(Utilities.flatVol(today_, 0.20, dc)));

         const double strike = 101.0;
         var runningSum = 98.0 * pastFixings;
         Date maturity = today_ + 270;
         var fixingDates = Enumerable.Repeat(maturity, fixingsAtMaturity).ToList();
         Exercise exercise = new EuropeanExercise(maturity);

         double totalFixings = pastFixings + fixingsAtMaturity;
         var weight = fixingsAtMaturity / totalFixings;
         var adjustedStrike = (strike * totalFixings - runningSum) / fixingsAtMaturity;

         foreach (var type in new[] { Option.Type.Call, Option.Type.Put })
         {
            var european = new VanillaOption(new PlainVanillaPayoff(type, adjustedStrike), exercise);
            european.setPricingEngine(new AnalyticEuropeanEngine(process));
            var expected = weight * european.NPV();

            StrikedTypePayoff payoff = new PlainVanillaPayoff(type, strike);
            var option = new DiscreteAveragingAsianOption(Average.Type.Arithmetic, runningSum, pastFixings,
               fixingDates, payoff, exercise);
            option.setPricingEngine(new FdBlackScholesAsianEngine(process, 100, 200, 200));
            var calculated = option.NPV();

            const double tolerance = 1.0e-2;
            if (Math.Abs(calculated - expected) > tolerance)
            {
               REPORT_FAILURE("value", Average.Type.Arithmetic, runningSum, pastFixings, fixingDates, payoff,
                  exercise, 100.0, 0.03, 0.06, today_, 0.20, expected, calculated, tolerance);
            }
         }
      }

      [Fact]
      public void testMCDiscreteArithmeticAverageStrike()
      {

         // Testing Monte Carlo discrete arithmetic average-strike Asians

         // data from "Asian Option", Levy, 1997
         // in "Exotic Options: The State of the Art",
         // edited by Clewlow, Strickland
         DiscreteAverageData[] cases5 =
         [
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 0.0, 11.0/12.0, 2, 0.13, true, 1.51917595129 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 0.0, 11.0/12.0, 4, 0.13, true, 1.67940165674 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 0.0, 11.0/12.0, 8, 0.13, true, 1.75371215251 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 0.0, 11.0/12.0, 12, 0.13, true, 1.77595318693 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 0.0, 11.0/12.0, 26, 0.13, true, 1.81430536630 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 0.0, 11.0/12.0, 52, 0.13, true, 1.82269246898 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 0.0, 11.0/12.0, 100, 0.13, true, 1.83822402464 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 0.0, 11.0/12.0, 250, 0.13, true, 1.83875059026 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 0.0, 11.0/12.0, 500, 0.13, true, 1.83750703638 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 0.0, 11.0/12.0, 1000, 0.13, true, 1.83887181884 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 1.0/12.0, 11.0/12.0, 2, 0.13, true, 1.51154400089 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 1.0/12.0, 11.0/12.0, 4, 0.13, true, 1.67103508506 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 1.0/12.0, 11.0/12.0, 8, 0.13, true, 1.74529684070 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 1.0/12.0, 11.0/12.0, 12, 0.13, true, 1.76667074564 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 1.0/12.0, 11.0/12.0, 26, 0.13, true, 1.80528400613 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 1.0/12.0, 11.0/12.0, 52, 0.13, true, 1.81400883891 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 1.0/12.0, 11.0/12.0, 100, 0.13, true, 1.82922901451 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 1.0/12.0, 11.0/12.0, 250, 0.13, true, 1.82937111773 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 1.0/12.0, 11.0/12.0, 500, 0.13, true, 1.82826193186 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 1.0/12.0, 11.0/12.0, 1000, 0.13, true, 1.82967846654 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 3.0/12.0, 11.0/12.0, 2, 0.13, true, 1.49648170891 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 3.0/12.0, 11.0/12.0, 4, 0.13, true, 1.65443100462 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 3.0/12.0, 11.0/12.0, 8, 0.13, true, 1.72817806731 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 3.0/12.0, 11.0/12.0, 12, 0.13, true, 1.74877367895 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 3.0/12.0, 11.0/12.0, 26, 0.13, true, 1.78733801988 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 3.0/12.0, 11.0/12.0, 52, 0.13, true, 1.79624826757 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 3.0/12.0, 11.0/12.0, 100, 0.13, true, 1.81114186876 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 3.0/12.0, 11.0/12.0, 250, 0.13, true, 1.81101152587 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 3.0/12.0, 11.0/12.0, 500, 0.13, true, 1.81002311939 ),
            new(Option.Type.Call, 90.0, 87.0, 0.06, 0.025, 3.0/12.0, 11.0/12.0, 1000, 0.13, true, 1.81145760308 )
         ];

         DayCounter dc = new Actual360();
         Settings. setEvaluationDate(today_);

         var spot = new SimpleQuote(100.0);
         var qRate = new SimpleQuote(0.03);
         var qTS = Utilities.flatRate(today_, qRate, dc);
         var rRate = new SimpleQuote(0.06);
         var rTS = Utilities.flatRate(today_, rRate, dc);
         var vol = new SimpleQuote(0.20);
         var volTS = Utilities.flatVol(today_, vol, dc);

         var averageType = QLNet.Average.Type.Arithmetic;
         var runningSum = 0.0;
         var pastFixings = 0;
         for (var l = 0; l < cases5.Length; l++)
         {
            StrikedTypePayoff payoff = new PlainVanillaPayoff(cases5[l].type, cases5[l].strike);

            var dt = cases5[l].length / (cases5[l].fixings - 1);
            List<double> timeIncrements = new InitializedList<double>(cases5[l].fixings);
            List<Date> fixingDates = new InitializedList<Date>(cases5[l].fixings);
            timeIncrements[0] = cases5[l].first;
            fixingDates[0] = today_ + (int)(timeIncrements[0] * 360 + 0.5);
            for (var i = 1; i < cases5[l].fixings; i++)
            {
               timeIncrements[i] = i * dt + cases5[l].first;
               fixingDates[i] = today_ + Utilities.timeToDays(timeIncrements[i]);
            }
            Exercise exercise = new EuropeanExercise(fixingDates[cases5[l].fixings - 1]);

            spot.setValue(cases5[l].underlying);
            qRate.setValue(cases5[l].dividendYield);
            rRate.setValue(cases5[l].riskFreeRate);
            vol.setValue(cases5[l].volatility);

            BlackScholesMertonProcess stochProcess =
                new BlackScholesMertonProcess(new Handle<Quote>(spot),
                                            new Handle<YieldTermStructure>(qTS),
                                            new Handle<YieldTermStructure>(rTS),
                                            new Handle<BlackVolTermStructure>(volTS));

            IPricingEngine engine =
                new MakeMCDiscreteArithmeticASEngine<LowDiscrepancy, Statistics>(stochProcess)
                .withSeed(3456789)
                .withSamples(1023)
                .value();

            DiscreteAveragingAsianOption option =
                new DiscreteAveragingAsianOption(averageType, runningSum,
                                                pastFixings, fixingDates,
                                                payoff, exercise);
            option.setPricingEngine(engine);

            var calculated = option.NPV();
            var expected = cases5[l].result;
            var tolerance = 2.0e-2;
            if (Math.Abs(calculated - expected) > tolerance)
            {
               REPORT_FAILURE("value", averageType, runningSum, pastFixings,
                              fixingDates, payoff, exercise, spot.value(),
                              qRate.value(), rRate.value(), today_,
                              vol.value(), expected, calculated, tolerance);
            }
         }
      }

      [Fact]
      public void testPastFixings()
      {
         // Testing use of past fixings in Asian options...");
         DayCounter dc = new Actual360();
         Settings.setEvaluationDate(today_);

         SimpleQuote spot = new SimpleQuote(100.0);
         SimpleQuote qRate = new SimpleQuote(0.03);
         YieldTermStructure qTS = Utilities.flatRate(today_, qRate, dc);
         SimpleQuote rRate = new SimpleQuote(0.06);
         YieldTermStructure rTS = Utilities.flatRate(today_, rRate, dc);
         SimpleQuote vol = new SimpleQuote(0.20);
         BlackVolTermStructure volTS = Utilities.flatVol(today_, vol, dc);

         StrikedTypePayoff payoff = new PlainVanillaPayoff(Option.Type.Put, 100.0);


         Exercise exercise = new EuropeanExercise(today_ + new Period(1, TimeUnit.Years));

         BlackScholesMertonProcess stochProcess =
             new BlackScholesMertonProcess(new Handle<Quote>(spot),
                                           new Handle<YieldTermStructure>(qTS),
                                           new Handle<YieldTermStructure>(rTS),
                                           new Handle<BlackVolTermStructure>(volTS));

         // MC arithmetic average-price
         double runningSum = 0.0;
         int pastFixings = 0;
         List<Date> fixingDates1 = new InitializedList<Date>();
         for (int i = 0; i <= 12; ++i)
            fixingDates1.Add(today_ + new Period(i, TimeUnit.Months));

         DiscreteAveragingAsianOption option1 =
             new DiscreteAveragingAsianOption(Average.Type.Arithmetic, runningSum,
                                              pastFixings, fixingDates1,
                                              payoff, exercise);

         pastFixings = 2;
         runningSum = pastFixings * spot.value() * 0.8;
         List<Date> fixingDates2 = new InitializedList<Date>();
         for (int i = -2; i <= 12; ++i)
            fixingDates2.Add(today_ + new Period(i, TimeUnit.Months));

         DiscreteAveragingAsianOption option2 =
             new DiscreteAveragingAsianOption(Average.Type.Arithmetic, runningSum,
                                              pastFixings, fixingDates2,
                                              payoff, exercise);

         IPricingEngine engine =
            new MakeMCDiscreteArithmeticAPEngine<LowDiscrepancy, Statistics>(stochProcess)
             .withSamples(2047)
             .value();

         option1.setPricingEngine(engine);
         option2.setPricingEngine(engine);

         double price1 = option1.NPV();
         double price2 = option2.NPV();

         if (Utils.close(price1, price2))
         {
            QAssert.Fail(
                 "past fixings had no effect on arithmetic average-price option"
                 + "\n  without fixings: " + price1
                 + "\n  with fixings:    " + price2);
         }

         // MC arithmetic average-strike
         engine = new MakeMCDiscreteArithmeticASEngine<LowDiscrepancy, Statistics>(stochProcess)
             .withSamples(2047)
             .value();

         option1.setPricingEngine(engine);
         option2.setPricingEngine(engine);

         price1 = option1.NPV();
         price2 = option2.NPV();

         if (Utils.close(price1, price2))
         {
            QAssert.Fail(
                 "past fixings had no effect on arithmetic average-strike option"
                 + "\n  without fixings: " + price1
                 + "\n  with fixings:    " + price2);
         }

         // analytic geometric average-price
         double runningProduct = 1.0;
         pastFixings = 0;

         DiscreteAveragingAsianOption option3 =
             new DiscreteAveragingAsianOption(Average.Type.Geometric, runningProduct,
                                              pastFixings, fixingDates1,
                                              payoff, exercise);

         pastFixings = 2;
         runningProduct = spot.value() * spot.value();

         DiscreteAveragingAsianOption option4 =
             new DiscreteAveragingAsianOption(Average.Type.Geometric, runningProduct,
                                              pastFixings, fixingDates2,
                                              payoff, exercise);

         engine = new AnalyticDiscreteGeometricAveragePriceAsianEngine(stochProcess);

         option3.setPricingEngine(engine);
         option4.setPricingEngine(engine);

         double price3 = option3.NPV();
         double price4 = option4.NPV();

         if (Utils.close(price3, price4))
         {
            QAssert.Fail(
                 "past fixings had no effect on geometric average-price option"
                 + "\n  without fixings: " + price3
                 + "\n  with fixings:    " + price4);
         }

         // MC geometric average-price
         engine = new MakeMCDiscreteGeometricAPEngine<LowDiscrepancy, Statistics>(stochProcess)
                     .withSamples(2047)
                     .value();

         option3.setPricingEngine(engine);
         option4.setPricingEngine(engine);

         price3 = option3.NPV();
         price4 = option4.NPV();

         if (Utils.close(price3, price4))
         {
            QAssert.Fail(
                 "past fixings had no effect on geometric average-price option"
                 + "\n  without fixings: " + price3
                 + "\n  with fixings:    " + price4);
         }
      }

      [Fact]
      public void testPastFixingsModelDependency()
      {
          // Testing use of past fixings in Asian options where model dependency is flagged
          DayCounter dc = new Actual360();
          Settings.setEvaluationDate(today_);

          var spot = new SimpleQuote(100.0);
          var qRate = new SimpleQuote(0.03);
          var qTS = Utilities.flatRate(today_, qRate, dc);
          var rRate = new SimpleQuote(0.06);
          var rTS = Utilities.flatRate(today_, rRate, dc);
          var vol = new SimpleQuote(0.20);
          var volTS = Utilities.flatVol(today_, vol, dc);

          StrikedTypePayoff call_payoff = new PlainVanillaPayoff(Option.Type.Call, 20.0);
          StrikedTypePayoff put_payoff = new PlainVanillaPayoff(Option.Type.Put, 20.0);

          var fixingDates = new List<Date>
          {
             today_ - new Period(6, TimeUnit.Weeks),
             today_ - new Period(2, TimeUnit.Weeks),
             today_ + new Period(2 , TimeUnit.Weeks),
             today_ + new Period(6, TimeUnit.Weeks)
          };

         var exercise = new EuropeanExercise(today_ + new Period(6 , TimeUnit.Weeks));

         var stochProcess = new BlackScholesMertonProcess(new Handle<Quote>(spot), new Handle<YieldTermStructure>(qTS),
            new Handle<YieldTermStructure>(rTS), new Handle<BlackVolTermStructure>(volTS));

         // Test guaranteed exercise (calls) and permanent OTMness (puts), with the average price TW
         // engine

         IPricingEngine engine = new TurnbullWakemanAsianEngine(stochProcess);

         var allPastFixings = new List<double>{spot.value(), spot.value()};

          var call_option = new DiscreteAveragingAsianOption(Average.Type.Arithmetic, fixingDates, call_payoff, exercise, allPastFixings);
          var put_option = new DiscreteAveragingAsianOption(Average.Type.Arithmetic, fixingDates, put_payoff, exercise, allPastFixings);

          call_option.setPricingEngine(engine);
          put_option.setPricingEngine(engine);

          // The expected call NPV is equal to that of an averaging forward over the same fixing dates,
          // since exercise is guaranteed
          var expected_call_option_npv =
              rTS.discount(exercise.lastDate()) *
              ((100.0 + 100.0 + 100.0 * qTS.discount(fixingDates[2]) / rTS.discount(fixingDates[2]) +
                100.0 * qTS.discount(fixingDates[3]) / rTS.discount(fixingDates[3])) /
                   fixingDates.Count - call_payoff.strike());

          QAssert.AreEqual(call_option.NPV(), expected_call_option_npv);
          QAssert.AreEqual(put_option.NPV(), 0.0);

          // Compare greeks to numerical greeks
          var dS = 0.001;
          var callPrice = call_option.NPV();
          var putPrice = put_option.NPV();
          var callDelta = call_option.delta();
          var callGamma = call_option.gamma();
          var putDelta = put_option.delta();
          var putGamma = put_option.gamma();

          var spotUp = new SimpleQuote(100.0+dS);
          var spotDown = new SimpleQuote(100.0-dS);

          var stochProcessUp = new BlackScholesMertonProcess(new Handle<Quote>(spotUp), new Handle<YieldTermStructure>(qTS),
             new Handle<YieldTermStructure>(rTS),new Handle<BlackVolTermStructure>(volTS));

          var stochProcessDown = new BlackScholesMertonProcess(new Handle<Quote>(spotDown), new Handle<YieldTermStructure>(qTS),
             new Handle<YieldTermStructure>(rTS), new Handle<BlackVolTermStructure>(volTS));

          IPricingEngine engineUp = new TurnbullWakemanAsianEngine(stochProcessUp);
          IPricingEngine engineDown = new TurnbullWakemanAsianEngine(stochProcessDown);

          call_option.setPricingEngine(engineUp);
          var callCalculatedUp = call_option.NPV();
          put_option.setPricingEngine(engineUp);
          var putCalculatedUp = put_option.NPV();

          call_option.setPricingEngine(engineDown);
          var callCalculatedDown = call_option.NPV();
          put_option.setPricingEngine(engineDown);
          var putCalculatedDown = put_option.NPV();

          var callDeltaBump = (callCalculatedUp - callCalculatedDown) / (2 * dS);
          var callGammaBump = (callCalculatedUp + callCalculatedDown - 2*callPrice) / (dS * dS);

          var putDeltaBump = (putCalculatedUp - putCalculatedDown) / (2 * dS);
          var putGammaBump = (putCalculatedUp + putCalculatedDown - 2*putPrice) / (dS * dS);

          var tolerance = 1.0e-8;
          if (Math.Abs(callDeltaBump - callDelta) > tolerance)
          {
              QAssert.Fail(
                  "Seasoned analytic call delta did not match numerical delta:"
                  + "\n    analytic delta:  " + callDelta + "\n    bump delta:      " + callDeltaBump
                  + "\n    error:           " + Math.Abs(callDeltaBump - callDelta));
          }
          if (Math.Abs(callGammaBump - callGamma) > tolerance)
          {
              QAssert.Fail(
                  "Seasoned analytic call gamma did not match numerical gamma:"
                  + "\n    analytic gamma:  " + callGamma + "\n    bump gamma:      " + callGammaBump
                  + "\n    error:           " + Math.Abs(callGammaBump - callGamma));
          }
          if (Math.Abs(putDeltaBump - putDelta) > tolerance)
          {
              QAssert.Fail(
                  "Seasoned analytic put delta did not match numerical delta:"
                  + "\n    analytic delta:  " + putDelta + "\n    bump delta:      " + putDeltaBump
                  + "\n    error:           " + Math.Abs(putDeltaBump - putDelta));
          }
          if (Math.Abs(putGammaBump - putGamma) > tolerance)
          {
              QAssert.Fail(
                  "Seasoned analytic put gamma did not match numerical gamma:"
                  + "\n    analytic gamma:  " + putGamma + "\n    bump gamma:      " + putGammaBump
                  + "\n    error:           " + Math.Abs(putGammaBump - putGamma));
          }
      }

      [Fact]
      public void testAllFixingsInThePast()
      {
         // Testing Asian options with all fixing dates in the past
         DayCounter dc = new Actual360();
         Settings.setEvaluationDate(today_);

         var spot = new SimpleQuote(100.0);
         var qRate = new SimpleQuote(0.005);
         var qTS = Utilities.flatRate(qRate, dc);
         var rRate = new SimpleQuote(0.01);
         var rTS = Utilities.flatRate(rRate, dc);
         var vol = new SimpleQuote(0.20);
         var volTS = Utilities.flatVol(vol, dc);

         var stochProcess = new BlackScholesMertonProcess(new Handle<Quote>(spot), new Handle<YieldTermStructure>(qTS),
            new Handle<YieldTermStructure>(rTS), new Handle<BlackVolTermStructure>(volTS));

         var exerciseDate = today_ + new Period(2,TimeUnit.Weeks);
         var startDate = exerciseDate - new Period(1,TimeUnit.Years);
         var fixingDates = new List<Date>();
         for (var i = 0; i < 12; ++i)
           fixingDates.Add(startDate + new Period(i,TimeUnit.Months));
         var pastFixings = 12;

         var payoff = new PlainVanillaPayoff(Option.Type.Put, 100.0);
         var exercise = new EuropeanExercise(exerciseDate);

         // MC arithmetic average-price
         var runningSum = pastFixings * spot.value();

         var option1 = new DiscreteAveragingAsianOption(Average.Type.Arithmetic, runningSum, pastFixings, fixingDates,
            payoff, exercise);
         option1.setPricingEngine(new MakeMCDiscreteArithmeticAPEngine<LowDiscrepancy,Statistics>(stochProcess).withSamples(2047).value());

         // MC arithmetic average-strike
          var option2 = new DiscreteAveragingAsianOption(Average.Type.Arithmetic, runningSum, pastFixings, fixingDates,
            payoff, exercise);
         option2.setPricingEngine(new MakeMCDiscreteArithmeticASEngine<LowDiscrepancy,Statistics>(stochProcess)
           .withSamples(2047).value());

         // MC geometric average-price
         var runningProduct = Math.Pow(spot.value(), pastFixings);

         var option3 = new DiscreteAveragingAsianOption(Average.Type.Geometric, runningProduct, pastFixings, fixingDates,
            payoff, exercise);
         option3.setPricingEngine(new MakeMCDiscreteGeometricAPEngine<LowDiscrepancy,Statistics>(stochProcess)
           .withSamples(2047).value());

         // Check that NPV raises a specific exception instead of crashing.
         // (It used to do that.)
         var raised = false;
         try
         {
           option1.NPV();
         }
         catch (ArgumentException e)
         {
            if (e.Message.Contains("dimensionality must be greater than 0"))
               raised = true;
         }
         if (!raised)
         {
           QAssert.Fail("exception expected");
         }

         raised = false;
         try
         {
           option1.NPV();
         }
         catch (ArgumentException e)
         {
            if (e.Message.Contains("dimensionality must be greater than 0"))
               raised = true;
         }
         if (!raised)
         {
           QAssert.Fail("exception expected");
         }

         raised = false;
         try
         {
           option2.NPV();
         }
         catch (ArgumentException e)
         {
            if (e.Message.Contains("dimensionality must be greater than 0"))
               raised = true;
         }
         if (!raised)
         {
           QAssert.Fail("exception expected");
         }

         // also check with the evaluation date on last fixing
         Settings.setEvaluationDate(fixingDates.Last());

         raised = false;
         try
         {
            option1.NPV();
         }
         catch (ArgumentException e)
         {
            if (e.Message.Contains("dimensionality must be greater than 0"))
               raised = true;
         }
         if (!raised)
         {
            QAssert.Fail("exception expected");
         }

         raised = false;
         try
         {
            option1.NPV();
         }
         catch (ArgumentException e)
         {
            if (e.Message.Contains("dimensionality must be greater than 0"))
               raised = true;
         }
         if (!raised)
         {
            QAssert.Fail("exception expected");
         }

         raised = false;
         try
         {
            option2.NPV();
         }
         catch (ArgumentException e)
         {
            if (e.Message.Contains("dimensionality must be greater than 0"))
               raised = true;
         }
         if (!raised)
         {
            QAssert.Fail("exception expected");
         }
      }

      [Fact]
      public void testTurnbullWakemanAsianEngine()
      {
         // Testing Turnbull-Wakeman engine for discrete-time arithmetic average-rate Asians options with term structure support

         // Data from Haug, "Option Pricing Formulas", Table 4-28, p.201
         // Type, underlying, strike, b, rfRate, t1, expiry, fixings, base vol, slope, expected result
         DiscreteAverageDataTermStructure[] cases = [
         new(Option.Type.Call, 100, 80, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "flat", 19.5152),
         new(Option.Type.Call, 100, 80, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "up", 19.5063),
         new(Option.Type.Call, 100, 80, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "down", 19.5885),
         new(Option.Type.Put, 100, 80, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "flat", 0.0090),
         new(Option.Type.Put, 100, 80, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "up", 0.0001),
         new(Option.Type.Put, 100, 80, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "down", 0.0823),

         new(Option.Type.Call, 100, 90, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "flat", 10.1437),
         new(Option.Type.Call, 100, 90, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "up", 9.8313),
         new(Option.Type.Call, 100, 90, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "down", 10.7062),
         new(Option.Type.Put, 100, 90, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "flat", 0.3906),
         new(Option.Type.Put, 100, 90, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "up", 0.0782),
         new(Option.Type.Put, 100, 90, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "down", 0.9531),

         new (Option.Type.Call, 100, 100, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "flat", 3.2700),
         new (Option.Type.Call, 100, 100, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "up", 2.2819),
         new (Option.Type.Call, 100, 100, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "down", 4.3370),
         new (Option.Type.Put, 100, 100, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "flat", 3.2700),
         new (Option.Type.Put, 100, 100, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "up", 2.2819),
         new (Option.Type.Put, 100, 100, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "down", 4.3370),

         new(Option.Type.Call, 100, 110, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "flat", 0.5515),
         new(Option.Type.Call, 100, 110, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "up", 0.1314),
         new(Option.Type.Call, 100, 110, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "down", 1.2429),
         new(Option.Type.Put, 100, 110, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "flat", 10.30469),
         new(Option.Type.Put, 100, 110, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "up", 9.8845),
         new(Option.Type.Put, 100, 110, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "down", 10.99609),

         new(Option.Type.Call, 100, 120, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "flat", 0.0479),
         new(Option.Type.Call, 100, 120, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "up", 0.0016),
         new(Option.Type.Call, 100, 120, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "down", 0.2547),
         new(Option.Type.Put, 100, 120, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "flat", 19.5541),
         new(Option.Type.Put, 100, 120, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "up", 19.50789),
         new(Option.Type.Put, 100, 120, 0, 0.05, 1.0 / 52, 0.5, 26, 0.2, "down", 19.7609)];

         DayCounter dc = new Actual360();
         Settings.setEvaluationDate(today_);

         foreach (var l in cases)
         {
            var dt = (l.expiry - l.first) / (l.fixings - 1);
            var fixingDates= new List<Date>();
            fixingDates.Add(today_ + Utilities.timeToDays(l.first, 360));

            for (var i = 1; i < l.fixings; i++)
               fixingDates.Add(today_ + Utilities.timeToDays(i * dt + l.first, 360));

            // Set up market data
            var spot = new SimpleQuote(l.underlying);
            var qTS = Utilities.flatRate(today_, l.b + l.riskFreeRate, dc);
            var rTS = Utilities.flatRate(today_, l.riskFreeRate, dc);
            BlackVolTermStructure volTS = null;
            var volSlope = 0.005;
            if (l.slope == "flat")
            {
               volTS = Utilities.flatVol(today_, l.volatility, dc);
            }
            else if (l.slope == "up")
            {
               var volatilities = new List<double>();
               for (var i = 0; i < l.fixings; ++i)
               {
                  // Loop to fill a vector of vols from 7.5 % to 20 %
                  volatilities.Add(l.volatility - (l.fixings - 1) * volSlope + i * volSlope);
               }
               volTS = new BlackVarianceCurve(today_, fixingDates, volatilities, dc, true);
            }
            else if (l.slope == "down")
            {
               var volatilities = new List<double>();
               for (var i = 0; i < l.fixings; ++i)
               {
                  // Loop to fill a vector of vols from 32.5 % to 20 %
                  volatilities.Add(l.volatility + (l.fixings - 1) * volSlope - i * volSlope);
               }
               volTS = new BlackVarianceCurve(today_, fixingDates, volatilities, dc, false);
            }
            else
            {
               QAssert.Fail("unexpected slope type in engine test case");
            }

            var averageType = Average.Type.Arithmetic;
            var payoff = new PlainVanillaPayoff(l.type, l.strike);
            var maturity = today_ + Utilities.timeToDays(l.expiry, 360);
            var exercise = new EuropeanExercise(maturity);
            var stochProcess = new BlackScholesMertonProcess(new Handle<Quote>(spot), new Handle<YieldTermStructure>(qTS),
               new Handle<YieldTermStructure>(rTS),new Handle<BlackVolTermStructure>(volTS));

            // Construct engine
            IPricingEngine engine = new TurnbullWakemanAsianEngine(stochProcess);

            var option = new DiscreteAveragingAsianOption(averageType, 0, 0, fixingDates, payoff, exercise);
            option.setPricingEngine(engine);

            var calculated = option.NPV();
            var expected = l.result;
            var tolerance = 2.5e-3;
            var error = Math.Abs(expected - calculated);
            if (error > tolerance)
            {
               QAssert.Fail(
                  "Failed to reproduce expected NPV:"
                  + "\n    type:            " + l.type + "\n    spot:            " + l.underlying
                  + "\n    strike:          " + l.strike + "\n    dividend yield:  "
                  + l.b + l.riskFreeRate + "\n    risk-free rate:  " + l.riskFreeRate
                  + "\n    volatility:      " + l.volatility + "\n    slope:           " + l.slope
                  + "\n    reference date:  " + today_ + "\n    expiry:          " + l.expiry
                  + "\n    expected value:  " + expected + "\n    calculated:      " + calculated
                  + "\n    error:           " + error);
            }

            // Compare greeks to numerical greeks
            var dS = 0.001;
            var delta = option.delta();
            var gamma = option.gamma();

            var spotUp = new SimpleQuote(l.underlying+dS);
            var spotDown = new SimpleQuote(l.underlying-dS);

            var stochProcessUp = new BlackScholesMertonProcess(new Handle<Quote>(spotUp), new Handle<YieldTermStructure>(qTS),
               new Handle<YieldTermStructure>(rTS),new Handle<BlackVolTermStructure>(volTS));

            var stochProcessDown = new BlackScholesMertonProcess(new Handle<Quote>(spotDown), new Handle<YieldTermStructure>(qTS),
               new Handle<YieldTermStructure>(rTS), new Handle<BlackVolTermStructure>(volTS));

            IPricingEngine engineUp = new TurnbullWakemanAsianEngine(stochProcessUp);
            IPricingEngine engineDown = new TurnbullWakemanAsianEngine(stochProcessDown);

            option.setPricingEngine(engineUp);
            var calculatedUp = option.NPV();

            option.setPricingEngine(engineDown);
            var calculatedDown = option.NPV();

            var deltaBump = (calculatedUp - calculatedDown) / (2 * dS);
            var gammaBump = (calculatedUp + calculatedDown - 2*calculated) / (dS * dS);

            tolerance = 1.0e-6;
            var deltaError = Math.Abs(deltaBump - delta);
            if (deltaError > tolerance)
            {
               QAssert.Fail(
                  "Analytical delta failed to match bump delta:"
                  + "\n    type:            " + l.type + "\n    spot:            " + l.underlying
                  + "\n    strike:          " + l.strike + "\n    dividend yield:  "
                  + l.b + l.riskFreeRate + "\n    risk-free rate:  " + l.riskFreeRate
                  + "\n    volatility:      " + l.volatility + "\n    slope:           " + l.slope
                  + "\n    reference date:  " + today_ + "\n    expiry:          " + l.expiry
                  + "\n    analytic delta:  " + delta + "\n    bump delta:      " + deltaBump
                  + "\n    error:           " + deltaError);
            }

            var gammaError = Math.Abs(gammaBump - gamma);
            if (gammaError > tolerance)
            {
               QAssert.Fail(
                  "Analytical gamma failed to match bump gamma:"
                  + "\n    type:            " + l.type + "\n    spot:            " + l.underlying
                  + "\n    strike:          " + l.strike + "\n    dividend yield:  "
                  + l.b + l.riskFreeRate + "\n    risk-free rate:  " + l.riskFreeRate
                  + "\n    volatility:      " + l.volatility + "\n    slope:           " + l.slope
                  + "\n    reference date:  " + today_ + "\n    expiry:          " + l.expiry
                  + "\n    analytic gamma:  " + gamma + "\n    bump gamma:      " + gammaBump
                  + "\n    error:           " + gammaError);
            }
         }
      }

      [Fact]
      public void testLevyEngine()
      {
         // Testing Levy engine for Asians options

         // data from Haug, "Option Pricing Formulas", p.99-100
         ContinuousAverageData[] cases = [
           new(Option.Type.Call, 6.80, 6.80, 6.90, 0.09, 0.07, 0.14, 180, 0, 0.0944 ),
           new(Option.Type.Put,  6.80, 6.80, 6.90, 0.09, 0.07, 0.14, 180, 0, 0.2237 ),
           new(Option.Type.Call, 100.0, 100.0, 95.0, 0.05, 0.1, 0.15, 270, 0, 7.0544 ),
           new(Option.Type.Call, 100.0, 100.0, 95.0, 0.05, 0.1, 0.15, 270, 90, 5.6731 ),
           new(Option.Type.Call, 100.0, 100.0, 95.0, 0.05, 0.1, 0.15, 270, 180, 5.0806 ),
           new(Option.Type.Call, 100.0, 100.0, 95.0, 0.05, 0.1, 0.35, 270, 0, 10.1213 ),
           new(Option.Type.Call, 100.0, 100.0, 95.0, 0.05, 0.1, 0.35, 270, 90, 6.9705 ),
           new(Option.Type.Call, 100.0, 100.0, 95.0, 0.05, 0.1, 0.35, 270, 180, 5.1411 ),
           new(Option.Type.Call, 100.0, 100.0, 100.0, 0.05, 0.1, 0.15, 270, 0, 3.7845 ),
           new(Option.Type.Call, 100.0, 100.0, 100.0, 0.05, 0.1, 0.15, 270, 90, 1.9964 ),
           new(Option.Type.Call, 100.0, 100.0, 100.0, 0.05, 0.1, 0.15, 270, 180, 0.6722 ),
           new(Option.Type.Call, 100.0, 100.0, 100.0, 0.05, 0.1, 0.35, 270, 0, 7.5038 ),
           new(Option.Type.Call, 100.0, 100.0, 100.0, 0.05, 0.1, 0.35, 270, 90, 4.0687 ),
           new(Option.Type.Call, 100.0, 100.0, 100.0, 0.05, 0.1, 0.35, 270, 180, 1.4222 ),
           new(Option.Type.Call, 100.0, 100.0, 105.0, 0.05, 0.1, 0.15, 270, 0, 1.6729 ),
           new(Option.Type.Call, 100.0, 100.0, 105.0, 0.05, 0.1, 0.15, 270, 90, 0.3565 ),
           new(Option.Type.Call, 100.0, 100.0, 105.0, 0.05, 0.1, 0.15, 270, 180, 0.0004 ),
           new(Option.Type.Call, 100.0, 100.0, 105.0, 0.05, 0.1, 0.35, 270, 0, 5.4071 ),
           new(Option.Type.Call, 100.0, 100.0, 105.0, 0.05, 0.1, 0.35, 270, 90, 2.1359 ),
           new(Option.Type.Call, 100.0, 100.0, 105.0, 0.05, 0.1, 0.35, 270, 180, 0.1552 )];

         DayCounter dc = new Actual360();
         Settings.setEvaluationDate(today_);

         foreach (var l in cases)
         {
            var spot = new SimpleQuote(l.spot);
            var qTS = Utilities.flatRate(today_, l.dividendYield, dc);
            var rTS = Utilities.flatRate(today_, l.riskFreeRate, dc);
            var volTS = Utilities.flatVol(today_, l.volatility, dc);
            var averageType = Average.Type.Arithmetic;
            var average = new SimpleQuote(l.currentAverage);
            var payoff = new PlainVanillaPayoff(l.type, l.strike);
            var startDate = today_ - (int)l.elapsed;
            var maturity = startDate + l.length;
            var exercise = new EuropeanExercise(maturity);
            var stochProcess = new BlackScholesMertonProcess(new Handle<Quote>(spot), new Handle<YieldTermStructure>(qTS),
               new Handle<YieldTermStructure>(rTS), new Handle<BlackVolTermStructure>(volTS));

            IPricingEngine engine = new ContinuousArithmeticAsianLevyEngine(stochProcess, new Handle<Quote>(average), startDate);
            var option = new ContinuousAveragingAsianOption(averageType, payoff, exercise);
            option.setPricingEngine(engine);

            var calculated = option.NPV();
            var expected = l.result;
            var tolerance = 1.0e-4;
            var error = Math.Abs(expected-calculated);
            if (error > tolerance)
            {
               QAssert.Fail(
                  "Asian option with Levy engine:"
                  + "\n    spot:            " + l.spot + "\n    current average: "
                  + l.currentAverage + "\n    strike:          " + l.strike
                  + "\n    dividend yield:  " + l.dividendYield + "\n    risk-free rate:  "
                  + l.riskFreeRate + "\n    volatility:      " + l.volatility
                  + "\n    reference date:  " + today_ + "\n    length:          " + l.length
                  + "\n    elapsed:         " + l.elapsed + "\n    expected value:  " + expected
                  + "\n    calculated:      " + calculated + "\n    error:           " + error);
            }
         }
      }

      [Fact]
      public void testAnalyticContinuousGeometricAveragePriceHeston()
      {
         // Testing analytic continuous geometric Asians under Heston
         // data from "Pricing of Geometric Asian Options under Heston's Stochastic
         // Volatility Model", Kim & Wee, Quantitative Finance, 14:10, 1795-1809, 2011
         // 73, 348 and 1095 are 0.2, 1.5 and 3.0 years respectively in Actual365Fixed
         int[] days = [73, 73, 73, 73, 73, 548, 548, 548, 548, 548, 1095, 1095, 1095, 1095, 1095];
         double[] strikes = [90.0, 95.0, 100.0, 105.0, 110.0, 90.0, 95.0, 100.0, 105.0, 110.0, 90.0, 95.0,
            100.0, 105.0, 110.0];

         // Prices from Table 1 (params obey Feller condition)
         double[] prices = [10.6571, 6.5871, 3.4478, 1.4552, 0.4724, 16.5030, 13.7625, 11.3374, 9.2245,
            7.4122, 20.5102, 18.3060, 16.2895, 14.4531, 12.7882];

         // Prices from Table 4 (params do not obey Feller condition)
         double[] prices_2 = [10.6425, 6.4362, 3.1578, 1.1936, 0.3609, 14.9955, 11.6707, 8.7767, 6.3818,
            4.5118, 18.1219, 15.2009, 12.5707, 10.2539, 8.2611];

         // 0.2 and 3.0 match to 1e-4. Unfortunatly 1.5 corresponds to 547.5 days, 547 and 548
         // bound the expected answer but are both out by ~5e-3
         var tolerance = 1.0e-2;

         DayCounter dc = new Actual365Fixed();
         Settings.setEvaluationDate(today_);
         var type = Option.Type.Call;
         var averageType = Average.Type.Geometric;

         var spot = new Handle<Quote>(new SimpleQuote(100));
         var qRate = new SimpleQuote(0.0);
         var qTS = Utilities.flatRate(today_, qRate, dc);
         var rRate = new SimpleQuote(0.05);
         var rTS = Utilities.flatRate(today_, rRate, dc);

         var v0 = 0.09;
         var kappa = 1.15;
         var theta = 0.348;
         var sigma = 0.39;
         var rho = -0.64;

         var hestonProcess = new HestonProcess(new Handle<YieldTermStructure>(rTS),
            new Handle<YieldTermStructure>(qTS), spot, v0, kappa, theta, sigma, rho);

         var engine = new AnalyticContinuousGeometricAveragePriceAsianHestonEngine(hestonProcess);

         for (var i = 0; i < strikes.Length; i++)
         {
            var strike = strikes[i];
            var day = days[i];
            var expected = prices[i];

            var expiryDate = today_ + new Period(day, TimeUnit.Days);

            var europeanExercise = new EuropeanExercise(expiryDate);
            var payoff = new PlainVanillaPayoff(type, strike);

            var option = new ContinuousAveragingAsianOption(averageType, payoff, europeanExercise);
            option.setPricingEngine(engine);

            var calculated = option.NPV();

            if (Math.Abs(calculated - expected) > tolerance)
            {
               REPORT_FAILURE("value", averageType, 1.0, 0, [], payoff, europeanExercise,
                  spot.link.value(), qRate.value(), rRate.value(), today_, Math.Sqrt(v0), expected, calculated, tolerance);
            }
         }

         var v0_2 = 0.09;
         var kappa_2 = 2.0;
         var theta_2 = 0.09;
         var sigma_2 = 1.0;
         var rho_2 = -0.3;

         var hestonProcess_2 = new HestonProcess(new Handle<YieldTermStructure>(rTS),
            new Handle<YieldTermStructure>(qTS), spot, v0_2, kappa_2, theta_2, sigma_2, rho_2);

         var engine_2 = new AnalyticContinuousGeometricAveragePriceAsianHestonEngine(hestonProcess_2);

         for (var i = 0; i < strikes.Length; i++)
         {
            var strike = strikes[i];
            var day = days[i];
            var expected = prices_2[i];

            var expiryDate = today_ + new Period(day, TimeUnit.Days);

            var europeanExercise = new EuropeanExercise(expiryDate);
            var payoff = new PlainVanillaPayoff(type, strike);

            var option = new ContinuousAveragingAsianOption(averageType, payoff, europeanExercise);
            option.setPricingEngine(engine_2);

            var calculated = option.NPV();

            if (Math.Abs(calculated - expected) > tolerance)
            {
               REPORT_FAILURE("value", averageType, 1.0, 0, [], payoff, europeanExercise,
                  spot.link.value(), qRate.value(), rRate.value(), today_, Math.Sqrt(v0), expected, calculated, tolerance);
            }
         }

         // Also test the continuous data from the authors' subsequent paper
         // data from "A Recursive Method for Discretely Monitored Geometric Asian Option
         // Prices", Kim, Kim, Kim & Wee, Bull. Korean Math. Soc. 53, 733-749, 2016
         // 73, 348 and 1095 are 0.2, 1.5 and 3.0 years respectively in Actual365Fixed
         int[] days_3 = [30, 91, 182, 365, 730, 1095, 30, 91, 182, 365, 730, 1095, 30,
            91, 182, 365, 730, 1095];
         double[] strikes_3 = [90, 90, 90, 90, 90, 90, 100, 100, 100, 100, 100, 100, 110,
            110, 110, 110, 110, 110];

         // 30-day options need wider tolerance due to the day-bracket issue discussed above
         double[] tol_3 = [2.0e-2, 1.0e-2, 1.0e-2, 1.0e-2, 1.0e-2, 1.0e-2, 2.0e-2, 1.0e-2,
            1.0e-2, 1.0e-2, 1.0e-2, 1.0e-2, 2.0e-2, 1.0e-2, 1.0e-2, 1.0e-2,
            1.0e-2, 1.0e-2];

         // Prices from Tables 1, 2 and 3
         double[] prices_3 =  [10.1513, 10.8175, 11.8664, 13.5931, 16.0988, 17.9475, 2.0472,
            3.5735, 5.0588, 7.1132, 9.9139, 11.9959, 0.0350, 0.4869,
            1.3376, 2.8569, 5.2804, 7.2682];

         // Note that although these parameters look similar to the first set above, theta
         // is a factor of 10 smaller. I guess there is a mis-transcription somewhere!
         var v0_3 = 0.09;
         var kappa_3 = 1.15;
         var theta_3 = 0.0348;
         var sigma_3 = 0.39;
         var rho_3 = -0.64;

         var hestonProcess_3 = new HestonProcess(new Handle<YieldTermStructure>(rTS),
            new Handle<YieldTermStructure>(qTS), spot, v0_3, kappa_3, theta_3, sigma_3, rho_3);

         var engine_3 = new AnalyticContinuousGeometricAveragePriceAsianHestonEngine(hestonProcess_3);

         for (var i = 0; i < strikes_3.Length; i++)
         {
            var strike = strikes_3[i];
            var day = days_3[i];
            var expected = prices_3[i];
            var tolerance2 = tol_3[i];

            var expiryDate = today_ + new Period(day, TimeUnit.Days);
            var europeanExercise = new EuropeanExercise(expiryDate);
            var payoff = new PlainVanillaPayoff(type, strike);

            var option = new ContinuousAveragingAsianOption(averageType, payoff, europeanExercise);
            option.setPricingEngine(engine_3);

            var calculated = option.NPV();

            if (Math.Abs(calculated - expected) > tolerance2)
            {
               REPORT_FAILURE("value", averageType, 1.0, 0, [], payoff, europeanExercise,
                  spot.link.value(), qRate.value(), rRate.value(), today_, Math.Sqrt(v0), expected, calculated, tolerance2);
            }
         }
      }

      [Fact]
      public void testAnalyticDiscreteGeometricAveragePriceHeston()
      {
         // Testing analytic discrete geometric average-price Asians under Heston
         // 30-day options need wider tolerance due to uncertainty around what "weekly
         // fixing" dates mean over a 30-day month!
         double[] tol = [3.0e-2, 2.0e-2, 2.0e-2, 2.0e-2, 3.0e-2, 4.0e-2, 8.0e-2, 1.0e-2,
            2.0e-2, 3.0e-2, 3.0e-2, 4.0e-2, 2.0e-2, 1.0e-2, 1.0e-2, 2.0e-2,
            3.0e-2, 4.0e-2];

         DayCounter dc = new Actual365Fixed();
         Settings.setEvaluationDate(today_);

         var spot = new Handle<Quote>(new SimpleQuote(100));
         var qRate = new SimpleQuote(0.0);
         var qTS = Utilities.flatRate(today_, qRate, dc);
         var rRate = new SimpleQuote(0.05);
         var rTS = Utilities.flatRate(today_, rRate, dc);

         var v0 = 0.09;
         var kappa = 1.15;
         var theta = 0.0348;
         var sigma = 0.39;
         var rho = -0.64;

         var hestonProcess = new HestonProcess(new Handle<YieldTermStructure>(rTS),
            new Handle<YieldTermStructure>(qTS), spot, v0, kappa, theta, sigma, rho);

         var engine = new AnalyticDiscreteGeometricAveragePriceAsianHestonEngine(hestonProcess);

         testDiscreteGeometricAveragePriceHeston(engine, tol);
      }

      [Fact]
      public void testDiscreteGeometricAveragePriceHestonPastFixings()
      {

         // Testing Analytic vs MC for seasoned discrete geometric Asians under Heston
         // 30-day options need wider tolerance due to uncertainty around what "weekly
         // fixing" dates mean over a 30-day month!

         int[] days = [30, 90, 180, 360, 720];
         double[] strikes = [90, 100, 110];

         double[][][] tol = [[[
                              0.04, // strike=90, days=30, k=0
                              0.04, // strike=90, days=30, k=1
                          ],
                          [
                              0.04, // strike=90, days=90, k=0
                              0.04, // strike=90, days=90, k=1
                          ],
                          [
                              0.04, // strike=90, days=180, k=0
                              0.04, // strike=90, days=180, k=1
                          ],
                          [
                              0.05, // strike=90, days=360, k=0
                              0.04, // strike=90, days=360, k=1
                          ],
                          [
                              0.04, // strike=90, days=720, k=0
                              0.04, // strike=90, days=720, k=1
                          ]],

                          [[
                              0.04, // strike=100, days=30, k=0
                              0.04, // strike=100, days=30, k=1
                          ],
                          [
                              0.04, // strike=100, days=90, k=0
                              0.04, // strike=100, days=90, k=1
                          ],
                          [
                              0.04, // strike=100, days=180, k=0
                              0.04, // strike=100, days=180, k=1
                          ],
                          [
                              0.06, // strike=100, days=360, k=0
                              0.06, // strike=100, days=360, k=1
                          ],
                          [
                              0.06, // strike=100, days=720, k=0
                              0.05, // strike=100, days=720, k=1
                          ]],

                         [[
                              0.04, // strike=110, days=30, k=0
                              0.04, // strike=110, days=30, k=1
                          ],
                          [
                              0.04, // strike=110, days=90, k=0
                              0.04, // strike=110, days=90, k=1
                          ],
                          [
                              0.04, // strike=110, days=180, k=0
                              0.04, // strike=110, days=180, k=1
                          ],
                          [
                              0.05, // strike=110, days=360, k=0
                              0.04, // strike=110, days=360, k=1
                          ],
                          [
                              0.06, // strike=110, days=720, k=0
                              0.05, // strike=110, days=720, k=1
                          ]]];

          DayCounter dc = new Actual365Fixed();
          Settings.setEvaluationDate(today_);

          var spot=new Handle<Quote>(new SimpleQuote(100));
          var qRate = new SimpleQuote(0.0);
          var qTS = Utilities.flatRate(today_, qRate, dc);
          var rRate = new SimpleQuote(0.05);
          var rTS = Utilities.flatRate(today_, rRate, dc);

          var v0 = 0.09;
          var kappa = 1.15;
          var theta = 0.0348;
          var sigma = 0.39;
          var rho = -0.64;

          var hestonProcess = new HestonProcess(new Handle<YieldTermStructure>(rTS),
             new Handle<YieldTermStructure>(qTS), spot, v0, kappa, theta, sigma, rho);

          var analyticEngine = new AnalyticDiscreteGeometricAveragePriceAsianHestonEngine(hestonProcess);

          var mcEngine = new MakeMCDiscreteGeometricAPHestonEngine<LowDiscrepancy, Statistics>(hestonProcess)
                  .withSamples(8191)
                  .withSeed(43).value();

          var type = Option.Type.Call;
          var averageType = Average.Type.Geometric;

         for (var strike_index = 0; strike_index < strikes.Length; strike_index++)
         {
            for (var day_index = 0; day_index < days.Length; day_index++)
            {
               for (var k=0; k<2; k++)
               {
                  var futureFixings = (int)Math.Floor(days[day_index] / 30.0);
                  var fixingDates = new InitializedList<Date>(futureFixings);
                  var expiryDate = today_ + new Period(days[day_index] , TimeUnit.Days);

                  for (var i=futureFixings-1; i>=0; i--)
                  {
                     fixingDates[i] = expiryDate - i * 30;
                  }

                  var europeanExercise = new EuropeanExercise(expiryDate);
                  var payoff = new PlainVanillaPayoff(type, strikes[strike_index]);

                  var runningAccumulator = 1.0;
                  var pastFixingsCount = 0;
                  if (k == 0)
                  {
                     runningAccumulator = 100.0;
                     pastFixingsCount = 1;
                  }
                  else
                  {
                     runningAccumulator = 95.0 * 100.0 * 105.0;
                     pastFixingsCount = 3;
                  }

                  var option = new DiscreteAveragingAsianOption(averageType, runningAccumulator, pastFixingsCount,
                     fixingDates, payoff, europeanExercise);

                  option.setPricingEngine(analyticEngine);
                  var analyticPrice = option.NPV();

                  option.setPricingEngine(mcEngine);
                  var mcPrice = option.NPV();

                  var tolerance = tol[strike_index][day_index][k];

                  if (Math.Abs(analyticPrice-mcPrice) > tolerance) {
                    REPORT_FAILURE("value", averageType, runningAccumulator, pastFixingsCount,
                                   [], payoff, europeanExercise, spot.link.value(),
                                   qRate.value(), rRate.value(), today_,
                                   Math.Sqrt(v0), analyticPrice, mcPrice, tolerance);
                  }
               }
            }
         }
      }
   }
}

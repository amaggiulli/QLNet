/*
 Copyright (C) 2008 Toyin Akin (toyin_akin@hotmail.com)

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

namespace QLNet
{
   /// <summary>
   /// Pricing engine for American options with Ju quadratic approximation.
   /// </summary>
   /// <remarks>
   /// Reference: "An Approximate Formula for Pricing American Options",
   /// Journal of Derivatives, Winter 1999, Ju, N.
   /// Warning: the Barone-Adesi-Whaley critical commodity price calculation is used.
   /// It has not been modified to determine whether Ju's method is faster; Ju does not
   /// specify how the critical stock-price equation is solved. The BAW method gives
   /// answers with the same accuracy as reported in Ju (1999).
   /// </remarks>
   /// <internalremarks>
   /// TEST: the correctness of the returned value is tested by reproducing results
   /// available in the literature.
   /// </internalremarks>
   public class JuQuadraticApproximationEngine : VanillaOption.Engine
   {
      //     An Approximate Formula for Pricing American Options
      //        Journal of Derivatives Winter 1999
      //        Ju, N.
      //

      private GeneralizedBlackScholesProcess process_;

      public JuQuadraticApproximationEngine(GeneralizedBlackScholesProcess process)
      {
         process_ = process;
         process_.registerWith(update);
      }

      public override void calculate()
      {
         Utils.QL_REQUIRE(arguments_.exercise.type() == Exercise.Type.American, () => "not an American Option");

         AmericanExercise ex = arguments_.exercise as AmericanExercise;

         Utils.QL_REQUIRE(ex != null, () => "non-American exercise given");

         Utils.QL_REQUIRE(!ex.payoffAtExpiry(), () => "payoff at expiry not handled");

         StrikedTypePayoff payoff = arguments_.payoff as StrikedTypePayoff;
         Utils.QL_REQUIRE(payoff != null, () => "non-striked payoff given");

         double variance = process_.blackVolatility().link.blackVariance(ex.lastDate(), payoff.strike());
         double dividendDiscount = process_.dividendYield().link.discount(ex.lastDate());
         double riskFreeDiscount = process_.riskFreeRate().link.discount(ex.lastDate());
         double spot = process_.stateVariable().link.value();

         Utils.QL_REQUIRE(spot > 0.0, () => "negative or null underlying given");

         double forwardPrice = spot * dividendDiscount / riskFreeDiscount;
         BlackCalculator black = new BlackCalculator(payoff, forwardPrice, Math.Sqrt(variance), riskFreeDiscount);

         if (dividendDiscount >= 1.0 && payoff.optionType() == Option.Type.Call)
         {
            // early exercise never optimal
            results_.value = black.value();
            results_.delta = black.delta(spot);
            results_.deltaForward = black.deltaForward();
            results_.elasticity = black.elasticity(spot);
            results_.gamma = black.gamma(spot);

            DayCounter rfdc = process_.riskFreeRate().link.dayCounter();
            DayCounter divdc = process_.dividendYield().link.dayCounter();
            DayCounter voldc = process_.blackVolatility().link.dayCounter();
            double t = rfdc.yearFraction(process_.riskFreeRate().link.referenceDate(), arguments_.exercise.lastDate());
            results_.rho = black.rho(t);

            t = divdc.yearFraction(process_.dividendYield().link.referenceDate(), arguments_.exercise.lastDate());
            results_.dividendRho = black.dividendRho(t);

            t = voldc.yearFraction(process_.blackVolatility().link.referenceDate(), arguments_.exercise.lastDate());
            results_.vega = black.vega(t);
            results_.theta = black.theta(spot, t);
            results_.thetaPerDay = black.thetaPerDay(spot, t);

            results_.strikeSensitivity = black.strikeSensitivity();
            results_.itmCashProbability = black.itmCashProbability();
         }
         else
         {
            // early exercise can be optimal
            CumulativeNormalDistribution cumNormalDist = new CumulativeNormalDistribution();
            NormalDistribution normalDist = new NormalDistribution();

            double tolerance = 1e-6;
            double Sk = BaroneAdesiWhaleyApproximationEngine.criticalPrice(payoff, riskFreeDiscount, dividendDiscount,
                                                                           variance, tolerance);

            double forwardSk = Sk * dividendDiscount / riskFreeDiscount;

            double alpha = -2.0 * Math.Log(riskFreeDiscount) / (variance);
            double beta = 2.0 * Math.Log(dividendDiscount / riskFreeDiscount) / (variance);
            double h = 1 - riskFreeDiscount;
            double phi = 0;
            switch (payoff.optionType())
            {
               case Option.Type.Call:
                  phi = 1;
                  break;
               case Option.Type.Put:
                  phi = -1;
                  break;
               default:
                  Utils.QL_FAIL("invalid option type");
                  break;
            }
            //it can throw: to be fixed
            // FLOATING_POINT_EXCEPTION
            double temp_root = Math.Sqrt((beta - 1) * (beta - 1) + (4 * alpha) / h);
            double lambda = (-(beta - 1) + phi * temp_root) / 2;
            double lambda_prime = -phi * alpha / (h * h * temp_root);

            double black_Sk = Utils.blackFormula(payoff.optionType(), payoff.strike(), forwardSk, Math.Sqrt(variance)) *
                              riskFreeDiscount;
            double hA = phi * (Sk - payoff.strike()) - black_Sk;

            double d1_Sk = (Math.Log(forwardSk / payoff.strike()) + 0.5 * variance) / Math.Sqrt(variance);
            double d2_Sk = d1_Sk - Math.Sqrt(variance);
            double part1 = forwardSk * normalDist.value(d1_Sk) / (alpha * Math.Sqrt(variance));
            double part2 = -phi * forwardSk * cumNormalDist.value(phi * d1_Sk) * Math.Log(dividendDiscount) /
                           Math.Log(riskFreeDiscount);
            double part3 = +phi * payoff.strike() * cumNormalDist.value(phi * d2_Sk);
            double V_E_h = part1 + part2 + part3;

            double b = (1 - h) * alpha * lambda_prime / (2 * (2 * lambda + beta - 1));
            double c = -((1 - h) * alpha / (2 * lambda + beta - 1)) *
                       (V_E_h / (hA) + 1 / h + lambda_prime / (2 * lambda + beta - 1));
            double temp_spot_ratio = Math.Log(spot / Sk);
            double chi = temp_spot_ratio * (b * temp_spot_ratio + c);

            if (phi * (Sk - spot) > 0)
            {
               results_.value = black.value() + hA * Math.Pow((spot / Sk), lambda) / (1 - chi);

               double temp_chi_prime = (2 * b / spot) * Math.Log(spot / Sk);
               double chi_prime = temp_chi_prime + c / spot;
               double chi_double_prime = 2 * b / (spot * spot) - temp_chi_prime / spot - c / (spot * spot);
               double d1_S = (Math.Log(forwardPrice / payoff.strike()) + 0.5 * variance) / Math.Sqrt(variance);
               // the first terms are the Black-Scholes delta and gamma at the spot, not at the critical price
               results_.delta = phi * dividendDiscount * cumNormalDist.value(phi * d1_S) +
                                (lambda / (spot * (1 - chi)) + chi_prime / ((1 - chi) * (1 - chi))) *
                                (phi * (Sk - payoff.strike()) - black_Sk) * Math.Pow((spot / Sk), lambda);

               results_.gamma = dividendDiscount * normalDist.value(phi * d1_S) / (spot * Math.Sqrt(variance)) +
                                (2 * lambda * chi_prime / (spot * (1 - chi) * (1 - chi)) +
                                 2 * chi_prime * chi_prime / ((1 - chi) * (1 - chi) * (1 - chi)) +
                                 chi_double_prime / ((1 - chi) * (1 - chi)) +
                                 lambda * (lambda - 1) / (spot * spot * (1 - chi))) *
                                (phi * (Sk - payoff.strike()) - black_Sk) * Math.Pow((spot / Sk), lambda);
            }
            else
            {
               results_.value = phi * (spot - payoff.strike());
               results_.delta = phi;
               results_.gamma = 0;
            }
         } // end of "early exercise can be optimal"
      }
   }

}

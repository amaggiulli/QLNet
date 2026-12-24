/*
 Copyright (C) 2026 Andrea Maggiulli (a.maggiulli@gmail.com)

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
   /// Spot adjustment for the escrowed dividend model
   /// </summary>
   public class EscrowedDividendAdjustment
   {
      public EscrowedDividendAdjustment(DividendSchedule dividendSchedule,
                                        Handle<YieldTermStructure> rTS,
                                        Handle<YieldTermStructure> qTS,
                                        Func<Date, double> toTime,
                                        double maturity)
      {
         dividendSchedule_ = dividendSchedule;
         rTS_ = rTS;
         qTS_ = qTS;
         toTime_ = toTime;
         maturity_ = maturity;
      }

      /// <summary>
      /// Minus the value at time t of the dividends paid between t and maturity
      /// </summary>
      public double dividendAdjustment(double t)
      {
         double divAdj = 0.0;
         foreach (Dividend dividend in dividendSchedule_)
         {
            double divTime = toTime_(dividend.date());

            if (divTime >= t && divTime <= maturity_)
            {
               divAdj -= dividend.amount()
                         * rTS_.link.discount(divTime) / rTS_.link.discount(t)
                         * qTS_.link.discount(t) / qTS_.link.discount(divTime);
            }
         }

         return divAdj;
      }

      public Handle<YieldTermStructure> riskFreeRate() { return rTS_; }
      public Handle<YieldTermStructure> dividendYield() { return qTS_; }

      private readonly DividendSchedule dividendSchedule_;
      private readonly Handle<YieldTermStructure> rTS_, qTS_;
      private readonly Func<Date, double> toTime_;
      private readonly double maturity_;
   }
}

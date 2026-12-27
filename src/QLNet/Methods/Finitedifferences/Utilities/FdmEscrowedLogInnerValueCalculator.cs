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
   /// Inner value for the escrowed dividend model
   /// </summary>
   /// <remarks>
   /// The mesher holds the logarithm of the spot net of the escrowed dividends;
   /// the payoff is evaluated on the full spot.
   /// </remarks>
   public class FdmEscrowedLogInnerValueCalculator : FdmInnerValueCalculator
   {
      public FdmEscrowedLogInnerValueCalculator(EscrowedDividendAdjustment escrowedDividendAdj,
                                                Payoff payoff,
                                                FdmMesher mesher,
                                                int direction)
      {
         escrowedDividendAdj_ = escrowedDividendAdj;
         payoff_ = payoff;
         mesher_ = mesher;
         direction_ = direction;
      }

      public override double innerValue(FdmLinearOpIterator iter, double t)
      {
         double s_t = Math.Exp(mesher_.location(iter, direction_));
         double spot = s_t - escrowedDividendAdj_.dividendAdjustment(t);

         return payoff_.value(spot);
      }

      public override double avgInnerValue(FdmLinearOpIterator iter, double t)
      {
         return innerValue(iter, t);
      }

      private readonly EscrowedDividendAdjustment escrowedDividendAdj_;
      private readonly Payoff payoff_;
      private readonly FdmMesher mesher_;
      private readonly int direction_;
   }
}

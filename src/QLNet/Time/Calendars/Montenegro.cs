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

namespace QLNet
{
   /// <summary>
   /// Montenegrin calendars
   /// </summary>
   /// <remarks>
   /// Holidays for the Montenegro Stock Exchange:
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st and 2nd
   /// Labour Day, May 1st and 2nd
   /// Independence Day, May 21st and 22nd
   /// Statehood Day, July 13th and 14th
   /// Njegos Day, November 13th and 14th
   /// </remarks>
   public class Montenegro : Calendar
   {
      public Montenegro(Market m = Market.MNSE)
      {
         // all calendar instances on the same market share the same implementation instance
         switch (m)
         {
            case Market.MNSE:
               _impl = Impl.Singleton;
               break;
            default:
               Utils.QL_FAIL("unknown market");
               break;
         }
      }

      /// <summary>
      /// Available Montenegrin calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Montenegro Stock Exchange calendar.
         /// </summary>
         MNSE
      }

      private sealed class Impl : WesternImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Montenegro Stock Exchange"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            var d = date.Day;
            var m = (Month)date.Month;
            if (isWeekend(w)
                // New Year's Day
                || (d == 1 && m == Month.January)
                // New Year Holiday
                || (d == 2 && m == Month.January)
                // Labour Day
                || (d == 1 && m == Month.May)
                // Labour Day Holiday
                || (d == 2 && m == Month.May)
                // Independence Day
                || (d == 21 && m == Month.May)
                // Independence Day Holiday
                || (d == 22 && m == Month.May)
                // Statehood Day
                || (d == 13 && m == Month.July)
                // Statehood Day Holiday
                || (d == 14 && m == Month.July)
                // Njegos Day
                || (d == 13 && m == Month.November)
                // Njegos Day Holiday
                || (d == 14 && m == Month.November))
               return false;
            return true;
         }
      }
   }
}

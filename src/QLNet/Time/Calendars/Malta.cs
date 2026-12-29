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
   /// Maltese calendars
   /// </summary>
   /// <remarks>
   /// Holidays for the Malta Stock Exchange:
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st
   /// January 2nd
   /// St. Paul's Shipwreck, February 10th
   /// St. Joseph's Day, March 19th
   /// Freedom Day, March 31st
   /// Good Friday
   /// Easter Monday
   /// Labour Day, May 1st
   /// Sette Giugno, June 7th
   /// Imnarja (Feast of Saints Peter and Paul), June 29th
   /// Assumption of Mary, August 15th
   /// Our Lady of Victories (Nativity of Mary), September 8th
   /// Independence Day, September 21st
   /// Immaculate Conception, December 8th
   /// Republic Day, December 13th
   /// Christmas Eve, December 24th
   /// Christmas Day, December 25th
   /// Boxing Day, December 26th
   /// New Year's Eve, December 31st
   /// </remarks>
   public class Malta : Calendar
   {
      public Malta(Market m = Market.MSE)
      {
         // all calendar instances on the same market share the same implementation instance
         switch (m)
         {
            case Market.MSE:
               _impl = Impl.Singleton;
               break;
            default:
               Utils.QL_FAIL("unknown market");
               break;
         }
      }

      /// <summary>
      /// Available Maltese calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Malta Stock Exchange calendar.
         /// </summary>
         MSE
      }

      private sealed class Impl : WesternImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Malta Stock Exchange"; }
         // Fixed-date holidays
         private static bool isFixedHoliday(int d, Month m)
         {
            switch (m)
            {
               case Month.January:
                  return d == 1 // New Year's Day
                         || d == 2; // January 2nd (exchange holiday)
               case Month.February:
                  return d == 10; // St. Paul's Shipwreck
               case Month.March:
                  return d == 19 // St. Joseph's Day
                         || d == 31; // Freedom Day
               case Month.May:
                  return d == 1; // Labour Day
               case Month.June:
                  return d == 7 // Sette Giugno
                         || d == 29; // Imnarja (Feast of Saints Peter and Paul)
               case Month.August:
                  return d == 15; // Assumption of Mary
               case Month.September:
                  return d == 8 // Our Lady of Victories (Nativity of Mary)
                         || d == 21; // Independence Day
               case Month.December:
                  return d == 8 // Immaculate Conception
                         || d == 13 // Republic Day
                         || d == 24 // Christmas Vigil
                         || d == 25 // Christmas Day
                         || d == 26 // Boxing Day (occasionally observed by MSE)
                         || d == 31; // New Year's Eve (non-trading)
               default:
                  return false;
            }
         }

         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var em = easterMonday(date.Year);
            if (isWeekend(w)
                // Good Friday
                || (dd == em - 3)
                // Easter Monday (exchange holiday)
                || (dd == em)
                || isFixedHoliday(d, m))
               return false;
            return true;
         }
      }
   }
}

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
   /// Slovenian calendars
   /// </summary>
   /// <remarks>
   /// Holidays for the Ljubljana stock exchange:
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st and 2nd
   /// Preseren Day, the Slovenian Cultural Holiday, February 8th
   /// Good Friday
   /// Easter Monday
   /// Day of Uprising Against Occupation, April 27th
   /// May Day, May 1st and 2nd
   /// Statehood Day, June 25th
   /// Assumption of Mary, August 15th
   /// Public holiday after the floods, August 14th 2023
   /// Reformation Day, October 31st
   /// Remembrance Day, November 1st
   /// Christmas Eve, December 24th
   /// Christmas, December 25th
   /// St. Stephen, December 26th
   /// New Year's Eve, December 31st
   /// </remarks>
   public class Slovenia : Calendar
   {
      public Slovenia(Market m = Market.LSE)
      {
         // all calendar instances on the same market share the same implementation instance
         switch (m)
         {
            case Market.LSE:
               _impl = Impl.Singleton;
               break;
            default:
               Utils.QL_FAIL("unknown market");
               break;
         }
      }

      /// <summary>
      /// Available Slovenian calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Ljubljana stock exchange calendar.
         /// </summary>
         LSE
      }

      private sealed class Impl : WesternImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Ljubljana stock exchange"; }
         // Fixed-date holidays
         private static bool isFixedHoliday(int d, Month m)
         {
            switch (m)
            {
               case Month.January:
                  return d == 1 // New Year's Day
                         || d == 2; // New Year's Holiday
               case Month.February:
                  return d == 8; // Preseren Day, the Slovenian Cultural Holiday
               case Month.April:
                  return d == 27; // Day of Uprising Against Occupation
               case Month.May:
                  return d == 1 // May Day
                         || d == 2; // May Day Holiday
               case Month.June:
                  return d == 25; // Statehood Day
               case Month.August:
                  return d == 15; // Assumption of Mary
               case Month.October:
                  return d == 31; // Reformation Day
               case Month.November:
                  return d == 1; // Remembrance Day
               case Month.December:
                  return d == 24 // Christmas Eve
                         || d == 25 // Christmas
                         || d == 26 // St. Stephen
                         || d == 31; // New Year's Eve
               default:
                  return false;
            }
         }

         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            var em = easterMonday(y);
            if (isWeekend(w)
                // Good Friday
                || (dd == em - 3)
                // Easter Monday
                || (dd == em)
                // Public holiday after the floods
                || (d == 14 && m == Month.August && y == 2023)
                || isFixedHoliday(d, m))
               return false;
            return true;
         }
      }
   }
}

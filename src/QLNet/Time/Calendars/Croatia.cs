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
   /// Croatian calendars
   /// </summary>
   /// <remarks>
   /// Holidays for the Zagreb stock exchange:
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st
   /// Epiphany, January 6th
   /// Good Friday (since 2016)
   /// Easter Monday
   /// Labour Day, May 1st
   /// National Day, May 30th
   /// Corpus Christi
   /// Anti-Fascist Struggle Day, June 22nd
   /// Victory and Homeland Thanksgiving Day and the Day of Croatian Defenders, August 5th
   /// Assumption of Mary, August 15th
   /// All Saints' Day, November 1st
   /// Remembrance Day for the Victims of the Homeland War and of Vukovar and Skabrnja, November 18th
   /// Christmas Eve, December 24th
   /// Christmas, December 25th
   /// St. Stephen, December 26th
   /// New Year's Eve, December 31st
   /// Parliamentary election, April 17th 2024
   /// </remarks>
   public class Croatia : Calendar
   {
      public Croatia(Market m = Market.ZSE)
      {
         // all calendar instances on the same market share the same implementation instance
         switch (m)
         {
            case Market.ZSE:
               _impl = Impl.Singleton;
               break;
            default:
               Utils.QL_FAIL("unknown market");
               break;
         }
      }

      /// <summary>
      /// Available Croatian calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Zagreb stock exchange calendar.
         /// </summary>
         ZSE
      }

      private sealed class Impl : WesternImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Zagreb stock exchange"; }
         // Fixed-date holidays
         private static bool isFixedHoliday(int d, Month m)
         {
            switch (m)
            {
               case Month.January:
                  return d == 1 // New Year's Day
                         || d == 6; // Epiphany
               case Month.May:
                  return d == 1 // Labour Day
                         || d == 30; // National Day
               case Month.June:
                  return d == 22; // Anti-Fascist Struggle Day
               case Month.August:
                  return d == 5 // Victory and Homeland Thanksgiving Day and the Day of Croatian Defenders
                         || d == 15; // Assumption of Mary
               case Month.November:
                  return d == 1 // All Saints' Day
                         || d == 18; // Remembrance Day for the Victims of the Homeland War and of Vukovar and Skabrnja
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
                || (dd == em - 3 && y >= 2016)
                // Easter Monday
                || (dd == em)
                // Corpus Christi
                || (dd == em + 59)
                // Parliamentary election
                || (d == 17 && m == Month.April && y == 2024)
                || isFixedHoliday(d, m))
               return false;
            return true;
         }
      }
   }
}

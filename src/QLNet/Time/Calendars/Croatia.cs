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

      private class Impl : WesternImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Zagreb stock exchange"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            var em = easterMonday(y);
            if (isWeekend(w)
                // New Year's Day
                || (d == 1 && m == Month.January)
                // Epiphany
                || (d == 6 && m == Month.January)
                // Good Friday
                || (dd == em - 3 && y >= 2016)
                // Easter Monday
                || (dd == em)
                // Labour Day
                || (d == 1 && m == Month.May)
                // National Day
                || (d == 30 && m == Month.May)
                // Corpus Christi
                || (dd == em + 59)
                // Anti-Fascist Struggle Day
                || (d == 22 && m == Month.June)
                // Victory and Homeland Thanksgiving Day and the Day of Croatian Defenders
                || (d == 5 && m == Month.August)
                // Assumption of Mary
                || (d == 15 && m == Month.August)
                // All Saints' Day
                || (d == 1 && m == Month.November)
                // Remembrance Day for the Victims of the Homeland War and of Vukovar and Skabrnja
                || (d == 18 && m == Month.November)
                // Christmas Eve
                || (d == 24 && m == Month.December)
                // Christmas
                || (d == 25 && m == Month.December)
                // St. Stephen
                || (d == 26 && m == Month.December)
                // New Year's Eve
                || (d == 31 && m == Month.December)
                // Parliamentary election
                || (d == 17 && m == Month.April && y == 2024))
               return false;
            return true;
         }
      }
   }
}

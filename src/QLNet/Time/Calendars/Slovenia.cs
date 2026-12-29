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

      private class Impl : WesternImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Ljubljana stock exchange"; }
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
                // New Year's Holiday
                || (d == 2 && m == Month.January)
                // Preseren Day, the Slovenian Cultural Holiday
                || (d == 8 && m == Month.February)
                // Good Friday
                || (dd == em - 3)
                // Easter Monday
                || (dd == em)
                // Day of Uprising Against Occupation
                || (d == 27 && m == Month.April)
                // May Day
                || (d == 1 && m == Month.May)
                // May Day Holiday
                || (d == 2 && m == Month.May)
                // Statehood Day
                || (d == 25 && m == Month.June)
                // Assumption of Mary
                || (d == 15 && m == Month.August)
                // Public holiday after the floods
                || (d == 14 && m == Month.August && y == 2023)
                // Reformation Day
                || (d == 31 && m == Month.October)
                // Remembrance Day
                || (d == 1 && m == Month.November)
                // Christmas Eve
                || (d == 24 && m == Month.December)
                // Christmas
                || (d == 25 && m == Month.December)
                // St. Stephen
                || (d == 26 && m == Month.December)
                // New Year's Eve
                || (d == 31 && m == Month.December))
               return false;
            return true;
         }
      }
   }
}

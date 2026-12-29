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
   /// Serbian calendars
   /// </summary>
   /// <remarks>
   /// Holidays for the Belgrade stock exchange:
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st and 2nd
   /// Orthodox Christmas, January 7th
   /// Statehood Day, February 15th and 16th
   /// Orthodox Good Friday (since 2016)
   /// Orthodox Easter Monday
   /// Labour Day, May 1st and 2nd
   /// Armistice Day, November 11th
   /// When New Year's Day, Statehood Day, Labour Day or Armistice Day falls on a Sunday,
   /// the first following working day is a holiday
   /// Trading system maintenance, December 31st
   /// </remarks>
   public class Serbia : Calendar
   {
      public Serbia(Market m = Market.BSE)
      {
         // all calendar instances on the same market share the same implementation instance
         switch (m)
         {
            case Market.BSE:
               _impl = Impl.Singleton;
               break;
            default:
               Utils.QL_FAIL("unknown market");
               break;
         }
      }

      /// <summary>
      /// Available Serbian calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Belgrade stock exchange calendar.
         /// </summary>
         BSE
      }

      private sealed class Impl : OrthodoxImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Belgrade stock exchange"; }
         // Fixed-date holidays
         private static bool isFixedHoliday(int d, Month m)
         {
            switch (m)
            {
               case Month.January:
                  return d == 1 // New Year
                         || d == 2
                         || d == 7; // Serbian Orthodox Christmas
               case Month.February:
                  return d == 15 // Serbian Statehood Day
                         || d == 16;
               case Month.May:
                  return d == 1 // Labour Day
                         || d == 2;
               case Month.November:
                  return d == 11; // Armistice Day in World War I
               case Month.December:
                  return d == 31; // Trading system maintenance, statistics and data migration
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
                // Orthodox Good Friday
                || (dd == em - 3 && y >= 2016)
                // Orthodox Easter Monday
                || (dd == em)
                // When one of the days of New Year, Statehood Day, Labour Day or
                // Armistice Day falls on a Sunday, the first following working
                // day is a holiday (this does not apply to Christmas and Easter)
                || (d == 3 && m == Month.January && (w == DayOfWeek.Monday || w == DayOfWeek.Tuesday))
                || (d == 17 && m == Month.February && (w == DayOfWeek.Monday || w == DayOfWeek.Tuesday))
                || (d == 3 && m == Month.May && (w == DayOfWeek.Monday || w == DayOfWeek.Tuesday))
                // May 2nd on Easter Sunday: May 3rd is Easter Monday, so the moved holiday is May 4th
                || (d == 4 && m == Month.May && dd == em + 1)
                || (d == 12 && m == Month.November && w == DayOfWeek.Monday)
                || isFixedHoliday(d, m))
               return false;
            return true;
         }
      }
   }
}

/*
 Copyright (C) 2008 Alessandro Duci
 Copyright (C) 2008-2024 Andrea Maggiulli (a.maggiulli@gmail.com)
 Copyright (C) 2008 Siarhei Novik (snovik@gmail.com)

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
   /// Polish calendar
   /// </summary>
   /// <remarks>
   /// Holidays:
   /// Saturdays
   /// Sundays
   /// Easter Monday
   /// Corpus Christi
   /// New Year's Day, January 1st
   /// Epiphany, January 6th (since 2011)
   /// May Day, May 1st
   /// Constitution Day, May 3rd
   /// Assumption of the Blessed Virgin Mary, August 15th
   /// All Saints Day, November 1st
   /// Independence Day, November 11th
   /// Christmas Eve, December 24th (since 2025)
   /// Christmas, December 25th
   /// 2nd Day of Christmas, December 26th
   ///
   /// Additional holidays for the Warsaw Stock Exchange:
   /// Good Friday
   /// Christmas Eve, December 24th
   /// New Year's Eve, December 31st
   /// </remarks>
   public class Poland : Calendar
   {
      /// <summary>
      /// Available Polish calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Poland settlement calendar.
         /// </summary>
         Settlement,

         /// <summary>
         /// Warsaw Stock Exchange calendar.
         /// </summary>
         Wse
      }

      public Poland() : this(Market.Settlement) { }
      public Poland(Market m)
         : base()
      {
         // all calendar instances on the same market share the same
         // implementation instance
         _impl = m switch
         {
            Market.Settlement => Settlement.Singleton,
            Market.Wse => Wse.Singleton,
            _ => throw new ArgumentException("Unknown market: " + m)
         };
      }


      private class Settlement : WesternImpl
      {
         public static readonly Settlement Singleton = new();
         protected Settlement() { }

         public override string name() { return "Poland Settlement"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            var em = easterMonday(y);

            if (isWeekend(w)
                // Easter Monday
                || (dd == em)
                // Corpus Christi
                || (dd == em + 59)
                // New Year's Day
                || (d == 1  && m == Month.January)
                // Epiphany
                || (d == 6 && m == Month.January && y >= 2011)
                // May Day
                || (d == 1  && m == Month.May)
                // Constitution Day
                || (d == 3  && m == Month.May)
                // Assumption of the Blessed Virgin Mary
                || (d == 15  && m == Month.August)
                // All Saints Day
                || (d == 1  && m == Month.November)
                // Independence Day
                || (d == 11  && m == Month.November)
                // Christmas Eve (since 2025)
                || (d == 24 && m == Month.December && y >= 2025)
                // Christmas
                || (d == 25 && m == Month.December)
                // 2nd Day of Christmas
                || (d == 26 && m == Month.December))
               return false;
            return true;
         }
      }

      private class Wse : Settlement
      {
         public new static readonly Wse Singleton = new();

         public override string name() { return "Warsaw stock exchange"; }
         public override bool isBusinessDay(Date date)
         {
            // Additional holidays for Warsaw Stock Exchange
            // see https://www.gpw.pl/session-details
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var em = easterMonday(date.Year);

            if (
                // Good Friday
                (dd == em - 3)
                || (d == 24  && m == Month.December)
                || (d == 31  && m == Month.December)
            ) return false;

            return base.isBusinessDay(date);
         }
      }
   }
}


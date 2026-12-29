/*
 Copyright (C) 2008 Alessandro Duci
 Copyright (C) 2008-2022 Andrea Maggiulli (a.maggiulli@gmail.com)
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
   /// Australian calendar
   /// </summary>
   /// <remarks>
   /// The settlement calendar follows Sydney (New South Wales) banking holidays.
   /// Settlement holidays:
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st (possibly moved to Monday)
   /// Australia Day, January 26th (possibly moved to Monday)
   /// Good Friday
   /// Easter Monday
   /// ANZAC Day, April 25th (with a Monday holiday when it falls on
   /// Sunday up to 2010, and additional holidays on April 27, 2026
   /// and April 26, 2027)
   /// Queen's Birthday, second Monday in June
   /// Bank Holiday, first Monday in August
   /// Labour Day, first Monday in October
   /// APEC public holiday in Sydney, September 7, 2007
   /// Christmas, December 25th (possibly moved to Monday or Tuesday)
   /// Boxing Day, December 26th (possibly moved to Monday or
   /// Tuesday)
   /// National Day of Mourning for Her Majesty, September 22, 2022
   /// </remarks>
   public class Australia : Calendar
   {
      // Australian calendars
      public enum Market
      {
         Settlement, // generic settlement calendar
         ASX         // Australia ASX calendar
      }

      public Australia() : this(Market.Settlement)  {}

      public Australia(Market m) : base()
      {
         _impl = m switch
         {
            Market.Settlement => Settlement.Singleton,
            Market.ASX => Exchange.Singleton,
            _ => throw new ArgumentException("Unknown market: " + m)
         };
      }

      private class Settlement : WesternImpl
      {
         private Settlement() { }
         public static readonly Settlement Singleton = new();
         public override string name() { return "Australia settlement"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            var em = easterMonday(y);

            if (isWeekend(w)
                // New Year's Day (possibly moved to Monday)
                || ((d == 1 || ((d == 2 || d == 3) && w == DayOfWeek.Monday)) && m == Month.January)
                // Australia Day, January 26th (possibly moved to Monday)
                || ((d == 26 || ((d == 27 || d == 28) && w == DayOfWeek.Monday)) &&
                    m == Month.January)
                // Good Friday
                || (dd == em - 3)
                // Easter Monday
                || (dd == em)
                // ANZAC Day, April 25th
                || (d == 25 && m == Month.April)
                // Sunday substitution under the former Banks and Bank Holidays Act
                || (d == 26 && m == Month.April && w == DayOfWeek.Monday && y <= 2010)
                // Easter Monday was moved to Tuesday in 2011 to avoid ANZAC Day
                || (d == 26 && m == Month.April && y == 2011)
                // Additional ANZAC Day holidays declared for 2026 and 2027 only
                || (d == 27 && m == Month.April && y == 2026)
                || (d == 26 && m == Month.April && y == 2027)
                // Queen's Birthday, second Monday in June
                || ((d > 7 && d <= 14) && w == DayOfWeek.Monday && m == Month.June)
                // Bank Holiday, first Monday in August
                || (d <= 7 && w == DayOfWeek.Monday && m == Month.August)
                // Labour Day, first Monday in October
                || (d <= 7 && w == DayOfWeek.Monday && m == Month.October)
                // APEC public holiday in Sydney, September 7 (only 2007)
                || (d == 7 && m == Month.September && y == 2007)
                // Christmas, December 25th (possibly Monday or Tuesday)
                || ((d == 25 || (d == 27 && (w == DayOfWeek.Monday || w == DayOfWeek.Tuesday)))
                    && m == Month.December)
                // Boxing Day, December 26th (possibly Monday or Tuesday)
                || ((d == 26 || (d == 28 && (w == DayOfWeek.Monday || w == DayOfWeek.Tuesday)))
                    && m == Month.December)
                // National Day of Mourning for Her Majesty, September 22 (only 2022)
                || (d == 22 && m == Month.September && y == 2022))
               return false;
            return true;
         }
      }

      private class Exchange : WesternImpl
      {
         private Exchange() { }
         public static readonly Exchange Singleton = new();
         public override string name() { return "Australia exchange"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            var em = easterMonday(y);

            if (isWeekend(w)
                // New Year's Day (possibly moved to Monday)
                || ((d == 1 || ((d == 2 || d == 3) && w == DayOfWeek.Monday)) && m == Month.January)
                // Australia Day, January 26th (possibly moved to Monday)
                || ((d == 26 || ((d == 27 || d == 28) && w == DayOfWeek.Monday)) &&
                    m == Month.January)
                // Good Friday
                || (dd == em-3)
                // Easter Monday
                || (dd == em)
                // ANZAC Day, April 25th
                || (d == 25 && m == Month.April)
                // Queen's Birthday, second Monday in June
                || ((d > 7 && d <= 14) && w == DayOfWeek.Monday && m == Month.June)
                // Christmas, December 25th (possibly Monday or Tuesday)
                || ((d == 25 || (d == 27 && (w == DayOfWeek.Monday || w == DayOfWeek.Tuesday)))
                    && m == Month.December)
                // Boxing Day, December 26th (possibly Monday or Tuesday)
                || ((d == 26 || (d == 28 && (w == DayOfWeek.Monday || w == DayOfWeek.Tuesday)))
                    && m == Month.December)
                // National Day of Mourning for Her Majesty, September 22 (only 2022)
                || (d == 22 && m == Month.September && y == 2022))
               return false;
            return true;
         }
      }

   }

}





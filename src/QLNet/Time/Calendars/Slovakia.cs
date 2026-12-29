/*
 Copyright (C) 2008 Alessandro Duci
 Copyright (C) 2008 Siarhei Novik (snovik@gmail.com)
 Copyright (C) 2008-2022 Andrea Maggiulli (a.maggiulli@gmail.com)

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
   /// Slovak calendars
   /// </summary>
   /// <remarks>
   /// Holidays for the Bratislava stock exchange
   /// (data from http://www.bsse.sk/):
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st
   /// Epiphany, January 6th
   /// Good Friday
   /// Easter Monday
   /// May Day, May 1st
   /// Liberation of the Republic, May 8th (a working day in 2026)
   /// SS. Cyril and Methodius, July 5th
   /// Slovak National Uprising, August 29th
   /// Constitution of the Slovak Republic, September 1st (until 2023)
   /// Our Lady of the Seven Sorrows, September 15th (a working day in 2026)
   /// All Saints Day, November 1st
   /// Freedom and Democracy of the Slovak Republic, November 17th (until 2024)
   /// Christmas Eve, December 24th
   /// Christmas, December 25th
   /// St. Stephen, December 26th
   /// </remarks>
   public class Slovakia :  Calendar
   {
      /// <summary>
      /// Available Slovak calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Bratislava stock exchange calendar.
         /// </summary>
         BSSE
      }

      public Slovakia() : base(Impl.Singleton) { }

      public Slovakia(Market m) : base()
      {
         _impl = m switch
         {
            Market.BSSE => Impl.Singleton,
            _ => throw new ArgumentException("Unknown market: " + m)
         };
      }

      private class Impl : WesternImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Bratislava stock exchange"; }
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
                || (dd == em - 3)
                // Easter Monday
                || (dd == em)
                // May Day
                || (d == 1 && m == Month.May)
                // Liberation of the Republic, a working day in 2026
                || (d == 8 && m == Month.May && y != 2026)
                // SS. Cyril and Methodius
                || (d == 5 && m == Month.July)
                // Slovak National Uprising
                || (d == 29 && m == Month.August)
                // Constitution of the Slovak Republic, a working day since 2024
                || (d == 1 && m == Month.September && y < 2024)
                // Our Lady of the Seven Sorrows, a working day in 2026
                || (d == 15 && m == Month.September && y != 2026)
                // All Saints Day
                || (d == 1 && m == Month.November)
                // Freedom and Democracy of the Slovak Republic, a working day since 2025
                || (d == 17 && m == Month.November && y < 2025)
                // Christmas Eve
                || (d == 24 && m == Month.December)
                // Christmas
                || (d == 25 && m == Month.December)
                // St. Stephen
                || (d == 26 && m == Month.December)
                // unidentified closing days for stock exchange
                || (d >= 24 && d <= 31 && m == Month.December && y == 2004)
                || (d >= 24 && d <= 31 && m == Month.December && y == 2005))
               return false;
            return true;
         }
      }
   }
}

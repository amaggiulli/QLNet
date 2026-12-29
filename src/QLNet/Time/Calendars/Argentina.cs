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
   /// Argentinian calendars
   /// </summary>
   /// <remarks>
   /// Holidays for the Buenos Aires stock exchange
   /// (data from http://www.merval.sba.com.ar/):
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st
   /// Carnival Monday and Tuesday (since 2010)
   /// Day of Remembrance for Truth and Justice, March 24th (since 2008)
   /// Malvinas Day, April 2nd (since 2007)
   /// Holy Thursday
   /// Good Friday
   /// Labour Day, May 1st
   /// May Revolution, May 25th
   /// Death of General Manuel Belgrano, third Monday of June
   /// (until 2011) or June 20th (since 2012)
   /// Death of General Martín Miguel de Güemes, June 17th (since 2016,
   /// moved to Monday if on a Tuesday, Wednesday or Thursday)
   /// Independence Day, July 9th
   /// Death of General José de San Martín, third Monday of August
   /// Columbus Day, October 12th (moved to preceding Monday if
   /// on Tuesday or Wednesday and to following if on Thursday
   /// or Friday)
   /// National Sovereignty Day, fourth Monday of November (2011 to
   /// 2016) or the Monday from November 18th to 24th (since 2017)
   /// Immaculate Conception, December 8th
   /// Christmas Eve, December 24th
   /// Christmas, December 25th
   /// New Year's Eve, December 31st
   /// </remarks>
   public class Argentina : Calendar
   {
      public enum Market
      {
         /// <summary>
         /// Buenos Aires stock exchange calendar
         /// </summary>
         Merval
      }

      public Argentina() : this(Market.Merval) { }

      public Argentina(Market m) : base()
      {
         _impl = m switch
         {
            Market.Merval => Impl.Singleton,
            _ => throw new ArgumentException("Unknown market: " + m)
         };
      }

      private class Impl : WesternImpl
      {
         private Impl() { }
         public static readonly Impl Singleton = new();

         public override string name() { return "Buenos Aires stock exchange"; }
         // Carnival Monday and Tuesday (since 2010), Holy Thursday and Good Friday
         private static bool isEasterHoliday(int dd, int em, int y)
         {
            return ((dd == em - 49 || dd == em - 48) && y >= 2010)
                   || dd == em - 4
                   || dd == em - 3;
         }

         // Day of Remembrance for Truth and Justice (since 2008) and Malvinas Day
         // (since 2007, moved to March 31st in 2020)
         private static bool isMarchOrAprilHoliday(int d, Month m, int y)
         {
            if (m == Month.March)
               return (d == 24 && y >= 2008) || (d == 31 && y == 2020);
            if (m == Month.April)
               return d == 2 && y >= 2007 && y != 2020;
            return false;
         }

         // Death of General Manuel Belgrano, death of General Martín Miguel de Güemes
         // (June 17th, moved to Monday if on a Tuesday, Wednesday or Thursday) and the 2023 bridge day
         private static bool isJuneHoliday(int d, Month m, int y, DayOfWeek w)
         {
            if (m != Month.June)
               return false;
            var belgrano = y < 2012 ? d >= 15 && d <= 21 && w == DayOfWeek.Monday : d == 20;
            var guemes = y >= 2016
                         && ((d >= 15 && d <= 17 && w == DayOfWeek.Monday)
                             || (d == 21 && w == DayOfWeek.Monday)
                             || (d == 17 && w == DayOfWeek.Friday));
            return belgrano || guemes || (d == 19 && y == 2023);
         }

         // Columbus Day and National Sovereignty Day
         private static bool isOctoberOrNovemberHoliday(int d, Month m, int y, DayOfWeek w)
         {
            if (w != DayOfWeek.Monday)
               return false;
            if (m == Month.October)
               return d == 10 || d == 11 || d == 12 || d == 15 || d == 16;
            if (m == Month.November)
               return (d >= 22 && d <= 28 && y >= 2011 && y <= 2016) || (d >= 18 && d <= 24 && y >= 2017);
            return false;
         }

         // Immaculate Conception, Christmas Eve, Christmas and New Year's Eve
         private static bool isDecemberHoliday(int d, Month m, DayOfWeek w)
         {
            return m == Month.December
                   && (d == 8 || d == 24 || d == 25 || d == 31 || (d == 30 && w == DayOfWeek.Friday));
         }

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
                || isEasterHoliday(dd, em, y)
                || isMarchOrAprilHoliday(d, m, y)
                // Labour Day
                || (d == 1 && m == Month.May)
                // May Revolution
                || (d == 25 && m == Month.May)
                || isJuneHoliday(d, m, y, w)
                // Independence Day
                || (d == 9 && m == Month.July)
                // Death of General José de San Martín
                || (d >= 15 && d <= 21 && w == DayOfWeek.Monday && m == Month.August)
                || isOctoberOrNovemberHoliday(d, m, y, w)
                || isDecemberHoliday(d, m, w))
               return false;
            return true;
         }
      }
   }
}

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
using System.Collections.Generic;

namespace QLNet
{
   /// <summary>
   /// New Zealand calendars
   /// </summary>
   /// <remarks>
   /// Common holidays:
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st (possibly moved to Monday or Tuesday)
   /// Day after New Year's Day, January 2nd (possibly moved to Monday or Tuesday)
   /// Waitangi Day. February 6th (possibly moved to Monday since 2013)
   /// Good Friday
   /// Easter Monday
   /// ANZAC Day. April 25th (possibly moved to Monday since 2013)
   /// Queen's Birthday, first Monday in June
   /// Labour Day, fourth Monday in October
   /// Christmas, December 25th (possibly moved to Monday or Tuesday)
   /// Boxing Day, December 26th (possibly moved to Monday or Tuesday)
   /// Matariki, in June or July, official calendar released for years 2022-2052
   ///
   /// Additional holidays for Wellington:
   /// Anniversary Day, Monday nearest January 22nd
   ///
   /// Additional holidays for Auckland:
   /// Anniversary Day, Monday nearest January 29th
   ///
   /// Additional holidays for NZFMA (New Zealand Financial Markets
   /// Association recommended non-business days):
   /// Wellington and Auckland Anniversary Days, up to and including 2025
   ///
   /// Note: The holiday rules for New Zealand were documented by
   /// David Gilbert for IDB (http://www.jrefinery.com/ibd/)
   /// The Matariki holiday calendar has been released by the NZ Government
   /// (https://www.legislation.govt.nz/act/public/2022/0014/latest/LMS557893.html)
   /// </remarks>
   public class NewZealand : Calendar
   {
      /// <summary>
      /// New Zealand calendar markets
      /// </summary>
      public enum Market
      {
         Wellington, // Wellington calendar
         Auckland,   // Auckland calendar
         NZFMA       // New Zealand Financial Markets Association calendar
      }

      public NewZealand() : this(Market.Wellington) { }

      public NewZealand(Market market)
      {
         // all calendar instances for a given market share the same implementation instance
         _impl = market switch
         {
            Market.Wellington => WellingtonImpl.Singleton,
            Market.Auckland => AucklandImpl.Singleton,
            Market.NZFMA => NzfmaImpl.Singleton,
            _ => throw new ArgumentException("Unknown market: " + market)
         };
      }

      // Wellington Anniversary Day, Monday nearest to January 22nd
      private static bool isWellingtonAnniversary(int d, Month m, DayOfWeek w)
      {
         return w == DayOfWeek.Monday && d >= 19 && d <= 25 && m == Month.January;
      }

      // Auckland Anniversary Day, Monday nearest to January 29th
      private static bool isAucklandAnniversary(int d, Month m, DayOfWeek w)
      {
         return w == DayOfWeek.Monday && ((d >= 26 && m == Month.January) || (d == 1 && m == Month.February));
      }

      private abstract class CommonImpl : WesternImpl
      {
         // Matariki, it happens on Friday in June or July: official calendar
         // released by the NZ government for the next 30 years
         private static readonly Dictionary<int, (int Day, Month Month)> MatarikiDates = new()
         {
            [2022] = (24, Month.June), [2023] = (14, Month.July), [2024] = (28, Month.June),
            [2025] = (20, Month.June), [2026] = (10, Month.July), [2027] = (25, Month.June),
            [2028] = (14, Month.July), [2029] = (6, Month.July), [2030] = (21, Month.June),
            [2031] = (11, Month.July), [2032] = (2, Month.July), [2033] = (24, Month.June),
            [2034] = (7, Month.July), [2035] = (29, Month.June), [2036] = (18, Month.July),
            [2037] = (10, Month.July), [2038] = (25, Month.June), [2039] = (15, Month.July),
            [2040] = (6, Month.July), [2041] = (19, Month.July), [2042] = (11, Month.July),
            [2043] = (3, Month.July), [2044] = (24, Month.June), [2045] = (7, Month.July),
            [2046] = (29, Month.June), [2047] = (19, Month.July), [2048] = (3, Month.July),
            [2049] = (25, Month.June), [2050] = (15, Month.July), [2051] = (30, Month.June),
            [2052] = (21, Month.June)
         };

         private static bool isMatariki(int d, Month m, int y)
         {
            return MatarikiDates.TryGetValue(y, out var date) && date.Day == d && date.Month == m;
         }

         // New Year's Day, the day after, Christmas and Boxing Day, possibly moved to Monday or Tuesday
         private static bool isNewYearOrChristmas(int d, Month m, DayOfWeek w)
         {
            var mondayOrTuesday = w == DayOfWeek.Monday || w == DayOfWeek.Tuesday;
            if (m == Month.January)
               return d == 1 || d == 2 || ((d == 3 || d == 4) && mondayOrTuesday);
            if (m == Month.December)
               return d == 25 || d == 26 || ((d == 27 || d == 28) && mondayOrTuesday);
            return false;
         }

         // Waitangi Day (February 6th) and ANZAC Day (April 25th), possibly moved to Monday since 2013
         private static bool isWaitangiOrAnzacDay(int d, Month m, int y, DayOfWeek w)
         {
            var movedToMonday = w == DayOfWeek.Monday && y > 2013;
            if (m == Month.February)
               return d == 6 || ((d == 7 || d == 8) && movedToMonday);
            if (m == Month.April)
               return d == 25 || ((d == 26 || d == 27) && movedToMonday);
            return false;
         }

         protected bool isCommonBusinessDay(int d, int dd, Month m, int y, DayOfWeek w)
         {
            var em = easterMonday(y);
            if (isWeekend(w)
                || isNewYearOrChristmas(d, m, w)
                || isWaitangiOrAnzacDay(d, m, y, w)
                // Good Friday
                || (dd == em - 3)
                // Easter Monday
                || (dd == em)
                // Queen's Birthday, first Monday in June
                || (d <= 7 && w == DayOfWeek.Monday && m == Month.June)
                // Labour Day, fourth Monday in October
                || (d >= 22 && d <= 28 && w == DayOfWeek.Monday && m == Month.October)
                || isMatariki(d, m, y)
                // Queen Elizabeth's funeral
                || (d == 26 && m == Month.September && y == 2022))
               return false;
            return true;
         }
      }

      private sealed class WellingtonImpl : CommonImpl
      {
         public static readonly WellingtonImpl Singleton = new();
         private WellingtonImpl() { }

         public override string name() { return "New Zealand (Wellington)"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            return isCommonBusinessDay(d, dd, m, y, w) && !isWellingtonAnniversary(d, m, w);
         }
      }

      private sealed class AucklandImpl : CommonImpl
      {
         public static readonly AucklandImpl Singleton = new();
         private AucklandImpl() { }

         public override string name() { return "New Zealand (Auckland)"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            return isCommonBusinessDay(d, dd, m, y, w) && !isAucklandAnniversary(d, m, w);
         }
      }

      private sealed class NzfmaImpl : CommonImpl
      {
         public static readonly NzfmaImpl Singleton = new();
         private NzfmaImpl() { }

         public override string name() { return "New Zealand (NZFMA)"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            return isCommonBusinessDay(d, dd, m, y, w)
                   && (y >= 2026
                       || !(isWellingtonAnniversary(d, m, w) || isAucklandAnniversary(d, m, w)));
         }
      }
   }
}

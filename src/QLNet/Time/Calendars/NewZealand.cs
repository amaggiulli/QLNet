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
            Market.NZFMA => NZFMAImpl.Singleton,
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
         protected bool isCommonBusinessDay(int d, int dd, Month m, int y, DayOfWeek w)
         {
            var em = easterMonday(y);
            if (isWeekend(w)
                // New Year's Day (possibly moved to Monday or Tuesday)
                || ((d == 1 || (d == 3 && (w == DayOfWeek.Monday || w == DayOfWeek.Tuesday))) &&
                    m == Month.January)
                // Day after New Year's Day (possibly moved to Mon or Tuesday)
                || ((d == 2 || (d == 4 && (w == DayOfWeek.Monday || w == DayOfWeek.Tuesday))) &&
                    m == Month.January)
                // Waitangi Day. February 6th (possibly moved to Monday since 2013)
                || (d == 6 && m == Month.February)
                || ((d == 7 || d == 8) && w == DayOfWeek.Monday && m == Month.February && y > 2013)
                // Good Friday
                || (dd == em - 3)
                // Easter Monday
                || (dd == em)
                // ANZAC Day. April 25th (possibly moved to Monday since 2013)
                || (d == 25 && m == Month.April)
                || ((d == 26 || d == 27) && w == DayOfWeek.Monday && m == Month.April && y > 2013)
                // Queen's Birthday, first Monday in June
                || (d <= 7 && w == DayOfWeek.Monday && m == Month.June)
                // Labour Day, fourth Monday in October
                || ((d >= 22 && d <= 28) && w == DayOfWeek.Monday && m == Month.October)
                // Christmas, December 25th (possibly Monday or Tuesday)
                || ((d == 25 || (d == 27 && (w == DayOfWeek.Monday || w == DayOfWeek.Tuesday)))
                    && m == Month.December)
                // Boxing Day, December 26th (possibly Monday or Tuesday)
                || ((d == 26 || (d == 28 && (w == DayOfWeek.Monday || w == DayOfWeek.Tuesday)))
                    && m == Month.December)
                // Matariki, it happens on Friday in June or July
                // official calendar released by the NZ government for the
                // next 30 years
                || (d == 20 && m == Month.June && y == 2025)
                || (d == 21 && m == Month.June && (y == 2030 || y == 2052))
                || (d == 24 && m == Month.June && (y == 2022 || y == 2033 || y == 2044))
                || (d == 25 && m == Month.June && (y == 2027 || y == 2038 || y == 2049))
                || (d == 28 && m == Month.June && y == 2024)
                || (d == 29 && m == Month.June && (y == 2035 || y == 2046))
                || (d == 30 && m == Month.June && y == 2051)
                || (d == 2  && m == Month.July && y == 2032)
                || (d == 3  && m == Month.July && (y == 2043 || y == 2048))
                || (d == 6  && m == Month.July && (y == 2029 || y == 2040))
                || (d == 7  && m == Month.July && (y == 2034 || y == 2045))
                || (d == 10 && m == Month.July && (y == 2026 || y == 2037))
                || (d == 11 && m == Month.July && (y == 2031 || y == 2042))
                || (d == 14 && m == Month.July && (y == 2023 || y == 2028))
                || (d == 15 && m == Month.July && (y == 2039 || y == 2050))
                || (d == 18 && m == Month.July && y == 2036)
                || (d == 19 && m == Month.July && (y == 2041 || y == 2047))
                // Queen Elizabeth's funeral
                || (d == 26 && m == Month.September && y == 2022))
               return false;
            return true;
         }
      }

      private class WellingtonImpl : CommonImpl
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

      private class AucklandImpl : CommonImpl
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

      private class NZFMAImpl : CommonImpl
      {
         public static readonly NZFMAImpl Singleton = new();
         private NZFMAImpl() { }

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

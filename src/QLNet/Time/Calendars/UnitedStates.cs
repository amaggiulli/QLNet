/*
 Copyright (C) 2008 Siarhei Novik (snovik@gmail.com)
 Copyright (C) 2008-2024 Andrea Maggiulli (a.maggiulli@gmail.com)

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
   /// United States calendars
   /// </summary>
   /// <remarks>
   /// Public holidays (see: https://www.opm.gov/policy-data-oversight/pay-leave/federal-holidays):
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st (possibly moved to Monday if
   /// actually on Sunday, or to Friday if on Saturday)
   /// Martin Luther King's birthday, third Monday in January (since 1983)
   /// Presidents' Day (a.k.a. Washington's birthday),
   /// third Monday in February
   /// Memorial Day, last Monday in May
   /// Juneteenth, June 19th (moved to Monday if Sunday or
   /// Friday if Saturday)
   /// Independence Day, July 4th (moved to Monday if Sunday or
   /// Friday if Saturday)
   /// Labor Day, first Monday in September
   /// Columbus Day, second Monday in October
   /// Veterans' Day, November 11th (moved to Monday if Sunday or
   /// Friday if Saturday)
   /// Thanksgiving Day, fourth Thursday in November
   /// Christmas, December 25th (moved to Monday if Sunday or Friday
   /// if Saturday)
   ///
   /// Note that since 2015 Independence Day only impacts Libor if it
   /// falls on a weekday (see https://www.theice.com/iba/libor,
   /// https://www.theice.com/marketdata/reports/170 and
   /// https://www.theice.com/publicdocs/LIBOR_Holiday_Calendar_2015.pdf
   /// for the fixing and value date calendars).
   ///
   /// Holidays for the stock exchange (data from http://www.nyse.com):
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st (possibly moved to Monday if
   /// actually on Sunday)
   /// Martin Luther King's birthday, third Monday in January (since
   /// 1998)
   /// Presidents' Day (a.k.a. Washington's birthday),
   /// third Monday in February
   /// Good Friday
   /// Memorial Day, last Monday in May
   /// Independence Day, July 4th (moved to Monday if Sunday or
   /// Friday if Saturday)
   /// Labor Day, first Monday in September
   /// Thanksgiving Day, fourth Thursday in November
   /// Presidential election day, first Tuesday in November of election
   /// years (until 1980)
   /// Christmas, December 25th (moved to Monday if Sunday or Friday
   /// if Saturday)
   /// Special historic closings (see
   /// http://www.nyse.com/pdfs/closings.pdf)
   ///
   /// Holidays for the government bond market (data from https://www.sifma.org/resources/general/holiday-schedule/):
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st (possibly moved to Monday if
   /// actually on Sunday)
   /// Martin Luther King's birthday, third Monday in January
   /// Presidents' Day (a.k.a. Washington's birthday),
   /// third Monday in February
   /// Good Friday
   /// Memorial Day, last Monday in May
   /// Independence Day, July 4th (moved to Monday if Sunday or
   /// Friday if Saturday)
   /// Labor Day, first Monday in September
   /// Columbus Day, second Monday in October
   /// Veterans' Day, November 11th (moved to Monday if Sunday or
   /// Friday if Saturday)
   /// Thanksgiving Day, fourth Thursday in November
   /// Christmas, December 25th (moved to Monday if Sunday or Friday
   /// if Saturday)
   ///
   /// Holidays for the North American Energy Reliability Council
   /// (data from http://www.nerc.com/~oc/offpeaks.html):
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st (possibly moved to Monday if
   /// actually on Sunday)
   /// Memorial Day, last Monday in May
   /// Independence Day, July 4th (moved to Monday if Sunday)
   /// Labor Day, first Monday in September
   /// Thanksgiving Day, fourth Thursday in November
   /// Christmas, December 25th (moved to Monday if Sunday)
   ///
   /// Holidays for the Federal Reserve Bankwire System
   /// (data from https://www.federalreserve.gov/aboutthefed/k8.htm
   /// and https://www.frbservices.org/about/holiday-schedules):
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st (possibly moved to Monday if
   /// actually on Sunday)
   /// Martin Luther King's birthday, third Monday in January (since
   /// 1983)
   /// Presidents' Day (a.k.a. Washington's birthday),
   /// third Monday in February
   /// Memorial Day, last Monday in May
   /// Juneteenth, June 19th (moved to Monday if Sunday)
   /// Independence Day, July 4th (moved to Monday if Sunday)
   /// Labor Day, first Monday in September
   /// Columbus Day, second Monday in October
   /// Veterans' Day, November 11th (moved to Monday if Sunday)
   /// Thanksgiving Day, fourth Thursday in November
   /// Christmas, December 25th (moved to Monday if Sunday)
   ///
   /// Test: the correctness of the returned results is tested
   /// against a list of known holidays.
   /// </remarks>

   public class UnitedStates : Calendar
   {
      // a few rules used by multiple calendars
      protected static bool isWashingtonBirthday(int d, Month m, int y, DayOfWeek w)
      {
         if (y >= 1971)
         {
            // third Monday in February
            return (d >= 15 && d <= 21) && w == DayOfWeek.Monday && m == Month.February;
         }
         else
         {
            // February 22nd, possily adjusted
            return (d == 22 || (d == 23 && w == DayOfWeek.Monday)
                    || (d == 21 && w == DayOfWeek.Friday)) && m == Month.February;
         }
      }

      protected static bool isMemorialDay(int d, Month m, int y, DayOfWeek w)
      {
         if (y >= 1971)
         {
            // last Monday in May
            return d >= 25 && w == DayOfWeek.Monday && m == Month.May;
         }
         else
         {
            // May 30th, possibly adjusted
            return (d == 30 || (d == 31 && w == DayOfWeek.Monday)
                    || (d == 29 && w == DayOfWeek.Friday)) && m == Month.May;
         }
      }

      protected static bool isLaborDay(int d, Month m, int y, DayOfWeek w)
      {
         // first Monday in September
         return d <= 7 && w == DayOfWeek.Monday && m == Month.September;
      }

      protected static bool isColumbusDay(int d, Month m, int y, DayOfWeek w)
      {
         // second Monday in October
         return (d >= 8 && d <= 14) && w == DayOfWeek.Monday && m == Month.October
                && y >= 1971;
      }

      protected static bool isVeteransDay(int d, Month m, int y, DayOfWeek w)
      {
         if (y <= 1970 || y >= 1978)
         {
            // November 11th, adjusted
            return (d == 11 || (d == 12 && w == DayOfWeek.Monday) ||
                    (d == 10 && w == DayOfWeek.Friday)) && m == Month.November;
         }
         else
         {
            // fourth Monday in October
            return (d >= 22 && d <= 28) && w == DayOfWeek.Monday && m == Month.October;
         }
      }

      protected static bool isVeteransDayNoSaturday(int d, Month m, int y, DayOfWeek w)
      {
         if (y <= 1970 || y >= 1978)
         {
            // November 11th, adjusted, but no Saturday to Friday
            return (d == 11 || (d == 12 && w == DayOfWeek.Monday)) && m == Month.November;
         }
         else
         {
            // fourth Monday in October
            return (d >= 22 && d <= 28) && w == DayOfWeek.Monday && m == Month.October;
         }
      }

      protected static bool isJuneteenth(int d, Month m, int y, DayOfWeek w, bool moveToFriday = true)
      {
         // declared in 2021, but only observed by exchanges since 2022
         return (d == 19 || (d == 20 && w == DayOfWeek.Monday) || (d == 18 && w == DayOfWeek.Friday && moveToFriday))
                && m == Month.June && y >= 2022;
      }


      /// <summary>
      /// Available United States calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Generic settlement calendar.
         /// </summary>
         Settlement,

         /// <summary>
         /// New York Stock Exchange calendar.
         /// </summary>
         NYSE,

         /// <summary>
         /// Government bond calendar.
         /// </summary>
         GovernmentBond,

         /// <summary>
         /// Off-peak days for NERC.
         /// </summary>
         NERC,

         /// <summary>
         /// Libor impact calendar.
         /// </summary>
         LiborImpact,

         /// <summary>
         /// Federal Reserve Bankwire System calendar.
         /// </summary>
         FederalReserve,

         /// <summary>
         /// SOFR fixing calendar.
         /// </summary>
         SOFR
      }

      public UnitedStates() : this(Market.Settlement) { }
      public UnitedStates(Market m) : base()
      {
         switch (m)
         {
            case Market.Settlement:
               _impl = Settlement.Singleton;
               break;
            case Market.NYSE:
               _impl = NYSE.Singleton;
               break;
            case Market.GovernmentBond:
               _impl = GovernmentBond.Singleton;
               break;
            case Market.NERC:
               _impl = NERC.Singleton;
               break;
            case Market.LiborImpact:
               _impl = LiborImpact.Singleton;
               break;
            case Market.FederalReserve:
               _impl = FederalReserve.Singleton;
               break;
            case Market.SOFR:
               _impl = SOFR.Singleton;
               break;
            default:
               throw new ArgumentException("Unknown market: " + m);
         }
      }

      private class Settlement : WesternImpl
      {
         public static readonly Settlement Singleton = new();
         protected Settlement() { }

         public override string name() { return "US settlement"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            var d = date.Day;
            var m = (Month)date.Month;
            var y = date.Year;
            if (isWeekend(w)
                // New Year's Day (possibly moved to Monday if on Sunday)
                || ((d == 1 || (d == 2 && w == DayOfWeek.Monday)) && m == Month.January)
                // (or to Friday if on Saturday)
                || (d == 31 && w == DayOfWeek.Friday && m == Month.December)
                // Martin Luther King's birthday (third Monday in January)
                || ((d >= 15 && d <= 21) && w == DayOfWeek.Monday && m == Month.January && y >= 1983)
                // Washington's birthday (third Monday in February)
                || isWashingtonBirthday(d, m, y, w)
                // Memorial Day (last Monday in May)
                || isMemorialDay(d, m, y, w)
                // Juneteenth (Monday if Sunday or Friday if Saturday)
                || isJuneteenth(d, m, y, w)
                // Independence Day (Monday if Sunday or Friday if Saturday)
                || ((d == 4 || (d == 5 && w == DayOfWeek.Monday) ||
                     (d == 3 && w == DayOfWeek.Friday)) && m == Month.July)
                // Labor Day (first Monday in September)
                || isLaborDay(d, m, y, w)
                // Columbus Day (second Monday in October)
                || isColumbusDay(d, m, y, w)
                // Veteran's Day (Monday if Sunday or Friday if Saturday)
                || isVeteransDay(d, m, y, w)
                // Thanksgiving Day (fourth Thursday in November)
                || ((d >= 22 && d <= 28) && w == DayOfWeek.Thursday && m == Month.November)
                // Christmas (Monday if Sunday or Friday if Saturday)
                || ((d == 25 || (d == 26 && w == DayOfWeek.Monday) ||
                     (d == 24 && w == DayOfWeek.Friday)) && m == Month.December))
               return false;
            return true;
         }
      }

      private class NYSE : WesternImpl
      {
         public static readonly NYSE Singleton = new();
         private NYSE() { }

         public override string name() { return "New York stock exchange"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            var em = easterMonday(y);
            if (isWeekend(w)
                // New Year's Day (possibly moved to Monday if on Sunday)
                || ((d == 1 || (d == 2 && w == DayOfWeek.Monday)) && m == Month.January)
                // Washington's birthday (third Monday in February)
                || isWashingtonBirthday(d, m, y, w)
                // Good Friday
                || (dd == em - 3)
                // Memorial Day (last Monday in May)
                || isMemorialDay(d, m, y, w)
                // Juneteenth (Monday if Sunday or Friday if Saturday)
                || isJuneteenth(d, m, y, w)
                // Independence Day (Monday if Sunday or Friday if Saturday)
                || ((d == 4 || (d == 5 && w == DayOfWeek.Monday) ||
                     (d == 3 && w == DayOfWeek.Friday)) && m == Month.July)
                // Labor Day (first Monday in September)
                || isLaborDay(d, m, y, w)
                // Thanksgiving Day (fourth Thursday in November)
                || ((d >= 22 && d <= 28) && w == DayOfWeek.Thursday && m == Month.November)
                // Christmas (Monday if Sunday or Friday if Saturday)
                || ((d == 25 || (d == 26 && w == DayOfWeek.Monday) ||
                     (d == 24 && w == DayOfWeek.Friday)) && m == Month.December)
               )
               return false;


            if (y >= 1998 && (d >= 15 && d <= 21) && w == DayOfWeek.Monday && m == Month.January)
               // Martin Luther King's birthday (third Monday in January)
               return false;

            if ((y <= 1968 || (y <= 1980 && y % 4 == 0)) && m == Month.November
                && d <= 7 && w == DayOfWeek.Tuesday)
               // Presidential election days
               return false;

            // Special closings
            if (// President Carter's Funeral
               (y == 2025 && m == Month.January && d == 9)
               // President Bush's Funeral
               || (y == 2018 && m == Month.December && d == 5)
               // Hurricane Sandy
               || (y == 2012 && m == Month.October && (d == 29 || d == 30))
               // President Ford's funeral
               || (y == 2007 && m == Month.January && d == 2)
               // President Reagan's funeral
               || (y == 2004 && m == Month.June && d == 11)
               // September 11-14, 2001
               || (y == 2001 && m == Month.September && (11 <= d && d <= 14))
               // President Nixon's funeral
               || (y == 1994 && m == Month.April && d == 27)
               // Hurricane Gloria
               || (y == 1985 && m == Month.September && d == 27)
               // 1977 Blackout
               || (y == 1977 && m == Month.July && d == 14)
               // Funeral of former President Lyndon B. Johnson.
               || (y == 1973 && m == Month.January && d == 25)
               // Funeral of former President Harry S. Truman
               || (y == 1972 && m == Month.December && d == 28)
               // National Day of Participation for the lunar exploration.
               || (y == 1969 && m == Month.July && d == 21)
               // Funeral of former President Eisenhower.
               || (y == 1969 && m == Month.March && d == 31)
               // Closed all day - heavy snow.
               || (y == 1969 && m == Month.February && d == 10)
               // Day after Independence Day.
               || (y == 1968 && m == Month.July && d == 5)
               // June 12-Dec. 31, 1968
               // Four day week (closed on Wednesdays) - Paperwork Crisis
               || (y == 1968 && dd >= 163 && w == DayOfWeek.Wednesday)
               // Day of mourning for Martin Luther King Jr.
               || (y == 1968 && m == Month.April && d == 9)
               // Funeral of President Kennedy
               || (y == 1963 && m == Month.November && d == 25)
               // Day before Decoration Day
               || (y == 1961 && m == Month.May && d == 29)
               // Day after Christmas
               || (y == 1958 && m == Month.December && d == 26)
               // Christmas Eve
               || ((y == 1954 || y == 1956 || y == 1965)
                   && m == Month.December && d == 24)
            )
            {
               return false;
            }

            return true;
         }
      }

      private class GovernmentBond : WesternImpl
      {
         public static readonly GovernmentBond Singleton = new();
         protected GovernmentBond() { }

         public override string name() { return "US government bond market"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            var em = easterMonday(y);
            if (isWeekend(w)
                // New Year's Day (possibly moved to Monday if on Sunday)
                || ((d == 1 || (d == 2 && w == DayOfWeek.Monday)) && m == Month.January)
                // Martin Luther King's birthday (third Monday in January)
                || ((d >= 15 && d <= 21) && w == DayOfWeek.Monday && m == Month.January && y >= 1983)
                // Washington's birthday (third Monday in February)
                || isWashingtonBirthday(d, m, y, w)
                // Good Friday. Since 1996 it's an early close and not a full market
                // close when it coincides with the NFP release date, which is the
                // first Friday of the month(*).
                // See <https://www.sifma.org/resources/general/holiday-schedule/>
                //
                // (*) The full rule is "the third Friday after the conclusion of the
                // week which includes the 12th of the month". This is usually the
                // first Friday of the next month, but can be the second Friday if the
                // month has fewer than 31 days. Since Good Friday is always between
                // March 20th and April 23rd, it can only coincide with the April NFP,
                // which is always on the first Friday, because March has 31 days.
                || (dd == em-3 && (y < 1996 || d > 7))
                // Memorial Day (last Monday in May)
                || isMemorialDay(d, m, y, w)
                // Juneteenth (Monday if Sunday or Friday if Saturday)
                || isJuneteenth(d, m, y, w)
                // Independence Day (Monday if Sunday or Friday if Saturday)
                || ((d == 4 || (d == 5 && w == DayOfWeek.Monday) ||
                     (d == 3 && w == DayOfWeek.Friday)) && m == Month.July)
                // Labor Day (first Monday in September)
                || isLaborDay(d, m, y, w)
                // Columbus Day (second Monday in October)
                || isColumbusDay(d, m, y, w)
                // Veteran's Day (Monday if Sunday)
                || isVeteransDayNoSaturday(d, m, y, w)
                // Thanksgiving Day (fourth Thursday in November)
                || ((d >= 22 && d <= 28) && w == DayOfWeek.Thursday && m == Month.November)
                // Christmas (Monday if Sunday or Friday if Saturday)
                || ((d == 25 || (d == 26 && w == DayOfWeek.Monday) ||
                     (d == 24 && w == DayOfWeek.Friday)) && m == Month.December))
               return false;

            // Special closings
            if (// President Bush's Funeral
               (y == 2018 && m == Month.December && d == 5)
               // Hurricane Sandy
               || (y == 2012 && m == Month.October && (d == 30))
               // President Reagan's funeral
               || (y == 2004 && m == Month.June && d == 11)
               // Closure following the September 11 attacks
               // See https://home.treasury.gov/news/press-releases/po605
               || (y == 2001 && m == Month.September && d == 12)
            ) return false;

            return true;
         }

         /// <summary>
         /// Early close ( half day ) check
         /// </summary>
         /// <param name="close"></param>
         /// <returns></returns>
         public override bool isEarlyClose(Date close)
         {
            // Holidays and we are not early close
            if ( isWeekend(close.DayOfWeek) || !isBusinessDay(close))
               return false;

            // check next date skipping we
            var date = close + 1;
            while (isWeekend(date.DayOfWeek))
               date +=  1;
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            var em = easterMonday(y);
            if (
                // New Year's Day (possibly moved to Monday if on Sunday)
                ((d == 1 || (d == 2 && w == DayOfWeek.Monday)) && m == Month.January)
                // Good Friday (2015, 2021, 2023, 2026 are half day due to NFP/SIFMA;
                // see <https://www.sifma.org/resources/general/holiday-schedule/>)
                || (dd == em-3 && y != 2015 && y != 2021 && y != 2023 && y!=2026)
                // Memorial Day (last Monday in May)
                || isMemorialDay(d, m, y, w)
                // Independence Day (Monday if Sunday or Friday if Saturday)
                || ((d == 4 || (d == 5 && w == DayOfWeek.Monday) ||
                     (d == 3 && w == DayOfWeek.Friday)) && m == Month.July)
                // Christmas (Monday if Sunday or Friday if Saturday)
                || ((d == 25 || (d == 26 && w == DayOfWeek.Monday) ||
                     (d == 24 && w == DayOfWeek.Friday)) && m == Month.December)
                // Jimmy Carter Day of Mourning- Jan 9th 2025
                || ( d == 9 && m == Month.January && y == 2025))
               return true;

            // Thanksgiving Day the early close is the following friday
            date = close - 1;
            d = date.Day;
            w = date.DayOfWeek;
            m = (Month)date.Month;
            if (
               // Thanksgiving Day (fourth Thursday in November)
               ((d >= 22 && d <= 28) && w == DayOfWeek.Thursday && m == Month.November))
               return true;

            // Good Friday 2015, 2021, 2023 , 2026 are early close
            if ((close.DayOfYear == em-3 && y is 2015 or 2021 or 2023 or 2026 )) return true;

            // New Year's Day on a Saturday is not moved to Friday, December 31st,
            // which stays a business day with an early close (e.g. 2021, 2027;
            // see <https://www.sifma.org/resources/general/holiday-schedule/>)
            if (close.Month == (int)Month.December && close.Day == 31
                && close.DayOfWeek == DayOfWeek.Friday)
               return true;

            return false;
         }
      }

      private class NERC : WesternImpl
      {
         public static readonly NERC Singleton = new();
         private NERC() { }

         public override string name() { return "North American Energy Reliability Council"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            var d = date.Day;
            var m = (Month)date.Month;
            var y = date.Year;
            if (isWeekend(w)
                // New Year's Day (possibly moved to Monday if on Sunday)
                || ((d == 1 || (d == 2 && w == DayOfWeek.Monday)) && m == Month.January)
                // Memorial Day (last Monday in May)
                || isMemorialDay(d, m, y, w)
                // Independence Day (Monday if Sunday)
                || ((d == 4 || (d == 5 && w == DayOfWeek.Monday)) && m == Month.July)
                // Labor Day (first Monday in September)
                || isLaborDay(d, m, y, w)
                // Thanksgiving Day (fourth Thursday in November)
                || ((d >= 22 && d <= 28) && w == DayOfWeek.Thursday && m == Month.November)
                // Christmas (Monday if Sunday)
                || ((d == 25 || (d == 26 && w == DayOfWeek.Monday)) && m == Month.December))
               return false;
            return true;
         }
      }

      private class LiborImpact : Settlement
      {
         public new static readonly LiborImpact Singleton = new();
         private LiborImpact() { }

         public override string name() { return "US with Libor impact"; }
         public override bool isBusinessDay(Date date)
         {
            // Since 2015 Independence Day only impacts Libor if it falls
            // on a weekday
            var w = date.DayOfWeek;
            var d = date.Day;
            var m = (Month)date.Month;
            var y = date.year();
            if (((d == 5 && w == DayOfWeek.Monday) ||
                 (d == 3 && w == DayOfWeek.Friday)) && m == Month.July && y >= 2015)
               return true;
            return base.isBusinessDay(date);
         }
      }

      private class FederalReserve : WesternImpl
      {
         public static readonly FederalReserve Singleton = new();
         private FederalReserve() {}
         public override string name() { return "Federal Reserve Bankwire System"; }
         public override bool isBusinessDay(Date date)
         {
            // see https://www.frbservices.org/about/holiday-schedules for details
            var w = date.DayOfWeek;
            var d = date.Day;
            var m = (Month)date.Month;
            var y = date.year();
            if (isWeekend(w)
                // New Year's Day (possibly moved to Monday if on Sunday)
                || ((d == 1 || (d == 2 && w == DayOfWeek.Monday)) && m == Month.January)
                // Martin Luther King's birthday (third Monday in January)
                || ((d >= 15 && d <= 21) && w == DayOfWeek.Monday && m == Month.January
                    && y >= 1983)
                // Washington's birthday (third Monday in February)
                || isWashingtonBirthday(d, m, y, w)
                // Memorial Day (last Monday in May)
                || isMemorialDay(d, m, y, w)
                // Juneteenth (Monday if Sunday)
                || isJuneteenth(d, m, y, w, false)
                // Independence Day (Monday if Sunday)
                || ((d == 4 || (d == 5 && w == DayOfWeek.Monday)) && m == Month.July)
                // Labor Day (first Monday in September)
                || isLaborDay(d, m, y, w)
                // Columbus Day (second Monday in October)
                || isColumbusDay(d, m, y, w)
                // Veteran's Day (Monday if Sunday)
                || isVeteransDayNoSaturday(d, m, y, w)
                // Thanksgiving Day (fourth Thursday in November)
                || ((d >= 22 && d <= 28) && w == DayOfWeek.Thursday && m == Month.November)
                // Christmas (Monday if Sunday)
                || ((d == 25 || (d == 26 && w == DayOfWeek.Monday)) && m == Month.December))
               return false;
            return true;
         }
      }

      private class SOFR : GovernmentBond
      {
         public new static readonly SOFR Singleton = new();
         private SOFR() { }

         public override string name() { return "SOFR fixing calendar"; }
         public override bool isBusinessDay(Date date)
         {
            // so far (that is, up to 2026 at the time of this change) SOFR never fixed
            // on Good Friday.  We're extrapolating that pattern.  This might change if
            // a fixing on Good Friday occurs in future years.
            var dY = date.DayOfYear;
            var y = date.Year;

            // Good Friday
            if (dY == (easterMonday(y) - 3))
               return false;

            return base.isBusinessDay(date);
         }

      }
   }
}

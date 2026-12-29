/*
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
using System.Collections.Generic;

namespace QLNet
{
   /// <summary>
   /// Israel calendar
   /// </summary>
   /// <remarks>
   /// Due to the lack of reliable sources, the settlement calendar
   /// has the same holidays as the Tel Aviv stock-exchange.
   ///
   /// Holidays for the Tel-Aviv Stock Exchange (TASE)
   /// (data from http://www.tase.co.il):
   /// Weekdays: Friday and Saturday until 2025, Saturday and Sunday since 2026
   /// Other holidays for wich no rule is given
   /// (data available for 2000-2050 only:)
   /// Purim, Adar 14th (between Feb 24th &amp; Mar 26th)
   /// Passover I, Nisan 15th (between Mar 26th &amp; Apr 25th)
   /// Passover VII, Nisan 21st (between Apr 1st &amp; May 1st)
   /// Memorial Day, Nisan 27th (between Apr 7th &amp; May 7th)
   /// Indipendence Day, Iyar 5th (between Apr 15th &amp; May 15th)
   /// Pentecost (Shavuot), Sivan 6th (between May 15th &amp; June 14th)
   /// Fast Day
   /// Jewish New Year, Tishrei 1st &amp; 2nd (between Sep 5th &amp; Oct 5th)
   /// Yom Kippur, Tishrei 10th (between Sep 14th &amp; Oct 14th)
   /// Sukkoth, Tishrei 15th (between Sep 19th &amp; Oct 19th)
   /// Simchat Tora, Tishrei 22nd (between Sep 26th &amp; Oct 26th)
   ///
   /// Holidays for the Telbor fixing calendar:
   /// Weekdays: Saturday and Sunday
   /// Purim I and II
   /// Passover Eve, I and VII
   /// Indipendence Day
   /// Pentecost (Shavuot)
   /// Fast Day
   /// Jewish New Year I and II
   /// Yom Kippur
   /// Sukkoth
   /// Simchat Torah
   /// Western New Year, January 1st
   /// Spring Bank Holiday, last Monday of May
   /// Christmas, December 25th
   /// Boxing Day, December 26th
   /// One-off days for elections
   ///
   /// Holidays for the SHIR fixing calendar:
   /// Weekdays: Saturday and Sunday
   /// Purim I and II
   /// Passover Eve, I and VII
   /// Indipendence Day
   /// Pentecost (Shavuot)
   /// Fast Day
   /// Jewish New Year Eve, I and II
   /// Yom Kippur and its Eve
   /// Sukkoth
   /// Simchat Torah
   /// Western New Year, January 1st
   /// Good Friday
   /// Spring Bank Holiday, last Monday of May
   /// Christmas, December 25th
   /// Boxing Day, December 26th
   /// One-off days for elections
   /// </remarks>
   public class Israel : Calendar
   {
      /// <summary>
      /// Available Israeli calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Generic settlement calendar (same as TASE).
         /// </summary>
         Settlement,

         /// <summary>
         /// Tel-Aviv Stock Exchange calendar (Fri/Sat weekends, pre-2026; Sat/Sun afterwards).
         /// </summary>
         TASE,

         /// <summary>
         /// SHIR fixing calendar (Sat/Sun weekends).
         /// </summary>
         SHIR,

         /// <summary>
         /// Telbor fixing calendar (Sat/Sun weekends).
         /// </summary>
         Telbor
      }

      public Israel(Market m = Market.Settlement)
         : base()
      {
         // all calendar instances on the same market share the same
         // implementation instance
         switch (m)
         {
            case Market.Settlement:
            case Market.TASE:
               _impl = TelAvivImpl.Singleton;
               break;
            case Market.SHIR:
               _impl = ShirImpl.Singleton;
               break;
            case Market.Telbor:
               _impl = TelborImpl.Singleton;
               break;
            default:
               throw new ArgumentException("Unknown market: " + m);
         }
      }

      private static HashSet<int> toSet(Date[] dates)
      {
         var set = new HashSet<int>();
         foreach (var d in dates)
            set.Add(d.serialNumber());
         return set;
      }

      private static readonly HashSet<int> PurimDates = toSet(new[]
      {
         new Date(21, Month.March, 2000),
         new Date(9, Month.March, 2001),
         new Date(26, Month.February, 2002),
         new Date(18, Month.March, 2003),
         new Date(7, Month.March, 2004),
         new Date(25, Month.March, 2005),
         new Date(14, Month.March, 2006),
         new Date(4, Month.March, 2007),
         new Date(21, Month.March, 2008),
         new Date(10, Month.March, 2009),
         new Date(28, Month.February, 2010),
         new Date(20, Month.March, 2011),
         new Date(8, Month.March, 2012),
         new Date(24, Month.February, 2013),
         new Date(16, Month.March, 2014),
         new Date(5, Month.March, 2015),
         new Date(24, Month.March, 2016),
         new Date(12, Month.March, 2017),
         new Date(1, Month.March, 2018),
         new Date(21, Month.March, 2019),
         new Date(10, Month.March, 2020),
         new Date(26, Month.February, 2021),
         new Date(17, Month.March, 2022),
         new Date(7, Month.March, 2023),
         new Date(24, Month.March, 2024),
         new Date(14, Month.March, 2025),
         new Date(3, Month.March, 2026),
         new Date(23, Month.March, 2027),
         new Date(12, Month.March, 2028),
         new Date(1, Month.March, 2029),
         new Date(19, Month.March, 2030),
         new Date(9, Month.March, 2031),
         new Date(26, Month.February, 2032),
         new Date(15, Month.March, 2033),
         new Date(5, Month.March, 2034),
         new Date(25, Month.March, 2035),
         new Date(13, Month.March, 2036),
         new Date(1, Month.March, 2037),
         new Date(21, Month.March, 2038),
         new Date(10, Month.March, 2039),
         new Date(28, Month.February, 2040),
         new Date(17, Month.March, 2041),
         new Date(6, Month.March, 2042),
         new Date(26, Month.March, 2043),
         new Date(13, Month.March, 2044),
         new Date(3, Month.March, 2045),
         new Date(22, Month.March, 2046),
         new Date(12, Month.March, 2047),
         new Date(28, Month.February, 2048),
         new Date(18, Month.March, 2049),
         new Date(8, Month.March, 2050),
      });

      private static readonly HashSet<int> Passover1stDates = toSet(new[]
      {
         new Date(20, Month.April, 2000),
         new Date(8, Month.April, 2001),
         new Date(28, Month.March, 2002),
         new Date(17, Month.April, 2003),
         new Date(6, Month.April, 2004),
         new Date(24, Month.April, 2005),
         new Date(13, Month.April, 2006),
         new Date(3, Month.April, 2007),
         new Date(20, Month.April, 2008),
         new Date(9, Month.April, 2009),
         new Date(30, Month.March, 2010),
         new Date(19, Month.April, 2011),
         new Date(7, Month.April, 2012),
         new Date(26, Month.March, 2013),
         new Date(15, Month.April, 2014),
         new Date(4, Month.April, 2015),
         new Date(23, Month.April, 2016),
         new Date(11, Month.April, 2017),
         new Date(31, Month.March, 2018),
         new Date(20, Month.April, 2019),
         new Date(9, Month.April, 2020),
         new Date(28, Month.March, 2021),
         new Date(16, Month.April, 2022),
         new Date(6, Month.April, 2023),
         new Date(23, Month.April, 2024),
         new Date(13, Month.April, 2025),
         new Date(2, Month.April, 2026),
         new Date(22, Month.April, 2027),
         new Date(11, Month.April, 2028),
         new Date(31, Month.March, 2029),
         new Date(18, Month.April, 2030),
         new Date(8, Month.April, 2031),
         new Date(27, Month.March, 2032),
         new Date(14, Month.April, 2033),
         new Date(4, Month.April, 2034),
         new Date(24, Month.April, 2035),
         new Date(12, Month.April, 2036),
         new Date(31, Month.March, 2037),
         new Date(20, Month.April, 2038),
         new Date(9, Month.April, 2039),
         new Date(29, Month.March, 2040),
         new Date(16, Month.April, 2041),
         new Date(5, Month.April, 2042),
         new Date(25, Month.April, 2043),
         new Date(12, Month.April, 2044),
         new Date(2, Month.April, 2045),
         new Date(21, Month.April, 2046),
         new Date(11, Month.April, 2047),
         new Date(29, Month.March, 2048),
         new Date(17, Month.April, 2049),
         new Date(7, Month.April, 2050),
      });

      private static readonly HashSet<int> IndependenceDayDates = toSet(new[]
      {
         new Date(10, Month.May, 2000),
         new Date(26, Month.April, 2001),
         new Date(17, Month.April, 2002),
         new Date(7, Month.May, 2003),
         new Date(27, Month.April, 2004),
         new Date(12, Month.May, 2005),
         new Date(3, Month.May, 2006),
         new Date(24, Month.April, 2007),
         new Date(8, Month.May, 2008),
         new Date(29, Month.April, 2009),
         new Date(20, Month.April, 2010),
         new Date(10, Month.May, 2011),
         new Date(26, Month.April, 2012),
         new Date(16, Month.April, 2013),
         new Date(6, Month.May, 2014),
         new Date(23, Month.April, 2015),
         new Date(12, Month.May, 2016),
         new Date(2, Month.May, 2017),
         new Date(19, Month.April, 2018),
         new Date(9, Month.May, 2019),
         new Date(29, Month.April, 2020),
         new Date(15, Month.April, 2021),
         new Date(5, Month.May, 2022),
         new Date(26, Month.April, 2023),
         new Date(14, Month.May, 2024),
         new Date(1, Month.May, 2025),
         new Date(22, Month.April, 2026),
         new Date(12, Month.May, 2027),
         new Date(2, Month.May, 2028),
         new Date(19, Month.April, 2029),
         new Date(8, Month.May, 2030),
         new Date(29, Month.April, 2031),
         new Date(15, Month.April, 2032),
         new Date(4, Month.May, 2033),
         new Date(25, Month.April, 2034),
         new Date(15, Month.May, 2035),
         new Date(1, Month.May, 2036),
         new Date(21, Month.April, 2037),
         new Date(10, Month.May, 2038),
         new Date(28, Month.April, 2039),
         new Date(18, Month.April, 2040),
         new Date(7, Month.May, 2041),
         new Date(24, Month.April, 2042),
         new Date(14, Month.May, 2043),
         new Date(3, Month.May, 2044),
         new Date(20, Month.April, 2045),
         new Date(10, Month.May, 2046),
         new Date(1, Month.May, 2047),
         new Date(16, Month.April, 2048),
         new Date(6, Month.May, 2049),
         new Date(27, Month.April, 2050),
      });

      private static readonly HashSet<int> ShavuotDates = toSet(new[]
      {
         new Date(9, Month.June, 2000),
         new Date(28, Month.May, 2001),
         new Date(17, Month.May, 2002),
         new Date(6, Month.June, 2003),
         new Date(26, Month.May, 2004),
         new Date(13, Month.June, 2005),
         new Date(2, Month.June, 2006),
         new Date(23, Month.May, 2007),
         new Date(9, Month.June, 2008),
         new Date(29, Month.May, 2009),
         new Date(19, Month.May, 2010),
         new Date(8, Month.June, 2011),
         new Date(27, Month.May, 2012),
         new Date(15, Month.May, 2013),
         new Date(4, Month.June, 2014),
         new Date(24, Month.May, 2015),
         new Date(12, Month.June, 2016),
         new Date(31, Month.May, 2017),
         new Date(20, Month.May, 2018),
         new Date(9, Month.June, 2019),
         new Date(29, Month.May, 2020),
         new Date(17, Month.May, 2021),
         new Date(5, Month.June, 2022),
         new Date(26, Month.May, 2023),
         new Date(12, Month.June, 2024),
         new Date(2, Month.June, 2025),
         new Date(22, Month.May, 2026),
         new Date(11, Month.June, 2027),
         new Date(31, Month.May, 2028),
         new Date(20, Month.May, 2029),
         new Date(7, Month.June, 2030),
         new Date(28, Month.May, 2031),
         new Date(16, Month.May, 2032),
         new Date(3, Month.June, 2033),
         new Date(24, Month.May, 2034),
         new Date(13, Month.June, 2035),
         new Date(1, Month.June, 2036),
         new Date(20, Month.May, 2037),
         new Date(9, Month.June, 2038),
         new Date(29, Month.May, 2039),
         new Date(18, Month.May, 2040),
         new Date(5, Month.June, 2041),
         new Date(25, Month.May, 2042),
         new Date(14, Month.June, 2043),
         new Date(1, Month.June, 2044),
         new Date(22, Month.May, 2045),
         new Date(10, Month.June, 2046),
         new Date(31, Month.May, 2047),
         new Date(18, Month.May, 2048),
         new Date(6, Month.June, 2049),
         new Date(27, Month.May, 2050),
      });

      private static readonly HashSet<int> FastDayDates = toSet(new[]
      {
         new Date(10, Month.August, 2000),
         new Date(29, Month.July, 2001),
         new Date(18, Month.July, 2002),
         new Date(7, Month.August, 2003),
         new Date(27, Month.July, 2004),
         new Date(14, Month.August, 2005),
         new Date(3, Month.August, 2006),
         new Date(24, Month.July, 2007),
         new Date(10, Month.August, 2008),
         new Date(30, Month.July, 2009),
         new Date(20, Month.July, 2010),
         new Date(9, Month.August, 2011),
         new Date(29, Month.July, 2012),
         new Date(16, Month.July, 2013),
         new Date(5, Month.August, 2014),
         new Date(26, Month.July, 2015),
         new Date(14, Month.August, 2016),
         new Date(1, Month.August, 2017),
         new Date(22, Month.July, 2018),
         new Date(11, Month.August, 2019),
         new Date(30, Month.July, 2020),
         new Date(18, Month.July, 2021),
         new Date(7, Month.August, 2022),
         new Date(27, Month.July, 2023),
         new Date(13, Month.August, 2024),
         new Date(3, Month.August, 2025),
         new Date(23, Month.July, 2026),
         new Date(12, Month.August, 2027),
         new Date(1, Month.August, 2028),
         new Date(22, Month.July, 2029),
         new Date(8, Month.August, 2030),
         new Date(29, Month.July, 2031),
         new Date(18, Month.July, 2032),
         new Date(4, Month.August, 2033),
         new Date(25, Month.July, 2034),
         new Date(14, Month.August, 2035),
         new Date(3, Month.August, 2036),
         new Date(21, Month.July, 2037),
         new Date(10, Month.August, 2038),
         new Date(31, Month.July, 2039),
         new Date(19, Month.July, 2040),
         new Date(6, Month.August, 2041),
         new Date(27, Month.July, 2042),
         new Date(16, Month.August, 2043),
         new Date(2, Month.August, 2044),
         new Date(23, Month.July, 2045),
         new Date(12, Month.August, 2046),
         new Date(1, Month.August, 2047),
         new Date(19, Month.July, 2048),
         new Date(8, Month.August, 2049),
         new Date(28, Month.July, 2050),
      });

      private static readonly HashSet<int> NewYearsDayDates = toSet(new[]
      {
         new Date(30, Month.September, 2000),
         new Date(17, Month.September, 2001),
         new Date(7, Month.September, 2002),
         new Date(27, Month.September, 2003),
         new Date(16, Month.September, 2004),
         new Date(4, Month.October, 2005),
         new Date(23, Month.September, 2006),
         new Date(13, Month.September, 2007),
         new Date(30, Month.September, 2008),
         new Date(19, Month.September, 2009),
         new Date(9, Month.September, 2010),
         new Date(29, Month.September, 2011),
         new Date(17, Month.September, 2012),
         new Date(5, Month.September, 2013),
         new Date(25, Month.September, 2014),
         new Date(14, Month.September, 2015),
         new Date(3, Month.October, 2016),
         new Date(21, Month.September, 2017),
         new Date(10, Month.September, 2018),
         new Date(30, Month.September, 2019),
         new Date(19, Month.September, 2020),
         new Date(7, Month.September, 2021),
         new Date(26, Month.September, 2022),
         new Date(16, Month.September, 2023),
         new Date(3, Month.October, 2024),
         new Date(23, Month.September, 2025),
         new Date(12, Month.September, 2026),
         new Date(2, Month.October, 2027),
         new Date(21, Month.September, 2028),
         new Date(10, Month.September, 2029),
         new Date(28, Month.September, 2030),
         new Date(18, Month.September, 2031),
         new Date(6, Month.September, 2032),
         new Date(24, Month.September, 2033),
         new Date(14, Month.September, 2034),
         new Date(4, Month.October, 2035),
         new Date(22, Month.September, 2036),
         new Date(10, Month.September, 2037),
         new Date(30, Month.September, 2038),
         new Date(19, Month.September, 2039),
         new Date(8, Month.September, 2040),
         new Date(26, Month.September, 2041),
         new Date(15, Month.September, 2042),
         new Date(5, Month.October, 2043),
         new Date(22, Month.September, 2044),
         new Date(12, Month.September, 2045),
         new Date(1, Month.October, 2046),
         new Date(21, Month.September, 2047),
         new Date(8, Month.September, 2048),
         new Date(27, Month.September, 2049),
         new Date(17, Month.September, 2050),
      });
      private static bool isPurim(Date d) { return PurimDates.Contains(d.serialNumber()); }
      private static bool isPassover1st(Date d) { return Passover1stDates.Contains(d.serialNumber()); }
      private static bool isIndependenceDay(Date d) { return IndependenceDayDates.Contains(d.serialNumber()); }
      private static bool isMemorialDay(Date d) { return isIndependenceDay(d + 1); }
      private static bool isShavuot(Date d) { return ShavuotDates.Contains(d.serialNumber()); }
      private static bool isFastDay(Date d) { return FastDayDates.Contains(d.serialNumber()); }
      private static bool isNewYearsDay(Date d) { return NewYearsDayDates.Contains(d.serialNumber()); }
      private static bool isYomKippur(Date d) { return isNewYearsDay(d - 9); }
      private static bool isSukkot(Date d) { return isYomKippur(d - 5); }
      private static bool isSimchatTorah(Date d) { return isSukkot(d - 7); }

      private class TelAvivImpl : CalendarImpl
      {
         public static readonly TelAvivImpl Singleton = new();
         private TelAvivImpl() { }

         public override string name() { return "Tel Aviv stock exchange"; }
         public override bool isWeekend(DayOfWeek w)
         {
            return w == DayOfWeek.Saturday || w == DayOfWeek.Sunday;
         }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            var y = date.Year;
            var switchDate = new Date(5, Month.January, 2026);

            bool weekend;
            if (date >= switchDate)
               weekend = w == DayOfWeek.Saturday || w == DayOfWeek.Sunday;
            else
               weekend = w == DayOfWeek.Friday || w == DayOfWeek.Saturday;

            if (weekend
                || isPurim(date)
                || (y <= 2020 && isPassover1st(date + 1)) // Eve of Passover, until 2020
                || isPassover1st(date)
                || isPassover1st(date - 5) // Eve of Passover VII, until 2020
                || isPassover1st(date - 6) // Passover VII
                || isMemorialDay(date)
                || isIndependenceDay(date)
                || (y <= 2020 && isShavuot(date + 1)) // Eve of Shavuot, until 2020
                || isShavuot(date)
                || isFastDay(date)
                || (y <= 2019 && isNewYearsDay(date + 1)) // Eve of new year, until 2019
                || isNewYearsDay(date)
                || isNewYearsDay(date - 1) // 2nd day of new year
                || isYomKippur(date + 1) // Eve of Yom Kippur
                || isYomKippur(date)
                || isSukkot(date + 1) // Eve of Sukkot
                || isSukkot(date)
                || isSimchatTorah(date + 1) // Eve of Simchat Torah
                || isSimchatTorah(date))
               return false;

            return true;
         }
      }

      private class TelborImpl : CalendarImpl
      {
         public static readonly TelborImpl Singleton = new();
         private TelborImpl() { }

         public override string name() { return "Telbor fixing calendar"; }
         public override bool isWeekend(DayOfWeek w)
         {
            return w == DayOfWeek.Saturday || w == DayOfWeek.Sunday;
         }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            var d = date.Day;
            var m = (Month)date.Month;
            var y = date.Year;

            if (isWeekend(w)
                // New Year's Day
                || (d == 1 && m == Month.January)
                // General Elections
                || (((d == 9 && m == Month.April) || (d == 17 && m == Month.September)) && y == 2019)
                || (d == 2 && m == Month.March && y == 2020)
                // Holiday abroad
                || (((d == 22 && m == Month.April) || (d == 27 && m == Month.May)) && y == 2019)
                || ((((d == 10 || d == 13) && m == Month.April) || ((d == 8 || d == 25) && m == Month.May)) && y == 2020)
                // Purim
                || isPurim(date)
                || isPurim(date - 1) // Shushan Purim
                // Passover I and Passover VII
                || isPassover1st(date + 1) // Eve of Passover
                || isPassover1st(date)
                || isPassover1st(date - 6) // Passover VII
                // Israel Independence Day
                || isIndependenceDay(date)
                // Feast of Shavuot (Pentecost)
                || isShavuot(date)
                // Fast of Ninth of Av
                || isFastDay(date)
                // Jewish New Year (Rosh Hashanah)
                || isNewYearsDay(date)
                || isNewYearsDay(date - 1) // 2nd day of new year
                // Day of Atonement (Yom Kippur)
                || isYomKippur(date)
                // First Day of Sukkot (Tabernacles)
                || isSukkot(date)
                // Rejoicing of the Law Festival (Simchat Torah)
                || isSimchatTorah(date)
                // last Monday of May (Spring Bank Holiday)
                || (d >= 25 && w == DayOfWeek.Monday && m == Month.May && y != 2002 && y != 2012)
                // Christmas
                || (d == 25 && m == Month.December)
                // Day of Goodwill (Boxing Day)
                || (d == 26 && m == Month.December && y >= 2000 && y != 2020))
               return false;

            return true;
         }
      }

      private class ShirImpl : WesternImpl
      {
         public static readonly ShirImpl Singleton = new();
         private ShirImpl() { }

         public override string name() { return "SHIR fixing calendar"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            var d = date.Day;
            var dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;

            if (isWeekend(w)
                || isPurim(date)
                || isPurim(date - 1) // Purim (Jerusalem)
                || isPassover1st(date + 1) // Eve of Passover
                || isPassover1st(date)
                || isPassover1st(date - 6) // Last day of Passover
                || isIndependenceDay(date)
                || isShavuot(date)
                || isFastDay(date)
                || isNewYearsDay(date + 1) // Eve of new year
                || isNewYearsDay(date)
                || isNewYearsDay(date - 1) // 2nd day of new year
                || isYomKippur(date + 1) // Eve of Yom Kippur
                || isYomKippur(date)
                || isSukkot(date)
                || isSimchatTorah(date)
                // one-off closings
                || (d == 27 && m == Month.February && y == 2024) // Municipal elections
                // holidays abroad
                || (d == 1 && m == Month.January) // Western New Year's day
                || dd == easterMonday(y) - 3 // Good Friday
                || (d >= 25 && w == DayOfWeek.Monday && m == Month.May && y != 2022) // Spring Bank Holiday
                || (d == 3 && m == Month.June && y == 2022)
                || (d == 25 && m == Month.December) // Christmas
                || (d == 26 && m == Month.December) // Boxing day
                // other days when fixings were not published
                || (d == 1 && m == Month.November && y == 2022) // no idea why
                || (d == 2 && m == Month.January && y == 2023) // Maybe New Year's Day is adjusted to Monday?
                || (d == 10 && m == Month.April && y == 2023)) // Easter Monday, not a holiday in 2024 and 2025
               return false;

            return true;
         }
      }
   }
}

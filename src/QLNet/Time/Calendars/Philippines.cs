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
   /// Philippine calendars
   /// </summary>
   /// <remarks>
   /// Holidays for the Philippine Stock Exchange.
   ///
   /// The exchange is closed on both classes of holiday defined by the
   /// Labor Code, the regular holidays and the special (non-working) days,
   /// which are also the days on which banks supervised by the Bangko
   /// Sentral ng Pilipinas are closed. The list additionally contains a few
   /// dates on which the exchange alone suspended trading, so it is not a
   /// banking calendar.
   ///
   /// Holidays with a fixed date or a computable rule:
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st
   /// Maundy Thursday
   /// Good Friday
   /// Araw ng Kagitingan (Day of Valor), April 9th
   /// Labor Day, May 1st
   /// Independence Day, June 12th
   /// Ninoy Aquino Day, August 21st (a special non-working day since RA 9256 of 2004)
   /// National Heroes Day, the last Monday of August
   /// All Saints' Day, November 1st
   /// Bonifacio Day, November 30th
   /// Feast of the Immaculate Conception, December 8th (a special non-working day since RA 10966 of 2017)
   /// Christmas Day, December 25th
   /// Rizal Day, December 30th
   /// Last Day of the Year, December 31st
   ///
   /// Black Saturday is proclaimed a special (non-working) day every year,
   /// but by construction it always falls on a Saturday and so is already
   /// covered by the weekend rule.
   ///
   /// Holidays with no fixed rule, tabulated for 2020 to 2027:
   /// Eid'l Fitr
   /// Eid'l Adha
   /// Chinese New Year (a special non-working day since 2012)
   /// All Souls' Day and Christmas Eve, which are proclaimed in most but not all years
   /// EDSA People Power Revolution Anniversary, a special non-working day up to 2023
   /// and a special working day from 2025
   /// Election days
   /// One-off additional special non-working days, and the two days on which the
   /// exchange was closed by the COVID-19 trading suspension of March 2020
   ///
   /// A handful of the rule-based holidays above were transferred to another
   /// date by proclamation (Bonifacio Day in 2023, Ninoy Aquino Day in 2024)
   /// or downgraded to a special working day (the Last Day of the Year in
   /// 2021); those years are handled as explicit exceptions.
   ///
   /// The Islamic festivals, Chinese New Year and the additional special
   /// days are set each year by presidential proclamation rather than by
   /// rule, so they are tabulated from the published proclamations rather
   /// than computed. Outside the tabulated range only the rule-based
   /// holidays above are returned. The 2027 entries cover only the festivals
   /// whose dates can be predicted (Chinese New Year and the two Islamic
   /// festivals, the latter still subject to moon sighting); any additional
   /// special (non-working) day declared for that year is missing. The rules
   /// also predate the "holiday economics" transfers of RA 9492, so years
   /// before 2011 are not reliable.
   ///
   /// Holiday dates compiled from the presidential proclamations published
   /// by the Official Gazette and the Presidential Communications Office,
   /// cross-checked against https://www.officeholidays.com/countries/philippines.
   /// They should be verified against the trading calendar published by the
   /// Philippine Stock Exchange at https://www.pse.com.ph/ before being relied upon.
   /// </remarks>
   public class Philippines : Calendar
   {
      /// <summary>
      /// Available Philippine calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Philippine stock exchange.
         /// </summary>
         PSE
      }

      public Philippines() : this(Market.PSE) { }

      public Philippines(Market m)
      {
         // all calendar instances share the same implementation instance
         _impl = m switch
         {
            Market.PSE => PseImpl.Singleton,
            _ => throw new ArgumentException("Unknown market: " + m)
         };
      }

      private sealed class PseImpl : WesternImpl
      {
         public static readonly PseImpl Singleton = new();
         private PseImpl() { }

         public override string name() { return "Philippine stock exchange"; }

         private static readonly Date[] TabulatedHolidays =
         {
            // 2020
            new Date(25, Month.January, 2020), // Chinese New Year
            new Date(25, Month.February, 2020), // EDSA People Power Revolution Anniversary
            new Date(17, Month.March, 2020), // COVID-19 trading suspension
            new Date(18, Month.March, 2020), // Market Holiday
            new Date(25, Month.May, 2020), // Eid'l Fitr
            new Date(31, Month.July, 2020), // Eid'l Adha
            new Date(2, Month.November, 2020), // All Souls' Day
            new Date(12, Month.November, 2020), // No Trading
            new Date(24, Month.December, 2020), // Christmas Eve
            // 2021
            new Date(12, Month.February, 2021), // Chinese New Year
            new Date(25, Month.February, 2021), // EDSA People Power Revolution Anniversary
            new Date(13, Month.May, 2021), // Eid'l Fitr
            new Date(20, Month.July, 2021), // Eid'l Adha
            // 2022
            new Date(1, Month.February, 2022), // Chinese New Year
            new Date(25, Month.February, 2022), // EDSA People Power Revolution Anniversary
            new Date(3, Month.May, 2022), // Eid'l Fitr
            new Date(9, Month.May, 2022), // National and local elections
            new Date(10, Month.July, 2022), // Eid'l Adha
            new Date(26, Month.September, 2022), // No Trading
            new Date(31, Month.October, 2022), // Additional special (non-working) day
            new Date(26, Month.December, 2022), // Additional special (non-working) day
            // 2023
            new Date(2, Month.January, 2023), // Additional special (non-working) day
            new Date(24, Month.February, 2023), // EDSA anniversary, in lieu of February 25th
            new Date(10, Month.April, 2023), // Araw ng Kagitingan, in lieu of April 9th
            new Date(21, Month.April, 2023), // Eid'l Fitr
            new Date(28, Month.June, 2023), // Eid'l Adha
            new Date(30, Month.October, 2023), // Barangay and Sangguniang Kabataan elections
            new Date(2, Month.November, 2023), // All Souls' Day
            new Date(27, Month.November, 2023), // Bonifacio Day, in lieu of November 30th
            new Date(26, Month.December, 2023), // Additional special (non-working) day
            // 2024
            new Date(9, Month.February, 2024), // Additional special (non-working) day
            new Date(10, Month.February, 2024), // Chinese New Year
            new Date(10, Month.April, 2024), // Eid'l Fitr
            new Date(17, Month.June, 2024), // Eid'l Adha
            new Date(24, Month.July, 2024), // Closed - Typhoon
            new Date(23, Month.August, 2024), // Ninoy Aquino Day, in lieu of August 21st
            new Date(2, Month.November, 2024), // All Souls' Day
            new Date(24, Month.December, 2024), // Christmas Eve
            // 2025
            new Date(29, Month.January, 2025), // Chinese New Year
            new Date(1, Month.April, 2025), // Eid'l Fitr
            new Date(12, Month.May, 2025), // National and local elections
            new Date(6, Month.June, 2025), // Eid'l Adha
            new Date(27, Month.July, 2025), // Founding anniversary of the Iglesia ni Cristo
            new Date(31, Month.October, 2025), // Additional special (non-working) day
            new Date(24, Month.December, 2025), // Christmas Eve
            // 2026
            new Date(17, Month.February, 2026), // Chinese New Year
            new Date(20, Month.March, 2026), // Eid'l Fitr
            new Date(27, Month.May, 2026), // Eid'l Adha
            new Date(2, Month.November, 2026), // All Souls' Day
            new Date(24, Month.December, 2026), // Christmas Eve
            // 2027
            new Date(6, Month.February, 2027), // Chinese New Year
            new Date(10, Month.March, 2027), // Eid'l Fitr
            new Date(17, Month.May, 2027), // Eid'l Adha
            new Date(2, Month.November, 2027), // All Souls' Day
            new Date(24, Month.December, 2027), // Christmas Eve
         };

         private static bool isTabulatedHoliday(Date date)
         {
            return Array.BinarySearch(TabulatedHolidays, new Date(date.Day, (Month)date.Month, date.Year)) >= 0;
         }

         private static readonly Date[] WithdrawnHolidays =
         {
            new Date(31, Month.December, 2021), // declared a special working day
            new Date(30, Month.November, 2023), // Bonifacio Day moved to November 27th
            new Date(21, Month.August, 2024), // Ninoy Aquino Day moved to August 23rd
         };

         private static bool isWithdrawnHoliday(Date date)
         {
            return Array.BinarySearch(WithdrawnHolidays, new Date(date.Day, (Month)date.Month, date.Year)) >= 0;
         }

         // Fixed-date holidays
         private static bool isFixedHoliday(int d, Month m)
         {
            switch (m)
            {
               case Month.January:
                  return d == 1; // New Year's Day
               case Month.April:
                  return d == 9; // Araw ng Kagitingan (Day of Valor)
               case Month.May:
                  return d == 1; // Labor Day
               case Month.June:
                  return d == 12; // Independence Day
               case Month.November:
                  return d == 1 // All Saints' Day
                         || d == 30; // Bonifacio Day
               case Month.December:
                  return d == 25 // Christmas Day
                         || d == 30 // Rizal Day
                         || d == 31; // Last Day of the Year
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

            if (isWeekend(w))
               return false;

            if (isWithdrawnHoliday(date))
               return true;

            if (isFixedHoliday(d, m)
                // Maundy Thursday
                || (dd == em - 4)
                // Good Friday
                || (dd == em - 3)
                // Ninoy Aquino Day (a special non-working day since RA 9256)
                || (d == 21 && m == Month.August && y >= 2004)
                // National Heroes Day (the last Monday of August)
                || (d >= 25 && m == Month.August && w == DayOfWeek.Monday)
                // Feast of the Immaculate Conception (since RA 10966)
                || (d == 8 && m == Month.December && y >= 2018))
               return false;

            return !isTabulatedHoliday(date);
         }
      }
   }
}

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
   /// Malaysian calendars
   /// </summary>
   /// <remarks>
   /// Holidays for the Kuala Lumpur stock exchange (Bursa Malaysia).
   ///
   /// Bursa Malaysia observes the federal public holidays gazetted for the
   /// Federal Territory of Kuala Lumpur, so state-only holidays (for example
   /// Good Friday in Sabah and Sarawak, or the Harvest Festival in Sabah and
   /// Labuan) are deliberately not included.
   ///
   /// Holidays with a fixed date:
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st
   /// Federal Territory Day, February 1st
   /// Labour Day, May 1st
   /// National Day (Hari Merdeka), August 31st
   /// Malaysia Day, September 16th (a federal holiday since 2010)
   /// Christmas Day, December 25th
   ///
   /// Holidays with no fixed rule, tabulated for 2015 to 2027:
   /// Chinese New Year (two days)
   /// Thaipusam
   /// Wesak Day
   /// Deepavali
   /// Nuzul Al-Quran
   /// Hari Raya Aidilfitri (two days)
   /// Hari Raya Haji
   /// Awal Muharram
   /// Maulidur Rasul
   /// Birthday of the Yang di-Pertuan Agong
   /// Substitute days granted when a gazetted holiday falls on a Sunday
   /// One-off federal holidays (royal installations, the 2018 general
   /// election, the 2017 SEA Games)
   ///
   /// The Islamic, Chinese and Hindu festivals are set each year by
   /// proclamation rather than by calculation, so they are tabulated from the
   /// published holiday lists rather than computed. Outside the tabulated
   /// range only the fixed-date holidays above are returned.
   ///
   /// Holiday dates compiled from the gazetted Malaysian public holiday
   /// lists published at https://www.officeholidays.com/countries/malaysia,
   /// cross-checked for 2021-2026 against Google's public Malaysia holiday
   /// calendar. They should be verified against the trading calendar published
   /// by Bursa Malaysia at https://www.bursamalaysia.com/ before being relied upon.
   /// </remarks>
   public class Malaysia : Calendar
   {
      /// <summary>
      /// Available Malaysian calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Kuala Lumpur stock exchange.
         /// </summary>
         KLSE
      }

      public Malaysia() : this(Market.KLSE) { }

      public Malaysia(Market m)
      {
         // all calendar instances share the same implementation instance
         _impl = m switch
         {
            Market.KLSE => KlseImpl.Singleton,
            _ => throw new ArgumentException("Unknown market: " + m)
         };
      }

      private sealed class KlseImpl : WesternImpl
      {
         public static readonly KlseImpl Singleton = new();
         private KlseImpl() { }

         public override string name() { return "Kuala Lumpur stock exchange"; }

         private static readonly Date[] TabulatedHolidays =
         {
            // 2015
            new Date(3, Month.January, 2015), // Maulidur Rasul
            new Date(2, Month.February, 2015), // Federal Territory Day
            new Date(3, Month.February, 2015), // Thaipusam
            new Date(19, Month.February, 2015), // Chinese New Year
            new Date(20, Month.February, 2015), // Chinese New Year
            new Date(4, Month.May, 2015), // Wesak Day
            new Date(6, Month.June, 2015), // Agong's Birthday
            new Date(4, Month.July, 2015), // Nuzul Al-Quran
            new Date(17, Month.July, 2015), // Hari Raya Aidilfitri
            new Date(18, Month.July, 2015), // Hari Raya Aidilfitri
            new Date(24, Month.September, 2015), // Hari Raya Haji
            new Date(14, Month.October, 2015), // Awal Muharram
            new Date(10, Month.November, 2015), // Deepavali
            new Date(24, Month.December, 2015), // Maulidur Rasul
            // 2016
            new Date(24, Month.January, 2016), // Thaipusam
            new Date(25, Month.January, 2016), // Thaipusam
            new Date(8, Month.February, 2016), // Chinese New Year
            new Date(9, Month.February, 2016), // Chinese New Year
            new Date(2, Month.May, 2016), // Labour Day
            new Date(21, Month.May, 2016), // Wesak Day
            new Date(4, Month.June, 2016), // Agong's Birthday
            new Date(22, Month.June, 2016), // Nuzul Al-Quran
            new Date(6, Month.July, 2016), // Hari Raya Aidilfitri
            new Date(7, Month.July, 2016), // Hari Raya Aidilfitri
            new Date(12, Month.September, 2016), // Hari Raya Haji
            new Date(2, Month.October, 2016), // Awal Muharram
            new Date(3, Month.October, 2016), // Awal Muharram
            new Date(29, Month.October, 2016), // Deepavali
            new Date(12, Month.December, 2016), // Maulidur Rasul
            new Date(26, Month.December, 2016), // Christmas Day (in lieu)
            // 2017
            new Date(2, Month.January, 2017), // New Year's Day (in lieu)
            new Date(28, Month.January, 2017), // Chinese New Year
            new Date(29, Month.January, 2017), // Chinese New Year
            new Date(30, Month.January, 2017), // Chinese New Year
            new Date(9, Month.February, 2017), // Thaipusam
            new Date(11, Month.February, 2017), // Thaipusam
            new Date(24, Month.April, 2017), // Installation of the 15th Yang di-Pertuan Agong
            new Date(10, Month.May, 2017), // Wesak Day
            new Date(3, Month.June, 2017), // Agong's Birthday
            new Date(11, Month.June, 2017), // Nuzul Al-Quran
            new Date(12, Month.June, 2017), // Nuzul Al-Quran
            new Date(25, Month.June, 2017), // Hari Raya Aidilfitri
            new Date(26, Month.June, 2017), // Hari Raya Aidilfitri
            new Date(27, Month.June, 2017), // Hari Raya Aidilfitri
            new Date(1, Month.September, 2017), // Hari Raya Haji
            new Date(4, Month.September, 2017), // Special holiday, 29th SEA Games
            new Date(22, Month.September, 2017), // Awal Muharram
            new Date(18, Month.October, 2017), // Deepavali
            new Date(1, Month.December, 2017), // Maulidur Rasul
            // 2018
            new Date(31, Month.January, 2018), // Thaipusam
            new Date(16, Month.February, 2018), // Chinese New Year
            new Date(17, Month.February, 2018), // Chinese New Year
            new Date(9, Month.May, 2018), // GE14 polling day
            new Date(10, Month.May, 2018), // Special Holiday
            new Date(11, Month.May, 2018), // Special Holiday
            new Date(29, Month.May, 2018), // Wesak Day
            new Date(2, Month.June, 2018), // Nuzul Al-Quran
            new Date(15, Month.June, 2018), // Hari Raya Aidilfitri
            new Date(16, Month.June, 2018), // Hari Raya Aidilfitri
            new Date(22, Month.August, 2018), // Hari Raya Haji
            new Date(10, Month.September, 2018), // Agong's Birthday
            new Date(11, Month.September, 2018), // Awal Muharram
            new Date(17, Month.September, 2018), // Malaysia Day (in lieu)
            new Date(6, Month.November, 2018), // Deepavali
            new Date(20, Month.November, 2018), // Maulidur Rasul
            // 2019
            new Date(21, Month.January, 2019), // Thaipusam
            new Date(5, Month.February, 2019), // Chinese New Year
            new Date(6, Month.February, 2019), // Chinese New Year
            new Date(20, Month.May, 2019), // Wesak Day
            new Date(22, Month.May, 2019), // Nuzul Al-Quran
            new Date(5, Month.June, 2019), // Hari Raya Aidilfitri
            new Date(6, Month.June, 2019), // Hari Raya Aidilfitri (in lieu)
            new Date(30, Month.July, 2019), // Installation of the 16th Yang di-Pertuan Agong
            new Date(11, Month.August, 2019), // Hari Raya Haji
            new Date(12, Month.August, 2019), // Hari Raya Haji (in lieu)
            new Date(1, Month.September, 2019), // Awal Muharram
            new Date(2, Month.September, 2019), // Awal Muharram (in lieu)
            new Date(9, Month.September, 2019), // Agong's Birthday
            new Date(27, Month.October, 2019), // Deepavali
            new Date(28, Month.October, 2019), // Deepavali (in lieu)
            new Date(9, Month.November, 2019), // Maulidur Rasul
            // 2020
            new Date(25, Month.January, 2020), // Chinese New Year
            new Date(26, Month.January, 2020), // Chinese New Year
            new Date(27, Month.January, 2020), // Chinese New Year
            new Date(9, Month.February, 2020), // Thaipusam
            new Date(7, Month.May, 2020), // Wesak Day
            new Date(10, Month.May, 2020), // Nuzul Al-Quran
            new Date(11, Month.May, 2020), // Nuzul Al-Quran (in lieu)
            new Date(24, Month.May, 2020), // Hari Raya Aidilfitri
            new Date(25, Month.May, 2020), // Hari Raya Aidilfitri (in lieu)
            new Date(26, Month.May, 2020), // Hari Raya Aidilfitri (in lieu)
            new Date(8, Month.June, 2020), // Agong's Birthday
            new Date(31, Month.July, 2020), // Hari Raya Haji
            new Date(20, Month.August, 2020), // Awal Muharram
            new Date(29, Month.October, 2020), // Maulidur Rasul
            new Date(14, Month.November, 2020), // Deepavali
            // 2021
            new Date(28, Month.January, 2021), // Thaipusam
            new Date(12, Month.February, 2021), // Chinese New Year
            new Date(13, Month.February, 2021), // Chinese New Year
            new Date(29, Month.April, 2021), // Nuzul Al-Quran
            new Date(13, Month.May, 2021), // Hari Raya Aidilfitri
            new Date(14, Month.May, 2021), // Hari Raya Aidilfitri (in lieu)
            new Date(26, Month.May, 2021), // Wesak Day
            new Date(7, Month.June, 2021), // Agong's Birthday
            new Date(20, Month.July, 2021), // Hari Raya Haji
            new Date(10, Month.August, 2021), // Awal Muharram
            new Date(19, Month.October, 2021), // Maulidur Rasul
            new Date(4, Month.November, 2021), // Deepavali
            new Date(3, Month.December, 2021), // Special Holiday (Federal Territories)
            // 2022
            new Date(18, Month.January, 2022), // Thaipusam
            new Date(1, Month.February, 2022), // Chinese New Year
            new Date(2, Month.February, 2022), // Chinese New Year
            new Date(3, Month.February, 2022), // Federal Territory Day (in lieu)
            new Date(19, Month.April, 2022), // Nuzul Al-Quran
            new Date(2, Month.May, 2022), // Hari Raya Aidilfitri
            new Date(3, Month.May, 2022), // Hari Raya Aidilfitri (in lieu)
            new Date(4, Month.May, 2022), // Labour Day (in lieu)
            new Date(15, Month.May, 2022), // Wesak Day
            new Date(16, Month.May, 2022), // Wesak Day (in lieu)
            new Date(6, Month.June, 2022), // Agong's Birthday
            new Date(10, Month.July, 2022), // Hari Raya Haji
            new Date(11, Month.July, 2022), // Hari Raya Haji (in lieu)
            new Date(30, Month.July, 2022), // Awal Muharram
            new Date(9, Month.October, 2022), // Maulidur Rasul
            new Date(10, Month.October, 2022), // Maulidur Rasul (in lieu)
            new Date(24, Month.October, 2022), // Deepavali
            new Date(18, Month.November, 2022), // Special days
            new Date(28, Month.November, 2022), // Special Bank Holiday
            new Date(26, Month.December, 2022), // Christmas Day (in lieu)
            // 2023
            new Date(2, Month.January, 2023), // New Year's Day (in lieu)
            new Date(22, Month.January, 2023), // Chinese New Year
            new Date(23, Month.January, 2023), // Chinese New Year
            new Date(24, Month.January, 2023), // Chinese New Year
            new Date(5, Month.February, 2023), // Thaipusam
            new Date(6, Month.February, 2023), // Thaipusam (in lieu)
            new Date(8, Month.April, 2023), // Nuzul Al-Quran
            new Date(21, Month.April, 2023), // Hari Raya Aidilfitri (in lieu)
            new Date(22, Month.April, 2023), // Hari Raya Aidilfitri
            new Date(23, Month.April, 2023), // Hari Raya Aidilfitri (in lieu)
            new Date(24, Month.April, 2023), // Hari Raya Aidilfitri (in lieu)
            new Date(4, Month.May, 2023), // Wesak Day
            new Date(5, Month.June, 2023), // Agong's Birthday
            new Date(29, Month.June, 2023), // Hari Raya Haji
            new Date(19, Month.July, 2023), // Awal Muharram
            new Date(28, Month.September, 2023), // Maulidur Rasul
            new Date(12, Month.November, 2023), // Deepavali
            new Date(13, Month.November, 2023), // Deepavali (in lieu)
            // 2024
            new Date(25, Month.January, 2024), // Thaipusam
            new Date(10, Month.February, 2024), // Chinese New Year
            new Date(11, Month.February, 2024), // Chinese New Year
            new Date(12, Month.February, 2024), // Chinese New Year
            new Date(28, Month.March, 2024), // Nuzul Al-Quran
            new Date(10, Month.April, 2024), // Hari Raya Aidilfitri
            new Date(11, Month.April, 2024), // Hari Raya Aidilfitri
            new Date(22, Month.May, 2024), // Wesak Day
            new Date(3, Month.June, 2024), // Agong's Birthday
            new Date(17, Month.June, 2024), // Hari Raya Haji
            new Date(7, Month.July, 2024), // Awal Muharram
            new Date(8, Month.July, 2024), // Awal Muharram
            new Date(16, Month.September, 2024), // Maulidur Rasul
            new Date(31, Month.October, 2024), // Deepavali
            // 2025
            new Date(29, Month.January, 2025), // Chinese New Year
            new Date(30, Month.January, 2025), // Chinese New Year
            new Date(11, Month.February, 2025), // Thaipusam
            new Date(18, Month.March, 2025), // Nuzul Al-Quran
            new Date(30, Month.March, 2025), // Hari Raya Aidilfitri (in lieu)
            new Date(31, Month.March, 2025), // Hari Raya Aidilfitri
            new Date(1, Month.April, 2025), // Hari Raya Aidilfitri (in lieu)
            new Date(12, Month.May, 2025), // Wesak Day
            new Date(2, Month.June, 2025), // Agong's Birthday
            new Date(7, Month.June, 2025), // Hari Raya Haji
            new Date(27, Month.June, 2025), // Awal Muharram
            new Date(1, Month.September, 2025), // National Day (in lieu)
            new Date(5, Month.September, 2025), // Maulidur Rasul
            new Date(15, Month.September, 2025), // Malaysia Day (in lieu)
            new Date(20, Month.October, 2025), // Deepavali
            // 2026
            new Date(1, Month.February, 2026), // Thaipusam
            new Date(2, Month.February, 2026), // Thaipusam (in lieu)
            new Date(17, Month.February, 2026), // Chinese New Year
            new Date(18, Month.February, 2026), // Chinese New Year
            new Date(7, Month.March, 2026), // Nuzul Al-Quran
            new Date(20, Month.March, 2026), // Hari Raya Aidilfitri (in lieu)
            new Date(21, Month.March, 2026), // Hari Raya Aidilfitri
            new Date(22, Month.March, 2026), // Hari Raya Aidilfitri (in lieu)
            new Date(23, Month.March, 2026), // Hari Raya Aidilfitri (in lieu)
            new Date(27, Month.May, 2026), // Hari Raya Haji
            new Date(31, Month.May, 2026), // Wesak Day
            new Date(1, Month.June, 2026), // Agong's Birthday
            new Date(17, Month.June, 2026), // Awal Muharram
            new Date(25, Month.August, 2026), // Maulidur Rasul
            new Date(8, Month.November, 2026), // Deepavali
            new Date(9, Month.November, 2026), // Deepavali (in lieu)
            // 2027
            new Date(22, Month.January, 2027), // Thaipusam
            new Date(6, Month.February, 2027), // Chinese New Year
            new Date(7, Month.February, 2027), // Chinese New Year
            new Date(24, Month.February, 2027), // Nuzul Al-Quran
            new Date(10, Month.March, 2027), // Hari Raya Aidilfitri
            new Date(11, Month.March, 2027), // Hari Raya Aidilfitri (in lieu)
            new Date(17, Month.May, 2027), // Hari Raya Haji (in lieu)
            new Date(20, Month.May, 2027), // Wesak Day
            new Date(5, Month.June, 2027), // Agong's Birthday
            new Date(6, Month.June, 2027), // Awal Muharram
            new Date(15, Month.August, 2027), // Maulidur Rasul
            new Date(30, Month.October, 2027), // Deepavali
         };

         private static bool isTabulatedHoliday(Date date)
         {
            return Array.BinarySearch(TabulatedHolidays, new Date(date.Day, (Month)date.Month, date.Year)) >= 0;
         }

         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day;
            var m = (Month)date.Month;
            var y = date.Year;

            if (isWeekend(w)
               // New Year's Day
               || (d == 1 && m == Month.January)
               // Federal Territory Day
               || (d == 1 && m == Month.February)
               // Labour Day
               || (d == 1 && m == Month.May)
               // National Day
               || (d == 31 && m == Month.August)
               // Malaysia Day (a federal holiday since 2010)
               || (d == 16 && m == Month.September && y >= 2010)
               // Christmas Day
               || (d == 25 && m == Month.December))
               return false;

            return !isTabulatedHoliday(date);
         }
      }
   }
}

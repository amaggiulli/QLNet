/*
 Copyright (C) 2008-2022 Andrea Maggiulli (a.maggiulli@gmail.com)
 Copyright (C) 2008 Alessandro Duci
 Copyright (C) 2008, 2009 Siarhei Novik (snovik@gmail.com)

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
   /// Taiwanese calendars
   /// </summary>
   /// <remarks>
   /// Holidays for the Taiwan stock exchange
   /// (data from https://www.twse.com.tw/en/trading/holiday.html):
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st (possibly moved to Friday or Monday since 2015)
   /// Peace Memorial Day, February 28 (possibly moved to Friday or Monday since 2015)
   /// Labor Day, May 1st (possibly moved to Friday or Monday since 2015)
   /// Teachers' Day, September 28th (since 2025, possibly moved to Friday or Monday)
   /// Double Tenth National Day, October 10th (possibly moved to Friday or Monday since 2015)
   /// Taiwan Retrocession Day, October 25th (since 2025, possibly moved to Friday or Monday)
   /// Constitution Day, December 25th (since 2025, possibly moved to Friday or Monday)
   ///
   /// Other holidays for which no rule is given
   /// (data available for 2002-2027 only:)
   /// Chinese Lunar New Year
   /// Tomb Sweeping Day
   /// Dragon Boat Festival
   /// Moon Festival
   /// </remarks>
   public class Taiwan :  Calendar
   {
      public enum Market
      {
         /// <summary>
         /// Taiwan stock exchange
         /// </summary>
         TSEC
      }

      public Taiwan() : this(Market.TSEC) { }

      public Taiwan(Market m) : base()
      {
         _impl = m switch
         {
            Market.TSEC => Impl.Singleton,
            _ => throw new ArgumentException("Unknown market: " + m)
         };
      }

      private class Impl : CalendarImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Taiwan stock exchange"; }
         public override bool isWeekend(DayOfWeek w)
         {
            return w == DayOfWeek.Saturday || w == DayOfWeek.Sunday;
         }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;

            if (isWeekend(w)
               // New Year's Day (possibly moved to Friday or Monday since 2015)
               || ((d == 1 || (d == 2 && w == DayOfWeek.Monday && y >= 2015)) && m == Month.January)
               || (d == 31 && w == DayOfWeek.Friday && m == Month.December && y >= 2015)
               // Peace Memorial Day (possibly moved to Friday or Monday since 2015)
               || ((d == 28 || (d == 27 && w == DayOfWeek.Friday && y >= 2015)
                   || (d == 29 && w == DayOfWeek.Monday && y >= 2015)) && m == Month.February)
               || (d == 1 && w == DayOfWeek.Monday && m == Month.March && !Date.IsLeapYear(y) && y >= 2015)
               // Labor Day (possibly moved to Friday or Monday since 2015)
               || ((d == 1 || (d == 2 && w == DayOfWeek.Monday && y >= 2015)) && m == Month.May)
               || (d == 30 && w == DayOfWeek.Friday && m == Month.April && y >= 2015)
               // Teachers' Day (since 2025, possibly moved to Friday or Monday)
               || ((d == 28 || (d == 27 && w == DayOfWeek.Friday) || (d == 29 && w == DayOfWeek.Monday))
                  && m == Month.September && y >= 2025)
               // Double Tenth (possibly moved to Friday or Monday since 2015)
               || ((d == 10 || (d == 9 && w == DayOfWeek.Friday && y >= 2015)
                   || (d == 11 && w == DayOfWeek.Monday && y >= 2015)) && m == Month.October)
               // Taiwan Retrocession Day (since 2025, possibly moved to Friday or Monday)
               || ((d == 25 || (d == 24 && w == DayOfWeek.Friday) || (d == 26 && w == DayOfWeek.Monday))
                  && m == Month.October && y >= 2025)
               // Constitution Day (since 2025, possibly moved to Friday or Monday)
               || ((d == 25 || (d == 24 && w == DayOfWeek.Friday) || (d == 26 && w == DayOfWeek.Monday))
                  && m == Month.December && y >= 2025)
               )
               return false;

            switch (y)
            {
               case 2002:
                  // Dragon Boat Festival and Moon Festival fall on Saturday
                  if (// Chinese Lunar New Year
                     (d >= 9 && d <= 17 && m == Month.February)
                     // Tomb Sweeping Day
                     || (d == 5 && m == Month.April)
                     )
                     return false;
                  break;

               case 2003:
                  // Tomb Sweeping Day falls on Saturday
                  if (// Chinese Lunar New Year
                     ((d >= 31 && m == Month.January) || (d <= 5 && m == Month.February))
                     // Dragon Boat Festival
                     || (d == 4 && m == Month.June)
                     // Moon Festival
                     || (d == 11 && m == Month.September)
                     )
                     return false;
                  break;

               case 2004:
                  // Tomb Sweeping Day falls on Sunday
                  if (// Chinese Lunar New Year
                     (d >= 21 && d <= 26 && m == Month.January)
                     // Dragon Boat Festival
                     || (d == 22 && m == Month.June)
                     // Moon Festival
                     || (d == 28 && m == Month.September)
                     )
                     return false;
                  break;

               case 2005:
                  // Dragon Boat and Moon Festival fall on Saturday or Sunday
                  if (// Chinese Lunar New Year
                     (d >= 6 && d <= 13 && m == Month.February)
                     // Tomb Sweeping Day
                     || (d == 5 && m == Month.April)
                     // make up for Labor Day, not seen in other years
                     || (d == 2 && m == Month.May)
                     )
                     return false;
                  break;

               case 2006:
                  // Dragon Boat and Moon Festival fall on Saturday or Sunday
                  if (// Chinese Lunar New Year
                     ((d >= 28 && m == Month.January) || (d <= 5 && m == Month.February))
                     // Tomb Sweeping Day
                     || (d == 5 && m == Month.April)
                     // Dragon Boat Festival
                     || (d == 31 && m == Month.May)
                     // Moon Festival
                     || (d == 6 && m == Month.October)
                     )
                     return false;
                  break;

               case 2007:
                  if (// Chinese Lunar New Year
                     (d >= 17 && d <= 25 && m == Month.February)
                     // Tomb Sweeping Day
                     || (d == 5 && m == Month.April)
                     // adjusted holidays
                     || (d == 6 && m == Month.April)
                     || (d == 18 && m == Month.June)
                     // Dragon Boat Festival
                     || (d == 19 && m == Month.June)
                     // adjusted holiday
                     || (d == 24 && m == Month.September)
                     // Moon Festival
                     || (d == 25 && m == Month.September)
                     )
                     return false;
                  break;

               case 2008:
                  if (// Chinese Lunar New Year
                     (d >= 4 && d <= 11 && m == Month.February)
                     // Tomb Sweeping Day
                     || (d == 4 && m == Month.April)
                     )
                     return false;
                  break;

               case 2009:
                  if (// Public holiday
                     (d == 2 && m == Month.January)
                     // Chinese Lunar New Year
                     || (d >= 24 && m == Month.January)
                     // Tomb Sweeping Day
                     || (d == 4 && m == Month.April)
                     // Dragon Boat Festival
                     || ((d == 28 || d == 29) && m == Month.May)
                     // Moon Festival
                     || (d == 3 && m == Month.October)
                     )
                     return false;
                  break;

               case 2010:
                  if (// Chinese Lunar New Year
                        (d >= 13 && d <= 21 && m == Month.January)
                     // Tomb Sweeping Day
                     || (d == 5 && m == Month.April)
                     // Dragon Boat Festival
                     || (d == 16 && m == Month.May)
                     // Moon Festival
                     || (d == 22 && m == Month.September)
                     )
                     return false;
                  break;

               case 2011:
                  if (// Spring Festival
                        (d >= 2 && d <= 7 && m == Month.February)
                     // Children's Day
                     || (d == 4 && m == Month.April)
                     // Tomb Sweeping Day
                     || (d == 5 && m == Month.April)
                     // Labour Day
                     || (d == 2 && m == Month.May)
                     // Dragon Boat Festival
                     || (d == 6 && m == Month.June)
                     // Mid-Autumn Festival
                     || (d == 12 && m == Month.September)
                     )
                     return false;
                  break;

               case 2012:
                  if (// Spring Festival
                     (d >= 23 && d <= 27 && m == Month.January)
                     // Peace Memorial Day
                     || (d == 27 && m == Month.February)
                     // Children's Day
                     // Tomb Sweeping Day
                     || (d == 4 && m == Month.April)
                     // Labour Day
                     || (d == 1 && m == Month.May)
                     // Dragon Boat Festival
                     || (d == 23 && m == Month.June)
                     // Mid-Autumn Festival
                     || (d == 30 && m == Month.September)
                     // Memorial Day:
                     // Founding of the Republic of China
                     || (d == 31 && m == Month.December)
                     )
                     return false;
                  break;

               case 2013:
                  if (// Spring Festival
                     (d >= 10 && d <= 15 && m == Month.February)
                     // Children's Day
                     || (d == 4 && m == Month.April)
                     // Tomb Sweeping Day
                     || (d == 5 && m == Month.April)
                     // Labour Day
                     || (d == 1 && m == Month.May)
                     // Dragon Boat Festival
                     || (d == 12 && m == Month.June)
                     // Mid-Autumn Festival
                     || (d >= 19 && d <= 20 && m == Month.September)
                     )
                     return false;
                  break;

               case 2014:
                  if (// Lunar New Year
                     (d >= 28 && d <= 30 && m == Month.January)
                     // Spring Festival
                     || ((d == 31 && m == Month.January) || (d <= 4 && m == Month.February))
                     // Children's Day
                     || (d == 4 && m == Month.April)
                     // Tomb Sweeping Day
                     || (d == 5 && m == Month.April)
                     // Dragon Boat Festival
                     || (d == 2 && m == Month.June)
                     // Mid-Autumn Festival
                     || (d == 8 && m == Month.September)
                     )
                     return false;
                  break;

               case 2015:
                  if (// adjusted holidays
                     (d == 2 && m == Month.January)
                     // Lunar New Year
                     || (d >= 18 && d <= 23 && m == Month.February)
                     // adjusted holidays
                     || (d == 3 && m == Month.April)
                     // adjusted holidays
                     || (d == 6 && m == Month.April)
                     // adjusted holidays
                     || (d == 19 && m == Month.June)
                     // adjusted holidays
                     || (d == 28 && m == Month.September)
                     )
                     return false;
                  break;

               case 2016:
                  if (// Lunar New Year
                     (d >= 8 && d <= 12 && m == Month.February)
                     // Children's Day
                     || (d == 4 && m == Month.April)
                     // adjusted holidays
                     || (d == 5 && m == Month.April)
                     // Dragon Boat Festival
                     || (d == 9 && m == Month.June)
                     // adjusted holidays
                     || (d == 10 && m == Month.June)
                     // Mid-Autumn Festival
                     || (d == 15 && m == Month.September)
                     // adjusted holidays
                     || (d == 16 && m == Month.September)
                     )
                     return false;
                  break;

               case 2017:
                  if (// Lunar New Year
                     ((d >= 27 && m == Month.January) || (d == 1 && m == Month.February))
                     // adjusted holidays
                     || (d == 27 && m == Month.February)
                     // adjusted holidays
                     || (d == 3 && m == Month.April)
                     // Children's Day
                     || (d == 4 && m == Month.April)
                     // adjusted holidays
                     || (d == 29 && m == Month.May)
                     // Dragon Boat Festival
                     || (d == 30 && m == Month.May)
                     // Mid-Autumn Festival
                     || (d == 4 && m == Month.October)
                     // adjusted holidays
                     || (d == 9 && m == Month.October)
                     )
                     return false;
                  break;

               case 2018:
                  if (// Lunar New Year
                     (d >= 15 && d <= 20 && m == Month.February)
                     // Children's Day
                     || (d == 4 && m == Month.April)
                     // Tomb Sweeping Day
                     || (d == 5 && m == Month.April)
                     // adjusted holidays
                     || (d == 6 && m == Month.April)
                     // Dragon Boat Festival
                     || (d == 18 && m == Month.June)
                     // Mid-Autumn Festival
                     || (d == 24 && m == Month.September)
                     // adjusted holidays
                     || (d == 31 && m == Month.December)
                     )
                     return false;
                  break;

               case 2019:
                  if (// Lunar New Year
                     (d >= 4 && d <= 8 && m == Month.February)
                     // adjusted holidays
                     || (d == 1 && m == Month.March)
                     // Children's Day
                     || (d == 4 && m == Month.April)
                     // Tomb Sweeping Day
                     || (d == 5 && m == Month.April)
                     // Dragon Boat Festival
                     || (d == 7 && m == Month.June)
                     // Mid-Autumn Festival
                     || (d == 13 && m == Month.September)
                     // adjusted holidays
                     || (d == 11 && m == Month.October)
                     )
                     return false;
                  break;

               case 2020:
                  if (// adjusted holiday
                     (d == 23 && m == Month.January)
                     // Lunar New Year
                     || (d >= 24 && d <= 29 && m == Month.January)
                     // adjusted holiday
                     || (d == 2 && m == Month.April)
                     // adjusted holiday
                     || (d == 3 && m == Month.April)
                     // Dragon Boat Festival
                     || (d == 25 && m == Month.June)
                     // adjusted holiday
                     || (d == 26 && m == Month.June)
                     // Mid-Autumn Festival
                     || (d == 1 && m == Month.October)
                     // adjusted holiday
                     || (d == 2 && m == Month.October)
                     )
                     return false;
                  break;

               case 2021:
                  // Tomb Sweeping Day falls on Sunday
                  if (// adjusted holiday
                     (d == 10 && m == Month.February)
                     // Lunar New Year
                     || (d >= 11 && d <= 16 && m == Month.February)
                     // Children's Day
                     || (d == 2 && m == Month.April)
                     // adjusted holiday
                     || (d == 5 && m == Month.April)
                     // Dragon Boat Festival
                     || (d == 14 && m == Month.June)
                     // adjusted holiday
                     || (d == 20 && m == Month.September)
                     // Mid-Autumn Festival
                     || (d == 21 && m == Month.September)
                     )
                     return false;
                  break;

               case 2022:
                  // Mid-Autumn Festival falls on Saturday
                  if ( // Lunar New Year
                     ((d == 31 && m == Month.January) || (d <= 4 && m == Month.February))
                     // Children's Day
                     || (d == 4 && m == Month.April)
                     // Tomb Sweeping Day
                     || (d == 5 && m == Month.April)
                     // Dragon Boat Festival
                     || (d == 3 && m == Month.June)
                     // adjusted holiday
                     || (d == 9 && m == Month.September)
                     )
                     return false;
                  break;

               case 2023:
                  if (// adjusted holiday
                     (d == 20 && m == Month.January)
                     // Lunar New Year
                     || (d >= 21 && d <= 24 && m == Month.January)
                     // adjusted holiday
                     || (d >= 25 && d <= 27 && m == Month.January)
                     // adjusted holiday
                     || (d == 27 && m == Month.February)
                     // adjusted holiday
                     || (d == 3 && m == Month.April)
                     // Children's Day
                     || (d == 4 && m == Month.April)
                     // Tomb Sweeping Day
                     || (d == 5 && m == Month.April)
                     // Dragon Boat Festival
                     || (d == 22 && m == Month.June)
                     // adjusted holiday
                     || (d == 23 && m == Month.June)
                     // Mid-Autumn Festival
                     || (d == 29 && m == Month.September)
                     // adjusted holiday
                     || (d == 9 && m == Month.October)
                     )
                     return false;
                  break;

               case 2024:
                  if ( // adjusted holiday
                     (d == 8 && m == Month.February)
                     // Lunar New Year
                     || (d >= 9 && d <= 12 && m == Month.February)
                     // adjusted holiday
                     || (d >= 13 && d <= 14 && m == Month.February)
                     // Children's Day
                     || (d == 4 && m == Month.April)
                     // Tomb-sweeping Day
                     || (d == 5 && m == Month.April)
                     // Dragon Boat Festival
                     || (d == 10 && m == Month.June)
                     // Mid-autumn/Moon Festival
                     || (d == 17 && m == Month.September)
                  )
                     return false;
                  break;

               case 2025:
                  // Dragon Boat Festival falls on Saturday
                  if (// adjusted holiday
                     (d >= 23 && d <= 24 && m == Month.January)
                     // Lunar New Year
                     || (d >= 27 && d <= 31 && m == Month.January)
                     // adjusted holiday
                     || (d == 3 && m == Month.April)
                     // Children's Day & Tomb-sweeping Day
                     || (d == 4 && m == Month.April)
                     // adjusted holiday
                     || (d == 30 && m == Month.May)
                     // Mid-Autumn Festival
                     || (d == 6 && m == Month.October)
                     )
                     return false;
                  break;

               case 2026:
                  if (// adjusted holiday
                     (d >= 12 && d <= 13 && m == Month.February)
                     // Lunar New Year
                     || (d >= 16 && d <= 20 && m == Month.February)
                     // adjusted holiday
                     || (d == 3 && m == Month.April)
                     // adjusted holiday (Tomb-sweeping Day falls on Sunday)
                     || (d == 6 && m == Month.April)
                     // Dragon Boat Festival
                     || (d == 19 && m == Month.June)
                     // Mid-Autumn Festival
                     || (d == 25 && m == Month.September)
                     )
                     return false;
                  break;

               case 2027:
                  if (// no trading, the market opens only for clearing and settlement
                     (d >= 2 && d <= 3 && m == Month.February)
                     // Lunar New Year
                     || (d >= 4 && d <= 5 && m == Month.February)
                     || (d == 8 && m == Month.February)
                     // adjusted holiday
                     || (d >= 9 && d <= 10 && m == Month.February)
                     // Tomb-sweeping Day
                     || (d == 5 && m == Month.April)
                     // adjusted holiday (Children's Day falls on Sunday)
                     || (d == 6 && m == Month.April)
                     // Dragon Boat Festival
                     || (d == 9 && m == Month.June)
                     // Mid-Autumn Festival
                     || (d == 15 && m == Month.September)
                     )
                     return false;
                  break;
            }

            return true;
         }
      }

   }

}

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
   /// Hong Kong calendars
   /// </summary>
   /// <remarks>
   /// Holidays:
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st (possibly moved to Monday)
   /// Good Friday
   /// Easter Monday
   /// Labor Day, May 1st (possibly moved to Monday)
   /// SAR Establishment Day, July 1st (possibly moved to Monday)
   /// National Day, October 1st (possibly moved to Monday)
   /// Christmas, December 25th
   /// Boxing Day, December 26th
   /// December 27th, if Christmas falls on a Saturday or Sunday
   ///
   /// Other holidays for which no rule is given
   /// (data available for 2004-2027 only:)
   /// Lunar New Year
   /// Chinese New Year
   /// Ching Ming Festival
   /// Buddha's birthday
   /// Tuen NG Festival
   /// Mid-autumn Festival
   /// Chung Yeung Festival
   ///
   /// Data from http://www.hkex.com.hk
   /// </remarks>
   public class HongKong : Calendar
   {
      public enum Market
      {
         /// <summary>
         /// Hong Kong stock exchange
         /// </summary>
         HKEx
      }

      public HongKong() : this(Market.HKEx) { }

      public HongKong(Market m) : base()
      {
         _impl = m switch
         {
            Market.HKEx => Impl.Singleton,
            _ => throw new ArgumentException("Unknown market: " + m)
         };
      }

      private class Impl : WesternImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Hong Kong stock exchange"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            var em = easterMonday(y);

            if (isWeekend(w)
               // New Year's Day
               || ((d == 1 || ((d == 2) && w == DayOfWeek.Monday))
                  && m == Month.January)
               // Good Friday
               || (dd == em-3)
               // Easter Monday
               || (dd == em)
               // Labor Day
               || ((d == 1 || ((d == 2) && w == DayOfWeek.Monday)) && m == Month.May)
               // SAR Establishment Day
               || ((d == 1 || ((d == 2) && w == DayOfWeek.Monday)) && m == Month.July)
               // National Day
               || ((d == 1 || ((d == 2) && w == DayOfWeek.Monday))
                  && m == Month.October)
               // Christmas Day
               || (d == 25 && m == Month.December)
               // Boxing Day
               || (d == 26 && m == Month.December)
               // December 27th, when Christmas falls on a weekend
               || (d == 27 && (w == DayOfWeek.Monday || w == DayOfWeek.Tuesday) && m == Month.December)
               )
               return false;

            switch (y)
            {
               case 2004:
                  if (// Lunar New Year
                     ((d==22 || d==23 || d==24) && m == Month.January)
                     // Ching Ming Festival
                     || (d == 5 && m == Month.April)
                     // Buddha's birthday
                     || (d == 26 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 22 && m == Month.June)
                     // Mid-autumn festival
                     || (d == 29 && m == Month.September)
                     // Chung Yeung
                     || (d == 22 && m == Month.October))
                     return false;
                  break;

               case 2005:
                  if (// Lunar New Year
                     ((d==9 || d==10 || d==11) && m == Month.February)
                     // Ching Ming Festival
                     || (d == 5 && m == Month.April)
                     // Buddha's birthday
                     || (d == 16 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 11 && m == Month.June)
                     // Mid-autumn festival
                     || (d == 19 && m == Month.September)
                     // Chung Yeung festival
                     || (d == 11 && m == Month.October))
                     return false;
                  break;

               case 2006:
                  if (// Lunar New Year
                     ((d >= 28 && d <= 31) && m == Month.January)
                     // Ching Ming Festival
                     || (d == 5 && m == Month.April)
                     // Buddha's birthday
                     || (d == 5 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 31 && m == Month.May)
                     // Mid-autumn festival
                     || (d == 7 && m == Month.October)
                     // Chung Yeung festival
                     || (d == 30 && m == Month.October))
                     return false;
                  break;

               case 2007:
                  if (// Lunar New Year
                     ((d >= 17 && d <= 20) && m == Month.February)
                     // Ching Ming Festival
                     || (d == 5 && m == Month.April)
                     // Buddha's birthday
                     || (d == 24 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 19 && m == Month.June)
                     // Mid-autumn festival
                     || (d == 26 && m == Month.September)
                     // Chung Yeung festival
                     || (d == 19 && m == Month.October))
                     return false;
                  break;

               case 2008:
                  if (// Lunar New Year
                     ((d >= 7 && d <= 9) && m == Month.February)
                     // Ching Ming Festival
                     || (d == 4 && m == Month.April)
                     // Buddha's birthday
                     || (d == 12 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 9 && m == Month.June)
                     // Mid-autumn festival
                     || (d == 15 && m == Month.September)
                     // Chung Yeung festival
                     || (d == 7 && m == Month.October))
                     return false;
                  break;

               case 2009:
                  if (// Lunar New Year
                     ((d >= 26 && d <= 28) && m == Month.January)
                     // Ching Ming Festival
                     || (d == 4 && m == Month.April)
                     // Buddha's birthday
                     || (d == 2 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 28 && m == Month.May)
                     // Mid-autumn festival
                     || (d == 3 && m == Month.October)
                     // Chung Yeung festival
                     || (d == 26 && m == Month.October))
                     return false;
                  break;

               case 2010:
                  if (// Lunar New Year
                     ((d == 15 || d == 16) && m == Month.February)
                     // Ching Ming Festival
                     || (d == 6 && m == Month.April)
                     // Buddha's birthday
                     || (d == 21 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 16 && m == Month.June)
                     // Mid-autumn festival
                     || (d == 23 && m == Month.September))
                     return false;
                  break;

               case 2011:
                  if (// Lunar New Year
                     ((d == 3 || d == 4) && m == Month.February)
                     // Ching Ming Festival
                     || (d == 5 && m == Month.April)
                     // Buddha's birthday
                     || (d == 10 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 6 && m == Month.June)
                     // Mid-autumn festival
                     || (d == 13 && m == Month.September)
                     // Chung Yeung festival
                     || (d == 5 && m == Month.October))
                     return false;
                  break;

               case 2012:
                  if (// Lunar New Year
                     (d >= 23 && d <= 25 && m == Month.January)
                     // Ching Ming Festival
                     || (d == 4 && m == Month.April)
                     // Mid-autumn festival (moved, since the day following it is National Day)
                     || (d == 2 && m == Month.October)
                     // Chung Yeung festival
                     || (d == 23 && m == Month.October))
                     return false;
                  break;

               case 2013:
                  if (// Lunar New Year
                     (d >= 11 && d <= 13 && m == Month.February)
                     // Ching Ming Festival
                     || (d == 4 && m == Month.April)
                     // Buddha's birthday
                     || (d == 17 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 12 && m == Month.June)
                     // Mid-autumn festival
                     || (d == 20 && m == Month.September)
                     // Chung Yeung festival
                     || (d == 14 && m == Month.October))
                     return false;
                  break;

               case 2014:
                  if (// Lunar New Year
                     ((d == 31 && m == Month.January) || (d <= 3 && m == Month.February))
                     // Buddha's birthday
                     || (d == 6 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 2 && m == Month.June)
                     // Mid-autumn festival
                     || (d == 9 && m == Month.September)
                     // Chung Yeung festival
                     || (d == 2 && m == Month.October))
                     return false;
                  break;

               case 2015:
                  if (// Lunar New Year
                     ((d == 19 && m == Month.February) || (d == 20 && m == Month.February))
                     // The day following Easter Monday
                     || (d == 7 && m == Month.April)
                     // Buddha's birthday
                     || (d == 25 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 20 && m == Month.June)
                     // The 70th anniversary day of the victory of the Chinese
                     // people's war of resistance against Japanese aggression
                     || (d == 3 && m == Month.September)
                     // Mid-autumn festival
                     || (d == 28 && m == Month.September)
                     // Chung Yeung festival
                     || (d == 21 && m == Month.October))
                     return false;
                  break;

               case 2016:
                  if (// Lunar New Year
                     ((d >= 8 && d <= 10) && m == Month.February)
                     // Ching Ming Festival
                     || (d == 4 && m == Month.April)
                     // Tuen Ng festival
                     || (d == 9 && m == Month.June)
                     // Mid-autumn festival
                     || (d == 16 && m == Month.September)
                     // Chung Yeung festival
                     || (d == 10 && m == Month.October))
                     return false;
                  break;

               case 2017:
                  if (// Lunar New Year
                     ((d == 30 || d == 31) && m == Month.January)
                     // Ching Ming Festival
                     || (d == 4 && m == Month.April)
                     // Buddha's birthday
                     || (d == 3 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 30 && m == Month.May)
                     // Mid-autumn festival
                     || (d == 5 && m == Month.October))
                     return false;
                  break;

               case 2018:
                  if (// Lunar New Year
                     ((d == 16 && m == Month.February) || (d == 19 && m == Month.February))
                     // Ching Ming Festival
                     || (d == 5 && m == Month.April)
                     // Buddha's birthday
                     || (d == 22 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 18 && m == Month.June)
                     // Mid-autumn festival
                     || (d == 25 && m == Month.September)
                     // Chung Yeung festival
                     || (d == 17 && m == Month.October))
                     return false;
                  break;

               case 2019:
                  if (// Lunar New Year
                     ((d >= 5 && d <= 7) && m == Month.February)
                     // Ching Ming Festival
                     || (d == 5 && m == Month.April)
                     // Buddha's birthday
                     || (d == 13 && m == Month.May)
                     // Tuen Ng festival
                     || (d == 7 && m == Month.June)
                     // Chung Yeung festival
                     || (d == 7 && m == Month.October))
                     return false;
                  break;

               case 2020:
                  if (// Lunar New Year
                     ((d == 27 || d == 28) && m == Month.January)
                     // Ching Ming Festival
                     || (d == 4 && m == Month.April)
                     // Buddha's birthday
                     || (d == 30 && m == Month.April)
                     // Tuen Ng festival
                     || (d == 25 && m == Month.June)
                     // Mid-autumn festival
                     || (d == 2 && m == Month.October)
                     // Chung Yeung festival
                     || (d == 26 && m == Month.October))
                     return false;
                  break;
            }

            // data from https://www.hkex.com.hk/-/media/hkex-market/services/circulars-and-notices/participant-and-members-circulars/sehk/2020/ce_sehk_ct_038_2020.pdf
            if (y == 2021)
            {
               if (// Lunar New Year
                  ((d == 12 || d == 15) && m == Month.February)
                  // Ching Ming Festival
                  || (d == 5 && m == Month.April)
                  // The day following Easter Monday
                  || (d == 6 && m == Month.April)
                  // Buddha's birthday
                  || (d == 19 && m == Month.May)
                  // Tuen Ng festival
                  || (d == 14 && m == Month.June)
                  // Mid-autumn festival
                  || (d == 22 && m == Month.September)
                  // Chung Yeung festival
                  || (d == 14 && m == Month.October))
                  return false;
            }

            // data from https://www.hkex.com.hk/-/media/HKEX-Market/Services/Circulars-and-Notices/Participant-and-Members-Circulars/SEHK/2021/ce_SEHK_CT_082_2021.pdf
            if (y == 2022)
            {
               if (// Lunar New Year
                  ((d >= 1 && d <= 3) && m == Month.February)
                  // Ching Ming Festival
                  || (d == 5 && m == Month.April)
                  // Buddha's birthday
                  || (d == 9 && m == Month.May)
                  // Tuen Ng festival
                  || (d == 3 && m == Month.June)
                  // Mid-autumn festival
                  || (d == 12 && m == Month.September)
                  // Chung Yeung festival
                  || (d == 4 && m == Month.October))
                  return false;
            }

            // data from https://www.hkex.com.hk/-/media/HKEX-Market/Services/Circulars-and-Notices/Participant-and-Members-Circulars/SEHK/2022/ce_SEHK_CT_058_2022.pdf
            if (y == 2023)
            {
               if (// Lunar New Year
                  ((d >= 23 && d <= 25) && m == Month.January)
                  // Ching Ming Festival
                  || (d == 5 && m == Month.April)
                  // Buddha's birthday
                  || (d == 26 && m == Month.May)
                  // Tuen Ng festival
                  || (d == 22 && m == Month.June)
                  // Chung Yeung festival
                  || (d == 23 && m == Month.October))
                  return false;
            }

            // data from https://www.hkex.com.hk/-/media/HKEX-Market/Services/Circulars-and-Notices/Participant-and-Members-Circulars/SEHK/2023/ce_SEHK_CT_079_2023.pdf
            if (y == 2024)
            {
               if (// Lunar New Year
                  ((d == 12 || d == 13) && m == Month.February)
                  // Ching Ming Festival
                  || (d == 4 && m == Month.April)
                  // Buddha's birthday
                  || (d == 15 && m == Month.May)
                  // Tuen Ng festival
                  || (d == 10 && m == Month.June)
                  // Mid-autumn festival
                  || (d == 18 && m == Month.September)
                  // Chung Yeung festival
                  || (d == 11 && m == Month.October))
                  return false;
            }

            // data from https://www.hkex.com.hk/-/media/HKEX-Market/Services/Circulars-and-Notices/Participant-and-Members-Circulars/SEHK/2024/ce_SEHK_CT_063_2024.pdf
            if (y == 2025)
            {
               if (// Lunar New Year
                  ((d >= 29 && d <= 31) && m == Month.January)
                  // Ching Ming Festival
                  || (d == 4 && m == Month.April)
                  // Buddha's birthday
                  || (d == 5 && m == Month.May)
                  // Mid-autumn festival
                  || (d == 7 && m == Month.October)
                  // Chung Yeung festival
                  || (d == 29 && m == Month.October))
                  return false;
            }

            // data from https://www.gov.hk/en/about/abouthk/holiday/2026.htm
            if (y == 2026)
            {
               if (// Lunar New Year
                  ((d >= 17 && d <= 19) && m == Month.February)
                  // The day following Easter Monday
                  || (d == 7 && m == Month.April)
                  // Buddha's birthday
                  || (d == 25 && m == Month.May)
                  // Tuen Ng festival
                  || (d == 19 && m == Month.June)
                  // Chung Yeung festival
                  || (d == 19 && m == Month.October))
                  return false;
            }

            // data from https://www.gov.hk/en/about/abouthk/holiday/2027.htm
            if (y == 2027)
            {
               if (// Lunar New Year
                  ((d == 8 || d == 9) && m == Month.February)
                  // Ching Ming Festival
                  || (d == 5 && m == Month.April)
                  // Buddha's birthday
                  || (d == 13 && m == Month.May)
                  // Tuen Ng festival
                  || (d == 9 && m == Month.June)
                  // Mid-autumn festival
                  || (d == 16 && m == Month.September)
                  // Chung Yeung festival
                  || (d == 8 && m == Month.October))
                  return false;
            }

            return true;
         }
      }
   }
}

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
   /// Uzbek calendars
   /// </summary>
   /// <remarks>
   /// Holidays for the Uzbekistan Stock Exchange:
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st
   /// International Women's Day, March 8th
   /// Navruz (Persian New Year), March 21st
   /// Day of Remembrance and Honors, May 9th
   /// Independence Day, September 1st
   /// Teachers' Day, October 1st
   /// Constitution Day, December 8th
   /// Ramazon Hayit (Eid al-Fitr, from 2026)
   /// Qurbon Hayit (Eid al-Adha, from 2026)
   /// </remarks>
   public class Uzbekistan : Calendar
   {
      public Uzbekistan(Market m = Market.UZSE)
      {
         // all calendar instances on the same market share the same implementation instance
         switch (m)
         {
            case Market.UZSE:
               _impl = Impl.Singleton;
               break;
            default:
               Utils.QL_FAIL("unknown market");
               break;
         }
      }

      /// <summary>
      /// Available Uzbek calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Uzbekistan Stock Exchange calendar.
         /// </summary>
         UZSE
      }

      private sealed class Impl : WesternImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Uzbekistan Stock Exchange"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            var d = date.Day;
            var m = (Month)date.Month;
            if (isWeekend(w)
                || IslamicHolidays.isEidAlFitr(date)
                || IslamicHolidays.isEidAlAdha(date)
                // New Year's Day
                || (d == 1 && m == Month.January)
                // International Women's Day
                || (d == 8 && m == Month.March)
                // Navruz (Persian New Year)
                || (d == 21 && m == Month.March)
                // Day of Remembrance and Honors
                || (d == 9 && m == Month.May)
                // Independence Day
                || (d == 1 && m == Month.September)
                // Teachers' Day
                || (d == 1 && m == Month.October)
                // Constitution Day
                || (d == 8 && m == Month.December))
               return false;
            return true;
         }
      }
   }
}

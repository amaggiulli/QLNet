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
   /// North Macedonian calendars
   /// </summary>
   /// <remarks>
   /// Holidays for the Macedonian Stock Exchange:
   /// Saturdays
   /// Sundays
   /// New Year's Day, January 1st
   /// Orthodox Christmas, January 7th
   /// Orthodox Easter Monday
   /// Labour Day, May 1st
   /// Saints Cyril and Methodius Day, May 24th
   /// Republic Day, August 2nd
   /// Independence Day, September 8th
   /// Day of People's Uprising, October 11th
   /// Day of the Macedonian Revolutionary Struggle, October 23rd
   /// Saint Clement of Ohrid Day, December 8th
   /// Ramazan Bajram (Eid al-Fitr, from 2026)
   /// Kurban Bajram (Eid al-Adha, from 2026)
   /// </remarks>
   public class NorthMacedonia : Calendar
   {
      public NorthMacedonia(Market m = Market.MSE)
      {
         // all calendar instances on the same market share the same implementation instance
         switch (m)
         {
            case Market.MSE:
               _impl = Impl.Singleton;
               break;
            default:
               Utils.QL_FAIL("unknown market");
               break;
         }
      }

      /// <summary>
      /// Available North Macedonian calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Macedonian Stock Exchange calendar.
         /// </summary>
         MSE
      }

      private sealed class Impl : OrthodoxImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Macedonian Stock Exchange"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var em = easterMonday(date.Year);
            if (isWeekend(w)
                || IslamicHolidays.isEidAlFitr(date)
                || IslamicHolidays.isEidAlAdha(date)
                // New Year
                || (d == 1 && m == Month.January)
                // Orthodox Christmas
                || (d == 7 && m == Month.January)
                // Easter Monday
                || (dd == em)
                // Labour Day
                || (d == 1 && m == Month.May)
                // Saints Cyril and Methodius Day
                || (d == 24 && m == Month.May)
                // Republic Day
                || (d == 2 && m == Month.August)
                // Independence Day
                || (d == 8 && m == Month.September)
                // Day of People's Uprising
                || (d == 11 && m == Month.October)
                // Day of the Macedonian Revolutionary Struggle
                || (d == 23 && m == Month.October)
                // Saint Clement of Ohrid Day
                || (d == 8 && m == Month.December))
               return false;
            return true;
         }
      }
   }
}

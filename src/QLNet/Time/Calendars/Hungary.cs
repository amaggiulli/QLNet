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
   /// Hungarian calendar
   /// </summary>
   /// <remarks>
   /// Holidays:
   /// Saturdays
   /// Sundays
   /// Easter Monday
   /// Whit(Pentecost) Monday 
   /// New Year's Day, January 1st
   /// National Day, March 15th
   /// Labour Day, May 1st
   /// Constitution Day, August 20th
   /// Republic Day, October 23rd
   /// All Saints Day, November 1st
   /// Christmas Eve, December 24th (since 2026)
   /// Christmas, December 25th
   /// 2nd Day of Christmas, December 26th
   /// </remarks>
   public class Hungary : Calendar
   {
      public Hungary() : base(Impl.Singleton) { }

      private class Impl : WesternImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Hungary"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            var em = easterMonday(y);
            if (isWeekend(w)
                // Good Friday (since 2017)
                || (dd == em - 3 && y >= 2017)
                // Easter Monday
                || (dd == em)
                // Whit Monday
                || (dd == em + 49)
                // New Year's Day
                || (d == 1  && m == Month.January)
                // National Day
                || (d == 15  && m == Month.March)
                // Labour Day
                || (d == 1  && m == Month.May)
                // Constitution Day
                || (d == 20  && m == Month.August)
                // Republic Day
                || (d == 23  && m == Month.October)
                // All Saints Day
                || (d == 1  && m == Month.November)
                // Christmas Eve (since 2026)
                || (d == 24 && m == Month.December && y >= 2026)
                // Christmas
                || (d == 25 && m == Month.December)
                // 2nd Day of Christmas
                || (d == 26 && m == Month.December))
               return false;
            return true;
         }
      }
   }
}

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
   /// Danish calendar
   /// </summary>
   /// <remarks>
   /// Holidays:
   /// Saturdays
   /// Sundays
   /// Maundy Thursday
   /// Good Friday
   /// Easter Monday
   /// General Prayer Day, 25 days after Easter Monday (until 2023)
   /// Ascension
   /// Day after Ascension (since 2009)
   /// Whit (Pentecost) Monday
   /// New Year's Day, January 1st
   /// Constitution Day, June 5th
   /// Christmas Eve, December 24th
   /// Christmas, December 25th
   /// Boxing Day, December 26th
   /// New Year's Eve, December 31st
   /// </remarks>
   public class Denmark : Calendar
   {
      public Denmark() : base(Impl.Singleton) { }

      private class Impl : WesternImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "Denmark"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            var em = easterMonday(y);
            if (isWeekend(w)
                // Maundy Thursday
                || (dd == em - 4)
                // Good Friday
                || (dd == em - 3)
                // Easter Monday
                || (dd == em)
                // General Prayer Day
                || (dd == em + 25 && y <= 2023)
                // Ascension
                || (dd == em + 38)
                // Day after Ascension
                || (dd == em + 39 && y >= 2009)
                // Whit Monday
                || (dd == em + 49)
                // New Year's Day
                || (d == 1 && m == Month.January)
                // Constitution Day, June 5th
                || (d == 5 && m == Month.June)
                // Christmas Eve
                || (d == 24 && m == Month.December)
                // Christmas
                || (d == 25 && m == Month.December)
                // Boxing Day
                || (d == 26 && m == Month.December)
                // New Year's Eve
                || (d == 31 && m == Month.December))
               return false;
            return true;
         }
      }
   }
}


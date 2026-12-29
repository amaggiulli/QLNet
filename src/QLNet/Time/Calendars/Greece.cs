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

namespace QLNet
{
   /// <summary>
   /// Greek calendars
   /// </summary>
   /// <remarks>
   /// Public holidays:
   /// Saturdays
   /// Sundays
   /// New Year's Day
   /// Epiphany
   /// Greek Independence Day
   /// Ash Monday / Clean Monday
   /// Good Friday
   /// Orthodox Easter (Sunday)
   /// Orthodox Easter (Monday)
   /// Labour Day
   /// Holy Spirit Day
   /// Assumption Day
   /// Greek National Day
   /// Christmas Day
   /// Boxing Day
   /// Holidays for the Athens stock exchange (from the exchange's trading calendars):
   /// All public holidays plus Catholic Good Friday, Catholic Easter Monday,
   /// Christmas Eve and, in 2027, New Year's Eve
   /// </remarks>
   public class Greece : Calendar
   {
      /// <summary>
      /// Available Greek calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Public holidays calendar.
         /// </summary>
         Public,

         /// <summary>
         /// Athens Stock Exchange calendar.
         /// </summary>
         ASE
      }
      public Greece() : this(Market.ASE) { }

      public Greece(Market m) : base()
      {
         _impl = m switch
         {
            Market.Public => PublicImpl.Singleton,
            Market.ASE => ASEImpl.Impl,
            _ => throw new ArgumentException("Unknown market: " + m)
         };
      }
      private class PublicImpl : OrthodoxImpl
      {
         public static readonly PublicImpl Singleton = new();
         protected PublicImpl() { }
         public override string name() { return "Greece"; }

         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.year();
            var em = easterMonday(y);
            if (isWeekend(w)
                // New Year's Day
                || (d == 1 && m == Month.January)
                // Epiphany
                || (d == 6 && m == Month.January)
                //Greek Independence Day
                || (d == 25 && m == Month.March)
                //Ash Monday / Clean Monday
                || (dd == em - 49)
                //Good Friday
                || (dd == em-3)
                // Orthodox Easter Monday
                || (dd == em)
                // Labour Day
                || (d == 1 && m == Month.May)
                // Holy Spirit Day
                || (dd == em + 49)
                // Assumption Day
                || (d == 15 && m == Month.August)
                // Greek National Day
                || (d == 28 && m == Month.October)
                // Christmas
                || (d == 25 && m == Month.December)
                // 2nd Day of Chritsmas
                || (d == 26 && m == Month.December))
               return false;
            return true;
         }
      }

      private class ASEImpl : WesternImpl
      {
         public static readonly ASEImpl Impl = new();
         private ASEImpl() { }
         public override string name() { return "Greece"; }
         public override bool isBusinessDay(Date date)
         {
            if (!PublicImpl.Singleton.isBusinessDay(date))
               return false;

            int d = date.Day, dd = date.DayOfYear;
            var m = (Month)date.Month;
            var y = date.Year;
            var em = easterMonday(y);
            // Catholic Good Friday
            if ((dd == em - 3)
                // Catholic Easter Monday
                || (dd == em)
                // Christmas Eve
                || (d == 24 && m == Month.December)
                // New Year's Eve 2027, per the exchange's 2027 calendar
                || (d == 31 && m == Month.December && y == 2027))
               return false;
            return true;
         }
      }
   }
}

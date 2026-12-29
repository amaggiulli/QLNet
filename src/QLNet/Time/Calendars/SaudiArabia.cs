/*
 Copyright (C) 2008 Alessandro Duci
 Copyright (C) 2008 Siarhei Novik (snovik@gmail.com)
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
   /// Saudi Arabian calendar
   /// </summary>
   /// <remarks>
   /// Holidays for the Tadawul financial market
   /// (data from https://www.saudiexchange.sa):
   /// Thursdays and Fridays (until 28 June 2013)
   /// Fridays and Saturdays (from 29 June 2013)
   /// National Day of Saudi Arabia, September 23rd
   /// Founding Day of Saudi Arabia, February 22nd (from 2022)
   ///
   /// Other holidays for which no rule is given
   /// (Eid Al-Adha and Eid Al-Fitr windows through 2022 use published
   /// Gregorian dates, with exchange-documented ranges for 2012-2015;
   /// windows from 2023 through 2029 follow the Saudi Exchange holiday
   /// calendar):
   /// Eid Al-Adha
   /// Eid Al-Fitr
   /// </remarks>
   public class SaudiArabia : Calendar
   {
      /// <summary>
      /// Saudi Arabian calendar markets.
      /// </summary>
      public enum Market
      {
         /// <summary>
         /// Tadawul financial market.
         /// </summary>
         Tadawul
      }

      public SaudiArabia() : this(Market.Tadawul) { }

      public SaudiArabia(Market m)
         : base()
      {
         // all calendar instances share the same implementation instance
         switch (m)
         {
            case Market.Tadawul:
               _impl = TadawulImpl.Singleton;
               break;
            default:
               throw new ArgumentException("Unknown market: " + m);
         }
      }

      // Tadawul Eid holiday windows documented below for 2012-2015; other
      // years through 2022 use Eid-1 to Eid+4 around published Gregorian
      // dates.  Windows from 2023 through 2029 follow the Saudi Exchange
      // holiday calendar at https://www.saudiexchange.sa
      //
      // Eid Date    Holiday     Offset    Remarks
      // 2015-09-23    22-27     -1,+4     Eid al-Adha
      // 2015-07-17    18-21     -1,+4     Eid al-Fitr
      // 2014-10-05    03-11     -1,+4     Eid al-Adha
      // 2014-07-28    25-03     -1,+4     Eid al-Fitr
      // 2013-10-15    11-19     -2,+4     Eid al-Adha
      // 2013-08-08    06-12     -2,+4     Eid al-Fitr
      // 2012-10-26    25-03     -1,+5     Eid al-Adha
      // 2012-08-19    16-24     -1,+4     Eid al-Fitr

      private static readonly (Date, Date)[] EidAlAdha =
      {
         (new Date(6, Month.April, 1998), new Date(11, Month.April, 1998)),
         (new Date(26, Month.March, 1999), new Date(31, Month.March, 1999)),
         (new Date(15, Month.March, 2000), new Date(20, Month.March, 2000)),
         (new Date(4, Month.March, 2001), new Date(9, Month.March, 2001)),
         (new Date(22, Month.February, 2002), new Date(27, Month.February, 2002)),
         (new Date(11, Month.February, 2003), new Date(16, Month.February, 2003)),
         (new Date(31, Month.January, 2004), new Date(5, Month.February, 2004)),
         (new Date(20, Month.January, 2005), new Date(25, Month.January, 2005)),
         (new Date(9, Month.January, 2006), new Date(14, Month.January, 2006)),
         (new Date(30, Month.December, 2006), new Date(4, Month.January, 2007)),
         (new Date(19, Month.December, 2007), new Date(24, Month.December, 2007)),
         (new Date(7, Month.December, 2008), new Date(12, Month.December, 2008)),
         (new Date(26, Month.November, 2009), new Date(1, Month.December, 2009)),
         (new Date(15, Month.November, 2010), new Date(20, Month.November, 2010)),
         (new Date(5, Month.November, 2011), new Date(10, Month.November, 2011)),
         (new Date(25, Month.October, 2012), new Date(3, Month.November, 2012)),
         (new Date(11, Month.October, 2013), new Date(19, Month.October, 2013)),
         (new Date(3, Month.October, 2014), new Date(11, Month.October, 2014)),
         (new Date(22, Month.September, 2015), new Date(27, Month.September, 2015)),
         (new Date(10, Month.September, 2016), new Date(15, Month.September, 2016)),
         (new Date(31, Month.August, 2017), new Date(5, Month.September, 2017)),
         (new Date(22, Month.August, 2018), new Date(27, Month.August, 2018)),
         (new Date(11, Month.August, 2019), new Date(16, Month.August, 2019)),
         (new Date(30, Month.July, 2020), new Date(4, Month.August, 2020)),
         (new Date(19, Month.July, 2021), new Date(24, Month.July, 2021)),
         (new Date(9, Month.July, 2022), new Date(14, Month.July, 2022)),
         (new Date(23, Month.June, 2023), new Date(1, Month.July, 2023)),
         (new Date(14, Month.June, 2024), new Date(22, Month.June, 2024)),
         (new Date(5, Month.June, 2025), new Date(10, Month.June, 2025)),
         (new Date(22, Month.May, 2026), new Date(30, Month.May, 2026)),
         (new Date(16, Month.May, 2027), new Date(20, Month.May, 2027)),
         (new Date(3, Month.May, 2028), new Date(9, Month.May, 2028)),
         (new Date(22, Month.April, 2029), new Date(26, Month.April, 2029)),
      };

      private static readonly (Date, Date)[] EidAlFitr =
      {
         (new Date(15, Month.December, 2001), new Date(20, Month.December, 2001)),
         (new Date(4, Month.December, 2002), new Date(9, Month.December, 2002)),
         (new Date(24, Month.November, 2003), new Date(29, Month.November, 2003)),
         (new Date(12, Month.November, 2004), new Date(17, Month.November, 2004)),
         (new Date(2, Month.November, 2005), new Date(7, Month.November, 2005)),
         (new Date(22, Month.October, 2006), new Date(27, Month.October, 2006)),
         (new Date(11, Month.October, 2007), new Date(16, Month.October, 2007)),
         (new Date(29, Month.September, 2008), new Date(4, Month.October, 2008)),
         (new Date(19, Month.September, 2009), new Date(24, Month.September, 2009)),
         (new Date(9, Month.September, 2010), new Date(14, Month.September, 2010)),
         (new Date(29, Month.August, 2011), new Date(3, Month.September, 2011)),
         (new Date(16, Month.August, 2012), new Date(24, Month.August, 2012)),
         (new Date(6, Month.August, 2013), new Date(12, Month.August, 2013)),
         (new Date(25, Month.July, 2014), new Date(3, Month.August, 2014)),
         (new Date(18, Month.July, 2015), new Date(21, Month.July, 2015)),
         (new Date(5, Month.July, 2016), new Date(10, Month.July, 2016)),
         (new Date(24, Month.June, 2017), new Date(29, Month.June, 2017)),
         (new Date(14, Month.June, 2018), new Date(19, Month.June, 2018)),
         (new Date(3, Month.June, 2019), new Date(8, Month.June, 2019)),
         (new Date(23, Month.May, 2020), new Date(28, Month.May, 2020)),
         (new Date(12, Month.May, 2021), new Date(17, Month.May, 2021)),
         (new Date(1, Month.May, 2022), new Date(6, Month.May, 2022)),
         (new Date(17, Month.April, 2023), new Date(25, Month.April, 2023)),
         (new Date(4, Month.April, 2024), new Date(14, Month.April, 2024)),
         (new Date(27, Month.March, 2025), new Date(2, Month.April, 2025)),
         (new Date(17, Month.March, 2026), new Date(23, Month.March, 2026)),
         (new Date(7, Month.March, 2027), new Date(11, Month.March, 2027)),
         (new Date(27, Month.February, 2028), new Date(2, Month.March, 2028)),
         (new Date(12, Month.February, 2029), new Date(18, Month.February, 2029)),
      };

      private sealed class TadawulImpl : CalendarImpl
      {
         public static readonly TadawulImpl Singleton = new();
         private TadawulImpl() { }

         // The Saudi weekend was changed from 29th June 2013
         private static readonly int WeekendChange = new Date(29, Month.June, 2013).serialNumber();

         private static bool isTrueWeekend(Date d)
         {
            var w = d.DayOfWeek;
            return d.serialNumber() < WeekendChange
                   ? w == DayOfWeek.Thursday || w == DayOfWeek.Friday
                   : w == DayOfWeek.Friday || w == DayOfWeek.Saturday;
         }

         private static bool isEidAlAdha(Date d) { return inWindows(EidAlAdha, d); }
         private static bool isEidAlFitr(Date d) { return inWindows(EidAlFitr, d); }

         private static bool inWindows((Date, Date)[] windows, Date d)
         {
            foreach (var (first, last) in windows)
            {
               if (d >= first && d <= last)
                  return true;
            }
            return false;
         }

         public override string name() { return "Tadawul"; }
         public override bool isWeekend(DayOfWeek w)
         {
            return w == DayOfWeek.Friday || w == DayOfWeek.Saturday;
         }

         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            var d = date.Day;
            var m = (Month)date.Month;
            var y = date.Year;

            if (isTrueWeekend(date)
                || isEidAlAdha(date)
                || isEidAlFitr(date)
                // National Day
                || (d == 23 && m == Month.September)
                // Founding Day (from 2022; rolls to the following Sunday when on Fri/Sat)
                || ((d == 22 || ((d == 23 || d == 24) && w == DayOfWeek.Sunday))
                    && m == Month.February && y >= 2022)
                // other one-shot holidays
                || (d == 26 && m == Month.February && y == 2011)
                || (d == 19 && m == Month.March && y == 2011))
               return false;
            return true;
         }
      }
   }
}

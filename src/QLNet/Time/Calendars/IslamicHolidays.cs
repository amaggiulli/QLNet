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
using System.Collections.Generic;

namespace QLNet
{
   /// <summary>
   /// Islamic holidays as determined by the moon-sighting method
   /// </summary>
   /// <remarks>
   /// Dates of Eid al-Fitr and Eid al-Adha, as observed in countries
   /// that follow the moon-sighting method (e.g. North Macedonia and
   /// Uzbekistan). Only dates from 2026 to 2040 are available.
   /// </remarks>
   internal static class IslamicHolidays
   {
      private static readonly HashSet<int> EidAlFitr = new()
      {
            new Date(20, Month.March, 2026).serialNumber(),
            new Date(10, Month.March, 2027).serialNumber(),
            new Date(27, Month.February, 2028).serialNumber(),
            new Date(15, Month.February, 2029).serialNumber(),
            new Date(5, Month.February, 2030).serialNumber(),
            new Date(25, Month.January, 2031).serialNumber(),
            new Date(14, Month.January, 2032).serialNumber(),
            new Date(2, Month.January, 2033).serialNumber(),
            new Date(23, Month.December, 2033).serialNumber(),
            new Date(12, Month.December, 2034).serialNumber(),
            new Date(1, Month.December, 2035).serialNumber(),
            new Date(19, Month.November, 2036).serialNumber(),
            new Date(8, Month.November, 2037).serialNumber(),
            new Date(29, Month.October, 2038).serialNumber(),
            new Date(19, Month.October, 2039).serialNumber(),
            new Date(7, Month.October, 2040).serialNumber(),
      };

      private static readonly HashSet<int> EidAlAdha = new()
      {
            new Date(27, Month.May, 2026).serialNumber(),
            new Date(17, Month.May, 2027).serialNumber(),
            new Date(5, Month.May, 2028).serialNumber(),
            new Date(24, Month.April, 2029).serialNumber(),
            new Date(13, Month.April, 2030).serialNumber(),
            new Date(3, Month.April, 2031).serialNumber(),
            new Date(22, Month.March, 2032).serialNumber(),
            new Date(11, Month.March, 2033).serialNumber(),
            new Date(28, Month.February, 2034).serialNumber(),
            new Date(18, Month.February, 2035).serialNumber(),
            new Date(7, Month.February, 2036).serialNumber(),
            new Date(27, Month.January, 2037).serialNumber(),
            new Date(16, Month.January, 2038).serialNumber(),
            new Date(5, Month.January, 2039).serialNumber(),
            new Date(26, Month.December, 2039).serialNumber(),
            new Date(15, Month.December, 2040).serialNumber(),
      };

      /// <summary>
      /// Whether the given date is Eid al-Fitr.
      /// </summary>
      public static bool isEidAlFitr(Date d) => EidAlFitr.Contains(d.serialNumber());

      /// <summary>
      /// Whether the given date is Eid al-Adha.
      /// </summary>
      public static bool isEidAlAdha(Date d) => EidAlAdha.Contains(d.serialNumber());
   }
}

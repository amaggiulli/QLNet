/*
 Copyright (C) 2008-2024 Andrea Maggiulli (a.maggiulli@gmail.com)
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
using System.Collections.Generic;
using System.Linq;
using Xunit;
using QLNet;

namespace TestSuite
{
   [Collection("QLNet CI Tests")]
   public class T_Calendars
   {
      [Fact]
      public void testModifiedCalendars()
      {
         Calendar c1 = new TARGET();
         Calendar c2 = new UnitedStates(UnitedStates.Market.NYSE);
         Date d1 = new Date(1, Month.May, 2004);      // holiday for both calendars
         Date d2 = new Date(26, Month.April, 2004);   // business day

         QAssert.IsTrue(c1.isHoliday(d1), "wrong assumption---correct the test");
         QAssert.IsTrue(c1.isBusinessDay(d2), "wrong assumption---correct the test");

         QAssert.IsTrue(c2.isHoliday(d1), "wrong assumption---correct the test");
         QAssert.IsTrue(c2.isBusinessDay(d2), "wrong assumption---correct the test");

         // modify the TARGET calendar
         c1.removeHoliday(d1);
         c1.addHoliday(d2);

         // test
         QAssert.IsFalse(c1.isHoliday(d1), d1 + " still a holiday for original TARGET instance");
         QAssert.IsFalse(c1.isBusinessDay(d2), d2 + " still a business day for original TARGET instance");

         // any instance of TARGET should be modified...
         Calendar c3 = new TARGET();
         QAssert.IsFalse(c3.isHoliday(d1), d1 + " still a holiday for generic TARGET instance");
         QAssert.IsFalse(c3.isBusinessDay(d2), d2 + " still a business day for generic TARGET instance");

         // ...but not other calendars
         QAssert.IsFalse(c2.isBusinessDay(d1), d1 + " business day for New York");
         QAssert.IsFalse(c2.isHoliday(d2), d2 + " holiday for New York");

         // restore original holiday set---test the other way around
         c3.addHoliday(d1);
         c3.removeHoliday(d2);

         QAssert.IsFalse(c1.isBusinessDay(d1), d1 + " still a business day");
         QAssert.IsFalse(c1.isHoliday(d2), d2 + " still a holiday");
      }

      [Fact]
      public void testJointCalendars()
      {
         Calendar c1 = new TARGET(),
         c2 = new UnitedKingdom(),
         c3 = new UnitedStates(UnitedStates.Market.NYSE),
         c4 = new Japan();

         Calendar c12h = new JointCalendar(c1, c2, JointCalendar.JointCalendarRule.JoinHolidays),
         c12b = new JointCalendar(c1, c2, JointCalendar.JointCalendarRule.JoinBusinessDays),
         c123h = new JointCalendar(c1, c2, c3, JointCalendar.JointCalendarRule.JoinHolidays),
         c123b = new JointCalendar(c1, c2, c3, JointCalendar.JointCalendarRule.JoinBusinessDays),
         c1234h = new JointCalendar(c1, c2, c3, c4, JointCalendar.JointCalendarRule.JoinHolidays),
         c1234b = new JointCalendar(c1, c2, c3, c4, JointCalendar.JointCalendarRule.JoinBusinessDays);

         // test one year, starting today
         Date firstDate = Date.Today,
              endDate = firstDate + new Period(1, TimeUnit.Years);

         for (Date d = firstDate; d < endDate; d++)
         {

            bool b1 = c1.isBusinessDay(d),
                 b2 = c2.isBusinessDay(d),
                 b3 = c3.isBusinessDay(d),
                 b4 = c4.isBusinessDay(d);

            if ((b1 && b2) != c12h.isBusinessDay(d))
               QAssert.Fail("At date " + d + ":\n"
                            + "    inconsistency between joint calendar "
                            + c12h.name() + " (joining holidays)\n"
                            + "    and its components");

            if ((b1 || b2) != c12b.isBusinessDay(d))
               QAssert.Fail("At date " + d + ":\n"
                            + "    inconsistency between joint calendar "
                            + c12b.name() + " (joining business days)\n"
                            + "    and its components");

            if ((b1 && b2 && b3) != c123h.isBusinessDay(d))
               QAssert.Fail("At date " + d + ":\n"
                            + "    inconsistency between joint calendar "
                            + c123h.name() + " (joining holidays)\n"
                            + "    and its components");

            if ((b1 || b2 || b3) != c123b.isBusinessDay(d))
               QAssert.Fail("At date " + d + ":\n"
                            + "    inconsistency between joint calendar "
                            + c123b.name() + " (joining business days)\n"
                            + "    and its components");

            if ((b1 && b2 && b3 && b4) != c1234h.isBusinessDay(d))
               QAssert.Fail("At date " + d + ":\n"
                            + "    inconsistency between joint calendar "
                            + c1234h.name() + " (joining holidays)\n"
                            + "    and its components");

            if ((b1 || b2 || b3 || b4) != c1234b.isBusinessDay(d))
               QAssert.Fail("At date " + d + ":\n"
                            + "    inconsistency between joint calendar "
                            + c1234b.name() + " (joining business days)\n"
                            + "    and its components");

         }
      }

      [Fact]
      public void testUSSettlement()
      {
         // Testing US settlement holiday list
         List<Date> expectedHol = new List<Date>();

         expectedHol.Add(new Date(1, Month.January, 2004));
         expectedHol.Add(new Date(19, Month.January, 2004));
         expectedHol.Add(new Date(16, Month.February, 2004));
         expectedHol.Add(new Date(31, Month.May, 2004));
         expectedHol.Add(new Date(5, Month.July, 2004));
         expectedHol.Add(new Date(6, Month.September, 2004));
         expectedHol.Add(new Date(11, Month.October, 2004));
         expectedHol.Add(new Date(11, Month.November, 2004));
         expectedHol.Add(new Date(25, Month.November, 2004));
         expectedHol.Add(new Date(24, Month.December, 2004));

         expectedHol.Add(new Date(31, Month.December, 2004));
         expectedHol.Add(new Date(17, Month.January, 2005));
         expectedHol.Add(new Date(21, Month.February, 2005));
         expectedHol.Add(new Date(30, Month.May, 2005));
         expectedHol.Add(new Date(4, Month.July, 2005));
         expectedHol.Add(new Date(5, Month.September, 2005));
         expectedHol.Add(new Date(10, Month.October, 2005));
         expectedHol.Add(new Date(11, Month.November, 2005));
         expectedHol.Add(new Date(24, Month.November, 2005));
         expectedHol.Add(new Date(26, Month.December, 2005));

         Calendar c = new UnitedStates(UnitedStates.Market.Settlement);
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2004),
                                               new Date(31, Month.December, 2005));
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count
                         + " expected holidays, while there are " + hol.Count
                         + " calculated holidays");

         for (int i = 0; i < hol.Count; i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i] + " while calculated holiday is " + hol[i]);
         }

         // before Uniform Monday Holiday Act
         expectedHol = new List<Date>();
         expectedHol.Add(new Date(2, Month.January, 1961));
         expectedHol.Add(new Date(22, Month.February, 1961));
         expectedHol.Add(new Date(30, Month.May, 1961));
         expectedHol.Add(new Date(4, Month.July, 1961));
         expectedHol.Add(new Date(4, Month.September, 1961));
         expectedHol.Add(new Date(10, Month.November, 1961));
         expectedHol.Add(new Date(23, Month.November, 1961));
         expectedHol.Add(new Date(25, Month.December, 1961));

         hol = c.holidayList(new Date(1, Month.January, 1961), new Date(31, Month.December, 1961));

         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count +
                         " expected holidays, while there are " + hol.Count +
                         " calculated holidays");

         for (int i = 0; i < hol.Count; i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i]
                            + " while calculated holiday is " + hol[i]);
         }
      }

      [Fact]
      public void testUSGovernmentBondMarket()
      {

         List<Date> expectedHol = new List<Date>();
         expectedHol.Add(new Date(1, Month.January, 2004));
         expectedHol.Add(new Date(19, Month.January, 2004));
         expectedHol.Add(new Date(16, Month.February, 2004));
         expectedHol.Add(new Date(9, Month.April, 2004));
         expectedHol.Add(new Date(31, Month.May, 2004));
         expectedHol.Add(new Date(11, Month.June, 2004)); // Reagan's funeral
         expectedHol.Add(new Date(5, Month.July, 2004));
         expectedHol.Add(new Date(6, Month.September, 2004));
         expectedHol.Add(new Date(11, Month.October, 2004));
         expectedHol.Add(new Date(11, Month.November, 2004));
         expectedHol.Add(new Date(25, Month.November, 2004));
         expectedHol.Add(new Date(24, Month.December, 2004));

         Calendar c = new UnitedStates(UnitedStates.Market.GovernmentBond);
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2004), new Date(31, Month.December, 2004));

         for (int i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i] + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count +
                         " expected holidays, while there are " + hol.Count +
                         " calculated holidays");
      }

      [Fact]
      public void testUSNewYorkStockExchange()
      {

         List<Date> expectedHol = new List<Date>();
         expectedHol.Add(new Date(1, Month.January, 2004));
         expectedHol.Add(new Date(19, Month.January, 2004));
         expectedHol.Add(new Date(16, Month.February, 2004));
         expectedHol.Add(new Date(9, Month.April, 2004));
         expectedHol.Add(new Date(31, Month.May, 2004));
         expectedHol.Add(new Date(11, Month.June, 2004));
         expectedHol.Add(new Date(5, Month.July, 2004));
         expectedHol.Add(new Date(6, Month.September, 2004));
         expectedHol.Add(new Date(25, Month.November, 2004));
         expectedHol.Add(new Date(24, Month.December, 2004));

         expectedHol.Add(new Date(17, Month.January, 2005));
         expectedHol.Add(new Date(21, Month.February, 2005));
         expectedHol.Add(new Date(25, Month.March, 2005));
         expectedHol.Add(new Date(30, Month.May, 2005));
         expectedHol.Add(new Date(4, Month.July, 2005));
         expectedHol.Add(new Date(5, Month.September, 2005));
         expectedHol.Add(new Date(24, Month.November, 2005));
         expectedHol.Add(new Date(26, Month.December, 2005));

         expectedHol.Add(new Date(2, Month.January, 2006));
         expectedHol.Add(new Date(16, Month.January, 2006));
         expectedHol.Add(new Date(20, Month.February, 2006));
         expectedHol.Add(new Date(14, Month.April, 2006));
         expectedHol.Add(new Date(29, Month.May, 2006));
         expectedHol.Add(new Date(4, Month.July, 2006));
         expectedHol.Add(new Date(4, Month.September, 2006));
         expectedHol.Add(new Date(23, Month.November, 2006));
         expectedHol.Add(new Date(25, Month.December, 2006));

         Calendar c = new UnitedStates(UnitedStates.Market.NYSE);
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2004), new Date(31, Month.December, 2006));

         int i;
         for (i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i] + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count +
                         " expected holidays, while there are " + hol.Count +
                         " calculated holidays");

         List<Date> histClose = new List<Date>();
         histClose.Add(new Date(30, Month.October, 2012));  // Hurricane Sandy
         histClose.Add(new Date(29, Month.October, 2012));  // Hurricane Sandy
         histClose.Add(new Date(11, Month.June, 2004));     // Reagan's funeral
         histClose.Add(new Date(14, Month.September, 2001));// September 11, 2001
         histClose.Add(new Date(13, Month.September, 2001));// September 11, 2001
         histClose.Add(new Date(12, Month.September, 2001));// September 11, 2001
         histClose.Add(new Date(11, Month.September, 2001));// September 11, 2001
         histClose.Add(new Date(27, Month.April, 1994));    // Nixon's funeral.
         histClose.Add(new Date(27, Month.September, 1985)); // Hurricane Gloria
         histClose.Add(new Date(14, Month.July, 1977));     // 1977 Blackout
         histClose.Add(new Date(25, Month.January, 1973));  // Johnson's funeral.
         histClose.Add(new Date(28, Month.December, 1972)); // Truman's funeral
         histClose.Add(new Date(21, Month.July, 1969));     // Lunar exploration nat. day
         histClose.Add(new Date(31, Month.March, 1969));    // Eisenhower's funeral
         histClose.Add(new Date(10, Month.February, 1969)); // heavy snow
         histClose.Add(new Date(5, Month.July, 1968));      // Day after Independence Day
         histClose.Add(new Date(9, Month.April, 1968));         // Mourning for MLK
         histClose.Add(new Date(24, Month.December, 1965));     // Christmas Eve
         histClose.Add(new Date(25, Month.November, 1963));     // Kennedy's funeral
         histClose.Add(new Date(29, Month.May, 1961));          // Day before Decoration Day
         histClose.Add(new Date(26, Month.December, 1958));     // Day after Christmas
         histClose.Add(new Date(24, Month.December, 1956));     // Christmas Eve
         histClose.Add(new Date(24, Month.December, 1954));     // Christmas Eve
         // June 12-Dec. 31, 1968
         // Four day week (closed on Wednesdays) - Paperwork Crisis
         histClose.Add(new Date(12, Month.Jun, 1968));
         histClose.Add(new Date(19, Month.Jun, 1968));
         histClose.Add(new Date(26, Month.Jun, 1968));
         histClose.Add(new Date(3, Month.Jul, 1968));
         histClose.Add(new Date(10, Month.Jul, 1968));
         histClose.Add(new Date(17, Month.Jul, 1968));
         histClose.Add(new Date(20, Month.Nov, 1968));
         histClose.Add(new Date(27, Month.Nov, 1968));
         histClose.Add(new Date(4, Month.Dec, 1968));
         histClose.Add(new Date(11, Month.Dec, 1968));
         histClose.Add(new Date(18, Month.Dec, 1968));
         // Presidential election days
         histClose.Add(new Date(4, Month.Nov, 1980));
         histClose.Add(new Date(2, Month.Nov, 1976));
         histClose.Add(new Date(7, Month.Nov, 1972));
         histClose.Add(new Date(5, Month.Nov, 1968));
         histClose.Add(new Date(3, Month.Nov, 1964));

         for (i = 0; i < histClose.Count; i++)
         {
            if (!c.isHoliday(histClose[i]))
               QAssert.Fail(histClose[i] + " should be holiday (historical close)");
         }

      }

      [Fact]
      public void testSOFR()
      {
         // Testing holidays for SOFR
         var calendar = new UnitedStates(UnitedStates.Market.SOFR);

         // Good Friday
         foreach (var goodFriday in new List<Date>
                  {
                     new Date(14, Month.April, 2017), new Date(30, Month.March, 2018), new Date(19, Month.April, 2019),
                     new Date(10, Month.April, 2020), new Date(2, Month.April, 2021), new Date(15, Month.April, 2022),
                     new Date(7, Month.April, 2023),
                     new Date(29, Month.March, 2024), new Date(18, Month.April, 2025), new Date(3, Month.April, 2026),
                     new Date(26, Month.March, 2027),
                     new Date(14, Month.April, 2028), new Date(30, Month.March, 2029), new Date(19, Month.April, 2030),
                     new Date(11, Month.April, 2031)
                  })
         {
            QAssert.IsTrue(calendar.isHoliday(goodFriday));
            QAssert.IsFalse(calendar.isBusinessDay(goodFriday));
            QAssert.IsFalse(calendar.isEarlyClose(goodFriday));
         }

      }


   [Fact]
      public void testTARGET()
      {
         List<Date> expectedHol = new List<Date>();
         expectedHol.Add(new Date(1, Month.January, 1999));
         expectedHol.Add(new Date(31, Month.December, 1999));

         expectedHol.Add(new Date(21, Month.April, 2000));
         expectedHol.Add(new Date(24, Month.April, 2000));
         expectedHol.Add(new Date(1, Month.May, 2000));
         expectedHol.Add(new Date(25, Month.December, 2000));
         expectedHol.Add(new Date(26, Month.December, 2000));

         expectedHol.Add(new Date(1, Month.January, 2001));
         expectedHol.Add(new Date(13, Month.April, 2001));
         expectedHol.Add(new Date(16, Month.April, 2001));
         expectedHol.Add(new Date(1, Month.May, 2001));
         expectedHol.Add(new Date(25, Month.December, 2001));
         expectedHol.Add(new Date(26, Month.December, 2001));
         expectedHol.Add(new Date(31, Month.December, 2001));

         expectedHol.Add(new Date(1, Month.January, 2002));
         expectedHol.Add(new Date(29, Month.March, 2002));
         expectedHol.Add(new Date(1, Month.April, 2002));
         expectedHol.Add(new Date(1, Month.May, 2002));
         expectedHol.Add(new Date(25, Month.December, 2002));
         expectedHol.Add(new Date(26, Month.December, 2002));

         expectedHol.Add(new Date(1, Month.January, 2003));
         expectedHol.Add(new Date(18, Month.April, 2003));
         expectedHol.Add(new Date(21, Month.April, 2003));
         expectedHol.Add(new Date(1, Month.May, 2003));
         expectedHol.Add(new Date(25, Month.December, 2003));
         expectedHol.Add(new Date(26, Month.December, 2003));

         expectedHol.Add(new Date(1, Month.January, 2004));
         expectedHol.Add(new Date(9, Month.April, 2004));
         expectedHol.Add(new Date(12, Month.April, 2004));

         expectedHol.Add(new Date(25, Month.March, 2005));
         expectedHol.Add(new Date(28, Month.March, 2005));
         expectedHol.Add(new Date(26, Month.December, 2005));

         expectedHol.Add(new Date(14, Month.April, 2006));
         expectedHol.Add(new Date(17, Month.April, 2006));
         expectedHol.Add(new Date(1, Month.May, 2006));
         expectedHol.Add(new Date(25, Month.December, 2006));
         expectedHol.Add(new Date(26, Month.December, 2006));

         Calendar c = new TARGET();
         List<Date> hol = c.holidayList(new Date(1, Month.January, 1999), new Date(31, Month.December, 2006));

         for (int i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i]
                            + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count
                         + " expected holidays, while there are " + hol.Count
                         + " calculated holidays");

      }

      [Fact]
      public void testGermanyFrankfurt()
      {
         List<Date> expectedHol = new List<Date>();

         expectedHol.Add(new Date(1, Month.January, 2003));
         expectedHol.Add(new Date(18, Month.April, 2003));
         expectedHol.Add(new Date(21, Month.April, 2003));
         expectedHol.Add(new Date(1, Month.May, 2003));
         expectedHol.Add(new Date(24, Month.December, 2003));
         expectedHol.Add(new Date(25, Month.December, 2003));
         expectedHol.Add(new Date(26, Month.December, 2003));

         expectedHol.Add(new Date(1, Month.January, 2004));
         expectedHol.Add(new Date(9, Month.April, 2004));
         expectedHol.Add(new Date(12, Month.April, 2004));
         expectedHol.Add(new Date(24, Month.December, 2004));

         Calendar c = new Germany(Germany.Market.FrankfurtStockExchange);
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2003), new Date(31, Month.December, 2004));
         for (int i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i]
                            + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count
                         + " expected holidays, while there are " + hol.Count
                         + " calculated holidays");
      }

      [Fact]
      public void testGermanyEurex()
      {
         List<Date> expectedHol = new List<Date>();

         expectedHol.Add(new Date(1, Month.January, 2003));
         expectedHol.Add(new Date(18, Month.April, 2003));
         expectedHol.Add(new Date(21, Month.April, 2003));
         expectedHol.Add(new Date(1, Month.May, 2003));
         expectedHol.Add(new Date(24, Month.December, 2003));
         expectedHol.Add(new Date(25, Month.December, 2003));
         expectedHol.Add(new Date(26, Month.December, 2003));
         expectedHol.Add(new Date(31, Month.December, 2003));

         expectedHol.Add(new Date(1, Month.January, 2004));
         expectedHol.Add(new Date(9, Month.April, 2004));
         expectedHol.Add(new Date(12, Month.April, 2004));
         expectedHol.Add(new Date(24, Month.December, 2004));
         expectedHol.Add(new Date(31, Month.December, 2004));

         Calendar c = new Germany(Germany.Market.Eurex);
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2003), new Date(31, Month.December, 2004));
         for (int i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i]
                            + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count
                         + " expected holidays, while there are " + hol.Count
                         + " calculated holidays");
      }

      [Fact]
      public void testGermanyXetra()
      {
         List<Date> expectedHol = new List<Date>();

         expectedHol.Add(new Date(1, Month.January, 2003));
         expectedHol.Add(new Date(18, Month.April, 2003));
         expectedHol.Add(new Date(21, Month.April, 2003));
         expectedHol.Add(new Date(1, Month.May, 2003));
         expectedHol.Add(new Date(24, Month.December, 2003));
         expectedHol.Add(new Date(25, Month.December, 2003));
         expectedHol.Add(new Date(26, Month.December, 2003));

         expectedHol.Add(new Date(1, Month.January, 2004));
         expectedHol.Add(new Date(9, Month.April, 2004));
         expectedHol.Add(new Date(12, Month.April, 2004));
         expectedHol.Add(new Date(24, Month.December, 2004));

         Calendar c = new Germany(Germany.Market.Xetra);
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2003), new Date(31, Month.December, 2004));
         for (int i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i] + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count
                         + " expected holidays, while there are " + hol.Count
                         + " calculated holidays");
      }

      [Fact]
      public void testUKSettlement()
      {
         //BOOST_MESSAGE("Testing UK settlement holiday list...");

         List<Date> expectedHol = new List<Date>();

         expectedHol.Add(new Date(1, Month.January, 2004));
         expectedHol.Add(new Date(9, Month.April, 2004));
         expectedHol.Add(new Date(12, Month.April, 2004));
         expectedHol.Add(new Date(3, Month.May, 2004));
         expectedHol.Add(new Date(31, Month.May, 2004));
         expectedHol.Add(new Date(30, Month.August, 2004));
         expectedHol.Add(new Date(27, Month.December, 2004));
         expectedHol.Add(new Date(28, Month.December, 2004));

         expectedHol.Add(new Date(3, Month.January, 2005));
         expectedHol.Add(new Date(25, Month.March, 2005));
         expectedHol.Add(new Date(28, Month.March, 2005));
         expectedHol.Add(new Date(2, Month.May, 2005));
         expectedHol.Add(new Date(30, Month.May, 2005));
         expectedHol.Add(new Date(29, Month.August, 2005));
         expectedHol.Add(new Date(26, Month.December, 2005));
         expectedHol.Add(new Date(27, Month.December, 2005));

         expectedHol.Add(new Date(2, Month.January, 2006));
         expectedHol.Add(new Date(14, Month.April, 2006));
         expectedHol.Add(new Date(17, Month.April, 2006));
         expectedHol.Add(new Date(1, Month.May, 2006));
         expectedHol.Add(new Date(29, Month.May, 2006));
         expectedHol.Add(new Date(28, Month.August, 2006));
         expectedHol.Add(new Date(25, Month.December, 2006));
         expectedHol.Add(new Date(26, Month.December, 2006));

         expectedHol.Add(new Date(1, Month.January, 2007));
         expectedHol.Add(new Date(6, Month.April, 2007));
         expectedHol.Add(new Date(9, Month.April, 2007));
         expectedHol.Add(new Date(7, Month.May, 2007));
         expectedHol.Add(new Date(28, Month.May, 2007));
         expectedHol.Add(new Date(27, Month.August, 2007));
         expectedHol.Add(new Date(25, Month.December, 2007));
         expectedHol.Add(new Date(26, Month.December, 2007));

         Calendar c = new UnitedKingdom(UnitedKingdom.Market.Settlement);
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2004), new Date(31, Month.December, 2007));
         for (int i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i]
                            + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count
                         + " expected holidays, while there are " + hol.Count
                         + " calculated holidays");
      }

      [Fact]
      public void testUKExchange()
      {
         //BOOST_MESSAGE("Testing London Stock Exchange holiday list...");

         List<Date> expectedHol = new List<Date>();

         expectedHol.Add(new Date(1, Month.January, 2004));
         expectedHol.Add(new Date(9, Month.April, 2004));
         expectedHol.Add(new Date(12, Month.April, 2004));
         expectedHol.Add(new Date(3, Month.May, 2004));
         expectedHol.Add(new Date(31, Month.May, 2004));
         expectedHol.Add(new Date(30, Month.August, 2004));
         expectedHol.Add(new Date(27, Month.December, 2004));
         expectedHol.Add(new Date(28, Month.December, 2004));

         expectedHol.Add(new Date(3, Month.January, 2005));
         expectedHol.Add(new Date(25, Month.March, 2005));
         expectedHol.Add(new Date(28, Month.March, 2005));
         expectedHol.Add(new Date(2, Month.May, 2005));
         expectedHol.Add(new Date(30, Month.May, 2005));
         expectedHol.Add(new Date(29, Month.August, 2005));
         expectedHol.Add(new Date(26, Month.December, 2005));
         expectedHol.Add(new Date(27, Month.December, 2005));

         expectedHol.Add(new Date(2, Month.January, 2006));
         expectedHol.Add(new Date(14, Month.April, 2006));
         expectedHol.Add(new Date(17, Month.April, 2006));
         expectedHol.Add(new Date(1, Month.May, 2006));
         expectedHol.Add(new Date(29, Month.May, 2006));
         expectedHol.Add(new Date(28, Month.August, 2006));
         expectedHol.Add(new Date(25, Month.December, 2006));
         expectedHol.Add(new Date(26, Month.December, 2006));

         expectedHol.Add(new Date(1, Month.January, 2007));
         expectedHol.Add(new Date(6, Month.April, 2007));
         expectedHol.Add(new Date(9, Month.April, 2007));
         expectedHol.Add(new Date(7, Month.May, 2007));
         expectedHol.Add(new Date(28, Month.May, 2007));
         expectedHol.Add(new Date(27, Month.August, 2007));
         expectedHol.Add(new Date(25, Month.December, 2007));
         expectedHol.Add(new Date(26, Month.December, 2007));

         Calendar c = new UnitedKingdom(UnitedKingdom.Market.Exchange);
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2004), new Date(31, Month.December, 2007));
         for (int i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i]
                            + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count
                         + " expected holidays, while there are " + hol.Count
                         + " calculated holidays");
      }

      [Fact]
      public void testUKMetals()
      {
         //BOOST_MESSAGE("Testing London Metals Exchange holiday list...");

         List<Date> expectedHol = new List<Date>();

         expectedHol.Add(new Date(1, Month.January, 2004));
         expectedHol.Add(new Date(9, Month.April, 2004));
         expectedHol.Add(new Date(12, Month.April, 2004));
         expectedHol.Add(new Date(3, Month.May, 2004));
         expectedHol.Add(new Date(31, Month.May, 2004));
         expectedHol.Add(new Date(30, Month.August, 2004));
         expectedHol.Add(new Date(27, Month.December, 2004));
         expectedHol.Add(new Date(28, Month.December, 2004));

         expectedHol.Add(new Date(3, Month.January, 2005));
         expectedHol.Add(new Date(25, Month.March, 2005));
         expectedHol.Add(new Date(28, Month.March, 2005));
         expectedHol.Add(new Date(2, Month.May, 2005));
         expectedHol.Add(new Date(30, Month.May, 2005));
         expectedHol.Add(new Date(29, Month.August, 2005));
         expectedHol.Add(new Date(26, Month.December, 2005));
         expectedHol.Add(new Date(27, Month.December, 2005));

         expectedHol.Add(new Date(2, Month.January, 2006));
         expectedHol.Add(new Date(14, Month.April, 2006));
         expectedHol.Add(new Date(17, Month.April, 2006));
         expectedHol.Add(new Date(1, Month.May, 2006));
         expectedHol.Add(new Date(29, Month.May, 2006));
         expectedHol.Add(new Date(28, Month.August, 2006));
         expectedHol.Add(new Date(25, Month.December, 2006));
         expectedHol.Add(new Date(26, Month.December, 2006));

         expectedHol.Add(new Date(1, Month.January, 2007));
         expectedHol.Add(new Date(6, Month.April, 2007));
         expectedHol.Add(new Date(9, Month.April, 2007));
         expectedHol.Add(new Date(7, Month.May, 2007));
         expectedHol.Add(new Date(28, Month.May, 2007));
         expectedHol.Add(new Date(27, Month.August, 2007));
         expectedHol.Add(new Date(25, Month.December, 2007));
         expectedHol.Add(new Date(26, Month.December, 2007));

         Calendar c = new UnitedKingdom(UnitedKingdom.Market.Metals);
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2004), new Date(31, Month.December, 2007));
         for (int i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i]
                            + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count
                         + " expected holidays, while there are " + hol.Count
                         + " calculated holidays");
      }

      [Fact]
      public void testItalyExchange()
      {
         //BOOST_MESSAGE("Testing Milan Stock Exchange holiday list...");

         List<Date> expectedHol = new List<Date>();

         expectedHol.Add(new Date(1, Month.January, 2002));
         expectedHol.Add(new Date(29, Month.March, 2002));
         expectedHol.Add(new Date(1, Month.April, 2002));
         expectedHol.Add(new Date(1, Month.May, 2002));
         expectedHol.Add(new Date(15, Month.August, 2002));
         expectedHol.Add(new Date(24, Month.December, 2002));
         expectedHol.Add(new Date(25, Month.December, 2002));
         expectedHol.Add(new Date(26, Month.December, 2002));
         expectedHol.Add(new Date(31, Month.December, 2002));

         expectedHol.Add(new Date(1, Month.January, 2003));
         expectedHol.Add(new Date(18, Month.April, 2003));
         expectedHol.Add(new Date(21, Month.April, 2003));
         expectedHol.Add(new Date(1, Month.May, 2003));
         expectedHol.Add(new Date(15, Month.August, 2003));
         expectedHol.Add(new Date(24, Month.December, 2003));
         expectedHol.Add(new Date(25, Month.December, 2003));
         expectedHol.Add(new Date(26, Month.December, 2003));
         expectedHol.Add(new Date(31, Month.December, 2003));

         expectedHol.Add(new Date(1, Month.January, 2004));
         expectedHol.Add(new Date(9, Month.April, 2004));
         expectedHol.Add(new Date(12, Month.April, 2004));
         expectedHol.Add(new Date(24, Month.December, 2004));
         expectedHol.Add(new Date(31, Month.December, 2004));

         Calendar c = new Italy(Italy.Market.Exchange);
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2002), new Date(31, Month.December, 2004));
         for (int i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i]
                            + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count
                         + " expected holidays, while there are " + hol.Count
                         + " calculated holidays");
      }

      [Fact]
      public void testBrazil()
      {
         //BOOST_MESSAGE("Testing Brazil holiday list...");

         List<Date> expectedHol = new List<Date>();

         //expectedHol.Add(new Date(1,January,2005)); // Saturday
         expectedHol.Add(new Date(7, Month.February, 2005));
         expectedHol.Add(new Date(8, Month.February, 2005));
         expectedHol.Add(new Date(25, Month.March, 2005));
         expectedHol.Add(new Date(21, Month.April, 2005));
         //expectedHol.Add(new Date(1,May,2005)); // Sunday
         expectedHol.Add(new Date(26, Month.May, 2005));
         expectedHol.Add(new Date(7, Month.September, 2005));
         expectedHol.Add(new Date(12, Month.October, 2005));
         expectedHol.Add(new Date(2, Month.November, 2005));
         expectedHol.Add(new Date(15, Month.November, 2005));
         //expectedHol.Add(new Date(25,December,2005)); // Sunday

         //expectedHol.Add(new Date(1,January,2006)); // Sunday
         expectedHol.Add(new Date(27, Month.February, 2006));
         expectedHol.Add(new Date(28, Month.February, 2006));
         expectedHol.Add(new Date(14, Month.April, 2006));
         expectedHol.Add(new Date(21, Month.April, 2006));
         expectedHol.Add(new Date(1, Month.May, 2006));
         expectedHol.Add(new Date(15, Month.June, 2006));
         expectedHol.Add(new Date(7, Month.September, 2006));
         expectedHol.Add(new Date(12, Month.October, 2006));
         expectedHol.Add(new Date(2, Month.November, 2006));
         expectedHol.Add(new Date(15, Month.November, 2006));
         expectedHol.Add(new Date(25, Month.December, 2006));

         Calendar c = new Brazil();
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2005), new Date(31, Month.December, 2006));
         for (int i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i]
                            + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count
                         + " expected holidays, while there are " + hol.Count
                         + " calculated holidays");
      }

      [Fact]
      public void testAustriaSettlement()
      {
         // Testing Austrian settlement holiday list
         var expectedHol = new List<Date>
         {
            new Date(1, Month.January, 2025),
            new Date(6, Month.January, 2025),
            new Date(21, Month.April, 2025),
            new Date(1, Month.May, 2025),
            new Date(29, Month.May, 2025),
            new Date(9, Month.June, 2025),
            new Date(19, Month.June, 2025),
            new Date(15, Month.August, 2025),
            new Date(8, Month.December, 2025),
            new Date(25, Month.December, 2025),
            new Date(26, Month.December, 2025),

            new Date(1, Month.January, 2027),
            new Date(6, Month.January, 2027),
            new Date(29, Month.March, 2027),
            new Date(6, Month.May, 2027),
            new Date(17, Month.May, 2027),
            new Date(27, Month.May, 2027),
            new Date(26, Month.October, 2027),
            new Date(1, Month.November, 2027),
            new Date(8, Month.December, 2027)
         };

         Calendar c = new Austria(Austria.Market.Settlement);
         var hol = c.holidayList(new Date(1, Month.January, 2025), new Date(31, Month.December, 2025));
         hol.AddRange(c.holidayList(new Date(1, Month.January, 2027), new Date(31, Month.December, 2027)));

         Assert.Equal(expectedHol, hol);
      }

      [Fact]
      public void testFranceSettlement()
      {
         // Testing French settlement holiday list
         // Ascension and Whit Monday move with Easter (Easter Monday + 38 and + 49 days)
         var expectedHol = new List<Date>
         {
            new Date(1, Month.January, 2018),
            new Date(2, Month.April, 2018),
            new Date(1, Month.May, 2018),
            new Date(8, Month.May, 2018),
            new Date(10, Month.May, 2018),
            new Date(21, Month.May, 2018),
            new Date(15, Month.August, 2018),
            new Date(1, Month.November, 2018),
            new Date(25, Month.December, 2018),

            new Date(1, Month.January, 2024),
            new Date(1, Month.April, 2024),
            new Date(1, Month.May, 2024),
            new Date(8, Month.May, 2024),
            new Date(9, Month.May, 2024),
            new Date(20, Month.May, 2024),
            new Date(15, Month.August, 2024),
            new Date(1, Month.November, 2024),
            new Date(11, Month.November, 2024),
            new Date(25, Month.December, 2024),

            new Date(1, Month.January, 2025),
            new Date(21, Month.April, 2025),
            new Date(1, Month.May, 2025),
            new Date(8, Month.May, 2025),
            new Date(29, Month.May, 2025),
            new Date(9, Month.June, 2025),
            new Date(14, Month.July, 2025),
            new Date(15, Month.August, 2025),
            new Date(11, Month.November, 2025),
            new Date(25, Month.December, 2025),

            new Date(1, Month.January, 2027),
            new Date(29, Month.March, 2027),
            new Date(6, Month.May, 2027),
            new Date(17, Month.May, 2027),
            new Date(14, Month.July, 2027),
            new Date(1, Month.November, 2027),
            new Date(11, Month.November, 2027)
         };

         Calendar c = new France(France.Market.Settlement);
         var hol = new List<Date>();
         foreach (var year in new[] { 2018, 2024, 2025, 2027 })
            hol.AddRange(c.holidayList(new Date(1, Month.January, year), new Date(31, Month.December, year)));

         Assert.Equal(expectedHol, hol);
      }

      [Fact]
      public void testIndonesia2014()
      {
         // Testing Indonesian exchange holidays for 2014
         Calendar c = new Indonesia(Indonesia.Market.IDX);

         var holidays = new List<Date>
         {
            new Date(14, Month.January, 2014),
            new Date(31, Month.January, 2014),
            new Date(31, Month.March, 2014),
            new Date(15, Month.May, 2014),
            new Date(27, Month.May, 2014),
            new Date(29, Month.May, 2014),
            new Date(28, Month.July, 2014),
            new Date(29, Month.July, 2014),
            new Date(30, Month.July, 2014),
            new Date(31, Month.July, 2014),
            new Date(1, Month.August, 2014),
            new Date(26, Month.December, 2014),
            new Date(31, Month.December, 2014)
         };
         foreach (var d in holidays)
            Assert.True(c.isHoliday(d), d + " should be a holiday");

         // Hong Kong holidays that were listed for Indonesia by mistake
         var businessDays = new List<Date>
         {
            new Date(3, Month.February, 2014),
            new Date(6, Month.May, 2014),
            new Date(2, Month.June, 2014),
            new Date(9, Month.September, 2014),
            new Date(2, Month.October, 2014)
         };
         foreach (var d in businessDays)
            Assert.True(c.isBusinessDay(d), d + " should be a business day");
      }

      [Fact]
      public void testDenmark()
      {
         // Testing Denmark holiday list
         var expectedHol = new List<Date>();
         expectedHol.Add(new Date(1, Month.January, 2020));
         expectedHol.Add(new Date(9, Month.April, 2020));
         expectedHol.Add(new Date(10, Month.April, 2020));
         expectedHol.Add(new Date(13, Month.April, 2020));
         expectedHol.Add(new Date(8, Month.May, 2020));
         expectedHol.Add(new Date(21, Month.May, 2020));
         expectedHol.Add(new Date(22, Month.May, 2020));
         expectedHol.Add(new Date(1, Month.June, 2020));
         expectedHol.Add(new Date(5, Month.June, 2020));
         expectedHol.Add(new Date(24, Month.December, 2020));
         expectedHol.Add(new Date(25, Month.December, 2020));
         // Saturday: expectedHol.emplace_back(26, December, 2020);
         expectedHol.Add(new Date(31, Month.December, 2020));
         expectedHol.Add(new Date(1, Month.January, 2021));
         expectedHol.Add(new Date(1, Month.April, 2021));
         expectedHol.Add(new Date(2, Month.April, 2021));
         expectedHol.Add(new Date(5, Month.April, 2021));
         expectedHol.Add(new Date(30, Month.April, 2021));
         expectedHol.Add(new Date(13, Month.May, 2021));
         expectedHol.Add(new Date(14, Month.May, 2021));
         expectedHol.Add(new Date(24, Month.May, 2021));
         // Saturday: expectedHol.emplace_back(5, June, 2021);
         expectedHol.Add(new Date(24, Month.December, 2021));
         // Saturday: expectedHol.emplace_back(25, December, 2021);
         // Sunday: expectedHol.emplace_back(26, December, 2021);
         expectedHol.Add(new Date(31, Month.December, 2021));
         // Saturday: expectedHol.emplace_back(1, January, 2022);
         expectedHol.Add(new Date(14, Month.April, 2022));
         expectedHol.Add(new Date(15, Month.April, 2022));
         expectedHol.Add(new Date(18, Month.April, 2022));
         expectedHol.Add(new Date(13, Month.May, 2022));
         expectedHol.Add(new Date(26, Month.May, 2022));
         expectedHol.Add(new Date(27, Month.May, 2022));
         // Sunday: expectedHol.emplace_back(5, June, 2022);
         expectedHol.Add(new Date(6, Month.June, 2022));
         // Saturday: expectedHol.emplace_back(24, December, 2022);
         // Sunday: expectedHol.emplace_back(25, December, 2022);
         expectedHol.Add(new Date(26, Month.December, 2022));
         // Saturday: expectedHol.emplace_back(31, December, 2022);

         Calendar c = new Denmark();
         var hol = c.holidayList(new Date(1, Month.January, 2020), new Date(31, Month.December, 2022));

         for (var i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
           if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i] + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count + " expected holidays, while there are "
               + hol.Count + " calculated holidays");
      }

      [Fact]
      public void testSouthKoreanSettlement()
      {
         //("Testing South-Korean settlement holiday list...");

         List<Date> expectedHol = new List<Date>();
         expectedHol.Add(new Date(1, Month.January, 2004));
         expectedHol.Add(new Date(21, Month.January, 2004));
         expectedHol.Add(new Date(22, Month.January, 2004));
         expectedHol.Add(new Date(23, Month.January, 2004));
         expectedHol.Add(new Date(1, Month.March, 2004));
         expectedHol.Add(new Date(5, Month.April, 2004));
         expectedHol.Add(new Date(15, Month.April, 2004)); // election day
         expectedHol.Add(new Date(5, Month.May, 2004));
         expectedHol.Add(new Date(26, Month.May, 2004));
         expectedHol.Add(new Date(27, Month.September, 2004));
         expectedHol.Add(new Date(28, Month.September, 2004));
         expectedHol.Add(new Date(29, Month.September, 2004));
         expectedHol.Add(new Date(8, Month.February, 2005));
         expectedHol.Add(new Date(9, Month.February, 2005));
         expectedHol.Add(new Date(10, Month.February, 2005));
         expectedHol.Add(new Date(1, Month.March, 2005));
         expectedHol.Add(new Date(5, Month.April, 2005));
         expectedHol.Add(new Date(5, Month.May, 2005));
         expectedHol.Add(new Date(6, Month.June, 2005));
         expectedHol.Add(new Date(15, Month.August, 2005));
         expectedHol.Add(new Date(19, Month.September, 2005));
         expectedHol.Add(new Date(3, Month.October, 2005));
         expectedHol.Add(new Date(30, Month.January, 2006));
         expectedHol.Add(new Date(1, Month.March, 2006));
         expectedHol.Add(new Date(1, Month.May, 2006));
         expectedHol.Add(new Date(5, Month.May, 2006));
         expectedHol.Add(new Date(31, Month.May, 2006)); // election
         expectedHol.Add(new Date(6, Month.June, 2006));
         expectedHol.Add(new Date(17, Month.July, 2006));
         expectedHol.Add(new Date(15, Month.August, 2006));
         expectedHol.Add(new Date(3, Month.October, 2006));
         expectedHol.Add(new Date(5, Month.October, 2006));
         expectedHol.Add(new Date(6, Month.October, 2006));
         expectedHol.Add(new Date(25, Month.December, 2006));
         expectedHol.Add(new Date(1, Month.January, 2007));
         expectedHol.Add(new Date(19, Month.February, 2007));
         expectedHol.Add(new Date(1, Month.March, 2007));
         expectedHol.Add(new Date(1, Month.May, 2007));
         expectedHol.Add(new Date(24, Month.May, 2007));
         expectedHol.Add(new Date(6, Month.June, 2007));
         expectedHol.Add(new Date(17, Month.July, 2007));
         expectedHol.Add(new Date(15, Month.August, 2007));
         expectedHol.Add(new Date(24, Month.September, 2007));
         expectedHol.Add(new Date(25, Month.September, 2007));
         expectedHol.Add(new Date(26, Month.September, 2007));
         expectedHol.Add(new Date(3, Month.October, 2007));
         expectedHol.Add(new Date(19, Month.December, 2007)); // election
         expectedHol.Add(new Date(25, Month.December, 2007));
         expectedHol.Add(new Date(1, Month.January, 2008));
         expectedHol.Add(new Date(6, Month.February, 2008));
         expectedHol.Add(new Date(7, Month.February, 2008));
         expectedHol.Add(new Date(8, Month.February, 2008));
         expectedHol.Add(new Date(9, Month.April, 2008));
         expectedHol.Add(new Date(1, Month.May, 2008));
         expectedHol.Add(new Date(5, Month.May, 2008));
         expectedHol.Add(new Date(12, Month.May, 2008));
         expectedHol.Add(new Date(6, Month.June, 2008));
         expectedHol.Add(new Date(15, Month.August, 2008));
         expectedHol.Add(new Date(15, Month.September, 2008));
         expectedHol.Add(new Date(3, Month.October, 2008));
         expectedHol.Add(new Date(25, Month.December, 2008));
         expectedHol.Add(new Date(1, Month.January, 2009));
         expectedHol.Add(new Date(26, Month.January, 2009));
         expectedHol.Add(new Date(27, Month.January, 2009));
         expectedHol.Add(new Date(1, Month.May, 2009));
         expectedHol.Add(new Date(5, Month.May, 2009));
         expectedHol.Add(new Date(2, Month.October, 2009));
         expectedHol.Add(new Date(25, Month.December, 2009));
         expectedHol.Add(new Date(1, Month.January, 2010));
         expectedHol.Add(new Date(15, Month.February, 2010));
         expectedHol.Add(new Date(1, Month.March, 2010));
         expectedHol.Add(new Date(5, Month.May, 2010));
         expectedHol.Add(new Date(21, Month.May, 2010));
         expectedHol.Add(new Date(2, Month.June, 2010));
         expectedHol.Add(new Date(21, Month.September, 2010));
         expectedHol.Add(new Date(22, Month.September, 2010));
         expectedHol.Add(new Date(23, Month.September, 2010));
         expectedHol.Add(new Date(2, Month.February, 2011));
         expectedHol.Add(new Date(3, Month.February, 2011));
         expectedHol.Add(new Date(4, Month.February, 2011));
         expectedHol.Add(new Date(1, Month.March, 2011));
         expectedHol.Add(new Date(5, Month.May, 2011));
         expectedHol.Add(new Date(10, Month.May, 2011));
         expectedHol.Add(new Date(6, Month.June, 2011));
         expectedHol.Add(new Date(15, Month.August, 2011));
         expectedHol.Add(new Date(12, Month.September, 2011));
         expectedHol.Add(new Date(13, Month.September, 2011));
         expectedHol.Add(new Date(3, Month.October, 2011));
         expectedHol.Add(new Date(23, Month.January, 2012));
         expectedHol.Add(new Date(24, Month.January, 2012));
         expectedHol.Add(new Date(1, Month.March, 2012));
         expectedHol.Add(new Date(11, Month.April, 2012));
         expectedHol.Add(new Date(1, Month.May, 2012));
         expectedHol.Add(new Date(28, Month.May, 2012));
         expectedHol.Add(new Date(6, Month.June, 2012));
         expectedHol.Add(new Date(15, Month.August, 2012));
         expectedHol.Add(new Date(1, Month.October, 2012));
         expectedHol.Add(new Date(3, Month.October, 2012));
         expectedHol.Add(new Date(19, Month.December, 2012));
         expectedHol.Add(new Date(25, Month.December, 2012));
         expectedHol.Add(new Date(1, Month.January, 2013));
         expectedHol.Add(new Date(11, Month.February, 2013));
         expectedHol.Add(new Date(1, Month.March, 2013));
         expectedHol.Add(new Date(1, Month.May, 2013));
         expectedHol.Add(new Date(17, Month.May, 2013));
         expectedHol.Add(new Date(6, Month.June, 2013));
         expectedHol.Add(new Date(15, Month.August, 2013));
         expectedHol.Add(new Date(18, Month.September, 2013));
         expectedHol.Add(new Date(19, Month.September, 2013));
         expectedHol.Add(new Date(20, Month.September, 2013));
         expectedHol.Add(new Date(3, Month.October, 2013));
         expectedHol.Add(new Date(9, Month.October, 2013));
         expectedHol.Add(new Date(25, Month.December, 2013));
         expectedHol.Add(new Date(1, Month.January, 2014));
         expectedHol.Add(new Date(30, Month.January, 2014));
         expectedHol.Add(new Date(31, Month.January, 2014));
         expectedHol.Add(new Date(1, Month.May, 2014));
         expectedHol.Add(new Date(5, Month.May, 2014));
         expectedHol.Add(new Date(6, Month.May, 2014));
         expectedHol.Add(new Date(4, Month.June, 2014));
         expectedHol.Add(new Date(6, Month.June, 2014));
         expectedHol.Add(new Date(15, Month.August, 2014));
         expectedHol.Add(new Date(8, Month.September, 2014));
         expectedHol.Add(new Date(9, Month.September, 2014));
         expectedHol.Add(new Date(10, Month.September, 2014));
         expectedHol.Add(new Date(3, Month.October, 2014));
         expectedHol.Add(new Date(9, Month.October, 2014));
         expectedHol.Add(new Date(25, Month.December, 2014));
         expectedHol.Add(new Date(1, Month.January, 2015));
         expectedHol.Add(new Date(18, Month.February, 2015));
         expectedHol.Add(new Date(19, Month.February, 2015));
         expectedHol.Add(new Date(20, Month.February, 2015));
         expectedHol.Add(new Date(1, Month.May, 2015));
         expectedHol.Add(new Date(5, Month.May, 2015));
         expectedHol.Add(new Date(25, Month.May, 2015));
         expectedHol.Add(new Date(14, Month.August, 2015));
         expectedHol.Add(new Date(28, Month.September, 2015));
         expectedHol.Add(new Date(29, Month.September, 2015));
         expectedHol.Add(new Date(9, Month.October, 2015));
         expectedHol.Add(new Date(25, Month.December, 2015));
         expectedHol.Add(new Date(1, Month.January, 2016));
         expectedHol.Add(new Date(8, Month.February, 2016));
         expectedHol.Add(new Date(9, Month.February, 2016));
         expectedHol.Add(new Date(10, Month.February, 2016));
         expectedHol.Add(new Date(1, Month.March, 2016));
         expectedHol.Add(new Date(13, Month.April, 2016));
         expectedHol.Add(new Date(5, Month.May, 2016));
         expectedHol.Add(new Date(6, Month.May, 2016));
         expectedHol.Add(new Date(6, Month.June, 2016));
         expectedHol.Add(new Date(15, Month.August, 2016));
         expectedHol.Add(new Date(14, Month.September, 2016));
         expectedHol.Add(new Date(15, Month.September, 2016));
         expectedHol.Add(new Date(16, Month.September, 2016));
         expectedHol.Add(new Date(3, Month.October, 2016));
         expectedHol.Add(new Date(27, Month.January, 2017));
         expectedHol.Add(new Date(30, Month.January, 2017));
         expectedHol.Add(new Date(1, Month.March, 2017));
         expectedHol.Add(new Date(1, Month.May, 2017));
         expectedHol.Add(new Date(3, Month.May, 2017));
         expectedHol.Add(new Date(5, Month.May, 2017));
         expectedHol.Add(new Date(9, Month.May, 2017));
         expectedHol.Add(new Date(6, Month.June, 2017));
         expectedHol.Add(new Date(15, Month.August, 2017));
         expectedHol.Add(new Date(2, Month.October, 2017));
         expectedHol.Add(new Date(3, Month.October, 2017));
         expectedHol.Add(new Date(4, Month.October, 2017));
         expectedHol.Add(new Date(5, Month.October, 2017));
         expectedHol.Add(new Date(6, Month.October, 2017));
         expectedHol.Add(new Date(9, Month.October, 2017));
         expectedHol.Add(new Date(25, Month.December, 2017));
         expectedHol.Add(new Date(1, Month.January, 2018));
         expectedHol.Add(new Date(15, Month.February, 2018));
         expectedHol.Add(new Date(16, Month.February, 2018));
         expectedHol.Add(new Date(1, Month.March, 2018));
         expectedHol.Add(new Date(1, Month.May, 2018));
         expectedHol.Add(new Date(7, Month.May, 2018));
         expectedHol.Add(new Date(22, Month.May, 2018));
         expectedHol.Add(new Date(6, Month.June, 2018));
         expectedHol.Add(new Date(13, Month.June, 2018));
         expectedHol.Add(new Date(15, Month.August, 2018));
         expectedHol.Add(new Date(24, Month.September, 2018));
         expectedHol.Add(new Date(25, Month.September, 2018));
         expectedHol.Add(new Date(26, Month.September, 2018));
         expectedHol.Add(new Date(3, Month.October, 2018));
         expectedHol.Add(new Date(9, Month.October, 2018));
         expectedHol.Add(new Date(25, Month.December, 2018));
         expectedHol.Add(new Date(1, Month.January, 2019));
         expectedHol.Add(new Date(4, Month.February, 2019));
         expectedHol.Add(new Date(5, Month.February, 2019));
         expectedHol.Add(new Date(6, Month.February, 2019));
         expectedHol.Add(new Date(1, Month.March, 2019));
         expectedHol.Add(new Date(1, Month.May, 2019));
         expectedHol.Add(new Date(6, Month.May, 2019));
         expectedHol.Add(new Date(6, Month.June, 2019));
         expectedHol.Add(new Date(15, Month.August, 2019));
         expectedHol.Add(new Date(12, Month.September, 2019));
         expectedHol.Add(new Date(13, Month.September, 2019));
         expectedHol.Add(new Date(3, Month.October, 2019));
         expectedHol.Add(new Date(9, Month.October, 2019));
         expectedHol.Add(new Date(25, Month.December, 2019));
         expectedHol.Add(new Date(1, Month.January, 2020));
         expectedHol.Add(new Date(24, Month.January, 2020));
         expectedHol.Add(new Date(27, Month.January, 2020));
         expectedHol.Add(new Date(15, Month.April, 2020));
         expectedHol.Add(new Date(30, Month.April, 2020));
         expectedHol.Add(new Date(1, Month.May, 2020));
         expectedHol.Add(new Date(5, Month.May, 2020));
         expectedHol.Add(new Date(17, Month.August, 2020));
         expectedHol.Add(new Date(30, Month.September, 2020));
         expectedHol.Add(new Date(1, Month.October, 2020));
         expectedHol.Add(new Date(2, Month.October, 2020));
         expectedHol.Add(new Date(9, Month.October, 2020));
         expectedHol.Add(new Date(25, Month.December, 2020));
         expectedHol.Add(new Date(1, Month.January, 2021));
         expectedHol.Add(new Date(11, Month.February, 2021));
         expectedHol.Add(new Date(12, Month.February, 2021));
         expectedHol.Add(new Date(1, Month.March, 2021));
         expectedHol.Add(new Date(5, Month.May, 2021));
         expectedHol.Add(new Date(19, Month.May, 2021));
         expectedHol.Add(new Date(16, Month.August, 2021));
         expectedHol.Add(new Date(20, Month.September, 2021));
         expectedHol.Add(new Date(21, Month.September, 2021));
         expectedHol.Add(new Date(22, Month.September, 2021));
         expectedHol.Add(new Date(4, Month.October, 2021));
         expectedHol.Add(new Date(11, Month.October, 2021));
         expectedHol.Add(new Date(31, Month.January, 2022));
         expectedHol.Add(new Date(1, Month.February, 2022));
         expectedHol.Add(new Date(2, Month.February, 2022));
         expectedHol.Add(new Date(1, Month.March, 2022));
         expectedHol.Add(new Date(9, Month.March, 2022));
         expectedHol.Add(new Date(5, Month.May, 2022));
         expectedHol.Add(new Date(1, Month.June, 2022));
         expectedHol.Add(new Date(6, Month.June, 2022));
         expectedHol.Add(new Date(15, Month.August, 2022));
         expectedHol.Add(new Date(9, Month.September, 2022));
         expectedHol.Add(new Date(12, Month.September, 2022));
         expectedHol.Add(new Date(3, Month.October, 2022));
         expectedHol.Add(new Date(10, Month.October, 2022));
         expectedHol.Add(new Date(23, Month.January, 2023));
         expectedHol.Add(new Date(24, Month.January, 2023));
         expectedHol.Add(new Date(1, Month.March, 2023));
         expectedHol.Add(new Date(1, Month.May, 2023));
         expectedHol.Add(new Date(5, Month.May, 2023));
         expectedHol.Add(new Date(29, Month.May, 2023));
         expectedHol.Add(new Date(6, Month.June, 2023));
         expectedHol.Add(new Date(15, Month.August, 2023));
         expectedHol.Add(new Date(28, Month.September, 2023));
         expectedHol.Add(new Date(29, Month.September, 2023));
         expectedHol.Add(new Date(2, Month.October, 2023));
         expectedHol.Add(new Date(3, Month.October, 2023));
         expectedHol.Add(new Date(9, Month.October, 2023));
         expectedHol.Add(new Date(25, Month.December, 2023));
         expectedHol.Add(new Date(1, Month.January, 2024));
         expectedHol.Add(new Date(9, Month.February, 2024));
         expectedHol.Add(new Date(12, Month.February, 2024));
         expectedHol.Add(new Date(1, Month.March, 2024));
         expectedHol.Add(new Date(10, Month.April, 2024));
         expectedHol.Add(new Date(1, Month.May, 2024));
         expectedHol.Add(new Date(6, Month.May, 2024));
         expectedHol.Add(new Date(15, Month.May, 2024));
         expectedHol.Add(new Date(6, Month.June, 2024));
         expectedHol.Add(new Date(15, Month.August, 2024));
         expectedHol.Add(new Date(16, Month.September, 2024));
         expectedHol.Add(new Date(17, Month.September, 2024));
         expectedHol.Add(new Date(18, Month.September, 2024));
         expectedHol.Add(new Date(1, Month.October, 2024));
         expectedHol.Add(new Date(3, Month.October, 2024));
         expectedHol.Add(new Date(9, Month.October, 2024));
         expectedHol.Add(new Date(25, Month.December, 2024));
         expectedHol.Add(new Date(1, Month.January, 2025));
         expectedHol.Add(new Date(27, Month.January, 2025));
         expectedHol.Add(new Date(28, Month.January, 2025));
         expectedHol.Add(new Date(29, Month.January, 2025));
         expectedHol.Add(new Date(30, Month.January, 2025));
         expectedHol.Add(new Date(3, Month.March, 2025));
         expectedHol.Add(new Date(1, Month.May, 2025));
         expectedHol.Add(new Date(5, Month.May, 2025));
         expectedHol.Add(new Date(6, Month.May, 2025));
         expectedHol.Add(new Date(3, Month.June, 2025));
         expectedHol.Add(new Date(6, Month.June, 2025));
         expectedHol.Add(new Date(15, Month.August, 2025));
         expectedHol.Add(new Date(3, Month.October, 2025));
         expectedHol.Add(new Date(6, Month.October, 2025));
         expectedHol.Add(new Date(7, Month.October, 2025));
         expectedHol.Add(new Date(8, Month.October, 2025));
         expectedHol.Add(new Date(9, Month.October, 2025));
         expectedHol.Add(new Date(25, Month.December, 2025));
         expectedHol.Add(new Date(1, Month.January, 2026));
         expectedHol.Add(new Date(16, Month.February, 2026));
         expectedHol.Add(new Date(17, Month.February, 2026));
         expectedHol.Add(new Date(18, Month.February, 2026));
         expectedHol.Add(new Date(2, Month.March, 2026));
         expectedHol.Add(new Date(1, Month.May, 2026));
         expectedHol.Add(new Date(5, Month.May, 2026));
         expectedHol.Add(new Date(25, Month.May, 2026));
         expectedHol.Add(new Date(3, Month.June, 2026)); // local election
         expectedHol.Add(new Date(17, Month.July, 2026)); // Constitution Day
         expectedHol.Add(new Date(17, Month.August, 2026));
         expectedHol.Add(new Date(24, Month.September, 2026));
         expectedHol.Add(new Date(25, Month.September, 2026));
         expectedHol.Add(new Date(5, Month.October, 2026));
         expectedHol.Add(new Date(9, Month.October, 2026));
         expectedHol.Add(new Date(25, Month.December, 2026));
         expectedHol.Add(new Date(1, Month.January, 2027));
         expectedHol.Add(new Date(8, Month.February, 2027));
         expectedHol.Add(new Date(9, Month.February, 2027));
         expectedHol.Add(new Date(1, Month.March, 2027));
         expectedHol.Add(new Date(3, Month.May, 2027)); // Labour Day substitute
         expectedHol.Add(new Date(5, Month.May, 2027));
         expectedHol.Add(new Date(13, Month.May, 2027));
         expectedHol.Add(new Date(19, Month.July, 2027)); // Constitution Day substitute
         expectedHol.Add(new Date(16, Month.August, 2027));
         expectedHol.Add(new Date(14, Month.September, 2027));
         expectedHol.Add(new Date(15, Month.September, 2027));
         expectedHol.Add(new Date(16, Month.September, 2027));
         expectedHol.Add(new Date(4, Month.October, 2027));
         expectedHol.Add(new Date(11, Month.October, 2027));
         expectedHol.Add(new Date(27, Month.December, 2027));
         expectedHol.Add(new Date(26, Month.January, 2028));
         expectedHol.Add(new Date(27, Month.January, 2028));
         expectedHol.Add(new Date(28, Month.January, 2028));
         expectedHol.Add(new Date(1, Month.March, 2028));
         expectedHol.Add(new Date(12, Month.April, 2028));
         expectedHol.Add(new Date(1, Month.May, 2028));
         expectedHol.Add(new Date(2, Month.May, 2028));
         expectedHol.Add(new Date(5, Month.May, 2028));
         expectedHol.Add(new Date(6, Month.June, 2028));
         expectedHol.Add(new Date(17, Month.July, 2028));
         expectedHol.Add(new Date(15, Month.August, 2028));
         expectedHol.Add(new Date(2, Month.October, 2028));
         expectedHol.Add(new Date(3, Month.October, 2028));
         expectedHol.Add(new Date(4, Month.October, 2028));
         expectedHol.Add(new Date(5, Month.October, 2028));
         expectedHol.Add(new Date(9, Month.October, 2028));
         expectedHol.Add(new Date(25, Month.December, 2028));
         expectedHol.Add(new Date(1, Month.January, 2029));
         expectedHol.Add(new Date(12, Month.February, 2029));
         expectedHol.Add(new Date(13, Month.February, 2029));
         expectedHol.Add(new Date(14, Month.February, 2029));
         expectedHol.Add(new Date(1, Month.March, 2029));
         expectedHol.Add(new Date(1, Month.May, 2029));
         expectedHol.Add(new Date(7, Month.May, 2029));
         expectedHol.Add(new Date(21, Month.May, 2029));
         expectedHol.Add(new Date(6, Month.June, 2029));
         expectedHol.Add(new Date(17, Month.July, 2029));
         expectedHol.Add(new Date(15, Month.August, 2029));
         expectedHol.Add(new Date(21, Month.September, 2029));
         expectedHol.Add(new Date(24, Month.September, 2029));
         expectedHol.Add(new Date(3, Month.October, 2029));
         expectedHol.Add(new Date(9, Month.October, 2029));
         expectedHol.Add(new Date(25, Month.December, 2029));
         expectedHol.Add(new Date(1, Month.January, 2030));
         expectedHol.Add(new Date(4, Month.February, 2030));
         expectedHol.Add(new Date(5, Month.February, 2030));
         expectedHol.Add(new Date(1, Month.March, 2030));
         expectedHol.Add(new Date(1, Month.May, 2030));
         expectedHol.Add(new Date(6, Month.May, 2030));
         expectedHol.Add(new Date(9, Month.May, 2030));
         expectedHol.Add(new Date(6, Month.June, 2030));
         expectedHol.Add(new Date(17, Month.July, 2030));
         expectedHol.Add(new Date(15, Month.August, 2030));
         expectedHol.Add(new Date(11, Month.September, 2030));
         expectedHol.Add(new Date(12, Month.September, 2030));
         expectedHol.Add(new Date(13, Month.September, 2030));
         expectedHol.Add(new Date(3, Month.October, 2030));
         expectedHol.Add(new Date(9, Month.October, 2030));
         expectedHol.Add(new Date(25, Month.December, 2030));
         expectedHol.Add(new Date(1, Month.January, 2031));
         expectedHol.Add(new Date(22, Month.January, 2031));
         expectedHol.Add(new Date(23, Month.January, 2031));
         expectedHol.Add(new Date(24, Month.January, 2031));
         expectedHol.Add(new Date(3, Month.March, 2031));
         expectedHol.Add(new Date(1, Month.May, 2031));
         expectedHol.Add(new Date(5, Month.May, 2031));
         expectedHol.Add(new Date(28, Month.May, 2031));
         expectedHol.Add(new Date(6, Month.June, 2031));
         expectedHol.Add(new Date(17, Month.July, 2031));
         expectedHol.Add(new Date(15, Month.August, 2031));
         expectedHol.Add(new Date(30, Month.September, 2031));
         expectedHol.Add(new Date(1, Month.October, 2031));
         expectedHol.Add(new Date(2, Month.October, 2031));
         expectedHol.Add(new Date(3, Month.October, 2031));
         expectedHol.Add(new Date(9, Month.October, 2031));
         expectedHol.Add(new Date(25, Month.December, 2031));
         expectedHol.Add(new Date(1, Month.January, 2032));
         expectedHol.Add(new Date(10, Month.February, 2032));
         expectedHol.Add(new Date(11, Month.February, 2032));
         expectedHol.Add(new Date(12, Month.February, 2032));
         expectedHol.Add(new Date(1, Month.March, 2032));
         expectedHol.Add(new Date(3, Month.May, 2032));
         expectedHol.Add(new Date(5, Month.May, 2032));
         expectedHol.Add(new Date(17, Month.May, 2032));
         expectedHol.Add(new Date(19, Month.July, 2032));
         expectedHol.Add(new Date(16, Month.August, 2032));
         expectedHol.Add(new Date(20, Month.September, 2032));
         expectedHol.Add(new Date(21, Month.September, 2032));
         expectedHol.Add(new Date(4, Month.October, 2032));
         expectedHol.Add(new Date(11, Month.October, 2032));
         expectedHol.Add(new Date(27, Month.December, 2032));
         expectedHol.Add(new Date(31, Month.January, 2033));
         expectedHol.Add(new Date(1, Month.February, 2033));
         expectedHol.Add(new Date(2, Month.February, 2033));
         expectedHol.Add(new Date(1, Month.March, 2033));
         expectedHol.Add(new Date(2, Month.May, 2033));
         expectedHol.Add(new Date(5, Month.May, 2033));
         expectedHol.Add(new Date(6, Month.May, 2033));
         expectedHol.Add(new Date(6, Month.June, 2033));
         expectedHol.Add(new Date(18, Month.July, 2033));
         expectedHol.Add(new Date(15, Month.August, 2033));
         expectedHol.Add(new Date(7, Month.September, 2033));
         expectedHol.Add(new Date(8, Month.September, 2033));
         expectedHol.Add(new Date(9, Month.September, 2033));
         expectedHol.Add(new Date(3, Month.October, 2033));
         expectedHol.Add(new Date(10, Month.October, 2033));
         expectedHol.Add(new Date(26, Month.December, 2033));
         expectedHol.Add(new Date(20, Month.February, 2034));
         expectedHol.Add(new Date(21, Month.February, 2034));
         expectedHol.Add(new Date(1, Month.March, 2034));
         expectedHol.Add(new Date(1, Month.May, 2034));
         expectedHol.Add(new Date(5, Month.May, 2034));
         expectedHol.Add(new Date(25, Month.May, 2034));
         expectedHol.Add(new Date(6, Month.June, 2034));
         expectedHol.Add(new Date(17, Month.July, 2034));
         expectedHol.Add(new Date(15, Month.August, 2034));
         expectedHol.Add(new Date(26, Month.September, 2034));
         expectedHol.Add(new Date(27, Month.September, 2034));
         expectedHol.Add(new Date(28, Month.September, 2034));
         expectedHol.Add(new Date(3, Month.October, 2034));
         expectedHol.Add(new Date(9, Month.October, 2034));
         expectedHol.Add(new Date(25, Month.December, 2034));
         expectedHol.Add(new Date(1, Month.January, 2035));
         expectedHol.Add(new Date(7, Month.February, 2035));
         expectedHol.Add(new Date(8, Month.February, 2035));
         expectedHol.Add(new Date(9, Month.February, 2035));
         expectedHol.Add(new Date(1, Month.March, 2035));
         expectedHol.Add(new Date(1, Month.May, 2035));
         expectedHol.Add(new Date(7, Month.May, 2035));
         expectedHol.Add(new Date(15, Month.May, 2035));
         expectedHol.Add(new Date(6, Month.June, 2035));
         expectedHol.Add(new Date(17, Month.July, 2035));
         expectedHol.Add(new Date(15, Month.August, 2035));
         expectedHol.Add(new Date(17, Month.September, 2035));
         expectedHol.Add(new Date(18, Month.September, 2035));
         expectedHol.Add(new Date(3, Month.October, 2035));
         expectedHol.Add(new Date(9, Month.October, 2035));
         expectedHol.Add(new Date(25, Month.December, 2035));
         expectedHol.Add(new Date(1, Month.January, 2036));
         expectedHol.Add(new Date(28, Month.January, 2036));
         expectedHol.Add(new Date(29, Month.January, 2036));
         expectedHol.Add(new Date(30, Month.January, 2036));
         expectedHol.Add(new Date(3, Month.March, 2036));
         expectedHol.Add(new Date(1, Month.May, 2036));
         expectedHol.Add(new Date(5, Month.May, 2036));
         expectedHol.Add(new Date(6, Month.May, 2036));
         expectedHol.Add(new Date(6, Month.June, 2036));
         expectedHol.Add(new Date(17, Month.July, 2036));
         expectedHol.Add(new Date(15, Month.August, 2036));
         expectedHol.Add(new Date(3, Month.October, 2036));
         expectedHol.Add(new Date(6, Month.October, 2036));
         expectedHol.Add(new Date(7, Month.October, 2036));
         expectedHol.Add(new Date(9, Month.October, 2036));
         expectedHol.Add(new Date(25, Month.December, 2036));
         expectedHol.Add(new Date(1, Month.January, 2037));
         expectedHol.Add(new Date(16, Month.February, 2037));
         expectedHol.Add(new Date(17, Month.February, 2037));
         expectedHol.Add(new Date(2, Month.March, 2037));
         expectedHol.Add(new Date(1, Month.May, 2037));
         expectedHol.Add(new Date(5, Month.May, 2037));
         expectedHol.Add(new Date(22, Month.May, 2037));
         expectedHol.Add(new Date(17, Month.July, 2037));
         expectedHol.Add(new Date(17, Month.August, 2037));
         expectedHol.Add(new Date(23, Month.September, 2037));
         expectedHol.Add(new Date(24, Month.September, 2037));
         expectedHol.Add(new Date(25, Month.September, 2037));
         expectedHol.Add(new Date(5, Month.October, 2037));
         expectedHol.Add(new Date(9, Month.October, 2037));
         expectedHol.Add(new Date(25, Month.December, 2037));
         expectedHol.Add(new Date(1, Month.January, 2038));
         expectedHol.Add(new Date(3, Month.February, 2038));
         expectedHol.Add(new Date(4, Month.February, 2038));
         expectedHol.Add(new Date(5, Month.February, 2038));
         expectedHol.Add(new Date(1, Month.March, 2038));
         expectedHol.Add(new Date(3, Month.May, 2038));
         expectedHol.Add(new Date(5, Month.May, 2038));
         expectedHol.Add(new Date(11, Month.May, 2038));
         expectedHol.Add(new Date(19, Month.July, 2038));
         expectedHol.Add(new Date(16, Month.August, 2038));
         expectedHol.Add(new Date(13, Month.September, 2038));
         expectedHol.Add(new Date(14, Month.September, 2038));
         expectedHol.Add(new Date(15, Month.September, 2038));
         expectedHol.Add(new Date(4, Month.October, 2038));
         expectedHol.Add(new Date(11, Month.October, 2038));
         expectedHol.Add(new Date(27, Month.December, 2038));
         expectedHol.Add(new Date(24, Month.January, 2039));
         expectedHol.Add(new Date(25, Month.January, 2039));
         expectedHol.Add(new Date(26, Month.January, 2039));
         expectedHol.Add(new Date(1, Month.March, 2039));
         expectedHol.Add(new Date(2, Month.May, 2039));
         expectedHol.Add(new Date(3, Month.May, 2039));
         expectedHol.Add(new Date(5, Month.May, 2039));
         expectedHol.Add(new Date(6, Month.June, 2039));
         expectedHol.Add(new Date(18, Month.July, 2039));
         expectedHol.Add(new Date(15, Month.August, 2039));
         expectedHol.Add(new Date(3, Month.October, 2039));
         expectedHol.Add(new Date(4, Month.October, 2039));
         expectedHol.Add(new Date(5, Month.October, 2039));
         expectedHol.Add(new Date(10, Month.October, 2039));
         expectedHol.Add(new Date(26, Month.December, 2039));
         expectedHol.Add(new Date(13, Month.February, 2040));
         expectedHol.Add(new Date(14, Month.February, 2040));
         expectedHol.Add(new Date(1, Month.March, 2040));
         expectedHol.Add(new Date(1, Month.May, 2040));
         expectedHol.Add(new Date(7, Month.May, 2040));
         expectedHol.Add(new Date(18, Month.May, 2040));
         expectedHol.Add(new Date(6, Month.June, 2040));
         expectedHol.Add(new Date(17, Month.July, 2040));
         expectedHol.Add(new Date(15, Month.August, 2040));
         expectedHol.Add(new Date(20, Month.September, 2040));
         expectedHol.Add(new Date(21, Month.September, 2040));
         expectedHol.Add(new Date(3, Month.October, 2040));
         expectedHol.Add(new Date(9, Month.October, 2040));
         expectedHol.Add(new Date(25, Month.December, 2040));
         expectedHol.Add(new Date(1, Month.January, 2041));
         expectedHol.Add(new Date(31, Month.January, 2041));
         expectedHol.Add(new Date(1, Month.February, 2041));
         expectedHol.Add(new Date(1, Month.March, 2041));
         expectedHol.Add(new Date(1, Month.May, 2041));
         expectedHol.Add(new Date(6, Month.May, 2041));
         expectedHol.Add(new Date(7, Month.May, 2041));
         expectedHol.Add(new Date(6, Month.June, 2041));
         expectedHol.Add(new Date(17, Month.July, 2041));
         expectedHol.Add(new Date(15, Month.August, 2041));
         expectedHol.Add(new Date(9, Month.September, 2041));
         expectedHol.Add(new Date(10, Month.September, 2041));
         expectedHol.Add(new Date(11, Month.September, 2041));
         expectedHol.Add(new Date(3, Month.October, 2041));
         expectedHol.Add(new Date(9, Month.October, 2041));
         expectedHol.Add(new Date(25, Month.December, 2041));
         expectedHol.Add(new Date(1, Month.January, 2042));
         expectedHol.Add(new Date(21, Month.January, 2042));
         expectedHol.Add(new Date(22, Month.January, 2042));
         expectedHol.Add(new Date(23, Month.January, 2042));
         expectedHol.Add(new Date(3, Month.March, 2042));
         expectedHol.Add(new Date(1, Month.May, 2042));
         expectedHol.Add(new Date(5, Month.May, 2042));
         expectedHol.Add(new Date(26, Month.May, 2042));
         expectedHol.Add(new Date(6, Month.June, 2042));
         expectedHol.Add(new Date(17, Month.July, 2042));
         expectedHol.Add(new Date(15, Month.August, 2042));
         expectedHol.Add(new Date(29, Month.September, 2042));
         expectedHol.Add(new Date(30, Month.September, 2042));
         expectedHol.Add(new Date(3, Month.October, 2042));
         expectedHol.Add(new Date(9, Month.October, 2042));
         expectedHol.Add(new Date(25, Month.December, 2042));
         expectedHol.Add(new Date(1, Month.January, 2043));
         expectedHol.Add(new Date(9, Month.February, 2043));
         expectedHol.Add(new Date(10, Month.February, 2043));
         expectedHol.Add(new Date(11, Month.February, 2043));
         expectedHol.Add(new Date(2, Month.March, 2043));
         expectedHol.Add(new Date(1, Month.May, 2043));
         expectedHol.Add(new Date(5, Month.May, 2043));
         expectedHol.Add(new Date(18, Month.May, 2043));
         expectedHol.Add(new Date(17, Month.July, 2043));
         expectedHol.Add(new Date(17, Month.August, 2043));
         expectedHol.Add(new Date(16, Month.September, 2043));
         expectedHol.Add(new Date(17, Month.September, 2043));
         expectedHol.Add(new Date(18, Month.September, 2043));
         expectedHol.Add(new Date(5, Month.October, 2043));
         expectedHol.Add(new Date(9, Month.October, 2043));
         expectedHol.Add(new Date(25, Month.December, 2043));
         expectedHol.Add(new Date(1, Month.January, 2044));
         expectedHol.Add(new Date(29, Month.January, 2044));
         expectedHol.Add(new Date(1, Month.February, 2044));
         expectedHol.Add(new Date(1, Month.March, 2044));
         expectedHol.Add(new Date(2, Month.May, 2044));
         expectedHol.Add(new Date(5, Month.May, 2044));
         expectedHol.Add(new Date(6, Month.May, 2044));
         expectedHol.Add(new Date(6, Month.June, 2044));
         expectedHol.Add(new Date(18, Month.July, 2044));
         expectedHol.Add(new Date(15, Month.August, 2044));
         expectedHol.Add(new Date(3, Month.October, 2044));
         expectedHol.Add(new Date(4, Month.October, 2044));
         expectedHol.Add(new Date(5, Month.October, 2044));
         expectedHol.Add(new Date(6, Month.October, 2044));
         expectedHol.Add(new Date(10, Month.October, 2044));
         expectedHol.Add(new Date(26, Month.December, 2044));
         expectedHol.Add(new Date(16, Month.February, 2045));
         expectedHol.Add(new Date(17, Month.February, 2045));
         expectedHol.Add(new Date(1, Month.March, 2045));
         expectedHol.Add(new Date(1, Month.May, 2045));
         expectedHol.Add(new Date(5, Month.May, 2045));
         expectedHol.Add(new Date(24, Month.May, 2045));
         expectedHol.Add(new Date(6, Month.June, 2045));
         expectedHol.Add(new Date(17, Month.July, 2045));
         expectedHol.Add(new Date(15, Month.August, 2045));
         expectedHol.Add(new Date(25, Month.September, 2045));
         expectedHol.Add(new Date(26, Month.September, 2045));
         expectedHol.Add(new Date(27, Month.September, 2045));
         expectedHol.Add(new Date(3, Month.October, 2045));
         expectedHol.Add(new Date(9, Month.October, 2045));
         expectedHol.Add(new Date(25, Month.December, 2045));
         expectedHol.Add(new Date(1, Month.January, 2046));
         expectedHol.Add(new Date(5, Month.February, 2046));
         expectedHol.Add(new Date(6, Month.February, 2046));
         expectedHol.Add(new Date(7, Month.February, 2046));
         expectedHol.Add(new Date(1, Month.March, 2046));
         expectedHol.Add(new Date(1, Month.May, 2046));
         expectedHol.Add(new Date(7, Month.May, 2046));
         expectedHol.Add(new Date(14, Month.May, 2046));
         expectedHol.Add(new Date(6, Month.June, 2046));
         expectedHol.Add(new Date(17, Month.July, 2046));
         expectedHol.Add(new Date(15, Month.August, 2046));
         expectedHol.Add(new Date(14, Month.September, 2046));
         expectedHol.Add(new Date(17, Month.September, 2046));
         expectedHol.Add(new Date(3, Month.October, 2046));
         expectedHol.Add(new Date(9, Month.October, 2046));
         expectedHol.Add(new Date(25, Month.December, 2046));
         expectedHol.Add(new Date(1, Month.January, 2047));
         expectedHol.Add(new Date(25, Month.January, 2047));
         expectedHol.Add(new Date(28, Month.January, 2047));
         expectedHol.Add(new Date(1, Month.March, 2047));
         expectedHol.Add(new Date(1, Month.May, 2047));
         expectedHol.Add(new Date(2, Month.May, 2047));
         expectedHol.Add(new Date(6, Month.May, 2047));
         expectedHol.Add(new Date(6, Month.June, 2047));
         expectedHol.Add(new Date(17, Month.July, 2047));
         expectedHol.Add(new Date(15, Month.August, 2047));
         expectedHol.Add(new Date(3, Month.October, 2047));
         expectedHol.Add(new Date(4, Month.October, 2047));
         expectedHol.Add(new Date(7, Month.October, 2047));
         expectedHol.Add(new Date(9, Month.October, 2047));
         expectedHol.Add(new Date(25, Month.December, 2047));
         expectedHol.Add(new Date(1, Month.January, 2048));
         expectedHol.Add(new Date(13, Month.February, 2048));
         expectedHol.Add(new Date(14, Month.February, 2048));
         expectedHol.Add(new Date(2, Month.March, 2048));
         expectedHol.Add(new Date(1, Month.May, 2048));
         expectedHol.Add(new Date(5, Month.May, 2048));
         expectedHol.Add(new Date(20, Month.May, 2048));
         expectedHol.Add(new Date(17, Month.July, 2048));
         expectedHol.Add(new Date(17, Month.August, 2048));
         expectedHol.Add(new Date(21, Month.September, 2048));
         expectedHol.Add(new Date(22, Month.September, 2048));
         expectedHol.Add(new Date(23, Month.September, 2048));
         expectedHol.Add(new Date(5, Month.October, 2048));
         expectedHol.Add(new Date(9, Month.October, 2048));
         expectedHol.Add(new Date(25, Month.December, 2048));
         expectedHol.Add(new Date(1, Month.January, 2049));
         expectedHol.Add(new Date(1, Month.February, 2049));
         expectedHol.Add(new Date(2, Month.February, 2049));
         expectedHol.Add(new Date(3, Month.February, 2049));
         expectedHol.Add(new Date(1, Month.March, 2049));
         expectedHol.Add(new Date(3, Month.May, 2049));
         expectedHol.Add(new Date(5, Month.May, 2049));
         expectedHol.Add(new Date(10, Month.May, 2049));
         expectedHol.Add(new Date(19, Month.July, 2049));
         expectedHol.Add(new Date(16, Month.August, 2049));
         expectedHol.Add(new Date(10, Month.September, 2049));
         expectedHol.Add(new Date(13, Month.September, 2049));
         expectedHol.Add(new Date(4, Month.October, 2049));
         expectedHol.Add(new Date(11, Month.October, 2049));
         expectedHol.Add(new Date(27, Month.December, 2049));
         expectedHol.Add(new Date(24, Month.January, 2050));
         expectedHol.Add(new Date(25, Month.January, 2050));
         expectedHol.Add(new Date(1, Month.March, 2050));
         expectedHol.Add(new Date(2, Month.May, 2050));
         expectedHol.Add(new Date(5, Month.May, 2050));
         expectedHol.Add(new Date(30, Month.May, 2050));
         expectedHol.Add(new Date(6, Month.June, 2050));
         expectedHol.Add(new Date(18, Month.July, 2050));
         expectedHol.Add(new Date(15, Month.August, 2050));
         expectedHol.Add(new Date(29, Month.September, 2050));
         expectedHol.Add(new Date(30, Month.September, 2050));
         expectedHol.Add(new Date(3, Month.October, 2050));
         expectedHol.Add(new Date(10, Month.October, 2050));
         expectedHol.Add(new Date(26, Month.December, 2050));

         Calendar c = new SouthKorea(SouthKorea.Market.Settlement);
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2004), new Date(31, Month.December, 2050));
         for (int i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i] + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count
                         + " expected holidays, while there are " + hol.Count
                         + " calculated holidays");
      }

      [Fact]
      public void testKoreaStockExchange()
      {
         //("Testing Korea Stock Exchange holiday list...");

         List<Date> expectedHol = new List<Date>();
         expectedHol.Add(new Date(1, Month.January, 2004));
         expectedHol.Add(new Date(21, Month.January, 2004));
         expectedHol.Add(new Date(22, Month.January, 2004));
         expectedHol.Add(new Date(23, Month.January, 2004));
         expectedHol.Add(new Date(1, Month.March, 2004));
         expectedHol.Add(new Date(5, Month.April, 2004));
         expectedHol.Add(new Date(15, Month.April, 2004)); // election day
         expectedHol.Add(new Date(5, Month.May, 2004));
         expectedHol.Add(new Date(26, Month.May, 2004));
         expectedHol.Add(new Date(27, Month.September, 2004));
         expectedHol.Add(new Date(28, Month.September, 2004));
         expectedHol.Add(new Date(29, Month.September, 2004));
         expectedHol.Add(new Date(31, Month.December, 2004));
         expectedHol.Add(new Date(8, Month.February, 2005));
         expectedHol.Add(new Date(9, Month.February, 2005));
         expectedHol.Add(new Date(10, Month.February, 2005));
         expectedHol.Add(new Date(1, Month.March, 2005));
         expectedHol.Add(new Date(5, Month.April, 2005));
         expectedHol.Add(new Date(5, Month.May, 2005));
         expectedHol.Add(new Date(6, Month.June, 2005));
         expectedHol.Add(new Date(15, Month.August, 2005));
         expectedHol.Add(new Date(19, Month.September, 2005));
         expectedHol.Add(new Date(3, Month.October, 2005));
         expectedHol.Add(new Date(30, Month.December, 2005));
         expectedHol.Add(new Date(30, Month.January, 2006));
         expectedHol.Add(new Date(1, Month.March, 2006));
         expectedHol.Add(new Date(1, Month.May, 2006));
         expectedHol.Add(new Date(5, Month.May, 2006));
         expectedHol.Add(new Date(31, Month.May, 2006)); // election
         expectedHol.Add(new Date(6, Month.June, 2006));
         expectedHol.Add(new Date(17, Month.July, 2006));
         expectedHol.Add(new Date(15, Month.August, 2006));
         expectedHol.Add(new Date(3, Month.October, 2006));
         expectedHol.Add(new Date(5, Month.October, 2006));
         expectedHol.Add(new Date(6, Month.October, 2006));
         expectedHol.Add(new Date(25, Month.December, 2006));
         expectedHol.Add(new Date(29, Month.December, 2006));
         expectedHol.Add(new Date(1, Month.January, 2007));
         expectedHol.Add(new Date(19, Month.February, 2007));
         expectedHol.Add(new Date(1, Month.March, 2007));
         expectedHol.Add(new Date(1, Month.May, 2007));
         expectedHol.Add(new Date(24, Month.May, 2007));
         expectedHol.Add(new Date(6, Month.June, 2007));
         expectedHol.Add(new Date(17, Month.July, 2007));
         expectedHol.Add(new Date(15, Month.August, 2007));
         expectedHol.Add(new Date(24, Month.September, 2007));
         expectedHol.Add(new Date(25, Month.September, 2007));
         expectedHol.Add(new Date(26, Month.September, 2007));
         expectedHol.Add(new Date(3, Month.October, 2007));
         expectedHol.Add(new Date(19, Month.December, 2007)); // election
         expectedHol.Add(new Date(25, Month.December, 2007));
         expectedHol.Add(new Date(31, Month.December, 2007));
         expectedHol.Add(new Date(1, Month.January, 2008));
         expectedHol.Add(new Date(6, Month.February, 2008));
         expectedHol.Add(new Date(7, Month.February, 2008));
         expectedHol.Add(new Date(8, Month.February, 2008));
         expectedHol.Add(new Date(9, Month.April, 2008));
         expectedHol.Add(new Date(1, Month.May, 2008));
         expectedHol.Add(new Date(5, Month.May, 2008));
         expectedHol.Add(new Date(12, Month.May, 2008));
         expectedHol.Add(new Date(6, Month.June, 2008));
         expectedHol.Add(new Date(15, Month.August, 2008));
         expectedHol.Add(new Date(15, Month.September, 2008));
         expectedHol.Add(new Date(3, Month.October, 2008));
         expectedHol.Add(new Date(25, Month.December, 2008));
         expectedHol.Add(new Date(31, Month.December, 2008));
         expectedHol.Add(new Date(1, Month.January, 2009));
         expectedHol.Add(new Date(26, Month.January, 2009));
         expectedHol.Add(new Date(27, Month.January, 2009));
         expectedHol.Add(new Date(1, Month.May, 2009));
         expectedHol.Add(new Date(5, Month.May, 2009));
         expectedHol.Add(new Date(2, Month.October, 2009));
         expectedHol.Add(new Date(25, Month.December, 2009));
         expectedHol.Add(new Date(31, Month.December, 2009));
         expectedHol.Add(new Date(1, Month.January, 2010));
         expectedHol.Add(new Date(15, Month.February, 2010));
         expectedHol.Add(new Date(1, Month.March, 2010));
         expectedHol.Add(new Date(5, Month.May, 2010));
         expectedHol.Add(new Date(21, Month.May, 2010));
         expectedHol.Add(new Date(2, Month.June, 2010));
         expectedHol.Add(new Date(21, Month.September, 2010));
         expectedHol.Add(new Date(22, Month.September, 2010));
         expectedHol.Add(new Date(23, Month.September, 2010));
         expectedHol.Add(new Date(31, Month.December, 2010));
         expectedHol.Add(new Date(2, Month.February, 2011));
         expectedHol.Add(new Date(3, Month.February, 2011));
         expectedHol.Add(new Date(4, Month.February, 2011));
         expectedHol.Add(new Date(1, Month.March, 2011));
         expectedHol.Add(new Date(5, Month.May, 2011));
         expectedHol.Add(new Date(10, Month.May, 2011));
         expectedHol.Add(new Date(6, Month.June, 2011));
         expectedHol.Add(new Date(15, Month.August, 2011));
         expectedHol.Add(new Date(12, Month.September, 2011));
         expectedHol.Add(new Date(13, Month.September, 2011));
         expectedHol.Add(new Date(3, Month.October, 2011));
         expectedHol.Add(new Date(30, Month.December, 2011));
         expectedHol.Add(new Date(23, Month.January, 2012));
         expectedHol.Add(new Date(24, Month.January, 2012));
         expectedHol.Add(new Date(1, Month.March, 2012));
         expectedHol.Add(new Date(11, Month.April, 2012));
         expectedHol.Add(new Date(1, Month.May, 2012));
         expectedHol.Add(new Date(28, Month.May, 2012));
         expectedHol.Add(new Date(6, Month.June, 2012));
         expectedHol.Add(new Date(15, Month.August, 2012));
         expectedHol.Add(new Date(1, Month.October, 2012));
         expectedHol.Add(new Date(3, Month.October, 2012));
         expectedHol.Add(new Date(19, Month.December, 2012));
         expectedHol.Add(new Date(25, Month.December, 2012));
         expectedHol.Add(new Date(31, Month.December, 2012));
         expectedHol.Add(new Date(1, Month.January, 2013));
         expectedHol.Add(new Date(11, Month.February, 2013));
         expectedHol.Add(new Date(1, Month.March, 2013));
         expectedHol.Add(new Date(1, Month.May, 2013));
         expectedHol.Add(new Date(17, Month.May, 2013));
         expectedHol.Add(new Date(6, Month.June, 2013));
         expectedHol.Add(new Date(15, Month.August, 2013));
         expectedHol.Add(new Date(18, Month.September, 2013));
         expectedHol.Add(new Date(19, Month.September, 2013));
         expectedHol.Add(new Date(20, Month.September, 2013));
         expectedHol.Add(new Date(3, Month.October, 2013));
         expectedHol.Add(new Date(9, Month.October, 2013));
         expectedHol.Add(new Date(25, Month.December, 2013));
         expectedHol.Add(new Date(31, Month.December, 2013));
         expectedHol.Add(new Date(1, Month.January, 2014));
         expectedHol.Add(new Date(30, Month.January, 2014));
         expectedHol.Add(new Date(31, Month.January, 2014));
         expectedHol.Add(new Date(1, Month.May, 2014));
         expectedHol.Add(new Date(5, Month.May, 2014));
         expectedHol.Add(new Date(6, Month.May, 2014));
         expectedHol.Add(new Date(4, Month.June, 2014));
         expectedHol.Add(new Date(6, Month.June, 2014));
         expectedHol.Add(new Date(15, Month.August, 2014));
         expectedHol.Add(new Date(8, Month.September, 2014));
         expectedHol.Add(new Date(9, Month.September, 2014));
         expectedHol.Add(new Date(10, Month.September, 2014));
         expectedHol.Add(new Date(3, Month.October, 2014));
         expectedHol.Add(new Date(9, Month.October, 2014));
         expectedHol.Add(new Date(25, Month.December, 2014));
         expectedHol.Add(new Date(31, Month.December, 2014));
         expectedHol.Add(new Date(1, Month.January, 2015));
         expectedHol.Add(new Date(18, Month.February, 2015));
         expectedHol.Add(new Date(19, Month.February, 2015));
         expectedHol.Add(new Date(20, Month.February, 2015));
         expectedHol.Add(new Date(1, Month.May, 2015));
         expectedHol.Add(new Date(5, Month.May, 2015));
         expectedHol.Add(new Date(25, Month.May, 2015));
         expectedHol.Add(new Date(14, Month.August, 2015));
         expectedHol.Add(new Date(28, Month.September, 2015));
         expectedHol.Add(new Date(29, Month.September, 2015));
         expectedHol.Add(new Date(9, Month.October, 2015));
         expectedHol.Add(new Date(25, Month.December, 2015));
         expectedHol.Add(new Date(31, Month.December, 2015));
         expectedHol.Add(new Date(1, Month.January, 2016));
         expectedHol.Add(new Date(8, Month.February, 2016));
         expectedHol.Add(new Date(9, Month.February, 2016));
         expectedHol.Add(new Date(10, Month.February, 2016));
         expectedHol.Add(new Date(1, Month.March, 2016));
         expectedHol.Add(new Date(13, Month.April, 2016));
         expectedHol.Add(new Date(5, Month.May, 2016));
         expectedHol.Add(new Date(6, Month.May, 2016));
         expectedHol.Add(new Date(6, Month.June, 2016));
         expectedHol.Add(new Date(15, Month.August, 2016));
         expectedHol.Add(new Date(14, Month.September, 2016));
         expectedHol.Add(new Date(15, Month.September, 2016));
         expectedHol.Add(new Date(16, Month.September, 2016));
         expectedHol.Add(new Date(3, Month.October, 2016));
         expectedHol.Add(new Date(30, Month.December, 2016));
         expectedHol.Add(new Date(27, Month.January, 2017));
         expectedHol.Add(new Date(30, Month.January, 2017));
         expectedHol.Add(new Date(1, Month.March, 2017));
         expectedHol.Add(new Date(1, Month.May, 2017));
         expectedHol.Add(new Date(3, Month.May, 2017));
         expectedHol.Add(new Date(5, Month.May, 2017));
         expectedHol.Add(new Date(9, Month.May, 2017));
         expectedHol.Add(new Date(6, Month.June, 2017));
         expectedHol.Add(new Date(15, Month.August, 2017));
         expectedHol.Add(new Date(2, Month.October, 2017));
         expectedHol.Add(new Date(3, Month.October, 2017));
         expectedHol.Add(new Date(4, Month.October, 2017));
         expectedHol.Add(new Date(5, Month.October, 2017));
         expectedHol.Add(new Date(6, Month.October, 2017));
         expectedHol.Add(new Date(9, Month.October, 2017));
         expectedHol.Add(new Date(25, Month.December, 2017));
         expectedHol.Add(new Date(29, Month.December, 2017));
         expectedHol.Add(new Date(1, Month.January, 2018));
         expectedHol.Add(new Date(15, Month.February, 2018));
         expectedHol.Add(new Date(16, Month.February, 2018));
         expectedHol.Add(new Date(1, Month.March, 2018));
         expectedHol.Add(new Date(1, Month.May, 2018));
         expectedHol.Add(new Date(7, Month.May, 2018));
         expectedHol.Add(new Date(22, Month.May, 2018));
         expectedHol.Add(new Date(6, Month.June, 2018));
         expectedHol.Add(new Date(13, Month.June, 2018));
         expectedHol.Add(new Date(15, Month.August, 2018));
         expectedHol.Add(new Date(24, Month.September, 2018));
         expectedHol.Add(new Date(25, Month.September, 2018));
         expectedHol.Add(new Date(26, Month.September, 2018));
         expectedHol.Add(new Date(3, Month.October, 2018));
         expectedHol.Add(new Date(9, Month.October, 2018));
         expectedHol.Add(new Date(25, Month.December, 2018));
         expectedHol.Add(new Date(31, Month.December, 2018));
         expectedHol.Add(new Date(1, Month.January, 2019));
         expectedHol.Add(new Date(4, Month.February, 2019));
         expectedHol.Add(new Date(5, Month.February, 2019));
         expectedHol.Add(new Date(6, Month.February, 2019));
         expectedHol.Add(new Date(1, Month.March, 2019));
         expectedHol.Add(new Date(1, Month.May, 2019));
         expectedHol.Add(new Date(6, Month.May, 2019));
         expectedHol.Add(new Date(6, Month.June, 2019));
         expectedHol.Add(new Date(15, Month.August, 2019));
         expectedHol.Add(new Date(12, Month.September, 2019));
         expectedHol.Add(new Date(13, Month.September, 2019));
         expectedHol.Add(new Date(3, Month.October, 2019));
         expectedHol.Add(new Date(9, Month.October, 2019));
         expectedHol.Add(new Date(25, Month.December, 2019));
         expectedHol.Add(new Date(31, Month.December, 2019));
         expectedHol.Add(new Date(1, Month.January, 2020));
         expectedHol.Add(new Date(24, Month.January, 2020));
         expectedHol.Add(new Date(27, Month.January, 2020));
         expectedHol.Add(new Date(15, Month.April, 2020));
         expectedHol.Add(new Date(30, Month.April, 2020));
         expectedHol.Add(new Date(1, Month.May, 2020));
         expectedHol.Add(new Date(5, Month.May, 2020));
         expectedHol.Add(new Date(17, Month.August, 2020));
         expectedHol.Add(new Date(30, Month.September, 2020));
         expectedHol.Add(new Date(1, Month.October, 2020));
         expectedHol.Add(new Date(2, Month.October, 2020));
         expectedHol.Add(new Date(9, Month.October, 2020));
         expectedHol.Add(new Date(25, Month.December, 2020));
         expectedHol.Add(new Date(31, Month.December, 2020));
         expectedHol.Add(new Date(1, Month.January, 2021));
         expectedHol.Add(new Date(11, Month.February, 2021));
         expectedHol.Add(new Date(12, Month.February, 2021));
         expectedHol.Add(new Date(1, Month.March, 2021));
         expectedHol.Add(new Date(5, Month.May, 2021));
         expectedHol.Add(new Date(19, Month.May, 2021));
         expectedHol.Add(new Date(16, Month.August, 2021));
         expectedHol.Add(new Date(20, Month.September, 2021));
         expectedHol.Add(new Date(21, Month.September, 2021));
         expectedHol.Add(new Date(22, Month.September, 2021));
         expectedHol.Add(new Date(4, Month.October, 2021));
         expectedHol.Add(new Date(11, Month.October, 2021));
         expectedHol.Add(new Date(31, Month.December, 2021));
         expectedHol.Add(new Date(31, Month.January, 2022));
         expectedHol.Add(new Date(1, Month.February, 2022));
         expectedHol.Add(new Date(2, Month.February, 2022));
         expectedHol.Add(new Date(1, Month.March, 2022));
         expectedHol.Add(new Date(9, Month.March, 2022));
         expectedHol.Add(new Date(5, Month.May, 2022));
         expectedHol.Add(new Date(1, Month.June, 2022));
         expectedHol.Add(new Date(6, Month.June, 2022));
         expectedHol.Add(new Date(15, Month.August, 2022));
         expectedHol.Add(new Date(9, Month.September, 2022));
         expectedHol.Add(new Date(12, Month.September, 2022));
         expectedHol.Add(new Date(3, Month.October, 2022));
         expectedHol.Add(new Date(10, Month.October, 2022));
         expectedHol.Add(new Date(30, Month.December, 2022));
         expectedHol.Add(new Date(23, Month.January, 2023));
         expectedHol.Add(new Date(24, Month.January, 2023));
         expectedHol.Add(new Date(1, Month.March, 2023));
         expectedHol.Add(new Date(1, Month.May, 2023));
         expectedHol.Add(new Date(5, Month.May, 2023));
         expectedHol.Add(new Date(29, Month.May, 2023));
         expectedHol.Add(new Date(6, Month.June, 2023));
         expectedHol.Add(new Date(15, Month.August, 2023));
         expectedHol.Add(new Date(28, Month.September, 2023));
         expectedHol.Add(new Date(29, Month.September, 2023));
         expectedHol.Add(new Date(2, Month.October, 2023));
         expectedHol.Add(new Date(3, Month.October, 2023));
         expectedHol.Add(new Date(9, Month.October, 2023));
         expectedHol.Add(new Date(25, Month.December, 2023));
         expectedHol.Add(new Date(29, Month.December, 2023));
         expectedHol.Add(new Date(1, Month.January, 2024));
         expectedHol.Add(new Date(9, Month.February, 2024));
         expectedHol.Add(new Date(12, Month.February, 2024));
         expectedHol.Add(new Date(1, Month.March, 2024));
         expectedHol.Add(new Date(10, Month.April, 2024));
         expectedHol.Add(new Date(1, Month.May, 2024));
         expectedHol.Add(new Date(6, Month.May, 2024));
         expectedHol.Add(new Date(15, Month.May, 2024));
         expectedHol.Add(new Date(6, Month.June, 2024));
         expectedHol.Add(new Date(15, Month.August, 2024));
         expectedHol.Add(new Date(16, Month.September, 2024));
         expectedHol.Add(new Date(17, Month.September, 2024));
         expectedHol.Add(new Date(18, Month.September, 2024));
         expectedHol.Add(new Date(1, Month.October, 2024));
         expectedHol.Add(new Date(3, Month.October, 2024));
         expectedHol.Add(new Date(9, Month.October, 2024));
         expectedHol.Add(new Date(25, Month.December, 2024));
         expectedHol.Add(new Date(31, Month.December, 2024));
         expectedHol.Add(new Date(1, Month.January, 2025));
         expectedHol.Add(new Date(27, Month.January, 2025));
         expectedHol.Add(new Date(28, Month.January, 2025));
         expectedHol.Add(new Date(29, Month.January, 2025));
         expectedHol.Add(new Date(30, Month.January, 2025));
         expectedHol.Add(new Date(3, Month.March, 2025));
         expectedHol.Add(new Date(1, Month.May, 2025));
         expectedHol.Add(new Date(5, Month.May, 2025));
         expectedHol.Add(new Date(6, Month.May, 2025));
         expectedHol.Add(new Date(3, Month.June, 2025));
         expectedHol.Add(new Date(6, Month.June, 2025));
         expectedHol.Add(new Date(15, Month.August, 2025));
         expectedHol.Add(new Date(3, Month.October, 2025));
         expectedHol.Add(new Date(6, Month.October, 2025));
         expectedHol.Add(new Date(7, Month.October, 2025));
         expectedHol.Add(new Date(8, Month.October, 2025));
         expectedHol.Add(new Date(9, Month.October, 2025));
         expectedHol.Add(new Date(25, Month.December, 2025));
         expectedHol.Add(new Date(31, Month.December, 2025));
         expectedHol.Add(new Date(1, Month.January, 2026));
         expectedHol.Add(new Date(16, Month.February, 2026));
         expectedHol.Add(new Date(17, Month.February, 2026));
         expectedHol.Add(new Date(18, Month.February, 2026));
         expectedHol.Add(new Date(2, Month.March, 2026));
         expectedHol.Add(new Date(1, Month.May, 2026));
         expectedHol.Add(new Date(5, Month.May, 2026));
         expectedHol.Add(new Date(25, Month.May, 2026));
         expectedHol.Add(new Date(3, Month.June, 2026)); // local election
         expectedHol.Add(new Date(17, Month.July, 2026)); // Constitution Day
         expectedHol.Add(new Date(17, Month.August, 2026));
         expectedHol.Add(new Date(24, Month.September, 2026));
         expectedHol.Add(new Date(25, Month.September, 2026));
         expectedHol.Add(new Date(5, Month.October, 2026));
         expectedHol.Add(new Date(9, Month.October, 2026));
         expectedHol.Add(new Date(25, Month.December, 2026));
         expectedHol.Add(new Date(31, Month.December, 2026));
         expectedHol.Add(new Date(1, Month.January, 2027));
         expectedHol.Add(new Date(8, Month.February, 2027));
         expectedHol.Add(new Date(9, Month.February, 2027));
         expectedHol.Add(new Date(1, Month.March, 2027));
         expectedHol.Add(new Date(3, Month.May, 2027)); // Labour Day substitute
         expectedHol.Add(new Date(5, Month.May, 2027));
         expectedHol.Add(new Date(13, Month.May, 2027));
         expectedHol.Add(new Date(19, Month.July, 2027)); // Constitution Day substitute
         expectedHol.Add(new Date(16, Month.August, 2027));
         expectedHol.Add(new Date(14, Month.September, 2027));
         expectedHol.Add(new Date(15, Month.September, 2027));
         expectedHol.Add(new Date(16, Month.September, 2027));
         expectedHol.Add(new Date(4, Month.October, 2027));
         expectedHol.Add(new Date(11, Month.October, 2027));
         expectedHol.Add(new Date(27, Month.December, 2027));
         expectedHol.Add(new Date(31, Month.December, 2027));
         expectedHol.Add(new Date(26, Month.January, 2028));
         expectedHol.Add(new Date(27, Month.January, 2028));
         expectedHol.Add(new Date(28, Month.January, 2028));
         expectedHol.Add(new Date(1, Month.March, 2028));
         expectedHol.Add(new Date(12, Month.April, 2028));
         expectedHol.Add(new Date(1, Month.May, 2028));
         expectedHol.Add(new Date(2, Month.May, 2028));
         expectedHol.Add(new Date(5, Month.May, 2028));
         expectedHol.Add(new Date(6, Month.June, 2028));
         expectedHol.Add(new Date(17, Month.July, 2028));
         expectedHol.Add(new Date(15, Month.August, 2028));
         expectedHol.Add(new Date(2, Month.October, 2028));
         expectedHol.Add(new Date(3, Month.October, 2028));
         expectedHol.Add(new Date(4, Month.October, 2028));
         expectedHol.Add(new Date(5, Month.October, 2028));
         expectedHol.Add(new Date(9, Month.October, 2028));
         expectedHol.Add(new Date(25, Month.December, 2028));
         expectedHol.Add(new Date(29, Month.December, 2028));
         expectedHol.Add(new Date(1, Month.January, 2029));
         expectedHol.Add(new Date(12, Month.February, 2029));
         expectedHol.Add(new Date(13, Month.February, 2029));
         expectedHol.Add(new Date(14, Month.February, 2029));
         expectedHol.Add(new Date(1, Month.March, 2029));
         expectedHol.Add(new Date(1, Month.May, 2029));
         expectedHol.Add(new Date(7, Month.May, 2029));
         expectedHol.Add(new Date(21, Month.May, 2029));
         expectedHol.Add(new Date(6, Month.June, 2029));
         expectedHol.Add(new Date(17, Month.July, 2029));
         expectedHol.Add(new Date(15, Month.August, 2029));
         expectedHol.Add(new Date(21, Month.September, 2029));
         expectedHol.Add(new Date(24, Month.September, 2029));
         expectedHol.Add(new Date(3, Month.October, 2029));
         expectedHol.Add(new Date(9, Month.October, 2029));
         expectedHol.Add(new Date(25, Month.December, 2029));
         expectedHol.Add(new Date(31, Month.December, 2029));
         expectedHol.Add(new Date(1, Month.January, 2030));
         expectedHol.Add(new Date(4, Month.February, 2030));
         expectedHol.Add(new Date(5, Month.February, 2030));
         expectedHol.Add(new Date(1, Month.March, 2030));
         expectedHol.Add(new Date(1, Month.May, 2030));
         expectedHol.Add(new Date(6, Month.May, 2030));
         expectedHol.Add(new Date(9, Month.May, 2030));
         expectedHol.Add(new Date(6, Month.June, 2030));
         expectedHol.Add(new Date(17, Month.July, 2030));
         expectedHol.Add(new Date(15, Month.August, 2030));
         expectedHol.Add(new Date(11, Month.September, 2030));
         expectedHol.Add(new Date(12, Month.September, 2030));
         expectedHol.Add(new Date(13, Month.September, 2030));
         expectedHol.Add(new Date(3, Month.October, 2030));
         expectedHol.Add(new Date(9, Month.October, 2030));
         expectedHol.Add(new Date(25, Month.December, 2030));
         expectedHol.Add(new Date(31, Month.December, 2030));
         expectedHol.Add(new Date(1, Month.January, 2031));
         expectedHol.Add(new Date(22, Month.January, 2031));
         expectedHol.Add(new Date(23, Month.January, 2031));
         expectedHol.Add(new Date(24, Month.January, 2031));
         expectedHol.Add(new Date(3, Month.March, 2031));
         expectedHol.Add(new Date(1, Month.May, 2031));
         expectedHol.Add(new Date(5, Month.May, 2031));
         expectedHol.Add(new Date(28, Month.May, 2031));
         expectedHol.Add(new Date(6, Month.June, 2031));
         expectedHol.Add(new Date(17, Month.July, 2031));
         expectedHol.Add(new Date(15, Month.August, 2031));
         expectedHol.Add(new Date(30, Month.September, 2031));
         expectedHol.Add(new Date(1, Month.October, 2031));
         expectedHol.Add(new Date(2, Month.October, 2031));
         expectedHol.Add(new Date(3, Month.October, 2031));
         expectedHol.Add(new Date(9, Month.October, 2031));
         expectedHol.Add(new Date(25, Month.December, 2031));
         expectedHol.Add(new Date(31, Month.December, 2031));
         expectedHol.Add(new Date(1, Month.January, 2032));
         expectedHol.Add(new Date(10, Month.February, 2032));
         expectedHol.Add(new Date(11, Month.February, 2032));
         expectedHol.Add(new Date(12, Month.February, 2032));
         expectedHol.Add(new Date(1, Month.March, 2032));
         expectedHol.Add(new Date(3, Month.May, 2032));
         expectedHol.Add(new Date(5, Month.May, 2032));
         expectedHol.Add(new Date(17, Month.May, 2032));
         expectedHol.Add(new Date(19, Month.July, 2032));
         expectedHol.Add(new Date(16, Month.August, 2032));
         expectedHol.Add(new Date(20, Month.September, 2032));
         expectedHol.Add(new Date(21, Month.September, 2032));
         expectedHol.Add(new Date(4, Month.October, 2032));
         expectedHol.Add(new Date(11, Month.October, 2032));
         expectedHol.Add(new Date(27, Month.December, 2032));
         expectedHol.Add(new Date(31, Month.December, 2032));
         expectedHol.Add(new Date(31, Month.January, 2033));
         expectedHol.Add(new Date(1, Month.February, 2033));
         expectedHol.Add(new Date(2, Month.February, 2033));
         expectedHol.Add(new Date(1, Month.March, 2033));
         expectedHol.Add(new Date(2, Month.May, 2033));
         expectedHol.Add(new Date(5, Month.May, 2033));
         expectedHol.Add(new Date(6, Month.May, 2033));
         expectedHol.Add(new Date(6, Month.June, 2033));
         expectedHol.Add(new Date(18, Month.July, 2033));
         expectedHol.Add(new Date(15, Month.August, 2033));
         expectedHol.Add(new Date(7, Month.September, 2033));
         expectedHol.Add(new Date(8, Month.September, 2033));
         expectedHol.Add(new Date(9, Month.September, 2033));
         expectedHol.Add(new Date(3, Month.October, 2033));
         expectedHol.Add(new Date(10, Month.October, 2033));
         expectedHol.Add(new Date(26, Month.December, 2033));
         expectedHol.Add(new Date(30, Month.December, 2033));
         expectedHol.Add(new Date(20, Month.February, 2034));
         expectedHol.Add(new Date(21, Month.February, 2034));
         expectedHol.Add(new Date(1, Month.March, 2034));
         expectedHol.Add(new Date(1, Month.May, 2034));
         expectedHol.Add(new Date(5, Month.May, 2034));
         expectedHol.Add(new Date(25, Month.May, 2034));
         expectedHol.Add(new Date(6, Month.June, 2034));
         expectedHol.Add(new Date(17, Month.July, 2034));
         expectedHol.Add(new Date(15, Month.August, 2034));
         expectedHol.Add(new Date(26, Month.September, 2034));
         expectedHol.Add(new Date(27, Month.September, 2034));
         expectedHol.Add(new Date(28, Month.September, 2034));
         expectedHol.Add(new Date(3, Month.October, 2034));
         expectedHol.Add(new Date(9, Month.October, 2034));
         expectedHol.Add(new Date(25, Month.December, 2034));
         expectedHol.Add(new Date(29, Month.December, 2034));
         expectedHol.Add(new Date(1, Month.January, 2035));
         expectedHol.Add(new Date(7, Month.February, 2035));
         expectedHol.Add(new Date(8, Month.February, 2035));
         expectedHol.Add(new Date(9, Month.February, 2035));
         expectedHol.Add(new Date(1, Month.March, 2035));
         expectedHol.Add(new Date(1, Month.May, 2035));
         expectedHol.Add(new Date(7, Month.May, 2035));
         expectedHol.Add(new Date(15, Month.May, 2035));
         expectedHol.Add(new Date(6, Month.June, 2035));
         expectedHol.Add(new Date(17, Month.July, 2035));
         expectedHol.Add(new Date(15, Month.August, 2035));
         expectedHol.Add(new Date(17, Month.September, 2035));
         expectedHol.Add(new Date(18, Month.September, 2035));
         expectedHol.Add(new Date(3, Month.October, 2035));
         expectedHol.Add(new Date(9, Month.October, 2035));
         expectedHol.Add(new Date(25, Month.December, 2035));
         expectedHol.Add(new Date(31, Month.December, 2035));
         expectedHol.Add(new Date(1, Month.January, 2036));
         expectedHol.Add(new Date(28, Month.January, 2036));
         expectedHol.Add(new Date(29, Month.January, 2036));
         expectedHol.Add(new Date(30, Month.January, 2036));
         expectedHol.Add(new Date(3, Month.March, 2036));
         expectedHol.Add(new Date(1, Month.May, 2036));
         expectedHol.Add(new Date(5, Month.May, 2036));
         expectedHol.Add(new Date(6, Month.May, 2036));
         expectedHol.Add(new Date(6, Month.June, 2036));
         expectedHol.Add(new Date(17, Month.July, 2036));
         expectedHol.Add(new Date(15, Month.August, 2036));
         expectedHol.Add(new Date(3, Month.October, 2036));
         expectedHol.Add(new Date(6, Month.October, 2036));
         expectedHol.Add(new Date(7, Month.October, 2036));
         expectedHol.Add(new Date(9, Month.October, 2036));
         expectedHol.Add(new Date(25, Month.December, 2036));
         expectedHol.Add(new Date(31, Month.December, 2036));
         expectedHol.Add(new Date(1, Month.January, 2037));
         expectedHol.Add(new Date(16, Month.February, 2037));
         expectedHol.Add(new Date(17, Month.February, 2037));
         expectedHol.Add(new Date(2, Month.March, 2037));
         expectedHol.Add(new Date(1, Month.May, 2037));
         expectedHol.Add(new Date(5, Month.May, 2037));
         expectedHol.Add(new Date(22, Month.May, 2037));
         expectedHol.Add(new Date(17, Month.July, 2037));
         expectedHol.Add(new Date(17, Month.August, 2037));
         expectedHol.Add(new Date(23, Month.September, 2037));
         expectedHol.Add(new Date(24, Month.September, 2037));
         expectedHol.Add(new Date(25, Month.September, 2037));
         expectedHol.Add(new Date(5, Month.October, 2037));
         expectedHol.Add(new Date(9, Month.October, 2037));
         expectedHol.Add(new Date(25, Month.December, 2037));
         expectedHol.Add(new Date(31, Month.December, 2037));
         expectedHol.Add(new Date(1, Month.January, 2038));
         expectedHol.Add(new Date(3, Month.February, 2038));
         expectedHol.Add(new Date(4, Month.February, 2038));
         expectedHol.Add(new Date(5, Month.February, 2038));
         expectedHol.Add(new Date(1, Month.March, 2038));
         expectedHol.Add(new Date(3, Month.May, 2038));
         expectedHol.Add(new Date(5, Month.May, 2038));
         expectedHol.Add(new Date(11, Month.May, 2038));
         expectedHol.Add(new Date(19, Month.July, 2038));
         expectedHol.Add(new Date(16, Month.August, 2038));
         expectedHol.Add(new Date(13, Month.September, 2038));
         expectedHol.Add(new Date(14, Month.September, 2038));
         expectedHol.Add(new Date(15, Month.September, 2038));
         expectedHol.Add(new Date(4, Month.October, 2038));
         expectedHol.Add(new Date(11, Month.October, 2038));
         expectedHol.Add(new Date(27, Month.December, 2038));
         expectedHol.Add(new Date(31, Month.December, 2038));
         expectedHol.Add(new Date(24, Month.January, 2039));
         expectedHol.Add(new Date(25, Month.January, 2039));
         expectedHol.Add(new Date(26, Month.January, 2039));
         expectedHol.Add(new Date(1, Month.March, 2039));
         expectedHol.Add(new Date(2, Month.May, 2039));
         expectedHol.Add(new Date(3, Month.May, 2039));
         expectedHol.Add(new Date(5, Month.May, 2039));
         expectedHol.Add(new Date(6, Month.June, 2039));
         expectedHol.Add(new Date(18, Month.July, 2039));
         expectedHol.Add(new Date(15, Month.August, 2039));
         expectedHol.Add(new Date(3, Month.October, 2039));
         expectedHol.Add(new Date(4, Month.October, 2039));
         expectedHol.Add(new Date(5, Month.October, 2039));
         expectedHol.Add(new Date(10, Month.October, 2039));
         expectedHol.Add(new Date(26, Month.December, 2039));
         expectedHol.Add(new Date(30, Month.December, 2039));
         expectedHol.Add(new Date(13, Month.February, 2040));
         expectedHol.Add(new Date(14, Month.February, 2040));
         expectedHol.Add(new Date(1, Month.March, 2040));
         expectedHol.Add(new Date(1, Month.May, 2040));
         expectedHol.Add(new Date(7, Month.May, 2040));
         expectedHol.Add(new Date(18, Month.May, 2040));
         expectedHol.Add(new Date(6, Month.June, 2040));
         expectedHol.Add(new Date(17, Month.July, 2040));
         expectedHol.Add(new Date(15, Month.August, 2040));
         expectedHol.Add(new Date(20, Month.September, 2040));
         expectedHol.Add(new Date(21, Month.September, 2040));
         expectedHol.Add(new Date(3, Month.October, 2040));
         expectedHol.Add(new Date(9, Month.October, 2040));
         expectedHol.Add(new Date(25, Month.December, 2040));
         expectedHol.Add(new Date(31, Month.December, 2040));
         expectedHol.Add(new Date(1, Month.January, 2041));
         expectedHol.Add(new Date(31, Month.January, 2041));
         expectedHol.Add(new Date(1, Month.February, 2041));
         expectedHol.Add(new Date(1, Month.March, 2041));
         expectedHol.Add(new Date(1, Month.May, 2041));
         expectedHol.Add(new Date(6, Month.May, 2041));
         expectedHol.Add(new Date(7, Month.May, 2041));
         expectedHol.Add(new Date(6, Month.June, 2041));
         expectedHol.Add(new Date(17, Month.July, 2041));
         expectedHol.Add(new Date(15, Month.August, 2041));
         expectedHol.Add(new Date(9, Month.September, 2041));
         expectedHol.Add(new Date(10, Month.September, 2041));
         expectedHol.Add(new Date(11, Month.September, 2041));
         expectedHol.Add(new Date(3, Month.October, 2041));
         expectedHol.Add(new Date(9, Month.October, 2041));
         expectedHol.Add(new Date(25, Month.December, 2041));
         expectedHol.Add(new Date(31, Month.December, 2041));
         expectedHol.Add(new Date(1, Month.January, 2042));
         expectedHol.Add(new Date(21, Month.January, 2042));
         expectedHol.Add(new Date(22, Month.January, 2042));
         expectedHol.Add(new Date(23, Month.January, 2042));
         expectedHol.Add(new Date(3, Month.March, 2042));
         expectedHol.Add(new Date(1, Month.May, 2042));
         expectedHol.Add(new Date(5, Month.May, 2042));
         expectedHol.Add(new Date(26, Month.May, 2042));
         expectedHol.Add(new Date(6, Month.June, 2042));
         expectedHol.Add(new Date(17, Month.July, 2042));
         expectedHol.Add(new Date(15, Month.August, 2042));
         expectedHol.Add(new Date(29, Month.September, 2042));
         expectedHol.Add(new Date(30, Month.September, 2042));
         expectedHol.Add(new Date(3, Month.October, 2042));
         expectedHol.Add(new Date(9, Month.October, 2042));
         expectedHol.Add(new Date(25, Month.December, 2042));
         expectedHol.Add(new Date(31, Month.December, 2042));
         expectedHol.Add(new Date(1, Month.January, 2043));
         expectedHol.Add(new Date(9, Month.February, 2043));
         expectedHol.Add(new Date(10, Month.February, 2043));
         expectedHol.Add(new Date(11, Month.February, 2043));
         expectedHol.Add(new Date(2, Month.March, 2043));
         expectedHol.Add(new Date(1, Month.May, 2043));
         expectedHol.Add(new Date(5, Month.May, 2043));
         expectedHol.Add(new Date(18, Month.May, 2043));
         expectedHol.Add(new Date(17, Month.July, 2043));
         expectedHol.Add(new Date(17, Month.August, 2043));
         expectedHol.Add(new Date(16, Month.September, 2043));
         expectedHol.Add(new Date(17, Month.September, 2043));
         expectedHol.Add(new Date(18, Month.September, 2043));
         expectedHol.Add(new Date(5, Month.October, 2043));
         expectedHol.Add(new Date(9, Month.October, 2043));
         expectedHol.Add(new Date(25, Month.December, 2043));
         expectedHol.Add(new Date(31, Month.December, 2043));
         expectedHol.Add(new Date(1, Month.January, 2044));
         expectedHol.Add(new Date(29, Month.January, 2044));
         expectedHol.Add(new Date(1, Month.February, 2044));
         expectedHol.Add(new Date(1, Month.March, 2044));
         expectedHol.Add(new Date(2, Month.May, 2044));
         expectedHol.Add(new Date(5, Month.May, 2044));
         expectedHol.Add(new Date(6, Month.May, 2044));
         expectedHol.Add(new Date(6, Month.June, 2044));
         expectedHol.Add(new Date(18, Month.July, 2044));
         expectedHol.Add(new Date(15, Month.August, 2044));
         expectedHol.Add(new Date(3, Month.October, 2044));
         expectedHol.Add(new Date(4, Month.October, 2044));
         expectedHol.Add(new Date(5, Month.October, 2044));
         expectedHol.Add(new Date(6, Month.October, 2044));
         expectedHol.Add(new Date(10, Month.October, 2044));
         expectedHol.Add(new Date(26, Month.December, 2044));
         expectedHol.Add(new Date(30, Month.December, 2044));
         expectedHol.Add(new Date(16, Month.February, 2045));
         expectedHol.Add(new Date(17, Month.February, 2045));
         expectedHol.Add(new Date(1, Month.March, 2045));
         expectedHol.Add(new Date(1, Month.May, 2045));
         expectedHol.Add(new Date(5, Month.May, 2045));
         expectedHol.Add(new Date(24, Month.May, 2045));
         expectedHol.Add(new Date(6, Month.June, 2045));
         expectedHol.Add(new Date(17, Month.July, 2045));
         expectedHol.Add(new Date(15, Month.August, 2045));
         expectedHol.Add(new Date(25, Month.September, 2045));
         expectedHol.Add(new Date(26, Month.September, 2045));
         expectedHol.Add(new Date(27, Month.September, 2045));
         expectedHol.Add(new Date(3, Month.October, 2045));
         expectedHol.Add(new Date(9, Month.October, 2045));
         expectedHol.Add(new Date(25, Month.December, 2045));
         expectedHol.Add(new Date(29, Month.December, 2045));
         expectedHol.Add(new Date(1, Month.January, 2046));
         expectedHol.Add(new Date(5, Month.February, 2046));
         expectedHol.Add(new Date(6, Month.February, 2046));
         expectedHol.Add(new Date(7, Month.February, 2046));
         expectedHol.Add(new Date(1, Month.March, 2046));
         expectedHol.Add(new Date(1, Month.May, 2046));
         expectedHol.Add(new Date(7, Month.May, 2046));
         expectedHol.Add(new Date(14, Month.May, 2046));
         expectedHol.Add(new Date(6, Month.June, 2046));
         expectedHol.Add(new Date(17, Month.July, 2046));
         expectedHol.Add(new Date(15, Month.August, 2046));
         expectedHol.Add(new Date(14, Month.September, 2046));
         expectedHol.Add(new Date(17, Month.September, 2046));
         expectedHol.Add(new Date(3, Month.October, 2046));
         expectedHol.Add(new Date(9, Month.October, 2046));
         expectedHol.Add(new Date(25, Month.December, 2046));
         expectedHol.Add(new Date(31, Month.December, 2046));
         expectedHol.Add(new Date(1, Month.January, 2047));
         expectedHol.Add(new Date(25, Month.January, 2047));
         expectedHol.Add(new Date(28, Month.January, 2047));
         expectedHol.Add(new Date(1, Month.March, 2047));
         expectedHol.Add(new Date(1, Month.May, 2047));
         expectedHol.Add(new Date(2, Month.May, 2047));
         expectedHol.Add(new Date(6, Month.May, 2047));
         expectedHol.Add(new Date(6, Month.June, 2047));
         expectedHol.Add(new Date(17, Month.July, 2047));
         expectedHol.Add(new Date(15, Month.August, 2047));
         expectedHol.Add(new Date(3, Month.October, 2047));
         expectedHol.Add(new Date(4, Month.October, 2047));
         expectedHol.Add(new Date(7, Month.October, 2047));
         expectedHol.Add(new Date(9, Month.October, 2047));
         expectedHol.Add(new Date(25, Month.December, 2047));
         expectedHol.Add(new Date(31, Month.December, 2047));
         expectedHol.Add(new Date(1, Month.January, 2048));
         expectedHol.Add(new Date(13, Month.February, 2048));
         expectedHol.Add(new Date(14, Month.February, 2048));
         expectedHol.Add(new Date(2, Month.March, 2048));
         expectedHol.Add(new Date(1, Month.May, 2048));
         expectedHol.Add(new Date(5, Month.May, 2048));
         expectedHol.Add(new Date(20, Month.May, 2048));
         expectedHol.Add(new Date(17, Month.July, 2048));
         expectedHol.Add(new Date(17, Month.August, 2048));
         expectedHol.Add(new Date(21, Month.September, 2048));
         expectedHol.Add(new Date(22, Month.September, 2048));
         expectedHol.Add(new Date(23, Month.September, 2048));
         expectedHol.Add(new Date(5, Month.October, 2048));
         expectedHol.Add(new Date(9, Month.October, 2048));
         expectedHol.Add(new Date(25, Month.December, 2048));
         expectedHol.Add(new Date(31, Month.December, 2048));
         expectedHol.Add(new Date(1, Month.January, 2049));
         expectedHol.Add(new Date(1, Month.February, 2049));
         expectedHol.Add(new Date(2, Month.February, 2049));
         expectedHol.Add(new Date(3, Month.February, 2049));
         expectedHol.Add(new Date(1, Month.March, 2049));
         expectedHol.Add(new Date(3, Month.May, 2049));
         expectedHol.Add(new Date(5, Month.May, 2049));
         expectedHol.Add(new Date(10, Month.May, 2049));
         expectedHol.Add(new Date(19, Month.July, 2049));
         expectedHol.Add(new Date(16, Month.August, 2049));
         expectedHol.Add(new Date(10, Month.September, 2049));
         expectedHol.Add(new Date(13, Month.September, 2049));
         expectedHol.Add(new Date(4, Month.October, 2049));
         expectedHol.Add(new Date(11, Month.October, 2049));
         expectedHol.Add(new Date(27, Month.December, 2049));
         expectedHol.Add(new Date(31, Month.December, 2049));
         expectedHol.Add(new Date(24, Month.January, 2050));
         expectedHol.Add(new Date(25, Month.January, 2050));
         expectedHol.Add(new Date(1, Month.March, 2050));
         expectedHol.Add(new Date(2, Month.May, 2050));
         expectedHol.Add(new Date(5, Month.May, 2050));
         expectedHol.Add(new Date(30, Month.May, 2050));
         expectedHol.Add(new Date(6, Month.June, 2050));
         expectedHol.Add(new Date(18, Month.July, 2050));
         expectedHol.Add(new Date(15, Month.August, 2050));
         expectedHol.Add(new Date(29, Month.September, 2050));
         expectedHol.Add(new Date(30, Month.September, 2050));
         expectedHol.Add(new Date(3, Month.October, 2050));
         expectedHol.Add(new Date(10, Month.October, 2050));
         expectedHol.Add(new Date(26, Month.December, 2050));
         expectedHol.Add(new Date(30, Month.December, 2050));

         Calendar c = new SouthKorea(SouthKorea.Market.KRX);
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2004), new Date(31, Month.December, 2050));

         for (int i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i]
                            + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count
                         + " expected holidays, while there are " + hol.Count
                         + " calculated holidays");
      }

      [Fact]
      public void testChinaSSE()
      {
         // Testing China Shanghai Stock Exchange holiday list

         List<Date> expectedHol = new List<Date>();
         // China Shanghai Securities Exchange holiday list in the year 2014
         expectedHol.Add(new Date(1, Month.January, 2014));
         expectedHol.Add(new Date(31, Month.January, 2014));
         expectedHol.Add(new Date(3, Month.February, 2014));
         expectedHol.Add(new Date(4, Month.February, 2014));
         expectedHol.Add(new Date(5, Month.February, 2014));
         expectedHol.Add(new Date(6, Month.February, 2014));
         expectedHol.Add(new Date(7, Month.April, 2014));
         expectedHol.Add(new Date(1, Month.May, 2014));
         expectedHol.Add(new Date(2, Month.May, 2014));
         expectedHol.Add(new Date(2, Month.June, 2014));
         expectedHol.Add(new Date(8, Month.September, 2014));
         expectedHol.Add(new Date(1, Month.October, 2014));
         expectedHol.Add(new Date(2, Month.October, 2014));
         expectedHol.Add(new Date(3, Month.October, 2014));
         expectedHol.Add(new Date(6, Month.October, 2014));
         expectedHol.Add(new Date(7, Month.October, 2014));

         // China Shanghai Securities Exchange holiday list in the year 2015
         expectedHol.Add(new Date(1, Month.January, 2015));
         expectedHol.Add(new Date(2, Month.January, 2015));
         expectedHol.Add(new Date(18, Month.February, 2015));
         expectedHol.Add(new Date(19, Month.February, 2015));
         expectedHol.Add(new Date(20, Month.February, 2015));
         expectedHol.Add(new Date(23, Month.February, 2015));
         expectedHol.Add(new Date(24, Month.February, 2015));
         expectedHol.Add(new Date(6, Month.April, 2015));
         expectedHol.Add(new Date(1, Month.May, 2015));
         expectedHol.Add(new Date(22, Month.June, 2015));
         expectedHol.Add(new Date(3, Month.September, 2015));
         expectedHol.Add(new Date(4, Month.September, 2015));
         expectedHol.Add(new Date(1, Month.October, 2015));
         expectedHol.Add(new Date(2, Month.October, 2015));
         expectedHol.Add(new Date(5, Month.October, 2015));
         expectedHol.Add(new Date(6, Month.October, 2015));
         expectedHol.Add(new Date(7, Month.October, 2015));

         // China Shanghai Securities Exchange holiday list in the year 2016
         expectedHol.Add(new Date(1, Month.January, 2016));
         expectedHol.Add(new Date(8, Month.February, 2016));
         expectedHol.Add(new Date(9, Month.February, 2016));
         expectedHol.Add(new Date(10, Month.February, 2016));
         expectedHol.Add(new Date(11, Month.February, 2016));
         expectedHol.Add(new Date(12, Month.February, 2016));
         expectedHol.Add(new Date(4, Month.April, 2016));
         expectedHol.Add(new Date(2, Month.May, 2016));
         expectedHol.Add(new Date(9, Month.June, 2016));
         expectedHol.Add(new Date(10, Month.June, 2016));
         expectedHol.Add(new Date(15, Month.September, 2016));
         expectedHol.Add(new Date(16, Month.September, 2016));
         expectedHol.Add(new Date(3, Month.October, 2016));
         expectedHol.Add(new Date(4, Month.October, 2016));
         expectedHol.Add(new Date(5, Month.October, 2016));
         expectedHol.Add(new Date(6, Month.October, 2016));
         expectedHol.Add(new Date(7, Month.October, 2016));

         // China Shanghai Securities Exchange holiday list in the year 2017
         expectedHol.Add(new Date(2, Month.January, 2017));
         expectedHol.Add(new Date(27, Month.January, 2017));
         expectedHol.Add(new Date(30, Month.January, 2017));
         expectedHol.Add(new Date(31, Month.January, 2017));
         expectedHol.Add(new Date(1, Month.February, 2017));
         expectedHol.Add(new Date(2, Month.February, 2017));
         expectedHol.Add(new Date(3, Month.April, 2017));
         expectedHol.Add(new Date(4, Month.April, 2017));
         expectedHol.Add(new Date(1, Month.May, 2017));
         expectedHol.Add(new Date(29, Month.May, 2017));
         expectedHol.Add(new Date(30, Month.May, 2017));
         expectedHol.Add(new Date(2, Month.October, 2017));
         expectedHol.Add(new Date(3, Month.October, 2017));
         expectedHol.Add(new Date(4, Month.October, 2017));
         expectedHol.Add(new Date(5, Month.October, 2017));
         expectedHol.Add(new Date(6, Month.October, 2017));

         // China Shanghai Securities Exchange holiday list in the year 2018
         expectedHol.Add(new Date(1, Month.January, 2018));
         expectedHol.Add(new Date(15, Month.February, 2018));
         expectedHol.Add(new Date(16, Month.February, 2018));
         expectedHol.Add(new Date(19, Month.February, 2018));
         expectedHol.Add(new Date(20, Month.February, 2018));
         expectedHol.Add(new Date(21, Month.February, 2018));
         expectedHol.Add(new Date(5, Month.April, 2018));
         expectedHol.Add(new Date(6, Month.April, 2018));
         expectedHol.Add(new Date(30, Month.April, 2018));
         expectedHol.Add(new Date(1, Month.May, 2018));
         expectedHol.Add(new Date(18, Month.June, 2018));
         expectedHol.Add(new Date(24, Month.September, 2018));
         expectedHol.Add(new Date(1, Month.October, 2018));
         expectedHol.Add(new Date(2, Month.October, 2018));
         expectedHol.Add(new Date(3, Month.October, 2018));
         expectedHol.Add(new Date(4, Month.October, 2018));
         expectedHol.Add(new Date(5, Month.October, 2018));
         expectedHol.Add(new Date(31, Month.December, 2018));

         // China Shanghai Securities Exchange holiday list in the year 2019
         expectedHol.Add(new Date(1, Month.January, 2019));
         expectedHol.Add(new Date(4, Month.February, 2019));
         expectedHol.Add(new Date(5, Month.February, 2019));
         expectedHol.Add(new Date(6, Month.February, 2019));
         expectedHol.Add(new Date(7, Month.February, 2019));
         expectedHol.Add(new Date(8, Month.February, 2019));
         expectedHol.Add(new Date(5, Month.April, 2019));
         expectedHol.Add(new Date(1, Month.May, 2019));
         expectedHol.Add(new Date(2, Month.May, 2019));
         expectedHol.Add(new Date(3, Month.May, 2019));
         expectedHol.Add(new Date(7, Month.June, 2019));
         expectedHol.Add(new Date(13, Month.September, 2019));
         expectedHol.Add(new Date(1, Month.October, 2019));
         expectedHol.Add(new Date(2, Month.October, 2019));
         expectedHol.Add(new Date(3, Month.October, 2019));
         expectedHol.Add(new Date(4, Month.October, 2019));
         expectedHol.Add(new Date(7, Month.October, 2019));

         // China Shanghai Securities Exchange holiday list in the year 2020
         expectedHol.Add(new Date(1, Month.January, 2020));
         expectedHol.Add(new Date(24, Month.January, 2020));
         expectedHol.Add(new Date(27, Month.January, 2020));
         expectedHol.Add(new Date(28, Month.January, 2020));
         expectedHol.Add(new Date(29, Month.January, 2020));
         expectedHol.Add(new Date(30, Month.January, 2020));
         expectedHol.Add(new Date(31, Month.January, 2020));
         expectedHol.Add(new Date(6, Month.April, 2020));
         expectedHol.Add(new Date(1, Month.May, 2020));
         expectedHol.Add(new Date(4, Month.May, 2020));
         expectedHol.Add(new Date(5, Month.May, 2020));
         expectedHol.Add(new Date(25, Month.June, 2020));
         expectedHol.Add(new Date(26, Month.June, 2020));
         expectedHol.Add(new Date(1, Month.October, 2020));
         expectedHol.Add(new Date(2, Month.October, 2020));
         expectedHol.Add(new Date(5, Month.October, 2020));
         expectedHol.Add(new Date(6, Month.October, 2020));
         expectedHol.Add(new Date(7, Month.October, 2020));
         expectedHol.Add(new Date(8, Month.October, 2020));

         // China Shanghai Securities Exchange holiday list in the year 2021
         expectedHol.Add(new Date(1, Month.January, 2021));
         expectedHol.Add(new Date(11, Month.February, 2021));
         expectedHol.Add(new Date(12, Month.February, 2021));
         expectedHol.Add(new Date(15, Month.February, 2021));
         expectedHol.Add(new Date(16, Month.February, 2021));
         expectedHol.Add(new Date(17, Month.February, 2021));
         expectedHol.Add(new Date(5, Month.April, 2021));
         expectedHol.Add(new Date(3, Month.May, 2021));
         expectedHol.Add(new Date(4, Month.May, 2021));
         expectedHol.Add(new Date(5, Month.May, 2021));
         expectedHol.Add(new Date(14, Month.June, 2021));
         expectedHol.Add(new Date(20, Month.September, 2021));
         expectedHol.Add(new Date(21, Month.September, 2021));
         expectedHol.Add(new Date(1, Month.October, 2021));
         expectedHol.Add(new Date(4, Month.October, 2021));
         expectedHol.Add(new Date(5, Month.October, 2021));
         expectedHol.Add(new Date(6, Month.October, 2021));
         expectedHol.Add(new Date(7, Month.October, 2021));

         // China Shanghai Securities Exchange holiday list in the year 2022
         expectedHol.Add(new Date(3, Month.January, 2022));
         expectedHol.Add(new Date(31, Month.January, 2022));
         expectedHol.Add(new Date(1, Month.February, 2022));
         expectedHol.Add(new Date(2, Month.February, 2022));
         expectedHol.Add(new Date(3, Month.February, 2022));
         expectedHol.Add(new Date(4, Month.February, 2022));
         expectedHol.Add(new Date(4, Month.April, 2022));
         expectedHol.Add(new Date(5, Month.April, 2022));
         expectedHol.Add(new Date(2, Month.May, 2022));
         expectedHol.Add(new Date(3, Month.May, 2022));
         expectedHol.Add(new Date(4, Month.May, 2022));
         expectedHol.Add(new Date(3, Month.June, 2022));
         expectedHol.Add(new Date(12, Month.September, 2022));
         expectedHol.Add(new Date(3, Month.October, 2022));
         expectedHol.Add(new Date(4, Month.October, 2022));
         expectedHol.Add(new Date(5, Month.October, 2022));
         expectedHol.Add(new Date(6, Month.October, 2022));
         expectedHol.Add(new Date(7, Month.October, 2022));

         // China Shanghai Securities Exchange holiday list in the year 2023
         expectedHol.Add(new Date(2, Month.January, 2023));
         expectedHol.Add(new Date(23, Month.January, 2023));
         expectedHol.Add(new Date(24, Month.January, 2023));
         expectedHol.Add(new Date(25, Month.January, 2023));
         expectedHol.Add(new Date(26, Month.January, 2023));
         expectedHol.Add(new Date(27, Month.January, 2023));
         expectedHol.Add(new Date(5, Month.April, 2023));
         expectedHol.Add(new Date(1, Month.May, 2023));
         expectedHol.Add(new Date(2, Month.May, 2023));
         expectedHol.Add(new Date(3, Month.May, 2023));
         expectedHol.Add(new Date(22, Month.June, 2023));
         expectedHol.Add(new Date(23, Month.June, 2023));
         expectedHol.Add(new Date(29, Month.September, 2023));
         expectedHol.Add(new Date(2, Month.October, 2023));
         expectedHol.Add(new Date(3, Month.October, 2023));
         expectedHol.Add(new Date(4, Month.October, 2023));
         expectedHol.Add(new Date(5, Month.October, 2023));
         expectedHol.Add(new Date(6, Month.October, 2023));

         // China Shanghai Securities Exchange holiday list in the year 2024
         expectedHol.Add(new Date(1, Month.January, 2024));
         expectedHol.Add(new Date(9, Month.February, 2024));
         expectedHol.Add(new Date(12, Month.February, 2024));
         expectedHol.Add(new Date(13, Month.February, 2024));
         expectedHol.Add(new Date(14, Month.February, 2024));
         expectedHol.Add(new Date(15, Month.February, 2024));
         expectedHol.Add(new Date(16, Month.February, 2024));
         expectedHol.Add(new Date(4, Month.April, 2024));
         expectedHol.Add(new Date(5, Month.April, 2024));
         expectedHol.Add(new Date(1, Month.May, 2024));
         expectedHol.Add(new Date(2, Month.May, 2024));
         expectedHol.Add(new Date(3, Month.May, 2024));
         expectedHol.Add(new Date(10, Month.June, 2024));
         expectedHol.Add(new Date(16, Month.September, 2024));
         expectedHol.Add(new Date(17, Month.September, 2024));
         expectedHol.Add(new Date(1, Month.October, 2024));
         expectedHol.Add(new Date(2, Month.October, 2024));
         expectedHol.Add(new Date(3, Month.October, 2024));
         expectedHol.Add(new Date(4, Month.October, 2024));
         expectedHol.Add(new Date(7, Month.October, 2024));

         // China Shanghai Securities Exchange holiday list in the year 2025
         expectedHol.Add(new Date(1, Month.January, 2025));
         expectedHol.Add(new Date(28, Month.January, 2025));
         expectedHol.Add(new Date(29, Month.January, 2025));
         expectedHol.Add(new Date(30, Month.January, 2025));
         expectedHol.Add(new Date(31, Month.January, 2025));
         expectedHol.Add(new Date(3, Month.February, 2025));
         expectedHol.Add(new Date(4, Month.February, 2025));
         expectedHol.Add(new Date(4, Month.April, 2025));
         expectedHol.Add(new Date(1, Month.May, 2025));
         expectedHol.Add(new Date(2, Month.May, 2025));
         expectedHol.Add(new Date(5, Month.May, 2025));
         expectedHol.Add(new Date(2, Month.June, 2025));
         expectedHol.Add(new Date(1, Month.October, 2025));
         expectedHol.Add(new Date(2, Month.October, 2025));
         expectedHol.Add(new Date(3, Month.October, 2025));
         expectedHol.Add(new Date(6, Month.October, 2025));
         expectedHol.Add(new Date(7, Month.October, 2025));
         expectedHol.Add(new Date(8, Month.October, 2025));

         // China Shanghai Securities Exchange holiday list in the year 2026
         expectedHol.Add(new Date(1, Month.January, 2026));
         expectedHol.Add(new Date(2, Month.January, 2026));
         expectedHol.Add(new Date(16, Month.February, 2026));
         expectedHol.Add(new Date(17, Month.February, 2026));
         expectedHol.Add(new Date(18, Month.February, 2026));
         expectedHol.Add(new Date(19, Month.February, 2026));
         expectedHol.Add(new Date(20, Month.February, 2026));
         expectedHol.Add(new Date(23, Month.February, 2026));
         expectedHol.Add(new Date(6, Month.April, 2026));
         expectedHol.Add(new Date(1, Month.May, 2026));
         expectedHol.Add(new Date(4, Month.May, 2026));
         expectedHol.Add(new Date(5, Month.May, 2026));
         expectedHol.Add(new Date(19, Month.June, 2026));
         expectedHol.Add(new Date(25, Month.September, 2026));
         expectedHol.Add(new Date(1, Month.October, 2026));
         expectedHol.Add(new Date(2, Month.October, 2026));
         expectedHol.Add(new Date(5, Month.October, 2026));
         expectedHol.Add(new Date(6, Month.October, 2026));
         expectedHol.Add(new Date(7, Month.October, 2026));

         // China Shanghai Securities Exchange holiday list in the year 2027
         expectedHol.Add(new Date(1, Month.January, 2027));
         expectedHol.Add(new Date(5, Month.February, 2027));
         expectedHol.Add(new Date(8, Month.February, 2027));
         expectedHol.Add(new Date(9, Month.February, 2027));
         expectedHol.Add(new Date(10, Month.February, 2027));
         expectedHol.Add(new Date(11, Month.February, 2027));
         expectedHol.Add(new Date(12, Month.February, 2027));
         expectedHol.Add(new Date(5, Month.April, 2027));
         expectedHol.Add(new Date(3, Month.May, 2027));
         expectedHol.Add(new Date(4, Month.May, 2027));
         expectedHol.Add(new Date(5, Month.May, 2027));
         expectedHol.Add(new Date(9, Month.June, 2027));
         expectedHol.Add(new Date(15, Month.September, 2027));
         expectedHol.Add(new Date(1, Month.October, 2027));
         expectedHol.Add(new Date(4, Month.October, 2027));
         expectedHol.Add(new Date(5, Month.October, 2027));
         expectedHol.Add(new Date(6, Month.October, 2027));
         expectedHol.Add(new Date(7, Month.October, 2027));

         Calendar c = new China(China.Market.SSE);
         List<Date> hol = c.holidayList(new Date(1, Month.January, 2014),  new Date(31, Month.December, 2027));

         for (int i = 0; i < Math.Min(hol.Count, expectedHol.Count); i++)
         {
            if (hol[i] != expectedHol[i])
               QAssert.Fail("expected holiday was " + expectedHol[i]
                            + " while calculated holiday is " + hol[i]);
         }
         if (hol.Count != expectedHol.Count)
            QAssert.Fail("there were " + expectedHol.Count
                         + " expected holidays, while there are " + hol.Count
                         + " calculated holidays");
      }

      [Fact]
      public void testChinaIB()
      {
         // Testing China Inter Bank working weekends list
         List<Date> expectedWorkingWeekEnds = new List<Date>();
         // China Inter Bank working weekends list in the year 2014
         expectedWorkingWeekEnds.Add(new Date(26, Month.January, 2014));
         expectedWorkingWeekEnds.Add(new Date(8, Month.February, 2014));
         expectedWorkingWeekEnds.Add(new Date(4, Month.May, 2014));
         expectedWorkingWeekEnds.Add(new Date(28, Month.September, 2014));
         expectedWorkingWeekEnds.Add(new Date(11, Month.October, 2014));

         // China Inter Bank working weekends list in the year 2015
         expectedWorkingWeekEnds.Add(new Date(4, Month.January, 2015));
         expectedWorkingWeekEnds.Add(new Date(15, Month.February, 2015));
         expectedWorkingWeekEnds.Add(new Date(28, Month.February, 2015));
         expectedWorkingWeekEnds.Add(new Date(6, Month.September, 2015));
         expectedWorkingWeekEnds.Add(new Date(10, Month.October, 2015));

         // China Inter Bank working weekends list in the year 2016
         expectedWorkingWeekEnds.Add(new Date(6, Month.February, 2016));
         expectedWorkingWeekEnds.Add(new Date(14, Month.February, 2016));
         expectedWorkingWeekEnds.Add(new Date(12, Month.June, 2016));
         expectedWorkingWeekEnds.Add(new Date(18, Month.September, 2016));
         expectedWorkingWeekEnds.Add(new Date(8, Month.October, 2016));
         expectedWorkingWeekEnds.Add(new Date(9, Month.October, 2016));

         // China Inter Bank working weekends list in the year 2017
         expectedWorkingWeekEnds.Add(new Date(22, Month.January, 2017));
         expectedWorkingWeekEnds.Add(new Date(4, Month.February, 2017));
         expectedWorkingWeekEnds.Add(new Date(1, Month.April, 2017));
         expectedWorkingWeekEnds.Add(new Date(27, Month.May, 2017));
         expectedWorkingWeekEnds.Add(new Date(30, Month.September, 2017));

         // China Inter Bank working weekends list in the year 2018
         expectedWorkingWeekEnds.Add(new Date(11, Month.February, 2018));
         expectedWorkingWeekEnds.Add(new Date(24, Month.February, 2018));
         expectedWorkingWeekEnds.Add(new Date(8, Month.April, 2018));
         expectedWorkingWeekEnds.Add(new Date(28, Month.April, 2018));
         expectedWorkingWeekEnds.Add(new Date(29, Month.September, 2018));
         expectedWorkingWeekEnds.Add(new Date(30, Month.September, 2018));
         expectedWorkingWeekEnds.Add(new Date(29, Month.December, 2018));

         // China Inter Bank working weekends list in the year 2019
         expectedWorkingWeekEnds.Add(new Date(2, Month.February, 2019));
         expectedWorkingWeekEnds.Add(new Date(3, Month.February, 2019));
         expectedWorkingWeekEnds.Add(new Date(28, Month.April, 2019));
         expectedWorkingWeekEnds.Add(new Date(5, Month.May, 2019));
         expectedWorkingWeekEnds.Add(new Date(29, Month.September, 2019));
         expectedWorkingWeekEnds.Add(new Date(12, Month.October, 2019));

         // China Inter Bank working weekends list in the year 2020
         expectedWorkingWeekEnds.Add(new Date(19, Month.January, 2020));
         expectedWorkingWeekEnds.Add(new Date(26, Month.April, 2020));
         expectedWorkingWeekEnds.Add(new Date(9, Month.May, 2020));
         expectedWorkingWeekEnds.Add(new Date(28, Month.June, 2020));
         expectedWorkingWeekEnds.Add(new Date(27, Month.September, 2020));
         expectedWorkingWeekEnds.Add(new Date(10, Month.October, 2020));

         // China Inter Bank working weekends list in the year 2021
         expectedWorkingWeekEnds.Add(new Date(7, Month.February, 2021));
         expectedWorkingWeekEnds.Add(new Date(20, Month.February, 2021));
         expectedWorkingWeekEnds.Add(new Date(25, Month.April, 2021));
         expectedWorkingWeekEnds.Add(new Date(8, Month.May, 2021));
         expectedWorkingWeekEnds.Add(new Date(18, Month.September, 2021));
         expectedWorkingWeekEnds.Add(new Date(26, Month.September, 2021));
         expectedWorkingWeekEnds.Add(new Date(9, Month.October, 2021));

         // China Inter Bank working weekends list in the year 2022
         expectedWorkingWeekEnds.Add(new Date(29, Month.January, 2022));
         expectedWorkingWeekEnds.Add(new Date(30, Month.January, 2022));
         expectedWorkingWeekEnds.Add(new Date(2, Month.April, 2022));
         expectedWorkingWeekEnds.Add(new Date(24, Month.April, 2022));
         expectedWorkingWeekEnds.Add(new Date(7, Month.May, 2022));
         expectedWorkingWeekEnds.Add(new Date(8, Month.October, 2022));
         expectedWorkingWeekEnds.Add(new Date(9, Month.October, 2022));

         // China Inter Bank working weekends list in the year 2023
         expectedWorkingWeekEnds.Add(new Date(28, Month.January, 2023));
         expectedWorkingWeekEnds.Add(new Date(29, Month.January, 2023));
         expectedWorkingWeekEnds.Add(new Date(23, Month.April, 2023));
         expectedWorkingWeekEnds.Add(new Date(6, Month.May, 2023));
         expectedWorkingWeekEnds.Add(new Date(25, Month.June, 2023));
         expectedWorkingWeekEnds.Add(new Date(7, Month.October, 2023));
         expectedWorkingWeekEnds.Add(new Date(8, Month.October, 2023));

         // China Inter Bank working weekends list in the year 2024
         expectedWorkingWeekEnds.Add(new Date(4, Month.February, 2024));
         expectedWorkingWeekEnds.Add(new Date(18, Month.February, 2024));
         expectedWorkingWeekEnds.Add(new Date(7, Month.April, 2024));
         expectedWorkingWeekEnds.Add(new Date(28, Month.April, 2024));
         expectedWorkingWeekEnds.Add(new Date(11, Month.May, 2024));
         expectedWorkingWeekEnds.Add(new Date(14, Month.September, 2024));
         expectedWorkingWeekEnds.Add(new Date(29, Month.September, 2024));
         expectedWorkingWeekEnds.Add(new Date(12, Month.October, 2024));

         // China Inter Bank working weekends list in the year 2025
         expectedWorkingWeekEnds.Add(new Date(26, Month.January, 2025));
         expectedWorkingWeekEnds.Add(new Date(8, Month.February, 2025));
         expectedWorkingWeekEnds.Add(new Date(27, Month.April, 2025));
         expectedWorkingWeekEnds.Add(new Date(28, Month.September, 2025));
         expectedWorkingWeekEnds.Add(new Date(11, Month.October, 2025));

         // China Inter Bank working weekends list in the year 2026
         expectedWorkingWeekEnds.Add(new Date(4, Month.January, 2026));
         expectedWorkingWeekEnds.Add(new Date(14, Month.February, 2026));
         expectedWorkingWeekEnds.Add(new Date(28, Month.February, 2026));
         expectedWorkingWeekEnds.Add(new Date(9, Month.May, 2026));
         expectedWorkingWeekEnds.Add(new Date(20, Month.September, 2026));
         expectedWorkingWeekEnds.Add(new Date(10, Month.October, 2026));

         // China Inter Bank working weekends list in the year 2027
         expectedWorkingWeekEnds.Add(new Date(31, Month.January, 2027));
         expectedWorkingWeekEnds.Add(new Date(14, Month.February, 2027));
         expectedWorkingWeekEnds.Add(new Date(8, Month.May, 2027));
         expectedWorkingWeekEnds.Add(new Date(26, Month.September, 2027));
         expectedWorkingWeekEnds.Add(new Date(9, Month.October, 2027));

         Calendar c = new China(China.Market.IB);
         Date start = new Date(1, Month.Jan, 2014);
         Date end = new Date(31, Month.Dec, 2027);

         int k = 0;

         while (start <= end)
         {
            if (c.isBusinessDay(start) && c.isWeekend(start.DayOfWeek))
            {
               if (expectedWorkingWeekEnds[k] != start)
                  QAssert.Fail("expected working weekend was " + expectedWorkingWeekEnds[k]
                               + " while calculated working weekend is " + start);
               ++k;
            }
            ++start;
         }

         if (k != (expectedWorkingWeekEnds.Count))
            QAssert.Fail("there were " + expectedWorkingWeekEnds.Count
                         + " expected working weekends, while there are " + k
                         + " calculated holidays");
      }

      [Theory]
      [InlineData("2022-06-24", false, true)] // matarikiDay holiday
      [InlineData("2022-06-25", false, true)] // a sat
      [InlineData("2022-07-08", true, false)] // a business day 
      public void testNZIB_matarikiDay(string day, bool expectedIsBusinessDay, bool expectedIsHoliday)
      {
         // arrange
         var testDay = new Date(DateTime.Parse(day));

         var nzCalendar = new NewZealand();
         var isNzBusinessDay = nzCalendar.isBusinessDay(testDay);

         if (expectedIsBusinessDay != isNzBusinessDay)
            QAssert.Fail($"expectedIsBusinessDay is {expectedIsBusinessDay}, but the test result is {isNzBusinessDay}");

         var isHoliday = nzCalendar.isHoliday(testDay);
         if (expectedIsHoliday != isHoliday)
            QAssert.Fail($"expectedIsHoliday is {expectedIsHoliday}, but the test result is {isNzBusinessDay}");
      }

      [Fact]
      public void testEndOfMonth()
      {
         //BOOST_MESSAGE("Testing end-of-month calculation...");

         Calendar c = new TARGET(); // any calendar would be OK

         Date eom, counter = Date.minDate();
         Date last = Date.maxDate() - new Period(2, TimeUnit.Months);

         while (counter <= last)
         {
            eom = c.endOfMonth(counter);
            // check that eom is eom
            if (!c.isEndOfMonth(eom))
               QAssert.Fail("\n  "
                            + eom.weekday() + " " + eom
                            + " is not the last business day in "
                            + eom.month() + " " + eom.year()
                            + " according to " + c.name());
            // check that eom is in the same month as counter
            if (eom.month() != counter.month())
               QAssert.Fail("\n  "
                            + eom
                            + " is not in the same month as "
                            + counter);
            counter = counter + 1;
         }
      }

      [Fact]
      public void testBusinessDaysBetween()
      {

         // Testing calculation of business days between dates

         List<Date> testDates = new List<Date>();
         testDates.Add(new Date(1, Month.February, 2002));
         testDates.Add(new Date(4, Month.February, 2002));
         testDates.Add(new Date(16, Month.May, 2003));
         testDates.Add(new Date(17, Month.December, 2003));
         testDates.Add(new Date(17, Month.December, 2004));
         testDates.Add(new Date(19, Month.December, 2005));
         testDates.Add(new Date(2, Month.January, 2006));
         testDates.Add(new Date(13, Month.March, 2006));
         testDates.Add(new Date(15, Month.May, 2006));
         testDates.Add(new Date(17, Month.March, 2006));
         testDates.Add(new Date(15, Month.May, 2006));
         testDates.Add(new Date(26, Month.July, 2006));
         testDates.Add(new Date(26, Month.July, 2006));
         testDates.Add(new Date(27, Month.July, 2006));
         testDates.Add(new Date(29, Month.July, 2006));
         testDates.Add(new Date(29, Month.July, 2006));

         int[] expected =
         {
            1,
            321,
            152,
            251,
            252,
            10,
            48,
            42,
            -38,
            38,
            51,
            0,
            1,
            2,
            0
         };

         //exclude from, include to
         int[] expected_include_to =
         {
            1,
            321,
            152,
            251,
            252,
            10,
            48,
            42,
            -38,
            38,
            51,
            0,
            1,
            1,
            0
         };

         //include both from and to
         int[] expected_include_all =
         {
            2,
            322,
            153,
            252,
            253,
            11,
            49,
            43,
            -39,
            39,
            52,
            1,
            2,
            2,
            0
         };

         //exclude both from and to
         int[] expected_exclude_all =
         {
            0,
            320,
            151,
            250,
            251,
            9,
            47,
            41,
            -37,
            37,
            50,
            0,
            0,
            1,
            0
         };

         Calendar calendar = new Brazil();

         for (int i = 1; i < testDates.Count; i++)
         {
            int calculated = calendar.businessDaysBetween(testDates[i - 1], testDates[i]);
            if (calculated != expected[i - 1])
            {
               QAssert.Fail("from " + testDates[i - 1]
                            + " to " + testDates[i] + ":\n"
                            + "    calculated: " + calculated + "\n"
                            + "    expected:   " + expected[i - 1]);
            }
            calculated = calendar.businessDaysBetween(testDates[i - 1],
                                                      testDates[i], false, true);
            if (calculated != expected_include_to[i - 1])
            {
               QAssert.Fail("from " + testDates[i - 1] + " excluded"
                            + " to " + testDates[i] + " included:\n"
                            + "    calculated: " + calculated + "\n"
                            + "    expected:   " + expected_include_to[i - 1]);
            }

            calculated = calendar.businessDaysBetween(testDates[i - 1],
                                                      testDates[i], true, true);
            if (calculated != expected_include_all[i - 1])
            {
               QAssert.Fail("from " + testDates[i - 1] + " included"
                            + " to " + testDates[i] + " included:\n"
                            + "    calculated: " + calculated + "\n"
                            + "    expected:   " + expected_include_all[i - 1]);
            }

            calculated = calendar.businessDaysBetween(testDates[i - 1],
                                                      testDates[i], false, false);
            if (calculated != expected_exclude_all[i - 1])
            {
               QAssert.Fail("from " + testDates[i - 1] + " excluded"
                            + " to " + testDates[i] + " excluded:\n"
                            + "    calculated: " + calculated + "\n"
                            + "    expected:   " + expected_exclude_all[i - 1]);

            }
         }
      }

      [Fact]
      public void testBespokeCalendars()
      {

         // Testing bespoke calendars

         BespokeCalendar a1 = new BespokeCalendar();
         BespokeCalendar b1 = new BespokeCalendar();

         Date testDate1 = new Date(4, Month.October, 2008); // Saturday
         Date testDate2 = new Date(5, Month.October, 2008); // Sunday
         Date testDate3 = new Date(6, Month.October, 2008); // Monday
         Date testDate4 = new Date(7, Month.October, 2008); // Tuesday

         if (!a1.isBusinessDay(testDate1))
            QAssert.Fail(testDate1 + " erroneously detected as holiday");
         if (!a1.isBusinessDay(testDate2))
            QAssert.Fail(testDate2 + " erroneously detected as holiday");
         if (!a1.isBusinessDay(testDate3))
            QAssert.Fail(testDate3 + " erroneously detected as holiday");
         if (!a1.isBusinessDay(testDate4))
            QAssert.Fail(testDate4 + " erroneously detected as holiday");

         if (!b1.isBusinessDay(testDate1))
            QAssert.Fail(testDate1 + " erroneously detected as holiday");
         if (!b1.isBusinessDay(testDate2))
            QAssert.Fail(testDate2 + " erroneously detected as holiday");
         if (!b1.isBusinessDay(testDate3))
            QAssert.Fail(testDate3 + " erroneously detected as holiday");
         if (!b1.isBusinessDay(testDate4))
            QAssert.Fail(testDate4 + " erroneously detected as holiday");

         a1.addWeekend(DayOfWeek.Sunday);

         if (!a1.isBusinessDay(testDate1))
            QAssert.Fail(testDate1 + " erroneously detected as holiday");
         if (a1.isBusinessDay(testDate2))
            QAssert.Fail(testDate2 + " (Sunday) not detected as weekend");
         if (!a1.isBusinessDay(testDate3))
            QAssert.Fail(testDate3 + " erroneously detected as holiday");
         if (!a1.isBusinessDay(testDate4))
            QAssert.Fail(testDate4 + " erroneously detected as holiday");

         if (!b1.isBusinessDay(testDate1))
            QAssert.Fail(testDate1 + " erroneously detected as holiday");
         if (!b1.isBusinessDay(testDate2))
            QAssert.Fail(testDate2 + " erroneously detected as holiday");
         if (!b1.isBusinessDay(testDate3))
            QAssert.Fail(testDate3 + " erroneously detected as holiday");
         if (!b1.isBusinessDay(testDate4))
            QAssert.Fail(testDate4 + " erroneously detected as holiday");

         a1.addHoliday(testDate3);

         if (!a1.isBusinessDay(testDate1))
            QAssert.Fail(testDate1 + " erroneously detected as holiday");
         if (a1.isBusinessDay(testDate2))
            QAssert.Fail(testDate2 + " (Sunday) not detected as weekend");
         if (a1.isBusinessDay(testDate3))
            QAssert.Fail(testDate3 + " (marked as holiday) not detected");
         if (!a1.isBusinessDay(testDate4))
            QAssert.Fail(testDate4 + " erroneously detected as holiday");

         if (!b1.isBusinessDay(testDate1))
            QAssert.Fail(testDate1 + " erroneously detected as holiday");
         if (!b1.isBusinessDay(testDate2))
            QAssert.Fail(testDate2 + " erroneously detected as holiday");
         if (!b1.isBusinessDay(testDate3))
            QAssert.Fail(testDate3 + " erroneously detected as holiday");
         if (!b1.isBusinessDay(testDate4))
            QAssert.Fail(testDate4 + " erroneously detected as holiday");

         BespokeCalendar a2 = a1;  // linked to a1

         a2.addWeekend(DayOfWeek.Saturday);

         if (a1.isBusinessDay(testDate1))
            QAssert.Fail(testDate1 + " (Saturday) not detected as weekend");
         if (a1.isBusinessDay(testDate2))
            QAssert.Fail(testDate2 + " (Sunday) not detected as weekend");
         if (a1.isBusinessDay(testDate3))
            QAssert.Fail(testDate3 + " (marked as holiday) not detected");
         if (!a1.isBusinessDay(testDate4))
            QAssert.Fail(testDate4 + " erroneously detected as holiday");

         if (a2.isBusinessDay(testDate1))
            QAssert.Fail(testDate1 + " (Saturday) not detected as weekend");
         if (a2.isBusinessDay(testDate2))
            QAssert.Fail(testDate2 + " (Sunday) not detected as weekend");
         if (a2.isBusinessDay(testDate3))
            QAssert.Fail(testDate3 + " (marked as holiday) not detected");
         if (!a2.isBusinessDay(testDate4))
            QAssert.Fail(testDate4 + " erroneously detected as holiday");

         a2.addHoliday(testDate4);

         if (a1.isBusinessDay(testDate1))
            QAssert.Fail(testDate1 + " (Saturday) not detected as weekend");
         if (a1.isBusinessDay(testDate2))
            QAssert.Fail(testDate2 + " (Sunday) not detected as weekend");
         if (a1.isBusinessDay(testDate3))
            QAssert.Fail(testDate3 + " (marked as holiday) not detected");
         if (a1.isBusinessDay(testDate4))
            QAssert.Fail(testDate4 + " (marked as holiday) not detected");

         if (a2.isBusinessDay(testDate1))
            QAssert.Fail(testDate1 + " (Saturday) not detected as weekend");
         if (a2.isBusinessDay(testDate2))
            QAssert.Fail(testDate2 + " (Sunday) not detected as weekend");
         if (a2.isBusinessDay(testDate3))
            QAssert.Fail(testDate3 + " (marked as holiday) not detected");
         if (a2.isBusinessDay(testDate4))
            QAssert.Fail(testDate4 + " (marked as holiday) not detected");
      }

      [Fact]
      public void testStartOfMonth()
      {
         // Testing start-of-month calculation
         Calendar c = new TARGET(); // any calendar would be OK

         Date som, counter = new Date(Date.minDate() + new Period(2 , TimeUnit.Months));
         Date last = Date.maxDate();

         while (counter < last)
         {
            som = c.startOfMonth(counter);
            // check that som is som
            if (!c.isStartOfMonth(som))
               QAssert.Fail("\n  " + som.weekday() + " " + som + " is not the first business day in "
                            + som.month() + " " + som.year() + " according to " + c.name());
            // check that som is in the same month as counter
            if (som.month() != counter.month())
               QAssert.Fail("\n  " + som + " is not in the same month as " + counter);
            // Check that previous business day is in a different month
            if (c.advance(som, -1, TimeUnit.Days, BusinessDayConvention.Unadjusted).month() == som.month())
               QAssert.Fail("\n  " + c.advance(som, -1, TimeUnit.Days, BusinessDayConvention.Unadjusted)
                                   + " is in the same month as "
                                   + som);
            counter = counter + 1;
         }
      }

      [Fact]
      public void testMexicoInaugurationDay()
      {
         // Testing Mexican Inauguration Day holiday
         // The first five Inauguration Days 2024 and later
         var expectedHol = new[]
         {
            new Date(1, Month.Oct, 2024),
            new Date(1, Month.Oct, 2030),
            new Date(1, Month.Oct, 2036),
            new Date(1, Month.Oct, 2042),
            new Date(1, Month.Oct, 2048)
         };
         // Some years of non-Inaugurations
         var expectedWorkingDays = new[]
         {
            new Date(1, Month.Oct, 2018),
            new Date(1, Month.Oct, 2025),
            new Date(1, Month.Oct, 2026),
            new Date(1, Month.Oct, 2027),
            // 2028 falls on a weekend
            new Date(1, Month.Oct, 2029),
            new Date(1, Month.Oct, 2031),
            new Date(1, Month.Oct, 2032),
            // 2033 and 2034 fall on weekends
            new Date(1, Month.Oct, 2035)
         };

         Calendar mexico = new Mexico();
         foreach (var holiday in expectedHol)
         {
            if (!mexico.isHoliday(holiday)) {
               QAssert.Fail("Expected to have an Inauguration Day holiday in the Mexican calendar for date " + holiday);
            }
         }
         foreach (var workingDay in expectedWorkingDays)
         {
            if (!mexico.isBusinessDay(workingDay))
            {
               QAssert.Fail("Did not expect to have a holiday in the Mexican calendar for date " + workingDay);
            }
         }
      }

      [Theory]
      [InlineData("2021/12/31")]
      [InlineData("2022/12/30")]
      [InlineData("2023/04/07")]
      [InlineData("2023/05/26")]
      [InlineData("2023/07/03")]
      [InlineData("2023/11/24")]
      [InlineData("2023/12/22")]
      [InlineData("2023/12/29")]
      [InlineData("2024/03/28")]
      [InlineData("2024/05/24")]
      [InlineData("2024/07/03")]
      [InlineData("2024/11/29")]
      [InlineData("2024/12/24")]
      [InlineData("2024/12/31")]
      [InlineData("2026/04/03")]
      [InlineData("2026/05/22")]
      [InlineData("2026/07/02")]
      [InlineData("2026/11/27")]
      [InlineData("2026/12/24")]
      [InlineData("2026/12/31")]
      [InlineData("2027/03/25")]
      [InlineData("2027/05/28")]
      [InlineData("2027/07/02")]
      [InlineData("2027/11/26")]
      [InlineData("2027/12/23")]
      [InlineData("2027/12/31")]
      public void testUsGovernmentBondMarketEarlyClose(DateTime expectedEarlyClose)
      {
         Calendar c = new UnitedStates(UnitedStates.Market.GovernmentBond);
         QAssert.IsTrue(c.isEarlyClose(expectedEarlyClose));
      }

      [Theory]
      [InlineData(
         "2025/01/01",
         "2025/04/18",
         "2025/05/01",
         "2025/05/21",
         "2025/06/20",
         "2025/07/16",
         "2025/08/15",
         "2025/09/18",
         "2025/09/19",
         "2025/10/31",
         "2025/12/08",
         "2025/12/25",
         "2025/12/31"
         )]
      public void testChileCalendar2025(params String[] expectedHolidaysArray )
      {
         List<Date> expectedHolidays = expectedHolidaysArray.Select(x => new Date(DateTime.Parse(x))).ToList();
         Calendar chileCalendar = new Chile();

         List<Date> holidays = chileCalendar.holidayList(new Date(1, Month.Jan, 2025), new Date(31, Month.Dec, 2025))
            .Where(dt => dt.DayOfWeek != DayOfWeek.Saturday && dt.DayOfWeek != DayOfWeek.Sunday).ToList(); // Exclude Saturdays and Sundays

         for (int i = 0; i < Math.Min(expectedHolidays.Count, holidays.Count); i++)
         {
            if (holidays[i] != expectedHolidays[i])
               QAssert.Fail("expected holiday was " + expectedHolidays[i]
                                                    + " while calculated holiday is " + holidays[i]);
         }

         if (holidays.Count != expectedHolidays.Count)
            QAssert.Fail("there were " + expectedHolidays.Count
                                       + " expected holidays, while there are " + holidays.Count
                                       + " calculated holidays");

      }

      [Fact]
      public void testColombiaChiquinquiraHoliday2026()
      {
         Calendar colombia = new Colombia();

         // Feast is July 9; observed on the next Monday (or the same day if already Monday, per Ley Emiliani) from 2026 onward.
         QAssert.IsTrue(colombia.isBusinessDay(new Date(9, Month.July, 2026)));
         QAssert.IsFalse(colombia.isBusinessDay(new Date(13, Month.July, 2026)));
         QAssert.IsTrue(colombia.isBusinessDay(new Date(14, Month.July, 2026)));

         // Not observed before 2026.
         QAssert.IsTrue(colombia.isBusinessDay(new Date(14, Month.July, 2025)));
      }

      private static void checkNewCalendarHolidays(List<Date> calculated, List<Date> expected)
      {
         for (int i = 0; i < Math.Min(expected.Count, calculated.Count); i++)
         {
            if (calculated[i] != expected[i])
               QAssert.Fail("expected holiday was " + expected[i]
                            + " while calculated holiday is " + calculated[i]);
         }

         if (calculated.Count != expected.Count)
            QAssert.Fail("there were " + expected.Count
                         + " expected holidays, while there are " + calculated.Count
                         + " calculated holidays");
      }

      [Fact]
      public void testMalta()
      {
         var c = new Malta();
         QAssert.IsTrue(c.isWeekend(DayOfWeek.Saturday));
         QAssert.IsTrue(c.isWeekend(DayOfWeek.Sunday));
         QAssert.IsFalse(c.isWeekend(DayOfWeek.Friday));

         var expectedHol = new List<Date>
         {
            new Date(1, Month.January, 2024),
            new Date(2, Month.January, 2024),
            new Date(19, Month.March, 2024),
            new Date(29, Month.March, 2024),
            new Date(1, Month.April, 2024),
            new Date(1, Month.May, 2024),
            new Date(7, Month.June, 2024),
            new Date(15, Month.August, 2024),
            new Date(13, Month.December, 2024),
            new Date(24, Month.December, 2024),
            new Date(25, Month.December, 2024),
            new Date(26, Month.December, 2024),
            new Date(31, Month.December, 2024),

            new Date(1, Month.January, 2025),
            new Date(2, Month.January, 2025),
            new Date(10, Month.February, 2025),
            new Date(19, Month.March, 2025),
            new Date(31, Month.March, 2025),
            new Date(18, Month.April, 2025),
            new Date(21, Month.April, 2025),
            new Date(1, Month.May, 2025),
            new Date(15, Month.August, 2025),
            new Date(8, Month.September, 2025),
            new Date(8, Month.December, 2025),
            new Date(24, Month.December, 2025),
            new Date(25, Month.December, 2025),
            new Date(26, Month.December, 2025),
            new Date(31, Month.December, 2025),

            new Date(1, Month.January, 2026),
            new Date(2, Month.January, 2026),
            new Date(10, Month.February, 2026),
            new Date(19, Month.March, 2026),
            new Date(31, Month.March, 2026),
            new Date(3, Month.April, 2026),
            new Date(6, Month.April, 2026),
            new Date(1, Month.May, 2026),
            new Date(29, Month.June, 2026),
            new Date(8, Month.September, 2026),
            new Date(21, Month.September, 2026),
            new Date(8, Month.December, 2026),
            new Date(24, Month.December, 2026),
            new Date(25, Month.December, 2026),
            new Date(31, Month.December, 2026),

            new Date(1, Month.January, 2027),
            new Date(10, Month.February, 2027),
            new Date(19, Month.March, 2027),
            new Date(26, Month.March, 2027),
            new Date(29, Month.March, 2027),
            new Date(31, Month.March, 2027),
            new Date(7, Month.June, 2027),
            new Date(29, Month.June, 2027),
            new Date(8, Month.September, 2027),
            new Date(21, Month.September, 2027),
            new Date(8, Month.December, 2027),
            new Date(13, Month.December, 2027),
            new Date(24, Month.December, 2027),
            new Date(31, Month.December, 2027),
         };

         checkNewCalendarHolidays(c.holidayList(new Date(1, Month.January, 2024), new Date(31, Month.December, 2027)), expectedHol);
      }

      [Fact]
      public void testMontenegro()
      {
         Calendar c = new Montenegro();
         var expectedHol = new List<Date>
         {
            new Date(1, Month.January, 2026),
            new Date(2, Month.January, 2026),
            new Date(1, Month.May, 2026),
            new Date(21, Month.May, 2026),
            new Date(22, Month.May, 2026),
            new Date(13, Month.July, 2026),
            new Date(14, Month.July, 2026),
            new Date(13, Month.November, 2026),

            new Date(1, Month.January, 2027),
            new Date(21, Month.May, 2027),
            new Date(13, Month.July, 2027),
            new Date(14, Month.July, 2027),
         };

         checkNewCalendarHolidays(c.holidayList(new Date(1, Month.January, 2026), new Date(31, Month.December, 2027)), expectedHol);
      }

      [Fact]
      public void testNorthMacedonia()
      {
         Calendar c = new NorthMacedonia();
         var expectedHol = new List<Date>
         {
            new Date(1, Month.January, 2026),
            new Date(7, Month.January, 2026),
            new Date(20, Month.March, 2026),
            new Date(13, Month.April, 2026),
            new Date(1, Month.May, 2026),
            new Date(27, Month.May, 2026),
            new Date(8, Month.September, 2026),
            new Date(23, Month.October, 2026),
            new Date(8, Month.December, 2026),

            new Date(1, Month.January, 2027),
            new Date(7, Month.January, 2027),
            new Date(10, Month.March, 2027),
            new Date(3, Month.May, 2027),
            new Date(17, Month.May, 2027),
            new Date(24, Month.May, 2027),
            new Date(2, Month.August, 2027),
            new Date(8, Month.September, 2027),
            new Date(11, Month.October, 2027),
            new Date(8, Month.December, 2027),
         };

         checkNewCalendarHolidays(c.holidayList(new Date(1, Month.January, 2026), new Date(31, Month.December, 2027)), expectedHol);
      }

      [Fact]
      public void testSerbia()
      {
         Calendar c = new Serbia();
         var expectedHol = new List<Date>
         {
            new Date(1, Month.January, 2024),
            new Date(2, Month.January, 2024),
            new Date(15, Month.February, 2024),
            new Date(16, Month.February, 2024),
            new Date(1, Month.May, 2024),
            new Date(2, Month.May, 2024),
            new Date(3, Month.May, 2024),
            new Date(6, Month.May, 2024),
            new Date(11, Month.November, 2024),
            new Date(31, Month.December, 2024),

            new Date(1, Month.January, 2025),
            new Date(2, Month.January, 2025),
            new Date(7, Month.January, 2025),
            new Date(17, Month.February, 2025),
            new Date(18, Month.April, 2025),
            new Date(21, Month.April, 2025),
            new Date(1, Month.May, 2025),
            new Date(2, Month.May, 2025),
            new Date(11, Month.November, 2025),
            new Date(31, Month.December, 2025),

            new Date(1, Month.January, 2026),
            new Date(2, Month.January, 2026),
            new Date(7, Month.January, 2026),
            new Date(16, Month.February, 2026),
            new Date(17, Month.February, 2026),
            new Date(10, Month.April, 2026),
            new Date(13, Month.April, 2026),
            new Date(1, Month.May, 2026),
            new Date(11, Month.November, 2026),
            new Date(31, Month.December, 2026),

            new Date(1, Month.January, 2027),
            new Date(7, Month.January, 2027),
            new Date(15, Month.February, 2027),
            new Date(16, Month.February, 2027),
            new Date(30, Month.April, 2027),
            new Date(3, Month.May, 2027),
            new Date(4, Month.May, 2027),
            new Date(11, Month.November, 2027),
            new Date(31, Month.December, 2027),
         };

         checkNewCalendarHolidays(c.holidayList(new Date(1, Month.January, 2024), new Date(31, Month.December, 2027)), expectedHol);

         // holidays on a Sunday moved to the first following working day
         QAssert.IsTrue(c.isHoliday(new Date(3, Month.May, 2016)));
         QAssert.IsTrue(c.isHoliday(new Date(3, Month.January, 2017)));
         QAssert.IsTrue(c.isHoliday(new Date(12, Month.November, 2018)));
         QAssert.IsTrue(c.isHoliday(new Date(3, Month.January, 2022)));
         QAssert.IsTrue(c.isHoliday(new Date(3, Month.May, 2022)));
         QAssert.IsTrue(c.isHoliday(new Date(3, Month.January, 2023)));
      }

      [Fact]
      public void testSlovenia()
      {
         Calendar c = new Slovenia();
         var expectedHol = new List<Date>
         {
            new Date(2, Month.January, 2023),
            new Date(8, Month.February, 2023),
            new Date(7, Month.April, 2023),
            new Date(10, Month.April, 2023),
            new Date(27, Month.April, 2023),
            new Date(1, Month.May, 2023),
            new Date(2, Month.May, 2023),
            new Date(14, Month.August, 2023),
            new Date(15, Month.August, 2023),
            new Date(31, Month.October, 2023),
            new Date(1, Month.November, 2023),
            new Date(25, Month.December, 2023),
            new Date(26, Month.December, 2023),

            new Date(1, Month.January, 2024),
            new Date(2, Month.January, 2024),
            new Date(8, Month.February, 2024),
            new Date(29, Month.March, 2024),
            new Date(1, Month.April, 2024),
            new Date(1, Month.May, 2024),
            new Date(2, Month.May, 2024),
            new Date(25, Month.June, 2024),
            new Date(15, Month.August, 2024),
            new Date(31, Month.October, 2024),
            new Date(1, Month.November, 2024),
            new Date(24, Month.December, 2024),
            new Date(25, Month.December, 2024),
            new Date(26, Month.December, 2024),
            new Date(31, Month.December, 2024),

            new Date(1, Month.January, 2025),
            new Date(2, Month.January, 2025),
            new Date(18, Month.April, 2025),
            new Date(21, Month.April, 2025),
            new Date(1, Month.May, 2025),
            new Date(2, Month.May, 2025),
            new Date(25, Month.June, 2025),
            new Date(15, Month.August, 2025),
            new Date(31, Month.October, 2025),
            new Date(24, Month.December, 2025),
            new Date(25, Month.December, 2025),
            new Date(26, Month.December, 2025),
            new Date(31, Month.December, 2025),

            new Date(1, Month.January, 2026),
            new Date(2, Month.January, 2026),
            new Date(3, Month.April, 2026),
            new Date(6, Month.April, 2026),
            new Date(27, Month.April, 2026),
            new Date(1, Month.May, 2026),
            new Date(25, Month.June, 2026),
            new Date(24, Month.December, 2026),
            new Date(25, Month.December, 2026),
            new Date(31, Month.December, 2026),

            new Date(1, Month.January, 2027),
            new Date(8, Month.February, 2027),
            new Date(26, Month.March, 2027),
            new Date(29, Month.March, 2027),
            new Date(27, Month.April, 2027),
            new Date(25, Month.June, 2027),
            new Date(1, Month.November, 2027),
            new Date(24, Month.December, 2027),
            new Date(31, Month.December, 2027),
         };

         checkNewCalendarHolidays(c.holidayList(new Date(1, Month.January, 2023), new Date(31, Month.December, 2027)), expectedHol);
      }

      [Fact]
      public void testCroatia()
      {
         Calendar c = new Croatia();
         var expectedHol = new List<Date>
         {
            new Date(1, Month.January, 2024),
            new Date(29, Month.March, 2024),
            new Date(1, Month.April, 2024),
            new Date(17, Month.April, 2024),
            new Date(1, Month.May, 2024),
            new Date(30, Month.May, 2024),
            new Date(5, Month.August, 2024),
            new Date(15, Month.August, 2024),
            new Date(1, Month.November, 2024),
            new Date(18, Month.November, 2024),
            new Date(24, Month.December, 2024),
            new Date(25, Month.December, 2024),
            new Date(26, Month.December, 2024),
            new Date(31, Month.December, 2024),

            new Date(1, Month.January, 2025),
            new Date(6, Month.January, 2025),
            new Date(18, Month.April, 2025),
            new Date(21, Month.April, 2025),
            new Date(1, Month.May, 2025),
            new Date(30, Month.May, 2025),
            new Date(19, Month.June, 2025),
            new Date(5, Month.August, 2025),
            new Date(15, Month.August, 2025),
            new Date(18, Month.November, 2025),
            new Date(24, Month.December, 2025),
            new Date(25, Month.December, 2025),
            new Date(26, Month.December, 2025),
            new Date(31, Month.December, 2025),

            new Date(1, Month.January, 2026),
            new Date(6, Month.January, 2026),
            new Date(3, Month.April, 2026),
            new Date(6, Month.April, 2026),
            new Date(1, Month.May, 2026),
            new Date(4, Month.June, 2026),
            new Date(22, Month.June, 2026),
            new Date(5, Month.August, 2026),
            new Date(18, Month.November, 2026),
            new Date(24, Month.December, 2026),
            new Date(25, Month.December, 2026),
            new Date(31, Month.December, 2026),

            new Date(1, Month.January, 2027),
            new Date(6, Month.January, 2027),
            new Date(26, Month.March, 2027),
            new Date(29, Month.March, 2027),
            new Date(27, Month.May, 2027),
            new Date(22, Month.June, 2027),
            new Date(5, Month.August, 2027),
            new Date(1, Month.November, 2027),
            new Date(18, Month.November, 2027),
            new Date(24, Month.December, 2027),
            new Date(31, Month.December, 2027),
         };

         checkNewCalendarHolidays(c.holidayList(new Date(1, Month.January, 2024), new Date(31, Month.December, 2027)), expectedHol);
      }

      [Fact]
      public void testUzbekistan()
      {
         Calendar c = new Uzbekistan();
         var expectedHol = new List<Date>
         {
            new Date(1, Month.January, 2026),
            new Date(20, Month.March, 2026),
            new Date(27, Month.May, 2026),
            new Date(1, Month.September, 2026),
            new Date(1, Month.October, 2026),
            new Date(8, Month.December, 2026),

            new Date(1, Month.January, 2027),
            new Date(8, Month.March, 2027),
            new Date(10, Month.March, 2027),
            new Date(17, Month.May, 2027),
            new Date(1, Month.September, 2027),
            new Date(1, Month.October, 2027),
            new Date(8, Month.December, 2027),
         };

         checkNewCalendarHolidays(c.holidayList(new Date(1, Month.January, 2026), new Date(31, Month.December, 2027)), expectedHol);
      }

      [Fact]
      public void testNorthMacedoniaRamazanBajram()
      {
         Calendar c = new NorthMacedonia();

         QAssert.IsTrue(c.isHoliday(new Date(20, Month.March, 2026)));
         QAssert.IsTrue(c.isHoliday(new Date(10, Month.March, 2027)));
         QAssert.IsTrue(c.isHoliday(new Date(27, Month.February, 2028)));
         QAssert.IsTrue(c.isHoliday(new Date(15, Month.February, 2029)));
         QAssert.IsTrue(c.isHoliday(new Date(5, Month.February, 2030)));
         QAssert.IsTrue(c.isHoliday(new Date(25, Month.January, 2031)));
         QAssert.IsTrue(c.isHoliday(new Date(14, Month.January, 2032)));
         QAssert.IsTrue(c.isHoliday(new Date(2, Month.January, 2033)));
         QAssert.IsTrue(c.isHoliday(new Date(23, Month.December, 2033)));
         QAssert.IsTrue(c.isHoliday(new Date(12, Month.December, 2034)));
         QAssert.IsTrue(c.isHoliday(new Date(1, Month.December, 2035)));
         QAssert.IsTrue(c.isHoliday(new Date(19, Month.November, 2036)));
      }

      [Fact]
      public void testNorthMacedoniaKurbanBajram()
      {
         Calendar c = new NorthMacedonia();

         QAssert.IsTrue(c.isHoliday(new Date(27, Month.May, 2026)));
         QAssert.IsTrue(c.isHoliday(new Date(17, Month.May, 2027)));
         QAssert.IsTrue(c.isHoliday(new Date(5, Month.May, 2028)));
         QAssert.IsTrue(c.isHoliday(new Date(24, Month.April, 2029)));
         QAssert.IsTrue(c.isHoliday(new Date(13, Month.April, 2030)));
         QAssert.IsTrue(c.isHoliday(new Date(3, Month.April, 2031)));
         QAssert.IsTrue(c.isHoliday(new Date(22, Month.March, 2032)));
         QAssert.IsTrue(c.isHoliday(new Date(11, Month.March, 2033)));
         QAssert.IsTrue(c.isHoliday(new Date(28, Month.February, 2034)));
         QAssert.IsTrue(c.isHoliday(new Date(18, Month.February, 2035)));
         QAssert.IsTrue(c.isHoliday(new Date(7, Month.February, 2036)));
         QAssert.IsTrue(c.isHoliday(new Date(27, Month.January, 2037)));
         QAssert.IsTrue(c.isHoliday(new Date(16, Month.January, 2038)));
         QAssert.IsTrue(c.isHoliday(new Date(5, Month.January, 2039)));
         QAssert.IsTrue(c.isHoliday(new Date(26, Month.December, 2039)));
         QAssert.IsTrue(c.isHoliday(new Date(15, Month.December, 2040)));
      }

      [Fact]
      public void testUzbekistanRamazonHayit()
      {
         Calendar c = new Uzbekistan();

         QAssert.IsTrue(c.isHoliday(new Date(20, Month.March, 2026)));
         QAssert.IsTrue(c.isHoliday(new Date(10, Month.March, 2027)));
         QAssert.IsTrue(c.isHoliday(new Date(27, Month.February, 2028)));
         QAssert.IsTrue(c.isHoliday(new Date(15, Month.February, 2029)));
         QAssert.IsTrue(c.isHoliday(new Date(5, Month.February, 2030)));
         QAssert.IsTrue(c.isHoliday(new Date(25, Month.January, 2031)));
         QAssert.IsTrue(c.isHoliday(new Date(14, Month.January, 2032)));
         QAssert.IsTrue(c.isHoliday(new Date(2, Month.January, 2033)));
         QAssert.IsTrue(c.isHoliday(new Date(23, Month.December, 2033)));
         QAssert.IsTrue(c.isHoliday(new Date(12, Month.December, 2034)));
         QAssert.IsTrue(c.isHoliday(new Date(1, Month.December, 2035)));
         QAssert.IsTrue(c.isHoliday(new Date(19, Month.November, 2036)));
      }

      [Fact]
      public void testUzbekistanQurbonHayit()
      {
         Calendar c = new Uzbekistan();

         QAssert.IsTrue(c.isHoliday(new Date(27, Month.May, 2026)));
         QAssert.IsTrue(c.isHoliday(new Date(17, Month.May, 2027)));
         QAssert.IsTrue(c.isHoliday(new Date(5, Month.May, 2028)));
         QAssert.IsTrue(c.isHoliday(new Date(24, Month.April, 2029)));
         QAssert.IsTrue(c.isHoliday(new Date(13, Month.April, 2030)));
         QAssert.IsTrue(c.isHoliday(new Date(3, Month.April, 2031)));
         QAssert.IsTrue(c.isHoliday(new Date(22, Month.March, 2032)));
         QAssert.IsTrue(c.isHoliday(new Date(11, Month.March, 2033)));
         QAssert.IsTrue(c.isHoliday(new Date(28, Month.February, 2034)));
         QAssert.IsTrue(c.isHoliday(new Date(18, Month.February, 2035)));
         QAssert.IsTrue(c.isHoliday(new Date(7, Month.February, 2036)));
         QAssert.IsTrue(c.isHoliday(new Date(27, Month.January, 2037)));
         QAssert.IsTrue(c.isHoliday(new Date(16, Month.January, 2038)));
         QAssert.IsTrue(c.isHoliday(new Date(5, Month.January, 2039)));
         QAssert.IsTrue(c.isHoliday(new Date(26, Month.December, 2039)));
         QAssert.IsTrue(c.isHoliday(new Date(15, Month.December, 2040)));
      }

      [Fact]
      public void testItalySettlement()
      {
         // Testing Italian settlement holiday list
         Calendar c = new Italy(Italy.Market.Settlement);

         var expectedHol = new List<Date>
         {
            new Date(1, Month.January, 2002),
            new Date(1, Month.April, 2002),
            new Date(25, Month.April, 2002),
            new Date(1, Month.May, 2002),
            new Date(15, Month.August, 2002),
            new Date(1, Month.November, 2002),
            new Date(25, Month.December, 2002),
            new Date(26, Month.December, 2002),

            new Date(1, Month.January, 2003),
            new Date(6, Month.January, 2003),
            new Date(21, Month.April, 2003),
            new Date(25, Month.April, 2003),
            new Date(1, Month.May, 2003),
            new Date(2, Month.June, 2003),
            new Date(15, Month.August, 2003),
            new Date(8, Month.December, 2003),
            new Date(25, Month.December, 2003),
            new Date(26, Month.December, 2003),

            new Date(1, Month.January, 2004),
            new Date(6, Month.January, 2004),
            new Date(12, Month.April, 2004),
            new Date(2, Month.June, 2004),
            new Date(1, Month.November, 2004),
            new Date(8, Month.December, 2004)
         };
         Assert.Equal(expectedHol, c.holidayList(new Date(1, Month.January, 2002), new Date(31, Month.December, 2004)));

         expectedHol = new List<Date>
         {
            new Date(1, Month.January, 1999),
            new Date(6, Month.January, 1999),
            new Date(5, Month.April, 1999),
            new Date(1, Month.November, 1999),
            new Date(8, Month.December, 1999),
            new Date(31, Month.December, 1999)
         };
         Assert.Equal(expectedHol, c.holidayList(new Date(1, Month.January, 1999), new Date(31, Month.December, 1999)));

         // Saint Francis of Assisi is a public holiday since 2026
         expectedHol = new List<Date>
         {
            new Date(6, Month.January, 2028),
            new Date(17, Month.April, 2028),
            new Date(25, Month.April, 2028),
            new Date(1, Month.May, 2028),
            new Date(2, Month.June, 2028),
            new Date(15, Month.August, 2028),
            new Date(4, Month.October, 2028),
            new Date(1, Month.November, 2028),
            new Date(8, Month.December, 2028),
            new Date(25, Month.December, 2028),
            new Date(26, Month.December, 2028)
         };
         Assert.Equal(expectedHol, c.holidayList(new Date(1, Month.January, 2028), new Date(31, Month.December, 2028)));

         Calendar exchange = new Italy(Italy.Market.Exchange);
         var republicDay = new Date(2, Month.June, 2025);
         Assert.True(c.isHoliday(republicDay));
         Assert.True(exchange.isBusinessDay(republicDay));
      }

      [Fact]
      public void testRussia()
      {
         // Testing Russia holiday list
         var expectedHol = new List<Date>
         {
            // exhaustive holiday list for the year 2012
            new Date(1, Month.January, 2012),
            new Date(2, Month.January, 2012),
            new Date(7, Month.January, 2012),
            new Date(8, Month.January, 2012),
            new Date(14, Month.January, 2012),
            new Date(15, Month.January, 2012),
            new Date(21, Month.January, 2012),
            new Date(22, Month.January, 2012),
            new Date(28, Month.January, 2012),
            new Date(29, Month.January, 2012),
            new Date(4, Month.February, 2012),
            new Date(5, Month.February, 2012),
            new Date(11, Month.February, 2012),
            new Date(12, Month.February, 2012),
            new Date(18, Month.February, 2012),
            new Date(19, Month.February, 2012),
            new Date(23, Month.February, 2012),
            new Date(25, Month.February, 2012),
            new Date(26, Month.February, 2012),
            new Date(3, Month.March, 2012),
            new Date(4, Month.March, 2012),
            new Date(8, Month.March, 2012),
            new Date(9, Month.March, 2012),
            new Date(10, Month.March, 2012),
            new Date(17, Month.March, 2012),
            new Date(18, Month.March, 2012),
            new Date(24, Month.March, 2012),
            new Date(25, Month.March, 2012),
            new Date(31, Month.March, 2012),
            new Date(1, Month.April, 2012),
            new Date(7, Month.April, 2012),
            new Date(8, Month.April, 2012),
            new Date(14, Month.April, 2012),
            new Date(15, Month.April, 2012),
            new Date(21, Month.April, 2012),
            new Date(22, Month.April, 2012),
            new Date(29, Month.April, 2012),
            new Date(30, Month.April, 2012),
            new Date(1, Month.May, 2012),
            new Date(6, Month.May, 2012),
            new Date(9, Month.May, 2012),
            new Date(13, Month.May, 2012),
            new Date(19, Month.May, 2012),
            new Date(20, Month.May, 2012),
            new Date(26, Month.May, 2012),
            new Date(27, Month.May, 2012),
            new Date(2, Month.June, 2012),
            new Date(3, Month.June, 2012),
            new Date(10, Month.June, 2012),
            new Date(11, Month.June, 2012),
            new Date(12, Month.June, 2012),
            new Date(16, Month.June, 2012),
            new Date(17, Month.June, 2012),
            new Date(23, Month.June, 2012),
            new Date(24, Month.June, 2012),
            new Date(30, Month.June, 2012),
            new Date(1, Month.July, 2012),
            new Date(7, Month.July, 2012),
            new Date(8, Month.July, 2012),
            new Date(14, Month.July, 2012),
            new Date(15, Month.July, 2012),
            new Date(21, Month.July, 2012),
            new Date(22, Month.July, 2012),
            new Date(28, Month.July, 2012),
            new Date(29, Month.July, 2012),
            new Date(4, Month.August, 2012),
            new Date(5, Month.August, 2012),
            new Date(11, Month.August, 2012),
            new Date(12, Month.August, 2012),
            new Date(18, Month.August, 2012),
            new Date(19, Month.August, 2012),
            new Date(25, Month.August, 2012),
            new Date(26, Month.August, 2012),
            new Date(1, Month.September, 2012),
            new Date(2, Month.September, 2012),
            new Date(8, Month.September, 2012),
            new Date(9, Month.September, 2012),
            new Date(15, Month.September, 2012),
            new Date(16, Month.September, 2012),
            new Date(22, Month.September, 2012),
            new Date(23, Month.September, 2012),
            new Date(29, Month.September, 2012),
            new Date(30, Month.September, 2012),
            new Date(6, Month.October, 2012),
            new Date(7, Month.October, 2012),
            new Date(13, Month.October, 2012),
            new Date(14, Month.October, 2012),
            new Date(20, Month.October, 2012),
            new Date(21, Month.October, 2012),
            new Date(27, Month.October, 2012),
            new Date(28, Month.October, 2012),
            new Date(3, Month.November, 2012),
            new Date(4, Month.November, 2012),
            new Date(5, Month.November, 2012),
            new Date(10, Month.November, 2012),
            new Date(11, Month.November, 2012),
            new Date(17, Month.November, 2012),
            new Date(18, Month.November, 2012),
            new Date(24, Month.November, 2012),
            new Date(25, Month.November, 2012),
            new Date(1, Month.December, 2012),
            new Date(2, Month.December, 2012),
            new Date(8, Month.December, 2012),
            new Date(9, Month.December, 2012),
            new Date(15, Month.December, 2012),
            new Date(16, Month.December, 2012),
            new Date(22, Month.December, 2012),
            new Date(23, Month.December, 2012),
            new Date(29, Month.December, 2012),
            new Date(30, Month.December, 2012),
            new Date(31, Month.December, 2012),

            // exhaustive holiday list for the year 2013
            new Date(1, Month.January, 2013),
            new Date(2, Month.January, 2013),
            new Date(3, Month.January, 2013),
            new Date(4, Month.January, 2013),
            new Date(5, Month.January, 2013),
            new Date(6, Month.January, 2013),
            new Date(7, Month.January, 2013),
            new Date(12, Month.January, 2013),
            new Date(13, Month.January, 2013),
            new Date(19, Month.January, 2013),
            new Date(20, Month.January, 2013),
            new Date(26, Month.January, 2013),
            new Date(27, Month.January, 2013),
            new Date(2, Month.February, 2013),
            new Date(3, Month.February, 2013),
            new Date(9, Month.February, 2013),
            new Date(10, Month.February, 2013),
            new Date(16, Month.February, 2013),
            new Date(17, Month.February, 2013),
            new Date(23, Month.February, 2013),
            new Date(24, Month.February, 2013),
            new Date(2, Month.March, 2013),
            new Date(3, Month.March, 2013),
            new Date(8, Month.March, 2013),
            new Date(9, Month.March, 2013),
            new Date(10, Month.March, 2013),
            new Date(16, Month.March, 2013),
            new Date(17, Month.March, 2013),
            new Date(23, Month.March, 2013),
            new Date(24, Month.March, 2013),
            new Date(30, Month.March, 2013),
            new Date(31, Month.March, 2013),
            new Date(6, Month.April, 2013),
            new Date(7, Month.April, 2013),
            new Date(13, Month.April, 2013),
            new Date(14, Month.April, 2013),
            new Date(20, Month.April, 2013),
            new Date(21, Month.April, 2013),
            new Date(27, Month.April, 2013),
            new Date(28, Month.April, 2013),
            new Date(1, Month.May, 2013),
            new Date(4, Month.May, 2013),
            new Date(5, Month.May, 2013),
            new Date(9, Month.May, 2013),
            new Date(11, Month.May, 2013),
            new Date(12, Month.May, 2013),
            new Date(18, Month.May, 2013),
            new Date(19, Month.May, 2013),
            new Date(25, Month.May, 2013),
            new Date(26, Month.May, 2013),
            new Date(1, Month.June, 2013),
            new Date(2, Month.June, 2013),
            new Date(8, Month.June, 2013),
            new Date(9, Month.June, 2013),
            new Date(12, Month.June, 2013),
            new Date(15, Month.June, 2013),
            new Date(16, Month.June, 2013),
            new Date(22, Month.June, 2013),
            new Date(23, Month.June, 2013),
            new Date(29, Month.June, 2013),
            new Date(30, Month.June, 2013),
            new Date(6, Month.July, 2013),
            new Date(7, Month.July, 2013),
            new Date(13, Month.July, 2013),
            new Date(14, Month.July, 2013),
            new Date(20, Month.July, 2013),
            new Date(21, Month.July, 2013),
            new Date(27, Month.July, 2013),
            new Date(28, Month.July, 2013),
            new Date(3, Month.August, 2013),
            new Date(4, Month.August, 2013),
            new Date(10, Month.August, 2013),
            new Date(11, Month.August, 2013),
            new Date(17, Month.August, 2013),
            new Date(18, Month.August, 2013),
            new Date(24, Month.August, 2013),
            new Date(25, Month.August, 2013),
            new Date(31, Month.August, 2013),
            new Date(1, Month.September, 2013),
            new Date(7, Month.September, 2013),
            new Date(8, Month.September, 2013),
            new Date(14, Month.September, 2013),
            new Date(15, Month.September, 2013),
            new Date(21, Month.September, 2013),
            new Date(22, Month.September, 2013),
            new Date(28, Month.September, 2013),
            new Date(29, Month.September, 2013),
            new Date(5, Month.October, 2013),
            new Date(6, Month.October, 2013),
            new Date(12, Month.October, 2013),
            new Date(13, Month.October, 2013),
            new Date(19, Month.October, 2013),
            new Date(20, Month.October, 2013),
            new Date(26, Month.October, 2013),
            new Date(27, Month.October, 2013),
            new Date(2, Month.November, 2013),
            new Date(3, Month.November, 2013),
            new Date(4, Month.November, 2013),
            new Date(9, Month.November, 2013),
            new Date(10, Month.November, 2013),
            new Date(16, Month.November, 2013),
            new Date(17, Month.November, 2013),
            new Date(23, Month.November, 2013),
            new Date(24, Month.November, 2013),
            new Date(30, Month.November, 2013),
            new Date(1, Month.December, 2013),
            new Date(7, Month.December, 2013),
            new Date(8, Month.December, 2013),
            new Date(14, Month.December, 2013),
            new Date(15, Month.December, 2013),
            new Date(21, Month.December, 2013),
            new Date(22, Month.December, 2013),
            new Date(28, Month.December, 2013),
            new Date(29, Month.December, 2013),
            new Date(31, Month.December, 2013),

            // exhaustive holiday list for the year 2014
            new Date(1, Month.January, 2014),
            new Date(2, Month.January, 2014),
            new Date(3, Month.January, 2014),
            new Date(4, Month.January, 2014),
            new Date(5, Month.January, 2014),
            new Date(7, Month.January, 2014),
            new Date(11, Month.January, 2014),
            new Date(12, Month.January, 2014),
            new Date(18, Month.January, 2014),
            new Date(19, Month.January, 2014),
            new Date(25, Month.January, 2014),
            new Date(26, Month.January, 2014),
            new Date(1, Month.February, 2014),
            new Date(2, Month.February, 2014),
            new Date(8, Month.February, 2014),
            new Date(9, Month.February, 2014),
            new Date(15, Month.February, 2014),
            new Date(16, Month.February, 2014),
            new Date(22, Month.February, 2014),
            new Date(23, Month.February, 2014),
            new Date(1, Month.March, 2014),
            new Date(2, Month.March, 2014),
            new Date(8, Month.March, 2014),
            new Date(9, Month.March, 2014),
            new Date(10, Month.March, 2014),
            new Date(15, Month.March, 2014),
            new Date(16, Month.March, 2014),
            new Date(22, Month.March, 2014),
            new Date(23, Month.March, 2014),
            new Date(29, Month.March, 2014),
            new Date(30, Month.March, 2014),
            new Date(5, Month.April, 2014),
            new Date(6, Month.April, 2014),
            new Date(12, Month.April, 2014),
            new Date(13, Month.April, 2014),
            new Date(19, Month.April, 2014),
            new Date(20, Month.April, 2014),
            new Date(26, Month.April, 2014),
            new Date(27, Month.April, 2014),
            new Date(1, Month.May, 2014),
            new Date(3, Month.May, 2014),
            new Date(4, Month.May, 2014),
            new Date(9, Month.May, 2014),
            new Date(10, Month.May, 2014),
            new Date(11, Month.May, 2014),
            new Date(17, Month.May, 2014),
            new Date(18, Month.May, 2014),
            new Date(24, Month.May, 2014),
            new Date(25, Month.May, 2014),
            new Date(31, Month.May, 2014),
            new Date(1, Month.June, 2014),
            new Date(7, Month.June, 2014),
            new Date(8, Month.June, 2014),
            new Date(12, Month.June, 2014),
            new Date(14, Month.June, 2014),
            new Date(15, Month.June, 2014),
            new Date(21, Month.June, 2014),
            new Date(22, Month.June, 2014),
            new Date(28, Month.June, 2014),
            new Date(29, Month.June, 2014),
            new Date(5, Month.July, 2014),
            new Date(6, Month.July, 2014),
            new Date(12, Month.July, 2014),
            new Date(13, Month.July, 2014),
            new Date(19, Month.July, 2014),
            new Date(20, Month.July, 2014),
            new Date(26, Month.July, 2014),
            new Date(27, Month.July, 2014),
            new Date(2, Month.August, 2014),
            new Date(3, Month.August, 2014),
            new Date(9, Month.August, 2014),
            new Date(10, Month.August, 2014),
            new Date(16, Month.August, 2014),
            new Date(17, Month.August, 2014),
            new Date(23, Month.August, 2014),
            new Date(24, Month.August, 2014),
            new Date(30, Month.August, 2014),
            new Date(31, Month.August, 2014),
            new Date(6, Month.September, 2014),
            new Date(7, Month.September, 2014),
            new Date(13, Month.September, 2014),
            new Date(14, Month.September, 2014),
            new Date(20, Month.September, 2014),
            new Date(21, Month.September, 2014),
            new Date(27, Month.September, 2014),
            new Date(28, Month.September, 2014),
            new Date(4, Month.October, 2014),
            new Date(5, Month.October, 2014),
            new Date(11, Month.October, 2014),
            new Date(12, Month.October, 2014),
            new Date(18, Month.October, 2014),
            new Date(19, Month.October, 2014),
            new Date(25, Month.October, 2014),
            new Date(26, Month.October, 2014),
            new Date(1, Month.November, 2014),
            new Date(2, Month.November, 2014),
            new Date(4, Month.November, 2014),
            new Date(8, Month.November, 2014),
            new Date(9, Month.November, 2014),
            new Date(15, Month.November, 2014),
            new Date(16, Month.November, 2014),
            new Date(22, Month.November, 2014),
            new Date(23, Month.November, 2014),
            new Date(29, Month.November, 2014),
            new Date(30, Month.November, 2014),
            new Date(6, Month.December, 2014),
            new Date(7, Month.December, 2014),
            new Date(13, Month.December, 2014),
            new Date(14, Month.December, 2014),
            new Date(20, Month.December, 2014),
            new Date(21, Month.December, 2014),
            new Date(27, Month.December, 2014),
            new Date(28, Month.December, 2014),
            new Date(31, Month.December, 2014),

            // exhaustive holiday list for the year 2015
            new Date(1, Month.January, 2015),
            new Date(2, Month.January, 2015),
            new Date(3, Month.January, 2015),
            new Date(4, Month.January, 2015),
            new Date(7, Month.January, 2015),
            new Date(10, Month.January, 2015),
            new Date(11, Month.January, 2015),
            new Date(17, Month.January, 2015),
            new Date(18, Month.January, 2015),
            new Date(24, Month.January, 2015),
            new Date(25, Month.January, 2015),
            new Date(31, Month.January, 2015),
            new Date(1, Month.February, 2015),
            new Date(7, Month.February, 2015),
            new Date(8, Month.February, 2015),
            new Date(14, Month.February, 2015),
            new Date(15, Month.February, 2015),
            new Date(21, Month.February, 2015),
            new Date(22, Month.February, 2015),
            new Date(23, Month.February, 2015),
            new Date(28, Month.February, 2015),
            new Date(1, Month.March, 2015),
            new Date(7, Month.March, 2015),
            new Date(8, Month.March, 2015),
            new Date(9, Month.March, 2015),
            new Date(14, Month.March, 2015),
            new Date(15, Month.March, 2015),
            new Date(21, Month.March, 2015),
            new Date(22, Month.March, 2015),
            new Date(28, Month.March, 2015),
            new Date(29, Month.March, 2015),
            new Date(4, Month.April, 2015),
            new Date(5, Month.April, 2015),
            new Date(11, Month.April, 2015),
            new Date(12, Month.April, 2015),
            new Date(18, Month.April, 2015),
            new Date(19, Month.April, 2015),
            new Date(25, Month.April, 2015),
            new Date(26, Month.April, 2015),
            new Date(1, Month.May, 2015),
            new Date(2, Month.May, 2015),
            new Date(3, Month.May, 2015),
            new Date(9, Month.May, 2015),
            new Date(10, Month.May, 2015),
            new Date(11, Month.May, 2015),
            new Date(16, Month.May, 2015),
            new Date(17, Month.May, 2015),
            new Date(23, Month.May, 2015),
            new Date(24, Month.May, 2015),
            new Date(30, Month.May, 2015),
            new Date(31, Month.May, 2015),
            new Date(6, Month.June, 2015),
            new Date(7, Month.June, 2015),
            new Date(12, Month.June, 2015),
            new Date(13, Month.June, 2015),
            new Date(14, Month.June, 2015),
            new Date(20, Month.June, 2015),
            new Date(21, Month.June, 2015),
            new Date(27, Month.June, 2015),
            new Date(28, Month.June, 2015),
            new Date(4, Month.July, 2015),
            new Date(5, Month.July, 2015),
            new Date(11, Month.July, 2015),
            new Date(12, Month.July, 2015),
            new Date(18, Month.July, 2015),
            new Date(19, Month.July, 2015),
            new Date(25, Month.July, 2015),
            new Date(26, Month.July, 2015),
            new Date(1, Month.August, 2015),
            new Date(2, Month.August, 2015),
            new Date(8, Month.August, 2015),
            new Date(9, Month.August, 2015),
            new Date(15, Month.August, 2015),
            new Date(16, Month.August, 2015),
            new Date(22, Month.August, 2015),
            new Date(23, Month.August, 2015),
            new Date(29, Month.August, 2015),
            new Date(30, Month.August, 2015),
            new Date(5, Month.September, 2015),
            new Date(6, Month.September, 2015),
            new Date(12, Month.September, 2015),
            new Date(13, Month.September, 2015),
            new Date(19, Month.September, 2015),
            new Date(20, Month.September, 2015),
            new Date(26, Month.September, 2015),
            new Date(27, Month.September, 2015),
            new Date(3, Month.October, 2015),
            new Date(4, Month.October, 2015),
            new Date(10, Month.October, 2015),
            new Date(11, Month.October, 2015),
            new Date(17, Month.October, 2015),
            new Date(18, Month.October, 2015),
            new Date(24, Month.October, 2015),
            new Date(25, Month.October, 2015),
            new Date(31, Month.October, 2015),
            new Date(1, Month.November, 2015),
            new Date(4, Month.November, 2015),
            new Date(7, Month.November, 2015),
            new Date(8, Month.November, 2015),
            new Date(14, Month.November, 2015),
            new Date(15, Month.November, 2015),
            new Date(21, Month.November, 2015),
            new Date(22, Month.November, 2015),
            new Date(28, Month.November, 2015),
            new Date(29, Month.November, 2015),
            new Date(5, Month.December, 2015),
            new Date(6, Month.December, 2015),
            new Date(12, Month.December, 2015),
            new Date(13, Month.December, 2015),
            new Date(19, Month.December, 2015),
            new Date(20, Month.December, 2015),
            new Date(26, Month.December, 2015),
            new Date(27, Month.December, 2015),
            new Date(31, Month.December, 2015),

            // exhaustive holiday list for the year 2016
            new Date(1, Month.January, 2016),
            new Date(2, Month.January, 2016),
            new Date(3, Month.January, 2016),
            new Date(7, Month.January, 2016),
            new Date(8, Month.January, 2016),
            new Date(9, Month.January, 2016),
            new Date(10, Month.January, 2016),
            new Date(16, Month.January, 2016),
            new Date(17, Month.January, 2016),
            new Date(23, Month.January, 2016),
            new Date(24, Month.January, 2016),
            new Date(30, Month.January, 2016),
            new Date(31, Month.January, 2016),
            new Date(6, Month.February, 2016),
            new Date(7, Month.February, 2016),
            new Date(13, Month.February, 2016),
            new Date(14, Month.February, 2016),
            new Date(21, Month.February, 2016),
            new Date(23, Month.February, 2016),
            new Date(27, Month.February, 2016),
            new Date(28, Month.February, 2016),
            new Date(5, Month.March, 2016),
            new Date(6, Month.March, 2016),
            new Date(8, Month.March, 2016),
            new Date(12, Month.March, 2016),
            new Date(13, Month.March, 2016),
            new Date(19, Month.March, 2016),
            new Date(20, Month.March, 2016),
            new Date(26, Month.March, 2016),
            new Date(27, Month.March, 2016),
            new Date(2, Month.April, 2016),
            new Date(3, Month.April, 2016),
            new Date(9, Month.April, 2016),
            new Date(10, Month.April, 2016),
            new Date(16, Month.April, 2016),
            new Date(17, Month.April, 2016),
            new Date(23, Month.April, 2016),
            new Date(24, Month.April, 2016),
            new Date(30, Month.April, 2016),
            new Date(1, Month.May, 2016),
            new Date(2, Month.May, 2016),
            new Date(3, Month.May, 2016),
            new Date(7, Month.May, 2016),
            new Date(8, Month.May, 2016),
            new Date(9, Month.May, 2016),
            new Date(14, Month.May, 2016),
            new Date(15, Month.May, 2016),
            new Date(21, Month.May, 2016),
            new Date(22, Month.May, 2016),
            new Date(28, Month.May, 2016),
            new Date(29, Month.May, 2016),
            new Date(4, Month.June, 2016),
            new Date(5, Month.June, 2016),
            new Date(11, Month.June, 2016),
            new Date(12, Month.June, 2016),
            new Date(13, Month.June, 2016),
            new Date(18, Month.June, 2016),
            new Date(19, Month.June, 2016),
            new Date(25, Month.June, 2016),
            new Date(26, Month.June, 2016),
            new Date(2, Month.July, 2016),
            new Date(3, Month.July, 2016),
            new Date(9, Month.July, 2016),
            new Date(10, Month.July, 2016),
            new Date(16, Month.July, 2016),
            new Date(17, Month.July, 2016),
            new Date(23, Month.July, 2016),
            new Date(24, Month.July, 2016),
            new Date(30, Month.July, 2016),
            new Date(31, Month.July, 2016),
            new Date(6, Month.August, 2016),
            new Date(7, Month.August, 2016),
            new Date(13, Month.August, 2016),
            new Date(14, Month.August, 2016),
            new Date(20, Month.August, 2016),
            new Date(21, Month.August, 2016),
            new Date(27, Month.August, 2016),
            new Date(28, Month.August, 2016),
            new Date(3, Month.September, 2016),
            new Date(4, Month.September, 2016),
            new Date(10, Month.September, 2016),
            new Date(11, Month.September, 2016),
            new Date(17, Month.September, 2016),
            new Date(18, Month.September, 2016),
            new Date(24, Month.September, 2016),
            new Date(25, Month.September, 2016),
            new Date(1, Month.October, 2016),
            new Date(2, Month.October, 2016),
            new Date(8, Month.October, 2016),
            new Date(9, Month.October, 2016),
            new Date(15, Month.October, 2016),
            new Date(16, Month.October, 2016),
            new Date(22, Month.October, 2016),
            new Date(23, Month.October, 2016),
            new Date(29, Month.October, 2016),
            new Date(30, Month.October, 2016),
            new Date(4, Month.November, 2016),
            new Date(5, Month.November, 2016),
            new Date(6, Month.November, 2016),
            new Date(12, Month.November, 2016),
            new Date(13, Month.November, 2016),
            new Date(19, Month.November, 2016),
            new Date(20, Month.November, 2016),
            new Date(26, Month.November, 2016),
            new Date(27, Month.November, 2016),
            new Date(3, Month.December, 2016),
            new Date(4, Month.December, 2016),
            new Date(10, Month.December, 2016),
            new Date(11, Month.December, 2016),
            new Date(17, Month.December, 2016),
            new Date(18, Month.December, 2016),
            new Date(24, Month.December, 2016),
            new Date(25, Month.December, 2016),
            new Date(30, Month.December, 2016),
            new Date(31, Month.December, 2016)
         };

         Calendar moex = new Russia(Russia.Market.MOEX);
         Assert.Equal(expectedHol, moex.holidayList(new Date(1, Month.January, 2012), new Date(31, Month.December, 2016), true));

         Calendar settlement = new Russia(Russia.Market.Settlement);
         var holiday = new Date(6, Month.January, 2012);
         Assert.True(settlement.isHoliday(holiday));
         Assert.True(moex.isBusinessDay(holiday));
      }

      [Fact]
      public void testFinlandCalendar()
      {
         // Testing Finland calendar
         Calendar calendar = new Finland();
         Assert.True(calendar.isHoliday(new Date(6, Month.December, 2024)));
         Assert.True(calendar.isBusinessDay(new Date(5, Month.December, 2024)));
      }

      [Fact]
      public void testPolandCalendars()
      {
         // Testing Poland calendars
         Calendar settlement = new Poland(Poland.Market.Settlement);
         Calendar exchange = new Poland(Poland.Market.Wse);
         var holiday = new Date(6, Month.January, 2025);
         Assert.True(settlement.isHoliday(holiday));
         Assert.True(exchange.isHoliday(holiday));
         Assert.True(settlement.isBusinessDay(new Date(7, Month.January, 2025)));
         Assert.True(exchange.isBusinessDay(new Date(7, Month.January, 2025)));

         // Christmas Eve became a settlement holiday in 2025.
         Assert.True(settlement.isBusinessDay(new Date(24, Month.December, 2024)));
         Assert.True(exchange.isHoliday(new Date(24, Month.December, 2024)));
         foreach (var year in new[] { 2025, 2026 })
         {
            Assert.True(settlement.isHoliday(new Date(24, Month.December, year)));
            Assert.True(exchange.isHoliday(new Date(24, Month.December, year)));
            Assert.True(settlement.isBusinessDay(new Date(23, Month.December, year)));
            Assert.True(exchange.isBusinessDay(new Date(23, Month.December, year)));
         }

         // The exchange is closed on Good Friday, which is not a public holiday.
         foreach (var goodFriday in new[] { new Date(29, Month.March, 2024), new Date(18, Month.April, 2025),
                                            new Date(3, Month.April, 2026) })
         {
            Assert.True(settlement.isBusinessDay(goodFriday));
            Assert.True(exchange.isHoliday(goodFriday));
            Assert.True(exchange.isBusinessDay(goodFriday - 1));
         }
      }

      [Fact]
      public void testHungaryCalendar()
      {
         // Testing Hungary calendar
         Calendar calendar = new Hungary();
         Assert.True(calendar.isHoliday(new Date(20, Month.August, 2026)));
         Assert.True(calendar.isBusinessDay(new Date(19, Month.August, 2026)));

         // Christmas Eve became a public holiday in 2026.
         foreach (var year in new[] { 2026, 2027, 2030 })
         {
            Assert.True(calendar.isHoliday(new Date(24, Month.December, year)));
            Assert.True(calendar.isBusinessDay(new Date(23, Month.December, year)));
         }
      }

      [Fact]
      public void testSlovakiaCalendar()
      {
         // Testing Slovakia calendar
         Calendar calendar = new Slovakia(Slovakia.Market.BSSE);
         Assert.True(calendar.isHoliday(new Date(1, Month.September, 2023)));
         Assert.True(calendar.isBusinessDay(new Date(2, Month.September, 2025)));

         // State holidays that are no longer days off
         Assert.True(calendar.isBusinessDay(new Date(1, Month.September, 2025)));
         Assert.True(calendar.isBusinessDay(new Date(1, Month.September, 2026)));
         Assert.True(calendar.isHoliday(new Date(17, Month.November, 2023)));
         Assert.True(calendar.isBusinessDay(new Date(17, Month.November, 2025)));
         Assert.True(calendar.isBusinessDay(new Date(17, Month.November, 2026)));

         // May 8th and September 15th were working days in 2026 only
         Assert.True(calendar.isHoliday(new Date(8, Month.May, 2025)));
         Assert.True(calendar.isBusinessDay(new Date(8, Month.May, 2026)));
         Assert.True(calendar.isHoliday(new Date(15, Month.September, 2025)));
         Assert.True(calendar.isBusinessDay(new Date(15, Month.September, 2026)));
         Assert.True(calendar.isHoliday(new Date(15, Month.September, 2027)));
      }

      [Fact]
      public void testSwedenCalendar()
      {
         // Testing Sweden calendar
         Calendar calendar = new Sweden();
         Assert.True(calendar.isHoliday(new Date(6, Month.June, 2024)));
         Assert.True(calendar.isBusinessDay(new Date(7, Month.June, 2024)));
      }

      [Fact]
      public void testAustriaCalendars()
      {
         // Testing Austria calendars
         Calendar settlement = new Austria(Austria.Market.Settlement);
         Calendar exchange = new Austria(Austria.Market.Exchange);
         Assert.True(settlement.isHoliday(new Date(1, Month.January, 2024)));
         Assert.True(settlement.isHoliday(new Date(1, Month.May, 2024)));
         Assert.True(settlement.isHoliday(new Date(26, Month.October, 2024)));
         Assert.True(exchange.isHoliday(new Date(29, Month.March, 2024))); // Good Friday
         Assert.True(exchange.isHoliday(new Date(24, Month.December, 2024)));
         Assert.True(exchange.isBusinessDay(new Date(2, Month.January, 2024)));

         // Whit Monday is a public holiday, but the exchange trades on it since 2023
         Assert.True(settlement.isHoliday(new Date(20, Month.May, 2024)));
         Assert.True(exchange.isHoliday(new Date(6, Month.June, 2022)));
         foreach (var whitMonday in new[] { new Date(29, Month.May, 2023), new Date(20, Month.May, 2024),
                                            new Date(9, Month.June, 2025), new Date(25, Month.May, 2026) })
            Assert.True(exchange.isBusinessDay(whitMonday));
      }

      [Fact]
      public void testRomaniaCalendars()
      {
         // Testing Romania calendars
         Calendar publicCalendar = new Romania(Romania.Market.Public);
         Calendar exchange = new Romania(Romania.Market.BVB);
         Assert.True(publicCalendar.isHoliday(new Date(1, Month.January, 2024)));
         Assert.True(publicCalendar.isHoliday(new Date(24, Month.January, 2024)));
         Assert.True(publicCalendar.isHoliday(new Date(1, Month.May, 2024)));
         Assert.True(publicCalendar.isHoliday(new Date(1, Month.June, 2024)));
         Assert.True(publicCalendar.isHoliday(new Date(6, Month.April, 2018))); // Good Friday
         Assert.True(publicCalendar.isHoliday(new Date(6, Month.January, 2025))); // Epiphany
         Assert.True(publicCalendar.isHoliday(new Date(7, Month.January, 2025))); // St John the Baptist
         Assert.True(publicCalendar.isBusinessDay(new Date(14, Month.April, 2017)));
         Assert.True(publicCalendar.isBusinessDay(new Date(6, Month.January, 2023)));
         Assert.True(exchange.isHoliday(new Date(1, Month.January, 2014)));
         Assert.True(exchange.isHoliday(new Date(18, Month.April, 2025))); // Good Friday
         Assert.True(exchange.isHoliday(new Date(6, Month.January, 2026)));
         Assert.True(exchange.isHoliday(new Date(7, Month.January, 2026)));
         Assert.True(exchange.isHoliday(new Date(10, Month.April, 2026))); // Good Friday
         Assert.True(exchange.isBusinessDay(new Date(3, Month.January, 2024)));
      }

      [Fact]
      public void testTurkeyCalendar()
      {
         Calendar calendar = new Turkey();
         Assert.Equal("Turkey", calendar.name());
         Assert.True(calendar.isHoliday(new Date(1, Month.January, 2024)));
         Assert.True(calendar.isHoliday(new Date(23, Month.April, 2024)));
         Assert.True(calendar.isHoliday(new Date(1, Month.May, 2024)));
         Assert.True(calendar.isHoliday(new Date(19, Month.May, 2024)));
         Assert.True(calendar.isHoliday(new Date(15, Month.July, 2024)));
         Assert.True(calendar.isHoliday(new Date(30, Month.August, 2024)));
         Assert.True(calendar.isHoliday(new Date(29, Month.October, 2024)));
         Assert.True(calendar.isBusinessDay(new Date(2, Month.January, 2024)));

         Date[] historical =
         {
            new Date(1, Month.February, 2004), new Date(19, Month.January, 2005), new Date(10, Month.January, 2006),
            new Date(2, Month.January, 2007), new Date(30, Month.September, 2008), new Date(20, Month.September, 2009),
            new Date(9, Month.September, 2010), new Date(9, Month.November, 2011), new Date(18, Month.August, 2012),
            new Date(7, Month.August, 2013), new Date(27, Month.July, 2014), new Date(17, Month.July, 2015),
            new Date(5, Month.July, 2016), new Date(25, Month.June, 2017), new Date(15, Month.June, 2018),
            new Date(4, Month.June, 2019), new Date(24, Month.May, 2020), new Date(13, Month.May, 2021),
            new Date(2, Month.May, 2022), new Date(21, Month.April, 2023), new Date(10, Month.April, 2024),
            new Date(31, Month.March, 2025), new Date(20, Month.March, 2026)
         };
         foreach (var date in historical)
            Assert.True(calendar.isHoliday(date), date.ToString());
      }

      [Fact]
      public void testBotswanaCalendar()
      {
         Calendar calendar = new Botswana();
         Assert.True(calendar.isHoliday(new Date(1, Month.May, 2024)));
         Assert.True(calendar.isBusinessDay(new Date(2, Month.May, 2024)));
         Assert.True(calendar.isHoliday(new Date(2, Month.January, 2025)));
         Assert.True(calendar.isBusinessDay(new Date(3, Month.January, 2025)));
         Assert.True(calendar.isHoliday(new Date(3, Month.January, 2022))); // January 2nd on Sunday
         Assert.True(calendar.isHoliday(new Date(3, Month.January, 2023))); // January 2nd on Monday
         Assert.True(calendar.isHoliday(new Date(22, Month.July, 2025))); // Tuesday after Presidents' Day
         Assert.True(calendar.isBusinessDay(new Date(23, Month.July, 2025)));
         Assert.True(calendar.isHoliday(new Date(2, Month.October, 2018))); // October 1st on Monday
         Assert.True(calendar.isHoliday(new Date(2, Month.October, 2023))); // October 1st on Sunday
         Assert.True(calendar.isBusinessDay(new Date(3, Month.October, 2023)));
         Assert.True(calendar.isHoliday(new Date(27, Month.December, 2021))); // Boxing Day on Sunday
         Assert.True(calendar.isHoliday(new Date(27, Month.December, 2022))); // Boxing Day on Monday
         Assert.True(calendar.isHoliday(new Date(15, Month.May, 2026))); // in honour of former President Mogae
         Assert.True(calendar.isBusinessDay(new Date(15, Month.May, 2025)));
      }

      [Fact]
      public void testSouthAfricaCalendar()
      {
         Calendar calendar = new SouthAfrica();
         Assert.True(calendar.isHoliday(new Date(16, Month.December, 2024)));
         Assert.True(calendar.isBusinessDay(new Date(17, Month.December, 2024)));
      }

      [Fact]
      public void testTASECalendar()
      {
         Calendar c = new Israel(Israel.Market.TASE);

         bool isTaseWeekend(Date d)
         {
            if (d >= new Date(5, Month.January, 2026))
               return d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday;
            return d.DayOfWeek == DayOfWeek.Friday || d.DayOfWeek == DayOfWeek.Saturday;
         }

         // weekdays changed in 2026, so weekends are filtered out explicitly
         List<Date> expected2013 = new List<Date>
         {
            new Date(24, Month.February, 2013), new Date(25, Month.March, 2013), new Date(26, Month.March, 2013),
            new Date(31, Month.March, 2013), new Date(1, Month.April, 2013), new Date(15, Month.April, 2013),
            new Date(16, Month.April, 2013), new Date(14, Month.May, 2013), new Date(15, Month.May, 2013),
            new Date(16, Month.July, 2013), new Date(4, Month.September, 2013), new Date(5, Month.September, 2013),
            new Date(18, Month.September, 2013), new Date(19, Month.September, 2013), new Date(25, Month.September, 2013),
            new Date(26, Month.September, 2013)
         };
         var holidays = c.holidayList(new Date(1, Month.January, 2013), new Date(31, Month.December, 2013), true)
            .Where(d => !isTaseWeekend(d)).ToList();
         Assert.Equal(expected2013, holidays);

         List<Date> expected2025 = new List<Date>
         {
            new Date(13, Month.April, 2025), new Date(30, Month.April, 2025), new Date(1, Month.May, 2025),
            new Date(2, Month.June, 2025), new Date(3, Month.August, 2025), new Date(23, Month.September, 2025),
            new Date(24, Month.September, 2025), new Date(1, Month.October, 2025), new Date(2, Month.October, 2025),
            new Date(6, Month.October, 2025), new Date(7, Month.October, 2025), new Date(13, Month.October, 2025),
            new Date(14, Month.October, 2025)
         };
         holidays = c.holidayList(new Date(1, Month.January, 2025), new Date(31, Month.December, 2025), true)
            .Where(d => !isTaseWeekend(d)).ToList();
         Assert.Equal(expected2025, holidays);
      }

      [Fact]
      public void testSHIRCalendar()
      {
         List<Date> expected = new List<Date>
         {
            new Date(5, Month.May, 2022), new Date(3, Month.June, 2022), new Date(26, Month.September, 2022),
            new Date(27, Month.September, 2022), new Date(4, Month.October, 2022), new Date(5, Month.October, 2022),
            new Date(10, Month.October, 2022), new Date(17, Month.October, 2022), new Date(1, Month.November, 2022),
            new Date(26, Month.December, 2022), new Date(2, Month.January, 2023), new Date(7, Month.March, 2023),
            new Date(8, Month.March, 2023), new Date(5, Month.April, 2023), new Date(6, Month.April, 2023),
            new Date(7, Month.April, 2023), new Date(10, Month.April, 2023), new Date(12, Month.April, 2023),
            new Date(26, Month.April, 2023), new Date(26, Month.May, 2023), new Date(29, Month.May, 2023),
            new Date(27, Month.July, 2023), new Date(15, Month.September, 2023), new Date(25, Month.September, 2023),
            new Date(25, Month.December, 2023), new Date(26, Month.December, 2023), new Date(1, Month.January, 2024),
            new Date(27, Month.February, 2024), new Date(25, Month.March, 2024), new Date(29, Month.March, 2024),
            new Date(22, Month.April, 2024), new Date(23, Month.April, 2024), new Date(29, Month.April, 2024),
            new Date(14, Month.May, 2024), new Date(27, Month.May, 2024), new Date(12, Month.June, 2024),
            new Date(13, Month.August, 2024), new Date(2, Month.October, 2024), new Date(3, Month.October, 2024),
            new Date(4, Month.October, 2024), new Date(11, Month.October, 2024), new Date(17, Month.October, 2024),
            new Date(24, Month.October, 2024), new Date(25, Month.December, 2024), new Date(26, Month.December, 2024),
            new Date(1, Month.January, 2025), new Date(14, Month.March, 2025), new Date(18, Month.April, 2025),
            new Date(1, Month.May, 2025), new Date(26, Month.May, 2025), new Date(2, Month.June, 2025),
            new Date(22, Month.September, 2025), new Date(23, Month.September, 2025), new Date(24, Month.September, 2025),
            new Date(1, Month.October, 2025), new Date(2, Month.October, 2025), new Date(7, Month.October, 2025),
            new Date(14, Month.October, 2025), new Date(25, Month.December, 2025), new Date(26, Month.December, 2025)
         };

         Calendar c = new Israel(Israel.Market.SHIR);
         Assert.Equal(expected, c.holidayList(new Date(5, Month.May, 2022), new Date(31, Month.December, 2025)));
      }

      [Fact]
      public void testTelborCalendar()
      {
         List<Date> expected = new List<Date>
         {
            new Date(5, Month.May, 2022), new Date(30, Month.May, 2022), new Date(26, Month.September, 2022),
            new Date(27, Month.September, 2022), new Date(5, Month.October, 2022), new Date(10, Month.October, 2022),
            new Date(17, Month.October, 2022), new Date(26, Month.December, 2022), new Date(7, Month.March, 2023),
            new Date(8, Month.March, 2023), new Date(5, Month.April, 2023), new Date(6, Month.April, 2023),
            new Date(12, Month.April, 2023), new Date(26, Month.April, 2023), new Date(26, Month.May, 2023),
            new Date(29, Month.May, 2023), new Date(27, Month.July, 2023), new Date(25, Month.September, 2023),
            new Date(25, Month.December, 2023), new Date(26, Month.December, 2023), new Date(1, Month.January, 2024),
            new Date(25, Month.March, 2024), new Date(22, Month.April, 2024), new Date(23, Month.April, 2024),
            new Date(29, Month.April, 2024), new Date(14, Month.May, 2024), new Date(27, Month.May, 2024),
            new Date(12, Month.June, 2024), new Date(13, Month.August, 2024), new Date(3, Month.October, 2024),
            new Date(4, Month.October, 2024), new Date(17, Month.October, 2024), new Date(24, Month.October, 2024),
            new Date(25, Month.December, 2024), new Date(26, Month.December, 2024), new Date(1, Month.January, 2025),
            new Date(14, Month.March, 2025), new Date(1, Month.May, 2025), new Date(26, Month.May, 2025),
            new Date(2, Month.June, 2025), new Date(23, Month.September, 2025), new Date(24, Month.September, 2025),
            new Date(2, Month.October, 2025), new Date(7, Month.October, 2025), new Date(14, Month.October, 2025),
            new Date(25, Month.December, 2025), new Date(26, Month.December, 2025)
         };

         Calendar c = new Israel(Israel.Market.Telbor);
         Assert.Equal(expected, c.holidayList(new Date(5, Month.May, 2022), new Date(31, Month.December, 2025)));
      }

      [Fact]
      public void testSaudiArabiaFoundingDayAndEidHolidays()
      {
         Calendar saudi = new SaudiArabia();

         // Founding Day observed on Sunday 23 Feb 2025 (22 Feb is Saturday)
         Assert.True(saudi.isHoliday(new Date(23, Month.February, 2025)));

         // Founding Day on Sunday 22 Feb 2026
         Assert.True(saudi.isHoliday(new Date(22, Month.February, 2026)));
         Assert.True(saudi.isBusinessDay(new Date(19, Month.February, 2026)));

         // Eid Al-Fitr 2015 (exchange: 18-21 Jul)
         Assert.True(saudi.isHoliday(new Date(21, Month.July, 2015)));
         Assert.True(saudi.isBusinessDay(new Date(16, Month.July, 2015)));
         Assert.True(saudi.isBusinessDay(new Date(22, Month.July, 2015)));

         // Eid Al-Adha 2015 (exchange: 22-27 Sep)
         Assert.True(saudi.isHoliday(new Date(22, Month.September, 2015)));
         Assert.True(saudi.isBusinessDay(new Date(21, Month.September, 2015)));
         Assert.True(saudi.isBusinessDay(new Date(28, Month.September, 2015)));

         // Eid Al-Adha 2025 (Saudi Exchange: 5-10 Jun, resume 11 Jun)
         Assert.True(saudi.isHoliday(new Date(5, Month.June, 2025)));
         Assert.True(saudi.isHoliday(new Date(10, Month.June, 2025)));
         Assert.True(saudi.isBusinessDay(new Date(4, Month.June, 2025)));
         Assert.True(saudi.isBusinessDay(new Date(11, Month.June, 2025)));

         // Eid Al-Fitr 2026 (Saudi Exchange: 17-23 Mar, resume 24 Mar)
         Assert.True(saudi.isHoliday(new Date(20, Month.March, 2026)));
         Assert.True(saudi.isBusinessDay(new Date(16, Month.March, 2026)));
         Assert.True(saudi.isBusinessDay(new Date(24, Month.March, 2026)));

         // Eid Al-Adha 2026 (Saudi Exchange: 22-30 May, resume 31 May)
         Assert.True(saudi.isHoliday(new Date(25, Month.May, 2026)));
         Assert.True(saudi.isBusinessDay(new Date(21, Month.May, 2026)));
         Assert.True(saudi.isBusinessDay(new Date(31, Month.May, 2026)));
      }


      [Fact]
      public void testJapanEquinoxes()
      {
         // Testing Japanese equinox holidays across a non-leap century
         Calendar calendar = new Japan();

         var holidays = new List<Date>
         {
            new Date(20, Month.March, 2099),
            new Date(23, Month.September, 2099),
            new Date(20, Month.March, 2100),
            new Date(23, Month.September, 2100),
            new Date(21, Month.March, 2101),
            new Date(23, Month.September, 2101),
            new Date(20, Month.March, 2104),
            new Date(23, Month.September, 2104),
            new Date(20, Month.March, 2199),
            new Date(23, Month.September, 2199),
         };
         foreach (var date in holidays)
            QAssert.IsTrue(calendar.isHoliday(date), date + " should be a holiday");

         var businessDays = new List<Date>
         {
            new Date(18, Month.March, 2100),
            new Date(19, Month.March, 2100),
            new Date(21, Month.September, 2100),
            new Date(22, Month.September, 2100),
            new Date(22, Month.March, 2101),
            new Date(18, Month.March, 2104),
            new Date(19, Month.March, 2104),
            new Date(22, Month.September, 2104),
         };
         foreach (var date in businessDays)
            QAssert.IsTrue(calendar.isBusinessDay(date), date + " should be a business day");
      }

      [Fact]
      public void testJapanEquinoxesBefore2000()
      {
         // Testing Japanese equinox holidays before 2000
         // Cabinet Office list of national holidays since 1955:
         // https://www8.cao.go.jp/chosei/shukujitsu/gaiyou.html
         // Mondays after a Sunday equinox, before substitute holidays began in April 1973
         Calendar calendar = new Japan();

         var holidays = new List<Date>
         {
            new Date(24, Month.September, 1973),  // first Monday substitute
            new Date(21, Month.March, 1975),
            new Date(24, Month.September, 1975),
            new Date(22, Month.March, 1982),  // Monday substitute
            new Date(23, Month.September, 1982),
            new Date(21, Month.March, 1990),
            new Date(24, Month.September, 1990),  // Monday substitute
            new Date(20, Month.March, 1997),
            new Date(23, Month.September, 1997),
            new Date(22, Month.March, 1999),  // Monday substitute
            new Date(23, Month.September, 1999),
         };
         foreach (var date in holidays)
            QAssert.IsTrue(calendar.isHoliday(date), date + " should be a holiday");

         var businessDays = new List<Date>
         {
            new Date(24, Month.September, 1962),
            new Date(22, Month.March, 1965),
            new Date(25, Month.September, 1967),
            new Date(22, Month.March, 1971),
            new Date(20, Month.March, 1975),
            new Date(23, Month.September, 1975),
            new Date(22, Month.September, 1982),
            new Date(20, Month.March, 1990),
            new Date(19, Month.March, 1997),
            new Date(22, Month.September, 1997),
            new Date(20, Month.March, 1998),
            new Date(22, Month.September, 1998),
            new Date(22, Month.September, 1999),
         };
         foreach (var date in businessDays)
            QAssert.IsTrue(calendar.isBusinessDay(date), date + " should be a business day");
      }

      [Fact]
      public void testJapanGoldenWeek()
      {
         // Testing historical Japanese Golden Week holidays
         // Holiday-law amendments effective April 12, 1973, December 27, 1985,
         // and January 1, 2007:
         // https://www.shugiin.go.jp/internet/itdb_housei.nsf/html/houritsu/07119730412010.htm
         // https://www.shugiin.go.jp/Internet/itdb_housei.nsf/html/houritsu/10319851227103.htm
         // https://www.shugiin.go.jp/internet/itdb_housei.nsf/html/housei/16220050520043.htm
         Calendar calendar = new Japan();

         var holidays = new List<Date>
         {
            new Date(4, Month.May, 1981),  // Monday substitute for Constitution Memorial Day
            new Date(4, Month.May, 1986),  // Sunday before the first weekday holiday under the 1985 amendment
            new Date(4, Month.May, 1987),  // Monday substitute, before the first additional weekday holiday
            new Date(4, Month.May, 1988),  // First additional weekday holiday under the 1985 amendment
            new Date(4, Month.May, 2006),  // Holiday between Constitution Memorial Day and Children's Day
            new Date(4, Month.May, 2007),  // Greenery Day
            new Date(6, Month.May, 1974),  // Monday substitute for Children's Day under the 1973 amendment
            new Date(6, Month.May, 1985),  // Monday substitute before the 2007 amendment
            new Date(6, Month.May, 2002),  // Monday substitute before the 2007 amendment
            new Date(6, Month.May, 2008),  // Tuesday substitute for Greenery Day
            new Date(6, Month.May, 2009),  // Wednesday substitute for Constitution Memorial Day
            new Date(6, Month.May, 2013),  // Monday substitute after the 2007 amendment
         };
         foreach (var date in holidays)
            QAssert.IsTrue(calendar.isHoliday(date), date + " should be a holiday");

         var businessDays = new List<Date>
         {
            new Date(4, Month.May, 1970),  // Monday before substitute holidays were introduced
            new Date(4, Month.May, 1982),  // Tuesday before the 1985 amendment
            new Date(4, Month.May, 1983),  // Wednesday before the 1985 amendment
            new Date(4, Month.May, 1984),  // Friday before the 1985 amendment
            new Date(6, Month.May, 1968),  // Monday before substitute holidays were introduced
            new Date(6, Month.May, 1986),  // Tuesday before the 2007 amendment
            new Date(6, Month.May, 1987),  // Wednesday before the 2007 amendment
            new Date(6, Month.May, 1997),  // Tuesday before the 2007 amendment
            new Date(6, Month.May, 1998),  // Wednesday before the 2007 amendment
            new Date(6, Month.May, 2003),  // Tuesday before the 2007 amendment
            new Date(6, Month.May, 2010),  // Thursday after the 2007 amendment
         };
         foreach (var date in businessDays)
            QAssert.IsTrue(calendar.isBusinessDay(date), date + " should be a business day");
      }

      [Fact]
      public void testTaiwanCalendar()
      {
         // Testing Taiwan calendar
         Calendar calendar = new Taiwan();
         QAssert.IsTrue(calendar.isHoliday(new Date(1, Month.January, 2024)));
         QAssert.IsTrue(calendar.isHoliday(new Date(28, Month.February, 2024)));
         QAssert.IsTrue(calendar.isHoliday(new Date(1, Month.May, 2024)));
         QAssert.IsTrue(calendar.isHoliday(new Date(10, Month.October, 2024)));
         QAssert.IsTrue(calendar.isHoliday(new Date(9, Month.February, 2024))); // Lunar New Year
         QAssert.IsTrue(calendar.isHoliday(new Date(9, Month.February, 2002)));
         QAssert.IsTrue(calendar.isHoliday(new Date(29, Month.September, 2025))); // Teachers' Day (adjusted)
         QAssert.IsTrue(calendar.isHoliday(new Date(24, Month.October, 2025))); // Retrocession Day (adjusted)
         QAssert.IsTrue(calendar.isHoliday(new Date(25, Month.December, 2025))); // Constitution Day
         QAssert.IsTrue(calendar.isHoliday(new Date(28, Month.September, 2026)));
         QAssert.IsTrue(calendar.isHoliday(new Date(26, Month.October, 2026)));
         QAssert.IsTrue(calendar.isHoliday(new Date(25, Month.December, 2026)));
         QAssert.IsTrue(calendar.isHoliday(new Date(24, Month.December, 2027))); // Constitution Day (adjusted)
         QAssert.IsTrue(calendar.isHoliday(new Date(1, Month.March, 2027))); // Peace Memorial Day (adjusted)
         QAssert.IsTrue(calendar.isHoliday(new Date(30, Month.April, 2027))); // Labor Day (adjusted)
         QAssert.IsTrue(calendar.isHoliday(new Date(11, Month.October, 2027))); // Double Tenth (adjusted)
         QAssert.IsTrue(calendar.isHoliday(new Date(31, Month.December, 2027))); // New Year's Day (adjusted)
         QAssert.IsTrue(calendar.isBusinessDay(new Date(2, Month.January, 2024)));
         QAssert.IsTrue(calendar.isBusinessDay(new Date(25, Month.December, 2024)));
         QAssert.IsTrue(calendar.isBusinessDay(new Date(24, Month.December, 2021)));
         QAssert.IsTrue(calendar.isBusinessDay(new Date(27, Month.February, 2009))); // no adjustment before 2015
         QAssert.IsTrue(calendar.isBusinessDay(new Date(1, Month.March, 2032))); // February 28th is a Saturday

         var adjusted = new List<Date>
         {
            new Date(27, Month.February, 2015),
            new Date(9, Month.October, 2015),
            new Date(29, Month.February, 2016),
            new Date(2, Month.May, 2016),
            new Date(2, Month.January, 2017),
            new Date(9, Month.October, 2020),
            new Date(1, Month.March, 2021),
            new Date(30, Month.April, 2021),
            new Date(11, Month.October, 2021),
            new Date(31, Month.December, 2021),
            new Date(2, Month.May, 2022),
            new Date(2, Month.January, 2023),
            new Date(27, Month.February, 2026),
            new Date(9, Month.October, 2026),
         };
         foreach (var date in adjusted)
            QAssert.IsTrue(calendar.isHoliday(date), date.ToString());

         var historical = new List<Date>
         {
            new Date(4, Month.June, 2003),
            new Date(21, Month.January, 2004),
            new Date(9, Month.February, 2005),
            new Date(5, Month.April, 2006),
            new Date(19, Month.February, 2007),
            new Date(7, Month.February, 2008),
            new Date(26, Month.January, 2009),
            new Date(13, Month.January, 2010),
            new Date(2, Month.February, 2011),
            new Date(23, Month.January, 2012),
            new Date(11, Month.February, 2013),
            new Date(31, Month.January, 2014),
            new Date(18, Month.February, 2015),
            new Date(8, Month.February, 2016),
            new Date(27, Month.January, 2017),
            new Date(16, Month.February, 2018),
            new Date(5, Month.February, 2019),
            new Date(27, Month.January, 2020),
            new Date(12, Month.February, 2021),
            new Date(1, Month.February, 2022),
            new Date(23, Month.January, 2023),
            new Date(27, Month.January, 2025),
            new Date(16, Month.February, 2026),
         };
         foreach (var date in historical)
            QAssert.IsTrue(calendar.isHoliday(date), date.ToString());

         // all the weekday holidays of 2027
         var holidays2027 = new List<Date>
         {
            new Date(1, Month.January, 2027),
            new Date(2, Month.February, 2027),
            new Date(3, Month.February, 2027),
            new Date(4, Month.February, 2027),
            new Date(5, Month.February, 2027),
            new Date(8, Month.February, 2027),
            new Date(9, Month.February, 2027),
            new Date(10, Month.February, 2027),
            new Date(1, Month.March, 2027),
            new Date(5, Month.April, 2027),
            new Date(6, Month.April, 2027),
            new Date(30, Month.April, 2027),
            new Date(9, Month.June, 2027),
            new Date(15, Month.September, 2027),
            new Date(28, Month.September, 2027),
            new Date(11, Month.October, 2027),
            new Date(25, Month.October, 2027),
            new Date(24, Month.December, 2027),
            new Date(31, Month.December, 2027),
         };
         for (var d = new Date(1, Month.January, 2027); d <= new Date(31, Month.December, 2027); ++d)
         {
            if (d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday)
               continue;
            var expected = holidays2027.Contains(d);
            QAssert.IsTrue(calendar.isHoliday(d) == expected, d.ToString());
         }
      }

      private static void checkHolidayList(List<Date> calculated, List<Date> expected)
      {
         checkNewCalendarHolidays(calculated, expected);
      }

      [Fact]
      public void testUSGovernmentBondMarketSeptember2001()
      {
         Calendar c = new UnitedStates(UnitedStates.Market.GovernmentBond);
         QAssert.AreEqual("US government bond market", c.name());
         var expectedHol = new List<Date>
         {
            new Date(3, Month.September, 2001),  // Labor Day
            new Date(12, Month.September, 2001), // Closure following the September 11 attacks
         };
         checkHolidayList(c.holidayList(new Date(1, Month.September, 2001), new Date(30, Month.September, 2001)),
                          expectedHol);

         // the SOFR calendar inherits the government bond market closures
         QAssert.IsTrue(new UnitedStates(UnitedStates.Market.SOFR).isHoliday(new Date(12, Month.September, 2001)));
      }

      [Fact]
      public void testUSNewYorkStockExchangeCarterFuneral()
      {
         Calendar c = new UnitedStates(UnitedStates.Market.NYSE);
         QAssert.IsTrue(c.isHoliday(new Date(9, Month.January, 2025))); // President Carter's funeral
      }

      [Fact]
      public void testUSFederalReserveJuneteenth()
      {
         Calendar fedCalendar = new UnitedStates(UnitedStates.Market.FederalReserve);
         QAssert.AreEqual("Federal Reserve Bankwire System", fedCalendar.name());

         var expectedHol = new List<Date>
         {
            new Date(20, Month.June, 2022),
            new Date(19, Month.June, 2023),
            new Date(19, Month.June, 2024),
            new Date(19, Month.June, 2025),
            new Date(19, Month.June, 2027),
            new Date(19, Month.June, 2028),
            new Date(19, Month.June, 2029),
            new Date(19, Month.June, 2030),
            new Date(19, Month.June, 2031),
            new Date(20, Month.June, 2033),
         };

         foreach (var holiday in expectedHol)
         {
            if (!fedCalendar.isHoliday(holiday))
               QAssert.Fail(holiday + " should be a holiday for " + fedCalendar.name());
         }

         var notMovedToFriday = new Date(18, Month.June, 2027);
         if (fedCalendar.isHoliday(notMovedToFriday))
            QAssert.Fail(notMovedToFriday + " should not be a holiday for " + fedCalendar.name());
      }

      [Fact]
      public void testUSLiborImpactCalendar()
      {
         Calendar settlement = new UnitedStates(UnitedStates.Market.Settlement);
         Calendar liborImpact = new UnitedStates(UnitedStates.Market.LiborImpact);
         QAssert.AreEqual("US with Libor impact", liborImpact.name());
         var observedIndependenceDay = new Date(3, Month.July, 2020);
         QAssert.IsTrue(settlement.isHoliday(observedIndependenceDay));
         QAssert.IsTrue(liborImpact.isBusinessDay(observedIndependenceDay));
      }

      [Fact]
      public void testUSNercCalendar()
      {
         Calendar settlement = new UnitedStates(UnitedStates.Market.Settlement);
         Calendar nerc = new UnitedStates(UnitedStates.Market.NERC);
         QAssert.AreEqual("North American Energy Reliability Council", nerc.name());
         var juneteenth = new Date(19, Month.June, 2024);
         QAssert.IsTrue(settlement.isHoliday(juneteenth));
         QAssert.IsTrue(nerc.isBusinessDay(juneteenth));
      }

      [Fact]
      public void testBrazilSettlementRecentYears()
      {
         var expectedHol = new List<Date>
         {
            // 2022
            new Date(28, Month.February, 2022), // Carnival Monday
            new Date(1, Month.March, 2022),     // Carnival Tuesday
            new Date(15, Month.April, 2022),    // Good Friday
            new Date(21, Month.April, 2022),    // Tiradentes
            new Date(16, Month.June, 2022),     // Corpus Christi
            new Date(7, Month.September, 2022), // Independence Day
            new Date(12, Month.October, 2022),  // Nossa Sra. Aparecida
            new Date(2, Month.November, 2022),  // All Souls' Day
            new Date(15, Month.November, 2022), // Republic Day
            // 2023
            new Date(20, Month.February, 2023), // Carnival Monday
            new Date(21, Month.February, 2023), // Carnival Tuesday
            new Date(7, Month.April, 2023),     // Good Friday
            new Date(21, Month.April, 2023),    // Tiradentes
            new Date(1, Month.May, 2023),       // Labour Day
            new Date(8, Month.June, 2023),      // Corpus Christi
            new Date(7, Month.September, 2023), // Independence Day
            new Date(12, Month.October, 2023),  // Nossa Sra. Aparecida
            new Date(2, Month.November, 2023),  // All Souls' Day
            new Date(15, Month.November, 2023), // Republic Day
            new Date(25, Month.December, 2023), // Christmas
            // 2024
            new Date(1, Month.January, 2024),   // New Year's Day
            new Date(12, Month.February, 2024), // Carnival Monday
            new Date(13, Month.February, 2024), // Carnival Tuesday
            new Date(29, Month.March, 2024),    // Good Friday
            new Date(1, Month.May, 2024),       // Labour Day
            new Date(30, Month.May, 2024),      // Corpus Christi
            new Date(15, Month.November, 2024), // Republic Day
            new Date(20, Month.November, 2024), // Black Awareness Day
            new Date(25, Month.December, 2024), // Christmas
            // 2025
            new Date(1, Month.January, 2025),   // New Year's Day
            new Date(3, Month.March, 2025),     // Carnival Monday
            new Date(4, Month.March, 2025),     // Carnival Tuesday
            new Date(18, Month.April, 2025),    // Good Friday
            new Date(21, Month.April, 2025),    // Tiradentes
            new Date(1, Month.May, 2025),       // Labour Day
            new Date(19, Month.June, 2025),     // Corpus Christi
            new Date(20, Month.November, 2025), // Black Awareness Day
            new Date(25, Month.December, 2025), // Christmas
            // 2026
            new Date(1, Month.January, 2026),   // New Year's Day
            new Date(16, Month.February, 2026), // Carnival Monday
            new Date(17, Month.February, 2026), // Carnival Tuesday
            new Date(3, Month.April, 2026),     // Good Friday
            new Date(21, Month.April, 2026),    // Tiradentes
            new Date(1, Month.May, 2026),       // Labour Day
            new Date(4, Month.June, 2026),      // Corpus Christi
            new Date(7, Month.September, 2026), // Independence Day
            new Date(12, Month.October, 2026),  // Nossa Sra. Aparecida
            new Date(2, Month.November, 2026),  // All Souls' Day
            new Date(20, Month.November, 2026), // Black Awareness Day
            new Date(25, Month.December, 2026), // Christmas
         };

         Calendar c = new Brazil(Brazil.Market.Settlement);
         checkHolidayList(c.holidayList(new Date(1, Month.January, 2022), new Date(31, Month.December, 2026)), expectedHol);
      }

      [Fact]
      public void testBrazilExchangeRecentYears()
      {
         var expectedHol = new List<Date>
         {
            // 2022
            new Date(28, Month.February, 2022), // Carnival Monday
            new Date(1, Month.March, 2022),     // Carnival Tuesday
            new Date(15, Month.April, 2022),    // Good Friday
            new Date(21, Month.April, 2022),    // Tiradentes
            new Date(16, Month.June, 2022),     // Corpus Christi
            new Date(7, Month.September, 2022), // Independence Day
            new Date(12, Month.October, 2022),  // Nossa Sra. Aparecida
            new Date(2, Month.November, 2022),  // All Souls' Day
            new Date(15, Month.November, 2022), // Republic Day
            new Date(30, Month.December, 2022), // last business day of the year
            // 2023
            new Date(20, Month.February, 2023), // Carnival Monday
            new Date(21, Month.February, 2023), // Carnival Tuesday
            new Date(7, Month.April, 2023),     // Good Friday
            new Date(21, Month.April, 2023),    // Tiradentes
            new Date(1, Month.May, 2023),       // Labour Day
            new Date(8, Month.June, 2023),      // Corpus Christi
            new Date(7, Month.September, 2023), // Independence Day
            new Date(12, Month.October, 2023),  // Nossa Sra. Aparecida
            new Date(2, Month.November, 2023),  // All Souls' Day
            new Date(15, Month.November, 2023), // Republic Day
            new Date(25, Month.December, 2023), // Christmas
            new Date(29, Month.December, 2023), // last business day of the year
            // 2024
            new Date(1, Month.January, 2024),   // New Year's Day
            new Date(12, Month.February, 2024), // Carnival Monday
            new Date(13, Month.February, 2024), // Carnival Tuesday
            new Date(29, Month.March, 2024),    // Good Friday
            new Date(1, Month.May, 2024),       // Labour Day
            new Date(30, Month.May, 2024),      // Corpus Christi
            new Date(15, Month.November, 2024), // Republic Day
            new Date(20, Month.November, 2024), // Black Consciousness Day
            new Date(24, Month.December, 2024), // Christmas Eve
            new Date(25, Month.December, 2024), // Christmas
            new Date(31, Month.December, 2024), // last business day of the year
            // 2025
            new Date(1, Month.January, 2025),   // New Year's Day
            new Date(3, Month.March, 2025),     // Carnival Monday
            new Date(4, Month.March, 2025),     // Carnival Tuesday
            new Date(18, Month.April, 2025),    // Good Friday
            new Date(21, Month.April, 2025),    // Tiradentes
            new Date(1, Month.May, 2025),       // Labour Day
            new Date(19, Month.June, 2025),     // Corpus Christi
            new Date(20, Month.November, 2025), // Black Consciousness Day
            new Date(24, Month.December, 2025), // Christmas Eve
            new Date(25, Month.December, 2025), // Christmas
            new Date(31, Month.December, 2025), // last business day of the year
            // 2026
            new Date(1, Month.January, 2026),   // New Year's Day
            new Date(16, Month.February, 2026), // Carnival Monday
            new Date(17, Month.February, 2026), // Carnival Tuesday
            new Date(3, Month.April, 2026),     // Good Friday
            new Date(21, Month.April, 2026),    // Tiradentes
            new Date(1, Month.May, 2026),       // Labour Day
            new Date(4, Month.June, 2026),      // Corpus Christi
            new Date(7, Month.September, 2026), // Independence Day
            new Date(12, Month.October, 2026),  // Nossa Sra. Aparecida
            new Date(2, Month.November, 2026),  // All Souls' Day
            new Date(20, Month.November, 2026), // Black Consciousness Day
            new Date(24, Month.December, 2026), // Christmas Eve
            new Date(25, Month.December, 2026), // Christmas
            new Date(31, Month.December, 2026), // last business day of the year
         };

         Calendar c = new Brazil(Brazil.Market.Exchange);
         checkHolidayList(c.holidayList(new Date(1, Month.January, 2022), new Date(31, Month.December, 2026)), expectedHol);
      }

      [Fact]
      public void testBrazilHolidayRuleChanges()
      {
         Calendar settlement = new Brazil(Brazil.Market.Settlement);
         Calendar exchange = new Brazil(Brazil.Market.Exchange);

         QAssert.IsTrue(settlement.isBusinessDay(new Date(24, Month.December, 2024)));
         QAssert.IsTrue(exchange.isHoliday(new Date(24, Month.December, 2024)));

         // Sao Paulo City Day and Revolution Day are exchange holidays up to 2021 only
         QAssert.IsTrue(exchange.isHoliday(new Date(25, Month.January, 2021)));
         QAssert.IsTrue(exchange.isHoliday(new Date(9, Month.July, 2021)));
         QAssert.IsTrue(exchange.isBusinessDay(new Date(25, Month.January, 2022)));
         QAssert.IsTrue(exchange.isBusinessDay(new Date(25, Month.January, 2023)));
         QAssert.IsTrue(exchange.isBusinessDay(new Date(9, Month.July, 2024)));
         QAssert.IsTrue(exchange.isBusinessDay(new Date(9, Month.July, 2025)));
         // ...and never settlement holidays
         QAssert.IsTrue(settlement.isBusinessDay(new Date(25, Month.January, 2021)));
         QAssert.IsTrue(settlement.isBusinessDay(new Date(9, Month.July, 2021)));

         // Black Awareness Day is a national holiday since 2024
         QAssert.IsTrue(settlement.isBusinessDay(new Date(20, Month.November, 2023)));
         QAssert.IsTrue(settlement.isHoliday(new Date(20, Month.November, 2024)));
         QAssert.IsTrue(settlement.isHoliday(new Date(20, Month.November, 2025)));

         // Black Consciousness Day was not an exchange holiday in 2022 and 2023
         QAssert.IsTrue(exchange.isBusinessDay(new Date(20, Month.November, 2023)));
         QAssert.IsTrue(exchange.isHoliday(new Date(20, Month.November, 2024)));

         // Christmas Eve and the last business day of the year are exchange holidays only
         QAssert.IsTrue(exchange.isHoliday(new Date(24, Month.December, 2025)));
         QAssert.IsTrue(exchange.isHoliday(new Date(31, Month.December, 2025)));
         QAssert.IsTrue(settlement.isBusinessDay(new Date(24, Month.December, 2025)));
         QAssert.IsTrue(settlement.isBusinessDay(new Date(31, Month.December, 2025)));
         QAssert.IsTrue(exchange.isBusinessDay(new Date(30, Month.December, 2025)));

         // December 31st, 2022 is a Saturday: the exchange closes on Friday 30th
         QAssert.IsTrue(exchange.isBusinessDay(new Date(29, Month.December, 2022)));
         QAssert.IsTrue(exchange.isHoliday(new Date(30, Month.December, 2022)));
         QAssert.IsTrue(settlement.isBusinessDay(new Date(30, Month.December, 2022)));

         // December 31st, 2023 is a Sunday: the exchange closes on Friday 29th
         QAssert.IsTrue(exchange.isBusinessDay(new Date(28, Month.December, 2023)));
         QAssert.IsTrue(exchange.isHoliday(new Date(29, Month.December, 2023)));
         QAssert.IsTrue(settlement.isBusinessDay(new Date(29, Month.December, 2023)));
      }

      [Fact]
      public void testArgentinaCalendar()
      {
         Calendar calendar = new Argentina();
         QAssert.IsTrue(calendar.isHoliday(new Date(1, Month.January, 2024)));
         QAssert.IsTrue(calendar.isHoliday(new Date(28, Month.March, 2024)));     // Holy Thursday
         QAssert.IsTrue(calendar.isHoliday(new Date(29, Month.March, 2024)));     // Good Friday
         QAssert.IsTrue(calendar.isHoliday(new Date(2, Month.April, 2024)));      // Malvinas Day
         QAssert.IsTrue(calendar.isHoliday(new Date(17, Month.June, 2024)));      // Guemes
         QAssert.IsTrue(calendar.isHoliday(new Date(20, Month.June, 2024)));      // Belgrano
         QAssert.IsTrue(calendar.isHoliday(new Date(19, Month.August, 2024)));    // San Martin
         QAssert.IsTrue(calendar.isHoliday(new Date(24, Month.December, 2024)));
         QAssert.IsTrue(calendar.isHoliday(new Date(25, Month.December, 2024)));
         QAssert.IsTrue(calendar.isHoliday(new Date(24, Month.March, 2025)));     // Truth and Justice
         QAssert.IsTrue(calendar.isHoliday(new Date(31, Month.March, 2020)));     // Malvinas Day, moved
         QAssert.IsTrue(calendar.isBusinessDay(new Date(23, Month.February, 2009))); // before Carnival
         QAssert.IsTrue(calendar.isHoliday(new Date(15, Month.February, 2010)));  // Carnival
         QAssert.IsTrue(calendar.isHoliday(new Date(12, Month.February, 2024)));  // Carnival
         QAssert.IsTrue(calendar.isHoliday(new Date(13, Month.February, 2024)));  // Carnival
         QAssert.IsTrue(calendar.isHoliday(new Date(17, Month.June, 2022)));      // Guemes, on a Friday
         QAssert.IsTrue(calendar.isHoliday(new Date(21, Month.June, 2021)));      // Guemes, from Thursday
         QAssert.IsTrue(calendar.isHoliday(new Date(16, Month.June, 2025)));      // Guemes, from Tuesday
         QAssert.IsTrue(calendar.isBusinessDay(new Date(18, Month.June, 2018)));  // Guemes on a Sunday
         QAssert.IsTrue(calendar.isHoliday(new Date(28, Month.November, 2016)));  // National Sovereignty
         QAssert.IsTrue(calendar.isHoliday(new Date(18, Month.November, 2024)));  // National Sovereignty
         QAssert.IsTrue(calendar.isHoliday(new Date(24, Month.November, 2025)));  // National Sovereignty
         QAssert.IsTrue(calendar.isBusinessDay(new Date(20, Month.November, 2025)));
         QAssert.IsTrue(calendar.isBusinessDay(new Date(2, Month.April, 2020)));
         QAssert.IsTrue(calendar.isBusinessDay(new Date(2, Month.January, 2024)));
      }

      [Fact]
      public void testAustraliaCalendars()
      {
         Calendar settlement = new Australia(Australia.Market.Settlement);
         Calendar exchange = new Australia(Australia.Market.ASX);
         QAssert.IsTrue(settlement.isHoliday(new Date(1, Month.January, 2024)));
         QAssert.IsTrue(settlement.isHoliday(new Date(26, Month.January, 2024)));
         QAssert.IsTrue(settlement.isHoliday(new Date(25, Month.April, 2024)));
         QAssert.IsTrue(exchange.isHoliday(new Date(29, Month.March, 2024)));  // Good Friday
         QAssert.IsTrue(exchange.isHoliday(new Date(10, Month.June, 2024)));   // King's Birthday
         QAssert.IsTrue(exchange.isBusinessDay(new Date(2, Month.January, 2024)));
      }

      [Fact]
      public void testCanadaCalendars()
      {
         Calendar settlement = new Canada(Canada.Market.Settlement);
         Calendar exchange = new Canada(Canada.Market.TSX);
         QAssert.IsTrue(settlement.isHoliday(new Date(1, Month.January, 2024)));
         QAssert.IsTrue(settlement.isHoliday(new Date(19, Month.February, 2024))); // Family Day
         QAssert.IsTrue(settlement.isHoliday(new Date(1, Month.July, 2024)));
         QAssert.IsTrue(exchange.isHoliday(new Date(29, Month.March, 2024)));      // Good Friday
         QAssert.IsFalse(exchange.isHoliday(new Date(11, Month.November, 2024)));
         QAssert.IsTrue(exchange.isBusinessDay(new Date(2, Month.January, 2024)));
      }

      [Fact]
      public void testChileCalendar()
      {
         Calendar calendar = new Chile();
         QAssert.IsTrue(calendar.isHoliday(new Date(1, Month.January, 2024)));
         QAssert.IsTrue(calendar.isHoliday(new Date(29, Month.March, 2024))); // Good Friday
         QAssert.IsTrue(calendar.isHoliday(new Date(21, Month.May, 2024)));
         QAssert.IsTrue(calendar.isHoliday(new Date(18, Month.September, 2024)));
         QAssert.IsTrue(calendar.isHoliday(new Date(19, Month.September, 2024)));
         QAssert.IsTrue(calendar.isBusinessDay(new Date(2, Month.January, 2024)));
      }

      [Fact]
      public void testNewZealand()
      {
         var auckland = new NewZealand(NewZealand.Market.Auckland);
         var wellington = new NewZealand(NewZealand.Market.Wellington);
         var nzfma = new NewZealand(NewZealand.Market.NZFMA);

         foreach (var calendar in new Calendar[] { auckland, wellington, nzfma })
         {
            // mid-week New Year's day
            QAssert.IsTrue(calendar.isHoliday(new Date(1, Month.January, 2025)));
            QAssert.IsTrue(calendar.isHoliday(new Date(2, Month.January, 2025)));
            QAssert.IsTrue(calendar.isBusinessDay(new Date(3, Month.January, 2025)));
            // New Year's day on Sunday
            QAssert.IsTrue(calendar.isHoliday(new Date(1, Month.January, 2023)));
            QAssert.IsTrue(calendar.isHoliday(new Date(2, Month.January, 2023)));
            QAssert.IsTrue(calendar.isHoliday(new Date(3, Month.January, 2023)));
            QAssert.IsTrue(calendar.isBusinessDay(new Date(4, Month.January, 2023)));
            // New Year's day on Saturday
            QAssert.IsTrue(calendar.isHoliday(new Date(1, Month.January, 2022)));
            QAssert.IsTrue(calendar.isHoliday(new Date(2, Month.January, 2022)));
            QAssert.IsTrue(calendar.isHoliday(new Date(3, Month.January, 2022)));
            QAssert.IsTrue(calendar.isHoliday(new Date(4, Month.January, 2022)));
            QAssert.IsTrue(calendar.isBusinessDay(new Date(5, Month.January, 2022)));
            // New Year's day on Friday
            QAssert.IsTrue(calendar.isHoliday(new Date(1, Month.January, 2027)));
            QAssert.IsTrue(calendar.isHoliday(new Date(2, Month.January, 2027)));
            QAssert.IsTrue(calendar.isHoliday(new Date(3, Month.January, 2027)));
            QAssert.IsTrue(calendar.isHoliday(new Date(4, Month.January, 2027)));
            QAssert.IsTrue(calendar.isBusinessDay(new Date(5, Month.January, 2027)));

            // mid-week Christmas day
            QAssert.IsTrue(calendar.isHoliday(new Date(25, Month.December, 2024)));
            QAssert.IsTrue(calendar.isHoliday(new Date(26, Month.December, 2024)));
            QAssert.IsTrue(calendar.isBusinessDay(new Date(27, Month.December, 2024)));
            // Christmas day on Sunday
            QAssert.IsTrue(calendar.isHoliday(new Date(25, Month.December, 2022)));
            QAssert.IsTrue(calendar.isHoliday(new Date(26, Month.December, 2022)));
            QAssert.IsTrue(calendar.isHoliday(new Date(27, Month.December, 2022)));
            QAssert.IsTrue(calendar.isBusinessDay(new Date(28, Month.December, 2022)));
            // Christmas day on Saturday
            QAssert.IsTrue(calendar.isHoliday(new Date(25, Month.December, 2021)));
            QAssert.IsTrue(calendar.isHoliday(new Date(26, Month.December, 2021)));
            QAssert.IsTrue(calendar.isHoliday(new Date(27, Month.December, 2021)));
            QAssert.IsTrue(calendar.isHoliday(new Date(28, Month.December, 2021)));
            QAssert.IsTrue(calendar.isBusinessDay(new Date(29, Month.December, 2021)));
            // Christmas day on Friday
            QAssert.IsTrue(calendar.isHoliday(new Date(25, Month.December, 2026)));
            QAssert.IsTrue(calendar.isHoliday(new Date(26, Month.December, 2026)));
            QAssert.IsTrue(calendar.isHoliday(new Date(27, Month.December, 2026)));
            QAssert.IsTrue(calendar.isHoliday(new Date(28, Month.December, 2026)));
            QAssert.IsTrue(calendar.isBusinessDay(new Date(29, Month.December, 2026)));

            // Waitangi Day is moved to Monday but only since 2013
            QAssert.IsTrue(calendar.isHoliday(new Date(8, Month.February, 2021)));
            QAssert.IsTrue(calendar.isHoliday(new Date(7, Month.February, 2022)));
            QAssert.IsTrue(calendar.isBusinessDay(new Date(8, Month.February, 2010)));
            QAssert.IsTrue(calendar.isBusinessDay(new Date(7, Month.February, 2011)));

            // The same goes for ANZAC Day
            QAssert.IsTrue(calendar.isHoliday(new Date(27, Month.April, 2020)));
            QAssert.IsTrue(calendar.isHoliday(new Date(26, Month.April, 2021)));
            QAssert.IsTrue(calendar.isBusinessDay(new Date(27, Month.April, 2009)));
            QAssert.IsTrue(calendar.isBusinessDay(new Date(26, Month.April, 2010)));
         }

         // different Anniversary Day for the two calendars
         QAssert.IsTrue(auckland.isBusinessDay(new Date(22, Month.January, 2024)));
         QAssert.IsTrue(wellington.isHoliday(new Date(22, Month.January, 2024)));
         QAssert.IsTrue(auckland.isHoliday(new Date(29, Month.January, 2024)));
         QAssert.IsTrue(wellington.isBusinessDay(new Date(29, Month.January, 2024)));
         QAssert.IsTrue(auckland.isBusinessDay(new Date(19, Month.January, 2026)));
         QAssert.IsTrue(wellington.isHoliday(new Date(19, Month.January, 2026)));
         QAssert.IsTrue(auckland.isHoliday(new Date(26, Month.January, 2026)));
         QAssert.IsTrue(wellington.isBusinessDay(new Date(26, Month.January, 2026)));
         QAssert.IsTrue(auckland.isBusinessDay(new Date(25, Month.January, 2027)));
         QAssert.IsTrue(wellington.isHoliday(new Date(25, Month.January, 2027)));
         QAssert.IsTrue(auckland.isHoliday(new Date(1, Month.February, 2027)));
         QAssert.IsTrue(wellington.isBusinessDay(new Date(1, Month.February, 2027)));
         // NZFMA observes both anniversary days through the end of 2025
         QAssert.IsTrue(nzfma.isHoliday(new Date(22, Month.January, 2024)));
         QAssert.IsTrue(nzfma.isHoliday(new Date(29, Month.January, 2024)));
         QAssert.IsTrue(nzfma.isHoliday(new Date(20, Month.January, 2025)));
         QAssert.IsTrue(nzfma.isHoliday(new Date(27, Month.January, 2025)));
         // and neither from 2026 onward
         QAssert.IsTrue(nzfma.isBusinessDay(new Date(19, Month.January, 2026)));
         QAssert.IsTrue(nzfma.isBusinessDay(new Date(26, Month.January, 2026)));
         QAssert.IsTrue(nzfma.isBusinessDay(new Date(25, Month.January, 2027)));
         QAssert.IsTrue(nzfma.isBusinessDay(new Date(1, Month.February, 2027)));

         // the default calendar is Wellington
         QAssert.AreEqual(wellington.name(), new NewZealand().name());
      }

      [Fact]
      public void testHongKong()
      {
         // Testing Hong Kong Stock Exchange holiday list...

         Calendar calendar = new HongKong();
         Assert.Equal("Hong Kong stock exchange", calendar.name());
         Assert.True(calendar.isHoliday(new Date(6, Month.January, 2024))); // Saturday
         Assert.True(calendar.isHoliday(new Date(7, Month.January, 2024))); // Sunday
         Assert.True(calendar.isHoliday(new Date(1, Month.January, 2024)));
         Assert.True(calendar.isHoliday(new Date(29, Month.March, 2024))); // Good Friday
         Assert.True(calendar.isHoliday(new Date(1, Month.April, 2024)));  // Easter Monday
         Assert.True(calendar.isHoliday(new Date(1, Month.May, 2024)));
         Assert.True(calendar.isHoliday(new Date(1, Month.July, 2024)));
         Assert.True(calendar.isHoliday(new Date(1, Month.October, 2024)));
         Assert.True(calendar.isHoliday(new Date(25, Month.December, 2024)));
         Assert.True(calendar.isHoliday(new Date(26, Month.December, 2024)));
         Assert.True(calendar.isBusinessDay(new Date(2, Month.January, 2024)));

         // Historical exceptions and observed fixed holidays.
         Assert.True(calendar.isHoliday(new Date(22, Month.January, 2004)));
         Assert.True(calendar.isHoliday(new Date(5, Month.April, 2004)));
         Assert.True(calendar.isHoliday(new Date(2, Month.January, 2006))); // observed New Year

         var expected = new List<Date>
         {
            new Date(1, Month.January, 2026),  new Date(17, Month.February, 2026), new Date(18, Month.February, 2026),
            new Date(19, Month.February, 2026), new Date(3, Month.April, 2026),   new Date(6, Month.April, 2026),
            new Date(7, Month.April, 2026),   new Date(1, Month.May, 2026),       new Date(25, Month.May, 2026),
            new Date(19, Month.June, 2026),   new Date(1, Month.July, 2026),      new Date(1, Month.October, 2026),
            new Date(19, Month.October, 2026), new Date(25, Month.December, 2026)
         };
         Assert.Equal(expected.OrderBy(x => x).ToList(), calendar.holidayList(new Date(1, Month.January, 2026), new Date(31, Month.December, 2026)));
         var historical = new[]
         {
            new Date(23, Month.January, 2004), new Date(26, Month.May, 2004), new Date(9, Month.February, 2005),
            new Date(5, Month.May, 2006), new Date(17, Month.February, 2007), new Date(12, Month.May, 2008),
            new Date(4, Month.April, 2009), new Date(21, Month.May, 2010), new Date(3, Month.February, 2011),
            new Date(23, Month.January, 2012), new Date(17, Month.May, 2013), new Date(31, Month.January, 2014),
            new Date(19, Month.February, 2015), new Date(8, Month.February, 2016), new Date(3, Month.May, 2017),
            new Date(16, Month.February, 2018), new Date(5, Month.February, 2019), new Date(30, Month.April, 2020),
            new Date(12, Month.February, 2021), new Date(1, Month.February, 2022), new Date(5, Month.April, 2023),
            new Date(15, Month.May, 2024), new Date(5, Month.May, 2025)
         };
         foreach (var date in historical)
            Assert.True(calendar.isHoliday(date), date.ToString());

         // Buddha's birthday was on Saturday, April 28th, 2012
         Assert.True(calendar.isBusinessDay(new Date(10, Month.May, 2012)));

         // holidays moved to the next day not already a holiday
         var substitutes = new[]
         {
            new Date(2, Month.October, 2012), new Date(13, Month.May, 2019), new Date(6, Month.April, 2021)
         };
         foreach (var date in substitutes)
            Assert.True(calendar.isHoliday(date), date.ToString());

         // December 27th is a holiday when Christmas falls on a weekend
         var afterChristmas = new[]
         {
            new Date(27, Month.December, 2004), new Date(27, Month.December, 2005), new Date(27, Month.December, 2010),
            new Date(27, Month.December, 2011), new Date(27, Month.December, 2016), new Date(27, Month.December, 2021),
            new Date(27, Month.December, 2022), new Date(27, Month.December, 2027)
         };
         foreach (var date in afterChristmas)
            Assert.True(calendar.isHoliday(date), date.ToString());
         Assert.True(calendar.isBusinessDay(new Date(28, Month.December, 2026))); // Christmas on Friday

         var expected2027 = new List<Date>
         {
            new Date(1, Month.January, 2027),  new Date(8, Month.February, 2027), new Date(9, Month.February, 2027),
            new Date(26, Month.March, 2027),   new Date(29, Month.March, 2027),   new Date(5, Month.April, 2027),
            new Date(13, Month.May, 2027),     new Date(9, Month.June, 2027),     new Date(1, Month.July, 2027),
            new Date(16, Month.September, 2027), new Date(1, Month.October, 2027), new Date(8, Month.October, 2027),
            new Date(27, Month.December, 2027)
         };
         Assert.Equal(expected2027.OrderBy(x => x).ToList(), calendar.holidayList(new Date(1, Month.January, 2027), new Date(31, Month.December, 2027)));
      }

      [Fact]
      public void testIndonesiaCalendar()
      {
         // Testing Indonesia calendar...
         Calendar calendar = new Indonesia(Indonesia.Market.IDX);
         Assert.True(calendar.isHoliday(new Date(1, Month.January, 2024)));
         Assert.True(calendar.isHoliday(new Date(29, Month.March, 2024))); // Good Friday
         Assert.True(calendar.isHoliday(new Date(1, Month.May, 2024)));    // Labour Day
         Assert.True(calendar.isHoliday(new Date(1, Month.June, 2024)));   // Pancasila Day
         Assert.True(calendar.isHoliday(new Date(17, Month.August, 2024)));
         Assert.True(calendar.isHoliday(new Date(25, Month.December, 2024)));
         Assert.True(calendar.isHoliday(new Date(21, Month.January, 2005))); // Idul Adha
         Assert.True(calendar.isBusinessDay(new Date(2, Month.January, 2024)));
         var historical = new[]
         {
            new Date(9, Month.February, 2005), new Date(11, Month.March, 2005), new Date(24, Month.May, 2005),
            new Date(10, Month.January, 2006), new Date(30, Month.March, 2006), new Date(24, Month.October, 2006),
            new Date(19, Month.March, 2007), new Date(20, Month.December, 2007), new Date(7, Month.February, 2008),
            new Date(30, Month.September, 2008), new Date(26, Month.January, 2009), new Date(18, Month.September, 2009),
            new Date(3, Month.February, 2011), new Date(23, Month.January, 2012), new Date(24, Month.January, 2013),
            new Date(14, Month.January, 2014), new Date(19, Month.February, 2015), new Date(8, Month.February, 2016),
            new Date(2, Month.January, 2017), new Date(16, Month.February, 2018), new Date(5, Month.February, 2019),
            new Date(25, Month.March, 2020), new Date(12, Month.February, 2021), new Date(1, Month.February, 2022),
            new Date(23, Month.January, 2023), new Date(8, Month.February, 2024), new Date(27, Month.January, 2025),
            new Date(16, Month.January, 2026)
         };
         foreach (var date in historical)
            Assert.True(calendar.isHoliday(date), date.ToString());

         // all the weekday holidays of 2027
         var holidays2027 = new[]
         {
            new Date(1, Month.January, 2027), new Date(5, Month.January, 2027), new Date(5, Month.February, 2027),
            new Date(8, Month.March, 2027), new Date(9, Month.March, 2027), new Date(10, Month.March, 2027), new Date(11, Month.March, 2027),
            new Date(12, Month.March, 2027), new Date(15, Month.March, 2027), new Date(25, Month.March, 2027), new Date(26, Month.March, 2027),
            new Date(6, Month.May, 2027), new Date(17, Month.May, 2027), new Date(18, Month.May, 2027), new Date(19, Month.May, 2027),
            new Date(20, Month.May, 2027), new Date(1, Month.June, 2027), new Date(17, Month.August, 2027), new Date(24, Month.December, 2027),
            new Date(31, Month.December, 2027)
         };
         for (var d = new Date(1, Month.January, 2027); d <= new Date(31, Month.December, 2027); d++)
         {
            if (d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday)
               continue;
            bool expected = holidays2027.Contains(d);
            Assert.True(calendar.isHoliday(d) == expected, d.ToString());
         }
      }

      [Fact]
      public void testThailandCalendar()
      {
         // Testing Thailand calendar...
         Calendar calendar = new Thailand();
         Assert.True(calendar.isHoliday(new Date(1, Month.January, 2024)));
         Assert.True(calendar.isHoliday(new Date(15, Month.April, 2019))); // Songkran
         Assert.True(calendar.isBusinessDay(new Date(15, Month.April, 2020))); // cancelled
         Assert.True(calendar.isHoliday(new Date(4, Month.May, 2020)));
         Assert.True(calendar.isHoliday(new Date(3, Month.June, 2024)));
         Assert.True(calendar.isHoliday(new Date(29, Month.July, 2024))); // substitution
         Assert.True(calendar.isHoliday(new Date(14, Month.October, 2024))); // substitution
         Assert.True(calendar.isHoliday(new Date(2, Month.June, 2025))); // additional special holiday
         Assert.True(calendar.isHoliday(new Date(11, Month.August, 2025))); // additional special holiday
         Assert.True(calendar.isBusinessDay(new Date(2, Month.January, 2024)));
         var historical = new[]
         {
            new Date(5, Month.May, 2001),
            new Date(23, Month.February, 2005), new Date(23, Month.May, 2005), new Date(22, Month.July, 2005),
            new Date(13, Month.February, 2006), new Date(12, Month.June, 2006), new Date(11, Month.July, 2006),
            new Date(5, Month.March, 2007), new Date(31, Month.May, 2007), new Date(24, Month.December, 2007),
            new Date(21, Month.February, 2008), new Date(19, Month.May, 2008), new Date(17, Month.July, 2008),
            new Date(9, Month.February, 2009), new Date(1, Month.March, 2010), new Date(18, Month.February, 2011),
            new Date(2, Month.January, 2012), new Date(7, Month.May, 2012), new Date(4, Month.June, 2012),
            new Date(6, Month.May, 2013), new Date(23, Month.October, 2013),
            new Date(14, Month.February, 2014), new Date(4, Month.March, 2015), new Date(22, Month.February, 2016),
            new Date(13, Month.February, 2017), new Date(1, Month.March, 2018), new Date(4, Month.May, 2019),
            new Date(3, Month.June, 2019), new Date(12, Month.February, 2021), new Date(16, Month.February, 2022),
            new Date(6, Month.March, 2023)
         };
         foreach (var date in historical)
            Assert.True(calendar.isHoliday(date), date.ToString());
      }

      [Fact]
      public void testThailandHolidays2026And2027()
      {
         // Testing Thailand holiday lists for 2026 and 2027...

         // Bank of Thailand notifications No. 31/2568 and 26/2569 (2026) and No. 37/2569 (2027)
         var expectedHol = new List<Date>
         {
            new Date(1, Month.January, 2026),
            new Date(2, Month.January, 2026),
            new Date(3, Month.March, 2026),
            new Date(6, Month.April, 2026),
            new Date(13, Month.April, 2026),
            new Date(14, Month.April, 2026),
            new Date(15, Month.April, 2026),
            new Date(1, Month.May, 2026),
            new Date(4, Month.May, 2026),
            new Date(1, Month.June, 2026),
            new Date(3, Month.June, 2026),
            new Date(28, Month.July, 2026),
            new Date(29, Month.July, 2026),
            new Date(12, Month.August, 2026),
            new Date(13, Month.October, 2026),
            new Date(16, Month.October, 2026), // Bangkok only
            new Date(23, Month.October, 2026),
            new Date(7, Month.December, 2026),
            new Date(10, Month.December, 2026),
            new Date(16, Month.December, 2026), // https://www.bot.or.th/en/news-and-media/news/news-20261117.html
            new Date(31, Month.December, 2026),
            new Date(1, Month.January, 2027),
            new Date(22, Month.February, 2027),
            new Date(6, Month.April, 2027),
            new Date(13, Month.April, 2027),
            new Date(14, Month.April, 2027),
            new Date(15, Month.April, 2027),
            new Date(3, Month.May, 2027),
            new Date(4, Month.May, 2027),
            new Date(20, Month.May, 2027),
            new Date(3, Month.June, 2027),
            new Date(19, Month.July, 2027),
            new Date(28, Month.July, 2027),
            new Date(12, Month.August, 2027),
            new Date(13, Month.October, 2027),
            new Date(25, Month.October, 2027),
            new Date(6, Month.December, 2027),
            new Date(10, Month.December, 2027),
            new Date(31, Month.December, 2027)
         };

         Calendar c = new Thailand();
         Assert.Equal(expectedHol.OrderBy(x => x).ToList(), c.holidayList(new Date(1, Month.January, 2026), new Date(31, Month.December, 2027)));
      }

      [Fact]
      public void testSingaporeCalendar()
      {
         // Testing Singapore calendar...
         Calendar calendar = new Singapore();
         Assert.True(calendar.isHoliday(new Date(1, Month.January, 2024)));
         Assert.True(calendar.isHoliday(new Date(29, Month.March, 2024))); // Good Friday
         Assert.True(calendar.isHoliday(new Date(1, Month.May, 2024)));
         Assert.True(calendar.isHoliday(new Date(9, Month.August, 2024)));
         Assert.True(calendar.isHoliday(new Date(25, Month.December, 2024)));
         Assert.True(calendar.isBusinessDay(new Date(2, Month.January, 2024)));
      }

      [Fact]
      public void testMalaysia()
      {
         // Testing Malaysia holiday list...

         var expectedHol = new List<Date>
         {
            // 2024
            new Date(1, Month.January, 2024),    // New Year's Day
            new Date(25, Month.January, 2024),   // Thaipusam
            new Date(1, Month.February, 2024),   // Federal Territory Day
            new Date(12, Month.February, 2024),  // Chinese New Year (substitute)
            new Date(28, Month.March, 2024),     // Nuzul Al-Quran
            new Date(10, Month.April, 2024),     // Hari Raya Aidilfitri
            new Date(11, Month.April, 2024),     // Hari Raya Aidilfitri
            new Date(1, Month.May, 2024),        // Labour Day
            new Date(22, Month.May, 2024),       // Wesak Day
            new Date(3, Month.June, 2024),       // Agong's Birthday
            new Date(17, Month.June, 2024),      // Hari Raya Haji
            new Date(8, Month.July, 2024),       // Awal Muharram (substitute)
            new Date(16, Month.September, 2024), // Malaysia Day / Maulidur Rasul
            new Date(31, Month.October, 2024),   // Deepavali
            new Date(25, Month.December, 2024),  // Christmas Day

            // 2025
            new Date(1, Month.January, 2025),    // New Year's Day
            new Date(29, Month.January, 2025),   // Chinese New Year
            new Date(30, Month.January, 2025),   // Chinese New Year
            new Date(11, Month.February, 2025),  // Thaipusam
            new Date(18, Month.March, 2025),     // Nuzul Al-Quran
            new Date(31, Month.March, 2025),     // Hari Raya Aidilfitri
            new Date(1, Month.April, 2025),      // Hari Raya Aidilfitri
            new Date(1, Month.May, 2025),        // Labour Day
            new Date(12, Month.May, 2025),       // Wesak Day
            new Date(2, Month.June, 2025),       // Agong's Birthday
            new Date(27, Month.June, 2025),      // Awal Muharram
            new Date(1, Month.September, 2025),  // National Day (substitute)
            new Date(5, Month.September, 2025),  // Maulidur Rasul
            new Date(15, Month.September, 2025), // Malaysia Day (additional)
            new Date(16, Month.September, 2025), // Malaysia Day
            new Date(20, Month.October, 2025),   // Deepavali
            new Date(25, Month.December, 2025),  // Christmas Day
         };

         Calendar c = new Malaysia();
         Assert.Equal(expectedHol.OrderBy(x => x).ToList(), c.holidayList(new Date(1, Month.January, 2024), new Date(31, Month.December, 2025)));
      }

      [Fact]
      public void testMalaysiaVariableHolidays()
      {
         // Testing Malaysia variable holidays across the tabulated range...

         Calendar c = new Malaysia();

         // One festival per tabulated year, so that a date added out of order in the
         // holiday table is caught: the table is looked up with a binary search, and
         // an unsorted entry makes its neighbours unfindable.
         Assert.True(c.isHoliday(new Date(3, Month.February, 2015))); // Thaipusam
         Assert.True(c.isHoliday(new Date(24, Month.January, 2016)));
         Assert.True(c.isHoliday(new Date(9, Month.February, 2017)));
         Assert.True(c.isHoliday(new Date(31, Month.January, 2018)));
         Assert.True(c.isHoliday(new Date(21, Month.January, 2019)));
         Assert.True(c.isHoliday(new Date(9, Month.February, 2020)));
         Assert.True(c.isHoliday(new Date(28, Month.January, 2021)));
         Assert.True(c.isHoliday(new Date(18, Month.January, 2022)));
         Assert.True(c.isHoliday(new Date(5, Month.February, 2023)));
         Assert.True(c.isHoliday(new Date(25, Month.January, 2024)));
         Assert.True(c.isHoliday(new Date(11, Month.February, 2025)));
         Assert.True(c.isHoliday(new Date(22, Month.January, 2027)));

         Assert.True(c.isHoliday(new Date(19, Month.February, 2015))); // Chinese New Year
         Assert.True(c.isHoliday(new Date(8, Month.February, 2016)));
         Assert.True(c.isHoliday(new Date(28, Month.January, 2017)));
         Assert.True(c.isHoliday(new Date(16, Month.February, 2018)));
         Assert.True(c.isHoliday(new Date(5, Month.February, 2019)));
         Assert.True(c.isHoliday(new Date(25, Month.January, 2020)));
         Assert.True(c.isHoliday(new Date(12, Month.February, 2021)));
         Assert.True(c.isHoliday(new Date(1, Month.February, 2022)));
         Assert.True(c.isHoliday(new Date(22, Month.January, 2023)));
         Assert.True(c.isHoliday(new Date(10, Month.February, 2024)));
         Assert.True(c.isHoliday(new Date(29, Month.January, 2025)));
         Assert.True(c.isHoliday(new Date(17, Month.February, 2026)));
         Assert.True(c.isHoliday(new Date(6, Month.February, 2027)));
      }

      [Fact]
      public void testMalaysiaFixedHolidaysOutsideTabulatedRange()
      {
         // Testing Malaysia fixed holidays outside the tabulated range...

         Calendar c = new Malaysia();

         // The variable festivals are tabulated only for 2015-2027, but the
         // fixed-date federal holidays are rule-based and must hold in any year.
         Assert.True(c.isHoliday(new Date(1, Month.January, 2035)));   // New Year's Day
         Assert.True(c.isHoliday(new Date(1, Month.February, 2035)));  // Federal Territory Day
         Assert.True(c.isHoliday(new Date(1, Month.May, 2035)));       // Labour Day
         Assert.True(c.isHoliday(new Date(31, Month.August, 2035)));   // National Day
         Assert.True(c.isHoliday(new Date(25, Month.December, 2035))); // Christmas Day

         // Malaysia Day only became a federal holiday in 2010.
         Assert.True(c.isHoliday(new Date(16, Month.September, 2035)));
         Assert.True(c.isBusinessDay(new Date(16, Month.September, 2009)));
      }

      [Fact]
      public void testPhilippines()
      {
         // Testing Philippine holiday list...

         var expectedHol = new List<Date>
         {
            // 2024
            new Date(1, Month.January, 2024),   // New Year's Day
            new Date(9, Month.February, 2024),  // Additional special (non-working) day
            // Saturday: {10, February, 2024},  // Chinese New Year
            new Date(28, Month.March, 2024),    // Maundy Thursday
            new Date(29, Month.March, 2024),    // Good Friday
            // Saturday: {30, March, 2024},     // Black Saturday
            new Date(9, Month.April, 2024),     // Araw ng Kagitingan
            new Date(10, Month.April, 2024),    // Eid'l Fitr
            new Date(1, Month.May, 2024),       // Labor Day
            new Date(12, Month.June, 2024),     // Independence Day
            new Date(17, Month.June, 2024),     // Eid'l Adha
            new Date(24, Month.July, 2024),     // Exchange closed by Typhoon Carina
            new Date(23, Month.August, 2024),   // Ninoy Aquino Day, moved from August 21st
            new Date(26, Month.August, 2024),   // National Heroes Day
            new Date(1, Month.November, 2024),  // All Saints' Day
            // Saturday: {2, November, 2024},   // All Souls' Day
            // Saturday: {30, November, 2024},  // Bonifacio Day
            // Sunday: {8, December, 2024},     // Immaculate Conception
            new Date(24, Month.December, 2024), // Christmas Eve
            new Date(25, Month.December, 2024), // Christmas Day
            new Date(30, Month.December, 2024), // Rizal Day
            new Date(31, Month.December, 2024), // Last Day of the Year

            // 2025
            new Date(1, Month.January, 2025),   // New Year's Day
            new Date(29, Month.January, 2025),  // Chinese New Year
            new Date(1, Month.April, 2025),     // Eid'l Fitr
            new Date(9, Month.April, 2025),     // Araw ng Kagitingan
            new Date(17, Month.April, 2025),    // Maundy Thursday
            new Date(18, Month.April, 2025),    // Good Friday
            // Saturday: {19, April, 2025},     // Black Saturday
            new Date(1, Month.May, 2025),       // Labor Day
            new Date(12, Month.May, 2025),      // National and local elections
            new Date(6, Month.June, 2025),      // Eid'l Adha
            new Date(12, Month.June, 2025),     // Independence Day
            // Sunday: {27, July, 2025},        // Iglesia ni Cristo anniversary
            new Date(21, Month.August, 2025),   // Ninoy Aquino Day
            new Date(25, Month.August, 2025),   // National Heroes Day
            new Date(31, Month.October, 2025),  // Additional special (non-working) day
            // Saturday: {1, November, 2025},   // All Saints' Day
            // Sunday: {30, November, 2025},    // Bonifacio Day
            new Date(8, Month.December, 2025),  // Immaculate Conception
            new Date(24, Month.December, 2025), // Christmas Eve
            new Date(25, Month.December, 2025), // Christmas Day
            new Date(30, Month.December, 2025), // Rizal Day
            new Date(31, Month.December, 2025), // Last Day of the Year

            // 2026
            new Date(1, Month.January, 2026),   // New Year's Day
            new Date(17, Month.February, 2026), // Chinese New Year
            new Date(20, Month.March, 2026),    // Eid'l Fitr
            new Date(2, Month.April, 2026),     // Maundy Thursday
            new Date(3, Month.April, 2026),     // Good Friday
            // Saturday: {4, April, 2026},      // Black Saturday
            new Date(9, Month.April, 2026),     // Araw ng Kagitingan
            new Date(1, Month.May, 2026),       // Labor Day
            new Date(27, Month.May, 2026),      // Eid'l Adha
            new Date(12, Month.June, 2026),     // Independence Day
            new Date(21, Month.August, 2026),   // Ninoy Aquino Day
            new Date(31, Month.August, 2026),   // National Heroes Day
            // Sunday: {1, November, 2026},     // All Saints' Day
            new Date(2, Month.November, 2026),  // All Souls' Day
            new Date(30, Month.November, 2026), // Bonifacio Day
            new Date(8, Month.December, 2026),  // Immaculate Conception
            new Date(24, Month.December, 2026), // Christmas Eve
            new Date(25, Month.December, 2026), // Christmas Day
            new Date(30, Month.December, 2026), // Rizal Day
            new Date(31, Month.December, 2026), // Last Day of the Year

            // 2027
            new Date(1, Month.January, 2027),   // New Year's Day
            // Saturday: {6, February, 2027},   // Chinese New Year
            new Date(10, Month.March, 2027),    // Eid'l Fitr (date still to be proclaimed)
            new Date(25, Month.March, 2027),    // Maundy Thursday
            new Date(26, Month.March, 2027),    // Good Friday
            // Saturday: {27, March, 2027},     // Black Saturday
            new Date(9, Month.April, 2027),     // Araw ng Kagitingan
            // Saturday: {1, May, 2027},        // Labor Day
            new Date(17, Month.May, 2027),      // Eid'l Adha (date still to be proclaimed)
            // Saturday: {12, June, 2027},      // Independence Day
            // Saturday: {21, August, 2027},    // Ninoy Aquino Day
            new Date(30, Month.August, 2027),   // National Heroes Day
            new Date(1, Month.November, 2027),  // All Saints' Day
            new Date(2, Month.November, 2027),  // All Souls' Day
            new Date(30, Month.November, 2027), // Bonifacio Day
            new Date(8, Month.December, 2027),  // Immaculate Conception
            new Date(24, Month.December, 2027), // Christmas Eve
            // Saturday: {25, December, 2027},  // Christmas Day
            new Date(30, Month.December, 2027), // Rizal Day
            new Date(31, Month.December, 2027), // Last Day of the Year
         };

         Calendar c = new Philippines();
         Assert.Equal(expectedHol.OrderBy(x => x).ToList(), c.holidayList(new Date(1, Month.January, 2024), new Date(31, Month.December, 2027)));

         // The EDSA anniversary is a special working day in 2027.
         Assert.True(c.isBusinessDay(new Date(25, Month.February, 2027)));
      }

      [Fact]
      public void testPhilippinesTransferredHolidays()
      {
         // Testing Philippine transferred and withdrawn holidays...

         Calendar c = new Philippines();

         // Araw ng Kagitingan was moved from April 9th (a Sunday) to April 10th
         // in 2023, and Bonifacio Day from November 30th to November 27th.
         Assert.True(c.isHoliday(new Date(10, Month.April, 2023)));
         Assert.True(c.isBusinessDay(new Date(30, Month.November, 2023)));
         Assert.True(c.isHoliday(new Date(27, Month.November, 2023)));

         // Ninoy Aquino Day was moved from August 21st to August 23rd in 2024.
         Assert.True(c.isBusinessDay(new Date(21, Month.August, 2024)));
         Assert.True(c.isHoliday(new Date(23, Month.August, 2024)));

         // The Last Day of the Year was declared a special working day in 2021.
         Assert.True(c.isBusinessDay(new Date(31, Month.December, 2021)));
         Assert.True(c.isHoliday(new Date(31, Month.December, 2020)));

         // The EDSA anniversary was a special non-working day up to 2023 and a
         // special working day from 2025.
         Assert.True(c.isHoliday(new Date(25, Month.February, 2022)));
         Assert.True(c.isHoliday(new Date(24, Month.February, 2023)));
         Assert.True(c.isBusinessDay(new Date(25, Month.February, 2025)));

         // The exchange was closed by the COVID-19 trading suspension.
         Assert.True(c.isHoliday(new Date(17, Month.March, 2020)));
         Assert.True(c.isHoliday(new Date(18, Month.March, 2020)));
         Assert.True(c.isBusinessDay(new Date(19, Month.March, 2020)));
      }

      [Fact]
      public void testPhilippinesFixedHolidaysOutsideTabulatedRange()
      {
         // Testing Philippine fixed holidays outside the tabulated range...

         Calendar c = new Philippines();

         // The proclaimed festivals are tabulated only for 2020-2027, but the
         // rule-based holidays must hold in any year.
         Assert.True(c.isHoliday(new Date(1, Month.January, 2035)));   // New Year's Day
         Assert.True(c.isHoliday(new Date(9, Month.April, 2035)));     // Araw ng Kagitingan
         Assert.True(c.isHoliday(new Date(1, Month.May, 2035)));       // Labor Day
         Assert.True(c.isHoliday(new Date(12, Month.June, 2035)));     // Independence Day
         Assert.True(c.isHoliday(new Date(21, Month.August, 2035)));   // Ninoy Aquino Day
         Assert.True(c.isHoliday(new Date(27, Month.August, 2035)));   // National Heroes Day
         Assert.True(c.isHoliday(new Date(1, Month.November, 2035)));  // All Saints' Day
         Assert.True(c.isHoliday(new Date(30, Month.November, 2035))); // Bonifacio Day
         Assert.True(c.isHoliday(new Date(25, Month.December, 2035))); // Christmas Day
         Assert.True(c.isHoliday(new Date(31, Month.December, 2035))); // Last Day of the Year

         // National Heroes Day is the last Monday of August, not a fixed date.
         Assert.True(c.isBusinessDay(new Date(20, Month.August, 2035)));

         // Ninoy Aquino Day became a holiday under RA 9256 in 2004, and the Feast
         // of the Immaculate Conception under RA 10966 in 2018.
         Assert.True(c.isBusinessDay(new Date(21, Month.August, 2003)));
         Assert.True(c.isBusinessDay(new Date(8, Month.December, 2015)));
      }

      [Fact]
      public void testIndia()
      {
         // Testing India (NSE) clearing holiday list...

         var expectedHol = new List<Date>
         {
            // 2026
            // Municipal Corporation Election - Maharashtra
            new Date(15, Month.January, 2026),
            // Republic Day
            new Date(26, Month.January, 2026),
            // Chatrapati Shivaji Jayanti
            new Date(19, Month.February, 2026),
            // Holi
            new Date(3, Month.March, 2026),
            // Gudi Padwa
            new Date(19, Month.March, 2026),
            // Ram Navami
            new Date(26, Month.March, 2026),
            // Mahavir Jayanti
            new Date(31, Month.March, 2026),
            // Annual Bank Closing
            new Date(1, Month.April, 2026),
            // Good Friday
            new Date(3, Month.April, 2026),
            // Ambedkar Jayanti
            new Date(14, Month.April, 2026),
            // May Day
            new Date(1, Month.May, 2026),
            // Bakri Id
            new Date(28, Month.May, 2026),
            // Muharram
            new Date(26, Month.June, 2026),
            // Id-E-Milad
            new Date(26, Month.August, 2026),
            // Ganesh Chaturthi
            new Date(14, Month.September, 2026),
            // Gandhi Jayanti
            new Date(2, Month.October, 2026),
            // Dussehra
            new Date(20, Month.October, 2026),
            // Diwali - Balipratipada
            new Date(10, Month.November, 2026),
            // Gurunank Jayanti
            new Date(24, Month.November, 2026),
            // Christmas
            new Date(25, Month.December, 2026),
         };

         // The following 2026 holidays fall on weekends and are
         // therefore not included above:
         // Mahashivratri:      15-Feb-2026 (Sunday)
         // Id-Ul-Fitr:         21-Mar-2026 (Saturday)
         // Independence Day:   15-Aug-2026 (Saturday)
         // Diwali Laxmi Pujan: 08-Nov-2026 (Sunday)

         Calendar c = new India();
         Assert.Equal(expectedHol.OrderBy(x => x).ToList(), c.holidayList(new Date(1, Month.January, 2026), new Date(31, Month.December, 2026)));

         // 2027, from NSE Clearing circular NCL/CMPT/78129
         var expectedHol2027 = new List<Date>
         {
            new Date(26, Month.January, 2027),   // Republic Day
            new Date(19, Month.February, 2027),  // Chhatrapati Shivaji Maharaj Jayanti
            new Date(10, Month.March, 2027),     // Ramzan Id
            new Date(22, Month.March, 2027),     // Holi
            new Date(26, Month.March, 2027),     // Good Friday
            new Date(1, Month.April, 2027),      // Annual Bank Closing
            new Date(7, Month.April, 2027),      // Gudi Padwa
            new Date(14, Month.April, 2027),     // Ambedkar Jayanti
            new Date(15, Month.April, 2027),     // Ram Navami
            new Date(19, Month.April, 2027),     // Mahavir Jayanti
            new Date(17, Month.May, 2027),       // Bakri Id
            new Date(20, Month.May, 2027),       // Buddha Pournima
            new Date(16, Month.June, 2027),      // Moharram
            new Date(29, Month.October, 2027),   // Diwali - Laxmi Pujan
         };
         Assert.Equal(expectedHol2027.OrderBy(x => x).ToList(), c.holidayList(new Date(1, Month.January, 2027), new Date(31, Month.December, 2027)));

         // 2025, from NSE Clearing circular NCL/CMPT/65916 and the later
         // addition of September 8th (NCL/CMPT/70039)
         var expectedHol2025 = new List<Date>
         {
            new Date(19, Month.February, 2025),  // Chhatrapati Shivaji Maharaj Jayanti
            new Date(26, Month.February, 2025),  // Mahashivratri
            new Date(14, Month.March, 2025),     // Holi
            new Date(31, Month.March, 2025),     // Ramzan Id
            new Date(1, Month.April, 2025),      // Annual Bank Closing
            new Date(10, Month.April, 2025),     // Mahavir Jayanti
            new Date(14, Month.April, 2025),     // Ambedkar Jayanti
            new Date(18, Month.April, 2025),     // Good Friday
            new Date(1, Month.May, 2025),        // Maharashtra Day
            new Date(12, Month.May, 2025),       // Buddha Pournima
            new Date(15, Month.August, 2025),    // Independence Day
            new Date(27, Month.August, 2025),    // Ganesh Chaturthi
            new Date(5, Month.September, 2025),  // Id-E-Milad
            new Date(8, Month.September, 2025),  // Id-E-Milad (moved)
            new Date(2, Month.October, 2025),    // Gandhi Jayanti
            new Date(21, Month.October, 2025),   // Diwali - Laxmi Pujan
            new Date(22, Month.October, 2025),   // Diwali - Balipratipada
            new Date(5, Month.November, 2025),   // Gurunank Jayanti
            new Date(25, Month.December, 2025),  // Christmas
         };
         Assert.Equal(expectedHol2025.OrderBy(x => x).ToList(), c.holidayList(new Date(1, Month.January, 2025), new Date(31, Month.December, 2025)));

         // 2015-2018, from the NSCCL circulars NSE/CMPT/28438, NSE/CMPT/31421,
         // NSCCL/CMPT/33820 and NSCCL/CMPT/36634
         var expectedHol2015To2018 = new List<Date>
         {
            new Date(26, Month.January, 2015),   // Republic Day
            new Date(17, Month.February, 2015),  // Mahashivratri
            new Date(19, Month.February, 2015),  // Chhatrapati Shivaji Maharaj Jayanti
            new Date(6, Month.March, 2015),      // Holi
            new Date(1, Month.April, 2015),      // Annual Bank Closing
            new Date(2, Month.April, 2015),      // Mahavir Jayanti
            new Date(3, Month.April, 2015),      // Good Friday
            new Date(14, Month.April, 2015),     // Ambedkar Jayanti
            new Date(1, Month.May, 2015),        // Maharashtra Day
            new Date(4, Month.May, 2015),        // Buddha Pournima
            new Date(1, Month.July, 2015),       // Annual Closing of RBI
            new Date(18, Month.August, 2015),    // Parsi New Year
            new Date(17, Month.September, 2015), // Ganesh Chaturthi
            new Date(25, Month.September, 2015), // Bakri Id
            new Date(2, Month.October, 2015),    // Gandhi Jayanti
            new Date(22, Month.October, 2015),   // Dasera
            new Date(11, Month.November, 2015),  // Diwali - Laxmi Pujan
            new Date(12, Month.November, 2015),  // Diwali - Balipratipada
            new Date(25, Month.November, 2015),  // Gurunank Jayanti
            new Date(24, Month.December, 2015),  // Id-E-Milad
            new Date(25, Month.December, 2015),  // Christmas

            new Date(26, Month.January, 2016),   // Republic Day
            new Date(19, Month.February, 2016),  // Chhatrapati Shivaji Maharaj Jayanti
            new Date(7, Month.March, 2016),      // Mahashivratri
            new Date(24, Month.March, 2016),     // Holi
            new Date(25, Month.March, 2016),     // Good Friday
            new Date(1, Month.April, 2016),      // Annual Bank Closing
            new Date(8, Month.April, 2016),      // Gudi Padwa
            new Date(14, Month.April, 2016),     // Ambedkar Jayanti
            new Date(15, Month.April, 2016),     // Ram Navami
            new Date(19, Month.April, 2016),     // Mahavir Jayanti
            new Date(6, Month.July, 2016),       // Ramzan Id
            new Date(15, Month.August, 2016),    // Independence Day
            new Date(17, Month.August, 2016),    // Parsi New Year
            new Date(5, Month.September, 2016),  // Ganesh Chaturthi
            new Date(13, Month.September, 2016), // Bakri Id
            new Date(11, Month.October, 2016),   // Dasera
            new Date(12, Month.October, 2016),   // Moharram
            new Date(31, Month.October, 2016),   // Diwali - Balipratipada
            new Date(14, Month.November, 2016),  // Gurunank Jayanti
            new Date(12, Month.December, 2016),  // Id-E-Milad

            new Date(26, Month.January, 2017),   // Republic Day
            new Date(24, Month.February, 2017),  // Mahashivratri
            new Date(13, Month.March, 2017),     // Holi
            new Date(28, Month.March, 2017),     // Gudi Padwa
            new Date(4, Month.April, 2017),      // Ram Navami
            new Date(14, Month.April, 2017),     // Good Friday, Ambedkar Jayanti
            new Date(1, Month.May, 2017),        // Maharashtra Day
            new Date(10, Month.May, 2017),       // Buddha Pournima
            new Date(26, Month.June, 2017),      // Ramzan Id
            new Date(15, Month.August, 2017),    // Independence Day
            new Date(17, Month.August, 2017),    // Parsi New Year
            new Date(25, Month.August, 2017),    // Ganesh Chaturthi
            new Date(2, Month.October, 2017),    // Gandhi Jayanti
            new Date(19, Month.October, 2017),   // Diwali - Laxmi Pujan
            new Date(20, Month.October, 2017),   // Diwali - Balipratipada
            new Date(1, Month.December, 2017),   // Id-E-Milad
            new Date(25, Month.December, 2017),  // Christmas

            new Date(26, Month.January, 2018),   // Republic Day
            new Date(13, Month.February, 2018),  // Mahashivratri
            new Date(19, Month.February, 2018),  // Chhatrapati Shivaji Maharaj Jayanti
            new Date(2, Month.March, 2018),      // Holi
            new Date(29, Month.March, 2018),     // Mahavir Jayanti
            new Date(30, Month.March, 2018),     // Good Friday
            new Date(30, Month.April, 2018),     // Buddha Pournima
            new Date(1, Month.May, 2018),        // Maharashtra Day
            new Date(15, Month.August, 2018),    // Independence Day
            new Date(17, Month.August, 2018),    // Parsi New Year
            new Date(22, Month.August, 2018),    // Bakri Id
            new Date(13, Month.September, 2018), // Ganesh Chaturthi
            new Date(20, Month.September, 2018), // Moharram
            new Date(2, Month.October, 2018),    // Gandhi Jayanti
            new Date(18, Month.October, 2018),   // Dasera
            new Date(7, Month.November, 2018),   // Diwali - Laxmi Pujan
            new Date(8, Month.November, 2018),   // Diwali - Balipratipada
            new Date(21, Month.November, 2018),  // Id-E-Milad
            new Date(23, Month.November, 2018),  // Gurunank Jayanti
            new Date(25, Month.December, 2018),  // Christmas
         };
         Assert.Equal(expectedHol2015To2018.OrderBy(x => x).ToList(), c.holidayList(new Date(1, Month.January, 2015), new Date(31, Month.December, 2018)));

         // 2021-2022, from the NSE Clearing circulars NCL/CMPT/46687 and NCL/CMPT/50630
         var expectedHol2021To2022 = new List<Date>
         {
            new Date(26, Month.January, 2021),   // Republic Day
            new Date(19, Month.February, 2021),  // Chhatrapati Shivaji Maharaj Jayanti
            new Date(11, Month.March, 2021),     // Mahashivratri
            new Date(29, Month.March, 2021),     // Holi
            new Date(1, Month.April, 2021),      // Annual Bank Closing
            new Date(2, Month.April, 2021),      // Good Friday
            new Date(13, Month.April, 2021),     // Gudi Padwa
            new Date(14, Month.April, 2021),     // Ambedkar Jayanti
            new Date(21, Month.April, 2021),     // Ram Navami
            new Date(13, Month.May, 2021),       // Ramzan Id
            new Date(26, Month.May, 2021),       // Buddha Pournima
            new Date(21, Month.July, 2021),      // Bakri Id
            new Date(16, Month.August, 2021),    // Parsi New Year
            new Date(19, Month.August, 2021),    // Moharram
            new Date(10, Month.September, 2021), // Ganesh Chaturthi
            new Date(15, Month.October, 2021),   // Dasera
            new Date(19, Month.October, 2021),   // Id-E-Milad
            new Date(4, Month.November, 2021),   // Diwali - Laxmi Pujan
            new Date(5, Month.November, 2021),   // Diwali - Balipratipada
            new Date(19, Month.November, 2021),  // Gurunank Jayanti

            new Date(26, Month.January, 2022),   // Republic Day
            new Date(1, Month.March, 2022),      // Mahashivratri
            new Date(18, Month.March, 2022),     // Holi
            new Date(1, Month.April, 2022),      // Annual Bank Closing
            new Date(14, Month.April, 2022),     // Ambedkar Jayanti, Mahavir Jayanti
            new Date(15, Month.April, 2022),     // Good Friday
            new Date(3, Month.May, 2022),        // Ramzan Id
            new Date(16, Month.May, 2022),       // Buddha Pournima
            new Date(9, Month.August, 2022),     // Moharram
            new Date(15, Month.August, 2022),    // Independence Day
            new Date(16, Month.August, 2022),    // Parsi New Year
            new Date(31, Month.August, 2022),    // Ganesh Chaturthi
            new Date(5, Month.October, 2022),    // Dasera
            new Date(24, Month.October, 2022),   // Diwali - Laxmi Pujan
            new Date(26, Month.October, 2022),   // Diwali - Balipratipada
            new Date(8, Month.November, 2022),   // Gurunank Jayanti
         };
         Assert.Equal(expectedHol2021To2022.OrderBy(x => x).ToList(), c.holidayList(new Date(1, Month.January, 2021), new Date(31, Month.December, 2022)));

         var historical = new[]
         {
            new Date(21, Month.January, 2005), new Date(11, Month.January, 2006), new Date(1, Month.January, 2007),
            new Date(6, Month.March, 2008), new Date(8, Month.January, 2009), new Date(1, Month.January, 2010),
            new Date(2, Month.March, 2011), new Date(20, Month.February, 2012), new Date(27, Month.March, 2013),
            new Date(27, Month.February, 2014), new Date(19, Month.February, 2019), new Date(19, Month.February, 2020),
            new Date(19, Month.February, 2021), new Date(1, Month.March, 2022), new Date(7, Month.March, 2023),
            new Date(22, Month.January, 2024), new Date(18, Month.September, 2024), new Date(20, Month.November, 2024),
            new Date(19, Month.February, 2025)
         };
         foreach (var date in historical)
            Assert.True(c.isHoliday(date), date.ToString());
      }
      [Fact]
      public void testGreeceAthensExchange()
      {
         // Athens Exchange holidays from the exchange's 2025, 2026 and 2027 trading calendars
         var expectedHol = new List<Date>
         {
            new Date(1, Month.January, 2025),
            new Date(6, Month.January, 2025),
            new Date(3, Month.March, 2025),
            new Date(25, Month.March, 2025),
            new Date(18, Month.April, 2025),
            new Date(21, Month.April, 2025),
            new Date(1, Month.May, 2025),
            new Date(9, Month.June, 2025),
            new Date(15, Month.August, 2025),
            new Date(28, Month.October, 2025),
            new Date(24, Month.December, 2025),
            new Date(25, Month.December, 2025),
            new Date(26, Month.December, 2025),
            new Date(1, Month.January, 2026),
            new Date(6, Month.January, 2026),
            new Date(23, Month.February, 2026),
            new Date(25, Month.March, 2026),
            new Date(3, Month.April, 2026),
            new Date(6, Month.April, 2026),
            new Date(10, Month.April, 2026),
            new Date(13, Month.April, 2026),
            new Date(1, Month.May, 2026),
            new Date(1, Month.June, 2026),
            new Date(28, Month.October, 2026),
            new Date(24, Month.December, 2026),
            new Date(25, Month.December, 2026),
            new Date(1, Month.January, 2027),
            new Date(6, Month.January, 2027),
            new Date(15, Month.March, 2027),
            new Date(25, Month.March, 2027),
            new Date(26, Month.March, 2027),
            new Date(29, Month.March, 2027),
            new Date(30, Month.April, 2027),
            new Date(3, Month.May, 2027),
            new Date(21, Month.June, 2027),
            new Date(28, Month.October, 2027),
            new Date(24, Month.December, 2027),
            new Date(31, Month.December, 2027)
         };

         Calendar c = new Greece(Greece.Market.ASE);
         var hol = c.holidayList(new Date(1, Month.January, 2025), new Date(31, Month.December, 2027));
         Assert.Equal(expectedHol, hol);
      }

      [Fact]
      public void testGreecePublic()
      {
         // Greek public holidays in 2026 falling on weekdays
         // (Orthodox Easter Tuesday and Christmas Eve are not public holidays)
         var expectedHol = new List<Date>
         {
            new Date(1, Month.January, 2026),
            new Date(6, Month.January, 2026),
            new Date(23, Month.February, 2026),
            new Date(25, Month.March, 2026),
            new Date(10, Month.April, 2026),
            new Date(13, Month.April, 2026),
            new Date(1, Month.May, 2026),
            new Date(1, Month.June, 2026),
            new Date(28, Month.October, 2026),
            new Date(25, Month.December, 2026)
         };

         Calendar c = new Greece(Greece.Market.Public);
         var hol = c.holidayList(new Date(1, Month.January, 2026), new Date(31, Month.December, 2026));
         Assert.Equal(expectedHol, hol);
      }

      [Fact]
      public void testColombiaNewYearsEve()
      {
         // December 31st is a non-trading day of the Colombian stock exchange
         Calendar c = new Colombia();
         Assert.True(c.isHoliday(new Date(31, Month.December, 2024)));
         Assert.True(c.isHoliday(new Date(31, Month.December, 2025)));
         Assert.True(c.isHoliday(new Date(31, Month.December, 2026)));
         Assert.True(c.isHoliday(new Date(31, Month.December, 2027)));
         // Christmas Eve is a trading day
         Assert.True(c.isBusinessDay(new Date(24, Month.December, 2026)));
      }

   }
}

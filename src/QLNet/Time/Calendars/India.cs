/*
 Copyright (C) 2008-2024 Andrea Maggiulli (a.maggiulli@gmail.com)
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
   /// Indian calendars
   /// </summary>
   /// <remarks>
   /// Clearing holidays for the National Stock Exchange
   /// (data from http://www.nse-india.com/):
   /// Saturdays
   /// Sundays
   /// Republic Day, January 26th
   /// Good Friday
   /// Ambedkar Jayanti, April 14th
   /// May Day, May 1st
   /// Independence Day, August 15th
   /// Gandhi Jayanti, October 2nd
   /// Christmas, December 25th
   ///
   /// Other holidays for which no rule is given
   /// (data available for 2005-2027 only:)
   /// Bakri Id
   /// Moharram
   /// Mahashivratri
   /// Holi
   /// Ram Navami
   /// Mahavir Jayanti
   /// Id-E-Milad
   /// Maharashtra Day
   /// Buddha Pournima
   /// Ganesh Chaturthi
   /// Dasara
   /// Laxmi Puja
   /// Bhaubeej
   /// Ramzan Id
   /// Guru Nanak Jayanti
   /// </remarks>
   public class India : Calendar
   {
      public enum Market
      {
         /// <summary>
         /// National Stock Exchange
         /// </summary>
         NSE
      }

      public India() : this(Market.NSE) { }

      public India(Market m) : base()
      {
         _impl = m switch
         {
            Market.NSE => Impl.Singleton,
            _ => throw new ArgumentException("Unknown market: " + m)
         };
      }

      private class Impl : WesternImpl
      {
         public static readonly Impl Singleton = new();
         private Impl() { }

         public override string name() { return "National Stock Exchange of India"; }
         public override bool isBusinessDay(Date date)
         {
            var w = date.DayOfWeek;
            int d = date.Day;
            var m = (Month)date.Month;
            var y = date.Year;
            int dd = date.DayOfYear;
            var em = easterMonday(y);

            if (isWeekend(w)
               // Republic Day
               || (d == 26 && m == Month.January)
               // Good Friday
               || (dd == em - 3)
               // Ambedkar Jayanti
               || (d == 14 && m == Month.April)
               // May Day
               || (d == 1 && m == Month.May)
               // Independence Day
               || (d == 15 && m == Month.August)
               // Gandhi Jayanti
               || (d == 2 && m == Month.October)
               // Christmas
               || (d == 25 && m == Month.December))
               return false;

            switch (y)
            {
               case 2005:
                  // Moharram, Holi, Maharashtra Day, and Ramzan Id fall
                  // on Saturday or Sunday in 2005
                  if ( // Bakri Id
                     (d == 21 && m == Month.January)
                     // Ganesh Chaturthi
                     || (d == 7 && m == Month.September)
                     // Dasara
                     || (d == 12 && m == Month.October)
                     // Laxmi Puja
                     || (d == 1 && m == Month.November)
                     // Bhaubeej
                     || (d == 3 && m == Month.November)
                     // Guru Nanak Jayanti
                     || (d == 15 && m == Month.November))
                     return false;
                  break;

               case 2006:
                  if ( // Bakri Id
                     (d == 11 && m == Month.January)
                     // Moharram
                     || (d == 9 && m == Month.February)
                     // Holi
                     || (d == 15 && m == Month.March)
                     // Ram Navami
                     || (d == 6 && m == Month.April)
                     // Mahavir Jayanti
                     || (d == 11 && m == Month.April)
                     // Maharashtra Day
                     || (d == 1 && m == Month.May)
                     // Bhaubeej
                     || (d == 24 && m == Month.October)
                     // Ramzan Id
                     || (d == 25 && m == Month.October))
                     return false;
                  break;

               case 2007:
                  if ( // Bakri Id
                     (d == 1 && m == Month.January)
                     // Moharram
                     || (d == 30 && m == Month.January)
                     // Mahashivratri
                     || (d == 16 && m == Month.February)
                     // Ram Navami
                     || (d == 27 && m == Month.March)
                     // Maharashtra Day
                     || (d == 1 && m == Month.May)
                     // Buddha Pournima
                     || (d == 2 && m == Month.May)
                     // Laxmi Puja
                     || (d == 9 && m == Month.November)
                     // Bakri Id (again)
                     || (d == 21 && m == Month.December))
                     return false;
                  break;

               case 2008:
                  if ( // Mahashivratri
                     (d == 6 && m == Month.March)
                     // Id-E-Milad
                     || (d == 20 && m == Month.March)
                     // Mahavir Jayanti
                     || (d == 18 && m == Month.April)
                     // Maharashtra Day
                     || (d == 1 && m == Month.May)
                     // Buddha Pournima
                     || (d == 19 && m == Month.May)
                     // Ganesh Chaturthi
                     || (d == 3 && m == Month.September)
                     // Ramzan Id
                     || (d == 2 && m == Month.October)
                     // Dasara
                     || (d == 9 && m == Month.October)
                     // Laxmi Puja
                     || (d == 28 && m == Month.October)
                     // Bhau bhij
                     || (d == 30 && m == Month.October)
                     // Gurunanak Jayanti
                     || (d == 13 && m == Month.November)
                     // Bakri Id
                     || (d == 9 && m == Month.December))
                     return false;
                  break;

               case 2009:
                  if ( // Moharram
                     (d == 8 && m == Month.January)
                     // Mahashivratri
                     || (d == 23 && m == Month.February)
                     // Id-E-Milad
                     || (d == 10 && m == Month.March)
                     // Holi
                     || (d == 11 && m == Month.March)
                     // Ram Navmi
                     || (d == 3 && m == Month.April)
                     // Mahavir Jayanti
                     || (d == 7 && m == Month.April)
                     // Maharashtra Day
                     || (d == 1 && m == Month.May)
                     // Ramzan Id
                     || (d == 21 && m == Month.September)
                     // Dasara
                     || (d == 28 && m == Month.September)
                     // Bhau Bhij
                     || (d == 19 && m == Month.October)
                     // Gurunanak Jayanti
                     || (d == 2 && m == Month.November)
                     // Moharram (again)
                     || (d == 28 && m == Month.December))
                     return false;
                  break;

               case 2010:
                  if ( // New Year's Day
                     (d == 1 && m == Month.January)
                     // Mahashivratri
                     || (d == 12 && m == Month.February)
                     // Holi
                     || (d == 1 && m == Month.March)
                     // Ram Navmi
                     || (d == 24 && m == Month.March)
                     // Ramzan Id
                     || (d == 10 && m == Month.September)
                     // Laxmi Puja
                     || (d == 5 && m == Month.November)
                     // Bakri Id
                     || (d == 17 && m == Month.November)
                     // Moharram
                     || (d == 17 && m == Month.December))
                     return false;
                  break;

               case 2011:
                  if ( // Mahashivratri
                     (d == 2 && m == Month.March)
                     // Ram Navmi
                     || (d == 12 && m == Month.April)
                     // Ramzan Id
                     || (d == 31 && m == Month.August)
                     // Ganesh Chaturthi
                     || (d == 1 && m == Month.September)
                     // Dasara
                     || (d == 6 && m == Month.October)
                     // Laxmi Puja
                     || (d == 26 && m == Month.October)
                     // Diwali - Balipratipada
                     || (d == 27 && m == Month.October)
                     // Bakri Id
                     || (d == 7 && m == Month.November)
                     // Gurunanak Jayanti
                     || (d == 10 && m == Month.November)
                     // Moharram
                     || (d == 6 && m == Month.December))
                     return false;
                  break;

               case 2012:
                  if ( // Mahashivratri
                     (d == 20 && m == Month.February)
                     // Holi
                     || (d == 8 && m == Month.March)
                     // Mahavir Jayanti
                     || (d == 5 && m == Month.April)
                     // Ramzan Id
                     || (d == 20 && m == Month.August)
                     // Ganesh Chaturthi
                     || (d == 19 && m == Month.September)
                     // Dasara
                     || (d == 24 && m == Month.October)
                     // Diwali - Balipratipada
                     || (d == 14 && m == Month.November)
                     // Gurunanak Jayanti
                     || (d == 28 && m == Month.November))
                     return false;
                  break;

               case 2013:
                  if ( // Holi
                     (d == 27 && m == Month.March)
                     // Ram Navmi
                     || (d == 19 && m == Month.April)
                     // Mahavir Jayanti
                     || (d == 24 && m == Month.April)
                     // Ramzan Id
                     || (d == 9 && m == Month.August)
                     // Ganesh Chaturthi
                     || (d == 9 && m == Month.September)
                     // Bakri Id
                     || (d == 16 && m == Month.October)
                     // Diwali - Balipratipada
                     || (d == 4 && m == Month.November)
                     // Moharram
                     || (d == 14 && m == Month.November))
                     return false;
                  break;

               case 2014:
                  if ( // Mahashivratri
                     (d == 27 && m == Month.February)
                     // Holi
                     || (d == 17 && m == Month.March)
                     // Ram Navmi
                     || (d == 8 && m == Month.April)
                     // Ramzan Id
                     || (d == 29 && m == Month.July)
                     // Ganesh Chaturthi
                     || (d == 29 && m == Month.August)
                     // Dasera
                     || (d == 3 && m == Month.October)
                     // Bakri Id
                     || (d == 6 && m == Month.October)
                     // Diwali - Balipratipada
                     || (d == 24 && m == Month.October)
                     // Moharram
                     || (d == 4 && m == Month.November)
                     // Gurunank Jayanti
                     || (d == 6 && m == Month.November))
                     return false;
                  break;

               case 2015:
                  if ( // Mahashivratri
                     (d == 17 && m == Month.February)
                     // Chatrapati Shivaji Jayanti
                     || (d == 19 && m == Month.February)
                     // Holi
                     || (d == 6 && m == Month.March)
                     // Annual Bank Closing
                     || (d == 1 && m == Month.April)
                     // Mahavir Jayanti
                     || (d == 2 && m == Month.April)
                     // Buddha Pournima
                     || (d == 4 && m == Month.May)
                     // Annual Closing of RBI
                     || (d == 1 && m == Month.July)
                     // Parsi New Year
                     || (d == 18 && m == Month.August)
                     // Ganesh Chaturthi
                     || (d == 17 && m == Month.September)
                     // Bakri Id
                     || (d == 25 && m == Month.September)
                     // Dasera
                     || (d == 22 && m == Month.October)
                     // Diwali - Laxmi Pujan
                     || (d == 11 && m == Month.November)
                     // Diwali - Balipratipada
                     || (d == 12 && m == Month.November)
                     // Gurunank Jayanti
                     || (d == 25 && m == Month.November)
                     // Id-E-Milad
                     || (d == 24 && m == Month.December))
                     return false;
                  break;

               case 2016:
                  if ( // Chatrapati Shivaji Jayanti
                     (d == 19 && m == Month.February)
                     // Mahashivratri
                     || (d == 7 && m == Month.March)
                     // Holi
                     || (d == 24 && m == Month.March)
                     // Annual Bank Closing
                     || (d == 1 && m == Month.April)
                     // Gudi Padwa
                     || (d == 8 && m == Month.April)
                     // Ram Navami
                     || (d == 15 && m == Month.April)
                     // Mahavir Jayanti
                     || (d == 19 && m == Month.April)
                     // Ramzan Id
                     || (d == 6 && m == Month.July)
                     // Parsi New Year
                     || (d == 17 && m == Month.August)
                     // Ganesh Chaturthi
                     || (d == 5 && m == Month.September)
                     // Bakri Id
                     || (d == 13 && m == Month.September)
                     // Dasera
                     || (d == 11 && m == Month.October)
                     // Moharram
                     || (d == 12 && m == Month.October)
                     // Diwali - Balipratipada
                     || (d == 31 && m == Month.October)
                     // Gurunank Jayanti
                     || (d == 14 && m == Month.November)
                     // Id-E-Milad
                     || (d == 12 && m == Month.December))
                     return false;
                  break;

               case 2017:
                  if ( // Mahashivratri
                     (d == 24 && m == Month.February)
                     // Holi
                     || (d == 13 && m == Month.March)
                     // Gudi Padwa
                     || (d == 28 && m == Month.March)
                     // Ram Navami
                     || (d == 4 && m == Month.April)
                     // Buddha Pournima
                     || (d == 10 && m == Month.May)
                     // Ramzan Id
                     || (d == 26 && m == Month.June)
                     // Parsi New Year
                     || (d == 17 && m == Month.August)
                     // Ganesh Chaturthi
                     || (d == 25 && m == Month.August)
                     // Diwali - Laxmi Pujan
                     || (d == 19 && m == Month.October)
                     // Diwali - Balipratipada
                     || (d == 20 && m == Month.October)
                     // Id-E-Milad
                     || (d == 1 && m == Month.December))
                     return false;
                  break;

               case 2018:
                  if ( // Mahashivratri
                     (d == 13 && m == Month.February)
                     // Chatrapati Shivaji Jayanti
                     || (d == 19 && m == Month.February)
                     // Holi
                     || (d == 2 && m == Month.March)
                     // Mahavir Jayanti
                     || (d == 29 && m == Month.March)
                     // Buddha Pournima
                     || (d == 30 && m == Month.April)
                     // Parsi New Year
                     || (d == 17 && m == Month.August)
                     // Bakri Id
                     || (d == 22 && m == Month.August)
                     // Ganesh Chaturthi
                     || (d == 13 && m == Month.September)
                     // Moharram
                     || (d == 20 && m == Month.September)
                     // Dasera
                     || (d == 18 && m == Month.October)
                     // Diwali - Laxmi Pujan
                     || (d == 7 && m == Month.November)
                     // Diwali - Balipratipada
                     || (d == 8 && m == Month.November)
                     // Id-E-Milad
                     || (d == 21 && m == Month.November)
                     // Gurunank Jayanti
                     || (d == 23 && m == Month.November))
                     return false;
                  break;

               case 2019:
                  if ( // Chatrapati Shivaji Jayanti
                     (d == 19 && m == Month.February)
                     // Mahashivratri
                     || (d == 4 && m == Month.March)
                     // Holi
                     || (d == 21 && m == Month.March)
                     // Annual Bank Closing
                     || (d == 1 && m == Month.April)
                     // Mahavir Jayanti
                     || (d == 17 && m == Month.April)
                     // Parliamentary Elections
                     || (d == 29 && m == Month.April)
                     // Ramzan Id
                     || (d == 05 && m == Month.June)
                     // Bakri Id
                     || (d == 12 && m == Month.August)
                     // Ganesh Chaturthi
                     || (d == 2 && m == Month.September)
                     // Moharram
                     || (d == 10 && m == Month.September)
                     // Dasera
                     || (d == 8 && m == Month.October)
                     // General Assembly Elections in Maharashtra
                     || (d == 21 && m == Month.October)
                     // Diwali - Balipratipada
                     || (d == 28 && m == Month.October)
                     // Gurunank Jayanti
                     || (d == 12 && m == Month.November))
                     return false;
                  break;

               case 2020:
                  if ( // Chatrapati Shivaji Jayanti
                     (d == 19 && m == Month.February)
                     // Mahashivratri
                     || (d == 21 && m == Month.February)
                     // Holi
                     || (d == 10 && m == Month.March)
                     // Gudi Padwa
                     || (d == 25 && m == Month.March)
                     // Annual Bank Closing
                     || (d == 1 && m == Month.April)
                     // Ram Navami
                     || (d == 2 && m == Month.April)
                     // Mahavir Jayanti
                     || (d == 6 && m == Month.April)
                     // Buddha Pournima
                     || (d == 7 && m == Month.May)
                     // Ramzan Id
                     || (d == 25 && m == Month.May)
                     // Id-E-Milad
                     || (d == 30 && m == Month.October)
                     // Diwali - Balipratipada
                     || (d == 16 && m == Month.November)
                     // Gurunank Jayanti
                     || (d == 30 && m == Month.November))
                     return false;
                  break;

               case 2021:
                  if ( // Chatrapati Shivaji Jayanti
                     (d == 19 && m == Month.February)
                     // Mahashivratri
                     || (d == 11 && m == Month.March)
                     // Holi
                     || (d == 29 && m == Month.March)
                     // Annual Bank Closing
                     || (d == 1 && m == Month.April)
                     // Gudi Padwa
                     || (d == 13 && m == Month.April)
                     // Mahavir Jayanti
                     || (d == 14 && m == Month.April)
                     // Ram Navami
                     || (d == 21 && m == Month.April)
                     // Ramzan Id
                     || (d == 13 && m == Month.May)
                     // Buddha Pournima
                     || (d == 26 && m == Month.May)
                     // Bakri Id
                     || (d == 21 && m == Month.July)
                     // Parsi New Year
                     || (d == 16 && m == Month.August)
                     // Moharram
                     || (d == 19 && m == Month.August)
                     // Ganesh Chaturthi
                     || (d == 10 && m == Month.September)
                     // Dasera
                     || (d == 15 && m == Month.October)
                     // Id-E-Milad
                     || (d == 19 && m == Month.October)
                     // Diwali - Laxmi Pujan
                     || (d == 4 && m == Month.November)
                     // Diwali - Balipratipada
                     || (d == 5 && m == Month.November)
                     // Gurunank Jayanti
                     || (d == 19 && m == Month.November))
                     return false;
                  break;

               case 2022:
                  if ( // Mahashivratri
                     (d == 1 && m == Month.March)
                     // Holi
                     || (d == 18 && m == Month.March)
                     // Annual Bank Closing
                     || (d == 1 && m == Month.April)
                     // Ramzan Id
                     || (d == 3 && m == Month.May)
                     // Buddha Pournima
                     || (d == 16 && m == Month.May)
                     // Moharram
                     || (d == 9 && m == Month.August)
                     // Parsi New Year
                     || (d == 16 && m == Month.August)
                     // Ganesh Chaturthi
                     || (d == 31 && m == Month.August)
                     // Dasera
                     || (d == 5 && m == Month.October)
                     // Diwali - Laxmi Pujan
                     || (d == 24 && m == Month.October)
                     // Diwali - Balipratipada
                     || (d == 26 && m == Month.October)
                     // Gurunank Jayanti
                     || (d == 8 && m == Month.November))
                     return false;
                  break;

               case 2023:
                  if (
                     // Holi
                     (d == 7 && m == Month.March)
                     // Gudi Padwa
                     || (d == 22 && m == Month.March)
                     // Ram Navami
                     || (d == 30 && m == Month.March)
                     // Mahavir Jayanti
                     || (d == 4 && m == Month.April)
                     // Buddha Pournima
                     || (d == 5 && m == Month.May)
                     // Bakri Id
                     || (d == 29 && m == Month.June)
                     // Parsi New year
                     || (d == 16 && m == Month.August)
                     // Ganesh Chaturthi
                     || (d == 19 && m == Month.September)
                     // Id-E-Milad (was moved to Friday 29th)
                     || (d == 29 && m == Month.September)
                     // Dasera
                     || (d == 24 && m == Month.October)
                     // Diwali - Balipratipada
                     || (d == 14 && m == Month.November)
                     // Gurunank Jayanti
                     || (d == 27 && m == Month.November))
                     return false;
                  break;

               case 2024:
                  if ( // Special holiday
                     (d == 22 && m == Month.January)
                     // Chatrapati Shivaji Jayanti
                     || (d == 19 && m == Month.February)
                     // Mahashivratri
                     || (d == 8 && m == Month.March)
                     // Holi
                     || (d == 25 && m == Month.March)
                     // Annual Bank Closing
                     || (d == 1 && m == Month.April)
                     // Gudi Padwa
                     || (d == 9 && m == Month.April)
                     // Id-Ul-Fitr (Ramadan Eid)
                     || (d == 11 && m == Month.April)
                     // Ram Navami
                     || (d == 17 && m == Month.April)
                     // Mahavir Jayanti
                     || (d == 21 && m == Month.April)
                     // General Parliamentary Elections
                     || (d == 20 && m == Month.May)
                     // Buddha Pournima
                     || (d == 23 && m == Month.May)
                     // Bakri Eid
                     || (d == 17 && m == Month.June)
                     // Moharram
                     || (d == 17 && m == Month.July)
                     // Id-E-Milad (the public holiday was later moved to the
                     // 18th, but the 16th remained a settlement holiday)
                     || (d == 16 && m == Month.September)
                     // Id-E-Milad (moved)
                     || (d == 18 && m == Month.September)
                     // Diwali-Laxmi Pujan
                     || (d == 1 && m == Month.November)
                     // Gurunank Jayanti
                     || (d == 15 && m == Month.November)
                     // Maharashtra Assembly Elections
                     || (d == 20 && m == Month.November))
                     return false;
                  break;

               case 2025:
                  if ( // Chatrapati Shivaji Jayanti
                     (d == 19 && m == Month.February)
                     // Mahashivratri
                     || (d == 26 && m == Month.February)
                     // Holi
                     || (d == 14 && m == Month.March)
                     // Ramzan Id
                     || (d == 31 && m == Month.March)
                     // Annual Bank Closing
                     || (d == 1 && m == Month.April)
                     // Mahavir Jayanti
                     || (d == 10 && m == Month.April)
                     // Buddha Pournima
                     || (d == 12 && m == Month.May)
                     // Ganesh Chaturthi
                     || (d == 27 && m == Month.August)
                     // Id-E-Milad
                     || (d == 5 && m == Month.September)
                     // Id-E-Milad (public holiday moved, declared a trading and
                     // settlement holiday in addition to the 5th)
                     || (d == 8 && m == Month.September)
                     // Diwali - Laxmi Pujan
                     || (d == 21 && m == Month.October)
                     // Diwali - Balipratipada
                     || (d == 22 && m == Month.October)
                     // Gurunank Jayanti
                     || (d == 5 && m == Month.November))
                     return false;
                  break;

               case 2026:
                  if ( // Municipal Corporation Election - Maharashtra
                     (d == 15 && m == Month.January)
                     // Chatrapati Shivaji Jayanti
                     || (d == 19 && m == Month.February)
                     // Holi
                     || (d == 3 && m == Month.March)
                     // Gudi Padwa
                     || (d == 19 && m == Month.March)
                     // Ram Navami
                     || (d == 26 && m == Month.March)
                     // Mahavir Jayanti
                     || (d == 31 && m == Month.March)
                     // Annual Bank Closing
                     || (d == 1 && m == Month.April)
                     // Bakri Id
                     || (d == 28 && m == Month.May)
                     // Moharram
                     || (d == 26 && m == Month.June)
                     // Id-E-Milad
                     || (d == 26 && m == Month.August)
                     // Ganesh Chaturthi
                     || (d == 14 && m == Month.September)
                     // Dussehra
                     || (d == 20 && m == Month.October)
                     // Diwali - Balipratipada
                     || (d == 10 && m == Month.November)
                     // Gurunank Jayanti
                     || (d == 24 && m == Month.November))
                     return false;
                  break;

               case 2027:
                  if ( // Chatrapati Shivaji Jayanti
                     (d == 19 && m == Month.February)
                     // Ramzan Id
                     || (d == 10 && m == Month.March)
                     // Holi
                     || (d == 22 && m == Month.March)
                     // Annual Bank Closing
                     || (d == 1 && m == Month.April)
                     // Gudi Padwa
                     || (d == 7 && m == Month.April)
                     // Ram Navami
                     || (d == 15 && m == Month.April)
                     // Mahavir Jayanti
                     || (d == 19 && m == Month.April)
                     // Bakri Id
                     || (d == 17 && m == Month.May)
                     // Buddha Pournima
                     || (d == 20 && m == Month.May)
                     // Moharram
                     || (d == 16 && m == Month.June)
                     // Diwali - Laxmi Pujan
                     || (d == 29 && m == Month.October))
                     return false;
                  break;
            }

            return true;
         }
      }
   }
}





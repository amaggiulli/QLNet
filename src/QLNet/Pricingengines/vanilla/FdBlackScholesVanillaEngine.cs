/*
 Copyright (C) 2017 Jean-Camille Tournier (jean-camille.tournier@avivainvestors.com)
 Copyright (C) 2026 Andrea Maggiulli (a.maggiulli@gmail.com)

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

namespace QLNet
{
   public class FdBlackScholesVanillaEngine : DividendVanillaOption.Engine
   {
      public enum CashDividendModel { Spot, Escrowed }
      public FdBlackScholesVanillaEngine(
         GeneralizedBlackScholesProcess process,
         int tGrid = 100, int xGrid = 100, int dampingSteps = 0,
         FdmSchemeDesc schemeDesc = null,
         bool localVol = false,
         double? illegalLocalVolOverwrite = null,
         CashDividendModel cashDividendModel = CashDividendModel.Spot)
      {
         process_ = process;
         tGrid_ = tGrid;
         xGrid_ = xGrid;
         dampingSteps_ = dampingSteps;
         schemeDesc_ = schemeDesc == null ? new FdmSchemeDesc().Douglas() : schemeDesc;
         localVol_ = localVol;
         illegalLocalVolOverwrite_ = illegalLocalVolOverwrite;
         cashDividendModel_ = cashDividendModel;

         process_.registerWith(update);
      }

      public FdBlackScholesVanillaEngine(
         GeneralizedBlackScholesProcess process,
         FdmQuantoHelper quantoHelper = null,
         int tGrid = 100, int xGrid = 100, int dampingSteps = 0,
         FdmSchemeDesc schemeDesc = null,
         bool localVol = false,
         double? illegalLocalVolOverwrite = null,
         CashDividendModel cashDividendModel = CashDividendModel.Spot)
      {
         process_ = process;
         tGrid_ = tGrid;
         xGrid_ = xGrid;
         dampingSteps_ = dampingSteps;
         schemeDesc_ = schemeDesc == null ? new FdmSchemeDesc().Douglas() : schemeDesc;
         localVol_ = localVol;
         illegalLocalVolOverwrite_ = illegalLocalVolOverwrite;
         quantoHelper_ = quantoHelper;
         cashDividendModel_ = cashDividendModel;

         process_.registerWith(update);
      }

      public override void calculate()
      {
         // 0. Cash dividend model
         Date exerciseDate = arguments_.exercise.lastDate();
         double maturity = process_.time(exerciseDate);
         Date settlementDate = process_.riskFreeRate().currentLink().referenceDate();

         double spotAdjustment = 0.0;
         DividendSchedule dividendSchedule = new DividendSchedule();
         EscrowedDividendAdjustment escrowedDivAdj = null;

         switch (cashDividendModel_)
         {
            case CashDividendModel.Spot:
               dividendSchedule = arguments_.cashFlow;
               break;
            case CashDividendModel.Escrowed:
               Utils.QL_REQUIRE(quantoHelper_ == null,
                                () => "Escrowed dividend model is not supported for Quanto-Options");

               if (arguments_.exercise.type() != Exercise.Type.European)
               {
                  // add dividend dates as stopping times, sorted as the step conditions require
                  foreach (Date divDate in arguments_.cashFlow.Select(d => d.date())
                           .Where(d => d >= settlementDate && d <= exerciseDate)
                           .OrderBy(d => d))
                  {
                     dividendSchedule.Add(new FixedDividend(0.0, divDate));
                  }
               }

               escrowedDivAdj = new EscrowedDividendAdjustment(arguments_.cashFlow,
                                                               process_.riskFreeRate(),
                                                               process_.dividendYield(),
                                                               d => process_.time(d),
                                                               maturity);

               spotAdjustment = escrowedDivAdj.dividendAdjustment(process_.time(settlementDate));

               Utils.QL_REQUIRE(process_.x0() + spotAdjustment > 0.0,
                                () => "spot minus dividends becomes negative");
               break;
            default:
               Utils.QL_FAIL("unknwon cash dividend model");
               break;
         }

         // 1. Mesher
         StrikedTypePayoff payoff = arguments_.payoff as StrikedTypePayoff
                                     ?? throw new ArgumentException("non-striked payoff given");

         Fdm1dMesher equityMesher =
            new FdmBlackScholesMesher(
            xGrid_, process_, maturity, payoff.strike(),
            null, null, 0.0001, 1.5,
            new Pair < double?, double? >(payoff.strike(), 0.1),
            dividendSchedule, quantoHelper_,
            spotAdjustment);

         FdmMesher mesher =
            new FdmMesherComposite(equityMesher);

         // 2. Calculator
         FdmInnerValueCalculator calculator = new FdmLogInnerValue(payoff, mesher, 0);

         // on early exercise the holder gets the full spot, escrowed dividends included
         FdmInnerValueCalculator earlyExerciseCalculator = escrowedDivAdj == null
                                                           ? calculator
                                                           : new FdmEscrowedLogInnerValueCalculator(escrowedDivAdj, payoff, mesher, 0);

         // 3. Step conditions
         FdmStepConditionComposite conditions = FdmStepConditionComposite.vanillaComposite(
                                                   dividendSchedule, arguments_.exercise,
                                                   mesher, earlyExerciseCalculator,
                                                   process_.riskFreeRate().currentLink().referenceDate(),
                                                   process_.riskFreeRate().currentLink().dayCounter());

         // 4. Boundary conditions
         FdmBoundaryConditionSet boundaries = new FdmBoundaryConditionSet();

         // 5. Solver
         FdmSolverDesc solverDesc = new FdmSolverDesc();
         solverDesc.mesher = mesher;
         solverDesc.bcSet = boundaries;
         solverDesc.condition = conditions;
         solverDesc.calculator = calculator;
         solverDesc.maturity = maturity;
         solverDesc.dampingSteps = dampingSteps_;
         solverDesc.timeSteps = tGrid_;

         FdmBlackScholesSolver solver =
            new FdmBlackScholesSolver(
            new Handle<GeneralizedBlackScholesProcess>(process_),
            payoff.strike(), solverDesc, schemeDesc_,
            localVol_, illegalLocalVolOverwrite_);

         double spot = process_.x0() + spotAdjustment;
         results_.value = solver.valueAt(spot);
         results_.delta = solver.deltaAt(spot);
         results_.gamma = solver.gammaAt(spot);

         // theta is not available when the option can be exercised, or a dividend is paid, today
         bool stopsToday = conditions.stoppingTimes().Count > 0 && conditions.stoppingTimes()[0] <= 0.0;
         if (stopsToday)
            results_.theta = null;
         else
            results_.theta = solver.thetaAt(spot);
      }

      protected GeneralizedBlackScholesProcess process_;
      protected int tGrid_, xGrid_, dampingSteps_;
      protected FdmSchemeDesc schemeDesc_;
      protected bool localVol_;
      protected double? illegalLocalVolOverwrite_;
      protected FdmQuantoHelper quantoHelper_;
      protected CashDividendModel cashDividendModel_;
   }

   public class MakeFdBlackScholesVanillaEngine
   {
      public MakeFdBlackScholesVanillaEngine(GeneralizedBlackScholesProcess process)
      {
         process_ = process;
         tGrid_ = 100;
         xGrid_ = 100;
         dampingSteps_ = 0;
         schemeDesc_ = new FdmSchemeDesc().Douglas();
         localVol_ = false;
         illegalLocalVolOverwrite_ = null;
         quantoHelper_ = null;
         cashDividendModel_ = FdBlackScholesVanillaEngine.CashDividendModel.Spot;
      }

      public MakeFdBlackScholesVanillaEngine withQuantoHelper(FdmQuantoHelper quantoHelper)
      {
         quantoHelper_ = quantoHelper;
         return this;
      }

      public MakeFdBlackScholesVanillaEngine withTGrid(int tGrid)
      {
         tGrid_ = tGrid;
         return this;
      }

      public MakeFdBlackScholesVanillaEngine withXGrid(int xGrid)
      {
         xGrid_ = xGrid;
         return this;
      }
      public MakeFdBlackScholesVanillaEngine withDampingSteps(int dampingSteps)
      {
         dampingSteps_ = dampingSteps;
         return this;
      }

      public MakeFdBlackScholesVanillaEngine withFdmSchemeDesc(FdmSchemeDesc schemeDesc)
      {
         schemeDesc_ = schemeDesc;
         return this;
      }

      public MakeFdBlackScholesVanillaEngine withLocalVol(bool localVol)
      {
         localVol_ = localVol;
         return this;
      }
      public MakeFdBlackScholesVanillaEngine withIllegalLocalVolOverwrite(
         double illegalLocalVolOverwrite)
      {
         illegalLocalVolOverwrite_ = illegalLocalVolOverwrite;
         return this;
      }

      public MakeFdBlackScholesVanillaEngine withCashDividendModel(
         FdBlackScholesVanillaEngine.CashDividendModel cashDividendModel)
      {
         cashDividendModel_ = cashDividendModel;
         return this;
      }

      public IPricingEngine getAsPricingEngine()
      {
         return new FdBlackScholesVanillaEngine(
                   process_,
                   quantoHelper_,
                   tGrid_, xGrid_, dampingSteps_,
                   schemeDesc_,
                   localVol_,
                   illegalLocalVolOverwrite_,
                   cashDividendModel_);
      }

      protected GeneralizedBlackScholesProcess process_;
      protected int tGrid_, xGrid_, dampingSteps_;
      protected FdmSchemeDesc schemeDesc_;
      protected bool localVol_;
      protected double? illegalLocalVolOverwrite_;
      protected FdmQuantoHelper quantoHelper_;
      protected FdBlackScholesVanillaEngine.CashDividendModel cashDividendModel_;
   }
}

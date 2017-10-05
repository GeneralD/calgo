/*
                      _    _____ ____ ___ ____
                     / \  | ____/ ___|_ _/ ___|
                    / _ \ |  _|| |  _ | |\___ \
                   / ___ \| |__| |_| || | ___) |
                  /_/   \_\_____\____|___|____/

               Great shield acrosses the seven seas.
                  
                  ---- Copyright 2016 ZYXW ----
                    Author: Yumenosuke Koukata

                                 , .
                                  ,
                                .;.:.
                                  , 
                                .;,l.
                                  ;.
                                ;l'cc
                                  .
                                 ';'
                               .',,,..
                             .'''.';cl,
                             .'c'...:c,   .  :.
                      .:,,....':,ckdlldl'.;,.:,
                       lccc;:col,,lOl''';codol
                  ..  ., .     '.',;c'       .   .
                  .,  ;, .     '...;cc.      '   '
                  .oolo;,.'.c;;''.',;;:......'....
                   ........,;......,'. ..
                   ... .   ... ....;;;          .
                   .. .   .;,. ....,.,        . '.
                    . .  .c;;c.....'.;
                          .lcc.,..,''.
                            :;,l''.l:,
                            .';lc:;,'.
                         ':;;.:llc:;'. .'x.
                        ;l,;c'c''.':,''.';. .
                    ..;,:;,''..,::.''...'..,:.
                   ....'dxco'..'','ll;'c:o;,;x.
                   ....,col;....',,ccc:c:o,.,d'
                   .,''',;,,'''''';,,;:cll:;:,
             .........................',';,;::''.''
         .:d;........................,xxxxd;l:c;:::o:.:;
        .,.;:.................;dx,...'oxdddldxkdddxxk;;k.
       ........................,:,,'''ckkkkk0OO0Okxxoc:lc'
       ..'....................';'';;'',kkkkoOOOOOOOkkddol,
          '...................oK...''..okkkokO00OOOkkdll,.
          '..................'lK,......:kkkxo0000O0Okko
         .....................';''..',''xkkkxddkkkkkkkd
         ......................'',',,:ccdxkxkkkkkkkkkkk.
         '.............''......''....ldxxxkkkkkkkkkkkkkl
        ...............'';c;::c,.....cdddoxkkkkkkkkkkkkx'
        '..............,:::,':c:c....';c:cdkkxkkkkkkkkkkl
       .'..........'''..',,',;:cx'.......,ldxxxxxdxxxxkkx
      lc.....',,;,........'',,:co::;;,,,'':oooxdlxxdlldkk,
      l;.'..............'.''',,,;;:::;::;c;cc,;,:xd::ddxko.
      ,'.......'........:''';l:;;::ccloodoolccc::llc;;lkkO,
      .........''........... .;;::cllooddddddooolclc::cOOko..'.
      .........'''........',.,:clolxodddddxdxxdddooddolxkkkl:cc.
       ........''........;::::ocooxdoddddddxxxxxxddxxxdddddollc
       .'................ccccdlooxdoodxddddxxxkxxddxkxxddddooo.
        ','..............lllllllccloooddddoooodddddxxkxxdddooc
        .,'..............ooooollllllllllllccllllloddxxxxxxddd'
         '''.............dddddooollllllccccccccloddddxxxxxddo
          ,'.............OkxxxxxxdoooollcllollodxO00000OOOOk,
           ..............c;,'',:::,,;;;;;;;::::;cooodddlllc;
               .................................'''..''..
      
*/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using cAlgo.API;
using DeMarker = cAlgo.Indicators.DeMarkerMkII;
using TDCombo = cAlgo.TDComboMkII4EA;
using Ichimoku = cAlgo.IchimokuKinkoHyoOtherTimeFrame;
using Radar = cAlgo.DailyFxNews4EA;

// ReSharper disable InconsistentNaming

namespace cAlgo {
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
    public class AEGIS : Robot {
        #region Parameters

        #region Base Settings

        [Parameter("======= Trading =======", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space1 { get; set; }

        #region Long

        #region Setup

        [Parameter("------- ♠︎ Buy On Setup -------", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space1A { get; set; }

        [Parameter("♠︎ Enabled", DefaultValue = true)]
        public bool LongTradeWithSetup { get; set; }

        [Parameter("♠︎ Max Position Count", DefaultValue = 5, MinValue = 0, Step = 1)]
        public int LongSetupMaxPositionCount { get; set; }

        [Parameter("♠︎ Stop Loss (pips) [sl<0:sl=tp*-sl]", DefaultValue = 20, Step = 0.1)]
        public double LongSetupStopLossInPips { get; set; }

        [Parameter("♠︎ Take Profit (pips)", DefaultValue = 40, Step = 0.1)]
        public double LongSetupTakeProfitInPips { get; set; }

        [Parameter("♠︎ Allowed Slippage (pips)", DefaultValue = 1, Step = 0.1)]
        public double LongSetupAllowedSlippageInPips { get; set; }

        [Parameter("♠︎ Quantity(lots) [q<0:q=risk(%)]", DefaultValue = -10, MinValue = -100, Step = 0.1)]
        public double LongSetupQuantity { get; set; }

        [Parameter("♠︎ Enable Trailing", DefaultValue = false)]
        public bool LongSetupTrailingEnabled { get; set; }

        [Parameter("♠︎ TrailingTrigger (pips)", DefaultValue = 10, MinValue = 1, Step = 0.1)]
        public double LongSetupTrailingTrigger { get; set; }

        [Parameter("♠︎ Trailing Stop (pips)", DefaultValue = 5, MinValue = 1, Step = 0.1)]
        public double LongSetupTrailingStop { get; set; }

        [Parameter("♠︎ 限界突破", DefaultValue = false)]
        public bool LongSetupLimitBreak { get; set; }

        #endregion

        #region Countdown

        [Parameter("------- ♣︎ Buy On Countdown -------", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space1B { get; set; }

        [Parameter("♣︎ Enabled", DefaultValue = true)]
        public bool LongTradeWithCountdown { get; set; }

        [Parameter("♣︎ Max Position Count", DefaultValue = 5, MinValue = 0, Step = 1)]
        public int LongCountdownMaxPositionCount { get; set; }

        [Parameter("♣︎ Stop Loss (pips) [sl<0:sl=tp*-sl]", DefaultValue = 20, Step = 0.1)]
        public double LongCountdownStopLossInPips { get; set; }

        [Parameter("♣︎ Take Profit (pips)", DefaultValue = 40, Step = 0.1)]
        public double LongCountdownTakeProfitInPips { get; set; }

        [Parameter("♣︎ Allowed Slippage (pips)", DefaultValue = 1, Step = 0.1)]
        public double LongCountdownAllowedSlippageInPips { get; set; }

        [Parameter("♣︎ Quantity(lots) [q<0:q=risk(%)]", DefaultValue = -10, MinValue = -100, Step = 0.1)]
        public double LongCountdownQuantity { get; set; }

        [Parameter("♣︎ Enable Trailing", DefaultValue = false)]
        public bool LongCountdownTrailingEnabled { get; set; }

        [Parameter("♣︎ TrailingTrigger (pips)", DefaultValue = 10, MinValue = 1, Step = 0.1)]
        public double LongCountdownTrailingTrigger { get; set; }

        [Parameter("♣︎ Trailing Stop (pips)", DefaultValue = 5, MinValue = 1, Step = 0.1)]
        public double LongCountdownTrailingStop { get; set; }

        [Parameter("♣︎ 限界突破", DefaultValue = false)]
        public bool LongCountdownLimitBreak { get; set; }

        #endregion

        #endregion

        #region Short

        #region Setup

        [Parameter("------- ♥ Sell On Setup -------", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space1C { get; set; }

        [Parameter("♥ Enabled", DefaultValue = true)]
        public bool ShortTradeWithSetup { get; set; }

        [Parameter("♥ Max Position Count", DefaultValue = 5, MinValue = 0, Step = 1)]
        public int ShortSetupMaxPositionCount { get; set; }

        [Parameter("♥ Stop Loss (pips) [sl<0:sl=tp*-sl]", DefaultValue = 20, Step = 0.1)]
        public double ShortSetupStopLossInPips { get; set; }

        [Parameter("♥ Take Profit (pips)", DefaultValue = 40, Step = 0.1)]
        public double ShortSetupTakeProfitInPips { get; set; }

        [Parameter("♥ Allowed Slippage (pips)", DefaultValue = 1, Step = 0.1)]
        public double ShortSetupAllowedSlippageInPips { get; set; }

        [Parameter("♥ Quantity(lots) [q<0:q=risk(%)]", DefaultValue = -10, MinValue = -100, Step = 0.1)]
        public double ShortSetupQuantity { get; set; }

        [Parameter("♥ Enable Trailing", DefaultValue = false)]
        public bool ShortSetupTrailingEnabled { get; set; }

        [Parameter("♥ TrailingTrigger (pips)", DefaultValue = 10, MinValue = 1, Step = 0.1)]
        public double ShortSetupTrailingTrigger { get; set; }

        [Parameter("♥ Trailing Stop (pips)", DefaultValue = 5, MinValue = 1, Step = 0.1)]
        public double ShortSetupTrailingStop { get; set; }

        [Parameter("♥ 限界突破", DefaultValue = false)]
        public bool ShortSetupLimitBreak { get; set; }

        #endregion

        #region Countdown

        [Parameter("------- ♦︎ Sell On Countdown -------", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space1D { get; set; }

        [Parameter("♦︎ Enabled", DefaultValue = true)]
        public bool ShortTradeWithCountdown { get; set; }

        [Parameter("♦︎ Max Position Count", DefaultValue = 5, MinValue = 0, Step = 1)]
        public int ShortCountdownMaxPositionCount { get; set; }

        [Parameter("♦︎ Stop Loss (pips) [sl<0:sl=tp*-sl]", DefaultValue = 20, Step = 0.1)]
        public double ShortCountdownStopLossInPips { get; set; }

        [Parameter("♦︎ Take Profit (pips)", DefaultValue = 40, Step = 0.1)]
        public double ShortCountdownTakeProfitInPips { get; set; }

        [Parameter("♦︎ Allowed Slippage (pips)", DefaultValue = 1, Step = 0.1)]
        public double ShortCountdownAllowedSlippageInPips { get; set; }

        [Parameter("♦︎ Quantity(lots) [q<0:q=risk(%)]", DefaultValue = -10, MinValue = -100, Step = 0.1)]
        public double ShortCountdownQuantity { get; set; }

        [Parameter("♦︎ Enable Trailing", DefaultValue = false)]
        public bool ShortCountdownTrailingEnabled { get; set; }

        [Parameter("♦︎ TrailingTrigger (pips)", DefaultValue = 10, MinValue = 1, Step = 0.1)]
        public double ShortCountdownTrailingTrigger { get; set; }

        [Parameter("♦︎ Trailing Stop (pips)", DefaultValue = 5, MinValue = 1, Step = 0.1)]
        public double ShortCountdownTrailingStop { get; set; }

        [Parameter("♦︎ 限界突破", DefaultValue = false)]
        public bool ShortCountdownLimitBreak { get; set; }

        #endregion

        #endregion

        #endregion

        #region Digits Protection System

        [Parameter("======= Digits Protection =======", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space10 { get; set; }

        [Parameter("Enable Digits Protection")]
        public bool DigitsProtection { get; set; }

        [Parameter("Min Protect Digits", DefaultValue = 7, MinValue = 4, MaxValue = 17, Step = 1)]
        public int ProtectDigitsFrom { get; set; }

        [Parameter("Force Stop On Margin Erosioned", DefaultValue = false)]
        public bool ForceStopOnMarginErosioned { get; set; }

        #endregion

        #region Trading Conditions

        [Parameter("======= Conditions =======", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space3 { get; set; }

        #region Long

        #region Setup

        [Parameter("------- ♠︎ Buy On Setup -------", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space3A { get; set; }

        [Parameter("♠︎ DeMarker: Min", DefaultValue = 0.3, MinValue = 0.0, MaxValue = 1.0, Step = 0.01)]
        public double LongSetupTradeDeMarkerMin { get; set; }

        [Parameter("♠︎ DeMarker: Max", DefaultValue = 0.4, MinValue = 0.0, MaxValue = 1.0, Step = 0.01)]
        public double LongSetupTradeDeMarkerMax { get; set; }

        [Parameter("♠︎ DeMarker: Shift Back", DefaultValue = 0, MinValue = -1, Step = 1)]
        public int LongSetupDeMarkerShiftBack { get; set; }

        [Parameter("♠︎ 一目均衡表: Active", DefaultValue = true)]
        public bool LongSetupTradeIchimokuActive { get; set; }

        [Parameter("♠︎ 一目均衡表: Shift Back", DefaultValue = 0, MinValue = -1, Step = 1)]
        public int LongSetupIchimokuShiftBack { get; set; }

        #endregion

        #region Countdown

        [Parameter("------- ♣︎ Buy On Countdown -------", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space3B { get; set; }

        [Parameter("♣︎ DeMarker: Min", DefaultValue = 0.3, MinValue = 0.0, MaxValue = 1.0, Step = 0.01)]
        public double LongCountdownTradeDeMarkerMin { get; set; }

        [Parameter("♣︎ DeMarker: Max", DefaultValue = 0.4, MinValue = 0.0, MaxValue = 1.0, Step = 0.01)]
        public double LongCountdownTradeDeMarkerMax { get; set; }

        [Parameter("♣︎ DeMarker: Shift Back", DefaultValue = 0, MinValue = -1, Step = 1)]
        public int LongCountdownDeMarkerShiftBack { get; set; }

        [Parameter("♣︎ 一目均衡表: Active", DefaultValue = true)]
        public bool LongCountdownTradeIchimokuActive { get; set; }

        [Parameter("♣︎ 一目均衡表: Shift Back", DefaultValue = 0, MinValue = -1, Step = 1)]
        public int LongCountdownIchimokuShiftBack { get; set; }

        [Parameter("♣︎ TDCombo: Intersection From", DefaultValue = 9, MinValue = 4, Step = 1)]
        public int LongTradeTDComboIntersectionFrom { get; set; }

        #endregion

        #endregion

        #region Short

        #region Setup

        [Parameter("------- ♥ Sell On Setup -------", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space3C { get; set; }

        [Parameter("♥ DeMarker: Min", DefaultValue = 0.6, MinValue = 0.0, MaxValue = 1.0, Step = 0.01)]
        public double ShortSetupTradeDeMarkerMin { get; set; }

        [Parameter("♥ DeMarker: Max", DefaultValue = 0.7, MinValue = 0.0, MaxValue = 1.0, Step = 0.01)]
        public double ShortSetupTradeDeMarkerMax { get; set; }

        [Parameter("♥ DeMarker: Shift Back", DefaultValue = 0, MinValue = -1, Step = 1)]
        public int ShortSetupDeMarkerShiftBack { get; set; }

        [Parameter("♥ 一目均衡表: Active", DefaultValue = true)]
        public bool ShortSetupTradeIchimokuActive { get; set; }

        [Parameter("♥ 一目均衡表: Shift Back", DefaultValue = 0, MinValue = -1, Step = 1)]
        public int ShortSetupIchimokuShiftBack { get; set; }

        #endregion

        #region Countdown

        [Parameter("------- ♦︎ Sell On Countdown -------", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space3D { get; set; }

        [Parameter("♦︎ DeMarker: Min", DefaultValue = 0.6, MinValue = 0.0, MaxValue = 1.0, Step = 0.01)]
        public double ShortCountdownTradeDeMarkerMin { get; set; }

        [Parameter("♦︎ DeMarker: Max", DefaultValue = 0.7, MinValue = 0.0, MaxValue = 1.0, Step = 0.01)]
        public double ShortCountdownTradeDeMarkerMax { get; set; }

        [Parameter("♦︎ DeMarker: Shift Back", DefaultValue = 0, MinValue = -1, Step = 1)]
        public int ShortCountdownDeMarkerShiftBack { get; set; }

        [Parameter("♦︎ 一目均衡表: Active", DefaultValue = true)]
        public bool ShortCountdownTradeIchimokuActive { get; set; }

        [Parameter("♦︎ 一目均衡表: Shift Back", DefaultValue = 0, MinValue = -1, Step = 1)]
        public int ShortCountdownIchimokuShiftBack { get; set; }

        [Parameter("♦︎ TDCombo: Intersection From", DefaultValue = 9, MinValue = 4, Step = 1)]
        public int ShortTradeTDComboIntersectionFrom { get; set; }

        #endregion

        #endregion

        #endregion

        #region Algorithm Options

        [Parameter("======= Algorithm =======", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space4 { get; set; }

        [Parameter("DeMarker: Period", DefaultValue = 14, MinValue = 1, MaxValue = 100, Step = 1)]
        public int DeMarkerPeriod { get; set; }

        [Parameter("DeMarker: Moving Average Type", DefaultValue = MovingAverageType.Simple)]
        public MovingAverageType DeMarkerMaType { get; set; }

        [Parameter("一目均衡表: TimeFrame", DefaultValue = "Hour2")]
        public TimeFrame IchimokuTimeFrame { get; set; }

        [Parameter("一目均衡表: 転換線 Periods", DefaultValue = 9, MinValue = 1, MaxValue = 30, Step = 1)]
        public int TenkanSenPeriods { get; set; }

        [Parameter("一目均衡表: 基準線 Periods", DefaultValue = 26, MinValue = 1, MaxValue = 60, Step = 1)]
        public int KijunSenPeriods { get; set; }

        [Parameter("一目均衡表: 先行スパン2 Periods", DefaultValue = 52, MinValue = 1, MaxValue = 120, Step = 1)]
        public int SenkouSpanBPeriods { get; set; }

        [Parameter("------- (⤵︎) TDCombo Bear -------", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space4A { get; set; }

        [Parameter("(⤵︎) Setup Length", DefaultValue = 9, MinValue = 1, Step = 1)]
        public int TDComboBearSetupCount { get; set; }

        [Parameter("(⤵︎) Countdown Length", DefaultValue = 13, MinValue = 1, Step = 1)]
        public int TDComboBearCountDownCount { get; set; }

        [Parameter("(⤵︎) Use Version 2", DefaultValue = true)]
        public bool TDComboBearVersion2 { get; set; }

        [Parameter("(⤵︎) Recycle", DefaultValue = true)]
        public bool TDComboBearRecycle { get; set; }

        [Parameter("(⤵︎) Recycle Based On Range", DefaultValue = true)]
        public bool TDComboBearRecycleBasedOnRange { get; set; }

        [Parameter("------- (⤴︎) TDCombo Bull -------", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space4B { get; set; }

        [Parameter("(⤴︎) Setup Length", DefaultValue = 9, MinValue = 1, Step = 1)]
        public int TDComboBullSetupCount { get; set; }

        [Parameter("(⤴︎) Countdown Length", DefaultValue = 13, MinValue = 1, Step = 1)]
        public int TDComboBullCountDownCount { get; set; }

        [Parameter("(⤴︎) Use Version 2", DefaultValue = true)]
        public bool TDComboBullVersion2 { get; set; }

        [Parameter("(⤴︎) Recycle", DefaultValue = true)]
        public bool TDComboBullRecycle { get; set; }

        [Parameter("(⤴︎) Recycle Based On Range", DefaultValue = true)]
        public bool TDComboBullRecycleBasedOnRange { get; set; }

        #endregion

        #region SONAR

        [Parameter("======= 🕸 SONAR =======", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space7 { get; set; }

        [Parameter("🕸 Enabled", DefaultValue = true)]
        public bool SonarEnabled { get; set; }

        [Parameter("🕸 Target Symbol Only", DefaultValue = true)]
        public bool SonarSymbolFilter { get; set; }

        [Parameter("🕸 Pause Before Low (min)", DefaultValue = 10, MinValue = 0)]
        public double SonarPauseBeforeLowImportanceNews { get; set; }

        [Parameter("🕸 Resume After Low (min)", DefaultValue = 5, MinValue = 0)]
        public double SonarResumeAfterLowImportanceNews { get; set; }

        [Parameter("🕸 Pause Before Medium (min)", DefaultValue = 20, MinValue = 0)]
        public double SonarPauseBeforeMediumImportanceNews { get; set; }

        [Parameter("🕸 Resume After Medium (min)", DefaultValue = 10, MinValue = 0)]
        public double SonarResumeAfterMediumImportanceNews { get; set; }

        [Parameter("🕸 Pause Before High (min)", DefaultValue = 30, MinValue = 0)]
        public double SonarPauseBeforeHighImportanceNews { get; set; }

        [Parameter("🕸 Resume After High (min)", DefaultValue = 15, MinValue = 0)]
        public double SonarResumeAfterHighImportanceNews { get; set; }

        #endregion

        #region Notification

        [Parameter("======= Notification =======", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space5 { get; set; }

        [Parameter("------- ✉️ Email -------", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space5A { get; set; }

        [Parameter("✉️ Enabled", DefaultValue = false)]
        public bool EmailEnabled { get; set; }

        [Parameter("✉️ Address", DefaultValue = "@gmail.com")]
        public string EmailAddress { get; set; }

        [Parameter("✉️ On Error", DefaultValue = true)]
        public bool NotifyError { get; set; }

        [Parameter("✉️ Protected Margin Erosioned", DefaultValue = true)]
        public bool NotifyMarginErosioned { get; set; }

        [Parameter("✉️ Protected Margin Expanded", DefaultValue = true)]
        public bool NotifyMarginExpanded { get; set; }

        [Parameter("------- 🔈 Sound -------", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space5B { get; set; }

        [Parameter("🔈 Enabled", DefaultValue = true)]
        public bool SoundEnabled { get; set; }

        #endregion

        #region Optimization Options

        [Parameter("======= Optimization =======", DefaultValue = "")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [Obsolete("No Needed, Unused.")]
        public string Space6 { get; set; }

        [Parameter("0:all, 1:x, 2:o, 3:o/all", DefaultValue = 0, MinValue = 0, MaxValue = 3)]
        public int CustomFitnessType { get; set; }

        #endregion

        #endregion

        #region For Logging

        private struct __Result {
            // ReSharper disable once MemberCanBePrivate.Local
            public int Total { get; private set; }

            public int Filtered { get; private set; }

            public override string ToString() {
                var passed = Total - Filtered;
                var percentStr = (Total > 0) ? (100*passed/Total).ToString() : "--";
                return string.Format("[{0}/{1} = {2}%]", passed, Total, percentStr);
            }

            public void AddResult(bool result) {
                Total++;
                if (!result)
                    Filtered++;
            }
        }

        private struct __Results {
#pragma warning disable 649
            public __Result setupCheck;
            public __Result demarkerCheck;
            public __Result ichimokuCheck;
#pragma warning restore 649
            public int setupTotal;
            public int countDownTotal;

            public int Total {
                get { return setupTotal + countDownTotal; }
            }

            public int Filtered {
                get { return setupCheck.Filtered + demarkerCheck.Filtered + ichimokuCheck.Filtered; }
            }

            public override string ToString() {
                return string.Format("Setup:{0}, Countdown:{1}, Intersection{2}, DeMarker:{3}, Ichimoku:{4}", setupTotal,
                    countDownTotal, setupCheck, demarkerCheck, ichimokuCheck);
            }
        }

        private struct FilterResults {
            public __Results longTrade;
            public __Results shortTrade;

            public int Total {
                get { return longTrade.Total + shortTrade.Total; }
            }

            public int Filtered {
                get { return longTrade.Filtered + shortTrade.Filtered; }
            }

            public int Passed {
                get { return Total - Filtered; }
            }

            public double FilterPassedFactor {
                get { return (double) Passed/Total; }
            }

            public override string ToString() {
                return string.Format("Long:[{0}], Short:[{1}]", longTrade, shortTrade);
            }
        }

        private FilterResults filterResults;

        #endregion

        private DeMarker demarker;
        private TDCombo tdCombo;
        private Ichimoku ichimoku;
        private Radar radar;

        #region Lifecycle Methods

        protected override void OnStart() {
            PlaySound("whistle_1.mp3");

            Positions.Opened += OnPositionOpened;
            Positions.Closed += OnPositionClosed;

            // init indicators
            demarker = Indicators.GetIndicator<DeMarker>(DeMarkerPeriod, DeMarkerMaType);

            tdCombo = Indicators.GetIndicator<TDCombo>(TDComboBearSetupCount, TDComboBearCountDownCount,
                TDComboBearVersion2, TDComboBearRecycle, TDComboBearRecycleBasedOnRange, TDComboBullSetupCount,
                TDComboBullCountDownCount, TDComboBullVersion2, TDComboBullRecycle, TDComboBullRecycleBasedOnRange);

            ichimoku = Indicators.GetIndicator<Ichimoku>(IchimokuTimeFrame, TenkanSenPeriods, KijunSenPeriods,
                SenkouSpanBPeriods);

            if (SonarEnabled)
                radar = Indicators.GetIndicator<Radar>(SonarSymbolFilter, SonarPauseBeforeLowImportanceNews,
                    SonarResumeAfterLowImportanceNews, SonarPauseBeforeMediumImportanceNews,
                    SonarResumeAfterMediumImportanceNews, SonarPauseBeforeHighImportanceNews,
                    SonarResumeAfterHighImportanceNews, false);
        }

        protected override void OnTick() {
            // TODO trailing stop

            // trailing stop
            // ReSharper disable once ReturnValueOfPureMethodIsNotUsed
            trailingPositions.All(p => {
                double triggerPips;
                double trailingPips;

                var obj = OrderCommentObject.Parse(p.Comment);
                if (!obj.Valid)
                    return true;
                // continue loop
                if (obj.isSetupped) {
                    switch (obj.tradeType) {
                        case TradeType.Buy:
                            if (!LongSetupTrailingEnabled)
                                return true;
                            triggerPips = LongSetupTrailingTrigger;
                            trailingPips = LongSetupTrailingStop;
                            break;
                        case TradeType.Sell:
                            if (!ShortSetupTrailingEnabled)
                                return true;
                            triggerPips = ShortSetupTrailingTrigger;
                            trailingPips = ShortSetupTrailingStop;
                            break;
                        default:
                            return true;
                    }
                }
                else {
                    switch (obj.tradeType) {
                        case TradeType.Buy:
                            if (!LongCountdownTrailingEnabled)
                                return true;
                            triggerPips = LongCountdownTrailingTrigger;
                            trailingPips = LongCountdownTrailingStop;
                            break;
                        case TradeType.Sell:
                            if (!ShortCountdownTrailingEnabled)
                                return true;
                            triggerPips = ShortCountdownTrailingTrigger;
                            trailingPips = ShortCountdownTrailingStop;
                            break;
                        default:
                            return true;
                    }
                }

                switch (p.TradeType) {
                    case TradeType.Buy: {
                        var distance = Symbol.Bid - p.EntryPrice;
                        if (distance >= triggerPips*Symbol.PipSize) {
                            var newStopLossPrice = Math.Round(Symbol.Bid - trailingPips*Symbol.PipSize, Symbol.Digits);
                            if (p.StopLoss == null || newStopLossPrice > p.StopLoss)
                                ModifyPosition(p, newStopLossPrice, p.TakeProfit);
                        }
                    }
                        break;

                    case TradeType.Sell: {
                        var distance = p.EntryPrice - Symbol.Ask;
                        if (distance >= triggerPips*Symbol.PipSize) {
                            var newStopLossPrice = Math.Round(Symbol.Ask + trailingPips*Symbol.PipSize, Symbol.Digits);
                            if (p.StopLoss == null || newStopLossPrice < p.StopLoss)
                                ModifyPosition(p, newStopLossPrice, p.TakeProfit);
                        }
                    }
                        break;
                }

                return true;
                // continue loop
            });
        }

        protected override void OnBar() {
            var index = MarketSeries.Close.Count - 1;

            var comboState = tdCombo.Signal.ComboState(index - 1);
            switch (comboState) {
                case TDCombo.ComboStates.BuySetupFinalNumber:
                    OnTDComboSetupFinished(index, TDCombo.State.BuySetupped);
                    break;
                case TDCombo.ComboStates.SellSetupFinalNumber:
                    OnTDComboSetupFinished(index, TDCombo.State.SellSetupped);
                    break;
                case TDCombo.ComboStates.BuyCountdownFinalNumber:
                    OnTDComboCountdownFinished(index, TDCombo.State.BuySetupped);
                    break;
                case TDCombo.ComboStates.SellCountdownFinalNumber:
                    OnTDComboCountdownFinished(index, TDCombo.State.SellSetupped);
                    break;
            }
        }

        protected override void OnStop() {
            Positions.Opened -= OnPositionOpened;
            Positions.Closed -= OnPositionClosed;

            Print("Long: [{0}]", filterResults.longTrade);
            Print("Short: [{0}]", filterResults.shortTrade);
        }

        protected override void OnError(Error error) {
            PlaySound("alert.mp3");

            if (NotifyError) {
                var title = string.Format("cBot:{0} is troubling now!!", GetType().Name);
                SendEmail(title, error.ToString());
            }
        }

        protected override double GetFitness(GetFitnessArgs args) {
            switch (CustomFitnessType) {
                case 0:
                    return filterResults.Total;
                case 1:
                    return filterResults.Filtered;
                case 2:
                    return filterResults.Passed;
                case 3:
                    return filterResults.FilterPassedFactor;
                default:
                    return 0.0;
            }
        }

        #endregion

        #region Delegate Methods

        private void OnPositionOpened(PositionOpenedEventArgs args) {
            var p = args.Position;
            if (p.Label == GetOrderLabel())
                trailingPositions.Add(p);
        }

        private void OnPositionClosed(PositionClosedEventArgs args) {
            var p = args.Position;
            if (p.Label == GetOrderLabel()) {
                trailingPositions.Remove(p);

                if (p.NetProfit >= 0) {
                    PlaySound("alert_short.mp3");
                    PlaySound("bomb_2.mp3");
                }
                else
                    PlaySound("bomb_1.mp3");
            }

            if (DigitsProtection) {
                var margin = MagicalMargin;
                switch (margin.state) {
                    case MagicalMagin.State.Expanded:
                        Print("Protected margin expanded.");
                        if (NotifyMarginExpanded)
                            SendEmail("Protected margin expanded.",
                                "Congratulations!! Protected margin expanded.\n" + "Current FreeMargin is " +
                                margin.value + ".");
                        break;
                    case MagicalMagin.State.Erosioned:
                        Print("Protected margin erosioned.");
                        if (NotifyMarginErosioned) {
                            var message = "Sorry... Protected margin erosioned.";
                            if (ForceStopOnMarginErosioned)
                                message += "cBot(" + GetType().Name + ") is terminated.";
                            SendEmail("Executing order canceled...", message);
                        }
                        if (ForceStopOnMarginErosioned)
                            Stop();
                        // terminates this cBot
                        break;
                }
            }
        }

        #endregion

        #region TDCombo

        private void OnTDComboSetupFinished(int index, TDCombo.State state) {
            Print("OnTDComboSetupFinished invoked at index " + index);

            if (!CheckRadar(index))
                return;

            switch (state) {
                case TDCombo.State.BuySetupped:
                    filterResults.longTrade.setupTotal++;
                    if (LongTradeWithSetup &&
                        (CheckIntersection(index, state) && CheckDeMarker(state, true) && CheckIchimoku(state, true)))
                        ExecuteOrder(TradeType.Buy, true);
                    break;
                case TDCombo.State.SellSetupped:
                    filterResults.shortTrade.setupTotal++;
                    if (ShortTradeWithSetup && CheckIntersection(index, state) && CheckDeMarker(state, false) &&
                        CheckIchimoku(state, false))
                        ExecuteOrder(TradeType.Sell, false);
                    break;
            }
        }

        private void OnTDComboCountdownFinished(int index, TDCombo.State state) {
            Print("OnTDComboCountdownFinished invoked at index " + index);

            if (!CheckRadar(index))
                return;

            switch (state) {
                case TDCombo.State.BuySetupped:
                    filterResults.longTrade.countDownTotal++;
                    if (LongTradeWithCountdown && CheckDeMarker(state, true) && CheckIchimoku(state, true))
                        ExecuteOrder(TradeType.Buy, true);
                    break;
                case TDCombo.State.SellSetupped:
                    filterResults.shortTrade.countDownTotal++;
                    if (ShortTradeWithCountdown && CheckDeMarker(state, false) && CheckIchimoku(state, false))
                        ExecuteOrder(TradeType.Sell, false);
                    break;
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Executes an order.
        /// </summary>
        /// <param name="tradeType"></param>
        /// <param name="isSetupped"></param>
        private void ExecuteOrder(TradeType tradeType, bool isSetupped) {
            // check order count
            var maxPosition = 0;
            if (isSetupped) {
                switch (tradeType) {
                    case TradeType.Buy:
                        maxPosition = LongSetupMaxPositionCount;
                        break;
                    case TradeType.Sell:
                        maxPosition = ShortSetupMaxPositionCount;
                        break;
                }
            }
            else {
                switch (tradeType) {
                    case TradeType.Buy:
                        maxPosition = LongCountdownMaxPositionCount;
                        break;
                    case TradeType.Sell:
                        maxPosition = ShortCountdownMaxPositionCount;
                        break;
                }
            }
            var orderCount = Positions.Count(p => {
                var o = OrderCommentObject.Parse(p.Comment);
                return o.Valid && o.isSetupped == isSetupped && o.tradeType.Equals(tradeType);
            });
            if (orderCount >= maxPosition) {
                Print("Order count has already reached for max. Executing order is canceled.");
                return;
            }

            var margin = MagicalMargin;

            // check is value erosioned
            if (margin.state == MagicalMagin.State.Erosioned) {
                Print("Executing order canceled...");
                if (NotifyMarginErosioned) {
                    var message =
                        "Executing order is canceled.\nBecause your value is protected by Digits Protection System.\n";
                    if (ForceStopOnMarginErosioned)
                        message += "cBot(" + GetType().Name + ") is terminated.";
                    SendEmail("Executing order canceled...", message);
                }
                if (ForceStopOnMarginErosioned)
                    Stop();
                // terminates this cBot
                return;
                // cancel order
            }

            var quantity = 0.0;
            var stopLossInPips = 0.0;
            var takeProfitInPips = 0.0;
            var allowedSlippageInPips = 0.0;
            var limitBreak = false;

            if (isSetupped) {
                switch (tradeType) {
                    case TradeType.Buy:
                        quantity = LongSetupQuantity;
                        stopLossInPips = LongSetupStopLossInPips;
                        takeProfitInPips = LongSetupTakeProfitInPips;
                        allowedSlippageInPips = LongSetupAllowedSlippageInPips;
                        limitBreak = LongSetupLimitBreak;
                        break;

                    case TradeType.Sell:
                        quantity = ShortSetupQuantity;
                        stopLossInPips = ShortSetupStopLossInPips;
                        takeProfitInPips = ShortSetupTakeProfitInPips;
                        allowedSlippageInPips = ShortSetupAllowedSlippageInPips;
                        limitBreak = ShortSetupLimitBreak;
                        break;
                }
            }
            else {
                switch (tradeType) {
                    case TradeType.Buy:
                        quantity = LongCountdownQuantity;
                        stopLossInPips = LongCountdownStopLossInPips;
                        takeProfitInPips = LongCountdownTakeProfitInPips;
                        allowedSlippageInPips = LongCountdownAllowedSlippageInPips;
                        limitBreak = LongCountdownLimitBreak;
                        break;

                    case TradeType.Sell:
                        quantity = ShortCountdownQuantity;
                        stopLossInPips = ShortCountdownStopLossInPips;
                        takeProfitInPips = ShortCountdownTakeProfitInPips;
                        allowedSlippageInPips = ShortCountdownAllowedSlippageInPips;
                        limitBreak = ShortCountdownLimitBreak;
                        break;
                }
            }

            // if sl < 0, it means ratio of tp and sl
            if (stopLossInPips < 0)
                stopLossInPips = takeProfitInPips*(-stopLossInPips);
            // if quantity < 0, it means risk percentage
            if (quantity < 0) {
                var marginVolume = margin.value*(-quantity/100.0);
                var maxLost = stopLossInPips*Symbol.PipValue*Symbol.LotSize;
                quantity = marginVolume/maxLost;
            }
            var volume = Symbol.QuantityToVolume(quantity);
            // lot -> volume
            var comment = new OrderCommentObject {
                isSetupped = isSetupped,
                tradeType = tradeType
            }.ToString();
            ExecuteOrder(tradeType, limitBreak, volume, stopLossInPips, takeProfitInPips, allowedSlippageInPips, comment);

            PlaySound("launch_rocket_1.mp3");
        }

        /// <summary>
        /// Executes order.
        /// </summary>
        /// <param name="tradeType"></param>
        /// <param name="limitBreak"></param>
        /// <param name="volume"></param>
        /// <param name="stopLossInPips"></param>
        /// <param name="takeProfitInPips"></param>
        /// <param name="allowedSlippageInPips"></param>
        /// <param name="comment"></param>
        private void ExecuteOrder(TradeType tradeType, bool limitBreak, long volume, double? stopLossInPips,
            double? takeProfitInPips, double? allowedSlippageInPips, string comment) {
            long normalized;
            if (limitBreak && volume > Symbol.VolumeMax) {
                ExecuteOrder(tradeType, true, volume - Symbol.VolumeMax, stopLossInPips, takeProfitInPips,
                    allowedSlippageInPips, comment);
                normalized = Symbol.VolumeMax;
            }
            else {
                normalized = Symbol.NormalizeVolume(volume, RoundingMode.Down);
            }
            ExecuteMarketOrder(tradeType, Symbol, normalized, GetOrderLabel(), stopLossInPips, takeProfitInPips,
                allowedSlippageInPips, comment);
        }

        /// <summary>
        /// Gets label text for each order.
        /// </summary>
        /// <returns></returns>
        private string GetOrderLabel() {
            return string.Format("{0} ({1} | {2})", GetType().Name, Symbol.Code, TimeFrame);
        }

        /// <summary>
        /// Check current market with TDCombo intersection.
        /// </summary>
        /// <param name="index">latest market index</param>
        /// <param name="state">setup state</param>
        /// <returns></returns>
        private bool CheckIntersection(int index, TDCombo.State state) {
            var checkTo = index;
            var setupCount = state == TDCombo.State.BuySetupped ? tdCombo.BuySetupCount : tdCombo.SellSetupCount;
            var setup0 = index - setupCount;

            bool result;

            switch (state) {
                case TDCombo.State.BuySetupped: {
                    var checkFrom = setup0 + LongTradeTDComboIntersectionFrom;
                    result = setupCount < 4 ||
                             checkFrom.RangeTo(checkTo).All(i => MarketSeries.Low[i - 3] > MarketSeries.Close[i]);
                }
                    filterResults.longTrade.setupCheck.AddResult(result);
                    break;
                case TDCombo.State.SellSetupped: {
                    var checkFrom = setup0 + ShortTradeTDComboIntersectionFrom;
                    result = setupCount < 4 ||
                             checkFrom.RangeTo(checkTo).All(i => MarketSeries.High[i - 3] < MarketSeries.Close[i]);
                }
                    filterResults.shortTrade.setupCheck.AddResult(result);
                    break;
                default:
                    result = false;
                    break;
            }

            Print("TDCombo Check Setup: result is '{0}'", result ? "passed" : "blocked");

            return result;
        }

        /// <summary>
        /// Check current market with DeMarker.
        /// </summary>
        /// <param name="state">setup state</param>
        /// <param name="isSetupped">setup or countdown</param>
        /// <returns></returns>
        private bool CheckDeMarker(TDCombo.State state, bool isSetupped) {
            var v = 0.0;
            var m = 0.0;
            var M = 0.0;

            if (isSetupped) {
                switch (state) {
                    case TDCombo.State.BuySetupped:
                        v = demarker.Result.Last(1 + LongSetupDeMarkerShiftBack);
                        m = LongSetupTradeDeMarkerMin;
                        M = LongSetupTradeDeMarkerMax;
                        break;
                    case TDCombo.State.SellSetupped:
                        v = demarker.Result.Last(1 + ShortSetupDeMarkerShiftBack);
                        m = ShortSetupTradeDeMarkerMin;
                        M = ShortSetupTradeDeMarkerMax;
                        break;
                }
            }
            else {
                switch (state) {
                    case TDCombo.State.BuySetupped:
                        v = demarker.Result.Last(1 + LongCountdownDeMarkerShiftBack);
                        m = LongCountdownTradeDeMarkerMin;
                        M = LongCountdownTradeDeMarkerMax;
                        break;
                    case TDCombo.State.SellSetupped:
                        v = demarker.Result.Last(1 + ShortCountdownDeMarkerShiftBack);
                        m = ShortCountdownTradeDeMarkerMin;
                        M = ShortCountdownTradeDeMarkerMax;
                        break;
                }
            }

            var result = m <= v && v <= M;

            switch (state) {
                case TDCombo.State.BuySetupped:
                    filterResults.longTrade.demarkerCheck.AddResult(result);
                    break;
                case TDCombo.State.SellSetupped:
                    filterResults.shortTrade.demarkerCheck.AddResult(result);
                    break;
            }

            Print(
                "DeMarker: trade type is {0}, value is {1:0.###}, filter range is [{2:0.##}, {3:0.##}], result is '{4}'",
                state == TDCombo.State.BuySetupped ? "Long" : "Short", v, m, M, result ? "passed" : "blocked");

            return result;
        }

        /// <summary>
        /// Check current market with IchimokuKikoHyo.
        /// </summary>
        /// <param name="state">setup state</param>
        /// <param name="isSetupped">setup or countdown</param>
        /// <returns></returns>
        private bool CheckIchimoku(TDCombo.State state, bool isSetupped) {
            var result = true;

            var shiftBack = 0;
            var active = false;

            if (isSetupped) {
                switch (state) {
                    case TDCombo.State.BuySetupped:
                        shiftBack = LongSetupIchimokuShiftBack;
                        active = LongSetupTradeIchimokuActive;
                        break;
                    case TDCombo.State.SellSetupped:
                        shiftBack = ShortSetupIchimokuShiftBack;
                        active = ShortSetupTradeIchimokuActive;
                        break;
                }
            }
            else {
                switch (state) {
                    case TDCombo.State.BuySetupped:
                        shiftBack = LongCountdownIchimokuShiftBack;
                        active = LongCountdownTradeIchimokuActive;
                        break;
                    case TDCombo.State.SellSetupped:
                        shiftBack = ShortCountdownIchimokuShiftBack;
                        active = ShortCountdownTradeIchimokuActive;
                        break;
                }
            }

            var open = MarketSeries.Open.Last(1 + shiftBack);
            var a = ichimoku.SenkouSpanA.Last(1 + shiftBack);
            var b = ichimoku.SenkouSpanB.Last(1 + shiftBack);

            switch (state) {
                case TDCombo.State.BuySetupped:
                    // in the cloud or under the cloud?
                    result = !active || open >= a || open >= b;
                    filterResults.longTrade.ichimokuCheck.AddResult(result);
                    break;
                case TDCombo.State.SellSetupped:
                    // in the cloud or over the cloud?
                    result = !active || open <= a || open <= b;
                    filterResults.shortTrade.ichimokuCheck.AddResult(result);
                    break;
            }

            Print(
                "一目均衡表: 先行スパン1 is {0:0.#####},  先行スパン2 is {1:0.#####} MarketSeries.Open is {2:0.#####}, result is '{3}'",
                a, b, open, result ? "passed" : "blocked");

            return result;
        }

        private bool CheckRadar(int index) {
            if (radar == null) {
                Print("SONAR is disabled. so not checked.");
                return true;
            }
            var result = (int) radar.ShouldStopTrade[index] == 0;
            Print(result
                ? "No news recently. SONAR allows the trade!"
                : "There is/are/was/ware news recently. SONAR denies the trade.");
            return result;
        }

        /// <summary>
        /// Sends an Email. (ignored on backtesting)
        /// </summary>
        /// <param name="title">title of the email</param>
        /// <param name="message">message text of the email</param>
        private void SendEmail(string title, string message) {
            if (IsBacktesting || !EmailEnabled)
                return;
            Notifications.SendEmail("aegis@notify.com", EmailAddress, title, message);
        }

        /// <summary>
        /// Play a Sound.
        /// </summary>
        /// <param name="fileName"></param>
        private void PlaySound(string fileName) {
            if (IsBacktesting || !SoundEnabled)
                return;
            var documentDir = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            Notifications.PlaySound(documentDir + "\\cAlgo\\Sources\\Robots\\AEGIS\\Sounds\\" + fileName);
        }

        #endregion

        #region Digits Protection

        private IOrderedEnumerable<long> protectedDigits;
        private double lastProtectedMargin = -1;
        private readonly List<Position> trailingPositions = new List<Position>();

        private struct MagicalMagin {
            public double value;

            public State state;

            public enum State {
                Normal,
                Erosioned,
                Expanded
            }
        }

        /// <summary>
        /// Gets MagicMargin. (Digits Protection System)
        /// </summary>
        /// <returns>MagicMargin or -1 if Margin is 'erosioned'.</returns>
        [SuppressMessage("ReSharper", "PossibleMultipleEnumeration")]
        private MagicalMagin MagicalMargin {
            get {
                var margin = new MagicalMagin();
                margin.value = Account.FreeMargin;
                margin.state = MagicalMagin.State.Normal;

                if (!DigitsProtection)
                    return margin;

                // construct list
                if (protectedDigits == null)
                    protectedDigits =
                        (ProtectDigitsFrom - 1).RangeTo(17)
                            .Select(d => (long) Math.Pow(10, d - 1))
                            .OrderByDescending(d => d);

                // calculate protected value
                // ReSharper disable once ReturnValueOfPureMethodIsNotUsed
                protectedDigits.each_cons(2).Any(dd => {
                    var d1 = dd.Max();
                    var d2 = dd.Min();
                    var block = (int) (margin.value - d2)/(int) d1;
                    if (block > 0 && margin.value >= d2) {
                        Print("Digits Protection: {0} digits protected.", Math.Log10(d1) + 1);
                        Print("Digits Protection: {0} {1} is protected.", block*d1, Account.Currency);

                        var protectedMargin = block*d1;
                        margin.value -= protectedMargin;

                        if (lastProtectedMargin > protectedMargin)
                            margin.state = MagicalMagin.State.Erosioned;
                        if (lastProtectedMargin < protectedMargin)
                            margin.state = MagicalMagin.State.Expanded;
                        lastProtectedMargin = protectedMargin;
                        return true;
                        // break loop
                    }
                    return false;
                    // continue loop
                });

                Print("Digits Protection: FreeMargin={0}, MagicMargin={1}", Account.FreeMargin, margin);
                return margin;
            }
        }

        #endregion
    }

    #region Helper Object Classes

    public class OrderCommentObject {
        public bool isSetupped;
        public TradeType tradeType;
        private bool valid = true;

        public override string ToString() {
            if (!valid)
                return "";
            return (isSetupped ? "setup" : "countdown") + "/" + tradeType;
        }

        public static OrderCommentObject Parse(string str) {
            var obj = new OrderCommentObject();
            if (string.IsNullOrEmpty(str))
                return obj;

            try {
                var s = str.Split(new[] {
                    "/"
                }, StringSplitOptions.None);
                if (s.Length != 2)
                    throw new ArgumentException();
                if (s[0] != "setup" && s[0] != "countdown")
                    throw new ArgumentException();
                obj.isSetupped = s[0] == "setup";
                obj.tradeType = (TradeType) Enum.Parse(typeof(TradeType), s[1]);
                obj.valid = true;
            }
            catch {
                obj.valid = false;
            }

            return obj;
        }

        public bool Valid {
            get { return valid; }
        }
    }

    #endregion

    #region Extensions

    /// <summary>
    /// IEnumerable Extensions
    /// </summary>
    public static class IEnumerableExtensions {
        /// <summary>
        /// each_cons method like a ruby
        /// </summary>
        /// <typeparam name="T">generics type</typeparam>
        /// <param name="enumerable">collection</param>
        /// <param name="length">range length</param>
        /// <returns>collection of items in each range</returns>
        [SuppressMessage("ReSharper", "PossibleMultipleEnumeration")]
        [SuppressMessage("ReSharper", "ExceptionNotDocumentedOptional")]
        public static IEnumerable<IEnumerable<T>> each_cons<T>(this IEnumerable<T> enumerable, int length) {
            for (var i = 0; i < enumerable.Count() - length + 1; i++) {
                yield return enumerable.Skip(i).Take(length);
            }
        }
    }

    #endregion
}
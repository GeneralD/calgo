using System;
using System.Globalization;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using cAlgo.Indicators;

namespace cAlgo
{
    [Indicator(IsOverlay = false, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class JapaneseLegacyCalender : Indicator
    {
        private JapaneseLunisolarCalendar jCalender;

        [Parameter(DefaultValue = 0.0)]
        public double Parameter { get; set; }

        [Output("潮")]
        public IndicatorDataSeries Shio { get; set; }

        protected override void Initialize()
        {
            jCalender = new JapaneseLunisolarCalendar();
        }

        public override void Calculate(int index)
        {
            var d = MarketSeries.OpenTime[index];
            var sYear = jCalender.GetSexagenaryYear(d);
            var kan = jCalender.GetCelestialStem(sYear);
            var shi = jCalender.GetTerrestrialBranch(sYear);

            var jYear = jCalender.GetYear(d);
            var jMonth = jCalender.GetMonth(d);
            var jDay = jCalender.GetDayOfMonth(d);
            var jHour = jCalender.GetHour(d);
            var jMin = jCalender.GetMinute(d);

            var jDayx8 = jDay * 8;
            var maxShioHour1 = (jDayx8 / 10) % 12;
            var maxShioHour2 = maxShioHour1 + 12;
            var minShioHour1 = maxShioHour1 + 6;
            var minShioHour2 = minShioHour1 + 12;
            var shioMin = (jDayx8 % 10) * 6;

            var text = string.Format("十干: {0}\n十二支: {1}\n十干十二支: {2}", GetKan(kan), GetShi(shi), GetEto(sYear));
            ChartObjects.DrawText("JPN KAN & SHI", text, StaticPosition.TopCenter, Colors.LightPink);

            text = string.Format("旧暦: {0}年{1}月{2}日\n新暦: {3}年{4}月{5}日", jYear, jMonth, jDay, d.Year, d.Month, d.Day);
            ChartObjects.DrawText("JPN DATETIME", text, StaticPosition.TopLeft, Colors.LightSteelBlue);

            text = string.Format("満潮:  {0}時{1}分, {2}時{3}分\n干潮:  {4}時{5}分, {6}時{7}分", maxShioHour1, shioMin, maxShioHour2, shioMin, minShioHour1, shioMin, minShioHour2, shioMin);
            ChartObjects.DrawText("JPN SHIO TIMES", text, StaticPosition.TopRight, Colors.LightSeaGreen);

            if (jMin == shioMin && (jHour == maxShioHour1 || jHour == maxShioHour2))
                ChartObjects.DrawVerticalLine("JPN MAX SHIO LINE" + index, index, Colors.LightSkyBlue, 2.0, LineStyle.DotsRare);

            if (jMin == shioMin && (jHour == minShioHour1 || jHour == minShioHour2))
                ChartObjects.DrawVerticalLine("JPN MIN SHIO LINE" + index, index, Colors.SkyBlue, 1.0, LineStyle.DotsVeryRare);
        }

        private static char GetKan(int year)
        {
            const string jikkan = "庚辛壬癸甲乙丙丁戊己";
            return jikkan[year % 10];
        }

        private static char GetShi(int year)
        {
            const string juunishi = "申酉戌亥子丑寅卯辰巳午未";
            return juunishi[year % 12];
        }

        private static string GetEto(int year)
        {
            return string.Format("{0}{1}", GetKan(year), GetShi(year));
        }
    }
}

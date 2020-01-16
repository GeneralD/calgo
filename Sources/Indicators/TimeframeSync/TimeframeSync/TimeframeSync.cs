using System;
using cAlgo.API;
using cAlgo.API.Internals;
using cAlgo.API.Indicators;
using cAlgo.Indicators;
using System.Collections.Generic;

namespace cAlgo
{
    [Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
    public class TimeframeSync : Indicator
    {
        [Parameter(DefaultValue = "Sync")]
        public string Group { get; set; }

        [Parameter("Show group name", DefaultValue = true)]
        public bool ShowGroupName { get; set; }

        protected override void Initialize()
        {
            if (Group == null)
                return;

            CommonTimeframeProvider.InitChart(Group, this);

            if (ShowGroupName)
                Chart.DrawStaticText("syncGroupText", Group, VerticalAlignment.Top, HorizontalAlignment.Left, Chart.ColorSettings.ForegroundColor);
        }

        public override void Calculate(int index)
        {
        }
    }

    public static class CommonTimeframeProvider
    {
        private static Dictionary<string, List<Indicator>> _groups = new Dictionary<string, List<Indicator>>();
        private static object _lock = new object();

        public static void InitChart(string @group, Indicator indicator)
        {
            lock (_lock)
            {
                List<Indicator> indicators;

                if (!_groups.TryGetValue(@group, out indicators))
                {
                    indicators = new List<Indicator>();
                    _groups[@group] = indicators;
                }

                var charts = indicators.ToArray();
                var timeframe = indicator.TimeFrame;

                foreach (var anotherIndicator in charts)
                {
                    if (timeframe != anotherIndicator.TimeFrame)
                    {
                        indicators.Remove(anotherIndicator);
                        anotherIndicator.BeginInvokeOnMainThread(() => anotherIndicator.Chart.TryChangeTimeFrame(timeframe));
                    }
                }
                indicators.Add(indicator);
            }
        }
    }
}

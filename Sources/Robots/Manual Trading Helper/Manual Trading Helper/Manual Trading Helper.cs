using System;
using System.Threading;
using System.Windows.Forms;
using WindowsFormsApplication;
using cAlgo.API;

namespace cAlgo {
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
    public class ManualTradingHelper : Robot {
        [Parameter("Slippage", DefaultValue = 4, MinValue = 1, MaxValue = 10, Step = 1)]
        public double MarketRangeInPips { get; set; }

        private Form _form;

        protected override void OnStart() {
            try {
                new Thread(() => {
                    _form = new RootForm(this, MarketRangeInPips);
                    // close to Stop()
                    _form.Disposed += (sender, args) => Stop();
                    Application.Run(_form);
                }).Start();
            } catch (Exception e) {
                Print(e);
            }
        }

        protected override void OnStop() { _form.Dispose(); }
    }
}
using System;
using System.Threading;
using System.Windows.Forms;
using WindowsFormsApplication;
using cAlgo.API;

namespace cAlgo {
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
    public class ManualTradingHelperv2 : Robot {
        private Form _form;

        protected override void OnStart() {
            try {
                new Thread(() => {
                    _form = new RootForm(this);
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
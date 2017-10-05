using cAlgo.API;
using SendToProwl;

namespace cAlgo {
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.Internet)]
    public class ProwlBot : Robot {
        [Parameter("Prowl API Key")]
        public string ApiKey { get; set; }

        protected override void OnStart() {
            base.OnStart();

            // not support backtest.
            if (IsBacktesting) return;

            Positions.Opened += args => {
                var p = args.Position;
                Notify(string.Format("A new position[{0}] is opened.", p.Id),
                    string.Format(
                        "{0} {1} {2:0.##} lots at {3:0.######}. Commissions={4:0.##}.",
                        p.TradeType == TradeType.Buy ? "Bought" : "Sold",
                        p.SymbolCode, p.Quantity, p.EntryPrice, p.Commissions));
            };

            Positions.Closed += args => {
                var p = args.Position;
                Notify(string.Format("The position[{0}] is closed.", p.Id),
                    string.Format("{0:0.##}pips. Gross={1:0.}, Net={2:0.}, Balance={3:0.}",
                        p.Pips, p.GrossProfit, p.NetProfit, Account.Balance));
            };
        }

//        protected override void OnStop() {
//            base.OnStop();
//            Notify("cBot", "A cBot stops.", ProwlNotificationPriority.High);
//        }

        protected override void OnError(Error error) {
            base.OnError(error);
            Notify("Error", "An error is occurred on " + GetType().Name, ProwlNotificationPriority.Emergency);
        }

        private void Notify(string title, string message,
            ProwlNotificationPriority priority = ProwlNotificationPriority.Normal) {
            new ProwlClient().SendNotification(new ProwlNotification {
                Application = string.Format("{0}[{1} {2}]",
                    Account.BrokerName, Account.IsLive ? "Live" : "Demo", Account.Number),
                ApiKey = ApiKey,
                Event = title,
                Description = message,
                Priority = priority
            });
        }
    }
}
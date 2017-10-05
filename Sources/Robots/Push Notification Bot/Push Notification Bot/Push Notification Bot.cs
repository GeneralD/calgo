using cAlgo.API;
using SendToProwl;
using NMALib;

namespace cAlgo {
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.Internet)]
    public class PushNotificationBot : Robot {
        /// <summary>
        /// Prowl's API Key.<br/>
        /// Prowl is Push-Notification-Service for iOS.
        /// </summary>
        [Parameter("Prowl API Key")]
        public string ProwlApiKey { get; set; }

        /// <summary>
        /// Notify-My-Android's API key. <br/>
        /// Notify-My-Android is Push-Notification-Service for Android.
        /// </summary>
        [Parameter("NMA API Key")]
        public string NMAApiKey { get; set; }

        [Parameter("Notify Position Opened", DefaultValue = true)]
        public bool NotifyOnPositionOpened { get; set; }

        [Parameter("Notify Position Closed", DefaultValue = true)]
        public bool NotifyOnPositionClosed { get; set; }

        [Parameter("Notify OnStop", DefaultValue = false)]
        public bool NotifyOnStop { get; set; }

        [Parameter("Notify OnError", DefaultValue = false)]
        public bool NotifyOnError { get; set; }

        protected override void OnStart() {
            base.OnStart();

            if (NotifyOnPositionOpened)
                Positions.Opened += args => {
                    var p = args.Position;
                    Notify(string.Format("A new position[{0}] is opened.", p.Id),
                        string.Format(
                            "{0} {1} {2:0.##} lots at {3:0.######}. Commissions={4:0.##}.",
                            p.TradeType == TradeType.Buy ? "Bought" : "Sold",
                            p.SymbolCode, p.Quantity, p.EntryPrice, p.Commissions));
                };

            if (NotifyOnPositionClosed)
                Positions.Closed += args => {
                    var p = args.Position;
                    Notify(string.Format("The position[{0}] is closed.", p.Id),
                        string.Format("{0:0.##}pips. Gross={1:0.}, Net={2:0.}, Balance={3:0.}",
                            p.Pips, p.GrossProfit, p.NetProfit, Account.Balance));
                };
        }

        protected override void OnStop() {
            base.OnStop();
            if (NotifyOnStop)
                Notify("cBot", "A cBot stops.", NotificationPriority.High);
        }

        protected override void OnError(Error error) {
            base.OnError(error);
            if (NotifyOnError)
                Notify("Error", "An error is occurred on " + GetType().Name, NotificationPriority.Emergency);
        }

        private void Notify(string title, string message,
            NotificationPriority priority = NotificationPriority.Normal) {
            // not support backtest.
            if (IsBacktesting) return;

            var appName = string.Format("{0}[{1} {2}]",
                Account.BrokerName, Account.IsLive ? "Live" : "Demo", Account.Number);

            if (!string.IsNullOrEmpty(ProwlApiKey))
                new ProwlClient().SendNotification(new ProwlNotification {
                    Application = appName,
                    ApiKey = ProwlApiKey,
                    Event = title,
                    Description = message,
                    Priority = (ProwlNotificationPriority) priority
                });

            if (!string.IsNullOrEmpty(NMAApiKey))
                new NMAClient(new NMAClientConfiguration {
                    ApplicationName = appName,
                    ApiKeychain = NMAApiKey
                }).PostNotification(new NMANotification {
                    Event = title,
                    Description = message,
                    Priority = (NMANotificationPriority) priority
                });
        }
    }

    public enum NotificationPriority {
        VeryLow = -2,
        Moderate = -1,
        Normal = 0,
        High = 1,
        Emergency = 2
    }
}
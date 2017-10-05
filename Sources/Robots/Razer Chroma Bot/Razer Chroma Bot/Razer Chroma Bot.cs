using System.Linq;
using cAlgo.API;
using Corale.Colore.Core;
using Corale.Colore.Razer.Keyboard.Effects;

namespace cAlgo {
    [Robot(TimeZone = TimeZones.UTC, AccessRights = AccessRights.FullAccess)]
    public class RazerChromaBot : Robot {
        private static readonly Color BearColor = new Color(1f, .33f, 0f);
        private static readonly Color BullColor = Color.Green;
        private static readonly Color NewtralColor = Color.White;

        private IChroma chroma;

        protected override void OnStart() {
            chroma = Corale.Colore.Core.Chroma.Instance;
            chroma.Initialize();
        }

        protected override void OnTick() {
            var totalProfit = Positions.Sum(position => position.NetProfit);
            if (totalProfit > 0) {
                chroma.SetAll(BullColor);
            } else if (totalProfit < 0) {
                chroma.SetAll(BearColor);
            } else {
                chroma.SetAll(NewtralColor);
            }
        }

        protected override void OnStop() { chroma.Uninitialize(); }
    }
}
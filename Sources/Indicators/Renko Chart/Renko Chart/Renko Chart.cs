using cAlgo.API;
using cAlgo.API.Internals;

namespace cAlgo.Indicators
{
    [Indicator(IsOverlay = true, AccessRights = AccessRights.None)]
    public class RenkoChart : Indicator
    {
        private readonly double[] _buffer = new double[401];
        private double _c;
        private int _ind;

        private MarketSeries _m1Series;
        private double _nu;
        private double _onu;

        [Parameter("Renko Pips", DefaultValue = 10)]
        public int Pips { get; set; }

        protected override void Initialize()
        {
            _m1Series = MarketData.GetSeries(TimeFrame.Minute);
        }

        public override void Calculate(int index)
        {
            if (!IsLastBar)
            {
                _c = _m1Series.Close.Last(7000) / Symbol.PipSize;
                _nu = (_c - _c % Pips) * Symbol.PipSize;
                _onu = _nu;
                _buffer[0] = _nu;
                for (var i = 7000; i > 0; i--)
                {
                    _c = _m1Series.Median.Last(i);
                    push();
                }
                return;
            }
            _ind = index;
            _c = _m1Series.Close.Last(0);
            push();
            for (var i = 0; i < 150; i++)
                if (_buffer[i + 1] < _buffer[i])
                    ChartObjects.DrawLine(string.Format("li_{0}", _ind - i), _ind - i, _buffer[i + 1], _ind - i, _buffer[i], Colors.SeaGreen, 5);
                else
                    ChartObjects.DrawLine(string.Format("li_{0}", _ind - i), _ind - i, _buffer[i + 1] - Symbol.PipSize * Pips, _ind - i, _buffer[i] - Symbol.PipSize * Pips, Colors.Tomato, 5);
        }

        private void push()
        {
            _nu = _c;
            while (_nu < _onu - Symbol.PipSize * Pips * 1.1)
            {
                _onu -= Symbol.PipSize * Pips;
                ppush();
            }
            while (_nu > _onu + Symbol.PipSize * Pips * 1.1)
            {
                _onu += Symbol.PipSize * Pips;
                ppush();
            }
        }

        private void ppush()
        {
            if (Equals(_buffer[0], _onu))
                return;
            for (var j = 400; j > 0; j--)
                _buffer[j] = _buffer[j - 1];
            _buffer[0] = _onu;
        }
    }
}

using System;
using cAlgo.API;
using cAlgo.API.Indicators;

namespace cAlgo
{
    [Indicator(IsOverlay = false, AccessRights = AccessRights.None)]

    public class SnakeForce : Indicator
    {
        [Parameter()]
        public DataSeries Source { get; set; }

        [Parameter("cPeriod", DefaultValue = 24)]
        public int cPeriod { get; set; }

        [Output("ForceUp", Color = Colors.Lime, PlotType = PlotType.Histogram, Thickness = 5)]
        public IndicatorDataSeries ForceUp { get; set; }

        [Output("ForceDown", Color = Colors.Red, PlotType = PlotType.Histogram, Thickness = 5)]
        public IndicatorDataSeries ForceDown { get; set; }

        [Output("ResistanceUp", Color = Colors.Lime, PlotType = PlotType.Histogram)]
        public IndicatorDataSeries ResistanceUp { get; set; }

        [Output("ResistanceDown", Color = Colors.Red, PlotType = PlotType.Histogram)]
        public IndicatorDataSeries ResistanceDown { get; set; }

        private IndicatorDataSeries Mart;
        private MovingAverage iMA;

        double Snake_Sum_Plus;
        double Snake_Sum_Minus;
        double Snake_Weight;
        double Snake_Sum;

        protected override void Initialize()
        {
            Mart = CreateDataSeries();
            iMA = Indicators.MovingAverage(Source, 6, MovingAverageType.Weighted);
        }

        public override void Calculate(int index)
        {
            int i = 0;
            int FirstPos = 0;

            if (index <= 50)
                return;

            if (cPeriod < 21)
                return;

            FirstPos = 1;
            if (FirstPos > index - cPeriod - 7)
            {
                FirstPos = index - cPeriod - 7;
                Mart[FirstPos + cPeriod] = SnakeFirstCalc(FirstPos + cPeriod, index);

                for (i = FirstPos; i < FirstPos - cPeriod - 1; i++)
                    SnakeNextCalc(i);
            }
            Snake(FirstPos, index);
        }

        void Snake(int Pos, int index)
        {
            if (Pos < 6)
                Pos = index - 6;

            Mart[Pos] = SnakeFirstCalc(Pos, index);
            Drawing(Pos);
            Pos++;
            while (Pos <= index - 5)
            {
                Mart[Pos] = SnakeNextCalc(Pos);
                Drawing(Pos);
                Pos++;
            }
            while (Pos < index)
            {
                Mart[Pos] = SnakeFirstCalc(Pos, index);
                Drawing(Pos);
                Pos++;
            }
            if (Pos == index)
            {
                Mart[Pos] = iMA.Result.LastValue;
                Drawing(Pos);
            }
            return;
        }

        double SnakePrice(int Shift)
        {
            return MarketSeries.Close[Shift];
        }

        double SnakeFirstCalc(int Shift, int index)
        {
            int w = 0;
            int j = 0;
            int i = 0;

            Snake_Sum = 0.0;
            if (Shift > (index - 5))
            {
                Snake_Weight = 0.0;
                i = 0;
                w = Shift - 5;
                while (w <= Shift)
                {
                    i++;
                    Snake_Sum = Snake_Sum + i * SnakePrice(w);
                    Snake_Weight = Snake_Weight + i;
                    w++;
                }
                while (w <= index)
                {
                    i--;
                    Snake_Sum = Snake_Sum + i * SnakePrice(w);
                    Snake_Weight = Snake_Weight + i;
                    w++;
                }
            }
            else
            {
                Snake_Sum_Minus = 0.0;
                Snake_Sum_Plus = 0.0;
                for (j = Shift + 5,i = Shift - 5,w = 1; w <= 5; j--,i++,w++)
                {
                    Snake_Sum = Snake_Sum + w * (SnakePrice(i) + SnakePrice(j));
                    Snake_Sum_Minus = Snake_Sum_Minus + SnakePrice(i);
                    Snake_Sum_Plus = Snake_Sum_Plus + SnakePrice(j);
                }
                Snake_Sum = Snake_Sum + 6 * SnakePrice(Shift);
                Snake_Sum_Minus = Snake_Sum_Minus + SnakePrice(Shift);
                Snake_Weight = 36;
            }
            return (Snake_Sum / Snake_Weight);
        }

        double SnakeNextCalc(int Shift)
        {
            Snake_Sum_Plus = Snake_Sum_Plus + SnakePrice(Shift + 5);
            Snake_Sum = Snake_Sum - Snake_Sum_Minus + Snake_Sum_Plus;
            Snake_Sum_Minus = Snake_Sum_Minus - SnakePrice(Shift - 6) + SnakePrice(Shift);
            Snake_Sum_Plus = Snake_Sum_Plus - SnakePrice(Shift);
            return Snake_Sum / Snake_Weight;
        }

        void Drawing(int Shift)
        {
            double Dval = 0;
            double val = 0;

            val = 5 * (Mart[Shift] - Mart[ArrayMinimum(Mart, cPeriod, Shift)]) / 9;
            Dval = 5 * (Mart[Shift] - Mart[Shift - 1] + Mart[ArrayMinimum(Mart, cPeriod, Shift - 1)] - Mart[ArrayMinimum(Mart, cPeriod, Shift)]) / 9;
            if (Dval > 0)
            {
                ForceUp[Shift] = val;
                ResistanceUp[Shift] = 0;
            }
            else
            {
                ForceUp[Shift] = 0;
                ResistanceUp[Shift] = val;
            }
            val = 5 * (Mart[Shift] - Mart[ArrayMaximum(Mart, cPeriod, Shift)]) / 9;
            Dval = 5 * (Mart[Shift] - Mart[Shift - 1] + Mart[ArrayMaximum(Mart, cPeriod, Shift - 1)] - Mart[ArrayMaximum(Mart, cPeriod, Shift)]) / 9;
            if (Dval < 0)
            {
                ForceDown[Shift] = val;
                ResistanceDown[Shift] = 0;
            }
            else
            {
                ForceDown[Shift] = 0;
                ResistanceDown[Shift] = val;
            }
            return;
        }

        int ArrayMaximum(IndicatorDataSeries array, int count = 0, int start = 0)
        {
            var result = start;
            for (var i = start - count + 1; i <= start - 1; i++)
            {
                if (array[i] > array[result])
                    result = i;
            }
            return result;
        }

        int ArrayMinimum(IndicatorDataSeries array, int count = 0, int start = 0)
        {
            var result = start;
            for (var i = start - count + 1; i <= start - 1; i++)
            {
                if (array[i] < array[result])
                    result = i;
            }
            return result;
        }

    }
}

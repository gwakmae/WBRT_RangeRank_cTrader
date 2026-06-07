using System;
using System.Collections.Generic;
using System.Linq;
using cAlgo.API;
using cAlgo.API.Internals;

namespace cAlgo.Indicators;

public partial class WBRT_RangeRank_Combined
{
    private bool IsSwingHigh(Bars bars, int index, int lastClosedIndex)
    {
        for (int k = 1; k <= _swingLeft; k++)
        {
            int j = index - k;
            if (j < 0)
                return false;

            if (bars.ClosePrices[index] <= bars.ClosePrices[j])
                return false;
        }

        for (int k = 1; k <= _swingRight; k++)
        {
            int j = index + k;
            if (j > lastClosedIndex)
                return false;

            if (bars.ClosePrices[index] <= bars.ClosePrices[j])
                return false;
        }

        return true;
    }

    private bool IsSwingLow(Bars bars, int index, int lastClosedIndex)
    {
        for (int k = 1; k <= _swingLeft; k++)
        {
            int j = index - k;
            if (j < 0)
                return false;

            if (bars.ClosePrices[index] >= bars.ClosePrices[j])
                return false;
        }

        for (int k = 1; k <= _swingRight; k++)
        {
            int j = index + k;
            if (j > lastClosedIndex)
                return false;

            if (bars.ClosePrices[index] >= bars.ClosePrices[j])
                return false;
        }

        return true;
    }

    private double CalcSwingATR()
    {
        TimeFrame tf = InpSwingATRUseChartTF ? TimeFrame : InpSwingATRTimeframe;
        int period = Math.Max(1, InpSwingATRPeriod);

        var b = MarketData.GetBars(tf);
        if (b == null || b.Count < period + 3)
            return 0.0;

        int lastClosed = b.Count - 2;
        int start = Math.Max(1, lastClosed - period + 1);

        double sum = 0.0;
        int valid = 0;

        for (int i = start; i <= lastClosed; i++)
        {
            double prevClose = b.ClosePrices[i - 1];
            double tr1 = b.HighPrices[i] - b.LowPrices[i];
            double tr2 = Math.Abs(b.HighPrices[i] - prevClose);
            double tr3 = Math.Abs(b.LowPrices[i] - prevClose);
            double tr = Math.Max(tr1, Math.Max(tr2, tr3));

            if (tr > 0 && !double.IsNaN(tr) && !double.IsInfinity(tr))
            {
                sum += tr;
                valid++;
            }
        }

        if (valid <= 0)
            return 0.0;

        return sum / valid;
    }

    private void AddPivot(List<WbrtPivot> pivots, WbrtPivot p)
    {
        if (pivots.Count > 0 && pivots[pivots.Count - 1].Type == p.Type)
        {
            var last = pivots[pivots.Count - 1];

            if (p.Type == 1 && p.Price > last.Price)
                pivots[pivots.Count - 1] = p;

            if (p.Type == -1 && p.Price < last.Price)
                pivots[pivots.Count - 1] = p;

            return;
        }

        if (InpUseATRSwingFilter && _swingAtr > 0.0 && pivots.Count > 0)
        {
            double minMove = _swingAtr * InpMinSwingATRMult;
            double diff = Math.Abs(p.Price - pivots[pivots.Count - 1].Price);

            if (diff < minMove)
                return;
        }

        pivots.Add(p);
    }

    private List<WbrtPivot> CollectSwingPivots(Bars bars)
    {
        var pivots = new List<WbrtPivot>();

        if (bars == null || bars.Count < _swingLeft + _swingRight + 20)
            return pivots;

        int lastClosed = bars.Count - 2;
        if (lastClosed <= _swingLeft + _swingRight)
            return pivots;

        int start = Math.Max(_swingLeft, lastClosed - _lookbackBars + 1);
        int end = lastClosed - _swingRight;

        if (end <= start)
            return pivots;

        for (int i = start; i <= end; i++)
        {
            bool high = IsSwingHigh(bars, i, lastClosed);
            bool low = IsSwingLow(bars, i, lastClosed);

            if (high && low)
                continue;

            if (high)
            {
                AddPivot(pivots, new WbrtPivot
                {
                    Index = i,
                    Time = bars.OpenTimes[i],
                    Price = bars.ClosePrices[i],
                    Type = 1
                });
            }
            else if (low)
            {
                AddPivot(pivots, new WbrtPivot
                {
                    Index = i,
                    Time = bars.OpenTimes[i],
                    Price = bars.ClosePrices[i],
                    Type = -1
                });
            }
        }

        return pivots;
    }
}

using System;
using cAlgo.API;
using cAlgo.API.Internals;

namespace cAlgo.Indicators;

public partial class WBRT_RangeRank_Combined
{
    private double GetCurrentMarketPrice()
    {
        if (Symbol.Bid > 0 && Symbol.Ask > 0)
            return (Symbol.Bid + Symbol.Ask) * 0.5;

        if (Symbol.Bid > 0)
            return Symbol.Bid;

        if (Symbol.Ask > 0)
            return Symbol.Ask;

        if (Bars != null && Bars.Count > 0)
            return Bars.ClosePrices[Bars.Count - 1];

        return 0.0;
    }

    private bool GetAtrValue(TimeFrame tf, int period, out double atr)
    {
        atr = 0.0;
        period = Math.Max(1, period);

        var b = MarketData.GetBars(tf);
        if (b == null || b.Count < period + 3)
            return false;

        int lastClosed = b.Count - 2;
        int start = Math.Max(1, lastClosed - period + 1);

        double sum = 0.0;
        int valid = 0;

        for (int i = start; i <= lastClosed; i++)
        {
            double prevClose = b.ClosePrices[i - 1];

            double tr = Math.Max(
                b.HighPrices[i] - b.LowPrices[i],
                Math.Max(
                    Math.Abs(b.HighPrices[i] - prevClose),
                    Math.Abs(b.LowPrices[i] - prevClose)
                )
            );

            if (tr > 0 && !double.IsNaN(tr) && !double.IsInfinity(tr))
            {
                sum += tr;
                valid++;
            }
        }

        if (valid <= 0)
            return false;

        atr = sum / valid;
        return atr > 0;
    }

    private bool CalcAutoTodayRange(out double rangeHigh, out double rangeLow)
    {
        rangeHigh = 0.0;
        rangeLow = 0.0;

        var d1 = MarketData.GetBars(TimeFrame.Daily);
        double d1Open = 0.0;

        if (d1 != null && d1.Count > 0)
            d1Open = d1.OpenPrices[d1.Count - 1];

        if (d1Open <= 0.0)
            d1Open = GetCurrentMarketPrice();

        if (d1Open <= 0.0)
            return false;

        double atr;

        if (!GetAtrValue(InpAutoRangeATRTimeframe, InpAutoRangeATRPeriod, out atr) || atr <= 0.0)
            atr = d1Open * WBRT_FALLBACK_RANGE_PCT;

        double gap = atr * InpAutoRangeATRMultiplier;

        double minGap = Math.Max(Symbol.TickSize * 1000.0, d1Open * 0.001);
        if (gap < minGap)
            gap = minGap;

        rangeHigh = Math.Round(d1Open + gap, Symbol.Digits);
        rangeLow = Math.Round(d1Open - gap, Symbol.Digits);

        return rangeHigh > rangeLow;
    }

    private void CreateRangeHLine(string name, double price, Color color, string tooltip)
    {
        Chart.RemoveObject(name);

        var h = Chart.DrawHorizontalLine(name, price, color, 2, LineStyle.Lines);
        h.IsInteractive = true;
    }

    private void EnsureRangeLines()
    {
        if (!InpAutoCreateRangeLines)
            return;

        DateTime d1Time = DateTime.MinValue;
        var d1 = MarketData.GetBars(TimeFrame.Daily);

        if (d1 != null && d1.Count > 0)
            d1Time = d1.OpenTimes[d1.Count - 1];

        bool highExists = Chart.FindObject("DTS_Range_High") != null;
        bool lowExists = Chart.FindObject("DTS_Range_Low") != null;

        bool needCreate = !highExists || !lowExists;

        if (InpRecreateRangeOnNewD1 &&
            d1Time > DateTime.MinValue &&
            _lastRangeD1Time > DateTime.MinValue &&
            d1Time != _lastRangeD1Time)
        {
            needCreate = true;
        }

        if (!needCreate)
        {
            if (d1Time > DateTime.MinValue)
                _lastRangeD1Time = d1Time;

            return;
        }

        if (!CalcAutoTodayRange(out var rangeHigh, out var rangeLow))
            return;

        CreateRangeHLine("DTS_Range_High", rangeHigh, InpRangeHighColor, "DTS Range High");
        CreateRangeHLine("DTS_Range_Low", rangeLow, InpRangeLowColor, "DTS Range Low");

        if (d1Time > DateTime.MinValue)
            _lastRangeD1Time = d1Time;
    }

    private bool GetTodayRange(out double rangeLow, out double rangeHigh, out DateTime todayStart, out DateTime todayEnd, out string rangeSource)
    {
        rangeLow = 0.0;
        rangeHigh = 0.0;
        rangeSource = "";

        var d1 = MarketData.GetBars(TimeFrame.Daily);
        todayStart = d1 != null && d1.Count > 0 ? d1.OpenTimes[d1.Count - 1] : Server.Time.Date;
        todayEnd = todayStart.AddDays(1);

        if (InpUseDTSRangeIfExists)
        {
            var highLine = Chart.FindObject("DTS_Range_High") as ChartHorizontalLine;
            var lowLine = Chart.FindObject("DTS_Range_Low") as ChartHorizontalLine;

            if (highLine != null && lowLine != null)
            {
                double rh = highLine.Y;
                double rl = lowLine.Y;

                if (rh > rl)
                {
                    double extra = InpExtraRangePoints * Symbol.TickSize;

                    rangeHigh = rh + extra;
                    rangeLow = rl - extra;
                    rangeSource = "DTS_RANGE_LINES";

                    return true;
                }
            }
        }

        if (!CalcAutoTodayRange(out rangeHigh, out rangeLow))
            return false;

        rangeSource = "AUTO_ATR";
        return true;
    }
}

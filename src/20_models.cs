using System;
using System.Collections.Generic;
using cAlgo.API;

namespace cAlgo.Indicators;

public sealed class WbrtPivot
{
    public int Index { get; set; }
    public DateTime Time { get; set; }
    public double Price { get; set; }

    // 1 = swing high, -1 = swing low
    public int Type { get; set; }
}

public sealed class WbrtChannelCandidate
{
    // 1 = Bull, -1 = Bear
    public int Direction { get; set; }

    public WbrtPivot P1 { get; set; }
    public WbrtPivot P2 { get; set; }
    public WbrtPivot P3 { get; set; }

    public double CenterNow { get; set; }
    public double UpperNow { get; set; }
    public double LowerNow { get; set; }

    public double Score { get; set; }
    public string Name { get; set; }
}

public sealed class WbrtCalculationResult
{
    public int PivotCount { get; set; }
    public int ChannelCount { get; set; }
    public int DrawnCount { get; set; }
    public double CurrentPrice { get; set; }
    public DateTime RefreshTime { get; set; }
}

public partial class WBRT_RangeRank_Combined
{
    private const string WBRT_PREFIX = "WBRT_TL_";
    private const int WBRT_AUTO_ATR_PERIOD = 14;
    private const double WBRT_AUTO_ATR_MULT = 1.0;
    private const double WBRT_FALLBACK_RANGE_PCT = 0.005;

    private static readonly Color WBRT_BULL_COLOR = Color.DarkGreen;
    private static readonly Color WBRT_BEAR_COLOR = Color.Red;

    private DateTime _lastClosedBarTime = DateTime.MinValue;
    private DateTime _lastRangeD1Time = DateTime.MinValue;
    private DateTime _lastRefreshTime = DateTime.MinValue;

    private double _swingAtr;

    private int _lookbackBars;
    private int _maxRecentPivots;
    private int _maxPatternAgeBars;
    private int _maxPatternWindows;

    private int _swingLeft = 5;
    private int _swingRight = 5;
}

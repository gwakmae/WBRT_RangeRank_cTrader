using System;
using System.Collections.Generic;

using cAlgo.API;
using cAlgo.API.Internals;

namespace cAlgo.Indicators;

[Indicator(IsOverlay = true, TimeZone = TimeZones.UTC, AccessRights = AccessRights.None)]
public partial class WBRT_RangeRank_Combined : Indicator
{
    protected override void Initialize()
    {
        ApplyTFAutoParams();

        CreateTopPanel();
        UpdateInfoLabels(DateTime.MinValue, 0.0, 0, 0, 0);

        RunCalculation(true);

        Print("WBRT RangeRank Combined cTrader Indicator initialized.");
    }

    public override void Calculate(int index)
    {
        if (index != Bars.Count - 1)
            return;

        if (Bars == null || Bars.Count < _swingLeft + _swingRight + 20)
            return;

        int lastClosed = Bars.Count - 2;
        if (lastClosed < 0)
            return;

        DateTime closedBarTime = Bars.OpenTimes[lastClosed];

        if (_lastClosedBarTime == closedBarTime)
            return;

        _lastClosedBarTime = closedBarTime;

        RunCalculation(false);
    }

    private void RequestRefresh()
    {
        _lastClosedBarTime = DateTime.MinValue;
        RunCalculation(true);
    }

    private void RunCalculation(bool force)
    {
        if (Bars == null || Bars.Count < _swingLeft + _swingRight + 20)
            return;

        EnsureRangeLines();
        DeleteMyObjects();

        // 오른쪽 하단 WBRT Channel 요약 텍스트 강제 제거
        Chart.RemoveObject(WBRT_PREFIX + "SUMMARY");

        double currentPrice = GetCurrentMarketPrice();

        if (currentPrice <= 0.0 && Bars.Count > 0)
            currentPrice = Bars.ClosePrices[Bars.Count - 1];

        _swingAtr = CalcSwingATR();

        List<WbrtPivot> pivots = CollectSwingPivots(Bars);

        List<WbrtChannelCandidate> channels = new List<WbrtChannelCandidate>();

        if (pivots.Count >= 3)
            channels = CollectChannels(pivots, currentPrice);

        int drawn = DrawTopChannels(channels, currentPrice);

        _lastRefreshTime = Server.Time;

        UpdateInfoLabels(_lastRefreshTime, currentPrice, pivots.Count, channels.Count, drawn);

        if (InpDebugLog)
        {
            Print($"[WBRT] refresh={_lastRefreshTime:HH:mm:ss}, pivots={pivots.Count}, channels={channels.Count}, drawn={drawn}");
        }
    }

    private void ApplyTFAutoParams()
    {
        string tf = WbrtTf.Short(TimeFrame);

        switch (tf)
        {
            case "M1":
                _lookbackBars = InpLookbackBars > 0 ? InpLookbackBars : 500;
                _maxRecentPivots = InpMaxRecentPivots > 0 ? InpMaxRecentPivots : 8;
                _swingLeft = 8;
                _swingRight = 8;
                break;

            case "M2":
            case "M3":
            case "M4":
                _lookbackBars = InpLookbackBars > 0 ? InpLookbackBars : 400;
                _maxRecentPivots = InpMaxRecentPivots > 0 ? InpMaxRecentPivots : 8;
                _swingLeft = 7;
                _swingRight = 7;
                break;

            case "M5":
                _lookbackBars = InpLookbackBars > 0 ? InpLookbackBars : 200;
                _maxRecentPivots = InpMaxRecentPivots > 0 ? InpMaxRecentPivots : 10;
                _swingLeft = 4;
                _swingRight = 4;
                break;

            case "M6":
            case "M10":
            case "M12":
                _lookbackBars = InpLookbackBars > 0 ? InpLookbackBars : 250;
                _maxRecentPivots = InpMaxRecentPivots > 0 ? InpMaxRecentPivots : 7;
                _swingLeft = 6;
                _swingRight = 6;
                break;

            case "M15":
            case "M20":
                _lookbackBars = InpLookbackBars > 0 ? InpLookbackBars : 200;
                _maxRecentPivots = InpMaxRecentPivots > 0 ? InpMaxRecentPivots : 6;
                _swingLeft = 5;
                _swingRight = 5;
                break;

            case "M30":
                _lookbackBars = InpLookbackBars > 0 ? InpLookbackBars : 200;
                _maxRecentPivots = InpMaxRecentPivots > 0 ? InpMaxRecentPivots : 6;
                _swingLeft = 5;
                _swingRight = 5;
                break;

            case "H1":
                _lookbackBars = InpLookbackBars > 0 ? InpLookbackBars : 150;
                _maxRecentPivots = InpMaxRecentPivots > 0 ? InpMaxRecentPivots : 6;
                _swingLeft = 4;
                _swingRight = 4;
                break;

            case "H4":
                _lookbackBars = InpLookbackBars > 0 ? InpLookbackBars : 120;
                _maxRecentPivots = InpMaxRecentPivots > 0 ? InpMaxRecentPivots : 6;
                _swingLeft = 3;
                _swingRight = 3;
                break;

            case "D1":
            case "W1":
            case "MN":
            default:
                _lookbackBars = InpLookbackBars > 0 ? InpLookbackBars : 100;
                _maxRecentPivots = InpMaxRecentPivots > 0 ? InpMaxRecentPivots : 5;
                _swingLeft = 3;
                _swingRight = 3;
                break;
        }

        // 입력값이 명시적으로 들어오면 자동값보다 우선
        if (InpSwingLeft > 0)
            _swingLeft = InpSwingLeft;

        if (InpSwingRight > 0)
            _swingRight = InpSwingRight;

        _maxPatternAgeBars = InpMaxPatternAgeBars > 0 ? InpMaxPatternAgeBars : 0;
        _maxPatternWindows = InpMaxPatternWindows > 0 ? InpMaxPatternWindows : 10;
    }

    protected override void OnDestroy()
    {
        DeleteMyObjects();

        Chart.RemoveObject(WBRT_PREFIX + "SUMMARY");

        Chart.RemoveObject("DTS_Range_High");
        Chart.RemoveObject("DTS_Range_Low");

        RemoveAllControls();

        Print("WBRT RangeRank Combined cTrader Indicator destroyed.");
    }
}

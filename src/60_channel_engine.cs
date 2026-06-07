using System;
using System.Collections.Generic;
using System.Linq;
using cAlgo.API;

namespace cAlgo.Indicators;

public partial class WBRT_RangeRank_Combined
{
    // cTrader Bars index는 과거 -> 현재 방향으로 증가한다.
    // P1이 과거, P3가 최근이면:
    // dBar = P3.Index - P1.Index > 0
    // slope = price per bar
    private bool GetMainSlope(WbrtPivot a, WbrtPivot b, out double slope)
    {
        slope = 0.0;

        int dBar = b.Index - a.Index;
        if (dBar == 0)
            return false;

        slope = (b.Price - a.Price) / dBar;

        return !double.IsNaN(slope) && !double.IsInfinity(slope);
    }

    // Bar-index 기준 직선 가격
    // price = base + slope * (targetIndex - baseIndex)
    private double LineByBar(int baseIndex, double basePrice, double slope, int targetIndex)
    {
        return basePrice + slope * (targetIndex - baseIndex);
    }

    private void SortChannelsByRecent(List<WbrtChannelCandidate> channels)
    {
        channels.Sort((a, b) =>
        {
            int t = b.P3.Time.CompareTo(a.P3.Time);
            if (t != 0)
                return t;

            return b.Score.CompareTo(a.Score);
        });
    }

    private List<WbrtChannelCandidate> CollectChannels(List<WbrtPivot> pivots, double currentPrice)
    {
        var channels = new List<WbrtChannelCandidate>();

        if (pivots == null || pivots.Count < 3)
            return channels;

        int minIdx = 0;

        if (_maxRecentPivots > 0 && pivots.Count > _maxRecentPivots)
            minIdx = pivots.Count - _maxRecentPivots;

        if (minIdx < 0)
            minIdx = 0;

        double dirBuffer = InpDirectionBufferPoints > 0
            ? InpDirectionBufferPoints * Symbol.TickSize
            : 0.0;

        double minWidth = Symbol.TickSize * 0.5;

        // 현재 진행 중인 봉 기준
        int evalIdx = Bars.Count - 1;

        // ------------------------------------------------------------
        // 상승 채널
        // H - L - H
        // 상단선: high1 -> high2
        // 하단선: low를 지나는 평행선
        // ------------------------------------------------------------
        if (InpDrawBullish)
        {
            for (int i = minIdx; i <= pivots.Count - 3; i++)
            {
                if (!(pivots[i].Type == 1 && pivots[i + 1].Type == -1 && pivots[i + 2].Type == 1))
                    continue;

                var high1 = pivots[i];
                var low = pivots[i + 1];
                var high2 = pivots[i + 2];

                if (!(high1.Time < low.Time && low.Time < high2.Time))
                    continue;

                if (high2.Price <= high1.Price + dirBuffer)
                    continue;

                if (!GetMainSlope(high1, high2, out double slope))
                    continue;

                double upperAtLow = LineByBar(high1.Index, high1.Price, slope, low.Index);
                double width = upperAtLow - low.Price;

                if (width <= minWidth)
                    continue;

                double upperNow = LineByBar(high1.Index, high1.Price, slope, evalIdx);
                double lowerNow = LineByBar(low.Index, low.Price, slope, evalIdx);

                channels.Add(new WbrtChannelCandidate
                {
                    Direction = 1,
                    P1 = high1,
                    P2 = low,
                    P3 = high2,
                    UpperNow = upperNow,
                    LowerNow = lowerNow,
                    CenterNow = (upperNow + lowerNow) / 2.0,
                    Score = 100.0,
                    Name = WBRT_PREFIX + "CH_BULL_" + high1.Index + "_" + high2.Index
                });
            }
        }

        // ------------------------------------------------------------
        // 하락 채널
        // L - H - L
        // 하단선: low1 -> low2
        // 상단선: high를 지나는 평행선
        // ------------------------------------------------------------
        if (InpDrawBearish)
        {
            for (int i = minIdx; i <= pivots.Count - 3; i++)
            {
                if (!(pivots[i].Type == -1 && pivots[i + 1].Type == 1 && pivots[i + 2].Type == -1))
                    continue;

                var low1 = pivots[i];
                var high = pivots[i + 1];
                var low2 = pivots[i + 2];

                if (!(low1.Time < high.Time && high.Time < low2.Time))
                    continue;

                if (low2.Price >= low1.Price - dirBuffer)
                    continue;

                if (!GetMainSlope(low1, low2, out double slope))
                    continue;

                double lowerAtHigh = LineByBar(low1.Index, low1.Price, slope, high.Index);
                double width = high.Price - lowerAtHigh;

                if (width <= minWidth)
                    continue;

                double lowerNow = LineByBar(low1.Index, low1.Price, slope, evalIdx);
                double upperNow = LineByBar(high.Index, high.Price, slope, evalIdx);

                channels.Add(new WbrtChannelCandidate
                {
                    Direction = -1,
                    P1 = low1,
                    P2 = high,
                    P3 = low2,
                    UpperNow = upperNow,
                    LowerNow = lowerNow,
                    CenterNow = (upperNow + lowerNow) / 2.0,
                    Score = 100.0,
                    Name = WBRT_PREFIX + "CH_BEAR_" + low1.Index + "_" + low2.Index
                });
            }
        }

        SortChannelsByRecent(channels);
        return channels;
    }

    private int DrawTopChannels(List<WbrtChannelCandidate> channels, double currentPrice)
    {
        if (channels == null || channels.Count <= 0)
            return 0;

        SortChannelsByRecent(channels);

        int maxDraw = InpMaxLines;
        if (maxDraw < 0)
            maxDraw = 0;

        if (maxDraw > channels.Count)
            maxDraw = channels.Count;

        if (maxDraw <= 0)
            return 0;

        // 현재 진행 중인 봉 기준
        int evalIdx = Bars.Count - 1;

        int drawn = 0;

        for (int i = 0; i < maxDraw; i++)
        {
            var ch = channels[i];

            if (!GetMainSlope(ch.P1, ch.P3, out double slope))
                continue;

            // 메인선이 P2 위치에서 갖는 값
            double mainAtP2 = LineByBar(ch.P1.Index, ch.P1.Price, slope, ch.P2.Index);

            // 평행선 offset
            double bandOffset = ch.P2.Price - mainAtP2;

            // 오른쪽으로 충분히 연장할 bar index
            int endIndex = InpRayRight
                ? evalIdx + Math.Max(InpLabelShiftBars + 20, 20)
                : ch.P3.Index;

            // 메인선 시작/끝 가격
            double mainAtStart = ch.P1.Price;
            double mainAtEnd = LineByBar(ch.P1.Index, ch.P1.Price, slope, endIndex);

            // 평행선 시작/끝 가격
            double bandAtStart = mainAtStart + bandOffset;
            double bandAtEnd = mainAtEnd + bandOffset;

            // 현재봉 index에서의 가격
            double mainNow = LineByBar(ch.P1.Index, ch.P1.Price, slope, evalIdx);
            double bandNow = mainNow + bandOffset;

            if (ch.Direction == 1)
            {
                ch.UpperNow = mainNow;
                ch.LowerNow = bandNow;
            }
            else
            {
                ch.LowerNow = mainNow;
                ch.UpperNow = bandNow;
            }

            ch.CenterNow = (ch.UpperNow + ch.LowerNow) / 2.0;
            channels[i] = ch;

            string baseName = ch.Name + "_R" + (i + 1);

            Color mainClr;
            Color bandClr;

            if (ch.Direction == 1)
            {
                mainClr = WBRT_BULL_COLOR;
                bandClr = Color.LimeGreen;
            }
            else
            {
                mainClr = WBRT_BEAR_COLOR;
                bandClr = Color.LightCoral;
            }

            double midAtStart = (mainAtStart + bandAtStart) / 2.0;
            double midAtEnd = (mainAtEnd + bandAtEnd) / 2.0;

            // 핵심 수정:
            // DateTime 기준 DrawTrendLine이 아니라 barIndex 기준 DrawTrendLine 사용
            // 그래야 패널 가격과 화면의 추세선 가격이 동일해짐.
            if (ch.Direction == 1)
            {
                DrawTrendLineObj(
                    baseName + "_UPPER",
                    ch.P1.Index,
                    mainAtStart,
                    endIndex,
                    mainAtEnd,
                    mainClr,
                    InpLineWidth,
                    InpLineStyle
                );

                DrawTrendLineObj(
                    baseName + "_LOWER",
                    ch.P1.Index,
                    bandAtStart,
                    endIndex,
                    bandAtEnd,
                    bandClr,
                    InpLineWidth,
                    InpLineStyle
                );
            }
            else
            {
                DrawTrendLineObj(
                    baseName + "_LOWER",
                    ch.P1.Index,
                    mainAtStart,
                    endIndex,
                    mainAtEnd,
                    mainClr,
                    InpLineWidth,
                    InpLineStyle
                );

                DrawTrendLineObj(
                    baseName + "_UPPER",
                    ch.P1.Index,
                    bandAtStart,
                    endIndex,
                    bandAtEnd,
                    bandClr,
                    InpLineWidth,
                    InpLineStyle
                );
            }

            DrawTrendLineObj(
                baseName + "_CENTER",
                ch.P1.Index,
                midAtStart,
                endIndex,
                midAtEnd,
                mainClr,
                1,
                LineStyle.Dots
            );

            drawn++;
        }

        DrawChannelPanel(channels.Take(drawn).ToList(), currentPrice);

        return drawn;
    }
}

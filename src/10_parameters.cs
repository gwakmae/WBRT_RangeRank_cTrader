using cAlgo.API;

namespace cAlgo.Indicators;

public partial class WBRT_RangeRank_Combined
{
    [Parameter("Swing Left", DefaultValue = 5, MinValue = 1, MaxValue = 50, Group = "스윙/패턴 설정")]
    public int InpSwingLeft { get; set; }

    [Parameter("Swing Right", DefaultValue = 5, MinValue = 1, MaxValue = 50, Group = "스윙/패턴 설정")]
    public int InpSwingRight { get; set; }

    [Parameter("Use ATR Swing Filter", DefaultValue = true, Group = "스윙/패턴 설정")]
    public bool InpUseATRSwingFilter { get; set; }

    [Parameter("Min Swing ATR Mult", DefaultValue = 1.0, MinValue = 0.0, Group = "스윙/패턴 설정")]
    public double InpMinSwingATRMult { get; set; }

    [Parameter("Swing ATR Use Chart TF", DefaultValue = true, Group = "스윙/패턴 설정")]
    public bool InpSwingATRUseChartTF { get; set; }

    [Parameter("Swing ATR TimeFrame", DefaultValue = "Daily", Group = "스윙/패턴 설정")]
    public TimeFrame InpSwingATRTimeframe { get; set; }

    [Parameter("Swing ATR Period", DefaultValue = 14, MinValue = 1, MaxValue = 200, Group = "스윙/패턴 설정")]
    public int InpSwingATRPeriod { get; set; }

    [Parameter("Draw Bullish", DefaultValue = true, Group = "스윙/패턴 설정")]
    public bool InpDrawBullish { get; set; }

    [Parameter("Draw Bearish", DefaultValue = true, Group = "스윙/패턴 설정")]
    public bool InpDrawBearish { get; set; }

    [Parameter("Direction Buffer Points", DefaultValue = 0, MinValue = 0, Group = "스윙/패턴 설정")]
    public int InpDirectionBufferPoints { get; set; }

    [Parameter("Max Lines", DefaultValue = 3, MinValue = 0, MaxValue = 10, Group = "스윙/패턴 설정")]
    public int InpMaxLines { get; set; }

    [Parameter("Max Recent Pivots 0=Auto", DefaultValue = 0, MinValue = 0, MaxValue = 100, Group = "최근 파동 탐색")]
    public int InpMaxRecentPivots { get; set; }

    [Parameter("Max Pattern Age Bars 0=Auto", DefaultValue = 0, MinValue = 0, MaxValue = 5000, Group = "최근 파동 탐색")]
    public int InpMaxPatternAgeBars { get; set; }

    [Parameter("Max Pattern Windows 0=Auto", DefaultValue = 0, MinValue = 0, MaxValue = 100, Group = "최근 파동 탐색")]
    public int InpMaxPatternWindows { get; set; }

    [Parameter("Lookback Bars 0=Auto", DefaultValue = 0, MinValue = 0, MaxValue = 5000, Group = "최근 파동 탐색")]
    public int InpLookbackBars { get; set; }

    [Parameter("Auto Create Range Lines", DefaultValue = true, Group = "Range 설정")]
    public bool InpAutoCreateRangeLines { get; set; }

    [Parameter("Use DTS Range If Exists", DefaultValue = true, Group = "Range 설정")]
    public bool InpUseDTSRangeIfExists { get; set; }

    [Parameter("Recreate Range On New D1", DefaultValue = false, Group = "Range 설정")]
    public bool InpRecreateRangeOnNewD1 { get; set; }

    [Parameter("Auto Range ATR TimeFrame", DefaultValue = "Daily", Group = "Range 설정")]
    public TimeFrame InpAutoRangeATRTimeframe { get; set; }

    [Parameter("Auto Range ATR Period", DefaultValue = 14, MinValue = 1, MaxValue = 200, Group = "Range 설정")]
    public int InpAutoRangeATRPeriod { get; set; }

    [Parameter("Auto Range ATR Multiplier", DefaultValue = 1.0, MinValue = 0.1, MaxValue = 10.0, Group = "Range 설정")]
    public double InpAutoRangeATRMultiplier { get; set; }

    [Parameter("Extra Range Points", DefaultValue = 0, MinValue = 0, Group = "Range 설정")]
    public int InpExtraRangePoints { get; set; }

    [Parameter("Range High Color", DefaultValue = "Red", Group = "Range 설정")]
    public Color InpRangeHighColor { get; set; }

    [Parameter("Range Low Color", DefaultValue = "Teal", Group = "Range 설정")]
    public Color InpRangeLowColor { get; set; }

    [Parameter("Show Channel Panel", DefaultValue = true, Group = "표시 설정")]
    public bool InpShowCurrentPriceLabels { get; set; }

    [Parameter("Label Shift Bars", DefaultValue = 3, MinValue = 0, MaxValue = 100, Group = "표시 설정")]
    public int InpLabelShiftBars { get; set; }

    [Parameter("Label Font Size", DefaultValue = 14, MinValue = 8, MaxValue = 28, Group = "표시 설정")]
public int InpLabelFontSize { get; set; }

    [Parameter("Top Info Panel Y", DefaultValue = 55, MinValue = 0, MaxValue = 300, Group = "표시 설정")]
    public int InpTopInfoPanelY { get; set; }

    [Parameter("Channel Panel Y", DefaultValue = 145, MinValue = 0, MaxValue = 600, Group = "표시 설정")]
    public int InpChannelPanelY { get; set; }

    [Parameter("Line Width", DefaultValue = 3, MinValue = 1, MaxValue = 8, Group = "표시 설정")]
    public int InpLineWidth { get; set; }

    [Parameter("Line Style", DefaultValue = LineStyle.Solid, Group = "표시 설정")]
    public LineStyle InpLineStyle { get; set; }

    [Parameter("Ray Right / Extend", DefaultValue = true, Group = "표시 설정")]
    public bool InpRayRight { get; set; }

    [Parameter("Debug Log", DefaultValue = true, Group = "디버그")]
    public bool InpDebugLog { get; set; }
}

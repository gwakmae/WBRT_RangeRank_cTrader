using System;
using System.Collections.Generic;

using cAlgo.API;

namespace cAlgo.Indicators;

public partial class WBRT_RangeRank_Combined
{
    private StackPanel _channelPanel;
    private Button _channelToggleButton;

    // 기본값 false = 평소에는 접힘
    private bool _channelPanelExpanded = false;

    // 접었다가 다시 펼쳤을 때 마지막 채널 값을 보여주기 위한 저장값
    private List<WbrtChannelCandidate> _lastPanelChannels = new List<WbrtChannelCandidate>();
    private double _lastPanelCurrentPrice = 0.0;

    private void DeleteMyObjects()
    {
        RemoveObjectsByType<ChartTrendLine>();
        RemoveObjectsByType<ChartText>();
        RemoveObjectsByType<ChartStaticText>();
    }

    private void RemoveObjectsByType<T>() where T : ChartObject
    {
        var objects = Chart.FindAllObjects<T>();

        foreach (var obj in objects)
        {
            if (obj == null || string.IsNullOrWhiteSpace(obj.Name))
                continue;

            if (obj.Name.StartsWith(WBRT_PREFIX, StringComparison.Ordinal))
                Chart.RemoveObject(obj.Name);
        }
    }

    // 핵심 수정:
    // DateTime 기반이 아니라 barIndex 기반으로 추세선을 그림.
    // 계산도 barIndex 기준이므로 패널의 Upper/Mid/Lower 가격과
    // 화면 추세선의 현재봉 위치 가격이 일치한다.
    private void DrawTrendLineObj(
        string name,
        int index1,
        double price1,
        int index2,
        double price2,
        Color color,
        int width,
        LineStyle style)
    {
        Chart.RemoveObject(name);

        var line = Chart.DrawTrendLine(
            name,
            index1,
            price1,
            index2,
            price2,
            color,
            width,
            style
        );

        line.IsInteractive = true;
    }

    private string PriceFmt(double price)
    {
        return price.ToString("F" + Symbol.Digits);
    }

    private string DiffFmt(double diff)
    {
        string sign = diff >= 0 ? "+" : "";
        return sign + diff.ToString("F" + Symbol.Digits);
    }

    private Color DiffColor(double diff)
    {
        return diff >= 0 ? Color.DeepSkyBlue : Color.OrangeRed;
    }

    private int GetAutoChannelPanelY()
    {
        // WBRT 정보 패널 기준 Y
        int topY = InpTopInfoPanelY;

        // 대략적인 패널 높이값.
        // 접힌 상태: 버튼 한 줄
        // 펼친 상태: 버튼 + 갱신 + 가격 + 통계 + 새로고침 버튼
        int collapsedTopPanelHeight = 34;
        int expandedTopPanelHeight = 112;

        int gap = 6;

        if (_topPanelExpanded)
            return topY + expandedTopPanelHeight + gap;

        return topY + collapsedTopPanelHeight + gap;
    }

    private void RedrawChannelPanelFromLastState()
    {
        if (_lastPanelChannels == null || _lastPanelChannels.Count == 0)
            return;

        DrawChannelPanel(_lastPanelChannels, _lastPanelCurrentPrice);
    }

    private void DrawChannelPanel(List<WbrtChannelCandidate> channels, double currentPrice)
    {
        RemoveChannelPanel();

        if (!InpShowCurrentPriceLabels)
            return;

        if (channels == null || channels.Count == 0)
            return;

        // 마지막 값 저장
        _lastPanelChannels = new List<WbrtChannelCandidate>(channels);
        _lastPanelCurrentPrice = currentPrice;

        // 본문 글씨는 크게
        int font = Math.Max(12, InpLabelFontSize);

        // 접기/펼치기 버튼은 너무 커지지 않도록 고정
        int toggleFont = 10;

        _channelPanel = new StackPanel
        {
            Orientation = Orientation.Vertical,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,

            // 고정 Y 대신 WBRT 정보 패널 상태에 따라 자동 배치
            // 접힌 상태면 WBRT 버튼 바로 아래,
            // 펼친 상태면 WBRT 정보 전체 아래로 내려감.
            Margin = new Thickness(8, GetAutoChannelPanelY(), 8, 8),

            BackgroundColor = Color.Black,
            Opacity = 0.88
        };

        _channelToggleButton = new Button
        {
            Text = _channelPanelExpanded ? "CHANNEL 요약 접기 ▲" : "CHANNEL 요약 펼치기 ▼",

            // 기존 190은 너무 넓어서 글씨가 가운데로 밀려 보임.
            // 155 정도면 버튼 폭이 줄어들어 글자 위치가 더 자연스러움.
            Width = 155,
            Height = 24,

            BackgroundColor = Color.DimGray,
            ForegroundColor = Color.White,

            // 본문 Label Font Size와 분리해서 버튼은 작게 유지
            FontSize = toggleFont,

            Margin = new Thickness(2, 2, 2, 2)
        };

        _channelToggleButton.Click += _ =>
        {
            _channelPanelExpanded = !_channelPanelExpanded;

            DrawChannelPanel(_lastPanelChannels, _lastPanelCurrentPrice);
        };

        _channelPanel.AddChild(_channelToggleButton);

        // 접힌 상태면 버튼만 표시
        if (!_channelPanelExpanded)
        {
            Chart.AddControl(_channelPanel);
            return;
        }

        _channelPanel.AddChild(new TextBlock
        {
            Text = "CHANNEL 요약",
            ForegroundColor = Color.White,
            FontSize = font + 1,
            FontWeight = FontWeight.Bold,
            Margin = new Thickness(5, 5, 5, 3)
        });

        for (int i = 0; i < channels.Count; i++)
        {
            AddChannelPanelBlock(i + 1, channels[i], currentPrice);
        }

        Chart.AddControl(_channelPanel);
    }

    private void AddChannelPanelBlock(int rank, WbrtChannelCandidate ch, double currentPrice)
    {
        int font = Math.Max(12, InpLabelFontSize);

        bool bull = ch.Direction == 1;

        Color hdr = bull ? Color.LimeGreen : Color.OrangeRed;
        Color upperClr = bull ? Color.LimeGreen : Color.Red;
        Color lowerClr = bull ? Color.SeaGreen : Color.IndianRed;

        string arrow = bull ? "▲" : "▼";
        string dir = bull ? "BULL" : "BEAR";

        double diffUpper = currentPrice - ch.UpperNow;
        double diffMid = currentPrice - ch.CenterNow;
        double diffLower = currentPrice - ch.LowerNow;

        double absUpper = Math.Abs(diffUpper);
        double absMid = Math.Abs(diffMid);
        double absLower = Math.Abs(diffLower);

        string nearestName = "상단";
        double nearestDiff = diffUpper;

        if (absMid <= absUpper && absMid <= absLower)
        {
            nearestName = "중앙";
            nearestDiff = diffMid;
        }
        else if (absLower <= absUpper && absLower <= absMid)
        {
            nearestName = "하단";
            nearestDiff = diffLower;
        }

        string positionText = nearestDiff >= 0
            ? $"{nearestName} 위 {DiffFmt(nearestDiff)}"
            : $"{nearestName} 아래 {DiffFmt(nearestDiff)}";

        _channelPanel.AddChild(new TextBlock
        {
            Text = $"#{rank} {arrow} {dir}",
            ForegroundColor = hdr,
            FontSize = font + 1,
            FontWeight = FontWeight.Bold,
            Margin = new Thickness(5, 6, 5, 1)
        });

        _channelPanel.AddChild(new TextBlock
        {
            Text = "현재: " + positionText,
            ForegroundColor = DiffColor(nearestDiff),
            FontSize = font,
            FontWeight = FontWeight.Bold,
            Margin = new Thickness(5, 1, 5, 4)
        });

        AddPriceRow("상단", ch.UpperNow, diffUpper, upperClr);
        AddPriceRow("중앙", ch.CenterNow, diffMid, Color.Gold);
        AddPriceRow("하단", ch.LowerNow, diffLower, lowerClr);

        _channelPanel.AddChild(new TextBlock
        {
            Text = "──────────────",
            ForegroundColor = Color.DimGray,
            FontSize = font,
            Margin = new Thickness(5, 4, 5, 2)
        });
    }

    private void AddPriceRow(string key, double price, double diff, Color priceColor)
    {
        int font = Math.Max(12, InpLabelFontSize);

        var row = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Margin = new Thickness(5, 1, 5, 1)
        };

        row.AddChild(new TextBlock
        {
            Text = key,
            Width = 42,
            ForegroundColor = Color.LightGray,
            FontSize = font,
            FontWeight = FontWeight.Bold
        });

        row.AddChild(new TextBlock
        {
            Text = PriceFmt(price),
            Width = 95,
            ForegroundColor = priceColor,
            FontSize = font,
            FontWeight = FontWeight.Bold
        });

        row.AddChild(new TextBlock
        {
            Text = DiffFmt(diff),
            Width = 95,
            ForegroundColor = DiffColor(diff),
            FontSize = font,
            FontWeight = FontWeight.Bold
        });

        _channelPanel.AddChild(row);
    }

    private void RemoveChannelPanel()
    {
        if (_channelPanel == null)
            return;

        try
        {
            Chart.RemoveControl(_channelPanel);
        }
        catch
        {
        }

        _channelPanel = null;
        _channelToggleButton = null;
    }
}

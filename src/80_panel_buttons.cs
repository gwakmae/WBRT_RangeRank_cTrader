using System;

using cAlgo.API;

namespace cAlgo.Indicators;

public partial class WBRT_RangeRank_Combined
{
    private StackPanel _topPanel;
    private Button _topToggleButton;
    private Button _refreshButton;
    private TextBlock _infoTime;
    private TextBlock _infoPrice;
    private TextBlock _infoStat;

    // 기본값 false = 평소에는 접힘
    private bool _topPanelExpanded = false;

    // 접었다가 다시 펼쳤을 때 마지막 값을 보여주기 위한 저장값
    private DateTime _lastInfoRefreshTime = DateTime.MinValue;
    private double _lastInfoCurrentPrice = 0.0;
    private int _lastInfoPivotCount = 0;
    private int _lastInfoChannelCount = 0;
    private int _lastInfoDrawnCount = 0;

    private void CreateTopPanel()
    {
        RemoveTopPanel();

        _topPanel = new StackPanel
        {
            Orientation = Orientation.Vertical,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Top,

            // cTrader 기본 좌상단 인디케이터 정보와 겹치지 않도록 아래로 내림
            Margin = new Thickness(8, InpTopInfoPanelY, 8, 8),

            BackgroundColor = Color.Black,
            Opacity = 0.75
        };

        _topToggleButton = new Button
        {
            Text = _topPanelExpanded ? "WBRT 정보 접기 ▲" : "WBRT 정보 펼치기 ▼",

            // 버튼이 너무 넓으면 글자가 가운데로 밀려 보이므로 폭 축소
            Width = 124,
            Height = 24,

            BackgroundColor = Color.DimGray,
            ForegroundColor = Color.White,

            // 토글 버튼 글씨는 패널 본문 글씨 크기와 별도로 고정
            FontSize = 10,

            Margin = new Thickness(2, 2, 2, 2)
        };

        _topToggleButton.Click += _ =>
        {
            _topPanelExpanded = !_topPanelExpanded;

            CreateTopPanel();

            UpdateInfoLabels(
                _lastInfoRefreshTime,
                _lastInfoCurrentPrice,
                _lastInfoPivotCount,
                _lastInfoChannelCount,
                _lastInfoDrawnCount
            );

            // WBRT 정보 패널 높이가 바뀌었으므로 CHANNEL 요약 위치도 다시 그림
            RedrawChannelPanelFromLastState();
        };

        _topPanel.AddChild(_topToggleButton);

        // 접힌 상태면 버튼만 표시
        if (!_topPanelExpanded)
        {
            Chart.AddControl(_topPanel);
            return;
        }

        _infoTime = MakeInfoText("갱신: --:--:--", Color.LightGray);
        _infoPrice = MakeInfoText(SymbolName + " | " + WbrtTf.Short(TimeFrame), Color.White);
        _infoStat = MakeInfoText("Pivots:0  Ch:0  Drawn:0", Color.Silver);

        _refreshButton = new Button
        {
            Text = "↺ 새로고침",
            Width = 95,
            Height = 25,
            BackgroundColor = Color.SteelBlue,
            ForegroundColor = Color.White,
            FontSize = 11,

            // 정보 라벨과 버튼 사이 간격
            Margin = new Thickness(2, 5, 2, 2)
        };

        _refreshButton.Click += _ => RequestRefresh();

        _topPanel.AddChild(_infoTime);
        _topPanel.AddChild(_infoPrice);
        _topPanel.AddChild(_infoStat);
        _topPanel.AddChild(_refreshButton);

        Chart.AddControl(_topPanel);
    }

    private TextBlock MakeInfoText(string text, Color color)
    {
        return new TextBlock
        {
            Text = text,
            ForegroundColor = color,
            FontSize = 10,
            Margin = new Thickness(3, 1, 3, 1)
        };
    }

    private void UpdateInfoLabels(DateTime refreshTime, double currentPrice, int pivotCount, int channelCount, int drawn)
    {
        _lastInfoRefreshTime = refreshTime;
        _lastInfoCurrentPrice = currentPrice;
        _lastInfoPivotCount = pivotCount;
        _lastInfoChannelCount = channelCount;
        _lastInfoDrawnCount = drawn;

        if (_topPanel == null)
            CreateTopPanel();

        // 접힌 상태면 내부 라벨이 없으므로 값만 저장하고 종료
        if (!_topPanelExpanded)
            return;

        if (_infoTime == null || _infoPrice == null || _infoStat == null)
            CreateTopPanel();

        string timeText = refreshTime > DateTime.MinValue
            ? refreshTime.ToString("yyyy-MM-dd HH:mm:ss")
            : "--:--:--";

        _infoTime.Text = "갱신: " + timeText;
        _infoPrice.Text = SymbolName + " | " + WbrtTf.Short(TimeFrame) + " | " + PriceFmt(currentPrice);
        _infoStat.Text = "Pivots:" + pivotCount + "  Ch:" + channelCount + "  Drawn:" + drawn;
    }

    private void RemoveTopPanel()
    {
        if (_topPanel == null)
            return;

        try
        {
            Chart.RemoveControl(_topPanel);
        }
        catch
        {
        }

        _topPanel = null;
        _topToggleButton = null;
        _refreshButton = null;
        _infoTime = null;
        _infoPrice = null;
        _infoStat = null;
    }

    private void RemoveAllControls()
    {
        RemoveTopPanel();
        RemoveChannelPanel();
    }
}

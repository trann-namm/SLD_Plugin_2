using Autodesk.Revit.UI;
using System.Windows;
using System.Windows.Controls;

namespace SLD_Plugin_2
{
    public class SymbolPalette : Window
    {
        private UIApplication _uiApp;

        public SymbolPalette(UIApplication uiApp)
        {
            _uiApp = uiApp;
            Title = "SLD Symbol Palette";
            Width = 200; Height = 600;
            ResizeMode = ResizeMode.NoResize;
            Topmost = true;
            Left = 100; Top = 100;

            var stack = new StackPanel
            {
                Background = new System.Windows.Media.SolidColorBrush(
                System.Windows.Media.Color.FromRgb(30, 30, 30)),
                Margin = new Thickness(4)
            };

            stack.Children.Add(MakeLabel("─── Symbols ───"));
            stack.Children.Add(MakeSymbolButton("⚡ GRID", "GRID"));
            stack.Children.Add(MakeSymbolButton("⬛ CB", "CB"));
            stack.Children.Add(MakeSymbolButton("🔄 TR", "TR"));
            stack.Children.Add(MakeSymbolButton("━━ BUS", "BUS"));
            stack.Children.Add(MakeSymbolButton("▽ FEEDER", "FEEDER"));
            stack.Children.Add(new Separator
            {
                Background =
                new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(85, 85, 85)),
                Margin = new Thickness(8)
            });
            stack.Children.Add(MakeLabel("─── Tools ───"));
            stack.Children.Add(MakeToolButton("✏ Vẽ đường nối", "#1a4a7a", OnDrawLine));
            stack.Children.Add(MakeToolButton("🗑 Xóa element", "#7a1a1a", OnDeleteElement));

            Content = stack;
        }

        private TextBlock MakeLabel(string text) => new TextBlock
        {
            Text = text,
            Foreground = System.Windows.Media.Brushes.DarkGray,
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new Thickness(0, 8, 0, 4)
        };

        private Button MakeSymbolButton(string content, string tag)
        {
            var btn = MakeButton(content, "#2D2D2D");
            btn.Tag = tag;
            btn.Click += OnPlaceSymbol;
            return btn;
        }

        private Button MakeToolButton(string content, string hexColor,
            System.Windows.RoutedEventHandler handler)
        {
            var btn = MakeButton(content, hexColor);
            btn.Click += handler;
            return btn;
        }

        private Button MakeButton(string content, string hexColor)
        {
            var color = (System.Windows.Media.Color)
                System.Windows.Media.ColorConverter.ConvertFromString(hexColor);
            return new Button
            {
                Content = content,
                Height = 50,
                FontSize = 13,
                FontWeight = FontWeights.SemiBold,
                Background = new System.Windows.Media.SolidColorBrush(color),
                Foreground = System.Windows.Media.Brushes.White,
                Margin = new Thickness(8, 4, 8, 4),
                Cursor = System.Windows.Input.Cursors.Hand
            };
        }

        private void OnPlaceSymbol(object sender, RoutedEventArgs e)
        {
            string symbolType = (sender as Button)?.Tag?.ToString();
            if (symbolType == null) return;
            Hide();
            PlaceSymbolHandler.SymbolType = symbolType;
            PlaceSymbolEvent.Raise();
            Show();
        }

        private void OnDrawLine(object sender, RoutedEventArgs e)
        {
            Hide();
            DrawLineEvent.Raise();
            Show();
        }

        private void OnDeleteElement(object sender, RoutedEventArgs e)
        {
            Hide();
            DeleteElementEvent.Raise();
            Show();
        }
    }
}
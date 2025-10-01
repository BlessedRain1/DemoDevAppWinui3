using System;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace App1.Controls
{
    public sealed partial class SudokuBoard : UserControl
    {
        public event EventHandler? Completed;

        public SudokuBoard()
        {
            InitializeComponent();
        }

        public int[,]? Cells
        {
            get => (int[,]?)GetValue(CellsProperty);
            set => SetValue(CellsProperty, value);
        }

        public static readonly DependencyProperty CellsProperty = DependencyProperty.Register(
            nameof(Cells), typeof(int[,]), typeof(SudokuBoard), new PropertyMetadata(null, OnGridChanged));

        private static void OnGridChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SudokuBoard board)
            {
                board.Render();
            }
        }

        private void Render()
        {
            RootGrid.Children.Clear();
            RootGrid.RowDefinitions.Clear();
            RootGrid.ColumnDefinitions.Clear();

            if (Cells == null) return;
            int size = Cells.GetLength(0);
            for (int i = 0; i < size; i++)
            {
                RootGrid.RowDefinitions.Add(new RowDefinition());
                RootGrid.ColumnDefinitions.Add(new ColumnDefinition());
            }

            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    var box = new TextBox
                    {
                        Text = Cells[r, c] == 0 ? string.Empty : Cells[r, c].ToString(),
                        HorizontalTextAlignment = Microsoft.UI.Xaml.TextAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Stretch,
                        HorizontalAlignment = HorizontalAlignment.Stretch,
                        Margin = new Thickness(1),
                        FontSize = size <= 9 ? 20 : 16
                    };
                    box.TextChanging += (tb, _) => OnCellChanged(tb as TextBox, r, c, size);
                    Microsoft.UI.Xaml.Controls.Grid.SetRow(box, r);
                    Microsoft.UI.Xaml.Controls.Grid.SetColumn(box, c);
                    RootGrid.Children.Add(box);
                }
            }
        }

        private void OnCellChanged(TextBox? box, int r, int c, int size)
        {
            if (box == null || Cells == null) return;
            if (string.IsNullOrEmpty(box.Text))
            {
                Cells[r, c] = 0;
                box.Background = null;
                return;
            }

            if (!int.TryParse(box.Text, out int val) || val < 1 || val > size)
            {
                box.Background = new SolidColorBrush(Windows.UI.Color.FromArgb(40, 255, 0, 0));
                return;
            }

            Cells[r, c] = val;
            bool valid = ValidateCell(r, c, size);
            box.Background = valid ? null : new SolidColorBrush(Windows.UI.Color.FromArgb(40, 255, 0, 0));

            if (valid && IsCompleted())
            {
                Completed?.Invoke(this, EventArgs.Empty);
            }
        }

        private bool ValidateCell(int r, int c, int size)
        {
            if (Cells == null) return false;
            int val = Cells[r, c];
            if (val == 0) return true;

            for (int i = 0; i < size; i++)
            {
                if (i != c && Cells[r, i] == val) return false;
                if (i != r && Cells[i, c] == val) return false;
            }

            int root = (int)Math.Sqrt(size);
            int br = (r / root) * root;
            int bc = (c / root) * root;
            for (int rr = br; rr < br + root; rr++)
            {
                for (int cc = bc; cc < bc + root; cc++)
                {
                    if ((rr != r || cc != c) && Cells[rr, cc] == val) return false;
                }
            }
            return true;
        }

        private bool IsCompleted()
        {
            if (Cells == null) return false;
            int size = Cells.GetLength(0);
            for (int r = 0; r < size; r++)
            {
                for (int c = 0; c < size; c++)
                {
                    if (Cells[r, c] == 0) return false;
                    if (!ValidateCell(r, c, size)) return false;
                }
            }
            return true;
        }
    }
}



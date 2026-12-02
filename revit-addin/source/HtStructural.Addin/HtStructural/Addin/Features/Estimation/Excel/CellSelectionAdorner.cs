using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Estimation.Excel;

public class CellSelectionAdorner : Adorner
{
	private readonly object uqajbgytv8;

	[CompilerGenerated]
	private int dLRjvcCivx = -1;

	[CompilerGenerated]
	private int iM3jBk7cVw = -1;

	[CompilerGenerated]
	private int QrujGuyVqW = -1;

	[CompilerGenerated]
	private int qjKjhuuDWx = -1;

	[CompilerGenerated]
	private bool Lq8jwVSuNX;

	private static object lTyvbqhScCwpLPMpQ1Nt;

	public int DragStartRowIndex
	{
		[CompilerGenerated]
		get
		{
			return dLRjvcCivx;
		}
		[CompilerGenerated]
		set
		{
			dLRjvcCivx = value;
		}
	}

	public int DragStartColIndex
	{
		[CompilerGenerated]
		get
		{
			return iM3jBk7cVw;
		}
		[CompilerGenerated]
		set
		{
			iM3jBk7cVw = value;
		}
	}

	public int DragEndRowIndex
	{
		[CompilerGenerated]
		get
		{
			return QrujGuyVqW;
		}
		[CompilerGenerated]
		set
		{
			QrujGuyVqW = value;
		}
	}

	public int DragEndColIndex
	{
		[CompilerGenerated]
		get
		{
			return qjKjhuuDWx;
		}
		[CompilerGenerated]
		set
		{
			qjKjhuuDWx = value;
		}
	}

	public bool IsDragging
	{
		[CompilerGenerated]
		get
		{
			return Lq8jwVSuNX;
		}
		[CompilerGenerated]
		set
		{
			Lq8jwVSuNX = value;
		}
	}

	public CellSelectionAdorner(ExcelLikeDataGrid excelLikeDataGrid_0)
		: base(excelLikeDataGrid_0)
	{
		uqajbgytv8 = excelLikeDataGrid_0;
		IsHitTestVisible = false;
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		base.OnRender(dc);
		IList<DataGridCellInfo> selectedCells = ((DataGrid)uqajbgytv8).SelectedCells;
		if (selectedCells == null || selectedCells.Count == 0)
		{
			return;
		}
		int num = int.MaxValue;
		int num2 = int.MinValue;
		int num3 = int.MaxValue;
		int num4 = int.MinValue;
		foreach (DataGridCellInfo item in selectedCells)
		{
			int num5 = ((ItemsControl)uqajbgytv8).Items.IndexOf(item.Item);
			int displayIndex = item.Column.DisplayIndex;
			if (num5 >= 0 && displayIndex >= 0)
			{
				if (num5 < num)
				{
					num = num5;
				}
				if (num5 > num2)
				{
					num2 = num5;
				}
				if (displayIndex < num3)
				{
					num3 = displayIndex;
				}
				if (displayIndex > num4)
				{
					num4 = displayIndex;
				}
			}
		}
		if (num == int.MaxValue || num3 == int.MaxValue)
		{
			return;
		}
		Rect val = xjnjJqXFQQ(num, num3);
		Rect val2 = xjnjJqXFQQ(num2, num4);
		if (val.IsEmpty || val2.IsEmpty)
		{
			return;
		}
		Rect rectangle = new Rect(val.TopLeft, val2.BottomRight);
		Pen pen = new Pen(new SolidColorBrush(Color.FromRgb(26, 115, 232)), 1.5);
		dc.DrawRectangle(null, pen, rectangle);
		Point bottomRight = rectangle.BottomRight;
		Rect rectangle2 = new Rect(bottomRight.X - 2.5, bottomRight.Y - 2.5, 5.0, 5.0);
		SolidColorBrush brush = new SolidColorBrush(Color.FromRgb(26, 115, 232));
		dc.DrawRectangle(brush, null, rectangle2);
		if (IsDragging && DragEndRowIndex >= 0 && DragEndColIndex >= 0)
		{
			Rect val3 = xjnjJqXFQQ(DragStartRowIndex, DragStartColIndex);
			Rect val4 = xjnjJqXFQQ(DragEndRowIndex, DragEndColIndex);
			if (!val3.IsEmpty && !val4.IsEmpty)
			{
				Rect rectangle3 = new Rect(val3.TopLeft, val4.BottomRight);
				Pen pen2 = new Pen(new SolidColorBrush(Color.FromRgb(26, 115, 232)), 1.2);
				pen2.DashStyle = DashStyles.Dash;
				dc.DrawRectangle(null, pen2, rectangle3);
			}
		}
	}

	private Rect xjnjJqXFQQ(int int_3, int int_4)
	{
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		if (int_3 < 0 || int_3 >= ((ItemsControl)uqajbgytv8).Items.Count)
		{
			return Rect.Empty;
		}
		if (int_4 < 0 || int_4 >= ((DataGrid)uqajbgytv8).Columns.Count)
		{
			return Rect.Empty;
		}
		DataGridRow dataGridRow = ((ItemsControl)uqajbgytv8).ItemContainerGenerator.ContainerFromIndex(int_3) as DataGridRow;
		if (dataGridRow == null)
		{
			((DataGrid)uqajbgytv8).ScrollIntoView(((ItemsControl)uqajbgytv8).Items[int_3]);
			dataGridRow = ((ItemsControl)uqajbgytv8).ItemContainerGenerator.ContainerFromIndex(int_3) as DataGridRow;
			if (dataGridRow == null)
			{
				return Rect.Empty;
			}
		}
		DataGridColumn dataGridColumn = null;
		foreach (DataGridColumn column in ((DataGrid)uqajbgytv8).Columns)
		{
			if (column.DisplayIndex == int_4)
			{
				dataGridColumn = column;
				break;
			}
		}
		if (dataGridColumn != null)
		{
			FrameworkElement cellContent = dataGridColumn.GetCellContent(dataGridRow);
			if (cellContent != null)
			{
				DataGridCell dataGridCell = null;
				DependencyObject val = (DependencyObject)(object)cellContent;
				while (val != null && !(val is DataGridCell))
				{
					val = VisualTreeHelper.GetParent(val);
				}
				if (val is DataGridCell dataGridCell2)
				{
					try
					{
						return dataGridCell2.TransformToVisual(this).TransformBounds(new Rect(0.0, 0.0, dataGridCell2.ActualWidth, dataGridCell2.ActualHeight));
					}
					catch
					{
						return Rect.Empty;
					}
				}
				return Rect.Empty;
			}
			return Rect.Empty;
		}
		return Rect.Empty;
	}

	public bool Ia1jDBInio(Point point_0)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		IList<DataGridCellInfo> selectedCells = ((DataGrid)uqajbgytv8).SelectedCells;
		if (selectedCells == null || selectedCells.Count == 0)
		{
			return false;
		}
		int num = int.MinValue;
		int num2 = int.MinValue;
		foreach (DataGridCellInfo item in selectedCells)
		{
			int num3 = ((ItemsControl)uqajbgytv8).Items.IndexOf(item.Item);
			int displayIndex = item.Column.DisplayIndex;
			if (num3 > num)
			{
				num = num3;
			}
			if (displayIndex > num2)
			{
				num2 = displayIndex;
			}
		}
		Rect val = xjnjJqXFQQ(num, num2);
		if (!val.IsEmpty)
		{
			Point bottomRight = val.BottomRight;
			double num4 = 11.0;
			Rect val2 = new Rect(bottomRight.X - 5.5, bottomRight.Y - 5.5, num4, num4);
			return val2.Contains(point_0);
		}
		return false;
	}

	internal static bool WHSHyHhSTajbo94IpStJ()
	{
		return lTyvbqhScCwpLPMpQ1Nt == null;
	}
}

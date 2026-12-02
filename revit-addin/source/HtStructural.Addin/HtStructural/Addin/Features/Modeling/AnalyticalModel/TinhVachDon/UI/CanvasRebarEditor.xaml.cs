using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public partial class CanvasRebarEditor : BaseWindow, IComponentConnector
{
	private readonly List<RectangularRegion> QL8jtMaiwn3;

	private readonly List<SectionEdge> ANdjt9Ir4Im;

	private readonly double Av1jtx8yXHf;

	private readonly CanvasViewTransform asRjtmOsRNj = new CanvasViewTransform();

	private readonly Stack<CanvasRebarLayout> hXnjtjwofwP = new Stack<CanvasRebarLayout>();

	private CanvasRebarLayout Ko1jtN997mh;

	private RectRebarZone yftjtcvLXmq;

	private List<PlacedSectionBar> ITIjtTWrKmN = new List<PlacedSectionBar>();

	private Vec2? oUGjt31PGFU;

	private Vec2? tUMjtZaoHEZ;

	private int Mo2jtPLPqin = -1;

	private bool I4ljtRVGyXs;

	private bool KtejtJRAKua;

	private bool sFjjtDncd1P = true;

	private bool SXmjtba3MG7;

	private Point tw8jtv96sSn;

	[CompilerGenerated]
	private CanvasRebarLayout q5QjtBp6x3Z;

	private bool vKnjtG8Z4Ta;

	internal static object NXcsg467atgMeerXxMkl;

	public CanvasRebarLayout Result
	{
		[CompilerGenerated]
		get
		{
			return q5QjtBp6x3Z;
		}
		[CompilerGenerated]
		private set
		{
			q5QjtBp6x3Z = value;
		}
	}

	public CanvasRebarEditor(List<RectangularRegion> list_3, CanvasRebarLayout canvasRebarLayout_2, double double_1, double double_2)
	{
		QL8jtMaiwn3 = list_3;
		ANdjt9Ir4Im = EdgeRebarLayoutGenerator.eFPNibZH82w(list_3);
		Av1jtx8yXHf = double_2;
		bool flag = canvasRebarLayout_2 != null && canvasRebarLayout_2.GeometryKey != EdgeRebarLayoutGenerator.Key(list_3);
		Ko1jtN997mh = ((canvasRebarLayout_2 != null && !flag) ? canvasRebarLayout_2.FN5NilwLvVQ() : new CanvasRebarLayout
		{
			GeometryKey = EdgeRebarLayoutGenerator.Key(list_3),
			Cover = double_1,
			RectangleMode = true
		});
		InitializeComponent();
		CoverBox.Text = F(Ko1jtN997mh.Cover);
		I4ljtRVGyXs = true;
		dQdjpSOMO0E();
		M8Tjp1eytBi();
		if (flag)
		{
			Hint.Text = "Hình học đã đổi: pick lại vùng trên tiết diện mới. Hủy để giữ dữ liệu cũ.";
		}
		TextBox[] array = new TextBox[14]
		{
			CoverBox, RegionName, Diameter, Spacing, AlongCount, AcrossCount, LeftLength, LeftDia, LeftSpacing, MidDia,
			MidSpacing, RightLength, RightDia, RightSpacing
		};
		for (int i = 0; i < array.Length; i++)
		{
			array[i].TextChanged += (object sender, TextChangedEventArgs e) =>
			{
				if (I4ljtRVGyXs)
				{
					SXmjtba3MG7 = true;
				}
			};
		}
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			Fit();
			Preview(Ko1jtN997mh);
		};
	}

	private static string F(double value)
	{
		return value.ToString("0.###", CultureInfo.CurrentCulture);
	}

	private static double XK0jp2a9fny(TextBox textBox_0)
	{
		if ((!double.TryParse(textBox_0.Text, NumberStyles.Float, CultureInfo.CurrentCulture, out var result) && !double.TryParse(textBox_0.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out result)) || double.IsNaN(result) || double.IsInfinity(result) || !(result > 0.0))
		{
			throw new InvalidOperationException("Các thông số phải là số dương hợp lệ.");
		}
		return result;
	}

	private static int Count(TextBox box)
	{
		double num = XK0jp2a9fny(box);
		if (!(num >= 2.0) || num > 2000.0 || num != Math.Truncate(num))
		{
			throw new InvalidOperationException("Số cây mỗi cạnh là số nguyên từ 2 đến 2000, gồm hai thanh góc.");
		}
		return (int)num;
	}

	private Brush FJ4jpfx5LyG(string string_0)
	{
		return (Brush)FindResource(string_0);
	}

	private Point U1ojpIC2xAc(Vec2 vec2_0)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Vec2 vec22 = asRjtmOsRNj.hYpNidZB0jf(vec2_0);
		return new Point(vec22.X, vec22.Y);
	}

	private void LZ0jpyeNZSn(Action action_1)
	{
		try
		{
			action_1();
		}
		catch (Exception ex)
		{
			StatusBox.Text = ex.Message;
		}
	}

	private void dQdjpSOMO0E()
	{
		((ItemsControl)RegionsList).ItemsSource = null;
		((ItemsControl)RegionsList).ItemsSource = Ko1jtN997mh.Rectangles;
	}

	private void Fit()
	{
		asRjtmOsRNj.Fit(ANdjt9Ir4Im, ((FrameworkElement)Drawing).ActualWidth, ((FrameworkElement)Drawing).ActualHeight);
		j7ijtsPNQ57();
	}

	private void FMRjpWlXM6D(object sender, RoutedEventArgs e)
	{
		Fit();
	}

	private void yZujp8iFQjp(object sender, SizeChangedEventArgs e)
	{
		if (I4ljtRVGyXs)
		{
			Fit();
		}
	}

	private void Anojp5Ld0JZ(object sender, SelectionChangedEventArgs e)
	{
		if (I4ljtRVGyXs)
		{
			M8Tjp1eytBi();
			SXmjtba3MG7 = true;
		}
	}

	private void prQjpuxJjjk(object sender, SelectionChangedEventArgs e)
	{
		if (I4ljtRVGyXs)
		{
			M8Tjp1eytBi();
			SXmjtba3MG7 = true;
			j7ijtsPNQ57();
		}
	}

	private void M8Tjp1eytBi()
	{
		((UIElement)RegularPanel).Visibility = ((((Selector)Mode).SelectedIndex == 2) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)ZonedPanel).Visibility = ((((Selector)Mode).SelectedIndex != 2) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)CountPanel).Visibility = ((((Selector)Mode).SelectedIndex != 0) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)SpacingPanel).Visibility = ((((Selector)Mode).SelectedIndex != 1) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)LeftPanel).Visibility = ((((Selector)Sides).SelectedIndex == 1) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)RightPanel).Visibility = ((((Selector)Sides).SelectedIndex == 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	private Vec2 Snap(Point mouse)
	{
		Vec2 p = asRjtmOsRNj.Inverse(new Vec2(mouse.X, mouse.Y));
		Vec2 vec22 = (from e in ANdjt9Ir4Im
			select e.A into v
			orderby (v - p).Length
			select v).First();
		if ((vec22 - p).Length * asRjtmOsRNj.Scale > 14.0)
		{
			SectionEdge sectionEdge = ANdjt9Ir4Im.OrderBy((SectionEdge e) => EdgeRebarLayoutGenerator.Distance(p, e)).First();
			if (EdgeRebarLayoutGenerator.Distance(p, sectionEdge) * asRjtmOsRNj.Scale > 10.0)
			{
				return new Vec2(Math.Round(p.X), Math.Round(p.Y));
			}
			return sectionEdge.A + sectionEdge.Unit * Math.Max(0.0, Math.Min(sectionEdge.Length, EdgeRebarLayoutGenerator.Dot(p - sectionEdge.A, sectionEdge.Unit)));
		}
		return vec22;
	}

	private void DuAjp7Xs2vb(object sender, MouseButtonEventArgs e)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)Drawing).Focus();
		Point position = e.GetPosition((IInputElement)Drawing);
		if (e.ChangedButton != MouseButton.Middle)
		{
			if (e.ChangedButton != MouseButton.Left)
			{
				return;
			}
			Vec2 value = Snap(position);
			if (sFjjtDncd1P)
			{
				if (oUGjt31PGFU.HasValue)
				{
					Vec2 value2 = oUGjt31PGFU.Value;
					if (Math.Abs(value2.X - value.X) < 1.0 || !(Math.Abs(value2.Y - value.Y) >= 1.0))
					{
						StatusBox.Text = "Hai góc phải tạo vùng có cả chiều rộng và chiều cao.";
						return;
					}
					yftjtcvLXmq = new RectRebarZone
					{
						MinX = Math.Min(value2.X, value.X),
						MinY = Math.Min(value2.Y, value.Y),
						MaxX = Math.Max(value2.X, value.X),
						MaxY = Math.Max(value2.Y, value.Y)
					};
					I4ljtRVGyXs = false;
					((Selector)Axis).SelectedIndex = ((yftjtcvLXmq.MaxY - yftjtcvLXmq.MinY > yftjtcvLXmq.MaxX - yftjtcvLXmq.MinX) ? 1 : 0);
					I4ljtRVGyXs = true;
					oUGjt31PGFU = null;
					tUMjtZaoHEZ = null;
					sFjjtDncd1P = false;
					SXmjtba3MG7 = true;
					Hint.Text = "Đã chọn khung. Chọn một trong ba chế độ, xem trước rồi lưu vùng.";
					Dimensions.Text = $"Khung: {yftjtcvLXmq.MaxX - yftjtcvLXmq.MinX:0.#} × {yftjtcvLXmq.MaxY - yftjtcvLXmq.MinY:0.#} mm";
					c0IjpA2VbGN(sender, e);
				}
				else
				{
					oUGjt31PGFU = value;
					tUMjtZaoHEZ = value;
					Hint.Text = "Chọn góc đối diện. Esc để hủy.";
					j7ijtsPNQ57();
				}
			}
			else
			{
				Vec2 model = asRjtmOsRNj.Inverse(new Vec2(position.X, position.Y));
				int num = Ko1jtN997mh.Rectangles.FindLastIndex((RectRebarZone r) => !(model.X < r.MinX) && model.X <= r.MaxX && model.Y >= r.MinY && model.Y <= r.MaxY);
				if (num >= 0)
				{
					((Selector)RegionsList).SelectedIndex = num;
				}
			}
		}
		else
		{
			tw8jtv96sSn = position;
			KtejtJRAKua = true;
			((UIElement)Drawing).CaptureMouse();
			e.Handled = true;
		}
	}

	private void cqBjpOnpUrf(object sender, MouseEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)Drawing);
		if (!KtejtJRAKua)
		{
			if (sFjjtDncd1P)
			{
				tUMjtZaoHEZ = Snap(position);
				j7ijtsPNQ57();
			}
		}
		else
		{
			asRjtmOsRNj.Pan(position.X - tw8jtv96sSn.X, position.Y - tw8jtv96sSn.Y);
			tw8jtv96sSn = position;
			j7ijtsPNQ57();
		}
	}

	private void GUUjpqq0Sgu(object sender, MouseButtonEventArgs e)
	{
		if (KtejtJRAKua)
		{
			KtejtJRAKua = false;
			((UIElement)Drawing).ReleaseMouseCapture();
		}
	}

	private void pxGjpgtdG9V(object sender, MouseEventArgs e)
	{
		KtejtJRAKua = false;
	}

	private void jUfjpaql5Wu(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)Drawing);
		asRjtmOsRNj.Zoom(new Vec2(position.X, position.Y), (e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		j7ijtsPNQ57();
		e.Handled = true;
	}

	private void trYjpKmlZx4(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 13)
		{
			HuZjpEQtHNT();
			e.Handled = true;
		}
	}

	private void HuZjpEQtHNT()
	{
		yftjtcvLXmq = null;
		oUGjt31PGFU = null;
		tUMjtZaoHEZ = null;
		Mo2jtPLPqin = -1;
		sFjjtDncd1P = false;
		SXmjtba3MG7 = false;
		((Selector)RegionsList).SelectedIndex = -1;
		CoverBox.Text = F(Ko1jtN997mh.Cover);
		SXmjtba3MG7 = false;
		Preview(Ko1jtN997mh);
		Hint.Text = "Bấm Pick hai góc đối diện để thêm vùng.";
	}

	private void Nv1jp4qVqlE(object sender, RoutedEventArgs e)
	{
		HuZjpEQtHNT();
		sFjjtDncd1P = true;
		Hint.Text = "Pick góc thứ nhất, sau đó góc đối diện.";
	}

	private RectRebarZone Yf6jpohwwLJ()
	{
		if (yftjtcvLXmq == null)
		{
			throw new InvalidOperationException("Pick hai góc đối diện trước.");
		}
		RectRebarZone rectRebarZone2 = yftjtcvLXmq.UcVNi63ZdaZ();
		rectRebarZone2.Name = (string.IsNullOrWhiteSpace(RegionName.Text) ? "Vùng chữ nhật" : RegionName.Text.Trim());
		rectRebarZone2.Mode = ((Selector)Mode).SelectedIndex;
		rectRebarZone2.AlongY = ((Selector)Axis).SelectedIndex == 1;
		if (rectRebarZone2.Mode == 2)
		{
			rectRebarZone2.Sides = ((Selector)Sides).SelectedIndex + 1;
			rectRebarZone2.MidDiameter = XK0jp2a9fny(MidDia);
			rectRebarZone2.MidSpacing = XK0jp2a9fny(MidSpacing);
			if ((rectRebarZone2.Sides & 1) != 0)
			{
				rectRebarZone2.LeftLength = XK0jp2a9fny(LeftLength);
				rectRebarZone2.LeftDiameter = XK0jp2a9fny(LeftDia);
				rectRebarZone2.LeftSpacing = XK0jp2a9fny(LeftSpacing);
			}
			if ((rectRebarZone2.Sides & 2) != 0)
			{
				rectRebarZone2.RightLength = XK0jp2a9fny(RightLength);
				rectRebarZone2.RightDiameter = XK0jp2a9fny(RightDia);
				rectRebarZone2.RightSpacing = XK0jp2a9fny(RightSpacing);
			}
			double value = (rectRebarZone2.AlongY ? (rectRebarZone2.MaxY - rectRebarZone2.MinY) : (rectRebarZone2.MaxX - rectRebarZone2.MinX)) - (((rectRebarZone2.Sides & 1) != 0) ? rectRebarZone2.LeftLength : 0.0) - (((rectRebarZone2.Sides & 2) == 0) ? 0.0 : rectRebarZone2.RightLength);
			MidInfo.Text = $"Mid = {value:0.#} mm. Hai vùng biên không được chiếm hết chiều dài. Khoảng hở chuyển tiếp ≥ {Av1jtx8yXHf:g} mm.";
		}
		else
		{
			rectRebarZone2.Diameter = XK0jp2a9fny(Diameter);
			if (rectRebarZone2.Mode == 0)
			{
				rectRebarZone2.AlongCount = Count(AlongCount);
				rectRebarZone2.AcrossCount = Count(AcrossCount);
			}
			else
			{
				rectRebarZone2.Spacing = XK0jp2a9fny(Spacing);
			}
		}
		return rectRebarZone2;
	}

	private CanvasRebarLayout WNwjpkAwbFd()
	{
		CanvasRebarLayout canvasRebarLayout2 = Ko1jtN997mh.FN5NilwLvVQ();
		canvasRebarLayout2.RectangleMode = true;
		canvasRebarLayout2.Cover = XK0jp2a9fny(CoverBox);
		RectRebarZone rectRebarZone2 = Yf6jpohwwLJ();
		if (Mo2jtPLPqin < 0)
		{
			canvasRebarLayout2.Rectangles.Add(rectRebarZone2);
		}
		else
		{
			canvasRebarLayout2.Rectangles[Mo2jtPLPqin] = rectRebarZone2;
		}
		return canvasRebarLayout2;
	}

	private bool Preview(CanvasRebarLayout candidate)
	{
		try
		{
			if (candidate.RectangleMode && candidate.Rectangles.Count == 0)
			{
				ITIjtTWrKmN.Clear();
				j7ijtsPNQ57();
				StatusBox.Text = "Chưa có vùng. Pick hai góc để bắt đầu.";
				return false;
			}
			ITIjtTWrKmN = EdgeRebarLayoutGenerator.Generate(QL8jtMaiwn3, candidate, Av1jtx8yXHf);
			List<string> list = EdgeRebarLayoutGenerator.Validate(QL8jtMaiwn3, candidate, ITIjtTWrKmN, Av1jtx8yXHf);
			StatusBox.Text = $"{ITIjtTWrKmN.Count} thanh; As={ITIjtTWrKmN.Sum((PlacedSectionBar b) => b.Bar.Area):0} mm². " + ((list.Count != 0) ? string.Join("\n", list) : "Lớp bảo vệ và khoảng hở đạt; chưa kết luận sức chịu lực.");
			if (ITIjtTWrKmN.Any((PlacedSectionBar b) => b.Zone == "mid"))
			{
				StatusBox.Text += $"\nA: {Enumerable.Count(ITIjtTWrKmN, (PlacedSectionBar b) => b.Zone == "A")} thanh | mid: {Enumerable.Count(ITIjtTWrKmN, (PlacedSectionBar b) => b.Zone == "mid")} thanh | B: {Enumerable.Count(ITIjtTWrKmN, (PlacedSectionBar b) => b.Zone == "B")} thanh. Mid màu xám, biên màu xanh.";
			}
			j7ijtsPNQ57();
			return list.Count == 0;
		}
		catch (Exception ex)
		{
			ITIjtTWrKmN.Clear();
			j7ijtsPNQ57();
			StatusBox.Text = ex.Message;
			return false;
		}
	}

	private void c0IjpA2VbGN(object sender, RoutedEventArgs e)
	{
		LZ0jpyeNZSn(() =>
		{
			CanvasRebarLayout canvasRebarLayout2 = WNwjpkAwbFd();
			yftjtcvLXmq = canvasRebarLayout2.Rectangles[(Mo2jtPLPqin < 0) ? (canvasRebarLayout2.Rectangles.Count - 1) : Mo2jtPLPqin].UcVNi63ZdaZ();
			SXmjtba3MG7 = true;
			Preview(canvasRebarLayout2);
		});
	}

	private void sx7jpFPx2GU(object sender, RoutedEventArgs e)
	{
		LZ0jpyeNZSn(() =>
		{
			CanvasRebarLayout canvasRebarLayout2 = WNwjpkAwbFd();
			EdgeRebarLayoutGenerator.Generate(QL8jtMaiwn3, canvasRebarLayout2, Av1jtx8yXHf);
			hXnjtjwofwP.Push(Ko1jtN997mh.FN5NilwLvVQ());
			Ko1jtN997mh = canvasRebarLayout2;
			dQdjpSOMO0E();
			HuZjpEQtHNT();
		});
	}

	private void CqQjpYeXldd(object sender, SelectionChangedEventArgs e)
	{
		if (I4ljtRVGyXs && ((Selector)RegionsList).SelectedIndex >= 0)
		{
			Mo2jtPLPqin = ((Selector)RegionsList).SelectedIndex;
			yftjtcvLXmq = Ko1jtN997mh.Rectangles[Mo2jtPLPqin].UcVNi63ZdaZ();
			RectRebarZone rectRebarZone2 = yftjtcvLXmq;
			I4ljtRVGyXs = false;
			RegionName.Text = rectRebarZone2.Name;
			((Selector)Axis).SelectedIndex = (rectRebarZone2.AlongY ? 1 : 0);
			((Selector)Mode).SelectedIndex = rectRebarZone2.Mode;
			((Selector)Sides).SelectedIndex = rectRebarZone2.Sides - 1;
			Diameter.Text = F(rectRebarZone2.Diameter);
			Spacing.Text = F(rectRebarZone2.Spacing);
			AlongCount.Text = F(rectRebarZone2.AlongCount);
			AcrossCount.Text = F(rectRebarZone2.AcrossCount);
			LeftLength.Text = F(rectRebarZone2.LeftLength);
			LeftDia.Text = F(rectRebarZone2.LeftDiameter);
			LeftSpacing.Text = F(rectRebarZone2.LeftSpacing);
			RightLength.Text = F(rectRebarZone2.RightLength);
			RightDia.Text = F(rectRebarZone2.RightDiameter);
			RightSpacing.Text = F(rectRebarZone2.RightSpacing);
			MidDia.Text = F(rectRebarZone2.MidDiameter);
			MidSpacing.Text = F(rectRebarZone2.MidSpacing);
			I4ljtRVGyXs = true;
			M8Tjp1eytBi();
			sFjjtDncd1P = false;
			oUGjt31PGFU = null;
			tUMjtZaoHEZ = null;
			SXmjtba3MG7 = false;
			Dimensions.Text = $"Khung: {rectRebarZone2.MaxX - rectRebarZone2.MinX:0.#} × {rectRebarZone2.MaxY - rectRebarZone2.MinY:0.#} mm";
			Hint.Text = "Đang sửa " + rectRebarZone2.Name + ". Xem trước rồi Lưu vùng.";
			Preview(Ko1jtN997mh);
		}
	}

	private void yitjpdbTcGb(object sender, RoutedEventArgs e)
	{
		if (Mo2jtPLPqin >= 0)
		{
			hXnjtjwofwP.Push(Ko1jtN997mh.FN5NilwLvVQ());
			Ko1jtN997mh.Rectangles.RemoveAt(Mo2jtPLPqin);
			dQdjpSOMO0E();
			HuZjpEQtHNT();
		}
	}

	private void UKajpp9Hh3G(object sender, RoutedEventArgs e)
	{
		if (Mo2jtPLPqin >= 0)
		{
			string text = RegionName.Text + " bản sao";
			Nv1jp4qVqlE(sender, e);
			RegionName.Text = text;
			Hint.Text = "Pick hai góc của bản sao; thông số bố trí được giữ.";
		}
	}

	private void Mirror(bool x)
	{
		LZ0jpyeNZSn(() =>
		{
			if (Mo2jtPLPqin < 0)
			{
				throw new InvalidOperationException("Chọn vùng đã lưu trước.");
			}
			RectRebarZone item = RectZoneBarGenerator.Mirror(Ko1jtN997mh.Rectangles[Mo2jtPLPqin], ANdjt9Ir4Im, x);
			CanvasRebarLayout canvasRebarLayout2 = Ko1jtN997mh.FN5NilwLvVQ();
			canvasRebarLayout2.Rectangles.Add(item);
			EdgeRebarLayoutGenerator.Generate(QL8jtMaiwn3, canvasRebarLayout2, Av1jtx8yXHf);
			hXnjtjwofwP.Push(Ko1jtN997mh.FN5NilwLvVQ());
			Ko1jtN997mh = canvasRebarLayout2;
			dQdjpSOMO0E();
			HuZjpEQtHNT();
		});
	}

	private void t8kjpt0rH2s(object sender, RoutedEventArgs e)
	{
		Mirror(x: true);
	}

	private void fJFjpza1aHb(object sender, RoutedEventArgs e)
	{
		Mirror(x: false);
	}

	private void fwdjtVPvLot(object sender, RoutedEventArgs e)
	{
		if (hXnjtjwofwP.Count != 0)
		{
			Ko1jtN997mh = hXnjtjwofwP.Pop();
			dQdjpSOMO0E();
			HuZjpEQtHNT();
		}
	}

	private void RyRjtnjHHmh(object sender, RoutedEventArgs e)
	{
		LZ0jpyeNZSn(() =>
		{
			if (!oUGjt31PGFU.HasValue)
			{
				CanvasRebarLayout canvasRebarLayout2 = ((yftjtcvLXmq == null || !SXmjtba3MG7) ? Ko1jtN997mh.FN5NilwLvVQ() : WNwjpkAwbFd());
				canvasRebarLayout2.Cover = XK0jp2a9fny(CoverBox);
				if (Preview(canvasRebarLayout2))
				{
					Result = canvasRebarLayout2.FN5NilwLvVQ();
					DialogResult = true;
				}
				return;
			}
			throw new InvalidOperationException("Chọn đủ hai góc hoặc nhấn Esc để hủy khung đang chọn.");
		});
	}

	private void Label(string text, Vec2 p)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Point val = U1ojpIC2xAc(p);
		TextBlock element = new TextBlock
		{
			Text = text,
			Foreground = FJ4jpfx5LyG("TextPrimaryBrush"),
			Background = FJ4jpfx5LyG("CardBgBrush"),
			FontSize = 11.0,
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element, val.X + 4.0);
		Canvas.SetTop(element, val.Y + 3.0);
		((Panel)Drawing).Children.Add(element);
	}

	private void Frame(RectRebarZone r, bool selected)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Point val = U1ojpIC2xAc(new Vec2(r.MinX, r.MaxY));
		Point val2 = U1ojpIC2xAc(new Vec2(r.MaxX, r.MinY));
		Rectangle element = new Rectangle
		{
			Width = Math.Max(0.0, val2.X - val.X),
			Height = Math.Max(0.0, val2.Y - val.Y),
			Stroke = FJ4jpfx5LyG("PrimaryBrush"),
			StrokeThickness = (selected ? 2.5 : 1.0),
			StrokeDashArray = new DoubleCollection { 4.0, 3.0 },
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element, val.X);
		Canvas.SetTop(element, val.Y);
		((Panel)Drawing).Children.Add(element);
		if (!selected)
		{
			return;
		}
		double num = (r.AlongY ? r.MinY : r.MinX);
		double num2 = (r.AlongY ? r.MaxY : r.MaxX);
		Label("A", u98jteHMXs7(num));
		Label("B", u98jteHMXs7(num2));
		if (r.Mode == 2)
		{
			double num3 = (((r.Sides & 1) == 0) ? 0.0 : r.LeftLength);
			double num4 = (((r.Sides & 2) == 0) ? 0.0 : r.RightLength);
			if (num3 > 0.0)
			{
				lyjjtlyZrZj(num + num3);
			}
			if (!(num4 <= 0.0))
			{
				lyjjtlyZrZj(num2 - num4);
			}
			Label("mid", u98jteHMXs7((num + num3 + num2 - num4) / 2.0));
		}
		void lyjjtlyZrZj(double double_1)
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			Point val3 = U1ojpIC2xAc(r.AlongY ? new Vec2(r.MinX, double_1) : new Vec2(double_1, r.MinY));
			Point val4 = U1ojpIC2xAc(r.AlongY ? new Vec2(r.MaxX, double_1) : new Vec2(double_1, r.MaxY));
			((Panel)Drawing).Children.Add(new Line
			{
				X1 = val3.X,
				Y1 = val3.Y,
				X2 = val4.X,
				Y2 = val4.Y,
				Stroke = FJ4jpfx5LyG("PrimaryBrush"),
				StrokeDashArray = new DoubleCollection { 3.0, 3.0 },
				IsHitTestVisible = false
			});
		}
		Vec2 u98jteHMXs7(double double_1)
		{
			if (!r.AlongY)
			{
				return new Vec2(double_1, r.MaxY);
			}
			return new Vec2(r.MaxX, double_1);
		}
	}

	private void j7ijtsPNQ57()
	{
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		if (!I4ljtRVGyXs)
		{
			return;
		}
		((Panel)Drawing).Children.Clear();
		foreach (RectangularRegion item in QL8jtMaiwn3)
		{
			Polygon polygon = new Polygon
			{
				Fill = FJ4jpfx5LyG("BorderBrush"),
				Opacity = 0.3,
				IsHitTestVisible = false
			};
			foreach (var item2 in item.Polygon())
			{
				polygon.Points.Add(U1ojpIC2xAc(new Vec2(item2.X, item2.Y)));
			}
			((Panel)Drawing).Children.Add(polygon);
		}
		foreach (SectionEdge item3 in ANdjt9Ir4Im)
		{
			Point val = U1ojpIC2xAc(item3.A);
			Point val2 = U1ojpIC2xAc(item3.B);
			((Panel)Drawing).Children.Add(new Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = val2.X,
				Y2 = val2.Y,
				Stroke = FJ4jpfx5LyG("TextPrimaryBrush"),
				StrokeThickness = 1.5,
				IsHitTestVisible = false
			});
		}
		foreach (RectRebarZone rectangle in Ko1jtN997mh.Rectangles)
		{
			Frame(rectangle, selected: false);
		}
		if (yftjtcvLXmq != null)
		{
			Frame(yftjtcvLXmq, selected: true);
		}
		if (oUGjt31PGFU.HasValue && tUMjtZaoHEZ.HasValue)
		{
			Frame(new RectRebarZone
			{
				MinX = Math.Min(oUGjt31PGFU.Value.X, tUMjtZaoHEZ.Value.X),
				MaxX = Math.Max(oUGjt31PGFU.Value.X, tUMjtZaoHEZ.Value.X),
				MinY = Math.Min(oUGjt31PGFU.Value.Y, tUMjtZaoHEZ.Value.Y),
				MaxY = Math.Max(oUGjt31PGFU.Value.Y, tUMjtZaoHEZ.Value.Y)
			}, selected: false);
		}
		foreach (PlacedSectionBar item4 in ITIjtTWrKmN)
		{
			SectionBar bar = item4.Bar;
			Point val3 = U1ojpIC2xAc(new Vec2(bar.X, bar.Y));
			double num = Math.Max(5.0, bar.Dia * asRjtmOsRNj.Scale);
			Ellipse element = new Ellipse
			{
				Width = num,
				Height = num,
				Fill = FJ4jpfx5LyG((item4.Group >= 0 && !(item4.Zone == "mid")) ? "PrimaryBrush" : "TextSecondaryBrush"),
				Stroke = FJ4jpfx5LyG("TextPrimaryBrush"),
				StrokeThickness = 0.5,
				ToolTip = $"{item4.Zone} — Ø{bar.Dia:g}; x={bar.X:0.#}; y={bar.Y:0.#} mm"
			};
			Canvas.SetLeft(element, val3.X - num / 2.0);
			Canvas.SetTop(element, val3.Y - num / 2.0);
			((Panel)Drawing).Children.Add(element);
		}
		if (sFjjtDncd1P && tUMjtZaoHEZ.HasValue)
		{
			Label("+", tUMjtZaoHEZ.Value);
		}
	}


	[CompilerGenerated]
	private void BRHjtHOQhsi(object sender, TextChangedEventArgs e)
	{
		if (I4ljtRVGyXs)
		{
			SXmjtba3MG7 = true;
		}
	}

	[CompilerGenerated]
	private void eK0jtUsuMIH(object sender, RoutedEventArgs e)
	{
		Fit();
		Preview(Ko1jtN997mh);
	}

	[CompilerGenerated]
	private void AFwjtLkTw3N()
	{
		CanvasRebarLayout canvasRebarLayout2 = WNwjpkAwbFd();
		yftjtcvLXmq = canvasRebarLayout2.Rectangles[(Mo2jtPLPqin < 0) ? (canvasRebarLayout2.Rectangles.Count - 1) : Mo2jtPLPqin].UcVNi63ZdaZ();
		SXmjtba3MG7 = true;
		Preview(canvasRebarLayout2);
	}

	[CompilerGenerated]
	private void n1NjtCnWVJi()
	{
		CanvasRebarLayout canvasRebarLayout2 = WNwjpkAwbFd();
		EdgeRebarLayoutGenerator.Generate(QL8jtMaiwn3, canvasRebarLayout2, Av1jtx8yXHf);
		hXnjtjwofwP.Push(Ko1jtN997mh.FN5NilwLvVQ());
		Ko1jtN997mh = canvasRebarLayout2;
		dQdjpSOMO0E();
		HuZjpEQtHNT();
	}

	[CompilerGenerated]
	private void RUVjtihckEB()
	{
		if (!oUGjt31PGFU.HasValue)
		{
			CanvasRebarLayout canvasRebarLayout2 = ((yftjtcvLXmq == null || !SXmjtba3MG7) ? Ko1jtN997mh.FN5NilwLvVQ() : WNwjpkAwbFd());
			canvasRebarLayout2.Cover = XK0jp2a9fny(CoverBox);
			if (Preview(canvasRebarLayout2))
			{
				Result = canvasRebarLayout2.FN5NilwLvVQ();
				DialogResult = true;
			}
			return;
		}
		throw new InvalidOperationException("Chọn đủ hai góc hoặc nhấn Esc để hủy khung đang chọn.");
	}

	internal static bool NXvLxu67KPpwRsElNRlJ()
	{
		return NXcsg467atgMeerXxMkl == null;
	}
}

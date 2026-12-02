using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Systems;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Drawing;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Views;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

public sealed class WarehouseFramePreviewCanvas : FrameworkElement
{
	private sealed class Us5yGiDnwPKls0oKgORa
	{
		[CompilerGenerated]
		private readonly string cH4DnQxX1IE;

		[CompilerGenerated]
		private readonly Point rL1Dn6fANJN;

		[CompilerGenerated]
		private readonly Point Q1hDnrW0smO;

		internal static object w2O1kpfXsMlggT6S3dkr;

		public string MemberId
		{
			[CompilerGenerated]
			get
			{
				return cH4DnQxX1IE;
			}
		}

		public Point Start
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return rL1Dn6fANJN;
			}
		}

		public Point End
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return Q1hDnrW0smO;
			}
		}

		public Us5yGiDnwPKls0oKgORa(string string_1, Point point_2, Point point_3)
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			cH4DnQxX1IE = string_1;
			rL1Dn6fANJN = point_2;
			Q1hDnrW0smO = point_3;
		}

		internal static bool oYJWRJfXHM8HHI9io01V()
		{
			return w2O1kpfXsMlggT6S3dkr == null;
		}
	}

	private readonly struct NhNWCTDnXcl1sAtH9cyb
	{
		[CompilerGenerated]
		private readonly double YpYDnIiELPK;

		[CompilerGenerated]
		private readonly double aNbDnyoSDBm;

		[CompilerGenerated]
		private readonly double rDjDnS2XpaG;

		internal static object wZoeTSfXLHcvtMRl8ZWp;

		public double Scale
		{
			[CompilerGenerated]
			get
			{
				return YpYDnIiELPK;
			}
		}

		public double OffsetX
		{
			[CompilerGenerated]
			get
			{
				return aNbDnyoSDBm;
			}
		}

		public double OffsetY
		{
			[CompilerGenerated]
			get
			{
				return rDjDnS2XpaG;
			}
		}

		private NhNWCTDnXcl1sAtH9cyb(double double_3, double double_4, double double_5)
		{
			YpYDnIiELPK = double_3;
			aNbDnyoSDBm = double_4;
			rDjDnS2XpaG = double_5;
		}

		public Point JMSDn0WJvAl(double double_3, double double_4)
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			return new Point(double_3 * Scale + OffsetX, (0.0 - double_4) * Scale + OffsetY);
		}

		public static NhNWCTDnXcl1sAtH9cyb IqeDn2XrOLk(double double_3, double double_4, double double_5, double double_6, Size size_0, double double_7, Vector vector_0)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			return E8iDnfouf9q(new List<Point>
			{
				new Point(double_3, double_4),
				new Point(double_5, double_6)
			}, size_0, double_7, vector_0);
		}

		public static NhNWCTDnXcl1sAtH9cyb E8iDnfouf9q(IEnumerable<Point> ienumerable_0, Size size_0, double double_3, Vector vector_0)
		{
			List<Point> source = ienumerable_0.ToList();
			double num = source.Min((Point item) => item.X);
			double num2 = source.Max((Point item) => item.X);
			double num3 = source.Min((Point item) => item.Y);
			double num4 = source.Max((Point item) => item.Y);
			double num5 = Math.Max(1.0, num2 - num);
			double num6 = Math.Max(1.0, num4 - num3);
			double num7 = Math.Min(Math.Max(1.0, size_0.Width - 90.0) / num5, Math.Max(1.0, size_0.Height - 90.0) / num6) * double_3;
			double num8 = (num + num2) * 0.5;
			double num9 = (num3 + num4) * 0.5;
			return new NhNWCTDnXcl1sAtH9cyb(num7, size_0.Width * 0.5 - num8 * num7 + vector_0.X, size_0.Height * 0.5 + num9 * num7 + vector_0.Y);
		}

		internal static bool bVPS75fXCAgpGXbvJOhL()
		{
			return wZoeTSfXLHcvtMRl8ZWp == null;
		}
	}

	public static readonly DependencyProperty AKhMObc3tve;

	public static readonly DependencyProperty iW9MOvf5tGp;

	public static readonly DependencyProperty vPgMOBesYrl;

	public static readonly DependencyProperty Tw8MOGAPvMn;

	public static readonly DependencyProperty x46MOhrsSCp;

	private readonly List<Us5yGiDnwPKls0oKgORa> MdwMOwWVKdF = new List<Us5yGiDnwPKls0oKgORa>();

	private Point v0AMOQilZm5;

	private bool IrPMO6vvkce;

	private bool t8TMOrZXx75;

	private double pKqMOXRO41d = 1.0;

	private Vector GP2MO0UgMZR;

	private double jXuMO2CQDt3 = -35.0;

	private double idqMOfnEQrC = 24.0;

	private string? b8eMOIPN2vX;

	internal static object m6HmRgQaHxJK2e35DuuH;

	public object? Snapshot
	{
		get
		{
			return ((DependencyObject)this).GetValue(AKhMObc3tve);
		}
		set
		{
			((DependencyObject)this).SetValue(AKhMObc3tve, value);
		}
	}

	public object? FrameStations
	{
		get
		{
			return ((DependencyObject)this).GetValue(iW9MOvf5tGp);
		}
		set
		{
			((DependencyObject)this).SetValue(iW9MOvf5tGp, value);
		}
	}

	public object? SpatialMembers
	{
		get
		{
			return ((DependencyObject)this).GetValue(vPgMOBesYrl);
		}
		set
		{
			((DependencyObject)this).SetValue(vPgMOBesYrl, value);
		}
	}

	public PreviewViewMode ViewMode
	{
		get
		{
			return (PreviewViewMode)((DependencyObject)this).GetValue(Tw8MOGAPvMn);
		}
		set
		{
			((DependencyObject)this).SetValue(Tw8MOGAPvMn, (object)value);
		}
	}

	public PreviewDisplayMode DisplayMode
	{
		get
		{
			return (PreviewDisplayMode)((DependencyObject)this).GetValue(x46MOhrsSCp);
		}
		set
		{
			((DependencyObject)this).SetValue(x46MOhrsSCp, (object)value);
		}
	}

	public event EventHandler<MemberSelectedEventArgs>? MemberSelected;

	public WarehouseFramePreviewCanvas()
	{
		Focusable = true;
		ClipToBounds = true;
		SnapsToDevicePixels = true;
	}

	public void T4uMOUwHmyZ()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		pKqMOXRO41d = 1.0;
		GP2MO0UgMZR = default;
		jXuMO2CQDt3 = -35.0;
		idqMOfnEQrC = 24.0;
		InvalidateVisual();
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		base.OnRender(dc);
		dc.DrawRectangle(aqoMOPlsIaj("WindowBgBrush", Color.FromRgb(18, 20, 26)), null, new Rect(RenderSize));
		MdwMOwWVKdF.Clear();
		if (!(Snapshot is FrameSnapshot frameSnapshot2) || frameSnapshot2.Members.Count == 0)
		{
			rbHMOJ17CfR(dc, "Chưa có dữ liệu khung để hiển thị.");
			return;
		}
		if (ViewMode != PreviewViewMode.Elevation2D)
		{
			xsNMOCNeAeS(dc, frameSnapshot2, tg1MOmEoMWy());
		}
		else
		{
			snYMOLIId8K(dc, frameSnapshot2);
		}
		FyvMO9GDhfj(dc, frameSnapshot2);
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		Focus();
		v0AMOQilZm5 = e.GetPosition(this);
		if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right)
		{
			IrPMO6vvkce = true;
			CaptureMouse();
			Cursor = Cursors.Hand;
			e.Handled = true;
		}
		else if (e.ChangedButton == MouseButton.Left)
		{
			Us5yGiDnwPKls0oKgORa us5yGiDnwPKls0oKgORa = ouoMOTjJwNm(v0AMOQilZm5);
			if (us5yGiDnwPKls0oKgORa != null)
			{
				b8eMOIPN2vX = us5yGiDnwPKls0oKgORa.MemberId;
				MemberSelected?.Invoke(this, new MemberSelectedEventArgs(us5yGiDnwPKls0oKgORa.MemberId));
				InvalidateVisual();
			}
			else if (ViewMode == PreviewViewMode.FrameArray3D)
			{
				t8TMOrZXx75 = true;
				CaptureMouse();
				Cursor = Cursors.SizeAll;
			}
			e.Handled = true;
		}
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		Point position = e.GetPosition(this);
		Vector val = position - v0AMOQilZm5;
		v0AMOQilZm5 = position;
		if (IrPMO6vvkce)
		{
			GP2MO0UgMZR += val;
			InvalidateVisual();
		}
		else if (t8TMOrZXx75)
		{
			jXuMO2CQDt3 += val.X * 0.45;
			idqMOfnEQrC = Math.Max(-80.0, Math.Min(80.0, idqMOfnEQrC - val.Y * 0.35));
			InvalidateVisual();
		}
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		base.OnMouseUp(e);
		if (IrPMO6vvkce || t8TMOrZXx75)
		{
			IrPMO6vvkce = false;
			t8TMOrZXx75 = false;
			ReleaseMouseCapture();
			Cursor = Cursors.Arrow;
			e.Handled = true;
		}
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		base.OnMouseWheel(e);
		double num = ((e.Delta <= 0) ? 0.8928571428571428 : 1.12);
		pKqMOXRO41d = Math.Max(0.15, Math.Min(12.0, pKqMOXRO41d * num));
		InvalidateVisual();
		e.Handled = true;
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		base.OnKeyDown(e);
		if ((int)e.Key != 49)
		{
			if ((int)e.Key == 35 || (int)e.Key == 75)
			{
				ViewMode = PreviewViewMode.Elevation2D;
				e.Handled = true;
			}
			else if ((int)e.Key == 36 || (int)e.Key == 76)
			{
				ViewMode = PreviewViewMode.FrameArray3D;
				e.Handled = true;
			}
		}
		else
		{
			T4uMOUwHmyZ();
			e.Handled = true;
		}
	}

	private void snYMOLIId8K(DrawingContext drawingContext_0, FrameSnapshot frameSnapshot_0)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		NhNWCTDnXcl1sAtH9cyb nhNWCTDnXcl1sAtH9cyb_ = NhNWCTDnXcl1sAtH9cyb.IqeDn2XrOLk(frameSnapshot_0.Bounds.MinX, frameSnapshot_0.Bounds.MinY, frameSnapshot_0.Bounds.MaxX, frameSnapshot_0.Bounds.MaxY, RenderSize, pKqMOXRO41d, GP2MO0UgMZR);
		KUxMOlSmGYt(drawingContext_0, frameSnapshot_0, nhNWCTDnXcl1sAtH9cyb_);
		foreach (FrameSnapshotMember member in frameSnapshot_0.Members)
		{
			Point val = nhNWCTDnXcl1sAtH9cyb_.JMSDn0WJvAl(member.Start.X, member.Start.Y);
			Point val2 = nhNWCTDnXcl1sAtH9cyb_.JMSDn0WJvAl(member.End.X, member.End.Y);
			UhwMOiP0mXR(drawingContext_0, member, val, val2, nhNWCTDnXcl1sAtH9cyb_.Scale);
			MdwMOwWVKdF.Add(new Us5yGiDnwPKls0oKgORa(member.MemberId.ToString(), val, val2));
		}
	}

	private void xsNMOCNeAeS(DrawingContext drawingContext_0, FrameSnapshot frameSnapshot_0, IReadOnlyList<double> ireadOnlyList_0)
	{
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047d: Unknown result type (might be due to invalid IL or missing references)
		if (ireadOnlyList_0.Count == 0)
		{
			ireadOnlyList_0 = new double[1];
		}
		double sx1Dn5MI2PN = (frameSnapshot_0.Bounds.MinX + frameSnapshot_0.Bounds.MaxX) * 0.5;
		double lHcDn1xhx7r = (frameSnapshot_0.Bounds.MinY + frameSnapshot_0.Bounds.MaxY) * 0.5;
		double I2qDnuB4fjW = (ireadOnlyList_0[0] + ireadOnlyList_0[ireadOnlyList_0.Count - 1]) * 0.5;
		Func<double, double, double, Point> func = (double x, double y, double z) =>
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			return oqCMOcZj2q6(x - sx1Dn5MI2PN, y - I2qDnuB4fjW, z - lHcDn1xhx7r);
		};
		List<Point> list = new List<Point>();
		foreach (double item in ireadOnlyList_0)
		{
			foreach (FrameSnapshotMember member in frameSnapshot_0.Members)
			{
				list.Add(func(member.Start.X, item, member.Start.Y));
				list.Add(func(member.End.X, item, member.End.Y));
			}
		}
		IReadOnlyList<SpatialMember> readOnlyList = g6tMOjtl1Ef();
		foreach (SpatialMember item2 in readOnlyList)
		{
			list.Add(func(item2.Start.X, item2.Start.Y, item2.Start.Z));
			list.Add(func(item2.End.X, item2.End.Y, item2.End.Z));
		}
		NhNWCTDnXcl1sAtH9cyb nhNWCTDnXcl1sAtH9cyb_ = NhNWCTDnXcl1sAtH9cyb.E8iDnfouf9q(list, RenderSize, pKqMOXRO41d, GP2MO0UgMZR);
		gq4MOMmSDTr(drawingContext_0, frameSnapshot_0, ireadOnlyList_0, func, nhNWCTDnXcl1sAtH9cyb_);
		for (int num = ireadOnlyList_0.Count - 1; num >= 0; num--)
		{
			double arg = ireadOnlyList_0[num];
			foreach (FrameSnapshotMember member2 in frameSnapshot_0.Members)
			{
				Point val = func(member2.Start.X, arg, member2.Start.Y);
				Point val2 = func(member2.End.X, arg, member2.End.Y);
				Point val3 = nhNWCTDnXcl1sAtH9cyb_.JMSDn0WJvAl(val.X, val.Y);
				Point val4 = nhNWCTDnXcl1sAtH9cyb_.JMSDn0WJvAl(val2.X, val2.Y);
				IJAMOe0NLtM(drawingContext_0, member2, val3, val4, nhNWCTDnXcl1sAtH9cyb_.Scale, num);
				MdwMOwWVKdF.Add(new Us5yGiDnwPKls0oKgORa(member2.MemberId.ToString(), val3, val4));
			}
		}
		foreach (SpatialMember item3 in readOnlyList)
		{
			Point val5 = func(item3.Start.X, item3.Start.Y, item3.Start.Z);
			Point val6 = func(item3.End.X, item3.End.Y, item3.End.Z);
			Point val7 = nhNWCTDnXcl1sAtH9cyb_.JMSDn0WJvAl(val5.X, val5.Y);
			Point val8 = nhNWCTDnXcl1sAtH9cyb_.JMSDn0WJvAl(val6.X, val6.Y);
			bool flag = string.Equals(b8eMOIPN2vX, item3.Id, StringComparison.Ordinal);
			double num2 = ((DisplayMode != PreviewDisplayMode.PhysicalFootprint) ? 1.6 : 3.2);
			if (flag)
			{
				num2 += 2.5;
			}
			drawingContext_0.DrawLine(new Pen((!flag) ? k2xMONoCE9y(item3.System) : Brushes.Gold, num2), val7, val8);
			MdwMOwWVKdF.Add(new Us5yGiDnwPKls0oKgORa(item3.Id, val7, val8));
		}
	}

	private void UhwMOiP0mXR(DrawingContext drawingContext_0, FrameSnapshotMember frameSnapshotMember_0, Point point_1, Point point_2, double double_3)
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		Brush brush = aVgMOxiWdvp(frameSnapshotMember_0);
		bool flag = string.Equals(b8eMOIPN2vX, frameSnapshotMember_0.MemberId.ToString(), StringComparison.Ordinal);
		if (DisplayMode != PreviewDisplayMode.PhysicalFootprint || !(frameSnapshotMember_0.StartDepthMm > 0.0) || !(frameSnapshotMember_0.EndDepthMm > 0.0))
		{
			double thickness;
			if (flag)
			{
				thickness = 4.0;
			}
			else
			{
				thickness = ((DisplayMode == PreviewDisplayMode.Centerline) ? 1.5 : 2.6);
			}
			drawingContext_0.DrawLine(new Pen((!flag) ? brush : Brushes.Gold, thickness), point_1, point_2);
		}
		else
		{
			StreamGeometry geometry = XVDMOZaPuvx(point_1, point_2, frameSnapshotMember_0.StartDepthMm * double_3, frameSnapshotMember_0.EndDepthMm * double_3);
			drawingContext_0.DrawGeometry(jI2MORmwK3m(brush, 0.24), new Pen((!flag) ? brush : Brushes.Gold, flag ? 2.6 : 1.2), geometry);
			drawingContext_0.DrawLine(new Pen(jI2MORmwK3m(brush, 0.7), 0.8), point_1, point_2);
		}
		if (flag)
		{
			drawingContext_0.DrawEllipse(Brushes.Gold, null, point_1, 4.0, 4.0);
			drawingContext_0.DrawEllipse(Brushes.Gold, null, point_2, 4.0, 4.0);
		}
	}

	private void IJAMOe0NLtM(DrawingContext drawingContext_0, FrameSnapshotMember frameSnapshotMember_0, Point point_1, Point point_2, double double_3, int int_0)
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		bool flag = string.Equals(b8eMOIPN2vX, frameSnapshotMember_0.MemberId.ToString(), StringComparison.Ordinal);
		Brush brush_ = (flag ? Brushes.Gold : aVgMOxiWdvp(frameSnapshotMember_0));
		double num = 1.25;
		if (DisplayMode != PreviewDisplayMode.PhysicalFootprint)
		{
			if (DisplayMode == PreviewDisplayMode.FabricationSegments)
			{
				num = 2.8;
			}
		}
		else
		{
			double num2 = Math.Max(frameSnapshotMember_0.StartDepthMm, frameSnapshotMember_0.EndDepthMm);
			num = Math.Max(2.0, Math.Min(14.0, num2 * double_3 * 0.2));
		}
		if (flag)
		{
			num += 2.5;
		}
		drawingContext_0.DrawLine(new Pen(jI2MORmwK3m(brush_, (int_0 == 0) ? 1.0 : 0.82), num), point_1, point_2);
	}

	private void KUxMOlSmGYt(DrawingContext drawingContext_0, FrameSnapshot frameSnapshot_0, NhNWCTDnXcl1sAtH9cyb nhNWCTDnXcl1sAtH9cyb_0)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		Point point = nhNWCTDnXcl1sAtH9cyb_0.JMSDn0WJvAl(frameSnapshot_0.Bounds.MinX - frameSnapshot_0.Bounds.Width * 0.04, 0.0);
		Point point2 = nhNWCTDnXcl1sAtH9cyb_0.JMSDn0WJvAl(frameSnapshot_0.Bounds.MaxX + frameSnapshot_0.Bounds.Width * 0.04, 0.0);
		drawingContext_0.DrawLine(new Pen(aqoMOPlsIaj("BorderBrush", Color.FromRgb(95, 103, 118)), 1.0), point, point2);
	}

	private void gq4MOMmSDTr(DrawingContext drawingContext_0, FrameSnapshot frameSnapshot_0, IReadOnlyList<double> ireadOnlyList_0, Func<double, double, double, Point> func_0, NhNWCTDnXcl1sAtH9cyb nhNWCTDnXcl1sAtH9cyb_0)
	{
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if (ireadOnlyList_0.Count >= 2)
		{
			Pen pen = new Pen(jI2MORmwK3m(aqoMOPlsIaj("TextSecondaryBrush", Color.FromRgb(130, 140, 155)), 0.35), 0.8);
			double[] array = new double[2]
			{
				frameSnapshot_0.Bounds.MinX,
				frameSnapshot_0.Bounds.MaxX
			};
			foreach (double arg in array)
			{
				Point val = func_0(arg, ireadOnlyList_0[0], 0.0);
				Point val2 = func_0(arg, ireadOnlyList_0[ireadOnlyList_0.Count - 1], 0.0);
				drawingContext_0.DrawLine(pen, nhNWCTDnXcl1sAtH9cyb_0.JMSDn0WJvAl(val.X, val.Y), nhNWCTDnXcl1sAtH9cyb_0.JMSDn0WJvAl(val2.X, val2.Y));
			}
		}
	}

	private void FyvMO9GDhfj(DrawingContext drawingContext_0, FrameSnapshot frameSnapshot_0)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		string text = ((ViewMode != PreviewViewMode.Elevation2D) ? "PHỐI CẢNH 3D" : "MẶT KHUNG 2D");
		string text2 = ((ViewMode == PreviewViewMode.Elevation2D) ? "Wheel: zoom · Chuột giữa/phải: pan · F: vừa hình" : "Kéo chuột trái vùng trống: orbit · Wheel: zoom · Chuột giữa/phải: pan · F: vừa hình");
		DrawText(drawingContext_0, text, new Point(14.0, 12.0), 12.0, aqoMOPlsIaj("PrimaryBrush", Color.FromRgb(65, 196, 214)));
		DrawText(drawingContext_0, text2, new Point(14.0, Math.Max(24.0, ActualHeight - 28.0)), 10.0, aqoMOPlsIaj("TextSecondaryBrush", Color.FromRgb(150, 158, 174)));
		DrawText(drawingContext_0, frameSnapshot_0.Members.Count + g6tMOjtl1Ef().Count + " members", new Point(Math.Max(14.0, ActualWidth - 110.0), 12.0), 10.0, aqoMOPlsIaj("TextSecondaryBrush", Color.FromRgb(150, 158, 174)));
	}

	private Brush aVgMOxiWdvp(FrameSnapshotMember frameSnapshotMember_0)
	{
		if (DisplayMode != PreviewDisplayMode.FabricationSegments)
		{
			if (frameSnapshotMember_0.Role != FrameMemberRole.Column)
			{
				return aqoMOPlsIaj("AccentBrush", Color.FromRgb(112, 168, 235));
			}
			return aqoMOPlsIaj("PrimaryBrush", Color.FromRgb(72, 190, 210));
		}
		Color[] array = new Color[4]
		{
			Color.FromRgb(64, 190, 214),
			Color.FromRgb(244, 170, 70),
			Color.FromRgb(119, 198, 123),
			Color.FromRgb(184, 132, 224)
		};
		int num = Math.Abs(frameSnapshotMember_0.Mark.Aggregate(0, (int value, char character) => value + character) + frameSnapshotMember_0.FabricationSegmentIndex) % array.Length;
		return new SolidColorBrush(array[num]);
	}

	private IReadOnlyList<double> tg1MOmEoMWy()
	{
		if (!(FrameStations is IReadOnlyList<double> result))
		{
			if (!(FrameStations is IEnumerable<double> source))
			{
				return new double[1];
			}
			return source.ToList();
		}
		return result;
	}

	private IReadOnlyList<SpatialMember> g6tMOjtl1Ef()
	{
		if (!(SpatialMembers is IReadOnlyList<SpatialMember> result))
		{
			if (!(SpatialMembers is IEnumerable<SpatialMember> source))
			{
				return Array.Empty<SpatialMember>();
			}
			return source.ToList();
		}
		return result;
	}

	private Brush k2xMONoCE9y(WarehouseSystemKind warehouseSystemKind_0)
	{
		return warehouseSystemKind_0 switch
		{
			WarehouseSystemKind.Skylight => (Brush)new SolidColorBrush(Color.FromRgb(236, 214, 92)), 
			WarehouseSystemKind.Crane => new SolidColorBrush(Color.FromRgb(244, 170, 70)), 
			WarehouseSystemKind.Mezzanine => new SolidColorBrush(Color.FromRgb(174, 132, 224)), 
			WarehouseSystemKind.Bracing => new SolidColorBrush(Color.FromRgb(102, 210, 126)), 
			WarehouseSystemKind.Girt => new SolidColorBrush(Color.FromRgb(95, 190, 210)), 
			WarehouseSystemKind.SagRod => new SolidColorBrush(Color.FromRgb(220, 112, 112)), 
			_ => new SolidColorBrush(Color.FromRgb(132, 174, 232)), 
		};
	}

	private Point oqCMOcZj2q6(double double_3, double double_4, double double_5)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		double num = jXuMO2CQDt3 * Math.PI / 180.0;
		double num2 = idqMOfnEQrC * Math.PI / 180.0;
		double num3 = Math.Cos(num) * double_3 - Math.Sin(num) * double_4;
		double num4 = Math.Sin(num) * double_3 + Math.Cos(num) * double_4;
		double num5 = Math.Sin(num2) * num4 + Math.Cos(num2) * double_5;
		return new Point(num3, num5);
	}

	private Us5yGiDnwPKls0oKgORa? ouoMOTjJwNm(Point point_1)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Us5yGiDnwPKls0oKgORa result = null;
		double num = 9.0;
		foreach (Us5yGiDnwPKls0oKgORa item in MdwMOwWVKdF)
		{
			double num2 = u5vMO3UpEpe(point_1, item.Start, item.End);
			if (num2 < num)
			{
				result = item;
				num = num2;
			}
		}
		return result;
	}

	private static double u5vMO3UpEpe(Point point_1, Point point_2, Point point_3)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		Vector val = point_3 - point_2;
		double num = val.X * val.X + val.Y * val.Y;
		Vector val4;
		if (num > 0.0001)
		{
			Vector val2 = point_1 - point_2;
			double num2 = Math.Max(0.0, Math.Min(1.0, Vector.Multiply(val2, val) / num));
			Point val3 = point_2 + val * num2;
			val4 = point_1 - val3;
			return val4.Length;
		}
		val4 = point_1 - point_2;
		return val4.Length;
	}

	private static StreamGeometry XVDMOZaPuvx(Point point_1, Point point_2, double double_3, double double_4)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		Vector val = point_2 - point_1;
		if (val.Length > 0.001)
		{
			val.Normalize();
			Vector val2 = new Vector(0.0 - val.Y, val.X);
			Vector val3 = val2 * Math.Max(1.0, double_3 * 0.5);
			Vector val4 = val2 * Math.Max(1.0, double_4 * 0.5);
			StreamGeometry streamGeometry = new StreamGeometry();
			using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
			{
				streamGeometryContext.BeginFigure(point_1 + val3, isFilled: true, isClosed: true);
				streamGeometryContext.LineTo(point_2 + val4, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point_2 - val4, isStroked: true, isSmoothJoin: false);
				streamGeometryContext.LineTo(point_1 - val3, isStroked: true, isSmoothJoin: false);
			}
			((Freezable)streamGeometry).Freeze();
			return streamGeometry;
		}
		return new StreamGeometry();
	}

	private Brush aqoMOPlsIaj(string string_1, Color color_0)
	{
		return (TryFindResource(string_1) as Brush) ?? new SolidColorBrush(color_0);
	}

	private static Brush jI2MORmwK3m(Brush brush_0, double double_3)
	{
		Brush brush = brush_0.Clone();
		brush.Opacity = double_3;
		((Freezable)brush).Freeze();
		return brush;
	}

	private void rbHMOJ17CfR(DrawingContext drawingContext_0, string string_1)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		DrawText(drawingContext_0, string_1, new Point(20.0, 20.0), 12.0, aqoMOPlsIaj("TextSecondaryBrush", Color.FromRgb(150, 158, 174)));
	}

	private static void DrawText(DrawingContext dc, string text, Point origin, double size, Brush brush)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		FormattedText formattedText = new FormattedText(text, CultureInfo.GetCultureInfo("vi-VN"), FlowDirection.LeftToRight, new Typeface("Segoe UI"), size, brush, 1.0);
		dc.DrawText(formattedText, origin);
	}

	private static void LDjMOD294Lr(WarehouseFramePreviewCanvas warehouseFramePreviewCanvas_0, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs_0)
	{
		warehouseFramePreviewCanvas_0.T4uMOUwHmyZ();
	}

	static WarehouseFramePreviewCanvas()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		AKhMObc3tve = DependencyProperty.Register("Snapshot", typeof(object), typeof(WarehouseFramePreviewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, (PropertyChangedCallback)((d, e) => LDjMOD294Lr((WarehouseFramePreviewCanvas)d, e))));
		iW9MOvf5tGp = DependencyProperty.Register("FrameStations", typeof(object), typeof(WarehouseFramePreviewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, (PropertyChangedCallback)((d, e) => LDjMOD294Lr((WarehouseFramePreviewCanvas)d, e))));
		vPgMOBesYrl = DependencyProperty.Register("SpatialMembers", typeof(object), typeof(WarehouseFramePreviewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, (PropertyChangedCallback)((d, e) => LDjMOD294Lr((WarehouseFramePreviewCanvas)d, e))));
		Tw8MOGAPvMn = DependencyProperty.Register("ViewMode", typeof(PreviewViewMode), typeof(WarehouseFramePreviewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata(PreviewViewMode.Elevation2D, FrameworkPropertyMetadataOptions.AffectsRender, (PropertyChangedCallback)((d, e) => LDjMOD294Lr((WarehouseFramePreviewCanvas)d, e))));
		x46MOhrsSCp = DependencyProperty.Register("DisplayMode", typeof(PreviewDisplayMode), typeof(WarehouseFramePreviewCanvas), (PropertyMetadata)(object)new FrameworkPropertyMetadata((object)PreviewDisplayMode.PhysicalFootprint, FrameworkPropertyMetadataOptions.AffectsRender));
	}

	internal static bool X7sCurQaUJaxgMrhVyr7()
	{
		return m6HmRgQaHxJK2e35DuuH == null;
	}
}

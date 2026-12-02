using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Beam.DamGayKhuc2D.Models;

public class PolylineBeamCanvas : FrameworkElement
{
	private enum CanvasDragMode
	{
		None,
		PanSheet,
		DragSectionCut,
		DragMcdTag,
		DragViewBlock
	}

	private PolylineBeamDrawingPage NsWe3icOu5g;

	private double tW9e3ejN2t7 = 0.08;

	private double NSse3lxp6jQ = 20.0;

	private double Bgje3MJXsnj = 400.0;

	private CanvasDragMode j5oe39saqUU;

	private Point Pmce3xgk3s9;

	private double IGce3m4lFbG;

	private double Dwge3jEOgj4;

	private Point J2Ye3Ng2im3;

	private int JPie3csGy4e = -1;

	private DamGayKhuc2DVec2 vTJe3TExkMd;

	private DamGayKhuc2DVec2 XISe33sMoFS;

	private int mpUe3ZqXkV9 = -1;

	private DamGayKhuc2DVec2 iVie3PJlObX;

	private string TXwe3RwxOe5 = string.Empty;

	private int FAOe3JLff5D = -1;

	private double cBJe3DB9RHa;

	private double sGDe3bjrJOa;

	private System.Windows.Rect? DwGe3vyCkjY;

	private object ssZe3BmaOKv;

	private double cswe3G8Fyeb = -1.0;

	private PolylineBeamDrawingPage ytme3hlP2Mu;

	private double bmMe3wTmG7S = 1.0;

	private static readonly Typeface YcFe3Q8orRA;

	private static readonly Brush CanvasBgBrush;

	private static readonly Brush p7Ie36QIW5e;

	private static readonly Pen JE4e3rIfcJd;

	private static readonly Pen Xybe3XG1duZ;

	private static readonly Pen ytLe3097kk3;

	private static readonly Pen Ruue32d2D37;

	private static readonly Pen gnTe3fRlyVv;

	private static readonly Pen pxAe3IFgREa;

	private static readonly Pen XoDe3yPRdKd;

	private static readonly Pen DMge3SZiiWm;

	private static readonly Pen Tlje3WSsEs9;

	private static readonly Pen PcKe387OxqI;

	private static readonly Pen NNTe350Wl66;

	private static readonly Pen qqve3uY7a3B;

	private static readonly Pen OJle31pZyin;

	private static readonly Brush MYke37TGWGF;

	private static readonly Brush AAQe3OegL24;

	private static readonly Brush KRSe3qklc7f;

	private static readonly Brush kcCe3gUUHuQ;

	private static readonly Brush dG3e3aHm2BG;

	internal static object OZslTLQxqO5MhcdLA6HQ;

	private static Pen bPTeT4O8dEu(Color color_0, double double_9, double[] double_10 = null)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		Pen pen = new Pen(solidColorBrush, double_9)
		{
			StartLineCap = PenLineCap.Round,
			EndLineCap = PenLineCap.Round,
			LineJoin = PenLineJoin.Round
		};
		if (double_10 != null)
		{
			pen.DashStyle = new DashStyle(double_10, 0.0);
		}
		((Freezable)pen).Freeze();
		return pen;
	}

	private static Brush NfOeToYoaJa(Color color_0)
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(color_0);
		((Freezable)solidColorBrush).Freeze();
		return solidColorBrush;
	}

	public PolylineBeamCanvas()
	{
		ClipToBounds = true;
		Focusable = true;
		FocusVisualStyle = null;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			try
			{
				bmMe3wTmG7S = VisualTreeHelper.GetDpi(this).PixelsPerDip;
			}
			catch
			{
				bmMe3wTmG7S = 1.0;
			}
		};
		SizeChanged += (object sender, SizeChangedEventArgs e) =>
		{
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (NsWe3icOu5g != null)
			{
				Size previousSize = e.PreviousSize;
				if (!(previousSize.Width < 10.0))
				{
					previousSize = e.PreviousSize;
					if (!(previousSize.Height < 10.0))
					{
						goto IL_0046;
					}
				}
				Kc3eTA84phl();
			}
			goto IL_0046;
			IL_0046:
			InvalidateVisual();
		};
	}

	public void jO9eTk5867n(PolylineBeamDrawingPage polylineBeamDrawingPage_2, bool bool_0)
	{
		bool flag = NsWe3icOu5g == null;
		NsWe3icOu5g = polylineBeamDrawingPage_2;
		ssZe3BmaOKv = null;
		ytme3hlP2Mu = null;
		if (bool_0 | flag)
		{
			Kc3eTA84phl();
		}
		InvalidateVisual();
	}

	public void Kc3eTA84phl()
	{
		if (NsWe3icOu5g == null || !(ActualWidth >= 20.0) || !(ActualHeight >= 20.0))
		{
			return;
		}
		double num = Math.Max(1.0, NsWe3icOu5g.FrameScale);
		double num2 = NsWe3icOu5g.OuterWidthMm * num;
		double num3 = NsWe3icOu5g.OuterHeightMm * num;
		if (!(num2 <= 1.0) && !(num3 <= 1.0))
		{
			double num4 = Math.Min((ActualWidth - 36.0) / num2, (ActualHeight - 36.0) / num3);
			if (num4 <= 1E-06)
			{
				num4 = 0.05;
			}
			tW9e3ejN2t7 = num4;
			NSse3lxp6jQ = 0.5 * (ActualWidth - num2 * tW9e3ejN2t7);
			Bgje3MJXsnj = 0.5 * (ActualHeight + num3 * tW9e3ejN2t7);
			InvalidateVisual();
		}
	}

	private Point kBweTF5pTDe(double double_9, double double_10)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return new Point(double_9 * tW9e3ejN2t7, (0.0 - double_10) * tW9e3ejN2t7);
	}

	private Point S(double x, double y)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		return new Point(x * tW9e3ejN2t7 + NSse3lxp6jQ, (0.0 - y) * tW9e3ejN2t7 + Bgje3MJXsnj);
	}

	private Point W(Point screen)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		return new Point((screen.X - NSse3lxp6jQ) / tW9e3ejN2t7, (0.0 - (screen.Y - Bgje3MJXsnj)) / tW9e3ejN2t7);
	}

	protected override void OnMouseWheel(MouseWheelEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseWheel(e);
		if (NsWe3icOu5g != null)
		{
			Point position = e.GetPosition(this);
			Point val = W(position);
			double num = ((e.Delta <= 0) ? 0.8474576271186441 : 1.18);
			tW9e3ejN2t7 = Math.Max(0.002, Math.Min(20.0, tW9e3ejN2t7 * num));
			NSse3lxp6jQ = position.X - val.X * tW9e3ejN2t7;
			Bgje3MJXsnj = position.Y + val.Y * tW9e3ejN2t7;
			InvalidateVisual();
			e.Handled = true;
		}
	}

	protected override void OnMouseDown(MouseButtonEventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseDown(e);
		Focus();
		if (NsWe3icOu5g == null)
		{
			return;
		}
		Point position = e.GetPosition(this);
		Point val = W(position);
		if (e.ClickCount != 2)
		{
			if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right)
			{
				CpUeTYveXDc(position);
				e.Handled = true;
			}
			else
			{
				if (e.ChangedButton != MouseButton.Left)
				{
					return;
				}
				PolylineBeamModel polylineBeamModel = (DataContext as PolylineBeam2DViewModel)?.SelectedGroup;
				if (polylineBeamModel != null)
				{
					PolylineBeamCutHitInfo polylineBeamCutHitInfo = gmGeTp8dVOp(val);
					if (polylineBeamCutHitInfo != null)
					{
						j5oe39saqUU = CanvasDragMode.DragSectionCut;
						JPie3csGy4e = polylineBeamCutHitInfo.CutIndex;
						vTJe3TExkMd = polylineBeamCutHitInfo.SegStartScene;
						XISe33sMoFS = polylineBeamCutHitInfo.SegEndScene;
						CaptureMouse();
						Cursor = Cursors.SizeWE;
						e.Handled = true;
						return;
					}
					PolylineBeamBarTagHitInfo polylineBeamBarTagHitInfo2 = rUbeTtwMyf8(val);
					if (polylineBeamBarTagHitInfo2 != null)
					{
						j5oe39saqUU = CanvasDragMode.DragMcdTag;
						mpUe3ZqXkV9 = polylineBeamBarTagHitInfo2.BarMark;
						J2Ye3Ng2im3 = val;
						if (!polylineBeamModel.McdTagOffsetsScene.TryGetValue(mpUe3ZqXkV9, out iVie3PJlObX))
						{
							iVie3PJlObX = new DamGayKhuc2DVec2(0.0, 0.0);
						}
						CaptureMouse();
						Cursor = Cursors.Hand;
						e.Handled = true;
						return;
					}
					PolylineBeamBlockHitInfo polylineBeamBlockHitInfo = B5peTz7xhl3(val);
					if (polylineBeamBlockHitInfo != null)
					{
						j5oe39saqUU = CanvasDragMode.DragViewBlock;
						TXwe3RwxOe5 = polylineBeamBlockHitInfo.Kind;
						FAOe3JLff5D = polylineBeamBlockHitInfo.CutIndex;
						J2Ye3Ng2im3 = val;
						if (!(TXwe3RwxOe5 == "MCD"))
						{
							if (!(TXwe3RwxOe5 == "MCN") || FAOe3JLff5D < 0 || FAOe3JLff5D >= polylineBeamModel.SectionCuts.Count)
							{
								if (TXwe3RwxOe5 == "BOM")
								{
									cBJe3DB9RHa = polylineBeamModel.ScheduleOffsetXScene;
									sGDe3bjrJOa = polylineBeamModel.ScheduleOffsetYScene;
								}
							}
							else
							{
								cBJe3DB9RHa = polylineBeamModel.SectionCuts[FAOe3JLff5D].OffsetXScene;
								sGDe3bjrJOa = polylineBeamModel.SectionCuts[FAOe3JLff5D].OffsetYScene;
							}
						}
						else
						{
							cBJe3DB9RHa = polylineBeamModel.McdOffsetXScene;
							sGDe3bjrJOa = polylineBeamModel.McdOffsetYScene;
						}
						CaptureMouse();
						Cursor = Cursors.SizeAll;
						e.Handled = true;
						return;
					}
				}
				CpUeTYveXDc(position);
				e.Handled = true;
			}
		}
		else
		{
			Kc3eTA84phl();
			e.Handled = true;
		}
	}

	private void CpUeTYveXDc(Point point_2)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		j5oe39saqUU = CanvasDragMode.PanSheet;
		Pmce3xgk3s9 = point_2;
		IGce3m4lFbG = NSse3lxp6jQ;
		Dwge3jEOgj4 = Bgje3MJXsnj;
		CaptureMouse();
		Cursor = Cursors.ScrollAll;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		base.OnMouseMove(e);
		if (NsWe3icOu5g == null)
		{
			return;
		}
		Point position = e.GetPosition(this);
		Point point_ = W(position);
		if (j5oe39saqUU != CanvasDragMode.PanSheet)
		{
			PolylineBeam2DViewModel polylineBeam2DViewModel2 = DataContext as PolylineBeam2DViewModel;
			PolylineBeamModel polylineBeamModel = polylineBeam2DViewModel2?.SelectedGroup;
			if (j5oe39saqUU != CanvasDragMode.DragSectionCut || polylineBeamModel == null)
			{
				if (j5oe39saqUU != CanvasDragMode.DragMcdTag || polylineBeamModel == null || mpUe3ZqXkV9 <= 0)
				{
					if (j5oe39saqUU != CanvasDragMode.DragViewBlock || polylineBeamModel == null)
					{
						G1IeTdQXofg(point_);
						return;
					}
					double num = point_.X - J2Ye3Ng2im3.X;
					double num2 = point_.Y - J2Ye3Ng2im3.Y;
					if (TXwe3RwxOe5 == "MCD")
					{
						polylineBeamModel.McdOffsetXScene = cBJe3DB9RHa + num;
						polylineBeamModel.McdOffsetYScene = sGDe3bjrJOa + num2;
					}
					else if (!(TXwe3RwxOe5 == "MCN") || FAOe3JLff5D < 0 || FAOe3JLff5D >= polylineBeamModel.SectionCuts.Count)
					{
						if (TXwe3RwxOe5 == "BOM")
						{
							polylineBeamModel.ScheduleOffsetXScene = cBJe3DB9RHa + num;
							polylineBeamModel.ScheduleOffsetYScene = sGDe3bjrJOa + num2;
						}
					}
					else
					{
						polylineBeamModel.SectionCuts[FAOe3JLff5D].OffsetXScene = cBJe3DB9RHa + num;
						polylineBeamModel.SectionCuts[FAOe3JLff5D].OffsetYScene = sGDe3bjrJOa + num2;
					}
					polylineBeam2DViewModel2.XqRe3FUTcFE(bool_2: false);
				}
				else
				{
					double num3 = point_.X - J2Ye3Ng2im3.X;
					double num4 = point_.Y - J2Ye3Ng2im3.Y;
					polylineBeamModel.McdTagOffsetsScene[mpUe3ZqXkV9] = new DamGayKhuc2DVec2(iVie3PJlObX.X + num3, iVie3PJlObX.Y + num4);
					polylineBeam2DViewModel2.XqRe3FUTcFE(bool_2: false);
				}
			}
			else
			{
				if (JPie3csGy4e < 0 || JPie3csGy4e >= polylineBeamModel.SectionCuts.Count)
				{
					return;
				}
				double num5 = XISe33sMoFS.X - vTJe3TExkMd.X;
				double num6 = XISe33sMoFS.Y - vTJe3TExkMd.Y;
				double num7 = num5 * num5 + num6 * num6;
				if (!(num7 <= 0.001))
				{
					double num8 = ((point_.X - vTJe3TExkMd.X) * num5 + (point_.Y - vTJe3TExkMd.Y) * num6) / num7;
					num8 = Math.Max(0.08, Math.Min(0.92, Math.Round(num8 * 100.0) / 100.0));
					if (Math.Abs(polylineBeamModel.SectionCuts[JPie3csGy4e].RatioAlongSegment - num8) > 0.005)
					{
						polylineBeamModel.SectionCuts[JPie3csGy4e].RatioAlongSegment = num8;
						polylineBeam2DViewModel2.XqRe3FUTcFE(bool_2: false);
					}
				}
			}
		}
		else
		{
			NSse3lxp6jQ = IGce3m4lFbG + (position.X - Pmce3xgk3s9.X);
			Bgje3MJXsnj = Dwge3jEOgj4 + (position.Y - Pmce3xgk3s9.Y);
			InvalidateVisual();
		}
	}

	protected override void OnMouseUp(MouseButtonEventArgs e)
	{
		base.OnMouseUp(e);
		if (j5oe39saqUU != CanvasDragMode.None)
		{
			j5oe39saqUU = CanvasDragMode.None;
			ReleaseMouseCapture();
			Cursor = Cursors.Arrow;
			InvalidateVisual();
		}
	}

	private void G1IeTdQXofg(Point point_2)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		System.Windows.Rect? val = null;
		PolylineBeamCutHitInfo polylineBeamCutHitInfo = gmGeTp8dVOp(point_2);
		if (polylineBeamCutHitInfo != null)
		{
			Cursor = Cursors.SizeWE;
			val = polylineBeamCutHitInfo.HitBoundsScene;
		}
		else
		{
			PolylineBeamBarTagHitInfo polylineBeamBarTagHitInfo2 = rUbeTtwMyf8(point_2);
			if (polylineBeamBarTagHitInfo2 != null)
			{
				Cursor = Cursors.Hand;
				val = polylineBeamBarTagHitInfo2.HitBoundsScene;
			}
			else
			{
				PolylineBeamBlockHitInfo polylineBeamBlockHitInfo = B5peTz7xhl3(point_2);
				if (polylineBeamBlockHitInfo == null)
				{
					Cursor = Cursors.Arrow;
				}
				else
				{
					Cursor = Cursors.SizeAll;
					val = polylineBeamBlockHitInfo.BoundsScene;
				}
			}
		}
		System.Windows.Rect? dwGe3vyCkjY = DwGe3vyCkjY;
		System.Windows.Rect? val2 = val;
		if (dwGe3vyCkjY.HasValue != val2.HasValue || (dwGe3vyCkjY.HasValue && dwGe3vyCkjY.GetValueOrDefault() != val2.GetValueOrDefault()))
		{
			DwGe3vyCkjY = val;
			InvalidateVisual();
		}
	}

	private PolylineBeamCutHitInfo gmGeTp8dVOp(Point point_2)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (NsWe3icOu5g?.SectionCutHandles != null)
		{
			double num = Math.Max(1.0, NsWe3icOu5g.FrameScale);
			double num2 = 2.8 * num;
			foreach (PolylineBeamCutHitInfo sectionCutHandle in NsWe3icOu5g.SectionCutHandles)
			{
				if (O2Re3VlrrSm(point_2, sectionCutHandle.CutBotScene, sectionCutHandle.CutTopScene) > num2)
				{
					Rect hitBoundsScene = sectionCutHandle.HitBoundsScene;
					if (!hitBoundsScene.Contains(point_2))
					{
						continue;
					}
				}
				return sectionCutHandle;
			}
			return null;
		}
		return null;
	}

	private PolylineBeamBarTagHitInfo rUbeTtwMyf8(Point point_2)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (NsWe3icOu5g?.McdTagHandles == null)
		{
			return null;
		}
		foreach (PolylineBeamBarTagHitInfo mcdTagHandle in NsWe3icOu5g.McdTagHandles)
		{
			Rect hitBoundsScene = mcdTagHandle.HitBoundsScene;
			if (hitBoundsScene.Contains(point_2))
			{
				return mcdTagHandle;
			}
		}
		return null;
	}

	private PolylineBeamBlockHitInfo B5peTz7xhl3(Point point_2)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		if (NsWe3icOu5g?.ViewBlockHandles != null)
		{
			foreach (PolylineBeamBlockHitInfo viewBlockHandle in NsWe3icOu5g.ViewBlockHandles)
			{
				Rect boundsScene = viewBlockHandle.BoundsScene;
				if (boundsScene.Contains(point_2))
				{
					return viewBlockHandle;
				}
			}
			return null;
		}
		return null;
	}

	private static double O2Re3VlrrSm(Point point_2, DamGayKhuc2DVec2 damGayKhuc2DVec2_3, DamGayKhuc2DVec2 damGayKhuc2DVec2_4)
	{
		double num = damGayKhuc2DVec2_4.X - damGayKhuc2DVec2_3.X;
		double num2 = damGayKhuc2DVec2_4.Y - damGayKhuc2DVec2_3.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-06)
		{
			double num4 = Math.Max(0.0, Math.Min(1.0, ((point_2.X - damGayKhuc2DVec2_3.X) * num + (point_2.Y - damGayKhuc2DVec2_3.Y) * num2) / num3));
			double num5 = damGayKhuc2DVec2_3.X + num4 * num;
			double num6 = damGayKhuc2DVec2_3.Y + num4 * num2;
			return Math.Sqrt((point_2.X - num5) * (point_2.X - num5) + (point_2.Y - num6) * (point_2.Y - num6));
		}
		return Math.Sqrt((point_2.X - damGayKhuc2DVec2_3.X) * (point_2.X - damGayKhuc2DVec2_3.X) + (point_2.Y - damGayKhuc2DVec2_3.Y) * (point_2.Y - damGayKhuc2DVec2_3.Y));
	}

	private static Pen FXJe3nEY4ym(string string_1, string string_2, bool bool_0)
	{
		string text = (string_1 ?? string.Empty).ToLowerInvariant();
		if (!text.Contains("thep chu"))
		{
			if (text.Contains("thep dai"))
			{
				return DMge3SZiiWm;
			}
			if (!text.Contains("dim"))
			{
				if (text.Contains("grid"))
				{
					if (bool_0)
					{
						return pxAe3IFgREa;
					}
					return gnTe3fRlyVv;
				}
				if (text.Contains("name"))
				{
					return qqve3uY7a3B;
				}
				if (text.Contains("khuat") || string.Equals(string_2, "DASHED", StringComparison.OrdinalIgnoreCase))
				{
					return ytLe3097kk3;
				}
				if (text.Contains("manh"))
				{
					return Ruue32d2D37;
				}
				if (!text.Contains("link"))
				{
					if (text.Contains("khung"))
					{
						return JE4e3rIfcJd;
					}
					return Xybe3XG1duZ;
				}
				return NNTe350Wl66;
			}
			return Tlje3WSsEs9;
		}
		return XoDe3yPRdKd;
	}

	protected override void OnRender(DrawingContext dc)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		dc.DrawRectangle(CanvasBgBrush, null, new Rect(0.0, 0.0, ActualWidth, ActualHeight));
		if (NsWe3icOu5g != null && NsWe3icOu5g.Scene != null)
		{
			if (ssZe3BmaOKv == null || ytme3hlP2Mu != NsWe3icOu5g || Math.Abs(cswe3G8Fyeb - tW9e3ejN2t7) > 1E-09)
			{
				ssZe3BmaOKv = LCye3sECp0O();
				ytme3hlP2Mu = NsWe3icOu5g;
				cswe3G8Fyeb = tW9e3ejN2t7;
			}
			if (ssZe3BmaOKv != null)
			{
				dc.PushTransform(new TranslateTransform(NSse3lxp6jQ, Bgje3MJXsnj));
				dc.DrawDrawing((Drawing)ssZe3BmaOKv);
				dc.Pop();
			}
			if (DwGe3vyCkjY.HasValue)
			{
				Rect value = DwGe3vyCkjY.Value;
				Point val = S(value.Left, value.Bottom);
				Point val2 = S(value.Right, value.Top);
				dc.DrawRectangle(null, OJle31pZyin, new Rect(val, val2));
			}
		}
	}

	private DrawingGroup LCye3sECp0O()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		DrawingGroup drawingGroup = new DrawingGroup();
		using (DrawingContext drawingContext = drawingGroup.Open())
		{
			try
			{
				double num = Math.Max(1.0, NsWe3icOu5g.FrameScale);
				double double_ = NsWe3icOu5g.OuterWidthMm * num;
				double double_2 = NsWe3icOu5g.OuterHeightMm * num;
				drawingContext.DrawRectangle(p7Ie36QIW5e, JE4e3rIfcJd, new Rect(kBweTF5pTDe(0.0, double_2), kBweTF5pTDe(double_, 0.0)));
				foreach (Tuple<double, double, double, double> item in NsWe3icOu5g.TitleBlockPreviewLinesScene)
				{
					drawingContext.DrawLine(JE4e3rIfcJd, kBweTF5pTDe(item.Item1, item.Item2), kBweTF5pTDe(item.Item3, item.Item4));
				}
				DrawingScene scene = NsWe3icOu5g.Scene;
				foreach (SceneLine line in scene.Lines)
				{
					drawingContext.DrawLine(FXJe3nEY4ym(line.Layer, line.fswsmQdDQEI, line.Symbol), kBweTF5pTDe(line.X1, line.Y1), kBweTF5pTDe(line.X2, line.Y2));
				}
				foreach (ScenePolyline poly in scene.Polys)
				{
					if (poly.gl8sm2foyLO == null || poly.gl8sm2foyLO.Count < 2)
					{
						continue;
					}
					Pen pen = FXJe3nEY4ym(poly.Layer, poly.JSxsmINC5fp, poly.Symbol);
					Brush brush = ((poly.kjdsmf7ri0R && poly.Symbol && (poly.Layer ?? "").IndexOf("Name", StringComparison.OrdinalIgnoreCase) >= 0) ? KRSe3qklc7f : null);
					StreamGeometry streamGeometry = new StreamGeometry();
					using (StreamGeometryContext streamGeometryContext = streamGeometry.Open())
					{
						Point val = poly.gl8sm2foyLO[0];
						double x = val.X;
						val = poly.gl8sm2foyLO[0];
						streamGeometryContext.BeginFigure(kBweTF5pTDe(x, val.Y), brush != null, poly.kjdsmf7ri0R);
						for (int i = 1; i < poly.gl8sm2foyLO.Count; i++)
						{
							val = poly.gl8sm2foyLO[i];
							double x2 = val.X;
							val = poly.gl8sm2foyLO[i];
							streamGeometryContext.LineTo(kBweTF5pTDe(x2, val.Y), isStroked: true, isSmoothJoin: false);
						}
					}
					((Freezable)streamGeometry).Freeze();
					drawingContext.DrawGeometry(brush, pen, streamGeometry);
				}
				foreach (SceneCircle circle in scene.Circles)
				{
					double num2 = Math.Max(1.8, circle.R * tW9e3ejN2t7);
					if (!string.IsNullOrEmpty(circle.Fill))
					{
						drawingContext.DrawEllipse(MYke37TGWGF, null, kBweTF5pTDe(circle.CX, circle.CY), num2, num2);
						continue;
					}
					Pen pen2 = ((!circle.Symbol || (circle.Layer ?? "").IndexOf("dim", StringComparison.OrdinalIgnoreCase) < 0) ? FXJe3nEY4ym(circle.Layer, circle.FYQsm1I9AK3, circle.Symbol) : pxAe3IFgREa);
					drawingContext.DrawEllipse(p7Ie36QIW5e, pen2, kBweTF5pTDe(circle.CX, circle.CY), num2, num2);
				}
				foreach (SceneDimension dim in scene.Dims)
				{
					eswe3HZvSEB(drawingContext, dim, num);
				}
				foreach (SceneText text2 in scene.Texts)
				{
					Brush brush_ = AAQe3OegL24;
					string text = text2.Layer ?? string.Empty;
					if (text.IndexOf("Name", StringComparison.OrdinalIgnoreCase) < 0)
					{
						if (text.IndexOf("dim", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							brush_ = dG3e3aHm2BG;
						}
					}
					else
					{
						brush_ = ((text2.Text != null && text2.Text.Length <= 3 && !text2.Underline) ? kcCe3gUUHuQ : KRSe3qklc7f);
					}
					Cmxe3UQ0eJP(drawingContext, text2.Text, text2.X, text2.Y, text2.Height, text2.Align, brush_, 0.0 - text2.omusmaMeFcL, text2.Underline);
				}
			}
			catch
			{
			}
		}
		((Freezable)drawingGroup).Freeze();
		return drawingGroup;
	}

	private void eswe3HZvSEB(DrawingContext drawingContext_0, SceneDimension sceneDimension_0, double double_9)
	{
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		double num = 2.0 * double_9;
		if (string.Equals(sceneDimension_0.Orientation, "A", StringComparison.OrdinalIgnoreCase))
		{
			double num2 = sceneDimension_0.X2 - sceneDimension_0.X1;
			double num3 = sceneDimension_0.Y2 - sceneDimension_0.Y1;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			if (num4 >= 0.001)
			{
				double num5 = (0.0 - num3) / num4;
				double num6 = num2 / num4;
				double num7 = sceneDimension_0.X1 + num5 * sceneDimension_0.N0AsmoeEyRh;
				double num8 = sceneDimension_0.Y1 + num6 * sceneDimension_0.N0AsmoeEyRh;
				double num9 = sceneDimension_0.X2 + num5 * sceneDimension_0.N0AsmoeEyRh;
				double num10 = sceneDimension_0.Y2 + num6 * sceneDimension_0.N0AsmoeEyRh;
				Point point = kBweTF5pTDe(sceneDimension_0.X1, sceneDimension_0.Y1);
				Point point2 = kBweTF5pTDe(sceneDimension_0.X2, sceneDimension_0.Y2);
				Point val = kBweTF5pTDe(num7, num8);
				Point point3 = kBweTF5pTDe(num9, num10);
				drawingContext_0.DrawLine(Tlje3WSsEs9, val, point3);
				drawingContext_0.DrawLine(Tlje3WSsEs9, point, val);
				drawingContext_0.DrawLine(Tlje3WSsEs9, point2, point3);
				double num11 = 3.2;
				drawingContext_0.DrawLine(PcKe387OxqI, new Point(val.X - num11, val.Y + num11), new Point(val.X + num11, val.Y - num11));
				drawingContext_0.DrawLine(PcKe387OxqI, new Point(point3.X - num11, point3.Y + num11), new Point(point3.X + num11, point3.Y - num11));
				string string_ = (string.IsNullOrWhiteSpace(sceneDimension_0.Text) ? Math.Round(num4 * sceneDimension_0.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture) : sceneDimension_0.Text);
				double num12 = Math.Atan2(num3, num2) * 180.0 / Math.PI;
				if (!(num12 <= 90.0))
				{
					num12 -= 180.0;
				}
				if (!(num12 >= -90.0))
				{
					num12 += 180.0;
				}
				double double_10 = 0.5 * (num7 + num9) + num5 * (1.25 * double_9);
				double double_11 = 0.5 * (num8 + num10) + num6 * (1.25 * double_9);
				Cmxe3UQ0eJP(drawingContext_0, string_, double_10, double_11, num, "CENTER", dG3e3aHm2BG, 0.0 - num12, bool_0: false);
			}
		}
		else
		{
			bool flag;
			Point val2 = ((flag = sceneDimension_0.Orientation == "V") ? kBweTF5pTDe(sceneDimension_0.N0AsmoeEyRh, sceneDimension_0.Y1) : kBweTF5pTDe(sceneDimension_0.X1, sceneDimension_0.N0AsmoeEyRh));
			Point point4 = (flag ? kBweTF5pTDe(sceneDimension_0.N0AsmoeEyRh, sceneDimension_0.Y2) : kBweTF5pTDe(sceneDimension_0.X2, sceneDimension_0.N0AsmoeEyRh));
			Point point5 = kBweTF5pTDe(sceneDimension_0.X1, sceneDimension_0.Y1);
			Point point6 = kBweTF5pTDe(sceneDimension_0.X2, sceneDimension_0.Y2);
			double num13 = (flag ? Math.Abs(sceneDimension_0.Y2 - sceneDimension_0.Y1) : Math.Abs(sceneDimension_0.X2 - sceneDimension_0.X1));
			drawingContext_0.DrawLine(Tlje3WSsEs9, val2, point4);
			drawingContext_0.DrawLine(Tlje3WSsEs9, point5, val2);
			drawingContext_0.DrawLine(Tlje3WSsEs9, point6, point4);
			double num14 = 3.2;
			drawingContext_0.DrawLine(PcKe387OxqI, new Point(val2.X - num14, val2.Y + num14), new Point(val2.X + num14, val2.Y - num14));
			drawingContext_0.DrawLine(PcKe387OxqI, new Point(point4.X - num14, point4.Y + num14), new Point(point4.X + num14, point4.Y - num14));
			string string_2 = ((!string.IsNullOrWhiteSpace(sceneDimension_0.Text)) ? sceneDimension_0.Text : Math.Round(num13 * sceneDimension_0.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture));
			double double_12 = ((!flag) ? (0.5 * (sceneDimension_0.X1 + sceneDimension_0.X2)) : (sceneDimension_0.N0AsmoeEyRh - num * 0.72));
			double double_13 = (flag ? (0.5 * (sceneDimension_0.Y1 + sceneDimension_0.Y2)) : (sceneDimension_0.N0AsmoeEyRh + num * 0.72));
			Cmxe3UQ0eJP(drawingContext_0, string_2, double_12, double_13, num, "CENTER", dG3e3aHm2BG, flag ? (-90.0) : 0.0, bool_0: false);
		}
	}

	private void Cmxe3UQ0eJP(DrawingContext drawingContext_0, string string_1, double double_9, double double_10, double double_11, string string_2, Brush brush_6, double double_12, bool bool_0)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(string_1))
		{
			return;
		}
		double num = double_11 * tW9e3ejN2t7;
		if (num >= 2.2)
		{
			FormattedText formattedText = new FormattedText(string_1, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, YcFe3Q8orRA, num, brush_6, bmMe3wTmG7S);
			if (bool_0)
			{
				formattedText.SetTextDecorations(TextDecorations.Underline);
			}
			Point val = kBweTF5pTDe(double_9, double_10);
			double num2;
			if (string_2 == "LEFT")
			{
				num2 = 0.0;
			}
			else
			{
				num2 = ((!(string_2 == "RIGHT")) ? (-0.5 * formattedText.Width) : (0.0 - formattedText.Width));
			}
			if (Math.Abs(double_12) <= 0.1)
			{
				drawingContext_0.DrawText(formattedText, new Point(val.X + num2, val.Y - 0.5 * formattedText.Height));
				return;
			}
			drawingContext_0.PushTransform(new RotateTransform(double_12, val.X, val.Y));
			drawingContext_0.DrawText(formattedText, new Point(val.X + num2, val.Y - 0.5 * formattedText.Height));
			drawingContext_0.Pop();
		}
	}

	static PolylineBeamCanvas()
	{
		YcFe3Q8orRA = new Typeface(new FontFamily("Arial"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
		CanvasBgBrush = NfOeToYoaJa(Color.FromRgb(20, 21, 27));
		p7Ie36QIW5e = NfOeToYoaJa(Color.FromRgb(26, 29, 36));
		JE4e3rIfcJd = bPTeT4O8dEu(Color.FromRgb(71, 85, 105), 1.1);
		Xybe3XG1duZ = bPTeT4O8dEu(Color.FromRgb(226, 232, 240), 1.6);
		ytLe3097kk3 = bPTeT4O8dEu(Color.FromRgb(100, 116, 139), 0.95, new double[2] { 4.0, 3.0 });
		Ruue32d2D37 = bPTeT4O8dEu(Color.FromRgb(100, 116, 139), 0.75);
		gnTe3fRlyVv = bPTeT4O8dEu(Color.FromRgb(100, 116, 139), 0.9, new double[4] { 8.0, 3.0, 2.0, 3.0 });
		pxAe3IFgREa = bPTeT4O8dEu(Color.FromRgb(250, 204, 21), 1.15);
		XoDe3yPRdKd = bPTeT4O8dEu(Color.FromRgb(byte.MaxValue, 69, 58), 1.75);
		DMge3SZiiWm = bPTeT4O8dEu(Color.FromRgb(251, 191, 36), 1.25);
		Tlje3WSsEs9 = bPTeT4O8dEu(Color.FromRgb(148, 163, 184), 0.85);
		PcKe387OxqI = bPTeT4O8dEu(Color.FromRgb(203, 213, 225), 1.35);
		NNTe350Wl66 = bPTeT4O8dEu(Color.FromRgb(148, 163, 184), 0.85);
		qqve3uY7a3B = bPTeT4O8dEu(Color.FromRgb(74, 222, 128), 1.3);
		OJle31pZyin = bPTeT4O8dEu(Color.FromRgb(56, 189, 248), 1.1, new double[2] { 4.0, 3.0 });
		MYke37TGWGF = NfOeToYoaJa(Color.FromRgb(byte.MaxValue, 69, 58));
		AAQe3OegL24 = NfOeToYoaJa(Color.FromRgb(226, 232, 240));
		KRSe3qklc7f = NfOeToYoaJa(Color.FromRgb(74, 222, 128));
		kcCe3gUUHuQ = NfOeToYoaJa(Color.FromRgb(250, 204, 21));
		dG3e3aHm2BG = NfOeToYoaJa(Color.FromRgb(203, 213, 225));
	}

	[CompilerGenerated]
	private void Y29e3LR8l7W(object sender, RoutedEventArgs e)
	{
		try
		{
			bmMe3wTmG7S = VisualTreeHelper.GetDpi(this).PixelsPerDip;
		}
		catch
		{
			bmMe3wTmG7S = 1.0;
		}
	}

	[CompilerGenerated]
	private void nNfe3CXZvYH(object sender, SizeChangedEventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (NsWe3icOu5g != null)
		{
			Size previousSize = e.PreviousSize;
			if (!(previousSize.Width < 10.0))
			{
				previousSize = e.PreviousSize;
				if (!(previousSize.Height < 10.0))
				{
					goto IL_0046;
				}
			}
			Kc3eTA84phl();
		}
		goto IL_0046;
		IL_0046:
		InvalidateVisual();
	}

	internal static bool LIJrwrQxgwI8f9BoO1tK()
	{
		return OZslTLQxqO5MhcdLA6HQ == null;
	}
}

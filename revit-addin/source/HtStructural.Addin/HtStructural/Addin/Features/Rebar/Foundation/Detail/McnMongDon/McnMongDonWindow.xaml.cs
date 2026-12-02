using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

public partial class McnMongDonWindow : BaseWindow, IComponentConnector
{
	private enum MongDonDragTarget
	{
		None,
		PlanSection11,
		PlanSection22,
		PlanSection11Depth,
		PlanSection22Depth,
		ColumnSectionAA
	}

	private readonly McnMongDonViewModel euEiGj8k8SU;

	private double UX7iGNDdA2O = 0.22;

	private double LiyiGcahiwP = 80.0;

	private double WlMiGTBNqFQ = 80.0;

	private bool wHEiG3jW9nt;

	private bool v4fiGZXhQK5;

	private Point b7JiGPDW9S0;

	private double uNliGRrGl0e;

	private double oYDiGJALdbg;

	private MongDonDragTarget DRNiGDX3DEQ;

	private MongDonDragTarget XeiiGb8wSUH;

	private int HwviGvuQIr9;

	private int FKuiGB3v1oX;

	private MongDonPreviewMode XLCiGG2JhEK;

	private static readonly Brush RNYiGhECL6N;

	private static readonly Brush Xd9iGw6ybB9;

	private static readonly Brush edGiGQ4lhkc;

	private static readonly Brush LZoiG6Inr4N;

	private static readonly Brush kOuiGrqyga1;

	private static readonly Brush fX7iGXECGRn;

	private static readonly Brush EyciG0EE1SY;

	private static readonly Brush FMNiG2d1LQs;

	private static readonly Brush bSJiGfKdyWT;

	private static readonly Brush XCfiGIXgpkd;

	private static readonly Brush cM1iGy0MGHq;

	private static readonly Brush hhHiGS6y273;

	private static readonly Brush trTiGWP6HQR;

	private static readonly Brush TEdiG8p7bw3;

	private static readonly Brush VJOiG50lnrX;

	private bool ixRiGuejcdc;

	internal static object KSlxy7QnXCub3gbfukU3;

	private static Brush LKSiBI0hLoR(Freezable freezable_0)
	{
		if (freezable_0.CanFreeze)
		{
			freezable_0.Freeze();
		}
		return (Brush)(object)freezable_0;
	}

	public McnMongDonWindow(McnMongDonViewModel mcnMongDonViewModel_1)
	{
		InitializeComponent();
		euEiGj8k8SU = mcnMongDonViewModel_1;
		DataContext = mcnMongDonViewModel_1;
		mcnMongDonViewModel_1.CloseAction = Close;
		mcnMongDonViewModel_1.SetWindowVisibilityAction = (bool bool_3) =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				if (bool_3)
				{
					Show();
					Activate();
				}
				else
				{
					Hide();
				}
			}));
		};
		XLCiGG2JhEK = mcnMongDonViewModel_1.PreviewMode;
		mcnMongDonViewModel_1.SceneChanged += () =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				if (euEiGj8k8SU == null || euEiGj8k8SU.PreviewMode == XLCiGG2JhEK)
				{
					AnliBd8JIRn();
				}
				else
				{
					XLCiGG2JhEK = euEiGj8k8SU.PreviewMode;
					XeiiGb8wSUH = MongDonDragTarget.None;
					FKuiGB3v1oX = 0;
					blCiBg637Gh();
				}
			}));
		};
		AddHandler(Keyboard.PreviewKeyDownEvent, new KeyEventHandler(W0KiBy1VlKl), handledEventsToo: true);
		AddHandler(Keyboard.LostKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(lhmiBSvjU5Z), handledEventsToo: true);
		AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(Da9iBWMSKQ9), handledEventsToo: true);
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			blCiBg637Gh();
		};
	}

	private void W0KiBy1VlKl(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6 && Keyboard.FocusedElement is TextBox { AcceptsReturn: false } textBox)
		{
			yZmiB5dMNAx(textBox);
			textBox.CaretIndex = ((textBox.Text != null) ? textBox.Text.Length : 0);
			e.Handled = true;
		}
	}

	private void lhmiBSvjU5Z(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (e.OldFocus is TextBox object_)
		{
			yZmiB5dMNAx(object_);
		}
	}

	private void Da9iBWMSKQ9(object sender, RoutedEventArgs e)
	{
		QLaiB8WG3FV();
	}

	private void QLaiB8WG3FV()
	{
		if (Keyboard.FocusedElement is TextBox object_)
		{
			yZmiB5dMNAx(object_);
		}
	}

	private static void yZmiB5dMNAx(object object_2)
	{
		if (object_2 == null || ((FrameworkElement)object_2).TemplatedParent is ComboBox)
		{
			return;
		}
		BindingExpression bindingExpression = ((FrameworkElement)object_2).GetBindingExpression(TextBox.TextProperty);
		if (bindingExpression == null)
		{
			return;
		}
		Type type = null;
		if (bindingExpression.ResolvedSource != null && !string.IsNullOrEmpty(bindingExpression.ResolvedSourcePropertyName))
		{
			PropertyInfo property = bindingExpression.ResolvedSource.GetType().GetProperty(bindingExpression.ResolvedSourcePropertyName);
			if (property != null)
			{
				type = property.PropertyType;
			}
		}
		bool flag;
		string text;
		if (flag = type == typeof(double) || type == typeof(int) || type == typeof(double?) || type == typeof(int?))
		{
			text = (((TextBox)object_2).Text ?? string.Empty).Trim();
			if (!string.IsNullOrEmpty(text))
			{
				switch (text)
				{
				case "-":
				case "+":
				case ".":
				case ",":
					break;
				default:
					goto IL_0080;
				}
			}
			bindingExpression.UpdateTarget();
			return;
		}
		goto IL_005a;
		IL_0080:
		if (text.IndexOf(',') >= 0)
		{
			int caretIndex = ((TextBox)object_2).CaretIndex;
			((TextBox)object_2).Text = text.Replace(',', '.');
			((TextBox)object_2).CaretIndex = Math.Min(((TextBox)object_2).Text.Length, caretIndex);
		}
		goto IL_005a;
		IL_005a:
		bindingExpression.UpdateSource();
		if (bindingExpression.HasError | flag)
		{
			bindingExpression.UpdateTarget();
		}
	}

	private Point YxTiBukKh7h(double double_4, double double_5)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		double num = LiyiGcahiwP + double_4 * UX7iGNDdA2O;
		double num2 = WlMiGTBNqFQ - double_5 * UX7iGNDdA2O;
		return new Point(num, num2);
	}

	private (double, double) RSHiB1x4syo(Point point_1)
	{
		double item = (point_1.X - LiyiGcahiwP) / Math.Max(1E-06, UX7iGNDdA2O);
		double item2 = (WlMiGTBNqFQ - point_1.Y) / Math.Max(1E-06, UX7iGNDdA2O);
		return (item, item2);
	}

	private void aNhiB7YARgR(object sender, RoutedEventArgs e)
	{
		blCiBg637Gh();
	}

	private void MxKiBOvnneU(object sender, RoutedEventArgs e)
	{
		if (sender is Button { ContextMenu: not null } button)
		{
			button.ContextMenu.PlacementTarget = button;
			button.ContextMenu.Placement = PlacementMode.Top;
			button.ContextMenu.DataContext = DataContext;
			button.ContextMenu.IsOpen = true;
		}
	}

	private void TNciBqYpqV2(object sender, SizeChangedEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (!wHEiG3jW9nt)
		{
			Size newSize = e.NewSize;
			if (newSize.Width > 80.0)
			{
				newSize = e.NewSize;
				if (newSize.Height > 80.0)
				{
					wHEiG3jW9nt = true;
					blCiBg637Gh();
					return;
				}
			}
		}
		AnliBd8JIRn();
	}

	public void blCiBg637Gh()
	{
		if (PreviewCanvas != null && euEiGj8k8SU?.CurrentScene != null)
		{
			double actualWidth = ((FrameworkElement)PreviewCanvas).ActualWidth;
			double actualHeight = ((FrameworkElement)PreviewCanvas).ActualHeight;
			if (!(actualWidth < 40.0) && !(actualHeight < 40.0))
			{
				MongDonShopScene currentScene = euEiGj8k8SU.CurrentScene;
				currentScene.FRhiJpx5cMH();
				double num = Math.Max(200.0, currentScene.Width);
				double num2 = Math.Max(200.0, currentScene.Height);
				double val = (actualWidth - 56.0) / num;
				double val2 = (actualHeight - 56.0) / num2;
				UX7iGNDdA2O = Math.Max(0.02, Math.Min(3.5, Math.Min(val, val2)));
				double num3 = 0.5 * (currentScene.MinX + currentScene.MaxX);
				double num4 = 0.5 * (currentScene.MinY + currentScene.MaxY);
				LiyiGcahiwP = actualWidth * 0.5 - num3 * UX7iGNDdA2O;
				WlMiGTBNqFQ = actualHeight * 0.5 + num4 * UX7iGNDdA2O;
				AnliBd8JIRn();
			}
		}
	}

	private void ycLiBalGaP2(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)PreviewCanvas);
		(double, double) tuple = RSHiB1x4syo(position);
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		double num = ((e.Delta <= 0) ? 0.8620689655172414 : 1.16);
		double uX7iGNDdA2O = Math.Max(0.02, Math.Min(5.0, UX7iGNDdA2O * num));
		UX7iGNDdA2O = uX7iGNDdA2O;
		LiyiGcahiwP = position.X - item * UX7iGNDdA2O;
		WlMiGTBNqFQ = position.Y + item2 * UX7iGNDdA2O;
		AnliBd8JIRn();
		e.Handled = true;
	}

	private MongDonDragTarget AlHiBK6XfjT(double double_4, double double_5, out int int_2)
	{
		int_2 = 0;
		MongDonShopScene mongDonShopScene = euEiGj8k8SU?.CurrentScene;
		if (mongDonShopScene == null || euEiGj8k8SU == null || euEiGj8k8SU.PreviewMode == MongDonPreviewMode.ScheduleOnly)
		{
			return MongDonDragTarget.None;
		}
		double num = Math.Max(70.0, 14.0 / Math.Max(0.02, UX7iGNDdA2O));
		double num2 = num;
		MongDonDragTarget result = MongDonDragTarget.None;
		if (euEiGj8k8SU.PreviewMode == MongDonPreviewMode.All || euEiGj8k8SU.PreviewMode == MongDonPreviewMode.PlanOnly)
		{
			double num3 = mongDonShopScene.PlanWidthB * 0.8;
			double num4 = mongDonShopScene.PlanLengthL * 0.8;
			bool flag = Math.Abs(double_4 - mongDonShopScene.PlanCenterX) <= num3;
			bool flag2 = Math.Abs(double_5 - mongDonShopScene.PlanCenterY) <= num4;
			if (euEiGj8k8SU.ShowSection11 & flag)
			{
				double num5 = Math.Abs(double_5 - mongDonShopScene.PlanSection11Y);
				if (!(num5 > num2))
				{
					num2 = num5;
					result = MongDonDragTarget.PlanSection11;
				}
				if (!(mongDonShopScene.Section11FarClipMm <= 0.001))
				{
					double num6 = mongDonShopScene.PlanSection11Y + ((!mongDonShopScene.Section11LookUp) ? (0.0 - mongDonShopScene.Section11FarClipMm) : mongDonShopScene.Section11FarClipMm);
					double num7 = Math.Abs(double_5 - num6);
					if (num7 < num2)
					{
						num2 = num7;
						result = MongDonDragTarget.PlanSection11Depth;
					}
				}
			}
			if (euEiGj8k8SU.ShowSection22 & flag2)
			{
				double num8 = Math.Abs(double_4 - mongDonShopScene.PlanSection22X);
				if (num8 < num2)
				{
					num2 = num8;
					result = MongDonDragTarget.PlanSection22;
				}
				if (mongDonShopScene.Section22FarClipMm > 0.001)
				{
					double num9 = mongDonShopScene.PlanSection22X + (mongDonShopScene.Section22LookLeft ? (0.0 - mongDonShopScene.Section22FarClipMm) : mongDonShopScene.Section22FarClipMm);
					double num10 = Math.Abs(double_4 - num9);
					if (num10 < num2)
					{
						num2 = num10;
						result = MongDonDragTarget.PlanSection22Depth;
					}
				}
			}
		}
		if ((euEiGj8k8SU.PreviewMode == MongDonPreviewMode.All || euEiGj8k8SU.PreviewMode == MongDonPreviewMode.SectionOnly) && euEiGj8k8SU.ShowSectionAA)
		{
			if (euEiGj8k8SU.ShowSection11 && mongDonShopScene.HasSectionAAOn11)
			{
				double num11 = Math.Min(mongDonShopScene.Sec11AACutX1, mongDonShopScene.Sec11AACutX2) - num * 0.5;
				double num12 = Math.Max(mongDonShopScene.Sec11AACutX1, mongDonShopScene.Sec11AACutX2) + num * 0.5;
				if (double_4 >= num11 && double_4 <= num12)
				{
					double num13 = Math.Abs(double_5 - mongDonShopScene.Sec11AACutY);
					if (num13 <= num2)
					{
						num2 = num13;
						result = MongDonDragTarget.ColumnSectionAA;
						int_2 = 1;
					}
				}
			}
			if (euEiGj8k8SU.ShowSection22 && mongDonShopScene.HasSectionAAOn22)
			{
				double num14 = Math.Min(mongDonShopScene.Sec22AACutX1, mongDonShopScene.Sec22AACutX2) - num * 0.5;
				double num15 = Math.Max(mongDonShopScene.Sec22AACutX1, mongDonShopScene.Sec22AACutX2) + num * 0.5;
				if (double_4 >= num14 && double_4 <= num15)
				{
					double num16 = Math.Abs(double_5 - mongDonShopScene.Sec22AACutY);
					if (num16 < num2)
					{
						num2 = num16;
						result = MongDonDragTarget.ColumnSectionAA;
						int_2 = 2;
					}
				}
			}
		}
		return result;
	}

	private static Cursor IeBiBEghuwa(MongDonDragTarget mongDonDragTarget_2)
	{
		switch (mongDonDragTarget_2)
		{
		case MongDonDragTarget.PlanSection11:
		case MongDonDragTarget.PlanSection11Depth:
		case MongDonDragTarget.ColumnSectionAA:
			return Cursors.SizeNS;
		case MongDonDragTarget.PlanSection22:
		case MongDonDragTarget.PlanSection22Depth:
			return Cursors.SizeWE;
		default:
			return Cursors.Arrow;
		}
	}

	private void K2QiB45m3hn(object sender, MouseButtonEventArgs e)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		QLaiB8WG3FV();
		if (!((UIElement)PreviewCanvas).IsKeyboardFocused)
		{
			((UIElement)PreviewCanvas).Focus();
		}
		Point position = e.GetPosition((IInputElement)PreviewCanvas);
		if (e.ChangedButton == MouseButton.Left && euEiGj8k8SU != null && euEiGj8k8SU.PreviewMode != MongDonPreviewMode.ScheduleOnly)
		{
			(double, double) tuple = RSHiB1x4syo(position);
			double item = tuple.Item1;
			double item2 = tuple.Item2;
			MongDonDragTarget mongDonDragTarget = AlHiBK6XfjT(item, item2, out var int_);
			if (mongDonDragTarget != MongDonDragTarget.None)
			{
				DRNiGDX3DEQ = mongDonDragTarget;
				XeiiGb8wSUH = mongDonDragTarget;
				HwviGvuQIr9 = int_;
				FKuiGB3v1oX = int_;
				((FrameworkElement)PreviewCanvas).Cursor = IeBiBEghuwa(mongDonDragTarget);
				((UIElement)PreviewCanvas).CaptureMouse();
				vmNiBFGfdqw(item, item2);
				e.Handled = true;
				return;
			}
		}
		if (e.ChangedButton == MouseButton.Middle || e.ChangedButton == MouseButton.Right || e.ChangedButton == MouseButton.Left)
		{
			v4fiGZXhQK5 = true;
			b7JiGPDW9S0 = position;
			uNliGRrGl0e = LiyiGcahiwP;
			oYDiGJALdbg = WlMiGTBNqFQ;
			((UIElement)PreviewCanvas).CaptureMouse();
			e.Handled = true;
		}
	}

	private void KuLiBoY1LEI(object sender, MouseEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)PreviewCanvas);
		if (DRNiGDX3DEQ != MongDonDragTarget.None)
		{
			var (double_, double_2) = RSHiB1x4syo(position);
			((FrameworkElement)PreviewCanvas).Cursor = IeBiBEghuwa(DRNiGDX3DEQ);
			vmNiBFGfdqw(double_, double_2);
		}
		else if (!v4fiGZXhQK5)
		{
			if (euEiGj8k8SU != null && euEiGj8k8SU.PreviewMode != MongDonPreviewMode.ScheduleOnly)
			{
				(double, double) tuple2 = RSHiB1x4syo(position);
				double item = tuple2.Item1;
				double item2 = tuple2.Item2;
				MongDonDragTarget mongDonDragTarget = AlHiBK6XfjT(item, item2, out var int_);
				((FrameworkElement)PreviewCanvas).Cursor = IeBiBEghuwa(mongDonDragTarget);
				if (mongDonDragTarget != XeiiGb8wSUH || int_ != FKuiGB3v1oX)
				{
					XeiiGb8wSUH = mongDonDragTarget;
					FKuiGB3v1oX = int_;
					AnliBd8JIRn();
				}
			}
			else if (XeiiGb8wSUH != MongDonDragTarget.None)
			{
				XeiiGb8wSUH = MongDonDragTarget.None;
				FKuiGB3v1oX = 0;
				((FrameworkElement)PreviewCanvas).Cursor = Cursors.Arrow;
				AnliBd8JIRn();
			}
		}
		else
		{
			double num = position.X - b7JiGPDW9S0.X;
			double num2 = position.Y - b7JiGPDW9S0.Y;
			LiyiGcahiwP = uNliGRrGl0e + num;
			WlMiGTBNqFQ = oYDiGJALdbg + num2;
			AnliBd8JIRn();
		}
	}

	private void XrsiBk0q8Vc(object sender, MouseButtonEventArgs e)
	{
		bool flag;
		if ((flag = DRNiGDX3DEQ != MongDonDragTarget.None) || v4fiGZXhQK5)
		{
			DRNiGDX3DEQ = MongDonDragTarget.None;
			HwviGvuQIr9 = 0;
			v4fiGZXhQK5 = false;
			((UIElement)PreviewCanvas).ReleaseMouseCapture();
			if (flag)
			{
				euEiGj8k8SU?.SaveSettingsCommand?.Execute(null);
				AnliBd8JIRn();
			}
		}
	}

	private void KgciBA1LFDC(object sender, MouseEventArgs e)
	{
		if (DRNiGDX3DEQ == MongDonDragTarget.None && XeiiGb8wSUH != MongDonDragTarget.None)
		{
			XeiiGb8wSUH = MongDonDragTarget.None;
			FKuiGB3v1oX = 0;
			((FrameworkElement)PreviewCanvas).Cursor = Cursors.Arrow;
			AnliBd8JIRn();
		}
	}

	private void vmNiBFGfdqw(double double_4, double double_5)
	{
		if (euEiGj8k8SU?.CurrentScene != null)
		{
			MongDonShopScene currentScene = euEiGj8k8SU.CurrentScene;
			switch (DRNiGDX3DEQ)
			{
			case MongDonDragTarget.PlanSection11Depth:
			{
				double num2 = ((!currentScene.Section11LookUp) ? (currentScene.PlanSection11Y - double_5) : (double_5 - currentScene.PlanSection11Y));
				double section11FarClipMm = Math.Max(150.0, Math.Min(5000.0, Math.Round(num2 / 10.0) * 10.0));
				euEiGj8k8SU.Section11FarClipMm = section11FarClipMm;
				break;
			}
			case MongDonDragTarget.ColumnSectionAA:
			{
				double num6 = ((HwviGvuQIr9 != 2) ? currentScene.Sec11FootTopY : currentScene.Sec22FootTopY);
				double num7 = ((HwviGvuQIr9 != 2) ? currentScene.Sec11NeckTopY : currentScene.Sec22NeckTopY);
				double val = ((HwviGvuQIr9 != 2) ? currentScene.Sec11ColTopY : currentScene.Sec22ColTopY);
				double num8 = Math.Max(num7, val);
				double num9 = ((num7 - num6 < 150.0) ? 170.0 : 50.0);
				double val2 = ((!(num8 <= num6 + num9 + 60.0)) ? (num8 - num6 - 55.0) : 4000.0);
				val2 = Math.Max(num9 + 20.0, Math.Min(4000.0, val2));
				double num10 = double_5 - num6;
				double columnSectionAACutOffsetMm = Math.Max(num9, Math.Min(val2, Math.Round(num10 / 10.0) * 10.0));
				euEiGj8k8SU.ColumnSectionAACutOffsetMm = columnSectionAACutOffsetMm;
				break;
			}
			case MongDonDragTarget.PlanSection22:
			{
				double num3 = currentScene.PlanWidthB * 0.45;
				double num4 = ((!(Math.Abs(currentScene.PlanColCenterX) <= 0.001)) ? currentScene.PlanColCenterX : currentScene.PlanCenterX);
				double num5 = Math.Max(0.0 - num3, Math.Min(num3, double_4 - num4));
				euEiGj8k8SU.Section22CutOffsetMm = Math.Round(num5 / 10.0) * 10.0;
				break;
			}
			case MongDonDragTarget.PlanSection11:
			{
				double num11 = currentScene.PlanLengthL * 0.45;
				double num12 = ((!(Math.Abs(currentScene.PlanColCenterY) <= 0.001)) ? currentScene.PlanColCenterY : currentScene.PlanCenterY);
				double num13 = Math.Max(0.0 - num11, Math.Min(num11, double_5 - num12));
				euEiGj8k8SU.SectionCutOffsetMm = Math.Round(num13 / 10.0) * 10.0;
				break;
			}
			case MongDonDragTarget.PlanSection22Depth:
			{
				double num = (currentScene.Section22LookLeft ? (currentScene.PlanSection22X - double_4) : (double_4 - currentScene.PlanSection22X));
				double section22FarClipMm = Math.Max(150.0, Math.Min(5000.0, Math.Round(num / 10.0) * 10.0));
				euEiGj8k8SU.Section22FarClipMm = section22FarClipMm;
				break;
			}
			}
		}
	}

	private static Brush wLHiBYLokaO(string string_0, bool bool_3 = false)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string text = string_0.ToUpperInvariant();
			if (!text.Contains("THEP DAI"))
			{
				if (text.Contains("THEP CHINH") || text.Contains("THEP"))
				{
					return edGiGQ4lhkc;
				}
				if (text.Contains("LINK") || text.Contains("DIM"))
				{
					return kOuiGrqyga1;
				}
				if (text.Contains("TRUC") || text.Contains("GRID"))
				{
					return bSJiGfKdyWT;
				}
				if (!text.Contains("HATCH"))
				{
					if (!text.Contains("GHI CHU") && !text.Contains("TEXT"))
					{
						if (!text.Contains("NAME"))
						{
							if (text.Contains("MANH"))
							{
								return Xd9iGw6ybB9;
							}
							if (!bool_3)
							{
								return RNYiGhECL6N;
							}
							return cM1iGy0MGHq;
						}
						return FMNiG2d1LQs;
					}
					return EyciG0EE1SY;
				}
				return XCfiGIXgpkd;
			}
			return LZoiG6Inr4N;
		}
		if (bool_3)
		{
			return cM1iGy0MGHq;
		}
		return RNYiGhECL6N;
	}

	public void AnliBd8JIRn()
	{
		if (PreviewCanvas == null)
		{
			return;
		}
		((Panel)PreviewCanvas).Children.Clear();
		MongDonShopScene mongDonShopScene = euEiGj8k8SU?.CurrentScene;
		if (mongDonShopScene == null || mongDonShopScene.Primitives == null || mongDonShopScene.Primitives.Count == 0)
		{
			return;
		}
		foreach (MongDonShopPrimitive primitive in mongDonShopScene.Primitives)
		{
			switch (primitive.Kind)
			{
			case MongDonShopPrimKind.Polyline:
			case MongDonShopPrimKind.Leader:
				j8XiGUu1Q7V(primitive);
				break;
			case MongDonShopPrimKind.DimLinear:
				og2iGixI4Lc(primitive);
				break;
			case MongDonShopPrimKind.Line:
				lhXiGHwjvwg(primitive);
				break;
			case MongDonShopPrimKind.Block:
				EDPiGlsjcjm(primitive);
				break;
			case MongDonShopPrimKind.Text:
				FhoiGCujy83(primitive);
				break;
			case MongDonShopPrimKind.Circle:
				j9QiGLC36Fv(primitive);
				break;
			}
		}
		QiIiBt0goy2();
	}

	private static string YsDiBpA5XxR(double double_4)
	{
		long num = (long)Math.Round(double_4);
		if (num > 0L)
		{
			return "+" + num.ToString(CultureInfo.InvariantCulture);
		}
		return num.ToString(CultureInfo.InvariantCulture);
	}

	private void QiIiBt0goy2()
	{
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		MongDonShopScene mongDonShopScene = euEiGj8k8SU?.CurrentScene;
		if (mongDonShopScene == null || euEiGj8k8SU == null || euEiGj8k8SU.PreviewMode == MongDonPreviewMode.ScheduleOnly)
		{
			return;
		}
		MongDonDragTarget mongDonDragTarget = ((DRNiGDX3DEQ == MongDonDragTarget.None) ? XeiiGb8wSUH : DRNiGDX3DEQ);
		switch (mongDonDragTarget)
		{
		case MongDonDragTarget.PlanSection22:
		case MongDonDragTarget.PlanSection22Depth:
		{
			double num4 = mongDonShopScene.PlanCenterY - mongDonShopScene.PlanLengthL * 0.72;
			double num5 = mongDonShopScene.PlanCenterY + mongDonShopScene.PlanLengthL * 0.72;
			double planSection22X = mongDonShopScene.PlanSection22X;
			double num6 = mongDonShopScene.PlanSection22X + ((!mongDonShopScene.Section22LookLeft) ? mongDonShopScene.Section22FarClipMm : (0.0 - mongDonShopScene.Section22FarClipMm));
			PCPiBzHrYAD(planSection22X, num4, num6, num5, mongDonDragTarget == MongDonDragTarget.PlanSection22, bool_4: false);
			double double_3 = ((mongDonDragTarget != MongDonDragTarget.PlanSection22Depth) ? planSection22X : num6);
			Point val5 = YxTiBukKh7h(double_3, Math.Max(num4, num5));
			string string_3 = string.Format(CultureInfo.InvariantCulture, "2-2: X={0} mm | Sâu={1:0} mm", YsDiBpA5XxR(euEiGj8k8SU.Section22CutOffsetMm), euEiGj8k8SU.Section22FarClipMm);
			EAKiGsESHFR(new Point(val5.X - 65.0, val5.Y - 26.0), string_3);
			break;
		}
		case MongDonDragTarget.PlanSection11:
		case MongDonDragTarget.PlanSection11Depth:
		{
			double double_ = mongDonShopScene.PlanCenterX - mongDonShopScene.PlanWidthB * 0.72;
			double num2 = mongDonShopScene.PlanCenterX + mongDonShopScene.PlanWidthB * 0.72;
			double planSection11Y = mongDonShopScene.PlanSection11Y;
			double num3 = mongDonShopScene.PlanSection11Y + ((!mongDonShopScene.Section11LookUp) ? (0.0 - mongDonShopScene.Section11FarClipMm) : mongDonShopScene.Section11FarClipMm);
			PCPiBzHrYAD(double_, planSection11Y, num2, num3, mongDonDragTarget == MongDonDragTarget.PlanSection11, bool_4: true);
			double double_2 = ((mongDonDragTarget != MongDonDragTarget.PlanSection11Depth) ? planSection11Y : num3);
			Point val4 = YxTiBukKh7h(num2, double_2);
			string string_2 = string.Format(CultureInfo.InvariantCulture, "1-1: Y={0} mm | Sâu={1:0} mm", YsDiBpA5XxR(euEiGj8k8SU.SectionCutOffsetMm), euEiGj8k8SU.Section11FarClipMm);
			EAKiGsESHFR(new Point(val4.X + 8.0, val4.Y - 12.0), string_2);
			break;
		}
		case MongDonDragTarget.ColumnSectionAA:
		{
			int num = ((DRNiGDX3DEQ != MongDonDragTarget.ColumnSectionAA) ? FKuiGB3v1oX : HwviGvuQIr9);
			System.Windows.Point? val = null;
			if (euEiGj8k8SU.ShowSection11 && mongDonShopScene.HasSectionAAOn11)
			{
				RmAiGVbO675(mongDonShopScene.Sec11AACutX1, mongDonShopScene.Sec11AACutX2, mongDonShopScene.Sec11AACutY, num != 2);
				if (num != 2)
				{
					Point val2 = YxTiBukKh7h(Math.Max(mongDonShopScene.Sec11AACutX1, mongDonShopScene.Sec11AACutX2), mongDonShopScene.Sec11AACutY);
					val = new Point(val2.X + 10.0, val2.Y - 12.0);
				}
			}
			if (euEiGj8k8SU.ShowSection22 && mongDonShopScene.HasSectionAAOn22)
			{
				RmAiGVbO675(mongDonShopScene.Sec22AACutX1, mongDonShopScene.Sec22AACutX2, mongDonShopScene.Sec22AACutY, num == 2);
				if (num == 2 || !val.HasValue)
				{
					Point val3 = YxTiBukKh7h(Math.Max(mongDonShopScene.Sec22AACutX1, mongDonShopScene.Sec22AACutX2), mongDonShopScene.Sec22AACutY);
					val = new Point(val3.X + 10.0, val3.Y - 12.0);
				}
			}
			if (val.HasValue)
			{
				string string_ = string.Format(CultureInfo.InvariantCulture, "MC A-A ({0} mm)", YsDiBpA5XxR(euEiGj8k8SU.ColumnSectionAACutOffsetMm));
				EAKiGsESHFR(val.Value, string_);
			}
			break;
		}
		}
	}

	private void PCPiBzHrYAD(double double_4, double double_5, double double_6, double double_7, bool bool_3, bool bool_4)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Point val = YxTiBukKh7h(double_4, double_5);
		Point val2 = YxTiBukKh7h(double_6, double_7);
		double num = Math.Min(val.X, val2.X);
		double num2 = Math.Min(val.Y, val2.Y);
		double num3 = Math.Max(1.0, Math.Abs(val2.X - val.X));
		double num4 = Math.Max(1.0, Math.Abs(val2.Y - val.Y));
		Rectangle element = new Rectangle
		{
			Width = num3,
			Height = num4,
			Stroke = hhHiGS6y273,
			Fill = trTiGWP6HQR,
			StrokeThickness = 1.4,
			StrokeDashArray = new DoubleCollection { 6.0, 4.0 },
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element, num);
		Canvas.SetTop(element, num2);
		((Panel)PreviewCanvas).Children.Add(element);
		Line element2;
		if (bool_4)
		{
			double num5 = (bool_3 ? val.Y : val2.Y);
			element2 = new Line
			{
				X1 = num,
				Y1 = num5,
				X2 = num + num3,
				Y2 = num5,
				Stroke = TEdiG8p7bw3,
				StrokeThickness = 2.4,
				IsHitTestVisible = false
			};
		}
		else
		{
			double num6 = (bool_3 ? val.X : val2.X);
			element2 = new Line
			{
				X1 = num6,
				Y1 = num2,
				X2 = num6,
				Y2 = num2 + num4,
				Stroke = TEdiG8p7bw3,
				StrokeThickness = 2.4,
				IsHitTestVisible = false
			};
		}
		((Panel)PreviewCanvas).Children.Add(element2);
	}

	private void RmAiGVbO675(double double_4, double double_5, double double_6, bool bool_3)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		Point point_ = YxTiBukKh7h(double_4, double_6);
		Point point_2 = YxTiBukKh7h(double_5, double_6);
		Line element = new Line
		{
			X1 = point_.X,
			Y1 = point_.Y,
			X2 = point_2.X,
			Y2 = point_2.Y,
			Stroke = ((!bool_3) ? hhHiGS6y273 : TEdiG8p7bw3),
			StrokeThickness = ((!bool_3) ? 1.6 : 2.6),
			StrokeDashArray = (bool_3 ? null : new DoubleCollection { 5.0, 3.0 }),
			IsHitTestVisible = false
		};
		((Panel)PreviewCanvas).Children.Add(element);
		if (bool_3)
		{
			xj5iGnYxQnK(point_);
			xj5iGnYxQnK(point_2);
		}
	}

	private void xj5iGnYxQnK(Point point_1)
	{
		Ellipse element = new Ellipse
		{
			Width = 7.0,
			Height = 7.0,
			Fill = TEdiG8p7bw3,
			Stroke = VJOiG50lnrX,
			StrokeThickness = 1.0,
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element, point_1.X - 3.5);
		Canvas.SetTop(element, point_1.Y - 3.5);
		((Panel)PreviewCanvas).Children.Add(element);
	}

	private void EAKiGsESHFR(Point point_1, string string_0)
	{
		TextBlock child = new TextBlock
		{
			Text = string_0,
			Foreground = hhHiGS6y273,
			FontFamily = new FontFamily("Segoe UI"),
			FontSize = 11.0,
			FontWeight = FontWeights.SemiBold,
			IsHitTestVisible = false
		};
		Border element = new Border
		{
			Background = VJOiG50lnrX,
			BorderBrush = hhHiGS6y273,
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(3.0),
			Padding = new Thickness(6.0, 2.0, 6.0, 2.0),
			Child = child,
			IsHitTestVisible = false
		};
		double val = Math.Max(4.0, ((FrameworkElement)PreviewCanvas).ActualWidth - 180.0);
		double val2 = Math.Max(4.0, ((FrameworkElement)PreviewCanvas).ActualHeight - 28.0);
		Canvas.SetLeft(element, Math.Max(4.0, Math.Min(val, point_1.X)));
		Canvas.SetTop(element, Math.Max(4.0, Math.Min(val2, point_1.Y)));
		((Panel)PreviewCanvas).Children.Add(element);
	}

	private void lhXiGHwjvwg(MongDonShopPrimitive d1mqMaiJbM6qrSB65uM5_0)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Point val = YxTiBukKh7h(d1mqMaiJbM6qrSB65uM5_0.X1, d1mqMaiJbM6qrSB65uM5_0.Y1);
		Point val2 = YxTiBukKh7h(d1mqMaiJbM6qrSB65uM5_0.X2, d1mqMaiJbM6qrSB65uM5_0.Y2);
		Line line = new Line
		{
			X1 = val.X,
			Y1 = val.Y,
			X2 = val2.X,
			Y2 = val2.Y,
			Stroke = wLHiBYLokaO(d1mqMaiJbM6qrSB65uM5_0.Layer, d1mqMaiJbM6qrSB65uM5_0.IsSymbol),
			StrokeThickness = Math.Max(0.8, d1mqMaiJbM6qrSB65uM5_0.StrokeThickness)
		};
		if (!d1mqMaiJbM6qrSB65uM5_0.IsCenterLine)
		{
			if (d1mqMaiJbM6qrSB65uM5_0.IsDashed)
			{
				line.StrokeDashArray = new DoubleCollection { 4.0, 3.0 };
			}
		}
		else
		{
			line.StrokeDashArray = new DoubleCollection { 8.0, 3.0, 2.0, 3.0 };
		}
		((Panel)PreviewCanvas).Children.Add(line);
	}

	private void j8XiGUu1Q7V(MongDonShopPrimitive d1mqMaiJbM6qrSB65uM5_0)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		if (d1mqMaiJbM6qrSB65uM5_0.Points == null || d1mqMaiJbM6qrSB65uM5_0.Points.Count < 2)
		{
			return;
		}
		Polyline polyline = new Polyline
		{
			Stroke = wLHiBYLokaO(d1mqMaiJbM6qrSB65uM5_0.Layer, d1mqMaiJbM6qrSB65uM5_0.IsSymbol),
			StrokeThickness = Math.Max(0.9, d1mqMaiJbM6qrSB65uM5_0.StrokeThickness),
			StrokeLineJoin = PenLineJoin.Round
		};
		if (d1mqMaiJbM6qrSB65uM5_0.IsDashed)
		{
			polyline.StrokeDashArray = new DoubleCollection { 4.0, 3.0 };
		}
		foreach (var point in d1mqMaiJbM6qrSB65uM5_0.Points)
		{
			polyline.Points.Add(YxTiBukKh7h(point.X, point.Y));
		}
		if (d1mqMaiJbM6qrSB65uM5_0.Closed && d1mqMaiJbM6qrSB65uM5_0.Points.Count >= 3)
		{
			polyline.Points.Add(YxTiBukKh7h(d1mqMaiJbM6qrSB65uM5_0.Points[0].X, d1mqMaiJbM6qrSB65uM5_0.Points[0].Y));
			if (!string.IsNullOrEmpty(d1mqMaiJbM6qrSB65uM5_0.FillColor))
			{
				polyline.Fill = wLHiBYLokaO(d1mqMaiJbM6qrSB65uM5_0.Layer, d1mqMaiJbM6qrSB65uM5_0.IsSymbol);
			}
		}
		((Panel)PreviewCanvas).Children.Add(polyline);
	}

	private void j9QiGLC36Fv(MongDonShopPrimitive d1mqMaiJbM6qrSB65uM5_0)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Point val = YxTiBukKh7h(d1mqMaiJbM6qrSB65uM5_0.X1, d1mqMaiJbM6qrSB65uM5_0.Y1);
		double num = Math.Max(2.2, d1mqMaiJbM6qrSB65uM5_0.Radius * UX7iGNDdA2O);
		Ellipse ellipse = new Ellipse
		{
			Width = num * 2.0,
			Height = num * 2.0,
			Stroke = wLHiBYLokaO(d1mqMaiJbM6qrSB65uM5_0.Layer, d1mqMaiJbM6qrSB65uM5_0.IsSymbol),
			StrokeThickness = Math.Max(1.0, d1mqMaiJbM6qrSB65uM5_0.StrokeThickness)
		};
		if (!string.IsNullOrEmpty(d1mqMaiJbM6qrSB65uM5_0.FillColor))
		{
			ellipse.Fill = wLHiBYLokaO(d1mqMaiJbM6qrSB65uM5_0.Layer, d1mqMaiJbM6qrSB65uM5_0.IsSymbol);
		}
		Canvas.SetLeft(ellipse, val.X - num);
		Canvas.SetTop(ellipse, val.Y - num);
		((Panel)PreviewCanvas).Children.Add(ellipse);
	}

	private void FhoiGCujy83(MongDonShopPrimitive d1mqMaiJbM6qrSB65uM5_0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrWhiteSpace(d1mqMaiJbM6qrSB65uM5_0.Text))
		{
			return;
		}
		Point val = YxTiBukKh7h(d1mqMaiJbM6qrSB65uM5_0.X1, d1mqMaiJbM6qrSB65uM5_0.Y1);
		double fontSize = Math.Max(9.0, Math.Min(26.0, d1mqMaiJbM6qrSB65uM5_0.TextHeight * UX7iGNDdA2O));
		bool flag = d1mqMaiJbM6qrSB65uM5_0.Underline || d1mqMaiJbM6qrSB65uM5_0.Text.StartsWith("CHI TIẾT", StringComparison.OrdinalIgnoreCase) || d1mqMaiJbM6qrSB65uM5_0.Text.StartsWith("MẶT CẮT", StringComparison.OrdinalIgnoreCase);
		TextBlock textBlock = new TextBlock
		{
			Text = d1mqMaiJbM6qrSB65uM5_0.Text,
			FontSize = fontSize,
			FontWeight = (flag ? FontWeights.Bold : FontWeights.SemiBold),
			Foreground = ((!flag) ? wLHiBYLokaO(d1mqMaiJbM6qrSB65uM5_0.Layer, d1mqMaiJbM6qrSB65uM5_0.IsSymbol) : FMNiG2d1LQs)
		};
		if (d1mqMaiJbM6qrSB65uM5_0.Underline)
		{
			textBlock.TextDecorations = TextDecorations.Underline;
		}
		textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
		Size desiredSize = textBlock.DesiredSize;
		double length = val.X;
		if (d1mqMaiJbM6qrSB65uM5_0.Justify != 1)
		{
			if (d1mqMaiJbM6qrSB65uM5_0.Justify == 2)
			{
				length = val.X - desiredSize.Width;
			}
		}
		else
		{
			length = val.X - desiredSize.Width * 0.5;
		}
		double length2 = val.Y - desiredSize.Height * 0.55;
		if (!(Math.Abs(d1mqMaiJbM6qrSB65uM5_0.RotationDeg) <= 0.5))
		{
			textBlock.RenderTransformOrigin = new Point(0.5, 0.5);
			textBlock.RenderTransform = new RotateTransform(0.0 - d1mqMaiJbM6qrSB65uM5_0.RotationDeg);
		}
		Canvas.SetLeft(textBlock, length);
		Canvas.SetTop(textBlock, length2);
		((Panel)PreviewCanvas).Children.Add(textBlock);
	}

	private void og2iGixI4Lc(MongDonShopPrimitive d1mqMaiJbM6qrSB65uM5_0)
	{
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		Size desiredSize;
		if (Math.Abs(d1mqMaiJbM6qrSB65uM5_0.X2 - d1mqMaiJbM6qrSB65uM5_0.X1) >= Math.Abs(d1mqMaiJbM6qrSB65uM5_0.Y2 - d1mqMaiJbM6qrSB65uM5_0.Y1))
		{
			double y = d1mqMaiJbM6qrSB65uM5_0.Y3;
			Point val = YxTiBukKh7h(d1mqMaiJbM6qrSB65uM5_0.X1, d1mqMaiJbM6qrSB65uM5_0.Y1);
			Point val2 = YxTiBukKh7h(d1mqMaiJbM6qrSB65uM5_0.X2, d1mqMaiJbM6qrSB65uM5_0.Y2);
			Point point_ = YxTiBukKh7h(d1mqMaiJbM6qrSB65uM5_0.X1, y);
			Point point_2 = YxTiBukKh7h(d1mqMaiJbM6qrSB65uM5_0.X2, y);
			((Panel)PreviewCanvas).Children.Add(new Line
			{
				X1 = val.X,
				Y1 = val.Y,
				X2 = point_.X,
				Y2 = point_.Y,
				Stroke = kOuiGrqyga1,
				StrokeThickness = 0.85
			});
			((Panel)PreviewCanvas).Children.Add(new Line
			{
				X1 = val2.X,
				Y1 = val2.Y,
				X2 = point_2.X,
				Y2 = point_2.Y,
				Stroke = kOuiGrqyga1,
				StrokeThickness = 0.85
			});
			((Panel)PreviewCanvas).Children.Add(new Line
			{
				X1 = point_.X,
				Y1 = point_.Y,
				X2 = point_2.X,
				Y2 = point_2.Y,
				Stroke = kOuiGrqyga1,
				StrokeThickness = 1.0
			});
			oy9iGe6ZmEa(point_);
			oy9iGe6ZmEa(point_2);
			string text = ((!string.IsNullOrWhiteSpace(d1mqMaiJbM6qrSB65uM5_0.Text)) ? d1mqMaiJbM6qrSB65uM5_0.Text : Math.Round(Math.Abs(d1mqMaiJbM6qrSB65uM5_0.X2 - d1mqMaiJbM6qrSB65uM5_0.X1)).ToString(CultureInfo.InvariantCulture));
			TextBlock textBlock = new TextBlock
			{
				Text = text,
				FontSize = Math.Max(8.5, Math.Min(15.0, 42.0 * UX7iGNDdA2O)),
				Foreground = EyciG0EE1SY,
				FontWeight = FontWeights.SemiBold
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double num = 0.5 * (point_.X + point_2.X);
			desiredSize = textBlock.DesiredSize;
			Canvas.SetLeft(textBlock, num - desiredSize.Width * 0.5);
			double y2 = point_.Y;
			desiredSize = textBlock.DesiredSize;
			Canvas.SetTop(textBlock, y2 - desiredSize.Height - 1.0);
			((Panel)PreviewCanvas).Children.Add(textBlock);
		}
		else
		{
			double x = d1mqMaiJbM6qrSB65uM5_0.X3;
			Point val3 = YxTiBukKh7h(d1mqMaiJbM6qrSB65uM5_0.X1, d1mqMaiJbM6qrSB65uM5_0.Y1);
			Point val4 = YxTiBukKh7h(d1mqMaiJbM6qrSB65uM5_0.X2, d1mqMaiJbM6qrSB65uM5_0.Y2);
			Point point_3 = YxTiBukKh7h(x, d1mqMaiJbM6qrSB65uM5_0.Y1);
			Point point_4 = YxTiBukKh7h(x, d1mqMaiJbM6qrSB65uM5_0.Y2);
			((Panel)PreviewCanvas).Children.Add(new Line
			{
				X1 = val3.X,
				Y1 = val3.Y,
				X2 = point_3.X,
				Y2 = point_3.Y,
				Stroke = kOuiGrqyga1,
				StrokeThickness = 0.85
			});
			((Panel)PreviewCanvas).Children.Add(new Line
			{
				X1 = val4.X,
				Y1 = val4.Y,
				X2 = point_4.X,
				Y2 = point_4.Y,
				Stroke = kOuiGrqyga1,
				StrokeThickness = 0.85
			});
			((Panel)PreviewCanvas).Children.Add(new Line
			{
				X1 = point_3.X,
				Y1 = point_3.Y,
				X2 = point_4.X,
				Y2 = point_4.Y,
				Stroke = kOuiGrqyga1,
				StrokeThickness = 1.0
			});
			oy9iGe6ZmEa(point_3);
			oy9iGe6ZmEa(point_4);
			string text2 = ((!string.IsNullOrWhiteSpace(d1mqMaiJbM6qrSB65uM5_0.Text)) ? d1mqMaiJbM6qrSB65uM5_0.Text : Math.Round(Math.Abs(d1mqMaiJbM6qrSB65uM5_0.Y2 - d1mqMaiJbM6qrSB65uM5_0.Y1)).ToString(CultureInfo.InvariantCulture));
			TextBlock textBlock2 = new TextBlock
			{
				Text = text2,
				FontSize = Math.Max(8.5, Math.Min(15.0, 42.0 * UX7iGNDdA2O)),
				Foreground = EyciG0EE1SY,
				FontWeight = FontWeights.SemiBold,
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = new RotateTransform(-90.0)
			};
			textBlock2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			double x2 = point_3.X;
			desiredSize = textBlock2.DesiredSize;
			Canvas.SetLeft(textBlock2, x2 - desiredSize.Width * 0.5 - 9.0);
			double num2 = 0.5 * (point_3.Y + point_4.Y);
			desiredSize = textBlock2.DesiredSize;
			Canvas.SetTop(textBlock2, num2 - desiredSize.Height * 0.5);
			((Panel)PreviewCanvas).Children.Add(textBlock2);
		}
	}

	private void oy9iGe6ZmEa(Point point_1)
	{
		double num = Math.Max(3.0, Math.Min(6.5, 22.0 * UX7iGNDdA2O));
		((Panel)PreviewCanvas).Children.Add(new Line
		{
			X1 = point_1.X - num,
			Y1 = point_1.Y + num,
			X2 = point_1.X + num,
			Y2 = point_1.Y - num,
			Stroke = fX7iGXECGRn,
			StrokeThickness = 1.6
		});
	}

	private void EDPiGlsjcjm(MongDonShopPrimitive d1mqMaiJbM6qrSB65uM5_0)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03af: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0545: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		Point value = YxTiBukKh7h(d1mqMaiJbM6qrSB65uM5_0.X1, d1mqMaiJbM6qrSB65uM5_0.Y1);
		double num = Math.Max(8.0, Math.Min(18.0, 62.0 * UX7iGNDdA2O));
		Size desiredSize;
		if (string.Equals(d1mqMaiJbM6qrSB65uM5_0.BlockName, "RebarCallout", StringComparison.OrdinalIgnoreCase) || string.Equals(d1mqMaiJbM6qrSB65uM5_0.BlockName, "GridBubble", StringComparison.OrdinalIgnoreCase))
		{
			bool flag = string.Equals(d1mqMaiJbM6qrSB65uM5_0.BlockName, "GridBubble", StringComparison.OrdinalIgnoreCase);
			Brush brush = ((!flag) ? cM1iGy0MGHq : bSJiGfKdyWT);
			Ellipse element = new Ellipse
			{
				Width = num * 2.0,
				Height = num * 2.0,
				Stroke = brush,
				StrokeThickness = 1.3,
				Fill = new SolidColorBrush(Color.FromArgb(210, 17, 19, 24))
			};
			Canvas.SetLeft(element, value.X - num);
			Canvas.SetTop(element, value.Y - num);
			((Panel)PreviewCanvas).Children.Add(element);
			string value2 = "";
			if (d1mqMaiJbM6qrSB65uM5_0.BlockAttrs != null && !d1mqMaiJbM6qrSB65uM5_0.BlockAttrs.TryGetValue("SH", out value2))
			{
				d1mqMaiJbM6qrSB65uM5_0.BlockAttrs.TryGetValue("TEN_TRUC", out value2);
			}
			if (!string.IsNullOrWhiteSpace(value2))
			{
				TextBlock textBlock = new TextBlock
				{
					Text = value2,
					FontSize = Math.Max(8.5, num * 0.92),
					FontWeight = FontWeights.Bold,
					Foreground = brush
				};
				textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				double x = value.X;
				desiredSize = textBlock.DesiredSize;
				Canvas.SetLeft(textBlock, x - desiredSize.Width * 0.5);
				double y = value.Y;
				desiredSize = textBlock.DesiredSize;
				Canvas.SetTop(textBlock, y - desiredSize.Height * 0.52);
				((Panel)PreviewCanvas).Children.Add(textBlock);
			}
			if (!flag && d1mqMaiJbM6qrSB65uM5_0.BlockAttrs != null && d1mqMaiJbM6qrSB65uM5_0.BlockAttrs.TryGetValue("DK", out var value3) && !string.IsNullOrWhiteSpace(value3))
			{
				TextBlock textBlock2 = new TextBlock
				{
					Text = value3,
					FontSize = Math.Max(9.0, num * 0.95),
					FontWeight = FontWeights.SemiBold,
					Foreground = EyciG0EE1SY
				};
				textBlock2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				Canvas.SetLeft(textBlock2, value.X + num + 4.0);
				double y2 = value.Y;
				desiredSize = textBlock2.DesiredSize;
				Canvas.SetTop(textBlock2, y2 - desiredSize.Height * 0.52);
				((Panel)PreviewCanvas).Children.Add(textBlock2);
			}
		}
		else if (string.Equals(d1mqMaiJbM6qrSB65uM5_0.BlockName, "ElevationMarker", StringComparison.OrdinalIgnoreCase))
		{
			string value4 = "";
			if (d1mqMaiJbM6qrSB65uM5_0.BlockAttrs != null)
			{
				d1mqMaiJbM6qrSB65uM5_0.BlockAttrs.TryGetValue("CAODO", out value4);
			}
			double num2 = Math.Max(6.0, 42.0 * UX7iGNDdA2O);
			Polyline polyline = new Polyline
			{
				Stroke = kOuiGrqyga1,
				StrokeThickness = 1.2
			};
			polyline.Points.Add(value);
			polyline.Points.Add(new Point(value.X - num2, value.Y - num2));
			polyline.Points.Add(new Point(value.X + num2, value.Y - num2));
			polyline.Points.Add(value);
			((Panel)PreviewCanvas).Children.Add(polyline);
			((Panel)PreviewCanvas).Children.Add(new Line
			{
				X1 = value.X - num2,
				Y1 = value.Y - num2,
				X2 = value.X + num2 * 3.6,
				Y2 = value.Y - num2,
				Stroke = kOuiGrqyga1,
				StrokeThickness = 1.1
			});
			if (!string.IsNullOrWhiteSpace(value4))
			{
				TextBlock textBlock3 = new TextBlock
				{
					Text = value4,
					FontSize = Math.Max(8.5, Math.Min(14.0, 40.0 * UX7iGNDdA2O)),
					FontWeight = FontWeights.SemiBold,
					Foreground = EyciG0EE1SY
				};
				textBlock3.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
				Canvas.SetLeft(textBlock3, value.X + num2 * 0.3);
				double num3 = value.Y - num2;
				desiredSize = textBlock3.DesiredSize;
				Canvas.SetTop(textBlock3, num3 - desiredSize.Height - 1.0);
				((Panel)PreviewCanvas).Children.Add(textBlock3);
			}
		}
	}


	static McnMongDonWindow()
	{
		RNYiGhECL6N = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromRgb(226, 232, 240)));
		Xd9iGw6ybB9 = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromRgb(148, 163, 184)));
		edGiGQ4lhkc = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromRgb(byte.MaxValue, 59, 48)));
		LZoiG6Inr4N = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromRgb(251, 191, 36)));
		kOuiGrqyga1 = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromRgb(203, 213, 225)));
		fX7iGXECGRn = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromRgb(226, 232, 240)));
		EyciG0EE1SY = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromRgb(226, 232, 240)));
		FMNiG2d1LQs = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromRgb(74, 222, 128)));
		bSJiGfKdyWT = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromRgb(100, 116, 139)));
		XCfiGIXgpkd = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromArgb(145, 100, 116, 139)));
		cM1iGy0MGHq = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromRgb(250, 204, 21)));
		hhHiGS6y273 = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromRgb(34, 211, 238)));
		trTiGWP6HQR = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromArgb(24, 34, 211, 238)));
		TEdiG8p7bw3 = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromRgb(56, 189, 248)));
		VJOiG50lnrX = LKSiBI0hLoR((Freezable)(object)new SolidColorBrush(Color.FromArgb(228, 17, 24, 39)));
	}

	[CompilerGenerated]
	private void g7tiGMF6Vqt(bool bool_3)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			if (bool_3)
			{
				Show();
				Activate();
			}
			else
			{
				Hide();
			}
		}));
	}

	[CompilerGenerated]
	private void f8NiG9NywDF()
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			if (euEiGj8k8SU == null || euEiGj8k8SU.PreviewMode == XLCiGG2JhEK)
			{
				AnliBd8JIRn();
			}
			else
			{
				XLCiGG2JhEK = euEiGj8k8SU.PreviewMode;
				XeiiGb8wSUH = MongDonDragTarget.None;
				FKuiGB3v1oX = 0;
				blCiBg637Gh();
			}
		}));
	}

	[CompilerGenerated]
	private void BqqiGxlnZWS()
	{
		if (euEiGj8k8SU == null || euEiGj8k8SU.PreviewMode == XLCiGG2JhEK)
		{
			AnliBd8JIRn();
			return;
		}
		XLCiGG2JhEK = euEiGj8k8SU.PreviewMode;
		XeiiGb8wSUH = MongDonDragTarget.None;
		FKuiGB3v1oX = 0;
		blCiBg637Gh();
	}

	[CompilerGenerated]
	private void RiliGmualgK(object sender, RoutedEventArgs e)
	{
		blCiBg637Gh();
	}

	internal static bool nugB1iQn0VM97sbkJnn6()
	{
		return KSlxy7QnXCub3gbfukU3 == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.BoredPile;

public partial class BoredPileDetailingWindow : BaseWindow, IComponentConnector
{
	private readonly object KBmCgkjRO1r;

	private Point NlkCgAWYn2q;

	private Point BHuCgFE7qK6;

	private bool Q7nCgYeVuOv;

	private bool QmdCgd7ulPU;

	private bool yYLCgtXbh6J;

	private static object KDGpX0wd62S1S83Sc0iG;

	public BoredPileDetailingWindow(BoredPileDetailingViewModel boredPileDetailingViewModel_0)
	{
		InitializeComponent();
		KBmCgkjRO1r = boredPileDetailingViewModel_0 ?? throw new ArgumentNullException("viewModel");
		DataContext = KBmCgkjRO1r;
		Loaded += Window_Loaded;
		SizeChanged += gbGCg8hUxho;
		((FrameworkElement)ViewBorder).SizeChanged += j1jCgWTcxF6;
		((ObservableObject)KBmCgkjRO1r).PropertyChanged += UhECg5Ks67b;
	}

	protected override void OnClosed(EventArgs e)
	{
		((ObservableObject)KBmCgkjRO1r).PropertyChanged -= UhECg5Ks67b;
		base.OnClosed(e);
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(TNrCgE9vxuj), (DispatcherPriority)6, Array.Empty<object>());
	}

	private void j1jCgWTcxF6(object sender, SizeChangedEventArgs e)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (QmdCgd7ulPU)
		{
			return;
		}
		Size newSize = e.NewSize;
		if (newSize.Width > 10.0)
		{
			newSize = e.NewSize;
			if (newSize.Height > 10.0)
			{
				((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(TNrCgE9vxuj), (DispatcherPriority)7, Array.Empty<object>());
			}
		}
	}

	private void gbGCg8hUxho(object sender, SizeChangedEventArgs e)
	{
		if (!QmdCgd7ulPU && IsLoaded)
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(TNrCgE9vxuj), (DispatcherPriority)4, Array.Empty<object>());
		}
	}

	private void UhECg5Ks67b(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedPile")
		{
			QmdCgd7ulPU = false;
		}
		if (!(e.PropertyName == "ElevationScene"))
		{
			return;
		}
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			if (QmdCgd7ulPU)
			{
				((BoredPileDetailingViewModel)KBmCgkjRO1r).ElevationScene?.rx5COaAgndF(CanvasScaleTransform.ScaleX);
			}
			else
			{
				TNrCgE9vxuj();
			}
		}), (DispatcherPriority)7, Array.Empty<object>());
	}

	private void p8HCguOpyQp(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)ViewBorder);
		NvjCgKqqtwf(position, (e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		e.Handled = true;
	}

	private void Ou4Cg18sLOt(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Q7nCgYeVuOv = true;
		BHuCgFE7qK6 = e.GetPosition((IInputElement)ViewBorder);
		NlkCgAWYn2q = BHuCgFE7qK6;
		((UIElement)ViewBorder).CaptureMouse();
		Cursor = Cursors.Hand;
		e.Handled = true;
	}

	private void MacCg70inPa(object sender, MouseEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (Q7nCgYeVuOv)
		{
			Point position = e.GetPosition((IInputElement)ViewBorder);
			Vector val = position - NlkCgAWYn2q;
			AtaCgpTgeF0.X += val.X;
			AtaCgpTgeF0.Y += val.Y;
			NlkCgAWYn2q = position;
			QmdCgd7ulPU = true;
		}
	}

	private void ph3CgO4f0Cu(object sender, MouseButtonEventArgs e)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Invalid comparison between Unknown and I4
		if (!Q7nCgYeVuOv)
		{
			return;
		}
		Q7nCgYeVuOv = false;
		((UIElement)ViewBorder).ReleaseMouseCapture();
		Cursor = Cursors.Arrow;
		Point position = e.GetPosition((IInputElement)ViewBorder);
		Vector val = position - BHuCgFE7qK6;
		if (val.Length < 3.0)
		{
			double num = Math.Max(0.001, CanvasScaleTransform.ScaleX);
			double num2 = (position.X - AtaCgpTgeF0.X) / num;
			double num3 = (position.Y - AtaCgpTgeF0.Y) / num;
			if ((Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2 && (num2 < 80.0 || !(num2 <= 200.0) || !(num3 >= 70.0) || !(num3 <= 860.0)))
			{
				((BoredPileDetailingViewModel)KBmCgkjRO1r).tAJCqxOM2hs(num2, num3, num);
			}
			else
			{
				((BoredPileDetailingViewModel)KBmCgkjRO1r).VdFCqmtmQaF(num3);
			}
		}
		e.Handled = true;
	}

	private void oijCgqo6h9Y(object sender, RoutedEventArgs e)
	{
		QmdCgd7ulPU = false;
		TNrCgE9vxuj();
	}

	private void E53Cgg6ny8Y(object sender, RoutedEventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		NvjCgKqqtwf(new Point(((FrameworkElement)ViewBorder).ActualWidth / 2.0, ((FrameworkElement)ViewBorder).ActualHeight / 2.0), 1.2);
	}

	private void rttCgan4vnW(object sender, RoutedEventArgs e)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		NvjCgKqqtwf(new Point(((FrameworkElement)ViewBorder).ActualWidth / 2.0, ((FrameworkElement)ViewBorder).ActualHeight / 2.0), 5.0 / 6.0);
	}

	private void NvjCgKqqtwf(Point point_2, double double_0)
	{
		double num = Math.Max(0.001, CanvasScaleTransform.ScaleX);
		double num2 = Math.Max(0.15, Math.Min(12.0, num * double_0));
		if (Math.Abs(num2 - num) >= 0.0001)
		{
			double num3 = (point_2.X - AtaCgpTgeF0.X) / num;
			double num4 = (point_2.Y - AtaCgpTgeF0.Y) / num;
			CanvasScaleTransform.ScaleX = num2;
			CanvasScaleTransform.ScaleY = num2;
			AtaCgpTgeF0.X = point_2.X - num3 * num2;
			AtaCgpTgeF0.Y = point_2.Y - num4 * num2;
			((BoredPileDetailingViewModel)KBmCgkjRO1r).ElevationScene?.rx5COaAgndF(num2);
			QmdCgd7ulPU = true;
		}
	}

	private void TNrCgE9vxuj()
	{
		BoredPilePreviewScene boredPilePreviewScene2 = ((BoredPileDetailingViewModel)KBmCgkjRO1r)?.ElevationScene;
		if (boredPilePreviewScene2 != null && ((FrameworkElement)ViewBorder).ActualWidth > 10.0 && ((FrameworkElement)ViewBorder).ActualHeight > 10.0)
		{
			double num = Math.Max(1.0, ((FrameworkElement)ViewBorder).ActualWidth - 32.0);
			double val = Math.Min(val2: Math.Max(1.0, ((FrameworkElement)ViewBorder).ActualHeight - 32.0) / boredPilePreviewScene2.Height, val1: num / boredPilePreviewScene2.Width);
			val = Math.Max(0.15, Math.Min(12.0, val));
			CanvasScaleTransform.ScaleX = val;
			CanvasScaleTransform.ScaleY = val;
			AtaCgpTgeF0.X = (((FrameworkElement)ViewBorder).ActualWidth - boredPilePreviewScene2.Width * val) / 2.0;
			AtaCgpTgeF0.Y = (((FrameworkElement)ViewBorder).ActualHeight - boredPilePreviewScene2.Height * val) / 2.0;
			boredPilePreviewScene2.rx5COaAgndF(val);
		}
	}

	private void nt8Cg4glSmW(object sender, MouseButtonEventArgs e)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (((BoredPileDetailingViewModel)KBmCgkjRO1r)?.SectionScene == null || !(sender is FrameworkElement relativeTo))
		{
			return;
		}
		Point position = e.GetPosition(relativeTo);
		string K1tRj9OCuF7 = ((BoredPileDetailingViewModel)KBmCgkjRO1r).SectionScene.vVDCOKbCESH(position.X, position.Y, 15.0, 1.0);
		if (!string.IsNullOrEmpty(K1tRj9OCuF7))
		{
			BoredPileMainBarLayer boredPileMainBarLayer = ((BoredPileDetailingViewModel)KBmCgkjRO1r).Model?.MainBarLayers.FirstOrDefault((BoredPileMainBarLayer x) => x.Id == K1tRj9OCuF7);
			if (boredPileMainBarLayer != null)
			{
				((BoredPileDetailingViewModel)KBmCgkjRO1r).SelectedMainBarLayer = boredPileMainBarLayer;
				((BoredPileDetailingViewModel)KBmCgkjRO1r).CurrentMode = ((!boredPileMainBarLayer.IsBase) ? "Zones" : "Main");
			}
		}
	}


	[CompilerGenerated]
	private void xuMCgo4dT9t()
	{
		if (QmdCgd7ulPU)
		{
			((BoredPileDetailingViewModel)KBmCgkjRO1r).ElevationScene?.rx5COaAgndF(CanvasScaleTransform.ScaleX);
		}
		else
		{
			TNrCgE9vxuj();
		}
	}

	internal static bool WO75ufwdryUHjgrLXYr9()
	{
		return KDGpX0wd62S1S83Sc0iG == null;
	}
}

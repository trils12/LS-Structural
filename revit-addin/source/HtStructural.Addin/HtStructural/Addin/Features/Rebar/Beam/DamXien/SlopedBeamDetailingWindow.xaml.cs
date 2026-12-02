using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Beam;

namespace HtStructural.Addin.Features.Rebar.Beam.DamXien;

public partial class SlopedBeamDetailingWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private Point ta0sbglkZh8;

	private bool ul1sbaj98qs;

	private double mAdsbKCbJFB = 1.0;

	public static readonly DependencyProperty EJwsbE7ZVH2;

	private bool Fx5sb4gDOWM;

	private static object VXNHpLwlRNCrpNQqJueh;

	public double InverseScale
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(EJwsbE7ZVH2);
		}
		set
		{
			((DependencyObject)this).SetValue(EJwsbE7ZVH2, (object)value);
		}
	}

	public SlopedBeamDetailingWindow()
	{
		InitializeComponent();
		InverseScale = 1.0;
	}

	private void MrhsbIptMHv(object sender, MouseWheelEventArgs e)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (!(((UIElement)DrawingGrid).RenderTransform is MatrixTransform { Matrix: var matrix } matrixTransform))
		{
			return;
		}
		Point position = e.GetPosition((IInputElement)ViewBorder);
		double num = ((e.Delta > 0) ? 1.1 : 0.9);
		mAdsbKCbJFB *= num;
		if (mAdsbKCbJFB >= 0.1)
		{
			if (mAdsbKCbJFB <= 10.0)
			{
				InverseScale = 1.0 / mAdsbKCbJFB;
				matrix.ScaleAtPrepend(num, num, position.X, position.Y);
				matrixTransform.Matrix = matrix;
			}
			else
			{
				mAdsbKCbJFB = 10.0;
			}
		}
		else
		{
			mAdsbKCbJFB = 0.1;
		}
	}

	private void GNosby97iy0(object sender, MouseButtonEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (e.ClickCount != 2)
		{
			ul1sbaj98qs = true;
			ta0sbglkZh8 = e.GetPosition((IInputElement)ViewBorder);
			((UIElement)ViewBorder).CaptureMouse();
		}
		else
		{
			zCksb8xcHRM();
		}
	}

	private void hudsbSG6MfT(object sender, MouseButtonEventArgs e)
	{
		ul1sbaj98qs = false;
		((UIElement)ViewBorder).ReleaseMouseCapture();
	}

	private void QlasbWVMCeJ(object sender, MouseEventArgs e)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (ul1sbaj98qs && ((UIElement)DrawingGrid).RenderTransform is MatrixTransform matrixTransform)
		{
			Point position = e.GetPosition((IInputElement)ViewBorder);
			Vector val = position - ta0sbglkZh8;
			Matrix matrix = matrixTransform.Matrix;
			matrix.TranslatePrepend(val.X, val.Y);
			matrixTransform.Matrix = matrix;
			ta0sbglkZh8 = position;
		}
	}

	private void zCksb8xcHRM()
	{
		mAdsbKCbJFB = 1.0;
		InverseScale = 1.0;
		((UIElement)DrawingGrid).RenderTransform = new MatrixTransform();
	}

	private void OgCsb5EmZ7r(object sender, RoutedEventArgs e)
	{
		if (sender is TreeViewItem treeViewItem && DataContext is SlopedBeamDetailingViewModel slopedBeamDetailingViewModel)
		{
			if (!(treeViewItem.DataContext is SlopedBeamGroupNode slopedBeamGroupNode))
			{
				if (treeViewItem.DataContext is SlopedBeamSpanNode slopedBeamSpanNode2)
				{
					slopedBeamDetailingViewModel.Tx4HZEbDufV(slopedBeamSpanNode2.GroupIndex, slopedBeamSpanNode2.SpanIndex);
				}
			}
			else
			{
				slopedBeamDetailingViewModel.kP7HZK34CTJ(slopedBeamGroupNode.GroupIndex);
			}
		}
		e.Handled = true;
	}

	private void k4Rsbu4xyR9(object sender, RoutedEventArgs e)
	{
		if (DataContext is SlopedBeamDetailingViewModel slopedBeamDetailingViewModel)
		{
			slopedBeamDetailingViewModel.Uw0HZ4Twd9M();
		}
	}

	private void ba2sb1GyiEi(object sender, RoutedEventArgs e)
	{
		if (DataContext is SlopedBeamDetailingViewModel slopedBeamDetailingViewModel)
		{
			slopedBeamDetailingViewModel.uWBHZYltcA0();
		}
		DialogResult = true;
		Close();
	}

	private void t4isb7ZhUeG(object sender, SelectionChangedEventArgs e)
	{
	}

	private void BDMsbOyNlmO(object sender, RoutedEventArgs e)
	{
		if (DataContext is SlopedBeamDetailingViewModel slopedBeamDetailingViewModel)
		{
			IList selectedItems = ((ListBox)RebarListBox).SelectedItems;
			slopedBeamDetailingViewModel.d4SHZAmVkNa(selectedItems);
		}
	}

	private void wfWsbqX92ye(object sender, MouseButtonEventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (DataContext is SlopedBeamDetailingViewModel slopedBeamDetailingViewModel)
		{
			Point position = e.GetPosition((IInputElement)SectionCanvas);
			slopedBeamDetailingViewModel.wQgHZF7FWBH(position.X, position.Y);
		}
	}


	static SlopedBeamDetailingWindow()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		EJwsbE7ZVH2 = DependencyProperty.Register("InverseScale", typeof(double), typeof(SlopedBeamDetailingWindow), new PropertyMetadata((object)1.0));
	}

	internal static bool iFjcgbwlJFqGnIHuEBZR()
	{
		return VXNHpLwlRNCrpNQqJueh == null;
	}
}

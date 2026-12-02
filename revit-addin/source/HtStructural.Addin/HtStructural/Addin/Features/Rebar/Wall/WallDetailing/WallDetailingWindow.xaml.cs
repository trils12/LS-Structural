using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Wall.WallDetailing;

public partial class WallDetailingWindow : BaseWindow, IComponentConnector
{
	private Point SlOsIAQRul7;

	private Point UOgsIFIFy6H;

	private bool dNtsIYJiL06;

	private bool mjOsIdRrax4;

	private List<Point> Ym4sIpXrBCX = new List<Point>();

	private List<Ellipse> SP2sItVKYBQ = new List<Ellipse>();

	private bool Hy4syV5pYUu;

	internal static object oGJUrVw9L70WLE0aijgF;

	public WallDetailingWindow()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		InitializeComponent();
		Loaded += Window_Loaded;
		DataContextChanged += u5MsIE0FELH;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		WallDetailingViewModel wallDetailingViewModel = DataContext as WallDetailingViewModel;
		if (wallDetailingViewModel == null || wallDetailingViewModel.Model.Stories.Count <= 0 || CanvasScaleTransform == null || qkisIzD35Cb == null)
		{
			if (qkisIzD35Cb != null)
			{
				qkisIzD35Cb.X = 100.0;
				qkisIzD35Cb.Y = 100.0;
			}
		}
		else
		{
			double num = 100.0;
			double num2 = 500.0;
			double num3 = 0.08;
			double num4 = 0.15;
			double num5 = 0.0;
			double num6 = 0.0;
			foreach (WallStory story in wallDetailingViewModel.Model.Stories)
			{
				num5 += story.Height * num3;
				double num7 = story.SectionH * num4;
				if (num7 > num6)
				{
					num6 = num7;
				}
			}
			double num8 = num - 100.0;
			double num9 = num2 - num5 - 50.0;
			double num10 = num + num6 + 50.0;
			double num11 = num2 + 50.0;
			double num12 = num10 - num8;
			double num13 = num11 - num9;
			double num14 = ((((FrameworkElement)ViewBorder).ActualWidth <= 0.0) ? 400.0 : ((FrameworkElement)ViewBorder).ActualWidth);
			double num15 = ((((FrameworkElement)ViewBorder).ActualHeight <= 0.0) ? 600.0 : ((FrameworkElement)ViewBorder).ActualHeight);
			double val = num14 / num12;
			double val2 = num15 / num13;
			double num16 = Math.Min(val, val2) * 0.9;
			double num17 = (num8 + num10) / 2.0;
			double num18 = (num9 + num11) / 2.0;
			CanvasScaleTransform.ScaleX = num16;
			CanvasScaleTransform.ScaleY = num16;
			qkisIzD35Cb.X = num14 / 2.0 - num17 * num16;
			qkisIzD35Cb.Y = num15 / 2.0 - num18 * num16;
		}
		if (wallDetailingViewModel != null)
		{
			wallDetailingViewModel.StartCanvasPickRequested += lRXsI5c1qdI;
			wallDetailingViewModel.RequestCloseWindow = (Action)Delegate.Combine(wallDetailingViewModel.RequestCloseWindow, (Action)(() =>
			{
				Close();
			}));
		}
		mFKsIoh7Fvk();
	}

	private void lRXsI5c1qdI()
	{
		mjOsIdRrax4 = true;
		Ym4sIpXrBCX.Clear();
		BXXsIupaV0o();
		((FrameworkElement)SectionBorder).Cursor = Cursors.Cross;
	}

	private void BXXsIupaV0o()
	{
		foreach (Ellipse item in SP2sItVKYBQ)
		{
			if (SectionCanvas != null && ((Panel)SectionCanvas).Children.Contains(item))
			{
				((Panel)SectionCanvas).Children.Remove(item);
			}
		}
		SP2sItVKYBQ.Clear();
	}

	private void KlNsI1NxVX5(object sender, MouseButtonEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (DataContext is WallDetailingViewModel wallDetailingViewModel)
		{
			Point position = e.GetPosition((IInputElement)SectionCanvas);
			wallDetailingViewModel.nuyUUVknroR(position.X, position.Y);
		}
	}

	private void kOHsI75Jdvc(object sender, MouseButtonEventArgs e)
	{
		if (mjOsIdRrax4)
		{
			mjOsIdRrax4 = false;
			Ym4sIpXrBCX.Clear();
			BXXsIupaV0o();
			((FrameworkElement)SectionBorder).Cursor = Cursors.Arrow;
		}
	}

	private void C3nsIOaJB4J(object sender, MouseWheelEventArgs e)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform translateTransform = qkisIzD35Cb;
		if (canvasScaleTransform != null && translateTransform != null)
		{
			double num = ((e.Delta > 0) ? 1.2 : (5.0 / 6.0));
			double num2 = canvasScaleTransform.ScaleX * num;
			if (num2 >= 0.05 && num2 <= 50.0)
			{
				Point position = e.GetPosition((IInputElement)ViewBorder);
				double num3 = (position.X - translateTransform.X) / canvasScaleTransform.ScaleX;
				double num4 = (position.Y - translateTransform.Y) / canvasScaleTransform.ScaleY;
				canvasScaleTransform.ScaleX = num2;
				canvasScaleTransform.ScaleY = num2;
				translateTransform.X = position.X - num3 * num2;
				translateTransform.Y = position.Y - num4 * num2;
				mFKsIoh7Fvk();
				e.Handled = true;
			}
		}
	}

	private void GEEsIqerU3a(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		dNtsIYJiL06 = true;
		UOgsIFIFy6H = e.GetPosition((IInputElement)ViewBorder);
		SlOsIAQRul7 = UOgsIFIFy6H;
		((UIElement)ViewBorder).CaptureMouse();
	}

	private void vNcsIgJ3MjU(object sender, MouseEventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (dNtsIYJiL06 && qkisIzD35Cb != null)
		{
			Point position = e.GetPosition((IInputElement)ViewBorder);
			Vector val = position - SlOsIAQRul7;
			qkisIzD35Cb.X += val.X;
			qkisIzD35Cb.Y += val.Y;
			SlOsIAQRul7 = position;
			mFKsIoh7Fvk();
		}
	}

	private void rt2sIajNtkV(object sender, MouseButtonEventArgs e)
	{
		dNtsIYJiL06 = false;
		((UIElement)ViewBorder).ReleaseMouseCapture();
	}

	private void vkOsIKwa9xU(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6 && sender is TextBox textBox)
		{
			textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
			Keyboard.ClearFocus();
			e.Handled = true;
		}
	}

	private void u5MsIE0FELH(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue is WallDetailingViewModel wallDetailingViewModel)
		{
			wallDetailingViewModel.PropertyChanged -= PlosI4QHay0;
		}
		if (e.NewValue is WallDetailingViewModel wallDetailingViewModel2)
		{
			wallDetailingViewModel2.PropertyChanged += PlosI4QHay0;
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(mFKsIoh7Fvk), (DispatcherPriority)6, Array.Empty<object>());
		}
	}

	private void PlosI4QHay0(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "TopAnchorTextBoxX" || e.PropertyName == "TopAnchorTextBoxY" || e.PropertyName == "DowelBendTextBoxX" || e.PropertyName == "DowelBendTextBoxY" || e.PropertyName == "FoundationHeightTextBoxX" || e.PropertyName == "FoundationHeightTextBoxY" || e.PropertyName == "IsTopAnchorTextBoxVisible" || e.PropertyName == "IsDowelBendTextBoxVisible" || e.PropertyName == "IsFoundationHeightTextBoxVisible")
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(mFKsIoh7Fvk), (DispatcherPriority)7, Array.Empty<object>());
		}
	}

	private void mFKsIoh7Fvk()
	{
		if (DataContext is WallDetailingViewModel wallDetailingViewModel && CanvasScaleTransform != null && qkisIzD35Cb != null)
		{
			double scaleX = CanvasScaleTransform.ScaleX;
			double x = qkisIzD35Cb.X;
			double y = qkisIzD35Cb.Y;
			if (wallDetailingViewModel.IsTopAnchorTextBoxVisible && TopAnchorTextBox != null)
			{
				Canvas.SetLeft((UIElement)TopAnchorTextBox, wallDetailingViewModel.TopAnchorTextBoxX * scaleX + x - 25.0);
				Canvas.SetTop((UIElement)TopAnchorTextBox, wallDetailingViewModel.TopAnchorTextBoxY * scaleX + y - 22.0);
			}
			if (wallDetailingViewModel.IsDowelBendTextBoxVisible && DowelBendTextBox != null)
			{
				Canvas.SetLeft((UIElement)DowelBendTextBox, wallDetailingViewModel.DowelBendTextBoxX * scaleX + x - 25.0);
				Canvas.SetTop((UIElement)DowelBendTextBox, wallDetailingViewModel.DowelBendTextBoxY * scaleX + y + 2.0);
			}
			if (wallDetailingViewModel.IsFoundationHeightTextBoxVisible && FoundationHeightTextBox != null)
			{
				Canvas.SetLeft((UIElement)FoundationHeightTextBox, wallDetailingViewModel.FoundationHeightTextBoxX * scaleX + x - 40.0);
				Canvas.SetTop((UIElement)FoundationHeightTextBox, wallDetailingViewModel.FoundationHeightTextBoxY * scaleX + y - 10.0);
			}
		}
	}


	[CompilerGenerated]
	private void mQ4sIkwjTHq()
	{
		Close();
	}

	internal static bool gfPWWpw9Crei7CADKIPy()
	{
		return oGJUrVw9L70WLE0aijgF == null;
	}
}

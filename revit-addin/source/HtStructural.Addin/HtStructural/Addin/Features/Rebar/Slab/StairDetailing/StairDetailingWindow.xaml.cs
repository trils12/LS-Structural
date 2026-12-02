using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

public partial class StairDetailingWindow : BaseWindow, IComponentConnector
{
	private Point u7RsfHT8MEH;

	private bool bG3sfUKWTVs;

	private bool noKsfCsBi3B;

	private static object WaWxJdwMAkAB5HqxLM2q;

	public StairDetailingWindow()
	{
		InitializeComponent();
		Loaded += CJVs2dwOGWJ;
		PreviewKeyDown += SqKs2YW9ZeA;
	}

	private void SqKs2YW9ZeA(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 13 && DataContext is StairDetailingViewModel stairDetailingViewModel2 && stairDetailingViewModel2.NhmHAajxLU7())
		{
			bG3sfUKWTVs = false;
			e.Handled = true;
		}
	}

	private void CJVs2dwOGWJ(object sender, RoutedEventArgs e)
	{
		((UIElement)SectionCanvas).Focusable = true;
		((FrameworkElement)SectionCanvas).FocusVisualStyle = null;
		((UIElement)SectionCanvas).PreviewMouseDown += (object obj, MouseButtonEventArgs e2) =>
		{
			((UIElement)SectionCanvas).Focus();
		};
		if (DataContext is StairDetailingViewModel stairDetailingViewModel2)
		{
			stairDetailingViewModel2.NtXHkORPFGs((Canvas)SectionCanvas, this);
		}
	}

	private void v2ns2pHBhht(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: string tag })
		{
			Stair3DView?.K7XiF08GpDe(tag);
		}
	}

	private void yYHs2t3xHHx(object sender, MouseWheelEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Point position = e.GetPosition((IInputElement)SectionCanvas);
		Matrix matrix = epBsfLexmb1.Matrix;
		double num = ((e.Delta <= 0) ? (930.0 / 1023.0) : 1.1);
		matrix.ScaleAt(num, num, position.X, position.Y);
		epBsfLexmb1.Matrix = matrix;
	}

	private void fO4s2znS1wT(object sender, MouseButtonEventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton != MouseButton.Middle)
		{
			return;
		}
		if (e.ClickCount != 2)
		{
			u7RsfHT8MEH = e.GetPosition(this);
			bG3sfUKWTVs = true;
			((UIElement)sender).CaptureMouse();
			e.Handled = true;
		}
		else
		{
			if (DataContext is StairDetailingViewModel { ResetViewCommand: { } resetViewCommand } stairDetailingViewModel2 && resetViewCommand.CanExecute(null))
			{
				stairDetailingViewModel2.ResetViewCommand.Execute(null);
			}
			e.Handled = true;
		}
	}

	private void cxOsfVKSoQc(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Left && DataContext is StairDetailingViewModel { IsCanvasDragging: not false } stairDetailingViewModel2)
		{
			stairDetailingViewModel2.MUNHAYJO2c8();
			e.Handled = true;
		}
		else if (e.ChangedButton == MouseButton.Middle && bG3sfUKWTVs)
		{
			bG3sfUKWTVs = false;
			((UIElement)sender).ReleaseMouseCapture();
			e.Handled = true;
		}
	}

	private void w9VsfnKp4j6(object sender, MouseEventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (DataContext is StairDetailingViewModel { IsCanvasDragging: not false } stairDetailingViewModel2)
		{
			stairDetailingViewModel2.sgNHAFbecX1(e.GetPosition((IInputElement)SectionCanvas), Keyboard.Modifiers);
		}
		else if (bG3sfUKWTVs)
		{
			if (e.MiddleButton == MouseButtonState.Pressed)
			{
				Point position = e.GetPosition(this);
				Matrix matrix = epBsfLexmb1.Matrix;
				matrix.Translate(position.X - u7RsfHT8MEH.X, position.Y - u7RsfHT8MEH.Y);
				epBsfLexmb1.Matrix = matrix;
				u7RsfHT8MEH = position;
			}
			else
			{
				bG3sfUKWTVs = false;
				((UIElement)sender).ReleaseMouseCapture();
			}
		}
	}


	[CompilerGenerated]
	private void h0qsfsdINyX(object sender, MouseButtonEventArgs e)
	{
		((UIElement)SectionCanvas).Focus();
	}

	internal static bool mMt0qgwMFMwpIZ5vPWyh()
	{
		return WaWxJdwMAkAB5HqxLM2q == null;
	}
}

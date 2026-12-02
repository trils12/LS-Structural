using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Beam.MainV2;

public partial class BeamQuickLayoutWindow : BaseWindow, IComponentConnector
{
	private bool Q0ksyWgWCXf;

	private static object hrn0X9w9jjSpomoF7sZx;

	public BeamQuickLayoutWindow()
	{
		InitializeComponent();
	}

	private void nLRsyyQSHWG(object sender, RoutedEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if (Keyboard.FocusedElement is UIElement uIElement)
		{
			uIElement.MoveFocus(new TraversalRequest((FocusNavigationDirection)0));
		}
	}

	private void qCmsySPRXb0(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (DataContext is BeamQuickLayoutViewModelV2 beamQuickLayoutViewModelV2)
		{
			beamQuickLayoutViewModelV2.ActiveSelectedItem = e.NewValue;
		}
	}


	internal static bool rEyBRrw9NoyTKthLht8F()
	{
		return hrn0X9w9jjSpomoF7sZx == null;
	}
}

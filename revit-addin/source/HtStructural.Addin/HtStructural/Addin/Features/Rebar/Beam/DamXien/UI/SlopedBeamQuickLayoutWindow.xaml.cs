using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Beam.DamXien.UI;

public partial class SlopedBeamQuickLayoutWindow : BaseWindow, IComponentConnector
{
	private bool cSjeNqnDFm9;

	internal static object gLWdrdQxTUEjJGuRnNbN;

	public SlopedBeamQuickLayoutWindow()
	{
		InitializeComponent();
	}

	private void a6WeNOROeB4(object sender, RoutedEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		if (Keyboard.FocusedElement is UIElement uIElement)
		{
			uIElement.MoveFocus(new TraversalRequest((FocusNavigationDirection)0));
		}
	}


	internal static bool eiDyB9Qx3ZhKWs00EEBb()
	{
		return gLWdrdQxTUEjJGuRnNbN == null;
	}
}

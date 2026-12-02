using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace HtStructural.Addin.Features.Modeling.HtSteel.UI.Controls;

public partial class HtSteelInspectorPanel : UserControl, IComponentConnector
{
	private bool NjnMG9c91Nt;

	internal static object eHODoHQ8IgjWAbjNQOdX;

	public HtSteelInspectorPanel()
	{
		InitializeComponent();
	}

	private void F4mMGlsAOga(object sender, KeyboardFocusChangedEventArgs e)
	{
		string highlight = ((e.NewFocus as FrameworkElement)?.Tag as string) ?? string.Empty;
		CompPreviewView.Highlight = highlight;
	}

	private void PUlMGMQ9OlO(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (!((UIElement)CompFieldsHost).IsKeyboardFocusWithin)
		{
			CompPreviewView.Highlight = string.Empty;
		}
	}


	internal static bool Nl6JSJQ8y6iBic1UOaAu()
	{
		return eHODoHQ8IgjWAbjNQOdX == null;
	}
}

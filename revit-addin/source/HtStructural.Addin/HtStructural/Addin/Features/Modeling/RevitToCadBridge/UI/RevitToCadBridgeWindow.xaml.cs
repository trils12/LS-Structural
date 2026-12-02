using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.UI;

public partial class RevitToCadBridgeWindow : BaseWindow, IComponentConnector
{
	private readonly object ddAeGmB5Q2I;

	private bool GCBeGjrSE1r;

	internal static object m4BUBkQjhk3xH2Qe2gQ1;

	public RevitToCadBridgeWindow(RevitToCadBridgeViewModel revitToCadBridgeViewModel_0)
	{
		InitializeComponent();
		ddAeGmB5Q2I = revitToCadBridgeViewModel_0;
		DataContext = ddAeGmB5Q2I;
		if (ddAeGmB5Q2I != null)
		{
			((RevitToCadBridgeViewModel)ddAeGmB5Q2I).RequestClose = Close;
			((ObservableObject)ddAeGmB5Q2I).PropertyChanged += NQneG98MXSG;
		}
		Closed += (object? sender, EventArgs e) =>
		{
			if (ddAeGmB5Q2I != null)
			{
				((ObservableObject)ddAeGmB5Q2I).PropertyChanged -= NQneG98MXSG;
			}
		};
	}

	private void NQneG98MXSG(object sender, PropertyChangedEventArgs e)
	{
		if (e != null && e.PropertyName == "SyncLogText")
		{
			((TextBoxBase)LogTextBox)?.ScrollToEnd();
		}
	}


	[CompilerGenerated]
	private void UgveGxXtIig(object? sender, EventArgs e)
	{
		if (ddAeGmB5Q2I != null)
		{
			((ObservableObject)ddAeGmB5Q2I).PropertyChanged -= NQneG98MXSG;
		}
	}

	internal static bool W6wXaeQjwC5oOL7mUyTT()
	{
		return m4BUBkQjhk3xH2Qe2gQ1 == null;
	}
}

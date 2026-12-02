using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.UI.Controls;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.PierNumber;

public partial class PierNumberWindow : BaseWindow, IComponentConnector
{
	private bool dTImOfK6jMh;

	internal static object n8F3t46hP0JRgZF2RdEl;

	public PierNumberWindow()
	{
		PierNumberWindow zYUvERSWV5k = this;
		InitializeComponent();
		PierNumberViewModel VmjvEJuGxEN = new PierNumberViewModel();
		DataContext = VmjvEJuGxEN;
		ffDmO2UMUkI(VmjvEJuGxEN.IsConnected);
		VmjvEJuGxEN.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "IsConnected")
			{
				zYUvERSWV5k.ffDmO2UMUkI(VmjvEJuGxEN.IsConnected);
			}
		};
	}

	private void ffDmO2UMUkI(bool bool_2)
	{
		if (ConnectionDot != null)
		{
			((Shape)ConnectionDot).Fill = (bool_2 ? (UiThemeManager.Kk5MBJhYXl<SolidColorBrush>("SuccessBrush") ?? new SolidColorBrush(Colors.Green)) : (UiThemeManager.Kk5MBJhYXl<SolidColorBrush>("ErrorBrush") ?? new SolidColorBrush(Colors.Red)));
		}
	}


	internal static bool r8fy6i6hR16sVelg5FJO()
	{
		return n8F3t46hP0JRgZF2RdEl == null;
	}
}

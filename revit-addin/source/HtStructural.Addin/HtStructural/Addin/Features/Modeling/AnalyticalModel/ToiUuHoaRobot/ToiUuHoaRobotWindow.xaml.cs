using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ToiUuHoaRobot;

public partial class ToiUuHoaRobotWindow : BaseWindow, IComponentConnector
{
	private bool cL1xzcT7qtr;

	internal static object gTlKyg6PG3dT7r2KpHiB;

	public ToiUuHoaRobotWindow(ToiUuHoaRobotViewModel qg1j6lxpb6sJNTlImiw3_0)
	{
		InitializeComponent();
		DataContext = qg1j6lxpb6sJNTlImiw3_0;
		qg1j6lxpb6sJNTlImiw3_0.RequestClose += (object? sender, EventArgs e) =>
		{
			Close();
		};
	}

	private void uUoxzjUQicy(object sender, TextChangedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			textBox.ScrollToEnd();
		}
	}


	[CompilerGenerated]
	private void u45xzNCIESZ(object? sender, EventArgs e)
	{
		Close();
	}

	internal static bool nkrKan6PhmGNZw0MBWt5()
	{
		return gTlKyg6PG3dT7r2KpHiB == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ToiUuHoaEtabs;

public partial class ToiUuHoaEtabsWindow : BaseWindow, IComponentConnector
{
	private bool G0jmnSrBQiZ;

	internal static object tpSJ5T6PS08l79MQgM2w;

	public ToiUuHoaEtabsWindow(ToiUuHoaEtabsViewModel toiUuHoaEtabsViewModel_0)
	{
		InitializeComponent();
		DataContext = toiUuHoaEtabsViewModel_0;
		toiUuHoaEtabsViewModel_0.RequestClose += (object? sender, EventArgs e) =>
		{
			Close();
		};
	}

	private void J9VmnIgIN2b(object sender, TextChangedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			textBox.ScrollToEnd();
		}
	}


	[CompilerGenerated]
	private void nhOmnyV1Ump(object? sender, EventArgs e)
	{
		Close();
	}

	internal static bool SacIGo6PWZX2qXnsSMkm()
	{
		return tpSJ5T6PS08l79MQgM2w == null;
	}
}

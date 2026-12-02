using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

public partial class FloorRebarConfigWindow : BaseWindow, IComponentConnector
{
	private bool jPVeV9TcfD0;

	internal static object d8ZKdsQecnog5dQUXa0y;

	public FloorRebarConfigWindow(FloorRebarViewModel floorRebarViewModel_0)
	{
		InitializeComponent();
		DataContext = floorRebarViewModel_0;
	}

	private void HCOeVMSMQKa(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool PB9dGxQeT8wV47jrc9OQ()
	{
		return d8ZKdsQecnog5dQUXa0y == null;
	}
}

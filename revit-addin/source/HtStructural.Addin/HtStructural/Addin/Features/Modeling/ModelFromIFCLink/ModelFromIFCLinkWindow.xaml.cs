using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.ModelFromIFCLink;

public partial class ModelFromIFCLinkWindow : BaseWindow, IComponentConnector
{
	private bool u9Wlhe1UpGc;

	private static object z7uUJ6QQ9la2iXodtwFs;

	public ModelFromIFCLinkWindow(ModelFromIfcLinkViewModel modelFromIfcLinkViewModel_0)
	{
		InitializeComponent();
		DataContext = modelFromIfcLinkViewModel_0;
	}

	private void DVglhiNGL5C(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool aaaYUEQQxEEr5bslc1ul()
	{
		return z7uUJ6QQ9la2iXodtwFs == null;
	}
}

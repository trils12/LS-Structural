using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel.Views;

public partial class CadLayerMappingDialog : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private readonly CadLayerMappingViewModel MlmlXHhLyWJ;

	private bool sUxlXUJSXri;

	private static object XcFyKgQrnS8mv1SimWxH;

	public CadLayerMappingViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return MlmlXHhLyWJ;
		}
	}

	public CadLayerMappingDialog(CadLayerMappingViewModel cadLayerMappingViewModel_1)
	{
		InitializeComponent();
		MlmlXHhLyWJ = cadLayerMappingViewModel_1;
		DataContext = ViewModel;
	}

	private void q1ZlXnRiRy8(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void PdblXsp3NDx(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool GM1hNmQrsb6kxRlTHB95()
	{
		return XcFyKgQrnS8mv1SimWxH == null;
	}
}

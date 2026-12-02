using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Numbering.DanhSoTenMongGroup;

public partial class DanhSoTenMongGroupWindow : BaseWindow, IComponentConnector
{
	private bool XjRUQ7e2YUK;

	internal static object Ip0VwFwBeh8jl4Xfekcp;

	public DanhSoTenMongGroupWindow(DanhSoTenMongGroupViewModel danhSoTenMongGroupViewModel_0)
	{
		InitializeComponent();
		DataContext = danhSoTenMongGroupViewModel_0;
		if (danhSoTenMongGroupViewModel_0.CloseAction == null)
		{
			danhSoTenMongGroupViewModel_0.CloseAction = Close;
		}
	}


	internal static bool y9Bf48wBlsehrjtfugXF()
	{
		return Ip0VwFwBeh8jl4Xfekcp == null;
	}
}

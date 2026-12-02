using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Numbering.DanhSoTenDamGroup;

public partial class DanhSoTenDamGroupWindow : BaseWindow, IComponentConnector
{
	private bool u07U0mmyUYG;

	private static object t6yExMwGHyP6fO03tKPC;

	public DanhSoTenDamGroupWindow(DanhSoTenDamGroupViewModel danhSoTenDamGroupViewModel_0)
	{
		InitializeComponent();
		DataContext = danhSoTenDamGroupViewModel_0;
		danhSoTenDamGroupViewModel_0.CloseAction = () =>
		{
			if (((DispatcherObject)this).CheckAccess())
			{
				Close();
			}
			else
			{
				((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
				{
					Close();
				}));
			}
		};
	}


	[CompilerGenerated]
	private void yLnU09wYYER()
	{
		if (((DispatcherObject)this).CheckAccess())
		{
			Close();
			return;
		}
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			Close();
		}));
	}

	[CompilerGenerated]
	private void UoKU0xMYBFL()
	{
		Close();
	}

	internal static bool qO7OKlwGUkmhV5c9A6Rx()
	{
		return t6yExMwGHyP6fO03tKPC == null;
	}
}

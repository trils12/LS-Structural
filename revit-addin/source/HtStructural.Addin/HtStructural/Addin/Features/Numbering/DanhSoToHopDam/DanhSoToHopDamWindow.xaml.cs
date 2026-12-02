using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using System.Windows.Threading;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Numbering.DanhSoToHopDam;

public partial class DanhSoToHopDamWindow : BaseWindow, IComponentConnector
{
	private bool VtjUrtPLkga;

	internal static object SFELIlwByNfQZnA0llqa;

	public DanhSoToHopDamWindow(DanhSoToHopDamViewModel xvgviiU60dY1YgYPchC3_0)
	{
		InitializeComponent();
		DataContext = xvgviiU60dY1YgYPchC3_0;
		xvgviiU60dY1YgYPchC3_0.CloseAction = () =>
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
	private void P7WUrdgC0gR()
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
	private void KvQUrpBrY0v()
	{
		Close();
	}

	internal static bool iXPl1UwBSQeeL0qwLnSR()
	{
		return SFELIlwByNfQZnA0llqa == null;
	}
}

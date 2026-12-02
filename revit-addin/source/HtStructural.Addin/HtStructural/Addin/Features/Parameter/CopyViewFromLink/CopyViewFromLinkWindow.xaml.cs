using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Parameter.CopyViewFromLink;

public partial class CopyViewFromLinkWindow : BaseWindow, IComponentConnector
{
	private bool F7hInlnLkR;

	internal static object AfyhCth1gGvbTEQk9Pr6;

	public CopyViewFromLinkWindow(CopyViewFromLinkViewModel copyViewFromLinkViewModel_0)
	{
		InitializeComponent();
		DataContext = copyViewFromLinkViewModel_0;
	}


	internal static bool kVnxNeh1aatbl9DP5Pq6()
	{
		return AfyhCth1gGvbTEQk9Pr6 == null;
	}
}

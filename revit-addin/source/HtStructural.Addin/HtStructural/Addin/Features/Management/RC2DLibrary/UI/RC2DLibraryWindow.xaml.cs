using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

public partial class RC2DLibraryWindow : BaseWindow, IComponentConnector
{
	private readonly RC2DLibraryViewModel mESL2cpa2JT;

	private bool aS8L2T3RrbQ;

	private static object y59siSw5Hmck1rc2VN3T;

	public RC2DLibraryWindow(RC2DLibraryViewModel rC2DLibraryViewModel_1)
	{
		InitializeComponent();
		mESL2cpa2JT = rC2DLibraryViewModel_1;
		DataContext = rC2DLibraryViewModel_1;
		Closing += gKKL2Np32WT;
	}

	private void gKKL2Np32WT(object? sender, CancelEventArgs e)
	{
		if (mESL2cpa2JT.Busy)
		{
			e.Cancel = true;
			mESL2cpa2JT.Cancel();
		}
	}


	internal static bool qxCKyQw5UMq6YJwTt7gs()
	{
		return y59siSw5Hmck1rc2VN3T == null;
	}
}

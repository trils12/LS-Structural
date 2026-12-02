using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Foundation.CocVuong;

public partial class SquarePileDetailingWindow : BaseWindow, IComponentConnector
{
	private readonly SquarePileDetailingViewModel mYUiaZQ3aTq;

	private bool gG0iaPcLkXb;

	private static object fXA89JQLJutRckBEODHt;

	public SquarePileDetailingWindow(SquarePileDetailingViewModel squarePileDetailingViewModel_1)
	{
		InitializeComponent();
		mYUiaZQ3aTq = squarePileDetailingViewModel_1 ?? throw new ArgumentNullException("viewModel");
		DataContext = mYUiaZQ3aTq;
	}


	internal static bool mCSdMEQLD0Met0kENoNF()
	{
		return fXA89JQLJutRckBEODHt == null;
	}
}

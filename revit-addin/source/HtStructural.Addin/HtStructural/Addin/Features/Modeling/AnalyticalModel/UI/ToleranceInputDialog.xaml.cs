using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.UI;

public partial class ToleranceInputDialog : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private double eWjjdNrMSOi;

	[CompilerGenerated]
	private string SQbjdcJsqSq;

	[CompilerGenerated]
	private string mxAjdTxi2e5;

	private bool yI6jd30SmTk;

	private static object st5CRN61Y4Xh1cbSuvxI;

	public double ToleranceMm
	{
		[CompilerGenerated]
		get
		{
			return eWjjdNrMSOi;
		}
		[CompilerGenerated]
		set
		{
			eWjjdNrMSOi = value;
		}
	}

	public string WindowTitle
	{
		[CompilerGenerated]
		get
		{
			return SQbjdcJsqSq;
		}
		[CompilerGenerated]
		set
		{
			SQbjdcJsqSq = value;
		}
	}

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return mxAjdTxi2e5;
		}
		[CompilerGenerated]
		set
		{
			mxAjdTxi2e5 = value;
		}
	}

	public ToleranceInputDialog(string string_2, string string_3, double double_1)
	{
		InitializeComponent();
		WindowTitle = string_2;
		Description = string_3;
		ToleranceMm = double_1;
		DataContext = this;
	}

	private void gxMjdmMGlUM(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}

	private void UvxjdjNegpd(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool W4a1YT61dbfR11QACriQ()
	{
		return st5CRN61Y4Xh1cbSuvxI == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Setup.Management;

public partial class LicenseWarningWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private bool TQcsyCPSKXC;

	private bool pBPsyiuEebf;

	internal static object IrF8l7w9ee8SCHDcDsUq;

	public bool OpenLicenseManagerRequested
	{
		[CompilerGenerated]
		get
		{
			return TQcsyCPSKXC;
		}
		[CompilerGenerated]
		private set
		{
			TQcsyCPSKXC = value;
		}
	}

	public LicenseWarningWindow(string string_0)
	{
		InitializeComponent();
		MessageText.Text = "Lý do: " + string_0 + "\n\nVui lòng kiểm tra lại trạng thái hoặc gia hạn bản quyền.";
	}

	private void Pl5syHVvMqL(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void MP5syU7Ei6j(object sender, RoutedEventArgs e)
	{
		try
		{
			Process.Start("https://zalo.me/0914922502");
		}
		catch
		{
		}
		Close();
	}

	private void gVtsyLPwL2A(object sender, RoutedEventArgs e)
	{
		OpenLicenseManagerRequested = true;
		Close();
	}

	protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
	{
		base.OnMouseLeftButtonDown(e);
		DragMove();
	}


	internal static bool IlWZ0Ww9lXrjNd6YRRH7()
	{
		return IrF8l7w9ee8SCHDcDsUq == null;
	}
}

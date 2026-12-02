using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;

public partial class FoundationFamilyGuideWindow : BaseWindow, IComponentConnector
{
	private bool QfksXghNFFE;

	internal static object iX3GlXwMv8SqL4nocPME;

	public string DetectionInfo
	{
		get
		{
			return DetectionText.Text;
		}
		set
		{
			DetectionText.Text = (string.IsNullOrWhiteSpace(value) ? "Chưa có dữ liệu - hãy chọn 1 móng trong danh sách." : value);
		}
	}

	public FoundationFamilyGuideWindow()
	{
		InitializeComponent();
	}

	private void AF9sXq7usbB(object sender, RoutedEventArgs e)
	{
		Close();
	}


	internal static bool uKkeDhwMBqUvyD7bZqoH()
	{
		return iX3GlXwMv8SqL4nocPME == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Setup.HtMCP.Tools;

public partial class GenericMcpToolWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private readonly McpToolViewModel rk1CU4BDJDS;

	private bool JShCUoB8mpC;

	private static object jKeIU0wgfugdNmXy8O2c;

	public McpToolViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return rk1CU4BDJDS;
		}
	}

	public GenericMcpToolWindow(McpToolViewModel mcpToolViewModel_1)
	{
		rk1CU4BDJDS = mcpToolViewModel_1;
		DataContext = ViewModel;
		InitializeComponent();
	}

	private void w4mCUKurrLl(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void zp9CUEBUUxC(object sender, RoutedEventArgs e)
	{
		DialogResult = true;
		Close();
	}


	internal static bool QPCAbJwgI9M81TnkJ7Ln()
	{
		return jKeIU0wgfugdNmXy8O2c == null;
	}
}

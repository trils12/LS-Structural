using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Setup.Management;

public partial class InputDialog : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private string QvJ7ujA21l = string.Empty;

	private bool NMO714p9f5;

	private static object V4CZDBhOPkwuQBSIFVnc;

	public string ResponseText
	{
		[CompilerGenerated]
		get
		{
			return QvJ7ujA21l;
		}
		[CompilerGenerated]
		private set
		{
			QvJ7ujA21l = value;
		}
	}

	public InputDialog(string string_1, string string_2, string string_3 = "")
	{
		InitializeComponent();
		Title = string_1;
		((ContentControl)lblPrompt).Content = string_2;
		((TextBox)txtResponse).Text = string_3;
		((UIElement)txtResponse).Focus();
		((TextBoxBase)txtResponse).SelectAll();
	}

	private void BNI78j9hKg(object sender, RoutedEventArgs e)
	{
		ResponseText = ((TextBox)txtResponse).Text;
		DialogResult = true;
	}

	private void kFL755yCVI(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6)
		{
			BNI78j9hKg(sender, new RoutedEventArgs());
		}
	}


	internal static bool CCSpSHhORN4gq28QsXj4()
	{
		return V4CZDBhOPkwuQBSIFVnc == null;
	}
}

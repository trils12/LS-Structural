using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public partial class WorkItemEditDialog : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private string jlanNu4qhFs;

	[CompilerGenerated]
	private string I5wnN1Fyiqq;

	[CompilerGenerated]
	private string aq0nN7PY5M5;

	private readonly int HClnNOA1XKG;

	private readonly bool siunNqud9bh;

	private bool sAdnNgDIugV;

	internal static object WeSeHlhKGIkMWg5iCGL9;

	public string WorkCode
	{
		[CompilerGenerated]
		get
		{
			return jlanNu4qhFs;
		}
		[CompilerGenerated]
		set
		{
			jlanNu4qhFs = value;
		}
	}

	public string WorkItemName
	{
		[CompilerGenerated]
		get
		{
			return I5wnN1Fyiqq;
		}
		[CompilerGenerated]
		set
		{
			I5wnN1Fyiqq = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return aq0nN7PY5M5;
		}
		[CompilerGenerated]
		set
		{
			aq0nN7PY5M5 = value;
		}
	}

	public WorkItemEditDialog(int int_1, bool bool_3 = false)
	{
		HClnNOA1XKG = int_1;
		siunNqud9bh = bool_3;
		InitializeComponent();
		if (bool_3)
		{
			Title = "Sửa Đầu Mục";
		}
		else
		{
			Title = "Thêm Đầu Mục";
		}
		((UIElement)workItemNameTextBox).Focus();
	}

	private void WorkItemEditDialog_Loaded(object sender, RoutedEventArgs e)
	{
		if (siunNqud9bh)
		{
			((TextBox)workItemNameTextBox).Text = WorkItemName ?? string.Empty;
		}
	}

	private void sVKnN8Aoe3W(object sender, RoutedEventArgs e)
	{
		string text = ((TextBox)workItemNameTextBox).Text;
		object obj;
		if (text != null)
		{
			obj = text.Trim();
			if (obj != null)
			{
				goto IL_0017;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0017;
		IL_0017:
		WorkItemName = (string)obj;
		if (string.IsNullOrEmpty(WorkItemName))
		{
			MessageBox.Show(Strings.Common_Msg_PleaseEnterItemName, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else
		{
			DialogResult = true;
		}
	}

	private void Fw4nN5EFNwt(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}


	internal static bool drGfm1hKhbdlYi1IZj2V()
	{
		return WeSeHlhKGIkMWg5iCGL9 == null;
	}
}

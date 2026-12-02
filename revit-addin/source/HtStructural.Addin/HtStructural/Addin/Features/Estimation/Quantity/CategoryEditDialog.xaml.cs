using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public partial class CategoryEditDialog : BaseWindow, IComponentConnector
{
	private bool BftnxzxUvKn;

	private static object Dwn4hshaFTRyFAILAQwX;

	public string CategoryName
	{
		get
		{
			string text = ((TextBox)categoryNameTextBox).Text;
			object obj;
			if (text == null)
			{
				obj = null;
			}
			else
			{
				obj = text.Trim();
				if (obj != null)
				{
					goto IL_0020;
				}
			}
			obj = string.Empty;
			goto IL_0020;
			IL_0020:
			return (string)obj;
		}
		set
		{
			((TextBox)categoryNameTextBox).Text = value ?? string.Empty;
		}
	}

	public CategoryEditDialog()
	{
		InitializeComponent();
		((UIElement)categoryNameTextBox).Focus();
	}

	private void OVpnxplVX3k(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrEmpty(CategoryName))
		{
			MessageBox.Show(Strings.Common_Msg_PleaseEnterCategoryName, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else
		{
			DialogResult = true;
		}
	}

	private void JElnxtg291O(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
	}


	internal static bool QKrSYohaYqEDx5sy3IsF()
	{
		return Dwn4hshaFTRyFAILAQwX == null;
	}
}

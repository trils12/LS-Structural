using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Management.Family;

public partial class FamilyTypeSelectionWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private FamilySymbol dXmXe1nWoM;

	private bool T77XlA0Ery;

	internal static object I7qrGah1RdSaAcmd5LEp;

	public FamilySymbol SelectedSymbol
	{
		[CompilerGenerated]
		get
		{
			return dXmXe1nWoM;
		}
		[CompilerGenerated]
		private set
		{
			dXmXe1nWoM = value;
		}
	}

	public FamilyTypeSelectionWindow(List<FamilySymbol> list_0, string string_0)
	{
		InitializeComponent();
		Title = "Chọn Family Type để xóa - " + string_0;
		((ItemsControl)TypeListBox).ItemsSource = list_0.OrderBy((FamilySymbol s) => s.Name);
		if (list_0.Count > 0)
		{
			((Selector)TypeListBox).SelectedIndex = 0;
		}
	}

	private void REXXCAhijl(object sender, RoutedEventArgs e)
	{
		if (((Selector)TypeListBox).SelectedItem is FamilySymbol selectedSymbol)
		{
			SelectedSymbol = selectedSymbol;
			DialogResult = true;
			Close();
		}
		else
		{
			MessageBox.Show(Strings.Common_Msg_PleaseSelectFamilyType, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void COkXiFirhw(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool jw3uswh1JiyUkw2uEYpO()
	{
		return I7qrGah1RdSaAcmd5LEp == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotTCVN;

public partial class ExportSelectionWindow : BaseWindow, IComponentConnector
{
	private class Jwrohqvs5rm2RrxnrNKP
	{
		[CompilerGenerated]
		private string DvDvsuwaVjr;

		[CompilerGenerated]
		private CheckBox GTkvs1paU2u;

		private static object ua7T8mIVIjXNG18Tq8i6;

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return DvDvsuwaVjr;
			}
			[CompilerGenerated]
			set
			{
				DvDvsuwaVjr = value;
			}
		}

		public CheckBox CheckBoxControl
		{
			[CompilerGenerated]
			get
			{
				return GTkvs1paU2u;
			}
			[CompilerGenerated]
			set
			{
				GTkvs1paU2u = value;
			}
		}

		internal static bool sfBPcyIVyv1V4LRBLfU5()
		{
			return ua7T8mIVIjXNG18Tq8i6 == null;
		}
	}

	private readonly List<string> XCamNHu8btd;

	private readonly List<Jwrohqvs5rm2RrxnrNKP> APemNUA8fLn = new List<Jwrohqvs5rm2RrxnrNKP>();

	[CompilerGenerated]
	private List<string> XnemNL2EVfP;

	private bool JJpmNCoTnhR;

	private static object sVZwa36JK5Z3x33cZXmu;

	public List<string> SelectedLabels
	{
		[CompilerGenerated]
		get
		{
			return XnemNL2EVfP;
		}
		[CompilerGenerated]
		private set
		{
			XnemNL2EVfP = value;
		}
	}

	public ExportSelectionWindow(List<string> list_3)
	{
		XCamNHu8btd = list_3 ?? new List<string>();
		InitializeComponent();
		qI9mjFD4C01();
		uM9mjY5ciWI();
	}

	private void qI9mjFD4C01()
	{
		((Panel)ItemsStack).Children.Clear();
		APemNUA8fLn.Clear();
		foreach (string item in XCamNHu8btd)
		{
			CheckBox checkBox = new CheckBox
			{
				Content = item,
				IsChecked = true,
				Margin = new Thickness(0.0, 3.0, 0.0, 3.0)
			};
			checkBox.Checked += (object sender, RoutedEventArgs e) =>
			{
				uM9mjY5ciWI();
			};
			checkBox.Unchecked += (object sender, RoutedEventArgs e) =>
			{
				uM9mjY5ciWI();
			};
			((Panel)ItemsStack).Children.Add(checkBox);
			APemNUA8fLn.Add(new Jwrohqvs5rm2RrxnrNKP
			{
				Label = item,
				CheckBoxControl = checkBox
			});
		}
	}

	private void uM9mjY5ciWI()
	{
		if (SelectionFooter != null)
		{
			int value = Enumerable.Count(APemNUA8fLn, (Jwrohqvs5rm2RrxnrNKP i) => i.CheckBoxControl.IsChecked == true);
			SelectionFooter.StatusText = $"Đã chọn {value}/{APemNUA8fLn.Count} nhóm cột.";
		}
	}

	private void baXmjdkqbuE(object sender, TextChangedEventArgs e)
	{
		string value = (((TextBox)SearchBox).Text ?? "").Trim();
		foreach (Jwrohqvs5rm2RrxnrNKP item in APemNUA8fLn)
		{
			bool flag = string.IsNullOrEmpty(value) || item.Label.IndexOf(value, StringComparison.OrdinalIgnoreCase) >= 0;
			item.CheckBoxControl.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	private void Cm4mjp6gEy0(object sender, RoutedEventArgs e)
	{
		foreach (Jwrohqvs5rm2RrxnrNKP item in APemNUA8fLn)
		{
			if (item.CheckBoxControl.Visibility == Visibility.Visible)
			{
				item.CheckBoxControl.IsChecked = true;
			}
		}
		uM9mjY5ciWI();
	}

	private void j8Pmjtr7PyN(object sender, RoutedEventArgs e)
	{
		foreach (Jwrohqvs5rm2RrxnrNKP item in APemNUA8fLn)
		{
			if (item.CheckBoxControl.Visibility == Visibility.Visible)
			{
				item.CheckBoxControl.IsChecked = false;
			}
		}
		uM9mjY5ciWI();
	}

	private void y89mjzjKi2K(object sender, RoutedEventArgs e)
	{
		SelectedLabels = (from item in APemNUA8fLn
			where item.CheckBoxControl.IsChecked == true
			select item.Label).ToList();
		DialogResult = true;
		Close();
	}

	private void SHamNVql1Hg(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	[CompilerGenerated]
	private void xYUmNn1XM6L(object sender, RoutedEventArgs e)
	{
		uM9mjY5ciWI();
	}

	[CompilerGenerated]
	private void CramNs9nXdZ(object sender, RoutedEventArgs e)
	{
		uM9mjY5ciWI();
	}

	internal static bool tUvj9k6JE85G2EeM6da4()
	{
		return sVZwa36JK5Z3x33cZXmu == null;
	}
}

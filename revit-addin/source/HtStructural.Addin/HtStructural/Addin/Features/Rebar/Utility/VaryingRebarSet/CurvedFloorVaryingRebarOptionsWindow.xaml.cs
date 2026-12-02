using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Utility.VaryingRebarSet;

public partial class CurvedFloorVaryingRebarOptionsWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private RebarBarType PXdeHoPGswJ;

	[CompilerGenerated]
	private double PAneHkmpmUR;

	[CompilerGenerated]
	private double g7OeHAQ94Xb;

	[CompilerGenerated]
	private double N4NeHF6667Q;

	private bool vrSeHYpA5gM;

	private static object OCVeEUQlwryML8fvuet9;

	public RebarBarType SelectedBarType
	{
		[CompilerGenerated]
		get
		{
			return PXdeHoPGswJ;
		}
		[CompilerGenerated]
		private set
		{
			PXdeHoPGswJ = value;
		}
	}

	public double SpacingMillimeters
	{
		[CompilerGenerated]
		get
		{
			return PAneHkmpmUR;
		}
		[CompilerGenerated]
		private set
		{
			PAneHkmpmUR = value;
		}
	}

	public double TopCoverMillimeters
	{
		[CompilerGenerated]
		get
		{
			return g7OeHAQ94Xb;
		}
		[CompilerGenerated]
		private set
		{
			g7OeHAQ94Xb = value;
		}
	}

	public double SideCoverMillimeters
	{
		[CompilerGenerated]
		get
		{
			return N4NeHF6667Q;
		}
		[CompilerGenerated]
		private set
		{
			N4NeHF6667Q = value;
		}
	}

	public CurvedFloorVaryingRebarOptionsWindow(Document document_0)
	{
		InitializeComponent();
		List<RebarBarType> list = (from RebarBarType t in new FilteredElementCollector(document_0).OfClass(typeof(RebarBarType))
			orderby t.BarNominalDiameter, t.Name
			select t).ToList();
		((ItemsControl)BarTypeComboBox).ItemsSource = list;
		if (list.Count > 0)
		{
			((Selector)BarTypeComboBox).SelectedIndex = 0;
		}
	}

	private void xmleHgaY2xi(object sender, RoutedEventArgs e)
	{
		if (((Selector)BarTypeComboBox).SelectedItem is RebarBarType selectedBarType)
		{
			if (!CmweHKxn1la(SpacingTextBox.Text, out var double_) || !T1ueHEbLYVK(TopCoverTextBox.Text, out var double_2) || !T1ueHEbLYVK(SideCoverTextBox.Text, out var double_3))
			{
				MessageBox.Show("Khoảng cách phải lớn hơn 0; các lớp bảo vệ không được âm.", "Dữ liệu không hợp lệ", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			SelectedBarType = selectedBarType;
			SpacingMillimeters = double_;
			TopCoverMillimeters = double_2;
			SideCoverMillimeters = double_3;
			DialogResult = true;
			Close();
		}
		else
		{
			MessageBox.Show("Vui lòng chọn loại thép.", "Thiếu dữ liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void IKaeHaIAOKi(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private static bool CmweHKxn1la(string string_0, out double double_3)
	{
		if (!MW8eH4vZBDj(string_0, out double_3))
		{
			return false;
		}
		return double_3 > 0.0;
	}

	private static bool T1ueHEbLYVK(string string_0, out double double_3)
	{
		if (!MW8eH4vZBDj(string_0, out double_3))
		{
			return false;
		}
		return double_3 >= 0.0;
	}

	private static bool MW8eH4vZBDj(string string_0, out double double_3)
	{
		if (!double.TryParse(string_0, NumberStyles.Float, CultureInfo.CurrentCulture, out double_3))
		{
			return double.TryParse(string_0, NumberStyles.Float, CultureInfo.InvariantCulture, out double_3);
		}
		return true;
	}


	internal static bool hd6qunQlQlghVZsXfhMg()
	{
		return OCVeEUQlwryML8fvuet9 == null;
	}
}

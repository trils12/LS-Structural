using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.Beam.ReassignLevel;

public partial class ReassignLevelWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private Level Ga1l63g202C;

	private bool Rc1l6ZrZbmZ;

	internal static object S1lVNtQ6Qgxrgwimp7Sv;

	public Level SelectedLevel
	{
		[CompilerGenerated]
		get
		{
			return Ga1l63g202C;
		}
		[CompilerGenerated]
		private set
		{
			Ga1l63g202C = value;
		}
	}

	public ReassignLevelWindow(List<LevelOptionItem> list_0, int int_0, int int_1)
	{
		InitializeComponent();
		List<string> list = new List<string>();
		if (int_0 > 0)
		{
			list.Add($"Dầm: {int_0}");
		}
		if (int_1 > 0)
		{
			list.Add($"Sàn: {int_1}");
		}
		txtSummary.Text = $"Tổng: {int_0 + int_1} cấu kiện ({string.Join(", ", list)})";
		((ItemsControl)lstLevels).ItemsSource = list_0;
		if (list_0.Count > 0)
		{
			((Selector)lstLevels).SelectedIndex = 0;
		}
	}

	private void b4Ql6NXo1UW(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)lstLevels).SelectedItem is LevelOptionItem levelOptionItem2))
		{
			MessageBox.Show("Vui lòng chọn một Level.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		SelectedLevel = levelOptionItem2.LevelElement;
		DialogResult = true;
		Close();
	}

	private void nTKl6c8MFSM(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}

	private void EMIl6TwXB7I(object sender, MouseButtonEventArgs e)
	{
		if (((Selector)lstLevels).SelectedItem is LevelOptionItem levelOptionItem2)
		{
			SelectedLevel = levelOptionItem2.LevelElement;
			DialogResult = true;
			Close();
		}
	}


	internal static bool KbRLAVQ66oAD3Ef32XiH()
	{
		return S1lVNtQ6Qgxrgwimp7Sv == null;
	}
}

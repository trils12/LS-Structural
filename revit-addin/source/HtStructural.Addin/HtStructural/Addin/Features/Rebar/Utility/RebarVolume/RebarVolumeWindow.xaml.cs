using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarVolume;

public partial class RebarVolumeWindow : BaseWindow, IComponentConnector
{
	private readonly RebarVolumeViewModel I3UeLspcMnG;

	private bool N5reLH7VNEc;

	internal static object exXTZRQMHYkDW8hntLDd;

	public RebarVolumeWindow(RebarVolumeViewModel rebarVolumeViewModel_1)
	{
		InitializeComponent();
		I3UeLspcMnG = rebarVolumeViewModel_1;
		DataContext = I3UeLspcMnG;
	}

	private void LkdeLVqBk8W(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrWhiteSpace(I3UeLspcMnG.ParameterName))
		{
			TaskDialog.Show("Thông báo", "Vui lòng nhập tên tham số!");
		}
		else if (I3UeLspcMnG.IncludeColumns || I3UeLspcMnG.IncludeFraming || I3UeLspcMnG.IncludeFoundations || I3UeLspcMnG.IncludeFloors || I3UeLspcMnG.IncludeWalls)
		{
			DialogResult = true;
			Close();
		}
		else
		{
			TaskDialog.Show("Thông báo", "Vui lòng chọn ít nhất một loại cấu kiện để tính toán!");
		}
	}

	private void uV4eLnx3Yxj(object sender, RoutedEventArgs e)
	{
		DialogResult = false;
		Close();
	}


	internal static bool Vi7besQMUfXe7RBnikPj()
	{
		return exXTZRQMHYkDW8hntLDd == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using Autodesk.Revit.DB;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public partial class LoadCombinationsWindow : BaseWindow, IComponentConnector
{
	private readonly LoadCombinationsViewModel AvTmdWg76bp;

	private bool zYDmd8LOodZ;

	internal static object lHbg8w66TqmmI859s6Cr;

	public LoadCombinationsWindow(Document document_0, HTAnalysisViewModel hTAnalysisViewModel_0 = null)
	{
		InitializeComponent();
		AvTmdWg76bp = new LoadCombinationsViewModel(document_0, this, hTAnalysisViewModel_0);
		DataContext = AvTmdWg76bp;
		AvTmdWg76bp.ColumnsNeedRebuild += YZ4mdydGymt;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			YZ4mdydGymt();
		};
	}

	private void YZ4mdydGymt()
	{
		if (LivePreviewGrid == null || AvTmdWg76bp == null)
		{
			return;
		}
		LivePreviewGrid.Columns.Clear();
		LivePreviewGrid.Columns.Add(new DataGridTextColumn
		{
			Header = "Tên Tổ Hợp",
			Binding = new System.Windows.Data.Binding("Name")
			{
				Mode = BindingMode.TwoWay,
				UpdateSourceTrigger = UpdateSourceTrigger.LostFocus
			},
			Width = new DataGridLength(120.0)
		});
		LivePreviewGrid.Columns.Add(new DataGridTextColumn
		{
			Header = "TT Giới Hạn",
			Binding = new System.Windows.Data.Binding("LimitStateDisplay"),
			IsReadOnly = true,
			Width = new DataGridLength(95.0)
		});
		LivePreviewGrid.Columns.Add(new DataGridTextColumn
		{
			Header = "Công Thức",
			Binding = new System.Windows.Data.Binding("Formula"),
			IsReadOnly = true,
			Width = new DataGridLength(1.0, DataGridLengthUnitType.Star)
		});
		foreach (string caseColumnName in AvTmdWg76bp.CaseColumnNames)
		{
			LivePreviewGrid.Columns.Add(new DataGridTextColumn
			{
				Header = caseColumnName,
				Binding = new System.Windows.Data.Binding("[" + caseColumnName + "]")
				{
					Mode = BindingMode.TwoWay,
					UpdateSourceTrigger = UpdateSourceTrigger.LostFocus
				},
				Width = new DataGridLength(65.0)
			});
		}
	}


	[CompilerGenerated]
	private void NiCmdSdCXvN(object sender, RoutedEventArgs e)
	{
		YZ4mdydGymt();
	}

	internal static bool VZWTKx6639b30f67EEBt()
	{
		return lHbg8w66TqmmI859s6Cr == null;
	}
}

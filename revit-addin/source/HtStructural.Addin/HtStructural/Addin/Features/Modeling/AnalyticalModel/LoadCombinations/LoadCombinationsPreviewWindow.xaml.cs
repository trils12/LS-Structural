using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LoadCombinations;

public partial class LoadCombinationsPreviewWindow : BaseWindow, IComponentConnector
{
	private readonly LoadCombinationsPreviewViewModel urumYj0lNKm;

	private bool zDFmYN7iHGp;

	internal static object cqLwBf66sO05RPH1VdsW;

	public bool Confirmed => urumYj0lNKm.Confirmed;

	public LoadCombinationsPreviewWindow(IEnumerable<LoadCaseMapping> ienumerable_0, IEnumerable<LoadCombinationDefinition> ienumerable_1)
	{
		InitializeComponent();
		urumYj0lNKm = new LoadCombinationsPreviewViewModel(ienumerable_0, ienumerable_1, this);
		DataContext = urumYj0lNKm;
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			dTtmY9LT5HQ();
		};
	}

	private void dTtmY9LT5HQ()
	{
		CombosGrid.Columns.Add(new DataGridTextColumn
		{
			Header = "Name",
			Binding = new Binding("Name")
			{
				Mode = BindingMode.TwoWay,
				UpdateSourceTrigger = UpdateSourceTrigger.LostFocus
			},
			Width = new DataGridLength(110.0)
		});
		CombosGrid.Columns.Add(new DataGridTextColumn
		{
			Header = "Limit State",
			Binding = new Binding("LimitStateDisplay"),
			IsReadOnly = true,
			Width = new DataGridLength(90.0)
		});
		CombosGrid.Columns.Add(new DataGridTextColumn
		{
			Header = "Formula",
			Binding = new Binding("Formula"),
			IsReadOnly = true,
			Width = new DataGridLength(1.0, DataGridLengthUnitType.Star)
		});
		foreach (string caseColumnName in urumYj0lNKm.CaseColumnNames)
		{
			CombosGrid.Columns.Add(new DataGridTextColumn
			{
				Header = caseColumnName,
				Binding = new Binding("[" + caseColumnName + "]")
				{
					Mode = BindingMode.TwoWay,
					UpdateSourceTrigger = UpdateSourceTrigger.LostFocus
				},
				Width = new DataGridLength(65.0)
			});
		}
	}

	public List<LoadCombinationDefinition> F8cmYx6TJbs()
	{
		return urumYj0lNKm.SnNmFtbn696();
	}


	[CompilerGenerated]
	private void Lk6mYmGyrdP(object sender, RoutedEventArgs e)
	{
		dTtmY9LT5HQ();
	}

	internal static bool LxfBi466HXvtlB8I2Icl()
	{
		return cqLwBf66sO05RPH1VdsW == null;
	}
}

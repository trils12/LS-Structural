using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamThepCap2;

public partial class SteelBeamClass2DesignWindow : BaseWindow, IComponentConnector
{
	private readonly SteelBeamClass2DesignViewModel AkBxALbX6EY;

	private bool bCqxACCSa68;

	private static object vswAgN63znBJ5Zr9huLR;

	public SteelBeamClass2DesignWindow(SteelBeamClass2DesignViewModel steelBeamClass2DesignViewModel_1)
	{
		AkBxALbX6EY = steelBeamClass2DesignViewModel_1 ?? throw new ArgumentNullException("viewModel");
		DataContext = AkBxALbX6EY;
		InitializeComponent();
	}

	private void iG5xAH5QjaM(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox { SelectedItem: string selectedItem })
		{
			AkBxALbX6EY?.jrLxkCLVIK2(selectedItem);
		}
	}

	private void ajtxAUsIX7f(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox { SelectedItem: string selectedItem })
		{
			AkBxALbX6EY?.R4XxkiAbVtM(selectedItem);
		}
	}


	internal static bool DskpJC6ZVrkXIj0i5tUH()
	{
		return vswAgN63znBJ5Zr9huLR == null;
	}
}

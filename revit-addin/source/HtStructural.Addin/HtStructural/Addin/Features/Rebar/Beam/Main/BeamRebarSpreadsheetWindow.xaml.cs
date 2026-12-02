using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Rebar.Beam.Main;

public partial class BeamRebarSpreadsheetWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Controls.DataGridTextColumn FjBsDzwFEUG;
	internal global::System.Windows.Controls.DataGridTextColumn YAnsbVs2gTB;
	internal global::System.Windows.Controls.DataGridTextColumn rplsbnAkkWS;
	internal global::System.Windows.Controls.DataGridTextColumn OrNsbs3gr0Q;
	internal global::System.Windows.Controls.DataGridTextColumn UIBsbHu709g;
	internal global::System.Windows.Controls.DataGridTextColumn MhLsbUOQMYy;
	internal global::System.Windows.Controls.DataGridTextColumn zXMsbLZGCQn;
	internal global::System.Windows.Controls.DataGridTextColumn HXLsbC7fXOT;
	internal global::System.Windows.Controls.DataGridTextColumn iCGsbiRKw1E;
	internal global::System.Windows.Controls.DataGridTextColumn AiwsbeosgWK;
	private readonly BeamRebarSpreadsheetViewModel UEUsDtXxvSc;

	private bool SBXsblCLee7;

	internal static object IMwHLWwlNoiNrC6ysKX8;

	public BeamRebarSpreadsheetWindow(BeamDetailingViewModel beamDetailingViewModel_0, string string_0 = null)
	{
		InitializeComponent();
		UEUsDtXxvSc = new BeamRebarSpreadsheetViewModel(beamDetailingViewModel_0, string_0);
		UEUsDtXxvSc.CloseWindowCallback = () =>
		{
			Close();
		};
		UEUsDtXxvSc.ColumnModeChangedCallback = CqlsDd0AVxr;
		DataContext = UEUsDtXxvSc;
	}

	private void pihsDYRfYyq(object sender, EventArgs e)
	{
		if (UEUsDtXxvSc != null && SpreadsheetGrid != null)
		{
			DataGridCellInfo currentCell = SpreadsheetGrid.CurrentCell;
			if (currentCell.Item is BeamRebarSpreadsheetRow selectedRow)
			{
				UEUsDtXxvSc.SelectedRow = selectedRow;
			}
			if (currentCell.Column != null && !string.IsNullOrEmpty(currentCell.Column.SortMemberPath))
			{
				UEUsDtXxvSc.ActiveColumnPropertyName = currentCell.Column.SortMemberPath;
			}
		}
	}

	private void CqlsDd0AVxr(bool bool_2)
	{
		Visibility visibility = ((!bool_2) ? Visibility.Collapsed : Visibility.Visible);
		if (FjBsDzwFEUG != null)
		{
			((DataGridColumn)FjBsDzwFEUG).Visibility = visibility;
		}
		if (YAnsbVs2gTB != null)
		{
			((DataGridColumn)YAnsbVs2gTB).Visibility = visibility;
		}
		if (rplsbnAkkWS != null)
		{
			((DataGridColumn)rplsbnAkkWS).Visibility = visibility;
		}
		if (OrNsbs3gr0Q != null)
		{
			((DataGridColumn)OrNsbs3gr0Q).Visibility = visibility;
		}
		if (UIBsbHu709g != null)
		{
			((DataGridColumn)UIBsbHu709g).Visibility = visibility;
		}
		if (MhLsbUOQMYy != null)
		{
			((DataGridColumn)MhLsbUOQMYy).Visibility = visibility;
		}
		if (zXMsbLZGCQn != null)
		{
			((DataGridColumn)zXMsbLZGCQn).Visibility = visibility;
		}
		if (HXLsbC7fXOT != null)
		{
			((DataGridColumn)HXLsbC7fXOT).Visibility = visibility;
		}
		if (iCGsbiRKw1E != null)
		{
			((DataGridColumn)iCGsbiRKw1E).Visibility = visibility;
		}
		if (AiwsbeosgWK != null)
		{
			((DataGridColumn)AiwsbeosgWK).Visibility = visibility;
		}
	}


	[CompilerGenerated]
	private void DDYsDpiyHdo()
	{
		Close();
	}

	internal static bool OdPJKjwlcwKX68xGlU4e()
	{
		return IMwHLWwlNoiNrC6ysKX8 == null;
	}
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel.Views;

public sealed class CadLayerMappingViewModel : INotifyPropertyChanged
{
	[CompilerGenerated]
	private readonly ObservableCollection<string> MYVlXD1W5p2 = new ObservableCollection<string>();

	private string? V4NlXbtmyIQ;

	private string? u1dlXvLgRkc;

	private string? xbnlXBPV396;

	private string? YjVlXGeKZZu;

	private bool PKhlXhrgGT3 = true;

	private bool uPklXwQGJ0m;

	private bool SRNlXQHTpY6;

	private bool UKnlX6ClLeO = true;

	internal static object? icT1rKQri1SmGr3Ofhar;

	public ObservableCollection<string> AvailableLayers
	{
		[CompilerGenerated]
		get
		{
			return MYVlXD1W5p2;
		}
	}

	public string? SelectedGridLayer
	{
		get
		{
			return V4NlXbtmyIQ;
		}
		set
		{
			V4NlXbtmyIQ = value;
			riLlXPWAYHm("SelectedGridLayer");
		}
	}

	public string? SelectedColumnLayer
	{
		get
		{
			return u1dlXvLgRkc;
		}
		set
		{
			u1dlXvLgRkc = value;
			riLlXPWAYHm("SelectedColumnLayer");
		}
	}

	public string? SelectedWallLayer
	{
		get
		{
			return xbnlXBPV396;
		}
		set
		{
			xbnlXBPV396 = value;
			riLlXPWAYHm("SelectedWallLayer");
		}
	}

	public string? SelectedBoundaryLayer
	{
		get
		{
			return YjVlXGeKZZu;
		}
		set
		{
			YjVlXGeKZZu = value;
			riLlXPWAYHm("SelectedBoundaryLayer");
		}
	}

	public bool ImportAsUnderlay
	{
		get
		{
			return PKhlXhrgGT3;
		}
		set
		{
			PKhlXhrgGT3 = value;
			riLlXPWAYHm("ImportAsUnderlay");
		}
	}

	public bool CreateStructuralElements
	{
		get
		{
			return uPklXwQGJ0m;
		}
		set
		{
			uPklXwQGJ0m = value;
			riLlXPWAYHm("CreateStructuralElements");
		}
	}

	public bool IsUnitMeters
	{
		get
		{
			return SRNlXQHTpY6;
		}
		set
		{
			SRNlXQHTpY6 = value;
			riLlXPWAYHm("IsUnitMeters");
		}
	}

	public bool UseScopeOnly
	{
		get
		{
			return UKnlX6ClLeO;
		}
		set
		{
			UKnlX6ClLeO = value;
			riLlXPWAYHm("UseScopeOnly");
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private void riLlXPWAYHm([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public void EFOlXRyMql6(IEnumerable<string> ienumerable_0)
	{
		AvailableLayers.Clear();
		AvailableLayers.Add("-- Không chọn --");
		foreach (string item in ienumerable_0)
		{
			AvailableLayers.Add(item);
		}
		SelectedGridLayer = EK8lXJ5QMsd(ienumerable_0, new string[4] { "TRUC", "GRID", "TR_", "AXIS" });
		SelectedColumnLayer = EK8lXJ5QMsd(ienumerable_0, new string[6] { "COT", "COL", "KC_COT", "HATCH_COT", "C1", "C2" });
		SelectedWallLayer = EK8lXJ5QMsd(ienumerable_0, new string[6] { "TUONG", "WALL", "DAM", "BEAM", "T110", "T220" });
		SelectedBoundaryLayer = EK8lXJ5QMsd(ienumerable_0, new string[5] { "RANH", "BOUND", "DAT", "SITE", "LO_DAT" });
	}

	private static string EK8lXJ5QMsd(IEnumerable<string> ienumerable_0, string[] string_4)
	{
		foreach (string PVAJGAayaaG in string_4)
		{
			string text = ienumerable_0.FirstOrDefault((string l) => l.IndexOf(PVAJGAayaaG, StringComparison.OrdinalIgnoreCase) >= 0);
			if (text != null)
			{
				return text;
			}
		}
		return "-- Không chọn --";
	}

	internal static bool nN8EGFQretxPwMAP2a4d()
	{
		return icT1rKQri1SmGr3Ofhar == null;
	}
}

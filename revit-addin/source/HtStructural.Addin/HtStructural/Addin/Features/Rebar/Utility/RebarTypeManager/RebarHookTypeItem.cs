using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarTypeManager;

public class RebarHookTypeItem : INotifyPropertyChanged
{
	private bool gEseMN9WGc3 = true;

	private string WIAeMcCp2sf = string.Empty;

	private double YrHeMT0AVuS = 90.0;

	private RebarStyle aybeM3yIay3;

	private double iUKeMZsFJO5 = 12.0;

	private string Qe3eMPHSQMZ = "Chua co trong du an";

	private bool U1oeMRdSPfR;

	private ElementId? fdYeMJ3jOaj;

	internal static object HhCpuHQ90RMgLoGkweqn;

	public bool IsSelected
	{
		get
		{
			return gEseMN9WGc3;
		}
		set
		{
			if (gEseMN9WGc3 != value)
			{
				gEseMN9WGc3 = value;
				kSteMjmLRA5("IsSelected");
			}
		}
	}

	public string Name
	{
		get
		{
			return WIAeMcCp2sf;
		}
		set
		{
			if (WIAeMcCp2sf != value)
			{
				WIAeMcCp2sf = value;
				kSteMjmLRA5("Name");
			}
		}
	}

	public double HookAngleDeg
	{
		get
		{
			return YrHeMT0AVuS;
		}
		set
		{
			if (Math.Abs(YrHeMT0AVuS - value) > 0.001)
			{
				YrHeMT0AVuS = value;
				kSteMjmLRA5("HookAngleDeg");
			}
		}
	}

	public RebarStyle HookStyle
	{
		get
		{
			return aybeM3yIay3;
		}
		set
		{
			if (aybeM3yIay3 != value)
			{
				aybeM3yIay3 = value;
				kSteMjmLRA5("HookStyle");
				kSteMjmLRA5("HookStyleName");
			}
		}
	}

	public string HookStyleName
	{
		get
		{
			if (aybeM3yIay3 == RebarStyle.StirrupTie)
			{
				return "Móc đai (Stirrup/Tie)";
			}
			return "Móc chuẩn (Standard)";
		}
	}

	public double ExtensionMultiplier
	{
		get
		{
			return iUKeMZsFJO5;
		}
		set
		{
			if (Math.Abs(iUKeMZsFJO5 - value) > 0.001)
			{
				iUKeMZsFJO5 = value;
				kSteMjmLRA5("ExtensionMultiplier");
			}
		}
	}

	public string Status
	{
		get
		{
			return Qe3eMPHSQMZ;
		}
		set
		{
			if (Qe3eMPHSQMZ != value)
			{
				Qe3eMPHSQMZ = value;
				kSteMjmLRA5("Status");
			}
		}
	}

	public bool IsAlreadyInProject
	{
		get
		{
			return U1oeMRdSPfR;
		}
		set
		{
			if (U1oeMRdSPfR != value)
			{
				U1oeMRdSPfR = value;
				kSteMjmLRA5("IsAlreadyInProject");
			}
		}
	}

	public ElementId? ExistingTypeId
	{
		get
		{
			return fdYeMJ3jOaj;
		}
		set
		{
			if (fdYeMJ3jOaj != value)
			{
				fdYeMJ3jOaj = value;
				kSteMjmLRA5("ExistingTypeId");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void kSteMjmLRA5([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool LuFgMUQ92gDVKSqx6fRQ()
	{
		return HhCpuHQ90RMgLoGkweqn == null;
	}
}

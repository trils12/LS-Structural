using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarTypeManager;

public class HookLengthItem : INotifyPropertyChanged
{
	private ElementId xZIeMBgijUR = ElementId.InvalidElementId;

	private string voFeMGwAJK2 = string.Empty;

	private double FHaeMhvMSBG = 90.0;

	private RebarStyle ftmeMw1UEWL;

	private bool En8eMQ2sTTb = true;

	private double AZ8eM6ctwqk;

	private double IZjeMreefN5;

	private double HHreMXd1AVN;

	private double BrKeM0R1Uoy = 12.0;

	private bool eJMeM2GBN07;

	internal static object CBDUPgQ9IWZkLAsERLe2;

	public ElementId HookTypeId
	{
		get
		{
			return xZIeMBgijUR;
		}
		set
		{
			if (xZIeMBgijUR != value)
			{
				xZIeMBgijUR = value;
				fHTeMvlwfJo("HookTypeId");
			}
		}
	}

	public string HookTypeName
	{
		get
		{
			return voFeMGwAJK2;
		}
		set
		{
			if (voFeMGwAJK2 != value)
			{
				voFeMGwAJK2 = value;
				fHTeMvlwfJo("HookTypeName");
			}
		}
	}

	public double HookAngleDeg
	{
		get
		{
			return FHaeMhvMSBG;
		}
		set
		{
			if (Math.Abs(FHaeMhvMSBG - value) > 0.001)
			{
				FHaeMhvMSBG = value;
				fHTeMvlwfJo("HookAngleDeg");
			}
		}
	}

	public RebarStyle HookStyle
	{
		get
		{
			return ftmeMw1UEWL;
		}
		set
		{
			if (ftmeMw1UEWL != value)
			{
				ftmeMw1UEWL = value;
				fHTeMvlwfJo("HookStyle");
				fHTeMvlwfJo("HookStyleName");
			}
		}
	}

	public string HookStyleName
	{
		get
		{
			if (ftmeMw1UEWL == RebarStyle.StirrupTie)
			{
				return "Đai (Stirrup)";
			}
			return "Chuẩn (Standard)";
		}
	}

	public bool IsAutoCalc
	{
		get
		{
			return En8eMQ2sTTb;
		}
		set
		{
			if (En8eMQ2sTTb != value)
			{
				En8eMQ2sTTb = value;
				eJMeM2GBN07 = true;
				fHTeMvlwfJo("IsAutoCalc");
			}
		}
	}

	public double HookLengthMm
	{
		get
		{
			return AZ8eM6ctwqk;
		}
		set
		{
			if (Math.Abs(AZ8eM6ctwqk - value) > 0.001)
			{
				AZ8eM6ctwqk = value;
				eJMeM2GBN07 = true;
				fHTeMvlwfJo("HookLengthMm");
			}
		}
	}

	public double TangentLengthMm
	{
		get
		{
			return IZjeMreefN5;
		}
		set
		{
			if (Math.Abs(IZjeMreefN5 - value) > 0.001)
			{
				IZjeMreefN5 = value;
				eJMeM2GBN07 = true;
				fHTeMvlwfJo("TangentLengthMm");
			}
		}
	}

	public double OffsetLengthMm
	{
		get
		{
			return HHreMXd1AVN;
		}
		set
		{
			if (Math.Abs(HHreMXd1AVN - value) > 0.001)
			{
				HHreMXd1AVN = value;
				eJMeM2GBN07 = true;
				fHTeMvlwfJo("OffsetLengthMm");
			}
		}
	}

	public double Multiplier
	{
		get
		{
			return BrKeM0R1Uoy;
		}
		set
		{
			if (Math.Abs(BrKeM0R1Uoy - value) > 0.001)
			{
				BrKeM0R1Uoy = value;
				fHTeMvlwfJo("Multiplier");
			}
		}
	}

	public bool IsModified
	{
		get
		{
			return eJMeM2GBN07;
		}
		set
		{
			if (eJMeM2GBN07 != value)
			{
				eJMeM2GBN07 = value;
				fHTeMvlwfJo("IsModified");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected void fHTeMvlwfJo([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool JoAqokQ9yrvyUUT4xuLl()
	{
		return CBDUPgQ9IWZkLAsERLe2 == null;
	}
}

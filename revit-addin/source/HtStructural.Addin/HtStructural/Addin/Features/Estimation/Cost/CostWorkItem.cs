using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Estimation.Cost;

public class CostWorkItem : INotifyPropertyChanged
{
	private double xQLnEOIrMiC;

	private double GpQnEqbAQfM;

	private double j4enEgs2b85;

	private double SuqnEafJTMu;

	[CompilerGenerated]
	private string SjUnEKDxyYn = string.Empty;

	[CompilerGenerated]
	private string VlwnEEQSdWJ = string.Empty;

	[CompilerGenerated]
	private string RH3nE4e5ra2 = string.Empty;

	internal static object jxu4YHhtOqClL0cXdnFf;

	public string WorkCode
	{
		[CompilerGenerated]
		get
		{
			return SjUnEKDxyYn;
		}
		[CompilerGenerated]
		set
		{
			SjUnEKDxyYn = value;
		}
	}

	public string WorkName
	{
		[CompilerGenerated]
		get
		{
			return VlwnEEQSdWJ;
		}
		[CompilerGenerated]
		set
		{
			VlwnEEQSdWJ = value;
		}
	}

	public string Unit
	{
		[CompilerGenerated]
		get
		{
			return RH3nE4e5ra2;
		}
		[CompilerGenerated]
		set
		{
			RH3nE4e5ra2 = value;
		}
	}

	public double MaterialPrice
	{
		get
		{
			return xQLnEOIrMiC;
		}
		set
		{
			if (Ig7nE51yN9m(ref xQLnEOIrMiC, value, "MaterialPrice"))
			{
				L9VnE7B1wxT("TotalPrice");
				L9VnE7B1wxT("TotalMaterialCost");
				L9VnE7B1wxT("TotalCost");
			}
		}
	}

	public double LaborPrice
	{
		get
		{
			return GpQnEqbAQfM;
		}
		set
		{
			if (Ig7nE51yN9m(ref GpQnEqbAQfM, value, "LaborPrice"))
			{
				L9VnE7B1wxT("TotalPrice");
				L9VnE7B1wxT("TotalLaborCost");
				L9VnE7B1wxT("TotalCost");
			}
		}
	}

	public double MachinePrice
	{
		get
		{
			return j4enEgs2b85;
		}
		set
		{
			if (Ig7nE51yN9m(ref j4enEgs2b85, value, "MachinePrice"))
			{
				L9VnE7B1wxT("TotalPrice");
				L9VnE7B1wxT("TotalMachineCost");
				L9VnE7B1wxT("TotalCost");
			}
		}
	}

	public double TotalVolume
	{
		get
		{
			return SuqnEafJTMu;
		}
		set
		{
			if (Ig7nE51yN9m(ref SuqnEafJTMu, value, "TotalVolume"))
			{
				L9VnE7B1wxT("TotalMaterialCost");
				L9VnE7B1wxT("TotalLaborCost");
				L9VnE7B1wxT("TotalMachineCost");
				L9VnE7B1wxT("TotalCost");
			}
		}
	}

	public double TotalPrice => MaterialPrice + LaborPrice + MachinePrice;

	public double TotalMaterialCost => TotalVolume * MaterialPrice;

	public double TotalLaborCost => TotalVolume * LaborPrice;

	public double TotalMachineCost => TotalVolume * MachinePrice;

	public double TotalCost => TotalVolume * TotalPrice;

	public event PropertyChangedEventHandler? PropertyChanged;

	protected bool Ig7nE51yN9m<T>(ref T gparam_0, T gparam_1, [CallerMemberName] string propertyName = null)
	{
		if (!EqualityComparer<T>.Default.Equals(gparam_0, gparam_1))
		{
			gparam_0 = gparam_1;
			L9VnE7B1wxT(propertyName);
			return true;
		}
		return false;
	}

	protected void L9VnE7B1wxT([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool KScB95htqHblWJSlFv5e()
	{
		return jxu4YHhtOqClL0cXdnFf == null;
	}
}

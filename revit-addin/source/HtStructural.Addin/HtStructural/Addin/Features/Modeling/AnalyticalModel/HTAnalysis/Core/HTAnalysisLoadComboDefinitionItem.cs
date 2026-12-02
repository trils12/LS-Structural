using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HTAnalysisLoadComboDefinitionItem : ObservableObject
{
	private string c7UcBrcUW1T = string.Empty;

	private string obmcBX6PJmV = "Combination";

	private string FsecB0X6r0e = "ULS";

	private bool YDbcB2rsxKL = true;

	[CompilerGenerated]
	private HtRevitLoadCombination? nxlcBfpfH9g;

	[CompilerGenerated]
	private string? ggKcBIgtmay;

	[CompilerGenerated]
	private readonly Dictionary<string, double> y6PcBy1Idq2 = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

	[CompilerGenerated]
	private readonly ObservableCollection<LoadComboCaseItem> VrZcBS1PmMW = new ObservableCollection<LoadComboCaseItem>();

	[CompilerGenerated]
	private Action<HTAnalysisLoadComboDefinitionItem>? GXOcBWdfrmL;

	private static object wl8l8k6z8ce18OWoDEa9;

	public HtRevitLoadCombination? Source
	{
		[CompilerGenerated]
		get
		{
			return nxlcBfpfH9g;
		}
		[CompilerGenerated]
		set
		{
			nxlcBfpfH9g = value;
		}
	}

	public string? OriginalName
	{
		[CompilerGenerated]
		get
		{
			return ggKcBIgtmay;
		}
		[CompilerGenerated]
		set
		{
			ggKcBIgtmay = value;
		}
	}

	public Dictionary<string, double> Factors
	{
		[CompilerGenerated]
		get
		{
			return y6PcBy1Idq2;
		}
	}

	public ObservableCollection<LoadComboCaseItem> Rows
	{
		[CompilerGenerated]
		get
		{
			return VrZcBS1PmMW;
		}
	}

	public string Name
	{
		get
		{
			return c7UcBrcUW1T;
		}
		set
		{
			if (c7UcBrcUW1T != value)
			{
				c7UcBrcUW1T = value ?? string.Empty;
				OnPropertyChanged("Name");
			}
		}
	}

	public string Type
	{
		get
		{
			return obmcBX6PJmV;
		}
		set
		{
			if (!(obmcBX6PJmV == value))
			{
				obmcBX6PJmV = value;
				OnPropertyChanged("Type");
				OnPropertyChanged("IsLinear");
				OnPropertyChanged("IsEnvelope");
				OnPropertyChanged("GroupName");
				OnPropertyChanged("ComponentHeader");
				GXOcBWdfrmL?.Invoke(this);
			}
		}
	}

	public bool IsLinear
	{
		get
		{
			return obmcBX6PJmV != "Envelope";
		}
		set
		{
			if (value)
			{
				Type = "Combination";
			}
		}
	}

	public bool IsEnvelope
	{
		get
		{
			return obmcBX6PJmV == "Envelope";
		}
		set
		{
			if (value)
			{
				Type = "Envelope";
			}
		}
	}

	public string State
	{
		get
		{
			return FsecB0X6r0e;
		}
		set
		{
			if (!(FsecB0X6r0e == value))
			{
				FsecB0X6r0e = value;
				OnPropertyChanged("State");
				OnPropertyChanged("IsUls");
				OnPropertyChanged("IsSls");
				OnPropertyChanged("GroupName");
			}
		}
	}

	public bool IsUls
	{
		get
		{
			return FsecB0X6r0e != "SLS";
		}
		set
		{
			if (value)
			{
				State = "ULS";
			}
		}
	}

	public bool IsSls
	{
		get
		{
			return FsecB0X6r0e == "SLS";
		}
		set
		{
			if (value)
			{
				State = "SLS";
			}
		}
	}

	public bool IsRun
	{
		get
		{
			return YDbcB2rsxKL;
		}
		set
		{
			if (YDbcB2rsxKL != value)
			{
				YDbcB2rsxKL = value;
				OnPropertyChanged("IsRun");
			}
		}
	}

	public string GroupName
	{
		get
		{
			if (obmcBX6PJmV == "Envelope")
			{
				return "BAO";
			}
			if (!(FsecB0X6r0e == "SLS"))
			{
				return "THGH I — CƯỜNG ĐỘ";
			}
			return "THGH II — SỬ DỤNG";
		}
	}

	public string ComponentHeader
	{
		get
		{
			if (!(obmcBX6PJmV == "Envelope"))
			{
				return "TRƯỜNG HỢP TẢI TRONG TỔ HỢP";
			}
			return "TỔ HỢP CON TRONG BAO";
		}
	}

	public string Formula
	{
		get
		{
			List<string> list = (from loadComboCaseItem_0 in Rows
				where loadComboCaseItem_0.Include
				select (!(obmcBX6PJmV == "Envelope")) ? (loadComboCaseItem_0.Factor.ToString("0.00", CultureInfo.InvariantCulture) + "·" + loadComboCaseItem_0.Name) : loadComboCaseItem_0.Name).ToList();
			if (list.Count == 0)
			{
				return c7UcBrcUW1T + " = (rỗng)";
			}
			if (!(obmcBX6PJmV == "Envelope"))
			{
				return c7UcBrcUW1T + " = " + string.Join(" + ", list);
			}
			return c7UcBrcUW1T + " = BAO( " + string.Join(" ; ", list) + " )";
		}
	}

	public string Summary
	{
		get
		{
			int value = Enumerable.Count(Rows, (LoadComboCaseItem r) => r.Include);
			if (obmcBX6PJmV == "Envelope")
			{
				return $"{value} tổ hợp con";
			}
			return $"{value} TH tải";
		}
	}

	public event Action<HTAnalysisLoadComboDefinitionItem>? TypeChanged
	{
		[CompilerGenerated]
		add
		{
			Action<HTAnalysisLoadComboDefinitionItem> action = GXOcBWdfrmL;
			Action<HTAnalysisLoadComboDefinitionItem> action2;
			do
			{
				action2 = action;
				Action<HTAnalysisLoadComboDefinitionItem> value2 = (Action<HTAnalysisLoadComboDefinitionItem>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref GXOcBWdfrmL, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<HTAnalysisLoadComboDefinitionItem> action = GXOcBWdfrmL;
			Action<HTAnalysisLoadComboDefinitionItem> action2;
			do
			{
				action2 = action;
				Action<HTAnalysisLoadComboDefinitionItem> value2 = (Action<HTAnalysisLoadComboDefinitionItem>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref GXOcBWdfrmL, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public void OlOcBQPyoVR()
	{
		OnPropertyChanged("Formula");
		OnPropertyChanged("Summary");
	}

	public override string ToString()
	{
		return c7UcBrcUW1T + " " + GroupName;
	}

	[CompilerGenerated]
	private string USMcB6ItrRL(LoadComboCaseItem loadComboCaseItem_0)
	{
		if (!(obmcBX6PJmV == "Envelope"))
		{
			return loadComboCaseItem_0.Factor.ToString("0.00", CultureInfo.InvariantCulture) + "·" + loadComboCaseItem_0.Name;
		}
		return loadComboCaseItem_0.Name;
	}

	internal static bool BiaWVQ6z5tNeCXvOePra()
	{
		return wl8l8k6z8ce18OWoDEa9 == null;
	}
}

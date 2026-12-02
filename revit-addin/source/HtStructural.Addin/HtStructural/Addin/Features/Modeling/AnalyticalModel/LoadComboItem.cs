using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class LoadComboItem : INotifyPropertyChanged
{
	private bool QSkN2veIxnj = true;

	[CompilerGenerated]
	private string rwAN2B2KCec = string.Empty;

	[CompilerGenerated]
	private string rpyN2G7b8aT = "ULS";

	[CompilerGenerated]
	private string xrZN2hYS68F = string.Empty;

	[CompilerGenerated]
	private string hdUN2w71Ya9 = string.Empty;

	[CompilerGenerated]
	private string oUwN2QMtCJQ = "SHORT_TERM";

	[CompilerGenerated]
	private string QanN26Hgis2 = string.Empty;

	private static object us380C6ADTU0fw1lUtVU;

	public bool IsSelected
	{
		get
		{
			return QSkN2veIxnj;
		}
		set
		{
			if (QSkN2veIxnj != value)
			{
				QSkN2veIxnj = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return rwAN2B2KCec;
		}
		[CompilerGenerated]
		set
		{
			rwAN2B2KCec = value;
		}
	}

	public string Type
	{
		[CompilerGenerated]
		get
		{
			return rpyN2G7b8aT;
		}
		[CompilerGenerated]
		set
		{
			rpyN2G7b8aT = value;
		}
	}

	public string FormulaDisplay
	{
		[CompilerGenerated]
		get
		{
			return xrZN2hYS68F;
		}
		[CompilerGenerated]
		set
		{
			xrZN2hYS68F = value;
		}
	}

	public string Purpose
	{
		[CompilerGenerated]
		get
		{
			return hdUN2w71Ya9;
		}
		[CompilerGenerated]
		set
		{
			hdUN2w71Ya9 = value;
		}
	}

	public string SlsRole
	{
		[CompilerGenerated]
		get
		{
			return oUwN2QMtCJQ;
		}
		[CompilerGenerated]
		set
		{
			oUwN2QMtCJQ = value;
		}
	}

	public string SlsRoleDisplay
	{
		get
		{
			if (SlsRole == "LONG_TERM")
			{
				return "Dài hạn";
			}
			if (!(Type == "ULS"))
			{
				return "Ngắn hạn";
			}
			return "Cường độ";
		}
	}

	public string SlsRoleBadgeColor
	{
		get
		{
			if (SlsRole == "LONG_TERM")
			{
				return "#D97706";
			}
			if (Type == "ULS")
			{
				return "#475569";
			}
			return "#0284C7";
		}
	}

	public string TargetChecks
	{
		[CompilerGenerated]
		get
		{
			return QanN26Hgis2;
		}
		[CompilerGenerated]
		set
		{
			QanN26Hgis2 = value;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected virtual void OnPropertyChanged(string string_6)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_6));
	}

	internal static bool N09pUE6AbCF5wdHDW6K3()
	{
		return us380C6ADTU0fw1lUtVU == null;
	}
}

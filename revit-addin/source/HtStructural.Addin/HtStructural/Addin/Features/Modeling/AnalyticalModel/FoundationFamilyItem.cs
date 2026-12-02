using System.Runtime.CompilerServices;
using HtStructural.Addin.ViewModels;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class FoundationFamilyItem : ObservableObject
{
	[CompilerGenerated]
	private string LGqHMDFSG1b;

	[CompilerGenerated]
	private string InIHMbTUSen;

	[CompilerGenerated]
	private int SKZHMvSqVJB;

	[CompilerGenerated]
	private bool lD3HMBKXmF8;

	private bool GHSHMGply41 = true;

	private FoundationDimKind eK9HMhicZ8g;

	private bool poEHMwy2om4;

	private bool QilHMQia4xY;

	internal static object ouSvSjwmm8BON7b1Vyw5;

	public string FamilyName
	{
		[CompilerGenerated]
		get
		{
			return LGqHMDFSG1b;
		}
		[CompilerGenerated]
		set
		{
			LGqHMDFSG1b = value;
		}
	}

	public string TypeName
	{
		[CompilerGenerated]
		get
		{
			return InIHMbTUSen;
		}
		[CompilerGenerated]
		set
		{
			InIHMbTUSen = value;
		}
	}

	public int Count
	{
		[CompilerGenerated]
		get
		{
			return SKZHMvSqVJB;
		}
		[CompilerGenerated]
		set
		{
			SKZHMvSqVJB = value;
		}
	}

	public bool IsFloorBased
	{
		[CompilerGenerated]
		get
		{
			return lD3HMBKXmF8;
		}
		[CompilerGenerated]
		set
		{
			lD3HMBKXmF8 = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return GHSHMGply41;
		}
		set
		{
			GHSHMGply41 = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public FoundationDimKind Kind
	{
		get
		{
			return eK9HMhicZ8g;
		}
		set
		{
			eK9HMhicZ8g = value;
			OnPropertyChanged("Kind");
		}
	}

	public bool IsManualKind
	{
		get
		{
			return poEHMwy2om4;
		}
		set
		{
			poEHMwy2om4 = value;
			OnPropertyChanged("IsManualKind");
		}
	}

	public bool IsHighlighted
	{
		get
		{
			return QilHMQia4xY;
		}
		set
		{
			QilHMQia4xY = value;
			OnPropertyChanged("IsHighlighted");
		}
	}

	public string DisplayName
	{
		get
		{
			if (IsFloorBased)
			{
				return $"[Slab] {TypeName} ({Count})";
			}
			return $"{FamilyName} : {TypeName} ({Count})";
		}
	}

	public string UniqueKey
	{
		get
		{
			if (IsFloorBased)
			{
				return "Slab:" + TypeName;
			}
			return FamilyName + ":" + TypeName;
		}
	}

	internal static bool leYkOHwmj3KvKE59ImBA()
	{
		return ouSvSjwmm8BON7b1Vyw5 == null;
	}
}

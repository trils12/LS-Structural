using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Foundation.Main;

public class FoundationRebarDetailItem : ObservableObject
{
	[CompilerGenerated]
	private FoundationRebarSetConfig cfleeeLBUv1;

	[CompilerGenerated]
	private FoundationReinforceConfig Hqceelelk97;

	[CompilerGenerated]
	private FoundationConstructionConfig ajceeMsNigl;

	[CompilerGenerated]
	private string paqee9tJ8Gv;

	[CompilerGenerated]
	private string Su3eexqOmeW;

	private string CqZeemoGXjo;

	private double ntAeejIyGrZ;

	private double wQveeNHhLJ5;

	[CompilerGenerated]
	private int VLNeecSu2VP;

	[CompilerGenerated]
	private bool quaeeTU9NF6;

	[CompilerGenerated]
	private string ICOee3P9oZ7;

	internal static object eRFVMgQ9nbK6DqLvjCkg;

	public FoundationRebarSetConfig SourceRebarSet
	{
		[CompilerGenerated]
		get
		{
			return cfleeeLBUv1;
		}
		[CompilerGenerated]
		set
		{
			cfleeeLBUv1 = value;
		}
	}

	public FoundationReinforceConfig SourceReinforce
	{
		[CompilerGenerated]
		get
		{
			return Hqceelelk97;
		}
		[CompilerGenerated]
		set
		{
			Hqceelelk97 = value;
		}
	}

	public FoundationConstructionConfig SourceConstruction
	{
		[CompilerGenerated]
		get
		{
			return ajceeMsNigl;
		}
		[CompilerGenerated]
		set
		{
			ajceeMsNigl = value;
		}
	}

	public string Type
	{
		[CompilerGenerated]
		get
		{
			return paqee9tJ8Gv;
		}
		[CompilerGenerated]
		set
		{
			paqee9tJ8Gv = value;
		}
	}

	public string Direction
	{
		[CompilerGenerated]
		get
		{
			return Su3eexqOmeW;
		}
		[CompilerGenerated]
		set
		{
			Su3eexqOmeW = value;
		}
	}

	internal string _diameter_init
	{
		set
		{
			CqZeemoGXjo = value;
		}
	}

	public string Diameter
	{
		get
		{
			return CqZeemoGXjo;
		}
		set
		{
			CqZeemoGXjo = value;
			OnPropertyChanged("Diameter");
			if (SourceRebarSet != null)
			{
				SourceRebarSet.Diameter = value;
			}
			if (SourceReinforce != null && Direction == "X")
			{
				SourceReinforce.DiameterX = value;
			}
			if (SourceReinforce != null && Direction == "Y")
			{
				SourceReinforce.DiameterY = value;
			}
			if (SourceConstruction != null)
			{
				SourceConstruction.Diameter = value;
			}
		}
	}

	internal double _spacing_init
	{
		set
		{
			ntAeejIyGrZ = value;
		}
	}

	public double Spacing
	{
		get
		{
			return ntAeejIyGrZ;
		}
		set
		{
			ntAeejIyGrZ = value;
			OnPropertyChanged("Spacing");
			if (SourceRebarSet != null)
			{
				SourceRebarSet.Spacing = value;
			}
			if (SourceReinforce != null)
			{
				SourceReinforce.Spacing = value;
			}
			if (SourceConstruction != null)
			{
				SourceConstruction.SpacingX = value;
			}
		}
	}

	internal double _bendLength_init
	{
		set
		{
			wQveeNHhLJ5 = value;
		}
	}

	public double BendLength
	{
		get
		{
			return wQveeNHhLJ5;
		}
		set
		{
			wQveeNHhLJ5 = value;
			OnPropertyChanged("BendLength");
			if (SourceRebarSet != null)
			{
				SourceRebarSet.BendLength = value;
			}
			if (SourceConstruction != null)
			{
				SourceConstruction.BendLength = value;
			}
		}
	}

	public int Quantity
	{
		[CompilerGenerated]
		get
		{
			return VLNeecSu2VP;
		}
		[CompilerGenerated]
		set
		{
			VLNeecSu2VP = value;
		}
	}

	public bool IsEnabled
	{
		[CompilerGenerated]
		get
		{
			return quaeeTU9NF6;
		}
		[CompilerGenerated]
		set
		{
			quaeeTU9NF6 = value;
		}
	}

	public string Note
	{
		[CompilerGenerated]
		get
		{
			return ICOee3P9oZ7;
		}
		[CompilerGenerated]
		set
		{
			ICOee3P9oZ7 = value;
		}
	}

	internal static bool vvp5OTQ9sTXXZamuVTCd()
	{
		return eRFVMgQ9nbK6DqLvjCkg == null;
	}
}

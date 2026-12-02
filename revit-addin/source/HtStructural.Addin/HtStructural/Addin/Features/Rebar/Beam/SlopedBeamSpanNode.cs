using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam;

public class SlopedBeamSpanNode : ObservableObject
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass45_0
	{
		public SlopedBeamSpanNode frUTtpgphPD;

		public IEnumerable<RebarSetModel> gplTttevJPH;

		private static _003C_003Ec__DisplayClass45_0 PLcnOMrysjYiL5Vos6eJ;

		internal bool Qo4TtYGfGsY(RebarSetModel r)
		{
			if (r.StartSupportIndex <= frUTtpgphPD.SpanIndex)
			{
				return r.EndSupportIndex >= frUTtpgphPD.SpanIndex + 1;
			}
			return false;
		}

		internal string EMxTtdULE8h(BeamRebarType t)
		{
			IEnumerable<string> values = from r in gplTttevJPH
				where r.Type == t
				select $"{r.Quantity}D{r.Diameter}";
			return string.Join("+", values);
		}

		internal static bool SQ5uBsryH8JfIWPXhM1I()
		{
			return PLcnOMrysjYiL5Vos6eJ == null;
		}
	}

	[CompilerGenerated]
	private int vftnDbVp9i4;

	[CompilerGenerated]
	private int aDxnDvbegZK;

	private string ELHnDBQy2H2;

	private string bkvnDGyekRB;

	private string GOOnDhvDNV2;

	private double tApnDwLRUri;

	private string jY5nDQU1NC9;

	private string ghHnD6utQnw;

	private string EYynDr63luR;

	private string sg4nDXFK3BU;

	private string SnVnD0EmNpP;

	private bool JipnD2TxM3k;

	[CompilerGenerated]
	private readonly ObservableCollection<StirrupDistributionOption> RbhnDf7nbov;

	private StirrupDistributionType CZonDICdkll;

	private static object v5diR2hoE44vjwvGt4e6;

	public int SpanIndex
	{
		[CompilerGenerated]
		get
		{
			return vftnDbVp9i4;
		}
		[CompilerGenerated]
		set
		{
			vftnDbVp9i4 = value;
		}
	}

	public int GroupIndex
	{
		[CompilerGenerated]
		get
		{
			return aDxnDvbegZK;
		}
		[CompilerGenerated]
		set
		{
			aDxnDvbegZK = value;
		}
	}

	public string DisplayName
	{
		get
		{
			return ELHnDBQy2H2;
		}
		set
		{
			ELHnDBQy2H2 = value;
			OnPropertyChanged("DisplayName");
		}
	}

	public string Section
	{
		get
		{
			return bkvnDGyekRB;
		}
		set
		{
			bkvnDGyekRB = value;
			OnPropertyChanged("Section");
		}
	}

	public string Length
	{
		get
		{
			return GOOnDhvDNV2;
		}
		set
		{
			GOOnDhvDNV2 = value;
			OnPropertyChanged("Length");
		}
	}

	public double ActualLength
	{
		get
		{
			return tApnDwLRUri;
		}
		set
		{
			tApnDwLRUri = value;
			OnPropertyChanged("ActualLength");
		}
	}

	public string TopMainInfo
	{
		get
		{
			return jY5nDQU1NC9;
		}
		set
		{
			jY5nDQU1NC9 = value;
			OnPropertyChanged("TopMainInfo");
		}
	}

	public string BottomMainInfo
	{
		get
		{
			return ghHnD6utQnw;
		}
		set
		{
			ghHnD6utQnw = value;
			OnPropertyChanged("BottomMainInfo");
		}
	}

	public string TopAddInfo
	{
		get
		{
			return EYynDr63luR;
		}
		set
		{
			EYynDr63luR = value;
			OnPropertyChanged("TopAddInfo");
		}
	}

	public string BottomAddInfo
	{
		get
		{
			return sg4nDXFK3BU;
		}
		set
		{
			sg4nDXFK3BU = value;
			OnPropertyChanged("BottomAddInfo");
		}
	}

	public string StirrupInfo
	{
		get
		{
			return SnVnD0EmNpP;
		}
		set
		{
			SnVnD0EmNpP = value;
			OnPropertyChanged("StirrupInfo");
		}
	}

	public bool IsSelected
	{
		get
		{
			return JipnD2TxM3k;
		}
		set
		{
			JipnD2TxM3k = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public ObservableCollection<StirrupDistributionOption> DistributionOptions
	{
		[CompilerGenerated]
		get
		{
			return RbhnDf7nbov;
		}
	}

	public StirrupDistributionType DistributionType
	{
		get
		{
			return CZonDICdkll;
		}
		set
		{
			if (CZonDICdkll != value)
			{
				CZonDICdkll = value;
				OnPropertyChanged("DistributionType");
			}
		}
	}

	public SlopedBeamSpanNode()
	{
		RbhnDf7nbov = new ObservableCollection<StirrupDistributionOption>
		{
			new StirrupDistributionOption
			{
				Value = StirrupDistributionType.Uniform,
				DisplayName = "Rải đều"
			},
			new StirrupDistributionOption
			{
				Value = StirrupDistributionType.Files3Zone,
				DisplayName = "3 Vùng (Files)"
			}
		};
	}

	public void ivYnDDhTOWa(IEnumerable<RebarSetModel> ienumerable_0)
	{
		_003C_003Ec__DisplayClass45_0 CS_0024_003C_003E8__locals9 = new _003C_003Ec__DisplayClass45_0();
		CS_0024_003C_003E8__locals9.frUTtpgphPD = this;
		if (ienumerable_0 != null)
		{
			CS_0024_003C_003E8__locals9.gplTttevJPH = ienumerable_0.Where((RebarSetModel r) => r.StartSupportIndex <= CS_0024_003C_003E8__locals9.frUTtpgphPD.SpanIndex && r.EndSupportIndex >= CS_0024_003C_003E8__locals9.frUTtpgphPD.SpanIndex + 1);
			TopMainInfo = CS_0024_003C_003E8__locals9.EMxTtdULE8h(BeamRebarType.TopMain);
			BottomMainInfo = CS_0024_003C_003E8__locals9.EMxTtdULE8h(BeamRebarType.BottomMain);
			TopAddInfo = CS_0024_003C_003E8__locals9.EMxTtdULE8h(BeamRebarType.TopAdd);
			BottomAddInfo = CS_0024_003C_003E8__locals9.EMxTtdULE8h(BeamRebarType.BottomAdd);
			RebarSetModel rebarSetModel = CS_0024_003C_003E8__locals9.gplTttevJPH.FirstOrDefault((RebarSetModel r) => r.Type == BeamRebarType.Stirrup);
			if (rebarSetModel == null)
			{
				StirrupInfo = "";
				return;
			}
			string text = ((rebarSetModel.StirrupDist != StirrupDistributionType.Uniform) ? $"a{rebarSetModel.SpacingSupport}/{rebarSetModel.SpacingCenter}" : $"a{rebarSetModel.SpacingSupport}");
			StirrupInfo = "Ø" + rebarSetModel.Diameter + text;
		}
		else
		{
			string text2 = (StirrupInfo = "");
			string text4 = (BottomAddInfo = text2);
			string text6 = (TopAddInfo = text4);
			string topMainInfo = (BottomMainInfo = text6);
			TopMainInfo = topMainInfo;
		}
	}

	internal static bool PCtFI6ho4Nkp4qnsHpbb()
	{
		return v5diR2hoE44vjwvGt4e6 == null;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

[XmlRoot("BeamRebarConfig")]
[XmlType("BeamRebarConfig")]
public class BeamRebarConfig
{
	[CompilerGenerated]
	private List<LongitudinalRebarRule> PFjjSKrItWt;

	[CompilerGenerated]
	private List<StirrupRebarRule> dbjjSEjQ5Mf;

	[CompilerGenerated]
	private bool TxXjS44gAVp = true;

	[CompilerGenerated]
	private List<int> PB6jSoM5P7v;

	[CompilerGenerated]
	private List<int> dnpjSkTEjXt;

	[CompilerGenerated]
	private bool ySDjSALh8NZ;

	[CompilerGenerated]
	private int JG2jSFIakR4 = 100;

	[CompilerGenerated]
	private List<int> lWujSYmfaYh;

	[CompilerGenerated]
	private List<int> HhYjSdE2tsg;

	[CompilerGenerated]
	private double PnCjSpa4xOq = 170.0;

	[CompilerGenerated]
	private bool vdRjSt9uKgb;

	[CompilerGenerated]
	private bool aIrjSz4axSn = true;

	[CompilerGenerated]
	private bool BlyjWV6o0df = true;

	[CompilerGenerated]
	private bool YKfjWnT1sgq;

	[CompilerGenerated]
	private int sqHjWshaMjU = 4;

	[CompilerGenerated]
	private int i7UjWHc4gMx = 8;

	[CompilerGenerated]
	private bool zEPjWUcwKfV;

	private static object KEWJOS65uw1UgDfyYDZj;

	[XmlArrayItem("LongitudinalRebarRule")]
	[XmlArray("LongitudinalRules")]
	public List<LongitudinalRebarRule> LongitudinalRules
	{
		[CompilerGenerated]
		get
		{
			return PFjjSKrItWt;
		}
		[CompilerGenerated]
		set
		{
			PFjjSKrItWt = value;
		}
	}

	[XmlArray("StirrupRules")]
	[XmlArrayItem("StirrupRebarRule")]
	public List<StirrupRebarRule> StirrupRules
	{
		[CompilerGenerated]
		get
		{
			return dbjjSEjQ5Mf;
		}
		[CompilerGenerated]
		set
		{
			dbjjSEjQ5Mf = value;
		}
	}

	[XmlElement("AutoCheckCrack")]
	public bool AutoCheckCrack
	{
		[CompilerGenerated]
		get
		{
			return TxXjS44gAVp;
		}
		[CompilerGenerated]
		set
		{
			TxXjS44gAVp = value;
		}
	}

	[XmlArray("AvailableLongRebars")]
	[XmlArrayItem("int")]
	public List<int> AvailableLongRebars
	{
		[CompilerGenerated]
		get
		{
			return PB6jSoM5P7v;
		}
		[CompilerGenerated]
		set
		{
			PB6jSoM5P7v = value;
		}
	}

	[XmlArray("AvailableStirrupRebars")]
	[XmlArrayItem("int")]
	public List<int> AvailableStirrupRebars
	{
		[CompilerGenerated]
		get
		{
			return dnpjSkTEjXt;
		}
		[CompilerGenerated]
		set
		{
			dnpjSkTEjXt = value;
		}
	}

	[XmlElement("IsSeismicDetailing")]
	public bool IsSeismicDetailing
	{
		[CompilerGenerated]
		get
		{
			return ySDjSALh8NZ;
		}
		[CompilerGenerated]
		set
		{
			ySDjSALh8NZ = value;
		}
	}

	[XmlElement("StirrupSpacingSupport")]
	public int StirrupSpacingSupport
	{
		[CompilerGenerated]
		get
		{
			return JG2jSFIakR4;
		}
		[CompilerGenerated]
		set
		{
			JG2jSFIakR4 = value;
		}
	}

	[XmlArray("AvailableStirrupSupportSpacings")]
	[XmlArrayItem("int")]
	public List<int> AvailableStirrupSupportSpacings
	{
		[CompilerGenerated]
		get
		{
			return lWujSYmfaYh;
		}
		[CompilerGenerated]
		set
		{
			lWujSYmfaYh = value;
		}
	}

	[XmlArray("AvailableStirrupSpacings")]
	[XmlArrayItem("int")]
	public List<int> AvailableStirrupSpacings
	{
		[CompilerGenerated]
		get
		{
			return HhYjSdE2tsg;
		}
		[CompilerGenerated]
		set
		{
			HhYjSdE2tsg = value;
		}
	}

	[XmlElement("StirrupRsw")]
	public double StirrupRsw
	{
		[CompilerGenerated]
		get
		{
			return PnCjSpa4xOq;
		}
		[CompilerGenerated]
		set
		{
			PnCjSpa4xOq = value;
		}
	}

	[XmlElement("HasMigratedSmallSpacings")]
	public bool HasMigratedSmallSpacings
	{
		[CompilerGenerated]
		get
		{
			return vdRjSt9uKgb;
		}
		[CompilerGenerated]
		set
		{
			vdRjSt9uKgb = value;
		}
	}

	[XmlElement("FillL1BeforeL2")]
	public bool FillL1BeforeL2
	{
		[CompilerGenerated]
		get
		{
			return aIrjSz4axSn;
		}
		[CompilerGenerated]
		set
		{
			aIrjSz4axSn = value;
		}
	}

	[XmlElement("EqualSupportReinforcement")]
	public bool EqualSupportReinforcement
	{
		[CompilerGenerated]
		get
		{
			return BlyjWV6o0df;
		}
		[CompilerGenerated]
		set
		{
			BlyjWV6o0df = value;
		}
	}

	[XmlElement("PreferTwoLayers")]
	public bool PreferTwoLayers
	{
		[CompilerGenerated]
		get
		{
			return YKfjWnT1sgq;
		}
		[CompilerGenerated]
		set
		{
			YKfjWnT1sgq = value;
		}
	}

	[XmlElement("MaxDiameterDiffInLayer")]
	public int MaxDiameterDiffInLayer
	{
		[CompilerGenerated]
		get
		{
			return sqHjWshaMjU;
		}
		[CompilerGenerated]
		set
		{
			sqHjWshaMjU = value;
		}
	}

	[XmlElement("MaxDiameterDiffBetweenLayers")]
	public int MaxDiameterDiffBetweenLayers
	{
		[CompilerGenerated]
		get
		{
			return i7UjWHc4gMx;
		}
		[CompilerGenerated]
		set
		{
			i7UjWHc4gMx = value;
		}
	}

	[XmlElement("AllowBiggerAddRebar")]
	public bool AllowBiggerAddRebar
	{
		[CompilerGenerated]
		get
		{
			return zEPjWUcwKfV;
		}
		[CompilerGenerated]
		set
		{
			zEPjWUcwKfV = value;
		}
	}

	public LongitudinalRebarRule cuJjSgQwqRd(double double_1)
	{
		if (LongitudinalRules != null && LongitudinalRules.Count != 0)
		{
			if (double_1 >= 150.0)
			{
				LongitudinalRebarRule longitudinalRebarRule2 = LongitudinalRules.FirstOrDefault((LongitudinalRebarRule r) => !(double_1 < r.MinB) && double_1 <= r.MaxB);
				if (longitudinalRebarRule2 == null)
				{
					LongitudinalRebarRule longitudinalRebarRule3 = LongitudinalRules.OrderByDescending((LongitudinalRebarRule r) => r.MaxB).First();
					if (double_1 < longitudinalRebarRule3.MaxB)
					{
						LongitudinalRebarRule longitudinalRebarRule4 = LongitudinalRules.OrderBy((LongitudinalRebarRule r) => Math.Abs(r.MinB - double_1)).FirstOrDefault();
						if (longitudinalRebarRule4 != null)
						{
							return longitudinalRebarRule4;
						}
						return LongitudinalRules.First();
					}
					return longitudinalRebarRule3;
				}
				return longitudinalRebarRule2;
			}
			LongitudinalRebarRule longitudinalRebarRule5 = LongitudinalRules.FirstOrDefault((LongitudinalRebarRule r) => r.MaxB < 150.0);
			if (longitudinalRebarRule5 != null)
			{
				return longitudinalRebarRule5;
			}
			return new LongitudinalRebarRule("< 150", 0.0, 149.9, 1, 0, 1, 1, "Dam cuc hep, 1 cay/lop");
		}
		return new LongitudinalRebarRule(">0", 0.0, 9999.0, 2, 0, 0, 0);
	}

	public StirrupRebarRule aNQjSam2LHB(double double_1)
	{
		if (StirrupRules != null && StirrupRules.Count != 0)
		{
			if (double_1 >= 150.0)
			{
				StirrupRebarRule stirrupRebarRule = StirrupRules.FirstOrDefault((StirrupRebarRule r) => !(double_1 < r.MinB) && double_1 <= r.MaxB);
				if (stirrupRebarRule != null)
				{
					return stirrupRebarRule;
				}
				StirrupRebarRule stirrupRebarRule2 = StirrupRules.OrderByDescending((StirrupRebarRule r) => r.MaxB).First();
				if (double_1 < stirrupRebarRule2.MaxB)
				{
					StirrupRebarRule stirrupRebarRule3 = StirrupRules.OrderBy((StirrupRebarRule r) => Math.Abs(r.MinB - double_1)).FirstOrDefault();
					if (stirrupRebarRule3 != null)
					{
						return stirrupRebarRule3;
					}
					return StirrupRules.First();
				}
				return stirrupRebarRule2;
			}
			StirrupRebarRule stirrupRebarRule4 = StirrupRules.FirstOrDefault((StirrupRebarRule r) => r.MaxB < 150.0);
			if (stirrupRebarRule4 != null)
			{
				return stirrupRebarRule4;
			}
			return new StirrupRebarRule("< 150", 0.0, 149.9, "2", "d6", "100", "150, 200", "Dai 2 nhanh d6");
		}
		return new StirrupRebarRule(">0", 0.0, 9999.0, 2);
	}

	internal static bool FDmCN6651HK9E7twheJM()
	{
		return KEWJOS65uw1UgDfyYDZj == null;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Annotation.Dimension.Beam.Longitudinal;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam;

using Dimension = Autodesk.Revit.DB.Dimension;
using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class BeamPresentation2DGenerator
{
	private class vsaUqPPHCIBvQXGWwbU1
	{
		[CompilerGenerated]
		private ViewSection DVGPHirisdA;

		[CompilerGenerated]
		private double SQlPHe5kZEj;

		[CompilerGenerated]
		private double qLPPHlb7Wdv;

		[CompilerGenerated]
		private List<RebarInfo> TBLPHMQDEMh;

		[CompilerGenerated]
		private RebarInfo FNQPH97rS9v;

		[CompilerGenerated]
		private Element iu8PHxyPEhb;

		private static object kin7CcXzlGxluIFlgGt3;

		public ViewSection Section
		{
			[CompilerGenerated]
			get
			{
				return DVGPHirisdA;
			}
			[CompilerGenerated]
			set
			{
				DVGPHirisdA = value;
			}
		}

		public double BeamWidth
		{
			[CompilerGenerated]
			get
			{
				return SQlPHe5kZEj;
			}
			[CompilerGenerated]
			set
			{
				SQlPHe5kZEj = value;
			}
		}

		public double BeamHeight
		{
			[CompilerGenerated]
			get
			{
				return qLPPHlb7Wdv;
			}
			[CompilerGenerated]
			set
			{
				qLPPHlb7Wdv = value;
			}
		}

		public List<RebarInfo> CrossingLongs
		{
			[CompilerGenerated]
			get
			{
				return TBLPHMQDEMh;
			}
			[CompilerGenerated]
			set
			{
				TBLPHMQDEMh = value;
			}
		}

		public RebarInfo CrossingStirrup
		{
			[CompilerGenerated]
			get
			{
				return FNQPH97rS9v;
			}
			[CompilerGenerated]
			set
			{
				FNQPH97rS9v = value;
			}
		}

		public Element BeamElement
		{
			[CompilerGenerated]
			get
			{
				return iu8PHxyPEhb;
			}
			[CompilerGenerated]
			set
			{
				iu8PHxyPEhb = value;
			}
		}

		internal static bool cJop85XzMlVpGlBTOrhg()
		{
			return kin7CcXzlGxluIFlgGt3 == null;
		}
	}

	public class gODuQVPHmrghXNaCyOOm
	{
		[CompilerGenerated]
		private XYZ DGwPHjBMUty;

		[CompilerGenerated]
		private double GA9PHNc3RFE;

		[CompilerGenerated]
		private double GyxPHcGxcJH;

		[CompilerGenerated]
		private bool Rl7PHTyu9rV;

		internal static object A0CXbFXzxpnqRlYRQahI;

		public XYZ Point3D
		{
			[CompilerGenerated]
			get
			{
				return DGwPHjBMUty;
			}
			[CompilerGenerated]
			set
			{
				DGwPHjBMUty = value;
			}
		}

		public double WidthFt
		{
			[CompilerGenerated]
			get
			{
				return GA9PHNc3RFE;
			}
			[CompilerGenerated]
			set
			{
				GA9PHNc3RFE = value;
			}
		}

		public double HeightFt
		{
			[CompilerGenerated]
			get
			{
				return GyxPHcGxcJH;
			}
			[CompilerGenerated]
			set
			{
				GyxPHcGxcJH = value;
			}
		}

		public bool IsBeamSupport
		{
			[CompilerGenerated]
			get
			{
				return Rl7PHTyu9rV;
			}
			[CompilerGenerated]
			set
			{
				Rl7PHTyu9rV = value;
			}
		}

		internal static bool TsZxQxXzmpE43iXDRA9j()
		{
			return A0CXbFXzxpnqRlYRQahI == null;
		}
	}

	private class hKIBDqPH34ZN1CVb8ZdP
	{
		[CompilerGenerated]
		private FamilyInstance nDPPHZ8752l;

		[CompilerGenerated]
		private double QIPPHPn3TKr;

		[CompilerGenerated]
		private double VQrPHRNP6tS;

		[CompilerGenerated]
		private double pDAPHJpPrmV;

		[CompilerGenerated]
		private double QOvPHDTWXRS;

		[CompilerGenerated]
		private double Ye2PHbR4ycL;

		internal static object FFqLTSXzNmomNeYdu4JT;

		public FamilyInstance Element
		{
			[CompilerGenerated]
			get
			{
				return nDPPHZ8752l;
			}
			[CompilerGenerated]
			set
			{
				nDPPHZ8752l = value;
			}
		}

		public double MinU
		{
			[CompilerGenerated]
			get
			{
				return QIPPHPn3TKr;
			}
			[CompilerGenerated]
			set
			{
				QIPPHPn3TKr = value;
			}
		}

		public double MaxU
		{
			[CompilerGenerated]
			get
			{
				return VQrPHRNP6tS;
			}
			[CompilerGenerated]
			set
			{
				VQrPHRNP6tS = value;
			}
		}

		public double MinV
		{
			[CompilerGenerated]
			get
			{
				return pDAPHJpPrmV;
			}
			[CompilerGenerated]
			set
			{
				pDAPHJpPrmV = value;
			}
		}

		public double MaxV
		{
			[CompilerGenerated]
			get
			{
				return QOvPHDTWXRS;
			}
			[CompilerGenerated]
			set
			{
				QOvPHDTWXRS = value;
			}
		}

		public double CenterV
		{
			[CompilerGenerated]
			get
			{
				return Ye2PHbR4ycL;
			}
			[CompilerGenerated]
			set
			{
				Ye2PHbR4ycL = value;
			}
		}

		internal static bool LmsvkSXzcIUwOZ5v9Ve5()
		{
			return FFqLTSXzNmomNeYdu4JT == null;
		}
	}

	private class KQkKcjPHv6ll4SvNTfZ9
	{
		[CompilerGenerated]
		private Element gKAPHB6tOgt;

		[CompilerGenerated]
		private double fXrPHGxY1WG;

		[CompilerGenerated]
		private double OCJPHh12ksF;

		[CompilerGenerated]
		private double vcYPHwxhvQM;

		[CompilerGenerated]
		private double hfkPHQRleCt;

		[CompilerGenerated]
		private double U2mPH6XeUEA;

		internal static object NUGmoFXz39GWB0Ff7LY1;

		public Element Element
		{
			[CompilerGenerated]
			get
			{
				return gKAPHB6tOgt;
			}
			[CompilerGenerated]
			set
			{
				gKAPHB6tOgt = value;
			}
		}

		public double CenterU
		{
			[CompilerGenerated]
			get
			{
				return fXrPHGxY1WG;
			}
			[CompilerGenerated]
			set
			{
				fXrPHGxY1WG = value;
			}
		}

		public double MinU
		{
			[CompilerGenerated]
			get
			{
				return OCJPHh12ksF;
			}
			[CompilerGenerated]
			set
			{
				OCJPHh12ksF = value;
			}
		}

		public double MaxU
		{
			[CompilerGenerated]
			get
			{
				return vcYPHwxhvQM;
			}
			[CompilerGenerated]
			set
			{
				vcYPHwxhvQM = value;
			}
		}

		public double MinV
		{
			[CompilerGenerated]
			get
			{
				return hfkPHQRleCt;
			}
			[CompilerGenerated]
			set
			{
				hfkPHQRleCt = value;
			}
		}

		public double MaxV
		{
			[CompilerGenerated]
			get
			{
				return U2mPH6XeUEA;
			}
			[CompilerGenerated]
			set
			{
				U2mPH6XeUEA = value;
			}
		}

		internal static bool UnPpU3XzZpTtexK6rOiD()
		{
			return NUGmoFXz39GWB0Ff7LY1 == null;
		}
	}

	private class j8uvwxPHrwnUf8Z9uMho
	{
		[CompilerGenerated]
		private double SdMPH2XDnOn;

		[CompilerGenerated]
		private double OgVPHfP2GQ1;

		[CompilerGenerated]
		private double iYWPHImSqou;

		[CompilerGenerated]
		private bool vHMPHyGmIVy;

		[CompilerGenerated]
		private double Cf3PHS2H13m;

		[CompilerGenerated]
		private double thGPHW1g4fO;

		[CompilerGenerated]
		private bool LiePH826bac;

		[CompilerGenerated]
		private double OvCPH5AfTmM;

		[CompilerGenerated]
		private double JALPHuAXDkD;

		[CompilerGenerated]
		private Element iGHPH1QYMie;

		[CompilerGenerated]
		private List<KQkKcjPHv6ll4SvNTfZ9> F5UPH7UWpPX = new List<KQkKcjPHv6ll4SvNTfZ9>();

		private static object NDS9XfXzRk1w6fw319xm;

		public double CenterU
		{
			[CompilerGenerated]
			get
			{
				return SdMPH2XDnOn;
			}
			[CompilerGenerated]
			set
			{
				SdMPH2XDnOn = value;
			}
		}

		public double MinU
		{
			[CompilerGenerated]
			get
			{
				return OgVPHfP2GQ1;
			}
			[CompilerGenerated]
			set
			{
				OgVPHfP2GQ1 = value;
			}
		}

		public double MaxU
		{
			[CompilerGenerated]
			get
			{
				return iYWPHImSqou;
			}
			[CompilerGenerated]
			set
			{
				iYWPHImSqou = value;
			}
		}

		public bool HasUpperSupport
		{
			[CompilerGenerated]
			get
			{
				return vHMPHyGmIVy;
			}
			[CompilerGenerated]
			set
			{
				vHMPHyGmIVy = value;
			}
		}

		public double UpperMinU
		{
			[CompilerGenerated]
			get
			{
				return Cf3PHS2H13m;
			}
			[CompilerGenerated]
			set
			{
				Cf3PHS2H13m = value;
			}
		}

		public double UpperMaxU
		{
			[CompilerGenerated]
			get
			{
				return thGPHW1g4fO;
			}
			[CompilerGenerated]
			set
			{
				thGPHW1g4fO = value;
			}
		}

		public bool HasFoundation
		{
			[CompilerGenerated]
			get
			{
				return LiePH826bac;
			}
			[CompilerGenerated]
			set
			{
				LiePH826bac = value;
			}
		}

		public double FoundMinU
		{
			[CompilerGenerated]
			get
			{
				return OvCPH5AfTmM;
			}
			[CompilerGenerated]
			set
			{
				OvCPH5AfTmM = value;
			}
		}

		public double FoundMaxU
		{
			[CompilerGenerated]
			get
			{
				return JALPHuAXDkD;
			}
			[CompilerGenerated]
			set
			{
				JALPHuAXDkD = value;
			}
		}

		public Element FoundationElement
		{
			[CompilerGenerated]
			get
			{
				return iGHPH1QYMie;
			}
			[CompilerGenerated]
			set
			{
				iGHPH1QYMie = value;
			}
		}

		public List<KQkKcjPHv6ll4SvNTfZ9> Segments
		{
			[CompilerGenerated]
			get
			{
				return F5UPH7UWpPX;
			}
			[CompilerGenerated]
			set
			{
				F5UPH7UWpPX = value;
			}
		}

		public double MSTPHXRyZd0(bool bool_2)
		{
			if (!bool_2 || !HasFoundation)
			{
				if (HasUpperSupport)
				{
					return UpperMinU;
				}
				if (!HasFoundation)
				{
					return MinU;
				}
				return FoundMinU;
			}
			return FoundMinU;
		}

		public double oujPH04kcbY(bool bool_2)
		{
			if (!bool_2 || !HasFoundation)
			{
				if (!HasUpperSupport)
				{
					if (HasFoundation)
					{
						return FoundMaxU;
					}
					return MaxU;
				}
				return UpperMaxU;
			}
			return FoundMaxU;
		}

		internal static bool UcihnnXzJtbXPNgvWcg4()
		{
			return NDS9XfXzRk1w6fw319xm == null;
		}
	}

	private class q60xknPHOTo6egJ86hyh
	{
		[CompilerGenerated]
		private int qHXPHqoM0Yr;

		[CompilerGenerated]
		private j8uvwxPHrwnUf8Z9uMho MGUPHg7WiSq;

		[CompilerGenerated]
		private j8uvwxPHrwnUf8Z9uMho nHXPHam2JCD;

		[CompilerGenerated]
		private double X9BPHKsumV6;

		[CompilerGenerated]
		private double mkCPHExcCL1;

		[CompilerGenerated]
		private double x59PH4Jr8nU;

		[CompilerGenerated]
		private double MjkPHohYXjj;

		internal static object Nr3xOEXzbEnZQaZTQAD1;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return qHXPHqoM0Yr;
			}
			[CompilerGenerated]
			set
			{
				qHXPHqoM0Yr = value;
			}
		}

		public j8uvwxPHrwnUf8Z9uMho LeftCol
		{
			[CompilerGenerated]
			get
			{
				return MGUPHg7WiSq;
			}
			[CompilerGenerated]
			set
			{
				MGUPHg7WiSq = value;
			}
		}

		public j8uvwxPHrwnUf8Z9uMho RightCol
		{
			[CompilerGenerated]
			get
			{
				return nHXPHam2JCD;
			}
			[CompilerGenerated]
			set
			{
				nHXPHam2JCD = value;
			}
		}

		public double ClearStartU
		{
			[CompilerGenerated]
			get
			{
				return X9BPHKsumV6;
			}
			[CompilerGenerated]
			set
			{
				X9BPHKsumV6 = value;
			}
		}

		public double ClearEndU
		{
			[CompilerGenerated]
			get
			{
				return mkCPHExcCL1;
			}
			[CompilerGenerated]
			set
			{
				mkCPHExcCL1 = value;
			}
		}

		public double L
		{
			[CompilerGenerated]
			get
			{
				return x59PH4Jr8nU;
			}
			[CompilerGenerated]
			set
			{
				x59PH4Jr8nU = value;
			}
		}

		public double MidSpanU
		{
			[CompilerGenerated]
			get
			{
				return MjkPHohYXjj;
			}
			[CompilerGenerated]
			set
			{
				MjkPHohYXjj = value;
			}
		}

		internal static bool cbEZUmXzvcoeWtTsbEth()
		{
			return Nr3xOEXzbEnZQaZTQAD1 == null;
		}
	}

	private class RebarInfo
	{
		[CompilerGenerated]
		private Rebar JRYPHkWOKZJ;

		[CompilerGenerated]
		private double X82PHAH1fUa;

		[CompilerGenerated]
		private double p46PHFPGT65;

		[CompilerGenerated]
		private double UFrPHYORmnk;

		[CompilerGenerated]
		private double yn6PHdv4sTv;

		[CompilerGenerated]
		private double Is6PHpfxiNx;

		[CompilerGenerated]
		private string VeSPHtWY4Nx;

		[CompilerGenerated]
		private string tpvPHzK4FhY;

		[CompilerGenerated]
		private string fOOPUVyGXYb;

		[CompilerGenerated]
		private double JF7PUnxvsBM;

		[CompilerGenerated]
		private double EUFPUsTp7oW;

		[CompilerGenerated]
		private string n5HPUHCxIp5;

		[CompilerGenerated]
		private string sPAPUUiIc1E;

		[CompilerGenerated]
		private double Qo6PULbsaPm;

		[CompilerGenerated]
		private double bGoPUC16dG2;

		[CompilerGenerated]
		private List<(double, double, double, double)> JOmPUiI8FQl;

		private static object S5QaMLXzGuEf2TxQJWD5;

		public Rebar RebarElement
		{
			[CompilerGenerated]
			get
			{
				return JRYPHkWOKZJ;
			}
			[CompilerGenerated]
			set
			{
				JRYPHkWOKZJ = value;
			}
		}

		public double MinU
		{
			[CompilerGenerated]
			get
			{
				return X82PHAH1fUa;
			}
			[CompilerGenerated]
			set
			{
				X82PHAH1fUa = value;
			}
		}

		public double MaxU
		{
			[CompilerGenerated]
			get
			{
				return p46PHFPGT65;
			}
			[CompilerGenerated]
			set
			{
				p46PHFPGT65 = value;
			}
		}

		public double CenterU
		{
			[CompilerGenerated]
			get
			{
				return UFrPHYORmnk;
			}
			[CompilerGenerated]
			set
			{
				UFrPHYORmnk = value;
			}
		}

		public double V
		{
			[CompilerGenerated]
			get
			{
				return yn6PHdv4sTv;
			}
			[CompilerGenerated]
			set
			{
				yn6PHdv4sTv = value;
			}
		}

		public double Diameter
		{
			[CompilerGenerated]
			get
			{
				return Is6PHpfxiNx;
			}
			[CompilerGenerated]
			set
			{
				Is6PHpfxiNx = value;
			}
		}

		public string StableReference
		{
			[CompilerGenerated]
			get
			{
				return VeSPHtWY4Nx;
			}
			[CompilerGenerated]
			set
			{
				VeSPHtWY4Nx = value;
			}
		}

		public string LeftVerticalRef
		{
			[CompilerGenerated]
			get
			{
				return tpvPHzK4FhY;
			}
			[CompilerGenerated]
			set
			{
				tpvPHzK4FhY = value;
			}
		}

		public string RightVerticalRef
		{
			[CompilerGenerated]
			get
			{
				return fOOPUVyGXYb;
			}
			[CompilerGenerated]
			set
			{
				fOOPUVyGXYb = value;
			}
		}

		public double LeftVerticalU
		{
			[CompilerGenerated]
			get
			{
				return JF7PUnxvsBM;
			}
			[CompilerGenerated]
			set
			{
				JF7PUnxvsBM = value;
			}
		}

		public double RightVerticalU
		{
			[CompilerGenerated]
			get
			{
				return EUFPUsTp7oW;
			}
			[CompilerGenerated]
			set
			{
				EUFPUsTp7oW = value;
			}
		}

		public string StartPointRef
		{
			[CompilerGenerated]
			get
			{
				return n5HPUHCxIp5;
			}
			[CompilerGenerated]
			set
			{
				n5HPUHCxIp5 = value;
			}
		}

		public string EndPointRef
		{
			[CompilerGenerated]
			get
			{
				return sPAPUUiIc1E;
			}
			[CompilerGenerated]
			set
			{
				sPAPUUiIc1E = value;
			}
		}

		public double StartPointU
		{
			[CompilerGenerated]
			get
			{
				return Qo6PULbsaPm;
			}
			[CompilerGenerated]
			set
			{
				Qo6PULbsaPm = value;
			}
		}

		public double EndPointU
		{
			[CompilerGenerated]
			get
			{
				return bGoPUC16dG2;
			}
			[CompilerGenerated]
			set
			{
				bGoPUC16dG2 = value;
			}
		}

		public List<(double U1, double V1, double U2, double V2)> GeometrySegments
		{
			[CompilerGenerated]
			get
			{
				return JOmPUiI8FQl;
			}
			[CompilerGenerated]
			set
			{
				JOmPUiI8FQl = value;
			}
		}

		internal static bool ntXDsEXzhWxOqoW6PGcK()
		{
			return S5QaMLXzGuEf2TxQJWD5 == null;
		}
	}

	private class gbmpTcPUeNC1i3hKoO4F
	{
		[CompilerGenerated]
		private double LJWPUlivlpn;

		[CompilerGenerated]
		private double YuNPUMuEcuk;

		[CompilerGenerated]
		private double vqpPU9nTRD2;

		[CompilerGenerated]
		private bool tPOPUxNIrEj;

		internal static object fIBbbkXzQgl85klYf6iJ;

		public double U
		{
			[CompilerGenerated]
			get
			{
				return LJWPUlivlpn;
			}
			[CompilerGenerated]
			set
			{
				LJWPUlivlpn = value;
			}
		}

		public double ElbowU
		{
			[CompilerGenerated]
			get
			{
				return YuNPUMuEcuk;
			}
			[CompilerGenerated]
			set
			{
				YuNPUMuEcuk = value;
			}
		}

		public double FilterU
		{
			[CompilerGenerated]
			get
			{
				return vqpPU9nTRD2;
			}
			[CompilerGenerated]
			set
			{
				vqpPU9nTRD2 = value;
			}
		}

		public bool IsRightSide
		{
			[CompilerGenerated]
			get
			{
				return tPOPUxNIrEj;
			}
			[CompilerGenerated]
			set
			{
				tPOPUxNIrEj = value;
			}
		}

		internal static bool Mr7dbkXz68qAef9xiUjv()
		{
			return fIBbbkXzQgl85klYf6iJ == null;
		}
	}

	private class BWG3qvPUmFIDHuBVIjNe
	{
		[CompilerGenerated]
		private double S4fPUjJOvPw;

		[CompilerGenerated]
		private string QxgPUNy8n7M;

		[CompilerGenerated]
		private double k5APUc3RNjR;

		private static object M04Cs5XzXYSFnCsd6Bs0;

		public double U
		{
			[CompilerGenerated]
			get
			{
				return S4fPUjJOvPw;
			}
			[CompilerGenerated]
			set
			{
				S4fPUjJOvPw = value;
			}
		}

		public string Type
		{
			[CompilerGenerated]
			get
			{
				return QxgPUNy8n7M;
			}
			[CompilerGenerated]
			set
			{
				QxgPUNy8n7M = value;
			}
		}

		public double Depth
		{
			[CompilerGenerated]
			get
			{
				return k5APUc3RNjR;
			}
			[CompilerGenerated]
			set
			{
				k5APUc3RNjR = value;
			}
		}

		internal static bool fUf802Xz0vWX1mE3ccPK()
		{
			return M04Cs5XzXYSFnCsd6Bs0 == null;
		}
	}

	private class IV2PigPUTYwhi4xauHEO
	{
		[CompilerGenerated]
		private Element EBbPU3sWNnJ;

		[CompilerGenerated]
		private double u6NPUZKXhl6;

		[CompilerGenerated]
		private double IvoPUPQYn0Y;

		private static object T8nmICXzfXDwgW7OU5Yk;

		public Element Element
		{
			[CompilerGenerated]
			get
			{
				return EBbPU3sWNnJ;
			}
			[CompilerGenerated]
			set
			{
				EBbPU3sWNnJ = value;
			}
		}

		public double MinU
		{
			[CompilerGenerated]
			get
			{
				return u6NPUZKXhl6;
			}
			[CompilerGenerated]
			set
			{
				u6NPUZKXhl6 = value;
			}
		}

		public double MaxU
		{
			[CompilerGenerated]
			get
			{
				return IvoPUPQYn0Y;
			}
			[CompilerGenerated]
			set
			{
				IvoPUPQYn0Y = value;
			}
		}

		internal static bool GFIsaYXzIBEZKSg2qjvP()
		{
			return T8nmICXzfXDwgW7OU5Yk == null;
		}
	}

	private class tjRv4qPURe41aomTA2Ub
	{
		[CompilerGenerated]
		private double TepPUJmxgE7;

		[CompilerGenerated]
		private double tKHPUDH4frb;

		[CompilerGenerated]
		private string oApPUb0R6CN;

		[CompilerGenerated]
		private Reference scIPUvqxSKc;

		private static object KjZbYHXzSUanpc4jGGqD;

		public double U
		{
			[CompilerGenerated]
			get
			{
				return TepPUJmxgE7;
			}
			[CompilerGenerated]
			set
			{
				TepPUJmxgE7 = value;
			}
		}

		public double V
		{
			[CompilerGenerated]
			get
			{
				return tKHPUDH4frb;
			}
			[CompilerGenerated]
			set
			{
				tKHPUDH4frb = value;
			}
		}

		public string RefStr
		{
			[CompilerGenerated]
			get
			{
				return oApPUb0R6CN;
			}
			[CompilerGenerated]
			set
			{
				oApPUb0R6CN = value;
			}
		}

		public Reference DirectRef
		{
			[CompilerGenerated]
			get
			{
				return scIPUvqxSKc;
			}
			[CompilerGenerated]
			set
			{
				scIPUvqxSKc = value;
			}
		}

		internal static bool QZ8sLtXzWh5PgOAgHPh2()
		{
			return KjZbYHXzSUanpc4jGGqD == null;
		}
	}

	private class Pla0A7PUBenWFc1hl5IT
	{
		[CompilerGenerated]
		private RebarInfo W0SPUGUlps6;

		[CompilerGenerated]
		private double Cs0PUhAJxRW;

		[CompilerGenerated]
		private double nmEPUw8xWui;

		[CompilerGenerated]
		private double stmPUQrXZCU;

		private static object EuNKHlXz5G8mI0ejVXcU;

		public RebarInfo RebarInfo
		{
			[CompilerGenerated]
			get
			{
				return W0SPUGUlps6;
			}
			[CompilerGenerated]
			set
			{
				W0SPUGUlps6 = value;
			}
		}

		public double LocalX
		{
			[CompilerGenerated]
			get
			{
				return Cs0PUhAJxRW;
			}
			[CompilerGenerated]
			set
			{
				Cs0PUhAJxRW = value;
			}
		}

		public double LocalY
		{
			[CompilerGenerated]
			get
			{
				return nmEPUw8xWui;
			}
			[CompilerGenerated]
			set
			{
				nmEPUw8xWui = value;
			}
		}

		public double LocalZ
		{
			[CompilerGenerated]
			get
			{
				return stmPUQrXZCU;
			}
			[CompilerGenerated]
			set
			{
				stmPUQrXZCU = value;
			}
		}

		internal static bool EI01v2XzujEh08gtx10m()
		{
			return EuNKHlXz5G8mI0ejVXcU == null;
		}
	}

	private class jauH28PU6247PdBvuxGG
	{
		[CompilerGenerated]
		private double HFOPUreb0lG;

		[CompilerGenerated]
		private List<Pla0A7PUBenWFc1hl5IT> qfnPUXHxvcP = new List<Pla0A7PUBenWFc1hl5IT>();

		internal static object kIJy1bXz7VAvsFhEYPtX;

		public double LocalY
		{
			[CompilerGenerated]
			get
			{
				return HFOPUreb0lG;
			}
			[CompilerGenerated]
			set
			{
				HFOPUreb0lG = value;
			}
		}

		public List<Pla0A7PUBenWFc1hl5IT> Rebars
		{
			[CompilerGenerated]
			get
			{
				return qfnPUXHxvcP;
			}
			[CompilerGenerated]
			set
			{
				qfnPUXHxvcP = value;
			}
		}

		internal static bool JwhwaHXzOZLfY6RHQSkY()
		{
			return kIJy1bXz7VAvsFhEYPtX == null;
		}
	}

	private class ChFVnXPU0r6ScUAcc1xr
	{
		[CompilerGenerated]
		private double ElBPU2NVUMl;

		[CompilerGenerated]
		private double cq7PUfU5tL0;

		[CompilerGenerated]
		private double eHvPUI1EHsm;

		[CompilerGenerated]
		private string oTyPUyAFqwJ;

		internal static object Xc2EZqXzggVgK9CulncQ;

		public double SuppressMinU
		{
			[CompilerGenerated]
			get
			{
				return ElBPU2NVUMl;
			}
			[CompilerGenerated]
			set
			{
				ElBPU2NVUMl = value;
			}
		}

		public double SuppressMaxU
		{
			[CompilerGenerated]
			get
			{
				return cq7PUfU5tL0;
			}
			[CompilerGenerated]
			set
			{
				cq7PUfU5tL0 = value;
			}
		}

		public double ReplacementU
		{
			[CompilerGenerated]
			get
			{
				return eHvPUI1EHsm;
			}
			[CompilerGenerated]
			set
			{
				eHvPUI1EHsm = value;
			}
		}

		public string ReplacementRefStr
		{
			[CompilerGenerated]
			get
			{
				return oTyPUyAFqwJ;
			}
			[CompilerGenerated]
			set
			{
				oTyPUyAFqwJ = value;
			}
		}

		internal static bool y1X1BXXzaelyRmI7h5OF()
		{
			return Xc2EZqXzggVgK9CulncQ == null;
		}
	}

	private class PkwRIXPUSm3XxFK514Ik
	{
		[CompilerGenerated]
		private hKIBDqPH34ZN1CVb8ZdP ds8PUWfol8q;

		[CompilerGenerated]
		private double Nj4PU87LlDG;

		internal static object HWO4mpXzEQlGX8LpOWbN;

		public hKIBDqPH34ZN1CVb8ZdP Beam
		{
			[CompilerGenerated]
			get
			{
				return ds8PUWfol8q;
			}
			[CompilerGenerated]
			set
			{
				ds8PUWfol8q = value;
			}
		}

		public double U
		{
			[CompilerGenerated]
			get
			{
				return Nj4PU87LlDG;
			}
			[CompilerGenerated]
			set
			{
				Nj4PU87LlDG = value;
			}
		}

		internal static bool ENubHyXz4QIxMwH7MfC5()
		{
			return HWO4mpXzEQlGX8LpOWbN == null;
		}
	}

	private class McoMuTPU5qSRV4dwnayM
	{
		[CompilerGenerated]
		private Reference V7TPUuaAd3y;

		[CompilerGenerated]
		private XYZ QH6PU1XN5gm;

		[CompilerGenerated]
		private double FvKPU73xmew;

		[CompilerGenerated]
		private bool ax9PUOIroZj;

		internal static object HDfubpXzkyKLBAQMFyxp;

		public Reference Reference
		{
			[CompilerGenerated]
			get
			{
				return V7TPUuaAd3y;
			}
			[CompilerGenerated]
			set
			{
				V7TPUuaAd3y = value;
			}
		}

		public XYZ Point
		{
			[CompilerGenerated]
			get
			{
				return QH6PU1XN5gm;
			}
			[CompilerGenerated]
			set
			{
				QH6PU1XN5gm = value;
			}
		}

		public double Distance
		{
			[CompilerGenerated]
			get
			{
				return FvKPU73xmew;
			}
			[CompilerGenerated]
			set
			{
				FvKPU73xmew = value;
			}
		}

		public bool IsSymbolGeometry
		{
			[CompilerGenerated]
			get
			{
				return ax9PUOIroZj;
			}
			[CompilerGenerated]
			set
			{
				ax9PUOIroZj = value;
			}
		}

		internal static bool lAy0XKXzAqETeYApnFGO()
		{
			return HDfubpXzkyKLBAQMFyxp == null;
		}
	}

	private readonly UIApplication HpqUIjCv8Ut;

	private readonly Document q2NUING5odW;

	private readonly object K3HUIcfVotc;

	private readonly List<FamilyInstance> Nm9UITlvMSX;

	[CompilerGenerated]
	private int oh8UI35hoYl = 25;

	[CompilerGenerated]
	private double mOkUIZlLWGL = 1.75;

	[CompilerGenerated]
	private double XxOUIPcGcIG = 2.0;

	[CompilerGenerated]
	private double BlaUIRQTu3j = 5.5;

	[CompilerGenerated]
	private double gXYUIJju1BU = 6.5;

	[CompilerGenerated]
	private string TUFUID2e1KG = "Thép dọc";

	[CompilerGenerated]
	private ElementId BWVUIbuvMXn = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId rfLUIvaZc6H = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId yotUIBVtHMJ = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId ry6UIGU8EV0 = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId iRmUIhyGHBo = ElementId.InvalidElementId;

	[CompilerGenerated]
	private double TfOUIwJ1uA2 = 3.0;

	[CompilerGenerated]
	private double XS4UIQfeOet = 210.0;

	[CompilerGenerated]
	private double srPUI6mncUI = 550.0;

	[CompilerGenerated]
	private double jAwUIrT288I = 12.0;

	[CompilerGenerated]
	private bool AbuUIXHNaSS = true;

	[CompilerGenerated]
	private bool N03UI0KI9ij = true;

	[CompilerGenerated]
	private bool AKOUI2Upx4e = true;

	[CompilerGenerated]
	private bool XtvUIf1ThAJ = true;

	[CompilerGenerated]
	private bool iE2UIIDmVWm = true;

	[CompilerGenerated]
	private bool b6xUIyHU1Wl = true;

	[CompilerGenerated]
	private bool FqhUISOFGp2 = true;

	[CompilerGenerated]
	private bool Qu6UIWe4Jte = true;

	[CompilerGenerated]
	private bool tTRUI85r7i1;

	[CompilerGenerated]
	private bool oNNUI5arush;

	[CompilerGenerated]
	private bool KhcUIuyEHkN;

	[CompilerGenerated]
	private string H2QUI1HVGrY = "Default";

	[CompilerGenerated]
	private double qYuUI7ZXVwV = 300.0;

	[CompilerGenerated]
	private double a25UIOTI580 = 7.0;

	[CompilerGenerated]
	private double U6HUIqlWT9l = 0.5;

	[CompilerGenerated]
	private double eToUIgEmfbB = 12.0;

	[CompilerGenerated]
	private double seFUIaqQesC = 2.0;

	[CompilerGenerated]
	private double olDUIKC6ATD = 100.0;

	[CompilerGenerated]
	private double rHBUIETCaJ5 = 6.0;

	[CompilerGenerated]
	private double OJFUI4LuZIF = 4.0;

	[CompilerGenerated]
	private bool Ic3UIoqgnbF = true;

	[CompilerGenerated]
	private bool VMmUIkSgOAx = true;

	[CompilerGenerated]
	private bool T1PUIA3tVOg = true;

	[CompilerGenerated]
	private bool v1JUIF8QKw8 = true;

	[CompilerGenerated]
	private bool ve0UIYbsvPG = true;

	[CompilerGenerated]
	private bool yoJUIdNFXv2 = true;

	[CompilerGenerated]
	private ElementId tIUUIp4Cfo5 = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId RQIUItaVFSh = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId vKfUIzQJWec = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId r3jUyV2BmGu = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId FykUynXw6Cv = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId JRaUystTRCK = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId B0tUyHONfHc = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId WNAUyU75sOM = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId IFuUyLL6X3k = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId PSbUyCIjbtw = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId mTwUyiC7qAs = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId aBoUyeKLcyc = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId ejMUylVwb9H = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId j3OUyMI2QGF = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId tSlUy9ZRuB6 = ElementId.InvalidElementId;

	[CompilerGenerated]
	private ElementId XMhUyxApD0c = ElementId.InvalidElementId;

	[CompilerGenerated]
	private string vanUym5RuJC;

	[CompilerGenerated]
	private bool OIBUyj27N1C;

	[CompilerGenerated]
	private readonly List<ViewSection> K8PUyNK7Mn9 = new List<ViewSection>();

	[CompilerGenerated]
	private List<gODuQVPHmrghXNaCyOOm> UqoUycHQaYh = new List<gODuQVPHmrghXNaCyOOm>();

	[CompilerGenerated]
	private List<XYZ> yIfUyTB9ONs = new List<XYZ>();

	[CompilerGenerated]
	private bool SaZUy33i48i;

	[CompilerGenerated]
	private bool syrUyZqyAAn;

	private XYZ NNkUyPb8ZM5;

	private XYZ xjnUyR2ItBw;

	private XYZ muTUyJZVfEv;

	private XYZ rD8UyDOMwA9;

	private double FoXUybJJpIM = 0.0032808398950131233;

	private double f4iUyvXcgEV;

	private double yiWUyBtXyt2;

	internal static object Q6DSOwwGSQJ2TWOyYMk9;

	public int Scale
	{
		[CompilerGenerated]
		get
		{
			return oh8UI35hoYl;
		}
		[CompilerGenerated]
		set
		{
			oh8UI35hoYl = value;
		}
	}

	public double CutLengthPaper
	{
		[CompilerGenerated]
		get
		{
			return mOkUIZlLWGL;
		}
		[CompilerGenerated]
		set
		{
			mOkUIZlLWGL = value;
		}
	}

	public double ModelGapPaper
	{
		[CompilerGenerated]
		get
		{
			return XxOUIPcGcIG;
		}
		[CompilerGenerated]
		set
		{
			XxOUIPcGcIG = value;
		}
	}

	public double ModelTextHeightPaper
	{
		[CompilerGenerated]
		get
		{
			return BlaUIRQTu3j;
		}
		[CompilerGenerated]
		set
		{
			BlaUIRQTu3j = value;
		}
	}

	public double ModelDimGapPaper
	{
		[CompilerGenerated]
		get
		{
			return gXYUIJju1BU;
		}
		[CompilerGenerated]
		set
		{
			gXYUIJju1BU = value;
		}
	}

	public string LineStyleName
	{
		[CompilerGenerated]
		get
		{
			return TUFUID2e1KG;
		}
		[CompilerGenerated]
		set
		{
			TUFUID2e1KG = value;
		}
	}

	public ElementId StirrupTagTypeId
	{
		[CompilerGenerated]
		get
		{
			return BWVUIbuvMXn;
		}
		[CompilerGenerated]
		set
		{
			BWVUIbuvMXn = value;
		}
	}

	public ElementId LongitudinalTagLeftTypeId
	{
		[CompilerGenerated]
		get
		{
			return rfLUIvaZc6H;
		}
		[CompilerGenerated]
		set
		{
			rfLUIvaZc6H = value;
		}
	}

	public ElementId LongitudinalTagRightTypeId
	{
		[CompilerGenerated]
		get
		{
			return yotUIBVtHMJ;
		}
		[CompilerGenerated]
		set
		{
			yotUIBVtHMJ = value;
		}
	}

	public ElementId DimensionTypeId
	{
		[CompilerGenerated]
		get
		{
			return ry6UIGU8EV0;
		}
		[CompilerGenerated]
		set
		{
			ry6UIGU8EV0 = value;
		}
	}

	public ElementId SpotElevationTypeId
	{
		[CompilerGenerated]
		get
		{
			return iRmUIhyGHBo;
		}
		[CompilerGenerated]
		set
		{
			iRmUIhyGHBo = value;
		}
	}

	public double ModelDimOffsetPaper
	{
		[CompilerGenerated]
		get
		{
			return TfOUIwJ1uA2;
		}
		[CompilerGenerated]
		set
		{
			TfOUIwJ1uA2 = value;
		}
	}

	public double SectionOffsetMm
	{
		[CompilerGenerated]
		get
		{
			return XS4UIQfeOet;
		}
		[CompilerGenerated]
		set
		{
			XS4UIQfeOet = value;
		}
	}

	public double TagOffsetMm
	{
		[CompilerGenerated]
		get
		{
			return srPUI6mncUI;
		}
		[CompilerGenerated]
		set
		{
			srPUI6mncUI = value;
		}
	}

	public double TagElbowLengthPaper
	{
		[CompilerGenerated]
		get
		{
			return jAwUIrT288I;
		}
		[CompilerGenerated]
		set
		{
			jAwUIrT288I = value;
		}
	}

	public bool OptionDrawCuts
	{
		[CompilerGenerated]
		get
		{
			return AbuUIXHNaSS;
		}
		[CompilerGenerated]
		set
		{
			AbuUIXHNaSS = value;
		}
	}

	public bool OptionTagLongitudinal
	{
		[CompilerGenerated]
		get
		{
			return N03UI0KI9ij;
		}
		[CompilerGenerated]
		set
		{
			N03UI0KI9ij = value;
		}
	}

	public bool OptionTagStirrup
	{
		[CompilerGenerated]
		get
		{
			return AKOUI2Upx4e;
		}
		[CompilerGenerated]
		set
		{
			AKOUI2Upx4e = value;
		}
	}

	public bool OptionDrawDims
	{
		[CompilerGenerated]
		get
		{
			return XtvUIf1ThAJ;
		}
		[CompilerGenerated]
		set
		{
			XtvUIf1ThAJ = value;
		}
	}

	public bool OptionAutoSection
	{
		[CompilerGenerated]
		get
		{
			return iE2UIIDmVWm;
		}
		[CompilerGenerated]
		set
		{
			iE2UIIDmVWm = value;
		}
	}

	public bool OptionMcnAddToSheet
	{
		[CompilerGenerated]
		get
		{
			return b6xUIyHU1Wl;
		}
		[CompilerGenerated]
		set
		{
			b6xUIyHU1Wl = value;
		}
	}

	public bool OptionClear2D
	{
		[CompilerGenerated]
		get
		{
			return FqhUISOFGp2;
		}
		[CompilerGenerated]
		set
		{
			FqhUISOFGp2 = value;
		}
	}

	public bool OptionTagElevation
	{
		[CompilerGenerated]
		get
		{
			return Qu6UIWe4Jte;
		}
		[CompilerGenerated]
		set
		{
			Qu6UIWe4Jte = value;
		}
	}

	public bool OptionDetectPerpBeamAsSupport
	{
		[CompilerGenerated]
		get
		{
			return tTRUI85r7i1;
		}
		[CompilerGenerated]
		set
		{
			tTRUI85r7i1 = value;
		}
	}

	public bool OptionSkipRebarSetStirrup
	{
		[CompilerGenerated]
		get
		{
			return oNNUI5arush;
		}
		[CompilerGenerated]
		set
		{
			oNNUI5arush = value;
		}
	}

	public bool OptionUseFoundationForTagAndMcn
	{
		[CompilerGenerated]
		get
		{
			return KhcUIuyEHkN;
		}
		[CompilerGenerated]
		set
		{
			KhcUIuyEHkN = value;
		}
	}

	public string McnTemplateName
	{
		[CompilerGenerated]
		get
		{
			return H2QUI1HVGrY;
		}
		[CompilerGenerated]
		set
		{
			H2QUI1HVGrY = value;
		}
	}

	public double McnTagOffset
	{
		[CompilerGenerated]
		get
		{
			return qYuUI7ZXVwV;
		}
		[CompilerGenerated]
		set
		{
			qYuUI7ZXVwV = value;
		}
	}

	public double McnTagHeight
	{
		[CompilerGenerated]
		get
		{
			return a25UIOTI580;
		}
		[CompilerGenerated]
		set
		{
			a25UIOTI580 = value;
		}
	}

	public double McnTagPadding
	{
		[CompilerGenerated]
		get
		{
			return U6HUIqlWT9l;
		}
		[CompilerGenerated]
		set
		{
			U6HUIqlWT9l = value;
		}
	}

	public double McnMaxDeviation
	{
		[CompilerGenerated]
		get
		{
			return eToUIgEmfbB;
		}
		[CompilerGenerated]
		set
		{
			eToUIgEmfbB = value;
		}
	}

	public double McnRebarOffsetFactor
	{
		[CompilerGenerated]
		get
		{
			return seFUIaqQesC;
		}
		[CompilerGenerated]
		set
		{
			seFUIaqQesC = value;
		}
	}

	public double McnOuterTagGap
	{
		[CompilerGenerated]
		get
		{
			return olDUIKC6ATD;
		}
		[CompilerGenerated]
		set
		{
			olDUIKC6ATD = value;
		}
	}

	public double McnDimTagOffset
	{
		[CompilerGenerated]
		get
		{
			return rHBUIETCaJ5;
		}
		[CompilerGenerated]
		set
		{
			rHBUIETCaJ5 = value;
		}
	}

	public double McnOuterTagSpacing
	{
		[CompilerGenerated]
		get
		{
			return OJFUI4LuZIF;
		}
		[CompilerGenerated]
		set
		{
			OJFUI4LuZIF = value;
		}
	}

	public bool McnCreateDim
	{
		[CompilerGenerated]
		get
		{
			return Ic3UIoqgnbF;
		}
		[CompilerGenerated]
		set
		{
			Ic3UIoqgnbF = value;
		}
	}

	public bool McnCreateMainTag
	{
		[CompilerGenerated]
		get
		{
			return VMmUIkSgOAx;
		}
		[CompilerGenerated]
		set
		{
			VMmUIkSgOAx = value;
		}
	}

	public bool McnCreateStirrupTag
	{
		[CompilerGenerated]
		get
		{
			return T1PUIA3tVOg;
		}
		[CompilerGenerated]
		set
		{
			T1PUIA3tVOg = value;
		}
	}

	public bool McnCreateSideTag
	{
		[CompilerGenerated]
		get
		{
			return v1JUIF8QKw8;
		}
		[CompilerGenerated]
		set
		{
			v1JUIF8QKw8 = value;
		}
	}

	public bool McnCreateSpot
	{
		[CompilerGenerated]
		get
		{
			return ve0UIYbsvPG;
		}
		[CompilerGenerated]
		set
		{
			ve0UIYbsvPG = value;
		}
	}

	public bool McnCreateBreakLine
	{
		[CompilerGenerated]
		get
		{
			return yoJUIdNFXv2;
		}
		[CompilerGenerated]
		set
		{
			yoJUIdNFXv2 = value;
		}
	}

	public ElementId McnMainTagTypeId
	{
		[CompilerGenerated]
		get
		{
			return tIUUIp4Cfo5;
		}
		[CompilerGenerated]
		set
		{
			tIUUIp4Cfo5 = value;
		}
	}

	public ElementId McnSingleRebarTagTypeId
	{
		[CompilerGenerated]
		get
		{
			return RQIUItaVFSh;
		}
		[CompilerGenerated]
		set
		{
			RQIUItaVFSh = value;
		}
	}

	public ElementId McnStirrupRightTagTypeId
	{
		[CompilerGenerated]
		get
		{
			return vKfUIzQJWec;
		}
		[CompilerGenerated]
		set
		{
			vKfUIzQJWec = value;
		}
	}

	public ElementId McnStirrupLeftTagTypeId
	{
		[CompilerGenerated]
		get
		{
			return r3jUyV2BmGu;
		}
		[CompilerGenerated]
		set
		{
			r3jUyV2BmGu = value;
		}
	}

	public ElementId McnMultiRebarTagTypeId
	{
		[CompilerGenerated]
		get
		{
			return FykUynXw6Cv;
		}
		[CompilerGenerated]
		set
		{
			FykUynXw6Cv = value;
		}
	}

	public ElementId McnDimTypeId
	{
		[CompilerGenerated]
		get
		{
			return JRaUystTRCK;
		}
		[CompilerGenerated]
		set
		{
			JRaUystTRCK = value;
		}
	}

	public ElementId McnSpotTypeId
	{
		[CompilerGenerated]
		get
		{
			return B0tUyHONfHc;
		}
		[CompilerGenerated]
		set
		{
			B0tUyHONfHc = value;
		}
	}

	public ElementId McnBreakLineTypeId
	{
		[CompilerGenerated]
		get
		{
			return WNAUyU75sOM;
		}
		[CompilerGenerated]
		set
		{
			WNAUyU75sOM = value;
		}
	}

	public ElementId McdViewTemplatePxId
	{
		[CompilerGenerated]
		get
		{
			return IFuUyLL6X3k;
		}
		[CompilerGenerated]
		set
		{
			IFuUyLL6X3k = value;
		}
	}

	public ElementId McdViewTemplatePyId
	{
		[CompilerGenerated]
		get
		{
			return PSbUyCIjbtw;
		}
		[CompilerGenerated]
		set
		{
			PSbUyCIjbtw = value;
		}
	}

	public ElementId McnDetailViewTypePxId
	{
		[CompilerGenerated]
		get
		{
			return mTwUyiC7qAs;
		}
		[CompilerGenerated]
		set
		{
			mTwUyiC7qAs = value;
		}
	}

	public ElementId McnDetailViewTypePyId
	{
		[CompilerGenerated]
		get
		{
			return aBoUyeKLcyc;
		}
		[CompilerGenerated]
		set
		{
			aBoUyeKLcyc = value;
		}
	}

	public ElementId McnViewTemplatePxId
	{
		[CompilerGenerated]
		get
		{
			return ejMUylVwb9H;
		}
		[CompilerGenerated]
		set
		{
			ejMUylVwb9H = value;
		}
	}

	public ElementId McnViewTemplatePyId
	{
		[CompilerGenerated]
		get
		{
			return j3OUyMI2QGF;
		}
		[CompilerGenerated]
		set
		{
			j3OUyMI2QGF = value;
		}
	}

	public ElementId McdViewportTypeId
	{
		[CompilerGenerated]
		get
		{
			return tSlUy9ZRuB6;
		}
		[CompilerGenerated]
		set
		{
			tSlUy9ZRuB6 = value;
		}
	}

	public ElementId McnViewportTypeId
	{
		[CompilerGenerated]
		get
		{
			return XMhUyxApD0c;
		}
		[CompilerGenerated]
		set
		{
			XMhUyxApD0c = value;
		}
	}

	public string BeamMarkOverride
	{
		[CompilerGenerated]
		get
		{
			return vanUym5RuJC;
		}
		[CompilerGenerated]
		set
		{
			vanUym5RuJC = value;
		}
	}

	public bool SuppressAlertMessages
	{
		[CompilerGenerated]
		get
		{
			return OIBUyj27N1C;
		}
		[CompilerGenerated]
		set
		{
			OIBUyj27N1C = value;
		}
	}

	public List<ViewSection> CreatedMcnViews
	{
		[CompilerGenerated]
		get
		{
			return K8PUyNK7Mn9;
		}
	}

	public List<gODuQVPHmrghXNaCyOOm> ExplicitCanvasSupports
	{
		[CompilerGenerated]
		get
		{
			return UqoUycHQaYh;
		}
		[CompilerGenerated]
		set
		{
			UqoUycHQaYh = value;
		}
	}

	public List<XYZ> ExplicitSecondaryBeamPoints
	{
		[CompilerGenerated]
		get
		{
			return yIfUyTB9ONs;
		}
		[CompilerGenerated]
		set
		{
			yIfUyTB9ONs = value;
		}
	}

	public bool HasLeftBreak
	{
		[CompilerGenerated]
		get
		{
			return SaZUy33i48i;
		}
		[CompilerGenerated]
		set
		{
			SaZUy33i48i = value;
		}
	}

	public bool HasRightBreak
	{
		[CompilerGenerated]
		get
		{
			return syrUyZqyAAn;
		}
		[CompilerGenerated]
		set
		{
			syrUyZqyAAn = value;
		}
	}

	public BeamPresentation2DGenerator(UIApplication uiapplication_1, List<FamilyInstance> list_4, View view_0 = null)
	{
		HpqUIjCv8Ut = uiapplication_1;
		q2NUING5odW = uiapplication_1.ActiveUIDocument.Document;
		K3HUIcfVotc = view_0 ?? uiapplication_1.ActiveUIDocument.ActiveView;
		Nm9UITlvMSX = list_4;
	}

	private double jMZU24Njw2G(double double_19)
	{
		return double_19 * (double)Scale * FoXUybJJpIM;
	}

	private XYZ wWlU2ohi0Jk(double double_19, double double_20)
	{
		return NNkUyPb8ZM5 + double_19 * rD8UyDOMwA9 + double_20 * muTUyJZVfEv;
	}

	public bool lOxU2kq3l2e()
	{
		CreatedMcnViews.Clear();
		if (OptionAutoSection)
		{
			ViewFamilyType viewFamilyType = q2NUING5odW.GetElement(McnDetailViewTypePxId) as ViewFamilyType;
			ViewFamilyType viewFamilyType2 = q2NUING5odW.GetElement(McnDetailViewTypePyId) as ViewFamilyType;
			if (viewFamilyType == null || (viewFamilyType.ViewFamily != ViewFamily.Detail && viewFamilyType.ViewFamily != ViewFamily.Section) || viewFamilyType2 == null || (viewFamilyType2.ViewFamily != ViewFamily.Detail && viewFamilyType2.ViewFamily != ViewFamily.Section))
			{
				if (!SuppressAlertMessages)
				{
					TaskDialog.Show("HT Structural", "Detail View Type MCN PX hoặc PY không hợp lệ!");
				}
				return false;
			}
		}
		using Transaction transaction = new Transaction(q2NUING5odW, "HT Structural: Trinh Bay Dam 2D");
		transaction.Start();
		try
		{
			NNkUyPb8ZM5 = ((View)K3HUIcfVotc).Origin;
			xjnUyR2ItBw = ((View)K3HUIcfVotc).ViewDirection;
			muTUyJZVfEv = ((View)K3HUIcfVotc).UpDirection;
			rD8UyDOMwA9 = ((View)K3HUIcfVotc).RightDirection;
			ElementId elementId = ((!(Math.Abs(rD8UyDOMwA9.X) >= Math.Abs(rD8UyDOMwA9.Y))) ? McdViewTemplatePyId : McdViewTemplatePxId);
			if (elementId != null && elementId != ElementId.InvalidElementId)
			{
				try
				{
					((View)K3HUIcfVotc).ViewTemplateId = elementId;
				}
				catch
				{
				}
			}
			try
			{
				BeamSectionHelper.lBwUSZsvVk8(q2NUING5odW, (View)K3HUIcfVotc, Scale);
			}
			catch
			{
				try
				{
					if (((View)K3HUIcfVotc).Scale != Scale)
					{
						((View)K3HUIcfVotc).Scale = Scale;
					}
				}
				catch
				{
				}
			}
			if (OptionClear2D)
			{
				CHhU2AidWue();
			}
			List<hKIBDqPH34ZN1CVb8ZdP> u2F45XcZ = gETU2F45XcZ();
			List<j8uvwxPHrwnUf8Z9uMho> list = pONUfHgD8wT(u2F45XcZ);
			double minU = u2F45XcZ.First().MinU;
			double maxU = u2F45XcZ.Last().MaxU;
			double double_ = u2F45XcZ.Min((hKIBDqPH34ZN1CVb8ZdP b) => b.MinV);
			double double_2 = u2F45XcZ.Max((hKIBDqPH34ZN1CVb8ZdP b) => b.MaxV);
			f4iUyvXcgEV = double_;
			yiWUyBtXyt2 = double_2;
			List<IV2PigPUTYwhi4xauHEO> list2 = yPbUf5nbHUB(u2F45XcZ, minU, maxU, double_, double_2);
			List<Rebar> list3 = qgFUfLl1wuD(u2F45XcZ);
			UZcUf12lQs6(list, list2, list3, minU, maxU);
			if (list.Count >= 2)
			{
				List<q60xknPHOTo6egJ86hyh> list4 = AEdUfUB7gJv(list);
				try
				{
					List<string> list5 = new List<string>();
					list5.Add($"colGroups count: {list.Count}");
					for (int num = 0; num < list.Count; num++)
					{
						list5.Add($"colGroups[{num}]: CenterU={list[num].CenterU * 304.8}, MinU={list[num].MinU * 304.8}, MaxU={list[num].MaxU * 304.8}");
					}
					list5.Add($"spans count: {list4.Count}");
					for (int num2 = 0; num2 < list4.Count; num2++)
					{
						list5.Add($"spans[{num2}]: ClearStartU={list4[num2].ClearStartU * 304.8}, ClearEndU={list4[num2].ClearEndU * 304.8}, L={list4[num2].L * 304.8}");
					}
					File.WriteAllLines("f:\\00_HtCode\\debug_log.txt", list5);
				}
				catch
				{
				}
				i9xUfCTM90F(list3, u2F45XcZ, list, out var list_, out var list_2, out var list_3, out var list_4);
				double minU2 = u2F45XcZ.First().MinU;
				double maxU2 = u2F45XcZ.Last().MaxU;
				if (HasLeftBreak && list.Count > 0)
				{
					minU2 = list.First().MinU;
				}
				if (HasRightBreak && list.Count > 0)
				{
					maxU2 = list.Last().MaxU;
				}
				if (HasLeftBreak || HasRightBreak)
				{
					double BrgPUEmnUo1 = minU2 - 50.0 * FoXUybJJpIM;
					double OB3PU4pQZCs = maxU2 + 50.0 * FoXUybJJpIM;
					list_ = list_.Where((RebarInfo s) => !(s.MaxU < BrgPUEmnUo1) && s.MinU <= OB3PU4pQZCs).ToList();
					list_2 = list_2.Where((RebarInfo r) => !(r.MaxU < BrgPUEmnUo1) && r.MinU <= OB3PU4pQZCs).ToList();
					list_3 = list_3.Where((RebarInfo r) => !(r.MaxU < BrgPUEmnUo1) && r.MinU <= OB3PU4pQZCs).ToList();
					list_4 = list_4.Where((RebarInfo r) => !(r.MaxU < BrgPUEmnUo1) && r.MinU <= OB3PU4pQZCs).ToList();
				}
				double num3 = u2F45XcZ.Min((hKIBDqPH34ZN1CVb8ZdP b) => b.MinV);
				double num4 = u2F45XcZ.Max((hKIBDqPH34ZN1CVb8ZdP b) => b.MaxV);
				double num5 = jMZU24Njw2G(ModelGapPaper);
				double num6 = jMZU24Njw2G(ModelDimGapPaper);
				double num7 = jMZU24Njw2G(ModelTextHeightPaper);
				int num8 = mtbUflBBp2Q(list_2, list4, list, minU2, maxU2, bool_20: true);
				int num9 = mtbUflBBp2Q(list_3, list4, list, minU2, maxU2, bool_20: false);
				double num10 = num4 + num5 + num7 / 2.0 + (double)num8 * num7;
				double num11 = num10 + jMZU24Njw2G(2.5);
				double num12 = num3 - num5 - num7 / 2.0 - (double)num9 * num7 - jMZU24Njw2G(ModelDimOffsetPaper);
				double num13 = num12 - num6;
				try
				{
					List<string> list6 = new List<string>();
					list6.Add($"--- RUN AT {DateTime.Now} ---");
					list6.Add($"Scale: {Scale}");
					list6.Add($"beamMinV: {num3 * 304.8}, beamMaxV: {num4 * 304.8}, beamHeight: {(num4 - num3) * 304.8}");
					list6.Add($"maxTopLayers: {num8}, maxBotLayers: {num9}");
					list6.Add($"modelGap: {num5 * 304.8}, modelTextHeight: {num7 * 304.8}");
					list6.Add($"topStirrupTagV: {num10 * 304.8}, topDimV: {num11 * 304.8}");
					list6.Add($"allRebars: {list3.Count}, topRebars: {list_2.Count}, bottomRebars: {list_3.Count}");
					list6.Add($"SortedBeams Count: {u2F45XcZ.Count}");
					foreach (hKIBDqPH34ZN1CVb8ZdP item in u2F45XcZ)
					{
						list6.Add($"  Beam ID: {item.Element.Id.bqynAg4Pog4()}, Name: {item.Element.Name}, MinU: {item.MinU * 304.8}, MaxU: {item.MaxU * 304.8}, MinV: {item.MinV * 304.8}, MaxV: {item.MaxV * 304.8}, Height: {(item.MaxV - item.MinV) * 304.8}");
					}
					File.AppendAllLines("f:\\00_HtCode\\debug_log.txt", list6);
				}
				catch
				{
				}
				OU9Uf7IU7Yk(num11, num13);
				if (OptionDrawCuts)
				{
					xjIUf9fRgEF(list_2, list_3, list_4, minU2, maxU2);
				}
				if (list_.Count > 0)
				{
					foreach (RebarInfo item2 in list_)
					{
						try
						{
							Rebar rebarElement = item2.RebarElement;
							if (rebarElement.LayoutRule == RebarLayoutRule.NumberWithSpacing)
							{
								continue;
							}
							RebarBarType obj6 = q2NUING5odW.GetElement(rebarElement.GetTypeId()) as RebarBarType;
							object obj7;
							if (obj6 == null)
							{
								obj7 = null;
							}
							else
							{
								obj7 = obj6.Name;
								if (obj7 != null)
								{
									goto IL_0db2;
								}
							}
							obj7 = "";
							goto IL_0db2;
							IL_0db2:
							string text = (string)obj7;
							if (text.Contains("D6") || text.Contains("D8"))
							{
								rebarElement.SetPresentationMode((View)K3HUIcfVotc, RebarPresentationMode.FirstLast);
							}
						}
						catch
						{
						}
					}
				}
				if (OptionTagStirrup && list_.Count > 0)
				{
					tFxUfxgrq5w(list_, list4, num10, minU2, maxU2);
				}
				if (OptionTagLongitudinal)
				{
					okVUfjgYtFK(list_2, list_3, list_4, list4, list, num3, num4, num8, num9, minU2, maxU2);
				}
				kk8UfJ1wIv2(list, u2F45XcZ, num3, num4);
				if (OptionTagElevation)
				{
					KhNUfbraNvl(u2F45XcZ, list4, minU2 - 180.0 * FoXUybJJpIM);
				}
				List<vsaUqPPHCIBvQXGWwbU1> list7 = null;
				if (OptionAutoSection)
				{
					list7 = oaSUfhREQMG(u2F45XcZ, list4, list);
				}
				transaction.Commit();
				if (OptionDrawDims)
				{
					using Transaction transaction2 = new Transaction(q2NUING5odW, "HT Structural: Ve Dimension 2D");
					try
					{
						transaction2.Start();
						q2NUING5odW.Regenerate();
						lk5UfN8DR4q(u2F45XcZ, list, list4, list_, list_2, list_3, list2, num11, num12, num13, minU2, maxU2);
						transaction2.Commit();
					}
					catch (Exception ex)
					{
						C4eUfDfa9P5("Loi khi ve Dimension doc dam: " + ex.Message + "\n" + ex.StackTrace);
						if (transaction2.GetStatus() == TransactionStatus.Started)
						{
							transaction2.RollBack();
						}
					}
				}
				if (list7 != null && list7.Count > 0)
				{
					using Transaction transaction3 = new Transaction(q2NUING5odW, "HT Structural: Ve ghi chu MCN");
					transaction3.Start();
					q2NUING5odW.Regenerate();
					foreach (vsaUqPPHCIBvQXGWwbU1 item3 in list7)
					{
						try
						{
							rm5UfYBYySb(item3.Section, item3.BeamWidth, item3.BeamHeight, item3.CrossingLongs, item3.CrossingStirrup, item3.BeamElement as FamilyInstance);
						}
						catch (Exception ex2)
						{
							Console.WriteLine("Loi ghi chu MCN: " + ex2.Message);
						}
					}
					if (OptionMcnAddToSheet)
					{
						try
						{
							Viewport viewport = new FilteredElementCollector(q2NUING5odW).OfClass(typeof(Viewport)).Cast<Viewport>().FirstOrDefault((Viewport viewport_0) => viewport_0.ViewId == ((Element)K3HUIcfVotc).Id);
							if (viewport != null)
							{
								ElementId sheetId = viewport.SheetId;
								XYZ boxCenter = viewport.GetBoxCenter();
								Outline boxOutline = viewport.GetBoxOutline();
								if (McdViewportTypeId != ElementId.InvalidElementId && viewport.GetTypeId() != McdViewportTypeId)
								{
									viewport.ChangeTypeId(McdViewportTypeId);
								}
								double num14 = boxOutline.MaximumPoint.X + 0.08202099737532809;
								double y = boxCenter.Y;
								foreach (vsaUqPPHCIBvQXGWwbU1 item4 in list7)
								{
									if (Viewport.CanAddViewToSheet(q2NUING5odW, sheetId, item4.Section.Id))
									{
										XYZ point = new XYZ(num14, y, 0.0);
										Viewport viewport2 = Viewport.Create(q2NUING5odW, sheetId, item4.Section.Id, point);
										if (McnViewportTypeId != ElementId.InvalidElementId)
										{
											viewport2.ChangeTypeId(McnViewportTypeId);
										}
										Outline boxOutline2 = viewport2.GetBoxOutline();
										double num15 = boxOutline2.MaximumPoint.X - boxOutline2.MinimumPoint.X;
										num14 = num14 + num15 + 5.0 / 762.0;
									}
								}
							}
						}
						catch (Exception ex3)
						{
							Console.WriteLine("Loi dua view vao Sheet: " + ex3.Message);
						}
					}
					transaction3.Commit();
				}
				return true;
			}
			if (!SuppressAlertMessages)
			{
				TaskDialog.Show("HT Structural", "Khong tim thay du 2 cot ho tro giao cat chuoi dam de phan tich nhip!");
			}
			transaction.RollBack();
			return false;
		}
		catch (Exception ex4)
		{
			TaskDialog.Show("HT Structural - Error", "Loi trong qua trinh trinh bay dam 2D: " + ex4.Message + "\n" + ex4.StackTrace);
			transaction.RollBack();
			return false;
		}
	}

	private void CHhU2AidWue()
	{
		FilteredElementCollector filteredElementCollector = new FilteredElementCollector(q2NUING5odW, ((Element)K3HUIcfVotc).Id);
		List<ElementId> list = new List<ElementId>();
		ElementId elementId = fNLUf6dArOq();
		foreach (Element item in filteredElementCollector)
		{
			if (!(item is DetailCurve detailCurve))
			{
				if (!(item is IndependentTag))
				{
					if (item is Dimension)
					{
						list.Add(item.Id);
					}
					else if (!(item is FamilyInstance familyInstance))
					{
						if (item is SpotDimension)
						{
							list.Add(item.Id);
						}
					}
					else if (familyInstance.Symbol.FamilyName.Contains("Break Line") || familyInstance.Symbol.Name.Contains("Break Line"))
					{
						list.Add(item.Id);
					}
				}
				else
				{
					list.Add(item.Id);
				}
			}
			else if (q2NUING5odW.GetElement(detailCurve.LineStyle.Id) is GraphicsStyle graphicsStyle && (graphicsStyle.Name == LineStyleName || detailCurve.LineStyle.Id == elementId))
			{
				list.Add(item.Id);
			}
		}
		if (list.Count > 0)
		{
			q2NUING5odW.Delete(list);
		}
	}

	private List<hKIBDqPH34ZN1CVb8ZdP> gETU2F45XcZ()
	{
		List<hKIBDqPH34ZN1CVb8ZdP> list = new List<hKIBDqPH34ZN1CVb8ZdP>();
		foreach (FamilyInstance item in Nm9UITlvMSX)
		{
			if (!(item.Location is LocationCurve locationCurve))
			{
				continue;
			}
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
			double val = (endPoint - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
			double val2 = (endPoint2 - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
			double minU = Math.Min(val, val2);
			double maxU = Math.Max(val, val2);
			double num = double.MaxValue;
			double num2 = double.MinValue;
			Options options = new Options
			{
				View = (View)K3HUIcfVotc,
				ComputeReferences = true
			};
			GeometryElement geometryElement = ((Element)item).get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item2 in geometryElement)
				{
					if (!(item2 is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						XYZ xYZ = face.ComputeNormal(new UV(0.5, 0.5));
						if (Math.Abs(xYZ.Z) > 0.95)
						{
							double val3 = (from edge_0 in face.EdgeLoops.Cast<EdgeArray>().SelectMany((EdgeArray el) => el.Cast<Edge>())
								select edge_0.AsCurve().GetEndPoint(0).Z - NNkUyPb8ZM5.Z).FirstOrDefault();
							if (xYZ.Z <= 0.95)
							{
								num = Math.Min(num, val3);
							}
							else
							{
								num2 = Math.Max(num2, val3);
							}
						}
					}
				}
			}
			if (num == double.MaxValue || num2 == double.MinValue)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox((View)K3HUIcfVotc) ?? ((Element)item).get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					num = -300.0 * FoXUybJJpIM;
					num2 = 300.0 * FoXUybJJpIM;
				}
				else
				{
					num = boundingBoxXYZ.Min.Z - NNkUyPb8ZM5.Z;
					num2 = boundingBoxXYZ.Max.Z - NNkUyPb8ZM5.Z;
				}
			}
			list.Add(new hKIBDqPH34ZN1CVb8ZdP
			{
				Element = item,
				MinU = minU,
				MaxU = maxU,
				MinV = num,
				MaxV = num2,
				CenterV = (num + num2) / 2.0
			});
		}
		return list.OrderBy((hKIBDqPH34ZN1CVb8ZdP b) => b.MinU).ToList();
	}

	private void doLU2YZrHjG(Element element_0, double double_19, double double_20, out double double_21, out double double_22)
	{
		double_21 = double.MaxValue;
		double_22 = double.MinValue;
		try
		{
			using Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				DhRU2twZeBV(geometryElement, double_19, double_20, ref double_21, ref double_22);
				if (!(double_21 < double_22) || double_21 == double.MaxValue || double_22 == double.MinValue)
				{
					int num = ((element_0.Category != null) ? element_0.Category.Id.bqynAg4Pog4() : 0);
					if (num == -2001330 || num == -2001300)
					{
						double_21 = double.MaxValue;
						double_22 = double.MinValue;
						pR8UfnE4TYG(geometryElement, ref double_21, ref double_22);
					}
				}
			}
		}
		catch
		{
		}
		if (double_21 >= double_22 || double_21 == double.MaxValue || double_22 == double.MinValue)
		{
			kueU2dkwbh6(element_0, out double_21, out double_22);
		}
	}

	private void kueU2dkwbh6(Element element_0, out double double_19, out double double_20)
	{
		double_19 = double.MaxValue;
		double_20 = double.MinValue;
		if (element_0 is FamilyInstance && element_0.Category != null && element_0.Category.Id.bqynAg4Pog4() == -2001330)
		{
			try
			{
				using Options options = new Options
				{
					DetailLevel = ViewDetailLevel.Fine
				};
				GeometryElement geometryElement = element_0.get_Geometry(options);
				if (geometryElement != null)
				{
					pR8UfnE4TYG(geometryElement, ref double_19, ref double_20);
				}
			}
			catch
			{
			}
		}
		if (!(double_19 >= double_20) && double_19 != double.MaxValue && double_20 != double.MinValue)
		{
			return;
		}
		double_19 = double.MaxValue;
		double_20 = double.MinValue;
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)K3HUIcfVotc) ?? element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			double_19 = 0.0;
			double_20 = 0.0;
			return;
		}
		Transform transform = boundingBoxXYZ.Transform ?? Transform.Identity;
		XYZ[] array = new XYZ[8]
		{
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
			new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
			new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z)
		};
		foreach (XYZ point in array)
		{
			double num = (transform.OfPoint(point) - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
			if (num < double_19)
			{
				double_19 = num;
			}
			if (num > double_20)
			{
				double_20 = num;
			}
		}
	}

	private void G8KU2pL6Yg6(FamilyInstance familyInstance_0, double double_19, double double_20, out double double_21, out double double_22)
	{
		double_21 = double.MaxValue;
		double_22 = double.MinValue;
		double num = HAmU2zvbedu(familyInstance_0);
		LocationCurve locationCurve = familyInstance_0.Location as LocationCurve;
		double num2 = 0.0;
		if (locationCurve != null && locationCurve.Curve != null)
		{
			num2 = Math.Abs((locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0)).Normalize().DotProduct(rD8UyDOMwA9));
		}
		if (!(num2 > 0.08))
		{
			try
			{
				using Options options = new Options
				{
					DetailLevel = ViewDetailLevel.Fine
				};
				GeometryElement geometryElement = ((Element)familyInstance_0).get_Geometry(options);
				if (geometryElement != null)
				{
					DhRU2twZeBV(geometryElement, double_19 - 250.0 * FoXUybJJpIM, double_20 + 250.0 * FoXUybJJpIM, ref double_21, ref double_22);
				}
			}
			catch
			{
			}
			if (double_21 < double_22 && double_21 != double.MaxValue && double_22 != double.MinValue)
			{
				double num3 = double_22 - double_21;
				if (num3 >= 50.0 * FoXUybJJpIM && num3 <= Math.Max(num * 2.5, 2500.0 * FoXUybJJpIM))
				{
					return;
				}
			}
		}
		double_21 = double.MaxValue;
		double_22 = double.MinValue;
		if (locationCurve == null || !(locationCurve.Curve != null))
		{
			kueU2dkwbh6(familyInstance_0, out double_21, out double_22);
			return;
		}
		XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
		XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
		double num4 = (endPoint - NNkUyPb8ZM5).DotProduct(xjnUyR2ItBw);
		double num5 = (endPoint2 - NNkUyPb8ZM5).DotProduct(xjnUyR2ItBw);
		double num6 = 0.5 * (double_19 + double_20);
		XYZ xYZ;
		if (Math.Abs(num5 - num4) > 1E-06)
		{
			double val = (num6 - num4) / (num5 - num4);
			val = Math.Max(0.0, Math.Min(1.0, val));
			xYZ = endPoint + val * (endPoint2 - endPoint);
		}
		else
		{
			xYZ = 0.5 * (endPoint + endPoint2);
		}
		double num7 = (xYZ - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
		double num8 = num / 2.0;
		double_21 = num7 - num8;
		double_22 = num7 + num8;
	}

	private void DhRU2twZeBV(GeometryElement geometryElement_0, double double_19, double double_20, ref double double_21, ref double double_22)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (item is Solid { Volume: not (<=0.0) } solid)
			{
				foreach (Face face in solid.Faces)
				{
					foreach (EdgeArray edgeLoop in face.EdgeLoops)
					{
						foreach (Edge item2 in edgeLoop)
						{
							Curve curve = item2.AsCurve();
							if (curve == null)
							{
								continue;
							}
							for (int i = 0; i <= 1; i++)
							{
								XYZ endPoint = curve.GetEndPoint(i);
								double num = (endPoint - NNkUyPb8ZM5).DotProduct(xjnUyR2ItBw);
								if (!(num < double_19) && num <= double_20)
								{
									double num2 = (endPoint - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
									if (num2 < double_21)
									{
										double_21 = num2;
									}
									if (num2 > double_22)
									{
										double_22 = num2;
									}
								}
							}
						}
					}
				}
			}
			else if (item is GeometryInstance geometryInstance)
			{
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (instanceGeometry != null)
				{
					DhRU2twZeBV(instanceGeometry, double_19, double_20, ref double_21, ref double_22);
				}
			}
		}
	}

	private double HAmU2zvbedu(FamilyInstance familyInstance_0)
	{
		if (familyInstance_0?.Symbol != null)
		{
			Parameter parameter = ((Element)familyInstance_0.Symbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH) ?? ((Element)familyInstance_0.Symbol).get_Parameter(BuiltInParameter.FAMILY_WIDTH_PARAM) ?? familyInstance_0.Symbol.LookupParameter("b") ?? familyInstance_0.Symbol.LookupParameter("B") ?? familyInstance_0.Symbol.LookupParameter("Width") ?? familyInstance_0.Symbol.LookupParameter("Chieu rong") ?? familyInstance_0.Symbol.LookupParameter("Chiều rộng") ?? familyInstance_0.Symbol.LookupParameter("bf");
			if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double && parameter.AsDouble() > 1E-06)
			{
				return parameter.AsDouble();
			}
		}
		if (familyInstance_0 != null)
		{
			Parameter parameter2 = familyInstance_0.LookupParameter("b") ?? familyInstance_0.LookupParameter("B") ?? familyInstance_0.LookupParameter("Width") ?? familyInstance_0.LookupParameter("Chieu rong") ?? familyInstance_0.LookupParameter("Chiều rộng");
			if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.Double && parameter2.AsDouble() > 1E-06)
			{
				return parameter2.AsDouble();
			}
		}
		return 200.0 * FoXUybJJpIM;
	}

	private double NSqUfVekS4c(FamilyInstance familyInstance_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		if (familyInstance_0?.Symbol != null)
		{
			Parameter parameter = ((Element)familyInstance_0.Symbol).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT) ?? ((Element)familyInstance_0.Symbol).get_Parameter(BuiltInParameter.FAMILY_HEIGHT_PARAM) ?? familyInstance_0.Symbol.LookupParameter("h") ?? familyInstance_0.Symbol.LookupParameter("H") ?? familyInstance_0.Symbol.LookupParameter("Height") ?? familyInstance_0.Symbol.LookupParameter("Chieu cao") ?? familyInstance_0.Symbol.LookupParameter("Chiều cao") ?? familyInstance_0.Symbol.LookupParameter("D") ?? familyInstance_0.Symbol.LookupParameter("d");
			if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double && parameter.AsDouble() > 1E-06)
			{
				return parameter.AsDouble();
			}
		}
		if (familyInstance_0 != null)
		{
			Parameter parameter2 = familyInstance_0.LookupParameter("h") ?? familyInstance_0.LookupParameter("H") ?? familyInstance_0.LookupParameter("Height") ?? familyInstance_0.LookupParameter("Chieu cao") ?? familyInstance_0.LookupParameter("Chiều cao");
			if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.Double && parameter2.AsDouble() > 1E-06)
			{
				return parameter2.AsDouble();
			}
		}
		if (boundingBoxXYZ_0 == null)
		{
			return 0.0;
		}
		return boundingBoxXYZ_0.Max.Z - boundingBoxXYZ_0.Min.Z;
	}

	private void pR8UfnE4TYG(GeometryElement geometryElement_0, ref double double_19, ref double double_20)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						pR8UfnE4TYG(instanceGeometry, ref double_19, ref double_20);
					}
				}
				continue;
			}
			foreach (Face face in solid.Faces)
			{
				foreach (EdgeArray edgeLoop in face.EdgeLoops)
				{
					foreach (Edge item2 in edgeLoop)
					{
						double val = (item2.AsCurve().GetEndPoint(0) - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
						double_19 = Math.Min(double_19, val);
						double_20 = Math.Max(double_20, val);
					}
				}
			}
		}
	}

	private BoundingBoxIntersectsFilter B3bUfs6Yqsk(List<hKIBDqPH34ZN1CVb8ZdP> list_4, double double_19)
	{
		double num = double.MaxValue;
		double num2 = double.MaxValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MinValue;
		double num6 = double.MinValue;
		bool flag = false;
		foreach (hKIBDqPH34ZN1CVb8ZdP item in list_4)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item.Element).get_BoundingBox((View)null) ?? ((Element)item.Element).get_BoundingBox((View)K3HUIcfVotc);
			if (boundingBoxXYZ != null)
			{
				Transform transform = boundingBoxXYZ.Transform ?? Transform.Identity;
				XYZ xYZ = transform.OfPoint(boundingBoxXYZ.Min);
				XYZ xYZ2 = transform.OfPoint(boundingBoxXYZ.Max);
				num = Math.Min(num, Math.Min(xYZ.X, xYZ2.X));
				num2 = Math.Min(num2, Math.Min(xYZ.Y, xYZ2.Y));
				num3 = Math.Min(num3, Math.Min(xYZ.Z, xYZ2.Z));
				num4 = Math.Max(num4, Math.Max(xYZ.X, xYZ2.X));
				num5 = Math.Max(num5, Math.Max(xYZ.Y, xYZ2.Y));
				num6 = Math.Max(num6, Math.Max(xYZ.Z, xYZ2.Z));
				flag = true;
			}
		}
		if (flag)
		{
			XYZ xYZ3 = new XYZ(double_19, double_19, double_19);
			return new BoundingBoxIntersectsFilter(new Outline(new XYZ(num, num2, num3) - xYZ3, new XYZ(num4, num5, num6) + xYZ3));
		}
		return null;
	}

	private List<j8uvwxPHrwnUf8Z9uMho> pONUfHgD8wT(List<hKIBDqPH34ZN1CVb8ZdP> list_4)
	{
		double tVTPUteSjlL = list_4.First().MinU;
		double Lb4PLVc8xrl = list_4.Last().MaxU;
		double num = Lb4PLVc8xrl - tVTPUteSjlL;
		double num2 = list_4.Min((hKIBDqPH34ZN1CVb8ZdP b) => b.MinV);
		double num3 = list_4.Max((hKIBDqPH34ZN1CVb8ZdP b) => b.MaxV);
		double num4 = 0.0;
		double num5 = 0.0;
		bool flag = false;
		foreach (hKIBDqPH34ZN1CVb8ZdP item in list_4)
		{
			if (item.Element.Location is LocationCurve locationCurve && locationCurve.Curve != null)
			{
				double val = (locationCurve.Curve.GetEndPoint(0) - NNkUyPb8ZM5).DotProduct(xjnUyR2ItBw);
				double val2 = (locationCurve.Curve.GetEndPoint(1) - NNkUyPb8ZM5).DotProduct(xjnUyR2ItBw);
				if (flag)
				{
					num4 = Math.Min(num4, Math.Min(val, val2));
					num5 = Math.Max(num5, Math.Max(val, val2));
				}
				else
				{
					num4 = Math.Min(val, val2);
					num5 = Math.Max(val, val2);
					flag = true;
				}
			}
		}
		double num6 = Math.Min(-300.0 * FoXUybJJpIM, num4 - 400.0 * FoXUybJJpIM);
		double num7 = Math.Max(300.0 * FoXUybJJpIM, num5 + 400.0 * FoXUybJJpIM);
		BoundingBoxIntersectsFilter boundingBoxIntersectsFilter = B3bUfs6Yqsk(list_4, 600.0 * FoXUybJJpIM);
		IEnumerable<Element> first = new FilteredElementCollector(q2NUING5odW, ((Element)K3HUIcfVotc).Id).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralColumns).Cast<Element>();
		IEnumerable<Element> second = Enumerable.Empty<Element>();
		if (boundingBoxIntersectsFilter != null)
		{
			second = new FilteredElementCollector(q2NUING5odW).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralColumns).WherePasses(boundingBoxIntersectsFilter)
				.Cast<Element>();
		}
		IEnumerable<Element> second2 = (from Wall w in new FilteredElementCollector(q2NUING5odW, ((Element)K3HUIcfVotc).Id).OfClass(typeof(Wall)).OfCategory(BuiltInCategory.OST_Walls)
			where w.StructuralUsage != StructuralWallUsage.NonBearing
			select w).Cast<Element>();
		IEnumerable<Element> second3 = Enumerable.Empty<Element>();
		if (boundingBoxIntersectsFilter != null)
		{
			second3 = (from Wall w in new FilteredElementCollector(q2NUING5odW).OfClass(typeof(Wall)).OfCategory(BuiltInCategory.OST_Walls).WherePasses(boundingBoxIntersectsFilter)
				where w.StructuralUsage != StructuralWallUsage.NonBearing
				select w).Cast<Element>();
		}
		List<Element> list = (from e in first.Concat(second).Concat(second2).Concat(second3)
			group e by e.Id.bqynAg4Pog4() into g
			select g.First()).ToList();
		List<KQkKcjPHv6ll4SvNTfZ9> list2 = new List<KQkKcjPHv6ll4SvNTfZ9>();
		foreach (Element item2 in list)
		{
			BoundingBoxXYZ boundingBoxXYZ = item2.get_BoundingBox((View)K3HUIcfVotc) ?? item2.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			Transform transform = boundingBoxXYZ.Transform ?? Transform.Identity;
			double num8 = double.MaxValue;
			double num9 = double.MinValue;
			double num10 = double.MaxValue;
			double num11 = double.MinValue;
			XYZ[] array = new XYZ[8]
			{
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z)
			};
			foreach (XYZ point in array)
			{
				XYZ xYZ = transform.OfPoint(point);
				double num13 = (xYZ - NNkUyPb8ZM5).DotProduct(xjnUyR2ItBw);
				if (!(num13 >= num8))
				{
					num8 = num13;
				}
				if (!(num13 <= num9))
				{
					num9 = num13;
				}
				if (!(xYZ.Z >= num10))
				{
					num10 = xYZ.Z;
				}
				if (!(xYZ.Z <= num11))
				{
					num11 = xYZ.Z;
				}
			}
			if (num8 > num7 || num9 < num6)
			{
				continue;
			}
			double num14 = num10 - NNkUyPb8ZM5.Z;
			double num15 = num11 - NNkUyPb8ZM5.Z;
			if (num15 < num2 - 200.0 * FoXUybJJpIM || num14 > num3 + 200.0 * FoXUybJJpIM)
			{
				continue;
			}
			doLU2YZrHjG(item2, num6, num7, out var double_, out var double_2);
			if (double_ >= double_2)
			{
				continue;
			}
			double centerU = (double_ + double_2) / 2.0;
			if (double_ > Lb4PLVc8xrl + 150.0 * FoXUybJJpIM || double_2 < tVTPUteSjlL - 150.0 * FoXUybJJpIM)
			{
				continue;
			}
			if (item2 is Wall { Location: LocationCurve location } && Math.Abs((location.Curve.GetEndPoint(1) - location.Curve.GetEndPoint(0)).Normalize().DotProduct(rD8UyDOMwA9)) > 0.9)
			{
				double num16 = Math.Max(double_, tVTPUteSjlL);
				if (Math.Min(double_2, Lb4PLVc8xrl) - num16 > 0.8 * num)
				{
					continue;
				}
			}
			list2.Add(new KQkKcjPHv6ll4SvNTfZ9
			{
				Element = item2,
				CenterU = centerU,
				MinU = double_,
				MaxU = double_2,
				MinV = num14,
				MaxV = num15
			});
		}
		bool flag2 = ExplicitCanvasSupports != null && ExplicitCanvasSupports.Count >= 2;
		if (OptionDetectPerpBeamAsSupport || (flag2 && ExplicitCanvasSupports.Any((gODuQVPHmrghXNaCyOOm s) => s?.IsBeamSupport ?? false)))
		{
			bool flag3 = list2.Any((KQkKcjPHv6ll4SvNTfZ9 s) => !(s.MinU > tVTPUteSjlL + 350.0 * FoXUybJJpIM) && s.MaxU >= tVTPUteSjlL - 350.0 * FoXUybJJpIM);
			bool flag4 = list2.Any((KQkKcjPHv6ll4SvNTfZ9 s) => !(s.MinU > Lb4PLVc8xrl + 350.0 * FoXUybJJpIM) && s.MaxU >= Lb4PLVc8xrl - 350.0 * FoXUybJJpIM);
			HashSet<int> oZiPLC4PoHj = new HashSet<int>(list_4.Select((hKIBDqPH34ZN1CVb8ZdP sb) => sb.Element.Id.bqynAg4Pog4()));
			IEnumerable<FamilyInstance> first2 = new FilteredElementCollector(q2NUING5odW, ((Element)K3HUIcfVotc).Id).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming).Cast<FamilyInstance>();
			IEnumerable<FamilyInstance> second4 = Enumerable.Empty<FamilyInstance>();
			if (boundingBoxIntersectsFilter != null)
			{
				second4 = new FilteredElementCollector(q2NUING5odW).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming).WherePasses(boundingBoxIntersectsFilter)
					.Cast<FamilyInstance>();
			}
			List<FamilyInstance> list3 = (from f in first2.Concat(second4)
				where !oZiPLC4PoHj.Contains(f.Id.bqynAg4Pog4())
				group f by f.Id.bqynAg4Pog4() into g
				select g.First()).ToList();
			List<Grid> list4 = new FilteredElementCollector(q2NUING5odW, ((Element)K3HUIcfVotc).Id).OfClass(typeof(Grid)).Cast<Grid>().ToList();
			if (list4.Count == 0)
			{
				list4 = new FilteredElementCollector(q2NUING5odW).OfClass(typeof(Grid)).Cast<Grid>().ToList();
			}
			KQkKcjPHv6ll4SvNTfZ9 vaXPLiZt4lg = null;
			double num17 = double.MinValue;
			KQkKcjPHv6ll4SvNTfZ9 wO7PLet13Fc = null;
			double num18 = double.MinValue;
			foreach (FamilyInstance ApRPL90Nc16 in list3)
			{
				if (!(ApRPL90Nc16.Location is LocationCurve locationCurve2) || locationCurve2.Curve == null || Math.Abs((locationCurve2.Curve.GetEndPoint(1) - locationCurve2.Curve.GetEndPoint(0)).Normalize().DotProduct(rD8UyDOMwA9)) > 0.25)
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)ApRPL90Nc16).get_BoundingBox((View)null) ?? ((Element)ApRPL90Nc16).get_BoundingBox((View)K3HUIcfVotc);
				if (boundingBoxXYZ2 == null)
				{
					continue;
				}
				Transform transform2 = boundingBoxXYZ2.Transform ?? Transform.Identity;
				double num19 = double.MaxValue;
				double num20 = double.MinValue;
				double num21 = double.MaxValue;
				double num22 = double.MinValue;
				XYZ[] array = new XYZ[8]
				{
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Max.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Max.Z),
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Max.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Max.Z)
				};
				foreach (XYZ point2 in array)
				{
					XYZ xYZ2 = transform2.OfPoint(point2);
					double num23 = (xYZ2 - NNkUyPb8ZM5).DotProduct(xjnUyR2ItBw);
					if (!(num23 >= num19))
					{
						num19 = num23;
					}
					if (!(num23 <= num20))
					{
						num20 = num23;
					}
					if (!(xYZ2.Z >= num21))
					{
						num21 = xYZ2.Z;
					}
					if (!(xYZ2.Z <= num22))
					{
						num22 = xYZ2.Z;
					}
				}
				if (num19 > num7 || num20 < num6)
				{
					continue;
				}
				G8KU2pL6Yg6(ApRPL90Nc16, num6, num7, out var e2ePL3nf8Lt, out var SWnPLTCNWBZ);
				double YecPLZHm3al = (e2ePL3nf8Lt + SWnPLTCNWBZ) / 2.0;
				hKIBDqPH34ZN1CVb8ZdP hKIBDqPH34ZN1CVb8ZdP2 = (from b in list_4
					where !(SWnPLTCNWBZ < b.MinU - 350.0 * FoXUybJJpIM) && e2ePL3nf8Lt <= b.MaxU + 350.0 * FoXUybJJpIM
					orderby FAEUfPTQJJE(YecPLZHm3al, b.MinU, b.MaxU)
					select b).FirstOrDefault();
				if (hKIBDqPH34ZN1CVb8ZdP2 == null)
				{
					continue;
				}
				double num24 = num21 - NNkUyPb8ZM5.Z;
				double num25 = num22 - NNkUyPb8ZM5.Z;
				if (num25 < hKIBDqPH34ZN1CVb8ZdP2.MinV - 150.0 * FoXUybJJpIM || num24 > hKIBDqPH34ZN1CVb8ZdP2.MaxV + 150.0 * FoXUybJJpIM)
				{
					continue;
				}
				double num26 = NSqUfVekS4c(ApRPL90Nc16, boundingBoxXYZ2);
				double num27 = hKIBDqPH34ZN1CVb8ZdP2.MaxV - hKIBDqPH34ZN1CVb8ZdP2.MinV;
				bool flag5 = !(e2ePL3nf8Lt > tVTPUteSjlL + 350.0 * FoXUybJJpIM) && SWnPLTCNWBZ >= tVTPUteSjlL - 350.0 * FoXUybJJpIM;
				bool flag6 = !(e2ePL3nf8Lt > Lb4PLVc8xrl + 350.0 * FoXUybJJpIM) && SWnPLTCNWBZ >= Lb4PLVc8xrl - 350.0 * FoXUybJJpIM;
				bool flag7;
				if ((flag7 = !flag5 && !flag6 && !(YecPLZHm3al <= tVTPUteSjlL + 300.0 * FoXUybJJpIM) && YecPLZHm3al < Lb4PLVc8xrl - 300.0 * FoXUybJJpIM) && ExplicitSecondaryBeamPoints != null && ExplicitSecondaryBeamPoints.Any((XYZ p) => p != null && Math.Abs((p - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9) - YecPLZHm3al) <= 400.0 * FoXUybJJpIM))
				{
					continue;
				}
				KQkKcjPHv6ll4SvNTfZ9 kQkKcjPHv6ll4SvNTfZ = new KQkKcjPHv6ll4SvNTfZ9
				{
					Element = ApRPL90Nc16,
					CenterU = YecPLZHm3al,
					MinU = e2ePL3nf8Lt,
					MaxU = SWnPLTCNWBZ,
					MinV = num24,
					MaxV = num25
				};
				if (flag5 && !flag3 && num26 > num17)
				{
					num17 = num26;
					vaXPLiZt4lg = kQkKcjPHv6ll4SvNTfZ;
				}
				if (flag6 && !flag4 && num26 > num18)
				{
					num18 = num26;
					wO7PLet13Fc = kQkKcjPHv6ll4SvNTfZ;
				}
				if (num26 < num27 - 10.0 * FoXUybJJpIM)
				{
					continue;
				}
				bool flag8 = false;
				if (!flag5 || flag3)
				{
					if (!flag6 || flag4)
					{
						if (flag7)
						{
							bool flag9 = false;
							if (list_4.Count > 1)
							{
								for (int num28 = 0; num28 < list_4.Count - 1; num28++)
								{
									double maxU = list_4[num28].MaxU;
									double minU = list_4[num28 + 1].MinU;
									if (!(SWnPLTCNWBZ < maxU - 150.0 * FoXUybJJpIM) && e2ePL3nf8Lt <= minU + 150.0 * FoXUybJJpIM)
									{
										flag9 = true;
										break;
									}
								}
							}
							if (!flag9)
							{
								if (flag2 && ExplicitCanvasSupports.Any((gODuQVPHmrghXNaCyOOm s) => s?.Point3D != null && Math.Abs((s.Point3D - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9) - YecPLZHm3al) <= 350.0 * FoXUybJJpIM))
								{
									flag8 = true;
								}
							}
							else
							{
								flag8 = true;
							}
						}
					}
					else
					{
						flag8 = true;
					}
				}
				else
				{
					flag8 = true;
				}
				if (flag8 && !list2.Any((KQkKcjPHv6ll4SvNTfZ9 s) => s.Element.Id == ApRPL90Nc16.Id))
				{
					list2.Add(kQkKcjPHv6ll4SvNTfZ);
				}
			}
			if (!list2.Any((KQkKcjPHv6ll4SvNTfZ9 s) => !(s.MinU > tVTPUteSjlL + 350.0 * FoXUybJJpIM) && s.MaxU >= tVTPUteSjlL - 350.0 * FoXUybJJpIM) && vaXPLiZt4lg != null && !list2.Any((KQkKcjPHv6ll4SvNTfZ9 s) => s.Element.Id == vaXPLiZt4lg.Element.Id))
			{
				list2.Add(vaXPLiZt4lg);
			}
			if (!list2.Any((KQkKcjPHv6ll4SvNTfZ9 s) => !(s.MinU > Lb4PLVc8xrl + 350.0 * FoXUybJJpIM) && s.MaxU >= Lb4PLVc8xrl - 350.0 * FoXUybJJpIM) && wO7PLet13Fc != null && !list2.Any((KQkKcjPHv6ll4SvNTfZ9 s) => s.Element.Id == wO7PLet13Fc.Element.Id))
			{
				list2.Add(wO7PLet13Fc);
			}
		}
		List<j8uvwxPHrwnUf8Z9uMho> list5 = new List<j8uvwxPHrwnUf8Z9uMho>();
		double SwYPLnHMZqy = 300.0 * FoXUybJJpIM;
		foreach (KQkKcjPHv6ll4SvNTfZ9 J7IPLJhEku5 in list2.OrderBy((KQkKcjPHv6ll4SvNTfZ9 s) => s.MinU))
		{
			j8uvwxPHrwnUf8Z9uMho j8uvwxPHrwnUf8Z9uMho2 = list5.FirstOrDefault((j8uvwxPHrwnUf8Z9uMho g) =>
			{
				if (!(Math.Abs(g.CenterU - J7IPLJhEku5.CenterU) >= SwYPLnHMZqy))
				{
					return true;
				}
				return !(J7IPLJhEku5.MinU > g.MaxU + 100.0 * FoXUybJJpIM) && J7IPLJhEku5.MaxU >= g.MinU - 100.0 * FoXUybJJpIM;
			});
			if (j8uvwxPHrwnUf8Z9uMho2 != null)
			{
				j8uvwxPHrwnUf8Z9uMho2.MinU = Math.Min(j8uvwxPHrwnUf8Z9uMho2.MinU, J7IPLJhEku5.MinU);
				j8uvwxPHrwnUf8Z9uMho2.MaxU = Math.Max(j8uvwxPHrwnUf8Z9uMho2.MaxU, J7IPLJhEku5.MaxU);
			}
			else
			{
				j8uvwxPHrwnUf8Z9uMho2 = new j8uvwxPHrwnUf8Z9uMho
				{
					CenterU = J7IPLJhEku5.CenterU,
					MinU = J7IPLJhEku5.MinU,
					MaxU = J7IPLJhEku5.MaxU
				};
				list5.Add(j8uvwxPHrwnUf8Z9uMho2);
			}
			j8uvwxPHrwnUf8Z9uMho2.CenterU = (j8uvwxPHrwnUf8Z9uMho2.MinU + j8uvwxPHrwnUf8Z9uMho2.MaxU) * 0.5;
			j8uvwxPHrwnUf8Z9uMho2.HasUpperSupport = true;
			j8uvwxPHrwnUf8Z9uMho2.UpperMinU = j8uvwxPHrwnUf8Z9uMho2.MinU;
			j8uvwxPHrwnUf8Z9uMho2.UpperMaxU = j8uvwxPHrwnUf8Z9uMho2.MaxU;
			j8uvwxPHrwnUf8Z9uMho2.Segments.Add(J7IPLJhEku5);
		}
		List<double> T0TPLsI7nSr = ((ExplicitSecondaryBeamPoints == null) ? new List<double>() : (from p in ExplicitSecondaryBeamPoints
			where p != null
			select (p - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9)).ToList());
		if (T0TPLsI7nSr.Count > 0 && list5.Count > 2)
		{
			list5.RemoveAll((j8uvwxPHrwnUf8Z9uMho g) => !(g.CenterU <= tVTPUteSjlL + 350.0 * FoXUybJJpIM) && g.CenterU < Lb4PLVc8xrl - 350.0 * FoXUybJJpIM && g.Segments.All((KQkKcjPHv6ll4SvNTfZ9 seg) => seg.Element != null && seg.Element.Category != null && seg.Element.Category.Id.bqynAg4Pog4() == -2001320) && T0TPLsI7nSr.Any((double su) => Math.Abs(g.CenterU - su) <= 400.0 * FoXUybJJpIM));
		}
		if (flag2)
		{
			var list6 = (from s in ExplicitCanvasSupports
				where s != null && s.Point3D != null
				select new
				{
					Spec = s,
					USpec = (s.Point3D - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9)
				} into x
				orderby x.USpec
				select x).ToList();
			List<(gODuQVPHmrghXNaCyOOm, double)> list7 = new List<(gODuQVPHmrghXNaCyOOm, double)>();
			foreach (var item3 in list6)
			{
				if (list7.Count == 0 || Math.Abs(item3.USpec - list7.Last().Item2) >= 250.0 * FoXUybJJpIM)
				{
					list7.Add((item3.Spec, item3.USpec));
				}
			}
			double num29 = ((list7.Count < 2) ? 0.0 : (list7.Last().Item2 - list7.First().Item2));
			double num30 = Math.Max(500.0 * FoXUybJJpIM, (Lb4PLVc8xrl - tVTPUteSjlL) * 0.65);
			if (list7.Count >= 2 && num29 >= num30)
			{
				List<j8uvwxPHrwnUf8Z9uMho> list8 = new List<j8uvwxPHrwnUf8Z9uMho>();
				HashSet<j8uvwxPHrwnUf8Z9uMho> TmQPLBgN9f1 = new HashSet<j8uvwxPHrwnUf8Z9uMho>();
				foreach (var item4 in list7)
				{
					double uZAPL6M5Hh9 = item4.Item2;
					double num31 = Math.Max(100.0 * FoXUybJJpIM, ((item4.Item1.WidthFt <= 10.0 * FoXUybJJpIM) ? (200.0 * FoXUybJJpIM) : item4.Item1.WidthFt) * 0.5);
					double AcdPLrLoO7f = Math.Max(num31 * 2.0, 450.0 * FoXUybJJpIM);
					j8uvwxPHrwnUf8Z9uMho tfpPLXlUFBw = (from g in list5
						where !TmQPLBgN9f1.Contains(g) && Math.Abs(g.CenterU - uZAPL6M5Hh9) <= AcdPLrLoO7f
						orderby Math.Abs(g.CenterU - uZAPL6M5Hh9)
						select g).FirstOrDefault();
					if (tfpPLXlUFBw == null || T0TPLsI7nSr.Any((double su) => !(Math.Abs(tfpPLXlUFBw.CenterU - su) >= 200.0 * FoXUybJJpIM) && Math.Abs(tfpPLXlUFBw.CenterU - su) + 50.0 * FoXUybJJpIM < Math.Abs(tfpPLXlUFBw.CenterU - uZAPL6M5Hh9)))
					{
						list8.Add(new j8uvwxPHrwnUf8Z9uMho
						{
							CenterU = uZAPL6M5Hh9,
							MinU = uZAPL6M5Hh9 - num31,
							MaxU = uZAPL6M5Hh9 + num31,
							HasUpperSupport = true,
							UpperMinU = uZAPL6M5Hh9 - num31,
							UpperMaxU = uZAPL6M5Hh9 + num31
						});
					}
					else
					{
						TmQPLBgN9f1.Add(tfpPLXlUFBw);
						list8.Add(tfpPLXlUFBw);
					}
				}
				return list8.OrderBy((j8uvwxPHrwnUf8Z9uMho g) => g.CenterU).ToList();
			}
		}
		return list5.OrderBy((j8uvwxPHrwnUf8Z9uMho g) => g.CenterU).ToList();
	}

	private List<q60xknPHOTo6egJ86hyh> AEdUfUB7gJv(List<j8uvwxPHrwnUf8Z9uMho> list_4)
	{
		List<q60xknPHOTo6egJ86hyh> list = new List<q60xknPHOTo6egJ86hyh>();
		for (int i = 0; i < list_4.Count - 1; i++)
		{
			j8uvwxPHrwnUf8Z9uMho j8uvwxPHrwnUf8Z9uMho2 = list_4[i];
			j8uvwxPHrwnUf8Z9uMho j8uvwxPHrwnUf8Z9uMho3 = list_4[i + 1];
			double maxU = j8uvwxPHrwnUf8Z9uMho2.MaxU;
			double minU = j8uvwxPHrwnUf8Z9uMho3.MinU;
			double l = minU - maxU;
			list.Add(new q60xknPHOTo6egJ86hyh
			{
				Index = i,
				LeftCol = j8uvwxPHrwnUf8Z9uMho2,
				RightCol = j8uvwxPHrwnUf8Z9uMho3,
				ClearStartU = maxU,
				ClearEndU = minU,
				L = l,
				MidSpanU = (maxU + minU) / 2.0
			});
		}
		return list;
	}

	private List<Rebar> qgFUfLl1wuD(List<hKIBDqPH34ZN1CVb8ZdP> list_4)
	{
		List<Rebar> list = new List<Rebar>();
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (hKIBDqPH34ZN1CVb8ZdP item in list_4)
		{
			RebarHostData rebarHostData = RebarHostData.GetRebarHostData(item.Element);
			if (rebarHostData == null)
			{
				continue;
			}
			foreach (Rebar item2 in rebarHostData.GetRebarsInHost())
			{
				if (!hashSet.Contains(item2.Id))
				{
					hashSet.Add(item2.Id);
					list.Add(item2);
				}
			}
		}
		return list;
	}

	private void i9xUfCTM90F(List<Rebar> list_4, List<hKIBDqPH34ZN1CVb8ZdP> list_5, List<j8uvwxPHrwnUf8Z9uMho> list_6, out List<RebarInfo> list_7, out List<RebarInfo> list_8, out List<RebarInfo> list_9, out List<RebarInfo> list_10)
	{
		list_7 = new List<RebarInfo>();
		list_8 = new List<RebarInfo>();
		list_9 = new List<RebarInfo>();
		list_10 = new List<RebarInfo>();
		_ = list_6.First().CenterU;
		_ = list_6.Last().CenterU;
		foreach (Rebar item6 in list_4)
		{
			double num = ((Element)item6).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER).AsDouble() / FoXUybJJpIM;
			int quantity = item6.Quantity;
			bool flag;
			if ((flag = !(num > 10.0) && quantity > 3) && OptionSkipRebarSetStirrup && item6.LayoutRule == RebarLayoutRule.NumberWithSpacing)
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item6).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			double val = (boundingBoxXYZ.Min - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
			double val2 = (boundingBoxXYZ.Max - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
			double num2 = Math.Min(val, val2);
			double num3 = Math.Max(val, val2);
			double xpJPLfih2ah = (num2 + num3) / 2.0;
			double num4 = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) / 2.0 - NNkUyPb8ZM5.Z;
			hKIBDqPH34ZN1CVb8ZdP hKIBDqPH34ZN1CVb8ZdP2 = list_5.FirstOrDefault((hKIBDqPH34ZN1CVb8ZdP b) => !(xpJPLfih2ah < b.MinU - 1.0) && xpJPLfih2ah <= b.MaxU + 1.0) ?? list_5[0];
			double num5 = hKIBDqPH34ZN1CVb8ZdP2.MaxV - hKIBDqPH34ZN1CVb8ZdP2.MinV;
			List<Curve> list = new List<Curve>();
			List<(double, double, double, double)> list2 = new List<(double, double, double, double)>();
			Options options = new Options
			{
				ComputeReferences = true,
				View = (View)K3HUIcfVotc
			};
			GeometryElement geometryElement = ((Element)item6).get_Geometry(options);
			if (geometryElement == null || !geometryElement.Any())
			{
				options = new Options
				{
					ComputeReferences = true,
					IncludeNonVisibleObjects = true,
					DetailLevel = ViewDetailLevel.Medium
				};
				geometryElement = ((Element)item6).get_Geometry(options);
			}
			q8sUfihJvne(geometryElement, list);
			if (list.Count == 0)
			{
				try
				{
					int numberOfBarPositions = item6.NumberOfBarPositions;
					int num6 = (flag ? 1 : Math.Min(1, numberOfBarPositions));
					for (int num7 = 0; num7 < num6; num7++)
					{
						IList<Curve> centerlineCurves = item6.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, num7);
						if (centerlineCurves == null)
						{
							continue;
						}
						foreach (Curve item7 in centerlineCurves)
						{
							if (item7 != null && item7.IsBound)
							{
								list.Add(item7);
							}
						}
					}
				}
				catch
				{
				}
			}
			string leftVerticalRef = "";
			string rightVerticalRef = "";
			double leftVerticalU = -999999.0;
			double rightVerticalU = -999999.0;
			string startPointRef = "";
			string endPointRef = "";
			double startPointU = -999999.0;
			double endPointU = -999999.0;
			if (list.Count > 0)
			{
				double num8 = double.MaxValue;
				List<Curve> list3 = new List<Curve>();
				List<double> list4 = new List<double>();
				foreach (Curve item8 in list)
				{
					try
					{
						if (!(item8 == null) && item8.IsBound)
						{
							double num9 = Math.Abs((item8.Evaluate(0.5, normalized: true) - NNkUyPb8ZM5).DotProduct(xjnUyR2ItBw));
							list3.Add(item8);
							list4.Add(num9);
							if (!(num9 >= num8))
							{
								num8 = num9;
							}
							if (item8 is Line line)
							{
								XYZ endPoint = line.GetEndPoint(0);
								XYZ endPoint2 = line.GetEndPoint(1);
								double item = (endPoint - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
								double item2 = (endPoint - NNkUyPb8ZM5).DotProduct(muTUyJZVfEv);
								double item3 = (endPoint2 - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
								double item4 = (endPoint2 - NNkUyPb8ZM5).DotProduct(muTUyJZVfEv);
								list2.Add((item, item2, item3, item4));
							}
						}
					}
					catch
					{
					}
				}
				List<Curve> list5 = new List<Curve>();
				for (int num10 = 0; num10 < list3.Count; num10++)
				{
					if (!(list4[num10] - num8 >= 0.05))
					{
						list5.Add(list3[num10]);
					}
				}
				List<Curve> list6 = new List<Curve>();
				List<Curve> list7 = new List<Curve>();
				foreach (Curve item9 in list5)
				{
					if (!(item9 is Line line2))
					{
						continue;
					}
					try
					{
						if (!line2.IsBound)
						{
							continue;
						}
						XYZ xYZ = line2.Direction.Normalize();
						double num11 = Math.Abs(xYZ.DotProduct(muTUyJZVfEv));
						double num12 = Math.Abs(xYZ.DotProduct(rD8UyDOMwA9));
						if (num11 <= 0.8 || !(line2.Length > 0.05))
						{
							if (!(num12 <= 0.8) && line2.Length > 0.05)
							{
								list7.Add(line2);
							}
						}
						else
						{
							list6.Add(line2);
						}
					}
					catch
					{
					}
				}
				if (list6.Count > 0)
				{
					try
					{
						List<Curve> source = list6.OrderBy((Curve curve_0) => (curve_0.Evaluate(0.5, normalized: true) - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9)).ToList();
						Curve curve = source.First();
						Curve curve2 = source.Last();
						if (curve.Reference != null)
						{
							leftVerticalRef = curve.Reference.ConvertToStableRepresentation(q2NUING5odW);
						}
						if (curve2.Reference != null)
						{
							rightVerticalRef = curve2.Reference.ConvertToStableRepresentation(q2NUING5odW);
						}
						leftVerticalU = (curve.Evaluate(0.5, normalized: true) - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
						rightVerticalU = (curve2.Evaluate(0.5, normalized: true) - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
					}
					catch
					{
					}
				}
				if (list7.Count > 0)
				{
					try
					{
						Curve curve3 = list7.OrderByDescending((Curve c) => c.Length).First();
						num4 = (curve3.Evaluate(0.5, normalized: true) - NNkUyPb8ZM5).DotProduct(muTUyJZVfEv);
						if (curve3.Reference != null)
						{
							Reference endPointReference = curve3.GetEndPointReference(0);
							if (endPointReference != null)
							{
								startPointRef = AWvUfeBwOZ9(endPointReference.ConvertToStableRepresentation(q2NUING5odW), item6.UniqueId);
							}
							Reference endPointReference2 = curve3.GetEndPointReference(1);
							if (endPointReference2 != null)
							{
								endPointRef = AWvUfeBwOZ9(endPointReference2.ConvertToStableRepresentation(q2NUING5odW), item6.UniqueId);
							}
						}
						if (curve3.IsBound)
						{
							XYZ endPoint3 = curve3.GetEndPoint(0);
							XYZ endPoint4 = curve3.GetEndPoint(1);
							startPointU = (endPoint3 - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
							endPointU = (endPoint4 - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
						}
					}
					catch
					{
					}
				}
			}
			string stableReference = "";
			try
			{
				IList<Subelement> subelements = item6.GetSubelements();
				if (subelements != null && subelements.Count > 0)
				{
					int index = 0;
					double num13 = double.MaxValue;
					for (int num14 = 0; num14 < subelements.Count; num14++)
					{
						IList<Curve> centerlineCurves2 = item6.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, num14);
						if (centerlineCurves2 != null && centerlineCurves2.Count > 0 && centerlineCurves2[0] != null && centerlineCurves2[0].IsBound)
						{
							double num15 = Math.Abs((centerlineCurves2[0].GetEndPoint(0) - NNkUyPb8ZM5).DotProduct(xjnUyR2ItBw));
							if (num15 < num13)
							{
								num13 = num15;
								index = num14;
							}
						}
					}
					stableReference = subelements[index].GetReference().ConvertToStableRepresentation(q2NUING5odW);
				}
			}
			catch
			{
			}
			RebarInfo item5 = new RebarInfo
			{
				RebarElement = item6,
				MinU = num2,
				MaxU = num3,
				CenterU = xpJPLfih2ah,
				V = num4,
				Diameter = num,
				StableReference = stableReference,
				LeftVerticalRef = leftVerticalRef,
				RightVerticalRef = rightVerticalRef,
				LeftVerticalU = leftVerticalU,
				RightVerticalU = rightVerticalU,
				StartPointRef = startPointRef,
				EndPointRef = endPointRef,
				StartPointU = startPointU,
				EndPointU = endPointU,
				GeometrySegments = list2
			};
			if (!flag)
			{
				if (!(num3 - num2 >= 300.0 * FoXUybJJpIM))
				{
					continue;
				}
				double num16 = num4 - hKIBDqPH34ZN1CVb8ZdP2.MinV;
				if (num16 <= num5 * 0.7)
				{
					if (num16 >= num5 * 0.3)
					{
						list_10.Add(item5);
					}
					else
					{
						list_9.Add(item5);
					}
				}
				else
				{
					list_8.Add(item5);
				}
			}
			else
			{
				list_7.Add(item5);
			}
		}
	}

	private void q8sUfihJvne(GeometryElement geometryElement_0, List<Curve> list_4)
	{
		if (geometryElement_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Curve curve))
			{
				if (item is GeometryInstance geometryInstance)
				{
					q8sUfihJvne(geometryInstance.GetInstanceGeometry(), list_4);
				}
			}
			else if (curve.IsBound && curve.Reference != null)
			{
				list_4.Add(curve);
			}
		}
	}

	private string AWvUfeBwOZ9(string string_3, string string_4)
	{
		if (string.IsNullOrEmpty(string_3))
		{
			return string_3;
		}
		if (string_3.Contains("LINEAR"))
		{
			string[] array = string_3.Split(':');
			if (array.Length >= 4)
			{
				string text = array[1];
				string text2 = array[^1];
				if (text2.EndsWith("/0"))
				{
					return string_4 + ":" + text + ":1200100";
				}
				if (text2.EndsWith("/1"))
				{
					return string_4 + ":" + text + ":1200000";
				}
			}
		}
		return string_3;
	}

	private int mtbUflBBp2Q(List<RebarInfo> list_4, List<q60xknPHOTo6egJ86hyh> list_5, List<j8uvwxPHrwnUf8Z9uMho> list_6, double double_19, double double_20, bool bool_20)
	{
		int num = 1;
		List<double> list = new List<double>();
		if (list_5.Count > 0)
		{
			list.Add(list_6.First().oujPH04kcbY(OptionUseFoundationForTagAndMcn) + 50.0 * FoXUybJJpIM);
			for (int i = 1; i < list_6.Count - 1; i++)
			{
				list.Add(list_6[i].MSTPHXRyZd0(OptionUseFoundationForTagAndMcn) - 50.0 * FoXUybJJpIM);
				list.Add(list_6[i].oujPH04kcbY(OptionUseFoundationForTagAndMcn) + 50.0 * FoXUybJJpIM);
			}
			list.Add(list_6.Last().MSTPHXRyZd0(OptionUseFoundationForTagAndMcn) - 50.0 * FoXUybJJpIM);
			foreach (q60xknPHOTo6egJ86hyh item in list_5)
			{
				list.Add(item.MidSpanU);
			}
		}
		if (list_6.Count > 0)
		{
			double minU = list_6.First().MinU;
			double maxU = list_6.Last().MaxU;
			if (!(minU - double_19 <= 300.0 * FoXUybJJpIM))
			{
				list.Add(double_19 + 400.0 * FoXUybJJpIM);
			}
			if (double_20 - maxU > 300.0 * FoXUybJJpIM)
			{
				list.Add(double_20 - 400.0 * FoXUybJJpIM);
			}
		}
		foreach (double t32PLyhb0w1 in list)
		{
			int num2 = Enumerable.Count(list_4, (RebarInfo r) => !(r.MinU > t32PLyhb0w1) && r.MaxU >= t32PLyhb0w1);
			if (num2 > num)
			{
				num = num2;
			}
		}
		return num;
	}

	private List<RebarInfo> UmxUfMQK9Mx(List<RebarInfo> list_4, bool bool_20, double double_19, double double_20)
	{
		return (from r in list_4
			orderby (r.MinU >= double_19 + 300.0 * FoXUybJJpIM || !(r.MaxU > double_20 - 300.0 * FoXUybJJpIM)) ? ((r.RebarElement.Quantity > 1) ? (-1) : 0) : (-2), bool_20 ? (0.0 - r.V) : r.V
			select r).ToList();
	}

	private void xjIUf9fRgEF(List<RebarInfo> list_4, List<RebarInfo> list_5, List<RebarInfo> list_6, double double_19, double double_20)
	{
		double num = jMZU24Njw2G(CutLengthPaper);
		double dx = num / Math.Sqrt(2.0);
		double dy = num / Math.Sqrt(2.0);
		GraphicsStyle rVYPLqhK7bN = nA2UfrX7ms6(LineStyleName);
		if (rVYPLqhK7bN == null)
		{
			return;
		}
		Action<double, double, bool, bool> action = (double u, double v, bool isLeftEnd, bool isTop) =>
		{
			double num2 = 8.0 * FoXUybJJpIM;
			double num3 = (isLeftEnd ? (u + num2) : (u - num2));
			double double_21 = num3;
			double double_22 = (isLeftEnd ? (num3 + dx) : (num3 - dx));
			double double_23 = ((!isTop) ? (v + dy) : (v - dy));
			XYZ endpoint = wWlU2ohi0Jk(double_21, v);
			XYZ endpoint2 = wWlU2ohi0Jk(double_22, double_23);
			q2NUING5odW.Create.NewDetailCurve((View)K3HUIcfVotc, Line.CreateBound(endpoint, endpoint2)).LineStyle = rVYPLqhK7bN;
		};
		foreach (RebarInfo item in list_4)
		{
			if (!(item.MinU <= double_19 + 200.0 * FoXUybJJpIM))
			{
				action(item.MinU, item.V, arg3: true, arg4: true);
			}
			if (item.MaxU < double_20 - 200.0 * FoXUybJJpIM)
			{
				action(item.MaxU, item.V, arg3: false, arg4: true);
			}
		}
		foreach (RebarInfo item2 in list_5)
		{
			if (!(item2.MinU <= double_19 + 200.0 * FoXUybJJpIM))
			{
				action(item2.MinU, item2.V, arg3: true, arg4: false);
			}
			if (item2.MaxU < double_20 - 200.0 * FoXUybJJpIM)
			{
				action(item2.MaxU, item2.V, arg3: false, arg4: false);
			}
		}
		foreach (RebarInfo item3 in list_6)
		{
			if (!(item3.MinU <= double_19 + 200.0 * FoXUybJJpIM))
			{
				action(item3.MinU, item3.V, arg3: true, arg4: true);
			}
			if (item3.MaxU < double_20 - 200.0 * FoXUybJJpIM)
			{
				action(item3.MaxU, item3.V, arg3: false, arg4: true);
			}
		}
	}

	private void tFxUfxgrq5w(List<RebarInfo> list_4, List<q60xknPHOTo6egJ86hyh> list_5, double double_19, double double_20, double double_21)
	{
		if (StirrupTagTypeId == ElementId.InvalidElementId)
		{
			return;
		}
		List<RebarInfo> list = new List<RebarInfo>();
		foreach (IGrouping<ElementId, RebarInfo> item in from s in list_4
			group s by s.RebarElement.GetHostId())
		{
			if (!item.Any())
			{
				continue;
			}
			double num = item.Max((RebarInfo s) =>
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)s.RebarElement).get_BoundingBox((View)null);
				return (boundingBoxXYZ2 != null) ? (boundingBoxXYZ2.Max.Z - boundingBoxXYZ2.Min.Z) : 0.0;
			});
			double num2 = item.Max((RebarInfo rebarInfo_0) =>
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)rebarInfo_0.RebarElement).get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					XYZ[] source2 = new XYZ[8]
					{
						new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Min.Z),
						new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Min.Z),
						new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Min.Z),
						new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Min.Z),
						new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Max.Z),
						new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Max.Z),
						new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Max.Z),
						new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Max.Z)
					};
					double num6 = source2.Min((XYZ xyz_4) => xyz_4.DotProduct(xjnUyR2ItBw));
					return source2.Max((XYZ xyz_4) => xyz_4.DotProduct(xjnUyR2ItBw)) - num6;
				}
				return 0.0;
			});
			foreach (RebarInfo item2 in item)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item2.RebarElement).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					double num3 = boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z;
					XYZ[] source = new XYZ[8]
					{
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z)
					};
					double num4 = source.Min((XYZ xyz_4) => xyz_4.DotProduct(xjnUyR2ItBw));
					double num5 = source.Max((XYZ xyz_4) => xyz_4.DotProduct(xjnUyR2ItBw)) - num4;
					if (Math.Abs(num3 - num) < 30.0 * FoXUybJJpIM && Math.Abs(num5 - num2) < 30.0 * FoXUybJJpIM)
					{
						list.Add(item2);
					}
				}
			}
		}
		list = list.OrderBy((RebarInfo s) => s.CenterU).ToList();
		foreach (RebarInfo item3 in list)
		{
			double centerU = item3.CenterU;
			XYZ pnt = wWlU2ohi0Jk(centerU, double_19);
			bool bool_ = centerU > (double_20 + double_21) / 2.0;
			ElementId symId = vk0UfAMJ77N(StirrupTagTypeId, bool_);
			try
			{
				Reference referenceToTag = (string.IsNullOrEmpty(item3.StableReference) ? new Reference(item3.RebarElement) : Reference.ParseFromStableRepresentation(q2NUING5odW, item3.StableReference));
				try
				{
					IndependentTag.Create(q2NUING5odW, symId, ((Element)K3HUIcfVotc).Id, referenceToTag, addLeader: false, TagOrientation.Horizontal, pnt);
				}
				catch
				{
					IndependentTag.Create(q2NUING5odW, symId, ((Element)K3HUIcfVotc).Id, referenceToTag, addLeader: true, TagOrientation.Horizontal, pnt).LeaderEndCondition = LeaderEndCondition.Attached;
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private double asrUfm2dMPp(RebarInfo rebarInfo_0, double double_19)
	{
		if (rebarInfo_0.GeometrySegments != null && rebarInfo_0.GeometrySegments.Count != 0)
		{
			foreach (var geometrySegment in rebarInfo_0.GeometrySegments)
			{
				double item = geometrySegment.U1;
				double item2 = geometrySegment.U2;
				double num = Math.Min(item, item2);
				double num2 = Math.Max(item, item2);
				if (double_19 >= num - 0.05 && double_19 <= num2 + 0.05)
				{
					double num3 = item2 - item;
					if (!(Math.Abs(num3) <= 0.0001))
					{
						double num4 = (double_19 - item) / num3;
						return geometrySegment.V1 + num4 * (geometrySegment.V2 - geometrySegment.V1);
					}
				}
			}
			return rebarInfo_0.V;
		}
		return rebarInfo_0.V;
	}

	private void okVUfjgYtFK(List<RebarInfo> list_4, List<RebarInfo> list_5, List<RebarInfo> list_6, List<q60xknPHOTo6egJ86hyh> list_7, List<j8uvwxPHrwnUf8Z9uMho> list_8, double double_19, double double_20, int int_1, int int_2, double double_21, double double_22)
	{
		if (LongitudinalTagLeftTypeId == ElementId.InvalidElementId || LongitudinalTagRightTypeId == ElementId.InvalidElementId)
		{
			return;
		}
		double num = jMZU24Njw2G(ModelGapPaper);
		double num2 = jMZU24Njw2G(ModelTextHeightPaper);
		_ = list_8.First().CenterU;
		_ = list_8.Last().CenterU;
		double minU = list_8.First().MinU;
		double maxU = list_8.Last().MaxU;
		double num3 = 0.0;
		double num4 = 0.0;
		if (!(minU - double_21 <= 300.0 * FoXUybJJpIM))
		{
			num3 = minU - double_21;
		}
		if (!(double_22 - maxU <= 300.0 * FoXUybJJpIM))
		{
			num4 = double_22 - maxU;
		}
		double num5 = TagOffsetMm * FoXUybJJpIM;
		double num6 = jMZU24Njw2G(TagElbowLengthPaper);
		double num7 = Math.Max(0.0, num5 - num6);
		List<gbmpTcPUeNC1i3hKoO4F> list = new List<gbmpTcPUeNC1i3hKoO4F>();
		List<gbmpTcPUeNC1i3hKoO4F> list2 = new List<gbmpTcPUeNC1i3hKoO4F>();
		if (list_7.Count > 0)
		{
			double num8 = list_8.First().oujPH04kcbY(OptionUseFoundationForTagAndMcn);
			list.Add(new gbmpTcPUeNC1i3hKoO4F
			{
				U = num8 + num5,
				ElbowU = num8 + num7,
				FilterU = num8 + 10.0 * FoXUybJJpIM,
				IsRightSide = true
			});
			list2.Add(new gbmpTcPUeNC1i3hKoO4F
			{
				U = num8 + num5,
				ElbowU = num8 + num7,
				FilterU = num8 + 10.0 * FoXUybJJpIM,
				IsRightSide = true
			});
			if (!(num3 <= 300.0 * FoXUybJJpIM))
			{
				double num9 = list_8.First().MSTPHXRyZd0(OptionUseFoundationForTagAndMcn);
				list.Add(new gbmpTcPUeNC1i3hKoO4F
				{
					U = num9 - num5,
					ElbowU = num9 - num7,
					FilterU = num9 - 10.0 * FoXUybJJpIM,
					IsRightSide = false
				});
				list2.Add(new gbmpTcPUeNC1i3hKoO4F
				{
					U = num9 - num5,
					ElbowU = num9 - num7,
					FilterU = num9 - 10.0 * FoXUybJJpIM,
					IsRightSide = false
				});
			}
			for (int i = 1; i < list_8.Count - 1; i++)
			{
				j8uvwxPHrwnUf8Z9uMho j8uvwxPHrwnUf8Z9uMho2 = list_8[i];
				double num10 = j8uvwxPHrwnUf8Z9uMho2.MSTPHXRyZd0(OptionUseFoundationForTagAndMcn);
				double num11 = j8uvwxPHrwnUf8Z9uMho2.oujPH04kcbY(OptionUseFoundationForTagAndMcn);
				list.Add(new gbmpTcPUeNC1i3hKoO4F
				{
					U = num10 - num5,
					ElbowU = num10 - num7,
					FilterU = num10 - 10.0 * FoXUybJJpIM,
					IsRightSide = false
				});
				list.Add(new gbmpTcPUeNC1i3hKoO4F
				{
					U = num11 + num5,
					ElbowU = num11 + num7,
					FilterU = num11 + 10.0 * FoXUybJJpIM,
					IsRightSide = true
				});
				list2.Add(new gbmpTcPUeNC1i3hKoO4F
				{
					U = num10 - num5,
					ElbowU = num10 - num7,
					FilterU = num10 - 10.0 * FoXUybJJpIM,
					IsRightSide = false
				});
				list2.Add(new gbmpTcPUeNC1i3hKoO4F
				{
					U = num11 + num5,
					ElbowU = num11 + num7,
					FilterU = num11 + 10.0 * FoXUybJJpIM,
					IsRightSide = true
				});
			}
			list_7.Last();
			double num12 = list_8.Last().MSTPHXRyZd0(OptionUseFoundationForTagAndMcn);
			list.Add(new gbmpTcPUeNC1i3hKoO4F
			{
				U = num12 - num5,
				ElbowU = num12 - num7,
				FilterU = num12 - 10.0 * FoXUybJJpIM,
				IsRightSide = false
			});
			list2.Add(new gbmpTcPUeNC1i3hKoO4F
			{
				U = num12 - num5,
				ElbowU = num12 - num7,
				FilterU = num12 - 10.0 * FoXUybJJpIM,
				IsRightSide = false
			});
			if (!(num4 <= 300.0 * FoXUybJJpIM))
			{
				double num13 = list_8.Last().oujPH04kcbY(OptionUseFoundationForTagAndMcn);
				list.Add(new gbmpTcPUeNC1i3hKoO4F
				{
					U = num13 + num5,
					ElbowU = num13 + num7,
					FilterU = num13 + 10.0 * FoXUybJJpIM,
					IsRightSide = true
				});
				list2.Add(new gbmpTcPUeNC1i3hKoO4F
				{
					U = num13 + num5,
					ElbowU = num13 + num7,
					FilterU = num13 + 10.0 * FoXUybJJpIM,
					IsRightSide = true
				});
			}
			foreach (q60xknPHOTo6egJ86hyh item in list_7)
			{
				double num14 = item.MidSpanU - 100.0 * FoXUybJJpIM;
				double u = num14 - num6;
				list.Add(new gbmpTcPUeNC1i3hKoO4F
				{
					U = u,
					ElbowU = num14,
					FilterU = item.MidSpanU,
					IsRightSide = false
				});
				list2.Add(new gbmpTcPUeNC1i3hKoO4F
				{
					U = u,
					ElbowU = num14,
					FilterU = item.MidSpanU,
					IsRightSide = false
				});
			}
		}
		HashSet<ElementId> d9yPLopcjB2 = new HashSet<ElementId>();
		Action<RebarInfo, double, double, double, double, bool> action = (RebarInfo r, double tagU, double tagV, double elbowU, double rebarV, bool isRightSide) =>
		{
			XYZ xYZ = wWlU2ohi0Jk(tagU, tagV);
			XYZ elbowPosition = wWlU2ohi0Jk(elbowU, tagV);
			XYZ pointEnd = wWlU2ohi0Jk(elbowU, rebarV);
			ElementId symId = (isRightSide ? LongitudinalTagRightTypeId : LongitudinalTagLeftTypeId);
			try
			{
				Reference reference = (string.IsNullOrEmpty(r.StableReference) ? new Reference(r.RebarElement) : Reference.ParseFromStableRepresentation(q2NUING5odW, r.StableReference));
				IndependentTag independentTag = IndependentTag.Create(q2NUING5odW, symId, ((Element)K3HUIcfVotc).Id, reference, addLeader: true, TagOrientation.Horizontal, xYZ);
				independentTag.LeaderEndCondition = LeaderEndCondition.Free;
				independentTag.SetLeaderEnd(reference, pointEnd);
				independentTag.SetLeaderElbow(reference, elbowPosition);
				independentTag.TagHeadPosition = xYZ;
			}
			catch (Exception)
			{
			}
		};
		foreach (gbmpTcPUeNC1i3hKoO4F k77PLFF0Tou in list)
		{
			List<RebarInfo> list_9 = (from r in list_4.Where((RebarInfo r) => !(r.MinU > k77PLFF0Tou.FilterU) && r.MaxU >= k77PLFF0Tou.FilterU).ToList()
				where ((!(r.MinU >= double_21 + 300.0 * FoXUybJJpIM) && r.MaxU > double_22 - 300.0 * FoXUybJJpIM) | list_8.Any((j8uvwxPHrwnUf8Z9uMho col) => (!(Math.Abs(k77PLFF0Tou.FilterU - (col.MSTPHXRyZd0(OptionUseFoundationForTagAndMcn) - 10.0 * FoXUybJJpIM)) >= 0.001) || Math.Abs(k77PLFF0Tou.FilterU - (col.oujPH04kcbY(OptionUseFoundationForTagAndMcn) + 10.0 * FoXUybJJpIM)) < 0.001) && !(r.MinU > col.MinU + 50.0 * FoXUybJJpIM) && r.MaxU >= col.MaxU - 50.0 * FoXUybJJpIM)) || !d9yPLopcjB2.Contains(r.RebarElement.Id)
				select r).ToList();
			List<RebarInfo> list3 = UmxUfMQK9Mx(list_9, bool_20: true, double_21, double_22);
			for (int num15 = 0; num15 < list3.Count; num15++)
			{
				RebarInfo rebarInfo = list3[num15];
				d9yPLopcjB2.Add(rebarInfo.RebarElement.Id);
				double num16 = num + num2 / 2.0 + (double)num15 * num2;
				double arg = asrUfm2dMPp(rebarInfo, k77PLFF0Tou.ElbowU);
				action(rebarInfo, k77PLFF0Tou.U, double_20 + num16, k77PLFF0Tou.ElbowU, arg, k77PLFF0Tou.IsRightSide);
			}
		}
		foreach (gbmpTcPUeNC1i3hKoO4F LURPCnpPn5U in list2)
		{
			List<RebarInfo> list_10 = (from r in list_5.Where((RebarInfo r) => !(r.MinU > LURPCnpPn5U.FilterU) && r.MaxU >= LURPCnpPn5U.FilterU).ToList()
				where ((!(r.MinU >= double_21 + 300.0 * FoXUybJJpIM) && r.MaxU > double_22 - 300.0 * FoXUybJJpIM) | list_8.Any((j8uvwxPHrwnUf8Z9uMho col) => (!(Math.Abs(LURPCnpPn5U.FilterU - (col.MSTPHXRyZd0(OptionUseFoundationForTagAndMcn) - 10.0 * FoXUybJJpIM)) >= 0.001) || Math.Abs(LURPCnpPn5U.FilterU - (col.oujPH04kcbY(OptionUseFoundationForTagAndMcn) + 10.0 * FoXUybJJpIM)) < 0.001) && !(r.MinU > col.MinU + 50.0 * FoXUybJJpIM) && r.MaxU >= col.MaxU - 50.0 * FoXUybJJpIM)) || !d9yPLopcjB2.Contains(r.RebarElement.Id)
				select r).ToList();
			List<RebarInfo> list4 = UmxUfMQK9Mx(list_10, bool_20: false, double_21, double_22);
			for (int num17 = 0; num17 < list4.Count; num17++)
			{
				RebarInfo rebarInfo2 = list4[num17];
				d9yPLopcjB2.Add(rebarInfo2.RebarElement.Id);
				double num18 = 0.0 - num - num2 / 2.0 - (double)num17 * num2;
				double arg2 = asrUfm2dMPp(rebarInfo2, LURPCnpPn5U.ElbowU);
				action(rebarInfo2, LURPCnpPn5U.U, double_19 + num18, LURPCnpPn5U.ElbowU, arg2, LURPCnpPn5U.IsRightSide);
			}
		}
		foreach (q60xknPHOTo6egJ86hyh xwrPCitMgwS in list_7)
		{
			foreach (RebarInfo item2 in list_6.Where((RebarInfo r) => !(r.MinU > xwrPCitMgwS.MidSpanU) && r.MaxU >= xwrPCitMgwS.MidSpanU).ToList())
			{
				double arg3 = xwrPCitMgwS.MidSpanU - 100.0 * FoXUybJJpIM - num6;
				double num19 = xwrPCitMgwS.MidSpanU - 100.0 * FoXUybJJpIM;
				double num20 = asrUfm2dMPp(item2, num19);
				double arg4 = num20 + 50.0 * FoXUybJJpIM;
				action(item2, arg3, arg4, num19, num20, arg6: false);
			}
		}
	}

	private void lk5UfN8DR4q(List<hKIBDqPH34ZN1CVb8ZdP> list_4, List<j8uvwxPHrwnUf8Z9uMho> list_5, List<q60xknPHOTo6egJ86hyh> list_6, List<RebarInfo> list_7, List<RebarInfo> list_8, List<RebarInfo> list_9, List<IV2PigPUTYwhi4xauHEO> list_10, double double_19, double double_20, double double_21, double double_22, double double_23)
	{
		if (list_4 != null && list_4.Count > 0)
		{
			f4iUyvXcgEV = list_4.Min((hKIBDqPH34ZN1CVb8ZdP b) => b.MinV);
			yiWUyBtXyt2 = list_4.Max((hKIBDqPH34ZN1CVb8ZdP b) => b.MaxV);
		}
		List<Grid> list = new FilteredElementCollector(q2NUING5odW, ((Element)K3HUIcfVotc).Id).OfClass(typeof(Grid)).Cast<Grid>().ToList();
		if (list.Count == 0)
		{
			list = new FilteredElementCollector(q2NUING5odW).OfClass(typeof(Grid)).Cast<Grid>().ToList();
		}
		double HWXPC9XFyq3 = double_22;
		Reference reference = ((!HasLeftBreak) ? haVUf2SBKEE(list_4.First().Element, bool_20: false, ref HWXPC9XFyq3) : null);
		Reference wKSPCMsjN2X = reference;
		if (!HasLeftBreak || list_5.Count <= 0)
		{
			if (wKSPCMsjN2X == null)
			{
				Grid grid = null;
				double num = double.MaxValue;
				double num2 = HWXPC9XFyq3;
				foreach (Grid item in list)
				{
					if (item.Curve is Line line)
					{
						double num3 = (line.GetEndPoint(0) - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
						double num4 = Math.Abs(num3 - double_22);
						if (num4 < num)
						{
							num = num4;
							grid = item;
							num2 = num3;
						}
					}
				}
				if (grid != null && num <= 300.0 * FoXUybJJpIM)
				{
					wKSPCMsjN2X = gMSUfQx398x(grid);
					HWXPC9XFyq3 = num2;
				}
			}
		}
		else
		{
			HWXPC9XFyq3 = list_5.First().MinU;
			if (list_5.First().Segments.Count > 0)
			{
				KQkKcjPHv6ll4SvNTfZ9 kQkKcjPHv6ll4SvNTfZ = list_5.First().Segments.OrderBy((KQkKcjPHv6ll4SvNTfZ9 kQkKcjPHv6ll4SvNTfZ7) => kQkKcjPHv6ll4SvNTfZ7.MinU).First();
				wKSPCMsjN2X = YahUfSy0vg2(kQkKcjPHv6ll4SvNTfZ.Element, bool_20: false);
			}
		}
		double jwrPCm60gMc = double_23;
		Reference reference2 = ((!HasRightBreak) ? haVUf2SBKEE(list_4.Last().Element, bool_20: true, ref jwrPCm60gMc) : null);
		Reference SZbPCxrHnOv = reference2;
		if (!HasRightBreak || list_5.Count <= 0)
		{
			if (SZbPCxrHnOv == null)
			{
				Grid grid2 = null;
				double num5 = double.MaxValue;
				double num6 = jwrPCm60gMc;
				foreach (Grid item2 in list)
				{
					if (item2.Curve is Line line2)
					{
						double num7 = (line2.GetEndPoint(0) - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
						double num8 = Math.Abs(num7 - double_23);
						if (num8 < num5)
						{
							num5 = num8;
							grid2 = item2;
							num6 = num7;
						}
					}
				}
				if (grid2 != null && num5 <= 300.0 * FoXUybJJpIM)
				{
					SZbPCxrHnOv = gMSUfQx398x(grid2);
					jwrPCm60gMc = num6;
				}
			}
		}
		else
		{
			jwrPCm60gMc = list_5.Last().MaxU;
			if (list_5.Last().Segments.Count > 0)
			{
				KQkKcjPHv6ll4SvNTfZ9 kQkKcjPHv6ll4SvNTfZ2 = list_5.Last().Segments.OrderByDescending((KQkKcjPHv6ll4SvNTfZ9 kQkKcjPHv6ll4SvNTfZ7) => kQkKcjPHv6ll4SvNTfZ7.MaxU).First();
				SZbPCxrHnOv = YahUfSy0vg2(kQkKcjPHv6ll4SvNTfZ2.Element, bool_20: true);
			}
		}
		Func<double, tjRv4qPURe41aomTA2Ub> func = (double v) => (wKSPCMsjN2X == null) ? new tjRv4qPURe41aomTA2Ub
		{
			U = HWXPC9XFyq3,
			V = v,
			RefStr = null
		} : new tjRv4qPURe41aomTA2Ub
		{
			U = HWXPC9XFyq3,
			V = v,
			DirectRef = wKSPCMsjN2X
		};
		Func<double, tjRv4qPURe41aomTA2Ub> func2 = (double v) => (SZbPCxrHnOv != null) ? new tjRv4qPURe41aomTA2Ub
		{
			U = jwrPCm60gMc,
			V = v,
			DirectRef = SZbPCxrHnOv
		} : new tjRv4qPURe41aomTA2Ub
		{
			U = jwrPCm60gMc,
			V = v,
			RefStr = null
		};
		List<tjRv4qPURe41aomTA2Ub> list2 = new List<tjRv4qPURe41aomTA2Ub>();
		list2.Add(func(double_19));
		list2.Add(func2(double_19));
		foreach (j8uvwxPHrwnUf8Z9uMho item3 in list_5)
		{
			Reference directRef = null;
			Reference directRef2 = null;
			if (item3.Segments.Count > 0)
			{
				KQkKcjPHv6ll4SvNTfZ9 kQkKcjPHv6ll4SvNTfZ3 = item3.Segments.OrderBy((KQkKcjPHv6ll4SvNTfZ9 kQkKcjPHv6ll4SvNTfZ7) => kQkKcjPHv6ll4SvNTfZ7.MinU).First();
				KQkKcjPHv6ll4SvNTfZ9 kQkKcjPHv6ll4SvNTfZ4 = item3.Segments.OrderByDescending((KQkKcjPHv6ll4SvNTfZ9 kQkKcjPHv6ll4SvNTfZ7) => kQkKcjPHv6ll4SvNTfZ7.MaxU).First();
				directRef = YahUfSy0vg2(kQkKcjPHv6ll4SvNTfZ3.Element, bool_20: false);
				directRef2 = YahUfSy0vg2(kQkKcjPHv6ll4SvNTfZ4.Element, bool_20: true);
			}
			list2.Add(new tjRv4qPURe41aomTA2Ub
			{
				U = item3.MinU,
				V = double_19,
				DirectRef = directRef
			});
			list2.Add(new tjRv4qPURe41aomTA2Ub
			{
				U = item3.MaxU,
				V = double_19,
				DirectRef = directRef2
			});
		}
		List<ChFVnXPU0r6ScUAcc1xr> list3 = yunUfTQcN6b(list_6, list_7, list_8);
		foreach (ChFVnXPU0r6ScUAcc1xr item4 in list3)
		{
			list2.Add(new tjRv4qPURe41aomTA2Ub
			{
				U = item4.ReplacementU,
				V = double_19,
				RefStr = item4.ReplacementRefStr
			});
		}
		foreach (RebarInfo s in list_7.OrderBy((RebarInfo st) => st.CenterU))
		{
			bool flag = false;
			q60xknPHOTo6egJ86hyh q60xknPHOTo6egJ86hyh2 = list_6.FirstOrDefault((q60xknPHOTo6egJ86hyh sp) => !(s.CenterU < sp.ClearStartU - 100.0 * FoXUybJJpIM) && s.CenterU <= sp.ClearEndU + 100.0 * FoXUybJJpIM);
			if (q60xknPHOTo6egJ86hyh2 != null)
			{
				flag = !(s.CenterU <= q60xknPHOTo6egJ86hyh2.ClearStartU + q60xknPHOTo6egJ86hyh2.L / 4.0) && s.CenterU < q60xknPHOTo6egJ86hyh2.ClearEndU - q60xknPHOTo6egJ86hyh2.L / 4.0;
			}
			if (!xgZUfZed1KD(s) && !flag)
			{
				if (s.LeftVerticalU > -999000.0 && s.LeftVerticalU > double_22 + 100.0 * FoXUybJJpIM && s.LeftVerticalU < double_23 - 100.0 * FoXUybJJpIM && !SlEUfRDoX6N(s.LeftVerticalU, list3) && !list2.Any((tjRv4qPURe41aomTA2Ub p) => Math.Abs(p.U - s.LeftVerticalU) < 180.0 * FoXUybJJpIM))
				{
					list2.Add(new tjRv4qPURe41aomTA2Ub
					{
						U = s.LeftVerticalU,
						V = double_19,
						RefStr = null
					});
				}
				if (s.RightVerticalU > -999000.0 && s.RightVerticalU > double_22 + 100.0 * FoXUybJJpIM && s.RightVerticalU < double_23 - 100.0 * FoXUybJJpIM && !SlEUfRDoX6N(s.RightVerticalU, list3) && !list2.Any((tjRv4qPURe41aomTA2Ub p) => Math.Abs(p.U - s.RightVerticalU) < 180.0 * FoXUybJJpIM))
				{
					list2.Add(new tjRv4qPURe41aomTA2Ub
					{
						U = s.RightVerticalU,
						V = double_19,
						RefStr = null
					});
				}
			}
		}
		foreach (ChFVnXPU0r6ScUAcc1xr item5 in list3)
		{
			list2.Add(new tjRv4qPURe41aomTA2Ub
			{
				U = item5.ReplacementU,
				V = double_19,
				RefStr = item5.ReplacementRefStr
			});
		}
		t8NUfgmYW4e(list2, double_19, bool_20: false);
		List<tjRv4qPURe41aomTA2Ub> list4 = new List<tjRv4qPURe41aomTA2Ub>();
		list4.Add(func(double_20));
		list4.Add(func2(double_20));
		foreach (j8uvwxPHrwnUf8Z9uMho item6 in list_5)
		{
			Reference directRef3 = null;
			double num9 = item6.CenterU;
			Grid grid3 = null;
			double num10 = double.MaxValue;
			foreach (Grid item7 in list)
			{
				if (item7.Curve is Line line3)
				{
					double num11 = (line3.GetEndPoint(0) - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
					double num12 = Math.Abs(num11 - item6.CenterU);
					if (num12 < num10)
					{
						num10 = num12;
						grid3 = item7;
						num9 = num11;
					}
				}
			}
			if (grid3 == null)
			{
				C4eUfDfa9P5($"Grid Match (Dim 2) for Column center {item6.CenterU * 304.8:0.0}mm: closestGrid is NULL");
			}
			else
			{
				directRef3 = gMSUfQx398x(grid3);
				C4eUfDfa9P5($"Grid Match (Dim 2) for Column center {item6.CenterU * 304.8:0.0}mm: GridName={grid3.Name}, gridU={num9 * 304.8:0.0}mm, dist={num10 * 304.8:0.0}mm (Ref OK)");
			}
			list4.Add(new tjRv4qPURe41aomTA2Ub
			{
				U = num9,
				V = double_20,
				DirectRef = directRef3
			});
			if (!item6.HasFoundation && item6.Segments.Count > 0)
			{
				KQkKcjPHv6ll4SvNTfZ9 kQkKcjPHv6ll4SvNTfZ5 = item6.Segments.OrderBy((KQkKcjPHv6ll4SvNTfZ9 kQkKcjPHv6ll4SvNTfZ7) => kQkKcjPHv6ll4SvNTfZ7.MinU).First();
				KQkKcjPHv6ll4SvNTfZ9 kQkKcjPHv6ll4SvNTfZ6 = item6.Segments.OrderByDescending((KQkKcjPHv6ll4SvNTfZ9 kQkKcjPHv6ll4SvNTfZ7) => kQkKcjPHv6ll4SvNTfZ7.MaxU).First();
				Reference directRef4 = YahUfSy0vg2(kQkKcjPHv6ll4SvNTfZ5.Element, bool_20: false);
				Reference directRef5 = YahUfSy0vg2(kQkKcjPHv6ll4SvNTfZ6.Element, bool_20: true);
				list4.Add(new tjRv4qPURe41aomTA2Ub
				{
					U = item6.MinU,
					V = double_20,
					DirectRef = directRef4
				});
				list4.Add(new tjRv4qPURe41aomTA2Ub
				{
					U = item6.MaxU,
					V = double_20,
					DirectRef = directRef5
				});
			}
		}
		foreach (IV2PigPUTYwhi4xauHEO item8 in list_10)
		{
			Reference directRef6 = YahUfSy0vg2(item8.Element, bool_20: false);
			Reference directRef7 = YahUfSy0vg2(item8.Element, bool_20: true);
			list4.Add(new tjRv4qPURe41aomTA2Ub
			{
				U = item8.MinU,
				V = double_20,
				DirectRef = directRef6
			});
			list4.Add(new tjRv4qPURe41aomTA2Ub
			{
				U = item8.MaxU,
				V = double_20,
				DirectRef = directRef7
			});
		}
		double maxU = list_5.First().MaxU;
		double minU = list_5.Last().MinU;
		foreach (RebarInfo item9 in list_9)
		{
			if (item9.MinU >= double_22 + 300.0 * FoXUybJJpIM || !(item9.MaxU > double_23 - 300.0 * FoXUybJJpIM))
			{
				double num13 = Math.Min(item9.StartPointU, item9.EndPointU);
				double num14 = Math.Max(item9.StartPointU, item9.EndPointU);
				if (num13 > maxU + 10.0 * FoXUybJJpIM && num13 < minU - 10.0 * FoXUybJJpIM)
				{
					list4.Add(new tjRv4qPURe41aomTA2Ub
					{
						U = num13,
						V = double_20,
						RefStr = null
					});
				}
				if (num14 > maxU + 10.0 * FoXUybJJpIM && num14 < minU - 10.0 * FoXUybJJpIM)
				{
					list4.Add(new tjRv4qPURe41aomTA2Ub
					{
						U = num14,
						V = double_20,
						RefStr = null
					});
				}
			}
		}
		t8NUfgmYW4e(list4, double_20, bool_20: false);
		List<tjRv4qPURe41aomTA2Ub> list5 = new List<tjRv4qPURe41aomTA2Ub>();
		list5.Add(func(double_21));
		list5.Add(func2(double_21));
		foreach (j8uvwxPHrwnUf8Z9uMho item10 in list_5)
		{
			Reference directRef8 = null;
			double num15 = item10.CenterU;
			Grid grid4 = null;
			double num16 = double.MaxValue;
			foreach (Grid item11 in list)
			{
				if (item11.Curve is Line line4)
				{
					double num17 = (line4.GetEndPoint(0) - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
					double num18 = Math.Abs(num17 - item10.CenterU);
					if (num18 < num16)
					{
						num16 = num18;
						grid4 = item11;
						num15 = num17;
					}
				}
			}
			if (grid4 == null)
			{
				C4eUfDfa9P5($"Grid Match (Dim 3) for Column center {item10.CenterU * 304.8:0.0}mm: closestGrid is NULL");
			}
			else
			{
				directRef8 = gMSUfQx398x(grid4);
				C4eUfDfa9P5($"Grid Match (Dim 3) for Column center {item10.CenterU * 304.8:0.0}mm: GridName={grid4.Name}, gridU={num15 * 304.8:0.0}mm, dist={num16 * 304.8:0.0}mm (Ref OK)");
			}
			list5.Add(new tjRv4qPURe41aomTA2Ub
			{
				U = num15,
				V = double_21,
				DirectRef = directRef8
			});
		}
		t8NUfgmYW4e(list5, double_21, bool_20: false);
		double num19 = double_22 - 180.0 * FoXUybJJpIM;
		hKIBDqPH34ZN1CVb8ZdP hKIBDqPH34ZN1CVb8ZdP2 = list_4[0];
		Reference directRef9 = iIHUfXlRd0V(hKIBDqPH34ZN1CVb8ZdP2.Element, bool_20: true, out var face_);
		Reference directRef10 = iIHUfXlRd0V(hKIBDqPH34ZN1CVb8ZdP2.Element, bool_20: false, out face_);
		double maxV = hKIBDqPH34ZN1CVb8ZdP2.MaxV;
		double minV = hKIBDqPH34ZN1CVb8ZdP2.MinV;
		List<tjRv4qPURe41aomTA2Ub> list6 = new List<tjRv4qPURe41aomTA2Ub>();
		list6.Add(new tjRv4qPURe41aomTA2Ub
		{
			U = num19,
			V = maxV,
			DirectRef = directRef9
		});
		list6.Add(new tjRv4qPURe41aomTA2Ub
		{
			U = num19,
			V = minV,
			DirectRef = directRef10
		});
		t8NUfgmYW4e(list6, num19, bool_20: true);
		WgDUfcVOqej(double_19, double_21);
	}

	private void WgDUfcVOqej(double double_19, double double_20)
	{
		try
		{
			List<Grid> list = new FilteredElementCollector(q2NUING5odW, ((Element)K3HUIcfVotc).Id).OfClass(typeof(Grid)).Cast<Grid>().ToList();
			if (list.Count == 0)
			{
				return;
			}
			double num = jMZU24Njw2G(3.5);
			double num2 = jMZU24Njw2G(2.0);
			double num3 = NNkUyPb8ZM5.Z + double_19 + num;
			double num4 = NNkUyPb8ZM5.Z + double_20 - num2;
			if (!(num3 > num4 + 100.0 * FoXUybJJpIM))
			{
				return;
			}
			foreach (Grid item in list)
			{
				try
				{
					item.SetDatumExtentType(DatumEnds.End0, (View)K3HUIcfVotc, DatumExtentType.ViewSpecific);
					item.SetDatumExtentType(DatumEnds.End1, (View)K3HUIcfVotc, DatumExtentType.ViewSpecific);
					IList<Curve> curvesInView = item.GetCurvesInView(DatumExtentType.ViewSpecific, (View)K3HUIcfVotc);
					if (curvesInView != null && curvesInView.Count != 0)
					{
						Curve curve = curvesInView[0];
						XYZ endPoint = curve.GetEndPoint(0);
						XYZ endPoint2 = curve.GetEndPoint(1);
						XYZ xYZ;
						XYZ xYZ2;
						if (!(endPoint.Z <= endPoint2.Z))
						{
							xYZ = new XYZ(endPoint.X, endPoint.Y, num3);
							xYZ2 = new XYZ(endPoint2.X, endPoint2.Y, num4);
						}
						else
						{
							xYZ = new XYZ(endPoint.X, endPoint.Y, num4);
							xYZ2 = new XYZ(endPoint2.X, endPoint2.Y, num3);
						}
						if (xYZ.DistanceTo(xYZ2) > 100.0 * FoXUybJJpIM)
						{
							Line curve2 = Line.CreateBound(xYZ, xYZ2);
							item.SetCurveInView(DatumExtentType.ViewSpecific, (View)K3HUIcfVotc, curve2);
						}
					}
				}
				catch (Exception ex)
				{
					C4eUfDfa9P5("Khong the chinh chieu dai Grid " + item.Name + ": " + ex.Message);
				}
			}
		}
		catch (Exception ex2)
		{
			C4eUfDfa9P5("Loi AdjustGridsExtentToDimensions: " + ex2.Message);
		}
	}

	private List<ChFVnXPU0r6ScUAcc1xr> yunUfTQcN6b(List<q60xknPHOTo6egJ86hyh> list_4, List<RebarInfo> list_5, List<RebarInfo> list_6)
	{
		List<ChFVnXPU0r6ScUAcc1xr> list = new List<ChFVnXPU0r6ScUAcc1xr>();
		if (list_4 == null || list_5 == null || list_6 == null)
		{
			return list;
		}
		double double_ = 400.0 * FoXUybJJpIM;
		double double_2 = 600.0 * FoXUybJJpIM;
		double double_3 = 150.0 * FoXUybJJpIM;
		foreach (q60xknPHOTo6egJ86hyh item in list_4)
		{
			double double_4 = (item.ClearStartU + item.ClearEndU) / 2.0;
			VucUf3rG4Mk(list, item, item.ClearStartU + item.L / 4.0, bool_20: true, double_4, list_5, list_6, double_, double_2, double_3);
			VucUf3rG4Mk(list, item, item.ClearEndU - item.L / 4.0, bool_20: false, double_4, list_5, list_6, double_, double_2, double_3);
		}
		return list;
	}

	private void VucUf3rG4Mk(List<ChFVnXPU0r6ScUAcc1xr> list_4, q60xknPHOTo6egJ86hyh q60xknPHOTo6egJ86hyh_0, double double_19, bool bool_20, double double_20, List<RebarInfo> list_5, List<RebarInfo> list_6, double double_21, double double_22, double double_23)
	{
		List<RebarInfo> list = (from s in list_5.Where(xgZUfZed1KD)
			where FAEUfPTQJJE(double_19, s.MinU, s.MaxU) <= double_21
			select s).ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<tjRv4qPURe41aomTA2Ub> list2 = new List<tjRv4qPURe41aomTA2Ub>();
		foreach (RebarInfo item in list_6)
		{
			double num = ((item.StartPointU <= -999000.0) ? item.MinU : item.StartPointU);
			double num2 = ((item.EndPointU <= -999000.0) ? item.MaxU : item.EndPointU);
			double num3 = Math.Min(num, num2);
			double num4 = Math.Max(num, num2);
			string refStr = ((num > num2) ? item.EndPointRef : item.StartPointRef);
			string refStr2 = ((num < num2) ? item.EndPointRef : item.StartPointRef);
			if (!bool_20)
			{
				if (num3 < q60xknPHOTo6egJ86hyh_0.ClearEndU - 10.0 * FoXUybJJpIM && num3 > double_20)
				{
					list2.Add(new tjRv4qPURe41aomTA2Ub
					{
						U = num3,
						RefStr = refStr
					});
				}
			}
			else if (num4 > q60xknPHOTo6egJ86hyh_0.ClearStartU + 10.0 * FoXUybJJpIM && num4 < double_20)
			{
				list2.Add(new tjRv4qPURe41aomTA2Ub
				{
					U = num4,
					RefStr = refStr2
				});
			}
		}
		if (list2.Count == 0)
		{
			return;
		}
		tjRv4qPURe41aomTA2Ub tjRv4qPURe41aomTA2Ub2 = list2.OrderBy((tjRv4qPURe41aomTA2Ub p) => Math.Abs(p.U - double_19)).First();
		double u = tjRv4qPURe41aomTA2Ub2.U;
		if (Math.Abs(u - double_19) <= double_22)
		{
			double val = list.Min((RebarInfo s) => s.MinU);
			double val2 = list.Max((RebarInfo s) => s.MaxU);
			double suppressMinU = Math.Min(val, double_19) - double_23;
			double suppressMaxU = Math.Max(val2, double_19) + double_23;
			list_4.Add(new ChFVnXPU0r6ScUAcc1xr
			{
				SuppressMinU = suppressMinU,
				SuppressMaxU = suppressMaxU,
				ReplacementU = u,
				ReplacementRefStr = tjRv4qPURe41aomTA2Ub2.RefStr
			});
			C4eUfDfa9P5($"Dim dai L/4: doi moc {((!bool_20) ? "phai" : "trai")} tu {double_19 * 304.8:0.0}mm sang dau thep gia cuong {u * 304.8:0.0}mm.");
		}
	}

	private bool xgZUfZed1KD(RebarInfo rebarInfo_0)
	{
		if (rebarInfo_0?.RebarElement == null)
		{
			return false;
		}
		try
		{
			Parameter parameter = rebarInfo_0.RebarElement.LookupParameter("@HT_RebarTag");
			object obj;
			if (parameter == null)
			{
				obj = null;
			}
			else
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_0090;
				}
			}
			obj = string.Empty;
			goto IL_0090;
			IL_0090:
			string text = ((string)obj).Replace("_", string.Empty).Replace(" ", string.Empty);
			if (text.IndexOf("DaiTreo", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Hanger", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("DaiGiaCuong", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("DaiPhu", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			double num = rebarInfo_0.RebarElement.MaxSpacing / FoXUybJJpIM;
			return rebarInfo_0.RebarElement.LayoutRule == RebarLayoutRule.NumberWithSpacing && rebarInfo_0.RebarElement.Quantity <= 12 && num > 0.0 && num <= 75.0;
		}
		catch
		{
			return false;
		}
	}

	private static double FAEUfPTQJJE(double double_19, double double_20, double double_21)
	{
		double num = Math.Min(double_20, double_21);
		double num2 = Math.Max(double_20, double_21);
		if (double_19 >= num)
		{
			if (double_19 <= num2)
			{
				return 0.0;
			}
			return double_19 - num2;
		}
		return num - double_19;
	}

	private static bool SlEUfRDoX6N(double double_19, List<ChFVnXPU0r6ScUAcc1xr> list_4)
	{
		return list_4.Any((ChFVnXPU0r6ScUAcc1xr c) => !(double_19 < c.SuppressMinU) && double_19 <= c.SuppressMaxU);
	}

	private void kk8UfJ1wIv2(List<j8uvwxPHrwnUf8Z9uMho> list_4, List<hKIBDqPH34ZN1CVb8ZdP> list_5, double double_19, double double_20)
	{
		FamilySymbol familySymbol = new FilteredElementCollector(q2NUING5odW).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents).Cast<FamilySymbol>()
			.FirstOrDefault((FamilySymbol familySymbol_0) =>
			{
				if (familySymbol_0.FamilyName.IndexOf("Break Line", StringComparison.OrdinalIgnoreCase) < 0 && familySymbol_0.FamilyName.IndexOf("Breakline", StringComparison.OrdinalIgnoreCase) < 0)
				{
					return false;
				}
				return familySymbol_0.Name == $"1-{Scale}" || familySymbol_0.Name.Replace(" ", "") == $"1-{Scale}";
			}) ?? new FilteredElementCollector(q2NUING5odW).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents).Cast<FamilySymbol>()
			.FirstOrDefault((FamilySymbol t) => t.FamilyName.IndexOf("Break Line", StringComparison.OrdinalIgnoreCase) >= 0 || t.FamilyName.IndexOf("Breakline", StringComparison.OrdinalIgnoreCase) >= 0);
		if (familySymbol == null)
		{
			return;
		}
		if (!familySymbol.IsActive)
		{
			familySymbol.Activate();
		}
		foreach (j8uvwxPHrwnUf8Z9uMho g in list_4)
		{
			List<hKIBDqPH34ZN1CVb8ZdP> list = list_5.Where((hKIBDqPH34ZN1CVb8ZdP b) => !(g.CenterU < b.MinU - 500.0 * FoXUybJJpIM) && g.CenterU <= b.MaxU + 500.0 * FoXUybJJpIM).ToList();
			double O2wPCQm6eYw = ((list.Count <= 0) ? double_20 : list.Max((hKIBDqPH34ZN1CVb8ZdP b) => b.MaxV));
			double dQsPCwc0Boe = ((list.Count <= 0) ? double_19 : list.Min((hKIBDqPH34ZN1CVb8ZdP b) => b.MinV));
			List<KQkKcjPHv6ll4SvNTfZ9> source = g.Segments.Where((KQkKcjPHv6ll4SvNTfZ9 s) => s.Element?.Category == null || s.Element.Category.Id.bqynAg4Pog4() != -2001320).ToList();
			List<KQkKcjPHv6ll4SvNTfZ9> list2 = source.Where((KQkKcjPHv6ll4SvNTfZ9 s) => !(s.MinV >= dQsPCwc0Boe - 100.0 * FoXUybJJpIM) && s.MaxV > dQsPCwc0Boe - 10.0 * FoXUybJJpIM).ToList();
			List<KQkKcjPHv6ll4SvNTfZ9> list3 = source.Where((KQkKcjPHv6ll4SvNTfZ9 s) => !(s.MaxV <= O2wPCQm6eYw + 100.0 * FoXUybJJpIM) && s.MinV < O2wPCQm6eYw + 10.0 * FoXUybJJpIM).ToList();
			if (list2.Count > 0)
			{
				double num = list2.Min((KQkKcjPHv6ll4SvNTfZ9 s) => s.MinU);
				double num2 = list2.Max((KQkKcjPHv6ll4SvNTfZ9 s) => s.MaxU);
				double double_21 = (num + num2) / 2.0;
				double num3 = num2 - num;
				XYZ xYZ = wWlU2ohi0Jk(double_21, dQsPCwc0Boe - 50.0 * FoXUybJJpIM);
				try
				{
					FamilyInstance familyInstance = null;
					if (familySymbol.Family.FamilyPlacementType != FamilyPlacementType.CurveBasedDetail)
					{
						familyInstance = q2NUING5odW.Create.NewFamilyInstance(xYZ, familySymbol, (View)K3HUIcfVotc);
						Line axis = Line.CreateBound(xYZ, xYZ + xjnUyR2ItBw);
						ElementTransformUtils.RotateElement(q2NUING5odW, familyInstance.Id, axis, 4.71238898038469);
					}
					else
					{
						XYZ endpoint = xYZ - muTUyJZVfEv * (num3 / 2.0);
						XYZ endpoint2 = xYZ + muTUyJZVfEv * (num3 / 2.0);
						Line line = Line.CreateBound(endpoint, endpoint2);
						familyInstance = q2NUING5odW.Create.NewFamilyInstance(line, familySymbol, (View)K3HUIcfVotc);
						Line axis2 = Line.CreateBound(xYZ, xYZ + xjnUyR2ItBw);
						ElementTransformUtils.RotateElement(q2NUING5odW, familyInstance.Id, axis2, 4.71238898038469);
					}
					if (familyInstance != null)
					{
						Parameter parameter = familyInstance.LookupParameter("Width") ?? familyInstance.LookupParameter("Chiều rộng");
						if (parameter != null && !parameter.IsReadOnly)
						{
							parameter.Set(num3);
						}
					}
				}
				catch
				{
				}
			}
			if (list3.Count <= 0)
			{
				continue;
			}
			double num4 = list3.Min((KQkKcjPHv6ll4SvNTfZ9 s) => s.MinU);
			double num5 = list3.Max((KQkKcjPHv6ll4SvNTfZ9 s) => s.MaxU);
			double double_22 = (num4 + num5) / 2.0;
			double num6 = num5 - num4;
			XYZ xYZ2 = wWlU2ohi0Jk(double_22, O2wPCQm6eYw + 50.0 * FoXUybJJpIM);
			try
			{
				FamilyInstance familyInstance2 = null;
				if (familySymbol.Family.FamilyPlacementType != FamilyPlacementType.CurveBasedDetail)
				{
					familyInstance2 = q2NUING5odW.Create.NewFamilyInstance(xYZ2, familySymbol, (View)K3HUIcfVotc);
					Line axis3 = Line.CreateBound(xYZ2, xYZ2 + xjnUyR2ItBw);
					ElementTransformUtils.RotateElement(q2NUING5odW, familyInstance2.Id, axis3, Math.PI / 2.0);
				}
				else
				{
					XYZ endpoint3 = xYZ2 - muTUyJZVfEv * (num6 / 2.0);
					XYZ endpoint4 = xYZ2 + muTUyJZVfEv * (num6 / 2.0);
					Line line2 = Line.CreateBound(endpoint3, endpoint4);
					familyInstance2 = q2NUING5odW.Create.NewFamilyInstance(line2, familySymbol, (View)K3HUIcfVotc);
					Line axis4 = Line.CreateBound(xYZ2, xYZ2 + xjnUyR2ItBw);
					ElementTransformUtils.RotateElement(q2NUING5odW, familyInstance2.Id, axis4, Math.PI / 2.0);
				}
				if (familyInstance2 != null)
				{
					Parameter parameter2 = familyInstance2.LookupParameter("Width") ?? familyInstance2.LookupParameter("Chiều rộng");
					if (parameter2 != null && !parameter2.IsReadOnly)
					{
						parameter2.Set(num6);
					}
				}
			}
			catch
			{
			}
		}
	}

	private void C4eUfDfa9P5(string string_3)
	{
		try
		{
			File.AppendAllText("F:\\00_HtCode\\log.txt", $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {string_3}\n");
		}
		catch
		{
		}
	}

	private void KhNUfbraNvl(List<hKIBDqPH34ZN1CVb8ZdP> list_4, List<q60xknPHOTo6egJ86hyh> list_5, double double_19)
	{
		C4eUfDfa9P5("--- PlaceSpotElevation Bat Dau ---");
		try
		{
			SpotDimensionType spotDimensionType = null;
			if (!(SpotElevationTypeId != ElementId.InvalidElementId))
			{
				goto IL_0023;
			}
			spotDimensionType = q2NUING5odW.GetElement(SpotElevationTypeId) as SpotDimensionType;
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(48, 2);
			defaultInterpolatedStringHandler.AppendLiteral("SpotElevationTypeId tu UI: ");
			defaultInterpolatedStringHandler.AppendFormatted(SpotElevationTypeId);
			defaultInterpolatedStringHandler.AppendLiteral(", resolved spotType: ");
			object obj;
			if (spotDimensionType != null)
			{
				obj = spotDimensionType.Name;
				if (obj != null)
				{
					goto IL_0364;
				}
			}
			else
			{
				obj = null;
			}
			obj = "NULL";
			goto IL_0364;
			IL_0364:
			defaultInterpolatedStringHandler.AppendFormatted((string?)obj);
			C4eUfDfa9P5(defaultInterpolatedStringHandler.ToStringAndClear());
			goto IL_0023;
			IL_0029:
			if (spotDimensionType == null)
			{
				C4eUfDfa9P5("ERROR: Khong tim thay SpotDimensionType nao trong document.");
				return;
			}
			List<PkwRIXPUSm3XxFK514Ik> list = N0HUfv6QBkX(list_4, list_5);
			bool flag = false;
			foreach (PkwRIXPUSm3XxFK514Ik item in list)
			{
				if (flag)
				{
					break;
				}
				try
				{
					hKIBDqPH34ZN1CVb8ZdP beam = item.Beam;
					double u = item.U;
					XYZ xYZ = wWlU2ohi0Jk(u, beam.MaxV);
					if (beam.Element.Location is LocationCurve locationCurve)
					{
						double num = (locationCurve.Curve.Evaluate(0.5, normalized: true) - NNkUyPb8ZM5).DotProduct(xjnUyR2ItBw);
						xYZ += num * xjnUyR2ItBw;
					}
					C4eUfDfa9P5($"Thu SpotElevation: Beam={beam.Element.Id}, U={u * 304.8:0.0}mm, Target={xYZ}");
					if (Vi3UfBYfnGs(beam.Element, xYZ, out var reference_, out var xyz_))
					{
						XYZ xYZ2 = xyz_ - NNkUyPb8ZM5;
						double double_20 = xYZ2.DotProduct(muTUyJZVfEv);
						double num2 = xYZ2.DotProduct(xjnUyR2ItBw);
						XYZ xYZ3 = wWlU2ohi0Jk(double_19 + 50.0 * FoXUybJJpIM, double_20) + num2 * xjnUyR2ItBw;
						XYZ xYZ4 = (xyz_ + xYZ3) / 2.0;
						C4eUfDfa9P5($"  Project OK. ptSpot={xyz_}, ptBend={xYZ4}, ptText={xYZ3}");
						SpotDimension spotDimension = q2NUING5odW.Create.NewSpotElevation((View)K3HUIcfVotc, reference_, xyz_, xYZ4, xYZ3, xyz_, hasLeader: true);
						if (spotDimension != null)
						{
							spotDimension.ChangeTypeId(spotDimensionType.Id);
							q2NUING5odW.Regenerate();
							C4eUfDfa9P5($"Tao SpotElevation tren mat dam 3D THANH CONG! ElementId: {spotDimension.Id}");
							flag = true;
						}
					}
					else
					{
						C4eUfDfa9P5("  Khong co mat tren hop le chua diem ung vien nay.");
					}
				}
				catch (Exception ex)
				{
					C4eUfDfa9P5("  That bai voi ung vien hien tai: " + ex.Message);
				}
			}
			if (!flag)
			{
				C4eUfDfa9P5($"PlaceSpotElevation THAT BAI sau {list.Count} vi tri: " + "khong tim thay mat tren co Reference hop le de tao SpotElevation.");
			}
			goto end_IL_000c;
			IL_03c7:
			object obj2;
			C4eUfDfa9P5("Fallback lay tu doc: " + (string?)obj2);
			goto IL_0029;
			IL_0023:
			if (spotDimensionType != null)
			{
				goto IL_0029;
			}
			spotDimensionType = new FilteredElementCollector(q2NUING5odW).OfClass(typeof(SpotDimensionType)).Cast<SpotDimensionType>().FirstOrDefault((SpotDimensionType t) => t.Name.Contains("Cao độ mặt đứng")) ?? new FilteredElementCollector(q2NUING5odW).OfClass(typeof(SpotDimensionType)).Cast<SpotDimensionType>().FirstOrDefault();
			if (spotDimensionType != null)
			{
				obj2 = spotDimensionType.Name;
				if (obj2 != null)
				{
					goto IL_03c7;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "NULL";
			goto IL_03c7;
			end_IL_000c:;
		}
		catch (Exception ex2)
		{
			C4eUfDfa9P5("EXCEPTION trong PlaceSpotElevation: " + ex2.Message + "\n" + ex2.StackTrace);
		}
		C4eUfDfa9P5("--- PlaceSpotElevation Ket Thuc ---");
	}

	private List<PkwRIXPUSm3XxFK514Ik> N0HUfv6QBkX(List<hKIBDqPH34ZN1CVb8ZdP> list_4, List<q60xknPHOTo6egJ86hyh> list_5)
	{
		List<PkwRIXPUSm3XxFK514Ik> gJRPCfREC6B = new List<PkwRIXPUSm3XxFK514Ik>();
		HashSet<string> weqPC2ENjVX = new HashSet<string>();
		Action<double> action = (double u) =>
		{
			hKIBDqPH34ZN1CVb8ZdP hKIBDqPH34ZN1CVb8ZdP2 = list_4.FirstOrDefault((hKIBDqPH34ZN1CVb8ZdP b) => !(u < b.MinU - 10.0 * FoXUybJJpIM) && u <= b.MaxU + 10.0 * FoXUybJJpIM);
			if (hKIBDqPH34ZN1CVb8ZdP2 != null)
			{
				string item = $"{hKIBDqPH34ZN1CVb8ZdP2.Element.Id.bqynAg4Pog4()}:{Math.Round(u, 6)}";
				if (weqPC2ENjVX.Add(item))
				{
					gJRPCfREC6B.Add(new PkwRIXPUSm3XxFK514Ik
					{
						Beam = hKIBDqPH34ZN1CVb8ZdP2,
						U = u
					});
				}
			}
		};
		foreach (q60xknPHOTo6egJ86hyh item2 in list_5)
		{
			action(item2.ClearStartU + 50.0 * FoXUybJJpIM);
			action(item2.MidSpanU);
		}
		foreach (hKIBDqPH34ZN1CVb8ZdP item3 in list_4)
		{
			action((item3.MinU + item3.MaxU) / 2.0);
		}
		return gJRPCfREC6B;
	}

	private bool Vi3UfBYfnGs(Element element_0, XYZ xyz_4, out Reference reference_0, out XYZ xyz_5)
	{
		reference_0 = null;
		xyz_5 = null;
		Options options = new Options
		{
			View = (View)K3HUIcfVotc,
			ComputeReferences = true,
			IncludeNonVisibleObjects = false
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement == null)
		{
			return false;
		}
		List<McoMuTPU5qSRV4dwnayM> list = new List<McoMuTPU5qSRV4dwnayM>();
		LnhUfGx9W2S(geometryElement, Transform.Identity, xyz_4, list, bool_20: false);
		McoMuTPU5qSRV4dwnayM mcoMuTPU5qSRV4dwnayM = list.OrderBy((McoMuTPU5qSRV4dwnayM p) => p.Distance).FirstOrDefault();
		if (mcoMuTPU5qSRV4dwnayM == null)
		{
			return false;
		}
		reference_0 = mcoMuTPU5qSRV4dwnayM.Reference;
		xyz_5 = mcoMuTPU5qSRV4dwnayM.Point;
		C4eUfDfa9P5($"  Tim thay {list.Count} mat tren chua diem; chon mat gan nhat tu {(mcoMuTPU5qSRV4dwnayM.IsSymbolGeometry ? "SymbolGeometry" : "top-level geometry")}, sai lech={mcoMuTPU5qSRV4dwnayM.Distance * 304.8:0.000}mm.");
		return true;
	}

	private void LnhUfGx9W2S(GeometryElement geometryElement_0, Transform transform_0, XYZ xyz_4, List<McoMuTPU5qSRV4dwnayM> list_4, bool bool_20)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (!(symbolGeometry == null))
					{
						Transform transform_1 = transform_0.Multiply(geometryInstance.Transform);
						LnhUfGx9W2S(symbolGeometry, transform_1, xyz_4, list_4, bool_20: true);
					}
				}
				continue;
			}
			XYZ point = transform_0.Inverse.OfPoint(xyz_4);
			foreach (Face face in solid.Faces)
			{
				PlanarFace planarFace = face as PlanarFace;
				if (planarFace == null || face.Reference == null)
				{
					continue;
				}
				XYZ faceNormal = planarFace.FaceNormal;
				if (!(transform_0.OfVector(faceNormal).Normalize().Z <= 0.95))
				{
					IntersectionResult intersectionResult = face.Project(point);
					if (intersectionResult != null)
					{
						XYZ xYZ = transform_0.OfPoint(intersectionResult.XYZPoint);
						list_4.Add(new McoMuTPU5qSRV4dwnayM
						{
							Reference = face.Reference,
							Point = xYZ,
							Distance = xYZ.DistanceTo(xyz_4),
							IsSymbolGeometry = bool_20
						});
					}
				}
			}
		}
	}

	private List<vsaUqPPHCIBvQXGWwbU1> oaSUfhREQMG(List<hKIBDqPH34ZN1CVb8ZdP> list_4, List<q60xknPHOTo6egJ86hyh> list_5, List<j8uvwxPHrwnUf8Z9uMho> list_6)
	{
		List<vsaUqPPHCIBvQXGWwbU1> list = new List<vsaUqPPHCIBvQXGWwbU1>();
		double num = 0.0;
		double num2 = 0.0;
		double minU = list_6.First().MinU;
		double maxU = list_6.Last().MaxU;
		double minU2 = list_4.First().MinU;
		double maxU2 = list_4.Last().MaxU;
		if (!(minU - minU2 <= 300.0 * FoXUybJJpIM))
		{
			num = minU - minU2;
		}
		if (!(maxU2 - maxU <= 300.0 * FoXUybJJpIM))
		{
			num2 = maxU2 - maxU;
		}
		List<BWG3qvPUmFIDHuBVIjNe> list2 = new List<BWG3qvPUmFIDHuBVIjNe>();
		if (!(num <= 300.0 * FoXUybJJpIM))
		{
			list2.Add(new BWG3qvPUmFIDHuBVIjNe
			{
				U = minU2 + num / 2.0,
				Type = "Consol trai",
				Depth = 150.0 * FoXUybJJpIM
			});
		}
		for (int i = 0; i < list_5.Count; i++)
		{
			q60xknPHOTo6egJ86hyh q60xknPHOTo6egJ86hyh2 = list_5[i];
			double num3 = ((q60xknPHOTo6egJ86hyh2.LeftCol == null) ? q60xknPHOTo6egJ86hyh2.ClearStartU : q60xknPHOTo6egJ86hyh2.LeftCol.oujPH04kcbY(OptionUseFoundationForTagAndMcn));
			double num4 = ((q60xknPHOTo6egJ86hyh2.RightCol == null) ? q60xknPHOTo6egJ86hyh2.ClearEndU : q60xknPHOTo6egJ86hyh2.RightCol.MSTPHXRyZd0(OptionUseFoundationForTagAndMcn));
			list2.Add(new BWG3qvPUmFIDHuBVIjNe
			{
				U = num3 + SectionOffsetMm * FoXUybJJpIM,
				Type = $"Span {q60xknPHOTo6egJ86hyh2.Index} Goi trai",
				Depth = 150.0 * FoXUybJJpIM
			});
			list2.Add(new BWG3qvPUmFIDHuBVIjNe
			{
				U = q60xknPHOTo6egJ86hyh2.MidSpanU,
				Type = $"Span {q60xknPHOTo6egJ86hyh2.Index} Giua nhip",
				Depth = 250.0 * FoXUybJJpIM
			});
			list2.Add(new BWG3qvPUmFIDHuBVIjNe
			{
				U = num4 - SectionOffsetMm * FoXUybJJpIM,
				Type = $"Span {q60xknPHOTo6egJ86hyh2.Index} Goi phai",
				Depth = 150.0 * FoXUybJJpIM
			});
		}
		if (!(num2 <= 300.0 * FoXUybJJpIM))
		{
			list2.Add(new BWG3qvPUmFIDHuBVIjNe
			{
				U = maxU + num2 / 2.0,
				Type = "Consol phai",
				Depth = 150.0 * FoXUybJJpIM
			});
		}
		list2 = list2.OrderBy((BWG3qvPUmFIDHuBVIjNe t) => t.U).ToList();
		bool flag = Math.Abs(rD8UyDOMwA9.X) >= Math.Abs(rD8UyDOMwA9.Y);
		ElementId id = ((!flag) ? McnDetailViewTypePyId : McnDetailViewTypePxId);
		ElementId elementId = ((!flag) ? McnViewTemplatePyId : McnViewTemplatePxId);
		if (!(q2NUING5odW.GetElement(id) is ViewFamilyType viewFamilyType) || (viewFamilyType.ViewFamily != ViewFamily.Detail && viewFamilyType.ViewFamily != ViewFamily.Section))
		{
			return list;
		}
		object obj;
		if (!string.IsNullOrWhiteSpace(BeamMarkOverride))
		{
			obj = BeamMarkOverride.Trim();
		}
		else
		{
			Parameter parameter = ((Element)list_4.First().Element).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_03fe;
				}
			}
			else
			{
				obj = null;
			}
			Parameter parameter2 = ((Element)list_4.First().Element).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter2 != null)
			{
				obj = parameter2.AsString();
				if (obj != null)
				{
					goto IL_03fe;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
		}
		goto IL_03fe;
		IL_03fe:
		string text = (string)obj;
		string name = list_4.First().Element.Name;
		string value = (string.IsNullOrEmpty(text) ? name : text);
		foreach (View item in (from View v in new FilteredElementCollector(q2NUING5odW).OfClass(typeof(View))
			where v.ViewType == ViewType.Section || v.ViewType == ViewType.Detail
			select v).ToList())
		{
			if ((!string.IsNullOrEmpty(text) && item.Name.StartsWith(text + "_MCN")) || item.Name.StartsWith(name + "_MCN"))
			{
				try
				{
					item.Name = item.Name + "_old_" + Guid.NewGuid().ToString().Substring(0, 8);
					q2NUING5odW.Delete(item.Id);
				}
				catch
				{
				}
			}
		}
		List<Rebar> list_7 = qgFUfLl1wuD(list_4);
		i9xUfCTM90F(list_7, list_4, list_6, out var list_8, out var list_9, out var list_10, out var list_11);
		List<RebarInfo> list3 = new List<RebarInfo>();
		list3.AddRange(list_9);
		list3.AddRange(list_10);
		list3.AddRange(list_11);
		Dictionary<string, ViewSection> dictionary = new Dictionary<string, ViewSection>();
		int num5 = 1;
		foreach (BWG3qvPUmFIDHuBVIjNe crGPCuJlIym in list2)
		{
			hKIBDqPH34ZN1CVb8ZdP hKIBDqPH34ZN1CVb8ZdP2 = list_4.FirstOrDefault((hKIBDqPH34ZN1CVb8ZdP b) => !(crGPCuJlIym.U < b.MinU - 50.0 * FoXUybJJpIM) && crGPCuJlIym.U <= b.MaxU + 50.0 * FoXUybJJpIM) ?? list_4[0];
			double num6 = 300.0 * FoXUybJJpIM;
			double num7 = 600.0 * FoXUybJJpIM;
			if (hKIBDqPH34ZN1CVb8ZdP2.Element != null)
			{
				num6 = hKIBDqPH34ZN1CVb8ZdP2.Element.Symbol.LookupParameter("b")?.AsDouble() ?? hKIBDqPH34ZN1CVb8ZdP2.Element.Symbol.LookupParameter("Width")?.AsDouble() ?? num6;
				num7 = hKIBDqPH34ZN1CVb8ZdP2.Element.Symbol.LookupParameter("h")?.AsDouble() ?? hKIBDqPH34ZN1CVb8ZdP2.Element.Symbol.LookupParameter("Height")?.AsDouble() ?? num7;
			}
			XYZ xYZ = NNkUyPb8ZM5 + rD8UyDOMwA9 * crGPCuJlIym.U;
			if (hKIBDqPH34ZN1CVb8ZdP2.Element != null)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)hKIBDqPH34ZN1CVb8ZdP2.Element).get_BoundingBox((View)K3HUIcfVotc) ?? ((Element)hKIBDqPH34ZN1CVb8ZdP2.Element).get_BoundingBox((View)null);
				double num8 = hKIBDqPH34ZN1CVb8ZdP2.CenterV;
				double num9 = 0.0;
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ2 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					if (!(Math.Abs(num8) >= 1E-06))
					{
						num8 = (xYZ2 - NNkUyPb8ZM5).DotProduct(muTUyJZVfEv);
					}
					num9 = (xYZ2 - NNkUyPb8ZM5).DotProduct(xjnUyR2ItBw);
				}
				xYZ = xYZ + muTUyJZVfEv * num8 + xjnUyR2ItBw * num9;
			}
			double num10 = 150.0 * FoXUybJJpIM;
			double num11 = 150.0 * FoXUybJJpIM;
			double num12 = num6 / 2.0 + num10;
			List<RebarInfo> list4 = list3.Where((RebarInfo r) => !(crGPCuJlIym.U < r.MinU - 50.0 * FoXUybJJpIM) && crGPCuJlIym.U <= r.MaxU + 50.0 * FoXUybJJpIM).ToList();
			RebarInfo rebarInfo = list_8.FirstOrDefault((RebarInfo s) => !(crGPCuJlIym.U < s.MinU - 50.0 * FoXUybJJpIM) && crGPCuJlIym.U <= s.MaxU + 50.0 * FoXUybJJpIM);
			string key = X1YUfw2lHi7(num6, num7, list4, rebarInfo);
			_ = xYZ + xjnUyR2ItBw * num12;
			_ = xYZ - xjnUyR2ItBw * num12;
			if (!dictionary.ContainsKey(key))
			{
				string name2 = $"{value}_MCN{num5}";
				Transform identity = Transform.Identity;
				identity.Origin = xYZ;
				identity.BasisX = -xjnUyR2ItBw;
				identity.BasisY = muTUyJZVfEv;
				identity.BasisZ = rD8UyDOMwA9;
				BoundingBoxXYZ boundingBoxXYZ2 = new BoundingBoxXYZ();
				boundingBoxXYZ2.Transform = identity;
				boundingBoxXYZ2.Min = new XYZ(0.0 - num12, (0.0 - num7) / 2.0 - num11, 0.0);
				boundingBoxXYZ2.Max = new XYZ(num12, num7 / 2.0 + num11, crGPCuJlIym.Depth);
				try
				{
					ViewSection viewSection = ((viewFamilyType.ViewFamily != ViewFamily.Detail) ? ViewSection.CreateSection(q2NUING5odW, viewFamilyType.Id, boundingBoxXYZ2) : ViewSection.CreateDetail(q2NUING5odW, viewFamilyType.Id, boundingBoxXYZ2));
					if (elementId != null && elementId != ElementId.InvalidElementId)
					{
						try
						{
							viewSection.ViewTemplateId = elementId;
						}
						catch
						{
						}
					}
					BeamSectionHelper.lBwUSZsvVk8(q2NUING5odW, viewSection, Scale);
					viewSection.Name = name2;
					viewSection.CropBoxActive = true;
					viewSection.CropBoxVisible = false;
					dictionary.Add(key, viewSection);
					CreatedMcnViews.Add(viewSection);
					num5++;
					list.Add(new vsaUqPPHCIBvQXGWwbU1
					{
						Section = viewSection,
						BeamWidth = num6,
						BeamHeight = num7,
						CrossingLongs = list4,
						CrossingStirrup = rebarInfo,
						BeamElement = hKIBDqPH34ZN1CVb8ZdP2.Element
					});
				}
				catch (Exception)
				{
				}
				continue;
			}
			ViewSection viewSection2 = dictionary[key];
			bool flag2 = false;
			try
			{
				XYZ headPoint = xYZ + (num7 / 2.0 + num11) * muTUyJZVfEv;
				XYZ tailPoint = xYZ - (num7 / 2.0 + num11) * muTUyJZVfEv;
				ViewSection.CreateReferenceSection(q2NUING5odW, ((Element)K3HUIcfVotc).Id, viewSection2.Id, headPoint, tailPoint);
				flag2 = true;
			}
			catch (Exception)
			{
			}
			if (flag2)
			{
				continue;
			}
			string name3 = $"{value}_MCN{num5}";
			Transform identity2 = Transform.Identity;
			identity2.Origin = xYZ;
			identity2.BasisX = -xjnUyR2ItBw;
			identity2.BasisY = muTUyJZVfEv;
			identity2.BasisZ = rD8UyDOMwA9;
			BoundingBoxXYZ boundingBoxXYZ3 = new BoundingBoxXYZ();
			boundingBoxXYZ3.Transform = identity2;
			boundingBoxXYZ3.Min = new XYZ(0.0 - num12, (0.0 - num7) / 2.0 - num11, 0.0);
			boundingBoxXYZ3.Max = new XYZ(num12, num7 / 2.0 + num11, crGPCuJlIym.Depth);
			try
			{
				ViewSection viewSection3 = ((viewFamilyType.ViewFamily != ViewFamily.Detail) ? ViewSection.CreateSection(q2NUING5odW, viewFamilyType.Id, boundingBoxXYZ3) : ViewSection.CreateDetail(q2NUING5odW, viewFamilyType.Id, boundingBoxXYZ3));
				if (elementId != null && elementId != ElementId.InvalidElementId)
				{
					try
					{
						viewSection3.ViewTemplateId = elementId;
					}
					catch
					{
					}
				}
				BeamSectionHelper.lBwUSZsvVk8(q2NUING5odW, viewSection3, Scale);
				viewSection3.Name = name3;
				viewSection3.CropBoxActive = true;
				viewSection3.CropBoxVisible = false;
				dictionary.Add(key, viewSection3);
				CreatedMcnViews.Add(viewSection3);
				num5++;
				list.Add(new vsaUqPPHCIBvQXGWwbU1
				{
					Section = viewSection3,
					BeamWidth = num6,
					BeamHeight = num7,
					CrossingLongs = list4,
					CrossingStirrup = rebarInfo,
					BeamElement = hKIBDqPH34ZN1CVb8ZdP2.Element
				});
			}
			catch (Exception)
			{
			}
		}
		return list;
	}

	private string X1YUfw2lHi7(double double_19, double double_20, List<RebarInfo> list_4, RebarInfo rebarInfo_0)
	{
		List<string> list = new List<string>();
		list.Add($"Geom:{Math.Round(double_19 / FoXUybJJpIM)}x{Math.Round(double_20 / FoXUybJJpIM)}");
		if (rebarInfo_0 == null)
		{
			list.Add("Stirrup:None");
		}
		else
		{
			double maxSpacing = rebarInfo_0.RebarElement.MaxSpacing;
			list.Add($"Stirrup:d{Math.Round(rebarInfo_0.Diameter)}a{Math.Round(maxSpacing / FoXUybJJpIM)}");
		}
		List<string> list2 = new List<string>();
		using (List<RebarInfo>.Enumerator enumerator = list_4.GetEnumerator())
		{
			string value;
			object obj;
			double value2;
			RebarInfo current;
			double value3;
			for (; enumerator.MoveNext(); value = (string)obj, value2 = current.RebarElement.Quantity, value3 = Math.Round(current.V / FoXUybJJpIM / 10.0) * 10.0, list2.Add($"Rebar(N:{value},D:{Math.Round(current.Diameter)},Q:{value2},V:{value3})"))
			{
				current = enumerator.Current;
				Parameter parameter = ((Element)current.RebarElement).get_Parameter(BuiltInParameter.REBAR_NUMBER);
				if (parameter != null)
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						continue;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
			}
		}
		list2.Sort();
		list.Add("Long:" + string.Join("|", list2));
		return string.Join(";;", list);
	}

	private Reference gMSUfQx398x(Grid grid_0)
	{
		if (grid_0 == null)
		{
			return null;
		}
		try
		{
			Options options = new Options
			{
				ComputeReferences = true,
				View = (View)K3HUIcfVotc
			};
			GeometryElement geometryElement = ((Element)grid_0).get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					Line line = item as Line;
					if (line == null && item is Curve curve)
					{
						line = curve as Line;
					}
					if (line != null && line.Reference != null)
					{
						double num = Math.Abs(line.Direction.DotProduct(rD8UyDOMwA9));
						if (num <= 0.001)
						{
							C4eUfDfa9P5("GetGridRef: Tim thay Line Geometry Reference vuong goc cho Grid " + grid_0.Name);
							return line.Reference;
						}
						C4eUfDfa9P5($"GetGridRef: Grid {grid_0.Name} cat xien voi phuong View (dot={num:0.0000}) -> Tra ve NULL de dung Invisible Line anchor");
						return null;
					}
				}
			}
		}
		catch (Exception ex)
		{
			C4eUfDfa9P5("GetGridRef error cho Grid " + grid_0.Name + ": " + ex.Message);
		}
		C4eUfDfa9P5("GetGridRef: Khong lay duoc Geometry Reference hop le cho Grid " + grid_0.Name + " -> Tra ve NULL");
		return null;
	}

	private ElementId fNLUf6dArOq()
	{
		Category category = q2NUING5odW.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
		if (category != null)
		{
			CategoryNameMap subCategories = category.SubCategories;
			foreach (Category item in subCategories)
			{
				try
				{
					GraphicsStyle graphicsStyle = Category.GetCategory(q2NUING5odW, BuiltInCategory.OST_InvisibleLines)?.GetGraphicsStyle(GraphicsStyleType.Projection);
					if (graphicsStyle != null)
					{
						return graphicsStyle.Id;
					}
				}
				catch
				{
				}
				if (item.Name.Equals("<Invisible lines>", StringComparison.OrdinalIgnoreCase))
				{
					GraphicsStyle graphicsStyle2 = item.GetGraphicsStyle(GraphicsStyleType.Projection);
					if (graphicsStyle2 != null)
					{
						return graphicsStyle2.Id;
					}
				}
			}
			foreach (Category item2 in subCategories)
			{
				string name = item2.Name;
				if (name.IndexOf("invisible", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("invis", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					C4eUfDfa9P5("GetInvisibleLineStyleId: Dung fallback tu khoa cho subCat: " + item2.Name);
					GraphicsStyle graphicsStyle3 = item2.GetGraphicsStyle(GraphicsStyleType.Projection);
					if (graphicsStyle3 != null)
					{
						return graphicsStyle3.Id;
					}
				}
			}
			foreach (Category item3 in subCategories)
			{
				string name2 = item3.Name;
				if (name2.StartsWith("<") && name2.EndsWith(">") && (name2.IndexOf("ẩn", StringComparison.OrdinalIgnoreCase) >= 0 || name2.IndexOf("an", StringComparison.OrdinalIgnoreCase) >= 0 || name2.IndexOf("hidden", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					C4eUfDfa9P5("GetInvisibleLineStyleId: Dung fallback ky tu dac biet cho subCat: " + name2);
					GraphicsStyle graphicsStyle4 = item3.GetGraphicsStyle(GraphicsStyleType.Projection);
					if (graphicsStyle4 != null)
					{
						return graphicsStyle4.Id;
					}
				}
			}
			foreach (Category item4 in subCategories)
			{
				if (item4.Name.Equals("<Thin Lines>", StringComparison.OrdinalIgnoreCase))
				{
					C4eUfDfa9P5("GetInvisibleLineStyleId: Dung fallback <Thin Lines> vi khong tim thay kieu duong an");
					GraphicsStyle graphicsStyle5 = item4.GetGraphicsStyle(GraphicsStyleType.Projection);
					if (graphicsStyle5 != null)
					{
						return graphicsStyle5.Id;
					}
				}
			}
			List<string> list = new List<string>();
			foreach (Category item5 in subCategories)
			{
				list.Add(item5.Name);
			}
			C4eUfDfa9P5("GetInvisibleLineStyleId: Khong tim thay invisible line. Tat ca subcategories: " + string.Join(", ", list));
		}
		return ElementId.InvalidElementId;
	}

	private GraphicsStyle nA2UfrX7ms6(string string_3)
	{
		Category category = q2NUING5odW.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
		if (category != null)
		{
			foreach (Category subCategory in category.SubCategories)
			{
				if (subCategory.Name.Equals(string_3, StringComparison.OrdinalIgnoreCase))
				{
					return subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
				}
			}
		}
		return null;
	}

	private Reference iIHUfXlRd0V(Element element_0, bool bool_20, out Face face_0)
	{
		C4eUfDfa9P5($"GetBeamFaceRef goi cho Element {element_0.Id}, wantTopFace: {bool_20}");
		face_0 = null;
		Options options = new Options
		{
			View = (View)K3HUIcfVotc,
			ComputeReferences = true
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement != null)
		{
			Reference reference = TGLUf0XZtrP(geometryElement, bool_20, out face_0);
			C4eUfDfa9P5($"GetBeamFaceRef ket qua cho Element {element_0.Id}: {((reference != null) ? "TIM THAY" : "NULL")}");
			return reference;
		}
		C4eUfDfa9P5($"GetBeamFaceRef: geom bi NULL cho Element {element_0.Id}");
		return null;
	}

	private Reference TGLUf0XZtrP(GeometryElement geometryElement_0, bool bool_20, out Face face_0)
	{
		face_0 = null;
		Reference reference = null;
		double num = ((!bool_20) ? double.MaxValue : double.MinValue);
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					if (!(item is Line { Reference: not null } line))
					{
						if (!(item is Curve { Reference: not null } curve))
						{
							continue;
						}
						double num2 = (curve.Evaluate(0.5, normalized: true) - NNkUyPb8ZM5).DotProduct(muTUyJZVfEv);
						if (!bool_20 || !(num2 > num))
						{
							if (!bool_20 && num2 < num)
							{
								num = num2;
								reference = curve.Reference;
							}
						}
						else
						{
							num = num2;
							reference = curve.Reference;
						}
					}
					else
					{
						if (!(Math.Abs(line.Direction.DotProduct(muTUyJZVfEv)) < 0.1))
						{
							continue;
						}
						double num3 = (line.Evaluate(0.5, normalized: true) - NNkUyPb8ZM5).DotProduct(muTUyJZVfEv);
						if (!bool_20 || num3 <= num)
						{
							if (!bool_20 && num3 < num)
							{
								num = num3;
								reference = line.Reference;
							}
						}
						else
						{
							num = num3;
							reference = line.Reference;
						}
					}
					continue;
				}
				C4eUfDfa9P5($"GetBeamFaceRefRecursive: Gap GeometryInstance {geometryInstance.Id}");
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (instanceGeometry != null)
				{
					Reference reference2 = TGLUf0XZtrP(instanceGeometry, bool_20, out face_0);
					if (reference2 != null)
					{
						return reference2;
					}
				}
				continue;
			}
			C4eUfDfa9P5($"GetBeamFaceRefRecursive: Gap Solid voi the tich {solid.Volume}");
			foreach (Face face in solid.Faces)
			{
				if (face.Reference != null)
				{
					XYZ xYZ = face.ComputeNormal(new UV(0.5, 0.5));
					C4eUfDfa9P5($"GetBeamFaceRefRecursive: Face normal: {xYZ}");
					if (bool_20 && !(xYZ.Z <= 0.95))
					{
						face_0 = face;
						return face.Reference;
					}
					if (!bool_20 && !(xYZ.Z >= -0.95))
					{
						face_0 = face;
						return face.Reference;
					}
				}
			}
		}
		if (reference == null)
		{
			return null;
		}
		C4eUfDfa9P5($"GetBeamFaceRefRecursive: Tim thay Cut-Edge / Geometry Curve Reference thay the tai V={num * 304.8:0.0}mm");
		return reference;
	}

	private Reference haVUf2SBKEE(Element element_0, bool bool_20, ref double double_19)
	{
		C4eUfDfa9P5($"GetBeamEndFaceRef goi cho Element {element_0.Id}, wantRightEnd: {bool_20}, expectedU: {double_19 * 304.8:0.0}mm");
		Options options = new Options
		{
			ComputeReferences = true
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (!(geometryElement == null))
		{
			Face face_ = null;
			double double_20 = ((!bool_20) ? 2.0 : (-2.0));
			mNIUfyhITLc(geometryElement, bool_20, ref face_, ref double_20);
			C4eUfDfa9P5($"GetBeamEndFaceRef: bestFace={((!(face_ != null)) ? "NULL" : "TIM THAY")}, bestDot={double_20:0.0000}");
			if (!(face_ != null) || ((!bool_20 || !(double_20 > 0.9999)) && (bool_20 || !(double_20 < -0.9999))))
			{
				C4eUfDfa9P5("GetBeamEndFaceRef: Bat dau Fallback quet phan tu lan can...");
				try
				{
					foreach (Element item in (from e in new FilteredElementCollector(q2NUING5odW, ((Element)K3HUIcfVotc).Id).WhereElementIsNotElementType()
						where e.Id != element_0.Id
						select e).ToList())
					{
						Category category = item.Category;
						if (category == null)
						{
							continue;
						}
						int num = category.Id.bqynAg4Pog4();
						if (num != -2001320 && num != -2001330 && num != -2000011)
						{
							continue;
						}
						GeometryElement geometryElement2 = item.get_Geometry(new Options
						{
							ComputeReferences = true
						});
						if (!(geometryElement2 == null))
						{
							double double_21 = 0.0;
							Reference reference = Fa3Uff4ny3o(geometryElement2, bool_20, double_19, out double_21);
							if (reference != null)
							{
								C4eUfDfa9P5($"GetBeamEndFaceRef Fallback: Tim thay mat thay the tu Element {item.Id} tai U={double_21 * 304.8:0.0}mm");
								double_19 = double_21;
								return reference;
							}
						}
					}
				}
				catch (Exception ex)
				{
					C4eUfDfa9P5("GetBeamEndFaceRef Fallback: Loi trong qua trinh quet lan can: " + ex.Message);
				}
				C4eUfDfa9P5("GetBeamEndFaceRef: Tra ve NULL (Do mat bi xien hoac khong tim thay mat vuong goc)");
				return null;
			}
			C4eUfDfa9P5("GetBeamEndFaceRef: Tra ve reference hop le (Vuong goc tuyet doi)");
			double_19 = z4EUfIZ0Won(face_);
			return face_.Reference;
		}
		C4eUfDfa9P5("GetBeamEndFaceRef: geom bi NULL");
		return null;
	}

	private Reference Fa3Uff4ny3o(GeometryElement geometryElement_0, bool bool_20, double double_19, out double double_20)
	{
		double_20 = 0.0;
		foreach (GeometryObject item in geometryElement_0)
		{
			if (item is Solid { Volume: not (<=0.0) } solid)
			{
				foreach (Face face in solid.Faces)
				{
					if (face.Reference == null)
					{
						continue;
					}
					double num = face.ComputeNormal(new UV(0.5, 0.5)).DotProduct(rD8UyDOMwA9);
					if (!bool_20 || num <= 0.9999)
					{
						if (!bool_20 && num < -0.9999)
						{
							double num2 = z4EUfIZ0Won(face);
							if (!(Math.Abs(num2 - double_19) >= 150.0 * FoXUybJJpIM))
							{
								double_20 = num2;
								return face.Reference;
							}
						}
					}
					else
					{
						double num3 = z4EUfIZ0Won(face);
						if (Math.Abs(num3 - double_19) < 150.0 * FoXUybJJpIM)
						{
							double_20 = num3;
							return face.Reference;
						}
					}
				}
			}
			else
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (instanceGeometry != null)
				{
					Reference reference = Fa3Uff4ny3o(instanceGeometry, bool_20, double_19, out double_20);
					if (reference != null)
					{
						return reference;
					}
				}
			}
		}
		return null;
	}

	private double z4EUfIZ0Won(Face face_0)
	{
		Mesh mesh = face_0.Triangulate();
		if (mesh == null || mesh.Vertices.Count == 0)
		{
			return 0.0;
		}
		double num = 0.0;
		foreach (XYZ vertex in mesh.Vertices)
		{
			num += (vertex - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
		}
		return num / (double)mesh.Vertices.Count;
	}

	private void mNIUfyhITLc(GeometryElement geometryElement_0, bool bool_20, ref Face face_0, ref double double_19)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (item is Solid { Volume: not (<=0.0) } solid)
			{
				C4eUfDfa9P5($"FindBestEndFace: Gap Solid the tich {solid.Volume}");
				foreach (Face face in solid.Faces)
				{
					if (face.Reference != null)
					{
						XYZ xYZ = face.ComputeNormal(new UV(0.5, 0.5));
						double num = xYZ.DotProduct(rD8UyDOMwA9);
						C4eUfDfa9P5($"  Face normal: {xYZ}, dot: {num:0.000}");
						if (bool_20)
						{
							if (num > double_19)
							{
								double_19 = num;
								face_0 = face;
							}
						}
						else if (num < double_19)
						{
							double_19 = num;
							face_0 = face;
						}
					}
					else
					{
						C4eUfDfa9P5("  Face bi bo qua vi Reference = null");
					}
				}
			}
			else if (item is GeometryInstance geometryInstance)
			{
				C4eUfDfa9P5($"FindBestEndFace: Gap GeometryInstance {geometryInstance.Id}");
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (instanceGeometry != null)
				{
					mNIUfyhITLc(instanceGeometry, bool_20, ref face_0, ref double_19);
				}
			}
		}
	}

	private Reference YahUfSy0vg2(Element element_0, bool bool_20)
	{
		Options options = new Options
		{
			View = (View)K3HUIcfVotc,
			ComputeReferences = true
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (!(geometryElement != null))
		{
			return null;
		}
		return fAOUfWJuPt5(geometryElement, bool_20);
	}

	private Reference fAOUfWJuPt5(GeometryElement geometryElement_0, bool bool_20)
	{
		Reference reference = null;
		double num = ((!bool_20) ? double.MaxValue : double.MinValue);
		foreach (GeometryObject item in geometryElement_0)
		{
			if (item is Solid { Volume: not (<=0.0) } solid)
			{
				foreach (Face face in solid.Faces)
				{
					if (face.Reference != null)
					{
						double num2 = face.ComputeNormal(new UV(0.5, 0.5)).DotProduct(rD8UyDOMwA9);
						if (bool_20 && !(num2 <= 0.9999))
						{
							return face.Reference;
						}
						if (!bool_20 && !(num2 >= -0.9999))
						{
							return face.Reference;
						}
					}
				}
				continue;
			}
			if (!(item is GeometryInstance geometryInstance))
			{
				if (item is Line { Reference: not null } line)
				{
					if (!(Math.Abs(line.Direction.DotProduct(muTUyJZVfEv)) > 0.9))
					{
						continue;
					}
					double num3 = (line.Evaluate(0.5, normalized: true) - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
					if (!bool_20 || num3 <= num)
					{
						if (!bool_20 && num3 < num)
						{
							num = num3;
							reference = line.Reference;
						}
					}
					else
					{
						num = num3;
						reference = line.Reference;
					}
				}
				else
				{
					if (!(item is Curve { Reference: not null } curve))
					{
						continue;
					}
					double num4 = (curve.Evaluate(0.5, normalized: true) - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
					if (!bool_20 || num4 <= num)
					{
						if (!bool_20 && num4 < num)
						{
							num = num4;
							reference = curve.Reference;
						}
					}
					else
					{
						num = num4;
						reference = curve.Reference;
					}
				}
				continue;
			}
			GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
			if (instanceGeometry != null)
			{
				Reference reference2 = fAOUfWJuPt5(instanceGeometry, bool_20);
				if (reference2 != null)
				{
					return reference2;
				}
			}
		}
		if (reference != null)
		{
			C4eUfDfa9P5($"GetColumnFaceRefRecursive: Tim thay Cut-Edge / Geometry Curve Reference thay the tai U={num * 304.8:0.0}mm");
			return reference;
		}
		return null;
	}

	private Reference DYFUf84vJSE(GeometryElement geometryElement_0, XYZ xyz_4, out Face face_0)
	{
		face_0 = null;
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (instanceGeometry != null)
				{
					Reference reference = DYFUf84vJSE(instanceGeometry, xyz_4, out face_0);
					if (reference != null)
					{
						return reference;
					}
				}
				continue;
			}
			foreach (Face face in solid.Faces)
			{
				if (face.Reference != null && !(face.ComputeNormal(new UV(0.5, 0.5)).DotProduct(xyz_4) <= 0.95))
				{
					face_0 = face;
					return face.Reference;
				}
			}
		}
		return null;
	}

	private List<IV2PigPUTYwhi4xauHEO> yPbUf5nbHUB(List<hKIBDqPH34ZN1CVb8ZdP> list_4, double double_19, double double_20, double double_21, double double_22)
	{
		List<IV2PigPUTYwhi4xauHEO> list = new List<IV2PigPUTYwhi4xauHEO>();
		try
		{
			double num = double.MaxValue;
			double num2 = double.MinValue;
			if (list_4 != null)
			{
				foreach (hKIBDqPH34ZN1CVb8ZdP item in list_4)
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item.Element).get_BoundingBox((View)null);
					if (boundingBoxXYZ == null)
					{
						continue;
					}
					XYZ[] array = new XYZ[8]
					{
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
						new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z)
					};
					for (int i = 0; i < array.Length; i++)
					{
						double num3 = (array[i] - NNkUyPb8ZM5).DotProduct(xjnUyR2ItBw);
						if (!(num3 >= num))
						{
							num = num3;
						}
						if (!(num3 <= num2))
						{
							num2 = num3;
						}
					}
				}
			}
			if (num > num2)
			{
				num = -500.0 * FoXUybJJpIM;
				num2 = 500.0 * FoXUybJJpIM;
			}
			else
			{
				num -= 150.0 * FoXUybJJpIM;
				num2 += 150.0 * FoXUybJJpIM;
			}
			List<Element> list2 = new FilteredElementCollector(q2NUING5odW, ((Element)K3HUIcfVotc).Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToList();
			double num4 = Math.Max(1.0, double_20 - double_19);
			foreach (Element item2 in list2)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = item2.get_BoundingBox((View)null) ?? item2.get_BoundingBox((View)K3HUIcfVotc);
				if (boundingBoxXYZ2 == null)
				{
					continue;
				}
				Transform transform = boundingBoxXYZ2.Transform ?? Transform.Identity;
				double num5 = double.MaxValue;
				double num6 = double.MinValue;
				double num7 = double.MaxValue;
				double num8 = double.MinValue;
				XYZ[] array = new XYZ[8]
				{
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Min.Z),
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Max.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Max.Z),
					new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Max.Z),
					new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Max.Y, boundingBoxXYZ2.Max.Z)
				};
				foreach (XYZ point in array)
				{
					XYZ xYZ = transform.OfPoint(point);
					double num9 = (xYZ - NNkUyPb8ZM5).DotProduct(xjnUyR2ItBw);
					if (!(num9 >= num5))
					{
						num5 = num9;
					}
					if (!(num9 <= num6))
					{
						num6 = num9;
					}
					if (!(xYZ.Z >= num7))
					{
						num7 = xYZ.Z;
					}
					if (!(xYZ.Z <= num8))
					{
						num8 = xYZ.Z;
					}
				}
				if (num5 > num2 || num6 < num || num8 - num7 <= 200.0 * FoXUybJJpIM)
				{
					continue;
				}
				double num10 = num7 - NNkUyPb8ZM5.Z;
				if (!(num8 - NNkUyPb8ZM5.Z < double_21 - 100.0 * FoXUybJJpIM) && !(num10 > double_22 + 100.0 * FoXUybJJpIM))
				{
					doLU2YZrHjG(item2, num, num2, out var double_23, out var double_24);
					if (!(double_23 >= double_24) && !(double_24 < double_19 - 150.0 * FoXUybJJpIM) && !(double_23 > double_20 + 150.0 * FoXUybJJpIM) && !(Math.Min(double_24, double_20) - Math.Max(double_23, double_19) > 0.8 * num4))
					{
						list.Add(new IV2PigPUTYwhi4xauHEO
						{
							Element = item2,
							MinU = double_23,
							MaxU = double_24
						});
					}
				}
			}
		}
		catch (Exception)
		{
		}
		List<IV2PigPUTYwhi4xauHEO> list3 = new List<IV2PigPUTYwhi4xauHEO>();
		foreach (IV2PigPUTYwhi4xauHEO jCPPCgv8Gbf in list.OrderBy((IV2PigPUTYwhi4xauHEO x) => x.MinU))
		{
			IV2PigPUTYwhi4xauHEO iV2PigPUTYwhi4xauHEO = list3.FirstOrDefault((IV2PigPUTYwhi4xauHEO m) => !(jCPPCgv8Gbf.MinU > m.MaxU + 50.0 * FoXUybJJpIM) && jCPPCgv8Gbf.MaxU >= m.MinU - 50.0 * FoXUybJJpIM);
			if (iV2PigPUTYwhi4xauHEO != null)
			{
				iV2PigPUTYwhi4xauHEO.MinU = Math.Min(iV2PigPUTYwhi4xauHEO.MinU, jCPPCgv8Gbf.MinU);
				iV2PigPUTYwhi4xauHEO.MaxU = Math.Max(iV2PigPUTYwhi4xauHEO.MaxU, jCPPCgv8Gbf.MaxU);
			}
			else
			{
				list3.Add(jCPPCgv8Gbf);
			}
		}
		return list3;
	}

	private bool UhdUfuqyRxl(Rebar rebar_0, out double double_19, out double double_20)
	{
		double_19 = 0.0;
		double_20 = 0.0;
		if (rebar_0 != null)
		{
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)null);
				double num;
				int quantity;
				object obj;
				if (boundingBoxXYZ != null)
				{
					double val = (boundingBoxXYZ.Min - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
					double val2 = (boundingBoxXYZ.Max - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
					double_19 = Math.Min(val, val2);
					double_20 = Math.Max(val, val2);
					num = double_20 - double_19;
					double num2 = (((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble() ?? 0.0) / FoXUybJJpIM;
					quantity = rebar_0.Quantity;
					if (!(num2 <= 14.0) || quantity < 2)
					{
						return false;
					}
					Parameter parameter = rebar_0.LookupParameter("@HT_RebarTag");
					if (parameter != null)
					{
						obj = parameter.AsString();
						if (obj != null)
						{
							goto IL_0180;
						}
					}
					else
					{
						obj = null;
					}
					obj = string.Empty;
					goto IL_0180;
				}
				return false;
				IL_0180:
				string text = ((string)obj).Replace("_", string.Empty).Replace(" ", string.Empty);
				if (text.IndexOf("DaiTreo", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Hanger", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("DaiGiaCuong", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("DaiPhu", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
				double num3 = 0.0;
				try
				{
					num3 = rebar_0.MaxSpacing / FoXUybJJpIM;
				}
				catch
				{
				}
				if (rebar_0.LayoutRule == RebarLayoutRule.NumberWithSpacing && quantity <= 16 && ((!(num3 <= 0.0) && !(num3 > 100.0)) || num <= 900.0 * FoXUybJJpIM))
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}
		return false;
	}

	private void UZcUf12lQs6(List<j8uvwxPHrwnUf8Z9uMho> list_4, List<IV2PigPUTYwhi4xauHEO> list_5, List<Rebar> list_6, double double_19, double double_20)
	{
		if (list_4 == null)
		{
			return;
		}
		foreach (j8uvwxPHrwnUf8Z9uMho item in list_4)
		{
			if (!item.HasUpperSupport && item.Segments.Count > 0)
			{
				item.HasUpperSupport = true;
				item.UpperMinU = item.MinU;
				item.UpperMaxU = item.MaxU;
			}
		}
		if (list_6 != null && list_6.Count > 0 && list_4.Count > 2)
		{
			List<(double, double)> list = new List<(double, double)>();
			foreach (Rebar item2 in list_6)
			{
				if (UhdUfuqyRxl(item2, out var double_21, out var double_22))
				{
					list.Add((double_21, double_22));
				}
			}
			if (list.Count > 0)
			{
				for (int num = list_4.Count - 2; num >= 1; num--)
				{
					if (list_4.Count <= 2)
					{
						break;
					}
					j8uvwxPHrwnUf8Z9uMho qbbPC4bSoCT = list_4[num];
					if (qbbPC4bSoCT.MinU > double_19 + 350.0 * FoXUybJJpIM && !(qbbPC4bSoCT.MaxU >= double_20 - 350.0 * FoXUybJJpIM) && (ExplicitCanvasSupports == null || !ExplicitCanvasSupports.Any((gODuQVPHmrghXNaCyOOm s) => s?.Point3D != null && Math.Abs((s.Point3D - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9) - qbbPC4bSoCT.CenterU) <= 350.0 * FoXUybJJpIM)) && list.Any(((double MinU, double MaxU) hz) => !(hz.MinU > qbbPC4bSoCT.MaxU + 120.0 * FoXUybJJpIM) && hz.MaxU >= qbbPC4bSoCT.MinU - 120.0 * FoXUybJJpIM))
					{
						list_4.RemoveAt(num);
					}
				}
			}
		}
		if (list_5 == null || list_5.Count == 0)
		{
			return;
		}
		foreach (IV2PigPUTYwhi4xauHEO slab in list_5)
		{
			double paRPCFP5eH6 = (slab.MinU + slab.MaxU) * 0.5;
			j8uvwxPHrwnUf8Z9uMho j8uvwxPHrwnUf8Z9uMho2 = (from g in list_4
				where (!(slab.MinU > g.MaxU + 200.0 * FoXUybJJpIM) && !(slab.MaxU < g.MinU - 200.0 * FoXUybJJpIM)) || Math.Abs(g.CenterU - paRPCFP5eH6) <= 450.0 * FoXUybJJpIM
				orderby Math.Abs(g.CenterU - paRPCFP5eH6)
				select g).FirstOrDefault();
			if (j8uvwxPHrwnUf8Z9uMho2 == null)
			{
				j8uvwxPHrwnUf8Z9uMho j8uvwxPHrwnUf8Z9uMho3 = new j8uvwxPHrwnUf8Z9uMho
				{
					CenterU = paRPCFP5eH6,
					MinU = slab.MinU,
					MaxU = slab.MaxU,
					HasUpperSupport = false,
					UpperMinU = slab.MinU,
					UpperMaxU = slab.MaxU,
					HasFoundation = true,
					FoundMinU = slab.MinU,
					FoundMaxU = slab.MaxU,
					FoundationElement = slab.Element
				};
				j8uvwxPHrwnUf8Z9uMho3.Segments.Add(new KQkKcjPHv6ll4SvNTfZ9
				{
					Element = slab.Element,
					CenterU = paRPCFP5eH6,
					MinU = slab.MinU,
					MaxU = slab.MaxU,
					MinV = f4iUyvXcgEV,
					MaxV = yiWUyBtXyt2
				});
				list_4.Add(j8uvwxPHrwnUf8Z9uMho3);
			}
			else if (j8uvwxPHrwnUf8Z9uMho2.HasFoundation)
			{
				j8uvwxPHrwnUf8Z9uMho2.FoundMinU = Math.Min(j8uvwxPHrwnUf8Z9uMho2.FoundMinU, slab.MinU);
				j8uvwxPHrwnUf8Z9uMho2.FoundMaxU = Math.Max(j8uvwxPHrwnUf8Z9uMho2.FoundMaxU, slab.MaxU);
			}
			else
			{
				j8uvwxPHrwnUf8Z9uMho2.HasFoundation = true;
				j8uvwxPHrwnUf8Z9uMho2.FoundMinU = slab.MinU;
				j8uvwxPHrwnUf8Z9uMho2.FoundMaxU = slab.MaxU;
				j8uvwxPHrwnUf8Z9uMho2.FoundationElement = slab.Element;
			}
		}
		list_4.Sort((j8uvwxPHrwnUf8Z9uMho a, j8uvwxPHrwnUf8Z9uMho b) => a.CenterU.CompareTo(b.CenterU));
		if (list_5.Count >= 2 && list_4.Count > 2)
		{
			List<Grid> list2 = new FilteredElementCollector(q2NUING5odW, ((Element)K3HUIcfVotc).Id).OfClass(typeof(Grid)).Cast<Grid>().ToList();
			if (list2.Count == 0)
			{
				list2 = new FilteredElementCollector(q2NUING5odW).OfClass(typeof(Grid)).Cast<Grid>().ToList();
			}
			List<double> list3 = new List<double>();
			foreach (Grid item3 in list2)
			{
				if (item3.Curve is Line line)
				{
					XYZ endPoint = line.GetEndPoint(0);
					list3.Add((endPoint - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9));
				}
			}
			if (list3.Count > 0)
			{
				for (int num2 = list_4.Count - 2; num2 >= 1; num2--)
				{
					if (list_4.Count <= 2)
					{
						break;
					}
					j8uvwxPHrwnUf8Z9uMho qX9PCp5rvCo = list_4[num2];
					if (!qX9PCp5rvCo.HasFoundation && qX9PCp5rvCo.MinU > double_19 + 350.0 * FoXUybJJpIM && !(qX9PCp5rvCo.MaxU >= double_20 - 350.0 * FoXUybJJpIM) && list3.Min((double gu) => Math.Abs(gu - qX9PCp5rvCo.CenterU)) > 350.0 * FoXUybJJpIM)
					{
						list_4.RemoveAt(num2);
					}
				}
			}
		}
		for (int num3 = 0; num3 < list_4.Count - 1; num3++)
		{
			j8uvwxPHrwnUf8Z9uMho j8uvwxPHrwnUf8Z9uMho4 = list_4[num3];
			j8uvwxPHrwnUf8Z9uMho j8uvwxPHrwnUf8Z9uMho5 = list_4[num3 + 1];
			if (j8uvwxPHrwnUf8Z9uMho4.HasFoundation)
			{
				Math.Min(j8uvwxPHrwnUf8Z9uMho4.MinU, j8uvwxPHrwnUf8Z9uMho4.FoundMinU);
			}
			else
			{
				_ = j8uvwxPHrwnUf8Z9uMho4.MinU;
			}
			double num4 = ((!j8uvwxPHrwnUf8Z9uMho4.HasFoundation) ? j8uvwxPHrwnUf8Z9uMho4.MaxU : Math.Max(j8uvwxPHrwnUf8Z9uMho4.MaxU, j8uvwxPHrwnUf8Z9uMho4.FoundMaxU));
			double num5 = ((!j8uvwxPHrwnUf8Z9uMho5.HasFoundation) ? j8uvwxPHrwnUf8Z9uMho5.MinU : Math.Min(j8uvwxPHrwnUf8Z9uMho5.MinU, j8uvwxPHrwnUf8Z9uMho5.FoundMinU));
			if (j8uvwxPHrwnUf8Z9uMho5.HasFoundation)
			{
				Math.Max(j8uvwxPHrwnUf8Z9uMho5.MaxU, j8uvwxPHrwnUf8Z9uMho5.FoundMaxU);
			}
			else
			{
				_ = j8uvwxPHrwnUf8Z9uMho5.MaxU;
			}
			if (num5 > num4 + 150.0 * FoXUybJJpIM)
			{
				continue;
			}
			if (!j8uvwxPHrwnUf8Z9uMho5.HasUpperSupport)
			{
				if (!j8uvwxPHrwnUf8Z9uMho4.HasUpperSupport)
				{
					j8uvwxPHrwnUf8Z9uMho4.MinU = Math.Min(j8uvwxPHrwnUf8Z9uMho4.MinU, j8uvwxPHrwnUf8Z9uMho5.MinU);
					j8uvwxPHrwnUf8Z9uMho4.MaxU = Math.Max(j8uvwxPHrwnUf8Z9uMho4.MaxU, j8uvwxPHrwnUf8Z9uMho5.MaxU);
				}
			}
			else if (j8uvwxPHrwnUf8Z9uMho4.HasUpperSupport)
			{
				j8uvwxPHrwnUf8Z9uMho4.UpperMinU = Math.Min(j8uvwxPHrwnUf8Z9uMho4.UpperMinU, j8uvwxPHrwnUf8Z9uMho5.UpperMinU);
				j8uvwxPHrwnUf8Z9uMho4.UpperMaxU = Math.Max(j8uvwxPHrwnUf8Z9uMho4.UpperMaxU, j8uvwxPHrwnUf8Z9uMho5.UpperMaxU);
				j8uvwxPHrwnUf8Z9uMho4.MinU = Math.Min(j8uvwxPHrwnUf8Z9uMho4.MinU, j8uvwxPHrwnUf8Z9uMho5.MinU);
				j8uvwxPHrwnUf8Z9uMho4.MaxU = Math.Max(j8uvwxPHrwnUf8Z9uMho4.MaxU, j8uvwxPHrwnUf8Z9uMho5.MaxU);
			}
			else
			{
				j8uvwxPHrwnUf8Z9uMho4.HasUpperSupport = true;
				j8uvwxPHrwnUf8Z9uMho4.UpperMinU = j8uvwxPHrwnUf8Z9uMho5.UpperMinU;
				j8uvwxPHrwnUf8Z9uMho4.UpperMaxU = j8uvwxPHrwnUf8Z9uMho5.UpperMaxU;
				j8uvwxPHrwnUf8Z9uMho4.MinU = j8uvwxPHrwnUf8Z9uMho5.MinU;
				j8uvwxPHrwnUf8Z9uMho4.MaxU = j8uvwxPHrwnUf8Z9uMho5.MaxU;
			}
			if (j8uvwxPHrwnUf8Z9uMho5.HasFoundation)
			{
				if (j8uvwxPHrwnUf8Z9uMho4.HasFoundation)
				{
					j8uvwxPHrwnUf8Z9uMho4.FoundMinU = Math.Min(j8uvwxPHrwnUf8Z9uMho4.FoundMinU, j8uvwxPHrwnUf8Z9uMho5.FoundMinU);
					j8uvwxPHrwnUf8Z9uMho4.FoundMaxU = Math.Max(j8uvwxPHrwnUf8Z9uMho4.FoundMaxU, j8uvwxPHrwnUf8Z9uMho5.FoundMaxU);
				}
				else
				{
					j8uvwxPHrwnUf8Z9uMho4.HasFoundation = true;
					j8uvwxPHrwnUf8Z9uMho4.FoundMinU = j8uvwxPHrwnUf8Z9uMho5.FoundMinU;
					j8uvwxPHrwnUf8Z9uMho4.FoundMaxU = j8uvwxPHrwnUf8Z9uMho5.FoundMaxU;
					j8uvwxPHrwnUf8Z9uMho4.FoundationElement = j8uvwxPHrwnUf8Z9uMho5.FoundationElement;
				}
			}
			j8uvwxPHrwnUf8Z9uMho4.CenterU = (j8uvwxPHrwnUf8Z9uMho4.MinU + j8uvwxPHrwnUf8Z9uMho4.MaxU) * 0.5;
			j8uvwxPHrwnUf8Z9uMho4.Segments.AddRange(j8uvwxPHrwnUf8Z9uMho5.Segments);
			list_4.RemoveAt(num3 + 1);
			num3--;
		}
	}

	private void OU9Uf7IU7Yk(double double_19, double double_20)
	{
		try
		{
			if (K3HUIcfVotc == null || !((View)K3HUIcfVotc).CropBoxActive)
			{
				return;
			}
			BoundingBoxXYZ cropBox = ((View)K3HUIcfVotc).CropBox;
			if (cropBox != null)
			{
				Transform inverse = (cropBox.Transform ?? Transform.Identity).Inverse;
				double num = jMZU24Njw2G(6.0);
				XYZ point = wWlU2ohi0Jk(0.0, double_19 + num);
				XYZ point2 = wWlU2ohi0Jk(0.0, double_20 - num);
				XYZ xYZ = inverse.OfPoint(point);
				XYZ xYZ2 = inverse.OfPoint(point2);
				double val = Math.Min(xYZ.Y, xYZ2.Y);
				double val2 = Math.Max(xYZ.Y, xYZ2.Y);
				double num2 = Math.Min(cropBox.Min.Y, val);
				double num3 = Math.Max(cropBox.Max.Y, val2);
				if (!(num2 >= cropBox.Min.Y - 0.0001) || num3 > cropBox.Max.Y + 0.0001)
				{
					cropBox.Min = new XYZ(cropBox.Min.X, num2, cropBox.Min.Z);
					cropBox.Max = new XYZ(cropBox.Max.X, num3, cropBox.Max.Z);
					((View)K3HUIcfVotc).CropBox = cropBox;
				}
			}
		}
		catch
		{
		}
	}

	private List<IV2PigPUTYwhi4xauHEO> WHBUfO8i4dJ(double double_19, double double_20, double double_21, double double_22)
	{
		List<IV2PigPUTYwhi4xauHEO> list = new List<IV2PigPUTYwhi4xauHEO>();
		try
		{
			foreach (Element item in new FilteredElementCollector(q2NUING5odW, ((Element)K3HUIcfVotc).Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToList())
			{
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
				if (boundingBoxXYZ == null || boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z <= 200.0 * FoXUybJJpIM)
				{
					continue;
				}
				double val = boundingBoxXYZ.Min.Z - NNkUyPb8ZM5.Z;
				double val2 = boundingBoxXYZ.Max.Z - NNkUyPb8ZM5.Z;
				if (!(Math.Max(0.0, Math.Min(val2, double_22) - Math.Max(val, double_21)) <= 10.0 * FoXUybJJpIM))
				{
					double val3 = (boundingBoxXYZ.Min - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
					double val4 = (boundingBoxXYZ.Max - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
					double num = Math.Min(val3, val4);
					double num2 = Math.Max(val3, val4);
					if (!(num2 < double_19 - 100.0 * FoXUybJJpIM) && !(num > double_20 + 100.0 * FoXUybJJpIM))
					{
						list.Add(new IV2PigPUTYwhi4xauHEO
						{
							Element = item,
							MinU = num,
							MaxU = num2
						});
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return list;
	}

	private Reference p1LUfqUVtNc(tjRv4qPURe41aomTA2Ub tjRv4qPURe41aomTA2Ub_0, double double_19, bool bool_20)
	{
		if (tjRv4qPURe41aomTA2Ub_0.DirectRef != null)
		{
			return tjRv4qPURe41aomTA2Ub_0.DirectRef;
		}
		if (!string.IsNullOrEmpty(tjRv4qPURe41aomTA2Ub_0.RefStr))
		{
			try
			{
				return Reference.ParseFromStableRepresentation(q2NUING5odW, tjRv4qPURe41aomTA2Ub_0.RefStr);
			}
			catch
			{
			}
		}
		double double_20 = ((!bool_20) ? tjRv4qPURe41aomTA2Ub_0.U : tjRv4qPURe41aomTA2Ub_0.V);
		if (!bool_20)
		{
			return G07Uf4aOevJ(double_20, double_19);
		}
		return uenUfoJ2Iwy(double_20, double_19);
	}

	private void t8NUfgmYW4e(List<tjRv4qPURe41aomTA2Ub> list_4, double double_19, bool bool_20)
	{
		if (list_4 == null || list_4.Count < 2)
		{
			return;
		}
		C4eUfDfa9P5($"CreateDimensionSafe: Bat dau voi {list_4.Count} diem, lineCoord={double_19 * 304.8:0.0}mm, isVertical={bool_20}");
		Func<tjRv4qPURe41aomTA2Ub, double> ITVPina3SLv = (tjRv4qPURe41aomTA2Ub p) => bool_20 ? p.V : p.U;
		List<tjRv4qPURe41aomTA2Ub> list = (from p in list_4.OrderBy(ITVPina3SLv)
			group p by Math.Round(ITVPina3SLv(p) * 1000.0) / 1000.0 into g
			select g.First()).ToList();
		if (list.Count < 2)
		{
			return;
		}
		DimensionType dimensionType_ = eS0Ufk8lIrA();
		C4eUfDfa9P5($"CreateDimensionSafe: Bat dau tao chuoi Dim lien tuc cho {list.Count} diem...");
		foreach (tjRv4qPURe41aomTA2Ub item in list)
		{
			if (item.DirectRef == null && !string.IsNullOrEmpty(item.RefStr))
			{
				try
				{
					item.DirectRef = Reference.ParseFromStableRepresentation(q2NUING5odW, item.RefStr);
				}
				catch
				{
				}
			}
		}
		if (!list.All((tjRv4qPURe41aomTA2Ub p) => p.DirectRef != null))
		{
			foreach (tjRv4qPURe41aomTA2Ub item2 in list)
			{
				double double_20 = ((!bool_20) ? item2.U : item2.V);
				item2.DirectRef = ((!bool_20) ? G07Uf4aOevJ(double_20, double_19) : uenUfoJ2Iwy(double_20, double_19));
			}
		}
		foreach (tjRv4qPURe41aomTA2Ub item3 in list)
		{
			if (item3.DirectRef == null && !string.IsNullOrEmpty(item3.RefStr))
			{
				try
				{
					item3.DirectRef = Reference.ParseFromStableRepresentation(q2NUING5odW, item3.RefStr);
				}
				catch
				{
				}
			}
			if (item3.DirectRef == null)
			{
				double double_21 = ((!bool_20) ? item3.U : item3.V);
				item3.DirectRef = ((!bool_20) ? G07Uf4aOevJ(double_21, double_19) : uenUfoJ2Iwy(double_21, double_19));
			}
		}
		t0kUfawywIM(list, double_19, bool_20, dimensionType_);
	}

	private void t0kUfawywIM(List<tjRv4qPURe41aomTA2Ub> list_4, double double_19, bool bool_20, DimensionType dimensionType_0)
	{
		if (list_4.Count < 2)
		{
			return;
		}
		ReferenceArray referenceArray = new ReferenceArray();
		foreach (tjRv4qPURe41aomTA2Ub item in list_4)
		{
			if (item.DirectRef == null)
			{
				referenceArray.Append(Reference.ParseFromStableRepresentation(q2NUING5odW, item.RefStr));
			}
			else
			{
				referenceArray.Append(item.DirectRef);
			}
		}
		double num = ((!bool_20) ? list_4.First().U : list_4.First().V);
		double num2 = ((!bool_20) ? list_4.Last().U : list_4.Last().V);
		XYZ endpoint = ((!bool_20) ? wWlU2ohi0Jk(num, double_19) : wWlU2ohi0Jk(double_19, num));
		XYZ endpoint2 = ((!bool_20) ? wWlU2ohi0Jk(num2, double_19) : wWlU2ohi0Jk(double_19, num2));
		Line line = Line.CreateBound(endpoint, endpoint2);
		try
		{
			C4eUfDfa9P5($"CreateSubDimensionChain: Thu tao NewDimension cho {list_4.Count} diem (tu {num * 304.8:0.0} den {num2 * 304.8:0.0}mm)...");
			Dimension dimension = q2NUING5odW.Create.NewDimension((View)K3HUIcfVotc, line, referenceArray);
			if (dimension == null)
			{
				return;
			}
			if (dimensionType_0 != null)
			{
				dimension.DimensionType = dimensionType_0;
			}
			q2NUING5odW.Regenerate();
			if (list_4.Count > 2 && (dimension.Segments == null || dimension.Segments.Size < list_4.Count - 1))
			{
				C4eUfDfa9P5($"CreateSubDimensionChain: Phat hien thieu segment ({dimension.Segments?.Size ?? 1}/{list_4.Count - 1}), chuyen sang Invisible Line dong nhat...");
				try
				{
					q2NUING5odW.Delete(dimension.Id);
				}
				catch
				{
				}
				ReferenceArray referenceArray2 = new ReferenceArray();
				foreach (tjRv4qPURe41aomTA2Ub item2 in list_4)
				{
					double double_20 = ((!bool_20) ? item2.U : item2.V);
					Reference reference = ((!bool_20) ? G07Uf4aOevJ(double_20, double_19) : uenUfoJ2Iwy(double_20, double_19));
					if (reference != null)
					{
						referenceArray2.Append(reference);
					}
				}
				if (referenceArray2.Size >= 2)
				{
					Dimension dimension2 = q2NUING5odW.Create.NewDimension((View)K3HUIcfVotc, line, referenceArray2);
					if (dimension2 != null && dimensionType_0 != null)
					{
						dimension2.DimensionType = dimensionType_0;
					}
					q2NUING5odW.Regenerate();
				}
			}
			C4eUfDfa9P5("CreateSubDimensionChain: THANH CONG!");
		}
		catch (Exception ex)
		{
			C4eUfDfa9P5("CreateSubDimensionChain that bai: " + ex.Message + ". Chuyen sang tao tung segment...");
			for (int i = 0; i < list_4.Count - 1; i++)
			{
				zo5UfKEbVye(list_4[i], list_4[i + 1], double_19, bool_20, dimensionType_0);
			}
		}
	}

	private void zo5UfKEbVye(tjRv4qPURe41aomTA2Ub tjRv4qPURe41aomTA2Ub_0, tjRv4qPURe41aomTA2Ub tjRv4qPURe41aomTA2Ub_1, double double_19, bool bool_20, DimensionType dimensionType_0)
	{
		double num = (bool_20 ? tjRv4qPURe41aomTA2Ub_0.V : tjRv4qPURe41aomTA2Ub_0.U);
		double num2 = ((!bool_20) ? tjRv4qPURe41aomTA2Ub_1.U : tjRv4qPURe41aomTA2Ub_1.V);
		XYZ endpoint = ((!bool_20) ? wWlU2ohi0Jk(num, double_19) : wWlU2ohi0Jk(double_19, num));
		XYZ endpoint2 = (bool_20 ? wWlU2ohi0Jk(double_19, num2) : wWlU2ohi0Jk(num2, double_19));
		Line line = Line.CreateBound(endpoint, endpoint2);
		Reference reference = tjRv4qPURe41aomTA2Ub_0.DirectRef ?? ((tjRv4qPURe41aomTA2Ub_0.RefStr != null) ? Reference.ParseFromStableRepresentation(q2NUING5odW, tjRv4qPURe41aomTA2Ub_0.RefStr) : null);
		Reference reference2 = tjRv4qPURe41aomTA2Ub_1.DirectRef ?? ((tjRv4qPURe41aomTA2Ub_1.RefStr != null) ? Reference.ParseFromStableRepresentation(q2NUING5odW, tjRv4qPURe41aomTA2Ub_1.RefStr) : null);
		if (reference != null && reference2 != null)
		{
			ReferenceArray referenceArray = new ReferenceArray();
			referenceArray.Append(reference);
			referenceArray.Append(reference2);
			try
			{
				Dimension dimension = q2NUING5odW.Create.NewDimension((View)K3HUIcfVotc, line, referenceArray);
				if (dimension != null)
				{
					if (dimensionType_0 != null)
					{
						dimension.DimensionType = dimensionType_0;
					}
					q2NUING5odW.Regenerate();
					C4eUfDfa9P5($"CreateSingleSegmentFallback: Tao segment bang Model refs thanh cong: {num * 304.8:0.0} - {num2 * 304.8:0.0}mm");
					return;
				}
			}
			catch (Exception ex)
			{
				C4eUfDfa9P5("CreateSingleSegmentFallback: Tao segment bang Model refs that bai: " + ex.Message + ". Ep sang detail line...");
			}
		}
		try
		{
			Reference reference3 = (bool_20 ? uenUfoJ2Iwy(num, double_19) : G07Uf4aOevJ(num, double_19));
			Reference reference4 = ((!bool_20) ? G07Uf4aOevJ(num2, double_19) : uenUfoJ2Iwy(num2, double_19));
			if (reference3 == null || reference4 == null)
			{
				C4eUfDfa9P5($"CreateSingleSegmentFallback: Bo qua segment fallback cho {num * 304.8:0.0}-{num2 * 304.8:0.0}mm do Reference bi NULL.");
				return;
			}
			ReferenceArray referenceArray2 = new ReferenceArray();
			referenceArray2.Append(reference3);
			referenceArray2.Append(reference4);
			Dimension dimension2 = q2NUING5odW.Create.NewDimension((View)K3HUIcfVotc, line, referenceArray2);
			if (dimension2 != null)
			{
				if (dimensionType_0 != null)
				{
					dimension2.DimensionType = dimensionType_0;
				}
				q2NUING5odW.Regenerate();
				C4eUfDfa9P5($"CreateSingleSegmentFallback: Tao segment fallback DetailLine THANH CONG: {num * 304.8:0.0} - {num2 * 304.8:0.0}mm");
			}
		}
		catch (Exception ex2)
		{
			C4eUfDfa9P5($"CreateSingleSegmentFallback: Tao segment fallback that bai hoan toan cho {num * 304.8:0.0}-{num2 * 304.8:0.0}: {ex2.Message}");
		}
	}

	private Reference aIJUfEXKo8T(DetailCurve detailCurve_0)
	{
		try
		{
			Options options = new Options
			{
				View = (detailCurve_0.Document.GetElement(detailCurve_0.OwnerViewId) as View),
				ComputeReferences = true
			};
			GeometryElement geometryElement = ((Element)detailCurve_0).get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					if (item is Line { Reference: { } reference })
					{
						C4eUfDfa9P5("GetDetailCurveReference: Cach 1 (Line) thanh cong!");
						return reference;
					}
					if (item is Curve { Reference: { } reference2 })
					{
						C4eUfDfa9P5("GetDetailCurveReference: Cach 1 (Curve) thanh cong!");
						return reference2;
					}
				}
			}
		}
		catch (Exception ex)
		{
			C4eUfDfa9P5("GetDetailCurveReference: Cach 1 loi: " + ex.Message);
		}
		try
		{
			Reference reference3 = detailCurve_0.GeometryCurve.Reference;
			if (reference3 != null)
			{
				C4eUfDfa9P5("GetDetailCurveReference: Cach 2 (GeometryCurve) thanh cong!");
				return reference3;
			}
		}
		catch (Exception ex2)
		{
			C4eUfDfa9P5("GetDetailCurveReference: Cach 2 loi: " + ex2.Message);
		}
		C4eUfDfa9P5("GetDetailCurveReference: KHONG LAY DUOC GEOMETRY REFERENCE HOP LE -> TRA VE NULL DE TRANH SAP TRANSACTON");
		return null;
	}

	private Reference G07Uf4aOevJ(double double_19, double double_20)
	{
		ElementId elementId = fNLUf6dArOq();
		double num = ((f4iUyvXcgEV != 0.0 && yiWUyBtXyt2 != 0.0) ? ((f4iUyvXcgEV + yiWUyBtXyt2) / 2.0) : double_20);
		XYZ endpoint = wWlU2ohi0Jk(double_19, num - 2.0 * FoXUybJJpIM);
		XYZ endpoint2 = wWlU2ohi0Jk(double_19, num + 2.0 * FoXUybJJpIM);
		DetailCurve detailCurve = q2NUING5odW.Create.NewDetailCurve((View)K3HUIcfVotc, Line.CreateBound(endpoint, endpoint2));
		if (elementId != ElementId.InvalidElementId)
		{
			detailCurve.LineStyle = q2NUING5odW.GetElement(elementId);
		}
		else
		{
			C4eUfDfa9P5("CreateInvisibleLineRef: Canh bao: Khong tim thay kieu duong an, dung mac dinh");
		}
		q2NUING5odW.Regenerate();
		return aIJUfEXKo8T(detailCurve);
	}

	private Reference uenUfoJ2Iwy(double double_19, double double_20)
	{
		ElementId elementId = fNLUf6dArOq();
		XYZ endpoint = wWlU2ohi0Jk(double_19 - 2.0 * FoXUybJJpIM, double_20);
		XYZ endpoint2 = wWlU2ohi0Jk(double_19 + 2.0 * FoXUybJJpIM, double_20);
		DetailCurve detailCurve = q2NUING5odW.Create.NewDetailCurve((View)K3HUIcfVotc, Line.CreateBound(endpoint, endpoint2));
		if (!(elementId != ElementId.InvalidElementId))
		{
			C4eUfDfa9P5("CreateInvisibleLineRefForDimV: Canh bao: Khong tim thay kieu duong an, dung mac dinh");
		}
		else
		{
			detailCurve.LineStyle = q2NUING5odW.GetElement(elementId);
		}
		q2NUING5odW.Regenerate();
		return aIJUfEXKo8T(detailCurve);
	}

	private DimensionType eS0Ufk8lIrA()
	{
		if (!(DimensionTypeId != ElementId.InvalidElementId) || !(q2NUING5odW.GetElement(DimensionTypeId) is DimensionType result))
		{
			List<DimensionType> source = new FilteredElementCollector(q2NUING5odW).OfClass(typeof(DimensionType)).Cast<DimensionType>().ToList();
			DimensionType dimensionType = source.FirstOrDefault((DimensionType t) => t.Name.Contains("390634"));
			if (dimensionType == null)
			{
				dimensionType = source.FirstOrDefault((DimensionType t) => t.StyleType == DimensionStyleType.Linear);
			}
			return dimensionType;
		}
		return result;
	}

	private ElementId vk0UfAMJ77N(ElementId elementId_21, bool bool_20)
	{
		if (!(elementId_21 == ElementId.InvalidElementId))
		{
			if (q2NUING5odW.GetElement(elementId_21) is FamilySymbol { Family: var family })
			{
				string value = (bool_20 ? "_P_" : "_T_");
				string value2 = (bool_20 ? "_Right_" : "_Left_");
				{
					foreach (ElementId familySymbolId in family.GetFamilySymbolIds())
					{
						if (q2NUING5odW.GetElement(familySymbolId) is FamilySymbol familySymbol2 && (familySymbol2.Name.Contains(value) || familySymbol2.Name.IndexOf(value2, StringComparison.OrdinalIgnoreCase) >= 0))
						{
							return familySymbolId;
						}
					}
					return elementId_21;
				}
			}
			return elementId_21;
		}
		return elementId_21;
	}

	private void ug7UfFS0N7j(double double_19, double double_20)
	{
		try
		{
			((View)K3HUIcfVotc).CropBoxActive = true;
			((View)K3HUIcfVotc).CropBoxVisible = false;
			BoundingBoxXYZ cropBox = ((View)K3HUIcfVotc).CropBox;
			if (cropBox != null)
			{
				double num = 250.0 * FoXUybJJpIM;
				XYZ min = cropBox.Min;
				XYZ max = cropBox.Max;
				cropBox.Min = new XYZ(double_19 - num, min.Y, min.Z);
				cropBox.Max = new XYZ(double_20 + num, max.Y, max.Z);
				((View)K3HUIcfVotc).CropBox = cropBox;
			}
		}
		catch (Exception)
		{
		}
	}

	private void rm5UfYBYySb(ViewSection viewSection_0, double double_19, double double_20, List<RebarInfo> list_4, RebarInfo rebarInfo_0, FamilyInstance familyInstance_0)
	{
		try
		{
			AutoMcnDamService autoMcnDamService = new AutoMcnDamService();
			AutoMcnDamViewModel autoMcnDamViewModel2 = new AutoMcnDamViewModel(HpqUIjCv8Ut.ActiveUIDocument);
			if (McnMainTagTypeId != ElementId.InvalidElementId)
			{
				ElementDisplayItem<FamilySymbol> elementDisplayItem2 = autoMcnDamViewModel2.TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_0) => elementDisplayItem_0.Element.Id == McnMainTagTypeId);
				if (elementDisplayItem2 != null)
				{
					autoMcnDamViewModel2.SelectedTagType = elementDisplayItem2;
				}
			}
			if (McnSingleRebarTagTypeId != ElementId.InvalidElementId)
			{
				ElementDisplayItem<FamilySymbol> elementDisplayItem3 = autoMcnDamViewModel2.TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_0) => elementDisplayItem_0.Element.Id == McnSingleRebarTagTypeId);
				if (elementDisplayItem3 != null)
				{
					autoMcnDamViewModel2.SelectedSingleRebarTagType = elementDisplayItem3;
				}
			}
			if (McnStirrupRightTagTypeId != ElementId.InvalidElementId)
			{
				ElementDisplayItem<FamilySymbol> elementDisplayItem4 = autoMcnDamViewModel2.TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_0) => elementDisplayItem_0.Element.Id == McnStirrupRightTagTypeId);
				if (elementDisplayItem4 != null)
				{
					autoMcnDamViewModel2.SelectedStirrupTagType = elementDisplayItem4;
				}
			}
			if (McnStirrupLeftTagTypeId != ElementId.InvalidElementId)
			{
				ElementDisplayItem<FamilySymbol> elementDisplayItem5 = autoMcnDamViewModel2.TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_0) => elementDisplayItem_0.Element.Id == McnStirrupLeftTagTypeId);
				if (elementDisplayItem5 != null)
				{
					autoMcnDamViewModel2.SelectedLeftStirrupTagType = elementDisplayItem5;
				}
			}
			if (McnMultiRebarTagTypeId != ElementId.InvalidElementId)
			{
				ElementDisplayItem<MultiReferenceAnnotationType> elementDisplayItem6 = autoMcnDamViewModel2.MultiRebarTagTypes.FirstOrDefault((ElementDisplayItem<MultiReferenceAnnotationType> elementDisplayItem_0) => elementDisplayItem_0.Element.Id == McnMultiRebarTagTypeId);
				if (elementDisplayItem6 != null)
				{
					autoMcnDamViewModel2.SelectedMultiRebarTagType = elementDisplayItem6;
				}
			}
			if (McnDimTypeId != ElementId.InvalidElementId)
			{
				ElementDisplayItem<DimensionType> elementDisplayItem7 = autoMcnDamViewModel2.DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> elementDisplayItem_0) => elementDisplayItem_0.Element.Id == McnDimTypeId);
				if (elementDisplayItem7 != null)
				{
					autoMcnDamViewModel2.SelectedDimensionType = elementDisplayItem7;
				}
			}
			if (McnSpotTypeId != ElementId.InvalidElementId)
			{
				ElementDisplayItem<SpotDimensionType> elementDisplayItem8 = autoMcnDamViewModel2.SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> elementDisplayItem_0) => elementDisplayItem_0.Element.Id == McnSpotTypeId);
				if (elementDisplayItem8 != null)
				{
					autoMcnDamViewModel2.SelectedSpotElevationType = elementDisplayItem8;
				}
			}
			if (McnBreakLineTypeId != ElementId.InvalidElementId)
			{
				ElementDisplayItem<FamilySymbol> elementDisplayItem9 = autoMcnDamViewModel2.BreakLineTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_0) => elementDisplayItem_0.Element.Id == McnBreakLineTypeId);
				if (elementDisplayItem9 != null)
				{
					autoMcnDamViewModel2.SelectedBreakLineType = elementDisplayItem9;
				}
			}
			autoMcnDamViewModel2.ViewScale = Scale;
			autoMcnDamViewModel2.TagOffsetMM = McnTagOffset;
			autoMcnDamViewModel2.TagHeightMM = McnTagHeight;
			autoMcnDamViewModel2.TagPaddingMM = McnTagPadding;
			autoMcnDamViewModel2.MaxDeviationMM = McnMaxDeviation;
			autoMcnDamViewModel2.RebarOffsetFactor = McnRebarOffsetFactor;
			autoMcnDamViewModel2.OuterTagGapMM = McnOuterTagGap;
			autoMcnDamViewModel2.DimTagOffsetMM = McnDimTagOffset;
			autoMcnDamViewModel2.OuterTagSpacingMM = McnOuterTagSpacing;
			autoMcnDamViewModel2.IsCreateDim = McnCreateDim;
			autoMcnDamViewModel2.IsCreateMainTag = McnCreateMainTag;
			autoMcnDamViewModel2.IsCreateStirrupTag = McnCreateStirrupTag;
			autoMcnDamViewModel2.IsCreateSideTag = McnCreateSideTag;
			autoMcnDamViewModel2.IsCreateSpotElevation = McnCreateSpot;
			autoMcnDamViewModel2.IsCreateBreakLine = McnCreateBreakLine;
			List<Element> collection = new FilteredElementCollector(q2NUING5odW).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToList();
			List<Element> collection2 = new FilteredElementCollector(q2NUING5odW).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToList();
			List<Element> list = new List<Element>();
			list.AddRange(collection);
			list.AddRange(collection2);
			if (autoMcnDamService.k2vUEsmjCDL(q2NUING5odW, viewSection_0, familyInstance_0, list, autoMcnDamViewModel2))
			{
				return;
			}
		}
		catch (Exception)
		{
		}
		foreach (IndependentTag item in new FilteredElementCollector(q2NUING5odW, viewSection_0.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>().ToList())
		{
			try
			{
				q2NUING5odW.Delete(item.Id);
			}
			catch
			{
			}
		}
		if (rebarInfo_0 != null && StirrupTagTypeId != ElementId.InvalidElementId)
		{
			XYZ xYZ = new XYZ((0.0 - double_19) / 2.0 - 80.0 * FoXUybJJpIM, 0.0, 0.0);
			XYZ pnt = viewSection_0.Origin + xYZ.X * viewSection_0.RightDirection + xYZ.Y * viewSection_0.UpDirection;
			ElementId symId = vk0UfAMJ77N(StirrupTagTypeId, bool_20: false);
			try
			{
				Reference referenceToTag = (string.IsNullOrEmpty(rebarInfo_0.StableReference) ? new Reference(rebarInfo_0.RebarElement) : Reference.ParseFromStableRepresentation(q2NUING5odW, rebarInfo_0.StableReference));
				try
				{
					IndependentTag.Create(q2NUING5odW, symId, viewSection_0.Id, referenceToTag, addLeader: false, TagOrientation.Horizontal, pnt);
				}
				catch
				{
					IndependentTag.Create(q2NUING5odW, symId, viewSection_0.Id, referenceToTag, addLeader: true, TagOrientation.Horizontal, pnt).LeaderEndCondition = LeaderEndCondition.Attached;
				}
			}
			catch
			{
			}
		}
		if (list_4.Count > 0 && LongitudinalTagRightTypeId != ElementId.InvalidElementId)
		{
			List<Pla0A7PUBenWFc1hl5IT> list2 = new List<Pla0A7PUBenWFc1hl5IT>();
			foreach (RebarInfo item2 in list_4)
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item2.RebarElement).get_BoundingBox((View)viewSection_0);
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ2 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					list2.Add(new Pla0A7PUBenWFc1hl5IT
					{
						RebarInfo = item2,
						LocalX = xYZ2.X,
						LocalY = xYZ2.Y,
						LocalZ = xYZ2.Z
					});
				}
			}
			List<jauH28PU6247PdBvuxGG> list3 = new List<jauH28PU6247PdBvuxGG>();
			double Er4PispiGIS = 50.0 * FoXUybJJpIM;
			foreach (Pla0A7PUBenWFc1hl5IT nn8PiULT32o in list2)
			{
				jauH28PU6247PdBvuxGG jauH28PU6247PdBvuxGG2 = list3.FirstOrDefault((jauH28PU6247PdBvuxGG g) => Math.Abs(g.LocalY - nn8PiULT32o.LocalY) < Er4PispiGIS);
				if (jauH28PU6247PdBvuxGG2 == null)
				{
					jauH28PU6247PdBvuxGG2 = new jauH28PU6247PdBvuxGG
					{
						LocalY = nn8PiULT32o.LocalY
					};
					list3.Add(jauH28PU6247PdBvuxGG2);
				}
				jauH28PU6247PdBvuxGG2.Rebars.Add(nn8PiULT32o);
			}
			list3 = list3.OrderByDescending((jauH28PU6247PdBvuxGG g) => g.LocalY).ToList();
			int num = 0;
			int num2 = 0;
			double num3 = 100.0 * FoXUybJJpIM;
			double num4 = 150.0 * FoXUybJJpIM;
			foreach (jauH28PU6247PdBvuxGG item3 in list3)
			{
				Pla0A7PUBenWFc1hl5IT pla0A7PUBenWFc1hl5IT = item3.Rebars.First();
				bool flag = item3.LocalY > double_20 / 2.0 - 100.0 * FoXUybJJpIM;
				bool flag2 = item3.LocalY < (0.0 - double_20) / 2.0 + 100.0 * FoXUybJJpIM;
				double num5 = 0.0;
				double num6 = 0.0;
				if (!flag)
				{
					if (!flag2)
					{
						num5 = double_19 / 2.0 + num3;
						num6 = item3.LocalY;
					}
					else
					{
						num5 = 0.0;
						num6 = (0.0 - double_20) / 2.0 - num3 - (double)num2 * num4;
						num2++;
					}
				}
				else
				{
					num5 = 0.0;
					num6 = double_20 / 2.0 + num3 + (double)num * num4;
					num++;
				}
				XYZ xYZ3 = viewSection_0.Origin + num5 * viewSection_0.RightDirection + num6 * viewSection_0.UpDirection;
				XYZ elbowPosition = viewSection_0.Origin + (num5 - 50.0 * FoXUybJJpIM) * viewSection_0.RightDirection + num6 * viewSection_0.UpDirection;
				XYZ pointEnd = viewSection_0.Origin + pla0A7PUBenWFc1hl5IT.LocalX * viewSection_0.RightDirection + pla0A7PUBenWFc1hl5IT.LocalY * viewSection_0.UpDirection;
				ElementId symId2 = vk0UfAMJ77N(LongitudinalTagRightTypeId, bool_20: true);
				try
				{
					Reference reference = (string.IsNullOrEmpty(pla0A7PUBenWFc1hl5IT.RebarInfo.StableReference) ? new Reference(pla0A7PUBenWFc1hl5IT.RebarInfo.RebarElement) : Reference.ParseFromStableRepresentation(q2NUING5odW, pla0A7PUBenWFc1hl5IT.RebarInfo.StableReference));
					IndependentTag independentTag = IndependentTag.Create(q2NUING5odW, symId2, viewSection_0.Id, reference, addLeader: true, TagOrientation.Horizontal, xYZ3);
					independentTag.LeaderEndCondition = LeaderEndCondition.Free;
					independentTag.SetLeaderEnd(reference, pointEnd);
					independentTag.SetLeaderElbow(reference, elbowPosition);
					independentTag.TagHeadPosition = xYZ3;
				}
				catch
				{
				}
			}
		}
		try
		{
			SpotDimensionType spotDimensionType = new FilteredElementCollector(q2NUING5odW).OfClass(typeof(SpotDimensionType)).Cast<SpotDimensionType>().FirstOrDefault((SpotDimensionType t) => t.Name.Contains("Cao độ mặt đứng")) ?? new FilteredElementCollector(q2NUING5odW).OfClass(typeof(SpotDimensionType)).Cast<SpotDimensionType>().FirstOrDefault();
			if (spotDimensionType != null)
			{
				Reference reference2 = null;
				Face face_ = null;
				Element element = new FilteredElementCollector(q2NUING5odW, viewSection_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().FirstOrDefault();
				if (element != null)
				{
					Options options = new Options
					{
						View = viewSection_0,
						ComputeReferences = true
					};
					GeometryElement geometryElement = element.get_Geometry(options);
					if (geometryElement != null)
					{
						reference2 = DYFUf84vJSE(geometryElement, viewSection_0.UpDirection, out face_);
					}
				}
				if (reference2 != null)
				{
					XYZ xYZ4 = viewSection_0.Origin + double_20 / 2.0 * viewSection_0.UpDirection;
					if (face_ != null)
					{
						try
						{
							IntersectionResult intersectionResult = face_.Project(xYZ4);
							if (intersectionResult != null)
							{
								xYZ4 = intersectionResult.XYZPoint;
							}
						}
						catch
						{
						}
					}
					XYZ end = xYZ4 + 150.0 * FoXUybJJpIM * viewSection_0.UpDirection + 150.0 * FoXUybJJpIM * viewSection_0.RightDirection;
					XYZ bend = xYZ4 + 150.0 * FoXUybJJpIM * viewSection_0.UpDirection;
					q2NUING5odW.Create.NewSpotElevation(viewSection_0, reference2, xYZ4, bend, end, xYZ4, hasLeader: true).SpotDimensionType = spotDimensionType;
				}
			}
		}
		catch
		{
		}
		try
		{
			FamilySymbol familySymbol = new FilteredElementCollector(q2NUING5odW).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents).Cast<FamilySymbol>()
				.FirstOrDefault((FamilySymbol familySymbol_0) =>
				{
					if (!familySymbol_0.FamilyName.Contains("Break Line"))
					{
						return false;
					}
					return familySymbol_0.Name == $"1-{Scale}" || familySymbol_0.Name.Replace(" ", "") == $"1-{Scale}";
				}) ?? new FilteredElementCollector(q2NUING5odW).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents).Cast<FamilySymbol>()
				.FirstOrDefault((FamilySymbol t) => t.FamilyName.Contains("Break Line"));
			if (familySymbol != null)
			{
				if (!familySymbol.IsActive)
				{
					familySymbol.Activate();
				}
				XYZ origin = viewSection_0.Origin - (double_19 / 2.0 + 80.0 * FoXUybJJpIM) * viewSection_0.RightDirection;
				XYZ origin2 = viewSection_0.Origin + (double_19 / 2.0 + 80.0 * FoXUybJJpIM) * viewSection_0.RightDirection;
				FamilyInstance familyInstance = q2NUING5odW.Create.NewFamilyInstance(origin, familySymbol, viewSection_0);
				FamilyInstance familyInstance2 = q2NUING5odW.Create.NewFamilyInstance(origin2, familySymbol, viewSection_0);
				double value = double_20 + 100.0 * FoXUybJJpIM;
				Parameter parameter = familyInstance.LookupParameter("Width") ?? familyInstance.LookupParameter("Chiều rộng");
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(value);
				}
				Parameter parameter2 = familyInstance2.LookupParameter("Width") ?? familyInstance2.LookupParameter("Chiều rộng");
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(value);
				}
			}
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private bool AGwUfdXQo6J(Viewport viewport_0)
	{
		return viewport_0.ViewId == ((Element)K3HUIcfVotc).Id;
	}

	[CompilerGenerated]
	private double VuHUfpl8Icx(Edge edge_0)
	{
		return edge_0.AsCurve().GetEndPoint(0).Z - NNkUyPb8ZM5.Z;
	}

	[CompilerGenerated]
	private double wIYUftcrvGa(Curve curve_0)
	{
		return (curve_0.Evaluate(0.5, normalized: true) - NNkUyPb8ZM5).DotProduct(rD8UyDOMwA9);
	}

	[CompilerGenerated]
	private double fIvUfzpAbRa(RebarInfo rebarInfo_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebarInfo_0.RebarElement).get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			XYZ[] source = new XYZ[8]
			{
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Min.Z),
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, boundingBoxXYZ.Max.Z),
				new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z),
				new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, boundingBoxXYZ.Max.Z)
			};
			double num = source.Min((XYZ xyz_4) => xyz_4.DotProduct(xjnUyR2ItBw));
			return source.Max((XYZ xyz_4) => xyz_4.DotProduct(xjnUyR2ItBw)) - num;
		}
		return 0.0;
	}

	[CompilerGenerated]
	private double LYZUIVJR1ao(XYZ xyz_4)
	{
		return xyz_4.DotProduct(xjnUyR2ItBw);
	}

	[CompilerGenerated]
	private double jfjUIns0LHY(XYZ xyz_4)
	{
		return xyz_4.DotProduct(xjnUyR2ItBw);
	}

	[CompilerGenerated]
	private double aKtUIsrVTxu(XYZ xyz_4)
	{
		return xyz_4.DotProduct(xjnUyR2ItBw);
	}

	[CompilerGenerated]
	private double GRkUIHF80la(XYZ xyz_4)
	{
		return xyz_4.DotProduct(xjnUyR2ItBw);
	}

	[CompilerGenerated]
	private bool nHuUIUhykPd(FamilySymbol familySymbol_0)
	{
		if (familySymbol_0.FamilyName.IndexOf("Break Line", StringComparison.OrdinalIgnoreCase) >= 0 || familySymbol_0.FamilyName.IndexOf("Breakline", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			if (!(familySymbol_0.Name == $"1-{Scale}"))
			{
				return familySymbol_0.Name.Replace(" ", "") == $"1-{Scale}";
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private bool eTtUILu8JHe(ElementDisplayItem<FamilySymbol> elementDisplayItem_0)
	{
		return elementDisplayItem_0.Element.Id == McnMainTagTypeId;
	}

	[CompilerGenerated]
	private bool ymrUICEYo5P(ElementDisplayItem<FamilySymbol> elementDisplayItem_0)
	{
		return elementDisplayItem_0.Element.Id == McnSingleRebarTagTypeId;
	}

	[CompilerGenerated]
	private bool OdeUIiANOqY(ElementDisplayItem<FamilySymbol> elementDisplayItem_0)
	{
		return elementDisplayItem_0.Element.Id == McnStirrupRightTagTypeId;
	}

	[CompilerGenerated]
	private bool QwxUIe3NW78(ElementDisplayItem<FamilySymbol> elementDisplayItem_0)
	{
		return elementDisplayItem_0.Element.Id == McnStirrupLeftTagTypeId;
	}

	[CompilerGenerated]
	private bool ODUUIlrVXEC(ElementDisplayItem<MultiReferenceAnnotationType> elementDisplayItem_0)
	{
		return elementDisplayItem_0.Element.Id == McnMultiRebarTagTypeId;
	}

	[CompilerGenerated]
	private bool Ao1UIMvwOSH(ElementDisplayItem<DimensionType> elementDisplayItem_0)
	{
		return elementDisplayItem_0.Element.Id == McnDimTypeId;
	}

	[CompilerGenerated]
	private bool ybUUI90rfgp(ElementDisplayItem<SpotDimensionType> elementDisplayItem_0)
	{
		return elementDisplayItem_0.Element.Id == McnSpotTypeId;
	}

	[CompilerGenerated]
	private bool KK3UIxgmpK4(ElementDisplayItem<FamilySymbol> elementDisplayItem_0)
	{
		return elementDisplayItem_0.Element.Id == McnBreakLineTypeId;
	}

	[CompilerGenerated]
	private bool jvYUImQrLoQ(FamilySymbol familySymbol_0)
	{
		if (familySymbol_0.FamilyName.Contains("Break Line"))
		{
			if (!(familySymbol_0.Name == $"1-{Scale}"))
			{
				return familySymbol_0.Name.Replace(" ", "") == $"1-{Scale}";
			}
			return true;
		}
		return false;
	}

	internal static bool jSwLulwGWlEdvm9ynxhC()
	{
		return Q6DSOwwGSQJ2TWOyYMk9 == null;
	}
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ToiUuHoaRobot;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class ToiUuHoaRobotViewModel : INotifyPropertyChanged
{
	public class UEY2n8bBg9XT78OdJfN0
	{
		[CompilerGenerated]
		private double HgvbBa5nJPC;

		[CompilerGenerated]
		private double fwFbBKIGhbR;

		[CompilerGenerated]
		private double BrhbBEkNDf5;

		[CompilerGenerated]
		private double ELmbB4DT5Q2;

		[CompilerGenerated]
		private double eMTbBoXtjqA;

		[CompilerGenerated]
		private double zYJbBkMj6eT;

		[CompilerGenerated]
		private double JWVbBAETdQj;

		[CompilerGenerated]
		private double RVQbBFk5ZmD;

		[CompilerGenerated]
		private double U9MbBYMOliC;

		internal static object hCrylsfF4oK8AL3Ucp9B;

		public double Mgh
		{
			[CompilerGenerated]
			get
			{
				return HgvbBa5nJPC;
			}
			[CompilerGenerated]
			set
			{
				HgvbBa5nJPC = value;
			}
		}

		public double Ho
		{
			[CompilerGenerated]
			get
			{
				return fwFbBKIGhbR;
			}
			[CompilerGenerated]
			set
			{
				fwFbBKIGhbR = value;
			}
		}

		public double X
		{
			[CompilerGenerated]
			get
			{
				return BrhbBEkNDf5;
			}
			[CompilerGenerated]
			set
			{
				BrhbBEkNDf5 = value;
			}
		}

		public double Xi
		{
			[CompilerGenerated]
			get
			{
				return ELmbB4DT5Q2;
			}
			[CompilerGenerated]
			set
			{
				ELmbB4DT5Q2 = value;
			}
		}

		public double XiR
		{
			[CompilerGenerated]
			get
			{
				return eMTbBoXtjqA;
			}
			[CompilerGenerated]
			set
			{
				eMTbBoXtjqA = value;
			}
		}

		public double Rb
		{
			[CompilerGenerated]
			get
			{
				return zYJbBkMj6eT;
			}
			[CompilerGenerated]
			set
			{
				zYJbBkMj6eT = value;
			}
		}

		public double Rs
		{
			[CompilerGenerated]
			get
			{
				return JWVbBAETdQj;
			}
			[CompilerGenerated]
			set
			{
				JWVbBAETdQj = value;
			}
		}

		public double AsVal
		{
			[CompilerGenerated]
			get
			{
				return RVQbBFk5ZmD;
			}
			[CompilerGenerated]
			set
			{
				RVQbBFk5ZmD = value;
			}
		}

		public double B
		{
			[CompilerGenerated]
			get
			{
				return U9MbBYMOliC;
			}
			[CompilerGenerated]
			set
			{
				U9MbBYMOliC = value;
			}
		}

		internal static bool jAySvBfFo1yRksG3yCu4()
		{
			return hCrylsfF4oK8AL3Ucp9B == null;
		}
	}

	public class Cq4s2nbBd482YfmZw5G7
	{
		[CompilerGenerated]
		private bool RIjbBp4o4O0;

		[CompilerGenerated]
		private double V7UbBtACgy5;

		[CompilerGenerated]
		private double IZybBzvtIGf;

		[CompilerGenerated]
		private string BBlbGVJP4kJ;

		[CompilerGenerated]
		private double m9gbGngLxqi;

		[CompilerGenerated]
		private double uYjbGs1JIEw;

		[CompilerGenerated]
		private double pOkbGH0ZhZ5;

		[CompilerGenerated]
		private double oBDbGUjwqPP;

		[CompilerGenerated]
		private double w4QbGLJORSU;

		[CompilerGenerated]
		private double UsTbGCJP02H;

		[CompilerGenerated]
		private double gRKbGillZoL;

		[CompilerGenerated]
		private double vjmbGeqidAM;

		[CompilerGenerated]
		private double jL5bGlKHLkv;

		[CompilerGenerated]
		private double IDubGMEq2i5;

		[CompilerGenerated]
		private double tm1bG9o8Ld0;

		[CompilerGenerated]
		private double SXMbGxeONCb;

		[CompilerGenerated]
		private double XB9bGmK3LR8;

		[CompilerGenerated]
		private double HkNbGjbqyM8;

		[CompilerGenerated]
		private double eCLbGNnYrcU;

		[CompilerGenerated]
		private double ov8bGcxuqxX;

		[CompilerGenerated]
		private double YM7bGTD80MS;

		[CompilerGenerated]
		private double aXvbG3OlPEW;

		[CompilerGenerated]
		private double fPjbGZQrMV3;

		[CompilerGenerated]
		private double qpEbGP12Nio;

		[CompilerGenerated]
		private double VTXbGRPTAZM;

		[CompilerGenerated]
		private double PeTbGJXUsIe;

		[CompilerGenerated]
		private double FGAbGDk90qY;

		[CompilerGenerated]
		private double anCbGbrH04K;

		[CompilerGenerated]
		private double bG2bGv4IWsi;

		[CompilerGenerated]
		private double LMwbGBiulsn;

		[CompilerGenerated]
		private double VtqbGGmjYts;

		[CompilerGenerated]
		private double oZnbGh4g8qV;

		[CompilerGenerated]
		private double ERJbGwDwFi6;

		[CompilerGenerated]
		private double Ok2bGQnC6LX;

		[CompilerGenerated]
		private double xvrbG6eG6ls;

		internal static object Caf08dfFAfxTPuftvxwy;

		public bool IsPass
		{
			[CompilerGenerated]
			get
			{
				return RIjbBp4o4O0;
			}
			[CompilerGenerated]
			set
			{
				RIjbBp4o4O0 = value;
			}
		}

		public double CrackShort
		{
			[CompilerGenerated]
			get
			{
				return V7UbBtACgy5;
			}
			[CompilerGenerated]
			set
			{
				V7UbBtACgy5 = value;
			}
		}

		public double CrackLong
		{
			[CompilerGenerated]
			get
			{
				return IZybBzvtIGf;
			}
			[CompilerGenerated]
			set
			{
				IZybBzvtIGf = value;
			}
		}

		public string Msg
		{
			[CompilerGenerated]
			get
			{
				return BBlbGVJP4kJ;
			}
			[CompilerGenerated]
			set
			{
				BBlbGVJP4kJ = value;
			}
		}

		public double Mser
		{
			[CompilerGenerated]
			get
			{
				return m9gbGngLxqi;
			}
			[CompilerGenerated]
			set
			{
				m9gbGngLxqi = value;
			}
		}

		public double Mdh
		{
			[CompilerGenerated]
			get
			{
				return uYjbGs1JIEw;
			}
			[CompilerGenerated]
			set
			{
				uYjbGs1JIEw = value;
			}
		}

		public double Ho
		{
			[CompilerGenerated]
			get
			{
				return pOkbGH0ZhZ5;
			}
			[CompilerGenerated]
			set
			{
				pOkbGH0ZhZ5 = value;
			}
		}

		public double Ab
		{
			[CompilerGenerated]
			get
			{
				return oBDbGUjwqPP;
			}
			[CompilerGenerated]
			set
			{
				oBDbGUjwqPP = value;
			}
		}

		public double Alpha
		{
			[CompilerGenerated]
			get
			{
				return w4QbGLJORSU;
			}
			[CompilerGenerated]
			set
			{
				w4QbGLJORSU = value;
			}
		}

		public double AsVal
		{
			[CompilerGenerated]
			get
			{
				return UsTbGCJP02H;
			}
			[CompilerGenerated]
			set
			{
				UsTbGCJP02H = value;
			}
		}

		public double Asp
		{
			[CompilerGenerated]
			get
			{
				return gRKbGillZoL;
			}
			[CompilerGenerated]
			set
			{
				gRKbGillZoL = value;
			}
		}

		public double Ared
		{
			[CompilerGenerated]
			get
			{
				return vjmbGeqidAM;
			}
			[CompilerGenerated]
			set
			{
				vjmbGeqidAM = value;
			}
		}

		public double Stred
		{
			[CompilerGenerated]
			get
			{
				return jL5bGlKHLkv;
			}
			[CompilerGenerated]
			set
			{
				jL5bGlKHLkv = value;
			}
		}

		public double YcFull
		{
			[CompilerGenerated]
			get
			{
				return IDubGMEq2i5;
			}
			[CompilerGenerated]
			set
			{
				IDubGMEq2i5 = value;
			}
		}

		public double IredFull
		{
			[CompilerGenerated]
			get
			{
				return tm1bG9o8Ld0;
			}
			[CompilerGenerated]
			set
			{
				tm1bG9o8Ld0 = value;
			}
		}

		public double Wred
		{
			[CompilerGenerated]
			get
			{
				return SXMbGxeONCb;
			}
			[CompilerGenerated]
			set
			{
				SXMbGxeONCb = value;
			}
		}

		public double Wpl
		{
			[CompilerGenerated]
			get
			{
				return XB9bGmK3LR8;
			}
			[CompilerGenerated]
			set
			{
				XB9bGmK3LR8 = value;
			}
		}

		public double Mcrc
		{
			[CompilerGenerated]
			get
			{
				return HkNbGjbqyM8;
			}
			[CompilerGenerated]
			set
			{
				HkNbGjbqyM8 = value;
			}
		}

		public double Abt
		{
			[CompilerGenerated]
			get
			{
				return eCLbGNnYrcU;
			}
			[CompilerGenerated]
			set
			{
				eCLbGNnYrcU = value;
			}
		}

		public double Ls
		{
			[CompilerGenerated]
			get
			{
				return ov8bGcxuqxX;
			}
			[CompilerGenerated]
			set
			{
				ov8bGcxuqxX = value;
			}
		}

		public double Acrc1
		{
			[CompilerGenerated]
			get
			{
				return YM7bGTD80MS;
			}
			[CompilerGenerated]
			set
			{
				YM7bGTD80MS = value;
			}
		}

		public double Acrc2
		{
			[CompilerGenerated]
			get
			{
				return aXvbG3OlPEW;
			}
			[CompilerGenerated]
			set
			{
				aXvbG3OlPEW = value;
			}
		}

		public double Acrc3
		{
			[CompilerGenerated]
			get
			{
				return fPjbGZQrMV3;
			}
			[CompilerGenerated]
			set
			{
				fPjbGZQrMV3 = value;
			}
		}

		public double Yc1
		{
			[CompilerGenerated]
			get
			{
				return qpEbGP12Nio;
			}
			[CompilerGenerated]
			set
			{
				qpEbGP12Nio = value;
			}
		}

		public double Yc2
		{
			[CompilerGenerated]
			get
			{
				return VTXbGRPTAZM;
			}
			[CompilerGenerated]
			set
			{
				VTXbGRPTAZM = value;
			}
		}

		public double Yc3
		{
			[CompilerGenerated]
			get
			{
				return PeTbGJXUsIe;
			}
			[CompilerGenerated]
			set
			{
				PeTbGJXUsIe = value;
			}
		}

		public double Ired1
		{
			[CompilerGenerated]
			get
			{
				return FGAbGDk90qY;
			}
			[CompilerGenerated]
			set
			{
				FGAbGDk90qY = value;
			}
		}

		public double Ired2
		{
			[CompilerGenerated]
			get
			{
				return anCbGbrH04K;
			}
			[CompilerGenerated]
			set
			{
				anCbGbrH04K = value;
			}
		}

		public double Ired3
		{
			[CompilerGenerated]
			get
			{
				return bG2bGv4IWsi;
			}
			[CompilerGenerated]
			set
			{
				bG2bGv4IWsi = value;
			}
		}

		public double SigmaS1
		{
			[CompilerGenerated]
			get
			{
				return LMwbGBiulsn;
			}
			[CompilerGenerated]
			set
			{
				LMwbGBiulsn = value;
			}
		}

		public double SigmaS2
		{
			[CompilerGenerated]
			get
			{
				return VtqbGGmjYts;
			}
			[CompilerGenerated]
			set
			{
				VtqbGGmjYts = value;
			}
		}

		public double SigmaS3
		{
			[CompilerGenerated]
			get
			{
				return oZnbGh4g8qV;
			}
			[CompilerGenerated]
			set
			{
				oZnbGh4g8qV = value;
			}
		}

		public double PsiS1
		{
			[CompilerGenerated]
			get
			{
				return ERJbGwDwFi6;
			}
			[CompilerGenerated]
			set
			{
				ERJbGwDwFi6 = value;
			}
		}

		public double PsiS2
		{
			[CompilerGenerated]
			get
			{
				return Ok2bGQnC6LX;
			}
			[CompilerGenerated]
			set
			{
				Ok2bGQnC6LX = value;
			}
		}

		public double PsiS3
		{
			[CompilerGenerated]
			get
			{
				return xvrbG6eG6ls;
			}
			[CompilerGenerated]
			set
			{
				xvrbG6eG6ls = value;
			}
		}

		internal static bool wwDxCDfFFiAk4gLEIFBe()
		{
			return Caf08dfFAfxTPuftvxwy == null;
		}
	}

	public class B3HnHbbGr83fuGcg4X9F
	{
		[CompilerGenerated]
		private bool jKObGXfkbFk;

		[CompilerGenerated]
		private double vx8bG0Y6Bs2;

		[CompilerGenerated]
		private double ViRbG2gh4ol;

		[CompilerGenerated]
		private string wIubGfFH8fj;

		[CompilerGenerated]
		private double yY9bGIyRmf9;

		[CompilerGenerated]
		private double zqFbGycosAZ;

		[CompilerGenerated]
		private double D4ebGSF6vOT;

		[CompilerGenerated]
		private double RWbbGWs1RZN;

		[CompilerGenerated]
		private double BBNbG8HfjDb;

		[CompilerGenerated]
		private double NIFbG5815ql;

		[CompilerGenerated]
		private double u4jbGu44q4w;

		[CompilerGenerated]
		private double XNVbG1IjxVc;

		[CompilerGenerated]
		private double nWdbG7uUBGU;

		[CompilerGenerated]
		private double iVcbGO57wh5;

		[CompilerGenerated]
		private double WfObGq0TC1U;

		[CompilerGenerated]
		private double MuFbGgrUNGF;

		[CompilerGenerated]
		private double vs2bGahZWoa;

		[CompilerGenerated]
		private double YGXbGKM18EV;

		[CompilerGenerated]
		private double iJDbGEWCiZp;

		[CompilerGenerated]
		private double KMabG4cxs7J;

		[CompilerGenerated]
		private double VlibGo8QtWt;

		[CompilerGenerated]
		private double uxgbGkmQVWC;

		[CompilerGenerated]
		private double p8sbGAQhvlu;

		[CompilerGenerated]
		private double NDLbGFDKS85;

		private static object FT5MtWfFdqo7hqte7sRD;

		public bool IsPass
		{
			[CompilerGenerated]
			get
			{
				return jKObGXfkbFk;
			}
			[CompilerGenerated]
			set
			{
				jKObGXfkbFk = value;
			}
		}

		public double FTotal
		{
			[CompilerGenerated]
			get
			{
				return vx8bG0Y6Bs2;
			}
			[CompilerGenerated]
			set
			{
				vx8bG0Y6Bs2 = value;
			}
		}

		public double FLimit
		{
			[CompilerGenerated]
			get
			{
				return ViRbG2gh4ol;
			}
			[CompilerGenerated]
			set
			{
				ViRbG2gh4ol = value;
			}
		}

		public string Msg
		{
			[CompilerGenerated]
			get
			{
				return wIubGfFH8fj;
			}
			[CompilerGenerated]
			set
			{
				wIubGfFH8fj = value;
			}
		}

		public double Mser
		{
			[CompilerGenerated]
			get
			{
				return yY9bGIyRmf9;
			}
			[CompilerGenerated]
			set
			{
				yY9bGIyRmf9 = value;
			}
		}

		public double Mdh
		{
			[CompilerGenerated]
			get
			{
				return zqFbGycosAZ;
			}
			[CompilerGenerated]
			set
			{
				zqFbGycosAZ = value;
			}
		}

		public double Ho
		{
			[CompilerGenerated]
			get
			{
				return D4ebGSF6vOT;
			}
			[CompilerGenerated]
			set
			{
				D4ebGSF6vOT = value;
			}
		}

		public double AsVal
		{
			[CompilerGenerated]
			get
			{
				return RWbbGWs1RZN;
			}
			[CompilerGenerated]
			set
			{
				RWbbGWs1RZN = value;
			}
		}

		public double NShort
		{
			[CompilerGenerated]
			get
			{
				return BBNbG8HfjDb;
			}
			[CompilerGenerated]
			set
			{
				BBNbG8HfjDb = value;
			}
		}

		public double NLong
		{
			[CompilerGenerated]
			get
			{
				return NIFbG5815ql;
			}
			[CompilerGenerated]
			set
			{
				NIFbG5815ql = value;
			}
		}

		public double Wpl
		{
			[CompilerGenerated]
			get
			{
				return u4jbGu44q4w;
			}
			[CompilerGenerated]
			set
			{
				u4jbGu44q4w = value;
			}
		}

		public double Mcrc
		{
			[CompilerGenerated]
			get
			{
				return XNVbG1IjxVc;
			}
			[CompilerGenerated]
			set
			{
				XNVbG1IjxVc = value;
			}
		}

		public double Ig
		{
			[CompilerGenerated]
			get
			{
				return nWdbG7uUBGU;
			}
			[CompilerGenerated]
			set
			{
				nWdbG7uUBGU = value;
			}
		}

		public double EIS
		{
			[CompilerGenerated]
			get
			{
				return iVcbGO57wh5;
			}
			[CompilerGenerated]
			set
			{
				iVcbGO57wh5 = value;
			}
		}

		public double EIdhS
		{
			[CompilerGenerated]
			get
			{
				return WfObGq0TC1U;
			}
			[CompilerGenerated]
			set
			{
				WfObGq0TC1U = value;
			}
		}

		public double EIdhL
		{
			[CompilerGenerated]
			get
			{
				return MuFbGgrUNGF;
			}
			[CompilerGenerated]
			set
			{
				MuFbGgrUNGF = value;
			}
		}

		public double FS
		{
			[CompilerGenerated]
			get
			{
				return vs2bGahZWoa;
			}
			[CompilerGenerated]
			set
			{
				vs2bGahZWoa = value;
			}
		}

		public double FDhS
		{
			[CompilerGenerated]
			get
			{
				return YGXbGKM18EV;
			}
			[CompilerGenerated]
			set
			{
				YGXbGKM18EV = value;
			}
		}

		public double FDhL
		{
			[CompilerGenerated]
			get
			{
				return iJDbGEWCiZp;
			}
			[CompilerGenerated]
			set
			{
				iJDbGEWCiZp = value;
			}
		}

		public double Eb
		{
			[CompilerGenerated]
			get
			{
				return KMabG4cxs7J;
			}
			[CompilerGenerated]
			set
			{
				KMabG4cxs7J = value;
			}
		}

		public double Es
		{
			[CompilerGenerated]
			get
			{
				return VlibGo8QtWt;
			}
			[CompilerGenerated]
			set
			{
				VlibGo8QtWt = value;
			}
		}

		public double RbtSer
		{
			[CompilerGenerated]
			get
			{
				return uxgbGkmQVWC;
			}
			[CompilerGenerated]
			set
			{
				uxgbGkmQVWC = value;
			}
		}

		public double PhiCr
		{
			[CompilerGenerated]
			get
			{
				return p8sbGAQhvlu;
			}
			[CompilerGenerated]
			set
			{
				p8sbGAQhvlu = value;
			}
		}

		public double SpanLength
		{
			[CompilerGenerated]
			get
			{
				return NDLbGFDKS85;
			}
			[CompilerGenerated]
			set
			{
				NDLbGFDKS85 = value;
			}
		}

		internal static bool aR3CGefFphMT1K6FZcjo()
		{
			return FT5MtWfFdqo7hqte7sRD == null;
		}
	}

	public class AGHXd7bGYSbL2JY2C2Xl
	{
		[CompilerGenerated]
		private string XjEbGd6D9SG;

		[CompilerGenerated]
		private string CyUbGp1DGaK;

		[CompilerGenerated]
		private string E4FbGtV5Uku;

		[CompilerGenerated]
		private double EX3bGzqUTfm;

		[CompilerGenerated]
		private string J7GbhVCXyX1;

		[CompilerGenerated]
		private double zYSbhn50XNZ;

		[CompilerGenerated]
		private double YD5bhsUbl8v;

		[CompilerGenerated]
		private string PfnbhHrW2pK;

		[CompilerGenerated]
		private double ueUbhUlGnP4;

		private static object lKmFeRfFz5Qw4oAdG4Mg;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return XjEbGd6D9SG;
			}
			[CompilerGenerated]
			set
			{
				XjEbGd6D9SG = value;
			}
		}

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return CyUbGp1DGaK;
			}
			[CompilerGenerated]
			set
			{
				CyUbGp1DGaK = value;
			}
		}

		public string SectionName
		{
			[CompilerGenerated]
			get
			{
				return E4FbGtV5Uku;
			}
			[CompilerGenerated]
			set
			{
				E4FbGtV5Uku = value;
			}
		}

		public double Length
		{
			[CompilerGenerated]
			get
			{
				return EX3bGzqUTfm;
			}
			[CompilerGenerated]
			set
			{
				EX3bGzqUTfm = value;
			}
		}

		public string Direction
		{
			[CompilerGenerated]
			get
			{
				return J7GbhVCXyX1;
			}
			[CompilerGenerated]
			set
			{
				J7GbhVCXyX1 = value;
			}
		}

		public double AxisCoord
		{
			[CompilerGenerated]
			get
			{
				return zYSbhn50XNZ;
			}
			[CompilerGenerated]
			set
			{
				zYSbhn50XNZ = value;
			}
		}

		public double SpanCoord
		{
			[CompilerGenerated]
			get
			{
				return YD5bhsUbl8v;
			}
			[CompilerGenerated]
			set
			{
				YD5bhsUbl8v = value;
			}
		}

		public string Storey
		{
			[CompilerGenerated]
			get
			{
				return PfnbhHrW2pK;
			}
			[CompilerGenerated]
			set
			{
				PfnbhHrW2pK = value;
			}
		}

		public double ZMid
		{
			[CompilerGenerated]
			get
			{
				return ueUbhUlGnP4;
			}
			[CompilerGenerated]
			set
			{
				ueUbhUlGnP4 = value;
			}
		}

		internal static bool HteE8efYVCJcUJ1j0vUN()
		{
			return lKmFeRfFz5Qw4oAdG4Mg == null;
		}
	}

	public class QK1cClbhL27bAku7P5bD
	{
		[CompilerGenerated]
		private string FyrbhCyLx07;

		[CompilerGenerated]
		private string TqJbhiGKxMi;

		[CompilerGenerated]
		private double eIxbheo69Ms;

		[CompilerGenerated]
		private string gv7bhl9iuUM;

		[CompilerGenerated]
		private List<AGHXd7bGYSbL2JY2C2Xl> hKhbhMTOq6u = new List<AGHXd7bGYSbL2JY2C2Xl>();

		internal static object fxy7WsfYsCV8LBb0PL8g;

		public string Storey
		{
			[CompilerGenerated]
			get
			{
				return FyrbhCyLx07;
			}
			[CompilerGenerated]
			set
			{
				FyrbhCyLx07 = value;
			}
		}

		public string Direction
		{
			[CompilerGenerated]
			get
			{
				return TqJbhiGKxMi;
			}
			[CompilerGenerated]
			set
			{
				TqJbhiGKxMi = value;
			}
		}

		public double AxisCoordMean
		{
			[CompilerGenerated]
			get
			{
				return eIxbheo69Ms;
			}
			[CompilerGenerated]
			set
			{
				eIxbheo69Ms = value;
			}
		}

		public string GroupLabel
		{
			[CompilerGenerated]
			get
			{
				return gv7bhl9iuUM;
			}
			[CompilerGenerated]
			set
			{
				gv7bhl9iuUM = value;
			}
		}

		public List<AGHXd7bGYSbL2JY2C2Xl> Items
		{
			[CompilerGenerated]
			get
			{
				return hKhbhMTOq6u;
			}
			[CompilerGenerated]
			set
			{
				hKhbhMTOq6u = value;
			}
		}

		internal static bool pkACtbfYHjWTmKpqbJv1()
		{
			return fxy7WsfYsCV8LBb0PL8g == null;
		}
	}

	public class k4aF6dbh92eDbGju8bx7
	{
		[CompilerGenerated]
		private string Bh3bhxfW4dk;

		[CompilerGenerated]
		private string BHkbhmgM8s9;

		[CompilerGenerated]
		private string QyCbhj61Zob;

		[CompilerGenerated]
		private double DgSbhN3AKFe;

		[CompilerGenerated]
		private string QOdbhcB4yeF;

		[CompilerGenerated]
		private double xovbhTJ5JeV;

		internal static object iFUX9ufYLTt7kgZKmt73;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return Bh3bhxfW4dk;
			}
			[CompilerGenerated]
			set
			{
				Bh3bhxfW4dk = value;
			}
		}

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return BHkbhmgM8s9;
			}
			[CompilerGenerated]
			set
			{
				BHkbhmgM8s9 = value;
			}
		}

		public string SectionName
		{
			[CompilerGenerated]
			get
			{
				return QyCbhj61Zob;
			}
			[CompilerGenerated]
			set
			{
				QyCbhj61Zob = value;
			}
		}

		public double Length
		{
			[CompilerGenerated]
			get
			{
				return DgSbhN3AKFe;
			}
			[CompilerGenerated]
			set
			{
				DgSbhN3AKFe = value;
			}
		}

		public string Storey
		{
			[CompilerGenerated]
			get
			{
				return QOdbhcB4yeF;
			}
			[CompilerGenerated]
			set
			{
				QOdbhcB4yeF = value;
			}
		}

		public double ZMid
		{
			[CompilerGenerated]
			get
			{
				return xovbhTJ5JeV;
			}
			[CompilerGenerated]
			set
			{
				xovbhTJ5JeV = value;
			}
		}

		internal static bool YX7QxjfYCabuF9DIicr9()
		{
			return iFUX9ufYLTt7kgZKmt73 == null;
		}
	}

	public class FdaUhWbh3TucAEMKQCt5
	{
		[CompilerGenerated]
		private double WH2bhZB94PD;

		[CompilerGenerated]
		private double lO4bhPq5XFr;

		internal static object OxUgCJfYenKdsNFb2Olc;

		public double M
		{
			[CompilerGenerated]
			get
			{
				return WH2bhZB94PD;
			}
			[CompilerGenerated]
			set
			{
				WH2bhZB94PD = value;
			}
		}

		public double Q
		{
			[CompilerGenerated]
			get
			{
				return lO4bhPq5XFr;
			}
			[CompilerGenerated]
			set
			{
				lO4bhPq5XFr = value;
			}
		}

		internal static bool RspMLyfYltNilOQTFiCs()
		{
			return OxUgCJfYenKdsNFb2Olc == null;
		}
	}

	public class BeamForces
	{
		[CompilerGenerated]
		private List<FdaUhWbh3TucAEMKQCt5> XsabhR5tf6a = new List<FdaUhWbh3TucAEMKQCt5>();

		[CompilerGenerated]
		private List<FdaUhWbh3TucAEMKQCt5> M85bhJBkDJC = new List<FdaUhWbh3TucAEMKQCt5>();

		[CompilerGenerated]
		private List<FdaUhWbh3TucAEMKQCt5> HmgbhDn7kyJ = new List<FdaUhWbh3TucAEMKQCt5>();

		internal static object toCRjKfY9TiWbZhHLRD0;

		public List<FdaUhWbh3TucAEMKQCt5> Left
		{
			[CompilerGenerated]
			get
			{
				return XsabhR5tf6a;
			}
			[CompilerGenerated]
			set
			{
				XsabhR5tf6a = value;
			}
		}

		public List<FdaUhWbh3TucAEMKQCt5> Span
		{
			[CompilerGenerated]
			get
			{
				return M85bhJBkDJC;
			}
			[CompilerGenerated]
			set
			{
				M85bhJBkDJC = value;
			}
		}

		public List<FdaUhWbh3TucAEMKQCt5> Right
		{
			[CompilerGenerated]
			get
			{
				return HmgbhDn7kyJ;
			}
			[CompilerGenerated]
			set
			{
				HmgbhDn7kyJ = value;
			}
		}

		internal static bool Koy8b2fYxBi9ZC2QwGfU()
		{
			return toCRjKfY9TiWbZhHLRD0 == null;
		}
	}

	public class UYadBSbhbcOP2e2BjjEJ
	{
		[CompilerGenerated]
		private double jDZbhv42PDT;

		[CompilerGenerated]
		private double Co8bhBcqdGj;

		[CompilerGenerated]
		private double wonbhGYyu1A;

		internal static object xSyrrmfYjPmvpue1Ddrv;

		public double P
		{
			[CompilerGenerated]
			get
			{
				return jDZbhv42PDT;
			}
			[CompilerGenerated]
			set
			{
				jDZbhv42PDT = value;
			}
		}

		public double Mx
		{
			[CompilerGenerated]
			get
			{
				return Co8bhBcqdGj;
			}
			[CompilerGenerated]
			set
			{
				Co8bhBcqdGj = value;
			}
		}

		public double My
		{
			[CompilerGenerated]
			get
			{
				return wonbhGYyu1A;
			}
			[CompilerGenerated]
			set
			{
				wonbhGYyu1A = value;
			}
		}

		internal static bool X1hkpIfYN0DQABvY3apV()
		{
			return xSyrrmfYjPmvpue1Ddrv == null;
		}
	}

	public class u6w2kTbhhZhTPcKjagUS
	{
		[CompilerGenerated]
		private double GWCbhwOfyEM;

		[CompilerGenerated]
		private double SnvbhQaUby3;

		[CompilerGenerated]
		private double sjbbh6rUX9f;

		[CompilerGenerated]
		private double YbsbhrKmkkF;

		[CompilerGenerated]
		private double NWlbhXeCpuj;

		[CompilerGenerated]
		private double iljbh0bFXtJ;

		internal static object FFnohhfYTtVrFyY1REDg;

		public double di
		{
			[CompilerGenerated]
			get
			{
				return GWCbhwOfyEM;
			}
			[CompilerGenerated]
			set
			{
				GWCbhwOfyEM = value;
			}
		}

		public double yi
		{
			[CompilerGenerated]
			get
			{
				return SnvbhQaUby3;
			}
			[CompilerGenerated]
			set
			{
				SnvbhQaUby3 = value;
			}
		}

		public double xi
		{
			[CompilerGenerated]
			get
			{
				return sjbbh6rUX9f;
			}
			[CompilerGenerated]
			set
			{
				sjbbh6rUX9f = value;
			}
		}

		public double area
		{
			[CompilerGenerated]
			get
			{
				return YbsbhrKmkkF;
			}
			[CompilerGenerated]
			set
			{
				YbsbhrKmkkF = value;
			}
		}

		public double N
		{
			[CompilerGenerated]
			get
			{
				return NWlbhXeCpuj;
			}
			[CompilerGenerated]
			set
			{
				NWlbhXeCpuj = value;
			}
		}

		public double M
		{
			[CompilerGenerated]
			get
			{
				return iljbh0bFXtJ;
			}
			[CompilerGenerated]
			set
			{
				iljbh0bFXtJ = value;
			}
		}

		internal static bool xwhWBRfY34GviN4nfZ2U()
		{
			return FFnohhfYTtVrFyY1REDg == null;
		}
	}

	public class yLPfrNbh2p7gt7twnHot
	{
		[CompilerGenerated]
		private int BOIbhflQhry;

		[CompilerGenerated]
		private int yVvbhIPKY6C;

		[CompilerGenerated]
		private double s9obhyusWXc;

		[CompilerGenerated]
		private double qHGbhSNuifQ;

		[CompilerGenerated]
		private double a62bhWXHgLE;

		[CompilerGenerated]
		private string nahbh887dd4;

		private static object U1IkTZfYPFMKPJrTRqeW;

		public int nx
		{
			[CompilerGenerated]
			get
			{
				return BOIbhflQhry;
			}
			[CompilerGenerated]
			set
			{
				BOIbhflQhry = value;
			}
		}

		public int ny
		{
			[CompilerGenerated]
			get
			{
				return yVvbhIPKY6C;
			}
			[CompilerGenerated]
			set
			{
				yVvbhIPKY6C = value;
			}
		}

		public double d
		{
			[CompilerGenerated]
			get
			{
				return s9obhyusWXc;
			}
			[CompilerGenerated]
			set
			{
				s9obhyusWXc = value;
			}
		}

		public double As
		{
			[CompilerGenerated]
			get
			{
				return qHGbhSNuifQ;
			}
			[CompilerGenerated]
			set
			{
				qHGbhSNuifQ = value;
			}
		}

		public double mu
		{
			[CompilerGenerated]
			get
			{
				return a62bhWXHgLE;
			}
			[CompilerGenerated]
			set
			{
				a62bhWXHgLE = value;
			}
		}

		public string name
		{
			[CompilerGenerated]
			get
			{
				return nahbh887dd4;
			}
			[CompilerGenerated]
			set
			{
				nahbh887dd4 = value;
			}
		}

		internal static bool RuNlDXfYRwufwMn2v3sc()
		{
			return U1IkTZfYPFMKPJrTRqeW == null;
		}
	}

	public class OtpgTFbh5GIQ3cxYWt7u
	{
		[CompilerGenerated]
		private string UsDbhuIaqN8;

		[CompilerGenerated]
		private string poGbh1hEmna;

		[CompilerGenerated]
		private string UWSbh7l0jZ4;

		[CompilerGenerated]
		private string dUrbhO99U9Y;

		[CompilerGenerated]
		private string HpSbhqkm046;

		[CompilerGenerated]
		private string OsCbhg9kS1f;

		[CompilerGenerated]
		private double KWibhaIqApl;

		[CompilerGenerated]
		private double nGpbhKljEyV;

		[CompilerGenerated]
		private double mdBbhEhQV8P;

		[CompilerGenerated]
		private string ELPbh4wb0Ce;

		[CompilerGenerated]
		private string vApbhohD28I;

		[CompilerGenerated]
		private string FAubhkUJVxO;

		[CompilerGenerated]
		private double ihxbhAGMMEk;

		[CompilerGenerated]
		private double BoTbhFgcjqS;

		[CompilerGenerated]
		private double o8UbhYpjIjw;

		[CompilerGenerated]
		private double pl0bhdcgkaf;

		[CompilerGenerated]
		private double oDEbhpRPN5M;

		[CompilerGenerated]
		private double jWQbhtOYbjo;

		[CompilerGenerated]
		private string ygFbhzGxesk;

		[CompilerGenerated]
		private double ifBbwVJbNCU;

		[CompilerGenerated]
		private double fkCbwnxQ4gR;

		[CompilerGenerated]
		private double Uanbwsp8gho;

		[CompilerGenerated]
		private double u75bwH02l0Z;

		[CompilerGenerated]
		private string BetbwUGWCJT;

		[CompilerGenerated]
		private string mISbwLqZnGJ;

		private static object pA5K4QfYD7ZgEBlcCbPH;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return UsDbhuIaqN8;
			}
			[CompilerGenerated]
			set
			{
				UsDbhuIaqN8 = value;
			}
		}

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return poGbh1hEmna;
			}
			[CompilerGenerated]
			set
			{
				poGbh1hEmna = value;
			}
		}

		public string Storey
		{
			[CompilerGenerated]
			get
			{
				return UWSbh7l0jZ4;
			}
			[CompilerGenerated]
			set
			{
				UWSbh7l0jZ4 = value;
			}
		}

		public string GroupLabel
		{
			[CompilerGenerated]
			get
			{
				return dUrbhO99U9Y;
			}
			[CompilerGenerated]
			set
			{
				dUrbhO99U9Y = value;
			}
		}

		public string InitSec
		{
			[CompilerGenerated]
			get
			{
				return HpSbhqkm046;
			}
			[CompilerGenerated]
			set
			{
				HpSbhqkm046 = value;
			}
		}

		public string FinalSec
		{
			[CompilerGenerated]
			get
			{
				return OsCbhg9kS1f;
			}
			[CompilerGenerated]
			set
			{
				OsCbhg9kS1f = value;
			}
		}

		public double MLeft
		{
			[CompilerGenerated]
			get
			{
				return KWibhaIqApl;
			}
			[CompilerGenerated]
			set
			{
				KWibhaIqApl = value;
			}
		}

		public double MSpan
		{
			[CompilerGenerated]
			get
			{
				return nGpbhKljEyV;
			}
			[CompilerGenerated]
			set
			{
				nGpbhKljEyV = value;
			}
		}

		public double MRight
		{
			[CompilerGenerated]
			get
			{
				return mdBbhEhQV8P;
			}
			[CompilerGenerated]
			set
			{
				mdBbhEhQV8P = value;
			}
		}

		public string RebarLeft
		{
			[CompilerGenerated]
			get
			{
				return ELPbh4wb0Ce;
			}
			[CompilerGenerated]
			set
			{
				ELPbh4wb0Ce = value;
			}
		}

		public string RebarSpan
		{
			[CompilerGenerated]
			get
			{
				return vApbhohD28I;
			}
			[CompilerGenerated]
			set
			{
				vApbhohD28I = value;
			}
		}

		public string RebarRight
		{
			[CompilerGenerated]
			get
			{
				return FAubhkUJVxO;
			}
			[CompilerGenerated]
			set
			{
				FAubhkUJVxO = value;
			}
		}

		public double MghLeft
		{
			[CompilerGenerated]
			get
			{
				return ihxbhAGMMEk;
			}
			[CompilerGenerated]
			set
			{
				ihxbhAGMMEk = value;
			}
		}

		public double MghSpan
		{
			[CompilerGenerated]
			get
			{
				return BoTbhFgcjqS;
			}
			[CompilerGenerated]
			set
			{
				BoTbhFgcjqS = value;
			}
		}

		public double MghRight
		{
			[CompilerGenerated]
			get
			{
				return o8UbhYpjIjw;
			}
			[CompilerGenerated]
			set
			{
				o8UbhYpjIjw = value;
			}
		}

		public double FsMin
		{
			[CompilerGenerated]
			get
			{
				return pl0bhdcgkaf;
			}
			[CompilerGenerated]
			set
			{
				pl0bhdcgkaf = value;
			}
		}

		public double MuMax
		{
			[CompilerGenerated]
			get
			{
				return oDEbhpRPN5M;
			}
			[CompilerGenerated]
			set
			{
				oDEbhpRPN5M = value;
			}
		}

		public double Shear
		{
			[CompilerGenerated]
			get
			{
				return jWQbhtOYbjo;
			}
			[CompilerGenerated]
			set
			{
				jWQbhtOYbjo = value;
			}
		}

		public string Stirrup
		{
			[CompilerGenerated]
			get
			{
				return ygFbhzGxesk;
			}
			[CompilerGenerated]
			set
			{
				ygFbhzGxesk = value;
			}
		}

		public double CrackShort
		{
			[CompilerGenerated]
			get
			{
				return ifBbwVJbNCU;
			}
			[CompilerGenerated]
			set
			{
				ifBbwVJbNCU = value;
			}
		}

		public double CrackLong
		{
			[CompilerGenerated]
			get
			{
				return fkCbwnxQ4gR;
			}
			[CompilerGenerated]
			set
			{
				fkCbwnxQ4gR = value;
			}
		}

		public double Deflection
		{
			[CompilerGenerated]
			get
			{
				return Uanbwsp8gho;
			}
			[CompilerGenerated]
			set
			{
				Uanbwsp8gho = value;
			}
		}

		public double DeflectionLimit
		{
			[CompilerGenerated]
			get
			{
				return u75bwH02l0Z;
			}
			[CompilerGenerated]
			set
			{
				u75bwH02l0Z = value;
			}
		}

		public string Status
		{
			[CompilerGenerated]
			get
			{
				return BetbwUGWCJT;
			}
			[CompilerGenerated]
			set
			{
				BetbwUGWCJT = value;
			}
		}

		public string ThuyetMinhDetail
		{
			[CompilerGenerated]
			get
			{
				return mISbwLqZnGJ;
			}
			[CompilerGenerated]
			set
			{
				mISbwLqZnGJ = value;
			}
		}

		internal static bool unc1q3fYbSIRBJ4f34ZJ()
		{
			return pA5K4QfYD7ZgEBlcCbPH == null;
		}
	}

	public class G5LwLibwClHp9JRYuyVm
	{
		[CompilerGenerated]
		private string UwpbwiI2RKq;

		[CompilerGenerated]
		private string LWDbweufbvR;

		[CompilerGenerated]
		private string xp9bwlJViFt;

		[CompilerGenerated]
		private string fvQbwMu6QmB;

		[CompilerGenerated]
		private string pCdbw9iyTc7;

		[CompilerGenerated]
		private double HDMbwx8i5T5;

		[CompilerGenerated]
		private double AgGbwm17JXT;

		[CompilerGenerated]
		private double RVNbwjol6I2;

		[CompilerGenerated]
		private double KaMbwNG2O8Z;

		[CompilerGenerated]
		private string b0UbwcER8Gw;

		[CompilerGenerated]
		private string lHhbwTIaWEU;

		[CompilerGenerated]
		private string Pb8bw3u5qfn;

		internal static object PlcLSafYBM7ZDql46jAj;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return UwpbwiI2RKq;
			}
			[CompilerGenerated]
			set
			{
				UwpbwiI2RKq = value;
			}
		}

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return LWDbweufbvR;
			}
			[CompilerGenerated]
			set
			{
				LWDbweufbvR = value;
			}
		}

		public string Storey
		{
			[CompilerGenerated]
			get
			{
				return xp9bwlJViFt;
			}
			[CompilerGenerated]
			set
			{
				xp9bwlJViFt = value;
			}
		}

		public string InitSec
		{
			[CompilerGenerated]
			get
			{
				return fvQbwMu6QmB;
			}
			[CompilerGenerated]
			set
			{
				fvQbwMu6QmB = value;
			}
		}

		public string FinalSec
		{
			[CompilerGenerated]
			get
			{
				return pCdbw9iyTc7;
			}
			[CompilerGenerated]
			set
			{
				pCdbw9iyTc7 = value;
			}
		}

		public double P
		{
			[CompilerGenerated]
			get
			{
				return HDMbwx8i5T5;
			}
			[CompilerGenerated]
			set
			{
				HDMbwx8i5T5 = value;
			}
		}

		public double Mx
		{
			[CompilerGenerated]
			get
			{
				return AgGbwm17JXT;
			}
			[CompilerGenerated]
			set
			{
				AgGbwm17JXT = value;
			}
		}

		public double My
		{
			[CompilerGenerated]
			get
			{
				return RVNbwjol6I2;
			}
			[CompilerGenerated]
			set
			{
				RVNbwjol6I2 = value;
			}
		}

		public double FS
		{
			[CompilerGenerated]
			get
			{
				return KaMbwNG2O8Z;
			}
			[CompilerGenerated]
			set
			{
				KaMbwNG2O8Z = value;
			}
		}

		public string Rebar
		{
			[CompilerGenerated]
			get
			{
				return b0UbwcER8Gw;
			}
			[CompilerGenerated]
			set
			{
				b0UbwcER8Gw = value;
			}
		}

		public string Status
		{
			[CompilerGenerated]
			get
			{
				return lHhbwTIaWEU;
			}
			[CompilerGenerated]
			set
			{
				lHhbwTIaWEU = value;
			}
		}

		public string ThuyetMinhDetail
		{
			[CompilerGenerated]
			get
			{
				return Pb8bw3u5qfn;
			}
			[CompilerGenerated]
			set
			{
				Pb8bw3u5qfn = value;
			}
		}

		internal static bool vIelNBfYGkh5ZgJja3Sb()
		{
			return PlcLSafYBM7ZDql46jAj == null;
		}
	}

	public class YUe0QabwZTcahqvG9Txh : INotifyPropertyChanged
	{
		private bool hqDbwPsi4q2 = true;

		private string Kb2bwRZdlfd;

		internal static object JHps4SfYw8emdg24G0pX;

		public bool IsSelected
		{
			get
			{
				return hqDbwPsi4q2;
			}
			set
			{
				hqDbwPsi4q2 = value;
				OnPropertyChanged("IsSelected");
			}
		}

		public string Name
		{
			get
			{
				return Kb2bwRZdlfd;
			}
			set
			{
				Kb2bwRZdlfd = value;
				OnPropertyChanged("Name");
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		internal static bool WdMhprfYQk2ibFpdScKi()
		{
			return JHps4SfYw8emdg24G0pX == null;
		}
	}

	[CompilerGenerated]
	private EventHandler aOtxtvrTDp2;

	private RobotApplicationConnector uPCxtBfaNT4;

	private bool JEWxtGSxw7d = true;

	private bool LtpxthJcyEj = true;

	[CompilerGenerated]
	private readonly List<ConcreteGrade> nkixtwmh7Xq = Enum.GetValues(typeof(ConcreteGrade)).Cast<ConcreteGrade>().ToList();

	[CompilerGenerated]
	private readonly List<RebarGrade> GdtxtQ8aRIR = Enum.GetValues(typeof(RebarGrade)).Cast<RebarGrade>().ToList();

	private ConcreteGrade Le6xt6OTlgL = ConcreteGrade.B20;

	private RebarGrade VjVxtrlZ8ik = RebarGrade.CB400V;

	private RebarGrade nYFxtXrO8nW;

	private double fBnxt0FICT6 = 35.0;

	private double cY4xt28MFH1 = 2.0;

	private double zrKxtfrjhqj = 200.0;

	private int DVfxtIlMsCR = 2;

	private double nDwxtyqf4RS = 25.0;

	private string D7VxtSZObn2 = "Chọn dầm hoặc cột trong bảng kết quả để xem thuyết minh chi tiết.";

	private double mHmxtWsbnZw = 30.0;

	private double x2Kxt8Nyaop = 1.05;

	private double Pdkxt5KDG2N = 0.8;

	private double nRQxtub5bf0 = 2.5;

	private double PHvxt1NOJZY = 220.0;

	private string ej3xt74dPlw = "";

	private string n1oxtO6nVUW = "200, 220, 250, 300, 350, 400";

	private string oKoxtqmnWkd = "300, 350, 400, 450, 500, 550, 600, 700, 800";

	private string qIKxtglWhpH = "16, 18, 20, 22, 25";

	private string oXgxtaWXW8C = "6";

	private string WIJxtK3S5de = "220, 300, 350, 400, 450, 500, 600";

	private string J3BxtE1yJjW = "220, 300, 350, 400, 450, 500, 600";

	private string FNcxt4DLuuj = "16, 18, 20, 22, 25";

	private string mGnxtoNi2GT;

	private string dMOxtk0voo5;

	[CompilerGenerated]
	private readonly ObservableCollection<OtpgTFbh5GIQ3cxYWt7u> LeaxtApE2fs = new ObservableCollection<OtpgTFbh5GIQ3cxYWt7u>();

	[CompilerGenerated]
	private readonly ObservableCollection<G5LwLibwClHp9JRYuyVm> lDixtFR2bYW = new ObservableCollection<G5LwLibwClHp9JRYuyVm>();

	[CompilerGenerated]
	private readonly ObservableCollection<YUe0QabwZTcahqvG9Txh> dCExtYvI4uT = new ObservableCollection<YUe0QabwZTcahqvG9Txh>();

	[CompilerGenerated]
	private readonly ObservableCollection<YUe0QabwZTcahqvG9Txh> E1xxtdVvQqS = new ObservableCollection<YUe0QabwZTcahqvG9Txh>();

	private OtpgTFbh5GIQ3cxYWt7u EDXxtpV4mW6;

	private G5LwLibwClHp9JRYuyVm l6lxttXW7jN;

	private int OBixtzWgyoC;

	[CompilerGenerated]
	private readonly ObservableCollection<string> OctxzVkg2DE = new ObservableCollection<string>();

	private string Ph0xznMqnO8 = "Chua ket noi voi Robot Structural Analysis.";

	private string PsSxzs7f9vk = "";

	private string h9rxzHxDJFN = "San sang";

	private string qcWxzU5uHqK = "0%";

	private double rmkxzLRy94v;

	[CompilerGenerated]
	private readonly ICommand AcOxzCLBYf1;

	[CompilerGenerated]
	private readonly ICommand nZ5xzir3t47;

	[CompilerGenerated]
	private readonly ICommand Lx4xzeb1rsQ;

	[CompilerGenerated]
	private readonly ICommand nSLxzlVauWD;

	[CompilerGenerated]
	private readonly ICommand oPqxzMNeier;

	[CompilerGenerated]
	private readonly ICommand uLrxz9wnkaM;

	internal static object gv6ANr6Pb9DTRWM0TS6s;

	public bool IsOptimizeBeams
	{
		get
		{
			return JEWxtGSxw7d;
		}
		set
		{
			JEWxtGSxw7d = value;
			MsixtNNu1oL("IsOptimizeBeams");
		}
	}

	public bool IsOptimizeColumns
	{
		get
		{
			return LtpxthJcyEj;
		}
		set
		{
			LtpxthJcyEj = value;
			MsixtNNu1oL("IsOptimizeColumns");
		}
	}

	public List<ConcreteGrade> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return nkixtwmh7Xq;
		}
	}

	public List<RebarGrade> RebarGrades
	{
		[CompilerGenerated]
		get
		{
			return GdtxtQ8aRIR;
		}
	}

	public ConcreteGrade SelectedConcrete
	{
		get
		{
			return Le6xt6OTlgL;
		}
		set
		{
			Le6xt6OTlgL = value;
			MsixtNNu1oL("SelectedConcrete");
		}
	}

	public RebarGrade SelectedLongitudinalRebar
	{
		get
		{
			return VjVxtrlZ8ik;
		}
		set
		{
			VjVxtrlZ8ik = value;
			MsixtNNu1oL("SelectedLongitudinalRebar");
		}
	}

	public RebarGrade SelectedStirrupRebar
	{
		get
		{
			return nYFxtXrO8nW;
		}
		set
		{
			nYFxtXrO8nW = value;
			MsixtNNu1oL("SelectedStirrupRebar");
		}
	}

	public double CoverBeams
	{
		get
		{
			return fBnxt0FICT6;
		}
		set
		{
			fBnxt0FICT6 = value;
			MsixtNNu1oL("CoverBeams");
		}
	}

	public double MaxRebarRatioBeams
	{
		get
		{
			return cY4xt28MFH1;
		}
		set
		{
			cY4xt28MFH1 = value;
			MsixtNNu1oL("MaxRebarRatioBeams");
		}
	}

	public double MinBeamWidth
	{
		get
		{
			return zrKxtfrjhqj;
		}
		set
		{
			zrKxtfrjhqj = value;
			MsixtNNu1oL("MinBeamWidth");
		}
	}

	public int MaxBeamRebarLayers
	{
		get
		{
			return DVfxtIlMsCR;
		}
		set
		{
			DVfxtIlMsCR = value;
			MsixtNNu1oL("MaxBeamRebarLayers");
		}
	}

	public double MinRebarClearSpacing
	{
		get
		{
			return nDwxtyqf4RS;
		}
		set
		{
			nDwxtyqf4RS = value;
			MsixtNNu1oL("MinRebarClearSpacing");
		}
	}

	public string SelectedDetailText
	{
		get
		{
			return D7VxtSZObn2;
		}
		set
		{
			D7VxtSZObn2 = value;
			MsixtNNu1oL("SelectedDetailText");
		}
	}

	public double CoverColumns
	{
		get
		{
			return mHmxtWsbnZw;
		}
		set
		{
			mHmxtWsbnZw = value;
			MsixtNNu1oL("CoverColumns");
		}
	}

	public double TargetFsColumns
	{
		get
		{
			return x2Kxt8Nyaop;
		}
		set
		{
			x2Kxt8Nyaop = value;
			MsixtNNu1oL("TargetFsColumns");
		}
	}

	public double MinRebarRatioColumns
	{
		get
		{
			return Pdkxt5KDG2N;
		}
		set
		{
			Pdkxt5KDG2N = value;
			MsixtNNu1oL("MinRebarRatioColumns");
		}
	}

	public double MaxRebarRatioColumns
	{
		get
		{
			return nRQxtub5bf0;
		}
		set
		{
			nRQxtub5bf0 = value;
			MsixtNNu1oL("MaxRebarRatioColumns");
		}
	}

	public double MinColumnWidth
	{
		get
		{
			return PHvxt1NOJZY;
		}
		set
		{
			PHvxt1NOJZY = value;
			MsixtNNu1oL("MinColumnWidth");
		}
	}

	public string ExportPath
	{
		get
		{
			return ej3xt74dPlw;
		}
		set
		{
			ej3xt74dPlw = value;
			MsixtNNu1oL("ExportPath");
		}
	}

	public string BeamBListText
	{
		get
		{
			return n1oxtO6nVUW;
		}
		set
		{
			n1oxtO6nVUW = value;
			MsixtNNu1oL("BeamBListText");
		}
	}

	public string BeamHListText
	{
		get
		{
			return oKoxtqmnWkd;
		}
		set
		{
			oKoxtqmnWkd = value;
			MsixtNNu1oL("BeamHListText");
		}
	}

	public string BeamBarDiametersText
	{
		get
		{
			return qIKxtglWhpH;
		}
		set
		{
			qIKxtglWhpH = value;
			MsixtNNu1oL("BeamBarDiametersText");
		}
	}

	public string BeamStirrupDiameterText
	{
		get
		{
			return oXgxtaWXW8C;
		}
		set
		{
			oXgxtaWXW8C = value;
			MsixtNNu1oL("BeamStirrupDiameterText");
		}
	}

	public string ColumnBListText
	{
		get
		{
			return WIJxtK3S5de;
		}
		set
		{
			WIJxtK3S5de = value;
			MsixtNNu1oL("ColumnBListText");
		}
	}

	public string ColumnHListText
	{
		get
		{
			return J3BxtE1yJjW;
		}
		set
		{
			J3BxtE1yJjW = value;
			MsixtNNu1oL("ColumnHListText");
		}
	}

	public string ColumnBarDiametersText
	{
		get
		{
			return FNcxt4DLuuj;
		}
		set
		{
			FNcxt4DLuuj = value;
			MsixtNNu1oL("ColumnBarDiametersText");
		}
	}

	public string SelectedSlsTotalCombo
	{
		get
		{
			return mGnxtoNi2GT;
		}
		set
		{
			mGnxtoNi2GT = value;
			MsixtNNu1oL("SelectedSlsTotalCombo");
		}
	}

	public string SelectedSlsLongCombo
	{
		get
		{
			return dMOxtk0voo5;
		}
		set
		{
			dMOxtk0voo5 = value;
			MsixtNNu1oL("SelectedSlsLongCombo");
		}
	}

	public ObservableCollection<OtpgTFbh5GIQ3cxYWt7u> BeamResults
	{
		[CompilerGenerated]
		get
		{
			return LeaxtApE2fs;
		}
	}

	public ObservableCollection<G5LwLibwClHp9JRYuyVm> ColumnResults
	{
		[CompilerGenerated]
		get
		{
			return lDixtFR2bYW;
		}
	}

	public ObservableCollection<YUe0QabwZTcahqvG9Txh> BeamSectionsToOptimize
	{
		[CompilerGenerated]
		get
		{
			return dCExtYvI4uT;
		}
	}

	public ObservableCollection<YUe0QabwZTcahqvG9Txh> ColumnSectionsToOptimize
	{
		[CompilerGenerated]
		get
		{
			return E1xxtdVvQqS;
		}
	}

	public OtpgTFbh5GIQ3cxYWt7u SelectedBeam
	{
		get
		{
			return EDXxtpV4mW6;
		}
		set
		{
			EDXxtpV4mW6 = value;
			MsixtNNu1oL("SelectedBeam");
			if (EDXxtpV4mW6 != null)
			{
				tXBxpwHmk6Z(EDXxtpV4mW6.Name);
				SelectedDetailText = ((!string.IsNullOrEmpty(EDXxtpV4mW6.ThuyetMinhDetail)) ? EDXxtpV4mW6.ThuyetMinhDetail : "Không có dữ liệu thuyết minh cho dầm này.");
			}
		}
	}

	public G5LwLibwClHp9JRYuyVm SelectedColumn
	{
		get
		{
			return l6lxttXW7jN;
		}
		set
		{
			l6lxttXW7jN = value;
			MsixtNNu1oL("SelectedColumn");
			if (l6lxttXW7jN != null)
			{
				tXBxpwHmk6Z(l6lxttXW7jN.Name);
				SelectedDetailText = (string.IsNullOrEmpty(l6lxttXW7jN.ThuyetMinhDetail) ? "Không có dữ liệu thuyết minh cho cột này." : l6lxttXW7jN.ThuyetMinhDetail);
			}
		}
	}

	public int SelectedTabIndex
	{
		get
		{
			return OBixtzWgyoC;
		}
		set
		{
			OBixtzWgyoC = value;
			MsixtNNu1oL("SelectedTabIndex");
		}
	}

	public ObservableCollection<string> Combos
	{
		[CompilerGenerated]
		get
		{
			return OctxzVkg2DE;
		}
	}

	public string ConnectionStatusText
	{
		get
		{
			return Ph0xznMqnO8;
		}
		set
		{
			Ph0xznMqnO8 = value;
			MsixtNNu1oL("ConnectionStatusText");
		}
	}

	public string StatusLog
	{
		get
		{
			return PsSxzs7f9vk;
		}
		set
		{
			PsSxzs7f9vk = value;
			MsixtNNu1oL("StatusLog");
		}
	}

	public string ProgressText
	{
		get
		{
			return h9rxzHxDJFN;
		}
		set
		{
			h9rxzHxDJFN = value;
			MsixtNNu1oL("ProgressText");
		}
	}

	public string ProgressPercentText
	{
		get
		{
			return qcWxzU5uHqK;
		}
		set
		{
			qcWxzU5uHqK = value;
			MsixtNNu1oL("ProgressPercentText");
		}
	}

	public double ProgressValue
	{
		get
		{
			return rmkxzLRy94v;
		}
		set
		{
			rmkxzLRy94v = value;
			MsixtNNu1oL("ProgressValue");
		}
	}

	public ICommand ConnectRobotCommand
	{
		[CompilerGenerated]
		get
		{
			return AcOxzCLBYf1;
		}
	}

	public ICommand RefreshCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return nZ5xzir3t47;
		}
	}

	public ICommand RefreshBeamSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return Lx4xzeb1rsQ;
		}
	}

	public ICommand RefreshColumnSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return nSLxzlVauWD;
		}
	}

	public ICommand RunOptimizationCommand
	{
		[CompilerGenerated]
		get
		{
			return oPqxzMNeier;
		}
	}

	public ICommand BrowseExportPathCommand
	{
		[CompilerGenerated]
		get
		{
			return uLrxz9wnkaM;
		}
	}

	public event EventHandler RequestClose
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = aOtxtvrTDp2;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref aOtxtvrTDp2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = aOtxtvrTDp2;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref aOtxtvrTDp2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ToiUuHoaRobotViewModel()
	{
		WindowOwnerHelper.A2KnpjAn2gy();
		AcOxzCLBYf1 = new RelayCommand((object object_1) =>
		{
			mZVxpGj2XE3();
		});
		nZ5xzir3t47 = new RelayCommand((object object_1) =>
		{
			t6CxpQ5JLQ7();
		});
		Lx4xzeb1rsQ = new RelayCommand((object object_1) =>
		{
			GWyxp6dou07();
		});
		nSLxzlVauWD = new RelayCommand((object object_1) =>
		{
			WlKxprpgoE3();
		});
		oPqxzMNeier = new RelayCommand((object object_1) =>
		{
			X8gxp0aEmcr();
		}, (object object_1) => eqHxpXVVX3E());
		uLrxz9wnkaM = new RelayCommand((object object_1) =>
		{
			PRgxphVpW1h();
		});
		mZVxpGj2XE3();
	}

	private void Log(string message)
	{
		StatusLog += $"[{DateTime.Now:HH:mm:ss}] {message}\n";
	}

	private void fqrxpBsZJyU(double double_10, string string_14)
	{
		ProgressValue = double_10;
		ProgressPercentText = $"{Math.Round(double_10)}%";
		ProgressText = string_14;
		Dispatcher.CurrentDispatcher.Invoke((DispatcherPriority)4, (Delegate)(Action)(() =>
		{
		}));
	}

	private void mZVxpGj2XE3()
	{
		try
		{
			Log("Dang ket noi den Robot Structural Analysis...");
			uPCxtBfaNT4 = new RobotApplicationConnector();
			if (!uPCxtBfaNT4.Connect() || uPCxtBfaNT4.RobotApplication == null)
			{
				ConnectionStatusText = "Chua ket noi. Hay mo Robot Structural Analysis.";
				Log("Loi ket noi: " + uPCxtBfaNT4.LastError);
				return;
			}
			object object_ = uPCxtBfaNT4.JqKmsn4Fmp7(uPCxtBfaNT4.RobotApplication, "Project");
			string text = (string)uPCxtBfaNT4.JqKmsn4Fmp7(object_, "Name");
			ConnectionStatusText = "Da ket noi. Model: " + Path.GetFileName(text);
			Log("Da ket noi thanh cong den model Robot: " + text);
			if (string.IsNullOrEmpty(ExportPath) && !string.IsNullOrEmpty(text))
			{
				ExportPath = Path.GetDirectoryName(text);
			}
			t6CxpQ5JLQ7();
			GWyxp6dou07();
			WlKxprpgoE3();
		}
		catch (Exception ex)
		{
			ConnectionStatusText = "Chua ket noi. Hay mo Robot Structural Analysis.";
			Log("Loi ket noi: " + ex.Message);
		}
	}

	private void PRgxphVpW1h()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = "Chon thu muc luu bao cao (Bam vao file bat ky trong thu muc do de lay thu muc cha)",
			Filter = "Excel Files (*.xlsx)|*.xlsx",
			FileName = "LuuBaoCaoTaiDay.xlsx",
			InitialDirectory = (string.IsNullOrEmpty(ExportPath) ? "" : ExportPath)
		};
		if (saveFileDialog.ShowDialog() == true)
		{
			ExportPath = Path.GetDirectoryName(saveFileDialog.FileName);
		}
	}

	private void tXBxpwHmk6Z(string string_14)
	{
		if (uPCxtBfaNT4 == null || !uPCxtBfaNT4.IsConnected || string.IsNullOrEmpty(string_14))
		{
			return;
		}
		try
		{
			if (int.TryParse(string_14, out var result))
			{
				object object_ = uPCxtBfaNT4.JqKmsn4Fmp7(uPCxtBfaNT4.RobotApplication, "Project");
				object object_2 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Selections");
				object object_4 = uPCxtBfaNT4.m11msHmsXiX(object_3, "Get", new object[1] { (short)1 });
				uPCxtBfaNT4.m11msHmsXiX(object_4, "FromText", new object[1] { result.ToString() });
				Log($"Da select thanh ID {result} trong Robot.");
			}
		}
		catch (Exception ex)
		{
			Log("Loi khi select thanh trong Robot: " + ex.Message);
		}
	}

	private void t6CxpQ5JLQ7()
	{
		if (uPCxtBfaNT4 != null && uPCxtBfaNT4.IsConnected)
		{
			try
			{
				Combos.Clear();
				object object_ = uPCxtBfaNT4.JqKmsn4Fmp7(uPCxtBfaNT4.RobotApplication, "Project");
				object object_2 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "Structure");
				object object_3 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Cases");
				object object_4 = uPCxtBfaNT4.m11msHmsXiX(object_3, "GetAll", null);
				int num = (int)uPCxtBfaNT4.JqKmsn4Fmp7(object_4, "Count");
				for (int i = 1; i <= num; i++)
				{
					object object_5 = uPCxtBfaNT4.m11msHmsXiX(object_4, "Get", new object[1] { i });
					int value = (int)uPCxtBfaNT4.JqKmsn4Fmp7(object_5, "Number");
					string value2 = (string)uPCxtBfaNT4.JqKmsn4Fmp7(object_5, "Name");
					Combos.Add($"{value} - {value2}");
				}
				Log($"Da tai {Combos.Count} to hop tu Robot.");
				if (Combos.Count > 0)
				{
					if (string.IsNullOrEmpty(SelectedSlsTotalCombo))
					{
						SelectedSlsTotalCombo = Combos.FirstOrDefault((string c) => c.ToUpper().Contains("SLS") || c.ToUpper().Contains("TC") || c.ToUpper().Contains("TIEUCHUAN") || c.ToUpper().Contains("VONG"));
						if (string.IsNullOrEmpty(SelectedSlsTotalCombo))
						{
							SelectedSlsTotalCombo = Combos[0];
						}
					}
					if (string.IsNullOrEmpty(SelectedSlsLongCombo))
					{
						SelectedSlsLongCombo = Combos.FirstOrDefault((string c) => c.ToUpper().Contains("DH") || c.ToUpper().Contains("DAIHAN") || c.ToUpper().Contains("LONG"));
						if (string.IsNullOrEmpty(SelectedSlsLongCombo))
						{
							SelectedSlsLongCombo = Combos[0];
						}
					}
				}
				return;
			}
			catch (Exception ex)
			{
				Log("Loi khi tai combo: " + ex.Message);
				return;
			}
		}
		Log("Chua ket noi Robot. Vui long ket noi truoc.");
	}

	private void GWyxp6dou07()
	{
		if (uPCxtBfaNT4 == null || !uPCxtBfaNT4.IsConnected)
		{
			Log("Chua ket noi Robot. Khong the tai danh sach tiet dien.");
			return;
		}
		try
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				BeamSectionsToOptimize.Clear();
			}));
			object object_ = uPCxtBfaNT4.JqKmsn4Fmp7(uPCxtBfaNT4.RobotApplication, "Project");
			object object_2 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Bars");
			object object_4 = uPCxtBfaNT4.m11msHmsXiX(object_3, "GetAll", null);
			int num = (int)uPCxtBfaNT4.JqKmsn4Fmp7(object_4, "Count");
			object object_5 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Nodes");
			HashSet<string> hashSet = new HashSet<string>();
			for (int num2 = 1; num2 <= num; num2++)
			{
				object obj = uPCxtBfaNT4.m11msHmsXiX(object_4, "Get", new object[1] { num2 });
				if (obj == null)
				{
					continue;
				}
				object obj2 = uPCxtBfaNT4.m11msHmsXiX(obj, "GetLabel", new object[1] { (short)3 });
				if (obj2 != null)
				{
					string text = (string)uPCxtBfaNT4.JqKmsn4Fmp7(obj2, "Name");
					if (!string.IsNullOrEmpty(text))
					{
						try
						{
							int num3 = (int)uPCxtBfaNT4.JqKmsn4Fmp7(obj, "StartNode");
							int num4 = (int)uPCxtBfaNT4.JqKmsn4Fmp7(obj, "EndNode");
							object obj3 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Get", new object[1] { num3 });
							object obj4 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Get", new object[1] { num4 });
							if (obj3 != null && obj4 != null)
							{
								double num5 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj3, "Z"));
								double num6 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj4, "Z"));
								if (!(Math.Abs(num5 - num6) >= 0.1))
								{
									hashSet.Add(text);
								}
								Marshal.ReleaseComObject(obj3);
								Marshal.ReleaseComObject(obj4);
							}
						}
						catch
						{
						}
					}
				}
				Marshal.ReleaseComObject(obj);
			}
			List<string> lVobwDO7Hr5 = hashSet.OrderBy((string s) => s).ToList();
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				foreach (string item in lVobwDO7Hr5)
				{
					BeamSectionsToOptimize.Add(new YUe0QabwZTcahqvG9Txh
					{
						Name = item,
						IsSelected = true
					});
				}
			}));
			Log($"Da tai {lVobwDO7Hr5.Count} tiet dien dam tu Robot.");
		}
		catch (Exception ex)
		{
			Log("Loi khi tai danh sach tiet dien dam: " + ex.Message);
		}
	}

	private void WlKxprpgoE3()
	{
		if (uPCxtBfaNT4 == null || !uPCxtBfaNT4.IsConnected)
		{
			Log("Chua ket noi Robot. Khong the tai danh sach tiet dien cot.");
			return;
		}
		try
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				ColumnSectionsToOptimize.Clear();
			}));
			object object_ = uPCxtBfaNT4.JqKmsn4Fmp7(uPCxtBfaNT4.RobotApplication, "Project");
			object object_2 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Bars");
			object object_4 = uPCxtBfaNT4.m11msHmsXiX(object_3, "GetAll", null);
			int num = (int)uPCxtBfaNT4.JqKmsn4Fmp7(object_4, "Count");
			object object_5 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Nodes");
			HashSet<string> hashSet = new HashSet<string>();
			for (int num2 = 1; num2 <= num; num2++)
			{
				object obj = uPCxtBfaNT4.m11msHmsXiX(object_4, "Get", new object[1] { num2 });
				if (obj == null)
				{
					continue;
				}
				object obj2 = uPCxtBfaNT4.m11msHmsXiX(obj, "GetLabel", new object[1] { (short)3 });
				if (obj2 != null)
				{
					string text = (string)uPCxtBfaNT4.JqKmsn4Fmp7(obj2, "Name");
					if (!string.IsNullOrEmpty(text))
					{
						try
						{
							int num3 = (int)uPCxtBfaNT4.JqKmsn4Fmp7(obj, "StartNode");
							int num4 = (int)uPCxtBfaNT4.JqKmsn4Fmp7(obj, "EndNode");
							object obj3 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Get", new object[1] { num3 });
							object obj4 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Get", new object[1] { num4 });
							if (obj3 != null && obj4 != null)
							{
								double num5 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj3, "Z"));
								double num6 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj4, "Z"));
								if (!(Math.Abs(num5 - num6) < 0.1))
								{
									hashSet.Add(text);
								}
								Marshal.ReleaseComObject(obj3);
								Marshal.ReleaseComObject(obj4);
							}
						}
						catch
						{
						}
					}
				}
				Marshal.ReleaseComObject(obj);
			}
			List<string> ta0bwBbbX5F = hashSet.OrderBy((string s) => s).ToList();
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				foreach (string item in ta0bwBbbX5F)
				{
					ColumnSectionsToOptimize.Add(new YUe0QabwZTcahqvG9Txh
					{
						Name = item,
						IsSelected = true
					});
				}
			}));
			Log($"Da tai {ta0bwBbbX5F.Count} tiet dien cot tu Robot.");
		}
		catch (Exception ex)
		{
			Log("Loi khi tai danh sach tiet dien cot: " + ex.Message);
		}
	}

	private bool eqHxpXVVX3E()
	{
		if (uPCxtBfaNT4 == null || !uPCxtBfaNT4.IsConnected)
		{
			return false;
		}
		if (IsOptimizeBeams)
		{
			return true;
		}
		return IsOptimizeColumns;
	}

	private void X8gxp0aEmcr()
	{
		List<string> list = new List<string>();
		foreach (Window window in Application.Current.Windows)
		{
			if (!(window is ToiUuHoaRobotWindow toiUuHoaRobotWindow) || !(toiUuHoaRobotWindow.FindName("ComboListBox") is ListBox listBox))
			{
				continue;
			}
			foreach (object selectedItem in listBox.SelectedItems)
			{
				list.Add(selectedItem.ToString());
			}
		}
		if (list.Count == 0)
		{
			list = Combos.Where((string c) => c.Contains("CB") || c.Contains("ULS") || c.Contains("UCOMBO") || c.Contains("TH")).ToList();
			if (list.Count == 0 && Combos.Count > 0)
			{
				list = Combos.Take(3).ToList();
			}
		}
		if (list.Count == 0)
		{
			MessageBox.Show("Vui long chon it nhat 1 to hop de tinh toan!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			Log("Loi: Khong co to hop nao duoc chon de tinh toan.");
			return;
		}
		Log("Bat dau qua trinh toi uu hoa. Cac to hop su dung: " + string.Join(", ", list));
		try
		{
			if (uPCxtBfaNT4 != null && uPCxtBfaNT4.RobotApplication != null)
			{
				try
				{
					uPCxtBfaNT4.H6UmssOJ9vK(uPCxtBfaNT4.RobotApplication, "Interactive", false);
				}
				catch
				{
				}
			}
			List<double> list_ = DWUxpObTvbu(BeamBListText, 200.0);
			List<double> list2 = DWUxpObTvbu(BeamHListText, 300.0);
			List<double> list_2 = DWUxpObTvbu(ColumnBListText, 220.0);
			List<double> list3 = DWUxpObTvbu(ColumnHListText, 220.0);
			ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(SelectedConcrete);
			RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(SelectedLongitudinalRebar);
			RebarProperties b05F6bjIu0jYBC0XB7u4 = MaterialPropertyTables.yBfjIkkTI0I(SelectedStirrupRebar);
			double rb = concrete.Rb;
			double rbn = concrete.Rbn;
			double rbtSer = concrete.RbtSer;
			double eb = concrete.Eb;
			double es = b05F6bjIu0jYBC0XB7u3.Es;
			double rs = b05F6bjIu0jYBC0XB7u3.Rs;
			double rsc = b05F6bjIu0jYBC0XB7u3.Rsc;
			double phiCreep = concrete.PhiCreep;
			List<(string, double)> list4 = JeTxp2bAahl();
			Log($"Da doc {list4.Count} tang tu Robot.");
			Dictionary<string, string> dictionary = puNxpIFTXDZ();
			Log($"Da ghi nhan tiet dien ban dau cua {dictionary.Count} phan tu.");
			string string_ = PR5xpyEbGGT();
			List<QK1cClbhL27bAku7P5bD> list5 = new List<QK1cClbhL27bAku7P5bD>();
			if (IsOptimizeBeams)
			{
				list5 = F8fxpSGcUnM(list4);
				Log($"Phan tich va gom thanh cong {list5.Count} nhom dam dong truc.");
			}
			List<k4aF6dbh92eDbGju8bx7> list6 = new List<k4aF6dbh92eDbGju8bx7>();
			if (IsOptimizeColumns)
			{
				list6 = IWYxpW907Si(list4);
				Log($"Phat hien {list6.Count} thanh cot dung trong model.");
			}
			bool flag = false;
			bool flag2 = false;
			object object_ = uPCxtBfaNT4.JqKmsn4Fmp7(uPCxtBfaNT4.RobotApplication, "Project");
			object object_2 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Labels");
			for (int num = 1; num <= 5; num++)
			{
				Log($"\n=== VONG LAP TOI UU HOA THU {num}/5 ===");
				fqrxpBsZJyU(10 + num * 10, $"Chay vong lap toi uu {num}...");
				Log("Dang chay phan tich noi luc Robot (Calculate)...");
				object object_4 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "CalcEngine");
				uPCxtBfaNT4.m11msHmsXiX(object_4, "Calculate", null);
				Log("Chay phan tich noi luc hoan tat.");
				uPCxtBfaNT4.m11msHmsXiX(object_, "Unlock", null);
				flag = false;
				flag2 = false;
				Dictionary<int, (double, double, bool)> dictionary2 = new Dictionary<int, (double, double, bool)>();
				if (IsOptimizeBeams && list5.Count > 0)
				{
					Log("Dang tinh toan toi uu tiet dien cho tung nhom dam...");
					for (int num2 = 0; num2 < list5.Count; num2++)
					{
						QK1cClbhL27bAku7P5bD qK1cClbhL27bAku7P5bD = list5[num2];
						List<(double, double, bool)> list7 = new List<(double, double, bool)>();
						foreach (AGHXd7bGYSbL2JY2C2Xl item20 in qK1cClbhL27bAku7P5bD.Items)
						{
							WsExpqTySlp(item20.SectionName, out var double_, out var double_2);
							double_ = wp4xpaaRB2G(double_, list_);
							double_2 = wp4xpaaRB2G(double_2, list2);
							BeamForces beamForces = LH1xp8w0y46(item20.Name, list);
							if (beamForces.Left.Count == 0 || beamForces.Span.Count == 0 || beamForces.Right.Count == 0)
							{
								list7.Add((double_, double_2, false));
								continue;
							}
							double num3 = beamForces.Left.Max((FdaUhWbh3TucAEMKQCt5 f) => Math.Abs(f.M));
							double num4 = beamForces.Span.Max((FdaUhWbh3TucAEMKQCt5 f) => Math.Abs(f.M));
							double num5 = beamForces.Right.Max((FdaUhWbh3TucAEMKQCt5 f) => Math.Abs(f.M));
							double double_3 = Math.Max(beamForces.Left.Max((FdaUhWbh3TucAEMKQCt5 f) => Math.Abs(f.Q)), beamForces.Right.Max((FdaUhWbh3TucAEMKQCt5 f) => Math.Abs(f.Q)));
							double num6 = TabxpKc0Ogf(double_ / 1000.0, double_2 / 1000.0, num3, rs * 1000.0, rb * 1000.0);
							double num7 = TabxpKc0Ogf(double_ / 1000.0, double_2 / 1000.0, num4, rs * 1000.0, rb * 1000.0);
							double num8 = TabxpKc0Ogf(double_ / 1000.0, double_2 / 1000.0, num5, rs * 1000.0, rb * 1000.0);
							if (!(num6 < 900.0) || num7 >= 900.0 || num8 >= 900.0)
							{
								np9xpkt9SCh(double_, double_2, bool_1: true, CoverBeams, list_, list2, out var double_4, out var double_5);
								list7.Add((double_4, double_5, true));
								continue;
							}
							double num9 = num3 / 1.15;
							double double_6 = num9 * 0.75;
							double num10 = num4 / 1.15;
							double num11 = num10 * 0.75;
							double num12 = num5 / 1.15;
							double double_7 = num12 * 0.75;
							if (!string.IsNullOrEmpty(SelectedSlsTotalCombo))
							{
								(num9, num10, num12) = nJZxp5xG1Wp(item20.Name, SelectedSlsTotalCombo);
							}
							if (!string.IsNullOrEmpty(SelectedSlsLongCombo))
							{
								(double_6, num11, double_7) = nJZxp5xG1Wp(item20.Name, SelectedSlsLongCombo);
							}
							double double_8 = o5Xxpdblp34(double_, double_2, num6, 0.0, num9, double_6, rbtSer, eb, es, rbn, phiCreep, item20.Length);
							double double_9 = o5Xxpdblp34(double_, double_2, num7, 0.0, num10, num11, rbtSer, eb, es, rbn, phiCreep, item20.Length);
							double double_10 = o5Xxpdblp34(double_, double_2, num8, 0.0, num12, double_7, rbtSer, eb, es, rbn, phiCreep, item20.Length);
							(double, double, string) tuple3 = w4cxtnq61Bh(double_, double_2, double_8);
							double item = tuple3.Item1;
							double item2 = tuple3.Item2;
							string item3 = tuple3.Item3;
							(double, double, string) tuple4 = w4cxtnq61Bh(double_, double_2, double_9);
							double item4 = tuple4.Item1;
							double item5 = tuple4.Item2;
							string item6 = tuple4.Item3;
							(double, double, string) tuple5 = w4cxtnq61Bh(double_, double_2, double_10);
							double item7 = tuple5.Item1;
							double item8 = tuple5.Item2;
							string item9 = tuple5.Item3;
							double item10 = iJextHvVNa3(double_ / 1000.0, double_2 / 1000.0, double_3, b05F6bjIu0jYBC0XB7u4.Rsw, rb).Item1;
							bool num13 = item3 == "OverLimit" || item6 == "OverLimit" || item9 == "OverLimit";
							bool flag3 = item10 == 999.0;
							bool flag4 = false;
							if (!num13)
							{
								double double_11 = rb0xpobRpRJ(item3);
								double double_12 = rb0xpobRpRJ(item6);
								double double_13 = rb0xpobRpRJ(item9);
								bool item11 = hA7xptNA3gE(double_, double_2, item, 0.0, num9, double_6, rbtSer, eb, es, rbn, phiCreep, double_11, CoverBeams).Item1;
								bool item12 = hA7xptNA3gE(double_, double_2, item4, 0.0, num10, num11, rbtSer, eb, es, rbn, phiCreep, double_12, CoverBeams).Item1;
								bool item13 = hA7xptNA3gE(double_, double_2, item7, 0.0, num12, double_7, rbtSer, eb, es, rbn, phiCreep, double_13, CoverBeams).Item1;
								flag4 = item11 & item12 & item13;
							}
							bool flag5 = false;
							if (!num13)
							{
								flag5 = uTOxtVNCyRC(double_, double_2, item4, num10, num11, eb, es, rbtSer, phiCreep, item20.Length, CoverBeams).Item1;
							}
							bool flag6 = false;
							if (!num13)
							{
								double num14 = iJBxp4CwlJl(double_, double_2, item, b05F6bjIu0jYBC0XB7u3.Rs, rb, b05F6bjIu0jYBC0XB7u3.Es);
								double num15 = iJBxp4CwlJl(double_, double_2, item4, b05F6bjIu0jYBC0XB7u3.Rs, rb, b05F6bjIu0jYBC0XB7u3.Es);
								double num16 = iJBxp4CwlJl(double_, double_2, item7, b05F6bjIu0jYBC0XB7u3.Rs, rb, b05F6bjIu0jYBC0XB7u3.Es);
								flag6 = !(num3 > num14 + 0.1) && num4 <= num15 + 0.1 && num5 <= num16 + 0.1;
							}
							bool flag7 = (num13 | flag3) || !flag4 || !flag5 || !flag6;
							double double_14 = double_;
							double double_15 = double_2;
							if (!flag7)
							{
								if (!(item2 >= 0.006) && item5 < 0.006 && item8 < 0.006)
								{
									double num17 = nKwxpgKxc3C(double_2, list2, "decrease");
									if (!(num17 >= double_2) && num17 >= 300.0)
									{
										double_15 = num17;
									}
								}
							}
							else
							{
								np9xpkt9SCh(double_, double_2, bool_1: true, CoverBeams, list_, list2, out double_14, out double_15);
							}
							list7.Add((double_14, double_15, flag7));
						}
						if (list7.Count > 0)
						{
							double item14 = list7.Max(((double b, double h, bool unsafeState) x) => x.b);
							double item15 = list7.Max(((double b, double h, bool unsafeState) x) => x.h);
							bool item16 = list7.Any(((double b, double h, bool unsafeState) x) => x.unsafeState);
							dictionary2[num2] = (item14, item15, item16);
						}
					}
				}
				Dictionary<string, (double, double, double, string, double, double, double)> dictionary3 = new Dictionary<string, (double, double, double, string, double, double, double)>();
				if (IsOptimizeColumns && list6.Count > 0)
				{
					Log("Dang tinh toan toi uu tiet dien cho tung cot...");
					foreach (k4aF6dbh92eDbGju8bx7 item21 in list6)
					{
						WsExpqTySlp(item21.SectionName, out var double_16, out var double_17);
						double num18 = double_16;
						double num19 = double_17;
						double_16 = wp4xpaaRB2G(double_16, list_2);
						double_17 = wp4xpaaRB2G(double_17, list3);
						List<UYadBSbhbcOP2e2BjjEJ> list8 = QVoxpu207I0(item21.Name, list);
						if (list8.Count == 0)
						{
							continue;
						}
						(double, double, string, double) tuple6 = e29xt9m8k2n(double_16, double_17, list8, item21.Length, 0.7, 0.7, 0.0, 0.0, rb, es, rs, rsc, eb);
						double item17 = tuple6.Item2;
						string item18 = tuple6.Item3;
						double item19 = tuple6.Item4;
						double double_18 = double_16;
						double double_19 = double_17;
						string text = null;
						if (!(item18 == "OverLimit") && item19 >= TargetFsColumns)
						{
							if (item19 > 2.0 && item17 < MinRebarRatioColumns / 100.0)
							{
								text = "decrease";
							}
						}
						else
						{
							text = "increase";
						}
						if (text != null)
						{
							EbmxtxyHJbo(double_16, double_17, text, list_2, list3, out double_18, out double_19);
						}
						if (double_18 != num18 || double_19 != num19)
						{
							dictionary3[item21.Name] = (double_18, double_19, item19, item18, item17, num18, num19);
						}
					}
				}
				bool flag8 = false;
				if (IsOptimizeBeams)
				{
					foreach (KeyValuePair<int, (double, double, bool)> item22 in dictionary2)
					{
						QK1cClbhL27bAku7P5bD qK1cClbhL27bAku7P5bD2 = list5[item22.Key];
						(double, double, bool) value = item22.Value;
						foreach (AGHXd7bGYSbL2JY2C2Xl item23 in qK1cClbhL27bAku7P5bD2.Items)
						{
							WsExpqTySlp(item23.SectionName, out var double_20, out var double_21);
							if (value.Item1 != double_20 || value.Item2 != double_21)
							{
								flag8 = true;
								flag = true;
								break;
							}
						}
						if (flag8)
						{
							break;
						}
					}
				}
				if (IsOptimizeColumns && dictionary3.Count > 0)
				{
					flag8 = true;
					flag2 = true;
				}
				if (flag8)
				{
					object object_5 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Bars");
					if (flag)
					{
						int num20 = 0;
						foreach (KeyValuePair<int, (double, double, bool)> item24 in dictionary2)
						{
							QK1cClbhL27bAku7P5bD qK1cClbhL27bAku7P5bD3 = list5[item24.Key];
							(double, double, bool) value2 = item24.Value;
							foreach (AGHXd7bGYSbL2JY2C2Xl item25 in qK1cClbhL27bAku7P5bD3.Items)
							{
								WsExpqTySlp(item25.SectionName, out var double_22, out var double_23);
								if (value2.Item1 == double_22 && value2.Item2 == double_23)
								{
									continue;
								}
								string text2 = $"D{(int)value2.Item1}x{(int)value2.Item2}";
								cLCxp198tOu(text2, value2.Item1, value2.Item2, object_3, string_);
								if (int.TryParse(item25.Name, out var result))
								{
									object obj2 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Get", new object[1] { result });
									if (obj2 != null)
									{
										uPCxtBfaNT4.m11msHmsXiX(obj2, "SetLabel", new object[2]
										{
											(short)3,
											text2
										});
										Marshal.ReleaseComObject(obj2);
									}
								}
								item25.SectionName = text2;
								num20++;
								Log($"  -> Dam {item25.Name} ({item25.Label}) [Truc {qK1cClbhL27bAku7P5bD3.GroupLabel}]: D{(int)double_22}x{(int)double_23} -> {text2}");
							}
						}
						Log($"Da cap nhat tiet dien cho {num20} thanh dam.");
					}
					if (flag2)
					{
						int num21 = 0;
						foreach (KeyValuePair<string, (double, double, double, string, double, double, double)> item26 in dictionary3)
						{
							string xpUbwwTJxRe = item26.Key;
							(double, double, double, string, double, double, double) value3 = item26.Value;
							string text3 = $"C{(int)value3.Item1}x{(int)value3.Item2}";
							cLCxp198tOu(text3, value3.Item1, value3.Item2, object_3, string_);
							if (int.TryParse(xpUbwwTJxRe, out var result2))
							{
								object obj3 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Get", new object[1] { result2 });
								if (obj3 != null)
								{
									uPCxtBfaNT4.m11msHmsXiX(obj3, "SetLabel", new object[2]
									{
										(short)3,
										text3
									});
									Marshal.ReleaseComObject(obj3);
								}
							}
							k4aF6dbh92eDbGju8bx7 k4aF6dbh92eDbGju8bx8 = list6.FirstOrDefault((k4aF6dbh92eDbGju8bx7 c) => c.Name == xpUbwwTJxRe);
							if (k4aF6dbh92eDbGju8bx8 != null)
							{
								k4aF6dbh92eDbGju8bx8.SectionName = text3;
							}
							num21++;
							Log($"  -> Cot {xpUbwwTJxRe}: C{(int)value3.Item6}x{(int)value3.Item7} -> {text3} (FS={value3.Item3:F2}, Thep={value3.Item4}, mu={value3.Item5 * 100.0:F2}%)");
						}
						Log($"Da cap nhat tiet dien cho {num21} thanh cot.");
					}
				}
				if (!flag8)
				{
					Log($"\nSUCCESS: Mo hinh da hoi tu va dat trang thai toi uu tiet dien sau {num} vong lap!");
					break;
				}
			}
			Log("\nDang chay phan tich cuoi de cap nhat noi luc va xuat bao cao Excel...");
			fqrxpBsZJyU(80.0, "Sinh bao cao Excel...");
			object object_6 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "CalcEngine");
			uPCxtBfaNT4.m11msHmsXiX(object_6, "Calculate", null);
			if (IsOptimizeBeams && list5.Count > 0)
			{
				jRbxtmpTi1e(list5, list, dictionary, rb, rbn, rbtSer, eb, es, rs, phiCreep);
			}
			if (IsOptimizeColumns && list6.Count > 0)
			{
				UtmxtjFGQly(list6, list, dictionary, rb, es, rs, rsc, eb);
			}
			if (uPCxtBfaNT4 != null && uPCxtBfaNT4.RobotApplication != null)
			{
				try
				{
					uPCxtBfaNT4.H6UmssOJ9vK(uPCxtBfaNT4.RobotApplication, "Interactive", true);
				}
				catch
				{
				}
			}
			fqrxpBsZJyU(100.0, "Hoan tat!");
			Log("SUCCESS: Hoan tat toan bo qua trinh thiet ke toi uu!");
			SelectedTabIndex = 1;
			MessageBox.Show("Hoan tat qua trinh toi uu hoa va xuat thuyet minh Excel!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			if (uPCxtBfaNT4 != null && uPCxtBfaNT4.RobotApplication != null)
			{
				try
				{
					uPCxtBfaNT4.H6UmssOJ9vK(uPCxtBfaNT4.RobotApplication, "Interactive", true);
				}
				catch
				{
				}
			}
			Log("Loi nghiem trong: " + ex.Message);
			MessageBox.Show("Loi trong qua trinh chay: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private List<(string, double)> JeTxp2bAahl()
	{
		List<(string, double)> list = new List<(string, double)>();
		try
		{
			object object_ = uPCxtBfaNT4.JqKmsn4Fmp7(uPCxtBfaNT4.RobotApplication, "Project");
			object object_2 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Storeys");
			int num = (int)uPCxtBfaNT4.JqKmsn4Fmp7(object_3, "Count");
			for (int i = 1; i <= num; i++)
			{
				object object_4 = uPCxtBfaNT4.m11msHmsXiX(object_3, "Get", new object[1] { i });
				string item = (string)uPCxtBfaNT4.JqKmsn4Fmp7(object_4, "Name");
				try
				{
					double num2 = (double)uPCxtBfaNT4.JqKmsn4Fmp7(object_4, "Level");
					double num3 = (double)uPCxtBfaNT4.JqKmsn4Fmp7(object_4, "Height");
					list.Add((item, num2 + num3));
				}
				catch
				{
					try
					{
						list.Add((item, (double)uPCxtBfaNT4.JqKmsn4Fmp7(object_4, "Elevation")));
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("Loi doc he tang: " + ex.Message);
		}
		return list.OrderBy(((string name, double z) x) => x.z).ToList();
	}

	private string B17xpfeqZDT(double double_10, List<(string, double)> list_2)
	{
		if (list_2.Count != 0)
		{
			double num = 0.001;
			if (double_10 > list_2[0].Item2 + num)
			{
				if (double_10 <= list_2[list_2.Count - 1].Item2 + num)
				{
					for (int i = 1; i < list_2.Count; i++)
					{
						double item = list_2[i - 1].Item2;
						double item2 = list_2[i].Item2;
						if (!(double_10 <= item + num) && double_10 <= item2 + num)
						{
							return list_2[i].Item1;
						}
					}
					return list_2[list_2.Count - 1].Item1;
				}
				return list_2[list_2.Count - 1].Item1;
			}
			return list_2[0].Item1;
		}
		return "TRET";
	}

	private Dictionary<string, string> puNxpIFTXDZ()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		try
		{
			object object_ = uPCxtBfaNT4.JqKmsn4Fmp7(uPCxtBfaNT4.RobotApplication, "Project");
			object object_2 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Bars");
			object object_4 = uPCxtBfaNT4.m11msHmsXiX(object_3, "GetAll", null);
			int num = (int)uPCxtBfaNT4.JqKmsn4Fmp7(object_4, "Count");
			for (int i = 1; i <= num; i++)
			{
				object obj = uPCxtBfaNT4.m11msHmsXiX(object_4, "Get", new object[1] { i });
				if (obj == null)
				{
					continue;
				}
				int num2 = (int)uPCxtBfaNT4.JqKmsn4Fmp7(obj, "Number");
				object obj2 = uPCxtBfaNT4.m11msHmsXiX(obj, "GetLabel", new object[1] { (short)3 });
				if (obj2 != null)
				{
					string value = (string)uPCxtBfaNT4.JqKmsn4Fmp7(obj2, "Name");
					if (!string.IsNullOrEmpty(value))
					{
						dictionary[num2.ToString()] = value;
					}
				}
				Marshal.ReleaseComObject(obj);
			}
		}
		catch (Exception ex)
		{
			Log("Loi doc tiet dien ban dau: " + ex.Message);
		}
		return dictionary;
	}

	private string PR5xpyEbGGT()
	{
		return "B20";
	}

	private List<QK1cClbhL27bAku7P5bD> F8fxpSGcUnM(List<(string, double)> list_2)
	{
		List<AGHXd7bGYSbL2JY2C2Xl> list = new List<AGHXd7bGYSbL2JY2C2Xl>();
		try
		{
			object object_ = uPCxtBfaNT4.JqKmsn4Fmp7(uPCxtBfaNT4.RobotApplication, "Project");
			object object_2 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Bars");
			object object_4 = uPCxtBfaNT4.m11msHmsXiX(object_3, "GetAll", null);
			int num = (int)uPCxtBfaNT4.JqKmsn4Fmp7(object_4, "Count");
			object object_5 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Nodes");
			for (int i = 1; i <= num; i++)
			{
				object obj = uPCxtBfaNT4.m11msHmsXiX(object_4, "Get", new object[1] { i });
				if (obj == null)
				{
					continue;
				}
				int num2 = (int)uPCxtBfaNT4.JqKmsn4Fmp7(obj, "Number");
				object obj2 = uPCxtBfaNT4.m11msHmsXiX(obj, "GetLabel", new object[1] { (short)3 });
				if (obj2 != null)
				{
					string KKSbw6X5Lhb = (string)uPCxtBfaNT4.JqKmsn4Fmp7(obj2, "Name");
					if (!string.IsNullOrEmpty(KKSbw6X5Lhb))
					{
						int num3 = (int)uPCxtBfaNT4.JqKmsn4Fmp7(obj, "StartNode");
						int num4 = (int)uPCxtBfaNT4.JqKmsn4Fmp7(obj, "EndNode");
						object obj3 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Get", new object[1] { num3 });
						object obj4 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Get", new object[1] { num4 });
						if (obj3 == null || obj4 == null)
						{
							Marshal.ReleaseComObject(obj);
							continue;
						}
						double num5 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj3, "X"));
						double num6 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj3, "Y"));
						double num7 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj3, "Z"));
						double num8 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj4, "X"));
						double num9 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj4, "Y"));
						double num10 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj4, "Z"));
						if (!(Math.Abs(num7 - num10) >= 0.1))
						{
							YUe0QabwZTcahqvG9Txh yUe0QabwZTcahqvG9Txh = BeamSectionsToOptimize.FirstOrDefault((YUe0QabwZTcahqvG9Txh s) => s.Name == KKSbw6X5Lhb);
							if (yUe0QabwZTcahqvG9Txh != null && !yUe0QabwZTcahqvG9Txh.IsSelected)
							{
								Marshal.ReleaseComObject(obj3);
								Marshal.ReleaseComObject(obj4);
								Marshal.ReleaseComObject(obj);
								continue;
							}
							double num11 = Math.Sqrt(Math.Pow(num8 - num5, 2.0) + Math.Pow(num9 - num6, 2.0));
							double value = num8 - num5;
							double value2 = num9 - num6;
							string text = "X";
							double num12 = 0.0;
							double num13 = 0.0;
							if (Math.Abs(value) <= Math.Abs(value2))
							{
								text = "Y";
								num12 = (num5 + num8) / 2.0;
								num13 = (num6 + num9) / 2.0;
							}
							else
							{
								text = "X";
								num12 = (num6 + num9) / 2.0;
								num13 = (num5 + num8) / 2.0;
							}
							double num14 = (num7 + num10) / 2.0;
							string storey = B17xpfeqZDT(num14, list_2);
							string label = ((string)uPCxtBfaNT4.JqKmsn4Fmp7(obj, "Name")) ?? num2.ToString();
							list.Add(new AGHXd7bGYSbL2JY2C2Xl
							{
								Name = num2.ToString(),
								Label = label,
								SectionName = KKSbw6X5Lhb,
								Length = num11 * 1000.0,
								Direction = text,
								AxisCoord = num12,
								SpanCoord = num13,
								Storey = storey,
								ZMid = num14
							});
						}
						Marshal.ReleaseComObject(obj3);
						Marshal.ReleaseComObject(obj4);
						Marshal.ReleaseComObject(obj);
					}
					else
					{
						Marshal.ReleaseComObject(obj);
					}
				}
				else
				{
					Marshal.ReleaseComObject(obj);
				}
			}
		}
		catch (Exception ex)
		{
			Log("Loi khi gom nhom dam: " + ex.Message);
		}
		List<QK1cClbhL27bAku7P5bD> list2 = new List<QK1cClbhL27bAku7P5bD>();
		foreach (AGHXd7bGYSbL2JY2C2Xl item in list)
		{
			QK1cClbhL27bAku7P5bD qK1cClbhL27bAku7P5bD = null;
			foreach (QK1cClbhL27bAku7P5bD item2 in list2)
			{
				if (item2.Storey == item.Storey && item2.Direction == item.Direction && !(Math.Abs(item2.AxisCoordMean - item.AxisCoord) >= 0.2))
				{
					qK1cClbhL27bAku7P5bD = item2;
					break;
				}
			}
			if (qK1cClbhL27bAku7P5bD == null)
			{
				list2.Add(new QK1cClbhL27bAku7P5bD
				{
					Storey = item.Storey,
					Direction = item.Direction,
					AxisCoordMean = item.AxisCoord,
					Items = new List<AGHXd7bGYSbL2JY2C2Xl> { item }
				});
			}
			else
			{
				qK1cClbhL27bAku7P5bD.Items.Add(item);
				qK1cClbhL27bAku7P5bD.AxisCoordMean = qK1cClbhL27bAku7P5bD.Items.Average((AGHXd7bGYSbL2JY2C2Xl item) => item.AxisCoord);
			}
		}
		foreach (QK1cClbhL27bAku7P5bD item3 in list2)
		{
			item3.Items = item3.Items.OrderBy((AGHXd7bGYSbL2JY2C2Xl item) => item.SpanCoord).ToList();
			string value3 = ((!(item3.Direction == "X")) ? "X" : "Y");
			item3.GroupLabel = $"Truc {value3}={item3.AxisCoordMean:F2}m";
		}
		return list2;
	}

	private List<k4aF6dbh92eDbGju8bx7> IWYxpW907Si(List<(string, double)> list_2)
	{
		List<k4aF6dbh92eDbGju8bx7> list = new List<k4aF6dbh92eDbGju8bx7>();
		try
		{
			object object_ = uPCxtBfaNT4.JqKmsn4Fmp7(uPCxtBfaNT4.RobotApplication, "Project");
			object object_2 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Bars");
			object object_4 = uPCxtBfaNT4.m11msHmsXiX(object_3, "GetAll", null);
			int num = (int)uPCxtBfaNT4.JqKmsn4Fmp7(object_4, "Count");
			object object_5 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Nodes");
			for (int i = 1; i <= num; i++)
			{
				object obj = uPCxtBfaNT4.m11msHmsXiX(object_4, "Get", new object[1] { i });
				if (obj == null)
				{
					continue;
				}
				int num2 = (int)uPCxtBfaNT4.JqKmsn4Fmp7(obj, "Number");
				object obj2 = uPCxtBfaNT4.m11msHmsXiX(obj, "GetLabel", new object[1] { (short)3 });
				if (obj2 != null)
				{
					string RS2bwX47SZd = (string)uPCxtBfaNT4.JqKmsn4Fmp7(obj2, "Name");
					if (!string.IsNullOrEmpty(RS2bwX47SZd))
					{
						int num3 = (int)uPCxtBfaNT4.JqKmsn4Fmp7(obj, "StartNode");
						int num4 = (int)uPCxtBfaNT4.JqKmsn4Fmp7(obj, "EndNode");
						object obj3 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Get", new object[1] { num3 });
						object obj4 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Get", new object[1] { num4 });
						if (obj3 == null || obj4 == null)
						{
							Marshal.ReleaseComObject(obj);
							continue;
						}
						Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj3, "X"));
						Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj3, "Y"));
						double num5 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj3, "Z"));
						Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj4, "X"));
						Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj4, "Y"));
						double num6 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj4, "Z"));
						if (!(Math.Abs(num5 - num6) < 0.1))
						{
							YUe0QabwZTcahqvG9Txh yUe0QabwZTcahqvG9Txh = ColumnSectionsToOptimize.FirstOrDefault((YUe0QabwZTcahqvG9Txh s) => s.Name == RS2bwX47SZd);
							if (yUe0QabwZTcahqvG9Txh != null && !yUe0QabwZTcahqvG9Txh.IsSelected)
							{
								Marshal.ReleaseComObject(obj3);
								Marshal.ReleaseComObject(obj4);
								Marshal.ReleaseComObject(obj);
								continue;
							}
							double num7 = Math.Abs(num5 - num6);
							double num8 = (num5 + num6) / 2.0;
							string storey = B17xpfeqZDT(num8, list_2);
							string label = ((string)uPCxtBfaNT4.JqKmsn4Fmp7(obj, "Name")) ?? num2.ToString();
							list.Add(new k4aF6dbh92eDbGju8bx7
							{
								Name = num2.ToString(),
								Label = label,
								SectionName = RS2bwX47SZd,
								Length = num7 * 1000.0,
								Storey = storey,
								ZMid = num8
							});
						}
						Marshal.ReleaseComObject(obj3);
						Marshal.ReleaseComObject(obj4);
						Marshal.ReleaseComObject(obj);
					}
					else
					{
						Marshal.ReleaseComObject(obj);
					}
				}
				else
				{
					Marshal.ReleaseComObject(obj);
				}
			}
		}
		catch (Exception ex)
		{
			Log("Loi tim cot: " + ex.Message);
		}
		return list;
	}

	private BeamForces LH1xp8w0y46(string string_14, List<string> list_2)
	{
		BeamForces beamForces = new BeamForces();
		if (string.IsNullOrEmpty(string_14) || !int.TryParse(string_14, out var result))
		{
			return beamForces;
		}
		try
		{
			object object_ = uPCxtBfaNT4.JqKmsn4Fmp7(uPCxtBfaNT4.RobotApplication, "Project");
			object object_2 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Results");
			object object_4 = uPCxtBfaNT4.JqKmsn4Fmp7(object_3, "Bars");
			object object_5 = uPCxtBfaNT4.JqKmsn4Fmp7(object_4, "Forces");
			foreach (string item in list_2)
			{
				int num = E5nxp7QE23o(item);
				if (num > 0)
				{
					object obj = uPCxtBfaNT4.m11msHmsXiX(object_5, "Value", new object[3] { result, num, 0.0 });
					object obj2 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Value", new object[3] { result, num, 0.5 });
					object obj3 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Value", new object[3] { result, num, 1.0 });
					if (obj != null)
					{
						double m = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj, "MY")) / 1000.0;
						double q = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj, "FZ")) / 1000.0;
						beamForces.Left.Add(new FdaUhWbh3TucAEMKQCt5
						{
							M = m,
							Q = q
						});
						Marshal.ReleaseComObject(obj);
					}
					if (obj2 != null)
					{
						double m2 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj2, "MY")) / 1000.0;
						double q2 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj2, "FZ")) / 1000.0;
						beamForces.Span.Add(new FdaUhWbh3TucAEMKQCt5
						{
							M = m2,
							Q = q2
						});
						Marshal.ReleaseComObject(obj2);
					}
					if (obj3 != null)
					{
						double m3 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj3, "MY")) / 1000.0;
						double q3 = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj3, "FZ")) / 1000.0;
						beamForces.Right.Add(new FdaUhWbh3TucAEMKQCt5
						{
							M = m3,
							Q = q3
						});
						Marshal.ReleaseComObject(obj3);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("Loi doc noi luc dam ID " + string_14 + ": " + ex.Message);
		}
		return beamForces;
	}

	private (double, double, double) nJZxp5xG1Wp(string string_14, string string_15)
	{
		if (string.IsNullOrEmpty(string_15) || string.IsNullOrEmpty(string_14) || !int.TryParse(string_14, out var result))
		{
			return (0.0, 0.0, 0.0);
		}
		try
		{
			object object_ = uPCxtBfaNT4.JqKmsn4Fmp7(uPCxtBfaNT4.RobotApplication, "Project");
			object object_2 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Results");
			object object_4 = uPCxtBfaNT4.JqKmsn4Fmp7(object_3, "Bars");
			object object_5 = uPCxtBfaNT4.JqKmsn4Fmp7(object_4, "Forces");
			int num = E5nxp7QE23o(string_15);
			if (num > 0)
			{
				object obj = uPCxtBfaNT4.m11msHmsXiX(object_5, "Value", new object[3] { result, num, 0.0 });
				object obj2 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Value", new object[3] { result, num, 0.5 });
				object obj3 = uPCxtBfaNT4.m11msHmsXiX(object_5, "Value", new object[3] { result, num, 1.0 });
				double item = 0.0;
				double item2 = 0.0;
				double item3 = 0.0;
				if (obj != null)
				{
					item = Math.Abs(Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj, "MY")) / 1000.0);
					Marshal.ReleaseComObject(obj);
				}
				if (obj2 != null)
				{
					item2 = Math.Abs(Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj2, "MY")) / 1000.0);
					Marshal.ReleaseComObject(obj2);
				}
				if (obj3 != null)
				{
					item3 = Math.Abs(Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj3, "MY")) / 1000.0);
					Marshal.ReleaseComObject(obj3);
				}
				return (item, item2, item3);
			}
			return (0.0, 0.0, 0.0);
		}
		catch
		{
		}
		return (0.0, 0.0, 0.0);
	}

	private List<UYadBSbhbcOP2e2BjjEJ> QVoxpu207I0(string string_14, List<string> list_2)
	{
		List<UYadBSbhbcOP2e2BjjEJ> list = new List<UYadBSbhbcOP2e2BjjEJ>();
		if (string.IsNullOrEmpty(string_14) || !int.TryParse(string_14, out var result))
		{
			return list;
		}
		try
		{
			object object_ = uPCxtBfaNT4.JqKmsn4Fmp7(uPCxtBfaNT4.RobotApplication, "Project");
			object object_2 = uPCxtBfaNT4.JqKmsn4Fmp7(object_, "Structure");
			object object_3 = uPCxtBfaNT4.JqKmsn4Fmp7(object_2, "Results");
			object object_4 = uPCxtBfaNT4.JqKmsn4Fmp7(object_3, "Bars");
			object object_5 = uPCxtBfaNT4.JqKmsn4Fmp7(object_4, "Forces");
			foreach (string item in list_2)
			{
				int num = E5nxp7QE23o(item);
				if (num <= 0)
				{
					continue;
				}
				double[] array = new double[2] { 0.0, 1.0 };
				foreach (double num2 in array)
				{
					object obj = uPCxtBfaNT4.m11msHmsXiX(object_5, "Value", new object[3] { result, num, num2 });
					if (obj != null)
					{
						double p = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj, "FX")) / 1000.0;
						double mx = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj, "MY")) / 1000.0;
						double my = Convert.ToDouble(uPCxtBfaNT4.JqKmsn4Fmp7(obj, "MZ")) / 1000.0;
						list.Add(new UYadBSbhbcOP2e2BjjEJ
						{
							P = p,
							Mx = mx,
							My = my
						});
						Marshal.ReleaseComObject(obj);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("Loi doc noi luc cot ID " + string_14 + ": " + ex.Message);
		}
		return list;
	}

	private string cLCxp198tOu(string string_14, double double_10, double double_11, object object_1, string string_15)
	{
		object obj = uPCxtBfaNT4.m11msHmsXiX(object_1, "Exist", new object[2]
		{
			(short)3,
			string_14
		});
		bool flag = false;
		if (obj != null)
		{
			if (obj is bool)
			{
				flag = (bool)obj;
			}
			else if (obj is int num)
			{
				flag = num != 0;
			}
			else
			{
				flag = ((!(obj is short num2)) ? (obj.ToString() == "1" || obj.ToString().ToLower() == "true") : (num2 != 0));
			}
		}
		if (!flag)
		{
			try
			{
				object obj2 = uPCxtBfaNT4.m11msHmsXiX(object_1, "Create", new object[2]
				{
					(short)3,
					string_14
				});
				object object_2 = uPCxtBfaNT4.JqKmsn4Fmp7(obj2, "Data");
				uPCxtBfaNT4.H6UmssOJ9vK(object_2, "Type", (short)5);
				try
				{
					uPCxtBfaNT4.H6UmssOJ9vK(object_2, "MaterialName", string_15);
				}
				catch
				{
				}
				object object_3 = uPCxtBfaNT4.m11msHmsXiX(object_2, "CreateNonstd", new object[1] { (short)0 });
				uPCxtBfaNT4.m11msHmsXiX(object_3, "SetValue", new object[2]
				{
					(short)0,
					double_10 / 1000.0
				});
				uPCxtBfaNT4.m11msHmsXiX(object_3, "SetValue", new object[2]
				{
					(short)1,
					double_11 / 1000.0
				});
				uPCxtBfaNT4.m11msHmsXiX(object_2, "CalcNonstdGeometry", null);
				uPCxtBfaNT4.m11msHmsXiX(object_1, "Store", new object[1] { obj2 });
				Log($"  -> Da tao tiet dien: '{string_14}' ({double_10}x{double_11} mm)");
				return string_14;
			}
			catch (Exception ex)
			{
				Log("Loi khi tao tiet dien " + string_14 + " trong Robot: " + ex.Message);
				return null;
			}
		}
		return string_14;
	}

	private int E5nxp7QE23o(string string_14)
	{
		if (!string.IsNullOrEmpty(string_14))
		{
			string[] array = string_14.Split('-');
			if (array.Length == 0 || !int.TryParse(array[0].Trim(), out var result))
			{
				return -1;
			}
			return result;
		}
		return -1;
	}

	private List<double> DWUxpObTvbu(string string_14, double double_10)
	{
		List<double> list = new List<double>();
		try
		{
			foreach (Match item in Regex.Matches(string_14, "\\d+(\\.\\d+)?"))
			{
				if (double.TryParse(item.Value, out var result))
				{
					list.Add(result);
				}
			}
		}
		catch
		{
		}
		if (list.Count == 0)
		{
			list.Add(double_10);
		}
		return list.OrderBy((double x) => x).ToList();
	}

	public static void WsExpqTySlp(string string_14, out double double_10, out double double_11)
	{
		double_10 = 300.0;
		double_11 = 300.0;
		try
		{
			Match match = Regex.Match(string_14, "\\d+[xX]\\d+");
			if (!match.Success)
			{
				MatchCollection matchCollection = Regex.Matches(string_14, "\\d+");
				if (matchCollection.Count >= 2)
				{
					double.TryParse(matchCollection[matchCollection.Count - 2].Value, out double_10);
					double.TryParse(matchCollection[matchCollection.Count - 1].Value, out double_11);
				}
			}
			else
			{
				string[] array = match.Value.Split('x', 'X');
				double.TryParse(array[0], out double_10);
				double.TryParse(array[1], out double_11);
			}
		}
		catch
		{
		}
	}

	private double nKwxpgKxc3C(double double_10, List<double> list_2, string string_14)
	{
		if (list_2 == null || list_2.Count == 0)
		{
			return double_10;
		}
		double num = list_2.Max();
		double num2 = list_2.Min();
		if (!(string_14 == "increase"))
		{
			if (double_10 > num2)
			{
				int num3 = list_2.Count - 1;
				while (num3 >= 0)
				{
					if (list_2[num3] >= double_10)
					{
						num3--;
						continue;
					}
					return list_2[num3];
				}
				return double_10;
			}
			return double_10;
		}
		if (double_10 < num)
		{
			foreach (double item in list_2)
			{
				if (!(item <= double_10))
				{
					return item;
				}
			}
			return double_10;
		}
		return double_10;
	}

	private double wp4xpaaRB2G(double double_10, List<double> list_2)
	{
		if (list_2 == null || list_2.Count == 0)
		{
			return double_10;
		}
		if (!list_2.Contains(double_10))
		{
			double num = list_2.Max();
			if (double_10 <= num)
			{
				double num2 = list_2.Min();
				if (double_10 >= num2)
				{
					return list_2.OrderBy((double val) => Math.Abs(val - double_10)).First();
				}
				return num2;
			}
			return num;
		}
		return double_10;
	}

	public static double TabxpKc0Ogf(double double_10, double double_11, double double_12, double double_13, double double_14)
	{
		double num = 0.04;
		double num2 = double_11 - num;
		if (num2 > 0.0)
		{
			double num3 = 0.39095550000000007;
			if (double_10 * num2 * num2 != 0.0)
			{
				double num4 = Math.Abs(double_12);
				double num5 = num4 / (double_14 * double_10 * num2 * num2);
				if (num5 <= num3)
				{
					double num6 = 0.5 * (1.0 + Math.Sqrt(1.0 - 2.0 * num5));
					return num4 / (double_13 * num6 * num2) * 10000.0;
				}
				return 999.0;
			}
			return 999.0;
		}
		return 999.0;
	}

	public UEY2n8bBg9XT78OdJfN0 bZPxpEM8GZX(double double_10, double double_11, double double_12, double double_13, double double_14, double double_15)
	{
		double num = double_10 / 1000.0;
		double num2 = double_11 / 1000.0;
		double num3 = double_12 / 10000.0;
		double num4 = num2 - 0.04;
		if (num4 > 0.0)
		{
			double num5 = double_13 * 1000.0;
			double num6 = double_14 * 1000.0;
			double num7 = num5 * num3 / (num6 * num);
			double num8 = num7 / num4;
			double num9 = 0.533;
			if (!(num8 <= num9))
			{
				num7 = num9 * num4;
			}
			double mgh = num6 * num * num7 * (num4 - 0.5 * num7);
			return new UEY2n8bBg9XT78OdJfN0
			{
				Mgh = mgh,
				Ho = num4 * 1000.0,
				X = num7 * 1000.0,
				Xi = num8,
				XiR = num9,
				Rb = double_14,
				Rs = double_13,
				AsVal = double_12,
				B = double_10
			};
		}
		return new UEY2n8bBg9XT78OdJfN0
		{
			Mgh = 0.0,
			Ho = 0.0,
			X = 0.0,
			Xi = 0.0,
			XiR = 0.533,
			Rb = double_14 * 1000.0,
			Rs = double_13 * 1000.0,
			AsVal = num3,
			B = num
		};
	}

	public double iJBxp4CwlJl(double double_10, double double_11, double double_12, double double_13, double double_14, double double_15)
	{
		return bZPxpEM8GZX(double_10, double_11, double_12, double_13, double_14, double_15).Mgh;
	}

	public static double rb0xpobRpRJ(string string_14)
	{
		try
		{
			MatchCollection matchCollection = Regex.Matches(string_14, "d(\\d+)");
			double num = 16.0;
			foreach (Match item in matchCollection)
			{
				if (double.TryParse(item.Groups[1].Value, out var result) && result > num)
				{
					num = result;
				}
			}
			return num;
		}
		catch
		{
			return 16.0;
		}
	}

	public void np9xpkt9SCh(double double_10, double double_11, bool bool_1, double double_12, List<double> list_2, List<double> list_3, out double double_13, out double double_14)
	{
		double_13 = double_10;
		double_14 = double_11;
		if (!bool_1)
		{
			return;
		}
		double num = nKwxpgKxc3C(double_11, list_3, "increase");
		if (num <= double_11)
		{
			double num2 = nKwxpgKxc3C(double_10, list_2, "increase");
			if (num2 > double_10)
			{
				double_13 = num2;
			}
		}
		else
		{
			double_14 = num;
		}
	}

	private static double YQBxpAJSR9m(double double_10, double double_11, double double_12, double double_13, double double_14, double double_15)
	{
		double num = 2.0 * double_11 * (double_12 + double_13) / double_10;
		double num2 = -2.0 * double_11 * (double_12 * double_14 + double_13 * double_15) / double_10;
		double num3 = num * num - 4.0 * num2;
		if (num3 >= 0.0)
		{
			double val = (0.0 - num + Math.Sqrt(num3)) / 2.0;
			return Math.Max(0.0, Math.Min(val, double_14));
		}
		return 0.0;
	}

	private static double j0axpFG5Ane(double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, double double_23)
	{
		if (!(double_10 > double_11) || !(double_10 > 0.0))
		{
			return 0.0;
		}
		double num = double_12 / double_13;
		double num2 = YQBxpAJSR9m(double_18, num, double_14, double_15, double_19, double_17);
		double num3 = double_14 * num * Math.Pow(double_19 - num2, 2.0);
		double num4 = double_15 * num * Math.Pow(num2 - double_17, 2.0);
		double num5 = double_18 * Math.Pow(num2, 3.0) / 3.0 + num3 + num4;
		double num6 = double_10 * (double_19 - num2) * num / num5;
		double val = 1.0 - 0.8 * double_11 / double_10;
		val = Math.Max(0.2, Math.Min(val, 1.0));
		return double_20 * double_21 * double_22 * val * (num6 / double_12) * double_23;
	}

	private static double aJMxpYXisqA(double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		if (double_15 > double_16)
		{
			double num = double_14 * double_13;
			double num2 = num * num + 2.0 * double_10 * num * double_11;
			if (num2 >= 0.0)
			{
				double num3 = (0.0 - num + Math.Sqrt(num2)) / double_10;
				if (!(num3 > 0.0) || !(num3 < double_11))
				{
					return double_17 * double_18;
				}
				double num4 = double_10 * Math.Pow(num3, 3.0) / 3.0 + num * Math.Pow(double_11 - num3, 2.0);
				return double_17 * num4;
			}
			return double_17 * double_18;
		}
		double num5 = double_11 - double_12 / 2.0;
		double num6 = double_18 + double_14 * double_13 * num5 * num5;
		return double_17 * num6;
	}

	public double o5Xxpdblp34(double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21)
	{
		if (double_14 > 0.1)
		{
			double num = 0.02 * double_10 * (double_11 - CoverBeams) / 100.0;
			double num2 = Math.Max(double_12, 0.1);
			while (num2 <= num)
			{
				var (num3, _, text) = w4cxtnq61Bh(double_10, double_11, num2);
				if (text == "OverLimit")
				{
					num2 += 0.5;
					continue;
				}
				double double_22 = rb0xpobRpRJ(text);
				if (hA7xptNA3gE(double_10, double_11, num3, double_13, double_14, double_15, double_16, double_17, double_18, double_19, double_20, double_22, CoverBeams).Item1 & uTOxtVNCyRC(double_10, double_11, num3, double_14, double_15, double_17, double_18, double_16, double_20, double_21, CoverBeams).Item1)
				{
					return num3;
				}
				num2 += 0.2;
			}
			return num;
		}
		return double_12;
	}

	public Cq4s2nbBd482YfmZw5G7 H9sxppgP702(double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22)
	{
		double num = Math.Abs(double_14) * 1000000.0;
		double num2 = Math.Abs(double_15) * 1000000.0;
		double num3 = double_11 - double_22;
		double num4 = double_10 * double_11;
		double num5 = double_18 / double_17;
		double num6 = double_12 * 100.0;
		double num7 = double_13 * 100.0;
		Cq4s2nbBd482YfmZw5G7 cq4s2nbBd482YfmZw5G = new Cq4s2nbBd482YfmZw5G7
		{
			Mser = num / 1000000.0,
			Mdh = num2 / 1000000.0,
			Ho = num3,
			Ab = num4,
			Alpha = num5,
			AsVal = double_12,
			Asp = double_13
		};
		if (num6 > 0.0)
		{
			double num8 = num4 + num5 * num6 + num5 * num7;
			double num9 = num4 * double_11 / 2.0 + num5 * num6 * double_22 + num5 * num7 * num3;
			double num10 = num9 / num8;
			double num11 = double_10 * Math.Pow(double_11, 3.0) / 12.0 + num4 * Math.Pow(double_11 / 2.0 - num10, 2.0);
			double num12 = num5 * num6 * Math.Pow(num10 - double_22, 2.0);
			double num13 = num5 * num7 * Math.Pow(num3 - num10, 2.0);
			double num14 = num11 + num12 + num13;
			double num15 = num14 / num10;
			double num16 = 1.3 * num15;
			double num17 = double_16 * num16;
			cq4s2nbBd482YfmZw5G.Ared = num8;
			cq4s2nbBd482YfmZw5G.Stred = num9;
			cq4s2nbBd482YfmZw5G.YcFull = num10;
			cq4s2nbBd482YfmZw5G.IredFull = num14;
			cq4s2nbBd482YfmZw5G.Wred = num15;
			cq4s2nbBd482YfmZw5G.Wpl = num16;
			cq4s2nbBd482YfmZw5G.Mcrc = num17 / 1000000.0;
			if (num > num17)
			{
				double num18 = double_10 * 0.5 * double_11;
				double val = 0.5 * num18 * double_21 / num6;
				val = Math.Max(10.0 * double_21, Math.Min(val, 40.0 * double_21));
				val = Math.Max(100.0, Math.Min(val, 400.0));
				cq4s2nbBd482YfmZw5G.Abt = num18;
				cq4s2nbBd482YfmZw5G.Ls = val;
				double num19 = double_19 / 0.0015;
				double num20 = double_19 / 0.0028;
				double num21 = double_18 / num20;
				double num22 = YQBxpAJSR9m(double_10, num21, num6, num7, num3, double_22);
				double num23 = num6 * num21 * Math.Pow(num3 - num22, 2.0);
				double num24 = num7 * num21 * Math.Pow(num22 - double_22, 2.0);
				double num25 = double_10 * Math.Pow(num22, 3.0) / 3.0 + num23 + num24;
				double num26 = num2 * (num3 - num22) * num21 / num25;
				double val2 = 1.0 - 0.8 * num17 / num2;
				val2 = Math.Max(0.2, Math.Min(val2, 1.0));
				double num27 = 0.7 * val2 * (num26 / double_18) * val;
				cq4s2nbBd482YfmZw5G.Yc1 = num22;
				cq4s2nbBd482YfmZw5G.Ired1 = num25;
				cq4s2nbBd482YfmZw5G.SigmaS1 = num26;
				cq4s2nbBd482YfmZw5G.PsiS1 = val2;
				cq4s2nbBd482YfmZw5G.Acrc1 = num27;
				double num28 = double_18 / num19;
				double num29 = YQBxpAJSR9m(double_10, num28, num6, num7, num3, double_22);
				double num30 = num6 * num28 * Math.Pow(num3 - num29, 2.0);
				double num31 = num7 * num28 * Math.Pow(num29 - double_22, 2.0);
				double num32 = double_10 * Math.Pow(num29, 3.0) / 3.0 + num30 + num31;
				double num33 = num * (num3 - num29) * num28 / num32;
				double val3 = 1.0 - 0.8 * num17 / num;
				val3 = Math.Max(0.2, Math.Min(val3, 1.0));
				double num34 = 0.5 * val3 * (num33 / double_18) * val;
				cq4s2nbBd482YfmZw5G.Yc2 = num29;
				cq4s2nbBd482YfmZw5G.Ired2 = num32;
				cq4s2nbBd482YfmZw5G.SigmaS2 = num33;
				cq4s2nbBd482YfmZw5G.PsiS2 = val3;
				cq4s2nbBd482YfmZw5G.Acrc2 = num34;
				double num35 = double_18 / num19;
				double num36 = YQBxpAJSR9m(double_10, num35, num6, num7, num3, double_22);
				double num37 = num6 * num35 * Math.Pow(num3 - num36, 2.0);
				double num38 = num7 * num35 * Math.Pow(num36 - double_22, 2.0);
				double num39 = double_10 * Math.Pow(num36, 3.0) / 3.0 + num37 + num38;
				double num40 = num2 * (num3 - num36) * num35 / num39;
				double val4 = 1.0 - 0.8 * num17 / num2;
				val4 = Math.Max(0.2, Math.Min(val4, 1.0));
				double num41 = 0.5 * val4 * (num40 / double_18) * val;
				cq4s2nbBd482YfmZw5G.Yc3 = num36;
				cq4s2nbBd482YfmZw5G.Ired3 = num39;
				cq4s2nbBd482YfmZw5G.SigmaS3 = num40;
				cq4s2nbBd482YfmZw5G.PsiS3 = val4;
				cq4s2nbBd482YfmZw5G.Acrc3 = num41;
				double num42 = num27;
				double num43 = num27 + num34 - num41;
				if (!(num43 >= num42))
				{
					num43 = num42;
				}
				cq4s2nbBd482YfmZw5G.CrackLong = num42;
				cq4s2nbBd482YfmZw5G.CrackShort = num43;
				cq4s2nbBd482YfmZw5G.IsPass = !(num43 > 0.3) && num42 <= 0.2;
				cq4s2nbBd482YfmZw5G.Msg = $"acrc_S={num43:F3}mm, acrc_L={num42:F3}mm";
				return cq4s2nbBd482YfmZw5G;
			}
			cq4s2nbBd482YfmZw5G.IsPass = true;
			cq4s2nbBd482YfmZw5G.Msg = "No crack";
			return cq4s2nbBd482YfmZw5G;
		}
		cq4s2nbBd482YfmZw5G.IsPass = true;
		cq4s2nbBd482YfmZw5G.Msg = "No rebar";
		return cq4s2nbBd482YfmZw5G;
	}

	public (bool, double, double, string) hA7xptNA3gE(double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22)
	{
		Cq4s2nbBd482YfmZw5G7 cq4s2nbBd482YfmZw5G = H9sxppgP702(double_10, double_11, double_12, double_13, double_14, double_15, double_16, double_17, double_18, double_19, double_20, double_21, double_22);
		return (cq4s2nbBd482YfmZw5G.IsPass, cq4s2nbBd482YfmZw5G.CrackShort, cq4s2nbBd482YfmZw5G.CrackLong, cq4s2nbBd482YfmZw5G.Msg);
	}

	public B3HnHbbGr83fuGcg4X9F lQXxpzBWPM1(double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20)
	{
		double num = Math.Abs(double_13) * 1000000.0;
		double num2 = Math.Abs(double_14) * 1000000.0;
		double num3 = double_11 - double_20;
		double num4 = double_12 * 100.0;
		B3HnHbbGr83fuGcg4X9F b3HnHbbGr83fuGcg4X9F = new B3HnHbbGr83fuGcg4X9F
		{
			Mser = num / 1000000.0,
			Mdh = num2 / 1000000.0,
			Ho = num3,
			AsVal = double_12,
			Eb = double_15,
			Es = double_16,
			RbtSer = double_17,
			PhiCr = double_18,
			SpanLength = double_19
		};
		if (num4 > 0.0)
		{
			double num5 = double_16 / (0.85 * double_15);
			double num6 = double_15 / (1.0 + double_18);
			double num7 = double_16 / num6;
			b3HnHbbGr83fuGcg4X9F.NShort = num5;
			b3HnHbbGr83fuGcg4X9F.NLong = num7;
			double num8 = 1.3 * double_10 * double_11 * double_11 / 6.0;
			double num9 = double_17 * num8;
			b3HnHbbGr83fuGcg4X9F.Wpl = num8;
			b3HnHbbGr83fuGcg4X9F.Mcrc = num9 / 1000000.0;
			double num10 = double_10 * Math.Pow(double_11, 3.0) / 12.0;
			double num11 = 1.0 / 12.0;
			b3HnHbbGr83fuGcg4X9F.Ig = num10;
			double num12 = ((num11 * num * Math.Pow(double_19, 2.0) <= 0.0) ? (num10 * double_15 * 0.85) : aJMxpYXisqA(double_10, num3, double_11, num4, num5, num, num9, 0.85 * double_15, num10));
			double num13 = 0.0;
			if (!(num12 <= 0.0))
			{
				num13 = num11 * num * Math.Pow(double_19, 2.0) / num12;
			}
			b3HnHbbGr83fuGcg4X9F.EIS = num12;
			b3HnHbbGr83fuGcg4X9F.FS = num13;
			double num14 = 0.0;
			double num15 = num12;
			if (!(num2 <= 0.0))
			{
				num15 = aJMxpYXisqA(double_10, num3, double_11, num4, num5, num2, num9, 0.85 * double_15, num10);
				if (num15 > 0.0)
				{
					num14 = num11 * num2 * Math.Pow(double_19, 2.0) / num15;
				}
			}
			b3HnHbbGr83fuGcg4X9F.EIdhS = num15;
			b3HnHbbGr83fuGcg4X9F.FDhS = num14;
			double num16 = 0.0;
			double num17 = 0.0;
			if (!(num2 <= 0.0))
			{
				num17 = aJMxpYXisqA(double_10, num3, double_11, num4, num7, num2, num9, num6, num10);
				if (num17 > 0.0)
				{
					num16 = num11 * num2 * Math.Pow(double_19, 2.0) / num17;
				}
			}
			b3HnHbbGr83fuGcg4X9F.EIdhL = num17;
			b3HnHbbGr83fuGcg4X9F.FDhL = num16;
			double val = num13 - num14 + num16;
			val = (b3HnHbbGr83fuGcg4X9F.FTotal = Math.Max(0.0, val));
			double num19 = double_19 / 200.0;
			num19 = (b3HnHbbGr83fuGcg4X9F.FLimit = ((!(double_19 > 6000.0)) ? (double_19 / 200.0) : ((!(double_19 > 7500.0)) ? (double_19 / 250.0) : (double_19 / 300.0))));
			b3HnHbbGr83fuGcg4X9F.IsPass = val <= num19;
			b3HnHbbGr83fuGcg4X9F.Msg = $"f={val:F1}mm <= limit={num19:F1}mm";
			return b3HnHbbGr83fuGcg4X9F;
		}
		b3HnHbbGr83fuGcg4X9F.IsPass = true;
		b3HnHbbGr83fuGcg4X9F.Msg = "No rebar";
		return b3HnHbbGr83fuGcg4X9F;
	}

	public (bool, double, double, string) uTOxtVNCyRC(double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20)
	{
		B3HnHbbGr83fuGcg4X9F b3HnHbbGr83fuGcg4X9F = lQXxpzBWPM1(double_10, double_11, double_12, double_13, double_14, double_15, double_16, double_17, double_18, double_19, double_20);
		return (b3HnHbbGr83fuGcg4X9F.IsPass, b3HnHbbGr83fuGcg4X9F.FTotal, b3HnHbbGr83fuGcg4X9F.FLimit, b3HnHbbGr83fuGcg4X9F.Msg);
	}

	public (double, double, string) w4cxtnq61Bh(double double_10, double double_11, double double_12)
	{
		if (double_12 > 0.0)
		{
			List<double> list = DWUxpObTvbu(BeamBarDiametersText, 16.0);
			List<(double, double, string, int, double)> list2 = new List<(double, double, string, int, double)>();
			double num = DWUxpObTvbu(BeamStirrupDiameterText, 6.0).FirstOrDefault();
			if (!(num > 0.0))
			{
				num = 6.0;
			}
			foreach (double item2 in list)
			{
				double double_13 = Math.PI * item2 * item2 / 400.0;
				double num2 = Math.Max(MinRebarClearSpacing, item2);
				int num3 = (int)Math.Floor((double_10 - 2.0 * CoverBeams - 2.0 * num + num2) / (item2 + num2));
				if (num3 < 2)
				{
					continue;
				}
				double num4 = Math.Max(30.0, item2);
				int val = (int)Math.Floor((double_10 - 2.0 * CoverBeams - 2.0 * num + num4) / (item2 + num4));
				for (int i = 2; i <= num3; i++)
				{
					if (MaxBeamRebarLayers < 2)
					{
						TWaxtsuyhdt(list2, i, 0, 0, item2, double_13, double_10, double_11);
						continue;
					}
					int num5 = Math.Min(i, val);
					for (int j = 0; j <= num5; j++)
					{
						if (MaxBeamRebarLayers < 3)
						{
							TWaxtsuyhdt(list2, i, j, 0, item2, double_13, double_10, double_11);
							continue;
						}
						int num6 = Math.Min(j, val);
						for (int k = 0; k <= num6; k++)
						{
							TWaxtsuyhdt(list2, i, j, k, item2, double_13, double_10, double_11);
						}
					}
				}
			}
			if (list2.Count != 0)
			{
				List<(double, double, string, int, double)> list3 = list2.Where(((double area, double mu, string name, int bars, double diam) c) => c.area >= double_12).OrderBy(((double area, double mu, string name, int bars, double diam) x) => x.area).ThenBy(((double area, double mu, string name, int bars, double diam) x) => x.bars)
					.ThenBy(((double area, double mu, string name, int bars, double diam) x) => x.diam)
					.ToList();
				if (list3.Count != 0)
				{
					(double, double, string, int, double) tuple = list3[0];
					return (tuple.Item1, tuple.Item2, tuple.Item3);
				}
				return (999.0, 999.0, "OverLimit");
			}
			return (999.0, 999.0, "OverLimit");
		}
		double num7 = double_11 - CoverBeams;
		double item = 4.0212385965949355 / (double_10 * num7 / 100.0);
		return (4.0212385965949355, item, "2d16");
	}

	private void TWaxtsuyhdt(List<(double, double, string, int, double)> list_2, int int_2, int int_3, int int_4, double double_10, double double_11, double double_12, double double_13)
	{
		int num = int_2 + int_3 + int_4;
		double num2 = (double)num * double_11;
		double num3 = double_13 - CoverBeams;
		double item = num2 / (double_12 * num3 / 100.0);
		string text = $"{int_2}d{double_10}";
		if (int_3 > 0)
		{
			text += $"+{int_3}d{double_10}";
		}
		if (int_4 > 0)
		{
			text += $"+{int_4}d{double_10}";
		}
		list_2.Add((num2, item, text, num, double_10));
	}

	public (double, string) iJextHvVNa3(double double_10, double double_11, double double_12, double double_13, double double_14)
	{
		double num = CoverBeams / 1000.0;
		double num2 = double_11 - num;
		if (num2 > 0.0)
		{
			double num3 = double_14 * 1000.0;
			double num4 = 900.0;
			double num5 = 0.3 * num3 * double_10 * num2;
			if (Math.Abs(double_12) <= num5)
			{
				double num6 = 0.6 * num4 * double_10 * num2;
				double num7 = Math.Abs(double_12);
				double num8 = 56.55;
				double num9 = DWUxpObTvbu(BeamStirrupDiameterText, 6.0).FirstOrDefault();
				if (!(num9 <= 0.0))
				{
					num8 = Math.PI * 2.0 * num9 * num9 / 4.0;
				}
				if (num7 > num6)
				{
					double num10 = num7 * 1000.0;
					double num11 = double_10 * 1000.0;
					double num12 = num2 * 1000.0;
					double num13 = num4 / 1000.0;
					double val = num10 * num10 / (4.5 * num13 * num11 * num12 * num12);
					double val2 = 0.25 * num13 * num11;
					double num14 = Math.Max(val, val2);
					double val3 = double_13 * num8 / num14;
					double val4 = Math.Min((double_11 * 1000.0 > 450.0) ? (num2 * 1000.0 / 3.0) : (num2 * 1000.0 / 2.0), (double_11 * 1000.0 > 450.0) ? 500.0 : 150.0);
					val3 = Math.Min(val3, val4);
					val3 = Math.Max(100.0, Math.Floor(val3 / 50.0) * 50.0);
					double num15 = Math.Min(200.0, num2 * 1000.0 * 0.75);
					num15 = Math.Max(150.0, Math.Floor(num15 / 50.0) * 50.0);
					num15 = Math.Max(num15, val3);
					if (val3 != num15)
					{
						return (val3, $"d{(int)num9}@{val3}/{num15}");
					}
					return (val3, $"d{(int)num9}@{val3}");
				}
				double num16 = Math.Min((double_11 * 1000.0 > 450.0) ? (num2 * 1000.0 / 3.0) : (num2 * 1000.0 / 2.0), (double_11 * 1000.0 > 450.0) ? 500.0 : 150.0);
				num16 = Math.Max(100.0, Math.Floor(num16 / 50.0) * 50.0);
				return (num16, $"d{(int)num9}@{num16}");
			}
			return (999.0, "Nen vo be tong bung");
		}
		return (999.0, "Loi hinh hoc");
	}

	public static List<u6w2kTbhhZhTPcKjagUS> A3GxtUP3KIw(double double_10, double double_11, int int_2, int int_3, double double_12, double double_13, bool bool_1)
	{
		List<u6w2kTbhhZhTPcKjagUS> list = new List<u6w2kTbhhZhTPcKjagUS>();
		double area = Math.PI * double_13 * double_13 / 4.0;
		double num = double_12 + double_13 / 2.0;
		if (!bool_1)
		{
			for (int i = 0; i < int_2; i++)
			{
				double num2 = ((int_2 > 1) ? (num + (double)i * (double_10 - 2.0 * num) / (double)(int_2 - 1)) : (double_10 / 2.0));
				double di = num2;
				double yi = double_10 / 2.0 - num2;
				if (i == 0 || i == int_2 - 1)
				{
					for (int j = 0; j < int_3; j++)
					{
						double xi = ((int_3 > 1) ? (0.0 - double_11 / 2.0 + num + (double)j * (double_11 - 2.0 * num) / (double)(int_3 - 1)) : 0.0);
						list.Add(new u6w2kTbhhZhTPcKjagUS
						{
							di = di,
							yi = yi,
							xi = xi,
							area = area
						});
					}
				}
				else
				{
					double xi2 = 0.0 - double_11 / 2.0 + num;
					double xi3 = double_11 / 2.0 - num;
					list.Add(new u6w2kTbhhZhTPcKjagUS
					{
						di = di,
						yi = yi,
						xi = xi2,
						area = area
					});
					list.Add(new u6w2kTbhhZhTPcKjagUS
					{
						di = di,
						yi = yi,
						xi = xi3,
						area = area
					});
				}
			}
		}
		else
		{
			for (int k = 0; k < int_3; k++)
			{
				double num3 = ((int_3 > 1) ? (num + (double)k * (double_11 - 2.0 * num) / (double)(int_3 - 1)) : (double_11 / 2.0));
				double di2 = num3;
				double yi2 = double_11 / 2.0 - num3;
				if (k == 0 || k == int_3 - 1)
				{
					for (int l = 0; l < int_2; l++)
					{
						double xi4 = ((int_2 > 1) ? (0.0 - double_10 / 2.0 + num + (double)l * (double_10 - 2.0 * num) / (double)(int_2 - 1)) : 0.0);
						list.Add(new u6w2kTbhhZhTPcKjagUS
						{
							di = di2,
							yi = yi2,
							xi = xi4,
							area = area
						});
					}
				}
				else
				{
					double xi5 = 0.0 - double_10 / 2.0 + num;
					double xi6 = double_10 / 2.0 - num;
					list.Add(new u6w2kTbhhZhTPcKjagUS
					{
						di = di2,
						yi = yi2,
						xi = xi5,
						area = area
					});
					list.Add(new u6w2kTbhhZhTPcKjagUS
					{
						di = di2,
						yi = yi2,
						xi = xi6,
						area = area
					});
				}
			}
		}
		return list;
	}

	private static (double, double) J8ZxtLfR9cK(double double_10, List<u6w2kTbhhZhTPcKjagUS> list_2, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17)
	{
		double num = 0.0035;
		double num2 = ((double_10 > 0.0) ? Math.Min(double_14 * double_10, double_13) : 0.0);
		double num3 = double_11 * double_12 * num2;
		double num4 = double_11 * double_12 * num2 * (double_13 / 2.0 - num2 / 2.0);
		double num5 = 0.0;
		double num6 = 0.0;
		foreach (u6w2kTbhhZhTPcKjagUS item3 in list_2)
		{
			double num7 = ((Math.Abs(double_10) >= 1E-06) ? (num * (double_10 - item3.di) / double_10) : (0.0 - num));
			double val = double_15 * num7;
			val = Math.Max(0.0 - double_16, Math.Min(double_17, val));
			num5 += val * item3.area;
			num6 += val * item3.area * item3.yi;
		}
		double item = (num3 + num5) / 1000.0;
		double item2 = Math.Abs(num4 + num6) / 1000000.0;
		return (item, item2);
	}

	public static List<u6w2kTbhhZhTPcKjagUS> FRUxtCpGa5v(double double_10, double double_11, int int_2, int int_3, double double_12, double double_13, bool bool_1, double double_14, double double_15, double double_16, double double_17)
	{
		List<u6w2kTbhhZhTPcKjagUS> list = A3GxtUP3KIw(double_10, double_11, int_2, int_3, double_12, double_13, bool_1);
		double num = 0.85;
		double num2 = ((!bool_1) ? double_10 : double_11);
		double num3 = ((!bool_1) ? double_11 : double_10);
		List<u6w2kTbhhZhTPcKjagUS> list2 = new List<u6w2kTbhhZhTPcKjagUS>();
		double n = (double_14 * num3 * num2 + double_17 * (double)list.Count * list[0].area) / 1000.0;
		list2.Add(new u6w2kTbhhZhTPcKjagUS
		{
			N = n,
			M = 0.0
		});
		double num4 = num2 / num;
		double num5 = num2 / 500.0;
		double num6 = num4;
		while (num6 >= num5)
		{
			double num7 = ((num6 <= num2) ? (num2 / 400.0) : (num2 / 20.0));
			var (n2, m) = J8ZxtLfR9cK(num6, list, double_14, num3, num2, num, double_15, double_16, double_17);
			list2.Add(new u6w2kTbhhZhTPcKjagUS
			{
				N = n2,
				M = m
			});
			num6 -= num7;
		}
		double n3 = (0.0 - double_16) * (double)list.Count * list[0].area / 1000.0;
		list2.Add(new u6w2kTbhhZhTPcKjagUS
		{
			N = n3,
			M = 0.0
		});
		return list2;
	}

	private static double nm6xtitcLDC(List<u6w2kTbhhZhTPcKjagUS> list_2, double double_10)
	{
		if (list_2 == null || list_2.Count == 0)
		{
			return 0.0;
		}
		double num = list_2.Max((u6w2kTbhhZhTPcKjagUS p) => p.N);
		double num2 = list_2.Min((u6w2kTbhhZhTPcKjagUS p) => p.N);
		if (!(double_10 <= num + 0.001) || !(double_10 >= num2 - 0.001))
		{
			return 0.0;
		}
		double num3 = 0.0;
		for (int num4 = 0; num4 < list_2.Count - 1; num4++)
		{
			double n = list_2[num4].N;
			double m = list_2[num4].M;
			double n2 = list_2[num4 + 1].N;
			double m2 = list_2[num4 + 1].M;
			if ((!(double_10 > n) && !(double_10 < n2)) || (!(double_10 < n) && double_10 <= n2))
			{
				if (Math.Abs(n - n2) >= 1E-06)
				{
					double val = m + (m2 - m) * (double_10 - n) / (n2 - n);
					num3 = Math.Max(num3, val);
				}
				else
				{
					num3 = Math.Max(num3, Math.Max(m, m2));
				}
			}
		}
		return num3;
	}

	public static double z6hxteQiefE(List<u6w2kTbhhZhTPcKjagUS> list_2, List<u6w2kTbhhZhTPcKjagUS> list_3, double double_10, double double_11, double double_12, double double_13 = 1.5)
	{
		if (Math.Abs(double_11) >= 1E-06 || !(Math.Abs(double_12) < 1E-06) || !(Math.Abs(double_10) < 1E-06))
		{
			double num = list_2.Max((u6w2kTbhhZhTPcKjagUS p) => p.N);
			if (double_10 <= 0.0 || !(double_10 > num))
			{
				double num2 = 0.0;
				double num3 = 100.0;
				double num4 = nm6xtitcLDC(list_2, num3 * double_10);
				double num5 = nm6xtitcLDC(list_3, num3 * double_10);
				double num6 = 0.0;
				if (!(num4 <= 1E-06))
				{
					num6 += Math.Pow(num3 * double_11 / num4, double_13);
				}
				if (!(num5 <= 1E-06))
				{
					num6 += Math.Pow(num3 * double_12 / num5, double_13);
				}
				if (num6 > 1.0 || (num4 <= 1E-06 && !(num5 > 1E-06)))
				{
					for (int num7 = 0; num7 < 18; num7++)
					{
						double num8 = (num2 + num3) / 2.0;
						double num9 = num8 * double_10;
						if (num9 <= num)
						{
							double num10 = nm6xtitcLDC(list_2, num9);
							double num11 = nm6xtitcLDC(list_3, num9);
							if (num10 > 1E-06 || !(num11 <= 1E-06))
							{
								double num12 = 0.0;
								if (!(num10 <= 1E-06))
								{
									num12 += Math.Pow(num8 * double_11 / num10, double_13);
								}
								if (!(num11 <= 1E-06))
								{
									num12 += Math.Pow(num8 * double_12 / num11, double_13);
								}
								if (num12 <= 1.0)
								{
									num2 = num8;
								}
								else
								{
									num3 = num8;
								}
							}
							else
							{
								num3 = num8;
							}
						}
						else
						{
							num3 = num8;
						}
					}
					return Math.Round(num2, 2);
				}
				return 99.0;
			}
			return 0.0;
		}
		return 99.0;
	}

	public (double, double, double, double, double) B30xtlke2of(double double_10, double double_11, int int_2, int int_3, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, double double_23, double double_24, double double_25, double double_26, List<u6w2kTbhhZhTPcKjagUS> list_2, List<u6w2kTbhhZhTPcKjagUS> list_3)
	{
		double num = Math.Abs(double_14);
		double num2 = Math.Abs(double_15);
		double num3 = Math.Abs(double_16);
		double num4 = 1.0;
		double num5 = num2;
		double num6 = double_18 * double_17;
		if (num <= 10.0 || !(num6 / double_11 > 4.0))
		{
			num5 = num2;
		}
		else
		{
			double num7 = double_10 * Math.Pow(double_11, 3.0) / 12.0;
			double num8 = A3GxtUP3KIw(double_10, double_11, int_2, int_3, double_12, double_13, bool_1: true).Sum((u6w2kTbhhZhTPcKjagUS b) => b.area * b.yi * b.yi);
			double val = num2 * 1000000.0 / (num * 1000.0);
			double val2 = Math.Max(double_17 / 600.0, Math.Max(double_11 / 30.0, 10.0));
			double num9 = Math.Max(val, val2);
			double num10 = Math.Min(2.0, 1.0 + double_20);
			double num11 = Math.Max(0.15, Math.Min(1.5, num9 / double_11));
			double num12 = 0.15 / (num10 * (0.3 + num11));
			double num13 = 0.7;
			double num14 = num12 * double_26 * num7 + num13 * double_23 * num8;
			double num15 = 9.869604401089358 * num14 / (num6 * num6) / 1000.0;
			num4 = ((!(num >= num15)) ? Math.Max(1.0, 1.0 / (1.0 - num / num15)) : 10.0);
			num5 = num * num4 * num9 / 1000.0;
		}
		double num16 = 1.0;
		double num17 = num3;
		double num18 = double_19 * double_17;
		if (num <= 10.0 || !(num18 / double_10 > 4.0))
		{
			num17 = num3;
		}
		else
		{
			double num19 = double_11 * Math.Pow(double_10, 3.0) / 12.0;
			double num20 = A3GxtUP3KIw(double_10, double_11, int_2, int_3, double_12, double_13, bool_1: false).Sum((u6w2kTbhhZhTPcKjagUS b) => b.area * b.yi * b.yi);
			double val3 = num3 * 1000000.0 / (num * 1000.0);
			double val4 = Math.Max(double_17 / 600.0, Math.Max(double_10 / 30.0, 10.0));
			double num21 = Math.Max(val3, val4);
			double num22 = Math.Min(2.0, 1.0 + double_21);
			double num23 = Math.Max(0.15, Math.Min(1.5, num21 / double_10));
			double num24 = 0.15 / (num22 * (0.3 + num23));
			double num25 = 0.7;
			double num26 = num24 * double_26 * num19 + num25 * double_23 * num20;
			double num27 = 9.869604401089358 * num26 / (num18 * num18) / 1000.0;
			num16 = ((!(num >= num27)) ? Math.Max(1.0, 1.0 / (1.0 - num / num27)) : 10.0);
			num17 = num * num16 * num21 / 1000.0;
		}
		return (z6hxteQiefE(list_2, list_3, num, num5, num17), num16, num4, num5, num17);
	}

	public List<yLPfrNbh2p7gt7twnHot> SNjxtMtLak8(double double_10, double double_11)
	{
		List<double> list = DWUxpObTvbu(ColumnBarDiametersText, 16.0);
		List<yLPfrNbh2p7gt7twnHot> list2 = new List<yLPfrNbh2p7gt7twnHot>();
		foreach (double item in list)
		{
			double num = CoverColumns + item / 2.0;
			for (int i = 2; i <= 7; i++)
			{
				for (int j = 2; j <= 7; j++)
				{
					double num2 = ((i <= 1) ? 999.0 : ((double_10 - 2.0 * num) / (double)(i - 1)));
					double num3 = ((j <= 1) ? 999.0 : ((double_11 - 2.0 * num) / (double)(j - 1)));
					double num4 = ((i <= 1) ? 999.0 : (num2 - item));
					double num5 = ((j <= 1) ? 999.0 : (num3 - item));
					if ((i <= 1 || (!(num4 < 50.0) && !(num2 > 300.0))) && (j <= 1 || (!(num5 < 50.0) && !(num3 > 300.0))))
					{
						int num6 = 2 * (i + j) - 4;
						double num7 = Math.PI * item * item / 400.0;
						double num8 = (double)num6 * num7;
						double num9 = num8 / (double_10 * double_11 / 100.0);
						if (num9 >= MinRebarRatioColumns / 100.0 && !(num9 > MaxRebarRatioColumns / 100.0))
						{
							list2.Add(new yLPfrNbh2p7gt7twnHot
							{
								nx = i,
								ny = j,
								d = item,
								As = num8,
								mu = num9,
								name = $"{num6}d{(int)item}"
							});
						}
					}
				}
			}
		}
		return list2;
	}

	public (double, double, string, double) e29xt9m8k2n(double double_10, double double_11, List<UYadBSbhbcOP2e2BjjEJ> list_2, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21)
	{
		List<yLPfrNbh2p7gt7twnHot> list = SNjxtMtLak8(double_10, double_11);
		if (list.Count != 0)
		{
			List<(double, double, string, double)> list2 = new List<(double, double, string, double)>();
			foreach (yLPfrNbh2p7gt7twnHot item in list)
			{
				List<u6w2kTbhhZhTPcKjagUS> list_3 = FRUxtCpGa5v(double_10, double_11, item.nx, item.ny, CoverColumns, item.d, bool_1: true, double_17, double_18, double_19, double_20);
				List<u6w2kTbhhZhTPcKjagUS> list_4 = FRUxtCpGa5v(double_10, double_11, item.nx, item.ny, CoverColumns, item.d, bool_1: false, double_17, double_18, double_19, double_20);
				double num = 99.0;
				foreach (UYadBSbhbcOP2e2BjjEJ item2 in list_2)
				{
					(double, double, double, double, double) tuple = B30xtlke2of(double_10, double_11, item.nx, item.ny, CoverColumns, item.d, item2.P, item2.Mx, item2.My, double_12, double_13, double_14, double_15, double_16, double_17, double_18, double_19, double_20, double_21, list_3, list_4);
					if (tuple.Item1 < num)
					{
						(num, _, _, _, _) = tuple;
					}
				}
				if (num >= TargetFsColumns)
				{
					list2.Add((item.As, item.mu, item.name, num));
				}
			}
			if (list2.Count != 0)
			{
				list2 = list2.OrderBy(((double As, double mu, string name, double fs) x) => x.As).ToList();
				(double, double, string, double) tuple3 = list2[0];
				return (tuple3.Item1, tuple3.Item2, tuple3.Item3, tuple3.Item4);
			}
			return (999.0, 999.0, "OverLimit", 0.0);
		}
		return (999.0, 999.0, "OverLimit", 0.0);
	}

	private void EbmxtxyHJbo(double double_10, double double_11, string string_14, List<double> list_2, List<double> list_3, out double double_12, out double double_13)
	{
		double_12 = double_10;
		double_13 = double_11;
		if (!(string_14 == "increase"))
		{
			if (!(string_14 == "decrease") || (double_10 == 220.0 && double_11 == 220.0))
			{
				return;
			}
			if (double_10 != 220.0)
			{
				if (double_11 != 220.0)
				{
					if (double_10 < double_11)
					{
						double num = nKwxpgKxc3C(double_11, list_3, "decrease");
						if (num >= MinColumnWidth)
						{
							double_13 = num;
						}
					}
					else
					{
						double num2 = nKwxpgKxc3C(double_10, list_2, "decrease");
						if (num2 >= MinColumnWidth)
						{
							double_12 = num2;
						}
					}
				}
				else
				{
					double num3 = nKwxpgKxc3C(double_10, list_2, "decrease");
					if (num3 >= MinColumnWidth)
					{
						double_12 = num3;
					}
				}
			}
			else
			{
				double num4 = nKwxpgKxc3C(double_11, list_3, "decrease");
				if (num4 >= MinColumnWidth)
				{
					double_13 = num4;
				}
			}
		}
		else if (double_10 != 220.0 || double_11 != 220.0)
		{
			if (double_10 != 220.0)
			{
				if (double_11 != 220.0)
				{
					if (double_10 < double_11)
					{
						double_13 = nKwxpgKxc3C(double_11, list_3, "increase");
					}
					else
					{
						double_12 = nKwxpgKxc3C(double_10, list_2, "increase");
					}
				}
				else
				{
					double_12 = nKwxpgKxc3C(double_10, list_2, "increase");
				}
			}
			else
			{
				double_13 = nKwxpgKxc3C(double_11, list_3, "increase");
			}
		}
		else
		{
			double_12 = 300.0;
		}
	}

	private void jRbxtmpTi1e(List<QK1cClbhL27bAku7P5bD> list_2, List<string> list_3, Dictionary<string, string> dictionary_0, double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16)
	{
		try
		{
			List<OtpgTFbh5GIQ3cxYWt7u> HjGbwWOG8OM = new List<OtpgTFbh5GIQ3cxYWt7u>();
			foreach (QK1cClbhL27bAku7P5bD item3 in list_2)
			{
				foreach (AGHXd7bGYSbL2JY2C2Xl item4 in item3.Items)
				{
					WsExpqTySlp(item4.SectionName, out var double_17, out var double_18);
					BeamForces beamForces = LH1xp8w0y46(item4.Name, list_3);
					if (beamForces.Left.Count == 0 || beamForces.Span.Count == 0 || beamForces.Right.Count == 0)
					{
						continue;
					}
					double num = beamForces.Left.Max((FdaUhWbh3TucAEMKQCt5 f) => Math.Abs(f.M));
					double num2 = beamForces.Span.Max((FdaUhWbh3TucAEMKQCt5 f) => Math.Abs(f.M));
					double num3 = beamForces.Right.Max((FdaUhWbh3TucAEMKQCt5 f) => Math.Abs(f.M));
					double num4 = Math.Max(beamForces.Left.Max((FdaUhWbh3TucAEMKQCt5 f) => Math.Abs(f.Q)), beamForces.Right.Max((FdaUhWbh3TucAEMKQCt5 f) => Math.Abs(f.Q)));
					string rebarLeft = "OverLimit";
					string rebarSpan = "OverLimit";
					string rebarRight = "OverLimit";
					double muMax = 99.0;
					string text = "Loi";
					double num5 = 0.0;
					double num6 = 0.0;
					double num7 = 0.0;
					double num8 = 0.0;
					double num9 = TabxpKc0Ogf(double_17 / 1000.0, double_18 / 1000.0, num, double_15 * 1000.0, double_10 * 1000.0);
					double num10 = TabxpKc0Ogf(double_17 / 1000.0, double_18 / 1000.0, num2, double_15 * 1000.0, double_10 * 1000.0);
					double num11 = TabxpKc0Ogf(double_17 / 1000.0, double_18 / 1000.0, num3, double_15 * 1000.0, double_10 * 1000.0);
					double num12 = 0.0;
					double num13 = 0.0;
					double num14 = 0.0;
					double num15 = 99.0;
					double num16 = num9;
					double num17 = num10;
					double num18 = num11;
					double num19 = 0.0;
					double num20 = 0.0;
					string text2 = "OverLimit";
					double num21 = 0.0;
					double num22 = 0.0;
					string text3 = "OverLimit";
					double num23 = 0.0;
					double num24 = 0.0;
					string text4 = "OverLimit";
					double num25 = num / 1.15;
					double double_19 = num25 * 0.75;
					double num26 = num2 / 1.15;
					double num27 = num26 * 0.75;
					double num28 = num3 / 1.15;
					double double_20 = num28 * 0.75;
					if (!string.IsNullOrEmpty(SelectedSlsTotalCombo))
					{
						(num25, num26, num28) = nJZxp5xG1Wp(item4.Name, SelectedSlsTotalCombo);
					}
					if (!string.IsNullOrEmpty(SelectedSlsLongCombo))
					{
						(double_19, num27, double_20) = nJZxp5xG1Wp(item4.Name, SelectedSlsLongCombo);
					}
					if (!(num9 >= 90.0) && num10 < 90.0 && num11 < 90.0)
					{
						num16 = o5Xxpdblp34(double_17, double_18, num9, 0.0, num25, double_19, double_12, double_13, double_14, double_11, double_16, item4.Length);
						num17 = o5Xxpdblp34(double_17, double_18, num10, 0.0, num26, num27, double_12, double_13, double_14, double_11, double_16, item4.Length);
						num18 = o5Xxpdblp34(double_17, double_18, num11, 0.0, num28, double_20, double_12, double_13, double_14, double_11, double_16, item4.Length);
						(double, double, string) tuple3 = w4cxtnq61Bh(double_17, double_18, num16);
						num19 = tuple3.Item1;
						num20 = tuple3.Item2;
						text2 = tuple3.Item3;
						(double, double, string) tuple4 = w4cxtnq61Bh(double_17, double_18, num17);
						num21 = tuple4.Item1;
						num22 = tuple4.Item2;
						text3 = tuple4.Item3;
						(double, double, string) tuple5 = w4cxtnq61Bh(double_17, double_18, num18);
						num23 = tuple5.Item1;
						num24 = tuple5.Item2;
						text4 = tuple5.Item3;
						rebarLeft = text2;
						rebarSpan = text3;
						rebarRight = text4;
						muMax = Math.Max(num20, Math.Max(num22, num24)) * 100.0;
						if (text2 != "OverLimit" && text3 != "OverLimit" && text4 != "OverLimit")
						{
							double double_21 = rb0xpobRpRJ(text2);
							double double_22 = rb0xpobRpRJ(text3);
							double double_23 = rb0xpobRpRJ(text4);
							(bool, double, double, string) tuple6 = hA7xptNA3gE(double_17, double_18, num19, 0.0, num25, double_19, double_12, double_13, double_14, double_11, double_16, double_21, CoverBeams);
							(bool, double, double, string) tuple7 = hA7xptNA3gE(double_17, double_18, num21, 0.0, num26, num27, double_12, double_13, double_14, double_11, double_16, double_22, CoverBeams);
							(bool, double, double, string) tuple8 = hA7xptNA3gE(double_17, double_18, num23, 0.0, num28, double_20, double_12, double_13, double_14, double_11, double_16, double_23, CoverBeams);
							num5 = Math.Max(tuple6.Item2, Math.Max(tuple7.Item2, tuple8.Item2));
							num6 = Math.Max(tuple6.Item3, Math.Max(tuple7.Item3, tuple8.Item3));
							(bool, double, double, string) tuple9 = uTOxtVNCyRC(double_17, double_18, num21, num26, num27, double_13, double_14, double_12, double_16, item4.Length, CoverBeams);
							num7 = tuple9.Item2;
							num8 = tuple9.Item3;
							num12 = iJBxp4CwlJl(double_17, double_18, num19, double_15, double_10, double_14);
							num13 = iJBxp4CwlJl(double_17, double_18, num21, double_15, double_10, double_14);
							num14 = iJBxp4CwlJl(double_17, double_18, num23, double_15, double_10, double_14);
							double val = ((num <= 0.1) ? 99.0 : (num12 / num));
							double val2 = ((num2 <= 0.1) ? 99.0 : (num13 / num2));
							double val3 = ((num3 <= 0.1) ? 99.0 : (num14 / num3));
							num15 = Math.Min(val, Math.Min(val2, val3));
							if (num15 > 99.0)
							{
								num15 = 99.0;
							}
						}
					}
					(double, string) tuple10 = iJextHvVNa3(double_17 / 1000.0, double_18 / 1000.0, num4, MaterialPropertyTables.yBfjIkkTI0I(SelectedStirrupRebar).Rsw, double_10);
					double item = tuple10.Item1;
					string item2 = tuple10.Item2;
					text = item2;
					string text5 = ((!dictionary_0.ContainsKey(item4.Name)) ? item4.SectionName : dictionary_0[item4.Name]);
					string text6 = "";
					if (!(text5 == item4.SectionName))
					{
						WsExpqTySlp(text5, out var double_24, out var double_25);
						List<string> list = new List<string>();
						if (double_17 != double_24)
						{
							list.Add($"b ({double_24}->{double_17})");
						}
						if (double_18 != double_25)
						{
							list.Add($"h ({double_25}->{double_18})");
						}
						text6 = ((double_17 <= double_24 && double_18 <= double_25) ? ("Giam " + string.Join(" & ", list)) : ("Tang " + string.Join(" & ", list)));
					}
					else
					{
						text6 = "Giu nguyen";
					}
					double num29 = double_18 / 1000.0 - CoverBeams / 1000.0;
					double num30 = double_15 * 1000.0;
					double num31 = double_10 * 1000.0;
					double num32 = 0.39095550000000007;
					double num33 = 0.0;
					double num34 = 1.0;
					double value = 0.0;
					if (!(num29 <= 0.0) && double_17 > 0.0)
					{
						num33 = num / (num31 * (double_17 / 1000.0) * num29 * num29);
						if (num33 > num32)
						{
							value = 999.0;
						}
						else
						{
							num34 = 0.5 * (1.0 + Math.Sqrt(1.0 - 2.0 * num33));
							value = num / (num30 * num34 * num29) * 10000.0;
						}
					}
					double num35 = 0.0;
					double num36 = 1.0;
					double value2 = 0.0;
					if (!(num29 <= 0.0) && double_17 > 0.0)
					{
						num35 = num2 / (num31 * (double_17 / 1000.0) * num29 * num29);
						if (num35 > num32)
						{
							value2 = 999.0;
						}
						else
						{
							num36 = 0.5 * (1.0 + Math.Sqrt(1.0 - 2.0 * num35));
							value2 = num2 / (num30 * num36 * num29) * 10000.0;
						}
					}
					double num37 = 0.0;
					double num38 = 1.0;
					double value3 = 0.0;
					if (!(num29 <= 0.0) && double_17 > 0.0)
					{
						num37 = num3 / (num31 * (double_17 / 1000.0) * num29 * num29);
						if (num37 > num32)
						{
							value3 = 999.0;
						}
						else
						{
							num38 = 0.5 * (1.0 + Math.Sqrt(1.0 - 2.0 * num37));
							value3 = num3 / (num30 * num38 * num29) * 10000.0;
						}
					}
					if (text2 != "OverLimit")
					{
						_ = hA7xptNA3gE(double_17, double_18, num19, 0.0, num25, double_19, double_12, double_13, double_14, double_11, double_16, rb0xpobRpRJ(text2), CoverBeams).Item1;
					}
					if (text3 != "OverLimit")
					{
						_ = hA7xptNA3gE(double_17, double_18, num21, 0.0, num26, num27, double_12, double_13, double_14, double_11, double_16, rb0xpobRpRJ(text3), CoverBeams).Item1;
					}
					if (text4 != "OverLimit")
					{
						_ = hA7xptNA3gE(double_17, double_18, num23, 0.0, num28, double_20, double_12, double_13, double_14, double_11, double_16, rb0xpobRpRJ(text4), CoverBeams).Item1;
					}
					string value4 = "Chua kiem tra";
					double value5 = 0.0;
					if (text3 != "OverLimit")
					{
						(bool, double, double, string) tuple11 = uTOxtVNCyRC(double_17, double_18, num21, num26, num27, double_13, double_14, double_12, double_16, item4.Length, CoverBeams);
						value4 = ((!tuple11.Item1) ? "KHONG DAT" : "Dat");
						value5 = tuple11.Item3;
					}
					string value6 = ((num33 > num32) ? $"> alpha_R ({num32:F3}) -> KHONG DAT ULS (Can tang tiet dien)" : $"<= alpha_R ({num32:F3}) -> Dat ULS");
					string value7 = ((num35 > num32) ? $"> alpha_R ({num32:F3}) -> KHONG DAT ULS (Can tang tiet dien)" : $"<= alpha_R ({num32:F3}) -> Dat ULS");
					string value8 = ((num37 > num32) ? $"> alpha_R ({num32:F3}) -> KHONG DAT ULS (Can tang tiet dien)" : $"<= alpha_R ({num32:F3}) -> Dat ULS");
					string value9 = ((num > num12 + 0.1) ? "KHONG DAT (M > Mgh)" : "Dat (M <= Mgh)");
					string value10 = ((num2 > num13 + 0.1) ? "KHONG DAT (M > Mgh)" : "Dat (M <= Mgh)");
					string value11 = ((num3 > num14 + 0.1) ? "KHONG DAT (M > Mgh)" : "Dat (M <= Mgh)");
					string value12 = ((item >= 999.0) ? "Khong thoa man" : $"{item:F0} mm");
					string value13 = ((!(text2 != "OverLimit") || !(text3 != "OverLimit") || !(text4 != "OverLimit") || !(item < 999.0) || !(num5 <= 0.3) || !(num6 <= 0.2) || !(num7 <= num8) || !(num <= num12 + 0.1) || !(num2 <= num13 + 0.1) || !(num3 <= num14 + 0.1)) ? "TIET DIEN KHONG DAT (CAN TANG TIET DIEN)" : "TIET DIEN DAT TAT CA CAC CHI TIEU KIEM TRA");
					UEY2n8bBg9XT78OdJfN0 uEY2n8bBg9XT78OdJfN = bZPxpEM8GZX(double_17, double_18, num19, double_15, double_10, double_14);
					UEY2n8bBg9XT78OdJfN0 uEY2n8bBg9XT78OdJfN2 = bZPxpEM8GZX(double_17, double_18, num21, double_15, double_10, double_14);
					UEY2n8bBg9XT78OdJfN0 uEY2n8bBg9XT78OdJfN3 = bZPxpEM8GZX(double_17, double_18, num23, double_15, double_10, double_14);
					double double_26 = rb0xpobRpRJ(text2);
					double double_27 = rb0xpobRpRJ(text3);
					double double_28 = rb0xpobRpRJ(text4);
					Cq4s2nbBd482YfmZw5G7 cq4s2nbBd482YfmZw5G = H9sxppgP702(double_17, double_18, num19, 0.0, num25, double_19, double_12, double_13, double_14, double_11, double_16, double_26, CoverBeams);
					Cq4s2nbBd482YfmZw5G7 cq4s2nbBd482YfmZw5G2 = H9sxppgP702(double_17, double_18, num21, 0.0, num26, num27, double_12, double_13, double_14, double_11, double_16, double_27, CoverBeams);
					Cq4s2nbBd482YfmZw5G7 cq4s2nbBd482YfmZw5G3 = H9sxppgP702(double_17, double_18, num23, 0.0, num28, double_20, double_12, double_13, double_14, double_11, double_16, double_28, CoverBeams);
					B3HnHbbGr83fuGcg4X9F b3HnHbbGr83fuGcg4X9F = lQXxpzBWPM1(double_17, double_18, num21, num26, num27, double_13, double_14, double_12, double_16, item4.Length, CoverBeams);
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.AppendLine("[Blue]================================================================================[/Blue]");
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder3 = stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(73, 3, stringBuilder2);
					handler.AppendLiteral("[Blue]THUYET MINH TINH TOAN CHI TIET DAM (ID: ");
					handler.AppendFormatted(item4.Name);
					handler.AppendLiteral(", Label: ");
					handler.AppendFormatted(item4.Label);
					handler.AppendLiteral(", Storey: ");
					handler.AppendFormatted(item4.Storey);
					handler.AppendLiteral(")[/Blue]");
					stringBuilder3.AppendLine(ref handler);
					stringBuilder.AppendLine("[Blue]================================================================================[/Blue]");
					stringBuilder.AppendLine("");
					stringBuilder.AppendLine("[Green]1. THONG TIN CHUNG[/Green]");
					stringBuilder.AppendLine("[Green]--------------------------------------------------------------------------------[/Green]");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder4 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(14, 1, stringBuilder2);
					handler.AppendLiteral("  - Nhom dam: ");
					handler.AppendFormatted(item3.GroupLabel);
					stringBuilder4.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
					handler.AppendLiteral("  - Chieu dai: ");
					handler.AppendFormatted(item4.Length, "F0");
					handler.AppendLiteral(" mm");
					stringBuilder5.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder6 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
					handler.AppendLiteral("  - Tiet dien ban dau: ");
					handler.AppendFormatted(text5);
					stringBuilder6.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder7 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(33, 3, stringBuilder2);
					handler.AppendLiteral("  - Tiet dien sau toi uu: ");
					handler.AppendFormatted(item4.SectionName);
					handler.AppendLiteral(" (");
					handler.AppendFormatted(double_17);
					handler.AppendLiteral("x");
					handler.AppendFormatted(double_18);
					handler.AppendLiteral(" mm)");
					stringBuilder7.AppendLine(ref handler);
					stringBuilder.AppendLine("  - Vat lieu:");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder8 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(54, 4, stringBuilder2);
					handler.AppendLiteral("    + Be tong: ");
					handler.AppendFormatted(SelectedConcrete);
					handler.AppendLiteral(" (Rb = ");
					handler.AppendFormatted(double_10, "F1");
					handler.AppendLiteral(" MPa, Rbt,ser = ");
					handler.AppendFormatted(double_12, "F2");
					handler.AppendLiteral(" MPa, Eb = ");
					handler.AppendFormatted(double_13, "F0");
					handler.AppendLiteral(" MPa)");
					stringBuilder8.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder9 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(43, 3, stringBuilder2);
					handler.AppendLiteral("    + Cot thep doc: ");
					handler.AppendFormatted(SelectedLongitudinalRebar);
					handler.AppendLiteral(" (Rs = ");
					handler.AppendFormatted(double_15, "F0");
					handler.AppendLiteral(" MPa, Es = ");
					handler.AppendFormatted(double_14, "F0");
					handler.AppendLiteral(" MPa)");
					stringBuilder9.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder10 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
					handler.AppendLiteral("    + Cot thep dai: ");
					handler.AppendFormatted(SelectedStirrupRebar);
					stringBuilder10.AppendLine(ref handler);
					stringBuilder.AppendLine("");
					stringBuilder.AppendLine("[Green]2. NOI LUC THIET KE (ULS)[/Green]");
					stringBuilder.AppendLine("[Green]--------------------------------------------------------------------------------[/Green]");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder11 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
					handler.AppendLiteral("  - Momen goi trai (M_left) : ");
					handler.AppendFormatted(num, "F2");
					handler.AppendLiteral(" kNm");
					stringBuilder11.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder12 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
					handler.AppendLiteral("  - Momen nhip (M_span)     : ");
					handler.AppendFormatted(num2, "F2");
					handler.AppendLiteral(" kNm");
					stringBuilder12.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder13 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
					handler.AppendLiteral("  - Momen goi phai (M_right): ");
					handler.AppendFormatted(num3, "F2");
					handler.AppendLiteral(" kNm");
					stringBuilder13.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder14 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
					handler.AppendLiteral("  - Luc cat lon nhat (Q)    : ");
					handler.AppendFormatted(num4, "F2");
					handler.AppendLiteral(" kN");
					stringBuilder14.AppendLine(ref handler);
					stringBuilder.AppendLine("");
					stringBuilder.AppendLine("[Green]3. TINH TOAN COT THEP DOC (TCVN 5574:2018)[/Green]");
					stringBuilder.AppendLine("[Green]--------------------------------------------------------------------------------[/Green]");
					stringBuilder.AppendLine("  Cong thuc tinh ULS:");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder15 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(52, 4, stringBuilder2);
					handler.AppendLiteral("    [Yellow]ho = h - cover = ");
					handler.AppendFormatted(double_18);
					handler.AppendLiteral(" - ");
					handler.AppendFormatted(CoverBeams);
					handler.AppendLiteral(" = ");
					handler.AppendFormatted(double_18 - CoverBeams);
					handler.AppendLiteral(" mm = ");
					handler.AppendFormatted(num29, "F3");
					handler.AppendLiteral(" m[/Yellow]");
					stringBuilder15.AppendLine(ref handler);
					stringBuilder.AppendLine("    [Yellow]alpha_R = xi_R * (1 - 0.5 * xi_R) = 0.533 * (1 - 0.5 * 0.533) = 0.391[/Yellow]");
					stringBuilder.AppendLine("    [Yellow]alpha_m = M / (Rb * b * ho^2)[/Yellow]");
					stringBuilder.AppendLine("    Neu alpha_m <= alpha_R:");
					stringBuilder.AppendLine("      [Yellow]zeta = 0.5 * (1 + sqrt(1 - 2 * alpha_m))[/Yellow]");
					stringBuilder.AppendLine("      [Yellow]As_req = M / (Rs * zeta * ho)[/Yellow]");
					stringBuilder.AppendLine("");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder16 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
					handler.AppendLiteral("  [Cyan]+ GOI TRAI (M = ");
					handler.AppendFormatted(num, "F2");
					handler.AppendLiteral(" kNm):[/Cyan]");
					stringBuilder16.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder17 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(57, 6, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]alpha_m = ");
					handler.AppendFormatted(num, "F2");
					handler.AppendLiteral("*10^6 / (");
					handler.AppendFormatted(double_10, "F1");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(double_17, "F0");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(double_18 - CoverBeams, "F0");
					handler.AppendLiteral("^2) = ");
					handler.AppendFormatted(num33, "F4");
					handler.AppendLiteral("[/Yellow] (");
					handler.AppendFormatted(value6);
					handler.AppendLiteral(")");
					stringBuilder17.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder18 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]zeta = ");
					handler.AppendFormatted(num34, "F4");
					handler.AppendLiteral("[/Yellow]");
					stringBuilder18.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder19 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
					handler.AppendLiteral("    - As_req (ULS strength)  = ");
					handler.AppendFormatted(value, "F2");
					handler.AppendLiteral(" cm2");
					stringBuilder19.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder20 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
					handler.AppendLiteral("    - As_req (SLS + Min)     = ");
					handler.AppendFormatted(num16, "F2");
					handler.AppendLiteral(" cm2");
					stringBuilder20.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder21 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(64, 3, stringBuilder2);
					handler.AppendLiteral("    - Bo tri cot thep: [Orange]");
					handler.AppendFormatted(text2);
					handler.AppendLiteral("[/Orange] (As_act = ");
					handler.AppendFormatted(num19, "F2");
					handler.AppendLiteral(" cm2, mu = ");
					handler.AppendFormatted(num20 * 100.0, "F2");
					handler.AppendLiteral("%)");
					stringBuilder21.AppendLine(ref handler);
					stringBuilder.AppendLine("");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder22 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
					handler.AppendLiteral("  [Cyan]+ NHIP (M = ");
					handler.AppendFormatted(num2, "F2");
					handler.AppendLiteral(" kNm):[/Cyan]");
					stringBuilder22.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder23 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(57, 6, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]alpha_m = ");
					handler.AppendFormatted(num2, "F2");
					handler.AppendLiteral("*10^6 / (");
					handler.AppendFormatted(double_10, "F1");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(double_17, "F0");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(double_18 - CoverBeams, "F0");
					handler.AppendLiteral("^2) = ");
					handler.AppendFormatted(num35, "F4");
					handler.AppendLiteral("[/Yellow] (");
					handler.AppendFormatted(value7);
					handler.AppendLiteral(")");
					stringBuilder23.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder24 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]zeta = ");
					handler.AppendFormatted(num36, "F4");
					handler.AppendLiteral("[/Yellow]");
					stringBuilder24.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder25 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
					handler.AppendLiteral("    - As_req (ULS strength)  = ");
					handler.AppendFormatted(value2, "F2");
					handler.AppendLiteral(" cm2");
					stringBuilder25.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder26 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
					handler.AppendLiteral("    - As_req (SLS + Min)     = ");
					handler.AppendFormatted(num17, "F2");
					handler.AppendLiteral(" cm2");
					stringBuilder26.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder27 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(64, 3, stringBuilder2);
					handler.AppendLiteral("    - Bo tri cot thep: [Orange]");
					handler.AppendFormatted(text3);
					handler.AppendLiteral("[/Orange] (As_act = ");
					handler.AppendFormatted(num21, "F2");
					handler.AppendLiteral(" cm2, mu = ");
					handler.AppendFormatted(num22 * 100.0, "F2");
					handler.AppendLiteral("%)");
					stringBuilder27.AppendLine(ref handler);
					stringBuilder.AppendLine("");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder28 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
					handler.AppendLiteral("  [Cyan]+ GOI PHAI (M = ");
					handler.AppendFormatted(num3, "F2");
					handler.AppendLiteral(" kNm):[/Cyan]");
					stringBuilder28.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder29 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(57, 6, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]alpha_m = ");
					handler.AppendFormatted(num3, "F2");
					handler.AppendLiteral("*10^6 / (");
					handler.AppendFormatted(double_10, "F1");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(double_17, "F0");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(double_18 - CoverBeams, "F0");
					handler.AppendLiteral("^2) = ");
					handler.AppendFormatted(num37, "F4");
					handler.AppendLiteral("[/Yellow] (");
					handler.AppendFormatted(value8);
					handler.AppendLiteral(")");
					stringBuilder29.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder30 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]zeta = ");
					handler.AppendFormatted(num38, "F4");
					handler.AppendLiteral("[/Yellow]");
					stringBuilder30.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder31 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
					handler.AppendLiteral("    - As_req (ULS strength)  = ");
					handler.AppendFormatted(value3, "F2");
					handler.AppendLiteral(" cm2");
					stringBuilder31.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder32 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
					handler.AppendLiteral("    - As_req (SLS + Min)     = ");
					handler.AppendFormatted(num18, "F2");
					handler.AppendLiteral(" cm2");
					stringBuilder32.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder33 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(64, 3, stringBuilder2);
					handler.AppendLiteral("    - Bo tri cot thep: [Orange]");
					handler.AppendFormatted(text4);
					handler.AppendLiteral("[/Orange] (As_act = ");
					handler.AppendFormatted(num23, "F2");
					handler.AppendLiteral(" cm2, mu = ");
					handler.AppendFormatted(num24 * 100.0, "F2");
					handler.AppendLiteral("%)");
					stringBuilder33.AppendLine(ref handler);
					stringBuilder.AppendLine("");
					stringBuilder.AppendLine("[Green]4. TINH TOAN COT THEP DAI (ULS)[/Green]");
					stringBuilder.AppendLine("[Green]--------------------------------------------------------------------------------[/Green]");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder34 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder2);
					handler.AppendLiteral("  - Luc cat thiet ke Q = ");
					handler.AppendFormatted(num4, "F2");
					handler.AppendLiteral(" kN");
					stringBuilder34.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder35 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder2);
					handler.AppendLiteral("  - Trang thai chiu luc cat: [Orange]");
					handler.AppendFormatted(item2);
					handler.AppendLiteral("[/Orange]");
					stringBuilder35.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder36 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(31, 1, stringBuilder2);
					handler.AppendLiteral("  - Khoang cach dai tinh toan: ");
					handler.AppendFormatted(value12);
					stringBuilder36.AppendLine(ref handler);
					stringBuilder.AppendLine("");
					stringBuilder.AppendLine("[Green]5. KIEM TRA TRANG THAI GIOI HAN THU HAI (SLS)[/Green]");
					stringBuilder.AppendLine("[Green]--------------------------------------------------------------------------------[/Green]");
					stringBuilder.AppendLine("  [Cyan]A. KIEM TRA BE RONG VET NUT (acrc_lim: Ngan han <= 0.3mm, Dai han <= 0.2mm)[/Cyan]");
					stringBuilder.AppendLine("  Cong thuc: [Yellow]acrc = phi1 * phi2 * phi3 * psiS * (sigmaS / Es) * ls[/Yellow]");
					stringBuilder.AppendLine("  Trong do: phi1 = 1.0 (ngan han), 1.4 (dai han); phi2 = 0.5; phi3 = 1.0");
					stringBuilder.AppendLine("            ls = Khoang cach truyen luc, sigmaS = Ung suat cot thep");
					stringBuilder.AppendLine("            psiS = He so phan bo nut = 1.0 - 0.8 * Mcrc / Mser");
					stringBuilder.AppendLine("");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder37 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(64, 3, stringBuilder2);
					handler.AppendLiteral("  [Cyan]+ GOI TRAI:[/Cyan] (As = ");
					handler.AppendFormatted(num19, "F2");
					handler.AppendLiteral(" cm2, Mser = ");
					handler.AppendFormatted(cq4s2nbBd482YfmZw5G.Mser, "F2");
					handler.AppendLiteral(" kNm, Mcrc = ");
					handler.AppendFormatted(cq4s2nbBd482YfmZw5G.Mcrc, "F2");
					handler.AppendLiteral(" kNm)");
					stringBuilder37.AppendLine(ref handler);
					if (cq4s2nbBd482YfmZw5G.Mser > cq4s2nbBd482YfmZw5G.Mcrc)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder38 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(68, 2, stringBuilder2);
						handler.AppendLiteral("    - Abt = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G.Abt, "F0");
						handler.AppendLiteral(" mm2, [Yellow]ls = 0.5 * Abt * d_bar / As = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G.Ls, "F1");
						handler.AppendLiteral(" mm[/Yellow]");
						stringBuilder38.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder39 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
						handler.AppendLiteral("    - Ngan han: [Yellow]psiS = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G.PsiS2, "F3");
						handler.AppendLiteral(", yc = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G.Yc2, "F1");
						handler.AppendLiteral(" mm, Ired = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G.Ired2, "E2");
						handler.AppendLiteral(" mm4, sigmaS = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G.SigmaS2, "F1");
						handler.AppendLiteral(" MPa[/Yellow]");
						stringBuilder39.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder40 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(59, 1, stringBuilder2);
						handler.AppendLiteral("      => [Orange]acrc_short = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G.CrackShort, "F3");
						handler.AppendLiteral(" mm[/Orange] <= 0.3 mm -> Dat");
						stringBuilder40.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder41 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
						handler.AppendLiteral("    - Dai han:  [Yellow]psiS = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G.PsiS1, "F3");
						handler.AppendLiteral(", yc = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G.Yc1, "F1");
						handler.AppendLiteral(" mm, Ired = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G.Ired1, "E2");
						handler.AppendLiteral(" mm4, sigmaS = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G.SigmaS1, "F1");
						handler.AppendLiteral(" MPa[/Yellow]");
						stringBuilder41.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder42 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(58, 1, stringBuilder2);
						handler.AppendLiteral("      => [Orange]acrc_long = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G.CrackLong, "F3");
						handler.AppendLiteral(" mm[/Orange] <= 0.2 mm -> Dat");
						stringBuilder42.AppendLine(ref handler);
					}
					else
					{
						stringBuilder.AppendLine("    - Mser <= Mcrc -> [Green]Tiet dien chua nut. Dat[/Green]");
					}
					stringBuilder.AppendLine("");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder43 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(60, 3, stringBuilder2);
					handler.AppendLiteral("  [Cyan]+ NHIP:[/Cyan] (As = ");
					handler.AppendFormatted(num21, "F2");
					handler.AppendLiteral(" cm2, Mser = ");
					handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.Mser, "F2");
					handler.AppendLiteral(" kNm, Mcrc = ");
					handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.Mcrc, "F2");
					handler.AppendLiteral(" kNm)");
					stringBuilder43.AppendLine(ref handler);
					if (cq4s2nbBd482YfmZw5G2.Mser > cq4s2nbBd482YfmZw5G2.Mcrc)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder44 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(68, 2, stringBuilder2);
						handler.AppendLiteral("    - Abt = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.Abt, "F0");
						handler.AppendLiteral(" mm2, [Yellow]ls = 0.5 * Abt * d_bar / As = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.Ls, "F1");
						handler.AppendLiteral(" mm[/Yellow]");
						stringBuilder44.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder45 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
						handler.AppendLiteral("    - Ngan han: [Yellow]psiS = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.PsiS2, "F3");
						handler.AppendLiteral(", yc = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.Yc2, "F1");
						handler.AppendLiteral(" mm, Ired = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.Ired2, "E2");
						handler.AppendLiteral(" mm4, sigmaS = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.SigmaS2, "F1");
						handler.AppendLiteral(" MPa[/Yellow]");
						stringBuilder45.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder46 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(59, 1, stringBuilder2);
						handler.AppendLiteral("      => [Orange]acrc_short = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.CrackShort, "F3");
						handler.AppendLiteral(" mm[/Orange] <= 0.3 mm -> Dat");
						stringBuilder46.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder47 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
						handler.AppendLiteral("    - Dai han:  [Yellow]psiS = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.PsiS1, "F3");
						handler.AppendLiteral(", yc = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.Yc1, "F1");
						handler.AppendLiteral(" mm, Ired = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.Ired1, "E2");
						handler.AppendLiteral(" mm4, sigmaS = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.SigmaS1, "F1");
						handler.AppendLiteral(" MPa[/Yellow]");
						stringBuilder47.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder48 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(58, 1, stringBuilder2);
						handler.AppendLiteral("      => [Orange]acrc_long = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G2.CrackLong, "F3");
						handler.AppendLiteral(" mm[/Orange] <= 0.2 mm -> Dat");
						stringBuilder48.AppendLine(ref handler);
					}
					else
					{
						stringBuilder.AppendLine("    - Mser <= Mcrc -> [Green]Tiet dien chua nut. Dat[/Green]");
					}
					stringBuilder.AppendLine("");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder49 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(64, 3, stringBuilder2);
					handler.AppendLiteral("  [Cyan]+ GOI PHAI:[/Cyan] (As = ");
					handler.AppendFormatted(num23, "F2");
					handler.AppendLiteral(" cm2, Mser = ");
					handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.Mser, "F2");
					handler.AppendLiteral(" kNm, Mcrc = ");
					handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.Mcrc, "F2");
					handler.AppendLiteral(" kNm)");
					stringBuilder49.AppendLine(ref handler);
					if (cq4s2nbBd482YfmZw5G3.Mser > cq4s2nbBd482YfmZw5G3.Mcrc)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder50 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(68, 2, stringBuilder2);
						handler.AppendLiteral("    - Abt = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.Abt, "F0");
						handler.AppendLiteral(" mm2, [Yellow]ls = 0.5 * Abt * d_bar / As = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.Ls, "F1");
						handler.AppendLiteral(" mm[/Yellow]");
						stringBuilder50.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder51 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
						handler.AppendLiteral("    - Ngan han: [Yellow]psiS = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.PsiS2, "F3");
						handler.AppendLiteral(", yc = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.Yc2, "F1");
						handler.AppendLiteral(" mm, Ired = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.Ired2, "E2");
						handler.AppendLiteral(" mm4, sigmaS = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.SigmaS2, "F1");
						handler.AppendLiteral(" MPa[/Yellow]");
						stringBuilder51.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder52 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(59, 1, stringBuilder2);
						handler.AppendLiteral("      => [Orange]acrc_short = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.CrackShort, "F3");
						handler.AppendLiteral(" mm[/Orange] <= 0.3 mm -> Dat");
						stringBuilder52.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder53 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
						handler.AppendLiteral("    - Dai han:  [Yellow]psiS = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.PsiS1, "F3");
						handler.AppendLiteral(", yc = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.Yc1, "F1");
						handler.AppendLiteral(" mm, Ired = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.Ired1, "E2");
						handler.AppendLiteral(" mm4, sigmaS = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.SigmaS1, "F1");
						handler.AppendLiteral(" MPa[/Yellow]");
						stringBuilder53.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder54 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(58, 1, stringBuilder2);
						handler.AppendLiteral("      => [Orange]acrc_long = ");
						handler.AppendFormatted(cq4s2nbBd482YfmZw5G3.CrackLong, "F3");
						handler.AppendLiteral(" mm[/Orange] <= 0.2 mm -> Dat");
						stringBuilder54.AppendLine(ref handler);
					}
					else
					{
						stringBuilder.AppendLine("    - Mser <= Mcrc -> [Green]Tiet dien chua nut. Dat[/Green]");
					}
					stringBuilder.AppendLine("");
					stringBuilder.AppendLine("  [Cyan]B. KIEM TRA DO VONG (Giua nhip L = " + item4.Length.ToString("F0") + " mm, f_lim = L / 200 = " + value5.ToString("F1") + " mm)[/Cyan]");
					stringBuilder.AppendLine("  Cong thuc: [Yellow]f_total = f_S - f_dhS + f_dhL[/Yellow]");
					stringBuilder.AppendLine("  Trong do: f_S = kf * Mser * L^2 / EI_S (do vong ngan han duoi toan bo tai)");
					stringBuilder.AppendLine("            f_dhS = kf * Mdh * L^2 / EI_dhS (do vong ngan han duoi tai dai han)");
					stringBuilder.AppendLine("            f_dhL = kf * Mdh * L^2 / EI_dhL (do vong dai han duoi tai dai han)");
					stringBuilder.AppendLine("            kf = 1/12 (he so do vong cho dam lien tuc)");
					stringBuilder.AppendLine("");
					stringBuilder.AppendLine("  Gia tri tinh toan o giua nhip:");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder55 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(29, 2, stringBuilder2);
					handler.AppendLiteral("    - Mser = ");
					handler.AppendFormatted(b3HnHbbGr83fuGcg4X9F.Mser, "F2");
					handler.AppendLiteral(" kNm, Mdh = ");
					handler.AppendFormatted(b3HnHbbGr83fuGcg4X9F.Mdh, "F2");
					handler.AppendLiteral(" kNm");
					stringBuilder55.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder56 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(55, 1, stringBuilder2);
					handler.AppendLiteral("    - Mcrc = ");
					handler.AppendFormatted(b3HnHbbGr83fuGcg4X9F.Mcrc, "F2");
					handler.AppendLiteral(" kNm (Mser > Mcrc -> Tiet dien co vet nut)");
					stringBuilder56.AppendLine(ref handler);
					stringBuilder.AppendLine("    - Do cung chong uon ngan han toan phan (EI_S):");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder57 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(50, 2, stringBuilder2);
					handler.AppendLiteral("      n_short = ");
					handler.AppendFormatted(b3HnHbbGr83fuGcg4X9F.NShort, "F2");
					handler.AppendLiteral(" => [Yellow]EI_S = ");
					handler.AppendFormatted(b3HnHbbGr83fuGcg4X9F.EIS, "E2");
					handler.AppendLiteral(" N.mm2[/Yellow]");
					stringBuilder57.AppendLine(ref handler);
					stringBuilder.AppendLine("    - Do cung chong uon ngan han duoi tai dai han (EI_dhS):");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder58 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
					handler.AppendLiteral("      => [Yellow]EI_dhS = ");
					handler.AppendFormatted(b3HnHbbGr83fuGcg4X9F.EIdhS, "E2");
					handler.AppendLiteral(" N.mm2[/Yellow]");
					stringBuilder58.AppendLine(ref handler);
					stringBuilder.AppendLine("    - Do cung chong uon dai han duoi tai dai han (EI_dhL):");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder59 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(51, 2, stringBuilder2);
					handler.AppendLiteral("      n_long = ");
					handler.AppendFormatted(b3HnHbbGr83fuGcg4X9F.NLong, "F2");
					handler.AppendLiteral(" => [Yellow]EI_dhL = ");
					handler.AppendFormatted(b3HnHbbGr83fuGcg4X9F.EIdhL, "E2");
					handler.AppendLiteral(" N.mm2[/Yellow]");
					stringBuilder59.AppendLine(ref handler);
					stringBuilder.AppendLine("");
					stringBuilder.AppendLine("  Do vong thanh phan:");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder60 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(63, 1, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]f_S = (1/12) * (Mser * L^2) / EI_S = ");
					handler.AppendFormatted(b3HnHbbGr83fuGcg4X9F.FS, "F1");
					handler.AppendLiteral(" mm[/Yellow]");
					stringBuilder60.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder61 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(66, 1, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]f_dhS = (1/12) * (Mdh * L^2) / EI_dhS = ");
					handler.AppendFormatted(b3HnHbbGr83fuGcg4X9F.FDhS, "F1");
					handler.AppendLiteral(" mm[/Yellow]");
					stringBuilder61.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder62 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(66, 1, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]f_dhL = (1/12) * (Mdh * L^2) / EI_dhL = ");
					handler.AppendFormatted(b3HnHbbGr83fuGcg4X9F.FDhL, "F1");
					handler.AppendLiteral(" mm[/Yellow]");
					stringBuilder62.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder63 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(59, 1, stringBuilder2);
					handler.AppendLiteral("    => [Orange]f_total = f_S - f_dhS + f_dhL = ");
					handler.AppendFormatted(b3HnHbbGr83fuGcg4X9F.FTotal, "F1");
					handler.AppendLiteral(" mm[/Orange]");
					stringBuilder63.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder64 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(47, 3, stringBuilder2);
					handler.AppendLiteral("    => Ket qua: ");
					handler.AppendFormatted(value4);
					handler.AppendLiteral(" (f_total = ");
					handler.AppendFormatted(b3HnHbbGr83fuGcg4X9F.FTotal, "F1");
					handler.AppendLiteral(" mm <= limit = ");
					handler.AppendFormatted(value5, "F1");
					handler.AppendLiteral(" mm)");
					stringBuilder64.AppendLine(ref handler);
					stringBuilder.AppendLine("");
					stringBuilder.AppendLine("  [Cyan]C. KIEM TRA MOMEN GIOI HAN MGH (Kha nang chiu luc thuc te)[/Cyan]");
					stringBuilder.AppendLine("  Cong thuc: [Yellow]Mgh = Rb * b * x * (ho - 0.5 * x)[/Yellow]");
					stringBuilder.AppendLine("  Trong do:  [Yellow]x = (Rs * As) / (Rb * b)[/Yellow]");
					stringBuilder.AppendLine("             [Yellow]xi = x / ho[/Yellow] (lay x = xi_R * ho neu xi > xi_R = 0.533)");
					stringBuilder.AppendLine("");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder65 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
					handler.AppendLiteral("  [Cyan]+ Goi Trai:[/Cyan] As = ");
					handler.AppendFormatted(num19, "F2");
					handler.AppendLiteral(" cm2");
					stringBuilder65.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder66 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(52, 5, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]x = (");
					handler.AppendFormatted(double_15, "F0");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(num19, "F2");
					handler.AppendLiteral(" * 100) / (");
					handler.AppendFormatted(double_10, "F1");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(double_17, "F0");
					handler.AppendLiteral(") = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN.X, "F1");
					handler.AppendLiteral(" mm[/Yellow]");
					stringBuilder66.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder67 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(52, 3, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]xi = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN.X, "F1");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN.Ho, "F1");
					handler.AppendLiteral(" = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN.Xi, "F3");
					handler.AppendLiteral("[/Yellow] (<= 0.533 -> Dat)");
					stringBuilder67.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder68 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(63, 6, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]Mgh = ");
					handler.AppendFormatted(double_10, "F1");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(double_17, "F0");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN.X, "F1");
					handler.AppendLiteral(" * (");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN.Ho, "F1");
					handler.AppendLiteral(" - 0.5 * ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN.X, "F1");
					handler.AppendLiteral(") / 10^6 = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN.Mgh, "F1");
					handler.AppendLiteral(" kNm[/Yellow]");
					stringBuilder68.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder69 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
					handler.AppendLiteral("    => M_left = ");
					handler.AppendFormatted(num, "F1");
					handler.AppendLiteral(" kNm <= Mgh = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN.Mgh, "F1");
					handler.AppendLiteral(" kNm -> ");
					handler.AppendFormatted(value9);
					stringBuilder69.AppendLine(ref handler);
					stringBuilder.AppendLine("");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder70 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
					handler.AppendLiteral("  [Cyan]+ Nhip:[/Cyan] As = ");
					handler.AppendFormatted(num21, "F2");
					handler.AppendLiteral(" cm2");
					stringBuilder70.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder71 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(52, 5, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]x = (");
					handler.AppendFormatted(double_15, "F0");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(num21, "F2");
					handler.AppendLiteral(" * 100) / (");
					handler.AppendFormatted(double_10, "F1");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(double_17, "F0");
					handler.AppendLiteral(") = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN2.X, "F1");
					handler.AppendLiteral(" mm[/Yellow]");
					stringBuilder71.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder72 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(52, 3, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]xi = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN2.X, "F1");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN2.Ho, "F1");
					handler.AppendLiteral(" = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN2.Xi, "F3");
					handler.AppendLiteral("[/Yellow] (<= 0.533 -> Dat)");
					stringBuilder72.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder73 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(63, 6, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]Mgh = ");
					handler.AppendFormatted(double_10, "F1");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(double_17, "F0");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN2.X, "F1");
					handler.AppendLiteral(" * (");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN2.Ho, "F1");
					handler.AppendLiteral(" - 0.5 * ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN2.X, "F1");
					handler.AppendLiteral(") / 10^6 = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN2.Mgh, "F1");
					handler.AppendLiteral(" kNm[/Yellow]");
					stringBuilder73.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder74 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
					handler.AppendLiteral("    => M_span = ");
					handler.AppendFormatted(num2, "F1");
					handler.AppendLiteral(" kNm <= Mgh = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN2.Mgh, "F1");
					handler.AppendLiteral(" kNm -> ");
					handler.AppendFormatted(value10);
					stringBuilder74.AppendLine(ref handler);
					stringBuilder.AppendLine("");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder75 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
					handler.AppendLiteral("  [Cyan]+ Goi Phai:[/Cyan] As = ");
					handler.AppendFormatted(num23, "F2");
					handler.AppendLiteral(" cm2");
					stringBuilder75.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder76 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(52, 5, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]x = (");
					handler.AppendFormatted(double_15, "F0");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(num23, "F2");
					handler.AppendLiteral(" * 100) / (");
					handler.AppendFormatted(double_10, "F1");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(double_17, "F0");
					handler.AppendLiteral(") = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN3.X, "F1");
					handler.AppendLiteral(" mm[/Yellow]");
					stringBuilder76.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder77 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(52, 3, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]xi = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN3.X, "F1");
					handler.AppendLiteral(" / ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN3.Ho, "F1");
					handler.AppendLiteral(" = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN3.Xi, "F3");
					handler.AppendLiteral("[/Yellow] (<= 0.533 -> Dat)");
					stringBuilder77.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder78 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(63, 6, stringBuilder2);
					handler.AppendLiteral("    - [Yellow]Mgh = ");
					handler.AppendFormatted(double_10, "F1");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(double_17, "F0");
					handler.AppendLiteral(" * ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN3.X, "F1");
					handler.AppendLiteral(" * (");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN3.Ho, "F1");
					handler.AppendLiteral(" - 0.5 * ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN3.X, "F1");
					handler.AppendLiteral(") / 10^6 = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN3.Mgh, "F1");
					handler.AppendLiteral(" kNm[/Yellow]");
					stringBuilder78.AppendLine(ref handler);
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder79 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(39, 3, stringBuilder2);
					handler.AppendLiteral("    => M_right = ");
					handler.AppendFormatted(num3, "F1");
					handler.AppendLiteral(" kNm <= Mgh = ");
					handler.AppendFormatted(uEY2n8bBg9XT78OdJfN3.Mgh, "F1");
					handler.AppendLiteral(" kNm -> ");
					handler.AppendFormatted(value11);
					stringBuilder79.AppendLine(ref handler);
					stringBuilder.AppendLine("");
					stringBuilder.AppendLine("[Blue]================================================================================[/Blue]");
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder80 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
					handler.AppendLiteral("[Blue]KET LUAN: ");
					handler.AppendFormatted(value13);
					handler.AppendLiteral("[/Blue]");
					stringBuilder80.AppendLine(ref handler);
					stringBuilder.AppendLine("[Blue]================================================================================[/Blue]");
					string thuyetMinhDetail = stringBuilder.ToString();
					HjGbwWOG8OM.Add(new OtpgTFbh5GIQ3cxYWt7u
					{
						Name = item4.Name,
						Label = item4.Label,
						Storey = item4.Storey,
						GroupLabel = item3.GroupLabel,
						InitSec = text5,
						FinalSec = item4.SectionName,
						MLeft = num,
						MSpan = num2,
						MRight = num3,
						RebarLeft = rebarLeft,
						RebarSpan = rebarSpan,
						RebarRight = rebarRight,
						MuMax = muMax,
						Shear = num4,
						Stirrup = text,
						CrackShort = num5,
						CrackLong = num6,
						Deflection = num7,
						DeflectionLimit = num8,
						MghLeft = num12,
						MghSpan = num13,
						MghRight = num14,
						FsMin = num15,
						Status = text6,
						ThuyetMinhDetail = thuyetMinhDetail
					});
				}
			}
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				BeamResults.Clear();
				foreach (OtpgTFbh5GIQ3cxYWt7u item5 in HjGbwWOG8OM)
				{
					BeamResults.Add(item5);
				}
			}));
			string text7 = ((!string.IsNullOrEmpty(ExportPath)) ? ExportPath : "");
			if (!Directory.Exists(text7))
			{
				Directory.CreateDirectory(text7);
			}
			string text8 = Path.Combine(text7, "BaoCao_ToiUu_Dam_Robot.xlsx");
			Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				dynamic val4 = Activator.CreateInstance(typeFromProgID);
				val4.Visible = false;
				val4.DisplayAlerts = false;
				dynamic val5 = val4.Workbooks;
				dynamic val6 = val5.Add();
				dynamic val7 = val6.Sheets[1];
				val7.Name = "Dam Toi Uu";
				val7.Views.SheetView[1].ShowGridLines = true;
				val7.Cells[1, 1] = "THUYET MINH TINH TOAN & TOI UU HOA TIET DIEN DAM (ROBOT)";
				val7.Range["A1", "X1"].Merge();
				val7.Range["A1", "X1"].Font.Name = "Segoe UI";
				val7.Range["A1", "X1"].Font.Size = 16;
				val7.Range["A1", "X1"].Font.Bold = true;
				val7.Range["A1", "X1"].Font.Color = 6108699;
				val7.Range["A1", "X1"].HorizontalAlignment = -4108;
				val7.Cells[3, 1] = "Tieu chuan thiet ke:";
				val7.Cells[3, 2] = "TCVN 5574:2018";
				val7.Cells[4, 1] = "Vat lieu Be tong:";
				val7.Cells[4, 2] = $"{SelectedConcrete} (Rb = {double_10:F1} MPa, RbtSer = {double_12:F2} MPa, Rbn = {double_11:F1} MPa)";
				val7.Cells[5, 1] = "Thep chu doc:";
				val7.Cells[5, 2] = $"{SelectedLongitudinalRebar} (Rs = {double_15:F0} MPa, Es = {double_14:F0} MPa)";
				val7.Cells[6, 1] = "Thep dai:";
				val7.Cells[6, 2] = $"{SelectedStirrupRebar} (Rsw = {MaterialPropertyTables.yBfjIkkTI0I(SelectedStirrupRebar).Rsw:F0} MPa)";
				for (int num39 = 3; num39 <= 6; num39++)
				{
					val7.Cells[num39, 1].Font.Name = "Segoe UI";
					val7.Cells[num39, 1].Font.Bold = true;
					val7.Cells[num39, 2].Font.Name = "Segoe UI";
				}
				string[] array = new string[24]
				{
					"STT", "ID Dam", "Tang", "Truc dinh vi", "Tiet dien dau (mm)", "Tiet dien toi uu (mm)", "Moment GoiT (kNm)", "Moment Nhip (kNm)", "Moment GoiP (kNm)", "Thep Goi Trai",
					"Thep Nhip", "Thep Goi Phai", "Mgh GoiT (kNm)", "Mgh Nhip (kNm)", "Mgh GoiP (kNm)", "He so an toan FS", "Ham luong mu max (%)", "Luc cat Q (kN)", "Cot dai thiet ke", "Nut ngan han acrc,S (mm)",
					"Nut dai han acrc,L (mm)", "Do vong f (mm)", "Do vong [f] (mm)", "Trang thai toi uu"
				};
				for (int num40 = 1; num40 <= array.Length; num40++)
				{
					dynamic val8 = val7.Cells[8, num40];
					val8.Value = array[num40 - 1];
					val8.Font.Name = "Segoe UI";
					val8.Font.Bold = true;
					val8.Font.Color = 16777215;
					val8.Interior.Color = 6108699;
					val8.HorizontalAlignment = -4108;
					val8.VerticalAlignment = -4108;
				}
				int num41 = 9;
				int num42 = 1;
				foreach (OtpgTFbh5GIQ3cxYWt7u item6 in HjGbwWOG8OM)
				{
					val7.Cells[num41, 1] = num42++;
					val7.Cells[num41, 2] = item6.Label;
					val7.Cells[num41, 3] = item6.Storey;
					val7.Cells[num41, 4] = item6.GroupLabel;
					val7.Cells[num41, 5] = item6.InitSec;
					val7.Cells[num41, 6] = item6.FinalSec;
					val7.Cells[num41, 7] = item6.MLeft;
					val7.Cells[num41, 8] = item6.MSpan;
					val7.Cells[num41, 9] = item6.MRight;
					val7.Cells[num41, 10] = item6.RebarLeft;
					val7.Cells[num41, 11] = item6.RebarSpan;
					val7.Cells[num41, 12] = item6.RebarRight;
					val7.Cells[num41, 13] = item6.MghLeft;
					val7.Cells[num41, 14] = item6.MghSpan;
					val7.Cells[num41, 15] = item6.MghRight;
					val7.Cells[num41, 16] = item6.FsMin;
					val7.Cells[num41, 17] = item6.MuMax / 100.0;
					val7.Cells[num41, 18] = item6.Shear;
					val7.Cells[num41, 19] = item6.Stirrup;
					val7.Cells[num41, 20] = item6.CrackShort;
					val7.Cells[num41, 21] = item6.CrackLong;
					val7.Cells[num41, 22] = item6.Deflection;
					val7.Cells[num41, 23] = item6.DeflectionLimit;
					val7.Cells[num41, 24] = item6.Status;
					val7.Cells[num41, 7].NumberFormat = "#,##0.0";
					val7.Cells[num41, 8].NumberFormat = "#,##0.0";
					val7.Cells[num41, 9].NumberFormat = "#,##0.0";
					val7.Cells[num41, 13].NumberFormat = "#,##0.0";
					val7.Cells[num41, 14].NumberFormat = "#,##0.0";
					val7.Cells[num41, 15].NumberFormat = "#,##0.0";
					val7.Cells[num41, 16].NumberFormat = "0.00";
					val7.Cells[num41, 17].NumberFormat = "0.00%";
					val7.Cells[num41, 18].NumberFormat = "#,##0.0";
					val7.Cells[num41, 20].NumberFormat = "0.000";
					val7.Cells[num41, 21].NumberFormat = "0.000";
					val7.Cells[num41, 22].NumberFormat = "0.0";
					val7.Cells[num41, 23].NumberFormat = "0.0";
					dynamic val9 = val7.Cells[num41, 24];
					val9.Font.Bold = true;
					if (item6.Status.Contains("Tang"))
					{
						val9.Font.Color = 192;
						val9.Interior.Color = 15263997;
					}
					else if (item6.Status.Contains("Giam"))
					{
						val9.Font.Color = 32768;
						val9.Interior.Color = 14612460;
					}
					for (int num43 = 1; num43 <= 24; num43++)
					{
						val7.Cells[num41, num43].Font.Name = "Segoe UI";
						val7.Cells[num41, num43].Borders.LineStyle = 1;
					}
					num41++;
				}
				val7.Columns.AutoFit();
				val6.SaveAs(text8);
				val6.Close();
				val4.Quit();
				Log("Da xuat thuyet minh thiet ke dam ra file Excel tai: " + text8);
			}
			else
			{
				Log("Khong tim thay MS Excel tren may de xuat bao cao.");
			}
		}
		catch (Exception ex)
		{
			Log("Loi khi xuat bao cao Excel Dam: " + ex.Message);
		}
	}

	private void UtmxtjFGQly(List<k4aF6dbh92eDbGju8bx7> list_2, List<string> list_3, Dictionary<string, string> dictionary_0, double double_10, double double_11, double double_12, double double_13, double double_14)
	{
		try
		{
			List<G5LwLibwClHp9JRYuyVm> CqKbwulW20N = new List<G5LwLibwClHp9JRYuyVm>();
			foreach (k4aF6dbh92eDbGju8bx7 item2 in list_2)
			{
				WsExpqTySlp(item2.SectionName, out var double_15, out var double_16);
				List<UYadBSbhbcOP2e2BjjEJ> list = QVoxpu207I0(item2.Name, list_3);
				if (list.Count == 0)
				{
					continue;
				}
				(double, double, string, double) tuple = e29xt9m8k2n(double_15, double_16, list, item2.Length, 0.7, 0.7, 0.0, 0.0, double_10, double_11, double_12, double_13, double_14);
				string iSebw7ceuw1 = tuple.Item3;
				double item = tuple.Item4;
				UYadBSbhbcOP2e2BjjEJ uYadBSbhbcOP2e2BjjEJ = list.OrderByDescending((UYadBSbhbcOP2e2BjjEJ f) => Math.Abs(f.P)).First();
				double mx = list.Max((UYadBSbhbcOP2e2BjjEJ f) => Math.Abs(f.Mx));
				double my = list.Max((UYadBSbhbcOP2e2BjjEJ f) => Math.Abs(f.My));
				string text = ((!dictionary_0.ContainsKey(item2.Name)) ? item2.SectionName : dictionary_0[item2.Name]);
				string text2 = "";
				if (!(text == item2.SectionName))
				{
					WsExpqTySlp(text, out var double_17, out var double_18);
					List<string> list2 = new List<string>();
					if (double_15 != double_17)
					{
						list2.Add($"b ({double_17}->{double_15})");
					}
					if (double_16 != double_18)
					{
						list2.Add($"h ({double_18}->{double_16})");
					}
					text2 = ((double_15 <= double_17 && double_16 <= double_18) ? ("Giam " + string.Join(" & ", list2)) : ("Tang " + string.Join(" & ", list2)));
				}
				else
				{
					text2 = "Giu nguyen";
				}
				yLPfrNbh2p7gt7twnHot yLPfrNbh2p7gt7twnHot2 = SNjxtMtLak8(double_15, double_16).FirstOrDefault((yLPfrNbh2p7gt7twnHot c) => c.name == iSebw7ceuw1);
				string text3 = "";
				if (yLPfrNbh2p7gt7twnHot2 == null)
				{
					text3 = "Khong tim thay thong tin cau hinh thep hop le cho cot nay.";
				}
				else
				{
					List<u6w2kTbhhZhTPcKjagUS> list_4 = FRUxtCpGa5v(double_15, double_16, yLPfrNbh2p7gt7twnHot2.nx, yLPfrNbh2p7gt7twnHot2.ny, CoverColumns, yLPfrNbh2p7gt7twnHot2.d, bool_1: true, double_10, double_11, double_12, double_13);
					List<u6w2kTbhhZhTPcKjagUS> list3 = FRUxtCpGa5v(double_15, double_16, yLPfrNbh2p7gt7twnHot2.nx, yLPfrNbh2p7gt7twnHot2.ny, CoverColumns, yLPfrNbh2p7gt7twnHot2.d, bool_1: false, double_10, double_11, double_12, double_13);
					double num = 99.0;
					UYadBSbhbcOP2e2BjjEJ uYadBSbhbcOP2e2BjjEJ2 = null;
					double value = 1.0;
					double value2 = 1.0;
					double value3 = 0.0;
					double value4 = 0.0;
					foreach (UYadBSbhbcOP2e2BjjEJ item3 in list)
					{
						(double, double, double, double, double) tuple2 = B30xtlke2of(double_15, double_16, yLPfrNbh2p7gt7twnHot2.nx, yLPfrNbh2p7gt7twnHot2.ny, CoverColumns, yLPfrNbh2p7gt7twnHot2.d, item3.P, item3.Mx, item3.My, item2.Length, 0.7, 0.7, 0.0, 0.0, double_10, double_11, double_12, double_13, double_14, list_4, list3);
						if (tuple2.Item1 < num)
						{
							num = tuple2.Item1;
							value = tuple2.Item2;
							value2 = tuple2.Item3;
							value3 = tuple2.Item4;
							value4 = tuple2.Item5;
							uYadBSbhbcOP2e2BjjEJ2 = item3;
						}
					}
					if (uYadBSbhbcOP2e2BjjEJ2 == null && list.Count > 0)
					{
						uYadBSbhbcOP2e2BjjEJ2 = list[0];
					}
					double num2 = ((uYadBSbhbcOP2e2BjjEJ2 == null) ? 0.0 : Math.Abs(uYadBSbhbcOP2e2BjjEJ2.P));
					double num3 = ((uYadBSbhbcOP2e2BjjEJ2 == null) ? 0.0 : Math.Abs(uYadBSbhbcOP2e2BjjEJ2.Mx));
					double num4 = ((uYadBSbhbcOP2e2BjjEJ2 == null) ? 0.0 : Math.Abs(uYadBSbhbcOP2e2BjjEJ2.My));
					double num5 = 0.7 * item2.Length;
					double num6 = 0.7 * item2.Length;
					StringBuilder stringBuilder = new StringBuilder();
					StringBuilder stringBuilder2;
					StringBuilder.AppendInterpolatedStringHandler handler;
					if (num2 <= 10.0 || !(num5 / double_16 > 4.0))
					{
						stringBuilder.AppendLine("    + Khong can tinh uon doc (L0x / cy <= 4 hoac luc nen Nz nho). eta_y = 1.0");
					}
					else
					{
						double num7 = double_15 * Math.Pow(double_16, 3.0) / 12.0;
						double num8 = A3GxtUP3KIw(double_15, double_16, yLPfrNbh2p7gt7twnHot2.nx, yLPfrNbh2p7gt7twnHot2.ny, CoverColumns, yLPfrNbh2p7gt7twnHot2.d, bool_1: true).Sum((u6w2kTbhhZhTPcKjagUS b) => b.area * b.yi * b.yi);
						double num9 = num3 * 1000000.0 / (num2 * 1000.0);
						double num10 = Math.Max(item2.Length / 600.0, Math.Max(double_16 / 30.0, 10.0));
						double num11 = Math.Max(num9, num10);
						double num12 = 1.0;
						double num13 = Math.Max(0.15, Math.Min(1.5, num11 / double_16));
						double num14 = 0.15 / (num12 * (0.3 + num13));
						double num15 = 0.7;
						double num16 = num14 * double_14 * num7 + num15 * double_11 * num8;
						double value5 = 9.869604401089358 * num16 / (num5 * num5) / 1000.0;
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder3 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
						handler.AppendLiteral("    + Momen quan tinh be tong Ix = ");
						handler.AppendFormatted(num7, "E3");
						handler.AppendLiteral(" mm4");
						stringBuilder3.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder4 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
						handler.AppendLiteral("    + Momen quan tinh cot thep Isx = ");
						handler.AppendFormatted(num8, "E3");
						handler.AppendLiteral(" mm4");
						stringBuilder4.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder5 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder2);
						handler.AppendLiteral("    + Do lech tam tinh hoc e1 = M_x / N = ");
						handler.AppendFormatted(num9, "F1");
						handler.AppendLiteral(" mm");
						stringBuilder5.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder6 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
						handler.AppendLiteral("    + Do lech tam ngau nhien e0_rand = ");
						handler.AppendFormatted(num10, "F1");
						handler.AppendLiteral(" mm");
						stringBuilder6.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder7 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
						handler.AppendLiteral("    + Do lech tam ban dau e0 = max(e1, e0_rand) = ");
						handler.AppendFormatted(num11, "F1");
						handler.AppendLiteral(" mm");
						stringBuilder7.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder8 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
						handler.AppendLiteral("    + Do cung chong uon Dx = ");
						handler.AppendFormatted(num16, "E3");
						handler.AppendLiteral(" N.mm2");
						stringBuilder8.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder9 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
						handler.AppendLiteral("    + Luc doc toi han Ncr,x = ");
						handler.AppendFormatted(value5, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder9.AppendLine(ref handler);
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder10 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder2);
						handler.AppendLiteral("    + He so uon doc eta_y = ");
						handler.AppendFormatted(value2, "F2");
						stringBuilder10.AppendLine(ref handler);
					}
					StringBuilder stringBuilder11 = new StringBuilder();
					if (num2 <= 10.0 || !(num6 / double_15 > 4.0))
					{
						stringBuilder11.AppendLine("    + Khong can tinh uon doc (L0y / cx <= 4 hoac luc nen Nz nho). eta_x = 1.0");
					}
					else
					{
						double num17 = double_16 * Math.Pow(double_15, 3.0) / 12.0;
						double num18 = A3GxtUP3KIw(double_15, double_16, yLPfrNbh2p7gt7twnHot2.nx, yLPfrNbh2p7gt7twnHot2.ny, CoverColumns, yLPfrNbh2p7gt7twnHot2.d, bool_1: false).Sum((u6w2kTbhhZhTPcKjagUS b) => b.area * b.yi * b.yi);
						double num19 = num4 * 1000000.0 / (num2 * 1000.0);
						double num20 = Math.Max(item2.Length / 600.0, Math.Max(double_15 / 30.0, 10.0));
						double num21 = Math.Max(num19, num20);
						double num22 = 1.0;
						double num23 = Math.Max(0.15, Math.Min(1.5, num21 / double_15));
						double num24 = 0.15 / (num22 * (0.3 + num23));
						double num25 = 0.7;
						double num26 = num24 * double_14 * num17 + num25 * double_11 * num18;
						double value6 = 9.869604401089358 * num26 / (num6 * num6) / 1000.0;
						stringBuilder2 = stringBuilder11;
						StringBuilder stringBuilder12 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
						handler.AppendLiteral("    + Momen quan tinh be tong Iy = ");
						handler.AppendFormatted(num17, "E3");
						handler.AppendLiteral(" mm4");
						stringBuilder12.AppendLine(ref handler);
						stringBuilder2 = stringBuilder11;
						StringBuilder stringBuilder13 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
						handler.AppendLiteral("    + Momen quan tinh cot thep Isy = ");
						handler.AppendFormatted(num18, "E3");
						handler.AppendLiteral(" mm4");
						stringBuilder13.AppendLine(ref handler);
						stringBuilder2 = stringBuilder11;
						StringBuilder stringBuilder14 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder2);
						handler.AppendLiteral("    + Do lech tam tinh hoc e1 = M_y / N = ");
						handler.AppendFormatted(num19, "F1");
						handler.AppendLiteral(" mm");
						stringBuilder14.AppendLine(ref handler);
						stringBuilder2 = stringBuilder11;
						StringBuilder stringBuilder15 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(42, 1, stringBuilder2);
						handler.AppendLiteral("    + Do lech tam ngau nhien e0_rand = ");
						handler.AppendFormatted(num20, "F1");
						handler.AppendLiteral(" mm");
						stringBuilder15.AppendLine(ref handler);
						stringBuilder2 = stringBuilder11;
						StringBuilder stringBuilder16 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
						handler.AppendLiteral("    + Do lech tam ban dau e0 = max(e1, e0_rand) = ");
						handler.AppendFormatted(num21, "F1");
						handler.AppendLiteral(" mm");
						stringBuilder16.AppendLine(ref handler);
						stringBuilder2 = stringBuilder11;
						StringBuilder stringBuilder17 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
						handler.AppendLiteral("    + Do cung chong uon Dy = ");
						handler.AppendFormatted(num26, "E3");
						handler.AppendLiteral(" N.mm2");
						stringBuilder17.AppendLine(ref handler);
						stringBuilder2 = stringBuilder11;
						StringBuilder stringBuilder18 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
						handler.AppendLiteral("    + Luc doc toi han Ncr,y = ");
						handler.AppendFormatted(value6, "F1");
						handler.AppendLiteral(" kN");
						stringBuilder18.AppendLine(ref handler);
						stringBuilder2 = stringBuilder11;
						StringBuilder stringBuilder19 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder2);
						handler.AppendLiteral("    + He so uon doc eta_x = ");
						handler.AppendFormatted(value, "F2");
						stringBuilder19.AppendLine(ref handler);
					}
					double value7 = nm6xtitcLDC(list_4, num2);
					double value8 = nm6xtitcLDC(list3, num2);
					string value9 = ((num < TargetFsColumns) ? "TIET DIEN KHONG DAT (CAN TANG TIET DIEN)" : "TIET DIEN DAT TAT CA CAC CHI TIEU KIEM TRA");
					StringBuilder stringBuilder20 = new StringBuilder();
					stringBuilder20.AppendLine("================================================================================");
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder21 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(60, 3, stringBuilder2);
					handler.AppendLiteral("THUYET MINH TINH TOAN CHI TIET COT (ID: ");
					handler.AppendFormatted(item2.Name);
					handler.AppendLiteral(", Label: ");
					handler.AppendFormatted(item2.Label);
					handler.AppendLiteral(", Storey: ");
					handler.AppendFormatted(item2.Storey);
					handler.AppendLiteral(")");
					stringBuilder21.AppendLine(ref handler);
					stringBuilder20.AppendLine("================================================================================");
					stringBuilder20.AppendLine("1. THONG TIN CHUNG");
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder22 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
					handler.AppendLiteral("- Chieu cao cot H_col: ");
					handler.AppendFormatted(item2.Length, "F0");
					handler.AppendLiteral(" mm");
					stringBuilder22.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder23 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder2);
					handler.AppendLiteral("- Tiet dien ban dau: ");
					handler.AppendFormatted(text);
					stringBuilder23.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder24 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(31, 3, stringBuilder2);
					handler.AppendLiteral("- Tiet dien sau toi uu: ");
					handler.AppendFormatted(item2.SectionName);
					handler.AppendLiteral(" (");
					handler.AppendFormatted(double_15);
					handler.AppendLiteral("x");
					handler.AppendFormatted(double_16);
					handler.AppendLiteral(" mm)");
					stringBuilder24.AppendLine(ref handler);
					stringBuilder20.AppendLine("- Vat lieu:");
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder25 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(36, 3, stringBuilder2);
					handler.AppendLiteral("  + Be tong: ");
					handler.AppendFormatted(SelectedConcrete);
					handler.AppendLiteral(" (Rb = ");
					handler.AppendFormatted(double_10, "F1");
					handler.AppendLiteral(" MPa, Eb = ");
					handler.AppendFormatted(double_14, "F0");
					handler.AppendLiteral(" MPa)");
					stringBuilder25.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder26 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(53, 4, stringBuilder2);
					handler.AppendLiteral("  + Cot thep doc: ");
					handler.AppendFormatted(SelectedLongitudinalRebar);
					handler.AppendLiteral(" (Rs = ");
					handler.AppendFormatted(double_12, "F0");
					handler.AppendLiteral(" MPa, Rsc = ");
					handler.AppendFormatted(double_13, "F0");
					handler.AppendLiteral(" MPa, Es = ");
					handler.AppendFormatted(double_11, "F0");
					handler.AppendLiteral(" MPa)");
					stringBuilder26.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder27 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
					handler.AppendLiteral("  + Cot thep dai: ");
					handler.AppendFormatted(SelectedStirrupRebar);
					stringBuilder27.AppendLine(ref handler);
					stringBuilder20.AppendLine("");
					stringBuilder20.AppendLine("2. KET QUA BO TRI COT THEP");
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder28 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
					handler.AppendLiteral("- Phuong an toi uu: ");
					handler.AppendFormatted(iSebw7ceuw1);
					stringBuilder28.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder29 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(53, 4, stringBuilder2);
					handler.AppendLiteral("- Tong so thanh: ");
					handler.AppendFormatted(2 * (yLPfrNbh2p7gt7twnHot2.nx + yLPfrNbh2p7gt7twnHot2.ny) - 4);
					handler.AppendLiteral(" thanh duong kinh ");
					handler.AppendFormatted(yLPfrNbh2p7gt7twnHot2.d, "F0");
					handler.AppendLiteral(" mm (nx = ");
					handler.AppendFormatted(yLPfrNbh2p7gt7twnHot2.nx);
					handler.AppendLiteral(", ny = ");
					handler.AppendFormatted(yLPfrNbh2p7gt7twnHot2.ny);
					handler.AppendLiteral(")");
					stringBuilder29.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder30 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
					handler.AppendLiteral("- Tong dien tich cot thep As_act = ");
					handler.AppendFormatted(yLPfrNbh2p7gt7twnHot2.As, "F2");
					handler.AppendLiteral(" cm2");
					stringBuilder30.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder31 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(49, 3, stringBuilder2);
					handler.AppendLiteral("- Ham luong cot thep mu_act = ");
					handler.AppendFormatted(yLPfrNbh2p7gt7twnHot2.mu * 100.0, "F2");
					handler.AppendLiteral("% (Gioi han: ");
					handler.AppendFormatted(MinRebarRatioColumns);
					handler.AppendLiteral("% - ");
					handler.AppendFormatted(MaxRebarRatioColumns);
					handler.AppendLiteral("%)");
					stringBuilder31.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder32 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(55, 2, stringBuilder2);
					handler.AppendLiteral("- He so an toan toi thieu (FS_min) dat: ");
					handler.AppendFormatted(item, "F2");
					handler.AppendLiteral(" (Yeu cau: >= ");
					handler.AppendFormatted(TargetFsColumns, "F2");
					handler.AppendLiteral(")");
					stringBuilder32.AppendLine(ref handler);
					stringBuilder20.AppendLine("");
					stringBuilder20.AppendLine("3. TINH TOAN UON DOC COT (TCVN 5574:2018)");
					stringBuilder20.AppendLine("  Heso chieu dai tu do: psi_x = 0.70, psi_y = 0.70");
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder33 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder2);
					handler.AppendLiteral("  L0x = 0.7 * H_col = ");
					handler.AppendFormatted(num5, "F1");
					handler.AppendLiteral(" mm");
					stringBuilder33.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder34 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder2);
					handler.AppendLiteral("  L0y = 0.7 * H_col = ");
					handler.AppendFormatted(num6, "F1");
					handler.AppendLiteral(" mm");
					stringBuilder34.AppendLine(ref handler);
					stringBuilder20.AppendLine("");
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder35 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(38, 1, stringBuilder2);
					handler.AppendLiteral("* To hop luc bat loi nhat (Min FS = ");
					handler.AppendFormatted(num, "F2");
					handler.AppendLiteral("):");
					stringBuilder35.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder36 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
					handler.AppendLiteral("  - Luc nen Nz = ");
					handler.AppendFormatted(num2, "F2");
					handler.AppendLiteral(" kN");
					stringBuilder36.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder37 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder2);
					handler.AppendLiteral("  - Momen Mx   = ");
					handler.AppendFormatted(num3, "F2");
					handler.AppendLiteral(" kNm");
					stringBuilder37.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder38 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(21, 1, stringBuilder2);
					handler.AppendLiteral("  - Momen My   = ");
					handler.AppendFormatted(num4, "F2");
					handler.AppendLiteral(" kNm");
					stringBuilder38.AppendLine(ref handler);
					stringBuilder20.AppendLine("");
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder39 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(86, 1, stringBuilder2);
					handler.AppendLiteral("* Kiem tra uon doc theo phuong Y (uon quanh truc X, xet chieu cao tiet dien cy = ");
					handler.AppendFormatted(double_16);
					handler.AppendLiteral(" mm):");
					stringBuilder39.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder40 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
					handler.AppendLiteral("  - Do manh L0x / cy = ");
					handler.AppendFormatted(num5 / double_16, "F2");
					stringBuilder40.AppendLine(ref handler);
					stringBuilder20.Append(stringBuilder.ToString());
					stringBuilder20.AppendLine("");
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder41 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(87, 1, stringBuilder2);
					handler.AppendLiteral("* Kiem tra uon doc theo phuong X (uon quanh truc Y, xet chieu rong tiet dien cx = ");
					handler.AppendFormatted(double_15);
					handler.AppendLiteral(" mm):");
					stringBuilder41.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder42 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
					handler.AppendLiteral("  - Do manh L0y / cx = ");
					handler.AppendFormatted(num6 / double_15, "F2");
					stringBuilder42.AppendLine(ref handler);
					stringBuilder20.Append(stringBuilder11.ToString());
					stringBuilder20.AppendLine("");
					stringBuilder20.AppendLine("Noi luc sau khi phong dai do uon doc:");
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder43 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
					handler.AppendLiteral("  - Mx* = Nz * eta_y * e0x = ");
					handler.AppendFormatted(value3, "F2");
					handler.AppendLiteral(" kNm");
					stringBuilder43.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder44 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
					handler.AppendLiteral("  - My* = Nz * eta_x * e0y = ");
					handler.AppendFormatted(value4, "F2");
					handler.AppendLiteral(" kNm");
					stringBuilder44.AppendLine(ref handler);
					stringBuilder20.AppendLine("");
					stringBuilder20.AppendLine("4. KIEM TRA KHA NANG CHIU LUC TUONG TAC (N-M SONG HUONG)");
					stringBuilder20.AppendLine("  Danh gia theo cong thuc tuong tac song huong:");
					stringBuilder20.AppendLine("    (Mx* / M_cap_x)^1.5 + (My* / M_cap_y)^1.5 <= 1.0");
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder45 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
					handler.AppendLiteral("  Kha nang chiu momen tuong ung voi luc nen Nz = ");
					handler.AppendFormatted(num2, "F2");
					handler.AppendLiteral(" kN:");
					stringBuilder45.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder46 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
					handler.AppendLiteral("    + M_cap_x = ");
					handler.AppendFormatted(value7, "F2");
					handler.AppendLiteral(" kNm");
					stringBuilder46.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder47 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
					handler.AppendLiteral("    + M_cap_y = ");
					handler.AppendFormatted(value8, "F2");
					handler.AppendLiteral(" kNm");
					stringBuilder47.AppendLine(ref handler);
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder48 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder2);
					handler.AppendLiteral("  He so an toan cua to hop luc dang xet FS = ");
					handler.AppendFormatted(num, "F2");
					stringBuilder48.AppendLine(ref handler);
					stringBuilder20.AppendLine("");
					stringBuilder20.AppendLine("================================================================================");
					stringBuilder2 = stringBuilder20;
					StringBuilder stringBuilder49 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(10, 1, stringBuilder2);
					handler.AppendLiteral("KET LUAN: ");
					handler.AppendFormatted(value9);
					stringBuilder49.AppendLine(ref handler);
					stringBuilder20.AppendLine("================================================================================");
					text3 = stringBuilder20.ToString();
				}
				CqKbwulW20N.Add(new G5LwLibwClHp9JRYuyVm
				{
					Name = item2.Name,
					Label = item2.Label,
					Storey = item2.Storey,
					InitSec = text,
					FinalSec = item2.SectionName,
					P = (uYadBSbhbcOP2e2BjjEJ?.P ?? 0.0),
					Mx = mx,
					My = my,
					FS = item,
					Rebar = iSebw7ceuw1,
					Status = text2,
					ThuyetMinhDetail = text3
				});
			}
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				ColumnResults.Clear();
				foreach (G5LwLibwClHp9JRYuyVm item4 in CqKbwulW20N)
				{
					ColumnResults.Add(item4);
				}
			}));
			string text4 = ((!string.IsNullOrEmpty(ExportPath)) ? ExportPath : "");
			if (!Directory.Exists(text4))
			{
				Directory.CreateDirectory(text4);
			}
			string text5 = Path.Combine(text4, "BaoCao_ToiUu_Cot_Robot.xlsx");
			Type typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				dynamic val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				dynamic val2 = val.Workbooks;
				dynamic val3 = val2.Add();
				dynamic val4 = val3.Sheets[1];
				val4.Name = "Cot Toi Uu";
				val4.Views.SheetView[1].ShowGridLines = true;
				val4.Cells[1, 1] = "THUYET MINH TINH TOAN & TOI UU HOA TIET DIEN COT (ROBOT)";
				val4.Range["A1", "K1"].Merge();
				val4.Range["A1", "K1"].Font.Name = "Segoe UI";
				val4.Range["A1", "K1"].Font.Size = 16;
				val4.Range["A1", "K1"].Font.Bold = true;
				val4.Range["A1", "K1"].Font.Color = 6108699;
				val4.Range["A1", "K1"].HorizontalAlignment = -4108;
				val4.Cells[3, 1] = "Tieu chuan thiet ke:";
				val4.Cells[3, 2] = "TCVN 5574:2018";
				val4.Cells[4, 1] = "Vat lieu Be tong:";
				val4.Cells[4, 2] = $"{SelectedConcrete} (Rb = {double_10:F1} MPa)";
				val4.Cells[5, 1] = "Thep chu doc:";
				val4.Cells[5, 2] = $"{SelectedLongitudinalRebar} (Rs = {double_12:F0} MPa, Rsc = {double_13:F0} MPa)";
				val4.Cells[6, 1] = "Thep dai:";
				val4.Cells[6, 2] = $"{SelectedStirrupRebar}";
				for (int num27 = 3; num27 <= 6; num27++)
				{
					val4.Cells[num27, 1].Font.Name = "Segoe UI";
					val4.Cells[num27, 1].Font.Bold = true;
					val4.Cells[num27, 2].Font.Name = "Segoe UI";
				}
				string[] array = new string[11]
				{
					"STT", "ID Cot", "Tang", "Tiet dien dau (mm)", "Tiet dien toi uu (mm)", "Luc doc P (kN)", "Moment Mx (kNm)", "Moment My (kNm)", "He so an toan FS", "Cot thep thiet ke",
					"Trang thai toi uu"
				};
				for (int num28 = 1; num28 <= array.Length; num28++)
				{
					dynamic val5 = val4.Cells[8, num28];
					val5.Value = array[num28 - 1];
					val5.Font.Name = "Segoe UI";
					val5.Font.Bold = true;
					val5.Font.Color = 16777215;
					val5.Interior.Color = 6108699;
					val5.HorizontalAlignment = -4108;
					val5.VerticalAlignment = -4108;
				}
				int num29 = 9;
				int num30 = 1;
				foreach (G5LwLibwClHp9JRYuyVm item5 in CqKbwulW20N)
				{
					val4.Cells[num29, 1] = num30++;
					val4.Cells[num29, 2] = item5.Label;
					val4.Cells[num29, 3] = item5.Storey;
					val4.Cells[num29, 4] = item5.InitSec;
					val4.Cells[num29, 5] = item5.FinalSec;
					val4.Cells[num29, 6] = item5.P;
					val4.Cells[num29, 7] = item5.Mx;
					val4.Cells[num29, 8] = item5.My;
					val4.Cells[num29, 9] = item5.FS;
					val4.Cells[num29, 10] = item5.Rebar;
					val4.Cells[num29, 11] = item5.Status;
					val4.Cells[num29, 6].NumberFormat = "#,##0.0";
					val4.Cells[num29, 7].NumberFormat = "#,##0.1";
					val4.Cells[num29, 8].NumberFormat = "#,##0.1";
					val4.Cells[num29, 9].NumberFormat = "0.00";
					dynamic val6 = val4.Cells[num29, 11];
					val6.Font.Bold = true;
					if (item5.Status.Contains("Tang"))
					{
						val6.Font.Color = 192;
						val6.Interior.Color = 15263997;
					}
					else if (item5.Status.Contains("Giam"))
					{
						val6.Font.Color = 32768;
						val6.Interior.Color = 14612460;
					}
					for (int num31 = 1; num31 <= 11; num31++)
					{
						val4.Cells[num29, num31].Font.Name = "Segoe UI";
						val4.Cells[num29, num31].Borders.LineStyle = 1;
					}
					num29++;
				}
				val4.Columns.AutoFit();
				val3.SaveAs(text5);
				val3.Close();
				val.Quit();
				Log("Da xuat thuyet minh thiet ke cot ra file Excel tai: " + text5);
			}
			else
			{
				Log("Khong tim thay MS Excel tren may de xuat bao cao.");
			}
		}
		catch (Exception ex)
		{
			Log("Loi khi xuat bao cao Excel Cot: " + ex.Message);
		}
	}

	protected void MsixtNNu1oL([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void zU0xtckdc72(object object_1)
	{
		mZVxpGj2XE3();
	}

	[CompilerGenerated]
	private void tZ6xtTuqwGs(object object_1)
	{
		t6CxpQ5JLQ7();
	}

	[CompilerGenerated]
	private void fOJxt3NH5kG(object object_1)
	{
		GWyxp6dou07();
	}

	[CompilerGenerated]
	private void EmExtZM1poy(object object_1)
	{
		WlKxprpgoE3();
	}

	[CompilerGenerated]
	private void ujhxtP3G2hA(object object_1)
	{
		X8gxp0aEmcr();
	}

	[CompilerGenerated]
	private bool ylaxtRAxXdf(object object_1)
	{
		return eqHxpXVVX3E();
	}

	[CompilerGenerated]
	private void xXIxtJOKFXM(object object_1)
	{
		PRgxphVpW1h();
	}

	[CompilerGenerated]
	private void WwKxtDQKpnc()
	{
		BeamSectionsToOptimize.Clear();
	}

	[CompilerGenerated]
	private void sQDxtbsGhCQ()
	{
		ColumnSectionsToOptimize.Clear();
	}

	internal static bool bd5JyA6PvC7KLwh6vLyp()
	{
		return gv6ANr6Pb9DTRWM0TS6s == null;
	}
}

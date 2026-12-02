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
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.ToiUuHoaEtabs;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class ToiUuHoaEtabsViewModel : INotifyPropertyChanged
{
	public class crqg6db0p3PjoXYTHR33
	{
		[CompilerGenerated]
		private double hVlb0tSCB77;

		[CompilerGenerated]
		private double pDab0zKHfMA;

		[CompilerGenerated]
		private double jG1b2VwhKWe;

		[CompilerGenerated]
		private double UIXb2nYroIJ;

		[CompilerGenerated]
		private double vEyb2svbU6A;

		[CompilerGenerated]
		private double Ejgb2Hulamw;

		[CompilerGenerated]
		private double md3b2UC9mU6;

		[CompilerGenerated]
		private double Fvjb2LdJTgZ;

		[CompilerGenerated]
		private double l1db2CHhDdP;

		internal static object keeVTQfdlswNSvWKMnxd;

		public double Mgh
		{
			[CompilerGenerated]
			get
			{
				return hVlb0tSCB77;
			}
			[CompilerGenerated]
			set
			{
				hVlb0tSCB77 = value;
			}
		}

		public double Ho
		{
			[CompilerGenerated]
			get
			{
				return pDab0zKHfMA;
			}
			[CompilerGenerated]
			set
			{
				pDab0zKHfMA = value;
			}
		}

		public double X
		{
			[CompilerGenerated]
			get
			{
				return jG1b2VwhKWe;
			}
			[CompilerGenerated]
			set
			{
				jG1b2VwhKWe = value;
			}
		}

		public double Xi
		{
			[CompilerGenerated]
			get
			{
				return UIXb2nYroIJ;
			}
			[CompilerGenerated]
			set
			{
				UIXb2nYroIJ = value;
			}
		}

		public double XiR
		{
			[CompilerGenerated]
			get
			{
				return vEyb2svbU6A;
			}
			[CompilerGenerated]
			set
			{
				vEyb2svbU6A = value;
			}
		}

		public double Rb
		{
			[CompilerGenerated]
			get
			{
				return Ejgb2Hulamw;
			}
			[CompilerGenerated]
			set
			{
				Ejgb2Hulamw = value;
			}
		}

		public double Rs
		{
			[CompilerGenerated]
			get
			{
				return md3b2UC9mU6;
			}
			[CompilerGenerated]
			set
			{
				md3b2UC9mU6 = value;
			}
		}

		public double AsVal
		{
			[CompilerGenerated]
			get
			{
				return Fvjb2LdJTgZ;
			}
			[CompilerGenerated]
			set
			{
				Fvjb2LdJTgZ = value;
			}
		}

		public double B
		{
			[CompilerGenerated]
			get
			{
				return l1db2CHhDdP;
			}
			[CompilerGenerated]
			set
			{
				l1db2CHhDdP = value;
			}
		}

		internal static bool ryABxQfdMuf25nPlOBw6()
		{
			return keeVTQfdlswNSvWKMnxd == null;
		}
	}

	public class RqhyZIb2iw6Efq1cXqGL
	{
		[CompilerGenerated]
		private bool eUbb2eqp1gV;

		[CompilerGenerated]
		private double P65b2laWLy4;

		[CompilerGenerated]
		private double w2Mb2MaaIpY;

		[CompilerGenerated]
		private string xSCb29nuCnG;

		[CompilerGenerated]
		private double bWyb2xs9Z28;

		[CompilerGenerated]
		private double dGcb2m8XxgC;

		[CompilerGenerated]
		private double Cd4b2jgYW1Q;

		[CompilerGenerated]
		private double yKBb2N29bGl;

		[CompilerGenerated]
		private double jWeb2cmd45O;

		[CompilerGenerated]
		private double oL6b2TnRC6p;

		[CompilerGenerated]
		private double GRTb23TxQUt;

		[CompilerGenerated]
		private double vxIb2ZZk0Ko;

		[CompilerGenerated]
		private double Ggkb2PhqPTv;

		[CompilerGenerated]
		private double I0ub2RCUle5;

		[CompilerGenerated]
		private double aOVb2JqENmn;

		[CompilerGenerated]
		private double F3Wb2D7pHNL;

		[CompilerGenerated]
		private double Mqab2btkBR9;

		[CompilerGenerated]
		private double Bl6b2v3EAxg;

		[CompilerGenerated]
		private double oJvb2BGd6Bw;

		[CompilerGenerated]
		private double mg0b2G2S9iR;

		[CompilerGenerated]
		private double UTrb2hIxcuc;

		[CompilerGenerated]
		private double lvRb2wo0Qr4;

		[CompilerGenerated]
		private double GASb2QcY9M8;

		[CompilerGenerated]
		private double HAXb26YhbbK;

		[CompilerGenerated]
		private double NLLb2rOG2RI;

		[CompilerGenerated]
		private double tP4b2Xu0aAn;

		[CompilerGenerated]
		private double F9qb20EYaRl;

		[CompilerGenerated]
		private double V02b22uI3jI;

		[CompilerGenerated]
		private double taJb2fX0cEj;

		[CompilerGenerated]
		private double ipAb2IuKlP6;

		[CompilerGenerated]
		private double LnPb2yN9Usq;

		[CompilerGenerated]
		private double xygb2SoDbSI;

		[CompilerGenerated]
		private double BGVb2WUWPNH;

		[CompilerGenerated]
		private double kb9b28mIhHr;

		[CompilerGenerated]
		private double v65b25kFobB;

		private static object yXW4WbfdxM6W2BdXeeWO;

		public bool IsPass
		{
			[CompilerGenerated]
			get
			{
				return eUbb2eqp1gV;
			}
			[CompilerGenerated]
			set
			{
				eUbb2eqp1gV = value;
			}
		}

		public double CrackShort
		{
			[CompilerGenerated]
			get
			{
				return P65b2laWLy4;
			}
			[CompilerGenerated]
			set
			{
				P65b2laWLy4 = value;
			}
		}

		public double CrackLong
		{
			[CompilerGenerated]
			get
			{
				return w2Mb2MaaIpY;
			}
			[CompilerGenerated]
			set
			{
				w2Mb2MaaIpY = value;
			}
		}

		public string Msg
		{
			[CompilerGenerated]
			get
			{
				return xSCb29nuCnG;
			}
			[CompilerGenerated]
			set
			{
				xSCb29nuCnG = value;
			}
		}

		public double Mser
		{
			[CompilerGenerated]
			get
			{
				return bWyb2xs9Z28;
			}
			[CompilerGenerated]
			set
			{
				bWyb2xs9Z28 = value;
			}
		}

		public double Mdh
		{
			[CompilerGenerated]
			get
			{
				return dGcb2m8XxgC;
			}
			[CompilerGenerated]
			set
			{
				dGcb2m8XxgC = value;
			}
		}

		public double Ho
		{
			[CompilerGenerated]
			get
			{
				return Cd4b2jgYW1Q;
			}
			[CompilerGenerated]
			set
			{
				Cd4b2jgYW1Q = value;
			}
		}

		public double Ab
		{
			[CompilerGenerated]
			get
			{
				return yKBb2N29bGl;
			}
			[CompilerGenerated]
			set
			{
				yKBb2N29bGl = value;
			}
		}

		public double Alpha
		{
			[CompilerGenerated]
			get
			{
				return jWeb2cmd45O;
			}
			[CompilerGenerated]
			set
			{
				jWeb2cmd45O = value;
			}
		}

		public double AsVal
		{
			[CompilerGenerated]
			get
			{
				return oL6b2TnRC6p;
			}
			[CompilerGenerated]
			set
			{
				oL6b2TnRC6p = value;
			}
		}

		public double Asp
		{
			[CompilerGenerated]
			get
			{
				return GRTb23TxQUt;
			}
			[CompilerGenerated]
			set
			{
				GRTb23TxQUt = value;
			}
		}

		public double Ared
		{
			[CompilerGenerated]
			get
			{
				return vxIb2ZZk0Ko;
			}
			[CompilerGenerated]
			set
			{
				vxIb2ZZk0Ko = value;
			}
		}

		public double Stred
		{
			[CompilerGenerated]
			get
			{
				return Ggkb2PhqPTv;
			}
			[CompilerGenerated]
			set
			{
				Ggkb2PhqPTv = value;
			}
		}

		public double YcFull
		{
			[CompilerGenerated]
			get
			{
				return I0ub2RCUle5;
			}
			[CompilerGenerated]
			set
			{
				I0ub2RCUle5 = value;
			}
		}

		public double IredFull
		{
			[CompilerGenerated]
			get
			{
				return aOVb2JqENmn;
			}
			[CompilerGenerated]
			set
			{
				aOVb2JqENmn = value;
			}
		}

		public double Wred
		{
			[CompilerGenerated]
			get
			{
				return F3Wb2D7pHNL;
			}
			[CompilerGenerated]
			set
			{
				F3Wb2D7pHNL = value;
			}
		}

		public double Wpl
		{
			[CompilerGenerated]
			get
			{
				return Mqab2btkBR9;
			}
			[CompilerGenerated]
			set
			{
				Mqab2btkBR9 = value;
			}
		}

		public double Mcrc
		{
			[CompilerGenerated]
			get
			{
				return Bl6b2v3EAxg;
			}
			[CompilerGenerated]
			set
			{
				Bl6b2v3EAxg = value;
			}
		}

		public double Abt
		{
			[CompilerGenerated]
			get
			{
				return oJvb2BGd6Bw;
			}
			[CompilerGenerated]
			set
			{
				oJvb2BGd6Bw = value;
			}
		}

		public double Ls
		{
			[CompilerGenerated]
			get
			{
				return mg0b2G2S9iR;
			}
			[CompilerGenerated]
			set
			{
				mg0b2G2S9iR = value;
			}
		}

		public double Acrc1
		{
			[CompilerGenerated]
			get
			{
				return UTrb2hIxcuc;
			}
			[CompilerGenerated]
			set
			{
				UTrb2hIxcuc = value;
			}
		}

		public double Acrc2
		{
			[CompilerGenerated]
			get
			{
				return lvRb2wo0Qr4;
			}
			[CompilerGenerated]
			set
			{
				lvRb2wo0Qr4 = value;
			}
		}

		public double Acrc3
		{
			[CompilerGenerated]
			get
			{
				return GASb2QcY9M8;
			}
			[CompilerGenerated]
			set
			{
				GASb2QcY9M8 = value;
			}
		}

		public double Yc1
		{
			[CompilerGenerated]
			get
			{
				return HAXb26YhbbK;
			}
			[CompilerGenerated]
			set
			{
				HAXb26YhbbK = value;
			}
		}

		public double Yc2
		{
			[CompilerGenerated]
			get
			{
				return NLLb2rOG2RI;
			}
			[CompilerGenerated]
			set
			{
				NLLb2rOG2RI = value;
			}
		}

		public double Yc3
		{
			[CompilerGenerated]
			get
			{
				return tP4b2Xu0aAn;
			}
			[CompilerGenerated]
			set
			{
				tP4b2Xu0aAn = value;
			}
		}

		public double Ired1
		{
			[CompilerGenerated]
			get
			{
				return F9qb20EYaRl;
			}
			[CompilerGenerated]
			set
			{
				F9qb20EYaRl = value;
			}
		}

		public double Ired2
		{
			[CompilerGenerated]
			get
			{
				return V02b22uI3jI;
			}
			[CompilerGenerated]
			set
			{
				V02b22uI3jI = value;
			}
		}

		public double Ired3
		{
			[CompilerGenerated]
			get
			{
				return taJb2fX0cEj;
			}
			[CompilerGenerated]
			set
			{
				taJb2fX0cEj = value;
			}
		}

		public double SigmaS1
		{
			[CompilerGenerated]
			get
			{
				return ipAb2IuKlP6;
			}
			[CompilerGenerated]
			set
			{
				ipAb2IuKlP6 = value;
			}
		}

		public double SigmaS2
		{
			[CompilerGenerated]
			get
			{
				return LnPb2yN9Usq;
			}
			[CompilerGenerated]
			set
			{
				LnPb2yN9Usq = value;
			}
		}

		public double SigmaS3
		{
			[CompilerGenerated]
			get
			{
				return xygb2SoDbSI;
			}
			[CompilerGenerated]
			set
			{
				xygb2SoDbSI = value;
			}
		}

		public double PsiS1
		{
			[CompilerGenerated]
			get
			{
				return BGVb2WUWPNH;
			}
			[CompilerGenerated]
			set
			{
				BGVb2WUWPNH = value;
			}
		}

		public double PsiS2
		{
			[CompilerGenerated]
			get
			{
				return kb9b28mIhHr;
			}
			[CompilerGenerated]
			set
			{
				kb9b28mIhHr = value;
			}
		}

		public double PsiS3
		{
			[CompilerGenerated]
			get
			{
				return v65b25kFobB;
			}
			[CompilerGenerated]
			set
			{
				v65b25kFobB = value;
			}
		}

		internal static bool tHlX3Zfdm7XEMVrsI3UR()
		{
			return yXW4WbfdxM6W2BdXeeWO == null;
		}
	}

	public class Uf0TBmb2uBe4JKROsF03
	{
		[CompilerGenerated]
		private bool L4jb210sqn7;

		[CompilerGenerated]
		private double Efqb27NVInF;

		[CompilerGenerated]
		private double gRwb2OJuO93;

		[CompilerGenerated]
		private string XCtb2qkvZLp;

		[CompilerGenerated]
		private double acXb2ggORKn;

		[CompilerGenerated]
		private double YJ0b2a4CpbJ;

		[CompilerGenerated]
		private double e3Hb2KwU9vg;

		[CompilerGenerated]
		private double JPkb2EIV7JE;

		[CompilerGenerated]
		private double sGPb24jLh1M;

		[CompilerGenerated]
		private double vGKb2o8tfee;

		[CompilerGenerated]
		private double fNDb2kjWX3X;

		[CompilerGenerated]
		private double nOMb2ADwwhC;

		[CompilerGenerated]
		private double Pn0b2FJvJe3;

		[CompilerGenerated]
		private double f95b2Y9pQ7D;

		[CompilerGenerated]
		private double lsGb2discW7;

		[CompilerGenerated]
		private double Mbkb2pRfqSo;

		[CompilerGenerated]
		private double XGdb2tdahA6;

		[CompilerGenerated]
		private double ckbb2zUMklR;

		[CompilerGenerated]
		private double B8FbfVt1WpQ;

		[CompilerGenerated]
		private double GirbfnvVpfS;

		[CompilerGenerated]
		private double dk0bfsd7Mr0;

		[CompilerGenerated]
		private double XW7bfH6HksB;

		[CompilerGenerated]
		private double tmbbfUKXbKa;

		[CompilerGenerated]
		private double CqlbfL36Ksa;

		private static object hXu5H5fdNYksgkMyigYT;

		public bool IsPass
		{
			[CompilerGenerated]
			get
			{
				return L4jb210sqn7;
			}
			[CompilerGenerated]
			set
			{
				L4jb210sqn7 = value;
			}
		}

		public double FTotal
		{
			[CompilerGenerated]
			get
			{
				return Efqb27NVInF;
			}
			[CompilerGenerated]
			set
			{
				Efqb27NVInF = value;
			}
		}

		public double FLimit
		{
			[CompilerGenerated]
			get
			{
				return gRwb2OJuO93;
			}
			[CompilerGenerated]
			set
			{
				gRwb2OJuO93 = value;
			}
		}

		public string Msg
		{
			[CompilerGenerated]
			get
			{
				return XCtb2qkvZLp;
			}
			[CompilerGenerated]
			set
			{
				XCtb2qkvZLp = value;
			}
		}

		public double Mser
		{
			[CompilerGenerated]
			get
			{
				return acXb2ggORKn;
			}
			[CompilerGenerated]
			set
			{
				acXb2ggORKn = value;
			}
		}

		public double Mdh
		{
			[CompilerGenerated]
			get
			{
				return YJ0b2a4CpbJ;
			}
			[CompilerGenerated]
			set
			{
				YJ0b2a4CpbJ = value;
			}
		}

		public double Ho
		{
			[CompilerGenerated]
			get
			{
				return e3Hb2KwU9vg;
			}
			[CompilerGenerated]
			set
			{
				e3Hb2KwU9vg = value;
			}
		}

		public double AsVal
		{
			[CompilerGenerated]
			get
			{
				return JPkb2EIV7JE;
			}
			[CompilerGenerated]
			set
			{
				JPkb2EIV7JE = value;
			}
		}

		public double NShort
		{
			[CompilerGenerated]
			get
			{
				return sGPb24jLh1M;
			}
			[CompilerGenerated]
			set
			{
				sGPb24jLh1M = value;
			}
		}

		public double NLong
		{
			[CompilerGenerated]
			get
			{
				return vGKb2o8tfee;
			}
			[CompilerGenerated]
			set
			{
				vGKb2o8tfee = value;
			}
		}

		public double Wpl
		{
			[CompilerGenerated]
			get
			{
				return fNDb2kjWX3X;
			}
			[CompilerGenerated]
			set
			{
				fNDb2kjWX3X = value;
			}
		}

		public double Mcrc
		{
			[CompilerGenerated]
			get
			{
				return nOMb2ADwwhC;
			}
			[CompilerGenerated]
			set
			{
				nOMb2ADwwhC = value;
			}
		}

		public double Ig
		{
			[CompilerGenerated]
			get
			{
				return Pn0b2FJvJe3;
			}
			[CompilerGenerated]
			set
			{
				Pn0b2FJvJe3 = value;
			}
		}

		public double EIS
		{
			[CompilerGenerated]
			get
			{
				return f95b2Y9pQ7D;
			}
			[CompilerGenerated]
			set
			{
				f95b2Y9pQ7D = value;
			}
		}

		public double EIdhS
		{
			[CompilerGenerated]
			get
			{
				return lsGb2discW7;
			}
			[CompilerGenerated]
			set
			{
				lsGb2discW7 = value;
			}
		}

		public double EIdhL
		{
			[CompilerGenerated]
			get
			{
				return Mbkb2pRfqSo;
			}
			[CompilerGenerated]
			set
			{
				Mbkb2pRfqSo = value;
			}
		}

		public double FS
		{
			[CompilerGenerated]
			get
			{
				return XGdb2tdahA6;
			}
			[CompilerGenerated]
			set
			{
				XGdb2tdahA6 = value;
			}
		}

		public double FDhS
		{
			[CompilerGenerated]
			get
			{
				return ckbb2zUMklR;
			}
			[CompilerGenerated]
			set
			{
				ckbb2zUMklR = value;
			}
		}

		public double FDhL
		{
			[CompilerGenerated]
			get
			{
				return B8FbfVt1WpQ;
			}
			[CompilerGenerated]
			set
			{
				B8FbfVt1WpQ = value;
			}
		}

		public double Eb
		{
			[CompilerGenerated]
			get
			{
				return GirbfnvVpfS;
			}
			[CompilerGenerated]
			set
			{
				GirbfnvVpfS = value;
			}
		}

		public double Es
		{
			[CompilerGenerated]
			get
			{
				return dk0bfsd7Mr0;
			}
			[CompilerGenerated]
			set
			{
				dk0bfsd7Mr0 = value;
			}
		}

		public double RbtSer
		{
			[CompilerGenerated]
			get
			{
				return XW7bfH6HksB;
			}
			[CompilerGenerated]
			set
			{
				XW7bfH6HksB = value;
			}
		}

		public double PhiCr
		{
			[CompilerGenerated]
			get
			{
				return tmbbfUKXbKa;
			}
			[CompilerGenerated]
			set
			{
				tmbbfUKXbKa = value;
			}
		}

		public double SpanLength
		{
			[CompilerGenerated]
			get
			{
				return CqlbfL36Ksa;
			}
			[CompilerGenerated]
			set
			{
				CqlbfL36Ksa = value;
			}
		}

		internal static bool RtJHvvfdcnley5ZXpnO5()
		{
			return hXu5H5fdNYksgkMyigYT == null;
		}
	}

	private class LpsmAbbfCdpU8Ehqssp9
	{
		public double B;

		public double H;

		public List<(double b, double h, double len)> Members = new List<(double, double, double)>();

		internal static object GfVNOIfd32qpORZrXaCN;

		internal static bool iQlNvJfdZUayYl1NrK5X()
		{
			return GfVNOIfd32qpORZrXaCN == null;
		}
	}

	private class l55XgEbfid7AAnEP7W8T
	{
		public HivDcjbfGdkeNJe5FAfu B;

		public double I9tbfeJLrUt;

		public double XyrbfleZqkt;

		public double xItbfMm7nHU;

		public double YRhbf9xmqrL;

		public double RHubfx9ffvv;

		public double TuebfmjxMFK;

		public double vhCbfjZlw8M;

		public double eycbfNGYOIc;

		public double AH4bfc6BjRS;

		public double pDNbfThvIOd;

		public double IfVbf30rBv9;

		public double TRubfZy21cP;

		public double fBAbfPFfo2s;

		public double a1cbfRYUc8e;

		public double TCPbfJkSHVN;

		public double uvAbfD2Dgfp;

		public double LLsbfb39tyU;

		public double lVDbfvOFx7p;

		public bool fDobfBL4Rch;

		internal static object ptsDQSfdRgK1XnxPme39;

		internal static bool dwC1wefdJNNPK6ETMrp4()
		{
			return ptsDQSfdRgK1XnxPme39 == null;
		}
	}

	public class HivDcjbfGdkeNJe5FAfu
	{
		[CompilerGenerated]
		private string UMwbfhnvifD;

		[CompilerGenerated]
		private string OygbfwkoOE3;

		[CompilerGenerated]
		private string PfabfQamnHo;

		[CompilerGenerated]
		private double aUcbf6TWT2y;

		[CompilerGenerated]
		private string q8qbfrnW8be;

		[CompilerGenerated]
		private double iWMbfX8PcNp;

		[CompilerGenerated]
		private double KGEbf0DQldl;

		[CompilerGenerated]
		private string Qh3bf25kKgY;

		[CompilerGenerated]
		private double djybffFoH43;

		[CompilerGenerated]
		private string xpTbfI4KOgN;

		[CompilerGenerated]
		private string lkabfyqwcT5;

		[CompilerGenerated]
		private bool RTwbfSe2qvv = true;

		[CompilerGenerated]
		private readonly List<string> sWGbfWILAGv = new List<string>();

		internal static object kp9lvofdboSKiVmj88dd;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return UMwbfhnvifD;
			}
			[CompilerGenerated]
			set
			{
				UMwbfhnvifD = value;
			}
		}

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return OygbfwkoOE3;
			}
			[CompilerGenerated]
			set
			{
				OygbfwkoOE3 = value;
			}
		}

		public string SectionName
		{
			[CompilerGenerated]
			get
			{
				return PfabfQamnHo;
			}
			[CompilerGenerated]
			set
			{
				PfabfQamnHo = value;
			}
		}

		public double Length
		{
			[CompilerGenerated]
			get
			{
				return aUcbf6TWT2y;
			}
			[CompilerGenerated]
			set
			{
				aUcbf6TWT2y = value;
			}
		}

		public string Direction
		{
			[CompilerGenerated]
			get
			{
				return q8qbfrnW8be;
			}
			[CompilerGenerated]
			set
			{
				q8qbfrnW8be = value;
			}
		}

		public double AxisCoord
		{
			[CompilerGenerated]
			get
			{
				return iWMbfX8PcNp;
			}
			[CompilerGenerated]
			set
			{
				iWMbfX8PcNp = value;
			}
		}

		public double SpanCoord
		{
			[CompilerGenerated]
			get
			{
				return KGEbf0DQldl;
			}
			[CompilerGenerated]
			set
			{
				KGEbf0DQldl = value;
			}
		}

		public string Storey
		{
			[CompilerGenerated]
			get
			{
				return Qh3bf25kKgY;
			}
			[CompilerGenerated]
			set
			{
				Qh3bf25kKgY = value;
			}
		}

		public double ZMid
		{
			[CompilerGenerated]
			get
			{
				return djybffFoH43;
			}
			[CompilerGenerated]
			set
			{
				djybffFoH43 = value;
			}
		}

		public string Pt1
		{
			[CompilerGenerated]
			get
			{
				return xpTbfI4KOgN;
			}
			[CompilerGenerated]
			set
			{
				xpTbfI4KOgN = value;
			}
		}

		public string Pt2
		{
			[CompilerGenerated]
			get
			{
				return lkabfyqwcT5;
			}
			[CompilerGenerated]
			set
			{
				lkabfyqwcT5 = value;
			}
		}

		public bool IsMain
		{
			[CompilerGenerated]
			get
			{
				return RTwbfSe2qvv;
			}
			[CompilerGenerated]
			set
			{
				RTwbfSe2qvv = value;
			}
		}

		public List<string> SupportBeams
		{
			[CompilerGenerated]
			get
			{
				return sWGbfWILAGv;
			}
		}

		internal static bool MiILVxfdvHeWnvFesY8A()
		{
			return kp9lvofdboSKiVmj88dd == null;
		}
	}

	public class RbS2Uvbf8CcCcvVFuSYM
	{
		[CompilerGenerated]
		private string OjXbf5xV9xy;

		[CompilerGenerated]
		private string Vv7bfumFWur;

		[CompilerGenerated]
		private double FJkbf1GhLWN;

		[CompilerGenerated]
		private string eaebf7vDYw9;

		[CompilerGenerated]
		private bool fBMbfOmkraS = true;

		[CompilerGenerated]
		private List<HivDcjbfGdkeNJe5FAfu> zF8bfqGOyUE = new List<HivDcjbfGdkeNJe5FAfu>();

		internal static object kKaOhffdGdFefHREjFGN;

		public string Storey
		{
			[CompilerGenerated]
			get
			{
				return OjXbf5xV9xy;
			}
			[CompilerGenerated]
			set
			{
				OjXbf5xV9xy = value;
			}
		}

		public string Direction
		{
			[CompilerGenerated]
			get
			{
				return Vv7bfumFWur;
			}
			[CompilerGenerated]
			set
			{
				Vv7bfumFWur = value;
			}
		}

		public double AxisCoordMean
		{
			[CompilerGenerated]
			get
			{
				return FJkbf1GhLWN;
			}
			[CompilerGenerated]
			set
			{
				FJkbf1GhLWN = value;
			}
		}

		public string GroupLabel
		{
			[CompilerGenerated]
			get
			{
				return eaebf7vDYw9;
			}
			[CompilerGenerated]
			set
			{
				eaebf7vDYw9 = value;
			}
		}

		public bool IsMain
		{
			[CompilerGenerated]
			get
			{
				return fBMbfOmkraS;
			}
			[CompilerGenerated]
			set
			{
				fBMbfOmkraS = value;
			}
		}

		public List<HivDcjbfGdkeNJe5FAfu> Items
		{
			[CompilerGenerated]
			get
			{
				return zF8bfqGOyUE;
			}
			[CompilerGenerated]
			set
			{
				zF8bfqGOyUE = value;
			}
		}

		internal static bool zY8BZcfdh45yeHpHthnf()
		{
			return kKaOhffdGdFefHREjFGN == null;
		}
	}

	public class qd0QA6bfg6a6rdYYZt28
	{
		[CompilerGenerated]
		private string QH8bfadBfa0;

		[CompilerGenerated]
		private string Pi6bfKqlJUZ;

		[CompilerGenerated]
		private string m30bfEinOkT;

		[CompilerGenerated]
		private double JOjbf436oHT;

		[CompilerGenerated]
		private string XrYbfo9VKo9;

		[CompilerGenerated]
		private double ba0bfkgECQU;

		[CompilerGenerated]
		private double r86bfAFwSQe;

		[CompilerGenerated]
		private bool rvRbfFVWalh;

		[CompilerGenerated]
		private double NAKbfYVYsqD;

		[CompilerGenerated]
		private double zvEbfdRZD6R;

		[CompilerGenerated]
		private string TUsbfpIdI1T;

		[CompilerGenerated]
		private string NdUbfttY28x;

		internal static object qxV731fdQ3eLUkqx668h;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return QH8bfadBfa0;
			}
			[CompilerGenerated]
			set
			{
				QH8bfadBfa0 = value;
			}
		}

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return Pi6bfKqlJUZ;
			}
			[CompilerGenerated]
			set
			{
				Pi6bfKqlJUZ = value;
			}
		}

		public string SectionName
		{
			[CompilerGenerated]
			get
			{
				return m30bfEinOkT;
			}
			[CompilerGenerated]
			set
			{
				m30bfEinOkT = value;
			}
		}

		public double Length
		{
			[CompilerGenerated]
			get
			{
				return JOjbf436oHT;
			}
			[CompilerGenerated]
			set
			{
				JOjbf436oHT = value;
			}
		}

		public string Storey
		{
			[CompilerGenerated]
			get
			{
				return XrYbfo9VKo9;
			}
			[CompilerGenerated]
			set
			{
				XrYbfo9VKo9 = value;
			}
		}

		public double ZMid
		{
			[CompilerGenerated]
			get
			{
				return ba0bfkgECQU;
			}
			[CompilerGenerated]
			set
			{
				ba0bfkgECQU = value;
			}
		}

		public double AxisAngle
		{
			[CompilerGenerated]
			get
			{
				return r86bfAFwSQe;
			}
			[CompilerGenerated]
			set
			{
				r86bfAFwSQe = value;
			}
		}

		public bool SwapLocalAxes
		{
			[CompilerGenerated]
			get
			{
				return rvRbfFVWalh;
			}
			[CompilerGenerated]
			set
			{
				rvRbfFVWalh = value;
			}
		}

		public double X
		{
			[CompilerGenerated]
			get
			{
				return NAKbfYVYsqD;
			}
			[CompilerGenerated]
			set
			{
				NAKbfYVYsqD = value;
			}
		}

		public double Y
		{
			[CompilerGenerated]
			get
			{
				return zvEbfdRZD6R;
			}
			[CompilerGenerated]
			set
			{
				zvEbfdRZD6R = value;
			}
		}

		public string Pt1
		{
			[CompilerGenerated]
			get
			{
				return TUsbfpIdI1T;
			}
			[CompilerGenerated]
			set
			{
				TUsbfpIdI1T = value;
			}
		}

		public string Pt2
		{
			[CompilerGenerated]
			get
			{
				return NdUbfttY28x;
			}
			[CompilerGenerated]
			set
			{
				NdUbfttY28x = value;
			}
		}

		internal static bool rswfjofd6i1qOZmly36e()
		{
			return qxV731fdQ3eLUkqx668h == null;
		}
	}

	public class BeamForces
	{
		[CompilerGenerated]
		private readonly List<(double, double)> OTQbfzejxgT = new List<(double, double)>();

		[CompilerGenerated]
		private readonly List<(double, double)> CHubIVpFfqB = new List<(double, double)>();

		[CompilerGenerated]
		private readonly List<(double, double)> dc8bInVvSIC = new List<(double, double)>();

		internal static object EILFJyfdXdaUHFQBGC3o;

		public List<(double M, double Q)> Left
		{
			[CompilerGenerated]
			get
			{
				return OTQbfzejxgT;
			}
		}

		public List<(double M, double Q)> Span
		{
			[CompilerGenerated]
			get
			{
				return CHubIVpFfqB;
			}
		}

		public List<(double M, double Q)> Right
		{
			[CompilerGenerated]
			get
			{
				return dc8bInVvSIC;
			}
		}

		internal static bool QA0m8Ifd0e9i1LbnbZcJ()
		{
			return EILFJyfdXdaUHFQBGC3o == null;
		}
	}

	public class c3gPYrbIsRgp9ooBcGL5
	{
		[CompilerGenerated]
		private double YrgbIHvnrGM;

		[CompilerGenerated]
		private double GUabIUB0OjW;

		[CompilerGenerated]
		private double ge4bILHWLQH;

		private static object cTZsZofdfNWFJ9B7TSS9;

		public double P
		{
			[CompilerGenerated]
			get
			{
				return YrgbIHvnrGM;
			}
			[CompilerGenerated]
			set
			{
				YrgbIHvnrGM = value;
			}
		}

		public double Mx
		{
			[CompilerGenerated]
			get
			{
				return GUabIUB0OjW;
			}
			[CompilerGenerated]
			set
			{
				GUabIUB0OjW = value;
			}
		}

		public double My
		{
			[CompilerGenerated]
			get
			{
				return ge4bILHWLQH;
			}
			[CompilerGenerated]
			set
			{
				ge4bILHWLQH = value;
			}
		}

		internal static bool jCupGafdIucjbqDNqNNk()
		{
			return cTZsZofdfNWFJ9B7TSS9 == null;
		}
	}

	public class sIxD72bICfDobYfRM7ic
	{
		[CompilerGenerated]
		private double LRQbIiJ87LO;

		[CompilerGenerated]
		private double TvkbIeaqu8v;

		[CompilerGenerated]
		private double iZibIlB0yIP;

		[CompilerGenerated]
		private double g3obIMjJ6sp;

		internal static object oodBM0fdSQpE5ZG12tck;

		public double di
		{
			[CompilerGenerated]
			get
			{
				return LRQbIiJ87LO;
			}
			[CompilerGenerated]
			set
			{
				LRQbIiJ87LO = value;
			}
		}

		public double yi
		{
			[CompilerGenerated]
			get
			{
				return TvkbIeaqu8v;
			}
			[CompilerGenerated]
			set
			{
				TvkbIeaqu8v = value;
			}
		}

		public double xi
		{
			[CompilerGenerated]
			get
			{
				return iZibIlB0yIP;
			}
			[CompilerGenerated]
			set
			{
				iZibIlB0yIP = value;
			}
		}

		public double area
		{
			[CompilerGenerated]
			get
			{
				return g3obIMjJ6sp;
			}
			[CompilerGenerated]
			set
			{
				g3obIMjJ6sp = value;
			}
		}

		internal static bool i9ulQEfdWfXcMGVqtVZ6()
		{
			return oodBM0fdSQpE5ZG12tck == null;
		}
	}

	public class OqjZmobI9YtOmbvg3jEG
	{
		[CompilerGenerated]
		private double hwSbIxPYujL;

		[CompilerGenerated]
		private double E8xbImv2C67;

		private static object ojJfNcfd5aygA15DiM2Z;

		public double N
		{
			[CompilerGenerated]
			get
			{
				return hwSbIxPYujL;
			}
			[CompilerGenerated]
			set
			{
				hwSbIxPYujL = value;
			}
		}

		public double M
		{
			[CompilerGenerated]
			get
			{
				return E8xbImv2C67;
			}
			[CompilerGenerated]
			set
			{
				E8xbImv2C67 = value;
			}
		}

		internal static bool iNEw0kfdurZ2eehAE2Bv()
		{
			return ojJfNcfd5aygA15DiM2Z == null;
		}
	}

	public class MbuLglbIjb3CPFQ0KvUh
	{
		[CompilerGenerated]
		private int YflbINBIumR;

		[CompilerGenerated]
		private int qTNbIcaAoJ0;

		[CompilerGenerated]
		private double Wk3bIT1UwpN;

		[CompilerGenerated]
		private double aIEbI3IJwgQ;

		[CompilerGenerated]
		private double VOgbIZ4tTQ2;

		[CompilerGenerated]
		private string bfobIPcOv85;

		private static object GO0dBNfd70AcUjiVw8iG;

		public int nx
		{
			[CompilerGenerated]
			get
			{
				return YflbINBIumR;
			}
			[CompilerGenerated]
			set
			{
				YflbINBIumR = value;
			}
		}

		public int ny
		{
			[CompilerGenerated]
			get
			{
				return qTNbIcaAoJ0;
			}
			[CompilerGenerated]
			set
			{
				qTNbIcaAoJ0 = value;
			}
		}

		public double d
		{
			[CompilerGenerated]
			get
			{
				return Wk3bIT1UwpN;
			}
			[CompilerGenerated]
			set
			{
				Wk3bIT1UwpN = value;
			}
		}

		public double As
		{
			[CompilerGenerated]
			get
			{
				return aIEbI3IJwgQ;
			}
			[CompilerGenerated]
			set
			{
				aIEbI3IJwgQ = value;
			}
		}

		public double mu
		{
			[CompilerGenerated]
			get
			{
				return VOgbIZ4tTQ2;
			}
			[CompilerGenerated]
			set
			{
				VOgbIZ4tTQ2 = value;
			}
		}

		public string name
		{
			[CompilerGenerated]
			get
			{
				return bfobIPcOv85;
			}
			[CompilerGenerated]
			set
			{
				bfobIPcOv85 = value;
			}
		}

		internal static bool fPajk0fdOgE0Aj1X2sOe()
		{
			return GO0dBNfd70AcUjiVw8iG == null;
		}
	}

	public class USixsabIRTPyG3GcekOy
	{
		[CompilerGenerated]
		private string MQqbIJc3He3;

		[CompilerGenerated]
		private string rycbIDqTOE8;

		[CompilerGenerated]
		private string iarbIbP0yMF;

		[CompilerGenerated]
		private string TJNbIvVepC1;

		[CompilerGenerated]
		private string IfSbIBqcWWQ;

		[CompilerGenerated]
		private string QLabIGxTAyE;

		[CompilerGenerated]
		private string rOCbIhiAJDV;

		[CompilerGenerated]
		private double xaAbIw7vM7f;

		[CompilerGenerated]
		private double TeobIQU7akE;

		[CompilerGenerated]
		private double vInbI6YRfeC;

		[CompilerGenerated]
		private string SF2bIrXemEv;

		[CompilerGenerated]
		private string d8JbIXAkoQC;

		[CompilerGenerated]
		private string p6DbI038Nej;

		[CompilerGenerated]
		private double oa2bI2qQY6X;

		[CompilerGenerated]
		private double oBXbIfgteb8;

		[CompilerGenerated]
		private string KZwbIIys2Dq;

		[CompilerGenerated]
		private double X3bbIyXGxNt;

		[CompilerGenerated]
		private double dPubIS27QuZ;

		[CompilerGenerated]
		private double lc7bIWCHhJK;

		[CompilerGenerated]
		private double rHNbI8RgPap;

		[CompilerGenerated]
		private double sEEbI51dmes;

		[CompilerGenerated]
		private double dnYbIu5TDTV;

		[CompilerGenerated]
		private double NWAbI1FCKFm;

		[CompilerGenerated]
		private double Qs2bI7xrapI;

		[CompilerGenerated]
		private string agsbIOQdnrw;

		[CompilerGenerated]
		private string xjmbIqJjC1K;

		internal static object lOQLYrfdgeHRZsRLgC9T;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return MQqbIJc3He3;
			}
			[CompilerGenerated]
			set
			{
				MQqbIJc3He3 = value;
			}
		}

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return rycbIDqTOE8;
			}
			[CompilerGenerated]
			set
			{
				rycbIDqTOE8 = value;
			}
		}

		public string Storey
		{
			[CompilerGenerated]
			get
			{
				return iarbIbP0yMF;
			}
			[CompilerGenerated]
			set
			{
				iarbIbP0yMF = value;
			}
		}

		public string GroupLabel
		{
			[CompilerGenerated]
			get
			{
				return TJNbIvVepC1;
			}
			[CompilerGenerated]
			set
			{
				TJNbIvVepC1 = value;
			}
		}

		public string BeamType
		{
			[CompilerGenerated]
			get
			{
				return IfSbIBqcWWQ;
			}
			[CompilerGenerated]
			set
			{
				IfSbIBqcWWQ = value;
			}
		}

		public string InitSec
		{
			[CompilerGenerated]
			get
			{
				return QLabIGxTAyE;
			}
			[CompilerGenerated]
			set
			{
				QLabIGxTAyE = value;
			}
		}

		public string FinalSec
		{
			[CompilerGenerated]
			get
			{
				return rOCbIhiAJDV;
			}
			[CompilerGenerated]
			set
			{
				rOCbIhiAJDV = value;
			}
		}

		public double MLeft
		{
			[CompilerGenerated]
			get
			{
				return xaAbIw7vM7f;
			}
			[CompilerGenerated]
			set
			{
				xaAbIw7vM7f = value;
			}
		}

		public double MSpan
		{
			[CompilerGenerated]
			get
			{
				return TeobIQU7akE;
			}
			[CompilerGenerated]
			set
			{
				TeobIQU7akE = value;
			}
		}

		public double MRight
		{
			[CompilerGenerated]
			get
			{
				return vInbI6YRfeC;
			}
			[CompilerGenerated]
			set
			{
				vInbI6YRfeC = value;
			}
		}

		public string RebarLeft
		{
			[CompilerGenerated]
			get
			{
				return SF2bIrXemEv;
			}
			[CompilerGenerated]
			set
			{
				SF2bIrXemEv = value;
			}
		}

		public string RebarSpan
		{
			[CompilerGenerated]
			get
			{
				return d8JbIXAkoQC;
			}
			[CompilerGenerated]
			set
			{
				d8JbIXAkoQC = value;
			}
		}

		public string RebarRight
		{
			[CompilerGenerated]
			get
			{
				return p6DbI038Nej;
			}
			[CompilerGenerated]
			set
			{
				p6DbI038Nej = value;
			}
		}

		public double MuMax
		{
			[CompilerGenerated]
			get
			{
				return oa2bI2qQY6X;
			}
			[CompilerGenerated]
			set
			{
				oa2bI2qQY6X = value;
			}
		}

		public double Shear
		{
			[CompilerGenerated]
			get
			{
				return oBXbIfgteb8;
			}
			[CompilerGenerated]
			set
			{
				oBXbIfgteb8 = value;
			}
		}

		public string Stirrup
		{
			[CompilerGenerated]
			get
			{
				return KZwbIIys2Dq;
			}
			[CompilerGenerated]
			set
			{
				KZwbIIys2Dq = value;
			}
		}

		public double CrackShort
		{
			[CompilerGenerated]
			get
			{
				return X3bbIyXGxNt;
			}
			[CompilerGenerated]
			set
			{
				X3bbIyXGxNt = value;
			}
		}

		public double CrackLong
		{
			[CompilerGenerated]
			get
			{
				return dPubIS27QuZ;
			}
			[CompilerGenerated]
			set
			{
				dPubIS27QuZ = value;
			}
		}

		public double Deflection
		{
			[CompilerGenerated]
			get
			{
				return lc7bIWCHhJK;
			}
			[CompilerGenerated]
			set
			{
				lc7bIWCHhJK = value;
			}
		}

		public double DeflectionLimit
		{
			[CompilerGenerated]
			get
			{
				return rHNbI8RgPap;
			}
			[CompilerGenerated]
			set
			{
				rHNbI8RgPap = value;
			}
		}

		public double MghLeft
		{
			[CompilerGenerated]
			get
			{
				return sEEbI51dmes;
			}
			[CompilerGenerated]
			set
			{
				sEEbI51dmes = value;
			}
		}

		public double MghSpan
		{
			[CompilerGenerated]
			get
			{
				return dnYbIu5TDTV;
			}
			[CompilerGenerated]
			set
			{
				dnYbIu5TDTV = value;
			}
		}

		public double MghRight
		{
			[CompilerGenerated]
			get
			{
				return NWAbI1FCKFm;
			}
			[CompilerGenerated]
			set
			{
				NWAbI1FCKFm = value;
			}
		}

		public double FsMin
		{
			[CompilerGenerated]
			get
			{
				return Qs2bI7xrapI;
			}
			[CompilerGenerated]
			set
			{
				Qs2bI7xrapI = value;
			}
		}

		public string Status
		{
			[CompilerGenerated]
			get
			{
				return agsbIOQdnrw;
			}
			[CompilerGenerated]
			set
			{
				agsbIOQdnrw = value;
			}
		}

		public string ThuyetMinhDetail
		{
			[CompilerGenerated]
			get
			{
				return xjmbIqJjC1K;
			}
			[CompilerGenerated]
			set
			{
				xjmbIqJjC1K = value;
			}
		}

		internal static bool wyZO0gfdadVb4hfenCf1()
		{
			return lOQLYrfdgeHRZsRLgC9T == null;
		}
	}

	public class y4fpAnbIgrm8jSyEUpGG
	{
		[CompilerGenerated]
		private string mgIbIaQdQIW;

		[CompilerGenerated]
		private string LHvbIK1v7Ei;

		[CompilerGenerated]
		private string bVBbIEXcfnk;

		[CompilerGenerated]
		private string KifbI4BYgTh;

		[CompilerGenerated]
		private string umebIoWFPel;

		[CompilerGenerated]
		private double j1MbIkV4KsV;

		[CompilerGenerated]
		private double r8AbIAXCoyy;

		[CompilerGenerated]
		private double l3TbIFArLm3;

		[CompilerGenerated]
		private double Nh7bIYvRY3Y;

		[CompilerGenerated]
		private string fypbIdbZVCM;

		[CompilerGenerated]
		private string lJdbIplnq4p;

		[CompilerGenerated]
		private string eggbItF0X1m;

		internal static object GKJGXWfdEjfYZaWKtJft;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return mgIbIaQdQIW;
			}
			[CompilerGenerated]
			set
			{
				mgIbIaQdQIW = value;
			}
		}

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return LHvbIK1v7Ei;
			}
			[CompilerGenerated]
			set
			{
				LHvbIK1v7Ei = value;
			}
		}

		public string Storey
		{
			[CompilerGenerated]
			get
			{
				return bVBbIEXcfnk;
			}
			[CompilerGenerated]
			set
			{
				bVBbIEXcfnk = value;
			}
		}

		public string InitSec
		{
			[CompilerGenerated]
			get
			{
				return KifbI4BYgTh;
			}
			[CompilerGenerated]
			set
			{
				KifbI4BYgTh = value;
			}
		}

		public string FinalSec
		{
			[CompilerGenerated]
			get
			{
				return umebIoWFPel;
			}
			[CompilerGenerated]
			set
			{
				umebIoWFPel = value;
			}
		}

		public double P
		{
			[CompilerGenerated]
			get
			{
				return j1MbIkV4KsV;
			}
			[CompilerGenerated]
			set
			{
				j1MbIkV4KsV = value;
			}
		}

		public double Mx
		{
			[CompilerGenerated]
			get
			{
				return r8AbIAXCoyy;
			}
			[CompilerGenerated]
			set
			{
				r8AbIAXCoyy = value;
			}
		}

		public double My
		{
			[CompilerGenerated]
			get
			{
				return l3TbIFArLm3;
			}
			[CompilerGenerated]
			set
			{
				l3TbIFArLm3 = value;
			}
		}

		public double FS
		{
			[CompilerGenerated]
			get
			{
				return Nh7bIYvRY3Y;
			}
			[CompilerGenerated]
			set
			{
				Nh7bIYvRY3Y = value;
			}
		}

		public string Rebar
		{
			[CompilerGenerated]
			get
			{
				return fypbIdbZVCM;
			}
			[CompilerGenerated]
			set
			{
				fypbIdbZVCM = value;
			}
		}

		public string Status
		{
			[CompilerGenerated]
			get
			{
				return lJdbIplnq4p;
			}
			[CompilerGenerated]
			set
			{
				lJdbIplnq4p = value;
			}
		}

		public string ThuyetMinhDetail
		{
			[CompilerGenerated]
			get
			{
				return eggbItF0X1m;
			}
			[CompilerGenerated]
			set
			{
				eggbItF0X1m = value;
			}
		}

		internal static bool MpMLMcfd46nhaNPwee78()
		{
			return GKJGXWfdEjfYZaWKtJft == null;
		}
	}

	public class TKZncJbIzSMiP1SfQ8Xi : INotifyPropertyChanged
	{
		private static readonly List<string> O99byVATdnj;

		private string Iifbyngrb7U = "Tu dong";

		private bool AImbysX4Tbs = true;

		private string kX3byHMJjsy;

		internal static object UikPQsfdkswCClniyTaV;

		public List<string> RoleOptions => O99byVATdnj;

		public string SelectedRole
		{
			get
			{
				return Iifbyngrb7U;
			}
			set
			{
				Iifbyngrb7U = value;
				OnPropertyChanged("SelectedRole");
			}
		}

		public bool IsSelected
		{
			get
			{
				return AImbysX4Tbs;
			}
			set
			{
				AImbysX4Tbs = value;
				OnPropertyChanged("IsSelected");
			}
		}

		public string Name
		{
			get
			{
				return kX3byHMJjsy;
			}
			set
			{
				kX3byHMJjsy = value;
				OnPropertyChanged("Name");
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
		}

		static TKZncJbIzSMiP1SfQ8Xi()
		{
			O99byVATdnj = new List<string> { "Tu dong", "Dam chinh", "Dam phu" };
		}

		internal static bool RcOwxpfdAonDNNsySnru()
		{
			return UikPQsfdkswCClniyTaV == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass231_0
	{
		public ToiUuHoaEtabsViewModel JGqbyRTUGWw;

		public List<string> ORcbyJ1qjXo;

		public List<string> LkBbyDqOLyg;

		public List<string> F4cbyb82rkB;

		public Func<double, bool> SMtbyvpV8Wb;

		public Func<double, bool> yFdbyB9FaGV;

		public Func<double, bool> WAebyGNn5On;

		public Func<double, bool> NNCbyh9O3lb;

		public Action Wqebywl0QhA;

		internal static _003C_003Ec__DisplayClass231_0 aCbRSDfpipvUUMtOnAvT;

		internal List<string> uHbbyjFvIGB()
		{
			List<string> list = JGqbyRTUGWw.Combos.Where((string c) => c.StartsWith("CB") || c.StartsWith("ULS") || c.StartsWith("UCOMBO")).ToList();
			if (list.Count == 0 && JGqbyRTUGWw.Combos.Count > 0)
			{
				list = JGqbyRTUGWw.Combos.Take(3).ToList();
			}
			return list;
		}

		internal void VJ1byNtaf6F()
		{
			try
			{
				List<double> list = JGqbyRTUGWw.UQ4xz7NfIE6(JGqbyRTUGWw.BeamBListText, 200.0);
				List<double> list2 = JGqbyRTUGWw.UQ4xz7NfIE6(JGqbyRTUGWw.BeamHListText, 300.0);
				List<double> list3 = JGqbyRTUGWw.UQ4xz7NfIE6(JGqbyRTUGWw.BeamSecBListText, 200.0);
				List<double> list4 = JGqbyRTUGWw.UQ4xz7NfIE6(JGqbyRTUGWw.BeamSecHListText, 250.0);
				List<double> list5 = JGqbyRTUGWw.UQ4xz7NfIE6(JGqbyRTUGWw.ColumnBListText, 220.0);
				List<double> list6 = JGqbyRTUGWw.UQ4xz7NfIE6(JGqbyRTUGWw.ColumnHListText, 220.0);
				List<double> list7 = list.Where((double x) => x >= JGqbyRTUGWw.MinBeamWidth).ToList();
				if (list7.Count > 0)
				{
					list = list7;
				}
				List<double> list8 = list3.Where((double x) => x >= JGqbyRTUGWw.MinBeamWidth).ToList();
				if (list8.Count > 0)
				{
					list3 = list8;
				}
				List<double> list9 = list5.Where((double x) => x >= JGqbyRTUGWw.MinColumnWidth).ToList();
				if (list9.Count > 0)
				{
					list5 = list9;
				}
				List<double> list10 = list6.Where((double x) => x >= JGqbyRTUGWw.MinColumnWidth).ToList();
				if (list10.Count > 0)
				{
					list6 = list10;
				}
				JGqbyRTUGWw.Log($"Ung vien DAM CHINH: b = {string.Join("/", list)}; h = {string.Join("/", list2)} (b >= {JGqbyRTUGWw.MinBeamWidth:F0}mm)");
				JGqbyRTUGWw.Log($"Ung vien DAM PHU  : b = {string.Join("/", list3)}; h = {string.Join("/", list4)} (b >= {JGqbyRTUGWw.MinBeamWidth:F0}mm)");
				JGqbyRTUGWw.Log($"Ung vien COT: b = {string.Join("/", list5)}; h = {string.Join("/", list6)} (canh >= {JGqbyRTUGWw.MinColumnWidth:F0}mm)");
				ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(JGqbyRTUGWw.SelectedConcrete);
				RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(JGqbyRTUGWw.SelectedLongitudinalRebar);
				RebarProperties b05F6bjIu0jYBC0XB7u4 = MaterialPropertyTables.yBfjIkkTI0I(JGqbyRTUGWw.SelectedStirrupRebar);
				double rb = concrete.Rb;
				double rbn = concrete.Rbn;
				double rbtSer = concrete.RbtSer;
				double eb = concrete.Eb;
				double es = b05F6bjIu0jYBC0XB7u3.Es;
				double rs = b05F6bjIu0jYBC0XB7u3.Rs;
				double rsc = b05F6bjIu0jYBC0XB7u3.Rsc;
				double phiCreep = concrete.PhiCreep;
				if (string.IsNullOrEmpty(JGqbyRTUGWw.SelectedSlsTotalCombo) || string.IsNullOrEmpty(JGqbyRTUGWw.SelectedSlsLongCombo))
				{
					JGqbyRTUGWw.Log("CANH BAO: Chua chon du combo SLS (nut/vong). Se dung gan dung Mser = M_ULS/1.15 va Mdh = 0.75*Mser - nen chon combo tieu chuan de ket qua chinh xac.");
				}
				JGqbyRTUGWw.gCHmVSgxtuU.SetPresentUnits(eUnits.kN_m_C);
				List<(string, double)> list11 = JGqbyRTUGWw.yBkxz0ONbs0();
				JGqbyRTUGWw.Log($"Da doc {list11.Count} tang tu ETABS.");
				Dictionary<string, string> dictionary = JGqbyRTUGWw.dfwxzfHkaY8();
				JGqbyRTUGWw.Log($"Da ghi nhan tiet dien ban dau cua {dictionary.Count} phan tu.");
				string text = JGqbyRTUGWw.o0BxzIg93FY();
				HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				try
				{
					int NumberNames = 0;
					string[] MyName = null;
					if (JGqbyRTUGWw.gCHmVSgxtuU.PropFrame.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
					{
						string[] array = MyName;
						foreach (string item in array)
						{
							hashSet.Add(item);
						}
					}
				}
				catch (Exception ex)
				{
					JGqbyRTUGWw.Log("Loi khi cache danh sach tiet dien: " + ex.Message);
				}
				List<RbS2Uvbf8CcCcvVFuSYM> list12 = new List<RbS2Uvbf8CcCcvVFuSYM>();
				Dictionary<string, HivDcjbfGdkeNJe5FAfu> dictionary2 = new Dictionary<string, HivDcjbfGdkeNJe5FAfu>();
				if (JGqbyRTUGWw.IsOptimizeBeams)
				{
					list12 = JGqbyRTUGWw.Y9rxzStfVyn(list11);
					JGqbyRTUGWw.Log($"Phan tich va gom thanh cong {list12.Count} tuyen dam lien tuc.");
					foreach (RbS2Uvbf8CcCcvVFuSYM item5 in list12)
					{
						foreach (HivDcjbfGdkeNJe5FAfu item6 in item5.Items)
						{
							dictionary2[item6.Name] = item6;
						}
					}
				}
				List<qd0QA6bfg6a6rdYYZt28> list13 = new List<qd0QA6bfg6a6rdYYZt28>();
				List<List<qd0QA6bfg6a6rdYYZt28>> list14 = new List<List<qd0QA6bfg6a6rdYYZt28>>();
				if (JGqbyRTUGWw.IsOptimizeColumns)
				{
					list13 = JGqbyRTUGWw.xC5xzWvYaHh(list11);
					JGqbyRTUGWw.Log($"Phat hien {list13.Count} thanh cot dung trong model.");
					list14 = JGqbyRTUGWw.SIimVmfcKLc(list13);
					JGqbyRTUGWw.Log($"Gom cot thanh {list14.Count} tuyen cot theo phuong dung (stack) de rang buoc: cot tren <= cot duoi, doi tiet dien moi {Math.Max(1, JGqbyRTUGWw.ColumnChangeEveryNStories)} tang.");
				}
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				Dictionary<string, double> dictionary_ = new Dictionary<string, double>();
				HashSet<string> hashSet2 = new HashSet<string>();
				int num2 = 1;
				while (true)
				{
					if (num2 <= 5)
					{
						JGqbyRTUGWw.Log($"\n=== VONG LAP TOI UU HOA THU {num2}/5 ===");
						JGqbyRTUGWw.rR3xzvP0K5L(10 + num2 * 10, $"Chay vong lap toi uu {num2}...");
						if (!JGqbyRTUGWw.gCHmVSgxtuU.GetModelIsLocked())
						{
							JGqbyRTUGWw.Log("Model dang mo khoa. Dang chay phan tich noi luc (RunAnalysis)...");
							if (JGqbyRTUGWw.gCHmVSgxtuU.Analyze.RunAnalysis() != 0)
							{
								break;
							}
							JGqbyRTUGWw.Log("Chay phan tich noi luc hoan tat.");
						}
						JGqbyRTUGWw.gCHmVSgxtuU.SetPresentUnits(eUnits.kN_m_C);
						JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.DeselectAllCasesAndCombosForOutput();
						foreach (string item7 in ORcbyJ1qjXo)
						{
							JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.SetComboSelectedForOutput(item7);
						}
						if (!string.IsNullOrEmpty(JGqbyRTUGWw.SelectedSlsTotalCombo))
						{
							JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.SetComboSelectedForOutput(JGqbyRTUGWw.SelectedSlsTotalCombo);
						}
						if (!string.IsNullOrEmpty(JGqbyRTUGWw.SelectedSlsLongCombo))
						{
							JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.SetComboSelectedForOutput(JGqbyRTUGWw.SelectedSlsLongCombo);
						}
						flag = false;
						flag2 = false;
						Dictionary<string, (double, double, bool)> dictionary3 = new Dictionary<string, (double, double, bool)>();
						if (JGqbyRTUGWw.IsOptimizeBeams && list12.Count > 0)
						{
							JGqbyRTUGWw.Log("Dang tinh toan toi uu theo tuyen dam (dam chinh truoc, dam phu sau)...");
							Dictionary<string, double> dictionary4 = JGqbyRTUGWw.qrimVcCLJcm();
							Dictionary<string, (double, double)> dictionary5 = new Dictionary<string, (double, double)>();
							foreach (RbS2Uvbf8CcCcvVFuSYM item8 in list12)
							{
								foreach (HivDcjbfGdkeNJe5FAfu item9 in item8.Items)
								{
									Of4xz1cw5C4(item9.SectionName, out var double_, out var double_2);
									dictionary5[item9.Name] = (double_, double_2);
								}
							}
							foreach (RbS2Uvbf8CcCcvVFuSYM item10 in list12.OrderByDescending((RbS2Uvbf8CcCcvVFuSYM x) => x.IsMain))
							{
								List<double> list15 = (item10.IsMain ? list : list3);
								List<double> list16 = (item10.IsMain ? list2 : list4);
								List<double> list17 = new List<double>();
								List<double> list18 = new List<double>();
								List<double> list19 = new List<double>();
								List<double> list20 = new List<double>();
								List<bool> list21 = new List<bool>();
								foreach (HivDcjbfGdkeNJe5FAfu item11 in item10.Items)
								{
									Of4xz1cw5C4(item11.SectionName, out var double_3, out var double_4);
									BeamForces beamForces = JGqbyRTUGWw.SnWxz8IyhgA(item11.Name, LkBbyDqOLyg);
									if (beamForces.Left.Count == 0 || beamForces.Span.Count == 0 || beamForces.Right.Count == 0)
									{
										list17.Add(double_3);
										list18.Add(double_4);
										list19.Add(0.0);
										list20.Add(item11.Length);
										list21.Add(item: false);
										continue;
									}
									double num3 = beamForces.Left.Max(((double M, double Q) f) => Math.Abs(f.M));
									double num4 = beamForces.Span.Max(((double M, double Q) f) => Math.Abs(f.M));
									double num5 = beamForces.Right.Max(((double M, double Q) f) => Math.Abs(f.M));
									double double_5 = Math.Max(beamForces.Left.Max(((double M, double Q) f) => Math.Abs(f.Q)), beamForces.Right.Max(((double M, double Q) f) => Math.Abs(f.Q)));
									double num6 = num3 / 1.15;
									double double_6 = num6 * 0.75;
									double num7 = num4 / 1.15;
									double double_7 = num7 * 0.75;
									double num8 = num5 / 1.15;
									double double_8 = num8 * 0.75;
									if (!string.IsNullOrEmpty(JGqbyRTUGWw.SelectedSlsTotalCombo))
									{
										(num6, num7, num8) = JGqbyRTUGWw.PXBxz5qVNLU(item11.Name, JGqbyRTUGWw.SelectedSlsTotalCombo);
									}
									if (!string.IsNullOrEmpty(JGqbyRTUGWw.SelectedSlsLongCombo))
									{
										(double_6, double_7, double_8) = JGqbyRTUGWw.PXBxz5qVNLU(item11.Name, JGqbyRTUGWw.SelectedSlsLongCombo);
									}
									(double, double, bool) tuple3 = JGqbyRTUGWw.OZmxzqBdebH(num3, num4, num5, double_5, num6, double_6, num7, double_7, num8, double_8, item11.Length, list15, list16, rb, rbn, rbtSer, eb, es, rs, phiCreep, b05F6bjIu0jYBC0XB7u4.Rsw, concrete.Rbt);
									var (num9, num10, _) = tuple3;
									double double_9;
									double double_10;
									bool bool_;
									if (tuple3.Item3)
									{
										double_9 = num9;
										double_10 = num10;
										bool_ = false;
									}
									else
									{
										bool flag4 = false;
										double_9 = double_3;
										double_10 = double_4;
										if (!list15.Contains(double_3))
										{
											List<double> list_ = new List<double> { double_3 };
											(double, double, bool) tuple5 = JGqbyRTUGWw.OZmxzqBdebH(num3, num4, num5, double_5, num6, double_6, num7, double_7, num8, double_8, item11.Length, list_, list16, rb, rbn, rbtSer, eb, es, rs, phiCreep, b05F6bjIu0jYBC0XB7u4.Rsw, concrete.Rbt);
											var (num11, num12, _) = tuple5;
											if (tuple5.Item3)
											{
												double_9 = num11;
												double_10 = num12;
												flag4 = true;
												JGqbyRTUGWw.Log($"  ! Dam {item11.Name} ({item11.Label}): KHONG dat voi b trong danh sach ({string.Join("/", list15)}mm) -> giu b = {double_3:F0}mm (ngoai danh sach) va chon h = {num12:F0}mm. Muon ve b nho hon can noi danh sach h hoac tang duong kinh thep.");
											}
										}
										if (flag4)
										{
											bool_ = false;
										}
										else
										{
											JGqbyRTUGWw.AjmxzFpnU2w(double_3, double_4, bool_3: true, JGqbyRTUGWw.CoverBeams, list15, list16, out double_9, out double_10);
											bool_ = true;
											JGqbyRTUGWw.Log($"  ! Dam {item11.Name} ({item11.Label}): khong ung vien nao dat (ke ca giu b hien tai) -> tang {double_3:F0}x{double_4:F0} len {double_9:F0}x{double_10:F0}. Can noi danh sach kich thuoc.");
										}
									}
									JGqbyRTUGWw.qwtxzaUOKCT(item10, item11, double_9, double_10, bool_, dictionary_, dictionary5, list17, list18, list19, list20, list21);
								}
								if (list18.Count == 0)
								{
									continue;
								}
								double num13 = list17.Max();
								List<double> list22 = JGqbyRTUGWw.XgnxzKmYDcD(list18, list19, list20, list16, JGqbyRTUGWw.MaxBeamHStep);
								for (int num14 = 0; num14 < item10.Items.Count; num14++)
								{
									HivDcjbfGdkeNJe5FAfu hivDcjbfGdkeNJe5FAfu = item10.Items[num14];
									double num15 = double.MaxValue;
									if (!string.IsNullOrEmpty(hivDcjbfGdkeNJe5FAfu.Pt1) && dictionary4.TryGetValue(hivDcjbfGdkeNJe5FAfu.Pt1, out var value))
									{
										num15 = Math.Min(num15, value);
									}
									if (!string.IsNullOrEmpty(hivDcjbfGdkeNJe5FAfu.Pt2) && dictionary4.TryGetValue(hivDcjbfGdkeNJe5FAfu.Pt2, out var value2))
									{
										num15 = Math.Min(num15, value2);
									}
									if (!(num15 >= double.MaxValue) && num13 > num15 + 1E-06)
									{
										JGqbyRTUGWw.Log($"  ! Dam {hivDcjbfGdkeNJe5FAfu.Name} ({hivDcjbfGdkeNJe5FAfu.Label}): b = {num13:F0}mm > be rong cot do ({num15:F0}mm). Kiem tra cau tao nut dam-cot.");
									}
									dictionary3[hivDcjbfGdkeNJe5FAfu.Name] = (num13, list22[num14], list21[num14]);
									dictionary5[hivDcjbfGdkeNJe5FAfu.Name] = (num13, list22[num14]);
								}
							}
						}
						Dictionary<string, (double, double, double, string, double, double, double)> dictionary6 = new Dictionary<string, (double, double, double, string, double, double, double)>();
						if (JGqbyRTUGWw.IsOptimizeColumns && list13.Count > 0)
						{
							JGqbyRTUGWw.Log("Dang tinh toan toi uu tiet dien cot theo ham chi phi (be tong + thep + van khuon)...");
							foreach (qd0QA6bfg6a6rdYYZt28 item12 in list13)
							{
								Of4xz1cw5C4(item12.SectionName, out var double_11, out var double_12);
								List<c3gPYrbIsRgp9ooBcGL5> list23 = JGqbyRTUGWw.kvOxzu96lrX(item12.Name, F4cbyb82rkB, item12.SwapLocalAxes);
								if (list23.Count == 0)
								{
									continue;
								}
								(double, double, double, string, double, bool) tuple7 = JGqbyRTUGWw.UbhxzgBK4Qn(list23, item12.Length, list5, list6, rb, es, rs, rsc, eb);
								double double_13 = double_11;
								double double_14 = double_12;
								double item2 = 0.0;
								string item3 = "OverLimit";
								double item4 = 0.0;
								if (tuple7.Item6)
								{
									(double_13, double_14, item2, item3, item4, _) = tuple7;
									if (hashSet2.Contains(item12.Name))
									{
										double_13 = Math.Max(double_13, double_11);
										double_14 = Math.Max(double_14, double_12);
									}
								}
								else
								{
									JGqbyRTUGWw.j7NmVxZY9nu(double_11, double_12, "increase", list5, list6, out double_13, out double_14);
									if (double_13 != double_11 || double_14 != double_12)
									{
										hashSet2.Add(item12.Name);
									}
									JGqbyRTUGWw.Log($"  ! Cot {item12.Name} ({item12.Label}, L={item12.Length:F0}mm): KHONG ung vien nao dat FS >= {JGqbyRTUGWw.TargetFsColumns:F2} -> tang C{(int)double_11}x{(int)double_12} -> C{(int)double_13}x{(int)double_14}.");
								}
								if (double_13 != double_11 || double_14 != double_12)
								{
									dictionary6[item12.Name] = (double_13, double_14, item2, item3, item4, double_11, double_12);
								}
							}
						}
						if (JGqbyRTUGWw.IsOptimizeColumns && list14.Count > 0)
						{
							int num16 = Enumerable.Count(dictionary6, (KeyValuePair<string, (double b, double h, double fs, string rebarName, double mu, double oldB, double oldH)> kv) => !(kv.Value.b >= kv.Value.oldB) || kv.Value.h < kv.Value.oldH);
							int value3 = dictionary6.Count - num16;
							JGqbyRTUGWw.qk2mVNgWJ4Y(list14, dictionary6, list5, list6);
							int num17 = Enumerable.Count(dictionary6, (KeyValuePair<string, (double b, double h, double fs, string rebarName, double mu, double oldB, double oldH)> kv) => !(kv.Value.b >= kv.Value.oldB) || kv.Value.h < kv.Value.oldH);
							int value4 = dictionary6.Count - num17;
							JGqbyRTUGWw.Log($"De xuat cot: truoc rang buoc stack {num16} GIAM / {value3} TANG -> sau rang buoc {num17} GIAM / {value4} TANG (cot tren <= cot duoi, doi tiet dien moi {Math.Max(1, JGqbyRTUGWw.ColumnChangeEveryNStories)} tang, giam <= 100mm/lan doi).");
						}
						bool flag5 = false;
						if (JGqbyRTUGWw.IsOptimizeBeams)
						{
							foreach (KeyValuePair<string, (double, double, bool)> item13 in dictionary3)
							{
								if (dictionary2.TryGetValue(item13.Key, out var value5))
								{
									Of4xz1cw5C4(value5.SectionName, out var double_15, out var double_16);
									if (item13.Value.Item1 != double_15 || item13.Value.Item2 != double_16)
									{
										flag5 = true;
										flag = true;
										break;
									}
								}
							}
						}
						if (JGqbyRTUGWw.IsOptimizeColumns && dictionary6.Count > 0)
						{
							flag5 = true;
							flag2 = true;
						}
						if (flag5)
						{
							if (JGqbyRTUGWw.gCHmVSgxtuU.GetModelIsLocked())
							{
								JGqbyRTUGWw.gCHmVSgxtuU.SetModelIsLocked(Lockit: false);
							}
							if (flag)
							{
								int num18 = 0;
								foreach (KeyValuePair<string, (double, double, bool)> item14 in dictionary3)
								{
									if (!dictionary2.TryGetValue(item14.Key, out var value6))
									{
										continue;
									}
									(double, double, bool) value7 = item14.Value;
									Of4xz1cw5C4(value6.SectionName, out var double_17, out var double_18);
									if (value7.Item1 != double_17 || value7.Item2 != double_18)
									{
										string text2 = $"D{(int)value7.Item1}x{(int)value7.Item2}";
										if (!hashSet.Contains(text2))
										{
											JGqbyRTUGWw.gCHmVSgxtuU.PropFrame.SetRectangle(text2, text, value7.Item2 / 1000.0, value7.Item1 / 1000.0);
											hashSet.Add(text2);
										}
										JGqbyRTUGWw.gCHmVSgxtuU.FrameObj.SetSection(value6.Name, text2);
										value6.SectionName = text2;
										num18++;
										string value8 = ((!value6.IsMain) ? "phu" : "chinh");
										JGqbyRTUGWw.Log($"  -> Dam {value8} {value6.Name} ({value6.Label}): D{(int)double_17}x{(int)double_18} -> {text2}");
									}
								}
								JGqbyRTUGWw.Log($"Da cap nhat tiet dien cho {num18} thanh dam.");
							}
							if (flag2)
							{
								int num19 = 0;
								foreach (KeyValuePair<string, (double, double, double, string, double, double, double)> item15 in dictionary6)
								{
									string qtsby6Jo3eO = item15.Key;
									(double, double, double, string, double, double, double) value9 = item15.Value;
									string text3 = $"C{(int)value9.Item1}x{(int)value9.Item2}";
									if (!hashSet.Contains(text3))
									{
										JGqbyRTUGWw.gCHmVSgxtuU.PropFrame.SetRectangle(text3, text, value9.Item2 / 1000.0, value9.Item1 / 1000.0);
										hashSet.Add(text3);
									}
									JGqbyRTUGWw.gCHmVSgxtuU.FrameObj.SetSection(qtsby6Jo3eO, text3);
									qd0QA6bfg6a6rdYYZt28 qd0QA6bfg6a6rdYYZt29 = list13.FirstOrDefault((qd0QA6bfg6a6rdYYZt28 c) => c.Name == qtsby6Jo3eO);
									if (qd0QA6bfg6a6rdYYZt29 != null)
									{
										qd0QA6bfg6a6rdYYZt29.SectionName = text3;
									}
									num19++;
									JGqbyRTUGWw.Log($"  -> Cot {qtsby6Jo3eO}: C{(int)value9.Item6}x{(int)value9.Item7} -> {text3} (FS={value9.Item3:F2}, Thep={value9.Item4}, mu={value9.Item5 * 100.0:F2}%)");
								}
								JGqbyRTUGWw.Log($"Da cap nhat tiet dien cho {num19} thanh cot.");
							}
							JGqbyRTUGWw.gCHmVSgxtuU.View.RefreshView(0, Zoom: false);
							Thread.Sleep(500);
						}
						if (flag5)
						{
							num2++;
							continue;
						}
						flag3 = true;
						JGqbyRTUGWw.Log($"\nSUCCESS: Mo hinh da hoi tu va dat trang thai toi uu tiet dien sau {num2} vong lap!");
					}
					if (!flag3)
					{
						JGqbyRTUGWw.Log("\nCANH BAO: Het 5 vong lap nhung mo hinh CHUA HOI TU hoan toan. Ket qua bao cao la trang thai cuoi cung - can ra soat cac cau kien con thay doi tiet dien o vong lap cuoi.");
					}
					JGqbyRTUGWw.rR3xzvP0K5L(70.0, "Chuan hoa chung loai tiet dien...");
					if (JGqbyRTUGWw.IsOptimizeBeams && list12.Count > 0 && JGqbyRTUGWw.MaxBeamSectionTypes > 0)
					{
						JGqbyRTUGWw.bLbmV3C3g6N(list12, JGqbyRTUGWw.MaxBeamSectionTypes, hashSet, text);
					}
					if (JGqbyRTUGWw.IsOptimizeColumns && list13.Count > 0 && JGqbyRTUGWw.MaxColumnSectionTypes > 0)
					{
						JGqbyRTUGWw.CKQmVZKuVP2(list13, list14, JGqbyRTUGWw.MaxColumnSectionTypes, hashSet, text);
					}
					JGqbyRTUGWw.Log("\nDang thu thap du lieu cuoi de xuat bao cao Excel...");
					JGqbyRTUGWw.rR3xzvP0K5L(80.0, "Sinh bao cao Excel...");
					if (!JGqbyRTUGWw.gCHmVSgxtuU.GetModelIsLocked())
					{
						JGqbyRTUGWw.gCHmVSgxtuU.Analyze.RunAnalysis();
					}
					JGqbyRTUGWw.gCHmVSgxtuU.SetPresentUnits(eUnits.kN_m_C);
					JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.DeselectAllCasesAndCombosForOutput();
					foreach (string item16 in ORcbyJ1qjXo)
					{
						JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.SetComboSelectedForOutput(item16);
					}
					if (!string.IsNullOrEmpty(JGqbyRTUGWw.SelectedSlsTotalCombo))
					{
						JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.SetComboSelectedForOutput(JGqbyRTUGWw.SelectedSlsTotalCombo);
					}
					if (!string.IsNullOrEmpty(JGqbyRTUGWw.SelectedSlsLongCombo))
					{
						JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.SetComboSelectedForOutput(JGqbyRTUGWw.SelectedSlsLongCombo);
					}
					if (JGqbyRTUGWw.IsOptimizeBeams && list12.Count > 0)
					{
						JGqbyRTUGWw.C4smVb2u7jE(list12, LkBbyDqOLyg, dictionary, rb, rbn, rbtSer, eb, es, rs, phiCreep);
					}
					if (JGqbyRTUGWw.IsOptimizeColumns && list13.Count > 0)
					{
						JGqbyRTUGWw.W2FmVvuD6aQ(list13, F4cbyb82rkB, dictionary, rb, es, rs, rsc, eb);
					}
					JGqbyRTUGWw.SelectedTabIndex = 1;
					((DispatcherObject)Application.Current).Dispatcher.Invoke<MessageBoxResult>((Func<MessageBoxResult>)(() => MessageBox.Show("Hoan tat qua trinh toi uu hoa va xuat thuyet minh Excel!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk)));
					return;
				}
				JGqbyRTUGWw.Log("Loi khi chay RunAnalysis.");
			}
			catch (Exception ex2)
			{
				Exception ex3 = ex2;
				Exception ex4 = ex3;
				JGqbyRTUGWw.Log("Loi nghiem trong: " + ex4.Message);
				((DispatcherObject)Application.Current).Dispatcher.Invoke<MessageBoxResult>((Func<MessageBoxResult>)(() => MessageBox.Show("Loi trong qua trinh chay: " + ex4.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand)));
			}
			finally
			{
				((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
				{
					JGqbyRTUGWw.IsBusy = false;
					CommandManager.InvalidateRequerySuggested();
				}));
			}
		}

		internal bool tT2bycHToXc(double x)
		{
			return x >= JGqbyRTUGWw.MinBeamWidth;
		}

		internal bool mGRbyTyRYfC(double x)
		{
			return x >= JGqbyRTUGWw.MinBeamWidth;
		}

		internal bool U8Yby34G52L(double x)
		{
			return x >= JGqbyRTUGWw.MinColumnWidth;
		}

		internal bool D8BbyZV15f3(double x)
		{
			return x >= JGqbyRTUGWw.MinColumnWidth;
		}

		internal void jHXbyPUwKAg()
		{
			JGqbyRTUGWw.IsBusy = false;
			CommandManager.InvalidateRequerySuggested();
		}

		internal static bool phERTYfpeXXqTeJlAyO0()
		{
			return aCbRSDfpipvUUMtOnAvT == null;
		}
	}

	[CompilerGenerated]
	private EventHandler lvXmVIOXT8B;

	private cOAPI LdEmVyBdfVu;

	private cSapModel gCHmVSgxtuU;

	private bool AaBmVWNNmnk;

	private bool HaMmV8BWn1M = true;

	private bool ntPmV5vieVA = true;

	[CompilerGenerated]
	private readonly List<ConcreteGrade> MRdmVudXrE7 = Enum.GetValues(typeof(ConcreteGrade)).Cast<ConcreteGrade>().ToList();

	[CompilerGenerated]
	private readonly List<RebarGrade> MjAmV1Xo0bw = Enum.GetValues(typeof(RebarGrade)).Cast<RebarGrade>().ToList();

	private ConcreteGrade qIAmV7paVcL = ConcreteGrade.B20;

	private RebarGrade N8CmVOvWfEL = RebarGrade.CB400V;

	private RebarGrade Ea4mVq47oxX;

	private double P2hmVgsFR0A = 35.0;

	private double yaZmVarP1Lq = 2.0;

	private double TWhmVKWxcPq = 200.0;

	private double PhomVEBsvmA = 50.0;

	private int n3XmV4Gr38R = 6;

	private double ejNmVoZp5YT = 1800000.0;

	private double HiAmVkdmLff = 15000.0;

	private double TR9mVAhD9XD = 250000.0;

	private double nmJmVFlriDC = 30.0;

	private double P1xmVYRnuF2 = 1.05;

	private double nw3mVdtrlwW = 0.8;

	private double DRDmVp6YAjU = 2.5;

	private double utWmVt4meu8 = 220.0;

	private int lDmmVza53kA = 2;

	private int bgDmnVYbZoQ = 4;

	private string QMKmnngwUAt = "";

	private string Cf1mnstanqY = "200, 220, 250, 300, 350, 400";

	private string YXnmnHwVlex = "300, 350, 400, 450, 500, 550, 600, 700, 800";

	private string VTqmnU4rdX6 = "200, 220, 250, 300";

	private string hlhmnLeb8kX = "250, 300, 350, 400, 450, 500";

	private string laymnC74ReB = "16, 18, 20, 22, 25";

	private string MXNmni1th5h = "6";

	private string zp1mnehffT4 = "220, 300, 350, 400, 450, 500, 600";

	private string BPMmnliJwqd = "220, 300, 350, 400, 450, 500, 600";

	private string WjJmnMlm8hE = "16, 18, 20, 22, 25";

	[CompilerGenerated]
	private readonly ObservableCollection<USixsabIRTPyG3GcekOy> WfLmn9Y8upY = new ObservableCollection<USixsabIRTPyG3GcekOy>();

	[CompilerGenerated]
	private readonly ObservableCollection<y4fpAnbIgrm8jSyEUpGG> zcQmnxcZuPH = new ObservableCollection<y4fpAnbIgrm8jSyEUpGG>();

	[CompilerGenerated]
	private readonly ObservableCollection<TKZncJbIzSMiP1SfQ8Xi> kNnmnmDlLNC = new ObservableCollection<TKZncJbIzSMiP1SfQ8Xi>();

	[CompilerGenerated]
	private readonly ObservableCollection<TKZncJbIzSMiP1SfQ8Xi> iqNmnjDKPb1 = new ObservableCollection<TKZncJbIzSMiP1SfQ8Xi>();

	private int NqemnN4XsQH = 2;

	private double I8kmncsf2Bv = 25.0;

	private string kEwmnT9H9eR = "Chọn dầm hoặc cột trong bảng kết quả để xem thuyết minh chi tiết.";

	private string xvemn3cnsQe;

	private string x7nmnZmDWgD;

	private USixsabIRTPyG3GcekOy BpAmnPkM5HP;

	private y4fpAnbIgrm8jSyEUpGG fIgmnRVCPON;

	private int vDKmnJNiRgW;

	[CompilerGenerated]
	private readonly ObservableCollection<string> uXXmnDVnBLd = new ObservableCollection<string>();

	private string dglmnbJaVCY = "Chua ket noi voi ETABS.";

	private string e32mnv5TtnX = "";

	private string p0VmnBOsN0s = "San sang";

	private string sufmnG2BjGE = "0%";

	private double gDJmnh1f2Lo;

	[CompilerGenerated]
	private readonly ICommand FlmmnwYgYUY;

	[CompilerGenerated]
	private readonly ICommand mDEmnQh9CJt;

	[CompilerGenerated]
	private readonly ICommand lhvmn6bhj1U;

	[CompilerGenerated]
	private readonly ICommand ypEmnrbnSnO;

	[CompilerGenerated]
	private readonly ICommand mkDmnX4pFmV;

	[CompilerGenerated]
	private readonly ICommand Kgdmn03twOv;

	internal static object pO6xSV6PfE9ioTc7dvwg;

	public bool IsBusy
	{
		get
		{
			return AaBmVWNNmnk;
		}
		set
		{
			AaBmVWNNmnk = value;
			OnPropertyChanged("IsBusy");
		}
	}

	public bool IsOptimizeBeams
	{
		get
		{
			return HaMmV8BWn1M;
		}
		set
		{
			HaMmV8BWn1M = value;
			OnPropertyChanged("IsOptimizeBeams");
		}
	}

	public bool IsOptimizeColumns
	{
		get
		{
			return ntPmV5vieVA;
		}
		set
		{
			ntPmV5vieVA = value;
			OnPropertyChanged("IsOptimizeColumns");
		}
	}

	public List<ConcreteGrade> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return MRdmVudXrE7;
		}
	}

	public List<RebarGrade> RebarGrades
	{
		[CompilerGenerated]
		get
		{
			return MjAmV1Xo0bw;
		}
	}

	public ConcreteGrade SelectedConcrete
	{
		get
		{
			return qIAmV7paVcL;
		}
		set
		{
			qIAmV7paVcL = value;
			OnPropertyChanged("SelectedConcrete");
		}
	}

	public RebarGrade SelectedLongitudinalRebar
	{
		get
		{
			return N8CmVOvWfEL;
		}
		set
		{
			N8CmVOvWfEL = value;
			OnPropertyChanged("SelectedLongitudinalRebar");
		}
	}

	public RebarGrade SelectedStirrupRebar
	{
		get
		{
			return Ea4mVq47oxX;
		}
		set
		{
			Ea4mVq47oxX = value;
			OnPropertyChanged("SelectedStirrupRebar");
		}
	}

	public double CoverBeams
	{
		get
		{
			return P2hmVgsFR0A;
		}
		set
		{
			P2hmVgsFR0A = value;
			OnPropertyChanged("CoverBeams");
		}
	}

	public double MaxRebarRatioBeams
	{
		get
		{
			return yaZmVarP1Lq;
		}
		set
		{
			yaZmVarP1Lq = value;
			OnPropertyChanged("MaxRebarRatioBeams");
		}
	}

	public double MinBeamWidth
	{
		get
		{
			return TWhmVKWxcPq;
		}
		set
		{
			TWhmVKWxcPq = value;
			OnPropertyChanged("MinBeamWidth");
		}
	}

	public double MaxBeamHStep
	{
		get
		{
			return PhomVEBsvmA;
		}
		set
		{
			PhomVEBsvmA = value;
			OnPropertyChanged("MaxBeamHStep");
		}
	}

	public int MaxBeamSectionTypes
	{
		get
		{
			return n3XmV4Gr38R;
		}
		set
		{
			n3XmV4Gr38R = value;
			OnPropertyChanged("MaxBeamSectionTypes");
		}
	}

	public double UnitPriceConcrete
	{
		get
		{
			return ejNmVoZp5YT;
		}
		set
		{
			ejNmVoZp5YT = value;
			OnPropertyChanged("UnitPriceConcrete");
		}
	}

	public double UnitPriceSteel
	{
		get
		{
			return HiAmVkdmLff;
		}
		set
		{
			HiAmVkdmLff = value;
			OnPropertyChanged("UnitPriceSteel");
		}
	}

	public double UnitPriceFormwork
	{
		get
		{
			return TR9mVAhD9XD;
		}
		set
		{
			TR9mVAhD9XD = value;
			OnPropertyChanged("UnitPriceFormwork");
		}
	}

	public double CoverColumns
	{
		get
		{
			return nmJmVFlriDC;
		}
		set
		{
			nmJmVFlriDC = value;
			OnPropertyChanged("CoverColumns");
		}
	}

	public double TargetFsColumns
	{
		get
		{
			return P1xmVYRnuF2;
		}
		set
		{
			P1xmVYRnuF2 = value;
			OnPropertyChanged("TargetFsColumns");
		}
	}

	public double MinRebarRatioColumns
	{
		get
		{
			return nw3mVdtrlwW;
		}
		set
		{
			nw3mVdtrlwW = value;
			OnPropertyChanged("MinRebarRatioColumns");
		}
	}

	public double MaxRebarRatioColumns
	{
		get
		{
			return DRDmVp6YAjU;
		}
		set
		{
			DRDmVp6YAjU = value;
			OnPropertyChanged("MaxRebarRatioColumns");
		}
	}

	public double MinColumnWidth
	{
		get
		{
			return utWmVt4meu8;
		}
		set
		{
			utWmVt4meu8 = value;
			OnPropertyChanged("MinColumnWidth");
		}
	}

	public int ColumnChangeEveryNStories
	{
		get
		{
			return lDmmVza53kA;
		}
		set
		{
			lDmmVza53kA = value;
			OnPropertyChanged("ColumnChangeEveryNStories");
		}
	}

	public int MaxColumnSectionTypes
	{
		get
		{
			return bgDmnVYbZoQ;
		}
		set
		{
			bgDmnVYbZoQ = value;
			OnPropertyChanged("MaxColumnSectionTypes");
		}
	}

	public string ExportPath
	{
		get
		{
			return QMKmnngwUAt;
		}
		set
		{
			QMKmnngwUAt = value;
			OnPropertyChanged("ExportPath");
		}
	}

	public string BeamBListText
	{
		get
		{
			return Cf1mnstanqY;
		}
		set
		{
			Cf1mnstanqY = value;
			OnPropertyChanged("BeamBListText");
		}
	}

	public string BeamHListText
	{
		get
		{
			return YXnmnHwVlex;
		}
		set
		{
			YXnmnHwVlex = value;
			OnPropertyChanged("BeamHListText");
		}
	}

	public string BeamSecBListText
	{
		get
		{
			return VTqmnU4rdX6;
		}
		set
		{
			VTqmnU4rdX6 = value;
			OnPropertyChanged("BeamSecBListText");
		}
	}

	public string BeamSecHListText
	{
		get
		{
			return hlhmnLeb8kX;
		}
		set
		{
			hlhmnLeb8kX = value;
			OnPropertyChanged("BeamSecHListText");
		}
	}

	public string BeamBarDiametersText
	{
		get
		{
			return laymnC74ReB;
		}
		set
		{
			laymnC74ReB = value;
			OnPropertyChanged("BeamBarDiametersText");
		}
	}

	public string BeamStirrupDiameterText
	{
		get
		{
			return MXNmni1th5h;
		}
		set
		{
			MXNmni1th5h = value;
			OnPropertyChanged("BeamStirrupDiameterText");
		}
	}

	public string ColumnBListText
	{
		get
		{
			return zp1mnehffT4;
		}
		set
		{
			zp1mnehffT4 = value;
			OnPropertyChanged("ColumnBListText");
		}
	}

	public string ColumnHListText
	{
		get
		{
			return BPMmnliJwqd;
		}
		set
		{
			BPMmnliJwqd = value;
			OnPropertyChanged("ColumnHListText");
		}
	}

	public string ColumnBarDiametersText
	{
		get
		{
			return WjJmnMlm8hE;
		}
		set
		{
			WjJmnMlm8hE = value;
			OnPropertyChanged("ColumnBarDiametersText");
		}
	}

	public ObservableCollection<USixsabIRTPyG3GcekOy> BeamResults
	{
		[CompilerGenerated]
		get
		{
			return WfLmn9Y8upY;
		}
	}

	public ObservableCollection<y4fpAnbIgrm8jSyEUpGG> ColumnResults
	{
		[CompilerGenerated]
		get
		{
			return zcQmnxcZuPH;
		}
	}

	public ObservableCollection<TKZncJbIzSMiP1SfQ8Xi> BeamSectionsToOptimize
	{
		[CompilerGenerated]
		get
		{
			return kNnmnmDlLNC;
		}
	}

	public ObservableCollection<TKZncJbIzSMiP1SfQ8Xi> ColumnSectionsToOptimize
	{
		[CompilerGenerated]
		get
		{
			return iqNmnjDKPb1;
		}
	}

	public int MaxBeamRebarLayers
	{
		get
		{
			return NqemnN4XsQH;
		}
		set
		{
			NqemnN4XsQH = value;
			OnPropertyChanged("MaxBeamRebarLayers");
		}
	}

	public double MinRebarClearSpacing
	{
		get
		{
			return I8kmncsf2Bv;
		}
		set
		{
			I8kmncsf2Bv = value;
			OnPropertyChanged("MinRebarClearSpacing");
		}
	}

	public string SelectedDetailText
	{
		get
		{
			return kEwmnT9H9eR;
		}
		set
		{
			kEwmnT9H9eR = value;
			OnPropertyChanged("SelectedDetailText");
		}
	}

	public string SelectedSlsTotalCombo
	{
		get
		{
			return xvemn3cnsQe;
		}
		set
		{
			xvemn3cnsQe = value;
			OnPropertyChanged("SelectedSlsTotalCombo");
		}
	}

	public string SelectedSlsLongCombo
	{
		get
		{
			return x7nmnZmDWgD;
		}
		set
		{
			x7nmnZmDWgD = value;
			OnPropertyChanged("SelectedSlsLongCombo");
		}
	}

	public USixsabIRTPyG3GcekOy SelectedBeam
	{
		get
		{
			return BpAmnPkM5HP;
		}
		set
		{
			BpAmnPkM5HP = value;
			OnPropertyChanged("SelectedBeam");
			if (BpAmnPkM5HP != null)
			{
				IhHxzhErieF(BpAmnPkM5HP.Name);
				SelectedDetailText = ((!string.IsNullOrEmpty(BpAmnPkM5HP.ThuyetMinhDetail)) ? BpAmnPkM5HP.ThuyetMinhDetail : "Không có dữ liệu thuyết minh cho dầm này.");
			}
		}
	}

	public y4fpAnbIgrm8jSyEUpGG SelectedColumn
	{
		get
		{
			return fIgmnRVCPON;
		}
		set
		{
			fIgmnRVCPON = value;
			OnPropertyChanged("SelectedColumn");
			if (fIgmnRVCPON != null)
			{
				IhHxzhErieF(fIgmnRVCPON.Name);
				SelectedDetailText = (string.IsNullOrEmpty(fIgmnRVCPON.ThuyetMinhDetail) ? "Không có dữ liệu thuyết minh cho cột này." : fIgmnRVCPON.ThuyetMinhDetail);
			}
		}
	}

	public int SelectedTabIndex
	{
		get
		{
			return vDKmnJNiRgW;
		}
		set
		{
			vDKmnJNiRgW = value;
			OnPropertyChanged("SelectedTabIndex");
		}
	}

	public ObservableCollection<string> Combos
	{
		[CompilerGenerated]
		get
		{
			return uXXmnDVnBLd;
		}
	}

	public string ConnectionStatusText
	{
		get
		{
			return dglmnbJaVCY;
		}
		set
		{
			dglmnbJaVCY = value;
			OnPropertyChanged("ConnectionStatusText");
		}
	}

	public string StatusLog
	{
		get
		{
			return e32mnv5TtnX;
		}
		set
		{
			e32mnv5TtnX = value;
			OnPropertyChanged("StatusLog");
		}
	}

	public string ProgressText
	{
		get
		{
			return p0VmnBOsN0s;
		}
		set
		{
			p0VmnBOsN0s = value;
			OnPropertyChanged("ProgressText");
		}
	}

	public string ProgressPercentText
	{
		get
		{
			return sufmnG2BjGE;
		}
		set
		{
			sufmnG2BjGE = value;
			OnPropertyChanged("ProgressPercentText");
		}
	}

	public double ProgressValue
	{
		get
		{
			return gDJmnh1f2Lo;
		}
		set
		{
			gDJmnh1f2Lo = value;
			OnPropertyChanged("ProgressValue");
		}
	}

	public ICommand ConnectEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return FlmmnwYgYUY;
		}
	}

	public ICommand RefreshCombosCommand
	{
		[CompilerGenerated]
		get
		{
			return mDEmnQh9CJt;
		}
	}

	public ICommand RefreshBeamSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return lhvmn6bhj1U;
		}
	}

	public ICommand RefreshColumnSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return ypEmnrbnSnO;
		}
	}

	public ICommand RunOptimizationCommand
	{
		[CompilerGenerated]
		get
		{
			return mkDmnX4pFmV;
		}
	}

	public ICommand BrowseExportPathCommand
	{
		[CompilerGenerated]
		get
		{
			return Kgdmn03twOv;
		}
	}

	public event EventHandler RequestClose
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = lvXmVIOXT8B;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref lvXmVIOXT8B, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = lvXmVIOXT8B;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref lvXmVIOXT8B, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	static ToiUuHoaEtabsViewModel()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
	}

	public ToiUuHoaEtabsViewModel()
	{
		WindowOwnerHelper.A2KnpjAn2gy();
		FlmmnwYgYUY = new RelayCommand((object object_1) =>
		{
			gAkxzBoaFXy();
		});
		mDEmnQh9CJt = new RelayCommand((object object_1) =>
		{
			JBCxzwk9D53();
		});
		lhvmn6bhj1U = new RelayCommand((object object_1) =>
		{
			IJjxzQUBEsq();
		});
		ypEmnrbnSnO = new RelayCommand((object object_1) =>
		{
			N9uxz6jgPBD();
		});
		mkDmnX4pFmV = new RelayCommand((object object_1) =>
		{
			iHmxzXglV2D();
		}, (object object_1) => vpoxzrr8qQU());
		Kgdmn03twOv = new RelayCommand((object object_1) =>
		{
			BNXxzGFqHNn();
		});
		gAkxzBoaFXy();
	}

	private void Log(string message)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			StatusLog += $"[{DateTime.Now:HH:mm:ss}] {message}\n";
		}));
	}

	private void rR3xzvP0K5L(double double_13, string string_17)
	{
		((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
		{
			ProgressValue = double_13;
			ProgressPercentText = $"{Math.Round(double_13)}%";
			ProgressText = string_17;
		}));
		((DispatcherObject)Application.Current).Dispatcher.Invoke((DispatcherPriority)4, (Delegate)(Action)(() =>
		{
		}));
	}

	private void gAkxzBoaFXy()
	{
		try
		{
			Log("Dang ket noi den ETABS...");
			if ((object)Type.GetTypeFromProgID("CSI.ETABS.API.ETABSObject") != null)
			{
				object activeObject = EtabsConnection.GetActiveObject("CSI.ETABS.API.ETABSObject");
				LdEmVyBdfVu = (cOAPI)activeObject;
				gCHmVSgxtuU = LdEmVyBdfVu.SapModel;
				string modelFilename = gCHmVSgxtuU.GetModelFilename();
				ConnectionStatusText = "Da ket noi. Model: " + Path.GetFileName(modelFilename);
				Log("Da ket noi thanh cong den model ETABS: " + modelFilename);
				if (string.IsNullOrEmpty(ExportPath) && !string.IsNullOrEmpty(modelFilename))
				{
					ExportPath = Path.GetDirectoryName(modelFilename);
				}
				JBCxzwk9D53();
				IJjxzQUBEsq();
				N9uxz6jgPBD();
			}
			else
			{
				ConnectionStatusText = "Loi: Khong tim thay COM class CSI.ETABS.API.ETABSObject.";
				Log("Loi: Khong tim thay COM class CSI.ETABS.API.ETABSObject.");
			}
		}
		catch (Exception ex)
		{
			ConnectionStatusText = "Chua ket noi. Hay mo ETABS.";
			Log("Loi ket noi: " + ex.Message);
		}
	}

	private void BNXxzGFqHNn()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Title = "Chon thu muc luu bao cao (Bam vao file bat ky trong thu muc do de lay thu muc cha)",
			Filter = "Excel Files (*.xlsx)|*.xlsx",
			FileName = "LuuBaoCaoTaiDay.xlsx",
			InitialDirectory = ((!string.IsNullOrEmpty(ExportPath)) ? ExportPath : "")
		};
		if (saveFileDialog.ShowDialog() == true)
		{
			ExportPath = Path.GetDirectoryName(saveFileDialog.FileName);
		}
	}

	private void IhHxzhErieF(string string_17)
	{
		if (gCHmVSgxtuU == null || string.IsNullOrEmpty(string_17))
		{
			return;
		}
		try
		{
			gCHmVSgxtuU.SelectObj.ClearSelection();
			if (gCHmVSgxtuU.FrameObj.SetSelected(string_17, Selected: true) != 0)
			{
				Log("Khong the select cau kien " + string_17 + " trong ETABS.");
				return;
			}
			Log("Da select cau kien " + string_17 + " trong ETABS.");
			gCHmVSgxtuU.View.RefreshView(0, Zoom: false);
		}
		catch (Exception ex)
		{
			Log("Loi khi select cau kien: " + ex.Message);
		}
	}

	private void JBCxzwk9D53()
	{
		if (gCHmVSgxtuU == null)
		{
			Log("Chua ket noi ETABS. Vui long ket noi truoc.");
			return;
		}
		try
		{
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				Combos.Clear();
			}));
			int NumberNames = 0;
			string[] lkObyxX6fFx = null;
			if (gCHmVSgxtuU.RespCombo.GetNameList(ref NumberNames, ref lkObyxX6fFx) == 0 && lkObyxX6fFx != null)
			{
				((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
				{
					string[] array = lkObyxX6fFx;
					foreach (string item in array)
					{
						Combos.Add(item);
					}
				}));
				Log($"Da tai {lkObyxX6fFx.Length} to hop tu ETABS.");
				((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
				{
					if (string.IsNullOrEmpty(SelectedSlsTotalCombo))
					{
						SelectedSlsTotalCombo = Combos.FirstOrDefault((string c) => c.ToUpper().Contains("SLS") || c.ToUpper().Contains("TC") || c.ToUpper().Contains("TIEUCHUAN") || c.ToUpper().Contains("VONG"));
						if (string.IsNullOrEmpty(SelectedSlsTotalCombo) && Combos.Count > 0)
						{
							SelectedSlsTotalCombo = Combos[0];
						}
					}
					if (string.IsNullOrEmpty(SelectedSlsLongCombo))
					{
						SelectedSlsLongCombo = Combos.FirstOrDefault((string c) => c.ToUpper().Contains("DH") || c.ToUpper().Contains("DAIHAN") || c.ToUpper().Contains("LONG"));
						if (string.IsNullOrEmpty(SelectedSlsLongCombo) && Combos.Count > 0)
						{
							SelectedSlsLongCombo = Combos[0];
						}
					}
				}));
			}
			else
			{
				Log("Khong doc duoc danh sach to hop tu ETABS.");
			}
		}
		catch (Exception ex)
		{
			Log("Loi khi tai combo: " + ex.Message);
		}
	}

	private void IJjxzQUBEsq()
	{
		if (gCHmVSgxtuU == null)
		{
			Log("Chua ket noi ETABS. Khong the tai danh sach tiet dien.");
			return;
		}
		try
		{
			Log("Dang tai danh sach tiet dien dam tu ETABS...");
			BeamSectionsToOptimize.Clear();
			int NumberNames = 0;
			string[] MyName = null;
			gCHmVSgxtuU.FrameObj.GetNameList(ref NumberNames, ref MyName);
			if (MyName == null)
			{
				return;
			}
			HashSet<string> hashSet = new HashSet<string>();
			string[] array = MyName;
			foreach (string name in array)
			{
				string PropName = "";
				string SAuto = "";
				gCHmVSgxtuU.FrameObj.GetSection(name, ref PropName, ref SAuto);
				if (!string.IsNullOrEmpty(PropName))
				{
					string Point = "";
					string Point2 = "";
					gCHmVSgxtuU.FrameObj.GetPoints(name, ref Point, ref Point2);
					double X = 0.0;
					double Y = 0.0;
					double Z = 0.0;
					double X2 = 0.0;
					double Y2 = 0.0;
					double Z2 = 0.0;
					gCHmVSgxtuU.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
					gCHmVSgxtuU.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
					if (Math.Abs(Z - Z2) < 0.1)
					{
						hashSet.Add(PropName);
					}
				}
			}
			List<string> list = hashSet.OrderBy((string s) => s).ToList();
			foreach (string item in list)
			{
				BeamSectionsToOptimize.Add(new TKZncJbIzSMiP1SfQ8Xi
				{
					Name = item,
					IsSelected = true
				});
			}
			Log($"Da tai {list.Count} tiet dien dam tu ETABS.");
		}
		catch (Exception ex)
		{
			Log("Loi khi tai danh sach tiet dien dam: " + ex.Message);
		}
	}

	private void N9uxz6jgPBD()
	{
		if (gCHmVSgxtuU != null)
		{
			try
			{
				Log("Dang tai danh sach tiet dien cot tu ETABS...");
				ColumnSectionsToOptimize.Clear();
				int NumberNames = 0;
				string[] MyName = null;
				gCHmVSgxtuU.FrameObj.GetNameList(ref NumberNames, ref MyName);
				if (MyName != null)
				{
					HashSet<string> hashSet = new HashSet<string>();
					string[] array = MyName;
					foreach (string name in array)
					{
						string PropName = "";
						string SAuto = "";
						gCHmVSgxtuU.FrameObj.GetSection(name, ref PropName, ref SAuto);
						if (!string.IsNullOrEmpty(PropName))
						{
							string Point = "";
							string Point2 = "";
							gCHmVSgxtuU.FrameObj.GetPoints(name, ref Point, ref Point2);
							double X = 0.0;
							double Y = 0.0;
							double Z = 0.0;
							double X2 = 0.0;
							double Y2 = 0.0;
							double Z2 = 0.0;
							gCHmVSgxtuU.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
							gCHmVSgxtuU.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
							if (Math.Abs(Z - Z2) >= 0.1)
							{
								hashSet.Add(PropName);
							}
						}
					}
					List<string> list = hashSet.OrderBy((string s) => s).ToList();
					foreach (string item in list)
					{
						ColumnSectionsToOptimize.Add(new TKZncJbIzSMiP1SfQ8Xi
						{
							Name = item,
							IsSelected = true
						});
					}
					Log($"Da tai {list.Count} tiet dien cot tu ETABS.");
				}
				return;
			}
			catch (Exception ex)
			{
				Log("Loi khi tai danh sach tiet dien cot: " + ex.Message);
				return;
			}
		}
		Log("Chua ket noi ETABS. Khong the tai danh sach tiet dien cot.");
	}

	private bool vpoxzrr8qQU()
	{
		if (IsBusy || gCHmVSgxtuU == null)
		{
			return false;
		}
		if (IsOptimizeBeams)
		{
			return true;
		}
		return IsOptimizeColumns;
	}

	private void iHmxzXglV2D()
	{
		_003C_003Ec__DisplayClass231_0 CS_0024_003C_003E8__locals164 = new _003C_003Ec__DisplayClass231_0();
		CS_0024_003C_003E8__locals164.JGqbyRTUGWw = this;
		CS_0024_003C_003E8__locals164.LkBbyDqOLyg = new List<string>();
		CS_0024_003C_003E8__locals164.F4cbyb82rkB = new List<string>();
		foreach (Window window in Application.Current.Windows)
		{
			if (!(window is ToiUuHoaEtabsWindow toiUuHoaEtabsWindow2))
			{
				continue;
			}
			if (toiUuHoaEtabsWindow2.FindName("BeamComboListBox") is ListBox listBox)
			{
				foreach (object selectedItem in listBox.SelectedItems)
				{
					CS_0024_003C_003E8__locals164.LkBbyDqOLyg.Add(selectedItem.ToString());
				}
			}
			if (!(toiUuHoaEtabsWindow2.FindName("ColumnComboListBox") is ListBox listBox2))
			{
				continue;
			}
			foreach (object selectedItem2 in listBox2.SelectedItems)
			{
				CS_0024_003C_003E8__locals164.F4cbyb82rkB.Add(selectedItem2.ToString());
			}
		}
		if (CS_0024_003C_003E8__locals164.LkBbyDqOLyg.Count == 0)
		{
			CS_0024_003C_003E8__locals164.LkBbyDqOLyg = CS_0024_003C_003E8__locals164.uHbbyjFvIGB();
			if (IsOptimizeBeams && CS_0024_003C_003E8__locals164.LkBbyDqOLyg.Count > 0)
			{
				Log("Chua chon to hop DAM - tu dong dung: " + string.Join(", ", CS_0024_003C_003E8__locals164.LkBbyDqOLyg));
			}
		}
		if (CS_0024_003C_003E8__locals164.F4cbyb82rkB.Count == 0)
		{
			CS_0024_003C_003E8__locals164.F4cbyb82rkB = CS_0024_003C_003E8__locals164.uHbbyjFvIGB();
			if (IsOptimizeColumns && CS_0024_003C_003E8__locals164.F4cbyb82rkB.Count > 0)
			{
				Log("Chua chon to hop COT - tu dong dung: " + string.Join(", ", CS_0024_003C_003E8__locals164.F4cbyb82rkB));
			}
		}
		if ((!IsOptimizeBeams || CS_0024_003C_003E8__locals164.LkBbyDqOLyg.Count != 0) && (!IsOptimizeColumns || CS_0024_003C_003E8__locals164.F4cbyb82rkB.Count != 0))
		{
			CS_0024_003C_003E8__locals164.ORcbyJ1qjXo = CS_0024_003C_003E8__locals164.LkBbyDqOLyg.Union(CS_0024_003C_003E8__locals164.F4cbyb82rkB).ToList();
			IsBusy = true;
			CommandManager.InvalidateRequerySuggested();
			Log("Bat dau toi uu hoa. To hop DAM: " + string.Join(", ", CS_0024_003C_003E8__locals164.LkBbyDqOLyg) + " | To hop COT: " + string.Join(", ", CS_0024_003C_003E8__locals164.F4cbyb82rkB));
			Task.Run(() =>
			{
				try
				{
					List<double> list = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.UQ4xz7NfIE6(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.BeamBListText, 200.0);
					List<double> list2 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.UQ4xz7NfIE6(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.BeamHListText, 300.0);
					List<double> list3 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.UQ4xz7NfIE6(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.BeamSecBListText, 200.0);
					List<double> list4 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.UQ4xz7NfIE6(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.BeamSecHListText, 250.0);
					List<double> list5 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.UQ4xz7NfIE6(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.ColumnBListText, 220.0);
					List<double> list6 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.UQ4xz7NfIE6(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.ColumnHListText, 220.0);
					List<double> list7 = list.Where((double x) => x >= CS_0024_003C_003E8__locals164.JGqbyRTUGWw.MinBeamWidth).ToList();
					if (list7.Count > 0)
					{
						list = list7;
					}
					List<double> list8 = list3.Where((double x) => x >= CS_0024_003C_003E8__locals164.JGqbyRTUGWw.MinBeamWidth).ToList();
					if (list8.Count > 0)
					{
						list3 = list8;
					}
					List<double> list9 = list5.Where((double x) => x >= CS_0024_003C_003E8__locals164.JGqbyRTUGWw.MinColumnWidth).ToList();
					if (list9.Count > 0)
					{
						list5 = list9;
					}
					List<double> list10 = list6.Where((double x) => x >= CS_0024_003C_003E8__locals164.JGqbyRTUGWw.MinColumnWidth).ToList();
					if (list10.Count > 0)
					{
						list6 = list10;
					}
					CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"Ung vien DAM CHINH: b = {string.Join("/", list)}; h = {string.Join("/", list2)} (b >= {CS_0024_003C_003E8__locals164.JGqbyRTUGWw.MinBeamWidth:F0}mm)");
					CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"Ung vien DAM PHU  : b = {string.Join("/", list3)}; h = {string.Join("/", list4)} (b >= {CS_0024_003C_003E8__locals164.JGqbyRTUGWw.MinBeamWidth:F0}mm)");
					CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"Ung vien COT: b = {string.Join("/", list5)}; h = {string.Join("/", list6)} (canh >= {CS_0024_003C_003E8__locals164.JGqbyRTUGWw.MinColumnWidth:F0}mm)");
					ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedConcrete);
					RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedLongitudinalRebar);
					RebarProperties b05F6bjIu0jYBC0XB7u4 = MaterialPropertyTables.yBfjIkkTI0I(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedStirrupRebar);
					double rb = concrete.Rb;
					double rbn = concrete.Rbn;
					double rbtSer = concrete.RbtSer;
					double eb = concrete.Eb;
					double es = b05F6bjIu0jYBC0XB7u3.Es;
					double rs = b05F6bjIu0jYBC0XB7u3.Rs;
					double rsc = b05F6bjIu0jYBC0XB7u3.Rsc;
					double phiCreep = concrete.PhiCreep;
					if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsTotalCombo) || string.IsNullOrEmpty(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsLongCombo))
					{
						CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log("CANH BAO: Chua chon du combo SLS (nut/vong). Se dung gan dung Mser = M_ULS/1.15 va Mdh = 0.75*Mser - nen chon combo tieu chuan de ket qua chinh xac.");
					}
					CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.SetPresentUnits(eUnits.kN_m_C);
					List<(string, double)> list11 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.yBkxz0ONbs0();
					CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"Da doc {list11.Count} tang tu ETABS.");
					Dictionary<string, string> dictionary = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.dfwxzfHkaY8();
					CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"Da ghi nhan tiet dien ban dau cua {dictionary.Count} phan tu.");
					string text = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.o0BxzIg93FY();
					HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					try
					{
						int NumberNames = 0;
						string[] MyName = null;
						if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.PropFrame.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
						{
							string[] array = MyName;
							foreach (string item in array)
							{
								hashSet.Add(item);
							}
						}
					}
					catch (Exception ex)
					{
						CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log("Loi khi cache danh sach tiet dien: " + ex.Message);
					}
					List<RbS2Uvbf8CcCcvVFuSYM> list12 = new List<RbS2Uvbf8CcCcvVFuSYM>();
					Dictionary<string, HivDcjbfGdkeNJe5FAfu> dictionary2 = new Dictionary<string, HivDcjbfGdkeNJe5FAfu>();
					if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.IsOptimizeBeams)
					{
						list12 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Y9rxzStfVyn(list11);
						CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"Phan tich va gom thanh cong {list12.Count} tuyen dam lien tuc.");
						foreach (RbS2Uvbf8CcCcvVFuSYM item5 in list12)
						{
							foreach (HivDcjbfGdkeNJe5FAfu item6 in item5.Items)
							{
								dictionary2[item6.Name] = item6;
							}
						}
					}
					List<qd0QA6bfg6a6rdYYZt28> list13 = new List<qd0QA6bfg6a6rdYYZt28>();
					List<List<qd0QA6bfg6a6rdYYZt28>> list14 = new List<List<qd0QA6bfg6a6rdYYZt28>>();
					if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.IsOptimizeColumns)
					{
						list13 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.xC5xzWvYaHh(list11);
						CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"Phat hien {list13.Count} thanh cot dung trong model.");
						list14 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SIimVmfcKLc(list13);
						CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"Gom cot thanh {list14.Count} tuyen cot theo phuong dung (stack) de rang buoc: cot tren <= cot duoi, doi tiet dien moi {Math.Max(1, CS_0024_003C_003E8__locals164.JGqbyRTUGWw.ColumnChangeEveryNStories)} tang.");
					}
					bool flag = false;
					bool flag2 = false;
					bool flag3 = false;
					Dictionary<string, double> dictionary_ = new Dictionary<string, double>();
					HashSet<string> hashSet2 = new HashSet<string>();
					int num2 = 1;
					while (true)
					{
						if (num2 <= 5)
						{
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"\n=== VONG LAP TOI UU HOA THU {num2}/5 ===");
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.rR3xzvP0K5L(10 + num2 * 10, $"Chay vong lap toi uu {num2}...");
							if (!CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.GetModelIsLocked())
							{
								CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log("Model dang mo khoa. Dang chay phan tich noi luc (RunAnalysis)...");
								if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.Analyze.RunAnalysis() != 0)
								{
									break;
								}
								CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log("Chay phan tich noi luc hoan tat.");
							}
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.SetPresentUnits(eUnits.kN_m_C);
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.DeselectAllCasesAndCombosForOutput();
							foreach (string item7 in CS_0024_003C_003E8__locals164.ORcbyJ1qjXo)
							{
								CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.SetComboSelectedForOutput(item7);
							}
							if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsTotalCombo))
							{
								CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.SetComboSelectedForOutput(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsTotalCombo);
							}
							if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsLongCombo))
							{
								CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.SetComboSelectedForOutput(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsLongCombo);
							}
							flag = false;
							flag2 = false;
							Dictionary<string, (double, double, bool)> dictionary3 = new Dictionary<string, (double, double, bool)>();
							if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.IsOptimizeBeams && list12.Count > 0)
							{
								CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log("Dang tinh toan toi uu theo tuyen dam (dam chinh truoc, dam phu sau)...");
								Dictionary<string, double> dictionary4 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.qrimVcCLJcm();
								Dictionary<string, (double, double)> dictionary5 = new Dictionary<string, (double, double)>();
								foreach (RbS2Uvbf8CcCcvVFuSYM item8 in list12)
								{
									foreach (HivDcjbfGdkeNJe5FAfu item9 in item8.Items)
									{
										Of4xz1cw5C4(item9.SectionName, out var double_, out var double_2);
										dictionary5[item9.Name] = (double_, double_2);
									}
								}
								foreach (RbS2Uvbf8CcCcvVFuSYM item10 in list12.OrderByDescending((RbS2Uvbf8CcCcvVFuSYM x) => x.IsMain))
								{
									List<double> list15 = (item10.IsMain ? list : list3);
									List<double> list16 = (item10.IsMain ? list2 : list4);
									List<double> list17 = new List<double>();
									List<double> list18 = new List<double>();
									List<double> list19 = new List<double>();
									List<double> list20 = new List<double>();
									List<bool> list21 = new List<bool>();
									foreach (HivDcjbfGdkeNJe5FAfu item11 in item10.Items)
									{
										Of4xz1cw5C4(item11.SectionName, out var double_3, out var double_4);
										BeamForces beamForces = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SnWxz8IyhgA(item11.Name, CS_0024_003C_003E8__locals164.LkBbyDqOLyg);
										if (beamForces.Left.Count == 0 || beamForces.Span.Count == 0 || beamForces.Right.Count == 0)
										{
											list17.Add(double_3);
											list18.Add(double_4);
											list19.Add(0.0);
											list20.Add(item11.Length);
											list21.Add(item: false);
										}
										else
										{
											double num3 = beamForces.Left.Max(((double M, double Q) f) => Math.Abs(f.M));
											double num4 = beamForces.Span.Max(((double M, double Q) f) => Math.Abs(f.M));
											double num5 = beamForces.Right.Max(((double M, double Q) f) => Math.Abs(f.M));
											double double_5 = Math.Max(beamForces.Left.Max(((double M, double Q) f) => Math.Abs(f.Q)), beamForces.Right.Max(((double M, double Q) f) => Math.Abs(f.Q)));
											double num6 = num3 / 1.15;
											double double_6 = num6 * 0.75;
											double num7 = num4 / 1.15;
											double double_7 = num7 * 0.75;
											double num8 = num5 / 1.15;
											double double_8 = num8 * 0.75;
											if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsTotalCombo))
											{
												(num6, num7, num8) = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.PXBxz5qVNLU(item11.Name, CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsTotalCombo);
											}
											if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsLongCombo))
											{
												(double_6, double_7, double_8) = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.PXBxz5qVNLU(item11.Name, CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsLongCombo);
											}
											(double, double, bool) tuple3 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.OZmxzqBdebH(num3, num4, num5, double_5, num6, double_6, num7, double_7, num8, double_8, item11.Length, list15, list16, rb, rbn, rbtSer, eb, es, rs, phiCreep, b05F6bjIu0jYBC0XB7u4.Rsw, concrete.Rbt);
											var (num9, num10, _) = tuple3;
											double double_9;
											double double_10;
											bool bool_;
											if (tuple3.Item3)
											{
												double_9 = num9;
												double_10 = num10;
												bool_ = false;
											}
											else
											{
												bool flag4 = false;
												double_9 = double_3;
												double_10 = double_4;
												if (!list15.Contains(double_3))
												{
													List<double> list_ = new List<double> { double_3 };
													(double, double, bool) tuple5 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.OZmxzqBdebH(num3, num4, num5, double_5, num6, double_6, num7, double_7, num8, double_8, item11.Length, list_, list16, rb, rbn, rbtSer, eb, es, rs, phiCreep, b05F6bjIu0jYBC0XB7u4.Rsw, concrete.Rbt);
													var (num11, num12, _) = tuple5;
													if (tuple5.Item3)
													{
														double_9 = num11;
														double_10 = num12;
														flag4 = true;
														CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"  ! Dam {item11.Name} ({item11.Label}): KHONG dat voi b trong danh sach ({string.Join("/", list15)}mm) -> giu b = {double_3:F0}mm (ngoai danh sach) va chon h = {num12:F0}mm. Muon ve b nho hon can noi danh sach h hoac tang duong kinh thep.");
													}
												}
												if (flag4)
												{
													bool_ = false;
												}
												else
												{
													CS_0024_003C_003E8__locals164.JGqbyRTUGWw.AjmxzFpnU2w(double_3, double_4, bool_3: true, CS_0024_003C_003E8__locals164.JGqbyRTUGWw.CoverBeams, list15, list16, out double_9, out double_10);
													bool_ = true;
													CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"  ! Dam {item11.Name} ({item11.Label}): khong ung vien nao dat (ke ca giu b hien tai) -> tang {double_3:F0}x{double_4:F0} len {double_9:F0}x{double_10:F0}. Can noi danh sach kich thuoc.");
												}
											}
											CS_0024_003C_003E8__locals164.JGqbyRTUGWw.qwtxzaUOKCT(item10, item11, double_9, double_10, bool_, dictionary_, dictionary5, list17, list18, list19, list20, list21);
										}
									}
									if (list18.Count != 0)
									{
										double num13 = list17.Max();
										List<double> list22 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.XgnxzKmYDcD(list18, list19, list20, list16, CS_0024_003C_003E8__locals164.JGqbyRTUGWw.MaxBeamHStep);
										for (int num14 = 0; num14 < item10.Items.Count; num14++)
										{
											HivDcjbfGdkeNJe5FAfu hivDcjbfGdkeNJe5FAfu = item10.Items[num14];
											double num15 = double.MaxValue;
											if (!string.IsNullOrEmpty(hivDcjbfGdkeNJe5FAfu.Pt1) && dictionary4.TryGetValue(hivDcjbfGdkeNJe5FAfu.Pt1, out var value))
											{
												num15 = Math.Min(num15, value);
											}
											if (!string.IsNullOrEmpty(hivDcjbfGdkeNJe5FAfu.Pt2) && dictionary4.TryGetValue(hivDcjbfGdkeNJe5FAfu.Pt2, out var value2))
											{
												num15 = Math.Min(num15, value2);
											}
											if (!(num15 >= double.MaxValue) && num13 > num15 + 1E-06)
											{
												CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"  ! Dam {hivDcjbfGdkeNJe5FAfu.Name} ({hivDcjbfGdkeNJe5FAfu.Label}): b = {num13:F0}mm > be rong cot do ({num15:F0}mm). Kiem tra cau tao nut dam-cot.");
											}
											dictionary3[hivDcjbfGdkeNJe5FAfu.Name] = (num13, list22[num14], list21[num14]);
											dictionary5[hivDcjbfGdkeNJe5FAfu.Name] = (num13, list22[num14]);
										}
									}
								}
							}
							Dictionary<string, (double, double, double, string, double, double, double)> dictionary6 = new Dictionary<string, (double, double, double, string, double, double, double)>();
							if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.IsOptimizeColumns && list13.Count > 0)
							{
								CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log("Dang tinh toan toi uu tiet dien cot theo ham chi phi (be tong + thep + van khuon)...");
								foreach (qd0QA6bfg6a6rdYYZt28 item12 in list13)
								{
									Of4xz1cw5C4(item12.SectionName, out var double_11, out var double_12);
									List<c3gPYrbIsRgp9ooBcGL5> list23 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.kvOxzu96lrX(item12.Name, CS_0024_003C_003E8__locals164.F4cbyb82rkB, item12.SwapLocalAxes);
									if (list23.Count != 0)
									{
										(double, double, double, string, double, bool) tuple7 = CS_0024_003C_003E8__locals164.JGqbyRTUGWw.UbhxzgBK4Qn(list23, item12.Length, list5, list6, rb, es, rs, rsc, eb);
										double double_13 = double_11;
										double double_14 = double_12;
										double item2 = 0.0;
										string item3 = "OverLimit";
										double item4 = 0.0;
										if (tuple7.Item6)
										{
											(double_13, double_14, item2, item3, item4, _) = tuple7;
											if (hashSet2.Contains(item12.Name))
											{
												double_13 = Math.Max(double_13, double_11);
												double_14 = Math.Max(double_14, double_12);
											}
										}
										else
										{
											CS_0024_003C_003E8__locals164.JGqbyRTUGWw.j7NmVxZY9nu(double_11, double_12, "increase", list5, list6, out double_13, out double_14);
											if (double_13 != double_11 || double_14 != double_12)
											{
												hashSet2.Add(item12.Name);
											}
											CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"  ! Cot {item12.Name} ({item12.Label}, L={item12.Length:F0}mm): KHONG ung vien nao dat FS >= {CS_0024_003C_003E8__locals164.JGqbyRTUGWw.TargetFsColumns:F2} -> tang C{(int)double_11}x{(int)double_12} -> C{(int)double_13}x{(int)double_14}.");
										}
										if (double_13 != double_11 || double_14 != double_12)
										{
											dictionary6[item12.Name] = (double_13, double_14, item2, item3, item4, double_11, double_12);
										}
									}
								}
							}
							if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.IsOptimizeColumns && list14.Count > 0)
							{
								int num16 = Enumerable.Count(dictionary6, (KeyValuePair<string, (double b, double h, double fs, string rebarName, double mu, double oldB, double oldH)> kv) => !(kv.Value.b >= kv.Value.oldB) || kv.Value.h < kv.Value.oldH);
								int value3 = dictionary6.Count - num16;
								CS_0024_003C_003E8__locals164.JGqbyRTUGWw.qk2mVNgWJ4Y(list14, dictionary6, list5, list6);
								int num17 = Enumerable.Count(dictionary6, (KeyValuePair<string, (double b, double h, double fs, string rebarName, double mu, double oldB, double oldH)> kv) => !(kv.Value.b >= kv.Value.oldB) || kv.Value.h < kv.Value.oldH);
								int value4 = dictionary6.Count - num17;
								CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"De xuat cot: truoc rang buoc stack {num16} GIAM / {value3} TANG -> sau rang buoc {num17} GIAM / {value4} TANG (cot tren <= cot duoi, doi tiet dien moi {Math.Max(1, CS_0024_003C_003E8__locals164.JGqbyRTUGWw.ColumnChangeEveryNStories)} tang, giam <= 100mm/lan doi).");
							}
							bool flag5 = false;
							if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.IsOptimizeBeams)
							{
								foreach (KeyValuePair<string, (double, double, bool)> item13 in dictionary3)
								{
									if (dictionary2.TryGetValue(item13.Key, out var value5))
									{
										Of4xz1cw5C4(value5.SectionName, out var double_15, out var double_16);
										if (item13.Value.Item1 != double_15 || item13.Value.Item2 != double_16)
										{
											flag5 = true;
											flag = true;
											break;
										}
									}
								}
							}
							if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.IsOptimizeColumns && dictionary6.Count > 0)
							{
								flag5 = true;
								flag2 = true;
							}
							if (flag5)
							{
								if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.GetModelIsLocked())
								{
									CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.SetModelIsLocked(Lockit: false);
								}
								if (flag)
								{
									int num18 = 0;
									foreach (KeyValuePair<string, (double, double, bool)> item14 in dictionary3)
									{
										if (dictionary2.TryGetValue(item14.Key, out var value6))
										{
											(double, double, bool) value7 = item14.Value;
											Of4xz1cw5C4(value6.SectionName, out var double_17, out var double_18);
											if (value7.Item1 != double_17 || value7.Item2 != double_18)
											{
												string text2 = $"D{(int)value7.Item1}x{(int)value7.Item2}";
												if (!hashSet.Contains(text2))
												{
													CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.PropFrame.SetRectangle(text2, text, value7.Item2 / 1000.0, value7.Item1 / 1000.0);
													hashSet.Add(text2);
												}
												CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.FrameObj.SetSection(value6.Name, text2);
												value6.SectionName = text2;
												num18++;
												string value8 = ((!value6.IsMain) ? "phu" : "chinh");
												CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"  -> Dam {value8} {value6.Name} ({value6.Label}): D{(int)double_17}x{(int)double_18} -> {text2}");
											}
										}
									}
									CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"Da cap nhat tiet dien cho {num18} thanh dam.");
								}
								if (flag2)
								{
									int num19 = 0;
									foreach (KeyValuePair<string, (double, double, double, string, double, double, double)> item15 in dictionary6)
									{
										string qtsby6Jo3eO = item15.Key;
										(double, double, double, string, double, double, double) value9 = item15.Value;
										string text3 = $"C{(int)value9.Item1}x{(int)value9.Item2}";
										if (!hashSet.Contains(text3))
										{
											CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.PropFrame.SetRectangle(text3, text, value9.Item2 / 1000.0, value9.Item1 / 1000.0);
											hashSet.Add(text3);
										}
										CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.FrameObj.SetSection(qtsby6Jo3eO, text3);
										qd0QA6bfg6a6rdYYZt28 qd0QA6bfg6a6rdYYZt29 = list13.FirstOrDefault((qd0QA6bfg6a6rdYYZt28 c) => c.Name == qtsby6Jo3eO);
										if (qd0QA6bfg6a6rdYYZt29 != null)
										{
											qd0QA6bfg6a6rdYYZt29.SectionName = text3;
										}
										num19++;
										CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"  -> Cot {qtsby6Jo3eO}: C{(int)value9.Item6}x{(int)value9.Item7} -> {text3} (FS={value9.Item3:F2}, Thep={value9.Item4}, mu={value9.Item5 * 100.0:F2}%)");
									}
									CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"Da cap nhat tiet dien cho {num19} thanh cot.");
								}
								CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.View.RefreshView(0, Zoom: false);
								Thread.Sleep(500);
							}
							if (flag5)
							{
								num2++;
								continue;
							}
							flag3 = true;
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log($"\nSUCCESS: Mo hinh da hoi tu va dat trang thai toi uu tiet dien sau {num2} vong lap!");
						}
						if (!flag3)
						{
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log("\nCANH BAO: Het 5 vong lap nhung mo hinh CHUA HOI TU hoan toan. Ket qua bao cao la trang thai cuoi cung - can ra soat cac cau kien con thay doi tiet dien o vong lap cuoi.");
						}
						CS_0024_003C_003E8__locals164.JGqbyRTUGWw.rR3xzvP0K5L(70.0, "Chuan hoa chung loai tiet dien...");
						if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.IsOptimizeBeams && list12.Count > 0 && CS_0024_003C_003E8__locals164.JGqbyRTUGWw.MaxBeamSectionTypes > 0)
						{
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.bLbmV3C3g6N(list12, CS_0024_003C_003E8__locals164.JGqbyRTUGWw.MaxBeamSectionTypes, hashSet, text);
						}
						if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.IsOptimizeColumns && list13.Count > 0 && CS_0024_003C_003E8__locals164.JGqbyRTUGWw.MaxColumnSectionTypes > 0)
						{
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.CKQmVZKuVP2(list13, list14, CS_0024_003C_003E8__locals164.JGqbyRTUGWw.MaxColumnSectionTypes, hashSet, text);
						}
						CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log("\nDang thu thap du lieu cuoi de xuat bao cao Excel...");
						CS_0024_003C_003E8__locals164.JGqbyRTUGWw.rR3xzvP0K5L(80.0, "Sinh bao cao Excel...");
						if (!CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.GetModelIsLocked())
						{
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.Analyze.RunAnalysis();
						}
						CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.SetPresentUnits(eUnits.kN_m_C);
						CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.DeselectAllCasesAndCombosForOutput();
						foreach (string item16 in CS_0024_003C_003E8__locals164.ORcbyJ1qjXo)
						{
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.SetComboSelectedForOutput(item16);
						}
						if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsTotalCombo))
						{
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.SetComboSelectedForOutput(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsTotalCombo);
						}
						if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsLongCombo))
						{
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.gCHmVSgxtuU.Results.Setup.SetComboSelectedForOutput(CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedSlsLongCombo);
						}
						if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.IsOptimizeBeams && list12.Count > 0)
						{
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.C4smVb2u7jE(list12, CS_0024_003C_003E8__locals164.LkBbyDqOLyg, dictionary, rb, rbn, rbtSer, eb, es, rs, phiCreep);
						}
						if (CS_0024_003C_003E8__locals164.JGqbyRTUGWw.IsOptimizeColumns && list13.Count > 0)
						{
							CS_0024_003C_003E8__locals164.JGqbyRTUGWw.W2FmVvuD6aQ(list13, CS_0024_003C_003E8__locals164.F4cbyb82rkB, dictionary, rb, es, rs, rsc, eb);
						}
						CS_0024_003C_003E8__locals164.JGqbyRTUGWw.SelectedTabIndex = 1;
						((DispatcherObject)Application.Current).Dispatcher.Invoke<MessageBoxResult>((Func<MessageBoxResult>)(() => MessageBox.Show("Hoan tat qua trinh toi uu hoa va xuat thuyet minh Excel!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk)));
						return;
					}
					CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log("Loi khi chay RunAnalysis.");
				}
				catch (Exception ex2)
				{
					Exception ex3 = ex2;
					Exception ex4 = ex3;
					CS_0024_003C_003E8__locals164.JGqbyRTUGWw.Log("Loi nghiem trong: " + ex4.Message);
					((DispatcherObject)Application.Current).Dispatcher.Invoke<MessageBoxResult>((Func<MessageBoxResult>)(() => MessageBox.Show("Loi trong qua trinh chay: " + ex4.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand)));
				}
				finally
				{
					((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
					{
						CS_0024_003C_003E8__locals164.JGqbyRTUGWw.IsBusy = false;
						CommandManager.InvalidateRequerySuggested();
					}));
				}
			});
		}
		else
		{
			MessageBox.Show("Vui long chon it nhat 1 to hop cho moi loai cau kien can toi uu!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			Log("Loi: Chua chon to hop tinh toan cho dam/cot.");
		}
	}

	private List<(string, double)> yBkxz0ONbs0()
	{
		List<(string, double)> list = new List<(string, double)>();
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (gCHmVSgxtuU.Story.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
			{
				string[] array = MyName;
				foreach (string text in array)
				{
					double Elevation = 0.0;
					gCHmVSgxtuU.Story.GetElevation(text, ref Elevation);
					list.Add((text, Elevation));
				}
			}
		}
		catch (Exception ex)
		{
			Log("Loi doc he tang: " + ex.Message);
		}
		return list.OrderBy(((string name, double z) x) => x.z).ToList();
	}

	private string gu0xz29c8K1(double double_13, List<(string, double)> list_2)
	{
		if (list_2.Count != 0)
		{
			double num = 0.001;
			if (double_13 > list_2[0].Item2 + num)
			{
				if (double_13 <= list_2[list_2.Count - 1].Item2 + num)
				{
					for (int i = 1; i < list_2.Count; i++)
					{
						double item = list_2[i - 1].Item2;
						double item2 = list_2[i].Item2;
						if (!(double_13 <= item + num) && double_13 <= item2 + num)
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

	private Dictionary<string, string> dfwxzfHkaY8()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (gCHmVSgxtuU.FrameObj.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
			{
				string[] array = MyName;
				foreach (string text in array)
				{
					string PropName = "";
					string SAuto = "";
					gCHmVSgxtuU.FrameObj.GetSection(text, ref PropName, ref SAuto);
					if (!string.IsNullOrEmpty(PropName))
					{
						dictionary[text] = PropName;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("Loi doc tiet dien ban dau: " + ex.Message);
		}
		return dictionary;
	}

	private string o0BxzIg93FY()
	{
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (gCHmVSgxtuU.PropMaterial.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
			{
				string[] array = new string[6] { "B20", "B25", "B30", "@BS-BeTongM250", "CONC", "4000Psi" };
				int num = 0;
				string text;
				while (true)
				{
					if (num < array.Length)
					{
						text = array[num];
						if (Enumerable.Contains(MyName, text))
						{
							break;
						}
						num++;
						continue;
					}
					return MyName[0];
				}
				return text;
			}
		}
		catch
		{
		}
		return "B20";
	}

	private HashSet<string> AJhxzyD1kJl()
	{
		HashSet<string> hashSet = new HashSet<string>();
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			gCHmVSgxtuU.FrameObj.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] array = MyName;
				foreach (string name in array)
				{
					string Point = "";
					string Point2 = "";
					gCHmVSgxtuU.FrameObj.GetPoints(name, ref Point, ref Point2);
					double X = 0.0;
					double Y = 0.0;
					double Z = 0.0;
					double X2 = 0.0;
					double Y2 = 0.0;
					double Z2 = 0.0;
					gCHmVSgxtuU.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
					gCHmVSgxtuU.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
					if (!(Math.Abs(Z - Z2) < 0.1))
					{
						hashSet.Add(Point);
						hashSet.Add(Point2);
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("Loi doc node cot: " + ex.Message);
		}
		return hashSet;
	}

	private List<RbS2Uvbf8CcCcvVFuSYM> Y9rxzStfVyn(List<(string, double)> list_2)
	{
		List<HivDcjbfGdkeNJe5FAfu> list = new List<HivDcjbfGdkeNJe5FAfu>();
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			gCHmVSgxtuU.FrameObj.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] array = MyName;
				foreach (string text in array)
				{
					string J2rby80IQ9f = "";
					string SAuto = "";
					gCHmVSgxtuU.FrameObj.GetSection(text, ref J2rby80IQ9f, ref SAuto);
					if (string.IsNullOrEmpty(J2rby80IQ9f))
					{
						continue;
					}
					TKZncJbIzSMiP1SfQ8Xi tKZncJbIzSMiP1SfQ8Xi = BeamSectionsToOptimize.FirstOrDefault((TKZncJbIzSMiP1SfQ8Xi s) => s.Name == J2rby80IQ9f);
					if (tKZncJbIzSMiP1SfQ8Xi != null && !tKZncJbIzSMiP1SfQ8Xi.IsSelected)
					{
						continue;
					}
					string Point = "";
					string Point2 = "";
					gCHmVSgxtuU.FrameObj.GetPoints(text, ref Point, ref Point2);
					double X = 0.0;
					double Y = 0.0;
					double Z = 0.0;
					double X2 = 0.0;
					double Y2 = 0.0;
					double Z2 = 0.0;
					gCHmVSgxtuU.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
					gCHmVSgxtuU.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
					if (Math.Abs(Z - Z2) < 0.1)
					{
						double num = Math.Sqrt(Math.Pow(X2 - X, 2.0) + Math.Pow(Y2 - Y, 2.0));
						double value = X2 - X;
						double value2 = Y2 - Y;
						string text2 = "X";
						double num2 = 0.0;
						double num3 = 0.0;
						if (Math.Abs(value) <= Math.Abs(value2))
						{
							text2 = "Y";
							num2 = (X + X2) / 2.0;
							num3 = (Y + Y2) / 2.0;
						}
						else
						{
							text2 = "X";
							num2 = (Y + Y2) / 2.0;
							num3 = (X + X2) / 2.0;
						}
						double num4 = (Z + Z2) / 2.0;
						string storey = gu0xz29c8K1(num4, list_2);
						string Label = text;
						string Story = "";
						gCHmVSgxtuU.FrameObj.GetLabelFromName(text, ref Label, ref Story);
						list.Add(new HivDcjbfGdkeNJe5FAfu
						{
							Name = text,
							Label = Label,
							SectionName = J2rby80IQ9f,
							Length = num * 1000.0,
							Direction = text2,
							AxisCoord = num2,
							SpanCoord = num3,
							Storey = storey,
							ZMid = num4,
							Pt1 = Point,
							Pt2 = Point2
						});
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("Loi khi gom nhom dam: " + ex.Message);
		}
		Dictionary<string, List<HivDcjbfGdkeNJe5FAfu>> dictionary = new Dictionary<string, List<HivDcjbfGdkeNJe5FAfu>>();
		foreach (HivDcjbfGdkeNJe5FAfu item in list)
		{
			if (!dictionary.ContainsKey(item.Pt1))
			{
				dictionary[item.Pt1] = new List<HivDcjbfGdkeNJe5FAfu>();
			}
			dictionary[item.Pt1].Add(item);
			if (!dictionary.ContainsKey(item.Pt2))
			{
				dictionary[item.Pt2] = new List<HivDcjbfGdkeNJe5FAfu>();
			}
			dictionary[item.Pt2].Add(item);
		}
		HashSet<string> dqrbyfFl2gf = AJhxzyD1kJl();
		List<RbS2Uvbf8CcCcvVFuSYM> list2 = new List<RbS2Uvbf8CcCcvVFuSYM>();
		foreach (HivDcjbfGdkeNJe5FAfu item2 in from x in list
			orderby x.Storey, x.Direction, x.AxisCoord, x.SpanCoord
			select x)
		{
			RbS2Uvbf8CcCcvVFuSYM rbS2Uvbf8CcCcvVFuSYM = null;
			foreach (RbS2Uvbf8CcCcvVFuSYM item3 in list2)
			{
				if (item3.Storey == item2.Storey && item3.Direction == item2.Direction && !(Math.Abs(item3.AxisCoordMean - item2.AxisCoord) >= 0.2))
				{
					rbS2Uvbf8CcCcvVFuSYM = item3;
					break;
				}
			}
			if (rbS2Uvbf8CcCcvVFuSYM == null)
			{
				list2.Add(new RbS2Uvbf8CcCcvVFuSYM
				{
					Storey = item2.Storey,
					Direction = item2.Direction,
					AxisCoordMean = item2.AxisCoord,
					Items = new List<HivDcjbfGdkeNJe5FAfu> { item2 }
				});
			}
			else
			{
				rbS2Uvbf8CcCcvVFuSYM.Items.Add(item2);
				rbS2Uvbf8CcCcvVFuSYM.AxisCoordMean = rbS2Uvbf8CcCcvVFuSYM.Items.Average((HivDcjbfGdkeNJe5FAfu item) => item.AxisCoord);
			}
		}
		List<RbS2Uvbf8CcCcvVFuSYM> list3 = new List<RbS2Uvbf8CcCcvVFuSYM>();
		foreach (RbS2Uvbf8CcCcvVFuSYM item4 in list2)
		{
			List<HivDcjbfGdkeNJe5FAfu> list4 = item4.Items.OrderBy((HivDcjbfGdkeNJe5FAfu item) => item.SpanCoord).ToList();
			RbS2Uvbf8CcCcvVFuSYM rbS2Uvbf8CcCcvVFuSYM2 = null;
			HivDcjbfGdkeNJe5FAfu hivDcjbfGdkeNJe5FAfu = null;
			foreach (HivDcjbfGdkeNJe5FAfu item5 in list4)
			{
				bool flag = hivDcjbfGdkeNJe5FAfu != null && (item5.Pt1 == hivDcjbfGdkeNJe5FAfu.Pt1 || item5.Pt1 == hivDcjbfGdkeNJe5FAfu.Pt2 || item5.Pt2 == hivDcjbfGdkeNJe5FAfu.Pt1 || item5.Pt2 == hivDcjbfGdkeNJe5FAfu.Pt2);
				if (rbS2Uvbf8CcCcvVFuSYM2 == null || !flag)
				{
					rbS2Uvbf8CcCcvVFuSYM2 = new RbS2Uvbf8CcCcvVFuSYM
					{
						Storey = item4.Storey,
						Direction = item4.Direction,
						AxisCoordMean = item4.AxisCoordMean
					};
					list3.Add(rbS2Uvbf8CcCcvVFuSYM2);
				}
				rbS2Uvbf8CcCcvVFuSYM2.Items.Add(item5);
				hivDcjbfGdkeNJe5FAfu = item5;
			}
		}
		foreach (RbS2Uvbf8CcCcvVFuSYM item6 in list3)
		{
			HashSet<string> Ubiby5gKUsi = new HashSet<string>(item6.Items.Select((HivDcjbfGdkeNJe5FAfu x) => x.Name));
			HashSet<string> hashSet = new HashSet<string>();
			foreach (HivDcjbfGdkeNJe5FAfu item7 in item6.Items)
			{
				hashSet.Add(item7.Pt1);
				hashSet.Add(item7.Pt2);
			}
			int num5 = Enumerable.Count(hashSet, (string nd) => dqrbyfFl2gf.Contains(nd));
			int num6 = 0;
			foreach (HivDcjbfGdkeNJe5FAfu b in item6.Items)
			{
				string[] array = new string[2] { b.Pt1, b.Pt2 };
				foreach (string text3 in array)
				{
					if (dqrbyfFl2gf.Contains(text3) || !dictionary.ContainsKey(text3))
					{
						continue;
					}
					List<HivDcjbfGdkeNJe5FAfu> list5 = dictionary[text3].Where((HivDcjbfGdkeNJe5FAfu o) => !Ubiby5gKUsi.Contains(o.Name) && o.Direction != b.Direction).ToList();
					if (list5.Count <= 0)
					{
						continue;
					}
					num6++;
					foreach (HivDcjbfGdkeNJe5FAfu item8 in list5)
					{
						if (!b.SupportBeams.Contains(item8.Name))
						{
							b.SupportBeams.Add(item8.Name);
						}
					}
				}
			}
			item6.IsMain = num5 >= 2 || (num5 == 1 && num6 == 0);
			int num7 = 0;
			int num8 = 0;
			foreach (HivDcjbfGdkeNJe5FAfu b2 in item6.Items)
			{
				TKZncJbIzSMiP1SfQ8Xi tKZncJbIzSMiP1SfQ8Xi2 = BeamSectionsToOptimize.FirstOrDefault((TKZncJbIzSMiP1SfQ8Xi s) => s.Name == b2.SectionName);
				if (tKZncJbIzSMiP1SfQ8Xi2 == null)
				{
					continue;
				}
				if (!(tKZncJbIzSMiP1SfQ8Xi2.SelectedRole == "Dam chinh"))
				{
					if (tKZncJbIzSMiP1SfQ8Xi2.SelectedRole == "Dam phu")
					{
						num8++;
					}
				}
				else
				{
					num7++;
				}
			}
			if (num7 > 0 || num8 > 0)
			{
				item6.IsMain = num7 >= num8;
			}
			foreach (HivDcjbfGdkeNJe5FAfu item9 in item6.Items)
			{
				item9.IsMain = item6.IsMain;
			}
			string value3 = ((!(item6.Direction == "X")) ? "X" : "Y");
			item6.GroupLabel = $"Truc {value3}={item6.AxisCoordMean:F2}m";
		}
		int num9 = Enumerable.Count(list3, (RbS2Uvbf8CcCcvVFuSYM r) => r.IsMain);
		int value4 = Enumerable.Count(list3, (RbS2Uvbf8CcCcvVFuSYM r) => r.Items.Any((HivDcjbfGdkeNJe5FAfu hivDcjbfGdkeNJe5FAfu2) =>
		{
			TKZncJbIzSMiP1SfQ8Xi tKZncJbIzSMiP1SfQ8Xi3 = BeamSectionsToOptimize.FirstOrDefault((TKZncJbIzSMiP1SfQ8Xi x) => x.Name == hivDcjbfGdkeNJe5FAfu2.SectionName);
			return tKZncJbIzSMiP1SfQ8Xi3 != null && tKZncJbIzSMiP1SfQ8Xi3.SelectedRole != "Tu dong";
		}));
		Log($"Phan loai tuyen dam: {num9} tuyen dam CHINH, {list3.Count - num9} tuyen dam PHU ({value4} tuyen theo phan loai nguoi dung chi dinh, con lai tu dong theo so do).");
		return list3.OrderByDescending((RbS2Uvbf8CcCcvVFuSYM r) => r.IsMain).ToList();
	}

	private List<qd0QA6bfg6a6rdYYZt28> xC5xzWvYaHh(List<(string, double)> list_2)
	{
		List<qd0QA6bfg6a6rdYYZt28> list = new List<qd0QA6bfg6a6rdYYZt28>();
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			gCHmVSgxtuU.FrameObj.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] array = MyName;
				foreach (string text in array)
				{
					string TKVbya8uo7H = "";
					string SAuto = "";
					gCHmVSgxtuU.FrameObj.GetSection(text, ref TKVbya8uo7H, ref SAuto);
					if (string.IsNullOrEmpty(TKVbya8uo7H))
					{
						continue;
					}
					TKZncJbIzSMiP1SfQ8Xi tKZncJbIzSMiP1SfQ8Xi = ColumnSectionsToOptimize.FirstOrDefault((TKZncJbIzSMiP1SfQ8Xi s) => s.Name == TKVbya8uo7H);
					if (tKZncJbIzSMiP1SfQ8Xi != null && !tKZncJbIzSMiP1SfQ8Xi.IsSelected)
					{
						continue;
					}
					string Point = "";
					string Point2 = "";
					gCHmVSgxtuU.FrameObj.GetPoints(text, ref Point, ref Point2);
					double X = 0.0;
					double Y = 0.0;
					double Z = 0.0;
					double X2 = 0.0;
					double Y2 = 0.0;
					double Z2 = 0.0;
					gCHmVSgxtuU.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
					gCHmVSgxtuU.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
					if (Math.Abs(Z - Z2) >= 0.1)
					{
						double num = Math.Abs(Z - Z2);
						double num2 = (Z + Z2) / 2.0;
						string storey = gu0xz29c8K1(num2, list_2);
						string Label = text;
						string Story = "";
						gCHmVSgxtuU.FrameObj.GetLabelFromName(text, ref Label, ref Story);
						double Ang = 0.0;
						bool Advanced = false;
						try
						{
							gCHmVSgxtuU.FrameObj.GetLocalAxes(text, ref Ang, ref Advanced);
						}
						catch
						{
						}
						double num3 = (Ang % 180.0 + 180.0) % 180.0;
						bool swapLocalAxes = Math.Abs(num3 - 90.0) < 45.0;
						if (!(Math.Min(Math.Min(num3, Math.Abs(num3 - 90.0)), Math.Abs(num3 - 180.0)) <= 5.0))
						{
							Log($"CANH BAO: Cot {text} co goc truc cuc bo {Ang:F0} do (khong vuong goc luoi). Kiem tra 2 phuong uon co the khong chinh xac.");
						}
						list.Add(new qd0QA6bfg6a6rdYYZt28
						{
							Name = text,
							Label = Label,
							SectionName = TKVbya8uo7H,
							Length = num * 1000.0,
							Storey = storey,
							ZMid = num2,
							AxisAngle = Ang,
							SwapLocalAxes = swapLocalAxes,
							X = (X + X2) / 2.0,
							Y = (Y + Y2) / 2.0,
							Pt1 = Point,
							Pt2 = Point2
						});
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("Loi tim cot: " + ex.Message);
		}
		return list;
	}

	private BeamForces SnWxz8IyhgA(string string_17, List<string> list_2)
	{
		BeamForces beamForces = new BeamForces();
		try
		{
			int NumberResults = 0;
			string[] Obj = null;
			double[] ObjSta = null;
			string[] Elm = null;
			double[] ElmSta = null;
			string[] LoadCase = null;
			string[] StepType = null;
			double[] StepNum = null;
			double[] P = null;
			double[] V = null;
			double[] V2 = null;
			double[] T = null;
			double[] M = null;
			double[] M2 = null;
			if (gCHmVSgxtuU.Results.FrameForce(string_17, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2) == 0 && NumberResults > 0)
			{
				Dictionary<string, List<(double, double, double)>> dictionary = new Dictionary<string, List<(double, double, double)>>();
				for (int i = 0; i < NumberResults; i++)
				{
					string text = LoadCase[i];
					if (list_2.Contains(text))
					{
						if (!dictionary.ContainsKey(text))
						{
							dictionary[text] = new List<(double, double, double)>();
						}
						dictionary[text].Add((ObjSta[i], M2[i], V[i]));
					}
				}
				foreach (KeyValuePair<string, List<(double, double, double)>> item2 in dictionary)
				{
					List<(double, double, double)> list = item2.Value.OrderBy(((double station, double m3, double v2) pt) => pt.station).ToList();
					if (list.Count != 0)
					{
						beamForces.Left.Add((list[0].Item2, list[0].Item3));
						beamForces.Right.Add((list[list.Count - 1].Item2, list[list.Count - 1].Item3));
						double item = list[list.Count - 1].Item1;
						double w7qbyEL7jtv = item / 2.0;
						(double, double, double) tuple = list.OrderBy(((double station, double m3, double v2) pt) => Math.Abs(pt.station - w7qbyEL7jtv)).First();
						beamForces.Span.Add((tuple.Item2, tuple.Item3));
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("Loi doc noi luc dam " + string_17 + ": " + ex.Message);
		}
		return beamForces;
	}

	private (double, double, double) PXBxz5qVNLU(string string_17, string string_18)
	{
		if (!string.IsNullOrEmpty(string_18))
		{
			try
			{
				int NumberResults = 0;
				string[] Obj = null;
				double[] ObjSta = null;
				string[] Elm = null;
				double[] ElmSta = null;
				string[] LoadCase = null;
				string[] StepType = null;
				double[] StepNum = null;
				double[] P = null;
				double[] V = null;
				double[] V2 = null;
				double[] T = null;
				double[] M = null;
				double[] M2 = null;
				if (gCHmVSgxtuU.Results.FrameForce(string_17, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2) == 0 && NumberResults > 0)
				{
					List<(double, double)> list = new List<(double, double)>();
					for (int i = 0; i < NumberResults; i++)
					{
						if (LoadCase[i] == string_18)
						{
							list.Add((ObjSta[i], M2[i]));
						}
					}
					if (list.Count > 0)
					{
						List<(double, double)> list2 = list.OrderBy(((double station, double m3) s) => s.station).ToList();
						double item = Math.Abs(list2[0].Item2);
						double item2 = Math.Abs(list2[list2.Count - 1].Item2);
						double item3 = list2[list2.Count - 1].Item1;
						double cCpbyoZftP3 = item3 / 2.0;
						double item4 = Math.Abs(list2.OrderBy(((double station, double m3) s) => Math.Abs(s.station - cCpbyoZftP3)).First().Item2);
						return (item, item4, item2);
					}
				}
			}
			catch (Exception ex)
			{
				Log($"Loi doc noi luc combo {string_18} cua dam {string_17}: {ex.Message}");
			}
			return (0.0, 0.0, 0.0);
		}
		return (0.0, 0.0, 0.0);
	}

	private List<c3gPYrbIsRgp9ooBcGL5> kvOxzu96lrX(string string_17, List<string> list_2, bool bool_3 = false)
	{
		List<c3gPYrbIsRgp9ooBcGL5> list = new List<c3gPYrbIsRgp9ooBcGL5>();
		try
		{
			int NumberResults = 0;
			string[] Obj = null;
			double[] ObjSta = null;
			string[] Elm = null;
			double[] ElmSta = null;
			string[] LoadCase = null;
			string[] StepType = null;
			double[] StepNum = null;
			double[] P = null;
			double[] V = null;
			double[] V2 = null;
			double[] T = null;
			double[] M = null;
			double[] M2 = null;
			if (gCHmVSgxtuU.Results.FrameForce(string_17, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2) == 0 && NumberResults > 0)
			{
				for (int i = 0; i < NumberResults; i++)
				{
					if (list_2.Contains(LoadCase[i]))
					{
						list.Add(new c3gPYrbIsRgp9ooBcGL5
						{
							P = P[i],
							Mx = ((!bool_3) ? M[i] : M2[i]),
							My = ((!bool_3) ? M2[i] : M[i])
						});
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("Loi doc noi luc cot " + string_17 + ": " + ex.Message);
		}
		return list;
	}

	public static void Of4xz1cw5C4(string string_17, out double double_13, out double double_14)
	{
		double_13 = 300.0;
		double_14 = 300.0;
		if (string.IsNullOrEmpty(string_17))
		{
			return;
		}
		try
		{
			Match match = Regex.Match(string_17, "(\\d{2,4})\\s*[xX*]\\s*(\\d{2,4})");
			if (!match.Success)
			{
				MatchCollection matchCollection = Regex.Matches(string_17, "\\d+");
				if (matchCollection.Count >= 2)
				{
					double_13 = double.Parse(matchCollection[matchCollection.Count - 2].Value);
					double_14 = double.Parse(matchCollection[matchCollection.Count - 1].Value);
				}
			}
			else
			{
				double_13 = double.Parse(match.Groups[1].Value);
				double_14 = double.Parse(match.Groups[2].Value);
			}
		}
		catch
		{
		}
	}

	private List<double> UQ4xz7NfIE6(string string_17, double double_13)
	{
		if (!string.IsNullOrWhiteSpace(string_17))
		{
			try
			{
				string[] array = string_17.Split(new char[3] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
				List<double> list = new List<double>();
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (double.TryParse(array2[i].Trim(), out var result))
					{
						list.Add(result);
					}
				}
				if (list.Count == 0)
				{
					list.Add(double_13);
				}
				return list.OrderBy((double x) => x).ToList();
			}
			catch
			{
				return new List<double> { double_13 };
			}
		}
		return new List<double> { double_13 };
	}

	private double K3fxzOuaWHu(double double_13, List<double> list_2, string string_17)
	{
		if (list_2 == null || list_2.Count == 0)
		{
			return double_13;
		}
		double num = list_2.Max();
		double num2 = list_2.Min();
		if (!(string_17 == "increase"))
		{
			if (!(string_17 == "decrease"))
			{
				return double_13;
			}
			if (double_13 > num2)
			{
				int num3 = list_2.Count - 1;
				while (num3 >= 0)
				{
					if (list_2[num3] >= double_13)
					{
						num3--;
						continue;
					}
					return list_2[num3];
				}
				return double_13;
			}
			return double_13;
		}
		if (double_13 < num)
		{
			foreach (double item in list_2)
			{
				if (!(item <= double_13))
				{
					return item;
				}
			}
			return double_13;
		}
		return double_13;
	}

	private (double, double, bool) OZmxzqBdebH(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, double double_23, List<double> list_2, List<double> list_3, double double_24, double double_25, double double_26, double double_27, double double_28, double double_29, double double_30, double double_31, double double_32)
	{
		double num = double_23 / 1000.0;
		List<(double, double, double)> list = new List<(double, double, double)>();
		foreach (double item4 in list_2)
		{
			foreach (double item5 in list_3)
			{
				if (!(item5 < 200.0))
				{
					double item = UnitPriceConcrete * (item4 / 1000.0) * (item5 / 1000.0) * num + UnitPriceFormwork * ((item4 + 2.0 * item5) / 1000.0) * num;
					list.Add((item4, item5, item));
				}
			}
		}
		list.Sort(((double b, double h, double baseCost) x, (double b, double h, double baseCost) y) => x.baseCost.CompareTo(y.baseCost));
		double num2 = double.MaxValue;
		double item2 = 0.0;
		double item3 = 0.0;
		foreach (var item6 in list)
		{
			if (!(num2 >= double.MaxValue) && item6.Item3 >= num2)
			{
				break;
			}
			double num3 = sK6xzEPOdFH(item6.Item1 / 1000.0, item6.Item2 / 1000.0, double_13, double_29, double_24, CoverBeams, double_28);
			double num4 = sK6xzEPOdFH(item6.Item1 / 1000.0, item6.Item2 / 1000.0, double_14, double_29, double_24, CoverBeams, double_28);
			double num5 = sK6xzEPOdFH(item6.Item1 / 1000.0, item6.Item2 / 1000.0, double_15, double_29, double_24, CoverBeams, double_28);
			if (num3 >= 900.0 || num4 >= 900.0 || num5 >= 900.0)
			{
				continue;
			}
			double double_33 = oFMmVHMOxxk(item6.Item1, item6.Item2, num3, 0.0, double_17, double_18, double_26, double_27, double_28, double_25, double_30, double_23);
			double double_34 = oFMmVHMOxxk(item6.Item1, item6.Item2, num4, 0.0, double_19, double_20, double_26, double_27, double_28, double_25, double_30, double_23);
			double double_35 = oFMmVHMOxxk(item6.Item1, item6.Item2, num5, 0.0, double_21, double_22, double_26, double_27, double_28, double_25, double_30, double_23);
			var (num6, _, text) = jM8xzkfXGKs(item6.Item1, item6.Item2, double_33);
			var (num7, _, text2) = jM8xzkfXGKs(item6.Item1, item6.Item2, double_34);
			var (num8, _, text3) = jM8xzkfXGKs(item6.Item1, item6.Item2, double_35);
			if (text == "OverLimit" || text2 == "OverLimit" || text3 == "OverLimit" || AL1xzYy6aSX(item6.Item1 / 1000.0, item6.Item2 / 1000.0, double_16, double_31, double_24, double_32).Item1 >= 999.0)
			{
				continue;
			}
			double num9 = AgexzotVb2R(item6.Item1, item6.Item2, num6, double_29, double_24, double_28);
			double num10 = AgexzotVb2R(item6.Item1, item6.Item2, num7, double_29, double_24, double_28);
			double num11 = AgexzotVb2R(item6.Item1, item6.Item2, num8, double_29, double_24, double_28);
			if (double_13 > num9 + 0.1 || double_14 > num10 + 0.1 || double_15 > num11 + 0.1)
			{
				continue;
			}
			double double_36 = PmgxzAkwi0d(text);
			double double_37 = PmgxzAkwi0d(text2);
			double double_38 = PmgxzAkwi0d(text3);
			if (H6Dxzz9BwrR(item6.Item1, item6.Item2, num6, 0.0, double_17, double_18, double_26, double_27, double_28, double_25, double_30, double_36, CoverBeams).Item1 && H6Dxzz9BwrR(item6.Item1, item6.Item2, num7, 0.0, double_19, double_20, double_26, double_27, double_28, double_25, double_30, double_37, CoverBeams).Item1 && H6Dxzz9BwrR(item6.Item1, item6.Item2, num8, 0.0, double_21, double_22, double_26, double_27, double_28, double_25, double_30, double_38, CoverBeams).Item1 && PJvmVsJMuae(item6.Item1, item6.Item2, num7, double_19, double_20, double_27, double_28, double_26, double_30, double_23, CoverBeams).Item1)
			{
				double num12 = 7850.0 * num * ((num7 + 0.3 * (num6 + num8)) * 0.0001) * 1.1;
				double num13 = item6.Item3 + UnitPriceSteel * num12;
				if (num13 < num2)
				{
					num2 = num13;
					(item2, item3, _) = item6;
				}
			}
		}
		if (num2 < 8.988465674311579E+307)
		{
			return (item2, item3, true);
		}
		return (0.0, 0.0, false);
	}

	private (double, double, double, string, double, bool) UbhxzgBK4Qn(List<c3gPYrbIsRgp9ooBcGL5> list_2, double double_13, List<double> list_3, List<double> list_4, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		double num = double_13 / 1000.0;
		double num2 = Math.Max(0.001, MinRebarRatioColumns / 100.0);
		List<(double, double, double)> list = new List<(double, double, double)>();
		foreach (double item3 in list_3)
		{
			foreach (double item4 in list_4)
			{
				double num3 = item3 / 1000.0 * (item4 / 1000.0) * num;
				double item = UnitPriceConcrete * num3 + UnitPriceFormwork * (2.0 * (item3 + item4) / 1000.0) * num + UnitPriceSteel * 7850.0 * num2 * num3;
				list.Add((item3, item4, item));
			}
		}
		list.Sort(((double b, double h, double lowerBound) x, (double b, double h, double lowerBound) y) => x.lowerBound.CompareTo(y.lowerBound));
		double num4 = double.MaxValue;
		(double, double, double, string, double, bool) result = (0.0, 0.0, 0.0, "OverLimit", 0.0, false);
		foreach (var item5 in list)
		{
			if (result.Item6 && item5.Item3 >= num4)
			{
				break;
			}
			var (num5, item2, text, num6) = cLumV9JxTO6(item5.Item1, item5.Item2, list_2, double_13, 0.7, 0.7, 0.0, 0.0, double_14, double_15, double_16, double_17, double_18);
			if (!(text == "OverLimit") && !(num6 < TargetFsColumns))
			{
				double num7 = item5.Item1 / 1000.0 * (item5.Item2 / 1000.0) * num;
				double num8 = 7850.0 * (num5 * 0.0001) * num * 1.1;
				double num9 = UnitPriceConcrete * num7 + UnitPriceFormwork * (2.0 * (item5.Item1 + item5.Item2) / 1000.0) * num + UnitPriceSteel * num8;
				if (num9 < num4)
				{
					num4 = num9;
					result = (item5.Item1, item5.Item2, num6, text, item2, true);
				}
			}
		}
		return result;
	}

	private void qwtxzaUOKCT(RbS2Uvbf8CcCcvVFuSYM rbS2Uvbf8CcCcvVFuSYM_0, HivDcjbfGdkeNJe5FAfu hivDcjbfGdkeNJe5FAfu_0, double double_13, double double_14, bool bool_3, Dictionary<string, double> dictionary_0, Dictionary<string, (double, double)> dictionary_1, List<double> list_2, List<double> list_3, List<double> list_4, List<double> list_5, List<bool> list_6)
	{
		if (bool_3 && (!dictionary_0.ContainsKey(hivDcjbfGdkeNJe5FAfu_0.Name) || dictionary_0[hivDcjbfGdkeNJe5FAfu_0.Name] < double_14))
		{
			dictionary_0[hivDcjbfGdkeNJe5FAfu_0.Name] = double_14;
		}
		if (dictionary_0.TryGetValue(hivDcjbfGdkeNJe5FAfu_0.Name, out var value) && double_14 < value)
		{
			double_14 = value;
		}
		double num = 0.0;
		if (!rbS2Uvbf8CcCcvVFuSYM_0.IsMain && hivDcjbfGdkeNJe5FAfu_0.SupportBeams.Count > 0)
		{
			double num2 = double.MaxValue;
			double num3 = double.MaxValue;
			foreach (string supportBeam in hivDcjbfGdkeNJe5FAfu_0.SupportBeams)
			{
				if (dictionary_1.TryGetValue(supportBeam, out var value2))
				{
					num2 = Math.Min(num2, value2.Item2);
					num3 = Math.Min(num3, value2.Item1);
				}
			}
			if (num2 < double.MaxValue)
			{
				num = num2 - MaxBeamHStep;
				if (!(double_14 <= num))
				{
					Log($"  ! Dam phu {hivDcjbfGdkeNJe5FAfu_0.Name} ({hivDcjbfGdkeNJe5FAfu_0.Label}): h yeu cau {double_14:F0} > gioi han cau tao {num:F0} (h dam do = {num2:F0}). Uu tien an toan, giu h = {double_14:F0}.");
				}
				if (num3 < double.MaxValue && double_13 > num3)
				{
					Log($"  ! Dam phu {hivDcjbfGdkeNJe5FAfu_0.Name} ({hivDcjbfGdkeNJe5FAfu_0.Label}): b = {double_13:F0} > b dam do = {num3:F0}. Can kiem tra cau tao nut giao dam.");
				}
			}
		}
		list_2.Add(double_13);
		list_3.Add(double_14);
		list_4.Add(num);
		list_5.Add(hivDcjbfGdkeNJe5FAfu_0.Length);
		list_6.Add(bool_3);
	}

	private List<double> XgnxzKmYDcD(List<double> list_2, List<double> list_3, List<double> list_4, List<double> list_5, double double_13)
	{
		int count = list_2.Count;
		List<double> list = new List<double>(new double[count]);
		if (count != 0)
		{
			List<double> source = (from x in list_5.Distinct()
				orderby x
				select x).ToList();
			List<List<double>> list2 = new List<List<double>>();
			int RNybydhd8w3;
			for (RNybydhd8w3 = 0; RNybydhd8w3 < count; RNybydhd8w3++)
			{
				List<double> list3 = source.Where((double h) =>
				{
					if (h < list_2[RNybydhd8w3] - 1E-06)
					{
						return false;
					}
					return !(list_3[RNybydhd8w3] > 0.0) || h <= list_3[RNybydhd8w3] + 1E-06;
				}).ToList();
				if (list3.Count == 0)
				{
					list3 = source.Where((double h) => h >= list_2[RNybydhd8w3] - 1E-06).ToList();
				}
				if (list3.Count == 0)
				{
					list3 = new List<double> { list_2[RNybydhd8w3] };
				}
				list2.Add(list3);
			}
			double[][] array = new double[count][];
			int[][] array2 = new int[count][];
			for (int num = 0; num < count; num++)
			{
				array[num] = new double[list2[num].Count];
				array2[num] = new int[list2[num].Count];
			}
			for (int num2 = 0; num2 < list2[0].Count; num2++)
			{
				array[0][num2] = list2[0][num2] * list_4[0];
				array2[0][num2] = -1;
			}
			for (int num3 = 1; num3 < count; num3++)
			{
				for (int num4 = 0; num4 < list2[num3].Count; num4++)
				{
					array[num3][num4] = 4.4942328371557893E+307;
					array2[num3][num4] = -1;
					for (int num5 = 0; num5 < list2[num3 - 1].Count; num5++)
					{
						if (array[num3 - 1][num5] < 4.4942328371557893E+307 && !(Math.Abs(list2[num3][num4] - list2[num3 - 1][num5]) > double_13 + 1E-06))
						{
							double num6 = array[num3 - 1][num5] + list2[num3][num4] * list_4[num3];
							if (num6 < array[num3][num4])
							{
								array[num3][num4] = num6;
								array2[num3][num4] = num5;
							}
						}
					}
				}
			}
			int num7 = -1;
			double num8 = 4.4942328371557893E+307;
			for (int num9 = 0; num9 < list2[count - 1].Count; num9++)
			{
				if (!(array[count - 1][num9] >= num8))
				{
					num8 = array[count - 1][num9];
					num7 = num9;
				}
			}
			if (num7 >= 0)
			{
				for (int num10 = count - 1; num10 >= 0; num10--)
				{
					list[num10] = list2[num10][num7];
					num7 = array2[num10][num7];
				}
				return list;
			}
			double val = 0.0;
			for (int num11 = 0; num11 < count; num11++)
			{
				val = Math.Max(val, list2[num11].Min());
			}
			for (int num12 = 0; num12 < count; num12++)
			{
				list[num12] = Math.Max(val, list2[num12].Min());
			}
			return list;
		}
		return list;
	}

	public static double sK6xzEPOdFH(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18 = 40.0, double double_19 = 200000.0)
	{
		double num = double_18 / 1000.0;
		double num2 = double_14 - num;
		if (num2 > 0.0)
		{
			double num3 = double_17 * 1000.0;
			double num4 = double_16 * 1000.0;
			double num5 = double_16 / double_19;
			double num6 = 0.8 / (1.0 + num5 / 0.0035);
			double num7 = num6 * (1.0 - 0.5 * num6);
			if (double_13 * num2 * num2 != 0.0)
			{
				double num8 = Math.Abs(double_15);
				double num9 = num8 / (num3 * double_13 * num2 * num2);
				if (num9 <= num7)
				{
					double num10 = 0.5 * (1.0 + Math.Sqrt(1.0 - 2.0 * num9));
					return num8 / (num4 * num10 * num2) * 10000.0;
				}
				return 999.0;
			}
			return 999.0;
		}
		return 999.0;
	}

	public crqg6db0p3PjoXYTHR33 ISRxz4XCbld(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		double num = double_13 / 1000.0;
		double num2 = double_14 / 1000.0;
		double num3 = double_15 / 10000.0;
		double num4 = num2 - CoverBeams / 1000.0;
		if (num4 > 0.0)
		{
			double num5 = double_16 * 1000.0;
			double num6 = double_17 * 1000.0;
			double num7 = num5 * num3 / (num6 * num);
			double num8 = num7 / num4;
			double num9 = double_16 / double_18;
			double num10 = 0.0035;
			double num11 = 0.8 / (1.0 + num9 / num10);
			if (!(num8 <= num11))
			{
				num7 = num11 * num4;
			}
			double mgh = num6 * num * num7 * (num4 - 0.5 * num7);
			return new crqg6db0p3PjoXYTHR33
			{
				Mgh = mgh,
				Ho = num4 * 1000.0,
				X = num7 * 1000.0,
				Xi = num8,
				XiR = num11,
				Rb = double_17,
				Rs = double_16,
				AsVal = double_15,
				B = double_13
			};
		}
		return new crqg6db0p3PjoXYTHR33
		{
			Mgh = 0.0,
			Ho = 0.0,
			X = 0.0,
			Xi = 0.0,
			XiR = 0.533,
			Rb = double_17 * 1000.0,
			Rs = double_16 * 1000.0,
			AsVal = num3,
			B = num
		};
	}

	public double AgexzotVb2R(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		return ISRxz4XCbld(double_13, double_14, double_15, double_16, double_17, double_18).Mgh;
	}

	public (double, double, string) jM8xzkfXGKs(double double_13, double double_14, double double_15)
	{
		List<int> list = (from d in UQ4xz7NfIE6(BeamBarDiametersText, 16.0)
			select (int)d).ToList();
		double coverBeams = CoverBeams;
		if (double_15 > 0.0)
		{
			List<(double, int, int, string)> list2 = new List<(double, int, int, string)>();
			foreach (int item3 in list)
			{
				double num = Math.PI * (double)item3 * (double)item3 / 400.0;
				List<(int, int, string)> list3 = new List<(int, int, string)>();
				int num2;
				if (double_13 > 220.0)
				{
					num2 = ((double_13 > 300.0) ? 5 : 4);
				}
				else
				{
					num2 = 3;
				}
				list3.Add((2, 0, $"2d{item3}"));
				if (num2 >= 3)
				{
					list3.Add((3, 0, $"2d{item3}+1d{item3}"));
				}
				if (num2 >= 4)
				{
					list3.Add((4, 0, $"2d{item3}+2d{item3}"));
				}
				if (MaxBeamRebarLayers >= 2)
				{
					if (num2 >= 4)
					{
						list3.Add((4, 2, $"2d{item3}+2d{item3}+2d{item3}"));
					}
					if (num2 >= 5)
					{
						list3.Add((5, 3, $"2d{item3}+3d{item3}+3d{item3}"));
					}
				}
				foreach (var item4 in list3)
				{
					int num3 = item4.Item1 + item4.Item2;
					double num4 = (double)num3 * num;
					if (num4 >= double_15)
					{
						double num5 = ((item4.Item1 <= 1) ? 999.0 : ((double_13 - 2.0 * coverBeams - (double)(item4.Item1 * item3)) / (double)(item4.Item1 - 1)));
						double num6 = Math.Max(Math.Max(25.0, MinRebarClearSpacing), item3);
						if (num5 >= num6)
						{
							list2.Add((num4, num3, item3, item4.Item3));
						}
					}
				}
			}
			if (list2.Count != 0)
			{
				(double, int, int, string) tuple = list2.OrderBy(((double area, int total_bars, int d, string name) c) => c.area).ThenBy(((double area, int total_bars, int d, string name) c) => c.total_bars).ThenBy(((double area, int total_bars, int d, string name) c) => c.d)
					.First();
				double num7 = double_14 - coverBeams - (double)tuple.Item3 / 2.0;
				double item = tuple.Item1 / (double_13 * num7 / 100.0);
				return (tuple.Item1, item, tuple.Item4);
			}
			return (999.0, 999.0, "OverLimit");
		}
		double num8 = ((list.Count <= 0) ? 16.0 : ((double)list[0]));
		double num9 = Math.PI * num8 * num8 / 400.0;
		double num10 = double_14 - coverBeams - num8 / 2.0;
		double item2 = 2.0 * num9 / (double_13 * num10 / 100.0);
		return (2.0 * num9, item2, $"2d{num8}");
	}

	public static double PmgxzAkwi0d(string string_17)
	{
		MatchCollection matchCollection = Regex.Matches(string_17, "d(\\d+)");
		if (matchCollection.Count <= 0)
		{
			return 16.0;
		}
		List<double> list = new List<double>();
		foreach (Match item in matchCollection)
		{
			list.Add(double.Parse(item.Groups[1].Value));
		}
		return list.Max();
	}

	public void AjmxzFpnU2w(double double_13, double double_14, bool bool_3, double double_15, List<double> list_2, List<double> list_3, out double double_16, out double double_17)
	{
		double_16 = double_13;
		double_17 = double_14;
		if (!bool_3)
		{
			return;
		}
		double num = K3fxzOuaWHu(double_14, list_3, "increase");
		if (num <= double_14)
		{
			double num2 = K3fxzOuaWHu(double_13, list_2, "increase");
			if (num2 > double_13)
			{
				double_16 = num2;
			}
		}
		else
		{
			double_17 = num;
		}
	}

	public (double, string) AL1xzYy6aSX(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		double num = CoverBeams / 1000.0;
		double num2 = double_14 - num;
		if (num2 > 0.0)
		{
			double num3 = double_17 * 1000.0;
			double num4 = double_18 * 1000.0;
			double num5 = 0.3 * num3 * double_13 * num2;
			if (Math.Abs(double_15) <= num5)
			{
				double num6 = 0.6 * num4 * double_13 * num2;
				double num7 = Math.Abs(double_15);
				double num8 = 6.0;
				if (double.TryParse(BeamStirrupDiameterText, out var result))
				{
					num8 = result;
				}
				double num9 = 2.0 * (Math.PI * num8 * num8 / 4.0);
				if (num7 > num6)
				{
					double num10 = num7 * 1000.0;
					double num11 = double_13 * 1000.0;
					double num12 = num2 * 1000.0;
					double val = num10 * num10 / (4.5 * double_18 * num11 * num12 * num12);
					double val2 = 0.25 * double_18 * num11;
					double num13 = Math.Max(val, val2);
					double val3 = double_16 * num9 / num13;
					double val4 = Math.Min((double_14 * 1000.0 > 450.0) ? (num2 * 1000.0 / 3.0) : (num2 * 1000.0 / 2.0), (double_14 * 1000.0 > 450.0) ? 500.0 : 150.0);
					val3 = Math.Min(val3, val4);
					val3 = Math.Floor(val3 / 50.0) * 50.0;
					if (val3 >= 50.0)
					{
						double num14 = Math.Min(200.0, num2 * 1000.0 * 0.75);
						num14 = Math.Floor(num14 / 50.0) * 50.0;
						num14 = Math.Max(num14, 150.0);
						num14 = Math.Max(num14, val3);
						string item = ((val3 != num14) ? $"d{(int)num8}@{val3}/{num14}" : $"d{(int)num8}@{val3}");
						return (val3, item);
					}
					return (999.0, "Dai qua day (s<50)");
				}
				double num15 = Math.Min((double_14 * 1000.0 > 450.0) ? (num2 * 1000.0 / 3.0) : (num2 * 1000.0 / 2.0), (double_14 * 1000.0 > 450.0) ? 500.0 : 150.0);
				num15 = Math.Floor(num15 / 50.0) * 50.0;
				num15 = Math.Max(num15, 100.0);
				return (num15, $"d{(int)num8}@{num15}");
			}
			return (999.0, "Nen vo be tong");
		}
		return (999.0, "Loi hinh hoc");
	}

	private static double cvfxzdAwNno(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		double num = 2.0 * double_14 * (double_15 + double_16) / double_13;
		double num2 = -2.0 * double_14 * (double_15 * double_17 + double_16 * double_18) / double_13;
		double num3 = num * num - 4.0 * num2;
		if (num3 >= 0.0)
		{
			double val = (0.0 - num + Math.Sqrt(num3)) / 2.0;
			return Math.Max(0.0, Math.Min(val, double_17));
		}
		return 0.0;
	}

	private static double WZBxzprCwhZ(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, double double_23, double double_24, double double_25, double double_26)
	{
		if (!(double_13 > double_14) || !(double_13 > 0.0))
		{
			return 0.0;
		}
		double num = double_15 / double_16;
		double num2 = cvfxzdAwNno(double_21, num, double_17, double_18, double_22, double_20);
		double num3 = double_17 * num * Math.Pow(double_22 - num2, 2.0);
		double num4 = double_18 * num * Math.Pow(num2 - double_20, 2.0);
		double num5 = double_21 * Math.Pow(num2, 3.0) / 3.0 + num3 + num4;
		double num6 = double_13 * (double_22 - num2) * num / num5;
		double val = 1.0 - 0.8 * double_14 / double_13;
		val = Math.Max(0.2, Math.Min(val, 1.0));
		return double_23 * double_24 * double_25 * val * (num6 / double_15) * double_26;
	}

	public static RqhyZIb2iw6Efq1cXqGL P3nxztTORne(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, double double_23, double double_24, double double_25)
	{
		double num = Math.Abs(double_17) * 1000000.0;
		double num2 = Math.Abs(double_18) * 1000000.0;
		double num3 = double_14 - double_25;
		double num4 = double_13 * double_14;
		double num5 = double_21 / double_20;
		double num6 = double_15 * 100.0;
		double num7 = double_16 * 100.0;
		RqhyZIb2iw6Efq1cXqGL rqhyZIb2iw6Efq1cXqGL = new RqhyZIb2iw6Efq1cXqGL
		{
			Mser = num / 1000000.0,
			Mdh = num2 / 1000000.0,
			Ho = num3,
			Ab = num4,
			Alpha = num5,
			AsVal = double_15,
			Asp = double_16
		};
		if (num6 > 0.0)
		{
			double num8 = num4 + num5 * num6 + num5 * num7;
			double num9 = num4 * double_14 / 2.0 + num5 * num6 * double_25 + num5 * num7 * num3;
			double num10 = num9 / num8;
			double num11 = double_13 * Math.Pow(double_14, 3.0) / 12.0 + num4 * Math.Pow(double_14 / 2.0 - num10, 2.0);
			double num12 = num5 * num6 * Math.Pow(num10 - double_25, 2.0);
			double num13 = num5 * num7 * Math.Pow(num3 - num10, 2.0);
			double num14 = num11 + num12 + num13;
			double num15 = num14 / num10;
			double num16 = 1.3 * num15;
			double num17 = double_19 * num16;
			rqhyZIb2iw6Efq1cXqGL.Ared = num8;
			rqhyZIb2iw6Efq1cXqGL.Stred = num9;
			rqhyZIb2iw6Efq1cXqGL.YcFull = num10;
			rqhyZIb2iw6Efq1cXqGL.IredFull = num14;
			rqhyZIb2iw6Efq1cXqGL.Wred = num15;
			rqhyZIb2iw6Efq1cXqGL.Wpl = num16;
			rqhyZIb2iw6Efq1cXqGL.Mcrc = num17 / 1000000.0;
			if (num > num17)
			{
				double num18 = double_13 * 0.5 * double_14;
				double val = 0.5 * num18 * double_24 / num6;
				val = Math.Max(10.0 * double_24, Math.Min(val, 40.0 * double_24));
				val = Math.Max(100.0, Math.Min(val, 400.0));
				rqhyZIb2iw6Efq1cXqGL.Abt = num18;
				rqhyZIb2iw6Efq1cXqGL.Ls = val;
				double num19 = double_22 / 0.0015;
				double num20 = double_22 / 0.0028;
				double num21 = double_21 / num20;
				double num22 = cvfxzdAwNno(double_13, num21, num6, num7, num3, double_25);
				double num23 = num6 * num21 * Math.Pow(num3 - num22, 2.0);
				double num24 = num7 * num21 * Math.Pow(num22 - double_25, 2.0);
				double num25 = double_13 * Math.Pow(num22, 3.0) / 3.0 + num23 + num24;
				double num26 = num2 * (num3 - num22) * num21 / num25;
				double val2 = 1.0 - 0.8 * num17 / num2;
				val2 = Math.Max(0.2, Math.Min(val2, 1.0));
				double num27 = 0.7 * val2 * (num26 / double_21) * val;
				rqhyZIb2iw6Efq1cXqGL.Yc1 = num22;
				rqhyZIb2iw6Efq1cXqGL.Ired1 = num25;
				rqhyZIb2iw6Efq1cXqGL.SigmaS1 = num26;
				rqhyZIb2iw6Efq1cXqGL.PsiS1 = val2;
				rqhyZIb2iw6Efq1cXqGL.Acrc1 = num27;
				double num28 = double_21 / num19;
				double num29 = cvfxzdAwNno(double_13, num28, num6, num7, num3, double_25);
				double num30 = num6 * num28 * Math.Pow(num3 - num29, 2.0);
				double num31 = num7 * num28 * Math.Pow(num29 - double_25, 2.0);
				double num32 = double_13 * Math.Pow(num29, 3.0) / 3.0 + num30 + num31;
				double num33 = num * (num3 - num29) * num28 / num32;
				double val3 = 1.0 - 0.8 * num17 / num;
				val3 = Math.Max(0.2, Math.Min(val3, 1.0));
				double num34 = 0.5 * val3 * (num33 / double_21) * val;
				rqhyZIb2iw6Efq1cXqGL.Yc2 = num29;
				rqhyZIb2iw6Efq1cXqGL.Ired2 = num32;
				rqhyZIb2iw6Efq1cXqGL.SigmaS2 = num33;
				rqhyZIb2iw6Efq1cXqGL.PsiS2 = val3;
				rqhyZIb2iw6Efq1cXqGL.Acrc2 = num34;
				double num35 = double_21 / num19;
				double num36 = cvfxzdAwNno(double_13, num35, num6, num7, num3, double_25);
				double num37 = num6 * num35 * Math.Pow(num3 - num36, 2.0);
				double num38 = num7 * num35 * Math.Pow(num36 - double_25, 2.0);
				double num39 = double_13 * Math.Pow(num36, 3.0) / 3.0 + num37 + num38;
				double num40 = num2 * (num3 - num36) * num35 / num39;
				double val4 = 1.0 - 0.8 * num17 / num2;
				val4 = Math.Max(0.2, Math.Min(val4, 1.0));
				double num41 = 0.5 * val4 * (num40 / double_21) * val;
				rqhyZIb2iw6Efq1cXqGL.Yc3 = num36;
				rqhyZIb2iw6Efq1cXqGL.Ired3 = num39;
				rqhyZIb2iw6Efq1cXqGL.SigmaS3 = num40;
				rqhyZIb2iw6Efq1cXqGL.PsiS3 = val4;
				rqhyZIb2iw6Efq1cXqGL.Acrc3 = num41;
				double num42 = num27;
				double num43 = num27 + num34 - num41;
				if (!(num43 >= num42))
				{
					num43 = num42;
				}
				rqhyZIb2iw6Efq1cXqGL.CrackLong = num42;
				rqhyZIb2iw6Efq1cXqGL.CrackShort = num43;
				rqhyZIb2iw6Efq1cXqGL.IsPass = !(num43 > 0.3) && num42 <= 0.2;
				rqhyZIb2iw6Efq1cXqGL.Msg = $"acrc_S={num43:F3}mm, acrc_L={num42:F3}mm";
				return rqhyZIb2iw6Efq1cXqGL;
			}
			rqhyZIb2iw6Efq1cXqGL.IsPass = true;
			rqhyZIb2iw6Efq1cXqGL.Msg = "No crack";
			return rqhyZIb2iw6Efq1cXqGL;
		}
		rqhyZIb2iw6Efq1cXqGL.IsPass = true;
		rqhyZIb2iw6Efq1cXqGL.Msg = "No rebar";
		return rqhyZIb2iw6Efq1cXqGL;
	}

	public static (bool, double, double, string) H6Dxzz9BwrR(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, double double_23, double double_24, double double_25)
	{
		RqhyZIb2iw6Efq1cXqGL rqhyZIb2iw6Efq1cXqGL = P3nxztTORne(double_13, double_14, double_15, double_16, double_17, double_18, double_19, double_20, double_21, double_22, double_23, double_24, double_25);
		return (rqhyZIb2iw6Efq1cXqGL.IsPass, rqhyZIb2iw6Efq1cXqGL.CrackShort, rqhyZIb2iw6Efq1cXqGL.CrackLong, rqhyZIb2iw6Efq1cXqGL.Msg);
	}

	private static double R4MmVVjN8qk(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21)
	{
		if (double_18 > double_19)
		{
			double num = double_17 * double_16;
			double num2 = num * num + 2.0 * double_13 * num * double_14;
			if (num2 >= 0.0)
			{
				double num3 = (0.0 - num + Math.Sqrt(num2)) / double_13;
				if (!(num3 > 0.0) || !(num3 < double_14))
				{
					return double_20 * double_21;
				}
				double num4 = double_13 * Math.Pow(num3, 3.0) / 3.0 + num * Math.Pow(double_14 - num3, 2.0);
				return double_20 * num4;
			}
			return double_20 * double_21;
		}
		double num5 = double_14 - double_15 / 2.0;
		double num6 = double_21 + double_17 * double_16 * num5 * num5;
		return double_20 * num6;
	}

	public static Uf0TBmb2uBe4JKROsF03 Wp1mVnuZIye(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, double double_23)
	{
		double num = Math.Abs(double_16) * 1000000.0;
		double num2 = Math.Abs(double_17) * 1000000.0;
		double num3 = double_14 - double_23;
		double num4 = double_15 * 100.0;
		Uf0TBmb2uBe4JKROsF03 uf0TBmb2uBe4JKROsF = new Uf0TBmb2uBe4JKROsF03
		{
			Mser = num / 1000000.0,
			Mdh = num2 / 1000000.0,
			Ho = num3,
			AsVal = double_15,
			Eb = double_18,
			Es = double_19,
			RbtSer = double_20,
			PhiCr = double_21,
			SpanLength = double_22
		};
		if (num4 > 0.0)
		{
			double num5 = double_19 / (0.85 * double_18);
			double num6 = double_18 / (1.0 + double_21);
			double num7 = double_19 / num6;
			uf0TBmb2uBe4JKROsF.NShort = num5;
			uf0TBmb2uBe4JKROsF.NLong = num7;
			double num8 = double_19 / double_18;
			double num9 = double_13 * double_14;
			double num10 = num9 + num8 * num4;
			double num11 = (num9 * double_14 / 2.0 + num8 * num4 * double_23) / num10;
			double num12 = double_13 * Math.Pow(double_14, 3.0) / 12.0 + num9 * Math.Pow(double_14 / 2.0 - num11, 2.0) + num8 * num4 * Math.Pow(num11 - double_23, 2.0);
			double num13 = 1.3 * (num12 / num11);
			double num14 = double_20 * num13;
			uf0TBmb2uBe4JKROsF.Wpl = num13;
			uf0TBmb2uBe4JKROsF.Mcrc = num14 / 1000000.0;
			double num15 = double_13 * Math.Pow(double_14, 3.0) / 12.0;
			double num16 = 1.0 / 12.0;
			uf0TBmb2uBe4JKROsF.Ig = num15;
			double num17 = R4MmVVjN8qk(double_13, num3, double_14, num4, num5, num, num14, 0.85 * double_18, num15);
			double num18 = 0.0;
			if (!(num17 <= 0.0))
			{
				num18 = num16 * num * Math.Pow(double_22, 2.0) / num17;
			}
			uf0TBmb2uBe4JKROsF.EIS = num17;
			uf0TBmb2uBe4JKROsF.FS = num18;
			double num19 = 0.0;
			double num20 = num17;
			if (!(num2 <= 0.0) && num17 > 0.0)
			{
				num20 = R4MmVVjN8qk(double_13, num3, double_14, num4, num5, num2, num14, 0.85 * double_18, num15);
				if (num20 > 0.0)
				{
					num19 = num16 * num2 * Math.Pow(double_22, 2.0) / num20;
				}
			}
			uf0TBmb2uBe4JKROsF.EIdhS = num20;
			uf0TBmb2uBe4JKROsF.FDhS = num19;
			double num21 = 0.0;
			double num22 = 0.0;
			if (!(num2 <= 0.0))
			{
				num22 = R4MmVVjN8qk(double_13, num3, double_14, num4, num7, num2, num14, num6, num15);
				if (num22 > 0.0)
				{
					num21 = num16 * num2 * Math.Pow(double_22, 2.0) / num22;
				}
			}
			uf0TBmb2uBe4JKROsF.EIdhL = num22;
			uf0TBmb2uBe4JKROsF.FDhL = num21;
			double val = num18 - num19 + num21;
			val = (uf0TBmb2uBe4JKROsF.FTotal = Math.Max(0.0, val));
			double num24 = double_22 / 200.0;
			num24 = (uf0TBmb2uBe4JKROsF.FLimit = ((!(double_22 > 6000.0)) ? (double_22 / 200.0) : ((!(double_22 > 7500.0)) ? (double_22 / 250.0) : (double_22 / 300.0))));
			uf0TBmb2uBe4JKROsF.IsPass = val <= num24;
			uf0TBmb2uBe4JKROsF.Msg = $"f={val:F1}mm <= limit={num24:F1}mm";
			return uf0TBmb2uBe4JKROsF;
		}
		uf0TBmb2uBe4JKROsF.IsPass = true;
		uf0TBmb2uBe4JKROsF.Msg = "No rebar";
		return uf0TBmb2uBe4JKROsF;
	}

	public static (bool, double, double, string) PJvmVsJMuae(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, double double_23)
	{
		Uf0TBmb2uBe4JKROsF03 uf0TBmb2uBe4JKROsF = Wp1mVnuZIye(double_13, double_14, double_15, double_16, double_17, double_18, double_19, double_20, double_21, double_22, double_23);
		return (uf0TBmb2uBe4JKROsF.IsPass, uf0TBmb2uBe4JKROsF.FTotal, uf0TBmb2uBe4JKROsF.FLimit, uf0TBmb2uBe4JKROsF.Msg);
	}

	public double oFMmVHMOxxk(double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, double double_23, double double_24)
	{
		if (double_17 > 0.1)
		{
			double coverBeams = CoverBeams;
			double num = coverBeams + 5.0;
			double num2 = MaxRebarRatioBeams / 100.0 * double_13 * (double_14 - num) / 100.0;
			double num3 = Math.Max(double_15, 0.1);
			while (!(num3 > num2))
			{
				var (num4, _, text) = jM8xzkfXGKs(double_13, double_14, num3);
				if (!(text == "OverLimit"))
				{
					double double_25 = PmgxzAkwi0d(text);
					if (H6Dxzz9BwrR(double_13, double_14, num4, double_16, double_17, double_18, double_19, double_20, double_21, double_22, double_23, double_25, coverBeams).Item1 & PJvmVsJMuae(double_13, double_14, num4, double_17, double_18, double_20, double_21, double_19, double_23, double_24, coverBeams).Item1)
					{
						return num4;
					}
					num3 += 0.2;
				}
				else
				{
					num3 += 0.5;
				}
			}
			return num2;
		}
		return double_15;
	}

	private static List<sIxD72bICfDobYfRM7ic> erymVUHVAKc(double double_13, double double_14, int int_5, int int_6, double double_15, double double_16, bool bool_3)
	{
		List<sIxD72bICfDobYfRM7ic> list = new List<sIxD72bICfDobYfRM7ic>();
		double area = Math.PI * double_16 * double_16 / 4.0;
		double num = double_15 + double_16 / 2.0;
		if (!bool_3)
		{
			for (int i = 0; i < int_5; i++)
			{
				double num2 = ((int_5 > 1) ? (num + (double)i * (double_13 - 2.0 * num) / (double)(int_5 - 1)) : (double_13 / 2.0));
				double di = num2;
				double yi = double_13 / 2.0 - num2;
				if (i == 0 || i == int_5 - 1)
				{
					for (int j = 0; j < int_6; j++)
					{
						double xi = ((int_6 > 1) ? (0.0 - double_14 / 2.0 + num + (double)j * (double_14 - 2.0 * num) / (double)(int_6 - 1)) : 0.0);
						list.Add(new sIxD72bICfDobYfRM7ic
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
					double xi2 = 0.0 - double_14 / 2.0 + num;
					double xi3 = double_14 / 2.0 - num;
					list.Add(new sIxD72bICfDobYfRM7ic
					{
						di = di,
						yi = yi,
						xi = xi2,
						area = area
					});
					list.Add(new sIxD72bICfDobYfRM7ic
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
			for (int k = 0; k < int_6; k++)
			{
				double num3 = ((int_6 > 1) ? (num + (double)k * (double_14 - 2.0 * num) / (double)(int_6 - 1)) : (double_14 / 2.0));
				double di2 = num3;
				double yi2 = double_14 / 2.0 - num3;
				if (k == 0 || k == int_6 - 1)
				{
					for (int l = 0; l < int_5; l++)
					{
						double xi4 = ((int_5 > 1) ? (0.0 - double_13 / 2.0 + num + (double)l * (double_13 - 2.0 * num) / (double)(int_5 - 1)) : 0.0);
						list.Add(new sIxD72bICfDobYfRM7ic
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
					double xi5 = 0.0 - double_13 / 2.0 + num;
					double xi6 = double_13 / 2.0 - num;
					list.Add(new sIxD72bICfDobYfRM7ic
					{
						di = di2,
						yi = yi2,
						xi = xi5,
						area = area
					});
					list.Add(new sIxD72bICfDobYfRM7ic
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

	private static (double, double) UbimVLTHrEq(double double_13, List<sIxD72bICfDobYfRM7ic> list_2, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20)
	{
		double num = 0.0035;
		double num2 = ((double_13 > 0.0) ? Math.Min(double_17 * double_13, double_16) : 0.0);
		double num3 = double_14 * double_15 * num2;
		double num4 = double_14 * double_15 * num2 * (double_16 / 2.0 - num2 / 2.0);
		double num5 = 0.0;
		double num6 = 0.0;
		foreach (sIxD72bICfDobYfRM7ic item in list_2)
		{
			double num7 = ((Math.Abs(double_13) >= 1E-06) ? (num * (double_13 - item.di) / double_13) : (0.0 - num));
			double val = double_18 * num7;
			val = Math.Max(0.0 - double_19, Math.Min(double_20, val));
			num5 += val * item.area;
			num6 += val * item.area * item.yi;
		}
		return ((num3 + num5) / 1000.0, Math.Abs(num4 + num6) / 1000000.0);
	}

	public static List<OqjZmobI9YtOmbvg3jEG> cXXmVCYrRfq(double double_13, double double_14, int int_5, int int_6, double double_15, double double_16, bool bool_3, double double_17, double double_18, double double_19, double double_20)
	{
		List<sIxD72bICfDobYfRM7ic> list = erymVUHVAKc(double_13, double_14, int_5, int_6, double_15, double_16, bool_3);
		double num = 0.85;
		double num2 = ((!bool_3) ? double_13 : double_14);
		double num3 = ((!bool_3) ? double_14 : double_13);
		List<OqjZmobI9YtOmbvg3jEG> list2 = new List<OqjZmobI9YtOmbvg3jEG>();
		double n = (double_17 * num3 * num2 + double_20 * (double)list.Count * list[0].area) / 1000.0;
		list2.Add(new OqjZmobI9YtOmbvg3jEG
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
			var (n2, m) = UbimVLTHrEq(num6, list, double_17, num3, num2, num, double_18, double_19, double_20);
			list2.Add(new OqjZmobI9YtOmbvg3jEG
			{
				N = n2,
				M = m
			});
			num6 -= num7;
		}
		double n3 = (0.0 - double_19) * (double)list.Count * list[0].area / 1000.0;
		list2.Add(new OqjZmobI9YtOmbvg3jEG
		{
			N = n3,
			M = 0.0
		});
		return list2;
	}

	private static double BWEmViBAYiL(List<OqjZmobI9YtOmbvg3jEG> list_2, double double_13)
	{
		if (list_2 == null || list_2.Count == 0)
		{
			return 0.0;
		}
		double num = list_2.Max((OqjZmobI9YtOmbvg3jEG p) => p.N);
		double num2 = list_2.Min((OqjZmobI9YtOmbvg3jEG p) => p.N);
		if (!(double_13 <= num + 0.001) || !(double_13 >= num2 - 0.001))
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
			if ((!(double_13 > n) && !(double_13 < n2)) || (!(double_13 < n) && double_13 <= n2))
			{
				if (Math.Abs(n - n2) >= 1E-06)
				{
					double val = m + (m2 - m) * (double_13 - n) / (n2 - n);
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

	public static double NnRmVeXM51j(List<OqjZmobI9YtOmbvg3jEG> list_2, List<OqjZmobI9YtOmbvg3jEG> list_3, double double_13, double double_14, double double_15, double double_16 = 1.5)
	{
		if (Math.Abs(double_14) >= 1E-06 || !(Math.Abs(double_15) < 1E-06) || !(Math.Abs(double_13) < 1E-06))
		{
			double num = list_2.Max((OqjZmobI9YtOmbvg3jEG p) => p.N);
			if (double_13 <= 0.0 || !(double_13 > num))
			{
				double num2 = 0.0;
				double num3 = 100.0;
				double num4 = BWEmViBAYiL(list_2, num3 * double_13);
				double num5 = BWEmViBAYiL(list_3, num3 * double_13);
				double num6 = 0.0;
				if (!(num4 <= 1E-06))
				{
					num6 += Math.Pow(num3 * double_14 / num4, double_16);
				}
				if (!(num5 <= 1E-06))
				{
					num6 += Math.Pow(num3 * double_15 / num5, double_16);
				}
				if (num6 > 1.0 || (num4 <= 1E-06 && !(num5 > 1E-06)))
				{
					for (int num7 = 0; num7 < 18; num7++)
					{
						double num8 = (num2 + num3) / 2.0;
						double num9 = num8 * double_13;
						if (num9 <= num)
						{
							double num10 = BWEmViBAYiL(list_2, num9);
							double num11 = BWEmViBAYiL(list_3, num9);
							if (num10 > 1E-06 || !(num11 <= 1E-06))
							{
								double num12 = 0.0;
								if (!(num10 <= 1E-06))
								{
									num12 += Math.Pow(num8 * double_14 / num10, double_16);
								}
								if (!(num11 <= 1E-06))
								{
									num12 += Math.Pow(num8 * double_15 / num11, double_16);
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

	public static (double, double, double, double, double) sZbmVlByIoJ(double double_13, double double_14, int int_5, int int_6, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, double double_23, double double_24, double double_25, double double_26, double double_27, double double_28, double double_29, List<OqjZmobI9YtOmbvg3jEG> list_2, List<OqjZmobI9YtOmbvg3jEG> list_3)
	{
		double num = Math.Abs(double_17);
		double num2 = Math.Abs(double_18);
		double num3 = Math.Abs(double_19);
		double num4 = 1.0;
		double num5 = num2;
		if (!(num <= 0.001))
		{
			double num6 = double_21 * double_20;
			double num7 = double_13 * Math.Pow(double_14, 3.0) / 12.0;
			double num8 = erymVUHVAKc(double_13, double_14, int_5, int_6, double_15, double_16, bool_3: true).Sum((sIxD72bICfDobYfRM7ic bar) => bar.area * bar.yi * bar.yi);
			double val = num2 * 1000000.0 / (num * 1000.0);
			double val2 = Math.Max(double_20 / 600.0, Math.Max(double_14 / 30.0, 10.0));
			double num9 = Math.Max(val, val2);
			double num10 = Math.Min(2.0, 1.0 + double_23);
			double num11 = Math.Max(0.15, Math.Min(1.5, num9 / double_14));
			double num12 = 0.15 / (num10 * (0.3 + num11));
			double num13 = 0.7;
			double num14 = num12 * double_29 * num7 + num13 * double_26 * num8;
			double num15 = 9.869604401089358 * num14 / (num6 * num6) / 1000.0;
			num4 = ((!(num >= num15)) ? Math.Max(1.0, 1.0 / (1.0 - num / num15)) : 10.0);
			num5 = num * num4 * num9 / 1000.0;
		}
		double num16 = 1.0;
		double num17 = num3;
		if (num > 0.001)
		{
			double num18 = double_22 * double_20;
			double num19 = double_14 * Math.Pow(double_13, 3.0) / 12.0;
			double num20 = erymVUHVAKc(double_13, double_14, int_5, int_6, double_15, double_16, bool_3: false).Sum((sIxD72bICfDobYfRM7ic bar) => bar.area * bar.yi * bar.yi);
			double val3 = num3 * 1000000.0 / (num * 1000.0);
			double val4 = Math.Max(double_20 / 600.0, Math.Max(double_13 / 30.0, 10.0));
			double num21 = Math.Max(val3, val4);
			double num22 = Math.Min(2.0, 1.0 + double_24);
			double num23 = Math.Max(0.15, Math.Min(1.5, num21 / double_13));
			double num24 = 0.15 / (num22 * (0.3 + num23));
			double num25 = 0.7;
			double num26 = num24 * double_29 * num19 + num25 * double_26 * num20;
			double num27 = 9.869604401089358 * num26 / (num18 * num18) / 1000.0;
			num16 = ((!(num >= num27)) ? Math.Max(1.0, 1.0 / (1.0 - num / num27)) : 10.0);
			num17 = num * num16 * num21 / 1000.0;
		}
		return (NnRmVeXM51j(list_2, list_3, num, num5, num17), num16, num4, num5, num17);
	}

	public List<MbuLglbIjb3CPFQ0KvUh> EQ7mVMoGNbN(double double_13, double double_14, double double_15, double double_16, List<double> list_2)
	{
		List<MbuLglbIjb3CPFQ0KvUh> list = new List<MbuLglbIjb3CPFQ0KvUh>();
		double coverColumns = CoverColumns;
		foreach (double item in list_2)
		{
			double num = coverColumns + item / 2.0;
			for (int i = 2; i <= 8; i++)
			{
				for (int j = 2; j <= 8; j++)
				{
					double num2 = ((i <= 1) ? 999.0 : ((double_13 - 2.0 * num) / (double)(i - 1)));
					double num3 = ((j <= 1) ? 999.0 : ((double_14 - 2.0 * num) / (double)(j - 1)));
					double num4 = ((i <= 1) ? 999.0 : (num2 - item));
					double num5 = ((j <= 1) ? 999.0 : (num3 - item));
					if ((i <= 1 || (!(num4 < 50.0) && !(num2 > 300.0))) && (j <= 1 || (!(num5 < 50.0) && !(num3 > 300.0))))
					{
						int num6 = 2 * (i + j) - 4;
						double num7 = Math.PI * item * item / 400.0;
						double num8 = (double)num6 * num7;
						double num9 = num8 / (double_13 * double_14 / 100.0);
						if (num9 >= double_15 / 100.0 && !(num9 > double_16 / 100.0))
						{
							list.Add(new MbuLglbIjb3CPFQ0KvUh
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
		return list;
	}

	private (double, double, string, double) cLumV9JxTO6(double double_13, double double_14, List<c3gPYrbIsRgp9ooBcGL5> list_2, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, double double_23, double double_24)
	{
		List<double> list_3 = UQ4xz7NfIE6(ColumnBarDiametersText, 16.0);
		List<MbuLglbIjb3CPFQ0KvUh> list = EQ7mVMoGNbN(double_13, double_14, MinRebarRatioColumns, MaxRebarRatioColumns, list_3);
		if (list.Count != 0)
		{
			double coverColumns = CoverColumns;
			foreach (MbuLglbIjb3CPFQ0KvUh item2 in list.OrderBy((MbuLglbIjb3CPFQ0KvUh cf) => cf.As))
			{
				List<OqjZmobI9YtOmbvg3jEG> list_4 = cXXmVCYrRfq(double_13, double_14, item2.nx, item2.ny, coverColumns, item2.d, bool_3: true, double_20, double_21, double_22, double_23);
				List<OqjZmobI9YtOmbvg3jEG> list_5 = cXXmVCYrRfq(double_13, double_14, item2.nx, item2.ny, coverColumns, item2.d, bool_3: false, double_20, double_21, double_22, double_23);
				double num = 99.0;
				foreach (c3gPYrbIsRgp9ooBcGL5 item3 in list_2)
				{
					double item = sZbmVlByIoJ(double_13, double_14, item2.nx, item2.ny, coverColumns, item2.d, item3.P, item3.Mx, item3.My, double_15, double_16, double_17, double_18, double_19, double_20, double_21, double_22, double_23, double_24, list_4, list_5).Item1;
					if (!(item >= num))
					{
						num = item;
					}
					if (!(num >= TargetFsColumns))
					{
						break;
					}
				}
				if (num >= TargetFsColumns)
				{
					return (item2.As, item2.mu, item2.name, num);
				}
			}
			return (999.0, 999.0, "OverLimit", 0.0);
		}
		return (999.0, 999.0, "OverLimit", 0.0);
	}

	private void j7NmVxZY9nu(double double_13, double double_14, string string_17, List<double> list_2, List<double> list_3, out double double_15, out double double_16)
	{
		double_15 = double_13;
		double_16 = double_14;
		double num = ((list_2.Count <= 0) ? 220.0 : list_2.First());
		double num2 = ((list_3.Count <= 0) ? 220.0 : list_3.First());
		if (!(string_17 == "increase"))
		{
			if (!(string_17 == "decrease"))
			{
				return;
			}
			if (double_13 > num || !(double_14 <= num2))
			{
				if (double_13 != num)
				{
					if (double_14 != num2)
					{
						if (double_13 < double_14)
						{
							double_16 = K3fxzOuaWHu(double_14, list_3, "decrease");
						}
						else
						{
							double_15 = K3fxzOuaWHu(double_13, list_2, "decrease");
						}
					}
					else
					{
						double val = K3fxzOuaWHu(double_13, list_2, "decrease");
						double_15 = Math.Max(num, val);
					}
				}
				else
				{
					double val2 = K3fxzOuaWHu(double_14, list_3, "decrease");
					double_16 = Math.Max(num2, val2);
				}
			}
			else
			{
				double_15 = num;
				double_16 = num2;
			}
		}
		else if (double_13 >= num)
		{
			if (double_14 >= num2)
			{
				if (double_13 < double_14)
				{
					double_16 = K3fxzOuaWHu(double_14, list_3, "increase");
				}
				else
				{
					double_15 = K3fxzOuaWHu(double_13, list_2, "increase");
				}
			}
			else
			{
				double_16 = num2;
			}
		}
		else
		{
			double_15 = num;
		}
	}

	private List<List<qd0QA6bfg6a6rdYYZt28>> SIimVmfcKLc(List<qd0QA6bfg6a6rdYYZt28> list_2)
	{
		List<List<qd0QA6bfg6a6rdYYZt28>> list = new List<List<qd0QA6bfg6a6rdYYZt28>>();
		foreach (qd0QA6bfg6a6rdYYZt28 item in from c in list_2
			orderby c.X, c.Y, c.ZMid
			select c)
		{
			List<qd0QA6bfg6a6rdYYZt28> list2 = null;
			foreach (List<qd0QA6bfg6a6rdYYZt28> item2 in list)
			{
				if (Math.Abs(item2[0].X - item.X) < 0.3 && !(Math.Abs(item2[0].Y - item.Y) >= 0.3))
				{
					list2 = item2;
					break;
				}
			}
			if (list2 == null)
			{
				list.Add(new List<qd0QA6bfg6a6rdYYZt28> { item });
			}
			else
			{
				list2.Add(item);
			}
		}
		foreach (List<qd0QA6bfg6a6rdYYZt28> item3 in list)
		{
			item3.Sort((qd0QA6bfg6a6rdYYZt28 a, qd0QA6bfg6a6rdYYZt28 b) => a.ZMid.CompareTo(b.ZMid));
		}
		return list;
	}

	private static double GZDmVjWVRjr(double double_13, List<double> list_2)
	{
		if (list_2 == null || list_2.Count == 0)
		{
			return double_13;
		}
		foreach (double item in list_2)
		{
			if (!(item < double_13 - 1E-06))
			{
				return item;
			}
		}
		return double_13;
	}

	private void qk2mVNgWJ4Y(List<List<qd0QA6bfg6a6rdYYZt28>> list_2, Dictionary<string, (double, double, double, string, double, double, double)> dictionary_0, List<double> list_3, List<double> list_4)
	{
		int num = Math.Max(1, ColumnChangeEveryNStories);
		foreach (List<qd0QA6bfg6a6rdYYZt28> item in list_2)
		{
			int count = item.Count;
			if (count == 0)
			{
				continue;
			}
			(double, double)[] array = new (double, double)[count];
			(double, double)[] array2 = new (double, double)[count];
			for (int i = 0; i < count; i++)
			{
				Of4xz1cw5C4(item[i].SectionName, out var double_, out var double_2);
				array2[i] = (double_, double_2);
				array[i] = ((!dictionary_0.TryGetValue(item[i].Name, out var value)) ? (double_, double_2) : (value.Item1, value.Item2));
			}
			(double, double)[] array3 = new (double, double)[count];
			array3[count - 1] = array[count - 1];
			for (int num2 = count - 2; num2 >= 0; num2--)
			{
				array3[num2] = (Math.Max(array[num2].Item1, array3[num2 + 1].Item1), Math.Max(array[num2].Item2, array3[num2 + 1].Item2));
			}
			(double, double)[] array4 = new (double, double)[count];
			array4[0] = array3[0];
			int num3 = 0;
			for (int j = 1; j < count; j++)
			{
				(double, double) tuple = array4[j - 1];
				if (j - num3 < num || (array3[j].Item1 == tuple.Item1 && array3[j].Item2 == tuple.Item2))
				{
					array4[j] = tuple;
					continue;
				}
				double double_3 = Math.Max(array3[j].Item1, tuple.Item1 - 100.0);
				double double_4 = Math.Max(array3[j].Item2, tuple.Item2 - 100.0);
				double_3 = Math.Min(GZDmVjWVRjr(double_3, list_3), tuple.Item1);
				double_4 = Math.Min(GZDmVjWVRjr(double_4, list_4), tuple.Item2);
				double_3 = Math.Max(double_3, array3[j].Item1);
				double_4 = Math.Max(double_4, array3[j].Item2);
				array4[j] = (double_3, double_4);
				if (double_3 != tuple.Item1 || double_4 != tuple.Item2)
				{
					num3 = j;
				}
			}
			for (int k = 0; k < count; k++)
			{
				(double, double) tuple2 = array4[k];
				if (tuple2.Item1 != array2[k].Item1 || tuple2.Item2 != array2[k].Item2)
				{
					if (!dictionary_0.TryGetValue(item[k].Name, out var value2))
					{
						dictionary_0[item[k].Name] = (tuple2.Item1, tuple2.Item2, 0.0, "StackSync", 0.0, array2[k].Item1, array2[k].Item2);
					}
					else
					{
						dictionary_0[item[k].Name] = (tuple2.Item1, tuple2.Item2, value2.Item3, value2.Item4, value2.Item5, array2[k].Item1, array2[k].Item2);
					}
				}
				else
				{
					dictionary_0.Remove(item[k].Name);
				}
			}
		}
	}

	private Dictionary<string, double> qrimVcCLJcm()
	{
		Dictionary<string, double> dictionary = new Dictionary<string, double>();
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			gCHmVSgxtuU.FrameObj.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] array = MyName;
				foreach (string name in array)
				{
					string Point = "";
					string Point2 = "";
					gCHmVSgxtuU.FrameObj.GetPoints(name, ref Point, ref Point2);
					double X = 0.0;
					double Y = 0.0;
					double Z = 0.0;
					double X2 = 0.0;
					double Y2 = 0.0;
					double Z2 = 0.0;
					gCHmVSgxtuU.PointObj.GetCoordCartesian(Point, ref X, ref Y, ref Z);
					gCHmVSgxtuU.PointObj.GetCoordCartesian(Point2, ref X2, ref Y2, ref Z2);
					if (!(Math.Abs(Z - Z2) >= 0.1))
					{
						continue;
					}
					string PropName = "";
					string SAuto = "";
					gCHmVSgxtuU.FrameObj.GetSection(name, ref PropName, ref SAuto);
					if (string.IsNullOrEmpty(PropName))
					{
						continue;
					}
					Of4xz1cw5C4(PropName, out var double_, out var double_2);
					double num = Math.Min(double_, double_2);
					string[] array2 = new string[2] { Point, Point2 };
					foreach (string key in array2)
					{
						if (!dictionary.TryGetValue(key, out var value))
						{
							dictionary[key] = num;
						}
						else
						{
							dictionary[key] = Math.Min(value, num);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log("Loi doc be rong cot tai node: " + ex.Message);
		}
		return dictionary;
	}

	private static Dictionary<(double, double), (double, double)> xc4mVTwUVQV(List<(double, double, double)> list_2, int int_5)
	{
		List<LpsmAbbfCdpU8Ehqssp9> list = list_2.GroupBy(((double b, double h, double len) x) => (b: x.b, h: x.h)).Select((IGrouping<(double b, double h), (double b, double h, double len)> gr) => new LpsmAbbfCdpU8Ehqssp9
		{
			B = gr.Key.b,
			H = gr.Key.h,
			Members = gr.ToList()
		}).ToList();
		while (list.Count > int_5)
		{
			double num = double.MaxValue;
			int num2 = -1;
			int index = -1;
			for (int num3 = 0; num3 < list.Count; num3++)
			{
				for (int num4 = num3 + 1; num4 < list.Count; num4++)
				{
					double num5 = Math.Max(list[num3].B, list[num4].B);
					double num6 = Math.Max(list[num3].H, list[num4].H);
					double num7 = 0.0;
					foreach (var member in list[num3].Members)
					{
						num7 += (num5 * num6 - member.b * member.h) * member.len;
					}
					foreach (var member2 in list[num4].Members)
					{
						num7 += (num5 * num6 - member2.b * member2.h) * member2.len;
					}
					if (!(num7 >= num))
					{
						num = num7;
						num2 = num3;
						index = num4;
					}
				}
			}
			if (num2 < 0)
			{
				break;
			}
			list[num2].B = Math.Max(list[num2].B, list[index].B);
			list[num2].H = Math.Max(list[num2].H, list[index].H);
			list[num2].Members.AddRange(list[index].Members);
			list.RemoveAt(index);
		}
		Dictionary<(double, double), (double, double)> dictionary = new Dictionary<(double, double), (double, double)>();
		foreach (LpsmAbbfCdpU8Ehqssp9 item in list)
		{
			foreach (var member3 in item.Members)
			{
				dictionary[(member3.b, member3.h)] = (item.B, item.H);
			}
		}
		return dictionary;
	}

	private void bLbmV3C3g6N(List<RbS2Uvbf8CcCcvVFuSYM> list_2, int int_5, HashSet<string> hashSet_0, string string_17)
	{
		List<(double, double, double)> list = new List<(double, double, double)>();
		foreach (RbS2Uvbf8CcCcvVFuSYM item in list_2)
		{
			foreach (HivDcjbfGdkeNJe5FAfu item2 in item.Items)
			{
				Of4xz1cw5C4(item2.SectionName, out var double_, out var double_2);
				list.Add((double_, double_2, item2.Length));
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		int num = list.GroupBy(((double b, double h, double len) x) => (b: x.b, h: x.h)).Count();
		if (num > int_5)
		{
			Log($"Chuan hoa dam: {num} loai tiet dien > gioi han {int_5}. Gom nhom (chi snap LEN de giu an toan)...");
			Dictionary<(double, double), (double, double)> dictionary = xc4mVTwUVQV(list, int_5);
			if (gCHmVSgxtuU.GetModelIsLocked())
			{
				gCHmVSgxtuU.SetModelIsLocked(Lockit: false);
			}
			int num2 = 0;
			foreach (RbS2Uvbf8CcCcvVFuSYM item3 in list_2)
			{
				foreach (HivDcjbfGdkeNJe5FAfu item4 in item3.Items)
				{
					Of4xz1cw5C4(item4.SectionName, out var double_3, out var double_4);
					if (dictionary.TryGetValue((double_3, double_4), out var value) && (value.Item1 != double_3 || value.Item2 != double_4))
					{
						string text = $"D{(int)value.Item1}x{(int)value.Item2}";
						if (!hashSet_0.Contains(text))
						{
							gCHmVSgxtuU.PropFrame.SetRectangle(text, string_17, value.Item2 / 1000.0, value.Item1 / 1000.0);
							hashSet_0.Add(text);
						}
						gCHmVSgxtuU.FrameObj.SetSection(item4.Name, text);
						item4.SectionName = text;
						num2++;
					}
				}
			}
			Log($"Chuan hoa dam hoan tat: gom ve {int_5} loai, cap nhat {num2} thanh dam. (Bao cao cuoi se tinh lai voi tiet dien da chuan hoa.)");
			{
				foreach (RbS2Uvbf8CcCcvVFuSYM item5 in list_2)
				{
					for (int num3 = 1; num3 < item5.Items.Count; num3++)
					{
						Of4xz1cw5C4(item5.Items[num3 - 1].SectionName, out var double_5, out var double_6);
						Of4xz1cw5C4(item5.Items[num3].SectionName, out double_5, out var double_7);
						if (!(Math.Abs(double_7 - double_6) <= MaxBeamHStep + 1E-06))
						{
							Log($"  ! Sau chuan hoa, tuyen {item5.GroupLabel} ({item5.Storey}) chenh h = {Math.Abs(double_7 - double_6):F0}mm > {MaxBeamHStep:F0}mm giua {item5.Items[num3 - 1].Name} va {item5.Items[num3].Name}.");
						}
					}
				}
				return;
			}
		}
		Log($"Chuan hoa dam: dang dung {num} loai tiet dien (<= gioi han {int_5}). Khong can gom.");
	}

	private void CKQmVZKuVP2(List<qd0QA6bfg6a6rdYYZt28> list_2, List<List<qd0QA6bfg6a6rdYYZt28>> list_3, int int_5, HashSet<string> hashSet_0, string string_17)
	{
		List<(double, double, double)> list = new List<(double, double, double)>();
		foreach (qd0QA6bfg6a6rdYYZt28 item in list_2)
		{
			Of4xz1cw5C4(item.SectionName, out var double_, out var double_2);
			list.Add((double_, double_2, item.Length));
		}
		if (list.Count == 0)
		{
			return;
		}
		int num = list.GroupBy(((double b, double h, double len) x) => (b: x.b, h: x.h)).Count();
		if (num > int_5)
		{
			Log($"Chuan hoa cot: {num} loai tiet dien > gioi han {int_5}. Gom nhom...");
			Dictionary<(double, double), (double, double)> dictionary = xc4mVTwUVQV(list, int_5);
			List<(double, double)> list2 = dictionary.Values.Distinct().ToList();
			if (gCHmVSgxtuU.GetModelIsLocked())
			{
				gCHmVSgxtuU.SetModelIsLocked(Lockit: false);
			}
			int num2 = 0;
			int num3 = 0;
			foreach (List<qd0QA6bfg6a6rdYYZt28> item2 in list_3)
			{
				(double, double) tuple = (0.0, 0.0);
				for (int num4 = item2.Count - 1; num4 >= 0; num4--)
				{
					qd0QA6bfg6a6rdYYZt28 qd0QA6bfg6a6rdYYZt29 = item2[num4];
					Of4xz1cw5C4(qd0QA6bfg6a6rdYYZt29.SectionName, out var double_3, out var double_4);
					if (!dictionary.TryGetValue((double_3, double_4), out var value))
					{
						value = (double_3, double_4);
					}
					double num5 = Math.Max(value.Item1, tuple.Item1);
					double num6 = Math.Max(value.Item2, tuple.Item2);
					(double, double) tuple2 = (num5, num6);
					double num7 = double.MaxValue;
					foreach (var item3 in list2)
					{
						if (item3.Item1 >= num5 - 1E-06 && item3.Item2 >= num6 - 1E-06 && item3.Item1 * item3.Item2 < num7)
						{
							num7 = item3.Item1 * item3.Item2;
							tuple2 = item3;
						}
					}
					if (tuple2.Item1 != double_3 || tuple2.Item2 != double_4)
					{
						if (!(tuple2.Item1 <= double_3) || tuple2.Item2 > double_4)
						{
							num3++;
						}
						string text = $"C{(int)tuple2.Item1}x{(int)tuple2.Item2}";
						if (!hashSet_0.Contains(text))
						{
							gCHmVSgxtuU.PropFrame.SetRectangle(text, string_17, tuple2.Item2 / 1000.0, tuple2.Item1 / 1000.0);
							hashSet_0.Add(text);
						}
						gCHmVSgxtuU.FrameObj.SetSection(qd0QA6bfg6a6rdYYZt29.Name, text);
						qd0QA6bfg6a6rdYYZt29.SectionName = text;
						num2++;
					}
					tuple = tuple2;
				}
			}
			Log($"Chuan hoa cot hoan tat: cap nhat {num2} thanh cot theo {list2.Count} loai tiet dien, trong do {num3} cot bi day LEN do gom loai. " + "(Tang so loai TD cot max neu muon giu tiet dien nho hon. Bao cao cuoi se tinh lai voi tiet dien da chuan hoa.)");
		}
		else
		{
			Log($"Chuan hoa cot: dang dung {num} loai tiet dien (<= gioi han {int_5}). Khong can gom.");
		}
	}

	private static void RaemVPZZkSQ(object object_1)
	{
		try
		{
			if (object_1 != null && Marshal.IsComObject(object_1))
			{
				Marshal.FinalReleaseComObject(object_1);
			}
		}
		catch
		{
		}
	}

	private double SEJmVRr6a3f(double double_13, double double_14)
	{
		double num = Math.PI * double_14 * double_14 / 400.0;
		int num2;
		if (double_13 > 220.0)
		{
			num2 = ((!(double_13 <= 300.0)) ? 5 : 4);
		}
		else
		{
			num2 = 3;
		}
		double num3 = Math.Max(Math.Max(25.0, MinRebarClearSpacing), double_14);
		while (num2 > 2 && (double_13 - 2.0 * CoverBeams - (double)num2 * double_14) / (double)(num2 - 1) < num3)
		{
			num2--;
		}
		int num4 = ((MaxBeamRebarLayers >= 2) ? Math.Max(0, num2 - 2) : 0);
		return (double)(num2 + num4) * num;
	}

	private double MadmVJI1mPy(List<(double, double, double)> list_2)
	{
		List<double> list = UQ4xz7NfIE6(BeamBarDiametersText, 16.0);
		if (list_2.Count != 0)
		{
			foreach (double item in list)
			{
				bool flag = true;
				foreach (var item2 in list_2)
				{
					if (!(SEJmVRr6a3f(item2.Item1, item) + 1E-06 >= item2.Item3))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					return item;
				}
			}
			return list.Max();
		}
		return list[0];
	}

	private (double, double, string) WgxmVDhQCqL(double double_13, double double_14, double double_15, double double_16, int int_5)
	{
		double num = Math.PI * double_16 * double_16 / 400.0;
		int num2;
		if (double_13 > 220.0)
		{
			num2 = ((double_13 > 300.0) ? 5 : 4);
		}
		else
		{
			num2 = 3;
		}
		double num3 = Math.Max(Math.Max(25.0, MinRebarClearSpacing), double_16);
		while (num2 > 2 && (double_13 - 2.0 * CoverBeams - (double)num2 * double_16) / (double)(num2 - 1) < num3)
		{
			num2--;
		}
		int num4 = ((MaxBeamRebarLayers >= 2) ? Math.Max(0, num2 - 2) : 0);
		int i;
		for (i = int_5; !((double)i * num + 1E-09 >= double_15) && i < num2 + num4; i++)
		{
		}
		if ((double)i * num + 1E-09 >= double_15)
		{
			int num5 = Math.Min(i, num2);
			int num6 = i - num5;
			string text = $"{int_5}d{(int)double_16}S";
			int num7 = num5 - int_5;
			if (num7 > 0)
			{
				text += $"+{num7}d{(int)double_16}";
			}
			if (num6 > 0)
			{
				text += $"+{num6}d{(int)double_16}";
			}
			double num8 = (double)i * num;
			double num9 = double_14 - CoverBeams - double_16 / 2.0;
			double item = num8 / (double_13 * num9 / 100.0);
			return (num8, item, text);
		}
		return (999.0, 999.0, "OverLimit");
	}

	private void C4smVb2u7jE(List<RbS2Uvbf8CcCcvVFuSYM> list_2, List<string> list_3, Dictionary<string, string> dictionary_0, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19)
	{
		try
		{
			List<USixsabIRTPyG3GcekOy> MJYbSnOapvL = new List<USixsabIRTPyG3GcekOy>();
			foreach (RbS2Uvbf8CcCcvVFuSYM item12 in list_2)
			{
				List<l55XgEbfid7AAnEP7W8T> list = new List<l55XgEbfid7AAnEP7W8T>();
				foreach (HivDcjbfGdkeNJe5FAfu item13 in item12.Items)
				{
					Of4xz1cw5C4(item13.SectionName, out var double_20, out var double_21);
					BeamForces beamForces = SnWxz8IyhgA(item13.Name, list_3);
					if (beamForces.Left.Count == 0 || beamForces.Span.Count == 0 || beamForces.Right.Count == 0)
					{
						continue;
					}
					l55XgEbfid7AAnEP7W8T l55XgEbfid7AAnEP7W8T2 = new l55XgEbfid7AAnEP7W8T
					{
						B = item13,
						I9tbfeJLrUt = double_20,
						XyrbfleZqkt = double_21
					};
					l55XgEbfid7AAnEP7W8T2.xItbfMm7nHU = beamForces.Left.Max(((double M, double Q) f) => Math.Abs(f.M));
					l55XgEbfid7AAnEP7W8T2.YRhbf9xmqrL = beamForces.Span.Max(((double M, double Q) f) => Math.Abs(f.M));
					l55XgEbfid7AAnEP7W8T2.RHubfx9ffvv = beamForces.Right.Max(((double M, double Q) f) => Math.Abs(f.M));
					l55XgEbfid7AAnEP7W8T2.TuebfmjxMFK = Math.Max(beamForces.Left.Max(((double M, double Q) f) => Math.Abs(f.Q)), beamForces.Right.Max(((double M, double Q) f) => Math.Abs(f.Q)));
					l55XgEbfid7AAnEP7W8T2.fBAbfPFfo2s = sK6xzEPOdFH(double_20 / 1000.0, double_21 / 1000.0, l55XgEbfid7AAnEP7W8T2.xItbfMm7nHU, double_18, double_13, CoverBeams, double_17);
					l55XgEbfid7AAnEP7W8T2.a1cbfRYUc8e = sK6xzEPOdFH(double_20 / 1000.0, double_21 / 1000.0, l55XgEbfid7AAnEP7W8T2.YRhbf9xmqrL, double_18, double_13, CoverBeams, double_17);
					l55XgEbfid7AAnEP7W8T2.TCPbfJkSHVN = sK6xzEPOdFH(double_20 / 1000.0, double_21 / 1000.0, l55XgEbfid7AAnEP7W8T2.RHubfx9ffvv, double_18, double_13, CoverBeams, double_17);
					l55XgEbfid7AAnEP7W8T2.fDobfBL4Rch = !(l55XgEbfid7AAnEP7W8T2.fBAbfPFfo2s >= 900.0) && l55XgEbfid7AAnEP7W8T2.a1cbfRYUc8e < 900.0 && l55XgEbfid7AAnEP7W8T2.TCPbfJkSHVN < 900.0;
					if (l55XgEbfid7AAnEP7W8T2.fDobfBL4Rch)
					{
						l55XgEbfid7AAnEP7W8T2.vhCbfjZlw8M = l55XgEbfid7AAnEP7W8T2.xItbfMm7nHU / 1.15;
						l55XgEbfid7AAnEP7W8T2.eycbfNGYOIc = l55XgEbfid7AAnEP7W8T2.vhCbfjZlw8M * 0.75;
						l55XgEbfid7AAnEP7W8T2.AH4bfc6BjRS = l55XgEbfid7AAnEP7W8T2.YRhbf9xmqrL / 1.15;
						l55XgEbfid7AAnEP7W8T2.pDNbfThvIOd = l55XgEbfid7AAnEP7W8T2.AH4bfc6BjRS * 0.75;
						l55XgEbfid7AAnEP7W8T2.IfVbf30rBv9 = l55XgEbfid7AAnEP7W8T2.RHubfx9ffvv / 1.15;
						l55XgEbfid7AAnEP7W8T2.TRubfZy21cP = l55XgEbfid7AAnEP7W8T2.IfVbf30rBv9 * 0.75;
						if (!string.IsNullOrEmpty(SelectedSlsTotalCombo))
						{
							(l55XgEbfid7AAnEP7W8T2.vhCbfjZlw8M, l55XgEbfid7AAnEP7W8T2.AH4bfc6BjRS, l55XgEbfid7AAnEP7W8T2.IfVbf30rBv9) = PXBxz5qVNLU(item13.Name, SelectedSlsTotalCombo);
						}
						if (!string.IsNullOrEmpty(SelectedSlsLongCombo))
						{
							(l55XgEbfid7AAnEP7W8T2.eycbfNGYOIc, l55XgEbfid7AAnEP7W8T2.pDNbfThvIOd, l55XgEbfid7AAnEP7W8T2.TRubfZy21cP) = PXBxz5qVNLU(item13.Name, SelectedSlsLongCombo);
						}
						l55XgEbfid7AAnEP7W8T2.uvAbfD2Dgfp = oFMmVHMOxxk(double_20, double_21, l55XgEbfid7AAnEP7W8T2.fBAbfPFfo2s, 0.0, l55XgEbfid7AAnEP7W8T2.vhCbfjZlw8M, l55XgEbfid7AAnEP7W8T2.eycbfNGYOIc, double_15, double_16, double_17, double_14, double_19, item13.Length);
						l55XgEbfid7AAnEP7W8T2.LLsbfb39tyU = oFMmVHMOxxk(double_20, double_21, l55XgEbfid7AAnEP7W8T2.a1cbfRYUc8e, 0.0, l55XgEbfid7AAnEP7W8T2.AH4bfc6BjRS, l55XgEbfid7AAnEP7W8T2.pDNbfThvIOd, double_15, double_16, double_17, double_14, double_19, item13.Length);
						l55XgEbfid7AAnEP7W8T2.lVDbfvOFx7p = oFMmVHMOxxk(double_20, double_21, l55XgEbfid7AAnEP7W8T2.TCPbfJkSHVN, 0.0, l55XgEbfid7AAnEP7W8T2.IfVbf30rBv9, l55XgEbfid7AAnEP7W8T2.TRubfZy21cP, double_15, double_16, double_17, double_14, double_19, item13.Length);
					}
					list.Add(l55XgEbfid7AAnEP7W8T2);
				}
				List<(double, double, double)> list2 = new List<(double, double, double)>();
				foreach (l55XgEbfid7AAnEP7W8T item14 in list)
				{
					if (item14.fDobfBL4Rch)
					{
						list2.Add((item14.I9tbfeJLrUt, item14.XyrbfleZqkt, item14.uvAbfD2Dgfp));
						list2.Add((item14.I9tbfeJLrUt, item14.XyrbfleZqkt, item14.LLsbfb39tyU));
						list2.Add((item14.I9tbfeJLrUt, item14.XyrbfleZqkt, item14.lVDbfvOFx7p));
					}
				}
				double num = MadmVJI1mPy(list2);
				if (list.Count > 1)
				{
					Log($"Tuyen {item12.GroupLabel} ({item12.Storey}): thep chay suot 2d{(int)num} tren + 2d{(int)num} duoi, tang cuong cuc bo cung duong kinh.");
				}
				foreach (l55XgEbfid7AAnEP7W8T item15 in list)
				{
					HivDcjbfGdkeNJe5FAfu b = item15.B;
					double i9tbfeJLrUt = item15.I9tbfeJLrUt;
					double xyrbfleZqkt = item15.XyrbfleZqkt;
					double xItbfMm7nHU = item15.xItbfMm7nHU;
					double yRhbf9xmqrL = item15.YRhbf9xmqrL;
					double rHubfx9ffvv = item15.RHubfx9ffvv;
					double tuebfmjxMFK = item15.TuebfmjxMFK;
					(double, string) tuple3 = AL1xzYy6aSX(i9tbfeJLrUt / 1000.0, xyrbfleZqkt / 1000.0, tuebfmjxMFK, MaterialPropertyTables.yBfjIkkTI0I(SelectedStirrupRebar).Rsw, double_13, MaterialPropertyTables.GetConcrete(SelectedConcrete).Rbt);
					double item = tuple3.Item1;
					string item2 = tuple3.Item2;
					string text = ((!dictionary_0.ContainsKey(b.Name)) ? b.SectionName : dictionary_0[b.Name]);
					string text2 = "";
					if (!(text == b.SectionName))
					{
						Of4xz1cw5C4(text, out var double_22, out var double_23);
						List<string> list3 = new List<string>();
						if (i9tbfeJLrUt != double_22)
						{
							list3.Add($"b ({double_22}->{i9tbfeJLrUt})");
						}
						if (xyrbfleZqkt != double_23)
						{
							list3.Add($"h ({double_23}->{xyrbfleZqkt})");
						}
						text2 = ((i9tbfeJLrUt <= double_22 && xyrbfleZqkt <= double_23) ? ("Giam " + string.Join(" & ", list3)) : ("Tang " + string.Join(" & ", list3)));
					}
					else
					{
						text2 = "Giu nguyen";
					}
					string rebarLeft = "OverLimit";
					string rebarSpan = "OverLimit";
					string rebarRight = "OverLimit";
					double muMax = 99.0;
					double crackShort = 0.0;
					double crackLong = 0.0;
					double deflection = 0.0;
					double deflectionLimit = 0.0;
					double num2 = 0.0;
					double num3 = 0.0;
					double num4 = 0.0;
					double num5 = 99.0;
					string thuyetMinhDetail = "";
					if (item15.fDobfBL4Rch)
					{
						double vhCbfjZlw8M = item15.vhCbfjZlw8M;
						double eycbfNGYOIc = item15.eycbfNGYOIc;
						double aH4bfc6BjRS = item15.AH4bfc6BjRS;
						double pDNbfThvIOd = item15.pDNbfThvIOd;
						double ifVbf30rBv = item15.IfVbf30rBv9;
						double tRubfZy21cP = item15.TRubfZy21cP;
						(double, double, string) tuple4 = WgxmVDhQCqL(i9tbfeJLrUt, xyrbfleZqkt, item15.uvAbfD2Dgfp, num, 2);
						double item3 = tuple4.Item1;
						double item4 = tuple4.Item2;
						string item5 = tuple4.Item3;
						(double, double, string) tuple5 = WgxmVDhQCqL(i9tbfeJLrUt, xyrbfleZqkt, item15.LLsbfb39tyU, num, 2);
						double item6 = tuple5.Item1;
						double item7 = tuple5.Item2;
						string item8 = tuple5.Item3;
						(double, double, string) tuple6 = WgxmVDhQCqL(i9tbfeJLrUt, xyrbfleZqkt, item15.lVDbfvOFx7p, num, 2);
						double item9 = tuple6.Item1;
						double item10 = tuple6.Item2;
						string item11 = tuple6.Item3;
						rebarLeft = item5;
						rebarSpan = item8;
						rebarRight = item11;
						muMax = Math.Max(item4, Math.Max(item7, item10)) * 100.0;
						if (item5 != "OverLimit" && item8 != "OverLimit" && item11 != "OverLimit")
						{
							double double_24 = PmgxzAkwi0d(item5);
							double double_25 = PmgxzAkwi0d(item8);
							double double_26 = PmgxzAkwi0d(item11);
							RqhyZIb2iw6Efq1cXqGL rqhyZIb2iw6Efq1cXqGL = P3nxztTORne(i9tbfeJLrUt, xyrbfleZqkt, item3, 0.0, vhCbfjZlw8M, eycbfNGYOIc, double_15, double_16, double_17, double_14, double_19, double_24, CoverBeams);
							RqhyZIb2iw6Efq1cXqGL rqhyZIb2iw6Efq1cXqGL2 = P3nxztTORne(i9tbfeJLrUt, xyrbfleZqkt, item6, 0.0, aH4bfc6BjRS, pDNbfThvIOd, double_15, double_16, double_17, double_14, double_19, double_25, CoverBeams);
							RqhyZIb2iw6Efq1cXqGL rqhyZIb2iw6Efq1cXqGL3 = P3nxztTORne(i9tbfeJLrUt, xyrbfleZqkt, item9, 0.0, ifVbf30rBv, tRubfZy21cP, double_15, double_16, double_17, double_14, double_19, double_26, CoverBeams);
							crackShort = Math.Max(rqhyZIb2iw6Efq1cXqGL.CrackShort, Math.Max(rqhyZIb2iw6Efq1cXqGL2.CrackShort, rqhyZIb2iw6Efq1cXqGL3.CrackShort));
							crackLong = Math.Max(rqhyZIb2iw6Efq1cXqGL.CrackLong, Math.Max(rqhyZIb2iw6Efq1cXqGL2.CrackLong, rqhyZIb2iw6Efq1cXqGL3.CrackLong));
							Uf0TBmb2uBe4JKROsF03 uf0TBmb2uBe4JKROsF = Wp1mVnuZIye(i9tbfeJLrUt, xyrbfleZqkt, item6, aH4bfc6BjRS, pDNbfThvIOd, double_16, double_17, double_15, double_19, b.Length, CoverBeams);
							deflection = uf0TBmb2uBe4JKROsF.FTotal;
							deflectionLimit = uf0TBmb2uBe4JKROsF.FLimit;
							crqg6db0p3PjoXYTHR33 crqg6db0p3PjoXYTHR34 = ISRxz4XCbld(i9tbfeJLrUt, xyrbfleZqkt, item3, double_18, double_13, double_17);
							crqg6db0p3PjoXYTHR33 crqg6db0p3PjoXYTHR35 = ISRxz4XCbld(i9tbfeJLrUt, xyrbfleZqkt, item6, double_18, double_13, double_17);
							crqg6db0p3PjoXYTHR33 crqg6db0p3PjoXYTHR36 = ISRxz4XCbld(i9tbfeJLrUt, xyrbfleZqkt, item9, double_18, double_13, double_17);
							num2 = crqg6db0p3PjoXYTHR34.Mgh;
							num3 = crqg6db0p3PjoXYTHR35.Mgh;
							num4 = crqg6db0p3PjoXYTHR36.Mgh;
							double val = ((xItbfMm7nHU <= 0.1) ? 99.0 : (num2 / xItbfMm7nHU));
							double val2 = ((yRhbf9xmqrL <= 0.1) ? 99.0 : (num3 / yRhbf9xmqrL));
							double val3 = ((rHubfx9ffvv <= 0.1) ? 99.0 : (num4 / rHubfx9ffvv));
							num5 = Math.Min(val, Math.Min(val2, val3));
							if (!(num5 <= 99.0))
							{
								num5 = 99.0;
							}
							thuyetMinhDetail = DgtmVBrq1i3(b, item12, text, i9tbfeJLrUt, xyrbfleZqkt, double_13, double_14, double_15, double_16, double_17, double_18, double_19, xItbfMm7nHU, yRhbf9xmqrL, rHubfx9ffvv, tuebfmjxMFK, item5, item8, item11, item3, item6, item9, item4, item7, item10, item, item2, rqhyZIb2iw6Efq1cXqGL, rqhyZIb2iw6Efq1cXqGL2, rqhyZIb2iw6Efq1cXqGL3, uf0TBmb2uBe4JKROsF, crqg6db0p3PjoXYTHR34, crqg6db0p3PjoXYTHR35, crqg6db0p3PjoXYTHR36, num5, text2);
						}
					}
					MJYbSnOapvL.Add(new USixsabIRTPyG3GcekOy
					{
						Name = b.Name,
						Label = b.Label,
						Storey = b.Storey,
						GroupLabel = item12.GroupLabel,
						BeamType = ((!b.IsMain) ? "Phu" : "Chinh"),
						InitSec = text,
						FinalSec = b.SectionName,
						MLeft = xItbfMm7nHU,
						MSpan = yRhbf9xmqrL,
						MRight = rHubfx9ffvv,
						RebarLeft = rebarLeft,
						RebarSpan = rebarSpan,
						RebarRight = rebarRight,
						MuMax = muMax,
						Shear = tuebfmjxMFK,
						Stirrup = item2,
						CrackShort = crackShort,
						CrackLong = crackLong,
						Deflection = deflection,
						DeflectionLimit = deflectionLimit,
						MghLeft = num2,
						MghSpan = num3,
						MghRight = num4,
						FsMin = num5,
						Status = text2,
						ThuyetMinhDetail = thuyetMinhDetail
					});
				}
			}
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				BeamResults.Clear();
				foreach (USixsabIRTPyG3GcekOy item16 in MJYbSnOapvL)
				{
					BeamResults.Add(item16);
				}
			}));
			string text3 = ((!string.IsNullOrEmpty(ExportPath)) ? ExportPath : Path.GetDirectoryName(gCHmVSgxtuU.GetModelFilename()));
			if (!Directory.Exists(text3))
			{
				Directory.CreateDirectory(text3);
			}
			string text4 = Path.Combine(text3, "BaoCao_ToiUu_Dam_ETABS.xlsx");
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
				val7.Cells[1, 1] = "THUYET MINH TINH TOAN & TOI UU HOA TIET DIEN DAM (ETABS)";
				val7.Range["A1", "Y1"].Merge();
				val7.Range["A1", "Y1"].Font.Name = "Segoe UI";
				val7.Range["A1", "Y1"].Font.Size = 16;
				val7.Range["A1", "Y1"].Font.Bold = true;
				val7.Range["A1", "Y1"].Font.Color = 6108699;
				val7.Range["A1", "Y1"].HorizontalAlignment = -4108;
				val7.Cells[3, 1] = "Tieu chuan thiet ke:";
				val7.Cells[3, 2] = "TCVN 5574:2018";
				val7.Cells[4, 1] = "Vat lieu Be tong:";
				val7.Cells[4, 2] = $"{SelectedConcrete} (Rb = {double_13:F1} MPa, RbtSer = {double_15:F2} MPa, Rbn = {double_14:F1} MPa)";
				val7.Cells[5, 1] = "Thep chu doc:";
				val7.Cells[5, 2] = $"{SelectedLongitudinalRebar} (Rs = {double_18:F0} MPa, Es = {double_17:F0} MPa)";
				val7.Cells[6, 1] = "Thep dai:";
				val7.Cells[6, 2] = $"{SelectedStirrupRebar} (Rsw = {MaterialPropertyTables.yBfjIkkTI0I(SelectedStirrupRebar).Rsw:F0} MPa)";
				for (int num6 = 3; num6 <= 6; num6++)
				{
					val7.Cells[num6, 1].Font.Name = "Segoe UI";
					val7.Cells[num6, 1].Font.Bold = true;
					val7.Cells[num6, 2].Font.Name = "Segoe UI";
				}
				string[] array = new string[25]
				{
					"STT", "ID Dam", "Tang", "Truc dinh vi", "Tiet dien dau (mm)", "Tiet dien toi uu (mm)", "Moment GoiT (kNm)", "Moment Nhip (kNm)", "Moment GoiP (kNm)", "Thep Goi Trai",
					"Thep Nhip", "Thep Goi Phai", "Mgh GoiT (kNm)", "Mgh Nhip (kNm)", "Mgh GoiP (kNm)", "He so an toan FS", "Ham luong mu max (%)", "Luc cat Q (kN)", "Cot dai thiet ke", "Nut ngan han acrc,S (mm)",
					"Nut dai han acrc,L (mm)", "Do vong f (mm)", "Do vong [f] (mm)", "Trang thai toi uu", "Loai dam"
				};
				for (int num7 = 1; num7 <= array.Length; num7++)
				{
					dynamic val8 = val7.Cells[8, num7];
					val8.Value = array[num7 - 1];
					val8.Font.Name = "Segoe UI";
					val8.Font.Bold = true;
					val8.Font.Color = 16777215;
					val8.Interior.Color = 6108699;
					val8.HorizontalAlignment = -4108;
					val8.VerticalAlignment = -4108;
				}
				int num8 = 9;
				int num9 = 1;
				foreach (USixsabIRTPyG3GcekOy item17 in MJYbSnOapvL)
				{
					val7.Cells[num8, 1] = num9++;
					val7.Cells[num8, 2] = item17.Label;
					val7.Cells[num8, 3] = item17.Storey;
					val7.Cells[num8, 4] = item17.GroupLabel;
					val7.Cells[num8, 5] = item17.InitSec;
					val7.Cells[num8, 6] = item17.FinalSec;
					val7.Cells[num8, 7] = item17.MLeft;
					val7.Cells[num8, 8] = item17.MSpan;
					val7.Cells[num8, 9] = item17.MRight;
					val7.Cells[num8, 10] = item17.RebarLeft;
					val7.Cells[num8, 11] = item17.RebarSpan;
					val7.Cells[num8, 12] = item17.RebarRight;
					val7.Cells[num8, 13] = item17.MghLeft;
					val7.Cells[num8, 14] = item17.MghSpan;
					val7.Cells[num8, 15] = item17.MghRight;
					val7.Cells[num8, 16] = item17.FsMin;
					val7.Cells[num8, 17] = item17.MuMax / 100.0;
					val7.Cells[num8, 18] = item17.Shear;
					val7.Cells[num8, 19] = item17.Stirrup;
					val7.Cells[num8, 20] = item17.CrackShort;
					val7.Cells[num8, 21] = item17.CrackLong;
					val7.Cells[num8, 22] = item17.Deflection;
					val7.Cells[num8, 23] = item17.DeflectionLimit;
					val7.Cells[num8, 24] = item17.Status;
					val7.Cells[num8, 25] = item17.BeamType;
					val7.Cells[num8, 7].NumberFormat = "#,##0.0";
					val7.Cells[num8, 8].NumberFormat = "#,##0.0";
					val7.Cells[num8, 9].NumberFormat = "#,##0.0";
					val7.Cells[num8, 13].NumberFormat = "#,##0.0";
					val7.Cells[num8, 14].NumberFormat = "#,##0.0";
					val7.Cells[num8, 15].NumberFormat = "#,##0.0";
					val7.Cells[num8, 16].NumberFormat = "0.00";
					val7.Cells[num8, 17].NumberFormat = "0.00%";
					val7.Cells[num8, 18].NumberFormat = "#,##0.0";
					val7.Cells[num8, 20].NumberFormat = "0.000";
					val7.Cells[num8, 21].NumberFormat = "0.000";
					val7.Cells[num8, 22].NumberFormat = "0.0";
					val7.Cells[num8, 23].NumberFormat = "0.0";
					dynamic val9 = val7.Cells[num8, 24];
					val9.Font.Bold = true;
					if (item17.Status.Contains("Tang"))
					{
						val9.Font.Color = 192;
						val9.Interior.Color = 15263997;
					}
					else if (item17.Status.Contains("Giam"))
					{
						val9.Font.Color = 32768;
						val9.Interior.Color = 14612460;
					}
					for (int num10 = 1; num10 <= 25; num10++)
					{
						val7.Cells[num8, num10].Font.Name = "Segoe UI";
						val7.Cells[num8, num10].Borders.LineStyle = 1;
					}
					num8++;
				}
				val7.Columns.AutoFit();
				val6.SaveAs(text4);
				val6.Close();
				val4.Quit();
				RaemVPZZkSQ((object)val7);
				RaemVPZZkSQ((object)val6);
				RaemVPZZkSQ((object)val5);
				RaemVPZZkSQ((object)val4);
				GC.Collect();
				GC.WaitForPendingFinalizers();
				Log("Da xuat thuyet minh thiet ke dam ra file Excel tai: " + text4);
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

	private void W2FmVvuD6aQ(List<qd0QA6bfg6a6rdYYZt28> list_2, List<string> list_3, Dictionary<string, string> dictionary_0, double double_13, double double_14, double double_15, double double_16, double double_17)
	{
		try
		{
			List<y4fpAnbIgrm8jSyEUpGG> OtSbSUpipwh = new List<y4fpAnbIgrm8jSyEUpGG>();
			foreach (qd0QA6bfg6a6rdYYZt28 item3 in list_2)
			{
				Of4xz1cw5C4(item3.SectionName, out var double_18, out var double_19);
				List<c3gPYrbIsRgp9ooBcGL5> list = kvOxzu96lrX(item3.Name, list_3, item3.SwapLocalAxes);
				if (list.Count == 0)
				{
					continue;
				}
				(double, double, string, double) tuple = cLumV9JxTO6(double_18, double_19, list, item3.Length, 0.7, 0.7, 0.0, 0.0, double_13, double_14, double_15, double_16, double_17);
				string item = tuple.Item3;
				double item2 = tuple.Item4;
				c3gPYrbIsRgp9ooBcGL5 c3gPYrbIsRgp9ooBcGL6 = list.OrderByDescending((c3gPYrbIsRgp9ooBcGL5 f) => Math.Abs(f.P)).First();
				double num = list.Max((c3gPYrbIsRgp9ooBcGL5 f) => Math.Abs(f.Mx));
				double num2 = list.Max((c3gPYrbIsRgp9ooBcGL5 f) => Math.Abs(f.My));
				string text = ((!dictionary_0.ContainsKey(item3.Name)) ? item3.SectionName : dictionary_0[item3.Name]);
				string text2 = "";
				if (!(text == item3.SectionName))
				{
					Of4xz1cw5C4(text, out var double_20, out var double_21);
					List<string> list2 = new List<string>();
					if (double_18 != double_20)
					{
						list2.Add($"b ({double_20}->{double_18})");
					}
					if (double_19 != double_21)
					{
						list2.Add($"h ({double_21}->{double_19})");
					}
					text2 = ((double_18 <= double_20 && double_19 <= double_21) ? ("Giam " + string.Join(" & ", list2)) : ("Tang " + string.Join(" & ", list2)));
				}
				else
				{
					text2 = "Giu nguyen";
				}
				string thuyetMinhDetail = TG8mVGsCLxP(item3, list, double_18, double_19, double_13, double_14, double_15, double_16, double_17, item, item2, text, text2, out var c3gPYrbIsRgp9ooBcGL5_);
				OtSbSUpipwh.Add(new y4fpAnbIgrm8jSyEUpGG
				{
					Name = item3.Name,
					Label = item3.Label,
					Storey = item3.Storey,
					InitSec = text,
					FinalSec = item3.SectionName,
					P = (c3gPYrbIsRgp9ooBcGL5_?.P ?? c3gPYrbIsRgp9ooBcGL6?.P ?? 0.0),
					Mx = ((c3gPYrbIsRgp9ooBcGL5_ == null) ? num : Math.Abs(c3gPYrbIsRgp9ooBcGL5_.Mx)),
					My = ((c3gPYrbIsRgp9ooBcGL5_ == null) ? num2 : Math.Abs(c3gPYrbIsRgp9ooBcGL5_.My)),
					FS = item2,
					Rebar = item,
					Status = text2,
					ThuyetMinhDetail = thuyetMinhDetail
				});
			}
			((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
			{
				ColumnResults.Clear();
				foreach (y4fpAnbIgrm8jSyEUpGG item4 in OtSbSUpipwh)
				{
					ColumnResults.Add(item4);
				}
			}));
			string text3 = ((!string.IsNullOrEmpty(ExportPath)) ? ExportPath : Path.GetDirectoryName(gCHmVSgxtuU.GetModelFilename()));
			if (!Directory.Exists(text3))
			{
				Directory.CreateDirectory(text3);
			}
			string text4 = Path.Combine(text3, "BaoCao_ToiUu_Cot_ETABS.xlsx");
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
				val4.Cells[1, 1] = "THUYET MINH TINH TOAN & TOI UU HOA TIET DIEN COT (ETABS)";
				val4.Range["A1", "K1"].Merge();
				val4.Range["A1", "K1"].Font.Name = "Segoe UI";
				val4.Range["A1", "K1"].Font.Size = 16;
				val4.Range["A1", "K1"].Font.Bold = true;
				val4.Range["A1", "K1"].Font.Color = 6108699;
				val4.Range["A1", "K1"].HorizontalAlignment = -4108;
				val4.Cells[3, 1] = "Tieu chuan thiet ke:";
				val4.Cells[3, 2] = "TCVN 5574:2018";
				val4.Cells[4, 1] = "Vat lieu Be tong:";
				val4.Cells[4, 2] = $"{SelectedConcrete} (Rb = {double_13:F1} MPa)";
				val4.Cells[5, 1] = "Thep chu doc:";
				val4.Cells[5, 2] = $"{SelectedLongitudinalRebar} (Rs = {double_15:F0} MPa, Rsc = {double_16:F0} MPa)";
				val4.Cells[6, 1] = "Thep dai:";
				val4.Cells[6, 2] = $"{SelectedStirrupRebar}";
				for (int num3 = 3; num3 <= 6; num3++)
				{
					val4.Cells[num3, 1].Font.Name = "Segoe UI";
					val4.Cells[num3, 1].Font.Bold = true;
					val4.Cells[num3, 2].Font.Name = "Segoe UI";
				}
				string[] array = new string[11]
				{
					"STT", "ID Cot", "Tang", "Tiet dien dau (mm)", "Tiet dien toi uu (mm)", "Luc doc P (kN)", "Moment Mx (kNm)", "Moment My (kNm)", "He so an toan FS", "Cot thep thiet ke",
					"Trang thai toi uu"
				};
				for (int num4 = 1; num4 <= array.Length; num4++)
				{
					dynamic val5 = val4.Cells[8, num4];
					val5.Value = array[num4 - 1];
					val5.Font.Name = "Segoe UI";
					val5.Font.Bold = true;
					val5.Font.Color = 16777215;
					val5.Interior.Color = 6108699;
					val5.HorizontalAlignment = -4108;
					val5.VerticalAlignment = -4108;
				}
				int num5 = 9;
				int num6 = 1;
				foreach (y4fpAnbIgrm8jSyEUpGG item5 in OtSbSUpipwh)
				{
					val4.Cells[num5, 1] = num6++;
					val4.Cells[num5, 2] = item5.Label;
					val4.Cells[num5, 3] = item5.Storey;
					val4.Cells[num5, 4] = item5.InitSec;
					val4.Cells[num5, 5] = item5.FinalSec;
					val4.Cells[num5, 6] = item5.P;
					val4.Cells[num5, 7] = item5.Mx;
					val4.Cells[num5, 8] = item5.My;
					val4.Cells[num5, 9] = item5.FS;
					val4.Cells[num5, 10] = item5.Rebar;
					val4.Cells[num5, 11] = item5.Status;
					val4.Cells[num5, 6].NumberFormat = "#,##0.0";
					val4.Cells[num5, 7].NumberFormat = "#,##0.1";
					val4.Cells[num5, 8].NumberFormat = "#,##0.1";
					val4.Cells[num5, 9].NumberFormat = "0.00";
					dynamic val6 = val4.Cells[num5, 11];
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
					for (int num7 = 1; num7 <= 11; num7++)
					{
						val4.Cells[num5, num7].Font.Name = "Segoe UI";
						val4.Cells[num5, num7].Borders.LineStyle = 1;
					}
					num5++;
				}
				val4.Columns.AutoFit();
				val3.SaveAs(text4);
				val3.Close();
				val.Quit();
				RaemVPZZkSQ((object)val4);
				RaemVPZZkSQ((object)val3);
				RaemVPZZkSQ((object)val2);
				RaemVPZZkSQ((object)val);
				GC.Collect();
				GC.WaitForPendingFinalizers();
				Log("Da xuat thuyet minh thiet ke cot ra file Excel tai: " + text4);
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

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private string DgtmVBrq1i3(HivDcjbfGdkeNJe5FAfu hivDcjbfGdkeNJe5FAfu_0, RbS2Uvbf8CcCcvVFuSYM rbS2Uvbf8CcCcvVFuSYM_0, string string_17, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, double double_23, double double_24, double double_25, string string_18, string string_19, string string_20, double double_26, double double_27, double double_28, double double_29, double double_30, double double_31, double double_32, string string_21, RqhyZIb2iw6Efq1cXqGL rqhyZIb2iw6Efq1cXqGL_0, RqhyZIb2iw6Efq1cXqGL rqhyZIb2iw6Efq1cXqGL_1, RqhyZIb2iw6Efq1cXqGL rqhyZIb2iw6Efq1cXqGL_2, Uf0TBmb2uBe4JKROsF03 uf0TBmb2uBe4JKROsF03_0, crqg6db0p3PjoXYTHR33 crqg6db0p3PjoXYTHR33_0, crqg6db0p3PjoXYTHR33 crqg6db0p3PjoXYTHR33_1, crqg6db0p3PjoXYTHR33 crqg6db0p3PjoXYTHR33_2, double double_33, string string_22)
	{
		double num = (double_14 - CoverBeams) / 1000.0;
		double num2 = double_20 * 1000.0;
		double num3 = double_15 * 1000.0;
		double num4 = 0.8 / (1.0 + double_20 / double_19 / 0.0035);
		double num5 = num4 * (1.0 - 0.5 * num4);
		double num6 = double_22 / (num3 * (double_13 / 1000.0) * num * num);
		double num7 = ((num6 > num5) ? 1.0 : (0.5 * (1.0 + Math.Sqrt(1.0 - 2.0 * num6))));
		double value = ((num6 > num5) ? 999.0 : (double_22 / (num2 * num7 * num) * 10000.0));
		double num8 = double_23 / (num3 * (double_13 / 1000.0) * num * num);
		double num9 = ((num8 > num5) ? 1.0 : (0.5 * (1.0 + Math.Sqrt(1.0 - 2.0 * num8))));
		double value2 = ((num8 > num5) ? 999.0 : (double_23 / (num2 * num9 * num) * 10000.0));
		double num10 = double_24 / (num3 * (double_13 / 1000.0) * num * num);
		double num11 = ((num10 > num5) ? 1.0 : (0.5 * (1.0 + Math.Sqrt(1.0 - 2.0 * num10))));
		double value3 = ((num10 > num5) ? 999.0 : (double_24 / (num2 * num11 * num) * 10000.0));
		_ = rqhyZIb2iw6Efq1cXqGL_0.IsPass;
		_ = rqhyZIb2iw6Efq1cXqGL_1.IsPass;
		_ = rqhyZIb2iw6Efq1cXqGL_2.IsPass;
		string value4 = (uf0TBmb2uBe4JKROsF03_0.IsPass ? "Dat" : "KHONG DAT");
		string value5 = ((num6 > num5) ? $"> alpha_R ({num5:F3}) -> KHONG DAT ULS (Can tang tiet dien)" : $"<= alpha_R ({num5:F3}) -> Dat ULS");
		string value6 = ((num8 > num5) ? $"> alpha_R ({num5:F3}) -> KHONG DAT ULS (Can tang tiet dien)" : $"<= alpha_R ({num5:F3}) -> Dat ULS");
		string value7 = ((num10 > num5) ? $"> alpha_R ({num5:F3}) -> KHONG DAT ULS (Can tang tiet dien)" : $"<= alpha_R ({num5:F3}) -> Dat ULS");
		string value8 = ((double_22 > crqg6db0p3PjoXYTHR33_0.Mgh + 0.1) ? "KHONG DAT (M > Mgh)" : "Dat (M <= Mgh)");
		string value9 = ((double_23 > crqg6db0p3PjoXYTHR33_1.Mgh + 0.1) ? "KHONG DAT (M > Mgh)" : "Dat (M <= Mgh)");
		string value10 = ((double_24 > crqg6db0p3PjoXYTHR33_2.Mgh + 0.1) ? "KHONG DAT (M > Mgh)" : "Dat (M <= Mgh)");
		string value11 = ((double_32 >= 999.0) ? "Khong thoa man" : $"{double_32:F0} mm");
		string value12 = ((string_18 != "OverLimit" && string_19 != "OverLimit" && string_20 != "OverLimit" && double_32 < 999.0 && rqhyZIb2iw6Efq1cXqGL_0.CrackShort <= 0.3 && rqhyZIb2iw6Efq1cXqGL_0.CrackLong <= 0.2 && rqhyZIb2iw6Efq1cXqGL_1.CrackShort <= 0.3 && rqhyZIb2iw6Efq1cXqGL_1.CrackLong <= 0.2 && rqhyZIb2iw6Efq1cXqGL_2.CrackShort <= 0.3 && rqhyZIb2iw6Efq1cXqGL_2.CrackLong <= 0.2 && uf0TBmb2uBe4JKROsF03_0.FTotal <= uf0TBmb2uBe4JKROsF03_0.FLimit && double_22 <= crqg6db0p3PjoXYTHR33_0.Mgh + 0.1 && double_23 <= crqg6db0p3PjoXYTHR33_1.Mgh + 0.1 && double_24 <= crqg6db0p3PjoXYTHR33_2.Mgh + 0.1) ? "TIET DIEN DAT TAT CA CAC CHI TIEU KIEM TRA" : "TIET DIEN KHONG DAT (CAN TANG TIET DIEN)");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("[Blue]================================================================================[/Blue]");
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(73, 3, stringBuilder2);
		handler.AppendLiteral("[Blue]THUYET MINH TINH TOAN CHI TIET DAM (ID: ");
		handler.AppendFormatted(hivDcjbfGdkeNJe5FAfu_0.Name);
		handler.AppendLiteral(", Label: ");
		handler.AppendFormatted(hivDcjbfGdkeNJe5FAfu_0.Label);
		handler.AppendLiteral(", Storey: ");
		handler.AppendFormatted(hivDcjbfGdkeNJe5FAfu_0.Storey);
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
		handler.AppendFormatted(rbS2Uvbf8CcCcvVFuSYM_0.GroupLabel);
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
		handler.AppendLiteral("  - Chieu dai: ");
		handler.AppendFormatted(hivDcjbfGdkeNJe5FAfu_0.Length, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("  - Tiet dien ban dau: ");
		handler.AppendFormatted(string_17);
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(33, 3, stringBuilder2);
		handler.AppendLiteral("  - Tiet dien sau toi uu: ");
		handler.AppendFormatted(hivDcjbfGdkeNJe5FAfu_0.SectionName);
		handler.AppendLiteral(" (");
		handler.AppendFormatted(double_13);
		handler.AppendLiteral("x");
		handler.AppendFormatted(double_14);
		handler.AppendLiteral(" mm)");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder.AppendLine("  - Vat lieu:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(54, 4, stringBuilder2);
		handler.AppendLiteral("    + Be tong: ");
		handler.AppendFormatted(SelectedConcrete);
		handler.AppendLiteral(" (Rb = ");
		handler.AppendFormatted(double_15, "F1");
		handler.AppendLiteral(" MPa, Rbt,ser = ");
		handler.AppendFormatted(double_17, "F2");
		handler.AppendLiteral(" MPa, Eb = ");
		handler.AppendFormatted(double_18, "F0");
		handler.AppendLiteral(" MPa)");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(43, 3, stringBuilder2);
		handler.AppendLiteral("    + Cot thep doc: ");
		handler.AppendFormatted(SelectedLongitudinalRebar);
		handler.AppendLiteral(" (Rs = ");
		handler.AppendFormatted(double_20, "F0");
		handler.AppendLiteral(" MPa, Es = ");
		handler.AppendFormatted(double_19, "F0");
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
		handler.AppendFormatted(double_22, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder11.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder12 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
		handler.AppendLiteral("  - Momen nhip (M_span)     : ");
		handler.AppendFormatted(double_23, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder12.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder13 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(34, 1, stringBuilder2);
		handler.AppendLiteral("  - Momen goi phai (M_right): ");
		handler.AppendFormatted(double_24, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder13.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
		handler.AppendLiteral("  - Luc cat lon nhat (Q)    : ");
		handler.AppendFormatted(double_25, "F2");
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
		handler.AppendFormatted(double_14);
		handler.AppendLiteral(" - ");
		handler.AppendFormatted(CoverBeams);
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(double_14 - CoverBeams);
		handler.AppendLiteral(" mm = ");
		handler.AppendFormatted(num, "F3");
		handler.AppendLiteral(" m[/Yellow]");
		stringBuilder15.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(95, 2, stringBuilder2);
		handler.AppendLiteral("    [Yellow]xi_R = 0.8 / (1 + (Rs/Es)/0.0035) = ");
		handler.AppendFormatted(num4, "F3");
		handler.AppendLiteral("; alpha_R = xi_R * (1 - 0.5 * xi_R) = ");
		handler.AppendFormatted(num5, "F3");
		handler.AppendLiteral("[/Yellow]");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder.AppendLine("    [Yellow]alpha_m = M / (Rb * b * ho^2)[/Yellow]");
		stringBuilder.AppendLine("    Neu alpha_m <= alpha_R:");
		stringBuilder.AppendLine("      [Yellow]zeta = 0.5 * (1 + sqrt(1 - 2 * alpha_m))[/Yellow]");
		stringBuilder.AppendLine("      [Yellow]As_req = M / (Rs * zeta * ho)[/Yellow]");
		stringBuilder.AppendLine("");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
		handler.AppendLiteral("  [Cyan]+ GOI TRAI (M = ");
		handler.AppendFormatted(double_22, "F2");
		handler.AppendLiteral(" kNm):[/Cyan]");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(57, 6, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]alpha_m = ");
		handler.AppendFormatted(double_22, "F2");
		handler.AppendLiteral("*10^6 / (");
		handler.AppendFormatted(double_15, "F1");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_13, "F0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_14 - CoverBeams, "F0");
		handler.AppendLiteral("^2) = ");
		handler.AppendFormatted(num6, "F4");
		handler.AppendLiteral("[/Yellow] (");
		handler.AppendFormatted(value5);
		handler.AppendLiteral(")");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder19 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]zeta = ");
		handler.AppendFormatted(num7, "F4");
		handler.AppendLiteral("[/Yellow]");
		stringBuilder19.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder20 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("    - As_req (ULS strength)  = ");
		handler.AppendFormatted(value, "F2");
		handler.AppendLiteral(" cm2");
		stringBuilder20.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("    - As_req (SLS + Min)     = ");
		handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.AsVal, "F2");
		handler.AppendLiteral(" cm2");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder22 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(64, 3, stringBuilder2);
		handler.AppendLiteral("    - Bo tri cot thep: [Orange]");
		handler.AppendFormatted(string_18);
		handler.AppendLiteral("[/Orange] (As_act = ");
		handler.AppendFormatted(double_26, "F2");
		handler.AppendLiteral(" cm2, mu = ");
		handler.AppendFormatted(double_29 * 100.0, "F2");
		handler.AppendLiteral("%)");
		stringBuilder22.AppendLine(ref handler);
		stringBuilder.AppendLine("");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder23 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(33, 1, stringBuilder2);
		handler.AppendLiteral("  [Cyan]+ NHIP (M = ");
		handler.AppendFormatted(double_23, "F2");
		handler.AppendLiteral(" kNm):[/Cyan]");
		stringBuilder23.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder24 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(57, 6, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]alpha_m = ");
		handler.AppendFormatted(double_23, "F2");
		handler.AppendLiteral("*10^6 / (");
		handler.AppendFormatted(double_15, "F1");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_13, "F0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_14 - CoverBeams, "F0");
		handler.AppendLiteral("^2) = ");
		handler.AppendFormatted(num8, "F4");
		handler.AppendLiteral("[/Yellow] (");
		handler.AppendFormatted(value6);
		handler.AppendLiteral(")");
		stringBuilder24.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder25 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]zeta = ");
		handler.AppendFormatted(num9, "F4");
		handler.AppendLiteral("[/Yellow]");
		stringBuilder25.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder26 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("    - As_req (ULS strength)  = ");
		handler.AppendFormatted(value2, "F2");
		handler.AppendLiteral(" cm2");
		stringBuilder26.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder27 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("    - As_req (SLS + Min)     = ");
		handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.AsVal, "F2");
		handler.AppendLiteral(" cm2");
		stringBuilder27.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder28 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(64, 3, stringBuilder2);
		handler.AppendLiteral("    - Bo tri cot thep: [Orange]");
		handler.AppendFormatted(string_19);
		handler.AppendLiteral("[/Orange] (As_act = ");
		handler.AppendFormatted(double_27, "F2");
		handler.AppendLiteral(" cm2, mu = ");
		handler.AppendFormatted(double_30 * 100.0, "F2");
		handler.AppendLiteral("%)");
		stringBuilder28.AppendLine(ref handler);
		stringBuilder.AppendLine("");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder29 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
		handler.AppendLiteral("  [Cyan]+ GOI PHAI (M = ");
		handler.AppendFormatted(double_24, "F2");
		handler.AppendLiteral(" kNm):[/Cyan]");
		stringBuilder29.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder30 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(57, 6, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]alpha_m = ");
		handler.AppendFormatted(double_24, "F2");
		handler.AppendLiteral("*10^6 / (");
		handler.AppendFormatted(double_15, "F1");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_13, "F0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_14 - CoverBeams, "F0");
		handler.AppendLiteral("^2) = ");
		handler.AppendFormatted(num10, "F4");
		handler.AppendLiteral("[/Yellow] (");
		handler.AppendFormatted(value7);
		handler.AppendLiteral(")");
		stringBuilder30.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder31 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(30, 1, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]zeta = ");
		handler.AppendFormatted(num11, "F4");
		handler.AppendLiteral("[/Yellow]");
		stringBuilder31.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder32 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("    - As_req (ULS strength)  = ");
		handler.AppendFormatted(value3, "F2");
		handler.AppendLiteral(" cm2");
		stringBuilder32.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder33 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
		handler.AppendLiteral("    - As_req (SLS + Min)     = ");
		handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.AsVal, "F2");
		handler.AppendLiteral(" cm2");
		stringBuilder33.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder34 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(64, 3, stringBuilder2);
		handler.AppendLiteral("    - Bo tri cot thep: [Orange]");
		handler.AppendFormatted(string_20);
		handler.AppendLiteral("[/Orange] (As_act = ");
		handler.AppendFormatted(double_28, "F2");
		handler.AppendLiteral(" cm2, mu = ");
		handler.AppendFormatted(double_31 * 100.0, "F2");
		handler.AppendLiteral("%)");
		stringBuilder34.AppendLine(ref handler);
		stringBuilder.AppendLine("");
		stringBuilder.AppendLine("[Green]4. TINH TOAN COT THEP DAI (ULS)[/Green]");
		stringBuilder.AppendLine("[Green]--------------------------------------------------------------------------------[/Green]");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder35 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder2);
		handler.AppendLiteral("  - Luc cat thiet ke Q = ");
		handler.AppendFormatted(double_25, "F2");
		handler.AppendLiteral(" kN");
		stringBuilder35.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder36 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(46, 1, stringBuilder2);
		handler.AppendLiteral("  - Trang thai chiu luc cat: [Orange]");
		handler.AppendFormatted(string_21);
		handler.AppendLiteral("[/Orange]");
		stringBuilder36.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder37 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(31, 1, stringBuilder2);
		handler.AppendLiteral("  - Khoang cach dai tinh toan: ");
		handler.AppendFormatted(value11);
		stringBuilder37.AppendLine(ref handler);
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
		StringBuilder stringBuilder38 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(64, 3, stringBuilder2);
		handler.AppendLiteral("  [Cyan]+ GOI TRAI:[/Cyan] (As = ");
		handler.AppendFormatted(double_26, "F2");
		handler.AppendLiteral(" cm2, Mser = ");
		handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.Mser, "F2");
		handler.AppendLiteral(" kNm, Mcrc = ");
		handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.Mcrc, "F2");
		handler.AppendLiteral(" kNm)");
		stringBuilder38.AppendLine(ref handler);
		if (rqhyZIb2iw6Efq1cXqGL_0.Mser > rqhyZIb2iw6Efq1cXqGL_0.Mcrc)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder39 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(68, 2, stringBuilder2);
			handler.AppendLiteral("    - Abt = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.Abt, "F0");
			handler.AppendLiteral(" mm2, [Yellow]ls = 0.5 * Abt * d_bar / As = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.Ls, "F1");
			handler.AppendLiteral(" mm[/Yellow]");
			stringBuilder39.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder40 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
			handler.AppendLiteral("    - Ngan han: [Yellow]psiS = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.PsiS2, "F3");
			handler.AppendLiteral(", yc = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.Yc2, "F1");
			handler.AppendLiteral(" mm, Ired = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.Ired2, "E2");
			handler.AppendLiteral(" mm4, sigmaS = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.SigmaS2, "F1");
			handler.AppendLiteral(" MPa[/Yellow]");
			stringBuilder40.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder41 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(59, 1, stringBuilder2);
			handler.AppendLiteral("      => [Orange]acrc_short = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.CrackShort, "F3");
			handler.AppendLiteral(" mm[/Orange] <= 0.3 mm -> Dat");
			stringBuilder41.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder42 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
			handler.AppendLiteral("    - Dai han:  [Yellow]psiS = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.PsiS1, "F3");
			handler.AppendLiteral(", yc = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.Yc1, "F1");
			handler.AppendLiteral(" mm, Ired = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.Ired1, "E2");
			handler.AppendLiteral(" mm4, sigmaS = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.SigmaS1, "F1");
			handler.AppendLiteral(" MPa[/Yellow]");
			stringBuilder42.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder43 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(58, 1, stringBuilder2);
			handler.AppendLiteral("      => [Orange]acrc_long = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_0.CrackLong, "F3");
			handler.AppendLiteral(" mm[/Orange] <= 0.2 mm -> Dat");
			stringBuilder43.AppendLine(ref handler);
		}
		else
		{
			stringBuilder.AppendLine("    - Mser <= Mcrc -> [Green]Tiet dien chua nut. Dat[/Green]");
		}
		stringBuilder.AppendLine("");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder44 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(60, 3, stringBuilder2);
		handler.AppendLiteral("  [Cyan]+ NHIP:[/Cyan] (As = ");
		handler.AppendFormatted(double_27, "F2");
		handler.AppendLiteral(" cm2, Mser = ");
		handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.Mser, "F2");
		handler.AppendLiteral(" kNm, Mcrc = ");
		handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.Mcrc, "F2");
		handler.AppendLiteral(" kNm)");
		stringBuilder44.AppendLine(ref handler);
		if (rqhyZIb2iw6Efq1cXqGL_1.Mser > rqhyZIb2iw6Efq1cXqGL_1.Mcrc)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder45 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(68, 2, stringBuilder2);
			handler.AppendLiteral("    - Abt = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.Abt, "F0");
			handler.AppendLiteral(" mm2, [Yellow]ls = 0.5 * Abt * d_bar / As = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.Ls, "F1");
			handler.AppendLiteral(" mm[/Yellow]");
			stringBuilder45.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder46 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
			handler.AppendLiteral("    - Ngan han: [Yellow]psiS = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.PsiS2, "F3");
			handler.AppendLiteral(", yc = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.Yc2, "F1");
			handler.AppendLiteral(" mm, Ired = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.Ired2, "E2");
			handler.AppendLiteral(" mm4, sigmaS = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.SigmaS2, "F1");
			handler.AppendLiteral(" MPa[/Yellow]");
			stringBuilder46.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder47 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(59, 1, stringBuilder2);
			handler.AppendLiteral("      => [Orange]acrc_short = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.CrackShort, "F3");
			handler.AppendLiteral(" mm[/Orange] <= 0.3 mm -> Dat");
			stringBuilder47.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder48 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
			handler.AppendLiteral("    - Dai han:  [Yellow]psiS = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.PsiS1, "F3");
			handler.AppendLiteral(", yc = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.Yc1, "F1");
			handler.AppendLiteral(" mm, Ired = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.Ired1, "E2");
			handler.AppendLiteral(" mm4, sigmaS = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.SigmaS1, "F1");
			handler.AppendLiteral(" MPa[/Yellow]");
			stringBuilder48.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder49 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(58, 1, stringBuilder2);
			handler.AppendLiteral("      => [Orange]acrc_long = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_1.CrackLong, "F3");
			handler.AppendLiteral(" mm[/Orange] <= 0.2 mm -> Dat");
			stringBuilder49.AppendLine(ref handler);
		}
		else
		{
			stringBuilder.AppendLine("    - Mser <= Mcrc -> [Green]Tiet dien chua nut. Dat[/Green]");
		}
		stringBuilder.AppendLine("");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder50 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(64, 3, stringBuilder2);
		handler.AppendLiteral("  [Cyan]+ GOI PHAI:[/Cyan] (As = ");
		handler.AppendFormatted(double_28, "F2");
		handler.AppendLiteral(" cm2, Mser = ");
		handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.Mser, "F2");
		handler.AppendLiteral(" kNm, Mcrc = ");
		handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.Mcrc, "F2");
		handler.AppendLiteral(" kNm)");
		stringBuilder50.AppendLine(ref handler);
		if (rqhyZIb2iw6Efq1cXqGL_2.Mser > rqhyZIb2iw6Efq1cXqGL_2.Mcrc)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder51 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(68, 2, stringBuilder2);
			handler.AppendLiteral("    - Abt = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.Abt, "F0");
			handler.AppendLiteral(" mm2, [Yellow]ls = 0.5 * Abt * d_bar / As = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.Ls, "F1");
			handler.AppendLiteral(" mm[/Yellow]");
			stringBuilder51.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder52 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
			handler.AppendLiteral("    - Ngan han: [Yellow]psiS = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.PsiS2, "F3");
			handler.AppendLiteral(", yc = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.Yc2, "F1");
			handler.AppendLiteral(" mm, Ired = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.Ired2, "E2");
			handler.AppendLiteral(" mm4, sigmaS = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.SigmaS2, "F1");
			handler.AppendLiteral(" MPa[/Yellow]");
			stringBuilder52.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder53 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(59, 1, stringBuilder2);
			handler.AppendLiteral("      => [Orange]acrc_short = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.CrackShort, "F3");
			handler.AppendLiteral(" mm[/Orange] <= 0.3 mm -> Dat");
			stringBuilder53.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder54 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(78, 4, stringBuilder2);
			handler.AppendLiteral("    - Dai han:  [Yellow]psiS = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.PsiS1, "F3");
			handler.AppendLiteral(", yc = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.Yc1, "F1");
			handler.AppendLiteral(" mm, Ired = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.Ired1, "E2");
			handler.AppendLiteral(" mm4, sigmaS = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.SigmaS1, "F1");
			handler.AppendLiteral(" MPa[/Yellow]");
			stringBuilder54.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder55 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(58, 1, stringBuilder2);
			handler.AppendLiteral("      => [Orange]acrc_long = ");
			handler.AppendFormatted(rqhyZIb2iw6Efq1cXqGL_2.CrackLong, "F3");
			handler.AppendLiteral(" mm[/Orange] <= 0.2 mm -> Dat");
			stringBuilder55.AppendLine(ref handler);
		}
		else
		{
			stringBuilder.AppendLine("    - Mser <= Mcrc -> [Green]Tiet dien chua nut. Dat[/Green]");
		}
		stringBuilder.AppendLine("");
		stringBuilder.AppendLine("  [Cyan]B. KIEM TRA DO VONG (Giua nhip L = " + hivDcjbfGdkeNJe5FAfu_0.Length.ToString("F0") + " mm, f_lim = L / 200 = " + uf0TBmb2uBe4JKROsF03_0.FLimit.ToString("F1") + " mm)[/Cyan]");
		stringBuilder.AppendLine("  Cong thuc: [Yellow]f_total = f_S - f_dhS + f_dhL[/Yellow]");
		stringBuilder.AppendLine("  Trong do: f_S = kf * Mser * L^2 / EI_S (do vong ngan han duoi toan bo tai)");
		stringBuilder.AppendLine("            f_dhS = kf * Mdh * L^2 / EI_dhS (do vong ngan han duoi tai dai han)");
		stringBuilder.AppendLine("            f_dhL = kf * Mdh * L^2 / EI_dhL (do vong dai han duoi tai dai han)");
		stringBuilder.AppendLine("            kf = 1/12 (he so do vong cho dam lien tuc)");
		stringBuilder.AppendLine("");
		stringBuilder.AppendLine("  Gia tri tinh toan o giua nhip:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder56 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(29, 2, stringBuilder2);
		handler.AppendLiteral("    - Mser = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.Mser, "F2");
		handler.AppendLiteral(" kNm, Mdh = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.Mdh, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder56.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder57 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(55, 1, stringBuilder2);
		handler.AppendLiteral("    - Mcrc = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.Mcrc, "F2");
		handler.AppendLiteral(" kNm (Mser > Mcrc -> Tiet dien co vet nut)");
		stringBuilder57.AppendLine(ref handler);
		stringBuilder.AppendLine("    - Do cung chong uon ngan han toan phan (EI_S):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder58 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(50, 2, stringBuilder2);
		handler.AppendLiteral("      n_short = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.NShort, "F2");
		handler.AppendLiteral(" => [Yellow]EI_S = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.EIS, "E2");
		handler.AppendLiteral(" N.mm2[/Yellow]");
		stringBuilder58.AppendLine(ref handler);
		stringBuilder.AppendLine("    - Do cung chong uon ngan han duoi tai dai han (EI_dhS):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder59 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
		handler.AppendLiteral("      => [Yellow]EI_dhS = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.EIdhS, "E2");
		handler.AppendLiteral(" N.mm2[/Yellow]");
		stringBuilder59.AppendLine(ref handler);
		stringBuilder.AppendLine("    - Do cung chong uon dai han duoi tai dai han (EI_dhL):");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder60 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(51, 2, stringBuilder2);
		handler.AppendLiteral("      n_long = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.NLong, "F2");
		handler.AppendLiteral(" => [Yellow]EI_dhL = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.EIdhL, "E2");
		handler.AppendLiteral(" N.mm2[/Yellow]");
		stringBuilder60.AppendLine(ref handler);
		stringBuilder.AppendLine("");
		stringBuilder.AppendLine("  Do vong thanh phan:");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder61 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(63, 1, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]f_S = (1/12) * (Mser * L^2) / EI_S = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.FS, "F1");
		handler.AppendLiteral(" mm[/Yellow]");
		stringBuilder61.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder62 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(66, 1, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]f_dhS = (1/12) * (Mdh * L^2) / EI_dhS = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.FDhS, "F1");
		handler.AppendLiteral(" mm[/Yellow]");
		stringBuilder62.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder63 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(66, 1, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]f_dhL = (1/12) * (Mdh * L^2) / EI_dhL = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.FDhL, "F1");
		handler.AppendLiteral(" mm[/Yellow]");
		stringBuilder63.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder64 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(59, 1, stringBuilder2);
		handler.AppendLiteral("    => [Orange]f_total = f_S - f_dhS + f_dhL = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.FTotal, "F1");
		handler.AppendLiteral(" mm[/Orange]");
		stringBuilder64.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder65 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(47, 3, stringBuilder2);
		handler.AppendLiteral("    => Ket qua: ");
		handler.AppendFormatted(value4);
		handler.AppendLiteral(" (f_total = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.FTotal, "F1");
		handler.AppendLiteral(" mm <= limit = ");
		handler.AppendFormatted(uf0TBmb2uBe4JKROsF03_0.FLimit, "F1");
		handler.AppendLiteral(" mm)");
		stringBuilder65.AppendLine(ref handler);
		stringBuilder.AppendLine("");
		stringBuilder.AppendLine("  [Cyan]C. KIEM TRA MOMEN GIOI HAN MGH (Kha nang chiu luc thuc te)[/Cyan]");
		stringBuilder.AppendLine("  Cong thuc: [Yellow]Mgh = Rb * b * x * (ho - 0.5 * x)[/Yellow]");
		stringBuilder.AppendLine("  Trong do:  [Yellow]x = (Rs * As) / (Rb * b)[/Yellow]");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder66 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(78, 1, stringBuilder2);
		handler.AppendLiteral("             [Yellow]xi = x / ho[/Yellow] (lay x = xi_R * ho neu xi > xi_R = ");
		handler.AppendFormatted(num4, "F3");
		handler.AppendLiteral(")");
		stringBuilder66.AppendLine(ref handler);
		stringBuilder.AppendLine("");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder67 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("  [Cyan]+ Goi Trai:[/Cyan] As = ");
		handler.AppendFormatted(double_26, "F2");
		handler.AppendLiteral(" cm2");
		stringBuilder67.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder68 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 5, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]x = (");
		handler.AppendFormatted(double_20, "F0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_26, "F2");
		handler.AppendLiteral(" * 100) / (");
		handler.AppendFormatted(double_15, "F1");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_13, "F0");
		handler.AppendLiteral(") = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_0.X, "F1");
		handler.AppendLiteral(" mm[/Yellow]");
		stringBuilder68.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder69 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(44, 4, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]xi = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_0.X, "F1");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_0.Ho, "F1");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_0.Xi, "F3");
		handler.AppendLiteral("[/Yellow] (xi_R = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_0.XiR, "F3");
		handler.AppendLiteral(")");
		stringBuilder69.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder70 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(63, 6, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]Mgh = ");
		handler.AppendFormatted(double_15, "F1");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_13, "F0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_0.X, "F1");
		handler.AppendLiteral(" * (");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_0.Ho, "F1");
		handler.AppendLiteral(" - 0.5 * ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_0.X, "F1");
		handler.AppendLiteral(") / 10^6 = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_0.Mgh, "F1");
		handler.AppendLiteral(" kNm[/Yellow]");
		stringBuilder70.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder71 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
		handler.AppendLiteral("    => M_left = ");
		handler.AppendFormatted(double_22, "F1");
		handler.AppendLiteral(" kNm <= Mgh = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_0.Mgh, "F1");
		handler.AppendLiteral(" kNm -> ");
		handler.AppendFormatted(value8);
		stringBuilder71.AppendLine(ref handler);
		stringBuilder.AppendLine("");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder72 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(32, 1, stringBuilder2);
		handler.AppendLiteral("  [Cyan]+ Nhip:[/Cyan] As = ");
		handler.AppendFormatted(double_27, "F2");
		handler.AppendLiteral(" cm2");
		stringBuilder72.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder73 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 5, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]x = (");
		handler.AppendFormatted(double_20, "F0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_27, "F2");
		handler.AppendLiteral(" * 100) / (");
		handler.AppendFormatted(double_15, "F1");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_13, "F0");
		handler.AppendLiteral(") = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_1.X, "F1");
		handler.AppendLiteral(" mm[/Yellow]");
		stringBuilder73.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder74 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(44, 4, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]xi = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_1.X, "F1");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_1.Ho, "F1");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_1.Xi, "F3");
		handler.AppendLiteral("[/Yellow] (xi_R = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_1.XiR, "F3");
		handler.AppendLiteral(")");
		stringBuilder74.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder75 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(63, 6, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]Mgh = ");
		handler.AppendFormatted(double_15, "F1");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_13, "F0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_1.X, "F1");
		handler.AppendLiteral(" * (");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_1.Ho, "F1");
		handler.AppendLiteral(" - 0.5 * ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_1.X, "F1");
		handler.AppendLiteral(") / 10^6 = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_1.Mgh, "F1");
		handler.AppendLiteral(" kNm[/Yellow]");
		stringBuilder75.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder76 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
		handler.AppendLiteral("    => M_span = ");
		handler.AppendFormatted(double_23, "F1");
		handler.AppendLiteral(" kNm <= Mgh = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_1.Mgh, "F1");
		handler.AppendLiteral(" kNm -> ");
		handler.AppendFormatted(value9);
		stringBuilder76.AppendLine(ref handler);
		stringBuilder.AppendLine("");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder77 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(36, 1, stringBuilder2);
		handler.AppendLiteral("  [Cyan]+ Goi Phai:[/Cyan] As = ");
		handler.AppendFormatted(double_28, "F2");
		handler.AppendLiteral(" cm2");
		stringBuilder77.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder78 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 5, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]x = (");
		handler.AppendFormatted(double_20, "F0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_28, "F2");
		handler.AppendLiteral(" * 100) / (");
		handler.AppendFormatted(double_15, "F1");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_13, "F0");
		handler.AppendLiteral(") = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_2.X, "F1");
		handler.AppendLiteral(" mm[/Yellow]");
		stringBuilder78.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder79 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(44, 4, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]xi = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_2.X, "F1");
		handler.AppendLiteral(" / ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_2.Ho, "F1");
		handler.AppendLiteral(" = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_2.Xi, "F3");
		handler.AppendLiteral("[/Yellow] (xi_R = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_2.XiR, "F3");
		handler.AppendLiteral(")");
		stringBuilder79.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder80 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(63, 6, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]Mgh = ");
		handler.AppendFormatted(double_15, "F1");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(double_13, "F0");
		handler.AppendLiteral(" * ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_2.X, "F1");
		handler.AppendLiteral(" * (");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_2.Ho, "F1");
		handler.AppendLiteral(" - 0.5 * ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_2.X, "F1");
		handler.AppendLiteral(") / 10^6 = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_2.Mgh, "F1");
		handler.AppendLiteral(" kNm[/Yellow]");
		stringBuilder80.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder81 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 3, stringBuilder2);
		handler.AppendLiteral("    => M_right = ");
		handler.AppendFormatted(double_24, "F1");
		handler.AppendLiteral(" kNm <= Mgh = ");
		handler.AppendFormatted(crqg6db0p3PjoXYTHR33_2.Mgh, "F1");
		handler.AppendLiteral(" kNm -> ");
		handler.AppendFormatted(value10);
		stringBuilder81.AppendLine(ref handler);
		stringBuilder.AppendLine("");
		stringBuilder.AppendLine("[Blue]================================================================================[/Blue]");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder82 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("[Blue]KET LUAN: ");
		handler.AppendFormatted(value12);
		handler.AppendLiteral("[/Blue]");
		stringBuilder82.AppendLine(ref handler);
		stringBuilder.AppendLine("[Blue]================================================================================[/Blue]");
		return stringBuilder.ToString();
	}

	private string TG8mVGsCLxP(qd0QA6bfg6a6rdYYZt28 qd0QA6bfg6a6rdYYZt28_0, List<c3gPYrbIsRgp9ooBcGL5> list_2, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, string string_17, double double_20, string string_18, string string_19, out c3gPYrbIsRgp9ooBcGL5 c3gPYrbIsRgp9ooBcGL5_0)
	{
		c3gPYrbIsRgp9ooBcGL5_0 = null;
		List<double> list_3 = UQ4xz7NfIE6(ColumnBarDiametersText, 16.0);
		MbuLglbIjb3CPFQ0KvUh mbuLglbIjb3CPFQ0KvUh = EQ7mVMoGNbN(double_13, double_14, MinRebarRatioColumns, MaxRebarRatioColumns, list_3).FirstOrDefault((MbuLglbIjb3CPFQ0KvUh c) => c.name == string_17);
		string text = "";
		if (mbuLglbIjb3CPFQ0KvUh == null)
		{
			return "[Orange]Khong tim thay thong tin cau hinh thep hop le cho cot nay.[/Orange]";
		}
		List<OqjZmobI9YtOmbvg3jEG> list_4 = cXXmVCYrRfq(double_13, double_14, mbuLglbIjb3CPFQ0KvUh.nx, mbuLglbIjb3CPFQ0KvUh.ny, CoverColumns, mbuLglbIjb3CPFQ0KvUh.d, bool_3: true, double_15, double_16, double_17, double_18);
		List<OqjZmobI9YtOmbvg3jEG> list = cXXmVCYrRfq(double_13, double_14, mbuLglbIjb3CPFQ0KvUh.nx, mbuLglbIjb3CPFQ0KvUh.ny, CoverColumns, mbuLglbIjb3CPFQ0KvUh.d, bool_3: false, double_15, double_16, double_17, double_18);
		double num = 99.0;
		c3gPYrbIsRgp9ooBcGL5 c3gPYrbIsRgp9ooBcGL6 = null;
		double value = 1.0;
		double value2 = 1.0;
		double value3 = 0.0;
		double value4 = 0.0;
		foreach (c3gPYrbIsRgp9ooBcGL5 item in list_2)
		{
			(double, double, double, double, double) tuple = sZbmVlByIoJ(double_13, double_14, mbuLglbIjb3CPFQ0KvUh.nx, mbuLglbIjb3CPFQ0KvUh.ny, CoverColumns, mbuLglbIjb3CPFQ0KvUh.d, item.P, item.Mx, item.My, qd0QA6bfg6a6rdYYZt28_0.Length, 0.7, 0.7, 0.0, 0.0, double_15, double_16, double_17, double_18, double_19, list_4, list);
			if (tuple.Item1 < num)
			{
				num = tuple.Item1;
				value = tuple.Item2;
				value2 = tuple.Item3;
				value3 = tuple.Item4;
				value4 = tuple.Item5;
				c3gPYrbIsRgp9ooBcGL6 = item;
			}
		}
		if (c3gPYrbIsRgp9ooBcGL6 == null && list_2.Count > 0)
		{
			c3gPYrbIsRgp9ooBcGL6 = list_2[0];
		}
		c3gPYrbIsRgp9ooBcGL5_0 = c3gPYrbIsRgp9ooBcGL6;
		double num2 = ((c3gPYrbIsRgp9ooBcGL6 == null) ? 0.0 : Math.Abs(c3gPYrbIsRgp9ooBcGL6.P));
		double num3 = ((c3gPYrbIsRgp9ooBcGL6 == null) ? 0.0 : Math.Abs(c3gPYrbIsRgp9ooBcGL6.Mx));
		double num4 = ((c3gPYrbIsRgp9ooBcGL6 == null) ? 0.0 : Math.Abs(c3gPYrbIsRgp9ooBcGL6.My));
		double num5 = 0.7 * qd0QA6bfg6a6rdYYZt28_0.Length;
		double num6 = 0.7 * qd0QA6bfg6a6rdYYZt28_0.Length;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler;
		if (num2 <= 10.0 || !(num5 / double_14 > 4.0))
		{
			stringBuilder.AppendLine("    + Khong can tinh uon doc (L0x / cy <= 4 hoac luc nen Nz nho). eta_y = 1.0");
		}
		else
		{
			double num7 = double_13 * Math.Pow(double_14, 3.0) / 12.0;
			double num8 = erymVUHVAKc(double_13, double_14, mbuLglbIjb3CPFQ0KvUh.nx, mbuLglbIjb3CPFQ0KvUh.ny, CoverColumns, mbuLglbIjb3CPFQ0KvUh.d, bool_3: true).Sum((sIxD72bICfDobYfRM7ic bx) => bx.area * bx.yi * bx.yi);
			double num9 = num3 * 1000000.0 / (num2 * 1000.0);
			double num10 = Math.Max(qd0QA6bfg6a6rdYYZt28_0.Length / 600.0, Math.Max(double_14 / 30.0, 10.0));
			double num11 = Math.Max(num9, num10);
			double num12 = 1.0;
			double num13 = Math.Max(0.15, Math.Min(1.5, num11 / double_14));
			double num14 = 0.15 / (num12 * (0.3 + num13));
			double num15 = 0.7;
			double num16 = num14 * double_19 * num7 + num15 * double_16 * num8;
			double value5 = 9.869604401089358 * num16 / (num5 * num5) / 1000.0;
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(56, 1, stringBuilder2);
			handler.AppendLiteral("    + Momen quan tinh be tong Ix = [Yellow]");
			handler.AppendFormatted(num7, "E3");
			handler.AppendLiteral("[/Yellow] mm4");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(58, 1, stringBuilder2);
			handler.AppendLiteral("    + Momen quan tinh cot thep Isx = [Yellow]");
			handler.AppendFormatted(num8, "E3");
			handler.AppendLiteral("[/Yellow] mm4");
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder2);
			handler.AppendLiteral("    + Do lech tam tinh hoc e1 = M_x / N = [Yellow]");
			handler.AppendFormatted(num9, "F1");
			handler.AppendLiteral("[/Yellow] mm");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(59, 1, stringBuilder2);
			handler.AppendLiteral("    + Do lech tam ngau nhien e0_rand = [Yellow]");
			handler.AppendFormatted(num10, "F1");
			handler.AppendLiteral("[/Yellow] mm");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(70, 1, stringBuilder2);
			handler.AppendLiteral("    + Do lech tam ban dau e0 = max(e1, e0_rand) = [Yellow]");
			handler.AppendFormatted(num11, "F1");
			handler.AppendLiteral("[/Yellow] mm");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
			handler.AppendLiteral("    + Do cung chong uon Dx = [Yellow]");
			handler.AppendFormatted(num16, "E3");
			handler.AppendLiteral("[/Yellow] N.mm2");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(50, 1, stringBuilder2);
			handler.AppendLiteral("    + Luc doc toi han Ncr,x = [Yellow]");
			handler.AppendFormatted(value5, "F1");
			handler.AppendLiteral("[/Yellow] kN");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder2);
			handler.AppendLiteral("    + He so uon doc eta_y = [Orange]");
			handler.AppendFormatted(value2, "F2");
			handler.AppendLiteral("[/Orange]");
			stringBuilder10.AppendLine(ref handler);
		}
		StringBuilder stringBuilder11 = new StringBuilder();
		if (num2 <= 10.0 || !(num6 / double_13 > 4.0))
		{
			stringBuilder11.AppendLine("    + Khong can tinh uon doc (L0y / cx <= 4 hoac luc nen Nz nho). eta_x = 1.0");
		}
		else
		{
			double num17 = double_14 * Math.Pow(double_13, 3.0) / 12.0;
			double num18 = erymVUHVAKc(double_13, double_14, mbuLglbIjb3CPFQ0KvUh.nx, mbuLglbIjb3CPFQ0KvUh.ny, CoverColumns, mbuLglbIjb3CPFQ0KvUh.d, bool_3: false).Sum((sIxD72bICfDobYfRM7ic by) => by.area * by.yi * by.yi);
			double num19 = num4 * 1000000.0 / (num2 * 1000.0);
			double num20 = Math.Max(qd0QA6bfg6a6rdYYZt28_0.Length / 600.0, Math.Max(double_13 / 30.0, 10.0));
			double num21 = Math.Max(num19, num20);
			double num22 = 1.0;
			double num23 = Math.Max(0.15, Math.Min(1.5, num21 / double_13));
			double num24 = 0.15 / (num22 * (0.3 + num23));
			double num25 = 0.7;
			double num26 = num24 * double_19 * num17 + num25 * double_16 * num18;
			double value6 = 9.869604401089358 * num26 / (num6 * num6) / 1000.0;
			stringBuilder2 = stringBuilder11;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(56, 1, stringBuilder2);
			handler.AppendLiteral("    + Momen quan tinh be tong Iy = [Yellow]");
			handler.AppendFormatted(num17, "E3");
			handler.AppendLiteral("[/Yellow] mm4");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder2 = stringBuilder11;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(58, 1, stringBuilder2);
			handler.AppendLiteral("    + Momen quan tinh cot thep Isy = [Yellow]");
			handler.AppendFormatted(num18, "E3");
			handler.AppendLiteral("[/Yellow] mm4");
			stringBuilder13.AppendLine(ref handler);
			stringBuilder2 = stringBuilder11;
			StringBuilder stringBuilder14 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder2);
			handler.AppendLiteral("    + Do lech tam tinh hoc e1 = M_y / N = [Yellow]");
			handler.AppendFormatted(num19, "F1");
			handler.AppendLiteral("[/Yellow] mm");
			stringBuilder14.AppendLine(ref handler);
			stringBuilder2 = stringBuilder11;
			StringBuilder stringBuilder15 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(59, 1, stringBuilder2);
			handler.AppendLiteral("    + Do lech tam ngau nhien e0_rand = [Yellow]");
			handler.AppendFormatted(num20, "F1");
			handler.AppendLiteral("[/Yellow] mm");
			stringBuilder15.AppendLine(ref handler);
			stringBuilder2 = stringBuilder11;
			StringBuilder stringBuilder16 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(70, 1, stringBuilder2);
			handler.AppendLiteral("    + Do lech tam ban dau e0 = max(e1, e0_rand) = [Yellow]");
			handler.AppendFormatted(num21, "F1");
			handler.AppendLiteral("[/Yellow] mm");
			stringBuilder16.AppendLine(ref handler);
			stringBuilder2 = stringBuilder11;
			StringBuilder stringBuilder17 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
			handler.AppendLiteral("    + Do cung chong uon Dy = [Yellow]");
			handler.AppendFormatted(num26, "E3");
			handler.AppendLiteral("[/Yellow] N.mm2");
			stringBuilder17.AppendLine(ref handler);
			stringBuilder2 = stringBuilder11;
			StringBuilder stringBuilder18 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(50, 1, stringBuilder2);
			handler.AppendLiteral("    + Luc doc toi han Ncr,y = [Yellow]");
			handler.AppendFormatted(value6, "F1");
			handler.AppendLiteral("[/Yellow] kN");
			stringBuilder18.AppendLine(ref handler);
			stringBuilder2 = stringBuilder11;
			StringBuilder stringBuilder19 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(45, 1, stringBuilder2);
			handler.AppendLiteral("    + He so uon doc eta_x = [Orange]");
			handler.AppendFormatted(value, "F2");
			handler.AppendLiteral("[/Orange]");
			stringBuilder19.AppendLine(ref handler);
		}
		double value7 = BWEmViBAYiL(list_4, num2);
		double value8 = BWEmViBAYiL(list, num2);
		string value9 = ((num < TargetFsColumns) ? "TIET DIEN KHONG DAT (CAN TANG TIET DIEN)" : "TIET DIEN DAT TAT CA CAC CHI TIEU KIEM TRA");
		StringBuilder stringBuilder20 = new StringBuilder();
		stringBuilder20.AppendLine("[Blue]================================================================================[/Blue]");
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder21 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(73, 3, stringBuilder2);
		handler.AppendLiteral("[Blue]THUYET MINH TINH TOAN CHI TIET COT (ID: ");
		handler.AppendFormatted(qd0QA6bfg6a6rdYYZt28_0.Name);
		handler.AppendLiteral(", Label: ");
		handler.AppendFormatted(qd0QA6bfg6a6rdYYZt28_0.Label);
		handler.AppendLiteral(", Storey: ");
		handler.AppendFormatted(qd0QA6bfg6a6rdYYZt28_0.Storey);
		handler.AppendLiteral(")[/Blue]");
		stringBuilder21.AppendLine(ref handler);
		stringBuilder20.AppendLine("[Blue]================================================================================[/Blue]");
		stringBuilder20.AppendLine("");
		stringBuilder20.AppendLine("[Green]1. THONG TIN CHUNG[/Green]");
		stringBuilder20.AppendLine("[Green]--------------------------------------------------------------------------------[/Green]");
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder22 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(28, 1, stringBuilder2);
		handler.AppendLiteral("  - Chieu cao cot H_col: ");
		handler.AppendFormatted(qd0QA6bfg6a6rdYYZt28_0.Length, "F0");
		handler.AppendLiteral(" mm");
		stringBuilder22.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder23 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("  - Tiet dien ban dau: ");
		handler.AppendFormatted(string_18);
		stringBuilder23.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder24 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(33, 3, stringBuilder2);
		handler.AppendLiteral("  - Tiet dien sau toi uu: ");
		handler.AppendFormatted(qd0QA6bfg6a6rdYYZt28_0.SectionName);
		handler.AppendLiteral(" (");
		handler.AppendFormatted(double_13);
		handler.AppendLiteral("x");
		handler.AppendFormatted(double_14);
		handler.AppendLiteral(" mm)");
		stringBuilder24.AppendLine(ref handler);
		stringBuilder20.AppendLine("  - Vat lieu:");
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder25 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(38, 3, stringBuilder2);
		handler.AppendLiteral("    + Be tong: ");
		handler.AppendFormatted(SelectedConcrete);
		handler.AppendLiteral(" (Rb = ");
		handler.AppendFormatted(double_15, "F1");
		handler.AppendLiteral(" MPa, Eb = ");
		handler.AppendFormatted(double_19, "F0");
		handler.AppendLiteral(" MPa)");
		stringBuilder25.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder26 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(55, 4, stringBuilder2);
		handler.AppendLiteral("    + Cot thep doc: ");
		handler.AppendFormatted(SelectedLongitudinalRebar);
		handler.AppendLiteral(" (Rs = ");
		handler.AppendFormatted(double_17, "F0");
		handler.AppendLiteral(" MPa, Rsc = ");
		handler.AppendFormatted(double_18, "F0");
		handler.AppendLiteral(" MPa, Es = ");
		handler.AppendFormatted(double_16, "F0");
		handler.AppendLiteral(" MPa)");
		stringBuilder26.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder27 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(20, 1, stringBuilder2);
		handler.AppendLiteral("    + Cot thep dai: ");
		handler.AppendFormatted(SelectedStirrupRebar);
		stringBuilder27.AppendLine(ref handler);
		stringBuilder20.AppendLine("");
		stringBuilder20.AppendLine("[Green]2. KET QUA BO TRI COT THEP[/Green]");
		stringBuilder20.AppendLine("[Green]--------------------------------------------------------------------------------[/Green]");
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder28 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(39, 1, stringBuilder2);
		handler.AppendLiteral("  - Phuong an toi uu: [Orange]");
		handler.AppendFormatted(string_17);
		handler.AppendLiteral("[/Orange]");
		stringBuilder28.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder29 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(55, 4, stringBuilder2);
		handler.AppendLiteral("  - Tong so thanh: ");
		handler.AppendFormatted(2 * (mbuLglbIjb3CPFQ0KvUh.nx + mbuLglbIjb3CPFQ0KvUh.ny) - 4);
		handler.AppendLiteral(" thanh duong kinh ");
		handler.AppendFormatted(mbuLglbIjb3CPFQ0KvUh.d, "F0");
		handler.AppendLiteral(" mm (nx = ");
		handler.AppendFormatted(mbuLglbIjb3CPFQ0KvUh.nx);
		handler.AppendLiteral(", ny = ");
		handler.AppendFormatted(mbuLglbIjb3CPFQ0KvUh.ny);
		handler.AppendLiteral(")");
		stringBuilder29.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder30 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(41, 1, stringBuilder2);
		handler.AppendLiteral("  - Tong dien tich cot thep As_act = ");
		handler.AppendFormatted(mbuLglbIjb3CPFQ0KvUh.As, "F2");
		handler.AppendLiteral(" cm2");
		stringBuilder30.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder31 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(51, 3, stringBuilder2);
		handler.AppendLiteral("  - Ham luong cot thep mu_act = ");
		handler.AppendFormatted(mbuLglbIjb3CPFQ0KvUh.mu * 100.0, "F2");
		handler.AppendLiteral("% (Gioi han: ");
		handler.AppendFormatted(MinRebarRatioColumns);
		handler.AppendLiteral("% - ");
		handler.AppendFormatted(MaxRebarRatioColumns);
		handler.AppendLiteral("%)");
		stringBuilder31.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder32 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(74, 2, stringBuilder2);
		handler.AppendLiteral("  - He so an toan toi thieu (FS_min) dat: [Orange]");
		handler.AppendFormatted(double_20, "F2");
		handler.AppendLiteral("[/Orange] (Yeu cau: >= ");
		handler.AppendFormatted(TargetFsColumns, "F2");
		handler.AppendLiteral(")");
		stringBuilder32.AppendLine(ref handler);
		stringBuilder20.AppendLine("");
		stringBuilder20.AppendLine("[Green]3. TINH TOAN UON DOC COT (TCVN 5574:2018)[/Green]");
		stringBuilder20.AppendLine("[Green]--------------------------------------------------------------------------------[/Green]");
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
		handler = new StringBuilder.AppendInterpolatedStringHandler(53, 1, stringBuilder2);
		handler.AppendLiteral("  [Cyan]* To hop luc bat loi nhat (Min FS = ");
		handler.AppendFormatted(num, "F2");
		handler.AppendLiteral("):[/Cyan]");
		stringBuilder35.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder36 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder2);
		handler.AppendLiteral("    - Luc nen Nz = ");
		handler.AppendFormatted(num2, "F2");
		handler.AppendLiteral(" kN");
		stringBuilder36.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder37 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("    - Momen Mx   = ");
		handler.AppendFormatted(num3, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder37.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder38 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("    - Momen My   = ");
		handler.AppendFormatted(num4, "F2");
		handler.AppendLiteral(" kNm");
		stringBuilder38.AppendLine(ref handler);
		stringBuilder20.AppendLine("");
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder39 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(101, 1, stringBuilder2);
		handler.AppendLiteral("  [Cyan]* Kiem tra uon doc theo phuong Y (uon quanh truc X, xet chieu cao tiet dien cy = ");
		handler.AppendFormatted(double_14);
		handler.AppendLiteral(" mm):[/Cyan]");
		stringBuilder39.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder40 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder2);
		handler.AppendLiteral("    - Do manh L0x / cy = ");
		handler.AppendFormatted(num5 / double_14, "F2");
		stringBuilder40.AppendLine(ref handler);
		stringBuilder20.Append(stringBuilder.ToString());
		stringBuilder20.AppendLine("");
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder41 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(102, 1, stringBuilder2);
		handler.AppendLiteral("  [Cyan]* Kiem tra uon doc theo phuong X (uon quanh truc Y, xet chieu rong tiet dien cx = ");
		handler.AppendFormatted(double_13);
		handler.AppendLiteral(" mm):[/Cyan]");
		stringBuilder41.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder42 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(25, 1, stringBuilder2);
		handler.AppendLiteral("    - Do manh L0y / cx = ");
		handler.AppendFormatted(num6 / double_13, "F2");
		stringBuilder42.AppendLine(ref handler);
		stringBuilder20.Append(stringBuilder11.ToString());
		stringBuilder20.AppendLine("");
		stringBuilder20.AppendLine("  Noi luc sau khi phong dai do uon doc:");
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder43 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]Mx* = Nz * eta_y * e0x = ");
		handler.AppendFormatted(value3, "F2");
		handler.AppendLiteral("[/Yellow] kNm");
		stringBuilder43.AppendLine(ref handler);
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder44 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(52, 1, stringBuilder2);
		handler.AppendLiteral("    - [Yellow]My* = Nz * eta_x * e0y = ");
		handler.AppendFormatted(value4, "F2");
		handler.AppendLiteral("[/Yellow] kNm");
		stringBuilder44.AppendLine(ref handler);
		stringBuilder20.AppendLine("");
		stringBuilder20.AppendLine("[Green]4. KIEM TRA KHA NANG CHIU LUC TUONG TAC (N-M SONG HUONG)[/Green]");
		stringBuilder20.AppendLine("[Green]--------------------------------------------------------------------------------[/Green]");
		stringBuilder20.AppendLine("  Danh gia theo cong thuc tuong tac song huong:");
		stringBuilder20.AppendLine("    [Yellow](Mx* / M_cap_x)^1.5 + (My* / M_cap_y)^1.5 <= 1.0[/Yellow]");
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
		handler = new StringBuilder.AppendInterpolatedStringHandler(62, 1, stringBuilder2);
		handler.AppendLiteral("  He so an toan cua to hop luc dang xet FS = [Orange]");
		handler.AppendFormatted(num, "F2");
		handler.AppendLiteral("[/Orange]");
		stringBuilder48.AppendLine(ref handler);
		stringBuilder20.AppendLine("");
		stringBuilder20.AppendLine("[Blue]================================================================================[/Blue]");
		stringBuilder2 = stringBuilder20;
		StringBuilder stringBuilder49 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(23, 1, stringBuilder2);
		handler.AppendLiteral("[Blue]KET LUAN: ");
		handler.AppendFormatted(value9);
		handler.AppendLiteral("[/Blue]");
		stringBuilder49.AppendLine(ref handler);
		stringBuilder20.AppendLine("[Blue]================================================================================[/Blue]");
		return stringBuilder20.ToString();
	}

	[CompilerGenerated]
	private void Ju0mVh1kHfp(object object_1)
	{
		gAkxzBoaFXy();
	}

	[CompilerGenerated]
	private void kqImVwNeU0w(object object_1)
	{
		JBCxzwk9D53();
	}

	[CompilerGenerated]
	private void iYcmVQiGNHF(object object_1)
	{
		IJjxzQUBEsq();
	}

	[CompilerGenerated]
	private void BeymV6r8SLd(object object_1)
	{
		N9uxz6jgPBD();
	}

	[CompilerGenerated]
	private void ErImVrwltWN(object object_1)
	{
		iHmxzXglV2D();
	}

	[CompilerGenerated]
	private bool tJCmVXIY46Q(object object_1)
	{
		return vpoxzrr8qQU();
	}

	[CompilerGenerated]
	private void OvamV02amvx(object object_1)
	{
		BNXxzGFqHNn();
	}

	[CompilerGenerated]
	private void WB4mV2bHjbS()
	{
		Combos.Clear();
	}

	[CompilerGenerated]
	private void mW6mVffr9pu()
	{
		if (string.IsNullOrEmpty(SelectedSlsTotalCombo))
		{
			SelectedSlsTotalCombo = Combos.FirstOrDefault((string c) => c.ToUpper().Contains("SLS") || c.ToUpper().Contains("TC") || c.ToUpper().Contains("TIEUCHUAN") || c.ToUpper().Contains("VONG"));
			if (string.IsNullOrEmpty(SelectedSlsTotalCombo) && Combos.Count > 0)
			{
				SelectedSlsTotalCombo = Combos[0];
			}
		}
		if (string.IsNullOrEmpty(SelectedSlsLongCombo))
		{
			SelectedSlsLongCombo = Combos.FirstOrDefault((string c) => c.ToUpper().Contains("DH") || c.ToUpper().Contains("DAIHAN") || c.ToUpper().Contains("LONG"));
			if (string.IsNullOrEmpty(SelectedSlsLongCombo) && Combos.Count > 0)
			{
				SelectedSlsLongCombo = Combos[0];
			}
		}
	}

	internal static bool r7uSIm6PIeaCk5VRxCB8()
	{
		return pO6xSV6PfE9ioTc7dvwg == null;
	}
}

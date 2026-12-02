using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongBang;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class AutoDimMongBangService
{
	private class oTIJoGR0pMSadiLNSI9f
	{
		[CompilerGenerated]
		private Rebar j7vR0tRC272;

		[CompilerGenerated]
		private string wc5R0zTu5x2;

		[CompilerGenerated]
		private bool vT7R2V5LvtK;

		[CompilerGenerated]
		private XYZ Wg1R2n56NZw;

		[CompilerGenerated]
		private double vuwR2sOiTCR;

		[CompilerGenerated]
		private double zrFR2HGtvZu;

		[CompilerGenerated]
		private double? NvoR2UAnabK;

		[CompilerGenerated]
		private double? CYYR2LSUOrF;

		[CompilerGenerated]
		private bool SARR2C1vA0w;

		[CompilerGenerated]
		private Element XusR2ir6dWa;

		[CompilerGenerated]
		private Reference P88R2eLO00d;

		[CompilerGenerated]
		private bool iT2R2llq73K;

		[CompilerGenerated]
		private double TGlR2MOpUTT;

		[CompilerGenerated]
		private double eHmR29o9y8p;

		internal static object iJfvLI2TLK3RuhhwpYa5;

		public Rebar Rebar
		{
			[CompilerGenerated]
			get
			{
				return j7vR0tRC272;
			}
			[CompilerGenerated]
			set
			{
				j7vR0tRC272 = value;
			}
		}

		public string TagValue
		{
			[CompilerGenerated]
			get
			{
				return wc5R0zTu5x2;
			}
			[CompilerGenerated]
			set
			{
				wc5R0zTu5x2 = value;
			}
		}

		public bool IsDot
		{
			[CompilerGenerated]
			get
			{
				return vT7R2V5LvtK;
			}
			[CompilerGenerated]
			set
			{
				vT7R2V5LvtK = value;
			}
		}

		public XYZ LeaderEnd
		{
			[CompilerGenerated]
			get
			{
				return Wg1R2n56NZw;
			}
			[CompilerGenerated]
			set
			{
				Wg1R2n56NZw = value;
			}
		}

		public double RebarViewY
		{
			[CompilerGenerated]
			get
			{
				return vuwR2sOiTCR;
			}
			[CompilerGenerated]
			set
			{
				vuwR2sOiTCR = value;
			}
		}

		public double RebarViewZ
		{
			[CompilerGenerated]
			get
			{
				return zrFR2HGtvZu;
			}
			[CompilerGenerated]
			set
			{
				zrFR2HGtvZu = value;
			}
		}

		public double? AnchorMinU
		{
			[CompilerGenerated]
			get
			{
				return NvoR2UAnabK;
			}
			[CompilerGenerated]
			set
			{
				NvoR2UAnabK = value;
			}
		}

		public double? AnchorMaxU
		{
			[CompilerGenerated]
			get
			{
				return CYYR2LSUOrF;
			}
			[CompilerGenerated]
			set
			{
				CYYR2LSUOrF = value;
			}
		}

		public bool IsMraTarget
		{
			[CompilerGenerated]
			get
			{
				return SARR2C1vA0w;
			}
			[CompilerGenerated]
			set
			{
				SARR2C1vA0w = value;
			}
		}

		public Element TagType
		{
			[CompilerGenerated]
			get
			{
				return XusR2ir6dWa;
			}
			[CompilerGenerated]
			set
			{
				XusR2ir6dWa = value;
			}
		}

		public Reference TagReference
		{
			[CompilerGenerated]
			get
			{
				return P88R2eLO00d;
			}
			[CompilerGenerated]
			set
			{
				P88R2eLO00d = value;
			}
		}

		public bool IsLeft
		{
			[CompilerGenerated]
			get
			{
				return iT2R2llq73K;
			}
			[CompilerGenerated]
			set
			{
				iT2R2llq73K = value;
			}
		}

		public double TargetViewY
		{
			[CompilerGenerated]
			get
			{
				return TGlR2MOpUTT;
			}
			[CompilerGenerated]
			set
			{
				TGlR2MOpUTT = value;
			}
		}

		public double CurrentTagX
		{
			[CompilerGenerated]
			get
			{
				return eHmR29o9y8p;
			}
			[CompilerGenerated]
			set
			{
				eHmR29o9y8p = value;
			}
		}

		internal static bool COhria2TCkKW9FrPFNMA()
		{
			return iJfvLI2TLK3RuhhwpYa5 == null;
		}
	}

	private class cjPEijR2xCaMjlxLlE2v
	{
		[CompilerGenerated]
		private Rebar gaTR2mXhNgt;

		[CompilerGenerated]
		private Reference VubR2jQ8sKC;

		[CompilerGenerated]
		private XYZ ed9R2NsO9qe;

		[CompilerGenerated]
		private double J5uR2cxvXXA;

		[CompilerGenerated]
		private double psZR2Tt4VRL;

		[CompilerGenerated]
		private double TsgR23Ty9ua;

		[CompilerGenerated]
		private ElementId WBQR2ZOGuJr;

		[CompilerGenerated]
		private string OSjR2PJacMb;

		private static object bQvHWn2TeiIhZalKQoMr;

		public Rebar Rebar
		{
			[CompilerGenerated]
			get
			{
				return gaTR2mXhNgt;
			}
			[CompilerGenerated]
			set
			{
				gaTR2mXhNgt = value;
			}
		}

		public Reference Ref
		{
			[CompilerGenerated]
			get
			{
				return VubR2jQ8sKC;
			}
			[CompilerGenerated]
			set
			{
				VubR2jQ8sKC = value;
			}
		}

		public XYZ Pt
		{
			[CompilerGenerated]
			get
			{
				return ed9R2NsO9qe;
			}
			[CompilerGenerated]
			set
			{
				ed9R2NsO9qe = value;
			}
		}

		public double U
		{
			[CompilerGenerated]
			get
			{
				return J5uR2cxvXXA;
			}
			[CompilerGenerated]
			set
			{
				J5uR2cxvXXA = value;
			}
		}

		public double V
		{
			[CompilerGenerated]
			get
			{
				return psZR2Tt4VRL;
			}
			[CompilerGenerated]
			set
			{
				psZR2Tt4VRL = value;
			}
		}

		public double Diameter
		{
			[CompilerGenerated]
			get
			{
				return TsgR23Ty9ua;
			}
			[CompilerGenerated]
			set
			{
				TsgR23Ty9ua = value;
			}
		}

		public ElementId Id
		{
			[CompilerGenerated]
			get
			{
				return WBQR2ZOGuJr;
			}
			[CompilerGenerated]
			set
			{
				WBQR2ZOGuJr = value;
			}
		}

		public string RebarNumber
		{
			[CompilerGenerated]
			get
			{
				return OSjR2PJacMb;
			}
			[CompilerGenerated]
			set
			{
				OSjR2PJacMb = value;
			}
		}

		internal static bool VC8hy52Tljf37rJdcnrw()
		{
			return bQvHWn2TeiIhZalKQoMr == null;
		}
	}

	private class NPMbtTR2RrUeje8D53le
	{
		[CompilerGenerated]
		private double BQbR2J9Ricf;

		[CompilerGenerated]
		private double LcXR2DBUneA;

		[CompilerGenerated]
		private string BeVR2bZP9cx;

		[CompilerGenerated]
		private ElementId E0rR2vPcelC;

		[CompilerGenerated]
		private List<cjPEijR2xCaMjlxLlE2v> qgHR2B9AFFD = new List<cjPEijR2xCaMjlxLlE2v>();

		private static object HQ45oU2T9UNFITGFqpyh;

		public double V
		{
			[CompilerGenerated]
			get
			{
				return BQbR2J9Ricf;
			}
			[CompilerGenerated]
			set
			{
				BQbR2J9Ricf = value;
			}
		}

		public double Diameter
		{
			[CompilerGenerated]
			get
			{
				return LcXR2DBUneA;
			}
			[CompilerGenerated]
			set
			{
				LcXR2DBUneA = value;
			}
		}

		public string RebarNumber
		{
			[CompilerGenerated]
			get
			{
				return BeVR2bZP9cx;
			}
			[CompilerGenerated]
			set
			{
				BeVR2bZP9cx = value;
			}
		}

		public ElementId RebarId
		{
			[CompilerGenerated]
			get
			{
				return E0rR2vPcelC;
			}
			[CompilerGenerated]
			set
			{
				E0rR2vPcelC = value;
			}
		}

		public List<cjPEijR2xCaMjlxLlE2v> Bars
		{
			[CompilerGenerated]
			get
			{
				return qgHR2B9AFFD;
			}
			[CompilerGenerated]
			set
			{
				qgHR2B9AFFD = value;
			}
		}

		internal static bool swlMH22TxJyNYvllBwg9()
		{
			return HQ45oU2T9UNFITGFqpyh == null;
		}
	}

	private class qDrXG7R2GZtFbHZlDNqE
	{
		[CompilerGenerated]
		private NPMbtTR2RrUeje8D53le yrsR2h5R2kf;

		[CompilerGenerated]
		private double px5R2wRKwWa;

		[CompilerGenerated]
		private bool Ou8R2QHujC5;

		internal static object Tvrl4T2Tjqw8ltA9suWC;

		public NPMbtTR2RrUeje8D53le Group
		{
			[CompilerGenerated]
			get
			{
				return yrsR2h5R2kf;
			}
			[CompilerGenerated]
			set
			{
				yrsR2h5R2kf = value;
			}
		}

		public double TargetV
		{
			[CompilerGenerated]
			get
			{
				return px5R2wRKwWa;
			}
			[CompilerGenerated]
			set
			{
				px5R2wRKwWa = value;
			}
		}

		public bool IsTop
		{
			[CompilerGenerated]
			get
			{
				return Ou8R2QHujC5;
			}
			[CompilerGenerated]
			set
			{
				Ou8R2QHujC5 = value;
			}
		}

		internal static bool h3chf62TNqhlEoJlEskk()
		{
			return Tvrl4T2Tjqw8ltA9suWC == null;
		}
	}

	private class Vf8t5TR26hhiVIAj9Vty
	{
		[CompilerGenerated]
		private string MOVR2rj7osl = "";

		[CompilerGenerated]
		private double xGNR2XxnK2X;

		[CompilerGenerated]
		private double kQlR20nIRLu;

		[CompilerGenerated]
		private double oZSR22cGVsF;

		[CompilerGenerated]
		private double rvAR2fk36JV;

		[CompilerGenerated]
		private Action<double> A5BR2IH6H04;

		internal static object RSOLKy2TTymK03HkJfPE;

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return MOVR2rj7osl;
			}
			[CompilerGenerated]
			set
			{
				MOVR2rj7osl = value;
			}
		}

		public double AnchorU
		{
			[CompilerGenerated]
			get
			{
				return xGNR2XxnK2X;
			}
			[CompilerGenerated]
			set
			{
				xGNR2XxnK2X = value;
			}
		}

		public double AnchorV
		{
			[CompilerGenerated]
			get
			{
				return kQlR20nIRLu;
			}
			[CompilerGenerated]
			set
			{
				kQlR20nIRLu = value;
			}
		}

		public double IdealV
		{
			[CompilerGenerated]
			get
			{
				return oZSR22cGVsF;
			}
			[CompilerGenerated]
			set
			{
				oZSR22cGVsF = value;
			}
		}

		public double TargetV
		{
			[CompilerGenerated]
			get
			{
				return rvAR2fk36JV;
			}
			[CompilerGenerated]
			set
			{
				rvAR2fk36JV = value;
			}
		}

		public Action<double> PlaceAction
		{
			[CompilerGenerated]
			get
			{
				return A5BR2IH6H04;
			}
			[CompilerGenerated]
			set
			{
				A5BR2IH6H04 = value;
			}
		}

		internal static bool U6Kh232T36mqWvvpQhsx()
		{
			return RSOLKy2TTymK03HkJfPE == null;
		}
	}

	private class StirrupInfo
	{
		[CompilerGenerated]
		private Rebar qCAR2y1EI89;

		[CompilerGenerated]
		private double e8uR2SkBZPA;

		[CompilerGenerated]
		private double u4AR2WjvUaD;

		[CompilerGenerated]
		private double YPGR28gWLyr;

		[CompilerGenerated]
		private double qo1R250LDPr;

		[CompilerGenerated]
		private double s3vR2uKCT8A;

		[CompilerGenerated]
		private double VA0R215Sto7;

		[CompilerGenerated]
		private double gO6R27L9tWc;

		[CompilerGenerated]
		private double oIXR2OfctaK;

		[CompilerGenerated]
		private bool Im5R2qhuWbn;

		[CompilerGenerated]
		private bool bDvR2gcjU9I;

		[CompilerGenerated]
		private Reference P4SR2aSZ7V1;

		[CompilerGenerated]
		private Reference RVUR2KkrO2G;

		[CompilerGenerated]
		private double ImmR2EiQPoA;

		[CompilerGenerated]
		private Reference jHYR24V1Dr6;

		[CompilerGenerated]
		private double hW5R2ovuVbJ;

		[CompilerGenerated]
		private Reference xyMR2kh4DFA;

		[CompilerGenerated]
		private double ffER2AQpaHO;

		[CompilerGenerated]
		private Reference aiaR2FBChhg;

		[CompilerGenerated]
		private double e7vR2Y24gJ5;

		[CompilerGenerated]
		private double aZdR2d8bxwR;

		[CompilerGenerated]
		private XYZ BKWR2pwpGmU;

		[CompilerGenerated]
		private double flyR2tCs09r;

		internal static object YSJhvO2TPFCLeBEVCqfO;

		public Rebar Rebar
		{
			[CompilerGenerated]
			get
			{
				return qCAR2y1EI89;
			}
			[CompilerGenerated]
			set
			{
				qCAR2y1EI89 = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return e8uR2SkBZPA;
			}
			[CompilerGenerated]
			set
			{
				e8uR2SkBZPA = value;
			}
		}

		public double Height
		{
			[CompilerGenerated]
			get
			{
				return u4AR2WjvUaD;
			}
			[CompilerGenerated]
			set
			{
				u4AR2WjvUaD = value;
			}
		}

		public double CenterU
		{
			[CompilerGenerated]
			get
			{
				return YPGR28gWLyr;
			}
			[CompilerGenerated]
			set
			{
				YPGR28gWLyr = value;
			}
		}

		public double CenterV
		{
			[CompilerGenerated]
			get
			{
				return qo1R250LDPr;
			}
			[CompilerGenerated]
			set
			{
				qo1R250LDPr = value;
			}
		}

		public double MinU
		{
			[CompilerGenerated]
			get
			{
				return s3vR2uKCT8A;
			}
			[CompilerGenerated]
			set
			{
				s3vR2uKCT8A = value;
			}
		}

		public double MaxU
		{
			[CompilerGenerated]
			get
			{
				return VA0R215Sto7;
			}
			[CompilerGenerated]
			set
			{
				VA0R215Sto7 = value;
			}
		}

		public double MinV
		{
			[CompilerGenerated]
			get
			{
				return gO6R27L9tWc;
			}
			[CompilerGenerated]
			set
			{
				gO6R27L9tWc = value;
			}
		}

		public double MaxV
		{
			[CompilerGenerated]
			get
			{
				return oIXR2OfctaK;
			}
			[CompilerGenerated]
			set
			{
				oIXR2OfctaK = value;
			}
		}

		public bool IsHorizontalCLink
		{
			[CompilerGenerated]
			get
			{
				return Im5R2qhuWbn;
			}
			[CompilerGenerated]
			set
			{
				Im5R2qhuWbn = value;
			}
		}

		public bool IsVerticalCLink
		{
			[CompilerGenerated]
			get
			{
				return bDvR2gcjU9I;
			}
			[CompilerGenerated]
			set
			{
				bDvR2gcjU9I = value;
			}
		}

		public Reference TaggableRef
		{
			[CompilerGenerated]
			get
			{
				return P4SR2aSZ7V1;
			}
			[CompilerGenerated]
			set
			{
				P4SR2aSZ7V1 = value;
			}
		}

		public Reference LeftVerticalRef
		{
			[CompilerGenerated]
			get
			{
				return RVUR2KkrO2G;
			}
			[CompilerGenerated]
			set
			{
				RVUR2KkrO2G = value;
			}
		}

		public double LeftVerticalU
		{
			[CompilerGenerated]
			get
			{
				return ImmR2EiQPoA;
			}
			[CompilerGenerated]
			set
			{
				ImmR2EiQPoA = value;
			}
		}

		public Reference RightVerticalRef
		{
			[CompilerGenerated]
			get
			{
				return jHYR24V1Dr6;
			}
			[CompilerGenerated]
			set
			{
				jHYR24V1Dr6 = value;
			}
		}

		public double RightVerticalU
		{
			[CompilerGenerated]
			get
			{
				return hW5R2ovuVbJ;
			}
			[CompilerGenerated]
			set
			{
				hW5R2ovuVbJ = value;
			}
		}

		public Reference MainVerticalRef
		{
			[CompilerGenerated]
			get
			{
				return xyMR2kh4DFA;
			}
			[CompilerGenerated]
			set
			{
				xyMR2kh4DFA = value;
			}
		}

		public double MainVerticalU
		{
			[CompilerGenerated]
			get
			{
				return ffER2AQpaHO;
			}
			[CompilerGenerated]
			set
			{
				ffER2AQpaHO = value;
			}
		}

		public Reference MainHorizontalRef
		{
			[CompilerGenerated]
			get
			{
				return aiaR2FBChhg;
			}
			[CompilerGenerated]
			set
			{
				aiaR2FBChhg = value;
			}
		}

		public double MainHorizontalV
		{
			[CompilerGenerated]
			get
			{
				return e7vR2Y24gJ5;
			}
			[CompilerGenerated]
			set
			{
				e7vR2Y24gJ5 = value;
			}
		}

		public double MainHorizontalU
		{
			[CompilerGenerated]
			get
			{
				return aZdR2d8bxwR;
			}
			[CompilerGenerated]
			set
			{
				aZdR2d8bxwR = value;
			}
		}

		public XYZ BestCenter
		{
			[CompilerGenerated]
			get
			{
				return BKWR2pwpGmU;
			}
			[CompilerGenerated]
			set
			{
				BKWR2pwpGmU = value;
			}
		}

		public double StirrupW
		{
			[CompilerGenerated]
			get
			{
				return flyR2tCs09r;
			}
			[CompilerGenerated]
			set
			{
				flyR2tCs09r = value;
			}
		}

		internal static bool wEMURo2TRX1b0kT1y5J2()
		{
			return YSJhvO2TPFCLeBEVCqfO == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public List<double> n7dRfTLLxTR;

		public double urmRf30j5VZ;

		public double Kn7RfZJaw1o;

		private static _003C_003Ec__DisplayClass15_0 YUxX9f2T8DG0JPDHrAMU;

		internal bool ssTRfNHRC3f(double y)
		{
			if (n7dRfTLLxTR == null || n7dRfTLLxTR.Count == 0)
			{
				return false;
			}
			return n7dRfTLLxTR.Any((double occ) => Math.Abs(y - occ) < urmRf30j5VZ);
		}

		internal double bd9RfcpniK2(double s)
		{
			return Math.Abs(s - Kn7RfZJaw1o);
		}

		internal static bool USeVy92T5kiUiHAHmftP()
		{
			return YUxX9f2T8DG0JPDHrAMU == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass16_0
	{
		public List<double> wGPRfBfhPqH;

		public double i9kRfGlR4FD;

		public double FkTRfh9FmMl;

		public double qngRfwJQAN2;

		internal static _003C_003Ec__DisplayClass16_0 jOCRn12Tqh1li3WITjsY;

		internal bool vUsRfDDRKYp(double y)
		{
			return wGPRfBfhPqH.Any((double occ) => Math.Abs(y - occ) < i9kRfGlR4FD);
		}

		internal double z7bRfbvD9Ya(double occ)
		{
			return Math.Abs(FkTRfh9FmMl - occ);
		}

		internal double ssxRfvHEuSL(double c)
		{
			return Math.Abs(c - qngRfwJQAN2);
		}

		internal static bool MUwT6P2TgJK6P5nhbvxk()
		{
			return jOCRn12Tqh1li3WITjsY == null;
		}
	}

	private readonly List<(ElementId, ElementId, string)> QpHi6GxJoKj = new List<(ElementId, ElementId, string)>();

	private int dARi6huY6ef;

	internal static object emQxnmQsMA5PFHMd93cK;

	internal static void Log(string message)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(Path.Combine(text, "AutoDimMongBang.log"), $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}\r\n", Encoding.UTF8);
		}
		catch
		{
		}
	}

	private static double Sh4iQAAHldt(Element element_0, string[] string_0)
	{
		if (element_0 != null)
		{
			string[] array = string_0;
			foreach (string name in array)
			{
				Parameter parameter = element_0.LookupParameter(name);
				if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
				{
					return parameter.AsDouble();
				}
			}
			ElementId typeId = element_0.GetTypeId();
			if (typeId != null && typeId != ElementId.InvalidElementId)
			{
				Element element = element_0.Document.GetElement(typeId);
				if (element != null)
				{
					array = string_0;
					foreach (string name2 in array)
					{
						Parameter parameter2 = element.LookupParameter(name2);
						if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.Double)
						{
							return parameter2.AsDouble();
						}
					}
				}
			}
			return -1.0;
		}
		return -1.0;
	}

	public void NksiQFJGOht(Document document_0, ViewSection viewSection_0, Element element_0, Element element_1, double double_0, double double_1, Element element_2)
	{
		Options options = new Options
		{
			ComputeReferences = true
		};
		List<Solid> list = new List<Solid>();
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement != null)
		{
			Iasi6Z4ilPc(document_0, geometryElement, list);
		}
		if (!list.Any() && element_0 is FamilyInstance familyInstance)
		{
			try
			{
				Iasi6Z4ilPc(document_0, familyInstance.GetOriginalGeometry(options), list);
			}
			catch
			{
			}
		}
		if (!list.Any())
		{
			return;
		}
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ origin = viewSection_0.Origin;
		List<XYZ> list2 = new List<XYZ>();
		GraphicsStyle graphicsStyle = TOXiQYcgKS8(document_0);
		ReferenceArray referenceArray = new ReferenceArray();
		ReferenceArray referenceArray2 = new ReferenceArray();
		List<ElementId> list3 = new List<ElementId>();
		List<ElementId> list4 = new List<ElementId>();
		double num = Sh4iQAAHldt(element_0, new string[7] { "b_dam", "b dầm", "b dầm móng", "Beam Width", "Hd", "Hd_ChieuCaoDam", "B_Dam" });
		Sh4iQAAHldt(element_0, new string[6] { "Width", "b", "B", "Rộng", "Bề rộng", "B_ChieuRongMong" });
		double num2 = Sh4iQAAHldt(element_0, new string[7] { "Thickness", "h", "H", "Cao", "Chiều cao", "Foundation Thickness", "H_ChieuCaoMong" });
		double num3 = Sh4iQAAHldt(element_0, new string[3] { "h1", "H1", "H1_ChieuCaoMong" });
		double num4 = Sh4iQAAHldt(element_0, new string[3] { "h2", "H2", "H2_ChieuCaoMong" });
		double num5 = Sh4iQAAHldt(element_0, new string[3] { "h3", "H3", "H3_ChieuCaoCoMong" });
		double num6 = Sh4iQAAHldt(element_0, new string[8] { "B1", "b1", "B1_CanhMong", "b_trai", "cánh trái", "Cánh trái", "CanhTrai", "b1_CanhMong" });
		double num7 = Sh4iQAAHldt(element_0, new string[8] { "B2", "b2", "B2_CanhMong", "b_phai", "cánh phải", "Cánh phải", "CanhPhai", "b2_CanhMong" });
		double num8 = double.MinValue;
		double num9 = double.MaxValue;
		List<double> list5 = new List<double>();
		List<double> list6 = new List<double>();
		foreach (Solid item3 in list)
		{
			if (item3 == null)
			{
				continue;
			}
			foreach (Face face in item3.Faces)
			{
				if (!(face is PlanarFace planarFace))
				{
					continue;
				}
				double num10 = planarFace.FaceNormal.DotProduct(upDirection);
				planarFace.FaceNormal.DotProduct(rightDirection);
				double num11 = (planarFace.Origin - origin).DotProduct(upDirection);
				if (!(num10 <= 0.85) && num11 > num8)
				{
					num8 = num11;
				}
				if (!(num10 >= -0.85))
				{
					list5.Add(num11);
				}
				foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
				{
					foreach (Edge item4 in edgeLoop)
					{
						XYZ[] array = Jlqi6RD39JG(item4);
						for (int i = 0; i < array.Length; i++)
						{
							double num12 = (array[i] - origin).DotProduct(upDirection);
							if (!(num12 <= num8))
							{
								num8 = num12;
							}
							if (!(num12 >= num9))
							{
								num9 = num12;
							}
						}
					}
				}
			}
		}
		if (num8 == double.MinValue || num9 == double.MaxValue)
		{
			return;
		}
		double num13 = double.MinValue;
		double num14 = double.MaxValue;
		foreach (Solid item5 in list)
		{
			if (item5 == null)
			{
				continue;
			}
			foreach (Face face2 in item5.Faces)
			{
				if (!(face2 is PlanarFace planarFace2))
				{
					continue;
				}
				double value = planarFace2.FaceNormal.DotProduct(rightDirection);
				if (!(Math.Abs(planarFace2.FaceNormal.DotProduct(upDirection)) < 0.25) || !(Math.Abs(value) > 0.75))
				{
					continue;
				}
				double num15 = double.MinValue;
				foreach (EdgeArray edgeLoop2 in planarFace2.EdgeLoops)
				{
					foreach (Edge item6 in edgeLoop2)
					{
						XYZ[] array = Jlqi6RD39JG(item6);
						for (int i = 0; i < array.Length; i++)
						{
							double num16 = (array[i] - origin).DotProduct(upDirection);
							if (!(num16 <= num15))
							{
								num15 = num16;
							}
						}
					}
				}
				if (num15 > num8 - 250.0 / 381.0)
				{
					double item = (planarFace2.Origin - origin).DotProduct(rightDirection);
					list6.Add(item);
				}
			}
		}
		if (list6.Count >= 2)
		{
			List<double> list7 = NPFi6JJbQ16(list6, 0.049212598425196846);
			if (list7.Count >= 2)
			{
				num13 = list7.Min();
				num14 = list7.Max();
			}
		}
		if (num13 == double.MinValue || num14 == double.MaxValue || num14 - num13 < 75.0 / 127.0)
		{
			try
			{
				StirrupInfo stirrupInfo = (from s in (from r in (from Rebar r in new FilteredElementCollector(document_0, viewSection_0.Id).OfClass(typeof(Rebar))
							where !r.IsHidden(viewSection_0)
							select r).ToList()
						where EOLi6Nf0Obu(r, viewSection_0)
						select Qlli6H5uktp(document_0, viewSection_0, r, 1.0, 2.0)).ToList()
					orderby s.Height * s.Width descending
					select s).FirstOrDefault();
				if (stirrupInfo != null)
				{
					double num17 = 0.11482939632545931;
					num13 = stirrupInfo.MinU - num17;
					num14 = stirrupInfo.MaxU + num17;
				}
			}
			catch
			{
			}
		}
		if (num13 == double.MinValue || num14 == double.MaxValue || num14 - num13 < 75.0 / 127.0)
		{
			double num18 = ((num <= 0.0) ? 0.9842519685039369 : num);
			num13 = (0.0 - num18) / 2.0;
			num14 = num18 / 2.0;
		}
		double num19 = num9;
		double num20 = num9;
		bool flag = false;
		if (list5.Any())
		{
			List<double> list8 = NPFi6JJbQ16(list5, 25.0 / 762.0);
			if (list8.Count >= 2)
			{
				double num21 = list8[0];
				double num22 = list8[1];
				double num23 = num22 - num21;
				if (num23 >= 50.0 / 381.0 && !(num23 > 625.0 / 762.0))
				{
					num20 = num21;
					num19 = num22;
					flag = true;
				}
			}
		}
		if (!flag && !(num2 <= 0.0))
		{
			double num24 = num8 - num2;
			if (num24 > num9 + 50.0 / 381.0 && num24 < num9 + 625.0 / 762.0)
			{
				num19 = num24;
				num20 = num9;
				flag = true;
			}
		}
		double num25 = double.MinValue;
		double num26 = double.MinValue;
		if (!(num3 <= 0.0))
		{
			num25 = num19 + num3;
		}
		if (num3 <= 0.0 || !(num4 > 0.0))
		{
			if (!(num5 <= 0.0))
			{
				num26 = num8 - num5;
			}
		}
		else
		{
			num26 = num19 + num3 + num4;
		}
		if (num25 == double.MinValue || num26 == double.MinValue)
		{
			double num27 = double.MaxValue;
			double num28 = double.MinValue;
			bool flag2 = false;
			foreach (Solid item7 in list)
			{
				if (item7 == null)
				{
					continue;
				}
				foreach (Face face3 in item7.Faces)
				{
					if (!(face3 is PlanarFace planarFace3))
					{
						continue;
					}
					double value2 = planarFace3.FaceNormal.DotProduct(upDirection);
					double value3 = planarFace3.FaceNormal.DotProduct(rightDirection);
					if (!(Math.Abs(value2) > 0.15) || !(Math.Abs(value2) < 0.95) || !(Math.Abs(value3) > 0.15) || !(Math.Abs(value3) < 0.95))
					{
						continue;
					}
					foreach (EdgeArray edgeLoop3 in planarFace3.EdgeLoops)
					{
						foreach (Edge item8 in edgeLoop3)
						{
							XYZ[] array = Jlqi6RD39JG(item8);
							for (int i = 0; i < array.Length; i++)
							{
								double num29 = (array[i] - origin).DotProduct(upDirection);
								if (!(num29 >= num27))
								{
									num27 = num29;
								}
								if (!(num29 <= num28))
								{
									num28 = num29;
								}
								flag2 = true;
							}
						}
					}
				}
			}
			if (flag2 && num28 > num27 + 0.09842519685039369)
			{
				if (num25 == double.MinValue)
				{
					num25 = num27;
				}
				if (num26 == double.MinValue)
				{
					num26 = num28;
				}
			}
		}
		double num30 = num8;
		double num31 = num30 - num19;
		if (num25 == double.MinValue || num25 <= num19 + 25.0 / 381.0)
		{
			num25 = num19 + num31 * 0.35;
		}
		if (num26 == double.MinValue || num26 <= num25 + 25.0 / 381.0 || num26 >= num30 - 25.0 / 381.0)
		{
			num26 = num19 + num31 * 0.65;
		}
		List<double> list9 = new List<double>();
		List<double> list10 = new List<double>();
		foreach (Solid item9 in list)
		{
			if (item9 == null)
			{
				continue;
			}
			foreach (Face face4 in item9.Faces)
			{
				if (!(face4 is PlanarFace planarFace4))
				{
					continue;
				}
				foreach (EdgeArray edgeLoop4 in planarFace4.EdgeLoops)
				{
					foreach (Edge item10 in edgeLoop4)
					{
						XYZ[] array = Jlqi6RD39JG(item10);
						foreach (XYZ obj3 in array)
						{
							double item2 = (obj3 - origin).DotProduct(rightDirection);
							if ((obj3 - origin).DotProduct(upDirection) < num19 + 0.049212598425196846)
							{
								list10.Add(item2);
							}
							else
							{
								list9.Add(item2);
							}
						}
					}
				}
			}
		}
		double num32 = ((!list9.Any()) ? num13 : list9.Min());
		double num33 = (list9.Any() ? list9.Max() : num14);
		double num34 = 0.39370078740157477;
		bool flag3 = num13 != double.MinValue && num13 - num32 > num34;
		bool flag4 = num14 != double.MaxValue && num33 - num14 > num34;
		if (!flag3 || !flag4)
		{
			try
			{
				foreach (Rebar item11 in (from Rebar r in new FilteredElementCollector(document_0, viewSection_0.Id).OfClass(typeof(Rebar))
					where !r.IsHidden(viewSection_0)
					select r).ToList())
				{
					Parameter parameter = item11.LookupParameter("@HT_RebarTag");
					string text = ((parameter != null) ? (parameter.AsString() ?? "").ToLower() : "");
					if (!text.Contains("bản móng") && !text.Contains("ban mong"))
					{
						continue;
					}
					foreach (Curve centerlineCurf in item11.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0))
					{
						double num35 = (centerlineCurf.GetEndPoint(0) - origin).DotProduct(rightDirection);
						double num36 = (centerlineCurf.GetEndPoint(1) - origin).DotProduct(rightDirection);
						if (!flag3 && num13 != double.MinValue && (num13 - num35 > num34 || num13 - num36 > num34))
						{
							flag3 = true;
						}
						if (!flag4 && num14 != double.MaxValue && (!(num35 - num14 <= num34) || num36 - num14 > num34))
						{
							flag4 = true;
						}
					}
				}
			}
			catch
			{
			}
		}
		if (!flag3 && !flag4 && (!(num6 <= 0.0) || num7 > 0.0))
		{
			double num37 = ((num <= 0.0) ? (num14 - num13) : num) / 2.0;
			if (!(num6 - num37 <= num34))
			{
				flag3 = true;
			}
			if (num7 - num37 > num34)
			{
				flag4 = true;
			}
		}
		if (!flag3)
		{
			num32 = num13;
		}
		if (!flag4)
		{
			num33 = num14;
		}
		double num38 = num32;
		double num39 = num33;
		bool flag5 = false;
		bool flag6 = false;
		if (flag && list10.Any())
		{
			double num40 = list10.Min();
			double num41 = list10.Max();
			flag5 = !(num32 - num40 < 50.0 / 381.0) && num32 - num40 <= 625.0 / 762.0;
			flag6 = !(num41 - num33 < 50.0 / 381.0) && num41 - num33 <= 625.0 / 762.0;
			num38 = (flag5 ? num40 : num32);
			num39 = ((!flag6) ? num33 : num41);
		}
		List<XYZ> list11 = new List<XYZ>();
		list11.Add(new XYZ(num13, num30, 0.0));
		list11.Add(new XYZ(num14, num30, 0.0));
		if (!flag4)
		{
			list11.Add(new XYZ(num14, num19, 0.0));
		}
		else
		{
			if (num26 < num30 - 0.049212598425196846)
			{
				list11.Add(new XYZ(num14, num26, 0.0));
			}
			list11.Add(new XYZ(num33, num25, 0.0));
			list11.Add(new XYZ(num33, num19, 0.0));
		}
		list11.Add(new XYZ(num32, num19, 0.0));
		if (!flag3)
		{
			list11.Add(new XYZ(num13, num30, 0.0));
		}
		else
		{
			list11.Add(new XYZ(num32, num25, 0.0));
			if (num26 < num30 - 0.049212598425196846)
			{
				list11.Add(new XYZ(num13, num26, 0.0));
			}
			list11.Add(new XYZ(num13, num30, 0.0));
		}
		for (int num42 = 0; num42 < list11.Count - 1; num42++)
		{
			XYZ xYZ = origin + list11[num42].X * rightDirection + list11[num42].Y * upDirection;
			XYZ xYZ2 = origin + list11[num42 + 1].X * rightDirection + list11[num42 + 1].Y * upDirection;
			if (xYZ.DistanceTo(xYZ2) <= 0.01)
			{
				continue;
			}
			try
			{
				DetailCurve detailCurve = document_0.Create.NewDetailCurve(viewSection_0, Line.CreateBound(xYZ, xYZ2));
				if (element_2 is GraphicsStyle lineStyle)
				{
					detailCurve.LineStyle = lineStyle;
				}
				((Element)detailCurve).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
				list3.Add(detailCurve.Id);
			}
			catch
			{
			}
		}
		if (flag)
		{
			List<XYZ> list12 = new List<XYZ>
			{
				new XYZ(num38, num19, 0.0),
				new XYZ(num39, num19, 0.0),
				new XYZ(num39, num20, 0.0),
				new XYZ(num38, num20, 0.0),
				new XYZ(num38, num19, 0.0)
			};
			for (int num43 = 0; num43 < list12.Count - 1; num43++)
			{
				XYZ xYZ3 = origin + list12[num43].X * rightDirection + list12[num43].Y * upDirection;
				XYZ xYZ4 = origin + list12[num43 + 1].X * rightDirection + list12[num43 + 1].Y * upDirection;
				if (!(xYZ3.DistanceTo(xYZ4) > 0.01))
				{
					continue;
				}
				try
				{
					DetailCurve detailCurve2 = document_0.Create.NewDetailCurve(viewSection_0, Line.CreateBound(xYZ3, xYZ4));
					if (element_2 is GraphicsStyle lineStyle2)
					{
						detailCurve2.LineStyle = lineStyle2;
					}
					((Element)detailCurve2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
					list3.Add(detailCurve2.Id);
				}
				catch
				{
				}
			}
		}
		list2.AddRange(list11);
		if (flag)
		{
			list2.Add(new XYZ(num38, num20, 0.0));
			list2.Add(new XYZ(num39, num20, 0.0));
		}
		List<double> list13 = new List<double>();
		if (flag5)
		{
			list13.Add(num38);
		}
		list13.Add(num32);
		if (flag3)
		{
			list13.Add(num13);
		}
		list13.Add(num14);
		if (flag4)
		{
			list13.Add(num33);
		}
		if (flag6)
		{
			list13.Add(num39);
		}
		list13 = NPFi6JJbQ16(list13, 0.016404199475065617);
		List<double> list14 = new List<double>();
		if (flag)
		{
			list14.Add(num20);
		}
		list14.Add(num19);
		if (!(num25 <= num19 + 25.0 / 381.0) && num25 < num30 - 25.0 / 381.0)
		{
			list14.Add(num25);
		}
		if (!(num26 <= num25 + 25.0 / 381.0) && num26 < num30 - 25.0 / 381.0)
		{
			list14.Add(num26);
		}
		list14.Add(num30);
		list14 = NPFi6JJbQ16(list14, 0.016404199475065617);
		if (list13.Count < 2 || list14.Count < 2)
		{
			return;
		}
		double num44 = list13.Min();
		double num45 = list13.Max();
		double num46 = list14.Min();
		double num47 = list14.Max();
		double num48 = 0.02;
		foreach (double x in list13)
		{
			List<double> source = (from p in list2
				where Math.Abs(p.X - x) < 25.0 / 381.0
				select p.Y).ToList();
			double num49 = ((!source.Any()) ? num46 : source.Min());
			XYZ endpoint = origin + x * rightDirection + num49 * upDirection;
			XYZ endpoint2 = origin + x * rightDirection + (num49 - num48) * upDirection;
			try
			{
				DetailCurve detailCurve3 = document_0.Create.NewDetailCurve(viewSection_0, Line.CreateBound(endpoint, endpoint2));
				if (graphicsStyle != null)
				{
					detailCurve3.LineStyle = graphicsStyle;
				}
				((Element)detailCurve3).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
				referenceArray.Append(detailCurve3.GeometryCurve.Reference);
				list4.Add(detailCurve3.Id);
			}
			catch
			{
			}
		}
		bool flag7 = !flag3 || flag4;
		foreach (double OBjRIeqhulv in list14)
		{
			List<double> source2 = (from p in list2
				where Math.Abs(p.Y - OBjRIeqhulv) < 25.0 / 381.0
				select p.X).ToList();
			double num50;
			if (flag7)
			{
				num50 = ((!source2.Any()) ? num45 : source2.Max());
			}
			else
			{
				num50 = (source2.Any() ? source2.Min() : num44);
			}
			XYZ endpoint3 = origin + num50 * rightDirection + OBjRIeqhulv * upDirection;
			XYZ endpoint4 = (flag7 ? (origin + (num50 + num48) * rightDirection + OBjRIeqhulv * upDirection) : (origin + (num50 - num48) * rightDirection + OBjRIeqhulv * upDirection));
			try
			{
				DetailCurve detailCurve4 = document_0.Create.NewDetailCurve(viewSection_0, Line.CreateBound(endpoint3, endpoint4));
				if (graphicsStyle != null)
				{
					detailCurve4.LineStyle = graphicsStyle;
				}
				((Element)detailCurve4).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
				referenceArray2.Append(detailCurve4.GeometryCurve.Reference);
				list4.Add(detailCurve4.Id);
			}
			catch
			{
			}
		}
		document_0.Regenerate();
		double num51 = (double)viewSection_0.Scale * E8Ui6DNiKpH(element_1 as DimensionType);
		double num52 = num45;
		double num53 = num46;
		if (referenceArray.Size >= 2)
		{
			double num54 = Math.Max(double_1, 1.1154855643044619);
			XYZ endpoint5 = origin + num44 * rightDirection + num53 * upDirection - upDirection * num54;
			XYZ endpoint6 = origin + num52 * rightDirection + num53 * upDirection - upDirection * num54;
			try
			{
				Dimension dimension = document_0.Create.NewDimension(viewSection_0, Line.CreateBound(endpoint5, endpoint6), referenceArray);
				if (dimension != null)
				{
					dimension.DimensionType = element_1 as DimensionType;
					try
					{
						dimension.LookupParameter("Comments")?.Set("HT_FoundationDetail");
					}
					catch
					{
					}
					try
					{
						((Element)dimension).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
					}
					catch
					{
					}
				}
				if (referenceArray.Size > 2)
				{
					int index = 0;
					int index2 = referenceArray.Size - 1;
					if (flag5 && referenceArray.Size > 2)
					{
						index = 1;
					}
					if (flag6 && referenceArray.Size > 2)
					{
						index2 = referenceArray.Size - 2;
					}
					ReferenceArray referenceArray3 = new ReferenceArray();
					referenceArray3.Append(referenceArray.get_Item(index));
					referenceArray3.Append(referenceArray.get_Item(index2));
					double num55 = list13[index];
					double num56 = list13[index2];
					XYZ endpoint7 = origin + num55 * rightDirection + num53 * upDirection - upDirection * (num54 + num51);
					XYZ endpoint8 = origin + num56 * rightDirection + num53 * upDirection - upDirection * (num54 + num51);
					Dimension dimension2 = document_0.Create.NewDimension(viewSection_0, Line.CreateBound(endpoint7, endpoint8), referenceArray3);
					if (dimension2 != null)
					{
						dimension2.DimensionType = element_1 as DimensionType;
						try
						{
							dimension2.LookupParameter("Comments")?.Set("HT_FoundationDetail");
						}
						catch
						{
						}
						try
						{
							((Element)dimension2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
		}
		if (referenceArray2.Size < 2)
		{
			return;
		}
		double num57 = Math.Max(double_0, 0.39370078740157477);
		XYZ endpoint9 = (flag7 ? (origin + num52 * rightDirection + num46 * upDirection + rightDirection * num57) : (origin + num44 * rightDirection + num46 * upDirection - rightDirection * num57));
		XYZ endpoint10 = (flag7 ? (origin + num52 * rightDirection + num47 * upDirection + rightDirection * num57) : (origin + num44 * rightDirection + num47 * upDirection - rightDirection * num57));
		try
		{
			Dimension dimension3 = document_0.Create.NewDimension(viewSection_0, Line.CreateBound(endpoint9, endpoint10), referenceArray2);
			if (dimension3 != null)
			{
				dimension3.DimensionType = element_1 as DimensionType;
				try
				{
					dimension3.LookupParameter("Comments")?.Set("HT_FoundationDetail");
				}
				catch
				{
				}
				try
				{
					((Element)dimension3).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
				}
				catch
				{
				}
			}
			if (referenceArray2.Size <= 2)
			{
				return;
			}
			int index3 = 0;
			int index4 = referenceArray2.Size - 1;
			double num58 = list14[1] - list14[0];
			double num59 = 50.0 / 381.0;
			double num60 = 625.0 / 762.0;
			if (list14.Count >= 3 && !(num58 < num59) && num58 <= num60)
			{
				index3 = 1;
			}
			ReferenceArray referenceArray4 = new ReferenceArray();
			referenceArray4.Append(referenceArray2.get_Item(index3));
			referenceArray4.Append(referenceArray2.get_Item(index4));
			double num61 = list14[index3];
			double num62 = list14[index4];
			XYZ endpoint11 = (flag7 ? (origin + num52 * rightDirection + num61 * upDirection + rightDirection * (num57 + num51)) : (origin + num44 * rightDirection + num61 * upDirection - rightDirection * (num57 + num51)));
			XYZ endpoint12 = ((!flag7) ? (origin + num44 * rightDirection + num62 * upDirection - rightDirection * (num57 + num51)) : (origin + num52 * rightDirection + num62 * upDirection + rightDirection * (num57 + num51)));
			Dimension dimension4 = document_0.Create.NewDimension(viewSection_0, Line.CreateBound(endpoint11, endpoint12), referenceArray4);
			if (dimension4 != null)
			{
				dimension4.DimensionType = element_1 as DimensionType;
				try
				{
					dimension4.LookupParameter("Comments")?.Set("HT_FoundationDetail");
				}
				catch
				{
				}
				try
				{
					((Element)dimension4).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch
		{
		}
	}

	private GraphicsStyle TOXiQYcgKS8(Document document_0)
	{
		GraphicsStyle graphicsStyle = null;
		try
		{
			graphicsStyle = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle gs) => gs.GraphicsStyleCategory != null && gs.GraphicsStyleCategory.Id.bqynAg4Pog4() == -2000064);
		}
		catch
		{
		}
		if (graphicsStyle == null)
		{
			try
			{
				Category category = document_0.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
				if (category != null)
				{
					Category category2 = category.SubCategories.Cast<Category>().FirstOrDefault((Category c) => c.Id.bqynAg4Pog4() == -2000064);
					if (category2 != null)
					{
						graphicsStyle = category2.GetGraphicsStyle(GraphicsStyleType.Projection);
					}
				}
			}
			catch
			{
			}
		}
		if (graphicsStyle == null)
		{
			try
			{
				graphicsStyle = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle gs) =>
				{
					if (gs.GraphicsStyleCategory == null || gs.GraphicsStyleType != GraphicsStyleType.Projection)
					{
						return false;
					}
					return gs.Name.Contains("Invisible") || gs.Name.Contains("invisible") || gs.Name.Contains("Đường ẩn") || gs.Name.Contains("duong an") || gs.GraphicsStyleCategory.Name.Contains("Invisible") || gs.GraphicsStyleCategory.Name.Contains("Đường ẩn");
				});
			}
			catch
			{
			}
		}
		return graphicsStyle;
	}

	public void bcpiQdDI1WY(Document document_0, ViewSection viewSection_0, Element element_0, SpotDimensionType spotDimensionType_0, double double_0)
	{
		if (spotDimensionType_0 == null)
		{
			return;
		}
		Options options = new Options
		{
			ComputeReferences = true
		};
		List<Solid> list = new List<Solid>();
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement != null)
		{
			Iasi6Z4ilPc(document_0, geometryElement, list);
		}
		if (!list.Any() && element_0 is FamilyInstance familyInstance)
		{
			try
			{
				Iasi6Z4ilPc(document_0, familyInstance.GetOriginalGeometry(options), list);
			}
			catch
			{
			}
		}
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ origin = viewSection_0.Origin;
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MinValue;
		foreach (Solid item in list)
		{
			if (item == null)
			{
				continue;
			}
			foreach (Edge edge in item.Edges)
			{
				XYZ[] array = Jlqi6RD39JG(edge);
				foreach (XYZ obj2 in array)
				{
					double num4 = (obj2 - origin).DotProduct(rightDirection);
					double num5 = (obj2 - origin).DotProduct(upDirection);
					if (!(num4 >= num))
					{
						num = num4;
					}
					if (!(num4 <= num2))
					{
						num2 = num4;
					}
					if (!(num5 <= num3))
					{
						num3 = num5;
					}
				}
			}
		}
		if (num3 == double.MinValue || num2 == double.MinValue)
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)viewSection_0);
			if (boundingBoxXYZ != null)
			{
				num3 = boundingBoxXYZ.Max.Y;
				num = boundingBoxXYZ.Min.X;
				num2 = boundingBoxXYZ.Max.X;
			}
		}
		if (num3 == double.MinValue || num2 == double.MinValue)
		{
			return;
		}
		double num6 = double.MinValue;
		double num7 = double.MaxValue;
		List<double> list2 = new List<double>();
		foreach (Solid item2 in list)
		{
			if (item2 == null)
			{
				continue;
			}
			foreach (Face face in item2.Faces)
			{
				if (!(face is PlanarFace planarFace))
				{
					continue;
				}
				double value = planarFace.FaceNormal.DotProduct(rightDirection);
				if (!(Math.Abs(planarFace.FaceNormal.DotProduct(upDirection)) < 0.25) || !(Math.Abs(value) > 0.75))
				{
					continue;
				}
				double num8 = double.MinValue;
				foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
				{
					foreach (Edge item3 in edgeLoop)
					{
						XYZ[] array = Jlqi6RD39JG(item3);
						for (int i = 0; i < array.Length; i++)
						{
							double num9 = (array[i] - origin).DotProduct(upDirection);
							if (!(num9 <= num8))
							{
								num8 = num9;
							}
						}
					}
				}
				if (num8 > num3 - 250.0 / 381.0)
				{
					list2.Add((planarFace.Origin - origin).DotProduct(rightDirection));
				}
			}
		}
		if (list2.Count >= 2)
		{
			List<double> list3 = NPFi6JJbQ16(list2, 0.049212598425196846);
			if (list3.Count >= 2)
			{
				num6 = list3.Min();
				num7 = list3.Max();
			}
		}
		bool num10 = num6 != double.MinValue && num6 - num > 0.39370078740157477;
		bool flag = num7 != double.MaxValue && num2 - num7 > 0.39370078740157477;
		bool num11 = !num10 || flag;
		double num12 = Math.Abs(double_0);
		if (!(num12 > 0.0))
		{
			num12 = 0.49212598425196846;
		}
		double num13 = (num11 ? (num2 + num12) : (num - num12));
		XYZ xYZ = origin + num13 * rightDirection + num3 * upDirection;
		double num14 = 125.0 / 762.0;
		XYZ endpoint = xYZ - rightDirection * num14;
		XYZ endpoint2 = xYZ + rightDirection * num14;
		try
		{
			Line geometryCurve = Line.CreateBound(endpoint, endpoint2);
			DetailCurve detailCurve = document_0.Create.NewDetailCurve(viewSection_0, geometryCurve);
			GraphicsStyle graphicsStyle = TOXiQYcgKS8(document_0);
			if (graphicsStyle != null)
			{
				detailCurve.LineStyle = graphicsStyle;
			}
			((Element)detailCurve).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
			document_0.Regenerate();
			double num15 = 0.49212598425196846;
			XYZ xYZ2 = xYZ + upDirection * num15;
			XYZ bend = xYZ + upDirection * 0.24606299212598423;
			SpotDimension spotDimension = null;
			try
			{
				spotDimension = document_0.Create.NewSpotElevation(viewSection_0, detailCurve.GeometryCurve.Reference, xYZ2, bend, xYZ, xYZ, hasLeader: false);
			}
			catch
			{
				spotDimension = document_0.Create.NewSpotElevation(viewSection_0, detailCurve.GeometryCurve.Reference, xYZ, bend, xYZ2, xYZ, hasLeader: true);
			}
			if (spotDimension != null)
			{
				try
				{
					spotDimension.ChangeTypeId(spotDimensionType_0.Id);
				}
				catch
				{
				}
				try
				{
					spotDimension.DimensionType = spotDimensionType_0;
				}
				catch
				{
				}
				try
				{
					spotDimension.LookupParameter("Comments")?.Set("HT_FoundationDetail");
				}
				catch
				{
				}
				try
				{
					((Element)spotDimension).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void fuuiQpCtVHf(Document document_0, ViewSection viewSection_0, Element element_0, AutoDimMongBangTagSettings autoDimMongBangTagSettings_0)
	{
		if (!autoDimMongBangTagSettings_0.IsCreateMainTag && !autoDimMongBangTagSettings_0.IsCreateStirrupTag && !autoDimMongBangTagSettings_0.IsCreateSideTag && !autoDimMongBangTagSettings_0.IsCreateSlabTag)
		{
			return;
		}
		List<Rebar> list = (from Rebar r in new FilteredElementCollector(document_0, viewSection_0.Id).OfClass(typeof(Rebar))
			where !r.IsHidden(viewSection_0)
			select r).ToList();
		if (!list.Any())
		{
			return;
		}
		XYZ rightDirection = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ viewDirection = viewSection_0.ViewDirection;
		XYZ origin = viewSection_0.Origin;
		double num = ((viewSection_0.Scale <= 0) ? 20.0 : ((double)viewSection_0.Scale));
		double num2 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MaxValue;
		double num5 = double.MinValue;
		bool flag = false;
		List<StirrupInfo> list2 = new List<StirrupInfo>();
		foreach (Rebar item12 in list)
		{
			if (EOLi6Nf0Obu(item12, viewSection_0))
			{
				StirrupInfo item = Qlli6H5uktp(document_0, viewSection_0, item12, 1.0, 2.0);
				list2.Add(item);
			}
		}
		StirrupInfo stirrupInfo = (from s in list2
			where !(s.Height < s.Width * 1.05) && s.Width < 1.6404199475065617
			orderby s.Height * s.Width descending
			select s).FirstOrDefault();
		if (stirrupInfo == null)
		{
			stirrupInfo = (from s in list2
				where s.Width < 1.6404199475065617
				orderby s.Height * s.Width descending
				select s).FirstOrDefault();
		}
		if (stirrupInfo != null)
		{
			num2 = stirrupInfo.MinU;
			num3 = stirrupInfo.MaxU;
			num4 = stirrupInfo.MinV;
			num5 = stirrupInfo.MaxV;
			flag = true;
		}
		if (!flag)
		{
			foreach (Rebar item13 in list)
			{
				Parameter parameter = item13.LookupParameter("@HT_RebarTag");
				string text = ((parameter == null) ? "" : (parameter.AsString() ?? "").ToLower());
				if (text.Contains("bản móng") || text.Contains("ban mong") || text.Contains("cấu tạo") || text.Contains("mũ"))
				{
					continue;
				}
				foreach (Curve centerlineCurf in item13.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0))
				{
					XYZ endPoint = centerlineCurf.GetEndPoint(0);
					XYZ endPoint2 = centerlineCurf.GetEndPoint(1);
					double num6 = (endPoint - origin).DotProduct(rightDirection);
					double num7 = (endPoint2 - origin).DotProduct(rightDirection);
					double num8 = (endPoint - origin).DotProduct(upDirection);
					double num9 = (endPoint2 - origin).DotProduct(upDirection);
					if (!(num6 >= num2))
					{
						num2 = num6;
					}
					if (!(num6 <= num3))
					{
						num3 = num6;
					}
					if (!(num7 >= num2))
					{
						num2 = num7;
					}
					if (!(num7 <= num3))
					{
						num3 = num7;
					}
					if (!(num8 >= num4))
					{
						num4 = num8;
					}
					if (!(num8 <= num5))
					{
						num5 = num8;
					}
					if (!(num9 >= num4))
					{
						num4 = num9;
					}
					if (num9 > num5)
					{
						num5 = num9;
					}
				}
			}
		}
		if (stirrupInfo != null && !(num3 - num2 <= 1.6404199475065617))
		{
			num2 = stirrupInfo.MinU;
			num3 = stirrupInfo.MaxU;
		}
		double num10 = double.MinValue;
		double num11 = double.MaxValue;
		double num12 = double.MinValue;
		double num13 = double.MaxValue;
		List<double> list3 = new List<double>();
		if (element_0 != null)
		{
			Options options = new Options
			{
				ComputeReferences = false
			};
			List<Solid> list4 = new List<Solid>();
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				Iasi6Z4ilPc(document_0, geometryElement, list4);
			}
			if (!list4.Any() && element_0 is FamilyInstance familyInstance)
			{
				try
				{
					Iasi6Z4ilPc(document_0, familyInstance.GetOriginalGeometry(options), list4);
				}
				catch
				{
				}
			}
			List<double> list5 = new List<double>();
			List<double> list6 = new List<double>();
			foreach (Solid item14 in list4)
			{
				if (item14 == null)
				{
					continue;
				}
				foreach (Face face in item14.Faces)
				{
					if (!(face is PlanarFace planarFace))
					{
						continue;
					}
					planarFace.FaceNormal.DotProduct(rightDirection);
					if (!(Math.Abs(planarFace.FaceNormal.DotProduct(upDirection)) <= 0.85))
					{
						list5.Add((planarFace.Origin - origin).DotProduct(upDirection));
					}
					foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
					{
						foreach (Edge item15 in edgeLoop)
						{
							XYZ[] array = Jlqi6RD39JG(item15);
							foreach (XYZ obj2 in array)
							{
								double item2 = (obj2 - origin).DotProduct(rightDirection);
								double num15 = (obj2 - origin).DotProduct(upDirection);
								list5.Add(num15);
								list3.Add(item2);
								if (!(num15 <= num10))
								{
									num10 = num15;
								}
								if (!(num15 >= num11))
								{
									num11 = num15;
								}
							}
						}
					}
				}
			}
			if (list5.Any())
			{
				double num16 = list5.Max();
				foreach (Solid item16 in list4)
				{
					if (item16 == null)
					{
						continue;
					}
					foreach (Face face2 in item16.Faces)
					{
						if (!(face2 is PlanarFace planarFace2))
						{
							continue;
						}
						double value = planarFace2.FaceNormal.DotProduct(rightDirection);
						if (!(Math.Abs(planarFace2.FaceNormal.DotProduct(upDirection)) < 0.25) || !(Math.Abs(value) > 0.75))
						{
							continue;
						}
						double num17 = double.MinValue;
						foreach (EdgeArray edgeLoop2 in planarFace2.EdgeLoops)
						{
							foreach (Edge item17 in edgeLoop2)
							{
								XYZ[] array = Jlqi6RD39JG(item17);
								for (int num14 = 0; num14 < array.Length; num14++)
								{
									double num18 = (array[num14] - origin).DotProduct(upDirection);
									if (!(num18 <= num17))
									{
										num17 = num18;
									}
								}
							}
						}
						if (num17 > num16 - 250.0 / 381.0)
						{
							double item3 = (planarFace2.Origin - origin).DotProduct(rightDirection);
							list6.Add(item3);
						}
					}
				}
			}
			if (list6.Count >= 2)
			{
				List<double> list7 = NPFi6JJbQ16(list6, 0.049212598425196846);
				if (list7.Count >= 2)
				{
					num12 = list7.Min();
					num13 = list7.Max();
				}
			}
		}
		double num19 = 0.11482939632545931;
		double num20;
		if (num12 != double.MinValue)
		{
			num20 = num12;
		}
		else
		{
			num20 = ((num2 == double.MaxValue) ? 0.0 : (num2 - num19));
		}
		double num21;
		if (num13 != double.MaxValue)
		{
			num21 = num13;
		}
		else
		{
			num21 = ((num3 != double.MinValue) ? (num3 + num19) : 0.0);
		}
		double num22 = ((num21 <= num20) ? 0.9842519685039369 : (num21 - num20));
		double num23 = ((num10 == double.MinValue) ? (num5 + num19) : num10);
		double num24 = ((num11 == double.MaxValue) ? (num4 - num19) : num11);
		double double_ = ((!(num23 <= num24)) ? (num23 - num24) : 2.2965879265091864);
		foreach (Rebar item18 in list)
		{
			try
			{
				item18.SetUnobscuredInView(viewSection_0, unobscured: true);
			}
			catch
			{
			}
		}
		List<Rebar> list8 = new List<Rebar>();
		List<Rebar> list9 = new List<Rebar>();
		List<Rebar> list10 = new List<Rebar>();
		foreach (Rebar item19 in list)
		{
			Parameter parameter2 = item19.LookupParameter("@HT_RebarTag");
			string text2 = ((parameter2 == null) ? "" : (parameter2.AsString() ?? "").ToLower());
			bool flag2 = false;
			if (text2.Contains("bản móng") || text2.Contains("ban mong") || text2.Contains("dọc móng") || text2.Contains("dọc bản") || text2.Contains("dọc đáy") || text2.Contains("phân bố"))
			{
				flag2 = true;
			}
			else if (text2.Contains("đai") || text2.Contains("chủ") || text2.Contains("gia cường") || text2.Contains("dọc hông") || text2.Contains("giá") || text2.Contains("càng cua"))
			{
				flag2 = false;
			}
			else
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item19).get_BoundingBox((View)viewSection_0);
				if (boundingBoxXYZ != null)
				{
					double num25 = Math.Abs((boundingBoxXYZ.Max - boundingBoxXYZ.Min).DotProduct(rightDirection));
					double num26 = ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - origin).DotProduct(rightDirection);
					double num27 = ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - origin).DotProduct(upDirection);
					if (!(num22 > 0.1) || num25 <= 1.3 * num22)
					{
						if (num27 < num4 + 0.19685039370078738 && (!(num26 >= num2 - 25.0 / 762.0) || num26 > num3 + 25.0 / 762.0))
						{
							flag2 = true;
						}
					}
					else
					{
						flag2 = true;
					}
				}
			}
			if (flag2)
			{
				list8.Add(item19);
			}
			else if (!EOLi6Nf0Obu(item19, viewSection_0))
			{
				list10.Add(item19);
			}
			else
			{
				list9.Add(item19);
			}
		}
		Log($"[TagRebars] Total={list.Count}, Slab={list8.Count}, Stirrup={list9.Count}, Main={list10.Count}");
		double num28 = 0.39370078740157477;
		double num29 = double.MaxValue;
		double num30 = double.MinValue;
		foreach (Rebar item20 in list8)
		{
			try
			{
				foreach (Curve centerlineCurf2 in item20.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0))
				{
					XYZ endPoint3 = centerlineCurf2.GetEndPoint(0);
					XYZ endPoint4 = centerlineCurf2.GetEndPoint(1);
					double num31 = (endPoint3 - origin).DotProduct(rightDirection);
					double num32 = (endPoint4 - origin).DotProduct(rightDirection);
					if (!(num31 >= num29))
					{
						num29 = num31;
					}
					if (!(num31 <= num30))
					{
						num30 = num31;
					}
					if (!(num32 >= num29))
					{
						num29 = num32;
					}
					if (num32 > num30)
					{
						num30 = num32;
					}
				}
			}
			catch
			{
			}
		}
		double num33 = ((list3 != null && list3.Any()) ? list3.Min() : num20);
		double num34 = ((list3 != null && list3.Any()) ? list3.Max() : num21);
		double num35 = ((num12 == double.MinValue) ? 0.0 : Math.Max(0.0, num12 - num33));
		double num36 = ((num13 == double.MaxValue) ? 0.0 : Math.Max(0.0, num34 - num13));
		double num37 = ((num20 != double.MinValue && num29 != double.MaxValue) ? Math.Max(0.0, num20 - num29) : 0.0);
		double num38 = ((num21 != double.MaxValue && num30 != double.MinValue) ? Math.Max(0.0, num30 - num21) : 0.0);
		double num39 = Sh4iQAAHldt(element_0, new string[8] { "B1", "b1", "B1_CanhMong", "b_trai", "cánh trái", "Cánh trái", "CanhTrai", "b1_CanhMong" });
		double num40 = Sh4iQAAHldt(element_0, new string[8] { "B2", "b2", "B2_CanhMong", "b_phai", "cánh phải", "Cánh phải", "CanhPhai", "b2_CanhMong" });
		double num41 = Sh4iQAAHldt(element_0, new string[7] { "b_dam", "b dầm", "b dầm móng", "Beam Width", "Hd", "Hd_ChieuCaoDam", "B_Dam" });
		_ = ((num41 <= 0.0) ? num22 : num41) / 2.0;
		bool flag3 = false;
		bool flag4 = false;
		if (!(num35 <= num28))
		{
			flag3 = true;
		}
		if (!(num36 <= num28))
		{
			flag4 = true;
		}
		if (!flag3 && num37 > num28)
		{
			flag3 = true;
		}
		if (!flag4 && !(num38 <= num28))
		{
			flag4 = true;
		}
		if (!flag3 && !flag4 && (!(num39 <= 0.0) || num40 > 0.0))
		{
			if (num39 > 0.01 || !(num40 > num28))
			{
				if (num40 > 0.01 || !(num39 > num28))
				{
					if (!(num39 <= 0.0) && num40 > 0.0)
					{
						double num42 = num39 - num40;
						if (num42 <= num28)
						{
							if (0.0 - num42 <= num28)
							{
								flag3 = true;
								flag4 = true;
							}
							else
							{
								flag3 = false;
								flag4 = true;
							}
						}
						else
						{
							flag3 = true;
							flag4 = false;
						}
					}
				}
				else
				{
					flag4 = false;
					flag3 = true;
				}
			}
			else
			{
				flag3 = false;
				flag4 = true;
			}
		}
		bool flag5 = flag4 && !flag3;
		bool flag6 = flag3 && !flag4;
		List<string> list11 = new List<string>();
		bool flag7 = false;
		int num43 = ((autoDimMongBangTagSettings_0.MainSideTagPlacementOption != 0) ? autoDimMongBangTagSettings_0.MainSideTagPlacementOption : autoDimMongBangTagSettings_0.MainTagPlacementOption);
		flag7 = num43 == 2 || (num43 != 1 && flag5);
		bool flag8 = flag7;
		if (autoDimMongBangTagSettings_0.IsCreateSlabTag && list8.Count > 0)
		{
			bool NNhRfHx0pBA;
			if (!flag5)
			{
				if (flag6)
				{
					NNhRfHx0pBA = true;
				}
				else if (!(autoDimMongBangTagSettings_0.TagSlabOffsetX >= -1E-06))
				{
					NNhRfHx0pBA = true;
				}
				else if (autoDimMongBangTagSettings_0.TagSlabOffsetX <= 1E-06)
				{
					NNhRfHx0pBA = false;
				}
				else
				{
					NNhRfHx0pBA = false;
				}
			}
			else
			{
				NNhRfHx0pBA = false;
			}
			List<Rebar> list12 = new List<Rebar>();
			foreach (Rebar item21 in list8)
			{
				mY9i6TaDYXL(item21, viewSection_0, out var bool_);
				if (bool_)
				{
					list12.Add(item21);
				}
			}
			Rebar rebar = null;
			XYZ xYZ = null;
			XYZ xYZ2 = null;
			double rebarViewZ = 0.0;
			Reference reference = null;
			double or6RfCDfEXb = (num2 + num3) / 2.0;
			double STpRfUX3M0V = ((num12 != double.MinValue && !(num12 <= num33 + 25.0 / 381.0)) ? (num12 + 0.08202099737532809) : or6RfCDfEXb);
			double METRfLke6hA = ((num13 != double.MaxValue && !(num13 >= num34 - 25.0 / 381.0)) ? (num13 - 0.08202099737532809) : or6RfCDfEXb);
			if (list12.Count > 0)
			{
				List<(Rebar, int, double, double, double, XYZ)> list13 = new List<(Rebar, int, double, double, double, XYZ)>();
				foreach (Rebar item22 in list12)
				{
					int numberOfBarPositions = item22.NumberOfBarPositions;
					for (int num44 = 0; num44 < numberOfBarPositions; num44++)
					{
						try
						{
							if (!Fpti6Cy08ul(item22, viewSection_0, num44))
							{
								continue;
							}
							IList<Curve> list14 = NSqi6iDwceY(item22, bool_0: false, bool_1: false, bool_2: false, MultiplanarOption.IncludeAllMultiplanarCurves, num44);
							if (list14 == null)
							{
								continue;
							}
							foreach (Curve item23 in list14)
							{
								XYZ endPoint5 = item23.GetEndPoint(0);
								XYZ endPoint6 = item23.GetEndPoint(1);
								if (!(endPoint5.DistanceTo(endPoint6) < 0.0001) && !(Math.Abs((endPoint6 - endPoint5).Normalize().DotProduct(viewDirection)) <= 0.75))
								{
									double num45 = (endPoint5 - origin).DotProduct(viewDirection);
									double num46 = (endPoint6 - origin).DotProduct(viewDirection);
									XYZ xYZ3 = ((!(Math.Abs(num46 - num45) <= 1E-05) && ((!(num45 < 0.0) && !(num46 > 0.0)) || (num45 <= 0.0 && num46 >= 0.0))) ? (endPoint5 + (0.0 - num45) / (num46 - num45) * (endPoint6 - endPoint5)) : ((endPoint5 + endPoint6) * 0.5));
									double num47 = (xYZ3 - origin).DotProduct(rightDirection);
									double num48 = (xYZ3 - origin).DotProduct(upDirection);
									double num49 = (xYZ3 - origin).DotProduct(viewDirection);
									XYZ item4 = origin + num47 * rightDirection + num48 * upDirection + num49 * viewDirection;
									list13.Add((item22, num44, num47, num48, num49, item4));
									break;
								}
							}
						}
						catch
						{
						}
					}
				}
				if (list13.Count > 0)
				{
					List<(Rebar, int, double, double, double, XYZ)> list15 = list13.Where(((Rebar Rebar, int PosIndex, double U, double V, double W, XYZ Center) tuple3) => NNhRfHx0pBA ? (tuple3.U <= STpRfUX3M0V) : (tuple3.U >= METRfLke6hA)).ToList();
					if (list15.Count == 0)
					{
						list15 = list13.Where(((Rebar Rebar, int PosIndex, double U, double V, double W, XYZ Center) tuple3) => NNhRfHx0pBA ? (tuple3.U <= or6RfCDfEXb + 0.049212598425196846) : (tuple3.U >= or6RfCDfEXb - 0.049212598425196846)).ToList();
					}
					if (list15.Count == 0)
					{
						list15 = list13;
					}
					List<(Rebar, int, double, double, double, XYZ)> list16 = ((!NNhRfHx0pBA) ? list15.OrderByDescending(((Rebar Rebar, int PosIndex, double U, double V, double W, XYZ Center) tuple3) => tuple3.U).ThenBy(((Rebar Rebar, int PosIndex, double U, double V, double W, XYZ Center) tuple3) => tuple3.V).ToList() : list15.OrderBy(((Rebar Rebar, int PosIndex, double U, double V, double W, XYZ Center) tuple3) => tuple3.U).ThenBy(((Rebar Rebar, int PosIndex, double U, double V, double W, XYZ Center) tuple3) => tuple3.V).ToList());
					List<(Rebar, int, double, double, double, XYZ)> list17 = new List<(Rebar, int, double, double, double, XYZ)>();
					foreach (var d in list16)
					{
						int num50 = list17.FindIndex(((Rebar Rebar, int PosIndex, double U, double V, double W, XYZ Center) x) => Math.Abs(x.U - d.Item3) < 10.0 / 381.0);
						if (num50 >= 0)
						{
							if (d.Item4 < list17[num50].Item4)
							{
								list17[num50] = d;
							}
						}
						else
						{
							list17.Add(d);
						}
					}
					if (list17.Count > 0)
					{
						(Rebar, int, double, double, double, XYZ) tuple = list17[0];
						xYZ = tuple.Item6;
						double num51 = ((!NNhRfHx0pBA) ? (-1.0) : 1.0);
						double sVCRfl1SU8r = tuple.Item3 + num51 * Math.Abs(autoDimMongBangTagSettings_0.TagSlabOffsetX);
						(Rebar, int, double, double, double, XYZ) tuple2 = list17.OrderBy(((Rebar Rebar, int PosIndex, double U, double V, double W, XYZ Center) tuple3) => Math.Abs(tuple3.U - sVCRfl1SU8r)).First();
						rebar = tuple2.Item1;
						xYZ2 = tuple2.Item6;
						rebarViewZ = tuple2.Item5;
						reference = zgJi69jjfUB(tuple2.Item1, viewSection_0, tuple2.Item2);
						Log($"[SlabDotPick] Wing={((!NNhRfHx0pBA) ? "Right" : "Left")}, TotalWingDots={list17.Count}, OuterUmm={tuple.Item3 * 304.8:F1}, DesiredUmm={sVCRfl1SU8r * 304.8:F1}, ChosenUmm={tuple2.Item3 * 304.8:F1}, PosIdx={tuple2.Item2}");
					}
				}
			}
			List<oTIJoGR0pMSadiLNSI9f> list18 = new List<oTIJoGR0pMSadiLNSI9f>();
			if (rebar != null && xYZ != null)
			{
				Element element = (NNhRfHx0pBA ? (autoDimMongBangTagSettings_0.SlabTagTypeLeft ?? autoDimMongBangTagSettings_0.TagTypeLeft ?? autoDimMongBangTagSettings_0.SlabTagTypeRight) : (autoDimMongBangTagSettings_0.SlabTagTypeRight ?? autoDimMongBangTagSettings_0.TagTypeRight ?? autoDimMongBangTagSettings_0.SlabTagTypeLeft));
				XYZ xYZ4 = xYZ2 ?? xYZ;
				if (element != null)
				{
					list18.Add(new oTIJoGR0pMSadiLNSI9f
					{
						Rebar = rebar,
						TagValue = "ban mong cham",
						IsDot = true,
						LeaderEnd = xYZ4,
						RebarViewY = (xYZ4 - origin).DotProduct(upDirection),
						RebarViewZ = rebarViewZ,
						TagType = element,
						TagReference = (reference ?? zgJi69jjfUB(rebar, viewSection_0)),
						IsLeft = NNhRfHx0pBA
					});
				}
			}
			foreach (Rebar item24 in list8)
			{
				mY9i6TaDYXL(item24, viewSection_0, out var bool_2);
				if (bool_2)
				{
					continue;
				}
				Element element2 = ((!NNhRfHx0pBA) ? (autoDimMongBangTagSettings_0.SlabTagTypeLeft ?? autoDimMongBangTagSettings_0.TagTypeLeft ?? autoDimMongBangTagSettings_0.SlabTagTypeRight) : (autoDimMongBangTagSettings_0.SlabTagTypeRight ?? autoDimMongBangTagSettings_0.TagTypeRight ?? autoDimMongBangTagSettings_0.SlabTagTypeLeft));
				if (element2 == null)
				{
					continue;
				}
				XYZ xYZ5 = null;
				double rebarViewY = 0.0;
				double rebarViewZ2 = 0.0;
				double? anchorMinU = null;
				double? anchorMaxU = null;
				int int_ = p0qi6eSlZtj(item24, viewSection_0);
				try
				{
					IList<Curve> list19 = NSqi6iDwceY(item24, bool_0: false, bool_1: false, bool_2: false, MultiplanarOption.IncludeAllMultiplanarCurves, int_);
					if (list19 != null && list19.Count > 0)
					{
						Curve curve = list19[0];
						double num52 = 0.0;
						foreach (Curve item25 in list19)
						{
							XYZ endPoint7 = item25.GetEndPoint(0);
							XYZ endPoint8 = item25.GetEndPoint(1);
							double num53 = Math.Abs((endPoint8 - endPoint7).DotProduct(rightDirection));
							double num54 = Math.Abs((endPoint8 - endPoint7).DotProduct(upDirection));
							if (num53 > num54 && item25.Length > num52)
							{
								num52 = item25.Length;
								curve = item25;
							}
						}
						double val = (curve.GetEndPoint(0) - origin).DotProduct(rightDirection);
						double val2 = (curve.GetEndPoint(1) - origin).DotProduct(rightDirection);
						double num55 = Math.Min(val, val2);
						double num56 = Math.Max(val, val2);
						anchorMinU = num55;
						anchorMaxU = num56;
						double num57;
						if (xYZ2 != null)
						{
							num57 = (xYZ2 - origin).DotProduct(rightDirection);
						}
						else
						{
							num57 = (NNhRfHx0pBA ? num55 : num56);
						}
						double val3 = (NNhRfHx0pBA ? Math.Min(num57 + 125.0 / 762.0, STpRfUX3M0V) : Math.Max(num57 - 125.0 / 762.0, METRfLke6hA));
						val3 = Math.Max(num55 + 25.0 / 381.0, Math.Min(num56 - 25.0 / 381.0, val3));
						XYZ xYZ6 = (curve.GetEndPoint(0) + curve.GetEndPoint(1)) * 0.5;
						double num58 = (xYZ6 - origin).DotProduct(upDirection);
						double num59 = (xYZ6 - origin).DotProduct(viewDirection);
						xYZ5 = origin + rightDirection * val3 + upDirection * num58 + viewDirection * num59;
						rebarViewY = num58;
						rebarViewZ2 = num59;
					}
				}
				catch
				{
				}
				if (xYZ5 == null)
				{
					BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item24).get_BoundingBox((View)viewSection_0);
					if (boundingBoxXYZ2 == null)
					{
						continue;
					}
					XYZ xYZ7 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
					double num60 = (xYZ7 - origin).DotProduct(rightDirection);
					double num61 = (xYZ7 - origin).DotProduct(upDirection);
					double num62 = (xYZ7 - origin).DotProduct(viewDirection);
					xYZ5 = origin + num60 * rightDirection + num61 * upDirection + num62 * viewDirection;
					rebarViewY = num61;
					rebarViewZ2 = num62;
				}
				Reference tagReference = zgJi69jjfUB(item24, viewSection_0, int_);
				list18.Add(new oTIJoGR0pMSadiLNSI9f
				{
					Rebar = item24,
					TagValue = "bản móng ngang",
					AnchorMinU = anchorMinU,
					AnchorMaxU = anchorMaxU,
					IsDot = false,
					LeaderEnd = xYZ5,
					RebarViewY = rebarViewY,
					RebarViewZ = rebarViewZ2,
					TagType = element2,
					TagReference = tagReference,
					IsLeft = !NNhRfHx0pBA
				});
			}
			List<oTIJoGR0pMSadiLNSI9f> list20 = new List<oTIJoGR0pMSadiLNSI9f>();
			oTIJoGR0pMSadiLNSI9f oTIJoGR0pMSadiLNSI9f2 = list18.FirstOrDefault((oTIJoGR0pMSadiLNSI9f r) => r.IsDot);
			if (oTIJoGR0pMSadiLNSI9f2 != null)
			{
				list20.Add(oTIJoGR0pMSadiLNSI9f2);
			}
			oTIJoGR0pMSadiLNSI9f oTIJoGR0pMSadiLNSI9f3 = list18.FirstOrDefault((oTIJoGR0pMSadiLNSI9f r) => !r.IsDot);
			if (oTIJoGR0pMSadiLNSI9f3 != null)
			{
				list20.Add(oTIJoGR0pMSadiLNSI9f3);
			}
			list18 = list20;
			if (list18.Count > 0)
			{
				double num63 = list18.Min((oTIJoGR0pMSadiLNSI9f r) => r.RebarViewY);
				double num64 = Math.Abs(autoDimMongBangTagSettings_0.TagSlabShoulderLengthMM) / 304.8;
				double num65 = Math.Abs(autoDimMongBangTagSettings_0.TagSlabLeaderGapMM) / 304.8;
				double num66 = ((!NNhRfHx0pBA) ? (-1.0) : 1.0);
				double num67 = num63 + autoDimMongBangTagSettings_0.TagSlabDotOffsetY;
				double num68 = num63 + autoDimMongBangTagSettings_0.TagSlabOffsetY;
				if (oTIJoGR0pMSadiLNSI9f3 != null && oTIJoGR0pMSadiLNSI9f3.AnchorMinU.HasValue && oTIJoGR0pMSadiLNSI9f3.AnchorMaxU.HasValue)
				{
					double num69 = oTIJoGR0pMSadiLNSI9f3.AnchorMinU.Value + 25.0 / 381.0;
					double num70 = oTIJoGR0pMSadiLNSI9f3.AnchorMaxU.Value - 25.0 / 381.0;
					if (!(num69 <= num70))
					{
						num69 = oTIJoGR0pMSadiLNSI9f3.AnchorMinU.Value;
						num70 = oTIJoGR0pMSadiLNSI9f3.AnchorMaxU.Value;
					}
					double num71 = (NNhRfHx0pBA ? num69 : Math.Max(num69, METRfLke6hA));
					double num72 = (NNhRfHx0pBA ? Math.Min(num70, STpRfUX3M0V) : num70);
					if (!(num71 <= num72))
					{
						num71 = num69;
						num72 = num70;
					}
					double num73 = (NNhRfHx0pBA ? num71 : num72);
					double num74 = ((oTIJoGR0pMSadiLNSI9f2 == null) ? (num73 + num66 * Math.Abs(autoDimMongBangTagSettings_0.TagSlabOffsetX)) : ((oTIJoGR0pMSadiLNSI9f2.LeaderEnd - origin).DotProduct(rightDirection) + num66 * num65));
					double num75 = Math.Max(num71, Math.Min(num72, num74));
					oTIJoGR0pMSadiLNSI9f3.LeaderEnd = origin + num75 * rightDirection + oTIJoGR0pMSadiLNSI9f3.RebarViewY * upDirection + oTIJoGR0pMSadiLNSI9f3.RebarViewZ * viewDirection;
					if (Math.Abs(num75 - num74) > 1E-06)
					{
						Log("[SlabLayout] Khoang ho duoc gioi han de diem neo nam tren canh ban mong");
					}
				}
				Log($"[SlabLayout] OffsetXmm={autoDimMongBangTagSettings_0.TagSlabOffsetX * 304.8}, ShoulderMm={autoDimMongBangTagSettings_0.TagSlabShoulderLengthMM}, GapMm={autoDimMongBangTagSettings_0.TagSlabLeaderGapMM}, DotYmm={autoDimMongBangTagSettings_0.TagSlabDotOffsetY * 304.8}, BarYmm={autoDimMongBangTagSettings_0.TagSlabOffsetY * 304.8}");
				foreach (oTIJoGR0pMSadiLNSI9f item26 in list18)
				{
					double targetViewY = ((!item26.IsDot) ? num68 : num67);
					item26.TargetViewY = targetViewY;
					double num76 = (item26.LeaderEnd - origin).DotProduct(rightDirection);
					double num77 = (item26.CurrentTagX = num76 + (item26.IsLeft ? (0.0 - num64) : num64));
					try
					{
						try
						{
							item26.Rebar.SetUnobscuredInView(viewSection_0, unobscured: true);
						}
						catch
						{
						}
						XYZ xyz_ = origin + rightDirection * item26.CurrentTagX + upDirection * item26.TargetViewY + viewDirection * item26.RebarViewZ;
						IndependentTag independentTag = yEai6MsCvf6(document_0, viewSection_0, item26.Rebar, item26.TagType, item26.TagReference, xyz_, "SlabTag", list11, out var reference_);
						if (independentTag == null)
						{
							continue;
						}
						try
						{
							independentTag.LookupParameter("Comments")?.Set("HT_FoundationDetail");
						}
						catch
						{
						}
						try
						{
							((Element)independentTag).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
						}
						catch
						{
						}
						try
						{
							independentTag.HasLeader = true;
						}
						catch
						{
						}
						try
						{
							document_0.Regenerate();
						}
						catch
						{
						}
						try
						{
							if (independentTag.CanLeaderEndConditionBeAssigned(LeaderEndCondition.Free))
							{
								independentTag.LeaderEndCondition = LeaderEndCondition.Free;
							}
						}
						catch
						{
						}
						XYZ elbowPosition = origin + rightDirection * num76 + upDirection * item26.TargetViewY + viewDirection * item26.RebarViewZ;
						XYZ tagHeadPosition = origin + rightDirection * num77 + upDirection * item26.TargetViewY + viewDirection * item26.RebarViewZ;
						try
						{
							independentTag.TagHeadPosition = tagHeadPosition;
						}
						catch
						{
						}
						try
						{
							document_0.Regenerate();
						}
						catch
						{
						}
						IList<Reference> list21 = G61i6cevTdE(independentTag);
						Reference reference2 = ((list21 == null || list21.Count <= 0) ? reference_ : list21[0]);
						try
						{
							independentTag.SetLeaderEnd(reference2, item26.LeaderEnd);
						}
						catch (Exception ex)
						{
							Log("[SlabTag] SetLeaderEnd (finalRef) error: " + ex.Message);
							try
							{
								if (reference_ != null && reference_ != reference2)
								{
									independentTag.SetLeaderEnd(reference_, item26.LeaderEnd);
								}
							}
							catch
							{
							}
						}
						try
						{
							independentTag.SetLeaderElbow(reference2, elbowPosition);
						}
						catch (Exception ex2)
						{
							Log("[SlabTag] SetLeaderElbow (finalRef) error: " + ex2.Message);
							try
							{
								if (reference_ != null && reference_ != reference2)
								{
									independentTag.SetLeaderElbow(reference_, elbowPosition);
								}
							}
							catch
							{
							}
						}
						Log($"[SlabTag] SUCCESS: Created tag {independentTag.Id.bqynAg4Pog4()} (IsDot={item26.IsDot}) on rebar {item26.Rebar.Id.bqynAg4Pog4()}");
					}
					catch (Exception ex3)
					{
						Log("[SlabTag] Overall error: " + ex3.Message);
					}
				}
			}
		}
		List<double> list22 = new List<double>();
		MultiReferenceAnnotationType multiReferenceAnnotationType_ = ((!flag8) ? (autoDimMongBangTagSettings_0.MraTagTypeRight ?? autoDimMongBangTagSettings_0.MraTagType) : (autoDimMongBangTagSettings_0.MraTagTypeLeft ?? autoDimMongBangTagSettings_0.MraTagType));
		Element element_1 = (flag8 ? (autoDimMongBangTagSettings_0.TagTypeLeft ?? autoDimMongBangTagSettings_0.TagTypeRight) : (autoDimMongBangTagSettings_0.TagTypeRight ?? autoDimMongBangTagSettings_0.TagTypeLeft));
		double double_2 = ((Math.Abs(autoDimMongBangTagSettings_0.TagOffsetX) <= 0.001) ? (625.0 / 762.0) : Math.Abs(autoDimMongBangTagSettings_0.TagOffsetX));
		if ((autoDimMongBangTagSettings_0.IsCreateMainTag || autoDimMongBangTagSettings_0.IsCreateSideTag) && list10.Count > 0)
		{
			List<cjPEijR2xCaMjlxLlE2v> list23 = new List<cjPEijR2xCaMjlxLlE2v>();
			foreach (Rebar item27 in list10)
			{
				List<(XYZ, int)> list24 = APVi6juAp9W(item27, viewSection_0);
				cjPEijR2xCaMjlxLlE2v cjPEijR2xCaMjlxLlE2v2;
				object obj17;
				for (int num79 = 0; num79 < list24.Count; cjPEijR2xCaMjlxLlE2v2.RebarNumber = (string)obj17, list23.Add(cjPEijR2xCaMjlxLlE2v2), num79++)
				{
					XYZ item5 = list24[num79].Item1;
					int item6 = list24[num79].Item2;
					XYZ xYZ8 = item5 - origin;
					double u = xYZ8.DotProduct(rightDirection);
					double v = xYZ8.DotProduct(upDirection);
					Reference reference3 = zgJi69jjfUB(item27, viewSection_0, item6);
					cjPEijR2xCaMjlxLlE2v2 = new cjPEijR2xCaMjlxLlE2v
					{
						Rebar = item27,
						Ref = reference3,
						Pt = item5,
						U = u,
						V = v
					};
					Parameter parameter3 = ((Element)item27).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
					cjPEijR2xCaMjlxLlE2v2.Diameter = ((parameter3 != null) ? (parameter3.AsDouble() * 304.8) : 16.0);
					cjPEijR2xCaMjlxLlE2v2.Id = item27.Id;
					Parameter parameter4 = ((Element)item27).get_Parameter(BuiltInParameter.REBAR_NUMBER);
					if (parameter4 == null)
					{
						obj17 = null;
					}
					else
					{
						obj17 = parameter4.AsString();
						if (obj17 != null)
						{
							continue;
						}
					}
					obj17 = "";
				}
			}
			if (list23.Count > 0)
			{
				double num80 = (num5 + num4) / 2.0;
				List<cjPEijR2xCaMjlxLlE2v> list25 = new List<cjPEijR2xCaMjlxLlE2v>();
				List<cjPEijR2xCaMjlxLlE2v> list26 = new List<cjPEijR2xCaMjlxLlE2v>();
				foreach (cjPEijR2xCaMjlxLlE2v item28 in list23)
				{
					Parameter parameter5 = item28.Rebar.LookupParameter("@HT_RebarTag");
					string text3 = ((parameter5 != null) ? (parameter5.AsString() ?? "").ToLower() : "");
					bool flag9 = false;
					if (text3.Contains("giá") || text3.Contains("dọc hông") || text3.Contains("phình") || text3.Contains("bên hông"))
					{
						flag9 = true;
					}
					else
					{
						double num81 = 125.0 / 381.0;
						if (item28.V > num4 + num81 && item28.V < num5 - num81)
						{
							flag9 = true;
						}
					}
					if (!flag9)
					{
						list26.Add(item28);
					}
					else
					{
						list25.Add(item28);
					}
				}
				if (autoDimMongBangTagSettings_0.IsCreateSideTag && list25.Count > 0)
				{
					MultiReferenceAnnotationType multiReferenceAnnotationType = (flag8 ? (autoDimMongBangTagSettings_0.MraTagTypeLeft ?? autoDimMongBangTagSettings_0.MraTagType) : (autoDimMongBangTagSettings_0.MraTagTypeRight ?? autoDimMongBangTagSettings_0.MraTagType));
					Element element3 = ((!flag8) ? (autoDimMongBangTagSettings_0.TagTypeRight ?? autoDimMongBangTagSettings_0.SingleRebarTagType ?? autoDimMongBangTagSettings_0.TagTypeLeft) : (autoDimMongBangTagSettings_0.TagTypeLeft ?? autoDimMongBangTagSettings_0.SingleRebarTagType ?? autoDimMongBangTagSettings_0.TagTypeRight));
					if (multiReferenceAnnotationType != null)
					{
						element3 = document_0.GetElement(multiReferenceAnnotationType.TagTypeId);
					}
					double num82 = ((Math.Abs(autoDimMongBangTagSettings_0.TagOffsetX) <= 0.001) ? (625.0 / 762.0) : Math.Abs(autoDimMongBangTagSettings_0.TagOffsetX));
					foreach (IGrouping<double, cjPEijR2xCaMjlxLlE2v> item29 in (from b in list25
						group b by Math.Round(b.V, 2)).ToList())
					{
						List<cjPEijR2xCaMjlxLlE2v> list27 = item29.ToList();
						double num83 = list27.Average((cjPEijR2xCaMjlxLlE2v b) => b.V);
						double num84 = Math.Abs(autoDimMongBangTagSettings_0.TagSideOffsetY);
						if (!(num84 > 0.0))
						{
							num84 = 0.08202099737532809;
						}
						double num85 = num83 + num84;
						list22.Add(num85);
						double num86 = (flag8 ? (num20 - num82) : (num21 + num82));
						XYZ xYZ9 = origin + num86 * rightDirection + num85 * upDirection;
						List<ElementId> ilist_ = list27.Select((cjPEijR2xCaMjlxLlE2v b) => b.Id).Distinct().ToList();
						bool flag10 = false;
						if (multiReferenceAnnotationType != null)
						{
							flag10 = kB9iQtyQo9n(document_0, viewSection_0, multiReferenceAnnotationType, ilist_, xYZ9, origin + num85 * upDirection, "SideRebar", list11);
						}
						if (flag10 || element3 == null)
						{
							continue;
						}
						try
						{
							if (element3 is FamilySymbol { IsActive: false } familySymbol)
							{
								familySymbol.Activate();
								document_0.Regenerate();
							}
							Reference reference4 = list27[0].Ref ?? new Reference(list27[0].Rebar);
							IndependentTag independentTag2 = null;
							try
							{
								independentTag2 = IndependentTag.Create(document_0, element3.Id, viewSection_0.Id, reference4, addLeader: true, TagOrientation.Horizontal, xYZ9);
							}
							catch
							{
								reference4 = new Reference(list27[0].Rebar);
								independentTag2 = IndependentTag.Create(document_0, element3.Id, viewSection_0.Id, reference4, addLeader: true, TagOrientation.Horizontal, xYZ9);
							}
							if (independentTag2 == null)
							{
								continue;
							}
							QpHi6GxJoKj.Add((independentTag2.Id, viewSection_0.Id, "SideRebar fallback"));
							Log($"[SideRebar] FallbackTag={independentTag2.Id.bqynAg4Pog4()}, ActualTagType={independentTag2.GetTypeId().bqynAg4Pog4()}, ExpectedTagType={element3.Id.bqynAg4Pog4()}");
							try
							{
								independentTag2.LookupParameter("Comments")?.Set("HT_FoundationDetail");
							}
							catch
							{
							}
							try
							{
								((Element)independentTag2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
							}
							catch
							{
							}
							try
							{
								independentTag2.HasLeader = true;
							}
							catch
							{
							}
							try
							{
								if (independentTag2.CanLeaderEndConditionBeAssigned(LeaderEndCondition.Free))
								{
									independentTag2.LeaderEndCondition = LeaderEndCondition.Free;
								}
							}
							catch
							{
							}
							independentTag2.TagHeadPosition = xYZ9;
							List<Reference> list28 = new List<Reference>();
							for (int num87 = 1; num87 < list27.Count; num87++)
							{
								list28.Add(list27[num87].Ref ?? new Reference(list27[num87].Rebar));
							}
							if (list28.Count > 0)
							{
								try
								{
									independentTag2.AddReferences(list28);
								}
								catch
								{
								}
							}
							try
							{
								document_0.Regenerate();
							}
							catch
							{
							}
							IList<Reference> list29 = G61i6cevTdE(independentTag2);
							if (list29.Count == 0)
							{
								List<Reference> list30 = new List<Reference>();
								list30.Add(reference4);
								list30.AddRange(list28);
								list29 = list30;
							}
							for (int num88 = 0; num88 < Math.Min(list29.Count, list27.Count); num88++)
							{
								try
								{
									independentTag2.SetLeaderEnd(list29[num88], list27[num88].Pt);
									independentTag2.SetLeaderElbow(list29[num88], origin + list27[num88].U * rightDirection + num85 * upDirection);
								}
								catch
								{
								}
							}
						}
						catch (Exception ex4)
						{
							list11.Add("Side Rebar Tag fallback failed: " + ex4.Message);
						}
					}
				}
				if (autoDimMongBangTagSettings_0.IsCreateMainTag && list26.Count > 0)
				{
					List<NPMbtTR2RrUeje8D53le> list31 = new List<NPMbtTR2RrUeje8D53le>();
					double num89 = 0.049212598425196846;
					list26.Sort((cjPEijR2xCaMjlxLlE2v a, cjPEijR2xCaMjlxLlE2v b) => b.V.CompareTo(a.V));
					foreach (cjPEijR2xCaMjlxLlE2v item30 in list26)
					{
						NPMbtTR2RrUeje8D53le nPMbtTR2RrUeje8D53le = null;
						foreach (NPMbtTR2RrUeje8D53le item31 in list31)
						{
							if (Math.Abs(item31.V - item30.V) <= num89 && !(Math.Abs(item31.Diameter - item30.Diameter) >= 0.1) && item31.RebarId == item30.Id && (string.IsNullOrEmpty(item31.RebarNumber) || string.IsNullOrEmpty(item30.RebarNumber) || item31.RebarNumber == item30.RebarNumber))
							{
								nPMbtTR2RrUeje8D53le = item31;
								break;
							}
						}
						if (nPMbtTR2RrUeje8D53le != null)
						{
							nPMbtTR2RrUeje8D53le.Bars.Add(item30);
							nPMbtTR2RrUeje8D53le.V = nPMbtTR2RrUeje8D53le.Bars.Average((cjPEijR2xCaMjlxLlE2v b) => b.V);
							continue;
						}
						list31.Add(new NPMbtTR2RrUeje8D53le
						{
							V = item30.V,
							Diameter = item30.Diameter,
							RebarNumber = item30.RebarNumber,
							RebarId = item30.Id,
							Bars = new List<cjPEijR2xCaMjlxLlE2v> { item30 }
						});
					}
					if (list31.Count > 0)
					{
						double num90 = list31.Max((NPMbtTR2RrUeje8D53le g) => g.V);
						double num91 = list31.Min((NPMbtTR2RrUeje8D53le g) => g.V);
						double num92 = 0.049212598425196846;
						double num93 = autoDimMongBangTagSettings_0.OuterTagGapMM / 304.8;
						if (num93 <= 0.0)
						{
							num93 = 125.0 / 762.0;
						}
						double num94 = num23 + num93;
						double num95 = num24 - num93;
						foreach (NPMbtTR2RrUeje8D53le item32 in list31)
						{
							bool flag11 = Math.Abs(item32.V - num90) < num92;
							bool flag12 = Math.Abs(item32.V - num91) < num92;
							if (!flag11)
							{
								if (!flag12)
								{
									double num96 = Math.Abs(autoDimMongBangTagSettings_0.TagSideOffsetY);
									if (!(num96 > 0.0))
									{
										double num97 = item32.Diameter / 304.8;
										num96 = ((!(autoDimMongBangTagSettings_0.RebarOffsetFactor <= 0.0)) ? (autoDimMongBangTagSettings_0.RebarOffsetFactor * num97) : 0.08202099737532809);
									}
									double num98 = ((item32.V < num80) ? (item32.V - num96) : (item32.V + num96));
									list22.Add(num98);
									PW1iQz896fn(document_0, viewSection_0, item32, num98, flag8, multiReferenceAnnotationType_, element_1, double_2, num20, num21, origin, rightDirection, upDirection, viewDirection, list11);
								}
								else
								{
									list22.Add(num95);
									PW1iQz896fn(document_0, viewSection_0, item32, num95, flag8, multiReferenceAnnotationType_, element_1, double_2, num20, num21, origin, rightDirection, upDirection, viewDirection, list11);
								}
							}
							else
							{
								list22.Add(num94);
								PW1iQz896fn(document_0, viewSection_0, item32, num94, flag8, multiReferenceAnnotationType_, element_1, double_2, num20, num21, origin, rightDirection, upDirection, viewDirection, list11);
							}
						}
					}
				}
			}
		}
		if (autoDimMongBangTagSettings_0.IsCreateStirrupTag && list9.Count > 0 && (autoDimMongBangTagSettings_0.StirrupTagTypeLeft != null || autoDimMongBangTagSettings_0.StirrupTagTypeRight != null))
		{
			HashSet<string> hashSet = new HashSet<string>();
			List<Rebar> list32 = new List<Rebar>();
			foreach (Rebar item33 in list9)
			{
				StirrupInfo stirrupInfo2 = Qlli6H5uktp(document_0, viewSection_0, item33, num22, double_);
				string text4 = "main";
				if (!stirrupInfo2.IsHorizontalCLink)
				{
					if (stirrupInfo2.IsVerticalCLink)
					{
						text4 = "vertical_c";
					}
				}
				else
				{
					text4 = "horizontal_c";
				}
				string text5 = ((Element)item33).get_Parameter(BuiltInParameter.REBAR_NUMBER)?.AsString();
				if (string.IsNullOrEmpty(text5))
				{
					text5 = $"dia{((Element)item33).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble()}_type{item33.GetTypeId()}_shape{item33.GetShapeId()}";
				}
				text5 = text5 + "_" + text4;
				if (!hashSet.Contains(text5))
				{
					hashSet.Add(text5);
					list32.Add(item33);
				}
			}
			List<double> list33 = new List<double>();
			List<double> list34 = new List<double>();
			if (flag8)
			{
				list33.AddRange(list22);
			}
			else
			{
				list34.AddRange(list22);
			}
			bool flag13 = false;
			flag13 = autoDimMongBangTagSettings_0.StirrupTagPlacementOption switch
			{
				4 => false, 
				3 => true, 
				1 => flag5 || (!flag6 && !flag8), 
				2 => !flag8, 
				_ => list33.Count < list34.Count || (list34.Count >= list33.Count && !flag8), 
			};
			List<(Rebar, StirrupInfo, int)> list35 = new List<(Rebar, StirrupInfo, int)>();
			foreach (Rebar item34 in list32)
			{
				StirrupInfo stirrupInfo3 = Qlli6H5uktp(document_0, viewSection_0, item34, num22, double_);
				if (!stirrupInfo3.IsHorizontalCLink)
				{
					if (stirrupInfo3.IsVerticalCLink)
					{
						list35.Add((item34, stirrupInfo3, 1));
					}
					else
					{
						list35.Add((item34, stirrupInfo3, 0));
					}
				}
				else
				{
					list35.Add((item34, stirrupInfo3, 2));
				}
			}
			list35 = list35.OrderBy(((Rebar Rebar, StirrupInfo Info, int Priority) x) =>
			{
				if (x.Priority == 0)
				{
					return 0;
				}
				return (x.Priority == 2) ? 1 : 2;
			}).ToList();
			double num99 = (autoDimMongBangTagSettings_0.TagHeightMM * num + autoDimMongBangTagSettings_0.TagPaddingMM * num) / 304.8;
			if (!(num99 >= 50.0 / 381.0))
			{
				num99 = 50.0 / 381.0;
			}
			double num100 = num5 - 0.09842519685039369;
			double num101 = num4 + 0.19685039370078738;
			List<(Rebar, StirrupInfo, int, double, bool)> list36 = new List<(Rebar, StirrupInfo, int, double, bool)>();
			foreach (var item35 in list35)
			{
				StirrupInfo item7 = item35.Item2;
				double num102;
				if (item35.Item3 == 1)
				{
					num102 = (num5 + num4) * 0.5 + 50.0 / 381.0;
				}
				else
				{
					num102 = ((item35.Item3 == 2) ? (item7.MainHorizontalV + 75.0 / 508.0) : Math.Min(num5 - 0.19685039370078738, item7.CenterV + Math.Max(autoDimMongBangTagSettings_0.StirrupMainOffsetY, 0.49212598425196846)));
				}
				bool flag14;
				List<double> list37 = ((flag14 = flag13) ? list33 : list34);
				List<double> list38 = (flag14 ? list34 : list33);
				bool flag15 = DQXi6VjsGmn(num102, list37, num101, num100, num99, out var double_3, out var double_4);
				bool flag16 = DQXi6VjsGmn(num102, list38, num101, num100, num99, out var double_5, out var double_6);
				bool flag17 = flag14;
				double num103 = num102;
				if (!flag15 || double_4 >= 0.001)
				{
					if (!flag15 & flag16)
					{
						flag17 = !flag14;
						num103 = double_5;
					}
					else if (!(flag15 & flag16))
					{
						if (!flag15 || flag16)
						{
							double num104 = hm5i6nDSW5P(num102, list37, num101, num100, num99, out var double_7);
							double num105 = hm5i6nDSW5P(num102, list38, num101, num100, num99, out var double_8);
							if (double_8 <= double_7)
							{
								flag17 = flag14;
								num103 = num104;
							}
							else
							{
								flag17 = !flag14;
								num103 = num105;
							}
						}
						else
						{
							flag17 = flag14;
							num103 = double_3;
						}
					}
					else if (!(double_6 + 0.09842519685039369 >= double_4) || (list37.Count >= 3 && list38.Count <= 1 && !(double_6 > double_4)))
					{
						flag17 = !flag14;
						num103 = double_5;
					}
					else
					{
						flag17 = flag14;
						num103 = double_3;
					}
				}
				else
				{
					flag17 = flag14;
					num103 = double_3;
				}
				if (item35.Item3 == 2)
				{
					double num106 = 0.09842519685039369;
					if (Math.Abs(num103 - item7.MainHorizontalV) < num106)
					{
						double num107 = ((!(num103 < item7.MainHorizontalV)) ? (item7.MainHorizontalV + num106) : (item7.MainHorizontalV - num106));
						if (num107 >= num101 && num107 <= num100)
						{
							num103 = num107;
						}
					}
				}
				if (!flag17)
				{
					list34.Add(num103);
				}
				else
				{
					list33.Add(num103);
				}
				list36.Add((item35.Item1, item7, item35.Item3, num103, flag17));
			}
			foreach (var item36 in list36)
			{
				Rebar item8 = item36.Item1;
				StirrupInfo item9 = item36.Item2;
				double item10 = item36.Item4;
				bool item11 = item36.Item5;
				double num108 = ((Element)item8).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble() ?? (10.0 / 381.0);
				double num109 = 1.5 * num108;
				double num110 = ((Math.Abs(autoDimMongBangTagSettings_0.TagOffsetX) <= 0.001) ? (625.0 / 762.0) : Math.Abs(autoDimMongBangTagSettings_0.TagOffsetX));
				double num111 = (item11 ? (num20 - num110) : (num21 + num110));
				Element element_2 = ((!item11) ? (autoDimMongBangTagSettings_0.StirrupTagTypeRight ?? autoDimMongBangTagSettings_0.TagTypeRight ?? autoDimMongBangTagSettings_0.StirrupTagTypeLeft) : (autoDimMongBangTagSettings_0.StirrupTagTypeLeft ?? autoDimMongBangTagSettings_0.TagTypeLeft ?? autoDimMongBangTagSettings_0.StirrupTagTypeRight));
				string string_ = (item11 ? "Left" : "Right");
				double num113;
				if (item36.Item3 != 2)
				{
					double num112 = 50.0 / 381.0;
					num113 = ((item10 < item9.CenterV) ? (item10 + num112) : (item10 - num112));
					if (item9.MinV != 0.0 && item9.MaxV != 0.0)
					{
						num113 = Math.Max(item9.MinV + 25.0 / 381.0, Math.Min(item9.MaxV - 25.0 / 381.0, num113));
					}
				}
				else
				{
					num113 = item9.MainHorizontalV;
				}
				XYZ xyz_2;
				XYZ xyz_3;
				if (item36.Item3 != 2)
				{
					if (item36.Item3 != 1)
					{
						double num114;
						if (item11)
						{
							num114 = ((item9.LeftVerticalU == 0.0) ? item9.MinU : item9.LeftVerticalU);
						}
						else
						{
							num114 = ((item9.RightVerticalU == 0.0) ? item9.MaxU : item9.RightVerticalU);
						}
						xyz_2 = origin + num114 * rightDirection + num113 * upDirection + item9.StirrupW * viewDirection;
						double num115 = (item11 ? (num114 - num109) : (num114 + num109));
						xyz_3 = origin + num115 * rightDirection + item10 * upDirection + item9.StirrupW * viewDirection;
					}
					else
					{
						double num116 = ((item9.MainVerticalU != 0.0) ? item9.MainVerticalU : item9.CenterU);
						xyz_2 = origin + num116 * rightDirection + num113 * upDirection + item9.StirrupW * viewDirection;
						double num117 = (item11 ? (num116 - num109) : (num116 + num109));
						xyz_3 = origin + num117 * rightDirection + item10 * upDirection + item9.StirrupW * viewDirection;
					}
				}
				else
				{
					double num118 = ((item9.MainHorizontalU != 0.0) ? item9.MainHorizontalU : item9.CenterU);
					if (!item11 || item9.MinU == 0.0 || item9.MaxU == 0.0)
					{
						if (!item11 && item9.MinU != 0.0 && item9.MaxU != 0.0)
						{
							num118 = Math.Max(num118, item9.MaxU - item9.Width * 0.4);
						}
					}
					else
					{
						num118 = Math.Min(num118, item9.MinU + item9.Width * 0.4);
					}
					xyz_2 = origin + num118 * rightDirection + item9.MainHorizontalV * upDirection + item9.StirrupW * viewDirection;
					xyz_3 = origin + num118 * rightDirection + item10 * upDirection + item9.StirrupW * viewDirection;
				}
				XYZ xyz_4 = origin + num111 * rightDirection + item10 * upDirection;
				Reference reference_2 = item9.TaggableRef ?? VDMi6x3f9gA(item8, viewSection_0);
				try
				{
					item8.SetUnobscuredInView(viewSection_0, unobscured: true);
				}
				catch
				{
				}
				kSFi6mU2KkS(document_0, viewSection_0, element_2, reference_2, item8, xyz_4, xyz_2, xyz_3, list11, string_, item36.Item3 != 2);
			}
		}
		if (list11.Count > 0)
		{
			Log("[AutoDimMongBang] Tag errors: " + string.Join("; ", list11));
		}
	}

	private bool kB9iQtyQo9n(Document document_0, ViewSection viewSection_0, MultiReferenceAnnotationType multiReferenceAnnotationType_0, IList<ElementId> ilist_0, XYZ xyz_0, XYZ xyz_1, string string_0, List<string> list_1)
	{
		Log($"[{string_0}] RequestedMRA={multiReferenceAnnotationType_0.Name} ({multiReferenceAnnotationType_0.Id.bqynAg4Pog4()}), TagType={multiReferenceAnnotationType_0.TagTypeId.bqynAg4Pog4()}, View={viewSection_0.Id.bqynAg4Pog4()}, Rebars={string.Join(",", ilist_0.Select((ElementId id) => id.bqynAg4Pog4()))}");
		DimensionStyleType[] array = new DimensionStyleType[2]
		{
			DimensionStyleType.Linear,
			DimensionStyleType.LinearFixed
		};
		foreach (DimensionStyleType dimensionStyleType in array)
		{
			using SubTransaction subTransaction = new SubTransaction(document_0);
			subTransaction.Start();
			try
			{
				using MultiReferenceAnnotationOptions multiReferenceAnnotationOptions = new MultiReferenceAnnotationOptions(multiReferenceAnnotationType_0);
				multiReferenceAnnotationOptions.SetElementsToDimension(ilist_0);
				multiReferenceAnnotationOptions.TagHasLeader = true;
				multiReferenceAnnotationOptions.TagHeadPosition = xyz_0;
				multiReferenceAnnotationOptions.DimensionPlaneNormal = viewSection_0.ViewDirection;
				multiReferenceAnnotationOptions.DimensionLineOrigin = xyz_1;
				multiReferenceAnnotationOptions.DimensionLineDirection = viewSection_0.RightDirection;
				multiReferenceAnnotationOptions.DimensionStyleType = dimensionStyleType;
				if ((dimensionStyleType != DimensionStyleType.Linear) ? MultiReferenceAnnotation.AreReferencesValidForLinearFixedDimension(document_0, viewSection_0.Id, multiReferenceAnnotationOptions) : MultiReferenceAnnotation.AreReferencesValidForLinearDimension(document_0, viewSection_0.Id, multiReferenceAnnotationOptions))
				{
					MultiReferenceAnnotation multiReferenceAnnotation = MultiReferenceAnnotation.Create(document_0, viewSection_0.Id, multiReferenceAnnotationOptions);
					document_0.Regenerate();
					IndependentTag independentTag = ((multiReferenceAnnotation != null) ? (document_0.GetElement(multiReferenceAnnotation.TagId) as IndependentTag) : null);
					if (multiReferenceAnnotation == null || independentTag == null || independentTag.IsOrphaned)
					{
						throw new System.InvalidOperationException("MRA khong co tag con hop le");
					}
					if (!multiReferenceAnnotation.GetTypeId().Equals(multiReferenceAnnotationType_0.Id) || !independentTag.GetTypeId().Equals(multiReferenceAnnotationType_0.TagTypeId))
					{
						throw new System.InvalidOperationException("MRA hoac tag con khong dung kieu da chon");
					}
					independentTag.TagHeadPosition = xyz_0;
					try
					{
						((Element)multiReferenceAnnotation).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
					}
					catch
					{
					}
					try
					{
						((Element)independentTag).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
					}
					catch
					{
					}
					if (subTransaction.Commit() != TransactionStatus.Committed)
					{
						throw new System.InvalidOperationException("Khong commit duoc MRA");
					}
					QpHi6GxJoKj.Add((independentTag.Id, viewSection_0.Id, string_0 + " MRA"));
					Log($"[{string_0}] CreatedMRA={multiReferenceAnnotation.Id.bqynAg4Pog4()}, ActualMRA={multiReferenceAnnotationType_0.Name} ({multiReferenceAnnotation.GetTypeId().bqynAg4Pog4()}), Style={dimensionStyleType}, ChildTag={independentTag.Id.bqynAg4Pog4()}, ChildTagType={independentTag.GetTypeId().bqynAg4Pog4()}");
					return true;
				}
				Log($"[{string_0}] MRA={multiReferenceAnnotationType_0.Name}, Style={dimensionStyleType}: reference khong hop le");
				subTransaction.RollBack();
			}
			catch (RegenerationFailedException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				if (subTransaction.GetStatus() == TransactionStatus.Started)
				{
					subTransaction.RollBack();
				}
				Log($"[{string_0}] MRA={multiReferenceAnnotationType_0.Name}, Style={dimensionStyleType}: {ex2.Message}");
			}
		}
		dARi6huY6ef++;
		string text = $"{string_0}: Revit tu choi MRA {multiReferenceAnnotationType_0.Name} trong View {viewSection_0.Id.bqynAg4Pog4()}; thu tag du phong dung TagTypeId={multiReferenceAnnotationType_0.TagTypeId.bqynAg4Pog4()} cua MRA";
		list_1.Add(text);
		Log(text);
		return false;
	}

	private void PW1iQz896fn(Document document_0, ViewSection viewSection_0, NPMbtTR2RrUeje8D53le npmbtTR2RrUeje8D53le_0, double double_0, bool bool_0, MultiReferenceAnnotationType multiReferenceAnnotationType_0, Element element_0, double double_1, double double_2, double double_3, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, List<string> list_1)
	{
		if (npmbtTR2RrUeje8D53le_0 == null || npmbtTR2RrUeje8D53le_0.Bars.Count == 0)
		{
			return;
		}
		npmbtTR2RrUeje8D53le_0.Bars = npmbtTR2RrUeje8D53le_0.Bars.OrderBy((cjPEijR2xCaMjlxLlE2v b) => b.U).ToList();
		Element element = ((multiReferenceAnnotationType_0 == null) ? element_0 : document_0.GetElement(multiReferenceAnnotationType_0.TagTypeId));
		double num = ((!bool_0) ? (double_3 + double_1) : (double_2 - double_1));
		XYZ xYZ = xyz_0 + num * xyz_1 + double_0 * xyz_2;
		HashSet<ElementId> source = new HashSet<ElementId>(npmbtTR2RrUeje8D53le_0.Bars.Select((cjPEijR2xCaMjlxLlE2v b) => b.Id));
		List<XYZ> list = npmbtTR2RrUeje8D53le_0.Bars.Select((cjPEijR2xCaMjlxLlE2v b) => b.Pt).ToList();
		List<XYZ> list2 = npmbtTR2RrUeje8D53le_0.Bars.Select((cjPEijR2xCaMjlxLlE2v b) => xyz_0 + b.U * xyz_1 + double_0 * xyz_2).ToList();
		bool flag = false;
		if (multiReferenceAnnotationType_0 != null)
		{
			flag = kB9iQtyQo9n(document_0, viewSection_0, multiReferenceAnnotationType_0, source.ToList(), xYZ, xyz_0 + double_0 * xyz_2, "MainRebar", list_1);
		}
		if (flag || element == null)
		{
			return;
		}
		try
		{
			if (element is FamilySymbol { IsActive: false } familySymbol)
			{
				familySymbol.Activate();
				document_0.Regenerate();
			}
			Reference reference = npmbtTR2RrUeje8D53le_0.Bars[0].Ref ?? new Reference(npmbtTR2RrUeje8D53le_0.Bars[0].Rebar);
			IndependentTag independentTag = null;
			try
			{
				independentTag = IndependentTag.Create(document_0, element.Id, viewSection_0.Id, reference, addLeader: true, TagOrientation.Horizontal, xYZ);
			}
			catch
			{
				reference = new Reference(npmbtTR2RrUeje8D53le_0.Bars[0].Rebar);
				independentTag = IndependentTag.Create(document_0, element.Id, viewSection_0.Id, reference, addLeader: true, TagOrientation.Horizontal, xYZ);
			}
			if (independentTag == null)
			{
				return;
			}
			try
			{
				independentTag.LookupParameter("Comments")?.Set("HT_FoundationDetail");
			}
			catch
			{
			}
			try
			{
				((Element)independentTag).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
			}
			catch
			{
			}
			try
			{
				independentTag.HasLeader = true;
			}
			catch
			{
			}
			try
			{
				if (independentTag.CanLeaderEndConditionBeAssigned(LeaderEndCondition.Free))
				{
					independentTag.LeaderEndCondition = LeaderEndCondition.Free;
				}
			}
			catch
			{
			}
			independentTag.TagHeadPosition = xYZ;
			List<Reference> list3 = new List<Reference>();
			for (int num2 = 1; num2 < npmbtTR2RrUeje8D53le_0.Bars.Count; num2++)
			{
				list3.Add(npmbtTR2RrUeje8D53le_0.Bars[num2].Ref ?? new Reference(npmbtTR2RrUeje8D53le_0.Bars[num2].Rebar));
			}
			if (list3.Count > 0)
			{
				try
				{
					independentTag.AddReferences(list3);
				}
				catch
				{
				}
			}
			try
			{
				document_0.Regenerate();
			}
			catch
			{
			}
			IList<Reference> list4 = G61i6cevTdE(independentTag);
			if (list4.Count == 0)
			{
				List<Reference> list5 = new List<Reference>();
				list5.Add(reference);
				list5.AddRange(list3);
				list4 = list5;
			}
			for (int num3 = 0; num3 < Math.Min(list4.Count, npmbtTR2RrUeje8D53le_0.Bars.Count); num3++)
			{
				try
				{
					independentTag.SetLeaderEnd(list4[num3], list[num3]);
					independentTag.SetLeaderElbow(list4[num3], list2[num3]);
				}
				catch
				{
				}
			}
			QpHi6GxJoKj.Add((independentTag.Id, viewSection_0.Id, "MainRebar fallback"));
			Log($"[MainRebar] FallbackTag={independentTag.Id.bqynAg4Pog4()}, ActualTagType={independentTag.GetTypeId().bqynAg4Pog4()}, ExpectedTagType={element.Id.bqynAg4Pog4()}, Leaders={Math.Min(list4.Count, npmbtTR2RrUeje8D53le_0.Bars.Count)}");
		}
		catch (Exception ex)
		{
			Log("[MainRebar] Fallback Tag failed: " + ex.Message);
			list_1.Add("Main Rebar Tag failed: " + ex.Message);
		}
	}

	private bool DQXi6VjsGmn(double double_0, List<double> list_1, double double_1, double double_2, double double_3, out double double_4, out double double_5)
	{
		_003C_003Ec__DisplayClass15_0 CS_0024_003C_003E8__locals17 = new _003C_003Ec__DisplayClass15_0();
		CS_0024_003C_003E8__locals17.n7dRfTLLxTR = list_1;
		CS_0024_003C_003E8__locals17.urmRf30j5VZ = double_3;
		CS_0024_003C_003E8__locals17.Kn7RfZJaw1o = double_0;
		double_4 = CS_0024_003C_003E8__locals17.Kn7RfZJaw1o;
		double_5 = double.MaxValue;
		if (!(double_1 <= double_2))
		{
			double num = double_1;
			double_1 = double_2;
			double_2 = num;
		}
		double num2 = Math.Max(double_1, Math.Min(double_2, CS_0024_003C_003E8__locals17.Kn7RfZJaw1o));
		if (CS_0024_003C_003E8__locals17.ssTRfNHRC3f(num2))
		{
			List<double> list = new List<double>();
			if (CS_0024_003C_003E8__locals17.n7dRfTLLxTR != null)
			{
				foreach (double item in CS_0024_003C_003E8__locals17.n7dRfTLLxTR)
				{
					double num3 = item + CS_0024_003C_003E8__locals17.urmRf30j5VZ;
					if (num3 >= double_1 && num3 <= double_2 && !CS_0024_003C_003E8__locals17.ssTRfNHRC3f(num3))
					{
						list.Add(num3);
					}
					double num4 = item - CS_0024_003C_003E8__locals17.urmRf30j5VZ;
					if (num4 >= double_1 && num4 <= double_2 && !CS_0024_003C_003E8__locals17.ssTRfNHRC3f(num4))
					{
						list.Add(num4);
					}
				}
			}
			if (!(double_1 > double_2))
			{
				if (!CS_0024_003C_003E8__locals17.ssTRfNHRC3f(double_1))
				{
					list.Add(double_1);
				}
				if (!CS_0024_003C_003E8__locals17.ssTRfNHRC3f(double_2))
				{
					list.Add(double_2);
				}
			}
			if (list.Count <= 0)
			{
				return false;
			}
			double_4 = list.OrderBy((double s) => Math.Abs(s - CS_0024_003C_003E8__locals17.Kn7RfZJaw1o)).First();
			double_5 = Math.Abs(double_4 - CS_0024_003C_003E8__locals17.Kn7RfZJaw1o);
			return true;
		}
		double_4 = num2;
		double_5 = Math.Abs(num2 - CS_0024_003C_003E8__locals17.Kn7RfZJaw1o);
		return true;
	}

	private double hm5i6nDSW5P(double double_0, List<double> list_1, double double_1, double double_2, double double_3, out double double_4)
	{
		_003C_003Ec__DisplayClass16_0 CS_0024_003C_003E8__locals24 = new _003C_003Ec__DisplayClass16_0();
		CS_0024_003C_003E8__locals24.wGPRfBfhPqH = list_1;
		CS_0024_003C_003E8__locals24.i9kRfGlR4FD = double_3;
		CS_0024_003C_003E8__locals24.qngRfwJQAN2 = double_0;
		if (!(double_1 <= double_2))
		{
			double num = double_1;
			double_1 = double_2;
			double_2 = num;
		}
		CS_0024_003C_003E8__locals24.FkTRfh9FmMl = Math.Max(double_1, Math.Min(double_2, CS_0024_003C_003E8__locals24.qngRfwJQAN2));
		double_4 = double.MaxValue;
		if (CS_0024_003C_003E8__locals24.wGPRfBfhPqH == null || CS_0024_003C_003E8__locals24.wGPRfBfhPqH.Count == 0)
		{
			return CS_0024_003C_003E8__locals24.FkTRfh9FmMl;
		}
		if (CS_0024_003C_003E8__locals24.vUsRfDDRKYp(CS_0024_003C_003E8__locals24.FkTRfh9FmMl))
		{
			List<double> list = new List<double>();
			foreach (double item in CS_0024_003C_003E8__locals24.wGPRfBfhPqH)
			{
				double num2 = item + CS_0024_003C_003E8__locals24.i9kRfGlR4FD;
				if (num2 >= double_1 && num2 <= double_2 && !CS_0024_003C_003E8__locals24.vUsRfDDRKYp(num2))
				{
					list.Add(num2);
				}
				double num3 = item - CS_0024_003C_003E8__locals24.i9kRfGlR4FD;
				if (num3 >= double_1 && num3 <= double_2 && !CS_0024_003C_003E8__locals24.vUsRfDDRKYp(num3))
				{
					list.Add(num3);
				}
			}
			if (!(double_1 > double_2))
			{
				if (!CS_0024_003C_003E8__locals24.vUsRfDDRKYp(double_1))
				{
					list.Add(double_1);
				}
				if (!CS_0024_003C_003E8__locals24.vUsRfDDRKYp(double_2))
				{
					list.Add(double_2);
				}
			}
			if (list.Count <= 0)
			{
				double result = CS_0024_003C_003E8__locals24.FkTRfh9FmMl;
				double_4 = -1.0;
				int num4 = 25;
				double num5 = (double_2 - double_1) / 25.0;
				for (int i = 0; i <= num4; i++)
				{
					double ILwRff2BWZc = double_1 + (double)i * num5;
					double num6 = CS_0024_003C_003E8__locals24.wGPRfBfhPqH.Min((double occ) => Math.Abs(ILwRff2BWZc - occ));
					if (!(num6 <= double_4))
					{
						double_4 = num6;
						result = ILwRff2BWZc;
					}
				}
				return result;
			}
			double xDGRf0hoxOn = list.OrderBy((double c) => Math.Abs(c - CS_0024_003C_003E8__locals24.qngRfwJQAN2)).First();
			double_4 = CS_0024_003C_003E8__locals24.wGPRfBfhPqH.Min((double occ) => Math.Abs(xDGRf0hoxOn - occ));
			return xDGRf0hoxOn;
		}
		double_4 = CS_0024_003C_003E8__locals24.wGPRfBfhPqH.Min((double occ) => Math.Abs(CS_0024_003C_003E8__locals24.FkTRfh9FmMl - occ));
		return CS_0024_003C_003E8__locals24.FkTRfh9FmMl;
	}

	private double U6yi6sMii45(double double_0, List<double> list_1, double double_1, double double_2, double double_3)
	{
		double double_4;
		return hm5i6nDSW5P(double_0, list_1, double_1, double_2, double_3, out double_4);
	}

	private StirrupInfo Qlli6H5uktp(Document document_0, ViewSection viewSection_0, Rebar rebar_0, double double_0, double double_1)
	{
		StirrupInfo stirrupInfo = new StirrupInfo
		{
			Rebar = rebar_0
		};
		XYZ h6gRfS6KOOM = viewSection_0.Origin;
		XYZ AI4Rf84gZUC = viewSection_0.RightDirection;
		XYZ upDirection = viewSection_0.UpDirection;
		XYZ w1fRfW0jRm0 = viewSection_0.ViewDirection;
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)viewSection_0);
		if (boundingBoxXYZ != null)
		{
			XYZ xYZ = boundingBoxXYZ.Transform.OfPoint(boundingBoxXYZ.Min);
			XYZ xYZ2 = boundingBoxXYZ.Transform.OfPoint(boundingBoxXYZ.Max);
			XYZ xYZ3 = (xYZ + xYZ2) / 2.0 - h6gRfS6KOOM;
			stirrupInfo.CenterV = xYZ3.DotProduct(upDirection);
			stirrupInfo.CenterU = xYZ3.DotProduct(AI4Rf84gZUC);
			XYZ xYZ4 = xYZ - h6gRfS6KOOM;
			XYZ xYZ5 = xYZ2 - h6gRfS6KOOM;
			double num = Math.Min(xYZ4.DotProduct(AI4Rf84gZUC), xYZ5.DotProduct(AI4Rf84gZUC));
			double num2 = Math.Max(xYZ4.DotProduct(AI4Rf84gZUC), xYZ5.DotProduct(AI4Rf84gZUC));
			double num3 = Math.Min(xYZ4.DotProduct(upDirection), xYZ5.DotProduct(upDirection));
			double num4 = Math.Max(xYZ4.DotProduct(upDirection), xYZ5.DotProduct(upDirection));
			stirrupInfo.MinU = num;
			stirrupInfo.MaxU = num2;
			stirrupInfo.MinV = num3;
			stirrupInfo.MaxV = num4;
			stirrupInfo.Width = Math.Abs(num2 - num);
			stirrupInfo.Height = Math.Abs(num4 - num3);
		}
		int numberOfBarPositions = rebar_0.NumberOfBarPositions;
		int num5 = 0;
		double num6 = double.MaxValue;
		for (int i = 0; i < numberOfBarPositions; i++)
		{
			try
			{
				if (!Fpti6Cy08ul(rebar_0, viewSection_0, i))
				{
					continue;
				}
				IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, i);
				if (centerlineCurves != null && centerlineCurves.Count > 0)
				{
					XYZ xYZ6 = centerlineCurves[0].Evaluate(0.5, normalized: true);
					double num7 = Math.Abs((xYZ6 - h6gRfS6KOOM).DotProduct(w1fRfW0jRm0));
					if (num7 < num6)
					{
						num6 = num7;
						num5 = i;
						stirrupInfo.StirrupW = (xYZ6 - h6gRfS6KOOM).DotProduct(w1fRfW0jRm0);
					}
				}
			}
			catch
			{
			}
		}
		Reference reference = null;
		try
		{
			IList<Subelement> subelements = rebar_0.GetSubelements();
			if (subelements != null && subelements.Count > 0)
			{
				int index = ((num5 >= 0 && num5 < subelements.Count) ? num5 : 0);
				reference = subelements[index].GetReference();
			}
		}
		catch
		{
		}
		if (reference == null)
		{
			try
			{
				MethodInfo method = rebar_0.GetType().GetMethod("GetReferenceToSingleBar", new Type[1] { typeof(int) });
				if (method != null)
				{
					reference = method.Invoke(rebar_0, new object[1] { num5 }) as Reference;
				}
			}
			catch
			{
			}
		}
		if (reference == null)
		{
			try
			{
				reference = new Reference(rebar_0);
			}
			catch
			{
			}
		}
		stirrupInfo.TaggableRef = reference;
		List<Tuple<Curve, Reference>> list = new List<Tuple<Curve, Reference>>();
		try
		{
			Options options = new Options
			{
				ComputeReferences = false,
				View = viewSection_0
			};
			GeometryElement geometryElement = ((Element)rebar_0).get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item4 in geometryElement)
				{
					if (!(item4 is GeometryInstance geometryInstance))
					{
						if (item4 is Curve item)
						{
							list.Add(Tuple.Create(item, reference));
						}
						continue;
					}
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (!(instanceGeometry != null))
					{
						continue;
					}
					foreach (GeometryObject item5 in instanceGeometry)
					{
						if (item5 is Curve item2)
						{
							list.Add(Tuple.Create(item2, reference));
						}
					}
				}
			}
		}
		catch
		{
		}
		if (list.Count == 0)
		{
			try
			{
				IList<Curve> centerlineCurves2 = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, num5);
				if (centerlineCurves2 != null)
				{
					foreach (Curve item6 in centerlineCurves2)
					{
						list.Add(Tuple.Create(item6, reference));
					}
				}
			}
			catch
			{
			}
		}
		List<Tuple<Curve, Reference>> list2 = new List<Tuple<Curve, Reference>>();
		if (list.Count > 0)
		{
			double num8 = list.Min((Tuple<Curve, Reference> p) => Math.Abs((p.Item1.Evaluate(0.5, normalized: true) - h6gRfS6KOOM).DotProduct(w1fRfW0jRm0)));
			foreach (Tuple<Curve, Reference> item7 in list)
			{
				if (Math.Abs((item7.Item1.Evaluate(0.5, normalized: true) - h6gRfS6KOOM).DotProduct(w1fRfW0jRm0)) - num8 < 0.05)
				{
					list2.Add(item7);
				}
			}
		}
		List<Tuple<Curve, Reference>> list3 = new List<Tuple<Curve, Reference>>();
		List<Tuple<Curve, Reference>> list4 = new List<Tuple<Curve, Reference>>();
		foreach (Tuple<Curve, Reference> item8 in list2)
		{
			Curve item3 = item8.Item1;
			XYZ endPoint = item3.GetEndPoint(0);
			XYZ xYZ7 = (item3.GetEndPoint(1) - endPoint).Normalize();
			double num9 = Math.Abs(xYZ7.DotProduct(upDirection));
			double num10 = Math.Abs(xYZ7.DotProduct(AI4Rf84gZUC));
			if (num9 <= 0.8 || !(item3.Length > 0.05))
			{
				if (num10 > 0.8 && item3.Length > 0.05)
				{
					list4.Add(item8);
				}
			}
			else
			{
				list3.Add(item8);
			}
		}
		if (list3.Count > 0)
		{
			List<Tuple<Curve, Reference>> source = list3.OrderBy((Tuple<Curve, Reference> p) => (p.Item1.Evaluate(0.5, normalized: true) - h6gRfS6KOOM).DotProduct(AI4Rf84gZUC)).ToList();
			Tuple<Curve, Reference> tuple = source.First();
			Tuple<Curve, Reference> tuple2 = source.Last();
			Tuple<Curve, Reference> tuple3 = list3.OrderByDescending((Tuple<Curve, Reference> p) => p.Item1.Length).First();
			stirrupInfo.LeftVerticalRef = reference;
			stirrupInfo.LeftVerticalU = (tuple.Item1.Evaluate(0.5, normalized: true) - h6gRfS6KOOM).DotProduct(AI4Rf84gZUC);
			if (stirrupInfo.StirrupW == 0.0)
			{
				stirrupInfo.StirrupW = (tuple.Item1.Evaluate(0.5, normalized: true) - h6gRfS6KOOM).DotProduct(w1fRfW0jRm0);
			}
			stirrupInfo.RightVerticalRef = reference;
			stirrupInfo.RightVerticalU = (tuple2.Item1.Evaluate(0.5, normalized: true) - h6gRfS6KOOM).DotProduct(AI4Rf84gZUC);
			stirrupInfo.MainVerticalRef = reference;
			stirrupInfo.MainVerticalU = (tuple3.Item1.Evaluate(0.5, normalized: true) - h6gRfS6KOOM).DotProduct(AI4Rf84gZUC);
		}
		if (list4.Count > 0)
		{
			Tuple<Curve, Reference> tuple4 = list4.OrderByDescending((Tuple<Curve, Reference> p) => p.Item1.Length).First();
			stirrupInfo.MainHorizontalRef = reference;
			XYZ xYZ8 = tuple4.Item1.Evaluate(0.5, normalized: true);
			stirrupInfo.MainHorizontalV = (xYZ8 - h6gRfS6KOOM).DotProduct(upDirection);
			stirrupInfo.MainHorizontalU = (xYZ8 - h6gRfS6KOOM).DotProduct(AI4Rf84gZUC);
			if (stirrupInfo.StirrupW == 0.0)
			{
				stirrupInfo.StirrupW = (xYZ8 - h6gRfS6KOOM).DotProduct(w1fRfW0jRm0);
			}
		}
		Parameter parameter = rebar_0.LookupParameter("@HT_RebarTag");
		string text = ((parameter == null) ? "" : (parameter.AsString() ?? "").ToLower());
		double num11 = ((list3.Count <= 0) ? 0.0 : list3.Max((Tuple<Curve, Reference> p) => p.Item1.Length));
		double num12 = ((list4.Count <= 0) ? 0.0 : list4.Max((Tuple<Curve, Reference> p) => p.Item1.Length));
		if (list3.Count < 2 || list4.Count < 2 || !(stirrupInfo.Width >= double_0 * 0.5) || !(stirrupInfo.Height >= double_1 * 0.5))
		{
			if (!text.Contains("đai ngang") && !text.Contains("đai giá") && !text.Contains("đai thép dọc hông") && (!text.Contains("càng cua") || text.Contains("đứng")))
			{
				if (text.Contains("đai đứng"))
				{
					stirrupInfo.IsVerticalCLink = true;
				}
				else if (!(num12 > num11) || !(stirrupInfo.Height < double_1 * 0.5))
				{
					if (num11 <= num12 || !(stirrupInfo.Width < double_0 * 0.5))
					{
						stirrupInfo.IsHorizontalCLink = false;
						stirrupInfo.IsVerticalCLink = false;
					}
					else
					{
						stirrupInfo.IsVerticalCLink = true;
					}
				}
				else
				{
					stirrupInfo.IsHorizontalCLink = true;
				}
			}
			else
			{
				stirrupInfo.IsHorizontalCLink = true;
			}
		}
		else
		{
			stirrupInfo.IsHorizontalCLink = false;
			stirrupInfo.IsVerticalCLink = false;
		}
		return stirrupInfo;
	}

	public void zmBi6UmSTEN()
	{
		QpHi6GxJoKj.Clear();
		dARi6huY6ef = 0;
	}

	public int LJui6LnD3V2(Document document_0)
	{
		int num = dARi6huY6ef;
		foreach (var item in QpHi6GxJoKj)
		{
			try
			{
				IndependentTag independentTag = document_0.GetElement(item.Item1) as IndependentTag;
				View view = document_0.GetElement(item.Item2) as View;
				bool flag2;
				bool flag = (flag2 = independentTag != null && view != null) && independentTag.IsHidden(view);
				bool flag3 = flag2 && independentTag.IsOrphaned;
				bool flag4 = flag2 && ((Element)independentTag).get_BoundingBox(view) != null;
				Log($"[TagAfterCommit] {item.Item3}, View={item.Item2.bqynAg4Pog4()}, Tag={item.Item1.bqynAg4Pog4()}, Exists={flag2}, Hidden={flag}, Orphaned={flag3}, HasViewBounds={flag4}");
				if ((!flag2 | flag | flag3) || !flag4)
				{
					num++;
				}
			}
			catch (Exception ex)
			{
				num++;
				Log($"[TagAfterCommit] Tag={item.Item1.bqynAg4Pog4()}: {ex.Message}");
			}
		}
		zmBi6UmSTEN();
		return num;
	}

	private static bool Fpti6Cy08ul(Rebar rebar_0, View view_0, int int_1)
	{
		if (rebar_0.DoesBarExistAtPosition(int_1))
		{
			return !rebar_0.IsBarHidden(view_0, int_1);
		}
		return false;
	}

	private IList<Curve> NSqi6iDwceY(Rebar rebar_0, bool bool_0, bool bool_1, bool bool_2, MultiplanarOption multiplanarOption_0, int int_1)
	{
		if (rebar_0 != null)
		{
			IList<Curve> list = null;
			try
			{
				list = rebar_0.GetCenterlineCurves(bool_0, bool_1, bool_2, multiplanarOption_0, int_1);
			}
			catch
			{
			}
			if (list == null || list.Count == 0 || int_1 <= 0)
			{
				return list ?? new List<Curve>();
			}
			try
			{
				if (rebar_0 != null)
				{
					IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(bool_0, bool_1, bool_2, multiplanarOption_0, 0);
					if (centerlineCurves != null && centerlineCurves.Count > 0 && list[0].GetEndPoint(0).IsAlmostEqualTo(centerlineCurves[0].GetEndPoint(0), 0.0001))
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
						if (shapeDrivenAccessor != null)
						{
							Transform barPositionTransform = shapeDrivenAccessor.GetBarPositionTransform(int_1);
							if (barPositionTransform != null && !barPositionTransform.IsIdentity)
							{
								List<Curve> list2 = new List<Curve>(list.Count);
								foreach (Curve item in list)
								{
									list2.Add(item.CreateTransformed(barPositionTransform));
								}
								return list2;
							}
						}
					}
				}
			}
			catch
			{
			}
			return list;
		}
		return new List<Curve>();
	}

	private int p0qi6eSlZtj(Rebar rebar_0, ViewSection viewSection_0)
	{
		if (rebar_0 == null || viewSection_0 == null)
		{
			return 0;
		}
		int numberOfBarPositions = rebar_0.NumberOfBarPositions;
		if (numberOfBarPositions > 1)
		{
			int result = 0;
			double num = double.MaxValue;
			XYZ upmRfuSD1of = viewSection_0.Origin;
			XYZ h3ERf1Pj4NC = viewSection_0.ViewDirection;
			for (int i = 0; i < numberOfBarPositions; i++)
			{
				try
				{
					if (!Fpti6Cy08ul(rebar_0, viewSection_0, i))
					{
						continue;
					}
					IList<Curve> list = NSqi6iDwceY(rebar_0, bool_0: false, bool_1: false, bool_2: false, MultiplanarOption.IncludeAllMultiplanarCurves, i);
					if (list != null && list.Count > 0)
					{
						double num2 = list.Min((Curve c) => Math.Abs((c.Evaluate(0.5, normalized: true) - upmRfuSD1of).DotProduct(h3ERf1Pj4NC)));
						if (num2 < num)
						{
							num = num2;
							result = i;
						}
					}
				}
				catch
				{
				}
			}
			return result;
		}
		return 0;
	}

	private List<Reference> ifWi6lBJ9Wx(Rebar rebar_0, View view_0, Reference reference_0)
	{
		List<(Reference, double, bool)> list = new List<(Reference, double, bool)>();
		IList<Subelement> subelements = rebar_0.GetSubelements();
		List<int> list2 = new List<int>();
		for (int i = 0; i < rebar_0.NumberOfBarPositions; i++)
		{
			if (rebar_0.DoesBarExistAtPosition(i))
			{
				list2.Add(i);
			}
		}
		bool flag = subelements.Count == rebar_0.NumberOfBarPositions;
		bool flag2 = subelements.Count == list2.Count;
		if (flag || flag2)
		{
			string text = null;
			try
			{
				text = reference_0?.ConvertToStableRepresentation(rebar_0.Document);
			}
			catch
			{
			}
			for (int j = 0; j < subelements.Count; j++)
			{
				int num = ((!flag) ? list2[j] : j);
				if (!Fpti6Cy08ul(rebar_0, view_0, num))
				{
					continue;
				}
				Reference reference = subelements[j].GetReference();
				if (reference == null)
				{
					continue;
				}
				double item = double.MaxValue;
				try
				{
					IList<Curve> list3 = NSqi6iDwceY(rebar_0, bool_0: false, bool_1: false, bool_2: false, MultiplanarOption.IncludeAllMultiplanarCurves, num);
					if (list3.Count > 0)
					{
						item = list3.Min((Curve c) => Math.Abs((c.Evaluate(0.5, normalized: true) - view_0.Origin).DotProduct(view_0.ViewDirection)));
					}
				}
				catch (Exception ex)
				{
					Log($"[TagReference] Rebar={rebar_0.Id.bqynAg4Pog4()}, Position={num}: {ex.Message}");
				}
				string text2 = reference.ConvertToStableRepresentation(rebar_0.Document);
				list.Add((reference, item, text != null && text2 == text));
			}
			return list.OrderByDescending(((Reference Ref, double Distance, bool Preferred) c) => c.Preferred).ThenBy(((Reference Ref, double Distance, bool Preferred) c) => c.Distance).Select(((Reference Ref, double Distance, bool Preferred) c) => c.Ref)
				.ToList();
		}
		Log($"[TagReference] Rebar={rebar_0.Id.bqynAg4Pog4()}, SubElements={subelements.Count}, Positions={rebar_0.NumberOfBarPositions}, Existing={list2.Count}: khong anh xa duoc thanh con");
		return new List<Reference>();
	}

	private IndependentTag yEai6MsCvf6(Document document_0, ViewSection viewSection_0, Rebar rebar_0, Element element_0, Reference reference_0, XYZ xyz_0, string string_0, List<string> list_1, out Reference reference_1)
	{
		reference_1 = null;
		if (rebar_0 == null || !(element_0 is FamilySymbol familySymbol))
		{
			dARi6huY6ef++;
			list_1.Add(string_0 + ": thieu Rebar hoac FamilySymbol tag");
			return null;
		}
		List<Reference> list;
		try
		{
			list = ifWi6lBJ9Wx(rebar_0, viewSection_0, reference_0);
			if (!familySymbol.IsActive)
			{
				familySymbol.Activate();
				document_0.Regenerate();
			}
		}
		catch (RegenerationFailedException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			dARi6huY6ef++;
			list_1.Add(string_0 + ": " + ex2.Message);
			Log($"[{string_0}] Rebar={rebar_0.Id.bqynAg4Pog4()}, View={viewSection_0.Id.bqynAg4Pog4()}: {ex2.Message}");
			return null;
		}
		foreach (Reference item in list)
		{
			using SubTransaction subTransaction = new SubTransaction(document_0);
			subTransaction.Start();
			try
			{
				IndependentTag independentTag = IndependentTag.Create(document_0, familySymbol.Id, viewSection_0.Id, item, addLeader: false, TagOrientation.Horizontal, xyz_0);
				document_0.Regenerate();
				if (independentTag == null || independentTag.IsOrphaned || ((Element)independentTag).get_BoundingBox((View)viewSection_0) == null)
				{
					throw new System.InvalidOperationException("Tag khong co lien ket hop le hoac khong co bounding box trong view");
				}
				if (subTransaction.Commit() != TransactionStatus.Committed)
				{
					throw new System.InvalidOperationException("Khong commit duoc tag");
				}
				reference_1 = item;
				QpHi6GxJoKj.Add((independentTag.Id, viewSection_0.Id, string_0));
				Log($"[{string_0}] Created={independentTag.Id.bqynAg4Pog4()}, Rebar={rebar_0.Id.bqynAg4Pog4()}, View={viewSection_0.Id.bqynAg4Pog4()}, Type={familySymbol.Id.bqynAg4Pog4()}");
				return independentTag;
			}
			catch (RegenerationFailedException)
			{
				throw;
			}
			catch (Exception ex4)
			{
				if (subTransaction.GetStatus() == TransactionStatus.Started)
				{
					subTransaction.RollBack();
				}
				Log($"[{string_0}] Rebar={rebar_0.Id.bqynAg4Pog4()}: {ex4.Message}");
			}
		}
		dARi6huY6ef++;
		string text = $"{string_0}: khong tao duoc tag cho Rebar {rebar_0.Id.bqynAg4Pog4()} ({list.Count} reference thanh con hien thi)";
		list_1.Add(text);
		Log(text);
		return null;
	}

	private Reference zgJi69jjfUB(Rebar rebar_0, View view_0, int int_1 = 0)
	{
		if (rebar_0 != null)
		{
			Reference reference = null;
			try
			{
				IList<Subelement> subelements = rebar_0.GetSubelements();
				if (subelements != null && subelements.Count > 0)
				{
					int num = 0;
					if (subelements.Count != rebar_0.NumberOfBarPositions)
					{
						List<int> list = new List<int>();
						for (int i = 0; i < rebar_0.NumberOfBarPositions; i++)
						{
							if (rebar_0.DoesBarExistAtPosition(i))
							{
								list.Add(i);
							}
						}
						int num2 = list.IndexOf(int_1);
						num = ((num2 >= 0 && num2 < subelements.Count) ? num2 : Math.Min(int_1, subelements.Count - 1));
						if (num < 0)
						{
							num = 0;
						}
					}
					else
					{
						num = ((int_1 >= 0 && int_1 < subelements.Count) ? int_1 : 0);
					}
					reference = subelements[num].GetReference();
				}
			}
			catch
			{
			}
			if (reference == null)
			{
				try
				{
					MethodInfo method = rebar_0.GetType().GetMethod("GetReferenceToSingleBar", new Type[1] { typeof(int) });
					if (method != null)
					{
						reference = method.Invoke(rebar_0, new object[1] { int_1 }) as Reference;
					}
				}
				catch
				{
				}
			}
			if (reference == null && view_0 != null)
			{
				try
				{
					Options options = new Options
					{
						ComputeReferences = true,
						View = view_0
					};
					GeometryElement geometryElement = ((Element)rebar_0).get_Geometry(options);
					if (geometryElement != null)
					{
						foreach (GeometryObject item in geometryElement)
						{
							if (item is GeometryInstance geometryInstance)
							{
								GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
								if (instanceGeometry != null)
								{
									foreach (GeometryObject item2 in instanceGeometry)
									{
										if (item2 is Curve { Reference: not null } curve)
										{
											reference = curve.Reference;
											break;
										}
									}
								}
							}
							else if (item is Curve { Reference: not null } curve2)
							{
								reference = curve2.Reference;
								break;
							}
							if (reference == null)
							{
								continue;
							}
							break;
						}
					}
				}
				catch
				{
				}
			}
			if (reference == null)
			{
				try
				{
					reference = new Reference(rebar_0);
				}
				catch
				{
				}
			}
			return reference;
		}
		return null;
	}

	private Reference VDMi6x3f9gA(Rebar rebar_0, ViewSection viewSection_0)
	{
		if (rebar_0 == null)
		{
			return null;
		}
		int int_ = p0qi6eSlZtj(rebar_0, viewSection_0);
		return zgJi69jjfUB(rebar_0, viewSection_0, int_);
	}

	private IndependentTag kSFi6mU2KkS(Document document_0, ViewSection viewSection_0, Element element_0, Reference reference_0, Rebar rebar_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, List<string> list_1, string string_0, bool bool_0)
	{
		if (element_0 == null || rebar_0 == null)
		{
			return null;
		}
		try
		{
			rebar_0.SetUnobscuredInView(viewSection_0, unobscured: true);
		}
		catch
		{
		}
		IndependentTag independentTag = yEai6MsCvf6(document_0, viewSection_0, rebar_0, element_0, reference_0, xyz_0, "StirrupTag " + string_0, list_1, out var reference_1);
		if (independentTag != null)
		{
			try
			{
				independentTag.LookupParameter("Comments")?.Set("HT_FoundationDetail");
			}
			catch
			{
			}
			try
			{
				((Element)independentTag).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_FoundationDetail");
			}
			catch
			{
			}
			try
			{
				independentTag.HasLeader = true;
				LeaderEndCondition leaderEndCondition = ((!bool_0) ? LeaderEndCondition.Free : LeaderEndCondition.Attached);
				if (independentTag.CanLeaderEndConditionBeAssigned(leaderEndCondition))
				{
					independentTag.LeaderEndCondition = leaderEndCondition;
				}
			}
			catch
			{
			}
			try
			{
				document_0.Regenerate();
			}
			catch
			{
			}
			try
			{
				independentTag.TagHeadPosition = xyz_0;
			}
			catch
			{
			}
			IList<Reference> list = G61i6cevTdE(independentTag);
			Reference reference = ((list != null && list.Count > 0) ? list[0] : reference_1);
			if (reference != null && !bool_0)
			{
				if (independentTag.LeaderEndCondition == LeaderEndCondition.Free)
				{
					try
					{
						independentTag.SetLeaderEnd(reference, xyz_1);
					}
					catch (Exception ex)
					{
						Log("[StirrupTag] SetLeaderEnd failed: " + ex.Message);
					}
				}
				try
				{
					independentTag.SetLeaderElbow(reference, xyz_2);
				}
				catch (Exception ex2)
				{
					Log("[StirrupTag] SetLeaderElbow failed: " + ex2.Message);
				}
			}
			Log($"[StirrupLeader] Rebar={rebar_0.Id.bqynAg4Pog4()}, AttachedRequested={bool_0}, Actual={independentTag.LeaderEndCondition}, HasElbow={reference != null && independentTag.HasLeaderElbow(reference)}");
			Log($"[StirrupTag] SUCCESS: Created {string_0} Stirrup Tag {independentTag.Id.bqynAg4Pog4()} with Type={element_0.Name} ({element_0.Id.bqynAg4Pog4()})");
		}
		return independentTag;
	}

	private List<(XYZ, int)> APVi6juAp9W(Rebar rebar_0, ViewSection viewSection_0)
	{
		List<(XYZ, int)> list = new List<(XYZ, int)>();
		if (rebar_0 == null || viewSection_0 == null)
		{
			return list;
		}
		int numberOfBarPositions = rebar_0.NumberOfBarPositions;
		XYZ origin = viewSection_0.Origin;
		XYZ viewDirection = viewSection_0.ViewDirection;
		for (int i = 0; i < numberOfBarPositions; i++)
		{
			if (!Fpti6Cy08ul(rebar_0, viewSection_0, i))
			{
				continue;
			}
			IList<Curve> list2 = null;
			try
			{
				list2 = NSqi6iDwceY(rebar_0, bool_0: true, bool_1: false, bool_2: false, MultiplanarOption.IncludeAllMultiplanarCurves, i);
			}
			catch
			{
			}
			if (list2 == null || list2.Count == 0)
			{
				continue;
			}
			bool flag = false;
			foreach (Curve item3 in list2)
			{
				if (!(item3 is Line line))
				{
					int num = 10;
					for (int j = 0; j < num; j++)
					{
						double parameter = (double)j / (double)num;
						double parameter2 = (double)(j + 1) / (double)num;
						XYZ xYZ = item3.Evaluate(parameter, normalized: true);
						XYZ xYZ2 = item3.Evaluate(parameter2, normalized: true);
						double num2 = (xYZ - origin).DotProduct(viewDirection);
						double num3 = (xYZ2 - origin).DotProduct(viewDirection);
						if ((!(num2 < 0.0) && !(num3 > 0.0)) || (!(num2 > 0.0) && num3 >= 0.0))
						{
							if (Math.Abs(num3 - num2) <= 1E-05)
							{
								list.Add((xYZ, i));
							}
							else
							{
								double num4 = (0.0 - num2) / (num3 - num2);
								XYZ item = xYZ + num4 * (xYZ2 - xYZ);
								list.Add((item, i));
							}
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
					continue;
				}
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				double num5 = (endPoint - origin).DotProduct(viewDirection);
				double num6 = (endPoint2 - origin).DotProduct(viewDirection);
				if ((!(num5 < 0.0) && num6 <= 0.0) || (num5 <= 0.0 && num6 >= 0.0))
				{
					if (Math.Abs(num6 - num5) <= 1E-05)
					{
						list.Add((endPoint, i));
					}
					else
					{
						double num7 = (0.0 - num5) / (num6 - num5);
						XYZ item2 = endPoint + num7 * (endPoint2 - endPoint);
						list.Add((item2, i));
					}
					flag = true;
					break;
				}
			}
		}
		return list;
	}

	private bool EOLi6Nf0Obu(Rebar rebar_0, ViewSection viewSection_0)
	{
		if (rebar_0 == null)
		{
			return false;
		}
		Parameter parameter = rebar_0.LookupParameter("@HT_RebarTag");
		if (parameter != null && parameter.HasValue)
		{
			string text = (parameter.AsString() ?? "").ToLower();
			if (text.Contains("dai") || text.Contains("đai") || text.Contains("càng cua") || text.Contains("cang cua") || text.Contains("tie") || text.Contains("stirrup"))
			{
				return true;
			}
			if (text.Contains("chủ") || text.Contains("chu") || text.Contains("gia cường") || text.Contains("gia cuong") || text.Contains("dọc hông") || text.Contains("doc hong") || text.Contains("giá") || text.Contains("gia"))
			{
				return false;
			}
		}
		Document document = rebar_0.Document;
		ElementId shapeId = rebar_0.GetShapeId();
		if (shapeId != ElementId.InvalidElementId && document.GetElement(shapeId) is RebarShape rebarShape)
		{
			if (rebarShape.RebarStyle == RebarStyle.StirrupTie)
			{
				return true;
			}
			string text2 = rebarShape.Name.ToLower();
			if (text2.Contains("stirrup") || text2.Contains("đai") || text2.Contains("dai") || text2.Contains("tie") || text2.Contains("càng cua") || text2.Contains("cang cua") || text2.StartsWith("t1") || text2.StartsWith("m_t1") || text2.StartsWith("51") || text2.StartsWith("00"))
			{
				return true;
			}
		}
		try
		{
			RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
			if (shapeDrivenAccessor != null)
			{
				XYZ normal = shapeDrivenAccessor.Normal;
				XYZ viewDirection = viewSection_0.ViewDirection;
				double num = normal.AngleTo(viewDirection);
				if (num < 0.78 || Math.Abs(num - Math.PI) < 0.78)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox((View)viewSection_0);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ = boundingBoxXYZ.Max - boundingBoxXYZ.Min;
				double num2 = Math.Abs(xYZ.DotProduct(viewSection_0.RightDirection));
				double num3 = Math.Abs(xYZ.DotProduct(viewSection_0.UpDirection));
				if (num2 > 0.49212598425196846 || num3 > 0.49212598425196846)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}

	private static IList<Reference> G61i6cevTdE(object object_1)
	{
		if (object_1 != null)
		{
			try
			{
				MethodInfo method = object_1.GetType().GetMethod("GetTaggedReferences");
				if (method != null)
				{
					object obj = method.Invoke(object_1, null);
					if (obj is IList<Reference> result)
					{
						return result;
					}
					if (obj is ICollection<Reference> source)
					{
						return source.ToList();
					}
					if (obj is IEnumerable enumerable)
					{
						List<Reference> list = new List<Reference>();
						foreach (object item2 in enumerable)
						{
							if (item2 is Reference item)
							{
								list.Add(item);
							}
						}
						return list;
					}
				}
			}
			catch
			{
			}
			return new List<Reference>();
		}
		return new List<Reference>();
	}

	private XYZ mY9i6TaDYXL(Rebar rebar_0, ViewSection viewSection_0, out bool bool_0)
	{
		bool_0 = false;
		if (rebar_0 != null && viewSection_0 != null)
		{
			try
			{
				XYZ viewDirection = viewSection_0.ViewDirection;
				_ = viewSection_0.UpDirection;
				IList<Curve> list = null;
				try
				{
					list = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
				}
				catch
				{
				}
				if (list == null || list.Count == 0)
				{
					try
					{
						list = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
					}
					catch
					{
					}
				}
				if (list != null && list.Count > 0)
				{
					Curve curve = null;
					foreach (Curve item in list)
					{
						if (Math.Abs((item.GetEndPoint(1) - item.GetEndPoint(0)).Normalize().DotProduct(viewDirection)) <= 0.75)
						{
							if (curve == null || item.Length > curve.Length)
							{
								curve = item;
							}
							continue;
						}
						bool_0 = true;
						return (item.GetEndPoint(0) + item.GetEndPoint(1)) / 2.0;
					}
					if (curve != null)
					{
						return (curve.GetEndPoint(0) + curve.GetEndPoint(1)) / 2.0;
					}
				}
			}
			catch
			{
			}
			return null;
		}
		return null;
	}

	private XYZ VUci63Tp6g3(Rebar rebar_0, ViewSection viewSection_0, int int_1, out Reference reference_0)
	{
		reference_0 = null;
		try
		{
			XYZ rightDirection = viewSection_0.RightDirection;
			XYZ upDirection = viewSection_0.UpDirection;
			XYZ viewDirection = viewSection_0.ViewDirection;
			IList<Subelement> subelements = rebar_0.GetSubelements();
			int num = ((subelements != null && subelements.Count > 0) ? subelements.Count : rebar_0.NumberOfBarPositions);
			if (num >= int_1)
			{
				IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
				XYZ xYZ = null;
				double num2 = 0.0;
				double num3 = 0.0;
				foreach (Curve item in centerlineCurves)
				{
					if (!(Math.Abs((item.GetEndPoint(1) - item.GetEndPoint(0)).Normalize().DotProduct(viewDirection)) <= 0.9))
					{
						xYZ = (item.GetEndPoint(0) + item.GetEndPoint(1)) / 2.0;
						num2 = (xYZ - viewSection_0.Origin).DotProduct(upDirection);
						num3 = (xYZ - viewSection_0.Origin).DotProduct(viewDirection);
						break;
					}
				}
				if (xYZ == null)
				{
					return null;
				}
				double num4 = (xYZ - viewSection_0.Origin).DotProduct(rightDirection);
				RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
				Transform barPositionTransform = shapeDrivenAccessor.GetBarPositionTransform(0);
				Transform barPositionTransform2 = shapeDrivenAccessor.GetBarPositionTransform(num - 1);
				double num5 = (barPositionTransform.Origin - viewSection_0.Origin).DotProduct(rightDirection);
				double num6 = (barPositionTransform2.Origin - viewSection_0.Origin).DotProduct(rightDirection);
				double num7 = ((num <= 1) ? 0.0 : (Math.Abs(num6 - num5) / (double)(num - 1)));
				double num8 = Math.Max(num5, num6);
				double num9 = num4 - num5;
				double num10 = num8 + num9 - (double)(int_1 - 1) * num7;
				XYZ result = viewSection_0.Origin + rightDirection * num10 + upDirection * num2 + viewDirection * num3;
				bool flag = num6 > num5;
				if (subelements != null && subelements.Count > 0)
				{
					int num11 = ((!flag) ? (int_1 - 1) : (num - int_1));
					if (num11 < 0)
					{
						num11 = 0;
					}
					if (num11 >= subelements.Count)
					{
						num11 = subelements.Count - 1;
					}
					reference_0 = subelements[num11].GetReference();
				}
				return result;
			}
			return null;
		}
		catch
		{
		}
		return null;
	}

	private void Iasi6Z4ilPc(Document document_0, GeometryElement geometryElement_0, List<Solid> list_1)
	{
		if (geometryElement_0 == null)
		{
			return;
		}
		List<Solid> list = new List<Solid>();
		Ujhi6P4A7n2(document_0, geometryElement_0, list);
		foreach (Solid item in list)
		{
			if (item != null && item.Volume > 1E-05)
			{
				list_1.Add(item);
			}
		}
	}

	private void Ujhi6P4A7n2(Document document_0, GeometryElement geometryElement_0, List<Solid> list_1)
	{
		if (geometryElement_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >0.0 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					Ujhi6P4A7n2(document_0, geometryInstance.GetInstanceGeometry(), list_1);
				}
			}
			else
			{
				list_1.Add(solid);
			}
		}
	}

	private XYZ[] Jlqi6RD39JG(Edge edge_0)
	{
		try
		{
			return edge_0.Tessellate().ToArray();
		}
		catch
		{
			return new XYZ[2]
			{
				edge_0.AsCurve().GetEndPoint(0),
				edge_0.AsCurve().GetEndPoint(1)
			};
		}
	}

	private List<double> NPFi6JJbQ16(List<double> list_1, double double_0)
	{
		if (list_1.Any())
		{
			List<double> list = (from x in list_1.Distinct()
				orderby x
				select x).ToList();
			List<double> list2 = new List<double>();
			double num = list[0];
			double num2 = list[0];
			int num3 = 1;
			for (int num4 = 1; num4 < list.Count; num4++)
			{
				if (list[num4] - num > double_0)
				{
					list2.Add(num2 / (double)num3);
					num = list[num4];
					num2 = list[num4];
					num3 = 1;
				}
				else
				{
					num2 += list[num4];
					num3++;
				}
			}
			list2.Add(num2 / (double)num3);
			return list2;
		}
		return new List<double>();
	}

	private double E8Ui6DNiKpH(DimensionType dimensionType_0)
	{
		double result = 5.0 / 127.0;
		if (dimensionType_0 != null)
		{
			Parameter parameter = ((Element)dimensionType_0).get_Parameter(BuiltInParameter.DIM_STYLE_DIM_LINE_SNAP_DIST);
			if (parameter != null && parameter.StorageType == StorageType.Double)
			{
				double num = parameter.AsDouble();
				if (num > 0.0)
				{
					return num;
				}
			}
			return result;
		}
		return result;
	}

	private static string USRi6bXxA7v(object object_1, int int_1 = 10, int int_2 = 150)
	{
		if (object_1 != null)
		{
			int value = int_1;
			int value2 = int_2;
			try
			{
				double num = ((Element)object_1).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble() ?? 0.0;
				if (num > 0.0)
				{
					value = (int)Math.Round(num * 304.8);
				}
			}
			catch
			{
			}
			try
			{
				double maxSpacing = ((Rebar)object_1).MaxSpacing;
				if (maxSpacing > 0.01)
				{
					value2 = (int)(Math.Round(maxSpacing * 304.8 / 5.0) * 5.0);
				}
			}
			catch
			{
			}
			return $"Ø{value}a{value2}";
		}
		return $"Ø{int_1}a{int_2}";
	}

	public MongBangPreviewSection KAgi6vHC4C9(Document document_0, ViewSection viewSection_0, Element element_0)
	{
		if (document_0 == null || viewSection_0 == null || element_0 == null)
		{
			return null;
		}
		try
		{
			Options options = new Options
			{
				ComputeReferences = false
			};
			List<Solid> list = new List<Solid>();
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				Iasi6Z4ilPc(document_0, geometryElement, list);
			}
			if (!list.Any() && element_0 is FamilyInstance familyInstance)
			{
				try
				{
					Iasi6Z4ilPc(document_0, familyInstance.GetOriginalGeometry(options), list);
				}
				catch
				{
				}
			}
			if (!list.Any())
			{
				return null;
			}
			XYZ rightDirection = viewSection_0.RightDirection;
			XYZ upDirection = viewSection_0.UpDirection;
			XYZ viewDirection = viewSection_0.ViewDirection;
			XYZ origin = viewSection_0.Origin;
			double num = Sh4iQAAHldt(element_0, new string[7] { "b_dam", "b dầm", "b dầm móng", "Beam Width", "Hd", "Hd_ChieuCaoDam", "B_Dam" });
			double num2 = Sh4iQAAHldt(element_0, new string[7] { "Thickness", "h", "H", "Cao", "Chiều cao", "Foundation Thickness", "H_ChieuCaoMong" });
			double num3 = Sh4iQAAHldt(element_0, new string[3] { "h1", "H1", "H1_ChieuCaoMong" });
			double num4 = Sh4iQAAHldt(element_0, new string[3] { "h2", "H2", "H2_ChieuCaoMong" });
			double num5 = Sh4iQAAHldt(element_0, new string[2] { "h3", "H3_ChieuCaoCoMong" });
			Sh4iQAAHldt(element_0, new string[8] { "B1", "b1", "B1_CanhMong", "b_trai", "cánh trái", "Cánh trái", "CanhTrai", "b1_CanhMong" });
			Sh4iQAAHldt(element_0, new string[8] { "B2", "b2", "B2_CanhMong", "b_phai", "cánh phải", "Cánh phải", "CanhPhai", "b2_CanhMong" });
			double num6 = double.MinValue;
			double num7 = double.MaxValue;
			List<double> list2 = new List<double>();
			List<double> list3 = new List<double>();
			foreach (Solid item3 in list)
			{
				if (item3 == null)
				{
					continue;
				}
				foreach (Face face in item3.Faces)
				{
					if (!(face is PlanarFace planarFace))
					{
						continue;
					}
					double num8 = planarFace.FaceNormal.DotProduct(upDirection);
					double num9 = (planarFace.Origin - origin).DotProduct(upDirection);
					if (!(num8 <= 0.85) && num9 > num6)
					{
						num6 = num9;
					}
					if (!(num8 >= -0.85))
					{
						list2.Add(num9);
					}
					foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
					{
						foreach (Edge item4 in edgeLoop)
						{
							XYZ[] array = Jlqi6RD39JG(item4);
							for (int i = 0; i < array.Length; i++)
							{
								double num10 = (array[i] - origin).DotProduct(upDirection);
								if (!(num10 <= num6))
								{
									num6 = num10;
								}
								if (!(num10 >= num7))
								{
									num7 = num10;
								}
							}
						}
					}
				}
			}
			if (num6 == double.MinValue || num7 == double.MaxValue)
			{
				return null;
			}
			double num11 = double.MinValue;
			double num12 = double.MaxValue;
			foreach (Solid item5 in list)
			{
				if (item5 == null)
				{
					continue;
				}
				foreach (Face face2 in item5.Faces)
				{
					if (!(face2 is PlanarFace planarFace2))
					{
						continue;
					}
					double value = planarFace2.FaceNormal.DotProduct(rightDirection);
					if (!(Math.Abs(planarFace2.FaceNormal.DotProduct(upDirection)) < 0.25) || !(Math.Abs(value) > 0.75))
					{
						continue;
					}
					double num13 = double.MinValue;
					foreach (EdgeArray edgeLoop2 in planarFace2.EdgeLoops)
					{
						foreach (Edge item6 in edgeLoop2)
						{
							XYZ[] array = Jlqi6RD39JG(item6);
							for (int i = 0; i < array.Length; i++)
							{
								double num14 = (array[i] - origin).DotProduct(upDirection);
								if (!(num14 <= num13))
								{
									num13 = num14;
								}
							}
						}
					}
					if (num13 > num6 - 250.0 / 381.0)
					{
						list3.Add((planarFace2.Origin - origin).DotProduct(rightDirection));
					}
				}
			}
			if (list3.Count >= 2)
			{
				List<double> list4 = NPFi6JJbQ16(list3, 0.049212598425196846);
				if (list4.Count >= 2)
				{
					num11 = list4.Min();
					num12 = list4.Max();
				}
			}
			List<Rebar> list5 = (from Rebar r in new FilteredElementCollector(document_0, viewSection_0.Id).OfClass(typeof(Rebar))
				where !r.IsHidden(viewSection_0)
				select r).ToList();
			if (num11 == double.MinValue || num12 == double.MaxValue || num12 - num11 < 75.0 / 127.0)
			{
				try
				{
					StirrupInfo stirrupInfo = (from s in (from r in list5
							where EOLi6Nf0Obu(r, viewSection_0)
							select Qlli6H5uktp(document_0, viewSection_0, r, 1.0, 2.0)).ToList()
						orderby s.Height * s.Width descending
						select s).FirstOrDefault();
					if (stirrupInfo != null)
					{
						double num15 = 0.11482939632545931;
						num11 = stirrupInfo.MinU - num15;
						num12 = stirrupInfo.MaxU + num15;
					}
				}
				catch
				{
				}
			}
			if (num11 == double.MinValue || num12 == double.MaxValue || num12 - num11 < 75.0 / 127.0)
			{
				double num16 = ((num <= 0.0) ? 0.9842519685039369 : num);
				num11 = (0.0 - num16) / 2.0;
				num12 = num16 / 2.0;
			}
			double num17 = num7;
			double num18 = num7;
			bool flag = false;
			if (list2.Any())
			{
				List<double> list6 = NPFi6JJbQ16(list2, 25.0 / 762.0);
				if (list6.Count >= 2)
				{
					double num19 = list6[0];
					double num20 = list6[1];
					double num21 = num20 - num19;
					if (num21 >= 50.0 / 381.0 && num21 <= 625.0 / 762.0)
					{
						num18 = num19;
						num17 = num20;
						flag = true;
					}
				}
			}
			if (!flag && num2 > 0.0)
			{
				double num22 = num6 - num2;
				if (num22 > num7 + 50.0 / 381.0 && num22 < num7 + 625.0 / 762.0)
				{
					num17 = num22;
					num18 = num7;
					flag = true;
				}
			}
			double num23 = double.MinValue;
			double num24 = double.MinValue;
			if (!(num3 <= 0.0))
			{
				num23 = num17 + num3;
			}
			if (num3 <= 0.0 || !(num4 > 0.0))
			{
				if (!(num5 <= 0.0))
				{
					num24 = num6 - num5;
				}
			}
			else
			{
				num24 = num17 + num3 + num4;
			}
			if (num23 == double.MinValue || num24 == double.MinValue)
			{
				double num25 = double.MaxValue;
				double num26 = double.MinValue;
				bool flag2 = false;
				foreach (Solid item7 in list)
				{
					if (item7 == null)
					{
						continue;
					}
					foreach (Face face3 in item7.Faces)
					{
						if (!(face3 is PlanarFace planarFace3))
						{
							continue;
						}
						double value2 = planarFace3.FaceNormal.DotProduct(upDirection);
						double value3 = planarFace3.FaceNormal.DotProduct(rightDirection);
						if (!(Math.Abs(value2) > 0.15) || !(Math.Abs(value2) < 0.95) || !(Math.Abs(value3) > 0.15) || !(Math.Abs(value3) < 0.95))
						{
							continue;
						}
						foreach (EdgeArray edgeLoop3 in planarFace3.EdgeLoops)
						{
							foreach (Edge item8 in edgeLoop3)
							{
								XYZ[] array = Jlqi6RD39JG(item8);
								for (int i = 0; i < array.Length; i++)
								{
									double num27 = (array[i] - origin).DotProduct(upDirection);
									if (!(num27 >= num25))
									{
										num25 = num27;
									}
									if (!(num27 <= num26))
									{
										num26 = num27;
									}
									flag2 = true;
								}
							}
						}
					}
				}
				if (flag2 && num26 > num25 + 0.09842519685039369)
				{
					if (num23 == double.MinValue)
					{
						num23 = num25;
					}
					if (num24 == double.MinValue)
					{
						num24 = num26;
					}
				}
			}
			double num28 = num6;
			double num29 = num28 - num17;
			if (num23 == double.MinValue || num23 <= num17 + 25.0 / 381.0)
			{
				num23 = num17 + num29 * 0.35;
			}
			if (num24 == double.MinValue || num24 <= num23 + 25.0 / 381.0 || num24 >= num28 - 25.0 / 381.0)
			{
				num24 = num23;
			}
			List<double> list7 = new List<double>();
			List<double> list8 = new List<double>();
			foreach (Solid item9 in list)
			{
				if (item9 == null)
				{
					continue;
				}
				foreach (Face face4 in item9.Faces)
				{
					if (!(face4 is PlanarFace planarFace4))
					{
						continue;
					}
					foreach (EdgeArray edgeLoop4 in planarFace4.EdgeLoops)
					{
						foreach (Edge item10 in edgeLoop4)
						{
							XYZ[] array = Jlqi6RD39JG(item10);
							foreach (XYZ obj3 in array)
							{
								double item = (obj3 - origin).DotProduct(rightDirection);
								if ((obj3 - origin).DotProduct(upDirection) < num17 + 0.049212598425196846)
								{
									list8.Add(item);
								}
								else
								{
									list7.Add(item);
								}
							}
						}
					}
				}
			}
			double num30 = ((!list7.Any()) ? num11 : list7.Min());
			double num31 = ((!list7.Any()) ? num12 : list7.Max());
			double num32 = 0.39370078740157477;
			bool flag3 = num11 != double.MinValue && num11 - num30 > num32;
			bool flag4 = num12 != double.MaxValue && num31 - num12 > num32;
			if (!flag3)
			{
				num30 = num11;
			}
			if (!flag4)
			{
				num31 = num12;
			}
			double num33 = num30;
			double num34 = num31;
			bool flag5 = false;
			bool flag6 = false;
			if (flag && list8.Any())
			{
				double num35 = list8.Min();
				double num36 = list8.Max();
				flag5 = !(num30 - num35 < 50.0 / 381.0) && num30 - num35 <= 625.0 / 762.0;
				flag6 = !(num36 - num31 < 50.0 / 381.0) && num36 - num31 <= 625.0 / 762.0;
				num33 = ((!flag5) ? num30 : num35);
				num34 = ((!flag6) ? num31 : num36);
			}
			MongBangPreviewSection mongBangPreviewSection = new MongBangPreviewSection
			{
				ViewIdInt = viewSection_0.Id.bqynAg4Pog4(),
				ElementIdInt = element_0.Id.bqynAg4Pog4(),
				DisplayTitle = $"{viewSection_0.Name} (TL 1:{viewSection_0.Scale})",
				ViewScale = ((viewSection_0.Scale <= 0) ? 25 : viewSection_0.Scale),
				StemLeftX = num11 * 304.8,
				StemRightX = num12 * 304.8,
				FootingMinX = num30 * 304.8,
				FootingMaxX = num31 * 304.8,
				FootingBotY = num17 * 304.8,
				WingTopY = num23 * 304.8,
				SlopeTopY = num24 * 304.8,
				StemTopY = num28 * 304.8,
				HasBlinding = flag,
				BlindingMinX = num33 * 304.8,
				BlindingMaxX = num34 * 304.8,
				BlindingBotY = num18 * 304.8,
				HasLeftWing = flag3,
				HasRightWing = flag4,
				TopElevationMeters = (origin + num28 * upDirection).Z * 0.3048,
				BotElevationMeters = (origin + num17 * upDirection).Z * 0.3048
			};
			mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
			{
				X = mongBangPreviewSection.StemLeftX,
				Y = mongBangPreviewSection.StemTopY
			});
			mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
			{
				X = mongBangPreviewSection.StemRightX,
				Y = mongBangPreviewSection.StemTopY
			});
			if (!flag4)
			{
				mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
				{
					X = mongBangPreviewSection.StemRightX,
					Y = mongBangPreviewSection.FootingBotY
				});
			}
			else
			{
				if (num24 >= num28 - 0.049212598425196846 || !(Math.Abs(num24 - num23) > 0.049212598425196846))
				{
					mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
					{
						X = mongBangPreviewSection.StemRightX,
						Y = mongBangPreviewSection.WingTopY
					});
				}
				else
				{
					mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
					{
						X = mongBangPreviewSection.StemRightX,
						Y = mongBangPreviewSection.SlopeTopY
					});
				}
				mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
				{
					X = mongBangPreviewSection.FootingMaxX,
					Y = mongBangPreviewSection.WingTopY
				});
				mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
				{
					X = mongBangPreviewSection.FootingMaxX,
					Y = mongBangPreviewSection.FootingBotY
				});
			}
			mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
			{
				X = mongBangPreviewSection.FootingMinX,
				Y = mongBangPreviewSection.FootingBotY
			});
			if (flag3)
			{
				mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
				{
					X = mongBangPreviewSection.FootingMinX,
					Y = mongBangPreviewSection.WingTopY
				});
				if (num24 >= num28 - 0.049212598425196846 || !(Math.Abs(num24 - num23) > 0.049212598425196846))
				{
					mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
					{
						X = mongBangPreviewSection.StemLeftX,
						Y = mongBangPreviewSection.WingTopY
					});
				}
				else
				{
					mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
					{
						X = mongBangPreviewSection.StemLeftX,
						Y = mongBangPreviewSection.SlopeTopY
					});
				}
			}
			List<double> list9 = new List<double>();
			if (flag5)
			{
				list9.Add(num33);
			}
			list9.Add(num30);
			if (flag3)
			{
				list9.Add(num11);
			}
			list9.Add(num12);
			if (flag4)
			{
				list9.Add(num31);
			}
			if (flag6)
			{
				list9.Add(num34);
			}
			mongBangPreviewSection.DimXs = (from x in NPFi6JJbQ16(list9, 0.016404199475065617)
				select x * 304.8).ToList();
			List<double> list10 = new List<double>();
			if (flag)
			{
				list10.Add(num18);
			}
			list10.Add(num17);
			if (!(num23 <= num17 + 25.0 / 381.0) && num23 < num28 - 25.0 / 381.0)
			{
				list10.Add(num23);
			}
			if (!(num24 <= num23 + 25.0 / 381.0) && num24 < num28 - 25.0 / 381.0)
			{
				list10.Add(num24);
			}
			list10.Add(num28);
			mongBangPreviewSection.DimYs = (from y in NPFi6JJbQ16(list10, 0.016404199475065617)
				select y * 304.8).ToList();
			double num37 = Math.Max(0.5, num12 - num11);
			double double_ = Math.Max(0.5, num28 - num17);
			double num38 = num11;
			double num39 = num12;
			double num40 = num17;
			double num41 = num28;
			List<Rebar> list11 = new List<Rebar>();
			List<Rebar> list12 = new List<Rebar>();
			List<Rebar> list13 = new List<Rebar>();
			foreach (Rebar item11 in list5)
			{
				Parameter parameter = item11.LookupParameter("@HT_RebarTag");
				string text = ((parameter == null) ? "" : (parameter.AsString() ?? "").ToLower());
				bool flag7 = false;
				if (text.Contains("bản móng") || text.Contains("ban mong") || text.Contains("dọc móng") || text.Contains("dọc bản") || text.Contains("dọc đáy") || text.Contains("phân bố"))
				{
					flag7 = true;
				}
				else if (text.Contains("đai") || text.Contains("chủ") || text.Contains("gia cường") || text.Contains("dọc hông") || text.Contains("giá") || text.Contains("càng cua"))
				{
					flag7 = false;
				}
				else
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item11).get_BoundingBox((View)viewSection_0);
					if (boundingBoxXYZ != null)
					{
						double num42 = Math.Abs((boundingBoxXYZ.Max - boundingBoxXYZ.Min).DotProduct(rightDirection));
						double num43 = ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - origin).DotProduct(rightDirection);
						double num44 = ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0 - origin).DotProduct(upDirection);
						if (!(num37 > 0.1) || num42 <= 1.3 * num37)
						{
							if (num44 < num40 + 0.19685039370078738 && (!(num43 >= num38 - 25.0 / 762.0) || num43 > num39 + 25.0 / 762.0))
							{
								flag7 = true;
							}
						}
						else
						{
							flag7 = true;
						}
					}
				}
				if (!flag7)
				{
					if (!EOLi6Nf0Obu(item11, viewSection_0))
					{
						list13.Add(item11);
					}
					else
					{
						list12.Add(item11);
					}
				}
				else
				{
					list11.Add(item11);
				}
			}
			HashSet<string> hashSet = new HashSet<string>();
			foreach (Rebar item12 in list12)
			{
				StirrupInfo stirrupInfo2 = Qlli6H5uktp(document_0, viewSection_0, item12, num37, double_);
				if (stirrupInfo2 == null || stirrupInfo2.Width <= 0.0)
				{
					continue;
				}
				if (!stirrupInfo2.IsHorizontalCLink && !stirrupInfo2.IsVerticalCLink)
				{
					num38 = stirrupInfo2.MinU;
					num39 = stirrupInfo2.MaxU;
					num40 = stirrupInfo2.MinV;
					num41 = stirrupInfo2.MaxV;
				}
				Parameter parameter2 = ((Element)item12).get_Parameter(BuiltInParameter.REBAR_NUMBER);
				object obj4;
				if (parameter2 != null)
				{
					obj4 = parameter2.AsString();
					if (obj4 != null)
					{
						goto IL_0a34;
					}
				}
				else
				{
					obj4 = null;
				}
				obj4 = "3";
				goto IL_0a34;
				IL_0a34:
				string text2 = (string)obj4;
				string item2 = $"{text2}_{stirrupInfo2.IsHorizontalCLink}_{stirrupInfo2.IsVerticalCLink}";
				if (hashSet.Add(item2))
				{
					mongBangPreviewSection.Stirrups.Add(new MongBangStirrupPreview
					{
						MinX = stirrupInfo2.MinU * 304.8,
						MaxX = stirrupInfo2.MaxU * 304.8,
						MinY = stirrupInfo2.MinV * 304.8,
						MaxY = stirrupInfo2.MaxV * 304.8,
						RebarNumber = text2,
						Label = USRi6bXxA7v(item12, 8),
						IsCLink = (stirrupInfo2.IsHorizontalCLink || stirrupInfo2.IsVerticalCLink)
					});
				}
			}
			List<cjPEijR2xCaMjlxLlE2v> list14 = new List<cjPEijR2xCaMjlxLlE2v>();
			foreach (Rebar item13 in list13)
			{
				using List<(XYZ, int)>.Enumerator enumerator6 = APVi6juAp9W(item13, viewSection_0).GetEnumerator();
				cjPEijR2xCaMjlxLlE2v cjPEijR2xCaMjlxLlE2v2;
				object obj5;
				for (; enumerator6.MoveNext(); cjPEijR2xCaMjlxLlE2v2.RebarNumber = (string)obj5, list14.Add(cjPEijR2xCaMjlxLlE2v2))
				{
					(XYZ, int) current8 = enumerator6.Current;
					XYZ xYZ = current8.Item1 - origin;
					cjPEijR2xCaMjlxLlE2v2 = new cjPEijR2xCaMjlxLlE2v
					{
						Rebar = item13,
						Pt = current8.Item1,
						U = xYZ.DotProduct(rightDirection),
						V = xYZ.DotProduct(upDirection)
					};
					Parameter parameter3 = ((Element)item13).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
					cjPEijR2xCaMjlxLlE2v2.Diameter = ((parameter3 != null) ? (parameter3.AsDouble() * 304.8) : 18.0);
					cjPEijR2xCaMjlxLlE2v2.Id = item13.Id;
					Parameter parameter4 = ((Element)item13).get_Parameter(BuiltInParameter.REBAR_NUMBER);
					if (parameter4 == null)
					{
						obj5 = null;
					}
					else
					{
						obj5 = parameter4.AsString();
						if (obj5 != null)
						{
							continue;
						}
					}
					obj5 = "1";
				}
			}
			if (list14.Count > 0)
			{
				double num45 = 125.0 / 381.0;
				List<MongBangBarRowPreview> list15 = new List<MongBangBarRowPreview>();
				foreach (cjPEijR2xCaMjlxLlE2v b in list14.OrderByDescending((cjPEijR2xCaMjlxLlE2v x) => x.V))
				{
					Parameter parameter5 = b.Rebar.LookupParameter("@HT_RebarTag");
					string text3 = ((parameter5 == null) ? "" : (parameter5.AsString() ?? "").ToLower());
					bool L0aRfdyySey = text3.Contains("giá") || text3.Contains("dọc hông") || text3.Contains("phình") || (!(b.V <= num40 + num45) && b.V < num41 - num45);
					double SSPRfYrrINV = b.V * 304.8;
					MongBangBarRowPreview mongBangBarRowPreview2 = list15.FirstOrDefault((MongBangBarRowPreview g) => !(Math.Abs(g.Y - SSPRfYrrINV) > 18.0) && g.IsSide == L0aRfdyySey && Math.Abs(g.DiameterMM - b.Diameter) < 1.0);
					if (mongBangBarRowPreview2 == null)
					{
						list15.Add(new MongBangBarRowPreview
						{
							Y = SSPRfYrrINV,
							DiameterMM = Math.Round(b.Diameter),
							RebarNumber = ((!string.IsNullOrEmpty(b.RebarNumber)) ? b.RebarNumber : (L0aRfdyySey ? "4" : "5")),
							IsSide = L0aRfdyySey,
							BarXs = new List<double> { b.U * 304.8 }
						});
					}
					else if (!mongBangBarRowPreview2.BarXs.Any((double x) => Math.Abs(x - b.U * 304.8) < 8.0))
					{
						mongBangBarRowPreview2.BarXs.Add(b.U * 304.8);
					}
				}
				List<MongBangBarRowPreview> list16 = list15.Where((MongBangBarRowPreview g) => !g.IsSide).ToList();
				if (list16.Count > 0)
				{
					double num46 = list16.Max((MongBangBarRowPreview g) => g.Y);
					double num47 = list16.Min((MongBangBarRowPreview g) => g.Y);
					foreach (MongBangBarRowPreview item14 in list16)
					{
						item14.IsTopOuter = Math.Abs(item14.Y - num46) <= 18.0;
						item14.IsBotOuter = Math.Abs(item14.Y - num47) <= 18.0;
					}
				}
				foreach (MongBangBarRowPreview item15 in list15)
				{
					item15.BarXs.Sort();
					item15.Label = $"{item15.BarXs.Count}Ø{(int)Math.Round(item15.DiameterMM)}";
				}
				mongBangPreviewSection.MainGroups = list15;
			}
			double num48 = (num38 + num39) / 2.0;
			double num49 = ((num11 != double.MinValue && !(num11 <= num30 + 25.0 / 381.0)) ? (num11 + 0.08202099737532809) : num48);
			double num50 = ((num12 != double.MaxValue && !(num12 >= num31 - 25.0 / 381.0)) ? (num12 - 0.08202099737532809) : num48);
			List<MongBangBarPointPreview> list17 = new List<MongBangBarPointPreview>();
			foreach (Rebar item16 in list11)
			{
				mY9i6TaDYXL(item16, viewSection_0, out var bool_);
				Parameter parameter6 = ((Element)item16).get_Parameter(BuiltInParameter.REBAR_NUMBER);
				object obj6;
				if (parameter6 == null)
				{
					obj6 = null;
				}
				else
				{
					obj6 = parameter6.AsString();
					if (obj6 != null)
					{
						goto IL_0d69;
					}
				}
				obj6 = (bool_ ? "2" : "1");
				goto IL_0d69;
				IL_0d69:
				string rebarNumber = (string)obj6;
				double num51 = Math.Round((((Element)item16).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble() ?? (25.0 / 762.0)) * 304.8);
				string label = USRi6bXxA7v(item16, (int)num51);
				if (bool_)
				{
					int numberOfBarPositions = item16.NumberOfBarPositions;
					for (int num52 = 0; num52 < numberOfBarPositions; num52++)
					{
						try
						{
							if (!Fpti6Cy08ul(item16, viewSection_0, num52))
							{
								continue;
							}
							IList<Curve> list18 = NSqi6iDwceY(item16, bool_0: false, bool_1: false, bool_2: false, MultiplanarOption.IncludeAllMultiplanarCurves, num52);
							if (list18 == null)
							{
								continue;
							}
							foreach (Curve item17 in list18)
							{
								XYZ endPoint = item17.GetEndPoint(0);
								XYZ endPoint2 = item17.GetEndPoint(1);
								if (!(endPoint.DistanceTo(endPoint2) < 0.0001) && !(Math.Abs((endPoint2 - endPoint).Normalize().DotProduct(viewDirection)) <= 0.75))
								{
									double num53 = (endPoint - origin).DotProduct(viewDirection);
									double num54 = (endPoint2 - origin).DotProduct(viewDirection);
									XYZ xYZ2 = ((!(Math.Abs(num54 - num53) <= 1E-05) && ((!(num53 < 0.0) && num54 <= 0.0) || (num53 <= 0.0 && !(num54 < 0.0)))) ? (endPoint + (0.0 - num53) / (num54 - num53) * (endPoint2 - endPoint)) : ((endPoint + endPoint2) * 0.5));
									double num55 = (xYZ2 - origin).DotProduct(rightDirection);
									double num56 = (xYZ2 - origin).DotProduct(upDirection);
									list17.Add(new MongBangBarPointPreview
									{
										X = num55 * 304.8,
										Y = num56 * 304.8,
										DiameterMM = num51,
										PosIndex = num52,
										RebarNumber = rebarNumber,
										Label = label,
										IsLeftWing = (num55 <= num49),
										IsRightWing = (num55 >= num50)
									});
									break;
								}
							}
						}
						catch
						{
						}
					}
				}
				else
				{
					if (mongBangPreviewSection.SlabHorizontalBar != null)
					{
						continue;
					}
					int int_ = p0qi6eSlZtj(item16, viewSection_0);
					IList<Curve> list19 = NSqi6iDwceY(item16, bool_0: false, bool_1: false, bool_2: false, MultiplanarOption.IncludeAllMultiplanarCurves, int_);
					if (list19 == null || list19.Count <= 0)
					{
						continue;
					}
					Curve curve = list19[0];
					double num57 = 0.0;
					double num58 = double.MinValue;
					foreach (Curve item18 in list19)
					{
						XYZ endPoint3 = item18.GetEndPoint(0);
						XYZ endPoint4 = item18.GetEndPoint(1);
						double num59 = (endPoint3 - origin).DotProduct(upDirection) * 304.8;
						double num60 = (endPoint4 - origin).DotProduct(upDirection) * 304.8;
						if (!(num59 <= num58))
						{
							num58 = num59;
						}
						if (!(num60 <= num58))
						{
							num58 = num60;
						}
						double num61 = Math.Abs((endPoint4 - endPoint3).DotProduct(rightDirection));
						double num62 = Math.Abs((endPoint4 - endPoint3).DotProduct(upDirection));
						if (num61 > num62 && item18.Length > num57)
						{
							num57 = item18.Length;
							curve = item18;
						}
					}
					double val = (curve.GetEndPoint(0) - origin).DotProduct(rightDirection) * 304.8;
					double val2 = (curve.GetEndPoint(1) - origin).DotProduct(rightDirection) * 304.8;
					double num63 = (curve.GetEndPoint(0) - origin).DotProduct(upDirection) * 304.8;
					double num64 = ((!(num58 <= num63 + 15.0)) ? num58 : (num63 + 120.0));
					mongBangPreviewSection.SlabHorizontalBar = new MongBangHookedBarPreview
					{
						MinX = Math.Min(val, val2),
						MaxX = Math.Max(val, val2),
						Y = num63,
						LeftHookTopY = num64,
						RightHookTopY = num64,
						RebarNumber = rebarNumber,
						Label = label
					};
				}
			}
			List<MongBangBarPointPreview> list20 = new List<MongBangBarPointPreview>();
			foreach (MongBangBarPointPreview d in from x in list17
				orderby x.X, x.Y
				select x)
			{
				int num65 = list20.FindIndex((MongBangBarPointPreview x) => Math.Abs(x.X - d.X) < 8.0);
				if (num65 >= 0)
				{
					if (d.Y < list20[num65].Y)
					{
						list20[num65] = d;
					}
				}
				else
				{
					list20.Add(d);
				}
			}
			List<MongBangBarPointPreview> list21 = (from mongBangBarPointPreview2 in list20
				where mongBangBarPointPreview2.IsLeftWing
				orderby mongBangBarPointPreview2.X
				select mongBangBarPointPreview2).ToList();
			for (int num66 = 0; num66 < list21.Count; num66++)
			{
				list21[num66].WingOrder = num66 + 1;
				list21[num66].OffsetFromOuterMM = Math.Round(list21[num66].X - list21[0].X);
			}
			List<MongBangBarPointPreview> list22 = (from mongBangBarPointPreview2 in list20
				where mongBangBarPointPreview2.IsRightWing
				orderby mongBangBarPointPreview2.X descending
				select mongBangBarPointPreview2).ToList();
			for (int num67 = 0; num67 < list22.Count; num67++)
			{
				list22[num67].WingOrder = num67 + 1;
				list22[num67].OffsetFromOuterMM = Math.Round(list22[0].X - list22[num67].X);
			}
			mongBangPreviewSection.SlabDots = list20;
			return mongBangPreviewSection;
		}
		catch (Exception ex)
		{
			Log("[ExtractSectionPreviewData] Error: " + ex.Message);
			return null;
		}
	}

	public static MongBangPreviewSection CkNi6Bk7eo5(bool bool_0 = false)
	{
		double num = -150.0;
		double num2 = 150.0;
		double num3 = ((!bool_0) ? (-600) : (-150));
		double num4 = 600.0;
		double num5 = -600.0;
		double num6 = -350.0;
		double num7 = -100.0;
		double num8 = 0.0;
		double num9 = -700.0;
		double num10 = num3 - 100.0;
		double num11 = 700.0;
		MongBangPreviewSection mongBangPreviewSection = new MongBangPreviewSection
		{
			ViewIdInt = 0,
			ElementIdInt = 0,
			DisplayTitle = (bool_0 ? "Mẫu Móng Băng Lệch Tâm (750x600)" : "Mẫu Móng Băng Đúng Tâm (1200x600)"),
			ViewScale = 25,
			StemLeftX = num,
			StemRightX = num2,
			FootingMinX = num3,
			FootingMaxX = num4,
			FootingBotY = num5,
			WingTopY = num6,
			SlopeTopY = num7,
			StemTopY = num8,
			HasBlinding = true,
			BlindingMinX = num10,
			BlindingMaxX = num11,
			BlindingBotY = num9,
			HasLeftWing = !bool_0,
			HasRightWing = true,
			TopElevationMeters = -0.8,
			BotElevationMeters = -1.4
		};
		mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
		{
			X = num,
			Y = num8
		});
		mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
		{
			X = num2,
			Y = num8
		});
		mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
		{
			X = num2,
			Y = num7
		});
		mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
		{
			X = num4,
			Y = num6
		});
		mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
		{
			X = num4,
			Y = num5
		});
		mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
		{
			X = num3,
			Y = num5
		});
		if (!bool_0)
		{
			mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
			{
				X = num3,
				Y = num6
			});
			mongBangPreviewSection.ProfilePolygon.Add(new MongBangPreviewPoint
			{
				X = num,
				Y = num7
			});
		}
		mongBangPreviewSection.DimXs = (bool_0 ? new List<double> { num10, num3, num2, num4, num11 } : new List<double> { num10, num3, num, num2, num4, num11 });
		mongBangPreviewSection.DimYs = new List<double> { num9, num5, num6, num7, num8 };
		mongBangPreviewSection.Stirrups.Add(new MongBangStirrupPreview
		{
			MinX = -115.0,
			MaxX = 115.0,
			MinY = -565.0,
			MaxY = -35.0,
			RebarNumber = "3",
			Label = "Ø8a150"
		});
		mongBangPreviewSection.MainGroups.Add(new MongBangBarRowPreview
		{
			Y = -48.0,
			DiameterMM = 20.0,
			RebarNumber = "2",
			Label = "3Ø20",
			IsTopOuter = true,
			BarXs = new List<double> { -102.0, 0.0, 102.0 }
		});
		mongBangPreviewSection.MainGroups.Add(new MongBangBarRowPreview
		{
			Y = -552.0,
			DiameterMM = 20.0,
			RebarNumber = "1",
			Label = "3Ø20",
			IsBotOuter = true,
			BarXs = new List<double> { -102.0, 0.0, 102.0 }
		});
		mongBangPreviewSection.SlabHorizontalBar = new MongBangHookedBarPreview
		{
			MinX = num3 + 35.0,
			MaxX = num4 - 35.0,
			Y = -565.0,
			LeftHookTopY = -445.0,
			RightHookTopY = -445.0,
			RebarNumber = "4",
			Label = "Ø12a150"
		};
		if (!bool_0)
		{
			double[] array = new double[3] { -545.0, -395.0, -245.0 };
			for (int i = 0; i < array.Length; i++)
			{
				mongBangPreviewSection.SlabDots.Add(new MongBangBarPointPreview
				{
					X = array[i],
					Y = -553.0,
					DiameterMM = 10.0,
					PosIndex = i,
					RebarNumber = "5",
					Label = "Ø10a150",
					IsLeftWing = true,
					WingOrder = i + 1,
					OffsetFromOuterMM = Math.Round(array[i] - array[0])
				});
			}
		}
		double[] array2 = new double[3] { 545.0, 395.0, 245.0 };
		for (int j = 0; j < array2.Length; j++)
		{
			mongBangPreviewSection.SlabDots.Add(new MongBangBarPointPreview
			{
				X = array2[j],
				Y = -553.0,
				DiameterMM = 10.0,
				PosIndex = j,
				RebarNumber = "5",
				Label = "Ø10a150",
				IsRightWing = true,
				WingOrder = j + 1,
				OffsetFromOuterMM = Math.Round(array2[0] - array2[j])
			});
		}
		return mongBangPreviewSection;
	}

	internal static bool Pvb73ZQs9Uf8yoxfaGmt()
	{
		return emQxnmQsMA5PFHMd93cK == null;
	}
}

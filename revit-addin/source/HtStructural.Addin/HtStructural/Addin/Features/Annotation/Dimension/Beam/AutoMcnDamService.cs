using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam;

using Dimension = Autodesk.Revit.DB.Dimension;
using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class AutoMcnDamService
{
	public class IvefvEPx7INBHcaGr5tL
	{
		[CompilerGenerated]
		private Rebar uooPxONjxSO;

		[CompilerGenerated]
		private Reference MSnPxqXiRvR;

		[CompilerGenerated]
		private XYZ vDpPxgar3MC;

		[CompilerGenerated]
		private double STnPxaIwAFg;

		[CompilerGenerated]
		private double uhHPxKsZLcs;

		[CompilerGenerated]
		private double AkOPxE1qm1F;

		[CompilerGenerated]
		private ElementId GU1Px4kR3MM;

		[CompilerGenerated]
		private string Gw8PxoBAb6G;

		private static object iZIZCm0CavV2u379B98i;

		public Rebar Rebar
		{
			[CompilerGenerated]
			get
			{
				return uooPxONjxSO;
			}
			[CompilerGenerated]
			set
			{
				uooPxONjxSO = value;
			}
		}

		public Reference Ref
		{
			[CompilerGenerated]
			get
			{
				return MSnPxqXiRvR;
			}
			[CompilerGenerated]
			set
			{
				MSnPxqXiRvR = value;
			}
		}

		public XYZ Pt
		{
			[CompilerGenerated]
			get
			{
				return vDpPxgar3MC;
			}
			[CompilerGenerated]
			set
			{
				vDpPxgar3MC = value;
			}
		}

		public double U
		{
			[CompilerGenerated]
			get
			{
				return STnPxaIwAFg;
			}
			[CompilerGenerated]
			set
			{
				STnPxaIwAFg = value;
			}
		}

		public double V
		{
			[CompilerGenerated]
			get
			{
				return uhHPxKsZLcs;
			}
			[CompilerGenerated]
			set
			{
				uhHPxKsZLcs = value;
			}
		}

		public double Diameter
		{
			[CompilerGenerated]
			get
			{
				return AkOPxE1qm1F;
			}
			[CompilerGenerated]
			set
			{
				AkOPxE1qm1F = value;
			}
		}

		public ElementId Id
		{
			[CompilerGenerated]
			get
			{
				return GU1Px4kR3MM;
			}
			[CompilerGenerated]
			set
			{
				GU1Px4kR3MM = value;
			}
		}

		public string RebarNumber
		{
			[CompilerGenerated]
			get
			{
				return Gw8PxoBAb6G;
			}
			[CompilerGenerated]
			set
			{
				Gw8PxoBAb6G = value;
			}
		}

		internal static bool Ou6IRQ0CKk6hc728jMB5()
		{
			return iZIZCm0CavV2u379B98i == null;
		}
	}

	public class VVwJbePxkSmdvpQGUMfE
	{
		[CompilerGenerated]
		private double Ym5PxANibM4;

		[CompilerGenerated]
		private double RAZPxFFAjCj;

		[CompilerGenerated]
		private string TSZPxYg3opL;

		[CompilerGenerated]
		private ElementId DMTPxdH8t2v;

		[CompilerGenerated]
		private List<IvefvEPx7INBHcaGr5tL> sjtPxpOl3Ew;

		internal static object uD14JS0C4Rylv67rg0gw;

		public double V
		{
			[CompilerGenerated]
			get
			{
				return Ym5PxANibM4;
			}
			[CompilerGenerated]
			set
			{
				Ym5PxANibM4 = value;
			}
		}

		public double Diameter
		{
			[CompilerGenerated]
			get
			{
				return RAZPxFFAjCj;
			}
			[CompilerGenerated]
			set
			{
				RAZPxFFAjCj = value;
			}
		}

		public string RebarNumber
		{
			[CompilerGenerated]
			get
			{
				return TSZPxYg3opL;
			}
			[CompilerGenerated]
			set
			{
				TSZPxYg3opL = value;
			}
		}

		public ElementId RebarId
		{
			[CompilerGenerated]
			get
			{
				return DMTPxdH8t2v;
			}
			[CompilerGenerated]
			set
			{
				DMTPxdH8t2v = value;
			}
		}

		public List<IvefvEPx7INBHcaGr5tL> Bars
		{
			[CompilerGenerated]
			get
			{
				return sjtPxpOl3Ew;
			}
			[CompilerGenerated]
			set
			{
				sjtPxpOl3Ew = value;
			}
		}

		internal static bool Iodrbw0CoEh9aLfiLep4()
		{
			return uD14JS0C4Rylv67rg0gw == null;
		}
	}

	private class H0RRT4PxtqwcZAI4RDXn
	{
		[CompilerGenerated]
		private string MSPPxz6HRfE;

		[CompilerGenerated]
		private ElementId RGLPmV2nUJG;

		[CompilerGenerated]
		private string SlAPmnKcTMZ;

		[CompilerGenerated]
		private double RJaPmsV47JE;

		[CompilerGenerated]
		private double oPJPmHbKN4F;

		[CompilerGenerated]
		private double xXDPmU3jiWM;

		[CompilerGenerated]
		private double mUgPmLDHZBV;

		[CompilerGenerated]
		private double SWTPmCacVjD;

		[CompilerGenerated]
		private double wnOPmi1fOBw;

		[CompilerGenerated]
		private double cCSPmeDvi3C;

		[CompilerGenerated]
		private double CR1PmlpnGfN;

		[CompilerGenerated]
		private double oaTPmMmQ4D3;

		[CompilerGenerated]
		private double buAPm91ZaJd;

		[CompilerGenerated]
		private Rebar GKbPmxy6ExS;

		[CompilerGenerated]
		private ElementId T3sPmmyFRjd;

		[CompilerGenerated]
		private bool haWPmjKoAfp;

		[CompilerGenerated]
		private bool STbPmNRBmY5;

		[CompilerGenerated]
		private List<IvefvEPx7INBHcaGr5tL> iegPmcboUDT;

		[CompilerGenerated]
		private VVwJbePxkSmdvpQGUMfE SLQPmTvOoUT;

		[CompilerGenerated]
		private bool No8Pm3fGdQQ;

		[CompilerGenerated]
		private bool Gg1PmZ6WpMp;

		[CompilerGenerated]
		private bool xwsPmPoKDv2;

		[CompilerGenerated]
		private string jhcPmRWO8EO;

		[CompilerGenerated]
		private string mA3PmJTZEQD = "";

		[CompilerGenerated]
		private string k0VPmD0vdLK = "";

		[CompilerGenerated]
		private string SR6Pmb3moRb = "";

		[CompilerGenerated]
		private string dsSPmvTLu68 = "";

		[CompilerGenerated]
		private double tiQPmB25mu1 = -999999.0;

		[CompilerGenerated]
		private double vBaPmGskdaf = -999999.0;

		[CompilerGenerated]
		private double WpMPmhfw2xk = -999999.0;

		[CompilerGenerated]
		private double LGSPmwIYY8P = -999999.0;

		[CompilerGenerated]
		private double sMWPmQZly7e = -999999.0;

		[CompilerGenerated]
		private double ar5Pm6fQ9Zs;

		internal static object gtMPP10CAaPda6s62omR;

		public string Type
		{
			[CompilerGenerated]
			get
			{
				return MSPPxz6HRfE;
			}
			[CompilerGenerated]
			set
			{
				MSPPxz6HRfE = value;
			}
		}

		public ElementId Id
		{
			[CompilerGenerated]
			get
			{
				return RGLPmV2nUJG;
			}
			[CompilerGenerated]
			set
			{
				RGLPmV2nUJG = value;
			}
		}

		public string Label
		{
			[CompilerGenerated]
			get
			{
				return SlAPmnKcTMZ;
			}
			[CompilerGenerated]
			set
			{
				SlAPmnKcTMZ = value;
			}
		}

		public double V
		{
			[CompilerGenerated]
			get
			{
				return RJaPmsV47JE;
			}
			[CompilerGenerated]
			set
			{
				RJaPmsV47JE = value;
			}
		}

		public double TargetV
		{
			[CompilerGenerated]
			get
			{
				return oPJPmHbKN4F;
			}
			[CompilerGenerated]
			set
			{
				oPJPmHbKN4F = value;
			}
		}

		public double IdealV
		{
			[CompilerGenerated]
			get
			{
				return xXDPmU3jiWM;
			}
			[CompilerGenerated]
			set
			{
				xXDPmU3jiWM = value;
			}
		}

		public double AnchorV
		{
			[CompilerGenerated]
			get
			{
				return mUgPmLDHZBV;
			}
			[CompilerGenerated]
			set
			{
				mUgPmLDHZBV = value;
			}
		}

		public double AnchorU
		{
			[CompilerGenerated]
			get
			{
				return SWTPmCacVjD;
			}
			[CompilerGenerated]
			set
			{
				SWTPmCacVjD = value;
			}
		}

		public double CenterU
		{
			[CompilerGenerated]
			get
			{
				return wnOPmi1fOBw;
			}
			[CompilerGenerated]
			set
			{
				wnOPmi1fOBw = value;
			}
		}

		public double StirrupWidth
		{
			[CompilerGenerated]
			get
			{
				return cCSPmeDvi3C;
			}
			[CompilerGenerated]
			set
			{
				cCSPmeDvi3C = value;
			}
		}

		public double StirrupHeight
		{
			[CompilerGenerated]
			get
			{
				return CR1PmlpnGfN;
			}
			[CompilerGenerated]
			set
			{
				CR1PmlpnGfN = value;
			}
		}

		public double StirrupMinV
		{
			[CompilerGenerated]
			get
			{
				return oaTPmMmQ4D3;
			}
			[CompilerGenerated]
			set
			{
				oaTPmMmQ4D3 = value;
			}
		}

		public double StirrupMaxV
		{
			[CompilerGenerated]
			get
			{
				return buAPm91ZaJd;
			}
			[CompilerGenerated]
			set
			{
				buAPm91ZaJd = value;
			}
		}

		public Rebar Rebar
		{
			[CompilerGenerated]
			get
			{
				return GKbPmxy6ExS;
			}
			[CompilerGenerated]
			set
			{
				GKbPmxy6ExS = value;
			}
		}

		public ElementId TagTypeId
		{
			[CompilerGenerated]
			get
			{
				return T3sPmmyFRjd;
			}
			[CompilerGenerated]
			set
			{
				T3sPmmyFRjd = value;
			}
		}

		public bool IsHorizontalCLink
		{
			[CompilerGenerated]
			get
			{
				return haWPmjKoAfp;
			}
			[CompilerGenerated]
			set
			{
				haWPmjKoAfp = value;
			}
		}

		public bool IsVerticalCLink
		{
			[CompilerGenerated]
			get
			{
				return STbPmNRBmY5;
			}
			[CompilerGenerated]
			set
			{
				STbPmNRBmY5 = value;
			}
		}

		public List<IvefvEPx7INBHcaGr5tL> Bars
		{
			[CompilerGenerated]
			get
			{
				return iegPmcboUDT;
			}
			[CompilerGenerated]
			set
			{
				iegPmcboUDT = value;
			}
		}

		public VVwJbePxkSmdvpQGUMfE Group
		{
			[CompilerGenerated]
			get
			{
				return SLQPmTvOoUT;
			}
			[CompilerGenerated]
			set
			{
				SLQPmTvOoUT = value;
			}
		}

		public bool IsOuterLayer
		{
			[CompilerGenerated]
			get
			{
				return No8Pm3fGdQQ;
			}
			[CompilerGenerated]
			set
			{
				No8Pm3fGdQQ = value;
			}
		}

		public bool IsTopLayer
		{
			[CompilerGenerated]
			get
			{
				return Gg1PmZ6WpMp;
			}
			[CompilerGenerated]
			set
			{
				Gg1PmZ6WpMp = value;
			}
		}

		public bool IsBottomLayer
		{
			[CompilerGenerated]
			get
			{
				return xwsPmPoKDv2;
			}
			[CompilerGenerated]
			set
			{
				xwsPmPoKDv2 = value;
			}
		}

		public string ItemSide
		{
			[CompilerGenerated]
			get
			{
				return jhcPmRWO8EO;
			}
			[CompilerGenerated]
			set
			{
				jhcPmRWO8EO = value;
			}
		}

		public string LeftVerticalRef
		{
			[CompilerGenerated]
			get
			{
				return mA3PmJTZEQD;
			}
			[CompilerGenerated]
			set
			{
				mA3PmJTZEQD = value;
			}
		}

		public string RightVerticalRef
		{
			[CompilerGenerated]
			get
			{
				return k0VPmD0vdLK;
			}
			[CompilerGenerated]
			set
			{
				k0VPmD0vdLK = value;
			}
		}

		public string MainVerticalRef
		{
			[CompilerGenerated]
			get
			{
				return SR6Pmb3moRb;
			}
			[CompilerGenerated]
			set
			{
				SR6Pmb3moRb = value;
			}
		}

		public string MainHorizontalRef
		{
			[CompilerGenerated]
			get
			{
				return dsSPmvTLu68;
			}
			[CompilerGenerated]
			set
			{
				dsSPmvTLu68 = value;
			}
		}

		public double LeftVerticalU
		{
			[CompilerGenerated]
			get
			{
				return tiQPmB25mu1;
			}
			[CompilerGenerated]
			set
			{
				tiQPmB25mu1 = value;
			}
		}

		public double RightVerticalU
		{
			[CompilerGenerated]
			get
			{
				return vBaPmGskdaf;
			}
			[CompilerGenerated]
			set
			{
				vBaPmGskdaf = value;
			}
		}

		public double MainVerticalU
		{
			[CompilerGenerated]
			get
			{
				return WpMPmhfw2xk;
			}
			[CompilerGenerated]
			set
			{
				WpMPmhfw2xk = value;
			}
		}

		public double MainHorizontalV
		{
			[CompilerGenerated]
			get
			{
				return LGSPmwIYY8P;
			}
			[CompilerGenerated]
			set
			{
				LGSPmwIYY8P = value;
			}
		}

		public double MainHorizontalU
		{
			[CompilerGenerated]
			get
			{
				return sMWPmQZly7e;
			}
			[CompilerGenerated]
			set
			{
				sMWPmQZly7e = value;
			}
		}

		public double StirrupW
		{
			[CompilerGenerated]
			get
			{
				return ar5Pm6fQ9Zs;
			}
			[CompilerGenerated]
			set
			{
				ar5Pm6fQ9Zs = value;
			}
		}

		internal static bool yXmVcB0CFl7g3NlEmof2()
		{
			return gtMPP10CAaPda6s62omR == null;
		}
	}

	private class ixVbnxPmrFnVEFBgcuWG
	{
		[CompilerGenerated]
		private double PhvPmXlXTqE;

		[CompilerGenerated]
		private double VJlPm0cit4X;

		internal static object y9TaFg0CdoDiIsJVxMhE;

		public double TopV
		{
			[CompilerGenerated]
			get
			{
				return PhvPmXlXTqE;
			}
			[CompilerGenerated]
			set
			{
				PhvPmXlXTqE = value;
			}
		}

		public double BottomV
		{
			[CompilerGenerated]
			get
			{
				return VJlPm0cit4X;
			}
			[CompilerGenerated]
			set
			{
				VJlPm0cit4X = value;
			}
		}

		public double Thickness => TopV - BottomV;

		internal static bool vtPiHM0CppAKBwBA8UCI()
		{
			return y9TaFg0CdoDiIsJVxMhE == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public AutoMcnDamService SO5PmtvhLBc;

		public XYZ CM1Pmz2t9Te;

		public XYZ ylMPjVy7aEb;

		public double hClPjnyOCKd;

		public double q0XPjsS7rWv;

		public double XeLPjHrugHR;

		public double UXtPjU6Rqvo;

		public View GDjPjLR9JFK;

		public Element TVxPjCiPkYP;

		public string zuOPjicbpx7;

		public XYZ vI7Pjejnefe;

		public XYZ OUHPjlYo92o;

		private static _003C_003Ec__DisplayClass5_0 dG2doH0iTVDF2JE3S9HZ;

		internal bool yi7PmorN7hp(PlanarFace f)
		{
			return SO5PmtvhLBc.gwHUEewueml(f, CM1Pmz2t9Te, ylMPjVy7aEb);
		}

		internal bool Bg8PmkDEJNT(Rebar r)
		{
			bool flag = SO5PmtvhLBc.HSoUEmIclZs(r, GDjPjLR9JFK);
			bool flag2 = r.GetHostId() == TVxPjCiPkYP.Id;
			try
			{
				File.AppendAllText(zuOPjicbpx7, $"Rebar ID={r.Id.bqynAg4Pog4()}: isStirrup={flag}, hasSameHost={flag2}\n");
			}
			catch
			{
			}
			if (!flag2)
			{
				if (!flag)
				{
					List<XYZ> list = SO5PmtvhLBc.Ba5UExwJ41q(r, GDjPjLR9JFK);
					bool flag3 = false;
					foreach (XYZ item in list)
					{
						XYZ xYZ = item - CM1Pmz2t9Te;
						double num = xYZ.DotProduct(vI7Pjejnefe);
						double num2 = xYZ.DotProduct(OUHPjlYo92o);
						if (num >= hClPjnyOCKd - 25.0 / 762.0 && num <= q0XPjsS7rWv + 25.0 / 762.0 && num2 >= XeLPjHrugHR - 25.0 / 762.0 && !(num2 > UXtPjU6Rqvo + 25.0 / 762.0))
						{
							flag3 = true;
							break;
						}
					}
					try
					{
						File.AppendAllText(zuOPjicbpx7, $"   -> Thep chu: intersects count={list.Count}, inSec={flag3}\n");
					}
					catch
					{
					}
					return flag3;
				}
				BoundingBoxXYZ boundingBoxXYZ = ((Element)r).get_BoundingBox(GDjPjLR9JFK);
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ2 = boundingBoxXYZ.Transform.OfPoint(boundingBoxXYZ.Min);
					XYZ xYZ3 = boundingBoxXYZ.Transform.OfPoint(boundingBoxXYZ.Max);
					XYZ xYZ4 = xYZ2 - CM1Pmz2t9Te;
					XYZ xYZ5 = xYZ3 - CM1Pmz2t9Te;
					double num3 = Math.Min(xYZ4.DotProduct(vI7Pjejnefe), xYZ5.DotProduct(vI7Pjejnefe));
					double num4 = Math.Max(xYZ4.DotProduct(vI7Pjejnefe), xYZ5.DotProduct(vI7Pjejnefe));
					double num5 = Math.Min(xYZ4.DotProduct(OUHPjlYo92o), xYZ5.DotProduct(OUHPjlYo92o));
					double num6 = Math.Max(xYZ4.DotProduct(OUHPjlYo92o), xYZ5.DotProduct(OUHPjlYo92o));
					double num7 = 125.0 / 381.0;
					bool flag4 = !(num4 < hClPjnyOCKd - num7) && num3 <= q0XPjsS7rWv + num7;
					bool flag5 = !(num6 < XeLPjHrugHR - num7) && num5 <= UXtPjU6Rqvo + num7;
					try
					{
						File.AppendAllText(zuOPjicbpx7, $"   -> BBox khac host (mm): minU={num3 * 304.8:0.0}, maxU={num4 * 304.8:0.0}, minV={num5 * 304.8:0.0}, maxV={num6 * 304.8:0.0}. inU={flag4}, inV={flag5}\n");
					}
					catch
					{
					}
					if (flag4 & flag5)
					{
						return true;
					}
				}
				return false;
			}
			if (flag)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ2 = ((Element)r).get_BoundingBox(GDjPjLR9JFK);
					if (boundingBoxXYZ2 != null)
					{
						XYZ xYZ6 = boundingBoxXYZ2.Transform.OfPoint(boundingBoxXYZ2.Min);
						XYZ xYZ7 = boundingBoxXYZ2.Transform.OfPoint(boundingBoxXYZ2.Max);
						XYZ xYZ8 = xYZ6 - CM1Pmz2t9Te;
						XYZ xYZ9 = xYZ7 - CM1Pmz2t9Te;
						double num8 = Math.Min(xYZ8.DotProduct(vI7Pjejnefe), xYZ9.DotProduct(vI7Pjejnefe));
						double num9 = Math.Max(xYZ8.DotProduct(vI7Pjejnefe), xYZ9.DotProduct(vI7Pjejnefe));
						double num10 = Math.Min(xYZ8.DotProduct(OUHPjlYo92o), xYZ9.DotProduct(OUHPjlYo92o));
						double num11 = Math.Max(xYZ8.DotProduct(OUHPjlYo92o), xYZ9.DotProduct(OUHPjlYo92o));
						File.AppendAllText(zuOPjicbpx7, $"   -> BBox trung host (mm): minU={num8 * 304.8:0.0}, maxU={num9 * 304.8:0.0}, minV={num10 * 304.8:0.0}, maxV={num11 * 304.8:0.0}\n");
					}
				}
				catch
				{
				}
			}
			return true;
		}

		internal bool qpqPmA24qKx(Rebar r)
		{
			return SO5PmtvhLBc.HSoUEmIclZs(r, GDjPjLR9JFK);
		}

		internal bool ePWPmFVjfI8(Rebar r)
		{
			return !SO5PmtvhLBc.HSoUEmIclZs(r, GDjPjLR9JFK);
		}

		internal double HdSPmYHn9wj(Rebar s)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)s).get_BoundingBox(GDjPjLR9JFK);
			if (boundingBoxXYZ != null)
			{
				XYZ xYZ = boundingBoxXYZ.Transform.OfPoint(boundingBoxXYZ.Min);
				XYZ xYZ2 = boundingBoxXYZ.Transform.OfPoint(boundingBoxXYZ.Max);
				XYZ xYZ3 = xYZ - CM1Pmz2t9Te;
				XYZ xYZ4 = xYZ2 - CM1Pmz2t9Te;
				double num = Math.Abs(xYZ4.DotProduct(vI7Pjejnefe) - xYZ3.DotProduct(vI7Pjejnefe));
				double num2 = Math.Abs(xYZ4.DotProduct(OUHPjlYo92o) - xYZ3.DotProduct(OUHPjlYo92o));
				return num + num2;
			}
			return 9999.0;
		}

		internal void agNPmdWuX64(List<H0RRT4PxtqwcZAI4RDXn> items)
		{
			items.Sort((H0RRT4PxtqwcZAI4RDXn a, H0RRT4PxtqwcZAI4RDXn b) =>
			{
				if (a.IsTopLayer && b.IsTopLayer)
				{
					bool flag = a.Type == "main" && ba1UEGepqta(a.Group, hClPjnyOCKd, q0XPjsS7rWv);
					bool value = b.Type == "main" && ba1UEGepqta(b.Group, hClPjnyOCKd, q0XPjsS7rWv);
					int num = flag.CompareTo(value);
					if (num != 0)
					{
						return num;
					}
				}
				if (a.IsBottomLayer && b.IsBottomLayer)
				{
					bool flag2 = a.Type == "main" && ba1UEGepqta(a.Group, hClPjnyOCKd, q0XPjsS7rWv);
					bool value2 = b.Type == "main" && ba1UEGepqta(b.Group, hClPjnyOCKd, q0XPjsS7rWv);
					int num2 = flag2.CompareTo(value2);
					if (num2 != 0)
					{
						return num2;
					}
				}
				return b.V.CompareTo(a.V);
			});
		}

		internal int w3aPmpmUM6Z(H0RRT4PxtqwcZAI4RDXn a, H0RRT4PxtqwcZAI4RDXn b)
		{
			if (a.IsTopLayer && b.IsTopLayer)
			{
				bool flag = a.Type == "main" && ba1UEGepqta(a.Group, hClPjnyOCKd, q0XPjsS7rWv);
				bool value = b.Type == "main" && ba1UEGepqta(b.Group, hClPjnyOCKd, q0XPjsS7rWv);
				int num = flag.CompareTo(value);
				if (num != 0)
				{
					return num;
				}
			}
			if (a.IsBottomLayer && b.IsBottomLayer)
			{
				bool flag2 = a.Type == "main" && ba1UEGepqta(a.Group, hClPjnyOCKd, q0XPjsS7rWv);
				bool value2 = b.Type == "main" && ba1UEGepqta(b.Group, hClPjnyOCKd, q0XPjsS7rWv);
				int num2 = flag2.CompareTo(value2);
				if (num2 != 0)
				{
					return num2;
				}
			}
			return b.V.CompareTo(a.V);
		}

		internal static bool zqeAxY0i3sZWHqUriEIr()
		{
			return dG2doH0iTVDF2JE3S9HZ == null;
		}
	}

	private static object LjAsBxwQxPLDlsgw6fZn;

	public void gy7UEnlPjl0(UIDocument uidocument_0, AutoMcnDamViewModel autoMcnDamViewModel_0)
	{
		Document document = uidocument_0.Document;
		ICollection<ElementId> elementIds = uidocument_0.Selection.GetElementIds();
		List<View> list = new List<View>();
		Dictionary<ElementId, Viewport> dictionary = new Dictionary<ElementId, Viewport>();
		Element element_ = null;
		foreach (ElementId item in elementIds)
		{
			Element element = document.GetElement(item);
			if (element is Viewport viewport)
			{
				if (document.GetElement(viewport.ViewId) is View view && (view.ViewType == ViewType.Section || view.ViewType == ViewType.Detail))
				{
					list.Add(view);
					dictionary[view.Id] = viewport;
				}
			}
			else if (!(element is View view2))
			{
				if (!(element is FamilyInstance familyInstance) || (familyInstance.Category.Id.bqynAg4Pog4() != -2001320 && familyInstance.Category.Id.bqynAg4Pog4() != -2001330))
				{
					if (element is Rebar rebar)
					{
						ElementId hostId = rebar.GetHostId();
						element_ = document.GetElement(hostId);
					}
				}
				else
				{
					element_ = familyInstance;
				}
			}
			else if (view2.ViewType == ViewType.Section || view2.ViewType == ViewType.Detail)
			{
				list.Add(view2);
			}
		}
		if (list.Count == 0)
		{
			View activeView = document.ActiveView;
			if (activeView.ViewType == ViewType.Section || activeView.ViewType == ViewType.Detail)
			{
				list.Add(activeView);
			}
		}
		if (list.Count != 0)
		{
			List<Element> collection = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_Floors).WhereElementIsNotElementType().ToList();
			List<Element> collection2 = new FilteredElementCollector(document).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToList();
			List<Element> list2 = new List<Element>();
			list2.AddRange(collection);
			list2.AddRange(collection2);
			using TransactionGroup transactionGroup = new TransactionGroup(document, "Auto MCN Dam");
			transactionGroup.Start();
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				View view3 = list[i];
				using Transaction transaction = new Transaction(document, "Ve MCN View: " + view3.Name);
				transaction.Start();
				if (autoMcnDamViewModel_0.SelectedViewportType != null && autoMcnDamViewModel_0.SelectedViewportType.Element != null && dictionary.TryGetValue(view3.Id, out var value))
				{
					try
					{
						value.ChangeTypeId(autoMcnDamViewModel_0.SelectedViewportType.Element.Id);
					}
					catch
					{
					}
				}
				if (autoMcnDamViewModel_0.ViewScale > 0)
				{
					view3.Scale = autoMcnDamViewModel_0.ViewScale;
				}
				try
				{
					if (k2vUEsmjCDL(document, view3, element_, list2, autoMcnDamViewModel_0))
					{
						num++;
					}
					transaction.Commit();
				}
				catch (Exception ex)
				{
					transaction.RollBack();
					Console.WriteLine("Loi khi xu ly view " + view3.Name + ": " + ex.Message);
				}
			}
			transactionGroup.Assimilate();
			TaskDialog.Show("Hoan tat", $"Da thuc hien thanh cong tag & dim tren {num}/{list.Count} mat cat.");
			return;
		}
		TaskDialog.Show("Error", "Vui long mo hoac chon mat cat (Section View/Viewport) de thuc hien.");
	}

	public bool k2vUEsmjCDL(Document document_0, View view_0, Element element_0, List<Element> list_0, AutoMcnDamViewModel autoMcnDamViewModel_0)
	{
		_003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals273 = new _003C_003Ec__DisplayClass5_0();
		CS_0024_003C_003E8__locals273.SO5PmtvhLBc = this;
		CS_0024_003C_003E8__locals273.GDjPjLR9JFK = view_0;
		double num = CS_0024_003C_003E8__locals273.GDjPjLR9JFK.Scale;
		CS_0024_003C_003E8__locals273.CM1Pmz2t9Te = CS_0024_003C_003E8__locals273.GDjPjLR9JFK.Origin;
		CS_0024_003C_003E8__locals273.ylMPjVy7aEb = CS_0024_003C_003E8__locals273.GDjPjLR9JFK.ViewDirection;
		CS_0024_003C_003E8__locals273.OUHPjlYo92o = CS_0024_003C_003E8__locals273.GDjPjLR9JFK.UpDirection;
		CS_0024_003C_003E8__locals273.vI7Pjejnefe = CS_0024_003C_003E8__locals273.GDjPjLR9JFK.RightDirection;
		CS_0024_003C_003E8__locals273.TVxPjCiPkYP = element_0;
		if (CS_0024_003C_003E8__locals273.TVxPjCiPkYP == null)
		{
			CS_0024_003C_003E8__locals273.TVxPjCiPkYP = mIXUELBqJt9(document_0, CS_0024_003C_003E8__locals273.GDjPjLR9JFK, list_0);
		}
		double PDBPjcfsLP6;
		double rcOPjTQRjDq;
		if (CS_0024_003C_003E8__locals273.TVxPjCiPkYP != null)
		{
			CS_0024_003C_003E8__locals273.XeLPjHrugHR = double.MaxValue;
			CS_0024_003C_003E8__locals273.UXtPjU6Rqvo = double.MinValue;
			Reference reference = null;
			Reference reference2 = null;
			CS_0024_003C_003E8__locals273.hClPjnyOCKd = double.MinValue;
			CS_0024_003C_003E8__locals273.q0XPjsS7rWv = double.MaxValue;
			Reference reference3 = null;
			Reference reference4 = null;
			bool flag = false;
			List<PlanarFace> list = (from f in BwwUECNWiKh(CS_0024_003C_003E8__locals273.TVxPjCiPkYP)
				where CS_0024_003C_003E8__locals273.SO5PmtvhLBc.gwHUEewueml(f, CS_0024_003C_003E8__locals273.CM1Pmz2t9Te, CS_0024_003C_003E8__locals273.ylMPjVy7aEb)
				select f).ToList();
			if (list.Count > 0)
			{
				foreach (PlanarFace item5 in list)
				{
					if (!(Math.Abs(item5.FaceNormal.DotProduct(CS_0024_003C_003E8__locals273.ylMPjVy7aEb)) > 0.05))
					{
						XYZ xYZ = item5.Origin - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
						double num2 = xYZ.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe);
						double num3 = xYZ.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o);
						double num4 = item5.FaceNormal.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o);
						double num5 = item5.FaceNormal.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe);
						if (!(num4 >= -0.9) && num3 < CS_0024_003C_003E8__locals273.XeLPjHrugHR)
						{
							CS_0024_003C_003E8__locals273.XeLPjHrugHR = num3;
							reference = item5.Reference;
						}
						if (!(num4 <= 0.9) && num3 > CS_0024_003C_003E8__locals273.UXtPjU6Rqvo)
						{
							CS_0024_003C_003E8__locals273.UXtPjU6Rqvo = num3;
							reference2 = item5.Reference;
						}
						if (!(num5 >= -0.9) && num2 > CS_0024_003C_003E8__locals273.hClPjnyOCKd)
						{
							CS_0024_003C_003E8__locals273.hClPjnyOCKd = num2;
							reference3 = item5.Reference;
						}
						if (num5 > 0.9 && num2 < CS_0024_003C_003E8__locals273.q0XPjsS7rWv)
						{
							CS_0024_003C_003E8__locals273.q0XPjsS7rWv = num2;
							reference4 = item5.Reference;
						}
					}
				}
				if (reference != null && reference2 != null && reference3 != null && reference4 != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				try
				{
					Options options = new Options
					{
						ComputeReferences = true,
						DetailLevel = ViewDetailLevel.Fine
					};
					GeometryElement geometryElement = CS_0024_003C_003E8__locals273.TVxPjCiPkYP.get_Geometry(options);
					Solid item;
					Transform item2;
					_003C_003Ec__DisplayClass5_0 wh1PjNVoQH6;
					List<Tuple<Reference, double>> list4;
					double a21PjjfdWxU;
					List<Tuple<Reference, double>> source;
					object obj2;
					if (geometryElement != null)
					{
						List<Tuple<Solid, Transform>> list2 = new List<Tuple<Solid, Transform>>();
						foreach (GeometryObject item6 in geometryElement)
						{
							if (!(item6 is Solid { Volume: >1E-06 } solid))
							{
								if (!(item6 is GeometryInstance geometryInstance))
								{
									continue;
								}
								GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
								Transform transform = geometryInstance.Transform;
								if (!(symbolGeometry != null))
								{
									continue;
								}
								foreach (GeometryObject item7 in symbolGeometry)
								{
									if (item7 is Solid { Volume: >1E-06 } solid2)
									{
										list2.Add(new Tuple<Solid, Transform>(solid2, transform));
									}
								}
							}
							else
							{
								list2.Add(new Tuple<Solid, Transform>(solid, Transform.Identity));
							}
						}
						Tuple<Solid, Transform> tuple = list2.OrderByDescending((Tuple<Solid, Transform> s) => s.Item1.Volume).FirstOrDefault();
						if (tuple != null)
						{
							item = tuple.Item1;
							item2 = tuple.Item2;
							double num6 = double.MaxValue;
							double num7 = double.MinValue;
							double num8 = double.MaxValue;
							double num9 = double.MinValue;
							foreach (Edge edge3 in item.Edges)
							{
								XYZ[] array;
								try
								{
									array = edge3.Tessellate().ToArray();
								}
								catch
								{
									array = new XYZ[2]
									{
										edge3.AsCurve().GetEndPoint(0),
										edge3.AsCurve().GetEndPoint(1)
									};
								}
								XYZ[] array2 = array;
								foreach (XYZ point in array2)
								{
									XYZ xYZ2 = item2.OfPoint(point) - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
									double num11 = xYZ2.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe);
									double num12 = xYZ2.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o);
									if (!(num11 >= num6))
									{
										num6 = num11;
									}
									if (!(num11 <= num7))
									{
										num7 = num11;
									}
									if (!(num12 >= num8))
									{
										num8 = num12;
									}
									if (!(num12 <= num9))
									{
										num9 = num12;
									}
								}
							}
							if (num6 < num7 && num8 < num9)
							{
								wh1PjNVoQH6 = CS_0024_003C_003E8__locals273;
								wh1PjNVoQH6.hClPjnyOCKd = num6;
								wh1PjNVoQH6.q0XPjsS7rWv = num7;
								wh1PjNVoQH6.XeLPjHrugHR = num8;
								wh1PjNVoQH6.UXtPjU6Rqvo = num9;
								List<Tuple<Reference, double>> list3 = new List<Tuple<Reference, double>>();
								list4 = new List<Tuple<Reference, double>>();
								foreach (Face face in item.Faces)
								{
									if (!(face is PlanarFace planarFace))
									{
										continue;
									}
									XYZ xYZ3 = item2.OfVector(planarFace.FaceNormal);
									XYZ xYZ4 = item2.OfPoint(planarFace.Origin);
									double value = xYZ3.DotProduct(wh1PjNVoQH6.OUHPjlYo92o);
									double value2 = xYZ3.DotProduct(wh1PjNVoQH6.vI7Pjejnefe);
									if (Math.Abs(value) > 0.9)
									{
										double item3 = (xYZ4 - wh1PjNVoQH6.CM1Pmz2t9Te).DotProduct(wh1PjNVoQH6.OUHPjlYo92o);
										if (planarFace.Reference != null)
										{
											Reference reference5 = i6vUEHXiF8W(document_0, wh1PjNVoQH6.TVxPjCiPkYP, planarFace.Reference);
											list4.Add(new Tuple<Reference, double>(reference5 ?? planarFace.Reference, item3));
										}
									}
									if (Math.Abs(value2) > 0.9)
									{
										double item4 = (xYZ4 - wh1PjNVoQH6.CM1Pmz2t9Te).DotProduct(wh1PjNVoQH6.vI7Pjejnefe);
										if (planarFace.Reference != null)
										{
											Reference reference6 = i6vUEHXiF8W(document_0, wh1PjNVoQH6.TVxPjCiPkYP, planarFace.Reference);
											list3.Add(new Tuple<Reference, double>(reference6 ?? planarFace.Reference, item4));
										}
									}
								}
								a21PjjfdWxU = 25.0 / 381.0;
								if (list3.Count <= 0)
								{
									goto IL_1662;
								}
								source = list3.OrderBy((Tuple<Reference, double> x) => x.Item2).ToList();
								Tuple<Reference, double>? tuple2 = source.FirstOrDefault((Tuple<Reference, double> x) => Math.Abs(x.Item2 - wh1PjNVoQH6.hClPjnyOCKd) < a21PjjfdWxU);
								if (tuple2 != null)
								{
									obj2 = tuple2.Item1;
									if (obj2 != null)
									{
										goto IL_18d7;
									}
								}
								else
								{
									obj2 = null;
								}
								obj2 = source.First().Item1;
								goto IL_18d7;
							}
						}
					}
					goto end_IL_11c3;
					IL_1662:
					if (list4.Count <= 0)
					{
						goto IL_166f;
					}
					List<Tuple<Reference, double>> source2 = list4.OrderBy((Tuple<Reference, double> x) => x.Item2).ToList();
					Tuple<Reference, double>? tuple3 = source2.FirstOrDefault((Tuple<Reference, double> x) => Math.Abs(x.Item2 - wh1PjNVoQH6.XeLPjHrugHR) < a21PjjfdWxU);
					object obj3;
					if (tuple3 != null)
					{
						obj3 = tuple3.Item1;
						if (obj3 != null)
						{
							goto IL_196f;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = source2.First().Item1;
					goto IL_196f;
					IL_18f8:
					object obj4;
					reference4 = (Reference)obj4;
					goto IL_1662;
					IL_18d7:
					reference3 = (Reference)obj2;
					Tuple<Reference, double>? tuple4 = source.LastOrDefault((Tuple<Reference, double> x) => Math.Abs(x.Item2 - wh1PjNVoQH6.q0XPjsS7rWv) < a21PjjfdWxU);
					if (tuple4 != null)
					{
						obj4 = tuple4.Item1;
						if (obj4 != null)
						{
							goto IL_18f8;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = source.Last().Item1;
					goto IL_18f8;
					IL_198f:
					object obj5;
					reference2 = (Reference)obj5;
					goto IL_166f;
					IL_196f:
					reference = (Reference)obj3;
					Tuple<Reference, double>? tuple5 = source2.LastOrDefault((Tuple<Reference, double> x) => Math.Abs(x.Item2 - wh1PjNVoQH6.UXtPjU6Rqvo) < a21PjjfdWxU);
					if (tuple5 != null)
					{
						obj5 = tuple5.Item1;
						if (obj5 != null)
						{
							goto IL_198f;
						}
					}
					else
					{
						obj5 = null;
					}
					obj5 = source2.Last().Item1;
					goto IL_198f;
					IL_166f:
					double num13 = 0.016404199475065617;
					if (reference3 == null || reference4 == null || reference == null || reference2 == null)
					{
						foreach (Edge edge4 in item.Edges)
						{
							if (edge4.Reference == null)
							{
								continue;
							}
							XYZ[] array3;
							try
							{
								array3 = edge4.Tessellate().ToArray();
							}
							catch
							{
								array3 = new XYZ[2]
								{
									edge4.AsCurve().GetEndPoint(0),
									edge4.AsCurve().GetEndPoint(1)
								};
							}
							if (array3.Length < 2)
							{
								continue;
							}
							XYZ xYZ5 = item2.OfPoint(array3[0]);
							if (Math.Abs((item2.OfPoint(array3[^1]) - xYZ5).Normalize().DotProduct(wh1PjNVoQH6.ylMPjVy7aEb)) > 0.9)
							{
								XYZ xYZ6 = xYZ5 - wh1PjNVoQH6.CM1Pmz2t9Te;
								double num14 = xYZ6.DotProduct(wh1PjNVoQH6.vI7Pjejnefe);
								double num15 = xYZ6.DotProduct(wh1PjNVoQH6.OUHPjlYo92o);
								Reference reference7 = i6vUEHXiF8W(document_0, wh1PjNVoQH6.TVxPjCiPkYP, edge4.Reference) ?? edge4.Reference;
								if (reference3 == null && Math.Abs(num14 - wh1PjNVoQH6.hClPjnyOCKd) < num13)
								{
									reference3 = reference7;
								}
								if (reference4 == null && Math.Abs(num14 - wh1PjNVoQH6.q0XPjsS7rWv) < num13)
								{
									reference4 = reference7;
								}
								if (reference == null && Math.Abs(num15 - wh1PjNVoQH6.XeLPjHrugHR) < num13)
								{
									reference = reference7;
								}
								if (reference2 == null && Math.Abs(num15 - wh1PjNVoQH6.UXtPjU6Rqvo) < num13)
								{
									reference2 = reference7;
								}
							}
						}
					}
					if (reference3 != null && reference4 != null && reference != null && reference2 != null)
					{
						flag = true;
					}
					end_IL_11c3:;
				}
				catch (Exception ex)
				{
					Console.WriteLine("Loi fallback geometry: " + ex.Message);
				}
			}
			if (flag)
			{
				double num16 = CS_0024_003C_003E8__locals273.q0XPjsS7rWv - CS_0024_003C_003E8__locals273.hClPjnyOCKd;
				double num17 = CS_0024_003C_003E8__locals273.UXtPjU6Rqvo - CS_0024_003C_003E8__locals273.XeLPjHrugHR;
				bool flag2 = false;
				bool flag3 = false;
				double num18 = CS_0024_003C_003E8__locals273.XeLPjHrugHR;
				double num19 = CS_0024_003C_003E8__locals273.XeLPjHrugHR;
				foreach (PlanarFace item8 in list)
				{
					if (Math.Abs(item8.FaceNormal.DotProduct(CS_0024_003C_003E8__locals273.ylMPjVy7aEb)) > 0.05 || !(item8.FaceNormal.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o) < -0.8))
					{
						continue;
					}
					XYZ xYZ7 = item8.Origin - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
					double num20 = xYZ7.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe);
					double num21 = xYZ7.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o);
					if (num21 > CS_0024_003C_003E8__locals273.XeLPjHrugHR + 125.0 / 762.0 && num21 < CS_0024_003C_003E8__locals273.UXtPjU6Rqvo - 25.0 / 381.0)
					{
						if (!(num20 >= CS_0024_003C_003E8__locals273.hClPjnyOCKd - 25.0 / 381.0))
						{
							flag2 = true;
							num18 = Math.Max(num18, num21);
						}
						if (num20 > CS_0024_003C_003E8__locals273.q0XPjsS7rWv + 25.0 / 381.0)
						{
							flag3 = true;
							num19 = Math.Max(num19, num21);
						}
					}
				}
				double num22 = CS_0024_003C_003E8__locals273.UXtPjU6Rqvo;
				double num23 = 0.39370078740157477;
				double double_ = autoMcnDamViewModel_0.BreakLineOffsetMM / 304.8;
				BoundingBoxXYZ boundingBoxXYZ = pklUE91GZQJ(CS_0024_003C_003E8__locals273.hClPjnyOCKd - 1.6404199475065617, CS_0024_003C_003E8__locals273.hClPjnyOCKd + 125.0 / 762.0, CS_0024_003C_003E8__locals273.XeLPjHrugHR - 125.0 / 381.0, CS_0024_003C_003E8__locals273.UXtPjU6Rqvo + 125.0 / 381.0, -625.0 / 762.0, 625.0 / 762.0, CS_0024_003C_003E8__locals273.CM1Pmz2t9Te, CS_0024_003C_003E8__locals273.vI7Pjejnefe, CS_0024_003C_003E8__locals273.OUHPjlYo92o, CS_0024_003C_003E8__locals273.ylMPjVy7aEb);
				FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0, CS_0024_003C_003E8__locals273.GDjPjLR9JFK.Id).WherePasses(new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min, boundingBoxXYZ.Max)));
				Element element = null;
				bool flag4 = false;
				foreach (Element item9 in filteredElementCollector)
				{
					if (hVBUEl3nuZ5(item9))
					{
						if (element == null)
						{
							element = item9;
						}
						List<PlanarFace> list_1 = BwwUECNWiKh(item9);
						ixVbnxPmrFnVEFBgcuWG ixVbnxPmrFnVEFBgcuWG2 = SY6UE3wMNKF(list_1, "left", CS_0024_003C_003E8__locals273.hClPjnyOCKd, CS_0024_003C_003E8__locals273.q0XPjsS7rWv, double_, CS_0024_003C_003E8__locals273.CM1Pmz2t9Te, CS_0024_003C_003E8__locals273.vI7Pjejnefe, CS_0024_003C_003E8__locals273.OUHPjlYo92o, CS_0024_003C_003E8__locals273.ylMPjVy7aEb);
						if (ixVbnxPmrFnVEFBgcuWG2 != null && !(ixVbnxPmrFnVEFBgcuWG2.TopV <= CS_0024_003C_003E8__locals273.XeLPjHrugHR + 125.0 / 762.0))
						{
							element = item9;
							flag2 = true;
							num22 = ixVbnxPmrFnVEFBgcuWG2.TopV;
							num23 = ixVbnxPmrFnVEFBgcuWG2.Thickness;
							flag4 = true;
							break;
						}
					}
				}
				if (!flag4 && flag2)
				{
					if (element == null)
					{
						num23 = CS_0024_003C_003E8__locals273.UXtPjU6Rqvo - num18;
					}
					else
					{
						num23 = I0QUEMN6nCC(element);
						num22 = num18 + num23;
					}
				}
				double num24 = CS_0024_003C_003E8__locals273.UXtPjU6Rqvo;
				double num25 = 0.39370078740157477;
				BoundingBoxXYZ boundingBoxXYZ2 = pklUE91GZQJ(CS_0024_003C_003E8__locals273.q0XPjsS7rWv - 125.0 / 762.0, CS_0024_003C_003E8__locals273.q0XPjsS7rWv + 1.6404199475065617, CS_0024_003C_003E8__locals273.XeLPjHrugHR - 125.0 / 381.0, CS_0024_003C_003E8__locals273.UXtPjU6Rqvo + 125.0 / 381.0, -625.0 / 762.0, 625.0 / 762.0, CS_0024_003C_003E8__locals273.CM1Pmz2t9Te, CS_0024_003C_003E8__locals273.vI7Pjejnefe, CS_0024_003C_003E8__locals273.OUHPjlYo92o, CS_0024_003C_003E8__locals273.ylMPjVy7aEb);
				FilteredElementCollector filteredElementCollector2 = new FilteredElementCollector(document_0, CS_0024_003C_003E8__locals273.GDjPjLR9JFK.Id).WherePasses(new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ2.Min, boundingBoxXYZ2.Max)));
				Element element2 = null;
				bool flag5 = false;
				foreach (Element item10 in filteredElementCollector2)
				{
					if (hVBUEl3nuZ5(item10))
					{
						if (element2 == null)
						{
							element2 = item10;
						}
						List<PlanarFace> list_2 = BwwUECNWiKh(item10);
						ixVbnxPmrFnVEFBgcuWG ixVbnxPmrFnVEFBgcuWG3 = SY6UE3wMNKF(list_2, "right", CS_0024_003C_003E8__locals273.hClPjnyOCKd, CS_0024_003C_003E8__locals273.q0XPjsS7rWv, double_, CS_0024_003C_003E8__locals273.CM1Pmz2t9Te, CS_0024_003C_003E8__locals273.vI7Pjejnefe, CS_0024_003C_003E8__locals273.OUHPjlYo92o, CS_0024_003C_003E8__locals273.ylMPjVy7aEb);
						if (ixVbnxPmrFnVEFBgcuWG3 != null && !(ixVbnxPmrFnVEFBgcuWG3.TopV <= CS_0024_003C_003E8__locals273.XeLPjHrugHR + 125.0 / 762.0))
						{
							element2 = item10;
							flag3 = true;
							num24 = ixVbnxPmrFnVEFBgcuWG3.TopV;
							num25 = ixVbnxPmrFnVEFBgcuWG3.Thickness;
							flag5 = true;
							break;
						}
					}
				}
				if (!flag5 && flag3)
				{
					if (element2 == null)
					{
						num25 = CS_0024_003C_003E8__locals273.UXtPjU6Rqvo - num19;
					}
					else
					{
						num25 = I0QUEMN6nCC(element2);
						num24 = num19 + num25;
					}
				}
				CS_0024_003C_003E8__locals273.zuOPjicbpx7 = "F:\\00_HtCode\\log_new.txt";
				try
				{
					File.WriteAllText(CS_0024_003C_003E8__locals273.zuOPjicbpx7, "--- BAT DAU LOG VIEW " + CS_0024_003C_003E8__locals273.GDjPjLR9JFK.Name + " ---\n");
					File.AppendAllText(CS_0024_003C_003E8__locals273.zuOPjicbpx7, $"Tiet dien dam (mm): Left={CS_0024_003C_003E8__locals273.hClPjnyOCKd * 304.8:0.0}, Right={CS_0024_003C_003E8__locals273.q0XPjsS7rWv * 304.8:0.0}, Bottom={CS_0024_003C_003E8__locals273.XeLPjHrugHR * 304.8:0.0}, Top={CS_0024_003C_003E8__locals273.UXtPjU6Rqvo * 304.8:0.0}\n");
				}
				catch
				{
				}
				List<Rebar> list5 = new FilteredElementCollector(document_0, CS_0024_003C_003E8__locals273.GDjPjLR9JFK.Id).OfClass(typeof(Rebar)).Cast<Rebar>().Where((Rebar r) =>
				{
					bool flag13 = CS_0024_003C_003E8__locals273.SO5PmtvhLBc.HSoUEmIclZs(r, CS_0024_003C_003E8__locals273.GDjPjLR9JFK);
					bool flag14 = r.GetHostId() == CS_0024_003C_003E8__locals273.TVxPjCiPkYP.Id;
					try
					{
						File.AppendAllText(CS_0024_003C_003E8__locals273.zuOPjicbpx7, $"Rebar ID={r.Id.bqynAg4Pog4()}: isStirrup={flag13}, hasSameHost={flag14}\n");
					}
					catch
					{
					}
					if (!flag14)
					{
						if (!flag13)
						{
							List<XYZ> list30 = CS_0024_003C_003E8__locals273.SO5PmtvhLBc.Ba5UExwJ41q(r, CS_0024_003C_003E8__locals273.GDjPjLR9JFK);
							bool flag15 = false;
							foreach (XYZ item11 in list30)
							{
								XYZ xYZ28 = item11 - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
								double num98 = xYZ28.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe);
								double num99 = xYZ28.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o);
								if (num98 >= CS_0024_003C_003E8__locals273.hClPjnyOCKd - 25.0 / 762.0 && num98 <= CS_0024_003C_003E8__locals273.q0XPjsS7rWv + 25.0 / 762.0 && num99 >= CS_0024_003C_003E8__locals273.XeLPjHrugHR - 25.0 / 762.0 && !(num99 > CS_0024_003C_003E8__locals273.UXtPjU6Rqvo + 25.0 / 762.0))
								{
									flag15 = true;
									break;
								}
							}
							try
							{
								File.AppendAllText(CS_0024_003C_003E8__locals273.zuOPjicbpx7, $"   -> Thep chu: intersects count={list30.Count}, inSec={flag15}\n");
							}
							catch
							{
							}
							return flag15;
						}
						BoundingBoxXYZ boundingBoxXYZ6 = ((Element)r).get_BoundingBox(CS_0024_003C_003E8__locals273.GDjPjLR9JFK);
						if (boundingBoxXYZ6 != null)
						{
							XYZ xYZ29 = boundingBoxXYZ6.Transform.OfPoint(boundingBoxXYZ6.Min);
							XYZ xYZ30 = boundingBoxXYZ6.Transform.OfPoint(boundingBoxXYZ6.Max);
							XYZ xYZ31 = xYZ29 - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
							XYZ xYZ32 = xYZ30 - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
							double num100 = Math.Min(xYZ31.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe), xYZ32.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe));
							double num101 = Math.Max(xYZ31.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe), xYZ32.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe));
							double num102 = Math.Min(xYZ31.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o), xYZ32.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o));
							double num103 = Math.Max(xYZ31.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o), xYZ32.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o));
							double num104 = 125.0 / 381.0;
							bool flag16 = !(num101 < CS_0024_003C_003E8__locals273.hClPjnyOCKd - num104) && num100 <= CS_0024_003C_003E8__locals273.q0XPjsS7rWv + num104;
							bool flag17 = !(num103 < CS_0024_003C_003E8__locals273.XeLPjHrugHR - num104) && num102 <= CS_0024_003C_003E8__locals273.UXtPjU6Rqvo + num104;
							try
							{
								File.AppendAllText(CS_0024_003C_003E8__locals273.zuOPjicbpx7, $"   -> BBox khac host (mm): minU={num100 * 304.8:0.0}, maxU={num101 * 304.8:0.0}, minV={num102 * 304.8:0.0}, maxV={num103 * 304.8:0.0}. inU={flag16}, inV={flag17}\n");
							}
							catch
							{
							}
							if (flag16 & flag17)
							{
								return true;
							}
						}
						return false;
					}
					if (flag13)
					{
						try
						{
							BoundingBoxXYZ boundingBoxXYZ7 = ((Element)r).get_BoundingBox(CS_0024_003C_003E8__locals273.GDjPjLR9JFK);
							if (boundingBoxXYZ7 != null)
							{
								XYZ xYZ33 = boundingBoxXYZ7.Transform.OfPoint(boundingBoxXYZ7.Min);
								XYZ xYZ34 = boundingBoxXYZ7.Transform.OfPoint(boundingBoxXYZ7.Max);
								XYZ xYZ35 = xYZ33 - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
								XYZ xYZ36 = xYZ34 - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
								double num105 = Math.Min(xYZ35.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe), xYZ36.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe));
								double num106 = Math.Max(xYZ35.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe), xYZ36.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe));
								double num107 = Math.Min(xYZ35.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o), xYZ36.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o));
								double num108 = Math.Max(xYZ35.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o), xYZ36.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o));
								File.AppendAllText(CS_0024_003C_003E8__locals273.zuOPjicbpx7, $"   -> BBox trung host (mm): minU={num105 * 304.8:0.0}, maxU={num106 * 304.8:0.0}, minV={num107 * 304.8:0.0}, maxV={num108 * 304.8:0.0}\n");
							}
						}
						catch
						{
						}
					}
					return true;
				})
					.ToList();
				try
				{
					File.AppendAllText(CS_0024_003C_003E8__locals273.zuOPjicbpx7, $"Sau khi loc, giu lai {list5.Count} rebars.\n");
				}
				catch
				{
				}
				List<Rebar> list6 = list5.Where((Rebar r) => CS_0024_003C_003E8__locals273.SO5PmtvhLBc.HSoUEmIclZs(r, CS_0024_003C_003E8__locals273.GDjPjLR9JFK)).ToList();
				List<Rebar> list7 = list5.Where((Rebar r) => !CS_0024_003C_003E8__locals273.SO5PmtvhLBc.HSoUEmIclZs(r, CS_0024_003C_003E8__locals273.GDjPjLR9JFK)).ToList();
				try
				{
					File.AppendAllText(CS_0024_003C_003E8__locals273.zuOPjicbpx7, $"Phan loai: stirrups={list6.Count}, mainRebars={list7.Count}\n");
				}
				catch
				{
				}
				Xh8UEN6xWYI(document_0, CS_0024_003C_003E8__locals273.GDjPjLR9JFK, CS_0024_003C_003E8__locals273.TVxPjCiPkYP, list5);
				HashSet<string> hashSet = new HashSet<string>();
				List<Rebar> list8 = new List<Rebar>();
				foreach (Rebar item12 in list6)
				{
					string text = "main";
					try
					{
						BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item12).get_BoundingBox(CS_0024_003C_003E8__locals273.GDjPjLR9JFK);
						if (boundingBoxXYZ3 != null)
						{
							XYZ xYZ8 = boundingBoxXYZ3.Transform.OfPoint(boundingBoxXYZ3.Min);
							XYZ xYZ9 = boundingBoxXYZ3.Transform.OfPoint(boundingBoxXYZ3.Max);
							double num26 = Math.Abs((xYZ9 - xYZ8).DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe));
							double num27 = Math.Abs((xYZ9 - xYZ8).DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o));
							if (num26 >= num16 * 0.5 || !(num27 > num17 * 0.5))
							{
								if (num27 < num17 * 0.5 && num26 > num16 * 0.5)
								{
									text = "horizontal_c";
								}
							}
							else
							{
								text = "vertical_c";
							}
						}
					}
					catch
					{
					}
					string text2 = ((Element)item12).get_Parameter(BuiltInParameter.REBAR_NUMBER)?.AsString();
					if (string.IsNullOrEmpty(text2))
					{
						text2 = $"dia{((Element)item12).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble()}_sp{((Element)item12).get_Parameter(BuiltInParameter.REBAR_ELEM_BAR_SPACING)?.AsDouble()}_type{item12.GetTypeId()}_shape{item12.GetShapeId()}";
					}
					text2 = text2 + "_" + text;
					try
					{
						File.AppendAllText(CS_0024_003C_003E8__locals273.zuOPjicbpx7, $"Stirrup ID={item12.Id.bqynAg4Pog4()}: key={text2}, seen={hashSet.Contains(text2)}\n");
					}
					catch
					{
					}
					if (!hashSet.Contains(text2))
					{
						hashSet.Add(text2);
						list8.Add(item12);
					}
				}
				try
				{
					File.AppendAllText(CS_0024_003C_003E8__locals273.zuOPjicbpx7, $"Loc trung xong, deduplicatedStirrups={list8.Count}\n");
				}
				catch
				{
				}
				List<IvefvEPx7INBHcaGr5tL> list9 = new List<IvefvEPx7INBHcaGr5tL>();
				foreach (Rebar item13 in list7)
				{
					List<XYZ> list10 = Ba5UExwJ41q(item13, CS_0024_003C_003E8__locals273.GDjPjLR9JFK);
					IList<Subelement> list11 = null;
					try
					{
						list11 = item13.GetSubelements();
					}
					catch
					{
					}
					IvefvEPx7INBHcaGr5tL ivefvEPx7INBHcaGr5tL;
					object obj16;
					for (int num28 = 0; num28 < list10.Count; ivefvEPx7INBHcaGr5tL.RebarNumber = (string)obj16, list9.Add(ivefvEPx7INBHcaGr5tL), num28++)
					{
						XYZ xYZ10 = list10[num28];
						XYZ xYZ11 = xYZ10 - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
						double u = xYZ11.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe);
						double v = xYZ11.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o);
						Reference reference8 = null;
						if (list11 != null && num28 < list11.Count)
						{
							try
							{
								reference8 = list11[num28].GetReference();
							}
							catch
							{
							}
						}
						if (reference8 == null)
						{
							try
							{
								reference8 = new Reference(item13);
							}
							catch
							{
							}
						}
						ivefvEPx7INBHcaGr5tL = new IvefvEPx7INBHcaGr5tL
						{
							Rebar = item13,
							Ref = reference8,
							Pt = xYZ10,
							U = u,
							V = v
						};
						Parameter parameter = ((Element)item13).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
						ivefvEPx7INBHcaGr5tL.Diameter = ((parameter == null) ? 16.0 : (parameter.AsDouble() * 304.8));
						ivefvEPx7INBHcaGr5tL.Id = item13.Id;
						Parameter parameter2 = ((Element)item13).get_Parameter(BuiltInParameter.REBAR_NUMBER);
						if (parameter2 != null)
						{
							obj16 = parameter2.AsString();
							if (obj16 != null)
							{
								continue;
							}
						}
						else
						{
							obj16 = null;
						}
						obj16 = "";
					}
				}
				List<VVwJbePxkSmdvpQGUMfE> list12 = new List<VVwJbePxkSmdvpQGUMfE>();
				double num29 = 0.049212598425196846;
				list9.Sort((IvefvEPx7INBHcaGr5tL a, IvefvEPx7INBHcaGr5tL b) => b.V.CompareTo(a.V));
				foreach (IvefvEPx7INBHcaGr5tL item14 in list9)
				{
					VVwJbePxkSmdvpQGUMfE vVwJbePxkSmdvpQGUMfE = null;
					foreach (VVwJbePxkSmdvpQGUMfE item15 in list12)
					{
						if (Math.Abs(item15.V - item14.V) <= num29 && Math.Abs(item15.Diameter - item14.Diameter) < 0.1 && item15.RebarNumber == item14.RebarNumber && item15.RebarId == item14.Id)
						{
							vVwJbePxkSmdvpQGUMfE = item15;
							break;
						}
					}
					if (vVwJbePxkSmdvpQGUMfE == null)
					{
						list12.Add(new VVwJbePxkSmdvpQGUMfE
						{
							V = item14.V,
							Diameter = item14.Diameter,
							RebarNumber = item14.RebarNumber,
							RebarId = item14.Id,
							Bars = new List<IvefvEPx7INBHcaGr5tL> { item14 }
						});
					}
					else
					{
						vVwJbePxkSmdvpQGUMfE.Bars.Add(item14);
						vVwJbePxkSmdvpQGUMfE.V = vVwJbePxkSmdvpQGUMfE.Bars.Average((IvefvEPx7INBHcaGr5tL b) => b.V);
					}
				}
				double num30 = ((list12.Count <= 0) ? CS_0024_003C_003E8__locals273.UXtPjU6Rqvo : list12.Max((VVwJbePxkSmdvpQGUMfE g) => g.V));
				double num31 = ((list12.Count <= 0) ? CS_0024_003C_003E8__locals273.XeLPjHrugHR : list12.Min((VVwJbePxkSmdvpQGUMfE g) => g.V));
				string text3 = "right";
				double num32 = autoMcnDamViewModel_0.TagHeightMM;
				double num33 = autoMcnDamViewModel_0.TagHeightMM;
				if (list5.Count > 0 && autoMcnDamViewModel_0.SelectedTagType != null && autoMcnDamViewModel_0.TagHeightMM <= 0.0)
				{
					double val = g1SUEjYI3oB(document_0, CS_0024_003C_003E8__locals273.GDjPjLR9JFK, autoMcnDamViewModel_0.SelectedTagType.Element.Id, list5.First()) * 304.8 / num;
					num32 = Math.Max(7.0, Math.Min(val, 10.0));
				}
				if (list5.Count > 0 && autoMcnDamViewModel_0.SelectedStirrupTagType != null && autoMcnDamViewModel_0.TagHeightMM <= 0.0)
				{
					double val2 = g1SUEjYI3oB(document_0, CS_0024_003C_003E8__locals273.GDjPjLR9JFK, autoMcnDamViewModel_0.SelectedStirrupTagType.Element.Id, list5.First()) * 304.8 / num;
					num33 = Math.Max(7.0, Math.Min(val2, 10.0));
				}
				List<H0RRT4PxtqwcZAI4RDXn> list13 = new List<H0RRT4PxtqwcZAI4RDXn>();
				list8 = list8.OrderBy((Rebar s) =>
				{
					BoundingBoxXYZ boundingBoxXYZ6 = ((Element)s).get_BoundingBox(CS_0024_003C_003E8__locals273.GDjPjLR9JFK);
					if (boundingBoxXYZ6 != null)
					{
						XYZ xYZ28 = boundingBoxXYZ6.Transform.OfPoint(boundingBoxXYZ6.Min);
						XYZ xYZ29 = boundingBoxXYZ6.Transform.OfPoint(boundingBoxXYZ6.Max);
						XYZ xYZ30 = xYZ28 - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
						XYZ xYZ31 = xYZ29 - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
						double num98 = Math.Abs(xYZ31.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe) - xYZ30.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe));
						double num99 = Math.Abs(xYZ31.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o) - xYZ30.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o));
						return num98 + num99;
					}
					return 9999.0;
				}).ToList();
				for (int num34 = 0; num34 < list8.Count; num34++)
				{
					Rebar rebar = list8[num34];
					double num35 = (CS_0024_003C_003E8__locals273.UXtPjU6Rqvo + CS_0024_003C_003E8__locals273.XeLPjHrugHR) / 2.0;
					double centerU = (CS_0024_003C_003E8__locals273.hClPjnyOCKd + CS_0024_003C_003E8__locals273.q0XPjsS7rWv) / 2.0;
					double stirrupWidth = num16;
					double stirrupHeight = num17;
					double stirrupMinV = CS_0024_003C_003E8__locals273.XeLPjHrugHR + 0.08202099737532809;
					double stirrupMaxV = CS_0024_003C_003E8__locals273.UXtPjU6Rqvo - 0.08202099737532809;
					BoundingBoxXYZ boundingBoxXYZ4 = ((Element)rebar).get_BoundingBox(CS_0024_003C_003E8__locals273.GDjPjLR9JFK);
					if (boundingBoxXYZ4 != null)
					{
						XYZ xYZ12 = boundingBoxXYZ4.Transform.OfPoint(boundingBoxXYZ4.Min);
						XYZ xYZ13 = boundingBoxXYZ4.Transform.OfPoint(boundingBoxXYZ4.Max);
						XYZ xYZ14 = (xYZ12 + xYZ13) / 2.0 - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
						num35 = xYZ14.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o);
						centerU = xYZ14.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe);
						XYZ xYZ15 = xYZ12 - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
						XYZ xYZ16 = xYZ13 - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
						double num36 = xYZ15.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe);
						double num37 = xYZ16.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe);
						double num38 = xYZ15.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o);
						double num39 = xYZ16.DotProduct(CS_0024_003C_003E8__locals273.OUHPjlYo92o);
						stirrupWidth = Math.Abs(num37 - num36);
						stirrupHeight = Math.Abs(num39 - num38);
						stirrupMinV = Math.Min(num38, num39);
						stirrupMaxV = Math.Max(num38, num39);
					}
					if (list8.Count > 1)
					{
						double num40 = num17 * 0.2;
						double num41 = (num17 - 2.0 * num40) / (double)(list8.Count - 1);
						num35 = CS_0024_003C_003E8__locals273.UXtPjU6Rqvo - num40 - (double)num34 * num41;
					}
					H0RRT4PxtqwcZAI4RDXn h0RRT4PxtqwcZAI4RDXn = new H0RRT4PxtqwcZAI4RDXn
					{
						Type = "stirrup",
						Id = rebar.Id,
						Label = $"Thep dai ID {rebar.Id}",
						V = num35,
						TargetV = num35,
						IdealV = num35,
						AnchorV = num35,
						CenterU = centerU,
						StirrupWidth = stirrupWidth,
						StirrupHeight = stirrupHeight,
						StirrupMinV = stirrupMinV,
						StirrupMaxV = stirrupMaxV,
						Rebar = rebar
					};
					ElementDisplayItem<FamilySymbol> selectedStirrupTagType = autoMcnDamViewModel_0.SelectedStirrupTagType;
					object obj17;
					if (selectedStirrupTagType != null)
					{
						obj17 = selectedStirrupTagType.Element.Id;
						if (obj17 != null)
						{
							goto IL_0fd0;
						}
					}
					else
					{
						obj17 = null;
					}
					obj17 = ElementId.InvalidElementId;
					goto IL_0fd0;
					IL_0fd0:
					h0RRT4PxtqwcZAI4RDXn.TagTypeId = (ElementId)obj17;
					h0RRT4PxtqwcZAI4RDXn.IsHorizontalCLink = false;
					h0RRT4PxtqwcZAI4RDXn.IsVerticalCLink = false;
					H0RRT4PxtqwcZAI4RDXn h0RRT4PxtqwcZAI4RDXn2 = h0RRT4PxtqwcZAI4RDXn;
					iRdUEZsCRY1(document_0, CS_0024_003C_003E8__locals273.GDjPjLR9JFK, rebar, h0RRT4PxtqwcZAI4RDXn2, CS_0024_003C_003E8__locals273.CM1Pmz2t9Te, CS_0024_003C_003E8__locals273.ylMPjVy7aEb, CS_0024_003C_003E8__locals273.OUHPjlYo92o, CS_0024_003C_003E8__locals273.vI7Pjejnefe, num16, num17);
					if (h0RRT4PxtqwcZAI4RDXn2.IsHorizontalCLink && h0RRT4PxtqwcZAI4RDXn2.MainHorizontalV > -999000.0)
					{
						h0RRT4PxtqwcZAI4RDXn2.V = h0RRT4PxtqwcZAI4RDXn2.MainHorizontalV;
						h0RRT4PxtqwcZAI4RDXn2.TargetV = h0RRT4PxtqwcZAI4RDXn2.MainHorizontalV;
						h0RRT4PxtqwcZAI4RDXn2.IdealV = h0RRT4PxtqwcZAI4RDXn2.MainHorizontalV;
						h0RRT4PxtqwcZAI4RDXn2.AnchorV = h0RRT4PxtqwcZAI4RDXn2.MainHorizontalV;
					}
					list13.Add(h0RRT4PxtqwcZAI4RDXn2);
				}
				using (List<VVwJbePxkSmdvpQGUMfE>.Enumerator enumerator8 = list12.GetEnumerator())
				{
					H0RRT4PxtqwcZAI4RDXn h0RRT4PxtqwcZAI4RDXn3;
					object obj18;
					bool flag8;
					bool flag6;
					bool flag7;
					for (; enumerator8.MoveNext(); h0RRT4PxtqwcZAI4RDXn3.TagTypeId = (ElementId)obj18, h0RRT4PxtqwcZAI4RDXn3.IsOuterLayer = flag8, h0RRT4PxtqwcZAI4RDXn3.IsTopLayer = flag6, h0RRT4PxtqwcZAI4RDXn3.IsBottomLayer = flag7, list13.Add(h0RRT4PxtqwcZAI4RDXn3))
					{
						VVwJbePxkSmdvpQGUMfE current10 = enumerator8.Current;
						flag6 = Math.Abs(current10.V - num30) < 25.0 / 762.0;
						flag7 = Math.Abs(current10.V - num31) < 25.0 / 762.0;
						flag8 = flag6 | flag7;
						double num42 = current10.V;
						if (!flag8)
						{
							double num43 = current10.Diameter / 304.8;
							double num44 = autoMcnDamViewModel_0.RebarOffsetFactor * num43;
							double num45 = (CS_0024_003C_003E8__locals273.UXtPjU6Rqvo + CS_0024_003C_003E8__locals273.XeLPjHrugHR) / 2.0;
							num42 = ((!(current10.V <= num45)) ? (current10.V + num44) : (current10.V - num44));
						}
						h0RRT4PxtqwcZAI4RDXn3 = new H0RRT4PxtqwcZAI4RDXn
						{
							Type = "main",
							Id = current10.Bars[0].Id,
							Label = $"Main Group qty={current10.Bars.Count}",
							V = num42,
							TargetV = num42,
							IdealV = num42,
							Group = current10
						};
						ElementDisplayItem<FamilySymbol> selectedTagType = autoMcnDamViewModel_0.SelectedTagType;
						if (selectedTagType != null)
						{
							obj18 = selectedTagType.Element.Id;
							if (obj18 != null)
							{
								continue;
							}
						}
						else
						{
							obj18 = null;
						}
						obj18 = ElementId.InvalidElementId;
					}
				}
				foreach (H0RRT4PxtqwcZAI4RDXn item16 in list13)
				{
					item16.ItemSide = text3;
					item16.TagTypeId = vKRUEvrdIFT(document_0, item16, autoMcnDamViewModel_0);
				}
				List<H0RRT4PxtqwcZAI4RDXn> list14 = list13.Select((H0RRT4PxtqwcZAI4RDXn x) => new H0RRT4PxtqwcZAI4RDXn
				{
					Type = x.Type,
					V = x.V,
					TargetV = x.TargetV,
					IdealV = x.IdealV,
					AnchorV = x.AnchorV,
					IsTopLayer = x.IsTopLayer,
					IsBottomLayer = x.IsBottomLayer,
					IsOuterLayer = x.IsOuterLayer,
					Group = x.Group
				}).ToList();
				CS_0024_003C_003E8__locals273.agNPmdWuX64(list14);
				double num46 = autoMcnDamViewModel_0.OuterTagGapMM / 304.8;
				PDBPjcfsLP6 = autoMcnDamViewModel_0.OuterTagSpacingMM * num / 304.8;
				List<H0RRT4PxtqwcZAI4RDXn> list_3 = list14.Where((H0RRT4PxtqwcZAI4RDXn i) => i.Type == "main" && i.IsTopLayer).ToList();
				List<H0RRT4PxtqwcZAI4RDXn> list_4 = list14.Where((H0RRT4PxtqwcZAI4RDXn i) => i.Type == "main" && i.IsBottomLayer).ToList();
				List<double> list15 = (from i in list14
					where i.Type == "stirrup"
					select i.V).ToList();
				double num47 = ((list15.Count <= 0) ? double.MinValue : list15.Max());
				double num48 = ((list15.Count <= 0) ? double.MaxValue : list15.Min());
				double double_2 = Math.Max(CS_0024_003C_003E8__locals273.UXtPjU6Rqvo + num46, num47 + num46);
				double double_3 = Math.Min(CS_0024_003C_003E8__locals273.XeLPjHrugHR - num46, num48 - num46);
				lCfUEhCwwIn(list_3, double_2, bool_0: true);
				lCfUEhCwwIn(list_4, double_3, bool_0: false);
				fuCUEcA9x7H(list14, num, num32, num33, autoMcnDamViewModel_0.TagPaddingMM, autoMcnDamViewModel_0.MaxDeviationMM);
				bool flag9 = false;
				double num49 = autoMcnDamViewModel_0.MaxDeviationMM * num / 304.8 * 0.8;
				foreach (H0RRT4PxtqwcZAI4RDXn item17 in list14)
				{
					if (!(Math.Abs(item17.TargetV - item17.V) <= num49))
					{
						flag9 = true;
						break;
					}
				}
				if (!flag9)
				{
					double num50 = autoMcnDamViewModel_0.TagPaddingMM * num / 304.8;
					double num51 = num32 * num / 304.8;
					double num52 = num33 * num / 304.8;
					List<H0RRT4PxtqwcZAI4RDXn> list16 = list14.OrderByDescending((H0RRT4PxtqwcZAI4RDXn x) => x.TargetV).ToList();
					for (int num53 = 0; num53 < list16.Count - 1; num53++)
					{
						if (list16[num53].Type == "stirrup" || list16[num53 + 1].Type == "stirrup")
						{
							double num54 = ((!(list16[num53].Type == "stirrup")) ? num51 : num52);
							double num55 = ((!(list16[num53 + 1].Type == "stirrup")) ? num51 : num52);
							double num56 = (num54 + num55) / 2.0 + num50;
							if (list16[num53].TargetV - list16[num53 + 1].TargetV < num56 * 0.9)
							{
								flag9 = true;
								break;
							}
						}
					}
				}
				try
				{
					CS_0024_003C_003E8__locals273.zuOPjicbpx7 = "F:\\00_HtCode\\log_new.txt";
					File.AppendAllText(CS_0024_003C_003E8__locals273.zuOPjicbpx7, $"      [SplitCheck] totalTags={list13.Count}, shouldSplit={flag9} (maxDevThreshold={num49 * 304.8:0.0}mm)\n");
				}
				catch
				{
				}
				string text4;
				if (flag9)
				{
					text4 = ((!(text3 == "right")) ? "right" : "left");
				}
				else
				{
					text4 = text3;
				}
				foreach (H0RRT4PxtqwcZAI4RDXn item18 in list13)
				{
					item18.ItemSide = ((!(item18.Type == "stirrup")) ? text3 : text4);
					item18.TagTypeId = vKRUEvrdIFT(document_0, item18, autoMcnDamViewModel_0);
				}
				foreach (H0RRT4PxtqwcZAI4RDXn item19 in list13)
				{
					if (item19.Type == "stirrup")
					{
						double num57 = CS_0024_003C_003E8__locals273.hClPjnyOCKd + 0.08202099737532809;
						double num58 = CS_0024_003C_003E8__locals273.q0XPjsS7rWv - 0.08202099737532809;
						BoundingBoxXYZ boundingBoxXYZ5 = ((Element)item19.Rebar).get_BoundingBox(CS_0024_003C_003E8__locals273.GDjPjLR9JFK);
						if (boundingBoxXYZ5 != null)
						{
							XYZ xYZ17 = boundingBoxXYZ5.Transform.OfPoint(boundingBoxXYZ5.Min);
							XYZ xYZ18 = boundingBoxXYZ5.Transform.OfPoint(boundingBoxXYZ5.Max);
							XYZ xYZ19 = xYZ17 - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
							XYZ xYZ20 = xYZ18 - CS_0024_003C_003E8__locals273.CM1Pmz2t9Te;
							num57 = Math.Min(xYZ19.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe), xYZ20.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe));
							num58 = Math.Max(xYZ19.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe), xYZ20.DotProduct(CS_0024_003C_003E8__locals273.vI7Pjejnefe));
						}
						double num59 = (((Element)item19.Rebar).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble() ?? (10.0 / 381.0)) / 2.0;
						if (!item19.IsHorizontalCLink)
						{
							item19.AnchorU = ((!(item19.ItemSide == "right")) ? (num57 + num59) : (num58 - num59));
						}
						else
						{
							item19.AnchorU = (CS_0024_003C_003E8__locals273.hClPjnyOCKd + CS_0024_003C_003E8__locals273.q0XPjsS7rWv) / 2.0;
						}
					}
				}
				List<H0RRT4PxtqwcZAI4RDXn> list17 = list13.Where((H0RRT4PxtqwcZAI4RDXn i) => i.ItemSide == "left").ToList();
				List<H0RRT4PxtqwcZAI4RDXn> list18 = list13.Where((H0RRT4PxtqwcZAI4RDXn i) => i.ItemSide == "right").ToList();
				CS_0024_003C_003E8__locals273.agNPmdWuX64(list17);
				CS_0024_003C_003E8__locals273.agNPmdWuX64(list18);
				double num60 = autoMcnDamViewModel_0.OuterTagGapMM / 304.8;
				rcOPjTQRjDq = autoMcnDamViewModel_0.OuterTagSpacingMM * num / 304.8;
				List<H0RRT4PxtqwcZAI4RDXn> list_5 = list17.Where((H0RRT4PxtqwcZAI4RDXn i) => i.Type == "main" && i.IsTopLayer).ToList();
				List<H0RRT4PxtqwcZAI4RDXn> list_6 = list17.Where((H0RRT4PxtqwcZAI4RDXn i) => i.Type == "main" && i.IsBottomLayer).ToList();
				List<H0RRT4PxtqwcZAI4RDXn> list_7 = list18.Where((H0RRT4PxtqwcZAI4RDXn i) => i.Type == "main" && i.IsTopLayer).ToList();
				List<H0RRT4PxtqwcZAI4RDXn> list_8 = list18.Where((H0RRT4PxtqwcZAI4RDXn i) => i.Type == "main" && i.IsBottomLayer).ToList();
				List<double> list19 = (from i in list13
					where i.Type == "stirrup"
					select i.V).ToList();
				double num61 = ((list19.Count <= 0) ? double.MinValue : list19.Max());
				double num62 = ((list19.Count <= 0) ? double.MaxValue : list19.Min());
				double double_4 = Math.Max(CS_0024_003C_003E8__locals273.UXtPjU6Rqvo + num60, num61 + num60);
				double double_5 = Math.Min(CS_0024_003C_003E8__locals273.XeLPjHrugHR - num60, num62 - num60);
				NIoUEwtlyO3(list_5, double_4, bool_0: true);
				NIoUEwtlyO3(list_6, double_5, bool_0: false);
				NIoUEwtlyO3(list_7, double_4, bool_0: true);
				NIoUEwtlyO3(list_8, double_5, bool_0: false);
				try
				{
					string path = "F:\\00_HtCode\\log_new.txt";
					File.AppendAllText(path, $"   [BeforeRelaxLeft] leftItems count={list17.Count}\n");
					foreach (H0RRT4PxtqwcZAI4RDXn item20 in list17)
					{
						File.AppendAllText(path, $"      -> ID={item20.Id.bqynAg4Pog4()}, Type={item20.Type}, V={item20.V * 304.8:0.0}, IdealV={item20.IdealV * 304.8:0.0}, TargetV={item20.TargetV * 304.8:0.0}\n");
					}
				}
				catch
				{
				}
				fuCUEcA9x7H(list17, num, num32, num33, autoMcnDamViewModel_0.TagPaddingMM, autoMcnDamViewModel_0.MaxDeviationMM);
				try
				{
					string path2 = "F:\\00_HtCode\\log_new.txt";
					File.AppendAllText(path2, $"   [AfterRelaxLeft] leftItems count={list17.Count}\n");
					foreach (H0RRT4PxtqwcZAI4RDXn item21 in list17)
					{
						File.AppendAllText(path2, $"      -> ID={item21.Id.bqynAg4Pog4()}, Type={item21.Type}, V={item21.V * 304.8:0.0}, IdealV={item21.IdealV * 304.8:0.0}, TargetV={item21.TargetV * 304.8:0.0}\n");
					}
				}
				catch
				{
				}
				fuCUEcA9x7H(list18, num, num32, num33, autoMcnDamViewModel_0.TagPaddingMM, autoMcnDamViewModel_0.MaxDeviationMM);
				List<H0RRT4PxtqwcZAI4RDXn> list20 = new List<H0RRT4PxtqwcZAI4RDXn>();
				list20.AddRange(list17);
				list20.AddRange(list18);
				using (List<H0RRT4PxtqwcZAI4RDXn>.Enumerator enumerator9 = list20.GetEnumerator())
				{
					while (enumerator9.MoveNext())
					{
						_003C_003Ec__DisplayClass5_0 DRhPjPQHgQ0 = CS_0024_003C_003E8__locals273;
						H0RRT4PxtqwcZAI4RDXn lDaPjZIsfEW = enumerator9.Current;
						string itemSide = lDaPjZIsfEW.ItemSide;
						double num63 = ((!(itemSide == "right")) ? (DRhPjPQHgQ0.hClPjnyOCKd - autoMcnDamViewModel_0.TagOffsetMM / 304.8) : (DRhPjPQHgQ0.q0XPjsS7rWv + autoMcnDamViewModel_0.TagOffsetMM / 304.8));
						XYZ xYZ21 = DRhPjPQHgQ0.CM1Pmz2t9Te + num63 * DRhPjPQHgQ0.vI7Pjejnefe + lDaPjZIsfEW.TargetV * DRhPjPQHgQ0.OUHPjlYo92o;
						if (!(lDaPjZIsfEW.Type == "stirrup"))
						{
							if (!(lDaPjZIsfEW.Type == "main") || (!autoMcnDamViewModel_0.IsCreateMainTag && lDaPjZIsfEW.IsOuterLayer) || (!autoMcnDamViewModel_0.IsCreateSideTag && !lDaPjZIsfEW.IsOuterLayer))
							{
								continue;
							}
							VVwJbePxkSmdvpQGUMfE vVwJbePxkSmdvpQGUMfE2 = lDaPjZIsfEW.Group;
							_ = vVwJbePxkSmdvpQGUMfE2.Bars[0].Diameter / 304.8;
							HashSet<ElementId> hashSet2 = new HashSet<ElementId>(vVwJbePxkSmdvpQGUMfE2.Bars.Select((IvefvEPx7INBHcaGr5tL b) => b.Id));
							List<XYZ> list21 = vVwJbePxkSmdvpQGUMfE2.Bars.Select((IvefvEPx7INBHcaGr5tL b) => b.Pt).ToList();
							double num64 = vVwJbePxkSmdvpQGUMfE2.Bars.Average((IvefvEPx7INBHcaGr5tL b) => b.U);
							List<XYZ> list22 = vVwJbePxkSmdvpQGUMfE2.Bars.Select((IvefvEPx7INBHcaGr5tL b) => DRhPjPQHgQ0.CM1Pmz2t9Te + b.U * DRhPjPQHgQ0.vI7Pjejnefe + lDaPjZIsfEW.TargetV * DRhPjPQHgQ0.OUHPjlYo92o).ToList();
							bool flag10 = false;
							int quantity = vVwJbePxkSmdvpQGUMfE2.Bars[0].Rebar.Quantity;
							if (autoMcnDamViewModel_0.SelectedMultiRebarTagType != null && hashSet2.Count == 1 && quantity > 1)
							{
								try
								{
									XYZ xyz_ = DRhPjPQHgQ0.CM1Pmz2t9Te + num64 * DRhPjPQHgQ0.vI7Pjejnefe + lDaPjZIsfEW.TargetV * DRhPjPQHgQ0.OUHPjlYo92o;
									flag10 = ggvUETIuqB4(document_0, DRhPjPQHgQ0.GDjPjLR9JFK, vVwJbePxkSmdvpQGUMfE2.Bars[0].Rebar, autoMcnDamViewModel_0.SelectedMultiRebarTagType.Element.Id, xYZ21, xyz_, DRhPjPQHgQ0.vI7Pjejnefe, out var _);
								}
								catch (Exception ex2)
								{
									Console.WriteLine("MRA that bai: " + ex2.Message + ". Fallback ve IndependentTag.");
								}
							}
							if (flag10)
							{
								continue;
							}
							if (lDaPjZIsfEW.TagTypeId == null || lDaPjZIsfEW.TagTypeId == ElementId.InvalidElementId)
							{
								Console.WriteLine("Bo qua tag thep chu vi TagTypeId khong hop le");
								continue;
							}
							try
							{
								Reference reference9 = vVwJbePxkSmdvpQGUMfE2.Bars[0].Ref ?? new Reference(vVwJbePxkSmdvpQGUMfE2.Bars[0].Rebar);
								IndependentTag independentTag = IndependentTag.Create(document_0, lDaPjZIsfEW.TagTypeId, DRhPjPQHgQ0.GDjPjLR9JFK.Id, reference9, addLeader: true, TagOrientation.Horizontal, xYZ21);
								if (independentTag == null)
								{
									continue;
								}
								independentTag.LeaderEndCondition = LeaderEndCondition.Free;
								independentTag.TagHeadPosition = xYZ21;
								List<Reference> list23 = new List<Reference>();
								if (vVwJbePxkSmdvpQGUMfE2.Bars.Count > 1)
								{
									for (int num65 = 1; num65 < vVwJbePxkSmdvpQGUMfE2.Bars.Count; num65++)
									{
										list23.Add(vVwJbePxkSmdvpQGUMfE2.Bars[num65].Ref ?? new Reference(vVwJbePxkSmdvpQGUMfE2.Bars[num65].Rebar));
									}
									if (list23.Count > 0)
									{
										independentTag.AddReferences(list23);
									}
								}
								document_0.Regenerate();
								IList<Reference> list24 = T0iUER4Egdq(independentTag);
								if (list24.Count == 0)
								{
									List<Reference> list25 = new List<Reference>();
									list25.Add(reference9);
									list25.AddRange(list23);
									list24 = list25;
								}
								for (int num66 = 0; num66 < Math.Min(list24.Count, vVwJbePxkSmdvpQGUMfE2.Bars.Count); num66++)
								{
									try
									{
										independentTag.SetLeaderEnd(list24[num66], list21[num66]);
										independentTag.SetLeaderElbow(list24[num66], list22[num66]);
									}
									catch (Exception ex3)
									{
										Console.WriteLine($"Loi set elbow/end cho bar index {num66}: {ex3.Message}");
									}
								}
							}
							catch (Exception ex4)
							{
								Console.WriteLine("Loi fallback tag: " + ex4.Message);
							}
							continue;
						}
						try
						{
							File.AppendAllText(DRhPjPQHgQ0.zuOPjicbpx7, $"Dang tag thep dai ID={lDaPjZIsfEW.Id.bqynAg4Pog4()}: SelectedStirrupTag={autoMcnDamViewModel_0.IsCreateStirrupTag}\n");
						}
						catch
						{
						}
						if (!autoMcnDamViewModel_0.IsCreateStirrupTag)
						{
							continue;
						}
						double num67 = (((Element)lDaPjZIsfEW.Rebar).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble() ?? (10.0 / 381.0)) / 2.0;
						double num68 = lDaPjZIsfEW.StirrupMaxV - num67;
						double num69 = lDaPjZIsfEW.StirrupMinV + num67;
						double num70 = 0.0;
						if (!(itemSide == "right") || !(lDaPjZIsfEW.RightVerticalU > -999000.0))
						{
							if (!(itemSide == "left") || !(lDaPjZIsfEW.LeftVerticalU > -999000.0))
							{
								double num71 = lDaPjZIsfEW.CenterU - lDaPjZIsfEW.StirrupWidth / 2.0;
								double num72 = lDaPjZIsfEW.CenterU + lDaPjZIsfEW.StirrupWidth / 2.0;
								num70 = ((!(itemSide == "right")) ? (num71 + num67) : (num72 - num67));
							}
							else
							{
								num70 = lDaPjZIsfEW.LeftVerticalU;
							}
						}
						else
						{
							num70 = lDaPjZIsfEW.RightVerticalU;
						}
						lDaPjZIsfEW.AnchorU = num70;
						double num73 = lDaPjZIsfEW.TargetV;
						double num74 = lDaPjZIsfEW.AnchorU;
						double targetV = lDaPjZIsfEW.TargetV;
						double num75 = ((Element)lDaPjZIsfEW.Rebar).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER)?.AsDouble() ?? (5.0 / 254.0);
						double num76 = 1.5 * num75;
						double num77 = ((!(itemSide == "right")) ? (lDaPjZIsfEW.AnchorU - num76) : (lDaPjZIsfEW.AnchorU + num76));
						if (!lDaPjZIsfEW.IsHorizontalCLink || !(lDaPjZIsfEW.MainHorizontalV > -999000.0))
						{
							if (!lDaPjZIsfEW.IsVerticalCLink)
							{
								double num78 = 25.0 / 381.0;
								double num79 = num69 + num78;
								double num80 = num68 - num78;
								if (!(num73 >= num79))
								{
									num73 = num79;
								}
								if (!(num73 <= num80))
								{
									num73 = num80;
								}
								targetV = lDaPjZIsfEW.TargetV;
							}
							else
							{
								double num81 = 25.0 / 381.0;
								double num82 = num69 + num81;
								double num83 = num68 - num81;
								num73 = lDaPjZIsfEW.TargetV;
								if (!(num73 >= num82))
								{
									num73 = num82;
								}
								if (!(num73 <= num83))
								{
									num73 = num83;
								}
								num74 = ((!(lDaPjZIsfEW.MainVerticalU <= -999000.0)) ? lDaPjZIsfEW.MainVerticalU : lDaPjZIsfEW.CenterU);
								targetV = lDaPjZIsfEW.TargetV;
							}
						}
						else
						{
							num73 = lDaPjZIsfEW.MainHorizontalV;
							num74 = lDaPjZIsfEW.CenterU;
							num77 = num74;
							double num84 = 0.09842519685039369;
							if (!(Math.Abs(lDaPjZIsfEW.TargetV - num73) >= num84))
							{
								lDaPjZIsfEW.TargetV = ((lDaPjZIsfEW.TargetV < num73) ? (num73 - num84) : (num73 + num84));
							}
							targetV = lDaPjZIsfEW.TargetV;
						}
						xYZ21 = DRhPjPQHgQ0.CM1Pmz2t9Te + num63 * DRhPjPQHgQ0.vI7Pjejnefe + lDaPjZIsfEW.TargetV * DRhPjPQHgQ0.OUHPjlYo92o;
						XYZ xYZ22 = DRhPjPQHgQ0.CM1Pmz2t9Te + num74 * DRhPjPQHgQ0.vI7Pjejnefe + num73 * DRhPjPQHgQ0.OUHPjlYo92o + lDaPjZIsfEW.StirrupW * DRhPjPQHgQ0.ylMPjVy7aEb;
						XYZ xYZ23 = DRhPjPQHgQ0.CM1Pmz2t9Te + num77 * DRhPjPQHgQ0.vI7Pjejnefe + targetV * DRhPjPQHgQ0.OUHPjlYo92o;
						Reference reference10 = null;
						string text5 = "";
						bool flag11 = false;
						if (string.IsNullOrEmpty(lDaPjZIsfEW.LeftVerticalRef) || string.IsNullOrEmpty(lDaPjZIsfEW.RightVerticalRef))
						{
							if (string.IsNullOrEmpty(lDaPjZIsfEW.MainVerticalRef))
							{
								if (lDaPjZIsfEW.IsHorizontalCLink && !string.IsNullOrEmpty(lDaPjZIsfEW.MainHorizontalRef))
								{
									text5 = lDaPjZIsfEW.MainHorizontalRef;
								}
							}
							else
							{
								text5 = lDaPjZIsfEW.MainVerticalRef;
							}
						}
						else
						{
							text5 = ((!(itemSide == "right")) ? lDaPjZIsfEW.LeftVerticalRef : lDaPjZIsfEW.RightVerticalRef);
						}
						if (!string.IsNullOrEmpty(text5))
						{
							try
							{
								reference10 = Reference.ParseFromStableRepresentation(document_0, text5);
								flag11 = true;
							}
							catch
							{
							}
						}
						if (reference10 == null)
						{
							try
							{
								IList<Subelement> subelements = lDaPjZIsfEW.Rebar.GetSubelements();
								if (subelements != null && subelements.Count > 0)
								{
									reference10 = subelements[0].GetReference();
									flag11 = true;
								}
							}
							catch
							{
							}
							if (reference10 == null)
							{
								reference10 = new Reference(lDaPjZIsfEW.Rebar);
								flag11 = false;
							}
						}
						try
						{
							File.AppendAllText(DRhPjPQHgQ0.zuOPjicbpx7, $"   -> tagHead3d={xYZ21}, end3d={xYZ22}, elbow3d={xYZ23}\n");
							File.AppendAllText(DRhPjPQHgQ0.zuOPjicbpx7, $"   -> TagTypeId={lDaPjZIsfEW.TagTypeId?.bqynAg4Pog4()}, refStr={text5}\n");
						}
						catch
						{
						}
						if (lDaPjZIsfEW.TagTypeId == null || lDaPjZIsfEW.TagTypeId == ElementId.InvalidElementId)
						{
							try
							{
								File.AppendAllText(DRhPjPQHgQ0.zuOPjicbpx7, "   -> Bo qua tag: TagTypeId khong hop le.\n");
							}
							catch
							{
							}
							Console.WriteLine("Bo qua tag thep dai vi TagTypeId khong hop le");
							continue;
						}
						try
						{
							if (lDaPjZIsfEW.Rebar != null)
							{
								lDaPjZIsfEW.Rebar.SetUnobscuredInView(DRhPjPQHgQ0.GDjPjLR9JFK, unobscured: true);
							}
						}
						catch
						{
						}
						try
						{
							IndependentTag independentTag2 = null;
							Reference reference11 = null;
							bool flag12 = false;
							if (!lDaPjZIsfEW.IsHorizontalCLink)
							{
								if (lDaPjZIsfEW.IsVerticalCLink && !string.IsNullOrEmpty(lDaPjZIsfEW.MainVerticalRef))
								{
									try
									{
										reference11 = Reference.ParseFromStableRepresentation(document_0, lDaPjZIsfEW.MainVerticalRef);
										flag12 = true;
									}
									catch
									{
									}
								}
							}
							else if (!string.IsNullOrEmpty(lDaPjZIsfEW.MainHorizontalRef))
							{
								try
								{
									reference11 = Reference.ParseFromStableRepresentation(document_0, lDaPjZIsfEW.MainHorizontalRef);
									flag12 = true;
								}
								catch
								{
								}
							}
							if (reference11 == null)
							{
								reference11 = reference10;
								flag12 = flag11;
							}
							if (reference11 == null || reference11.ElementId == lDaPjZIsfEW.Rebar.Id)
							{
								try
								{
									int numberOfBarPositions = lDaPjZIsfEW.Rebar.NumberOfBarPositions;
									int num85 = 0;
									double num86 = double.MaxValue;
									for (int num87 = 0; num87 < numberOfBarPositions; num87++)
									{
										try
										{
											IList<Curve> centerlineCurves = lDaPjZIsfEW.Rebar.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, num87);
											if (centerlineCurves != null && centerlineCurves.Count > 0)
											{
												double num88 = Math.Abs((centerlineCurves[0].Evaluate(0.5, normalized: true) - DRhPjPQHgQ0.CM1Pmz2t9Te).DotProduct(DRhPjPQHgQ0.ylMPjVy7aEb));
												if (num88 < num86)
												{
													num86 = num88;
													num85 = num87;
												}
											}
										}
										catch
										{
										}
									}
									Reference reference12 = null;
									try
									{
										IList<Subelement> subelements2 = lDaPjZIsfEW.Rebar.GetSubelements();
										if (subelements2 != null && subelements2.Count > 0)
										{
											int index = ((num85 >= 0 && num85 < subelements2.Count) ? num85 : 0);
											reference12 = subelements2[index].GetReference();
										}
									}
									catch
									{
									}
									if (reference12 == null)
									{
										MethodInfo method = lDaPjZIsfEW.Rebar.GetType().GetMethod("GetReferenceToSingleBar", new Type[1] { typeof(int) });
										if (method != null)
										{
											reference12 = method.Invoke(lDaPjZIsfEW.Rebar, new object[1] { num85 }) as Reference;
										}
									}
									if (reference12 != null)
									{
										reference11 = reference12;
										flag12 = true;
									}
								}
								catch
								{
								}
							}
							if (reference11 == null)
							{
								reference11 = new Reference(lDaPjZIsfEW.Rebar);
								flag12 = false;
							}
							try
							{
								independentTag2 = IndependentTag.Create(document_0, lDaPjZIsfEW.TagTypeId, DRhPjPQHgQ0.GDjPjLR9JFK.Id, reference11, addLeader: true, TagOrientation.Horizontal, xYZ21);
							}
							catch (Exception ex5)
							{
								try
								{
									File.AppendAllText(DRhPjPQHgQ0.zuOPjicbpx7, "   -> Loi tag voi taggedRef: " + ex5.Message + ". Fallback element reference.\n");
								}
								catch
								{
								}
								reference11 = new Reference(lDaPjZIsfEW.Rebar);
								flag12 = false;
								independentTag2 = IndependentTag.Create(document_0, lDaPjZIsfEW.TagTypeId, DRhPjPQHgQ0.GDjPjLR9JFK.Id, reference11, addLeader: true, TagOrientation.Horizontal, xYZ21);
							}
							if (independentTag2 == null)
							{
								try
								{
									File.AppendAllText(DRhPjPQHgQ0.zuOPjicbpx7, "   -> Tao tag THAT BAI (tag null)\n");
								}
								catch
								{
								}
								continue;
							}
							if (!flag12)
							{
								independentTag2.LeaderEndCondition = LeaderEndCondition.Attached;
							}
							else
							{
								independentTag2.LeaderEndCondition = LeaderEndCondition.Free;
							}
							independentTag2.TagHeadPosition = xYZ21;
							document_0.Regenerate();
							IList<Reference> list26 = T0iUER4Egdq(independentTag2);
							Reference referenceTagged = ((list26.Count <= 0) ? reference11 : list26[0]);
							if (independentTag2.LeaderEndCondition == LeaderEndCondition.Free)
							{
								independentTag2.SetLeaderEnd(referenceTagged, xYZ22);
							}
							independentTag2.SetLeaderElbow(referenceTagged, xYZ23);
							try
							{
								File.AppendAllText(DRhPjPQHgQ0.zuOPjicbpx7, $"   -> Tao tag SUCCESS, ID={independentTag2.Id.bqynAg4Pog4()}\n");
							}
							catch
							{
							}
						}
						catch (Exception ex6)
						{
							try
							{
								File.AppendAllText(DRhPjPQHgQ0.zuOPjicbpx7, $"   -> Loi khi tao tag stirrup: {ex6.Message}\n{ex6.StackTrace}\n");
							}
							catch
							{
							}
							Console.WriteLine("Loi tag thep dai: " + ex6.Message);
						}
					}
				}
				if (autoMcnDamViewModel_0.IsCreateDim && autoMcnDamViewModel_0.SelectedDimensionType != null)
				{
					double num89 = ((!list13.Any((H0RRT4PxtqwcZAI4RDXn i) => i.ItemSide == "left")) ? CS_0024_003C_003E8__locals273.hClPjnyOCKd : (CS_0024_003C_003E8__locals273.hClPjnyOCKd - autoMcnDamViewModel_0.TagOffsetMM / 304.8)) - autoMcnDamViewModel_0.DimTagOffsetMM * num / 304.8;
					List<H0RRT4PxtqwcZAI4RDXn> list27 = list13.Where((H0RRT4PxtqwcZAI4RDXn i) => i.Type == "main" && i.IsBottomLayer).ToList();
					double num90 = CS_0024_003C_003E8__locals273.XeLPjHrugHR;
					if (list27.Count > 0)
					{
						num90 = list27.Min((H0RRT4PxtqwcZAI4RDXn t) => t.TargetV);
					}
					double num91 = ((list27.Count <= 0) ? (CS_0024_003C_003E8__locals273.XeLPjHrugHR - 7.5 * num / 304.8) : (num90 - autoMcnDamViewModel_0.DimTagOffsetMM * num / 304.8));
					try
					{
						XYZ endpoint = CS_0024_003C_003E8__locals273.CM1Pmz2t9Te + (CS_0024_003C_003E8__locals273.hClPjnyOCKd - 125.0 / 762.0) * CS_0024_003C_003E8__locals273.vI7Pjejnefe + num91 * CS_0024_003C_003E8__locals273.OUHPjlYo92o;
						XYZ endpoint2 = CS_0024_003C_003E8__locals273.CM1Pmz2t9Te + (CS_0024_003C_003E8__locals273.q0XPjsS7rWv + 125.0 / 762.0) * CS_0024_003C_003E8__locals273.vI7Pjejnefe + num91 * CS_0024_003C_003E8__locals273.OUHPjlYo92o;
						Line line_ = Line.CreateBound(endpoint, endpoint2);
						List<Tuple<Reference, Reference>> list28 = new List<Tuple<Reference, Reference>>();
						if (reference3 != null && reference4 != null)
						{
							list28.Add(new Tuple<Reference, Reference>(i6vUEHXiF8W(document_0, CS_0024_003C_003E8__locals273.TVxPjCiPkYP, reference3) ?? reference3, i6vUEHXiF8W(document_0, CS_0024_003C_003E8__locals273.TVxPjCiPkYP, reference4) ?? reference4));
							list28.Add(new Tuple<Reference, Reference>(reference3, reference4));
						}
						if (CS_0024_003C_003E8__locals273.TVxPjCiPkYP is FamilyInstance familyInstance)
						{
							try
							{
								IList<Reference> references = familyInstance.GetReferences(FamilyInstanceReferenceType.Left);
								IList<Reference> references2 = familyInstance.GetReferences(FamilyInstanceReferenceType.Right);
								if (references != null && references.Count > 0 && references2 != null && references2.Count > 0)
								{
									list28.Add(new Tuple<Reference, Reference>(references[0], references2[0]));
								}
							}
							catch
							{
							}
						}
						View view_1 = CS_0024_003C_003E8__locals273.GDjPjLR9JFK;
						ElementDisplayItem<DimensionType> selectedDimensionType = autoMcnDamViewModel_0.SelectedDimensionType;
						object obj38;
						if (selectedDimensionType != null)
						{
							DimensionType element3 = selectedDimensionType.Element;
							if (element3 != null)
							{
								obj38 = element3.Id;
								if (obj38 != null)
								{
									goto IL_40c4;
								}
							}
							else
							{
								obj38 = null;
							}
						}
						else
						{
							obj38 = null;
						}
						obj38 = ElementId.InvalidElementId;
						goto IL_40c4;
						IL_40c4:
						OC7UEU23x5G(document_0, view_1, line_, (ElementId)obj38, list28);
					}
					catch (Exception ex7)
					{
						Console.WriteLine("Loi tao dim ngang: " + ex7.Message);
					}
					try
					{
						XYZ endpoint3 = CS_0024_003C_003E8__locals273.CM1Pmz2t9Te + num89 * CS_0024_003C_003E8__locals273.vI7Pjejnefe + (CS_0024_003C_003E8__locals273.XeLPjHrugHR - 125.0 / 762.0) * CS_0024_003C_003E8__locals273.OUHPjlYo92o;
						XYZ endpoint4 = CS_0024_003C_003E8__locals273.CM1Pmz2t9Te + num89 * CS_0024_003C_003E8__locals273.vI7Pjejnefe + (CS_0024_003C_003E8__locals273.UXtPjU6Rqvo + 125.0 / 762.0) * CS_0024_003C_003E8__locals273.OUHPjlYo92o;
						Line line_2 = Line.CreateBound(endpoint3, endpoint4);
						List<Tuple<Reference, Reference>> list29 = new List<Tuple<Reference, Reference>>();
						if (reference != null && reference2 != null)
						{
							list29.Add(new Tuple<Reference, Reference>(i6vUEHXiF8W(document_0, CS_0024_003C_003E8__locals273.TVxPjCiPkYP, reference) ?? reference, i6vUEHXiF8W(document_0, CS_0024_003C_003E8__locals273.TVxPjCiPkYP, reference2) ?? reference2));
							list29.Add(new Tuple<Reference, Reference>(reference, reference2));
						}
						if (CS_0024_003C_003E8__locals273.TVxPjCiPkYP is FamilyInstance familyInstance2)
						{
							try
							{
								IList<Reference> references3 = familyInstance2.GetReferences(FamilyInstanceReferenceType.Bottom);
								IList<Reference> references4 = familyInstance2.GetReferences(FamilyInstanceReferenceType.Top);
								if (references3 != null && references3.Count > 0 && references4 != null && references4.Count > 0)
								{
									list29.Add(new Tuple<Reference, Reference>(references3[0], references4[0]));
								}
							}
							catch
							{
							}
						}
						View view_2 = CS_0024_003C_003E8__locals273.GDjPjLR9JFK;
						ElementDisplayItem<DimensionType> selectedDimensionType2 = autoMcnDamViewModel_0.SelectedDimensionType;
						object obj40;
						if (selectedDimensionType2 != null)
						{
							DimensionType element4 = selectedDimensionType2.Element;
							if (element4 != null)
							{
								obj40 = element4.Id;
								if (obj40 != null)
								{
									goto IL_4298;
								}
							}
							else
							{
								obj40 = null;
							}
						}
						else
						{
							obj40 = null;
						}
						obj40 = ElementId.InvalidElementId;
						goto IL_4298;
						IL_4298:
						OC7UEU23x5G(document_0, view_2, line_2, (ElementId)obj40, list29);
					}
					catch (Exception ex8)
					{
						Console.WriteLine("Loi tao dim doc: " + ex8.Message);
					}
					if (autoMcnDamViewModel_0.IsCreateSpotElevation && autoMcnDamViewModel_0.SelectedSpotElevationType != null)
					{
						try
						{
							double num92 = num89 + 0.08202099737532809;
							XYZ xYZ24 = CS_0024_003C_003E8__locals273.CM1Pmz2t9Te + num92 * CS_0024_003C_003E8__locals273.vI7Pjejnefe + CS_0024_003C_003E8__locals273.UXtPjU6Rqvo * CS_0024_003C_003E8__locals273.OUHPjlYo92o;
							XYZ endpoint5 = xYZ24 - CS_0024_003C_003E8__locals273.vI7Pjejnefe * 0.08202099737532809;
							XYZ endpoint6 = xYZ24 + CS_0024_003C_003E8__locals273.vI7Pjejnefe * 0.08202099737532809;
							Line geometryCurve = Line.CreateBound(endpoint5, endpoint6);
							DetailCurve detailCurve = document_0.Create.NewDetailCurve(CS_0024_003C_003E8__locals273.GDjPjLR9JFK, geometryCurve);
							GraphicsStyle graphicsStyle = new FilteredElementCollector(document_0).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle s) => s.Name == "<Invisible lines>");
							if (graphicsStyle != null)
							{
								detailCurve.LineStyle = graphicsStyle;
							}
							document_0.Regenerate();
							double num93 = 250.0 / 381.0;
							XYZ xYZ25 = xYZ24;
							XYZ origin = xYZ25 + CS_0024_003C_003E8__locals273.OUHPjlYo92o * num93;
							XYZ bend = xYZ25 + CS_0024_003C_003E8__locals273.OUHPjlYo92o * (125.0 / 381.0);
							document_0.Create.NewSpotElevation(CS_0024_003C_003E8__locals273.GDjPjLR9JFK, detailCurve.GeometryCurve.Reference, origin, bend, xYZ25, xYZ25, hasLeader: false)?.ChangeTypeId(autoMcnDamViewModel_0.SelectedSpotElevationType.Element.Id);
						}
						catch (Exception ex9)
						{
							Console.WriteLine("Loi tao Spot Elevation: " + ex9.Message);
						}
					}
				}
				if (autoMcnDamViewModel_0.IsCreateBreakLine && autoMcnDamViewModel_0.SelectedBreakLineType != null)
				{
					FamilySymbol element5 = autoMcnDamViewModel_0.SelectedBreakLineType.Element;
					if (!element5.IsActive)
					{
						element5.Activate();
					}
					if (flag2)
					{
						try
						{
							double num94 = CS_0024_003C_003E8__locals273.hClPjnyOCKd - autoMcnDamViewModel_0.BreakLineOffsetMM / 304.8;
							double num95 = num22 - num23 / 2.0;
							XYZ xYZ26 = CS_0024_003C_003E8__locals273.CM1Pmz2t9Te + num94 * CS_0024_003C_003E8__locals273.vI7Pjejnefe + num95 * CS_0024_003C_003E8__locals273.OUHPjlYo92o;
							FamilyPlacementType familyPlacementType = element5.Family.FamilyPlacementType;
							FamilyInstance familyInstance3 = null;
							if (familyPlacementType != FamilyPlacementType.CurveBasedDetail)
							{
								familyInstance3 = document_0.Create.NewFamilyInstance(xYZ26, element5, CS_0024_003C_003E8__locals273.GDjPjLR9JFK);
							}
							else
							{
								XYZ endpoint7 = xYZ26 - CS_0024_003C_003E8__locals273.OUHPjlYo92o * (num23 / 2.0);
								XYZ endpoint8 = xYZ26 + CS_0024_003C_003E8__locals273.OUHPjlYo92o * (num23 / 2.0);
								Line line = Line.CreateBound(endpoint7, endpoint8);
								familyInstance3 = document_0.Create.NewFamilyInstance(line, element5, CS_0024_003C_003E8__locals273.GDjPjLR9JFK);
							}
							if (familyInstance3 != null)
							{
								Line axis = Line.CreateBound(xYZ26, xYZ26 + CS_0024_003C_003E8__locals273.ylMPjVy7aEb);
								ElementTransformUtils.RotateElement(document_0, familyInstance3.Id, axis, Math.PI);
								Parameter parameter3 = familyInstance3.LookupParameter("Depth");
								if (parameter3 != null && !parameter3.IsReadOnly)
								{
									parameter3.Set(num23);
								}
							}
						}
						catch (Exception ex10)
						{
							Console.WriteLine("Loi dat break line trai: " + ex10.Message);
						}
					}
					if (flag3)
					{
						try
						{
							double num96 = CS_0024_003C_003E8__locals273.q0XPjsS7rWv + autoMcnDamViewModel_0.BreakLineOffsetMM / 304.8;
							double num97 = num24 - num25 / 2.0;
							XYZ xYZ27 = CS_0024_003C_003E8__locals273.CM1Pmz2t9Te + num96 * CS_0024_003C_003E8__locals273.vI7Pjejnefe + num97 * CS_0024_003C_003E8__locals273.OUHPjlYo92o;
							FamilyPlacementType familyPlacementType2 = element5.Family.FamilyPlacementType;
							FamilyInstance familyInstance4 = null;
							if (familyPlacementType2 != FamilyPlacementType.CurveBasedDetail)
							{
								familyInstance4 = document_0.Create.NewFamilyInstance(xYZ27, element5, CS_0024_003C_003E8__locals273.GDjPjLR9JFK);
							}
							else
							{
								XYZ endpoint9 = xYZ27 - CS_0024_003C_003E8__locals273.OUHPjlYo92o * (num25 / 2.0);
								XYZ endpoint10 = xYZ27 + CS_0024_003C_003E8__locals273.OUHPjlYo92o * (num25 / 2.0);
								Line line2 = Line.CreateBound(endpoint9, endpoint10);
								familyInstance4 = document_0.Create.NewFamilyInstance(line2, element5, CS_0024_003C_003E8__locals273.GDjPjLR9JFK);
							}
							if (familyInstance4 != null)
							{
								Parameter parameter4 = familyInstance4.LookupParameter("Depth");
								if (parameter4 != null && !parameter4.IsReadOnly)
								{
									parameter4.Set(num25);
								}
							}
						}
						catch (Exception ex11)
						{
							Console.WriteLine("Loi dat break line phai: " + ex11.Message);
						}
					}
				}
				return true;
			}
			return false;
		}
		return false;
		void NIoUEwtlyO3(List<H0RRT4PxtqwcZAI4RDXn> list30, double num101, bool bool_0)
		{
			if (list30.Count != 0)
			{
				int num98 = list30.Count - 1;
				for (int num99 = num98; num99 >= 0; num99--)
				{
					double num100 = (double)(num98 - num99) * rcOPjTQRjDq;
					list30[num99].V = ((!bool_0) ? (num101 - num100) : (num101 + num100));
					list30[num99].TargetV = list30[num99].V;
					list30[num99].IdealV = list30[num99].V;
				}
			}
		}
		void lCfUEhCwwIn(List<H0RRT4PxtqwcZAI4RDXn> list30, double num101, bool bool_0)
		{
			if (list30.Count != 0)
			{
				int num98 = list30.Count - 1;
				for (int num99 = num98; num99 >= 0; num99--)
				{
					double num100 = (double)(num98 - num99) * PDBPjcfsLP6;
					list30[num99].V = ((!bool_0) ? (num101 - num100) : (num101 + num100));
					list30[num99].TargetV = list30[num99].V;
					list30[num99].IdealV = list30[num99].V;
				}
			}
		}
	}

	private Reference i6vUEHXiF8W(Document document_0, Element element_0, Reference reference_0)
	{
		if (document_0 == null || element_0 == null || reference_0 == null)
		{
			return reference_0;
		}
		try
		{
			string text = reference_0.ConvertToStableRepresentation(document_0);
			if (!string.IsNullOrEmpty(text))
			{
				if (!text.StartsWith(element_0.UniqueId, StringComparison.OrdinalIgnoreCase))
				{
					string representation = element_0.UniqueId + ":0:INSTANCE:" + text;
					return Reference.ParseFromStableRepresentation(document_0, representation);
				}
				return reference_0;
			}
			return reference_0;
		}
		catch
		{
			return reference_0;
		}
	}

	private bool OC7UEU23x5G(Document document_0, View view_0, Line line_0, ElementId elementId_0, List<Tuple<Reference, Reference>> list_0)
	{
		if (document_0 == null || view_0 == null || line_0 == null || list_0 == null)
		{
			return false;
		}
		DimensionType dimensionType = ((elementId_0 != null && elementId_0 != ElementId.InvalidElementId) ? (document_0.GetElement(elementId_0) as DimensionType) : null);
		foreach (Tuple<Reference, Reference> item in list_0)
		{
			if (item == null || item.Item1 == null || item.Item2 == null)
			{
				continue;
			}
			try
			{
				ReferenceArray referenceArray = new ReferenceArray();
				referenceArray.Append(item.Item1);
				referenceArray.Append(item.Item2);
				Dimension dimension = ((dimensionType == null) ? document_0.Create.NewDimension(view_0, line_0, referenceArray) : document_0.Create.NewDimension(view_0, line_0, referenceArray, dimensionType));
				if (dimension == null)
				{
					continue;
				}
				if (dimensionType != null && dimension.GetTypeId() != dimensionType.Id)
				{
					try
					{
						dimension.ChangeTypeId(dimensionType.Id);
					}
					catch
					{
					}
				}
				if (dimension.Value.HasValue && dimension.Value.Value <= 0.0001)
				{
					try
					{
						document_0.Delete(dimension.Id);
					}
					catch
					{
					}
					continue;
				}
				return true;
			}
			catch
			{
			}
		}
		return false;
	}

	private Element mIXUELBqJt9(Document document_0, View view_0, List<Element> list_0)
	{
		try
		{
			BoundingBoxXYZ cropBox = view_0.CropBox;
			if (cropBox == null || !view_0.CropBoxActive)
			{
				return null;
			}
			XYZ Su7PjBMcL9d = view_0.Origin;
			XYZ KJcPjGIFMAw = view_0.ViewDirection;
			XYZ upDirection = view_0.UpDirection;
			XYZ rightDirection = view_0.RightDirection;
			double x = cropBox.Min.X;
			double x2 = cropBox.Max.X;
			double y = cropBox.Min.Y;
			double y2 = cropBox.Max.Y;
			BoundingBoxXYZ boundingBoxXYZ = pklUE91GZQJ(x - 125.0 / 381.0, x2 + 125.0 / 381.0, y - 125.0 / 381.0, y2 + 125.0 / 381.0, -1.6404199475065617, 1.6404199475065617, Su7PjBMcL9d, rightDirection, upDirection, KJcPjGIFMAw);
			ICollection<ElementId> collection = new FilteredElementCollector(document_0, view_0.Id).WherePasses(new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min, boundingBoxXYZ.Max))).ToElementIds();
			HashSet<ElementId> nshPjvNpfSW = new HashSet<ElementId>(collection);
			List<FamilyInstance> collection2 = (from FamilyInstance fi in new FilteredElementCollector(document_0, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType()
				where nshPjvNpfSW.Contains(fi.Id)
				select fi).ToList();
			List<FamilyInstance> collection3 = (from FamilyInstance fi in new FilteredElementCollector(document_0, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType()
				where nshPjvNpfSW.Contains(fi.Id)
				select fi).ToList();
			List<Element> list = new List<Element>();
			list.AddRange(collection2);
			list.AddRange(collection3);
			Element result = null;
			double num = -1.0;
			foreach (Element c in list)
			{
				List<PlanarFace> list2 = BwwUECNWiKh(c);
				bool flag = false;
				if (c is FamilyInstance { Location: LocationCurve { Curve: Line curve } } && Math.Abs(curve.Direction.Normalize().DotProduct(KJcPjGIFMAw)) > 0.95)
				{
					flag = true;
				}
				int num2 = 0;
				if (list2.Count > 0)
				{
					num2 = Enumerable.Count(list2, (PlanarFace f) => gwHUEewueml(f, Su7PjBMcL9d, KJcPjGIFMAw));
				}
				if (list2.Count != 0 || flag)
				{
					List<Rebar> list3 = (from Rebar r in new FilteredElementCollector(document_0, view_0.Id).OfClass(typeof(Rebar))
						where r.GetHostId() == c.Id
						select r).ToList();
					double num3 = (((num2 > 0) | flag) ? 1000 : 0) + list3.Count;
					if (num3 > num)
					{
						num = num3;
						result = c;
					}
				}
			}
			return result;
		}
		catch
		{
			return null;
		}
	}

	private List<PlanarFace> BwwUECNWiKh(Element element_0)
	{
		List<PlanarFace> list = new List<PlanarFace>();
		Options options = new Options();
		options.ComputeReferences = true;
		options.DetailLevel = ViewDetailLevel.Fine;
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (geometryElement != null)
		{
			QetUEiABMCQ(geometryElement, list);
		}
		return list;
	}

	private void QetUEiABMCQ(GeometryObject geometryObject_0, List<PlanarFace> list_0)
	{
		if (!(geometryObject_0 is GeometryElement geometryElement))
		{
			if (!(geometryObject_0 is GeometryInstance geometryInstance))
			{
				if (!(geometryObject_0 is Solid { Volume: >1E-06 } solid))
				{
					return;
				}
				{
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace item)
						{
							list_0.Add(item);
						}
					}
					return;
				}
			}
			GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
			if (!(instanceGeometry != null))
			{
				return;
			}
			{
				foreach (GeometryObject item2 in instanceGeometry)
				{
					QetUEiABMCQ(item2, list_0);
				}
				return;
			}
		}
		foreach (GeometryObject item3 in geometryElement)
		{
			QetUEiABMCQ(item3, list_0);
		}
	}

	private bool gwHUEewueml(Face face_0, XYZ xyz_0, XYZ xyz_1)
	{
		EdgeArrayArray edgeLoops = face_0.EdgeLoops;
		if (edgeLoops == null)
		{
			return false;
		}
		double num = double.MaxValue;
		double num2 = double.MinValue;
		foreach (EdgeArray item in edgeLoops)
		{
			foreach (Edge item2 in item)
			{
				XYZ xYZ = item2.Evaluate(0.0);
				XYZ xYZ2 = item2.Evaluate(1.0);
				double val = (xYZ - xyz_0).DotProduct(xyz_1);
				double val2 = (xYZ2 - xyz_0).DotProduct(xyz_1);
				num = Math.Min(num, Math.Min(val, val2));
				num2 = Math.Max(num2, Math.Max(val, val2));
			}
		}
		double num3 = 125.0 / 762.0;
		if (num > num3)
		{
			return false;
		}
		return num2 >= 0.0 - num3;
	}

	private bool hVBUEl3nuZ5(Element element_0)
	{
		if (element_0.Category == null)
		{
			return false;
		}
		switch (element_0.Category.Id.bqynAg4Pog4())
		{
		default:
			return false;
		case -2001300:
		{
			string text = element_0.Name.ToLower();
			if (text.Contains("pile") || text.Contains("cap") || text.Contains("cọc") || text.Contains("đài"))
			{
				return false;
			}
			return true;
		}
		case -2000032:
			return true;
		}
	}

	private double I0QUEMN6nCC(Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_FLOOR_CORE_THICKNESS);
		if (parameter == null || !parameter.HasValue)
		{
			parameter = element_0.get_Parameter(BuiltInParameter.FLOOR_ATTR_DEFAULT_THICKNESS_PARAM);
		}
		if (parameter != null && parameter.HasValue)
		{
			return parameter.AsDouble();
		}
		ElementId typeId = element_0.GetTypeId();
		if (typeId != ElementId.InvalidElementId && element_0.Document.GetElement(typeId) is FloorType floorType)
		{
			CompoundStructure compoundStructure = floorType.GetCompoundStructure();
			if (compoundStructure != null)
			{
				return compoundStructure.GetWidth();
			}
		}
		return 0.39370078740157477;
	}

	private BoundingBoxXYZ pklUE91GZQJ(double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		List<XYZ> list = new List<XYZ>();
		double[] array = new double[2] { double_0, double_1 };
		double[] array2 = new double[2] { double_2, double_3 };
		double[] array3 = new double[2] { double_4, double_5 };
		double[] array4 = array;
		foreach (double num in array4)
		{
			double[] array5 = array2;
			foreach (double num2 in array5)
			{
				double[] array6 = array3;
				foreach (double num3 in array6)
				{
					XYZ item = xyz_0 + num * xyz_1 + num2 * xyz_2 + num3 * xyz_3;
					list.Add(item);
				}
			}
		}
		double x = list.Min((XYZ p) => p.X);
		double y = list.Min((XYZ p) => p.Y);
		double z = list.Min((XYZ p) => p.Z);
		double x2 = list.Max((XYZ p) => p.X);
		double y2 = list.Max((XYZ p) => p.Y);
		double z2 = list.Max((XYZ p) => p.Z);
		return new BoundingBoxXYZ
		{
			Min = new XYZ(x, y, z),
			Max = new XYZ(x2, y2, z2)
		};
	}

	private List<XYZ> Ba5UExwJ41q(Rebar rebar_0, View view_0)
	{
		List<XYZ> list = new List<XYZ>();
		IList<Curve> centerlineCurves;
		try
		{
			centerlineCurves = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
		}
		catch
		{
			return list;
		}
		XYZ origin = view_0.Origin;
		XYZ viewDirection = view_0.ViewDirection;
		foreach (Curve item3 in centerlineCurves)
		{
			if (!(item3 is Line line))
			{
				int num = 10;
				for (int i = 0; i < num; i++)
				{
					double parameter = (double)i / (double)num;
					double parameter2 = (double)(i + 1) / (double)num;
					XYZ xYZ = item3.Evaluate(parameter, normalized: true);
					XYZ xYZ2 = item3.Evaluate(parameter2, normalized: true);
					double num2 = (xYZ - origin).DotProduct(viewDirection);
					double num3 = (xYZ2 - origin).DotProduct(viewDirection);
					if (((!(num2 < 0.0) && !(num3 > 0.0)) || (!(num2 > 0.0) && num3 >= 0.0)) && Math.Abs(num3 - num2) > 1E-05)
					{
						double num4 = (0.0 - num2) / (num3 - num2);
						XYZ item = xYZ + num4 * (xYZ2 - xYZ);
						list.Add(item);
						break;
					}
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
					list.Add(endPoint);
					continue;
				}
				double num7 = (0.0 - num5) / (num6 - num5);
				XYZ item2 = endPoint + num7 * (endPoint2 - endPoint);
				list.Add(item2);
			}
		}
		return list;
	}

	private bool HSoUEmIclZs(Rebar rebar_0, View view_0)
	{
		if (rebar_0 != null)
		{
			Parameter parameter = rebar_0.LookupParameter("@HT_RebarTag");
			if (parameter != null && parameter.HasValue)
			{
				string text = parameter.AsString();
				if (!string.IsNullOrEmpty(text) && text.IndexOf("Dai", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return true;
				}
			}
			Document document = rebar_0.Document;
			ElementId shapeId = rebar_0.GetShapeId();
			if (!(shapeId != ElementId.InvalidElementId) || !(document.GetElement(shapeId) is RebarShape { RebarStyle: RebarStyle.StirrupTie }))
			{
				try
				{
					RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
					if (shapeDrivenAccessor != null)
					{
						XYZ normal = shapeDrivenAccessor.Normal;
						XYZ viewDirection = view_0.ViewDirection;
						double num = normal.AngleTo(viewDirection);
						if (!(num >= 0.78) || Math.Abs(num - Math.PI) < 0.78)
						{
							return true;
						}
					}
					else
					{
						BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
						if (boundingBoxXYZ != null && (!(Math.Abs(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) <= 0.2) || Math.Abs(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) > 0.2))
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
			return true;
		}
		return false;
	}

	private double g1SUEjYI3oB(Document document_0, View view_0, ElementId elementId_0, Rebar rebar_0)
	{
		SubTransaction subTransaction = new SubTransaction(document_0);
		subTransaction.Start();
		try
		{
			XYZ origin = view_0.Origin;
			IndependentTag independentTag = IndependentTag.Create(document_0, elementId_0, view_0.Id, new Reference(rebar_0), addLeader: true, TagOrientation.Horizontal, origin);
			document_0.Regenerate();
			BoundingBoxXYZ boundingBoxXYZ = ((Element)independentTag).get_BoundingBox(view_0);
			if (boundingBoxXYZ != null)
			{
				double result = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
				subTransaction.RollBack();
				return result;
			}
		}
		catch
		{
		}
		finally
		{
			if (subTransaction.GetStatus() == TransactionStatus.Started)
			{
				subTransaction.RollBack();
			}
		}
		return 5.0 * (double)view_0.Scale / 304.8;
	}

	private void Xh8UEN6xWYI(Document document_0, View view_0, Element element_0, List<Rebar> list_0)
	{
		HashSet<ElementId> hashSet = new HashSet<ElementId>(list_0.Select((Rebar r) => r.Id));
		List<ElementId> list = new List<ElementId>();
		foreach (IndependentTag item in new FilteredElementCollector(document_0, view_0.Id).OfClass(typeof(IndependentTag)).Cast<IndependentTag>())
		{
			bool flag = false;
			foreach (ElementId taggedLocalElementId in item.GetTaggedLocalElementIds())
			{
				if (hashSet.Contains(taggedLocalElementId))
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				list.Add(item.Id);
			}
		}
		foreach (MultiReferenceAnnotation item2 in new FilteredElementCollector(document_0, view_0.Id).OfClass(typeof(MultiReferenceAnnotation)).Cast<MultiReferenceAnnotation>())
		{
			list.Add(item2.Id);
		}
		foreach (SpotDimension item3 in new FilteredElementCollector(document_0, view_0.Id).OfClass(typeof(SpotDimension)).Cast<SpotDimension>())
		{
			list.Add(item3.Id);
		}
		foreach (FamilyInstance item4 in new FilteredElementCollector(document_0, view_0.Id).OfCategory(BuiltInCategory.OST_DetailComponents).OfClass(typeof(FamilyInstance)).Cast<FamilyInstance>())
		{
			string text = item4.Symbol.Family.Name.ToLower();
			if (text.Contains("break line") || text.Contains("breakline"))
			{
				list.Add(item4.Id);
			}
		}
		foreach (Dimension item5 in new FilteredElementCollector(document_0, view_0.Id).OfClass(typeof(Dimension)).Cast<Dimension>())
		{
			bool flag2 = false;
			try
			{
				if (item5.References != null)
				{
					foreach (Reference reference in item5.References)
					{
						if (reference.ElementId == element_0.Id)
						{
							flag2 = true;
							break;
						}
					}
				}
			}
			catch
			{
			}
			if (flag2)
			{
				list.Add(item5.Id);
			}
		}
		if (list.Count > 0)
		{
			try
			{
				document_0.Delete(list.Distinct().ToList());
			}
			catch
			{
			}
		}
	}

	private void fuCUEcA9x7H(List<H0RRT4PxtqwcZAI4RDXn> list_0, double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		if (list_0.Count == 0)
		{
			return;
		}
		double zSLPmIU6ogE = double_3 * double_0 / 304.8;
		double num = 9999.0 * double_0 / 304.8;
		double RUJPmfpCQmM = double_1 * double_0 / 304.8;
		double jEsPm2VocqX = double_2 * double_0 / 304.8;
		foreach (H0RRT4PxtqwcZAI4RDXn item in list_0)
		{
			item.TargetV = item.IdealV;
		}
		list_0.Sort((H0RRT4PxtqwcZAI4RDXn a, H0RRT4PxtqwcZAI4RDXn b) => b.TargetV.CompareTo(a.TargetV));
		int num2 = 100;
		for (int num3 = 0; num3 < num2; num3++)
		{
			list_0.Sort((H0RRT4PxtqwcZAI4RDXn a, H0RRT4PxtqwcZAI4RDXn b) => b.TargetV.CompareTo(a.TargetV));
			for (int num4 = 0; num4 < list_0.Count - 1; num4++)
			{
				double num5 = xD7UEQrkJ1y(list_0[num4], list_0[num4 + 1]);
				double num6 = list_0[num4].TargetV - list_0[num4 + 1].TargetV;
				if (num6 >= num5)
				{
					continue;
				}
				double num7 = num5 - num6;
				if (list_0[num4].Type == "main" && list_0[num4 + 1].Type == "main")
				{
					continue;
				}
				if (!(list_0[num4].Type == "main") || !(list_0[num4 + 1].Type == "stirrup"))
				{
					if (!(list_0[num4].Type == "stirrup") || !(list_0[num4 + 1].Type == "main"))
					{
						list_0[num4].TargetV += num7 / 2.0;
						double val = list_0[num4].TargetV - list_0[num4].V;
						list_0[num4].TargetV = list_0[num4].V + Math.Max(0.0 - num, Math.Min(num, val));
						list_0[num4 + 1].TargetV -= num7 / 2.0;
						double val2 = list_0[num4 + 1].TargetV - list_0[num4 + 1].V;
						list_0[num4 + 1].TargetV = list_0[num4 + 1].V + Math.Max(0.0 - num, Math.Min(num, val2));
					}
					else
					{
						list_0[num4].TargetV += num7;
						double val3 = list_0[num4].TargetV - list_0[num4].V;
						list_0[num4].TargetV = list_0[num4].V + Math.Max(0.0 - num, Math.Min(num, val3));
					}
				}
				else
				{
					list_0[num4 + 1].TargetV -= num7;
					double val4 = list_0[num4 + 1].TargetV - list_0[num4 + 1].V;
					list_0[num4 + 1].TargetV = list_0[num4 + 1].V + Math.Max(0.0 - num, Math.Min(num, val4));
				}
			}
			foreach (H0RRT4PxtqwcZAI4RDXn item2 in list_0)
			{
				if (!(item2.Type == "main"))
				{
					double idealV = item2.IdealV;
					item2.TargetV += (idealV - item2.TargetV) * 0.05;
					double value = item2.TargetV - item2.V;
					if (Math.Abs(value) > num)
					{
						item2.TargetV = item2.V + (double)Math.Sign(value) * num;
					}
				}
				else
				{
					item2.TargetV = item2.IdealV;
				}
			}
		}
		for (int num8 = 1; num8 < list_0.Count; num8++)
		{
			double num9 = xD7UEQrkJ1y(list_0[num8 - 1], list_0[num8]);
			if (!(list_0[num8 - 1].TargetV - list_0[num8].TargetV >= num9))
			{
				if (!(list_0[num8].Type == "main"))
				{
					list_0[num8].TargetV = list_0[num8 - 1].TargetV - num9;
				}
				else if (list_0[num8 - 1].Type != "main")
				{
					list_0[num8 - 1].TargetV = list_0[num8].TargetV + num9;
				}
			}
		}
		for (int num10 = list_0.Count - 2; num10 >= 0; num10--)
		{
			double num11 = xD7UEQrkJ1y(list_0[num10], list_0[num10 + 1]);
			if (!(list_0[num10].TargetV - list_0[num10 + 1].TargetV >= num11))
			{
				if (!(list_0[num10].Type == "main"))
				{
					list_0[num10].TargetV = list_0[num10 + 1].TargetV + num11;
				}
				else if (list_0[num10 + 1].Type != "main")
				{
					list_0[num10 + 1].TargetV = list_0[num10].TargetV - num11;
				}
			}
		}
		foreach (H0RRT4PxtqwcZAI4RDXn item3 in list_0)
		{
			if (!(item3.Type == "main"))
			{
				double value2 = item3.TargetV - item3.V;
				if (Math.Abs(value2) > num)
				{
					item3.TargetV = item3.V + (double)Math.Sign(value2) * num;
				}
			}
			else
			{
				item3.TargetV = item3.IdealV;
			}
		}
		double xD7UEQrkJ1y(H0RRT4PxtqwcZAI4RDXn h0RRT4PxtqwcZAI4RDXn_0, H0RRT4PxtqwcZAI4RDXn h0RRT4PxtqwcZAI4RDXn_1)
		{
			double num12 = ((h0RRT4PxtqwcZAI4RDXn_0.Type == "stirrup") ? jEsPm2VocqX : RUJPmfpCQmM);
			double num13 = ((!(h0RRT4PxtqwcZAI4RDXn_1.Type == "stirrup")) ? RUJPmfpCQmM : jEsPm2VocqX);
			return (num12 + num13) / 2.0 + zSLPmIU6ogE;
		}
	}

	private bool ggvUETIuqB4(Document document_0, View view_0, Rebar rebar_0, ElementId elementId_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, out ElementId elementId_1)
	{
		elementId_1 = ElementId.InvalidElementId;
		try
		{
			if (!(document_0.GetElement(elementId_0) is MultiReferenceAnnotationType multiReferenceAnnotationType))
			{
				return false;
			}
			MultiReferenceAnnotationOptions multiReferenceAnnotationOptions = new MultiReferenceAnnotationOptions(multiReferenceAnnotationType);
			multiReferenceAnnotationOptions.TagHeadPosition = xyz_0;
			multiReferenceAnnotationOptions.DimensionLineDirection = xyz_2;
			multiReferenceAnnotationOptions.DimensionLineOrigin = xyz_1;
			multiReferenceAnnotationOptions.DimensionPlaneNormal = view_0.ViewDirection;
			multiReferenceAnnotationOptions.SetElementsToDimension(new List<ElementId> { rebar_0.Id });
			MultiReferenceAnnotation multiReferenceAnnotation = MultiReferenceAnnotation.Create(document_0, view_0.Id, multiReferenceAnnotationOptions);
			if (multiReferenceAnnotation != null)
			{
				elementId_1 = multiReferenceAnnotation.Id;
				return true;
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("MRA Creation Failed: " + ex.Message);
		}
		return false;
	}

	private ixVbnxPmrFnVEFBgcuWG SY6UE3wMNKF(List<PlanarFace> list_0, string string_0, double double_0, double double_1, double double_2, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double num = ((!(string_0 == "left")) ? (double_1 + double_2) : (double_0 - double_2));
		double? num2 = null;
		double? num3 = null;
		foreach (PlanarFace item2 in list_0)
		{
			bool flag = item2.FaceNormal.Z > 0.8;
			bool flag2 = item2.FaceNormal.Z < -0.8;
			if (!flag && !flag2)
			{
				continue;
			}
			EdgeArrayArray edgeLoops = item2.EdgeLoops;
			if (edgeLoops == null)
			{
				continue;
			}
			List<double> list = new List<double>();
			foreach (EdgeArray item3 in edgeLoops)
			{
				List<XYZ> list2 = new List<XYZ>();
				foreach (Edge item4 in item3)
				{
					list2.Add(item4.Evaluate(0.0));
					list2.Add(item4.Evaluate(1.0));
				}
				List<XYZ> list3 = new List<XYZ>();
				foreach (XYZ item5 in list2)
				{
					if (list3.Count == 0 || (list3.Last() - item5).GetLength() > 1E-05)
					{
						list3.Add(item5);
					}
				}
				List<XYZ> list4 = list3.Select((XYZ pt) =>
				{
					XYZ xYZ3 = pt - xyz_0;
					double x = xYZ3.DotProduct(xyz_1);
					double y = xYZ3.DotProduct(xyz_2);
					double z = xYZ3.DotProduct(xyz_3);
					return new XYZ(x, y, z);
				}).ToList();
				for (int num4 = 0; num4 < list4.Count; num4++)
				{
					XYZ xYZ = list4[num4];
					XYZ xYZ2 = list4[(num4 + 1) % list4.Count];
					if ((!(xYZ.Z < 0.0) && !(xYZ2.Z > 0.0)) || (!(xYZ.Z > 0.0) && xYZ2.Z >= 0.0))
					{
						if (Math.Abs(xYZ2.Z - xYZ.Z) <= 1E-05)
						{
							list.Add(xYZ.X);
							list.Add(xYZ2.X);
						}
						else
						{
							double num5 = (0.0 - xYZ.Z) / (xYZ2.Z - xYZ.Z);
							double item = xYZ.X + num5 * (xYZ2.X - xYZ.X);
							list.Add(item);
						}
					}
				}
			}
			if (list.Count < 2)
			{
				continue;
			}
			List<double> list5 = (from x in list.Distinct()
				orderby x
				select x).ToList();
			bool flag3 = false;
			for (int num6 = 0; num6 < list5.Count - 1; num6 += 2)
			{
				if (!(num < list5[num6]) && num <= list5[num6 + 1])
				{
					flag3 = true;
					break;
				}
			}
			if (!flag3)
			{
				continue;
			}
			double num7 = (item2.Origin - xyz_0).DotProduct(xyz_2);
			if (!flag)
			{
				if (flag2 && (!num3.HasValue || num7 < num3.Value))
				{
					num3 = num7;
				}
			}
			else if (!num2.HasValue || num7 > num2.Value)
			{
				num2 = num7;
			}
		}
		if (!num2.HasValue)
		{
			return null;
		}
		return new ixVbnxPmrFnVEFBgcuWG
		{
			TopV = num2.Value,
			BottomV = (num3 ?? (num2.Value - 0.39370078740157477))
		};
	}

	private void iRdUEZsCRY1(Document document_0, View view_0, Rebar rebar_0, H0RRT4PxtqwcZAI4RDXn h0RRT4PxtqwcZAI4RDXn_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, double double_0, double double_1)
	{
		try
		{
			Options options = new Options
			{
				ComputeReferences = true,
				View = view_0
			};
			GeometryElement geometryElement = ((Element)rebar_0).get_Geometry(options);
			if (geometryElement == null || !geometryElement.Any())
			{
				options = new Options
				{
					ComputeReferences = true,
					View = view_0,
					IncludeNonVisibleObjects = true,
					DetailLevel = ViewDetailLevel.Medium
				};
				geometryElement = ((Element)rebar_0).get_Geometry(options);
			}
			List<Tuple<Curve, Reference>> list = new List<Tuple<Curve, Reference>>();
			if (geometryElement != null)
			{
				List<GeometryInstance> list2 = new List<GeometryInstance>();
				foreach (GeometryObject item2 in geometryElement)
				{
					if (item2 is GeometryInstance item)
					{
						list2.Add(item);
					}
					else if (item2 is Curve { Reference: not null } curve)
					{
						list.Add(Tuple.Create(curve, curve.Reference));
					}
				}
				if (list2.Count > 0)
				{
					GeometryInstance geometryInstance = null;
					double num = double.MaxValue;
					foreach (GeometryInstance item3 in list2)
					{
						double num2 = Math.Abs((item3.Transform.Origin - xyz_0).DotProduct(xyz_1));
						if (num2 < num)
						{
							num = num2;
							geometryInstance = item3;
						}
					}
					if (geometryInstance != null)
					{
						GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
						if (instanceGeometry != null)
						{
							foreach (GeometryObject item4 in instanceGeometry)
							{
								if (item4 is Curve { Reference: not null } curve2)
								{
									list.Add(Tuple.Create(curve2, curve2.Reference));
								}
							}
						}
					}
				}
			}
			if (list.Count == 0)
			{
				try
				{
					int numberOfBarPositions = rebar_0.NumberOfBarPositions;
					int num3 = 0;
					double num4 = double.MaxValue;
					for (int i = 0; i < numberOfBarPositions; i++)
					{
						try
						{
							IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, i);
							if (centerlineCurves != null && centerlineCurves.Count > 0)
							{
								double num5 = Math.Abs((centerlineCurves[0].Evaluate(0.5, normalized: true) - xyz_0).DotProduct(xyz_1));
								if (num5 < num4)
								{
									num4 = num5;
									num3 = i;
								}
							}
						}
						catch
						{
						}
					}
					IList<Curve> centerlineCurves2 = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, num3);
					IList<Subelement> subelements = rebar_0.GetSubelements();
					if (centerlineCurves2 != null)
					{
						for (int j = 0; j < centerlineCurves2.Count; j++)
						{
							Reference reference = null;
							try
							{
								if (subelements != null && num3 < subelements.Count)
								{
									reference = subelements[num3].GetReference();
								}
							}
							catch
							{
							}
							if (reference == null)
							{
								reference = new Reference(rebar_0);
							}
							list.Add(Tuple.Create(centerlineCurves2[j], reference));
						}
					}
				}
				catch
				{
				}
			}
			if (list.Count <= 0)
			{
				return;
			}
			double num6 = double.MaxValue;
			List<double> list3 = new List<double>();
			foreach (Tuple<Curve, Reference> item5 in list)
			{
				double num7 = Math.Abs((item5.Item1.Evaluate(0.5, normalized: true) - xyz_0).DotProduct(xyz_1));
				list3.Add(num7);
				if (num7 < num6)
				{
					num6 = num7;
				}
			}
			List<Tuple<Curve, Reference>> list4 = new List<Tuple<Curve, Reference>>();
			for (int k = 0; k < list.Count; k++)
			{
				Tuple<Curve, Reference> tuple = list[k];
				if (tuple != null && !(tuple.Item1 == null) && !(list3[k] - num6 >= 0.05))
				{
					list4.Add(tuple);
				}
			}
			List<Tuple<Curve, Reference>> list5 = new List<Tuple<Curve, Reference>>();
			List<Tuple<Curve, Reference>> list6 = new List<Tuple<Curve, Reference>>();
			foreach (Tuple<Curve, Reference> item6 in list4)
			{
				if (!(item6.Item1 is Line line))
				{
					continue;
				}
				XYZ xYZ = line.Direction.Normalize();
				double num8 = Math.Abs(xYZ.DotProduct(xyz_2));
				double num9 = Math.Abs(xYZ.DotProduct(xyz_3));
				if (num8 <= 0.8 || !(line.Length > 0.05))
				{
					if (num9 > 0.8 && line.Length > 0.05)
					{
						list6.Add(item6);
					}
				}
				else
				{
					list5.Add(item6);
				}
			}
			if (list5.Count > 0)
			{
				List<Tuple<Curve, Reference>> source = list5.OrderBy((Tuple<Curve, Reference> p) => (p.Item1.Evaluate(0.5, normalized: true) - xyz_0).DotProduct(xyz_3)).ToList();
				Tuple<Curve, Reference> tuple2 = source.First();
				Tuple<Curve, Reference> tuple3 = source.Last();
				Tuple<Curve, Reference> tuple4 = list5.OrderByDescending((Tuple<Curve, Reference> p) => p.Item1.Length).First();
				if (tuple2.Item2 != null)
				{
					try
					{
						h0RRT4PxtqwcZAI4RDXn_0.LeftVerticalRef = tuple2.Item2.ConvertToStableRepresentation(document_0);
					}
					catch
					{
					}
				}
				if (tuple3.Item2 != null)
				{
					try
					{
						h0RRT4PxtqwcZAI4RDXn_0.RightVerticalRef = tuple3.Item2.ConvertToStableRepresentation(document_0);
					}
					catch
					{
					}
				}
				if (tuple4.Item2 != null)
				{
					try
					{
						h0RRT4PxtqwcZAI4RDXn_0.MainVerticalRef = tuple4.Item2.ConvertToStableRepresentation(document_0);
					}
					catch
					{
					}
				}
				h0RRT4PxtqwcZAI4RDXn_0.LeftVerticalU = (tuple2.Item1.Evaluate(0.5, normalized: true) - xyz_0).DotProduct(xyz_3);
				XYZ xYZ2 = tuple3.Item1.Evaluate(0.5, normalized: true);
				h0RRT4PxtqwcZAI4RDXn_0.RightVerticalU = (xYZ2 - xyz_0).DotProduct(xyz_3);
				h0RRT4PxtqwcZAI4RDXn_0.StirrupW = (xYZ2 - xyz_0).DotProduct(xyz_1);
				h0RRT4PxtqwcZAI4RDXn_0.MainVerticalU = (tuple4.Item1.Evaluate(0.5, normalized: true) - xyz_0).DotProduct(xyz_3);
			}
			if (list6.Count > 0)
			{
				Tuple<Curve, Reference> tuple5 = list6.OrderByDescending((Tuple<Curve, Reference> p) => p.Item1.Length).First();
				if (tuple5.Item2 != null)
				{
					try
					{
						h0RRT4PxtqwcZAI4RDXn_0.MainHorizontalRef = tuple5.Item2.ConvertToStableRepresentation(document_0);
					}
					catch
					{
					}
				}
				XYZ xYZ3 = tuple5.Item1.Evaluate(0.5, normalized: true);
				h0RRT4PxtqwcZAI4RDXn_0.MainHorizontalV = (xYZ3 - xyz_0).DotProduct(xyz_2);
				h0RRT4PxtqwcZAI4RDXn_0.MainHorizontalU = (xYZ3 - xyz_0).DotProduct(xyz_3);
				h0RRT4PxtqwcZAI4RDXn_0.StirrupW = (xYZ3 - xyz_0).DotProduct(xyz_1);
			}
			double num10 = 0.0;
			if (list5.Count > 0)
			{
				num10 = list5.Max((Tuple<Curve, Reference> p) => p.Item1.Length);
			}
			double num11 = 0.0;
			if (list6.Count > 0)
			{
				num11 = list6.Max((Tuple<Curve, Reference> p) => p.Item1.Length);
			}
			if (num11 <= num10 || !(h0RRT4PxtqwcZAI4RDXn_0.StirrupHeight < double_1 * 0.5))
			{
				if (!(num10 <= num11) && h0RRT4PxtqwcZAI4RDXn_0.StirrupWidth < double_0 * 0.5)
				{
					h0RRT4PxtqwcZAI4RDXn_0.IsVerticalCLink = true;
					h0RRT4PxtqwcZAI4RDXn_0.IsHorizontalCLink = false;
				}
			}
			else
			{
				h0RRT4PxtqwcZAI4RDXn_0.IsHorizontalCLink = true;
				h0RRT4PxtqwcZAI4RDXn_0.IsVerticalCLink = false;
			}
			try
			{
				File.AppendAllText("F:\\00_HtCode\\log_new.txt", $"      [AnalyzeStirrup] ID={rebar_0.Id.bqynAg4Pog4()}: maxVertLen={num10 * 304.8:0.0}mm, maxHorizLen={num11 * 304.8:0.0}mm, w={h0RRT4PxtqwcZAI4RDXn_0.StirrupWidth * 304.8:0.0}mm, h={h0RRT4PxtqwcZAI4RDXn_0.StirrupHeight * 304.8:0.0}mm. Result: IsHorizontalCLink={h0RRT4PxtqwcZAI4RDXn_0.IsHorizontalCLink}, IsVerticalCLink={h0RRT4PxtqwcZAI4RDXn_0.IsVerticalCLink}\n");
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			try
			{
				File.AppendAllText("F:\\00_HtCode\\log_new.txt", $"      [AnalyzeStirrup Error] ID={rebar_0.Id.bqynAg4Pog4()}: {ex.Message}\n{ex.StackTrace}\n");
			}
			catch
			{
			}
		}
	}

	private void aaLUEPiVvT7(GeometryElement geometryElement_0, List<Tuple<Curve, Reference>> list_0)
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
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						aaLUEPiVvT7(instanceGeometry, list_0);
					}
				}
			}
			else if (curve.Reference != null)
			{
				list_0.Add(Tuple.Create(curve, curve.Reference));
			}
		}
	}

	private static IList<Reference> T0iUER4Egdq(object object_1)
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

	private ElementId xCEUEJcLFZx(Document document_0, string string_0, string string_1)
	{
		IEnumerable<FamilySymbol> source = new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags).Cast<FamilySymbol>();
		FamilySymbol familySymbol = source.FirstOrDefault((FamilySymbol s) => s.Family.Name == string_0 && s.Name == string_1);
		if (familySymbol == null)
		{
			familySymbol = source.FirstOrDefault((FamilySymbol s) => s.Name == string_1);
			if (familySymbol == null)
			{
				return ElementId.InvalidElementId;
			}
			return familySymbol.Id;
		}
		return familySymbol.Id;
	}

	private ElementId QeGUEDO2Vvm(Document document_0, string string_0)
	{
		string text = ((string_0 == "right") ? "P" : "T");
		string string_1 = "A3_" + text + "_RT_DK&KC_BOT";
		ElementId elementId = xCEUEJcLFZx(document_0, "@BSA3-RT_BOT", string_1);
		if (!(elementId != ElementId.InvalidElementId))
		{
			elementId = xCEUEJcLFZx(document_0, "@HT-RebarTag_Mcn", string_1);
			if (elementId != ElementId.InvalidElementId)
			{
				return elementId;
			}
			FamilySymbol familySymbol = new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags).Cast<FamilySymbol>()
				.FirstOrDefault((FamilySymbol s) => s.Name.Contains("DK&KC_BOT"));
			if (familySymbol == null)
			{
				return ElementId.InvalidElementId;
			}
			return familySymbol.Id;
		}
		return elementId;
	}

	private ElementId m1NUEbLsmCt(Document document_0, string string_0)
	{
		string text = ((!(string_0 == "right")) ? "T" : "P");
		string string_1 = "A3_" + text + "_RT_SL&DK_BOT";
		ElementId elementId = xCEUEJcLFZx(document_0, "@HT-RebarTag_Mcn", string_1);
		if (elementId != ElementId.InvalidElementId)
		{
			return elementId;
		}
		FamilySymbol familySymbol = new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags).Cast<FamilySymbol>()
			.FirstOrDefault((FamilySymbol s) => s.Name.Contains("SL&DK_BOT"));
		if (familySymbol == null)
		{
			return ElementId.InvalidElementId;
		}
		return familySymbol.Id;
	}

	private ElementId vKRUEvrdIFT(Document document_0, H0RRT4PxtqwcZAI4RDXn h0RRT4PxtqwcZAI4RDXn_0, AutoMcnDamViewModel autoMcnDamViewModel_0)
	{
		string itemSide = h0RRT4PxtqwcZAI4RDXn_0.ItemSide;
		string text = ((!(itemSide == "right")) ? "T" : "P");
		string text2 = ((!(itemSide == "right")) ? "P" : "T");
		object obj;
		if (h0RRT4PxtqwcZAI4RDXn_0.Type == "stirrup")
		{
			ElementDisplayItem<FamilySymbol> elementDisplayItem2 = ((!(itemSide == "right")) ? autoMcnDamViewModel_0.SelectedLeftStirrupTagType : autoMcnDamViewModel_0.SelectedStirrupTagType);
			if (elementDisplayItem2 == null || !(elementDisplayItem2.Element.Id != ElementId.InvalidElementId))
			{
				ElementId elementId = QeGUEDO2Vvm(document_0, itemSide);
				if (elementId != ElementId.InvalidElementId)
				{
					return elementId;
				}
				ElementDisplayItem<FamilySymbol> selectedStirrupTagType = autoMcnDamViewModel_0.SelectedStirrupTagType;
				if (selectedStirrupTagType == null)
				{
					obj = null;
				}
				else
				{
					obj = selectedStirrupTagType.Element.Id;
					if (obj != null)
					{
						goto IL_013c;
					}
				}
				ElementDisplayItem<FamilySymbol> selectedLeftStirrupTagType = autoMcnDamViewModel_0.SelectedLeftStirrupTagType;
				if (selectedLeftStirrupTagType != null)
				{
					obj = selectedLeftStirrupTagType.Element.Id;
					if (obj != null)
					{
						goto IL_013c;
					}
				}
				else
				{
					obj = null;
				}
				obj = ElementId.InvalidElementId;
				goto IL_013c;
			}
			return elementDisplayItem2.Element.Id;
		}
		bool flag;
		ElementDisplayItem<FamilySymbol> elementDisplayItem3 = ((flag = h0RRT4PxtqwcZAI4RDXn_0.Group != null && h0RRT4PxtqwcZAI4RDXn_0.Group.Bars.Count == 1) ? autoMcnDamViewModel_0.SelectedSingleRebarTagType : autoMcnDamViewModel_0.SelectedTagType);
		object obj2;
		if (elementDisplayItem3 == null || !(elementDisplayItem3.Element.Id != ElementId.InvalidElementId))
		{
			ElementId elementId2 = m1NUEbLsmCt(document_0, itemSide);
			if (!(elementId2 != ElementId.InvalidElementId))
			{
				if (flag)
				{
					ElementDisplayItem<FamilySymbol> selectedSingleRebarTagType = autoMcnDamViewModel_0.SelectedSingleRebarTagType;
					if (selectedSingleRebarTagType != null)
					{
						obj2 = selectedSingleRebarTagType.Element.Id;
						if (obj2 != null)
						{
							goto IL_00fe;
						}
					}
					else
					{
						obj2 = null;
					}
				}
				else
				{
					ElementDisplayItem<FamilySymbol> selectedTagType = autoMcnDamViewModel_0.SelectedTagType;
					if (selectedTagType == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = selectedTagType.Element.Id;
						if (obj2 != null)
						{
							goto IL_00fe;
						}
					}
				}
				obj2 = ElementId.InvalidElementId;
				goto IL_00fe;
			}
			return elementId2;
		}
		string displayName = elementDisplayItem3.DisplayName;
		if (!displayName.Contains("_" + text + "_"))
		{
			if (displayName.Contains("_" + text2 + "_"))
			{
				string nKDPm4bqhim = displayName.Replace("_" + text2 + "_", "_" + text + "_");
				FamilySymbol familySymbol = new FilteredElementCollector(document_0).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags).Cast<FamilySymbol>()
					.FirstOrDefault((FamilySymbol s) => s.Name == nKDPm4bqhim);
				if (familySymbol != null)
				{
					return familySymbol.Id;
				}
			}
			return elementDisplayItem3.Element.Id;
		}
		return elementDisplayItem3.Element.Id;
		IL_013c:
		return (ElementId)obj;
		IL_00fe:
		return (ElementId)obj2;
	}

	private Reference jG5UEBeOnVg(Rebar rebar_0, string string_0, View view_0, bool bool_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		try
		{
			IList<Subelement> subelements = rebar_0.GetSubelements();
			if (subelements == null || subelements.Count == 0)
			{
				return null;
			}
			IList<Curve> list = null;
			try
			{
				list = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			}
			catch
			{
				try
				{
					list = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				}
				catch
				{
				}
			}
			if (list == null || list.Count == 0)
			{
				return null;
			}
			if (!bool_0)
			{
				List<Tuple<Reference, double>> list2 = new List<Tuple<Reference, double>>();
				for (int i = 0; i < Math.Min(list.Count, subelements.Count); i++)
				{
					if (list[i] is Line { Length: >0.05 } line && Math.Abs(line.Direction.Normalize().DotProduct(xyz_2)) > 0.8)
					{
						double item = (line.Evaluate(0.5, normalized: true) - xyz_0).DotProduct(xyz_1);
						Reference reference = subelements[i].GetReference();
						if (reference != null)
						{
							list2.Add(Tuple.Create(reference, item));
						}
					}
				}
				if (list2.Count > 0)
				{
					List<Tuple<Reference, double>> source = list2.OrderBy((Tuple<Reference, double> x) => x.Item2).ToList();
					return (!(string_0 == "right")) ? source.First().Item1 : source.Last().Item1;
				}
			}
			else
			{
				List<Tuple<Reference, double>> list3 = new List<Tuple<Reference, double>>();
				for (int num = 0; num < Math.Min(list.Count, subelements.Count); num++)
				{
					if (list[num] is Line { Length: >0.05 } line2 && Math.Abs(line2.Direction.Normalize().DotProduct(xyz_1)) > 0.8)
					{
						Reference reference2 = subelements[num].GetReference();
						if (reference2 != null)
						{
							list3.Add(Tuple.Create(reference2, line2.Length));
						}
					}
				}
				if (list3.Count > 0)
				{
					return list3.OrderByDescending((Tuple<Reference, double> x) => x.Item2).First().Item1;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	[CompilerGenerated]
	internal static bool ba1UEGepqta(VVwJbePxkSmdvpQGUMfE vvwJbePxkSmdvpQGUMfE_0, double double_0, double double_1)
	{
		double num = 175.0 / 762.0;
		foreach (IvefvEPx7INBHcaGr5tL bar in vvwJbePxkSmdvpQGUMfE_0.Bars)
		{
			double num2 = Math.Abs(bar.U - double_0);
			double num3 = Math.Abs(bar.U - double_1);
			if (!(num2 > num) || num3 <= num)
			{
				return true;
			}
		}
		return false;
	}

	internal static bool GE171jwQmHgDf4n90edF()
	{
		return LjAsBxwQxPLDlsgw6fZn == null;
	}
}

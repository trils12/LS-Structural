using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongCoc;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.mbCtMongCoc;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

internal class MbCtMongCocAnnotator
{
	internal class kLwWFaRuMWbZY9xc40pt
	{
		[CompilerGenerated]
		private BoundingBoxXYZ mG4Ru987UEV;

		[CompilerGenerated]
		private double KlcRuxBf81l;

		[CompilerGenerated]
		private double wJVRumbfce5;

		[CompilerGenerated]
		private double DcIRujPhLyc;

		[CompilerGenerated]
		private double WPWRuNpcGVl;

		[CompilerGenerated]
		private Reference Ca3RucD6P77;

		[CompilerGenerated]
		private Reference lnARuTVt7UD;

		[CompilerGenerated]
		private Reference rPpRu35FNba;

		[CompilerGenerated]
		private Reference Gj6RuZLhYUH;

		[CompilerGenerated]
		private Element eSDRuP5JQJb;

		[CompilerGenerated]
		private Reference lotRuROcDKr;

		[CompilerGenerated]
		private Reference WAJRuJkk1Oe;

		[CompilerGenerated]
		private Reference zerRuDy8GCb;

		[CompilerGenerated]
		private Reference FZVRub0yt00;

		[CompilerGenerated]
		private double VA1RuvNTEVw;

		[CompilerGenerated]
		private double EauRuBux1Ox;

		[CompilerGenerated]
		private double TCCRuGfEQPM;

		[CompilerGenerated]
		private double HN7RuhYh4jQ;

		[CompilerGenerated]
		private List<gkB6YyRuF4ByI7kDlAiG> KSdRuwJmdqN = new List<gkB6YyRuF4ByI7kDlAiG>();

		[CompilerGenerated]
		private List<gkB6YyRuF4ByI7kDlAiG> eOGRuQtvyKk = new List<gkB6YyRuF4ByI7kDlAiG>();

		[CompilerGenerated]
		private List<XYZ> SWGRu625Q8M = new List<XYZ>();

		[CompilerGenerated]
		private List<WOTJ1BRu5ZxMGOkAgDiI> l2FRurd1kci = new List<WOTJ1BRu5ZxMGOkAgDiI>();

		[CompilerGenerated]
		private List<WOTJ1BRu5ZxMGOkAgDiI> o2QRuXjuncg = new List<WOTJ1BRu5ZxMGOkAgDiI>();

		[CompilerGenerated]
		private List<xII7n5RugbIB8Cbk6HFH> e5uRu04hgrC = new List<xII7n5RugbIB8Cbk6HFH>();

		[CompilerGenerated]
		private XYZ usvRu2p08NQ = XYZ.BasisX;

		[CompilerGenerated]
		private XYZ id9Ruf1Docf = XYZ.BasisY;

		[CompilerGenerated]
		private double KFMRuInlvls;

		[CompilerGenerated]
		private double cRLRuy3wePM;

		[CompilerGenerated]
		private double L9ERuSrQraM;

		[CompilerGenerated]
		private double hZdRuWrPD74;

		[CompilerGenerated]
		private Element IdkRu8OYNI0;

		private static object rLbDcy2DPF6MdElXchPN;

		public BoundingBoxXYZ BBox
		{
			[CompilerGenerated]
			get
			{
				return mG4Ru987UEV;
			}
			[CompilerGenerated]
			set
			{
				mG4Ru987UEV = value;
			}
		}

		public double MinX
		{
			[CompilerGenerated]
			get
			{
				return KlcRuxBf81l;
			}
			[CompilerGenerated]
			set
			{
				KlcRuxBf81l = value;
			}
		}

		public double MaxX
		{
			[CompilerGenerated]
			get
			{
				return wJVRumbfce5;
			}
			[CompilerGenerated]
			set
			{
				wJVRumbfce5 = value;
			}
		}

		public double MinY
		{
			[CompilerGenerated]
			get
			{
				return DcIRujPhLyc;
			}
			[CompilerGenerated]
			set
			{
				DcIRujPhLyc = value;
			}
		}

		public double MaxY
		{
			[CompilerGenerated]
			get
			{
				return WPWRuNpcGVl;
			}
			[CompilerGenerated]
			set
			{
				WPWRuNpcGVl = value;
			}
		}

		public double CenterX => (MinX + MaxX) / 2.0;

		public double CenterY => (MinY + MaxY) / 2.0;

		public double Width => MaxX - MinX;

		public double Height => MaxY - MinY;

		public Reference LeftRef
		{
			[CompilerGenerated]
			get
			{
				return Ca3RucD6P77;
			}
			[CompilerGenerated]
			set
			{
				Ca3RucD6P77 = value;
			}
		}

		public Reference RightRef
		{
			[CompilerGenerated]
			get
			{
				return lnARuTVt7UD;
			}
			[CompilerGenerated]
			set
			{
				lnARuTVt7UD = value;
			}
		}

		public Reference TopRef
		{
			[CompilerGenerated]
			get
			{
				return rPpRu35FNba;
			}
			[CompilerGenerated]
			set
			{
				rPpRu35FNba = value;
			}
		}

		public Reference BottomRef
		{
			[CompilerGenerated]
			get
			{
				return Gj6RuZLhYUH;
			}
			[CompilerGenerated]
			set
			{
				Gj6RuZLhYUH = value;
			}
		}

		public Element LeanConcrete
		{
			[CompilerGenerated]
			get
			{
				return eSDRuP5JQJb;
			}
			[CompilerGenerated]
			set
			{
				eSDRuP5JQJb = value;
			}
		}

		public Reference LcLeftRef
		{
			[CompilerGenerated]
			get
			{
				return lotRuROcDKr;
			}
			[CompilerGenerated]
			set
			{
				lotRuROcDKr = value;
			}
		}

		public Reference LcRightRef
		{
			[CompilerGenerated]
			get
			{
				return WAJRuJkk1Oe;
			}
			[CompilerGenerated]
			set
			{
				WAJRuJkk1Oe = value;
			}
		}

		public Reference LcTopRef
		{
			[CompilerGenerated]
			get
			{
				return zerRuDy8GCb;
			}
			[CompilerGenerated]
			set
			{
				zerRuDy8GCb = value;
			}
		}

		public Reference LcBottomRef
		{
			[CompilerGenerated]
			get
			{
				return FZVRub0yt00;
			}
			[CompilerGenerated]
			set
			{
				FZVRub0yt00 = value;
			}
		}

		public double LcMinX
		{
			[CompilerGenerated]
			get
			{
				return VA1RuvNTEVw;
			}
			[CompilerGenerated]
			set
			{
				VA1RuvNTEVw = value;
			}
		}

		public double LcMaxX
		{
			[CompilerGenerated]
			get
			{
				return EauRuBux1Ox;
			}
			[CompilerGenerated]
			set
			{
				EauRuBux1Ox = value;
			}
		}

		public double LcMinY
		{
			[CompilerGenerated]
			get
			{
				return TCCRuGfEQPM;
			}
			[CompilerGenerated]
			set
			{
				TCCRuGfEQPM = value;
			}
		}

		public double LcMaxY
		{
			[CompilerGenerated]
			get
			{
				return HN7RuhYh4jQ;
			}
			[CompilerGenerated]
			set
			{
				HN7RuhYh4jQ = value;
			}
		}

		public List<gkB6YyRuF4ByI7kDlAiG> VerticalGrids
		{
			[CompilerGenerated]
			get
			{
				return KSdRuwJmdqN;
			}
			[CompilerGenerated]
			set
			{
				KSdRuwJmdqN = value;
			}
		}

		public List<gkB6YyRuF4ByI7kDlAiG> HorizontalGrids
		{
			[CompilerGenerated]
			get
			{
				return eOGRuQtvyKk;
			}
			[CompilerGenerated]
			set
			{
				eOGRuQtvyKk = value;
			}
		}

		public List<XYZ> PilePositions
		{
			[CompilerGenerated]
			get
			{
				return SWGRu625Q8M;
			}
			[CompilerGenerated]
			set
			{
				SWGRu625Q8M = value;
			}
		}

		public List<WOTJ1BRu5ZxMGOkAgDiI> AllVerticalEdgeRefs
		{
			[CompilerGenerated]
			get
			{
				return l2FRurd1kci;
			}
			[CompilerGenerated]
			set
			{
				l2FRurd1kci = value;
			}
		}

		public List<WOTJ1BRu5ZxMGOkAgDiI> AllHorizontalEdgeRefs
		{
			[CompilerGenerated]
			get
			{
				return o2QRuXjuncg;
			}
			[CompilerGenerated]
			set
			{
				o2QRuXjuncg = value;
			}
		}

		public List<xII7n5RugbIB8Cbk6HFH> CornerEdgeRefs
		{
			[CompilerGenerated]
			get
			{
				return e5uRu04hgrC;
			}
			[CompilerGenerated]
			set
			{
				e5uRu04hgrC = value;
			}
		}

		public XYZ LocalX
		{
			[CompilerGenerated]
			get
			{
				return usvRu2p08NQ;
			}
			[CompilerGenerated]
			set
			{
				usvRu2p08NQ = value;
			}
		}

		public XYZ LocalY
		{
			[CompilerGenerated]
			get
			{
				return id9Ruf1Docf;
			}
			[CompilerGenerated]
			set
			{
				id9Ruf1Docf = value;
			}
		}

		public double LocalMinProjX
		{
			[CompilerGenerated]
			get
			{
				return KFMRuInlvls;
			}
			[CompilerGenerated]
			set
			{
				KFMRuInlvls = value;
			}
		}

		public double LocalMaxProjX
		{
			[CompilerGenerated]
			get
			{
				return cRLRuy3wePM;
			}
			[CompilerGenerated]
			set
			{
				cRLRuy3wePM = value;
			}
		}

		public double LocalMinProjY
		{
			[CompilerGenerated]
			get
			{
				return L9ERuSrQraM;
			}
			[CompilerGenerated]
			set
			{
				L9ERuSrQraM = value;
			}
		}

		public double LocalMaxProjY
		{
			[CompilerGenerated]
			get
			{
				return hZdRuWrPD74;
			}
			[CompilerGenerated]
			set
			{
				hZdRuWrPD74 = value;
			}
		}

		public double LocalWidth => LocalMaxProjX - LocalMinProjX;

		public double LocalHeight => LocalMaxProjY - LocalMinProjY;

		public XYZ LocalCenterWorld => LocalX * ((LocalMinProjX + LocalMaxProjX) / 2.0) + LocalY * ((LocalMinProjY + LocalMaxProjY) / 2.0);

		public Element Foundation
		{
			[CompilerGenerated]
			get
			{
				return IdkRu8OYNI0;
			}
			[CompilerGenerated]
			set
			{
				IdkRu8OYNI0 = value;
			}
		}

		internal static bool MehsTi2DRAX5y4TN8rL1()
		{
			return rLbDcy2DPF6MdElXchPN == null;
		}
	}

	internal class WOTJ1BRu5ZxMGOkAgDiI
	{
		[CompilerGenerated]
		private double uDKRuuRhexr;

		[CompilerGenerated]
		private Reference dMARu14ovbM;

		[CompilerGenerated]
		private double UGRRu7HFI1P;

		[CompilerGenerated]
		private double oa4RuOvQYcf;

		[CompilerGenerated]
		private int x5tRuq9kilM;

		private static object ir5jTV2DD5GfqascSXm2;

		public double Position
		{
			[CompilerGenerated]
			get
			{
				return uDKRuuRhexr;
			}
			[CompilerGenerated]
			set
			{
				uDKRuuRhexr = value;
			}
		}

		public Reference Ref
		{
			[CompilerGenerated]
			get
			{
				return dMARu14ovbM;
			}
			[CompilerGenerated]
			set
			{
				dMARu14ovbM = value;
			}
		}

		public double ExtentMin
		{
			[CompilerGenerated]
			get
			{
				return UGRRu7HFI1P;
			}
			[CompilerGenerated]
			set
			{
				UGRRu7HFI1P = value;
			}
		}

		public double ExtentMax
		{
			[CompilerGenerated]
			get
			{
				return oa4RuOvQYcf;
			}
			[CompilerGenerated]
			set
			{
				oa4RuOvQYcf = value;
			}
		}

		public int NormalSign
		{
			[CompilerGenerated]
			get
			{
				return x5tRuq9kilM;
			}
			[CompilerGenerated]
			set
			{
				x5tRuq9kilM = value;
			}
		}

		internal static bool Oe2Njc2DbWTyiPZC54TG()
		{
			return ir5jTV2DD5GfqascSXm2 == null;
		}
	}

	internal class xII7n5RugbIB8Cbk6HFH
	{
		[CompilerGenerated]
		private double arwRuaNulRD;

		[CompilerGenerated]
		private double GuyRuKYvNqa;

		[CompilerGenerated]
		private Reference m9oRuEk7tEe;

		[CompilerGenerated]
		private bool cU7Ru4Mu7DO;

		[CompilerGenerated]
		private bool DcBRuoNX7o7;

		[CompilerGenerated]
		private bool PV6RukmiaXW;

		[CompilerGenerated]
		private bool avcRuAW37uV;

		private static object iDwUqs2DBIhoFhniYaFX;

		public double X
		{
			[CompilerGenerated]
			get
			{
				return arwRuaNulRD;
			}
			[CompilerGenerated]
			set
			{
				arwRuaNulRD = value;
			}
		}

		public double Y
		{
			[CompilerGenerated]
			get
			{
				return GuyRuKYvNqa;
			}
			[CompilerGenerated]
			set
			{
				GuyRuKYvNqa = value;
			}
		}

		public Reference Ref
		{
			[CompilerGenerated]
			get
			{
				return m9oRuEk7tEe;
			}
			[CompilerGenerated]
			set
			{
				m9oRuEk7tEe = value;
			}
		}

		public bool IsOnTop
		{
			[CompilerGenerated]
			get
			{
				return cU7Ru4Mu7DO;
			}
			[CompilerGenerated]
			set
			{
				cU7Ru4Mu7DO = value;
			}
		}

		public bool IsOnBottom
		{
			[CompilerGenerated]
			get
			{
				return DcBRuoNX7o7;
			}
			[CompilerGenerated]
			set
			{
				DcBRuoNX7o7 = value;
			}
		}

		public bool IsOnLeft
		{
			[CompilerGenerated]
			get
			{
				return PV6RukmiaXW;
			}
			[CompilerGenerated]
			set
			{
				PV6RukmiaXW = value;
			}
		}

		public bool IsOnRight
		{
			[CompilerGenerated]
			get
			{
				return avcRuAW37uV;
			}
			[CompilerGenerated]
			set
			{
				avcRuAW37uV = value;
			}
		}

		internal static bool lpVSCT2DG72qP3e34WLZ()
		{
			return iDwUqs2DBIhoFhniYaFX == null;
		}
	}

	internal class gkB6YyRuF4ByI7kDlAiG
	{
		[CompilerGenerated]
		private Grid Y3rRuYQx9W1;

		[CompilerGenerated]
		private double dwIRudjS8Mx;

		[CompilerGenerated]
		private Reference aLVRupMfRJo;

		internal static object EnYGlI2DwULCBPc6UrPx;

		public Grid Grid
		{
			[CompilerGenerated]
			get
			{
				return Y3rRuYQx9W1;
			}
			[CompilerGenerated]
			set
			{
				Y3rRuYQx9W1 = value;
			}
		}

		public double Position
		{
			[CompilerGenerated]
			get
			{
				return dwIRudjS8Mx;
			}
			[CompilerGenerated]
			set
			{
				dwIRudjS8Mx = value;
			}
		}

		public Reference Ref
		{
			[CompilerGenerated]
			get
			{
				return aLVRupMfRJo;
			}
			[CompilerGenerated]
			set
			{
				aLVRupMfRJo = value;
			}
		}

		internal static bool rkLOQR2DQ8XWmWHJgCLX()
		{
			return EnYGlI2DwULCBPc6UrPx == null;
		}
	}

	internal enum RebarLayer
	{
		BottomX,
		BottomY,
		TopX,
		TopY,
		Stirrup,
		Unknown
	}

	internal class hvxZwBRutPG1vIc3gpDy
	{
		[CompilerGenerated]
		private Rebar lxxRuzciYWM;

		[CompilerGenerated]
		private RebarLayer v97R1VeHphM;

		[CompilerGenerated]
		private XYZ bVgR1nmCfdT;

		private static object I6Mmx02D2C524tvqFq4F;

		public Rebar Rebar
		{
			[CompilerGenerated]
			get
			{
				return lxxRuzciYWM;
			}
			[CompilerGenerated]
			set
			{
				lxxRuzciYWM = value;
			}
		}

		public RebarLayer Layer
		{
			[CompilerGenerated]
			get
			{
				return v97R1VeHphM;
			}
			[CompilerGenerated]
			set
			{
				v97R1VeHphM = value;
			}
		}

		public XYZ CenterPoint
		{
			[CompilerGenerated]
			get
			{
				return bVgR1nmCfdT;
			}
			[CompilerGenerated]
			set
			{
				bVgR1nmCfdT = value;
			}
		}

		internal static bool v2m9na2Df1NTEbEfvy2T()
		{
			return I6Mmx02D2C524tvqFq4F == null;
		}
	}

	private class MmRgFNR1sHO29NPfcQYm : IEqualityComparer<double>
	{
		private readonly double mxcR1HZR8TK;

		internal static object o8Ui4Q2DyJnL6DjFy0Uf;

		public MmRgFNR1sHO29NPfcQYm(double double_1)
		{
			mxcR1HZR8TK = double_1;
		}

		public bool Equals(double a, double b)
		{
			return Math.Abs(a - b) < mxcR1HZR8TK;
		}

		public int GetHashCode(double obj)
		{
			return Math.Round(obj / mxcR1HZR8TK).GetHashCode();
		}

		internal static bool Lj7FFP2DSTpCAPWlOgJG()
		{
			return o8Ui4Q2DyJnL6DjFy0Uf == null;
		}
	}

	private readonly UIDocument jQti1WRRFuR;

	private readonly Document Wapi182N927;

	private readonly MbCtMongCocSettings tkwi15DoEAy;

	[CompilerGenerated]
	private ElementId z7vi1urPGPE = ElementId.InvalidElementId;

	private Type Atfi11d62NL;

	private Type YPKi17aaul2;

	private object xsei1Ohdymu;

	private Element hlVi1qt5Cd6;

	private bool S0Ui1gcXYum;

	internal static object nedfBIQUbF0tdSEw0hgt;

	public ElementId TargetFoundationElementId
	{
		[CompilerGenerated]
		get
		{
			return z7vi1urPGPE;
		}
		[CompilerGenerated]
		set
		{
			z7vi1urPGPE = value;
		}
	}

	public MbCtMongCocAnnotator(UIDocument uidocument_1, MbCtMongCocSettings mbCtMongCocSettings_1)
	{
		jQti1WRRFuR = uidocument_1;
		Wapi182N927 = uidocument_1.Document;
		tkwi15DoEAy = mbCtMongCocSettings_1;
		QqBiu0rV791();
	}

	private void QqBiu0rV791()
	{
		try
		{
			Atfi11d62NL = dIOi1rpbnBZ("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
			YPKi17aaul2 = dIOi1rpbnBZ("Autodesk.Revit.DB.Structure.RebarBendingDetail");
			if (YPKi17aaul2 != null)
			{
				xsei1Ohdymu = YPKi17aaul2.GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.Name == "Create" && m.GetParameters().Length >= 6);
			}
			if (!(Atfi11d62NL != null) || !((MethodInfo?)xsei1Ohdymu != null))
			{
				return;
			}
			S0Ui1gcXYum = true;
			List<Element> list = new FilteredElementCollector(Wapi182N927).OfClass(Atfi11d62NL).ToElements().ToList();
			if (!string.IsNullOrEmpty(tkwi15DoEAy.SelectedBdTypeName))
			{
				hlVi1qt5Cd6 = list.FirstOrDefault((Element element_1) => element_1.Name == tkwi15DoEAy.SelectedBdTypeName);
			}
			if (hlVi1qt5Cd6 == null)
			{
				foreach (Element item in list)
				{
					try
					{
						PropertyInfo property = item.GetType().GetProperty("DisplayMode");
						if (!(property != null) || (int)property.GetValue(item) != 1)
						{
							continue;
						}
						hlVi1qt5Cd6 = item;
						break;
					}
					catch
					{
					}
				}
			}
			if (hlVi1qt5Cd6 == null)
			{
				hlVi1qt5Cd6 = list.FirstOrDefault();
			}
		}
		catch
		{
		}
	}

	public void XOxiu239SWK(View view_0)
	{
		using Transaction transaction = new Transaction(Wapi182N927, "Auto MBCT Móng Cọc");
		transaction.Start();
		try
		{
			bool flag = (tkwi15DoEAy.IsTagTopXRebar || tkwi15DoEAy.IsTagTopYRebar) && !tkwi15DoEAy.IsTagBottomXRebar && !tkwi15DoEAy.IsTagBottomYRebar;
			string gtWR1LD3n5X = ((flag && !string.IsNullOrEmpty(tkwi15DoEAy.SelectedTopViewTemplateName)) ? tkwi15DoEAy.SelectedTopViewTemplateName : tkwi15DoEAy.SelectedBottomViewTemplateName);
			ElementId elementId = ElementId.InvalidElementId;
			if (string.IsNullOrEmpty(gtWR1LD3n5X))
			{
				if (view_0.ViewTemplateId != null && view_0.ViewTemplateId != ElementId.InvalidElementId)
				{
					elementId = view_0.ViewTemplateId;
				}
			}
			else
			{
				View view = new FilteredElementCollector(Wapi182N927).OfClass(typeof(View)).Cast<View>().FirstOrDefault((View v) => v.IsTemplate && string.Equals(v.Name, gtWR1LD3n5X, StringComparison.OrdinalIgnoreCase));
				if (view != null)
				{
					elementId = view.Id;
				}
			}
			int scale = view_0.Scale;
			if (elementId != null && elementId != ElementId.InvalidElementId)
			{
				try
				{
					view_0.ViewTemplateId = elementId;
					Wapi182N927.Regenerate();
					if (view_0.Scale > 0)
					{
						scale = view_0.Scale;
					}
				}
				catch
				{
				}
			}
			try
			{
				view_0.ViewTemplateId = ElementId.InvalidElementId;
			}
			catch
			{
			}
			try
			{
				if (scale > 0)
				{
					view_0.Scale = scale;
				}
			}
			catch
			{
			}
			try
			{
				view_0.ViewTemplateId = ElementId.InvalidElementId;
			}
			catch
			{
			}
			try
			{
				view_0.DetailLevel = ViewDetailLevel.Fine;
			}
			catch
			{
			}
			HRViufba5Jg(view_0);
			if (tkwi15DoEAy.CleanupTags || tkwi15DoEAy.CleanupDimensions || tkwi15DoEAy.CleanupDetailLines || tkwi15DoEAy.CleanupDetailComponents)
			{
				K8CiuIBaOcc(view_0);
			}
			Element element = Iexiu8FmCtt(view_0);
			if (element != null)
			{
				kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt2 = CUViu1g4wfV(view_0, element);
				if (kLwWFaRuMWbZY9xc40pt2 == null)
				{
					TaskDialog.Show(Strings.Common_Dialog_Warning, "Không phân tích được hình học của móng.");
					transaction.RollBack();
					return;
				}
				if (tkwi15DoEAy.IsCreateOuterDim || tkwi15DoEAy.IsCreateGridDim || tkwi15DoEAy.IsCreatePileDim)
				{
					wwsiu4bejWE(view_0, kLwWFaRuMWbZY9xc40pt2);
				}
				List<hvxZwBRutPG1vIc3gpDy> list_ = UJ0i1l4S8sY(view_0, element, kLwWFaRuMWbZY9xc40pt2);
				Djbi1mmmiSZ(view_0, list_);
				Wapi182N927.Regenerate();
				Dictionary<string, XYZ> dictionary_ = null;
				if (tkwi15DoEAy.IsCreateBendingDetail)
				{
					dictionary_ = KyCi1TYmZ9F(view_0, list_, kLwWFaRuMWbZY9xc40pt2);
				}
				if (tkwi15DoEAy.IsTagBottomXRebar || tkwi15DoEAy.IsTagBottomYRebar || tkwi15DoEAy.IsTagTopXRebar || tkwi15DoEAy.IsTagTopYRebar)
				{
					a80i1NKWQKn(view_0, list_, kLwWFaRuMWbZY9xc40pt2, dictionary_);
				}
				if (tkwi15DoEAy.IsCreateBreakLine)
				{
					Mh8i1D5u2J4(view_0, kLwWFaRuMWbZY9xc40pt2);
				}
				if (elementId != null && elementId != ElementId.InvalidElementId)
				{
					try
					{
						view_0.ViewTemplateId = elementId;
						Wapi182N927.Regenerate();
					}
					catch
					{
					}
				}
				HRViufba5Jg(view_0);
				Djbi1mmmiSZ(view_0, list_);
				bRCi1jqJuND(view_0, list_);
				transaction.Commit();
			}
			else
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, "Không tìm thấy móng trong View. Kiểm tra Type Name.");
				transaction.RollBack();
			}
		}
		catch (Exception ex)
		{
			if (transaction.GetStatus() == TransactionStatus.Started)
			{
				transaction.RollBack();
			}
			TaskDialog.Show(Strings.Common_Dialog_Error, "MBCT Móng Cọc: " + ex.Message + "\n\n" + ex.StackTrace);
		}
	}

	private static void HRViufba5Jg(View view_0)
	{
		if (view_0 == null)
		{
			return;
		}
		BuiltInCategory[] array = new BuiltInCategory[6]
		{
			BuiltInCategory.OST_Rebar,
			BuiltInCategory.OST_RebarTags,
			BuiltInCategory.OST_RebarBendingDetails,
			BuiltInCategory.OST_StructuralFoundation,
			BuiltInCategory.OST_Grids,
			BuiltInCategory.OST_Dimensions
		};
		foreach (BuiltInCategory categoryId in array)
		{
			try
			{
				view_0.SetCategoryHidden(new ElementId(categoryId), hide: false);
			}
			catch
			{
			}
		}
	}

	private void K8CiuIBaOcc(View view_0)
	{
		List<ElementId> list = new List<ElementId>();
		if (tkwi15DoEAy.CleanupTags)
		{
			ICollection<ElementId> collection = new FilteredElementCollector(Wapi182N927, view_0.Id).OfClass(typeof(IndependentTag)).ToElementIds();
			list.AddRange(collection);
		}
		if (tkwi15DoEAy.CleanupDimensions)
		{
			ICollection<ElementId> collection2 = new FilteredElementCollector(Wapi182N927, view_0.Id).OfClass(typeof(Dimension)).ToElementIds();
			list.AddRange(collection2);
		}
		if (tkwi15DoEAy.CleanupDetailLines)
		{
			ICollection<ElementId> collection3 = new FilteredElementCollector(Wapi182N927, view_0.Id).OfClass(typeof(CurveElement)).OfCategory(BuiltInCategory.OST_Lines).ToElementIds();
			list.AddRange(collection3);
		}
		if (tkwi15DoEAy.CleanupDetailComponents)
		{
			ICollection<ElementId> collection4 = new FilteredElementCollector(Wapi182N927, view_0.Id).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_DetailComponents).ToElementIds();
			list.AddRange(collection4);
		}
		foreach (ElementId item in list)
		{
			try
			{
				Wapi182N927.Delete(item);
			}
			catch
			{
			}
		}
	}

	private double Mbdiuy1rOiJ(Element element_1, View view_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_1.get_BoundingBox(view_0);
		if (boundingBoxXYZ != null)
		{
			return (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) / 0.0032808398950131233;
		}
		return 0.0;
	}

	private bool mswiuSYt5WZ(Element element_1)
	{
		string string_ = element_1?.Name + " " + Wapi182N927.GetElement(element_1.GetTypeId())?.Name;
		FamilyInstance obj = element_1 as FamilyInstance;
		object obj2;
		if (obj != null)
		{
			FamilySymbol symbol = obj.Symbol;
			if (symbol == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = symbol.FamilyName;
				if (obj2 != null)
				{
					goto IL_0081;
				}
			}
		}
		else
		{
			obj2 = null;
		}
		ElementType obj3 = Wapi182N927.GetElement(element_1.GetTypeId()) as ElementType;
		if (obj3 != null)
		{
			obj2 = obj3.FamilyName;
			if (obj2 != null)
			{
				goto IL_0081;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "";
		goto IL_0081;
		IL_0081:
		string string_2 = (string)obj2;
		return McnMongCocAnnotator.lTriGAyR1yp(string_, string_2);
	}

	private bool WBmiuWANDLC(Element element_1)
	{
		string name = element_1.Name;
		Element element = Wapi182N927.GetElement(element_1.GetTypeId());
		object obj;
		if (element != null)
		{
			obj = element.Name;
			if (obj != null)
			{
				goto IL_0029;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_0029;
		IL_0029:
		string text = (string)obj;
		if (name.IndexOf("Coc", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Cọc", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("Pile", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Coc", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Cọc", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return true;
		}
		return text.IndexOf("Pile", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private Element Iexiu8FmCtt(View view_0)
	{
		if (TargetFoundationElementId != null && TargetFoundationElementId != ElementId.InvalidElementId)
		{
			Element element = Wapi182N927.GetElement(TargetFoundationElementId);
			if (element != null && element.get_BoundingBox(view_0) != null)
			{
				return element;
			}
		}
		return AyRiu5RftSA(view_0);
	}

	private Element AyRiu5RftSA(View view_0)
	{
		List<Element> source = (from e in (from e in new FilteredElementCollector(Wapi182N927, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements()
				where !mswiuSYt5WZ(e)
				select e).ToList()
			where Mbdiuy1rOiJ(e, view_0) >= 150.0
			select e).ToList();
		if (!string.IsNullOrEmpty(tkwi15DoEAy.SelectedFoundationTypeName))
		{
			List<Element> list = source.Where((Element e) =>
			{
				if (e.Name == tkwi15DoEAy.SelectedFoundationTypeName)
				{
					return true;
				}
				Element element = Wapi182N927.GetElement(e.GetTypeId());
				object obj;
				if (element == null)
				{
					obj = null;
				}
				else
				{
					obj = element.Name;
					if (obj != null)
					{
						goto IL_004a;
					}
				}
				obj = "";
				goto IL_004a;
				IL_004a:
				return (string?)obj == tkwi15DoEAy.SelectedFoundationTypeName;
			}).ToList();
			if (list.Any())
			{
				source = list;
			}
		}
		return source.OrderByDescending((Element e) =>
		{
			BoundingBoxXYZ boundingBoxXYZ = e.get_BoundingBox(view_0);
			return (boundingBoxXYZ != null) ? ((boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y)) : 0.0;
		}).FirstOrDefault();
	}

	private Element icaiuuixS45(View view_0, Element element_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_1.get_BoundingBox(view_0);
		if (boundingBoxXYZ != null)
		{
			double UchR1TnDKFq = (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0;
			double pxvR13NeFo8 = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
			return (from e in new FilteredElementCollector(Wapi182N927, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements()
				where !mswiuSYt5WZ(e) && e.Id != element_1.Id
				where Mbdiuy1rOiJ(e, view_0) < 150.0
				select e).ToList().OrderBy((Element e) =>
			{
				BoundingBoxXYZ boundingBoxXYZ2 = e.get_BoundingBox(view_0);
				if (boundingBoxXYZ2 == null)
				{
					return double.MaxValue;
				}
				double num = (boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) / 2.0;
				double num2 = (boundingBoxXYZ2.Min.Y + boundingBoxXYZ2.Max.Y) / 2.0;
				return Math.Sqrt(Math.Pow(num - UchR1TnDKFq, 2.0) + Math.Pow(num2 - pxvR13NeFo8, 2.0));
			}).FirstOrDefault();
		}
		return null;
	}

	private kLwWFaRuMWbZY9xc40pt CUViu1g4wfV(View view_0, Element element_1)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_1.get_BoundingBox(view_0);
		if (boundingBoxXYZ != null)
		{
			kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt2 = new kLwWFaRuMWbZY9xc40pt
			{
				BBox = boundingBoxXYZ,
				MinX = boundingBoxXYZ.Min.X,
				MaxX = boundingBoxXYZ.Max.X,
				MinY = boundingBoxXYZ.Min.Y,
				MaxY = boundingBoxXYZ.Max.Y,
				Foundation = element_1
			};
			if (!tkwi15DoEAy.IsAutoRotateDim || !(element_1 is FamilyInstance familyInstance))
			{
				if (!tkwi15DoEAy.IsAutoRotateDim)
				{
					double manualDirectionX = tkwi15DoEAy.ManualDirectionX;
					double manualDirectionY = tkwi15DoEAy.ManualDirectionY;
					XYZ xYZ = new XYZ(manualDirectionX, manualDirectionY, 0.0);
					if (!(xYZ.GetLength() <= 0.001) && (!(Math.Abs(manualDirectionX - 1.0) < 0.001) || !(Math.Abs(manualDirectionY) < 0.001)))
					{
						kLwWFaRuMWbZY9xc40pt2.LocalX = xYZ.Normalize();
						kLwWFaRuMWbZY9xc40pt2.LocalY = new XYZ(0.0 - kLwWFaRuMWbZY9xc40pt2.LocalX.Y, kLwWFaRuMWbZY9xc40pt2.LocalX.X, 0.0);
					}
				}
			}
			else
			{
				try
				{
					Transform transform = familyInstance.GetTransform();
					XYZ xYZ2 = new XYZ(transform.BasisX.X, transform.BasisX.Y, 0.0);
					XYZ xYZ3 = new XYZ(transform.BasisY.X, transform.BasisY.Y, 0.0);
					if (xYZ2.GetLength() > 0.001 && xYZ3.GetLength() > 0.001)
					{
						kLwWFaRuMWbZY9xc40pt2.LocalX = xYZ2.Normalize();
						kLwWFaRuMWbZY9xc40pt2.LocalY = xYZ3.Normalize();
					}
				}
				catch
				{
				}
			}
			try
			{
				cCBiu7AeGCO(view_0, element_1, kLwWFaRuMWbZY9xc40pt2);
			}
			catch
			{
			}
			try
			{
				XYZ SMfR1DcVBAg = kLwWFaRuMWbZY9xc40pt2.LocalX;
				XYZ FJgR1bULT5p = kLwWFaRuMWbZY9xc40pt2.LocalY;
				XYZ[] source = new XYZ[4]
				{
					new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, 0.0),
					new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Min.Y, 0.0),
					new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y, 0.0),
					new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, 0.0)
				};
				kLwWFaRuMWbZY9xc40pt2.LocalMinProjX = source.Min((XYZ c) => c.DotProduct(SMfR1DcVBAg));
				kLwWFaRuMWbZY9xc40pt2.LocalMaxProjX = source.Max((XYZ c) => c.DotProduct(SMfR1DcVBAg));
				kLwWFaRuMWbZY9xc40pt2.LocalMinProjY = source.Min((XYZ c) => c.DotProduct(FJgR1bULT5p));
				kLwWFaRuMWbZY9xc40pt2.LocalMaxProjY = source.Max((XYZ c) => c.DotProduct(FJgR1bULT5p));
				if (kLwWFaRuMWbZY9xc40pt2.AllVerticalEdgeRefs.Count >= 2)
				{
					kLwWFaRuMWbZY9xc40pt2.LocalMinProjX = kLwWFaRuMWbZY9xc40pt2.AllVerticalEdgeRefs.Min((WOTJ1BRu5ZxMGOkAgDiI e) => e.Position);
					kLwWFaRuMWbZY9xc40pt2.LocalMaxProjX = kLwWFaRuMWbZY9xc40pt2.AllVerticalEdgeRefs.Max((WOTJ1BRu5ZxMGOkAgDiI e) => e.Position);
				}
				if (kLwWFaRuMWbZY9xc40pt2.AllHorizontalEdgeRefs.Count >= 2)
				{
					kLwWFaRuMWbZY9xc40pt2.LocalMinProjY = kLwWFaRuMWbZY9xc40pt2.AllHorizontalEdgeRefs.Min((WOTJ1BRu5ZxMGOkAgDiI e) => e.Position);
					kLwWFaRuMWbZY9xc40pt2.LocalMaxProjY = kLwWFaRuMWbZY9xc40pt2.AllHorizontalEdgeRefs.Max((WOTJ1BRu5ZxMGOkAgDiI e) => e.Position);
				}
			}
			catch
			{
			}
			try
			{
				Element element = icaiuuixS45(view_0, element_1);
				if (element != null)
				{
					kLwWFaRuMWbZY9xc40pt2.LeanConcrete = element;
					BoundingBoxXYZ boundingBoxXYZ2 = element.get_BoundingBox(view_0);
					if (boundingBoxXYZ2 != null)
					{
						kLwWFaRuMWbZY9xc40pt2.LcMinX = boundingBoxXYZ2.Min.X;
						kLwWFaRuMWbZY9xc40pt2.LcMaxX = boundingBoxXYZ2.Max.X;
						kLwWFaRuMWbZY9xc40pt2.LcMinY = boundingBoxXYZ2.Min.Y;
						kLwWFaRuMWbZY9xc40pt2.LcMaxY = boundingBoxXYZ2.Max.Y;
					}
					LsYiuOfnjoW(view_0, element, kLwWFaRuMWbZY9xc40pt2);
				}
			}
			catch
			{
			}
			try
			{
				CtRiuKSk87u(view_0, kLwWFaRuMWbZY9xc40pt2);
			}
			catch
			{
			}
			try
			{
				kTBiuEZcOS9(view_0, element_1, kLwWFaRuMWbZY9xc40pt2);
			}
			catch
			{
			}
			return kLwWFaRuMWbZY9xc40pt2;
		}
		return null;
	}

	private void cCBiu7AeGCO(View view_0, Element element_1, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		y9Eiuq6nfIX(view_0, element_1, (Solid solid) =>
		{
			clJiugUJSeU(solid, kLwWFaRuMWbZY9xc40pt_0);
		});
	}

	private void LsYiuOfnjoW(View view_0, Element element_1, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		y9Eiuq6nfIX(view_0, element_1, (Solid solid) =>
		{
			cQJiuaYHp4S(solid, kLwWFaRuMWbZY9xc40pt_0);
		});
	}

	private void y9Eiuq6nfIX(View view_0, Element element_1, Action<Solid> action_0)
	{
		GeometryElement geometryElement = element_1.get_Geometry(new Options
		{
			ComputeReferences = true,
			View = view_0,
			IncludeNonVisibleObjects = false
		});
		if (geometryElement == null)
		{
			return;
		}
		foreach (GeometryObject item in geometryElement)
		{
			Solid solid = item as Solid;
			if (!(solid == null))
			{
				if (solid.Volume > 0.0)
				{
					action_0(solid);
				}
			}
			else
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryInstance.GetInstanceGeometry())
				{
					if (item2 is Solid { Volume: >0.0 } solid2)
					{
						action_0(solid2);
					}
				}
			}
		}
	}

	private void clJiugUJSeU(Solid solid_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		XYZ localX = kLwWFaRuMWbZY9xc40pt_0.LocalX;
		XYZ localY = kLwWFaRuMWbZY9xc40pt_0.LocalY;
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		foreach (Face face2 in solid_0.Faces)
		{
			if (!(face2 is PlanarFace { FaceNormal: var faceNormal } planarFace))
			{
				continue;
			}
			double num5 = faceNormal.DotProduct(localX);
			double num6 = faceNormal.DotProduct(localY);
			double num7 = Math.Abs(faceNormal.Z);
			if (num7 >= 0.1 || !(Math.Abs(Math.Abs(num5) - 1.0) < 0.2) || !(Math.Abs(num6) < 0.3))
			{
				if (!(num7 < 0.1) || !(Math.Abs(Math.Abs(num6) - 1.0) < 0.2) || !(Math.Abs(num5) < 0.3))
				{
					continue;
				}
				double num8 = planarFace.Origin.DotProduct(localY);
				int normalSign = ((!(num6 <= 0.0)) ? 1 : (-1));
				double num9 = double.MaxValue;
				double num10 = double.MinValue;
				foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
				{
					foreach (Edge item in edgeLoop)
					{
						foreach (XYZ item2 in item.Tessellate())
						{
							double num11 = item2.DotProduct(localX);
							if (!(num11 >= num9))
							{
								num9 = num11;
							}
							if (num11 > num10)
							{
								num10 = num11;
							}
						}
					}
				}
				kLwWFaRuMWbZY9xc40pt_0.AllHorizontalEdgeRefs.Add(new WOTJ1BRu5ZxMGOkAgDiI
				{
					Position = num8,
					Ref = planarFace.Reference,
					ExtentMin = num9,
					ExtentMax = num10,
					NormalSign = normalSign
				});
				if (num6 <= 0.0)
				{
					if (kLwWFaRuMWbZY9xc40pt_0.BottomRef == null || num8 < num3)
					{
						num3 = num8;
						kLwWFaRuMWbZY9xc40pt_0.BottomRef = planarFace.Reference;
					}
				}
				else if (kLwWFaRuMWbZY9xc40pt_0.TopRef == null || num8 > num4)
				{
					num4 = num8;
					kLwWFaRuMWbZY9xc40pt_0.TopRef = planarFace.Reference;
				}
				continue;
			}
			double num12 = planarFace.Origin.DotProduct(localX);
			int normalSign2 = ((!(num5 <= 0.0)) ? 1 : (-1));
			double num13 = double.MaxValue;
			double num14 = double.MinValue;
			foreach (EdgeArray edgeLoop2 in planarFace.EdgeLoops)
			{
				foreach (Edge item3 in edgeLoop2)
				{
					foreach (XYZ item4 in item3.Tessellate())
					{
						double num15 = item4.DotProduct(localY);
						if (!(num15 >= num13))
						{
							num13 = num15;
						}
						if (num15 > num14)
						{
							num14 = num15;
						}
					}
				}
			}
			kLwWFaRuMWbZY9xc40pt_0.AllVerticalEdgeRefs.Add(new WOTJ1BRu5ZxMGOkAgDiI
			{
				Position = num12,
				Ref = planarFace.Reference,
				ExtentMin = num13,
				ExtentMax = num14,
				NormalSign = normalSign2
			});
			if (num5 >= 0.0)
			{
				if (kLwWFaRuMWbZY9xc40pt_0.RightRef == null || num12 > num2)
				{
					num2 = num12;
					kLwWFaRuMWbZY9xc40pt_0.RightRef = planarFace.Reference;
				}
			}
			else if (kLwWFaRuMWbZY9xc40pt_0.LeftRef == null || num12 < num)
			{
				num = num12;
				kLwWFaRuMWbZY9xc40pt_0.LeftRef = planarFace.Reference;
			}
		}
		kLwWFaRuMWbZY9xc40pt_0.AllVerticalEdgeRefs = kLwWFaRuMWbZY9xc40pt_0.AllVerticalEdgeRefs.OrderBy((WOTJ1BRu5ZxMGOkAgDiI e) => e.Position).ToList();
		kLwWFaRuMWbZY9xc40pt_0.AllHorizontalEdgeRefs = kLwWFaRuMWbZY9xc40pt_0.AllHorizontalEdgeRefs.OrderBy((WOTJ1BRu5ZxMGOkAgDiI e) => e.Position).ToList();
		foreach (Edge edge in solid_0.Edges)
		{
			Curve curve = edge.AsCurve();
			if (curve == null)
			{
				continue;
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			if (!(Math.Abs(endPoint.X - endPoint2.X) < 0.001) || !(Math.Abs(endPoint.Y - endPoint2.Y) < 0.001) || !(Math.Abs(endPoint.Z - endPoint2.Z) > 0.01))
			{
				continue;
			}
			double dOwR1fjdd1g = endPoint.DotProduct(localX);
			double M7ER1IPxZQc = endPoint.DotProduct(localY);
			if (kLwWFaRuMWbZY9xc40pt_0.CornerEdgeRefs.Any((xII7n5RugbIB8Cbk6HFH c) => !(Math.Abs(c.X - dOwR1fjdd1g) >= 0.001) && Math.Abs(c.Y - M7ER1IPxZQc) < 0.001))
			{
				continue;
			}
			bool isOnTop = false;
			bool isOnBottom = false;
			bool isOnLeft = false;
			bool isOnRight = false;
			double num16 = 0.1;
			try
			{
				for (int num17 = 0; num17 < 2; num17++)
				{
					Face face = edge.GetFace(num17);
					if (!(face == null) && face is PlanarFace { FaceNormal: var faceNormal2 } && Math.Abs(faceNormal2.Z) <= 0.5)
					{
						double num18 = faceNormal2.DotProduct(localX);
						double num19 = faceNormal2.DotProduct(localY);
						if (!(num19 <= num16))
						{
							isOnTop = true;
						}
						if (!(num19 >= 0.0 - num16))
						{
							isOnBottom = true;
						}
						if (!(num18 >= 0.0 - num16))
						{
							isOnLeft = true;
						}
						if (num18 > num16)
						{
							isOnRight = true;
						}
					}
				}
			}
			catch
			{
			}
			kLwWFaRuMWbZY9xc40pt_0.CornerEdgeRefs.Add(new xII7n5RugbIB8Cbk6HFH
			{
				X = dOwR1fjdd1g,
				Y = M7ER1IPxZQc,
				Ref = edge.Reference,
				IsOnTop = isOnTop,
				IsOnBottom = isOnBottom,
				IsOnLeft = isOnLeft,
				IsOnRight = isOnRight
			});
		}
		List<double> GYRR1rHOEJ2 = kLwWFaRuMWbZY9xc40pt_0.AllVerticalEdgeRefs.Select((WOTJ1BRu5ZxMGOkAgDiI e) => e.Position).ToList();
		List<double> lY0R10F3xvr = kLwWFaRuMWbZY9xc40pt_0.AllHorizontalEdgeRefs.Select((WOTJ1BRu5ZxMGOkAgDiI e) => e.Position).ToList();
		double CXeR1XvrGg5 = 0.05;
		kLwWFaRuMWbZY9xc40pt_0.CornerEdgeRefs = kLwWFaRuMWbZY9xc40pt_0.CornerEdgeRefs.Where((xII7n5RugbIB8Cbk6HFH c) =>
		{
			bool flag = GYRR1rHOEJ2.Any((double x) => Math.Abs(x - c.X) < CXeR1XvrGg5);
			bool flag2 = lY0R10F3xvr.Any((double y) => Math.Abs(y - c.Y) < CXeR1XvrGg5);
			return !flag || !flag2;
		}).ToList();
	}

	private void cQJiuaYHp4S(Solid solid_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		XYZ localX = kLwWFaRuMWbZY9xc40pt_0.LocalX;
		XYZ localY = kLwWFaRuMWbZY9xc40pt_0.LocalY;
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		foreach (Face face in solid_0.Faces)
		{
			if (!(face is PlanarFace { FaceNormal: var faceNormal } planarFace))
			{
				continue;
			}
			double num5 = faceNormal.DotProduct(localX);
			double num6 = faceNormal.DotProduct(localY);
			double num7 = Math.Abs(faceNormal.Z);
			if (num7 >= 0.1 || !(Math.Abs(Math.Abs(num5) - 1.0) < 0.2) || !(Math.Abs(num6) < 0.3))
			{
				if (!(num7 < 0.1) || !(Math.Abs(Math.Abs(num6) - 1.0) < 0.2) || !(Math.Abs(num5) < 0.3))
				{
					continue;
				}
				double num8 = planarFace.Origin.DotProduct(localY);
				if (num6 >= 0.0 || !(num8 < num3))
				{
					if (num6 > 0.0 && num8 > num4)
					{
						num4 = num8;
						kLwWFaRuMWbZY9xc40pt_0.LcTopRef = planarFace.Reference;
						kLwWFaRuMWbZY9xc40pt_0.LcMaxY = num8;
					}
				}
				else
				{
					num3 = num8;
					kLwWFaRuMWbZY9xc40pt_0.LcBottomRef = planarFace.Reference;
					kLwWFaRuMWbZY9xc40pt_0.LcMinY = num8;
				}
				continue;
			}
			double num9 = planarFace.Origin.DotProduct(localX);
			if (!(num5 < 0.0) || !(num9 < num))
			{
				if (num5 > 0.0 && num9 > num2)
				{
					num2 = num9;
					kLwWFaRuMWbZY9xc40pt_0.LcRightRef = planarFace.Reference;
					kLwWFaRuMWbZY9xc40pt_0.LcMaxX = num9;
				}
			}
			else
			{
				num = num9;
				kLwWFaRuMWbZY9xc40pt_0.LcLeftRef = planarFace.Reference;
				kLwWFaRuMWbZY9xc40pt_0.LcMinX = num9;
			}
		}
	}

	private void CtRiuKSk87u(View view_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		List<Grid> list = new FilteredElementCollector(Wapi182N927, view_0.Id).OfCategory(BuiltInCategory.OST_Grids).WhereElementIsNotElementType().Cast<Grid>()
			.ToList();
		double num = 2.0;
		XYZ localX = kLwWFaRuMWbZY9xc40pt_0.LocalX;
		XYZ localY = kLwWFaRuMWbZY9xc40pt_0.LocalY;
		foreach (Grid item in list)
		{
			Curve curve = item.Curve;
			if (curve == null)
			{
				continue;
			}
			XYZ xYZ = (curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize();
			XYZ endPoint = curve.GetEndPoint(0);
			double num2 = Math.Abs(xYZ.DotProduct(localY));
			double num3 = Math.Abs(xYZ.DotProduct(localX));
			if (num2 <= 0.7)
			{
				if (!(num3 > 0.7))
				{
					continue;
				}
				double num4 = endPoint.DotProduct(localY);
				if (num4 >= kLwWFaRuMWbZY9xc40pt_0.LocalMinProjY - num && num4 <= kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjY + num)
				{
					Reference reference = ((!(1.0 - num3 < 0.001)) ? null : new Reference(item));
					if (reference == null)
					{
						reference = gVLi1nmINkK(view_0, localY, num4, localX, (kLwWFaRuMWbZY9xc40pt_0.LocalMinProjX + kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjX) / 2.0);
					}
					if (reference != null)
					{
						kLwWFaRuMWbZY9xc40pt_0.HorizontalGrids.Add(new gkB6YyRuF4ByI7kDlAiG
						{
							Grid = item,
							Position = num4,
							Ref = reference
						});
					}
				}
				continue;
			}
			double num5 = endPoint.DotProduct(localX);
			if (num5 >= kLwWFaRuMWbZY9xc40pt_0.LocalMinProjX - num && num5 <= kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjX + num)
			{
				Reference reference2 = ((1.0 - num2 < 0.001) ? new Reference(item) : null);
				if (reference2 == null)
				{
					reference2 = gVLi1nmINkK(view_0, localX, num5, localY, (kLwWFaRuMWbZY9xc40pt_0.LocalMinProjY + kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjY) / 2.0);
				}
				if (reference2 != null)
				{
					kLwWFaRuMWbZY9xc40pt_0.VerticalGrids.Add(new gkB6YyRuF4ByI7kDlAiG
					{
						Grid = item,
						Position = num5,
						Ref = reference2
					});
				}
			}
		}
		kLwWFaRuMWbZY9xc40pt_0.VerticalGrids = kLwWFaRuMWbZY9xc40pt_0.VerticalGrids.OrderBy((gkB6YyRuF4ByI7kDlAiG g) => g.Position).ToList();
		kLwWFaRuMWbZY9xc40pt_0.HorizontalGrids = kLwWFaRuMWbZY9xc40pt_0.HorizontalGrids.OrderBy((gkB6YyRuF4ByI7kDlAiG g) => g.Position).ToList();
	}

	private void kTBiuEZcOS9(View view_0, Element element_1, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		List<BuiltInCategory> list = new List<BuiltInCategory>
		{
			BuiltInCategory.OST_StructuralFoundation,
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_GenericModel,
			BuiltInCategory.OST_DetailComponents
		};
		List<Element> list2 = new List<Element>();
		foreach (BuiltInCategory item in list)
		{
			try
			{
				IList<Element> collection = new FilteredElementCollector(Wapi182N927, view_0.Id).OfCategory(item).WhereElementIsNotElementType().ToElements();
				list2.AddRange(collection);
			}
			catch
			{
			}
		}
		if (!list2.Any((Element e) => e.Id != element_1.Id && (kLwWFaRuMWbZY9xc40pt_0.LeanConcrete == null || e.Id != kLwWFaRuMWbZY9xc40pt_0.LeanConcrete.Id)))
		{
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = element_1.get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(boundingBoxXYZ.Min - new XYZ(2.0, 2.0, 15.0), boundingBoxXYZ.Max + new XYZ(2.0, 2.0, 5.0)));
					IList<Element> collection2 = new FilteredElementCollector(Wapi182N927).OfCategory(BuiltInCategory.OST_StructuralFoundation).WherePasses(filter).WhereElementIsNotElementType()
						.ToElements();
					list2.AddRange(collection2);
					IList<Element> collection3 = new FilteredElementCollector(Wapi182N927).OfCategory(BuiltInCategory.OST_StructuralColumns).WherePasses(filter).WhereElementIsNotElementType()
						.ToElements();
					list2.AddRange(collection3);
				}
			}
			catch
			{
			}
		}
		foreach (Element item2 in list2.Where((Element e) =>
		{
			if (e.Id == element_1.Id)
			{
				return false;
			}
			if (kLwWFaRuMWbZY9xc40pt_0.LeanConcrete != null && e.Id == kLwWFaRuMWbZY9xc40pt_0.LeanConcrete.Id)
			{
				return false;
			}
			string text = e.Name ?? "";
			Element element = Wapi182N927.GetElement(e.GetTypeId());
			object obj3;
			if (element != null)
			{
				obj3 = element.Name;
				if (obj3 != null)
				{
					goto IL_0100;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "";
			goto IL_0100;
			IL_0100:
			string text2 = (string)obj3;
			FamilyInstance obj4 = e as FamilyInstance;
			object obj5;
			if (obj4 != null)
			{
				FamilySymbol symbol = obj4.Symbol;
				if (symbol != null)
				{
					obj5 = symbol.FamilyName;
					if (obj5 != null)
					{
						goto IL_0123;
					}
				}
				else
				{
					obj5 = null;
				}
			}
			else
			{
				obj5 = null;
			}
			obj5 = "";
			goto IL_0123;
			IL_0123:
			string text3 = (string)obj5;
			if (text.IndexOf("Coc", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Cọc", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Pile", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("Coc", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("Cọc", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("Pile", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("Coc", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("Cọc", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("Pile", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			BoundingBoxXYZ boundingBoxXYZ3 = e.get_BoundingBox(view_0) ?? e.get_BoundingBox((View)null);
			if (boundingBoxXYZ3 != null)
			{
				double num4 = Math.Abs(boundingBoxXYZ3.Max.X - boundingBoxXYZ3.Min.X);
				double num5 = Math.Abs(boundingBoxXYZ3.Max.Y - boundingBoxXYZ3.Min.Y);
				double num6 = num4 * num5;
				if (!(num6 <= 0.001) && num6 < 21.527820833419444)
				{
					return true;
				}
			}
			return false;
		}).ToList())
		{
			XYZ xYZ = null;
			if (!(item2.Location is LocationPoint locationPoint))
			{
				BoundingBoxXYZ boundingBoxXYZ2 = item2.get_BoundingBox(view_0) ?? item2.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					xYZ = new XYZ((boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) / 2.0, (boundingBoxXYZ2.Min.Y + boundingBoxXYZ2.Max.Y) / 2.0, boundingBoxXYZ2.Max.Z);
				}
			}
			else
			{
				xYZ = locationPoint.Point;
			}
			if (xYZ != null)
			{
				XYZ xYZ2 = new XYZ(xYZ.X, xYZ.Y, 0.0);
				double num = xYZ2.DotProduct(kLwWFaRuMWbZY9xc40pt_0.LocalX);
				double num2 = xYZ2.DotProduct(kLwWFaRuMWbZY9xc40pt_0.LocalY);
				double num3 = 1.5;
				if (num >= kLwWFaRuMWbZY9xc40pt_0.LocalMinProjX - num3 && num <= kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjX + num3 && num2 >= kLwWFaRuMWbZY9xc40pt_0.LocalMinProjY - num3 && num2 <= kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjY + num3)
				{
					kLwWFaRuMWbZY9xc40pt_0.PilePositions.Add(new XYZ(xYZ.X, xYZ.Y, xYZ.Z));
				}
			}
		}
	}

	private void wwsiu4bejWE(View view_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		DimensionType dimensionType_ = YsIi1UBgEl1();
		double double_ = R0di1L5xfPG(dimensionType_) * (double)view_0.Scale;
		if (tkwi15DoEAy.IsCreateGridDim)
		{
			TLOiuoq59jF(view_0, kLwWFaRuMWbZY9xc40pt_0, dimensionType_, double_);
			ajFiukc0wXY(view_0, kLwWFaRuMWbZY9xc40pt_0, dimensionType_, double_);
		}
		if (tkwi15DoEAy.IsCreatePileDim)
		{
			EvniuApGIlF(view_0, kLwWFaRuMWbZY9xc40pt_0, dimensionType_, double_);
			hpdiuFgTjdX(view_0, kLwWFaRuMWbZY9xc40pt_0, dimensionType_, double_);
		}
		if (tkwi15DoEAy.IsCreateGridDimTopRight)
		{
			c44iuYbr5Pi(view_0, kLwWFaRuMWbZY9xc40pt_0, dimensionType_, double_);
			tWViudPcZpP(view_0, kLwWFaRuMWbZY9xc40pt_0, dimensionType_, double_);
		}
		if (tkwi15DoEAy.IsCreateOuterDim)
		{
			Lv8iupMMaQl(view_0, kLwWFaRuMWbZY9xc40pt_0, dimensionType_, double_);
			bu0iutSPebW(view_0, kLwWFaRuMWbZY9xc40pt_0, dimensionType_, double_);
		}
	}

	private void TLOiuoq59jF(View view_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0, DimensionType dimensionType_0, double double_0)
	{
		if (kLwWFaRuMWbZY9xc40pt_0.AllVerticalEdgeRefs.Count < 2 && (kLwWFaRuMWbZY9xc40pt_0.LeftRef == null || kLwWFaRuMWbZY9xc40pt_0.RightRef == null))
		{
			return;
		}
		try
		{
			XYZ localX = kLwWFaRuMWbZY9xc40pt_0.LocalX;
			XYZ localY = kLwWFaRuMWbZY9xc40pt_0.LocalY;
			if (kLwWFaRuMWbZY9xc40pt_0.LeanConcrete != null)
			{
				_ = kLwWFaRuMWbZY9xc40pt_0.LcMinX;
			}
			else
			{
				_ = kLwWFaRuMWbZY9xc40pt_0.LocalMinProjX;
			}
			if (kLwWFaRuMWbZY9xc40pt_0.LeanConcrete == null)
			{
				_ = kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjX;
			}
			else
			{
				_ = kLwWFaRuMWbZY9xc40pt_0.LcMaxX;
			}
			double num = tkwi15DoEAy.GridDimOffsetBottom * 0.0032808398950131233;
			XYZ xYZ = kLwWFaRuMWbZY9xc40pt_0.LocalCenterWorld - localY * (kLwWFaRuMWbZY9xc40pt_0.LocalHeight / 2.0 + num);
			Line line = Line.CreateBound(xYZ - localX * (kLwWFaRuMWbZY9xc40pt_0.LocalWidth + 2.0), xYZ + localX * (kLwWFaRuMWbZY9xc40pt_0.LocalWidth + 2.0));
			List<(double, Reference)> list = new List<(double, Reference)>();
			if (kLwWFaRuMWbZY9xc40pt_0.LcLeftRef != null)
			{
				list.Add((kLwWFaRuMWbZY9xc40pt_0.LcMinX, kLwWFaRuMWbZY9xc40pt_0.LcLeftRef));
			}
			List<double> source = (from h in kLwWFaRuMWbZY9xc40pt_0.AllHorizontalEdgeRefs
				where h.NormalSign < 0
				select h.Position).Distinct().ToList();
			double CygR1ONKXFD = 0.05;
			foreach (WOTJ1BRu5ZxMGOkAgDiI vw5R1grk5ZL in kLwWFaRuMWbZY9xc40pt_0.AllVerticalEdgeRefs)
			{
				if (source.Any((double y) => Math.Abs(vw5R1grk5ZL.ExtentMin - y) < CygR1ONKXFD))
				{
					list.Add((vw5R1grk5ZL.Position, vw5R1grk5ZL.Ref));
				}
			}
			foreach (xII7n5RugbIB8Cbk6HFH cornerEdgeRef in kLwWFaRuMWbZY9xc40pt_0.CornerEdgeRefs)
			{
				if (cornerEdgeRef.Ref != null && cornerEdgeRef.IsOnBottom)
				{
					list.Add((cornerEdgeRef.X, cornerEdgeRef.Ref));
				}
			}
			if (kLwWFaRuMWbZY9xc40pt_0.VerticalGrids != null)
			{
				foreach (gkB6YyRuF4ByI7kDlAiG verticalGrid in kLwWFaRuMWbZY9xc40pt_0.VerticalGrids)
				{
					list.Add((verticalGrid.Position, verticalGrid.Ref));
				}
			}
			if (kLwWFaRuMWbZY9xc40pt_0.LcRightRef != null)
			{
				list.Add((kLwWFaRuMWbZY9xc40pt_0.LcMaxX, kLwWFaRuMWbZY9xc40pt_0.LcRightRef));
			}
			list = list.OrderBy(((double pos, Reference r) r) => r.pos).ToList();
			ReferenceArray referenceArray = new ReferenceArray();
			double num2 = double.MinValue;
			foreach (var (num3, item) in list)
			{
				if (Math.Abs(num3 - num2) > 0.001)
				{
					referenceArray.Append(item);
					num2 = num3;
				}
			}
			if (referenceArray.Size >= 2)
			{
				Wapi182N927.Create.NewDimension(view_0, line, referenceArray, dimensionType_0);
			}
		}
		catch
		{
		}
	}

	private void ajFiukc0wXY(View view_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0, DimensionType dimensionType_0, double double_0)
	{
		if (kLwWFaRuMWbZY9xc40pt_0.AllHorizontalEdgeRefs.Count < 2 && (kLwWFaRuMWbZY9xc40pt_0.BottomRef == null || kLwWFaRuMWbZY9xc40pt_0.TopRef == null))
		{
			return;
		}
		try
		{
			XYZ localX = kLwWFaRuMWbZY9xc40pt_0.LocalX;
			XYZ localY = kLwWFaRuMWbZY9xc40pt_0.LocalY;
			if (kLwWFaRuMWbZY9xc40pt_0.LeanConcrete != null)
			{
				_ = kLwWFaRuMWbZY9xc40pt_0.LcMinY;
			}
			else
			{
				_ = kLwWFaRuMWbZY9xc40pt_0.LocalMinProjY;
			}
			if (kLwWFaRuMWbZY9xc40pt_0.LeanConcrete != null)
			{
				_ = kLwWFaRuMWbZY9xc40pt_0.LcMaxY;
			}
			else
			{
				_ = kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjY;
			}
			double num = tkwi15DoEAy.GridDimOffsetLeft * 0.0032808398950131233;
			XYZ xYZ = kLwWFaRuMWbZY9xc40pt_0.LocalCenterWorld - localX * (kLwWFaRuMWbZY9xc40pt_0.LocalWidth / 2.0 + num);
			Line line = Line.CreateBound(xYZ - localY * (kLwWFaRuMWbZY9xc40pt_0.LocalHeight + 2.0), xYZ + localY * (kLwWFaRuMWbZY9xc40pt_0.LocalHeight + 2.0));
			List<(double, Reference)> list = new List<(double, Reference)>();
			if (kLwWFaRuMWbZY9xc40pt_0.LcBottomRef != null)
			{
				list.Add((kLwWFaRuMWbZY9xc40pt_0.LcMinY, kLwWFaRuMWbZY9xc40pt_0.LcBottomRef));
			}
			List<double> source = (from v in kLwWFaRuMWbZY9xc40pt_0.AllVerticalEdgeRefs
				where v.NormalSign < 0
				select v.Position).Distinct().ToList();
			double wTdR1K5vtO3 = 0.05;
			foreach (WOTJ1BRu5ZxMGOkAgDiI OgvR148CTr4 in kLwWFaRuMWbZY9xc40pt_0.AllHorizontalEdgeRefs)
			{
				if (source.Any((double x) => Math.Abs(OgvR148CTr4.ExtentMin - x) < wTdR1K5vtO3))
				{
					list.Add((OgvR148CTr4.Position, OgvR148CTr4.Ref));
				}
			}
			foreach (xII7n5RugbIB8Cbk6HFH cornerEdgeRef in kLwWFaRuMWbZY9xc40pt_0.CornerEdgeRefs)
			{
				if (cornerEdgeRef.Ref != null && cornerEdgeRef.IsOnLeft)
				{
					list.Add((cornerEdgeRef.Y, cornerEdgeRef.Ref));
				}
			}
			if (kLwWFaRuMWbZY9xc40pt_0.HorizontalGrids != null)
			{
				foreach (gkB6YyRuF4ByI7kDlAiG horizontalGrid in kLwWFaRuMWbZY9xc40pt_0.HorizontalGrids)
				{
					list.Add((horizontalGrid.Position, horizontalGrid.Ref));
				}
			}
			if (kLwWFaRuMWbZY9xc40pt_0.LcTopRef != null)
			{
				list.Add((kLwWFaRuMWbZY9xc40pt_0.LcMaxY, kLwWFaRuMWbZY9xc40pt_0.LcTopRef));
			}
			list = list.OrderBy(((double pos, Reference r) r) => r.pos).ToList();
			ReferenceArray referenceArray = new ReferenceArray();
			double num2 = double.MinValue;
			foreach (var (num3, item) in list)
			{
				if (Math.Abs(num3 - num2) > 0.001)
				{
					referenceArray.Append(item);
					num2 = num3;
				}
			}
			if (referenceArray.Size >= 2)
			{
				Wapi182N927.Create.NewDimension(view_0, line, referenceArray, dimensionType_0);
			}
		}
		catch
		{
		}
	}

	private void EvniuApGIlF(View view_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0, DimensionType dimensionType_0, double double_0)
	{
		if ((kLwWFaRuMWbZY9xc40pt_0.LeftRef == null || kLwWFaRuMWbZY9xc40pt_0.RightRef == null) && kLwWFaRuMWbZY9xc40pt_0.AllVerticalEdgeRefs.Count >= 2)
		{
			kLwWFaRuMWbZY9xc40pt_0.LeftRef = kLwWFaRuMWbZY9xc40pt_0.LeftRef ?? kLwWFaRuMWbZY9xc40pt_0.AllVerticalEdgeRefs.First().Ref;
			kLwWFaRuMWbZY9xc40pt_0.RightRef = kLwWFaRuMWbZY9xc40pt_0.RightRef ?? kLwWFaRuMWbZY9xc40pt_0.AllVerticalEdgeRefs.Last().Ref;
		}
		if (kLwWFaRuMWbZY9xc40pt_0.LeftRef == null || kLwWFaRuMWbZY9xc40pt_0.RightRef == null || kLwWFaRuMWbZY9xc40pt_0.PilePositions == null || kLwWFaRuMWbZY9xc40pt_0.PilePositions.Count == 0)
		{
			return;
		}
		try
		{
			XYZ ER3R1FKSLAH = kLwWFaRuMWbZY9xc40pt_0.LocalX;
			XYZ PWcR1YdNyfE = kLwWFaRuMWbZY9xc40pt_0.LocalY;
			List<double> list = (from x in kLwWFaRuMWbZY9xc40pt_0.PilePositions.Select((XYZ p) => new XYZ(p.X, p.Y, 0.0).DotProduct(ER3R1FKSLAH)).Distinct(new MmRgFNR1sHO29NPfcQYm(0.01))
				orderby x
				select x).ToList();
			if (list.Count == 0)
			{
				return;
			}
			double num = tkwi15DoEAy.PileDimOffsetTop * 0.0032808398950131233;
			XYZ xYZ = kLwWFaRuMWbZY9xc40pt_0.LocalCenterWorld + PWcR1YdNyfE * (kLwWFaRuMWbZY9xc40pt_0.LocalHeight / 2.0 + num);
			Line line = Line.CreateBound(xYZ - ER3R1FKSLAH * (kLwWFaRuMWbZY9xc40pt_0.LocalWidth + 2.0), xYZ + ER3R1FKSLAH * (kLwWFaRuMWbZY9xc40pt_0.LocalWidth + 2.0));
			ReferenceArray referenceArray = new ReferenceArray();
			referenceArray.Append(kLwWFaRuMWbZY9xc40pt_0.LeftRef);
			foreach (double CaPR1tCT1Ix in list)
			{
				List<XYZ> list2 = kLwWFaRuMWbZY9xc40pt_0.PilePositions.Where((XYZ p) => Math.Abs(new XYZ(p.X, p.Y, 0.0).DotProduct(ER3R1FKSLAH) - CaPR1tCT1Ix) < 0.05).ToList();
				double double_1 = ((list2.Count <= 0) ? ((kLwWFaRuMWbZY9xc40pt_0.LocalMinProjY + kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjY) / 2.0) : list2.Average((XYZ p) => new XYZ(p.X, p.Y, 0.0).DotProduct(PWcR1YdNyfE)));
				Reference reference = gVLi1nmINkK(view_0, ER3R1FKSLAH, CaPR1tCT1Ix, PWcR1YdNyfE, double_1);
				if (reference != null)
				{
					referenceArray.Append(reference);
				}
			}
			referenceArray.Append(kLwWFaRuMWbZY9xc40pt_0.RightRef);
			if (referenceArray.Size >= 2)
			{
				Wapi182N927.Create.NewDimension(view_0, line, referenceArray, dimensionType_0);
			}
		}
		catch
		{
		}
	}

	private void hpdiuFgTjdX(View view_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0, DimensionType dimensionType_0, double double_0)
	{
		if ((kLwWFaRuMWbZY9xc40pt_0.BottomRef == null || kLwWFaRuMWbZY9xc40pt_0.TopRef == null) && kLwWFaRuMWbZY9xc40pt_0.AllHorizontalEdgeRefs.Count >= 2)
		{
			kLwWFaRuMWbZY9xc40pt_0.BottomRef = kLwWFaRuMWbZY9xc40pt_0.BottomRef ?? kLwWFaRuMWbZY9xc40pt_0.AllHorizontalEdgeRefs.First().Ref;
			kLwWFaRuMWbZY9xc40pt_0.TopRef = kLwWFaRuMWbZY9xc40pt_0.TopRef ?? kLwWFaRuMWbZY9xc40pt_0.AllHorizontalEdgeRefs.Last().Ref;
		}
		if (kLwWFaRuMWbZY9xc40pt_0.BottomRef == null || kLwWFaRuMWbZY9xc40pt_0.TopRef == null || kLwWFaRuMWbZY9xc40pt_0.PilePositions == null || kLwWFaRuMWbZY9xc40pt_0.PilePositions.Count == 0)
		{
			return;
		}
		try
		{
			XYZ C6oR7H3bgNJ = kLwWFaRuMWbZY9xc40pt_0.LocalX;
			XYZ iLvR7saPBas = kLwWFaRuMWbZY9xc40pt_0.LocalY;
			List<double> list = (from y in kLwWFaRuMWbZY9xc40pt_0.PilePositions.Select((XYZ p) => new XYZ(p.X, p.Y, 0.0).DotProduct(iLvR7saPBas)).Distinct(new MmRgFNR1sHO29NPfcQYm(0.01))
				orderby y
				select y).ToList();
			if (list.Count == 0)
			{
				return;
			}
			double num = tkwi15DoEAy.PileDimOffsetRight * 0.0032808398950131233;
			XYZ xYZ = kLwWFaRuMWbZY9xc40pt_0.LocalCenterWorld + C6oR7H3bgNJ * (kLwWFaRuMWbZY9xc40pt_0.LocalWidth / 2.0 + num);
			Line line = Line.CreateBound(xYZ - iLvR7saPBas * (kLwWFaRuMWbZY9xc40pt_0.LocalHeight + 2.0), xYZ + iLvR7saPBas * (kLwWFaRuMWbZY9xc40pt_0.LocalHeight + 2.0));
			ReferenceArray referenceArray = new ReferenceArray();
			referenceArray.Append(kLwWFaRuMWbZY9xc40pt_0.BottomRef);
			foreach (double SxGR7CqnIeC in list)
			{
				List<XYZ> list2 = kLwWFaRuMWbZY9xc40pt_0.PilePositions.Where((XYZ p) => Math.Abs(new XYZ(p.X, p.Y, 0.0).DotProduct(iLvR7saPBas) - SxGR7CqnIeC) < 0.05).ToList();
				double double_1 = ((list2.Count <= 0) ? ((kLwWFaRuMWbZY9xc40pt_0.LocalMinProjX + kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjX) / 2.0) : list2.Average((XYZ p) => new XYZ(p.X, p.Y, 0.0).DotProduct(C6oR7H3bgNJ)));
				Reference reference = gVLi1nmINkK(view_0, iLvR7saPBas, SxGR7CqnIeC, C6oR7H3bgNJ, double_1);
				if (reference != null)
				{
					referenceArray.Append(reference);
				}
			}
			referenceArray.Append(kLwWFaRuMWbZY9xc40pt_0.TopRef);
			if (referenceArray.Size >= 2)
			{
				Wapi182N927.Create.NewDimension(view_0, line, referenceArray, dimensionType_0);
			}
		}
		catch
		{
		}
	}

	private void c44iuYbr5Pi(View view_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0, DimensionType dimensionType_0, double double_0)
	{
		if (kLwWFaRuMWbZY9xc40pt_0.AllVerticalEdgeRefs.Count < 2 && (kLwWFaRuMWbZY9xc40pt_0.LeftRef == null || kLwWFaRuMWbZY9xc40pt_0.RightRef == null))
		{
			return;
		}
		try
		{
			XYZ localX = kLwWFaRuMWbZY9xc40pt_0.LocalX;
			XYZ localY = kLwWFaRuMWbZY9xc40pt_0.LocalY;
			double num = tkwi15DoEAy.PileDimOffsetTop * 0.0032808398950131233;
			XYZ xYZ = kLwWFaRuMWbZY9xc40pt_0.LocalCenterWorld + localY * (kLwWFaRuMWbZY9xc40pt_0.LocalHeight / 2.0 + num + double_0);
			Line line = Line.CreateBound(xYZ - localX * (kLwWFaRuMWbZY9xc40pt_0.LocalWidth + 2.0), xYZ + localX * (kLwWFaRuMWbZY9xc40pt_0.LocalWidth + 2.0));
			List<(double, Reference)> list = new List<(double, Reference)>();
			List<double> source = (from h in kLwWFaRuMWbZY9xc40pt_0.AllHorizontalEdgeRefs
				where h.NormalSign > 0
				select h.Position).Distinct().ToList();
			double mVGR7etCXeh = 0.05;
			foreach (WOTJ1BRu5ZxMGOkAgDiI u1oR7MmDaUx in kLwWFaRuMWbZY9xc40pt_0.AllVerticalEdgeRefs)
			{
				if (source.Any((double y) => Math.Abs(u1oR7MmDaUx.ExtentMax - y) < mVGR7etCXeh))
				{
					list.Add((u1oR7MmDaUx.Position, u1oR7MmDaUx.Ref));
				}
			}
			foreach (xII7n5RugbIB8Cbk6HFH cornerEdgeRef in kLwWFaRuMWbZY9xc40pt_0.CornerEdgeRefs)
			{
				if (cornerEdgeRef.Ref != null && cornerEdgeRef.IsOnTop)
				{
					list.Add((cornerEdgeRef.X, cornerEdgeRef.Ref));
				}
			}
			if (kLwWFaRuMWbZY9xc40pt_0.VerticalGrids != null)
			{
				foreach (gkB6YyRuF4ByI7kDlAiG verticalGrid in kLwWFaRuMWbZY9xc40pt_0.VerticalGrids)
				{
					list.Add((verticalGrid.Position, verticalGrid.Ref));
				}
			}
			list = list.OrderBy(((double pos, Reference r) r) => r.pos).ToList();
			ReferenceArray referenceArray = new ReferenceArray();
			double num2 = double.MinValue;
			foreach (var (num3, item) in list)
			{
				if (Math.Abs(num3 - num2) > 0.001)
				{
					referenceArray.Append(item);
					num2 = num3;
				}
			}
			if (referenceArray.Size >= 2)
			{
				Wapi182N927.Create.NewDimension(view_0, line, referenceArray, dimensionType_0);
			}
		}
		catch
		{
		}
	}

	private void tWViudPcZpP(View view_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0, DimensionType dimensionType_0, double double_0)
	{
		if (kLwWFaRuMWbZY9xc40pt_0.AllHorizontalEdgeRefs.Count < 2 && (kLwWFaRuMWbZY9xc40pt_0.BottomRef == null || kLwWFaRuMWbZY9xc40pt_0.TopRef == null))
		{
			return;
		}
		try
		{
			XYZ localX = kLwWFaRuMWbZY9xc40pt_0.LocalX;
			XYZ localY = kLwWFaRuMWbZY9xc40pt_0.LocalY;
			double num = tkwi15DoEAy.PileDimOffsetRight * 0.0032808398950131233;
			XYZ xYZ = kLwWFaRuMWbZY9xc40pt_0.LocalCenterWorld + localX * (kLwWFaRuMWbZY9xc40pt_0.LocalWidth / 2.0 + num + double_0);
			Line line = Line.CreateBound(xYZ - localY * (kLwWFaRuMWbZY9xc40pt_0.LocalHeight + 2.0), xYZ + localY * (kLwWFaRuMWbZY9xc40pt_0.LocalHeight + 2.0));
			List<(double, Reference)> list = new List<(double, Reference)>();
			List<double> source = (from v in kLwWFaRuMWbZY9xc40pt_0.AllVerticalEdgeRefs
				where v.NormalSign > 0
				select v.Position).Distinct().ToList();
			double h8fR7xoDDf2 = 0.05;
			foreach (WOTJ1BRu5ZxMGOkAgDiI p4ER7jvLZe5 in kLwWFaRuMWbZY9xc40pt_0.AllHorizontalEdgeRefs)
			{
				if (source.Any((double x) => Math.Abs(p4ER7jvLZe5.ExtentMax - x) < h8fR7xoDDf2))
				{
					list.Add((p4ER7jvLZe5.Position, p4ER7jvLZe5.Ref));
				}
			}
			foreach (xII7n5RugbIB8Cbk6HFH cornerEdgeRef in kLwWFaRuMWbZY9xc40pt_0.CornerEdgeRefs)
			{
				if (cornerEdgeRef.Ref != null && cornerEdgeRef.IsOnRight)
				{
					list.Add((cornerEdgeRef.Y, cornerEdgeRef.Ref));
				}
			}
			if (kLwWFaRuMWbZY9xc40pt_0.HorizontalGrids != null)
			{
				foreach (gkB6YyRuF4ByI7kDlAiG horizontalGrid in kLwWFaRuMWbZY9xc40pt_0.HorizontalGrids)
				{
					list.Add((horizontalGrid.Position, horizontalGrid.Ref));
				}
			}
			list = list.OrderBy(((double pos, Reference r) r) => r.pos).ToList();
			ReferenceArray referenceArray = new ReferenceArray();
			double num2 = double.MinValue;
			foreach (var (num3, item) in list)
			{
				if (Math.Abs(num3 - num2) > 0.001)
				{
					referenceArray.Append(item);
					num2 = num3;
				}
			}
			if (referenceArray.Size >= 2)
			{
				Wapi182N927.Create.NewDimension(view_0, line, referenceArray, dimensionType_0);
			}
		}
		catch
		{
		}
	}

	private void Lv8iupMMaQl(View view_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0, DimensionType dimensionType_0, double double_0)
	{
		Reference leftRef = kLwWFaRuMWbZY9xc40pt_0.LeftRef;
		Reference rightRef = kLwWFaRuMWbZY9xc40pt_0.RightRef;
		if (leftRef == null || rightRef == null)
		{
			return;
		}
		try
		{
			double num = tkwi15DoEAy.GridDimOffsetBottom * 0.0032808398950131233;
			XYZ localCenterWorld = kLwWFaRuMWbZY9xc40pt_0.LocalCenterWorld;
			XYZ localX = kLwWFaRuMWbZY9xc40pt_0.LocalX;
			XYZ localY = kLwWFaRuMWbZY9xc40pt_0.LocalY;
			XYZ xYZ = localCenterWorld - localY * (kLwWFaRuMWbZY9xc40pt_0.LocalHeight / 2.0 + num + double_0);
			Line line = Line.CreateBound(xYZ - localX * (kLwWFaRuMWbZY9xc40pt_0.LocalWidth + 2.0), xYZ + localX * (kLwWFaRuMWbZY9xc40pt_0.LocalWidth + 2.0));
			ReferenceArray referenceArray = new ReferenceArray();
			referenceArray.Append(leftRef);
			referenceArray.Append(rightRef);
			Wapi182N927.Create.NewDimension(view_0, line, referenceArray, dimensionType_0);
		}
		catch
		{
		}
	}

	private void bu0iutSPebW(View view_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0, DimensionType dimensionType_0, double double_0)
	{
		Reference bottomRef = kLwWFaRuMWbZY9xc40pt_0.BottomRef;
		Reference topRef = kLwWFaRuMWbZY9xc40pt_0.TopRef;
		if (bottomRef != null && topRef != null)
		{
			try
			{
				double num = tkwi15DoEAy.GridDimOffsetLeft * 0.0032808398950131233;
				XYZ localCenterWorld = kLwWFaRuMWbZY9xc40pt_0.LocalCenterWorld;
				XYZ localX = kLwWFaRuMWbZY9xc40pt_0.LocalX;
				XYZ localY = kLwWFaRuMWbZY9xc40pt_0.LocalY;
				XYZ xYZ = localCenterWorld - localX * (kLwWFaRuMWbZY9xc40pt_0.LocalWidth / 2.0 + num + double_0);
				Line line = Line.CreateBound(xYZ - localY * (kLwWFaRuMWbZY9xc40pt_0.LocalHeight + 2.0), xYZ + localY * (kLwWFaRuMWbZY9xc40pt_0.LocalHeight + 2.0));
				ReferenceArray referenceArray = new ReferenceArray();
				referenceArray.Append(bottomRef);
				referenceArray.Append(topRef);
				Wapi182N927.Create.NewDimension(view_0, line, referenceArray, dimensionType_0);
			}
			catch
			{
			}
		}
	}

	private Reference r13iuzUKcJn(View view_0, double double_0, double double_1)
	{
		try
		{
			double num = 0.0013943569553805774;
			XYZ endpoint = new XYZ(double_0, double_1 - num, 0.0);
			XYZ endpoint2 = new XYZ(double_0, double_1 + num, 0.0);
			Line geometryCurve;
			try
			{
				geometryCurve = Line.CreateBound(endpoint, endpoint2);
			}
			catch
			{
				double num2 = Math.Max(num, Wapi182N927.Application.ShortCurveTolerance * 0.51);
				geometryCurve = Line.CreateBound(new XYZ(double_0, double_1 - num2, 0.0), new XYZ(double_0, double_1 + num2, 0.0));
			}
			DetailCurve detailCurve_ = Wapi182N927.Create.NewDetailCurve(view_0, geometryCurve);
			O19i1Hq1NJ7(detailCurve_);
			Wapi182N927.Regenerate();
			return Xw7i1sA8pwb(detailCurve_);
		}
		catch
		{
			return null;
		}
	}

	private Reference ROMi1VOIPS2(View view_0, double double_0, double double_1)
	{
		try
		{
			double num = 0.0013943569553805774;
			XYZ endpoint = new XYZ(double_1 - num, double_0, 0.0);
			XYZ endpoint2 = new XYZ(double_1 + num, double_0, 0.0);
			Line geometryCurve;
			try
			{
				geometryCurve = Line.CreateBound(endpoint, endpoint2);
			}
			catch
			{
				double num2 = Math.Max(num, Wapi182N927.Application.ShortCurveTolerance * 0.51);
				geometryCurve = Line.CreateBound(new XYZ(double_1 - num2, double_0, 0.0), new XYZ(double_1 + num2, double_0, 0.0));
			}
			DetailCurve detailCurve_ = Wapi182N927.Create.NewDetailCurve(view_0, geometryCurve);
			O19i1Hq1NJ7(detailCurve_);
			Wapi182N927.Regenerate();
			return Xw7i1sA8pwb(detailCurve_);
		}
		catch
		{
			return null;
		}
	}

	private Reference gVLi1nmINkK(View view_0, XYZ xyz_0, double double_0, XYZ xyz_1, double double_1)
	{
		try
		{
			double num = 0.0013943569553805774;
			XYZ xYZ = xyz_0 * double_0 + xyz_1 * double_1;
			XYZ endpoint = xYZ - xyz_1 * num;
			XYZ endpoint2 = xYZ + xyz_1 * num;
			Line geometryCurve;
			try
			{
				geometryCurve = Line.CreateBound(endpoint, endpoint2);
			}
			catch
			{
				double num2 = Math.Max(num, Wapi182N927.Application.ShortCurveTolerance * 0.51);
				geometryCurve = Line.CreateBound(xYZ - xyz_1 * num2, xYZ + xyz_1 * num2);
			}
			DetailCurve detailCurve_ = Wapi182N927.Create.NewDetailCurve(view_0, geometryCurve);
			O19i1Hq1NJ7(detailCurve_);
			Wapi182N927.Regenerate();
			return Xw7i1sA8pwb(detailCurve_);
		}
		catch
		{
			return null;
		}
	}

	private Reference Xw7i1sA8pwb(DetailCurve detailCurve_0)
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
					if (item is Line { Reference: not null, Reference: var reference })
					{
						return reference;
					}
					if (item is Curve { Reference: not null, Reference: var reference2 })
					{
						return reference2;
					}
				}
			}
		}
		catch
		{
		}
		try
		{
			Reference reference3 = detailCurve_0.GeometryCurve.Reference;
			if (reference3 != null)
			{
				return reference3;
			}
		}
		catch
		{
		}
		return null;
	}

	private void O19i1Hq1NJ7(DetailCurve detailCurve_0)
	{
		try
		{
			GraphicsStyle graphicsStyle = null;
			try
			{
				Category category = Wapi182N927.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
				if (category != null && category.SubCategories != null)
				{
					foreach (Category subCategory in category.SubCategories)
					{
						if (subCategory.Name.Equals("<Invisible lines>", StringComparison.OrdinalIgnoreCase) || subCategory.Name.IndexOf("Invisible", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							graphicsStyle = subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
							if (graphicsStyle != null)
							{
								break;
							}
						}
					}
				}
			}
			catch
			{
			}
			if (graphicsStyle == null)
			{
				graphicsStyle = new FilteredElementCollector(Wapi182N927).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle gs) =>
				{
					if (gs.GraphicsStyleCategory == null || gs.GraphicsStyleType != GraphicsStyleType.Projection)
					{
						return false;
					}
					return gs.Name.Contains("Invisible") || gs.Name.Contains("invisible") || gs.GraphicsStyleCategory.Name.Contains("Invisible");
				});
			}
			if (graphicsStyle != null)
			{
				detailCurve_0.LineStyle = graphicsStyle;
			}
		}
		catch
		{
		}
	}

	private DimensionType YsIi1UBgEl1()
	{
		if (!string.IsNullOrEmpty(tkwi15DoEAy.SelectedDimTypeName))
		{
			DimensionType dimensionType = new FilteredElementCollector(Wapi182N927).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType dimensionType_0) => dimensionType_0.Name == tkwi15DoEAy.SelectedDimTypeName);
			if (dimensionType != null)
			{
				return dimensionType;
			}
		}
		return null;
	}

	private double R0di1L5xfPG(DimensionType dimensionType_0)
	{
		try
		{
			if (dimensionType_0 != null)
			{
				Parameter parameter = ((Element)dimensionType_0).get_Parameter(BuiltInParameter.DIM_STYLE_DIM_LINE_SNAP_DIST);
				if (parameter != null && parameter.HasValue)
				{
					double num = parameter.AsDouble();
					if (num > 0.0)
					{
						return num;
					}
				}
			}
		}
		catch
		{
		}
		return 0.008202099737532808;
	}

	private bool F1bi1Ct35uf(Rebar rebar_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0, out XYZ xyz_0, out bool bool_1, out double double_0)
	{
		xyz_0 = null;
		bool_1 = true;
		double_0 = 0.0;
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count == 0)
			{
				return false;
			}
			Line line = null;
			double num = -1.0;
			foreach (Curve item in centerlineCurves)
			{
				if (item is Line line2 && line2.Length > num)
				{
					num = line2.Length;
					line = line2;
				}
			}
			XYZ xYZ;
			object obj;
			if (line != null)
			{
				XYZ endPoint = line.GetEndPoint(0);
				XYZ endPoint2 = line.GetEndPoint(1);
				xyz_0 = new XYZ((endPoint.X + endPoint2.X) / 2.0, (endPoint.Y + endPoint2.Y) / 2.0, 0.0);
				double_0 = line.Length;
				xYZ = (endPoint2 - endPoint).Normalize();
				if (kLwWFaRuMWbZY9xc40pt_0 == null)
				{
					obj = null;
				}
				else
				{
					obj = kLwWFaRuMWbZY9xc40pt_0.LocalX;
					if (obj != null)
					{
						goto IL_00b1;
					}
				}
				obj = XYZ.BasisX;
				goto IL_00b1;
			}
			goto end_IL_0013;
			IL_00b1:
			XYZ source = (XYZ)obj;
			object obj2;
			if (kLwWFaRuMWbZY9xc40pt_0 != null)
			{
				obj2 = kLwWFaRuMWbZY9xc40pt_0.LocalY;
				if (obj2 != null)
				{
					goto IL_00c8;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = XYZ.BasisY;
			goto IL_00c8;
			IL_00c8:
			XYZ source2 = (XYZ)obj2;
			double num2 = Math.Abs(xYZ.DotProduct(source));
			double num3 = Math.Abs(xYZ.DotProduct(source2));
			bool_1 = num2 >= num3;
			return true;
			end_IL_0013:;
		}
		catch
		{
		}
		return false;
	}

	private XYZ Vjqi1io5tYx(Rebar rebar_0)
	{
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves != null && centerlineCurves.Count > 1)
			{
				Line line = null;
				double num = -1.0;
				foreach (Curve item in centerlineCurves)
				{
					if (item is Line line2 && line2.Length > num)
					{
						num = line2.Length;
						line = line2;
					}
				}
				if (!(line == null))
				{
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					XYZ xYZ = new XYZ((endPoint.X + endPoint2.X) / 2.0, (endPoint.Y + endPoint2.Y) / 2.0, 0.0);
					double num2 = double.MaxValue;
					double num3 = double.MinValue;
					double num4 = double.MaxValue;
					double num5 = double.MinValue;
					foreach (Curve item2 in centerlineCurves)
					{
						XYZ endPoint3 = item2.GetEndPoint(0);
						XYZ endPoint4 = item2.GetEndPoint(1);
						num2 = Math.Min(num2, Math.Min(endPoint3.X, endPoint4.X));
						num3 = Math.Max(num3, Math.Max(endPoint3.X, endPoint4.X));
						num4 = Math.Min(num4, Math.Min(endPoint3.Y, endPoint4.Y));
						num5 = Math.Max(num5, Math.Max(endPoint3.Y, endPoint4.Y));
					}
					XYZ xYZ2 = new XYZ((num2 + num3) / 2.0, (num4 + num5) / 2.0, 0.0);
					return new XYZ(xYZ.X - xYZ2.X, xYZ.Y - xYZ2.Y, 0.0);
				}
				return XYZ.Zero;
			}
			return XYZ.Zero;
		}
		catch
		{
			return XYZ.Zero;
		}
	}

	private string c91i1epy4LL(hvxZwBRutPG1vIc3gpDy hvxZwBRutPG1vIc3gpDy_0)
	{
		Parameter parameter = ((Element)hvxZwBRutPG1vIc3gpDy_0.Rebar).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0025;
			}
		}
		else
		{
			obj = null;
		}
		Parameter parameter2 = hvxZwBRutPG1vIc3gpDy_0.Rebar.LookupParameter("Partition");
		if (parameter2 == null)
		{
			obj = null;
		}
		else
		{
			obj = parameter2.AsString();
			if (obj != null)
			{
				goto IL_0025;
			}
		}
		obj = "";
		goto IL_0025;
		IL_0025:
		string text = (string)obj;
		Parameter parameter3 = ((Element)hvxZwBRutPG1vIc3gpDy_0.Rebar).get_Parameter(BuiltInParameter.REBAR_NUMBER);
		object obj2;
		if (parameter3 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = parameter3.AsString();
			if (obj2 != null)
			{
				goto IL_0100;
			}
		}
		Parameter parameter4 = hvxZwBRutPG1vIc3gpDy_0.Rebar.LookupParameter("Rebar Number");
		if (parameter4 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = parameter4.AsString();
			if (obj2 != null)
			{
				goto IL_0100;
			}
		}
		Parameter parameter5 = ((Element)hvxZwBRutPG1vIc3gpDy_0.Rebar).get_Parameter(BuiltInParameter.DOOR_NUMBER);
		if (parameter5 != null)
		{
			obj2 = parameter5.AsString();
			if (obj2 != null)
			{
				goto IL_0100;
			}
		}
		else
		{
			obj2 = null;
		}
		Parameter parameter6 = hvxZwBRutPG1vIc3gpDy_0.Rebar.LookupParameter("Mark");
		if (parameter6 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = parameter6.AsString();
			if (obj2 != null)
			{
				goto IL_0100;
			}
		}
		obj2 = hvxZwBRutPG1vIc3gpDy_0.Rebar.Id.ToString();
		goto IL_0100;
		IL_0100:
		string text2 = (string)obj2;
		return hvxZwBRutPG1vIc3gpDy_0.Layer.ToString() + "_" + text + "_" + text2;
	}

	private List<hvxZwBRutPG1vIc3gpDy> UJ0i1l4S8sY(View view_0, Element element_1, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		List<hvxZwBRutPG1vIc3gpDy> list = new List<hvxZwBRutPG1vIc3gpDy>();
		foreach (Rebar item in (from Rebar r in new FilteredElementCollector(Wapi182N927).OfClass(typeof(Rebar))
			where r.GetHostId() == element_1.Id
			select r).ToList())
		{
			hvxZwBRutPG1vIc3gpDy hvxZwBRutPG1vIc3gpDy2 = new hvxZwBRutPG1vIc3gpDy
			{
				Rebar = item
			};
			Parameter parameter = item.LookupParameter("Comments");
			object obj;
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_008e;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_008e;
			IL_008e:
			string string_ = (string)obj;
			hvxZwBRutPG1vIc3gpDy2.Layer = pGCi1MPb1yD(string_, item, kLwWFaRuMWbZY9xc40pt_0);
			if (hvxZwBRutPG1vIc3gpDy2.Layer == RebarLayer.Unknown)
			{
				hvxZwBRutPG1vIc3gpDy2.Layer = bJti1xjut65(item, view_0, kLwWFaRuMWbZY9xc40pt_0);
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox(view_0) ?? ((Element)item).get_BoundingBox((View)null);
				if (boundingBoxXYZ != null)
				{
					hvxZwBRutPG1vIc3gpDy2.CenterPoint = new XYZ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) / 2.0, (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0, 0.0);
				}
			}
			catch
			{
			}
			list.Add(hvxZwBRutPG1vIc3gpDy2);
		}
		return list;
	}

	private RebarLayer pGCi1MPb1yD(string string_0, Rebar rebar_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return RebarLayer.Unknown;
		}
		string_0 = string_0.Trim();
		if (string_0.IndexOf(tkwi15DoEAy.StirrupComment, StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("hông", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("hong", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("cấu tạo", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("cau tao", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("gia cường", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("gia cuong", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return RebarLayer.Stirrup;
		}
		bool flag = EW9i194ow0O(rebar_0, kLwWFaRuMWbZY9xc40pt_0);
		if (string_0.IndexOf(tkwi15DoEAy.BottomXComment, StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf(tkwi15DoEAy.BottomYComment, StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("dưới", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("duoi", StringComparison.OrdinalIgnoreCase) >= 0 || string_0.IndexOf("bot", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			if (!flag)
			{
				return RebarLayer.BottomY;
			}
			return RebarLayer.BottomX;
		}
		if (string_0.IndexOf(tkwi15DoEAy.TopXComment, StringComparison.OrdinalIgnoreCase) < 0 && string_0.IndexOf(tkwi15DoEAy.TopYComment, StringComparison.OrdinalIgnoreCase) < 0 && string_0.IndexOf("trên", StringComparison.OrdinalIgnoreCase) < 0 && string_0.IndexOf("tren", StringComparison.OrdinalIgnoreCase) < 0 && string_0.IndexOf("top", StringComparison.OrdinalIgnoreCase) < 0)
		{
			return RebarLayer.Unknown;
		}
		if (flag)
		{
			return RebarLayer.TopX;
		}
		return RebarLayer.TopY;
	}

	private bool EW9i194ow0O(Rebar rebar_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		if (F1bi1Ct35uf(rebar_0, kLwWFaRuMWbZY9xc40pt_0, out var _, out var bool_, out var _))
		{
			return bool_;
		}
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count == 0)
			{
				return true;
			}
			if (!(centerlineCurves.OrderByDescending((Curve c) => c.Length).First() is Line line))
			{
				return true;
			}
			XYZ xYZ = (line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize();
			object obj;
			if (kLwWFaRuMWbZY9xc40pt_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = kLwWFaRuMWbZY9xc40pt_0.LocalX;
				if (obj != null)
				{
					goto IL_0076;
				}
			}
			obj = XYZ.BasisX;
			goto IL_0076;
			IL_00c0:
			object obj2;
			XYZ source = (XYZ)obj2;
			XYZ source2;
			return Math.Abs(xYZ.DotProduct(source2)) >= Math.Abs(xYZ.DotProduct(source));
			IL_0076:
			source2 = (XYZ)obj;
			if (kLwWFaRuMWbZY9xc40pt_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = kLwWFaRuMWbZY9xc40pt_0.LocalY;
				if (obj2 != null)
				{
					goto IL_00c0;
				}
			}
			obj2 = XYZ.BasisY;
			goto IL_00c0;
		}
		catch
		{
			return true;
		}
	}

	private RebarLayer bJti1xjut65(Rebar rebar_0, View view_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count == 0)
			{
				return RebarLayer.Unknown;
			}
			XYZ xYZ;
			double num;
			double num2;
			object obj;
			if (centerlineCurves.OrderByDescending((Curve c) => c.Length).First() is Line line)
			{
				xYZ = (line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize();
				num = (line.GetEndPoint(0).Z + line.GetEndPoint(1).Z) / 2.0;
				num2 = ((kLwWFaRuMWbZY9xc40pt_0.BBox == null) ? 0.0 : ((kLwWFaRuMWbZY9xc40pt_0.BBox.Min.Z + kLwWFaRuMWbZY9xc40pt_0.BBox.Max.Z) / 2.0));
				if (!(Math.Abs(xYZ.Z) < 0.3))
				{
					return RebarLayer.Stirrup;
				}
				if (kLwWFaRuMWbZY9xc40pt_0 != null)
				{
					obj = kLwWFaRuMWbZY9xc40pt_0.LocalX;
					if (obj != null)
					{
						goto IL_0107;
					}
				}
				else
				{
					obj = null;
				}
				obj = XYZ.BasisX;
				goto IL_0107;
			}
			return RebarLayer.Unknown;
			IL_0107:
			XYZ source = (XYZ)obj;
			object obj2;
			if (kLwWFaRuMWbZY9xc40pt_0 == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = kLwWFaRuMWbZY9xc40pt_0.LocalY;
				if (obj2 != null)
				{
					goto IL_0113;
				}
			}
			obj2 = XYZ.BasisY;
			goto IL_0113;
			IL_0113:
			XYZ source2 = (XYZ)obj2;
			double num3 = Math.Abs(xYZ.DotProduct(source));
			double num4 = Math.Abs(xYZ.DotProduct(source2));
			bool flag = num3 >= num4;
			bool flag2 = num < num2;
			if (!flag)
			{
				return flag2 ? RebarLayer.BottomY : RebarLayer.TopY;
			}
			return (!flag2) ? RebarLayer.TopX : RebarLayer.BottomX;
		}
		catch
		{
			return RebarLayer.Unknown;
		}
	}

	private void Djbi1mmmiSZ(View view_0, List<hvxZwBRutPG1vIc3gpDy> list_0)
	{
		List<ElementId> list = new List<ElementId>();
		foreach (hvxZwBRutPG1vIc3gpDy item in list_0)
		{
			bool flag = false;
			switch (item.Layer)
			{
			case RebarLayer.TopY:
				flag = tkwi15DoEAy.IsTagTopYRebar;
				break;
			case RebarLayer.BottomX:
				flag = tkwi15DoEAy.IsTagBottomXRebar;
				break;
			case RebarLayer.BottomY:
				flag = tkwi15DoEAy.IsTagBottomYRebar;
				break;
			case RebarLayer.TopX:
				flag = tkwi15DoEAy.IsTagTopXRebar;
				break;
			}
			if (flag)
			{
				list.Add(item.Rebar.Id);
				try
				{
					item.Rebar.SetUnobscuredInView(view_0, unobscured: true);
				}
				catch
				{
				}
			}
		}
		if (list.Count > 0)
		{
			try
			{
				view_0.UnhideElements(list);
			}
			catch
			{
			}
		}
	}

	private void bRCi1jqJuND(View view_0, List<hvxZwBRutPG1vIc3gpDy> list_0)
	{
		List<ElementId> list = new List<ElementId>();
		foreach (hvxZwBRutPG1vIc3gpDy item in list_0)
		{
			bool flag = false;
			if (!(item.Layer switch
			{
				RebarLayer.Stirrup => false, 
				RebarLayer.BottomX => tkwi15DoEAy.IsTagBottomXRebar, 
				RebarLayer.BottomY => tkwi15DoEAy.IsTagBottomYRebar, 
				RebarLayer.TopX => tkwi15DoEAy.IsTagTopXRebar, 
				RebarLayer.TopY => tkwi15DoEAy.IsTagTopYRebar, 
				_ => false, 
			}))
			{
				list.Add(item.Rebar.Id);
			}
		}
		if (list.Count > 0)
		{
			try
			{
				view_0.HideElements(list);
			}
			catch
			{
			}
		}
	}

	private void a80i1NKWQKn(View view_0, List<hvxZwBRutPG1vIc3gpDy> list_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0, Dictionary<string, XYZ> dictionary_0 = null)
	{
		FamilySymbol familySymbol = pbii1cFIyBd(tkwi15DoEAy.SelectedMainTagTypeName);
		FamilySymbol familySymbol2 = pbii1cFIyBd(tkwi15DoEAy.SelectedSecondaryTagTypeName);
		double num = tkwi15DoEAy.TagOffsetFromEdge * 0.0032808398950131233;
		List<IGrouping<string, hvxZwBRutPG1vIc3gpDy>> list = list_0.Where((hvxZwBRutPG1vIc3gpDy r) => r.Layer != RebarLayer.Stirrup && r.Layer != RebarLayer.Unknown && r.CenterPoint != null).GroupBy(c91i1epy4LL).ToList();
		int num2 = 0;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (IGrouping<string, hvxZwBRutPG1vIc3gpDy> item in list)
		{
			hvxZwBRutPG1vIc3gpDy hvxZwBRutPG1vIc3gpDy2 = item.First();
			if (hvxZwBRutPG1vIc3gpDy2.Rebar.NumberOfBarPositions <= 1)
			{
				continue;
			}
			FamilySymbol familySymbol3 = null;
			bool flag = false;
			switch (hvxZwBRutPG1vIc3gpDy2.Layer)
			{
			case RebarLayer.TopY:
				flag = tkwi15DoEAy.IsTagTopYRebar;
				familySymbol3 = familySymbol2 ?? familySymbol;
				break;
			case RebarLayer.BottomX:
				flag = tkwi15DoEAy.IsTagBottomXRebar;
				familySymbol3 = familySymbol;
				break;
			case RebarLayer.BottomY:
				flag = tkwi15DoEAy.IsTagBottomYRebar;
				familySymbol3 = familySymbol;
				break;
			case RebarLayer.TopX:
				flag = tkwi15DoEAy.IsTagTopXRebar;
				familySymbol3 = familySymbol2 ?? familySymbol;
				break;
			}
			if (!flag || familySymbol3 == null)
			{
				continue;
			}
			try
			{
				XYZ localX = kLwWFaRuMWbZY9xc40pt_0.LocalX;
				XYZ localY = kLwWFaRuMWbZY9xc40pt_0.LocalY;
				double num3 = tkwi15DoEAy.TagShiftAlongX * 0.0032808398950131233;
				double num4 = tkwi15DoEAy.TagShiftAlongY * 0.0032808398950131233;
				XYZ xYZ = hvxZwBRutPG1vIc3gpDy2.CenterPoint;
				if (F1bi1Ct35uf(hvxZwBRutPG1vIc3gpDy2.Rebar, kLwWFaRuMWbZY9xc40pt_0, out var xyz_, out var _, out var _))
				{
					xYZ = xyz_;
				}
				xYZ.DotProduct(localX);
				xYZ.DotProduct(localY);
				double num5 = (kLwWFaRuMWbZY9xc40pt_0.LocalMinProjX + kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjX) / 2.0;
				double num6 = (kLwWFaRuMWbZY9xc40pt_0.LocalMinProjY + kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjY) / 2.0;
				string key = item.Key;
				XYZ value = null;
				bool flag2 = tkwi15DoEAy.IsCreateBendingDetail && dictionary_0 != null && dictionary_0.TryGetValue(key, out value);
				TagOrientation tagOrientation;
				XYZ xYZ2;
				switch (hvxZwBRutPG1vIc3gpDy2.Layer)
				{
				case RebarLayer.TopY:
				{
					tagOrientation = TagOrientation.Vertical;
					double num9 = ((!flag2) ? kLwWFaRuMWbZY9xc40pt_0.LocalMinProjX : value.DotProduct(localX));
					double num10 = ((!flag2) ? num6 : value.DotProduct(localY));
					xYZ2 = localX * (num9 - num) + localY * (num10 + num4);
					break;
				}
				default:
					tagOrientation = TagOrientation.Horizontal;
					xYZ2 = xYZ;
					break;
				case RebarLayer.BottomX:
				{
					tagOrientation = TagOrientation.Horizontal;
					double num13 = ((!flag2) ? kLwWFaRuMWbZY9xc40pt_0.LocalMinProjY : value.DotProduct(localY));
					double num14 = ((!flag2) ? num5 : value.DotProduct(localX));
					xYZ2 = localX * (num14 + num3) + localY * (num13 - num);
					break;
				}
				case RebarLayer.TopX:
				{
					tagOrientation = TagOrientation.Horizontal;
					double num11 = ((!flag2) ? kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjY : value.DotProduct(localY));
					double num12 = ((!flag2) ? num5 : value.DotProduct(localX));
					xYZ2 = localX * (num12 + num3) + localY * (num11 + num);
					break;
				}
				case RebarLayer.BottomY:
				{
					tagOrientation = TagOrientation.Vertical;
					double num7 = ((!flag2) ? kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjX : value.DotProduct(localX));
					double num8 = ((!flag2) ? num6 : value.DotProduct(localY));
					xYZ2 = localX * (num7 + num) + localY * (num8 + num4);
					break;
				}
				}
				double z = ((view_0.GenLevel == null) ? view_0.Origin.Z : view_0.GenLevel.Elevation);
				xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, z);
				Reference reference = null;
				try
				{
					IList<Subelement> subelements = hvxZwBRutPG1vIc3gpDy2.Rebar.GetSubelements();
					if (subelements != null && subelements.Count > 0)
					{
						reference = subelements[0].GetReference();
					}
				}
				catch
				{
				}
				if (reference == null)
				{
					reference = new Reference(hvxZwBRutPG1vIc3gpDy2.Rebar);
				}
				IndependentTag independentTag = IndependentTag.Create(Wapi182N927, view_0.Id, reference, addLeader: false, TagMode.TM_ADDBY_CATEGORY, tagOrientation, xYZ2);
				if (independentTag != null)
				{
					try
					{
						independentTag.ChangeTypeId(familySymbol3.Id);
					}
					catch
					{
					}
					double num15 = 0.0;
					if (kLwWFaRuMWbZY9xc40pt_0.LocalX != null)
					{
						num15 = Math.Atan2(kLwWFaRuMWbZY9xc40pt_0.LocalX.Y, kLwWFaRuMWbZY9xc40pt_0.LocalX.X);
					}
					if (Math.Abs(num15) > 0.001)
					{
						try
						{
							Line axis = Line.CreateBound(xYZ2, xYZ2 + XYZ.BasisZ);
							ElementTransformUtils.RotateElement(Wapi182N927, independentTag.Id, axis, num15);
						}
						catch
						{
						}
					}
				}
				num2++;
			}
			catch (Exception ex)
			{
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(13, 2, stringBuilder2);
				handler.AppendLiteral("Tag FAIL [");
				handler.AppendFormatted(hvxZwBRutPG1vIc3gpDy2.Layer);
				handler.AppendLiteral("]: ");
				handler.AppendFormatted(ex.Message);
				stringBuilder2.AppendLine(ref handler);
			}
		}
	}

	private FamilySymbol pbii1cFIyBd(string string_0)
	{
		List<FamilySymbol> list = new FilteredElementCollector(Wapi182N927).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags).Cast<FamilySymbol>()
			.ToList();
		if (list.Count == 0)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(string_0))
		{
			FamilySymbol familySymbol = list.FirstOrDefault((FamilySymbol x) => x.Name == string_0 || x.FamilyName + " : " + x.Name == string_0);
			if (familySymbol != null)
			{
				return familySymbol;
			}
		}
		return list.FirstOrDefault();
	}

	private Dictionary<string, XYZ> KyCi1TYmZ9F(View view_0, List<hvxZwBRutPG1vIc3gpDy> list_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		Dictionary<string, XYZ> dictionary = new Dictionary<string, XYZ>();
		double num = tkwi15DoEAy.BdOffsetFromEdge * 0.0032808398950131233;
		double num2 = tkwi15DoEAy.BdShiftAlongX * 0.0032808398950131233;
		double num3 = tkwi15DoEAy.BdShiftAlongY * 0.0032808398950131233;
		List<IGrouping<string, hvxZwBRutPG1vIc3gpDy>> list = list_0.Where((hvxZwBRutPG1vIc3gpDy r) => r.Layer != RebarLayer.Stirrup && r.Layer != RebarLayer.Unknown).GroupBy(c91i1epy4LL).ToList();
		Dictionary<RebarLayer, int> dictionary2 = (from g in list
			group g by g.First().Layer).ToDictionary((IGrouping<RebarLayer, IGrouping<string, hvxZwBRutPG1vIc3gpDy>> g) => g.Key, (IGrouping<RebarLayer, IGrouping<string, hvxZwBRutPG1vIc3gpDy>> g) => g.Count());
		foreach (IGrouping<string, hvxZwBRutPG1vIc3gpDy> item in list)
		{
			hvxZwBRutPG1vIc3gpDy hvxZwBRutPG1vIc3gpDy2 = item.First();
			if (hvxZwBRutPG1vIc3gpDy2.CenterPoint == null || hvxZwBRutPG1vIc3gpDy2.Rebar.NumberOfBarPositions <= 1)
			{
				continue;
			}
			bool flag = false;
			switch (hvxZwBRutPG1vIc3gpDy2.Layer)
			{
			case RebarLayer.TopY:
				flag = tkwi15DoEAy.IsTagTopYRebar;
				break;
			case RebarLayer.BottomX:
				flag = tkwi15DoEAy.IsTagBottomXRebar;
				break;
			case RebarLayer.BottomY:
				flag = tkwi15DoEAy.IsTagBottomYRebar;
				break;
			case RebarLayer.TopX:
				flag = tkwi15DoEAy.IsTagTopXRebar;
				break;
			}
			if (!flag)
			{
				continue;
			}
			try
			{
				XYZ localX = kLwWFaRuMWbZY9xc40pt_0.LocalX;
				XYZ localY = kLwWFaRuMWbZY9xc40pt_0.LocalY;
				double num4 = (kLwWFaRuMWbZY9xc40pt_0.LocalMinProjX + kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjX) / 2.0;
				double num5 = (kLwWFaRuMWbZY9xc40pt_0.LocalMinProjY + kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjY) / 2.0;
				XYZ xYZ = hvxZwBRutPG1vIc3gpDy2.Layer switch
				{
					RebarLayer.TopY => localX * (kLwWFaRuMWbZY9xc40pt_0.LocalMinProjX + num) + localY * (num5 + num3), 
					RebarLayer.BottomX => localX * (num4 + num2) + localY * (kLwWFaRuMWbZY9xc40pt_0.LocalMinProjY + num), 
					RebarLayer.BottomY => localX * (kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjX - num) + localY * (num5 + num3), 
					RebarLayer.TopX => localX * (num4 + num2) + localY * (kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjY - num), 
					_ => hvxZwBRutPG1vIc3gpDy2.CenterPoint, 
				};
				if (dictionary2.TryGetValue(hvxZwBRutPG1vIc3gpDy2.Layer, out var value) && value > 1)
				{
					(double, double, double, double)? tuple = Sjoi13Tlpf5(item.Select((hvxZwBRutPG1vIc3gpDy g) => g.Rebar), localX, localY);
					if (tuple.HasValue)
					{
						bool num6 = hvxZwBRutPG1vIc3gpDy2.Layer == RebarLayer.BottomX || hvxZwBRutPG1vIc3gpDy2.Layer == RebarLayer.TopX;
						double num7 = (tuple.Value.Item1 + tuple.Value.Item2) / 2.0;
						double num8 = (tuple.Value.Item3 + tuple.Value.Item4) / 2.0;
						xYZ = (num6 ? (localX * (num7 + num2) + localY * num8) : (localX * num7 + localY * (num8 + num3)));
					}
				}
				double z = ((view_0.GenLevel == null) ? view_0.Origin.Z : view_0.GenLevel.Elevation);
				xYZ = new XYZ(xYZ.X, xYZ.Y, z);
				string key = item.Key;
				dictionary[key] = xYZ;
				double double_ = 0.0;
				Element element = unli1PbD4xr(view_0, hvxZwBRutPG1vIc3gpDy2.Rebar, xYZ, double_, kLwWFaRuMWbZY9xc40pt_0);
				if (element != null && tkwi15DoEAy.IsBdOverrideEnabled)
				{
					bool bool_ = hvxZwBRutPG1vIc3gpDy2.Layer == RebarLayer.TopX || hvxZwBRutPG1vIc3gpDy2.Layer == RebarLayer.TopY;
					tkyi1ZQBh1S(view_0, element, bool_);
				}
			}
			catch
			{
			}
		}
		return dictionary;
	}

	private (double, double, double, double)? Sjoi13Tlpf5(IEnumerable<Rebar> ienumerable_0, XYZ xyz_0, XYZ xyz_1)
	{
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		foreach (Rebar item in ienumerable_0)
		{
			try
			{
				int num5 = Math.Max(1, item.NumberOfBarPositions);
				for (int i = 0; i < num5; i++)
				{
					if (!item.DoesBarExistAtPosition(i))
					{
						continue;
					}
					IList<Curve> centerlineCurves = item.GetCenterlineCurves(false, true, true, MultiplanarOption.IncludeOnlyPlanarCurves, i);
					Transform transform = null;
					try
					{
						transform = item.GetMovedBarTransform(i);
					}
					catch
					{
					}
					foreach (Curve item2 in centerlineCurves)
					{
						XYZ[] array = new XYZ[2]
						{
							item2.GetEndPoint(0),
							item2.GetEndPoint(1)
						};
						foreach (XYZ xYZ in array)
						{
							XYZ xYZ2 = ((transform == null) ? xYZ : transform.OfPoint(xYZ));
							double num6 = xYZ2.DotProduct(xyz_0);
							double num7 = xYZ2.DotProduct(xyz_1);
							if (!(num6 >= num))
							{
								num = num6;
							}
							if (!(num6 <= num2))
							{
								num2 = num6;
							}
							if (!(num7 >= num3))
							{
								num3 = num7;
							}
							if (!(num7 <= num4))
							{
								num4 = num7;
							}
						}
					}
				}
			}
			catch
			{
			}
		}
		if (!(num <= num2) || !(num3 <= num4))
		{
			return null;
		}
		return (num, num2, num3, num4);
	}

	private void tkyi1ZQBh1S(View view_0, Element element_1, bool bool_1)
	{
		try
		{
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			byte red = (bool_1 ? tkwi15DoEAy.BdTopColorR : tkwi15DoEAy.BdBottomColorR);
			byte green = ((!bool_1) ? tkwi15DoEAy.BdBottomColorG : tkwi15DoEAy.BdTopColorG);
			byte blue = (bool_1 ? tkwi15DoEAy.BdTopColorB : tkwi15DoEAy.BdBottomColorB);
			Color projectionLineColor = new Color(red, green, blue);
			overrideGraphicSettings.SetProjectionLineColor(projectionLineColor);
			int num = ((!bool_1) ? tkwi15DoEAy.BdBottomWeight : tkwi15DoEAy.BdTopWeight);
			if (num > 0)
			{
				overrideGraphicSettings.SetProjectionLineWeight(num);
			}
			string q13R7PRUG2C = ((!bool_1) ? tkwi15DoEAy.BdBottomPatternName : tkwi15DoEAy.BdTopPatternName);
			if (!string.IsNullOrEmpty(q13R7PRUG2C))
			{
				if (q13R7PRUG2C == "Solid")
				{
					overrideGraphicSettings.SetProjectionLinePatternId(LinePatternElement.GetSolidPatternId());
				}
				else
				{
					LinePatternElement linePatternElement = new FilteredElementCollector(Wapi182N927).OfClass(typeof(LinePatternElement)).Cast<LinePatternElement>().FirstOrDefault((LinePatternElement x) => x.Name == q13R7PRUG2C);
					if (linePatternElement != null)
					{
						overrideGraphicSettings.SetProjectionLinePatternId(linePatternElement.Id);
					}
				}
			}
			view_0.SetElementOverrides(element_1.Id, overrideGraphicSettings);
		}
		catch
		{
		}
	}

	private Element unli1PbD4xr(View view_0, Rebar rebar_0, XYZ xyz_0, double double_0 = 0.0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0 = null)
	{
		if (S0Ui1gcXYum && hlVi1qt5Cd6 != null && (MethodInfo?)xsei1Ohdymu != null)
		{
			try
			{
				ElementId viewTemplateId = view_0.ViewTemplateId;
				bool flag = false;
				try
				{
					if (viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
					{
						view_0.ViewTemplateId = ElementId.InvalidElementId;
						flag = true;
					}
					if (view_0.DetailLevel != ViewDetailLevel.Fine)
					{
						view_0.DetailLevel = ViewDetailLevel.Fine;
					}
					Wapi182N927.Regenerate();
				}
				catch
				{
				}
				Element element = hlVi1qt5Cd6;
				if (element.GetType() != Atfi11d62NL)
				{
					element = Wapi182N927.GetElement(element.Id);
				}
				Element element2 = null;
				if (element != null)
				{
					int[] array = new int[2] { 0, 1 };
					foreach (int num in array)
					{
						if (element2 != null)
						{
							break;
						}
						try
						{
							object[] parameters = new object[7] { Wapi182N927, view_0.Id, rebar_0.Id, num, element, xyz_0, double_0 };
							if (((MethodBase)xsei1Ohdymu).Invoke((object?)null, parameters) is Element element3)
							{
								element2 = element3;
							}
						}
						catch
						{
						}
					}
				}
				if (flag && viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
				{
					try
					{
						view_0.ViewTemplateId = viewTemplateId;
					}
					catch
					{
					}
				}
				if (element2 != null)
				{
					return element2;
				}
			}
			catch
			{
			}
		}
		Loji1R2mhK9(view_0, rebar_0, xyz_0, double_0, kLwWFaRuMWbZY9xc40pt_0);
		return null;
	}

	private void Loji1R2mhK9(View view_0, Rebar rebar_0, XYZ xyz_0, double double_0 = 0.0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0 = null)
	{
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count == 0)
			{
				return;
			}
			double num = 0.0;
			foreach (Curve item in centerlineCurves)
			{
				if (!(item is Line line))
				{
					if (item is Arc arc)
					{
						num += arc.Length;
					}
				}
				else
				{
					num += line.Length;
				}
			}
			double num2 = 1.6404199475065617;
			double num3 = ((num <= 0.0) ? 1.0 : Math.Min(num2 / num, 1.0));
			if (num3 < 0.1)
			{
				num3 = 0.1;
			}
			GraphicsStyle graphicsStyle = NtZi1J483eR(tkwi15DoEAy.BdLineStyleName);
			object obj;
			XYZ xYZ2;
			if (Math.Abs(double_0) <= 0.001)
			{
				Line line2 = (from l in centerlineCurves.OfType<Line>()
					orderby l.Length descending
					select l).FirstOrDefault();
				if (!(line2 != null))
				{
					if (kLwWFaRuMWbZY9xc40pt_0 == null)
					{
						obj = null;
					}
					else
					{
						obj = kLwWFaRuMWbZY9xc40pt_0.LocalX;
						if (obj != null)
						{
							goto IL_01e9;
						}
					}
					obj = XYZ.BasisX;
					goto IL_01e9;
				}
				XYZ xYZ = line2.GetEndPoint(1) - line2.GetEndPoint(0);
				xYZ2 = new XYZ(xYZ.X, xYZ.Y, 0.0).Normalize();
			}
			else
			{
				xYZ2 = new XYZ(Math.Cos(double_0), Math.Sin(double_0), 0.0).Normalize();
			}
			goto IL_00bf;
			IL_00bf:
			XYZ xYZ3 = new XYZ(0.0 - xYZ2.Y, xYZ2.X, 0.0).Normalize();
			XYZ xYZ4 = xyz_0 - xYZ2 * (num * num3 / 2.0);
			foreach (Curve item2 in centerlineCurves)
			{
				if (!(item2 is Line line3))
				{
					continue;
				}
				XYZ xYZ5 = (line3.GetEndPoint(1) - line3.GetEndPoint(0)).Normalize();
				double num4 = line3.Length * num3;
				XYZ xYZ6;
				XYZ xYZ7;
				if (Math.Abs(xYZ5.Z) <= 0.5)
				{
					xYZ6 = xYZ4;
					xYZ7 = xYZ4 + xYZ2 * num4;
					xYZ4 = xYZ7;
				}
				else
				{
					xYZ6 = xYZ4;
					xYZ7 = xYZ4 + xYZ3 * num4;
				}
				if (xYZ6.DistanceTo(xYZ7) > 0.001)
				{
					DetailCurve detailCurve = Wapi182N927.Create.NewDetailCurve(view_0, Line.CreateBound(xYZ6, xYZ7));
					if (graphicsStyle != null)
					{
						detailCurve.LineStyle = graphicsStyle;
					}
				}
			}
			return;
			IL_01e9:
			xYZ2 = (XYZ)obj;
			goto IL_00bf;
		}
		catch
		{
		}
	}

	private GraphicsStyle NtZi1J483eR(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			return new FilteredElementCollector(Wapi182N927).OfClass(typeof(GraphicsStyle)).Cast<GraphicsStyle>().FirstOrDefault((GraphicsStyle gs) => gs.Name == string_0);
		}
		return null;
	}

	private void Mh8i1D5u2J4(View view_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		FamilySymbol familySymbol = jpvi163s4ud();
		if (familySymbol == null)
		{
			return;
		}
		if (!familySymbol.IsActive)
		{
			familySymbol.Activate();
		}
		double double_ = tkwi15DoEAy.BreakLineOffset * 0.0032808398950131233;
		double num = 0.0;
		num = ((view_0 is ViewPlan { GenLevel: not null } viewPlan) ? viewPlan.GenLevel.Elevation : view_0.Origin.Z);
		XYZ localX = kLwWFaRuMWbZY9xc40pt_0.LocalX;
		XYZ localY = kLwWFaRuMWbZY9xc40pt_0.LocalY;
		XYZ xYZ = new XYZ(kLwWFaRuMWbZY9xc40pt_0.CenterX, kLwWFaRuMWbZY9xc40pt_0.CenterY, 0.0);
		List<(XYZ, XYZ)> list = bKKi1haOtst(kLwWFaRuMWbZY9xc40pt_0.Foundation, view_0);
		List<(XYZ, XYZ)> list2 = ((kLwWFaRuMWbZY9xc40pt_0.LeanConcrete == null) ? new List<(XYZ, XYZ)>() : bKKi1haOtst(kLwWFaRuMWbZY9xc40pt_0.LeanConcrete, view_0));
		if (list.Count == 0)
		{
			double localMinProjX = kLwWFaRuMWbZY9xc40pt_0.LocalMinProjX;
			double localMaxProjX = kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjX;
			double localMinProjY = kLwWFaRuMWbZY9xc40pt_0.LocalMinProjY;
			double localMaxProjY = kLwWFaRuMWbZY9xc40pt_0.LocalMaxProjY;
			XYZ xYZ2 = localX * localMinProjX + localY * localMinProjY;
			XYZ xYZ3 = localX * localMaxProjX + localY * localMinProjY;
			XYZ xYZ4 = localX * localMaxProjX + localY * localMaxProjY;
			XYZ xYZ5 = localX * localMinProjX + localY * localMaxProjY;
			list.Add((xYZ2, xYZ3));
			list.Add((xYZ3, xYZ4));
			list.Add((xYZ4, xYZ5));
			list.Add((xYZ5, xYZ2));
		}
		IList<Element> list3 = new FilteredElementCollector(Wapi182N927, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements();
		List<List<(XYZ, XYZ)>> list4 = new List<List<(XYZ, XYZ)>>();
		if (list2.Count > 0)
		{
			list4.Add(list2);
		}
		if (list.Count > 0)
		{
			list4.Add(list);
		}
		foreach (Element item2 in list3)
		{
			Curve curve = (item2.Location as LocationCurve)?.Curve;
			if (curve == null)
			{
				continue;
			}
			XYZ xYZ6 = new XYZ(curve.GetEndPoint(0).X, curve.GetEndPoint(0).Y, 0.0);
			XYZ xYZ7 = new XYZ(curve.GetEndPoint(1).X, curve.GetEndPoint(1).Y, 0.0);
			XYZ xYZ8 = xYZ7 - xYZ6;
			double length = xYZ8.GetLength();
			if (length < 0.01)
			{
				continue;
			}
			xYZ8 = xYZ8.Normalize();
			List<double> list5 = new List<double>();
			foreach (List<(XYZ, XYZ)> item3 in list4)
			{
				foreach (var item4 in item3)
				{
					XYZ xYZ9 = hXGi1vaWRuR(xYZ6, xYZ7, item4.Item1, item4.Item2);
					if (xYZ9 != null)
					{
						double item = (xYZ9 - xYZ6).DotProduct(xYZ8);
						list5.Add(item);
					}
				}
			}
			XYZ xyz_;
			if (list5.Count < 2)
			{
				double val = (xYZ - xYZ6).DotProduct(xYZ8);
				val = Math.Max(0.0, Math.Min(length, val));
				xyz_ = xYZ6 + xYZ8 * val;
			}
			else
			{
				double num2 = list5.Min();
				double num3 = list5.Max();
				xyz_ = xYZ6 + xYZ8 * ((num2 + num3) / 2.0);
			}
			L01i1bXXp2j(view_0, familySymbol, item2, xyz_, xYZ6, -xYZ8, list4, double_, num, kLwWFaRuMWbZY9xc40pt_0);
			L01i1bXXp2j(view_0, familySymbol, item2, xyz_, xYZ7, xYZ8, list4, double_, num, kLwWFaRuMWbZY9xc40pt_0);
		}
	}

	private void L01i1bXXp2j(View view_0, FamilySymbol familySymbol_0, Element element_1, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, List<List<(XYZ, XYZ)>> list_0, double double_0, double double_1, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		if (!(xyz_0.DistanceTo(xyz_1) >= 0.05))
		{
			return;
		}
		XYZ xYZ = new XYZ(0.0 - xyz_2.Y, xyz_2.X, 0.0).Normalize();
		(double, double) tuple = AMCi1wwekkN(element_1, view_0, xyz_0, xYZ);
		double item = tuple.Item1;
		double item2 = tuple.Item2;
		double num = item2 - item;
		if (!(num >= 0.05))
		{
			num = 125.0 / 127.0;
		}
		XYZ xYZ2 = xyz_0 + xYZ * item;
		XYZ xyz_3 = xyz_1 + xYZ * item;
		XYZ xYZ3 = xyz_0 + xYZ * item2;
		XYZ xyz_4 = xyz_1 + xYZ * item2;
		XYZ xYZ4 = null;
		XYZ xYZ5 = null;
		foreach (List<(XYZ, XYZ)> item3 in list_0)
		{
			XYZ xYZ6 = null;
			XYZ xYZ7 = null;
			double num2 = double.MinValue;
			double num3 = double.MinValue;
			foreach (var item4 in item3)
			{
				XYZ xYZ8 = hXGi1vaWRuR(xYZ2, xyz_3, item4.Item1, item4.Item2);
				if (xYZ8 != null)
				{
					double num4 = (xYZ8 - xyz_0).DotProduct(xyz_2);
					if (num4 > num2)
					{
						num2 = num4;
						xYZ6 = xYZ8;
					}
				}
				XYZ xYZ9 = hXGi1vaWRuR(xYZ3, xyz_4, item4.Item1, item4.Item2);
				if (xYZ9 != null)
				{
					double num5 = (xYZ9 - xyz_0).DotProduct(xyz_2);
					if (num5 > num3)
					{
						num3 = num5;
						xYZ7 = xYZ9;
					}
				}
			}
			if (xYZ6 != null || xYZ7 != null)
			{
				xYZ4 = xYZ6;
				xYZ5 = xYZ7;
				break;
			}
		}
		if (xYZ4 != null || xYZ5 != null)
		{
			if (xYZ4 != null)
			{
				if (xYZ5 == null)
				{
					xYZ5 = xYZ4 + xYZ * (item2 - item);
				}
			}
			else
			{
				xYZ4 = xYZ5 - xYZ * (item2 - item);
			}
		}
		else
		{
			XYZ xYZ10 = null;
			double num6 = double.MinValue;
			foreach (List<(XYZ, XYZ)> item5 in list_0)
			{
				foreach (var item6 in item5)
				{
					XYZ xYZ11 = hXGi1vaWRuR(xyz_0, xyz_1, item6.Item1, item6.Item2);
					if (xYZ11 != null)
					{
						double num7 = (xYZ11 - xyz_0).DotProduct(xyz_2);
						if (num7 > num6)
						{
							num6 = num7;
							xYZ10 = xYZ11;
						}
					}
				}
				if (xYZ10 != null)
				{
					break;
				}
			}
			if (xYZ10 == null)
			{
				return;
			}
			xYZ4 = xYZ10 + xYZ * item;
			xYZ5 = xYZ10 + xYZ * item2;
		}
		double val = (xYZ4 - xyz_0).DotProduct(xyz_2);
		double val2 = (xYZ5 - xyz_0).DotProduct(xyz_2);
		double num8 = Math.Max(val, val2);
		if (!((xyz_1 - xyz_0).DotProduct(xyz_2) - num8 >= double_0 + 0.05))
		{
			return;
		}
		double num9 = num8 + double_0;
		XYZ xYZ12 = xYZ2 + xyz_2 * num9;
		XYZ xYZ13 = xYZ3 + xyz_2 * num9;
		Element element = bMCi1QFqbXw(element_1, view_0, kLwWFaRuMWbZY9xc40pt_0);
		if (element != null)
		{
			double num10 = gFRi1BWTF8m(element, view_0, num);
			if (num10 > num)
			{
				double num11 = (num10 - num) / 2.0;
				xYZ12 -= xYZ * num11;
				xYZ13 += xYZ * num11;
			}
		}
		YBbi1G52lT7(view_0, familySymbol_0, new XYZ(xYZ12.X, xYZ12.Y, double_1), new XYZ(xYZ13.X, xYZ13.Y, double_1));
	}

	private XYZ hXGi1vaWRuR(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double num = xyz_1.X - xyz_0.X;
		double num2 = xyz_1.Y - xyz_0.Y;
		double num3 = xyz_3.X - xyz_2.X;
		double num4 = xyz_3.Y - xyz_2.Y;
		double num5 = num * num4 - num2 * num3;
		if (Math.Abs(num5) >= 1E-09)
		{
			double num6 = ((xyz_2.X - xyz_0.X) * num4 - (xyz_2.Y - xyz_0.Y) * num3) / num5;
			double num7 = ((xyz_2.X - xyz_0.X) * num2 - (xyz_2.Y - xyz_0.Y) * num) / num5;
			if (num6 < -0.08 || !(num6 <= 1.08) || !(num7 >= -0.08) || !(num7 <= 1.08))
			{
				return null;
			}
			double num8 = Math.Max(0.0, Math.Min(1.0, num6));
			return new XYZ(xyz_0.X + num8 * num, xyz_0.Y + num8 * num2, 0.0);
		}
		return null;
	}

	private double GetBeamWidth(Element beam, View view)
	{
		double num = 0.0;
		try
		{
			Parameter parameter = beam.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
			if (parameter != null && parameter.HasValue)
			{
				num = parameter.AsDouble();
			}
			if (num < 0.001)
			{
				ElementId typeId = beam.GetTypeId();
				Element element = Wapi182N927.GetElement(typeId);
				if (element != null)
				{
					Parameter parameter2 = element.LookupParameter("b") ?? element.LookupParameter("Width") ?? element.LookupParameter("bf");
					if (parameter2 != null && parameter2.HasValue)
					{
						num = parameter2.AsDouble();
					}
				}
			}
		}
		catch
		{
		}
		if (!(num >= 0.001))
		{
			BoundingBoxXYZ boundingBoxXYZ = beam.get_BoundingBox(view);
			if (boundingBoxXYZ != null)
			{
				num = Math.Min(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y);
			}
		}
		if (!(num <= 0.001))
		{
			return num;
		}
		return 125.0 / 127.0;
	}

	private double gFRi1BWTF8m(Element element_1, View view_0, double double_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element_1.get_BoundingBox(view_0);
			if (boundingBoxXYZ != null)
			{
				double num = Math.Min(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X, boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y);
				if (!(num <= 0.001))
				{
					return num;
				}
			}
		}
		catch
		{
		}
		return double_0 + 250.0 / 381.0;
	}

	private void YBbi1G52lT7(View view_0, FamilySymbol familySymbol_0, XYZ xyz_0, XYZ xyz_1)
	{
		try
		{
			if (xyz_0.DistanceTo(xyz_1) >= 0.01)
			{
				Line line = Line.CreateBound(xyz_0, xyz_1);
				Wapi182N927.Create.NewFamilyInstance(line, familySymbol_0, view_0);
			}
		}
		catch (Exception)
		{
		}
	}

	private List<(XYZ, XYZ)> bKKi1haOtst(Element element_1, View view_0)
	{
		List<(XYZ, XYZ)> list = new List<(XYZ, XYZ)>();
		if (element_1 != null)
		{
			try
			{
				Options options = new Options
				{
					View = view_0,
					ComputeReferences = false
				};
				GeometryElement geometryElement = element_1.get_Geometry(options);
				if (geometryElement != null)
				{
					Solid solid = null;
					double num = 0.0;
					foreach (GeometryObject item in geometryElement)
					{
						if (!(item is Solid solid2) || !(solid2.Volume > num))
						{
							if (!(item is GeometryInstance geometryInstance))
							{
								continue;
							}
							GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
							if (!(instanceGeometry != null))
							{
								continue;
							}
							foreach (GeometryObject item2 in instanceGeometry)
							{
								if (item2 is Solid solid3 && solid3.Volume > num)
								{
									num = solid3.Volume;
									solid = solid3;
								}
							}
						}
						else
						{
							num = solid2.Volume;
							solid = solid2;
						}
					}
					if (solid != null)
					{
						PlanarFace planarFace = null;
						double num2 = 0.0;
						foreach (Face face in solid.Faces)
						{
							if (face is PlanarFace planarFace2 && Math.Abs(Math.Abs(planarFace2.FaceNormal.Z) - 1.0) < 0.1 && planarFace2.Area > num2)
							{
								num2 = planarFace2.Area;
								planarFace = planarFace2;
							}
						}
						if (planarFace != null)
						{
							IList<CurveLoop> edgesAsCurveLoops = planarFace.GetEdgesAsCurveLoops();
							CurveLoop curveLoop = null;
							double num3 = 0.0;
							foreach (CurveLoop item3 in edgesAsCurveLoops)
							{
								double exactLength = item3.GetExactLength();
								if (exactLength > num3)
								{
									num3 = exactLength;
									curveLoop = item3;
								}
							}
							if (curveLoop != null)
							{
								foreach (Curve item4 in curveLoop)
								{
									XYZ xYZ = new XYZ(item4.GetEndPoint(0).X, item4.GetEndPoint(0).Y, 0.0);
									XYZ xYZ2 = new XYZ(item4.GetEndPoint(1).X, item4.GetEndPoint(1).Y, 0.0);
									if (xYZ.DistanceTo(xYZ2) > 0.01)
									{
										list.Add((xYZ, xYZ2));
									}
								}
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
		return list;
	}

	private (double, double) AMCi1wwekkN(Element element_1, View view_0, XYZ xyz_0, XYZ xyz_1)
	{
		double beamWidth = GetBeamWidth(element_1, view_0);
		double num = double.MaxValue;
		double num2 = double.MinValue;
		bool flag = false;
		try
		{
			Options options = new Options
			{
				View = view_0,
				ComputeReferences = false
			};
			GeometryElement geometryElement = element_1.get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					Solid solid = item as Solid;
					if (solid == null && item is GeometryInstance geometryInstance)
					{
						GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
						solid = (((object)instanceGeometry == null) ? null : instanceGeometry.OfType<Solid>().FirstOrDefault((Solid solid2) => solid2.Volume > 0.001));
					}
					if (!(solid != null) || !(solid.Volume > 0.001))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.Z) < 0.05 && Math.Abs(planarFace.FaceNormal.DotProduct(xyz_1)) > 0.85)
						{
							double num3 = (planarFace.Origin - xyz_0).DotProduct(xyz_1);
							if (!(num3 >= num))
							{
								num = num3;
							}
							if (!(num3 <= num2))
							{
								num2 = num3;
							}
							flag = true;
						}
					}
				}
			}
		}
		catch
		{
		}
		if (!flag || num2 <= num)
		{
			int num4 = 1;
			Parameter parameter = element_1.get_Parameter(BuiltInParameter.Y_JUSTIFICATION);
			if (parameter != null && parameter.HasValue)
			{
				num4 = parameter.AsInteger();
			}
			double num5 = 0.0;
			Parameter parameter2 = element_1.get_Parameter(BuiltInParameter.Y_OFFSET_VALUE);
			if (parameter2 != null && parameter2.HasValue)
			{
				num5 = parameter2.AsDouble();
			}
			switch (num4)
			{
			default:
				num = (0.0 - beamWidth) / 2.0 + num5;
				num2 = beamWidth / 2.0 + num5;
				break;
			case 0:
				num = 0.0 - beamWidth + num5;
				num2 = 0.0 + num5;
				break;
			case 2:
				num = 0.0 + num5;
				num2 = beamWidth + num5;
				break;
			}
		}
		return (num, num2);
	}

	private Element bMCi1QFqbXw(Element element_1, View view_0, kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element_1.get_BoundingBox(view_0);
			if (boundingBoxXYZ == null)
			{
				return null;
			}
			double num = 0.5;
			Outline outline = new Outline(new XYZ(boundingBoxXYZ.Min.X - num, boundingBoxXYZ.Min.Y - num, boundingBoxXYZ.Min.Z - 3.0), new XYZ(boundingBoxXYZ.Max.X + num, boundingBoxXYZ.Max.Y + num, boundingBoxXYZ.Max.Z + num));
			foreach (Element item in new FilteredElementCollector(Wapi182N927, view_0.Id).WhereElementIsNotElementType().WherePasses(new BoundingBoxIntersectsFilter(outline)).ToElements())
			{
				if (item.Id == element_1.Id || item.Category == null)
				{
					continue;
				}
				int num2 = item.Category.Id.bqynAg4Pog4();
				if ((num2 != -2000032 && num2 != -2001300) || (kLwWFaRuMWbZY9xc40pt_0.LeanConcrete != null && item.Id == kLwWFaRuMWbZY9xc40pt_0.LeanConcrete.Id))
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox(view_0);
				if (boundingBoxXYZ2 != null)
				{
					double num3 = (boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) / 2.0;
					double num4 = (boundingBoxXYZ2.Min.Y + boundingBoxXYZ2.Max.Y) / 2.0;
					if (Math.Sqrt(Math.Pow(num3 - kLwWFaRuMWbZY9xc40pt_0.CenterX, 2.0) + Math.Pow(num4 - kLwWFaRuMWbZY9xc40pt_0.CenterY, 2.0)) < 2.0)
					{
						continue;
					}
				}
				double num5 = Mbdiuy1rOiJ(item, view_0);
				if (num5 > 5.0 && !(num5 >= 150.0))
				{
					return item;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private FamilySymbol jpvi163s4ud()
	{
		string FWCR7voqpc5 = tkwi15DoEAy.BreakLineFamilyName;
		if (!string.IsNullOrEmpty(FWCR7voqpc5))
		{
			IEnumerable<FamilySymbol> source = from FamilySymbol fs in new FilteredElementCollector(Wapi182N927).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
				where fs.FamilyName == FWCR7voqpc5
				select fs;
			string uElR7BR9hFF = tkwi15DoEAy.BreakLineFamilyTypeName;
			if (!string.IsNullOrEmpty(uElR7BR9hFF))
			{
				FamilySymbol familySymbol = source.FirstOrDefault((FamilySymbol fs) => fs.Name == uElR7BR9hFF);
				if (familySymbol != null)
				{
					return familySymbol;
				}
			}
			return source.FirstOrDefault();
		}
		return null;
	}

	private Type dIOi1rpbnBZ(string string_0)
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			try
			{
				string name = assembly.GetName().Name;
				if (!name.Equals("RevitAPI", StringComparison.OrdinalIgnoreCase) && !name.Equals("RevitAPIUI", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				string location = assembly.Location;
				if (!string.IsNullOrEmpty(location) && location.IndexOf("Autodesk", StringComparison.OrdinalIgnoreCase) >= 0 && location.IndexOf("Proxy", StringComparison.OrdinalIgnoreCase) < 0 && location.IndexOf("TestRunner", StringComparison.OrdinalIgnoreCase) < 0)
				{
					Type type = assembly.GetType(string_0);
					if (type != null && type.FullName == string_0 && !type.FullName.Contains("Proxy") && !type.Namespace.Contains("Proxy"))
					{
						return type;
					}
				}
			}
			catch
			{
			}
		}
		return null;
	}

	public MbCtPreviewModel J9li1XCfrC0(View view_0, string string_0 = null, bool bool_1 = false)
	{
		//IL_0cb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1001: Unknown result type (might be due to invalid IL or missing references)
		//IL_1025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ce8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_106d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1092: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebe: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (view_0 != null)
			{
				if (!string.IsNullOrEmpty(string_0))
				{
					tkwi15DoEAy.SelectedFoundationTypeName = string_0;
				}
				Element element = Iexiu8FmCtt(view_0);
				if (element != null)
				{
					kLwWFaRuMWbZY9xc40pt kLwWFaRuMWbZY9xc40pt2 = CUViu1g4wfV(view_0, element);
					if (kLwWFaRuMWbZY9xc40pt2 == null)
					{
						return MbCtPreviewModel.fogiuZ1x3wv(0.0, bool_1);
					}
					double num = kLwWFaRuMWbZY9xc40pt2.LocalWidth * 304.8;
					double num2 = kLwWFaRuMWbZY9xc40pt2.LocalHeight * 304.8;
					if (!(num >= 10.0) || num2 < 10.0)
					{
						BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox(view_0);
						if (boundingBoxXYZ != null)
						{
							num = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * 304.8;
							num2 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) * 304.8;
						}
					}
					if (num < 10.0)
					{
						num = 850.0;
					}
					if (!(num2 >= 10.0))
					{
						num2 = 1600.0;
					}
					double rotationAngleDeg = 0.0;
					if (kLwWFaRuMWbZY9xc40pt2.LocalX != null)
					{
						rotationAngleDeg = Math.Atan2(kLwWFaRuMWbZY9xc40pt2.LocalX.Y, kLwWFaRuMWbZY9xc40pt2.LocalX.X) * 180.0 / Math.PI;
						rotationAngleDeg = Math.Round(rotationAngleDeg, 1);
					}
					double num3 = 100.0;
					if (kLwWFaRuMWbZY9xc40pt2.LeanConcrete != null && !(kLwWFaRuMWbZY9xc40pt2.LcMaxX <= kLwWFaRuMWbZY9xc40pt2.LocalMaxProjX))
					{
						double num4 = (kLwWFaRuMWbZY9xc40pt2.LcMaxX - kLwWFaRuMWbZY9xc40pt2.LocalMaxProjX) * 304.8;
						if (num4 > 10.0)
						{
							num3 = Math.Round(num4);
						}
					}
					MbCtPreviewModel mbCtPreviewModel2 = new MbCtPreviewModel
					{
						Title = $"{element.Name} ({(int)Math.Round(num)} × {(int)Math.Round(num2)} mm) - {((!bool_1) ? "LỚP DƯỚI" : "LỚP TRÊN")}",
						FoundationWidth = Math.Round(num),
						FoundationLength = Math.Round(num2),
						LeanConcreteOffset = num3,
						RotationAngleDeg = rotationAngleDeg,
						IsTopLayer = bool_1
					};
					double num5 = mbCtPreviewModel2.FoundationWidth / 2.0;
					double num6 = mbCtPreviewModel2.FoundationLength / 2.0;
					XYZ gywR7fD5XSJ = kLwWFaRuMWbZY9xc40pt2.LocalCenterWorld;
					XYZ lWjR7IxM9P5 = kLwWFaRuMWbZY9xc40pt2.LocalX ?? XYZ.BasisX;
					XYZ npwR7ybq6qU = kLwWFaRuMWbZY9xc40pt2.LocalY ?? XYZ.BasisY;
					foreach (XYZ pilePosition in kLwWFaRuMWbZY9xc40pt2.PilePositions)
					{
						XYZ xYZ = pilePosition - gywR7fD5XSJ;
						double x = Math.Round(xYZ.DotProduct(lWjR7IxM9P5) * 304.8);
						double y = Math.Round(xYZ.DotProduct(npwR7ybq6qU) * 304.8);
						mbCtPreviewModel2.Piles.Add(new MbCtPilePreview
						{
							X = x,
							Y = y,
							Radius = 160.0
						});
					}
					try
					{
						foreach (Element item3 in (from e in new FilteredElementCollector(Wapi182N927, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements()
							where !mswiuSYt5WZ(e)
							select e).ToList())
						{
							BoundingBoxXYZ boundingBoxXYZ2 = item3.get_BoundingBox(view_0);
							if (boundingBoxXYZ2 == null)
							{
								continue;
							}
							XYZ xYZ2 = new XYZ((boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) / 2.0, (boundingBoxXYZ2.Min.Y + boundingBoxXYZ2.Max.Y) / 2.0, 0.0) - gywR7fD5XSJ;
							double value = xYZ2.DotProduct(lWjR7IxM9P5) * 304.8;
							double value2 = xYZ2.DotProduct(npwR7ybq6qU) * 304.8;
							if (Math.Abs(value) < num5 + 300.0 && !(Math.Abs(value2) >= num6 + 300.0))
							{
								XYZ[] source = new XYZ[4]
								{
									new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Min.Y, 0.0),
									new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Min.Y, 0.0),
									new XYZ(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.Y, 0.0),
									new XYZ(boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Max.Y, 0.0)
								};
								double num7 = source.Min((XYZ c) => (c - gywR7fD5XSJ).DotProduct(lWjR7IxM9P5) * 304.8);
								double num8 = source.Max((XYZ c) => (c - gywR7fD5XSJ).DotProduct(lWjR7IxM9P5) * 304.8);
								double num9 = source.Min((XYZ c) => (c - gywR7fD5XSJ).DotProduct(npwR7ybq6qU) * 304.8);
								double num10 = source.Max((XYZ c) => (c - gywR7fD5XSJ).DotProduct(npwR7ybq6qU) * 304.8);
								mbCtPreviewModel2.ColumnRect = new Rect(num7, num9, Math.Max(50.0, num8 - num7), Math.Max(50.0, num10 - num9));
								break;
							}
						}
					}
					catch
					{
					}
					try
					{
						foreach (Element item4 in new FilteredElementCollector(Wapi182N927, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements())
						{
							Curve curve = (item4.Location as LocationCurve)?.Curve;
							if (curve == null)
							{
								continue;
							}
							XYZ xYZ3 = new XYZ(curve.GetEndPoint(0).X, curve.GetEndPoint(0).Y, 0.0);
							XYZ xYZ4 = new XYZ(curve.GetEndPoint(1).X, curve.GetEndPoint(1).Y, 0.0);
							double x2 = (xYZ3 - gywR7fD5XSJ).DotProduct(lWjR7IxM9P5) * 304.8;
							double y2 = (xYZ3 - gywR7fD5XSJ).DotProduct(npwR7ybq6qU) * 304.8;
							double x3 = (xYZ4 - gywR7fD5XSJ).DotProduct(lWjR7IxM9P5) * 304.8;
							double y3 = (xYZ4 - gywR7fD5XSJ).DotProduct(npwR7ybq6qU) * 304.8;
							double num11 = GetBeamWidth(item4, view_0) * 304.8;
							if (!(num11 >= 100.0))
							{
								num11 = 250.0;
							}
							double num12 = 260.0 + num3;
							(string, XYZ, XYZ)[] array = new (string, XYZ, XYZ)[4]
							{
								("Left", new XYZ(0.0 - num5, 0.0 - num6, 0.0), new XYZ(0.0 - num5, num6, 0.0)),
								("Right", new XYZ(num5, 0.0 - num6, 0.0), new XYZ(num5, num6, 0.0)),
								("Top", new XYZ(0.0 - num5, 0.0 - num6, 0.0), new XYZ(num5, 0.0 - num6, 0.0)),
								("Bottom", new XYZ(0.0 - num5, num6, 0.0), new XYZ(num5, num6, 0.0))
							};
							XYZ xyz_ = new XYZ(x2, y2, 0.0);
							XYZ xyz_2 = new XYZ(x3, y3, 0.0);
							(string, XYZ, XYZ)[] array2 = array;
							for (int num13 = 0; num13 < array2.Length; num13++)
							{
								(string, XYZ, XYZ) tuple = array2[num13];
								XYZ xYZ5 = hXGi1vaWRuR(xyz_, xyz_2, tuple.Item2, tuple.Item3);
								if (xYZ5 != null)
								{
									double x4 = xYZ5.X;
									double y4 = xYZ5.Y;
									switch (tuple.Item1)
									{
									case "Left":
										mbCtPreviewModel2.IntersectingBeams.Add(new MbCtBeamPreview
										{
											X = 0.0 - num5 - num12,
											Y = y4 - num11 / 2.0,
											Width = num12,
											Height = num11,
											Direction = "Left"
										});
										break;
									case "Right":
										mbCtPreviewModel2.IntersectingBeams.Add(new MbCtBeamPreview
										{
											X = num5,
											Y = y4 - num11 / 2.0,
											Width = num12,
											Height = num11,
											Direction = "Right"
										});
										break;
									case "Top":
										mbCtPreviewModel2.IntersectingBeams.Add(new MbCtBeamPreview
										{
											X = x4 - num11 / 2.0,
											Y = 0.0 - num6 - num12,
											Width = num11,
											Height = num12,
											Direction = "Top"
										});
										break;
									case "Bottom":
										mbCtPreviewModel2.IntersectingBeams.Add(new MbCtBeamPreview
										{
											X = x4 - num11 / 2.0,
											Y = num6,
											Width = num11,
											Height = num12,
											Direction = "Bottom"
										});
										break;
									}
								}
							}
						}
					}
					catch
					{
					}
					foreach (gkB6YyRuF4ByI7kDlAiG verticalGrid in kLwWFaRuMWbZY9xc40pt2.VerticalGrids)
					{
						double position = Math.Round((verticalGrid.Position - (kLwWFaRuMWbZY9xc40pt2.LocalMinProjX + kLwWFaRuMWbZY9xc40pt2.LocalMaxProjX) / 2.0) * 304.8);
						mbCtPreviewModel2.Grids.Add(new MbCtGridPreview
						{
							Name = verticalGrid.Grid.Name,
							Position = position,
							IsVertical = true
						});
					}
					foreach (gkB6YyRuF4ByI7kDlAiG horizontalGrid in kLwWFaRuMWbZY9xc40pt2.HorizontalGrids)
					{
						double position2 = Math.Round((horizontalGrid.Position - (kLwWFaRuMWbZY9xc40pt2.LocalMinProjY + kLwWFaRuMWbZY9xc40pt2.LocalMaxProjY) / 2.0) * 304.8);
						mbCtPreviewModel2.Grids.Add(new MbCtGridPreview
						{
							Name = horizontalGrid.Grid.Name,
							Position = position2,
							IsVertical = false
						});
					}
					try
					{
						List<hvxZwBRutPG1vIc3gpDy> source2 = UJ0i1l4S8sY(view_0, element, kLwWFaRuMWbZY9xc40pt2);
						List<hvxZwBRutPG1vIc3gpDy> source3 = (bool_1 ? source2.Where((hvxZwBRutPG1vIc3gpDy c) => c.Layer == RebarLayer.TopX || c.Layer == RebarLayer.TopY).ToList() : source2.Where((hvxZwBRutPG1vIc3gpDy c) => c.Layer == RebarLayer.BottomX || c.Layer == RebarLayer.BottomY).ToList());
						hvxZwBRutPG1vIc3gpDy hvxZwBRutPG1vIc3gpDy2 = source3.FirstOrDefault((hvxZwBRutPG1vIc3gpDy c) => c.Layer == (RebarLayer)(bool_1 ? 2 : 0));
						hvxZwBRutPG1vIc3gpDy hvxZwBRutPG1vIc3gpDy3 = source3.FirstOrDefault((hvxZwBRutPG1vIc3gpDy c) => c.Layer == (RebarLayer)((!bool_1) ? 1 : 3));
						double hookLength = ((!bool_1) ? 200 : 600);
						string specification = ((hvxZwBRutPG1vIc3gpDy2 == null) ? "Ø12a150" : UHai1fLpHWK(hvxZwBRutPG1vIc3gpDy2.Rebar));
						string text;
						if (hvxZwBRutPG1vIc3gpDy2 != null)
						{
							text = Ji8i1I8yQSW(hvxZwBRutPG1vIc3gpDy2.Rebar);
						}
						else
						{
							text = (bool_1 ? "1" : "3");
						}
						if (string.IsNullOrEmpty(text))
						{
							text = (bool_1 ? "1" : "3");
						}
						double num14 = Math.Round(mbCtPreviewModel2.FoundationWidth - 100.0);
						MbCtRebarPreview item = new MbCtRebarPreview
						{
							TagNumber = text,
							Specification = specification,
							IsTopLayer = bool_1,
							IsXDirection = true,
							HookLength = hookLength,
							HookText = hookLength.ToString(),
							LengthText = num14.ToString(),
							TagPoint = new Point(-100.0, bool_1 ? (0.0 - num6 + 185.0) : (num6 - 170.0)),
							Points = (bool_1 ? new List<Point>
							{
								new Point(0.0 - num5 + 50.0, 0.0 - num6 + 310.0),
								new Point(0.0 - num5 + 50.0, 0.0 - num6 + 150.0),
								new Point(num5 - 50.0, 0.0 - num6 + 150.0),
								new Point(num5 - 50.0, 0.0 - num6 + 310.0)
							} : new List<Point>
							{
								new Point(0.0 - num5 + 50.0, num6 - 240.0),
								new Point(0.0 - num5 + 50.0, num6 - 120.0),
								new Point(num5 - 50.0, num6 - 120.0),
								new Point(num5 - 50.0, num6 - 240.0)
							})
						};
						mbCtPreviewModel2.Rebars.Add(item);
						string specification2 = ((hvxZwBRutPG1vIc3gpDy3 != null) ? UHai1fLpHWK(hvxZwBRutPG1vIc3gpDy3.Rebar) : "Ø12a150");
						string text2;
						if (hvxZwBRutPG1vIc3gpDy3 != null)
						{
							text2 = Ji8i1I8yQSW(hvxZwBRutPG1vIc3gpDy3.Rebar);
						}
						else
						{
							text2 = ((!bool_1) ? "4" : "2");
						}
						if (string.IsNullOrEmpty(text2))
						{
							text2 = (bool_1 ? "2" : "4");
						}
						double num15 = Math.Round(mbCtPreviewModel2.FoundationLength - 100.0);
						MbCtRebarPreview item2 = new MbCtRebarPreview
						{
							TagNumber = text2,
							Specification = specification2,
							IsTopLayer = bool_1,
							IsXDirection = false,
							HookLength = hookLength,
							HookText = hookLength.ToString(),
							LengthText = num15.ToString(),
							TagPoint = new Point(bool_1 ? (0.0 - num5 + 135.0) : 155.0, (double)((!bool_1) ? 120 : 30)),
							Points = (bool_1 ? new List<Point>
							{
								new Point(0.0 - num5 + 280.0, 0.0 - num6 + 50.0),
								new Point(0.0 - num5 + 120.0, 0.0 - num6 + 50.0),
								new Point(0.0 - num5 + 120.0, num6 - 50.0),
								new Point(0.0 - num5 + 280.0, num6 - 50.0)
							} : new List<Point>
							{
								new Point(-20.0, 0.0 - num6 + 50.0),
								new Point(100.0, 0.0 - num6 + 50.0),
								new Point(100.0, num6 - 50.0),
								new Point(-20.0, num6 - 50.0)
							})
						};
						mbCtPreviewModel2.Rebars.Add(item2);
					}
					catch
					{
					}
					Ofsi10uN6Ul(mbCtPreviewModel2, num5, num6, num3);
					return mbCtPreviewModel2;
				}
				return MbCtPreviewModel.fogiuZ1x3wv(0.0, bool_1);
			}
			return MbCtPreviewModel.fogiuZ1x3wv(0.0, bool_1);
		}
		catch
		{
			return MbCtPreviewModel.fogiuZ1x3wv(0.0, bool_1);
		}
	}

	private void Ofsi10uN6Ul(MbCtPreviewModel mbCtPreviewModel_0, double double_0, double double_1, double double_2)
	{
		mbCtPreviewModel_0.DimensionChains.Clear();
		double num = 280.0;
		double num2 = 560.0;
		List<double> list = new List<double>
		{
			0.0 - double_0 - double_2,
			0.0 - double_0
		};
		foreach (MbCtGridPreview item in mbCtPreviewModel_0.Grids.Where((MbCtGridPreview g) => g.IsVertical))
		{
			list.Add(item.Position);
		}
		foreach (MbCtPilePreview pile in mbCtPreviewModel_0.Piles)
		{
			list.Add(pile.X);
		}
		list.Add(double_0);
		list.Add(double_0 + double_2);
		List<double> list2 = Nuli12GleaN((from x in list.Distinct()
			orderby x
			select x).ToList(), 15.0);
		if (list2.Count >= 2)
		{
			MbCtDimensionChain mbCtDimensionChain2 = new MbCtDimensionChain
			{
				Side = "Bottom",
				RowIndex = 1,
				LineOffset = double_1 + double_2 + num
			};
			for (int num3 = 0; num3 < list2.Count - 1; num3++)
			{
				double num4 = list2[num3];
				double num5 = list2[num3 + 1];
				double num6 = Math.Round(num5 - num4);
				if (num6 > 0.0)
				{
					mbCtDimensionChain2.Segments.Add(new MbCtDimensionSegment
					{
						StartCoord = num4,
						EndCoord = num5,
						Text = num6.ToString(),
						IsShort = (num6 < 150.0)
					});
				}
			}
			mbCtPreviewModel_0.DimensionChains.Add(mbCtDimensionChain2);
		}
		MbCtDimensionChain mbCtDimensionChain3 = new MbCtDimensionChain
		{
			Side = "Bottom",
			RowIndex = 2,
			LineOffset = double_1 + double_2 + num2
		};
		mbCtDimensionChain3.Segments.Add(new MbCtDimensionSegment
		{
			StartCoord = 0.0 - double_0,
			EndCoord = double_0,
			Text = Math.Round(double_0 * 2.0).ToString(),
			IsShort = false
		});
		mbCtPreviewModel_0.DimensionChains.Add(mbCtDimensionChain3);
		List<double> list3 = new List<double> { 0.0 - double_0 };
		foreach (MbCtGridPreview item2 in mbCtPreviewModel_0.Grids.Where((MbCtGridPreview g) => g.IsVertical))
		{
			list3.Add(item2.Position);
		}
		foreach (MbCtPilePreview pile2 in mbCtPreviewModel_0.Piles)
		{
			list3.Add(pile2.X);
		}
		list3.Add(double_0);
		List<double> list4 = Nuli12GleaN((from x in list3.Distinct()
			orderby x
			select x).ToList(), 15.0);
		if (list4.Count >= 2)
		{
			MbCtDimensionChain mbCtDimensionChain4 = new MbCtDimensionChain
			{
				Side = "Top",
				RowIndex = 1,
				LineOffset = 0.0 - double_1 - double_2 - num
			};
			for (int num7 = 0; num7 < list4.Count - 1; num7++)
			{
				double num8 = list4[num7];
				double num9 = list4[num7 + 1];
				double num10 = Math.Round(num9 - num8);
				if (!(num10 <= 0.0))
				{
					mbCtDimensionChain4.Segments.Add(new MbCtDimensionSegment
					{
						StartCoord = num8,
						EndCoord = num9,
						Text = num10.ToString(),
						IsShort = (num10 < 150.0)
					});
				}
			}
			mbCtPreviewModel_0.DimensionChains.Add(mbCtDimensionChain4);
		}
		List<double> list5 = new List<double>
		{
			0.0 - double_1 - double_2,
			0.0 - double_1
		};
		foreach (MbCtGridPreview item3 in mbCtPreviewModel_0.Grids.Where((MbCtGridPreview g) => !g.IsVertical))
		{
			list5.Add(item3.Position);
		}
		list5.Add(double_1);
		list5.Add(double_1 + double_2);
		List<double> list6 = Nuli12GleaN((from y in list5.Distinct()
			orderby y
			select y).ToList(), 15.0);
		if (list6.Count >= 2)
		{
			MbCtDimensionChain mbCtDimensionChain5 = new MbCtDimensionChain
			{
				Side = "Left",
				RowIndex = 1,
				LineOffset = 0.0 - double_0 - double_2 - num
			};
			for (int num11 = 0; num11 < list6.Count - 1; num11++)
			{
				double num12 = list6[num11];
				double num13 = list6[num11 + 1];
				double num14 = Math.Round(num13 - num12);
				if (!(num14 <= 0.0))
				{
					mbCtDimensionChain5.Segments.Add(new MbCtDimensionSegment
					{
						StartCoord = num12,
						EndCoord = num13,
						Text = num14.ToString(),
						IsShort = (num14 < 150.0)
					});
				}
			}
			mbCtPreviewModel_0.DimensionChains.Add(mbCtDimensionChain5);
		}
		MbCtDimensionChain mbCtDimensionChain6 = new MbCtDimensionChain
		{
			Side = "Left",
			RowIndex = 2,
			LineOffset = 0.0 - double_0 - double_2 - num2
		};
		mbCtDimensionChain6.Segments.Add(new MbCtDimensionSegment
		{
			StartCoord = 0.0 - double_1,
			EndCoord = double_1,
			Text = Math.Round(double_1 * 2.0).ToString(),
			IsShort = false
		});
		mbCtPreviewModel_0.DimensionChains.Add(mbCtDimensionChain6);
		List<double> list7 = new List<double> { 0.0 - double_1 };
		foreach (MbCtPilePreview pile3 in mbCtPreviewModel_0.Piles)
		{
			list7.Add(pile3.Y);
		}
		list7.Add(double_1);
		List<double> list8 = Nuli12GleaN((from y in list7.Distinct()
			orderby y
			select y).ToList(), 15.0);
		if (list8.Count >= 2)
		{
			MbCtDimensionChain mbCtDimensionChain7 = new MbCtDimensionChain
			{
				Side = "Right",
				RowIndex = 1,
				LineOffset = double_0 + double_2 + num
			};
			for (int num15 = 0; num15 < list8.Count - 1; num15++)
			{
				double num16 = list8[num15];
				double num17 = list8[num15 + 1];
				double num18 = Math.Round(num17 - num16);
				if (!(num18 <= 0.0))
				{
					mbCtDimensionChain7.Segments.Add(new MbCtDimensionSegment
					{
						StartCoord = num16,
						EndCoord = num17,
						Text = num18.ToString(),
						IsShort = (num18 < 150.0)
					});
				}
			}
			mbCtPreviewModel_0.DimensionChains.Add(mbCtDimensionChain7);
		}
		MbCtDimensionChain mbCtDimensionChain8 = new MbCtDimensionChain
		{
			Side = "Right",
			RowIndex = 2,
			LineOffset = double_0 + double_2 + num2
		};
		mbCtDimensionChain8.Segments.Add(new MbCtDimensionSegment
		{
			StartCoord = 0.0 - double_1,
			EndCoord = double_1,
			Text = Math.Round(double_1 * 2.0).ToString(),
			IsShort = false
		});
		mbCtPreviewModel_0.DimensionChains.Add(mbCtDimensionChain8);
	}

	private List<double> Nuli12GleaN(List<double> list_0, double double_0)
	{
		List<double> list = new List<double>();
		foreach (double item in list_0)
		{
			if (list.Count == 0 || Math.Abs(item - list[list.Count - 1]) >= double_0)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private string UHai1fLpHWK(Rebar rebar_0)
	{
		try
		{
			Element element = Wapi182N927.GetElement(rebar_0.GetTypeId());
			string text = "";
			if (element != null)
			{
				Parameter parameter = element.get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
				if (parameter == null || !parameter.HasValue)
				{
					text = element.Name;
				}
				else
				{
					double a = parameter.AsDouble() * 304.8;
					text = $"Ø{Math.Round(a)}";
				}
			}
			try
			{
				if (!(rebar_0.MaxSpacing <= 0.0001))
				{
					double a2 = rebar_0.MaxSpacing * 304.8;
					return $"{text}a{Math.Round(a2)}";
				}
			}
			catch
			{
			}
			return string.IsNullOrEmpty(text) ? "Ø12a150" : text;
		}
		catch
		{
			return "Ø12a150";
		}
	}

	private string Ji8i1I8yQSW(Rebar rebar_0)
	{
		try
		{
			Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_NUMBER);
			object obj;
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_007c;
				}
			}
			else
			{
				obj = null;
			}
			Parameter parameter2 = rebar_0.LookupParameter("Rebar Number");
			if (parameter2 == null)
			{
				obj = null;
			}
			else
			{
				obj = parameter2.AsString();
				if (obj != null)
				{
					goto IL_007c;
				}
			}
			Parameter parameter3 = ((Element)rebar_0).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter3 == null)
			{
				obj = null;
			}
			else
			{
				obj = parameter3.AsString();
				if (obj != null)
				{
					goto IL_007c;
				}
			}
			Parameter parameter4 = rebar_0.LookupParameter("Mark");
			if (parameter4 != null)
			{
				obj = parameter4.AsString();
				if (obj != null)
				{
					goto IL_007c;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_007c;
			IL_007c:
			return (string)obj;
		}
		catch
		{
			return "";
		}
	}

	[CompilerGenerated]
	private bool PGii1ymw367(Element element_1)
	{
		return element_1.Name == tkwi15DoEAy.SelectedBdTypeName;
	}

	[CompilerGenerated]
	private bool tGQi1S32sNA(DimensionType dimensionType_0)
	{
		return dimensionType_0.Name == tkwi15DoEAy.SelectedDimTypeName;
	}

	internal static bool h9sEAOQUvC2ZX4AFVFgw()
	{
		return nedfBIQUbF0tdSEw0hgt == null;
	}
}

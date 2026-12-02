using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class RevitStairPlanReader
{
	private sealed class Pip2jXhltDhGPKSyj2Lo
	{
		[CompilerGenerated]
		private XYZ jtphlzH6T3K;

		[CompilerGenerated]
		private XYZ pOKhMVF8gsm;

		[CompilerGenerated]
		private StairRawProfileKind IHThMnEIAfh;

		[CompilerGenerated]
		private string x09hMs34PXr = string.Empty;

		[CompilerGenerated]
		private string knRhMH1dTPH = string.Empty;

		internal static object wWFeJWyGlWMelFA3ofEc;

		public XYZ Start
		{
			[CompilerGenerated]
			get
			{
				return jtphlzH6T3K;
			}
			[CompilerGenerated]
			set
			{
				jtphlzH6T3K = value;
			}
		}

		public XYZ End
		{
			[CompilerGenerated]
			get
			{
				return pOKhMVF8gsm;
			}
			[CompilerGenerated]
			set
			{
				pOKhMVF8gsm = value;
			}
		}

		public StairRawProfileKind Kind
		{
			[CompilerGenerated]
			get
			{
				return IHThMnEIAfh;
			}
			[CompilerGenerated]
			set
			{
				IHThMnEIAfh = value;
			}
		}

		public string SourceUniqueId
		{
			[CompilerGenerated]
			get
			{
				return x09hMs34PXr;
			}
			[CompilerGenerated]
			set
			{
				x09hMs34PXr = value;
			}
		}

		public string SourceRunUniqueId
		{
			[CompilerGenerated]
			get
			{
				return knRhMH1dTPH;
			}
			[CompilerGenerated]
			set
			{
				knRhMH1dTPH = value;
			}
		}

		internal static bool vUYdiYyGMIWjqxwTpD7Y()
		{
			return wWFeJWyGlWMelFA3ofEc == null;
		}
	}

	private sealed class uNGotPhMUlYAGlWhsNpv
	{
		[CompilerGenerated]
		private StairsRun ttehMLFA6CB;

		[CompilerGenerated]
		private List<XYZ> bDFhMCPr5em;

		[CompilerGenerated]
		private List<lX2rTkhMQPQtel7edK4T> fKphMikqO1E;

		[CompilerGenerated]
		private double PBDhMeGIWVs;

		[CompilerGenerated]
		private double fLshMl65uxI;

		[CompilerGenerated]
		private double eiNhMM2nI0T;

		[CompilerGenerated]
		private int wL7hM96gqeQ;

		[CompilerGenerated]
		private int CwqhMxrTKaL;

		[CompilerGenerated]
		private bool lkUhMm4uW9d;

		[CompilerGenerated]
		private List<LahFa0hMP7oCSO2QSwo8> DOqhMjb1xmq = new List<LahFa0hMP7oCSO2QSwo8>();

		[CompilerGenerated]
		private List<MNmc4YhMIPTekVJC8E1c> MWOhMNd1lHu = new List<MNmc4YhMIPTekVJC8E1c>();

		[CompilerGenerated]
		private List<XYZ> lPXhMcuWWON = new List<XYZ>();

		[CompilerGenerated]
		private int D7HhMTahg47;

		[CompilerGenerated]
		private int LeGhM3QWvVh;

		[CompilerGenerated]
		private bool eR6hMZ5DFfM;

		internal static object PltkSByGxqJIwXmBDOin;

		public StairsRun Run
		{
			[CompilerGenerated]
			get
			{
				return ttehMLFA6CB;
			}
			[CompilerGenerated]
			set
			{
				ttehMLFA6CB = value;
			}
		}

		public List<XYZ> Path
		{
			[CompilerGenerated]
			get
			{
				return bDFhMCPr5em;
			}
			[CompilerGenerated]
			set
			{
				bDFhMCPr5em = value;
			}
		}

		public List<lX2rTkhMQPQtel7edK4T> BoundarySegments
		{
			[CompilerGenerated]
			get
			{
				return fKphMikqO1E;
			}
			[CompilerGenerated]
			set
			{
				fKphMikqO1E = value;
			}
		}

		public double WidthInternal
		{
			[CompilerGenerated]
			get
			{
				return PBDhMeGIWVs;
			}
			[CompilerGenerated]
			set
			{
				PBDhMeGIWVs = value;
			}
		}

		public double BaseElevation
		{
			[CompilerGenerated]
			get
			{
				return fLshMl65uxI;
			}
			[CompilerGenerated]
			set
			{
				fLshMl65uxI = value;
			}
		}

		public double TopElevation
		{
			[CompilerGenerated]
			get
			{
				return eiNhMM2nI0T;
			}
			[CompilerGenerated]
			set
			{
				eiNhMM2nI0T = value;
			}
		}

		public int RiserCount
		{
			[CompilerGenerated]
			get
			{
				return wL7hM96gqeQ;
			}
			[CompilerGenerated]
			set
			{
				wL7hM96gqeQ = value;
			}
		}

		public int TreadCount
		{
			[CompilerGenerated]
			get
			{
				return CwqhMxrTKaL;
			}
			[CompilerGenerated]
			set
			{
				CwqhMxrTKaL = value;
			}
		}

		public bool EndsWithRiser
		{
			[CompilerGenerated]
			get
			{
				return lkUhMm4uW9d;
			}
			[CompilerGenerated]
			set
			{
				lkUhMm4uW9d = value;
			}
		}

		public List<LahFa0hMP7oCSO2QSwo8> TreadFaces
		{
			[CompilerGenerated]
			get
			{
				return DOqhMjb1xmq;
			}
			[CompilerGenerated]
			set
			{
				DOqhMjb1xmq = value;
			}
		}

		public List<MNmc4YhMIPTekVJC8E1c> SketchRisers
		{
			[CompilerGenerated]
			get
			{
				return MWOhMNd1lHu;
			}
			[CompilerGenerated]
			set
			{
				MWOhMNd1lHu = value;
			}
		}

		public List<XYZ> FootprintPolygon
		{
			[CompilerGenerated]
			get
			{
				return lPXhMcuWWON;
			}
			[CompilerGenerated]
			set
			{
				lPXhMcuWWON = value;
			}
		}

		public int BoundaryCurveCount
		{
			[CompilerGenerated]
			get
			{
				return D7HhMTahg47;
			}
			[CompilerGenerated]
			set
			{
				D7HhMTahg47 = value;
			}
		}

		public int PathCurveCount
		{
			[CompilerGenerated]
			get
			{
				return LeGhM3QWvVh;
			}
			[CompilerGenerated]
			set
			{
				LeGhM3QWvVh = value;
			}
		}

		public bool IsCurved
		{
			[CompilerGenerated]
			get
			{
				return eR6hMZ5DFfM;
			}
			[CompilerGenerated]
			set
			{
				eR6hMZ5DFfM = value;
			}
		}

		public int ExpectedIntervalCount
		{
			get
			{
				if (EndsWithRiser)
				{
					return TreadCount;
				}
				return RiserCount;
			}
		}

		internal static bool NniQV3yGmaUfPo85eZmR()
		{
			return PltkSByGxqJIwXmBDOin == null;
		}
	}

	private sealed class LahFa0hMP7oCSO2QSwo8
	{
		[CompilerGenerated]
		private List<XYZ> vHLhMRM4cDs = new List<XYZ>();

		[CompilerGenerated]
		private XYZ qG0hMJcitYj;

		[CompilerGenerated]
		private double D6JhMDgQMiT;

		[CompilerGenerated]
		private double nJbhMbrf7jC;

		private static object fD40YDyGNfLYOa3AME9l;

		public List<XYZ> Polygon
		{
			[CompilerGenerated]
			get
			{
				return vHLhMRM4cDs;
			}
			[CompilerGenerated]
			set
			{
				vHLhMRM4cDs = value;
			}
		}

		public XYZ Centroid
		{
			[CompilerGenerated]
			get
			{
				return qG0hMJcitYj;
			}
			[CompilerGenerated]
			set
			{
				qG0hMJcitYj = value;
			}
		}

		public double Elevation
		{
			[CompilerGenerated]
			get
			{
				return D6JhMDgQMiT;
			}
			[CompilerGenerated]
			set
			{
				D6JhMDgQMiT = value;
			}
		}

		public double Area
		{
			[CompilerGenerated]
			get
			{
				return nJbhMbrf7jC;
			}
			[CompilerGenerated]
			set
			{
				nJbhMbrf7jC = value;
			}
		}

		internal static bool ii2PCAyGc0WtMWAKpS5W()
		{
			return fD40YDyGNfLYOa3AME9l == null;
		}
	}

	private sealed class sOkmxehMvIiDRCBvElMt
	{
		[CompilerGenerated]
		private XYZ C88hMBfaCcf;

		[CompilerGenerated]
		private XYZ EGPhMGSXCJP;

		[CompilerGenerated]
		private double E4ahMhxmU7g;

		[CompilerGenerated]
		private double fZuhMwktWq6;

		private static object nBRLIqyG33qHPjYHB6cZ;

		public XYZ Start
		{
			[CompilerGenerated]
			get
			{
				return C88hMBfaCcf;
			}
			[CompilerGenerated]
			set
			{
				C88hMBfaCcf = value;
			}
		}

		public XYZ End
		{
			[CompilerGenerated]
			get
			{
				return EGPhMGSXCJP;
			}
			[CompilerGenerated]
			set
			{
				EGPhMGSXCJP = value;
			}
		}

		public double Along
		{
			[CompilerGenerated]
			get
			{
				return E4ahMhxmU7g;
			}
			[CompilerGenerated]
			set
			{
				E4ahMhxmU7g = value;
			}
		}

		public double Width
		{
			[CompilerGenerated]
			get
			{
				return fZuhMwktWq6;
			}
			[CompilerGenerated]
			set
			{
				fZuhMwktWq6 = value;
			}
		}

		internal static bool BfuPvwyGZFpp1i4quBwp()
		{
			return nBRLIqyG33qHPjYHB6cZ == null;
		}
	}

	private sealed class lX2rTkhMQPQtel7edK4T
	{
		[CompilerGenerated]
		private readonly XYZ FKwhM684EVa;

		[CompilerGenerated]
		private readonly XYZ BW0hMrOYcYA;

		internal static object niKGZPyGRAS9nO8tRqDy;

		public XYZ Start
		{
			[CompilerGenerated]
			get
			{
				return FKwhM684EVa;
			}
		}

		public XYZ End
		{
			[CompilerGenerated]
			get
			{
				return BW0hMrOYcYA;
			}
		}

		public lX2rTkhMQPQtel7edK4T(XYZ xyz_2, XYZ xyz_3)
		{
			FKwhM684EVa = xyz_2;
			BW0hMrOYcYA = xyz_3;
		}

		internal static bool MfYh3ayGJuLpncDkBMpF()
		{
			return niKGZPyGRAS9nO8tRqDy == null;
		}
	}

	private sealed class rbTfuMhMXtbwldNNbQkc
	{
		[CompilerGenerated]
		private StairsLanding DDnhM0AUnEA;

		[CompilerGenerated]
		private double FQ8hM2qKTMb;

		[CompilerGenerated]
		private List<XYZ> EbIhMfCkk48;

		internal static object C8taVAyGbZyvpqUYlcEr;

		public StairsLanding Landing
		{
			[CompilerGenerated]
			get
			{
				return DDnhM0AUnEA;
			}
			[CompilerGenerated]
			set
			{
				DDnhM0AUnEA = value;
			}
		}

		public double BaseElevation
		{
			[CompilerGenerated]
			get
			{
				return FQ8hM2qKTMb;
			}
			[CompilerGenerated]
			set
			{
				FQ8hM2qKTMb = value;
			}
		}

		public List<XYZ> Polygon
		{
			[CompilerGenerated]
			get
			{
				return EbIhMfCkk48;
			}
			[CompilerGenerated]
			set
			{
				EbIhMfCkk48 = value;
			}
		}

		internal static bool cPXjEFyGv7mydsjEI2aN()
		{
			return C8taVAyGbZyvpqUYlcEr == null;
		}
	}

	private sealed class MNmc4YhMIPTekVJC8E1c
	{
		[CompilerGenerated]
		private XYZ V4ihMyYSSN9;

		[CompilerGenerated]
		private XYZ JIohMS8YL4i;

		[CompilerGenerated]
		private string lsphMWYqVNB = string.Empty;

		[CompilerGenerated]
		private double lrQhM8q2gpD;

		private static object IT5ZSByGGdUM67MpLx27;

		public XYZ Start
		{
			[CompilerGenerated]
			get
			{
				return V4ihMyYSSN9;
			}
			[CompilerGenerated]
			set
			{
				V4ihMyYSSN9 = value;
			}
		}

		public XYZ End
		{
			[CompilerGenerated]
			get
			{
				return JIohMS8YL4i;
			}
			[CompilerGenerated]
			set
			{
				JIohMS8YL4i = value;
			}
		}

		public string SourceUniqueId
		{
			[CompilerGenerated]
			get
			{
				return lsphMWYqVNB;
			}
			[CompilerGenerated]
			set
			{
				lsphMWYqVNB = value;
			}
		}

		public double ElevationMm
		{
			[CompilerGenerated]
			get
			{
				return lrQhM8q2gpD;
			}
			[CompilerGenerated]
			set
			{
				lrQhM8q2gpD = value;
			}
		}

		public MNmc4YhMIPTekVJC8E1c(XYZ xyz_2, XYZ xyz_3)
		{
			Start = xyz_2;
			End = xyz_3;
		}

		internal static bool EstlToyGhmLilVQaq6BX()
		{
			return IT5ZSByGGdUM67MpLx27 == null;
		}
	}

	private sealed class Fv3DxVhM5jincRv25WvW
	{
		[CompilerGenerated]
		private readonly XYZ qdEhMutAosS;

		[CompilerGenerated]
		private readonly XYZ P1bhM1omyjt;

		private static object itRWSyyGQECS2xq8OvOY;

		public XYZ Point
		{
			[CompilerGenerated]
			get
			{
				return qdEhMutAosS;
			}
		}

		public XYZ Tangent
		{
			[CompilerGenerated]
			get
			{
				return P1bhM1omyjt;
			}
		}

		public Fv3DxVhM5jincRv25WvW(XYZ xyz_1, XYZ xyz_2)
		{
			qdEhMutAosS = xyz_1;
			P1bhM1omyjt = xyz_2;
		}

		internal static bool ggU7XXyG6PFDccEDyy0k()
		{
			return itRWSyyGQECS2xq8OvOY == null;
		}
	}

	private static object zLbAeQrUMZ4qnJpDBMoR;

	public static StairImportedPlan wbLcobw3UJn(Document document_0, object object_1, out string string_0)
	{
		if (document_0 == null)
		{
			throw new ArgumentNullException("document");
		}
		return iEncoBjJMTL(document_0, document_0, object_1, Transform.Identity, null, out string_0);
	}

	public static StairImportedPlan JrJcovngAYY(Document document_0, object object_1, object object_2, out string string_0)
	{
		if (document_0 == null)
		{
			throw new ArgumentNullException("hostDocument");
		}
		if (object_1 == null)
		{
			throw new ArgumentNullException("linkInstance");
		}
		Document linkDocument = ((RevitLinkInstance)object_1).GetLinkDocument();
		if (linkDocument == null)
		{
			throw new InvalidOperationException("Revit Link chua duoc nap hoac dang khong kha dung.");
		}
		return iEncoBjJMTL(document_0, linkDocument, object_2, ((Instance)object_1).GetTotalTransform(), (Element)object_1, out string_0);
	}

	private static StairImportedPlan iEncoBjJMTL(Document document_0, Document document_1, object object_1, Transform transform_0, Element element_0, out string string_0)
	{
		transform_0 = transform_0 ?? Transform.Identity;
		Stairs stairs = JIpcohKypYT(object_1);
		if (stairs != null)
		{
			StairRawProfile stairRawProfile = cugcowIVwdX(document_1, stairs, transform_0);
			try
			{
				StairImportedPlan stairImportedPlan = kopcoGjx3KA(document_0, document_1, object_1, transform_0, element_0, out string_0);
				stairImportedPlan.RawProfile = stairRawProfile;
				if (stairRawProfile.Segments.Any((StairRawProfileSegment segment) => (segment.SourceUniqueId ?? string.Empty).Contains("|corner|")))
				{
					if (StairPlanImporter.cPsc47j0ybV(stairImportedPlan, out var string_1))
					{
						stairImportedPlan.UsesRawProfileRecognition = true;
						string_0 += " Da bo canh vat va dung lai ket qua tu profile da sua.";
					}
					else
					{
						string_0 = string_0 + " Profile goc da bo canh vat nhung chua dung lai duoc ket qua: " + string_1;
					}
				}
				return stairImportedPlan;
			}
			catch (Exception ex)
			{
				StairImportedPlan result = Y7pcoEUCgCo(document_0, document_1, stairs, transform_0, element_0, stairRawProfile);
				string_0 = $"Da doc profile goc: {stairRawProfile.Count(StairRawProfileKind.RunBoundary)} Boundary, {stairRawProfile.Count(StairRawProfileKind.Riser)} Riser, {stairRawProfile.Count(StairRawProfileKind.StairPath)} Path, {stairRawProfile.Count(StairRawProfileKind.LandingBoundary)} Landing. " + "Chua tao profile nhan dien: " + ex.Message;
				return result;
			}
		}
		throw new InvalidOperationException("Doi tuong da chon khong phai Stairs, StairsRun hoac StairsLanding.");
	}

	private static StairImportedPlan kopcoGjx3KA(Document document_0, Document document_1, object object_1, Transform transform_0, Element element_0, out string string_0)
	{
		transform_0 = transform_0 ?? Transform.Identity;
		Stairs stairs = JIpcohKypYT(object_1);
		if (stairs == null)
		{
			throw new InvalidOperationException("Doi tuong da chon khong phai Stairs, StairsRun hoac StairsLanding.");
		}
		List<uNGotPhMUlYAGlWhsNpv> list = (from id in stairs.GetStairsRuns()
			select document_1.GetElement(id) as StairsRun into run
			where run != null
			orderby run.BaseElevation, run.TopElevation
			select Hckco4sCKc8(document_1, run, transform_0)).ToList();
		if (list.Count == 0)
		{
			throw new InvalidOperationException("Stair Revit khong co Run hop le de doc mat bang.");
		}
		List<rbTfuMhMXtbwldNNbQkc> list2 = (from id in stairs.GetStairsLandings()
			select document_1.GetElement(id) as StairsLanding into landing
			where landing != null
			select YbEcoobNk9r(landing, transform_0) into landing
			where landing.Polygon.Count >= 3
			select landing).ToList();
		m8QcoYCVRft(list);
		StairImportedPlan plan = null;
		int num;
		if (list.Count == 1)
		{
			num = (GfGckL38V13(document_0, document_1, stairs, list[0], transform_0, element_0, out plan) ? 1 : 0);
			if (num != 0)
			{
				goto IL_02dc;
			}
		}
		else
		{
			num = 0;
		}
		if (list.Count != 1)
		{
			goto IL_02dc;
		}
		int num2 = (KFdcozyYEKs(document_0, document_1, stairs, list[0], transform_0, element_0, out plan) ? 1 : 0);
		goto IL_02dd;
		IL_02dd:
		bool flag = (byte)num2 != 0;
		if (num == 0 && !flag)
		{
			plan = JaYcodG3Zma(document_0, document_1, stairs, list, list2, transform_0, element_0);
		}
		int num3 = Math.Max(1, stairs.ActualRisersNumber);
		int num4 = Enumerable.Range(0, plan.IntervalCount).Count(plan.IntervalHasRise);
		if (num4 == num3 || num4 == num3 - 1)
		{
			int num5 = Enumerable.Count(plan.LandingIntervalIndices, (int index) => index >= 0 && index < plan.IntervalPolygons.Count && plan.IntervalPolygons[index].IsValid);
			string value = ((element_0 == null) ? "Stair Revit" : "Stair trong Revit Link");
			string_0 = $"Da doc {value} '{plan.SourceStairName}': {list.Count} Run Revit, {plan.SourceFlightCount} ve nhan dien, {list2.Count} Landing Revit, {plan.FootprintLandingCount} chieu nghi suy ra tu footprint, {num3} co bac, {plan.IntervalCount} khoang hinh hoc, ghep {num5}/{plan.LandingIntervalIndices.Count} chieu nghi.";
			if (!(plan.SourceTreadFinishMm <= 0.0) || plan.SourceRiserFinishMm > 0.0)
			{
				string_0 += $" Cau tao tu Run Type '{plan.SourceRunTypeName}': gach mat bac {plan.SourceTreadFinishMm:F0} mm, gach co bac {plan.SourceRiserFinishMm:F0} mm, mui bac {plan.SourceNosingLengthMm:F0} mm.";
			}
			if (num != 0)
			{
				string_0 += $" Da dung Sketch Profile: {list[0].SketchRisers.Count} Riser, {list[0].BoundaryCurveCount} Boundary, {list[0].PathCurveCount} Path.";
			}
			else if (flag)
			{
				string_0 += " Da dung polygon mat bac truc tiep tu Geometry.";
			}
			else if (list.Count == 1)
			{
				string_0 += $" Fallback tim/footprint: Sketch co {list[0].SketchRisers.Count} Riser, Geometry co {list[0].TreadFaces.Count} mat ngang, can {list[0].ExpectedIntervalCount + 1} Riser.";
			}
			if (plan.CurvedIntervalIndices.Count > 0 || plan.RejectedCurvedIntervalCount > 0)
			{
				string_0 = string_0 + $" Bien cong that: {plan.CurvedIntervalIndices.Count} khoang" + ((plan.RejectedCurvedIntervalCount <= 0) ? "." : $", {plan.RejectedCurvedIntervalCount} khoang phai lui ve day cung.");
			}
			if (plan.TransitionIntervalCount <= plan.FootprintLandingCount)
			{
				if (num5 < plan.LandingIntervalIndices.Count)
				{
					string_0 += " Co vi tri chuyen ve khong co StairsLanding, can kiem tra preview.";
				}
			}
			else
			{
				string_0 += " Co vung chuyen ve chua cat duoc tu footprint, can kiem tra preview.";
			}
			return plan;
		}
		throw new InvalidOperationException($"So bac doc tu hinh hoc ({num4}) khong khop Stair Revit ({num3}).");
		IL_02dc:
		num2 = 0;
		goto IL_02dd;
	}

	private static Stairs JIpcohKypYT(object object_1)
	{
		if (!(object_1 is Stairs result))
		{
			if (object_1 is StairsRun stairsRun)
			{
				return stairsRun.GetStairs();
			}
			if (!(object_1 is StairsLanding stairsLanding))
			{
				return null;
			}
			return stairsLanding.GetStairs();
		}
		return result;
	}

	private static StairRawProfile cugcowIVwdX(Document document_0, Stairs stairs_0, Transform transform_0)
	{
		List<Pip2jXhltDhGPKSyj2Lo> list = new List<Pip2jXhltDhGPKSyj2Lo>();
		List<StairsRun> list2 = (from run in (from id in stairs_0.GetStairsRuns()
				select document_0.GetElement(id) as StairsRun into run
				where run != null
				select run).ToList()
			orderby run.BaseElevation, run.TopElevation
			select run).ToList();
		List<uNGotPhMUlYAGlWhsNpv> list3 = (from run in list2
			select new uNGotPhMUlYAGlWhsNpv
			{
				Run = run,
				Path = Dr9cokLVmCb(run.GetStairsPath(), transform_0)
			} into item
			where item.Path.Count >= 2
			select item).ToList();
		m8QcoYCVRft(list3);
		Dictionary<string, List<XYZ>> dictionary = list3.ToDictionary((uNGotPhMUlYAGlWhsNpv item) => item.Run.UniqueId, (uNGotPhMUlYAGlWhsNpv item) => item.Path, StringComparer.Ordinal);
		foreach (StairsRun M9vhxcWeaLa in list2)
		{
			aOEcoQWsQYG(list, M9vhxcWeaLa.GetFootprintBoundary(), transform_0, StairRawProfileKind.RunBoundary, M9vhxcWeaLa.UniqueId, M9vhxcWeaLa.UniqueId);
			if (!dictionary.TryGetValue(M9vhxcWeaLa.UniqueId, out var value) || value.Count < 2)
			{
				aOEcoQWsQYG(list, M9vhxcWeaLa.GetStairsPath(), transform_0, StairRawProfileKind.StairPath, M9vhxcWeaLa.UniqueId, M9vhxcWeaLa.UniqueId);
			}
			else
			{
				string sourceUniqueId = $"{M9vhxcWeaLa.UniqueId}|{3}|0";
				for (int num = 0; num < value.Count - 1; num++)
				{
					XYZ xYZ = new XYZ(value[num].X, value[num].Y, 0.0);
					XYZ xYZ2 = new XYZ(value[num + 1].X, value[num + 1].Y, 0.0);
					if (WlhckEUWCm8(xYZ, xYZ2) > 1E-07)
					{
						list.Add(new Pip2jXhltDhGPKSyj2Lo
						{
							SourceUniqueId = sourceUniqueId,
							SourceRunUniqueId = M9vhxcWeaLa.UniqueId,
							Kind = StairRawProfileKind.StairPath,
							Start = xYZ,
							End = xYZ2
						});
					}
				}
			}
			int num2 = Enumerable.Count(list, (Pip2jXhltDhGPKSyj2Lo segment) => segment.Kind == StairRawProfileKind.Riser && segment.SourceRunUniqueId == M9vhxcWeaLa.UniqueId);
			foreach (ElementId dependentElement in M9vhxcWeaLa.GetDependentElements(null))
			{
				CurveElement curveElement = document_0.GetElement(dependentElement) as CurveElement;
				if (qKXckvoynew(curveElement))
				{
					aOEcoQWsQYG(list, new Curve[1] { curveElement.GeometryCurve }, transform_0, StairRawProfileKind.Riser, curveElement.UniqueId, M9vhxcWeaLa.UniqueId);
				}
			}
			if (Enumerable.Count(list, (Pip2jXhltDhGPKSyj2Lo segment) => segment.Kind == StairRawProfileKind.Riser && segment.SourceRunUniqueId == M9vhxcWeaLa.UniqueId) == num2)
			{
				c4jco6uf2cH(document_0, M9vhxcWeaLa, transform_0, list);
			}
		}
		foreach (ElementId stairsLanding2 in stairs_0.GetStairsLandings())
		{
			if (document_0.GetElement(stairsLanding2) is StairsLanding stairsLanding)
			{
				aOEcoQWsQYG(list, stairsLanding.GetFootprintBoundary(), transform_0, StairRawProfileKind.LandingBoundary, stairsLanding.UniqueId, string.Empty);
			}
		}
		list = xpicorvjZ7Y(list);
		if (list.Count == 0)
		{
			throw new InvalidOperationException("Stair Revit khong co duong profile co the doc duoc.");
		}
		double num3 = list.Min((Pip2jXhltDhGPKSyj2Lo segment) => Math.Min(segment.Start.X, segment.End.X));
		double num4 = list.Min((Pip2jXhltDhGPKSyj2Lo segment) => Math.Min(segment.Start.Y, segment.End.Y));
		double sourceOriginZInternal = iwWckFCaVcP(transform_0, stairs_0.BaseElevation);
		StairRawProfile stairRawProfile = new StairRawProfile
		{
			SourceOriginXInternal = num3,
			SourceOriginYInternal = num4,
			SourceOriginZInternal = sourceOriginZInternal
		};
		foreach (Pip2jXhltDhGPKSyj2Lo item in list)
		{
			stairRawProfile.Segments.Add(new StairRawProfileSegment
			{
				SourceUniqueId = item.SourceUniqueId,
				SourceRunUniqueId = item.SourceRunUniqueId,
				OriginalKind = item.Kind,
				Kind = item.Kind,
				Start = new StairPlanPoint(Cx7ckkvbCEA(item.Start.X - num3), Cx7ckkvbCEA(item.Start.Y - num4)),
				End = new StairPlanPoint(Cx7ckkvbCEA(item.End.X - num3), Cx7ckkvbCEA(item.End.Y - num4))
			});
		}
		return stairRawProfile;
	}

	private static void aOEcoQWsQYG(ICollection<Pip2jXhltDhGPKSyj2Lo> icollection_0, IEnumerable<Curve> ienumerable_0, object object_1, StairRawProfileKind stairRawProfileKind_0, string string_0, string string_1)
	{
		if (ienumerable_0 == null)
		{
			return;
		}
		int num = 0;
		foreach (Curve item in ienumerable_0.Where((Curve value) => value != null))
		{
			string sourceUniqueId = ((!string.IsNullOrEmpty(string_0)) ? $"{string_0}|{(int)stairRawProfileKind_0}|{num}" : string.Empty);
			List<XYZ> list = item.Tessellate().Select(((Transform)object_1).OfPoint).ToList();
			for (int num2 = 0; num2 < list.Count - 1; num2++)
			{
				XYZ xYZ = new XYZ(list[num2].X, list[num2].Y, 0.0);
				XYZ xYZ2 = new XYZ(list[num2 + 1].X, list[num2 + 1].Y, 0.0);
				if (WlhckEUWCm8(xYZ, xYZ2) > 1E-07)
				{
					icollection_0.Add(new Pip2jXhltDhGPKSyj2Lo
					{
						Start = xYZ,
						End = xYZ2,
						Kind = stairRawProfileKind_0,
						SourceUniqueId = sourceUniqueId,
						SourceRunUniqueId = (string_1 ?? string.Empty)
					});
				}
			}
			num++;
		}
	}

	private static void c4jco6uf2cH(Document document_0, object object_1, object object_2, ICollection<Pip2jXhltDhGPKSyj2Lo> icollection_0)
	{
		List<Pip2jXhltDhGPKSyj2Lo> list = new List<Pip2jXhltDhGPKSyj2Lo>();
		aOEcoQWsQYG(list, ((StairsRun)object_1).GetFootprintBoundary(), object_2, StairRawProfileKind.RunBoundary, ((Element)object_1).UniqueId, ((Element)object_1).UniqueId);
		if (list.Count == 0)
		{
			return;
		}
		double num = list.Min((Pip2jXhltDhGPKSyj2Lo segment) => Math.Min(segment.Start.X, segment.End.X));
		double num2 = list.Min((Pip2jXhltDhGPKSyj2Lo segment) => Math.Min(segment.Start.Y, segment.End.Y));
		double num3 = list.Max((Pip2jXhltDhGPKSyj2Lo segment) => Math.Max(segment.Start.X, segment.End.X));
		double num4 = list.Max((Pip2jXhltDhGPKSyj2Lo segment) => Math.Max(segment.Start.Y, segment.End.Y));
		double num5 = Math.Max(((StairsRun)object_1).ActualRunWidth * 0.15, pMuckAfpQoe(100.0));
		foreach (CurveElement item in new FilteredElementCollector(document_0).OfClass(typeof(CurveElement)).OfCategory(BuiltInCategory.OST_StairsSketchRiserLines).Cast<CurveElement>())
		{
			Curve geometryCurve = item.GeometryCurve;
			if (geometryCurve == null)
			{
				continue;
			}
			List<XYZ> list2 = geometryCurve.Tessellate().Select(((Transform)object_2).OfPoint).ToList();
			if (list2.Count >= 2)
			{
				XYZ xYZ = kqMckaPrNqY(list2[0], list2[list2.Count - 1]);
				if (!(xYZ.X < num - num5) && !(xYZ.X > num3 + num5) && !(xYZ.Y < num2 - num5) && !(xYZ.Y > num4 + num5))
				{
					aOEcoQWsQYG(icollection_0, new Curve[1] { geometryCurve }, object_2, StairRawProfileKind.Riser, item.UniqueId, ((Element)object_1).UniqueId);
				}
			}
		}
	}

	private static List<Pip2jXhltDhGPKSyj2Lo> xpicorvjZ7Y(IEnumerable<Pip2jXhltDhGPKSyj2Lo> ienumerable_0)
	{
		double nuthxZbSD6C = pMuckAfpQoe(0.5);
		List<Pip2jXhltDhGPKSyj2Lo> list = new List<Pip2jXhltDhGPKSyj2Lo>();
		foreach (Pip2jXhltDhGPKSyj2Lo GnihxRsfpWt in ienumerable_0)
		{
			if (!list.Any((Pip2jXhltDhGPKSyj2Lo existing) =>
			{
				if (existing.Kind != GnihxRsfpWt.Kind)
				{
					return false;
				}
				if (WlhckEUWCm8(existing.Start, GnihxRsfpWt.Start) <= nuthxZbSD6C && !(WlhckEUWCm8(existing.End, GnihxRsfpWt.End) > nuthxZbSD6C))
				{
					return true;
				}
				return !(WlhckEUWCm8(existing.Start, GnihxRsfpWt.End) > nuthxZbSD6C) && WlhckEUWCm8(existing.End, GnihxRsfpWt.Start) <= nuthxZbSD6C;
			}))
			{
				list.Add(GnihxRsfpWt);
			}
		}
		return list;
	}

	private static void HoUcoX8gdRl(List<Pip2jXhltDhGPKSyj2Lo> list_0, string string_0)
	{
		if (list_0 == null || string.IsNullOrEmpty(string_0))
		{
			return;
		}
		List<Pip2jXhltDhGPKSyj2Lo> list = list_0.Where((Pip2jXhltDhGPKSyj2Lo segment) => segment.Kind == StairRawProfileKind.RunBoundary && string.Equals(segment.SourceRunUniqueId, string_0, StringComparison.Ordinal)).ToList();
		List<Pip2jXhltDhGPKSyj2Lo> list2 = list_0.Where((Pip2jXhltDhGPKSyj2Lo segment) => segment.Kind == StairRawProfileKind.Riser && string.Equals(segment.SourceRunUniqueId, string_0, StringComparison.Ordinal)).ToList();
		if (list.Count < 3)
		{
			return;
		}
		Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo = list.OrderByDescending((Pip2jXhltDhGPKSyj2Lo segment) => WlhckEUWCm8(segment.Start, segment.End)).First();
		XYZ xYZ = efPckgdeFQn(pip2jXhltDhGPKSyj2Lo.End - pip2jXhltDhGPKSyj2Lo.Start);
		double double_ = pMuckAfpQoe(25.0);
		fksco0vkBJh(list_0, list, xYZ, double_);
		foreach (Pip2jXhltDhGPKSyj2Lo item3 in list.ToList())
		{
			bool num = ExfcoWX1VwZ(item3, list2, double_) || Inqco1n6gYb(item3, list2, double_);
			bool flag = q0ecoyUG5Jq(item3, list, xYZ);
			if (!num && !flag)
			{
				continue;
			}
			Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo2 = ((!flag) ? FCXco7qdojJ(list, item3, item3.Start, double_) : vrXcoS1FR5g(list, item3, item3.Start, xYZ, double_));
			Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo3 = ((!flag) ? FCXco7qdojJ(list, item3, item3.End, double_) : vrXcoS1FR5g(list, item3, item3.End, xYZ, double_));
			if (pip2jXhltDhGPKSyj2Lo2 == null || pip2jXhltDhGPKSyj2Lo3 == null || pip2jXhltDhGPKSyj2Lo2 == pip2jXhltDhGPKSyj2Lo3)
			{
				continue;
			}
			XYZ xYZ2 = C3XcoOnhETg(pip2jXhltDhGPKSyj2Lo2, item3.Start, double_);
			XYZ xYZ3 = C3XcoOnhETg(pip2jXhltDhGPKSyj2Lo3, item3.End, double_);
			if (xYZ2 == null || xYZ3 == null)
			{
				continue;
			}
			xYZ2 = efPckgdeFQn(xYZ2);
			xYZ3 = efPckgdeFQn(xYZ3);
			if (!ifBco8Q2VDH(item3, pip2jXhltDhGPKSyj2Lo2, xYZ2, pip2jXhltDhGPKSyj2Lo3, xYZ3, out var xyz_))
			{
				continue;
			}
			double num2 = WlhckEUWCm8(item3.Start, item3.End);
			double num3 = WlhckEUWCm8(item3.Start, xyz_);
			double num4 = WlhckEUWCm8(xyz_, item3.End);
			double num5 = Math.Max(num2 * 2.5, pMuckAfpQoe(200.0));
			if (!(num3 <= 1E-07) && !(num4 <= 1E-07) && !(num3 > num5) && !(num4 > num5))
			{
				int num6 = list_0.IndexOf(item3);
				if (num6 >= 0)
				{
					list_0.RemoveAt(num6);
					list.Remove(item3);
					Pip2jXhltDhGPKSyj2Lo item = Q3ncoKRr0MY(item3, item3.Start, xyz_, 0);
					Pip2jXhltDhGPKSyj2Lo item2 = Q3ncoKRr0MY(item3, xyz_, item3.End, 1);
					list_0.Insert(num6, item2);
					list_0.Insert(num6, item);
					list.Add(item);
					list.Add(item2);
				}
			}
		}
	}

	private static void fksco0vkBJh(List<Pip2jXhltDhGPKSyj2Lo> list_0, List<Pip2jXhltDhGPKSyj2Lo> list_1, XYZ xyz_0, double double_0)
	{
		foreach (List<Pip2jXhltDhGPKSyj2Lo> item3 in (from @group in list_1.Where((Pip2jXhltDhGPKSyj2Lo segment) => !string.IsNullOrEmpty(segment.SourceUniqueId)).GroupBy((Pip2jXhltDhGPKSyj2Lo segment) => segment.SourceUniqueId, StringComparer.Ordinal)
			select @group.ToList() into @group
			where @group.Count > 1
			select @group).ToList())
		{
			if (!z8Pco2uEoVm(item3, pMuckAfpQoe(2.0), out var xyz_1, out var xyz_2))
			{
				continue;
			}
			double num = Math.Abs(efPckgdeFQn(xyz_2 - xyz_1).DotProduct(xyz_0));
			if (num <= 0.15 || num >= 0.85)
			{
				continue;
			}
			Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo = IfYcoIZMqSK(list_1, item3, xyz_1, xyz_0, double_0);
			Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo2 = IfYcoIZMqSK(list_1, item3, xyz_2, xyz_0, double_0);
			if (pip2jXhltDhGPKSyj2Lo == null || pip2jXhltDhGPKSyj2Lo2 == null || pip2jXhltDhGPKSyj2Lo == pip2jXhltDhGPKSyj2Lo2)
			{
				continue;
			}
			XYZ xYZ = C3XcoOnhETg(pip2jXhltDhGPKSyj2Lo, xyz_1, double_0);
			XYZ xYZ2 = C3XcoOnhETg(pip2jXhltDhGPKSyj2Lo2, xyz_2, double_0);
			if (xYZ == null || xYZ2 == null)
			{
				continue;
			}
			xYZ = efPckgdeFQn(xYZ);
			xYZ2 = efPckgdeFQn(xYZ2);
			Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_ = new Pip2jXhltDhGPKSyj2Lo
			{
				Start = xyz_1,
				End = xyz_2,
				Kind = StairRawProfileKind.RunBoundary,
				SourceUniqueId = item3[0].SourceUniqueId,
				SourceRunUniqueId = item3[0].SourceRunUniqueId
			};
			if (!ifBco8Q2VDH(pip2jXhltDhGPKSyj2Lo_, pip2jXhltDhGPKSyj2Lo, xYZ, pip2jXhltDhGPKSyj2Lo2, xYZ2, out var xyz_3))
			{
				continue;
			}
			double num2 = WlhckEUWCm8(xyz_1, xyz_2);
			double num3 = WlhckEUWCm8(xyz_1, xyz_3);
			double num4 = WlhckEUWCm8(xyz_3, xyz_2);
			double num5 = Math.Max(num2 * 2.5, pMuckAfpQoe(200.0));
			if (num3 <= 1E-07 || num4 <= 1E-07 || num3 > num5 || num4 > num5)
			{
				continue;
			}
			int index = (from segment in item3
				select list_0.IndexOf(segment) into num6
				where num6 >= 0
				select num6).DefaultIfEmpty(list_0.Count).Min();
			foreach (Pip2jXhltDhGPKSyj2Lo item4 in item3)
			{
				list_0.Remove(item4);
				list_1.Remove(item4);
			}
			Pip2jXhltDhGPKSyj2Lo item = Q3ncoKRr0MY(pip2jXhltDhGPKSyj2Lo_, xyz_1, xyz_3, 0);
			Pip2jXhltDhGPKSyj2Lo item2 = Q3ncoKRr0MY(pip2jXhltDhGPKSyj2Lo_, xyz_3, xyz_2, 1);
			list_0.Insert(index, item2);
			list_0.Insert(index, item);
			list_1.Add(item);
			list_1.Add(item2);
		}
	}

	private static bool z8Pco2uEoVm(IList<Pip2jXhltDhGPKSyj2Lo> ilist_0, double double_0, out XYZ xyz_0, out XYZ xyz_1)
	{
		xyz_0 = null;
		xyz_1 = null;
		List<XYZ> list = new List<XYZ>();
		foreach (Pip2jXhltDhGPKSyj2Lo FXPhMApTCkb in ilist_0)
		{
			if (Enumerable.Count(ilist_0, (Pip2jXhltDhGPKSyj2Lo other) => GBKcoq0Md1e(other, FXPhMApTCkb.Start, double_0)) == 1)
			{
				p95cofQMRSM(list, FXPhMApTCkb.Start, double_0);
			}
			if (Enumerable.Count(ilist_0, (Pip2jXhltDhGPKSyj2Lo other) => GBKcoq0Md1e(other, FXPhMApTCkb.End, double_0)) == 1)
			{
				p95cofQMRSM(list, FXPhMApTCkb.End, double_0);
			}
		}
		if (list.Count == 2)
		{
			xyz_0 = list[0];
			xyz_1 = list[1];
			double num = WlhckEUWCm8(xyz_0, xyz_1);
			if (num > 1E-07)
			{
				XYZ xyz_2 = efPckgdeFQn(xyz_1 - xyz_0);
				double num2 = pMuckAfpQoe(10.0);
				double num3 = 0.0;
				foreach (Pip2jXhltDhGPKSyj2Lo item in ilist_0)
				{
					num3 += WlhckEUWCm8(item.Start, item.End);
					if (!(Math.Abs(ffTckK3I7TG(item.Start - xyz_0, xyz_2)) <= num2) || Math.Abs(ffTckK3I7TG(item.End - xyz_0, xyz_2)) > num2)
					{
						return false;
					}
				}
				return num3 <= num * 1.02;
			}
			return false;
		}
		return false;
	}

	private static void p95cofQMRSM(ICollection<XYZ> icollection_0, XYZ xyz_0, double double_0)
	{
		if (!icollection_0.Any((XYZ existing) => WlhckEUWCm8(existing, xyz_0) <= double_0))
		{
			icollection_0.Add(xyz_0);
		}
	}

	private static Pip2jXhltDhGPKSyj2Lo IfYcoIZMqSK(IList<Pip2jXhltDhGPKSyj2Lo> ilist_0, IList<Pip2jXhltDhGPKSyj2Lo> ilist_1, XYZ xyz_0, XYZ xyz_1, double double_0)
	{
		return (from segment in ilist_0.Where((Pip2jXhltDhGPKSyj2Lo segment) => !ilist_1.Contains(segment) && GBKcoq0Md1e(segment, xyz_0, double_0)).Where((Pip2jXhltDhGPKSyj2Lo segment) =>
			{
				XYZ xYZ;
				try
				{
					xYZ = efPckgdeFQn(segment.End - segment.Start);
				}
				catch (InvalidOperationException)
				{
					return false;
				}
				double num = Math.Abs(xYZ.DotProduct(xyz_1));
				return !(num > 0.12) || num >= 0.88;
			})
			orderby WlhckEUWCm8(segment.Start, segment.End) descending
			select segment).FirstOrDefault();
	}

	private static bool q0ecoyUG5Jq(Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_0, IList<Pip2jXhltDhGPKSyj2Lo> ilist_0, XYZ xyz_0)
	{
		if (pip2jXhltDhGPKSyj2Lo_0 == null || xyz_0 == null)
		{
			return false;
		}
		if (Enumerable.Count(ilist_0, (Pip2jXhltDhGPKSyj2Lo segment) => !string.IsNullOrEmpty(pip2jXhltDhGPKSyj2Lo_0.SourceUniqueId) && string.Equals(segment.SourceUniqueId, pip2jXhltDhGPKSyj2Lo_0.SourceUniqueId, StringComparison.Ordinal)) == 1)
		{
			XYZ xYZ;
			try
			{
				xYZ = efPckgdeFQn(pip2jXhltDhGPKSyj2Lo_0.End - pip2jXhltDhGPKSyj2Lo_0.Start);
			}
			catch (InvalidOperationException)
			{
				return false;
			}
			double num = Math.Abs(xYZ.DotProduct(xyz_0));
			if (num <= 0.15)
			{
				return false;
			}
			return num < 0.85;
		}
		return false;
	}

	private static Pip2jXhltDhGPKSyj2Lo vrXcoS1FR5g(IList<Pip2jXhltDhGPKSyj2Lo> ilist_0, Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_0, XYZ xyz_0, XYZ xyz_1, double double_0)
	{
		return (from segment in ilist_0.Where((Pip2jXhltDhGPKSyj2Lo segment) => segment != pip2jXhltDhGPKSyj2Lo_0 && GBKcoq0Md1e(segment, xyz_0, double_0)).Where((Pip2jXhltDhGPKSyj2Lo segment) =>
			{
				XYZ xYZ;
				try
				{
					xYZ = efPckgdeFQn(segment.End - segment.Start);
				}
				catch (InvalidOperationException)
				{
					return false;
				}
				double num = Math.Abs(xYZ.DotProduct(xyz_1));
				return !(num > 0.12) || num >= 0.88;
			})
			orderby WlhckEUWCm8(segment.Start, segment.End) descending
			select segment).FirstOrDefault();
	}

	private static bool ExfcoWX1VwZ(Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_0, IList<Pip2jXhltDhGPKSyj2Lo> ilist_0, double double_0)
	{
		List<Pip2jXhltDhGPKSyj2Lo> list = ilist_0.Where((Pip2jXhltDhGPKSyj2Lo riser) => GBKcoq0Md1e(riser, pip2jXhltDhGPKSyj2Lo_0.Start, double_0)).ToList();
		List<Pip2jXhltDhGPKSyj2Lo> list2 = ilist_0.Where((Pip2jXhltDhGPKSyj2Lo riser) => GBKcoq0Md1e(riser, pip2jXhltDhGPKSyj2Lo_0.End, double_0)).ToList();
		foreach (Pip2jXhltDhGPKSyj2Lo item in list)
		{
			foreach (Pip2jXhltDhGPKSyj2Lo item2 in list2)
			{
				if (item != item2)
				{
					XYZ xyz_ = fmvcogTdI9x(item, pip2jXhltDhGPKSyj2Lo_0.Start);
					XYZ xyz_2 = fmvcogTdI9x(item2, pip2jXhltDhGPKSyj2Lo_0.End);
					if (!(WlhckEUWCm8(xyz_, xyz_2) > double_0))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private static bool ifBco8Q2VDH(Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_0, Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_1, XYZ xyz_0, Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_2, XYZ xyz_1, out XYZ xyz_2)
	{
		xyz_2 = null;
		double num = Math.Abs(xyz_0.DotProduct(xyz_1));
		if (num > 0.35)
		{
			if (num >= 0.95)
			{
				XYZ xYZ = xkbco5n3efK(pip2jXhltDhGPKSyj2Lo_0.Start, pip2jXhltDhGPKSyj2Lo_0.End, xyz_1);
				XYZ xYZ2 = xkbco5n3efK(pip2jXhltDhGPKSyj2Lo_0.End, pip2jXhltDhGPKSyj2Lo_0.Start, xyz_0);
				double num2 = r5LcouaDt5i(xYZ, pip2jXhltDhGPKSyj2Lo_2);
				double num3 = r5LcouaDt5i(xYZ2, pip2jXhltDhGPKSyj2Lo_1);
				xyz_2 = ((num2 > num3) ? xYZ2 : xYZ);
				return xyz_2 != null;
			}
			return false;
		}
		return Xx1coaApfHR(pip2jXhltDhGPKSyj2Lo_0.Start, xyz_0, pip2jXhltDhGPKSyj2Lo_0.End, xyz_1, out xyz_2);
	}

	private static XYZ xkbco5n3efK(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double num = (xyz_0 - xyz_1).DotProduct(xyz_2);
		return new XYZ(xyz_1.X + num * xyz_2.X, xyz_1.Y + num * xyz_2.Y, 0.0);
	}

	private static double r5LcouaDt5i(XYZ xyz_0, Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_0)
	{
		return Math.Min(WlhckEUWCm8(xyz_0, pip2jXhltDhGPKSyj2Lo_0.Start), WlhckEUWCm8(xyz_0, pip2jXhltDhGPKSyj2Lo_0.End));
	}

	private static bool Inqco1n6gYb(Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_0, IEnumerable<Pip2jXhltDhGPKSyj2Lo> ienumerable_0, double double_0)
	{
		return ienumerable_0.Any((Pip2jXhltDhGPKSyj2Lo riser) => (!(WlhckEUWCm8(pip2jXhltDhGPKSyj2Lo_0.Start, riser.Start) > double_0) && !(WlhckEUWCm8(pip2jXhltDhGPKSyj2Lo_0.End, riser.End) > double_0)) || (!(WlhckEUWCm8(pip2jXhltDhGPKSyj2Lo_0.Start, riser.End) > double_0) && WlhckEUWCm8(pip2jXhltDhGPKSyj2Lo_0.End, riser.Start) <= double_0));
	}

	private static Pip2jXhltDhGPKSyj2Lo FCXco7qdojJ(IList<Pip2jXhltDhGPKSyj2Lo> ilist_0, Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_0, XYZ xyz_0, double double_0)
	{
		return (from segment in ilist_0
			where segment != pip2jXhltDhGPKSyj2Lo_0 && GBKcoq0Md1e(segment, xyz_0, double_0)
			orderby WlhckEUWCm8(segment.Start, segment.End) descending
			select segment).FirstOrDefault();
	}

	private static XYZ C3XcoOnhETg(Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_0, XYZ xyz_0, double double_0)
	{
		if (WlhckEUWCm8(pip2jXhltDhGPKSyj2Lo_0.Start, xyz_0) > double_0)
		{
			if (WlhckEUWCm8(pip2jXhltDhGPKSyj2Lo_0.End, xyz_0) > double_0)
			{
				return null;
			}
			return pip2jXhltDhGPKSyj2Lo_0.Start - xyz_0;
		}
		return pip2jXhltDhGPKSyj2Lo_0.End - xyz_0;
	}

	private static bool GBKcoq0Md1e(Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_0, XYZ xyz_0, double double_0)
	{
		if (!(WlhckEUWCm8(pip2jXhltDhGPKSyj2Lo_0.Start, xyz_0) > double_0))
		{
			return true;
		}
		return WlhckEUWCm8(pip2jXhltDhGPKSyj2Lo_0.End, xyz_0) <= double_0;
	}

	private static XYZ fmvcogTdI9x(Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_0, XYZ xyz_0)
	{
		if (!(WlhckEUWCm8(pip2jXhltDhGPKSyj2Lo_0.Start, xyz_0) > WlhckEUWCm8(pip2jXhltDhGPKSyj2Lo_0.End, xyz_0)))
		{
			return pip2jXhltDhGPKSyj2Lo_0.End;
		}
		return pip2jXhltDhGPKSyj2Lo_0.Start;
	}

	private static bool Xx1coaApfHR(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, out XYZ xyz_4)
	{
		xyz_4 = null;
		double num = ffTckK3I7TG(xyz_1, xyz_3);
		if (Math.Abs(num) > 1E-07)
		{
			double num2 = ffTckK3I7TG(xyz_2 - xyz_0, xyz_3) / num;
			xyz_4 = new XYZ(xyz_0.X + num2 * xyz_1.X, xyz_0.Y + num2 * xyz_1.Y, 0.0);
			return true;
		}
		return false;
	}

	private static Pip2jXhltDhGPKSyj2Lo Q3ncoKRr0MY(Pip2jXhltDhGPKSyj2Lo pip2jXhltDhGPKSyj2Lo_0, XYZ xyz_0, XYZ xyz_1, int int_0)
	{
		return new Pip2jXhltDhGPKSyj2Lo
		{
			Start = xyz_0,
			End = xyz_1,
			Kind = pip2jXhltDhGPKSyj2Lo_0.Kind,
			SourceUniqueId = $"{pip2jXhltDhGPKSyj2Lo_0.SourceUniqueId}|corner|{int_0}",
			SourceRunUniqueId = pip2jXhltDhGPKSyj2Lo_0.SourceRunUniqueId
		};
	}

	private static StairImportedPlan Y7pcoEUCgCo(Document document_0, Document document_1, Stairs stairs_0, object object_1, Element element_0, StairRawProfile stairRawProfile_0)
	{
		List<StairsRun> list = (from id in stairs_0.GetStairsRuns()
			select document_1.GetElement(id) as StairsRun into run
			where run != null
			select run).ToList();
		double double_ = ((list.Count == 0) ? 0.0 : Ywick7wfHVH(list.Select((StairsRun run) => Cx7ckkvbCEA(run.ActualRunWidth))));
		bool bool_ = list.Count > 0 && list.OrderBy((StairsRun run) => run.TopElevation).Last().EndsWithRiser;
		XYZ xyz_ = new XYZ(stairRawProfile_0.SourceOriginXInternal, stairRawProfile_0.SourceOriginYInternal, stairRawProfile_0.SourceOriginZInternal);
		StairImportedPlan stairImportedPlan = iRFckVbe2UR(document_0, document_1, stairs_0, object_1, element_0, xyz_, stairRawProfile_0.SourceOriginZInternal, bool_, double_, Math.Max(1, list.Count));
		stairImportedPlan.RawProfile = stairRawProfile_0;
		return stairImportedPlan;
	}

	private static uNGotPhMUlYAGlWhsNpv Hckco4sCKc8(Document document_0, object object_1, Transform transform_0)
	{
		List<XYZ> list = Dr9cokLVmCb(((StairsRun)object_1).GetStairsPath(), transform_0);
		if (list.Count >= 2)
		{
			List<lX2rTkhMQPQtel7edK4T> list2 = new List<lX2rTkhMQPQtel7edK4T>();
			foreach (Curve item in ((StairsRun)object_1).GetFootprintBoundary())
			{
				List<XYZ> list3 = item.Tessellate().Select(transform_0.OfPoint).ToList();
				for (int i = 0; i < list3.Count - 1; i++)
				{
					MLTckqnZam4(list2, list3[i], list3[i + 1]);
				}
			}
			double actualRunWidth = ((StairsRun)object_1).ActualRunWidth;
			double num = ((actualRunWidth <= pMuckAfpQoe(100.0)) ? rYpckWsmrxk(list, list2) : 0.0);
			double num2 = ((actualRunWidth <= pMuckAfpQoe(100.0)) ? num : actualRunWidth);
			if (num2 > 1E-07)
			{
				List<MNmc4YhMIPTekVJC8E1c> sketchRisers = x0vck30C8As(document_0, object_1, transform_0, list2, num2);
				if (((StairsRun)object_1).EndsWithRiser)
				{
					Math.Max(1, ((StairsRun)object_1).ActualTreadsNumber);
				}
				else
				{
					Math.Max(1, ((StairsRun)object_1).ActualRisersNumber);
				}
				List<LahFa0hMP7oCSO2QSwo8> treadFaces = X8tckwKZj9o((Element)object_1, transform_0);
				return new uNGotPhMUlYAGlWhsNpv
				{
					Run = (StairsRun)object_1,
					Path = list,
					BoundarySegments = list2,
					WidthInternal = num2,
					BaseElevation = iwWckFCaVcP(transform_0, ((StairsRun)object_1).BaseElevation),
					TopElevation = iwWckFCaVcP(transform_0, ((StairsRun)object_1).TopElevation),
					RiserCount = Math.Max(1, ((StairsRun)object_1).ActualRisersNumber),
					TreadCount = Math.Max(1, ((StairsRun)object_1).ActualTreadsNumber),
					EndsWithRiser = ((StairsRun)object_1).EndsWithRiser,
					TreadFaces = treadFaces,
					SketchRisers = sketchRisers,
					FootprintPolygon = BdTcoAw2rDo(((StairsRun)object_1).GetFootprintBoundary(), transform_0),
					BoundaryCurveCount = ((StairsRun)object_1).GetFootprintBoundary().Count(),
					PathCurveCount = ((StairsRun)object_1).GetStairsPath().Count(),
					IsCurved = (((StairsRun)object_1).GetStairsPath().Any((Curve curve) => !(curve is Line)) || ((StairsRun)object_1).GetFootprintBoundary().Any((Curve curve) => !(curve is Line)))
				};
			}
			throw new InvalidOperationException($"Run Id {((Element)object_1).Id} khong tinh duoc chieu rong tu footprint.");
		}
		throw new InvalidOperationException($"Run Id {((Element)object_1).Id} khong co duong dan hop le.");
	}

	private static rbTfuMhMXtbwldNNbQkc YbEcoobNk9r(StairsLanding stairsLanding_0, Transform transform_0)
	{
		return new rbTfuMhMXtbwldNNbQkc
		{
			Landing = stairsLanding_0,
			BaseElevation = iwWckFCaVcP(transform_0, stairsLanding_0.BaseElevation),
			Polygon = BdTcoAw2rDo(stairsLanding_0.GetFootprintBoundary(), transform_0)
		};
	}

	private static List<XYZ> Dr9cokLVmCb(IEnumerable<Curve> ienumerable_0, Transform transform_0 = null)
	{
		if (ienumerable_0 != null)
		{
			List<List<XYZ>> list = (from curve in ienumerable_0
				select curve.Tessellate().ToList() into points
				where points.Count >= 2
				select (transform_0 == null) ? points : points.Select(transform_0.OfPoint).ToList()).ToList();
			if (list.Count != 0)
			{
				List<List<XYZ>> list2 = new List<List<XYZ>>();
				double num = pMuckAfpQoe(2.0);
				while (list.Count > 0)
				{
					List<XYZ> list3 = new List<XYZ>(list[0]);
					list.RemoveAt(0);
					bool flag;
					do
					{
						flag = false;
						int num2 = -1;
						int num3 = -1;
						double num4 = double.MaxValue;
						for (int num5 = 0; num5 < list.Count; num5++)
						{
							List<XYZ> list4 = list[num5];
							double[] array = new double[4]
							{
								WlhckEUWCm8(list3[list3.Count - 1], list4[0]),
								WlhckEUWCm8(list3[list3.Count - 1], list4[list4.Count - 1]),
								WlhckEUWCm8(list3[0], list4[list4.Count - 1]),
								WlhckEUWCm8(list3[0], list4[0])
							};
							for (int num6 = 0; num6 < array.Length; num6++)
							{
								if (array[num6] < num4)
								{
									num4 = array[num6];
									num2 = num5;
									num3 = num6;
								}
							}
						}
						if (num2 < 0 || num4 > num)
						{
							continue;
						}
						List<XYZ> list5 = list[num2];
						list.RemoveAt(num2);
						if (num3 == 1 || num3 == 3)
						{
							list5.Reverse();
						}
						if (num3 > 1)
						{
							if (!(WlhckEUWCm8(list5[list5.Count - 1], list3[0]) > num))
							{
								list5.RemoveAt(list5.Count - 1);
							}
							list5.AddRange(list3);
							list3 = list5;
						}
						else
						{
							if (!(WlhckEUWCm8(list3[list3.Count - 1], list5[0]) > num))
							{
								list5.RemoveAt(0);
							}
							list3.AddRange(list5);
						}
						flag = true;
					}
					while (flag && list.Count > 0);
					list2.Add(uUHcoFTp8Na(list3));
				}
				return list2.OrderByDescending(hG5ck4sY0jY).FirstOrDefault() ?? new List<XYZ>();
			}
			return new List<XYZ>();
		}
		return new List<XYZ>();
	}

	private static List<XYZ> BdTcoAw2rDo(IEnumerable<Curve> ienumerable_0, Transform transform_0 = null)
	{
		List<XYZ> list = Dr9cokLVmCb(ienumerable_0, transform_0);
		if (list.Count > 2 && WlhckEUWCm8(list[0], list[list.Count - 1]) <= 1E-07)
		{
			list.RemoveAt(list.Count - 1);
		}
		return list;
	}

	private static List<XYZ> uUHcoFTp8Na(IEnumerable<XYZ> ienumerable_0)
	{
		List<XYZ> list = new List<XYZ>();
		foreach (XYZ item in ienumerable_0)
		{
			XYZ xYZ = new XYZ(item.X, item.Y, 0.0);
			if (list.Count == 0 || WlhckEUWCm8(list[list.Count - 1], xYZ) > 1E-07)
			{
				list.Add(xYZ);
			}
		}
		return list;
	}

	private static void m8QcoYCVRft(IList<uNGotPhMUlYAGlWhsNpv> ilist_0)
	{
		if (ilist_0.Count > 1)
		{
			XYZ xyz_ = ilist_0[1].Path[0];
			XYZ xyz_2 = ilist_0[1].Path[ilist_0[1].Path.Count - 1];
			double num = Math.Min(WlhckEUWCm8(ilist_0[0].Path[ilist_0[0].Path.Count - 1], xyz_), WlhckEUWCm8(ilist_0[0].Path[ilist_0[0].Path.Count - 1], xyz_2));
			if (Math.Min(WlhckEUWCm8(ilist_0[0].Path[0], xyz_), WlhckEUWCm8(ilist_0[0].Path[0], xyz_2)) < num)
			{
				ilist_0[0].Path.Reverse();
			}
		}
		for (int i = 1; i < ilist_0.Count; i++)
		{
			XYZ xyz_3 = ilist_0[i - 1].Path[ilist_0[i - 1].Path.Count - 1];
			if (!(WlhckEUWCm8(xyz_3, ilist_0[i].Path[ilist_0[i].Path.Count - 1]) >= WlhckEUWCm8(xyz_3, ilist_0[i].Path[0])))
			{
				ilist_0[i].Path.Reverse();
			}
		}
	}

	private static StairImportedPlan JaYcodG3Zma(Document document_0, Document document_1, object object_1, IList<uNGotPhMUlYAGlWhsNpv> ilist_0, IList<rbTfuMhMXtbwldNNbQkc> ilist_1, object object_2, Element element_0)
	{
		List<MNmc4YhMIPTekVJC8E1c> list = new List<MNmc4YhMIPTekVJC8E1c>();
		List<int> list2 = new List<int>();
		Dictionary<int, List<XYZ>> dictionary = new Dictionary<int, List<XYZ>>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		List<Tuple<uNGotPhMUlYAGlWhsNpv, int, int>> list3 = new List<Tuple<uNGotPhMUlYAGlWhsNpv, int, int>>();
		double baseElevation = ilist_0[0].BaseElevation;
		for (int i = 0; i < ilist_0.Count; i++)
		{
			uNGotPhMUlYAGlWhsNpv uNGotPhMUlYAGlWhsNpv2 = ilist_0[i];
			int count = list.Count;
			if (i > 0)
			{
				int num = list.Count - 1;
				list2.Add(num);
				rbTfuMhMXtbwldNNbQkc rbTfuMhMXtbwldNNbQkc2 = CEMckULX0OO(ilist_0[i - 1], uNGotPhMUlYAGlWhsNpv2, ilist_1, hashSet);
				if (rbTfuMhMXtbwldNNbQkc2 != null)
				{
					dictionary[num] = rbTfuMhMXtbwldNNbQkc2.Polygon;
					hashSet.Add(rbTfuMhMXtbwldNNbQkc2.Landing.UniqueId);
				}
			}
			int num2 = ((!uNGotPhMUlYAGlWhsNpv2.EndsWithRiser) ? uNGotPhMUlYAGlWhsNpv2.RiserCount : uNGotPhMUlYAGlWhsNpv2.TreadCount);
			for (int j = 0; j <= num2; j++)
			{
				double double_ = (double)j / (double)num2;
				double num3 = (double)j / (double)uNGotPhMUlYAGlWhsNpv2.RiserCount;
				Fv3DxVhM5jincRv25WvW fv3DxVhM5jincRv25WvW = ONYckyBWRq5(uNGotPhMUlYAGlWhsNpv2.Path, double_);
				MNmc4YhMIPTekVJC8E1c mNmc4YhMIPTekVJC8E1c = HVDckSr74k2(fv3DxVhM5jincRv25WvW.Point, fv3DxVhM5jincRv25WvW.Tangent, uNGotPhMUlYAGlWhsNpv2.BoundarySegments, uNGotPhMUlYAGlWhsNpv2.WidthInternal);
				mNmc4YhMIPTekVJC8E1c.SourceUniqueId = uNGotPhMUlYAGlWhsNpv2.Run.UniqueId;
				mNmc4YhMIPTekVJC8E1c.ElevationMm = Cx7ckkvbCEA(uNGotPhMUlYAGlWhsNpv2.BaseElevation + (uNGotPhMUlYAGlWhsNpv2.TopElevation - uNGotPhMUlYAGlWhsNpv2.BaseElevation) * num3 - baseElevation);
				zFPckugDMZy(list.LastOrDefault(), mNmc4YhMIPTekVJC8E1c);
				list.Add(mNmc4YhMIPTekVJC8E1c);
			}
			list3.Add(Tuple.Create(uNGotPhMUlYAGlWhsNpv2, count, list.Count - 1));
		}
		if (list.Count >= 2)
		{
			XYZ bIRh966CyNM = kqMckaPrNqY(list[0].Start, list[0].End);
			StairImportedPlan plan = iRFckVbe2UR(document_0, document_1, object_1, object_2, element_0, bIRh966CyNM, baseElevation, ilist_0[ilist_0.Count - 1].EndsWithRiser, Ywick7wfHVH(ilist_0.Select((uNGotPhMUlYAGlWhsNpv uNGotPhMUlYAGlWhsNpv3) => Cx7ckkvbCEA(uNGotPhMUlYAGlWhsNpv3.WidthInternal))), ilist_0.Count);
			foreach (MNmc4YhMIPTekVJC8E1c item in list)
			{
				plan.Divisions.Add(new StairPlanDivision
				{
					Start = Fcyck1XFB2t(item.Start, bIRh966CyNM),
					End = Fcyck1XFB2t(item.End, bIRh966CyNM),
					SourceUniqueId = item.SourceUniqueId,
					ElevationMm = item.ElevationMm
				});
			}
			plan.LandingIntervalIndices.AddRange(list2.Where((int index) => index >= 0 && index < plan.IntervalCount));
			List<bool> list4 = X3pckidgmtN(list);
			for (int num4 = 0; num4 < list4.Count && num4 < plan.IntervalCount; num4++)
			{
				if (list4[num4] && !plan.LandingIntervalIndices.Contains(num4))
				{
					plan.WinderIntervalIndices.Add(num4);
				}
			}
			Dictionary<int, List<XYZ>> dictionary2 = cfpcopdrLZb(list3, list, list2, out var int_);
			for (int num5 = 0; num5 < plan.IntervalCount; num5++)
			{
				StairPlanPolygon stairPlanPolygon = new StairPlanPolygon();
				if (!dictionary.TryGetValue(num5, out var value))
				{
					if (dictionary2.TryGetValue(num5, out value))
					{
						stairPlanPolygon.Points = value.Select((XYZ point) => Fcyck1XFB2t(point, bIRh966CyNM)).ToList();
						plan.CurvedIntervalIndices.Add(num5);
					}
				}
				else
				{
					stairPlanPolygon.Points = value.Select((XYZ point) => Fcyck1XFB2t(point, bIRh966CyNM)).ToList();
				}
				plan.IntervalPolygons.Add(stairPlanPolygon);
			}
			plan.CurvedIntervalIndices.RemoveAll((int index) => index >= plan.IntervalCount);
			plan.RejectedCurvedIntervalCount = int_;
			if (plan.SourceStairWidthMm <= 100.0)
			{
				plan.SourceStairWidthMm = plan.TypicalWidthMm();
			}
			return plan;
		}
		throw new InvalidOperationException("Khong tao duoc du cac duong chia bac tu Stair Revit.");
	}

	private static Dictionary<int, List<XYZ>> cfpcopdrLZb(IList<Tuple<uNGotPhMUlYAGlWhsNpv, int, int>> ilist_0, IList<MNmc4YhMIPTekVJC8E1c> ilist_1, IList<int> ilist_2, out int int_0)
	{
		Dictionary<int, List<XYZ>> dictionary = new Dictionary<int, List<XYZ>>();
		int_0 = 0;
		foreach (Tuple<uNGotPhMUlYAGlWhsNpv, int, int> item4 in ilist_0)
		{
			uNGotPhMUlYAGlWhsNpv item = item4.Item1;
			if (!item.IsCurved || item.FootprintPolygon == null || item.FootprintPolygon.Count < 3)
			{
				continue;
			}
			int item2 = item4.Item2;
			int item3 = item4.Item3;
			if (item3 - item2 < 1)
			{
				continue;
			}
			List<MNmc4YhMIPTekVJC8E1c> list = new List<MNmc4YhMIPTekVJC8E1c>();
			for (int i = item2; i <= item3; i++)
			{
				list.Add(ilist_1[i]);
			}
			double double_ = Cx7ckkvbCEA(item.WidthInternal);
			for (int j = 0; j < list.Count - 1; j++)
			{
				int num = item2 + j;
				if (ilist_2.Contains(num))
				{
					continue;
				}
				List<XYZ> list2 = xcGckMfGDDv(item.FootprintPolygon, list, j);
				if (list2.Count >= 3)
				{
					List<StairPlanPoint> ireadOnlyList_ = list2.Select((XYZ point) => new StairPlanPoint(Cx7ckkvbCEA(point.X), Cx7ckkvbCEA(point.Y))).ToList();
					List<StairPlanPoint> ireadOnlyList_2 = BiVcotJyTnX(list[j], list[j + 1]);
					if (StairPolygonHelper.th7cF0Ujlr7(ireadOnlyList_, ireadOnlyList_2, double_))
					{
						List<StairPlanPoint> list3 = StairPolygonHelper.oKCcFDg8t1f(ireadOnlyList_, Cx7ckkvbCEA(2E-07));
						if (list3.Count >= 3)
						{
							dictionary[num] = list3.Select((StairPlanPoint point) => new XYZ(pMuckAfpQoe(point.X), pMuckAfpQoe(point.Y), 0.0)).ToList();
						}
						else
						{
							int_0++;
						}
					}
					else
					{
						int_0++;
					}
				}
				else
				{
					int_0++;
				}
			}
		}
		return dictionary;
	}

	private static List<StairPlanPoint> BiVcotJyTnX(MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_0, MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_1)
	{
		return new List<StairPlanPoint>
		{
			new StairPlanPoint(Cx7ckkvbCEA(mnmc4YhMIPTekVJC8E1c_0.Start.X), Cx7ckkvbCEA(mnmc4YhMIPTekVJC8E1c_0.Start.Y)),
			new StairPlanPoint(Cx7ckkvbCEA(mnmc4YhMIPTekVJC8E1c_0.End.X), Cx7ckkvbCEA(mnmc4YhMIPTekVJC8E1c_0.End.Y)),
			new StairPlanPoint(Cx7ckkvbCEA(mnmc4YhMIPTekVJC8E1c_1.End.X), Cx7ckkvbCEA(mnmc4YhMIPTekVJC8E1c_1.End.Y)),
			new StairPlanPoint(Cx7ckkvbCEA(mnmc4YhMIPTekVJC8E1c_1.Start.X), Cx7ckkvbCEA(mnmc4YhMIPTekVJC8E1c_1.Start.Y))
		};
	}

	private static bool KFdcozyYEKs(Document document_0, Document document_1, object object_1, uNGotPhMUlYAGlWhsNpv uNGotPhMUlYAGlWhsNpv_0, object object_2, Element element_0, out StairImportedPlan stairImportedPlan_0)
	{
		stairImportedPlan_0 = null;
		int num = (uNGotPhMUlYAGlWhsNpv_0.EndsWithRiser ? uNGotPhMUlYAGlWhsNpv_0.TreadCount : uNGotPhMUlYAGlWhsNpv_0.RiserCount);
		List<LahFa0hMP7oCSO2QSwo8> list = (from face in uNGotPhMUlYAGlWhsNpv_0.TreadFaces
			orderby face.Elevation, face.Centroid.X, face.Centroid.Y
			select face).ToList();
		if (list.Count != num || list.Count < 2 || !U3jckXlOZhe(list))
		{
			return false;
		}
		List<MNmc4YhMIPTekVJC8E1c> list2 = new List<MNmc4YhMIPTekVJC8E1c>();
		List<MNmc4YhMIPTekVJC8E1c> list3 = new List<MNmc4YhMIPTekVJC8E1c>();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			XYZ xyz_ = VLUck06WhOd(list, num2);
			if (JXKck23OhUH(list[num2].Polygon, xyz_, out var mnmc4YhMIPTekVJC8E1c_, out var mnmc4YhMIPTekVJC8E1c_2))
			{
				list2.Add(mnmc4YhMIPTekVJC8E1c_);
				list3.Add(mnmc4YhMIPTekVJC8E1c_2);
				continue;
			}
			return false;
		}
		List<MNmc4YhMIPTekVJC8E1c> list4 = new List<MNmc4YhMIPTekVJC8E1c> { list2[0] };
		for (int num3 = 1; num3 < list.Count; num3++)
		{
			MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_3 = list3[num3 - 1];
			MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_4 = list2[num3];
			zFPckugDMZy(mnmc4YhMIPTekVJC8E1c_3, mnmc4YhMIPTekVJC8E1c_4);
			list4.Add(v1XckfaGYJC(mnmc4YhMIPTekVJC8E1c_3, mnmc4YhMIPTekVJC8E1c_4));
		}
		list4.Add(list3[list3.Count - 1]);
		for (int num4 = 1; num4 < list4.Count; num4++)
		{
			zFPckugDMZy(list4[num4 - 1], list4[num4]);
		}
		double baseElevation = uNGotPhMUlYAGlWhsNpv_0.BaseElevation;
		list4[0].ElevationMm = 0.0;
		list4[0].SourceUniqueId = uNGotPhMUlYAGlWhsNpv_0.Run.UniqueId;
		for (int num5 = 0; num5 < list.Count; num5++)
		{
			list4[num5 + 1].ElevationMm = Cx7ckkvbCEA(list[num5].Elevation - baseElevation);
			list4[num5 + 1].SourceUniqueId = uNGotPhMUlYAGlWhsNpv_0.Run.UniqueId;
		}
		XYZ ML7h92dxVjn = kqMckaPrNqY(list4[0].Start, list4[0].End);
		int int_ = VnrckImKJwl(list);
		stairImportedPlan_0 = iRFckVbe2UR(document_0, document_1, object_1, object_2, element_0, ML7h92dxVjn, baseElevation, uNGotPhMUlYAGlWhsNpv_0.EndsWithRiser, Cx7ckkvbCEA(uNGotPhMUlYAGlWhsNpv_0.WidthInternal), int_);
		foreach (MNmc4YhMIPTekVJC8E1c item in list4)
		{
			stairImportedPlan_0.Divisions.Add(new StairPlanDivision
			{
				Start = Fcyck1XFB2t(item.Start, ML7h92dxVjn),
				End = Fcyck1XFB2t(item.End, ML7h92dxVjn),
				SourceUniqueId = item.SourceUniqueId,
				ElevationMm = item.ElevationMm
			});
		}
		double num6 = Ywick7wfHVH(list.Select((LahFa0hMP7oCSO2QSwo8 face) => face.Area));
		for (int num7 = 0; num7 < list.Count; num7++)
		{
			stairImportedPlan_0.IntervalPolygons.Add(new StairPlanPolygon
			{
				Points = list[num7].Polygon.Select((XYZ point) => Fcyck1XFB2t(point, ML7h92dxVjn)).ToList()
			});
			if (!(num6 <= 1E-07) && list[num7].Area > num6 * 1.8)
			{
				stairImportedPlan_0.LandingIntervalIndices.Add(num7);
			}
		}
		return true;
	}

	private static StairImportedPlan iRFckVbe2UR(Document document_0, Document document_1, object object_1, object object_2, Element element_0, XYZ xyz_0, double double_0, bool bool_0, double double_1, int int_0)
	{
		StairsRunType stairsRunType = CZXckn7jc1T(document_1, object_1);
		Level level = tBgckHVD3XJ(document_1, (Element)object_1);
		double num = ((level != null) ? iwWckFCaVcP(object_2, level.Elevation) : double_0);
		double num2 = iwWckFCaVcP(object_2, ((Stairs)object_1).BaseElevation);
		double num3 = iwWckFCaVcP(object_2, ((Stairs)object_1).TopElevation);
		StairImportedPlan stairImportedPlan = new StairImportedPlan
		{
			SourceKind = StairImportedPlanSource.RevitStair,
			SourceDocumentTitle = document_0.Title
		};
		object obj;
		if (element_0 == null)
		{
			obj = null;
		}
		else
		{
			obj = element_0.UniqueId;
			if (obj != null)
			{
				goto IL_005b;
			}
		}
		obj = string.Empty;
		goto IL_005b;
		IL_005b:
		stairImportedPlan.SourceLinkInstanceUniqueId = (string)obj;
		stairImportedPlan.SourceLinkDocumentTitle = ((element_0 == null) ? string.Empty : document_1.Title);
		stairImportedPlan.SourceStairUniqueId = ((Element)object_1).UniqueId;
		stairImportedPlan.SourceStairName = ((Element)object_1).Name ?? "Stair Revit";
		stairImportedPlan.SourceFloorToFloorMm = Cx7ckkvbCEA(num3 - num2);
		stairImportedPlan.SourceActualRiserMm = Cx7ckkvbCEA(((Stairs)object_1).ActualRiserHeight);
		stairImportedPlan.SourceActualTreadMm = Cx7ckkvbCEA(((Stairs)object_1).ActualTreadDepth);
		stairImportedPlan.SourceActualRiserCount = Math.Max(1, ((Stairs)object_1).ActualRisersNumber);
		stairImportedPlan.SourceEndsWithRiser = bool_0;
		stairImportedPlan.SourceStairWidthMm = double_1;
		stairImportedPlan.SourceFlightCount = Math.Max(1, int_0);
		stairImportedPlan.SourceOriginXInternal = xyz_0.X;
		stairImportedPlan.SourceOriginYInternal = xyz_0.Y;
		stairImportedPlan.SourceOriginZInternal = double_0;
		object obj2;
		if (element_0 == null)
		{
			if (level != null)
			{
				obj2 = level.UniqueId;
				if (obj2 != null)
				{
					goto IL_0132;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = string.Empty;
		}
		else
		{
			obj2 = string.Empty;
		}
		goto IL_0132;
		IL_0132:
		stairImportedPlan.SourceBaseLevelUniqueId = (string)obj2;
		stairImportedPlan.SourceBaseLevelElevationInternal = num;
		stairImportedPlan.SourceBaseOffsetInternal = double_0 - num;
		object obj3;
		if (stairsRunType != null)
		{
			obj3 = stairsRunType.Name;
			if (obj3 != null)
			{
				goto IL_015b;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = string.Empty;
		goto IL_015b;
		IL_015b:
		stairImportedPlan.SourceRunTypeName = (string)obj3;
		stairImportedPlan.SourceTreadFinishMm = ((stairsRunType != null && stairsRunType.HasTreads) ? Cx7ckkvbCEA(stairsRunType.TreadThickness) : 0.0);
		stairImportedPlan.SourceRiserFinishMm = ((stairsRunType != null && stairsRunType.HasRisers) ? Cx7ckkvbCEA(stairsRunType.RiserThickness) : 0.0);
		stairImportedPlan.SourceNosingLengthMm = ((stairsRunType != null && stairsRunType.HasTreads) ? Cx7ckkvbCEA(stairsRunType.NosingLength) : 0.0);
		stairImportedPlan.SourceStructuralDepthMm = ((stairsRunType == null) ? 0.0 : Cx7ckkvbCEA(stairsRunType.StructuralDepth));
		stairImportedPlan.SourceTreadMaterialName = HXbcksBrV6x(document_1, stairsRunType, BuiltInParameter.STAIRS_TRISERTYPE_TREAD_MATERIAL);
		stairImportedPlan.SourceRiserMaterialName = HXbcksBrV6x(document_1, stairsRunType, BuiltInParameter.STAIRS_TRISERTYPE_RISER_MATERIAL);
		return stairImportedPlan;
	}

	private static StairsRunType CZXckn7jc1T(Document document_0, object object_1)
	{
		foreach (ElementId stairsRun2 in ((Stairs)object_1).GetStairsRuns())
		{
			if (document_0.GetElement(stairsRun2) is StairsRun stairsRun && document_0.GetElement(stairsRun.GetTypeId()) is StairsRunType result)
			{
				return result;
			}
		}
		if (document_0.GetElement(((Element)object_1).GetTypeId()) is StairsType stairsType)
		{
			return document_0.GetElement(stairsType.RunType) as StairsRunType;
		}
		return null;
	}

	private static string HXbcksBrV6x(Document document_0, Element element_0, BuiltInParameter builtInParameter_0)
	{
		ElementId elementId = element_0?.get_Parameter(builtInParameter_0)?.AsElementId();
		if (elementId == null || elementId == ElementId.InvalidElementId)
		{
			return string.Empty;
		}
		Material obj = document_0.GetElement(elementId) as Material;
		object obj2;
		if (obj != null)
		{
			obj2 = obj.Name;
			if (obj2 != null)
			{
				goto IL_0059;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = string.Empty;
		goto IL_0059;
		IL_0059:
		return (string)obj2;
	}

	private static Level tBgckHVD3XJ(Document document_0, Element element_0)
	{
		object obj;
		object obj2;
		if (element_0 == null)
		{
			obj = null;
		}
		else
		{
			obj = element_0.get_Parameter(BuiltInParameter.STAIRS_BASE_LEVEL);
			if (obj != null)
			{
				obj2 = ((Parameter)obj).AsElementId();
				goto IL_0006;
			}
		}
		obj2 = null;
		goto IL_0006;
		IL_0006:
		ElementId elementId = (ElementId)obj2;
		if (elementId == null)
		{
			return null;
		}
		return document_0.GetElement(elementId) as Level;
	}

	private static rbTfuMhMXtbwldNNbQkc CEMckULX0OO(uNGotPhMUlYAGlWhsNpv uNGotPhMUlYAGlWhsNpv_0, uNGotPhMUlYAGlWhsNpv uNGotPhMUlYAGlWhsNpv_1, IEnumerable<rbTfuMhMXtbwldNNbQkc> ienumerable_0, ISet<string> iset_0)
	{
		XYZ Qrsh9u4wo6p = uNGotPhMUlYAGlWhsNpv_0.Path[uNGotPhMUlYAGlWhsNpv_0.Path.Count - 1];
		XYZ i9wh91hUPGw = uNGotPhMUlYAGlWhsNpv_1.Path[0];
		double vlih95v5DLG = (uNGotPhMUlYAGlWhsNpv_0.TopElevation + uNGotPhMUlYAGlWhsNpv_1.BaseElevation) / 2.0;
		return (from landing in ienumerable_0
			where !iset_0.Contains(landing.Landing.UniqueId)
			where Math.Abs(landing.BaseElevation - vlih95v5DLG) <= pMuckAfpQoe(50.0)
			orderby Math.Abs(landing.BaseElevation - vlih95v5DLG), fRbckOU3x0J(Qrsh9u4wo6p, landing.Polygon) + fRbckOU3x0J(i9wh91hUPGw, landing.Polygon)
			select landing).FirstOrDefault();
	}

	private static bool GfGckL38V13(Document document_0, Document document_1, object object_1, uNGotPhMUlYAGlWhsNpv uNGotPhMUlYAGlWhsNpv_0, object object_2, Element element_0, out StairImportedPlan stairImportedPlan_0)
	{
		stairImportedPlan_0 = null;
		int count = uNGotPhMUlYAGlWhsNpv_0.SketchRisers.Count;
		if (count < 2 || uNGotPhMUlYAGlWhsNpv_0.Path.Count < 2)
		{
			return false;
		}
		int num = count - 1;
		if (num == uNGotPhMUlYAGlWhsNpv_0.TreadCount || num == uNGotPhMUlYAGlWhsNpv_0.RiserCount)
		{
			List<MNmc4YhMIPTekVJC8E1c> list = dVQckZevqbD(uNGotPhMUlYAGlWhsNpv_0.SketchRisers, uNGotPhMUlYAGlWhsNpv_0.Path, uNGotPhMUlYAGlWhsNpv_0.TreadFaces);
			if (list.Count == count)
			{
				for (int i = 1; i < list.Count; i++)
				{
					zFPckugDMZy(list[i - 1], list[i]);
				}
				double baseElevation = uNGotPhMUlYAGlWhsNpv_0.BaseElevation;
				double num2 = (uNGotPhMUlYAGlWhsNpv_0.TopElevation - uNGotPhMUlYAGlWhsNpv_0.BaseElevation) / (double)Math.Max(1, uNGotPhMUlYAGlWhsNpv_0.RiserCount);
				for (int j = 0; j < list.Count; j++)
				{
					list[j].SourceUniqueId = uNGotPhMUlYAGlWhsNpv_0.Run.UniqueId;
					list[j].ElevationMm = Cx7ckkvbCEA(num2 * (double)j);
				}
				XYZ sokh9O52FsG = kqMckaPrNqY(list[0].Start, list[0].End);
				List<double> list2 = new List<double>();
				for (int k = 0; k < list.Count - 1; k++)
				{
					list2.Add(WlhckEUWCm8(kqMckaPrNqY(list[k].Start, list[k].End), kqMckaPrNqY(list[k + 1].Start, list[k + 1].End)));
				}
				double num3 = Ywick7wfHVH(list2.Where((double value) => value > pMuckAfpQoe(20.0)));
				List<bool> list3 = BXfckCCqLR2(list);
				List<bool> list4 = X3pckidgmtN(list);
				List<int> list5 = new List<int>();
				List<int> list6 = new List<int>();
				for (int num4 = 0; num4 < list2.Count; num4++)
				{
					if (!list4[num4])
					{
						if (list3[num4] || (num3 > 1E-07 && !(list2[num4] <= num3 * 1.8)))
						{
							list5.Add(num4);
						}
					}
					else
					{
						list6.Add(num4);
					}
				}
				stairImportedPlan_0 = iRFckVbe2UR(document_0, document_1, object_1, object_2, element_0, sokh9O52FsG, baseElevation, uNGotPhMUlYAGlWhsNpv_0.EndsWithRiser, Cx7ckkvbCEA(uNGotPhMUlYAGlWhsNpv_0.WidthInternal), Math.Max(1, list5.Count + 1));
				foreach (MNmc4YhMIPTekVJC8E1c item in list)
				{
					stairImportedPlan_0.Divisions.Add(new StairPlanDivision
					{
						Start = Fcyck1XFB2t(item.Start, sokh9O52FsG),
						End = Fcyck1XFB2t(item.End, sokh9O52FsG),
						SourceUniqueId = item.SourceUniqueId,
						ElevationMm = item.ElevationMm
					});
				}
				stairImportedPlan_0.LandingIntervalIndices.AddRange(list5);
				stairImportedPlan_0.WinderIntervalIndices.AddRange(list6);
				int num5 = 0;
				for (int num6 = 0; num6 < stairImportedPlan_0.IntervalCount; num6++)
				{
					StairPlanPolygon stairPlanPolygon = new StairPlanPolygon();
					if (list3[num6])
					{
						List<XYZ> list7 = xcGckMfGDDv(uNGotPhMUlYAGlWhsNpv_0.FootprintPolygon, list, num6);
						if (list7.Count >= 3)
						{
							stairPlanPolygon.Points = list7.Select((XYZ point) => Fcyck1XFB2t(point, sokh9O52FsG)).ToList();
							num5++;
						}
					}
					stairImportedPlan_0.IntervalPolygons.Add(stairPlanPolygon);
				}
				stairImportedPlan_0.SourceFlightCount = bjTcklZVs7U(list3);
				stairImportedPlan_0.FootprintLandingCount = num5;
				stairImportedPlan_0.TransitionIntervalCount = Enumerable.Count(list3, (bool value) => value);
				return true;
			}
			return false;
		}
		return false;
	}

	private static List<bool> BXfckCCqLR2(IList<MNmc4YhMIPTekVJC8E1c> ilist_0)
	{
		List<bool> list = new List<bool>();
		for (int i = 0; i < ilist_0.Count - 1; i++)
		{
			XYZ xYZ = LFkcke1y33O(ilist_0[i]);
			XYZ xYZ2 = LFkcke1y33O(ilist_0[i + 1]);
			XYZ xYZ3 = kqMckaPrNqY(ilist_0[i].Start, ilist_0[i].End);
			XYZ xYZ4 = kqMckaPrNqY(ilist_0[i + 1].Start, ilist_0[i + 1].End);
			if (xYZ == null || xYZ2 == null || !(WlhckEUWCm8(xYZ3, xYZ4) > 1E-07))
			{
				list.Add(item: false);
				continue;
			}
			bool flag = Math.Abs(ffTckK3I7TG(xYZ, xYZ2)) > 0.17;
			XYZ source = efPckgdeFQn(xYZ4 - xYZ3);
			double val = Math.Abs(xYZ.DotProduct(source));
			double val2 = Math.Abs(xYZ2.DotProduct(source));
			bool flag2 = Math.Max(val, val2) > 0.3;
			list.Add(flag | flag2);
		}
		return list;
	}

	private static List<bool> X3pckidgmtN(IList<MNmc4YhMIPTekVJC8E1c> ilist_0)
	{
		List<bool> list = new List<bool>();
		for (int i = 0; i < ilist_0.Count - 1; i++)
		{
			XYZ xYZ = LFkcke1y33O(ilist_0[i]);
			XYZ xYZ2 = LFkcke1y33O(ilist_0[i + 1]);
			if (xYZ != null && xYZ2 != null && Math.Abs(ffTckK3I7TG(xYZ, xYZ2)) > 0.17)
			{
				XYZ xYZ3 = ((i <= 0) ? null : LFkcke1y33O(ilist_0[i - 1]));
				XYZ xYZ4 = ((i + 2 >= ilist_0.Count) ? null : LFkcke1y33O(ilist_0[i + 2]));
				bool flag = xYZ3 != null && Math.Abs(ffTckK3I7TG(xYZ3, xYZ)) > 0.17;
				bool flag2 = xYZ4 != null && Math.Abs(ffTckK3I7TG(xYZ2, xYZ4)) > 0.17;
				list.Add(flag | flag2);
			}
			else
			{
				list.Add(item: false);
			}
		}
		return list;
	}

	private static XYZ LFkcke1y33O(MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_0)
	{
		XYZ xYZ = mnmc4YhMIPTekVJC8E1c_0.End - mnmc4YhMIPTekVJC8E1c_0.Start;
		double num = Math.Sqrt(xYZ.X * xYZ.X + xYZ.Y * xYZ.Y);
		if (!(num > 1E-07))
		{
			return null;
		}
		return new XYZ(xYZ.X / num, xYZ.Y / num, 0.0);
	}

	private static int bjTcklZVs7U(IList<bool> ilist_0)
	{
		int num = 0;
		bool flag = false;
		foreach (bool item in ilist_0)
		{
			if (!item)
			{
				if (!flag)
				{
					num++;
					flag = true;
				}
			}
			else
			{
				flag = false;
			}
		}
		return Math.Max(1, num);
	}

	private static List<XYZ> xcGckMfGDDv(IList<XYZ> ilist_0, IList<MNmc4YhMIPTekVJC8E1c> ilist_1, int int_0)
	{
		return VD2ck9clsOV(ilist_0, ilist_1[int_0].Start, ilist_1[int_0].End, ilist_1[int_0 + 1].Start, ilist_1[int_0 + 1].End, XuUckc9ddvP(ilist_1, int_0, -1), XuUckc9ddvP(ilist_1, int_0 + 1, 1));
	}

	public static List<XYZ> VD2ck9clsOV(IList<XYZ> ilist_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, XYZ xyz_4, XYZ xyz_5)
	{
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return new List<XYZ>();
		}
		if (xyz_0 == null || xyz_1 == null || xyz_2 == null || xyz_3 == null || xyz_4 == null || xyz_5 == null)
		{
			return new List<XYZ>();
		}
		try
		{
			XYZ xYZ = kqMckaPrNqY(xyz_0, xyz_1);
			XYZ xYZ2 = kqMckaPrNqY(xyz_2, xyz_3);
			XYZ xYZ3 = MenckjJeusu(xyz_0, xyz_1, new XYZ[3] { xyz_2, xyz_3, xYZ2 }, xyz_4);
			XYZ xYZ4 = MenckjJeusu(xyz_2, xyz_3, new XYZ[3] { xyz_0, xyz_1, xYZ }, new XYZ(0.0 - xyz_5.X, 0.0 - xyz_5.Y, 0.0));
			if (xYZ3 == null || xYZ4 == null)
			{
				return new List<XYZ>();
			}
			double val = WlhckEUWCm8(xyz_0, xyz_1);
			double val2 = WlhckEUWCm8(xyz_2, xyz_3);
			double num = WlhckEUWCm8(xYZ, xYZ2);
			double num2 = Math.Max(Math.Max(val, val2), pMuckAfpQoe(600.0));
			double double_ = Math.Max(num2 * 1.15, pMuckAfpQoe(400.0));
			double num3 = pMuckAfpQoe(0.5);
			List<XYZ> list = Q56ckma93fU(ilist_0, new XYZ[4] { xyz_0, xyz_1, xyz_2, xyz_3 }, double_, num3);
			if (list.Count >= 3)
			{
				list = XFnckTxnXMT(list, xYZ, xYZ3, num3);
				list = XFnckTxnXMT(list, xYZ2, xYZ4, num3);
				list = UJnckraSLvC(list);
				if (list.Count >= 3)
				{
					double num4 = Math.Abs(cUgckoGULoe(list));
					double num5 = num2 * (num2 + num) * 2.2;
					if (!(num4 > 1E-07) || !(num4 <= num5))
					{
						return new List<XYZ>();
					}
					return list.Select((XYZ point) => new XYZ(point.X, point.Y, 0.0)).ToList();
				}
				return new List<XYZ>();
			}
			return new List<XYZ>();
		}
		catch (InvalidOperationException)
		{
			return new List<XYZ>();
		}
	}

	public static List<XYZ> Foickx3pSVi(IList<XYZ> ilist_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, bool bool_0)
	{
		if (ilist_0 == null || ilist_0.Count < 3 || xyz_0 == null || xyz_1 == null || xyz_2 == null)
		{
			return new List<XYZ>();
		}
		try
		{
			XYZ xyz_3 = kqMckaPrNqY(xyz_0, xyz_1);
			XYZ xYZ = Ie0ckNrQcSF(xyz_0, xyz_1, xyz_2);
			if (!bool_0)
			{
				xYZ = new XYZ(0.0 - xYZ.X, 0.0 - xYZ.Y, 0.0);
			}
			double num = Math.Max(WlhckEUWCm8(xyz_0, xyz_1), pMuckAfpQoe(600.0));
			double double_ = Math.Max(num * 1.35, pMuckAfpQoe(500.0));
			double num2 = pMuckAfpQoe(0.5);
			List<XYZ> ilist_1 = Q56ckma93fU(ilist_0, new XYZ[2] { xyz_0, xyz_1 }, double_, num2);
			ilist_1 = XFnckTxnXMT(ilist_1, xyz_3, xYZ, num2);
			ilist_1 = UJnckraSLvC(ilist_1);
			if (ilist_1.Count >= 3)
			{
				double num3 = Math.Abs(cUgckoGULoe(ilist_1));
				if (!(num3 > 1E-07) || !(num3 <= num * num * 2.5))
				{
					return new List<XYZ>();
				}
				return ilist_1.Select((XYZ point) => new XYZ(point.X, point.Y, 0.0)).ToList();
			}
			return new List<XYZ>();
		}
		catch (InvalidOperationException)
		{
			return new List<XYZ>();
		}
	}

	private static List<XYZ> Q56ckma93fU(IList<XYZ> ilist_0, IEnumerable<XYZ> ienumerable_0, double double_0, double double_1)
	{
		object obj;
		if (ienumerable_0 != null)
		{
			obj = ienumerable_0.Where((XYZ point) => point != null).ToList();
			if (obj != null)
			{
				goto IL_0019;
			}
		}
		else
		{
			obj = null;
		}
		obj = new List<XYZ>();
		goto IL_0019;
		IL_0019:
		List<XYZ> list = (List<XYZ>)obj;
		if (ilist_0 == null || ilist_0.Count < 3 || list.Count == 0)
		{
			if (ilist_0 == null)
			{
				return new List<XYZ>();
			}
			return new List<XYZ>(ilist_0);
		}
		double x = list.Min((XYZ point) => point.X) - double_0;
		double x2 = list.Max((XYZ point) => point.X) + double_0;
		double y = list.Min((XYZ point) => point.Y) - double_0;
		double y2 = list.Max((XYZ point) => point.Y) + double_0;
		return XFnckTxnXMT(XFnckTxnXMT(XFnckTxnXMT(XFnckTxnXMT(ilist_0, new XYZ(x, 0.0, 0.0), new XYZ(1.0, 0.0, 0.0), double_1), new XYZ(x2, 0.0, 0.0), new XYZ(-1.0, 0.0, 0.0), double_1), new XYZ(0.0, y, 0.0), new XYZ(0.0, 1.0, 0.0), double_1), new XYZ(0.0, y2, 0.0), new XYZ(0.0, -1.0, 0.0), double_1);
	}

	private static XYZ MenckjJeusu(XYZ xyz_0, XYZ xyz_1, IEnumerable<XYZ> ienumerable_0, XYZ xyz_2)
	{
		XYZ xYZ = xyz_1 - xyz_0;
		double num = Math.Sqrt(xYZ.X * xYZ.X + xYZ.Y * xYZ.Y);
		if (num > 1E-07)
		{
			XYZ xYZ2 = new XYZ((0.0 - xYZ.Y) / num, xYZ.X / num, 0.0);
			XYZ xYZ3 = kqMckaPrNqY(xyz_0, xyz_1);
			double num2 = 0.0;
			foreach (XYZ item in ienumerable_0 ?? Enumerable.Empty<XYZ>())
			{
				if (item != null)
				{
					double num3 = (item.X - xYZ3.X) * xYZ2.X + (item.Y - xYZ3.Y) * xYZ2.Y;
					if (Math.Abs(num3) > Math.Abs(num2))
					{
						num2 = num3;
					}
				}
			}
			if (Math.Abs(num2) <= pMuckAfpQoe(1.0))
			{
				if (xyz_2 != null)
				{
					if (!(xYZ2.X * xyz_2.X + xYZ2.Y * xyz_2.Y < 0.0))
					{
						return xYZ2;
					}
					return new XYZ(0.0 - xYZ2.X, 0.0 - xYZ2.Y, 0.0);
				}
				return xYZ2;
			}
			if (!(num2 <= 0.0))
			{
				return xYZ2;
			}
			return new XYZ(0.0 - xYZ2.X, 0.0 - xYZ2.Y, 0.0);
		}
		return xyz_2;
	}

	private static XYZ Ie0ckNrQcSF(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		XYZ xYZ = xyz_1 - xyz_0;
		double num = Math.Sqrt(xYZ.X * xYZ.X + xYZ.Y * xYZ.Y);
		if (num > 1E-07)
		{
			XYZ xYZ2 = new XYZ((0.0 - xYZ.Y) / num, xYZ.X / num, 0.0);
			if (xyz_2 == null)
			{
				return xYZ2;
			}
			if (xYZ2.X * xyz_2.X + xYZ2.Y * xyz_2.Y < 0.0)
			{
				return new XYZ(0.0 - xYZ2.X, 0.0 - xYZ2.Y, 0.0);
			}
			return xYZ2;
		}
		return xyz_2;
	}

	private static XYZ XuUckc9ddvP(IList<MNmc4YhMIPTekVJC8E1c> ilist_0, int int_0, int int_1)
	{
		int num = int_0 + int_1;
		bool flag = false;
		if (num < 0 || num >= ilist_0.Count)
		{
			num = int_0 - int_1;
			flag = true;
		}
		if (num < 0 || num >= ilist_0.Count)
		{
			return null;
		}
		XYZ xYZ = kqMckaPrNqY(ilist_0[int_0].Start, ilist_0[int_0].End);
		XYZ xYZ2 = kqMckaPrNqY(ilist_0[num].Start, ilist_0[num].End);
		XYZ xYZ3 = ((int_1 >= 0) ? (xYZ2 - xYZ) : (xYZ - xYZ2));
		if (flag)
		{
			xYZ3 = new XYZ(0.0 - xYZ3.X, 0.0 - xYZ3.Y, 0.0);
		}
		double num2 = Math.Sqrt(xYZ3.X * xYZ3.X + xYZ3.Y * xYZ3.Y);
		if (num2 > 1E-07)
		{
			return new XYZ(xYZ3.X / num2, xYZ3.Y / num2, 0.0);
		}
		return null;
	}

	private static List<XYZ> XFnckTxnXMT(IList<XYZ> ilist_0, XYZ xyz_0, XYZ xyz_1, double double_0)
	{
		List<XYZ> list = new List<XYZ>();
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return list;
		}
		Func<XYZ, double> func = (XYZ point) => (point.X - xyz_0.X) * xyz_1.X + (point.Y - xyz_0.Y) * xyz_1.Y;
		for (int num = 0; num < ilist_0.Count; num++)
		{
			XYZ xYZ = ilist_0[num];
			XYZ xYZ2 = ilist_0[(num + 1) % ilist_0.Count];
			double num2 = func(xYZ);
			double num3 = func(xYZ2);
			bool flag = num2 >= 0.0 - double_0;
			bool flag2 = num3 >= 0.0 - double_0;
			if (flag)
			{
				list.Add(xYZ);
			}
			if (flag != flag2)
			{
				double num4 = num2 - num3;
				if (!(Math.Abs(num4) <= 1E-07))
				{
					double num5 = num2 / num4;
					list.Add(new XYZ(xYZ.X + (xYZ2.X - xYZ.X) * num5, xYZ.Y + (xYZ2.Y - xYZ.Y) * num5, 0.0));
				}
			}
		}
		return list;
	}

	private static List<MNmc4YhMIPTekVJC8E1c> x0vck30C8As(Document document_0, object object_1, Transform transform_0, IList<lX2rTkhMQPQtel7edK4T> ilist_0, double double_0)
	{
		List<CurveElement> list = new List<CurveElement>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		foreach (ElementId dependentElement in ((Element)object_1).GetDependentElements((ElementFilter)null))
		{
			CurveElement curveElement = document_0.GetElement(dependentElement) as CurveElement;
			if (qKXckvoynew(curveElement) && hashSet.Add(curveElement.UniqueId))
			{
				list.Add(curveElement);
			}
		}
		if (list.Count == 0)
		{
			foreach (CurveElement item in new FilteredElementCollector(document_0).OfClass(typeof(CurveElement)).OfCategory(BuiltInCategory.OST_StairsSketchRiserLines).Cast<CurveElement>())
			{
				if (hashSet.Add(item.UniqueId))
				{
					list.Add(item);
				}
			}
		}
		SYlckGA5mMw(ilist_0, out var double_1, out var double_2, out var double_3, out var double_4);
		double num = Math.Max(double_0 * 0.15, pMuckAfpQoe(100.0));
		double num2 = iwWckFCaVcP(transform_0, ((StairsRun)object_1).BaseElevation);
		List<MNmc4YhMIPTekVJC8E1c> list2 = new List<MNmc4YhMIPTekVJC8E1c>();
		foreach (CurveElement item2 in list)
		{
			Curve geometryCurve = item2.GeometryCurve;
			if (geometryCurve == null)
			{
				continue;
			}
			List<XYZ> list3 = geometryCurve.Tessellate().Select(transform_0.OfPoint).ToList();
			if (list3.Count >= 2)
			{
				XYZ xYZ = list3[0];
				XYZ xYZ2 = list3[list3.Count - 1];
				XYZ xYZ3 = kqMckaPrNqY(xYZ, xYZ2);
				if (!(xYZ3.X < double_1 - num) && !(xYZ3.X > double_3 + num) && !(xYZ3.Y < double_2 - num) && !(xYZ3.Y > double_4 + num) && !(Math.Abs(xYZ3.Z - num2) > pMuckAfpQoe(50.0)) && !(WlhckEUWCm8(xYZ, xYZ2) < double_0 * 0.25))
				{
					list2.Add(new MNmc4YhMIPTekVJC8E1c(new XYZ(xYZ.X, xYZ.Y, 0.0), new XYZ(xYZ2.X, xYZ2.Y, 0.0)));
				}
			}
		}
		List<XYZ> ilist_1 = Dr9cokLVmCb(((StairsRun)object_1).GetStairsPath(), transform_0);
		List<MNmc4YhMIPTekVJC8E1c> list4 = new List<MNmc4YhMIPTekVJC8E1c>();
		double Rwqh9d7Kit4 = pMuckAfpQoe(2.0);
		foreach (MNmc4YhMIPTekVJC8E1c w8Ih9tvds2L in list2)
		{
			if (!list4.Any((MNmc4YhMIPTekVJC8E1c existing) => (!(WlhckEUWCm8(existing.Start, w8Ih9tvds2L.Start) > Rwqh9d7Kit4) && !(WlhckEUWCm8(existing.End, w8Ih9tvds2L.End) > Rwqh9d7Kit4)) || (!(WlhckEUWCm8(existing.Start, w8Ih9tvds2L.End) > Rwqh9d7Kit4) && WlhckEUWCm8(existing.End, w8Ih9tvds2L.Start) <= Rwqh9d7Kit4)))
			{
				list4.Add(w8Ih9tvds2L);
			}
		}
		return UbjckPFJafC(list4, ilist_1);
	}

	private static List<MNmc4YhMIPTekVJC8E1c> dVQckZevqbD(IList<MNmc4YhMIPTekVJC8E1c> ilist_0, IList<XYZ> ilist_1, IList<LahFa0hMP7oCSO2QSwo8> ilist_2)
	{
		if (ilist_0 == null || ilist_0.Count <= 1)
		{
			if (ilist_0 == null)
			{
				return new List<MNmc4YhMIPTekVJC8E1c>();
			}
			return new List<MNmc4YhMIPTekVJC8E1c>(ilist_0);
		}
		List<XYZ> list = ((ilist_1 == null) ? new List<XYZ>() : new List<XYZ>(ilist_1));
		if (ilist_2 != null && ilist_2.Count >= 2)
		{
			List<XYZ> list2 = (from face in ilist_2
				orderby face.Elevation
				select face.Centroid into point
				where point != null
				select point).ToList();
			if (list2.Count >= 2)
			{
				if (list.Count >= 2)
				{
					double num = WlhckEUWCm8(list[0], list2[0]) + WlhckEUWCm8(list[list.Count - 1], list2[list2.Count - 1]);
					if (WlhckEUWCm8(list[list.Count - 1], list2[0]) + WlhckEUWCm8(list[0], list2[list2.Count - 1]) + pMuckAfpQoe(50.0) < num)
					{
						list.Reverse();
					}
				}
				if (list2.Count >= ilist_0.Count - 2)
				{
					list = list2;
				}
			}
		}
		return UbjckPFJafC(ilist_0, list);
	}

	private static List<MNmc4YhMIPTekVJC8E1c> UbjckPFJafC(IList<MNmc4YhMIPTekVJC8E1c> ilist_0, IList<XYZ> ilist_1)
	{
		if (ilist_0 == null || ilist_0.Count <= 1 || ilist_1 == null || ilist_1.Count < 2)
		{
			if (ilist_0 == null)
			{
				return new List<MNmc4YhMIPTekVJC8E1c>();
			}
			return new List<MNmc4YhMIPTekVJC8E1c>(ilist_0);
		}
		return f7jckRoRkGX((from riser in ilist_0
			select new
			{
				Riser = riser,
				Station = Ecvckhgc7NO(kqMckaPrNqY(riser.Start, riser.End), ilist_1)
			} into value
			orderby value.Station
			select value.Riser).ToList(), ilist_1);
	}

	private static List<MNmc4YhMIPTekVJC8E1c> f7jckRoRkGX(List<MNmc4YhMIPTekVJC8E1c> list_0, IList<XYZ> ilist_0)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return list_0;
		}
		double double_ = pMuckAfpQoe(35.0);
		int num = 0;
		while (num < list_0.Count - 1)
		{
			if (IUrckJxhoLj(list_0[num], list_0[num + 1], double_, out var QlqhxHanjJt))
			{
				int i;
				for (i = num + 1; i + 1 < list_0.Count && UcxckD0uHv8(list_0[i + 1], QlqhxHanjJt, double_); i++)
				{
				}
				XYZ xyz_ = ((num <= 0) ? (ilist_0[1] - ilist_0[0]) : (kqMckaPrNqY(list_0[num].Start, list_0[num].End) - kqMckaPrNqY(list_0[num - 1].Start, list_0[num - 1].End)));
				XYZ xYZ = ((i + 1 >= list_0.Count) ? (ilist_0[ilist_0.Count - 1] - ilist_0[ilist_0.Count - 2]) : (kqMckaPrNqY(list_0[i + 1].Start, list_0[i + 1].End) - kqMckaPrNqY(list_0[i].Start, list_0[i].End)));
				XYZ xYZ2 = bkDckbUwY40(list_0[num], QlqhxHanjJt);
				XYZ xYZ3 = bkDckbUwY40(list_0[i], QlqhxHanjJt);
				XYZ xYZ4 = xYZ2 - QlqhxHanjJt;
				XYZ xyz_2 = xYZ3 - QlqhxHanjJt;
				if (!(WlhckEUWCm8(xYZ4, XYZ.Zero) <= 1E-07) && WlhckEUWCm8(xyz_2, XYZ.Zero) > 1E-07 && WlhckEUWCm8(xyz_, XYZ.Zero) > 1E-07 && WlhckEUWCm8(xYZ, XYZ.Zero) > 1E-07)
				{
					double num2 = ffTckK3I7TG(xyz_, xYZ);
					double C12hxU0EbH1 = Math.Atan2(xYZ4.Y, xYZ4.X);
					double Q4thxLqWLmF = ((num2 < 0.0) ? (-1.0) : 1.0);
					List<MNmc4YhMIPTekVJC8E1c> list = list_0.GetRange(num, i - num + 1).OrderBy((MNmc4YhMIPTekVJC8E1c div) =>
					{
						XYZ xYZ5 = bkDckbUwY40(div, QlqhxHanjJt) - QlqhxHanjJt;
						double num4;
						for (num4 = (Math.Atan2(xYZ5.Y, xYZ5.X) - C12hxU0EbH1) * Q4thxLqWLmF; num4 < -0.0001; num4 += Math.PI * 2.0)
						{
						}
						while (num4 >= 6.2830853071795865)
						{
							num4 -= Math.PI * 2.0;
						}
						return num4;
					}).ToList();
					for (int num3 = 0; num3 < list.Count; num3++)
					{
						list_0[num + num3] = list[num3];
					}
				}
				num = i + 1;
			}
			else
			{
				num++;
			}
		}
		return list_0;
	}

	private static bool IUrckJxhoLj(MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_0, MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_1, double double_0, out XYZ xyz_0)
	{
		xyz_0 = null;
		XYZ[] array = new XYZ[2] { mnmc4YhMIPTekVJC8E1c_0.Start, mnmc4YhMIPTekVJC8E1c_0.End };
		foreach (XYZ xyz_1 in array)
		{
			XYZ[] array2 = new XYZ[2] { mnmc4YhMIPTekVJC8E1c_1.Start, mnmc4YhMIPTekVJC8E1c_1.End };
			foreach (XYZ xyz_2 in array2)
			{
				if (!(WlhckEUWCm8(xyz_1, xyz_2) > double_0))
				{
					xyz_0 = kqMckaPrNqY(xyz_1, xyz_2);
					return true;
				}
			}
		}
		return false;
	}

	private static bool UcxckD0uHv8(MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_0, XYZ xyz_0, double double_0)
	{
		if (!(WlhckEUWCm8(mnmc4YhMIPTekVJC8E1c_0.Start, xyz_0) > double_0))
		{
			return true;
		}
		return WlhckEUWCm8(mnmc4YhMIPTekVJC8E1c_0.End, xyz_0) <= double_0;
	}

	private static XYZ bkDckbUwY40(MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_0, XYZ xyz_0)
	{
		if (!(WlhckEUWCm8(mnmc4YhMIPTekVJC8E1c_0.Start, xyz_0) < WlhckEUWCm8(mnmc4YhMIPTekVJC8E1c_0.End, xyz_0)))
		{
			return mnmc4YhMIPTekVJC8E1c_0.Start;
		}
		return mnmc4YhMIPTekVJC8E1c_0.End;
	}

	private static bool qKXckvoynew(Element element_0)
	{
		if (element_0?.Category != null)
		{
			return element_0.Category.Id.Value == -2000068L;
		}
		return false;
	}

	private static void SYlckGA5mMw(IEnumerable<lX2rTkhMQPQtel7edK4T> ienumerable_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		List<XYZ> list = ienumerable_0.SelectMany((lX2rTkhMQPQtel7edK4T segment) => new XYZ[2] { segment.Start, segment.End }).ToList();
		if (list.Count != 0)
		{
			double_0 = list.Min((XYZ point) => point.X);
			double_1 = list.Min((XYZ point) => point.Y);
			double_2 = list.Max((XYZ point) => point.X);
			double_3 = list.Max((XYZ point) => point.Y);
		}
		else
		{
			double num = 0.0;
			double_3 = 0.0;
			double num2 = num;
			num = 0.0;
			double_2 = num2;
			double num3 = num;
			num = 0.0;
			double_1 = num3;
			double_0 = num;
		}
	}

	private static double Ecvckhgc7NO(XYZ xyz_0, IList<XYZ> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count < 2)
		{
			return 0.0;
		}
		double num = double.MaxValue;
		double result = 0.0;
		double num2 = 0.0;
		for (int i = 0; i < ilist_0.Count - 1; i++)
		{
			XYZ xYZ = ilist_0[i];
			XYZ xYZ2 = ilist_0[i + 1] - xYZ;
			double num3 = xYZ2.X * xYZ2.X + xYZ2.Y * xYZ2.Y;
			double num4 = Math.Sqrt(num3);
			if (!(num4 > 1E-07))
			{
				continue;
			}
			double num5 = ((xyz_0.X - xYZ.X) * xYZ2.X + (xyz_0.Y - xYZ.Y) * xYZ2.Y) / num3;
			double num6 = Math.Max(0.0, Math.Min(1.0, num5));
			XYZ xyz_1 = xYZ + xYZ2 * num6;
			double num7 = WlhckEUWCm8(xyz_0, xyz_1);
			if (!(num7 >= num))
			{
				num = num7;
				double num8 = num6;
				if (i != 0 || !(num5 < 0.0))
				{
					if (i == ilist_0.Count - 2 && num5 > 1.0)
					{
						num8 = num5;
					}
				}
				else
				{
					num8 = num5;
				}
				result = num2 + num4 * num8;
			}
			num2 += num4;
		}
		return result;
	}

	private static List<LahFa0hMP7oCSO2QSwo8> X8tckwKZj9o(Element element_0, Transform transform_0)
	{
		List<LahFa0hMP7oCSO2QSwo8> list = new List<LahFa0hMP7oCSO2QSwo8>();
		Options options = new Options
		{
			DetailLevel = ViewDetailLevel.Fine,
			IncludeNonVisibleObjects = false,
			ComputeReferences = false
		};
		GeometryElement geometryElement = element_0.get_Geometry(options);
		if (!(geometryElement == null))
		{
			iOackQ4l1IT(geometryElement, transform_0 ?? Transform.Identity, list);
			double CiXhxCMstT8 = pMuckAfpQoe(0.5);
			double num = pMuckAfpQoe(2.0);
			List<LahFa0hMP7oCSO2QSwo8> list2 = (from face in list
				where face.Polygon.Count >= 3 && face.Area > 1E-07
				orderby face.Elevation, face.Area descending
				select face).ToList();
			List<LahFa0hMP7oCSO2QSwo8> list3 = new List<LahFa0hMP7oCSO2QSwo8>();
			{
				foreach (LahFa0hMP7oCSO2QSwo8 L0nhxeYxnq9 in list2)
				{
					LahFa0hMP7oCSO2QSwo8 lahFa0hMP7oCSO2QSwo = list3.LastOrDefault((LahFa0hMP7oCSO2QSwo8 existing) => Math.Abs(existing.Elevation - L0nhxeYxnq9.Elevation) <= CiXhxCMstT8);
					if (lahFa0hMP7oCSO2QSwo != null)
					{
						if (!(L0nhxeYxnq9.Area <= lahFa0hMP7oCSO2QSwo.Area) && !(WlhckEUWCm8(lahFa0hMP7oCSO2QSwo.Centroid, L0nhxeYxnq9.Centroid) <= num))
						{
							list3[list3.IndexOf(lahFa0hMP7oCSO2QSwo)] = L0nhxeYxnq9;
						}
					}
					else
					{
						list3.Add(L0nhxeYxnq9);
					}
				}
				return list3;
			}
		}
		return list;
	}

	private static void iOackQ4l1IT(GeometryElement geometryElement_0, Transform transform_0, ICollection<LahFa0hMP7oCSO2QSwo8> icollection_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			GeometryInstance geometryInstance = item as GeometryInstance;
			if (!(geometryInstance != null))
			{
				Solid solid = item as Solid;
				if (solid == null || solid.Volume <= 1E-07)
				{
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					PlanarFace planarFace = face as PlanarFace;
					if (planarFace == null || transform_0.OfVector(planarFace.FaceNormal).Normalize().Z < 0.98)
					{
						continue;
					}
					List<XYZ> ienumerable_ = bBdck60Lyy4(planarFace, transform_0);
					ienumerable_ = UJnckraSLvC(ienumerable_);
					double num = Math.Abs(cUgckoGULoe(ienumerable_));
					if (ienumerable_.Count >= 3 && !(num <= 1E-07))
					{
						double elevation = ienumerable_.Average((XYZ point) => point.Z);
						XYZ centroid = new XYZ(ienumerable_.Average((XYZ point) => point.X), ienumerable_.Average((XYZ point) => point.Y), 0.0);
						icollection_0.Add(new LahFa0hMP7oCSO2QSwo8
						{
							Polygon = ienumerable_.Select((XYZ point) => new XYZ(point.X, point.Y, 0.0)).ToList(),
							Elevation = elevation,
							Area = num,
							Centroid = centroid
						});
					}
				}
			}
			else
			{
				GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
				if (symbolGeometry != null)
				{
					iOackQ4l1IT(symbolGeometry, transform_0.Multiply(geometryInstance.Transform), icollection_0);
				}
			}
		}
	}

	private static List<XYZ> bBdck60Lyy4(Face face_0, object object_1)
	{
		List<List<XYZ>> list = new List<List<XYZ>>();
		foreach (EdgeArray edgeLoop in face_0.EdgeLoops)
		{
			List<XYZ> list2 = new List<XYZ>();
			foreach (Edge item in edgeLoop)
			{
				List<XYZ> list3 = item.Tessellate().Select(((Transform)object_1).OfPoint).ToList();
				if (list3.Count >= 2)
				{
					if (list2.Count > 0 && WlhckEUWCm8(list2[list2.Count - 1], list3[list3.Count - 1]) < WlhckEUWCm8(list2[list2.Count - 1], list3[0]))
					{
						list3.Reverse();
					}
					if (list2.Count > 0 && WlhckEUWCm8(list2[list2.Count - 1], list3[0]) <= pMuckAfpQoe(0.5))
					{
						list3.RemoveAt(0);
					}
					list2.AddRange(list3);
				}
			}
			if (list2.Count >= 3)
			{
				list.Add(list2);
			}
		}
		return list.OrderByDescending((List<XYZ> points) => Math.Abs(cUgckoGULoe(points))).FirstOrDefault() ?? new List<XYZ>();
	}

	private static List<XYZ> UJnckraSLvC(IEnumerable<XYZ> ienumerable_0)
	{
		List<XYZ> list = new List<XYZ>();
		foreach (XYZ item in ienumerable_0)
		{
			if (list.Count == 0 || WlhckEUWCm8(list[list.Count - 1], item) > 1E-07)
			{
				list.Add(item);
			}
		}
		if (list.Count > 2 && WlhckEUWCm8(list[0], list[list.Count - 1]) <= pMuckAfpQoe(0.5))
		{
			list.RemoveAt(list.Count - 1);
		}
		bool flag;
		do
		{
			flag = false;
			for (int i = 0; i < list.Count; i++)
			{
				if (list.Count <= 3)
				{
					break;
				}
				XYZ xYZ = list[(i + list.Count - 1) % list.Count];
				XYZ xYZ2 = list[i];
				XYZ xYZ3 = list[(i + 1) % list.Count];
				XYZ xyz_ = efPckgdeFQn(xYZ2 - xYZ);
				XYZ xyz_2 = efPckgdeFQn(xYZ3 - xYZ2);
				if (Math.Abs(ffTckK3I7TG(xyz_, xyz_2)) <= 1E-05)
				{
					list.RemoveAt(i);
					flag = true;
					break;
				}
			}
		}
		while (flag);
		return list;
	}

	private static bool U3jckXlOZhe(IList<LahFa0hMP7oCSO2QSwo8> ilist_0)
	{
		if (ilist_0.Count >= 3)
		{
			XYZ xYZ = efPckgdeFQn(ilist_0[1].Centroid - ilist_0[0].Centroid);
			for (int i = 1; i < ilist_0.Count - 1; i++)
			{
				XYZ xYZ2 = efPckgdeFQn(ilist_0[i + 1].Centroid - ilist_0[i].Centroid);
				if (Math.Acos(Math.Max(-1.0, Math.Min(1.0, xYZ.DotProduct(xYZ2)))) <= Math.PI / 4.0)
				{
					xYZ = xYZ2;
					continue;
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private static XYZ VLUck06WhOd(IList<LahFa0hMP7oCSO2QSwo8> ilist_0, int int_0)
	{
		if (int_0 >= ilist_0.Count - 1)
		{
			return efPckgdeFQn(ilist_0[int_0].Centroid - ilist_0[int_0 - 1].Centroid);
		}
		return efPckgdeFQn(ilist_0[int_0 + 1].Centroid - ilist_0[int_0].Centroid);
	}

	private static bool JXKck23OhUH(IList<XYZ> ilist_0, XYZ xyz_0, out MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_0, out MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_1)
	{
		mnmc4YhMIPTekVJC8E1c_0 = null;
		mnmc4YhMIPTekVJC8E1c_1 = null;
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return false;
		}
		XYZ source = new XYZ(0.0 - xyz_0.Y, xyz_0.X, 0.0);
		List<sOkmxehMvIiDRCBvElMt> list = new List<sOkmxehMvIiDRCBvElMt>();
		for (int i = 0; i < ilist_0.Count; i++)
		{
			XYZ xYZ = ilist_0[i];
			XYZ xYZ2 = ilist_0[(i + 1) % ilist_0.Count];
			XYZ xYZ3 = xYZ2 - xYZ;
			if (WlhckEUWCm8(xYZ, xYZ2) > 1E-07 && !(Math.Abs(efPckgdeFQn(xYZ3).DotProduct(xyz_0)) > 0.35))
			{
				XYZ xYZ4 = kqMckaPrNqY(xYZ, xYZ2);
				list.Add(new sOkmxehMvIiDRCBvElMt
				{
					Start = xYZ,
					End = xYZ2,
					Along = xYZ4.DotProduct(xyz_0),
					Width = Math.Abs(xYZ3.DotProduct(source))
				});
			}
		}
		if (list.Count >= 2)
		{
			sOkmxehMvIiDRCBvElMt sOkmxehMvIiDRCBvElMt2 = (from edge in list
				orderby edge.Along, edge.Width descending
				select edge).First();
			sOkmxehMvIiDRCBvElMt sOkmxehMvIiDRCBvElMt3 = (from edge in list
				orderby edge.Along descending, edge.Width descending
				select edge).First();
			if (sOkmxehMvIiDRCBvElMt2 != sOkmxehMvIiDRCBvElMt3)
			{
				mnmc4YhMIPTekVJC8E1c_0 = new MNmc4YhMIPTekVJC8E1c(sOkmxehMvIiDRCBvElMt2.Start, sOkmxehMvIiDRCBvElMt2.End);
				mnmc4YhMIPTekVJC8E1c_1 = new MNmc4YhMIPTekVJC8E1c(sOkmxehMvIiDRCBvElMt3.Start, sOkmxehMvIiDRCBvElMt3.End);
				zFPckugDMZy(mnmc4YhMIPTekVJC8E1c_0, mnmc4YhMIPTekVJC8E1c_1);
				return true;
			}
			return false;
		}
		return false;
	}

	private static MNmc4YhMIPTekVJC8E1c v1XckfaGYJC(MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_0, MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_1)
	{
		return new MNmc4YhMIPTekVJC8E1c((mnmc4YhMIPTekVJC8E1c_0.Start + mnmc4YhMIPTekVJC8E1c_1.Start) / 2.0, (mnmc4YhMIPTekVJC8E1c_0.End + mnmc4YhMIPTekVJC8E1c_1.End) / 2.0);
	}

	private static int VnrckImKJwl(IList<LahFa0hMP7oCSO2QSwo8> ilist_0)
	{
		if (ilist_0.Count >= 3)
		{
			int num = 1;
			XYZ xYZ = efPckgdeFQn(ilist_0[1].Centroid - ilist_0[0].Centroid);
			for (int i = 1; i < ilist_0.Count - 1; i++)
			{
				XYZ xYZ2 = efPckgdeFQn(ilist_0[i + 1].Centroid - ilist_0[i].Centroid);
				if (!(Math.Acos(Math.Max(-1.0, Math.Min(1.0, xYZ.DotProduct(xYZ2)))) <= Math.PI / 4.0))
				{
					num++;
				}
				xYZ = xYZ2;
			}
			return Math.Max(1, num);
		}
		return 1;
	}

	private static Fv3DxVhM5jincRv25WvW ONYckyBWRq5(IList<XYZ> ilist_0, double double_0)
	{
		double_0 = Math.Max(0.0, Math.Min(1.0, double_0));
		List<double> list = new List<double>();
		double num = 0.0;
		for (int i = 0; i < ilist_0.Count - 1; i++)
		{
			double num2 = WlhckEUWCm8(ilist_0[i], ilist_0[i + 1]);
			list.Add(num2);
			num += num2;
		}
		if (num > 1E-07)
		{
			double num3 = num * double_0;
			double num4 = 0.0;
			for (int j = 0; j < list.Count; j++)
			{
				double num5 = list[j];
				if (j == list.Count - 1 || !(num3 > num4 + num5))
				{
					double num6 = ((num5 > 1E-07) ? ((num3 - num4) / num5) : 0.0);
					XYZ xyz_ = efPckgdeFQn(ilist_0[j + 1] - ilist_0[j]);
					return new Fv3DxVhM5jincRv25WvW(ilist_0[j] + (ilist_0[j + 1] - ilist_0[j]) * num6, xyz_);
				}
				num4 += num5;
			}
			return new Fv3DxVhM5jincRv25WvW(ilist_0[ilist_0.Count - 1], efPckgdeFQn(ilist_0[ilist_0.Count - 1] - ilist_0[ilist_0.Count - 2]));
		}
		throw new InvalidOperationException("Duong dan Run co chieu dai bang 0.");
	}

	private static MNmc4YhMIPTekVJC8E1c HVDckSr74k2(XYZ xyz_0, XYZ xyz_1, IList<lX2rTkhMQPQtel7edK4T> ilist_0, double double_0)
	{
		XYZ xYZ = new XYZ(0.0 - xyz_1.Y, xyz_1.X, 0.0);
		if (!MZhck8dHoxD(xyz_0, xYZ, ilist_0, out var double_1, out var double_2) || !(double_2 - double_1 >= double_0 * 0.25))
		{
			double_1 = (0.0 - double_0) / 2.0;
			double_2 = double_0 / 2.0;
		}
		double num = double_0 * 0.75;
		double_1 = Math.Max(double_1, 0.0 - num);
		double_2 = Math.Min(double_2, num);
		return new MNmc4YhMIPTekVJC8E1c(xyz_0 + xYZ * double_1, xyz_0 + xYZ * double_2);
	}

	private static double rYpckWsmrxk(IList<XYZ> ilist_0, IList<lX2rTkhMQPQtel7edK4T> ilist_1)
	{
		List<double> list = new List<double>();
		double[] array = new double[3] { 0.2, 0.5, 0.8 };
		foreach (double double_ in array)
		{
			Fv3DxVhM5jincRv25WvW fv3DxVhM5jincRv25WvW = ONYckyBWRq5(ilist_0, double_);
			XYZ xyz_ = new XYZ(0.0 - fv3DxVhM5jincRv25WvW.Tangent.Y, fv3DxVhM5jincRv25WvW.Tangent.X, 0.0);
			if (MZhck8dHoxD(fv3DxVhM5jincRv25WvW.Point, xyz_, ilist_1, out var double_2, out var double_3) && double_3 - double_2 > 1E-07)
			{
				list.Add(double_3 - double_2);
			}
		}
		if (list.Count == 0)
		{
			return 0.0;
		}
		return list.OrderBy((double value) => value).ElementAt(list.Count / 2);
	}

	private static bool MZhck8dHoxD(XYZ xyz_0, XYZ xyz_1, IEnumerable<lX2rTkhMQPQtel7edK4T> ienumerable_0, out double double_0, out double double_1)
	{
		List<double> list = new List<double>();
		foreach (lX2rTkhMQPQtel7edK4T item in ienumerable_0)
		{
			if (qrwck5vrx9u(xyz_0, xyz_1, item.Start, item.End, out var double_2))
			{
				list.Add(double_2);
			}
		}
		List<double> list2 = list.Where((double value) => value < -1E-07).ToList();
		List<double> list3 = list.Where((double value) => value > 1E-07).ToList();
		double_0 = ((list2.Count != 0) ? list2.Max() : 0.0);
		double_1 = ((list3.Count != 0) ? list3.Min() : 0.0);
		if (list2.Count <= 0)
		{
			return false;
		}
		return list3.Count > 0;
	}

	private static bool qrwck5vrx9u(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, out double double_0)
	{
		XYZ xyz_4 = xyz_3 - xyz_2;
		double num = ffTckK3I7TG(xyz_1, xyz_4);
		if (Math.Abs(num) > 1E-07)
		{
			XYZ xyz_5 = xyz_2 - xyz_0;
			double_0 = ffTckK3I7TG(xyz_5, xyz_4) / num;
			double num2 = ffTckK3I7TG(xyz_5, xyz_1) / num;
			if (num2 < -1E-07)
			{
				return false;
			}
			return num2 <= 1.0000001;
		}
		double_0 = 0.0;
		return false;
	}

	private static void zFPckugDMZy(MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_0, MNmc4YhMIPTekVJC8E1c mnmc4YhMIPTekVJC8E1c_1)
	{
		if (mnmc4YhMIPTekVJC8E1c_0 != null)
		{
			double num = WlhckEUWCm8(mnmc4YhMIPTekVJC8E1c_0.Start, mnmc4YhMIPTekVJC8E1c_1.Start) + WlhckEUWCm8(mnmc4YhMIPTekVJC8E1c_0.End, mnmc4YhMIPTekVJC8E1c_1.End);
			if (WlhckEUWCm8(mnmc4YhMIPTekVJC8E1c_0.Start, mnmc4YhMIPTekVJC8E1c_1.End) + WlhckEUWCm8(mnmc4YhMIPTekVJC8E1c_0.End, mnmc4YhMIPTekVJC8E1c_1.Start) < num)
			{
				XYZ start = mnmc4YhMIPTekVJC8E1c_1.Start;
				mnmc4YhMIPTekVJC8E1c_1.Start = mnmc4YhMIPTekVJC8E1c_1.End;
				mnmc4YhMIPTekVJC8E1c_1.End = start;
			}
		}
	}

	private static StairPlanPoint Fcyck1XFB2t(XYZ xyz_0, XYZ xyz_1)
	{
		return new StairPlanPoint(Cx7ckkvbCEA(xyz_0.X - xyz_1.X), Cx7ckkvbCEA(xyz_0.Y - xyz_1.Y));
	}

	private static double Ywick7wfHVH(IEnumerable<double> ienumerable_0)
	{
		List<double> list = (from value in ienumerable_0
			where value > 0.0
			orderby value
			select value).ToList();
		if (list.Count == 0)
		{
			return 1200.0;
		}
		return list[list.Count / 2];
	}

	private static double fRbckOU3x0J(XYZ xyz_0, IList<XYZ> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return double.MaxValue;
		}
		return ilist_0.Min((XYZ vertex) => WlhckEUWCm8(xyz_0, vertex));
	}

	private static void MLTckqnZam4(ICollection<lX2rTkhMQPQtel7edK4T> icollection_0, XYZ xyz_0, XYZ xyz_1)
	{
		XYZ xYZ = new XYZ(xyz_0.X, xyz_0.Y, 0.0);
		XYZ xYZ2 = new XYZ(xyz_1.X, xyz_1.Y, 0.0);
		if (WlhckEUWCm8(xYZ, xYZ2) > 1E-07)
		{
			icollection_0.Add(new lX2rTkhMQPQtel7edK4T(xYZ, xYZ2));
		}
	}

	private static XYZ efPckgdeFQn(XYZ xyz_0)
	{
		double num = Math.Sqrt(xyz_0.X * xyz_0.X + xyz_0.Y * xyz_0.Y);
		if (num <= 1E-07)
		{
			throw new InvalidOperationException("Khong xac dinh duoc huong Run.");
		}
		return new XYZ(xyz_0.X / num, xyz_0.Y / num, 0.0);
	}

	private static XYZ kqMckaPrNqY(XYZ xyz_0, XYZ xyz_1)
	{
		return (xyz_0 + xyz_1) / 2.0;
	}

	private static double ffTckK3I7TG(XYZ xyz_0, XYZ xyz_1)
	{
		return xyz_0.X * xyz_1.Y - xyz_0.Y * xyz_1.X;
	}

	private static double WlhckEUWCm8(XYZ xyz_0, XYZ xyz_1)
	{
		double num = xyz_1.X - xyz_0.X;
		double num2 = xyz_1.Y - xyz_0.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	private static double hG5ck4sY0jY(IList<XYZ> ilist_0)
	{
		double num = 0.0;
		for (int i = 0; i < ilist_0.Count - 1; i++)
		{
			num += WlhckEUWCm8(ilist_0[i], ilist_0[i + 1]);
		}
		return num;
	}

	private static double cUgckoGULoe(IList<XYZ> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count < 3)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = 0; i < ilist_0.Count; i++)
		{
			XYZ xYZ = ilist_0[i];
			XYZ xYZ2 = ilist_0[(i + 1) % ilist_0.Count];
			num += xYZ.X * xYZ2.Y - xYZ2.X * xYZ.Y;
		}
		return num / 2.0;
	}

	private static double Cx7ckkvbCEA(double double_0)
	{
		return double_0 * 304.8;
	}

	private static double pMuckAfpQoe(double double_0)
	{
		return double_0 / 304.8;
	}

	private static double iwWckFCaVcP(object object_1, double double_0)
	{
		return ((Transform)(object_1 ?? Transform.Identity)).OfPoint(new XYZ(0.0, 0.0, double_0)).Z;
	}

	internal static bool E08sDwrU9WMopovJFGQc()
	{
		return zLbAeQrUMZ4qnJpDBMoR == null;
	}
}

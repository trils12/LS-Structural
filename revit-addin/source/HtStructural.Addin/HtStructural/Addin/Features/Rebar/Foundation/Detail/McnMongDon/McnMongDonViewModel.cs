using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Rebar.Foundation.MongDon;
using HtStructural.Addin.Features.Rebar.Foundation.Detail.mbCtMongCoc;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Services.DraftingExport;
using HtStructural.Addin.Features.Rebar.Beam;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.Rebar.Foundation.MongBang;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.McnMongDon;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class McnMongDonViewModel : ObservableObject
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass623_0
	{
		public FilledRegionType I4mRhOONDEY;

		public FilledRegionType xKsRhqYsMjQ;

		public double NUNRhgZGqUN;

		private static _003C_003Ec__DisplayClass623_0 MxR2pL2xtycpRJj0Kn44;

		internal bool XFJRh17NMb5(FilledRegion r)
		{
			if (I4mRhOONDEY == null || !(r.GetTypeId() == I4mRhOONDEY.Id))
			{
				if (xKsRhqYsMjQ == null)
				{
					return false;
				}
				return r.GetTypeId() == xKsRhqYsMjQ.Id;
			}
			return true;
		}

		internal CurveLoop NISRh7RyxcY(double x0, double y0, double x1, double y1, bool ccw)
		{
			CurveLoop curveLoop = new CurveLoop();
			XYZ xYZ = new XYZ(x0, y0, NUNRhgZGqUN);
			XYZ xYZ2 = new XYZ(x1, y0, NUNRhgZGqUN);
			XYZ xYZ3 = new XYZ(x1, y1, NUNRhgZGqUN);
			XYZ xYZ4 = new XYZ(x0, y1, NUNRhgZGqUN);
			if (ccw)
			{
				curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
				curveLoop.Append(Line.CreateBound(xYZ2, xYZ3));
				curveLoop.Append(Line.CreateBound(xYZ3, xYZ4));
				curveLoop.Append(Line.CreateBound(xYZ4, xYZ));
			}
			else
			{
				curveLoop.Append(Line.CreateBound(xYZ, xYZ4));
				curveLoop.Append(Line.CreateBound(xYZ4, xYZ3));
				curveLoop.Append(Line.CreateBound(xYZ3, xYZ2));
				curveLoop.Append(Line.CreateBound(xYZ2, xYZ));
			}
			return curveLoop;
		}

		internal static bool bsDwKx2xzgxrt1sYkU3X()
		{
			return MxR2pL2xtycpRJj0Kn44 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass628_0
	{
		public XYZ nZuRhdpSity;

		public XYZ ptwRhps0itT;

		public XYZ suGRhtiA7aX;

		public BoundingBoxXYZ nQLRhzTYO5X;

		internal static _003C_003Ec__DisplayClass628_0 vQaFoC2mMy2WJ1lNhDT1;

		internal XYZ Q65RhA2ArBT(double uFeet, double vFeet)
		{
			return nZuRhdpSity + ptwRhps0itT * uFeet + suGRhtiA7aX * vFeet;
		}

		internal (double, double) vXURhFrcAZ4(XYZ pt)
		{
			XYZ xYZ = pt - nZuRhdpSity;
			return (xYZ.DotProduct(ptwRhps0itT), xYZ.DotProduct(suGRhtiA7aX));
		}

		internal bool ts7RhYiwHmf(Element b)
		{
			BoundingBoxXYZ boundingBoxXYZ = b.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ == null)
			{
				return false;
			}
			if (!(boundingBoxXYZ.Max.X > nQLRhzTYO5X.Min.X - 0.8) || !(boundingBoxXYZ.Min.X < nQLRhzTYO5X.Max.X + 0.8) || !(boundingBoxXYZ.Max.Y > nQLRhzTYO5X.Min.Y - 0.8) || !(boundingBoxXYZ.Min.Y < nQLRhzTYO5X.Max.Y + 0.8) || !(boundingBoxXYZ.Min.Z <= nQLRhzTYO5X.Max.Z + 2.5))
			{
				return false;
			}
			return boundingBoxXYZ.Max.Z >= nQLRhzTYO5X.Min.Z - 0.5;
		}

		internal static bool Ui3uyu2m95BiOCdqGpS7()
		{
			return vQaFoC2mMy2WJ1lNhDT1 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass639_0
	{
		public Document sD3RwQX6ytV;

		public ViewSheet tOWRw6eYBcc;

		public XYZ s9MRwrWOZGq;

		public Dictionary<Viewport, (double, double, double, double)> qubRwXuwlxA;

		public double QfYRw09pRIO;

		public double lXnRw2hKfWH;

		public double zQRRwfi5746;

		internal static _003C_003Ec__DisplayClass639_0 W9kolq2m6P1TH7ojxfEk;

		internal Viewport mhcRwcSjXPB(Autodesk.Revit.DB.View v)
		{
			if (v == null || !Viewport.CanAddViewToSheet(sD3RwQX6ytV, tOWRw6eYBcc.Id, v.Id))
			{
				return null;
			}
			try
			{
				return Viewport.Create(sD3RwQX6ytV, tOWRw6eYBcc.Id, v.Id, s9MRwrWOZGq);
			}
			catch
			{
				return null;
			}
		}

		internal void s5lRwTCJNin(Viewport vp, double cellCx, double cellCy)
		{
			if (vp == null || !qubRwXuwlxA.ContainsKey(vp))
			{
				return;
			}
			(double, double, double, double) tuple = qubRwXuwlxA[vp];
			try
			{
				vp.SetBoxCenter(new XYZ(cellCx + tuple.Item3, cellCy + tuple.Item4, 0.0));
			}
			catch
			{
			}
		}

		internal double snHRw3sO7oR(Viewport v)
		{
			if (v != null && qubRwXuwlxA.ContainsKey(v))
			{
				return qubRwXuwlxA[v].Item1;
			}
			return 0.0;
		}

		internal double VOPRwZiAGB8(Viewport v)
		{
			if (v == null || !qubRwXuwlxA.ContainsKey(v))
			{
				return 0.0;
			}
			return qubRwXuwlxA[v].Item2;
		}

		internal List<Viewport> UZGRwP4j7Do(params Viewport[] vs)
		{
			return vs.Where((Viewport v) => v != null && qubRwXuwlxA.ContainsKey(v)).ToList();
		}

		internal bool RBFRwRSRSdI(Viewport v)
		{
			if (v != null)
			{
				return qubRwXuwlxA.ContainsKey(v);
			}
			return false;
		}

		internal double kG3RwJGyGcj(List<Viewport> r)
		{
			if (r.Count == 0)
			{
				return 0.0;
			}
			return r.Sum((Viewport v) => (v != null && qubRwXuwlxA.ContainsKey(v)) ? qubRwXuwlxA[v].Item1 : 0.0) + QfYRw09pRIO * (double)(r.Count - 1);
		}

		internal double vqeRwDJ8oMc(List<Viewport> r)
		{
			if (r.Count == 0)
			{
				return 0.0;
			}
			return r.Max((Viewport v) => (v == null || !qubRwXuwlxA.ContainsKey(v)) ? 0.0 : qubRwXuwlxA[v].Item2);
		}

		internal double t1IRwbEOwR0(double w, double h)
		{
			return Math.Max(w / lXnRw2hKfWH, h / zQRRwfi5746);
		}

		internal void LePRwvYfRr3(List<Viewport> r, double x0, double yBottom)
		{
			double num = x0;
			foreach (Viewport item in r)
			{
				s5lRwTCJNin(item, num + snHRw3sO7oR(item) * 0.5, yBottom + VOPRwZiAGB8(item) * 0.5);
				num += snHRw3sO7oR(item) + QfYRw09pRIO;
			}
		}

		internal bool TOJRwBDNDfd((char id, double w, double h) o)
		{
			if (o.w > lXnRw2hKfWH + 1E-06)
			{
				return false;
			}
			return o.h <= zQRRwfi5746 + 1E-06;
		}

		internal double QncRwGt7fM1((char id, double w, double h) o)
		{
			return t1IRwbEOwR0(o.w, o.h);
		}

		internal bool cqsRwhxUV9Z((char id, double w, double h) o)
		{
			if (o.w > lXnRw2hKfWH + 1E-06)
			{
				return false;
			}
			return o.h <= zQRRwfi5746 + 1E-06;
		}

		internal double JAiRwwgvLIL((char id, double w, double h) o)
		{
			return t1IRwbEOwR0(o.w, o.h);
		}

		internal static bool p0JuH32mrnDWvqTKecuW()
		{
			return W9kolq2m6P1TH7ojxfEk == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass668_0
	{
		public FilledRegionType nheRQnI2hDg;

		public XYZ UvIRQslxAZJ;

		public XYZ R;

		public XYZ U;

		internal static _003C_003Ec__DisplayClass668_0 OJrhKW2mA5m9gk14MllC;

		internal bool VM6RwzFspli(FilledRegion r)
		{
			return r.GetTypeId() == nheRQnI2hDg.Id;
		}

		internal XYZ EPdRQVRchnZ(double u, double v)
		{
			return UvIRQslxAZJ + R * u + U * v;
		}

		internal static bool V4KeHF2mFmksZa6dcU5h()
		{
			return OJrhKW2mA5m9gk14MllC == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass681_0
	{
		public XYZ KalRQBBESX8;

		public XYZ R;

		public XYZ U;

		public ViewSection BXaRQGsLD18;

		public Document yj1RQhhrpFT;

		public double eJFRQwgYhS7;

		public GraphicsStyle i98RQQ2RGpZ;

		public McnMongDonViewModel fQjRQ6vvJEc;

		public double O2oRQrFc5rj;

		public double e6dRQXfLd4K;

		public DimensionType I6SRQ0s6UkI;

		public double licRQ2eHgl7;

		public double xDhRQflHqXF;

		internal static _003C_003Ec__DisplayClass681_0 o3NtNe2jjdUqi1wIdrJJ;

		internal XYZ CX9RQZ77O3i(double u, double v)
		{
			return KalRQBBESX8 + R * u + U * v;
		}

		internal (double, double, double, double) zl5RQP7Rh8c(Element c)
		{
			return TUYiZCovbOD(BXaRQGsLD18, c.get_BoundingBox((Autodesk.Revit.DB.View)null));
		}

		internal bool hamRQJnQXkV(DimensionType d)
		{
			string name = d.Name;
			ElementDisplayItem<DimensionType> selectedDimensionType = fQjRQ6vvJEc.SelectedDimensionType;
			object obj;
			if (selectedDimensionType == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedDimensionType.DisplayName;
				if (obj != null)
				{
					goto IL_0031;
				}
			}
			obj = fQjRQ6vvJEc.lsSiPIZD4js.SelectedDimTypeName;
			goto IL_0031;
			IL_0031:
			return name == (string?)obj;
		}

		internal Line xP8RQDYx1Ly(double u)
		{
			return Line.CreateBound(CX9RQZ77O3i(u, O2oRQrFc5rj), CX9RQZ77O3i(u, e6dRQXfLd4K));
		}

		internal void PZJRQbTLOnQ(double u, IEnumerable<Reference> refs, string tag)
		{
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (Reference @ref in refs)
			{
				if (@ref != null)
				{
					referenceArray.Append(@ref);
				}
			}
			if (referenceArray.Size < 2)
			{
				return;
			}
			try
			{
				if (I6SRQ0s6UkI == null)
				{
					yj1RQhhrpFT.Create.NewDimension(BXaRQGsLD18, xP8RQDYx1Ly(u), referenceArray);
				}
				else
				{
					yj1RQhhrpFT.Create.NewDimension(BXaRQGsLD18, xP8RQDYx1Ly(u), referenceArray, I6SRQ0s6UkI);
				}
			}
			catch (Exception ex)
			{
				aq6i3Y8JPPO("Dim " + tag + " loi: " + ex.Message);
			}
		}

		internal static bool STx7xM2jNvevxLyOJbC6()
		{
			return o3NtNe2jjdUqi1wIdrJJ == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass685_0
	{
		public Element q7vR6nZeior;

		public Element Jf0R6sUplM3;

		public Document yLER6HtukfI;

		private static _003C_003Ec__DisplayClass685_0 cXEFA72j811V0UvAuJw2;

		internal bool NA0RQtgRH45(Rebar r)
		{
			if (r.GetHostId() == q7vR6nZeior.Id)
			{
				return true;
			}
			return r.GetHostId() == Jf0R6sUplM3.Id;
		}

		internal double M5CRQzx2Ruf(Rebar r)
		{
			if (yLER6HtukfI.GetElement(r.GetTypeId()) is RebarBarType rebarBarType)
			{
				double num = Math.Round(((rebarBarType.BarModelDiameter <= 0.0) ? rebarBarType.BarNominalDiameter : rebarBarType.BarModelDiameter) * 304.8);
				if (!(num <= 0.0))
				{
					return num;
				}
				return Math.Round(BZwiZXgdkRr(rebarBarType.Name, 0.0));
			}
			return 0.0;
		}

		internal bool gYQR6VUpk0f(Rebar r)
		{
			if (w48iPXPQCqD(r) == "Đai cổ cột (HT_MongDon)")
			{
				return r.GetHostId() == Jf0R6sUplM3.Id;
			}
			return false;
		}

		internal static bool tCNnP52j5PIY41t3PT8h()
		{
			return cXEFA72j811V0UvAuJw2 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass685_1
	{
		public BoundingBoxXYZ kGxR6irbPcS;

		public double qGRR6eVZ2Qn;

		public _003C_003Ec__DisplayClass685_0 eb1R6lmf7ES;

		private static _003C_003Ec__DisplayClass685_1 dcDN0D2j1xgWLOQTyUfI;

		internal bool SMvR6UpHWWQ(Rebar r)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)r).get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ == null || kGxR6irbPcS == null)
			{
				return false;
			}
			double num = (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) * 0.5;
			double num2 = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) * 0.5;
			if (num <= kGxR6irbPcS.Min.X - qGRR6eVZ2Qn || !(num < kGxR6irbPcS.Max.X + qGRR6eVZ2Qn) || !(num2 > kGxR6irbPcS.Min.Y - qGRR6eVZ2Qn))
			{
				return false;
			}
			return num2 < kGxR6irbPcS.Max.Y + qGRR6eVZ2Qn;
		}

		internal bool freR6L6bUo9(Rebar r)
		{
			if (w48iPXPQCqD(r) == "Thép chờ cổ móng (HT_MongDon)")
			{
				return SMvR6UpHWWQ(r);
			}
			return false;
		}

		internal bool LXWR6CWRFw8(Rebar r)
		{
			if (!(r.GetHostId() != eb1R6lmf7ES.Jf0R6sUplM3.Id))
			{
				if (w48iPXPQCqD(r) == "Đai cổ cột (HT_MongDon)")
				{
					return false;
				}
				BoundingBoxXYZ boundingBoxXYZ = ((Element)r).get_BoundingBox((Autodesk.Revit.DB.View)null);
				if (boundingBoxXYZ == null)
				{
					return false;
				}
				double val = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
				double val2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
				if (!(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z <= Math.Max(val, val2) * 1.25))
				{
					return SMvR6UpHWWQ(r);
				}
				return false;
			}
			return false;
		}

		internal static bool WW9gK42j7QCj5m6kVM8t()
		{
			return dcDN0D2j1xgWLOQTyUfI == null;
		}
	}

	private UIDocument fkQiP2ifK3B;

	private Document OqKiPfT1STM;

	private McnMongDonSettings lsSiPIZD4js;

	private bool tboiPyVTSV6;

	private readonly McnMongDonHandler DO1iPSos4rA;

	private readonly ExternalEvent SKkiPWxqF2B;

	[CompilerGenerated]
	private Action uNTiP8M3AYk;

	[CompilerGenerated]
	private Action WCNiP5nXAHg;

	[CompilerGenerated]
	private Action<bool> wHNiPuhdPAP;

	[CompilerGenerated]
	private ICommand PlkiP1asHRQ;

	[CompilerGenerated]
	private ICommand vCZiP7buvwp;

	[CompilerGenerated]
	private ICommand nvkiPOc4eUd;

	[CompilerGenerated]
	private ICommand QYViPqWbVI3;

	[CompilerGenerated]
	private ICommand qnkiPgSPmei;

	[CompilerGenerated]
	private ICommand p62iPaUMUUK;

	[CompilerGenerated]
	private ICommand yP3iPKmlkNY;

	[CompilerGenerated]
	private ICommand cxCiPESGW1v;

	[CompilerGenerated]
	private ICommand sfyiP4VN3XN;

	[CompilerGenerated]
	private ICommand dHGiPoHAwxT;

	[CompilerGenerated]
	private ICommand zaKiPkIQBVK;

	[CompilerGenerated]
	private ICommand DiXiPAQ7w0M;

	[CompilerGenerated]
	private ICommand L8QiPFZ8qUw;

	[CompilerGenerated]
	private ICommand zp4iPYEF8h6;

	[CompilerGenerated]
	private ICommand t0GiPdQA4rY;

	[CompilerGenerated]
	private ICommand v1NiPpMH6VG;

	[CompilerGenerated]
	private ICommand TM0iPtjGCQu;

	[CompilerGenerated]
	private ICommand VAaiPzb4ane;

	[CompilerGenerated]
	private ICommand YX1iRVwMssG;

	[CompilerGenerated]
	private ICommand Bj7iRnaMEkb;

	[CompilerGenerated]
	private ICommand oHniRsYTLDF;

	[CompilerGenerated]
	private ICommand qtViRHcpkV7;

	[CompilerGenerated]
	private ICommand fyGiRUSJnsr;

	[CompilerGenerated]
	private ICommand y2tiRLCVtwe;

	[CompilerGenerated]
	private ICommand J2WiRCfnfS6;

	[CompilerGenerated]
	private readonly List<int> fI8iRisJ2cQ = new List<int> { 15, 20, 25, 30, 50 };

	[CompilerGenerated]
	private readonly List<string> DDniReVVmGH = new List<string> { "Ø6", "Ø8", "Ø10", "Ø12", "Ø14", "Ø16", "Ø18", "Ø20", "Ø22", "Ø25" };

	private string vqviRl9VOH8 = "Sẵn sàng - Chọn móng trên mặt bằng hoặc chỉnh thông số để cập nhật bản vẽ.";

	[CompilerGenerated]
	private readonly ObservableCollection<MongDonFootingItem> Q5JiRMLj3k5 = new ObservableCollection<MongDonFootingItem>();

	private object NVdiR9wx9rd;

	private MongDonShopScene gQLiRx3frES = new MongDonShopScene();

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<DimensionType>> SrOiRmDqZq1;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> X1niRjGiGCo;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<GraphicsStyle>> LNWiRNQDO39;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<FamilySymbol>> qrCiRcXGZmP;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<SpotDimensionType>> KVUiRTKblrg;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<Element>> XXbiR3SICTN;

	[CompilerGenerated]
	private ObservableCollection<string> cYeiRZ13OpK = new ObservableCollection<string>();

	private ElementDisplayItem<Element> ra0iRPvUYEv;

	private string qfjiRRu5cFS;

	private ElementDisplayItem<DimensionType> Q9tiRJMXetN;

	private ElementDisplayItem<FamilySymbol> gbsiRDr7h9r;

	private ElementDisplayItem<FamilySymbol> jb8iRbUsJmK;

	private ElementDisplayItem<FamilySymbol> iixiRvQd6Z9;

	private ElementDisplayItem<SpotDimensionType> evMiRBESa6h;

	private ElementDisplayItem<FamilySymbol> RWciRGRh6dF;

	[CompilerGenerated]
	private ObservableCollection<string> y6jiRhUEI99 = new ObservableCollection<string>();

	private bool LQBiRwmKFtj;

	private string ohYiRQaUeqv;

	private string GIniR6gnjVy = "Default";

	private string bZDiRrD6smQ;

	[CompilerGenerated]
	private readonly ObservableCollection<MongDonTitleBlockOption> Ld2iRX3fZWA = new ObservableCollection<MongDonTitleBlockOption>();

	private MongDonTitleBlockOption XUpiR0P7ZIi;

	[CompilerGenerated]
	private readonly ObservableCollection<MongDonSheetOption> jM5iR2fQMF0 = new ObservableCollection<MongDonSheetOption>();

	private MongDonSheetOption OgZiRfb76Ob;

	[CompilerGenerated]
	private readonly ObservableCollection<MongDonViewFamilyTypeOption> E78iRIOkEtn = new ObservableCollection<MongDonViewFamilyTypeOption>();

	private MongDonViewFamilyTypeOption fR3iRyANaUA;

	[CompilerGenerated]
	private readonly ObservableCollection<MongDonViewFamilyTypeOption> YEeiRSOsvfY = new ObservableCollection<MongDonViewFamilyTypeOption>();

	private MongDonViewFamilyTypeOption ksWiRWGGFm0;

	private MongDonViewFamilyTypeOption oAeiR8NF27y;

	[CompilerGenerated]
	private readonly ObservableCollection<MongDonViewTemplateOption> TOTiR5i6SjU = new ObservableCollection<MongDonViewTemplateOption>();

	private MongDonViewTemplateOption DipiRutSMCb;

	[CompilerGenerated]
	private readonly ObservableCollection<MongDonViewTemplateOption> tXOiR1fONKI = new ObservableCollection<MongDonViewTemplateOption>();

	private MongDonViewTemplateOption evsiR7E9krh;

	[CompilerGenerated]
	private readonly ObservableCollection<MongDonViewTemplateOption> yUKiROhJX8g = new ObservableCollection<MongDonViewTemplateOption>();

	private MongDonViewTemplateOption KC9iRqafREJ;

	private MongDonViewTemplateOption AVliRgUpFoY;

	private bool Y7DiRaEt4KW;

	private readonly List<string> NSyiRKuXR5N = new List<string>();

	private readonly Dictionary<ElementId, ElementId> EQEiRE83wNa = new Dictionary<ElementId, ElementId>();

	private bool jeDiR41KnQ8;

	private RebarScheduleViewModel hvRiRo8biIg;

	private ScheduleExportRequest rLMiRkoZgVL;

	[CompilerGenerated]
	private ICommand C34iRAIbsca;

	[CompilerGenerated]
	private ICommand u7wiRFd7rk3;

	[CompilerGenerated]
	private ICommand EFviRY46hQN;

	[CompilerGenerated]
	private ICommand rbgiRdIp5sQ;

	private bool JrOiRpRL1V8 = true;

	internal static object tOVIhWQV1UDVZAMLJqAt;

	public Document CurrentDocument => OqKiPfT1STM;

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return WCNiP5nXAHg;
		}
		[CompilerGenerated]
		set
		{
			WCNiP5nXAHg = value;
		}
	}

	public Action<bool> SetWindowVisibilityAction
	{
		[CompilerGenerated]
		get
		{
			return wHNiPuhdPAP;
		}
		[CompilerGenerated]
		set
		{
			wHNiPuhdPAP = value;
		}
	}

	public ICommand ExecuteCommand
	{
		[CompilerGenerated]
		get
		{
			return PlkiP1asHRQ;
		}
		[CompilerGenerated]
		private set
		{
			PlkiP1asHRQ = value;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return vCZiP7buvwp;
		}
		[CompilerGenerated]
		private set
		{
			vCZiP7buvwp = value;
		}
	}

	public ICommand SaveSettingsCommand
	{
		[CompilerGenerated]
		get
		{
			return nvkiPOc4eUd;
		}
		[CompilerGenerated]
		private set
		{
			nvkiPOc4eUd = value;
		}
	}

	public ICommand AddConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return QYViPqWbVI3;
		}
		[CompilerGenerated]
		private set
		{
			QYViPqWbVI3 = value;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return qnkiPgSPmei;
		}
		[CompilerGenerated]
		private set
		{
			qnkiPgSPmei = value;
		}
	}

	public ICommand ImportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return p62iPaUMUUK;
		}
		[CompilerGenerated]
		private set
		{
			p62iPaUMUUK = value;
		}
	}

	public ICommand ExportConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return yP3iPKmlkNY;
		}
		[CompilerGenerated]
		private set
		{
			yP3iPKmlkNY = value;
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return cxCiPESGW1v;
		}
		[CompilerGenerated]
		private set
		{
			cxCiPESGW1v = value;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return sfyiP4VN3XN;
		}
		[CompilerGenerated]
		private set
		{
			sfyiP4VN3XN = value;
		}
	}

	public ICommand ScanViewCommand
	{
		[CompilerGenerated]
		get
		{
			return dHGiPoHAwxT;
		}
		[CompilerGenerated]
		private set
		{
			dHGiPoHAwxT = value;
		}
	}

	public ICommand PickFootingsOnPlanCommand
	{
		[CompilerGenerated]
		get
		{
			return zaKiPkIQBVK;
		}
		[CompilerGenerated]
		private set
		{
			zaKiPkIQBVK = value;
		}
	}

	public ICommand Generate3DRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return DiXiPAQ7w0M;
		}
		[CompilerGenerated]
		private set
		{
			DiXiPAQ7w0M = value;
		}
	}

	public ICommand ExportDraftingViewCommand
	{
		[CompilerGenerated]
		get
		{
			return L8QiPFZ8qUw;
		}
		[CompilerGenerated]
		private set
		{
			L8QiPFZ8qUw = value;
		}
	}

	public ICommand ExportAutoCadCommand
	{
		[CompilerGenerated]
		get
		{
			return zp4iPYEF8h6;
		}
		[CompilerGenerated]
		private set
		{
			zp4iPYEF8h6 = value;
		}
	}

	public ICommand CenterSectionCutCommand
	{
		[CompilerGenerated]
		get
		{
			return t0GiPdQA4rY;
		}
		[CompilerGenerated]
		private set
		{
			t0GiPdQA4rY = value;
		}
	}

	public ICommand FlipSectionDirectionCommand
	{
		[CompilerGenerated]
		get
		{
			return v1NiPpMH6VG;
		}
		[CompilerGenerated]
		private set
		{
			v1NiPpMH6VG = value;
		}
	}

	public ICommand CenterSection22CutCommand
	{
		[CompilerGenerated]
		get
		{
			return TM0iPtjGCQu;
		}
		[CompilerGenerated]
		private set
		{
			TM0iPtjGCQu = value;
		}
	}

	public ICommand FlipSection22DirectionCommand
	{
		[CompilerGenerated]
		get
		{
			return VAaiPzb4ane;
		}
		[CompilerGenerated]
		private set
		{
			VAaiPzb4ane = value;
		}
	}

	public ICommand SetPreviewAllCommand
	{
		[CompilerGenerated]
		get
		{
			return YX1iRVwMssG;
		}
		[CompilerGenerated]
		private set
		{
			YX1iRVwMssG = value;
		}
	}

	public ICommand SetPreviewPlanCommand
	{
		[CompilerGenerated]
		get
		{
			return Bj7iRnaMEkb;
		}
		[CompilerGenerated]
		private set
		{
			Bj7iRnaMEkb = value;
		}
	}

	public ICommand SetPreviewSectionCommand
	{
		[CompilerGenerated]
		get
		{
			return oHniRsYTLDF;
		}
		[CompilerGenerated]
		private set
		{
			oHniRsYTLDF = value;
		}
	}

	public ICommand SetPreviewScheduleCommand
	{
		[CompilerGenerated]
		get
		{
			return qtViRHcpkV7;
		}
		[CompilerGenerated]
		private set
		{
			qtViRHcpkV7 = value;
		}
	}

	public ICommand SetConcentricFootingCommand
	{
		[CompilerGenerated]
		get
		{
			return fyGiRUSJnsr;
		}
		[CompilerGenerated]
		private set
		{
			fyGiRUSJnsr = value;
		}
	}

	public ICommand SetEdgeEccentricFootingCommand
	{
		[CompilerGenerated]
		get
		{
			return y2tiRLCVtwe;
		}
		[CompilerGenerated]
		private set
		{
			y2tiRLCVtwe = value;
		}
	}

	public ICommand SetCornerEccentricFootingCommand
	{
		[CompilerGenerated]
		get
		{
			return J2WiRCfnfS6;
		}
		[CompilerGenerated]
		private set
		{
			J2WiRCfnfS6 = value;
		}
	}

	public List<int> AvailableDrawingScales
	{
		[CompilerGenerated]
		get
		{
			return fI8iRisJ2cQ;
		}
	}

	public List<string> AvailableBarDiameters
	{
		[CompilerGenerated]
		get
		{
			return DDniReVVmGH;
		}
	}

	public string StatusMessage
	{
		get
		{
			return vqviRl9VOH8;
		}
		set
		{
			vqviRl9VOH8 = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public ObservableCollection<MongDonFootingItem> FootingGroups
	{
		[CompilerGenerated]
		get
		{
			return Q5JiRMLj3k5;
		}
	}

	public MongDonFootingItem SelectedFootingGroup
	{
		get
		{
			return (MongDonFootingItem)NVdiR9wx9rd;
		}
		set
		{
			if (NVdiR9wx9rd != value)
			{
				if (NVdiR9wx9rd != null)
				{
					((ObservableObject)NVdiR9wx9rd).PropertyChanged -= SLciTlXFfPH;
				}
				NVdiR9wx9rd = value;
				if (NVdiR9wx9rd != null)
				{
					((ObservableObject)NVdiR9wx9rd).PropertyChanged += SLciTlXFfPH;
					t0LiTMIU1H0();
				}
				OnPropertyChanged("SelectedFootingGroup");
				Wp8iT9cnBdu();
			}
		}
	}

	public MongDonShopScene CurrentScene
	{
		get
		{
			return gQLiRx3frES;
		}
		private set
		{
			gQLiRx3frES = value;
			OnPropertyChanged("CurrentScene");
		}
	}

	public MongDonPreviewMode PreviewMode => (MongDonPreviewMode)Math.Max(0, Math.Min(3, PreviewModeIndex));

	public int ActiveMainTabIndex
	{
		get
		{
			return lsSiPIZD4js.ActiveMainTabIndex;
		}
		set
		{
			lsSiPIZD4js.ActiveMainTabIndex = value;
			OnPropertyChanged("ActiveMainTabIndex");
		}
	}

	public int PreviewModeIndex
	{
		get
		{
			return lsSiPIZD4js.PreviewModeIndex;
		}
		set
		{
			if (lsSiPIZD4js.PreviewModeIndex != value)
			{
				lsSiPIZD4js.PreviewModeIndex = value;
				OnPropertyChanged("PreviewModeIndex");
				OnPropertyChanged("IsPreviewAll");
				OnPropertyChanged("IsPreviewPlan");
				OnPropertyChanged("IsPreviewSection");
				OnPropertyChanged("IsPreviewSchedule");
				Wp8iT9cnBdu();
			}
		}
	}

	public bool IsPreviewAll
	{
		get
		{
			return PreviewModeIndex == 0;
		}
		set
		{
			if (value)
			{
				PreviewModeIndex = 0;
			}
		}
	}

	public bool IsPreviewPlan
	{
		get
		{
			return PreviewModeIndex == 1;
		}
		set
		{
			if (value)
			{
				PreviewModeIndex = 1;
			}
		}
	}

	public bool IsPreviewSection
	{
		get
		{
			return PreviewModeIndex == 2;
		}
		set
		{
			if (value)
			{
				PreviewModeIndex = 2;
			}
		}
	}

	public bool IsPreviewSchedule
	{
		get
		{
			return PreviewModeIndex == 3;
		}
		set
		{
			if (value)
			{
				PreviewModeIndex = 3;
			}
		}
	}

	public bool IncludeRebarSchedule
	{
		get
		{
			return lsSiPIZD4js.IncludeRebarSchedule;
		}
		set
		{
			if (lsSiPIZD4js.IncludeRebarSchedule != value)
			{
				lsSiPIZD4js.IncludeRebarSchedule = value;
				OnPropertyChanged("IncludeRebarSchedule");
				Wp8iT9cnBdu();
			}
		}
	}

	public int DrawingScale
	{
		get
		{
			return lsSiPIZD4js.DrawingScale;
		}
		set
		{
			lsSiPIZD4js.DrawingScale = Math.Max(10, value);
			OnPropertyChanged("DrawingScale");
			Wp8iT9cnBdu();
		}
	}

	public double SectionCutOffsetMm
	{
		get
		{
			return lsSiPIZD4js.SectionCutOffsetMm;
		}
		set
		{
			lsSiPIZD4js.SectionCutOffsetMm = Math.Round(value, 0);
			OnPropertyChanged("SectionCutOffsetMm");
			Wp8iT9cnBdu();
		}
	}

	public double Section22CutOffsetMm
	{
		get
		{
			return lsSiPIZD4js.Section22CutOffsetMm;
		}
		set
		{
			lsSiPIZD4js.Section22CutOffsetMm = Math.Round(value, 0);
			OnPropertyChanged("Section22CutOffsetMm");
			Wp8iT9cnBdu();
		}
	}

	public double Section11FarClipMm
	{
		get
		{
			return SelectedFootingGroup?.Section11FarClipMm ?? lsSiPIZD4js.Section11FarClipMm;
		}
		set
		{
			double num = Math.Max(150.0, Math.Min(5000.0, Math.Round(value, 0)));
			lsSiPIZD4js.Section11FarClipMm = num;
			if (SelectedFootingGroup != null && !(Math.Abs(SelectedFootingGroup.Section11FarClipMm - num) <= 0.001))
			{
				SelectedFootingGroup.Section11FarClipMm = num;
			}
			OnPropertyChanged("Section11FarClipMm");
			Wp8iT9cnBdu();
		}
	}

	public double Section22FarClipMm
	{
		get
		{
			return SelectedFootingGroup?.Section22FarClipMm ?? lsSiPIZD4js.Section22FarClipMm;
		}
		set
		{
			double num = Math.Max(150.0, Math.Min(5000.0, Math.Round(value, 0)));
			lsSiPIZD4js.Section22FarClipMm = num;
			if (SelectedFootingGroup != null && Math.Abs(SelectedFootingGroup.Section22FarClipMm - num) > 0.001)
			{
				SelectedFootingGroup.Section22FarClipMm = num;
			}
			OnPropertyChanged("Section22FarClipMm");
			Wp8iT9cnBdu();
		}
	}

	public double ColumnSectionAACutOffsetMm
	{
		get
		{
			return SelectedFootingGroup?.ColumnSectionAACutOffsetMm ?? lsSiPIZD4js.ColumnSectionAACutOffsetMm;
		}
		set
		{
			double num = Math.Max(50.0, Math.Min(4000.0, Math.Round(value, 0)));
			lsSiPIZD4js.ColumnSectionAACutOffsetMm = num;
			if (SelectedFootingGroup != null && Math.Abs(SelectedFootingGroup.ColumnSectionAACutOffsetMm - num) > 0.001)
			{
				SelectedFootingGroup.ColumnSectionAACutOffsetMm = num;
			}
			OnPropertyChanged("ColumnSectionAACutOffsetMm");
			Wp8iT9cnBdu();
		}
	}

	public bool IsSectionHorizontal
	{
		get
		{
			return lsSiPIZD4js.IsSectionHorizontal;
		}
		set
		{
			lsSiPIZD4js.IsSectionHorizontal = value;
			OnPropertyChanged("IsSectionHorizontal");
			OnPropertyChanged("IsSectionVertical");
			Wp8iT9cnBdu();
		}
	}

	public bool IsSectionVertical
	{
		get
		{
			return !lsSiPIZD4js.IsSectionHorizontal;
		}
		set
		{
			if (value)
			{
				IsSectionHorizontal = false;
			}
		}
	}

	public bool FlipSectionDirection
	{
		get
		{
			return lsSiPIZD4js.FlipSectionDirection;
		}
		set
		{
			lsSiPIZD4js.FlipSectionDirection = value;
			OnPropertyChanged("FlipSectionDirection");
			Wp8iT9cnBdu();
		}
	}

	public bool FlipSection22Direction
	{
		get
		{
			return lsSiPIZD4js.FlipSection22Direction;
		}
		set
		{
			lsSiPIZD4js.FlipSection22Direction = value;
			OnPropertyChanged("FlipSection22Direction");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowPlanLeanConcreteHatch
	{
		get
		{
			return lsSiPIZD4js.ShowPlanLeanConcreteHatch;
		}
		set
		{
			lsSiPIZD4js.ShowPlanLeanConcreteHatch = value;
			OnPropertyChanged("ShowPlanLeanConcreteHatch");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowPlanChamferLines
	{
		get
		{
			return lsSiPIZD4js.ShowPlanChamferLines;
		}
		set
		{
			lsSiPIZD4js.ShowPlanChamferLines = value;
			OnPropertyChanged("ShowPlanChamferLines");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowPlanColumnHatch
	{
		get
		{
			return lsSiPIZD4js.ShowPlanColumnHatch;
		}
		set
		{
			lsSiPIZD4js.ShowPlanColumnHatch = value;
			OnPropertyChanged("ShowPlanColumnHatch");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowPlanRebarCallouts
	{
		get
		{
			return lsSiPIZD4js.ShowPlanRebarCallouts;
		}
		set
		{
			lsSiPIZD4js.ShowPlanRebarCallouts = value;
			OnPropertyChanged("ShowPlanRebarCallouts");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowPlanSectionSymbol
	{
		get
		{
			return lsSiPIZD4js.ShowPlanSectionSymbol;
		}
		set
		{
			lsSiPIZD4js.ShowPlanSectionSymbol = value;
			OnPropertyChanged("ShowPlanSectionSymbol");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowPlanGrids
	{
		get
		{
			return lsSiPIZD4js.ShowPlanGrids;
		}
		set
		{
			lsSiPIZD4js.ShowPlanGrids = value;
			OnPropertyChanged("ShowPlanGrids");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowPlanDimLayer1
	{
		get
		{
			return lsSiPIZD4js.ShowPlanDimLayer1;
		}
		set
		{
			lsSiPIZD4js.ShowPlanDimLayer1 = value;
			OnPropertyChanged("ShowPlanDimLayer1");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowPlanDimLayer2
	{
		get
		{
			return lsSiPIZD4js.ShowPlanDimLayer2;
		}
		set
		{
			lsSiPIZD4js.ShowPlanDimLayer2 = value;
			OnPropertyChanged("ShowPlanDimLayer2");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowPlanDimLayer3
	{
		get
		{
			return lsSiPIZD4js.ShowPlanDimLayer3;
		}
		set
		{
			lsSiPIZD4js.ShowPlanDimLayer3 = value;
			OnPropertyChanged("ShowPlanDimLayer3");
			Wp8iT9cnBdu();
		}
	}

	public double PlanDimOffsetMm
	{
		get
		{
			return lsSiPIZD4js.PlanDimOffsetMm;
		}
		set
		{
			lsSiPIZD4js.PlanDimOffsetMm = Math.Max(80.0, value);
			OnPropertyChanged("PlanDimOffsetMm");
			Wp8iT9cnBdu();
		}
	}

	public double PlanDimRowStepMm
	{
		get
		{
			return lsSiPIZD4js.PlanDimRowStepMm;
		}
		set
		{
			lsSiPIZD4js.PlanDimRowStepMm = Math.Max(60.0, value);
			OnPropertyChanged("PlanDimRowStepMm");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowNaturalGroundLine
	{
		get
		{
			return lsSiPIZD4js.ShowNaturalGroundLine;
		}
		set
		{
			lsSiPIZD4js.ShowNaturalGroundLine = value;
			OnPropertyChanged("ShowNaturalGroundLine");
			Wp8iT9cnBdu();
		}
	}

	public string NaturalGroundLabel
	{
		get
		{
			return lsSiPIZD4js.NaturalGroundLabel;
		}
		set
		{
			lsSiPIZD4js.NaturalGroundLabel = value;
			OnPropertyChanged("NaturalGroundLabel");
			Wp8iT9cnBdu();
		}
	}

	public string LeanConcreteNoteLabel
	{
		get
		{
			return lsSiPIZD4js.LeanConcreteNoteLabel;
		}
		set
		{
			lsSiPIZD4js.LeanConcreteNoteLabel = value;
			OnPropertyChanged("LeanConcreteNoteLabel");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowSectionElevations
	{
		get
		{
			return lsSiPIZD4js.ShowSectionElevations;
		}
		set
		{
			lsSiPIZD4js.ShowSectionElevations = value;
			OnPropertyChanged("ShowSectionElevations");
			Wp8iT9cnBdu();
		}
	}

	public string ElevationZeroText
	{
		get
		{
			return lsSiPIZD4js.ElevationZeroText;
		}
		set
		{
			lsSiPIZD4js.ElevationZeroText = value;
			if (NVdiR9wx9rd != null)
			{
				((MongDonFootingItem)NVdiR9wx9rd).ElevationZeroText = value;
			}
			OnPropertyChanged("ElevationZeroText");
			Wp8iT9cnBdu();
		}
	}

	public string ElevationGroundText
	{
		get
		{
			return lsSiPIZD4js.ElevationGroundText;
		}
		set
		{
			lsSiPIZD4js.ElevationGroundText = value;
			if (NVdiR9wx9rd != null)
			{
				((MongDonFootingItem)NVdiR9wx9rd).ElevationGroundText = value;
			}
			OnPropertyChanged("ElevationGroundText");
			Wp8iT9cnBdu();
		}
	}

	public string ElevationNeckTopText
	{
		get
		{
			return lsSiPIZD4js.ElevationNeckTopText;
		}
		set
		{
			lsSiPIZD4js.ElevationNeckTopText = value;
			if (NVdiR9wx9rd != null)
			{
				((MongDonFootingItem)NVdiR9wx9rd).ElevationNeckTopText = value;
			}
			OnPropertyChanged("ElevationNeckTopText");
			Wp8iT9cnBdu();
		}
	}

	public string ElevationFootingBottomText
	{
		get
		{
			return lsSiPIZD4js.ElevationFootingBottomText;
		}
		set
		{
			lsSiPIZD4js.ElevationFootingBottomText = value;
			if (NVdiR9wx9rd != null)
			{
				((MongDonFootingItem)NVdiR9wx9rd).ElevationFootingBottomText = value;
			}
			OnPropertyChanged("ElevationFootingBottomText");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowSectionCombLeader
	{
		get
		{
			return lsSiPIZD4js.ShowSectionCombLeader;
		}
		set
		{
			lsSiPIZD4js.ShowSectionCombLeader = value;
			OnPropertyChanged("ShowSectionCombLeader");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowSection11
	{
		get
		{
			return lsSiPIZD4js.ShowSection11;
		}
		set
		{
			lsSiPIZD4js.ShowSection11 = value;
			if (!lsSiPIZD4js.ShowSection11 && !lsSiPIZD4js.ShowSection22)
			{
				lsSiPIZD4js.ShowSection22 = true;
				OnPropertyChanged("ShowSection22");
			}
			OnPropertyChanged("ShowSection11");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowSection22
	{
		get
		{
			return lsSiPIZD4js.ShowSection22;
		}
		set
		{
			lsSiPIZD4js.ShowSection22 = value;
			if (!lsSiPIZD4js.ShowSection22 && !lsSiPIZD4js.ShowSection11)
			{
				lsSiPIZD4js.ShowSection11 = true;
				OnPropertyChanged("ShowSection11");
			}
			OnPropertyChanged("ShowSection22");
			Wp8iT9cnBdu();
		}
	}

	public bool ShowSectionAA
	{
		get
		{
			return lsSiPIZD4js.ShowSectionAA;
		}
		set
		{
			lsSiPIZD4js.ShowSectionAA = value;
			OnPropertyChanged("ShowSectionAA");
			Wp8iT9cnBdu();
		}
	}

	public double SectionDimOffsetMm
	{
		get
		{
			return lsSiPIZD4js.SectionDimOffsetMm;
		}
		set
		{
			lsSiPIZD4js.SectionDimOffsetMm = Math.Max(80.0, value);
			OnPropertyChanged("SectionDimOffsetMm");
			Wp8iT9cnBdu();
		}
	}

	public double SectionDimRowStepMm
	{
		get
		{
			return lsSiPIZD4js.SectionDimRowStepMm;
		}
		set
		{
			lsSiPIZD4js.SectionDimRowStepMm = Math.Max(60.0, value);
			OnPropertyChanged("SectionDimRowStepMm");
			Wp8iT9cnBdu();
		}
	}

	public ObservableCollection<ElementDisplayItem<DimensionType>> DimensionTypes
	{
		[CompilerGenerated]
		get
		{
			return SrOiRmDqZq1;
		}
		[CompilerGenerated]
		set
		{
			SrOiRmDqZq1 = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> TagTypes
	{
		[CompilerGenerated]
		get
		{
			return X1niRjGiGCo;
		}
		[CompilerGenerated]
		set
		{
			X1niRjGiGCo = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<GraphicsStyle>> LineStyles
	{
		[CompilerGenerated]
		get
		{
			return LNWiRNQDO39;
		}
		[CompilerGenerated]
		set
		{
			LNWiRNQDO39 = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<FamilySymbol>> DetailFamilies
	{
		[CompilerGenerated]
		get
		{
			return qrCiRcXGZmP;
		}
		[CompilerGenerated]
		set
		{
			qrCiRcXGZmP = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<SpotDimensionType>> SpotElevationTypes
	{
		[CompilerGenerated]
		get
		{
			return KVUiRTKblrg;
		}
		[CompilerGenerated]
		set
		{
			KVUiRTKblrg = value;
		}
	}

	public ObservableCollection<ElementDisplayItem<Element>> BendingDetailTypes
	{
		[CompilerGenerated]
		get
		{
			return XXbiR3SICTN;
		}
		[CompilerGenerated]
		set
		{
			XXbiR3SICTN = value;
		}
	}

	public ObservableCollection<string> FoundationTypeNames
	{
		[CompilerGenerated]
		get
		{
			return cYeiRZ13OpK;
		}
		[CompilerGenerated]
		set
		{
			cYeiRZ13OpK = value;
		}
	}

	public ElementDisplayItem<Element> SelectedBdType
	{
		get
		{
			return ra0iRPvUYEv;
		}
		set
		{
			ra0iRPvUYEv = value;
			OnPropertyChanged("SelectedBdType");
			if (value != null)
			{
				lsSiPIZD4js.SelectedBdTypeName = value.DisplayName;
			}
		}
	}

	public double PlanBdOffsetFromEdgeMm
	{
		get
		{
			return lsSiPIZD4js.PlanBdOffsetFromEdgeMm;
		}
		set
		{
			lsSiPIZD4js.PlanBdOffsetFromEdgeMm = Math.Max(0.0, value);
			OnPropertyChanged("PlanBdOffsetFromEdgeMm");
			Wp8iT9cnBdu();
		}
	}

	public string SelectedFoundationTypeName
	{
		get
		{
			return qfjiRRu5cFS;
		}
		set
		{
			qfjiRRu5cFS = value;
			OnPropertyChanged("SelectedFoundationTypeName");
			lsSiPIZD4js.SelectedFoundationTypeName = value;
		}
	}

	public ElementDisplayItem<DimensionType> SelectedDimensionType
	{
		get
		{
			return Q9tiRJMXetN;
		}
		set
		{
			Q9tiRJMXetN = value;
			OnPropertyChanged("SelectedDimensionType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedMainTagType
	{
		get
		{
			return gbsiRDr7h9r;
		}
		set
		{
			gbsiRDr7h9r = value;
			OnPropertyChanged("SelectedMainTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedSideTagType
	{
		get
		{
			return jb8iRbUsJmK;
		}
		set
		{
			jb8iRbUsJmK = value;
			OnPropertyChanged("SelectedSideTagType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedVerticalTagType
	{
		get
		{
			return iixiRvQd6Z9;
		}
		set
		{
			iixiRvQd6Z9 = value;
			OnPropertyChanged("SelectedVerticalTagType");
		}
	}

	public ElementDisplayItem<SpotDimensionType> SelectedSpotElevationType
	{
		get
		{
			return evMiRBESa6h;
		}
		set
		{
			evMiRBESa6h = value;
			OnPropertyChanged("SelectedSpotElevationType");
		}
	}

	public ElementDisplayItem<FamilySymbol> SelectedBreakLineFamily
	{
		get
		{
			return RWciRGRh6dF;
		}
		set
		{
			RWciRGRh6dF = value;
			OnPropertyChanged("SelectedBreakLineFamily");
		}
	}

	public bool IsCreateDimHeight
	{
		get
		{
			return lsSiPIZD4js.IsCreateDimHeight;
		}
		set
		{
			lsSiPIZD4js.IsCreateDimHeight = value;
			OnPropertyChanged("IsCreateDimHeight");
		}
	}

	public bool IsCreateDimBottom
	{
		get
		{
			return lsSiPIZD4js.IsCreateDimBottom;
		}
		set
		{
			lsSiPIZD4js.IsCreateDimBottom = value;
			OnPropertyChanged("IsCreateDimBottom");
		}
	}

	public double DimOffsetHeight
	{
		get
		{
			return lsSiPIZD4js.DimOffsetHeight;
		}
		set
		{
			lsSiPIZD4js.DimOffsetHeight = value;
			OnPropertyChanged("DimOffsetHeight");
		}
	}

	public double DimOffsetBottom
	{
		get
		{
			return lsSiPIZD4js.DimOffsetBottom;
		}
		set
		{
			lsSiPIZD4js.DimOffsetBottom = value;
			OnPropertyChanged("DimOffsetBottom");
		}
	}

	public bool IsCreateSpotElevation
	{
		get
		{
			return lsSiPIZD4js.IsCreateSpotElevation;
		}
		set
		{
			lsSiPIZD4js.IsCreateSpotElevation = value;
			OnPropertyChanged("IsCreateSpotElevation");
		}
	}

	public double ElevationOffsetX
	{
		get
		{
			return lsSiPIZD4js.ElevationOffsetX;
		}
		set
		{
			lsSiPIZD4js.ElevationOffsetX = value;
			OnPropertyChanged("ElevationOffsetX");
		}
	}

	public bool IsTagTopRebar
	{
		get
		{
			return lsSiPIZD4js.IsTagTopRebar;
		}
		set
		{
			lsSiPIZD4js.IsTagTopRebar = value;
			OnPropertyChanged("IsTagTopRebar");
		}
	}

	public bool IsTagBottomRebar
	{
		get
		{
			return lsSiPIZD4js.IsTagBottomRebar;
		}
		set
		{
			lsSiPIZD4js.IsTagBottomRebar = value;
			OnPropertyChanged("IsTagBottomRebar");
		}
	}

	public bool IsTagSideRebar
	{
		get
		{
			return lsSiPIZD4js.IsTagSideRebar;
		}
		set
		{
			lsSiPIZD4js.IsTagSideRebar = value;
			OnPropertyChanged("IsTagSideRebar");
		}
	}

	public bool IsTagVerticalRebar
	{
		get
		{
			return lsSiPIZD4js.IsTagVerticalRebar;
		}
		set
		{
			lsSiPIZD4js.IsTagVerticalRebar = value;
			OnPropertyChanged("IsTagVerticalRebar");
		}
	}

	public double TagOffsetX
	{
		get
		{
			return lsSiPIZD4js.TagOffsetX;
		}
		set
		{
			lsSiPIZD4js.TagOffsetX = value;
			OnPropertyChanged("TagOffsetX");
		}
	}

	public double TagStepY
	{
		get
		{
			return lsSiPIZD4js.TagStepY;
		}
		set
		{
			lsSiPIZD4js.TagStepY = value;
			OnPropertyChanged("TagStepY");
		}
	}

	public double TagTopParallelOffsetY
	{
		get
		{
			return lsSiPIZD4js.TagTopParallelOffsetY;
		}
		set
		{
			lsSiPIZD4js.TagTopParallelOffsetY = value;
			OnPropertyChanged("TagTopParallelOffsetY");
		}
	}

	public double TagTopDotOffsetY
	{
		get
		{
			return lsSiPIZD4js.TagTopDotOffsetY;
		}
		set
		{
			lsSiPIZD4js.TagTopDotOffsetY = value;
			OnPropertyChanged("TagTopDotOffsetY");
		}
	}

	public double TagBotParallelOffsetY
	{
		get
		{
			return lsSiPIZD4js.TagBotParallelOffsetY;
		}
		set
		{
			lsSiPIZD4js.TagBotParallelOffsetY = value;
			OnPropertyChanged("TagBotParallelOffsetY");
		}
	}

	public double TagBotDotOffsetY
	{
		get
		{
			return lsSiPIZD4js.TagBotDotOffsetY;
		}
		set
		{
			lsSiPIZD4js.TagBotDotOffsetY = value;
			OnPropertyChanged("TagBotDotOffsetY");
		}
	}

	public double TagSideOffsetY
	{
		get
		{
			return lsSiPIZD4js.TagSideOffsetY;
		}
		set
		{
			lsSiPIZD4js.TagSideOffsetY = value;
			OnPropertyChanged("TagSideOffsetY");
		}
	}

	public double TagVerticalOffsetY
	{
		get
		{
			return lsSiPIZD4js.TagVerticalOffsetY;
		}
		set
		{
			lsSiPIZD4js.TagVerticalOffsetY = value;
			OnPropertyChanged("TagVerticalOffsetY");
		}
	}

	public double TagVerticalOffsetX
	{
		get
		{
			return lsSiPIZD4js.TagVerticalOffsetX;
		}
		set
		{
			lsSiPIZD4js.TagVerticalOffsetX = value;
			OnPropertyChanged("TagVerticalOffsetX");
		}
	}

	public string TopLayerComment
	{
		get
		{
			return lsSiPIZD4js.TopLayerComment;
		}
		set
		{
			lsSiPIZD4js.TopLayerComment = value;
			OnPropertyChanged("TopLayerComment");
		}
	}

	public string BottomLayerComment
	{
		get
		{
			return lsSiPIZD4js.BottomLayerComment;
		}
		set
		{
			lsSiPIZD4js.BottomLayerComment = value;
			OnPropertyChanged("BottomLayerComment");
		}
	}

	public string SideHorizontalLayerComment
	{
		get
		{
			return lsSiPIZD4js.SideHorizontalLayerComment;
		}
		set
		{
			lsSiPIZD4js.SideHorizontalLayerComment = value;
			OnPropertyChanged("SideHorizontalLayerComment");
		}
	}

	public string SideVerticalLayerComment
	{
		get
		{
			return lsSiPIZD4js.SideVerticalLayerComment;
		}
		set
		{
			lsSiPIZD4js.SideVerticalLayerComment = value;
			OnPropertyChanged("SideVerticalLayerComment");
		}
	}

	public string ConstructionLayerComment
	{
		get
		{
			return lsSiPIZD4js.ConstructionLayerComment;
		}
		set
		{
			lsSiPIZD4js.ConstructionLayerComment = value;
			OnPropertyChanged("ConstructionLayerComment");
		}
	}

	public bool IsCreateBreakLine
	{
		get
		{
			return lsSiPIZD4js.IsCreateBreakLine;
		}
		set
		{
			lsSiPIZD4js.IsCreateBreakLine = value;
			OnPropertyChanged("IsCreateBreakLine");
		}
	}

	public double BreakLineColumnOffset
	{
		get
		{
			return lsSiPIZD4js.BreakLineColumnOffset;
		}
		set
		{
			lsSiPIZD4js.BreakLineColumnOffset = value;
			OnPropertyChanged("BreakLineColumnOffset");
		}
	}

	public double BreakLineBeamOffset
	{
		get
		{
			return lsSiPIZD4js.BreakLineBeamOffset;
		}
		set
		{
			lsSiPIZD4js.BreakLineBeamOffset = value;
			OnPropertyChanged("BreakLineBeamOffset");
		}
	}

	public bool CleanupTags
	{
		get
		{
			return lsSiPIZD4js.CleanupTags;
		}
		set
		{
			lsSiPIZD4js.CleanupTags = value;
			OnPropertyChanged("CleanupTags");
		}
	}

	public bool CleanupDimensions
	{
		get
		{
			return lsSiPIZD4js.CleanupDimensions;
		}
		set
		{
			lsSiPIZD4js.CleanupDimensions = value;
			OnPropertyChanged("CleanupDimensions");
		}
	}

	public bool CleanupDetailLines
	{
		get
		{
			return lsSiPIZD4js.CleanupDetailLines;
		}
		set
		{
			lsSiPIZD4js.CleanupDetailLines = value;
			OnPropertyChanged("CleanupDetailLines");
		}
	}

	public bool CleanupDetailComponents
	{
		get
		{
			return lsSiPIZD4js.CleanupDetailComponents;
		}
		set
		{
			lsSiPIZD4js.CleanupDetailComponents = value;
			OnPropertyChanged("CleanupDetailComponents");
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return y6jiRhUEI99;
		}
		[CompilerGenerated]
		set
		{
			y6jiRhUEI99 = value;
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return ohYiRQaUeqv;
		}
		set
		{
			if (!(ohYiRQaUeqv != value))
			{
				return;
			}
			ohYiRQaUeqv = value;
			OnPropertyChanged("SelectedConfigItem");
			if (!string.IsNullOrEmpty(value))
			{
				SelectedConfigName = value;
				if (!LQBiRwmKFtj && File.Exists(BiGiT2adKrA(value)))
				{
					ljxiTqFDllb();
				}
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return GIniR6gnjVy;
		}
		set
		{
			string text = value ?? string.Empty;
			if (!(GIniR6gnjVy == text))
			{
				GIniR6gnjVy = text;
				OnPropertyChanged("SelectedConfigName");
				if (ohYiRQaUeqv != null && !string.Equals(ohYiRQaUeqv, text, StringComparison.Ordinal))
				{
					ohYiRQaUeqv = null;
					OnPropertyChanged("SelectedConfigItem");
				}
			}
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return bZDiRrD6smQ;
		}
		set
		{
			bZDiRrD6smQ = value;
			OnPropertyChanged("ConfigFolderPath");
		}
	}

	public ObservableCollection<MongDonTitleBlockOption> AvailableRevitTitleBlocks
	{
		[CompilerGenerated]
		get
		{
			return Ld2iRX3fZWA;
		}
	}

	public MongDonTitleBlockOption SelectedRevitTitleBlock
	{
		get
		{
			return XUpiR0P7ZIi;
		}
		set
		{
			XUpiR0P7ZIi = value;
			OnPropertyChanged("SelectedRevitTitleBlock");
		}
	}

	public ObservableCollection<MongDonSheetOption> AvailableSheets
	{
		[CompilerGenerated]
		get
		{
			return jM5iR2fQMF0;
		}
	}

	public MongDonSheetOption SelectedTargetSheet
	{
		get
		{
			return OgZiRfb76Ob;
		}
		set
		{
			OgZiRfb76Ob = value;
			OnPropertyChanged("SelectedTargetSheet");
		}
	}

	public ObservableCollection<MongDonViewFamilyTypeOption> AvailableRevitPlanFamilyTypes
	{
		[CompilerGenerated]
		get
		{
			return E78iRIOkEtn;
		}
	}

	public MongDonViewFamilyTypeOption SelectedRevitPlanFamilyType
	{
		get
		{
			return fR3iRyANaUA;
		}
		set
		{
			fR3iRyANaUA = value;
			OnPropertyChanged("SelectedRevitPlanFamilyType");
		}
	}

	public ObservableCollection<MongDonViewFamilyTypeOption> AvailableRevitSectionFamilyTypes
	{
		[CompilerGenerated]
		get
		{
			return YEeiRSOsvfY;
		}
	}

	public MongDonViewFamilyTypeOption SelectedRevitSectionFamilyType
	{
		get
		{
			return ksWiRWGGFm0;
		}
		set
		{
			ksWiRWGGFm0 = value;
			OnPropertyChanged("SelectedRevitSectionFamilyType");
		}
	}

	public MongDonViewFamilyTypeOption SelectedRevitColumnSectionFamilyType
	{
		get
		{
			return oAeiR8NF27y;
		}
		set
		{
			oAeiR8NF27y = value;
			McnMongDonSettings mcnMongDonSettings;
			object obj;
			if (lsSiPIZD4js != null)
			{
				mcnMongDonSettings = lsSiPIZD4js;
				if (value != null)
				{
					obj = value.DisplayName;
					if (obj != null)
					{
						goto IL_0021;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_0021;
			}
			goto IL_0031;
			IL_0021:
			mcnMongDonSettings.SelectedRevitColumnSectionFamilyTypeName = (string)obj;
			goto IL_0031;
			IL_0031:
			OnPropertyChanged("SelectedRevitColumnSectionFamilyType");
		}
	}

	public ObservableCollection<MongDonViewTemplateOption> AvailableDraftingViewTemplates
	{
		[CompilerGenerated]
		get
		{
			return TOTiR5i6SjU;
		}
	}

	public MongDonViewTemplateOption SelectedDraftingViewTemplate
	{
		get
		{
			return DipiRutSMCb;
		}
		set
		{
			DipiRutSMCb = value;
			OnPropertyChanged("SelectedDraftingViewTemplate");
		}
	}

	public ObservableCollection<MongDonViewTemplateOption> AvailableRevitPlanViewTemplates
	{
		[CompilerGenerated]
		get
		{
			return tXOiR1fONKI;
		}
	}

	public MongDonViewTemplateOption SelectedRevitPlanViewTemplate
	{
		get
		{
			return evsiR7E9krh;
		}
		set
		{
			evsiR7E9krh = value;
			OnPropertyChanged("SelectedRevitPlanViewTemplate");
		}
	}

	public ObservableCollection<MongDonViewTemplateOption> AvailableRevitSectionViewTemplates
	{
		[CompilerGenerated]
		get
		{
			return yUKiROhJX8g;
		}
	}

	public MongDonViewTemplateOption SelectedRevitSectionViewTemplate
	{
		get
		{
			return KC9iRqafREJ;
		}
		set
		{
			KC9iRqafREJ = value;
			OnPropertyChanged("SelectedRevitSectionViewTemplate");
			try
			{
				if (OqKiPfT1STM == null || value == null || !(value.ViewId != null) || !(value.ViewId != ElementId.InvalidElementId) || !(OqKiPfT1STM.GetElement(value.ViewId) is Autodesk.Revit.DB.View view))
				{
					return;
				}
				if (view.ViewType != ViewType.Detail || (ksWiRWGGFm0 != null && ksWiRWGGFm0.ViewFamily == ViewFamily.Detail))
				{
					if (view.ViewType == ViewType.Section && (ksWiRWGGFm0 == null || ksWiRWGGFm0.ViewFamily != ViewFamily.Section))
					{
						MongDonViewFamilyTypeOption mongDonViewFamilyTypeOption2 = AvailableRevitSectionFamilyTypes.FirstOrDefault((MongDonViewFamilyTypeOption x) => x.ViewFamily == ViewFamily.Section);
						if (mongDonViewFamilyTypeOption2 != null)
						{
							SelectedRevitSectionFamilyType = mongDonViewFamilyTypeOption2;
						}
					}
				}
				else
				{
					MongDonViewFamilyTypeOption mongDonViewFamilyTypeOption3 = AvailableRevitSectionFamilyTypes.FirstOrDefault((MongDonViewFamilyTypeOption x) => x.ViewFamily == ViewFamily.Detail);
					if (mongDonViewFamilyTypeOption3 != null)
					{
						SelectedRevitSectionFamilyType = mongDonViewFamilyTypeOption3;
					}
				}
			}
			catch
			{
			}
		}
	}

	public MongDonViewTemplateOption SelectedRevitColumnSectionViewTemplate
	{
		get
		{
			return AVliRgUpFoY;
		}
		set
		{
			AVliRgUpFoY = value;
			if (lsSiPIZD4js == null)
			{
				goto IL_0012;
			}
			McnMongDonSettings mcnMongDonSettings = lsSiPIZD4js;
			object obj;
			if (value == null)
			{
				obj = null;
			}
			else
			{
				obj = value.Name;
				if (obj != null)
				{
					goto IL_014e;
				}
			}
			obj = "<Không áp dụng>";
			goto IL_014e;
			IL_014e:
			mcnMongDonSettings.SelectedRevitColumnSectionViewTemplateName = (string)obj;
			goto IL_0012;
			IL_0012:
			OnPropertyChanged("SelectedRevitColumnSectionViewTemplate");
			try
			{
				if (OqKiPfT1STM == null || value == null || !(value.ViewId != null) || !(value.ViewId != ElementId.InvalidElementId) || !(OqKiPfT1STM.GetElement(value.ViewId) is Autodesk.Revit.DB.View view))
				{
					return;
				}
				if (view.ViewType != ViewType.Detail || (oAeiR8NF27y != null && oAeiR8NF27y.ViewFamily == ViewFamily.Detail))
				{
					if (view.ViewType == ViewType.Section && (oAeiR8NF27y == null || oAeiR8NF27y.ViewFamily != ViewFamily.Section))
					{
						MongDonViewFamilyTypeOption mongDonViewFamilyTypeOption2 = AvailableRevitSectionFamilyTypes.FirstOrDefault((MongDonViewFamilyTypeOption x) => x.ViewFamily == ViewFamily.Section);
						if (mongDonViewFamilyTypeOption2 != null)
						{
							SelectedRevitColumnSectionFamilyType = mongDonViewFamilyTypeOption2;
						}
					}
				}
				else
				{
					MongDonViewFamilyTypeOption mongDonViewFamilyTypeOption3 = AvailableRevitSectionFamilyTypes.FirstOrDefault((MongDonViewFamilyTypeOption x) => x.ViewFamily == ViewFamily.Detail);
					if (mongDonViewFamilyTypeOption3 != null)
					{
						SelectedRevitColumnSectionFamilyType = mongDonViewFamilyTypeOption3;
					}
				}
			}
			catch
			{
			}
		}
	}

	public bool IsExportAllFootings
	{
		get
		{
			return Y7DiRaEt4KW;
		}
		set
		{
			Y7DiRaEt4KW = value;
			OnPropertyChanged("IsExportAllFootings");
		}
	}

	public bool IsDrawingWorkspaceMode
	{
		get
		{
			return !jeDiR41KnQ8;
		}
		set
		{
			if (jeDiR41KnQ8 != !value)
			{
				jeDiR41KnQ8 = !value;
				OnPropertyChanged("IsDrawingWorkspaceMode");
				OnPropertyChanged("IsScheduleWorkspaceMode");
				if (!jeDiR41KnQ8)
				{
					Wp8iT9cnBdu();
				}
			}
		}
	}

	public bool IsScheduleWorkspaceMode
	{
		get
		{
			return jeDiR41KnQ8;
		}
		set
		{
			if (jeDiR41KnQ8 != value)
			{
				jeDiR41KnQ8 = value;
				OnPropertyChanged("IsDrawingWorkspaceMode");
				OnPropertyChanged("IsScheduleWorkspaceMode");
				if (jeDiR41KnQ8)
				{
					lbri3V6HJ76(bool_5: false);
				}
			}
		}
	}

	public RebarScheduleViewModel MongDonScheduleManagerVM
	{
		get
		{
			if (hvRiRo8biIg == null)
			{
				c59iTdrJMDo();
			}
			return hvRiRo8biIg;
		}
	}

	public ICommand ExportRevitSheetCommand
	{
		[CompilerGenerated]
		get
		{
			return C34iRAIbsca;
		}
		[CompilerGenerated]
		private set
		{
			C34iRAIbsca = value;
		}
	}

	public ICommand ExportFootingDraftingSheetCommand
	{
		[CompilerGenerated]
		get
		{
			return u7wiRFd7rk3;
		}
		[CompilerGenerated]
		private set
		{
			u7wiRFd7rk3 = value;
		}
	}

	public ICommand ExportAllFootingsDraftingSheetCommand
	{
		[CompilerGenerated]
		get
		{
			return EFviRY46hQN;
		}
		[CompilerGenerated]
		private set
		{
			EFviRY46hQN = value;
		}
	}

	public ICommand UpdateDrawingsAndScheduleCommand
	{
		[CompilerGenerated]
		get
		{
			return rbgiRdIp5sQ;
		}
		[CompilerGenerated]
		private set
		{
			rbgiRdIp5sQ = value;
		}
	}

	public event Action SceneChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = uNTiP8M3AYk;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref uNTiP8M3AYk, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = uNTiP8M3AYk;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref uNTiP8M3AYk, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public McnMongDonViewModel(UIDocument uidocument_1)
	{
		fkQiP2ifK3B = uidocument_1;
		OqKiPfT1STM = uidocument_1.Document;
		c0SiTfEmG1X();
		CqWiTOex2Eu();
		dgWi3HhAW8V();
		YWMiTIJdeZ5();
		ljxiTqFDllb();
		DO1iPSos4rA = new McnMongDonHandler(this);
		SKkiPWxqF2B = ExternalEvent.Create(DO1iPSos4rA);
		TsEiTeA7DDV();
		cAVi3sdaVFn();
		trGiTmeZfna();
		Wp8iT9cnBdu();
	}

	private void TsEiTeA7DDV()
	{
		ExecuteCommand = new RelayCommand(xwviTEtPOOG);
		CloseCommand = new RelayCommand(Close);
		SaveSettingsCommand = new RelayCommand(jAKiTK3xvpB);
		AddConfigCommand = new RelayCommand(SkeiTWhKYIB);
		DeleteConfigCommand = new RelayCommand(byjiT846lQI);
		ImportConfigCommand = new RelayCommand(J4fiT5Imelv);
		ExportConfigCommand = new RelayCommand(K4tiTu74lB1);
		MoveUpCommand = new RelayCommand(POiiT1WKXBU);
		MoveDownCommand = new RelayCommand(hMHiT7dxKtT);
		ScanViewCommand = new RelayCommand(v0BiTo2LKVW);
		PickFootingsOnPlanCommand = new RelayCommand((object object_3) =>
		{
			DO1iPSos4rA.Request = McnMongDonRequestId.PickFootingsOnPlan;
			SKkiPWxqF2B.Raise();
		});
		Generate3DRebarCommand = new RelayCommand((object object_3) =>
		{
			jAKiTK3xvpB(null);
			DO1iPSos4rA.Request = McnMongDonRequestId.Generate3DRebar;
			SKkiPWxqF2B.Raise();
		});
		ExportDraftingViewCommand = new RelayCommand((object object_3) =>
		{
			jAKiTK3xvpB(null);
			DO1iPSos4rA.Request = McnMongDonRequestId.ExportDraftingView;
			SKkiPWxqF2B.Raise();
		});
		ExportAutoCadCommand = new RelayCommand((object object_3) =>
		{
			jAKiTK3xvpB(null);
			MongDonCadExporter.xeXiBwCFlFU(SelectedFootingGroup, lsSiPIZD4js, PreviewMode);
			MongDonFootingItem selectedFootingGroup = SelectedFootingGroup;
			object obj;
			if (selectedFootingGroup != null)
			{
				obj = selectedFootingGroup.Mark;
				if (obj != null)
				{
					goto IL_0043;
				}
			}
			else
			{
				obj = null;
			}
			obj = "MĐ-1";
			goto IL_0043;
			IL_0043:
			StatusMessage = "Đã xuất bản vẽ " + (string?)obj + " sang AutoCAD.";
		});
		CenterSectionCutCommand = new RelayCommand((object object_3) =>
		{
			SectionCutOffsetMm = 0.0;
		});
		FlipSectionDirectionCommand = new RelayCommand((object object_3) =>
		{
			FlipSectionDirection = !FlipSectionDirection;
		});
		CenterSection22CutCommand = new RelayCommand((object object_3) =>
		{
			Section22CutOffsetMm = 0.0;
		});
		FlipSection22DirectionCommand = new RelayCommand((object object_3) =>
		{
			FlipSection22Direction = !FlipSection22Direction;
		});
		SetPreviewAllCommand = new RelayCommand((object object_3) =>
		{
			PreviewModeIndex = 0;
		});
		SetPreviewPlanCommand = new RelayCommand((object object_3) =>
		{
			PreviewModeIndex = 1;
		});
		SetPreviewSectionCommand = new RelayCommand((object object_3) =>
		{
			PreviewModeIndex = 2;
		});
		SetPreviewScheduleCommand = new RelayCommand((object object_3) =>
		{
			PreviewModeIndex = 3;
		});
		SetConcentricFootingCommand = new RelayCommand((object object_3) =>
		{
			if (SelectedFootingGroup != null)
			{
				SelectedFootingGroup.ColOffsetXMm = 0.0;
				SelectedFootingGroup.ColOffsetYMm = 0.0;
			}
		});
		SetEdgeEccentricFootingCommand = new RelayCommand((object object_3) =>
		{
			if (SelectedFootingGroup != null)
			{
				double value = Math.Max(0.0, (SelectedFootingGroup.WidthB - SelectedFootingGroup.ColumnWidthBc) * 0.5);
				SelectedFootingGroup.ColOffsetXMm = Math.Round(value, 0);
				SelectedFootingGroup.ColOffsetYMm = 0.0;
			}
		});
		SetCornerEccentricFootingCommand = new RelayCommand((object object_3) =>
		{
			if (SelectedFootingGroup != null)
			{
				double value = Math.Max(0.0, (SelectedFootingGroup.WidthB - SelectedFootingGroup.ColumnWidthBc) * 0.5);
				double value2 = Math.Max(0.0, (SelectedFootingGroup.LengthL - SelectedFootingGroup.ColumnLengthHc) * 0.5);
				SelectedFootingGroup.ColOffsetXMm = 0.0 - Math.Round(value, 0);
				SelectedFootingGroup.ColOffsetYMm = 0.0 - Math.Round(value2, 0);
			}
		});
	}

	private void SLciTlXFfPH(object sender, PropertyChangedEventArgs e)
	{
		t0LiTMIU1H0();
		Wp8iT9cnBdu();
	}

	private void t0LiTMIU1H0()
	{
		if (NVdiR9wx9rd != null && lsSiPIZD4js != null)
		{
			lsSiPIZD4js.BottomXDia = ((MongDonFootingItem)NVdiR9wx9rd).BottomXDia;
			lsSiPIZD4js.BottomXSpacing = ((MongDonFootingItem)NVdiR9wx9rd).BottomXSpacing;
			lsSiPIZD4js.BottomXHookMm = ((MongDonFootingItem)NVdiR9wx9rd).BottomXHookMm;
			lsSiPIZD4js.BottomYDia = ((MongDonFootingItem)NVdiR9wx9rd).BottomYDia;
			lsSiPIZD4js.BottomYSpacing = ((MongDonFootingItem)NVdiR9wx9rd).BottomYSpacing;
			lsSiPIZD4js.BottomYHookMm = ((MongDonFootingItem)NVdiR9wx9rd).BottomYHookMm;
			lsSiPIZD4js.ColBarsCountB = ((MongDonFootingItem)NVdiR9wx9rd).ColBarsCountB;
			lsSiPIZD4js.ColBarsCountH = ((MongDonFootingItem)NVdiR9wx9rd).ColBarsCountH;
			lsSiPIZD4js.ColBarCount = ((MongDonFootingItem)NVdiR9wx9rd).ColBarCount;
			lsSiPIZD4js.ColBarDia = ((MongDonFootingItem)NVdiR9wx9rd).ColBarDia;
			lsSiPIZD4js.ColHookLengthMm = ((MongDonFootingItem)NVdiR9wx9rd).ColHookLengthMm;
			lsSiPIZD4js.IsStaggeredColStarter = ((MongDonFootingItem)NVdiR9wx9rd).IsStaggeredColStarter;
			lsSiPIZD4js.ColLapFactorD = ((MongDonFootingItem)NVdiR9wx9rd).ColLapFactorD;
			lsSiPIZD4js.ColStirrupDia = ((MongDonFootingItem)NVdiR9wx9rd).ColStirrupDia;
			lsSiPIZD4js.ColStirrupSpacing = ((MongDonFootingItem)NVdiR9wx9rd).ColStirrupSpacing;
			lsSiPIZD4js.CoverMm = ((MongDonFootingItem)NVdiR9wx9rd).CoverMm;
			lsSiPIZD4js.LeanConcreteOffsetMm = ((MongDonFootingItem)NVdiR9wx9rd).LeanConcreteOffsetMm;
			lsSiPIZD4js.LeanConcreteThickMm = ((MongDonFootingItem)NVdiR9wx9rd).LeanConcreteThickMm;
			lsSiPIZD4js.BaseRectH1Mm = ((MongDonFootingItem)NVdiR9wx9rd).BaseRectH1;
			lsSiPIZD4js.ChamferH2Mm = ((MongDonFootingItem)NVdiR9wx9rd).ChamferH2;
			lsSiPIZD4js.NeckStepOffsetMm = ((MongDonFootingItem)NVdiR9wx9rd).NeckStepOffsetMm;
			lsSiPIZD4js.NeckHeightMm = ((MongDonFootingItem)NVdiR9wx9rd).NeckHeightMm;
			lsSiPIZD4js.ColOffsetXMm = ((MongDonFootingItem)NVdiR9wx9rd).ColOffsetXMm;
			lsSiPIZD4js.ColOffsetYMm = ((MongDonFootingItem)NVdiR9wx9rd).ColOffsetYMm;
			lsSiPIZD4js.GroundBeamName = ((MongDonFootingItem)NVdiR9wx9rd).GroundBeamName;
			lsSiPIZD4js.GroundBeamSizeText = ((MongDonFootingItem)NVdiR9wx9rd).GroundBeamSizeText;
			lsSiPIZD4js.GroundBeamBelowGradeMm = ((MongDonFootingItem)NVdiR9wx9rd).GroundBeamBelowGradeMm;
			lsSiPIZD4js.GroundBeamAboveGradeMm = ((MongDonFootingItem)NVdiR9wx9rd).GroundBeamAboveGradeMm;
			lsSiPIZD4js.ColumnStubHeightMm = ((MongDonFootingItem)NVdiR9wx9rd).ColumnStubHeightMm;
			lsSiPIZD4js.ColumnSectionAACutOffsetMm = ((MongDonFootingItem)NVdiR9wx9rd).ColumnSectionAACutOffsetMm;
			lsSiPIZD4js.Section11FarClipMm = ((MongDonFootingItem)NVdiR9wx9rd).Section11FarClipMm;
			lsSiPIZD4js.Section22FarClipMm = ((MongDonFootingItem)NVdiR9wx9rd).Section22FarClipMm;
			if (!string.IsNullOrWhiteSpace(((MongDonFootingItem)NVdiR9wx9rd).ElevationZeroText))
			{
				lsSiPIZD4js.ElevationZeroText = ((MongDonFootingItem)NVdiR9wx9rd).ElevationZeroText;
			}
			if (!string.IsNullOrWhiteSpace(((MongDonFootingItem)NVdiR9wx9rd).ElevationGroundText))
			{
				lsSiPIZD4js.ElevationGroundText = ((MongDonFootingItem)NVdiR9wx9rd).ElevationGroundText;
			}
			if (!string.IsNullOrWhiteSpace(((MongDonFootingItem)NVdiR9wx9rd).ElevationNeckTopText))
			{
				lsSiPIZD4js.ElevationNeckTopText = ((MongDonFootingItem)NVdiR9wx9rd).ElevationNeckTopText;
			}
			if (!string.IsNullOrWhiteSpace(((MongDonFootingItem)NVdiR9wx9rd).ElevationFootingBottomText))
			{
				lsSiPIZD4js.ElevationFootingBottomText = ((MongDonFootingItem)NVdiR9wx9rd).ElevationFootingBottomText;
			}
			OnPropertyChanged("ElevationZeroText");
			OnPropertyChanged("ElevationGroundText");
			OnPropertyChanged("ElevationNeckTopText");
			OnPropertyChanged("ElevationFootingBottomText");
			OnPropertyChanged("ColumnSectionAACutOffsetMm");
			OnPropertyChanged("Section11FarClipMm");
			OnPropertyChanged("Section22FarClipMm");
		}
	}

	public void Wp8iT9cnBdu()
	{
		if (!tboiPyVTSV6)
		{
			MongDonFootingItem xwYPZQiD5fNymeTr36tG_ = SelectedFootingGroup ?? uL9iTxXrmFW();
			CurrentScene = MongDonDraftSceneBuilder.EELivTtCkqK(xwYPZQiD5fNymeTr36tG_, lsSiPIZD4js, PreviewMode);
			uNTiP8M3AYk?.Invoke();
		}
	}

	private MongDonFootingItem uL9iTxXrmFW()
	{
		MongDonFootingItem mongDonFootingItem2 = new MongDonFootingItem
		{
			Mark = "MĐ-1",
			TypeName = "MĐ-1 (1200x1200x500)",
			Count = 8,
			WidthB = 1200.0,
			LengthL = 1200.0,
			BaseRectH1 = (lsSiPIZD4js?.BaseRectH1Mm ?? 250.0),
			ChamferH2 = (lsSiPIZD4js?.ChamferH2Mm ?? 250.0),
			ColumnWidthBc = 220.0,
			ColumnLengthHc = 220.0,
			ColOffsetXMm = (lsSiPIZD4js?.ColOffsetXMm ?? 0.0),
			ColOffsetYMm = (lsSiPIZD4js?.ColOffsetYMm ?? 0.0),
			NeckStepOffsetMm = (lsSiPIZD4js?.NeckStepOffsetMm ?? 50.0),
			NeckHeightMm = (lsSiPIZD4js?.NeckHeightMm ?? 550.0)
		};
		McnMongDonSettings mcnMongDonSettings = lsSiPIZD4js;
		object obj;
		if (mcnMongDonSettings != null)
		{
			obj = mcnMongDonSettings.GroundBeamName;
			if (obj != null)
			{
				goto IL_0115;
			}
		}
		else
		{
			obj = null;
		}
		obj = "GC-1";
		goto IL_0115;
		IL_0368:
		object obj2;
		mongDonFootingItem2.ColStirrupDia = (string)obj2;
		mongDonFootingItem2.ColStirrupSpacing = lsSiPIZD4js?.ColStirrupSpacing ?? 150.0;
		McnMongDonSettings mcnMongDonSettings2 = lsSiPIZD4js;
		object obj3;
		if (mcnMongDonSettings2 != null)
		{
			obj3 = mcnMongDonSettings2.ElevationZeroText;
			if (obj3 != null)
			{
				goto IL_03a5;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "±0.000";
		goto IL_03a5;
		IL_0278:
		object obj4;
		mongDonFootingItem2.BottomYDia = (string)obj4;
		mongDonFootingItem2.BottomYSpacing = lsSiPIZD4js?.BottomYSpacing ?? 150.0;
		mongDonFootingItem2.BottomYHookMm = lsSiPIZD4js?.BottomYHookMm ?? 150.0;
		mongDonFootingItem2.ColBarsCountB = lsSiPIZD4js?.ColBarsCountB ?? 2;
		mongDonFootingItem2.ColBarsCountH = lsSiPIZD4js?.ColBarsCountH ?? 2;
		mongDonFootingItem2.ColBarCount = lsSiPIZD4js?.ColBarCount ?? 4;
		McnMongDonSettings mcnMongDonSettings3 = lsSiPIZD4js;
		object obj5;
		if (mcnMongDonSettings3 == null)
		{
			obj5 = null;
		}
		else
		{
			obj5 = mcnMongDonSettings3.ColBarDia;
			if (obj5 != null)
			{
				goto IL_0303;
			}
		}
		obj5 = "Ø18";
		goto IL_0303;
		IL_03c0:
		object obj6;
		mongDonFootingItem2.ElevationGroundText = (string)obj6;
		McnMongDonSettings mcnMongDonSettings4 = lsSiPIZD4js;
		object obj7;
		if (mcnMongDonSettings4 == null)
		{
			obj7 = null;
		}
		else
		{
			obj7 = mcnMongDonSettings4.ElevationNeckTopText;
			if (obj7 != null)
			{
				goto IL_03db;
			}
		}
		obj7 = "-1.000";
		goto IL_03db;
		IL_03db:
		mongDonFootingItem2.ElevationNeckTopText = (string)obj7;
		McnMongDonSettings mcnMongDonSettings5 = lsSiPIZD4js;
		object obj8;
		if (mcnMongDonSettings5 == null)
		{
			obj8 = null;
		}
		else
		{
			obj8 = mcnMongDonSettings5.ElevationFootingBottomText;
			if (obj8 != null)
			{
				goto IL_05bc;
			}
		}
		obj8 = "-1.500";
		goto IL_05bc;
		IL_05bc:
		mongDonFootingItem2.ElevationFootingBottomText = (string)obj8;
		mongDonFootingItem2.GridXName = "A";
		mongDonFootingItem2.GridYName = "1";
		return mongDonFootingItem2;
		IL_0303:
		mongDonFootingItem2.ColBarDia = (string)obj5;
		mongDonFootingItem2.ColHookLengthMm = lsSiPIZD4js?.ColHookLengthMm ?? 200.0;
		mongDonFootingItem2.IsStaggeredColStarter = lsSiPIZD4js?.IsStaggeredColStarter ?? true;
		mongDonFootingItem2.ColLapFactorD = lsSiPIZD4js?.ColLapFactorD ?? 40.0;
		McnMongDonSettings mcnMongDonSettings6 = lsSiPIZD4js;
		if (mcnMongDonSettings6 == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = mcnMongDonSettings6.ColStirrupDia;
			if (obj2 != null)
			{
				goto IL_0368;
			}
		}
		obj2 = "Ø6";
		goto IL_0368;
		IL_022a:
		object obj9;
		mongDonFootingItem2.BottomXDia = (string)obj9;
		mongDonFootingItem2.BottomXSpacing = lsSiPIZD4js?.BottomXSpacing ?? 150.0;
		mongDonFootingItem2.BottomXHookMm = lsSiPIZD4js?.BottomXHookMm ?? 150.0;
		McnMongDonSettings mcnMongDonSettings7 = lsSiPIZD4js;
		if (mcnMongDonSettings7 == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = mcnMongDonSettings7.BottomYDia;
			if (obj4 != null)
			{
				goto IL_0278;
			}
		}
		obj4 = "Ø10";
		goto IL_0278;
		IL_0130:
		object obj10;
		mongDonFootingItem2.GroundBeamSizeText = (string)obj10;
		mongDonFootingItem2.GroundBeamBelowGradeMm = lsSiPIZD4js?.GroundBeamBelowGradeMm ?? 250.0;
		mongDonFootingItem2.GroundBeamAboveGradeMm = lsSiPIZD4js?.GroundBeamAboveGradeMm ?? 200.0;
		mongDonFootingItem2.ColumnStubHeightMm = lsSiPIZD4js?.ColumnStubHeightMm ?? 700.0;
		mongDonFootingItem2.ColumnSectionAACutOffsetMm = lsSiPIZD4js?.ColumnSectionAACutOffsetMm ?? 450.0;
		mongDonFootingItem2.Section11FarClipMm = lsSiPIZD4js?.Section11FarClipMm ?? 900.0;
		mongDonFootingItem2.Section22FarClipMm = lsSiPIZD4js?.Section22FarClipMm ?? 900.0;
		mongDonFootingItem2.LeanConcreteOffsetMm = lsSiPIZD4js?.LeanConcreteOffsetMm ?? 100.0;
		mongDonFootingItem2.LeanConcreteThickMm = lsSiPIZD4js?.LeanConcreteThickMm ?? 100.0;
		mongDonFootingItem2.CoverMm = lsSiPIZD4js?.CoverMm ?? 50.0;
		McnMongDonSettings mcnMongDonSettings8 = lsSiPIZD4js;
		if (mcnMongDonSettings8 != null)
		{
			obj9 = mcnMongDonSettings8.BottomXDia;
			if (obj9 != null)
			{
				goto IL_022a;
			}
		}
		else
		{
			obj9 = null;
		}
		obj9 = "Ø10";
		goto IL_022a;
		IL_03a5:
		mongDonFootingItem2.ElevationZeroText = (string)obj3;
		McnMongDonSettings mcnMongDonSettings9 = lsSiPIZD4js;
		if (mcnMongDonSettings9 == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = mcnMongDonSettings9.ElevationGroundText;
			if (obj6 != null)
			{
				goto IL_03c0;
			}
		}
		obj6 = "-0.200";
		goto IL_03c0;
		IL_0115:
		mongDonFootingItem2.GroundBeamName = (string)obj;
		McnMongDonSettings mcnMongDonSettings10 = lsSiPIZD4js;
		if (mcnMongDonSettings10 == null)
		{
			obj10 = null;
		}
		else
		{
			obj10 = mcnMongDonSettings10.GroundBeamSizeText;
			if (obj10 != null)
			{
				goto IL_0130;
			}
		}
		obj10 = "22x22";
		goto IL_0130;
	}

	private void trGiTmeZfna()
	{
		try
		{
			List<Element> list = (from elementId_0 in fkQiP2ifK3B.Selection.GetElementIds()
				select OqKiPfT1STM.GetElement(elementId_0)).Where(f3hiTjxKGho).ToList();
			if (list.Count == 0 && OqKiPfT1STM.ActiveView != null && !(OqKiPfT1STM.ActiveView is ViewDrafting))
			{
				list = new FilteredElementCollector(OqKiPfT1STM, OqKiPfT1STM.ActiveView.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().Where(f3hiTjxKGho)
					.ToList();
			}
			if (list.Count == 0)
			{
				list = new FilteredElementCollector(OqKiPfT1STM).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().Where(f3hiTjxKGho)
					.ToList();
			}
			if (list.Count > 0)
			{
				A4QiTNiIUbP(list);
				return;
			}
		}
		catch
		{
		}
		FootingGroups.Clear();
		MongDonFootingItem mongDonFootingItem2 = uL9iTxXrmFW();
		FootingGroups.Add(mongDonFootingItem2);
		SelectedFootingGroup = mongDonFootingItem2;
	}

	private bool f3hiTjxKGho(Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		if (element_0.Category.Id.bqynAg4Pog4() != -2001300L)
		{
			return false;
		}
		string text;
		object obj;
		if (!(element_0 is Floor))
		{
			text = element_0.Name ?? "";
			Element element = OqKiPfT1STM.GetElement(element_0.GetTypeId());
			if (element == null)
			{
				obj = null;
			}
			else
			{
				obj = element.Name;
				if (obj != null)
				{
					goto IL_007e;
				}
			}
			obj = "";
			goto IL_007e;
		}
		return false;
		IL_007e:
		string text2 = (string)obj;
		string text3 = (text + " " + text2).ToLowerInvariant();
		if (!text3.Contains("cọc") && !text3.Contains("coc") && !text3.Contains("pile") && !text3.Contains("lót") && !text3.Contains("lot"))
		{
			return true;
		}
		return false;
	}

	private void A4QiTNiIUbP(List<Element> list_3, List<Element> list_4 = null, List<Element> list_5 = null)
	{
		if (list_3 == null || list_3.Count == 0)
		{
			return;
		}
		List<Grid> list_6 = new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(Grid)).Cast<Grid>().ToList();
		List<Element> list = new FilteredElementCollector(OqKiPfT1STM).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToList();
		if (list_4 != null && list_4.Count > 0)
		{
			HashSet<long> EsgRBvZS3gg = new HashSet<long>(((IEnumerable<Element>)list_4).Select((Func<Element, long>)((Element c) => c.Id.bqynAg4Pog4())));
			list = list_4.Concat(list.Where((Element c) => !EsgRBvZS3gg.Contains(c.Id.bqynAg4Pog4()))).ToList();
		}
		List<Element> list2 = new FilteredElementCollector(OqKiPfT1STM).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToList();
		if (list_5 != null && list_5.Count > 0)
		{
			HashSet<long> zs4RBGjwvrZ = new HashSet<long>(((IEnumerable<Element>)list_5).Select((Func<Element, long>)((Element b) => b.Id.bqynAg4Pog4())));
			list2 = list_5.Concat(list2.Where((Element b) => !zs4RBGjwvrZ.Contains(b.Id.bqynAg4Pog4()))).ToList();
		}
		List<Level> list_7 = (from Level l in new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		List<IGrouping<string, Element>> list3 = (from g in list_3.GroupBy((Element element_0) =>
			{
				string text = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					return text.Trim();
				}
				string text2 = OqKiPfT1STM.GetElement(element_0.GetTypeId())?.Name;
				return string.IsNullOrWhiteSpace(text2) ? "MĐ-1" : text2.Trim();
			})
			orderby g.Key
			select g).ToList();
		FootingGroups.Clear();
		FoundationTypeNames.Clear();
		foreach (IGrouping<string, Element> item in list3)
		{
			Element element = item.First();
			MongDonFootingItem mongDonFootingItem2 = uL9iTxXrmFW();
			mongDonFootingItem2.Mark = item.Key;
			Element element2 = OqKiPfT1STM.GetElement(element.GetTypeId());
			object obj;
			if (element2 != null)
			{
				obj = element2.Name;
				if (obj != null)
				{
					goto IL_0151;
				}
			}
			else
			{
				obj = null;
			}
			obj = element.Name;
			goto IL_0151;
			IL_0151:
			mongDonFootingItem2.TypeName = (string)obj;
			mongDonFootingItem2.Count = item.Count();
			mongDonFootingItem2.ElementIds = item.Select((Element x) => x.Id).ToList();
			GxUiTT2Jx7W(element, mongDonFootingItem2, list_6, list, list2, list_7);
			CgDiTQ4o9va(element, mongDonFootingItem2);
			FootingGroups.Add(mongDonFootingItem2);
			if (!FoundationTypeNames.Contains(element.Name))
			{
				FoundationTypeNames.Add(element.Name);
			}
		}
		if (FootingGroups.Count > 0)
		{
			tboiPyVTSV6 = true;
			try
			{
				SelectedFootingGroup = FootingGroups[0];
				SelectedFoundationTypeName = FoundationTypeNames.FirstOrDefault();
			}
			finally
			{
				tboiPyVTSV6 = false;
			}
			Wp8iT9cnBdu();
			StatusMessage = $"Đã nhận diện {list_3.Count} móng đơn ({FootingGroups.Count} nhóm Mark - {SelectedFootingGroup?.EccentricityTypeLabel}).";
		}
	}

	public void BpTiTck9Q9g()
	{
		if (OqKiPfT1STM == null || FootingGroups == null || FootingGroups.Count == 0)
		{
			return;
		}
		List<Grid> list_ = new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(Grid)).Cast<Grid>().ToList();
		List<Element> list_2 = new FilteredElementCollector(OqKiPfT1STM).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToList();
		List<Element> list_3 = new FilteredElementCollector(OqKiPfT1STM).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToList();
		List<Level> list_4 = (from Level l in new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		bool flag = tboiPyVTSV6;
		tboiPyVTSV6 = true;
		try
		{
			foreach (MongDonFootingItem footingGroup in FootingGroups)
			{
				if (footingGroup == null)
				{
					continue;
				}
				Element element = null;
				if (footingGroup.ElementIds != null)
				{
					foreach (ElementId elementId in footingGroup.ElementIds)
					{
						if (!(elementId == null) && !(elementId == ElementId.InvalidElementId))
						{
							Element element2 = OqKiPfT1STM.GetElement(elementId);
							if (element2 != null && element2.IsValidObject)
							{
								element = element2;
								break;
							}
						}
					}
				}
				if (element == null)
				{
					continue;
				}
				double columnSectionAACutOffsetMm = footingGroup.ColumnSectionAACutOffsetMm;
				double section11FarClipMm = footingGroup.Section11FarClipMm;
				double section22FarClipMm = footingGroup.Section22FarClipMm;
				string bottomXDia = footingGroup.BottomXDia;
				double bottomXSpacing = footingGroup.BottomXSpacing;
				double bottomXHookMm = footingGroup.BottomXHookMm;
				string bottomYDia = footingGroup.BottomYDia;
				double bottomYSpacing = footingGroup.BottomYSpacing;
				double bottomYHookMm = footingGroup.BottomYHookMm;
				int colBarsCountB = footingGroup.ColBarsCountB;
				int colBarsCountH = footingGroup.ColBarsCountH;
				string colBarDia = footingGroup.ColBarDia;
				double colHookLengthMm = footingGroup.ColHookLengthMm;
				bool isStaggeredColStarter = footingGroup.IsStaggeredColStarter;
				double colLapFactorD = footingGroup.ColLapFactorD;
				string colStirrupDia = footingGroup.ColStirrupDia;
				double colStirrupSpacing = footingGroup.ColStirrupSpacing;
				double coverMm = footingGroup.CoverMm;
				Element element3 = OqKiPfT1STM.GetElement(element.GetTypeId());
				object obj;
				if (element3 == null)
				{
					obj = null;
				}
				else
				{
					obj = element3.Name;
					if (obj != null)
					{
						goto IL_0164;
					}
				}
				obj = element.Name;
				goto IL_0164;
				IL_0164:
				footingGroup.TypeName = (string)obj;
				GxUiTT2Jx7W(element, footingGroup, list_, list_2, list_3, list_4, bool_5: false);
				footingGroup.ColumnSectionAACutOffsetMm = columnSectionAACutOffsetMm;
				footingGroup.Section11FarClipMm = section11FarClipMm;
				footingGroup.Section22FarClipMm = section22FarClipMm;
				footingGroup.BottomXDia = bottomXDia;
				footingGroup.BottomXSpacing = bottomXSpacing;
				footingGroup.BottomXHookMm = bottomXHookMm;
				footingGroup.BottomYDia = bottomYDia;
				footingGroup.BottomYSpacing = bottomYSpacing;
				footingGroup.BottomYHookMm = bottomYHookMm;
				footingGroup.ColBarsCountB = colBarsCountB;
				footingGroup.ColBarsCountH = colBarsCountH;
				footingGroup.ColBarDia = colBarDia;
				footingGroup.ColHookLengthMm = colHookLengthMm;
				footingGroup.IsStaggeredColStarter = isStaggeredColStarter;
				footingGroup.ColLapFactorD = colLapFactorD;
				footingGroup.ColStirrupDia = colStirrupDia;
				footingGroup.ColStirrupSpacing = colStirrupSpacing;
				footingGroup.CoverMm = coverMm;
				if (footingGroup.Columns == null)
				{
					continue;
				}
				foreach (MongDonColumnInfo column in footingGroup.Columns)
				{
					column.BarsCountB = colBarsCountB;
					column.BarsCountH = colBarsCountH;
					column.BarDia = colBarDia;
					column.StirrupDia = colStirrupDia;
					column.StirrupSpacing = colStirrupSpacing;
				}
			}
		}
		finally
		{
			tboiPyVTSV6 = flag;
		}
		t0LiTMIU1H0();
		Wp8iT9cnBdu();
	}

	private void GxUiTT2Jx7W(Element element_0, MongDonFootingItem mongDonFootingItem_0, List<Grid> list_3, List<Element> list_4, List<Element> list_5, List<Level> list_6, bool bool_5 = true)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ == null)
			{
				return;
			}
			double num = Math.Round(UnitUtils.ConvertFromInternalUnits(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X, UnitTypeId.Millimeters), 0);
			double num2 = Math.Round(UnitUtils.ConvertFromInternalUnits(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y, UnitTypeId.Millimeters), 0);
			double num3 = Math.Round(UnitUtils.ConvertFromInternalUnits(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z, UnitTypeId.Millimeters), 0);
			if (!(num < 300.0) && num <= 8000.0)
			{
				mongDonFootingItem_0.WidthB = num;
			}
			if (!(num2 < 300.0) && num2 <= 8000.0)
			{
				mongDonFootingItem_0.LengthL = num2;
			}
			if (!(num3 < 200.0) && num3 <= 3500.0)
			{
				mongDonFootingItem_0.BaseRectH1 = Math.Round(num3 * 0.5, 0);
				mongDonFootingItem_0.ChamferH2 = Math.Max(0.0, num3 - mongDonFootingItem_0.BaseRectH1);
			}
			double iLCRBSs8JjX = boundingBoxXYZ.Min.X;
			double CtURBWTBMew = boundingBoxXYZ.Max.X;
			double HVyRB8GJRrb = boundingBoxXYZ.Min.Y;
			double fwPRB5caDck = boundingBoxXYZ.Max.Y;
			double num4 = boundingBoxXYZ.Min.X;
			double num5 = boundingBoxXYZ.Max.X;
			double num6 = boundingBoxXYZ.Min.Y;
			double num7 = boundingBoxXYZ.Max.Y;
			double fwlRBIiq9Hi = boundingBoxXYZ.Min.Z;
			double Y1PRBycvWpZ = boundingBoxXYZ.Max.Z;
			bool flag = false;
			try
			{
				Options options = new Options
				{
					DetailLevel = ViewDetailLevel.Fine,
					ComputeReferences = false
				};
				using GeometryElement geometryElement = element_0.get_Geometry(options);
				if (geometryElement != null)
				{
					List<Solid> list = new List<Solid>();
					BXuiTZa46kY(geometryElement, Transform.Identity, list);
					List<(Solid, double, double, double, double, double, double, string)> list2 = new List<(Solid, double, double, double, double, double, double, string)>();
					foreach (Solid item2 in list)
					{
						if (item2 == null || item2.Volume <= 1E-06)
						{
							continue;
						}
						string item = "";
						if (!(item2.GraphicsStyleId != ElementId.InvalidElementId))
						{
							goto IL_01ee;
						}
						GraphicsStyle obj = OqKiPfT1STM.GetElement(item2.GraphicsStyleId) as GraphicsStyle;
						object obj2;
						if (obj != null)
						{
							Category graphicsStyleCategory = obj.GraphicsStyleCategory;
							if (graphicsStyleCategory != null)
							{
								obj2 = graphicsStyleCategory.Name;
								if (obj2 != null)
								{
									goto IL_026c;
								}
							}
							else
							{
								obj2 = null;
							}
						}
						else
						{
							obj2 = null;
						}
						obj2 = "";
						goto IL_026c;
						IL_01ee:
						lnXiTDcY8Rp(item2, out var double_, out var double_2, out var double_3, out var double_4, out var double_5, out var double_6);
						if (double_2 > double_ && double_4 > double_3 && double_6 > double_5)
						{
							list2.Add((item2, double_, double_2, double_3, double_4, double_5, double_6, item));
						}
						continue;
						IL_026c:
						item = (string)obj2;
						goto IL_01ee;
					}
					List<Solid> list3 = new List<Solid>();
					if (list2.Count > 0)
					{
						double num8 = list2.Min(((Solid S, double MinX, double MaxX, double MinY, double MaxY, double MinZ, double MaxZ, string SubCat) tuple) => tuple.MinZ);
						list2.Max(((Solid S, double MinX, double MaxX, double MinY, double MaxY, double MinZ, double MaxZ, string SubCat) tuple) => tuple.MaxZ);
						foreach (var aNdRBgopd9N in list2)
						{
							double num9 = Math.Round((aNdRBgopd9N.Item7 - aNdRBgopd9N.Item6) * 304.8 / 5.0) * 5.0;
							bool num10 = aNdRBgopd9N.Item8.IndexOf("BTL", StringComparison.OrdinalIgnoreCase) >= 0 || aNdRBgopd9N.Item8.IndexOf("Lót", StringComparison.OrdinalIgnoreCase) >= 0 || aNdRBgopd9N.Item8.IndexOf("Lot", StringComparison.OrdinalIgnoreCase) >= 0 || aNdRBgopd9N.Item8.IndexOf("Lean", StringComparison.OrdinalIgnoreCase) >= 0;
							bool flag2 = false;
							if (list2.Count >= 2 && num9 >= 40.0 && num9 <= 155.0 && Math.Abs(aNdRBgopd9N.Item6 - num8) <= 0.05)
							{
								double num11 = (aNdRBgopd9N.Item3 - aNdRBgopd9N.Item2) * 304.8;
								double num12 = (aNdRBgopd9N.Item5 - aNdRBgopd9N.Item4) * 304.8;
								List<(Solid, double, double, double, double, double, double, string)> list4 = list2.Where(((Solid S, double MinX, double MaxX, double MinY, double MaxY, double MinZ, double MaxZ, string SubCat) u) => u.MaxZ > aNdRBgopd9N.Item7 + 0.1).ToList();
								if (list4.Count > 0)
								{
									double num13 = (list4.Max(((Solid S, double MinX, double MaxX, double MinY, double MaxY, double MinZ, double MaxZ, string SubCat) u) => u.MaxX) - list4.Min(((Solid S, double MinX, double MaxX, double MinY, double MaxY, double MinZ, double MaxZ, string SubCat) u) => u.MinX)) * 304.8;
									double num14 = (list4.Max(((Solid S, double MinX, double MaxX, double MinY, double MaxY, double MinZ, double MaxZ, string SubCat) u) => u.MaxY) - list4.Min(((Solid S, double MinX, double MaxX, double MinY, double MaxY, double MinZ, double MaxZ, string SubCat) u) => u.MinY)) * 304.8;
									if (!(num11 < num13 + 40.0) || num12 >= num14 + 40.0)
									{
										flag2 = true;
										double num15 = Math.Round(Math.Max(num11 - num13, num12 - num14) * 0.5 / 5.0) * 5.0;
										if (num15 >= 20.0 && num15 <= 300.0)
										{
											mongDonFootingItem_0.LeanConcreteOffsetMm = num15;
										}
									}
								}
							}
							if (!(num10 | flag2))
							{
								list3.Add(aNdRBgopd9N.Item1);
							}
							else if (num9 >= 40.0 && num9 <= 250.0)
							{
								mongDonFootingItem_0.LeanConcreteThickMm = num9;
							}
						}
					}
					if (list3.Count == 0)
					{
						list3 = list;
					}
					if (list3.Count > 0)
					{
						double num16 = double.MaxValue;
						double num17 = double.MinValue;
						List<XYZ> list5 = new List<XYZ>();
						double num18 = double.MinValue;
						foreach (Solid item3 in list3)
						{
							foreach (Edge edge in item3.Edges)
							{
								foreach (XYZ item4 in edge.Tessellate())
								{
									list5.Add(item4);
									if (!(item4.Z >= num16))
									{
										num16 = item4.Z;
									}
									if (item4.Z > num17)
									{
										num17 = item4.Z;
									}
								}
							}
						}
						if (list5.Count > 0 && num17 > num16 + 0.1)
						{
							fwlRBIiq9Hi = num16;
							Y1PRBycvWpZ = num17;
							double NrARBE4jRf7 = 0.08202099737532809;
							List<XYZ> list6 = list5.Where((XYZ p) => Math.Abs(p.Z - fwlRBIiq9Hi) <= NrARBE4jRf7).ToList();
							List<XYZ> list7 = list5.Where((XYZ p) => Math.Abs(p.Z - Y1PRBycvWpZ) <= NrARBE4jRf7).ToList();
							if (list6.Count >= 3)
							{
								iLCRBSs8JjX = list6.Min((XYZ p) => p.X);
								CtURBWTBMew = list6.Max((XYZ p) => p.X);
								HVyRB8GJRrb = list6.Min((XYZ p) => p.Y);
								fwPRB5caDck = list6.Max((XYZ p) => p.Y);
								double num19 = Math.Round((CtURBWTBMew - iLCRBSs8JjX) * 304.8 / 5.0) * 5.0;
								double num20 = Math.Round((fwPRB5caDck - HVyRB8GJRrb) * 304.8 / 5.0) * 5.0;
								if (!(num19 < 300.0) && num19 <= 8000.0)
								{
									mongDonFootingItem_0.WidthB = num19;
								}
								if (num20 >= 300.0 && num20 <= 8000.0)
								{
									mongDonFootingItem_0.LengthL = num20;
								}
							}
							if (list7.Count >= 3)
							{
								num4 = list7.Min((XYZ p) => p.X);
								num5 = list7.Max((XYZ p) => p.X);
								num6 = list7.Min((XYZ p) => p.Y);
								num7 = list7.Max((XYZ p) => p.Y);
								double num21 = (num5 - num4) * 304.8;
								double num22 = (num7 - num6) * 304.8;
								if (num21 >= 100.0 && num22 >= 100.0 && (!(num21 >= mongDonFootingItem_0.WidthB - 20.0) || num22 < mongDonFootingItem_0.LengthL - 20.0))
								{
									flag = true;
								}
							}
							foreach (Solid item5 in list3)
							{
								foreach (Face face in item5.Faces)
								{
									if (face is PlanarFace planarFace && Math.Abs(planarFace.FaceNormal.Z) < 0.05)
									{
										bA9iTJysJHw(planarFace, out var double_7, out var double_8);
										if (Math.Abs(double_7 - fwlRBIiq9Hi) <= NrARBE4jRf7 && double_8 > num18 && double_8 < Y1PRBycvWpZ - NrARBE4jRf7)
										{
											num18 = double_8;
										}
									}
								}
							}
							double num23 = Math.Round((Y1PRBycvWpZ - fwlRBIiq9Hi) * 304.8 / 5.0) * 5.0;
							if (num18 <= fwlRBIiq9Hi + NrARBE4jRf7 || !(num18 < Y1PRBycvWpZ - NrARBE4jRf7))
							{
								if (num23 >= 200.0 && !flag)
								{
									mongDonFootingItem_0.BaseRectH1 = num23;
									mongDonFootingItem_0.ChamferH2 = 0.0;
								}
							}
							else
							{
								double num24 = Math.Round((num18 - fwlRBIiq9Hi) * 304.8 / 5.0) * 5.0;
								if (num24 >= 80.0 && num23 > num24)
								{
									mongDonFootingItem_0.BaseRectH1 = num24;
									mongDonFootingItem_0.ChamferH2 = Math.Max(0.0, num23 - num24);
								}
							}
						}
					}
				}
			}
			catch
			{
			}
			Element element = OqKiPfT1STM.GetElement(element_0.GetTypeId());
			double? num25 = GhViTG0FpRb(element_0, "h1", "H1", "Chiều cao đế") ?? GhViTG0FpRb(element, "h1", "H1", "Chiều cao đế");
			double? num26 = GhViTG0FpRb(element_0, "h2", "H2", "Chiều cao vát") ?? GhViTG0FpRb(element, "h2", "H2", "Chiều cao vát");
			if (num25.HasValue && num25.Value >= 80.0)
			{
				mongDonFootingItem_0.BaseRectH1 = Math.Round(num25.Value, 0);
			}
			if (num26.HasValue && num26.Value >= 0.0)
			{
				mongDonFootingItem_0.ChamferH2 = Math.Round(num26.Value, 0);
			}
			double VqgRBuNDEwE = 0.5 * (iLCRBSs8JjX + CtURBWTBMew);
			double A5jRB1I9rhY = 0.5 * (HVyRB8GJRrb + fwPRB5caDck);
			XYZ xYZ = new XYZ(VqgRBuNDEwE, A5jRB1I9rhY, Y1PRBycvWpZ);
			XYZ p0PRB7KGXjn = xYZ;
			if (flag)
			{
				mongDonFootingItem_0.TopNeckMinXMm = Math.Round((num4 - VqgRBuNDEwE) * 304.8 / 5.0) * 5.0;
				mongDonFootingItem_0.TopNeckMaxXMm = Math.Round((num5 - VqgRBuNDEwE) * 304.8 / 5.0) * 5.0;
				mongDonFootingItem_0.TopNeckMinYMm = Math.Round((num6 - A5jRB1I9rhY) * 304.8 / 5.0) * 5.0;
				mongDonFootingItem_0.TopNeckMaxYMm = Math.Round((num7 - A5jRB1I9rhY) * 304.8 / 5.0) * 5.0;
				mongDonFootingItem_0.HasRealTopNeckBounds = true;
			}
			var list8 = (from c in list_4
				select new
				{
					Col = c,
					Box = c.get_BoundingBox((Autodesk.Revit.DB.View)null)
				} into anon3
				where anon3.Box != null && anon3.Box.Max.X >= iLCRBSs8JjX - 0.15 && anon3.Box.Min.X <= CtURBWTBMew + 0.15 && anon3.Box.Max.Y >= HVyRB8GJRrb - 0.15 && anon3.Box.Min.Y <= fwPRB5caDck + 0.15 && anon3.Box.Min.Z <= Y1PRBycvWpZ + 3.5 && anon3.Box.Max.Z >= fwlRBIiq9Hi - 0.5
				orderby anon3.Box.Min.Z, (anon3.Box.Min.X + anon3.Box.Max.X) * 0.5
				select anon3).ToList();
			mongDonFootingItem_0.Columns.Clear();
			foreach (var item6 in list8)
			{
				aIwiTbeH75i(item6.Col, Y1PRBycvWpZ, out var double_9, out var double_10, out var double_11, out var double_12);
				double num27 = Math.Round((double_10 - double_9) * 304.8 / 5.0) * 5.0;
				double num28 = Math.Round((double_12 - double_11) * 304.8 / 5.0) * 5.0;
				if (num27 < 100.0 || num27 > 2000.0 || num28 < 100.0 || num28 > 2000.0)
				{
					Element element2 = OqKiPfT1STM.GetElement(item6.Col.GetTypeId());
					num27 = GhViTG0FpRb(element2, "b", "B", "Width", "bf", "Rộng") ?? (Math.Round((item6.Box.Max.X - item6.Box.Min.X) * 304.8 / 5.0) * 5.0);
					num28 = GhViTG0FpRb(element2, "h", "H", "Depth", "d", "Dài", "Cao") ?? (Math.Round((item6.Box.Max.Y - item6.Box.Min.Y) * 304.8 / 5.0) * 5.0);
				}
				num27 = ((!(num27 < 100.0) && !(num27 > 2000.0)) ? num27 : mongDonFootingItem_0.ColumnWidthBc);
				num28 = ((!(num28 < 100.0) && !(num28 > 2000.0)) ? num28 : mongDonFootingItem_0.ColumnLengthHc);
				double num29 = 0.5 * (double_9 + double_10);
				double num30 = 0.5 * (double_11 + double_12);
				if (!(num29 < iLCRBSs8JjX - 0.15) && !(num29 > CtURBWTBMew + 0.15) && !(num30 < HVyRB8GJRrb - 0.15) && !(num30 > fwPRB5caDck + 0.15))
				{
					double val = Math.Round((num29 - VqgRBuNDEwE) * 304.8 / 5.0) * 5.0;
					double val2 = Math.Round((num30 - A5jRB1I9rhY) * 304.8 / 5.0) * 5.0;
					double num31 = Math.Max(0.0, (mongDonFootingItem_0.WidthB - num27) * 0.5);
					double num32 = Math.Max(0.0, (mongDonFootingItem_0.LengthL - num28) * 0.5);
					double NKeRBk3RtIX = Math.Max(0.0 - num31, Math.Min(num31, val));
					double lICRBAHk4GH = Math.Max(0.0 - num32, Math.Min(num32, val2));
					if (!mongDonFootingItem_0.Columns.Any((MongDonColumnInfo existing) => !(Math.Abs(existing.OffsetXMm - NKeRBk3RtIX) >= 150.0) && Math.Abs(existing.OffsetYMm - lICRBAHk4GH) < 150.0))
					{
						mongDonFootingItem_0.Columns.Add(new MongDonColumnInfo
						{
							ColumnId = item6.Col.Id,
							WidthBc = num27,
							LengthHc = num28,
							OffsetXMm = NKeRBk3RtIX,
							OffsetYMm = lICRBAHk4GH,
							BarsCountB = mongDonFootingItem_0.ColBarsCountB,
							BarsCountH = mongDonFootingItem_0.ColBarsCountH,
							BarDia = mongDonFootingItem_0.ColBarDia,
							StirrupDia = mongDonFootingItem_0.ColStirrupDia,
							StirrupSpacing = mongDonFootingItem_0.ColStirrupSpacing
						});
					}
				}
			}
			mongDonFootingItem_0.Columns = (from c in mongDonFootingItem_0.Columns
				orderby c.OffsetXMm, c.OffsetYMm
				select c).ToList();
			var anon = list8.FirstOrDefault();
			if (mongDonFootingItem_0.Columns.Count <= 0 || anon == null)
			{
				if (flag)
				{
					bool flag3 = Math.Abs(num4 - iLCRBSs8JjX) * 304.8 <= 15.0;
					bool flag4 = Math.Abs(CtURBWTBMew - num5) * 304.8 <= 15.0;
					bool flag5 = Math.Abs(num6 - HVyRB8GJRrb) * 304.8 <= 15.0;
					bool flag6 = Math.Abs(fwPRB5caDck - num7) * 304.8 <= 15.0;
					double num33 = ((mongDonFootingItem_0.NeckStepOffsetMm <= 0.0) ? 50.0 : mongDonFootingItem_0.NeckStepOffsetMm);
					double num34 = (num4 - VqgRBuNDEwE) * 304.8 + ((!flag3) ? num33 : 0.0);
					double num35 = (num5 - VqgRBuNDEwE) * 304.8 - ((!flag4) ? num33 : 0.0);
					double num36 = (num6 - A5jRB1I9rhY) * 304.8 + ((!flag5) ? num33 : 0.0);
					double num37 = (num7 - A5jRB1I9rhY) * 304.8 - ((!flag6) ? num33 : 0.0);
					double num38 = Math.Round((num35 - num34) / 5.0) * 5.0;
					double num39 = Math.Round((num37 - num36) / 5.0) * 5.0;
					if (!(num38 < 150.0) && num38 <= 1500.0)
					{
						mongDonFootingItem_0.ColumnWidthBc = num38;
					}
					if (!(num39 < 150.0) && num39 <= 1500.0)
					{
						mongDonFootingItem_0.ColumnLengthHc = num39;
					}
					mongDonFootingItem_0.ColOffsetXMm = Math.Round(0.5 * (num34 + num35) / 5.0) * 5.0;
					mongDonFootingItem_0.ColOffsetYMm = Math.Round(0.5 * (num36 + num37) / 5.0) * 5.0;
					mongDonFootingItem_0.HasRealTopNeckBounds = true;
					p0PRB7KGXjn = new XYZ(VqgRBuNDEwE + mongDonFootingItem_0.ColOffsetXMm / 304.8, A5jRB1I9rhY + mongDonFootingItem_0.ColOffsetYMm / 304.8, Y1PRBycvWpZ);
				}
			}
			else
			{
				MongDonColumnInfo mongDonColumnInfo2 = mongDonFootingItem_0.Columns[0];
				mongDonFootingItem_0.ColumnWidthBc = mongDonColumnInfo2.WidthBc;
				mongDonFootingItem_0.ColumnLengthHc = mongDonColumnInfo2.LengthHc;
				double x = VqgRBuNDEwE + mongDonColumnInfo2.OffsetXMm / 304.8;
				double y = A5jRB1I9rhY + mongDonColumnInfo2.OffsetYMm / 304.8;
				p0PRB7KGXjn = new XYZ(x, y, Y1PRBycvWpZ);
				if (flag)
				{
					double num40 = mongDonFootingItem_0.Columns.Min((MongDonColumnInfo c) => VqgRBuNDEwE + (c.OffsetXMm - c.WidthBc * 0.5) / 304.8);
					double num41 = mongDonFootingItem_0.Columns.Max((MongDonColumnInfo c) => VqgRBuNDEwE + (c.OffsetXMm + c.WidthBc * 0.5) / 304.8);
					double num42 = mongDonFootingItem_0.Columns.Min((MongDonColumnInfo c) => A5jRB1I9rhY + (c.OffsetYMm - c.LengthHc * 0.5) / 304.8);
					double num43 = mongDonFootingItem_0.Columns.Max((MongDonColumnInfo c) => A5jRB1I9rhY + (c.OffsetYMm + c.LengthHc * 0.5) / 304.8);
					double val3 = Math.Max(0.0, (num40 - num4) * 304.8);
					double val4 = Math.Max(0.0, (num5 - num41) * 304.8);
					double val5 = Math.Max(0.0, (num42 - num6) * 304.8);
					double num44 = Math.Max(val2: Math.Max(val5, Math.Max(0.0, (num7 - num43) * 304.8)), val1: Math.Max(val3, val4));
					if (num44 >= 15.0 && num44 <= 250.0)
					{
						mongDonFootingItem_0.NeckStepOffsetMm = Math.Round(num44 / 5.0) * 5.0;
					}
				}
				List<MongDonColumnInfo> columns = mongDonFootingItem_0.Columns.ToList();
				mongDonFootingItem_0.ColOffsetXMm = mongDonColumnInfo2.OffsetXMm;
				mongDonFootingItem_0.ColOffsetYMm = mongDonColumnInfo2.OffsetYMm;
				mongDonFootingItem_0.Columns = columns;
				if (flag)
				{
					mongDonFootingItem_0.HasRealTopNeckBounds = true;
				}
				if (bool_5)
				{
					l3uiTBrpEaR(anon.Col, mongDonFootingItem_0);
				}
				foreach (MongDonColumnInfo column in mongDonFootingItem_0.Columns)
				{
					column.BarsCountB = mongDonFootingItem_0.ColBarsCountB;
					column.BarsCountH = mongDonFootingItem_0.ColBarsCountH;
					column.BarDia = mongDonFootingItem_0.ColBarDia;
					column.StirrupDia = mongDonFootingItem_0.ColStirrupDia;
					column.StirrupSpacing = mongDonFootingItem_0.ColStirrupSpacing;
				}
			}
			mongDonFootingItem_0.HasRealGroundBeamData = false;
			mongDonFootingItem_0.HasBeamAlongX = false;
			mongDonFootingItem_0.BeamXWidthMm = 0.0;
			mongDonFootingItem_0.BeamXHeightMm = 0.0;
			mongDonFootingItem_0.BeamXBotOffsetFromFootTopMm = 0.0;
			mongDonFootingItem_0.BeamXCenterOffsetYMm = 0.0;
			mongDonFootingItem_0.BeamXExtendNegMm = 0.0;
			mongDonFootingItem_0.BeamXExtendPosMm = 0.0;
			mongDonFootingItem_0.BeamXLabel = "";
			mongDonFootingItem_0.GroundBeamNameX = "";
			mongDonFootingItem_0.GroundBeamSizeTextX = "";
			mongDonFootingItem_0.HasBeamAlongY = false;
			mongDonFootingItem_0.BeamYWidthMm = 0.0;
			mongDonFootingItem_0.BeamYHeightMm = 0.0;
			mongDonFootingItem_0.BeamYBotOffsetFromFootTopMm = 0.0;
			mongDonFootingItem_0.BeamYCenterOffsetXMm = 0.0;
			mongDonFootingItem_0.BeamYExtendNegMm = 0.0;
			mongDonFootingItem_0.BeamYExtendPosMm = 0.0;
			mongDonFootingItem_0.BeamYLabel = "";
			mongDonFootingItem_0.GroundBeamNameY = "";
			mongDonFootingItem_0.GroundBeamSizeTextY = "";
			double? CeHRBOl1l2R = null;
			double num45 = 0.0;
			double num46 = mongDonFootingItem_0.NeckHeightMm;
			double num47 = mongDonFootingItem_0.GroundBeamAboveGradeMm;
			double num48 = mongDonFootingItem_0.GroundBeamBelowGradeMm;
			if (list_5 != null)
			{
				mongDonFootingItem_0.HasRealGroundBeamData = true;
				double UjGRBYyVx3C = Math.Min(iLCRBSs8JjX, p0PRB7KGXjn.X - mongDonFootingItem_0.ColumnWidthBc * 0.5 / 304.8) - 0.35;
				double Rf9RBdED3Zq = Math.Max(CtURBWTBMew, p0PRB7KGXjn.X + mongDonFootingItem_0.ColumnWidthBc * 0.5 / 304.8) + 0.35;
				double WNcRBpXlMtb = Math.Min(HVyRB8GJRrb, p0PRB7KGXjn.Y - mongDonFootingItem_0.ColumnLengthHc * 0.5 / 304.8) - 0.35;
				double pqORBtpk7r3 = Math.Max(fwPRB5caDck, p0PRB7KGXjn.Y + mongDonFootingItem_0.ColumnLengthHc * 0.5 / 304.8) + 0.35;
				var source = (from anon3 in (from b in list_5.OfType<FamilyInstance>()
						select new
						{
							Beam = b,
							Box = jS5iT3JbLJW(b)
						} into anon3
						where anon3.Box != null && anon3.Box.Max.X >= UjGRBYyVx3C && anon3.Box.Min.X <= Rf9RBdED3Zq && anon3.Box.Max.Y >= WNcRBpXlMtb && anon3.Box.Min.Y <= pqORBtpk7r3 && anon3.Box.Max.Z >= fwlRBIiq9Hi - 0.35 && anon3.Box.Min.Z <= Y1PRBycvWpZ + 7.2
						select anon3).Select(anon3 =>
					{
						bool flag8 = true;
						if (!(anon3.Beam.Location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
						{
							flag8 = anon3.Box.Max.X - anon3.Box.Min.X >= anon3.Box.Max.Y - anon3.Box.Min.Y;
						}
						else
						{
							XYZ xYZ4 = locationCurve.Curve.GetEndPoint(1) - locationCurve.Curve.GetEndPoint(0);
							flag8 = Math.Abs(xYZ4.X) >= Math.Abs(xYZ4.Y);
						}
						double num76 = Math.Max(0.0, Math.Max(anon3.Box.Min.X - p0PRB7KGXjn.X, p0PRB7KGXjn.X - anon3.Box.Max.X));
						double num77 = Math.Max(0.0, Math.Max(anon3.Box.Min.Y - p0PRB7KGXjn.Y, p0PRB7KGXjn.Y - anon3.Box.Max.Y));
						double num78 = ((!flag8) ? Math.Abs(0.5 * (anon3.Box.Min.X + anon3.Box.Max.X) - p0PRB7KGXjn.X) : Math.Abs(0.5 * (anon3.Box.Min.Y + anon3.Box.Max.Y) - p0PRB7KGXjn.Y));
						double score = num76 + num77 + num78 * 0.5 + Math.Abs(anon3.Box.Min.Z - Y1PRBycvWpZ) * 0.15;
						return new
						{
							Beam = anon3.Beam,
							Box = anon3.Box,
							Score = score,
							IsAlongX = flag8
						};
					})
					orderby anon3.Score
					select anon3).ToList();
				var source2 = source.Where(anon3 => anon3.IsAlongX).ToList();
				var source3 = source.Where(anon3 => !anon3.IsAlongX).ToList();
				var F0oRBzuJUus = source2.FirstOrDefault();
				var nCNRGVemNQp = source3.FirstOrDefault();
				var anon2 = source.FirstOrDefault();
				if (F0oRBzuJUus != null)
				{
					Oa6iTwNXvLC(F0oRBzuJUus.Beam, F0oRBzuJUus.Box, bool_5: true, out var string_, out var string_2, out var double_13, out var double_14);
					double num49 = Math.Round((F0oRBzuJUus.Box.Max.Z - F0oRBzuJUus.Box.Min.Z) * 304.8, 0);
					if (!(num49 < 100.0) && num49 <= 2500.0 && double_14 <= 1.0)
					{
						double_14 = num49;
					}
					double U0fRGH3f7Lh = 0.5 * (F0oRBzuJUus.Box.Min.Y + F0oRBzuJUus.Box.Max.Y);
					var source4 = source2.Where(anon3 => !(Math.Abs(anon3.Box.Min.Z - F0oRBzuJUus.Box.Min.Z) > 0.15) && Math.Abs(0.5 * (anon3.Box.Min.Y + anon3.Box.Max.Y) - U0fRGH3f7Lh) <= 0.35).ToList();
					double num50 = source4.Min(anon3 => anon3.Box.Min.X);
					double num51 = source4.Max(anon3 => anon3.Box.Max.X);
					mongDonFootingItem_0.HasBeamAlongX = true;
					mongDonFootingItem_0.BeamXWidthMm = double_13;
					mongDonFootingItem_0.BeamXHeightMm = double_14;
					mongDonFootingItem_0.BeamXBotOffsetFromFootTopMm = Math.Round((F0oRBzuJUus.Box.Min.Z - Y1PRBycvWpZ) * 304.8, 0);
					mongDonFootingItem_0.BeamXCenterOffsetYMm = Math.Round((U0fRGH3f7Lh - p0PRB7KGXjn.Y) * 304.8, 0);
					mongDonFootingItem_0.BeamXExtendNegMm = Math.Max(0.0, Math.Round((p0PRB7KGXjn.X - num50) * 304.8, 0));
					mongDonFootingItem_0.BeamXExtendPosMm = Math.Max(0.0, Math.Round((num51 - p0PRB7KGXjn.X) * 304.8, 0));
					mongDonFootingItem_0.BeamXLabel = string_;
					mongDonFootingItem_0.GroundBeamNameX = string_;
					mongDonFootingItem_0.GroundBeamSizeTextX = string_2;
				}
				if (nCNRGVemNQp != null)
				{
					Oa6iTwNXvLC(nCNRGVemNQp.Beam, nCNRGVemNQp.Box, bool_5: false, out var string_3, out var string_4, out var double_15, out var double_16);
					double num52 = Math.Round((nCNRGVemNQp.Box.Max.Z - nCNRGVemNQp.Box.Min.Z) * 304.8, 0);
					if (!(num52 < 100.0) && num52 <= 2500.0 && double_16 <= 1.0)
					{
						double_16 = num52;
					}
					double mgTRGCdbNYN = 0.5 * (nCNRGVemNQp.Box.Min.X + nCNRGVemNQp.Box.Max.X);
					var source5 = source3.Where(anon3 => !(Math.Abs(anon3.Box.Min.Z - nCNRGVemNQp.Box.Min.Z) > 0.15) && Math.Abs(0.5 * (anon3.Box.Min.X + anon3.Box.Max.X) - mgTRGCdbNYN) <= 0.35).ToList();
					double num53 = source5.Min(anon3 => anon3.Box.Min.Y);
					double num54 = source5.Max(anon3 => anon3.Box.Max.Y);
					mongDonFootingItem_0.HasBeamAlongY = true;
					mongDonFootingItem_0.BeamYWidthMm = double_15;
					mongDonFootingItem_0.BeamYHeightMm = double_16;
					mongDonFootingItem_0.BeamYBotOffsetFromFootTopMm = Math.Round((nCNRGVemNQp.Box.Min.Z - Y1PRBycvWpZ) * 304.8, 0);
					mongDonFootingItem_0.BeamYCenterOffsetXMm = Math.Round((mgTRGCdbNYN - p0PRB7KGXjn.X) * 304.8, 0);
					mongDonFootingItem_0.BeamYExtendNegMm = Math.Max(0.0, Math.Round((p0PRB7KGXjn.Y - num53) * 304.8, 0));
					mongDonFootingItem_0.BeamYExtendPosMm = Math.Max(0.0, Math.Round((num54 - p0PRB7KGXjn.Y) * 304.8, 0));
					mongDonFootingItem_0.BeamYLabel = string_3;
					mongDonFootingItem_0.GroundBeamNameY = string_3;
					mongDonFootingItem_0.GroundBeamSizeTextY = string_4;
				}
				if (anon2 == null)
				{
					mongDonFootingItem_0.GroundBeamName = "";
					mongDonFootingItem_0.GroundBeamSizeText = "";
					num47 = 0.0;
					num48 = 0.0;
				}
				else
				{
					CeHRBOl1l2R = anon2.Box.Max.Z;
					_ = anon2.Box.Min.Z;
					Oa6iTwNXvLC(anon2.Beam, anon2.Box, anon2.IsAlongX, out var string_5, out var string_6, out var _, out var double_18);
					double num55 = Math.Round((anon2.Box.Max.Z - anon2.Box.Min.Z) * 304.8, 0);
					if (!(num55 < 100.0) && num55 <= 2500.0)
					{
						double_18 = num55;
					}
					mongDonFootingItem_0.GroundBeamName = string_5;
					if (!string.IsNullOrWhiteSpace(string_6))
					{
						mongDonFootingItem_0.GroundBeamSizeText = string_6;
					}
					num45 = double_18;
					double num56 = Math.Round((anon2.Box.Min.Z - Y1PRBycvWpZ) * 304.8 / 5.0) * 5.0;
					if (!(num56 >= 0.0) && num56 >= -100.0)
					{
						num56 = 0.0;
					}
					if (!(num56 < 0.0) && num56 <= 4500.0)
					{
						num46 = num56;
					}
					if (double_18 >= 100.0)
					{
						num47 = Math.Round(double_18 * 0.5 / 10.0) * 10.0;
						num48 = Math.Max(0.0, Math.Round(double_18, 0) - num47);
					}
				}
			}
			double DydRGMsTKpC = 0.0;
			try
			{
				BasePoint projectBasePoint = BasePoint.GetProjectBasePoint(OqKiPfT1STM);
				if (projectBasePoint != null)
				{
					DydRGMsTKpC = projectBasePoint.Position.Z;
				}
			}
			catch
			{
			}
			double num57 = mongDonFootingItem_0.BaseRectH1 + mongDonFootingItem_0.ChamferH2;
			double num58 = (Y1PRBycvWpZ - fwlRBIiq9Hi) * 304.8;
			if (!(num57 < 200.0) && num58 > num57 + 35.0 && num58 <= num57 + 250.0)
			{
				double num59 = Math.Round((num58 - num57) / 5.0) * 5.0;
				if (!(num59 < 40.0) && num59 <= 250.0)
				{
					mongDonFootingItem_0.LeanConcreteThickMm = num59;
				}
				fwlRBIiq9Hi = Y1PRBycvWpZ - num57 / 304.8;
			}
			double num60 = DydRGMsTKpC;
			bool flag7 = false;
			if (list_6 != null && list_6.Count > 0)
			{
				List<Level> list9 = (from l in list_6
					where l.Elevation >= Y1PRBycvWpZ + 0.3
					orderby l.Elevation
					select l).ToList();
				if (list9.Count <= 0)
				{
					if (Y1PRBycvWpZ < DydRGMsTKpC - 0.1)
					{
						num60 = DydRGMsTKpC;
						flag7 = true;
					}
				}
				else
				{
					Level level = (from l in list9
						where Math.Abs(l.Elevation - DydRGMsTKpC) <= 0.5
						orderby Math.Abs(l.Elevation - DydRGMsTKpC)
						select l).FirstOrDefault();
					if (level == null)
					{
						if (Y1PRBycvWpZ >= DydRGMsTKpC - 0.1 || (CeHRBOl1l2R.HasValue && !(CeHRBOl1l2R.Value <= DydRGMsTKpC + 0.1)))
						{
							Level level2 = null;
							if (CeHRBOl1l2R.HasValue)
							{
								level2 = (from l in list9
									where Math.Abs(l.Elevation - CeHRBOl1l2R.Value) <= 1.5
									orderby Math.Abs(l.Elevation - CeHRBOl1l2R.Value)
									select l).FirstOrDefault();
							}
							level2 = level2 ?? list9.First();
							num60 = level2.Elevation;
							flag7 = true;
						}
						else
						{
							num60 = DydRGMsTKpC;
							flag7 = true;
						}
					}
					else
					{
						num60 = level.Elevation;
						flag7 = true;
					}
				}
			}
			double num61;
			if (CeHRBOl1l2R.HasValue)
			{
				num61 = ((num45 <= 1.0) ? MongDonFootingItem.LRciDYLHXJm(mongDonFootingItem_0.GroundBeamSizeText, num48 + num47) : num45);
			}
			else
			{
				num61 = 0.0;
			}
			if ((!CeHRBOl1l2R.HasValue & flag7) && num60 > Y1PRBycvWpZ + 0.05)
			{
				double num62 = Math.Round((num60 - Y1PRBycvWpZ) * 304.8 / 5.0) * 5.0;
				if (num62 >= 0.0 && num62 <= 4500.0)
				{
					num46 = num62;
				}
			}
			double num63;
			double num64;
			double num65;
			double value;
			if (flag7 || CeHRBOl1l2R.HasValue)
			{
				if (!flag7 && CeHRBOl1l2R.HasValue)
				{
					num60 = CeHRBOl1l2R.Value;
				}
				num63 = (Y1PRBycvWpZ - num60) * 0.3048;
				num64 = num63 - num57 / 1000.0;
				if (!CeHRBOl1l2R.HasValue)
				{
					num65 = 0.0;
					value = Math.Max(num63 + 0.15, -0.3);
				}
				else
				{
					num65 = (CeHRBOl1l2R.Value - num60) * 0.3048;
					value = num65 - Math.Round(num61 * 0.5 / 10.0) * 10.0 / 1000.0;
				}
			}
			else
			{
				num65 = 0.0;
				num63 = (0.0 - (num61 + num46)) / 1000.0;
				num64 = num63 - num57 / 1000.0;
				value = ((num61 <= 1.0) ? Math.Max(num63 + 0.15, -0.25) : ((0.0 - Math.Round(num61 * 0.5 / 10.0) * 10.0) / 1000.0));
			}
			double double_19 = MongDonFootingItem.xHsiDqfTlTp(num65, num63, num64, num61, value);
			mongDonFootingItem_0.c9LiDacxmMo(num46, num47, num48, GLNiTv9XpIa(num65), GLNiTv9XpIa(double_19), GLNiTv9XpIa(num63), GLNiTv9XpIa(num64));
			double num66 = double.MaxValue;
			double num67 = double.MaxValue;
			foreach (Grid item7 in list_3)
			{
				Curve curve = item7.Curve;
				if (curve == null)
				{
					continue;
				}
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				XYZ xYZ2 = new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0);
				if (xYZ2.GetLength() < 0.0001)
				{
					continue;
				}
				XYZ xYZ3 = xYZ2.Normalize();
				if (Math.Abs(xYZ3.Y) < Math.Abs(xYZ3.X))
				{
					double num68 = ((Math.Abs(xYZ3.X) <= 0.0001) ? 0.0 : ((p0PRB7KGXjn.X - endPoint.X) / xYZ3.X));
					double num69 = endPoint.Y + num68 * xYZ3.Y;
					double num70 = Math.Abs(p0PRB7KGXjn.Y - num69);
					if (num70 < num67)
					{
						num67 = num70;
						mongDonFootingItem_0.GridYName = item7.Name;
						double num71 = Math.Round((num69 - A5jRB1I9rhY) * 304.8 / 5.0) * 5.0;
						if (Math.Abs(num71) <= mongDonFootingItem_0.LengthL * 0.65)
						{
							mongDonFootingItem_0.GridOffsetYMm = num71;
							mongDonFootingItem_0.HasRealGridOffsets = true;
						}
					}
					continue;
				}
				double num72 = ((Math.Abs(xYZ3.Y) <= 0.0001) ? 0.0 : ((p0PRB7KGXjn.Y - endPoint.Y) / xYZ3.Y));
				double num73 = endPoint.X + num72 * xYZ3.X;
				double num74 = Math.Abs(p0PRB7KGXjn.X - num73);
				if (num74 < num66)
				{
					num66 = num74;
					mongDonFootingItem_0.GridXName = item7.Name;
					double num75 = Math.Round((num73 - VqgRBuNDEwE) * 304.8 / 5.0) * 5.0;
					if (Math.Abs(num75) <= mongDonFootingItem_0.WidthB * 0.65)
					{
						mongDonFootingItem_0.GridOffsetXMm = num75;
						mongDonFootingItem_0.HasRealGridOffsets = true;
					}
				}
			}
		}
		catch
		{
		}
	}

	private static BoundingBoxXYZ jS5iT3JbLJW(Element element_0)
	{
		if (element_0 == null)
		{
			return null;
		}
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MaxValue;
		double num6 = double.MinValue;
		bool flag = false;
		try
		{
			using Options options = new Options
			{
				ComputeReferences = false,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = false
			};
			using GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				List<Solid> list = new List<Solid>();
				try
				{
					BXuiTZa46kY(geometryElement, Transform.Identity, list);
					foreach (Solid item in list)
					{
						if (item == null || item.Volume <= 1E-06)
						{
							continue;
						}
						foreach (Edge edge in item.Edges)
						{
							foreach (XYZ item2 in edge.Tessellate())
							{
								flag = true;
								if (!(item2.X >= num))
								{
									num = item2.X;
								}
								if (!(item2.X <= num2))
								{
									num2 = item2.X;
								}
								if (!(item2.Y >= num3))
								{
									num3 = item2.Y;
								}
								if (!(item2.Y <= num4))
								{
									num4 = item2.Y;
								}
								if (!(item2.Z >= num5))
								{
									num5 = item2.Z;
								}
								if (item2.Z > num6)
								{
									num6 = item2.Z;
								}
							}
						}
					}
				}
				finally
				{
					foreach (Solid item3 in list)
					{
						try
						{
							item3?.Dispose();
						}
						catch
						{
						}
					}
				}
			}
		}
		catch
		{
		}
		if (flag)
		{
			return new BoundingBoxXYZ
			{
				Min = new XYZ(num, num3, num5),
				Max = new XYZ(num2, num4, num6)
			};
		}
		return element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
	}

	private static void BXuiTZa46kY(object object_3, Transform transform_0, List<Solid> list_3)
	{
		if ((GeometryObject)object_3 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_3)
		{
			if (!(item is Solid { Volume: >1E-06 } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					using GeometryElement object_4 = geometryInstance.GetInstanceGeometry();
					BXuiTZa46kY(object_4, Transform.Identity, list_3);
				}
			}
			else
			{
				list_3.Add((!transform_0.IsIdentity) ? SolidUtils.CreateTransformed(solid, transform_0) : solid);
			}
		}
	}

	private static void kUuiTRrxAif(Face face_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = double.MaxValue;
		double_1 = double.MinValue;
		double_2 = double.MaxValue;
		double_3 = double.MinValue;
		foreach (CurveLoop edgesAsCurveLoop in face_0.GetEdgesAsCurveLoops())
		{
			foreach (Curve item in edgesAsCurveLoop)
			{
				for (int i = 0; i <= 1; i++)
				{
					XYZ endPoint = item.GetEndPoint(i);
					if (!(endPoint.X >= double_0))
					{
						double_0 = endPoint.X;
					}
					if (!(endPoint.X <= double_1))
					{
						double_1 = endPoint.X;
					}
					if (!(endPoint.Y >= double_2))
					{
						double_2 = endPoint.Y;
					}
					if (!(endPoint.Y <= double_3))
					{
						double_3 = endPoint.Y;
					}
				}
			}
		}
	}

	private static void bA9iTJysJHw(Face face_0, out double double_0, out double double_1)
	{
		double_0 = double.MaxValue;
		double_1 = double.MinValue;
		foreach (CurveLoop edgesAsCurveLoop in face_0.GetEdgesAsCurveLoops())
		{
			foreach (Curve item in edgesAsCurveLoop)
			{
				for (int i = 0; i <= 1; i++)
				{
					double z = item.GetEndPoint(i).Z;
					if (!(z >= double_0))
					{
						double_0 = z;
					}
					if (!(z <= double_1))
					{
						double_1 = z;
					}
				}
			}
		}
	}

	private static void lnXiTDcY8Rp(object object_3, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4, out double double_5)
	{
		double_0 = double.MaxValue;
		double_1 = double.MinValue;
		double_2 = double.MaxValue;
		double_3 = double.MinValue;
		double_4 = double.MaxValue;
		double_5 = double.MinValue;
		if ((GeometryObject)object_3 == null)
		{
			return;
		}
		foreach (Edge edge in ((Solid)object_3).Edges)
		{
			foreach (XYZ item in edge.Tessellate())
			{
				if (!(item.X >= double_0))
				{
					double_0 = item.X;
				}
				if (!(item.X <= double_1))
				{
					double_1 = item.X;
				}
				if (!(item.Y >= double_2))
				{
					double_2 = item.Y;
				}
				if (!(item.Y <= double_3))
				{
					double_3 = item.Y;
				}
				if (!(item.Z >= double_4))
				{
					double_4 = item.Z;
				}
				if (item.Z > double_5)
				{
					double_5 = item.Z;
				}
			}
		}
	}

	private void aIwiTbeH75i(Element element_0, double double_0, out double double_1, out double double_2, out double double_3, out double double_4)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		double_1 = boundingBoxXYZ?.Min.X ?? 0.0;
		double_2 = boundingBoxXYZ?.Max.X ?? 0.0;
		double_3 = boundingBoxXYZ?.Min.Y ?? 0.0;
		double_4 = boundingBoxXYZ?.Max.Y ?? 0.0;
		try
		{
			Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Fine,
				ComputeReferences = false
			};
			using GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement == null)
			{
				return;
			}
			List<Solid> list = new List<Solid>();
			BXuiTZa46kY(geometryElement, Transform.Identity, list);
			if (list.Count == 0)
			{
				return;
			}
			List<XYZ> list2 = new List<XYZ>();
			foreach (Solid item in list)
			{
				foreach (Edge edge in item.Edges)
				{
					foreach (XYZ item2 in edge.Tessellate())
					{
						list2.Add(item2);
					}
				}
			}
			if (list2.Count >= 4)
			{
				double_1 = list2.Min((XYZ p) => p.X);
				double_2 = list2.Max((XYZ p) => p.X);
				double_3 = list2.Min((XYZ p) => p.Y);
				double_4 = list2.Max((XYZ p) => p.Y);
			}
		}
		catch
		{
		}
	}

	private static string GLNiTv9XpIa(double double_0)
	{
		if (Math.Abs(double_0) >= 0.005)
		{
			string value = ((double_0 <= 0.0) ? "-" : "+");
			return $"{value}{Math.Abs(double_0):0.000}";
		}
		return "±0.000";
	}

	private void l3uiTBrpEaR(Element element_0, MongDonFootingItem mongDonFootingItem_0)
	{
		if (element_0 == null || mongDonFootingItem_0 == null)
		{
			return;
		}
		try
		{
			List<Rebar> list = (from Rebar r in new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(Rebar))
				where r.GetHostId() == element_0.Id
				select r).ToList();
			int num = 0;
			double num2 = 0.0;
			List<(double, double)> list2 = new List<(double, double)>();
			foreach (Rebar item in list)
			{
				if (!(OqKiPfT1STM.GetElement(item.GetTypeId()) is RebarBarType rebarBarType))
				{
					continue;
				}
				double num3 = Math.Round(UnitUtils.ConvertFromInternalUnits(rebarBarType.BarModelDiameter, UnitTypeId.Millimeters), 0);
				if (num3 > 10.0 || item.Quantity <= 2)
				{
					if (!(num3 >= 12.0))
					{
						continue;
					}
					int num4 = Math.Max(1, item.Quantity);
					num += num4;
					if (!(num3 <= num2))
					{
						num2 = num3;
					}
					try
					{
						Curve curve = item.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0).FirstOrDefault((Curve c) => Math.Abs((c.GetEndPoint(1) - c.GetEndPoint(0)).Normalize().Z) > 0.7);
						if (!(curve != null))
						{
							continue;
						}
						XYZ endPoint = curve.GetEndPoint(0);
						if (num4 != 1)
						{
							Line line = item.GetShapeDrivenAccessor()?.GetDistributionPath();
							if (line != null)
							{
								XYZ endPoint2 = line.GetEndPoint(0);
								XYZ endPoint3 = line.GetEndPoint(1);
								for (int num5 = 0; num5 < num4; num5++)
								{
									double num6 = (double)num5 / (double)(num4 - 1);
									XYZ xYZ = endPoint + (endPoint3 - endPoint2) * num6;
									list2.Add((xYZ.X * 304.8, xYZ.Y * 304.8));
								}
							}
						}
						else
						{
							list2.Add((endPoint.X * 304.8, endPoint.Y * 304.8));
						}
					}
					catch
					{
					}
				}
				else
				{
					mongDonFootingItem_0.ColStirrupDia = $"Ø{num3:F0}";
					if (item.MaxSpacing > 0.0)
					{
						mongDonFootingItem_0.ColStirrupSpacing = Math.Round(UnitUtils.ConvertFromInternalUnits(item.MaxSpacing, UnitTypeId.Millimeters), 0);
					}
				}
			}
			if (!(num2 < 12.0))
			{
				mongDonFootingItem_0.ColBarDia = $"Ø{num2:F0}";
			}
			if (list2.Count < 4)
			{
				if (num >= 4 && num <= 24)
				{
					mongDonFootingItem_0.ColBarCount = num;
				}
				return;
			}
			double num7 = 25.0;
			List<double> list3 = new List<double>();
			foreach (var item2 in list2.OrderBy(((double X, double Y) p) => p.X))
			{
				if (list3.Count == 0 || Math.Abs(item2.Item1 - list3.Last()) > num7)
				{
					list3.Add(item2.Item1);
				}
			}
			List<double> list4 = new List<double>();
			foreach (var item3 in list2.OrderBy(((double X, double Y) p) => p.Y))
			{
				if (list4.Count == 0 || Math.Abs(item3.Item2 - list4.Last()) > num7)
				{
					list4.Add(item3.Item2);
				}
			}
			if (list3.Count < 2 || list4.Count < 2)
			{
				if (num >= 4 && num <= 24)
				{
					mongDonFootingItem_0.ColBarCount = num;
				}
			}
			else
			{
				mongDonFootingItem_0.ColBarsCountB = list3.Count;
				mongDonFootingItem_0.ColBarsCountH = list4.Count;
			}
		}
		catch
		{
		}
	}

	private double? GhViTG0FpRb(Element element_0, params string[] names)
	{
		if (element_0 == null || names == null)
		{
			return null;
		}
		foreach (string text in names)
		{
			Parameter parameter = element_0.LookupParameter(text);
			if (parameter == null)
			{
				foreach (Parameter parameter2 in element_0.Parameters)
				{
					if (parameter2?.Definition != null && string.Equals(parameter2.Definition.Name?.Trim(), text, StringComparison.OrdinalIgnoreCase))
					{
						parameter = parameter2;
						break;
					}
				}
			}
			if (parameter != null && parameter.StorageType == StorageType.Double)
			{
				double num = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
				if (num > 0.0)
				{
					return num;
				}
			}
		}
		return null;
	}

	private string Ld9iThPu3hA(Element element_0, params string[] names)
	{
		if (element_0 == null || names == null)
		{
			return null;
		}
		foreach (string text in names)
		{
			Parameter parameter = element_0.LookupParameter(text);
			if (parameter == null)
			{
				foreach (Parameter parameter2 in element_0.Parameters)
				{
					if (parameter2?.Definition != null && string.Equals(parameter2.Definition.Name?.Trim(), text, StringComparison.OrdinalIgnoreCase))
					{
						parameter = parameter2;
						break;
					}
				}
			}
			if (parameter != null && parameter.StorageType == StorageType.String)
			{
				string text2 = parameter.AsString()?.Trim();
				if (!string.IsNullOrWhiteSpace(text2))
				{
					return text2;
				}
			}
		}
		return null;
	}

	private void Oa6iTwNXvLC(Element element_0, BoundingBoxXYZ boundingBoxXYZ_0, bool bool_5, out string string_5, out string string_6, out double double_0, out double double_1)
	{
		string_5 = "";
		string_6 = "";
		double_0 = 0.0;
		double_1 = 0.0;
		if (element_0 == null)
		{
			return;
		}
		Element element = OqKiPfT1STM.GetElement(element_0.GetTypeId());
		string text = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()?.Trim();
		if (string.IsNullOrWhiteSpace(text))
		{
			text = Ld9iThPu3hA(element_0, "Tên dầm", "Ten dam", "Tên cấu kiện", "HT_Dam_Ten", "Ký hiệu", "Ky hieu", "Mark");
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = element?.get_Parameter(BuiltInParameter.WINDOW_TYPE_ID)?.AsString()?.Trim();
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = Ld9iThPu3hA(element, "Tên dầm", "Ten dam", "Ký hiệu", "Ky hieu");
		}
		object obj;
		if (string.IsNullOrWhiteSpace(text))
		{
			if (element != null)
			{
				string name = element.Name;
				if (name != null)
				{
					obj = name.Trim();
					if (obj != null)
					{
						goto IL_013b;
					}
				}
				else
				{
					obj = null;
				}
			}
			else
			{
				obj = null;
			}
			string name2 = element_0.Name;
			if (name2 != null)
			{
				obj = name2.Trim();
				if (obj != null)
				{
					goto IL_013b;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_013b;
		}
		goto IL_013c;
		IL_013b:
		text = (string)obj;
		goto IL_013c;
		IL_013c:
		if (!string.IsNullOrWhiteSpace(text))
		{
			text = Regex.Replace(text, "\\.\\d+$", "").Trim();
		}
		string_5 = text;
		double? num = GhViTG0FpRb(element, "b", "B", "Width", "bf", "BeRong", "Bề rộng", "Rộng", "b_dam", "Chiều rộng") ?? GhViTG0FpRb(element_0, "b", "B", "Width", "bf", "BeRong", "Bề rộng", "Rộng", "b_dam", "Chiều rộng");
		double? num2 = GhViTG0FpRb(element, "h", "H", "Depth", "d", "ChieuCao", "Chiều cao", "Cao", "h_dam") ?? GhViTG0FpRb(element_0, "h", "H", "Depth", "d", "ChieuCao", "Chiều cao", "Cao", "h_dam");
		if (!num.HasValue || !num2.HasValue)
		{
			Match match = Regex.Match(element?.Name + " " + element_0.Name, "(\\d{2,4})\\s*[xX×*]\\s*(\\d{2,4})");
			if (match.Success && double.TryParse(match.Groups[1].Value, out var result) && double.TryParse(match.Groups[2].Value, out var result2))
			{
				if (!(result >= 90.0) && result2 < 90.0)
				{
					result *= 10.0;
					result2 *= 10.0;
				}
				if (!num.HasValue && !(result < 100.0) && result <= 2000.0)
				{
					num = result;
				}
				if (!num2.HasValue && result2 >= 100.0 && result2 <= 2500.0)
				{
					num2 = result2;
				}
			}
		}
		if (!num.HasValue && boundingBoxXYZ_0 != null)
		{
			double num3 = Math.Round((bool_5 ? (boundingBoxXYZ_0.Max.Y - boundingBoxXYZ_0.Min.Y) : (boundingBoxXYZ_0.Max.X - boundingBoxXYZ_0.Min.X)) * 304.8 / 5.0) * 5.0;
			if (num3 >= 100.0 && num3 <= 1500.0)
			{
				num = num3;
			}
		}
		if (!num2.HasValue && boundingBoxXYZ_0 != null)
		{
			double num4 = Math.Round((boundingBoxXYZ_0.Max.Z - boundingBoxXYZ_0.Min.Z) * 304.8 / 5.0) * 5.0;
			if (num4 >= 100.0 && num4 <= 2500.0)
			{
				num2 = num4;
			}
		}
		double_0 = Math.Round(num ?? 200.0, 0);
		double_1 = Math.Round(num2 ?? 300.0, 0);
		if (!(double_0 < 100.0) && double_1 >= 100.0)
		{
			string_6 = $"({double_0:F0}x{double_1:F0})";
		}
	}

	private void CgDiTQ4o9va(Element element_0, MongDonFootingItem mongDonFootingItem_0)
	{
		try
		{
			foreach (Rebar item in (from Rebar r in new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(Rebar))
				where r.GetHostId() == element_0.Id
				select r).ToList())
			{
				Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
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
						goto IL_0075;
					}
				}
				obj = "";
				goto IL_0075;
				IL_0075:
				string text = (string)obj;
				if (!(OqKiPfT1STM.GetElement(item.GetTypeId()) is RebarBarType rebarBarType))
				{
					continue;
				}
				double value = Math.Round(UnitUtils.ConvertFromInternalUnits(rebarBarType.BarModelDiameter, UnitTypeId.Millimeters), 0);
				double num = ((item.MaxSpacing <= 0.0) ? 150.0 : Math.Round(UnitUtils.ConvertFromInternalUnits(item.MaxSpacing, UnitTypeId.Millimeters), 0));
				if (text.IndexOf("PX", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (text.IndexOf("PY", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						mongDonFootingItem_0.BottomYDia = $"Ø{value:F0}";
						mongDonFootingItem_0.BottomYSpacing = num;
					}
				}
				else
				{
					mongDonFootingItem_0.BottomXDia = $"Ø{value:F0}";
					mongDonFootingItem_0.BottomXSpacing = num;
				}
			}
		}
		catch
		{
		}
	}

	public void TIdiT6Y8kja(UIDocument uidocument_1)
	{
		fkQiP2ifK3B = uidocument_1;
		OqKiPfT1STM = uidocument_1.Document;
		try
		{
			SetWindowVisibilityAction?.Invoke(obj: false);
			SelectionPromptBanner.Show("CHỌN MÓNG ĐƠN, CỘT & DẦM TRÊN MẶT BẰNG", "Quét chọn cụm Móng Đơn (kèm Cột và Dầm/Đà kiềng) để tự động nhận diện đầy đủ thông số hình học & lệch tâm", "Nhấn Finish trên thanh Options (hoặc ESC) để hoàn tất");
			IList<Reference> list = null;
			try
			{
				list = uidocument_1.Selection.PickObjects(ObjectType.Element, new MongDonElementSelectionFilter(), "Quét chọn Móng Đơn, Cột và Dầm móng trên mặt bằng");
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				return;
			}
			if (list == null || list.Count <= 0)
			{
				return;
			}
			List<Element> source = (from reference_0 in list
				select OqKiPfT1STM.GetElement(reference_0) into e
				where e != null && e.Category != null
				select e).ToList();
			List<Element> list2 = source.Where(f3hiTjxKGho).ToList();
			List<Element> list3 = source.Where((Element e) => e.Category.Id.bqynAg4Pog4() == -2001330L).ToList();
			List<Element> list_ = source.Where((Element e) => e.Category.Id.bqynAg4Pog4() == -2001320L).ToList();
			if (list2.Count == 0 && list3.Count > 0)
			{
				List<Element> source2 = new FilteredElementCollector(OqKiPfT1STM).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().Where(f3hiTjxKGho)
					.ToList();
				foreach (Element item in list3)
				{
					BoundingBoxXYZ alxRGTiNxnV = item.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (alxRGTiNxnV != null)
					{
						Element veLRG3cLuvv = source2.FirstOrDefault((Element f) =>
						{
							BoundingBoxXYZ boundingBoxXYZ = f.get_BoundingBox((Autodesk.Revit.DB.View)null);
							return boundingBoxXYZ != null && alxRGTiNxnV.Max.X >= boundingBoxXYZ.Min.X - 0.3 && alxRGTiNxnV.Min.X <= boundingBoxXYZ.Max.X + 0.3 && alxRGTiNxnV.Max.Y >= boundingBoxXYZ.Min.Y - 0.3 && alxRGTiNxnV.Min.Y <= boundingBoxXYZ.Max.Y + 0.3 && alxRGTiNxnV.Min.Z <= boundingBoxXYZ.Max.Z + 3.5 && alxRGTiNxnV.Max.Z >= boundingBoxXYZ.Min.Z - 0.5;
						});
						if (veLRG3cLuvv != null && !list2.Any((Element x) => x.Id == veLRG3cLuvv.Id))
						{
							list2.Add(veLRG3cLuvv);
						}
					}
				}
			}
			if (list2.Count > 0)
			{
				A4QiTNiIUbP(list2, list3, list_);
				Wp8iT9cnBdu();
			}
		}
		catch (Exception ex2)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", ex2.Message);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			SetWindowVisibilityAction?.Invoke(obj: true);
		}
	}

	public void BVsiTrMutCe(UIDocument uidocument_1)
	{
		fkQiP2ifK3B = uidocument_1;
		OqKiPfT1STM = uidocument_1.Document;
		MongDonFootingItem selectedFootingGroup = SelectedFootingGroup;
		if (selectedFootingGroup == null || selectedFootingGroup.ElementIds == null || selectedFootingGroup.ElementIds.Count == 0)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Vui lòng bấm 'Chọn móng' để chọn móng đơn trong mô hình Revit trước khi tạo thép 3D.");
			return;
		}
		try
		{
			int num = 0;
			using (Transaction transaction = new Transaction(OqKiPfT1STM, "HT: Bố trí thép 3D Móng đơn " + selectedFootingGroup.Mark))
			{
				transaction.Start();
				string diameter = "D" + new string((selectedFootingGroup.BottomXDia ?? "10").Where(char.IsDigit).ToArray());
				string diameter2 = "D" + new string((selectedFootingGroup.BottomYDia ?? "10").Where(char.IsDigit).ToArray());
				foreach (ElementId elementId in selectedFootingGroup.ElementIds)
				{
					Element a5ORGPHXrTd = OqKiPfT1STM.GetElement(elementId);
					if (a5ORGPHXrTd != null)
					{
						List<ElementId> list = (from Rebar r in new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(Rebar))
							where r.GetHostId() == a5ORGPHXrTd.Id
							select r.Id).ToList();
						if (list.Count > 0)
						{
							OqKiPfT1STM.Delete(list);
						}
						MongDonModel u4dk9mCavXAy0wa0UCbX_ = new MongDonModel
						{
							Width = selectedFootingGroup.WidthB,
							Length = selectedFootingGroup.LengthL,
							Height = selectedFootingGroup.TotalFootingH,
							H1 = selectedFootingGroup.BaseRectH1,
							H2 = selectedFootingGroup.ChamferH2
						};
						MongDonFoundationItem mongDonFoundationItem2 = new MongDonFoundationItem
						{
							IdValue = a5ORGPHXrTd.Id.bqynAg4Pog4(),
							Name = a5ORGPHXrTd.Name,
							Mark = selectedFootingGroup.Mark,
							Width = selectedFootingGroup.WidthB,
							Length = selectedFootingGroup.LengthL,
							Height = selectedFootingGroup.TotalFootingH,
							H1 = selectedFootingGroup.BaseRectH1,
							H2 = selectedFootingGroup.ChamferH2,
							Cover = (int)Math.Round(selectedFootingGroup.CoverMm)
						};
						bool flag = selectedFootingGroup.IsHookFootingRebar && selectedFootingGroup.BottomXHookMm > 1.0;
						bool flag2 = selectedFootingGroup.IsHookFootingRebar && selectedFootingGroup.BottomYHookMm > 1.0;
						mongDonFoundationItem2.BottomX.Diameter = diameter;
						mongDonFoundationItem2.BottomX.Spacing = selectedFootingGroup.BottomXSpacing;
						mongDonFoundationItem2.BottomX.HasLeftHook = flag;
						mongDonFoundationItem2.BottomX.HasRightHook = flag;
						mongDonFoundationItem2.BottomX.LeftHookLength = ((!flag) ? 0.0 : selectedFootingGroup.BottomXHookMm);
						mongDonFoundationItem2.BottomX.RightHookLength = ((!flag) ? 0.0 : selectedFootingGroup.BottomXHookMm);
						mongDonFoundationItem2.BottomY.Diameter = diameter2;
						mongDonFoundationItem2.BottomY.Spacing = selectedFootingGroup.BottomYSpacing;
						mongDonFoundationItem2.BottomY.HasLeftHook = flag2;
						mongDonFoundationItem2.BottomY.HasRightHook = flag2;
						mongDonFoundationItem2.BottomY.LeftHookLength = ((!flag2) ? 0.0 : selectedFootingGroup.BottomYHookMm);
						mongDonFoundationItem2.BottomY.RightHookLength = ((!flag2) ? 0.0 : selectedFootingGroup.BottomYHookMm);
						new MongDonRebarGenerator(OqKiPfT1STM, a5ORGPHXrTd, u4dk9mCavXAy0wa0UCbX_, mongDonFoundationItem2).MJnCEndrcG5();
						num++;
					}
				}
				transaction.Commit();
			}
			StatusMessage = $"Đã tạo/cập nhật thép 3D cho {num} móng thuộc nhóm {selectedFootingGroup.Mark}.";
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", StatusMessage);
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Lỗi tạo thép 3D móng đơn: " + ex.Message);
		}
	}

	public void u8PiTXB2KFY(UIDocument uidocument_1)
	{
		fkQiP2ifK3B = uidocument_1;
		OqKiPfT1STM = uidocument_1.Document;
		try
		{
			ViewDrafting viewDrafting = MongDonCadExporter.gWaiBb5KyTm(fkQiP2ifK3B, SelectedFootingGroup, lsSiPIZD4js, PreviewMode, wr6iT0evs7K());
			D8diTzeZR9w();
			if (viewDrafting != null)
			{
				StatusMessage = "Đã xuất thành công ra Drafting View: " + viewDrafting.Name;
				Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Đã tạo/cập nhật thành công Drafting View:\n• " + viewDrafting.Name);
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Lỗi xuất Drafting View: " + ex.Message);
		}
	}

	private string wr6iT0evs7K()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongDon");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
		return ConfigFolderPath;
	}

	private string BiGiT2adKrA(string string_5)
	{
		if (string.IsNullOrEmpty(string_5))
		{
			string_5 = "Default";
		}
		return Path.Combine(wr6iT0evs7K(), string_5 + ".json");
	}

	private void c0SiTfEmG1X()
	{
		try
		{
			string path = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongDon"), "machine.json");
			if (File.Exists(path))
			{
				string value = File.ReadAllText(path, Encoding.UTF8);
				var anonymousTypeObject = new
				{
					ConfigFolderPath = ""
				};
				var anon = JsonConvert.DeserializeAnonymousType(value, anonymousTypeObject);
				if (!string.IsNullOrEmpty(anon.ConfigFolderPath) && Directory.Exists(anon.ConfigFolderPath))
				{
					ConfigFolderPath = anon.ConfigFolderPath;
				}
			}
		}
		catch
		{
		}
	}

	private void YWMiTIJdeZ5()
	{
		LQBiRwmKFtj = true;
		try
		{
			string selectedConfigName = SelectedConfigName;
			SavedConfigs.Clear();
			string path = wr6iT0evs7K();
			if (Directory.Exists(path))
			{
				foreach (string item in from f in Directory.GetFiles(path, "*.json")
					where !Path.GetFileName(f).Equals("machine.json", StringComparison.OrdinalIgnoreCase)
					select f)
				{
					SavedConfigs.Add(Path.GetFileNameWithoutExtension(item));
				}
			}
			if (!SavedConfigs.Contains("Default"))
			{
				SavedConfigs.Insert(0, "Default");
			}
			if (string.IsNullOrEmpty(selectedConfigName) || !SavedConfigs.Contains(selectedConfigName))
			{
				if (string.IsNullOrEmpty(SelectedConfigName))
				{
					SelectedConfigName = "Default";
				}
			}
			else
			{
				SelectedConfigName = selectedConfigName;
			}
			ohYiRQaUeqv = (SavedConfigs.Contains(SelectedConfigName) ? SelectedConfigName : null);
			OnPropertyChanged("SelectedConfigItem");
		}
		finally
		{
			LQBiRwmKFtj = false;
		}
	}

	private bool HLOiTyOA5jO(string string_5)
	{
		try
		{
			string path = BiGiT2adKrA(string_5);
			string directoryName = Path.GetDirectoryName(path);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			string contents = JsonConvert.SerializeObject(lsSiPIZD4js, Formatting.Indented);
			File.WriteAllText(path, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			return true;
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
			return false;
		}
	}

	private McnMongDonSettings a5diTSkQIlp(string string_5)
	{
		try
		{
			string path = BiGiT2adKrA(string_5);
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<McnMongDonSettings>(File.ReadAllText(path, Encoding.UTF8)) ?? new McnMongDonSettings();
			}
		}
		catch
		{
		}
		return new McnMongDonSettings();
	}

	private void SkeiTWhKYIB(object object_3)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, Strings.Common_Msg_PleaseEnterTemplateName);
			return;
		}
		if (SavedConfigs.Contains(SelectedConfigName))
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_TemplateExists, SelectedConfigName));
			return;
		}
		l3QiTa7d6MN();
		if (HLOiTyOA5jO(SelectedConfigName))
		{
			if (!SavedConfigs.Contains(SelectedConfigName))
			{
				SavedConfigs.Add(SelectedConfigName);
			}
			LQBiRwmKFtj = true;
			SelectedConfigItem = SelectedConfigName;
			LQBiRwmKFtj = false;
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_CreatedTemplate, SelectedConfigName));
		}
	}

	private void byjiT846lQI(object object_3)
	{
		if (string.IsNullOrEmpty(SelectedConfigName) || SelectedConfigName == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show("Warning", Strings.Common_Msg_CannotDeleteDefaultConfig);
			return;
		}
		string path = BiGiT2adKrA(SelectedConfigName);
		if (File.Exists(path) && Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Confirm, string.Format(Strings.Common_Msg_ConfirmDeleteTemplate, SelectedConfigName), TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
		{
			File.Delete(path);
			YWMiTIJdeZ5();
			SelectedConfigItem = "Default";
		}
	}

	private void J4fiT5Imelv(object object_3)
	{
		try
		{
			using OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "JSON Files (*.json)|*.json";
			openFileDialog.Title = "Import Template";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
				File.Copy(openFileDialog.FileName, BiGiT2adKrA(fileNameWithoutExtension), overwrite: true);
				YWMiTIJdeZ5();
				SelectedConfigItem = fileNameWithoutExtension;
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorImport + ex.Message);
		}
	}

	private void K4tiTu74lB1(object object_3)
	{
		try
		{
			if (string.IsNullOrEmpty(SelectedConfigName))
			{
				return;
			}
			using SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "JSON Files (*.json)|*.json";
			saveFileDialog.FileName = SelectedConfigName + ".json";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				string text = BiGiT2adKrA(SelectedConfigName);
				if (!File.Exists(text))
				{
					jAKiTK3xvpB(null);
					text = BiGiT2adKrA(SelectedConfigName);
				}
				if (File.Exists(text))
				{
					File.Copy(text, saveFileDialog.FileName, overwrite: true);
				}
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_ErrorExport + ex.Message);
		}
	}

	private void POiiT1WKXBU(object object_3)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num > 0)
			{
				LQBiRwmKFtj = true;
				SavedConfigs.Move(num, num - 1);
				LQBiRwmKFtj = false;
			}
		}
	}

	private void hMHiT7dxKtT(object object_3)
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			int num = SavedConfigs.IndexOf(SelectedConfigName);
			if (num >= 0 && num < SavedConfigs.Count - 1)
			{
				LQBiRwmKFtj = true;
				SavedConfigs.Move(num, num + 1);
				LQBiRwmKFtj = false;
			}
		}
	}

	private void CqWiTOex2Eu()
	{
		IOrderedEnumerable<DimensionType> source = from DimensionType x in new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear
			orderby x.Name
			select x;
		DimensionTypes = new ObservableCollection<ElementDisplayItem<DimensionType>>(source.Select((DimensionType x) => new ElementDisplayItem<DimensionType>(x.Name, x)));
		IOrderedEnumerable<FamilySymbol> source2 = from FamilySymbol x in new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_RebarTags)
			orderby x.Name
			select x;
		TagTypes = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(source2.Select((FamilySymbol x) => new ElementDisplayItem<FamilySymbol>(x.Name, x)));
		Category category = OqKiPfT1STM.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
		if (category != null)
		{
			IOrderedEnumerable<GraphicsStyle> source3 = from Category c in category.SubCategories
				select c.GetGraphicsStyle(GraphicsStyleType.Projection) into gs
				where gs != null
				orderby gs.Name
				select gs;
			LineStyles = new ObservableCollection<ElementDisplayItem<GraphicsStyle>>(source3.Select((GraphicsStyle x) => new ElementDisplayItem<GraphicsStyle>(x.Name, x)));
		}
		else
		{
			LineStyles = new ObservableCollection<ElementDisplayItem<GraphicsStyle>>();
		}
		IOrderedEnumerable<SpotDimensionType> source4 = from SpotDimensionType x in new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(SpotDimensionType))
			orderby x.Name
			select x;
		SpotElevationTypes = new ObservableCollection<ElementDisplayItem<SpotDimensionType>>(source4.Select((SpotDimensionType x) => new ElementDisplayItem<SpotDimensionType>(x.Name, x)));
		IOrderedEnumerable<FamilySymbol> source5 = from FamilySymbol x in new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			orderby x.FamilyName + " : " + x.Name
			select x;
		DetailFamilies = new ObservableCollection<ElementDisplayItem<FamilySymbol>>(source5.Select((FamilySymbol x) => new ElementDisplayItem<FamilySymbol>(x.FamilyName + " : " + x.Name, x)));
		BendingDetailTypes = new ObservableCollection<ElementDisplayItem<Element>>();
		try
		{
			Type type = null;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int num = 0; num < assemblies.Length; num++)
			{
				type = assemblies[num].GetType("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
				if (type != null)
				{
					break;
				}
			}
			if (!(type != null))
			{
				return;
			}
			foreach (Element item in (from x in new FilteredElementCollector(OqKiPfT1STM).OfClass(type)
				orderby x.Name
				select x).ToList())
			{
				BendingDetailTypes.Add(new ElementDisplayItem<Element>(item.Name, item));
			}
		}
		catch
		{
		}
	}

	private void ljxiTqFDllb()
	{
		tboiPyVTSV6 = true;
		try
		{
			lsSiPIZD4js = a5diTSkQIlp(SelectedConfigName);
			iItiTgKMOHA();
		}
		finally
		{
			tboiPyVTSV6 = false;
		}
		Wp8iT9cnBdu();
	}

	private void iItiTgKMOHA()
	{
		OnPropertyChanged("ActiveMainTabIndex");
		OnPropertyChanged("PreviewModeIndex");
		OnPropertyChanged("IsPreviewAll");
		OnPropertyChanged("IsPreviewPlan");
		OnPropertyChanged("IsPreviewSection");
		OnPropertyChanged("IsPreviewSchedule");
		OnPropertyChanged("IncludeRebarSchedule");
		OnPropertyChanged("DrawingScale");
		OnPropertyChanged("SectionCutOffsetMm");
		OnPropertyChanged("Section22CutOffsetMm");
		OnPropertyChanged("Section11FarClipMm");
		OnPropertyChanged("Section22FarClipMm");
		OnPropertyChanged("ColumnSectionAACutOffsetMm");
		OnPropertyChanged("IsSectionHorizontal");
		OnPropertyChanged("IsSectionVertical");
		OnPropertyChanged("FlipSectionDirection");
		OnPropertyChanged("FlipSection22Direction");
		OnPropertyChanged("ShowPlanLeanConcreteHatch");
		OnPropertyChanged("ShowPlanChamferLines");
		OnPropertyChanged("ShowPlanColumnHatch");
		OnPropertyChanged("ShowPlanRebarCallouts");
		OnPropertyChanged("ShowPlanSectionSymbol");
		OnPropertyChanged("ShowPlanGrids");
		OnPropertyChanged("ShowPlanDimLayer1");
		OnPropertyChanged("ShowPlanDimLayer2");
		OnPropertyChanged("ShowPlanDimLayer3");
		OnPropertyChanged("PlanDimOffsetMm");
		OnPropertyChanged("PlanDimRowStepMm");
		OnPropertyChanged("PlanBdOffsetFromEdgeMm");
		OnPropertyChanged("ShowNaturalGroundLine");
		OnPropertyChanged("NaturalGroundLabel");
		OnPropertyChanged("LeanConcreteNoteLabel");
		OnPropertyChanged("ShowSectionElevations");
		OnPropertyChanged("ElevationZeroText");
		OnPropertyChanged("ElevationGroundText");
		OnPropertyChanged("ElevationNeckTopText");
		OnPropertyChanged("ElevationFootingBottomText");
		OnPropertyChanged("ShowSectionCombLeader");
		OnPropertyChanged("ShowSection11");
		OnPropertyChanged("ShowSection22");
		OnPropertyChanged("ShowSectionAA");
		OnPropertyChanged("SectionDimOffsetMm");
		OnPropertyChanged("SectionDimRowStepMm");
		OnPropertyChanged("IsCreateDimHeight");
		OnPropertyChanged("IsCreateDimBottom");
		OnPropertyChanged("DimOffsetHeight");
		OnPropertyChanged("DimOffsetBottom");
		OnPropertyChanged("IsCreateSpotElevation");
		OnPropertyChanged("ElevationOffsetX");
		OnPropertyChanged("IsTagTopRebar");
		OnPropertyChanged("IsTagBottomRebar");
		OnPropertyChanged("IsTagSideRebar");
		OnPropertyChanged("IsTagVerticalRebar");
		OnPropertyChanged("TagOffsetX");
		OnPropertyChanged("TagStepY");
		OnPropertyChanged("TagTopParallelOffsetY");
		OnPropertyChanged("TagTopDotOffsetY");
		OnPropertyChanged("TagBotParallelOffsetY");
		OnPropertyChanged("TagBotDotOffsetY");
		OnPropertyChanged("TagSideOffsetY");
		OnPropertyChanged("TagVerticalOffsetY");
		OnPropertyChanged("TopLayerComment");
		OnPropertyChanged("BottomLayerComment");
		OnPropertyChanged("SideHorizontalLayerComment");
		OnPropertyChanged("SideVerticalLayerComment");
		OnPropertyChanged("ConstructionLayerComment");
		OnPropertyChanged("IsCreateBreakLine");
		OnPropertyChanged("BreakLineColumnOffset");
		OnPropertyChanged("BreakLineBeamOffset");
		OnPropertyChanged("CleanupTags");
		OnPropertyChanged("CleanupDimensions");
		OnPropertyChanged("CleanupDetailLines");
		OnPropertyChanged("CleanupDetailComponents");
		if (DimensionTypes != null && DimensionTypes.Any())
		{
			SelectedDimensionType = DimensionTypes.FirstOrDefault((ElementDisplayItem<DimensionType> elementDisplayItem_7) => elementDisplayItem_7.DisplayName == lsSiPIZD4js.SelectedDimTypeName) ?? DimensionTypes.First();
		}
		if (TagTypes != null && TagTypes.Any())
		{
			SelectedMainTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_7) => elementDisplayItem_7.DisplayName == lsSiPIZD4js.SelectedMainTagTypeName) ?? TagTypes.First();
			SelectedSideTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_7) => elementDisplayItem_7.DisplayName == lsSiPIZD4js.SelectedSideTagTypeName) ?? TagTypes.First();
			SelectedVerticalTagType = TagTypes.FirstOrDefault((ElementDisplayItem<FamilySymbol> elementDisplayItem_7) => elementDisplayItem_7.DisplayName == lsSiPIZD4js.SelectedVerticalTagTypeName) ?? TagTypes.First();
		}
		if (SpotElevationTypes != null && SpotElevationTypes.Any())
		{
			SelectedSpotElevationType = SpotElevationTypes.FirstOrDefault((ElementDisplayItem<SpotDimensionType> elementDisplayItem_7) => elementDisplayItem_7.DisplayName == lsSiPIZD4js.SelectedSpotElevationTypeName) ?? SpotElevationTypes.First();
		}
		if (BendingDetailTypes != null && BendingDetailTypes.Any())
		{
			SelectedBdType = BendingDetailTypes.FirstOrDefault((ElementDisplayItem<Element> elementDisplayItem_7) => elementDisplayItem_7.DisplayName == lsSiPIZD4js.SelectedBdTypeName) ?? BendingDetailTypes.First();
		}
		if (DetailFamilies != null && DetailFamilies.Any())
		{
			string RpnRGb4RRmZ = lsSiPIZD4js.BreakLineFamilyName;
			string breakLineFamilyTypeName = lsSiPIZD4js.BreakLineFamilyTypeName;
			string DpsRGDFTZyB = ((!string.IsNullOrEmpty(breakLineFamilyTypeName)) ? (RpnRGb4RRmZ + " : " + breakLineFamilyTypeName) : "");
			SelectedBreakLineFamily = DetailFamilies.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName == DpsRGDFTZyB) ?? DetailFamilies.FirstOrDefault((ElementDisplayItem<FamilySymbol> x) => x.DisplayName.StartsWith(RpnRGb4RRmZ ?? "")) ?? DetailFamilies.FirstOrDefault();
		}
		if (AvailableRevitPlanFamilyTypes != null && AvailableRevitPlanFamilyTypes.Any())
		{
			SelectedRevitPlanFamilyType = AvailableRevitPlanFamilyTypes.FirstOrDefault((MongDonViewFamilyTypeOption mongDonViewFamilyTypeOption_3) => mongDonViewFamilyTypeOption_3.DisplayName == lsSiPIZD4js.SelectedRevitPlanFamilyTypeName) ?? AvailableRevitPlanFamilyTypes.FirstOrDefault((MongDonViewFamilyTypeOption x) => x.ViewFamily == ViewFamily.StructuralPlan) ?? AvailableRevitPlanFamilyTypes.First();
		}
		if (AvailableRevitSectionFamilyTypes != null && AvailableRevitSectionFamilyTypes.Any())
		{
			SelectedRevitSectionFamilyType = AvailableRevitSectionFamilyTypes.FirstOrDefault((MongDonViewFamilyTypeOption mongDonViewFamilyTypeOption_3) => mongDonViewFamilyTypeOption_3.DisplayName == lsSiPIZD4js.SelectedRevitSectionFamilyTypeName) ?? AvailableRevitSectionFamilyTypes.FirstOrDefault((MongDonViewFamilyTypeOption x) => x.ViewFamily == ViewFamily.Detail) ?? AvailableRevitSectionFamilyTypes.First();
			SelectedRevitColumnSectionFamilyType = AvailableRevitSectionFamilyTypes.FirstOrDefault((MongDonViewFamilyTypeOption mongDonViewFamilyTypeOption_3) => mongDonViewFamilyTypeOption_3.DisplayName == lsSiPIZD4js.SelectedRevitColumnSectionFamilyTypeName) ?? AvailableRevitSectionFamilyTypes.FirstOrDefault((MongDonViewFamilyTypeOption x) => x.ViewFamily == ViewFamily.Detail) ?? AvailableRevitSectionFamilyTypes.First();
		}
		if (AvailableRevitPlanViewTemplates != null && AvailableRevitPlanViewTemplates.Any())
		{
			MongDonViewTemplateOption selectedRevitPlanViewTemplate = AvailableRevitPlanViewTemplates.FirstOrDefault((MongDonViewTemplateOption mongDonViewTemplateOption_4) => mongDonViewTemplateOption_4.Name == lsSiPIZD4js.SelectedRevitPlanViewTemplateName && mongDonViewTemplateOption_4.ViewId != ElementId.InvalidElementId) ?? AvailableRevitPlanViewTemplates.FirstOrDefault((MongDonViewTemplateOption x) =>
			{
				if (x.Name.IndexOf("MB", StringComparison.OrdinalIgnoreCase) < 0)
				{
					return false;
				}
				return x.Name.IndexOf("Móng Đơn", StringComparison.OrdinalIgnoreCase) >= 0 || x.Name.IndexOf("Mong Don", StringComparison.OrdinalIgnoreCase) >= 0 || x.Name.IndexOf("Móng", StringComparison.OrdinalIgnoreCase) >= 0;
			}) ?? AvailableRevitPlanViewTemplates.FirstOrDefault((MongDonViewTemplateOption mongDonViewTemplateOption_4) => mongDonViewTemplateOption_4.Name == lsSiPIZD4js.SelectedRevitPlanViewTemplateName) ?? AvailableRevitPlanViewTemplates.First();
			SelectedRevitPlanViewTemplate = selectedRevitPlanViewTemplate;
		}
		if (AvailableRevitSectionViewTemplates == null || !AvailableRevitSectionViewTemplates.Any())
		{
			return;
		}
		MongDonViewTemplateOption selectedRevitSectionViewTemplate = AvailableRevitSectionViewTemplates.FirstOrDefault((MongDonViewTemplateOption mongDonViewTemplateOption_4) => mongDonViewTemplateOption_4.Name == lsSiPIZD4js.SelectedRevitSectionViewTemplateName && mongDonViewTemplateOption_4.ViewId != ElementId.InvalidElementId) ?? AvailableRevitSectionViewTemplates.FirstOrDefault((MongDonViewTemplateOption x) => x.Name.IndexOf("MC", StringComparison.OrdinalIgnoreCase) >= 0 && (x.Name.IndexOf("Móng Đơn", StringComparison.OrdinalIgnoreCase) >= 0 || x.Name.IndexOf("Mong Don", StringComparison.OrdinalIgnoreCase) >= 0 || x.Name.IndexOf("Móng", StringComparison.OrdinalIgnoreCase) >= 0)) ?? AvailableRevitSectionViewTemplates.FirstOrDefault((MongDonViewTemplateOption mongDonViewTemplateOption_4) => mongDonViewTemplateOption_4.Name == lsSiPIZD4js.SelectedRevitSectionViewTemplateName) ?? AvailableRevitSectionViewTemplates.First();
		SelectedRevitSectionViewTemplate = selectedRevitSectionViewTemplate;
		MongDonViewTemplateOption selectedRevitColumnSectionViewTemplate = AvailableRevitSectionViewTemplates.FirstOrDefault((MongDonViewTemplateOption mongDonViewTemplateOption_4) => mongDonViewTemplateOption_4.Name == lsSiPIZD4js.SelectedRevitColumnSectionViewTemplateName && mongDonViewTemplateOption_4.ViewId != ElementId.InvalidElementId) ?? AvailableRevitSectionViewTemplates.FirstOrDefault((MongDonViewTemplateOption x) =>
		{
			if (x.Name.IndexOf("MCN", StringComparison.OrdinalIgnoreCase) < 0 && x.Name.IndexOf("MC", StringComparison.OrdinalIgnoreCase) < 0)
			{
				return false;
			}
			return x.Name.IndexOf("Cột", StringComparison.OrdinalIgnoreCase) >= 0 || x.Name.IndexOf("Cot", StringComparison.OrdinalIgnoreCase) >= 0;
		}) ?? AvailableRevitSectionViewTemplates.FirstOrDefault((MongDonViewTemplateOption mongDonViewTemplateOption_4) => mongDonViewTemplateOption_4.Name == lsSiPIZD4js.SelectedRevitColumnSectionViewTemplateName) ?? AvailableRevitSectionViewTemplates.First();
		SelectedRevitColumnSectionViewTemplate = selectedRevitColumnSectionViewTemplate;
	}

	private void l3QiTa7d6MN()
	{
		t0LiTMIU1H0();
		if (!(lsSiPIZD4js.SectionDimOffsetMm <= 0.0))
		{
			lsSiPIZD4js.DimOffsetHeight = lsSiPIZD4js.SectionDimOffsetMm;
			lsSiPIZD4js.DimOffsetBottom = lsSiPIZD4js.SectionDimOffsetMm;
		}
		lsSiPIZD4js.SelectedDimTypeName = SelectedDimensionType?.DisplayName;
		lsSiPIZD4js.SelectedMainTagTypeName = SelectedMainTagType?.DisplayName;
		lsSiPIZD4js.SelectedSideTagTypeName = SelectedSideTagType?.DisplayName;
		lsSiPIZD4js.SelectedVerticalTagTypeName = SelectedVerticalTagType?.DisplayName;
		lsSiPIZD4js.SelectedSpotElevationTypeName = SelectedSpotElevationType?.DisplayName;
		McnMongDonSettings mcnMongDonSettings = lsSiPIZD4js;
		ElementDisplayItem<Element> selectedBdType = SelectedBdType;
		object obj;
		if (selectedBdType != null)
		{
			obj = selectedBdType.DisplayName;
			if (obj != null)
			{
				goto IL_00c8;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_00c8;
		IL_0173:
		McnMongDonSettings mcnMongDonSettings2;
		object obj2;
		mcnMongDonSettings2.SelectedRevitSectionViewTemplateName = (string)obj2;
		McnMongDonSettings mcnMongDonSettings3 = lsSiPIZD4js;
		MongDonViewTemplateOption selectedRevitColumnSectionViewTemplate = SelectedRevitColumnSectionViewTemplate;
		object obj3;
		if (selectedRevitColumnSectionViewTemplate == null)
		{
			obj3 = null;
		}
		else
		{
			obj3 = selectedRevitColumnSectionViewTemplate.Name;
			if (obj3 != null)
			{
				goto IL_0193;
			}
		}
		obj3 = "<Không áp dụng>";
		goto IL_0193;
		IL_00e7:
		McnMongDonSettings mcnMongDonSettings4;
		object obj4;
		mcnMongDonSettings4.SelectedRevitPlanFamilyTypeName = (string)obj4;
		McnMongDonSettings mcnMongDonSettings5 = lsSiPIZD4js;
		MongDonViewFamilyTypeOption selectedRevitSectionFamilyType = SelectedRevitSectionFamilyType;
		object obj5;
		if (selectedRevitSectionFamilyType != null)
		{
			obj5 = selectedRevitSectionFamilyType.DisplayName;
			if (obj5 != null)
			{
				goto IL_010c;
			}
		}
		else
		{
			obj5 = null;
		}
		obj5 = "";
		goto IL_010c;
		IL_00c8:
		mcnMongDonSettings.SelectedBdTypeName = (string)obj;
		mcnMongDonSettings4 = lsSiPIZD4js;
		MongDonViewFamilyTypeOption selectedRevitPlanFamilyType = SelectedRevitPlanFamilyType;
		if (selectedRevitPlanFamilyType == null)
		{
			obj4 = null;
		}
		else
		{
			obj4 = selectedRevitPlanFamilyType.DisplayName;
			if (obj4 != null)
			{
				goto IL_00e7;
			}
		}
		obj4 = "";
		goto IL_00e7;
		IL_010c:
		mcnMongDonSettings5.SelectedRevitSectionFamilyTypeName = (string)obj5;
		McnMongDonSettings mcnMongDonSettings6 = lsSiPIZD4js;
		MongDonViewFamilyTypeOption selectedRevitColumnSectionFamilyType = SelectedRevitColumnSectionFamilyType;
		object obj6;
		if (selectedRevitColumnSectionFamilyType == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = selectedRevitColumnSectionFamilyType.DisplayName;
			if (obj6 != null)
			{
				goto IL_012b;
			}
		}
		obj6 = "";
		goto IL_012b;
		IL_0151:
		McnMongDonSettings mcnMongDonSettings7;
		object obj7;
		mcnMongDonSettings7.SelectedRevitPlanViewTemplateName = (string)obj7;
		mcnMongDonSettings2 = lsSiPIZD4js;
		MongDonViewTemplateOption selectedRevitSectionViewTemplate = SelectedRevitSectionViewTemplate;
		if (selectedRevitSectionViewTemplate != null)
		{
			obj2 = selectedRevitSectionViewTemplate.Name;
			if (obj2 != null)
			{
				goto IL_0173;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "<Không áp dụng>";
		goto IL_0173;
		IL_0193:
		mcnMongDonSettings3.SelectedRevitColumnSectionViewTemplateName = (string)obj3;
		FamilySymbol familySymbol = SelectedBreakLineFamily?.Element;
		if (familySymbol != null)
		{
			lsSiPIZD4js.BreakLineFamilyName = familySymbol.FamilyName;
			lsSiPIZD4js.BreakLineFamilyTypeName = familySymbol.Name;
		}
		return;
		IL_012b:
		mcnMongDonSettings6.SelectedRevitColumnSectionFamilyTypeName = (string)obj6;
		mcnMongDonSettings7 = lsSiPIZD4js;
		MongDonViewTemplateOption selectedRevitPlanViewTemplate = SelectedRevitPlanViewTemplate;
		if (selectedRevitPlanViewTemplate != null)
		{
			obj7 = selectedRevitPlanViewTemplate.Name;
			if (obj7 != null)
			{
				goto IL_0151;
			}
		}
		else
		{
			obj7 = null;
		}
		obj7 = "<Không áp dụng>";
		goto IL_0151;
	}

	private void jAKiTK3xvpB(object object_3)
	{
		l3QiTa7d6MN();
		if (string.IsNullOrEmpty(SelectedConfigName))
		{
			SelectedConfigName = "Default";
		}
		if (HLOiTyOA5jO(SelectedConfigName))
		{
			if (!SavedConfigs.Contains(SelectedConfigName))
			{
				SavedConfigs.Add(SelectedConfigName);
			}
			if (object_3 != null)
			{
				Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Notice, string.Format(Strings.Common_Msg_SavedConfig, SelectedConfigName));
			}
		}
	}

	private void Close(object obj)
	{
		CloseAction?.Invoke();
	}

	private void xwviTEtPOOG(object object_3)
	{
		jAKiTK3xvpB(null);
		DO1iPSos4rA.Request = McnMongDonRequestId.Execute;
		SKkiPWxqF2B.Raise();
	}

	public void SfQiT4v5Ynw(UIDocument uidocument_1)
	{
		fkQiP2ifK3B = uidocument_1;
		OqKiPfT1STM = uidocument_1.Document;
		try
		{
			McnMongDonAnnotator mcnMongDonAnnotator = new McnMongDonAnnotator(fkQiP2ifK3B, lsSiPIZD4js);
			if (!(OqKiPfT1STM.ActiveView is ViewSheet viewSheet))
			{
				mcnMongDonAnnotator.RinicXmOnJq();
				return;
			}
			List<ViewSection> list = new List<ViewSection>();
			foreach (ElementId allViewport in viewSheet.GetAllViewports())
			{
				if (OqKiPfT1STM.GetElement(allViewport) is Viewport viewport && OqKiPfT1STM.GetElement(viewport.ViewId) is ViewSection item)
				{
					list.Add(item);
				}
			}
			if (list.Count != 0)
			{
				foreach (ViewSection item2 in list)
				{
					mcnMongDonAnnotator.RinicXmOnJq(item2);
				}
				return;
			}
			Autodesk.Revit.UI.TaskDialog.Show(Strings.Common_Dialog_Warning, "Sheet này không có Section View nào.");
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Error", ex.Message);
		}
	}

	private void v0BiTo2LKVW(object object_3)
	{
		DO1iPSos4rA.Request = McnMongDonRequestId.ScanView;
		SKkiPWxqF2B.Raise();
	}

	public void GcmiTk0WLUY(UIDocument uidocument_1)
	{
		fkQiP2ifK3B = uidocument_1;
		OqKiPfT1STM = uidocument_1.Document;
		try
		{
			List<Element> list = new FilteredElementCollector(OqKiPfT1STM, OqKiPfT1STM.ActiveView.Id).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().Where(f3hiTjxKGho)
				.ToList();
			if (list.Count == 0)
			{
				list = new FilteredElementCollector(OqKiPfT1STM).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().Where(f3hiTjxKGho)
					.ToList();
			}
			if (list.Count > 0)
			{
				A4QiTNiIUbP(list);
				Wp8iT9cnBdu();
			}
			else
			{
				Autodesk.Revit.UI.TaskDialog.Show("Quét Móng Đơn", "Không tìm thấy cấu kiện Móng Đơn nào trong View / Mô hình.");
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Error", ex.Message);
		}
	}

	private void C9xiTAXIvRv(Autodesk.Revit.DB.View view_0, ViewFamilyType viewFamilyType_0, int int_0, ElementId elementId_0)
	{
		if (view_0 == null)
		{
			return;
		}
		bool num = elementId_0 != null && elementId_0 != ElementId.InvalidElementId;
		ElementId elementId = ElementId.InvalidElementId;
		if (num)
		{
			elementId = elementId_0;
		}
		else if (view_0.ViewTemplateId != null && view_0.ViewTemplateId != ElementId.InvalidElementId)
		{
			elementId = view_0.ViewTemplateId;
		}
		else if (viewFamilyType_0 != null && viewFamilyType_0.DefaultTemplateId != null && viewFamilyType_0.DefaultTemplateId != ElementId.InvalidElementId)
		{
			elementId = viewFamilyType_0.DefaultTemplateId;
		}
		EQEiRE83wNa[view_0.Id] = ElementId.InvalidElementId;
		try
		{
			view_0.ViewTemplateId = ElementId.InvalidElementId;
		}
		catch
		{
		}
		if (elementId != null && elementId != ElementId.InvalidElementId && view_0.Document.GetElement(elementId) is Autodesk.Revit.DB.View { IsTemplate: not false } view)
		{
			try
			{
				view_0.ApplyViewTemplateParameters(view);
			}
			catch (Exception ex)
			{
				aq6i3Y8JPPO("ApplyViewTemplateParameters '" + view.Name + "' loi: " + ex.Message);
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
			view_0.Scale = Math.Max(10, int_0);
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
		try
		{
			view_0.DisplayStyle = DisplayStyle.HLR;
		}
		catch
		{
		}
		dIhiTYRnSJL(view_0);
		try
		{
			Category category = Category.GetCategory(view_0.Document, BuiltInCategory.OST_Walls);
			if (category != null && view_0.CanCategoryBeHidden(category.Id))
			{
				view_0.SetCategoryHidden(category.Id, hide: true);
			}
		}
		catch
		{
		}
	}

	private void F6GiTFa65m6(Autodesk.Revit.DB.View view_0, ElementId elementId_0)
	{
		if (view_0 != null)
		{
			ElementId elementId = elementId_0;
			if ((elementId == null || elementId == ElementId.InvalidElementId) && EQEiRE83wNa.TryGetValue(view_0.Id, out var value))
			{
				elementId = value;
			}
			try
			{
				view_0.ViewTemplateId = ElementId.InvalidElementId;
			}
			catch
			{
			}
			dIhiTYRnSJL(view_0);
		}
	}

	private static void dIhiTYRnSJL(object object_3)
	{
		if (object_3 == null)
		{
			return;
		}
		BuiltInCategory[] array = new BuiltInCategory[13]
		{
			BuiltInCategory.OST_Rebar,
			BuiltInCategory.OST_RebarBendingDetails,
			BuiltInCategory.OST_RebarTags,
			BuiltInCategory.OST_Dimensions,
			BuiltInCategory.OST_DetailComponents,
			BuiltInCategory.OST_StructuralFoundation,
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_StructuralFraming,
			BuiltInCategory.OST_Grids,
			BuiltInCategory.OST_SpotElevations,
			BuiltInCategory.OST_TextNotes,
			BuiltInCategory.OST_Lines,
			BuiltInCategory.OST_Viewers
		};
		foreach (BuiltInCategory categoryId in array)
		{
			try
			{
				Category category = Category.GetCategory(((Element)object_3).Document, categoryId);
				if (category != null && ((Autodesk.Revit.DB.View)object_3).CanCategoryBeHidden(category.Id))
				{
					((Autodesk.Revit.DB.View)object_3).SetCategoryHidden(category.Id, false);
				}
			}
			catch
			{
			}
		}
	}

	private void c59iTdrJMDo()
	{
		if (hvRiRo8biIg != null)
		{
			return;
		}
		hvRiRo8biIg = new RebarScheduleViewModel("BẢNG THỐNG KÊ CỐT THÉP MÓNG ĐƠN", "TỔNG CỘNG KHỐI LƯỢNG THÉP MÓNG ĐƠN", "ThongKeThepMongDon_2D.xlsx");
		hvRiRo8biIg.RefreshFromDrawingRequested = () =>
		{
			lbri3V6HJ76(bool_5: true);
		};
		hvRiRo8biIg.OverridesChanged = (IReadOnlyList<RebarScheduleRowItem> ireadOnlyList_0) =>
		{
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(wr6iT0evs7K(), OqKiPfT1STM, "MONG_DON");
			object obj;
			if (ireadOnlyList_0 != null)
			{
				obj = (ireadOnlyList_0 as IList<RebarScheduleRowItem>) ?? ireadOnlyList_0.ToList();
			}
			else
			{
				IList<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
				obj = list;
			}
			IList<RebarScheduleRowItem> ilist_ = (IList<RebarScheduleRowItem>)obj;
			shopDomainSyncState.ScheduleOverrides = ShopDomainSyncService.PcesN29V71f(ilist_, shopDomainSyncState.ScheduleOverrides);
			ShopDomainSyncService.txQsNhpcOuh(wr6iT0evs7K(), OqKiPfT1STM, shopDomainSyncState);
		};
		hvRiRo8biIg.ResetOverridesRequested = () =>
		{
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(wr6iT0evs7K(), OqKiPfT1STM, "MONG_DON");
			shopDomainSyncState.ScheduleOverrides?.Clear();
			ShopDomainSyncService.txQsNhpcOuh(wr6iT0evs7K(), OqKiPfT1STM, shopDomainSyncState);
			lbri3V6HJ76(bool_5: false);
		};
		hvRiRo8biIg.ExportRevitScheduleRequested = (Window window_0, ScheduleExportRequest scheduleExportRequest_1) =>
		{
			if (scheduleExportRequest_1 != null)
			{
				if (scheduleExportRequest_1.Rows == null || scheduleExportRequest_1.Rows.Count == 0)
				{
					lbri3V6HJ76(bool_5: false);
					scheduleExportRequest_1.Rows = MongDonScheduleManagerVM.AllRows.ToList();
					if (scheduleExportRequest_1.CheckedComponentNames == null || scheduleExportRequest_1.CheckedComponentNames.Count == 0)
					{
						scheduleExportRequest_1.CheckedComponentNames = (from c in MongDonScheduleManagerVM.ComponentExportItems
							where c != null && c.IsChecked && !string.IsNullOrWhiteSpace(c.CompName)
							select c.CompName).ToList();
					}
				}
				rLMiRkoZgVL = scheduleExportRequest_1;
				jAKiTK3xvpB(null);
				DO1iPSos4rA.Request = McnMongDonRequestId.ExportScheduleDrafting;
				SKkiPWxqF2B.Raise();
			}
		};
		hvRiRo8biIg.UpdateRevitScheduleSheetsRequested = (Window window_0) =>
		{
			MongDonScheduleManagerVM.ExportRevitScheduleDraftingCommand?.Execute(window_0);
		};
	}

	private static string kYdiTpoT6TH(MongDonFootingItem mongDonFootingItem_0, string string_5)
	{
		if (mongDonFootingItem_0 != null && mongDonFootingItem_0.ElementIds != null && mongDonFootingItem_0.ElementIds.Count > 0)
		{
			long num = (from id in mongDonFootingItem_0.ElementIds
				select id.HRlnAakAwKx() into v
				where v > 0L
				select v).DefaultIfEmpty(0L).Min();
			if (num > 0L)
			{
				return $"ELEM:{num}";
			}
		}
		return "MARK:" + ShopDrawingNamingHelper.WOFsN9rLANE(string_5, "MD-1");
	}

	private static List<RebarScheduleRowItem> h4viTtXpED8(MongDonFootingItem mongDonFootingItem_0)
	{
		List<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
		if (mongDonFootingItem_0 != null)
		{
			List<MongDonRebarScheduleRow> list2 = MongDonRebarScheduleBuilder.TvciBiDD1WJ(mongDonFootingItem_0);
			if (list2 == null || list2.Count == 0)
			{
				return list;
			}
			string text = ShopDrawingNamingHelper.WOFsN9rLANE(mongDonFootingItem_0.Mark, "MD-1");
			int value = Math.Max(1, list2.FirstOrDefault()?.UnitCount ?? 1);
			list.Add(new RebarScheduleRowItem
			{
				IsGroupHeaderRow = true,
				CompName = text,
				StoryName = "MÓNG ĐƠN",
				GroupTitle = $"CẤU KIỆN: MÓNG {text} (SL: {value})"
			});
			{
				foreach (MongDonRebarScheduleRow item in list2)
				{
					if (item != null)
					{
						string text2 = item.BarLabel ?? "";
						string l1Text = ((item.SegA <= 0.0) ? "" : Math.Round(item.SegA).ToString("0", CultureInfo.InvariantCulture));
						string l2Text = ((item.SegB <= 0.0) ? "" : Math.Round(item.SegB).ToString("0", CultureInfo.InvariantCulture));
						string l3Text = ((item.SegC <= 0.0) ? "" : Math.Round(item.SegC).ToString("0", CultureInfo.InvariantCulture));
						List<double> list3 = new List<double>();
						if (!(item.SegA <= 0.0))
						{
							list3.Add(item.SegA);
						}
						if (!(item.SegB <= 0.0))
						{
							list3.Add(item.SegB);
						}
						if (!(item.SegC <= 0.0))
						{
							list3.Add(item.SegC);
						}
						list.Add(new RebarScheduleRowItem
						{
							CompName = text,
							StoryName = "MÓNG ĐƠN",
							BarMark = text2,
							OriginBarMark = text2,
							OriginKey = ShopDomainSyncService.jDOsNQmQaB8(text, "MÓNG ĐƠN", text2),
							ShapeCode = RebarShapeFormatter.voDsZ1Ajtcs(item.ShapeCode ?? "01"),
							DiaMm = Math.Max(6, (int)Math.Round(item.DiameterMm)),
							LengthMm = Math.Max(0.0, Math.Round(item.SingleLengthMm)),
							NumComps = Math.Max(1, item.UnitCount),
							CountPerComp = Math.Max(1, item.BarsPerUnit),
							L1Text = l1Text,
							L2Text = l2Text,
							L3Text = l3Text,
							CustomSegmentLengthsMm = list3
						});
					}
				}
				return list;
			}
		}
		return list;
	}

	public void D8diTzeZR9w()
	{
		if (hvRiRo8biIg != null)
		{
			lbri3V6HJ76(bool_5: false);
		}
	}

	public void lbri3V6HJ76(bool bool_5)
	{
		try
		{
			c59iTdrJMDo();
			object obj;
			if (FootingGroups != null && FootingGroups.Count > 0)
			{
				obj = FootingGroups.Where((MongDonFootingItem g) => g != null).ToList();
			}
			else
			{
				obj = ((SelectedFootingGroup != null) ? new List<MongDonFootingItem> { SelectedFootingGroup } : new List<MongDonFootingItem>());
			}
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(wr6iT0evs7K(), OqKiPfT1STM, "MONG_DON");
			List<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (MongDonFootingItem item in (List<MongDonFootingItem>)obj)
			{
				string text = ShopDrawingNamingHelper.WOFsN9rLANE(item.Mark, "MD-1");
				string text2 = kYdiTpoT6TH(item, text);
				hashSet.Add(text2);
				hashSet.Add(text);
				List<RebarScheduleRowItem> list2 = h4viTtXpED8(item);
				if (list2.Count > 0)
				{
					list.AddRange(list2);
					int int_ = list2.FirstOrDefault((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow)?.NumComps ?? 1;
					ShopDomainSyncService.mSEsN7Lfwu8(shopDomainSyncState, text2, text, "MÓNG ĐƠN", int_, list2);
				}
			}
			List<RebarScheduleRowItem> list3 = ShopDomainSyncService.bxwsNOIqdXy(shopDomainSyncState, hashSet);
			if (list3.Count > 0)
			{
				list.AddRange(list3);
			}
			ShopDomainSyncService.AG6sN0MK9ei(list, shopDomainSyncState.ScheduleOverrides);
			foreach (RebarScheduleRowItem item2 in list)
			{
				if (item2 != null)
				{
					item2.IsLoading = false;
				}
			}
			ShopDomainSyncService.txQsNhpcOuh(wr6iT0evs7K(), OqKiPfT1STM, shopDomainSyncState);
			hvRiRo8biIg.Y4gsTtxB1Hs(list, "BẢNG THỐNG KÊ CỐT THÉP MÓNG ĐƠN", "TỔNG CỘNG KHỐI LƯỢNG THÉP MÓNG ĐƠN", "ThongKeThepMongDon_2D.xlsx");
			if (bool_5 && list.Count == 0)
			{
				StatusMessage = "Chưa có dữ liệu thống kê thép móng đơn.";
			}
		}
		catch (Exception ex)
		{
			if (bool_5)
			{
				StatusMessage = "Lỗi nạp thống kê móng đơn: " + ex.Message;
			}
		}
	}

	public void jf7i3nvso9h(UIDocument uidocument_1)
	{
		fkQiP2ifK3B = uidocument_1;
		OqKiPfT1STM = uidocument_1?.Document;
		if (OqKiPfT1STM == null)
		{
			return;
		}
		ScheduleExportRequest scheduleExportRequest2 = rLMiRkoZgVL;
		if (scheduleExportRequest2 != null)
		{
			try
			{
				MongDonTitleBlockOption selectedRevitTitleBlock = SelectedRevitTitleBlock;
				object obj;
				if (selectedRevitTitleBlock == null)
				{
					obj = null;
				}
				else
				{
					obj = selectedRevitTitleBlock.SymbolId;
					if (obj != null)
					{
						goto IL_0041;
					}
				}
				obj = ElementId.InvalidElementId;
				goto IL_0041;
				IL_01f0:
				ShopDrawingContext shopDrawingContext;
				object obj2;
				shopDrawingContext.ViewTemplateId = (ElementId)obj2;
				shopDrawingContext.ResolveComponentMark = (string cn) => ShopDrawingNamingHelper.WOFsN9rLANE(cn, "MD-1");
				shopDrawingContext.ResolveComponentKey = (string string_5) =>
				{
					string EtuRGBv0pm6 = ShopDrawingNamingHelper.WOFsN9rLANE(string_5, "MD-1");
					return kYdiTpoT6TH(FootingGroups?.FirstOrDefault((MongDonFootingItem x) => x != null && string.Equals(ShopDrawingNamingHelper.WOFsN9rLANE(x.Mark, "MD-1"), EtuRGBv0pm6, StringComparison.OrdinalIgnoreCase)), EtuRGBv0pm6);
				};
				shopDrawingContext.OpenResultView = true;
				DraftingExportResult draftingExportResult = RebarSchedule2DExporter.YuXscb2eEVu(shopDrawingContext, scheduleExportRequest2);
				rZui3UqaweP();
				StatusMessage = ((draftingExportResult.ReportLines.Count <= 0) ? (draftingExportResult.Warnings.FirstOrDefault() ?? "Không xuất được bảng thống kê 2D nào.") : $"Đã xuất/cập nhật {draftingExportResult.ReportLines.Count} bảng thống kê 2D móng đơn ({draftingExportResult.TotalElements} đối tượng).");
				Autodesk.Revit.UI.TaskDialog.Show("Thống Kê Thép 2D - Móng Đơn", (draftingExportResult.ReportLines.Count <= 0) ? StatusMessage : ($"Đã tạo / cập nhật đồng bộ {draftingExportResult.ReportLines.Count} bảng thống kê thép Móng Đơn:\n• " + string.Join("\n• ", draftingExportResult.ReportLines)));
				return;
				IL_0041:
				ElementId elementId = (ElementId)obj;
				if (scheduleExportRequest2.PlaceOnSheet && (elementId == null || elementId == ElementId.InvalidElementId))
				{
					elementId = new FilteredElementCollector(OqKiPfT1STM).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().FirstElementId();
				}
				if (scheduleExportRequest2.PlaceOnSheet && (elementId == null || elementId == ElementId.InvalidElementId))
				{
					Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Vui lòng chọn 1 Khung tên Revit hợp lệ trước khi xuất bảng thống kê lên Sheet.");
					return;
				}
				ShopDomainSyncState syncState = ShopDomainSyncService.yZXsNGAEnrb(wr6iT0evs7K(), OqKiPfT1STM, "MONG_DON");
				double paperInnerWidthMm = ((SelectedRevitTitleBlock != null) ? Math.Max(200.0, SelectedRevitTitleBlock.WidthMm * (SelectedRevitTitleBlock.InnerMaxXRatio - SelectedRevitTitleBlock.InnerMinXRatio)) : 320.0);
				double paperInnerHeightMm = ((SelectedRevitTitleBlock == null) ? 250.0 : Math.Max(150.0, SelectedRevitTitleBlock.HeightMm * (SelectedRevitTitleBlock.InnerMaxYRatio - SelectedRevitTitleBlock.InnerMinYRatio)));
				double paperPadLeftMm = ((SelectedRevitTitleBlock != null) ? (SelectedRevitTitleBlock.WidthMm * SelectedRevitTitleBlock.InnerMinXRatio) : 20.0);
				double paperPadBottomMm = ((SelectedRevitTitleBlock == null) ? 10.0 : (SelectedRevitTitleBlock.HeightMm * SelectedRevitTitleBlock.InnerMinYRatio));
				ViewSheet preferSheetForCombined = ((SelectedTargetSheet == null || SelectedTargetSheet.IsCreateNew) ? null : (OqKiPfT1STM.GetElement(SelectedTargetSheet.SheetId) as ViewSheet));
				shopDrawingContext = new ShopDrawingContext
				{
					Doc = OqKiPfT1STM,
					UiDoc = fkQiP2ifK3B,
					Domain = "MONG_DON",
					ConfigFolderPath = wr6iT0evs7K(),
					SyncState = syncState,
					FrameScale = Math.Max(10, DrawingScale),
					PaperInnerWidthMm = paperInnerWidthMm,
					PaperInnerHeightMm = paperInnerHeightMm,
					PaperPadLeftMm = paperPadLeftMm,
					PaperPadBottomMm = paperPadBottomMm,
					TitleBlockSymbolId = (scheduleExportRequest2.PlaceOnSheet ? elementId : ElementId.InvalidElementId),
					PreferSheetForCombined = preferSheetForCombined
				};
				MongDonViewTemplateOption selectedDraftingViewTemplate = SelectedDraftingViewTemplate;
				if (selectedDraftingViewTemplate == null)
				{
					obj2 = null;
				}
				else
				{
					obj2 = selectedDraftingViewTemplate.ViewId;
					if (obj2 != null)
					{
						goto IL_01f0;
					}
				}
				obj2 = ElementId.InvalidElementId;
				goto IL_01f0;
			}
			catch (Exception ex)
			{
				Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Lỗi xuất Bảng thống kê 2D Móng Đơn: " + ex.Message);
				return;
			}
		}
		StatusMessage = "Chưa có yêu cầu xuất thống kê thép móng đơn.";
	}

	private void cAVi3sdaVFn()
	{
		c59iTdrJMDo();
		ExportRevitSheetCommand = new RelayCommand((object object_3) =>
		{
			jAKiTK3xvpB(null);
			DO1iPSos4rA.Request = McnMongDonRequestId.CreateRevitViewsAndSheet;
			SKkiPWxqF2B.Raise();
		});
		ExportFootingDraftingSheetCommand = new RelayCommand((object object_3) =>
		{
			jAKiTK3xvpB(null);
			DO1iPSos4rA.Request = McnMongDonRequestId.ExportDraftingSheet;
			SKkiPWxqF2B.Raise();
		});
		ExportAllFootingsDraftingSheetCommand = new RelayCommand((object object_3) =>
		{
			jAKiTK3xvpB(null);
			DO1iPSos4rA.Request = McnMongDonRequestId.ExportAllDraftingSheets;
			SKkiPWxqF2B.Raise();
		});
		UpdateDrawingsAndScheduleCommand = new RelayCommand((object object_3) =>
		{
			jAKiTK3xvpB(null);
			DO1iPSos4rA.Request = McnMongDonRequestId.UpdateDrawingsAndSchedule;
			SKkiPWxqF2B.Raise();
		});
	}

	private void dgWi3HhAW8V()
	{
		if (OqKiPfT1STM == null)
		{
			return;
		}
		AvailableRevitTitleBlocks.Clear();
		try
		{
			foreach (FamilySymbol item2 in (from s in new FilteredElementCollector(OqKiPfT1STM).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().OfType<FamilySymbol>()
				orderby s.FamilyName, s.Name
				select s).ToList())
			{
				var (widthMm, heightMm, innerMinXRatio, innerMinYRatio, innerMaxXRatio, innerMaxYRatio) = KIRi3LWP7wt(OqKiPfT1STM, item2);
				AvailableRevitTitleBlocks.Add(new MongDonTitleBlockOption
				{
					SymbolId = item2.Id,
					FamilyName = (item2.FamilyName ?? ""),
					TypeName = (item2.Name ?? ""),
					WidthMm = widthMm,
					HeightMm = heightMm,
					InnerMinXRatio = innerMinXRatio,
					InnerMinYRatio = innerMinYRatio,
					InnerMaxXRatio = innerMaxXRatio,
					InnerMaxYRatio = innerMaxYRatio
				});
			}
			SelectedRevitTitleBlock = AvailableRevitTitleBlocks.FirstOrDefault((MongDonTitleBlockOption t) => (t.FamilyName + " " + t.TypeName).IndexOf("A3", StringComparison.OrdinalIgnoreCase) >= 0) ?? AvailableRevitTitleBlocks.FirstOrDefault();
		}
		catch
		{
		}
		rZui3UqaweP();
		AvailableRevitPlanFamilyTypes.Clear();
		AvailableRevitSectionFamilyTypes.Clear();
		try
		{
			List<ViewFamilyType> source = new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().ToList();
			foreach (ViewFamilyType item3 in from x in source
				where x.ViewFamily == ViewFamily.StructuralPlan || x.ViewFamily == ViewFamily.FloorPlan
				orderby (x.ViewFamily != ViewFamily.StructuralPlan) ? 1 : 0, x.Name
				select x)
			{
				AvailableRevitPlanFamilyTypes.Add(new MongDonViewFamilyTypeOption
				{
					TypeId = item3.Id,
					Name = (item3.Name ?? ""),
					ViewFamily = item3.ViewFamily
				});
			}
			foreach (ViewFamilyType item4 in from x in source
				where x.ViewFamily == ViewFamily.Detail || x.ViewFamily == ViewFamily.Section
				orderby (x.ViewFamily != ViewFamily.Detail) ? 1 : 0, x.Name
				select x)
			{
				AvailableRevitSectionFamilyTypes.Add(new MongDonViewFamilyTypeOption
				{
					TypeId = item4.Id,
					Name = (item4.Name ?? ""),
					ViewFamily = item4.ViewFamily
				});
			}
			SelectedRevitPlanFamilyType = AvailableRevitPlanFamilyTypes.FirstOrDefault();
			SelectedRevitSectionFamilyType = AvailableRevitSectionFamilyTypes.FirstOrDefault((MongDonViewFamilyTypeOption x) => x.ViewFamily == ViewFamily.Detail) ?? AvailableRevitSectionFamilyTypes.FirstOrDefault();
			McnMongDonSettings mcnMongDonSettings = lsSiPIZD4js;
			object obj2;
			if (mcnMongDonSettings != null)
			{
				obj2 = mcnMongDonSettings.SelectedRevitColumnSectionFamilyTypeName;
				if (obj2 != null)
				{
					goto IL_0404;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_0404;
			IL_04d9:
			object obj3;
			SelectedRevitColumnSectionFamilyType = (MongDonViewFamilyTypeOption)obj3;
			goto end_IL_01eb;
			IL_0404:
			string bQfRG6kXK1D = (string)obj2;
			if (string.IsNullOrWhiteSpace(bQfRG6kXK1D))
			{
				obj3 = null;
			}
			else
			{
				obj3 = AvailableRevitSectionFamilyTypes.FirstOrDefault((MongDonViewFamilyTypeOption x) => x.DisplayName == bQfRG6kXK1D);
				if (obj3 != null)
				{
					goto IL_04d9;
				}
			}
			obj3 = AvailableRevitSectionFamilyTypes.FirstOrDefault((MongDonViewFamilyTypeOption x) => x.ViewFamily == ViewFamily.Detail) ?? AvailableRevitSectionFamilyTypes.FirstOrDefault();
			goto IL_04d9;
			end_IL_01eb:;
		}
		catch
		{
		}
		AvailableDraftingViewTemplates.Clear();
		AvailableRevitPlanViewTemplates.Clear();
		AvailableRevitSectionViewTemplates.Clear();
		MongDonViewTemplateOption mongDonViewTemplateOption = new MongDonViewTemplateOption
		{
			ViewId = ElementId.InvalidElementId,
			Name = "<Mặc định>"
		};
		MongDonViewTemplateOption mongDonViewTemplateOption2 = new MongDonViewTemplateOption
		{
			ViewId = ElementId.InvalidElementId,
			Name = "<Không áp dụng>"
		};
		MongDonViewTemplateOption mongDonViewTemplateOption3 = new MongDonViewTemplateOption
		{
			ViewId = ElementId.InvalidElementId,
			Name = "<Không áp dụng>"
		};
		AvailableDraftingViewTemplates.Add(mongDonViewTemplateOption);
		AvailableRevitPlanViewTemplates.Add(mongDonViewTemplateOption2);
		AvailableRevitSectionViewTemplates.Add(mongDonViewTemplateOption3);
		try
		{
			foreach (Autodesk.Revit.DB.View item5 in (from Autodesk.Revit.DB.View v in new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(Autodesk.Revit.DB.View))
				where v.IsTemplate
				orderby v.Name
				select v).ToList())
			{
				MongDonViewTemplateOption item = new MongDonViewTemplateOption
				{
					ViewId = item5.Id,
					Name = item5.Name
				};
				if (item5.ViewType == ViewType.DraftingView || item5.ViewType == ViewType.Detail || item5.ViewType == ViewType.Section)
				{
					AvailableDraftingViewTemplates.Add(item);
				}
				if (item5.ViewType == ViewType.FloorPlan || item5.ViewType == ViewType.EngineeringPlan || item5.ViewType == ViewType.CeilingPlan || item5.ViewType == ViewType.Detail)
				{
					AvailableRevitPlanViewTemplates.Add(new MongDonViewTemplateOption
					{
						ViewId = item5.Id,
						Name = item5.Name
					});
				}
				if (item5.ViewType == ViewType.Section || item5.ViewType == ViewType.Detail || item5.ViewType == ViewType.Elevation)
				{
					AvailableRevitSectionViewTemplates.Add(new MongDonViewTemplateOption
					{
						ViewId = item5.Id,
						Name = item5.Name
					});
				}
			}
		}
		catch
		{
		}
		SelectedDraftingViewTemplate = mongDonViewTemplateOption;
		SelectedRevitPlanViewTemplate = mongDonViewTemplateOption2;
		SelectedRevitSectionViewTemplate = mongDonViewTemplateOption3;
		McnMongDonSettings mcnMongDonSettings2 = lsSiPIZD4js;
		object obj6;
		if (mcnMongDonSettings2 == null)
		{
			obj6 = null;
		}
		else
		{
			obj6 = mcnMongDonSettings2.SelectedRevitColumnSectionViewTemplateName;
			if (obj6 != null)
			{
				goto IL_075b;
			}
		}
		obj6 = "";
		goto IL_075b;
		IL_079f:
		object obj7;
		SelectedRevitColumnSectionViewTemplate = (MongDonViewTemplateOption)obj7;
		return;
		IL_075b:
		string xcfRGwct0vA = (string)obj6;
		if (!string.IsNullOrWhiteSpace(xcfRGwct0vA))
		{
			obj7 = AvailableRevitSectionViewTemplates.FirstOrDefault((MongDonViewTemplateOption x) => x.Name == xcfRGwct0vA && x.ViewId != ElementId.InvalidElementId);
			if (obj7 != null)
			{
				goto IL_079f;
			}
		}
		else
		{
			obj7 = null;
		}
		obj7 = AvailableRevitSectionViewTemplates.FirstOrDefault((MongDonViewTemplateOption x) =>
		{
			if (!(x.ViewId != ElementId.InvalidElementId) || (x.Name.IndexOf("MCN", StringComparison.OrdinalIgnoreCase) < 0 && x.Name.IndexOf("MC", StringComparison.OrdinalIgnoreCase) < 0))
			{
				return false;
			}
			return x.Name.IndexOf("Cột", StringComparison.OrdinalIgnoreCase) >= 0 || x.Name.IndexOf("Cot", StringComparison.OrdinalIgnoreCase) >= 0;
		});
		if (obj7 == null)
		{
			if (!string.IsNullOrWhiteSpace(xcfRGwct0vA))
			{
				obj7 = AvailableRevitSectionViewTemplates.FirstOrDefault((MongDonViewTemplateOption x) => x.Name == xcfRGwct0vA);
				if (obj7 != null)
				{
					goto IL_079f;
				}
			}
			else
			{
				obj7 = null;
			}
			obj7 = mongDonViewTemplateOption3;
		}
		goto IL_079f;
	}

	private void rZui3UqaweP()
	{
		AvailableSheets.Clear();
		MongDonSheetOption mongDonSheetOption = new MongDonSheetOption
		{
			SheetId = ElementId.InvalidElementId,
			DisplayName = "<Tạo Sheet mới tự động>"
		};
		AvailableSheets.Add(mongDonSheetOption);
		try
		{
			foreach (ViewSheet item in (from ViewSheet s in new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(ViewSheet))
				where !s.IsTemplate
				orderby s.SheetNumber
				select s).ToList())
			{
				AvailableSheets.Add(new MongDonSheetOption
				{
					SheetId = item.Id,
					DisplayName = item.SheetNumber + " - " + item.Name
				});
			}
		}
		catch
		{
		}
		SelectedTargetSheet = mongDonSheetOption;
	}

	private static (double, double, double, double, double, double) KIRi3LWP7wt(object object_3, object object_4)
	{
		double num = 420.0;
		double num2 = 297.0;
		try
		{
			string text = (((ElementType)object_4).FamilyName + " " + ((Element)object_4).Name).ToUpperInvariant();
			if (!text.Contains("A1"))
			{
				if (!text.Contains("A2"))
				{
					if (!text.Contains("A3"))
					{
						if (text.Contains("A4"))
						{
							num = 297.0;
							num2 = 210.0;
						}
					}
					else
					{
						num = 420.0;
						num2 = 297.0;
					}
				}
				else
				{
					num = 594.0;
					num2 = 420.0;
				}
			}
			else
			{
				num = 841.0;
				num2 = 594.0;
			}
			Parameter parameter = ((Element)object_4).LookupParameter("Sheet Width") ?? ((Element)object_4).get_Parameter(BuiltInParameter.SHEET_WIDTH);
			Parameter parameter2 = ((Element)object_4).LookupParameter("Sheet Height") ?? ((Element)object_4).get_Parameter(BuiltInParameter.SHEET_HEIGHT);
			if (parameter != null && parameter.StorageType == StorageType.Double && parameter.AsDouble() > 0.1)
			{
				num = Math.Round(parameter.AsDouble() * 304.8);
			}
			if (parameter2 != null && parameter2.StorageType == StorageType.Double && parameter2.AsDouble() > 0.1)
			{
				num2 = Math.Round(parameter2.AsDouble() * 304.8);
			}
		}
		catch
		{
		}
		bool flag = num >= num2;
		double item = 0.055;
		double item2 = ((!flag) ? 0.155 : 0.065);
		double item3 = ((!flag) ? 0.945 : 0.825);
		double item4 = ((!flag) ? 0.955 : 0.935);
		return (num, num2, item, item2, item3, item4);
	}

	public void Qsai3CLAbtW(UIDocument uidocument_1, bool bool_5)
	{
		fkQiP2ifK3B = uidocument_1;
		OqKiPfT1STM = uidocument_1.Document;
		try
		{
			List<MongDonFootingItem> list;
			if (!bool_5 && !IsExportAllFootings)
			{
				list = ((SelectedFootingGroup != null) ? new List<MongDonFootingItem> { SelectedFootingGroup } : new List<MongDonFootingItem>());
			}
			else
			{
				list = FootingGroups.ToList();
			}
			object obj;
			if (list.Count != 0)
			{
				MongDonTitleBlockOption selectedRevitTitleBlock = SelectedRevitTitleBlock;
				if (selectedRevitTitleBlock == null)
				{
					obj = null;
				}
				else
				{
					obj = selectedRevitTitleBlock.SymbolId;
					if (obj != null)
					{
						goto IL_0046;
					}
				}
				obj = ElementId.InvalidElementId;
				goto IL_0046;
			}
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Chưa có nhóm móng đơn nào để xuất Sheet.");
			return;
			IL_0046:
			ElementId elementId = (ElementId)obj;
			if (elementId == ElementId.InvalidElementId)
			{
				elementId = new FilteredElementCollector(OqKiPfT1STM).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().FirstElementId();
			}
			MongDonViewTemplateOption selectedDraftingViewTemplate = SelectedDraftingViewTemplate;
			object obj2;
			if (selectedDraftingViewTemplate != null)
			{
				obj2 = selectedDraftingViewTemplate.ViewId;
				if (obj2 != null)
				{
					goto IL_008f;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = ElementId.InvalidElementId;
			goto IL_008f;
			IL_008f:
			ElementId elementId_ = (ElementId)obj2;
			int num = Math.Max(10, DrawingScale);
			RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(OqKiPfT1STM, num);
			revitDraftingRenderer.T4ysjDrZVID();
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(wr6iT0evs7K(), OqKiPfT1STM, "MONG_DON");
			ViewSheet viewSheet = null;
			List<string> list2 = new List<string>();
			List<DraftingViewRenamePlan> list3 = new List<DraftingViewRenamePlan>();
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			foreach (MongDonFootingItem item in list)
			{
				MongDonShopScene mongDonShopScene = MongDonDraftSceneBuilder.EELivTtCkqK(item, lsSiPIZD4js, PreviewMode);
				if (mongDonShopScene == null || mongDonShopScene.Primitives.Count == 0)
				{
					continue;
				}
				double num2 = 0.0 - mongDonShopScene.MinX + 200.0;
				double num3 = 0.0 - mongDonShopScene.MinY + 200.0;
				DrawingScene tmcTvYsmzVDt6gxiuBxi_ = MongDonDraftSceneBuilder.ToDraftScene(mongDonShopScene, num, num2, num3);
				ViewSheet viewSheet2 = ((!bool_5 && !IsExportAllFootings && SelectedTargetSheet != null && !SelectedTargetSheet.IsCreateNew) ? (OqKiPfT1STM.GetElement(SelectedTargetSheet.SheetId) as ViewSheet) : null);
				string lExRGf6ERDI = ShopDrawingNamingHelper.WOFsN9rLANE(item.Mark, "MD-1");
				string ibpRG2x5SrJ = kYdiTpoT6TH(item, lExRGf6ERDI);
				string text = ShopDrawingNamingHelper.iV3sNxxpYwV("MONG_DON", lExRGf6ERDI);
				List<string> list4 = new List<string>
				{
					"CT Móng Đơn - " + lExRGf6ERDI,
					"MÓNG " + lExRGf6ERDI + " - CT",
					"HT_CT MONG DON " + lExRGf6ERDI
				};
				list4.AddRange(ShopDrawingNamingHelper.NAfsNcgt2Ur("MONG_DON", lExRGf6ERDI));
				ShopSheetBindingRecord shopSheetBindingRecord = shopDomainSyncState.RevitSheets.FirstOrDefault((ShopSheetBindingRecord r) =>
				{
					if (r == null || r.IsScheduleSheet || r.IsPerComponentView)
					{
						return false;
					}
					if (string.Equals(r.ScheduleComponentKey, ibpRG2x5SrJ, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					return r.Slots != null && r.Slots.Any((ShopSlotBindingRecord s) => s != null && string.Equals(s.ComponentKey, ibpRG2x5SrJ, StringComparison.OrdinalIgnoreCase));
				}) ?? NMpi3Mq4p9o(shopDomainSyncState, item.Mark, lExRGf6ERDI);
				string text2 = ((shopSheetBindingRecord != null && !string.IsNullOrWhiteSpace(shopSheetBindingRecord.LastAutoViewName)) ? shopSheetBindingRecord.LastAutoViewName : list4[0]);
				string text3 = shopSheetBindingRecord?.ViewUniqueId;
				if (string.IsNullOrWhiteSpace(text3))
				{
					ViewDrafting viewDrafting = XCYi3T7rRv7(OqKiPfT1STM, text);
					if (viewDrafting == null)
					{
						foreach (string item2 in list4)
						{
							viewDrafting = XCYi3T7rRv7(OqKiPfT1STM, item2);
							if (viewDrafting != null)
							{
								break;
							}
						}
					}
					text3 = viewDrafting?.UniqueId;
				}
				string text4 = shopSheetBindingRecord?.SheetUniqueId;
				if (viewSheet2 == null && !string.IsNullOrWhiteSpace(text4))
				{
					viewSheet2 = OqKiPfT1STM.GetElement(text4) as ViewSheet;
				}
				DraftingSheetResult draftingSheetResult2 = revitDraftingRenderer.eWhsjh5B7j8(tmcTvYsmzVDt6gxiuBxi_, text, elementId, viewSheet2, (ViewSheet s) =>
				{
					s.Name = "CHI TIẾT MÓNG ĐƠN " + lExRGf6ERDI;
					rjwi3A2XHQN(OqKiPfT1STM, s, "KC-" + lExRGf6ERDI);
				}, elementId_, text3, text4, bool_0: true, bool_1: true, text2, bool_2: false, list4);
				if (draftingSheetResult2?.View != null)
				{
					MongDonCadExporter.gabiBhCWVcF(OqKiPfT1STM, draftingSheetResult2.View, mongDonShopScene, num2, num3);
				}
				yOFi3j5DQMk(shopDomainSyncState, ibpRG2x5SrJ, lExRGf6ERDI, text, num, elementId, draftingSheetResult2);
				ShopSheetBindingRecord record = NMpi3Mq4p9o(shopDomainSyncState, ibpRG2x5SrJ, lExRGf6ERDI);
				if (draftingSheetResult2?.View != null && draftingSheetResult2.View.IsValidObject)
				{
					list3.Add(new DraftingViewRenamePlan
					{
						View = draftingSheetResult2.View,
						TargetName = text,
						PreviousAutoName = text2,
						Record = record
					});
				}
				dictionary[ibpRG2x5SrJ] = lExRGf6ERDI;
				dictionary[lExRGf6ERDI] = lExRGf6ERDI;
				List<RebarScheduleRowItem> list5 = h4viTtXpED8(item);
				if (list5.Count > 0)
				{
					int int_ = list5.FirstOrDefault((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow)?.NumComps ?? 1;
					ShopDomainSyncService.mSEsN7Lfwu8(shopDomainSyncState, ibpRG2x5SrJ, lExRGf6ERDI, "MÓNG ĐƠN", int_, list5);
				}
				if (draftingSheetResult2?.Sheet != null)
				{
					viewSheet = draftingSheetResult2.Sheet;
					list2.Add(draftingSheetResult2.Sheet.SheetNumber + " (" + draftingSheetResult2.Sheet.Name + ")");
				}
			}
			if (list3.Count > 0)
			{
				ShopDrawingNamingHelper.NKesNRu2qtE(OqKiPfT1STM, list3);
			}
			ShopDrawingNamingHelper.OM3sNJCH1DH(OqKiPfT1STM, shopDomainSyncState, "MONG_DON", dictionary);
			ShopDomainSyncService.txQsNhpcOuh(wr6iT0evs7K(), OqKiPfT1STM, shopDomainSyncState);
			rZui3UqaweP();
			D8diTzeZR9w();
			if (viewSheet != null)
			{
				try
				{
					fkQiP2ifK3B.ActiveView = viewSheet;
				}
				catch
				{
				}
				StatusMessage = $"Đã dàn {list2.Count} Sheet Bản Vẽ Móng Đơn (Drafting View).";
				Autodesk.Revit.UI.TaskDialog.Show("HT Structural", $"Đã xuất và dàn trang thành công {list2.Count} Sheet Bản Vẽ Móng Đơn:\n• " + string.Join("\n• ", list2));
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("HT Structural", "Lỗi dàn trang Drafting Sheet: " + ex.Message);
		}
	}

	public void V8Gi3iYsr7G(UIDocument uidocument_1)
	{
		fkQiP2ifK3B = uidocument_1;
		OqKiPfT1STM = uidocument_1.Document;
		try
		{
			l3QiTa7d6MN();
			List<MongDonFootingItem> list = (IsExportAllFootings ? FootingGroups.ToList() : new List<MongDonFootingItem> { SelectedFootingGroup }).Where((MongDonFootingItem g) => g != null).ToList();
			if (list.Count == 0)
			{
				Autodesk.Revit.UI.TaskDialog.Show("Bản Vẽ Móng Đơn", "Chưa có nhóm móng đơn nào được chọn.");
				return;
			}
			if (!list.Any((MongDonFootingItem mongDonFootingItem_0) => mongDonFootingItem_0.ElementIds != null && mongDonFootingItem_0.ElementIds.Any((ElementId id) => OqKiPfT1STM.GetElement(id) != null)))
			{
				if (Autodesk.Revit.UI.TaskDialog.Show("Bản Vẽ Móng Đơn", "Chưa có cấu kiện Móng Đơn 3D nào được chọn trong mô hình Revit.\nBạn có muốn xuất trực tiếp Bản vẽ 2D (Drafting View) vào Revit Sheet không?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.Yes)
				{
					Qsai3CLAbtW(uidocument_1, IsExportAllFootings);
				}
				return;
			}
			NSyiRKuXR5N.Clear();
			EQEiRE83wNa.Clear();
			VkEi3d4kEWB();
			int num = Math.Max(10, DrawingScale);
			MongDonTitleBlockOption selectedRevitTitleBlock = SelectedRevitTitleBlock;
			object obj;
			if (selectedRevitTitleBlock == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedRevitTitleBlock.SymbolId;
				if (obj != null)
				{
					goto IL_0d35;
				}
			}
			obj = ElementId.InvalidElementId;
			goto IL_0d35;
			IL_01c1:
			object obj2;
			ElementId elementId_ = (ElementId)obj2;
			ShopDomainSyncState shopDomainSyncState_;
			ElementId elementId;
			List<ViewSheet> list6;
			List<string> list7;
			using (TransactionGroup transactionGroup = new TransactionGroup(OqKiPfT1STM, "HT: Tạo Bản Vẽ Móng Đơn Tự Động"))
			{
				transactionGroup.Start();
				RevitDraftingRenderer revitDraftingRenderer = null;
				if (IncludeRebarSchedule)
				{
					revitDraftingRenderer = new RevitDraftingRenderer(OqKiPfT1STM, num);
					revitDraftingRenderer.T4ysjDrZVID();
				}
				nZai3Gf0igs(list);
				foreach (MongDonFootingItem qx2RGWFggaQ in list)
				{
					Element element = qx2RGWFggaQ.ElementIds?.Select((ElementId id) => OqKiPfT1STM.GetElement(id)).FirstOrDefault((Element e) => e != null);
					if (element == null)
					{
						continue;
					}
					string MVZRG88XXdi = tvvi3FQtekd(qx2RGWFggaQ.Mark ?? "MD-1");
					ShopSheetBindingRecord shopSheetBindingRecord = KqFi3lGKbnF(shopDomainSyncState_, qx2RGWFggaQ.Mark, MVZRG88XXdi);
					ViewPlan viewPlan = null;
					ViewSection viewSection = null;
					ViewSection viewSection2 = null;
					Autodesk.Revit.DB.View view = null;
					using (Transaction transaction = new Transaction(OqKiPfT1STM, "HT: Tạo View Móng đơn " + MVZRG88XXdi))
					{
						transaction.Start();
						viewPlan = Hs2i3h9FcDY(OqKiPfT1STM, element, qx2RGWFggaQ, num);
						if (ShowSection11)
						{
							viewSection = Tu3i3QoIvtG(OqKiPfT1STM, element, qx2RGWFggaQ, bool_5: false, num);
						}
						if (ShowSection22)
						{
							viewSection2 = Tu3i3QoIvtG(OqKiPfT1STM, element, qx2RGWFggaQ, bool_5: true, num);
						}
						if (ShowSectionAA)
						{
							view = i9qi3g22VCt(OqKiPfT1STM, element, qx2RGWFggaQ, num);
						}
						OqKiPfT1STM.Regenerate();
						if (viewSection != null)
						{
							S8Vi30XgMWd(OqKiPfT1STM, viewSection, element);
						}
						if (viewSection2 != null)
						{
							S8Vi30XgMWd(OqKiPfT1STM, viewSection2, element);
						}
						transaction.Commit();
					}
					HashSet<long> hashSet_ = u3vi3Ru88G2(OqKiPfT1STM, viewPlan);
					HashSet<long> hashSet_2 = u3vi3Ru88G2(OqKiPfT1STM, viewSection);
					HashSet<long> hashSet_3 = u3vi3Ru88G2(OqKiPfT1STM, viewSection2);
					HashSet<long> hashSet_4 = u3vi3Ru88G2(OqKiPfT1STM, view);
					if (viewPlan != null)
					{
						juZi3feh9tC(OqKiPfT1STM, viewPlan, element, qx2RGWFggaQ, num);
					}
					bool isCreateDimHeight = lsSiPIZD4js.IsCreateDimHeight;
					bool isCreateSpotElevation = (JrOiRpRL1V8 = lsSiPIZD4js.IsCreateSpotElevation);
					lsSiPIZD4js.IsCreateDimHeight = false;
					lsSiPIZD4js.IsCreateSpotElevation = false;
					McnMongDonAnnotator mcnMongDonAnnotator = new McnMongDonAnnotator(fkQiP2ifK3B, lsSiPIZD4js)
					{
						TargetFoundationElementId = element.Id
					};
					if (viewSection != null)
					{
						try
						{
							mcnMongDonAnnotator.RinicXmOnJq(viewSection);
							using Transaction transaction2 = new Transaction(OqKiPfT1STM, "HT: Bổ sung MC 1-1 " + MVZRG88XXdi);
							transaction2.Start();
							spoi35Jpina(OqKiPfT1STM, viewSection, element, qx2RGWFggaQ, bool_5: false, num);
							transaction2.Commit();
						}
						catch
						{
						}
					}
					if (viewSection2 != null)
					{
						try
						{
							mcnMongDonAnnotator.RinicXmOnJq(viewSection2);
							using Transaction transaction3 = new Transaction(OqKiPfT1STM, "HT: Bổ sung MC 2-2 " + MVZRG88XXdi);
							transaction3.Start();
							spoi35Jpina(OqKiPfT1STM, viewSection2, element, qx2RGWFggaQ, bool_5: true, num);
							transaction3.Commit();
						}
						catch
						{
						}
					}
					lsSiPIZD4js.IsCreateDimHeight = isCreateDimHeight;
					lsSiPIZD4js.IsCreateSpotElevation = isCreateSpotElevation;
					if (view is ViewSection viewSection_)
					{
						try
						{
							using Transaction transaction4 = new Transaction(OqKiPfT1STM, "HT: Ghi chú MC A-A " + MVZRG88XXdi);
							transaction4.Start();
							k62i3aqHd9P(OqKiPfT1STM, viewSection_, element, qx2RGWFggaQ, num);
							transaction4.Commit();
						}
						catch (Exception ex)
						{
							aq6i3Y8JPPO("MC A-A loi: " + ex.Message);
						}
					}
					List<string> icollection_ = new List<string>();
					List<string> list2 = new List<string>();
					List<string> list3 = new List<string>();
					List<string> list4 = new List<string>();
					using (Transaction transaction5 = new Transaction(OqKiPfT1STM, "HT: Hoàn thiện View Móng đơn " + MVZRG88XXdi))
					{
						transaction5.Start();
						string text = viewSection?.Name;
						string text2 = viewSection2?.Name;
						string text3 = view?.Name;
						if (viewPlan != null)
						{
							PEeiZ997kBw(OqKiPfT1STM, viewPlan, element, qx2RGWFggaQ, bool_5: true, new HashSet<string>(new string[2] { text, text2 }.Where((string x) => x != null)));
							adHiZxHVH8J(viewPlan, qx2RGWFggaQ.PlanTitleText + " " + qx2RGWFggaQ.FootingSizeSubtitle);
							gxvi3JB1qow(OqKiPfT1STM, viewPlan, hashSet_, "MONG_DON:" + MVZRG88XXdi + ":PLAN", icollection_);
						}
						if (viewSection != null)
						{
							PEeiZ997kBw(OqKiPfT1STM, viewSection, element, qx2RGWFggaQ, bool_5: false, new HashSet<string>(new string[1] { text3 }.Where((string x) => x != null)));
							adHiZxHVH8J(viewSection, "MẶT CẮT 1-1");
							gxvi3JB1qow(OqKiPfT1STM, viewSection, hashSet_2, "MONG_DON:" + MVZRG88XXdi + ":SEC11", list2);
						}
						if (viewSection2 != null)
						{
							PEeiZ997kBw(OqKiPfT1STM, viewSection2, element, qx2RGWFggaQ, bool_5: false, new HashSet<string>(new string[1] { text3 }.Where((string x) => x != null)));
							adHiZxHVH8J(viewSection2, "MẶT CẮT 2-2");
							gxvi3JB1qow(OqKiPfT1STM, viewSection2, hashSet_3, "MONG_DON:" + MVZRG88XXdi + ":SEC22", list3);
						}
						if (view != null)
						{
							PEeiZ997kBw(OqKiPfT1STM, view, element, qx2RGWFggaQ, bool_5: false, new HashSet<string>());
							adHiZxHVH8J(view, "MẶT CẮT A-A");
							gxvi3JB1qow(OqKiPfT1STM, view, hashSet_4, "MONG_DON:" + MVZRG88XXdi + ":SECAA", list4);
						}
						transaction5.Commit();
					}
					ViewDrafting viewDrafting = null;
					if (!IncludeRebarSchedule || revitDraftingRenderer == null)
					{
						goto IL_0752;
					}
					string text4 = ShopDrawingNamingHelper.ubQsNj4rIHM("MONG_DON", MVZRG88XXdi);
					string text5 = "TK THÉP - " + MVZRG88XXdi;
					List<string> list5 = new List<string> { text5 };
					list5.AddRange(ShopDrawingNamingHelper.yOlsNTW8FPw("MONG_DON", MVZRG88XXdi, 0, bool_0: false));
					string string_ = (string.IsNullOrWhiteSpace(SelectedConfigName) ? null : SelectedConfigName);
					DrawingScene tmcTvYsmzVDt6gxiuBxi_ = MongDonRebarScheduleBuilder.RvkiBjoXQVk(qx2RGWFggaQ, num, string_);
					object obj5 = IaFi39qS2x4(shopSheetBindingRecord, "SCHEDULE");
					if (obj5 == null)
					{
						ViewDrafting viewDrafting2 = XCYi3T7rRv7(OqKiPfT1STM, text4);
						if (viewDrafting2 != null)
						{
							obj5 = viewDrafting2.UniqueId;
							if (obj5 != null)
							{
								goto IL_0a29;
							}
						}
						else
						{
							obj5 = null;
						}
						obj5 = XCYi3T7rRv7(OqKiPfT1STM, text5)?.UniqueId;
					}
					goto IL_0a29;
					IL_0a29:
					string string_2 = (string)obj5;
					viewDrafting = revitDraftingRenderer.awlsjwRqBZK(tmcTvYsmzVDt6gxiuBxi_, text4, elementId_, string_2, bool_0: true, text5, bool_1: true, list5)?.View;
					goto IL_0752;
					IL_0752:
					ViewSheet viewSheet_ = null;
					using (Transaction transaction6 = new Transaction(OqKiPfT1STM, "HT: Dàn trang Sheet Móng đơn " + MVZRG88XXdi))
					{
						transaction6.Start();
						if (viewDrafting != null)
						{
							adHiZxHVH8J(viewDrafting, "BẢNG THỐNG KÊ THÉP");
						}
						ViewSheet viewSheet = null;
						if (!IsExportAllFootings && SelectedTargetSheet != null && !SelectedTargetSheet.IsCreateNew)
						{
							viewSheet = OqKiPfT1STM.GetElement(SelectedTargetSheet.SheetId) as ViewSheet;
						}
						if (viewSheet == null && shopSheetBindingRecord != null && !string.IsNullOrWhiteSpace(shopSheetBindingRecord.SheetUniqueId))
						{
							viewSheet = OqKiPfT1STM.GetElement(shopSheetBindingRecord.SheetUniqueId) as ViewSheet;
						}
						if (viewSheet == null)
						{
							viewSheet = new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().FirstOrDefault((ViewSheet s) => !s.IsTemplate && (string.Equals(s.SheetNumber, "KC-" + MVZRG88XXdi, StringComparison.OrdinalIgnoreCase) || string.Equals(s.Name, "CHI TIẾT MÓNG ĐƠN " + qx2RGWFggaQ.Mark, StringComparison.OrdinalIgnoreCase)));
						}
						if (viewSheet == null)
						{
							viewSheet = ViewSheet.Create(OqKiPfT1STM, elementId);
							viewSheet.Name = "CHI TIẾT MÓNG ĐƠN " + qx2RGWFggaQ.Mark;
							rjwi3A2XHQN(OqKiPfT1STM, viewSheet, "KC-" + MVZRG88XXdi);
						}
						else
						{
							foreach (ElementId item in viewSheet.GetAllViewports().ToList())
							{
								try
								{
									OqKiPfT1STM.Delete(item);
								}
								catch
								{
								}
							}
							Uhii3kik4V6(OqKiPfT1STM, viewSheet, elementId);
							viewSheet.Name = "CHI TIẾT MÓNG ĐƠN " + qx2RGWFggaQ.Mark;
						}
						OqKiPfT1STM.Regenerate();
						Ayui3owBNAW(OqKiPfT1STM, viewSheet, viewPlan, viewSection, viewSection2, view, viewDrafting);
						transaction6.Commit();
						if (viewSheet != null)
						{
							viewSheet_ = viewSheet;
							list6.Add(viewSheet);
							list7.Add(viewSheet.SheetNumber + " - " + viewSheet.Name);
						}
					}
					kQ3i3m8jMux(shopDomainSyncState_, qx2RGWFggaQ.Mark ?? MVZRG88XXdi, MVZRG88XXdi, viewSheet_, elementId, num, viewPlan, icollection_, viewSection, list2, viewSection2, list3, view as ViewSection, list4, viewDrafting);
				}
				ShopDomainSyncService.txQsNhpcOuh(wr6iT0evs7K(), OqKiPfT1STM, shopDomainSyncState_);
				transactionGroup.Assimilate();
			}
			rZui3UqaweP();
			if (list6.Count > 0)
			{
				try
				{
					fkQiP2ifK3B.ActiveView = list6.Last();
				}
				catch
				{
				}
				string text6 = $"Đã tạo thành công {list6.Count} Revit Sheet Bản Vẽ Móng Đơn:\n• " + string.Join("\n• ", list7);
				if (NSyiRKuXR5N.Count > 0)
				{
					text6 = text6 + "\n\nLưu ý: Một số Viewport vượt vùng khung tên trên Sheet (" + string.Join(", ", NSyiRKuXR5N.Distinct()) + "). Bạn có thể chọn tỷ lệ lớn hơn (1:25, 1:30) hoặc khung tên A2/A1.";
				}
				StatusMessage = $"Đã tạo thành công {list6.Count} Revit Sheet Bản Vẽ Móng Đơn ({list6.Last().SheetNumber}).";
				Autodesk.Revit.UI.TaskDialog.Show("Bản Vẽ Móng Đơn", text6);
			}
			return;
			IL_0d35:
			elementId = (ElementId)obj;
			if (elementId == ElementId.InvalidElementId)
			{
				elementId = new FilteredElementCollector(OqKiPfT1STM).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().FirstElementId();
			}
			list6 = new List<ViewSheet>();
			list7 = new List<string>();
			shopDomainSyncState_ = ShopDomainSyncService.yZXsNGAEnrb(wr6iT0evs7K(), OqKiPfT1STM, "MONG_DON");
			MongDonViewTemplateOption selectedDraftingViewTemplate = SelectedDraftingViewTemplate;
			if (selectedDraftingViewTemplate == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedDraftingViewTemplate.ViewId;
				if (obj2 != null)
				{
					goto IL_01c1;
				}
			}
			obj2 = ElementId.InvalidElementId;
			goto IL_01c1;
		}
		catch (Exception ex2)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Bản Vẽ Móng Đơn", "Lỗi khi tạo Bản Vẽ Móng Đơn trên Revit: " + ex2.Message);
		}
	}

	public void oB3i3eYJg7H(UIDocument uidocument_1)
	{
		if (uidocument_1 == null)
		{
			if (fkQiP2ifK3B == null && CurrentDocument == null)
			{
				Autodesk.Revit.UI.TaskDialog.Show("Cập Nhật Bản Vẽ & Thống Kê", "Không tìm thấy tài liệu Revit đang mở.");
				return;
			}
			uidocument_1 = fkQiP2ifK3B;
		}
		fkQiP2ifK3B = uidocument_1;
		object obj;
		if (uidocument_1 == null)
		{
			obj = null;
		}
		else
		{
			obj = uidocument_1.Document;
			if (obj != null)
			{
				goto IL_0034;
			}
		}
		obj = CurrentDocument;
		goto IL_0034;
		IL_0034:
		OqKiPfT1STM = (Document)obj;
		if (OqKiPfT1STM == null)
		{
			return;
		}
		try
		{
			l3QiTa7d6MN();
			BpTiTck9Q9g();
			List<MongDonFootingItem> list = (IsExportAllFootings ? FootingGroups.ToList() : new List<MongDonFootingItem> { SelectedFootingGroup }).Where((MongDonFootingItem g) => g != null).ToList();
			if (list.Count == 0 && FootingGroups.Count > 0)
			{
				list.Add(FootingGroups[0]);
			}
			if (list.Count == 0)
			{
				Autodesk.Revit.UI.TaskDialog.Show("Cập Nhật Bản Vẽ & Thống Kê", "Chưa có nhóm móng đơn nào để cập nhật.");
				return;
			}
			NSyiRKuXR5N.Clear();
			EQEiRE83wNa.Clear();
			VkEi3d4kEWB();
			int num = Math.Max(10, DrawingScale);
			MongDonTitleBlockOption selectedRevitTitleBlock = SelectedRevitTitleBlock;
			object obj2;
			if (selectedRevitTitleBlock != null)
			{
				obj2 = selectedRevitTitleBlock.SymbolId;
				if (obj2 != null)
				{
					goto IL_01e6;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = ElementId.InvalidElementId;
			goto IL_01e6;
			IL_01e6:
			ElementId elementId = (ElementId)obj2;
			if (elementId == ElementId.InvalidElementId)
			{
				elementId = new FilteredElementCollector(OqKiPfT1STM).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsElementType().FirstElementId();
			}
			MongDonViewTemplateOption selectedDraftingViewTemplate = SelectedDraftingViewTemplate;
			object obj3;
			if (selectedDraftingViewTemplate == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = selectedDraftingViewTemplate.ViewId;
				if (obj3 != null)
				{
					goto IL_020d;
				}
			}
			obj3 = ElementId.InvalidElementId;
			goto IL_020d;
			IL_020d:
			ElementId elementId2 = (ElementId)obj3;
			ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(wr6iT0evs7K(), OqKiPfT1STM, "MONG_DON");
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			List<string> list2 = new List<string>();
			using (TransactionGroup transactionGroup = new TransactionGroup(OqKiPfT1STM, "HT: Cập Nhật Bản Vẽ & Thống Kê Móng Đơn"))
			{
				transactionGroup.Start();
				RevitDraftingRenderer revitDraftingRenderer = new RevitDraftingRenderer(OqKiPfT1STM, num);
				revitDraftingRenderer.T4ysjDrZVID();
				List<MongDonFootingItem> list3 = new List<MongDonFootingItem>();
				foreach (MongDonFootingItem item in list)
				{
					string text = tvvi3FQtekd(item.Mark ?? "MD-1");
					ShopSheetBindingRecord shopSheetBindingRecord_ = KqFi3lGKbnF(shopDomainSyncState, item.Mark, text);
					if (item.ElementIds != null && item.ElementIds.Any((ElementId id) => OqKiPfT1STM.GetElement(id) != null) && (RmNi3NRR8YP<ViewPlan>(OqKiPfT1STM, IaFi39qS2x4(shopSheetBindingRecord_, "PLAN"), "MB - " + text) != null || RmNi3NRR8YP<ViewSection>(OqKiPfT1STM, IaFi39qS2x4(shopSheetBindingRecord_, "SEC11"), "MC 1-1 - " + text) != null || RmNi3NRR8YP<ViewSection>(OqKiPfT1STM, IaFi39qS2x4(shopSheetBindingRecord_, "SEC22"), "MC 2-2 - " + text) != null || RmNi3NRR8YP<ViewSection>(OqKiPfT1STM, IaFi39qS2x4(shopSheetBindingRecord_, "SECAA"), "MC A-A - " + text) != null))
					{
						list3.Add(item);
					}
				}
				if (list3.Count > 0)
				{
					nZai3Gf0igs(list3);
				}
				foreach (MongDonFootingItem item2 in list)
				{
					string FvMRGO90V0Y = tvvi3FQtekd(item2.Mark ?? "MD-1");
					Element element = item2.ElementIds?.Select((ElementId id) => OqKiPfT1STM.GetElement(id)).FirstOrDefault((Element e) => e?.IsValidObject ?? false);
					ShopSheetBindingRecord shopSheetBindingRecord = KqFi3lGKbnF(shopDomainSyncState, item2.Mark, FvMRGO90V0Y);
					ViewPlan viewPlan = RmNi3NRR8YP<ViewPlan>(OqKiPfT1STM, IaFi39qS2x4(shopSheetBindingRecord, "PLAN"), "MB - " + FvMRGO90V0Y);
					ViewSection viewSection = RmNi3NRR8YP<ViewSection>(OqKiPfT1STM, IaFi39qS2x4(shopSheetBindingRecord, "SEC11"), "MC 1-1 - " + FvMRGO90V0Y);
					ViewSection viewSection2 = RmNi3NRR8YP<ViewSection>(OqKiPfT1STM, IaFi39qS2x4(shopSheetBindingRecord, "SEC22"), "MC 2-2 - " + FvMRGO90V0Y);
					ViewSection viewSection3 = RmNi3NRR8YP<ViewSection>(OqKiPfT1STM, IaFi39qS2x4(shopSheetBindingRecord, "SECAA"), "MC A-A - " + FvMRGO90V0Y);
					ViewSheet viewSheet = xw2i33w2XGn(OqKiPfT1STM, shopSheetBindingRecord?.SheetUniqueId, "KC-" + FvMRGO90V0Y, "CHI TIẾT MÓNG ĐƠN " + item2.Mark);
					if (viewSheet == null || (shopSheetBindingRecord == null && viewPlan == null && viewSection == null && viewSection2 == null && viewSection3 == null))
					{
						viewSheet = null;
					}
					HashSet<string> hashSet = sFQi3xkDABr(shopSheetBindingRecord, "PLAN");
					HashSet<string> hashSet2 = sFQi3xkDABr(shopSheetBindingRecord, "SEC11");
					HashSet<string> hashSet3 = sFQi3xkDABr(shopSheetBindingRecord, "SEC22");
					HashSet<string> hashSet4 = sFQi3xkDABr(shopSheetBindingRecord, "SECAA");
					if (element != null && (viewPlan != null || viewSection != null || viewSection2 != null || viewSection3 != null))
					{
						Dictionary<long, XYZ> dictionary = J0wi3vIVnLB(viewSheet);
						ElementId elementId3 = viewSection?.Id;
						ElementId elementId4 = viewSection2?.Id;
						ElementId elementId5 = viewSection3?.Id;
						bool flag = false;
						bool flag2 = false;
						bool flag3 = false;
						HashSet<long> hashSet_ = new HashSet<long>();
						HashSet<long> hashSet_2 = new HashSet<long>();
						HashSet<long> hashSet_3 = new HashSet<long>();
						HashSet<long> hashSet_4 = new HashSet<long>();
						using (Transaction transaction = new Transaction(OqKiPfT1STM, "HT: Cập nhật hình học View " + FvMRGO90V0Y))
						{
							transaction.Start();
							if (viewPlan == null)
							{
								goto IL_05e6;
							}
							MongDonViewTemplateOption selectedRevitPlanViewTemplate = SelectedRevitPlanViewTemplate;
							object obj4;
							if (selectedRevitPlanViewTemplate == null)
							{
								obj4 = null;
							}
							else
							{
								obj4 = selectedRevitPlanViewTemplate.ViewId;
								if (obj4 != null)
								{
									goto IL_0867;
								}
							}
							obj4 = ElementId.InvalidElementId;
							goto IL_0867;
							IL_05ed:
							if (viewSection2 == null || !ShowSection22)
							{
								goto IL_05fc;
							}
							MongDonViewTemplateOption selectedRevitSectionViewTemplate = SelectedRevitSectionViewTemplate;
							object obj5;
							if (selectedRevitSectionViewTemplate == null)
							{
								obj5 = null;
							}
							else
							{
								obj5 = selectedRevitSectionViewTemplate.ViewId;
								if (obj5 != null)
								{
									goto IL_081c;
								}
							}
							obj5 = ElementId.InvalidElementId;
							goto IL_081c;
							IL_05fc:
							if (viewSection3 != null && ShowSectionAA)
							{
								ElementId elementId_ = fEei376wNwg();
								ViewFamilyType viewFamilyType_ = rRLi3OlmKAA(OqKiPfT1STM, SelectedRevitColumnSectionFamilyType ?? SelectedRevitSectionFamilyType, elementId_);
								if (TrUi3qPmXpD(OqKiPfT1STM, element, item2, out var element_, out var boundingBoxXYZ_, out var double_))
								{
									if (!h3bi3X3kXnv(OqKiPfT1STM, viewSection3, boundingBoxXYZ_, double_, viewFamilyType_, elementId_, num))
									{
										viewSection3 = i9qi3g22VCt(OqKiPfT1STM, element, item2, num);
										if (elementId5 != null && viewSection3 != null && elementId5 != viewSection3.Id && OqKiPfT1STM.GetElement(elementId5) != null)
										{
											try
											{
												OqKiPfT1STM.Delete(elementId5);
											}
											catch
											{
											}
										}
										flag3 = viewSection3 != null;
									}
									if (viewSection3 != null)
									{
										if (element_ != null)
										{
											AYxi32Ytija(OqKiPfT1STM, viewSection3, element_);
										}
										AYxi32Ytija(OqKiPfT1STM, viewSection3, element);
										if (!flag3)
										{
											wiJi3DoXvdx(OqKiPfT1STM, viewSection3, "MONG_DON:" + FvMRGO90V0Y + ":SECAA", hashSet4);
										}
										hashSet_4 = u3vi3Ru88G2(OqKiPfT1STM, viewSection3);
									}
								}
							}
							transaction.Commit();
							goto end_IL_05d7;
							IL_081c:
							ElementId elementId_2 = (ElementId)obj5;
							ViewFamilyType viewFamilyType_2 = rRLi3OlmKAA(OqKiPfT1STM, SelectedRevitSectionFamilyType, elementId_2);
							if (s2Ai362Dp8B(OqKiPfT1STM, element, item2, bool_5: true, out var boundingBoxXYZ_2, out var double_2))
							{
								if (!h3bi3X3kXnv(OqKiPfT1STM, viewSection2, boundingBoxXYZ_2, double_2, viewFamilyType_2, elementId_2, num))
								{
									viewSection2 = Tu3i3QoIvtG(OqKiPfT1STM, element, item2, bool_5: true, num);
									if (elementId4 != null && viewSection2 != null && elementId4 != viewSection2.Id && OqKiPfT1STM.GetElement(elementId4) != null)
									{
										try
										{
											OqKiPfT1STM.Delete(elementId4);
										}
										catch
										{
										}
									}
									flag2 = viewSection2 != null;
								}
								if (viewSection2 != null)
								{
									S8Vi30XgMWd(OqKiPfT1STM, viewSection2, element);
									if (!flag2)
									{
										wiJi3DoXvdx(OqKiPfT1STM, viewSection2, "MONG_DON:" + FvMRGO90V0Y + ":SEC22", hashSet3);
									}
									hashSet_3 = u3vi3Ru88G2(OqKiPfT1STM, viewSection2);
								}
							}
							goto IL_05fc;
							IL_07a1:
							object obj8;
							ElementId elementId_3 = (ElementId)obj8;
							ViewFamilyType viewFamilyType_3 = rRLi3OlmKAA(OqKiPfT1STM, SelectedRevitSectionFamilyType, elementId_3);
							if (s2Ai362Dp8B(OqKiPfT1STM, element, item2, bool_5: false, out var boundingBoxXYZ_3, out var double_3))
							{
								if (!h3bi3X3kXnv(OqKiPfT1STM, viewSection, boundingBoxXYZ_3, double_3, viewFamilyType_3, elementId_3, num))
								{
									viewSection = Tu3i3QoIvtG(OqKiPfT1STM, element, item2, bool_5: false, num);
									if (elementId3 != null && viewSection != null && elementId3 != viewSection.Id && OqKiPfT1STM.GetElement(elementId3) != null)
									{
										try
										{
											OqKiPfT1STM.Delete(elementId3);
										}
										catch
										{
										}
									}
									flag = viewSection != null;
								}
								if (viewSection != null)
								{
									S8Vi30XgMWd(OqKiPfT1STM, viewSection, element);
									if (!flag)
									{
										wiJi3DoXvdx(OqKiPfT1STM, viewSection, "MONG_DON:" + FvMRGO90V0Y + ":SEC11", hashSet2);
									}
									hashSet_2 = u3vi3Ru88G2(OqKiPfT1STM, viewSection);
								}
							}
							goto IL_05ed;
							IL_0867:
							ElementId elementId_4 = (ElementId)obj4;
							ViewFamilyType viewFamilyType_4 = OqKiPfT1STM.GetElement(viewPlan.GetTypeId()) as ViewFamilyType;
							C9xiTAXIvRv(viewPlan, viewFamilyType_4, num, elementId_4);
							D9Hi3wWgsfm(OqKiPfT1STM, viewPlan, element, item2);
							wiJi3DoXvdx(OqKiPfT1STM, viewPlan, "MONG_DON:" + FvMRGO90V0Y + ":PLAN", hashSet);
							hashSet_ = u3vi3Ru88G2(OqKiPfT1STM, viewPlan);
							goto IL_05e6;
							IL_05e6:
							if (viewSection == null || !ShowSection11)
							{
								goto IL_05ed;
							}
							MongDonViewTemplateOption selectedRevitSectionViewTemplate2 = SelectedRevitSectionViewTemplate;
							if (selectedRevitSectionViewTemplate2 == null)
							{
								obj8 = null;
							}
							else
							{
								obj8 = selectedRevitSectionViewTemplate2.ViewId;
								if (obj8 != null)
								{
									goto IL_07a1;
								}
							}
							obj8 = ElementId.InvalidElementId;
							goto IL_07a1;
							end_IL_05d7:;
						}
						if (viewPlan != null)
						{
							juZi3feh9tC(OqKiPfT1STM, viewPlan, element, item2, num, bool_5: true);
						}
						bool isCreateDimHeight = lsSiPIZD4js.IsCreateDimHeight;
						bool isCreateSpotElevation = lsSiPIZD4js.IsCreateSpotElevation;
						bool cleanupTags = lsSiPIZD4js.CleanupTags;
						bool cleanupDimensions = lsSiPIZD4js.CleanupDimensions;
						bool cleanupDetailLines = lsSiPIZD4js.CleanupDetailLines;
						bool cleanupDetailComponents = lsSiPIZD4js.CleanupDetailComponents;
						try
						{
							JrOiRpRL1V8 = isCreateSpotElevation;
							lsSiPIZD4js.IsCreateDimHeight = false;
							lsSiPIZD4js.IsCreateSpotElevation = false;
							lsSiPIZD4js.CleanupTags = false;
							lsSiPIZD4js.CleanupDimensions = false;
							lsSiPIZD4js.CleanupDetailLines = false;
							lsSiPIZD4js.CleanupDetailComponents = false;
							McnMongDonAnnotator mcnMongDonAnnotator = new McnMongDonAnnotator(fkQiP2ifK3B, lsSiPIZD4js)
							{
								TargetFoundationElementId = element.Id
							};
							if (viewSection != null && ShowSection11)
							{
								try
								{
									mcnMongDonAnnotator.RinicXmOnJq(viewSection);
									using Transaction transaction2 = new Transaction(OqKiPfT1STM, "HT: Bổ sung MC 1-1 " + FvMRGO90V0Y);
									transaction2.Start();
									spoi35Jpina(OqKiPfT1STM, viewSection, element, item2, bool_5: false, num, bool_6: true);
									transaction2.Commit();
								}
								catch
								{
								}
							}
							if (viewSection2 != null && ShowSection22)
							{
								try
								{
									mcnMongDonAnnotator.RinicXmOnJq(viewSection2);
									using Transaction transaction3 = new Transaction(OqKiPfT1STM, "HT: Bổ sung MC 2-2 " + FvMRGO90V0Y);
									transaction3.Start();
									spoi35Jpina(OqKiPfT1STM, viewSection2, element, item2, bool_5: true, num, bool_6: true);
									transaction3.Commit();
								}
								catch
								{
								}
							}
						}
						finally
						{
							lsSiPIZD4js.IsCreateDimHeight = isCreateDimHeight;
							lsSiPIZD4js.IsCreateSpotElevation = isCreateSpotElevation;
							lsSiPIZD4js.CleanupTags = cleanupTags;
							lsSiPIZD4js.CleanupDimensions = cleanupDimensions;
							lsSiPIZD4js.CleanupDetailLines = cleanupDetailLines;
							lsSiPIZD4js.CleanupDetailComponents = cleanupDetailComponents;
						}
						if (viewSection3 != null && ShowSectionAA)
						{
							try
							{
								using Transaction transaction4 = new Transaction(OqKiPfT1STM, "HT: Ghi chú MC A-A " + FvMRGO90V0Y);
								transaction4.Start();
								k62i3aqHd9P(OqKiPfT1STM, viewSection3, element, item2, num);
								transaction4.Commit();
							}
							catch (Exception ex)
							{
								aq6i3Y8JPPO("Cap nhat MC A-A loi: " + ex.Message);
							}
						}
						hashSet.Clear();
						hashSet2.Clear();
						hashSet3.Clear();
						hashSet4.Clear();
						using (Transaction transaction5 = new Transaction(OqKiPfT1STM, "HT: Hoàn thiện View " + FvMRGO90V0Y))
						{
							transaction5.Start();
							string text2 = viewSection?.Name;
							string text3 = viewSection2?.Name;
							string text4 = viewSection3?.Name;
							if (viewPlan != null)
							{
								PEeiZ997kBw(OqKiPfT1STM, viewPlan, element, item2, bool_5: true, new HashSet<string>(new string[2] { text2, text3 }.Where((string x) => x != null)));
								adHiZxHVH8J(viewPlan, item2.PlanTitleText + " " + item2.FootingSizeSubtitle);
								gxvi3JB1qow(OqKiPfT1STM, viewPlan, hashSet_, "MONG_DON:" + FvMRGO90V0Y + ":PLAN", hashSet);
								num2++;
							}
							if (viewSection != null && ShowSection11)
							{
								PEeiZ997kBw(OqKiPfT1STM, viewSection, element, item2, bool_5: false, new HashSet<string>(new string[1] { text4 }.Where((string x) => x != null)));
								adHiZxHVH8J(viewSection, "MẶT CẮT 1-1");
								gxvi3JB1qow(OqKiPfT1STM, viewSection, hashSet_2, "MONG_DON:" + FvMRGO90V0Y + ":SEC11", hashSet2);
								num2++;
							}
							if (viewSection2 != null && ShowSection22)
							{
								PEeiZ997kBw(OqKiPfT1STM, viewSection2, element, item2, bool_5: false, new HashSet<string>(new string[1] { text4 }.Where((string x) => x != null)));
								adHiZxHVH8J(viewSection2, "MẶT CẮT 2-2");
								gxvi3JB1qow(OqKiPfT1STM, viewSection2, hashSet_3, "MONG_DON:" + FvMRGO90V0Y + ":SEC22", hashSet3);
								num2++;
							}
							if (viewSection3 != null && ShowSectionAA)
							{
								PEeiZ997kBw(OqKiPfT1STM, viewSection3, element, item2, bool_5: false, new HashSet<string>());
								adHiZxHVH8J(viewSection3, "MẶT CẮT A-A");
								gxvi3JB1qow(OqKiPfT1STM, viewSection3, hashSet_4, "MONG_DON:" + FvMRGO90V0Y + ":SECAA", hashSet4);
								num2++;
							}
							transaction5.Commit();
						}
						if (viewSheet != null && (flag | flag2 | flag3))
						{
							using Transaction transaction6 = new Transaction(OqKiPfT1STM, "HT: Đồng bộ Viewport thay thế " + FvMRGO90V0Y);
							transaction6.Start();
							if (flag && viewSection != null)
							{
								XYZ xyz_ = ((elementId3 != null && dictionary.TryGetValue(elementId3.bqynAg4Pog4(), out var value)) ? value : null);
								FL5i3Bh1oKi(OqKiPfT1STM, viewSheet, viewSection, "1", xyz_);
							}
							if (flag2 && viewSection2 != null)
							{
								XYZ xyz_2 = ((elementId4 != null && dictionary.TryGetValue(elementId4.bqynAg4Pog4(), out var value2)) ? value2 : null);
								FL5i3Bh1oKi(OqKiPfT1STM, viewSheet, viewSection2, "2", xyz_2);
							}
							if (flag3 && viewSection3 != null)
							{
								XYZ xyz_3 = ((elementId5 != null && dictionary.TryGetValue(elementId5.bqynAg4Pog4(), out var value3)) ? value3 : null);
								FL5i3Bh1oKi(OqKiPfT1STM, viewSheet, viewSection3, "A", xyz_3);
							}
							transaction6.Commit();
						}
					}
					string text5 = ShopDrawingNamingHelper.ubQsNj4rIHM("MONG_DON", FvMRGO90V0Y);
					string text6 = "TK THÉP - " + FvMRGO90V0Y;
					ViewDrafting viewDrafting = RmNi3NRR8YP<ViewDrafting>(OqKiPfT1STM, IaFi39qS2x4(shopSheetBindingRecord, "SCHEDULE"), text5) ?? XCYi3T7rRv7(OqKiPfT1STM, text6);
					ViewDrafting viewDrafting2 = viewDrafting;
					if (IncludeRebarSchedule)
					{
						List<string> list4 = new List<string> { text6 };
						list4.AddRange(ShopDrawingNamingHelper.yOlsNTW8FPw("MONG_DON", FvMRGO90V0Y, 0, bool_0: false));
						string string_ = (string.IsNullOrWhiteSpace(SelectedConfigName) ? null : SelectedConfigName);
						DrawingScene tmcTvYsmzVDt6gxiuBxi_ = MongDonRebarScheduleBuilder.RvkiBjoXQVk(item2, num, string_);
						ViewDrafting viewDrafting3 = revitDraftingRenderer.awlsjwRqBZK(tmcTvYsmzVDt6gxiuBxi_, text5, elementId2, viewDrafting?.UniqueId, bool_0: true, text6, bool_1: true, list4)?.View;
						if (viewDrafting3 != null)
						{
							viewDrafting2 = viewDrafting3;
							num3++;
						}
					}
					if (viewSheet != null)
					{
						using (Transaction transaction7 = new Transaction(OqKiPfT1STM, "HT: Đồng bộ Sheet 3D " + FvMRGO90V0Y))
						{
							transaction7.Start();
							Uhii3kik4V6(OqKiPfT1STM, viewSheet, elementId);
							if (viewDrafting2 != null)
							{
								adHiZxHVH8J(viewDrafting2, "BẢNG THỐNG KÊ THÉP");
								if (IncludeRebarSchedule)
								{
									FL5i3Bh1oKi(OqKiPfT1STM, viewSheet, viewDrafting2, "TK", null);
								}
							}
							transaction7.Commit();
						}
						kQ3i3m8jMux(shopDomainSyncState, item2.Mark ?? FvMRGO90V0Y, FvMRGO90V0Y, viewSheet, elementId, num, viewPlan, hashSet, viewSection, hashSet2, viewSection2, hashSet3, viewSection3, hashSet4, viewDrafting2);
						list2.Add(viewSheet.SheetNumber + " - " + viewSheet.Name);
					}
					else if (viewPlan != null || viewSection != null || viewSection2 != null || viewSection3 != null || viewDrafting2 != null)
					{
						kQ3i3m8jMux(shopDomainSyncState, item2.Mark ?? FvMRGO90V0Y, FvMRGO90V0Y, null, elementId, num, viewPlan, hashSet, viewSection, hashSet2, viewSection2, hashSet3, viewSection3, hashSet4, viewDrafting2);
					}
					string XpERG7vPsU5 = kYdiTpoT6TH(item2, FvMRGO90V0Y);
					ShopSheetBindingRecord shopSheetBindingRecord2 = shopDomainSyncState.RevitSheets.FirstOrDefault((ShopSheetBindingRecord r) =>
					{
						if (r == null || r.IsScheduleSheet || r.IsPerComponentView)
						{
							return false;
						}
						if (string.Equals(r.ScheduleComponentKey, XpERG7vPsU5, StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
						return r.Slots != null && r.Slots.Any((ShopSlotBindingRecord s) => s != null && string.Equals(s.ComponentKey, XpERG7vPsU5, StringComparison.OrdinalIgnoreCase));
					}) ?? NMpi3Mq4p9o(shopDomainSyncState, item2.Mark, FvMRGO90V0Y);
					string text7 = ShopDrawingNamingHelper.iV3sNxxpYwV("MONG_DON", FvMRGO90V0Y);
					List<string> list5 = new List<string>
					{
						"MÓNG " + FvMRGO90V0Y + " - CT",
						"CT Móng Đơn - " + FvMRGO90V0Y,
						"HT_CT MONG DON " + FvMRGO90V0Y
					};
					list5.AddRange(ShopDrawingNamingHelper.NAfsNcgt2Ur("MONG_DON", FvMRGO90V0Y));
					ViewDrafting viewDrafting4 = RmNi3NRR8YP<ViewDrafting>(OqKiPfT1STM, shopSheetBindingRecord2?.ViewUniqueId, text7);
					if (viewDrafting4 == null)
					{
						foreach (string item3 in list5)
						{
							viewDrafting4 = XCYi3T7rRv7(OqKiPfT1STM, item3);
							if (viewDrafting4 != null)
							{
								break;
							}
						}
					}
					ViewSheet viewSheet2 = null;
					if (shopSheetBindingRecord2 != null && !string.IsNullOrWhiteSpace(shopSheetBindingRecord2.SheetUniqueId))
					{
						viewSheet2 = OqKiPfT1STM.GetElement(shopSheetBindingRecord2.SheetUniqueId) as ViewSheet;
					}
					if (viewSheet2 == null && viewDrafting4 != null)
					{
						viewSheet2 = adEi3ZJG5HQ(OqKiPfT1STM, viewDrafting4);
					}
					string text8 = ((shopSheetBindingRecord2 != null && !string.IsNullOrWhiteSpace(shopSheetBindingRecord2.LastAutoViewName)) ? shopSheetBindingRecord2.LastAutoViewName : list5[0]);
					List<RebarScheduleRowItem> list6 = h4viTtXpED8(item2);
					if (list6.Count > 0)
					{
						int int_ = list6.FirstOrDefault((RebarScheduleRowItem r) => r != null && !r.IsGroupHeaderRow)?.NumComps ?? 1;
						ShopDomainSyncService.mSEsN7Lfwu8(shopDomainSyncState, XpERG7vPsU5, FvMRGO90V0Y, "MÓNG ĐƠN", int_, list6);
					}
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
					dictionary2[XpERG7vPsU5] = FvMRGO90V0Y;
					dictionary2[FvMRGO90V0Y] = FvMRGO90V0Y;
					ShopDrawingNamingHelper.OM3sNJCH1DH(OqKiPfT1STM, shopDomainSyncState, "MONG_DON", dictionary2);
					if (viewSheet2 == null && viewDrafting4 == null)
					{
						continue;
					}
					MongDonShopScene mongDonShopScene = MongDonDraftSceneBuilder.EELivTtCkqK(item2, lsSiPIZD4js, PreviewMode);
					if (mongDonShopScene == null || mongDonShopScene.Primitives.Count <= 0)
					{
						continue;
					}
					double num5 = 0.0 - mongDonShopScene.MinX + 200.0;
					double num6 = 0.0 - mongDonShopScene.MinY + 200.0;
					DrawingScene drawingScene_2 = MongDonDraftSceneBuilder.ToDraftScene(mongDonShopScene, num, num5, num6);
					if (viewSheet2 == null)
					{
						if (viewDrafting4 != null)
						{
							DraftingSheetResult draftingSheetResult2 = revitDraftingRenderer.awlsjwRqBZK(drawingScene_2, text7, elementId2, viewDrafting4.UniqueId, bool_0: true, text8, bool_1: false, list5);
							if (draftingSheetResult2?.View != null)
							{
								MongDonCadExporter.gabiBhCWVcF(OqKiPfT1STM, draftingSheetResult2.View, mongDonShopScene, num5, num6);
							}
							yOFi3j5DQMk(shopDomainSyncState, XpERG7vPsU5, FvMRGO90V0Y, text7, num, elementId, draftingSheetResult2);
							if (draftingSheetResult2?.View != null && draftingSheetResult2.View.IsValidObject)
							{
								ShopDrawingNamingHelper.NKesNRu2qtE(OqKiPfT1STM, new List<DraftingViewRenamePlan>
								{
									new DraftingViewRenamePlan
									{
										View = draftingSheetResult2.View,
										TargetName = text7,
										PreviousAutoName = text8,
										Record = NMpi3Mq4p9o(shopDomainSyncState, XpERG7vPsU5, FvMRGO90V0Y)
									}
								});
							}
							num4++;
						}
						continue;
					}
					ElementId elementId_5 = elementId;
					ViewSheet viewSheet_ = viewSheet2;
					Action<ViewSheet> action_ = (ViewSheet s) =>
					{
						s.Name = "CHI TIẾT MÓNG ĐƠN " + FvMRGO90V0Y;
						rjwi3A2XHQN(OqKiPfT1STM, s, "KC-" + FvMRGO90V0Y);
					};
					object obj12;
					if (viewDrafting4 != null)
					{
						obj12 = viewDrafting4.UniqueId;
						if (obj12 != null)
						{
							goto IL_18ca;
						}
					}
					else
					{
						obj12 = null;
					}
					obj12 = shopSheetBindingRecord2?.ViewUniqueId;
					goto IL_18ca;
					IL_18ca:
					DraftingSheetResult draftingSheetResult3 = revitDraftingRenderer.eWhsjh5B7j8(drawingScene_2, text7, elementId_5, viewSheet_, action_, elementId2, (string)obj12, viewSheet2.UniqueId, bool_0: true, bool_1: true, text8, bool_2: false, list5);
					if (draftingSheetResult3?.View != null)
					{
						MongDonCadExporter.gabiBhCWVcF(OqKiPfT1STM, draftingSheetResult3.View, mongDonShopScene, num5, num6);
					}
					yOFi3j5DQMk(shopDomainSyncState, XpERG7vPsU5, FvMRGO90V0Y, text7, num, elementId, draftingSheetResult3);
					if (draftingSheetResult3?.View != null && draftingSheetResult3.View.IsValidObject)
					{
						ShopDrawingNamingHelper.NKesNRu2qtE(OqKiPfT1STM, new List<DraftingViewRenamePlan>
						{
							new DraftingViewRenamePlan
							{
								View = draftingSheetResult3.View,
								TargetName = text7,
								PreviousAutoName = text8,
								Record = NMpi3Mq4p9o(shopDomainSyncState, XpERG7vPsU5, FvMRGO90V0Y)
							}
						});
					}
					num4++;
					if (draftingSheetResult3?.Sheet != null)
					{
						list2.Add(draftingSheetResult3.Sheet.SheetNumber + " - " + draftingSheetResult3.Sheet.Name);
					}
				}
				ShopDomainSyncService.txQsNhpcOuh(wr6iT0evs7K(), OqKiPfT1STM, shopDomainSyncState);
				transactionGroup.Assimilate();
			}
			rZui3UqaweP();
			D8diTzeZR9w();
			List<string> list7 = list2.Where((string x) => !string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
			if (num2 != 0 || num3 != 0 || num4 != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("Đã cập nhật đồng bộ bản vẽ móng đơn (giữ nguyên ghi chú thủ công & vị trí Viewport):");
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(48, 1, stringBuilder2);
				handler.AppendLiteral("• View chi tiết 3D (MB / 1-1 / 2-2 / A-A): ");
				handler.AppendFormatted(num2);
				handler.AppendLiteral(" view");
				stringBuilder3.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
				handler.AppendLiteral("• Bảng thống kê thép (TK THÉP): ");
				handler.AppendFormatted(num3);
				handler.AppendLiteral(" bảng");
				stringBuilder4.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(37, 1, stringBuilder2);
				handler.AppendLiteral("• Bản vẽ Drafting 2D / Sheet CT: ");
				handler.AppendFormatted(num4);
				handler.AppendLiteral(" bản");
				stringBuilder5.AppendLine(ref handler);
				if (list7.Count > 0)
				{
					stringBuilder.AppendLine();
					stringBuilder.AppendLine("Các Sheet đã đồng bộ:");
					foreach (string item4 in list7)
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder6 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(4, 1, stringBuilder2);
						handler.AppendLiteral("  - ");
						handler.AppendFormatted(item4);
						stringBuilder6.AppendLine(ref handler);
					}
				}
				StatusMessage = $"Đã cập nhật {num2} View 3D, {num3} TK thép, {num4} Drafting.";
				Autodesk.Revit.UI.TaskDialog.Show("Cập Nhật Bản Vẽ & Thống Kê", stringBuilder.ToString().TrimEnd());
			}
			else
			{
				StatusMessage = "Không tìm thấy View hoặc Sheet đã xuất để cập nhật.";
				Autodesk.Revit.UI.TaskDialog.Show("Cập Nhật Bản Vẽ & Thống Kê", "Chưa tìm thấy View 3D, Bảng thống kê thép hoặc Drafting Sheet nào cho nhóm móng đang chọn.\nVui lòng bấm 'Tạo Sheet Revit' hoặc 'Dàn trang Drafting' trước, sau đó dùng 'Cập nhật BV + TK' để đồng bộ thay đổi.");
			}
		}
		catch (Exception ex2)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Cập Nhật Bản Vẽ & Thống Kê", "Lỗi khi cập nhật bản vẽ & thống kê: " + ex2.Message);
		}
	}

	private static ShopSheetBindingRecord KqFi3lGKbnF(ShopDomainSyncState shopDomainSyncState_0, string string_5, string string_6)
	{
		if (shopDomainSyncState_0?.RevitSheets == null)
		{
			return null;
		}
		string wQqRG4QbxfH = (string_5 ?? "").Trim();
		string Oi6RGEmkFeb = (string_6 ?? "").Trim();
		return shopDomainSyncState_0.RevitSheets.FirstOrDefault((ShopSheetBindingRecord r) =>
		{
			if (r == null || !r.IsPerComponentView || r.IsScheduleSheet)
			{
				return false;
			}
			return string.Equals(r.ViewName, "MONG_DON_SHEET:" + Oi6RGEmkFeb, StringComparison.OrdinalIgnoreCase) || (r.Slots != null && r.Slots.Any((ShopSlotBindingRecord s) =>
			{
				if (s == null)
				{
					return false;
				}
				return string.Equals(s.BaseComponentName, Oi6RGEmkFeb, StringComparison.OrdinalIgnoreCase) || string.Equals(s.BaseComponentName, wQqRG4QbxfH, StringComparison.OrdinalIgnoreCase);
			}));
		});
	}

	private static ShopSheetBindingRecord NMpi3Mq4p9o(ShopDomainSyncState shopDomainSyncState_0, object object_3, string string_5)
	{
		if (shopDomainSyncState_0?.RevitSheets != null)
		{
			string U31RGYjXMFZ = ((string)(object_3 ?? "")).Trim();
			string Dr5RGFoK3Yf = (string_5 ?? "").Trim();
			return shopDomainSyncState_0.RevitSheets.FirstOrDefault((ShopSheetBindingRecord r) =>
			{
				if (r == null || r.IsPerComponentView || r.IsScheduleSheet)
				{
					return false;
				}
				if (string.Equals(r.ViewName, "MÓNG " + Dr5RGFoK3Yf + " - CT", StringComparison.OrdinalIgnoreCase) || string.Equals(r.ViewName, "CT Móng Đơn - " + Dr5RGFoK3Yf, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				return r.Slots != null && r.Slots.Any((ShopSlotBindingRecord s) => s != null && (string.Equals(s.BaseComponentName, Dr5RGFoK3Yf, StringComparison.OrdinalIgnoreCase) || string.Equals(s.ComponentKey, U31RGYjXMFZ, StringComparison.OrdinalIgnoreCase)));
			});
		}
		return null;
	}

	private static string IaFi39qS2x4(ShopSheetBindingRecord shopSheetBindingRecord_0, string string_5)
	{
		if (shopSheetBindingRecord_0?.Slots == null || string.IsNullOrWhiteSpace(string_5))
		{
			return null;
		}
		return shopSheetBindingRecord_0.Slots.FirstOrDefault((ShopSlotBindingRecord s) => s != null && !string.IsNullOrWhiteSpace(s.ComponentKey) && s.ComponentKey.EndsWith("|" + string_5, StringComparison.OrdinalIgnoreCase))?.OwnerKey;
	}

	private static HashSet<string> sFQi3xkDABr(ShopSheetBindingRecord shopSheetBindingRecord_0, string string_5)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (shopSheetBindingRecord_0?.Slots == null || string.IsNullOrWhiteSpace(string_5))
		{
			return hashSet;
		}
		ShopSlotBindingRecord shopSlotBindingRecord = shopSheetBindingRecord_0.Slots.FirstOrDefault((ShopSlotBindingRecord s) => s != null && !string.IsNullOrWhiteSpace(s.ComponentKey) && s.ComponentKey.EndsWith("|" + string_5, StringComparison.OrdinalIgnoreCase));
		if (shopSlotBindingRecord != null && !string.IsNullOrWhiteSpace(shopSlotBindingRecord.LastConfigHash))
		{
			string[] array = shopSlotBindingRecord.LastConfigHash.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				if (!string.IsNullOrWhiteSpace(text))
				{
					hashSet.Add(text.Trim());
				}
			}
		}
		return hashSet;
	}

	private void kQ3i3m8jMux(ShopDomainSyncState shopDomainSyncState_0, string string_5, string string_6, ViewSheet viewSheet_0, ElementId elementId_0, int int_0, ViewPlan viewPlan_0, ICollection<string> icollection_0, ViewSection viewSection_0, ICollection<string> icollection_1, ViewSection viewSection_1, ICollection<string> icollection_2, ViewSection viewSection_2, ICollection<string> icollection_3, ViewDrafting viewDrafting_0)
	{
		if (shopDomainSyncState_0 == null)
		{
			return;
		}
		if (shopDomainSyncState_0.RevitSheets == null)
		{
			shopDomainSyncState_0.RevitSheets = new List<ShopSheetBindingRecord>();
		}
		string viewName = "MONG_DON_SHEET:" + string_6;
		ShopSheetBindingRecord shopSheetBindingRecord = KqFi3lGKbnF(shopDomainSyncState_0, string_5, string_6);
		if (shopSheetBindingRecord == null)
		{
			shopSheetBindingRecord = new ShopSheetBindingRecord
			{
				Domain = "MONG_DON",
				IsPerComponentView = true,
				IsScheduleSheet = false,
				ViewName = viewName
			};
			shopDomainSyncState_0.RevitSheets.Add(shopSheetBindingRecord);
		}
		shopSheetBindingRecord.Domain = "MONG_DON";
		shopSheetBindingRecord.IsPerComponentView = true;
		shopSheetBindingRecord.IsScheduleSheet = false;
		shopSheetBindingRecord.ViewName = viewName;
		shopSheetBindingRecord.FrameScale = int_0;
		if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
		{
			Element element = OqKiPfT1STM?.GetElement(elementId_0);
			if (element != null)
			{
				shopSheetBindingRecord.TitleBlockSymbolUniqueId = element.UniqueId;
			}
		}
		if (viewSheet_0 != null)
		{
			shopSheetBindingRecord.SheetUniqueId = viewSheet_0.UniqueId;
			shopSheetBindingRecord.SheetNumber = viewSheet_0.SheetNumber;
			shopSheetBindingRecord.SheetName = viewSheet_0.Name;
		}
		List<ShopSlotBindingRecord> EPxRhnR5ASI = new List<ShopSlotBindingRecord>();
		UJFiPRMyEUU("PLAN", viewPlan_0, icollection_0);
		UJFiPRMyEUU("SEC11", viewSection_0, icollection_1);
		UJFiPRMyEUU("SEC22", viewSection_1, icollection_2);
		UJFiPRMyEUU("SECAA", viewSection_2, icollection_3);
		UJFiPRMyEUU("SCHEDULE", viewDrafting_0, null);
		shopSheetBindingRecord.Slots = EPxRhnR5ASI;
		void UJFiPRMyEUU(string text, Element element_0, ICollection<string> collection)
		{
			if (element_0 != null)
			{
				EPxRhnR5ASI.Add(new ShopSlotBindingRecord
				{
					ComponentKey = string_6 + "|" + text,
					BaseComponentName = string_6,
					OwnerKey = element_0.UniqueId,
					FrameScale = int_0,
					LastConfigHash = ((collection != null && collection.Count > 0) ? string.Join(",", collection) : "")
				});
			}
		}
	}

	private void yOFi3j5DQMk(ShopDomainSyncState shopDomainSyncState_0, string string_5, string string_6, string string_7, int int_0, ElementId elementId_0, DraftingSheetResult draftingSheetResult_0)
	{
		if (shopDomainSyncState_0 == null || draftingSheetResult_0 == null)
		{
			return;
		}
		if (shopDomainSyncState_0.RevitSheets == null)
		{
			shopDomainSyncState_0.RevitSheets = new List<ShopSheetBindingRecord>();
		}
		string ltfRhCNpkpN = (string.IsNullOrWhiteSpace(string_5) ? ("MARK:" + string_6) : string_5);
		ShopSheetBindingRecord shopSheetBindingRecord = shopDomainSyncState_0.RevitSheets.FirstOrDefault((ShopSheetBindingRecord r) =>
		{
			if (r == null || r.IsScheduleSheet || r.IsPerComponentView)
			{
				return false;
			}
			if (string.Equals(r.ScheduleComponentKey, ltfRhCNpkpN, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return r.Slots != null && r.Slots.Any((ShopSlotBindingRecord s) => s != null && string.Equals(s.ComponentKey, ltfRhCNpkpN, StringComparison.OrdinalIgnoreCase));
		}) ?? NMpi3Mq4p9o(shopDomainSyncState_0, ltfRhCNpkpN, string_6);
		if (shopSheetBindingRecord == null)
		{
			shopSheetBindingRecord = new ShopSheetBindingRecord
			{
				Domain = "MONG_DON",
				IsPerComponentView = false,
				IsScheduleSheet = false
			};
			shopDomainSyncState_0.RevitSheets.Add(shopSheetBindingRecord);
		}
		shopSheetBindingRecord.Domain = "MONG_DON";
		shopSheetBindingRecord.IsPerComponentView = false;
		shopSheetBindingRecord.IsScheduleSheet = false;
		shopSheetBindingRecord.ScheduleScope = "NONE";
		shopSheetBindingRecord.ScheduleComponentKey = ltfRhCNpkpN;
		shopSheetBindingRecord.ScheduleComponentName = string_6;
		shopSheetBindingRecord.LastAutoViewName = string_7;
		ShopSheetBindingRecord shopSheetBindingRecord2 = shopSheetBindingRecord;
		ViewDrafting view = draftingSheetResult_0.View;
		object obj;
		if (view == null)
		{
			obj = null;
		}
		else
		{
			obj = view.Name;
			if (obj != null)
			{
				goto IL_00b3;
			}
		}
		obj = string_7;
		goto IL_00b3;
		IL_00b3:
		shopSheetBindingRecord2.ViewName = (string)obj;
		shopSheetBindingRecord.ViewUniqueId = (string.IsNullOrWhiteSpace(draftingSheetResult_0.ViewUniqueId) ? shopSheetBindingRecord.ViewUniqueId : draftingSheetResult_0.ViewUniqueId);
		if (!string.IsNullOrWhiteSpace(draftingSheetResult_0.SheetUniqueId))
		{
			shopSheetBindingRecord.SheetUniqueId = draftingSheetResult_0.SheetUniqueId;
		}
		if (!string.IsNullOrWhiteSpace(draftingSheetResult_0.ViewportUniqueId))
		{
			shopSheetBindingRecord.ViewportUniqueId = draftingSheetResult_0.ViewportUniqueId;
		}
		if (draftingSheetResult_0.Sheet != null)
		{
			shopSheetBindingRecord.SheetNumber = draftingSheetResult_0.Sheet.SheetNumber;
			shopSheetBindingRecord.SheetName = draftingSheetResult_0.Sheet.Name;
		}
		shopSheetBindingRecord.FrameScale = int_0;
		if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
		{
			Element element = OqKiPfT1STM?.GetElement(elementId_0);
			if (element != null)
			{
				shopSheetBindingRecord.TitleBlockSymbolUniqueId = element.UniqueId;
			}
		}
		shopSheetBindingRecord.Slots = new List<ShopSlotBindingRecord>
		{
			new ShopSlotBindingRecord
			{
				ComponentKey = ltfRhCNpkpN,
				BaseComponentName = string_6,
				OwnerKey = "MONG_DON_DRAFT:" + string_6,
				FrameScale = int_0
			}
		};
	}

	private static T RmNi3NRR8YP<T>(Document document_1, string string_5, string string_6) where T : Autodesk.Revit.DB.View
	{
		if (document_1 != null)
		{
			if (!string.IsNullOrWhiteSpace(string_5))
			{
				try
				{
					if (document_1.GetElement(string_5) is T val && val.IsValidObject && !val.IsTemplate)
					{
						return val;
					}
				}
				catch
				{
				}
			}
			if (string.IsNullOrWhiteSpace(string_6))
			{
				return null;
			}
			return new FilteredElementCollector(document_1).OfClass(typeof(T)).Cast<T>().FirstOrDefault((T v) => !v.IsTemplate && string.Equals(v.Name, string_6, StringComparison.OrdinalIgnoreCase));
		}
		return null;
	}

	private static ViewDrafting XCYi3T7rRv7(Document document_1, string string_5)
	{
		if (document_1 != null && !string.IsNullOrWhiteSpace(string_5))
		{
			return new FilteredElementCollector(document_1).OfClass(typeof(ViewDrafting)).Cast<ViewDrafting>().FirstOrDefault((ViewDrafting v) => !v.IsTemplate && string.Equals(v.Name, string_5, StringComparison.OrdinalIgnoreCase));
		}
		return null;
	}

	private static ViewSheet xw2i33w2XGn(Document document_1, string string_5, string string_6, string string_7)
	{
		if (document_1 == null)
		{
			return null;
		}
		if (!string.IsNullOrWhiteSpace(string_5))
		{
			try
			{
				if (document_1.GetElement(string_5) is ViewSheet { IsValidObject: not false, IsTemplate: false } viewSheet)
				{
					return viewSheet;
				}
			}
			catch
			{
			}
		}
		return new FilteredElementCollector(document_1).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().FirstOrDefault((ViewSheet s) =>
		{
			if (s.IsTemplate)
			{
				return false;
			}
			if (!string.IsNullOrWhiteSpace(string_6) && string.Equals(s.SheetNumber, string_6, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return !string.IsNullOrWhiteSpace(string_7) && string.Equals(s.Name, string_7, StringComparison.OrdinalIgnoreCase);
		});
	}

	private static ViewSheet adEi3ZJG5HQ(Document document_1, Autodesk.Revit.DB.View view_0)
	{
		if (document_1 == null || view_0 == null)
		{
			return null;
		}
		try
		{
			foreach (Viewport item in (from Viewport vp in new FilteredElementCollector(document_1).OfClass(typeof(Viewport))
				where vp.ViewId == view_0.Id
				select vp).ToList())
			{
				if (document_1.GetElement(item.SheetId) is ViewSheet { IsTemplate: false } viewSheet)
				{
					return viewSheet;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static bool EYYi3Pp74bX(Element element_0)
	{
		if (element_0 == null || !element_0.IsValidObject)
		{
			return false;
		}
		if (element_0 is Dimension || element_0 is IndependentTag || element_0 is TextNote || element_0 is CurveElement || element_0 is FilledRegion || element_0 is AnnotationSymbol)
		{
			return true;
		}
		if (!(element_0 is FamilyInstance))
		{
			return false;
		}
		return element_0.ViewSpecific;
	}

	private static HashSet<long> u3vi3Ru88G2(Document document_1, Element element_0)
	{
		HashSet<long> hashSet = new HashSet<long>();
		if (document_1 == null || element_0 == null)
		{
			return hashSet;
		}
		try
		{
			foreach (Element item in new FilteredElementCollector(document_1, element_0.Id).WhereElementIsNotElementType())
			{
				if (EYYi3Pp74bX(item))
				{
					hashSet.Add(item.Id.bqynAg4Pog4());
				}
			}
		}
		catch
		{
		}
		return hashSet;
	}

	private static void gxvi3JB1qow(Document document_1, Element element_0, HashSet<long> hashSet_0, object object_3, ICollection<string> icollection_0)
	{
		if (document_1 == null || element_0 == null)
		{
			return;
		}
		try
		{
			foreach (Element item in new FilteredElementCollector(document_1, element_0.Id).WhereElementIsNotElementType())
			{
				if (EYYi3Pp74bX(item) && (hashSet_0 == null || !hashSet_0.Contains(item.Id.bqynAg4Pog4())) && !ShopDomainSyncService.BKSsN6gBfAm(item, object_3) && icollection_0 != null && !string.IsNullOrWhiteSpace(item.UniqueId))
				{
					icollection_0.Add(item.UniqueId);
				}
			}
		}
		catch
		{
		}
	}

	private static void wiJi3DoXvdx(Document document_1, Element element_0, object object_3, HashSet<string> hashSet_0)
	{
		if (document_1 == null || element_0 == null)
		{
			return;
		}
		try
		{
			List<Element> list = new FilteredElementCollector(document_1, element_0.Id).WhereElementIsNotElementType().Where(EYYi3Pp74bX).ToList();
			if (list.Count == 0)
			{
				return;
			}
			bool flag = list.Any((Element e) =>
			{
				if (ShopDomainSyncService.SeKsNrYujGC(e))
				{
					return true;
				}
				return hashSet_0 != null && !string.IsNullOrWhiteSpace(e.UniqueId) && hashSet_0.Contains(e.UniqueId);
			});
			List<ElementId> list2 = new List<ElementId>();
			foreach (Element item in list)
			{
				bool flag2 = ShopDomainSyncService.SeKsNrYujGC(item);
				bool flag3 = hashSet_0 != null && !string.IsNullOrWhiteSpace(item.UniqueId) && hashSet_0.Contains(item.UniqueId);
				Parameter parameter = item.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				object obj;
				if (parameter != null)
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						goto IL_00a3;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_00a3;
				IL_00a3:
				bool flag4 = ((string)obj).IndexOf("HT_MongDon", StringComparison.OrdinalIgnoreCase) >= 0;
				if (!flag)
				{
					if (!flag4)
					{
						if (!(item is TextNote textNote))
						{
							list2.Add(item.Id);
						}
						else if (pdmi3bey0DZ(textNote.Text))
						{
							list2.Add(item.Id);
						}
					}
					else
					{
						list2.Add(item.Id);
					}
				}
				else if (flag2 | flag3 | flag4)
				{
					list2.Add(item.Id);
				}
			}
			if (list2.Count <= 0)
			{
				return;
			}
			foreach (ElementId item2 in list2)
			{
				try
				{
					document_1.Delete(item2);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private static bool pdmi3bey0DZ(string string_5)
	{
		if (!string.IsNullOrWhiteSpace(string_5))
		{
			string text = string_5.Trim();
			if (text.IndexOf("NỀN ĐẤT", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("BÊ TÔNG LÓT", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Thép chờ", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Đai cổ", StringComparison.OrdinalIgnoreCase) >= 0 || text.StartsWith("(1)", StringComparison.OrdinalIgnoreCase) || text.StartsWith("(2)", StringComparison.OrdinalIgnoreCase) || text.StartsWith("(3)", StringComparison.OrdinalIgnoreCase) || text.StartsWith("(4)", StringComparison.OrdinalIgnoreCase) || text.StartsWith("ĐK", StringComparison.OrdinalIgnoreCase) || text.StartsWith("GM", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return text.StartsWith("D", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static Dictionary<long, XYZ> J0wi3vIVnLB(object object_3)
	{
		Dictionary<long, XYZ> dictionary = new Dictionary<long, XYZ>();
		if (object_3 != null)
		{
			try
			{
				Document document = ((Element)object_3).Document;
				foreach (ElementId allViewport in ((ViewSheet)object_3).GetAllViewports())
				{
					if (document.GetElement(allViewport) is Viewport viewport)
					{
						dictionary[viewport.ViewId.bqynAg4Pog4()] = viewport.GetBoxCenter();
					}
				}
			}
			catch
			{
			}
			return dictionary;
		}
		return dictionary;
	}

	private void FL5i3Bh1oKi(Document document_1, ViewSheet viewSheet_0, Autodesk.Revit.DB.View view_0, string string_5, XYZ xyz_0)
	{
		List<(double, double, double, double)> q7dRhvpIkU6 = null;
		double UxcRhbTLFJw = default(double);
		double LawRhDSlS4u = default(double);
		if (document_1 == null || viewSheet_0 == null || view_0 == null)
		{
			return;
		}
		try
		{
			List<Viewport> list = (from id in viewSheet_0.GetAllViewports()
				select document_1.GetElement(id) as Viewport into v
				where v != null
				select v).ToList();
			Viewport viewport = list.FirstOrDefault((Viewport v) => v.ViewId == view_0.Id);
			if (viewport == null)
			{
				if (!Viewport.CanAddViewToSheet(document_1, viewSheet_0.Id, view_0.Id))
				{
					return;
				}
				double double_ = 0.08;
				double double_2 = 0.08;
				double double_3 = 1.25;
				double double_4 = 0.92;
				if (new FilteredElementCollector(document_1, viewSheet_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().FirstOrDefault() is FamilyInstance familyInstance)
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance).get_BoundingBox((Autodesk.Revit.DB.View)viewSheet_0);
					if (boundingBoxXYZ != null && !(boundingBoxXYZ.Max.X <= boundingBoxXYZ.Min.X + 0.1) && boundingBoxXYZ.Max.Y > boundingBoxXYZ.Min.Y + 0.1)
					{
						double num = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
						double num2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
						bool flag = num >= num2;
						double num3 = ((SelectedRevitTitleBlock != null) ? SelectedRevitTitleBlock.InnerMinXRatio : 0.055);
						double num4;
						if (SelectedRevitTitleBlock != null)
						{
							num4 = SelectedRevitTitleBlock.InnerMinYRatio;
						}
						else
						{
							num4 = ((!flag) ? 0.155 : 0.065);
						}
						double num5;
						if (SelectedRevitTitleBlock != null)
						{
							num5 = SelectedRevitTitleBlock.InnerMaxXRatio;
						}
						else
						{
							num5 = (flag ? 0.825 : 0.945);
						}
						double num6;
						if (SelectedRevitTitleBlock != null)
						{
							num6 = SelectedRevitTitleBlock.InnerMaxYRatio;
						}
						else
						{
							num6 = ((!flag) ? 0.955 : 0.935);
						}
						double_ = boundingBoxXYZ.Min.X + num * num3;
						double_2 = boundingBoxXYZ.Min.Y + num2 * num4;
						double_3 = boundingBoxXYZ.Min.X + num * num5;
						double_4 = boundingBoxXYZ.Min.Y + num2 * num6;
					}
					HwEiZwMJlmA(familyInstance, viewSheet_0, ref double_, ref double_2, ref double_3, ref double_4);
				}
				XYZ point = xyz_0 ?? new XYZ((double_ + double_3) * 0.5, (double_2 + double_4) * 0.5, 0.0);
				Viewport viewport2 = Viewport.Create(document_1, viewSheet_0.Id, view_0.Id, point);
				if (viewport2 == null)
				{
					return;
				}
				syTiZmIcTF8(document_1, viewSheet_0, new List<(Viewport, string)> { (viewport2, string_5) });
				document_1.Regenerate();
				if (xyz_0 != null || list.Count == 0)
				{
					return;
				}
				Outline boxOutline = viewport2.GetBoxOutline();
				LawRhDSlS4u = Math.Max(0.05, boxOutline.MaximumPoint.X - boxOutline.MinimumPoint.X);
				UxcRhbTLFJw = Math.Max(0.05, boxOutline.MaximumPoint.Y - boxOutline.MinimumPoint.Y);
				XYZ boxCenter = viewport2.GetBoxCenter();
				double num7 = boxCenter.X - (boxOutline.MinimumPoint.X + boxOutline.MaximumPoint.X) * 0.5;
				double num8 = boxCenter.Y - (boxOutline.MinimumPoint.Y + boxOutline.MaximumPoint.Y) * 0.5;
				double num9 = 0.04;
				q7dRhvpIkU6 = new List<(double, double, double, double)>();
				foreach (Viewport item in list)
				{
					try
					{
						Outline boxOutline2 = item.GetBoxOutline();
						q7dRhvpIkU6.Add((boxOutline2.MinimumPoint.X - num9, boxOutline2.MinimumPoint.Y - num9, boxOutline2.MaximumPoint.X + num9, boxOutline2.MaximumPoint.Y + num9));

					}
					catch
					{
					}
				}
				double num10 = Math.Max(0.06, Math.Min(LawRhDSlS4u, UxcRhbTLFJw) * 0.25);
				double num11 = double_4 - UxcRhbTLFJw * 0.5;
				while (!(num11 < double_2 + UxcRhbTLFJw * 0.5 - 0.0001))
				{
					double num12 = double_3 - LawRhDSlS4u * 0.5;
					while (num12 >= double_ + LawRhDSlS4u * 0.5 - 0.0001)
					{
						if (wT7iPJsjCG3(num12, num11))
						{
							num12 -= num10;
							continue;
						}
						viewport2.SetBoxCenter(new XYZ(num12 + num7, num11 + num8, 0.0));
						return;
					}
					num11 -= num10;
				}
				double num13 = Math.Max(double_ + LawRhDSlS4u * 0.5, double_3 - LawRhDSlS4u * 0.5);
				double num14 = Math.Max(double_2 + UxcRhbTLFJw * 0.5, double_2 + UxcRhbTLFJw * 0.5);
				viewport2.SetBoxCenter(new XYZ(num13 + num7, num14 + num8, 0.0));
			}
			else if (xyz_0 != null)
			{
				try
				{
					viewport.SetBoxCenter(xyz_0);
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
	
		bool wT7iPJsjCG3(double num16, double num18)
						{
							double num15 = num16 - LawRhDSlS4u * 0.5;
							double num17 = num18 - UxcRhbTLFJw * 0.5;
							double num19 = num16 + LawRhDSlS4u * 0.5;
							double num20 = num18 + UxcRhbTLFJw * 0.5;
							foreach (var item2 in q7dRhvpIkU6)
							{
								if (num15 < item2.Item3 && num19 > item2.Item1 && num17 < item2.Item4 && !(num20 <= item2.Item2))
								{
									return true;
								}
							}
							return false;
						}
	}

	private void nZai3Gf0igs(List<MongDonFootingItem> list_3)
	{
		if (list_3 == null || list_3.Count == 0)
		{
			return;
		}
		using Transaction transaction = new Transaction(OqKiPfT1STM, "HT: Tự động tạo thép 3D Móng đơn");
		transaction.Start();
		foreach (MongDonFootingItem item in list_3)
		{
			if (item?.ElementIds == null)
			{
				continue;
			}
			string diameter = "D" + new string((item.BottomXDia ?? "12").Where(char.IsDigit).ToArray());
			string diameter2 = "D" + new string((item.BottomYDia ?? "12").Where(char.IsDigit).ToArray());
			foreach (ElementId elementId in item.ElementIds)
			{
				Element element = OqKiPfT1STM.GetElement(elementId);
				if (element == null)
				{
					continue;
				}
				HashSet<ElementId> XKkRhGvgwc6 = new HashSet<ElementId> { element.Id };
				foreach (Element item2 in VGYi3uPktFg(OqKiPfT1STM, element))
				{
					XKkRhGvgwc6.Add(item2.Id);
				}
				List<ElementId> list = (from Rebar r in new FilteredElementCollector(OqKiPfT1STM).OfClass(typeof(Rebar))
					where XKkRhGvgwc6.Contains(r.GetHostId()) && MOti3pmpC3r(r)
					select r.Id).ToList();
				if (list.Count > 0)
				{
					try
					{
						OqKiPfT1STM.Delete(list);
					}
					catch
					{
					}
				}
				MongDonModel u4dk9mCavXAy0wa0UCbX_ = new MongDonModel
				{
					Width = item.WidthB,
					Length = item.LengthL,
					Height = item.TotalFootingH,
					H1 = item.BaseRectH1,
					H2 = item.ChamferH2
				};
				MongDonFoundationItem mongDonFoundationItem2 = new MongDonFoundationItem
				{
					IdValue = element.Id.bqynAg4Pog4(),
					Name = element.Name,
					Mark = item.Mark,
					Width = item.WidthB,
					Length = item.LengthL,
					Height = item.TotalFootingH,
					H1 = item.BaseRectH1,
					H2 = item.ChamferH2,
					Cover = (int)Math.Round(item.CoverMm)
				};
				bool flag = item.IsHookFootingRebar && item.BottomXHookMm > 1.0;
				bool flag2 = item.IsHookFootingRebar && item.BottomYHookMm > 1.0;
				mongDonFoundationItem2.BottomX.Diameter = diameter;
				mongDonFoundationItem2.BottomX.Spacing = item.BottomXSpacing;
				mongDonFoundationItem2.BottomX.HasLeftHook = flag;
				mongDonFoundationItem2.BottomX.HasRightHook = flag;
				mongDonFoundationItem2.BottomX.LeftHookLength = ((!flag) ? 0.0 : item.BottomXHookMm);
				mongDonFoundationItem2.BottomX.RightHookLength = ((!flag) ? 0.0 : item.BottomXHookMm);
				mongDonFoundationItem2.BottomY.Diameter = diameter2;
				mongDonFoundationItem2.BottomY.Spacing = item.BottomYSpacing;
				mongDonFoundationItem2.BottomY.HasLeftHook = flag2;
				mongDonFoundationItem2.BottomY.HasRightHook = flag2;
				mongDonFoundationItem2.BottomY.LeftHookLength = ((!flag2) ? 0.0 : item.BottomYHookMm);
				mongDonFoundationItem2.BottomY.RightHookLength = ((!flag2) ? 0.0 : item.BottomYHookMm);
				try
				{
					new MongDonRebarGenerator(OqKiPfT1STM, element, u4dk9mCavXAy0wa0UCbX_, mongDonFoundationItem2).MJnCEndrcG5();
				}
				catch (Exception ex)
				{
					aq6i3Y8JPPO($"Thep day mong {element.Id} loi: {ex.Message}");
				}
				try
				{
					OqKiPfT1STM.Regenerate();
					bVUiZscecux(OqKiPfT1STM, element, item);
				}
				catch (Exception ex2)
				{
					aq6i3Y8JPPO($"Thep cho/dai co {element.Id} loi: {ex2.Message}");
				}
			}
		}
		transaction.Commit();
	}

	private ViewPlan Hs2i3h9FcDY(Document document_1, Element element_0, MongDonFootingItem mongDonFootingItem_0, int int_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ == null)
		{
			return null;
		}
		ElementId elementId = element_0.LevelId;
		if (elementId == null || elementId == ElementId.InvalidElementId)
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.FAMILY_LEVEL_PARAM) ?? element_0.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);
			if (parameter != null)
			{
				elementId = parameter.AsElementId();
			}
		}
		if (elementId == null || elementId == ElementId.InvalidElementId)
		{
			double IxmRh6Tl7U6 = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) * 0.5;
			Level level = (from Level l in new FilteredElementCollector(document_1).OfClass(typeof(Level))
				orderby Math.Abs(l.Elevation - IxmRh6Tl7U6)
				select l).FirstOrDefault();
			if (level != null)
			{
				elementId = level.Id;
			}
		}
		if (elementId == null || elementId == ElementId.InvalidElementId)
		{
			return null;
		}
		ViewFamilyType viewFamilyType = null;
		if (SelectedRevitPlanFamilyType != null && SelectedRevitPlanFamilyType.TypeId != null && SelectedRevitPlanFamilyType.TypeId != ElementId.InvalidElementId)
		{
			viewFamilyType = document_1.GetElement(SelectedRevitPlanFamilyType.TypeId) as ViewFamilyType;
		}
		if (viewFamilyType == null)
		{
			viewFamilyType = new FilteredElementCollector(document_1).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.StructuralPlan) ?? new FilteredElementCollector(document_1).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.FloorPlan);
		}
		string TW1RhwVcQAk;
		ViewPlan viewPlan;
		ViewPlan viewPlan2;
		ViewFamilyType viewFamilyType_;
		object obj2;
		if (viewFamilyType != null)
		{
			string text = tvvi3FQtekd(mongDonFootingItem_0.Mark ?? "MD-1");
			TW1RhwVcQAk = "MB - " + text;
			viewPlan = new FilteredElementCollector(document_1).OfClass(typeof(ViewPlan)).Cast<ViewPlan>().FirstOrDefault((ViewPlan v) => !v.IsTemplate && string.Equals(v.Name, TW1RhwVcQAk, StringComparison.OrdinalIgnoreCase));
			if (viewPlan != null && viewPlan.GetTypeId() != viewFamilyType.Id)
			{
				try
				{
					document_1.Delete(viewPlan.Id);
					document_1.Regenerate();
					viewPlan = null;
				}
				catch
				{
				}
			}
			viewPlan2 = viewPlan ?? ViewPlan.Create(document_1, viewFamilyType.Id, elementId);
			viewFamilyType_ = viewFamilyType;
			MongDonViewTemplateOption selectedRevitPlanViewTemplate = SelectedRevitPlanViewTemplate;
			if (selectedRevitPlanViewTemplate == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedRevitPlanViewTemplate.ViewId;
				if (obj2 != null)
				{
					goto IL_00e3;
				}
			}
			obj2 = ElementId.InvalidElementId;
			goto IL_00e3;
		}
		return null;
		IL_00e3:
		C9xiTAXIvRv(viewPlan2, viewFamilyType_, int_0, (ElementId)obj2);
		D9Hi3wWgsfm(document_1, viewPlan2, element_0, mongDonFootingItem_0, elementId);
		if (viewPlan == null)
		{
			SetUniqueViewName(viewPlan2, TW1RhwVcQAk);
		}
		AYxi32Ytija(document_1, viewPlan2, element_0);
		return viewPlan2;
	}

	private void D9Hi3wWgsfm(Document document_1, ViewPlan viewPlan_0, Element element_0, MongDonFootingItem mongDonFootingItem_0, ElementId elementId_0 = null)
	{
		if (document_1 == null || viewPlan_0 == null || element_0 == null || mongDonFootingItem_0 == null)
		{
			return;
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		object obj;
		if (elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			Level genLevel = viewPlan_0.GenLevel;
			if (genLevel != null)
			{
				obj = genLevel.Id;
				if (obj != null)
				{
					goto IL_00a6;
				}
			}
			else
			{
				obj = null;
			}
			obj = element_0.LevelId;
			goto IL_00a6;
		}
		goto IL_00a8;
		IL_00a8:
		if (elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			double mCHRhXHh4JI = (boundingBoxXYZ.Min.Z + boundingBoxXYZ.Max.Z) * 0.5;
			Level level = (from Level l in new FilteredElementCollector(document_1).OfClass(typeof(Level))
				orderby Math.Abs(l.Elevation - mCHRhXHh4JI)
				select l).FirstOrDefault();
			if (level != null)
			{
				elementId_0 = level.Id;
			}
		}
		try
		{
			if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
			{
				double num = ((!(document_1.GetElement(elementId_0) is Level level2)) ? boundingBoxXYZ.Max.Z : level2.Elevation);
				double num2 = boundingBoxXYZ.Max.Z - num + 0.6;
				double offset = num2;
				double num3 = boundingBoxXYZ.Min.Z - num - 1.5;
				PlanViewRange viewRange = viewPlan_0.GetViewRange();
				viewRange.SetLevelId(PlanViewPlane.TopClipPlane, elementId_0);
				viewRange.SetOffset(PlanViewPlane.TopClipPlane, offset);
				viewRange.SetLevelId(PlanViewPlane.CutPlane, elementId_0);
				viewRange.SetOffset(PlanViewPlane.CutPlane, num2);
				viewRange.SetLevelId(PlanViewPlane.BottomClipPlane, elementId_0);
				viewRange.SetOffset(PlanViewPlane.BottomClipPlane, num3);
				viewRange.SetLevelId(PlanViewPlane.ViewDepthPlane, elementId_0);
				viewRange.SetOffset(PlanViewPlane.ViewDepthPlane, num3 - 0.5);
				viewPlan_0.SetViewRange(viewRange);
			}
		}
		catch
		{
		}
		double num4 = Math.Max(0.0, 0.0 - lsSiPIZD4js.PlanBdOffsetFromEdgeMm) + 250.0;
		double val = Math.Max(lsSiPIZD4js.PlanDimOffsetMm + lsSiPIZD4js.PlanDimRowStepMm * 3.0 + 350.0, num4 + 450.0);
		double num5 = (Math.Max(750.0, val) + Math.Max(0.0, mongDonFootingItem_0.LeanConcreteOffsetMm)) / 304.8;
		try
		{
			viewPlan_0.CropBoxActive = true;
		}
		catch
		{
		}
		try
		{
			viewPlan_0.CropBoxVisible = false;
		}
		catch
		{
		}
		try
		{
			Parameter parameter = ((Element)viewPlan_0).get_Parameter(BuiltInParameter.VIEWER_ANNOTATION_CROP_ACTIVE);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(0);
			}
		}
		catch
		{
		}
		try
		{
			viewPlan_0.CropBox = new BoundingBoxXYZ
			{
				Min = new XYZ(boundingBoxXYZ.Min.X - num5, boundingBoxXYZ.Min.Y - num5, boundingBoxXYZ.Min.Z - 4.0),
				Max = new XYZ(boundingBoxXYZ.Max.X + num5, boundingBoxXYZ.Max.Y + num5, boundingBoxXYZ.Max.Z + 6.0)
			};
			return;
		}
		catch
		{
			return;
		}
		IL_00a6:
		elementId_0 = (ElementId)obj;
		goto IL_00a8;
	}

	private ViewSection Tu3i3QoIvtG(Document document_1, Element element_0, MongDonFootingItem mongDonFootingItem_0, bool bool_5, int int_0)
	{
		if (element_0.get_BoundingBox((Autodesk.Revit.DB.View)null) == null)
		{
			return null;
		}
		ViewFamilyType viewFamilyType = null;
		if (SelectedRevitSectionFamilyType != null && SelectedRevitSectionFamilyType.TypeId != null && SelectedRevitSectionFamilyType.TypeId != ElementId.InvalidElementId)
		{
			viewFamilyType = document_1.GetElement(SelectedRevitSectionFamilyType.TypeId) as ViewFamilyType;
		}
		if (SelectedRevitSectionViewTemplate != null && SelectedRevitSectionViewTemplate.ViewId != null && SelectedRevitSectionViewTemplate.ViewId != ElementId.InvalidElementId && document_1.GetElement(SelectedRevitSectionViewTemplate.ViewId) is Autodesk.Revit.DB.View view)
		{
			if (view.ViewType != ViewType.Detail || (viewFamilyType != null && viewFamilyType.ViewFamily == ViewFamily.Detail))
			{
				if (view.ViewType == ViewType.Section && (viewFamilyType == null || viewFamilyType.ViewFamily != ViewFamily.Section))
				{
					viewFamilyType = new FilteredElementCollector(document_1).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Section) ?? viewFamilyType;
				}
			}
			else
			{
				viewFamilyType = new FilteredElementCollector(document_1).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Detail) ?? viewFamilyType;
			}
		}
		if (viewFamilyType == null)
		{
			viewFamilyType = new FilteredElementCollector(document_1).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Detail) ?? new FilteredElementCollector(document_1).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Section);
		}
		if (viewFamilyType == null)
		{
			return null;
		}
		string text = tvvi3FQtekd(mongDonFootingItem_0.Mark ?? "MD-1");
		string text2 = (bool_5 ? "MC 2-2" : "MC 1-1");
		string pc9Rh2dEqRI = text2 + " - " + text;
		ViewSection viewSection = new FilteredElementCollector(document_1).OfClass(typeof(ViewSection)).Cast<ViewSection>().FirstOrDefault((ViewSection v) => !v.IsTemplate && string.Equals(v.Name, pc9Rh2dEqRI, StringComparison.OrdinalIgnoreCase));
		if (viewSection != null)
		{
			try
			{
				document_1.Delete(viewSection.Id);
				document_1.Regenerate();
			}
			catch
			{
			}
		}
		if (!s2Ai362Dp8B(document_1, element_0, mongDonFootingItem_0, bool_5, out var boundingBoxXYZ_, out var double_))
		{
			return null;
		}
		ViewSection viewSection2 = ((viewFamilyType.ViewFamily == ViewFamily.Detail) ? ViewSection.CreateDetail(document_1, viewFamilyType.Id, boundingBoxXYZ_) : ViewSection.CreateSection(document_1, viewFamilyType.Id, boundingBoxXYZ_));
		ViewFamilyType viewFamilyType_ = viewFamilyType;
		MongDonViewTemplateOption selectedRevitSectionViewTemplate = SelectedRevitSectionViewTemplate;
		object obj2;
		if (selectedRevitSectionViewTemplate != null)
		{
			obj2 = selectedRevitSectionViewTemplate.ViewId;
			if (obj2 != null)
			{
				goto IL_00fa;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = ElementId.InvalidElementId;
		goto IL_00fa;
		IL_00fa:
		C9xiTAXIvRv(viewSection2, viewFamilyType_, int_0, (ElementId)obj2);
		try
		{
			viewSection2.CropBoxActive = true;
		}
		catch
		{
		}
		try
		{
			viewSection2.CropBoxVisible = false;
		}
		catch
		{
		}
		Pdbi3rIFf1g(viewSection2, double_);
		SetUniqueViewName(viewSection2, pc9Rh2dEqRI);
		return viewSection2;
	}

	private bool s2Ai362Dp8B(Document document_1, Element element_0, MongDonFootingItem mongDonFootingItem_0, bool bool_5, out BoundingBoxXYZ boundingBoxXYZ_0, out double double_0)
	{
		boundingBoxXYZ_0 = null;
		double_0 = 900.0;
		BoundingBoxXYZ AuvRhIknWbT = element_0?.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (document_1 == null || AuvRhIknWbT == null || mongDonFootingItem_0 == null)
		{
			return false;
		}
		XYZ xYZ = (AuvRhIknWbT.Min + AuvRhIknWbT.Max) * 0.5;
		double num = mongDonFootingItem_0.ColOffsetXMm.UkxndTOb2wG();
		double num2 = mongDonFootingItem_0.ColOffsetYMm.UkxndTOb2wG();
		XYZ origin;
		XYZ xYZ2;
		if (!bool_5)
		{
			double y = Math.Max(AuvRhIknWbT.Min.Y + 0.15, Math.Min(AuvRhIknWbT.Max.Y - 0.15, xYZ.Y + num2 + lsSiPIZD4js.SectionCutOffsetMm.UkxndTOb2wG()));
			origin = new XYZ(xYZ.X, y, xYZ.Z);
			xYZ2 = ((!lsSiPIZD4js.FlipSectionDirection) ? XYZ.BasisX : (-XYZ.BasisX));
		}
		else
		{
			origin = new XYZ(Math.Max(AuvRhIknWbT.Min.X + 0.15, Math.Min(AuvRhIknWbT.Max.X - 0.15, xYZ.X + num + lsSiPIZD4js.Section22CutOffsetMm.UkxndTOb2wG())), xYZ.Y, xYZ.Z);
			xYZ2 = (lsSiPIZD4js.FlipSection22Direction ? (-XYZ.BasisY) : XYZ.BasisY);
		}
		XYZ basisZ = XYZ.BasisZ;
		XYZ basisZ2 = xYZ2.CrossProduct(basisZ).Normalize();
		double num3 = ((!bool_5) ? mongDonFootingItem_0.WidthB : mongDonFootingItem_0.LengthL).UkxndTOb2wG() * 0.5;
		double num4 = Math.Max(100.0, mongDonFootingItem_0.LeanConcreteOffsetMm).UkxndTOb2wG();
		double num5 = num3 + Math.Max(val2: Math.Max(num4 + 260.0.UkxndTOb2wG(), (lsSiPIZD4js.BreakLineBeamOffset + 220.0).UkxndTOb2wG() + num4) + 220.0.UkxndTOb2wG(), val1: num4 + 320.0.UkxndTOb2wG());
		double num6 = AuvRhIknWbT.Max.Z - AuvRhIknWbT.Min.Z;
		double num7 = 650.0.UkxndTOb2wG();
		try
		{
			List<Element> list = new FilteredElementCollector(document_1).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements()
				.Where((Element b) =>
				{
					BoundingBoxXYZ boundingBoxXYZ = b.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ == null)
					{
						return false;
					}
					return !(boundingBoxXYZ.Max.X <= AuvRhIknWbT.Min.X - 0.5) && boundingBoxXYZ.Min.X < AuvRhIknWbT.Max.X + 0.5 && boundingBoxXYZ.Max.Y > AuvRhIknWbT.Min.Y - 0.5 && boundingBoxXYZ.Min.Y < AuvRhIknWbT.Max.Y + 0.5 && boundingBoxXYZ.Min.Z <= AuvRhIknWbT.Max.Z + 7.2 && boundingBoxXYZ.Max.Z >= AuvRhIknWbT.Min.Z - 0.5;
				})
				.ToList();
			if (list.Count > 0)
			{
				double num8 = list.Max((Element b) => b.get_BoundingBox((Autodesk.Revit.DB.View)null).Max.Z);
				num7 = Math.Max(0.0, num8 - AuvRhIknWbT.Max.Z);
			}
		}
		catch
		{
		}
		double num9 = Math.Max(200.0, Math.Round(Math.Max(15.0, mongDonFootingItem_0.ColLapFactorD) * mongDonFootingItem_0.ColBarDiameterMm)).UkxndTOb2wG() * ((!mongDonFootingItem_0.IsStaggeredColStarter) ? 1.0 : 2.0);
		double num10 = (mongDonFootingItem_0.LeanConcreteThickMm + Math.Max(480.0, lsSiPIZD4js.SectionDimOffsetMm + lsSiPIZD4js.SectionDimRowStepMm * 2.0)).UkxndTOb2wG();
		double num11 = Math.Max(380.0, lsSiPIZD4js.BreakLineColumnOffset + 180.0).UkxndTOb2wG();
		double num12 = num7 + Math.Max(num11 + 180.0.UkxndTOb2wG(), num9 + 220.0.UkxndTOb2wG());
		double val;
		if (bool_5)
		{
			val = ((mongDonFootingItem_0.Section22FarClipMm <= 0.0) ? lsSiPIZD4js.Section22FarClipMm : mongDonFootingItem_0.Section22FarClipMm);
		}
		else
		{
			val = ((mongDonFootingItem_0.Section11FarClipMm <= 0.0) ? lsSiPIZD4js.Section11FarClipMm : mongDonFootingItem_0.Section11FarClipMm);
		}
		double_0 = Math.Max(150.0, Math.Min(5000.0, val));
		double num13 = double_0 / 304.8;
		Transform identity = Transform.Identity;
		identity.Origin = origin;
		identity.BasisX = xYZ2;
		identity.BasisY = basisZ;
		identity.BasisZ = basisZ2;
		boundingBoxXYZ_0 = new BoundingBoxXYZ
		{
			Transform = identity,
			Min = new XYZ(0.0 - num5, 0.0 - (num6 * 0.5 + num10), 0.0 - num13),
			Max = new XYZ(num5, num6 * 0.5 + num12, 0.02)
		};
		return true;
	}

	private static void Pdbi3rIFf1g(Element element_0, double double_0)
	{
		if (element_0 == null)
		{
			return;
		}
		double value = Math.Max(0.1, double_0 / 304.8);
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.VIEWER_BOUND_FAR_CLIPPING);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(1);
			}
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.VIEWER_BOUND_OFFSET_FAR);
			if (parameter2 != null && !parameter2.IsReadOnly)
			{
				parameter2.Set(value);
			}
		}
		catch
		{
		}
	}

	private bool h3bi3X3kXnv(Document document_1, ViewSection viewSection_0, BoundingBoxXYZ boundingBoxXYZ_0, double double_0, ViewFamilyType viewFamilyType_0, ElementId elementId_0, int int_0)
	{
		if (document_1 == null || viewSection_0 == null || boundingBoxXYZ_0 == null)
		{
			return false;
		}
		if (!(viewSection_0.ViewDirection.DotProduct(boundingBoxXYZ_0.Transform.BasisZ) < 0.95) && viewSection_0.RightDirection.DotProduct(boundingBoxXYZ_0.Transform.BasisX) >= 0.95)
		{
			if (viewFamilyType_0 != null && viewSection_0.GetTypeId() != viewFamilyType_0.Id)
			{
				try
				{
					viewSection_0.ChangeTypeId(viewFamilyType_0.Id);
				}
				catch
				{
				}
			}
			C9xiTAXIvRv(viewSection_0, viewFamilyType_0, int_0, elementId_0);
			XYZ xYZ = boundingBoxXYZ_0.Transform.Origin + boundingBoxXYZ_0.Transform.BasisZ * boundingBoxXYZ_0.Max.Z;
			double num = (xYZ - viewSection_0.Origin).DotProduct(viewSection_0.ViewDirection);
			if (!(Math.Abs(num) <= 0.02))
			{
				List<Element> list = (from v in new FilteredElementCollector(document_1).OfCategory(BuiltInCategory.OST_Viewers).WhereElementIsNotElementType()
					where string.Equals(v.Name, viewSection_0.Name, StringComparison.OrdinalIgnoreCase)
					select v).ToList();
				if (list.Count == 1 && !list[0].Pinned)
				{
					try
					{
						ElementTransformUtils.MoveElement(document_1, list[0].Id, viewSection_0.ViewDirection * num);
						document_1.Regenerate();
					}
					catch
					{
					}
				}
				if (Math.Abs((xYZ - viewSection_0.Origin).DotProduct(viewSection_0.ViewDirection)) > 0.08)
				{
					return false;
				}
			}
			try
			{
				Transform transform = viewSection_0.CropBox.Transform;
				Transform inverse = transform.Inverse;
				XYZ point = boundingBoxXYZ_0.Transform.OfPoint(boundingBoxXYZ_0.Min);
				XYZ point2 = boundingBoxXYZ_0.Transform.OfPoint(boundingBoxXYZ_0.Max);
				XYZ xYZ2 = inverse.OfPoint(point);
				XYZ xYZ3 = inverse.OfPoint(point2);
				viewSection_0.CropBoxActive = true;
				viewSection_0.CropBoxVisible = false;
				viewSection_0.CropBox = new BoundingBoxXYZ
				{
					Transform = transform,
					Min = new XYZ(Math.Min(xYZ2.X, xYZ3.X), Math.Min(xYZ2.Y, xYZ3.Y), Math.Min(xYZ2.Z, xYZ3.Z)),
					Max = new XYZ(Math.Max(xYZ2.X, xYZ3.X), Math.Max(xYZ2.Y, xYZ3.Y), Math.Max(xYZ2.Z, xYZ3.Z))
				};
			}
			catch
			{
			}
			Pdbi3rIFf1g(viewSection_0, double_0);
			return true;
		}
		return false;
	}

	private void S8Vi30XgMWd(Document document_1, ViewSection viewSection_0, Element element_0)
	{
		if (viewSection_0 == null || element_0 == null)
		{
			return;
		}
		AYxi32Ytija(document_1, viewSection_0, element_0);
		foreach (Element item3 in VGYi3uPktFg(document_1, element_0))
		{
			AYxi32Ytija(document_1, viewSection_0, item3);
		}
		try
		{
			XYZ origin = viewSection_0.Origin;
			XYZ rightDirection = viewSection_0.RightDirection;
			XYZ viewDirection = viewSection_0.ViewDirection;
			List<Rebar> list = (from Rebar r in new FilteredElementCollector(document_1, viewSection_0.Id).OfClass(typeof(Rebar))
				where r.GetHostId() == element_0.Id && !xr5i3to9tZ9(r)
				select r).ToList();
			List<(Rebar, double, double)> list2 = new List<(Rebar, double, double)>();
			foreach (Rebar item4 in list)
			{
				IList<Curve> centerlineCurves = item4.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				if (centerlineCurves == null || centerlineCurves.Count == 0)
				{
					continue;
				}
				double num = 0.0;
				XYZ xYZ = null;
				foreach (Curve item5 in centerlineCurves)
				{
					XYZ xYZ2 = item5.GetEndPoint(1) - item5.GetEndPoint(0);
					if (Math.Abs(xYZ2.Z) < xYZ2.GetLength() * 0.4 && xYZ2.GetLength() > num)
					{
						num = xYZ2.GetLength();
						xYZ = xYZ2.Normalize();
					}
				}
				if (xYZ != null && Math.Abs(xYZ.DotProduct(rightDirection)) > 0.75)
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item4).get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ != null)
					{
						XYZ xYZ3 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
						double item = Math.Round(xYZ3.Z * 10.0) / 10.0;
						double item2 = (xYZ3 - origin).DotProduct(viewDirection);
						list2.Add((item4, item, item2));
					}
				}
			}
			List<ElementId> list3 = new List<ElementId>();
			foreach (IGrouping<double, (Rebar, double, double)> item6 in list2.GroupBy(((Rebar Bar, double HeightZ, double DepthW) x) => x.HeightZ))
			{
				(Rebar, double, double) tuple = item6.OrderBy(((Rebar Bar, double HeightZ, double DepthW) x) => Math.Abs(x.DepthW)).First();
				foreach (var item7 in item6)
				{
					if (item7.Item1.Id != tuple.Item1.Id)
					{
						list3.Add(item7.Item1.Id);
					}
				}
			}
			if (list3.Count > 0)
			{
				viewSection_0.HideElements(list3);
			}
		}
		catch
		{
		}
	}

	private static void AYxi32Ytija(Document document_1, Autodesk.Revit.DB.View view_0, Element element_0)
	{
		if (document_1 == null || view_0 == null || element_0 == null)
		{
			return;
		}
		try
		{
			dIhiTYRnSJL(view_0);
			List<Rebar> list = (from Rebar r in new FilteredElementCollector(document_1).OfClass(typeof(Rebar))
				where r.GetHostId() == element_0.Id
				select r).ToList();
			if (list.Count > 0)
			{
				try
				{
					view_0.UnhideElements(list.Select((Rebar r) => r.Id).ToList());
				}
				catch
				{
				}
			}
			foreach (Rebar item in list)
			{
				try
				{
					item.SetUnobscuredInView(view_0, unobscured: true);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private void juZi3feh9tC(Document document_1, ViewPlan viewPlan_0, Element element_0, MongDonFootingItem mongDonFootingItem_0, int int_0, bool bool_5 = false)
	{
		if (document_1 == null || viewPlan_0 == null || element_0 == null || mongDonFootingItem_0 == null)
		{
			return;
		}
		try
		{
			using (Transaction transaction = new Transaction(document_1, "HT: Chuẩn bị Mặt bằng Móng đơn Revit"))
			{
				transaction.Start();
				FM6i38H97a2(document_1, viewPlan_0, bool_5);
				AYxi32Ytija(document_1, viewPlan_0, element_0);
				foreach (Element item in VGYi3uPktFg(document_1, element_0))
				{
					AYxi32Ytija(document_1, viewPlan_0, item);
				}
				transaction.Commit();
			}
			MbCtMongCocSettings mbCtMongCocSettings = new MbCtMongCocSettings
			{
				SelectedFoundationTypeName = mongDonFootingItem_0.TypeName
			};
			ElementDisplayItem<DimensionType> selectedDimensionType = SelectedDimensionType;
			object obj;
			if (selectedDimensionType != null)
			{
				obj = selectedDimensionType.DisplayName;
				if (obj != null)
				{
					goto IL_00a3;
				}
			}
			else
			{
				obj = null;
			}
			obj = lsSiPIZD4js.SelectedDimTypeName;
			goto IL_00a3;
			IL_00a3:
			mbCtMongCocSettings.SelectedDimTypeName = (string)obj;
			mbCtMongCocSettings.IsCreateGridDim = false;
			mbCtMongCocSettings.IsCreatePileDim = false;
			mbCtMongCocSettings.IsCreateOuterDim = false;
			mbCtMongCocSettings.GridDimOffsetBottom = Math.Max(140.0, lsSiPIZD4js.PlanDimOffsetMm);
			mbCtMongCocSettings.GridDimOffsetLeft = Math.Max(140.0, lsSiPIZD4js.PlanDimOffsetMm);
			mbCtMongCocSettings.OuterDimOffset = Math.Max(260.0, lsSiPIZD4js.PlanDimOffsetMm + ((!ShowPlanDimLayer2) ? 0.0 : lsSiPIZD4js.PlanDimRowStepMm));
			mbCtMongCocSettings.IsTagBottomXRebar = ShowPlanRebarCallouts;
			mbCtMongCocSettings.IsTagBottomYRebar = ShowPlanRebarCallouts;
			mbCtMongCocSettings.IsTagTopXRebar = false;
			mbCtMongCocSettings.IsTagTopYRebar = false;
			ElementDisplayItem<FamilySymbol> selectedMainTagType = SelectedMainTagType;
			object obj2;
			if (selectedMainTagType == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedMainTagType.DisplayName;
				if (obj2 != null)
				{
					goto IL_0172;
				}
			}
			obj2 = lsSiPIZD4js.SelectedMainTagTypeName;
			goto IL_0172;
			IL_01c5:
			object obj3;
			mbCtMongCocSettings.SelectedBdTypeName = (string)obj3;
			mbCtMongCocSettings.BdOffsetFromEdge = lsSiPIZD4js.PlanBdOffsetFromEdgeMm;
			mbCtMongCocSettings.IsCreateBreakLine = true;
			mbCtMongCocSettings.BreakLineFamilyName = lsSiPIZD4js.BreakLineFamilyName;
			mbCtMongCocSettings.BreakLineFamilyTypeName = lsSiPIZD4js.BreakLineFamilyTypeName;
			mbCtMongCocSettings.BreakLineOffset = Math.Max(240.0, Math.Max(mongDonFootingItem_0.LeanConcreteOffsetMm + 140.0, lsSiPIZD4js.BreakLineBeamOffset + mongDonFootingItem_0.LeanConcreteOffsetMm + 120.0));
			mbCtMongCocSettings.SelectedBottomViewTemplateName = "";
			mbCtMongCocSettings.CleanupTags = !bool_5;
			mbCtMongCocSettings.CleanupDimensions = !bool_5;
			mbCtMongCocSettings.CleanupDetailLines = false;
			mbCtMongCocSettings.CleanupDetailComponents = !bool_5;
			MbCtMongCocSettings mbCtMongCocSettings_ = mbCtMongCocSettings;
			MbCtMongCocAnnotator mbCtMongCocAnnotator2 = new MbCtMongCocAnnotator(fkQiP2ifK3B, mbCtMongCocSettings_);
			mbCtMongCocAnnotator2.TargetFoundationElementId = element_0.Id;
			mbCtMongCocAnnotator2.XOxiu239SWK(viewPlan_0);
			using (Transaction transaction2 = new Transaction(document_1, "HT: Tinh chỉnh Mặt bằng Móng đơn Revit"))
			{
				transaction2.Start();
				sU3i3yxH7Dd(document_1, viewPlan_0, element_0);
				iIti3WofDD8(document_1, viewPlan_0, element_0);
				gj3iZMIf66q(document_1, viewPlan_0);
				pOli3IprKeT(document_1, viewPlan_0, element_0, mongDonFootingItem_0);
				MongDonViewTemplateOption selectedRevitPlanViewTemplate = SelectedRevitPlanViewTemplate;
				object obj4;
				if (selectedRevitPlanViewTemplate == null)
				{
					obj4 = null;
				}
				else
				{
					obj4 = selectedRevitPlanViewTemplate.ViewId;
					if (obj4 != null)
					{
						goto IL_02f3;
					}
				}
				obj4 = ElementId.InvalidElementId;
				goto IL_02f3;
				IL_02f3:
				F6GiTFa65m6(viewPlan_0, (ElementId)obj4);
				transaction2.Commit();
				return;
			}
			IL_0172:
			mbCtMongCocSettings.SelectedMainTagTypeName = (string)obj2;
			mbCtMongCocSettings.TagOffsetFromEdge = 250.0;
			mbCtMongCocSettings.BottomXComment = "Thép lớp dưới PX";
			mbCtMongCocSettings.BottomYComment = "Thép lớp dưới PY";
			mbCtMongCocSettings.IsCreateBendingDetail = ShowPlanRebarCallouts;
			ElementDisplayItem<Element> selectedBdType = SelectedBdType;
			if (selectedBdType == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = selectedBdType.DisplayName;
				if (obj3 != null)
				{
					goto IL_01c5;
				}
			}
			obj3 = lsSiPIZD4js.SelectedBdTypeName;
			goto IL_01c5;
		}
		catch
		{
		}
	}

	private void pOli3IprKeT(Document document_1, ViewPlan viewPlan_0, Element element_0, MongDonFootingItem mongDonFootingItem_0)
	{
		if (document_1 == null || viewPlan_0 == null || element_0 == null || mongDonFootingItem_0 == null)
		{
			return;
		}
		try
		{
			_003C_003Ec__DisplayClass623_0 CS_0024_003C_003E8__locals21 = new _003C_003Ec__DisplayClass623_0();
			CS_0024_003C_003E8__locals21.I4mRhOONDEY = MongDonCadExporter.Vl5iBGDxwXL(document_1);
			CS_0024_003C_003E8__locals21.xKsRhqYsMjQ = null;
			ElementId elementId = MongDonCadExporter.Pf3iBBfbW3p(document_1);
			try
			{
				CS_0024_003C_003E8__locals21.xKsRhqYsMjQ = new FilteredElementCollector(document_1).OfClass(typeof(FilledRegionType)).Cast<FilledRegionType>().FirstOrDefault((FilledRegionType filledRegionType2) => string.Equals(filledRegionType2.Name, "HT_Hatch_Gach_45", StringComparison.OrdinalIgnoreCase));
				if (CS_0024_003C_003E8__locals21.xKsRhqYsMjQ == null)
				{
					FilledRegionType filledRegionType = new FilteredElementCollector(document_1).OfClass(typeof(FilledRegionType)).Cast<FilledRegionType>().FirstOrDefault();
					if (filledRegionType != null)
					{
						CS_0024_003C_003E8__locals21.xKsRhqYsMjQ = filledRegionType.Duplicate("HT_Hatch_Gach_45") as FilledRegionType;
						if (CS_0024_003C_003E8__locals21.xKsRhqYsMjQ != null)
						{
							if (elementId != ElementId.InvalidElementId)
							{
								CS_0024_003C_003E8__locals21.xKsRhqYsMjQ.ForegroundPatternId = elementId;
							}
							CS_0024_003C_003E8__locals21.xKsRhqYsMjQ.ForegroundPatternColor = new Color(135, 135, 135);
							CS_0024_003C_003E8__locals21.xKsRhqYsMjQ.IsMasking = false;
						}
					}
				}
			}
			catch
			{
			}
			List<ElementId> list = (from r in new FilteredElementCollector(document_1, viewPlan_0.Id).OfClass(typeof(FilledRegion)).Cast<FilledRegion>().Where((FilledRegion r) =>
				{
					if (CS_0024_003C_003E8__locals21.I4mRhOONDEY != null && r.GetTypeId() == CS_0024_003C_003E8__locals21.I4mRhOONDEY.Id)
					{
						return true;
					}
					return CS_0024_003C_003E8__locals21.xKsRhqYsMjQ != null && r.GetTypeId() == CS_0024_003C_003E8__locals21.xKsRhqYsMjQ.Id;
				})
				select r.Id).ToList();
			if (list.Count > 0)
			{
				try
				{
					document_1.Delete(list);
				}
				catch
				{
				}
			}
			w9liZcty2Kt(document_1, viewPlan_0, bool_5: true);
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ == null)
			{
				return;
			}
			ref double reference = ref CS_0024_003C_003E8__locals21.NUNRhgZGqUN;
			double num;
			if (viewPlan_0.SketchPlane != null)
			{
				num = viewPlan_0.SketchPlane.GetPlane().Origin.Z;
			}
			else
			{
				num = ((viewPlan_0.GenLevel != null) ? viewPlan_0.GenLevel.Elevation : boundingBoxXYZ.Max.Z);
			}
			reference = num;
			ElementId elementId2 = ElementId.InvalidElementId;
			try
			{
				GraphicsStyle graphicsStyle = Category.GetCategory(document_1, BuiltInCategory.OST_InvisibleLines)?.GetGraphicsStyle(GraphicsStyleType.Projection);
				if (graphicsStyle != null)
				{
					elementId2 = graphicsStyle.Id;
				}
			}
			catch
			{
			}
			double num2 = Math.Max(0.0, mongDonFootingItem_0.LeanConcreteOffsetMm).UkxndTOb2wG();
			if (lsSiPIZD4js.ShowPlanLeanConcreteHatch && CS_0024_003C_003E8__locals21.I4mRhOONDEY != null && !(num2 <= 0.02))
			{
				double num3 = mongDonFootingItem_0.WidthB.UkxndTOb2wG();
				double num4 = mongDonFootingItem_0.LengthL.UkxndTOb2wG();
				bool flag;
				double x = ((!(flag = !(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X <= num3 + num2 * 0.8) || boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y > num4 + num2 * 0.8)) ? (boundingBoxXYZ.Min.X - num2) : boundingBoxXYZ.Min.X);
				double x2 = (flag ? boundingBoxXYZ.Max.X : (boundingBoxXYZ.Max.X + num2));
				double y = (flag ? boundingBoxXYZ.Min.Y : (boundingBoxXYZ.Min.Y - num2));
				double y2 = ((!flag) ? (boundingBoxXYZ.Max.Y + num2) : boundingBoxXYZ.Max.Y);
				double num5 = ((!flag) ? boundingBoxXYZ.Min.X : (boundingBoxXYZ.Min.X + num2));
				double num6 = (flag ? (boundingBoxXYZ.Max.X - num2) : boundingBoxXYZ.Max.X);
				double num7 = ((!flag) ? boundingBoxXYZ.Min.Y : (boundingBoxXYZ.Min.Y + num2));
				double num8 = ((!flag) ? boundingBoxXYZ.Max.Y : (boundingBoxXYZ.Max.Y - num2));
				if (num6 - num5 > 0.05 && num8 - num7 > 0.05)
				{
					List<CurveLoop> boundaries = new List<CurveLoop>
					{
						CS_0024_003C_003E8__locals21.NISRh7RyxcY(x, y, x2, y2, ccw: true),
						CS_0024_003C_003E8__locals21.NISRh7RyxcY(num5, num7, num6, num8, ccw: false)
					};
					FilledRegion filledRegion = FilledRegion.Create(document_1, CS_0024_003C_003E8__locals21.I4mRhOONDEY.Id, viewPlan_0.Id, boundaries);
					if (filledRegion != null)
					{
						GraphicsStyle graphicsStyle2 = jV6i3E3cUp7(document_1, "Thin") ?? jV6i3E3cUp7(document_1, "Mảnh");
						if (!flag && graphicsStyle2 != null)
						{
							try
							{
								filledRegion.SetLineStyleId(graphicsStyle2.Id);
							}
							catch
							{
							}
						}
						else if (elementId2 != ElementId.InvalidElementId)
						{
							try
							{
								filledRegion.SetLineStyleId(elementId2);
							}
							catch
							{
							}
						}
					}
				}
			}
			if (!lsSiPIZD4js.ShowPlanColumnHatch || CS_0024_003C_003E8__locals21.xKsRhqYsMjQ == null)
			{
				return;
			}
			double num9 = ((viewPlan_0.GenLevel == null) ? boundingBoxXYZ.Max.Z : viewPlan_0.GenLevel.Elevation) + viewPlan_0.GetViewRange().GetOffset(PlanViewPlane.CutPlane);
			foreach (Element item2 in VGYi3uPktFg(document_1, element_0))
			{
				BoundingBoxXYZ boundingBoxXYZ2 = item2.get_BoundingBox((Autodesk.Revit.DB.View)null);
				if (boundingBoxXYZ2 == null || (!(boundingBoxXYZ2.Min.Z >= num9 - 0.01) && boundingBoxXYZ2.Max.Z > num9 + 0.01) || !(boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X > 0.05) || !(boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y > 0.05))
				{
					continue;
				}
				CurveLoop item = CS_0024_003C_003E8__locals21.NISRh7RyxcY(boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Min.Y, boundingBoxXYZ2.Max.X, boundingBoxXYZ2.Max.Y, ccw: true);
				FilledRegion filledRegion2 = FilledRegion.Create(document_1, CS_0024_003C_003E8__locals21.xKsRhqYsMjQ.Id, viewPlan_0.Id, new List<CurveLoop> { item });
				if (filledRegion2 != null && elementId2 != ElementId.InvalidElementId)
				{
					try
					{
						filledRegion2.SetLineStyleId(elementId2);
					}
					catch
					{
					}
				}
			}
		}
		catch (Exception ex)
		{
			aq6i3Y8JPPO("Plan Hatch loi: " + ex.Message);
		}
	}

	private void sU3i3yxH7Dd(Document document_1, ViewPlan viewPlan_0, Element element_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ == null)
			{
				return;
			}
			List<Element> list = VGYi3uPktFg(document_1, element_0);
			DimensionType dimensionType = null;
			ElementDisplayItem<DimensionType> selectedDimensionType = SelectedDimensionType;
			object obj;
			if (selectedDimensionType != null)
			{
				obj = selectedDimensionType.DisplayName;
				if (obj != null)
				{
					goto IL_0040;
				}
			}
			else
			{
				obj = null;
			}
			obj = lsSiPIZD4js.SelectedDimTypeName;
			goto IL_0040;
			IL_0040:
			string GtVRhKDDOX2 = (string)obj;
			if (!string.IsNullOrWhiteSpace(GtVRhKDDOX2))
			{
				dimensionType = new FilteredElementCollector(document_1).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType d) => d.Name == GtVRhKDDOX2);
			}
			List<(double, Reference)> list2 = new List<(double, Reference)>();
			List<(double, Reference)> list3 = new List<(double, Reference)>();
			D8vi3S0aXHa(element_0, viewPlan_0, list2, list3);
			List<(double, Reference)> list4 = new List<(double, Reference)>(list2);
			List<(double, Reference)> list5 = new List<(double, Reference)>(list3);
			foreach (Element item in list)
			{
				D8vi3S0aXHa(item, viewPlan_0, list4, list5);
			}
			List<Grid> list6 = new FilteredElementCollector(document_1, viewPlan_0.Id).OfCategory(BuiltInCategory.OST_Grids).WhereElementIsNotElementType().OfType<Grid>()
				.ToList();
			List<(double, Reference)> list7 = new List<(double, Reference)>();
			List<(double, Reference)> list8 = new List<(double, Reference)>();
			foreach (Grid item2 in list6)
			{
				if (!(item2.Curve is Line line))
				{
					continue;
				}
				XYZ xYZ = line.Direction.Normalize();
				if (Math.Abs(xYZ.Y) <= 0.9)
				{
					if (Math.Abs(xYZ.X) > 0.9)
					{
						double y = line.GetEndPoint(0).Y;
						if (y > boundingBoxXYZ.Min.Y + 0.05 && y < boundingBoxXYZ.Max.Y - 0.05)
						{
							list8.Add((y, new Reference(item2)));
						}
					}
				}
				else
				{
					double x = line.GetEndPoint(0).X;
					if (x > boundingBoxXYZ.Min.X + 0.05 && x < boundingBoxXYZ.Max.X - 0.05)
					{
						list7.Add((x, new Reference(item2)));
					}
				}
			}
			double num = Math.Max(140.0, lsSiPIZD4js.PlanDimOffsetMm).UkxndTOb2wG();
			double num2 = Math.Max(110.0, lsSiPIZD4js.PlanDimRowStepMm).UkxndTOb2wG();
			double z = ((viewPlan_0.GenLevel != null) ? viewPlan_0.GenLevel.Elevation : boundingBoxXYZ.Max.Z);
			List<(double, Reference)> list9 = (from tuple in list4.GroupBy(((double pos, Reference r) tuple) => Math.Round(tuple.pos * 50.0)).Select((IGrouping<double, (double pos, Reference r)> g) => g.First())
				orderby tuple.pos
				select tuple).ToList();
			List<(double, Reference)> list10 = (from tuple in list2.GroupBy(((double pos, Reference r) tuple) => Math.Round(tuple.pos * 50.0)).Select((IGrouping<double, (double pos, Reference r)> g) => g.First())
				orderby tuple.pos
				select tuple).ToList();
			int num3 = 0;
			if (ShowPlanDimLayer1 && list9.Count >= 2)
			{
				ReferenceArray referenceArray = new ReferenceArray();
				foreach (var item3 in list9)
				{
					referenceArray.Append(item3.Item2);
				}
				double y2 = boundingBoxXYZ.Min.Y - (num + (double)num3 * num2);
				num3++;
				Line line2 = Line.CreateBound(new XYZ(list9.First().Item1 - 0.5, y2, z), new XYZ(list9.Last().Item1 + 0.5, y2, z));
				if (dimensionType != null)
				{
					document_1.Create.NewDimension(viewPlan_0, line2, referenceArray, dimensionType);
				}
				else
				{
					document_1.Create.NewDimension(viewPlan_0, line2, referenceArray);
				}
			}
			if (ShowPlanDimLayer2 && list10.Count >= 2 && list7.Count > 0)
			{
				List<(double, Reference)> list11 = new List<(double, Reference)>
				{
					list10.First(),
					list10.Last()
				};
				list11.AddRange(list7);
				list11 = (from tuple in list11.GroupBy(((double pos, Reference r) tuple) => Math.Round(tuple.pos * 50.0)).Select((IGrouping<double, (double pos, Reference r)> g) => g.First())
					orderby tuple.pos
					select tuple).ToList();
				if (list11.Count >= 3)
				{
					ReferenceArray referenceArray2 = new ReferenceArray();
					foreach (var item4 in list11)
					{
						referenceArray2.Append(item4.Item2);
					}
					double y3 = boundingBoxXYZ.Min.Y - (num + (double)num3 * num2);
					num3++;
					Line line3 = Line.CreateBound(new XYZ(list11.First().Item1 - 0.5, y3, z), new XYZ(list11.Last().Item1 + 0.5, y3, z));
					if (dimensionType != null)
					{
						document_1.Create.NewDimension(viewPlan_0, line3, referenceArray2, dimensionType);
					}
					else
					{
						document_1.Create.NewDimension(viewPlan_0, line3, referenceArray2);
					}
				}
			}
			if (ShowPlanDimLayer3 && list10.Count >= 2)
			{
				ReferenceArray referenceArray3 = new ReferenceArray();
				referenceArray3.Append(list10.First().Item2);
				referenceArray3.Append(list10.Last().Item2);
				double y4 = boundingBoxXYZ.Min.Y - (num + (double)num3 * num2);
				Line line4 = Line.CreateBound(new XYZ(list10.First().Item1 - 0.5, y4, z), new XYZ(list10.Last().Item1 + 0.5, y4, z));
				if (dimensionType != null)
				{
					document_1.Create.NewDimension(viewPlan_0, line4, referenceArray3, dimensionType);
				}
				else
				{
					document_1.Create.NewDimension(viewPlan_0, line4, referenceArray3);
				}
			}
			List<(double, Reference)> list12 = (from tuple in list5.GroupBy(((double pos, Reference r) tuple) => Math.Round(tuple.pos * 50.0)).Select((IGrouping<double, (double pos, Reference r)> g) => g.First())
				orderby tuple.pos
				select tuple).ToList();
			List<(double, Reference)> list13 = (from tuple in list3.GroupBy(((double pos, Reference r) tuple) => Math.Round(tuple.pos * 50.0)).Select((IGrouping<double, (double pos, Reference r)> g) => g.First())
				orderby tuple.pos
				select tuple).ToList();
			int num4 = 0;
			if (ShowPlanDimLayer1 && list12.Count >= 2)
			{
				ReferenceArray referenceArray4 = new ReferenceArray();
				foreach (var item5 in list12)
				{
					referenceArray4.Append(item5.Item2);
				}
				double x2 = boundingBoxXYZ.Max.X + (num + (double)num4 * num2);
				num4++;
				Line line5 = Line.CreateBound(new XYZ(x2, list12.First().Item1 - 0.5, z), new XYZ(x2, list12.Last().Item1 + 0.5, z));
				if (dimensionType == null)
				{
					document_1.Create.NewDimension(viewPlan_0, line5, referenceArray4);
				}
				else
				{
					document_1.Create.NewDimension(viewPlan_0, line5, referenceArray4, dimensionType);
				}
			}
			if (ShowPlanDimLayer2 && list13.Count >= 2 && list8.Count > 0)
			{
				List<(double, Reference)> list14 = new List<(double, Reference)>
				{
					list13.First(),
					list13.Last()
				};
				list14.AddRange(list8);
				list14 = (from tuple in list14.GroupBy(((double pos, Reference r) tuple) => Math.Round(tuple.pos * 50.0)).Select((IGrouping<double, (double pos, Reference r)> g) => g.First())
					orderby tuple.pos
					select tuple).ToList();
				if (list14.Count >= 3)
				{
					ReferenceArray referenceArray5 = new ReferenceArray();
					foreach (var item6 in list14)
					{
						referenceArray5.Append(item6.Item2);
					}
					double x3 = boundingBoxXYZ.Max.X + (num + (double)num4 * num2);
					num4++;
					Line line6 = Line.CreateBound(new XYZ(x3, list14.First().Item1 - 0.5, z), new XYZ(x3, list14.Last().Item1 + 0.5, z));
					if (dimensionType != null)
					{
						document_1.Create.NewDimension(viewPlan_0, line6, referenceArray5, dimensionType);
					}
					else
					{
						document_1.Create.NewDimension(viewPlan_0, line6, referenceArray5);
					}
				}
			}
			if (ShowPlanDimLayer3 && list13.Count >= 2)
			{
				ReferenceArray referenceArray6 = new ReferenceArray();
				referenceArray6.Append(list13.First().Item2);
				referenceArray6.Append(list13.Last().Item2);
				double x4 = boundingBoxXYZ.Max.X + (num + (double)num4 * num2);
				Line line7 = Line.CreateBound(new XYZ(x4, list13.First().Item1 - 0.5, z), new XYZ(x4, list13.Last().Item1 + 0.5, z));
				if (dimensionType == null)
				{
					document_1.Create.NewDimension(viewPlan_0, line7, referenceArray6);
				}
				else
				{
					document_1.Create.NewDimension(viewPlan_0, line7, referenceArray6, dimensionType);
				}
			}
		}
		catch
		{
		}
	}

	private static void D8vi3S0aXHa(Element element_0, Autodesk.Revit.DB.View view_0, List<(double, Reference)> list_3, List<(double, Reference)> list_4)
	{
		if (element_0 == null || view_0 == null)
		{
			return;
		}
		try
		{
			Options options = new Options
			{
				View = view_0,
				ComputeReferences = true,
				IncludeNonVisibleObjects = false
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement == null)
			{
				return;
			}
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid object_))
				{
					if (!(item is GeometryInstance geometryInstance))
					{
						continue;
					}
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					Transform transform = geometryInstance.Transform;
					if (!(symbolGeometry != null))
					{
						continue;
					}
					foreach (GeometryObject item2 in symbolGeometry)
					{
						if (item2 is Solid object_2)
						{
							rPaiPDGWXPG(object_2, transform);
						}
					}
				}
				else
				{
					rPaiPDGWXPG(object_, null);
				}
			}
		}
		catch
		{
		}
		void rPaiPDGWXPG(object obj2, Transform transform_0)
		{
			if ((GeometryObject)obj2 == null || !(((Solid)obj2).Volume > 0.0))
			{
				return;
			}
			foreach (Face face in ((Solid)obj2).Faces)
			{
				if (face is PlanarFace { Reference: not null } planarFace)
				{
					XYZ xYZ = ((transform_0 == null) ? planarFace.FaceNormal : transform_0.OfVector(planarFace.FaceNormal));
					XYZ xYZ2 = ((transform_0 != null) ? transform_0.OfPoint(planarFace.Origin) : planarFace.Origin);
					if (Math.Abs(xYZ.X) <= 0.95 || !(Math.Abs(xYZ.Z) < 0.1))
					{
						if (Math.Abs(xYZ.Y) > 0.95 && Math.Abs(xYZ.Z) < 0.1)
						{
							list_4.Add((xYZ2.Y, planarFace.Reference));
						}
					}
					else
					{
						list_3.Add((xYZ2.X, planarFace.Reference));
					}
				}
			}
		}
	}

	private static void iIti3WofDD8(Document document_1, Autodesk.Revit.DB.View view_0, Element element_0)
	{
		if (document_1 == null || view_0 == null || element_0 == null)
		{
			return;
		}
		try
		{
			dIhiTYRnSJL(view_0);
			List<Rebar> list = (from Rebar r in new FilteredElementCollector(document_1).OfClass(typeof(Rebar))
				where r.GetHostId() == element_0.Id
				select r).ToList();
			if (list.Count > 0)
			{
				try
				{
					view_0.UnhideElements(list.Select((Rebar r) => r.Id).ToList());
				}
				catch
				{
				}
			}
			foreach (Rebar item in list)
			{
				try
				{
					item.SetUnobscuredInView(view_0, unobscured: true);
					if (item.NumberOfBarPositions > 1)
					{
						item.SetPresentationMode(view_0, RebarPresentationMode.Middle);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	private static void FM6i38H97a2(Document document_1, Element element_0, bool bool_5 = false)
	{
		if (document_1 == null || element_0 == null || bool_5)
		{
			return;
		}
		try
		{
			List<ElementId> list = (from e in new FilteredElementCollector(document_1, element_0.Id).OfClass(typeof(CurveElement)).WhereElementIsNotElementType()
				select e.Id).ToList();
			if (list.Count > 0)
			{
				document_1.Delete(list);
			}
			List<ElementId> list2 = (from e in new FilteredElementCollector(document_1, element_0.Id).OfClass(typeof(TextNote)).WhereElementIsNotElementType()
				select e.Id).ToList();
			if (list2.Count > 0)
			{
				document_1.Delete(list2);
			}
		}
		catch
		{
		}
	}

	private void spoi35Jpina(Document document_1, ViewSection viewSection_0, Element element_0, MongDonFootingItem mongDonFootingItem_0, bool bool_5, int int_0, bool bool_6 = false)
	{
		_003C_003Ec__DisplayClass628_0 CS_0024_003C_003E8__locals19 = new _003C_003Ec__DisplayClass628_0();
		if (document_1 == null || viewSection_0 == null || element_0 == null || mongDonFootingItem_0 == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals19.nQLRhzTYO5X = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (CS_0024_003C_003E8__locals19.nQLRhzTYO5X == null)
		{
			return;
		}
		if (!bool_6)
		{
			try
			{
				List<ElementId> list = (from e in new FilteredElementCollector(document_1, viewSection_0.Id).OfClass(typeof(TextNote)).WhereElementIsNotElementType()
					select e.Id).ToList();
				if (list.Count > 0)
				{
					document_1.Delete(list);
				}
				XYZ dUNRwn3PPNt = viewSection_0.RightDirection;
				XYZ dvTRwsTSLev = viewSection_0.UpDirection;
				List<ElementId> list2 = (from d in new FilteredElementCollector(document_1, viewSection_0.Id).OfClass(typeof(Dimension)).Cast<Dimension>().Where((Dimension d) =>
					{
						if (d.Curve is Line line)
						{
							XYZ xYZ2 = line.Direction.Normalize();
							if (Math.Abs(xYZ2.DotProduct(dUNRwn3PPNt)) >= 0.92)
							{
								return false;
							}
							return Math.Abs(xYZ2.DotProduct(dvTRwsTSLev)) < 0.92;
						}
						return false;
					})
					select d.Id).ToList();
				if (list2.Count > 0)
				{
					document_1.Delete(list2);
				}
			}
			catch
			{
			}
		}
		CS_0024_003C_003E8__locals19.nZuRhdpSity = viewSection_0.Origin;
		CS_0024_003C_003E8__locals19.ptwRhps0itT = viewSection_0.RightDirection;
		CS_0024_003C_003E8__locals19.suGRhtiA7aX = viewSection_0.UpDirection;
		XYZ xYZ = (CS_0024_003C_003E8__locals19.nQLRhzTYO5X.Min + CS_0024_003C_003E8__locals19.nQLRhzTYO5X.Max) * 0.5;
		double item = CS_0024_003C_003E8__locals19.vXURhFrcAZ4(xYZ).Item1;
		_ = CS_0024_003C_003E8__locals19.vXURhFrcAZ4(new XYZ(xYZ.X, xYZ.Y, CS_0024_003C_003E8__locals19.nQLRhzTYO5X.Max.Z)).Item2;
		double num = ((!bool_5) ? mongDonFootingItem_0.WidthB : mongDonFootingItem_0.LengthL).UkxndTOb2wG() * 0.5;
		double double_ = Math.Max(0.0, mongDonFootingItem_0.LeanConcreteOffsetMm).UkxndTOb2wG();
		double double_2 = item + num;
		double double_3 = ((!bool_5) ? mongDonFootingItem_0.ColOffsetXMm : mongDonFootingItem_0.ColOffsetYMm);
		double double_4 = (bool_5 ? mongDonFootingItem_0.ColumnLengthHc : mongDonFootingItem_0.ColumnWidthBc);
		_ = item + double_3.UkxndTOb2wG();
		_ = double_4.UkxndTOb2wG() * 0.5;
		mongDonFootingItem_0.NeckHeightMm.UkxndTOb2wG();
		try
		{
			List<Element> list3 = VGYi3uPktFg(document_1, element_0);
			if (list3.Count > 0)
			{
				double num2 = double.MinValue;
				foreach (Element item2 in list3)
				{
					BoundingBoxXYZ boundingBoxXYZ = item2.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ != null)
					{
						double num3 = Math.Max(CS_0024_003C_003E8__locals19.vXURhFrcAZ4(boundingBoxXYZ.Min).Item1, CS_0024_003C_003E8__locals19.vXURhFrcAZ4(boundingBoxXYZ.Max).Item1);
						if (num3 > num2)
						{
							num2 = num3;
						}
					}
				}
			}
			List<Element> list4 = new FilteredElementCollector(document_1, viewSection_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements()
				.Where((Element b) =>
				{
					BoundingBoxXYZ boundingBoxXYZ2 = b.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ2 == null)
					{
						return false;
					}
					return boundingBoxXYZ2.Max.X > CS_0024_003C_003E8__locals19.nQLRhzTYO5X.Min.X - 0.8 && boundingBoxXYZ2.Min.X < CS_0024_003C_003E8__locals19.nQLRhzTYO5X.Max.X + 0.8 && boundingBoxXYZ2.Max.Y > CS_0024_003C_003E8__locals19.nQLRhzTYO5X.Min.Y - 0.8 && boundingBoxXYZ2.Min.Y < CS_0024_003C_003E8__locals19.nQLRhzTYO5X.Max.Y + 0.8 && boundingBoxXYZ2.Min.Z <= CS_0024_003C_003E8__locals19.nQLRhzTYO5X.Max.Z + 2.5 && boundingBoxXYZ2.Max.Z >= CS_0024_003C_003E8__locals19.nQLRhzTYO5X.Min.Z - 0.5;
				})
				.ToList();
			if (list4.Count > 0)
			{
				double z = list4.Min((Element b) => b.get_BoundingBox((Autodesk.Revit.DB.View)null).Min.Z);
				CS_0024_003C_003E8__locals19.vXURhFrcAZ4(new XYZ(xYZ.X, xYZ.Y, z));
			}
		}
		catch
		{
		}
		GraphicsStyle graphicsStyle_ = jV6i3E3cUp7(document_1, "Thin") ?? jV6i3E3cUp7(document_1, "Mảnh");
		TextNoteType textNoteType_ = IhRi34sphUr(document_1, 2.0);
		double double_5 = item - num;
		pkFiZhPwIX8(document_1, viewSection_0, element_0, mongDonFootingItem_0, double_5, double_2, double_, textNoteType_, graphicsStyle_);
		MongDonViewTemplateOption selectedRevitSectionViewTemplate = SelectedRevitSectionViewTemplate;
		object obj3;
		if (selectedRevitSectionViewTemplate != null)
		{
			obj3 = selectedRevitSectionViewTemplate.ViewId;
			if (obj3 != null)
			{
				goto IL_0400;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = ElementId.InvalidElementId;
		goto IL_0400;
		IL_0400:
		F6GiTFa65m6(viewSection_0, (ElementId)obj3);
	}

	private static List<Element> VGYi3uPktFg(Document document_1, Element element_0)
	{
		List<Element> list = new List<Element>();
		if (document_1 == null || element_0 == null)
		{
			return list;
		}
		BoundingBoxXYZ cvyRwLyKgqc = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (cvyRwLyKgqc != null)
		{
			XYZ vbdRwCdvNrm = (cvyRwLyKgqc.Min + cvyRwLyKgqc.Max) * 0.5;
			var list2 = (from x in new FilteredElementCollector(document_1).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements()
					.Where((Element c) =>
					{
						BoundingBoxXYZ boundingBoxXYZ = c.get_BoundingBox((Autodesk.Revit.DB.View)null);
						if (boundingBoxXYZ == null)
						{
							return false;
						}
						return boundingBoxXYZ.Max.X > cvyRwLyKgqc.Min.X - 0.5 && boundingBoxXYZ.Min.X < cvyRwLyKgqc.Max.X + 0.5 && boundingBoxXYZ.Max.Y > cvyRwLyKgqc.Min.Y - 0.5 && boundingBoxXYZ.Min.Y < cvyRwLyKgqc.Max.Y + 0.5 && boundingBoxXYZ.Min.Z <= cvyRwLyKgqc.Max.Z + 2.5 && boundingBoxXYZ.Max.Z >= cvyRwLyKgqc.Min.Z - 0.5;
					})
					.Select((Element c) =>
					{
						BoundingBoxXYZ boundingBoxXYZ = c.get_BoundingBox((Autodesk.Revit.DB.View)null);
						XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
						double distZ = Math.Abs(boundingBoxXYZ.Min.Z - cvyRwLyKgqc.Max.Z);
						double distXY = Math.Sqrt(Math.Pow(xYZ.X - vbdRwCdvNrm.X, 2.0) + Math.Pow(xYZ.Y - vbdRwCdvNrm.Y, 2.0));
						return new
						{
							Col = c,
							Center = xYZ,
							distZ = distZ,
							distXY = distXY
						};
					})
				orderby x.distZ, x.distXY
				select x).ToList();
			List<XYZ> list3 = new List<XYZ>();
			{
				foreach (var yCFRwelebj1 in list2)
				{
					if (!list3.Any((XYZ pt) => Math.Sqrt(Math.Pow(pt.X - yCFRwelebj1.Center.X, 2.0) + Math.Pow(pt.Y - yCFRwelebj1.Center.Y, 2.0)) < 0.45))
					{
						list3.Add(yCFRwelebj1.Center);
						list.Add(yCFRwelebj1.Col);
					}
				}
				return list;
			}
		}
		return list;
	}

	private static Element cwti31Y6vVF(Document document_1, Element element_0)
	{
		return VGYi3uPktFg(document_1, element_0).FirstOrDefault();
	}

	private ElementId fEei376wNwg()
	{
		object obj;
		if (SelectedRevitColumnSectionViewTemplate == null)
		{
			MongDonViewTemplateOption selectedRevitSectionViewTemplate = SelectedRevitSectionViewTemplate;
			if (selectedRevitSectionViewTemplate == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedRevitSectionViewTemplate.ViewId;
				if (obj != null)
				{
					goto IL_0019;
				}
			}
			obj = ElementId.InvalidElementId;
			goto IL_0019;
		}
		return SelectedRevitColumnSectionViewTemplate.ViewId ?? ElementId.InvalidElementId;
		IL_0019:
		return (ElementId)obj;
	}

	private ViewFamilyType rRLi3OlmKAA(Document document_1, MongDonViewFamilyTypeOption mongDonViewFamilyTypeOption_3, ElementId elementId_0)
	{
		ViewFamilyType viewFamilyType = null;
		if (mongDonViewFamilyTypeOption_3 != null && mongDonViewFamilyTypeOption_3.TypeId != null && mongDonViewFamilyTypeOption_3.TypeId != ElementId.InvalidElementId)
		{
			viewFamilyType = document_1.GetElement(mongDonViewFamilyTypeOption_3.TypeId) as ViewFamilyType;
		}
		if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId && document_1.GetElement(elementId_0) is Autodesk.Revit.DB.View view)
		{
			if (view.ViewType != ViewType.Detail || (viewFamilyType != null && viewFamilyType.ViewFamily == ViewFamily.Detail))
			{
				if (view.ViewType == ViewType.Section && (viewFamilyType == null || viewFamilyType.ViewFamily != ViewFamily.Section))
				{
					viewFamilyType = new FilteredElementCollector(document_1).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Section) ?? viewFamilyType;
				}
			}
			else
			{
				viewFamilyType = new FilteredElementCollector(document_1).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Detail) ?? viewFamilyType;
			}
		}
		if (viewFamilyType == null)
		{
			viewFamilyType = new FilteredElementCollector(document_1).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Detail) ?? new FilteredElementCollector(document_1).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Section);
		}
		return viewFamilyType;
	}

	private bool TrUi3qPmXpD(Document document_1, Element element_0, MongDonFootingItem mongDonFootingItem_0, out Element element_1, out BoundingBoxXYZ boundingBoxXYZ_0, out double double_0)
	{
		element_1 = null;
		boundingBoxXYZ_0 = null;
		double_0 = 300.0;
		BoundingBoxXYZ boundingBoxXYZ = element_0?.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (document_1 == null || boundingBoxXYZ == null || mongDonFootingItem_0 == null)
		{
			return false;
		}
		element_1 = cwti31Y6vVF(document_1, element_0);
		BoundingBoxXYZ boundingBoxXYZ2 = element_1?.get_BoundingBox((Autodesk.Revit.DB.View)null);
		XYZ xYZ = ((boundingBoxXYZ2 != null) ? ((boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) * 0.5) : new XYZ((boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) * 0.5 + mongDonFootingItem_0.ColOffsetXMm.UkxndTOb2wG(), (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) * 0.5 + mongDonFootingItem_0.ColOffsetYMm.UkxndTOb2wG(), boundingBoxXYZ.Max.Z + 1.0));
		double z = boundingBoxXYZ.Max.Z;
		double num = VbCiZnxFC2G(document_1, element_0, (element_1 == null) ? new List<Element>() : new List<Element> { element_1 }, mongDonFootingItem_0, out var double_1);
		double num2 = ((!double.IsNaN(double_1) && !(double_1 - z >= 0.49212598425196846)) ? Math.Max(0.15, num - z + 425.0 / 762.0) : 0.15);
		double num3 = ((mongDonFootingItem_0.ColumnSectionAACutOffsetMm <= 0.0) ? lsSiPIZD4js.ColumnSectionAACutOffsetMm : mongDonFootingItem_0.ColumnSectionAACutOffsetMm);
		double num4 = ((boundingBoxXYZ2 != null && !(boundingBoxXYZ2.Max.Z <= z + num2 + 0.1)) ? Math.Max(num2 + 0.05, boundingBoxXYZ2.Max.Z - z - 0.15) : Math.Max(num2 + 0.25, mongDonFootingItem_0.ColumnStubHeightMm.UkxndTOb2wG()));
		double num5 = Math.Max(z + num2, Math.Min(z + num4, z + num3 / 304.8));
		double num6 = ((boundingBoxXYZ2 == null) ? (mongDonFootingItem_0.ColumnWidthBc.UkxndTOb2wG() * 0.5) : ((boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X) * 0.5));
		double num7 = ((boundingBoxXYZ2 == null) ? (mongDonFootingItem_0.ColumnLengthHc.UkxndTOb2wG() * 0.5) : ((boundingBoxXYZ2.Max.Y - boundingBoxXYZ2.Min.Y) * 0.5));
		double num8 = 420.0.UkxndTOb2wG();
		double num9 = Math.Max(0.5, num5 - z + 0.15);
		double_0 = num9 * 304.8;
		Transform identity = Transform.Identity;
		identity.Origin = new XYZ(xYZ.X, xYZ.Y, num5);
		identity.BasisX = XYZ.BasisX;
		identity.BasisY = XYZ.BasisY;
		identity.BasisZ = XYZ.BasisZ;
		boundingBoxXYZ_0 = new BoundingBoxXYZ
		{
			Transform = identity,
			Min = new XYZ(0.0 - (num6 + num8), 0.0 - (num7 + num8), 0.0 - num9),
			Max = new XYZ(num6 + num8, num7 + num8, 0.02)
		};
		return true;
	}

	private ViewSection i9qi3g22VCt(Document document_1, Element element_0, MongDonFootingItem mongDonFootingItem_0, int int_0)
	{
		if (document_1 == null || element_0 == null || mongDonFootingItem_0 == null || !ShowSectionAA)
		{
			return null;
		}
		try
		{
			ElementId elementId_ = fEei376wNwg();
			MongDonViewFamilyTypeOption l2r2cyiJZlsTRODCTQ1u_ = SelectedRevitColumnSectionFamilyType ?? SelectedRevitSectionFamilyType;
			ViewFamilyType viewFamilyType = rRLi3OlmKAA(document_1, l2r2cyiJZlsTRODCTQ1u_, elementId_);
			if (viewFamilyType == null)
			{
				return null;
			}
			if (TrUi3qPmXpD(document_1, element_0, mongDonFootingItem_0, out var element_1, out var boundingBoxXYZ_, out var double_))
			{
				string text = tvvi3FQtekd(mongDonFootingItem_0.Mark ?? "MD-1");
				string eRdRw9J4Ywj = "MC A-A - " + text;
				ViewSection viewSection = new FilteredElementCollector(document_1).OfClass(typeof(ViewSection)).Cast<ViewSection>().FirstOrDefault((ViewSection v) => !v.IsTemplate && string.Equals(v.Name, eRdRw9J4Ywj, StringComparison.OrdinalIgnoreCase));
				if (viewSection != null)
				{
					try
					{
						document_1.Delete(viewSection.Id);
						document_1.Regenerate();
					}
					catch
					{
					}
				}
				ViewDrafting viewDrafting = new FilteredElementCollector(document_1).OfClass(typeof(ViewDrafting)).Cast<ViewDrafting>().FirstOrDefault((ViewDrafting v) => !v.IsTemplate && string.Equals(v.Name, eRdRw9J4Ywj, StringComparison.OrdinalIgnoreCase));
				if (viewDrafting != null)
				{
					try
					{
						document_1.Delete(viewDrafting.Id);
						document_1.Regenerate();
					}
					catch
					{
					}
				}
				ViewSection viewSection2 = ((viewFamilyType.ViewFamily != ViewFamily.Detail) ? ViewSection.CreateSection(document_1, viewFamilyType.Id, boundingBoxXYZ_) : ViewSection.CreateDetail(document_1, viewFamilyType.Id, boundingBoxXYZ_));
				C9xiTAXIvRv(viewSection2, viewFamilyType, int_0, elementId_);
				try
				{
					viewSection2.CropBoxActive = true;
				}
				catch
				{
				}
				try
				{
					viewSection2.CropBoxVisible = false;
				}
				catch
				{
				}
				Pdbi3rIFf1g(viewSection2, double_);
				if (element_1 != null)
				{
					AYxi32Ytija(document_1, viewSection2, element_1);
				}
				AYxi32Ytija(document_1, viewSection2, element_0);
				SetUniqueViewName(viewSection2, eRdRw9J4Ywj);
				return viewSection2;
			}
			return null;
		}
		catch
		{
			return null;
		}
	}

	private void k62i3aqHd9P(Document document_1, ViewSection viewSection_0, Element element_0, MongDonFootingItem mongDonFootingItem_0, int int_0)
	{
		if (document_1 == null || viewSection_0 == null || element_0 == null)
		{
			return;
		}
		Element element = cwti31Y6vVF(document_1, element_0);
		if (element == null)
		{
			return;
		}
		BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		BuiltInCategory[] array = new BuiltInCategory[5]
		{
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_Rebar,
			BuiltInCategory.OST_RebarTags,
			BuiltInCategory.OST_Dimensions,
			BuiltInCategory.OST_Grids
		};
		foreach (BuiltInCategory categoryId in array)
		{
			try
			{
				viewSection_0.SetCategoryHidden(new ElementId(categoryId), hide: false);
			}
			catch
			{
			}
		}
		AYxi32Ytija(document_1, viewSection_0, element);
		AYxi32Ytija(document_1, viewSection_0, element_0);
		DimensionType dimensionType = null;
		ElementDisplayItem<DimensionType> selectedDimensionType = SelectedDimensionType;
		object obj2;
		if (selectedDimensionType == null)
		{
			obj2 = null;
		}
		else
		{
			obj2 = selectedDimensionType.DisplayName;
			if (obj2 != null)
			{
				goto IL_0420;
			}
		}
		obj2 = lsSiPIZD4js.SelectedDimTypeName;
		goto IL_0420;
		IL_0420:
		string J8jRwm96XQ1 = (string)obj2;
		if (!string.IsNullOrWhiteSpace(J8jRwm96XQ1))
		{
			dimensionType = new FilteredElementCollector(document_1).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType d) => d.Name == J8jRwm96XQ1);
		}
		List<(double, Reference)> list = new List<(double, Reference)>();
		List<(double, Reference)> list2 = new List<(double, Reference)>();
		D8vi3S0aXHa(element, viewSection_0, list, list2);
		foreach (Grid item in new FilteredElementCollector(document_1, viewSection_0.Id).OfCategory(BuiltInCategory.OST_Grids).WhereElementIsNotElementType().OfType<Grid>()
			.ToList())
		{
			if (!(item.Curve is Line line))
			{
				continue;
			}
			XYZ xYZ = line.Direction.Normalize();
			if (Math.Abs(xYZ.Y) <= 0.9)
			{
				if (Math.Abs(xYZ.X) > 0.9)
				{
					list2.Add((line.GetEndPoint(0).Y, new Reference(item)));
				}
			}
			else
			{
				list.Add((line.GetEndPoint(0).X, new Reference(item)));
			}
		}
		double z = viewSection_0.Origin.Z;
		double num = 180.0.UkxndTOb2wG();
		List<(double, Reference)> list3 = (from tuple in list.GroupBy(((double pos, Reference r) tuple) => Math.Round(tuple.pos * 50.0)).Select((IGrouping<double, (double pos, Reference r)> g) => g.First())
			orderby tuple.pos
			select tuple).ToList();
		if (list3.Count >= 2)
		{
			if (list3.Count > 2)
			{
				ReferenceArray referenceArray = new ReferenceArray();
				foreach (var item2 in list3)
				{
					referenceArray.Append(item2.Item2);
				}
				double y = boundingBoxXYZ.Min.Y - num * 0.65;
				Line line2 = Line.CreateBound(new XYZ(list3.First().Item1 - 0.5, y, z), new XYZ(list3.Last().Item1 + 0.5, y, z));
				try
				{
					if (dimensionType != null)
					{
						document_1.Create.NewDimension(viewSection_0, line2, referenceArray, dimensionType);
					}
					else
					{
						document_1.Create.NewDimension(viewSection_0, line2, referenceArray);
					}
				}
				catch
				{
				}
			}
			ReferenceArray referenceArray2 = new ReferenceArray();
			referenceArray2.Append(list3.First().Item2);
			referenceArray2.Append(list3.Last().Item2);
			double y2 = boundingBoxXYZ.Min.Y - num;
			Line line3 = Line.CreateBound(new XYZ(list3.First().Item1 - 0.5, y2, z), new XYZ(list3.Last().Item1 + 0.5, y2, z));
			try
			{
				if (dimensionType == null)
				{
					document_1.Create.NewDimension(viewSection_0, line3, referenceArray2);
				}
				else
				{
					document_1.Create.NewDimension(viewSection_0, line3, referenceArray2, dimensionType);
				}
			}
			catch
			{
			}
		}
		List<(double, Reference)> list4 = (from tuple in list2.GroupBy(((double pos, Reference r) tuple) => Math.Round(tuple.pos * 50.0)).Select((IGrouping<double, (double pos, Reference r)> g) => g.First())
			orderby tuple.pos
			select tuple).ToList();
		if (list4.Count >= 2)
		{
			if (list4.Count > 2)
			{
				ReferenceArray referenceArray3 = new ReferenceArray();
				foreach (var item3 in list4)
				{
					referenceArray3.Append(item3.Item2);
				}
				double x = boundingBoxXYZ.Min.X - num * 0.65;
				Line line4 = Line.CreateBound(new XYZ(x, list4.First().Item1 - 0.5, z), new XYZ(x, list4.Last().Item1 + 0.5, z));
				try
				{
					if (dimensionType != null)
					{
						document_1.Create.NewDimension(viewSection_0, line4, referenceArray3, dimensionType);
					}
					else
					{
						document_1.Create.NewDimension(viewSection_0, line4, referenceArray3);
					}
				}
				catch
				{
				}
			}
			ReferenceArray referenceArray4 = new ReferenceArray();
			referenceArray4.Append(list4.First().Item2);
			referenceArray4.Append(list4.Last().Item2);
			double x2 = boundingBoxXYZ.Min.X - num;
			Line line5 = Line.CreateBound(new XYZ(x2, list4.First().Item1 - 0.5, z), new XYZ(x2, list4.Last().Item1 + 0.5, z));
			try
			{
				if (dimensionType == null)
				{
					document_1.Create.NewDimension(viewSection_0, line5, referenceArray4);
				}
				else
				{
					document_1.Create.NewDimension(viewSection_0, line5, referenceArray4, dimensionType);
				}
			}
			catch
			{
			}
		}
		w9liZcty2Kt(document_1, viewSection_0, bool_5: true);
		N0DiZ6xsl5r(document_1, viewSection_0, element_0, mongDonFootingItem_0, bool_5: true, IhRi34sphUr(document_1, 2.0));
		F6GiTFa65m6(viewSection_0, fEei376wNwg());
	}

	private static void JhRi3Ky44DN(Document document_1, Autodesk.Revit.DB.View view_0, XYZ xyz_0, XYZ xyz_1, Element element_0)
	{
		if (document_1 == null || view_0 == null || xyz_0 == null || xyz_1 == null || xyz_0.DistanceTo(xyz_1) < 0.003)
		{
			return;
		}
		try
		{
			Line geometryCurve = Line.CreateBound(xyz_0, xyz_1);
			DetailCurve detailCurve = document_1.Create.NewDetailCurve(view_0, geometryCurve);
			if (detailCurve != null && element_0 != null)
			{
				detailCurve.LineStyle = element_0;
			}
		}
		catch
		{
		}
	}

	private static GraphicsStyle jV6i3E3cUp7(Document document_1, string string_5)
	{
		try
		{
			Category category = document_1.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
			if (category == null)
			{
				return null;
			}
			foreach (Category subCategory in category.SubCategories)
			{
				if (subCategory.Name.IndexOf(string_5, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
				}
			}
		}
		catch
		{
		}
		return null;
	}

	private static TextNoteType IhRi34sphUr(Document document_1, double double_0)
	{
		List<TextNoteType> list = new FilteredElementCollector(document_1).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().ToList();
		if (list.Count != 0)
		{
			return list.OrderBy((TextNoteType t) =>
			{
				Parameter parameter = ((Element)t).get_Parameter(BuiltInParameter.TEXT_SIZE);
				return Math.Abs(((parameter == null) ? 2.0 : (parameter.AsDouble() * 304.8)) - double_0);
			}).FirstOrDefault();
		}
		return null;
	}

	private void Ayui3owBNAW(Document document_1, ViewSheet viewSheet_0, ViewPlan viewPlan_0, ViewSection viewSection_0, ViewSection viewSection_1, Autodesk.Revit.DB.View view_0 = null, ViewDrafting viewDrafting_0 = null)
	{
		_003C_003Ec__DisplayClass639_0 CS_0024_003C_003E8__locals147 = new _003C_003Ec__DisplayClass639_0();
		CS_0024_003C_003E8__locals147.sD3RwQX6ytV = document_1;
		CS_0024_003C_003E8__locals147.tOWRw6eYBcc = viewSheet_0;
		FamilyInstance familyInstance = new FilteredElementCollector(CS_0024_003C_003E8__locals147.sD3RwQX6ytV, CS_0024_003C_003E8__locals147.tOWRw6eYBcc.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().FirstOrDefault() as FamilyInstance;
		double double_ = 0.08;
		double double_2 = 0.08;
		double double_3 = 1.25;
		double double_4 = 0.92;
		if (familyInstance != null)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance).get_BoundingBox((Autodesk.Revit.DB.View)CS_0024_003C_003E8__locals147.tOWRw6eYBcc);
			if (boundingBoxXYZ != null && boundingBoxXYZ.Max.X > boundingBoxXYZ.Min.X + 0.1 && boundingBoxXYZ.Max.Y > boundingBoxXYZ.Min.Y + 0.1)
			{
				double num = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
				double num2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
				bool flag = num >= num2;
				double num3 = ((SelectedRevitTitleBlock != null) ? SelectedRevitTitleBlock.InnerMinXRatio : 0.055);
				double num4;
				if (SelectedRevitTitleBlock != null)
				{
					num4 = SelectedRevitTitleBlock.InnerMinYRatio;
				}
				else
				{
					num4 = ((!flag) ? 0.155 : 0.065);
				}
				double num5;
				if (SelectedRevitTitleBlock != null)
				{
					num5 = SelectedRevitTitleBlock.InnerMaxXRatio;
				}
				else
				{
					num5 = (flag ? 0.825 : 0.945);
				}
				double num6;
				if (SelectedRevitTitleBlock != null)
				{
					num6 = SelectedRevitTitleBlock.InnerMaxYRatio;
				}
				else
				{
					num6 = ((!flag) ? 0.955 : 0.935);
				}
				double_ = boundingBoxXYZ.Min.X + num * num3;
				double_2 = boundingBoxXYZ.Min.Y + num2 * num4;
				double_3 = boundingBoxXYZ.Min.X + num * num5;
				double_4 = boundingBoxXYZ.Min.Y + num2 * num6;
			}
		}
		CS_0024_003C_003E8__locals147.s9MRwrWOZGq = new XYZ((double_ + double_3) * 0.5, (double_2 + double_4) * 0.5, 0.0);
		Viewport viewport = CS_0024_003C_003E8__locals147.mhcRwcSjXPB(viewPlan_0);
		Viewport viewport2 = CS_0024_003C_003E8__locals147.mhcRwcSjXPB(viewSection_0);
		Viewport viewport3 = CS_0024_003C_003E8__locals147.mhcRwcSjXPB(viewSection_1);
		Viewport viewport4 = CS_0024_003C_003E8__locals147.mhcRwcSjXPB(view_0);
		Viewport viewport5 = CS_0024_003C_003E8__locals147.mhcRwcSjXPB(viewDrafting_0);
		CS_0024_003C_003E8__locals147.sD3RwQX6ytV.Regenerate();
		syTiZmIcTF8(CS_0024_003C_003E8__locals147.sD3RwQX6ytV, CS_0024_003C_003E8__locals147.tOWRw6eYBcc, new List<(Viewport, string)>
		{
			(viewport, "MB"),
			(viewport2, "1"),
			(viewport3, "2"),
			(viewport4, "A"),
			(viewport5, "TK")
		});
		CS_0024_003C_003E8__locals147.sD3RwQX6ytV.Regenerate();
		if (familyInstance != null)
		{
			HwEiZwMJlmA(familyInstance, CS_0024_003C_003E8__locals147.tOWRw6eYBcc, ref double_, ref double_2, ref double_3, ref double_4);
		}
		aq6i3Y8JPPO($"Sheet usable area (mm): X=[{double_ * 304.8:F0},{double_3 * 304.8:F0}] Y=[{double_2 * 304.8:F0},{double_4 * 304.8:F0}]");
		CS_0024_003C_003E8__locals147.QfYRw09pRIO = 5.0 / 127.0;
		double num7 = 10.0 / 381.0;
		CS_0024_003C_003E8__locals147.qubRwXuwlxA = new Dictionary<Viewport, (double, double, double, double)>();
		Viewport[] array = new Viewport[5] { viewport, viewport2, viewport3, viewport4, viewport5 };
		foreach (Viewport viewport6 in array)
		{
			if (viewport6 == null)
			{
				continue;
			}
			try
			{
				Outline boxOutline = viewport6.GetBoxOutline();
				double num8 = boxOutline.MinimumPoint.X;
				double num9 = boxOutline.MinimumPoint.Y;
				double num10 = boxOutline.MaximumPoint.X;
				double num11 = boxOutline.MaximumPoint.Y;
				try
				{
					Outline labelOutline = viewport6.GetLabelOutline();
					if (labelOutline != null)
					{
						num8 = Math.Min(num8, labelOutline.MinimumPoint.X);
						num9 = Math.Min(num9, labelOutline.MinimumPoint.Y);
						num10 = Math.Max(num10, labelOutline.MaximumPoint.X);
						num11 = Math.Max(num11, labelOutline.MaximumPoint.Y);
					}
				}
				catch
				{
					num9 -= 15.0 / 254.0;
				}
				XYZ boxCenter = viewport6.GetBoxCenter();
				CS_0024_003C_003E8__locals147.qubRwXuwlxA[viewport6] = (Math.Max(0.02, num10 - num8), Math.Max(0.02, num11 - num9), boxCenter.X - (num8 + num10) * 0.5, boxCenter.Y - (num9 + num11) * 0.5);
			}
			catch
			{
				CS_0024_003C_003E8__locals147.qubRwXuwlxA[viewport6] = (0.3, 0.3, 0.0, 0.0);
			}
		}
		if (CS_0024_003C_003E8__locals147.qubRwXuwlxA.Count == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals147.lXnRw2hKfWH = Math.Max(0.1, double_3 - double_);
		CS_0024_003C_003E8__locals147.zQRRwfi5746 = Math.Max(0.1, double_4 - double_2);
		if (viewport5 != null && CS_0024_003C_003E8__locals147.qubRwXuwlxA.ContainsKey(viewport5))
		{
			List<Viewport> r = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport, viewport2, viewport3, viewport4, viewport5);
			double item = CS_0024_003C_003E8__locals147.kG3RwJGyGcj(r);
			double item2 = CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(r);
			List<Viewport> list = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport, viewport2, viewport3);
			List<Viewport> list2 = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport4, viewport5);
			double item3 = Math.Max(CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list), CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list2));
			double item4 = CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list) + CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list2) + ((list.Count > 0 && list2.Count > 0) ? num7 : 0.0);
			List<Viewport> list3 = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport, viewport4);
			List<Viewport> list4 = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport2, viewport3);
			double num12 = Math.Max(CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list3), CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list4));
			double val = CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list3) + CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list4) + ((list3.Count > 0 && list4.Count > 0) ? num7 : 0.0);
			double item5 = num12 + ((num12 <= 0.0) ? 0.0 : CS_0024_003C_003E8__locals147.QfYRw09pRIO) + CS_0024_003C_003E8__locals147.snHRw3sO7oR(viewport5);
			double item6 = Math.Max(val, CS_0024_003C_003E8__locals147.VOPRwZiAGB8(viewport5));
			List<Viewport> list5 = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport, viewport4);
			List<Viewport> r2 = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport2, viewport3);
			double num13 = ((list5.Count != 0) ? list5.Max((Viewport v) => (v != null && CS_0024_003C_003E8__locals147.qubRwXuwlxA.ContainsKey(v)) ? CS_0024_003C_003E8__locals147.qubRwXuwlxA[v].Item1 : 0.0) : 0.0);
			double val2 = ((list5.Count == 0) ? 0.0 : (list5.Sum((Viewport v) => (v == null || !CS_0024_003C_003E8__locals147.qubRwXuwlxA.ContainsKey(v)) ? 0.0 : CS_0024_003C_003E8__locals147.qubRwXuwlxA[v].Item2) + num7 * (double)(list5.Count - 1)));
			double num14 = CS_0024_003C_003E8__locals147.kG3RwJGyGcj(r2);
			double item7 = num13 + ((!(num13 <= 0.0) && !(num14 <= 0.0)) ? CS_0024_003C_003E8__locals147.QfYRw09pRIO : 0.0) + num14 + ((num13 <= 0.0 && !(num14 > 0.0)) ? 0.0 : CS_0024_003C_003E8__locals147.QfYRw09pRIO) + CS_0024_003C_003E8__locals147.snHRw3sO7oR(viewport5);
			double item8 = Math.Max(Math.Max(val2, CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(r2)), CS_0024_003C_003E8__locals147.VOPRwZiAGB8(viewport5));
			List<Viewport> list6 = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport, viewport2, viewport4);
			List<Viewport> list7 = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport3, viewport5);
			double item9 = Math.Max(CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list6), CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list7));
			double item10 = CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list6) + CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list7) + ((list6.Count > 0 && list7.Count > 0) ? num7 : 0.0);
			List<(char, double, double)> source = new List<(char, double, double)>
			{
				('1', item, item2),
				('4', item3, item4),
				('3', item5, item6),
				('2', item7, item8),
				('5', item9, item10)
			};
			(char, double, double) tuple = source.FirstOrDefault(((char id, double w, double h) o) => !(o.w > CS_0024_003C_003E8__locals147.lXnRw2hKfWH + 1E-06) && o.h <= CS_0024_003C_003E8__locals147.zQRRwfi5746 + 1E-06);
			(char, double, double) tuple2 = ((tuple.Item1 != '\0') ? tuple : source.OrderBy(((char id, double w, double h) o) => CS_0024_003C_003E8__locals147.t1IRwbEOwR0(o.w, o.h)).First());
			aq6i3Y8JPPO($"Layout(+TK) S{tuple2.Item1}={tuple2.Item2 * 304.8:F0}x{tuple2.Item3 * 304.8:F0} inner={CS_0024_003C_003E8__locals147.lXnRw2hKfWH * 304.8:F0}x{CS_0024_003C_003E8__locals147.zQRRwfi5746 * 304.8:F0}");
			double num15 = double_ + Math.Max(0.0, (CS_0024_003C_003E8__locals147.lXnRw2hKfWH - tuple2.Item2) * 0.5);
			double num16 = ((tuple2.Item3 > CS_0024_003C_003E8__locals147.zQRRwfi5746) ? double_4 : (double_4 - (CS_0024_003C_003E8__locals147.zQRRwfi5746 - tuple2.Item3) * 0.5));
			double yBottom = num16 - tuple2.Item3;
			if (tuple2.Item1 != '1')
			{
				if (tuple2.Item1 != '4')
				{
					if (tuple2.Item1 != '5')
					{
						if (tuple2.Item1 != '3')
						{
							double num17 = num16;
							foreach (Viewport item11 in list5)
							{
								CS_0024_003C_003E8__locals147.s5lRwTCJNin(item11, num15 + num13 * 0.5, num17 - CS_0024_003C_003E8__locals147.VOPRwZiAGB8(item11) * 0.5);
								num17 -= CS_0024_003C_003E8__locals147.VOPRwZiAGB8(item11) + num7;
							}
							double num18 = num15 + ((num13 <= 0.0) ? 0.0 : (num13 + CS_0024_003C_003E8__locals147.QfYRw09pRIO));
							CS_0024_003C_003E8__locals147.LePRwvYfRr3(r2, num18, yBottom);
							double cellCx = num18 + ((num14 <= 0.0) ? 0.0 : (num14 + CS_0024_003C_003E8__locals147.QfYRw09pRIO)) + CS_0024_003C_003E8__locals147.snHRw3sO7oR(viewport5) * 0.5;
							CS_0024_003C_003E8__locals147.s5lRwTCJNin(viewport5, cellCx, num16 - CS_0024_003C_003E8__locals147.VOPRwZiAGB8(viewport5) * 0.5);
						}
						else
						{
							double num19 = CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list3);
							CS_0024_003C_003E8__locals147.LePRwvYfRr3(list3, num15 + Math.Max(0.0, (num12 - CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list3)) * 0.5), num16 - num19);
							CS_0024_003C_003E8__locals147.LePRwvYfRr3(list4, num15 + Math.Max(0.0, (num12 - CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list4)) * 0.5), num16 - num19 - ((list3.Count > 0 && list4.Count > 0) ? num7 : 0.0) - CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list4));
							double cellCx2 = num15 + ((num12 <= 0.0) ? 0.0 : (num12 + CS_0024_003C_003E8__locals147.QfYRw09pRIO)) + CS_0024_003C_003E8__locals147.snHRw3sO7oR(viewport5) * 0.5;
							CS_0024_003C_003E8__locals147.s5lRwTCJNin(viewport5, cellCx2, num16 - CS_0024_003C_003E8__locals147.VOPRwZiAGB8(viewport5) * 0.5);
						}
					}
					else
					{
						double num20 = CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list6);
						CS_0024_003C_003E8__locals147.LePRwvYfRr3(list6, double_ + Math.Max(0.0, (CS_0024_003C_003E8__locals147.lXnRw2hKfWH - CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list6)) * 0.5), num16 - num20);
						CS_0024_003C_003E8__locals147.LePRwvYfRr3(list7, double_ + Math.Max(0.0, (CS_0024_003C_003E8__locals147.lXnRw2hKfWH - CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list7)) * 0.5), yBottom);
					}
				}
				else
				{
					double num21 = CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list);
					CS_0024_003C_003E8__locals147.LePRwvYfRr3(list, double_ + Math.Max(0.0, (CS_0024_003C_003E8__locals147.lXnRw2hKfWH - CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list)) * 0.5), num16 - num21);
					CS_0024_003C_003E8__locals147.LePRwvYfRr3(list2, double_ + Math.Max(0.0, (CS_0024_003C_003E8__locals147.lXnRw2hKfWH - CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list2)) * 0.5), yBottom);
				}
			}
			else
			{
				CS_0024_003C_003E8__locals147.LePRwvYfRr3(r, num15, yBottom);
			}
			if (!(tuple2.Item2 <= CS_0024_003C_003E8__locals147.lXnRw2hKfWH + 1E-06) || tuple2.Item3 > CS_0024_003C_003E8__locals147.zQRRwfi5746 + 1E-06)
			{
				NSyiRKuXR5N.Add(CS_0024_003C_003E8__locals147.tOWRw6eYBcc.SheetNumber);
			}
			return;
		}
		List<Viewport> r3 = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport, viewport2, viewport3, viewport4);
		double num22 = CS_0024_003C_003E8__locals147.kG3RwJGyGcj(r3);
		double num23 = CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(r3);
		List<Viewport> list8 = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport, viewport4);
		List<Viewport> list9 = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport2, viewport3);
		double num24 = ((list8.Count != 0) ? list8.Max((Viewport v) => (v != null && CS_0024_003C_003E8__locals147.qubRwXuwlxA.ContainsKey(v)) ? CS_0024_003C_003E8__locals147.qubRwXuwlxA[v].Item1 : 0.0) : 0.0);
		double val3 = ((list8.Count != 0) ? (list8.Sum((Viewport v) => (v == null || !CS_0024_003C_003E8__locals147.qubRwXuwlxA.ContainsKey(v)) ? 0.0 : CS_0024_003C_003E8__locals147.qubRwXuwlxA[v].Item2) + num7 * (double)(list8.Count - 1)) : 0.0);
		double num25 = num24 + ((list9.Count > 0 && list8.Count > 0) ? CS_0024_003C_003E8__locals147.QfYRw09pRIO : 0.0) + CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list9);
		double num26 = Math.Max(val3, CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list9));
		List<Viewport> list10 = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport, viewport4);
		List<Viewport> list11 = CS_0024_003C_003E8__locals147.UZGRwP4j7Do(viewport2, viewport3);
		double num27 = Math.Max(CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list10), CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list11));
		double num28 = CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list10) + CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list11) + ((list10.Count > 0 && list11.Count > 0) ? num7 : 0.0);
		List<(char, double, double)> source2 = new List<(char, double, double)>
		{
			('A', num22, num23),
			('B', num25, num26),
			('C', num27, num28)
		};
		(char, double, double) tuple3 = source2.FirstOrDefault(((char id, double w, double h) o) => !(o.w > CS_0024_003C_003E8__locals147.lXnRw2hKfWH + 1E-06) && o.h <= CS_0024_003C_003E8__locals147.zQRRwfi5746 + 1E-06);
		(char, double, double) tuple4 = ((tuple3.Item1 != '\0') ? tuple3 : source2.OrderBy(((char id, double w, double h) o) => CS_0024_003C_003E8__locals147.t1IRwbEOwR0(o.w, o.h)).First());
		aq6i3Y8JPPO($"Layout A={num22 * 304.8:F0}x{num23 * 304.8:F0} B={num25 * 304.8:F0}x{num26 * 304.8:F0} C={num27 * 304.8:F0}x{num28 * 304.8:F0} inner={CS_0024_003C_003E8__locals147.lXnRw2hKfWH * 304.8:F0}x{CS_0024_003C_003E8__locals147.zQRRwfi5746 * 304.8:F0} -> {tuple4.Item1}");
		double num29 = double_ + Math.Max(0.0, (CS_0024_003C_003E8__locals147.lXnRw2hKfWH - tuple4.Item2) * 0.5);
		double num30 = ((tuple4.Item3 > CS_0024_003C_003E8__locals147.zQRRwfi5746) ? double_4 : (double_4 - (CS_0024_003C_003E8__locals147.zQRRwfi5746 - tuple4.Item3) * 0.5));
		double yBottom2 = num30 - tuple4.Item3;
		if (tuple4.Item1 != 'A')
		{
			if (tuple4.Item1 != 'B')
			{
				double num31 = CS_0024_003C_003E8__locals147.vqeRwDJ8oMc(list10);
				CS_0024_003C_003E8__locals147.LePRwvYfRr3(list10, double_ + Math.Max(0.0, (CS_0024_003C_003E8__locals147.lXnRw2hKfWH - CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list10)) * 0.5), num30 - num31);
				CS_0024_003C_003E8__locals147.LePRwvYfRr3(list11, double_ + Math.Max(0.0, (CS_0024_003C_003E8__locals147.lXnRw2hKfWH - CS_0024_003C_003E8__locals147.kG3RwJGyGcj(list11)) * 0.5), yBottom2);
			}
			else
			{
				double num32 = num30;
				foreach (Viewport item12 in list8)
				{
					CS_0024_003C_003E8__locals147.s5lRwTCJNin(item12, num29 + num24 * 0.5, num32 - CS_0024_003C_003E8__locals147.VOPRwZiAGB8(item12) * 0.5);
					num32 -= CS_0024_003C_003E8__locals147.VOPRwZiAGB8(item12) + num7;
				}
				CS_0024_003C_003E8__locals147.LePRwvYfRr3(list9, num29 + num24 + ((list8.Count <= 0) ? 0.0 : CS_0024_003C_003E8__locals147.QfYRw09pRIO), yBottom2);
			}
		}
		else
		{
			CS_0024_003C_003E8__locals147.LePRwvYfRr3(r3, num29, yBottom2);
		}
		if (!(tuple4.Item2 <= CS_0024_003C_003E8__locals147.lXnRw2hKfWH + 1E-06) || tuple4.Item3 > CS_0024_003C_003E8__locals147.zQRRwfi5746 + 1E-06)
		{
			NSyiRKuXR5N.Add(CS_0024_003C_003E8__locals147.tOWRw6eYBcc.SheetNumber);
		}
	}

	private static void Uhii3kik4V6(Document document_1, object object_3, ElementId elementId_0)
	{
		if (document_1 == null || object_3 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return;
		}
		try
		{
			if (document_1.GetElement(elementId_0) is FamilySymbol { IsActive: false } familySymbol)
			{
				familySymbol.Activate();
				document_1.Regenerate();
			}
			List<FamilyInstance> list = new FilteredElementCollector(document_1, ((Element)object_3).Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().OfType<FamilyInstance>()
				.ToList();
			if (list.Count == 0)
			{
				if (document_1.GetElement(elementId_0) is FamilySymbol symbol)
				{
					document_1.Create.NewFamilyInstance(XYZ.Zero, symbol, (Autodesk.Revit.DB.View)object_3);
				}
			}
			else
			{
				foreach (FamilyInstance item in list)
				{
					if (item.GetTypeId() != elementId_0)
					{
						item.ChangeTypeId(elementId_0);
					}
				}
			}
			document_1.Regenerate();
		}
		catch
		{
		}
	}

	private static void rjwi3A2XHQN(object object_3, ViewSheet viewSheet_0, string string_5)
	{
		for (int i = 1; i <= 99; i++)
		{
			string sheetNumber = ((i != 1) ? $"{string_5}-{i:D2}" : string_5);
			try
			{
				viewSheet_0.SheetNumber = sheetNumber;
				break;
			}
			catch
			{
			}
		}
	}

	private static string tvvi3FQtekd(string string_5)
	{
		string text = (string.IsNullOrWhiteSpace(string_5) ? "MD-1" : string_5.Trim());
		char[] array = new char[13]
		{
			'\\', ':', '{', '}', '[', ']', '|', ';', '<', '>',
			'?', '`', '~'
		};
		foreach (char oldChar in array)
		{
			text = text.Replace(oldChar, '-');
		}
		return text;
	}

	private static void SetUniqueViewName(Element view, string desired)
	{
		for (int i = 1; i <= 50; i++)
		{
			string name = ((i != 1) ? $"{desired} ({i})" : desired);
			try
			{
				view.Name = name;
				break;
			}
			catch
			{
			}
		}
	}

	private static void aq6i3Y8JPPO(string string_5)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongDon");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(Path.Combine(text, "McnMongDon_Sheet.log"), $"{DateTime.Now:HH:mm:ss} - {string_5}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private static void VkEi3d4kEWB()
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "McnMongDon");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.WriteAllText(Path.Combine(text, "McnMongDon_Sheet.log"), $"=== START SHEET EXPORT: {DateTime.Now} ==={Environment.NewLine}");
		}
		catch
		{
		}
	}

	internal static bool MOti3pmpC3r(Element element_0)
	{
		if (element_0 == null)
		{
			return false;
		}
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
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
				goto IL_0048;
			}
		}
		obj = "";
		goto IL_0048;
		IL_0048:
		string text = (string)obj;
		if (text.IndexOf("HT_MongDon", StringComparison.OrdinalIgnoreCase) < 0)
		{
			if (!string.Equals(text.Trim(), "Thép lớp dưới PX", StringComparison.OrdinalIgnoreCase))
			{
				return string.Equals(text.Trim(), "Thép lớp dưới PY", StringComparison.OrdinalIgnoreCase);
			}
			return true;
		}
		return true;
	}

	private static bool xr5i3to9tZ9(Element element_0)
	{
		object obj;
		if (element_0 == null)
		{
			obj = null;
		}
		else
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter == null)
			{
				obj = null;
			}
			else
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_002a;
				}
			}
		}
		obj = "";
		goto IL_002a;
		IL_002a:
		return ((string)obj).IndexOf("HT_MongDon", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private static RebarBarType JJUi3zqnvYv(Document document_1, object object_3, double double_0)
	{
		List<RebarBarType> list = new FilteredElementCollector(document_1).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList();
		if (list.Count == 0)
		{
			return null;
		}
		string s = new string(((IEnumerable<char>)(object_3 ?? "")).Where(char.IsDigit).ToArray());
		double AjARwSQFWiv = ((double.TryParse(s, out var result) && !(result <= 0.0)) ? result : double_0);
		RebarBarType rebarBarType = list.FirstOrDefault((RebarBarType t) => string.Equals(t.Name, "D" + AjARwSQFWiv.ToString("0"), StringComparison.OrdinalIgnoreCase));
		if (rebarBarType == null)
		{
			double pYPRwWvBDnL = AjARwSQFWiv / 304.8;
			return list.OrderBy((RebarBarType t) => Math.Abs(t.BarModelDiameter - pYPRwWvBDnL)).FirstOrDefault();
		}
		return rebarBarType;
	}

	private static bool wY3iZVdagg8(Element element_0, out XYZ xyz_0, out XYZ xyz_1)
	{
		xyz_0 = null;
		xyz_1 = null;
		if (element_0 == null)
		{
			return false;
		}
		double S11Rw8hpWNM = double.MaxValue;
		double J8rRw5AVQOx = double.MaxValue;
		double VACRwuMo64s = double.MaxValue;
		double qnyRw154Kkd = double.MinValue;
		double DnERw75CB75 = double.MinValue;
		double nhXRwOuL9SD = double.MinValue;
		bool PcZRwqBvhha = false;
		try
		{
			using Options options = new Options
			{
				ComputeReferences = false,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = false
			};
			using GeometryElement object_ = element_0.get_Geometry(options);
			oYxiPBpsEqa(object_, Transform.Identity);
			void eRaiPvrN9gL(object obj2, Transform transform_0)
			{
				if (!((GeometryObject)obj2 == null) && ((Solid)obj2).Volume > 1E-06)
				{
					bool flag = false;
					try
					{
						foreach (Edge edge in ((Solid)obj2).Edges)
						{
							IList<XYZ> list = edge?.Tessellate();
							if (list != null && list.Count != 0)
							{
								foreach (XYZ item in list)
								{
									odPiPbxVe7M((transform_0 != null) ? transform_0.OfPoint(item) : item);
									flag = true;
								}
							}
						}
					}
					catch
					{
					}
					if (!flag)
					{
						try
						{
							BoundingBoxXYZ boundingBox = ((Solid)obj2).GetBoundingBox();
							if (boundingBox != null && boundingBox.Enabled)
							{
								Transform transform = (transform_0 ?? Transform.Identity).Multiply(boundingBox.Transform ?? Transform.Identity);
								double[] array = new double[2]
								{
									boundingBox.Min.X,
									boundingBox.Max.X
								};
								double[] array2 = new double[2]
								{
									boundingBox.Min.Y,
									boundingBox.Max.Y
								};
								double[] array3 = new double[2]
								{
									boundingBox.Min.Z,
									boundingBox.Max.Z
								};
								double[] array4 = array;
								foreach (double x in array4)
								{
									double[] array5 = array2;
									foreach (double y in array5)
									{
										double[] array6 = array3;
										foreach (double z in array6)
										{
											odPiPbxVe7M(transform.OfPoint(new XYZ(x, y, z)));
										}
									}
								}
							}
						}
						catch
						{
						}
					}
				}
			}
			void oYxiPBpsEqa(object obj2, Transform transform_0)
			{
				if (!((GeometryObject)obj2 == null))
				{
					foreach (GeometryObject item2 in (GeometryElement)obj2)
					{
						if (!(item2 is Solid object_2))
						{
							if (item2 is GeometryInstance geometryInstance)
							{
								Transform transform_1 = (transform_0 ?? Transform.Identity).Multiply(geometryInstance.Transform ?? Transform.Identity);
								oYxiPBpsEqa(geometryInstance.GetSymbolGeometry(), transform_1);
							}
						}
						else
						{
							eRaiPvrN9gL(object_2, transform_0);
						}
					}
				}
			}
			void odPiPbxVe7M(XYZ xYZ)
			{
				if (xYZ != null)
				{
					if (!(xYZ.X >= S11Rw8hpWNM))
					{
						S11Rw8hpWNM = xYZ.X;
					}
					if (!(xYZ.Y >= J8rRw5AVQOx))
					{
						J8rRw5AVQOx = xYZ.Y;
					}
					if (!(xYZ.Z >= VACRwuMo64s))
					{
						VACRwuMo64s = xYZ.Z;
					}
					if (!(xYZ.X <= qnyRw154Kkd))
					{
						qnyRw154Kkd = xYZ.X;
					}
					if (!(xYZ.Y <= DnERw75CB75))
					{
						DnERw75CB75 = xYZ.Y;
					}
					if (xYZ.Z > nhXRwOuL9SD)
					{
						nhXRwOuL9SD = xYZ.Z;
					}
					PcZRwqBvhha = true;
				}
			}
		}
		catch
		{
		}
		if (!PcZRwqBvhha)
		{
			return false;
		}
		xyz_0 = new XYZ(S11Rw8hpWNM, J8rRw5AVQOx, VACRwuMo64s);
		xyz_1 = new XYZ(qnyRw154Kkd, DnERw75CB75, nhXRwOuL9SD);
		return true;
	}

	private static double VbCiZnxFC2G(Document document_1, Element element_0, List<Element> list_3, MongDonFootingItem mongDonFootingItem_0, out double double_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		double_0 = double.NaN;
		double result = boundingBoxXYZ.Max.Z + (Math.Max(100.0, mongDonFootingItem_0.NeckHeightMm) + MongDonFootingItem.LRciDYLHXJm(mongDonFootingItem_0.GroundBeamSizeText, mongDonFootingItem_0.GroundBeamBelowGradeMm + mongDonFootingItem_0.GroundBeamAboveGradeMm)) / 304.8;
		try
		{
			List<BoundingBoxXYZ> list = (from c in list_3
				select c.get_BoundingBox((Autodesk.Revit.DB.View)null) into b
				where b != null
				select b).ToList();
			if (list.Count != 0)
			{
				double K71RwacI0Eg = 0.15;
				double PFURwgN1E1m = 1.5;
				double num = boundingBoxXYZ.Min.Z - 0.15;
				double num2 = boundingBoxXYZ.Max.Z + 7.2;
				IList<Element> list2 = new FilteredElementCollector(document_1).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements();
				List<(Element, double, double)> list3 = new List<(Element, double, double)>();
				foreach (Element item in list2)
				{
					BoundingBoxXYZ MnVRw4deWHC = item.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (MnVRw4deWHC != null && !(MnVRw4deWHC.Max.Z < num - PFURwgN1E1m) && !(MnVRw4deWHC.Min.Z > num2 + PFURwgN1E1m) && list.Any((BoundingBoxXYZ cb) => !(MnVRw4deWHC.Max.X <= cb.Min.X - PFURwgN1E1m) && MnVRw4deWHC.Min.X < cb.Max.X + PFURwgN1E1m && MnVRw4deWHC.Max.Y > cb.Min.Y - PFURwgN1E1m && MnVRw4deWHC.Min.Y < cb.Max.Y + PFURwgN1E1m) && wY3iZVdagg8(item, out var qN5RwkBQbNo, out var KHHRwoGp535) && qN5RwkBQbNo.Z >= num && qN5RwkBQbNo.Z <= num2 && list.Any((BoundingBoxXYZ cb) => !(KHHRwoGp535.X <= cb.Min.X - K71RwacI0Eg) && qN5RwkBQbNo.X < cb.Max.X + K71RwacI0Eg && KHHRwoGp535.Y > cb.Min.Y - K71RwacI0Eg && qN5RwkBQbNo.Y < cb.Max.Y + K71RwacI0Eg))
					{
						list3.Add((item, qN5RwkBQbNo.Z, KHHRwoGp535.Z));
					}
				}
				if (list3.Count != 0)
				{
					(Element, double, double) tuple = list3.OrderBy(((Element Beam, double SolidMinZ, double SolidMaxZ) x) => x.SolidMinZ).First();
					double_0 = tuple.Item2;
					return tuple.Item3;
				}
				return result;
			}
			return result;
		}
		catch
		{
			return result;
		}
	}

	private void bVUiZscecux(Document document_1, Element element_0, MongDonFootingItem mongDonFootingItem_0)
	{
		if (document_1 == null || element_0 == null || mongDonFootingItem_0 == null)
		{
			return;
		}
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		List<Element> list = VGYi3uPktFg(document_1, element_0);
		if (list.Count == 0)
		{
			aq6i3Y8JPPO($"Starter: khong tim thay cot tren mong {element_0.Id}");
			return;
		}
		RebarBarType rebarBarType = JJUi3zqnvYv(document_1, mongDonFootingItem_0.ColBarDia, 16.0);
		RebarBarType rebarBarType2 = JJUi3zqnvYv(document_1, mongDonFootingItem_0.ColStirrupDia, 6.0);
		if (rebarBarType != null && rebarBarType2 != null)
		{
			double barModelDiameter = rebarBarType.BarModelDiameter;
			double barModelDiameter2 = rebarBarType2.BarModelDiameter;
			double num = double.NaN;
			try
			{
				foreach (Rebar item5 in (from Rebar r in new FilteredElementCollector(document_1).OfClass(typeof(Rebar))
					where r.GetHostId() == element_0.Id && !xr5i3to9tZ9(r)
					select r).ToList())
				{
					try
					{
						IList<Curve> centerlineCurves = item5.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
						RebarBarType obj = document_1.GetElement(item5.GetTypeId()) as RebarBarType;
						double num2 = ((obj == null) ? 0.02 : (obj.BarModelDiameter * 0.5));
						foreach (Curve item6 in centerlineCurves)
						{
							XYZ endPoint = item6.GetEndPoint(0);
							XYZ endPoint2 = item6.GetEndPoint(1);
							if (Math.Abs(endPoint2.Z - endPoint.Z) < 0.01 && item6.Length > 0.5)
							{
								double num3 = Math.Max(endPoint.Z, endPoint2.Z) + num2;
								if (double.IsNaN(num) || num3 > num)
								{
									num = num3;
								}
							}
						}
					}
					catch
					{
					}
				}
				aq6i3Y8JPPO($"Starter: zMeshTop={((!double.IsNaN(num)) ? (num * 304.8) : double.NaN):F0}mm, footing Z=[{boundingBoxXYZ.Min.Z * 304.8:F0},{boundingBoxXYZ.Max.Z * 304.8:F0}]");
			}
			catch
			{
			}
			if (double.IsNaN(num) || num > boundingBoxXYZ.Max.Z || num < boundingBoxXYZ.Min.Z)
			{
				num = boundingBoxXYZ.Min.Z + (Math.Max(0.0, mongDonFootingItem_0.LeanConcreteThickMm) + Math.Max(25.0, mongDonFootingItem_0.CoverMm) + 30.0) / 304.8;
			}
			double num4 = VbCiZnxFC2G(document_1, element_0, list, mongDonFootingItem_0, out var double_);
			double num5 = Math.Max(200.0, Math.Round(Math.Max(15.0, mongDonFootingItem_0.ColLapFactorD) * mongDonFootingItem_0.ColBarDiameterMm)) / 304.8;
			double num6 = Math.Max(80.0, mongDonFootingItem_0.ColHookLengthMm) / 304.8;
			double num7 = 0.08202099737532809 + barModelDiameter2;
			double num8 = num + barModelDiameter * 0.5;
			int num9 = Math.Max(2, mongDonFootingItem_0.ColBarsCountB);
			int num10 = Math.Max(2, mongDonFootingItem_0.ColBarsCountH);
			double num11 = Math.Max(60.0, mongDonFootingItem_0.ColStirrupSpacing) / 304.8;
			{
				foreach (Element xBKRwpe4jul in list)
				{
					BoundingBoxXYZ boundingBoxXYZ2 = xBKRwpe4jul.get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ2 == null)
					{
						continue;
					}
					if (!new FilteredElementCollector(document_1).OfClass(typeof(Rebar)).Cast<Rebar>().Any((Rebar r) => r.GetHostId() == xBKRwpe4jul.Id && !xr5i3to9tZ9(r)))
					{
						double num12 = boundingBoxXYZ2.Min.X + num7;
						double num13 = boundingBoxXYZ2.Max.X - num7;
						double num14 = boundingBoxXYZ2.Min.Y + num7;
						double num15 = boundingBoxXYZ2.Max.Y - num7;
						if (num13 - num12 < 0.05 || !(num15 - num14 >= 0.05))
						{
							continue;
						}
						double num16 = (boundingBoxXYZ2.Min.X + boundingBoxXYZ2.Max.X) * 0.5;
						_ = boundingBoxXYZ2.Min.Y;
						_ = boundingBoxXYZ2.Max.Y;
						List<(XYZ, XYZ)> list2 = new List<(XYZ, XYZ)>();
						for (int num17 = 0; num17 < num9; num17++)
						{
							double x = ((num9 != 1) ? (num12 + (num13 - num12) * (double)num17 / (double)(num9 - 1)) : num16);
							XYZ item;
							if (num17 != 0)
							{
								item = ((num17 != num9 - 1) ? (-XYZ.BasisY) : XYZ.BasisX);
							}
							else
							{
								item = -XYZ.BasisX;
							}
							XYZ item2;
							if (num17 != 0)
							{
								item2 = ((num17 != num9 - 1) ? XYZ.BasisY : XYZ.BasisX);
							}
							else
							{
								item2 = -XYZ.BasisX;
							}
							list2.Add((new XYZ(x, num14, 0.0), item));
							list2.Add((new XYZ(x, num15, 0.0), item2));
						}
						for (int num18 = 1; num18 < num10 - 1; num18++)
						{
							double y = num14 + (num15 - num14) * (double)num18 / (double)(num10 - 1);
							list2.Add((new XYZ(num12, y, 0.0), -XYZ.BasisX));
							list2.Add((new XYZ(num13, y, 0.0), XYZ.BasisX));
						}
						int num19 = 0;
						foreach (var item7 in list2)
						{
							XYZ item3 = item7.Item1;
							XYZ item4 = item7.Item2;
							double z = num4 + num5 * ((!mongDonFootingItem_0.IsStaggeredColStarter || num19 % 2 != 1) ? 1.0 : 2.0);
							num19++;
							XYZ xYZ = new XYZ(item3.X, item3.Y, num8);
							XYZ endpoint = xYZ + item4 * num6;
							XYZ endpoint2 = new XYZ(item3.X, item3.Y, z);
							List<Curve> curves = new List<Curve>
							{
								Line.CreateBound(endpoint, xYZ),
								Line.CreateBound(xYZ, endpoint2)
							};
							XYZ norm = item4.CrossProduct(XYZ.BasisZ).Normalize();
							Rebar rebar = null;
							try
							{
								rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType, null, null, element_0, norm, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
							}
							catch (Exception ex)
							{
								aq6i3Y8JPPO("Starter host mong loi: " + ex.Message);
							}
							if (rebar == null)
							{
								try
								{
									rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.Standard, rebarBarType, null, null, xBKRwpe4jul, norm, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
								}
								catch (Exception ex2)
								{
									aq6i3Y8JPPO("Starter host cot loi: " + ex2.Message);
								}
							}
							if (rebar != null)
							{
								yI9iZUoVSqr(rebar, "Thép chờ cổ móng (HT_MongDon)", element_0);
							}
						}
						double double_2 = boundingBoxXYZ2.Min.X + 0.08202099737532809 + barModelDiameter2 * 0.5;
						double double_3 = boundingBoxXYZ2.Max.X - 0.08202099737532809 - barModelDiameter2 * 0.5;
						double double_4 = boundingBoxXYZ2.Min.Y + 0.08202099737532809 + barModelDiameter2 * 0.5;
						double double_5 = boundingBoxXYZ2.Max.Y - 0.08202099737532809 - barModelDiameter2 * 0.5;
						double num20 = num8 + 125.0 / 762.0;
						double num21 = Math.Max(num20 + 0.19685039370078738, (num8 + boundingBoxXYZ.Max.Z) * 0.5);
						double[] array = new double[2] { num20, num21 };
						foreach (double num23 in array)
						{
							if (!(num23 >= boundingBoxXYZ.Max.Z - 0.09842519685039369))
							{
								BhGiZHgLIHW(document_1, element_0, rebarBarType2, double_2, double_3, double_4, double_5, num23, 1, 0.0, element_0);
							}
						}
						double num24 = boundingBoxXYZ.Max.Z + 125.0 / 762.0;
						double num25 = (double.IsNaN(double_) ? num4 : double_) - 125.0 / 762.0;
						if (num25 > num24 + 0.01)
						{
							int val = (int)Math.Floor((num25 - num24) / num11 + 1E-06) + 1;
							BhGiZHgLIHW(document_1, xBKRwpe4jul, rebarBarType2, double_2, double_3, double_4, double_5, num24, Math.Max(1, val), num25 - num24, element_0, num11);
						}
						double num26 = Math.Max(boundingBoxXYZ.Max.Z, (!double.IsNaN(double_)) ? num4 : boundingBoxXYZ.Max.Z);
						double num27 = Math.Max(340.0, Math.Max(lsSiPIZD4js.BreakLineColumnOffset + 150.0, lsSiPIZD4js.ColumnSectionAACutOffsetMm + 120.0)) / 304.8;
						double num28 = num26 + 125.0 / 762.0;
						double num29 = Math.Min(boundingBoxXYZ2.Max.Z - 125.0 / 762.0, Math.Min(num26 + num27, num4 + num5 - 125.0 / 762.0));
						if (num29 > num28 + 0.02)
						{
							int val2 = (int)Math.Floor((num29 - num28) / num11 + 1E-06) + 1;
							BhGiZHgLIHW(document_1, xBKRwpe4jul, rebarBarType2, double_2, double_3, double_4, double_5, num28, Math.Max(1, val2), num29 - num28, element_0, num11);
						}
					}
					else
					{
						aq6i3Y8JPPO($"Starter: cot {xBKRwpe4jul.Id} da co thep nguoi dung -> bo qua");
					}
				}
				return;
			}
		}
		aq6i3Y8JPPO("Starter: khong tim thay RebarBarType");
	}

	private void BhGiZHgLIHW(Document document_1, Element element_0, RebarBarType rebarBarType_0, double double_0, double double_1, double double_2, double double_3, double double_4, int int_0, double double_5, Element element_1, double double_6 = 0.0)
	{
		try
		{
			XYZ xYZ = new XYZ(double_0, double_2, double_4);
			XYZ xYZ2 = new XYZ(double_1, double_2, double_4);
			XYZ xYZ3 = new XYZ(double_1, double_3, double_4);
			XYZ xYZ4 = new XYZ(double_0, double_3, double_4);
			List<Curve> curves = new List<Curve>
			{
				Line.CreateBound(xYZ, xYZ2),
				Line.CreateBound(xYZ2, xYZ3),
				Line.CreateBound(xYZ3, xYZ4),
				Line.CreateBound(xYZ4, xYZ)
			};
			Rebar rebar = RebarApiCompat.CreateFromCurves(document_1, RebarStyle.StirrupTie, rebarBarType_0, null, null, element_0, XYZ.BasisZ, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
			if (rebar == null)
			{
				return;
			}
			if (int_0 > 1 && double_5 > 0.01)
			{
				try
				{
					if (double_6 <= 0.01)
					{
						rebar.GetShapeDrivenAccessor().SetLayoutAsFixedNumber(int_0, double_5, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
					else
					{
						rebar.GetShapeDrivenAccessor().SetLayoutAsMaximumSpacing(double_6, double_5, barsOnNormalSide: true, includeFirstBar: true, includeLastBar: true);
					}
				}
				catch (Exception ex)
				{
					aq6i3Y8JPPO("Tie layout loi: " + ex.Message);
				}
			}
			aq6i3Y8JPPO($"Tie OK id={rebar.Id} host={element_0.Id} n={int_0} z={double_4 * 304.8:F0}");
			yI9iZUoVSqr(rebar, "Đai cổ cột (HT_MongDon)", element_1);
		}
		catch (Exception ex2)
		{
			aq6i3Y8JPPO($"Tie loi (host {element_0?.Id}): {ex2.Message}");
		}
	}

	private static void yI9iZUoVSqr(Element element_0, string string_5, Element element_1)
	{
		try
		{
			element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_5);
		}
		catch
		{
		}
		try
		{
			string value = element_1?.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
			if (!string.IsNullOrEmpty(value) && parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(value);
			}
		}
		catch
		{
		}
	}

	private static (double, double, double, double) k5ciZL32nhR(Autodesk.Revit.DB.View view_0)
	{
		XYZ origin = view_0.Origin;
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		BoundingBoxXYZ cropBox = view_0.CropBox;
		Transform transform = cropBox.Transform ?? Transform.Identity;
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double[] array = new double[2]
		{
			cropBox.Min.X,
			cropBox.Max.X
		};
		foreach (double x in array)
		{
			double[] array2 = new double[2]
			{
				cropBox.Min.Y,
				cropBox.Max.Y
			};
			foreach (double y in array2)
			{
				XYZ xYZ = transform.OfPoint(new XYZ(x, y, cropBox.Min.Z));
				double val = (xYZ - origin).DotProduct(rightDirection);
				double val2 = (xYZ - origin).DotProduct(upDirection);
				num = Math.Min(num, val);
				num2 = Math.Max(num2, val);
				num3 = Math.Min(num3, val2);
				num4 = Math.Max(num4, val2);
			}
		}
		return (num, num2, num3, num4);
	}

	private static (double, double, double, double) TUYiZCovbOD(Autodesk.Revit.DB.View view_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		XYZ origin = view_0.Origin;
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double[] array = new double[2]
		{
			boundingBoxXYZ_0.Min.X,
			boundingBoxXYZ_0.Max.X
		};
		foreach (double x in array)
		{
			double[] array2 = new double[2]
			{
				boundingBoxXYZ_0.Min.Y,
				boundingBoxXYZ_0.Max.Y
			};
			foreach (double y in array2)
			{
				double[] array3 = new double[2]
				{
					boundingBoxXYZ_0.Min.Z,
					boundingBoxXYZ_0.Max.Z
				};
				foreach (double z in array3)
				{
					XYZ xYZ = new XYZ(x, y, z);
					double val = (xYZ - origin).DotProduct(rightDirection);
					double val2 = (xYZ - origin).DotProduct(upDirection);
					num = Math.Min(num, val);
					num2 = Math.Max(num2, val);
					num3 = Math.Min(num3, val2);
					num4 = Math.Max(num4, val2);
				}
			}
		}
		return (num, num2, num3, num4);
	}

	private static (double, double, double) gcviZiUJqaw(Document document_1, object object_3)
	{
		XYZ origin = ((Autodesk.Revit.DB.View)object_3).Origin;
		XYZ rightDirection = ((Autodesk.Revit.DB.View)object_3).RightDirection;
		XYZ upDirection = ((Autodesk.Revit.DB.View)object_3).UpDirection;
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		foreach (Dimension item in new FilteredElementCollector(document_1, ((Element)object_3).Id).OfClass(typeof(Dimension)).Cast<Dimension>())
		{
			try
			{
				if (item is SpotDimension || !(item.Curve is Line line))
				{
					continue;
				}
				XYZ xYZ = line.Direction.Normalize();
				XYZ origin2 = line.Origin;
				double val = (origin2 - origin).DotProduct(rightDirection);
				double val2 = (origin2 - origin).DotProduct(upDirection);
				if (Math.Abs(xYZ.DotProduct(rightDirection)) <= 0.9)
				{
					if (!(Math.Abs(xYZ.DotProduct(upDirection)) <= 0.9))
					{
						num2 = Math.Max(num2, val);
						num3 = Math.Min(num3, val);
					}
				}
				else
				{
					num = Math.Min(num, val2);
				}
			}
			catch
			{
			}
		}
		return (num, num2, num3);
	}

	private static void og7iZe06NYo(Document document_1, object object_3, double double_0, double double_1, double double_2, double double_3, bool bool_5, bool bool_6)
	{
		XYZ origin = ((Autodesk.Revit.DB.View)object_3).Origin;
		XYZ rightDirection = ((Autodesk.Revit.DB.View)object_3).RightDirection;
		XYZ upDirection = ((Autodesk.Revit.DB.View)object_3).UpDirection;
		foreach (Grid item in new FilteredElementCollector(document_1, ((Element)object_3).Id).OfClass(typeof(Grid)).Cast<Grid>().ToList())
		{
			try
			{
				IList<Curve> curvesInView = item.GetCurvesInView(DatumExtentType.ViewSpecific, (Autodesk.Revit.DB.View)object_3);
				if (curvesInView == null || curvesInView.Count == 0 || !(curvesInView[0] is Line line))
				{
					continue;
				}
				XYZ endPoint = line.GetEndPoint(0);
				XYZ xYZ = line.Direction.Normalize();
				double num = xYZ.DotProduct(rightDirection);
				double num2 = xYZ.DotProduct(upDirection);
				double num3 = (endPoint - origin).DotProduct(rightDirection);
				double num4 = (endPoint - origin).DotProduct(upDirection);
				bool flag;
				if (!(Math.Abs((flag = Math.Abs(num2) >= Math.Abs(num)) ? num2 : num) >= 1E-06))
				{
					continue;
				}
				double num5 = (flag ? ((double_2 - num4) / num2) : ((double_0 - num3) / num));
				double num6 = (flag ? ((double_3 - num4) / num2) : ((double_1 - num3) / num));
				if (!(num5 <= num6))
				{
					double num7 = num5;
					num5 = num6;
					num6 = num7;
				}
				XYZ xYZ2 = endPoint + xYZ * num5;
				XYZ xYZ3 = endPoint + xYZ * num6;
				if (xYZ2.DistanceTo(xYZ3) >= 0.05)
				{
					item.SetDatumExtentType(DatumEnds.End0, (Autodesk.Revit.DB.View)object_3, DatumExtentType.ViewSpecific);
					item.SetDatumExtentType(DatumEnds.End1, (Autodesk.Revit.DB.View)object_3, DatumExtentType.ViewSpecific);
					item.SetCurveInView(DatumExtentType.ViewSpecific, (Autodesk.Revit.DB.View)object_3, Line.CreateBound(xYZ2, xYZ3));
					double num8 = (xYZ2 - origin).DotProduct(rightDirection);
					double num9 = (xYZ2 - origin).DotProduct(upDirection);
					double num10 = (xYZ3 - origin).DotProduct(rightDirection);
					double num11 = (xYZ3 - origin).DotProduct(upDirection);
					DatumEnds datumEnds = ((!flag) ? ((num8 > num10 != bool_6) ? DatumEnds.End1 : DatumEnds.End0) : ((num9 < num11 != bool_5) ? DatumEnds.End1 : DatumEnds.End0));
					DatumEnds datumEnd = ((datumEnds == DatumEnds.End0) ? DatumEnds.End1 : DatumEnds.End0);
					try
					{
						item.ShowBubbleInView(datumEnds, (Autodesk.Revit.DB.View)object_3);
					}
					catch
					{
					}
					try
					{
						item.HideBubbleInView(datumEnd, (Autodesk.Revit.DB.View)object_3);
					}
					catch
					{
					}
				}
			}
			catch (Exception ex)
			{
				aq6i3Y8JPPO($"TrimGrid {item.Id} loi: {ex.Message}");
			}
		}
	}

	private static void gq6iZlEZj0g(Document document_1, object object_3, ICollection<string> icollection_0, bool bool_5)
	{
		List<ElementId> list = new List<ElementId>();
		try
		{
			foreach (Element item in new FilteredElementCollector(document_1, ((Element)object_3).Id).OfCategory(BuiltInCategory.OST_Viewers).WhereElementIsNotElementType())
			{
				string text = item.get_Parameter(BuiltInParameter.VIEW_NAME)?.AsString();
				string text2 = (string.IsNullOrEmpty(text) ? (item.Name ?? "") : text);
				bool flag = icollection_0?.Contains(text2) ?? false;
				aq6i3Y8JPPO($"  Viewer in '{((Element)object_3).Name}': id={item.Id} name='{text2}' pName='{text}' eName='{item.Name}' keep={flag}");
				if (!flag && item.CanBeHidden((Autodesk.Revit.DB.View)object_3))
				{
					list.Add(item.Id);
				}
			}
		}
		catch (Exception ex)
		{
			aq6i3Y8JPPO("HideMarkers loi: " + ex.Message);
		}
		if (bool_5)
		{
			try
			{
				foreach (Element item2 in new FilteredElementCollector(document_1, ((Element)object_3).Id).OfClass(typeof(Level)))
				{
					if (item2.CanBeHidden((Autodesk.Revit.DB.View)object_3))
					{
						list.Add(item2.Id);
					}
				}
			}
			catch
			{
			}
		}
		gj3iZMIf66q(document_1, object_3);
		if (list.Count > 0)
		{
			try
			{
				((Autodesk.Revit.DB.View)object_3).HideElements((ICollection<ElementId>)list);
			}
			catch (Exception ex2)
			{
				aq6i3Y8JPPO("HideElements loi: " + ex2.Message);
			}
		}
	}

	internal static void gj3iZMIf66q(Document document_1, object object_3)
	{
		if (document_1 == null || object_3 == null)
		{
			return;
		}
		try
		{
			List<ElementId> list = new List<ElementId>();
			foreach (Element item in new FilteredElementCollector(document_1, ((Element)object_3).Id).OfClass(typeof(Rebar)))
			{
				if (!(item is Rebar rebar))
				{
					continue;
				}
				ElementId hostId = rebar.GetHostId();
				if (!(hostId == null) && !(hostId == ElementId.InvalidElementId))
				{
					Element element = document_1.GetElement(hostId);
					if (element?.Category != null && element.Category.Id.bqynAg4Pog4() == -2001320L && rebar.CanBeHidden((Autodesk.Revit.DB.View)object_3))
					{
						list.Add(rebar.Id);
					}
				}
			}
			if (list.Count > 0)
			{
				((Autodesk.Revit.DB.View)object_3).HideElements((ICollection<ElementId>)list);
			}
		}
		catch (Exception ex)
		{
			aq6i3Y8JPPO("HideFramingRebarsInView loi: " + ex.Message);
		}
	}

	private void PEeiZ997kBw(Document document_1, Autodesk.Revit.DB.View view_0, Element element_0, MongDonFootingItem mongDonFootingItem_0, bool bool_5, ICollection<string> icollection_0)
	{
		if (document_1 == null || view_0 == null || element_0 == null)
		{
			return;
		}
		try
		{
			document_1.Regenerate();
			gq6iZlEZj0g(document_1, view_0, icollection_0, !bool_5);
			BoundingBoxXYZ boundingBoxXYZ_ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			(double, double, double, double) tuple = TUYiZCovbOD(view_0, boundingBoxXYZ_);
			(double, double, double, double) tuple2 = k5ciZL32nhR(view_0);
			(double, double, double) tuple3 = gcviZiUJqaw(document_1, view_0);
			double num = Math.Max(0.0, mongDonFootingItem_0?.LeanConcreteOffsetMm ?? 100.0) / 304.8;
			double num2 = 1.2467191601049867;
			if (!bool_5)
			{
				double item = tuple2.Item3;
				double num3;
				if (!(tuple3.Item1 >= double.MaxValue))
				{
					(num3, _, _) = tuple3;
				}
				else
				{
					num3 = tuple.Item3;
				}
				double double_ = Math.Min(item, num3 - num2);
				double item2 = tuple2.Item4;
				og7iZe06NYo(document_1, view_0, tuple2.Item1, tuple2.Item2, double_, item2, bool_5: true, bool_6: true);
				return;
			}
			double val = tuple.Item3 - num;
			double val2;
			if (!(tuple3.Item1 >= double.MaxValue))
			{
				(val2, _, _) = tuple3;
			}
			else
			{
				val2 = tuple.Item3;
			}
			double double_2 = Math.Min(val, val2) - num2;
			double double_3 = Math.Max(tuple.Item2 + num, (tuple3.Item2 <= double.MinValue) ? tuple.Item2 : tuple3.Item2) + num2;
			double double_4 = tuple.Item1 - num - 625.0 / 762.0;
			double double_5 = tuple.Item4 + num + 625.0 / 762.0;
			og7iZe06NYo(document_1, view_0, double_4, double_3, double_2, double_5, bool_5: true, bool_6: true);
		}
		catch (Exception ex)
		{
			aq6i3Y8JPPO("FinalizeView " + view_0?.Name + " loi: " + ex.Message);
		}
	}

	private static void adHiZxHVH8J(Element element_0, string string_5)
	{
		if (element_0 == null || string.IsNullOrWhiteSpace(string_5))
		{
			return;
		}
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.VIEW_DESCRIPTION);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(string_5);
			}
		}
		catch
		{
		}
	}

	private static void syTiZmIcTF8(object object_3, object object_4, List<(Viewport, string)> list_3)
	{
		int num = 0;
		foreach (var item in list_3)
		{
			if (item.Item1 != null)
			{
				try
				{
					((Element)item.Item1).get_Parameter(BuiltInParameter.VIEWPORT_DETAIL_NUMBER)?.Set($"__tmp{num++}_{Guid.NewGuid():N}".Substring(0, 14));
				}
				catch
				{
				}
			}
		}
		foreach (var item2 in list_3)
		{
			if (item2.Item1 != null && !string.IsNullOrWhiteSpace(item2.Item2))
			{
				try
				{
					((Element)item2.Item1).get_Parameter(BuiltInParameter.VIEWPORT_DETAIL_NUMBER)?.Set(item2.Item2);
				}
				catch (Exception ex)
				{
					aq6i3Y8JPPO("DetailNumber '" + item2.Item2 + "' loi: " + ex.Message);
				}
			}
		}
	}

	private void YdliZjgmnOX(Document document_1, ViewSection viewSection_0, Element element_0, MongDonFootingItem mongDonFootingItem_0, double double_0, double double_1, TextNoteType textNoteType_0)
	{
		if (textNoteType_0 == null)
		{
			return;
		}
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			XYZ Mq3Rwt3e72u = viewSection_0.Origin;
			XYZ R = viewSection_0.RightDirection;
			XYZ U = viewSection_0.UpDirection;
			double num = Math.Max(50.0, mongDonFootingItem_0.LeanConcreteThickMm) / 304.8;
			double z = ((!((boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8 >= mongDonFootingItem_0.TotalFootingH + 0.5 * Math.Max(50.0, mongDonFootingItem_0.LeanConcreteThickMm) - 5.0)) ? (boundingBoxXYZ.Min.Z - num * 0.5) : (boundingBoxXYZ.Min.Z + num * 0.5));
			double num2 = (new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, z) - Mq3Rwt3e72u).DotProduct(U);
			XYZ end = jPJiPGsugIv(double_0 + double_1 * 0.5, num2);
			XYZ position = jPJiPGsugIv(double_0 + double_1 + 0.9842519685039369, num2 - 0.19685039370078738);
			TextNote textNote = TextNote.Create(document_1, viewSection_0.Id, position, "BÊ TÔNG LÓT", textNoteType_0.Id);
			try
			{
				textNote.AddLeader(TextNoteLeaderTypes.TNLT_STRAIGHT_L).End = end;
			}
			catch
			{
			}
			XYZ jPJiPGsugIv(double num3, double num4)
			{
				return Mq3Rwt3e72u + R * num3 + U * num4;
			}
		}
		catch (Exception ex)
		{
			aq6i3Y8JPPO("BTL note loi: " + ex.Message);
		}
	}

	internal static void OwKiZN0bcrZ(Document document_1, object object_3, Element element_0, MongDonFootingItem mongDonFootingItem_0, double double_0, double double_1, double double_2)
	{
		if (document_1 == null || object_3 == null || element_0 == null || mongDonFootingItem_0 == null)
		{
			return;
		}
		try
		{
			_003C_003Ec__DisplayClass668_0 CS_0024_003C_003E8__locals13 = new _003C_003Ec__DisplayClass668_0();
			CS_0024_003C_003E8__locals13.nheRQnI2hDg = MongDonCadExporter.Vl5iBGDxwXL(document_1);
			if (CS_0024_003C_003E8__locals13.nheRQnI2hDg == null)
			{
				return;
			}
			List<ElementId> list = (from FilledRegion r in new FilteredElementCollector(document_1, ((Element)object_3).Id).OfClass(typeof(FilledRegion))
				where r.GetTypeId() == CS_0024_003C_003E8__locals13.nheRQnI2hDg.Id
				select r.Id).ToList();
			if (list.Count > 0)
			{
				try
				{
					document_1.Delete(list);
				}
				catch
				{
				}
			}
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			if (boundingBoxXYZ == null)
			{
				return;
			}
			double num = Math.Max(50.0, mongDonFootingItem_0.LeanConcreteThickMm) / 304.8;
			double num2 = ((!((boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8 >= mongDonFootingItem_0.TotalFootingH + 0.5 * Math.Max(50.0, mongDonFootingItem_0.LeanConcreteThickMm) - 5.0)) ? (boundingBoxXYZ.Min.Z - num) : boundingBoxXYZ.Min.Z);
			double num3 = num2 + num;
			CS_0024_003C_003E8__locals13.UvIRQslxAZJ = ((Autodesk.Revit.DB.View)object_3).Origin;
			CS_0024_003C_003E8__locals13.R = ((Autodesk.Revit.DB.View)object_3).RightDirection;
			CS_0024_003C_003E8__locals13.U = ((Autodesk.Revit.DB.View)object_3).UpDirection;
			double num4 = num2 - CS_0024_003C_003E8__locals13.UvIRQslxAZJ.Z;
			double num5 = num3 - CS_0024_003C_003E8__locals13.UvIRQslxAZJ.Z;
			double num6 = double_0 - double_2;
			double num7 = double_1 + double_2;
			if (!(num7 - num6 >= 0.05) || !(num5 - num4 >= 0.02))
			{
				return;
			}
			XYZ[] array = new XYZ[4]
			{
				CS_0024_003C_003E8__locals13.EPdRQVRchnZ(num6, num4),
				CS_0024_003C_003E8__locals13.EPdRQVRchnZ(num7, num4),
				CS_0024_003C_003E8__locals13.EPdRQVRchnZ(num7, num5),
				CS_0024_003C_003E8__locals13.EPdRQVRchnZ(num6, num5)
			};
			CurveLoop curveLoop = new CurveLoop();
			for (int num8 = 0; num8 < 4; num8++)
			{
				curveLoop.Append(Line.CreateBound(array[num8], array[(num8 + 1) % 4]));
			}
			FilledRegion filledRegion = FilledRegion.Create(document_1, CS_0024_003C_003E8__locals13.nheRQnI2hDg.Id, ((Element)object_3).Id, new List<CurveLoop> { curveLoop });
			if (filledRegion == null)
			{
				return;
			}
			try
			{
				GraphicsStyle graphicsStyle = Category.GetCategory(document_1, BuiltInCategory.OST_InvisibleLines)?.GetGraphicsStyle(GraphicsStyleType.Projection);
				if (graphicsStyle != null)
				{
					filledRegion.SetLineStyleId(graphicsStyle.Id);
				}
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			aq6i3Y8JPPO("Section BTL Hatch loi: " + ex.Message);
		}
	}

	internal void w9liZcty2Kt(Document document_1, Autodesk.Revit.DB.View view_0, bool bool_5)
	{
		if (document_1 == null || view_0 == null || !view_0.IsValidObject)
		{
			return;
		}
		try
		{
			ElementId elementId = MongDonCadExporter.Pf3iBBfbW3p(document_1);
			ElementId elementId2 = MongDonCadExporter.MW9iBv7JWGt(document_1);
			if ((!(view_0 is ViewPlan) || lsSiPIZD4js.ShowPlanColumnHatch) && elementId != ElementId.InvalidElementId)
			{
				OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
				overrideGraphicSettings.SetCutForegroundPatternId(elementId);
				overrideGraphicSettings.SetCutForegroundPatternColor(bool_5 ? new Color(135, 135, 135) : new Color(175, 175, 175));
				overrideGraphicSettings.SetCutForegroundPatternVisible(fillPatternVisible: true);
				try
				{
					view_0.SetCategoryOverrides(new ElementId(BuiltInCategory.OST_StructuralColumns), overrideGraphicSettings);
				}
				catch
				{
				}
			}
			if (elementId != ElementId.InvalidElementId)
			{
				OverrideGraphicSettings overrideGraphicSettings2 = new OverrideGraphicSettings();
				overrideGraphicSettings2.SetCutForegroundPatternId(elementId);
				overrideGraphicSettings2.SetCutForegroundPatternColor(new Color(150, 150, 150));
				overrideGraphicSettings2.SetCutForegroundPatternVisible(fillPatternVisible: true);
				try
				{
					view_0.SetCategoryOverrides(new ElementId(BuiltInCategory.OST_StructuralFraming), overrideGraphicSettings2);
				}
				catch
				{
				}
			}
			if (!bool_5 && elementId2 != ElementId.InvalidElementId)
			{
				OverrideGraphicSettings overrideGraphicSettings3 = new OverrideGraphicSettings();
				overrideGraphicSettings3.SetCutForegroundPatternId(elementId2);
				overrideGraphicSettings3.SetCutForegroundPatternColor(new Color(185, 185, 185));
				overrideGraphicSettings3.SetCutForegroundPatternVisible(fillPatternVisible: true);
				try
				{
					view_0.SetCategoryOverrides(new ElementId(BuiltInCategory.OST_StructuralFoundation), overrideGraphicSettings3);
					return;
				}
				catch
				{
					return;
				}
			}
		}
		catch (Exception ex)
		{
			aq6i3Y8JPPO("ApplyCutHatch loi: " + ex.Message);
		}
	}

	private static List<(PlanarFace, Transform)> kBViZTRLkda(Element element_0, Autodesk.Revit.DB.View view_0)
	{
		List<(PlanarFace, Transform)> tuORQHjnSh7 = new List<(PlanarFace, Transform)>();
		try
		{
			Options options = new Options
			{
				ComputeReferences = true,
				View = view_0,
				IncludeNonVisibleObjects = false
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement == null)
			{
				return tuORQHjnSh7;
			}
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid object_))
				{
					if (!(item is GeometryInstance geometryInstance))
					{
						continue;
					}
					foreach (GeometryObject item2 in geometryInstance.GetSymbolGeometry())
					{
						if (item2 is Solid object_2)
						{
							jn3iPhrWhgJ(object_2, geometryInstance.Transform);
						}
					}
				}
				else
				{
					jn3iPhrWhgJ(object_, null);
				}
			}
		}
		catch
		{
		}
		return tuORQHjnSh7;
		void jn3iPhrWhgJ(object obj2, Transform transform_0)
		{
			if (!((GeometryObject)obj2 == null) && ((Solid)obj2).Volume > 0.0)
			{
				foreach (Face face in ((Solid)obj2).Faces)
				{
					if (face is PlanarFace { Reference: not null } planarFace && Math.Abs(((transform_0 == null) ? planarFace.FaceNormal : transform_0.OfVector(planarFace.FaceNormal)).Z) > 0.99)
					{
						tuORQHjnSh7.Add((planarFace, transform_0));
					}
				}
			}
		}
	}

	private static double XxYiZ3T6bEU(PlanarFace planarFace_0, Transform transform_0)
	{
		return ((transform_0 != null) ? transform_0.OfPoint(planarFace_0.Origin) : planarFace_0.Origin).Z;
	}

	private static double gVeiZZjFpyp(PlanarFace planarFace_0, Transform transform_0)
	{
		return ((transform_0 == null) ? planarFace_0.FaceNormal : transform_0.OfVector(planarFace_0.FaceNormal)).Z;
	}

	private static List<(double, Reference, PlanarFace, Transform)> JA1iZPhxRO4(List<(PlanarFace, Transform)> list_3)
	{
		List<(double, Reference, PlanarFace, Transform)> list = new List<(double, Reference, PlanarFace, Transform)>();
		foreach (var item in list_3.OrderBy(((PlanarFace f, Transform t) q) => XxYiZ3T6bEU(q.f, q.t)))
		{
			double QekRQL7D2ps = XxYiZ3T6bEU(item.Item1, item.Item2);
			if (!list.Any(((double z, Reference r, PlanarFace f, Transform t) r) => Math.Abs(r.z - QekRQL7D2ps) < 0.02))
			{
				list.Add((QekRQL7D2ps, item.Item1.Reference, item.Item1, item.Item2));
			}
		}
		return list;
	}

	private static string xmRiZRY6094(Document document_1, double double_0)
	{
		double num = 0.0;
		try
		{
			num = BasePoint.GetProjectBasePoint(document_1)?.Position.Z ?? 0.0;
		}
		catch
		{
		}
		double num2 = Math.Round((double_0 - num) * 0.3048, 3);
		if (Math.Abs(num2) >= 0.0005)
		{
			return ((num2 <= 0.0) ? "" : "+") + num2.ToString("0.000", CultureInfo.InvariantCulture);
		}
		return "±0.000";
	}

	private static double Nn4iZJHAR4m(MongDonFootingItem mongDonFootingItem_0, McnMongDonSettings mcnMongDonSettings_1)
	{
		string string_ = (string.IsNullOrWhiteSpace(mongDonFootingItem_0.ElevationZeroText) ? mcnMongDonSettings_1.ElevationZeroText : mongDonFootingItem_0.ElevationZeroText);
		string string_2 = (string.IsNullOrWhiteSpace(mongDonFootingItem_0.ElevationGroundText) ? mcnMongDonSettings_1.ElevationGroundText : mongDonFootingItem_0.ElevationGroundText);
		if (MongDonFootingItem.Im7iDANR5sN(string_, out var double_) && MongDonFootingItem.Im7iDANR5sN(string_2, out var double_2))
		{
			double num = Math.Round((double_ - double_2) * 1000.0);
			if (num >= 0.0 && num <= 3000.0)
			{
				return num;
			}
		}
		return Math.Max(0.0, mongDonFootingItem_0.GroundBeamAboveGradeMm);
	}

	private double nTdiZDkDYS8(Document document_1, MongDonFootingItem mongDonFootingItem_0, double double_0)
	{
		if (MongDonFootingItem.Im7iDANR5sN((!string.IsNullOrWhiteSpace(mongDonFootingItem_0.ElevationGroundText)) ? mongDonFootingItem_0.ElevationGroundText : lsSiPIZD4js.ElevationGroundText, out var double_1))
		{
			double num = 0.0;
			try
			{
				num = BasePoint.GetProjectBasePoint(document_1)?.Position.Z ?? 0.0;
			}
			catch
			{
			}
			double num2 = num + double_1 / 0.3048;
			if (Math.Abs(num2 - double_0) < 9.84251968503937)
			{
				return num2;
			}
		}
		return double_0 - Nn4iZJHAR4m(mongDonFootingItem_0, lsSiPIZD4js) / 304.8;
	}

	private Element RFAiZbC0QLG(Document document_1, Autodesk.Revit.DB.View view_0, double double_0)
	{
		return new FilteredElementCollector(document_1, view_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements()
			.FirstOrDefault((Element b) =>
			{
				if (wY3iZVdagg8(b, out var _, out var xyz_2))
				{
					return Math.Abs(xyz_2.Z - double_0) < 0.02;
				}
				BoundingBoxXYZ boundingBoxXYZ = b.get_BoundingBox((Autodesk.Revit.DB.View)null);
				return boundingBoxXYZ != null && Math.Abs(boundingBoxXYZ.Max.Z - double_0) < 0.02;
			});
	}

	private SpotDimensionType exFiZvbtHHQ(Document document_1)
	{
		List<SpotDimensionType> source = (from SpotDimensionType t in new FilteredElementCollector(document_1).OfClass(typeof(SpotDimensionType))
			where t.StyleType == DimensionStyleType.SpotElevation
			select t).ToList();
		return source.FirstOrDefault((SpotDimensionType spotDimensionType_0) => spotDimensionType_0.Name == lsSiPIZD4js.SelectedSpotElevationTypeName) ?? source.FirstOrDefault();
	}

	private static bool rm7iZBfuM2V(Document document_1, Autodesk.Revit.DB.View view_0, Face face_0, Transform transform_0, double double_0, double double_1, Element element_0)
	{
		try
		{
			XYZ BbGRQjo82p3 = view_0.Origin;
			XYZ R = view_0.RightDirection;
			XYZ upDirection = view_0.UpDirection;
			XYZ N = view_0.ViewDirection;
			List<XYZ> list = face_0.Triangulate().Vertices.Select((XYZ p) => (transform_0 != null) ? transform_0.OfPoint(p) : p).ToList();
			if (list.Count != 0)
			{
				double z = list[0].Z;
				double num = list.Min((XYZ p) => (p - BbGRQjo82p3).DotProduct(R));
				double num2 = list.Max((XYZ p) => (p - BbGRQjo82p3).DotProduct(R));
				double num3 = list.Min((XYZ p) => (p - BbGRQjo82p3).DotProduct(N));
				double num4 = list.Max((XYZ p) => (p - BbGRQjo82p3).DotProduct(N));
				double num5 = Math.Min(0.03, (num2 - num) * 0.25);
				double num6 = Math.Min(0.03, (num4 - num3) * 0.25);
				double num7 = Math.Max(num + num5, Math.Min(num2 - num5, double_1));
				double num8 = Math.Max(num3 + num6, Math.Min(num4 - num6, 0.0));
				double num9 = z - BbGRQjo82p3.Z;
				XYZ xYZ = BbGRQjo82p3 + R * num7 + upDirection * num9 + N * num8;
				XYZ bend = BbGRQjo82p3 + R * (double_0 - 0.35) + upDirection * num9 + N * num8;
				XYZ end = BbGRQjo82p3 + R * double_0 + upDirection * num9 + N * num8;
				SpotDimension spotDimension = document_1.Create.NewSpotElevation(view_0, face_0.Reference, xYZ, bend, end, xYZ, hasLeader: true);
				if (spotDimension != null && element_0 != null)
				{
					spotDimension.ChangeTypeId(element_0.Id);
				}
				return spotDimension != null;
			}
			return false;
		}
		catch (Exception ex)
		{
			aq6i3Y8JPPO("Spot tren mat loi: " + ex.Message);
			return false;
		}
	}

	private static bool rBUiZGtTCSI(Document document_1, Autodesk.Revit.DB.View view_0, Element element_0, double double_0, double double_1, double double_2, Element element_1)
	{
		XYZ PucRQcve3e5 = view_0.Origin;
		XYZ R = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		XYZ N = view_0.ViewDirection;
		List<(Reference, XYZ, double)> PDGRQ399gKg = new List<(Reference, XYZ, double)>();
		try
		{
			foreach (GeometryObject item in element_0.get_Geometry(new Options
			{
				ComputeReferences = true,
				View = view_0
			}))
			{
				if (!(item is Solid object_))
				{
					if (!(item is GeometryInstance geometryInstance))
					{
						continue;
					}
					foreach (GeometryObject item2 in geometryInstance.GetSymbolGeometry())
					{
						if (item2 is Solid object_2)
						{
							SWniPQaTXNt(object_2, geometryInstance.Transform);
						}
					}
				}
				else
				{
					SWniPQaTXNt(object_, null);
				}
			}
		}
		catch (Exception ex)
		{
			aq6i3Y8JPPO("Spot edges geo loi: " + ex.Message);
		}
		foreach (var item3 in PDGRQ399gKg.OrderBy(((Reference r, XYZ p, double score) c) => c.score).Take(4))
		{
			try
			{
				double num = (item3.Item2 - PucRQcve3e5).DotProduct(upDirection);
				double num2 = (item3.Item2 - PucRQcve3e5).DotProduct(N);
				XYZ bend = PucRQcve3e5 + R * (double_1 - 0.35) + upDirection * num + N * num2;
				XYZ end = PucRQcve3e5 + R * double_1 + upDirection * num + N * num2;
				SpotDimension spotDimension = document_1.Create.NewSpotElevation(view_0, item3.Item1, item3.Item2, bend, end, item3.Item2, hasLeader: true);
				if (spotDimension == null)
				{
					continue;
				}
				if (element_1 != null)
				{
					try
					{
						spotDimension.ChangeTypeId(element_1.Id);
					}
					catch
					{
					}
				}
				return true;
			}
			catch (Exception ex2)
			{
				aq6i3Y8JPPO($"Spot edge (z={double_0 * 304.8:F0}) loi: {ex2.GetType().Name}: {ex2.Message}");
			}
		}
		return false;
		void SWniPQaTXNt(object obj2, Transform transform_0)
		{
			if ((GeometryObject)obj2 == null || ((Solid)obj2).Volume <= 0.0)
			{
				return;
			}
			foreach (Edge edge in ((Solid)obj2).Edges)
			{
				if (edge.Reference != null && edge.AsCurve() is Line line)
				{
					XYZ xYZ = line.GetEndPoint(0);
					XYZ xYZ2 = line.GetEndPoint(1);
					if (transform_0 != null)
					{
						xYZ = transform_0.OfPoint(xYZ);
						xYZ2 = transform_0.OfPoint(xYZ2);
					}
					if (!(Math.Abs(xYZ.Z - double_0) > 0.005) && !(Math.Abs(xYZ2.Z - double_0) > 0.005))
					{
						double num3 = (xYZ - PucRQcve3e5).DotProduct(R);
						double num4 = (xYZ2 - PucRQcve3e5).DotProduct(R);
						double num5 = (xYZ - PucRQcve3e5).DotProduct(N);
						double num6 = (xYZ2 - PucRQcve3e5).DotProduct(N);
						double num7 = ((Math.Abs(num4 - num3) <= 1E-06) ? 0.5 : Math.Max(0.05, Math.Min(0.95, (double_2 - num3) / (num4 - num3))));
						XYZ xYZ3 = xYZ + (xYZ2 - xYZ) * num7;
						double value = num5 + (num6 - num5) * num7;
						PDGRQ399gKg.Add((edge.Reference, xYZ3, Math.Abs(value) + Math.Abs((xYZ3 - PucRQcve3e5).DotProduct(R) - double_2) * 0.1));
					}
				}
			}
		}
	}

	private void pkFiZhPwIX8(Document document_1, ViewSection viewSection_0, Element element_0, MongDonFootingItem mongDonFootingItem_0, double double_0, double double_1, double double_2, TextNoteType textNoteType_0, GraphicsStyle graphicsStyle_0)
	{
		_003C_003Ec__DisplayClass681_0 CS_0024_003C_003E8__locals76 = new _003C_003Ec__DisplayClass681_0();
		CS_0024_003C_003E8__locals76.BXaRQGsLD18 = viewSection_0;
		CS_0024_003C_003E8__locals76.yj1RQhhrpFT = document_1;
		CS_0024_003C_003E8__locals76.i98RQQ2RGpZ = graphicsStyle_0;
		CS_0024_003C_003E8__locals76.fQjRQ6vvJEc = this;
		CS_0024_003C_003E8__locals76.KalRQBBESX8 = CS_0024_003C_003E8__locals76.BXaRQGsLD18.Origin;
		CS_0024_003C_003E8__locals76.R = CS_0024_003C_003E8__locals76.BXaRQGsLD18.RightDirection;
		CS_0024_003C_003E8__locals76.U = CS_0024_003C_003E8__locals76.BXaRQGsLD18.UpDirection;
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
		List<Element> list = VGYi3uPktFg(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, element_0);
		double num = VbCiZnxFC2G(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, element_0, list, mongDonFootingItem_0, out var _);
		double num2 = nTdiZDkDYS8(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, mongDonFootingItem_0, num);
		CS_0024_003C_003E8__locals76.eJFRQwgYhS7 = num2 - CS_0024_003C_003E8__locals76.KalRQBBESX8.Z;
		double num3 = Math.Max(1, CS_0024_003C_003E8__locals76.BXaRQGsLD18.Scale);
		double num4 = (((Element)textNoteType_0)?.get_Parameter(BuiltInParameter.TEXT_SIZE)?.AsDouble() ?? (5.0 / 762.0)) * num3;
		double num5 = Math.Max(110.0, lsSiPIZD4js.SectionDimRowStepMm) / 304.8;
		double num6 = double_1 + double_2 + 275.0 / 381.0;
		CS_0024_003C_003E8__locals76.licRQ2eHgl7 = num6 + 2.0 * num5 + 1.7060367454068242;
		CS_0024_003C_003E8__locals76.xDhRQflHqXF = (double_0 + double_1) * 0.5;
		List<(double, double, double, double)> list2 = list.Select((Element c) => TUYiZCovbOD(CS_0024_003C_003E8__locals76.BXaRQGsLD18, c.get_BoundingBox((Autodesk.Revit.DB.View)null))).OrderBy(((double uMin, double uMax, double vMin, double vMax) r) => r.uMin).ToList();
		double num7 = ((list2.Count <= 0) ? CS_0024_003C_003E8__locals76.xDhRQflHqXF : list2.First().Item1);
		double num8 = ((list2.Count <= 0) ? CS_0024_003C_003E8__locals76.xDhRQflHqXF : list2.Last().Item2);
		gj3iZMIf66q(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, CS_0024_003C_003E8__locals76.BXaRQGsLD18);
		Element element = RFAiZbC0QLG(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, CS_0024_003C_003E8__locals76.BXaRQGsLD18, num);
		BoundingBoxXYZ boundingBoxXYZ2 = element?.get_BoundingBox((Autodesk.Revit.DB.View)null);
		bool flag = false;
		if (element != null && boundingBoxXYZ2 != null)
		{
			(double, double, double, double) tuple = TUYiZCovbOD(CS_0024_003C_003E8__locals76.BXaRQGsLD18, boundingBoxXYZ2);
			if (tuple.Item2 - tuple.Item1 > num8 - num7 + 0.3 && tuple.Item2 > num8 + 0.05 && num2 >= boundingBoxXYZ2.Min.Z - 0.02 && num2 <= boundingBoxXYZ2.Max.Z + 0.02)
			{
				flag = true;
			}
		}
		double mNCRQIlSrvh;
		double uk2RQyneS29;
		if (ShowNaturalGroundLine)
		{
			mNCRQIlSrvh = 0.19685039370078738;
			uk2RQyneS29 = 275.0 / 762.0;
			double num9;
			if (!flag)
			{
				if (boundingBoxXYZ != null && num2 < boundingBoxXYZ.Max.Z - 0.02)
				{
					num9 = ((!(num2 >= boundingBoxXYZ.Min.Z - 0.02)) ? (double_1 + double_2) : double_1);
				}
				else
				{
					num9 = num8;
				}
			}
			else
			{
				double num10 = Math.Max(double_2 + 200.0 / 381.0, Math.Max(260.0, lsSiPIZD4js.BreakLineBeamOffset + 180.0) / 304.8);
				num9 = double_1 + num10;
			}
			double num11 = Math.Max(75.0 / 127.0, double_2 + 0.39370078740157477);
			double num12 = ((!flag) ? Math.Max(num9 + 200.0 / 381.0, Math.Min(num6 - 50.0 / 381.0, Math.Max(num9, double_1) + num11)) : (num9 + num11));
			pKqRQRF0Pgw(num9, num12, hatch: true);
			string text = (string.IsNullOrWhiteSpace(NaturalGroundLabel) ? "MẶT ĐẤT TỰ NHIÊN" : NaturalGroundLabel);
			toIiZQy1lFg(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, CS_0024_003C_003E8__locals76.BXaRQGsLD18, CS_0024_003C_003E8__locals76.CX9RQZ77O3i(CS_0024_003C_003E8__locals76.licRQ2eHgl7, CS_0024_003C_003E8__locals76.eJFRQwgYhS7 + num4 * 2.4), CS_0024_003C_003E8__locals76.CX9RQZ77O3i(num12 - 0.04, CS_0024_003C_003E8__locals76.eJFRQwgYhS7), xmRiZRY6094(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, num2) + " " + text, textNoteType_0, bool_5: false);
		}
		OwKiZN0bcrZ(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, CS_0024_003C_003E8__locals76.BXaRQGsLD18, element_0, mongDonFootingItem_0, double_0, double_1, double_2);
		w9liZcty2Kt(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, CS_0024_003C_003E8__locals76.BXaRQGsLD18, bool_5: false);
		YdliZjgmnOX(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, CS_0024_003C_003E8__locals76.BXaRQGsLD18, element_0, mongDonFootingItem_0, double_1, double_2, textNoteType_0);
		N0DiZ6xsl5r(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, CS_0024_003C_003E8__locals76.BXaRQGsLD18, element_0, mongDonFootingItem_0, bool_5: false, textNoteType_0);
		CS_0024_003C_003E8__locals76.I6SRQ0s6UkI = new FilteredElementCollector(CS_0024_003C_003E8__locals76.yj1RQhhrpFT).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType d) =>
		{
			string name = d.Name;
			ElementDisplayItem<DimensionType> selectedDimensionType = CS_0024_003C_003E8__locals76.fQjRQ6vvJEc.SelectedDimensionType;
			object obj2;
			if (selectedDimensionType == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedDimensionType.DisplayName;
				if (obj2 != null)
				{
					goto IL_0031;
				}
			}
			obj2 = CS_0024_003C_003E8__locals76.fQjRQ6vvJEc.lsSiPIZD4js.SelectedDimTypeName;
			goto IL_0031;
			IL_0031:
			return name == (string?)obj2;
		});
		List<(double, Reference, PlanarFace, Transform)> list3 = JA1iZPhxRO4(kBViZTRLkda(element_0, CS_0024_003C_003E8__locals76.BXaRQGsLD18));
		List<(double, Reference, PlanarFace, Transform)> list4 = ((element == null) ? new List<(double, Reference, PlanarFace, Transform)>() : JA1iZPhxRO4(kBViZTRLkda(element, CS_0024_003C_003E8__locals76.BXaRQGsLD18)));
		CS_0024_003C_003E8__locals76.O2oRQrFc5rj = boundingBoxXYZ.Min.Z - CS_0024_003C_003E8__locals76.KalRQBBESX8.Z - 0.3;
		CS_0024_003C_003E8__locals76.e6dRQXfLd4K = num - CS_0024_003C_003E8__locals76.KalRQBBESX8.Z + 0.3;
		if (list3.Count < 2)
		{
			return;
		}
		list3.First();
		(double, Reference, PlanarFace, Transform) tuple2 = list3.Last();
		double QOHRQWOCFQM = tuple2.Item1 - mongDonFootingItem_0.TotalFootingH / 304.8;
		(double, Reference, PlanarFace, Transform) tuple3 = list3.OrderBy(((double z, Reference r, PlanarFace f, Transform t) x) => Math.Abs(x.z - QOHRQWOCFQM)).First();
		(double, Reference, PlanarFace, Transform) tuple4 = ((list4.Count <= 0) ? default((double, Reference, PlanarFace, Transform)) : list4.First());
		(double, Reference, PlanarFace, Transform) tuple5 = ((list4.Count <= 0) ? default((double, Reference, PlanarFace, Transform)) : list4.Last());
		List<(double, Reference)> list5 = new List<(double, Reference)>();
		foreach (var item in list3)
		{
			YU4iP60TCMs(list5, item.Item1, item.Item2);
		}
		if (list4.Count >= 2)
		{
			YU4iP60TCMs(list5, tuple4.Item1, tuple4.Item2);
			YU4iP60TCMs(list5, tuple5.Item1, tuple5.Item2);
		}
		CS_0024_003C_003E8__locals76.PZJRQbTLOnQ(num6, list5.OrderBy(((double z, Reference r) x) => x.z).Select(((double z, Reference r) x) => x.r), "lop 1");
		List<(double, Reference)> list6 = new List<(double, Reference)>();
		YU4iP60TCMs(list6, tuple3.Item1, tuple3.Item2);
		YU4iP60TCMs(list6, tuple2.Item1, tuple2.Item2);
		if (list4.Count >= 2)
		{
			YU4iP60TCMs(list6, tuple5.Item1, tuple5.Item2);
		}
		CS_0024_003C_003E8__locals76.PZJRQbTLOnQ(num6 + num5, list6.OrderBy(((double z, Reference r) x) => x.z).Select(((double z, Reference r) x) => x.r), "lop 2");
		if (list4.Count >= 2 && Math.Abs(tuple5.Item1 - tuple3.Item1) >= 0.02)
		{
			List<(double, Reference)> list7 = new List<(double, Reference)>();
			YU4iP60TCMs(list7, tuple3.Item1, tuple3.Item2);
			YU4iP60TCMs(list7, tuple5.Item1, tuple5.Item2);
			if (list7.Count >= 2)
			{
				CS_0024_003C_003E8__locals76.PZJRQbTLOnQ(num6 + 2.0 * num5, list7.OrderBy(((double z, Reference r) x) => x.z).Select(((double z, Reference r) x) => x.r), "lop 3");
			}
		}
		if (!JrOiRpRL1V8)
		{
			return;
		}
		SpotDimensionType B98RQ1m5RLs = exFiZvbtHHQ(CS_0024_003C_003E8__locals76.yj1RQhhrpFT);
		List<double> O8rRQuT5kVY = new List<double>();
		try
		{
			foreach (SpotDimension item2 in new FilteredElementCollector(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, CS_0024_003C_003E8__locals76.BXaRQGsLD18.Id).OfClass(typeof(SpotDimension)).Cast<SpotDimension>())
			{
				if (item2.Origin != null)
				{
					O8rRQuT5kVY.Add(item2.Origin.Z);
				}
			}
		}
		catch
		{
		}
		if (element != null && list4.Count >= 2)
		{
			zEfRQvgTnnL(element, tuple5.Item1);
		}
		zEfRQvgTnnL(element_0, tuple2.Item1);
		zEfRQvgTnnL(element_0, tuple3.Item1);
		void pKqRQRF0Pgw(double u0, double u1, bool hatch)
		{
			if (u1 - u0 >= 0.05)
			{
				JhRi3Ky44DN(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, CS_0024_003C_003E8__locals76.BXaRQGsLD18, CS_0024_003C_003E8__locals76.CX9RQZ77O3i(u0, CS_0024_003C_003E8__locals76.eJFRQwgYhS7), CS_0024_003C_003E8__locals76.CX9RQZ77O3i(u1, CS_0024_003C_003E8__locals76.eJFRQwgYhS7), CS_0024_003C_003E8__locals76.i98RQQ2RGpZ);
				if (hatch)
				{
					for (double num13 = u0 + mNCRQIlSrvh + 0.02; num13 <= u1 - 0.01; num13 += uk2RQyneS29)
					{
						JhRi3Ky44DN(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, CS_0024_003C_003E8__locals76.BXaRQGsLD18, CS_0024_003C_003E8__locals76.CX9RQZ77O3i(num13, CS_0024_003C_003E8__locals76.eJFRQwgYhS7), CS_0024_003C_003E8__locals76.CX9RQZ77O3i(num13 - mNCRQIlSrvh, CS_0024_003C_003E8__locals76.eJFRQwgYhS7 - mNCRQIlSrvh), CS_0024_003C_003E8__locals76.i98RQQ2RGpZ);
					}
				}
			}
		}
		void zEfRQvgTnnL(Element targetElem, double targetZ)
		{
			if (targetElem != null && !double.IsNaN(targetZ) && !O8rRQuT5kVY.Any((double uz) => Math.Abs(uz - targetZ) < 0.02) && rBUiZGtTCSI(CS_0024_003C_003E8__locals76.yj1RQhhrpFT, CS_0024_003C_003E8__locals76.BXaRQGsLD18, targetElem, targetZ, CS_0024_003C_003E8__locals76.licRQ2eHgl7, CS_0024_003C_003E8__locals76.xDhRQflHqXF, B98RQ1m5RLs))
			{
				O8rRQuT5kVY.Add(targetZ);
			}
		}
	}

	private static void HwEiZwMJlmA(Element element_0, Autodesk.Revit.DB.View view_0, ref double double_0, ref double double_1, ref double double_2, ref double double_3)
	{
		try
		{
			BoundingBoxXYZ lNBRQFc1U9M = element_0.get_BoundingBox(view_0);
			if (lNBRQFc1U9M == null)
			{
				return;
			}
			double yKCRQARU9ck = lNBRQFc1U9M.Max.X - lNBRQFc1U9M.Min.X;
			double h = lNBRQFc1U9M.Max.Y - lNBRQFc1U9M.Min.Y;
			if (!(yKCRQARU9ck >= 0.1) || !(h >= 0.1))
			{
				return;
			}
			List<Line> list = new List<Line>();
			GeometryElement geometryElement = element_0.get_Geometry(new Options
			{
				View = view_0
			});
			if (geometryElement == null)
			{
				return;
			}
			foreach (GeometryObject item3 in geometryElement)
			{
				if (!(item3 is Line item))
				{
					if (!(item3 is GeometryInstance geometryInstance))
					{
						continue;
					}
					foreach (GeometryObject item4 in geometryInstance.GetInstanceGeometry())
					{
						if (item4 is Line item2)
						{
							list.Add(item2);
						}
					}
				}
				else
				{
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			double num = 5.0 / 381.0;
			List<Line> list2 = list.Where((Line l) => !(Math.Abs(l.Direction.Y) >= 0.01) && l.Length > 0.55 * yKCRQARU9ck).ToList();
			List<Line> list3 = list.Where((Line l) => !(Math.Abs(l.Direction.X) >= 0.01) && l.Length > 0.55 * h).ToList();
			List<double> list4 = (from l in list2
				select l.GetEndPoint(0).Y into y
				where !(y <= lNBRQFc1U9M.Min.Y + 0.02 * h) && y < lNBRQFc1U9M.Min.Y + 0.35 * h
				select y).ToList();
			if (list4.Count > 0)
			{
				double_1 = Math.Max(double_1, list4.Max() + num);
			}
			List<double> list5 = (from l in list2
				select l.GetEndPoint(0).Y into y
				where !(y <= lNBRQFc1U9M.Max.Y - 0.08 * h) && y < lNBRQFc1U9M.Max.Y - 0.002
				select y).ToList();
			if (list5.Count > 0)
			{
				double_3 = Math.Min(double_3, list5.Min() - num);
			}
			List<double> list6 = (from l in list3
				select l.GetEndPoint(0).X into x
				where !(x <= lNBRQFc1U9M.Max.X - 0.35 * yKCRQARU9ck) && x < lNBRQFc1U9M.Max.X - 0.02 * yKCRQARU9ck
				select x).ToList();
			if (list6.Count <= 0)
			{
				List<double> list7 = (from l in list3
					select l.GetEndPoint(0).X into x
					where !(x < lNBRQFc1U9M.Max.X - 0.02 * yKCRQARU9ck) && x < lNBRQFc1U9M.Max.X - 0.001
					select x).ToList();
				if (list7.Count > 0)
				{
					double_2 = Math.Max(double_2, list7.Min() - num);
				}
			}
			else
			{
				double_2 = Math.Min(double_2, list6.Min() - num);
			}
			List<double> list8 = (from l in list3
				select l.GetEndPoint(0).X into x
				where !(x >= lNBRQFc1U9M.Min.X + 0.08 * yKCRQARU9ck) && x > lNBRQFc1U9M.Min.X + 0.001
				select x).ToList();
			if (list8.Count > 0)
			{
				double_0 = Math.Max(lNBRQFc1U9M.Min.X + 0.001, Math.Min(double_0, list8.Max() + num));
			}
			if (list4.Count == 0)
			{
				List<double> list9 = (from l in list2
					select l.GetEndPoint(0).Y into y
					where !(y <= lNBRQFc1U9M.Min.Y + 0.001) && y <= lNBRQFc1U9M.Min.Y + 0.02 * h
					select y).ToList();
				if (list9.Count > 0)
				{
					double_1 = Math.Min(double_1, list9.Max() + num);
				}
			}
			aq6i3Y8JPPO($"TitleBlock lines={list.Count} horiz={list2.Count} vert={list3.Count} lowBand={((list4.Count <= 0) ? (-1.0) : (list4.Max() * 304.8)):F0}");
		}
		catch (Exception ex)
		{
			aq6i3Y8JPPO("DetectTitleBlockUsableArea loi: " + ex.Message);
		}
	}

	private static TextNote toIiZQy1lFg(Document document_1, Element element_0, XYZ xyz_0, XYZ xyz_1, string string_5, Element element_1, bool bool_5)
	{
		if (element_1 == null || string.IsNullOrWhiteSpace(string_5))
		{
			return null;
		}
		try
		{
			TextNoteOptions options = new TextNoteOptions(element_1.Id)
			{
				HorizontalAlignment = (bool_5 ? HorizontalTextAlignment.Right : HorizontalTextAlignment.Left)
			};
			TextNote textNote = TextNote.Create(document_1, element_0.Id, xyz_0, string_5, options);
			if (textNote != null && xyz_1 != null)
			{
				try
				{
					textNote.AddLeader(bool_5 ? TextNoteLeaderTypes.TNLT_STRAIGHT_R : TextNoteLeaderTypes.TNLT_STRAIGHT_L).End = xyz_1;
				}
				catch (Exception ex)
				{
					aq6i3Y8JPPO("Leader '" + string_5 + "' loi: " + ex.Message);
				}
			}
			return textNote;
		}
		catch (Exception ex2)
		{
			aq6i3Y8JPPO("TextNote '" + string_5 + "' loi: " + ex2.Message);
			return null;
		}
	}

	private void N0DiZ6xsl5r(Document document_1, Autodesk.Revit.DB.View view_0, Element element_0, MongDonFootingItem mongDonFootingItem_0, bool bool_5, TextNoteType textNoteType_0)
	{
		if (document_1 == null || view_0 == null || element_0 == null || mongDonFootingItem_0 == null || textNoteType_0 == null)
		{
			return;
		}
		try
		{
			List<Element> list = VGYi3uPktFg(document_1, element_0);
			if (list.Count == 0)
			{
				return;
			}
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			XYZ XiIRQpqIIbZ = view_0.Origin;
			XYZ R = view_0.RightDirection;
			XYZ U = view_0.UpDirection;
			XYZ N = view_0.ViewDirection;
			double num = Math.Max(6.0, BZwiZXgdkRr(mongDonFootingItem_0.ColStirrupDia, 6.0)) / 304.8;
			double num2 = 0.08202099737532809 + num;
			(string, string) tuple = Fr6iZr2nAtT(document_1, element_0, list.First(), mongDonFootingItem_0);
			string item = tuple.Item1;
			string item2 = tuple.Item2;
			string string_ = "(3) Thép chờ Cột " + item;
			string string_2 = "(4) ĐAI " + item2;
			if (bool_5)
			{
				BoundingBoxXYZ boundingBoxXYZ_ = list.First().get_BoundingBox((Autodesk.Revit.DB.View)null);
				(double, double, double, double) tuple2 = TUYiZCovbOD(view_0, boundingBoxXYZ_);
				XYZ xyz_ = UrMiPrr9Sfo(tuple2.Item2 - num2, tuple2.Item4 - num2);
				XYZ xyz_2 = UrMiPrr9Sfo(tuple2.Item2 + 175.0 / 381.0, tuple2.Item4 + 275.0 / 762.0);
				toIiZQy1lFg(document_1, view_0, xyz_2, xyz_, string_, textNoteType_0, bool_5: false);
				XYZ xyz_3 = UrMiPrr9Sfo(tuple2.Item1 + 0.08202099737532809, tuple2.Item4 - 0.08202099737532809 - 0.19685039370078738);
				XYZ xyz_4 = UrMiPrr9Sfo(tuple2.Item1 - 175.0 / 381.0, tuple2.Item4 + 275.0 / 762.0);
				toIiZQy1lFg(document_1, view_0, xyz_4, xyz_3, "(4) " + item2, textNoteType_0, bool_5: true);
				return;
			}
			(double, double, double, double) tuple3 = list.Select((Element c) => TUYiZCovbOD(view_0, c.get_BoundingBox((Autodesk.Revit.DB.View)null))).OrderBy(((double uMin, double uMax, double vMin, double vMax) r) => r.uMin).ToList()
				.First();
			TUYiZCovbOD(view_0, boundingBoxXYZ);
			double num3 = VbCiZnxFC2G(document_1, element_0, list, mongDonFootingItem_0, out var double_);
			double num4 = boundingBoxXYZ.Max.Z - XiIRQpqIIbZ.Z;
			double num5 = num3 - XiIRQpqIIbZ.Z;
			double num6 = ((!double.IsNaN(double_)) ? double_ : num3) - XiIRQpqIIbZ.Z;
			_ = Math.Max(0.0, mongDonFootingItem_0.LeanConcreteOffsetMm) / 304.8;
			double double_2 = tuple3.Item1 - 200.0 / 381.0;
			double double_3 = (tuple3.Item1 + tuple3.Item2) * 0.5;
			double num7 = Math.Max(200.0, Math.Round(Math.Max(15.0, mongDonFootingItem_0.ColLapFactorD) * mongDonFootingItem_0.ColBarDiameterMm)) / 304.8;
			double num8 = Math.Max(280.0, lsSiPIZD4js.BreakLineColumnOffset + 150.0) / 304.8;
			double num9 = Math.Min(num5 + num7 - 0.19685039370078738, Math.Max(num5 + num8 + 0.27887139107611547, num5 + num7 * 0.55));
			toIiZQy1lFg(xyz_1: UrMiPrr9Sfo(tuple3.Item1 + num2, num9), xyz_0: UrMiPrr9Sfo(double_2, num9 + 0.18044619422572178), document_1: document_1, element_0: view_0, string_5: string_, element_1: textNoteType_0, bool_5: true);
			double num10 = Math.Max(60.0, mongDonFootingItem_0.ColStirrupSpacing) / 304.8;
			double num11;
			if (num6 - num4 >= 75.0 / 127.0)
			{
				num11 = num4 + 125.0 / 762.0;
				if (!(num6 - num4 <= 3.0 * num10))
				{
					num11 = num4 + 125.0 / 762.0 + num10 * Math.Floor((num6 - num4 - 125.0 / 381.0) / num10 * 0.5);
				}
			}
			else
			{
				num11 = Math.Max(num4, num5) + 125.0 / 762.0;
			}
			XYZ xyz_5 = UrMiPrr9Sfo(double_3, num11);
			XYZ xyz_6 = UrMiPrr9Sfo(double_2, num11 + 0.24606299212598423);
			toIiZQy1lFg(document_1, view_0, xyz_6, xyz_5, string_2, textNoteType_0, bool_5: true);
			XYZ UrMiPrr9Sfo(double num12, double num13, double num14 = 0.0)
			{
				return XiIRQpqIIbZ + R * num12 + U * num13 + N * num14;
			}
		}
		catch (Exception ex)
		{
			aq6i3Y8JPPO("Label thep co cot loi: " + ex.Message);
		}
	}

	private static (string, string) Fr6iZr2nAtT(Document document_1, Element element_0, Element element_1, MongDonFootingItem mongDonFootingItem_0)
	{
		_003C_003Ec__DisplayClass685_0 obj = new _003C_003Ec__DisplayClass685_0();
		obj.q7vR6nZeior = element_0;
		obj.Jf0R6sUplM3 = element_1;
		obj.yLER6HtukfI = document_1;
		int value = Math.Max(4, mongDonFootingItem_0.ColBarCount);
		double num = Math.Round((mongDonFootingItem_0.ColBarDiameterMm <= 0.0) ? BZwiZXgdkRr(mongDonFootingItem_0.ColBarDia, 16.0) : mongDonFootingItem_0.ColBarDiameterMm);
		string item = $"{value}Ø{num:0}";
		string item2 = mongDonFootingItem_0.ColStirrupSpec;
		try
		{
			_003C_003Ec__DisplayClass685_1 CS_0024_003C_003E8__locals13 = new _003C_003Ec__DisplayClass685_1();
			CS_0024_003C_003E8__locals13.eb1R6lmf7ES = obj;
			CS_0024_003C_003E8__locals13.kGxR6irbPcS = CS_0024_003C_003E8__locals13.eb1R6lmf7ES.Jf0R6sUplM3.get_BoundingBox((Autodesk.Revit.DB.View)null);
			CS_0024_003C_003E8__locals13.qGRR6eVZ2Qn = 0.08;
			List<Rebar> source = (from Rebar r in new FilteredElementCollector(CS_0024_003C_003E8__locals13.eb1R6lmf7ES.yLER6HtukfI).OfClass(typeof(Rebar))
				where r.GetHostId() == CS_0024_003C_003E8__locals13.eb1R6lmf7ES.q7vR6nZeior.Id || r.GetHostId() == CS_0024_003C_003E8__locals13.eb1R6lmf7ES.Jf0R6sUplM3.Id
				select r).ToList();
			List<Rebar> source2 = source.Where(xr5i3to9tZ9).ToList();
			List<Rebar> list = source2.Where((Rebar r) => w48iPXPQCqD(r) == "Thép chờ cổ móng (HT_MongDon)" && CS_0024_003C_003E8__locals13.SMvR6UpHWWQ(r)).ToList();
			if (list.Count == 0)
			{
				list = source.Where((Rebar r) =>
				{
					if (r.GetHostId() != CS_0024_003C_003E8__locals13.eb1R6lmf7ES.Jf0R6sUplM3.Id)
					{
						return false;
					}
					if (w48iPXPQCqD(r) == "Đai cổ cột (HT_MongDon)")
					{
						return false;
					}
					BoundingBoxXYZ boundingBoxXYZ = ((Element)r).get_BoundingBox((Autodesk.Revit.DB.View)null);
					if (boundingBoxXYZ == null)
					{
						return false;
					}
					double val = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
					double val2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
					return !(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z <= Math.Max(val, val2) * 1.25) && CS_0024_003C_003E8__locals13.SMvR6UpHWWQ(r);
				}).ToList();
			}
			if (list.Count > 0)
			{
				int num2 = list.Sum((Rebar r) => Math.Max(1, r.Quantity));
				double num3 = CS_0024_003C_003E8__locals13.eb1R6lmf7ES.M5CRQzx2Ruf(list[0]);
				if (!(num3 > 0.0))
				{
					num3 = num;
				}
				if (num2 > 0 && num3 > 0.0)
				{
					item = $"{num2}Ø{num3:0}";
				}
			}
			List<Rebar> list2 = (from r in source2
				where w48iPXPQCqD(r) == "Đai cổ cột (HT_MongDon)" && r.GetHostId() == CS_0024_003C_003E8__locals13.eb1R6lmf7ES.Jf0R6sUplM3.Id
				orderby r.Quantity descending
				select r).ToList();
			if (list2.Count > 0)
			{
				Rebar rebar = list2[0];
				double num4 = CS_0024_003C_003E8__locals13.eb1R6lmf7ES.M5CRQzx2Ruf(rebar);
				double num5 = (((Element)rebar).get_Parameter(BuiltInParameter.REBAR_ELEM_BAR_SPACING)?.AsDouble() ?? 0.0) * 304.8;
				double value2 = ((num5 <= 1.0) ? mongDonFootingItem_0.ColStirrupSpacing : (Math.Round(num5 / 5.0) * 5.0));
				if (num4 > 0.0)
				{
					item2 = $"Ø{num4:0}a{value2:0}";
				}
			}
		}
		catch (Exception ex)
		{
			aq6i3Y8JPPO("CountColumnRebarSpecs loi: " + ex.Message);
		}
		return (item, item2);
	}

	private static double BZwiZXgdkRr(object object_3, double double_0)
	{
		if (!double.TryParse(new string(((IEnumerable<char>)(object_3 ?? "")).Where(char.IsDigit).ToArray()), out var result) || result <= 0.0)
		{
			return double_0;
		}
		return result;
	}

	private void HdCiZ0xSS42(Document document_1, ViewSection viewSection_0, Element element_0, MongDonFootingItem mongDonFootingItem_0, double double_0, bool bool_5 = false)
	{
		try
		{
			SpotDimensionType spotDimensionType = new FilteredElementCollector(document_1).OfClass(typeof(SpotDimensionType)).Cast<SpotDimensionType>().FirstOrDefault((SpotDimensionType spotDimensionType_0) => spotDimensionType_0.Name == lsSiPIZD4js.SelectedSpotElevationTypeName && spotDimensionType_0.StyleType == DimensionStyleType.SpotElevation) ?? new FilteredElementCollector(document_1).OfClass(typeof(SpotDimensionType)).Cast<SpotDimensionType>().FirstOrDefault((SpotDimensionType t) => t.StyleType == DimensionStyleType.SpotElevation);
			if (spotDimensionType == null)
			{
				return;
			}
			List<Element> list_ = VGYi3uPktFg(document_1, element_0);
			double L30R6NFcPj0 = VbCiZnxFC2G(document_1, element_0, list_, mongDonFootingItem_0, out var _);
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((Autodesk.Revit.DB.View)null);
			Element element = new FilteredElementCollector(document_1, viewSection_0.Id).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements()
				.FirstOrDefault((Element b) =>
				{
					if (wY3iZVdagg8(b, out var _, out var xyz_2))
					{
						return Math.Abs(xyz_2.Z - L30R6NFcPj0) < 0.02;
					}
					BoundingBoxXYZ boundingBoxXYZ2 = b.get_BoundingBox((Autodesk.Revit.DB.View)null);
					return boundingBoxXYZ2 != null && Math.Abs(boundingBoxXYZ2.Max.Z - L30R6NFcPj0) < 0.02;
				});
			if (element == null)
			{
				return;
			}
			Reference reference = null;
			PlanarFace planarFace = null;
			Options options = new Options
			{
				ComputeReferences = true,
				View = viewSection_0,
				IncludeNonVisibleObjects = false
			};
			foreach (GeometryObject item4 in element.get_Geometry(options))
			{
				List<(Solid, Transform)> list = new List<(Solid, Transform)>();
				if (item4 is Solid item)
				{
					list.Add((item, null));
				}
				else if (item4 is GeometryInstance geometryInstance)
				{
					foreach (GeometryObject item5 in geometryInstance.GetInstanceGeometry())
					{
						if (item5 is Solid item2)
						{
							list.Add((item2, null));
						}
					}
				}
				foreach (var item6 in list)
				{
					Solid item3 = item6.Item1;
					if (item3 == null || item3.Volume <= 0.0)
					{
						continue;
					}
					foreach (Face face in item3.Faces)
					{
						if (face is PlanarFace { Reference: not null } planarFace2 && planarFace2.FaceNormal.Z > 0.99 && Math.Abs(planarFace2.Origin.Z - L30R6NFcPj0) < 0.02)
						{
							reference = planarFace2.Reference;
							planarFace = planarFace2;
						}
					}
				}
			}
			if (reference != null && !(planarFace == null))
			{
				XYZ kgmR6cIWQbc = viewSection_0.Origin;
				XYZ R = viewSection_0.RightDirection;
				XYZ upDirection = viewSection_0.UpDirection;
				XYZ N = viewSection_0.ViewDirection;
				IList<XYZ> vertices = planarFace.Triangulate().Vertices;
				double num = vertices.Min((XYZ p) => (p - kgmR6cIWQbc).DotProduct(R));
				double num2 = vertices.Max((XYZ p) => (p - kgmR6cIWQbc).DotProduct(R));
				double num3 = vertices.Min((XYZ p) => (p - kgmR6cIWQbc).DotProduct(N));
				double num4 = vertices.Max((XYZ p) => (p - kgmR6cIWQbc).DotProduct(N));
				double num5 = Math.Min(0.05, Math.Max(0.001, (num4 - num3) * 0.25));
				double num6 = Math.Max(num3 + num5, Math.Min(num4 - num5, 0.0));
				double val = ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5 - kgmR6cIWQbc).DotProduct(R);
				double num7 = Math.Min(0.05, Math.Max(0.001, (num2 - num) * 0.25));
				double num8 = Math.Max(num + num7, Math.Min(num2 - num7, val));
				double num9 = (new XYZ(kgmR6cIWQbc.X, kgmR6cIWQbc.Y, L30R6NFcPj0) - kgmR6cIWQbc).DotProduct(upDirection);
				XYZ xYZ = kgmR6cIWQbc + R * num8 + upDirection * num9 + N * num6;
				double num10 = (bool_5 ? (-0.5) : 0.5);
				XYZ bend = kgmR6cIWQbc + R * (double_0 + num10) + upDirection * num9 + N * num6;
				XYZ end = kgmR6cIWQbc + R * double_0 + upDirection * num9 + N * num6;
				document_1.Create.NewSpotElevation(viewSection_0, reference, xYZ, bend, end, xYZ, hasLeader: true)?.ChangeTypeId(spotDimensionType.Id);
			}
		}
		catch (Exception ex)
		{
			aq6i3Y8JPPO("Spot dinh giang loi: " + ex.Message);
		}
	}

	[CompilerGenerated]
	private void lPOiZ223ne0(object object_3)
	{
		DO1iPSos4rA.Request = McnMongDonRequestId.PickFootingsOnPlan;
		SKkiPWxqF2B.Raise();
	}

	[CompilerGenerated]
	private void lLViZf1doin(object object_3)
	{
		jAKiTK3xvpB(null);
		DO1iPSos4rA.Request = McnMongDonRequestId.Generate3DRebar;
		SKkiPWxqF2B.Raise();
	}

	[CompilerGenerated]
	private void JNNiZIDRY2V(object object_3)
	{
		jAKiTK3xvpB(null);
		DO1iPSos4rA.Request = McnMongDonRequestId.ExportDraftingView;
		SKkiPWxqF2B.Raise();
	}

	[CompilerGenerated]
	private void Oi3iZyTLEJg(object object_3)
	{
		jAKiTK3xvpB(null);
		MongDonCadExporter.xeXiBwCFlFU(SelectedFootingGroup, lsSiPIZD4js, PreviewMode);
		MongDonFootingItem selectedFootingGroup = SelectedFootingGroup;
		object obj;
		if (selectedFootingGroup != null)
		{
			obj = selectedFootingGroup.Mark;
			if (obj != null)
			{
				goto IL_0043;
			}
		}
		else
		{
			obj = null;
		}
		obj = "MĐ-1";
		goto IL_0043;
		IL_0043:
		StatusMessage = "Đã xuất bản vẽ " + (string?)obj + " sang AutoCAD.";
	}

	[CompilerGenerated]
	private void oZ8iZSmL8Ci(object object_3)
	{
		SectionCutOffsetMm = 0.0;
	}

	[CompilerGenerated]
	private void bNKiZWMQJBx(object object_3)
	{
		FlipSectionDirection = !FlipSectionDirection;
	}

	[CompilerGenerated]
	private void PgaiZ8qiYvN(object object_3)
	{
		Section22CutOffsetMm = 0.0;
	}

	[CompilerGenerated]
	private void YN3iZ5SLho1(object object_3)
	{
		FlipSection22Direction = !FlipSection22Direction;
	}

	[CompilerGenerated]
	private void yvMiZuTihtw(object object_3)
	{
		PreviewModeIndex = 0;
	}

	[CompilerGenerated]
	private void E4hiZ1rQmI1(object object_3)
	{
		PreviewModeIndex = 1;
	}

	[CompilerGenerated]
	private void yxsiZ7cieoA(object object_3)
	{
		PreviewModeIndex = 2;
	}

	[CompilerGenerated]
	private void BfciZOnKXwM(object object_3)
	{
		PreviewModeIndex = 3;
	}

	[CompilerGenerated]
	private void LNKiZqvNKDp(object object_3)
	{
		if (SelectedFootingGroup != null)
		{
			SelectedFootingGroup.ColOffsetXMm = 0.0;
			SelectedFootingGroup.ColOffsetYMm = 0.0;
		}
	}

	[CompilerGenerated]
	private void aPYiZgHHDXZ(object object_3)
	{
		if (SelectedFootingGroup != null)
		{
			double value = Math.Max(0.0, (SelectedFootingGroup.WidthB - SelectedFootingGroup.ColumnWidthBc) * 0.5);
			SelectedFootingGroup.ColOffsetXMm = Math.Round(value, 0);
			SelectedFootingGroup.ColOffsetYMm = 0.0;
		}
	}

	[CompilerGenerated]
	private void hmQiZaS6hQZ(object object_3)
	{
		if (SelectedFootingGroup != null)
		{
			double value = Math.Max(0.0, (SelectedFootingGroup.WidthB - SelectedFootingGroup.ColumnWidthBc) * 0.5);
			double value2 = Math.Max(0.0, (SelectedFootingGroup.LengthL - SelectedFootingGroup.ColumnLengthHc) * 0.5);
			SelectedFootingGroup.ColOffsetXMm = 0.0 - Math.Round(value, 0);
			SelectedFootingGroup.ColOffsetYMm = 0.0 - Math.Round(value2, 0);
		}
	}

	[CompilerGenerated]
	private Element cJuiZKK1BpM(ElementId elementId_0)
	{
		return OqKiPfT1STM.GetElement(elementId_0);
	}

	[CompilerGenerated]
	private string iFyiZEojxye(Element element_0)
	{
		string text = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
		if (!string.IsNullOrWhiteSpace(text))
		{
			return text.Trim();
		}
		string text2 = OqKiPfT1STM.GetElement(element_0.GetTypeId())?.Name;
		if (string.IsNullOrWhiteSpace(text2))
		{
			return "MĐ-1";
		}
		return text2.Trim();
	}

	[CompilerGenerated]
	private Element t7PiZ4EIZFj(Reference reference_0)
	{
		return OqKiPfT1STM.GetElement(reference_0);
	}

	[CompilerGenerated]
	private bool He4iZojNKf1(ElementDisplayItem<DimensionType> elementDisplayItem_7)
	{
		return elementDisplayItem_7.DisplayName == lsSiPIZD4js.SelectedDimTypeName;
	}

	[CompilerGenerated]
	private bool VNEiZkTZdbf(ElementDisplayItem<FamilySymbol> elementDisplayItem_7)
	{
		return elementDisplayItem_7.DisplayName == lsSiPIZD4js.SelectedMainTagTypeName;
	}

	[CompilerGenerated]
	private bool L9yiZAPrSTk(ElementDisplayItem<FamilySymbol> elementDisplayItem_7)
	{
		return elementDisplayItem_7.DisplayName == lsSiPIZD4js.SelectedSideTagTypeName;
	}

	[CompilerGenerated]
	private bool CXZiZFJk5TL(ElementDisplayItem<FamilySymbol> elementDisplayItem_7)
	{
		return elementDisplayItem_7.DisplayName == lsSiPIZD4js.SelectedVerticalTagTypeName;
	}

	[CompilerGenerated]
	private bool rpPiZYrassk(ElementDisplayItem<SpotDimensionType> elementDisplayItem_7)
	{
		return elementDisplayItem_7.DisplayName == lsSiPIZD4js.SelectedSpotElevationTypeName;
	}

	[CompilerGenerated]
	private bool AkQiZd63pma(ElementDisplayItem<Element> elementDisplayItem_7)
	{
		return elementDisplayItem_7.DisplayName == lsSiPIZD4js.SelectedBdTypeName;
	}

	[CompilerGenerated]
	private bool Xy7iZpq7emY(MongDonViewFamilyTypeOption mongDonViewFamilyTypeOption_3)
	{
		return mongDonViewFamilyTypeOption_3.DisplayName == lsSiPIZD4js.SelectedRevitPlanFamilyTypeName;
	}

	[CompilerGenerated]
	private bool CoLiZt3S32w(MongDonViewFamilyTypeOption mongDonViewFamilyTypeOption_3)
	{
		return mongDonViewFamilyTypeOption_3.DisplayName == lsSiPIZD4js.SelectedRevitSectionFamilyTypeName;
	}

	[CompilerGenerated]
	private bool LeCiZzU6vZy(MongDonViewFamilyTypeOption mongDonViewFamilyTypeOption_3)
	{
		return mongDonViewFamilyTypeOption_3.DisplayName == lsSiPIZD4js.SelectedRevitColumnSectionFamilyTypeName;
	}

	[CompilerGenerated]
	private bool u3FiPVBm1Cx(MongDonViewTemplateOption mongDonViewTemplateOption_4)
	{
		if (mongDonViewTemplateOption_4.Name == lsSiPIZD4js.SelectedRevitPlanViewTemplateName)
		{
			return mongDonViewTemplateOption_4.ViewId != ElementId.InvalidElementId;
		}
		return false;
	}

	[CompilerGenerated]
	private bool bHriPnm2wNb(MongDonViewTemplateOption mongDonViewTemplateOption_4)
	{
		return mongDonViewTemplateOption_4.Name == lsSiPIZD4js.SelectedRevitPlanViewTemplateName;
	}

	[CompilerGenerated]
	private bool qWKiPsPfOci(MongDonViewTemplateOption mongDonViewTemplateOption_4)
	{
		if (mongDonViewTemplateOption_4.Name == lsSiPIZD4js.SelectedRevitSectionViewTemplateName)
		{
			return mongDonViewTemplateOption_4.ViewId != ElementId.InvalidElementId;
		}
		return false;
	}

	[CompilerGenerated]
	private bool dnyiPH562H8(MongDonViewTemplateOption mongDonViewTemplateOption_4)
	{
		return mongDonViewTemplateOption_4.Name == lsSiPIZD4js.SelectedRevitSectionViewTemplateName;
	}

	[CompilerGenerated]
	private bool UCIiPUOocBA(MongDonViewTemplateOption mongDonViewTemplateOption_4)
	{
		if (!(mongDonViewTemplateOption_4.Name == lsSiPIZD4js.SelectedRevitColumnSectionViewTemplateName))
		{
			return false;
		}
		return mongDonViewTemplateOption_4.ViewId != ElementId.InvalidElementId;
	}

	[CompilerGenerated]
	private bool co8iPLZp1Rg(MongDonViewTemplateOption mongDonViewTemplateOption_4)
	{
		return mongDonViewTemplateOption_4.Name == lsSiPIZD4js.SelectedRevitColumnSectionViewTemplateName;
	}

	[CompilerGenerated]
	private void Cg3iPCQU0Ig()
	{
		lbri3V6HJ76(bool_5: true);
	}

	[CompilerGenerated]
	private void bZNiPiZ1BZv(IReadOnlyList<RebarScheduleRowItem> ireadOnlyList_0)
	{
		ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(wr6iT0evs7K(), OqKiPfT1STM, "MONG_DON");
		object obj;
		if (ireadOnlyList_0 != null)
		{
			obj = (ireadOnlyList_0 as IList<RebarScheduleRowItem>) ?? ireadOnlyList_0.ToList();
		}
		else
		{
			IList<RebarScheduleRowItem> list = new List<RebarScheduleRowItem>();
			obj = list;
		}
		IList<RebarScheduleRowItem> ilist_ = (IList<RebarScheduleRowItem>)obj;
		shopDomainSyncState.ScheduleOverrides = ShopDomainSyncService.PcesN29V71f(ilist_, shopDomainSyncState.ScheduleOverrides);
		ShopDomainSyncService.txQsNhpcOuh(wr6iT0evs7K(), OqKiPfT1STM, shopDomainSyncState);
	}

	[CompilerGenerated]
	private void uahiPeWsxNX()
	{
		ShopDomainSyncState shopDomainSyncState = ShopDomainSyncService.yZXsNGAEnrb(wr6iT0evs7K(), OqKiPfT1STM, "MONG_DON");
		shopDomainSyncState.ScheduleOverrides?.Clear();
		ShopDomainSyncService.txQsNhpcOuh(wr6iT0evs7K(), OqKiPfT1STM, shopDomainSyncState);
		lbri3V6HJ76(bool_5: false);
	}

	[CompilerGenerated]
	private void c6ciPlevwle(Window window_0, ScheduleExportRequest scheduleExportRequest_1)
	{
		if (scheduleExportRequest_1 == null)
		{
			return;
		}
		if (scheduleExportRequest_1.Rows == null || scheduleExportRequest_1.Rows.Count == 0)
		{
			lbri3V6HJ76(bool_5: false);
			scheduleExportRequest_1.Rows = MongDonScheduleManagerVM.AllRows.ToList();
			if (scheduleExportRequest_1.CheckedComponentNames == null || scheduleExportRequest_1.CheckedComponentNames.Count == 0)
			{
				scheduleExportRequest_1.CheckedComponentNames = (from c in MongDonScheduleManagerVM.ComponentExportItems
					where c != null && c.IsChecked && !string.IsNullOrWhiteSpace(c.CompName)
					select c.CompName).ToList();
			}
		}
		rLMiRkoZgVL = scheduleExportRequest_1;
		jAKiTK3xvpB(null);
		DO1iPSos4rA.Request = McnMongDonRequestId.ExportScheduleDrafting;
		SKkiPWxqF2B.Raise();
	}

	[CompilerGenerated]
	private void k9DiPMdcdVe(Window window_0)
	{
		MongDonScheduleManagerVM.ExportRevitScheduleDraftingCommand?.Execute(window_0);
	}

	[CompilerGenerated]
	private string XcUiP9XEtuy(string string_5)
	{
		string EtuRGBv0pm6 = ShopDrawingNamingHelper.WOFsN9rLANE(string_5, "MD-1");
		return kYdiTpoT6TH(FootingGroups?.FirstOrDefault((MongDonFootingItem x) => x != null && string.Equals(ShopDrawingNamingHelper.WOFsN9rLANE(x.Mark, "MD-1"), EtuRGBv0pm6, StringComparison.OrdinalIgnoreCase)), EtuRGBv0pm6);
	}

	[CompilerGenerated]
	private void C64iPx25Hgc(object object_3)
	{
		jAKiTK3xvpB(null);
		DO1iPSos4rA.Request = McnMongDonRequestId.CreateRevitViewsAndSheet;
		SKkiPWxqF2B.Raise();
	}

	[CompilerGenerated]
	private void Q0WiPm2S8pw(object object_3)
	{
		jAKiTK3xvpB(null);
		DO1iPSos4rA.Request = McnMongDonRequestId.ExportDraftingSheet;
		SKkiPWxqF2B.Raise();
	}

	[CompilerGenerated]
	private void n9CiPjqC7JU(object object_3)
	{
		jAKiTK3xvpB(null);
		DO1iPSos4rA.Request = McnMongDonRequestId.ExportAllDraftingSheets;
		SKkiPWxqF2B.Raise();
	}

	[CompilerGenerated]
	private void HkJiPNhiJ2V(object object_3)
	{
		jAKiTK3xvpB(null);
		DO1iPSos4rA.Request = McnMongDonRequestId.UpdateDrawingsAndSchedule;
		SKkiPWxqF2B.Raise();
	}

	[CompilerGenerated]
	private bool zmGiPc738xi(MongDonFootingItem mongDonFootingItem_0)
	{
		if (mongDonFootingItem_0.ElementIds == null)
		{
			return false;
		}
		return mongDonFootingItem_0.ElementIds.Any((ElementId elementId_0) => OqKiPfT1STM.GetElement(elementId_0) != null);
	}

	[CompilerGenerated]
	private bool Qy4iPT8XIwe(ElementId elementId_0)
	{
		return OqKiPfT1STM.GetElement(elementId_0) != null;
	}

	[CompilerGenerated]
	private Element YkbiP3gM7Yb(ElementId elementId_0)
	{
		return OqKiPfT1STM.GetElement(elementId_0);
	}

	[CompilerGenerated]
	private bool jhNiPZHDrNI(ElementId elementId_0)
	{
		return OqKiPfT1STM.GetElement(elementId_0) != null;
	}

	[CompilerGenerated]
	private Element E0uiPPmWPY5(ElementId elementId_0)
	{
		return OqKiPfT1STM.GetElement(elementId_0);
	}

	[CompilerGenerated]
	private bool VmoiPwWtFqn(SpotDimensionType spotDimensionType_0)
	{
		return spotDimensionType_0.Name == lsSiPIZD4js.SelectedSpotElevationTypeName;
	}

	[CompilerGenerated]
	internal static void YU4iP60TCMs(List<(double, Reference)> list_3, double double_0, object object_3)
	{
		if (object_3 != null && !list_3.Any(((double z, Reference r) it) => Math.Abs(it.z - double_0) < 0.02))
		{
			list_3.Add((double_0, (Reference)object_3));
		}
	}

	[CompilerGenerated]
	internal static string w48iPXPQCqD(Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0026;
			}
		}
		else
		{
			obj = null;
		}
		obj = "";
		goto IL_0026;
		IL_0026:
		return (string)obj;
	}

	[CompilerGenerated]
	private bool sGEiP01aRqN(SpotDimensionType spotDimensionType_0)
	{
		if (!(spotDimensionType_0.Name == lsSiPIZD4js.SelectedSpotElevationTypeName))
		{
			return false;
		}
		return spotDimensionType_0.StyleType == DimensionStyleType.SpotElevation;
	}

	internal static bool g73U3JQV71lshoWP9qnt()
	{
		return tOVIhWQV1UDVZAMLJqAt == null;
	}
}

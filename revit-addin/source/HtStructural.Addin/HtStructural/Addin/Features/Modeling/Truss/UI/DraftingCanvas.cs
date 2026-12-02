using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

internal sealed class DraftingCanvas
{
	private sealed class sx0YNGJBjIs724ejdYMW
	{
		public List<XYZ[]> GY8JBN15PtD = new List<XYZ[]>();

		public XYZ A;

		public XYZ B;

		public List<DetailCurve> Y1cJBcPr1pm = new List<DetailCurve>();

		internal static object HPLoKgfV8fsVu9MmbZh8;

		internal static bool PsJhU3fV5hQooNsyrQeV()
		{
			return HPLoKgfV8fsVu9MmbZh8 == null;
		}
	}

	private readonly Document vKylTHfr32L;

	private readonly object pKFlTUjX11t;

	private readonly TrussDrawingStyles YaKlTL9rQkH;

	private readonly Action<string> OF2lTCDs3CG;

	private readonly XYZ TwIlTiGxnyX;

	private readonly XYZ TEklTedZu6I;

	private readonly XYZ K5qlTlAtEvc;

	[CompilerGenerated]
	private int cPilTMpmLOp;

	[CompilerGenerated]
	private int V1SlT9ExDta;

	[CompilerGenerated]
	private int u8KlTx6MycR;

	[CompilerGenerated]
	private int LDUlTmx77QH;

	private readonly List<sx0YNGJBjIs724ejdYMW> H7MlTjo3S0A = new List<sx0YNGJBjIs724ejdYMW>();

	private static object INSpndQBIfKm2e5SEJBl;

	public int CreatedCurves
	{
		[CompilerGenerated]
		get
		{
			return cPilTMpmLOp;
		}
		[CompilerGenerated]
		private set
		{
			cPilTMpmLOp = value;
		}
	}

	public int CreatedTexts
	{
		[CompilerGenerated]
		get
		{
			return V1SlT9ExDta;
		}
		[CompilerGenerated]
		private set
		{
			V1SlT9ExDta = value;
		}
	}

	public int CreatedDims
	{
		[CompilerGenerated]
		get
		{
			return u8KlTx6MycR;
		}
		[CompilerGenerated]
		private set
		{
			u8KlTx6MycR = value;
		}
	}

	public int CreatedRegions
	{
		[CompilerGenerated]
		get
		{
			return LDUlTmx77QH;
		}
		[CompilerGenerated]
		private set
		{
			LDUlTmx77QH = value;
		}
	}

	public View View => (View)pKFlTUjX11t;

	public TrussDrawingStyles Styles => YaKlTL9rQkH;

	public DraftingCanvas(Document document_1, View view_0, TrussDrawingStyles hg0utOlc85Rloh6bc638_1, Action<string> action_1)
	{
		vKylTHfr32L = document_1;
		pKFlTUjX11t = view_0;
		YaKlTL9rQkH = hg0utOlc85Rloh6bc638_1;
		OF2lTCDs3CG = action_1 ?? ((Action<string>)((string _) =>
		{
		}));
		TwIlTiGxnyX = view_0.Origin ?? XYZ.Zero;
		TEklTedZu6I = view_0.RightDirection ?? XYZ.BasisX;
		K5qlTlAtEvc = view_0.UpDirection ?? XYZ.BasisY;
	}

	public static double jaNlc4Mkj4K(double double_0)
	{
		return double_0 / 304.8;
	}

	public double EltlcoWfxSA(double double_0)
	{
		return double_0 * (double)((View)pKFlTUjX11t).Scale / 304.8;
	}

	public XYZ V7MlckuFoTi(double double_0, double double_1)
	{
		return TwIlTiGxnyX + TEklTedZu6I * (double_0 / 304.8) + K5qlTlAtEvc * (double_1 / 304.8);
	}

	public XYZ ndhlcAns3rs(TrussPoint2D trussPoint2D_0)
	{
		return V7MlckuFoTi(trussPoint2D_0.X, trussPoint2D_0.Y);
	}

	public XYZ rVtlcFFDDu5(double double_0, double double_1)
	{
		return TwIlTiGxnyX + TEklTedZu6I * EltlcoWfxSA(double_0) + K5qlTlAtEvc * EltlcoWfxSA(double_1);
	}

	public DetailCurve Line(TrussPoint2D a, TrussPoint2D b, GraphicsStyle style)
	{
		return zG9lcYNGxh8(ndhlcAns3rs(a), ndhlcAns3rs(b), style);
	}

	public DetailCurve zG9lcYNGxh8(XYZ xyz_2, XYZ xyz_3, GraphicsStyle graphicsStyle_0)
	{
		try
		{
			if (xyz_2.DistanceTo(xyz_3) >= 1E-07)
			{
				DetailCurve detailCurve = vKylTHfr32L.Create.NewDetailCurve((View)pKFlTUjX11t, Autodesk.Revit.DB.Line.CreateBound(xyz_2, xyz_3));
				if (detailCurve != null)
				{
					if (graphicsStyle_0 != null)
					{
						detailCurve.LineStyle = graphicsStyle_0;
					}
					CreatedCurves++;
				}
				return detailCurve;
			}
			return null;
		}
		catch (Exception ex)
		{
			OF2lTCDs3CG("[Canvas] LineXyz that bai: " + ex.Message);
			return null;
		}
	}

	public void Polygon(IEnumerable<TrussPoint2D> pts, bool close, GraphicsStyle style)
	{
		if (pts == null)
		{
			return;
		}
		List<TrussPoint2D> list = pts.ToList();
		if (list.Count >= 2)
		{
			for (int i = 0; i < list.Count - 1; i++)
			{
				Line(list[i], list[i + 1], style);
			}
			if (close && list.Count > 2)
			{
				Line(list[list.Count - 1], list[0], style);
			}
		}
	}

	public void YqRlcdwTfLa(double double_0, double double_1, double double_2, double double_3, GraphicsStyle graphicsStyle_0)
	{
		XYZ xYZ = rVtlcFFDDu5(double_0, double_1);
		XYZ xYZ2 = rVtlcFFDDu5(double_0 + double_2, double_1);
		XYZ xYZ3 = rVtlcFFDDu5(double_0 + double_2, double_1 + double_3);
		XYZ xYZ4 = rVtlcFFDDu5(double_0, double_1 + double_3);
		zG9lcYNGxh8(xYZ, xYZ2, graphicsStyle_0);
		zG9lcYNGxh8(xYZ2, xYZ3, graphicsStyle_0);
		zG9lcYNGxh8(xYZ3, xYZ4, graphicsStyle_0);
		zG9lcYNGxh8(xYZ4, xYZ, graphicsStyle_0);
	}

	public void wrnlcpnQGac(TrussPoint2D trussPoint2D_0, TrussPoint2D trussPoint2D_1, int int_4, double double_0 = 2.2, double double_1 = 2.0, GraphicsStyle graphicsStyle_0 = null)
	{
		double num = trussPoint2D_1.X - trussPoint2D_0.X;
		double num2 = trussPoint2D_1.Y - trussPoint2D_0.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (!(num3 >= 1E-06))
		{
			return;
		}
		double num4 = num / num3;
		double num5 = num2 / num3;
		double num6 = (0.0 - num5) * (double)int_4;
		double num7 = num4 * (double)int_4;
		double num8 = EltlcoWfxSA(double_0) * 304.8;
		double num9 = EltlcoWfxSA(double_1) * 304.8;
		if (!(num8 >= 1E-06))
		{
			return;
		}
		int num10 = (int)Math.Floor(num3 / num8);
		if (num10 < 1)
		{
			return;
		}
		if (num10 > 400)
		{
			num10 = 400;
			num8 = num3 / 400.0;
		}
		double num11 = num4 * 0.5 + num6 * 0.866;
		double num12 = num5 * 0.5 + num7 * 0.866;
		GraphicsStyle style = graphicsStyle_0 ?? YaKlTL9rQkH?.sGdlc1WncNE;
		for (int i = 0; i <= num10; i++)
		{
			double num13 = (double)i * num8;
			if (!(num13 <= num3))
			{
				break;
			}
			TrussPoint2D a = new TrussPoint2D(trussPoint2D_0.X + num4 * num13, trussPoint2D_0.Y + num5 * num13);
			Line(b: new TrussPoint2D(a.X + num11 * num9, a.Y + num12 * num9), a: a, style: style);
		}
	}

	public void BreakLine(TrussPoint2D center, double dirRad, double widthMm, GraphicsStyle style = null)
	{
		double num = Math.Cos(dirRad);
		double num2 = Math.Sin(dirRad);
		double num3 = 0.0 - num2;
		double num4 = num;
		double num5 = widthMm / 2.0;
		double num6 = EltlcoWfxSA(1.6) * 304.8;
		GraphicsStyle style2 = style ?? YaKlTL9rQkH?.sGdlc1WncNE;
		TrussPoint2D a = new TrussPoint2D(center.X + num3 * num5, center.Y + num4 * num5);
		TrussPoint2D trussPoint2D2 = new TrussPoint2D(center.X + num3 * num5 * 0.25, center.Y + num4 * num5 * 0.25);
		TrussPoint2D trussPoint2D3 = new TrussPoint2D(trussPoint2D2.X + num * num6, trussPoint2D2.Y + num2 * num6);
		TrussPoint2D trussPoint2D4 = new TrussPoint2D(center.X - num3 * num5 * 0.25 - num * num6, center.Y - num4 * num5 * 0.25 - num2 * num6);
		TrussPoint2D trussPoint2D5 = new TrussPoint2D(center.X - num3 * num5 * 0.25, center.Y - num4 * num5 * 0.25);
		TrussPoint2D b = new TrussPoint2D(center.X - num3 * num5, center.Y - num4 * num5);
		Line(a, trussPoint2D2, style2);
		Line(trussPoint2D2, trussPoint2D3, style2);
		Line(trussPoint2D3, trussPoint2D4, style2);
		Line(trussPoint2D4, trussPoint2D5, style2);
		Line(trussPoint2D5, b, style2);
	}

	public void HOolctEc8rq(TrussPoint2D trussPoint2D_0, double double_0, IReadOnlyList<double> ireadOnlyList_0, double double_1)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count < 2 || YaKlTL9rQkH?.TLulcgcmyTL == null)
		{
			return;
		}
		List<double> list = (from v in ireadOnlyList_0.Distinct()
			orderby v
			select v).ToList();
		if (list.Count < 2)
		{
			return;
		}
		double num = Math.Cos(double_0);
		double num2 = Math.Sin(double_0);
		double num3 = 0.0 - num2;
		double num4 = num;
		double num5 = EltlcoWfxSA(2.0) * 304.8;
		sx0YNGJBjIs724ejdYMW sx0YNGJBjIs724ejdYMW2 = new sx0YNGJBjIs724ejdYMW();
		foreach (double item in list)
		{
			double num6 = trussPoint2D_0.X + num * item + num3 * double_1;
			double num7 = trussPoint2D_0.Y + num2 * item + num4 * double_1;
			sx0YNGJBjIs724ejdYMW2.GY8JBN15PtD.Add(new XYZ[2]
			{
				V7MlckuFoTi(num6 + num3 * num5, num7 + num4 * num5),
				V7MlckuFoTi(num6 - num3 * num5, num7 - num4 * num5)
			});
		}
		sx0YNGJBjIs724ejdYMW2.A = V7MlckuFoTi(trussPoint2D_0.X + num * list.First() + num3 * double_1, trussPoint2D_0.Y + num2 * list.First() + num4 * double_1);
		sx0YNGJBjIs724ejdYMW2.B = V7MlckuFoTi(trussPoint2D_0.X + num * list.Last() + num3 * double_1, trussPoint2D_0.Y + num2 * list.Last() + num4 * double_1);
		H7MlTjo3S0A.Add(sx0YNGJBjIs724ejdYMW2);
	}

	public int XKdlczNoeAa()
	{
		if (H7MlTjo3S0A.Count == 0)
		{
			return 0;
		}
		if (YaKlTL9rQkH?.TLulcgcmyTL != null)
		{
			Element element = ((YaKlTL9rQkH.fIvlcOaDttJ != ElementId.InvalidElementId) ? vKylTHfr32L.GetElement(YaKlTL9rQkH.fIvlcOaDttJ) : null);
			foreach (sx0YNGJBjIs724ejdYMW item in H7MlTjo3S0A)
			{
				foreach (XYZ[] item2 in item.GY8JBN15PtD)
				{
					try
					{
						if (!(item2[0].DistanceTo(item2[1]) >= 1E-07))
						{
							continue;
						}
						DetailCurve detailCurve = vKylTHfr32L.Create.NewDetailCurve((View)pKFlTUjX11t, Autodesk.Revit.DB.Line.CreateBound(item2[0], item2[1]));
						if (detailCurve != null)
						{
							if (element != null)
							{
								detailCurve.LineStyle = element;
							}
							item.Y1cJBcPr1pm.Add(detailCurve);
						}
					}
					catch (Exception ex)
					{
						OF2lTCDs3CG("[Canvas] Tao net an that bai: " + ex.Message);
					}
				}
			}
			vKylTHfr32L.Regenerate();
			int num = 0;
			foreach (sx0YNGJBjIs724ejdYMW item3 in H7MlTjo3S0A)
			{
				ReferenceArray referenceArray = new ReferenceArray();
				int num2 = 0;
				foreach (DetailCurve item4 in item3.Y1cJBcPr1pm)
				{
					Reference reference = VfSlTs8FG9T(item4);
					if (reference != null)
					{
						referenceArray.Append(reference);
						num2++;
					}
				}
				if (num2 < 2)
				{
					continue;
				}
				try
				{
					if (vKylTHfr32L.Create.NewDimension((View)pKFlTUjX11t, Autodesk.Revit.DB.Line.CreateBound(item3.A, item3.B), referenceArray, (DimensionType)YaKlTL9rQkH.TLulcgcmyTL) != null)
					{
						CreatedDims++;
						num++;
					}
				}
				catch (Exception ex2)
				{
					OF2lTCDs3CG("[Canvas] NewDimension that bai: " + ex2.Message);
				}
			}
			OF2lTCDs3CG($"[Canvas] Flush {num}/{H7MlTjo3S0A.Count} kich thuoc, 1 lan Regenerate");
			H7MlTjo3S0A.Clear();
			return num;
		}
		H7MlTjo3S0A.Clear();
		return 0;
	}

	public TextNote Text(XYZ at, string s, HorizontalTextAlignment h = HorizontalTextAlignment.Left, VerticalTextAlignment v = VerticalTextAlignment.Bottom, double rotationRad = 0.0)
	{
		if (string.IsNullOrEmpty(s) || YaKlTL9rQkH?.d19lcqIVuH9 == null)
		{
			return null;
		}
		try
		{
			TextNoteOptions textNoteOptions = new TextNoteOptions(((Element)YaKlTL9rQkH.d19lcqIVuH9).Id)
			{
				HorizontalAlignment = h,
				VerticalAlignment = v
			};
			if (!(Math.Abs(rotationRad) <= 1E-09))
			{
				try
				{
					textNoteOptions.Rotation = rotationRad;
				}
				catch
				{
				}
			}
			TextNote textNote = TextNote.Create(vKylTHfr32L, ((Element)pKFlTUjX11t).Id, at, s, textNoteOptions);
			if (textNote != null)
			{
				CreatedTexts++;
			}
			return textNote;
		}
		catch (Exception ex)
		{
			OF2lTCDs3CG("[Canvas] Text '" + s + "' that bai: " + ex.Message);
			return null;
		}
	}

	public TextNote U4UlTVgHAQm(double double_0, double double_1, string string_0, HorizontalTextAlignment horizontalTextAlignment_0 = HorizontalTextAlignment.Left, VerticalTextAlignment verticalTextAlignment_0 = VerticalTextAlignment.Bottom, double double_2 = 0.0)
	{
		return Text(rVtlcFFDDu5(double_0, double_1), string_0, horizontalTextAlignment_0, verticalTextAlignment_0, double_2);
	}

	public FilledRegion Fill(IEnumerable<TrussPoint2D> pts)
	{
		if (YaKlTL9rQkH == null || YaKlTL9rQkH.vv9lcaqisfX == ElementId.InvalidElementId)
		{
			return null;
		}
		try
		{
			List<TrussPoint2D> list = pts?.ToList();
			if (list == null || list.Count < 3)
			{
				return null;
			}
			List<Curve> list2 = new List<Curve>();
			for (int i = 0; i < list.Count; i++)
			{
				XYZ xYZ = ndhlcAns3rs(list[i]);
				XYZ xYZ2 = ndhlcAns3rs(list[(i + 1) % list.Count]);
				if (xYZ.DistanceTo(xYZ2) >= 1E-07)
				{
					list2.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ, xYZ2));
				}
			}
			if (list2.Count >= 3)
			{
				CurveLoop item = CurveLoop.Create(list2);
				FilledRegion filledRegion = FilledRegion.Create(vKylTHfr32L, YaKlTL9rQkH.vv9lcaqisfX, ((Element)pKFlTUjX11t).Id, new List<CurveLoop> { item });
				if (filledRegion != null)
				{
					CreatedRegions++;
				}
				return filledRegion;
			}
			return null;
		}
		catch (Exception ex)
		{
			OF2lTCDs3CG("[Canvas] Fill that bai: " + ex.Message);
			return null;
		}
	}

	public void oCrlTn3Oux0(IReadOnlyList<double> ireadOnlyList_0, double double_0, bool bool_0)
	{
		if (ireadOnlyList_0 == null || ireadOnlyList_0.Count < 2)
		{
			return;
		}
		if (YaKlTL9rQkH?.TLulcgcmyTL != null)
		{
			List<double> list = (from v in ireadOnlyList_0.Distinct()
				orderby v
				select v).ToList();
			if (list.Count < 2)
			{
				return;
			}
			double num = EltlcoWfxSA(2.0) * 304.8;
			sx0YNGJBjIs724ejdYMW sx0YNGJBjIs724ejdYMW2 = new sx0YNGJBjIs724ejdYMW();
			foreach (double item in list)
			{
				sx0YNGJBjIs724ejdYMW2.GY8JBN15PtD.Add((!bool_0) ? new XYZ[2]
				{
					V7MlckuFoTi(item, double_0 - num),
					V7MlckuFoTi(item, double_0 + num)
				} : new XYZ[2]
				{
					V7MlckuFoTi(double_0 - num, item),
					V7MlckuFoTi(double_0 + num, item)
				});
			}
			sx0YNGJBjIs724ejdYMW2.A = ((!bool_0) ? V7MlckuFoTi(list.First(), double_0) : V7MlckuFoTi(double_0, list.First()));
			sx0YNGJBjIs724ejdYMW2.B = ((!bool_0) ? V7MlckuFoTi(list.Last(), double_0) : V7MlckuFoTi(double_0, list.Last()));
			H7MlTjo3S0A.Add(sx0YNGJBjIs724ejdYMW2);
		}
		else
		{
			OF2lTCDs3CG("[Canvas] Khong co DimensionType -> bo qua chuoi kich thuoc.");
		}
	}

	private Reference VfSlTs8FG9T(DetailCurve detailCurve_0)
	{
		try
		{
			Options options = new Options
			{
				View = (vKylTHfr32L.GetElement(detailCurve_0.OwnerViewId) as View),
				ComputeReferences = true
			};
			GeometryElement geometryElement = ((Element)detailCurve_0).get_Geometry(options);
			if (geometryElement == null)
			{
				return null;
			}
			foreach (GeometryObject item in geometryElement)
			{
				Line line = item as Line;
				if (line?.Reference != null)
				{
					return line.Reference;
				}
				Curve curve = item as Curve;
				if (curve?.Reference == null)
				{
					continue;
				}
				return curve.Reference;
			}
		}
		catch (Exception ex)
		{
			OF2lTCDs3CG("[Canvas] GetDetailCurveReference that bai: " + ex.Message);
		}
		return null;
	}

	internal static bool qJaMflQByewfkKQgH0EU()
	{
		return INSpndQBIfKm2e5SEJBl == null;
	}
}

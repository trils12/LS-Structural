using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using Autodesk.Revit.DB;
using HtStructural.Addin.Services.DraftingExport;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

using Parameter = Autodesk.Revit.DB.Parameter;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public sealed class RevitDraftingRenderer
{
	private sealed class Jg96Xv3cBNxjSZwP8gKg
	{
		[CompilerGenerated]
		private ElementId iBo3cGlQoP5;

		[CompilerGenerated]
		private GraphicsStyle lnp3chTq2MV;

		[CompilerGenerated]
		private string bIU3cweMSXf = "";

		[CompilerGenerated]
		private readonly List<Tuple<CurveLoop, Rect, List<Curve>, bool>> LSo3cQad37p = new List<Tuple<CurveLoop, Rect, List<Curve>, bool>>();

		private static object xwA0mwrg7HmM58ivaQyS;

		public ElementId TypeId
		{
			[CompilerGenerated]
			get
			{
				return iBo3cGlQoP5;
			}
			[CompilerGenerated]
			set
			{
				iBo3cGlQoP5 = value;
			}
		}

		public GraphicsStyle EdgeStyle
		{
			[CompilerGenerated]
			get
			{
				return lnp3chTq2MV;
			}
			[CompilerGenerated]
			set
			{
				lnp3chTq2MV = value;
			}
		}

		public string OwnerKey
		{
			[CompilerGenerated]
			get
			{
				return bIU3cweMSXf;
			}
			[CompilerGenerated]
			set
			{
				bIU3cweMSXf = value;
			}
		}

		public List<Tuple<CurveLoop, Rect, List<Curve>, bool>> Items
		{
			[CompilerGenerated]
			get
			{
				return LSo3cQad37p;
			}
		}

		internal static bool KtxWN6rgOANr1LrAJRnx()
		{
			return xwA0mwrg7HmM58ivaQyS == null;
		}
	}

	private sealed class tIaQV03c6GGL6JEqAqDr
	{
		public SceneDimension Dim;

		public bool oyk3crZutac;

		public double lmC3cXvMLHL;

		public double End;

		internal static object sZUIHrrggTeknXAkQlfu;

		internal static bool tuQTQXrgaIQm9Ba1gaSd()
		{
			return sZUIHrrggTeknXAkQlfu == null;
		}
	}

	private sealed class h1sAp23c0HxhlZ94bgOq
	{
		private readonly Document ikA3caHbyUB;

		private readonly double v8N3cKUUeP5;

		[CompilerGenerated]
		private GraphicsStyle m2q3cEg9gdl;

		private readonly Dictionary<string, GraphicsStyle> cOg3c4aI3Qk = new Dictionary<string, GraphicsStyle>(StringComparer.OrdinalIgnoreCase);

		private readonly Dictionary<string, ElementId> VIc3coZ4PY7 = new Dictionary<string, ElementId>(StringComparer.OrdinalIgnoreCase);

		private readonly Dictionary<string, ElementId> JbI3ckUipk9 = new Dictionary<string, ElementId>(StringComparer.OrdinalIgnoreCase);

		private readonly Dictionary<string, ElementId> hmR3cA1wYiy = new Dictionary<string, ElementId>(StringComparer.OrdinalIgnoreCase);

		private readonly Dictionary<string, ElementId> BRn3cFU6NAT = new Dictionary<string, ElementId>(StringComparer.OrdinalIgnoreCase);

		private Dictionary<string, Tuple<int, string>> sNH3cYPtYix;

		private ElementId Vwg3cdqmUP7;

		internal static object Y6Gm4UrgEwkSIoVssURx;

		public GraphicsStyle InvisibleStyle
		{
			[CompilerGenerated]
			get
			{
				return m2q3cEg9gdl;
			}
			[CompilerGenerated]
			private set
			{
				m2q3cEg9gdl = value;
			}
		}

		public h1sAp23c0HxhlZ94bgOq(Document document_1, double double_1)
		{
			ikA3caHbyUB = document_1;
			v8N3cKUUeP5 = double_1;
		}

		public void XRw3c28MO4H()
		{
			sNH3cYPtYix = new Dictionary<string, Tuple<int, string>>(StringComparer.OrdinalIgnoreCase);
			foreach (Tuple<string, int, string> item in DrawingStyleStorage.BgmnQXtDAcD())
			{
				sNH3cYPtYix[item.Item1] = Tuple.Create(item.Item2, item.Item3 ?? "");
			}
			try
			{
				InvisibleStyle = Category.GetCategory(ikA3caHbyUB, BuiltInCategory.OST_InvisibleLines)?.GetGraphicsStyle(GraphicsStyleType.Projection);
			}
			catch
			{
			}
			if (InvisibleStyle == null)
			{
				try
				{
					foreach (Category subCategory in ikA3caHbyUB.Settings.Categories.get_Item(BuiltInCategory.OST_Lines).SubCategories)
					{
						if (subCategory.Id.bqynAg4Pog4() == -2000064 || subCategory.Name.IndexOf("Invisible", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							InvisibleStyle = subCategory.GetGraphicsStyle(GraphicsStyleType.Projection);
							break;
						}
					}
				}
				catch
				{
				}
			}
			foreach (string item2 in sNH3cYPtYix.Keys.ToList())
			{
				htJ3c8gYYCU(item2, "SOLID");
			}
		}

		private Tuple<int, string> XEg3cfvm2L0(string string_0)
		{
			if (sNH3cYPtYix == null || !sNH3cYPtYix.TryGetValue(string_0 ?? "", out var value))
			{
				if (!DrawingStyleStorage.DvCnQWRyGrH.TryGetValue(string_0 ?? "", out var value2))
				{
					return Tuple.Create(7, "");
				}
				return Tuple.Create(value2.Item1, (!(value2.Item2 == "Continuous")) ? value2.Item2 : "");
			}
			return value;
		}

		public static Autodesk.Revit.DB.Color tZ53cIy9K59(int int_0)
		{
			switch (int_0)
			{
			case 9:
				return new Autodesk.Revit.DB.Color(192, 192, 192);
			default:
			{
				System.Windows.Media.Color color = DrawingStyleStorage.xOsnQ0mL9DK(int_0);
				return new Autodesk.Revit.DB.Color(color.R, color.G, color.B);
			}
			case 1:
				return new Autodesk.Revit.DB.Color(byte.MaxValue, 0, 0);
			case 2:
				return new Autodesk.Revit.DB.Color(byte.MaxValue, byte.MaxValue, 0);
			case 3:
				return new Autodesk.Revit.DB.Color(0, byte.MaxValue, 0);
			case 4:
				return new Autodesk.Revit.DB.Color(0, byte.MaxValue, byte.MaxValue);
			case 5:
				return new Autodesk.Revit.DB.Color(0, 0, byte.MaxValue);
			case 6:
				return new Autodesk.Revit.DB.Color(byte.MaxValue, 0, byte.MaxValue);
			case 7:
				return new Autodesk.Revit.DB.Color(0, 0, 0);
			case 8:
				return new Autodesk.Revit.DB.Color(128, 128, 128);
			}
		}

		private static int gq13cy5JvSg(string string_0)
		{
			string text = (string_0 ?? "").ToLowerInvariant();
			if (!text.Contains("thep chu"))
			{
				if (!text.Contains("thep dai"))
				{
					if (!text.Contains("net khung"))
					{
						if (!text.Contains("net thay") && !(text == "ht_cot"))
						{
							if (!text.Contains("name"))
							{
								return 1;
							}
							return 2;
						}
						return 3;
					}
					return 4;
				}
				return 3;
			}
			return 5;
		}

		private static int I7w3cSdu6vx(Autodesk.Revit.DB.Color color_0)
		{
			return color_0.Red + (color_0.Green << 8) + (color_0.Blue << 16);
		}

		private static void vlK3cWHZVyT(Element element_0, BuiltInParameter builtInParameter_0, object object_1)
		{
			try
			{
				Parameter parameter = element_0.get_Parameter(builtInParameter_0);
				if (parameter == null || parameter.IsReadOnly)
				{
					return;
				}
				if (!(object_1 is double value))
				{
					if (object_1 is int value2)
					{
						parameter.Set(value2);
					}
					else if (object_1 is string value3)
					{
						parameter.Set(value3);
					}
					else if (object_1 is ElementId value4)
					{
						parameter.Set(value4);
					}
				}
				else
				{
					parameter.Set(value);
				}
			}
			catch
			{
			}
		}

		public GraphicsStyle htJ3c8gYYCU(string string_0, string string_1, bool bool_0 = false)
		{
			string_0 = (string.IsNullOrWhiteSpace(string_0) ? "HT_net thay" : string_0);
			Tuple<int, string> tuple = XEg3cfvm2L0(string_0);
			string text = (tuple.Item2 ?? "").ToUpperInvariant();
			string text2 = (string_1 ?? "SOLID").ToUpperInvariant();
			string text3 = "";
			if (!string.IsNullOrEmpty(text) || (!(text2 == "DASHED") && !(text2 == "CENTER")))
			{
				if (bool_0 && !string.IsNullOrEmpty(text) && text != "CONTINUOUS" && text2 != "DASHED" && text2 != "CENTER")
				{
					text = "";
					text3 = " (SOLID)";
				}
			}
			else
			{
				text = ((text2 == "DASHED") ? "HIDDEN" : "CENTER");
				text3 = ((!(text2 == "DASHED")) ? " (CENTER)" : " (DASH)");
			}
			string text4 = string_0 + text3;
			if (!cOg3c4aI3Qk.TryGetValue(text4, out var value))
			{
				GraphicsStyle graphicsStyle = null;
				try
				{
					Category category = ikA3caHbyUB.Settings.Categories.get_Item(BuiltInCategory.OST_Lines);
					Category category2 = null;
					foreach (Category subCategory in category.SubCategories)
					{
						if (string.Equals(subCategory.Name, text4, StringComparison.OrdinalIgnoreCase))
						{
							category2 = subCategory;
							break;
						}
					}
					if (category2 == null)
					{
						category2 = ikA3caHbyUB.Settings.Categories.NewSubcategory(category, text4);
						category2.LineColor = tZ53cIy9K59(tuple.Item1);
						category2.SetLineWeight(gq13cy5JvSg(string_0), GraphicsStyleType.Projection);
						ElementId elementId = dnQ3c5gpfeB(text);
						if (elementId != ElementId.InvalidElementId)
						{
							category2.SetLinePatternId(elementId, GraphicsStyleType.Projection);
						}
					}
					graphicsStyle = category2.GetGraphicsStyle(GraphicsStyleType.Projection);
				}
				catch (Exception)
				{
				}
				cOg3c4aI3Qk[text4] = graphicsStyle;
				return graphicsStyle;
			}
			return value;
		}

		private ElementId dnQ3c5gpfeB(string string_0)
		{
			if (string.IsNullOrEmpty(string_0) || string_0 == "CONTINUOUS")
			{
				return ElementId.InvalidElementId;
			}
			object obj2;
			if (!BRn3cFU6NAT.TryGetValue(string_0, out var value))
			{
				string VFXhJnRpZ0j = "HT_" + string_0;
				LinePatternElement linePatternElement = new FilteredElementCollector(ikA3caHbyUB).OfClass(typeof(LinePatternElement)).Cast<LinePatternElement>().FirstOrDefault((LinePatternElement p) => string.Equals(p.Name, VFXhJnRpZ0j, StringComparison.OrdinalIgnoreCase));
				if (linePatternElement == null)
				{
					double[] array;
					LinePatternSegmentType[] array2;
					if (!string_0.Contains("CENTER"))
					{
						array = new double[2] { 2.5, 1.25 };
						array2 = new LinePatternSegmentType[2]
						{
							LinePatternSegmentType.Dash,
							LinePatternSegmentType.Space
						};
					}
					else
					{
						array = new double[4] { 8.0, 1.6, 1.6, 1.6 };
						array2 = new LinePatternSegmentType[4]
						{
							LinePatternSegmentType.Dash,
							LinePatternSegmentType.Space,
							LinePatternSegmentType.Dash,
							LinePatternSegmentType.Space
						};
					}
					LinePattern linePattern = new LinePattern(VFXhJnRpZ0j);
					List<LinePatternSegment> list = new List<LinePatternSegment>();
					for (int num = 0; num < array.Length; num++)
					{
						list.Add(new LinePatternSegment(array2[num], array[num] / 304.8));
					}
					linePattern.SetSegments(list);
					try
					{
						linePatternElement = LinePatternElement.Create(ikA3caHbyUB, linePattern);
					}
					catch
					{
					}
				}
				if (linePatternElement != null)
				{
					obj2 = linePatternElement.Id;
					if (obj2 != null)
					{
						goto IL_0029;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = ElementId.InvalidElementId;
				goto IL_0029;
			}
			return value;
			IL_0029:
			value = (ElementId)obj2;
			BRn3cFU6NAT[string_0] = value;
			return value;
		}

		public ElementId pYn3cu7fVei(double double_1, string string_0)
		{
			string_0 = (string.IsNullOrWhiteSpace(string_0) ? "HT_text" : string_0);
			double num = Math.Round(double_1 * 10.0) / 10.0;
			string dsFhJHaj8hZ = string.Format(CultureInfo.InvariantCulture, "HT {0:0.0}mm x{1:0.0#} {2} - {3}", num, 0.8, "Arial", string_0);
			if (VIc3coZ4PY7.TryGetValue(dsFhJHaj8hZ, out var value))
			{
				return value;
			}
			List<TextNoteType> list = new FilteredElementCollector(ikA3caHbyUB).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().ToList();
			TextNoteType textNoteType = list.FirstOrDefault((TextNoteType x) => string.Equals(x.Name, dsFhJHaj8hZ, StringComparison.OrdinalIgnoreCase));
			if (textNoteType == null && list.Count > 0)
			{
				textNoteType = list[0].Duplicate(dsFhJHaj8hZ) as TextNoteType;
				if (textNoteType != null)
				{
					vlK3cWHZVyT(textNoteType, BuiltInParameter.TEXT_SIZE, num / 304.8);
					vlK3cWHZVyT(textNoteType, BuiltInParameter.TEXT_FONT, "Arial");
					vlK3cWHZVyT(textNoteType, BuiltInParameter.TEXT_WIDTH_SCALE, 0.8);
					vlK3cWHZVyT(textNoteType, BuiltInParameter.LINE_COLOR, I7w3cSdu6vx(tZ53cIy9K59(XEg3cfvm2L0(string_0).Item1)));
					vlK3cWHZVyT(textNoteType, BuiltInParameter.TEXT_BACKGROUND, 1);
					vlK3cWHZVyT(textNoteType, BuiltInParameter.TEXT_BOX_VISIBILITY, 0);
					vlK3cWHZVyT(textNoteType, BuiltInParameter.LEADER_OFFSET_SHEET, 0.0);
					vlK3cWHZVyT(textNoteType, BuiltInParameter.TEXT_STYLE_BOLD, 0);
					vlK3cWHZVyT(textNoteType, BuiltInParameter.TEXT_STYLE_ITALIC, 0);
					vlK3cWHZVyT(textNoteType, BuiltInParameter.TEXT_STYLE_UNDERLINE, 0);
					vlK3cWHZVyT(textNoteType, BuiltInParameter.LINE_PEN, 1);
				}
			}
			object obj;
			if (textNoteType != null)
			{
				obj = textNoteType.Id;
				if (obj != null)
				{
					goto IL_023c;
				}
			}
			else
			{
				obj = null;
			}
			obj = ElementId.InvalidElementId;
			goto IL_023c;
			IL_023c:
			value = (ElementId)obj;
			VIc3coZ4PY7[dsFhJHaj8hZ] = value;
			return value;
		}

		public ElementId Fw53c1up2ec(string string_0)
		{
			string_0 = (string.IsNullOrWhiteSpace(string_0) ? "HT_dim" : string_0);
			string H2vhJLJKmKD = string.Format(CultureInfo.InvariantCulture, "HT_dim {0:0.0}mm x{1:0.0#} - {2}", DimTextMm, 0.8, string_0);
			object obj2;
			if (!JbI3ckUipk9.TryGetValue(H2vhJLJKmKD, out var value))
			{
				List<DimensionType> list = (from DimensionType x in new FilteredElementCollector(ikA3caHbyUB).OfClass(typeof(DimensionType))
					where x.StyleType == DimensionStyleType.Linear
					select x).ToList();
				DimensionType dimensionType = list.FirstOrDefault((DimensionType x) => string.Equals(x.Name, H2vhJLJKmKD, StringComparison.OrdinalIgnoreCase));
				if (dimensionType == null && list.Count > 0)
				{
					try
					{
						dimensionType = list[0].Duplicate(H2vhJLJKmKD) as DimensionType;
					}
					catch
					{
						dimensionType = null;
					}
					if (dimensionType != null)
					{
						vlK3cWHZVyT(dimensionType, BuiltInParameter.TEXT_SIZE, DimTextMm / 304.8);
						vlK3cWHZVyT(dimensionType, BuiltInParameter.TEXT_FONT, "Arial");
						vlK3cWHZVyT(dimensionType, BuiltInParameter.TEXT_WIDTH_SCALE, 0.8);
						vlK3cWHZVyT(dimensionType, BuiltInParameter.LINE_COLOR, I7w3cSdu6vx(new Autodesk.Revit.DB.Color(0, 0, 0)));
						vlK3cWHZVyT(dimensionType, BuiltInParameter.LINE_PEN, 1);
						vlK3cWHZVyT(dimensionType, BuiltInParameter.TEXT_BACKGROUND, 1);
						vlK3cWHZVyT(dimensionType, BuiltInParameter.TEXT_DIST_TO_LINE, 1.0 / 381.0);
						ElementId elementId = Iuk3c7Y3vmG();
						if (elementId != ElementId.InvalidElementId)
						{
							vlK3cWHZVyT(dimensionType, BuiltInParameter.DIM_LEADER_ARROWHEAD, elementId);
						}
					}
				}
				if (dimensionType != null)
				{
					vlK3cWHZVyT(dimensionType, BuiltInParameter.LINE_COLOR, I7w3cSdu6vx(new Autodesk.Revit.DB.Color(0, 0, 0)));
					vlK3cWHZVyT(dimensionType, BuiltInParameter.DIM_WITNS_LINE_CNTRL, 1);
					vlK3cWHZVyT(dimensionType, BuiltInParameter.DIM_WITNS_LINE_EXTENSION_BELOW, 5.0 / 762.0);
					vlK3cWHZVyT(dimensionType, BuiltInParameter.WITNS_LINE_EXTENSION, 0.0032808398950131233);
					vlK3cWHZVyT(dimensionType, BuiltInParameter.WITNS_LINE_GAP_TO_ELT, 0.0);
					vlK3cWHZVyT(dimensionType, BuiltInParameter.DIM_LINE_EXTENSION, 0.0);
				}
				if (dimensionType != null)
				{
					obj2 = dimensionType.Id;
					if (obj2 != null)
					{
						goto IL_018e;
					}
				}
				else
				{
					obj2 = null;
				}
				obj2 = ElementId.InvalidElementId;
				goto IL_018e;
			}
			return value;
			IL_018e:
			value = (ElementId)obj2;
			JbI3ckUipk9[H2vhJLJKmKD] = value;
			return value;
		}

		private ElementId Iuk3c7Y3vmG()
		{
			try
			{
				List<ElementType> source = (from ElementType t in new FilteredElementCollector(ikA3caHbyUB).OfClass(typeof(ElementType))
					where ((Element)t).get_Parameter(BuiltInParameter.ARROW_TYPE) != null
					select t).ToList();
				ElementType? elementType = source.FirstOrDefault((ElementType a) => a.Name.IndexOf("Diagonal 3", StringComparison.OrdinalIgnoreCase) >= 0);
				if (elementType == null)
				{
					elementType = source.FirstOrDefault((ElementType a) => a.Name.IndexOf("Diagonal", StringComparison.OrdinalIgnoreCase) >= 0);
					if (elementType == null)
					{
						elementType = source.FirstOrDefault((ElementType a) => a.Name.IndexOf("Tick", StringComparison.OrdinalIgnoreCase) >= 0);
						if (elementType != null)
						{
							goto IL_00ad;
						}
					}
					else if (elementType != null)
					{
						goto IL_00ad;
					}
				}
				else if (elementType != null)
				{
					goto IL_00ad;
				}
				object obj = null;
				goto IL_00bc;
				IL_00e2:
				return (ElementId)obj;
				IL_00ad:
				obj = elementType.Id;
				if (obj == null)
				{
					goto IL_00bc;
				}
				goto IL_00e2;
				IL_00bc:
				obj = ElementId.InvalidElementId;
				goto IL_00e2;
			}
			catch
			{
				return ElementId.InvalidElementId;
			}
		}

		public ElementId Rtq3cOnMUoh(string string_0)
		{
			string_0 = ((!string.IsNullOrWhiteSpace(string_0)) ? string_0 : "HT_net thay");
			string dymhJeREsGJ = "HT_Solid - " + string_0;
			if (hmR3cA1wYiy.TryGetValue(dymhJeREsGJ, out var value))
			{
				return value;
			}
			List<FilledRegionType> list = new FilteredElementCollector(ikA3caHbyUB).OfClass(typeof(FilledRegionType)).Cast<FilledRegionType>().ToList();
			FilledRegionType filledRegionType = list.FirstOrDefault((FilledRegionType x) => string.Equals(x.Name, dymhJeREsGJ, StringComparison.OrdinalIgnoreCase)) ?? list.FirstOrDefault((FilledRegionType x) => string.Equals(x.Name, string_0, StringComparison.OrdinalIgnoreCase));
			if (filledRegionType == null && list.Count > 0)
			{
				try
				{
					FillPatternElement fillPatternElement = new FilteredElementCollector(ikA3caHbyUB).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement f) => f.GetFillPattern().IsSolidFill);
					filledRegionType = list[0].Duplicate(dymhJeREsGJ) as FilledRegionType;
					if (filledRegionType != null && fillPatternElement != null)
					{
						filledRegionType.ForegroundPatternId = fillPatternElement.Id;
						filledRegionType.ForegroundPatternColor = tZ53cIy9K59(XEg3cfvm2L0(string_0).Item1);
						filledRegionType.BackgroundPatternId = ElementId.InvalidElementId;
						filledRegionType.IsMasking = false;
						filledRegionType.LineWeight = 1;
					}
				}
				catch
				{
					filledRegionType = null;
				}
			}
			object obj2;
			if (filledRegionType == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = filledRegionType.Id;
				if (obj2 != null)
				{
					goto IL_018d;
				}
			}
			obj2 = ElementId.InvalidElementId;
			goto IL_018d;
			IL_018d:
			value = (ElementId)obj2;
			hmR3cA1wYiy[dymhJeREsGJ] = value;
			return value;
		}

		public ElementId w4t3cqPkKET(string string_0)
		{
			string bS6hJxALLnx = "HT_Hatch_Gach_45";
			if (hmR3cA1wYiy.TryGetValue(bS6hJxALLnx, out var value))
			{
				return value;
			}
			List<FilledRegionType> list = new FilteredElementCollector(ikA3caHbyUB).OfClass(typeof(FilledRegionType)).Cast<FilledRegionType>().ToList();
			FilledRegionType filledRegionType = list.FirstOrDefault((FilledRegionType x) => string.Equals(x.Name, bS6hJxALLnx, StringComparison.OrdinalIgnoreCase));
			if (filledRegionType == null && list.Count > 0)
			{
				try
				{
					FillPatternElement fillPatternElement = new FilteredElementCollector(ikA3caHbyUB).OfClass(typeof(FillPatternElement)).Cast<FillPatternElement>().FirstOrDefault((FillPatternElement f) => string.Equals(f.Name, bS6hJxALLnx, StringComparison.OrdinalIgnoreCase));
					if (fillPatternElement == null)
					{
						using FillPattern fillPattern = new FillPattern(bS6hJxALLnx, FillPatternTarget.Drafting, FillPatternHostOrientation.ToView, Math.PI / 4.0, 0.007217847769028871);
						fillPatternElement = FillPatternElement.Create(ikA3caHbyUB, fillPattern);
					}
					filledRegionType = list[0].Duplicate(bS6hJxALLnx) as FilledRegionType;
					if (filledRegionType != null && fillPatternElement != null)
					{
						filledRegionType.ForegroundPatternId = fillPatternElement.Id;
						filledRegionType.ForegroundPatternColor = tZ53cIy9K59(XEg3cfvm2L0(string_0).Item1);
						filledRegionType.BackgroundPatternId = ElementId.InvalidElementId;
						filledRegionType.IsMasking = false;
						filledRegionType.LineWeight = 1;
					}
				}
				catch
				{
					filledRegionType = null;
				}
			}
			object obj2;
			if (filledRegionType != null)
			{
				obj2 = filledRegionType.Id;
				if (obj2 != null)
				{
					goto IL_019a;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = ElementId.InvalidElementId;
			goto IL_019a;
			IL_019a:
			value = (ElementId)obj2;
			hmR3cA1wYiy[bS6hJxALLnx] = value;
			return value;
		}

		public ElementId XlR3cgrK7Dw(Viewport viewport_0)
		{
			if (Vwg3cdqmUP7 != null)
			{
				return Vwg3cdqmUP7;
			}
			Vwg3cdqmUP7 = ElementId.InvalidElementId;
			try
			{
				foreach (ElementId validType in viewport_0.GetValidTypes())
				{
					Parameter parameter = ((Element)(ikA3caHbyUB.GetElement(validType) as ElementType))?.get_Parameter(BuiltInParameter.VIEWPORT_ATTR_SHOW_LABEL);
					if (parameter != null && parameter.AsInteger() == 0)
					{
						Vwg3cdqmUP7 = validType;
						return validType;
					}
				}
				ElementType elementType = (ikA3caHbyUB.GetElement(viewport_0.GetTypeId()) as ElementType)?.Duplicate("HT_No Title");
				Parameter parameter2 = ((Element)elementType)?.get_Parameter(BuiltInParameter.VIEWPORT_ATTR_SHOW_LABEL);
				if (parameter2 != null && !parameter2.IsReadOnly)
				{
					parameter2.Set(0);
					Vwg3cdqmUP7 = elementType.Id;
				}
			}
			catch
			{
			}
			return Vwg3cdqmUP7;
		}

		internal static bool kEPtHArg40b9qjrm1EpS()
		{
			return Y6Gm4UrgEwkSIoVssURx == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		public double Mxh3TcYKOQj;

		public RevitDraftingRenderer lji3TTyDlnb;

		public View o203T3Cc4SB;

		public int n;

		internal static _003C_003Ec__DisplayClass39_0 xHk56fracXsO61HfD0Pi;

		internal DetailCurve P7G3TjRD6aH(Curve c, GraphicsStyle gs, bool symbol, string ownerKey = "")
		{
			if (!(c == null) && c.Length >= Mxh3TcYKOQj)
			{
				try
				{
					DetailCurve detailCurve = lji3TTyDlnb.pMrsjYm3OOw.Create.NewDetailCurve(o203T3Cc4SB, c);
					if (gs != null)
					{
						detailCurve.LineStyle = gs;
					}
					n++;
					ShopDomainSyncService.BKSsN6gBfAm(detailCurve, ownerKey);
					if (c is Line line)
					{
						lji3TTyDlnb.tPqsjtjOZyS.Add(Tuple.Create(detailCurve, line.GetEndPoint(0), line.GetEndPoint(1), symbol, ownerKey ?? ""));
					}
					return detailCurve;
				}
				catch
				{
					return null;
				}
			}
			return null;
		}

		internal Line NTJ3TNOtd1M(XYZ a, XYZ b)
		{
			if (!(a.DistanceTo(b) >= Mxh3TcYKOQj))
			{
				return null;
			}
			return Line.CreateBound(a, b);
		}

		internal static bool ya8DYAraTwMlRtyhb5Mb()
		{
			return xHk56fracXsO61HfD0Pi == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass46_0
	{
		public bool iby3TJQcCVt;

		public double IBt3TD7f2rS;

		public RevitDraftingRenderer gSY3Tb9MCpH;

		public string MoN3TvFtpWo;

		public double LVo3TBPbo2N;

		public double YOk3TG0AjnS;

		public SceneDimension Qny3ThmtnWS;

		public View BFt3TwI591A;

		public double ULq3TQxjfuj;

		internal static _003C_003Ec__DisplayClass46_0 Y43220raZeXuOfvCbah1;

		internal DetailCurve AWm3TZ2ISlW(double px, double py)
		{
			XYZ xYZ = P(px, py);
			double num = ((!iby3TJQcCVt) ? Math.Sign(xYZ.Y - IBt3TD7f2rS) : Math.Sign(xYZ.X - IBt3TD7f2rS));
			if (num != 0.0)
			{
				DetailCurve result = null;
				double num2 = double.MaxValue;
				{
					foreach (Tuple<DetailCurve, XYZ, XYZ, bool, string> tPqsjtjOZy in gSY3Tb9MCpH.tPqsjtjOZyS)
					{
						if (tPqsjtjOZy.Item4 || (!string.IsNullOrEmpty(MoN3TvFtpWo) && !string.IsNullOrEmpty(tPqsjtjOZy.Item5) && !string.Equals(tPqsjtjOZy.Item5, MoN3TvFtpWo, StringComparison.OrdinalIgnoreCase)))
						{
							continue;
						}
						XYZ item = tPqsjtjOZy.Item2;
						XYZ item2 = tPqsjtjOZy.Item3;
						double num3;
						if (iby3TJQcCVt)
						{
							if (Math.Abs(item.Y - item2.Y) > 1E-06 || Math.Abs(item.Y - xYZ.Y) > LVo3TBPbo2N || (item.X - IBt3TD7f2rS) * num < 0.0 - LVo3TBPbo2N || (item2.X - IBt3TD7f2rS) * num < 0.0 - LVo3TBPbo2N)
							{
								continue;
							}
							num3 = Math.Max(0.0, Math.Max(Math.Min(item.X, item2.X) - xYZ.X, xYZ.X - Math.Max(item.X, item2.X)));
						}
						else
						{
							if (Math.Abs(item.X - item2.X) > 1E-06 || Math.Abs(item.X - xYZ.X) > LVo3TBPbo2N || (item.Y - IBt3TD7f2rS) * num < 0.0 - LVo3TBPbo2N || (item2.Y - IBt3TD7f2rS) * num < 0.0 - LVo3TBPbo2N)
							{
								continue;
							}
							num3 = Math.Max(0.0, Math.Max(Math.Min(item.Y, item2.Y) - xYZ.Y, xYZ.Y - Math.Max(item.Y, item2.Y)));
						}
						if (!(num3 > YOk3TG0AjnS) && num3 < num2)
						{
							num2 = num3;
							result = tPqsjtjOZy.Item1;
						}
					}
					return result;
				}
			}
			return null;
		}

		internal DetailCurve e9G3TPljeum(double px, double py)
		{
			XYZ xYZ = (iby3TJQcCVt ? P(Qny3ThmtnWS.N0AsmoeEyRh, py) : P(px, Qny3ThmtnWS.N0AsmoeEyRh));
			XYZ xYZ2 = P(px, py);
			XYZ xYZ3 = ((!iby3TJQcCVt) ? XYZ.BasisY : XYZ.BasisX);
			double num = (iby3TJQcCVt ? Math.Sign(xYZ2.X - xYZ.X) : Math.Sign(xYZ2.Y - xYZ.Y));
			if (num == 0.0)
			{
				num = 1.0;
			}
			DetailCurve detailCurve = gSY3Tb9MCpH.pMrsjYm3OOw.Create.NewDetailCurve(BFt3TwI591A, Line.CreateBound(xYZ + xYZ3 * num * (0.25 * ULq3TQxjfuj), xYZ + xYZ3 * num * (2.0 * ULq3TQxjfuj)));
			if (gSY3Tb9MCpH.gm7sjpH9EYL.InvisibleStyle != null)
			{
				detailCurve.LineStyle = gSY3Tb9MCpH.gm7sjpH9EYL.InvisibleStyle;
			}
			return detailCurve;
		}

		internal int zH73TRSDWvM(DimensionSegment s1, DimensionSegment s2)
		{
			try
			{
				double num = ((!iby3TJQcCVt) ? s1.Origin.X : s1.Origin.Y);
				double value = (iby3TJQcCVt ? s2.Origin.Y : s2.Origin.X);
				return num.CompareTo(value);
			}
			catch
			{
				return 0;
			}
		}

		internal static bool Te2PNFraPT1exccLTdN5()
		{
			return Y43220raZeXuOfvCbah1 == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass47_0
	{
		public bool a4r3TXvwM6g;

		public double jNl3T0275WI;

		public RevitDraftingRenderer svf3T2rjVSS;

		public string TFm3TfDVcnf;

		public double Okj3TIDkjRI;

		public double Q0K3TyVKJ76;

		public SceneDimension fqB3TScqDpZ;

		public View DJ33TW0qgbr;

		public double s6O3T8YN009;

		private static _003C_003Ec__DisplayClass47_0 P3hU4qraJfZRsg7S0Bwb;

		internal DetailCurve bYM3T6eb8ks(double px, double py)
		{
			XYZ xYZ = P(px, py);
			double num = ((!a4r3TXvwM6g) ? Math.Sign(xYZ.Y - jNl3T0275WI) : Math.Sign(xYZ.X - jNl3T0275WI));
			if (num != 0.0)
			{
				DetailCurve result = null;
				double num2 = double.MaxValue;
				{
					foreach (Tuple<DetailCurve, XYZ, XYZ, bool, string> tPqsjtjOZy in svf3T2rjVSS.tPqsjtjOZyS)
					{
						if (tPqsjtjOZy.Item4 || (!string.IsNullOrEmpty(TFm3TfDVcnf) && !string.IsNullOrEmpty(tPqsjtjOZy.Item5) && !string.Equals(tPqsjtjOZy.Item5, TFm3TfDVcnf, StringComparison.OrdinalIgnoreCase)))
						{
							continue;
						}
						XYZ item = tPqsjtjOZy.Item2;
						XYZ item2 = tPqsjtjOZy.Item3;
						double num3;
						if (a4r3TXvwM6g)
						{
							if (Math.Abs(item.Y - item2.Y) > 1E-06 || Math.Abs(item.Y - xYZ.Y) > Okj3TIDkjRI || (item.X - jNl3T0275WI) * num < 0.0 - Okj3TIDkjRI || (item2.X - jNl3T0275WI) * num < 0.0 - Okj3TIDkjRI)
							{
								continue;
							}
							num3 = Math.Max(0.0, Math.Max(Math.Min(item.X, item2.X) - xYZ.X, xYZ.X - Math.Max(item.X, item2.X)));
						}
						else
						{
							if (Math.Abs(item.X - item2.X) > 1E-06 || Math.Abs(item.X - xYZ.X) > Okj3TIDkjRI || (item.Y - jNl3T0275WI) * num < 0.0 - Okj3TIDkjRI || (item2.Y - jNl3T0275WI) * num < 0.0 - Okj3TIDkjRI)
							{
								continue;
							}
							num3 = Math.Max(0.0, Math.Max(Math.Min(item.Y, item2.Y) - xYZ.Y, xYZ.Y - Math.Max(item.Y, item2.Y)));
						}
						if (!(num3 > Q0K3TyVKJ76) && num3 < num2)
						{
							num2 = num3;
							result = tPqsjtjOZy.Item1;
						}
					}
					return result;
				}
			}
			return null;
		}

		internal DetailCurve r2I3TrMIC8v(double px, double py)
		{
			XYZ xYZ = ((!a4r3TXvwM6g) ? P(px, fqB3TScqDpZ.N0AsmoeEyRh) : P(fqB3TScqDpZ.N0AsmoeEyRh, py));
			XYZ xYZ2 = P(px, py);
			XYZ xYZ3 = ((!a4r3TXvwM6g) ? XYZ.BasisY : XYZ.BasisX);
			double num = ((!a4r3TXvwM6g) ? Math.Sign(xYZ2.Y - xYZ.Y) : Math.Sign(xYZ2.X - xYZ.X));
			if (num == 0.0)
			{
				num = 1.0;
			}
			DetailCurve detailCurve = svf3T2rjVSS.pMrsjYm3OOw.Create.NewDetailCurve(DJ33TW0qgbr, Line.CreateBound(xYZ + xYZ3 * num * (0.25 * s6O3T8YN009), xYZ + xYZ3 * num * (2.0 * s6O3T8YN009)));
			if (svf3T2rjVSS.gm7sjpH9EYL.InvisibleStyle != null)
			{
				detailCurve.LineStyle = svf3T2rjVSS.gm7sjpH9EYL.InvisibleStyle;
			}
			return detailCurve;
		}

		internal static bool W9vnFQraDSg7BE3tAamd()
		{
			return P3hU4qraJfZRsg7S0Bwb == null;
		}
	}

	private readonly Document pMrsjYm3OOw;

	[CompilerGenerated]
	private readonly double ItRsjd7xHWe;

	private readonly h1sAp23c0HxhlZ94bgOq gm7sjpH9EYL;

	private readonly List<Tuple<DetailCurve, XYZ, XYZ, bool, string>> tPqsjtjOZyS = new List<Tuple<DetailCurve, XYZ, XYZ, bool, string>>();

	private static object B3TINpwC5XvvMRCwdKDM;

	public static double BaseTextMm => Math.Max(1.0, DrawingStyleStorage.Current.NoteTextHeightMm);

	public static double TitleTextMm => Math.Max(BaseTextMm, DrawingStyleStorage.Current.TitleTextHeightMm);

	public static double DimTextMm => BaseTextMm;

	public double FrameScale
	{
		[CompilerGenerated]
		get
		{
			return ItRsjd7xHWe;
		}
	}

	public RevitDraftingRenderer(Document document_1, double double_1)
	{
		pMrsjYm3OOw = document_1;
		ItRsjd7xHWe = Math.Max(1.0, double_1);
		gm7sjpH9EYL = new h1sAp23c0HxhlZ94bgOq(document_1, FrameScale);
	}

	public void T4ysjDrZVID()
	{
		using Transaction transaction = new Transaction(pMrsjYm3OOw, "HT: Chuẩn bị Line/Text/Dim style");
		transaction.Start();
		gm7sjpH9EYL.XRw3c28MO4H();
		transaction.Commit();
	}

	public ViewDrafting PPnsjbRwxnk(DrawingScene drawingScene_0, string string_0, ElementId elementId_0 = null, string string_1 = null, string string_2 = null, bool bool_0 = true, IEnumerable<string> ienumerable_0 = null, bool bool_1 = true)
	{
		using Transaction transaction = new Transaction(pMrsjYm3OOw, "HT: Drafting View " + string_0);
		transaction.Start();
		ViewDrafting viewDrafting = rSDsj0wELGR(string_0, string_1, ienumerable_0);
		if (viewDrafting == null)
		{
			ViewFamilyType viewFamilyType = new FilteredElementCollector(pMrsjYm3OOw).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Drafting);
			if (viewFamilyType == null)
			{
				throw new InvalidOperationException("Du an khong co ViewFamilyType Drafting.");
			}
			viewDrafting = ViewDrafting.Create(pMrsjYm3OOw, viewFamilyType.Id);
			ty1sjBPf5SC(viewDrafting, string_0);
		}
		else
		{
			if (bool_0 && !string.IsNullOrWhiteSpace(string_0) && ShopDrawingNamingHelper.gaMsN3m1uN6(viewDrafting.Name, string_2))
			{
				ShopDrawingNamingHelper.WBOsNPHCJUF(pMrsjYm3OOw, viewDrafting, string_0);
			}
			List<ElementId> list = new List<ElementId>();
			List<ElementId> list2 = new List<ElementId>();
			List<ElementId> list3 = new List<ElementId>();
			foreach (Element item in new FilteredElementCollector(pMrsjYm3OOw, viewDrafting.Id).WhereElementIsNotElementType())
			{
				if (item != null && item.IsValidObject && !(item.Id == viewDrafting.Id))
				{
					list.Add(item.Id);
					if (ShopDomainSyncService.SeKsNrYujGC(item))
					{
						list2.Add(item.Id);
					}
					if (!IRmsjIYhFUY(item))
					{
						list3.Add(item.Id);
					}
				}
			}
			if (bool_1)
			{
				if (list2.Count <= 0)
				{
					xGRsjyUdGZ7(list3);
				}
				else
				{
					xGRsjyUdGZ7(list2);
				}
			}
			else
			{
				xGRsjyUdGZ7(list);
			}
		}
		if (viewDrafting.ViewTemplateId == ElementId.InvalidElementId)
		{
			try
			{
				viewDrafting.Scale = (int)Math.Round(FrameScale);
			}
			catch
			{
			}
			try
			{
				viewDrafting.DetailLevel = ViewDetailLevel.Fine;
			}
			catch
			{
			}
		}
		if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
		{
			try
			{
				viewDrafting.ViewTemplateId = elementId_0;
			}
			catch
			{
			}
		}
		zHTsj5qkEfj(drawingScene_0, viewDrafting);
		transaction.Commit();
		return viewDrafting;
	}

	public DraftingSheetResult vJ4sjvsTXyd(DrawingScene drawingScene_0, string string_0, ElementId elementId_0, ViewSheet viewSheet_0, Action<ViewSheet> action_0, ElementId elementId_1 = null)
	{
		DraftingSheetResult draftingSheetResult2 = new DraftingSheetResult();
		ViewDrafting iPB3czBaBhs;
		using (Transaction transaction = new Transaction(pMrsjYm3OOw, "HT: Drafting View " + string_0))
		{
			transaction.Start();
			iPB3czBaBhs = rSDsj0wELGR(string_0, null);
			if (iPB3czBaBhs == null)
			{
				ViewFamilyType viewFamilyType = new FilteredElementCollector(pMrsjYm3OOw).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Drafting);
				if (viewFamilyType == null)
				{
					throw new InvalidOperationException("Du an khong co ViewFamilyType Drafting.");
				}
				iPB3czBaBhs = ViewDrafting.Create(pMrsjYm3OOw, viewFamilyType.Id);
				ty1sjBPf5SC(iPB3czBaBhs, string_0);
			}
			else
			{
				List<ElementId> list = (from id in new FilteredElementCollector(pMrsjYm3OOw, iPB3czBaBhs.Id).WhereElementIsNotElementType().ToElementIds()
					where id != iPB3czBaBhs.Id
					select id).ToList();
				if (list.Count > 0)
				{
					pMrsjYm3OOw.Delete(list);
				}
			}
			if (iPB3czBaBhs.ViewTemplateId == ElementId.InvalidElementId)
			{
				try
				{
					iPB3czBaBhs.Scale = (int)Math.Round(FrameScale);
				}
				catch
				{
				}
				try
				{
					iPB3czBaBhs.DetailLevel = ViewDetailLevel.Fine;
				}
				catch
				{
				}
			}
			if (elementId_1 != null && elementId_1 != ElementId.InvalidElementId)
			{
				try
				{
					iPB3czBaBhs.ViewTemplateId = elementId_1;
				}
				catch
				{
				}
			}
			draftingSheetResult2.ElementCount = zHTsj5qkEfj(drawingScene_0, iPB3czBaBhs);
			transaction.Commit();
		}
		draftingSheetResult2.View = iPB3czBaBhs;
		draftingSheetResult2.ViewUniqueId = ((iPB3czBaBhs == null) ? "" : iPB3czBaBhs.UniqueId);
		Viewport viewport = new FilteredElementCollector(pMrsjYm3OOw).OfClass(typeof(Viewport)).Cast<Viewport>().FirstOrDefault((Viewport x) => x.ViewId == iPB3czBaBhs.Id);
		ViewSheet viewSheet;
		using (Transaction transaction2 = new Transaction(pMrsjYm3OOw, "HT: Dan " + string_0 + " vao Sheet"))
		{
			transaction2.Start();
			if (viewport != null && viewSheet_0 != null && viewSheet_0.IsValidObject && viewport.SheetId != viewSheet_0.Id)
			{
				try
				{
					pMrsjYm3OOw.Delete(viewport.Id);
				}
				catch
				{
				}
				viewport = null;
			}
			if (viewport == null)
			{
				viewSheet = viewSheet_0;
				if (viewSheet == null || !viewSheet.IsValidObject || !Viewport.CanAddViewToSheet(pMrsjYm3OOw, viewSheet.Id, iPB3czBaBhs.Id))
				{
					viewSheet = ViewSheet.Create(pMrsjYm3OOw, elementId_0);
					draftingSheetResult2.IsNewSheet = true;
					try
					{
						action_0?.Invoke(viewSheet);
					}
					catch
					{
					}
				}
				pMrsjYm3OOw.Regenerate();
				UO0sjGhLUh5(viewSheet, out var xyz_, out var xyz_2);
				XYZ point = ((xyz_ != null && xyz_2 != null) ? ((xyz_ + xyz_2) * 0.5) : XYZ.Zero);
				viewport = Viewport.Create(pMrsjYm3OOw, viewSheet.Id, iPB3czBaBhs.Id, point);
			}
			else
			{
				viewSheet = pMrsjYm3OOw.GetElement(viewport.SheetId) as ViewSheet;
			}
			if (viewport != null)
			{
				ElementId elementId = gm7sjpH9EYL.XlR3cgrK7Dw(viewport);
				if (elementId != ElementId.InvalidElementId && viewport.GetTypeId() != elementId)
				{
					try
					{
						viewport.ChangeTypeId(elementId);
					}
					catch
					{
					}
				}
				pMrsjYm3OOw.Regenerate();
				cd0sjWLKQAo(viewport, iPB3czBaBhs, viewSheet);
			}
			transaction2.Commit();
		}
		draftingSheetResult2.Sheet = viewSheet;
		draftingSheetResult2.SheetUniqueId = ((viewSheet == null) ? "" : viewSheet.UniqueId);
		draftingSheetResult2.ViewportUniqueId = ((viewport == null) ? "" : viewport.UniqueId);
		return draftingSheetResult2;
	}

	private void ty1sjBPf5SC(View view_0, string string_0)
	{
		ShopDrawingNamingHelper.WBOsNPHCJUF(pMrsjYm3OOw, view_0, string_0);
	}

	private void UO0sjGhLUh5(ViewSheet viewSheet_0, out XYZ xyz_0, out XYZ xyz_1)
	{
		xyz_0 = null;
		xyz_1 = null;
		if (viewSheet_0 != null)
		{
			BoundingBoxXYZ boundingBoxXYZ = new FilteredElementCollector(pMrsjYm3OOw, viewSheet_0.Id).OfCategory(BuiltInCategory.OST_TitleBlocks).WhereElementIsNotElementType().FirstOrDefault()?.get_BoundingBox((View)viewSheet_0);
			if (boundingBoxXYZ != null)
			{
				xyz_0 = new XYZ(boundingBoxXYZ.Min.X, boundingBoxXYZ.Min.Y, 0.0);
				xyz_1 = new XYZ(boundingBoxXYZ.Max.X, boundingBoxXYZ.Max.Y, 0.0);
			}
		}
	}

	public DraftingSheetResult eWhsjh5B7j8(DrawingScene drawingScene_0, string string_0, ElementId elementId_0, ViewSheet viewSheet_0, Action<ViewSheet> action_0, ElementId elementId_1 = null, string string_1 = null, string string_2 = null, bool bool_0 = true, bool bool_1 = true, string string_3 = null, bool bool_2 = true, IEnumerable<string> ienumerable_0 = null)
	{
		if (drawingScene_0 == null)
		{
			drawingScene_0 = new DrawingScene();
		}
		DraftingSheetResult draftingSheetResult2 = new DraftingSheetResult();
		ViewDrafting viewDrafting = rSDsj0wELGR(string_0, string_1, ienumerable_0);
		Viewport viewport = ((viewDrafting == null) ? null : YI0sjfN3qJf(viewDrafting.Id));
		XYZ xYZ = ((bool_1 && viewport != null && viewDrafting != null) ? D8MsjSfSc8p(viewport, viewDrafting) : null);
		using (Transaction transaction = new Transaction(pMrsjYm3OOw, "HT: Drafting View " + string_0))
		{
			transaction.Start();
			if (viewDrafting == null)
			{
				ViewFamilyType viewFamilyType = new FilteredElementCollector(pMrsjYm3OOw).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Drafting);
				if (viewFamilyType == null)
				{
					throw new InvalidOperationException("Du an khong co ViewFamilyType Drafting.");
				}
				viewDrafting = ViewDrafting.Create(pMrsjYm3OOw, viewFamilyType.Id);
				ty1sjBPf5SC(viewDrafting, string_0);
			}
			else
			{
				if (bool_2 && !string.IsNullOrWhiteSpace(string_0) && ShopDrawingNamingHelper.gaMsN3m1uN6(viewDrafting.Name, string_3))
				{
					ShopDrawingNamingHelper.WBOsNPHCJUF(pMrsjYm3OOw, viewDrafting, string_0);
				}
				List<ElementId> list = new List<ElementId>();
				List<ElementId> list2 = new List<ElementId>();
				List<ElementId> list3 = new List<ElementId>();
				foreach (Element item in new FilteredElementCollector(pMrsjYm3OOw, viewDrafting.Id).WhereElementIsNotElementType())
				{
					if (item != null && item.IsValidObject && !(item.Id == viewDrafting.Id))
					{
						list.Add(item.Id);
						if (ShopDomainSyncService.SeKsNrYujGC(item))
						{
							list2.Add(item.Id);
						}
						if (!IRmsjIYhFUY(item))
						{
							list3.Add(item.Id);
						}
					}
				}
				if (bool_0)
				{
					if (list2.Count <= 0)
					{
						xGRsjyUdGZ7(list3);
					}
					else
					{
						xGRsjyUdGZ7(list2);
					}
				}
				else
				{
					xGRsjyUdGZ7(list);
				}
			}
			if (viewDrafting.ViewTemplateId == ElementId.InvalidElementId)
			{
				try
				{
					viewDrafting.Scale = (int)Math.Round(FrameScale);
				}
				catch
				{
				}
				try
				{
					viewDrafting.DetailLevel = ViewDetailLevel.Fine;
				}
				catch
				{
				}
			}
			if (elementId_1 != null && elementId_1 != ElementId.InvalidElementId)
			{
				try
				{
					viewDrafting.ViewTemplateId = elementId_1;
				}
				catch
				{
				}
			}
			draftingSheetResult2.ElementCount = zHTsj5qkEfj(drawingScene_0, viewDrafting);
			transaction.Commit();
		}
		draftingSheetResult2.View = viewDrafting;
		draftingSheetResult2.ViewUniqueId = viewDrafting.UniqueId;
		Viewport viewport2 = YI0sjfN3qJf(viewDrafting.Id);
		ViewSheet viewSheet = null;
		ViewSheet viewSheet2 = KRlsj21jxFq(string_2, viewSheet_0);
		using (Transaction transaction2 = new Transaction(pMrsjYm3OOw, "HT: Dan " + string_0 + " vao Sheet"))
		{
			transaction2.Start();
			if (viewport2 != null && viewSheet_0 != null && viewSheet_0.IsValidObject && viewport2.SheetId != viewSheet_0.Id)
			{
				try
				{
					pMrsjYm3OOw.Delete(viewport2.Id);
				}
				catch
				{
				}
				viewport2 = null;
			}
			bool flag = viewport != null && viewport2 != null && viewport2.Id == viewport.Id;
			if (viewport2 == null)
			{
				viewSheet = viewSheet2;
				if (viewSheet == null || !viewSheet.IsValidObject || !Viewport.CanAddViewToSheet(pMrsjYm3OOw, viewSheet.Id, viewDrafting.Id))
				{
					viewSheet = ViewSheet.Create(pMrsjYm3OOw, elementId_0);
					draftingSheetResult2.IsNewSheet = true;
					try
					{
						action_0?.Invoke(viewSheet);
					}
					catch
					{
					}
				}
				pMrsjYm3OOw.Regenerate();
				UO0sjGhLUh5(viewSheet, out var xyz_, out var xyz_2);
				XYZ point = ((xyz_ != null && xyz_2 != null) ? ((xyz_ + xyz_2) * 0.5) : XYZ.Zero);
				viewport2 = Viewport.Create(pMrsjYm3OOw, viewSheet.Id, viewDrafting.Id, point);
			}
			else
			{
				viewSheet = pMrsjYm3OOw.GetElement(viewport2.SheetId) as ViewSheet;
			}
			if (viewport2 != null)
			{
				ElementId elementId = gm7sjpH9EYL.XlR3cgrK7Dw(viewport2);
				if (elementId != ElementId.InvalidElementId && viewport2.GetTypeId() != elementId)
				{
					try
					{
						viewport2.ChangeTypeId(elementId);
					}
					catch
					{
					}
				}
				pMrsjYm3OOw.Regenerate();
				if (!(flag & bool_1) || xYZ == null)
				{
					cd0sjWLKQAo(viewport2, viewDrafting, viewSheet);
				}
				else
				{
					XYZ xYZ2 = D8MsjSfSc8p(viewport2, viewDrafting);
					if (xYZ2 == null)
					{
						cd0sjWLKQAo(viewport2, viewDrafting, viewSheet);
					}
					else
					{
						XYZ xYZ3 = new XYZ(xYZ.X - xYZ2.X, xYZ.Y - xYZ2.Y, 0.0);
						if (xYZ3.GetLength() > 1E-06)
						{
							viewport2.SetBoxCenter(viewport2.GetBoxCenter() + xYZ3);
						}
					}
				}
			}
			transaction2.Commit();
		}
		draftingSheetResult2.Sheet = viewSheet;
		draftingSheetResult2.SheetUniqueId = ((viewSheet == null) ? "" : viewSheet.UniqueId);
		draftingSheetResult2.ViewportUniqueId = ((viewport2 == null) ? "" : viewport2.UniqueId);
		return draftingSheetResult2;
	}

	public DraftingSheetResult awlsjwRqBZK(DrawingScene drawingScene_0, string string_0, ElementId elementId_0 = null, string string_1 = null, bool bool_0 = true, string string_2 = null, bool bool_1 = true, IEnumerable<string> ienumerable_0 = null)
	{
		if (drawingScene_0 == null)
		{
			drawingScene_0 = new DrawingScene();
		}
		DraftingSheetResult draftingSheetResult2 = new DraftingSheetResult();
		ViewDrafting viewDrafting = rSDsj0wELGR(string_0, string_1, ienumerable_0);
		Viewport viewport = ((viewDrafting == null) ? null : YI0sjfN3qJf(viewDrafting.Id));
		XYZ xYZ = ((viewport != null && viewport.IsValidObject && viewDrafting != null) ? D8MsjSfSc8p(viewport, viewDrafting) : null);
		using (Transaction transaction = new Transaction(pMrsjYm3OOw, "HT: Drafting View " + string_0))
		{
			transaction.Start();
			if (viewDrafting == null)
			{
				ViewFamilyType viewFamilyType = new FilteredElementCollector(pMrsjYm3OOw).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Drafting);
				if (viewFamilyType == null)
				{
					throw new InvalidOperationException("Du an khong co ViewFamilyType Drafting.");
				}
				viewDrafting = ViewDrafting.Create(pMrsjYm3OOw, viewFamilyType.Id);
				ty1sjBPf5SC(viewDrafting, string_0);
			}
			else
			{
				if (bool_1 && !string.IsNullOrWhiteSpace(string_0) && ShopDrawingNamingHelper.gaMsN3m1uN6(viewDrafting.Name, string_2))
				{
					ShopDrawingNamingHelper.WBOsNPHCJUF(pMrsjYm3OOw, viewDrafting, string_0);
				}
				List<ElementId> list = new List<ElementId>();
				List<ElementId> list2 = new List<ElementId>();
				List<ElementId> list3 = new List<ElementId>();
				foreach (Element item in new FilteredElementCollector(pMrsjYm3OOw, viewDrafting.Id).WhereElementIsNotElementType())
				{
					if (item != null && item.IsValidObject && !(item.Id == viewDrafting.Id))
					{
						list.Add(item.Id);
						if (ShopDomainSyncService.SeKsNrYujGC(item))
						{
							list2.Add(item.Id);
						}
						if (!IRmsjIYhFUY(item))
						{
							list3.Add(item.Id);
						}
					}
				}
				if (bool_0)
				{
					if (list2.Count <= 0)
					{
						xGRsjyUdGZ7(list3);
					}
					else
					{
						xGRsjyUdGZ7(list2);
					}
				}
				else
				{
					xGRsjyUdGZ7(list);
				}
			}
			if (viewDrafting.ViewTemplateId == ElementId.InvalidElementId)
			{
				try
				{
					viewDrafting.Scale = (int)Math.Round(FrameScale);
				}
				catch
				{
				}
				try
				{
					viewDrafting.DetailLevel = ViewDetailLevel.Fine;
				}
				catch
				{
				}
			}
			if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
			{
				try
				{
					viewDrafting.ViewTemplateId = elementId_0;
				}
				catch
				{
				}
			}
			draftingSheetResult2.ElementCount = zHTsj5qkEfj(drawingScene_0, viewDrafting);
			if (viewport != null && viewport.IsValidObject && xYZ != null)
			{
				pMrsjYm3OOw.Regenerate();
				XYZ xYZ2 = D8MsjSfSc8p(viewport, viewDrafting);
				if (xYZ2 != null)
				{
					XYZ xYZ3 = new XYZ(xYZ.X - xYZ2.X, xYZ.Y - xYZ2.Y, 0.0);
					if (xYZ3.GetLength() > 1E-06)
					{
						viewport.SetBoxCenter(viewport.GetBoxCenter() + xYZ3);
					}
				}
			}
			transaction.Commit();
		}
		draftingSheetResult2.View = viewDrafting;
		draftingSheetResult2.ViewUniqueId = viewDrafting.UniqueId;
		if (viewport != null && viewport.IsValidObject && viewport.SheetId != ElementId.InvalidElementId)
		{
			draftingSheetResult2.ViewportUniqueId = viewport.UniqueId;
			if (pMrsjYm3OOw.GetElement(viewport.SheetId) is ViewSheet { IsValidObject: not false } viewSheet)
			{
				draftingSheetResult2.Sheet = viewSheet;
				draftingSheetResult2.SheetUniqueId = viewSheet.UniqueId;
			}
		}
		return draftingSheetResult2;
	}

	public ViewSheet NyBsjQAXlva(ElementId elementId_0, Action<ViewSheet> action_0)
	{
		using Transaction transaction = new Transaction(pMrsjYm3OOw, "HT: Tao Sheet ban ve");
		transaction.Start();
		ViewSheet viewSheet = ViewSheet.Create(pMrsjYm3OOw, elementId_0);
		try
		{
			action_0?.Invoke(viewSheet);
		}
		catch
		{
		}
		transaction.Commit();
		return viewSheet;
	}

	public Viewport TtMsj6TfyAd(ViewDrafting viewDrafting_0, ViewSheet viewSheet_0, double double_1, double double_2)
	{
		if (viewDrafting_0 == null || !viewDrafting_0.IsValidObject || viewSheet_0 == null || !viewSheet_0.IsValidObject)
		{
			return null;
		}
		Viewport viewport = YI0sjfN3qJf(viewDrafting_0.Id);
		using Transaction transaction = new Transaction(pMrsjYm3OOw, "HT: Dan Viewport " + viewDrafting_0.Name);
		transaction.Start();
		if (viewport != null && viewport.SheetId != viewSheet_0.Id)
		{
			try
			{
				pMrsjYm3OOw.Delete(viewport.Id);
			}
			catch
			{
			}
			viewport = null;
		}
		bool flag = false;
		if (viewport == null)
		{
			if (!Viewport.CanAddViewToSheet(pMrsjYm3OOw, viewSheet_0.Id, viewDrafting_0.Id))
			{
				transaction.RollBack();
				return null;
			}
			UO0sjGhLUh5(viewSheet_0, out var xyz_, out var xyz_2);
			XYZ point = ((xyz_ == null || xyz_2 == null) ? XYZ.Zero : ((xyz_ + xyz_2) * 0.5));
			viewport = Viewport.Create(pMrsjYm3OOw, viewSheet_0.Id, viewDrafting_0.Id, point);
			flag = true;
		}
		if (viewport != null)
		{
			if (flag)
			{
				ElementId elementId = gm7sjpH9EYL.XlR3cgrK7Dw(viewport);
				if (elementId != ElementId.InvalidElementId && viewport.GetTypeId() != elementId)
				{
					try
					{
						viewport.ChangeTypeId(elementId);
					}
					catch
					{
					}
				}
			}
			pMrsjYm3OOw.Regenerate();
			UO0sjGhLUh5(viewSheet_0, out var xyz_3, out var _);
			if (xyz_3 == null)
			{
				xyz_3 = XYZ.Zero;
			}
			double num = Math.Max(1.0, viewDrafting_0.Scale);
			XYZ xYZ = new XYZ(xyz_3.X + double_1 / (num * 304.8), xyz_3.Y + double_2 / (num * 304.8), 0.0);
			XYZ xYZ2 = D8MsjSfSc8p(viewport, viewDrafting_0);
			if (xYZ2 != null)
			{
				XYZ xYZ3 = new XYZ(xYZ.X - xYZ2.X, xYZ.Y - xYZ2.Y, 0.0);
				if (xYZ3.GetLength() > 1E-06)
				{
					viewport.SetBoxCenter(viewport.GetBoxCenter() + xYZ3);
				}
			}
		}
		transaction.Commit();
		return viewport;
	}

	public DraftingSheetResult SFFsjrCtOGV(DrawingScene drawingScene_0, string string_0, string string_1, string string_2, string string_3, System.Windows.Rect? nullable_0 = null, ElementId elementId_0 = null)
	{
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_032a: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		if (drawingScene_0 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return null;
		}
		ViewDrafting viewDrafting = rSDsj0wELGR(string_1, string_2);
		if (viewDrafting == null || !viewDrafting.IsValidObject)
		{
			return null;
		}
		Viewport viewport = YI0sjfN3qJf(viewDrafting.Id);
		ViewSheet viewSheet = ((viewport == null) ? KRlsj21jxFq(string_3, null) : (pMrsjYm3OOw.GetElement(viewport.SheetId) as ViewSheet));
		if (viewport == null || !viewport.IsValidObject || viewSheet == null || !viewSheet.IsValidObject)
		{
			return null;
		}
		XYZ xYZ = D8MsjSfSc8p(viewport, viewDrafting);
		System.Windows.Rect? val = null;
		Rect value;
		if (nullable_0.HasValue)
		{
			value = nullable_0.Value;
			if (!value.IsEmpty)
			{
				Rect value2 = nullable_0.Value;
				value2.Inflate(15.0, 15.0);
				val = value2;
			}
		}
		int elementCount = 0;
		using (Transaction transaction = new Transaction(pMrsjYm3OOw, "HT: Cap nhat slot " + string_0))
		{
			transaction.Start();
			if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
			{
				try
				{
					viewDrafting.ViewTemplateId = elementId_0;
				}
				catch
				{
				}
			}
			bool flag = false;
			List<ElementId> list = new List<ElementId>();
			List<ElementId> list2 = new List<ElementId>();
			foreach (Element item in new FilteredElementCollector(pMrsjYm3OOw, viewDrafting.Id).WhereElementIsNotElementType())
			{
				if (item == null || !item.IsValidObject || item.Id == viewDrafting.Id)
				{
					continue;
				}
				if (ShopDomainSyncService.SeKsNrYujGC(item))
				{
					flag = true;
				}
				string text = ShopDomainSyncService.MrSsNXAasim(item);
				if (string.IsNullOrEmpty(text) || !string.Equals(text, string_0, StringComparison.OrdinalIgnoreCase))
				{
					if (!val.HasValue || IRmsjIYhFUY(item))
					{
						continue;
					}
					BoundingBoxXYZ boundingBoxXYZ = null;
					try
					{
						boundingBoxXYZ = item.get_BoundingBox((View)viewDrafting);
					}
					catch
					{
					}
					if (boundingBoxXYZ != null)
					{
						double num = 0.5 * (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) * 304.8;
						double num2 = 0.5 * (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) * 304.8;
						value = val.Value;
						if (value.Contains(new Point(num, num2)))
						{
							list2.Add(item.Id);
						}
					}
				}
				else
				{
					list.Add(item.Id);
				}
			}
			if (!flag)
			{
				if (val.HasValue)
				{
					xGRsjyUdGZ7(list2);
				}
			}
			else
			{
				xGRsjyUdGZ7(list);
			}
			drawingScene_0.w3ZsjnnNtga(string_0);
			elementCount = zHTsj5qkEfj(drawingScene_0, viewDrafting);
			pMrsjYm3OOw.Regenerate();
			if (xYZ != null)
			{
				XYZ xYZ2 = D8MsjSfSc8p(viewport, viewDrafting);
				if (xYZ2 == null)
				{
					cd0sjWLKQAo(viewport, viewDrafting, viewSheet);
				}
				else
				{
					XYZ xYZ3 = new XYZ(xYZ.X - xYZ2.X, xYZ.Y - xYZ2.Y, 0.0);
					if (xYZ3.GetLength() > 1E-06)
					{
						viewport.SetBoxCenter(viewport.GetBoxCenter() + xYZ3);
					}
				}
			}
			transaction.Commit();
		}
		return new DraftingSheetResult
		{
			View = viewDrafting,
			Sheet = viewSheet,
			ElementCount = elementCount,
			IsNewSheet = false,
			ViewUniqueId = viewDrafting.UniqueId,
			SheetUniqueId = viewSheet.UniqueId,
			ViewportUniqueId = viewport.UniqueId
		};
	}

	public static int XHQsjXmTl8b(Document document_1, IList<ShopSheetBindingRecord> ilist_0)
	{
		if (document_1 == null || !document_1.IsValidObject || ilist_0 == null || ilist_0.Count == 0)
		{
			return 0;
		}
		ElementId Rdt3TUxmlfT = ((document_1.ActiveView == null) ? ElementId.InvalidElementId : document_1.ActiveView.Id);
		int fDa3THHUPqM = 0;
		Action action = () =>
		{
			HashSet<ElementId> hashSet = new HashSet<ElementId>();
			foreach (ShopSheetBindingRecord b in ilist_0)
			{
				if (b != null && b.IsScheduleSheet)
				{
					ViewDrafting oHi3TiHfcUB = null;
					if (!string.IsNullOrWhiteSpace(b.ViewUniqueId))
					{
						try
						{
							oHi3TiHfcUB = document_1.GetElement(b.ViewUniqueId) as ViewDrafting;
						}
						catch
						{
							oHi3TiHfcUB = null;
						}
					}
					if ((oHi3TiHfcUB == null || !oHi3TiHfcUB.IsValidObject) && !string.IsNullOrWhiteSpace(b.ViewName))
					{
						oHi3TiHfcUB = new FilteredElementCollector(document_1).OfClass(typeof(ViewDrafting)).Cast<ViewDrafting>().FirstOrDefault((ViewDrafting x) => !x.IsTemplate && string.Equals(x.Name, b.ViewName, StringComparison.OrdinalIgnoreCase));
					}
					Viewport viewport = null;
					if (!string.IsNullOrWhiteSpace(b.ViewportUniqueId))
					{
						try
						{
							viewport = document_1.GetElement(b.ViewportUniqueId) as Viewport;
						}
						catch
						{
							viewport = null;
						}
					}
					if ((viewport == null || !viewport.IsValidObject) && oHi3TiHfcUB != null && oHi3TiHfcUB.IsValidObject)
					{
						viewport = new FilteredElementCollector(document_1).OfClass(typeof(Viewport)).Cast<Viewport>().FirstOrDefault((Viewport x) => x.ViewId == oHi3TiHfcUB.Id);
					}
					if (viewport != null && viewport.IsValidObject && viewport.SheetId != ElementId.InvalidElementId)
					{
						hashSet.Add(viewport.SheetId);
					}
					if (!string.IsNullOrWhiteSpace(b.SheetUniqueId))
					{
						try
						{
							if (document_1.GetElement(b.SheetUniqueId) is ViewSheet { IsValidObject: not false } viewSheet)
							{
								hashSet.Add(viewSheet.Id);
							}
						}
						catch
						{
						}
					}
					if (viewport != null && viewport.IsValidObject)
					{
						try
						{
							document_1.Delete(viewport.Id);
							fDa3THHUPqM++;
						}
						catch
						{
						}
					}
					if (oHi3TiHfcUB != null && oHi3TiHfcUB.IsValidObject && oHi3TiHfcUB.Id != Rdt3TUxmlfT)
					{
						try
						{
							document_1.Delete(oHi3TiHfcUB.Id);
							fDa3THHUPqM++;
						}
						catch
						{
						}
					}
				}
			}
			if (hashSet.Count > 0)
			{
				document_1.Regenerate();
				foreach (ElementId item in hashSet)
				{
					if (!(item == ElementId.InvalidElementId) && !(item == Rdt3TUxmlfT) && document_1.GetElement(item) is ViewSheet { IsValidObject: not false } viewSheet2)
					{
						try
						{
							ICollection<ElementId> allViewports = viewSheet2.GetAllViewports();
							if (allViewports == null || allViewports.Count == 0)
							{
								document_1.Delete(viewSheet2.Id);
								fDa3THHUPqM++;
							}
						}
						catch
						{
						}
					}
				}
			}
		};
		if (!document_1.IsModifiable)
		{
			using Transaction transaction = new Transaction(document_1, "HT: Xoa trang thong ke thua");
			transaction.Start();
			action();
			transaction.Commit();
		}
		else
		{
			using SubTransaction subTransaction = new SubTransaction(document_1);
			subTransaction.Start();
			action();
			subTransaction.Commit();
		}
		return fDa3THHUPqM;
	}

	public ViewDrafting rSDsj0wELGR(string string_0, string string_1, IEnumerable<string> ienumerable_0 = null)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			try
			{
				if (pMrsjYm3OOw.GetElement(string_1) is ViewDrafting { IsValidObject: not false, IsTemplate: false } viewDrafting)
				{
					return viewDrafting;
				}
			}
			catch
			{
			}
		}
		List<ViewDrafting> source = (from ViewDrafting v in new FilteredElementCollector(pMrsjYm3OOw).OfClass(typeof(ViewDrafting))
			where v != null && v.IsValidObject && !v.IsTemplate
			select v).ToList();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			ViewDrafting viewDrafting2 = source.FirstOrDefault((ViewDrafting v) => string.Equals(v.Name, string_0, StringComparison.OrdinalIgnoreCase));
			if (viewDrafting2 != null)
			{
				return viewDrafting2;
			}
		}
		if (ienumerable_0 != null)
		{
			foreach (string C2C3T9itxHG in ienumerable_0)
			{
				if (!string.IsNullOrWhiteSpace(C2C3T9itxHG))
				{
					ViewDrafting viewDrafting3 = source.FirstOrDefault((ViewDrafting v) => string.Equals(v.Name, C2C3T9itxHG.Trim(), StringComparison.OrdinalIgnoreCase));
					if (viewDrafting3 != null)
					{
						return viewDrafting3;
					}
				}
			}
		}
		return null;
	}

	private ViewSheet KRlsj21jxFq(string string_0, ViewSheet viewSheet_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			try
			{
				if (pMrsjYm3OOw.GetElement(string_0) is ViewSheet { IsValidObject: not false } viewSheet)
				{
					return viewSheet;
				}
			}
			catch
			{
			}
		}
		return viewSheet_0;
	}

	private Viewport YI0sjfN3qJf(ElementId elementId_0)
	{
		if (elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return null;
		}
		return new FilteredElementCollector(pMrsjYm3OOw).OfClass(typeof(Viewport)).Cast<Viewport>().FirstOrDefault((Viewport x) => x.ViewId == elementId_0);
	}

	private static bool IRmsjIYhFUY(Element element_0)
	{
		if (element_0 == null || element_0.Category == null)
		{
			return false;
		}
		return element_0.Category.Id.bqynAg4Pog4() == -2006060L;
	}

	private void xGRsjyUdGZ7(IList<ElementId> ilist_0)
	{
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return;
		}
		try
		{
			pMrsjYm3OOw.Delete(ilist_0);
		}
		catch
		{
			foreach (ElementId item in ilist_0)
			{
				try
				{
					pMrsjYm3OOw.Delete(item);
				}
				catch
				{
				}
			}
		}
	}

	private XYZ D8MsjSfSc8p(Viewport viewport_0, View view_0)
	{
		if (viewport_0 != null && viewport_0.IsValidObject && view_0 != null && view_0.IsValidObject)
		{
			try
			{
				Autodesk.Revit.DB.Transform transform = Autodesk.Revit.DB.Transform.Identity;
				IList<TransformWithBoundary> modelToProjectionTransforms = view_0.GetModelToProjectionTransforms();
				if (modelToProjectionTransforms != null && modelToProjectionTransforms.Count > 0)
				{
					transform = modelToProjectionTransforms[0].GetModelToProjectionTransform();
				}
				return viewport_0.GetProjectionToSheetTransform().OfPoint(transform.OfPoint(XYZ.Zero));
			}
			catch (Exception)
			{
			}
			BoundingBoxXYZ boundingBoxXYZ = null;
			foreach (Element item in new FilteredElementCollector(pMrsjYm3OOw, view_0.Id).WhereElementIsNotElementType())
			{
				if (item == null || !item.IsValidObject || item.Id == view_0.Id)
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ2 = null;
				try
				{
					boundingBoxXYZ2 = item.get_BoundingBox(view_0);
				}
				catch
				{
				}
				if (boundingBoxXYZ2 != null)
				{
					if (boundingBoxXYZ != null)
					{
						boundingBoxXYZ.Min = new XYZ(Math.Min(boundingBoxXYZ.Min.X, boundingBoxXYZ2.Min.X), Math.Min(boundingBoxXYZ.Min.Y, boundingBoxXYZ2.Min.Y), 0.0);
						boundingBoxXYZ.Max = new XYZ(Math.Max(boundingBoxXYZ.Max.X, boundingBoxXYZ2.Max.X), Math.Max(boundingBoxXYZ.Max.Y, boundingBoxXYZ2.Max.Y), 0.0);
					}
					else
					{
						boundingBoxXYZ = new BoundingBoxXYZ
						{
							Min = boundingBoxXYZ2.Min,
							Max = boundingBoxXYZ2.Max
						};
					}
				}
			}
			if (boundingBoxXYZ == null)
			{
				return null;
			}
			double num = Math.Max(1, view_0.Scale);
			XYZ xYZ = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
			XYZ boxCenter = viewport_0.GetBoxCenter();
			return new XYZ(boxCenter.X - xYZ.X / num, boxCenter.Y - xYZ.Y / num, 0.0);
		}
		return null;
	}

	private void cd0sjWLKQAo(Viewport viewport_0, View view_0, ViewSheet viewSheet_0)
	{
		UO0sjGhLUh5(viewSheet_0, out var xyz_, out var _);
		if (xyz_ == null)
		{
			xyz_ = XYZ.Zero;
		}
		XYZ xYZ = null;
		try
		{
			Autodesk.Revit.DB.Transform transform = Autodesk.Revit.DB.Transform.Identity;
			IList<TransformWithBoundary> modelToProjectionTransforms = view_0.GetModelToProjectionTransforms();
			if (modelToProjectionTransforms != null && modelToProjectionTransforms.Count > 0)
			{
				transform = modelToProjectionTransforms[0].GetModelToProjectionTransform();
			}
			xYZ = viewport_0.GetProjectionToSheetTransform().OfPoint(transform.OfPoint(XYZ.Zero));
		}
		catch (Exception)
		{
		}
		if (xYZ == null)
		{
			BoundingBoxXYZ boundingBoxXYZ = null;
			foreach (Element item in new FilteredElementCollector(pMrsjYm3OOw, view_0.Id).WhereElementIsNotElementType())
			{
				BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox(view_0);
				if (boundingBoxXYZ2 != null)
				{
					if (boundingBoxXYZ == null)
					{
						boundingBoxXYZ = new BoundingBoxXYZ
						{
							Min = boundingBoxXYZ2.Min,
							Max = boundingBoxXYZ2.Max
						};
					}
					else
					{
						boundingBoxXYZ.Min = new XYZ(Math.Min(boundingBoxXYZ.Min.X, boundingBoxXYZ2.Min.X), Math.Min(boundingBoxXYZ.Min.Y, boundingBoxXYZ2.Min.Y), 0.0);
						boundingBoxXYZ.Max = new XYZ(Math.Max(boundingBoxXYZ.Max.X, boundingBoxXYZ2.Max.X), Math.Max(boundingBoxXYZ.Max.Y, boundingBoxXYZ2.Max.Y), 0.0);
					}
				}
			}
			if (boundingBoxXYZ == null)
			{
				return;
			}
			double num = Math.Max(1, view_0.Scale);
			XYZ xYZ2 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
			XYZ boxCenter = viewport_0.GetBoxCenter();
			xYZ = new XYZ(boxCenter.X - xYZ2.X / num, boxCenter.Y - xYZ2.Y / num, 0.0);
		}
		XYZ xYZ3 = new XYZ(xyz_.X - xYZ.X, xyz_.Y - xYZ.Y, 0.0);
		if (!(xYZ3.GetLength() <= 1E-06))
		{
			viewport_0.SetBoxCenter(viewport_0.GetBoxCenter() + xYZ3);
		}
	}

	private static XYZ P(double x, double y)
	{
		return new XYZ(x / 304.8, y / 304.8, 0.0);
	}

	private static bool Bvmsj8d25pm(string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return true;
		}
		try
		{
			System.Windows.Media.Color color = (System.Windows.Media.Color)ColorConverter.ConvertFromString(string_0.Trim());
			double num = (0.2126 * (double)(int)color.R + 0.7152 * (double)(int)color.G + 0.0722 * (double)(int)color.B) / 255.0;
			return color.A < 40 || num < 0.18;
		}
		catch
		{
			return false;
		}
	}

	private int zHTsj5qkEfj(DrawingScene drawingScene_0, View view_0)
	{
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043d: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass39_0 CS_0024_003C_003E8__locals30 = new _003C_003Ec__DisplayClass39_0();
		CS_0024_003C_003E8__locals30.lji3TTyDlnb = this;
		CS_0024_003C_003E8__locals30.o203T3Cc4SB = view_0;
		CS_0024_003C_003E8__locals30.n = 0;
		CS_0024_003C_003E8__locals30.Mxh3TcYKOQj = pMrsjYm3OOw.Application.ShortCurveTolerance;
		tPqsjtjOZyS.Clear();
		Dictionary<string, Jg96Xv3cBNxjSZwP8gKg> dictionary = new Dictionary<string, Jg96Xv3cBNxjSZwP8gKg>(StringComparer.Ordinal);
		foreach (ScenePolyline poly in drawingScene_0.Polys)
		{
			if (poly.gl8sm2foyLO == null || poly.gl8sm2foyLO.Count < 2)
			{
				continue;
			}
			List<Curve> list = Y1YsjuiqLaP(poly.gl8sm2foyLO, poly.kjdsmf7ri0R, poly.PeIsmy7IOYS, CS_0024_003C_003E8__locals30.Mxh3TcYKOQj);
			if (list.Count == 0)
			{
				continue;
			}
			GraphicsStyle graphicsStyle = gm7sjpH9EYL.htJ3c8gYYCU(poly.Layer, poly.JSxsmINC5fp, poly.Symbol);
			if (poly.kjdsmf7ri0R && !Bvmsj8d25pm(poly.Fill) && iNUsj1Sm5Ng(dictionary, list, poly.Layer, graphicsStyle, poly.Symbol, poly.Fill, poly.pFcsmSeRDuS))
			{
				continue;
			}
			foreach (Curve item in list)
			{
				CS_0024_003C_003E8__locals30.P7G3TjRD6aH(item, graphicsStyle, poly.Symbol, poly.pFcsmSeRDuS);
			}
		}
		foreach (SceneLine line2 in drawingScene_0.Lines)
		{
			CS_0024_003C_003E8__locals30.P7G3TjRD6aH(CS_0024_003C_003E8__locals30.NTJ3TNOtd1M(P(line2.X1, line2.Y1), P(line2.X2, line2.Y2)), gm7sjpH9EYL.htJ3c8gYYCU(line2.Layer, line2.fswsmQdDQEI, line2.Symbol), line2.Symbol, line2.rQasmrv4r5n);
		}
		foreach (SceneCircle circle in drawingScene_0.Circles)
		{
			double num = circle.R / 304.8;
			if (num < CS_0024_003C_003E8__locals30.Mxh3TcYKOQj)
			{
				continue;
			}
			XYZ center = P(circle.CX, circle.CY);
			GraphicsStyle graphicsStyle2 = gm7sjpH9EYL.htJ3c8gYYCU(circle.Layer, circle.FYQsm1I9AK3, circle.Symbol);
			if (!Bvmsj8d25pm(circle.Fill))
			{
				List<Curve> list_ = new List<Curve>
				{
					Arc.Create(center, num, 0.0, Math.PI, XYZ.BasisX, XYZ.BasisY),
					Arc.Create(center, num, Math.PI, Math.PI * 2.0, XYZ.BasisX, XYZ.BasisY)
				};
				if (iNUsj1Sm5Ng(dictionary, list_, circle.Layer, graphicsStyle2, circle.Symbol, circle.Fill, circle.I07smuxNq4k))
				{
					continue;
				}
			}
			CS_0024_003C_003E8__locals30.P7G3TjRD6aH(Arc.Create(center, num, 0.0, Math.PI * 2.0, XYZ.BasisX, XYZ.BasisY), graphicsStyle2, circle.Symbol, circle.I07smuxNq4k);
		}
		if (dictionary.Count > 0)
		{
			CS_0024_003C_003E8__locals30.n += zHisj7kZw4y(CS_0024_003C_003E8__locals30.o203T3Cc4SB, dictionary, (Curve c, GraphicsStyle graphicsStyle3, bool symbol, string ownerKey = "") =>
			{
				if (!(c == null) && c.Length >= CS_0024_003C_003E8__locals30.Mxh3TcYKOQj)
				{
					try
					{
						DetailCurve detailCurve = CS_0024_003C_003E8__locals30.lji3TTyDlnb.pMrsjYm3OOw.Create.NewDetailCurve(CS_0024_003C_003E8__locals30.o203T3Cc4SB, c);
						if (graphicsStyle3 != null)
						{
							detailCurve.LineStyle = graphicsStyle3;
						}
						CS_0024_003C_003E8__locals30.n++;
						ShopDomainSyncService.BKSsN6gBfAm(detailCurve, ownerKey);
						if (c is Line line)
						{
							CS_0024_003C_003E8__locals30.lji3TTyDlnb.tPqsjtjOZyS.Add(Tuple.Create(detailCurve, line.GetEndPoint(0), line.GetEndPoint(1), symbol, ownerKey ?? ""));
						}
						return detailCurve;
					}
					catch
					{
						return (DetailCurve)null;
					}
				}
				return (DetailCurve)null;
			});
		}
		foreach (SceneLeader leader in drawingScene_0.Leaders)
		{
			if (leader.gY6smd5Z7uL != null && leader.gY6smd5Z7uL.Count >= 2)
			{
				GraphicsStyle gs = gm7sjpH9EYL.htJ3c8gYYCU(leader.Layer, "SOLID", bool_0: true);
				for (int num2 = 0; num2 < leader.gY6smd5Z7uL.Count - 1; num2++)
				{
					Point val = leader.gY6smd5Z7uL[num2];
					double x = val.X;
					val = leader.gY6smd5Z7uL[num2];
					XYZ a = P(x, val.Y);
					val = leader.gY6smd5Z7uL[num2 + 1];
					double x2 = val.X;
					val = leader.gY6smd5Z7uL[num2 + 1];
					CS_0024_003C_003E8__locals30.P7G3TjRD6aH(CS_0024_003C_003E8__locals30.NTJ3TNOtd1M(a, P(x2, val.Y)), gs, symbol: true, leader.fIHsmtbRwfQ);
				}
			}
		}
		List<SceneText> list2 = new List<SceneText>();
		foreach (List<SceneDimension> item2 in oO5sjOPSj5I(drawingScene_0.Dims, CS_0024_003C_003E8__locals30.Mxh3TcYKOQj))
		{
			if (item2.Count < 2 || !JOhsjgmhsQK(CS_0024_003C_003E8__locals30.o203T3Cc4SB, item2, CS_0024_003C_003E8__locals30.Mxh3TcYKOQj, list2))
			{
				foreach (SceneDimension item3 in item2)
				{
					if (V14sjanZoiB(CS_0024_003C_003E8__locals30.o203T3Cc4SB, item3, CS_0024_003C_003E8__locals30.Mxh3TcYKOQj, list2))
					{
						CS_0024_003C_003E8__locals30.n++;
					}
				}
			}
			else
			{
				CS_0024_003C_003E8__locals30.n++;
			}
		}
		List<Tuple<TextNote, SceneText>> list3 = new List<Tuple<TextNote, SceneText>>();
		foreach (SceneText item4 in drawingScene_0.Texts.Concat(list2))
		{
			TextNote textNote = J8osjEEvIJR(CS_0024_003C_003E8__locals30.o203T3Cc4SB, item4);
			if (textNote != null)
			{
				ShopDomainSyncService.BKSsN6gBfAm(textNote, item4.qyMsmgQTnjY);
				list3.Add(Tuple.Create(textNote, item4));
				CS_0024_003C_003E8__locals30.n++;
			}
		}
		if (list3.Count > 0)
		{
			pMrsjYm3OOw.Regenerate();
			foreach (Tuple<TextNote, SceneText> item5 in list3)
			{
				try
				{
					hNAsj4ocNe3(item5.Item1, item5.Item2, CS_0024_003C_003E8__locals30.o203T3Cc4SB);
				}
				catch
				{
				}
			}
		}
		return CS_0024_003C_003E8__locals30.n;
	}

	private static List<Curve> Y1YsjuiqLaP(List<Point> list_1, bool bool_0, List<KeyValuePair<int, double>> list_2, double double_1)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		List<Curve> list = new List<Curve>();
		Dictionary<int, double> dictionary = new Dictionary<int, double>();
		if (list_2 != null)
		{
			foreach (KeyValuePair<int, double> item in list_2)
			{
				dictionary[item.Key] = item.Value;
			}
		}
		int num = ((!bool_0) ? (list_1.Count - 1) : list_1.Count);
		for (int i = 0; i < num; i++)
		{
			Point val = list_1[i];
			Point val2 = list_1[(i + 1) % list_1.Count];
			XYZ xYZ = P(val.X, val.Y);
			XYZ xYZ2 = P(val2.X, val2.Y);
			if (!(xYZ.DistanceTo(xYZ2) >= double_1))
			{
				continue;
			}
			try
			{
				if (!dictionary.TryGetValue(i, out var value) || !(Math.Abs(value) > 0.0001))
				{
					list.Add(Line.CreateBound(xYZ, xYZ2));
					continue;
				}
				double num2 = val2.X - val.X;
				double num3 = val2.Y - val.Y;
				double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
				double num5 = (0.0 - num3) / num4;
				double num6 = num2 / num4;
				double num7 = value * num4 * 0.5;
				list.Add(Arc.Create(xYZ, xYZ2, P(0.5 * (val.X + val2.X) - num5 * num7, 0.5 * (val.Y + val2.Y) - num6 * num7)));
			}
			catch
			{
			}
		}
		return list;
	}

	private bool iNUsj1Sm5Ng(Dictionary<string, Jg96Xv3cBNxjSZwP8gKg> dictionary_0, List<Curve> list_1, string string_0, GraphicsStyle graphicsStyle_0, bool bool_0, string string_1 = "", string string_2 = "")
	{
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			CurveLoop curveLoop = CurveLoop.Create(list_1);
			if (!curveLoop.IsOpen())
			{
				ElementId elementId = ((!string.Equals(string_1, "HATCH_BRICK", StringComparison.OrdinalIgnoreCase)) ? gm7sjpH9EYL.Rtq3cOnMUoh(string_0) : gm7sjpH9EYL.w4t3cqPkKET(string_0));
				if (!(elementId == ElementId.InvalidElementId))
				{
					double num = double.MaxValue;
					double num2 = double.MaxValue;
					double num3 = double.MinValue;
					double num4 = double.MinValue;
					foreach (Curve item2 in curveLoop)
					{
						foreach (XYZ item3 in item2.Tessellate())
						{
							if (!(item3.X >= num))
							{
								num = item3.X;
							}
							if (!(item3.Y >= num2))
							{
								num2 = item3.Y;
							}
							if (!(item3.X <= num3))
							{
								num3 = item3.X;
							}
							if (item3.Y > num4)
							{
								num4 = item3.Y;
							}
						}
					}
					if (!(num <= num3) || !(num2 <= num4))
					{
						return false;
					}
					Rect item = new Rect(new Point(num - 0.001, num2 - 0.001), new Point(num3 + 0.001, num4 + 0.001));
					string key = $"{elementId.bqynAg4Pog4()}_{((graphicsStyle_0 == null) ? (-1L) : graphicsStyle_0.Id.bqynAg4Pog4())}_{string_2 ?? ""}";
					if (!dictionary_0.TryGetValue(key, out var value))
					{
						value = (dictionary_0[key] = new Jg96Xv3cBNxjSZwP8gKg
						{
							TypeId = elementId,
							EdgeStyle = graphicsStyle_0,
							OwnerKey = (string_2 ?? "")
						});
					}
					value.Items.Add(Tuple.Create<CurveLoop, Rect, List<Curve>, bool>(curveLoop, item, list_1, bool_0));
					return true;
				}
				return false;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	private int zHisj7kZw4y(View view_0, Dictionary<string, Jg96Xv3cBNxjSZwP8gKg> dictionary_0, Func<Curve, GraphicsStyle, bool, string, DetailCurve> func_0)
	{
		int num = 0;
		foreach (Jg96Xv3cBNxjSZwP8gKg value in dictionary_0.Values)
		{
			if (value.Items.Count == 0)
			{
				continue;
			}
			foreach (Tuple<CurveLoop, Rect, List<Curve>, bool> item in value.Items)
			{
				try
				{
					FilledRegion filledRegion = FilledRegion.Create(pMrsjYm3OOw, value.TypeId, view_0.Id, new List<CurveLoop> { item.Item1 });
					ShopDomainSyncService.BKSsN6gBfAm(filledRegion, value.OwnerKey);
					if (value.EdgeStyle != null)
					{
						try
						{
							filledRegion.SetLineStyleId(value.EdgeStyle.Id);
						}
						catch
						{
						}
					}
					num++;
				}
				catch
				{
					foreach (Curve item2 in item.Item3)
					{
						func_0(item2, value.EdgeStyle, item.Item4, value.OwnerKey);
					}
				}
			}
		}
		return num;
	}

	private List<List<SceneDimension>> oO5sjOPSj5I(IList<SceneDimension> ilist_0, double double_1)
	{
		List<List<SceneDimension>> list = new List<List<SceneDimension>>();
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return list;
		}
		double num = Math.Max(0.2, 0.5 * FrameScale);
		double num2 = Math.Max(0.3, 1.0 * FrameScale);
		List<List<tIaQV03c6GGL6JEqAqDr>> list2 = new List<List<tIaQV03c6GGL6JEqAqDr>>();
		foreach (SceneDimension item2 in ilist_0)
		{
			if (item2 == null)
			{
				continue;
			}
			if (!string.Equals(item2.Orientation, "A", StringComparison.OrdinalIgnoreCase))
			{
				bool flag;
				double num3 = ((!(flag = item2.Orientation == "V")) ? Math.Min(item2.X1, item2.X2) : Math.Min(item2.Y1, item2.Y2));
				double num4 = ((!flag) ? Math.Max(item2.X1, item2.X2) : Math.Max(item2.Y1, item2.Y2));
				if ((num4 - num3) / 304.8 < double_1 * 2.0)
				{
					continue;
				}
				tIaQV03c6GGL6JEqAqDr item = new tIaQV03c6GGL6JEqAqDr
				{
					Dim = item2,
					oyk3crZutac = flag,
					lmC3cXvMLHL = num3,
					End = num4
				};
				List<tIaQV03c6GGL6JEqAqDr> list3 = null;
				foreach (List<tIaQV03c6GGL6JEqAqDr> item3 in list2)
				{
					tIaQV03c6GGL6JEqAqDr tIaQV03c6GGL6JEqAqDr2 = item3[0];
					if (tIaQV03c6GGL6JEqAqDr2.oyk3crZutac == flag && string.Equals(tIaQV03c6GGL6JEqAqDr2.Dim.Layer ?? "", item2.Layer ?? "", StringComparison.OrdinalIgnoreCase) && string.Equals(tIaQV03c6GGL6JEqAqDr2.Dim.r9osmANMYby ?? "", item2.r9osmANMYby ?? "", StringComparison.OrdinalIgnoreCase) && !(Math.Abs(tIaQV03c6GGL6JEqAqDr2.Dim.N0AsmoeEyRh - item2.N0AsmoeEyRh) > num))
					{
						list3 = item3;
						break;
					}
				}
				if (list3 == null)
				{
					list3 = new List<tIaQV03c6GGL6JEqAqDr>();
					list2.Add(list3);
				}
				list3.Add(item);
			}
			else
			{
				list.Add(new List<SceneDimension> { item2 });
			}
		}
		foreach (List<tIaQV03c6GGL6JEqAqDr> item4 in list2)
		{
			item4.Sort((tIaQV03c6GGL6JEqAqDr x, tIaQV03c6GGL6JEqAqDr y) =>
			{
				int num10 = x.lmC3cXvMLHL.CompareTo(y.lmC3cXvMLHL);
				return (num10 != 0) ? num10 : x.End.CompareTo(y.End);
			});
			bool[] array = new bool[item4.Count];
			for (int num5 = 0; num5 < item4.Count; num5++)
			{
				if (array[num5])
				{
					continue;
				}
				array[num5] = true;
				List<SceneDimension> list4 = new List<SceneDimension> { item4[num5].Dim };
				double lmC3cXvMLHL = item4[num5].lmC3cXvMLHL;
				double end = item4[num5].End;
				while (true)
				{
					int num6 = -1;
					double num7 = double.MaxValue;
					for (int num8 = 0; num8 < item4.Count; num8++)
					{
						if (array[num8])
						{
							continue;
						}
						if (Math.Abs(item4[num8].lmC3cXvMLHL - lmC3cXvMLHL) > num2 || !(Math.Abs(item4[num8].End - end) <= num2))
						{
							double num9 = Math.Abs(item4[num8].lmC3cXvMLHL - end);
							if (num9 <= num2 && num9 < num7)
							{
								num7 = num9;
								num6 = num8;
							}
						}
						else
						{
							array[num8] = true;
						}
					}
					if (num6 < 0)
					{
						break;
					}
					array[num6] = true;
					list4.Add(item4[num6].Dim);
					lmC3cXvMLHL = item4[num6].lmC3cXvMLHL;
					end = item4[num6].End;
				}
				list.Add(list4);
			}
		}
		return list;
	}

	private static string sWtsjqMTelR(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string text = string_0.Trim();
			if (!double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var _))
			{
				return text;
			}
			return "\u200e" + text;
		}
		return string_0;
	}

	private bool JOhsjgmhsQK(View view_0, List<SceneDimension> list_1, double double_1, List<SceneText> list_2)
	{
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass46_0 CS_0024_003C_003E8__locals38 = new _003C_003Ec__DisplayClass46_0();
		CS_0024_003C_003E8__locals38.gSY3Tb9MCpH = this;
		CS_0024_003C_003E8__locals38.BFt3TwI591A = view_0;
		if (list_1 == null || list_1.Count < 2)
		{
			return false;
		}
		CS_0024_003C_003E8__locals38.Qny3ThmtnWS = list_1[0];
		CS_0024_003C_003E8__locals38.MoN3TvFtpWo = CS_0024_003C_003E8__locals38.Qny3ThmtnWS.r9osmANMYby ?? "";
		CS_0024_003C_003E8__locals38.iby3TJQcCVt = CS_0024_003C_003E8__locals38.Qny3ThmtnWS.Orientation == "V";
		CS_0024_003C_003E8__locals38.ULq3TQxjfuj = Math.Max(double_1 * 2.0, 1.0 * FrameScale / 304.8);
		CS_0024_003C_003E8__locals38.LVo3TBPbo2N = Math.Max(double_1, 0.3 * FrameScale / 304.8);
		CS_0024_003C_003E8__locals38.YOk3TG0AjnS = Math.Max(CS_0024_003C_003E8__locals38.LVo3TBPbo2N, 3.0 * FrameScale / 304.8);
		CS_0024_003C_003E8__locals38.IBt3TD7f2rS = CS_0024_003C_003E8__locals38.Qny3ThmtnWS.N0AsmoeEyRh / 304.8;
		List<Point> list = new List<Point>(list_1.Count + 1);
		List<string> list2 = new List<string>(list_1.Count);
		for (int i = 0; i < list_1.Count; i++)
		{
			SceneDimension iwGfUosmEKvn1UoNYvB9 = list_1[i];
			double num = ((!CS_0024_003C_003E8__locals38.iby3TJQcCVt) ? Math.Abs(iwGfUosmEKvn1UoNYvB9.X2 - iwGfUosmEKvn1UoNYvB9.X1) : Math.Abs(iwGfUosmEKvn1UoNYvB9.Y2 - iwGfUosmEKvn1UoNYvB9.Y1));
			string item = (string.IsNullOrWhiteSpace(iwGfUosmEKvn1UoNYvB9.Text) ? Math.Round(num * iwGfUosmEKvn1UoNYvB9.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture) : iwGfUosmEKvn1UoNYvB9.Text.Trim());
			list2.Add(item);
			if (i == 0)
			{
				if (!CS_0024_003C_003E8__locals38.iby3TJQcCVt)
				{
					list.Add(new Point(Math.Min(iwGfUosmEKvn1UoNYvB9.X1, iwGfUosmEKvn1UoNYvB9.X2), (iwGfUosmEKvn1UoNYvB9.X1 > iwGfUosmEKvn1UoNYvB9.X2) ? iwGfUosmEKvn1UoNYvB9.Y2 : iwGfUosmEKvn1UoNYvB9.Y1));
				}
				else
				{
					list.Add(new Point((iwGfUosmEKvn1UoNYvB9.Y1 > iwGfUosmEKvn1UoNYvB9.Y2) ? iwGfUosmEKvn1UoNYvB9.X2 : iwGfUosmEKvn1UoNYvB9.X1, Math.Min(iwGfUosmEKvn1UoNYvB9.Y1, iwGfUosmEKvn1UoNYvB9.Y2)));
				}
			}
			if (!CS_0024_003C_003E8__locals38.iby3TJQcCVt)
			{
				list.Add(new Point(Math.Max(iwGfUosmEKvn1UoNYvB9.X1, iwGfUosmEKvn1UoNYvB9.X2), (iwGfUosmEKvn1UoNYvB9.X1 > iwGfUosmEKvn1UoNYvB9.X2) ? iwGfUosmEKvn1UoNYvB9.Y1 : iwGfUosmEKvn1UoNYvB9.Y2));
			}
			else
			{
				list.Add(new Point((iwGfUosmEKvn1UoNYvB9.Y1 > iwGfUosmEKvn1UoNYvB9.Y2) ? iwGfUosmEKvn1UoNYvB9.X1 : iwGfUosmEKvn1UoNYvB9.X2, Math.Max(iwGfUosmEKvn1UoNYvB9.Y1, iwGfUosmEKvn1UoNYvB9.Y2)));
			}
		}
		List<DetailCurve> list3 = new List<DetailCurve>();
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		try
		{
			ReferenceArray referenceArray = new ReferenceArray();
			foreach (Point item2 in list)
			{
				Point current = item2;
				DetailCurve detailCurve = CS_0024_003C_003E8__locals38.AWm3TZ2ISlW(current.X, current.Y);
				if (detailCurve == null || hashSet.Contains(detailCurve.Id))
				{
					detailCurve = CS_0024_003C_003E8__locals38.e9G3TPljeum(current.X, current.Y);
					list3.Add(detailCurve);
				}
				hashSet.Add(detailCurve.Id);
				referenceArray.Append(detailCurve.GeometryCurve.Reference);
			}
			Point val = list[0];
			Point val2 = list[list.Count - 1];
			Line line = ((!CS_0024_003C_003E8__locals38.iby3TJQcCVt) ? Line.CreateBound(P(Math.Min(val.X, val2.X), CS_0024_003C_003E8__locals38.Qny3ThmtnWS.N0AsmoeEyRh), P(Math.Max(val.X, val2.X), CS_0024_003C_003E8__locals38.Qny3ThmtnWS.N0AsmoeEyRh)) : Line.CreateBound(P(CS_0024_003C_003E8__locals38.Qny3ThmtnWS.N0AsmoeEyRh, Math.Min(val.Y, val2.Y)), P(CS_0024_003C_003E8__locals38.Qny3ThmtnWS.N0AsmoeEyRh, Math.Max(val.Y, val2.Y))));
			ElementId elementId = gm7sjpH9EYL.Fw53c1up2ec(CS_0024_003C_003E8__locals38.Qny3ThmtnWS.Layer);
			Dimension dimension = ((!(elementId != ElementId.InvalidElementId)) ? pMrsjYm3OOw.Create.NewDimension(CS_0024_003C_003E8__locals38.BFt3TwI591A, line, referenceArray) : pMrsjYm3OOw.Create.NewDimension(CS_0024_003C_003E8__locals38.BFt3TwI591A, line, referenceArray, pMrsjYm3OOw.GetElement(elementId) as DimensionType));
			if (dimension != null)
			{
				ShopDomainSyncService.BKSsN6gBfAm(dimension, CS_0024_003C_003E8__locals38.Qny3ThmtnWS.r9osmANMYby);
				foreach (DetailCurve item3 in list3)
				{
					ShopDomainSyncService.BKSsN6gBfAm(item3, CS_0024_003C_003E8__locals38.Qny3ThmtnWS.r9osmANMYby);
				}
				try
				{
					List<DimensionSegment> list4 = new List<DimensionSegment>();
					foreach (DimensionSegment segment in dimension.Segments)
					{
						if (segment != null)
						{
							list4.Add(segment);
						}
					}
					list4.Sort((DimensionSegment s1, DimensionSegment s2) =>
					{
						try
						{
							double num3 = ((!CS_0024_003C_003E8__locals38.iby3TJQcCVt) ? s1.Origin.X : s1.Origin.Y);
							double value = (CS_0024_003C_003E8__locals38.iby3TJQcCVt ? s2.Origin.Y : s2.Origin.X);
							return num3.CompareTo(value);
						}
						catch
						{
							return 0;
						}
					});
					for (int num2 = 0; num2 < list4.Count && num2 < list2.Count; num2++)
					{
						SceneDimension iwGfUosmEKvn1UoNYvB10 = ((num2 >= list_1.Count) ? CS_0024_003C_003E8__locals38.Qny3ThmtnWS : list_1[num2]);
						string text = Math.Round((!CS_0024_003C_003E8__locals38.iby3TJQcCVt) ? Math.Abs(iwGfUosmEKvn1UoNYvB10.X2 - iwGfUosmEKvn1UoNYvB10.X1) : Math.Abs(iwGfUosmEKvn1UoNYvB10.Y2 - iwGfUosmEKvn1UoNYvB10.Y1)).ToString("0", CultureInfo.InvariantCulture);
						if (string.Equals(list2[num2], text, StringComparison.Ordinal))
						{
							continue;
						}
						if (!string.Equals(list2[num2], "D" + text, StringComparison.OrdinalIgnoreCase))
						{
							try
							{
								list4[num2].ValueOverride = sWtsjqMTelR(list2[num2]);
							}
							catch
							{
								try
								{
									list4[num2].ValueOverride = " ";
								}
								catch
								{
								}
								list_2.Add(new SceneText
								{
									X = ((!CS_0024_003C_003E8__locals38.iby3TJQcCVt) ? (0.5 * (iwGfUosmEKvn1UoNYvB10.X1 + iwGfUosmEKvn1UoNYvB10.X2)) : (CS_0024_003C_003E8__locals38.Qny3ThmtnWS.N0AsmoeEyRh - 1.35 * FrameScale)),
									Y = ((!CS_0024_003C_003E8__locals38.iby3TJQcCVt) ? (CS_0024_003C_003E8__locals38.Qny3ThmtnWS.N0AsmoeEyRh + 1.35 * FrameScale) : (0.5 * (iwGfUosmEKvn1UoNYvB10.Y1 + iwGfUosmEKvn1UoNYvB10.Y2))),
									Text = list2[num2],
									Height = BaseTextMm * FrameScale,
									Layer = "HT_text",
									Align = "CENTER",
									omusmaMeFcL = ((!CS_0024_003C_003E8__locals38.iby3TJQcCVt) ? 0.0 : 90.0),
									qyMsmgQTnjY = CS_0024_003C_003E8__locals38.Qny3ThmtnWS.r9osmANMYby
								});
							}
						}
						else
						{
							try
							{
								list4[num2].Prefix = "D";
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
				return true;
			}
			throw new InvalidOperationException("NewDimension continuous null");
		}
		catch
		{
			foreach (DetailCurve item4 in list3)
			{
				try
				{
					if (item4 != null)
					{
						pMrsjYm3OOw.Delete(item4.Id);
					}
				}
				catch
				{
				}
			}
			return false;
		}
	}

	private bool V14sjanZoiB(View view_0, SceneDimension sceneDimension_0, double double_1, List<SceneText> list_1)
	{
		_003C_003Ec__DisplayClass47_0 obj = new _003C_003Ec__DisplayClass47_0();
		obj.svf3T2rjVSS = this;
		obj.fqB3TScqDpZ = sceneDimension_0;
		obj.DJ33TW0qgbr = view_0;
		if (!string.Equals(obj.fqB3TScqDpZ.Orientation, "A", StringComparison.OrdinalIgnoreCase))
		{
			obj.TFm3TfDVcnf = obj.fqB3TScqDpZ.r9osmANMYby ?? "";
			obj.a4r3TXvwM6g = obj.fqB3TScqDpZ.Orientation == "V";
			double num = ((!obj.a4r3TXvwM6g) ? Math.Abs(obj.fqB3TScqDpZ.X2 - obj.fqB3TScqDpZ.X1) : Math.Abs(obj.fqB3TScqDpZ.Y2 - obj.fqB3TScqDpZ.Y1));
			if (num / 304.8 >= double_1 * 2.0)
			{
				string text = (string.IsNullOrWhiteSpace(obj.fqB3TScqDpZ.Text) ? Math.Round(num * obj.fqB3TScqDpZ.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture) : obj.fqB3TScqDpZ.Text.Trim());
				obj.s6O3T8YN009 = Math.Max(double_1 * 2.0, 1.0 * FrameScale / 304.8);
				obj.Okj3TIDkjRI = Math.Max(double_1, 0.3 * FrameScale / 304.8);
				obj.jNl3T0275WI = obj.fqB3TScqDpZ.N0AsmoeEyRh / 304.8;
				obj.Q0K3TyVKJ76 = Math.Max(obj.Okj3TIDkjRI, 3.0 * FrameScale / 304.8);
				DetailCurve detailCurve = null;
				DetailCurve detailCurve2 = null;
				bool flag = false;
				bool flag2 = false;
				try
				{
					detailCurve = obj.bYM3T6eb8ks(obj.fqB3TScqDpZ.X1, obj.fqB3TScqDpZ.Y1);
					if (detailCurve == null)
					{
						detailCurve = obj.r2I3TrMIC8v(obj.fqB3TScqDpZ.X1, obj.fqB3TScqDpZ.Y1);
						flag = true;
					}
					detailCurve2 = obj.bYM3T6eb8ks(obj.fqB3TScqDpZ.X2, obj.fqB3TScqDpZ.Y2);
					if (detailCurve2 == null || detailCurve2.Id == detailCurve.Id)
					{
						detailCurve2 = obj.r2I3TrMIC8v(obj.fqB3TScqDpZ.X2, obj.fqB3TScqDpZ.Y2);
						flag2 = true;
					}
					ReferenceArray referenceArray = new ReferenceArray();
					referenceArray.Append(detailCurve.GeometryCurve.Reference);
					referenceArray.Append(detailCurve2.GeometryCurve.Reference);
					Line line = ((!obj.a4r3TXvwM6g) ? Line.CreateBound(P(Math.Min(obj.fqB3TScqDpZ.X1, obj.fqB3TScqDpZ.X2), obj.fqB3TScqDpZ.N0AsmoeEyRh), P(Math.Max(obj.fqB3TScqDpZ.X1, obj.fqB3TScqDpZ.X2), obj.fqB3TScqDpZ.N0AsmoeEyRh)) : Line.CreateBound(P(obj.fqB3TScqDpZ.N0AsmoeEyRh, Math.Min(obj.fqB3TScqDpZ.Y1, obj.fqB3TScqDpZ.Y2)), P(obj.fqB3TScqDpZ.N0AsmoeEyRh, Math.Max(obj.fqB3TScqDpZ.Y1, obj.fqB3TScqDpZ.Y2))));
					ElementId elementId = gm7sjpH9EYL.Fw53c1up2ec(obj.fqB3TScqDpZ.Layer);
					Dimension dimension = ((!(elementId != ElementId.InvalidElementId)) ? pMrsjYm3OOw.Create.NewDimension(obj.DJ33TW0qgbr, line, referenceArray) : pMrsjYm3OOw.Create.NewDimension(obj.DJ33TW0qgbr, line, referenceArray, pMrsjYm3OOw.GetElement(elementId) as DimensionType));
					if (dimension != null)
					{
						ShopDomainSyncService.BKSsN6gBfAm(dimension, obj.fqB3TScqDpZ.r9osmANMYby);
						if (flag && detailCurve != null)
						{
							ShopDomainSyncService.BKSsN6gBfAm(detailCurve, obj.fqB3TScqDpZ.r9osmANMYby);
						}
						if (flag2 && detailCurve2 != null)
						{
							ShopDomainSyncService.BKSsN6gBfAm(detailCurve2, obj.fqB3TScqDpZ.r9osmANMYby);
						}
						string text2 = Math.Round(num).ToString("0", CultureInfo.InvariantCulture);
						if (!string.Equals(text, text2, StringComparison.Ordinal))
						{
							if (!string.Equals(text, "D" + text2, StringComparison.OrdinalIgnoreCase))
							{
								try
								{
									dimension.ValueOverride = sWtsjqMTelR(text);
								}
								catch
								{
									try
									{
										dimension.ValueOverride = " ";
									}
									catch
									{
									}
									list_1.Add(new SceneText
									{
										X = ((!obj.a4r3TXvwM6g) ? (0.5 * (obj.fqB3TScqDpZ.X1 + obj.fqB3TScqDpZ.X2)) : (obj.fqB3TScqDpZ.N0AsmoeEyRh - 1.35 * FrameScale)),
										Y = ((!obj.a4r3TXvwM6g) ? (obj.fqB3TScqDpZ.N0AsmoeEyRh + 1.35 * FrameScale) : (0.5 * (obj.fqB3TScqDpZ.Y1 + obj.fqB3TScqDpZ.Y2))),
										Text = text,
										Height = BaseTextMm * FrameScale,
										Layer = "HT_text",
										Align = "CENTER",
										omusmaMeFcL = ((!obj.a4r3TXvwM6g) ? 0.0 : 90.0),
										qyMsmgQTnjY = obj.fqB3TScqDpZ.r9osmANMYby
									});
								}
							}
							else
							{
								try
								{
									dimension.Prefix = "D";
								}
								catch
								{
								}
							}
						}
						return true;
					}
					throw new InvalidOperationException("NewDimension null");
				}
				catch
				{
					_003C_003Ec__DisplayClass47_0 bMR3TqkAbrc = obj;
					try
					{
						if ((detailCurve != null) & flag)
						{
							pMrsjYm3OOw.Delete(detailCurve.Id);
						}
						if ((detailCurve2 != null) & flag2)
						{
							pMrsjYm3OOw.Delete(detailCurve2.Id);
						}
					}
					catch
					{
					}
					GraphicsStyle graphicsStyle = gm7sjpH9EYL.htJ3c8gYYCU(bMR3TqkAbrc.fqB3TScqDpZ.Layer, "SOLID");
					XYZ arg = P(bMR3TqkAbrc.fqB3TScqDpZ.X1, bMR3TqkAbrc.fqB3TScqDpZ.Y1);
					XYZ arg2 = P(bMR3TqkAbrc.fqB3TScqDpZ.X2, bMR3TqkAbrc.fqB3TScqDpZ.Y2);
					XYZ xYZ = ((!bMR3TqkAbrc.a4r3TXvwM6g) ? P(bMR3TqkAbrc.fqB3TScqDpZ.X1, bMR3TqkAbrc.fqB3TScqDpZ.N0AsmoeEyRh) : P(bMR3TqkAbrc.fqB3TScqDpZ.N0AsmoeEyRh, bMR3TqkAbrc.fqB3TScqDpZ.Y1));
					XYZ xYZ2 = ((!bMR3TqkAbrc.a4r3TXvwM6g) ? P(bMR3TqkAbrc.fqB3TScqDpZ.X2, bMR3TqkAbrc.fqB3TScqDpZ.N0AsmoeEyRh) : P(bMR3TqkAbrc.fqB3TScqDpZ.N0AsmoeEyRh, bMR3TqkAbrc.fqB3TScqDpZ.Y2));
					XYZ kn63T7dj9gZ = ((!bMR3TqkAbrc.a4r3TXvwM6g) ? XYZ.BasisY : XYZ.BasisX);
					double GsF3Tu4GPSx = 2.0 * FrameScale / 304.8;
					double NRO3TOOW7Db = 1.0 * FrameScale / 304.8;
					double DhK3T1qc5NV = 0.5 * FrameScale / 304.8;
					Func<XYZ, XYZ, Tuple<XYZ, XYZ>> func = (XYZ ptObj, XYZ ptDim) =>
					{
						double num3 = ((!bMR3TqkAbrc.a4r3TXvwM6g) ? (ptObj.Y - ptDim.Y) : (ptObj.X - ptDim.X));
						double num4 = ((num3 < 0.0) ? (-1.0) : 1.0);
						double num5 = Math.Max(0.0, Math.Min(GsF3Tu4GPSx, Math.Abs(num3) - DhK3T1qc5NV));
						return Tuple.Create(ptDim - kn63T7dj9gZ * (num4 * NRO3TOOW7Db), ptDim + kn63T7dj9gZ * (num4 * num5));
					};
					XYZ xYZ3 = new XYZ(1.0, 1.0, 0.0).Normalize() * (0.9 * FrameScale / 304.8);
					Tuple<XYZ, XYZ>[] array = new Tuple<XYZ, XYZ>[5]
					{
						func(arg, xYZ),
						func(arg2, xYZ2),
						Tuple.Create(xYZ - xYZ3, xYZ + xYZ3),
						Tuple.Create(xYZ2 - xYZ3, xYZ2 + xYZ3),
						Tuple.Create(xYZ, xYZ2)
					};
					foreach (Tuple<XYZ, XYZ> tuple in array)
					{
						if (!(tuple.Item1.DistanceTo(tuple.Item2) >= double_1))
						{
							continue;
						}
						try
						{
							DetailCurve detailCurve3 = pMrsjYm3OOw.Create.NewDetailCurve(bMR3TqkAbrc.DJ33TW0qgbr, Line.CreateBound(tuple.Item1, tuple.Item2));
							if (graphicsStyle != null)
							{
								detailCurve3.LineStyle = graphicsStyle;
							}
							ShopDomainSyncService.BKSsN6gBfAm(detailCurve3, bMR3TqkAbrc.fqB3TScqDpZ.r9osmANMYby);
						}
						catch
						{
						}
					}
					XYZ xYZ4 = (xYZ + xYZ2) * 0.5;
					list_1.Add(new SceneText
					{
						X = xYZ4.X * 304.8 - ((!bMR3TqkAbrc.a4r3TXvwM6g) ? 0.0 : (1.2 * FrameScale)),
						Y = xYZ4.Y * 304.8 + ((!bMR3TqkAbrc.a4r3TXvwM6g) ? (1.2 * FrameScale) : 0.0),
						Text = text,
						Height = BaseTextMm * FrameScale,
						Layer = bMR3TqkAbrc.fqB3TScqDpZ.Layer,
						Align = "CENTER",
						omusmaMeFcL = ((!bMR3TqkAbrc.a4r3TXvwM6g) ? 0.0 : 90.0),
						qyMsmgQTnjY = bMR3TqkAbrc.fqB3TScqDpZ.r9osmANMYby
					});
					return false;
				}
			}
			return false;
		}
		return VBVsjKH5wBe(obj.DJ33TW0qgbr, obj.fqB3TScqDpZ, double_1, list_1);
	}

	private bool VBVsjKH5wBe(View view_0, SceneDimension sceneDimension_0, double double_1, List<SceneText> list_1)
	{
		double num = sceneDimension_0.X2 - sceneDimension_0.X1;
		double num2 = sceneDimension_0.Y2 - sceneDimension_0.Y1;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 / 304.8 >= double_1 * 2.0)
		{
			string text = (string.IsNullOrWhiteSpace(sceneDimension_0.Text) ? Math.Round(num3 * sceneDimension_0.XYSsmklBOOc).ToString("0", CultureInfo.InvariantCulture) : sceneDimension_0.Text.Trim());
			double num4 = Math.Max(double_1 * 2.0, 1.0 * FrameScale / 304.8);
			XYZ xYZ = P(sceneDimension_0.X1, sceneDimension_0.Y1);
			XYZ xYZ2 = P(sceneDimension_0.X2, sceneDimension_0.Y2);
			XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
			XYZ xYZ4 = new XYZ(0.0 - xYZ3.Y, xYZ3.X, 0.0);
			double num5 = sceneDimension_0.N0AsmoeEyRh / 304.8;
			if (!(Math.Abs(num5) >= num4))
			{
				num5 = ((num5 < 0.0) ? (-1.0) : 1.0) * num4 * 1.5;
			}
			XYZ xYZ5 = xYZ + xYZ4 * num5;
			XYZ xYZ6 = xYZ2 + xYZ4 * num5;
			double num6 = ((num5 < 0.0) ? 1.0 : (-1.0));
			DetailCurve detailCurve = null;
			DetailCurve detailCurve2 = null;
			try
			{
				detailCurve = pMrsjYm3OOw.Create.NewDetailCurve(view_0, Line.CreateBound(xYZ5 + xYZ4 * (num6 * 0.25 * num4), xYZ5 + xYZ4 * (num6 * 2.0 * num4)));
				if (gm7sjpH9EYL.InvisibleStyle != null)
				{
					detailCurve.LineStyle = gm7sjpH9EYL.InvisibleStyle;
				}
				detailCurve2 = pMrsjYm3OOw.Create.NewDetailCurve(view_0, Line.CreateBound(xYZ6 + xYZ4 * (num6 * 0.25 * num4), xYZ6 + xYZ4 * (num6 * 2.0 * num4)));
				if (gm7sjpH9EYL.InvisibleStyle != null)
				{
					detailCurve2.LineStyle = gm7sjpH9EYL.InvisibleStyle;
				}
				ReferenceArray referenceArray = new ReferenceArray();
				referenceArray.Append(detailCurve.GeometryCurve.Reference);
				referenceArray.Append(detailCurve2.GeometryCurve.Reference);
				Line line = Line.CreateBound(xYZ5, xYZ6);
				ElementId elementId = gm7sjpH9EYL.Fw53c1up2ec(sceneDimension_0.Layer);
				Dimension dimension = ((!(elementId != ElementId.InvalidElementId)) ? pMrsjYm3OOw.Create.NewDimension(view_0, line, referenceArray) : pMrsjYm3OOw.Create.NewDimension(view_0, line, referenceArray, pMrsjYm3OOw.GetElement(elementId) as DimensionType));
				if (dimension != null)
				{
					ShopDomainSyncService.BKSsN6gBfAm(dimension, sceneDimension_0.r9osmANMYby);
					if (detailCurve != null)
					{
						ShopDomainSyncService.BKSsN6gBfAm(detailCurve, sceneDimension_0.r9osmANMYby);
					}
					if (detailCurve2 != null)
					{
						ShopDomainSyncService.BKSsN6gBfAm(detailCurve2, sceneDimension_0.r9osmANMYby);
					}
					string b = Math.Round(num3).ToString("0", CultureInfo.InvariantCulture);
					if (!string.Equals(text, b, StringComparison.Ordinal))
					{
						try
						{
							dimension.ValueOverride = sWtsjqMTelR(text);
						}
						catch
						{
						}
					}
					return true;
				}
				throw new InvalidOperationException("NewDimension aligned null");
			}
			catch
			{
				try
				{
					if (detailCurve != null)
					{
						pMrsjYm3OOw.Delete(detailCurve.Id);
					}
					if (detailCurve2 != null)
					{
						pMrsjYm3OOw.Delete(detailCurve2.Id);
					}
				}
				catch
				{
				}
				GraphicsStyle graphicsStyle = gm7sjpH9EYL.htJ3c8gYYCU(sceneDimension_0.Layer, "SOLID");
				double val = 2.0 * FrameScale / 304.8;
				double num7 = 1.0 * FrameScale / 304.8;
				double num8 = 0.5 * FrameScale / 304.8;
				double num9 = Math.Max(0.0, Math.Min(val, Math.Abs(num5) - num8));
				XYZ xYZ7 = (xYZ3 + xYZ4).Normalize() * (0.9 * FrameScale / 304.8);
				Tuple<XYZ, XYZ>[] array = new Tuple<XYZ, XYZ>[5]
				{
					Tuple.Create(xYZ5 - xYZ4 * (num6 * num7), xYZ5 + xYZ4 * (num6 * num9)),
					Tuple.Create(xYZ6 - xYZ4 * (num6 * num7), xYZ6 + xYZ4 * (num6 * num9)),
					Tuple.Create(xYZ5 - xYZ7, xYZ5 + xYZ7),
					Tuple.Create(xYZ6 - xYZ7, xYZ6 + xYZ7),
					Tuple.Create(xYZ5, xYZ6)
				};
				foreach (Tuple<XYZ, XYZ> tuple in array)
				{
					if (!(tuple.Item1.DistanceTo(tuple.Item2) >= double_1))
					{
						continue;
					}
					try
					{
						DetailCurve detailCurve3 = pMrsjYm3OOw.Create.NewDetailCurve(view_0, Line.CreateBound(tuple.Item1, tuple.Item2));
						if (graphicsStyle != null)
						{
							detailCurve3.LineStyle = graphicsStyle;
						}
						ShopDomainSyncService.BKSsN6gBfAm(detailCurve3, sceneDimension_0.r9osmANMYby);
					}
					catch
					{
					}
				}
				double num10 = Math.Atan2(num2, num) * 180.0 / Math.PI;
				if (!(num10 <= 90.0))
				{
					num10 -= 180.0;
				}
				if (num10 < -90.0)
				{
					num10 += 180.0;
				}
				XYZ xYZ8 = (xYZ5 + xYZ6) * 0.5 + xYZ4 * (1.2 * FrameScale / 304.8);
				list_1.Add(new SceneText
				{
					X = xYZ8.X * 304.8,
					Y = xYZ8.Y * 304.8,
					Text = text,
					Height = BaseTextMm * FrameScale,
					Layer = sceneDimension_0.Layer,
					Align = "CENTER",
					omusmaMeFcL = num10,
					qyMsmgQTnjY = sceneDimension_0.r9osmANMYby
				});
				return false;
			}
		}
		return false;
	}

	private TextNote J8osjEEvIJR(View view_0, SceneText sceneText_0)
	{
		if (sceneText_0 != null && !string.IsNullOrWhiteSpace(sceneText_0.Text))
		{
			try
			{
				double num = Math.Max(15.0, sceneText_0.Height) / FrameScale;
				double double_;
				if (num < 1.4 * BaseTextMm)
				{
					double_ = ((num < 0.85 * BaseTextMm) ? Math.Max(1.4, Math.Round(num * 2.0) / 2.0) : BaseTextMm);
				}
				else
				{
					double_ = TitleTextMm;
				}
				TextNoteOptions options = new TextNoteOptions(gm7sjpH9EYL.pYn3cu7fVei(double_, sceneText_0.Layer))
				{
					HorizontalAlignment = ((!(sceneText_0.Align == "LEFT")) ? ((sceneText_0.Align == "RIGHT") ? HorizontalTextAlignment.Right : HorizontalTextAlignment.Center) : HorizontalTextAlignment.Left),
					VerticalAlignment = VerticalTextAlignment.Middle,
					Rotation = sceneText_0.omusmaMeFcL * Math.PI / 180.0,
					KeepRotatedTextReadable = false
				};
				TextNote textNote = TextNote.Create(pMrsjYm3OOw, view_0.Id, P(sceneText_0.X, sceneText_0.Y), sceneText_0.Text, options);
				if (textNote != null && sceneText_0.Underline)
				{
					Autodesk.Revit.DB.FormattedText formattedText = textNote.GetFormattedText();
					formattedText.SetUnderlineStatus(isUnderlined: true);
					textNote.SetFormattedText(formattedText);
				}
				return textNote;
			}
			catch (Exception)
			{
				return null;
			}
		}
		return null;
	}

	private void hNAsj4ocNe3(TextNote textNote_0, SceneText sceneText_0, View view_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)textNote_0).get_BoundingBox(view_0);
		if (boundingBoxXYZ != null)
		{
			XYZ xYZ = new XYZ(0.5 * (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X), 0.5 * (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y), 0.0);
			double num = sceneText_0.omusmaMeFcL * Math.PI / 180.0;
			XYZ xYZ2 = new XYZ(Math.Cos(num), Math.Sin(num), 0.0);
			double num2 = ((Math.Abs(xYZ2.X) < Math.Abs(xYZ2.Y)) ? (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) : (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X));
			XYZ xYZ3 = P(sceneText_0.X, sceneText_0.Y);
			XYZ xYZ4 = xYZ3;
			if (sceneText_0.Align == "LEFT")
			{
				xYZ4 = xYZ3 + xYZ2 * (0.5 * num2);
			}
			else if (sceneText_0.Align == "RIGHT")
			{
				xYZ4 = xYZ3 - xYZ2 * (0.5 * num2);
			}
			XYZ xYZ5 = new XYZ(xYZ4.X - xYZ.X, xYZ4.Y - xYZ.Y, 0.0);
			if (!(xYZ5.GetLength() <= 1E-05))
			{
				ElementTransformUtils.MoveElement(pMrsjYm3OOw, textNote_0.Id, xYZ5);
			}
		}
	}

	public static bool WvqsjotdTy3(DrawingScene drawingScene_0, string string_0, double double_1, double double_2, double double_3, IDictionary<string, string> idictionary_0)
	{
		//IL_0dbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_105f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1098: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_110a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0beb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_147d: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1528: Unknown result type (might be due to invalid IL or missing references)
		//IL_1251: Unknown result type (might be due to invalid IL or missing references)
		//IL_128a: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1335: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1aab: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b56: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1705: Unknown result type (might be due to invalid IL or missing references)
		//IL_1733: Unknown result type (might be due to invalid IL or missing references)
		//IL_1765: Unknown result type (might be due to invalid IL or missing references)
		//IL_1797: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_17f3: Unknown result type (might be due to invalid IL or missing references)
		if (drawingScene_0 == null || string.IsNullOrWhiteSpace(string_0) || !(double_3 > 1E-06))
		{
			return false;
		}
		string text = string_0.Trim().ToUpperInvariant();
		double[] array = new double[11]
		{
			0.0, 1405.292, 2405.292, 7405.292, 8405.292, 10405.292, 11405.292, 12405.292, 13405.292, 15405.292,
			17405.292
		};
		switch (text)
		{
		case "HT_01":
		case "HT_02":
		case "HT_03":
		case "HT_04":
		case "HT_06":
		case "HT_07":
		case "HT_09":
		case "HT_10":
		case "HT_11":
		case "HT_12":
		case "HT_16":
		case "HT_22":
		{
			W0jsjkua5Sq(array[1], -900.0, array[10], -900.0);
			for (int j = 0; j < array.Length; j++)
			{
				W0jsjkua5Sq(array[j], 0.0, array[j], -900.0);
			}
			GCmsjAWnhUD(NBnsjF41teE("SHT"), 1905.292, -450.0, 220.0);
			GCmsjAWnhUD(NBnsjF41teE("DK"), 7905.292, -450.0, 220.0);
			GCmsjAWnhUD(NBnsjF41teE("CDT"), 9405.292, -450.0, 220.0);
			GCmsjAWnhUD(NBnsjF41teE("SCK"), 10905.292, -450.0, 220.0);
			GCmsjAWnhUD(NBnsjF41teE("MCK"), 11905.292, -450.0, 220.0);
			GCmsjAWnhUD(NBnsjF41teE("ALL_CK"), 12905.292, -450.0, 220.0);
			string text2 = NBnsjF41teE("Lenght");
			if (string.IsNullOrEmpty(text2))
			{
				text2 = NBnsjF41teE("Length");
			}
			GCmsjAWnhUD(text2, 14405.292, -450.0, 220.0);
			GCmsjAWnhUD(NBnsjF41teE("KL"), 16405.292, -450.0, 220.0);
			string text3 = NBnsjF41teE("L1");
			string text4 = NBnsjF41teE("L2");
			string text5 = NBnsjF41teE("L3");
			string string_1 = NBnsjF41teE("L4");
			string text6 = NBnsjF41teE("L5");
			string text7 = NBnsjF41teE("Goc");
			switch (text)
			{
			case "HT_06":
			case "HT_07":
				drawingScene_0.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep chu",
					Symbol = true,
					gl8sm2foyLO = new List<Point>
					{
						new Point(double_1 + 3405.292 * double_3, double_2 - 200.0 * double_3),
						new Point(double_1 + 3405.292 * double_3, double_2 - 650.0 * double_3),
						new Point(double_1 + 5455.292 * double_3, double_2 - 650.0 * double_3),
						new Point(double_1 + 6405.292 * double_3, double_2 - 230.0 * double_3)
					}
				});
				GCmsjAWnhUD(text3, 3073.35, -425.0, 165.0, "HT_text", 90.0);
				GCmsjAWnhUD(text4, 4430.0, -460.0, 165.0);
				GCmsjAWnhUD(text5, 5850.0, -330.0, 155.0);
				break;
			case "HT_01":
				W0jsjkua5Sq(3405.292, -650.0, 6405.292, -650.0, "HT_thep chu");
				GCmsjAWnhUD(text3, 4905.292, -410.0, 165.0);
				break;
			case "HT_02":
				drawingScene_0.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep chu",
					Symbol = true,
					gl8sm2foyLO = new List<Point>
					{
						new Point(double_1 + 3405.292 * double_3, double_2 - 650.0 * double_3),
						new Point(double_1 + 3405.292 * double_3, double_2 - 150.0 * double_3),
						new Point(double_1 + 6405.292 * double_3, double_2 - 150.0 * double_3)
					}
				});
				GCmsjAWnhUD(text3, 3073.35, -400.0, 165.0, "HT_text", 90.0);
				GCmsjAWnhUD(text4, 4905.292, -425.0, 165.0);
				break;
			case "HT_03":
				drawingScene_0.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep chu",
					Symbol = true,
					gl8sm2foyLO = new List<Point>
					{
						new Point(double_1 + 3405.292 * double_3, double_2 - 620.0 * double_3),
						new Point(double_1 + 5455.292 * double_3, double_2 - 620.0 * double_3),
						new Point(double_1 + 6405.292 * double_3, double_2 - 220.0 * double_3)
					}
				});
				GCmsjAWnhUD(text3, 4430.0, -430.0, 165.0);
				GCmsjAWnhUD(text4, 5850.0, -320.0, 155.0);
				break;
			case "HT_04":
				drawingScene_0.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep chu",
					Symbol = true,
					gl8sm2foyLO = new List<Point>
					{
						new Point(double_1 + 3405.292 * double_3, double_2 - 650.0 * double_3),
						new Point(double_1 + 3405.292 * double_3, double_2 - 150.0 * double_3),
						new Point(double_1 + 6405.292 * double_3, double_2 - 150.0 * double_3),
						new Point(double_1 + 6405.292 * double_3, double_2 - 650.0 * double_3)
					}
				});
				GCmsjAWnhUD(text3, 3073.35, -400.0, 165.0, "HT_text", 90.0);
				GCmsjAWnhUD(text4, 4905.292, -425.0, 165.0);
				GCmsjAWnhUD(text5, 6732.51, -400.0, 165.0, "HT_text", 90.0);
				break;
			case "HT_10":
			case "HT_11":
			case "HT_12":
				drawingScene_0.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep chu",
					Symbol = true,
					gl8sm2foyLO = new List<Point>
					{
						new Point(double_1 + 3405.292 * double_3, double_2 - 200.0 * double_3),
						new Point(double_1 + 3405.292 * double_3, double_2 - 650.0 * double_3),
						new Point(double_1 + 4855.292 * double_3, double_2 - 650.0 * double_3),
						new Point(double_1 + 5305.292 * double_3, double_2 - 250.0 * double_3),
						new Point(double_1 + 6455.292 * double_3, double_2 - 250.0 * double_3)
					}
				});
				GCmsjAWnhUD(text3, 3073.35, -425.0, 160.0, "HT_text", 90.0);
				GCmsjAWnhUD(text4, 4130.0, -470.0, 160.0);
				GCmsjAWnhUD(text5, 4950.0, -340.0, 150.0);
				GCmsjAWnhUD(string_1, 5880.0, -430.0, 160.0);
				break;
			case "HT_09":
				drawingScene_0.Polys.Add(new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep chu",
					Symbol = true,
					gl8sm2foyLO = new List<Point>
					{
						new Point(double_1 + 3355.292 * double_3, double_2 - 650.0 * double_3),
						new Point(double_1 + 4855.292 * double_3, double_2 - 650.0 * double_3),
						new Point(double_1 + 5305.292 * double_3, double_2 - 250.0 * double_3),
						new Point(double_1 + 6455.292 * double_3, double_2 - 250.0 * double_3)
					}
				});
				GCmsjAWnhUD(text3, 4105.0, -470.0, 160.0);
				GCmsjAWnhUD(text4, 4950.0, -340.0, 150.0);
				GCmsjAWnhUD(text5, 5880.0, -430.0, 160.0);
				break;
			case "HT_22":
			{
				double num2 = 3555.292;
				double num3 = 6255.292;
				double num4 = -660.0;
				double num5 = -240.0;
				double value = 0.41421356;
				ScenePolyline scenePolyline2 = new ScenePolyline
				{
					kjdsmf7ri0R = true,
					Layer = "HT_thep chu",
					Symbol = true,
					gl8sm2foyLO = new List<Point>
					{
						new Point(double_1 + 3610.292 * double_3, double_2 + num4 * double_3),
						new Point(double_1 + 6200.292 * double_3, double_2 + num4 * double_3),
						new Point(double_1 + num3 * double_3, double_2 + -605.0 * double_3),
						new Point(double_1 + num3 * double_3, double_2 + -295.0 * double_3),
						new Point(double_1 + 6200.292 * double_3, double_2 + num5 * double_3),
						new Point(double_1 + 3610.292 * double_3, double_2 + num5 * double_3),
						new Point(double_1 + num2 * double_3, double_2 + -295.0 * double_3),
						new Point(double_1 + num2 * double_3, double_2 + -605.0 * double_3)
					}
				};
				scenePolyline2.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(1, value));
				scenePolyline2.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(3, value));
				scenePolyline2.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(5, value));
				scenePolyline2.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(7, value));
				drawingScene_0.Polys.Add(scenePolyline2);
				W0jsjkua5Sq(6200.292, num5, 6020.292, -420.0, "HT_thep chu");
				W0jsjkua5Sq(num3, -295.0, 6075.292, -475.0, "HT_thep chu");
				string string_2;
				if (string.IsNullOrEmpty(text7))
				{
					string_2 = (string.IsNullOrEmpty(text6) ? text5 : text6);
				}
				else
				{
					string_2 = text7;
				}
				string text8 = ((double.TryParse(text3, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && double.TryParse(text4, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2) && !(result2 <= result)) ? text4 : text3);
				string string_3 = ((!(text8 == text4)) ? text4 : text3);
				GCmsjAWnhUD(text8, 4905.292, -125.0, 165.0);
				GCmsjAWnhUD(text8, 4905.292, -775.0, 165.0);
				GCmsjAWnhUD(string_3, 3230.0, -450.0, 165.0, "HT_text", 90.0);
				GCmsjAWnhUD(string_3, 6580.0, -450.0, 165.0, "HT_text", 90.0);
				GCmsjAWnhUD(string_2, 5935.0, -315.0, 150.0, "HT_text", 45.0);
				GCmsjAWnhUD(string_2, 6145.0, -525.0, 150.0, "HT_text", 45.0);
				break;
			}
			case "HT_16":
			{
				ScenePolyline scenePolyline = new ScenePolyline
				{
					kjdsmf7ri0R = false,
					Layer = "HT_thep chu",
					Symbol = true,
					gl8sm2foyLO = new List<Point>
					{
						new Point(double_1 + 3655.292 * double_3, double_2 - 450.0 * double_3),
						new Point(double_1 + 3405.292 * double_3, double_2 - 450.0 * double_3),
						new Point(double_1 + 3405.292 * double_3, double_2 - 650.0 * double_3),
						new Point(double_1 + 6405.292 * double_3, double_2 - 650.0 * double_3),
						new Point(double_1 + 6405.292 * double_3, double_2 - 450.0 * double_3),
						new Point(double_1 + 6155.292 * double_3, double_2 - 450.0 * double_3)
					}
				};
				scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(1, 1.0));
				scenePolyline.PeIsmy7IOYS.Add(new KeyValuePair<int, double>(3, 1.0));
				drawingScene_0.Polys.Add(scenePolyline);
				GCmsjAWnhUD(string.IsNullOrEmpty(text3) ? text7 : text3, 3073.35, -450.0, 165.0, "HT_text", 90.0);
				GCmsjAWnhUD(text4, 4905.292, -425.0, 165.0);
				GCmsjAWnhUD(string.IsNullOrEmpty(text5) ? text3 : text5, 6732.51, -450.0, 165.0, "HT_text", 90.0);
				break;
			}
			}
			return true;
		}
		case "HT_TIEUDE":
		{
			W0jsjkua5Sq(0.0, 0.0, array[10], 0.0);
			W0jsjkua5Sq(0.0, 2000.0, array[10], 2000.0);
			W0jsjkua5Sq(array[6], 1000.0, array[8], 1000.0);
			int[] array2 = new int[10] { 0, 1, 2, 3, 4, 5, 6, 8, 9, 10 };
			foreach (int num in array2)
			{
				W0jsjkua5Sq(array[num], 0.0, array[num], 2000.0);
			}
			W0jsjkua5Sq(array[7], 0.0, array[7], 1000.0);
			GCmsjAWnhUD("BẢNG THỐNG KÊ CỐT THÉP", 8702.646, 2550.0, 400.0, "HT_Name", 0.0, bool_0: true);
			GCmsjAWnhUD("TÊN", 702.646, 1320.0, 200.0);
			GCmsjAWnhUD("CẤU KIỆN", 702.646, 680.0, 200.0);
			GCmsjAWnhUD("SỐ", 1905.292, 1320.0, 200.0);
			GCmsjAWnhUD("HIỆU", 1905.292, 680.0, 200.0);
			GCmsjAWnhUD("HÌNH DẠNG &", 4905.292, 1320.0, 200.0);
			GCmsjAWnhUD("KÍCH THƯỚC (mm)", 4905.292, 680.0, 200.0);
			GCmsjAWnhUD("Ø", 7905.292, 1320.0, 200.0);
			GCmsjAWnhUD("(mm)", 7905.292, 680.0, 200.0);
			GCmsjAWnhUD("CHIỀU DÀI", 9405.292, 1480.0, 200.0);
			GCmsjAWnhUD("1 THANH", 9405.292, 1000.0, 200.0);
			GCmsjAWnhUD("(mm)", 9405.292, 520.0, 200.0);
			GCmsjAWnhUD("SỐ", 10905.292, 1320.0, 200.0);
			GCmsjAWnhUD("C.KIỆN", 10905.292, 680.0, 200.0);
			GCmsjAWnhUD("SỐ THANH", 12405.292, 1500.0, 200.0);
			GCmsjAWnhUD("MỘT", 11905.292, 680.0, 190.0);
			GCmsjAWnhUD("CK", 11905.292, 280.0, 190.0);
			GCmsjAWnhUD("TOÀN", 12905.292, 680.0, 190.0);
			GCmsjAWnhUD("BỘ", 12905.292, 280.0, 190.0);
			GCmsjAWnhUD("TỔNG", 14405.292, 1480.0, 200.0);
			GCmsjAWnhUD("CHIỀU DÀI", 14405.292, 1000.0, 200.0);
			GCmsjAWnhUD("(m)", 14405.292, 520.0, 200.0);
			GCmsjAWnhUD("TỔNG", 16405.292, 1480.0, 200.0);
			GCmsjAWnhUD("TRỌNG LƯỢNG", 16405.292, 1000.0, 190.0);
			GCmsjAWnhUD("(kg)", 16405.292, 520.0, 200.0);
			return true;
		}
		default:
			return false;
		}
		void GCmsjAWnhUD(string text9, double num6, double num7, double num8, string layer = "HT_text", double omusmaMeFcL = 0.0, bool bool_0 = false)
		{
			if (!string.IsNullOrWhiteSpace(text9))
			{
				drawingScene_0.Texts.Add(new SceneText
				{
					X = double_1 + num6 * double_3,
					Y = double_2 + num7 * double_3,
					Text = text9,
					Height = num8 * double_3,
					Layer = layer,
					Align = "CENTER",
					omusmaMeFcL = omusmaMeFcL,
					Underline = bool_0
				});
			}
		}
		string NBnsjF41teE(string text9, string result3 = "")
		{
			if (idictionary_0 == null)
			{
				return result3;
			}
			if (!idictionary_0.TryGetValue(text9, out var value2) || value2 == null)
			{
				foreach (KeyValuePair<string, string> item in idictionary_0)
				{
					if (string.Equals(item.Key, text9, StringComparison.OrdinalIgnoreCase) && item.Value != null)
					{
						return item.Value;
					}
				}
				return result3;
			}
			return value2;
		}
		void W0jsjkua5Sq(double num6, double num7, double num8, double num9, string layer = "HT_net khung")
		{
			drawingScene_0.Lines.Add(new SceneLine
			{
				X1 = double_1 + num6 * double_3,
				Y1 = double_2 + num7 * double_3,
				X2 = double_1 + num8 * double_3,
				Y2 = double_2 + num9 * double_3,
				Layer = layer,
				Symbol = true
			});
		}
	}

	internal static bool XAsDP4wCuqp5ZVDeGTmi()
	{
		return B3TINpwC5XvvMRCwdKDM == null;
	}
}

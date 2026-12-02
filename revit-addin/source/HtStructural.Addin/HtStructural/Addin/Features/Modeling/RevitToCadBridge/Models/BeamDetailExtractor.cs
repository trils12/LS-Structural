using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.Models;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using Wall = Autodesk.Revit.DB.Wall;

public static class BeamDetailExtractor
{
	private sealed class BDK6ERJspGVd4Pp3gOMs
	{
		public readonly double X;

		public readonly double Y;

		internal static object rr8MqR289LuDuaVoMmvj;

		public BDK6ERJspGVd4Pp3gOMs(double double_0, double double_1)
		{
			X = double_0;
			Y = double_1;
		}

		internal static bool elLFB228xKZZDH7mSOP6()
		{
			return rr8MqR289LuDuaVoMmvj == null;
		}
	}

	private sealed class K5yoD2Jst3Cc8EwJvcfE
	{
		public object Instance;

		public long WwWJszFhrOd;

		public string BvHJHVD1EOW;

		public long lyZJHnnuL5J;

		public object LevelName;

		public string WUmJHs3Flmh;

		public BDK6ERJspGVd4Pp3gOMs A;

		public BDK6ERJspGVd4Pp3gOMs B;

		public double UX;

		public double UY;

		public double nlGJHHH69BI;

		public double iMbJHUIK04h;

		public double LengthMm;

		public XYZ lgIJHLF1IKg;

		public XYZ RZ7JHCE439E;

		public XYZ W8GJHinbnwQ;

		public double WidthMm;

		public double HeightMm;

		public double LCsJHerAIZN;

		public double gHiJHlROUnD;

		public bool pWjJHMeeawD;

		public int Q9mJH9kgH1Y = -1;

		private static object kxhFD728jsNYnmCOJyE8;

		internal static bool EJRKbP28Nolj9u3yIerL()
		{
			return kxhFD728jsNYnmCOJyE8 == null;
		}
	}

	private sealed class YKIENVJHxCIk1jaKsxJ0
	{
		public long gKuJHmXlwmv;

		public string Kind;

		public object Mark;

		public List<BDK6ERJspGVd4Pp3gOMs> IupJHjEpeLO = new List<BDK6ERJspGVd4Pp3gOMs>();

		public double jNRJHNN2HgB;

		public double JA5JHcytlvD;

		public double kRKJHTsAleO;

		public double HtHJH3Gxkll;

		public double dG3JHZjGAC5;

		public double Fd0JHPmt5Zi;

		private static object nMnuRo28T3xc6UfdPIi9;

		internal static bool UQQyyW283qaQTsMcQah3()
		{
			return nMnuRo28T3xc6UfdPIi9 == null;
		}
	}

	private sealed class LHnEP3JHRoIATMSfNhfE
	{
		public long mPUJHJysyMa;

		public double eCNJHDslvpN;

		public double ThicknessMm;

		public double C4rJHbGAYQd;

		public double qXRJHvJVMZO;

		public double JlPJHBsWkAE;

		public double RNVJHGDb2nA;

		public List<List<BDK6ERJspGVd4Pp3gOMs>> WXGJHhkAX8B = new List<List<BDK6ERJspGVd4Pp3gOMs>>();

		public List<List<BDK6ERJspGVd4Pp3gOMs>> XaWJHwpOFRU = new List<List<BDK6ERJspGVd4Pp3gOMs>>();

		private static object z1YjKn28PifodX2hUbPl;

		internal static bool uDyAdg28RBMNUC4qVtha()
		{
			return z1YjKn28PifodX2hUbPl == null;
		}
	}

	private sealed class nyanwMJHQOYFp6FWtnrM
	{
		public string mT8JH6lFXSI;

		public long sSSJHr5yHwm;

		public bool DO0JHXLqjqw;

		public double lH1JH01rVZp;

		public double BjBJH2pEsBa;

		public double KVtJHfa6Jsf;

		public double PncJHIWyJi0;

		public double ebuJHyGvdS0;

		public double tvqJHS4SI6W;

		public double FguJHWMFdcY;

		public double KQ7JH8WWAIY;

		public double rF1JH50bqiS;

		private static object e4wgUc28DVRLNA1HL3xq;

		internal static bool wNt4sT28bdVLl1OAlgqE()
		{
			return e4wgUc28DVRLNA1HL3xq == null;
		}
	}

	private sealed class vl0GhEJHuPy8BPOucMH6
	{
		public int Id;

		public long IBBJH1l2RTO;

		public object LevelName;

		public BDK6ERJspGVd4Pp3gOMs BT9JH7ZRNgD;

		public double UX;

		public double UY;

		public double J2fJHOdb7lH;

		public double zfQJHqBnrm5;

		public XYZ WiLJHgoRefD;

		public XYZ tMRJHaM71HA;

		public List<K5yoD2Jst3Cc8EwJvcfE> Segments = new List<K5yoD2Jst3Cc8EwJvcfE>();

		public double Fv3JHKCNWAp;

		public double fbLJHENuDDU;

		public double bmbJH4aTGnd;

		public double MTgJHo68koF;

		public double xK7JHk29Stt;

		public double KJWJHAbEKWB;

		public double MWZJHFhE4E0;

		public string Mark;

		public bool MdWJHYI6xNP;

		private static object EbbAX728BrP9Xog6JbYH;

		internal static bool cvpI8S28GT8DrLld6vXp()
		{
			return EbbAX728BrP9Xog6JbYH == null;
		}
	}

	private sealed class q8gQWfJHdb0HCgIcLNPE
	{
		public double vCMJHp7MeAe;

		public double zCpJHt2Go5q;

		public double vdqJHzP1lFu;

		public string Kind;

		public string AxisName;

		private static object WrSEWS28wVjJ1IJCUttx;

		internal static bool wmRR4l28Qa2F6hI9bLc8()
		{
			return WrSEWS28wVjJ1IJCUttx == null;
		}
	}

	private sealed class iqCKKtJUV55L08j5mx3J
	{
		public double DiaMm;

		public int Quantity;

		public double S7VJUnIykAu;

		public bool X00JUsaOTEY;

		public int yA4JUHtUbPa;

		public string Tag;

		public double OYGJUUMyMfn;

		public double cNwJULqSTjJ;

		public double sqBJUCtTUec;

		private static object jhE8XI28rhiVgPFiYB6X;

		internal static bool WpHijl28X2hdccIadcCr()
		{
			return jhE8XI28rhiVgPFiYB6X == null;
		}
	}

	private static readonly object ikuewSjOdLt;

	private static readonly double[] VwYewWi3kiM;

	private static readonly string[] Ir7ew8o9k9T;

	private static readonly string[] lKGew5pvRSq;

	private static readonly string[] KsYewu4CgSE;

	private static readonly string[] dsZew1WWmWB;

	private static readonly Regex fSsew7QEmSG;

	internal static object JmkXKQQjuSWop0ssiIAy;

	public static List<Dictionary<string, object>> Xrpeh5Cxhha(BridgeDocumentContext bridgeDocumentContext_0, BridgeExportOptions bridgeExportOptions_0, ISet<long> iset_0, List<string> list_0)
	{
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		if (bridgeDocumentContext_0 == null || bridgeDocumentContext_0.Doc == null)
		{
			return list;
		}
		list_0 = list_0 ?? new List<string>();
		bridgeExportOptions_0 = bridgeExportOptions_0 ?? new BridgeExportOptions();
		if (bridgeExportOptions_0.Scope != BridgeScopeMode.Selection || (iset_0 != null && iset_0.Count != 0))
		{
			Document doc = bridgeDocumentContext_0.Doc;
			string object_ = IuFew0Lmddc(bridgeExportOptions_0.ConcreteGrade);
			string object_2 = Porew2vfFNC(bridgeExportOptions_0.MainSteelGrade, "CB400-V");
			string object_3 = Porew2vfFNC(bridgeExportOptions_0.StirrupSteelGrade, "CB300-V");
			HashSet<long> hashSet = null;
			if (bridgeExportOptions_0.Scope == BridgeScopeMode.SelectedLevels && bridgeExportOptions_0.SelectedLevelIds != null && bridgeExportOptions_0.SelectedLevelIds.Count > 0)
			{
				hashSet = new HashSet<long>(bridgeExportOptions_0.SelectedLevelIds);
			}
			IList<Element> list2 = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType()
				.ToElements();
			List<K5yoD2Jst3Cc8EwJvcfE> list3 = new List<K5yoD2Jst3Cc8EwJvcfE>();
			HashSet<long> hashSet2 = new HashSet<long>();
			double num = double.MaxValue;
			double num2 = double.MinValue;
			using Options options_ = new Options
			{
				ComputeReferences = false,
				DetailLevel = ViewDetailLevel.Medium,
				IncludeNonVisibleObjects = false
			};
			for (int i = 0; i < list2.Count; i++)
			{
				if (!(list2[i] is FamilyInstance { IsValidObject: not false } familyInstance))
				{
					continue;
				}
				try
				{
					if (!sBlehuNEQBo(doc, familyInstance))
					{
						continue;
					}
					long num3 = familyInstance.Id.HRlnAakAwKx();
					Level level = bridgeDocumentContext_0.TsSeGrC5QYt(familyInstance);
					long num4 = level?.Id.HRlnAakAwKx() ?? (-1L);
					string object_4 = ((level == null) ? string.Empty : (level.Name ?? string.Empty));
					bool bool_ = true;
					if (iset_0 != null && !iset_0.Contains(num3))
					{
						bool_ = false;
					}
					if (hashSet != null && !hashSet.Contains(num4))
					{
						bool_ = false;
					}
					K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE = ataehO0uXcb(bridgeDocumentContext_0, familyInstance, num3, num4, object_4, bool_, options_);
					if (k5yoD2Jst3Cc8EwJvcfE == null)
					{
						continue;
					}
					list3.Add(k5yoD2Jst3Cc8EwJvcfE);
					if (k5yoD2Jst3Cc8EwJvcfE.pWjJHMeeawD)
					{
						hashSet2.Add(k5yoD2Jst3Cc8EwJvcfE.lyZJHnnuL5J);
						if (!(k5yoD2Jst3Cc8EwJvcfE.gHiJHlROUnD >= num))
						{
							num = k5yoD2Jst3Cc8EwJvcfE.gHiJHlROUnD;
						}
						if (k5yoD2Jst3Cc8EwJvcfE.LCsJHerAIZN > num2)
						{
							num2 = k5yoD2Jst3Cc8EwJvcfE.LCsJHerAIZN;
						}
					}
				}
				catch (Exception ex)
				{
					list_0.Add("Bo qua dam ID " + familyInstance.Id.HRlnAakAwKx().ToString((IFormatProvider?)ikuewSjOdLt) + ": " + ex.Message);
				}
			}
			bool flag = false;
			for (int j = 0; j < list3.Count; j++)
			{
				if (list3[j].pWjJHMeeawD)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				List<K5yoD2Jst3Cc8EwJvcfE> list4 = new List<K5yoD2Jst3Cc8EwJvcfE>();
				for (int k = 0; k < list3.Count; k++)
				{
					K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE2 = list3[k];
					if (k5yoD2Jst3Cc8EwJvcfE2.pWjJHMeeawD || hashSet2.Contains(k5yoD2Jst3Cc8EwJvcfE2.lyZJHnnuL5J) || (k5yoD2Jst3Cc8EwJvcfE2.LCsJHerAIZN >= num - 1200.0 && k5yoD2Jst3Cc8EwJvcfE2.gHiJHlROUnD <= num2 + 1200.0))
					{
						list4.Add(k5yoD2Jst3Cc8EwJvcfE2);
					}
				}
				List<YKIENVJHxCIk1jaKsxJ0> list5 = rqkehaGVGdN(bridgeDocumentContext_0, doc, num - 1500.0, num2 + 1500.0, options_);
				List<LHnEP3JHRoIATMSfNhfE> list_1 = gr5ehoEUsOD(bridgeDocumentContext_0, doc, num - 800.0, num2 + 800.0, options_);
				List<nyanwMJHQOYFp6FWtnrM> list_2 = lZXehYblbBS(bridgeDocumentContext_0, doc, num - 500.0, num2 + 500.0);
				List<vl0GhEJHuPy8BPOucMH6> list6 = L5fehdRtBLN(bridgeDocumentContext_0, list4, list5);
				for (int l = 0; l < list6.Count; l++)
				{
					vl0GhEJHuPy8BPOucMH6 vl0GhEJHuPy8BPOucMH7 = list6[l];
					vl0GhEJHuPy8BPOucMH7.MdWJHYI6xNP = sxiewntoA8V((BDK6ERJspGVd4Pp3gOMs)(object)vl0GhEJHuPy8BPOucMH7, list5);
				}
				int int_ = 1;
				HashSet<string> hashSet_ = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
				for (int m = 0; m < list6.Count; m++)
				{
					vl0GhEJHuPy8BPOucMH6 vl0GhEJHuPy8BPOucMH8 = list6[m];
					bool flag2 = false;
					for (int n = 0; n < vl0GhEJHuPy8BPOucMH8.Segments.Count; n++)
					{
						if (vl0GhEJHuPy8BPOucMH8.Segments[n].pWjJHMeeawD)
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2)
					{
						continue;
					}
					if (iset_0 != null)
					{
						vl0GhEJHuPy8BPOucMH8 = S0Sehp6Q5lN(bridgeDocumentContext_0, vl0GhEJHuPy8BPOucMH8);
						if (vl0GhEJHuPy8BPOucMH8 == null || vl0GhEJHuPy8BPOucMH8.Segments.Count == 0)
						{
							continue;
						}
						vl0GhEJHuPy8BPOucMH8.MdWJHYI6xNP = sxiewntoA8V((BDK6ERJspGVd4Pp3gOMs)(object)vl0GhEJHuPy8BPOucMH8, list5);
					}
					try
					{
						Dictionary<string, object> dictionary = oxMewUkiXsc(bridgeDocumentContext_0, bridgeExportOptions_0, vl0GhEJHuPy8BPOucMH8, list6, list4, list5, list_1, list_2, object_, object_2, object_3, hashSet_, ref int_, list_0);
						if (dictionary != null)
						{
							list.Add(dictionary);
						}
					}
					catch (Exception ex2)
					{
						list_0.Add("Khong the trich xuat tuyen dam " + (vl0GhEJHuPy8BPOucMH8.Mark ?? ("#" + (m + 1).ToString((IFormatProvider?)ikuewSjOdLt))) + ": " + ex2.Message);
					}
				}
				return list;
			}
			return list;
		}
		return list;
	}

	private static bool sBlehuNEQBo(Document document_0, object object_1)
	{
		if (((Element)object_1).Category == null || ((Element)object_1).Category.Id.HRlnAakAwKx() != -2001320L)
		{
			return false;
		}
		if (!(((Element)object_1).Location is LocationCurve locationCurve) || locationCurve.Curve == null)
		{
			return false;
		}
		Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
		object obj;
		if (parameter != null)
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_0129;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0129;
		IL_0099:
		Curve curve = locationCurve.Curve;
		XYZ endPoint = curve.GetEndPoint(0);
		XYZ endPoint2 = curve.GetEndPoint(1);
		double num = endPoint2.X - endPoint.X;
		double num2 = endPoint2.Y - endPoint.Y;
		double value = endPoint2.Z - endPoint.Z;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (!(BridgeDocumentContext.QGVeGvTfyTK(num3) < 150.0))
		{
			if (Math.Abs(value) / num3 <= 0.55)
			{
				if (!(curve is Line))
				{
					XYZ xYZ = curve.Evaluate(0.5, normalized: true);
					XYZ source = 0.5 * (endPoint + endPoint2);
					if (BridgeDocumentContext.QGVeGvTfyTK(xYZ.DistanceTo(source)) > 35.0)
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}
		return false;
		IL_006c:
		object obj2;
		if (ynUeh1B1VkA((string?)obj2 + " " + (((Element)object_1).Name ?? string.Empty)) || YhSeh7PTnc1(document_0, (Element)object_1))
		{
			return false;
		}
		goto IL_0099;
		IL_0129:
		if (string.Equals(((string)obj).Trim(), "HT_NoneBeam", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		StructuralInstanceUsage structuralUsage = ((FamilyInstance)object_1).StructuralUsage;
		if (structuralUsage == StructuralInstanceUsage.TrussChord || structuralUsage == StructuralInstanceUsage.TrussWeb || structuralUsage == StructuralInstanceUsage.KickerBracing || structuralUsage == StructuralInstanceUsage.Brace || structuralUsage == StructuralInstanceUsage.HorizontalBracing)
		{
			return false;
		}
		StructuralMaterialType structuralMaterialType = ((FamilyInstance)object_1).StructuralMaterialType;
		if (structuralMaterialType == StructuralMaterialType.Steel || structuralMaterialType == StructuralMaterialType.Wood)
		{
			return false;
		}
		if (structuralMaterialType != StructuralMaterialType.Concrete && structuralMaterialType != StructuralMaterialType.PrecastConcrete)
		{
			FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
			if (symbol != null)
			{
				obj2 = symbol.FamilyName;
				if (obj2 != null)
				{
					goto IL_006c;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = string.Empty;
			goto IL_006c;
		}
		goto IL_0099;
	}

	private static bool ynUeh1B1VkA(string string_4)
	{
		if (!string.IsNullOrWhiteSpace(string_4))
		{
			string text = string_4.ToUpperInvariant();
			if (text.IndexOf("WIDE FLANGE", StringComparison.Ordinal) >= 0 || text.IndexOf("UNIVERSAL BEAM", StringComparison.Ordinal) >= 0 || text.IndexOf("HOLLOW", StringComparison.Ordinal) >= 0 || text.IndexOf("HSS", StringComparison.Ordinal) >= 0 || text.IndexOf("IPE", StringComparison.Ordinal) >= 0 || text.IndexOf("HEA", StringComparison.Ordinal) >= 0 || text.IndexOf("HEB", StringComparison.Ordinal) >= 0 || text.IndexOf("PURLIN", StringComparison.Ordinal) >= 0 || text.IndexOf("XA GO", StringComparison.Ordinal) >= 0 || text.IndexOf("XÀ GỒ", StringComparison.Ordinal) >= 0 || text.IndexOf("THEP HINH", StringComparison.Ordinal) >= 0)
			{
				return true;
			}
			return text.IndexOf("THÉP HÌNH", StringComparison.Ordinal) >= 0;
		}
		return false;
	}

	private static bool YhSeh7PTnc1(Document document_0, Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.STRUCTURAL_MATERIAL_PARAM);
		if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.ElementId && document_0.GetElement(parameter.AsElementId()) is Material material)
		{
			string text = (material.Name ?? string.Empty).ToUpperInvariant();
			string text2 = (material.MaterialClass ?? string.Empty).ToUpperInvariant();
			if (text2.IndexOf("METAL", StringComparison.Ordinal) >= 0 || text2.IndexOf("STEEL", StringComparison.Ordinal) >= 0 || text.IndexOf("STEEL", StringComparison.Ordinal) >= 0 || text.IndexOf("SS400", StringComparison.Ordinal) >= 0 || text.IndexOf("Q235", StringComparison.Ordinal) >= 0 || text.IndexOf("Q345", StringComparison.Ordinal) >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private static K5yoD2Jst3Cc8EwJvcfE ataehO0uXcb(BridgeDocumentContext bridgeDocumentContext_0, object object_1, long long_0, long long_1, object object_2, bool bool_0, Options options_0)
	{
		if (!(((Element)object_1).Location is LocationCurve locationCurve) || locationCurve.Curve == null)
		{
			return null;
		}
		XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
		XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
		double num = endPoint2.X - endPoint.X;
		double num2 = endPoint2.Y - endPoint.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (!(num3 >= 1E-05))
		{
			return null;
		}
		XYZ xYZ = new XYZ(num / num3, num2 / num3, 0.0);
		XYZ xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
		FamilySymbol symbol = ((FamilyInstance)object_1).Symbol;
		double num4 = HhTew6nWiQL(symbol, KsYewu4CgSE, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, BuiltInParameter.FAMILY_WIDTH_PARAM);
		if (!(num4 > 0.0))
		{
			num4 = HhTew6nWiQL((Element)object_1, KsYewu4CgSE, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, BuiltInParameter.FAMILY_WIDTH_PARAM);
		}
		double num5 = HhTew6nWiQL(symbol, dsZew1WWmWB, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, BuiltInParameter.FAMILY_HEIGHT_PARAM);
		if (num5 <= 0.0)
		{
			num5 = HhTew6nWiQL((Element)object_1, dsZew1WWmWB, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, BuiltInParameter.FAMILY_HEIGHT_PARAM);
		}
		if ((!(num4 > 0.0) || num5 <= 0.0) && symbol != null)
		{
			Match match = fSsew7QEmSG.Match(symbol.Name ?? string.Empty);
			if (match.Success && double.TryParse(match.Groups[1].Value, NumberStyles.Float, (IFormatProvider?)ikuewSjOdLt, out var result) && double.TryParse(match.Groups[2].Value, NumberStyles.Float, (IFormatProvider?)ikuewSjOdLt, out var result2))
			{
				if (!(num4 > 0.0))
				{
					num4 = result;
				}
				if (num5 <= 0.0)
				{
					num5 = result2;
				}
			}
		}
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = double.NaN;
		double double_5 = double.NaN;
		bool bool_1 = false;
		vJDehqTuSR9((Element)object_1, endPoint, xYZ, xYZ2, num3, options_0, out double_, out double_2, out double_3, out bool_1, out double_4, out double_5);
		if (!(num4 > 0.0) && double_ > 0.0)
		{
			num4 = Math.Round(double_ / 5.0) * 5.0;
		}
		if (!(num5 > 0.0) && double_2 > 0.0)
		{
			num5 = Math.Round(double_2 / 5.0) * 5.0;
		}
		if (!(num4 > 0.0))
		{
			num4 = 220.0;
		}
		if (!(num5 > 0.0))
		{
			num5 = 500.0;
		}
		num4 = giFewyOdxkV(Math.Round(num4, 1), 100.0, 2500.0);
		num5 = giFewyOdxkV(Math.Round(num5, 1), 150.0, 3500.0);
		if (!bool_1)
		{
			double_3 = sAXehgLAugr((Element)object_1, num4);
		}
		BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox((View)null);
		if (double.IsNaN(double_4))
		{
			Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.STRUCTURAL_ELEVATION_AT_TOP);
			if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double && boundingBoxXYZ != null && Math.Abs(parameter.AsDouble() - boundingBoxXYZ.Max.Z) < 1.0)
			{
				double_4 = parameter.AsDouble();
			}
		}
		if (double.IsNaN(double_4))
		{
			double_4 = boundingBoxXYZ?.Max.Z ?? Math.Max(endPoint.Z, endPoint2.Z);
		}
		double num6 = Math.Round(bridgeDocumentContext_0.Bh7eGwltOY6(double_4), 1);
		double gHiJHlROUnD = Math.Round(num6 - num5, 1);
		XYZ xYZ3 = new XYZ(endPoint.X + xYZ2.X * double_3, endPoint.Y + xYZ2.Y * double_3, endPoint.Z);
		XYZ xYZ4 = new XYZ(endPoint2.X + xYZ2.X * double_3, endPoint2.Y + xYZ2.Y * double_3, endPoint2.Z);
		bridgeDocumentContext_0.qmmeGQHG1aI(xYZ3, out var double_6, out var double_7);
		bridgeDocumentContext_0.qmmeGQHG1aI(xYZ4, out var double_8, out var double_9);
		if (!(double_6 <= double_8 + 0.5) || (Math.Abs(double_6 - double_8) <= 0.5 && double_7 > double_9))
		{
			double num7 = double_6;
			double_6 = double_8;
			double_8 = num7;
			double num8 = double_7;
			double_7 = double_9;
			double_9 = num8;
			XYZ xYZ5 = xYZ3;
			xYZ3 = xYZ4;
			xYZ4 = xYZ5;
		}
		double num9 = double_8 - double_6;
		double num10 = double_9 - double_7;
		double num11 = Math.Sqrt(num9 * num9 + num10 * num10);
		if (num11 >= 150.0)
		{
			double num12 = num9 / num11;
			double num13 = num10 / num11;
			string wUmJHs3Flmh = EP5ewr0IorW(((Element)object_1).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString());
			return new K5yoD2Jst3Cc8EwJvcfE
			{
				Instance = object_1,
				WwWJszFhrOd = long_0,
				BvHJHVD1EOW = (((Element)object_1).UniqueId ?? long_0.ToString((IFormatProvider?)ikuewSjOdLt)),
				lyZJHnnuL5J = long_1,
				LevelName = object_2,
				WUmJHs3Flmh = wUmJHs3Flmh,
				A = new BDK6ERJspGVd4Pp3gOMs(double_6, double_7),
				B = new BDK6ERJspGVd4Pp3gOMs(double_8, double_9),
				UX = num12,
				UY = num13,
				nlGJHHH69BI = 0.0 - num13,
				iMbJHUIK04h = num12,
				LengthMm = num11,
				RZ7JHCE439E = xYZ3,
				W8GJHinbnwQ = xYZ4,
				lgIJHLF1IKg = 0.5 * (xYZ3 + xYZ4),
				WidthMm = num4,
				HeightMm = num5,
				LCsJHerAIZN = num6,
				gHiJHlROUnD = gHiJHlROUnD,
				pWjJHMeeawD = bool_0
			};
		}
		return null;
	}

	private static void vJDehqTuSR9(Element element_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, double double_1, Options options_0, out double double_2, out double double_3, out double double_4, out bool bool_0, out double double_5, out double double_6)
	{
		double_2 = 0.0;
		double_3 = 0.0;
		double_4 = 0.0;
		bool_0 = false;
		double_5 = double.NaN;
		double_6 = double.NaN;
		List<IDisposable> list = new List<IDisposable>();
		try
		{
			GeometryElement geometryElement = element_0.get_Geometry(options_0);
			if (geometryElement == null)
			{
				return;
			}
			list.Add(geometryElement);
			double M06JUxM3CaU = double.MaxValue;
			double yhqJUmNA3w1 = double.MinValue;
			double BZLJUT3gKO8 = double.MaxValue;
			double FaRJU3RKdUE = double.MinValue;
			double js0JUjXBdnQ = double.MaxValue;
			double LCEJUNFdg3p = double.MinValue;
			int O9PJUceYjy2 = 0;
			int SYyJUZln7Ey = 0;
			ottewwVq6UQ(geometryElement, list, (XYZ pt) =>
			{
				XYZ xYZ = pt - xyz_0;
				double num5 = xYZ.X * xyz_1.X + xYZ.Y * xyz_1.Y;
				double num6 = xYZ.X * xyz_2.X + xYZ.Y * xyz_2.Y;
				if (!(num6 >= M06JUxM3CaU))
				{
					M06JUxM3CaU = num6;
				}
				if (!(num6 <= yhqJUmNA3w1))
				{
					yhqJUmNA3w1 = num6;
				}
				if (!(pt.Z >= js0JUjXBdnQ))
				{
					js0JUjXBdnQ = pt.Z;
				}
				if (!(pt.Z <= LCEJUNFdg3p))
				{
					LCEJUNFdg3p = pt.Z;
				}
				O9PJUceYjy2++;
				if (num5 >= 0.15 * double_1 && num5 <= 0.85 * double_1)
				{
					if (num6 < BZLJUT3gKO8)
					{
						BZLJUT3gKO8 = num6;
					}
					if (!(num6 <= FaRJU3RKdUE))
					{
						FaRJU3RKdUE = num6;
					}
					SYyJUZln7Ey++;
				}
			});
			if (O9PJUceYjy2 >= 4)
			{
				double num = ((SYyJUZln7Ey < 4) ? M06JUxM3CaU : BZLJUT3gKO8);
				double num2 = ((SYyJUZln7Ey < 4) ? yhqJUmNA3w1 : FaRJU3RKdUE);
				double num3 = BridgeDocumentContext.QGVeGvTfyTK(num2 - num);
				double num4 = BridgeDocumentContext.QGVeGvTfyTK(LCEJUNFdg3p - js0JUjXBdnQ);
				if (!(num3 < 80.0) && num3 <= 3000.0)
				{
					double_2 = num3;
					double_4 = 0.5 * (num + num2);
					bool_0 = true;
				}
				if (num4 >= 120.0 && num4 <= 4000.0)
				{
					double_3 = num4;
					double_5 = LCEJUNFdg3p;
					double_6 = js0JUjXBdnQ;
				}
			}
		}
		catch
		{
		}
		finally
		{
			tFQewQt2qea(list);
		}
	}

	private static double sAXehgLAugr(Element element_0, double double_1)
	{
		double num = 0.0;
		try
		{
			Parameter parameter = element_0.get_Parameter(BuiltInParameter.Y_OFFSET_VALUE);
			if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
			{
				num += BridgeDocumentContext.QGVeGvTfyTK(parameter.AsDouble());
			}
			Parameter parameter2 = element_0.get_Parameter(BuiltInParameter.Y_JUSTIFICATION);
			if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.Integer)
			{
				switch (parameter2.AsInteger())
				{
				case 3:
					num += 0.5 * double_1;
					break;
				case 0:
					num -= 0.5 * double_1;
					break;
				}
			}
		}
		catch
		{
		}
		return BridgeDocumentContext.A9CeGB6unEF(num);
	}

	private static List<YKIENVJHxCIk1jaKsxJ0> rqkehaGVGdN(BridgeDocumentContext bridgeDocumentContext_0, Document document_0, double double_1, double double_2, Options options_0)
	{
		List<YKIENVJHxCIk1jaKsxJ0> list = new List<YKIENVJHxCIk1jaKsxJ0>();
		IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType()
			.ToElements();
		for (int i = 0; i < list2.Count; i++)
		{
			Element element = list2[i];
			if (element != null && element.IsValidObject)
			{
				YKIENVJHxCIk1jaKsxJ0 yKIENVJHxCIk1jaKsxJ = JqBehK351AJ(bridgeDocumentContext_0, element, "Column", double_1, double_2, options_0);
				if (yKIENVJHxCIk1jaKsxJ != null)
				{
					list.Add(yKIENVJHxCIk1jaKsxJ);
				}
			}
		}
		IList<Element> list3 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Walls).OfClass(typeof(Wall)).WhereElementIsNotElementType()
			.ToElements();
		for (int j = 0; j < list3.Count; j++)
		{
			if (!(list3[j] is Wall { IsValidObject: not false } wall))
			{
				continue;
			}
			Parameter parameter = ((Element)wall).get_Parameter(BuiltInParameter.WALL_STRUCTURAL_SIGNIFICANT);
			if (wall.StructuralUsage != StructuralWallUsage.NonBearing || (parameter != null && parameter.HasValue && parameter.AsInteger() == 1))
			{
				YKIENVJHxCIk1jaKsxJ0 yKIENVJHxCIk1jaKsxJ2 = qFWehEXoM77(bridgeDocumentContext_0, wall, double_1, double_2);
				if (yKIENVJHxCIk1jaKsxJ2 != null)
				{
					list.Add(yKIENVJHxCIk1jaKsxJ2);
				}
			}
		}
		return list;
	}

	private static YKIENVJHxCIk1jaKsxJ0 JqBehK351AJ(BridgeDocumentContext bridgeDocumentContext_0, Element element_0, string string_4, double double_1, double double_2, Options options_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return null;
		}
		double num = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Min.Z);
		double num2 = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Max.Z);
		if (!(num2 < double_1) && num <= double_2)
		{
			List<BDK6ERJspGVd4Pp3gOMs> list = new List<BDK6ERJspGVd4Pp3gOMs>();
			if (element_0 is FamilyInstance familyInstance)
			{
				Transform transform = familyInstance.GetTransform();
				XYZ xYZ = new XYZ(transform.BasisX.X, transform.BasisX.Y, 0.0);
				XYZ xYZ2 = new XYZ(transform.BasisY.X, transform.BasisY.Y, 0.0);
				if (xYZ.GetLength() > 0.0001 && xYZ2.GetLength() > 0.0001)
				{
					xYZ = xYZ.Normalize();
					xYZ2 = xYZ2.Normalize();
					List<XYZ> list2 = new List<XYZ>();
					W89ehA6Boe6(element_0, options_0, list2);
					if (list2.Count >= 4)
					{
						XYZ origin = transform.Origin;
						double num3 = double.MaxValue;
						double num4 = double.MinValue;
						double num5 = double.MaxValue;
						double num6 = double.MinValue;
						double num7 = double.MaxValue;
						double num8 = double.MinValue;
						for (int i = 0; i < list2.Count; i++)
						{
							XYZ xYZ3 = list2[i];
							XYZ xYZ4 = xYZ3 - origin;
							double num9 = xYZ4.X * xYZ.X + xYZ4.Y * xYZ.Y;
							double num10 = xYZ4.X * xYZ2.X + xYZ4.Y * xYZ2.Y;
							if (num9 < num3)
							{
								num3 = num9;
							}
							if (num9 > num4)
							{
								num4 = num9;
							}
							if (!(num10 >= num5))
							{
								num5 = num10;
							}
							if (!(num10 <= num6))
							{
								num6 = num10;
							}
							if (!(xYZ3.Z >= num7))
							{
								num7 = xYZ3.Z;
							}
							if (!(xYZ3.Z <= num8))
							{
								num8 = xYZ3.Z;
							}
						}
						if (!(BridgeDocumentContext.QGVeGvTfyTK(num4 - num3) <= 50.0) && BridgeDocumentContext.QGVeGvTfyTK(num6 - num5) > 50.0)
						{
							num = bridgeDocumentContext_0.Bh7eGwltOY6(num7);
							num2 = bridgeDocumentContext_0.Bh7eGwltOY6(num8);
							if (!(num2 >= double_1) || !(num <= double_2))
							{
								return null;
							}
							XYZ[] array = new XYZ[4]
							{
								origin + xYZ * num3 + xYZ2 * num5,
								origin + xYZ * num4 + xYZ2 * num5,
								origin + xYZ * num4 + xYZ2 * num6,
								origin + xYZ * num3 + xYZ2 * num6
							};
							for (int j = 0; j < 4; j++)
							{
								bridgeDocumentContext_0.qmmeGQHG1aI(array[j], out var double_3, out var double_4);
								list.Add(new BDK6ERJspGVd4Pp3gOMs(double_3, double_4));
							}
						}
					}
					if (list.Count < 4)
					{
						FamilySymbol symbol = familyInstance.Symbol;
						double num11 = HhTew6nWiQL(symbol, new string[6] { "b", "B", "Width", "bf", "b cột", "Bề rộng" }, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, BuiltInParameter.FAMILY_WIDTH_PARAM);
						if (!(num11 > 0.0))
						{
							num11 = HhTew6nWiQL(familyInstance, new string[4] { "b", "B", "Width", "b cột" }, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, BuiltInParameter.FAMILY_WIDTH_PARAM);
						}
						double num12 = HhTew6nWiQL(symbol, new string[7] { "h", "H", "Depth", "Height", "d", "h cột", "Chiều cao" }, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, BuiltInParameter.FAMILY_HEIGHT_PARAM);
						if (!(num12 > 0.0))
						{
							num12 = HhTew6nWiQL(familyInstance, new string[5] { "h", "H", "Depth", "Height", "h cột" }, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, BuiltInParameter.FAMILY_HEIGHT_PARAM);
						}
						if (num11 > 50.0 && num12 > 50.0)
						{
							XYZ xYZ5 = 0.5 * (boundingBoxXYZ.Min + boundingBoxXYZ.Max);
							double num13 = 0.5 * BridgeDocumentContext.A9CeGB6unEF(num11);
							double num14 = 0.5 * BridgeDocumentContext.A9CeGB6unEF(num12);
							XYZ[] array2 = new XYZ[4]
							{
								xYZ5 - xYZ * num13 - xYZ2 * num14,
								xYZ5 + xYZ * num13 - xYZ2 * num14,
								xYZ5 + xYZ * num13 + xYZ2 * num14,
								xYZ5 - xYZ * num13 + xYZ2 * num14
							};
							for (int k = 0; k < 4; k++)
							{
								bridgeDocumentContext_0.qmmeGQHG1aI(array2[k], out var double_5, out var double_6);
								list.Add(new BDK6ERJspGVd4Pp3gOMs(double_5, double_6));
							}
						}
					}
				}
			}
			if (list.Count < 4)
			{
				double double_7 = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Min.X);
				double double_8 = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Max.X);
				double double_9 = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Min.Y);
				double double_10 = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Max.Y);
				list.Add(new BDK6ERJspGVd4Pp3gOMs(double_7, double_9));
				list.Add(new BDK6ERJspGVd4Pp3gOMs(double_8, double_9));
				list.Add(new BDK6ERJspGVd4Pp3gOMs(double_8, double_10));
				list.Add(new BDK6ERJspGVd4Pp3gOMs(double_7, double_10));
			}
			return I8geh4Bigwo(element_0.Id.HRlnAakAwKx(), string_4, EP5ewr0IorW(element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()), list, num, num2);
		}
		return null;
	}

	private static YKIENVJHxCIk1jaKsxJ0 qFWehEXoM77(BridgeDocumentContext bridgeDocumentContext_0, object object_1, double double_1, double double_2)
	{
		BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox((View)null);
		if (boundingBoxXYZ != null)
		{
			double num = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Min.Z);
			double num2 = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Max.Z);
			if (!(num2 >= double_1) || num > double_2)
			{
				return null;
			}
			List<BDK6ERJspGVd4Pp3gOMs> list = new List<BDK6ERJspGVd4Pp3gOMs>();
			if (((Element)object_1).Location is LocationCurve { Curve: Line curve })
			{
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				XYZ xYZ = new XYZ(endPoint2.X - endPoint.X, endPoint2.Y - endPoint.Y, 0.0);
				if (!(xYZ.GetLength() <= 0.0001))
				{
					xYZ = xYZ.Normalize();
					XYZ xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
					double num3 = 0.5 * ((Wall)object_1).Width;
					if (!(num3 > 0.0001))
					{
						num3 = BridgeDocumentContext.A9CeGB6unEF(100.0);
					}
					XYZ[] array = new XYZ[4]
					{
						endPoint - xYZ2 * num3,
						endPoint2 - xYZ2 * num3,
						endPoint2 + xYZ2 * num3,
						endPoint + xYZ2 * num3
					};
					for (int i = 0; i < 4; i++)
					{
						bridgeDocumentContext_0.qmmeGQHG1aI(array[i], out var double_3, out var double_4);
						list.Add(new BDK6ERJspGVd4Pp3gOMs(double_3, double_4));
					}
				}
			}
			if (list.Count < 4)
			{
				double double_5 = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Min.X);
				double double_6 = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Max.X);
				double double_7 = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Min.Y);
				double double_8 = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Max.Y);
				list.Add(new BDK6ERJspGVd4Pp3gOMs(double_5, double_7));
				list.Add(new BDK6ERJspGVd4Pp3gOMs(double_6, double_7));
				list.Add(new BDK6ERJspGVd4Pp3gOMs(double_6, double_8));
				list.Add(new BDK6ERJspGVd4Pp3gOMs(double_5, double_8));
			}
			return I8geh4Bigwo(((Element)object_1).Id.HRlnAakAwKx(), "Wall", EP5ewr0IorW(((Element)object_1).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()), list, num, num2);
		}
		return null;
	}

	private static YKIENVJHxCIk1jaKsxJ0 I8geh4Bigwo(long long_0, string string_4, object object_1, List<BDK6ERJspGVd4Pp3gOMs> list_0, double double_1, double double_2)
	{
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		for (int i = 0; i < list_0.Count; i++)
		{
			BDK6ERJspGVd4Pp3gOMs bDK6ERJspGVd4Pp3gOMs = list_0[i];
			if (!(bDK6ERJspGVd4Pp3gOMs.X >= num))
			{
				num = bDK6ERJspGVd4Pp3gOMs.X;
			}
			if (!(bDK6ERJspGVd4Pp3gOMs.X <= num2))
			{
				num2 = bDK6ERJspGVd4Pp3gOMs.X;
			}
			if (!(bDK6ERJspGVd4Pp3gOMs.Y >= num3))
			{
				num3 = bDK6ERJspGVd4Pp3gOMs.Y;
			}
			if (!(bDK6ERJspGVd4Pp3gOMs.Y <= num4))
			{
				num4 = bDK6ERJspGVd4Pp3gOMs.Y;
			}
		}
		if (!(num2 - num >= 60.0) || !(num4 - num3 >= 60.0))
		{
			return null;
		}
		return new YKIENVJHxCIk1jaKsxJ0
		{
			gKuJHmXlwmv = long_0,
			Kind = string_4,
			Mark = object_1,
			IupJHjEpeLO = list_0,
			jNRJHNN2HgB = num,
			JA5JHcytlvD = num2,
			kRKJHTsAleO = num3,
			HtHJH3Gxkll = num4,
			dG3JHZjGAC5 = double_1,
			Fd0JHPmt5Zi = double_2
		};
	}

	private static List<LHnEP3JHRoIATMSfNhfE> gr5ehoEUsOD(BridgeDocumentContext bridgeDocumentContext_0, Document document_0, double double_1, double double_2, Options options_0)
	{
		List<LHnEP3JHRoIATMSfNhfE> list = new List<LHnEP3JHRoIATMSfNhfE>();
		IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Floors).OfClass(typeof(Floor)).WhereElementIsNotElementType()
			.ToElements();
		for (int i = 0; i < list2.Count; i++)
		{
			if (!(list2[i] is Floor { IsValidObject: not false } floor))
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)floor).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			double num = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Max.Z);
			double num2 = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Min.Z);
			if (!(num < double_1) && !(num2 > double_2))
			{
				double num3 = 0.0;
				Parameter parameter = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
				if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
				{
					num3 = BridgeDocumentContext.QGVeGvTfyTK(parameter.AsDouble());
				}
				if (!(num3 > 0.0))
				{
					num3 = Math.Max(80.0, num - num2);
				}
				if (!(num3 < 40.0) && !(num3 > 1200.0))
				{
					LHnEP3JHRoIATMSfNhfE lHnEP3JHRoIATMSfNhfE = new LHnEP3JHRoIATMSfNhfE
					{
						mPUJHJysyMa = floor.Id.HRlnAakAwKx(),
						eCNJHDslvpN = Math.Round(num, 1),
						ThicknessMm = Math.Round(num3, 0),
						C4rJHbGAYQd = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Min.X),
						qXRJHvJVMZO = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Max.X),
						JlPJHBsWkAE = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Min.Y),
						RNVJHGDb2nA = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Max.Y)
					};
					IFjehkcKx67(bridgeDocumentContext_0, floor, options_0, lHnEP3JHRoIATMSfNhfE.WXGJHhkAX8B, lHnEP3JHRoIATMSfNhfE.XaWJHwpOFRU);
					list.Add(lHnEP3JHRoIATMSfNhfE);
				}
			}
		}
		return list;
	}

	private static void IFjehkcKx67(BridgeDocumentContext bridgeDocumentContext_0, Element element_0, Options options_0, List<List<BDK6ERJspGVd4Pp3gOMs>> list_0, List<List<BDK6ERJspGVd4Pp3gOMs>> list_1)
	{
		List<IDisposable> list = new List<IDisposable>();
		try
		{
			GeometryElement geometryElement = element_0.get_Geometry(options_0);
			if (geometryElement == null)
			{
				return;
			}
			list.Add(geometryElement);
			foreach (GeometryObject item in geometryElement)
			{
				Solid solid = item as Solid;
				if (solid == null || solid.Volume <= 1E-06 || solid.Faces == null)
				{
					continue;
				}
				foreach (Face face in solid.Faces)
				{
					PlanarFace planarFace = face as PlanarFace;
					if (planarFace == null || planarFace.FaceNormal.Z < 0.85)
					{
						continue;
					}
					IList<CurveLoop> edgesAsCurveLoops = planarFace.GetEdgesAsCurveLoops();
					if (edgesAsCurveLoops == null || edgesAsCurveLoops.Count == 0)
					{
						continue;
					}
					for (int i = 0; i < edgesAsCurveLoops.Count; i++)
					{
						CurveLoop curveLoop = edgesAsCurveLoops[i];
						List<BDK6ERJspGVd4Pp3gOMs> list2 = new List<BDK6ERJspGVd4Pp3gOMs>();
						foreach (Curve item2 in curveLoop)
						{
							IList<XYZ> list3 = item2.Tessellate();
							if (list3 == null || list3.Count <= 1)
							{
								bridgeDocumentContext_0.qmmeGQHG1aI(item2.GetEndPoint(0), out var double_, out var double_2);
								list2.Add(new BDK6ERJspGVd4Pp3gOMs(double_, double_2));
								continue;
							}
							for (int j = 0; j < list3.Count - 1; j++)
							{
								bridgeDocumentContext_0.qmmeGQHG1aI(list3[j], out var double_3, out var double_4);
								list2.Add(new BDK6ERJspGVd4Pp3gOMs(double_3, double_4));
							}
						}
						if (list2.Count >= 3 && !(Math.Abs(JJ1ewGkfvoS(list2)) < 10000.0))
						{
							bool flag = true;
							try
							{
								flag = curveLoop.IsCounterclockwise(planarFace.FaceNormal);
							}
							catch
							{
								flag = JJ1ewGkfvoS(list2) > 0.0;
							}
							if (!flag)
							{
								list_1.Add(list2);
							}
							else
							{
								list_0.Add(list2);
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		finally
		{
			tFQewQt2qea(list);
		}
	}

	private static void W89ehA6Boe6(Element element_0, Options options_0, List<XYZ> list_0)
	{
		List<IDisposable> list = new List<IDisposable>();
		try
		{
			GeometryElement geometryElement = element_0.get_Geometry(options_0);
			if (!(geometryElement == null))
			{
				list.Add(geometryElement);
				rABehFJNNgv(geometryElement, Transform.Identity, list_0, list);
			}
		}
		catch
		{
		}
		finally
		{
			tFQewQt2qea(list);
		}
	}

	private static void rABehFJNNgv(GeometryElement geometryElement_0, Transform transform_0, List<XYZ> list_0, List<IDisposable> list_1)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >1E-06, Edges: not null } solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry != null)
					{
						list_1.Add(symbolGeometry);
						rABehFJNNgv(symbolGeometry, transform_0.Multiply(geometryInstance.Transform), list_0, list_1);
					}
				}
				continue;
			}
			foreach (Edge edge in solid.Edges)
			{
				IList<XYZ> list = edge.Tessellate();
				if (list != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						list_0.Add(transform_0.OfPoint(list[i]));
					}
				}
			}
		}
	}

	private static List<nyanwMJHQOYFp6FWtnrM> lZXehYblbBS(BridgeDocumentContext bridgeDocumentContext_0, Document document_0, double double_1, double double_2)
	{
		List<nyanwMJHQOYFp6FWtnrM> list = new List<nyanwMJHQOYFp6FWtnrM>();
		IList<Element> list2 = new FilteredElementCollector(document_0).OfClass(typeof(Opening)).WhereElementIsNotElementType().ToElements();
		for (int i = 0; i < list2.Count; i++)
		{
			if (!(list2[i] is Opening { IsValidObject: not false, Host: { Category: not null } host } opening) || host.Category.Id.HRlnAakAwKx() != -2001320L)
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)opening).get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				continue;
			}
			double num = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Min.Z);
			double num2 = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Max.Z);
			if (num2 < double_1 || num > double_2)
			{
				continue;
			}
			bool dO0JHXLqjqw = false;
			try
			{
				CurveArray boundaryCurves = opening.BoundaryCurves;
				if (boundaryCurves != null && boundaryCurves.Size > 0)
				{
					int num3 = 0;
					foreach (Curve item in boundaryCurves)
					{
						if (item is Arc)
						{
							num3++;
						}
					}
					if (num3 > 0 && num3 == boundaryCurves.Size)
					{
						dO0JHXLqjqw = true;
					}
				}
			}
			catch
			{
			}
			double num4 = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Min.X);
			double num5 = bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Max.X);
			double num6 = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Min.Y);
			double num7 = bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Max.Y);
			list.Add(new nyanwMJHQOYFp6FWtnrM
			{
				mT8JH6lFXSI = (opening.UniqueId ?? opening.Id.HRlnAakAwKx().ToString((IFormatProvider?)ikuewSjOdLt)),
				sSSJHr5yHwm = host.Id.HRlnAakAwKx(),
				DO0JHXLqjqw = dO0JHXLqjqw,
				lH1JH01rVZp = 0.5 * (num4 + num5),
				BjBJH2pEsBa = 0.5 * (num6 + num7),
				KVtJHfa6Jsf = 0.5 * (num + num2),
				PncJHIWyJi0 = num4,
				ebuJHyGvdS0 = num5,
				tvqJHS4SI6W = num6,
				FguJHWMFdcY = num7,
				KQ7JH8WWAIY = num,
				rF1JH50bqiS = num2
			});
		}
		return list;
	}

	private static List<vl0GhEJHuPy8BPOucMH6> L5fehdRtBLN(BridgeDocumentContext bridgeDocumentContext_0, List<K5yoD2Jst3Cc8EwJvcfE> list_0, List<YKIENVJHxCIk1jaKsxJ0> list_1)
	{
		List<K5yoD2Jst3Cc8EwJvcfE> list = (from s in list_0
			orderby s.lyZJHnnuL5J, (!(Math.Abs(s.UX) >= Math.Abs(s.UY))) ? 1 : 0, Math.Round(s.A.Y / 50.0), Math.Round(s.A.X / 50.0)
			select s).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			list[num].Q9mJH9kgH1Y = -1;
		}
		List<vl0GhEJHuPy8BPOucMH6> list2 = new List<vl0GhEJHuPy8BPOucMH6>();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE = list[num2];
			if (k5yoD2Jst3Cc8EwJvcfE.Q9mJH9kgH1Y >= 0)
			{
				continue;
			}
			vl0GhEJHuPy8BPOucMH6 vl0GhEJHuPy8BPOucMH7 = new vl0GhEJHuPy8BPOucMH6
			{
				Id = list2.Count,
				IBBJH1l2RTO = k5yoD2Jst3Cc8EwJvcfE.lyZJHnnuL5J,
				LevelName = k5yoD2Jst3Cc8EwJvcfE.LevelName,
				BT9JH7ZRNgD = k5yoD2Jst3Cc8EwJvcfE.A,
				UX = k5yoD2Jst3Cc8EwJvcfE.UX,
				UY = k5yoD2Jst3Cc8EwJvcfE.UY,
				J2fJHOdb7lH = k5yoD2Jst3Cc8EwJvcfE.nlGJHHH69BI,
				zfQJHqBnrm5 = k5yoD2Jst3Cc8EwJvcfE.iMbJHUIK04h
			};
			k5yoD2Jst3Cc8EwJvcfE.Q9mJH9kgH1Y = vl0GhEJHuPy8BPOucMH7.Id;
			vl0GhEJHuPy8BPOucMH7.Segments.Add(k5yoD2Jst3Cc8EwJvcfE);
			bool flag = true;
			while (flag)
			{
				flag = false;
				VLDehtk5PmG(vl0GhEJHuPy8BPOucMH7);
				for (int num3 = 0; num3 < list.Count; num3++)
				{
					K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE2 = list[num3];
					if (k5yoD2Jst3Cc8EwJvcfE2.Q9mJH9kgH1Y >= 0 || k5yoD2Jst3Cc8EwJvcfE2.lyZJHnnuL5J != vl0GhEJHuPy8BPOucMH7.IBBJH1l2RTO || Math.Abs(vl0GhEJHuPy8BPOucMH7.UX * k5yoD2Jst3Cc8EwJvcfE2.UX + vl0GhEJHuPy8BPOucMH7.UY * k5yoD2Jst3Cc8EwJvcfE2.UY) < 0.9986295 || Math.Abs(k5yoD2Jst3Cc8EwJvcfE2.LCsJHerAIZN - vl0GhEJHuPy8BPOucMH7.xK7JHk29Stt) > 800.0)
					{
						continue;
					}
					double num4 = 0.5 * (k5yoD2Jst3Cc8EwJvcfE2.A.X + k5yoD2Jst3Cc8EwJvcfE2.B.X);
					double num5 = 0.5 * (k5yoD2Jst3Cc8EwJvcfE2.A.Y + k5yoD2Jst3Cc8EwJvcfE2.B.Y);
					double num6 = Math.Abs((num4 - vl0GhEJHuPy8BPOucMH7.BT9JH7ZRNgD.X) * vl0GhEJHuPy8BPOucMH7.J2fJHOdb7lH + (num5 - vl0GhEJHuPy8BPOucMH7.BT9JH7ZRNgD.Y) * vl0GhEJHuPy8BPOucMH7.zfQJHqBnrm5);
					double num7 = 0.5 * Math.Abs(vl0GhEJHuPy8BPOucMH7.bmbJH4aTGnd - k5yoD2Jst3Cc8EwJvcfE2.WidthMm);
					double num8 = Math.Max(0.5 * Math.Max(vl0GhEJHuPy8BPOucMH7.bmbJH4aTGnd, k5yoD2Jst3Cc8EwJvcfE2.WidthMm), 150.0) + num7;
					if (num6 > num8)
					{
						continue;
					}
					double val = akUewJwx4FN((BDK6ERJspGVd4Pp3gOMs)(object)vl0GhEJHuPy8BPOucMH7, k5yoD2Jst3Cc8EwJvcfE2.A);
					double val2 = akUewJwx4FN((BDK6ERJspGVd4Pp3gOMs)(object)vl0GhEJHuPy8BPOucMH7, k5yoD2Jst3Cc8EwJvcfE2.B);
					double num9 = Math.Min(val, val2);
					double num10 = Math.Max(val, val2);
					if (Math.Min(vl0GhEJHuPy8BPOucMH7.fbLJHENuDDU, num10) - Math.Max(vl0GhEJHuPy8BPOucMH7.Fv3JHKCNWAp, num9) > 250.0)
					{
						continue;
					}
					double num11 = 0.0;
					double double_ = 0.0;
					if (num9 <= vl0GhEJHuPy8BPOucMH7.fbLJHENuDDU)
					{
						if (!(num10 >= vl0GhEJHuPy8BPOucMH7.Fv3JHKCNWAp))
						{
							num11 = vl0GhEJHuPy8BPOucMH7.Fv3JHKCNWAp - num10;
							double_ = 0.5 * (num10 + vl0GhEJHuPy8BPOucMH7.Fv3JHKCNWAp);
						}
					}
					else
					{
						num11 = num9 - vl0GhEJHuPy8BPOucMH7.fbLJHENuDDU;
						double_ = 0.5 * (vl0GhEJHuPy8BPOucMH7.fbLJHENuDDU + num9);
					}
					if (num11 > 2600.0)
					{
						continue;
					}
					if (!(num11 <= 120.0))
					{
						double num12 = e9VewVp6mB9((BDK6ERJspGVd4Pp3gOMs)(object)vl0GhEJHuPy8BPOucMH7, double_, list_1);
						double num13 = Math.Max(num12 + 160.0, 800.0);
						if (num11 > num13 || (num11 > 300.0 && num12 <= 0.0))
						{
							continue;
						}
					}
					k5yoD2Jst3Cc8EwJvcfE2.Q9mJH9kgH1Y = vl0GhEJHuPy8BPOucMH7.Id;
					vl0GhEJHuPy8BPOucMH7.Segments.Add(k5yoD2Jst3Cc8EwJvcfE2);
					flag = true;
				}
			}
			cEIehzBjn3g(bridgeDocumentContext_0, vl0GhEJHuPy8BPOucMH7);
			list2.Add(vl0GhEJHuPy8BPOucMH7);
		}
		return list2;
	}

	private static vl0GhEJHuPy8BPOucMH6 S0Sehp6Q5lN(BridgeDocumentContext bridgeDocumentContext_0, object object_1)
	{
		bool flag = true;
		for (int i = 0; i < ((vl0GhEJHuPy8BPOucMH6)object_1).Segments.Count; i++)
		{
			if (!((vl0GhEJHuPy8BPOucMH6)object_1).Segments[i].pWjJHMeeawD)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return (vl0GhEJHuPy8BPOucMH6)object_1;
		}
		vl0GhEJHuPy8BPOucMH6 vl0GhEJHuPy8BPOucMH7 = new vl0GhEJHuPy8BPOucMH6
		{
			Id = ((vl0GhEJHuPy8BPOucMH6)object_1).Id,
			IBBJH1l2RTO = ((vl0GhEJHuPy8BPOucMH6)object_1).IBBJH1l2RTO,
			LevelName = ((vl0GhEJHuPy8BPOucMH6)object_1).LevelName,
			BT9JH7ZRNgD = ((vl0GhEJHuPy8BPOucMH6)object_1).BT9JH7ZRNgD,
			UX = ((vl0GhEJHuPy8BPOucMH6)object_1).UX,
			UY = ((vl0GhEJHuPy8BPOucMH6)object_1).UY,
			J2fJHOdb7lH = ((vl0GhEJHuPy8BPOucMH6)object_1).J2fJHOdb7lH,
			zfQJHqBnrm5 = ((vl0GhEJHuPy8BPOucMH6)object_1).zfQJHqBnrm5
		};
		for (int j = 0; j < ((vl0GhEJHuPy8BPOucMH6)object_1).Segments.Count; j++)
		{
			if (((vl0GhEJHuPy8BPOucMH6)object_1).Segments[j].pWjJHMeeawD)
			{
				vl0GhEJHuPy8BPOucMH7.Segments.Add(((vl0GhEJHuPy8BPOucMH6)object_1).Segments[j]);
			}
		}
		if (vl0GhEJHuPy8BPOucMH7.Segments.Count != 0)
		{
			cEIehzBjn3g(bridgeDocumentContext_0, vl0GhEJHuPy8BPOucMH7);
			return vl0GhEJHuPy8BPOucMH7;
		}
		return null;
	}

	private static void VLDehtk5PmG(object object_1)
	{
		double num = double.MaxValue;
		double num2 = double.MinValue;
		K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE = ((vl0GhEJHuPy8BPOucMH6)object_1).Segments[0];
		for (int i = 0; i < ((vl0GhEJHuPy8BPOucMH6)object_1).Segments.Count; i++)
		{
			K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE2 = ((vl0GhEJHuPy8BPOucMH6)object_1).Segments[i];
			if (!(k5yoD2Jst3Cc8EwJvcfE2.LengthMm <= k5yoD2Jst3Cc8EwJvcfE.LengthMm))
			{
				k5yoD2Jst3Cc8EwJvcfE = k5yoD2Jst3Cc8EwJvcfE2;
			}
			double num3 = akUewJwx4FN((BDK6ERJspGVd4Pp3gOMs)object_1, k5yoD2Jst3Cc8EwJvcfE2.A);
			double num4 = akUewJwx4FN((BDK6ERJspGVd4Pp3gOMs)object_1, k5yoD2Jst3Cc8EwJvcfE2.B);
			if (!(num3 >= num))
			{
				num = num3;
			}
			if (!(num4 >= num))
			{
				num = num4;
			}
			if (!(num3 <= num2))
			{
				num2 = num3;
			}
			if (!(num4 <= num2))
			{
				num2 = num4;
			}
		}
		((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp = num;
		((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU = num2;
		((vl0GhEJHuPy8BPOucMH6)object_1).bmbJH4aTGnd = k5yoD2Jst3Cc8EwJvcfE.WidthMm;
		((vl0GhEJHuPy8BPOucMH6)object_1).MTgJHo68koF = k5yoD2Jst3Cc8EwJvcfE.HeightMm;
		((vl0GhEJHuPy8BPOucMH6)object_1).xK7JHk29Stt = k5yoD2Jst3Cc8EwJvcfE.LCsJHerAIZN;
	}

	private static void cEIehzBjn3g(BridgeDocumentContext bridgeDocumentContext_0, vl0GhEJHuPy8BPOucMH6 vl0GhEJHuPy8BPOucMH6_0)
	{
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		for (int i = 0; i < vl0GhEJHuPy8BPOucMH6_0.Segments.Count; i++)
		{
			K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE = vl0GhEJHuPy8BPOucMH6_0.Segments[i];
			double num4 = ((k5yoD2Jst3Cc8EwJvcfE.UX * vl0GhEJHuPy8BPOucMH6_0.UX + k5yoD2Jst3Cc8EwJvcfE.UY * vl0GhEJHuPy8BPOucMH6_0.UY < 0.0) ? (-1.0) : 1.0);
			num += num4 * k5yoD2Jst3Cc8EwJvcfE.UX * k5yoD2Jst3Cc8EwJvcfE.LengthMm;
			num2 += num4 * k5yoD2Jst3Cc8EwJvcfE.UY * k5yoD2Jst3Cc8EwJvcfE.LengthMm;
			num3 += k5yoD2Jst3Cc8EwJvcfE.LengthMm;
		}
		double num5 = Math.Sqrt(num * num + num2 * num2);
		if (!(num5 <= 1E-06))
		{
			vl0GhEJHuPy8BPOucMH6_0.UX = num / num5;
			vl0GhEJHuPy8BPOucMH6_0.UY = num2 / num5;
		}
		if (!(vl0GhEJHuPy8BPOucMH6_0.UX >= -0.0001) || (Math.Abs(vl0GhEJHuPy8BPOucMH6_0.UX) <= 0.0001 && vl0GhEJHuPy8BPOucMH6_0.UY < 0.0))
		{
			vl0GhEJHuPy8BPOucMH6_0.UX = 0.0 - vl0GhEJHuPy8BPOucMH6_0.UX;
			vl0GhEJHuPy8BPOucMH6_0.UY = 0.0 - vl0GhEJHuPy8BPOucMH6_0.UY;
		}
		vl0GhEJHuPy8BPOucMH6_0.J2fJHOdb7lH = 0.0 - vl0GhEJHuPy8BPOucMH6_0.UY;
		vl0GhEJHuPy8BPOucMH6_0.zfQJHqBnrm5 = vl0GhEJHuPy8BPOucMH6_0.UX;
		double num6 = 0.0;
		for (int j = 0; j < vl0GhEJHuPy8BPOucMH6_0.Segments.Count; j++)
		{
			K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE2 = vl0GhEJHuPy8BPOucMH6_0.Segments[j];
			double num7 = 0.5 * (k5yoD2Jst3Cc8EwJvcfE2.A.X + k5yoD2Jst3Cc8EwJvcfE2.B.X);
			double num8 = 0.5 * (k5yoD2Jst3Cc8EwJvcfE2.A.Y + k5yoD2Jst3Cc8EwJvcfE2.B.Y);
			double num9 = (num7 - vl0GhEJHuPy8BPOucMH6_0.BT9JH7ZRNgD.X) * vl0GhEJHuPy8BPOucMH6_0.J2fJHOdb7lH + (num8 - vl0GhEJHuPy8BPOucMH6_0.BT9JH7ZRNgD.Y) * vl0GhEJHuPy8BPOucMH6_0.zfQJHqBnrm5;
			num6 += num9 * k5yoD2Jst3Cc8EwJvcfE2.LengthMm;
		}
		if (num3 > 0.001)
		{
			double num10 = num6 / num3;
			vl0GhEJHuPy8BPOucMH6_0.BT9JH7ZRNgD = new BDK6ERJspGVd4Pp3gOMs(vl0GhEJHuPy8BPOucMH6_0.BT9JH7ZRNgD.X + vl0GhEJHuPy8BPOucMH6_0.J2fJHOdb7lH * num10, vl0GhEJHuPy8BPOucMH6_0.BT9JH7ZRNgD.Y + vl0GhEJHuPy8BPOucMH6_0.zfQJHqBnrm5 * num10);
		}
		VLDehtk5PmG(vl0GhEJHuPy8BPOucMH6_0);
		double fv3JHKCNWAp = vl0GhEJHuPy8BPOucMH6_0.Fv3JHKCNWAp;
		vl0GhEJHuPy8BPOucMH6_0.BT9JH7ZRNgD = new BDK6ERJspGVd4Pp3gOMs(vl0GhEJHuPy8BPOucMH6_0.BT9JH7ZRNgD.X + vl0GhEJHuPy8BPOucMH6_0.UX * fv3JHKCNWAp, vl0GhEJHuPy8BPOucMH6_0.BT9JH7ZRNgD.Y + vl0GhEJHuPy8BPOucMH6_0.UY * fv3JHKCNWAp);
		vl0GhEJHuPy8BPOucMH6_0.fbLJHENuDDU -= fv3JHKCNWAp;
		vl0GhEJHuPy8BPOucMH6_0.Fv3JHKCNWAp = 0.0;
		vl0GhEJHuPy8BPOucMH6_0.Segments.Sort((K5yoD2Jst3Cc8EwJvcfE a, K5yoD2Jst3Cc8EwJvcfE b) => akUewJwx4FN((BDK6ERJspGVd4Pp3gOMs)(object)vl0GhEJHuPy8BPOucMH6_0, a.A).CompareTo(akUewJwx4FN((BDK6ERJspGVd4Pp3gOMs)(object)vl0GhEJHuPy8BPOucMH6_0, b.A)));
		double num11 = double.MaxValue;
		double num12 = double.MinValue;
		for (int num13 = 0; num13 < vl0GhEJHuPy8BPOucMH6_0.Segments.Count; num13++)
		{
			if (!(vl0GhEJHuPy8BPOucMH6_0.Segments[num13].gHiJHlROUnD >= num11))
			{
				num11 = vl0GhEJHuPy8BPOucMH6_0.Segments[num13].gHiJHlROUnD;
			}
			if (!(vl0GhEJHuPy8BPOucMH6_0.Segments[num13].LCsJHerAIZN <= num12))
			{
				num12 = vl0GhEJHuPy8BPOucMH6_0.Segments[num13].LCsJHerAIZN;
			}
		}
		vl0GhEJHuPy8BPOucMH6_0.KJWJHAbEKWB = num11;
		vl0GhEJHuPy8BPOucMH6_0.MWZJHFhE4E0 = num12;
		double x = bridgeDocumentContext_0.OriginInternal.X + BridgeDocumentContext.A9CeGB6unEF(vl0GhEJHuPy8BPOucMH6_0.BT9JH7ZRNgD.X);
		double y = bridgeDocumentContext_0.OriginInternal.Y + BridgeDocumentContext.A9CeGB6unEF(vl0GhEJHuPy8BPOucMH6_0.BT9JH7ZRNgD.Y);
		double z = bridgeDocumentContext_0.OriginInternal.Z + BridgeDocumentContext.A9CeGB6unEF(vl0GhEJHuPy8BPOucMH6_0.xK7JHk29Stt);
		vl0GhEJHuPy8BPOucMH6_0.WiLJHgoRefD = new XYZ(x, y, z);
		vl0GhEJHuPy8BPOucMH6_0.tMRJHaM71HA = new XYZ(vl0GhEJHuPy8BPOucMH6_0.UX, vl0GhEJHuPy8BPOucMH6_0.UY, 0.0);
		vl0GhEJHuPy8BPOucMH6_0.Mark = jakewHCOI1H((List<K5yoD2Jst3Cc8EwJvcfE>)(object)vl0GhEJHuPy8BPOucMH6_0);
	}

	private static double e9VewVp6mB9(BDK6ERJspGVd4Pp3gOMs bdk6ERJspGVd4Pp3gOMs_0, double double_1, List<YKIENVJHxCIk1jaKsxJ0> list_0)
	{
		double num = ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.X + ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UX * double_1;
		double num2 = ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.Y + ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UY * double_1;
		double num3 = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			YKIENVJHxCIk1jaKsxJ0 yKIENVJHxCIk1jaKsxJ = list_0[i];
			if (yKIENVJHxCIk1jaKsxJ.Fd0JHPmt5Zi >= ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).xK7JHk29Stt - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).MTgJHo68koF - 250.0 && !(yKIENVJHxCIk1jaKsxJ.dG3JHZjGAC5 > ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).xK7JHk29Stt + 250.0) && !(num < yKIENVJHxCIk1jaKsxJ.jNRJHNN2HgB - 300.0) && !(num > yKIENVJHxCIk1jaKsxJ.JA5JHcytlvD + 300.0) && !(num2 < yKIENVJHxCIk1jaKsxJ.kRKJHTsAleO - 300.0) && !(num2 > yKIENVJHxCIk1jaKsxJ.HtHJH3Gxkll + 300.0) && giSewsmH9WA(yKIENVJHxCIk1jaKsxJ, bdk6ERJspGVd4Pp3gOMs_0, out var double_2, out var double_3) && double_1 >= double_2 - 300.0 && double_1 <= double_3 + 300.0)
			{
				double num4 = double_3 - double_2;
				if (num4 > num3)
				{
					num3 = num4;
				}
			}
		}
		return num3;
	}

	private static bool sxiewntoA8V(BDK6ERJspGVd4Pp3gOMs bdk6ERJspGVd4Pp3gOMs_0, List<YKIENVJHxCIk1jaKsxJ0> list_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			YKIENVJHxCIk1jaKsxJ0 yKIENVJHxCIk1jaKsxJ = list_0[i];
			if (yKIENVJHxCIk1jaKsxJ.Fd0JHPmt5Zi >= ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).KJWJHAbEKWB - 200.0 && !(yKIENVJHxCIk1jaKsxJ.dG3JHZjGAC5 > ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).MWZJHFhE4E0 + 200.0) && giSewsmH9WA(yKIENVJHxCIk1jaKsxJ, bdk6ERJspGVd4Pp3gOMs_0, out var _, out var _))
			{
				return true;
			}
		}
		return false;
	}

	private static bool giSewsmH9WA(object object_1, BDK6ERJspGVd4Pp3gOMs bdk6ERJspGVd4Pp3gOMs_0, out double double_1, out double double_2)
	{
		double_1 = 0.0;
		double_2 = 0.0;
		double num = 0.5 * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).bmbJH4aTGnd + 120.0;
		List<BDK6ERJspGVd4Pp3gOMs> list = new List<BDK6ERJspGVd4Pp3gOMs>(((YKIENVJHxCIk1jaKsxJ0)object_1).IupJHjEpeLO.Count);
		for (int i = 0; i < ((YKIENVJHxCIk1jaKsxJ0)object_1).IupJHjEpeLO.Count; i++)
		{
			BDK6ERJspGVd4Pp3gOMs bDK6ERJspGVd4Pp3gOMs = ((YKIENVJHxCIk1jaKsxJ0)object_1).IupJHjEpeLO[i];
			double double_3 = (bDK6ERJspGVd4Pp3gOMs.X - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.X) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UX + (bDK6ERJspGVd4Pp3gOMs.Y - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.Y) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UY;
			double double_4 = (bDK6ERJspGVd4Pp3gOMs.X - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.X) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).J2fJHOdb7lH + (bDK6ERJspGVd4Pp3gOMs.Y - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.Y) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).zfQJHqBnrm5;
			list.Add(new BDK6ERJspGVd4Pp3gOMs(double_3, double_4));
		}
		List<BDK6ERJspGVd4Pp3gOMs> list2 = UOoewbOA0FV(list, 0.0 - num, num);
		if (list2.Count != 0)
		{
			double num2 = double.MaxValue;
			double num3 = double.MinValue;
			for (int j = 0; j < list2.Count; j++)
			{
				if (!(list2[j].X >= num2))
				{
					num2 = list2[j].X;
				}
				if (!(list2[j].X <= num3))
				{
					num3 = list2[j].X;
				}
			}
			if (num3 < ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).Fv3JHKCNWAp - 450.0 || num2 > ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).fbLJHENuDDU + 450.0)
			{
				return false;
			}
			double num4 = num3 - num2;
			if (num4 >= 80.0)
			{
				double num5 = ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).fbLJHENuDDU - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).Fv3JHKCNWAp;
				if (!(((YKIENVJHxCIk1jaKsxJ0)object_1).Kind == "Wall") || num4 <= 3500.0 || !(num4 > 0.75 * num5))
				{
					double_1 = num2;
					double_2 = num3;
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static string jakewHCOI1H(List<K5yoD2Jst3Cc8EwJvcfE> list_0)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < ((vl0GhEJHuPy8BPOucMH6)(object)list_0).Segments.Count; i++)
		{
			string wUmJHs3Flmh = ((vl0GhEJHuPy8BPOucMH6)(object)list_0).Segments[i].WUmJHs3Flmh;
			if (!string.IsNullOrWhiteSpace(wUmJHs3Flmh) && !list.Contains(wUmJHs3Flmh, StringComparer.OrdinalIgnoreCase))
			{
				list.Add(wUmJHs3Flmh);
			}
		}
		if (list.Count == 0)
		{
			return string.Empty;
		}
		if (list.Count != 1)
		{
			string text = list[0];
			int num = text.LastIndexOf('-');
			if (num > 0)
			{
				string text2 = text.Substring(0, num).Trim();
				bool flag = text2.Length > 0;
				for (int j = 1; j < list.Count; j++)
				{
					if (!list[j].StartsWith(text2 + "-", StringComparison.OrdinalIgnoreCase))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					return text2;
				}
			}
			return text;
		}
		return list[0];
	}

	private static Dictionary<string, object> oxMewUkiXsc(BridgeDocumentContext bridgeDocumentContext_0, BridgeExportOptions bridgeExportOptions_0, object object_1, List<vl0GhEJHuPy8BPOucMH6> list_0, List<K5yoD2Jst3Cc8EwJvcfE> list_1, List<YKIENVJHxCIk1jaKsxJ0> list_2, List<LHnEP3JHRoIATMSfNhfE> list_3, List<nyanwMJHQOYFp6FWtnrM> list_4, object object_2, object object_3, object object_4, HashSet<string> hashSet_0, ref int int_0, List<string> list_5)
	{
		double num = ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU - ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp;
		if (num >= 400.0)
		{
			List<q8gQWfJHdb0HCgIcLNPE> list = new List<q8gQWfJHdb0HCgIcLNPE>();
			for (int i = 0; i < list_2.Count; i++)
			{
				YKIENVJHxCIk1jaKsxJ0 yKIENVJHxCIk1jaKsxJ = list_2[i];
				if (yKIENVJHxCIk1jaKsxJ.Fd0JHPmt5Zi >= ((vl0GhEJHuPy8BPOucMH6)object_1).KJWJHAbEKWB - 200.0 && !(yKIENVJHxCIk1jaKsxJ.dG3JHZjGAC5 > ((vl0GhEJHuPy8BPOucMH6)object_1).MWZJHFhE4E0 + 200.0) && giSewsmH9WA(yKIENVJHxCIk1jaKsxJ, (BDK6ERJspGVd4Pp3gOMs)object_1, out var double_, out var double_2) && !(double_ > ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU + 160.0) && !(double_2 < ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp - 160.0))
				{
					list.Add(new q8gQWfJHdb0HCgIcLNPE
					{
						vCMJHp7MeAe = double_,
						zCpJHt2Go5q = double_2,
						vdqJHzP1lFu = 0.5 * (double_ + double_2),
						Kind = yKIENVJHxCIk1jaKsxJ.Kind
					});
				}
			}
			list = mvOewRwAt5p(list);
			HashSet<long> hashSet = new HashSet<long>();
			for (int j = 0; j < ((vl0GhEJHuPy8BPOucMH6)object_1).Segments.Count; j++)
			{
				hashSet.Add(((vl0GhEJHuPy8BPOucMH6)object_1).Segments[j].WwWJszFhrOd);
			}
			for (int k = 0; k < list_0.Count; k++)
			{
				vl0GhEJHuPy8BPOucMH6 vl0GhEJHuPy8BPOucMH7 = list_0[k];
				if (vl0GhEJHuPy8BPOucMH7.Id == ((vl0GhEJHuPy8BPOucMH6)object_1).Id || vl0GhEJHuPy8BPOucMH7.MWZJHFhE4E0 < ((vl0GhEJHuPy8BPOucMH6)object_1).KJWJHAbEKWB - 150.0 || vl0GhEJHuPy8BPOucMH7.KJWJHAbEKWB > ((vl0GhEJHuPy8BPOucMH6)object_1).MWZJHFhE4E0 + 150.0)
				{
					continue;
				}
				double num2 = Math.Abs(((vl0GhEJHuPy8BPOucMH6)object_1).UX * vl0GhEJHuPy8BPOucMH7.UY - ((vl0GhEJHuPy8BPOucMH6)object_1).UY * vl0GhEJHuPy8BPOucMH7.UX);
				if (num2 < 0.35 || !aVLewDgm1vW(((vl0GhEJHuPy8BPOucMH6)object_1).BT9JH7ZRNgD, ((vl0GhEJHuPy8BPOucMH6)object_1).UX, ((vl0GhEJHuPy8BPOucMH6)object_1).UY, vl0GhEJHuPy8BPOucMH7.BT9JH7ZRNgD, vl0GhEJHuPy8BPOucMH7.UX, vl0GhEJHuPy8BPOucMH7.UY, out var double_3, out var double_4))
				{
					continue;
				}
				double num3 = 0.5 * vl0GhEJHuPy8BPOucMH7.bmbJH4aTGnd;
				if (double_4 < vl0GhEJHuPy8BPOucMH7.Fv3JHKCNWAp - 120.0 || double_4 > vl0GhEJHuPy8BPOucMH7.fbLJHENuDDU + 120.0 || double_3 < ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp - num3 / num2 - 160.0 || double_3 > ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU + num3 / num2 + 160.0)
				{
					continue;
				}
				bool flag = false;
				for (int l = 0; l < list.Count; l++)
				{
					if (!(double_3 < list[l].vCMJHp7MeAe - 180.0) && double_3 <= list[l].zCpJHt2Go5q + 180.0)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					bool num4 = !(Math.Abs(double_3 - ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp) > num3 / num2 + 220.0) || Math.Abs(double_3 - ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU) <= num3 / num2 + 220.0;
					bool flag2 = vl0GhEJHuPy8BPOucMH7.KJWJHAbEKWB <= ((vl0GhEJHuPy8BPOucMH6)object_1).KJWJHAbEKWB + 35.0;
					bool flag3 = !(double_4 <= vl0GhEJHuPy8BPOucMH7.Fv3JHKCNWAp + 250.0) && double_4 < vl0GhEJHuPy8BPOucMH7.fbLJHENuDDU - 250.0;
					if ((num4 && (flag2 | flag3)) || ((!((vl0GhEJHuPy8BPOucMH6)object_1).MdWJHYI6xNP && vl0GhEJHuPy8BPOucMH7.MdWJHYI6xNP) & flag2) || ((vl0GhEJHuPy8BPOucMH7.MTgJHo68koF >= ((vl0GhEJHuPy8BPOucMH6)object_1).MTgJHo68koF + 50.0) & flag2))
					{
						double num5 = Math.Max(100.0, Math.Round(vl0GhEJHuPy8BPOucMH7.bmbJH4aTGnd / num2 / 5.0) * 5.0);
						list.Add(new q8gQWfJHdb0HCgIcLNPE
						{
							vCMJHp7MeAe = double_3 - 0.5 * num5,
							zCpJHt2Go5q = double_3 + 0.5 * num5,
							vdqJHzP1lFu = double_3,
							Kind = "MainBeam",
							AxisName = vl0GhEJHuPy8BPOucMH7.Mark
						});
					}
				}
			}
			list = mvOewRwAt5p(list);
			if (list.Count != 0)
			{
				if (!(list[0].vCMJHp7MeAe - ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp < 220.0))
				{
					list.Insert(0, new q8gQWfJHdb0HCgIcLNPE
					{
						vCMJHp7MeAe = ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp,
						zCpJHt2Go5q = ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp,
						vdqJHzP1lFu = ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp,
						Kind = "FreeEnd",
						AxisName = "CX"
					});
				}
				q8gQWfJHdb0HCgIcLNPE q8gQWfJHdb0HCgIcLNPE2 = list[list.Count - 1];
				if (!(((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU - q8gQWfJHdb0HCgIcLNPE2.zCpJHt2Go5q < 220.0))
				{
					list.Add(new q8gQWfJHdb0HCgIcLNPE
					{
						vCMJHp7MeAe = ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU,
						zCpJHt2Go5q = ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU,
						vdqJHzP1lFu = ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU,
						Kind = "FreeEnd",
						AxisName = "CX"
					});
				}
				if (list.Count == 1)
				{
					q8gQWfJHdb0HCgIcLNPE q8gQWfJHdb0HCgIcLNPE3 = list[0];
					double num6 = ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU - q8gQWfJHdb0HCgIcLNPE3.zCpJHt2Go5q;
					double num7 = q8gQWfJHdb0HCgIcLNPE3.vCMJHp7MeAe - ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp;
					if (num6 < 200.0 || !(num6 >= num7))
					{
						if (num7 < 200.0)
						{
							list_5.Add("Bo qua doan dam " + (((vl0GhEJHuPy8BPOucMH6)object_1).Mark ?? string.Empty) + " vi nhip thong thuy < 200 mm.");
							return null;
						}
						list.Insert(0, new q8gQWfJHdb0HCgIcLNPE
						{
							vCMJHp7MeAe = ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp,
							zCpJHt2Go5q = ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp,
							vdqJHzP1lFu = ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp,
							Kind = "FreeEnd",
							AxisName = "CX"
						});
					}
					else
					{
						list.Add(new q8gQWfJHdb0HCgIcLNPE
						{
							vCMJHp7MeAe = ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU,
							zCpJHt2Go5q = ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU,
							vdqJHzP1lFu = ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU,
							Kind = "FreeEnd",
							AxisName = "CX"
						});
					}
				}
			}
			else
			{
				if (!(num >= 600.0))
				{
					list_5.Add("Bo qua dam ngan chua co goi do (" + Math.Round(num).ToString((IFormatProvider?)ikuewSjOdLt) + " mm).");
					return null;
				}
				double num8 = Math.Min(300.0, Math.Max(200.0, Math.Floor(num * 0.15 / 10.0) * 10.0));
				list.Add(new q8gQWfJHdb0HCgIcLNPE
				{
					vCMJHp7MeAe = ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp,
					zCpJHt2Go5q = ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp + num8,
					vdqJHzP1lFu = ((vl0GhEJHuPy8BPOucMH6)object_1).Fv3JHKCNWAp + 0.5 * num8,
					Kind = "Column"
				});
				list.Add(new q8gQWfJHdb0HCgIcLNPE
				{
					vCMJHp7MeAe = ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU - num8,
					zCpJHt2Go5q = ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU,
					vdqJHzP1lFu = ((vl0GhEJHuPy8BPOucMH6)object_1).fbLJHENuDDU - 0.5 * num8,
					Kind = "Column"
				});
			}
			List<q8gQWfJHdb0HCgIcLNPE> list2 = new List<q8gQWfJHdb0HCgIcLNPE> { list[0] };
			for (int m = 1; m < list.Count; m++)
			{
				q8gQWfJHdb0HCgIcLNPE q8gQWfJHdb0HCgIcLNPE4 = list2[list2.Count - 1];
				q8gQWfJHdb0HCgIcLNPE q8gQWfJHdb0HCgIcLNPE5 = list[m];
				double num9 = ((!(q8gQWfJHdb0HCgIcLNPE4.Kind == "FreeEnd") && !(q8gQWfJHdb0HCgIcLNPE5.Kind == "FreeEnd")) ? 300.0 : 200.0);
				if (q8gQWfJHdb0HCgIcLNPE5.vCMJHp7MeAe - q8gQWfJHdb0HCgIcLNPE4.zCpJHt2Go5q >= num9)
				{
					list2.Add(q8gQWfJHdb0HCgIcLNPE5);
				}
				else if (!(q8gQWfJHdb0HCgIcLNPE4.Kind == "FreeEnd"))
				{
					if (!(q8gQWfJHdb0HCgIcLNPE5.Kind == "FreeEnd"))
					{
						q8gQWfJHdb0HCgIcLNPE4.vCMJHp7MeAe = Math.Min(q8gQWfJHdb0HCgIcLNPE4.vCMJHp7MeAe, q8gQWfJHdb0HCgIcLNPE5.vCMJHp7MeAe);
						q8gQWfJHdb0HCgIcLNPE4.zCpJHt2Go5q = Math.Max(q8gQWfJHdb0HCgIcLNPE4.zCpJHt2Go5q, q8gQWfJHdb0HCgIcLNPE5.zCpJHt2Go5q);
						q8gQWfJHdb0HCgIcLNPE4.vdqJHzP1lFu = 0.5 * (q8gQWfJHdb0HCgIcLNPE4.vCMJHp7MeAe + q8gQWfJHdb0HCgIcLNPE4.zCpJHt2Go5q);
						if (q8gQWfJHdb0HCgIcLNPE4.Kind == "MainBeam" && q8gQWfJHdb0HCgIcLNPE5.Kind != "MainBeam")
						{
							q8gQWfJHdb0HCgIcLNPE4.Kind = q8gQWfJHdb0HCgIcLNPE5.Kind;
						}
						list_5.Add("Gop 2 goi sat nhau tren dam " + (((vl0GhEJHuPy8BPOucMH6)object_1).Mark ?? string.Empty) + " do khoang thong thuy < 300 mm.");
					}
				}
				else
				{
					list2[list2.Count - 1] = q8gQWfJHdb0HCgIcLNPE5;
				}
			}
			for (int num10 = list2.Count - 2; num10 >= 1; num10--)
			{
				if (list2[num10].Kind == "FreeEnd")
				{
					list2.RemoveAt(num10);
				}
			}
			int num11 = 0;
			for (int n = 0; n < list2.Count; n++)
			{
				if (list2[n].Kind != "FreeEnd")
				{
					num11++;
				}
			}
			if (list2.Count < 2 || num11 == 0)
			{
				list_5.Add("Bo qua dam " + (((vl0GhEJHuPy8BPOucMH6)object_1).Mark ?? string.Empty) + " vi khong du goi do hop le.");
				return null;
			}
			for (int num12 = 0; num12 < list2.Count; num12++)
			{
				q8gQWfJHdb0HCgIcLNPE q8gQWfJHdb0HCgIcLNPE6 = list2[num12];
				double num13 = 0.5 * (q8gQWfJHdb0HCgIcLNPE6.vCMJHp7MeAe + q8gQWfJHdb0HCgIcLNPE6.zCpJHt2Go5q);
				XYZ xyz_ = ((vl0GhEJHuPy8BPOucMH6)object_1).WiLJHgoRefD + ((vl0GhEJHuPy8BPOucMH6)object_1).tMRJHaM71HA * BridgeDocumentContext.A9CeGB6unEF(num13);
				string text = bridgeDocumentContext_0.IG5eG0J5Eln(xyz_, ((vl0GhEJHuPy8BPOucMH6)object_1).tMRJHaM71HA, out var double_5);
				double num14 = Math.Max(0.0, q8gQWfJHdb0HCgIcLNPE6.zCpJHt2Go5q - q8gQWfJHdb0HCgIcLNPE6.vCMJHp7MeAe);
				if (!(q8gQWfJHdb0HCgIcLNPE6.Kind == "FreeEnd"))
				{
					double num15 = ((!(q8gQWfJHdb0HCgIcLNPE6.Kind == "MainBeam")) ? Math.Max(600.0, num14 + 150.0) : (0.5 * num14 + 50.0));
					if (string.IsNullOrWhiteSpace(text) || !(Math.Abs(double_5) <= num15))
					{
						if (string.IsNullOrWhiteSpace(q8gQWfJHdb0HCgIcLNPE6.AxisName))
						{
							q8gQWfJHdb0HCgIcLNPE6.AxisName = (num12 + 1).ToString((IFormatProvider?)ikuewSjOdLt);
						}
						continue;
					}
					double num16 = num13 - double_5;
					double num17 = ((num12 <= 0) ? double.MinValue : (list2[num12 - 1].vdqJHzP1lFu + 150.0));
					double num18 = ((num12 + 1 >= list2.Count) ? double.MaxValue : (list2[num12 + 1].zCpJHt2Go5q - 100.0));
					if (num16 <= num17 || !(num16 < num18))
					{
						if (string.IsNullOrWhiteSpace(q8gQWfJHdb0HCgIcLNPE6.AxisName))
						{
							q8gQWfJHdb0HCgIcLNPE6.AxisName = text;
						}
					}
					else
					{
						q8gQWfJHdb0HCgIcLNPE6.AxisName = text;
						q8gQWfJHdb0HCgIcLNPE6.vdqJHzP1lFu = num16;
					}
				}
				else
				{
					q8gQWfJHdb0HCgIcLNPE6.AxisName = ((!string.IsNullOrWhiteSpace(text) && !(Math.Abs(double_5) > 200.0)) ? text : "CX");
					q8gQWfJHdb0HCgIcLNPE6.vCMJHp7MeAe = q8gQWfJHdb0HCgIcLNPE6.vdqJHzP1lFu;
					q8gQWfJHdb0HCgIcLNPE6.zCpJHt2Go5q = q8gQWfJHdb0HCgIcLNPE6.vdqJHzP1lFu;
				}
			}
			string text2 = cCLewXd0Uio(string.IsNullOrWhiteSpace(((vl0GhEJHuPy8BPOucMH6)object_1).Mark) ? ("D" + int_0++.ToString((IFormatProvider?)ikuewSjOdLt)) : ((vl0GhEJHuPy8BPOucMH6)object_1).Mark, hashSet_0);
			List<string> list3 = new List<string>(((vl0GhEJHuPy8BPOucMH6)object_1).Segments.Count);
			for (int num19 = 0; num19 < ((vl0GhEJHuPy8BPOucMH6)object_1).Segments.Count; num19++)
			{
				list3.Add(((vl0GhEJHuPy8BPOucMH6)object_1).Segments[num19].BvHJHVD1EOW);
			}
			list3.Sort(StringComparer.Ordinal);
			Guid guid = BridgeDocumentContext.j6QeG6XvvT7("BEAM:" + bridgeDocumentContext_0.DocumentKey + ":" + string.Join("|", list3));
			double num20 = giFewyOdxkV(Math.Round(((vl0GhEJHuPy8BPOucMH6)object_1).bmbJH4aTGnd, 1), 100.0, 2500.0);
			double num21 = giFewyOdxkV(Math.Round(((vl0GhEJHuPy8BPOucMH6)object_1).MTgJHo68koF, 1), 150.0, 3500.0);
			double num22 = Math.Round(((vl0GhEJHuPy8BPOucMH6)object_1).xK7JHk29Stt, 1);
			vARewxPEu5R(num20, num21, out var string_, out var string_2, out var string_3, out var int_1);
			List<iqCKKtJUV55L08j5mx3J> list4 = null;
			if (bridgeExportOptions_0.RebarMode == BridgeRebarSourceMode.PreferRevit3DRebar)
			{
				list4 = dEdewjtH23L(bridgeDocumentContext_0, (List<K5yoD2Jst3Cc8EwJvcfE>)object_1);
				tbZewcbQGNR(list4, object_1, list2[0].vCMJHp7MeAe, list2[list2.Count - 1].zCpJHt2Go5q, num21, ref string_, ref string_2, ref string_3, ref int_1);
			}
			List<object> list5 = new List<object>(list2.Count);
			for (int num23 = 0; num23 < list2.Count; num23++)
			{
				q8gQWfJHdb0HCgIcLNPE q8gQWfJHdb0HCgIcLNPE7 = list2[num23];
				if (!(q8gQWfJHdb0HCgIcLNPE7.Kind == "FreeEnd"))
				{
					double num24 = Math.Max(80.0, Math.Round(q8gQWfJHdb0HCgIcLNPE7.zCpJHt2Go5q - q8gQWfJHdb0HCgIcLNPE7.vCMJHp7MeAe, 1));
					double num25 = Math.Round(q8gQWfJHdb0HCgIcLNPE7.vdqJHzP1lFu - q8gQWfJHdb0HCgIcLNPE7.vCMJHp7MeAe, 1);
					if (!(Math.Abs(num25) >= 1.5))
					{
						num25 = 0.0;
					}
					if (!(Math.Abs(num24 - num25) >= 1.5))
					{
						num25 = num24;
					}
					double num26 = Math.Round(num24 - num25, 1);
					bool flag4 = Math.Abs(num25 - num26) <= 2.0;
					list5.Add(new Dictionary<string, object>
					{
						["axis"] = (string.IsNullOrWhiteSpace(q8gQWfJHdb0HCgIcLNPE7.AxisName) ? (num23 + 1).ToString((IFormatProvider?)ikuewSjOdLt) : q8gQWfJHdb0HCgIcLNPE7.AxisName),
						["width"] = num24,
						["kind"] = q8gQWfJHdb0HCgIcLNPE7.Kind,
						["widthLeft"] = ((!flag4) ? ((object)num25) : null),
						["widthRight"] = ((!flag4) ? ((object)num26) : null),
						["anchor"] = "Auto"
					});
				}
				else
				{
					list5.Add(new Dictionary<string, object>
					{
						["axis"] = q8gQWfJHdb0HCgIcLNPE7.AxisName ?? "CX",
						["width"] = 0.0,
						["kind"] = "FreeEnd",
						["widthLeft"] = 0.0,
						["widthRight"] = 0.0,
						["anchor"] = "Auto"
					});
				}
			}
			List<object> list6 = new List<object>(list2.Count - 1);
			List<double> list7 = new List<double>();
			double num27 = 0.0;
			for (int num28 = 0; num28 < list2.Count - 1; num28++)
			{
				q8gQWfJHdb0HCgIcLNPE q8gQWfJHdb0HCgIcLNPE8 = list2[num28];
				q8gQWfJHdb0HCgIcLNPE q8gQWfJHdb0HCgIcLNPE9 = list2[num28 + 1];
				double num29 = Math.Round(q8gQWfJHdb0HCgIcLNPE9.vdqJHzP1lFu - q8gQWfJHdb0HCgIcLNPE8.vdqJHzP1lFu, 1);
				double num30 = 0.0;
				if (q8gQWfJHdb0HCgIcLNPE8.Kind != "FreeEnd")
				{
					double num31 = Math.Max(80.0, Math.Round(q8gQWfJHdb0HCgIcLNPE8.zCpJHt2Go5q - q8gQWfJHdb0HCgIcLNPE8.vCMJHp7MeAe, 1));
					double num32 = Math.Round(q8gQWfJHdb0HCgIcLNPE8.vdqJHzP1lFu - q8gQWfJHdb0HCgIcLNPE8.vCMJHp7MeAe, 1);
					if (!(Math.Abs(num32) >= 1.5))
					{
						num32 = 0.0;
					}
					if (!(Math.Abs(num31 - num32) >= 1.5))
					{
						num32 = num31;
					}
					num30 = Math.Round(num31 - num32, 1);
				}
				double num33 = 0.0;
				if (q8gQWfJHdb0HCgIcLNPE9.Kind != "FreeEnd")
				{
					double num34 = Math.Max(80.0, Math.Round(q8gQWfJHdb0HCgIcLNPE9.zCpJHt2Go5q - q8gQWfJHdb0HCgIcLNPE9.vCMJHp7MeAe, 1));
					double num35 = Math.Round(q8gQWfJHdb0HCgIcLNPE9.vdqJHzP1lFu - q8gQWfJHdb0HCgIcLNPE9.vCMJHp7MeAe, 1);
					if (!(Math.Abs(num35) >= 1.5))
					{
						num35 = 0.0;
					}
					if (!(Math.Abs(num34 - num35) >= 1.5))
					{
						num35 = num34;
					}
					num33 = num35;
				}
				double num36 = num29 - num30 - num33;
				bool bool_;
				double num37 = ((!(bool_ = (num28 == 0 && q8gQWfJHdb0HCgIcLNPE8.Kind == "FreeEnd") || (num28 == list2.Count - 2 && q8gQWfJHdb0HCgIcLNPE9.Kind == "FreeEnd"))) ? 300.0 : 200.0);
				if (!(num29 > 0.0) || !(num36 >= num37))
				{
					list_5.Add("Bo qua dam " + text2 + " do nhip " + (num28 + 1).ToString((IFormatProvider?)ikuewSjOdLt) + " thong thuy " + Math.Round(num36).ToString((IFormatProvider?)ikuewSjOdLt) + " mm < " + num37.ToString((IFormatProvider?)ikuewSjOdLt) + " mm.");
					return null;
				}
				K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE = Q5aewLL5shO((List<K5yoD2Jst3Cc8EwJvcfE>)object_1, q8gQWfJHdb0HCgIcLNPE8.zCpJHt2Go5q, q8gQWfJHdb0HCgIcLNPE9.vCMJHp7MeAe) ?? Q5aewLL5shO((List<K5yoD2Jst3Cc8EwJvcfE>)object_1, q8gQWfJHdb0HCgIcLNPE8.vdqJHzP1lFu, q8gQWfJHdb0HCgIcLNPE9.vdqJHzP1lFu);
				double num38 = ((k5yoD2Jst3Cc8EwJvcfE == null) ? num20 : giFewyOdxkV(Math.Round(k5yoD2Jst3Cc8EwJvcfE.WidthMm, 1), 100.0, 2500.0));
				double num39 = ((k5yoD2Jst3Cc8EwJvcfE == null) ? num21 : giFewyOdxkV(Math.Round(k5yoD2Jst3Cc8EwJvcfE.HeightMm, 1), 150.0, 3500.0));
				double num40 = k5yoD2Jst3Cc8EwJvcfE?.LCsJHerAIZN ?? num22;
				double num41 = Math.Round(num40 - num22, 1);
				if (!(Math.Abs(num41) >= 3.0))
				{
					num41 = 0.0;
				}
				c4GewCavXcC((BDK6ERJspGVd4Pp3gOMs)object_1, (BDK6ERJspGVd4Pp3gOMs)(object)k5yoD2Jst3Cc8EwJvcfE, num20, num38, out var string_4, out var double_6);
				double double_7 = 0.5 * (q8gQWfJHdb0HCgIcLNPE8.vdqJHzP1lFu + q8gQWfJHdb0HCgIcLNPE9.vdqJHzP1lFu);
				nQpewivE2ft((BDK6ERJspGVd4Pp3gOMs)object_1, double_7, num38, num39, num40, list_3, out var nullable_, out var double_8, out var nullable_2, out var double_9);
				if (nullable_.HasValue && nullable_.Value > 0.0)
				{
					list7.Add(nullable_.Value);
				}
				if (nullable_2.HasValue && nullable_2.Value > 0.0)
				{
					list7.Add(nullable_2.Value);
				}
				List<object> value = iYUewM8yrnl(bridgeDocumentContext_0, (BDK6ERJspGVd4Pp3gOMs)object_1, list_1, hashSet, list_2, q8gQWfJHdb0HCgIcLNPE8, q8gQWfJHdb0HCgIcLNPE9, num30, num33, num38, num39, num40);
				List<object> value2 = Lrjew9jH05u(bridgeDocumentContext_0, (List<K5yoD2Jst3Cc8EwJvcfE>)object_1, q8gQWfJHdb0HCgIcLNPE8, q8gQWfJHdb0HCgIcLNPE9, num30, num33, num38, num39, num40, list_4);
				YnCewmlGZ7e(num38, num39, num29, bool_, q8gQWfJHdb0HCgIcLNPE8.Kind == "FreeEnd", q8gQWfJHdb0HCgIcLNPE9.Kind == "FreeEnd", out var string_5, out var string_6, out var string_7, out var string_8, out var int_2);
				if (list4 != null && list4.Count > 0)
				{
					x9NewTInEkv(list4, q8gQWfJHdb0HCgIcLNPE8.vdqJHzP1lFu, q8gQWfJHdb0HCgIcLNPE9.vdqJHzP1lFu, num30, num33, num40, num39, ref string_5, ref string_6, ref string_7, ref string_8, ref int_2);
				}
				list6.Add(new Dictionary<string, object>
				{
					["length"] = num29,
					["topAddLeft"] = string_5,
					["topAddRight"] = string_6,
					["bottomAdd"] = string_7,
					["stirrups"] = string_8,
					["topAddLeftLength"] = null,
					["topAddRightLength"] = null,
					["bottomAddCutLeft"] = null,
					["bottomAddCutRight"] = null,
					["stirrupEndZoneLength"] = null,
					["b"] = ((Math.Abs(num38 - num20) <= 2.0) ? null : ((object)num38)),
					["h"] = ((Math.Abs(num39 - num21) <= 2.0) ? null : ((object)num39)),
					["topOffset"] = num41,
					["align"] = string_4,
					["axisOffsetY"] = double_6,
					["slabLeftThickness"] = ((!nullable_.HasValue) ? null : ((object)nullable_.Value)),
					["slabLeftDrop"] = double_8,
					["slabRightThickness"] = ((!nullable_2.HasValue) ? null : ((object)nullable_2.Value)),
					["slabRightDrop"] = double_9,
					["topMainOverride"] = null,
					["bottomMainOverride"] = null,
					["bridgeTopAdd"] = false,
					["sideBarsOverride"] = null,
					["sideBarsAreTorsion"] = false,
					["stirrupLegs"] = (double)int_2,
					["stirrupKind"] = "Closed135",
					["multiLegMode"] = "AutoNested",
					["enableSideCrossTies"] = null,
					["stirrupLeftZoneLength"] = null,
					["stirrupRightZoneLength"] = null,
					["secondaryBeams"] = value,
					["openings"] = value2,
					["customLinks"] = new List<object>()
				});
				num27 += num29;
			}
			double num42 = ((list7.Count <= 0) ? 0.0 : (from v in list7
				group v by Math.Round(v / 10.0) * 10.0 into g
				orderby g.Count() descending
				select g).First().Key);
			List<object> list8 = new List<object>(((vl0GhEJHuPy8BPOucMH6)object_1).Segments.Count);
			HashSet<long> hashSet2 = new HashSet<long>();
			for (int num43 = 0; num43 < ((vl0GhEJHuPy8BPOucMH6)object_1).Segments.Count; num43++)
			{
				long wwWJszFhrOd = ((vl0GhEJHuPy8BPOucMH6)object_1).Segments[num43].WwWJszFhrOd;
				if (wwWJszFhrOd > 0L && hashSet2.Add(wwWJszFhrOd))
				{
					list8.Add(wwWJszFhrOd);
				}
			}
			return new Dictionary<string, object>
			{
				["id"] = guid.ToString(),
				["mark"] = text2,
				["count"] = 1.0,
				["level"] = ((vl0GhEJHuPy8BPOucMH6)object_1).LevelName ?? string.Empty,
				["b"] = num20,
				["h"] = num21,
				["cover"] = null,
				["concrete"] = object_2,
				["mainSteel"] = object_3,
				["stirrupSteel"] = object_4,
				["topMain"] = string_,
				["bottomMain"] = string_2,
				["sideBars"] = string_3,
				["slabThickness"] = num42,
				["topLevel"] = num22,
				["stepMode"] = "Auto",
				["leftAnchor"] = "Auto",
				["rightAnchor"] = "Auto",
				["defaultStirrupLegs"] = (double)int_1,
				["enableSideCrossTies"] = null,
				["barPlacements"] = new List<object>(),
				["supports"] = list5,
				["spans"] = list6,
				["sourceRevitIds"] = list8
			};
		}
		list_5.Add("Bo qua manh dam suy bien ngan (" + Math.Round(num).ToString((IFormatProvider?)ikuewSjOdLt) + " mm).");
		return null;
	}

	private static K5yoD2Jst3Cc8EwJvcfE Q5aewLL5shO(List<K5yoD2Jst3Cc8EwJvcfE> list_0, double double_1, double double_2)
	{
		K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE = null;
		double num = -1.0;
		for (int i = 0; i < ((vl0GhEJHuPy8BPOucMH6)(object)list_0).Segments.Count; i++)
		{
			K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE2 = ((vl0GhEJHuPy8BPOucMH6)(object)list_0).Segments[i];
			double val = akUewJwx4FN((BDK6ERJspGVd4Pp3gOMs)(object)list_0, k5yoD2Jst3Cc8EwJvcfE2.A);
			double val2 = akUewJwx4FN((BDK6ERJspGVd4Pp3gOMs)(object)list_0, k5yoD2Jst3Cc8EwJvcfE2.B);
			double val3 = Math.Min(val, val2);
			double val4 = Math.Max(val, val2);
			double num2 = Math.Min(double_2, val4) - Math.Max(double_1, val3);
			if (!(num2 <= num))
			{
				num = num2;
				k5yoD2Jst3Cc8EwJvcfE = k5yoD2Jst3Cc8EwJvcfE2;
			}
		}
		K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE3 = k5yoD2Jst3Cc8EwJvcfE;
		if (k5yoD2Jst3Cc8EwJvcfE3 == null)
		{
			if (((vl0GhEJHuPy8BPOucMH6)(object)list_0).Segments.Count <= 0)
			{
				return null;
			}
			k5yoD2Jst3Cc8EwJvcfE3 = ((vl0GhEJHuPy8BPOucMH6)(object)list_0).Segments[0];
		}
		return k5yoD2Jst3Cc8EwJvcfE3;
	}

	private static void c4GewCavXcC(BDK6ERJspGVd4Pp3gOMs bdk6ERJspGVd4Pp3gOMs_0, BDK6ERJspGVd4Pp3gOMs bdk6ERJspGVd4Pp3gOMs_1, double double_1, double double_2, out string string_4, out double double_3)
	{
		string_4 = "Center";
		double_3 = 0.0;
		if (bdk6ERJspGVd4Pp3gOMs_1 == null)
		{
			return;
		}
		double num = 0.5 * (((K5yoD2Jst3Cc8EwJvcfE)(object)bdk6ERJspGVd4Pp3gOMs_1).A.X + ((K5yoD2Jst3Cc8EwJvcfE)(object)bdk6ERJspGVd4Pp3gOMs_1).B.X);
		double num2 = 0.5 * (((K5yoD2Jst3Cc8EwJvcfE)(object)bdk6ERJspGVd4Pp3gOMs_1).A.Y + ((K5yoD2Jst3Cc8EwJvcfE)(object)bdk6ERJspGVd4Pp3gOMs_1).B.Y);
		double num3 = (num - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.X) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).J2fJHOdb7lH + (num2 - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.Y) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).zfQJHqBnrm5;
		if (Math.Abs(num3) < 3.0)
		{
			return;
		}
		if (Math.Abs(double_2 - double_1) > 5.0)
		{
			double num4 = -0.5 * double_1 + 0.5 * double_2;
			double num5 = 0.5 * double_1 - 0.5 * double_2;
			if (Math.Abs(num3 - num4) <= 15.0)
			{
				string_4 = "LeftFlush";
				double_3 = 0.0;
				return;
			}
			if (!(Math.Abs(num3 - num5) > 15.0))
			{
				string_4 = "RightFlush";
				double_3 = 0.0;
				return;
			}
		}
		string_4 = "Center";
		double_3 = Math.Round(num3, 1);
	}

	private static void nQpewivE2ft(BDK6ERJspGVd4Pp3gOMs bdk6ERJspGVd4Pp3gOMs_0, double double_1, double double_2, double double_3, double double_4, List<LHnEP3JHRoIATMSfNhfE> list_0, out double? nullable_0, out double double_5, out double? nullable_1, out double double_6)
	{
		nullable_0 = null;
		double_5 = 0.0;
		nullable_1 = null;
		double_6 = 0.0;
		double num = 0.5 * double_2 + 220.0;
		double num2 = ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.X + ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UX * double_1;
		double num3 = ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.Y + ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UY * double_1;
		BDK6ERJspGVd4Pp3gOMs object_ = new BDK6ERJspGVd4Pp3gOMs(num2 + ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).J2fJHOdb7lH * num, num3 + ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).zfQJHqBnrm5 * num);
		BDK6ERJspGVd4Pp3gOMs object_2 = new BDK6ERJspGVd4Pp3gOMs(num2 - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).J2fJHOdb7lH * num, num3 - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).zfQJHqBnrm5 * num);
		if (!nHlewe4e1j8(object_, double_4, double_3, list_0, out var double_7, out var double_8))
		{
			nullable_0 = 0.0;
			double_5 = 0.0;
		}
		else
		{
			nullable_0 = double_7;
			double_5 = double_8;
		}
		if (!nHlewe4e1j8(object_2, double_4, double_3, list_0, out var double_9, out var double_10))
		{
			nullable_1 = 0.0;
			double_6 = 0.0;
		}
		else
		{
			nullable_1 = double_9;
			double_6 = double_10;
		}
		if (nullable_0 == 0.0 && nullable_1 == 0.0)
		{
			nullable_0 = null;
			nullable_1 = null;
		}
	}

	private static bool nHlewe4e1j8(object object_1, double double_1, double double_2, List<LHnEP3JHRoIATMSfNhfE> list_0, out double double_3, out double double_4)
	{
		double_3 = 0.0;
		double_4 = 0.0;
		LHnEP3JHRoIATMSfNhfE lHnEP3JHRoIATMSfNhfE = null;
		double num = double.MaxValue;
		for (int i = 0; i < list_0.Count; i++)
		{
			LHnEP3JHRoIATMSfNhfE lHnEP3JHRoIATMSfNhfE2 = list_0[i];
			if (((BDK6ERJspGVd4Pp3gOMs)object_1).X >= lHnEP3JHRoIATMSfNhfE2.C4rJHbGAYQd - 20.0 && !(((BDK6ERJspGVd4Pp3gOMs)object_1).X > lHnEP3JHRoIATMSfNhfE2.qXRJHvJVMZO + 20.0) && !(((BDK6ERJspGVd4Pp3gOMs)object_1).Y < lHnEP3JHRoIATMSfNhfE2.JlPJHBsWkAE - 20.0) && !(((BDK6ERJspGVd4Pp3gOMs)object_1).Y > lHnEP3JHRoIATMSfNhfE2.RNVJHGDb2nA + 20.0) && !(lHnEP3JHRoIATMSfNhfE2.eCNJHDslvpN > double_1 + 250.0) && !(lHnEP3JHRoIATMSfNhfE2.eCNJHDslvpN < double_1 - double_2 + 40.0) && mHXewl9tsG9((List<List<BDK6ERJspGVd4Pp3gOMs>>)(object)lHnEP3JHRoIATMSfNhfE2, object_1))
			{
				double num2 = Math.Abs(double_1 - lHnEP3JHRoIATMSfNhfE2.eCNJHDslvpN);
				if (num2 < num)
				{
					num = num2;
					lHnEP3JHRoIATMSfNhfE = lHnEP3JHRoIATMSfNhfE2;
				}
			}
		}
		if (lHnEP3JHRoIATMSfNhfE != null)
		{
			double_3 = giFewyOdxkV(Math.Round(lHnEP3JHRoIATMSfNhfE.ThicknessMm, 0), 50.0, 500.0);
			double num3 = Math.Round(double_1 - lHnEP3JHRoIATMSfNhfE.eCNJHDslvpN, 0);
			double_4 = ((num3 < 5.0) ? 0.0 : num3);
			return true;
		}
		return false;
	}

	private static bool mHXewl9tsG9(List<List<BDK6ERJspGVd4Pp3gOMs>> list_0, object object_1)
	{
		if (((LHnEP3JHRoIATMSfNhfE)(object)list_0).WXGJHhkAX8B.Count == 0)
		{
			if (((BDK6ERJspGVd4Pp3gOMs)object_1).X < ((LHnEP3JHRoIATMSfNhfE)(object)list_0).C4rJHbGAYQd || !(((BDK6ERJspGVd4Pp3gOMs)object_1).X <= ((LHnEP3JHRoIATMSfNhfE)(object)list_0).qXRJHvJVMZO) || !(((BDK6ERJspGVd4Pp3gOMs)object_1).Y >= ((LHnEP3JHRoIATMSfNhfE)(object)list_0).JlPJHBsWkAE))
			{
				return false;
			}
			return ((BDK6ERJspGVd4Pp3gOMs)object_1).Y <= ((LHnEP3JHRoIATMSfNhfE)(object)list_0).RNVJHGDb2nA;
		}
		bool flag = false;
		for (int i = 0; i < ((LHnEP3JHRoIATMSfNhfE)(object)list_0).WXGJHhkAX8B.Count; i++)
		{
			if (Gj8ewhPU5uH(object_1, ((LHnEP3JHRoIATMSfNhfE)(object)list_0).WXGJHhkAX8B[i]))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		int num = 0;
		while (true)
		{
			if (num < ((LHnEP3JHRoIATMSfNhfE)(object)list_0).XaWJHwpOFRU.Count)
			{
				if (Gj8ewhPU5uH(object_1, ((LHnEP3JHRoIATMSfNhfE)(object)list_0).XaWJHwpOFRU[num]))
				{
					break;
				}
				num++;
				continue;
			}
			return true;
		}
		return false;
	}

	private static List<object> iYUewM8yrnl(BridgeDocumentContext bridgeDocumentContext_0, BDK6ERJspGVd4Pp3gOMs bdk6ERJspGVd4Pp3gOMs_0, List<K5yoD2Jst3Cc8EwJvcfE> list_0, HashSet<long> hashSet_0, List<YKIENVJHxCIk1jaKsxJ0> list_1, object object_1, object object_2, double double_1, double double_2, double double_3, double double_4, double double_5)
	{
		List<object> list = new List<object>();
		double num = ((q8gQWfJHdb0HCgIcLNPE)object_1).vdqJHzP1lFu + double_1;
		double num2 = ((q8gQWfJHdb0HCgIcLNPE)object_2).vdqJHzP1lFu - double_2;
		double num3 = double_5 - double_4;
		List<Tuple<double, List<K5yoD2Jst3Cc8EwJvcfE>>> list2 = new List<Tuple<double, List<K5yoD2Jst3Cc8EwJvcfE>>>();
		for (int i = 0; i < list_0.Count; i++)
		{
			K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE = list_0[i];
			if (hashSet_0.Contains(k5yoD2Jst3Cc8EwJvcfE.WwWJszFhrOd) || k5yoD2Jst3Cc8EwJvcfE.LCsJHerAIZN < num3 + 40.0 || k5yoD2Jst3Cc8EwJvcfE.gHiJHlROUnD > double_5 + 40.0 || k5yoD2Jst3Cc8EwJvcfE.gHiJHlROUnD < num3 - 35.0)
			{
				continue;
			}
			double num4 = Math.Abs(((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UX * k5yoD2Jst3Cc8EwJvcfE.UY - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UY * k5yoD2Jst3Cc8EwJvcfE.UX);
			if (num4 < 0.35 || !aVLewDgm1vW(((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD, ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UX, ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UY, k5yoD2Jst3Cc8EwJvcfE.A, k5yoD2Jst3Cc8EwJvcfE.UX, k5yoD2Jst3Cc8EwJvcfE.UY, out var double_6, out var double_7))
			{
				continue;
			}
			double num5 = 0.5 * double_3 / num4 + 180.0;
			if (double_7 < 0.0 - num5 || double_7 > k5yoD2Jst3Cc8EwJvcfE.LengthMm + num5)
			{
				continue;
			}
			double num6 = 0.5 * k5yoD2Jst3Cc8EwJvcfE.WidthMm + 60.0;
			if (double_6 < num + num6 || double_6 > num2 - num6)
			{
				continue;
			}
			bool flag = false;
			for (int j = 0; j < list_1.Count; j++)
			{
				YKIENVJHxCIk1jaKsxJ0 yKIENVJHxCIk1jaKsxJ = list_1[j];
				if (yKIENVJHxCIk1jaKsxJ.Fd0JHPmt5Zi >= num3 - 100.0 && !(yKIENVJHxCIk1jaKsxJ.dG3JHZjGAC5 > double_5 + 100.0))
				{
					BDK6ERJspGVd4Pp3gOMs bDK6ERJspGVd4Pp3gOMs = new BDK6ERJspGVd4Pp3gOMs(((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.X + ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UX * double_6, ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.Y + ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UY * double_6);
					if (bDK6ERJspGVd4Pp3gOMs.X >= yKIENVJHxCIk1jaKsxJ.jNRJHNN2HgB - 120.0 && bDK6ERJspGVd4Pp3gOMs.X <= yKIENVJHxCIk1jaKsxJ.JA5JHcytlvD + 120.0 && bDK6ERJspGVd4Pp3gOMs.Y >= yKIENVJHxCIk1jaKsxJ.kRKJHTsAleO - 120.0 && bDK6ERJspGVd4Pp3gOMs.Y <= yKIENVJHxCIk1jaKsxJ.HtHJH3Gxkll + 120.0)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				continue;
			}
			bool flag2 = false;
			for (int k = 0; k < list2.Count; k++)
			{
				if (!(Math.Abs(list2[k].Item1 - double_6) > 160.0))
				{
					list2[k].Item2.Add(k5yoD2Jst3Cc8EwJvcfE);
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				list2.Add(Tuple.Create(double_6, new List<K5yoD2Jst3Cc8EwJvcfE> { k5yoD2Jst3Cc8EwJvcfE }));
			}
		}
		list2.Sort((Tuple<double, List<K5yoD2Jst3Cc8EwJvcfE>> a, Tuple<double, List<K5yoD2Jst3Cc8EwJvcfE>> b) => a.Item1.CompareTo(b.Item1));
		for (int num7 = 0; num7 < list2.Count; num7++)
		{
			double item = list2[num7].Item1;
			List<K5yoD2Jst3Cc8EwJvcfE> item2 = list2[num7].Item2;
			K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE2 = item2[0];
			BDK6ERJspGVd4Pp3gOMs bDK6ERJspGVd4Pp3gOMs2 = new BDK6ERJspGVd4Pp3gOMs(((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.X + ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UX * item, ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.Y + ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UY * item);
			bool flag3 = false;
			bool flag4 = false;
			for (int num8 = 0; num8 < item2.Count; num8++)
			{
				K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE3 = item2[num8];
				double val = (k5yoD2Jst3Cc8EwJvcfE3.A.X - bDK6ERJspGVd4Pp3gOMs2.X) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).J2fJHOdb7lH + (k5yoD2Jst3Cc8EwJvcfE3.A.Y - bDK6ERJspGVd4Pp3gOMs2.Y) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).zfQJHqBnrm5;
				double val2 = (k5yoD2Jst3Cc8EwJvcfE3.B.X - bDK6ERJspGVd4Pp3gOMs2.X) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).J2fJHOdb7lH + (k5yoD2Jst3Cc8EwJvcfE3.B.Y - bDK6ERJspGVd4Pp3gOMs2.Y) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).zfQJHqBnrm5;
				if (!(Math.Max(val, val2) <= 0.5 * double_3 + 120.0))
				{
					flag3 = true;
				}
				if (!(Math.Min(val, val2) >= 0.0 - (0.5 * double_3 + 120.0)))
				{
					flag4 = true;
				}
			}
			string value;
			if (flag3 & flag4)
			{
				value = "Both";
			}
			else
			{
				value = ((!flag3) ? "Front" : "Back");
			}
			double num9 = Math.Round(item - ((q8gQWfJHdb0HCgIcLNPE)object_1).vdqJHzP1lFu, 1);
			double num10 = Math.Max(0.0, Math.Round(double_5 - k5yoD2Jst3Cc8EwJvcfE2.LCsJHerAIZN, 1));
			double value2 = Math.Min(k5yoD2Jst3Cc8EwJvcfE2.HeightMm, Math.Max(150.0, double_4 - num10));
			string value3 = (string.IsNullOrWhiteSpace(k5yoD2Jst3Cc8EwJvcfE2.WUmJHs3Flmh) ? "DP" : k5yoD2Jst3Cc8EwJvcfE2.WUmJHs3Flmh);
			Guid guid = BridgeDocumentContext.j6QeG6XvvT7("PK:" + bridgeDocumentContext_0.DocumentKey + ":" + k5yoD2Jst3Cc8EwJvcfE2.BvHJHVD1EOW + ":" + Math.Round(item).ToString((IFormatProvider?)ikuewSjOdLt));
			list.Add(new Dictionary<string, object>
			{
				["id"] = guid.ToString(),
				["mark"] = value3,
				["offsetFromLeftSupport"] = num9,
				["b"] = Math.Round(k5yoD2Jst3Cc8EwJvcfE2.WidthMm, 1),
				["h"] = Math.Round(value2, 1),
				["topDrop"] = num10,
				["side"] = value,
				["hangerStirrupsPerSide"] = 3.0,
				["hangerStirrupSpacing"] = 50.0,
				["bentHangerBars"] = ((double_4 < 500.0) ? null : "2d16"),
				["bentAngleDeg"] = 45.0
			});
		}
		return list;
	}

	private static List<object> Lrjew9jH05u(BridgeDocumentContext bridgeDocumentContext_0, List<K5yoD2Jst3Cc8EwJvcfE> list_0, object object_1, object object_2, double double_1, double double_2, double double_3, double double_4, double double_5, List<nyanwMJHQOYFp6FWtnrM> list_1)
	{
		List<object> list = new List<object>();
		if (list_1 == null || list_1.Count == 0)
		{
			return list;
		}
		HashSet<long> hashSet = new HashSet<long>();
		for (int i = 0; i < ((vl0GhEJHuPy8BPOucMH6)(object)list_0).Segments.Count; i++)
		{
			K5yoD2Jst3Cc8EwJvcfE k5yoD2Jst3Cc8EwJvcfE = ((vl0GhEJHuPy8BPOucMH6)(object)list_0).Segments[i];
			double val = akUewJwx4FN((BDK6ERJspGVd4Pp3gOMs)(object)list_0, k5yoD2Jst3Cc8EwJvcfE.A);
			double val2 = akUewJwx4FN((BDK6ERJspGVd4Pp3gOMs)(object)list_0, k5yoD2Jst3Cc8EwJvcfE.B);
			if (!(Math.Min(((q8gQWfJHdb0HCgIcLNPE)object_2).vdqJHzP1lFu, Math.Max(val, val2)) - Math.Max(((q8gQWfJHdb0HCgIcLNPE)object_1).vdqJHzP1lFu, Math.Min(val, val2)) <= 50.0))
			{
				hashSet.Add(k5yoD2Jst3Cc8EwJvcfE.WwWJszFhrOd);
			}
		}
		double num = ((q8gQWfJHdb0HCgIcLNPE)object_1).vdqJHzP1lFu + double_1;
		double num2 = ((q8gQWfJHdb0HCgIcLNPE)object_2).vdqJHzP1lFu - double_2;
		double num3 = double_5 - double_4;
		for (int j = 0; j < list_1.Count; j++)
		{
			nyanwMJHQOYFp6FWtnrM nyanwMJHQOYFp6FWtnrM2 = list_1[j];
			if (!hashSet.Contains(nyanwMJHQOYFp6FWtnrM2.sSSJHr5yHwm) || nyanwMJHQOYFp6FWtnrM2.rF1JH50bqiS > double_5 - 35.0 || nyanwMJHQOYFp6FWtnrM2.KQ7JH8WWAIY < num3 + 35.0)
			{
				continue;
			}
			BDK6ERJspGVd4Pp3gOMs object_3 = new BDK6ERJspGVd4Pp3gOMs(nyanwMJHQOYFp6FWtnrM2.lH1JH01rVZp, nyanwMJHQOYFp6FWtnrM2.BjBJH2pEsBa);
			double num4 = akUewJwx4FN((BDK6ERJspGVd4Pp3gOMs)(object)list_0, object_3);
			if (num4 <= num + 80.0 || num4 >= num2 - 80.0)
			{
				continue;
			}
			BDK6ERJspGVd4Pp3gOMs[] array = new BDK6ERJspGVd4Pp3gOMs[4]
			{
				new BDK6ERJspGVd4Pp3gOMs(nyanwMJHQOYFp6FWtnrM2.PncJHIWyJi0, nyanwMJHQOYFp6FWtnrM2.tvqJHS4SI6W),
				new BDK6ERJspGVd4Pp3gOMs(nyanwMJHQOYFp6FWtnrM2.ebuJHyGvdS0, nyanwMJHQOYFp6FWtnrM2.tvqJHS4SI6W),
				new BDK6ERJspGVd4Pp3gOMs(nyanwMJHQOYFp6FWtnrM2.ebuJHyGvdS0, nyanwMJHQOYFp6FWtnrM2.FguJHWMFdcY),
				new BDK6ERJspGVd4Pp3gOMs(nyanwMJHQOYFp6FWtnrM2.PncJHIWyJi0, nyanwMJHQOYFp6FWtnrM2.FguJHWMFdcY)
			};
			double num5 = double.MaxValue;
			double num6 = double.MinValue;
			for (int k = 0; k < 4; k++)
			{
				double num7 = akUewJwx4FN((BDK6ERJspGVd4Pp3gOMs)(object)list_0, array[k]);
				if (!(num7 >= num5))
				{
					num5 = num7;
				}
				if (!(num7 <= num6))
				{
					num6 = num7;
				}
			}
			double num8 = giFewyOdxkV(Math.Round(num6 - num5, 0), 50.0, Math.Max(100.0, num2 - num - 160.0));
			double num9 = giFewyOdxkV(Math.Round(nyanwMJHQOYFp6FWtnrM2.rF1JH50bqiS - nyanwMJHQOYFp6FWtnrM2.KQ7JH8WWAIY, 0), 50.0, Math.Max(80.0, double_4 - 100.0));
			double num10 = giFewyOdxkV(Math.Round(double_5 - nyanwMJHQOYFp6FWtnrM2.KVtJHfa6Jsf, 0), 0.5 * num9 + 35.0, double_4 - 0.5 * num9 - 35.0);
			bool flag = nyanwMJHQOYFp6FWtnrM2.DO0JHXLqjqw || Math.Abs(num8 - num9) <= 8.0;
			Guid guid = BridgeDocumentContext.j6QeG6XvvT7("OP:" + bridgeDocumentContext_0.DocumentKey + ":" + nyanwMJHQOYFp6FWtnrM2.mT8JH6lFXSI);
			list.Add(new Dictionary<string, object>
			{
				["id"] = guid.ToString(),
				["shape"] = ((!flag) ? "Rectangle" : "Circle"),
				["offsetFromLeftSupport"] = Math.Round(num4 - ((q8gQWfJHdb0HCgIcLNPE)object_1).vdqJHzP1lFu, 1),
				["centerDepthFromTop"] = num10,
				["width"] = num8,
				["height"] = ((!flag) ? num9 : num8),
				["topBottomBars"] = "2d16",
				["diagonalBars"] = ((double_4 < 450.0) ? null : "2d14"),
				["sideStirrupsPerSide"] = 2.0,
				["sideStirrupSpacing"] = 50.0
			});
		}
		return list;
	}

	private static void vARewxPEu5R(double double_1, double double_2, out string string_4, out string string_5, out string string_6, out int int_0)
	{
		int num;
		if (double_1 >= 240.0)
		{
			if (double_1 >= 340.0)
			{
				num = ((double_1 < 480.0) ? 4 : 5);
			}
			else
			{
				num = 3;
			}
		}
		else
		{
			num = 2;
		}
		int num2;
		if (double_2 > 400.0)
		{
			if (double_2 > 550.0)
			{
				if (double_2 <= 700.0)
				{
					num2 = 20;
				}
				else
				{
					num2 = ((double_2 > 900.0) ? 25 : 22);
				}
			}
			else
			{
				num2 = 18;
			}
		}
		else
		{
			num2 = 16;
		}
		string_4 = num.ToString((IFormatProvider?)ikuewSjOdLt) + "d" + num2.ToString((IFormatProvider?)ikuewSjOdLt);
		string_5 = num.ToString((IFormatProvider?)ikuewSjOdLt) + "d" + num2.ToString((IFormatProvider?)ikuewSjOdLt);
		if (double_2 < 850.0)
		{
			if (double_2 < 700.0)
			{
				string_6 = null;
			}
			else
			{
				string_6 = "2d12";
			}
		}
		else
		{
			string_6 = "4d14";
		}
		int_0 = ((double_1 < 400.0) ? 2 : 4);
	}

	private static void YnCewmlGZ7e(double double_1, double double_2, double double_3, bool bool_0, bool bool_1, bool bool_2, out string string_4, out string string_5, out string string_6, out string string_7, out int int_0)
	{
		string_4 = null;
		string_5 = null;
		string_6 = null;
		int num;
		if (double_2 > 420.0)
		{
			num = ((double_2 > 580.0) ? 20 : 18);
		}
		else
		{
			num = 16;
		}
		string text = ((!(double_1 >= 260.0)) ? 1 : 2).ToString((IFormatProvider?)ikuewSjOdLt) + "d" + num.ToString((IFormatProvider?)ikuewSjOdLt);
		int num2 = ((double_2 < 700.0) ? 8 : 10);
		int_0 = ((double_1 < 400.0) ? 2 : 4);
		if (!bool_0)
		{
			string_7 = "d" + num2.ToString((IFormatProvider?)ikuewSjOdLt) + "a100/" + ((double_2 < 700.0) ? 200 : 150).ToString((IFormatProvider?)ikuewSjOdLt);
			if (!(double_3 < 3600.0))
			{
				string_4 = text;
				string_5 = text;
				string_6 = text;
			}
			return;
		}
		string_7 = "d" + num2.ToString((IFormatProvider?)ikuewSjOdLt) + "a100";
		if (bool_1)
		{
			string_5 = text;
		}
		if (bool_2)
		{
			string_4 = text;
		}
	}

	private static List<iqCKKtJUV55L08j5mx3J> dEdewjtH23L(BridgeDocumentContext bridgeDocumentContext_0, List<K5yoD2Jst3Cc8EwJvcfE> list_0)
	{
		List<iqCKKtJUV55L08j5mx3J> list = new List<iqCKKtJUV55L08j5mx3J>();
		HashSet<long> hashSet = new HashSet<long>();
		Document doc = bridgeDocumentContext_0.Doc;
		for (int i = 0; i < ((vl0GhEJHuPy8BPOucMH6)(object)list_0).Segments.Count; i++)
		{
			FamilyInstance instance = (FamilyInstance)((vl0GhEJHuPy8BPOucMH6)(object)list_0).Segments[i].Instance;
			RebarHostData rebarHostData = null;
			try
			{
				rebarHostData = RebarHostData.GetRebarHostData(instance);
			}
			catch
			{
			}
			if (rebarHostData == null)
			{
				continue;
			}
			IList<Rebar> list2 = null;
			try
			{
				list2 = rebarHostData.GetRebarsInHost();
			}
			catch
			{
			}
			if (list2 == null || list2.Count == 0)
			{
				continue;
			}
			for (int j = 0; j < list2.Count; j++)
			{
				Rebar rebar = list2[j];
				if (rebar == null || !rebar.IsValidObject)
				{
					continue;
				}
				long item = rebar.Id.HRlnAakAwKx();
				if (hashSet.Add(item))
				{
					iqCKKtJUV55L08j5mx3J iqCKKtJUV55L08j5mx3J2 = W1fewNEW8Bu(bridgeDocumentContext_0, doc, rebar, (BDK6ERJspGVd4Pp3gOMs)(object)list_0);
					if (iqCKKtJUV55L08j5mx3J2 != null)
					{
						list.Add(iqCKKtJUV55L08j5mx3J2);
					}
				}
			}
		}
		return list;
	}

	private static iqCKKtJUV55L08j5mx3J W1fewNEW8Bu(BridgeDocumentContext bridgeDocumentContext_0, Document document_0, object object_1, BDK6ERJspGVd4Pp3gOMs bdk6ERJspGVd4Pp3gOMs_0)
	{
		try
		{
			double num = ((document_0.GetElement(((Element)object_1).GetTypeId()) is RebarBarType rebarBarType_) ? BridgeDocumentContext.QGVeGvTfyTK(rebarBarType_.XyyndMBU1Rg()) : 0.0);
			double diaMm;
			object obj;
			if (num > 0.0)
			{
				diaMm = lYlewfq0Zfq(num, 6.0, 40.0);
				Parameter parameter = ((Element)object_1).LookupParameter("@HT_RebarTag");
				if (parameter == null)
				{
					obj = null;
				}
				else
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						goto IL_0081;
					}
				}
				Parameter parameter2 = ((Element)object_1).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
				if (parameter2 == null)
				{
					obj = null;
				}
				else
				{
					obj = parameter2.AsString();
					if (obj != null)
					{
						goto IL_0081;
					}
				}
				obj = string.Empty;
				goto IL_0081;
			}
			return null;
			IL_0081:
			string text = (string)obj;
			if (text.IndexOf("ThepGia_Dai", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("DaiCauTao", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return null;
			}
			bool flag = false;
			try
			{
				if (document_0.GetElement(((Rebar)object_1).GetShapeId()) is RebarShape { RebarStyle: RebarStyle.StirrupTie })
				{
					flag = true;
				}
			}
			catch
			{
			}
			if (text.IndexOf("DaiChinh", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				flag = true;
			}
			IList<Curve> centerlineCurves = ((Rebar)object_1).GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count == 0)
			{
				return null;
			}
			double num2 = double.MaxValue;
			double num3 = double.MinValue;
			double num4 = 0.0;
			double num5 = 0.0;
			int num6 = 0;
			for (int i = 0; i < centerlineCurves.Count; i++)
			{
				Curve curve = centerlineCurves[i];
				if (!(curve == null))
				{
					XYZ endPoint = curve.GetEndPoint(0);
					XYZ endPoint2 = curve.GetEndPoint(1);
					bridgeDocumentContext_0.qmmeGQHG1aI(endPoint, out var double_, out var double_2);
					bridgeDocumentContext_0.qmmeGQHG1aI(endPoint2, out var double_3, out var double_4);
					double num7 = bridgeDocumentContext_0.Bh7eGwltOY6(endPoint.Z);
					double num8 = bridgeDocumentContext_0.Bh7eGwltOY6(endPoint2.Z);
					double num9 = (double_ - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.X) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UX + (double_2 - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.Y) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UY;
					double num10 = (double_3 - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.X) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UX + (double_4 - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.Y) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UY;
					if (!(num9 >= num2))
					{
						num2 = num9;
					}
					if (!(num10 >= num2))
					{
						num2 = num10;
					}
					if (!(num9 <= num3))
					{
						num3 = num9;
					}
					if (!(num10 <= num3))
					{
						num3 = num10;
					}
					double num11 = Math.Abs(num10 - num9);
					double num12 = Math.Abs(num8 - num7);
					if (!(num11 < num12) && num11 > 50.0)
					{
						num4 += 0.5 * (num7 + num8) * num11;
						num5 += num11;
					}
					else if (num12 > 100.0 && num12 > 2.0 * num11)
					{
						num6++;
					}
				}
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)object_1).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null && ((Rebar)object_1).Quantity > 1)
			{
				BDK6ERJspGVd4Pp3gOMs[] array = new BDK6ERJspGVd4Pp3gOMs[4]
				{
					new BDK6ERJspGVd4Pp3gOMs(bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Min.X), bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Min.Y)),
					new BDK6ERJspGVd4Pp3gOMs(bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Max.X), bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Min.Y)),
					new BDK6ERJspGVd4Pp3gOMs(bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Max.X), bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Max.Y)),
					new BDK6ERJspGVd4Pp3gOMs(bridgeDocumentContext_0.nP1eGGjFaLX(boundingBoxXYZ.Min.X), bridgeDocumentContext_0.SdGeGh20NOl(boundingBoxXYZ.Max.Y))
				};
				double num13 = double.MaxValue;
				double num14 = double.MinValue;
				for (int j = 0; j < 4; j++)
				{
					double num15 = akUewJwx4FN(bdk6ERJspGVd4Pp3gOMs_0, array[j]);
					if (!(num15 >= num13))
					{
						num13 = num15;
					}
					if (num15 > num14)
					{
						num14 = num15;
					}
				}
				if (flag || (num3 - num2 < 200.0 && num14 - num13 > 300.0))
				{
					flag = true;
					num2 = num13;
					num3 = num14;
				}
			}
			double num16 = 0.0;
			try
			{
				if (((Rebar)object_1).LayoutRule != RebarLayoutRule.Single && ((Rebar)object_1).MaxSpacing > 0.0)
				{
					num16 = BridgeDocumentContext.QGVeGvTfyTK(((Rebar)object_1).MaxSpacing);
				}
			}
			catch
			{
			}
			if (flag && num16 <= 0.0 && ((Rebar)object_1).Quantity > 1 && num3 - num2 > 50.0)
			{
				num16 = (num3 - num2) / (double)(((Rebar)object_1).Quantity - 1);
			}
			double sqBJUCtTUec;
			if (num5 <= 0.001)
			{
				sqBJUCtTUec = ((boundingBoxXYZ != null) ? (0.5 * (bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Min.Z) + bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Max.Z))) : (((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).xK7JHk29Stt - 0.5 * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).MTgJHo68koF));
			}
			else
			{
				sqBJUCtTUec = num4 / num5;
			}
			return new iqCKKtJUV55L08j5mx3J
			{
				DiaMm = diaMm,
				Quantity = Math.Max(1, ((Rebar)object_1).Quantity),
				S7VJUnIykAu = num16,
				X00JUsaOTEY = flag,
				yA4JUHtUbPa = Math.Max(2, num6),
				Tag = text,
				OYGJUUMyMfn = num2,
				cNwJULqSTjJ = num3,
				sqBJUCtTUec = sqBJUCtTUec
			};
		}
		catch
		{
			return null;
		}
	}

	private static void tbZewcbQGNR(List<iqCKKtJUV55L08j5mx3J> list_0, object object_1, double double_1, double double_2, double double_3, ref string string_4, ref string string_5, ref string string_6, ref int int_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		double num = Math.Max(500.0, double_2 - double_1);
		double num2 = ((vl0GhEJHuPy8BPOucMH6)object_1).xK7JHk29Stt - 0.32 * double_3;
		double num3 = ((vl0GhEJHuPy8BPOucMH6)object_1).xK7JHk29Stt - 0.68 * double_3;
		List<iqCKKtJUV55L08j5mx3J> list = new List<iqCKKtJUV55L08j5mx3J>();
		List<iqCKKtJUV55L08j5mx3J> list2 = new List<iqCKKtJUV55L08j5mx3J>();
		List<iqCKKtJUV55L08j5mx3J> list3 = new List<iqCKKtJUV55L08j5mx3J>();
		for (int i = 0; i < list_0.Count; i++)
		{
			iqCKKtJUV55L08j5mx3J iqCKKtJUV55L08j5mx3J2 = list_0[i];
			if (iqCKKtJUV55L08j5mx3J2.X00JUsaOTEY)
			{
				continue;
			}
			double num4 = iqCKKtJUV55L08j5mx3J2.cNwJULqSTjJ - iqCKKtJUV55L08j5mx3J2.OYGJUUMyMfn;
			bool flag = iqCKKtJUV55L08j5mx3J2.Tag.IndexOf("ThepChuTren", StringComparison.OrdinalIgnoreCase) >= 0;
			bool flag2 = iqCKKtJUV55L08j5mx3J2.Tag.IndexOf("ThepChuDuoi", StringComparison.OrdinalIgnoreCase) >= 0;
			bool flag3 = iqCKKtJUV55L08j5mx3J2.Tag.IndexOf("ThepGia", StringComparison.OrdinalIgnoreCase) >= 0;
			bool flag4 = iqCKKtJUV55L08j5mx3J2.Tag.IndexOf("GiaCuong", StringComparison.OrdinalIgnoreCase) >= 0;
			if (!flag3)
			{
				if (!flag)
				{
					if (!flag2)
					{
						if (flag4)
						{
							continue;
						}
						if (num4 < 0.72 * num)
						{
							if (iqCKKtJUV55L08j5mx3J2.sqBJUCtTUec > num3 && iqCKKtJUV55L08j5mx3J2.sqBJUCtTUec < num2 && num4 >= 0.45 * num)
							{
								list3.Add(iqCKKtJUV55L08j5mx3J2);
							}
						}
						else if (iqCKKtJUV55L08j5mx3J2.sqBJUCtTUec < num2)
						{
							if (iqCKKtJUV55L08j5mx3J2.sqBJUCtTUec > num3)
							{
								list3.Add(iqCKKtJUV55L08j5mx3J2);
							}
							else
							{
								list2.Add(iqCKKtJUV55L08j5mx3J2);
							}
						}
						else
						{
							list.Add(iqCKKtJUV55L08j5mx3J2);
						}
					}
					else
					{
						list2.Add(iqCKKtJUV55L08j5mx3J2);
					}
				}
				else
				{
					list.Add(iqCKKtJUV55L08j5mx3J2);
				}
			}
			else
			{
				list3.Add(iqCKKtJUV55L08j5mx3J2);
			}
		}
		string text = skwew3uGfml(list, bool_0: true);
		if (!string.IsNullOrWhiteSpace(text))
		{
			string_4 = text;
		}
		string text2 = skwew3uGfml(list2, bool_0: false);
		if (!string.IsNullOrWhiteSpace(text2))
		{
			string_5 = text2;
		}
		string text3 = KrDewZBGGNj(list3);
		if (!string.IsNullOrWhiteSpace(text3))
		{
			string_6 = text3;
		}
	}

	private static void x9NewTInEkv(List<iqCKKtJUV55L08j5mx3J> list_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, ref string string_4, ref string string_5, ref string string_6, ref string string_7, ref int int_0)
	{
		double num = double_2 - double_1;
		double num2 = double_1 + double_3;
		double num3 = double_2 - double_4;
		double num4 = double_5 - 0.32 * double_6;
		double num5 = double_5 - 0.68 * double_6;
		List<iqCKKtJUV55L08j5mx3J> list = new List<iqCKKtJUV55L08j5mx3J>();
		List<iqCKKtJUV55L08j5mx3J> list2 = new List<iqCKKtJUV55L08j5mx3J>();
		List<iqCKKtJUV55L08j5mx3J> list3 = new List<iqCKKtJUV55L08j5mx3J>();
		List<iqCKKtJUV55L08j5mx3J> list4 = new List<iqCKKtJUV55L08j5mx3J>();
		bool flag = false;
		for (int i = 0; i < list_0.Count; i++)
		{
			iqCKKtJUV55L08j5mx3J iqCKKtJUV55L08j5mx3J2 = list_0[i];
			if (!(Math.Min(double_2, iqCKKtJUV55L08j5mx3J2.cNwJULqSTjJ) - Math.Max(double_1, iqCKKtJUV55L08j5mx3J2.OYGJUUMyMfn) >= 120.0))
			{
				continue;
			}
			if (!iqCKKtJUV55L08j5mx3J2.X00JUsaOTEY)
			{
				flag = true;
				double num6 = iqCKKtJUV55L08j5mx3J2.cNwJULqSTjJ - iqCKKtJUV55L08j5mx3J2.OYGJUUMyMfn;
				if (iqCKKtJUV55L08j5mx3J2.Tag.IndexOf("ThepChu", StringComparison.OrdinalIgnoreCase) >= 0 || iqCKKtJUV55L08j5mx3J2.Tag.IndexOf("ThepGia", StringComparison.OrdinalIgnoreCase) >= 0 || (iqCKKtJUV55L08j5mx3J2.Tag.IndexOf("GiaCuong", StringComparison.OrdinalIgnoreCase) < 0 && num6 >= 0.82 * num))
				{
					continue;
				}
				if (!(iqCKKtJUV55L08j5mx3J2.sqBJUCtTUec < num4) || iqCKKtJUV55L08j5mx3J2.Tag.IndexOf("GiaCuongTren", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					bool flag2 = !(iqCKKtJUV55L08j5mx3J2.OYGJUUMyMfn > num2 + 0.18 * num) && iqCKKtJUV55L08j5mx3J2.cNwJULqSTjJ >= num2 + 150.0;
					bool num7 = !(iqCKKtJUV55L08j5mx3J2.cNwJULqSTjJ < num3 - 0.18 * num) && iqCKKtJUV55L08j5mx3J2.OYGJUUMyMfn <= num3 - 150.0;
					if (flag2)
					{
						list.Add(iqCKKtJUV55L08j5mx3J2);
					}
					if (num7)
					{
						list2.Add(iqCKKtJUV55L08j5mx3J2);
					}
				}
				else if (!(iqCKKtJUV55L08j5mx3J2.sqBJUCtTUec > num5) || iqCKKtJUV55L08j5mx3J2.Tag.IndexOf("GiaCuongDuoi", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					double num8 = 0.5 * (double_1 + double_2);
					if (iqCKKtJUV55L08j5mx3J2.OYGJUUMyMfn <= num8 && iqCKKtJUV55L08j5mx3J2.cNwJULqSTjJ >= num8)
					{
						list3.Add(iqCKKtJUV55L08j5mx3J2);
					}
				}
			}
			else if (iqCKKtJUV55L08j5mx3J2.S7VJUnIykAu >= 40.0 && iqCKKtJUV55L08j5mx3J2.S7VJUnIykAu <= 400.0)
			{
				list4.Add(iqCKKtJUV55L08j5mx3J2);
			}
		}
		if (flag)
		{
			string_4 = skwew3uGfml(list, bool_0: true);
			string_5 = skwew3uGfml(list2, bool_0: true);
			string_6 = skwew3uGfml(list3, bool_0: false);
		}
		if (list4.Count <= 0)
		{
			return;
		}
		double num9 = lYlewfq0Zfq(list4.Max((iqCKKtJUV55L08j5mx3J x) => x.DiaMm), 6.0, 16.0);
		double num10 = NpwewIEctL6(giFewyOdxkV(list4.Min((iqCKKtJUV55L08j5mx3J x) => x.S7VJUnIykAu), 50.0, 300.0));
		double num11 = NpwewIEctL6(giFewyOdxkV(list4.Max((iqCKKtJUV55L08j5mx3J x) => x.S7VJUnIykAu), num10, 300.0));
		int num12 = 2;
		for (int num13 = 0; num13 < list4.Count; num13++)
		{
			double num14 = 0.5 * (list4[num13].OYGJUUMyMfn + list4[num13].cNwJULqSTjJ);
			int num15 = 0;
			for (int num16 = 0; num16 < list4.Count; num16++)
			{
				if (!(num14 < list4[num16].OYGJUUMyMfn + 30.0) && num14 <= list4[num16].cNwJULqSTjJ - 30.0)
				{
					num15 += list4[num16].yA4JUHtUbPa;
				}
			}
			if (num15 > num12)
			{
				num12 = num15;
			}
		}
		if (num12 == 5)
		{
			num12 = 6;
		}
		if (num12 > 6)
		{
			num12 = 6;
		}
		int_0 = Math.Max(2, num12);
		string_7 = ((Math.Abs(num11 - num10) < 20.0) ? string.Format((IFormatProvider?)ikuewSjOdLt, "d{0:0}a{1:0}", num9, num10) : string.Format((IFormatProvider?)ikuewSjOdLt, "d{0:0}a{1:0}/{2:0}", num9, num10, num11));
	}

	private static string skwew3uGfml(List<iqCKKtJUV55L08j5mx3J> list_0, bool bool_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		List<iqCKKtJUV55L08j5mx3J> list = ((!bool_0) ? list_0.OrderBy((iqCKKtJUV55L08j5mx3J x) => x.sqBJUCtTUec).ToList() : list_0.OrderByDescending((iqCKKtJUV55L08j5mx3J x) => x.sqBJUCtTUec).ToList());
		List<List<iqCKKtJUV55L08j5mx3J>> list2 = new List<List<iqCKKtJUV55L08j5mx3J>>();
		for (int num = 0; num < list.Count; num++)
		{
			iqCKKtJUV55L08j5mx3J iqCKKtJUV55L08j5mx3J2 = list[num];
			bool flag = false;
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				if (!(Math.Abs(list2[num2][0].sqBJUCtTUec - iqCKKtJUV55L08j5mx3J2.sqBJUCtTUec) > 38.0))
				{
					list2[num2].Add(iqCKKtJUV55L08j5mx3J2);
					flag = true;
					break;
				}
			}
			if (!flag && list2.Count < 3)
			{
				list2.Add(new List<iqCKKtJUV55L08j5mx3J> { iqCKKtJUV55L08j5mx3J2 });
			}
		}
		List<string> list3 = new List<string>();
		for (int num3 = 0; num3 < list2.Count; num3++)
		{
			string text = KrDewZBGGNj(list2[num3]);
			if (!string.IsNullOrWhiteSpace(text))
			{
				list3.Add(text);
			}
		}
		if (list3.Count == 0)
		{
			return null;
		}
		return string.Join(" / ", list3);
	}

	private static string KrDewZBGGNj(List<iqCKKtJUV55L08j5mx3J> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		List<IGrouping<int, iqCKKtJUV55L08j5mx3J>> list = (from x in list_0
			group x by (int)Math.Round(x.DiaMm) into g
			orderby g.Key descending
			select g).ToList();
		List<string> list2 = new List<string>();
		for (int num = 0; num < list.Count; num++)
		{
			int key = list[num].Key;
			int num2 = SnNewPjew5t(list[num].ToList());
			if (num2 > 0 && num2 <= 20)
			{
				list2.Add(num2.ToString((IFormatProvider?)ikuewSjOdLt) + "d" + key.ToString((IFormatProvider?)ikuewSjOdLt));
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		return string.Join("+", list2);
	}

	private static int SnNewPjew5t(List<iqCKKtJUV55L08j5mx3J> list_0)
	{
		if (list_0.Count != 0)
		{
			if (list_0.Count != 1)
			{
				int num = 0;
				for (int i = 0; i < list_0.Count; i++)
				{
					double num2 = 0.5 * (list_0[i].OYGJUUMyMfn + list_0[i].cNwJULqSTjJ);
					int num3 = 0;
					for (int j = 0; j < list_0.Count; j++)
					{
						if (!(num2 < list_0[j].OYGJUUMyMfn + 50.0) && num2 <= list_0[j].cNwJULqSTjJ - 50.0)
						{
							num3 += list_0[j].Quantity;
						}
					}
					if (num3 > num)
					{
						num = num3;
					}
				}
				return Math.Max(list_0.Max((iqCKKtJUV55L08j5mx3J x) => x.Quantity), num);
			}
			return list_0[0].Quantity;
		}
		return 0;
	}

	private static List<q8gQWfJHdb0HCgIcLNPE> mvOewRwAt5p(List<q8gQWfJHdb0HCgIcLNPE> list_0)
	{
		if (list_0.Count > 1)
		{
			List<q8gQWfJHdb0HCgIcLNPE> list = list_0.OrderBy((q8gQWfJHdb0HCgIcLNPE x) => x.vdqJHzP1lFu).ToList();
			List<q8gQWfJHdb0HCgIcLNPE> list2 = new List<q8gQWfJHdb0HCgIcLNPE> { list[0] };
			for (int num = 1; num < list.Count; num++)
			{
				q8gQWfJHdb0HCgIcLNPE q8gQWfJHdb0HCgIcLNPE2 = list2[list2.Count - 1];
				q8gQWfJHdb0HCgIcLNPE q8gQWfJHdb0HCgIcLNPE3 = list[num];
				if (q8gQWfJHdb0HCgIcLNPE3.vCMJHp7MeAe > q8gQWfJHdb0HCgIcLNPE2.zCpJHt2Go5q + 60.0)
				{
					list2.Add(q8gQWfJHdb0HCgIcLNPE3);
					continue;
				}
				q8gQWfJHdb0HCgIcLNPE2.vCMJHp7MeAe = Math.Min(q8gQWfJHdb0HCgIcLNPE2.vCMJHp7MeAe, q8gQWfJHdb0HCgIcLNPE3.vCMJHp7MeAe);
				q8gQWfJHdb0HCgIcLNPE2.zCpJHt2Go5q = Math.Max(q8gQWfJHdb0HCgIcLNPE2.zCpJHt2Go5q, q8gQWfJHdb0HCgIcLNPE3.zCpJHt2Go5q);
				q8gQWfJHdb0HCgIcLNPE2.vdqJHzP1lFu = 0.5 * (q8gQWfJHdb0HCgIcLNPE2.vCMJHp7MeAe + q8gQWfJHdb0HCgIcLNPE2.zCpJHt2Go5q);
				if (q8gQWfJHdb0HCgIcLNPE2.Kind == "MainBeam" && q8gQWfJHdb0HCgIcLNPE3.Kind != "MainBeam")
				{
					q8gQWfJHdb0HCgIcLNPE2.Kind = q8gQWfJHdb0HCgIcLNPE3.Kind;
				}
				if (string.IsNullOrWhiteSpace(q8gQWfJHdb0HCgIcLNPE2.AxisName) && !string.IsNullOrWhiteSpace(q8gQWfJHdb0HCgIcLNPE3.AxisName))
				{
					q8gQWfJHdb0HCgIcLNPE2.AxisName = q8gQWfJHdb0HCgIcLNPE3.AxisName;
				}
			}
			return list2;
		}
		return list_0.OrderBy((q8gQWfJHdb0HCgIcLNPE x) => x.vdqJHzP1lFu).ToList();
	}

	private static double akUewJwx4FN(BDK6ERJspGVd4Pp3gOMs bdk6ERJspGVd4Pp3gOMs_0, object object_1)
	{
		return (((BDK6ERJspGVd4Pp3gOMs)object_1).X - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.X) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UX + (((BDK6ERJspGVd4Pp3gOMs)object_1).Y - ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).BT9JH7ZRNgD.Y) * ((vl0GhEJHuPy8BPOucMH6)(object)bdk6ERJspGVd4Pp3gOMs_0).UY;
	}

	private static bool aVLewDgm1vW(object object_1, double double_1, double double_2, object object_2, double double_3, double double_4, out double double_5, out double double_6)
	{
		double_5 = 0.0;
		double_6 = 0.0;
		double num = double_1 * double_4 - double_2 * double_3;
		if (Math.Abs(num) >= 1E-06)
		{
			double num2 = ((BDK6ERJspGVd4Pp3gOMs)object_2).X - ((BDK6ERJspGVd4Pp3gOMs)object_1).X;
			double num3 = ((BDK6ERJspGVd4Pp3gOMs)object_2).Y - ((BDK6ERJspGVd4Pp3gOMs)object_1).Y;
			double_5 = (num2 * double_4 - num3 * double_3) / num;
			double_6 = (num2 * double_2 - num3 * double_1) / num;
			return true;
		}
		return false;
	}

	private static List<BDK6ERJspGVd4Pp3gOMs> UOoewbOA0FV(List<BDK6ERJspGVd4Pp3gOMs> list_0, double double_1, double double_2)
	{
		List<BDK6ERJspGVd4Pp3gOMs> list = znFewvdRr7A(list_0, double_1, bool_0: true);
		if (list.Count != 0)
		{
			return znFewvdRr7A(list, double_2, bool_0: false);
		}
		return list;
	}

	private static List<BDK6ERJspGVd4Pp3gOMs> znFewvdRr7A(List<BDK6ERJspGVd4Pp3gOMs> list_0, double double_1, bool bool_0)
	{
		List<BDK6ERJspGVd4Pp3gOMs> list = new List<BDK6ERJspGVd4Pp3gOMs>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			BDK6ERJspGVd4Pp3gOMs bDK6ERJspGVd4Pp3gOMs = list_0[i];
			BDK6ERJspGVd4Pp3gOMs bDK6ERJspGVd4Pp3gOMs2 = list_0[(i + 1) % list_0.Count];
			bool flag = ((!bool_0) ? (bDK6ERJspGVd4Pp3gOMs.Y <= double_1) : (bDK6ERJspGVd4Pp3gOMs.Y >= double_1));
			bool flag2 = ((!bool_0) ? (bDK6ERJspGVd4Pp3gOMs2.Y <= double_1) : (bDK6ERJspGVd4Pp3gOMs2.Y >= double_1));
			if (!(flag & flag2))
			{
				if (!flag || flag2)
				{
					if (!flag & flag2)
					{
						list.Add(uynewBcPcNU(bDK6ERJspGVd4Pp3gOMs, bDK6ERJspGVd4Pp3gOMs2, double_1));
						list.Add(bDK6ERJspGVd4Pp3gOMs2);
					}
				}
				else
				{
					list.Add(uynewBcPcNU(bDK6ERJspGVd4Pp3gOMs, bDK6ERJspGVd4Pp3gOMs2, double_1));
				}
			}
			else
			{
				list.Add(bDK6ERJspGVd4Pp3gOMs2);
			}
		}
		return list;
	}

	private static BDK6ERJspGVd4Pp3gOMs uynewBcPcNU(object object_1, object object_2, double double_1)
	{
		double num = ((BDK6ERJspGVd4Pp3gOMs)object_2).Y - ((BDK6ERJspGVd4Pp3gOMs)object_1).Y;
		if (Math.Abs(num) >= 1E-09)
		{
			double num2 = (double_1 - ((BDK6ERJspGVd4Pp3gOMs)object_1).Y) / num;
			return new BDK6ERJspGVd4Pp3gOMs(((BDK6ERJspGVd4Pp3gOMs)object_1).X + num2 * (((BDK6ERJspGVd4Pp3gOMs)object_2).X - ((BDK6ERJspGVd4Pp3gOMs)object_1).X), double_1);
		}
		return new BDK6ERJspGVd4Pp3gOMs(((BDK6ERJspGVd4Pp3gOMs)object_1).X, double_1);
	}

	private static double JJ1ewGkfvoS(List<BDK6ERJspGVd4Pp3gOMs> list_0)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			BDK6ERJspGVd4Pp3gOMs bDK6ERJspGVd4Pp3gOMs = list_0[i];
			BDK6ERJspGVd4Pp3gOMs bDK6ERJspGVd4Pp3gOMs2 = list_0[(i + 1) % list_0.Count];
			num += bDK6ERJspGVd4Pp3gOMs.X * bDK6ERJspGVd4Pp3gOMs2.Y - bDK6ERJspGVd4Pp3gOMs2.X * bDK6ERJspGVd4Pp3gOMs.Y;
		}
		return 0.5 * num;
	}

	private static bool Gj8ewhPU5uH(object object_1, List<BDK6ERJspGVd4Pp3gOMs> list_0)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return false;
		}
		bool flag = false;
		int num = 0;
		int index = list_0.Count - 1;
		while (num < list_0.Count)
		{
			BDK6ERJspGVd4Pp3gOMs bDK6ERJspGVd4Pp3gOMs = list_0[num];
			BDK6ERJspGVd4Pp3gOMs bDK6ERJspGVd4Pp3gOMs2 = list_0[index];
			if (bDK6ERJspGVd4Pp3gOMs.Y > ((BDK6ERJspGVd4Pp3gOMs)object_1).Y != bDK6ERJspGVd4Pp3gOMs2.Y > ((BDK6ERJspGVd4Pp3gOMs)object_1).Y && ((BDK6ERJspGVd4Pp3gOMs)object_1).X < (bDK6ERJspGVd4Pp3gOMs2.X - bDK6ERJspGVd4Pp3gOMs.X) * (((BDK6ERJspGVd4Pp3gOMs)object_1).Y - bDK6ERJspGVd4Pp3gOMs.Y) / (bDK6ERJspGVd4Pp3gOMs2.Y - bDK6ERJspGVd4Pp3gOMs.Y + 1E-12) + bDK6ERJspGVd4Pp3gOMs.X)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	private static void ottewwVq6UQ(object object_1, List<IDisposable> list_0, Action<XYZ> action_0)
	{
		if ((GeometryObject)object_1 == null)
		{
			return;
		}
		foreach (GeometryObject item in (GeometryElement)object_1)
		{
			if (!(item is Solid solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					if (instanceGeometry != null)
					{
						list_0.Add(instanceGeometry);
						ottewwVq6UQ(instanceGeometry, list_0, action_0);
					}
				}
			}
			else
			{
				if (!(solid.Volume > 1E-06) || solid.Edges == null || solid.Edges.Size <= 0)
				{
					continue;
				}
				foreach (Edge edge in solid.Edges)
				{
					using Curve curve = edge.AsCurve();
					if (curve != null)
					{
						action_0(curve.GetEndPoint(0));
						action_0(curve.GetEndPoint(1));
					}
				}
			}
		}
	}

	private static void tFQewQt2qea(List<IDisposable> list_0)
	{
		if (list_0 == null)
		{
			return;
		}
		for (int num = list_0.Count - 1; num >= 0; num--)
		{
			try
			{
				list_0[num]?.Dispose();
			}
			catch
			{
			}
		}
	}

	private static double HhTew6nWiQL(Element element_0, object object_1, params BuiltInParameter[] bips)
	{
		if (element_0 != null)
		{
			int num = 0;
			double num2;
			while (true)
			{
				if (num < bips.Length)
				{
					Parameter parameter = element_0.get_Parameter(bips[num]);
					if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
					{
						num2 = BridgeDocumentContext.QGVeGvTfyTK(parameter.AsDouble());
						if (num2 > 10.0)
						{
							break;
						}
					}
					num++;
					continue;
				}
				for (int i = 0; i < ((Array)object_1).Length; i++)
				{
					Parameter parameter2 = element_0.LookupParameter((string)((object[])object_1)[i]);
					if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.Double)
					{
						double num3 = BridgeDocumentContext.QGVeGvTfyTK(parameter2.AsDouble());
						if (num3 > 10.0)
						{
							return num3;
						}
					}
				}
				return 0.0;
			}
			return num2;
		}
		return 0.0;
	}

	private static string EP5ewr0IorW(string string_4)
	{
		if (!string.IsNullOrWhiteSpace(string_4))
		{
			string text = string_4.Trim();
			switch (text)
			{
			case "-":
			case "--":
			case "?":
				return string.Empty;
			default:
				if (!string.Equals(text, "None", StringComparison.OrdinalIgnoreCase) && !string.Equals(text, "N/A", StringComparison.OrdinalIgnoreCase))
				{
					return text;
				}
				goto case "-";
			}
		}
		return string.Empty;
	}

	private static string cCLewXd0Uio(string string_4, HashSet<string> hashSet_0)
	{
		string text = ((!string.IsNullOrWhiteSpace(string_4)) ? string_4.Trim() : "D1");
		if (!hashSet_0.Add(text))
		{
			int num = 2;
			string text2;
			while (true)
			{
				text2 = text + "." + num.ToString((IFormatProvider?)ikuewSjOdLt);
				if (hashSet_0.Add(text2))
				{
					break;
				}
				num++;
			}
			return text2;
		}
		return text;
	}

	private static string IuFew0Lmddc(string string_4)
	{
		if (!string.IsNullOrWhiteSpace(string_4))
		{
			string text = string_4.Trim().ToUpperInvariant().Replace(',', '.');
			int num = text.IndexOfAny(new char[2] { ' ', '(' });
			if (num > 0)
			{
				text = text.Substring(0, num);
			}
			for (int i = 0; i < Ir7ew8o9k9T.Length; i++)
			{
				if (string.Equals(Ir7ew8o9k9T[i], text, StringComparison.OrdinalIgnoreCase))
				{
					return Ir7ew8o9k9T[i];
				}
			}
		}
		return "B25";
	}

	private static string Porew2vfFNC(string string_4, object object_1)
	{
		if (!string.IsNullOrWhiteSpace(string_4))
		{
			string b = string_4.Trim().ToUpperInvariant().Replace(" ", string.Empty);
			for (int i = 0; i < lKGew5pvRSq.Length; i++)
			{
				if (string.Equals(lKGew5pvRSq[i], b, StringComparison.OrdinalIgnoreCase))
				{
					return lKGew5pvRSq[i];
				}
			}
		}
		return (string)object_1;
	}

	private static double lYlewfq0Zfq(double double_1, double double_2, double double_3)
	{
		double result = VwYewWi3kiM[0];
		double num = double.MaxValue;
		for (int i = 0; i < VwYewWi3kiM.Length; i++)
		{
			double num2 = VwYewWi3kiM[i];
			if (num2 >= double_2 - 1E-06 && !(num2 > double_3 + 1E-06))
			{
				double num3 = Math.Abs(num2 - double_1);
				if (num3 < num)
				{
					num = num3;
					result = num2;
				}
			}
		}
		return result;
	}

	private static double NpwewIEctL6(double double_1)
	{
		return Math.Max(10.0, Math.Round(double_1 / 10.0) * 10.0);
	}

	private static double giFewyOdxkV(double double_1, double double_2, double double_3)
	{
		if (!(double_1 >= double_2))
		{
			return double_2;
		}
		if (double_1 <= double_3)
		{
			return double_1;
		}
		return double_3;
	}

	static BeamDetailExtractor()
	{
		ikuewSjOdLt = CultureInfo.InvariantCulture;
		VwYewWi3kiM = new double[14]
		{
			6.0, 8.0, 10.0, 12.0, 14.0, 16.0, 18.0, 20.0, 22.0, 25.0,
			28.0, 32.0, 36.0, 40.0
		};
		Ir7ew8o9k9T = new string[11]
		{
			"B12.5", "B15", "B20", "B25", "B30", "B35", "B40", "B45", "B50", "B55",
			"B60"
		};
		lKGew5pvRSq = new string[5] { "CB240-T", "CB300-T", "CB300-V", "CB400-V", "CB500-V" };
		KsYewu4CgSE = new string[9] { "b", "B", "Width", "bf", "w", "b dầm", "Bề rộng", "Rộng", "Chiều rộng" };
		dsZew1WWmWB = new string[8] { "h", "H", "Height", "Depth", "d", "h dầm", "Chiều cao", "Cao" };
		fSsew7QEmSG = new Regex("(?<!\\d)(\\d{2,4})\\s*[xX\\*\\u00D7]\\s*(\\d{2,4})(?!\\d)", RegexOptions.Compiled | RegexOptions.CultureInvariant);
	}

	internal static bool Nhuu8KQj1kMUOjegL9Sp()
	{
		return JmkXKQQjuSWop0ssiIAy == null;
	}
}

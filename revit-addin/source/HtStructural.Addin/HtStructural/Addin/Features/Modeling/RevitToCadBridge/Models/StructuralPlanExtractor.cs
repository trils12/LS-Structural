using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.Models;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;
using Wall = Autodesk.Revit.DB.Wall;

public static class StructuralPlanExtractor
{
	private struct bamT3sJs3Pf7aKRSnVjg(double double_0, double double_1)
	{
		public double X = double_0;

		public double Y = double_1;

		private static object m7kgdd2WOF7fFN77TOcc;

		internal static bool hZmPmS2Wqk7V46ZJFeIT()
		{
			return m7kgdd2WOF7fFN77TOcc == null;
		}
	}

	private sealed class UBt5FtJsZxBrrD30i5nG
	{
		public long ElementId;

		public string Name;

		public double YyjJsPSwRIJ;

		public double bW2JsRmIa15;

		public double EbrJsJs98Tx;

		public double o5rJsDbCgq2;

		public bool LCEJsbIPQ08;

		public double POBJsvvnvV7;

		public double NTRJsBA5g2I;

		public double SFyJsGoIl2P;

		public double X5jJshNRPrM;

		public List<bamT3sJs3Pf7aKRSnVjg> jStJswakbbt;

		internal static object GNWYhk2Waj81XoGAUv1a;

		internal static bool e5RoZX2WKTkvAftY7g2b()
		{
			return GNWYhk2Waj81XoGAUv1a == null;
		}
	}

	private sealed class dIaK7oJsQdd77eoOZ521
	{
		public long ElementId;

		public string Name;

		public double Ba0Js61RpbK;

		public double zl6JsrqWGf3;

		public double ThicknessMm;

		public bool IrAJsXuCL9n;

		public bamT3sJs3Pf7aKRSnVjg pKUJs0oKHSg;

		public bamT3sJs3Pf7aKRSnVjg qEFJs2PvNTF;

		public List<bamT3sJs3Pf7aKRSnVjg> UStJsfgq0Gv;

		internal static object IZfhok2W4U71Ux0VQksA;

		internal static bool jmIMem2WoJqgPY8fmx6g()
		{
			return IZfhok2W4U71Ux0VQksA == null;
		}
	}

	private sealed class XZlLuHJsIPryTW1DA2E1
	{
		public long ElementId;

		public long N4rJsyxtfZy;

		public string Name;

		public bamT3sJs3Pf7aKRSnVjg ny5JsSN8UsP;

		public bamT3sJs3Pf7aKRSnVjg aqoJsW8v0f8;

		public double lDhJs8c2ZSa;

		public double a9oJs5tUim8;

		public double OffsetMm;

		public double WMfJsuGCmL3;

		internal static object TpDTPG2WAwOlLJn5nsZr;

		internal static bool rf1cHE2WF6c9T9xmTpWa()
		{
			return TpDTPG2WAwOlLJn5nsZr == null;
		}
	}

	private sealed class SCvpFkJs1hoZ7eVCg4va
	{
		public double KLMJs7Q6MIi;

		public List<bamT3sJs3Pf7aKRSnVjg> JcmJsOVlrK2;

		public List<List<bamT3sJs3Pf7aKRSnVjg>> AfVJsqoFxCL = new List<List<bamT3sJs3Pf7aKRSnVjg>>();

		private static object n8IX5j2WdinD6gqGkhYA;

		internal static bool eVnrHL2WpGIL0DPnJSve()
		{
			return n8IX5j2WdinD6gqGkhYA == null;
		}
	}

	private sealed class a4pxV0JsgoBZ10w292Pf
	{
		public long ElementId;

		public long L9LJsa0bP1I;

		public string Name;

		public double ThicknessMm;

		public List<SCvpFkJs1hoZ7eVCg4va> FPVJsKc6qpa = new List<SCvpFkJs1hoZ7eVCg4va>();

		internal static object kryUvY2WzxPaWrM8Ackh;

		internal static bool AKiH3F28VYVdIuio2A6H()
		{
			return kryUvY2WzxPaWrM8Ackh == null;
		}
	}

	private sealed class PZTot2JsEgNYgFwDeP19
	{
		public long ElementId;

		public string Label;

		public double RjdJs4x70GZ;

		public double QTOJsokcHDv;

		public List<bamT3sJs3Pf7aKRSnVjg> Tl4JskfcLK6;

		private static object Ji1mne28so0XG2Q6Vhnj;

		internal static bool ncRATH28HEjaTbiwOofc()
		{
			return Ji1mne28so0XG2Q6Vhnj == null;
		}
	}

	private static object M38IDhQjWniaw4mNgktk;

	public static List<Dictionary<string, object>> NnPeGpmOciK(BridgeDocumentContext bridgeDocumentContext_0, BridgeExportOptions bridgeExportOptions_0, ISet<long> iset_0, List<string> list_0)
	{
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		if (bridgeDocumentContext_0 == null || bridgeDocumentContext_0.Doc == null)
		{
			return list;
		}
		if (bridgeExportOptions_0 == null)
		{
			bridgeExportOptions_0 = new BridgeExportOptions();
		}
		if (list_0 == null)
		{
			list_0 = new List<string>();
		}
		if (bridgeExportOptions_0.Scope != BridgeScopeMode.Selection || iset_0 == null || iset_0.Count != 0)
		{
			_ = bridgeDocumentContext_0.Doc;
			IReadOnlyList<Level> sortedLevels = bridgeDocumentContext_0.SortedLevels;
			if (sortedLevels.Count != 0)
			{
				HashSet<long> hashSet = null;
				if (bridgeExportOptions_0.Scope == BridgeScopeMode.SelectedLevels && bridgeExportOptions_0.SelectedLevelIds != null && bridgeExportOptions_0.SelectedLevelIds.Count > 0)
				{
					hashSet = new HashSet<long>(bridgeExportOptions_0.SelectedLevelIds);
				}
				HashSet<long> hashSet2 = e9LeGt23SLt(bridgeDocumentContext_0, iset_0);
				List<UBt5FtJsZxBrrD30i5nG> list_1;
				List<dIaK7oJsQdd77eoOZ521> list_2;
				List<XZlLuHJsIPryTW1DA2E1> list_3;
				List<a4pxV0JsgoBZ10w292Pf> list_4;
				List<PZTot2JsEgNYgFwDeP19> list2;
				using (Options options_ = new Options
				{
					ComputeReferences = false,
					IncludeNonVisibleObjects = false,
					DetailLevel = ViewDetailLevel.Medium
				})
				{
					list_1 = dWheGzbS8Ur(bridgeDocumentContext_0, options_, iset_0, list_0);
					list_2 = yP4ehn5XmUr(bridgeDocumentContext_0, options_, iset_0, list_0);
					list_3 = C7sehHrtX9h(bridgeDocumentContext_0, options_, iset_0, list_0);
					list_4 = CxDehLuD1hh(bridgeDocumentContext_0, options_, iset_0, list_0);
					list2 = Ovgehi803tt(bridgeDocumentContext_0, iset_0, list_0);
				}
				double num = ((bridgeExportOptions_0.PlanScale <= 0.0) ? 100.0 : bridgeExportOptions_0.PlanScale);
				Dictionary<string, object> value = bridgeDocumentContext_0.u4YeG2jm050();
				for (int i = 0; i < sortedLevels.Count; i++)
				{
					Level level = sortedLevels[i];
					if (level == null || !level.IsValidObject)
					{
						continue;
					}
					long num2 = level.Id.HRlnAakAwKx();
					if (hashSet != null && !hashSet.Contains(num2))
					{
						continue;
					}
					double num3 = bridgeDocumentContext_0.Bh7eGwltOY6(level.Elevation);
					double double_ = num3 - 300.0;
					double double_2 = num3 + 600.0;
					List<a4pxV0JsgoBZ10w292Pf> list3 = uVPehC3spsi(list_4, num2, num3);
					List<XZlLuHJsIPryTW1DA2E1> list4 = XDnehUFCfde(list_3, num2, num3);
					bool flag = hashSet?.Contains(num2) ?? false;
					if (hashSet2.Contains(num2) && list3.Count == 0 && list4.Count == 0 && !flag)
					{
						continue;
					}
					List<UBt5FtJsZxBrrD30i5nG> list5 = HHNehVMn0Kx(list_1, num3, double_, double_2);
					List<dIaK7oJsQdd77eoOZ521> list6 = tPBehs3AHbF(list_2, num3, double_, double_2);
					if (list3.Count == 0 && list4.Count == 0 && list5.Count == 0 && list6.Count == 0)
					{
						continue;
					}
					List<object> list7 = new List<object>(list5.Count);
					List<List<bamT3sJs3Pf7aKRSnVjg>> list8 = new List<List<bamT3sJs3Pf7aKRSnVjg>>(list5.Count + list6.Count);
					for (int j = 0; j < list5.Count; j++)
					{
						UBt5FtJsZxBrrD30i5nG uBt5FtJsZxBrrD30i5nG = list5[j];
						if (uBt5FtJsZxBrrD30i5nG.jStJswakbbt != null && uBt5FtJsZxBrrD30i5nG.jStJswakbbt.Count >= 3)
						{
							list8.Add(uBt5FtJsZxBrrD30i5nG.jStJswakbbt);
						}
						Dictionary<string, object> item = new Dictionary<string, object>
						{
							["name"] = uBt5FtJsZxBrrD30i5nG.Name,
							["center"] = new List<object>
							{
								Math.Round(uBt5FtJsZxBrrD30i5nG.YyjJsPSwRIJ, 1),
								Math.Round(uBt5FtJsZxBrrD30i5nG.bW2JsRmIa15, 1)
							},
							["shape"] = ((!uBt5FtJsZxBrrD30i5nG.LCEJsbIPQ08) ? "rect" : "circle"),
							["b"] = Math.Round(uBt5FtJsZxBrrD30i5nG.POBJsvvnvV7, 1),
							["h"] = Math.Round(uBt5FtJsZxBrrD30i5nG.NTRJsBA5g2I, 1),
							["d"] = Math.Round(uBt5FtJsZxBrrD30i5nG.SFyJsGoIl2P, 1),
							["rotationDeg"] = Math.Round(uBt5FtJsZxBrrD30i5nG.X5jJshNRPrM, 2),
							["label"] = uBt5FtJsZxBrrD30i5nG.Name
						};
						list7.Add(item);
					}
					List<object> list9 = new List<object>(list6.Count);
					for (int k = 0; k < list6.Count; k++)
					{
						dIaK7oJsQdd77eoOZ521 dIaK7oJsQdd77eoOZ522 = list6[k];
						if (dIaK7oJsQdd77eoOZ522.UStJsfgq0Gv != null && dIaK7oJsQdd77eoOZ522.UStJsfgq0Gv.Count >= 3)
						{
							list8.Add(dIaK7oJsQdd77eoOZ522.UStJsfgq0Gv);
						}
						Dictionary<string, object> dictionary = new Dictionary<string, object>
						{
							["name"] = dIaK7oJsQdd77eoOZ522.Name,
							["thickness"] = Math.Round(dIaK7oJsQdd77eoOZ522.ThicknessMm, 1),
							["label"] = dIaK7oJsQdd77eoOZ522.Name
						};
						if (!dIaK7oJsQdd77eoOZ522.IrAJsXuCL9n)
						{
							if (dIaK7oJsQdd77eoOZ522.UStJsfgq0Gv != null && dIaK7oJsQdd77eoOZ522.UStJsfgq0Gv.Count >= 3)
							{
								dictionary["outline"] = Il9ehX4RTlY(dIaK7oJsQdd77eoOZ522.UStJsfgq0Gv);
							}
						}
						else
						{
							dictionary["from"] = new List<object>
							{
								Math.Round(dIaK7oJsQdd77eoOZ522.pKUJs0oKHSg.X, 1),
								Math.Round(dIaK7oJsQdd77eoOZ522.pKUJs0oKHSg.Y, 1)
							};
							dictionary["to"] = new List<object>
							{
								Math.Round(dIaK7oJsQdd77eoOZ522.qEFJs2PvNTF.X, 1),
								Math.Round(dIaK7oJsQdd77eoOZ522.qEFJs2PvNTF.Y, 1)
							};
						}
						list9.Add(dictionary);
					}
					List<object> list10 = new List<object>();
					List<Tuple<List<bamT3sJs3Pf7aKRSnVjg>, string>> list11 = new List<Tuple<List<bamT3sJs3Pf7aKRSnVjg>, string>>();
					List<SCvpFkJs1hoZ7eVCg4va> list12 = new List<SCvpFkJs1hoZ7eVCg4va>();
					List<List<bamT3sJs3Pf7aKRSnVjg>> list13 = new List<List<bamT3sJs3Pf7aKRSnVjg>>(list4.Count);
					for (int l = 0; l < list4.Count; l++)
					{
						List<bamT3sJs3Pf7aKRSnVjg> list14 = bGOehcaNxPF(list4[l]);
						if (list14 != null && list14.Count >= 3)
						{
							list13.Add(list14);
						}
					}
					int num4 = 1;
					for (int m = 0; m < list3.Count; m++)
					{
						a4pxV0JsgoBZ10w292Pf a4pxV0JsgoBZ10w292Pf2 = list3[m];
						string value2 = (string.IsNullOrWhiteSpace(a4pxV0JsgoBZ10w292Pf2.Name) ? ("S" + num4.ToString(CultureInfo.InvariantCulture)) : a4pxV0JsgoBZ10w292Pf2.Name);
						num4++;
						for (int n = 0; n < a4pxV0JsgoBZ10w292Pf2.FPVJsKc6qpa.Count; n++)
						{
							SCvpFkJs1hoZ7eVCg4va sCvpFkJs1hoZ7eVCg4va = a4pxV0JsgoBZ10w292Pf2.FPVJsKc6qpa[n];
							if (sCvpFkJs1hoZ7eVCg4va.JcmJsOVlrK2 == null || sCvpFkJs1hoZ7eVCg4va.JcmJsOVlrK2.Count < 3)
							{
								continue;
							}
							list12.Add(sCvpFkJs1hoZ7eVCg4va);
							double num5 = sCvpFkJs1hoZ7eVCg4va.KLMJs7Q6MIi - num3;
							bool flag2 = num5 < -15.0;
							bool flag3 = num5 > 15.0;
							bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg2 = ueyehP57iF7(sCvpFkJs1hoZ7eVCg4va.JcmJsOVlrK2, sCvpFkJs1hoZ7eVCg4va.AfVJsqoFxCL);
							Dictionary<string, object> dictionary2 = new Dictionary<string, object>
							{
								["name"] = value2,
								["thickness"] = Math.Round(a4pxV0JsgoBZ10w292Pf2.ThicknessMm, 0),
								["outline"] = Il9ehX4RTlY(sCvpFkJs1hoZ7eVCg4va.JcmJsOVlrK2),
								["labelAt"] = new List<object>
								{
									Math.Round(bamT3sJs3Pf7aKRSnVjg2.X, 1),
									Math.Round(bamT3sJs3Pf7aKRSnVjg2.Y, 1)
								},
								["drawOutline"] = flag2 | flag3
							};
							if (!flag2)
							{
								if (flag3)
								{
									dictionary2["level"] = bvjeh0OX7Tf(num5);
								}
							}
							else
							{
								dictionary2["hatch"] = "ANSI37";
								dictionary2["hatchScale"] = 50.0;
								dictionary2["drawOutline"] = true;
								dictionary2["level"] = bvjeh0OX7Tf(num5);
							}
							list10.Add(dictionary2);
						}
					}
					for (int num6 = 0; num6 < list12.Count; num6++)
					{
						SCvpFkJs1hoZ7eVCg4va sCvpFkJs1hoZ7eVCg4va2 = list12[num6];
						for (int num7 = 0; num7 < sCvpFkJs1hoZ7eVCg4va2.AfVJsqoFxCL.Count; num7++)
						{
							List<bamT3sJs3Pf7aKRSnVjg> list15 = sCvpFkJs1hoZ7eVCg4va2.AfVJsqoFxCL[num7];
							if (list15 != null && list15.Count >= 3 && !(jJ3ehGcjFoG(list15) < 22500.0) && !FHceh36AvMD(list15, list8) && !wMMehTPQDYK(list15, sCvpFkJs1hoZ7eVCg4va2, list12, list8, list13) && !aUuehZkC2cf(list15, list11))
							{
								list11.Add(Tuple.Create(list15, p3FehfAy7kH(list15, null)));
							}
						}
					}
					for (int num8 = 0; num8 < list2.Count; num8++)
					{
						PZTot2JsEgNYgFwDeP19 pZTot2JsEgNYgFwDeP = list2[num8];
						if (pZTot2JsEgNYgFwDeP.Tl4JskfcLK6 != null && pZTot2JsEgNYgFwDeP.Tl4JskfcLK6.Count >= 3 && !(pZTot2JsEgNYgFwDeP.QTOJsokcHDv < num3 - 150.0) && !(pZTot2JsEgNYgFwDeP.RjdJs4x70GZ > num3 + 150.0) && !aUuehZkC2cf(pZTot2JsEgNYgFwDeP.Tl4JskfcLK6, list11))
						{
							list11.Add(Tuple.Create(pZTot2JsEgNYgFwDeP.Tl4JskfcLK6, p3FehfAy7kH(pZTot2JsEgNYgFwDeP.Tl4JskfcLK6, pZTot2JsEgNYgFwDeP.Label)));
						}
					}
					List<object> list16 = new List<object>(list11.Count);
					for (int num9 = 0; num9 < list11.Count; num9++)
					{
						list16.Add(new Dictionary<string, object>
						{
							["outline"] = Il9ehX4RTlY(list11[num9].Item1),
							["label"] = list11[num9].Item2
						});
					}
					List<object> list17 = new List<object>(list4.Count);
					for (int num10 = 0; num10 < list4.Count; num10++)
					{
						XZlLuHJsIPryTW1DA2E1 xZlLuHJsIPryTW1DA2E = list4[num10];
						string value3 = ((!zXRehjkFUVo(xZlLuHJsIPryTW1DA2E, list12)) ? "visible" : "hidden");
						string value4 = VlMeh20g8T9(xZlLuHJsIPryTW1DA2E.Name, xZlLuHJsIPryTW1DA2E.lDhJs8c2ZSa, xZlLuHJsIPryTW1DA2E.a9oJs5tUim8);
						list17.Add(new Dictionary<string, object>
						{
							["name"] = xZlLuHJsIPryTW1DA2E.Name,
							["from"] = new List<object>
							{
								Math.Round(xZlLuHJsIPryTW1DA2E.ny5JsSN8UsP.X, 1),
								Math.Round(xZlLuHJsIPryTW1DA2E.ny5JsSN8UsP.Y, 1)
							},
							["to"] = new List<object>
							{
								Math.Round(xZlLuHJsIPryTW1DA2E.aqoJsW8v0f8.X, 1),
								Math.Round(xZlLuHJsIPryTW1DA2E.aqoJsW8v0f8.Y, 1)
							},
							["b"] = Math.Round(xZlLuHJsIPryTW1DA2E.lDhJs8c2ZSa, 0),
							["h"] = Math.Round(xZlLuHJsIPryTW1DA2E.a9oJs5tUim8, 0),
							["offset"] = Math.Round(xZlLuHJsIPryTW1DA2E.OffsetMm, 1),
							["style"] = value3,
							["label"] = value4
						});
					}
					string text = level.Name ?? ("Tang " + (i + 1).ToString(CultureInfo.InvariantCulture));
					Dictionary<string, object> item2 = new Dictionary<string, object>
					{
						["levelKey"] = "L" + num2.ToString(CultureInfo.InvariantCulture),
						["levelName"] = text,
						["elevationMm"] = Math.Round(num3, 1),
						["title"] = "MẶT BẰNG KẾT CẤU - " + text.ToUpperInvariant(),
						["sheetScale"] = num,
						["grids"] = value,
						["cutHatch"] = "SOLID",
						["dims"] = true,
						["columns"] = list7,
						["walls"] = list9,
						["beams"] = list17,
						["slabs"] = list10,
						["openings"] = list16
					};
					list.Add(item2);
				}
				return list;
			}
			return list;
		}
		return list;
	}

	private static HashSet<long> e9LeGt23SLt(BridgeDocumentContext bridgeDocumentContext_0, ISet<long> iset_0)
	{
		HashSet<long> hashSet = new HashSet<long>();
		try
		{
			IList<Element> list = new FilteredElementCollector(bridgeDocumentContext_0.Doc).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements();
			for (int i = 0; i < list.Count; i++)
			{
				Element element = list[i];
				if (element != null && element.IsValidObject && !element.ViewSpecific && (iset_0 == null || iset_0.Contains(element.Id.HRlnAakAwKx())))
				{
					Level level = bridgeDocumentContext_0.TsSeGrC5QYt(element);
					if (level != null)
					{
						hashSet.Add(level.Id.HRlnAakAwKx());
					}
				}
			}
		}
		catch
		{
		}
		return hashSet;
	}

	private static List<UBt5FtJsZxBrrD30i5nG> dWheGzbS8Ur(BridgeDocumentContext bridgeDocumentContext_0, Options options_0, ISet<long> iset_0, List<string> list_0)
	{
		List<UBt5FtJsZxBrrD30i5nG> list = new List<UBt5FtJsZxBrrD30i5nG>();
		IList<Element> list2 = new FilteredElementCollector(bridgeDocumentContext_0.Doc).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements();
		for (int i = 0; i < list2.Count; i++)
		{
			Element element = list2[i];
			if (element == null || !element.IsValidObject || element.ViewSpecific)
			{
				continue;
			}
			long num = element.Id.HRlnAakAwKx();
			if (iset_0 != null && !iset_0.Contains(num))
			{
				continue;
			}
			try
			{
				FamilyInstance familyInstance = element as FamilyInstance;
				BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				Transform transform = ((familyInstance == null) ? Transform.Identity : familyInstance.GetTransform());
				XYZ xYZ = new XYZ(transform.BasisX.X, transform.BasisX.Y, 0.0);
				xYZ = ((!(xYZ.GetLength() >= 1E-06)) ? XYZ.BasisX : xYZ.Normalize());
				XYZ xYZ2 = new XYZ(0.0 - xYZ.Y, xYZ.X, 0.0);
				double num2 = Math.Atan2(xYZ.Y, xYZ.X) * 180.0 / Math.PI;
				bool bool_ = false;
				List<XYZ> list3 = new List<XYZ>();
				double num3 = boundingBoxXYZ.Min.Z;
				double num4 = boundingBoxXYZ.Max.Z;
				fuoehetBYlf(element, options_0, list3, ref bool_);
				double num5 = 0.0;
				double num6 = 0.0;
				XYZ xyz_;
				if (list3.Count < 4)
				{
					xyz_ = 0.5 * (boundingBoxXYZ.Min + boundingBoxXYZ.Max);
					num5 = Ar1ehyLMW0c(element, new string[6] { "b", "B", "Width", "Rộng", "Rong", "bf" }, BridgeDocumentContext.QGVeGvTfyTK(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X));
					num6 = Ar1ehyLMW0c(element, new string[6] { "h", "H", "Depth", "Cao", "D", "d" }, BridgeDocumentContext.QGVeGvTfyTK(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y));
				}
				else
				{
					double num7 = double.MaxValue;
					double num8 = double.MinValue;
					double num9 = double.MaxValue;
					double num10 = double.MinValue;
					double num11 = double.MaxValue;
					double num12 = double.MinValue;
					XYZ origin = transform.Origin;
					for (int j = 0; j < list3.Count; j++)
					{
						XYZ xYZ3 = list3[j];
						XYZ xYZ4 = xYZ3 - origin;
						double num13 = xYZ4.X * xYZ.X + xYZ4.Y * xYZ.Y;
						double num14 = xYZ4.X * xYZ2.X + xYZ4.Y * xYZ2.Y;
						if (!(num13 >= num7))
						{
							num7 = num13;
						}
						if (!(num13 <= num8))
						{
							num8 = num13;
						}
						if (!(num14 >= num9))
						{
							num9 = num14;
						}
						if (!(num14 <= num10))
						{
							num10 = num14;
						}
						if (!(xYZ3.Z >= num11))
						{
							num11 = xYZ3.Z;
						}
						if (!(xYZ3.Z <= num12))
						{
							num12 = xYZ3.Z;
						}
					}
					num5 = BridgeDocumentContext.QGVeGvTfyTK(num8 - num7);
					num6 = BridgeDocumentContext.QGVeGvTfyTK(num10 - num9);
					num3 = num11;
					num4 = num12;
					double num15 = 0.5 * (num7 + num8);
					double num16 = 0.5 * (num9 + num10);
					xyz_ = new XYZ(origin.X + xYZ.X * num15 + xYZ2.X * num16, origin.Y + xYZ.Y * num15 + xYZ2.Y * num16, 0.5 * (num3 + num4));
				}
				double num17 = Ar1ehyLMW0c(element, new string[5] { "D", "d", "Diameter", "Đường kính", "Duong kinh" }, 0.0);
				bool flag = (bool_ && !(Math.Abs(num5 - num6) > Math.Max(15.0, 0.08 * Math.Max(num5, num6)))) || (!(num17 <= 50.0) && num5 <= 1.0);
				num5 = RAjehSclZTZ(num5, 100.0, 4000.0);
				num6 = RAjehSclZTZ(num6, 100.0, 4000.0);
				double num18 = ((!flag) ? 0.0 : RAjehSclZTZ((num17 <= 50.0) ? (0.5 * (num5 + num6)) : num17, 100.0, 4000.0));
				bridgeDocumentContext_0.qmmeGQHG1aI(xyz_, out var double_, out var double_2);
				string name = iLOehIK3aF1(element, "C");
				List<bamT3sJs3Pf7aKRSnVjg> jStJswakbbt = ((!flag) ? mdsehQKQ64y(double_, double_2, num5, num6, num2 * Math.PI / 180.0) : C5Qeh66sNXh(double_, double_2, 0.5 * num18, 16));
				list.Add(new UBt5FtJsZxBrrD30i5nG
				{
					ElementId = num,
					Name = name,
					YyjJsPSwRIJ = double_,
					bW2JsRmIa15 = double_2,
					EbrJsJs98Tx = bridgeDocumentContext_0.Bh7eGwltOY6(num3),
					o5rJsDbCgq2 = bridgeDocumentContext_0.Bh7eGwltOY6(num4),
					LCEJsbIPQ08 = flag,
					POBJsvvnvV7 = num5,
					NTRJsBA5g2I = num6,
					SFyJsGoIl2P = num18,
					X5jJshNRPrM = ((!flag) ? num2 : 0.0),
					jStJswakbbt = jStJswakbbt
				});
			}
			catch (Exception ex)
			{
				list_0.Add("Bo qua cot ID " + num.ToString(CultureInfo.InvariantCulture) + " tren MB: " + ex.Message);
			}
		}
		return list;
	}

	private static List<UBt5FtJsZxBrrD30i5nG> HHNehVMn0Kx(List<UBt5FtJsZxBrrD30i5nG> list_0, double double_0, double double_1, double double_2)
	{
		List<UBt5FtJsZxBrrD30i5nG> list = new List<UBt5FtJsZxBrrD30i5nG>();
		for (int i = 0; i < list_0.Count; i++)
		{
			UBt5FtJsZxBrrD30i5nG uBt5FtJsZxBrrD30i5nG = list_0[i];
			if (!(uBt5FtJsZxBrrD30i5nG.o5rJsDbCgq2 <= double_1 + 15.0) && uBt5FtJsZxBrrD30i5nG.EbrJsJs98Tx < double_2 - 15.0)
			{
				list.Add(uBt5FtJsZxBrrD30i5nG);
			}
		}
		list.Sort((UBt5FtJsZxBrrD30i5nG a, UBt5FtJsZxBrrD30i5nG b) =>
		{
			int num7 = ((a.EbrJsJs98Tx >= double_0 - 50.0 || a.o5rJsDbCgq2 < double_0 - 250.0) ? 1 : 0);
			int num8 = ((b.EbrJsJs98Tx >= double_0 - 50.0 || b.o5rJsDbCgq2 < double_0 - 250.0) ? 1 : 0);
			return (num7 == num8) ? a.ElementId.CompareTo(b.ElementId) : num7.CompareTo(num8);
		});
		List<UBt5FtJsZxBrrD30i5nG> list2 = new List<UBt5FtJsZxBrrD30i5nG>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			UBt5FtJsZxBrrD30i5nG uBt5FtJsZxBrrD30i5nG2 = list[num];
			bool flag = false;
			double num2 = Math.Max(80.0, 0.35 * Math.Max(uBt5FtJsZxBrrD30i5nG2.POBJsvvnvV7, uBt5FtJsZxBrrD30i5nG2.NTRJsBA5g2I));
			double num3 = num2 * num2;
			for (int num4 = 0; num4 < list2.Count; num4++)
			{
				double num5 = uBt5FtJsZxBrrD30i5nG2.YyjJsPSwRIJ - list2[num4].YyjJsPSwRIJ;
				double num6 = uBt5FtJsZxBrrD30i5nG2.bW2JsRmIa15 - list2[num4].bW2JsRmIa15;
				if (!(num5 * num5 + num6 * num6 > num3))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list2.Add(uBt5FtJsZxBrrD30i5nG2);
			}
		}
		return list2;
	}

	private static List<dIaK7oJsQdd77eoOZ521> yP4ehn5XmUr(BridgeDocumentContext bridgeDocumentContext_0, Options options_0, ISet<long> iset_0, List<string> list_0)
	{
		List<dIaK7oJsQdd77eoOZ521> list = new List<dIaK7oJsQdd77eoOZ521>();
		List<Wall> list2 = new FilteredElementCollector(bridgeDocumentContext_0.Doc).OfCategory(BuiltInCategory.OST_Walls).OfClass(typeof(Wall)).Cast<Wall>()
			.ToList();
		for (int i = 0; i < list2.Count; i++)
		{
			Wall wall = list2[i];
			if (wall == null || !wall.IsValidObject || wall.ViewSpecific)
			{
				continue;
			}
			long num = wall.Id.HRlnAakAwKx();
			if (iset_0 != null && !iset_0.Contains(num))
			{
				continue;
			}
			try
			{
				if (wall.WallType != null && wall.WallType.Kind == WallKind.Curtain)
				{
					continue;
				}
				bool flag;
				if (!(flag = wall.StructuralUsage != StructuralWallUsage.NonBearing))
				{
					Parameter parameter = ((Element)wall).get_Parameter(BuiltInParameter.WALL_STRUCTURAL_SIGNIFICANT);
					flag = parameter != null && parameter.AsInteger() == 1;
				}
				if (!flag)
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ = ((Element)wall).get_BoundingBox((View)null);
				dIaK7oJsQdd77eoOZ521 dIaK7oJsQdd77eoOZ522;
				if (boundingBoxXYZ != null)
				{
					double num2 = RAjehSclZTZ(BridgeDocumentContext.QGVeGvTfyTK(wall.Width), 80.0, 2500.0);
					string name = iLOehIK3aF1(wall, "V");
					dIaK7oJsQdd77eoOZ522 = new dIaK7oJsQdd77eoOZ521
					{
						ElementId = num,
						Name = name,
						Ba0Js61RpbK = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Min.Z),
						zl6JsrqWGf3 = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Max.Z),
						ThicknessMm = num2
					};
					if (!(wall.Location is LocationCurve { Curve: Line curve }))
					{
						goto IL_0141;
					}
					bridgeDocumentContext_0.qmmeGQHG1aI(curve.GetEndPoint(0), out var double_, out var double_2);
					bridgeDocumentContext_0.qmmeGQHG1aI(curve.GetEndPoint(1), out var double_3, out var double_4);
					bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg2 = new bamT3sJs3Pf7aKRSnVjg(double_, double_2);
					bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg3 = new bamT3sJs3Pf7aKRSnVjg(double_3, double_4);
					if (!(LbuehBm4T18(bamT3sJs3Pf7aKRSnVjg2, bamT3sJs3Pf7aKRSnVjg3) >= 50.0))
					{
						goto IL_0141;
					}
					dIaK7oJsQdd77eoOZ522.IrAJsXuCL9n = true;
					dIaK7oJsQdd77eoOZ522.pKUJs0oKHSg = bamT3sJs3Pf7aKRSnVjg2;
					dIaK7oJsQdd77eoOZ522.qEFJs2PvNTF = bamT3sJs3Pf7aKRSnVjg3;
					dIaK7oJsQdd77eoOZ522.UStJsfgq0Gv = lwFehrYwest(bamT3sJs3Pf7aKRSnVjg2, bamT3sJs3Pf7aKRSnVjg3, num2);
					list.Add(dIaK7oJsQdd77eoOZ522);
				}
				continue;
				IL_0141:
				List<SCvpFkJs1hoZ7eVCg4va> list3 = DPvehMZikhS(bridgeDocumentContext_0, wall, options_0);
				if (list3.Count > 0 && list3[0].JcmJsOVlrK2 != null && list3[0].JcmJsOVlrK2.Count >= 3)
				{
					dIaK7oJsQdd77eoOZ522.IrAJsXuCL9n = false;
					dIaK7oJsQdd77eoOZ522.UStJsfgq0Gv = list3[0].JcmJsOVlrK2;
					list.Add(dIaK7oJsQdd77eoOZ522);
				}
			}
			catch (Exception ex)
			{
				list_0.Add("Bo qua vach ID " + num.ToString(CultureInfo.InvariantCulture) + " tren MB: " + ex.Message);
			}
		}
		return list;
	}

	private static List<dIaK7oJsQdd77eoOZ521> tPBehs3AHbF(List<dIaK7oJsQdd77eoOZ521> list_0, double double_0, double double_1, double double_2)
	{
		List<dIaK7oJsQdd77eoOZ521> list = new List<dIaK7oJsQdd77eoOZ521>();
		for (int i = 0; i < list_0.Count; i++)
		{
			dIaK7oJsQdd77eoOZ521 dIaK7oJsQdd77eoOZ522 = list_0[i];
			if (!(dIaK7oJsQdd77eoOZ522.zl6JsrqWGf3 <= double_1 + 15.0) && dIaK7oJsQdd77eoOZ522.Ba0Js61RpbK < double_2 - 15.0)
			{
				list.Add(dIaK7oJsQdd77eoOZ522);
			}
		}
		list.Sort((dIaK7oJsQdd77eoOZ521 a, dIaK7oJsQdd77eoOZ521 b) =>
		{
			int num5 = ((a.Ba0Js61RpbK >= double_0 - 50.0 || a.zl6JsrqWGf3 < double_0 - 250.0) ? 1 : 0);
			int num6 = ((b.Ba0Js61RpbK >= double_0 - 50.0 || b.zl6JsrqWGf3 < double_0 - 250.0) ? 1 : 0);
			return (num5 == num6) ? a.ElementId.CompareTo(b.ElementId) : num5.CompareTo(num6);
		});
		List<dIaK7oJsQdd77eoOZ521> list2 = new List<dIaK7oJsQdd77eoOZ521>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			dIaK7oJsQdd77eoOZ521 dIaK7oJsQdd77eoOZ523 = list[num];
			bool flag = false;
			if (dIaK7oJsQdd77eoOZ523.IrAJsXuCL9n)
			{
				bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_ = new bamT3sJs3Pf7aKRSnVjg(0.5 * (dIaK7oJsQdd77eoOZ523.pKUJs0oKHSg.X + dIaK7oJsQdd77eoOZ523.qEFJs2PvNTF.X), 0.5 * (dIaK7oJsQdd77eoOZ523.pKUJs0oKHSg.Y + dIaK7oJsQdd77eoOZ523.qEFJs2PvNTF.Y));
				double num2 = LbuehBm4T18(dIaK7oJsQdd77eoOZ523.pKUJs0oKHSg, dIaK7oJsQdd77eoOZ523.qEFJs2PvNTF);
				for (int num3 = 0; num3 < list2.Count; num3++)
				{
					dIaK7oJsQdd77eoOZ521 dIaK7oJsQdd77eoOZ524 = list2[num3];
					if (dIaK7oJsQdd77eoOZ524.IrAJsXuCL9n)
					{
						bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_2 = new bamT3sJs3Pf7aKRSnVjg(0.5 * (dIaK7oJsQdd77eoOZ524.pKUJs0oKHSg.X + dIaK7oJsQdd77eoOZ524.qEFJs2PvNTF.X), 0.5 * (dIaK7oJsQdd77eoOZ524.pKUJs0oKHSg.Y + dIaK7oJsQdd77eoOZ524.qEFJs2PvNTF.Y));
						double num4 = LbuehBm4T18(dIaK7oJsQdd77eoOZ524.pKUJs0oKHSg, dIaK7oJsQdd77eoOZ524.qEFJs2PvNTF);
						if (LbuehBm4T18(bamT3sJs3Pf7aKRSnVjg_, bamT3sJs3Pf7aKRSnVjg_2) < 100.0 && Math.Abs(num2 - num4) < 150.0)
						{
							flag = true;
							break;
						}
					}
				}
			}
			if (!flag)
			{
				list2.Add(dIaK7oJsQdd77eoOZ523);
			}
		}
		return list2;
	}

	private static List<XZlLuHJsIPryTW1DA2E1> C7sehHrtX9h(BridgeDocumentContext bridgeDocumentContext_0, Options options_0, ISet<long> iset_0, List<string> list_0)
	{
		List<XZlLuHJsIPryTW1DA2E1> list = new List<XZlLuHJsIPryTW1DA2E1>();
		IList<Element> list2 = new FilteredElementCollector(bridgeDocumentContext_0.Doc).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsNotElementType().ToElements();
		for (int i = 0; i < list2.Count; i++)
		{
			Element element = list2[i];
			if (element == null || !element.IsValidObject || element.ViewSpecific)
			{
				continue;
			}
			long num = element.Id.HRlnAakAwKx();
			if (iset_0 != null && !iset_0.Contains(num))
			{
				continue;
			}
			try
			{
				if (!(element is FamilyInstance { StructuralType: not StructuralType.Brace, Location: LocationCurve location } familyInstance) || location.Curve == null)
				{
					continue;
				}
				XYZ xYZ = location.Curve.GetEndPoint(0);
				XYZ xYZ2 = location.Curve.GetEndPoint(1);
				double num2 = xYZ2.X - xYZ.X;
				double num3 = xYZ2.Y - xYZ.Y;
				double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
				if (!(num4 >= BridgeDocumentContext.A9CeGB6unEF(100.0)))
				{
					continue;
				}
				if (!(num2 >= -1E-05) || (Math.Abs(num2) <= 1E-05 && num3 < -1E-05))
				{
					XYZ xYZ3 = xYZ;
					xYZ = xYZ2;
					xYZ2 = xYZ3;
					num2 = 0.0 - num2;
					num3 = 0.0 - num3;
				}
				XYZ xYZ4 = new XYZ(num2 / num4, num3 / num4, 0.0);
				XYZ xYZ5 = new XYZ(0.0 - xYZ4.Y, xYZ4.X, 0.0);
				double double_ = ((Element)familyInstance).get_BoundingBox((View)null)?.Max.Z ?? Math.Max(xYZ.Z, xYZ2.Z);
				bool bool_ = false;
				List<XYZ> list3 = new List<XYZ>();
				fuoehetBYlf(familyInstance, options_0, list3, ref bool_);
				double num5 = Ar1ehyLMW0c(familyInstance, new string[6] { "b", "B", "Width", "Rộng", "Rong", "bf" }, 220.0);
				double num6 = Ar1ehyLMW0c(familyInstance, new string[5] { "h", "H", "Depth", "Cao", "d" }, 400.0);
				double double_2 = num5;
				double double_3 = num6;
				double num7 = 0.0;
				if (list3.Count >= 4)
				{
					double num8 = double.MaxValue;
					double num9 = double.MinValue;
					double num10 = double.MaxValue;
					double num11 = double.MinValue;
					for (int j = 0; j < list3.Count; j++)
					{
						XYZ xYZ6 = list3[j];
						XYZ xYZ7 = xYZ6 - xYZ;
						double num12 = xYZ7.X * xYZ5.X + xYZ7.Y * xYZ5.Y;
						if (!(num12 >= num8))
						{
							num8 = num12;
						}
						if (!(num12 <= num9))
						{
							num9 = num12;
						}
						if (!(xYZ6.Z >= num10))
						{
							num10 = xYZ6.Z;
						}
						if (!(xYZ6.Z <= num11))
						{
							num11 = xYZ6.Z;
						}
					}
					double num13 = BridgeDocumentContext.QGVeGvTfyTK(num9 - num8);
					if (!(num13 < 80.0) && num13 <= 2500.0)
					{
						double_2 = num13;
						num7 = BridgeDocumentContext.QGVeGvTfyTK(0.5 * (num8 + num9));
					}
					double_ = num11;
					double num14 = Math.Abs(BridgeDocumentContext.QGVeGvTfyTK(xYZ2.Z - xYZ.Z));
					double num15 = BridgeDocumentContext.QGVeGvTfyTK(num11 - num10);
					if (num14 < 50.0 && num15 >= 120.0 && num15 <= 3500.0)
					{
						double_3 = num15;
					}
				}
				double_2 = RAjehSclZTZ(double_2, 100.0, 2500.0);
				double_3 = RAjehSclZTZ(double_3, 120.0, 3500.0);
				Level object_ = bridgeDocumentContext_0.TsSeGrC5QYt(familyInstance);
				long n4rJsyxtfZy = GEVehmKmv9F(bridgeDocumentContext_0, object_, double_);
				bridgeDocumentContext_0.qmmeGQHG1aI(xYZ, out var double_4, out var double_5);
				bridgeDocumentContext_0.qmmeGQHG1aI(xYZ2, out var double_6, out var double_7);
				string name = iLOehIK3aF1(familyInstance, "D");
				list.Add(new XZlLuHJsIPryTW1DA2E1
				{
					ElementId = num,
					N4rJsyxtfZy = n4rJsyxtfZy,
					Name = name,
					ny5JsSN8UsP = new bamT3sJs3Pf7aKRSnVjg(double_4, double_5),
					aqoJsW8v0f8 = new bamT3sJs3Pf7aKRSnVjg(double_6, double_7),
					lDhJs8c2ZSa = double_2,
					a9oJs5tUim8 = double_3,
					OffsetMm = ((Math.Abs(num7) >= 1.0) ? num7 : 0.0),
					WMfJsuGCmL3 = bridgeDocumentContext_0.Bh7eGwltOY6(double_)
				});
			}
			catch (Exception ex)
			{
				list_0.Add("Bo qua dam ID " + num.ToString(CultureInfo.InvariantCulture) + " tren MB: " + ex.Message);
			}
		}
		return list;
	}

	private static List<XZlLuHJsIPryTW1DA2E1> XDnehUFCfde(List<XZlLuHJsIPryTW1DA2E1> list_0, long long_0, double double_0)
	{
		List<XZlLuHJsIPryTW1DA2E1> list = new List<XZlLuHJsIPryTW1DA2E1>();
		for (int i = 0; i < list_0.Count; i++)
		{
			XZlLuHJsIPryTW1DA2E1 xZlLuHJsIPryTW1DA2E = list_0[i];
			if (xZlLuHJsIPryTW1DA2E.N4rJsyxtfZy != long_0)
			{
				if (xZlLuHJsIPryTW1DA2E.N4rJsyxtfZy <= 0L && Math.Abs(xZlLuHJsIPryTW1DA2E.WMfJsuGCmL3 - double_0) <= 500.0)
				{
					list.Add(xZlLuHJsIPryTW1DA2E);
				}
			}
			else
			{
				list.Add(xZlLuHJsIPryTW1DA2E);
			}
		}
		return list;
	}

	private static List<a4pxV0JsgoBZ10w292Pf> CxDehLuD1hh(BridgeDocumentContext bridgeDocumentContext_0, Options options_0, ISet<long> iset_0, List<string> list_0)
	{
		List<a4pxV0JsgoBZ10w292Pf> list = new List<a4pxV0JsgoBZ10w292Pf>();
		List<Floor> list2 = new FilteredElementCollector(bridgeDocumentContext_0.Doc).OfCategory(BuiltInCategory.OST_Floors).OfClass(typeof(Floor)).Cast<Floor>()
			.ToList();
		for (int i = 0; i < list2.Count; i++)
		{
			Floor floor = list2[i];
			if (floor == null || !floor.IsValidObject || floor.ViewSpecific)
			{
				continue;
			}
			long num = floor.Id.HRlnAakAwKx();
			if (iset_0 != null && !iset_0.Contains(num))
			{
				continue;
			}
			try
			{
				double double_ = 120.0;
				Parameter parameter = ((Element)floor).get_Parameter(BuiltInParameter.FLOOR_ATTR_THICKNESS_PARAM);
				if (parameter == null || parameter.StorageType != StorageType.Double || !(parameter.AsDouble() > 0.0001))
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)floor).get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						double_ = BridgeDocumentContext.QGVeGvTfyTK(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z);
					}
				}
				else
				{
					double_ = BridgeDocumentContext.QGVeGvTfyTK(parameter.AsDouble());
				}
				double_ = RAjehSclZTZ(double_, 50.0, 2000.0);
				List<SCvpFkJs1hoZ7eVCg4va> list3 = DPvehMZikhS(bridgeDocumentContext_0, floor, options_0);
				if (list3.Count != 0)
				{
					double double_2 = BridgeDocumentContext.A9CeGB6unEF(list3[0].KLMJs7Q6MIi) + bridgeDocumentContext_0.OriginInternal.Z;
					Level object_ = bridgeDocumentContext_0.TsSeGrC5QYt(floor);
					long l9LJsa0bP1I = GEVehmKmv9F(bridgeDocumentContext_0, object_, double_2);
					Parameter parameter2 = ((Element)floor).get_Parameter(BuiltInParameter.DOOR_NUMBER);
					string name = ((parameter2 == null) ? string.Empty : (parameter2.AsString() ?? string.Empty).Trim());
					list.Add(new a4pxV0JsgoBZ10w292Pf
					{
						ElementId = num,
						L9LJsa0bP1I = l9LJsa0bP1I,
						Name = name,
						ThicknessMm = double_,
						FPVJsKc6qpa = list3
					});
				}
			}
			catch (Exception ex)
			{
				list_0.Add("Bo qua san ID " + num.ToString(CultureInfo.InvariantCulture) + " tren MB: " + ex.Message);
			}
		}
		return list;
	}

	private static List<a4pxV0JsgoBZ10w292Pf> uVPehC3spsi(List<a4pxV0JsgoBZ10w292Pf> list_0, long long_0, double double_0)
	{
		List<a4pxV0JsgoBZ10w292Pf> list = new List<a4pxV0JsgoBZ10w292Pf>();
		for (int i = 0; i < list_0.Count; i++)
		{
			a4pxV0JsgoBZ10w292Pf a4pxV0JsgoBZ10w292Pf2 = list_0[i];
			if (a4pxV0JsgoBZ10w292Pf2.L9LJsa0bP1I != long_0)
			{
				if (a4pxV0JsgoBZ10w292Pf2.L9LJsa0bP1I <= 0L && a4pxV0JsgoBZ10w292Pf2.FPVJsKc6qpa.Count > 0 && Math.Abs(a4pxV0JsgoBZ10w292Pf2.FPVJsKc6qpa[0].KLMJs7Q6MIi - double_0) <= 500.0)
				{
					list.Add(a4pxV0JsgoBZ10w292Pf2);
				}
			}
			else
			{
				list.Add(a4pxV0JsgoBZ10w292Pf2);
			}
		}
		return list;
	}

	private static List<PZTot2JsEgNYgFwDeP19> Ovgehi803tt(BridgeDocumentContext bridgeDocumentContext_0, ISet<long> iset_0, List<string> list_0)
	{
		List<PZTot2JsEgNYgFwDeP19> list = new List<PZTot2JsEgNYgFwDeP19>();
		BuiltInCategory[] array = new BuiltInCategory[2]
		{
			BuiltInCategory.OST_ShaftOpening,
			BuiltInCategory.OST_FloorOpening
		};
		for (int i = 0; i < array.Length; i++)
		{
			List<Opening> list2 = new FilteredElementCollector(bridgeDocumentContext_0.Doc).OfCategory(array[i]).OfClass(typeof(Opening)).Cast<Opening>()
				.ToList();
			for (int j = 0; j < list2.Count; j++)
			{
				Opening opening = list2[j];
				if (opening == null || !opening.IsValidObject || opening.ViewSpecific)
				{
					continue;
				}
				long num = opening.Id.HRlnAakAwKx();
				if (iset_0 != null && !iset_0.Contains(num))
				{
					continue;
				}
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)opening).get_BoundingBox((View)null);
					if (boundingBoxXYZ == null)
					{
						continue;
					}
					List<bamT3sJs3Pf7aKRSnVjg> list3 = new List<bamT3sJs3Pf7aKRSnVjg>();
					if (!opening.IsRectBoundary || opening.BoundaryRect == null || opening.BoundaryRect.Count < 2)
					{
						if (opening.BoundaryCurves != null && opening.BoundaryCurves.Size > 0)
						{
							foreach (Curve boundaryCurf in opening.BoundaryCurves)
							{
								if (!(boundaryCurf == null))
								{
									IList<XYZ> list4 = boundaryCurf.Tessellate();
									for (int k = 0; k < list4.Count; k++)
									{
										bridgeDocumentContext_0.qmmeGQHG1aI(list4[k], out var double_, out var double_2);
										list3.Add(new bamT3sJs3Pf7aKRSnVjg(double_, double_2));
									}
								}
							}
						}
					}
					else
					{
						bridgeDocumentContext_0.qmmeGQHG1aI(opening.BoundaryRect[0], out var double_3, out var double_4);
						bridgeDocumentContext_0.qmmeGQHG1aI(opening.BoundaryRect[1], out var double_5, out var double_6);
						list3.Add(new bamT3sJs3Pf7aKRSnVjg(double_3, double_4));
						list3.Add(new bamT3sJs3Pf7aKRSnVjg(double_5, double_4));
						list3.Add(new bamT3sJs3Pf7aKRSnVjg(double_5, double_6));
						list3.Add(new bamT3sJs3Pf7aKRSnVjg(double_3, double_6));
					}
					List<bamT3sJs3Pf7aKRSnVjg> list5 = JhOehxjhMNl(list3);
					if (list5.Count < 3)
					{
						bridgeDocumentContext_0.qmmeGQHG1aI(boundingBoxXYZ.Min, out var double_7, out var double_8);
						bridgeDocumentContext_0.qmmeGQHG1aI(boundingBoxXYZ.Max, out var double_9, out var double_10);
						if (Math.Abs(double_9 - double_7) >= 100.0 && Math.Abs(double_10 - double_8) >= 100.0)
						{
							list5 = new List<bamT3sJs3Pf7aKRSnVjg>
							{
								new bamT3sJs3Pf7aKRSnVjg(double_7, double_8),
								new bamT3sJs3Pf7aKRSnVjg(double_9, double_8),
								new bamT3sJs3Pf7aKRSnVjg(double_9, double_10),
								new bamT3sJs3Pf7aKRSnVjg(double_7, double_10)
							};
						}
					}
					if (list5.Count >= 3)
					{
						Parameter parameter = ((Element)opening).get_Parameter(BuiltInParameter.DOOR_NUMBER);
						string label = ((parameter == null) ? string.Empty : (parameter.AsString() ?? string.Empty).Trim());
						list.Add(new PZTot2JsEgNYgFwDeP19
						{
							ElementId = num,
							Label = label,
							RjdJs4x70GZ = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Min.Z),
							QTOJsokcHDv = bridgeDocumentContext_0.Bh7eGwltOY6(boundingBoxXYZ.Max.Z),
							Tl4JskfcLK6 = list5
						});
					}
				}
				catch (Exception ex)
				{
					list_0.Add("Bo qua lo mo ID " + num.ToString(CultureInfo.InvariantCulture) + ": " + ex.Message);
				}
			}
		}
		return list;
	}

	private static void fuoehetBYlf(Element element_0, Options options_0, List<XYZ> list_0, ref bool bool_0)
	{
		using GeometryElement geometryElement = element_0.get_Geometry(options_0);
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
				using GeometryElement geometryElement2 = geometryInstance.GetInstanceGeometry();
				if (geometryElement2 == null)
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryElement2)
				{
					using GeometryObject geometryObject = item2;
					if (geometryObject is Solid object_2)
					{
						apoehlwnIEV(object_2, list_0, ref bool_0);
					}
				}
			}
			else
			{
				apoehlwnIEV(object_, list_0, ref bool_0);
			}
		}
	}

	private static void apoehlwnIEV(object object_1, List<XYZ> list_0, ref bool bool_0)
	{
		if ((GeometryObject)object_1 == null || ((Solid)object_1).Faces == null || ((Solid)object_1).Faces.Size == 0 || !(((Solid)object_1).Volume > 1E-06))
		{
			return;
		}
		foreach (Face face in ((Solid)object_1).Faces)
		{
			if (face is CylindricalFace)
			{
				bool_0 = true;
			}
		}
		if (((Solid)object_1).Edges == null)
		{
			return;
		}
		foreach (Edge edge in ((Solid)object_1).Edges)
		{
			if (edge == null)
			{
				continue;
			}
			IList<XYZ> list = edge.Tessellate();
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					list_0.Add(list[i]);
				}
			}
		}
	}

	private static List<SCvpFkJs1hoZ7eVCg4va> DPvehMZikhS(BridgeDocumentContext bridgeDocumentContext_0, Element element_0, Options options_0)
	{
		List<SCvpFkJs1hoZ7eVCg4va> list = new List<SCvpFkJs1hoZ7eVCg4va>();
		using GeometryElement geometryElement = element_0.get_Geometry(options_0);
		if (!(geometryElement == null))
		{
			foreach (GeometryObject item in geometryElement)
			{
				if (!(item is Solid object_))
				{
					if (item is GeometryInstance geometryInstance)
					{
						using GeometryElement geometryElement2 = geometryInstance.GetInstanceGeometry();
						if (!(geometryElement2 == null))
						{
							foreach (GeometryObject item2 in geometryElement2)
							{
								using GeometryObject geometryObject = item2;
								if (geometryObject is Solid object_2)
								{
									zQBeh9JQBef(bridgeDocumentContext_0, object_2, list);
								}
							}
						}
					}
				}
				else
				{
					zQBeh9JQBef(bridgeDocumentContext_0, object_, list);
				}
			}
			return list;
		}
		return list;
	}

	private static void zQBeh9JQBef(BridgeDocumentContext bridgeDocumentContext_0, object object_1, List<SCvpFkJs1hoZ7eVCg4va> list_0)
	{
		if ((GeometryObject)object_1 == null || ((Solid)object_1).Faces == null || ((Solid)object_1).Faces.Size == 0 || !(((Solid)object_1).Volume > 1E-06))
		{
			return;
		}
		foreach (Face face in ((Solid)object_1).Faces)
		{
			PlanarFace planarFace = face as PlanarFace;
			if (planarFace == null || planarFace.FaceNormal.Z < 0.75)
			{
				continue;
			}
			IList<CurveLoop> edgesAsCurveLoops = planarFace.GetEdgesAsCurveLoops();
			if (edgesAsCurveLoops == null || edgesAsCurveLoops.Count == 0)
			{
				continue;
			}
			List<List<bamT3sJs3Pf7aKRSnVjg>> list = new List<List<bamT3sJs3Pf7aKRSnVjg>>(edgesAsCurveLoops.Count);
			List<bool?> list2 = new List<bool?>(edgesAsCurveLoops.Count);
			for (int i = 0; i < edgesAsCurveLoops.Count; i++)
			{
				CurveLoop curveLoop = edgesAsCurveLoops[i];
				List<bamT3sJs3Pf7aKRSnVjg> list3 = new List<bamT3sJs3Pf7aKRSnVjg>();
				foreach (Curve item2 in curveLoop)
				{
					if (item2 == null)
					{
						continue;
					}
					IList<XYZ> list4 = item2.Tessellate();
					if (list4 != null)
					{
						for (int j = 0; j < list4.Count; j++)
						{
							bridgeDocumentContext_0.qmmeGQHG1aI(list4[j], out var double_, out var double_2);
							list3.Add(new bamT3sJs3Pf7aKRSnVjg(double_, double_2));
						}
					}
				}
				List<bamT3sJs3Pf7aKRSnVjg> list5 = JhOehxjhMNl(list3);
				if (list5.Count >= 3 && jJ3ehGcjFoG(list5) >= 10000.0)
				{
					bool? item = null;
					try
					{
						item = curveLoop.IsCounterclockwise(planarFace.FaceNormal);
					}
					catch
					{
					}
					list.Add(list5);
					list2.Add(item);
				}
			}
			if (list.Count == 0)
			{
				continue;
			}
			int count = list.Count;
			double[] array = new double[count];
			bamT3sJs3Pf7aKRSnVjg[] array2 = new bamT3sJs3Pf7aKRSnVjg[count];
			List<List<bamT3sJs3Pf7aKRSnVjg>> list_1 = new List<List<bamT3sJs3Pf7aKRSnVjg>>(0);
			for (int k = 0; k < count; k++)
			{
				array[k] = jJ3ehGcjFoG(list[k]);
				array2[k] = ueyehP57iF7(list[k], list_1);
			}
			bool[] array3 = new bool[count];
			for (int l = 0; l < count; l++)
			{
				int num = 0;
				for (int m = 0; m < count; m++)
				{
					if (m != l && !(array[m] <= array[l] + 100.0) && bZhehDJ8EZd(array2[l], list[m], 5.0))
					{
						num++;
					}
				}
				if (num != 0)
				{
					if (!list2[l].HasValue)
					{
						array3[l] = num % 2 == 0;
					}
					else
					{
						array3[l] = list2[l].Value;
					}
				}
				else
				{
					array3[l] = true;
				}
			}
			double kLMJs7Q6MIi = bridgeDocumentContext_0.Bh7eGwltOY6(planarFace.Origin.Z);
			List<SCvpFkJs1hoZ7eVCg4va> list6 = new List<SCvpFkJs1hoZ7eVCg4va>();
			List<double> list7 = new List<double>();
			for (int n = 0; n < count; n++)
			{
				if (array3[n])
				{
					list6.Add(new SCvpFkJs1hoZ7eVCg4va
					{
						KLMJs7Q6MIi = kLMJs7Q6MIi,
						JcmJsOVlrK2 = list[n]
					});
					list7.Add(array[n]);
				}
			}
			for (int num2 = 0; num2 < count; num2++)
			{
				if (array3[num2])
				{
					continue;
				}
				int num3 = -1;
				double num4 = double.MaxValue;
				for (int num5 = 0; num5 < list6.Count; num5++)
				{
					if (list7[num5] > array[num2] + 100.0 && bZhehDJ8EZd(array2[num2], list6[num5].JcmJsOVlrK2, 5.0) && list7[num5] < num4)
					{
						num4 = list7[num5];
						num3 = num5;
					}
				}
				if (num3 >= 0)
				{
					list6[num3].AfVJsqoFxCL.Add(list[num2]);
				}
			}
			for (int num6 = 0; num6 < list6.Count; num6++)
			{
				list_0.Add(list6[num6]);
			}
		}
	}

	private static List<bamT3sJs3Pf7aKRSnVjg> JhOehxjhMNl(List<bamT3sJs3Pf7aKRSnVjg> list_0)
	{
		List<bamT3sJs3Pf7aKRSnVjg> list = new List<bamT3sJs3Pf7aKRSnVjg>();
		if (list_0 == null || list_0.Count < 3)
		{
			return list;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list.Count == 0 || LbuehBm4T18(list[list.Count - 1], list_0[i]) > 2.0)
			{
				list.Add(list_0[i]);
			}
		}
		if (list.Count > 1 && LbuehBm4T18(list[0], list[list.Count - 1]) <= 2.0)
		{
			list.RemoveAt(list.Count - 1);
		}
		if (list.Count >= 3)
		{
			List<bamT3sJs3Pf7aKRSnVjg> list2 = new List<bamT3sJs3Pf7aKRSnVjg>(list.Count);
			int count = list.Count;
			for (int j = 0; j < count; j++)
			{
				bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg2 = list[(j - 1 + count) % count];
				bamT3sJs3Pf7aKRSnVjg item = list[j];
				bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg3 = list[(j + 1) % count];
				double num = item.X - bamT3sJs3Pf7aKRSnVjg2.X;
				double num2 = item.Y - bamT3sJs3Pf7aKRSnVjg2.Y;
				double num3 = bamT3sJs3Pf7aKRSnVjg3.X - item.X;
				double num4 = bamT3sJs3Pf7aKRSnVjg3.Y - item.Y;
				double num5 = Math.Sqrt(num * num + num2 * num2);
				double num6 = Math.Sqrt(num3 * num3 + num4 * num4);
				if (num5 >= 2.0 && !(num6 < 2.0))
				{
					double num7 = Math.Abs(num * num4 - num2 * num3) / (num5 * num6);
					double num8 = (num * num3 + num2 * num4) / (num5 * num6);
					if (num7 >= 0.008 || !(num8 > 0.0))
					{
						list2.Add(item);
					}
				}
			}
			if (list2.Count >= 3)
			{
				return list2;
			}
			return list;
		}
		return new List<bamT3sJs3Pf7aKRSnVjg>();
	}

	private static long GEVehmKmv9F(BridgeDocumentContext bridgeDocumentContext_0, object object_1, double double_0)
	{
		IReadOnlyList<Level> sortedLevels = bridgeDocumentContext_0.SortedLevels;
		if (sortedLevels.Count != 0)
		{
			if (object_1 == null || !(Math.Abs(BridgeDocumentContext.QGVeGvTfyTK(double_0 - ((Level)object_1).Elevation)) <= 1200.0))
			{
				Level level = sortedLevels[0];
				double num = Math.Abs(double_0 - level.Elevation);
				for (int i = 1; i < sortedLevels.Count; i++)
				{
					double num2 = Math.Abs(double_0 - sortedLevels[i].Elevation);
					if (!(num2 >= num))
					{
						num = num2;
						level = sortedLevels[i];
					}
				}
				return level.Id.HRlnAakAwKx();
			}
			return ((Element)object_1).Id.HRlnAakAwKx();
		}
		return ((Element)object_1)?.Id.HRlnAakAwKx() ?? (-1L);
	}

	private static bool zXRehjkFUVo(object object_1, List<SCvpFkJs1hoZ7eVCg4va> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return false;
		}
		double num = ((XZlLuHJsIPryTW1DA2E1)object_1).aqoJsW8v0f8.X - ((XZlLuHJsIPryTW1DA2E1)object_1).ny5JsSN8UsP.X;
		double num2 = ((XZlLuHJsIPryTW1DA2E1)object_1).aqoJsW8v0f8.Y - ((XZlLuHJsIPryTW1DA2E1)object_1).ny5JsSN8UsP.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 0.001)
		{
			double num4 = (0.0 - num2) / num3;
			double num5 = num / num3;
			double num6 = 0.5 * ((XZlLuHJsIPryTW1DA2E1)object_1).lDhJs8c2ZSa + 60.0;
			double[] array = new double[3] { 0.25, 0.5, 0.75 };
			foreach (double num7 in array)
			{
				double num8 = ((XZlLuHJsIPryTW1DA2E1)object_1).ny5JsSN8UsP.X + num * num7 + num4 * ((XZlLuHJsIPryTW1DA2E1)object_1).OffsetMm;
				double num9 = ((XZlLuHJsIPryTW1DA2E1)object_1).ny5JsSN8UsP.Y + num2 * num7 + num5 * ((XZlLuHJsIPryTW1DA2E1)object_1).OffsetMm;
				bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_ = new bamT3sJs3Pf7aKRSnVjg(num8, num9);
				bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_2 = new bamT3sJs3Pf7aKRSnVjg(num8 + num4 * num6, num9 + num5 * num6);
				bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_3 = new bamT3sJs3Pf7aKRSnVjg(num8 - num4 * num6, num9 - num5 * num6);
				for (int j = 0; j < list_0.Count; j++)
				{
					SCvpFkJs1hoZ7eVCg4va sCvpFkJs1hoZ7eVCg4va = list_0[j];
					if (Math.Abs(sCvpFkJs1hoZ7eVCg4va.KLMJs7Q6MIi - ((XZlLuHJsIPryTW1DA2E1)object_1).WMfJsuGCmL3) <= Math.Max(450.0, ((XZlLuHJsIPryTW1DA2E1)object_1).a9oJs5tUim8) && (HpaehNdavyO(bamT3sJs3Pf7aKRSnVjg_, sCvpFkJs1hoZ7eVCg4va) || HpaehNdavyO(bamT3sJs3Pf7aKRSnVjg_2, sCvpFkJs1hoZ7eVCg4va) || HpaehNdavyO(bamT3sJs3Pf7aKRSnVjg_3, sCvpFkJs1hoZ7eVCg4va)))
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	private static bool HpaehNdavyO(bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_0, object object_1)
	{
		if (a5UehJ04OMr(bamT3sJs3Pf7aKRSnVjg_0, ((SCvpFkJs1hoZ7eVCg4va)object_1).JcmJsOVlrK2, 15.0))
		{
			int num = 0;
			while (true)
			{
				if (num < ((SCvpFkJs1hoZ7eVCg4va)object_1).AfVJsqoFxCL.Count)
				{
					if (bZhehDJ8EZd(bamT3sJs3Pf7aKRSnVjg_0, ((SCvpFkJs1hoZ7eVCg4va)object_1).AfVJsqoFxCL[num], 15.0))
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
		return false;
	}

	private static List<bamT3sJs3Pf7aKRSnVjg> bGOehcaNxPF(object object_1)
	{
		double num = ((XZlLuHJsIPryTW1DA2E1)object_1).aqoJsW8v0f8.X - ((XZlLuHJsIPryTW1DA2E1)object_1).ny5JsSN8UsP.X;
		double num2 = ((XZlLuHJsIPryTW1DA2E1)object_1).aqoJsW8v0f8.Y - ((XZlLuHJsIPryTW1DA2E1)object_1).ny5JsSN8UsP.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (!(num3 >= 0.001) || !(((XZlLuHJsIPryTW1DA2E1)object_1).lDhJs8c2ZSa > 1.0))
		{
			return null;
		}
		double num4 = num / num3;
		double num5 = 0.0 - num2 / num3;
		double num6 = num4;
		double num7 = 0.5 * ((XZlLuHJsIPryTW1DA2E1)object_1).lDhJs8c2ZSa;
		double num8 = ((XZlLuHJsIPryTW1DA2E1)object_1).ny5JsSN8UsP.X + num5 * ((XZlLuHJsIPryTW1DA2E1)object_1).OffsetMm;
		double num9 = ((XZlLuHJsIPryTW1DA2E1)object_1).ny5JsSN8UsP.Y + num6 * ((XZlLuHJsIPryTW1DA2E1)object_1).OffsetMm;
		double num10 = ((XZlLuHJsIPryTW1DA2E1)object_1).aqoJsW8v0f8.X + num5 * ((XZlLuHJsIPryTW1DA2E1)object_1).OffsetMm;
		double num11 = ((XZlLuHJsIPryTW1DA2E1)object_1).aqoJsW8v0f8.Y + num6 * ((XZlLuHJsIPryTW1DA2E1)object_1).OffsetMm;
		return new List<bamT3sJs3Pf7aKRSnVjg>(4)
		{
			new bamT3sJs3Pf7aKRSnVjg(num8 + num5 * num7, num9 + num6 * num7),
			new bamT3sJs3Pf7aKRSnVjg(num10 + num5 * num7, num11 + num6 * num7),
			new bamT3sJs3Pf7aKRSnVjg(num10 - num5 * num7, num11 - num6 * num7),
			new bamT3sJs3Pf7aKRSnVjg(num8 - num5 * num7, num9 - num6 * num7)
		};
	}

	private static bool wMMehTPQDYK(List<bamT3sJs3Pf7aKRSnVjg> list_0, object object_1, List<SCvpFkJs1hoZ7eVCg4va> list_1, List<List<bamT3sJs3Pf7aKRSnVjg>> list_2, List<List<bamT3sJs3Pf7aKRSnVjg>> list_3)
	{
		XyaehwCxHao(list_0, out var double_, out var double_2, out var double_3, out var double_4);
		if (!(double_3 > double_ + 10.0) || !(double_4 > double_2 + 10.0))
		{
			return false;
		}
		List<bamT3sJs3Pf7aKRSnVjg> list = new List<bamT3sJs3Pf7aKRSnVjg>(12);
		List<List<bamT3sJs3Pf7aKRSnVjg>> list_4 = new List<List<bamT3sJs3Pf7aKRSnVjg>>(0);
		bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg2 = ueyehP57iF7(list_0, list_4);
		if (bZhehDJ8EZd(bamT3sJs3Pf7aKRSnVjg2, list_0, 10.0))
		{
			list.Add(bamT3sJs3Pf7aKRSnVjg2);
		}
		double[] array = new double[3] { 0.25, 0.5, 0.75 };
		for (int i = 0; i < array.Length; i++)
		{
			for (int j = 0; j < array.Length; j++)
			{
				bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg3 = new bamT3sJs3Pf7aKRSnVjg(double_ + (double_3 - double_) * array[j], double_2 + (double_4 - double_2) * array[i]);
				if (bZhehDJ8EZd(bamT3sJs3Pf7aKRSnVjg3, list_0, 10.0))
				{
					list.Add(bamT3sJs3Pf7aKRSnVjg3);
				}
			}
		}
		if (list.Count == 0)
		{
			list.Add(SjBehhGSOq9(list_0));
		}
		int num = 0;
		for (int k = 0; k < list.Count; k++)
		{
			bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_ = list[k];
			bool flag = false;
			for (int l = 0; l < list_1.Count; l++)
			{
				SCvpFkJs1hoZ7eVCg4va sCvpFkJs1hoZ7eVCg4va = list_1[l];
				if (sCvpFkJs1hoZ7eVCg4va != object_1 && HpaehNdavyO(bamT3sJs3Pf7aKRSnVjg_, sCvpFkJs1hoZ7eVCg4va))
				{
					flag = true;
					break;
				}
			}
			if (!flag && list_2 != null)
			{
				for (int m = 0; m < list_2.Count; m++)
				{
					if (a5UehJ04OMr(bamT3sJs3Pf7aKRSnVjg_, list_2[m], 20.0))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag && list_3 != null)
			{
				for (int n = 0; n < list_3.Count; n++)
				{
					if (a5UehJ04OMr(bamT3sJs3Pf7aKRSnVjg_, list_3[n], 20.0))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				num++;
			}
		}
		return num >= Math.Max(1, (int)Math.Ceiling(0.35 * (double)list.Count));
	}

	private static bool FHceh36AvMD(List<bamT3sJs3Pf7aKRSnVjg> list_0, List<List<bamT3sJs3Pf7aKRSnVjg>> list_1)
	{
		if (list_1 == null || list_1.Count == 0)
		{
			return false;
		}
		bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_ = SjBehhGSOq9(list_0);
		double num = jJ3ehGcjFoG(list_0);
		for (int i = 0; i < list_1.Count; i++)
		{
			List<bamT3sJs3Pf7aKRSnVjg> list_2 = list_1[i];
			if (a5UehJ04OMr(bamT3sJs3Pf7aKRSnVjg_, list_2, 25.0) && jJ3ehGcjFoG(list_2) >= 0.55 * num)
			{
				return true;
			}
		}
		return false;
	}

	private static bool aUuehZkC2cf(List<bamT3sJs3Pf7aKRSnVjg> list_0, List<Tuple<List<bamT3sJs3Pf7aKRSnVjg>, string>> list_1)
	{
		bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_ = SjBehhGSOq9(list_0);
		double num = jJ3ehGcjFoG(list_0);
		for (int i = 0; i < list_1.Count; i++)
		{
			bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_2 = SjBehhGSOq9(list_1[i].Item1);
			double num2 = jJ3ehGcjFoG(list_1[i].Item1);
			if (!(LbuehBm4T18(bamT3sJs3Pf7aKRSnVjg_, bamT3sJs3Pf7aKRSnVjg_2) >= 150.0) && Math.Abs(num - num2) <= 0.35 * Math.Max(num, num2))
			{
				return true;
			}
		}
		return false;
	}

	private static bamT3sJs3Pf7aKRSnVjg ueyehP57iF7(List<bamT3sJs3Pf7aKRSnVjg> list_0, List<List<bamT3sJs3Pf7aKRSnVjg>> list_1)
	{
		bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg2 = SjBehhGSOq9(list_0);
		if (!nCmehRKbLRn(bamT3sJs3Pf7aKRSnVjg2, list_0, list_1, 120.0))
		{
			XyaehwCxHao(list_0, out var double_, out var double_2, out var double_3, out var double_4);
			double[] array = new double[5] { 0.5, 0.35, 0.65, 0.25, 0.75 };
			double[] array2 = new double[5] { 0.5, 0.35, 0.65, 0.25, 0.75 };
			for (int i = 0; i < array.Length; i++)
			{
				for (int j = 0; j < array2.Length; j++)
				{
					bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg3 = new bamT3sJs3Pf7aKRSnVjg(double_ + (double_3 - double_) * array2[j], double_2 + (double_4 - double_2) * array[i]);
					if (nCmehRKbLRn(bamT3sJs3Pf7aKRSnVjg3, list_0, list_1, 80.0))
					{
						return bamT3sJs3Pf7aKRSnVjg3;
					}
				}
			}
			return bamT3sJs3Pf7aKRSnVjg2;
		}
		return bamT3sJs3Pf7aKRSnVjg2;
	}

	private static bool nCmehRKbLRn(bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_0, List<bamT3sJs3Pf7aKRSnVjg> list_0, List<List<bamT3sJs3Pf7aKRSnVjg>> list_1, double double_0)
	{
		if (bZhehDJ8EZd(bamT3sJs3Pf7aKRSnVjg_0, list_0, double_0))
		{
			for (int i = 0; i < list_1.Count; i++)
			{
				if (a5UehJ04OMr(bamT3sJs3Pf7aKRSnVjg_0, list_1[i], double_0))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private static bool a5UehJ04OMr(bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_0, List<bamT3sJs3Pf7aKRSnVjg> list_0, double double_0)
	{
		int count = list_0.Count;
		for (int i = 0; i < count; i++)
		{
			if (!(ihCehvGB8T4(bamT3sJs3Pf7aKRSnVjg_0, list_0[i], list_0[(i + 1) % count]) > double_0))
			{
				return true;
			}
		}
		return CNrehbGgYMG(bamT3sJs3Pf7aKRSnVjg_0, list_0);
	}

	private static bool bZhehDJ8EZd(bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_0, List<bamT3sJs3Pf7aKRSnVjg> list_0, double double_0)
	{
		int count = list_0.Count;
		for (int i = 0; i < count; i++)
		{
			if (!(ihCehvGB8T4(bamT3sJs3Pf7aKRSnVjg_0, list_0[i], list_0[(i + 1) % count]) >= double_0))
			{
				return false;
			}
		}
		return CNrehbGgYMG(bamT3sJs3Pf7aKRSnVjg_0, list_0);
	}

	private static bool CNrehbGgYMG(bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_0, List<bamT3sJs3Pf7aKRSnVjg> list_0)
	{
		bool flag = false;
		int count = list_0.Count;
		int num = 0;
		int index = count - 1;
		while (num < count)
		{
			if (list_0[num].Y > bamT3sJs3Pf7aKRSnVjg_0.Y != list_0[index].Y > bamT3sJs3Pf7aKRSnVjg_0.Y && bamT3sJs3Pf7aKRSnVjg_0.X < (list_0[index].X - list_0[num].X) * (bamT3sJs3Pf7aKRSnVjg_0.Y - list_0[num].Y) / (list_0[index].Y - list_0[num].Y) + list_0[num].X)
			{
				flag = !flag;
			}
			index = num++;
		}
		return flag;
	}

	private static double ihCehvGB8T4(bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_0, bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_1, bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_2)
	{
		double num = bamT3sJs3Pf7aKRSnVjg_2.X - bamT3sJs3Pf7aKRSnVjg_1.X;
		double num2 = bamT3sJs3Pf7aKRSnVjg_2.Y - bamT3sJs3Pf7aKRSnVjg_1.Y;
		double num3 = num * num + num2 * num2;
		if (num3 >= 1E-09)
		{
			double double_ = ((bamT3sJs3Pf7aKRSnVjg_0.X - bamT3sJs3Pf7aKRSnVjg_1.X) * num + (bamT3sJs3Pf7aKRSnVjg_0.Y - bamT3sJs3Pf7aKRSnVjg_1.Y) * num2) / num3;
			double_ = RAjehSclZTZ(double_, 0.0, 1.0);
			return LbuehBm4T18(bamT3sJs3Pf7aKRSnVjg_0, new bamT3sJs3Pf7aKRSnVjg(bamT3sJs3Pf7aKRSnVjg_1.X + num * double_, bamT3sJs3Pf7aKRSnVjg_1.Y + num2 * double_));
		}
		return LbuehBm4T18(bamT3sJs3Pf7aKRSnVjg_0, bamT3sJs3Pf7aKRSnVjg_1);
	}

	private static double LbuehBm4T18(bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_0, bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_1)
	{
		double num = bamT3sJs3Pf7aKRSnVjg_0.X - bamT3sJs3Pf7aKRSnVjg_1.X;
		double num2 = bamT3sJs3Pf7aKRSnVjg_0.Y - bamT3sJs3Pf7aKRSnVjg_1.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	private static double jJ3ehGcjFoG(List<bamT3sJs3Pf7aKRSnVjg> list_0)
	{
		double num = 0.0;
		int count = list_0.Count;
		int num2 = 0;
		int index = count - 1;
		while (num2 < count)
		{
			num += (list_0[index].X + list_0[num2].X) * (list_0[index].Y - list_0[num2].Y);
			index = num2++;
		}
		return Math.Abs(0.5 * num);
	}

	private static bamT3sJs3Pf7aKRSnVjg SjBehhGSOq9(List<bamT3sJs3Pf7aKRSnVjg> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return new bamT3sJs3Pf7aKRSnVjg(0.0, 0.0);
		}
		double num = 0.0;
		double num2 = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			num += list_0[i].X;
			num2 += list_0[i].Y;
		}
		return new bamT3sJs3Pf7aKRSnVjg(num / (double)list_0.Count, num2 / (double)list_0.Count);
	}

	private static void XyaehwCxHao(List<bamT3sJs3Pf7aKRSnVjg> list_0, out double double_0, out double double_1, out double double_2, out double double_3)
	{
		double_0 = double.MaxValue;
		double_1 = double.MaxValue;
		double_2 = double.MinValue;
		double_3 = double.MinValue;
		for (int i = 0; i < list_0.Count; i++)
		{
			bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg2 = list_0[i];
			if (!(bamT3sJs3Pf7aKRSnVjg2.X >= double_0))
			{
				double_0 = bamT3sJs3Pf7aKRSnVjg2.X;
			}
			if (!(bamT3sJs3Pf7aKRSnVjg2.Y >= double_1))
			{
				double_1 = bamT3sJs3Pf7aKRSnVjg2.Y;
			}
			if (!(bamT3sJs3Pf7aKRSnVjg2.X <= double_2))
			{
				double_2 = bamT3sJs3Pf7aKRSnVjg2.X;
			}
			if (!(bamT3sJs3Pf7aKRSnVjg2.Y <= double_3))
			{
				double_3 = bamT3sJs3Pf7aKRSnVjg2.Y;
			}
		}
	}

	private static List<bamT3sJs3Pf7aKRSnVjg> mdsehQKQ64y(double double_0, double double_1, double double_2, double double_3, double double_4)
	{
		double num = Math.Cos(double_4);
		double num2 = Math.Sin(double_4);
		double num3 = 0.5 * double_2;
		double num4 = 0.5 * double_3;
		return new List<bamT3sJs3Pf7aKRSnVjg>(4)
		{
			new bamT3sJs3Pf7aKRSnVjg(double_0 + (0.0 - num3) * num - (0.0 - num4) * num2, double_1 + (0.0 - num3) * num2 + (0.0 - num4) * num),
			new bamT3sJs3Pf7aKRSnVjg(double_0 + num3 * num - (0.0 - num4) * num2, double_1 + num3 * num2 + (0.0 - num4) * num),
			new bamT3sJs3Pf7aKRSnVjg(double_0 + num3 * num - num4 * num2, double_1 + num3 * num2 + num4 * num),
			new bamT3sJs3Pf7aKRSnVjg(double_0 + (0.0 - num3) * num - num4 * num2, double_1 + (0.0 - num3) * num2 + num4 * num)
		};
	}

	private static List<bamT3sJs3Pf7aKRSnVjg> C5Qeh66sNXh(double double_0, double double_1, double double_2, int int_0)
	{
		List<bamT3sJs3Pf7aKRSnVjg> list = new List<bamT3sJs3Pf7aKRSnVjg>(int_0);
		for (int i = 0; i < int_0; i++)
		{
			double num = Math.PI * 2.0 * (double)i / (double)int_0;
			list.Add(new bamT3sJs3Pf7aKRSnVjg(double_0 + double_2 * Math.Cos(num), double_1 + double_2 * Math.Sin(num)));
		}
		return list;
	}

	private static List<bamT3sJs3Pf7aKRSnVjg> lwFehrYwest(bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_0, bamT3sJs3Pf7aKRSnVjg bamT3sJs3Pf7aKRSnVjg_1, double double_0)
	{
		double num = bamT3sJs3Pf7aKRSnVjg_1.X - bamT3sJs3Pf7aKRSnVjg_0.X;
		double num2 = bamT3sJs3Pf7aKRSnVjg_1.Y - bamT3sJs3Pf7aKRSnVjg_0.Y;
		double num3 = Math.Sqrt(num * num + num2 * num2);
		if (num3 >= 1E-06)
		{
			double num4 = (0.0 - num2) / num3 * (0.5 * double_0);
			double num5 = num / num3 * (0.5 * double_0);
			return new List<bamT3sJs3Pf7aKRSnVjg>(4)
			{
				new bamT3sJs3Pf7aKRSnVjg(bamT3sJs3Pf7aKRSnVjg_0.X + num4, bamT3sJs3Pf7aKRSnVjg_0.Y + num5),
				new bamT3sJs3Pf7aKRSnVjg(bamT3sJs3Pf7aKRSnVjg_1.X + num4, bamT3sJs3Pf7aKRSnVjg_1.Y + num5),
				new bamT3sJs3Pf7aKRSnVjg(bamT3sJs3Pf7aKRSnVjg_1.X - num4, bamT3sJs3Pf7aKRSnVjg_1.Y - num5),
				new bamT3sJs3Pf7aKRSnVjg(bamT3sJs3Pf7aKRSnVjg_0.X - num4, bamT3sJs3Pf7aKRSnVjg_0.Y - num5)
			};
		}
		return new List<bamT3sJs3Pf7aKRSnVjg>();
	}

	private static List<object> Il9ehX4RTlY(List<bamT3sJs3Pf7aKRSnVjg> list_0)
	{
		List<object> list = new List<object>(list_0.Count);
		for (int i = 0; i < list_0.Count; i++)
		{
			list.Add(new List<object>
			{
				Math.Round(list_0[i].X, 1),
				Math.Round(list_0[i].Y, 1)
			});
		}
		return list;
	}

	private static string bvjeh0OX7Tf(double double_0)
	{
		double num = double_0 / 1000.0;
		if (Math.Abs(num) >= 0.0005)
		{
			return ((num <= 0.0) ? "" : "+") + num.ToString("0.000", CultureInfo.InvariantCulture);
		}
		return "±0.000";
	}

	private static string VlMeh20g8T9(string string_0, double double_0, double double_1)
	{
		string text = (string.IsNullOrWhiteSpace(string_0) ? "D" : string_0.Trim());
		if (text.IndexOf('(') < 0)
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} ({1:0}x{2:0})", text, Math.Round(double_0), Math.Round(double_1));
		}
		return text;
	}

	private static string p3FehfAy7kH(List<bamT3sJs3Pf7aKRSnVjg> list_0, string string_0)
	{
		if (string.IsNullOrWhiteSpace(string_0))
		{
			XyaehwCxHao(list_0, out var double_, out var double_2, out var double_3, out var double_4);
			return string.Format(CultureInfo.InvariantCulture, "LỖ MỞ {0:0}x{1:0}", Math.Round(double_3 - double_), Math.Round(double_4 - double_2));
		}
		return string_0;
	}

	private static string iLOehIK3aF1(Element element_0, string string_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		if (parameter != null)
		{
			string text = parameter.AsString();
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text.Trim();
			}
		}
		ElementId typeId = element_0.GetTypeId();
		if (typeId != null && typeId != ElementId.InvalidElementId)
		{
			Element element = element_0.Document.GetElement(typeId);
			if (element != null)
			{
				Parameter parameter2 = element.get_Parameter(BuiltInParameter.WINDOW_TYPE_ID);
				if (parameter2 != null)
				{
					string text2 = parameter2.AsString();
					if (!string.IsNullOrWhiteSpace(text2))
					{
						return text2.Trim();
					}
				}
				if (!string.IsNullOrWhiteSpace(element.Name))
				{
					return element.Name.Trim();
				}
			}
		}
		return string_0 + "1";
	}

	private static double Ar1ehyLMW0c(Element element_0, object object_1, double double_0)
	{
		for (int i = 0; i < 2; i++)
		{
			Element element;
			if (i != 0)
			{
				element = ((element_0.GetTypeId() != null && element_0.GetTypeId() != ElementId.InvalidElementId) ? element_0.Document.GetElement(element_0.GetTypeId()) : null);
			}
			else
			{
				element = element_0;
			}
			if (element == null)
			{
				continue;
			}
			for (int j = 0; j < ((Array)object_1).Length; j++)
			{
				Parameter parameter = element.LookupParameter((string)((object[])object_1)[j]);
				if (parameter != null && parameter.StorageType == StorageType.Double)
				{
					double num = BridgeDocumentContext.QGVeGvTfyTK(parameter.AsDouble());
					if (num > 10.0)
					{
						return num;
					}
				}
			}
		}
		return double_0;
	}

	private static double RAjehSclZTZ(double double_0, double double_1, double double_2)
	{
		return Math.Max(double_1, Math.Min(double_2, double_0));
	}

	internal static bool eRs1txQj8CyitIvlTd2p()
	{
		return M38IDhQjWniaw4mNgktk == null;
	}
}

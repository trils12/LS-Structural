using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace HtStructural.Addin.UI.Controls;

public class FoundationRebarClassifier : IFoundationRebarClassifier
{
	private List<Rebar> hbwi8bUbuqx = new List<Rebar>();

	private List<Rebar> vVdi8v1LtQF = new List<Rebar>();

	private List<Rebar> CJni8Be28l2 = new List<Rebar>();

	private List<Rebar> labi8GEQwV6 = new List<Rebar>();

	private List<Rebar> vc5i8ho8lPS = new List<Rebar>();

	private List<Rebar> zywi8wVXmPp = new List<Rebar>();

	private static object MiAxcMQHyEXnDItyOvhv;

	public void pJFhBYxC9kg(Document document_0, View view_0, List<FamilyInstance> list_6, List<Rebar> list_7)
	{
		if (list_6 == null || !list_6.Any())
		{
			return;
		}
		hbwi8bUbuqx.Clear();
		vVdi8v1LtQF.Clear();
		CJni8Be28l2.Clear();
		labi8GEQwV6.Clear();
		vc5i8ho8lPS.Clear();
		zywi8wVXmPp.Clear();
		Log($"--- Analysis Started for {list_6.Count} Foundations ---");
		Log($"Total Input Rebars: {list_7.Count}");
		_ = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		XYZ origin = view_0.Origin;
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		foreach (Rebar item in list_7)
		{
			if (item == null)
			{
				continue;
			}
			if (view_0 != null && !item.IsUnobscuredInView(view_0))
			{
				item.SetUnobscuredInView(view_0, unobscured: true);
			}
			Parameter parameter = item.LookupParameter("@HT_RebarTag");
			if (parameter == null || parameter.StorageType != StorageType.String)
			{
				continue;
			}
			string text = parameter.AsString();
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			bool flag = true;
			string text2 = "UNKNOWN";
			string text3 = text.ToLowerInvariant().Replace("đ", "d").Replace("á", "a")
				.Replace("à", "a")
				.Replace("ả", "a")
				.Replace("ã", "a")
				.Replace("ạ", "a")
				.Replace("ắ", "a")
				.Replace("ằ", "a")
				.Replace("ẳ", "a")
				.Replace("ẵ", "a")
				.Replace("ặ", "a")
				.Replace("ă", "a")
				.Replace("ấ", "a")
				.Replace("ầ", "a")
				.Replace("ẩ", "a")
				.Replace("ẫ", "a")
				.Replace("ậ", "a")
				.Replace("â", "a")
				.Replace("é", "e")
				.Replace("è", "e")
				.Replace("ẻ", "e")
				.Replace("ẽ", "e")
				.Replace("ẹ", "e")
				.Replace("ế", "e")
				.Replace("ề", "e")
				.Replace("ể", "e")
				.Replace("ễ", "e")
				.Replace("ệ", "e")
				.Replace("ê", "e")
				.Replace("í", "i")
				.Replace("ì", "i")
				.Replace("ỉ", "i")
				.Replace("ĩ", "i")
				.Replace("ị", "i")
				.Replace("ó", "o")
				.Replace("ò", "o")
				.Replace("ỏ", "o")
				.Replace("õ", "o")
				.Replace("ọ", "o")
				.Replace("ố", "o")
				.Replace("ồ", "o")
				.Replace("ổ", "o")
				.Replace("ỗ", "o")
				.Replace("ộ", "o")
				.Replace("ô", "o")
				.Replace("ớ", "o")
				.Replace("ờ", "o")
				.Replace("ở", "o")
				.Replace("ỡ", "o")
				.Replace("ợ", "o")
				.Replace("ơ", "o")
				.Replace("ú", "u")
				.Replace("ù", "u")
				.Replace("ủ", "u")
				.Replace("ũ", "u")
				.Replace("ụ", "u")
				.Replace("ứ", "u")
				.Replace("ừ", "u")
				.Replace("ử", "u")
				.Replace("ữ", "u")
				.Replace("ự", "u")
				.Replace("ư", "u")
				.Replace("ý", "y")
				.Replace("ỳ", "y")
				.Replace("ỷ", "y")
				.Replace("ỹ", "y")
				.Replace("ỵ", "y")
				.Replace("_", "")
				.Replace(" ", "");
			if (text3.Contains("daithepgia") || text3.Contains("daithepdochong") || text3.Contains("daihong"))
			{
				text2 = "EXCLUDED_ThepGia_Dai";
			}
			else if (!text3.Contains("daichinh"))
			{
				if (!text3.Contains("daicautao"))
				{
					if (text3.Contains("thepgia") || text3.Contains("thepdochong") || text3.Contains("thephong"))
					{
						vc5i8ho8lPS.Add(item);
						text2 = "INCLUDED_SideBar_ThepGia";
					}
					else if (!text3.Contains("chutren"))
					{
						if (!text3.Contains("giacuongtren"))
						{
							if (!text3.Contains("chuduoi"))
							{
								if (!text3.Contains("giacuongduoi"))
								{
									if (!text3.Contains("banmong"))
									{
										flag = false;
										text2 = "UNHANDLED_TAG";
									}
									else
									{
										text2 = "EXCLUDED_BanMong";
									}
								}
								else
								{
									labi8GEQwV6.Add(item);
									text2 = "INCLUDED_ExtraBottom";
								}
							}
							else
							{
								vVdi8v1LtQF.Add(item);
								text2 = "INCLUDED_MainBottom";
							}
						}
						else
						{
							CJni8Be28l2.Add(item);
							text2 = "INCLUDED_ExtraTop";
						}
					}
					else
					{
						hbwi8bUbuqx.Add(item);
						text2 = "INCLUDED_MainTop";
					}
				}
				else
				{
					text2 = "EXCLUDED_DaiCauTao";
				}
			}
			else
			{
				zywi8wVXmPp.Add(item);
				text2 = "INCLUDED_Stirrup_DaiChinh";
			}
			if (flag)
			{
				hashSet.Add(item.Id);
				Log($"[v3-Strict] Bar {item.Id} | Tag='{text}' | Decision={text2}");
			}
		}
		List<Rebar> list = new List<Rebar>();
		List<Rebar> list2 = new List<Rebar>();
		foreach (Rebar item2 in list_7)
		{
			if (hashSet.Contains(item2.Id))
			{
				continue;
			}
			if (view_0 != null && !item2.IsUnobscuredInView(view_0))
			{
				item2.SetUnobscuredInView(view_0, unobscured: true);
			}
			if (!JoOi8JsIcCR(document_0, item2))
			{
				if (!AKQi8DbBNrq(item2, view_0))
				{
					Log($"Excluded non-longitudinal/cross rebar {item2.Id} from candidates.");
				}
				else
				{
					list.Add(item2);
				}
			}
			else
			{
				list2.Add(item2);
			}
		}
		Dictionary<ElementId, int> dictionary = new Dictionary<ElementId, int>();
		Dictionary<ElementId, bool> dictionary2 = new Dictionary<ElementId, bool>();
		Dictionary<ElementId, BoundingBoxXYZ> dictionary3 = new Dictionary<ElementId, BoundingBoxXYZ>();
		foreach (Rebar item3 in list)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item3).get_BoundingBox(view_0);
			if (boundingBoxXYZ != null)
			{
				dictionary3[item3.Id] = boundingBoxXYZ;
			}
		}
		foreach (FamilyInstance item4 in list_6)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item4).get_BoundingBox(view_0);
			if (boundingBoxXYZ2 == null)
			{
				continue;
			}
			List<Rebar> list3 = new List<Rebar>();
			double num = 0.5;
			double num2 = boundingBoxXYZ2.Min.X - num;
			double num3 = boundingBoxXYZ2.Max.X + num;
			double num4 = boundingBoxXYZ2.Min.Y - 0.5;
			double num5 = boundingBoxXYZ2.Max.Y + 0.5;
			double num6 = boundingBoxXYZ2.Min.Z - 0.5;
			double num7 = boundingBoxXYZ2.Max.Z + 0.5;
			foreach (Rebar item5 in list)
			{
				if (dictionary3.TryGetValue(item5.Id, out var value))
				{
					bool num8 = !(value.Max.X < num2) && value.Min.X <= num3;
					bool flag2 = !(value.Max.Y < num4) && value.Min.Y <= num5;
					bool flag3 = !(value.Max.Z < num6) && value.Min.Z <= num7;
					if (num8 & flag2 & flag3)
					{
						list3.Add(item5);
					}
				}
			}
			foreach (Rebar QtNR8BMGNQQ in list2)
			{
				if (QtNR8BMGNQQ.GetHostId() == item4.Id || !dictionary3.TryGetValue(QtNR8BMGNQQ.Id, out var value2))
				{
					continue;
				}
				bool flag4 = !(value2.Max.X < num2) && value2.Min.X <= num3;
				bool flag5 = !(value2.Max.Y < num4) && value2.Min.Y <= num5;
				bool flag6 = !(value2.Max.Z < num6) && value2.Min.Z <= num7;
				if (!(flag4 & flag5 & flag6))
				{
					if (QtNR8BMGNQQ.GetHostId() != item4.Id)
					{
						Log($"Foundation {item4.Id}: REJECTED Stirrup {QtNR8BMGNQQ.Id} (Host={QtNR8BMGNQQ.GetHostId()}). Overlap: X={flag4}, Y={flag5}, Z={flag6}. BarBB={value2.Min} to {value2.Max} vs FoundationBB={num2},{num4},{num6} to {num3},{num5},{num7}");
					}
				}
				else if (zywi8wVXmPp.Any((Rebar s) => s.Id == QtNR8BMGNQQ.Id))
				{
				}
			}
			if (!list3.Any())
			{
				continue;
			}
			Log($"Foundation {item4.Id}: Found {list3.Count} intersecting bars.");
			double num9 = double.MinValue;
			double num10 = double.MaxValue;
			bool flag7 = false;
			try
			{
				Options options = new Options
				{
					ComputeReferences = true,
					DetailLevel = ViewDetailLevel.Fine
				};
				GeometryElement geometryElement = ((Element)item4).get_Geometry(options);
				if (geometryElement != null)
				{
					Solid solid = (from s in geometryElement.OfType<Solid>()
						orderby s.Volume descending
						select s).FirstOrDefault();
					if (solid != null)
					{
						foreach (Edge edge in solid.Edges)
						{
							foreach (XYZ item6 in edge.Tessellate())
							{
								double num11 = (item6 - origin).DotProduct(upDirection);
								if (!(num11 <= num9))
								{
									num9 = num11;
								}
								if (num11 < num10)
								{
									num10 = num11;
								}
							}
						}
						flag7 = true;
					}
				}
			}
			catch
			{
			}
			if (!flag7)
			{
				num9 = boundingBoxXYZ2.Max.Y;
				num10 = boundingBoxXYZ2.Min.Y;
				flag7 = true;
			}
			double num12 = (num9 + num10) / 2.0;
			List<object> list4 = new List<object>();
			List<object> list5 = new List<object>();
			foreach (Rebar item7 in list3)
			{
				double num13 = gg1i8ZQULU3(item7, view_0, boundingBoxXYZ2.Min.X, boundingBoxXYZ2.Max.X);
				if (num13 <= num12)
				{
					list5.Add(new
					{
						Bar = item7,
						Y = num13
					});
				}
				else
				{
					list4.Add(new
					{
						Bar = item7,
						Y = num13
					});
				}
			}
			double double_ = 25.0 / 762.0;
			if (list4.Any())
			{
				List<List<object>> list6 = C5Si8RcBoru(list4, double_, bool_0: true);
				for (int num14 = 0; num14 < list6.Count; num14++)
				{
					foreach (dynamic item8 in list6[num14])
					{
						Rebar rebar = item8.Bar;
						double num15 = boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X;
						double num16 = num9 - num10;
						double num17 = (double)((dynamic)list6[0][0]).Y;
						double num18 = Math.Abs((double)item8.Y - num17);
						bool num19 = !(num16 <= 0.0) && num18 < num16 * 0.25;
						BoundingBoxXYZ boundingBoxXYZ3 = ((Element)rebar).get_BoundingBox(view_0);
						bool flag8 = false;
						if (boundingBoxXYZ3 != null && num15 > 0.1)
						{
							flag8 = boundingBoxXYZ3.Max.X - boundingBoxXYZ3.Min.X < num15 * 0.85;
						}
						int int_ = (num19 ? (flag8 ? 1 : 0) : 2);
						KoAi83hZtd5(dictionary, rebar.Id, int_);
						dictionary2[rebar.Id] = true;
					}
				}
			}
			if (!list5.Any())
			{
				continue;
			}
			List<List<object>> list7 = C5Si8RcBoru(list5, double_, bool_0: false);
			for (int num20 = 0; num20 < list7.Count; num20++)
			{
				foreach (dynamic item9 in list7[num20])
				{
					Rebar rebar2 = item9.Bar;
					double num21 = boundingBoxXYZ2.Max.X - boundingBoxXYZ2.Min.X;
					double num22 = num9 - num10;
					double num23 = (double)((dynamic)list7[0][0]).Y;
					double num24 = Math.Abs((double)item9.Y - num23);
					bool num25 = !(num22 <= 0.0) && num24 < num22 * 0.25;
					BoundingBoxXYZ boundingBoxXYZ4 = ((Element)rebar2).get_BoundingBox(view_0);
					bool flag9 = false;
					if (boundingBoxXYZ4 != null && num21 > 0.1)
					{
						flag9 = boundingBoxXYZ4.Max.X - boundingBoxXYZ4.Min.X < num21 * 0.85;
					}
					int int_2 = (num25 ? (flag9 ? 1 : 0) : 2);
					KoAi83hZtd5(dictionary, rebar2.Id, int_2);
					if (!dictionary2.ContainsKey(rebar2.Id))
					{
						dictionary2[rebar2.Id] = false;
					}
				}
			}
		}
		foreach (Rebar item10 in list)
		{
			if (!dictionary.ContainsKey(item10.Id))
			{
				continue;
			}
			int num26 = dictionary[item10.Id];
			if (dictionary2.ContainsKey(item10.Id) && !dictionary2[item10.Id])
			{
				switch (num26)
				{
				default:
					vc5i8ho8lPS.Add(item10);
					break;
				case 0:
					vVdi8v1LtQF.Add(item10);
					break;
				case 1:
					labi8GEQwV6.Add(item10);
					break;
				}
			}
			else
			{
				switch (num26)
				{
				default:
					vc5i8ho8lPS.Add(item10);
					break;
				case 0:
					hbwi8bUbuqx.Add(item10);
					break;
				case 1:
					CJni8Be28l2.Add(item10);
					break;
				}
			}
		}
		hbwi8bUbuqx = hbwi8bUbuqx.OrderByDescending((Rebar b) => gg1i8ZQULU3(b, view_0)).ToList();
		vVdi8v1LtQF = vVdi8v1LtQF.OrderBy((Rebar b) => gg1i8ZQULU3(b, view_0)).ToList();
		CJni8Be28l2 = CJni8Be28l2.OrderByDescending((Rebar b) => gg1i8ZQULU3(b, view_0)).ToList();
		labi8GEQwV6 = labi8GEQwV6.OrderBy((Rebar b) => gg1i8ZQULU3(b, view_0)).ToList();
		vc5i8ho8lPS = vc5i8ho8lPS.OrderByDescending((Rebar b) => gg1i8ZQULU3(b, view_0)).ToList();
	}

	private void KoAi83hZtd5(Dictionary<ElementId, int> dictionary_0, ElementId elementId_0, int int_0)
	{
		if (dictionary_0.ContainsKey(elementId_0))
		{
			if (int_0 < dictionary_0[elementId_0])
			{
				dictionary_0[elementId_0] = int_0;
			}
		}
		else
		{
			dictionary_0[elementId_0] = int_0;
		}
	}

	private double gg1i8ZQULU3(Rebar rebar_0, View view_0, double double_0 = double.MinValue, double double_1 = double.MaxValue)
	{
		try
		{
			IList<Curve> list = rebar_0.GetShapeDrivenAccessor().ComputeDrivingCurves();
			if (list == null || list.Count == 0)
			{
				list = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			}
			if (list != null)
			{
				double num = 0.0;
				int num2 = 0;
				foreach (Curve item in list)
				{
					XYZ endPoint = item.GetEndPoint(0);
					XYZ endPoint2 = item.GetEndPoint(1);
					XYZ xYZ = OUXi8PlUto6(view_0, endPoint);
					XYZ xYZ2 = OUXi8PlUto6(view_0, endPoint2);
					double val = Math.Min(xYZ.X, xYZ2.X);
					double val2 = Math.Max(xYZ.X, xYZ2.X);
					if (!(Math.Max(double_0, val) > Math.Min(double_1, val2)))
					{
						double num3 = Math.Abs(xYZ.X - xYZ2.X);
						double num4 = Math.Abs(xYZ.Y - xYZ2.Y);
						if (num3 >= num4)
						{
							num += (xYZ.Y + xYZ2.Y) / 2.0;
							num2++;
						}
					}
				}
				if (num2 > 0)
				{
					return num / (double)num2;
				}
			}
		}
		catch
		{
		}
		BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
		if (boundingBoxXYZ == null)
		{
			return 0.0;
		}
		return (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) / 2.0;
	}

	private XYZ OUXi8PlUto6(View view_0, XYZ xyz_0)
	{
		XYZ origin = view_0.Origin;
		XYZ viewDirection = view_0.ViewDirection;
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		XYZ xYZ = xyz_0 - origin;
		return new XYZ(xYZ.DotProduct(rightDirection), xYZ.DotProduct(upDirection), xYZ.DotProduct(viewDirection));
	}

	private List<List<dynamic>> C5Si8RcBoru(List<dynamic> bars, double double_0, bool bool_0)
	{
		List<List<object>> list = new List<List<object>>();
		if (bars.Any())
		{
			List<object> list2 = ((!bool_0) ? bars.OrderBy((dynamic b) => (double)b.Y).ToList() : bars.OrderByDescending((dynamic b) => (double)b.Y).ToList());
			List<object> list3 = new List<object>();
			list3.Add((dynamic)list2[0]);
			List<object> list4 = list3;
			double num = (double)((dynamic)list2[0]).Y;
			for (int num2 = 1; num2 < list2.Count; num2++)
			{
				double num3 = (double)((dynamic)list2[num2]).Y;
				if (Math.Abs(num3 - num) > double_0)
				{
					list.Add(list4);
					list3 = new List<object>();
					list3.Add((dynamic)list2[num2]);
					list4 = list3;
					num = num3;
				}
				else
				{
					list4.Add((dynamic)list2[num2]);
				}
			}
			list.Add(list4);
			return list;
		}
		return list;
	}

	private void Log(string msg)
	{
		try
		{
			string text = "C:\\Temp";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			File.AppendAllText(Path.Combine(text, "HtRebarMcdLog.txt"), msg + Environment.NewLine);
		}
		catch
		{
		}
	}

	private bool JoOi8JsIcCR(Document document_0, Rebar rebar_0)
	{
		try
		{
			return document_0.GetElement(rebar_0.GetShapeId()) is RebarShape rebarShape && rebarShape.RebarStyle == RebarStyle.StirrupTie;
		}
		catch
		{
			return false;
		}
	}

	private bool AKQi8DbBNrq(Rebar rebar_0, View view_0)
	{
		try
		{
			IList<Curve> list = null;
			if (rebar_0.IsRebarShapeDriven())
			{
				try
				{
					list = rebar_0.GetShapeDrivenAccessor().ComputeDrivingCurves();
				}
				catch
				{
				}
			}
			if (list == null || list.Count == 0)
			{
				list = rebar_0.GetCenterlineCurves(true, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			}
			if (list != null && list.Count > 0)
			{
				Curve curve = list.OrderByDescending((Curve c) => c.Length).FirstOrDefault();
				if (curve != null)
				{
					if (Math.Abs((curve.GetEndPoint(1) - curve.GetEndPoint(0)).Normalize().DotProduct(view_0.RightDirection)) >= 0.6)
					{
						if (Math.Abs((curve.GetEndPoint(1) - curve.GetEndPoint(0)).DotProduct(view_0.RightDirection)) >= 1.6404199475065617)
						{
							return true;
						}
						return false;
					}
					return false;
				}
			}
		}
		catch
		{
		}
		return true;
	}

	public List<Rebar> cphhBdPiyuy()
	{
		return hbwi8bUbuqx;
	}

	public List<Rebar> G4bhBp61Mmi()
	{
		return vVdi8v1LtQF;
	}

	public List<Rebar> lwqhBtGZ8W5()
	{
		return CJni8Be28l2;
	}

	public List<Rebar> uQahBzFSEPR()
	{
		return labi8GEQwV6;
	}

	public List<Rebar> hMShGVoo0Z5()
	{
		return vc5i8ho8lPS;
	}

	public List<Rebar> YB8hGnRZGGE()
	{
		return zywi8wVXmPp;
	}

	internal static bool yJPK7yQHSKnRpZOb9mbo()
	{
		return MiAxcMQHyEXnDItyOvhv == null;
	}
}

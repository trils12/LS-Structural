using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.AnalyticalCauThang;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Parameter = Autodesk.Revit.DB.Parameter;

public class AnalyticalExportService
{
	private readonly Document l4rjTzTcNEw;

	internal static object m5vEwY627ftFkHL7lCs0;

	public AnalyticalExportService(Document document_1)
	{
		l4rjTzTcNEw = document_1 ?? throw new ArgumentNullException("doc");
	}

	public List<ElementId> eddjToJcnY9(XYZ xyz_0, int int_0, bool bool_0, double double_0, double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8, double double_9, bool bool_1, bool bool_2, bool bool_3, ElementId elementId_0, ElementId elementId_1, ElementId elementId_2, double double_10 = 0.0, double double_11 = 0.0, double double_12 = 0.0, double double_13 = 2.2, double double_14 = 1.5, double double_15 = 3.0, double double_16 = 1.0, double double_17 = 1.0, ElementId elementId_3 = null, ElementId elementId_4 = null, bool bool_4 = false, double double_18 = 0.0, double double_19 = 0.0, double double_20 = 0.0, double double_21 = 0.0)
	{
		List<ElementId> list = new List<ElementId>();
		if (l4rjTzTcNEw == null || xyz_0 == null)
		{
			return list;
		}
		double num = UnitUtils.ConvertToInternalUnits(double_0, UnitTypeId.Millimeters);
		double num2 = UnitUtils.ConvertToInternalUnits(double_1, UnitTypeId.Millimeters);
		double num3 = UnitUtils.ConvertToInternalUnits(double_2, UnitTypeId.Millimeters);
		double num4 = UnitUtils.ConvertToInternalUnits(double_3, UnitTypeId.Millimeters);
		double num5 = UnitUtils.ConvertToInternalUnits(double_4, UnitTypeId.Millimeters);
		double num6 = UnitUtils.ConvertToInternalUnits(double_5, UnitTypeId.Millimeters);
		double num7 = UnitUtils.ConvertToInternalUnits((double_18 <= 0.0) ? double_5 : double_18, UnitTypeId.Millimeters);
		double num8 = UnitUtils.ConvertToInternalUnits(double_6, UnitTypeId.Millimeters);
		double num9 = UnitUtils.ConvertToInternalUnits(double_7, UnitTypeId.Millimeters);
		double num10 = Math.Max(0.3, (num2 - num8) / 2.0);
		double num11 = ((double_10 <= 0.0) ? num10 : UnitUtils.ConvertToInternalUnits(double_10, UnitTypeId.Millimeters));
		double num12;
		if (double_11 <= 0.0)
		{
			num12 = ((!bool_0) ? Math.Max(0.1, num4 - num9) : Math.Max(num10, num2 - num8 - num11));
		}
		else
		{
			num12 = UnitUtils.ConvertToInternalUnits(double_11, UnitTypeId.Millimeters);
		}
		double num13 = ((double_12 <= 0.0) ? Math.Max(num10, num2 - num8 - num11) : UnitUtils.ConvertToInternalUnits(double_12, UnitTypeId.Millimeters));
		double num14 = ((double_20 <= 0.0) ? num11 : UnitUtils.ConvertToInternalUnits(double_20, UnitTypeId.Millimeters));
		if (!(num11 > 0.0) || num12 <= 0.0 || (!bool_0 && num13 <= 0.0) || (bool_4 && num14 <= 0.0))
		{
			throw new ArgumentException("Kích thước bề rộng vế thang không hợp lệ. Vui lòng kiểm tra lại.");
		}
		double num15 = 0.0;
		List<List<XYZ>> list2 = new List<List<XYZ>>();
		if (!bool_0)
		{
			if (!bool_4)
			{
				double z = num15 + num5;
				double z2 = num15 + num6;
				double z3 = num15 + num3;
				double x = num - num12;
				list2.Add(new List<XYZ>
				{
					new XYZ(0.0, 0.0, num15),
					new XYZ(num - num4, 0.0, z),
					new XYZ(num - num4, num11, z),
					new XYZ(0.0, num11, num15)
				});
				list2.Add(new List<XYZ>
				{
					new XYZ(num - num4, 0.0, z),
					new XYZ(num, 0.0, z),
					new XYZ(num, num11, z),
					new XYZ(num - num4, num11, z)
				});
				list2.Add(new List<XYZ>
				{
					new XYZ(x, num11, z),
					new XYZ(num, num11, z),
					new XYZ(num, num2 - num13, z2),
					new XYZ(x, num2 - num13, z2)
				});
				list2.Add(new List<XYZ>
				{
					new XYZ(num - num4, num2 - num13, z2),
					new XYZ(num, num2 - num13, z2),
					new XYZ(num, num2, z2),
					new XYZ(num - num4, num2, z2)
				});
				list2.Add(new List<XYZ>
				{
					new XYZ(num - num4, num2 - num13, z2),
					new XYZ(0.0, num2 - num13, z3),
					new XYZ(0.0, num2, z3),
					new XYZ(num - num4, num2, z2)
				});
			}
			else
			{
				double z4 = num15 + num5;
				double z5 = num15 + num6;
				double z6 = num15 + num7;
				double z7 = num15 + num3;
				double num16 = ((double_19 <= 0.0) ? Math.Max(0.5, num - num4) : UnitUtils.ConvertToInternalUnits(double_19, UnitTypeId.Millimeters));
				double num17 = ((double_21 <= 0.0) ? Math.Max(0.5, num2 - num13) : UnitUtils.ConvertToInternalUnits(double_21, UnitTypeId.Millimeters));
				double num18 = num16 + num4;
				double num19 = Math.Max(num11 + 0.3, num2 - num13);
				double y = num19 + num13;
				double num20 = Math.Max(num, num4 + num14 + 0.3);
				double num21 = num18 - num20;
				double y2 = num19 - num17;
				list2.Add(new List<XYZ>
				{
					new XYZ(0.0, 0.0, num15),
					new XYZ(num16, 0.0, z4),
					new XYZ(num16, num11, z4),
					new XYZ(0.0, num11, num15)
				});
				list2.Add(new List<XYZ>
				{
					new XYZ(num16, 0.0, z4),
					new XYZ(num18, 0.0, z4),
					new XYZ(num18, num11, z4),
					new XYZ(num16, num11, z4)
				});
				list2.Add(new List<XYZ>
				{
					new XYZ(num18 - num12, num11, z4),
					new XYZ(num18, num11, z4),
					new XYZ(num18, num19, z5),
					new XYZ(num18 - num12, num19, z5)
				});
				list2.Add(new List<XYZ>
				{
					new XYZ(num18 - num4, num19, z5),
					new XYZ(num18, num19, z5),
					new XYZ(num18, y, z5),
					new XYZ(num18 - num4, y, z5)
				});
				list2.Add(new List<XYZ>
				{
					new XYZ(num18 - num4, num19, z5),
					new XYZ(num18 - num4, y, z5),
					new XYZ(num21 + num14, y, z6),
					new XYZ(num21 + num14, num19, z6)
				});
				list2.Add(new List<XYZ>
				{
					new XYZ(num21, num19, z6),
					new XYZ(num21 + num14, num19, z6),
					new XYZ(num21 + num14, y, z6),
					new XYZ(num21, y, z6)
				});
				list2.Add(new List<XYZ>
				{
					new XYZ(num21, num19, z6),
					new XYZ(num21 + num14, num19, z6),
					new XYZ(num21 + num14, y2, z7),
					new XYZ(num21, y2, z7)
				});
			}
		}
		else
		{
			double z8 = num15 + num5;
			double z9 = num15 + num3;
			list2.Add(new List<XYZ>
			{
				new XYZ(0.0, 0.0, num15),
				new XYZ(num - num4, 0.0, z8),
				new XYZ(num - num4, num11, z8),
				new XYZ(0.0, num11, num15)
			});
			list2.Add(new List<XYZ>
			{
				new XYZ(num - num4, 0.0, z8),
				new XYZ(num, 0.0, z8),
				new XYZ(num, num2, z8),
				new XYZ(num - num4, num2, z8)
			});
			list2.Add(new List<XYZ>
			{
				new XYZ(num - num4, num2 - num12, z8),
				new XYZ(0.0, num2 - num12, z9),
				new XYZ(0.0, num2, z9),
				new XYZ(num - num4, num2, z8)
			});
		}
		AreaLoadType symbol = new FilteredElementCollector(l4rjTzTcNEw).OfClass(typeof(AreaLoadType)).Cast<AreaLoadType>().FirstOrDefault();
		ElementId elementId = wFMjTkpe6eq(elementId_3, bool_0: true);
		ElementId elementId2 = wFMjTkpe6eq(elementId_4, bool_0: false);
		using Transaction transaction = new Transaction(l4rjTzTcNEw, "Dựng Analytical Model & Gán Tải Cầu Thang");
		transaction.Start();
		int num22 = 0;
		foreach (List<XYZ> item in list2)
		{
			num22++;
			List<XYZ> list3 = new List<XYZ>();
			foreach (XYZ item2 in item)
			{
				list3.Add(t3djTtiNTBf(item2, int_0, num, num2, xyz_0));
			}
			CurveLoop curveLoop = new CurveLoop();
			for (int i = 0; i < 4; i++)
			{
				XYZ xYZ = list3[i];
				XYZ xYZ2 = list3[(i + 1) % 4];
				if (!(xYZ.DistanceTo(xYZ2) <= 0.01))
				{
					curveLoop.Append(Line.CreateBound(xYZ, xYZ2));
				}
			}
			if (curveLoop.IsOpen())
			{
				AnalyticalStairsLogger.VZ8jR5rb52S($"-> BO QUA AnalyticalPanel {num22} do CurveLoop mo hoac loi hinh hoc.");
				continue;
			}
			AnalyticalPanel analyticalPanel = AnalyticalPanel.Create(l4rjTzTcNEw, curveLoop);
			list.Add(analyticalPanel.Id);
			((Element)analyticalPanel).get_Parameter(BuiltInParameter.ANALYTICAL_ELEMENT_STRUCTURAL_ROLE)?.Set(5);
			if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
			{
				analyticalPanel.MaterialId = elementId_0;
			}
			bool flag;
			double value = ((!(flag = (bool_0 ? (num22 == 2) : ((!bool_4) ? (num22 == 2 || num22 == 4) : (num22 == 2 || num22 == 4 || num22 == 6))))) ? double_8 : double_9);
			((Element)analyticalPanel).get_Parameter(BuiltInParameter.ANALYTICAL_PANEL_THICKNESS)?.Set(UnitUtils.ConvertToInternalUnits(value, UnitTypeId.Millimeters));
			double num23 = Math.Round(((!flag) ? double_13 : double_14) * double_16, 3);
			double num24 = Math.Round(double_15 * double_17, 3);
			if (!(num23 <= 0.0))
			{
				try
				{
					double z10 = UnitUtils.ConvertToInternalUnits(0.0 - num23, UnitTypeId.KilonewtonsPerSquareMeter);
					AreaLoad areaLoad = AreaLoad.Create(l4rjTzTcNEw, analyticalPanel.Id, new XYZ(0.0, 0.0, z10), symbol);
					if (areaLoad != null)
					{
						list.Add(areaLoad.Id);
						if (elementId != null && elementId != ElementId.InvalidElementId)
						{
							Parameter parameter = ((Element)areaLoad).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(elementId);
							}
						}
						Parameter parameter2 = ((Element)areaLoad).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						if (parameter2 != null && !parameter2.IsReadOnly)
						{
							parameter2.Set((!flag) ? $"Stair Flight DL: {num23:F2} kN/m2" : $"Stair Landing DL: {num23:F2} kN/m2");
						}
					}
				}
				catch (Exception ex)
				{
					AnalyticalStairsLogger.VZ8jR5rb52S($"-> Canh bao gan Tinh tai Panel {num22}: {ex.Message}");
				}
			}
			if (!(num24 <= 0.0))
			{
				try
				{
					double z11 = UnitUtils.ConvertToInternalUnits(0.0 - num24, UnitTypeId.KilonewtonsPerSquareMeter);
					AreaLoad areaLoad2 = AreaLoad.Create(l4rjTzTcNEw, analyticalPanel.Id, new XYZ(0.0, 0.0, z11), symbol);
					if (areaLoad2 != null)
					{
						list.Add(areaLoad2.Id);
						if (elementId2 != null && elementId2 != ElementId.InvalidElementId)
						{
							Parameter parameter3 = ((Element)areaLoad2).get_Parameter(BuiltInParameter.LOAD_CASE_ID);
							if (parameter3 != null && !parameter3.IsReadOnly)
							{
								parameter3.Set(elementId2);
							}
						}
						Parameter parameter4 = ((Element)areaLoad2).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
						if (parameter4 != null && !parameter4.IsReadOnly)
						{
							parameter4.Set($"Stair LL: {num24:F2} kN/m2");
						}
					}
				}
				catch (Exception ex2)
				{
					AnalyticalStairsLogger.VZ8jR5rb52S($"-> Canh bao gan Hoat tai Panel {num22}: {ex2.Message}");
				}
			}
			AnalyticalStairsLogger.VZ8jR5rb52S($"-> Da dung AnalyticalPanel {num22} va gan tai (DL={num23}, LL={num24} kN/m2) thanh cong!");
		}
		if (bool_1 | bool_2 | bool_3)
		{
			List<Curve> list4 = new List<Curve>();
			List<XYZ> list5 = new List<XYZ>();
			if (!bool_0)
			{
				if (!bool_4)
				{
					XYZ xYZ3 = new XYZ(num, 0.0, num15 + num5);
					XYZ endpoint = new XYZ(num, num11, num15 + num5);
					list4.Add(Line.CreateBound(xYZ3, endpoint));
					XYZ endpoint2 = new XYZ(num, num2 - num13, num15 + num6);
					XYZ xYZ4 = new XYZ(num, num2, num15 + num6);
					list4.Add(Line.CreateBound(endpoint2, xYZ4));
					list5.AddRange(new XYZ[2] { xYZ3, xYZ4 });
				}
				else
				{
					double num25 = ((double_19 <= 0.0) ? Math.Max(0.5, num - num4) : UnitUtils.ConvertToInternalUnits(double_19, UnitTypeId.Millimeters)) + num4;
					double num26 = Math.Max(num11 + 0.3, num2 - num13);
					double y3 = num26 + num13;
					double num27 = Math.Max(num, num4 + num14 + 0.3);
					double num28 = num25 - num27;
					XYZ xYZ5 = new XYZ(num25, 0.0, num15 + num5);
					XYZ endpoint3 = new XYZ(num25, num11, num15 + num5);
					list4.Add(Line.CreateBound(xYZ5, endpoint3));
					XYZ endpoint4 = new XYZ(num25, num26, num15 + num6);
					XYZ xYZ6 = new XYZ(num25, y3, num15 + num6);
					list4.Add(Line.CreateBound(endpoint4, xYZ6));
					XYZ endpoint5 = new XYZ(num28 + num14, y3, num15 + num7);
					XYZ xYZ7 = new XYZ(num28, y3, num15 + num7);
					list4.Add(Line.CreateBound(endpoint5, xYZ7));
					list5.AddRange(new XYZ[3] { xYZ5, xYZ6, xYZ7 });
				}
			}
			else
			{
				XYZ xYZ8 = new XYZ(num, 0.0, num15 + num5);
				XYZ xYZ9 = new XYZ(num, num2, num15 + num5);
				list4.Add(Line.CreateBound(xYZ8, xYZ9));
				list5.AddRange(new XYZ[2] { xYZ8, xYZ9 });
			}
			if (bool_2)
			{
				foreach (Curve item3 in list4)
				{
					XYZ endpoint6 = t3djTtiNTBf(item3.GetEndPoint(0), int_0, num, num2, xyz_0);
					XYZ endpoint7 = t3djTtiNTBf(item3.GetEndPoint(1), int_0, num, num2, xyz_0);
					Line curve = Line.CreateBound(endpoint6, endpoint7);
					AnalyticalMember analyticalMember = AnalyticalMember.Create(l4rjTzTcNEw, curve);
					list.Add(analyticalMember.Id);
					((Element)analyticalMember).get_Parameter(BuiltInParameter.ANALYTICAL_ELEMENT_STRUCTURAL_ROLE)?.Set(0);
					if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
					{
						analyticalMember.MaterialId = elementId_0;
					}
					if (elementId_1 != null && elementId_1 != ElementId.InvalidElementId)
					{
						analyticalMember.SectionTypeId = elementId_1;
					}
				}
			}
			if (bool_1)
			{
				foreach (XYZ item4 in list5)
				{
					XYZ xyz_1 = new XYZ(item4.X, item4.Y, num15);
					XYZ endpoint8 = t3djTtiNTBf(xyz_1, int_0, num, num2, xyz_0);
					XYZ endpoint9 = t3djTtiNTBf(item4, int_0, num, num2, xyz_0);
					Line curve2 = Line.CreateBound(endpoint8, endpoint9);
					AnalyticalMember analyticalMember2 = AnalyticalMember.Create(l4rjTzTcNEw, curve2);
					list.Add(analyticalMember2.Id);
					((Element)analyticalMember2).get_Parameter(BuiltInParameter.ANALYTICAL_ELEMENT_STRUCTURAL_ROLE)?.Set(1);
					if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
					{
						analyticalMember2.MaterialId = elementId_0;
					}
					if (elementId_2 != null && elementId_2 != ElementId.InvalidElementId)
					{
						analyticalMember2.SectionTypeId = elementId_2;
					}
				}
			}
			if (bool_3)
			{
				List<Curve> list6 = new List<Curve>();
				if (!bool_0)
				{
					if (!bool_4)
					{
						XYZ endpoint10 = new XYZ(num, num11, num15 + num5);
						XYZ endpoint11 = new XYZ(num, num2 - num13, num15 + num6);
						list6.Add(Line.CreateBound(endpoint10, endpoint11));
					}
					else
					{
						double num29 = ((double_19 <= 0.0) ? Math.Max(0.5, num - num4) : UnitUtils.ConvertToInternalUnits(double_19, UnitTypeId.Millimeters)) + num4;
						double num30 = Math.Max(num11 + 0.3, num2 - num13);
						double y4 = num30 + num13;
						double num31 = Math.Max(num, num4 + num14 + 0.3);
						double num32 = num29 - num31;
						XYZ xYZ10 = new XYZ(num29, num11, num15 + num5);
						XYZ xYZ11 = new XYZ(num29, num30, num15 + num6);
						if (!(xYZ10.DistanceTo(xYZ11) <= 0.05))
						{
							list6.Add(Line.CreateBound(xYZ10, xYZ11));
						}
						XYZ xYZ12 = new XYZ(num29 - num4, y4, num15 + num6);
						XYZ xYZ13 = new XYZ(num32 + num14, y4, num15 + num7);
						if (xYZ12.DistanceTo(xYZ13) > 0.05)
						{
							list6.Add(Line.CreateBound(xYZ12, xYZ13));
						}
					}
				}
				else
				{
					XYZ endpoint12 = new XYZ(0.0, 0.0, num15);
					XYZ endpoint13 = new XYZ(num - num4, 0.0, num15 + num5);
					list6.Add(Line.CreateBound(endpoint12, endpoint13));
					XYZ endpoint14 = new XYZ(0.0, num2, num15 + num3);
					XYZ endpoint15 = new XYZ(num - num4, num2, num15 + num5);
					list6.Add(Line.CreateBound(endpoint15, endpoint14));
				}
				foreach (Curve item5 in list6)
				{
					XYZ endpoint16 = t3djTtiNTBf(item5.GetEndPoint(0), int_0, num, num2, xyz_0);
					XYZ endpoint17 = t3djTtiNTBf(item5.GetEndPoint(1), int_0, num, num2, xyz_0);
					Line curve3 = Line.CreateBound(endpoint16, endpoint17);
					AnalyticalMember analyticalMember3 = AnalyticalMember.Create(l4rjTzTcNEw, curve3);
					list.Add(analyticalMember3.Id);
					((Element)analyticalMember3).get_Parameter(BuiltInParameter.ANALYTICAL_ELEMENT_STRUCTURAL_ROLE)?.Set(0);
					if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
					{
						analyticalMember3.MaterialId = elementId_0;
					}
					if (elementId_1 != null && elementId_1 != ElementId.InvalidElementId)
					{
						analyticalMember3.SectionTypeId = elementId_1;
					}
				}
			}
		}
		transaction.Commit();
		return list;
	}

	private ElementId wFMjTkpe6eq(ElementId elementId_0, bool bool_0)
	{
		if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId && l4rjTzTcNEw.GetElement(elementId_0) is LoadCase)
		{
			return elementId_0;
		}
		List<LoadCase> list = new FilteredElementCollector(l4rjTzTcNEw).OfClass(typeof(LoadCase)).Cast<LoadCase>().ToList();
		if (list.Count != 0)
		{
			if (!bool_0)
			{
				return (list.FirstOrDefault((LoadCase lc) => lc.Name.IndexOf("LL", StringComparison.OrdinalIgnoreCase) >= 0 || lc.Name.IndexOf("Live", StringComparison.OrdinalIgnoreCase) >= 0 || lc.Name.IndexOf("Hoạt", StringComparison.OrdinalIgnoreCase) >= 0 || lc.Name.IndexOf("Hoat", StringComparison.OrdinalIgnoreCase) >= 0) ?? ((list.Count > 1) ? list[1] : list.First())).Id;
			}
			return (list.FirstOrDefault((LoadCase lc) => lc.Name.IndexOf("DL", StringComparison.OrdinalIgnoreCase) >= 0 || lc.Name.IndexOf("Dead", StringComparison.OrdinalIgnoreCase) >= 0 || lc.Name.IndexOf("Tĩnh", StringComparison.OrdinalIgnoreCase) >= 0 || lc.Name.IndexOf("Tinh", StringComparison.OrdinalIgnoreCase) >= 0 || lc.Name.IndexOf("SDL", StringComparison.OrdinalIgnoreCase) >= 0) ?? list.First()).Id;
		}
		return ElementId.InvalidElementId;
	}

	public EtabsExportData Nv0jTADU9ok(ICollection<ElementId> icollection_0, double double_0, string string_0, double double_1, double double_2, double double_3, double double_4, double double_5, string string_1, string string_2)
	{
		EtabsExportData etabsExportData = new EtabsCollector(l4rjTzTcNEw).hBAjRpcMReJ(icollection_0);
		string text = (string.IsNullOrWhiteSpace(string_0) ? "B25" : string_0);
		string zNDBNH4I1X5 = (string.IsNullOrWhiteSpace(string_1) ? "DL1" : string_1);
		string enBBNUQjM7C = (string.IsNullOrWhiteSpace(string_2) ? "LL1" : string_2);
		if (etabsExportData.Stories == null || etabsExportData.Stories.Count == 0)
		{
			double num = Math.Max(3.0, Math.Round(double_0 / 1000.0, 3));
			etabsExportData.Stories = new List<EtabsStoryInfo>
			{
				new EtabsStoryInfo
				{
					Name = "Base",
					Elevation = 0.0,
					Height = 0.0,
					IsBase = true
				},
				new EtabsStoryInfo
				{
					Name = "Story1",
					Elevation = num,
					Height = num,
					IsBase = false
				}
			};
		}
		if (etabsExportData.Materials == null)
		{
			etabsExportData.Materials = new List<EtabsMaterialInfo>();
		}
		if (etabsExportData.Materials.Count != 0)
		{
			foreach (EtabsMaterialInfo material in etabsExportData.Materials)
			{
				if (!(material.E > 0.0))
				{
					material.E = 30000000.0;
				}
				if (!(material.Poisson > 0.0))
				{
					material.Poisson = 0.2;
				}
				if (!(material.UnitWeight > 0.0))
				{
					material.UnitWeight = 24.5;
				}
				if (material.Fc <= 0.0 && material.Type == "Concrete")
				{
					material.Fc = 25.0;
				}
			}
			text = etabsExportData.Materials[0].Name;
		}
		else
		{
			etabsExportData.Materials.Add(new EtabsMaterialInfo
			{
				Name = text,
				Type = "Concrete",
				E = 30000000.0,
				Poisson = 0.2,
				UnitWeight = 24.5,
				Fc = 25.0
			});
		}
		if (etabsExportData.AreaSections != null)
		{
			foreach (EtabsAreaSectionInfo areaSection in etabsExportData.AreaSections)
			{
				if (string.IsNullOrWhiteSpace(areaSection.MaterialName) || areaSection.MaterialName == "Default")
				{
					areaSection.MaterialName = text;
				}
			}
		}
		if (etabsExportData.FrameSections != null)
		{
			foreach (EtabsSectionInfo frameSection in etabsExportData.FrameSections)
			{
				if (string.IsNullOrWhiteSpace(frameSection.MaterialName) || frameSection.MaterialName == "Default")
				{
					frameSection.MaterialName = text;
				}
				if (!(frameSection.Width > 0.0))
				{
					frameSection.Width = 0.2;
				}
				if (!(frameSection.Height > 0.0))
				{
					frameSection.Height = 0.35;
				}
				if (frameSection.ShapeType == "General")
				{
					frameSection.ShapeType = "Rectangular";
				}
			}
		}
		if (etabsExportData.LoadCases == null)
		{
			etabsExportData.LoadCases = new List<EtabsLoadCaseInfo>();
		}
		if (!etabsExportData.LoadCases.Any((EtabsLoadCaseInfo c) => string.Equals(c.Name, zNDBNH4I1X5, StringComparison.OrdinalIgnoreCase)))
		{
			etabsExportData.LoadCases.Add(new EtabsLoadCaseInfo
			{
				Name = zNDBNH4I1X5,
				LoadType = "Dead",
				SelfWeightMultiplier = 1.0
			});
		}
		if (!etabsExportData.LoadCases.Any((EtabsLoadCaseInfo c) => string.Equals(c.Name, enBBNUQjM7C, StringComparison.OrdinalIgnoreCase)))
		{
			etabsExportData.LoadCases.Add(new EtabsLoadCaseInfo
			{
				Name = enBBNUQjM7C,
				LoadType = "Live",
				SelfWeightMultiplier = 0.0
			});
		}
		if (etabsExportData.LoadAssignments == null)
		{
			etabsExportData.LoadAssignments = new List<EtabsLoadAssignment>();
		}
		if (etabsExportData.LoadAssignments.Count == 0 && etabsExportData.Areas != null && etabsExportData.Areas.Count > 0)
		{
			for (int num2 = 0; num2 < etabsExportData.Areas.Count; num2++)
			{
				EtabsAreaInfo etabsAreaInfo = etabsExportData.Areas[num2];
				bool flag = false;
				if (etabsAreaInfo.Z != null && etabsAreaInfo.Z.Length >= 3)
				{
					double num3 = etabsAreaInfo.Z.Min();
					flag = Math.Abs(etabsAreaInfo.Z.Max() - num3) < 0.01;
				}
				double num4 = Math.Round(((!flag) ? double_1 : double_2) * double_4, 3);
				double num5 = Math.Round(double_3 * double_5, 3);
				if (!(num4 <= 0.0))
				{
					etabsExportData.LoadAssignments.Add(new EtabsLoadAssignment
					{
						ElementName = etabsAreaInfo.Name,
						ElementType = "Area",
						LoadPattern = zNDBNH4I1X5,
						LoadType = "Uniform",
						Direction = 6,
						UniformValue = 0.0 - num4,
						HostRevitId = etabsAreaInfo.RevitId
					});
				}
				if (!(num5 <= 0.0))
				{
					etabsExportData.LoadAssignments.Add(new EtabsLoadAssignment
					{
						ElementName = etabsAreaInfo.Name,
						ElementType = "Area",
						LoadPattern = enBBNUQjM7C,
						LoadType = "Uniform",
						Direction = 6,
						UniformValue = 0.0 - num5,
						HostRevitId = etabsAreaInfo.RevitId
					});
				}
			}
		}
		return etabsExportData;
	}

	public EtabsExportResult lCrjTFE5Cma(EtabsExportData etabsExportData_0, bool bool_0)
	{
		return new EtabsModelExporter(SicjTp1Lnnl()).Export(etabsExportData_0, bool_0);
	}

	public RobotExportResult WBbjTYlkJV0(EtabsExportData etabsExportData_0, bool bool_0, ICollection<ElementId> icollection_0)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (icollection_0 != null)
		{
			foreach (ElementId item in icollection_0)
			{
				if (item != null && item != ElementId.InvalidElementId)
				{
					hashSet.Add(HyujTdwkTJt(item));
				}
			}
		}
		RobotExportOptions options = new RobotExportOptions
		{
			AddToExistingModel = bool_0,
			ClearExistingModel = !bool_0,
			CreateGrids = !bool_0,
			CreateStoreys = !bool_0,
			CreateFixedSupports = true,
			ExportPanels = true,
			ExportOpenings = false,
			ExportLoads = true,
			ExportCombinations = false,
			CreateMaterials = true,
			GenerateModelAfterExport = true,
			NormalizeBaseToZero = !bool_0,
			SelectedRevitIds = ((hashSet.Count <= 0) ? null : hashSet)
		};
		using RobotModelExporter robotModelExporter2 = new RobotModelExporter();
		return robotModelExporter2.Export(etabsExportData_0, null, options);
	}

	private static int HyujTdwkTJt(ElementId elementId_0)
	{
		return (int)elementId_0.Value;
	}

	private static string SicjTp1Lnnl()
	{
		try
		{
			Process process = Process.GetProcessesByName("ETABS").FirstOrDefault();
			if (process != null)
			{
				try
				{
					string text = process.MainModule?.FileName;
					if (!string.IsNullOrEmpty(text) && File.Exists(text))
					{
						return text;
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
		string[] array = new string[5] { "C:\\Program Files\\Computers and Structures\\ETABS 22\\ETABS.exe", "C:\\Program Files\\Computers and Structures\\ETABS 21\\ETABS.exe", "C:\\Program Files\\Computers and Structures\\ETABS 20\\ETABS.exe", "C:\\Program Files\\Computers and Structures\\ETABS 19\\ETABS.exe", "C:\\Program Files\\Computers and Structures\\ETABS 18\\ETABS.exe" };
		string[] array2 = array;
		int num = 0;
		string text2;
		while (true)
		{
			if (num >= array2.Length)
			{
				return array[0];
			}
			text2 = array2[num];
			if (File.Exists(text2))
			{
				break;
			}
			num++;
		}
		return text2;
	}

	private XYZ t3djTtiNTBf(XYZ xyz_0, int int_0, double double_0, double double_1, XYZ xyz_1)
	{
		double x = xyz_0.X;
		double y = xyz_0.Y;
		double num = x;
		double num2 = y;
		switch (int_0)
		{
		case 8:
			num = double_1 - y;
			num2 = double_0 - x;
			break;
		case 4:
			num = double_0 - x;
			num2 = double_1 - y;
			break;
		case 2:
			num = x;
			num2 = double_1 - y;
			break;
		case 3:
			num = double_0 - x;
			num2 = y;
			break;
		default:
			num = x;
			num2 = y;
			break;
		case 5:
			num = y;
			num2 = x;
			break;
		case 7:
			num = y;
			num2 = double_0 - x;
			break;
		case 1:
			num = x;
			num2 = y;
			break;
		case 6:
			num = double_1 - y;
			num2 = x;
			break;
		}
		double num3 = 0.0;
		double num4 = 0.0;
		switch (int_0)
		{
		case 8:
			num3 = double_1;
			num4 = double_0;
			break;
		case 3:
			num3 = double_0;
			num4 = 0.0;
			break;
		case 1:
			num3 = 0.0;
			num4 = 0.0;
			break;
		case 2:
			num3 = 0.0;
			num4 = double_1;
			break;
		case 7:
			num3 = 0.0;
			num4 = double_0;
			break;
		default:
			num3 = 0.0;
			num4 = 0.0;
			break;
		case 5:
			num3 = 0.0;
			num4 = 0.0;
			break;
		case 4:
			num3 = double_0;
			num4 = double_1;
			break;
		case 6:
			num3 = double_1;
			num4 = 0.0;
			break;
		}
		return new XYZ(xyz_1.X + (num - num3), xyz_1.Y + (num2 - num4), xyz_1.Z + xyz_0.Z);
	}

	internal static bool hBVUsY62OsHGQruDoajk()
	{
		return m5vEwY627ftFkHL7lCs0 == null;
	}
}

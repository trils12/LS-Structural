using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

[Transaction(TransactionMode.Manual)]
public class AutoSplitAnalyticalPanelsCommand : IExternalCommand
{
	internal static object HIbv3Y67m4xAfqCO1Z6f;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		Document qs8BaJcRYLj = application.ActiveUIDocument.Document;
		try
		{
			ICollection<ElementId> elementIds = application.ActiveUIDocument.Selection.GetElementIds();
			if (elementIds.Count == 0)
			{
				TaskDialog.Show("Lỗi", "Bạn chưa chọn đối tượng nào! Vui lòng quét chọn các Sàn (Analytical Panel) và Dầm (Analytical Member) cần chia.");
				return Result.Cancelled;
			}
			List<AnalyticalMember> list = elementIds.Select((ElementId id) => qs8BaJcRYLj.GetElement(id)).OfType<AnalyticalMember>().ToList();
			List<AnalyticalPanel> list2 = elementIds.Select((ElementId id) => qs8BaJcRYLj.GetElement(id)).OfType<AnalyticalPanel>().ToList();
			if (list2.Count == 0)
			{
				TaskDialog.Show("Lỗi", "Không tìm thấy Analytical Panel (Sàn/Vách) nào trong tập hợp được chọn.");
				return Result.Cancelled;
			}
			int num = 0;
			int num2 = 0;
			List<ElementId> list3 = new List<ElementId>();
			List<string> list4 = new List<string>();
			using (Transaction transaction = new Transaction(qs8BaJcRYLj, "Tự động chia Analytical Panels"))
			{
				transaction.Start();
				foreach (AnalyticalPanel item2 in list2)
				{
					CurveLoop outerContour = item2.GetOuterContour();
					if (outerContour == null)
					{
						continue;
					}
					XYZ endPoint = outerContour.First().GetEndPoint(0);
					XYZ xYZ = (outerContour.First().GetEndPoint(1) - endPoint).Normalize();
					XYZ xYZ2 = XYZ.Zero;
					foreach (Curve item3 in outerContour)
					{
						XYZ source = (item3.GetEndPoint(1) - item3.GetEndPoint(0)).Normalize();
						XYZ xYZ3 = xYZ.CrossProduct(source);
						if (!(xYZ3.GetLength() <= 1E-05))
						{
							xYZ2 = xYZ3.Normalize();
							break;
						}
					}
					if (xYZ2.IsAlmostEqualTo(XYZ.Zero))
					{
						continue;
					}
					XYZ basisY = xYZ2.CrossProduct(xYZ).Normalize();
					Transform identity = Transform.Identity;
					identity.Origin = endPoint;
					identity.BasisX = xYZ;
					identity.BasisY = basisY;
					identity.BasisZ = xYZ2;
					Transform transform = identity;
					identity = transform.Inverse;
					List<Line> list5 = new List<Line>();
					List<XYZ> list6 = new List<XYZ>();
					foreach (Curve item4 in outerContour)
					{
						if (item4 is Line line)
						{
							XYZ xYZ4 = identity.OfPoint(line.GetEndPoint(0));
							XYZ xYZ5 = identity.OfPoint(line.GetEndPoint(1));
							xYZ4 = new XYZ(xYZ4.X, xYZ4.Y, 0.0);
							xYZ5 = new XYZ(xYZ5.X, xYZ5.Y, 0.0);
							list5.Add(Line.CreateBound(xYZ4, xYZ5));
							list6.Add(xYZ4);
						}
					}
					BoundingBoxXYZ boundingBoxXYZ = ((Element)item2).get_BoundingBox((View)null);
					double num3 = UnitUtils.ConvertToInternalUnits(1000.0, UnitTypeId.Millimeters);
					double num4 = UnitUtils.ConvertToInternalUnits(1000.0, UnitTypeId.Millimeters);
					foreach (AnalyticalMember item5 in list)
					{
						if (!(item5.GetCurve() is Line line2))
						{
							continue;
						}
						BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item5).get_BoundingBox((View)null);
						if (boundingBoxXYZ.Min.X > boundingBoxXYZ2.Max.X + num3 || boundingBoxXYZ.Max.X < boundingBoxXYZ2.Min.X - num3 || boundingBoxXYZ.Min.Y > boundingBoxXYZ2.Max.Y + num3 || boundingBoxXYZ.Max.Y < boundingBoxXYZ2.Min.Y - num3 || boundingBoxXYZ.Min.Z > boundingBoxXYZ2.Max.Z + num3 || boundingBoxXYZ.Max.Z < boundingBoxXYZ2.Min.Z - num3)
						{
							continue;
						}
						XYZ xYZ6 = identity.OfPoint(line2.GetEndPoint(0));
						XYZ xYZ7 = identity.OfPoint(line2.GetEndPoint(1));
						if (Math.Abs(xYZ6.Z) < num4 && Math.Abs(xYZ7.Z) < num4)
						{
							xYZ6 = new XYZ(xYZ6.X, xYZ6.Y, 0.0);
							xYZ7 = new XYZ(xYZ7.X, xYZ7.Y, 0.0);
							if (xYZ6.DistanceTo(xYZ7) > 0.0001)
							{
								list5.Add(Line.CreateBound(xYZ6, xYZ7));
							}
						}
					}
					List<Line> list7 = new List<Line>();
					for (int num5 = 0; num5 < list5.Count; num5++)
					{
						Line L1 = list5[num5];
						List<XYZ> list8 = new List<XYZ>
						{
							L1.GetEndPoint(0),
							L1.GetEndPoint(1)
						};
						for (int num6 = 0; num6 < list5.Count; num6++)
						{
							if (num5 == num6)
							{
								continue;
							}
							Line line3 = list5[num6];
							XYZ endPoint2 = L1.GetEndPoint(0);
							XYZ endPoint3 = L1.GetEndPoint(1);
							XYZ endPoint4 = line3.GetEndPoint(0);
							XYZ endPoint5 = line3.GetEndPoint(1);
							double num7 = (endPoint2.X - endPoint3.X) * (endPoint4.Y - endPoint5.Y) - (endPoint2.Y - endPoint3.Y) * (endPoint4.X - endPoint5.X);
							if (Math.Abs(num7) <= 1E-09)
							{
								if (qAujdIupeQj(endPoint4, L1) < 0.0001)
								{
									if (mUUjdfmZD0w(endPoint4, L1))
									{
										list8.Add(endPoint4);
									}
									if (mUUjdfmZD0w(endPoint5, L1))
									{
										list8.Add(endPoint5);
									}
								}
							}
							else
							{
								double num8 = ((endPoint2.X - endPoint4.X) * (endPoint4.Y - endPoint5.Y) - (endPoint2.Y - endPoint4.Y) * (endPoint4.X - endPoint5.X)) / num7;
								XYZ xYZ8 = new XYZ(endPoint2.X + num8 * (endPoint3.X - endPoint2.X), endPoint2.Y + num8 * (endPoint3.Y - endPoint2.Y), 0.0);
								if (mUUjdfmZD0w(xYZ8, L1) && mUUjdfmZD0w(xYZ8, line3))
								{
									list8.Add(xYZ8);
								}
							}
						}
						list8 = list8.OrderBy((XYZ pt) => pt.DistanceTo(L1.GetEndPoint(0))).ToList();
						List<XYZ> list9 = new List<XYZ>();
						foreach (XYZ FATBavMvXrp in list8)
						{
							if (!list9.Any((XYZ cp) => cp.DistanceTo(FATBavMvXrp) < 0.005))
							{
								list9.Add(FATBavMvXrp);
							}
						}
						for (int num9 = 0; num9 < list9.Count - 1; num9++)
						{
							if (list9[num9].DistanceTo(list9[num9 + 1]) > 0.005)
							{
								list7.Add(Line.CreateBound(list9[num9], list9[num9 + 1]));
							}
						}
					}
					List<Line> list10 = new List<Line>();
					foreach (Line item6 in list7)
					{
						XYZ endPoint6 = item6.GetEndPoint(0);
						XYZ endPoint7 = item6.GetEndPoint(1);
						bool flag = false;
						foreach (Line item7 in list10)
						{
							XYZ endPoint8 = item7.GetEndPoint(0);
							XYZ endPoint9 = item7.GetEndPoint(1);
							if ((!(endPoint6.DistanceTo(endPoint8) >= 0.005) && endPoint7.DistanceTo(endPoint9) < 0.005) || (endPoint6.DistanceTo(endPoint9) < 0.005 && !(endPoint7.DistanceTo(endPoint8) >= 0.005)))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							list10.Add(item6);
						}
					}
					List<PanelGraphNode> list11 = new List<PanelGraphNode>();
					foreach (Line item8 in list10)
					{
						XYZ w8dBahS9Yn6 = item8.GetEndPoint(0);
						XYZ O95BawOaBXP = item8.GetEndPoint(1);
						PanelGraphNode panelGraphNode = list11.FirstOrDefault((PanelGraphNode n) => n.P.DistanceTo(w8dBahS9Yn6) < 0.005);
						if (panelGraphNode == null)
						{
							panelGraphNode = new PanelGraphNode
							{
								P = w8dBahS9Yn6
							};
							list11.Add(panelGraphNode);
						}
						PanelGraphNode panelGraphNode2 = list11.FirstOrDefault((PanelGraphNode n) => n.P.DistanceTo(O95BawOaBXP) < 0.005);
						if (panelGraphNode2 == null)
						{
							panelGraphNode2 = new PanelGraphNode
							{
								P = O95BawOaBXP
							};
							list11.Add(panelGraphNode2);
						}
						PanelGraphEdge nYUpYYjdhiSYvnUnqpT9 = new PanelGraphEdge
						{
							q78jdQt3ryD = panelGraphNode,
							End = panelGraphNode2,
							Angle = Math.Atan2(O95BawOaBXP.Y - w8dBahS9Yn6.Y, O95BawOaBXP.X - w8dBahS9Yn6.X)
						};
						PanelGraphEdge nYUpYYjdhiSYvnUnqpT10 = (nYUpYYjdhiSYvnUnqpT9.Ky3jd6hZxrQ = new PanelGraphEdge
						{
							q78jdQt3ryD = panelGraphNode2,
							End = panelGraphNode,
							Angle = Math.Atan2(w8dBahS9Yn6.Y - O95BawOaBXP.Y, w8dBahS9Yn6.X - O95BawOaBXP.X)
						});
						nYUpYYjdhiSYvnUnqpT10.Ky3jd6hZxrQ = nYUpYYjdhiSYvnUnqpT9;
						panelGraphNode.Edges.Add(nYUpYYjdhiSYvnUnqpT9);
						panelGraphNode2.Edges.Add(nYUpYYjdhiSYvnUnqpT10);
					}
					foreach (PanelGraphNode item9 in list11)
					{
						item9.Edges.Sort((PanelGraphEdge a, PanelGraphEdge b) => a.Angle.CompareTo(b.Angle));
					}
					foreach (PanelGraphNode item10 in list11)
					{
						for (int num10 = 0; num10 < item10.Edges.Count; num10++)
						{
							PanelGraphEdge nYUpYYjdhiSYvnUnqpT11 = item10.Edges[num10];
							int num11 = nYUpYYjdhiSYvnUnqpT11.End.Edges.IndexOf(nYUpYYjdhiSYvnUnqpT11.Ky3jd6hZxrQ);
							nYUpYYjdhiSYvnUnqpT11.MtojdrKm7Zp = nYUpYYjdhiSYvnUnqpT11.End.Edges[(num11 + 1) % nYUpYYjdhiSYvnUnqpT11.End.Edges.Count];
						}
					}
					List<List<XYZ>> list12 = new List<List<XYZ>>();
					foreach (PanelGraphNode item11 in list11)
					{
						foreach (PanelGraphEdge edge in item11.Edges)
						{
							if (!edge.gZ6jdX3iDoa)
							{
								List<XYZ> list13 = new List<XYZ>();
								PanelGraphEdge nYUpYYjdhiSYvnUnqpT12 = edge;
								while (!nYUpYYjdhiSYvnUnqpT12.gZ6jdX3iDoa)
								{
									nYUpYYjdhiSYvnUnqpT12.gZ6jdX3iDoa = true;
									list13.Add(nYUpYYjdhiSYvnUnqpT12.q78jdQt3ryD.P);
									nYUpYYjdhiSYvnUnqpT12 = (PanelGraphEdge)nYUpYYjdhiSYvnUnqpT12.MtojdrKm7Zp;
								}
								double num12 = 0.0;
								for (int num13 = 0; num13 < list13.Count; num13++)
								{
									XYZ xYZ9 = list13[num13];
									XYZ xYZ10 = list13[(num13 + 1) % list13.Count];
									num12 += (xYZ10.X - xYZ9.X) * (xYZ10.Y + xYZ9.Y);
								}
								if (num12 > 0.0001)
								{
									list12.Add(list13);
								}
							}
						}
					}
					List<List<XYZ>> list14 = new List<List<XYZ>>();
					foreach (List<XYZ> item12 in list12)
					{
						XYZ zero = XYZ.Zero;
						foreach (XYZ item13 in item12)
						{
							zero += item13;
						}
						zero /= (double)item12.Count;
						bool flag2 = false;
						int num14 = 0;
						int index = list6.Count - 1;
						while (num14 < list6.Count)
						{
							if (list6[num14].Y > zero.Y != list6[index].Y > zero.Y && zero.X < (list6[index].X - list6[num14].X) * (zero.Y - list6[num14].Y) / (list6[index].Y - list6[num14].Y) + list6[num14].X)
							{
								flag2 = !flag2;
							}
							index = num14++;
						}
						if (flag2)
						{
							list14.Add(item12);
						}
					}
					if (list14.Count > 1)
					{
						bool flag3 = true;
						List<CurveLoop> list15 = new List<CurveLoop>();
						foreach (List<XYZ> item14 in list14)
						{
							List<XYZ> list_ = uitjdybokIf(item14);
							foreach (List<XYZ> item15 in wUOjdSIK4nX(list_))
							{
								if (item15.Count < 3)
								{
									continue;
								}
								List<Curve> list16 = new List<Curve>();
								for (int num15 = 0; num15 < item15.Count; num15++)
								{
									XYZ xYZ11 = transform.OfPoint(item15[num15]);
									XYZ xYZ12 = transform.OfPoint(item15[(num15 + 1) % item15.Count]);
									if (!(xYZ11.DistanceTo(xYZ12) <= 0.005))
									{
										list16.Add(Line.CreateBound(xYZ11, xYZ12));
									}
								}
								try
								{
									CurveLoop item = CurveLoop.Create(list16);
									list15.Add(item);
								}
								catch
								{
									flag3 = false;
									break;
								}
							}
							if (!flag3)
							{
								break;
							}
						}
						if (flag3 && list15.Count > 1)
						{
							List<ElementId> list17 = new List<ElementId>();
							bool flag4 = true;
							foreach (CurveLoop item16 in list15)
							{
								try
								{
									AnalyticalPanel analyticalPanel = AnalyticalPanel.Create(qs8BaJcRYLj, item16);
									analyticalPanel.Thickness = item2.Thickness;
									analyticalPanel.MaterialId = item2.MaterialId;
									analyticalPanel.StructuralRole = item2.StructuralRole;
									analyticalPanel.AnalyzeAs = item2.AnalyzeAs;
									list17.Add(analyticalPanel.Id);
								}
								catch (Exception ex)
								{
									flag4 = false;
									list4.Add($"P[{item2.Id}] err: {ex.Message}");
									break;
								}
							}
							if (!flag4)
							{
								if (list17.Count > 0)
								{
									qs8BaJcRYLj.Delete(list17);
								}
							}
							else
							{
								list3.Add(item2.Id);
								num2 += list15.Count;
								num++;
							}
						}
					}
					list4.Add($"P[{item2.Id}]: M={list5.Count}, N={list11.Count}, polys={list12.Count}, valid={list14.Count}");
				}
				if (list3.Count > 0)
				{
					qs8BaJcRYLj.Delete(list3);
				}
				transaction.Commit();
			}
			TaskDialog.Show("Hoàn tất", $"Đã chia {num} Panel gốc thành {num2} Panel nhỏ hơn.\n(Debug: {list2.Count} panels, {list.Count} members)");
			return Result.Succeeded;
		}
		catch (Exception ex2)
		{
			string_0 = ex2.Message;
			return Result.Failed;
		}
	}

	private bool mUUjdfmZD0w(XYZ xyz_0, Line line_0)
	{
		XYZ endPoint = line_0.GetEndPoint(0);
		XYZ endPoint2 = line_0.GetEndPoint(1);
		double num = Math.Min(endPoint.X, endPoint2.X) - 0.0001;
		double num2 = Math.Max(endPoint.X, endPoint2.X) + 0.0001;
		double num3 = Math.Min(endPoint.Y, endPoint2.Y) - 0.0001;
		double num4 = Math.Max(endPoint.Y, endPoint2.Y) + 0.0001;
		if (xyz_0.X < num || !(xyz_0.X <= num2) || !(xyz_0.Y >= num3))
		{
			return false;
		}
		return xyz_0.Y <= num4;
	}

	private double qAujdIupeQj(XYZ xyz_0, Line line_0)
	{
		XYZ endPoint = line_0.GetEndPoint(0);
		XYZ endPoint2 = line_0.GetEndPoint(1);
		double num = Math.Abs((endPoint2.X - endPoint.X) * (endPoint.Y - xyz_0.Y) - (endPoint.X - xyz_0.X) * (endPoint2.Y - endPoint.Y));
		double num2 = Math.Sqrt(Math.Pow(endPoint2.X - endPoint.X, 2.0) + Math.Pow(endPoint2.Y - endPoint.Y, 2.0));
		if (num2 >= 1E-09)
		{
			return num / num2;
		}
		return xyz_0.DistanceTo(endPoint);
	}

	private List<XYZ> uitjdybokIf(List<XYZ> list_0)
	{
		List<XYZ> list = new List<XYZ>();
		foreach (XYZ item in list_0)
		{
			if (list.Count <= 0 || !(list.Last().DistanceTo(item) < 0.005))
			{
				if (list.Count < 2 || !(list[list.Count - 2].DistanceTo(item) < 0.005))
				{
					list.Add(item);
				}
				else
				{
					list.RemoveAt(list.Count - 1);
				}
			}
		}
		bool flag = true;
		while (flag && list.Count >= 3)
		{
			flag = false;
			if (!(list[list.Count - 1].DistanceTo(list[1]) >= 0.005) && list[0].DistanceTo(list[list.Count - 2]) < 0.005)
			{
				list.RemoveAt(list.Count - 1);
				list.RemoveAt(0);
				flag = true;
			}
			if (list[0].DistanceTo(list[list.Count - 1]) < 0.005)
			{
				list.RemoveAt(list.Count - 1);
				flag = true;
			}
		}
		if (list.Count >= 3)
		{
			List<XYZ> list2 = new List<XYZ>();
			for (int i = 0; i < list.Count; i++)
			{
				XYZ xYZ = list[(i - 1 + list.Count) % list.Count];
				XYZ xYZ2 = list[i];
				XYZ xYZ3 = list[(i + 1) % list.Count];
				XYZ xYZ4 = (xYZ2 - xYZ).Normalize();
				XYZ source = (xYZ3 - xYZ2).Normalize();
				if (!(Math.Abs(xYZ4.DotProduct(source)) >= 0.999))
				{
					list2.Add(xYZ2);
				}
			}
			list = list2;
		}
		return list;
	}

	private List<List<XYZ>> wUOjdSIK4nX(List<XYZ> list_0)
	{
		List<List<XYZ>> list = new List<List<XYZ>>();
		List<XYZ> list2 = new List<XYZ>();
		foreach (XYZ item in list_0)
		{
			int num = -1;
			for (int i = 0; i < list2.Count; i++)
			{
				if (!(list2[i].DistanceTo(item) >= 0.005))
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				list2.Add(item);
				continue;
			}
			List<XYZ> list3 = new List<XYZ>();
			for (int j = num; j < list2.Count; j++)
			{
				list3.Add(list2[j]);
			}
			if (list3.Count >= 3)
			{
				list.Add(list3);
			}
			list2.RemoveRange(num + 1, list2.Count - num - 1);
		}
		if (list2.Count >= 3)
		{
			list.Add(list2);
		}
		return list;
	}

	internal static bool yebtRe67jABuG4nK2KDQ()
	{
		return HIbv3Y67m4xAfqCO1Z6f == null;
	}
}

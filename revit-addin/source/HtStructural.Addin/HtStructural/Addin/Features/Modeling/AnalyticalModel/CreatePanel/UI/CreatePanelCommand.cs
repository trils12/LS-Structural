using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.CreatePanel.UI;

[Transaction(TransactionMode.Manual)]
public class CreatePanelCommand : IExternalCommand
{
	internal static object BQ97dY67JyKqERlGvyye;

	public Result Execute(ExternalCommandData externalCommandData_0, ref string string_0, ElementSet elementSet_0)
	{
		UIApplication application = externalCommandData_0.Application;
		Document document = application.ActiveUIDocument.Document;
		try
		{
			List<Material> list = (from Material m in new FilteredElementCollector(document).OfClass(typeof(Material))
				orderby m.Name
				select m).ToList();
			Material material_ = list.FirstOrDefault((Material m) => m.Name.IndexOf("Betong", StringComparison.OrdinalIgnoreCase) >= 0 || m.Name.IndexOf("Concrete", StringComparison.OrdinalIgnoreCase) >= 0) ?? list.FirstOrDefault();
			CreatePanelDialog createPanelDialog2 = new CreatePanelDialog(list, material_);
			if (createPanelDialog2.ShowDialog() == true)
			{
				bool isNodesMode = createPanelDialog2.IsNodesMode;
				double thicknessMm = createPanelDialog2.ThicknessMm;
				ElementId elementId = createPanelDialog2.SelectedMaterial?.Id;
				AnalyticalStructuralRole structuralRole = AnalyticalStructuralRole.StructuralRoleFloor;
				if (createPanelDialog2.SelectedRoleIndex != 1)
				{
					if (createPanelDialog2.SelectedRoleIndex == 2)
					{
						structuralRole = AnalyticalStructuralRole.StructuralRolePanel;
					}
				}
				else
				{
					structuralRole = AnalyticalStructuralRole.StructuralRoleWall;
				}
				if (isNodesMode)
				{
					IList<Reference> list2;
					try
					{
						list2 = application.ActiveUIDocument.Selection.PickObjects(ObjectType.Element, "Chọn ít nhất 3 điểm/đối tượng định vị để tạo Panel (Nhấn Esc để hoàn tất)");
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						return Result.Cancelled;
					}
					if (list2 == null || list2.Count < 3)
					{
						TaskDialog.Show("Lỗi", "Bạn phải chọn ít nhất 3 đối tượng (Nodes) để tạo thành Panel.");
						return Result.Cancelled;
					}
					List<XYZ> list3 = new List<XYZ>();
					foreach (Reference item in list2)
					{
						Element element = document.GetElement(item);
						if (element == null)
						{
							continue;
						}
						XYZ hOVBayp1sks = null;
						if (element.Location is LocationPoint locationPoint)
						{
							hOVBayp1sks = locationPoint.Point;
						}
						else
						{
							BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
							if (boundingBoxXYZ != null)
							{
								hOVBayp1sks = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
							}
						}
						if (hOVBayp1sks != null && (list3.Count == 0 || !list3.Any((XYZ v) => v.IsAlmostEqualTo(hOVBayp1sks))))
						{
							list3.Add(hOVBayp1sks);
						}
					}
					if (list3.Count < 3)
					{
						TaskDialog.Show("Lỗi", "Không đủ số điểm hợp lệ (cần ít nhất 3 tọa độ riêng biệt).");
						return Result.Cancelled;
					}
					XYZ hw7Ba0AOeUR = XYZ.Zero;
					foreach (XYZ item2 in list3)
					{
						hw7Ba0AOeUR += item2;
					}
					hw7Ba0AOeUR /= (double)list3.Count;
					XYZ xYZ = list3[1] - list3[0];
					XYZ xYZ2 = XYZ.Zero;
					for (int num = 2; num < list3.Count; num++)
					{
						XYZ source = list3[num] - list3[0];
						xYZ2 = xYZ.CrossProduct(source);
						if (!xYZ2.IsAlmostEqualTo(XYZ.Zero))
						{
							xYZ2 = xYZ2.Normalize();
							break;
						}
					}
					if (xYZ2.IsAlmostEqualTo(XYZ.Zero))
					{
						TaskDialog.Show("Lỗi", "Tất cả các điểm đều thẳng hàng, không thể tạo Panel.");
						return Result.Cancelled;
					}
					XYZ Ej9Ba2ojGcK = xYZ.Normalize();
					XYZ IfhBafW9vQU = xYZ2.CrossProduct(Ej9Ba2ojGcK).Normalize();
					for (int num2 = 0; num2 < list3.Count; num2++)
					{
						double num3 = (list3[num2] - hw7Ba0AOeUR).DotProduct(xYZ2);
						list3[num2] -= num3 * xYZ2;
					}
					list3 = list3.OrderBy((XYZ pt) =>
					{
						XYZ xYZ3 = pt - hw7Ba0AOeUR;
						return Math.Atan2(x: xYZ3.DotProduct(Ej9Ba2ojGcK), y: xYZ3.DotProduct(IfhBafW9vQU));
					}).ToList();
					List<Curve> list4 = new List<Curve>();
					for (int num4 = 0; num4 < list3.Count; num4++)
					{
						XYZ endpoint = list3[num4];
						XYZ endpoint2 = list3[(num4 + 1) % list3.Count];
						list4.Add(Line.CreateBound(endpoint, endpoint2));
					}
					CurveLoop curveLoop = CurveLoop.Create(list4);
					using Transaction transaction = new Transaction(document, "Tạo Panel từ Nodes");
					transaction.Start();
					AnalyticalPanel analyticalPanel = AnalyticalPanel.Create(document, curveLoop);
					analyticalPanel.StructuralRole = structuralRole;
					if (elementId != null)
					{
						analyticalPanel.MaterialId = elementId;
					}
					analyticalPanel.Thickness = UnitUtils.ConvertToInternalUnits(thicknessMm, UnitTypeId.Millimeters);
					transaction.Commit();
				}
				else
				{
					IList<Reference> list5;
					try
					{
						list5 = application.ActiveUIDocument.Selection.PickObjects(ObjectType.Face, new PanelFaceSelectionFilter(document), "Chọn các mặt phẳng để tạo Panel (Nhấn Esc để hoàn tất)");
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						return Result.Cancelled;
					}
					if (list5 == null || list5.Count == 0)
					{
						return Result.Cancelled;
					}
					int num5 = 0;
					using (TransactionGroup transactionGroup = new TransactionGroup(document, "Tạo Panel từ Faces"))
					{
						transactionGroup.Start();
						using (Transaction transaction2 = new Transaction(document, "Tạo Panels"))
						{
							transaction2.Start();
							foreach (Reference item3 in list5)
							{
								if (!(document.GetElement(item3).GetGeometryObjectFromReference(item3) is PlanarFace planarFace))
								{
									continue;
								}
								IList<CurveLoop> edgesAsCurveLoops = planarFace.GetEdgesAsCurveLoops();
								if (edgesAsCurveLoops == null || edgesAsCurveLoops.Count <= 0)
								{
									continue;
								}
								CurveLoop curveLoop2 = edgesAsCurveLoops.OrderByDescending((CurveLoop curveLoop_0) => XVdjdOfHCO0(curveLoop_0)).FirstOrDefault();
								if (curveLoop2 != null)
								{
									AnalyticalPanel analyticalPanel2 = AnalyticalPanel.Create(document, curveLoop2);
									analyticalPanel2.StructuralRole = structuralRole;
									if (elementId != null)
									{
										analyticalPanel2.MaterialId = elementId;
									}
									analyticalPanel2.Thickness = UnitUtils.ConvertToInternalUnits(thicknessMm, UnitTypeId.Millimeters);
									num5++;
								}
							}
							transaction2.Commit();
						}
						transactionGroup.Assimilate();
					}
					TaskDialog.Show("Thành công", $"Đã tạo thành công {num5} Analytical Panel(s).");
				}
				return Result.Succeeded;
			}
			return Result.Cancelled;
		}
		catch (Exception ex3)
		{
			TaskDialog.Show("Lỗi", "Đã xảy ra lỗi: " + ex3.Message);
			return Result.Failed;
		}
	}

	private double XVdjdOfHCO0(CurveLoop curveLoop_0)
	{
		double num = 0.0;
		foreach (Curve item in curveLoop_0)
		{
			num += item.Length;
		}
		return num;
	}

	[CompilerGenerated]
	private double suBjdqMEVbe(CurveLoop curveLoop_0)
	{
		return XVdjdOfHCO0(curveLoop_0);
	}

	internal static bool lcBeCL67DmqMtKvhftaq()
	{
		return BQ97dY67JyKqERlGvyye == null;
	}
}

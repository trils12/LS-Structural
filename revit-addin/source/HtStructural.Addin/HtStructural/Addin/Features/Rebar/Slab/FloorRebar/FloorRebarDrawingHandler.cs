using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Rebar.Slab.FloorRebar;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class FloorRebarDrawingHandler : IExternalEventHandler
{
	private readonly UIDocument faIitxUnjB8;

	private readonly FloorRebarViewModel vh4itm8Ab6h;

	[CompilerGenerated]
	private FloorRebarActionType PU8itj9EDve;

	internal static object Mehk8pQigWbvQZsHfF7s;

	public FloorRebarActionType CurrentAction
	{
		[CompilerGenerated]
		get
		{
			return PU8itj9EDve;
		}
		[CompilerGenerated]
		set
		{
			PU8itj9EDve = value;
		}
	}

	public FloorRebarDrawingHandler(UIDocument uidocument_1, FloorRebarViewModel floorRebarViewModel_1)
	{
		faIitxUnjB8 = uidocument_1;
		vh4itm8Ab6h = floorRebarViewModel_1;
	}

	public void Execute(UIApplication uiapplication_0)
	{
		try
		{
			if (CurrentAction != FloorRebarActionType.DrawL4Zones)
			{
				if (CurrentAction != FloorRebarActionType.DrawRebar)
				{
					if (CurrentAction != FloorRebarActionType.AutoDimL4Zones)
					{
						if (CurrentAction != FloorRebarActionType.SetSlantedAxisX)
						{
							if (CurrentAction != FloorRebarActionType.SetSlantedAxisY)
							{
								if (CurrentAction != FloorRebarActionType.AutoCrank)
								{
									if (CurrentAction == FloorRebarActionType.LoadFamily2D)
									{
										xf2iteDE88G();
									}
								}
								else
								{
									HDjitsw1myG();
								}
							}
							else
							{
								kwOitHEUunv(bool_0: false);
							}
						}
						else
						{
							kwOitHEUunv(bool_0: true);
						}
					}
					else
					{
						tYwitLiJIvG();
					}
				}
				else
				{
					zaMitiTyCNP();
				}
			}
			else
			{
				LKMitUhdGyI();
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		catch (Exception ex2)
		{
			TaskDialog.Show("Lỗi", "Đã xảy ra lỗi: " + ex2.Message);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			vh4itm8Ab6h.gZXid2qJq0v();
		}
	}

	public string GetName()
	{
		return "FloorRebarDrawingHandler";
	}

	private void HDjitsw1myG()
	{
		Document xk3Rksjxnvu = faIitxUnjB8.Document;
		IList<Reference> list = faIitxUnjB8.Selection.PickObjects(ObjectType.Element, new CrankRebarSelectionFilter(), "Chọn các thanh thép cần Nhấn hạ cote (nhấn ESC để thoát)");
		if (list.Count == 0)
		{
			return;
		}
		IList<Reference> list2 = faIitxUnjB8.Selection.PickObjects(ObjectType.Element, new CrankHostSelectionFilter(), "Chọn Sàn và Dầm tại khu vực hạ cote (nhấn ESC để thoát)");
		if (list2.Count == 0)
		{
			return;
		}
		List<Element> list_ = list2.Select((Reference r) => xk3Rksjxnvu.GetElement(r)).ToList();
		using Transaction transaction = new Transaction(xk3Rksjxnvu, "Nhấn Thép Tự Động");
		transaction.Start();
		int num = 0;
		List<string> list3 = new List<string>();
		foreach (Reference item in list)
		{
			if (!(xk3Rksjxnvu.GetElement(item) is Rebar object_))
			{
				continue;
			}
			Tuple<bool, string> tuple = AutoCrankRebarHelper.ExlidMOqZoK(xk3Rksjxnvu, faIitxUnjB8.ActiveView, object_, list_);
			if (!tuple.Item1)
			{
				if (!list3.Contains(tuple.Item2))
				{
					list3.Add(tuple.Item2);
				}
			}
			else
			{
				num++;
			}
		}
		if (num <= 0)
		{
			transaction.RollBack();
			string text = string.Join("\n", list3);
			TaskDialog.Show("Thông báo", "Không có thanh thép nào được nhấn.\nChi tiết lỗi:\n" + text);
		}
		else
		{
			transaction.Commit();
			TaskDialog.Show("Thành công", $"Đã bẻ nhấn thành công {num} thanh thép.");
		}
	}

	private void kwOitHEUunv(bool bool_0)
	{
		_ = faIitxUnjB8.Document;
		ObjectSnapTypes snapSettings = ObjectSnapTypes.Endpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections;
		XYZ xYZ = faIitxUnjB8.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections, "Pick điểm 1: Bắt đầu trục " + (bool_0 ? "X" : "Y") + " xiên");
		XYZ xYZ2 = faIitxUnjB8.Selection.PickPoint(snapSettings, "Pick điểm 2: Kết thúc trục " + (bool_0 ? "X" : "Y") + " xiên");
		XYZ xYZ3 = new XYZ(xYZ.X, xYZ.Y, 0.0);
		XYZ xYZ4 = new XYZ(xYZ2.X, xYZ2.Y, 0.0);
		if (xYZ3.DistanceTo(xYZ4) >= 0.1)
		{
			XYZ xYZ5 = (xYZ4 - xYZ3).Normalize();
			if (bool_0)
			{
				vh4itm8Ab6h.SlantedAxisX_X = xYZ5.X;
				vh4itm8Ab6h.SlantedAxisX_Y = xYZ5.Y;
				vh4itm8Ab6h.SlantedAxisY_X = 0.0 - xYZ5.Y;
				vh4itm8Ab6h.SlantedAxisY_Y = xYZ5.X;
			}
			else
			{
				vh4itm8Ab6h.SlantedAxisY_X = xYZ5.X;
				vh4itm8Ab6h.SlantedAxisY_Y = xYZ5.Y;
			}
		}
		else
		{
			TaskDialog.Show("Lỗi", "2 điểm quá gần nhau. Vui lòng thử lại.");
		}
	}

	private void LKMitUhdGyI()
	{
		Document document = faIitxUnjB8.Document;
		View activeView = document.ActiveView;
		if (activeView is ViewPlan)
		{
			View3D view3D = null;
			if (vh4itm8Ab6h.IsAutoDimL4Zones)
			{
				view3D = new FilteredElementCollector(document).OfClass(typeof(View3D)).Cast<View3D>().FirstOrDefault((View3D v) => !v.IsTemplate);
				if (view3D == null)
				{
					TaskDialog.Show("Thông báo", "Không tìm thấy View 3D mặc định trong dự án để tự động đo khoảng cách. Vui lòng tắt 'Tự tạo Dim' hoặc tạo View 3D.");
					return;
				}
			}
			while (true)
			{
				XYZ xYZ4;
				XYZ xYZ5;
				XYZ xYZ8;
				XYZ xYZ9;
				XYZ xYZ10;
				if (vh4itm8Ab6h.Is3PointDraftLine)
				{
					XYZ xYZ = faIitxUnjB8.Selection.PickPoint("Pick góc thứ 1 của ô sàn (ấn ESC để thoát)");
					XYZ xYZ2 = faIitxUnjB8.Selection.PickPoint("Pick góc thứ 2 (cùng cạnh với điểm 1)");
					XYZ xYZ3 = faIitxUnjB8.Selection.PickPoint("Pick điểm thứ 3 (cạnh đối diện)");
					xYZ = new XYZ(xYZ.X, xYZ.Y, 0.0);
					xYZ2 = new XYZ(xYZ2.X, xYZ2.Y, 0.0);
					xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, 0.0);
					xYZ4 = xYZ;
					xYZ5 = xYZ2;
					if (xYZ4.DistanceTo(xYZ5) < 0.1)
					{
						continue;
					}
					XYZ xYZ6 = (xYZ5 - xYZ4).Normalize();
					XYZ xYZ7 = new XYZ(0.0 - xYZ6.Y, xYZ6.X, 0.0).Normalize();
					double num = (xYZ3 - xYZ).DotProduct(xYZ7);
					xYZ8 = xYZ5 + xYZ7 * num;
					xYZ9 = xYZ4 + xYZ7 * num;
					xYZ10 = (xYZ4 + xYZ8) / 2.0;
				}
				else
				{
					XYZ xYZ11 = faIitxUnjB8.Selection.PickPoint("Pick góc thứ 1 của ô bản sàn (ấn ESC để thoát)");
					XYZ xYZ12 = faIitxUnjB8.Selection.PickPoint("Pick góc thứ 2 của ô bản sàn");
					xYZ11 = new XYZ(xYZ11.X, xYZ11.Y, 0.0);
					xYZ12 = new XYZ(xYZ12.X, xYZ12.Y, 0.0);
					if (!vh4itm8Ab6h.IsSlantedMode)
					{
						double x = Math.Min(xYZ11.X, xYZ12.X);
						double x2 = Math.Max(xYZ11.X, xYZ12.X);
						double y = Math.Min(xYZ11.Y, xYZ12.Y);
						double y2 = Math.Max(xYZ11.Y, xYZ12.Y);
						xYZ4 = new XYZ(x, y, 0.0);
						xYZ5 = new XYZ(x2, y, 0.0);
						xYZ8 = new XYZ(x2, y2, 0.0);
						xYZ9 = new XYZ(x, y2, 0.0);
						xYZ10 = (xYZ4 + xYZ8) / 2.0;
					}
					else
					{
						XYZ xYZ13 = new XYZ(vh4itm8Ab6h.SlantedAxisX_X, vh4itm8Ab6h.SlantedAxisX_Y, 0.0).Normalize();
						XYZ xYZ14 = new XYZ(vh4itm8Ab6h.SlantedAxisY_X, vh4itm8Ab6h.SlantedAxisY_Y, 0.0).Normalize();
						xYZ5 = ccsitM9xTF2(xYZ11, xYZ13, xYZ12, xYZ14);
						xYZ9 = ccsitM9xTF2(xYZ11, xYZ14, xYZ12, xYZ13);
						xYZ4 = xYZ11;
						xYZ8 = xYZ12;
						xYZ10 = (xYZ4 + xYZ8) / 2.0;
					}
				}
				double num2 = xYZ4.DistanceTo(xYZ5);
				double num3 = xYZ5.DistanceTo(xYZ8);
				if (num2 < 0.1 || num3 < 0.1)
				{
					continue;
				}
				double num4 = Math.Min(num2, num3) / 4.0;
				double num5 = vh4itm8Ab6h.RoundingIncrement / 304.8;
				if (!(num5 <= 0.001))
				{
					num4 = Math.Round(num4 / num5) * num5;
				}
				XYZ xYZ15 = (xYZ5 - xYZ4).Normalize();
				XYZ xYZ16 = (xYZ8 - xYZ5).Normalize();
				XYZ xYZ17 = (xYZ9 - xYZ8).Normalize();
				XYZ xYZ18 = (xYZ4 - xYZ9).Normalize();
				XYZ xYZ19 = xYZ4 + xYZ15 * num4 + xYZ18 * (0.0 - num4);
				XYZ xYZ20 = xYZ5 + xYZ15 * (0.0 - num4) + xYZ16 * num4;
				XYZ xYZ21 = xYZ8 + xYZ16 * (0.0 - num4) + xYZ17 * num4;
				XYZ xYZ22 = xYZ9 + xYZ17 * (0.0 - num4) + xYZ18 * num4;
				DetailCurve[] array = new DetailCurve[4];
				using (Transaction transaction = new Transaction(document, "Vẽ lưới L/4"))
				{
					transaction.Start();
					double z = activeView.GenLevel?.ProjectElevation ?? 0.0;
					xYZ19 = new XYZ(xYZ19.X, xYZ19.Y, z);
					xYZ20 = new XYZ(xYZ20.X, xYZ20.Y, z);
					xYZ21 = new XYZ(xYZ21.X, xYZ21.Y, z);
					xYZ22 = new XYZ(xYZ22.X, xYZ22.Y, z);
					array[0] = document.Create.NewDetailCurve(activeView, Line.CreateBound(xYZ19, xYZ20));
					array[1] = document.Create.NewDetailCurve(activeView, Line.CreateBound(xYZ20, xYZ21));
					array[2] = document.Create.NewDetailCurve(activeView, Line.CreateBound(xYZ21, xYZ22));
					array[3] = document.Create.NewDetailCurve(activeView, Line.CreateBound(xYZ22, xYZ19));
					if (!string.IsNullOrEmpty(vh4itm8Ab6h.SelectedLineStyle))
					{
						Category category = Category.GetCategory(document, BuiltInCategory.OST_Lines);
						Category category2 = null;
						if (category != null)
						{
							foreach (Category subCategory in category.SubCategories)
							{
								if (subCategory.Name == vh4itm8Ab6h.SelectedLineStyle)
								{
									category2 = subCategory;
									break;
								}
							}
						}
						if (category2 != null)
						{
							GraphicsStyle graphicsStyle = category2.GetGraphicsStyle(GraphicsStyleType.Projection);
							if (graphicsStyle != null)
							{
								DetailCurve[] arrA = array;
								foreach (DetailCurve obj in arrA)
								{
									obj.LineStyle = graphicsStyle;
									((Element)obj).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_L4_DRAFT_LINE");
								}
							}
						}
					}
					else
					{
						DetailCurve[] arrB = array;
						for (int num6 = 0; num6 < arrB.Length; num6++)
						{
							((Element)arrB[num6]).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set("HT_L4_DRAFT_LINE");
						}
					}
					transaction.Commit();
				}
				if (!vh4itm8Ab6h.IsAutoDimL4Zones || view3D == null)
				{
					continue;
				}
				using Transaction transaction2 = new Transaction(document, "Auto Dim L/4");
				transaction2.Start();
				xYZ10 = new XYZ(xYZ10.X, xYZ10.Y, activeView.GenLevel?.ProjectElevation ?? 0.0);
				DetailCurve[] array2 = array;
				foreach (DetailCurve curveElement_ in array2)
				{
					eH8itCFKAbV(document, activeView, view3D, curveElement_, xYZ10);
				}
				transaction2.Commit();
			}
		}
		TaskDialog.Show("Thông báo", "Vui lòng thao tác trên mặt bằng (ViewPlan) để tạo Detail Line.");
	}

	private void tYwitLiJIvG()
	{
		Document document = faIitxUnjB8.Document;
		View activeView = document.ActiveView;
		if (activeView is ViewPlan)
		{
			List<CurveElement> list = (from CurveElement curveElement_0 in new FilteredElementCollector(document, activeView.Id).OfClass(typeof(CurveElement))
				where ((Element)curveElement_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.AsString() == "HT_L4_DRAFT_LINE" || (!string.IsNullOrEmpty(vh4itm8Ab6h.SelectedLineStyle) && curveElement_0.LineStyle != null && curveElement_0.LineStyle.Name == vh4itm8Ab6h.SelectedLineStyle)
				select curveElement_0).ToList();
			if (list.Count == 0)
			{
				TaskDialog.Show("Thông báo", "Không tìm thấy đường Line Nháp L/4 nào trong View hiện tại.");
				return;
			}
			View3D view3D = new FilteredElementCollector(document).OfClass(typeof(View3D)).Cast<View3D>().FirstOrDefault((View3D v) => !v.IsTemplate);
			if (view3D != null)
			{
				using (Transaction transaction = new Transaction(document, "Auto Dim All Draft Lines"))
				{
					transaction.Start();
					foreach (CurveElement item in list)
					{
						eH8itCFKAbV(document, activeView, view3D, item);
					}
					transaction.Commit();
					return;
				}
			}
			TaskDialog.Show("Thông báo", "Không tìm thấy View 3D mặc định trong dự án để bắn tia.");
		}
		else
		{
			TaskDialog.Show("Thông báo", "Vui lòng thao tác trên mặt bằng (ViewPlan) để tạo Dim.");
		}
	}

	private void eH8itCFKAbV(Document document_0, View view_0, View3D view3D_0, CurveElement curveElement_0, XYZ xyz_0 = null)
	{
		if (!(curveElement_0.GeometryCurve is Line line))
		{
			return;
		}
		XYZ endPoint = line.GetEndPoint(0);
		XYZ endPoint2 = line.GetEndPoint(1);
		XYZ xYZ = (endPoint + endPoint2) / 2.0;
		XYZ xYZ2 = line.Direction.Normalize();
		XYZ xYZ3 = new XYZ(0.0 - xYZ2.Y, xYZ2.X, 0.0).Normalize();
		if (xyz_0 != null && (new XYZ(xYZ.X, xYZ.Y, 0.0) - new XYZ(xyz_0.X, xyz_0.Y, 0.0)).Normalize().DotProduct(xYZ3) < 0.0)
		{
			xYZ3 = -xYZ3;
		}
		Reference reference = null;
		Options options = new Options
		{
			ComputeReferences = true,
			View = view_0
		};
		GeometryElement geometryElement = ((Element)curveElement_0).get_Geometry(options);
		if (geometryElement != null)
		{
			foreach (GeometryObject item in geometryElement)
			{
				if (item is Line { Reference: not null } line2)
				{
					reference = line2.Reference;
					break;
				}
			}
		}
		if (reference == null)
		{
			return;
		}
		ReferenceIntersector referenceIntersector = new ReferenceIntersector(new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming), FindReferenceTarget.Face, view3D_0);
		XYZ origin = new XYZ(xYZ.X, xYZ.Y, xYZ.Z - 125.0 / 762.0);
		ReferenceWithContext referenceWithContext = referenceIntersector.FindNearest(origin, xYZ3);
		ReferenceWithContext referenceWithContext2 = ((xyz_0 == null) ? referenceIntersector.FindNearest(origin, -xYZ3) : null);
		ReferenceWithContext referenceWithContext3 = referenceWithContext;
		if (xyz_0 == null && referenceWithContext2 != null && (referenceWithContext3 == null || referenceWithContext2.Proximity < referenceWithContext3.Proximity))
		{
			referenceWithContext3 = referenceWithContext2;
		}
		if (referenceWithContext3 == null || referenceWithContext3.Proximity >= 9.84251968503937)
		{
			return;
		}
		Reference reference2 = referenceWithContext3.GetReference();
		ReferenceArray referenceArray = new ReferenceArray();
		referenceArray.Append(reference2);
		referenceArray.Append(reference);
		XYZ direction = xYZ3;
		XYZ xYZ4 = xYZ2;
		if (!(Math.Abs(xYZ4.X) > Math.Abs(xYZ4.Y)))
		{
			if (!(xYZ4.Y >= 0.0))
			{
				xYZ4 = -xYZ4;
			}
		}
		else if (xYZ4.X < 0.0)
		{
			xYZ4 = -xYZ4;
		}
		Line line3 = Line.CreateUnbound(xYZ + xYZ3 * (referenceWithContext3.Proximity / 2.0) + xYZ4 * (vh4itm8Ab6h.DraftDimOffset / 304.8), direction);
		try
		{
			document_0.Create.NewDimension(view_0, line3, referenceArray);
		}
		catch
		{
		}
	}

	private void zaMitiTyCNP()
	{
		Document document = faIitxUnjB8.Document;
		View activeView = document.ActiveView;
		if (vh4itm8Ab6h.HostMode == FloorRebarHostMode.HorizontalSlab && !(activeView is ViewPlan))
		{
			TaskDialog.Show("HT Structural", "Tab Sàn ngang cần thao tác trong ViewPlan.");
			return;
		}
		if (vh4itm8Ab6h.HostMode != FloorRebarHostMode.VerticalWall || activeView.ViewType == ViewType.Section || activeView.ViewType == ViewType.Elevation || activeView.ViewType == ViewType.Detail)
		{
			T7qitlbg4nf(document, activeView);
			string title;
			if (vh4itm8Ab6h.HostMode == FloorRebarHostMode.VerticalWall)
			{
				title = "VẼ THÉP VÁCH ĐỨNG";
			}
			else
			{
				title = ((vh4itm8Ab6h.HostMode != FloorRebarHostMode.SlopedSlab) ? "VẼ THÉP SÀN NGANG" : "VẼ THÉP SÀN NGHIÊNG");
			}
			SelectionPromptBanner.Show(title, vh4itm8Ab6h.HostInstruction, "Nhấn ESC để kết thúc và quay lại cửa sổ");
			List<ElementId> list = new List<ElementId>();
			list.AddRange(new FilteredElementCollector(document, activeView.Id).OfCategory(BuiltInCategory.OST_Rebar).ToElementIds());
			if (list.Count > 0)
			{
				using Transaction transaction = new Transaction(document, "Temp Hide Rebar");
				transaction.Start();
				activeView.HideElementsTemporary(list);
				transaction.Commit();
			}
			try
			{
				while (true)
				{
					string statusPrompt;
					if (vh4itm8Ab6h.HostMode == FloorRebarHostMode.VerticalWall)
					{
						statusPrompt = "Chọn Vách thẳng làm Host (ấn ESC để thoát)";
					}
					else
					{
						statusPrompt = ((vh4itm8Ab6h.HostMode != FloorRebarHostMode.SlopedSlab) ? "Chọn Sàn ngang làm Host (ấn ESC để thoát)" : "Chọn Sàn nghiêng làm Host (ấn ESC để thoát)");
					}
					Reference reference = faIitxUnjB8.Selection.PickObject(ObjectType.Element, new FloorRebarHostSelectionFilter(vh4itm8Ab6h.HostMode), statusPrompt);
					Element element = document.GetElement(reference);
					XYZ xyz_ = faIitxUnjB8.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections | ObjectSnapTypes.Perpendicular, "Pick Điểm 1: Xác định điểm đầu của thanh thép");
					XYZ xyz_2 = faIitxUnjB8.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections | ObjectSnapTypes.Perpendicular, "Pick Điểm 2: Xác định điểm cuối của thanh thép");
					XYZ xyz_3 = faIitxUnjB8.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections | ObjectSnapTypes.Perpendicular, "Pick Điểm 3: Bắt đầu dải phân bố");
					XYZ xyz_4 = faIitxUnjB8.Selection.PickPoint(ObjectSnapTypes.Endpoints | ObjectSnapTypes.Midpoints | ObjectSnapTypes.Nearest | ObjectSnapTypes.Intersections | ObjectSnapTypes.Perpendicular, "Pick Điểm 4: Kết thúc dải phân bố");
					FloorRebarCreator.LBCizAgFxPA(document, element, xyz_, xyz_2, xyz_3, xyz_4, vh4itm8Ab6h);
				}
			}
			finally
			{
				if (activeView.IsTemporaryHideIsolateActive())
				{
					using Transaction transaction2 = new Transaction(document, "Restore Temp View Mode");
					transaction2.Start();
					activeView.DisableTemporaryViewMode(TemporaryViewMode.TemporaryHideIsolate);
					transaction2.Commit();
				}
			}
		}
		TaskDialog.Show("HT Structural", "Tab Vách đứng cần thao tác trong Section, Elevation hoặc Detail View nhìn vuông góc mặt vách.");
	}

	private void xf2iteDE88G()
	{
		FloorRebarCreator.NSKeVH1Wcx0(faIitxUnjB8.Document);
		vh4itm8Ab6h.umHid8MEHh0();
	}

	private static void T7qitlbg4nf(Document document_0, View view_0)
	{
		if (view_0 is ViewPlan)
		{
			return;
		}
		bool flag;
		if (!(flag = view_0.SketchPlane == null))
		{
			try
			{
				flag = Math.Abs(view_0.SketchPlane.GetPlane().Normal.Normalize().DotProduct(view_0.ViewDirection.Normalize())) < 0.9999;
			}
			catch
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return;
		}
		using Transaction transaction = new Transaction(document_0, "HT Structural - Dat mat phang pick diem");
		transaction.Start();
		Plane plane = Plane.CreateByNormalAndOrigin(view_0.ViewDirection, view_0.Origin);
		SketchPlane sketchPlane = SketchPlane.Create(document_0, plane);
		view_0.SketchPlane = sketchPlane;
		transaction.Commit();
	}

	private XYZ ccsitM9xTF2(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double num = xyz_1.X * xyz_3.Y - xyz_1.Y * xyz_3.X;
		if (Math.Abs(num) >= 1E-09)
		{
			double num2 = xyz_2.X - xyz_0.X;
			double num3 = xyz_2.Y - xyz_0.Y;
			double num4 = (num2 * xyz_3.Y - num3 * xyz_3.X) / num;
			return new XYZ(xyz_0.X + num4 * xyz_1.X, xyz_0.Y + num4 * xyz_1.Y, xyz_0.Z);
		}
		return xyz_0;
	}

	[CompilerGenerated]
	private bool tZjit9BrGJe(CurveElement curveElement_0)
	{
		if (!(((Element)curveElement_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.AsString() == "HT_L4_DRAFT_LINE"))
		{
			if (!string.IsNullOrEmpty(vh4itm8Ab6h.SelectedLineStyle) && curveElement_0.LineStyle != null)
			{
				return curveElement_0.LineStyle.Name == vh4itm8Ab6h.SelectedLineStyle;
			}
			return false;
		}
		return true;
	}

	internal static bool AZU9CMQia7rqcRuMGQ48()
	{
		return Mehk8pQigWbvQZsHfF7s == null;
	}
}

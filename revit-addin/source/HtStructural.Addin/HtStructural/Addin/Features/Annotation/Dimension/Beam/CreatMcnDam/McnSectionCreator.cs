using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam.CreatMcnDam;

using Parameter = Autodesk.Revit.DB.Parameter;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class McnSectionCreator
{
	internal static object zs3VXRwhJAw5VLXSUIJ0;

	public List<ElementId> KgIU5VoJsHQ(Document document_0, CreatMcnDamViewModel creatMcnDamViewModel_0)
	{
		List<ElementId> list = new List<ElementId>();
		using TransactionGroup transactionGroup = new TransactionGroup(document_0, "Tao Mat Cat Ngang Dam");
		transactionGroup.Start();
		using (Transaction transaction = new Transaction(document_0, "Tao MCN"))
		{
			transaction.Start();
			int num = 1;
			foreach (McnPickPoint pickedPoint in creatMcnDamViewModel_0.PickedPoints)
			{
				try
				{
					ElementId elementId = gPpU5nEA92q(document_0, pickedPoint, creatMcnDamViewModel_0, num);
					if (elementId != ElementId.InvalidElementId)
					{
						list.Add(elementId);
						num++;
					}
				}
				catch
				{
				}
			}
			transaction.Commit();
		}
		if (creatMcnDamViewModel_0.PlaceOnSheet && list.Count > 0)
		{
			obDU5H9jkSu(document_0, list, creatMcnDamViewModel_0);
		}
		transactionGroup.Assimilate();
		return list;
	}

	private ElementId gPpU5nEA92q(Document document_0, McnPickPoint mcnPickPoint_0, CreatMcnDamViewModel creatMcnDamViewModel_0, int int_0)
	{
		FamilyInstance nearestBeam = mcnPickPoint_0.NearestBeam;
		if (nearestBeam == null)
		{
			return ElementId.InvalidElementId;
		}
		if (!(nearestBeam.Location is LocationCurve locationCurve))
		{
			return ElementId.InvalidElementId;
		}
		if (locationCurve.Curve is Line line)
		{
			XYZ endPoint = line.GetEndPoint(0);
			XYZ xYZ = (line.GetEndPoint(1) - endPoint).Normalize();
			if (!(xYZ.X >= -0.001) || (Math.Abs(xYZ.X) < 0.001 && xYZ.Y < -0.001))
			{
				xYZ = xYZ.Negate();
			}
			ViewFamilyType viewFamilyType = ((!(Math.Abs(xYZ.X) > Math.Abs(xYZ.Y))) ? creatMcnDamViewModel_0.SelectedDetailTypeY : creatMcnDamViewModel_0.SelectedDetailTypeX);
			if (viewFamilyType == null)
			{
				viewFamilyType = creatMcnDamViewModel_0.DetailTypes.FirstOrDefault();
			}
			if (viewFamilyType != null)
			{
				XYZ xYZ2 = mcnPickPoint_0.WorldPoint;
				double num = 0.5;
				try
				{
					IntersectionResult intersectionResult = line.Project(xYZ2);
					if (intersectionResult != null)
					{
						num = intersectionResult.Parameter;
						line.ComputeRawParameter(num);
						xYZ2 = intersectionResult.XYZPoint;
					}
				}
				catch
				{
				}
				XYZ xYZ3 = xYZ;
				XYZ basisZ = XYZ.BasisZ;
				XYZ xYZ4 = basisZ.CrossProduct(xYZ3);
				if (xYZ4.IsZeroLength())
				{
					xYZ4 = XYZ.BasisX;
				}
				xYZ4 = xYZ4.Normalize();
				double beamWidth = GetBeamWidth(nearestBeam);
				double beamHeight = GetBeamHeight(nearestBeam);
				BoundingBoxXYZ boundingBoxXYZ = ((Element)nearestBeam).get_BoundingBox(document_0.ActiveView) ?? ((Element)nearestBeam).get_BoundingBox((View)null);
				XYZ origin = xYZ2;
				if (boundingBoxXYZ != null)
				{
					XYZ xYZ5 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					double z = xYZ5.Z;
					double num2 = xYZ4.DotProduct(xYZ5 - xYZ2);
					origin = new XYZ(xYZ2.X + xYZ4.X * num2, xYZ2.Y + xYZ4.Y * num2, z);
				}
				Transform identity = Transform.Identity;
				identity.Origin = origin;
				identity.BasisZ = xYZ3;
				identity.BasisY = basisZ;
				identity.BasisX = xYZ4;
				double num3 = creatMcnDamViewModel_0.OffsetSide / 304.8;
				double num4 = creatMcnDamViewModel_0.OffsetTop / 304.8;
				double num5 = creatMcnDamViewModel_0.OffsetBottom / 304.8;
				double z2 = creatMcnDamViewModel_0.FarClipOffset / 304.8;
				double num6 = beamWidth / 2.0 + num3;
				double num7 = beamHeight / 2.0;
				BoundingBoxXYZ boundingBoxXYZ2 = new BoundingBoxXYZ();
				boundingBoxXYZ2.Transform = identity;
				boundingBoxXYZ2.Min = new XYZ(0.0 - num6, 0.0 - (num7 + num5), 0.0);
				boundingBoxXYZ2.Max = new XYZ(num6, num7 + num4, z2);
				ViewSection viewSection = ViewSection.CreateDetail(document_0, viewFamilyType.Id, boundingBoxXYZ2);
				if (viewSection != null)
				{
					string text = ((Element)nearestBeam).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
					if (string.IsNullOrEmpty(text))
					{
						text = nearestBeam.Name;
					}
					string text2 = creatMcnDamViewModel_0.NamingRule.Replace("{Mark}", text).Replace("{STT}", int_0.ToString());
					try
					{
						viewSection.Name = text2;
					}
					catch
					{
						viewSection.Name = text2 + "_" + DateTime.Now.Ticks;
					}
					if (creatMcnDamViewModel_0.ScaleMCN > 0)
					{
						try
						{
							viewSection.Scale = creatMcnDamViewModel_0.ScaleMCN;
						}
						catch
						{
						}
					}
					mcnPickPoint_0.CreatedViewName = viewSection.Name;
					return viewSection.Id;
				}
				return ElementId.InvalidElementId;
			}
			return ElementId.InvalidElementId;
		}
		return ElementId.InvalidElementId;
	}

	public ViewSheet oEpU5sbrOb5(Document document_0, ElementId elementId_0)
	{
		if (elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return null;
		}
		foreach (ViewSheet item in new FilteredElementCollector(document_0).OfClass(typeof(ViewSheet)).Cast<ViewSheet>())
		{
			try
			{
				foreach (ElementId allViewport in item.GetAllViewports())
				{
					if (document_0.GetElement(allViewport) is Viewport viewport && viewport.ViewId == elementId_0)
					{
						return item;
					}
				}
			}
			catch
			{
			}
		}
		return null;
	}

	public void obDU5H9jkSu(Document document_0, List<ElementId> list_0, CreatMcnDamViewModel creatMcnDamViewModel_0)
	{
		using Transaction transaction = new Transaction(document_0, "Dat MCN vao Sheet");
		transaction.Start();
		try
		{
			ViewSheet viewSheet = oEpU5sbrOb5(document_0, creatMcnDamViewModel_0.McdViewId);
			if (viewSheet != null)
			{
				Viewport viewport = null;
				foreach (ElementId allViewport in viewSheet.GetAllViewports())
				{
					if (document_0.GetElement(allViewport) is Viewport viewport2 && viewport2.ViewId == creatMcnDamViewModel_0.McdViewId)
					{
						viewport = viewport2;
						break;
					}
				}
				if (viewport != null)
				{
					Outline boxOutline = viewport.GetBoxOutline();
					double x = boxOutline.MaximumPoint.X;
					double y = boxOutline.MaximumPoint.Y;
					double num = creatMcnDamViewModel_0.ViewSpacing / 304.8;
					_ = creatMcnDamViewModel_0.ViewSpacing / 304.8;
					double num2 = x + num;
					double num3 = y;
					foreach (ElementId item in list_0)
					{
						if (item == ElementId.InvalidElementId || !Viewport.CanAddViewToSheet(document_0, viewSheet.Id, item))
						{
							continue;
						}
						XYZ point = new XYZ(num2 + 0.3, num3 - 0.2, 0.0);
						Viewport viewport3 = Viewport.Create(document_0, viewSheet.Id, item, point);
						if (creatMcnDamViewModel_0.SelectedViewportTypeId != null && creatMcnDamViewModel_0.SelectedViewportTypeId != ElementId.InvalidElementId)
						{
							try
							{
								viewport3.ChangeTypeId(creatMcnDamViewModel_0.SelectedViewportTypeId);
							}
							catch
							{
							}
						}
						Outline boxOutline2 = viewport3.GetBoxOutline();
						if (boxOutline2 == null)
						{
							num2 += 0.5;
							continue;
						}
						double num4 = boxOutline2.MaximumPoint.X - boxOutline2.MinimumPoint.X;
						double x2 = boxOutline2.MinimumPoint.X;
						double num5 = num2 - x2;
						double y2 = boxOutline2.MaximumPoint.Y;
						double num6 = num3 - y2;
						XYZ boxCenter = viewport3.GetBoxCenter();
						XYZ boxCenter2 = new XYZ(boxCenter.X + num5, boxCenter.Y + num6, 0.0);
						viewport3.SetBoxCenter(boxCenter2);
						num2 += num4 + num;
					}
					transaction.Commit();
					TaskDialog.Show("Thanh cong", $"Da tao {list_0.Count} view MCN va dat vao Sheet {viewSheet.SheetNumber}.");
				}
				else
				{
					transaction.RollBack();
				}
			}
			else
			{
				TaskDialog.Show("Thong bao", "Khong tim thay Sheet chua view MCD. Bo qua buoc dat Sheet.");
				transaction.RollBack();
			}
		}
		catch (Exception ex)
		{
			transaction.RollBack();
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	public double GetBeamWidth(Element e)
	{
		if (e == null)
		{
			return 0.3;
		}
		try
		{
			Parameter parameter = e.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble();
			}
			parameter = e.LookupParameter("b") ?? e.LookupParameter("Width");
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble();
			}
			if (e.Document.GetElement(e.GetTypeId()) is ElementType elementType)
			{
				parameter = ((Element)elementType).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
				if (parameter != null && parameter.HasValue)
				{
					return parameter.AsDouble();
				}
				parameter = elementType.LookupParameter("b") ?? elementType.LookupParameter("Width");
				if (parameter != null && parameter.HasValue)
				{
					return parameter.AsDouble();
				}
			}
		}
		catch
		{
		}
		return 0.9842519685039369;
	}

	public double GetBeamHeight(Element e)
	{
		if (e == null)
		{
			return 1.9685039370078738;
		}
		try
		{
			Parameter parameter = e.get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble();
			}
			parameter = e.LookupParameter("h") ?? e.LookupParameter("Height");
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble();
			}
			if (e.Document.GetElement(e.GetTypeId()) is ElementType elementType)
			{
				parameter = ((Element)elementType).get_Parameter(BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
				if (parameter != null && parameter.HasValue)
				{
					return parameter.AsDouble();
				}
				parameter = elementType.LookupParameter("h") ?? elementType.LookupParameter("Height");
				if (parameter != null && parameter.HasValue)
				{
					return parameter.AsDouble();
				}
			}
		}
		catch
		{
		}
		return 1.9685039370078738;
	}

	public FamilyInstance C1IU5UKU9JS(XYZ xyz_0, List<FamilyInstance> list_0)
	{
		FamilyInstance result = null;
		double num = double.MaxValue;
		foreach (FamilyInstance item in list_0)
		{
			if (!(item.Location is LocationCurve locationCurve))
			{
				continue;
			}
			try
			{
				IntersectionResult intersectionResult = locationCurve.Curve.Project(xyz_0);
				if (intersectionResult != null && intersectionResult.Distance < num)
				{
					num = intersectionResult.Distance;
					result = item;
				}
			}
			catch
			{
			}
		}
		return result;
	}

	internal static bool aRPKNQwhDU8LaAtyDTb9()
	{
		return zs3VXRwhJAw5VLXSUIJ0 == null;
	}
}

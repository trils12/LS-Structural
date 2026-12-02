using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.ViewSheet.RenameBeamViews;

using Parameter = Autodesk.Revit.DB.Parameter;

using View = Autodesk.Revit.DB.View;

internal static class BeamViewRecognizer
{
	internal static object GGUfr1w21Gwk10G3cCRg;

	public static bool Supports(View view)
	{
		if (view == null || view.IsTemplate)
		{
			return false;
		}
		if (view.ViewType == ViewType.Section || view.ViewType == ViewType.Detail || view.ViewType == ViewType.Elevation || view.ViewType == ViewType.FloorPlan)
		{
			return true;
		}
		return view.ViewType == ViewType.EngineeringPlan;
	}

	public static BeamViewRenameItem NnJLluIofuo(Document document_0, View view_0, string string_0)
	{
		if (!Supports(view_0))
		{
			return null;
		}
		ElementCategoryType elementCategoryType = BeamViewNameParser.KF7LlQT5PT5(view_0.Name);
		bool flag;
		if (!(flag = view_0 is ViewPlan) || elementCategoryType != ElementCategoryType.Other || BeamViewNameParser.IpeLl6ckTEj(view_0.Name) != BeamViewRole.Other)
		{
			RenameBeamViewsService.DvwLlxCvQip(view_0.Name, out var _, out var string_2, out var string_3, out var bool_);
			BeamViewRenameItem beamViewRenameItem2 = new BeamViewRenameItem
			{
				ViewId = view_0.Id,
				CurrentName = view_0.Name,
				NewName = view_0.Name,
				OldMark = string_2,
				Category = elementCategoryType,
				ViewRole = (flag ? BeamViewRole.Plan : BeamViewNameParser.IpeLl6ckTEj(view_0.Name)),
				SheetInfo = string_0,
				SegmentSuffix = string_3,
				IsSplitSegment = bool_,
				RequiresReview = true,
				RecognitionReason = "Cần kiểm tra: không đọc được hình học view."
			};
			List<BeamViewCandidate> list = new List<BeamViewCandidate>();
			using (BoundingBoxXYZ boundingBoxXYZ = view_0.CropBox)
			{
				if (boundingBoxXYZ == null || !view_0.CropBoxActive)
				{
					return beamViewRenameItem2;
				}
				Transform inverse = boundingBoxXYZ.Transform.Inverse;
				double num = boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X;
				double num2 = boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y;
				if (num < 1E-08 || num2 < 1E-08)
				{
					return beamViewRenameItem2;
				}
				using ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new BuiltInCategory[3]
				{
					BuiltInCategory.OST_StructuralFraming,
					BuiltInCategory.OST_StructuralColumns,
					BuiltInCategory.OST_StructuralFoundation
				});
				using FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0, view_0.Id);
				foreach (Element item in filteredElementCollector.WherePasses(filter).WhereElementIsNotElementType())
				{
					ElementCategoryType elementCategoryType2 = s0HLl1DKkrn(item);
					if (elementCategoryType2 == ElementCategoryType.Other)
					{
						continue;
					}
					if (elementCategoryType2 == ElementCategoryType.Beam && elementCategoryType == ElementCategoryType.FoundationBeam)
					{
						elementCategoryType2 = ElementCategoryType.FoundationBeam;
					}
					using BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox(view_0) ?? item.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 == null)
					{
						continue;
					}
					List<XYZ> source = Corners(boundingBoxXYZ2).ToList();
					List<XYZ> source2 = source.Select(inverse.OfPoint).ToList();
					double num3 = Math.Max(boundingBoxXYZ.Min.X, source2.Min((XYZ p) => p.X));
					double num4 = Math.Min(boundingBoxXYZ.Max.X, source2.Max((XYZ p) => p.X));
					double num5 = Math.Max(boundingBoxXYZ.Min.Y, source2.Min((XYZ p) => p.Y));
					double num6 = Math.Min(boundingBoxXYZ.Max.Y, source2.Max((XYZ p) => p.Y));
					if (num4 >= num3 && !(num6 < num5) && !(source2.Max((XYZ p) => p.Z) < boundingBoxXYZ.Min.Z) && source2.Min((XYZ p) => p.Z) <= boundingBoxXYZ.Max.Z)
					{
						double num7 = (num3 + num4 - (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X)) / num;
						double num8 = (num5 + num6 - (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y)) / num2;
						List<double> source3 = source.Select((XYZ p) => (p - view_0.Origin).DotProduct(view_0.ViewDirection)).ToList();
						BeamViewRole role = KXDLl7u8aSm(item, view_0, elementCategoryType2, flag);
						list.Add(new BeamViewCandidate
						{
							Id = item.Id.bqynAg4Pog4(),
							Category = elementCategoryType2,
							Mark = fUALlOLoGrG(item),
							Role = role,
							Centrality = Math.Max(0.0, 1.0 - Math.Sqrt(num7 * num7 + num8 * num8)),
							IntersectsCut = (flag || (!(source3.Min() > 1E-06) && source3.Max() >= -1E-06))
						});
					}
				}
			}
			BeamViewCandidate beamViewCandidate2 = BeamViewNameParser.wpLLlXINlWe(list, string_2, view_0.Name, string_0, out var string_4);
			beamViewRenameItem2.RecognitionReason = string_4;
			if (beamViewCandidate2 == null)
			{
				return beamViewRenameItem2;
			}
			beamViewRenameItem2.PrimaryBeamId = new ElementId(beamViewCandidate2.Id);
			beamViewRenameItem2.Category = beamViewCandidate2.Category;
			beamViewRenameItem2.ModelMark = beamViewCandidate2.Mark;
			beamViewRenameItem2.ViewRole = beamViewCandidate2.Role;
			if (flag)
			{
				beamViewRenameItem2.RecognitionReason = "Mặt bằng: đối chiếu Mark, loại cấu kiện và vùng crop. " + string_4;
			}
			if (BeamViewNameParser.IpeLl6ckTEj(view_0.Name) != BeamViewRole.Mcn || beamViewCandidate2.Role == BeamViewRole.Mcn)
			{
				if (beamViewCandidate2.Role != BeamViewRole.Other)
				{
					if ((beamViewCandidate2.Role != BeamViewRole.Mcn && beamViewCandidate2.Role != BeamViewRole.Plan) || ((!(string_2 == view_0.Name) || elementCategoryType != ElementCategoryType.Other) && !string.Equals(BeamViewNameParser.XZBLlfb669k(view_0.Name, string_2, "__HT_MARK__"), view_0.Name, StringComparison.Ordinal)))
					{
						beamViewRenameItem2.RequiresReview = false;
						beamViewRenameItem2.IsSelected = beamViewCandidate2.Category == ElementCategoryType.Beam && !string.Equals(string_2, beamViewCandidate2.Mark, StringComparison.OrdinalIgnoreCase);
						return beamViewRenameItem2;
					}
					beamViewRenameItem2.RecognitionReason = "Cần kiểm tra: không tách được Mark trong tên view. " + string_4;
					return beamViewRenameItem2;
				}
				beamViewRenameItem2.RecognitionReason = "Cần kiểm tra: chưa xác định được hướng mặt cắt. " + string_4;
				return beamViewRenameItem2;
			}
			beamViewRenameItem2.RecognitionReason = "Cần kiểm tra: tên MCN không khớp hướng cấu kiện chính. " + string_4;
			return beamViewRenameItem2;
		}
		return null;
	}

	private static IEnumerable<XYZ> Corners(BoundingBoxXYZ box)
	{
		for (int x = 0; x < 2; x++)
		{
			for (int y = 0; y < 2; y++)
			{
				for (int z = 0; z < 2; z++)
				{
					yield return box.Transform.OfPoint(new XYZ((x != 0) ? box.Max.X : box.Min.X, (y != 0) ? box.Max.Y : box.Min.Y, (z != 0) ? box.Max.Z : box.Min.Z));
				}
			}
		}
	}

	private static ElementCategoryType s0HLl1DKkrn(Element element_0)
	{
		long num = element_0.Category?.Id.bqynAg4Pog4() ?? 0;
		if (num != -2001330L)
		{
			if (num != -2001300L)
			{
				if (num != -2001320L || !(element_0 is FamilyInstance { StructuralType: StructuralType.Beam } familyInstance))
				{
					return ElementCategoryType.Other;
				}
				ElementCategoryType elementCategoryType = BeamViewNameParser.KF7LlQT5PT5(fUALlOLoGrG(element_0));
				if (elementCategoryType != ElementCategoryType.FoundationBeam)
				{
					elementCategoryType = BeamViewNameParser.KF7LlQT5PT5(familyInstance.Symbol.FamilyName + " " + familyInstance.Name);
				}
				if (elementCategoryType == ElementCategoryType.FoundationBeam)
				{
					return elementCategoryType;
				}
				return ElementCategoryType.Beam;
			}
			return ElementCategoryType.Foundation;
		}
		return ElementCategoryType.Column;
	}

	private static BeamViewRole KXDLl7u8aSm(Element element_0, object object_1, ElementCategoryType elementCategoryType_0, bool bool_0)
	{
		if (!bool_0)
		{
			XYZ xYZ = null;
			if (element_0.Location is LocationCurve { Curve: Line curve })
			{
				xYZ = curve.Direction;
			}
			else if (elementCategoryType_0 == ElementCategoryType.Column && element_0 is FamilyInstance familyInstance)
			{
				xYZ = familyInstance.GetTransform().BasisZ;
			}
			if (xYZ != null)
			{
				return BeamViewNameParser.zdILl0CIZOv(xYZ.Normalize().DotProduct(((View)object_1).ViewDirection));
			}
			return BeamViewNameParser.IpeLl6ckTEj(((Element)object_1).Name);
		}
		if (BeamViewNameParser.IpeLl6ckTEj(((Element)object_1).Name) == BeamViewRole.Mcn)
		{
			return BeamViewRole.Mcn;
		}
		return BeamViewRole.Plan;
	}

	private static string fUALlOLoGrG(Element element_0)
	{
		Parameter parameter = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter != null)
		{
			string text = parameter.AsString();
			if (text == null)
			{
				obj = null;
			}
			else
			{
				obj = text.Trim();
				if (obj != null)
				{
					goto IL_0030;
				}
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_0030;
		IL_0030:
		return (string)obj;
	}

	internal static bool tTJ759w27xvmUrloappG()
	{
		return GGUfr1w21Gwk10G3cCRg == null;
	}
}

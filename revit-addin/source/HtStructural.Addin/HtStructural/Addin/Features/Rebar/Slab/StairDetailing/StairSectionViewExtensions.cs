using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Slab.StairDetailing;

public static class StairSectionViewExtensions
{
	internal static object Ih57p3wPFQHcXCsP3lWk;

	public static void nV4URIOG2yN(this object object_1, Document document_0, StairDetailingViewModel stairDetailingViewModel_0, object object_2)
	{
		if (((View)object_2).ViewType == ViewType.Section || ((View)object_2).ViewType == ViewType.Elevation || ((View)object_2).ViewType == ViewType.Detail)
		{
			Element element = stairDetailingViewModel_0.Model.CurrentStair?.StairElement;
			if (element == null)
			{
				return;
			}
			Plane plane = Plane.CreateByNormalAndOrigin(((View)object_2).ViewDirection, ((View)object_2).Origin);
			XYZ XGFZtkmy60u = ((View)object_2).RightDirection;
			List<ElementId> list = new List<ElementId>();
			if (element is Stairs stairs)
			{
				list.AddRange(stairs.GetStairsRuns());
				list.AddRange(stairs.GetStairsLandings());
			}
			if (!list.Any())
			{
				list.Add(element.Id);
			}
			stairDetailingViewModel_0.GeometryInfo.Clear();
			List<StairSectionInfo> list2 = new List<StairSectionInfo>();
			foreach (ElementId item2 in list)
			{
				Element element2 = document_0.GetElement(item2);
				if (element2 == null)
				{
					continue;
				}
				List<Curve> list3 = stairDetailingViewModel_0.uWdHkYM2x5m(element2, plane);
				if (list3 != null && list3.Any())
				{
					List<XYZ> source = list3.SelectMany((Curve c) => new XYZ[2]
					{
						c.GetEndPoint(0),
						c.GetEndPoint(1)
					}).ToList();
					double num = source.Min((XYZ p) => p.DotProduct(XGFZtkmy60u));
					double num2 = source.Max((XYZ p) => p.DotProduct(XGFZtkmy60u));
					if (!(Math.Abs(num2 - num) < 0.1))
					{
						XYZ pickedStartPoint = ((View)object_2).Origin + XGFZtkmy60u * (num - ((View)object_2).Origin.DotProduct(XGFZtkmy60u));
						XYZ pickedEndPoint = ((View)object_2).Origin + XGFZtkmy60u * (num2 - ((View)object_2).Origin.DotProduct(XGFZtkmy60u));
						StairSectionInfo item = new StairSectionInfo
						{
							ViewName = ((Element)object_2).Name,
							PickedStartPoint = pickedStartPoint,
							PickedEndPoint = pickedEndPoint,
							ViewNormal = ((View)object_2).ViewDirection,
							ViewRight = ((View)object_2).RightDirection,
							ViewUp = ((View)object_2).UpDirection,
							CuttingPlane = plane,
							Profiles = list3
						};
						list2.Add(item);
					}
				}
			}
			foreach (StairSectionInfo item3 in list2.OrderBy((StairSectionInfo s) => s.PickedStartPoint.DotProduct(XGFZtkmy60u)))
			{
				item3.Index = stairDetailingViewModel_0.GeometryInfo.Sections.Count;
				stairDetailingViewModel_0.GeometryInfo.Sections.Add(item3);
			}
			if (stairDetailingViewModel_0.GeometryInfo.Sections.Any())
			{
				stairDetailingViewModel_0.SelectedSection = stairDetailingViewModel_0.GeometryInfo.Sections[0];
				stairDetailingViewModel_0.UpdateCanvas();
			}
			else
			{
				TaskDialog.Show("HT Structural", "Không tìm thấy cấu kiện cầu thang nào cắt qua View này.");
			}
		}
		else
		{
			TaskDialog.Show("HT Structural", "Vui lòng mở một View Mặt cắt để sử dụng tính năng này.");
		}
	}

	private static XYZ LR0URyggasU(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3)
	{
		double x = xyz_1.X;
		double y = xyz_1.Y;
		double z = xyz_1.Z;
		double x2 = xyz_3.X;
		double y2 = xyz_3.Y;
		double z2 = xyz_3.Z;
		double num = xyz_2.X - xyz_0.X;
		double num2 = xyz_2.Y - xyz_0.Y;
		double num3 = xyz_2.Z - xyz_0.Z;
		double num4 = x * y2 - y * x2;
		if (Math.Abs(num4) >= 1E-10)
		{
			double num5 = (num * y2 - num2 * x2) / num4;
			return xyz_0 + xyz_1 * num5;
		}
		num4 = x * z2 - z * x2;
		if (!(Math.Abs(num4) < 1E-10))
		{
			double num6 = (num * z2 - num3 * x2) / num4;
			return xyz_0 + xyz_1 * num6;
		}
		num4 = y * z2 - z * y2;
		if (Math.Abs(num4) >= 1E-10)
		{
			double num7 = (num2 * z2 - num3 * y2) / num4;
			return xyz_0 + xyz_1 * num7;
		}
		return null;
	}

	internal static bool sCLAJFwPYm9QKilC1p5g()
	{
		return Ih57p3wPFQHcXCsP3lWk == null;
	}
}

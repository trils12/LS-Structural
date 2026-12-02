using System;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CAD2D.UI;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

internal static class Cad2dViewportPlacer
{
	private static object GKYTCarsKSMQYifwyK8B;

	public static Viewport OEycI9Zb8Ux(Document document_0, Element element_0, object object_1, XYZ xyz_0)
	{
		if (!((ViewSheet)object_1).IsPlaceholder)
		{
			if (!Viewport.CanAddViewToSheet(document_0, ((Element)object_1).Id, element_0.Id))
			{
				throw new InvalidOperationException("View khong the dat len Sheet nay.");
			}
			if (xyz_0 == null)
			{
				if (((ViewSheet)object_1).GetAllViewports().Count != 0)
				{
					throw new InvalidOperationException("Sheet da co viewport. Dung Dat len Sheet / Pick Point de tranh chong ban ve.");
				}
				BoundingBoxUV outline = ((View)object_1).Outline;
				xyz_0 = new XYZ((outline.Min.U + outline.Max.U) / 2.0, (outline.Min.V + outline.Max.V) / 2.0, 0.0);
			}
			Viewport viewport = Viewport.Create(document_0, ((Element)object_1).Id, element_0.Id, xyz_0);
			document_0.Regenerate();
			viewport.SetBoxCenter(xyz_0);
			return viewport;
		}
		throw new InvalidOperationException("Khong dat duoc Viewport tren Placeholder Sheet.");
	}

	public static void nGscIxZOKEx(object object_1, XYZ xyz_0)
	{
		if (object_1 != null && xyz_0 != null && !((Viewport)object_1).GetBoxCenter().IsAlmostEqualTo(xyz_0))
		{
			bool pinned = ((Element)object_1).Pinned;
			if (pinned)
			{
				((Element)object_1).Pinned = false;
			}
			((Viewport)object_1).SetBoxCenter(xyz_0);
			if (pinned)
			{
				((Element)object_1).Pinned = true;
			}
		}
	}

	internal static bool BxCQKhrsEThmupIq4c0w()
	{
		return GKYTCarsKSMQYifwyK8B == null;
	}
}

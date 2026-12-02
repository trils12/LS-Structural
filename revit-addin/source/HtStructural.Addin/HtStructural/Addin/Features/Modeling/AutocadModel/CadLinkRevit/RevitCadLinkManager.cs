using System;
using System.IO;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadLinkRevit;

using Parameter = Autodesk.Revit.DB.Parameter;

public class RevitCadLinkManager
{
	internal static object S7829yrnIEXygnN3kBvt;

	public ElementId z1OcXgat8CF(Document document_0, View view_0, string string_0, double[] double_0, bool bool_0, double[] double_1, bool bool_1 = false)
	{
		if (!File.Exists(string_0))
		{
			throw new FileNotFoundException("Khong tim thay file DWG: " + string_0);
		}
		View view = view_0 ?? document_0.ActiveView;
		if (view != null)
		{
			double num = 0.0032808398950131233;
			DWGImportOptions options = new DWGImportOptions
			{
				ColorMode = ImportColorMode.Preserved,
				Placement = ImportPlacement.Origin,
				Unit = ImportUnit.Millimeter,
				ThisViewOnly = true,
				VisibleLayersOnly = false
			};
			ElementId elementId = ElementId.InvalidElementId;
			if (!document_0.Link(string_0, options, view, out elementId) || !(elementId != ElementId.InvalidElementId))
			{
				throw new Exception("Revit tu choi nap file Link CAD nay:\n\n1. File sinh ra tu lenh WBlock bi loi (Proxy object, layer loi).\n2. Trong Vung chon co chua diem rac tang hinh nam xa vuot gioi han 20 miles (32km).\n\nVui long ve sinh file CAD hoac quet chon lai.");
			}
			Element element = document_0.GetElement(elementId);
			bool flag = false;
			if (element != null && element.Pinned)
			{
				flag = true;
				element.Pinned = false;
			}
			double num2 = ((double_1 != null && double_1.Length != 0) ? double_1[0] : 0.0);
			double num3 = ((double_1 != null && double_1.Length > 1) ? double_1[1] : 0.0);
			double num4 = ((double_1 != null && double_1.Length > 2) ? double_1[2] : 0.0);
			if (bool_0 && double_0 != null && double_0.Length >= 2)
			{
				num2 -= double_0[0] * num;
				num3 -= double_0[1] * num;
				num4 -= ((double_0.Length <= 2) ? 0.0 : double_0[2]) * num;
			}
			XYZ xYZ = new XYZ(num2, num3, num4);
			XYZ xYZ2 = XYZ.Zero;
			if (element is ImportInstance importInstance)
			{
				xYZ2 = importInstance.GetTransform().Origin;
			}
			XYZ xYZ3 = xYZ - xYZ2;
			xYZ3 = new XYZ(xYZ3.X, xYZ3.Y, 0.0);
			if (!xYZ3.IsAlmostEqualTo(XYZ.Zero))
			{
				ElementTransformUtils.MoveElement(document_0, elementId, xYZ3);
			}
			if (flag && element != null)
			{
				element.Pinned = true;
			}
			if (document_0.GetElement(elementId) is ImportInstance importInstance2)
			{
				Parameter parameter = ((Element)importInstance2).get_Parameter(BuiltInParameter.IMPORT_BACKGROUND);
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(1);
				}
			}
			if (bool_1)
			{
				OverrideGraphicSettings overrideGraphicSettings = view.GetElementOverrides(elementId);
				if (overrideGraphicSettings == null)
				{
					overrideGraphicSettings = new OverrideGraphicSettings();
				}
				overrideGraphicSettings.SetHalftone(halftone: true);
				view.SetElementOverrides(elementId, overrideGraphicSettings);
			}
			return elementId;
		}
		throw new InvalidOperationException("Khong xac dinh duoc View mat bang de Link CAD.");
	}

	public bool qBYcXa4U2Ex(Document document_0, ElementId elementId_0)
	{
		if (document_0 != null && !(elementId_0 == null) && !(elementId_0 == ElementId.InvalidElementId))
		{
			if (document_0.GetElement(elementId_0) is CADLinkType cADLinkType)
			{
				return cADLinkType.Reload() != null;
			}
			return false;
		}
		return false;
	}

	public bool TKqcXK19WgN(Document document_0, ElementId elementId_0, string string_0)
	{
		if (document_0 == null || elementId_0 == null || elementId_0 == ElementId.InvalidElementId)
		{
			return false;
		}
		if (File.Exists(string_0))
		{
			if (document_0.GetElement(elementId_0) is CADLinkType cADLinkType)
			{
				cADLinkType.LoadFrom(string_0);
				return true;
			}
			return false;
		}
		return false;
	}

	public bool o96cXEUFDHw(Document document_0, ElementId elementId_0, ElementId elementId_1)
	{
		if (document_0 != null)
		{
			bool result = false;
			if (elementId_1 != null && elementId_1 != ElementId.InvalidElementId)
			{
				try
				{
					document_0.Delete(elementId_1);
					result = true;
				}
				catch
				{
				}
			}
			if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
			{
				try
				{
					document_0.Delete(elementId_0);
					result = true;
				}
				catch
				{
				}
			}
			return result;
		}
		return false;
	}

	internal static bool JLrTE8rnyxXgOplSsdEQ()
	{
		return S7829yrnIEXygnN3kBvt == null;
	}
}

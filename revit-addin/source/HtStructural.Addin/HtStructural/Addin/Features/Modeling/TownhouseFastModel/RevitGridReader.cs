using System.Collections.Generic;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Import;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class RevitGridReader
{
	private static object bbySbjQrZ2bDphoJykOK;

	public GridImportResult R6al7cOVIMw(Document document_0)
	{
		List<ImportedGridLine> list = new List<ImportedGridLine>();
		Options options = new Options
		{
			IncludeNonVisibleObjects = false,
			ComputeReferences = false
		};
		foreach (ImportInstance item in new FilteredElementCollector(document_0).OfClass(typeof(ImportInstance)))
		{
			GeometryElement geometryElement = ((Element)item).get_Geometry(options);
			if (geometryElement != null)
			{
				PhIl7TZKUr9(document_0, geometryElement, item.GetTransform(), item.Name, list);
			}
		}
		foreach (RevitLinkInstance item2 in new FilteredElementCollector(document_0).OfClass(typeof(RevitLinkInstance)))
		{
			Document linkDocument = item2.GetLinkDocument();
			if (linkDocument == null)
			{
				continue;
			}
			Transform totalTransform = item2.GetTotalTransform();
			foreach (Grid item3 in new FilteredElementCollector(linkDocument).OfClass(typeof(Grid)))
			{
				Curve curve = item3.Curve;
				XYZ xyz_ = totalTransform.OfPoint(curve.GetEndPoint(0));
				XYZ xyz_2 = totalTransform.OfPoint(curve.GetEndPoint(1));
				list.Add(new ImportedGridLine(dx0l73aiMsT(xyz_), dx0l73aiMsT(xyz_2), ImportSourceKind.RevitLink, item2.Name, "Grids"));
			}
		}
		return new GridImportResult(list);
	}

	private static void PhIl7TZKUr9(Document document_0, GeometryElement geometryElement_0, Transform transform_0, string string_0, ICollection<ImportedGridLine> icollection_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			XYZ xyz_;
			XYZ xyz_2;
			object obj;
			if (!(item is GeometryInstance geometryInstance))
			{
				if (!(item is Line line))
				{
					continue;
				}
				xyz_ = transform_0.OfPoint(line.GetEndPoint(0));
				xyz_2 = transform_0.OfPoint(line.GetEndPoint(1));
				if (item.GraphicsStyleId == ElementId.InvalidElementId)
				{
					obj = string.Empty;
				}
				else
				{
					Element element = document_0.GetElement(item.GraphicsStyleId);
					if (element != null)
					{
						obj = element.Name;
						if (obj != null)
						{
							goto IL_005a;
						}
					}
					else
					{
						obj = null;
					}
					obj = string.Empty;
				}
				goto IL_005a;
			}
			PhIl7TZKUr9(document_0, geometryInstance.GetInstanceGeometry(), transform_0, string_0, icollection_0);
			continue;
			IL_005a:
			string string_1 = (string)obj;
			icollection_0.Add(new ImportedGridLine(dx0l73aiMsT(xyz_), dx0l73aiMsT(xyz_2), ImportSourceKind.CadLink, string_0, string_1));
		}
	}

	private static DraftPoint dx0l73aiMsT(XYZ xyz_0)
	{
		return new DraftPoint(xyz_0.X * 304.8, xyz_0.Y * 304.8);
	}

	internal static bool D3BGIOQrPL6iNPGSNZku()
	{
		return bbySbjQrZ2bDphoJykOK == null;
	}
}

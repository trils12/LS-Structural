using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class RevitTypeCatalogReader
{
	internal static object O0Ef6qQrJFQsgawAa9cl;

	public RevitProjectCatalog Fenl7RisjII(Document document_0)
	{
		if (document_0 != null)
		{
			List<string> ienumerable_;
			using (FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0))
			{
				ienumerable_ = (from Level item in filteredElementCollector.OfClass(typeof(Level)).WhereElementIsNotElementType()
					select item.Name).ToList();
			}
			List<RevitTypeInfo> list = new List<RevitTypeInfo>();
			using (FilteredElementCollector filteredElementCollector2 = new FilteredElementCollector(document_0))
			{
				foreach (ElementType item in filteredElementCollector2.WhereElementIsElementType().Cast<ElementType>())
				{
					if (!(item is FloorType floorType))
					{
						if (!(item is WallType wallType))
						{
							if (item is FamilySymbol { Category: not null } familySymbol)
							{
								switch ((long)familySymbol.Category.Id.bqynAg4Pog4())
								{
								case -2001330L:
								case -2000100L:
								{
									string string_3 = (string.IsNullOrWhiteSpace(familySymbol.FamilyName) ? familySymbol.Name : familySymbol.FamilyName);
									list.Add(new RevitTypeInfo("Structural Columns", string_3, familySymbol.Name));
									break;
								}
								case -2001300L:
								{
									string string_2 = ((!string.IsNullOrWhiteSpace(familySymbol.FamilyName)) ? familySymbol.FamilyName : familySymbol.Name);
									list.Add(new RevitTypeInfo("Structural Foundations", string_2, familySymbol.Name));
									break;
								}
								case -2001320L:
								{
									string string_ = (string.IsNullOrWhiteSpace(familySymbol.FamilyName) ? familySymbol.Name : familySymbol.FamilyName);
									list.Add(new RevitTypeInfo("Structural Framing", string_, familySymbol.Name));
									break;
								}
								}
							}
						}
						else if (wallType.Kind == WallKind.Basic)
						{
							string string_4 = (string.IsNullOrWhiteSpace(wallType.FamilyName) ? "Basic Wall" : wallType.FamilyName);
							list.Add(new RevitTypeInfo("Walls", string_4, wallType.Name));
						}
					}
					else if (floorType.Category == null || floorType.Category.Id.bqynAg4Pog4() != -2001300L)
					{
						string string_5 = (string.IsNullOrWhiteSpace(floorType.FamilyName) ? "Floor" : floorType.FamilyName);
						list.Add(new RevitTypeInfo("Floors", string_5, floorType.Name));
					}
				}
			}
			List<string> sourceIds = CanvasSourceStorage.rfql7Y6b0K5(document_0);
			IReadOnlyList<RevitLinkInfo> links = new RevitLinkUnderlayReader().C7glOMZl8b0(document_0);
			return new RevitProjectCatalog(ienumerable_, list, sourceIds, links);
		}
		throw new ArgumentNullException("document");
	}

	internal static bool A2lIeDQrDs120Buhw0hq()
	{
		return O0Ef6qQrJFQsgawAa9cl == null;
	}
}

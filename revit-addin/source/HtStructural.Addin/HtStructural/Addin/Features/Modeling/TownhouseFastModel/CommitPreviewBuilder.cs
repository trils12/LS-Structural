using System;
using System.Collections.Generic;
using System.Linq;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Application.Commit;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Validation;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class CommitPreviewBuilder
{
	private static object mbKSsiQyuNYiuvbKjWV2;

	public CommitPreview mhFMnD5MQKN(DraftDocument draftDocument_0, RevitProjectCatalog? revit = null)
	{
		List<CommitPreviewItem> list = new List<CommitPreviewItem>();
		foreach (DraftValidationMessage item in new DraftDocumentValidator().Validate(draftDocument_0))
		{
			string levelName = ((item.LevelId.HasValue && draftDocument_0.CJqlgHN2OXp(item.LevelId.Value, out var a1pAeylq2gKgmJQGorCV_)) ? a1pAeylq2gKgmJQGorCV_.Name : null);
			list.Add(new CommitPreviewItem((item.Severity != ValidationSeverity.Error) ? CommitDisposition.Warning : CommitDisposition.Error, item.Code, item.Message, item.EntityId, item.LevelId, levelName));
		}
		RevitProjectCatalog? revitProjectCatalog2 = revit;
		object obj;
		if (revitProjectCatalog2 == null)
		{
			obj = null;
		}
		else
		{
			obj = revitProjectCatalog2.ExistingSourceIds;
			if (obj != null)
			{
				goto IL_00ca;
			}
		}
		obj = Array.Empty<string>();
		goto IL_00ca;
		IL_00ca:
		HashSet<string> hashSet = new HashSet<string>((IEnumerable<string>)obj, StringComparer.OrdinalIgnoreCase);
		foreach (StructuralElement element in draftDocument_0.Elements)
		{
			list.Add(new CommitPreviewItem(hashSet.Contains(element.Id.ToString()) ? CommitDisposition.Update : CommitDisposition.Create, "ELEMENT_COMMIT", element.Category.ToString(), element.Id, element.LevelId));
		}
		foreach (DraftGrid grid in draftDocument_0.Grids)
		{
			list.Add(new CommitPreviewItem(hashSet.Contains(grid.Id.ToString()) ? CommitDisposition.Update : CommitDisposition.Create, "GRID_COMMIT", "Grid " + grid.Name, grid.Id));
		}
		if (revit != null)
		{
			foreach (DraftLevel item2 in draftDocument_0.Levels.Where((DraftLevel level) => !revit.LevelNames.Contains(level.Name, StringComparer.OrdinalIgnoreCase)))
			{
				list.Add(new CommitPreviewItem(CommitDisposition.Create, "LEVEL_CREATE", "Level " + item2.Name, null, item2.Id, item2.Name));
			}
			foreach (SectionProfile ufqJ5Najn1n in draftDocument_0.Sections)
			{
				if (draftDocument_0.Elements.Any((StructuralElement e) => e.SectionProfileId == ufqJ5Najn1n.Id))
				{
					string value = ufqJ5Najn1n.Usage.ToString();
					if (!revit.Types.Any((RevitTypeInfo type) => type.TypeName.Equals(ufqJ5Najn1n.Name, StringComparison.OrdinalIgnoreCase)))
					{
						list.Add(new CommitPreviewItem(CommitDisposition.Warning, "TYPE_MAPPING_REQUIRED", $"Chưa có type Revit khớp tiết diện {ufqJ5Najn1n.Name} ({value}) (Sẽ tự tạo Type khi dựng)."));
					}
				}
			}
		}
		return new CommitPreview(list);
	}

	internal static bool AQsq9PQy1fVXGYbZk5di()
	{
		return mbKSsiQyuNYiuvbKjWV2 == null;
	}
}

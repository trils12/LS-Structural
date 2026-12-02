using System;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal static class StairRevitContextLoader
{
	private static object xlyrlLrLT7UFaOEly0dY;

	public static StairRevitContext avAcd0oSHes(UIApplication uiapplication_0)
	{
		Document document = uiapplication_0?.ActiveUIDocument?.Document;
		if (document == null)
		{
			throw new InvalidOperationException("Không có Project Revit đang hoạt động.");
		}
		StairRevitContext stairRevitContext = new StairRevitContext
		{
			DocumentTitle = document.Title
		};
		foreach (ViewFamilyType item in new FilteredElementCollector(document).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().OrderBy((ViewFamilyType item) => item.Name, StringComparer.CurrentCultureIgnoreCase)
			.ToList())
		{
			if (item.ViewFamily != ViewFamily.StructuralPlan)
			{
				if (item.ViewFamily == ViewFamily.Detail)
				{
					stairRevitContext.DetailViewTypes.Add(P7bcd2QWTxj(item));
				}
			}
			else
			{
				stairRevitContext.StructuralPlanTypes.Add(P7bcd2QWTxj(item));
			}
		}
		foreach (View item2 in (from View view in new FilteredElementCollector(document).OfClass(typeof(View))
			where view.IsTemplate
			select view).OrderBy((View view) => view.Name, StringComparer.CurrentCultureIgnoreCase))
		{
			if (item2.ViewType != ViewType.EngineeringPlan)
			{
				if (item2.ViewType == ViewType.Detail)
				{
					stairRevitContext.SectionTemplates.Add(P7bcd2QWTxj(item2));
				}
			}
			else
			{
				stairRevitContext.PlanTemplates.Add(P7bcd2QWTxj(item2));
			}
		}
		foreach (TextNoteType item3 in new FilteredElementCollector(document).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().OrderBy((TextNoteType item) => item.Name, StringComparer.CurrentCultureIgnoreCase))
		{
			stairRevitContext.TextNoteTypes.Add(P7bcd2QWTxj(item3));
		}
		Category category = Category.GetCategory(document, BuiltInCategory.OST_Lines);
		if (category != null && category.SubCategories != null)
		{
			foreach (Category item4 in category.SubCategories.Cast<Category>().OrderBy((Category cat) => cat.Name, StringComparer.CurrentCultureIgnoreCase))
			{
				GraphicsStyle graphicsStyle = item4.GetGraphicsStyle(GraphicsStyleType.Projection);
				if (graphicsStyle != null)
				{
					stairRevitContext.LineStyles.Add(new NamedElementIdOption
					{
						Id = graphicsStyle.Id,
						Name = item4.Name
					});
				}
			}
		}
		return stairRevitContext;
	}

	private static NamedElementIdOption P7bcd2QWTxj(Element element_0)
	{
		return new NamedElementIdOption
		{
			Id = element_0.Id,
			Name = element_0.Name
		};
	}

	internal static bool HLlyNQrL3AtOpQCi96ay()
	{
		return xlyrlLrLT7UFaOEly0dY == null;
	}
}

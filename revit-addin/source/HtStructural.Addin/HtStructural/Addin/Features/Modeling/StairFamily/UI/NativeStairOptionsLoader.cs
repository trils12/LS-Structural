using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.StairFamily.Models;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.StairFamily.UI;

internal static class NativeStairOptionsLoader
{
	internal static object bsV558rUAJIHSKloJAdG;

	public static NativeStairRevitOptions K9GcYlQMRoV(UIApplication uiapplication_0)
	{
		object obj;
		NativeStairRevitOptions nativeStairRevitOptions2;
		NativeStairElementOption nativeStairElementOption2;
		object obj2;
		if (uiapplication_0 != null)
		{
			UIDocument activeUIDocument = uiapplication_0.ActiveUIDocument;
			if (activeUIDocument != null)
			{
				obj = activeUIDocument.Document;
				if (obj != null)
				{
					Document document = (Document)obj;
					nativeStairRevitOptions2 = new NativeStairRevitOptions
					{
						DocumentTitle = document.Title
					};
					nativeStairRevitOptions2.Levels.AddRange(from Level level in new FilteredElementCollector(document).OfClass(typeof(Level)).WhereElementIsNotElementType()
						orderby level.Elevation
						select new NativeStairElementOption
						{
							Id = level.Id,
							Name = level.Name,
							ElevationInternal = level.Elevation
						});
					foreach (StairsType item in new FilteredElementCollector(document).OfClass(typeof(StairsType)).WhereElementIsElementType().Cast<StairsType>()
						.OrderBy((StairsType type) => type.Name, StringComparer.CurrentCultureIgnoreCase))
					{
						nativeStairRevitOptions2.StairTypes.Add(new NativeStairElementOption
						{
							Id = item.Id,
							Name = item.Name,
							RelatedRunTypeId = item.RunType,
							RelatedLandingTypeId = item.LandingType
						});
					}
					xDWcYMCAqhX<StairsRunType>(document, nativeStairRevitOptions2.RunTypes);
					xDWcYMCAqhX<StairsLandingType>(document, nativeStairRevitOptions2.LandingTypes);
					nativeStairRevitOptions2.RailingChoices.Add(new StairRailingOption
					{
						Mode = NativeStairRailingMode.KeepDefault,
						Name = "Giữ lan can mặc định"
					});
					nativeStairRevitOptions2.RailingChoices.Add(new StairRailingOption
					{
						Mode = NativeStairRailingMode.None,
						Name = "Không tạo lan can"
					});
					foreach (RailingType item2 in new FilteredElementCollector(document).OfClass(typeof(RailingType)).WhereElementIsElementType().Cast<RailingType>()
						.OrderBy((RailingType type) => type.Name, StringComparer.CurrentCultureIgnoreCase))
					{
						nativeStairRevitOptions2.RailingChoices.Add(new StairRailingOption
						{
							Mode = NativeStairRailingMode.ChangeType,
							TypeId = item2.Id,
							Name = "Đổi sang: " + item2.Name
						});
					}
					Level k1qhxyQ4rew = uiapplication_0.ActiveUIDocument.ActiveView?.GenLevel;
					NativeStairElementOption eLShxSNdIEQ = ((k1qhxyQ4rew != null) ? nativeStairRevitOptions2.Levels.FirstOrDefault((NativeStairElementOption item) => item.Id.bqynAg4Pog4() == k1qhxyQ4rew.Id.bqynAg4Pog4()) : nativeStairRevitOptions2.Levels.FirstOrDefault());
					if (eLShxSNdIEQ == null)
					{
						eLShxSNdIEQ = nativeStairRevitOptions2.Levels.FirstOrDefault();
					}
					nativeStairElementOption2 = ((eLShxSNdIEQ != null) ? nativeStairRevitOptions2.Levels.FirstOrDefault((NativeStairElementOption item) => item.ElevationInternal > eLShxSNdIEQ.ElevationInternal + 1E-09) : null);
					NativeStairElementOption nativeStairElementOption3 = eLShxSNdIEQ;
					if (nativeStairElementOption3 != null)
					{
						obj2 = nativeStairElementOption3.Id;
						if (obj2 != null)
						{
							goto IL_02b1;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = ElementId.InvalidElementId;
					goto IL_02b1;
				}
			}
			else
			{
				obj = null;
			}
		}
		else
		{
			obj = null;
		}
		throw new InvalidOperationException("Không có Project Revit đang hoạt động.");
		IL_036f:
		object obj3;
		nativeStairRevitOptions2.SuggestedTopLevelId = (ElementId)obj3;
		return nativeStairRevitOptions2;
		IL_02b1:
		nativeStairRevitOptions2.SuggestedBaseLevelId = (ElementId)obj2;
		if (nativeStairElementOption2 != null)
		{
			obj3 = nativeStairElementOption2.Id;
			if (obj3 != null)
			{
				goto IL_036f;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = ElementId.InvalidElementId;
		goto IL_036f;
	}

	private static void xDWcYMCAqhX<T>(Document document_0, ICollection<NativeStairElementOption> icollection_0) where T : ElementType
	{
		foreach (T item in new FilteredElementCollector(document_0).OfClass(typeof(T)).WhereElementIsElementType().Cast<T>()
			.OrderBy((T type) => type.Name, StringComparer.CurrentCultureIgnoreCase))
		{
			icollection_0.Add(new NativeStairElementOption
			{
				Id = item.Id,
				Name = item.Name
			});
		}
	}

	internal static bool IWVFORrUFfC27vMToaYl()
	{
		return bsV558rUAJIHSKloJAdG == null;
	}
}

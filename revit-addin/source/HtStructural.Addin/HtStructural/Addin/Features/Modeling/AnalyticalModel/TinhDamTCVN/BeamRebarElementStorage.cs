using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class BeamRebarElementStorage
{
	private static object SURs6JQx2d9QI08YW7C9;

	public static bool TuFeTj92OFd(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				BeamRebarSchemaFields beamRebarSchemaFields = HtSchemaRegistry.gc8sR5Plh5B();
				Entity entity = element_0.GetEntity(beamRebarSchemaFields.Schema);
				return entity.IsValid() && !entity.Schema.GUID.Equals(Guid.Empty);
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public static bool SBFeTNh8YXn(Element element_0, out BeamRebarStorageRecord beamRebarStorageRecord_0)
	{
		beamRebarStorageRecord_0 = null;
		if (element_0 == null)
		{
			return false;
		}
		try
		{
			BeamRebarSchemaFields beamRebarSchemaFields = HtSchemaRegistry.gc8sR5Plh5B();
			Entity entity = element_0.GetEntity(beamRebarSchemaFields.Schema);
			if (!entity.IsValid())
			{
				return false;
			}
			string text = entity.Get<string>(beamRebarSchemaFields.ConfigPayloadJsonField) ?? string.Empty;
			if (string.IsNullOrWhiteSpace(text))
			{
				return false;
			}
			beamRebarStorageRecord_0 = new BeamRebarStorageRecord
			{
				BeamName = (entity.Get<string>(beamRebarSchemaFields.BeamNameField) ?? string.Empty),
				GroupGuid = entity.Get<Guid>(beamRebarSchemaFields.GroupGuidField),
				SourceModule = (entity.Get<string>(beamRebarSchemaFields.SourceModuleField) ?? "VeThep"),
				Status = (entity.Get<string>(beamRebarSchemaFields.StatusField) ?? "Detailed"),
				DataVersion = entity.Get<int>(beamRebarSchemaFields.DataVersionField),
				ConfigPayloadJson = text,
				LastUpdatedEpoch = entity.Get<long>(beamRebarSchemaFields.LastUpdatedEpochField)
			};
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static string tgseTc4CSi7(Element element_0)
	{
		if (!SBFeTNh8YXn(element_0, out var eqBI50eTHy9RJi7239km_))
		{
			return null;
		}
		return eqBI50eTHy9RJi7239km_?.ConfigPayloadJson;
	}

	public static void bHTeTTU6ZI7(Element element_0, string string_0, string string_1 = null, string string_2 = "VeThep", string string_3 = "Detailed", Guid? nullable_0 = null)
	{
		if (element_0 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		Document document = element_0.Document;
		if (document == null)
		{
			return;
		}
		Guid guid_ = nullable_0 ?? Guid.NewGuid();
		if (!document.IsModifiable)
		{
			using (Transaction transaction = new Transaction(document, "HT Save Beam Rebar Storage"))
			{
				transaction.Start();
				wqReTJvgfo9(element_0, string_0, string_1, string_2, string_3, guid_);
				transaction.Commit();
				return;
			}
		}
		wqReTJvgfo9(element_0, string_0, string_1, string_2, string_3, guid_);
	}

	public static void TnCeT3Ec4E3(Document document_0, IEnumerable<Element> ienumerable_0, string string_0, string string_1 = null, string string_2 = "VeThep", string string_3 = "Detailed", Guid? nullable_0 = null)
	{
		if (ienumerable_0 == null || string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		List<Element> list = ienumerable_0.Where((Element b) => b?.IsValidObject ?? false).ToList();
		if (list.Count == 0)
		{
			return;
		}
		if (document_0 == null)
		{
			document_0 = list[0].Document;
		}
		if (document_0 == null)
		{
			return;
		}
		Guid guid_ = nullable_0 ?? Guid.NewGuid();
		if (!document_0.IsModifiable)
		{
			using (Transaction transaction = new Transaction(document_0, "HT Save Beam Rebar Storage"))
			{
				transaction.Start();
				foreach (Element item in list)
				{
					try
					{
						wqReTJvgfo9(item, string_0, string_1, string_2, string_3, guid_);
					}
					catch
					{
					}
				}
				transaction.Commit();
				return;
			}
		}
		foreach (Element item2 in list)
		{
			try
			{
				wqReTJvgfo9(item2, string_0, string_1, string_2, string_3, guid_);
			}
			catch
			{
			}
		}
	}

	public static IList<Element> uQneTZoA0IV(Document document_0)
	{
		if (document_0 != null)
		{
			try
			{
				ExtensibleStorageFilter filter = new ExtensibleStorageFilter(HtSchemaGuids.tWEsJsJKii0);
				return new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming).WherePasses(filter)
					.WhereElementIsNotElementType()
					.ToList();
			}
			catch
			{
				return new List<Element>();
			}
		}
		return new List<Element>();
	}

	public static Element PC1eTPYONyI(Document document_0, Guid guid_0)
	{
		if (document_0 == null || guid_0.Equals(Guid.Empty))
		{
			return null;
		}
		foreach (Element item in uQneTZoA0IV(document_0))
		{
			if (SBFeTNh8YXn(item, out var eqBI50eTHy9RJi7239km_) && eqBI50eTHy9RJi7239km_.GroupGuid.Equals(guid_0))
			{
				return item;
			}
		}
		return null;
	}

	public static void E8ReTRiHTdy(Document document_0, IEnumerable<Element> ienumerable_0)
	{
		if (ienumerable_0 == null)
		{
			return;
		}
		List<Element> vxOJVaGxtuo = ienumerable_0.Where((Element b) => b?.IsValidObject ?? false).ToList();
		if (vxOJVaGxtuo.Count == 0)
		{
			return;
		}
		if (document_0 == null)
		{
			document_0 = vxOJVaGxtuo[0].Document;
		}
		if (document_0 == null)
		{
			return;
		}
		BeamRebarSchemaFields diXJVKPtuR7 = HtSchemaRegistry.gc8sR5Plh5B();
		if (diXJVKPtuR7?.Schema == null)
		{
			return;
		}
		Action action = () =>
		{
			foreach (Element item in vxOJVaGxtuo)
			{
				try
				{
					if (TuFeTj92OFd(item))
					{
						item.DeleteEntity(diXJVKPtuR7.Schema);
					}
				}
				catch
				{
				}
			}
		};
		if (!document_0.IsModifiable)
		{
			using (Transaction transaction = new Transaction(document_0, "HT Clear Beam Rebar Storage"))
			{
				transaction.Start();
				action();
				transaction.Commit();
				return;
			}
		}
		action();
	}

	private static void wqReTJvgfo9(Element element_0, object object_1, object object_2, object object_3, object object_4, Guid guid_0)
	{
		BeamRebarSchemaFields beamRebarSchemaFields = HtSchemaRegistry.gc8sR5Plh5B();
		Entity entity = new Entity(beamRebarSchemaFields.Schema);
		entity.Set(beamRebarSchemaFields.BeamNameField, (string)(object_2 ?? string.Empty));
		entity.Set(beamRebarSchemaFields.GroupGuidField, guid_0);
		entity.Set(beamRebarSchemaFields.SourceModuleField, (string)(object_3 ?? "VeThep"));
		entity.Set(beamRebarSchemaFields.StatusField, (string)(object_4 ?? "Detailed"));
		entity.Set(beamRebarSchemaFields.DataVersionField, 1);
		entity.Set(beamRebarSchemaFields.ConfigPayloadJsonField, (string)(object_1 ?? string.Empty));
		entity.Set(beamRebarSchemaFields.LastUpdatedEpochField, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
		element_0.SetEntity(entity);
	}

	internal static bool mq9J9pQxfDLsV3QfjcgT()
	{
		return SURs6JQx2d9QI08YW7C9 == null;
	}
}

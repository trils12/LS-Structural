using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using HtStructural.Addin.Features.Modeling.SteelStair.Models;

namespace HtStructural.Addin.Features.Modeling.SteelStair.UI;

public static class SteelStairDesignStorage
{
	private static readonly Guid k8HeFEnkfc8;

	private static object Y7ZqPMQPaE0CvKoSJ7Y7;

	public static void Save(Document document, SteelStairDesign design)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		if (design == null)
		{
			throw new ArgumentNullException("design");
		}
		Schema schema = ucXeFKoicER();
		DataStorage dataStorage = m8geFaSWGuB(document, design.DesignId) ?? DataStorage.Create(document);
		dataStorage.Name = "HT_SteelStair_" + design.DesignId;
		Entity entity = new Entity(schema);
		entity.Set("DesignId", design.DesignId);
		entity.Set("DesignData", SteelStairSessionSerializer.PjkeFk9d4kA(design, bool_0: false));
		dataStorage.SetEntity(entity);
	}

	public static bool OMbeFOxowng(Document document_0, string string_0, out SteelStairDesign steelStairDesign_0)
	{
		steelStairDesign_0 = null;
		if (document_0 != null && !string.IsNullOrWhiteSpace(string_0))
		{
			Schema schema = Schema.Lookup(k8HeFEnkfc8);
			if (schema == null)
			{
				return false;
			}
			DataStorage dataStorage = m8geFaSWGuB(document_0, string_0);
			if (dataStorage != null)
			{
				steelStairDesign_0 = OhheFg97nwU(dataStorage, schema);
				return steelStairDesign_0 != null;
			}
			return false;
		}
		return false;
	}

	public static List<SteelStairDesign> URjeFqC266i(Document document_0)
	{
		List<SteelStairDesign> list = new List<SteelStairDesign>();
		if (document_0 != null)
		{
			Schema schema = Schema.Lookup(k8HeFEnkfc8);
			if (schema != null)
			{
				foreach (DataStorage item in from DataStorage item in new FilteredElementCollector(document_0).OfClass(typeof(DataStorage))
					where (item.Name ?? string.Empty).StartsWith("HT_SteelStair_", StringComparison.Ordinal)
					select item)
				{
					SteelStairDesign steelStairDesign = OhheFg97nwU(item, schema);
					if (steelStairDesign != null)
					{
						list.Add(steelStairDesign);
					}
				}
				return list.OrderByDescending((SteelStairDesign d) => d.SavedAtUtc ?? DateTime.MinValue).ToList();
			}
			return list;
		}
		return list;
	}

	private static SteelStairDesign OhheFg97nwU(Element element_0, Schema schema_0)
	{
		try
		{
			Entity entity = element_0.GetEntity(schema_0);
			if (!entity.IsValid())
			{
				return null;
			}
			return SteelStairSessionSerializer.yjoeFANmHsJ(entity.Get<string>("DesignData"));
		}
		catch
		{
			return null;
		}
	}

	private static DataStorage m8geFaSWGuB(Document document_0, string string_0)
	{
		string wUvJPi5qDe9 = "HT_SteelStair_" + string_0;
		return new FilteredElementCollector(document_0).OfClass(typeof(DataStorage)).Cast<DataStorage>().FirstOrDefault((DataStorage item) => string.Equals(item.Name, wUvJPi5qDe9, StringComparison.Ordinal));
	}

	private static Schema ucXeFKoicER()
	{
		Schema schema = Schema.Lookup(k8HeFEnkfc8);
		if (schema == null)
		{
			SchemaBuilder schemaBuilder = new SchemaBuilder(k8HeFEnkfc8);
			schemaBuilder.SetSchemaName("HtStructuralSteelStairDesign");
			schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
			schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
			schemaBuilder.AddSimpleField("DesignId", typeof(string));
			schemaBuilder.AddSimpleField("DesignData", typeof(string));
			return schemaBuilder.Finish();
		}
		return schema;
	}

	static SteelStairDesignStorage()
	{
		k8HeFEnkfc8 = new Guid("e2d984d6-e472-46d1-bd73-e88a48f2b411");
	}

	internal static bool xBInmsQPKNKXAOgldmr8()
	{
		return Y7ZqPMQPaE0CvKoSJ7Y7 == null;
	}
}

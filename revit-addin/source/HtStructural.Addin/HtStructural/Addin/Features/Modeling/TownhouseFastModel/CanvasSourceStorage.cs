using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

internal static class CanvasSourceStorage
{
	private static readonly Guid duyl7t70Yqq;

	internal static object cBvfoNQr0fGRmPToGgNP;

	public static void d44l7Fm7ApK(Element element_0, DraftProjectId draftProjectId_0, DraftEntityId draftEntityId_0)
	{
		Schema schema = Pual7pp2Zhb();
		Entity entity = new Entity(schema);
		entity.Set(schema.GetField("SourceId"), draftEntityId_0.ToString());
		entity.Set(schema.GetField("ProjectId"), draftProjectId_0.ToString());
		element_0.SetEntity(entity);
	}

	public static Element? Find(Document document, string sourceId)
	{
		return new FilteredElementCollector(document).WhereElementIsNotElementType().FirstOrDefault((Element item) => Nmdl7dtsV4K(item) == sourceId);
	}

	public static List<string> rfql7Y6b0K5(Document document_0)
	{
		return (from item in new FilteredElementCollector(document_0).WhereElementIsNotElementType().Select(Nmdl7dtsV4K)
			where !string.IsNullOrWhiteSpace(item)
			select item).Cast<string>().ToList();
	}

	private static string? Nmdl7dtsV4K(Element element_0)
	{
		Schema schema = Schema.Lookup(duyl7t70Yqq);
		if (schema == null)
		{
			return null;
		}
		Entity entity = element_0.GetEntity(schema);
		if (entity.IsValid())
		{
			return entity.Get<string>(schema.GetField("SourceId"));
		}
		return null;
	}

	private static Schema Pual7pp2Zhb()
	{
		Schema schema = Schema.Lookup(duyl7t70Yqq);
		if (schema != null)
		{
			return schema;
		}
		SchemaBuilder schemaBuilder = new SchemaBuilder(duyl7t70Yqq);
		schemaBuilder.SetSchemaName("HtTownhouseCanvasSource");
		schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
		schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
		schemaBuilder.AddSimpleField("SourceId", typeof(string));
		schemaBuilder.AddSimpleField("ProjectId", typeof(string));
		return schemaBuilder.Finish();
	}

	static CanvasSourceStorage()
	{
		duyl7t70Yqq = new Guid("E5E7647C-08F6-4F30-9D4B-5A77B2A2EAC1");
	}

	internal static bool posWW7Qr2jJbdsXpTLkC()
	{
		return cBvfoNQr0fGRmPToGgNP == null;
	}
}

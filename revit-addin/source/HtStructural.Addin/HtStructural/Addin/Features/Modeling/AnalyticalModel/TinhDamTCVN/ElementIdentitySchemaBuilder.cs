using System;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class ElementIdentitySchemaBuilder
{
	internal static object tbhEdHwlVCkVoehh58Os;

	public static Schema aGcsD5P0UfC()
	{
		Schema schema = Schema.Lookup(HtSchemaGuids.z5KsRpTGm4Q);
		if (schema != null)
		{
			return schema;
		}
		SchemaBuilder schemaBuilder = new SchemaBuilder(HtSchemaGuids.z5KsRpTGm4Q);
		schemaBuilder.SetSchemaName("HT_Core_ElementIdentity_V1");
		schemaBuilder.SetDocumentation("HT_Structural persistent element identity. Stores unique identity, parent lineage, and audit state.");
		schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
		schemaBuilder.SetWriteAccessLevel(AccessLevel.Vendor);
		schemaBuilder.SetVendorId("HTST");
		schemaBuilder.AddSimpleField("ObjectGuid", typeof(Guid)).SetDocumentation("Stable HT object identity GUID.");
		schemaBuilder.AddSimpleField("ParentGuid", typeof(Guid)).SetDocumentation("Parent object identity GUID when copied or split.");
		schemaBuilder.AddSimpleField("DataVersion", typeof(int)).SetDocumentation("Data contract version.");
		schemaBuilder.AddSimpleField("SourceModule", typeof(string)).SetDocumentation("The module that created or last modified this entity.");
		schemaBuilder.AddSimpleField("Status", typeof(string)).SetDocumentation("Sync or lifecycle status (Draft, Synced, Modified, etc.).");
		schemaBuilder.AddSimpleField("CreatedEpoch", typeof(long)).SetDocumentation("Unix timestamp (ms) when created.");
		schemaBuilder.AddSimpleField("ModifiedEpoch", typeof(long)).SetDocumentation("Unix timestamp (ms) when last updated.");
		return schemaBuilder.Finish();
	}

	internal static bool cyr6pNwlntiXK4w2SHfO()
	{
		return tbhEdHwlVCkVoehh58Os == null;
	}
}

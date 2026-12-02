using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class FemSessionSchemaBuilder
{
	private static object BlSafhwlxI5lCOtFy7o1;

	public static Schema SursDkRrps4()
	{
		Schema schema = Schema.Lookup(HtSchemaGuids.lbusJHkrbH9);
		if (schema != null)
		{
			return schema;
		}
		SchemaBuilder schemaBuilder = new SchemaBuilder(HtSchemaGuids.lbusJHkrbH9);
		schemaBuilder.SetSchemaName("HT_Fem_Session_V1");
		schemaBuilder.SetDocumentation("HT_Structural FEM 3D Analysis and Strip/Pile Foundation session data.");
		schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
		schemaBuilder.SetWriteAccessLevel(AccessLevel.Vendor);
		schemaBuilder.SetVendorId("HTST");
		schemaBuilder.AddSimpleField("SessionTitle", typeof(string)).SetDocumentation("Project or session title.");
		schemaBuilder.AddSimpleField("ArchitectureVersion", typeof(int)).SetDocumentation("Storage architecture version.");
		schemaBuilder.AddSimpleField("SessionPayloadJson", typeof(string)).SetDocumentation("Compact FEM session configuration and foundation models JSON.");
		schemaBuilder.AddSimpleField("LastUpdatedEpoch", typeof(long)).SetDocumentation("Unix timestamp (ms) of the last save.");
		return schemaBuilder.Finish();
	}

	internal static bool UOElRywlmytAlQORbjbx()
	{
		return BlSafhwlxI5lCOtFy7o1 == null;
	}
}

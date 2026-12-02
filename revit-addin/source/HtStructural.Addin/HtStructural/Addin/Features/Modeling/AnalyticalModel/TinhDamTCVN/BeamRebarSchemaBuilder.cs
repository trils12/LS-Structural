using System;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class BeamRebarSchemaBuilder
{
	private static object xZ7soEwepR9juqqmfMfl;

	public static Schema GSysDSW9Xb3()
	{
		Schema schema = Schema.Lookup(HtSchemaGuids.tWEsJsJKii0);
		if (schema == null)
		{
			SchemaBuilder schemaBuilder = new SchemaBuilder(HtSchemaGuids.tWEsJsJKii0);
			schemaBuilder.SetSchemaName("HT_Beam_Rebar_V1");
			schemaBuilder.SetDocumentation("HT_Structural Beam rebar detailing and design configuration.");
			schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
			schemaBuilder.SetWriteAccessLevel(AccessLevel.Vendor);
			schemaBuilder.SetVendorId("HTST");
			schemaBuilder.AddSimpleField("BeamName", typeof(string)).SetDocumentation("Beam or Beam Group mark name (e.g. D1, B1-2).");
			schemaBuilder.AddSimpleField("GroupGuid", typeof(Guid)).SetDocumentation("GUID grouping continuous beam spans together.");
			schemaBuilder.AddSimpleField("SourceModule", typeof(string)).SetDocumentation("Source module (TinhDam or VeThep).");
			schemaBuilder.AddSimpleField("Status", typeof(string)).SetDocumentation("Status (Designed or Detailed).");
			schemaBuilder.AddSimpleField("DataVersion", typeof(int)).SetDocumentation("Payload data structure version.");
			schemaBuilder.AddSimpleField("ConfigPayloadJson", typeof(string)).SetDocumentation("Compact JSON payload containing full BeamConfigData.");
			schemaBuilder.AddSimpleField("LastUpdatedEpoch", typeof(long)).SetDocumentation("Unix timestamp (ms) of the last update.");
			return schemaBuilder.Finish();
		}
		return schema;
	}

	internal static bool fp2RSZwetnSVMk90fs7y()
	{
		return xZ7soEwepR9juqqmfMfl == null;
	}
}

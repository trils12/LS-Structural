using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class ColumnRebarSchemaBuilder
{
	private static object hWScWmwllJ97EVFFyW0G;

	public static Schema WAqsDEyuZef()
	{
		Schema schema = Schema.Lookup(HtSchemaGuids.djfsJn1F45a);
		if (schema != null)
		{
			return schema;
		}
		SchemaBuilder schemaBuilder = new SchemaBuilder(HtSchemaGuids.djfsJn1F45a);
		schemaBuilder.SetSchemaName("HT_Column_Rebar_V1");
		schemaBuilder.SetDocumentation("HT_Structural Column rebar detailing configuration and rebar tracking.");
		schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
		schemaBuilder.SetWriteAccessLevel(AccessLevel.Vendor);
		schemaBuilder.SetVendorId("HTST");
		schemaBuilder.AddSimpleField("DetailingStatus", typeof(string)).SetDocumentation("Detailing status (Draft, Modeled, Modified).");
		schemaBuilder.AddSimpleField("ConfigPayloadJson", typeof(string)).SetDocumentation("Compact JSON payload containing full ColumnConfigData.");
		schemaBuilder.AddSimpleField("RebarIdsJson", typeof(string)).SetDocumentation("JSON array of created rebar element IDs for safe re-detailing.");
		schemaBuilder.AddSimpleField("LastUpdatedEpoch", typeof(long)).SetDocumentation("Unix timestamp (ms) of the last update.");
		return schemaBuilder.Finish();
	}

	internal static bool H8g5M4wlMbu06QRckysA()
	{
		return hWScWmwllJ97EVFFyW0G == null;
	}
}

using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class ColumnDesignSchemaBuilder
{
	private static object T2bX8CwlCAuZSLoQwaum;

	public static Schema vk3sDg6y0Nb()
	{
		Schema schema = Schema.Lookup(HtSchemaGuids.pcGsJVCUFCW);
		if (schema != null)
		{
			return schema;
		}
		SchemaBuilder schemaBuilder = new SchemaBuilder(HtSchemaGuids.pcGsJVCUFCW);
		schemaBuilder.SetSchemaName("HT_Column_Design_V2");
		schemaBuilder.SetDocumentation("HT_Structural Column design results from TCVN / ETABS (V2 Hybrid).");
		schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
		schemaBuilder.SetWriteAccessLevel(AccessLevel.Vendor);
		schemaBuilder.SetVendorId("HTST");
		schemaBuilder.AddSimpleField("EtabsStory", typeof(string)).SetDocumentation("Story name from ETABS model.");
		schemaBuilder.AddSimpleField("EtabsLabel", typeof(string)).SetDocumentation("Column label or group from ETABS model.");
		schemaBuilder.AddSimpleField("QuantityB", typeof(int)).SetDocumentation("Number of longitudinal rebars along side B.");
		schemaBuilder.AddSimpleField("QuantityH", typeof(int)).SetDocumentation("Number of longitudinal rebars along side H.");
		schemaBuilder.AddSimpleField("RebarDiameter", typeof(string)).SetDocumentation("Main rebar diameter (e.g. D20, D22).");
		schemaBuilder.AddSimpleField("StirrupDiameter", typeof(string)).SetDocumentation("Stirrup diameter (e.g. d8, d10).");
		schemaBuilder.AddSimpleField("Status", typeof(string)).SetDocumentation("Design status (Designed, Passed, Failed).");
		schemaBuilder.AddSimpleField("ConfigPayloadJson", typeof(string)).SetDocumentation("Compact JSON payload containing full ColumnDesignData.");
		schemaBuilder.AddSimpleField("CalculatedEpoch", typeof(long)).SetDocumentation("Unix timestamp (ms) when calculated.");
		return schemaBuilder.Finish();
	}

	internal static bool NT1a59wligrBN5wTGlx9()
	{
		return T2bX8CwlCAuZSLoQwaum == null;
	}
}

using System;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class ProjectDataSchemaBuilder
{
	private static object LrAelkwlHbHkjhUiSqb9;

	public static Schema HATsD7NXjov()
	{
		Schema schema = Schema.Lookup(HtSchemaGuids.dOlsRtRDIom);
		if (schema != null)
		{
			return schema;
		}
		SchemaBuilder schemaBuilder = new SchemaBuilder(HtSchemaGuids.dOlsRtRDIom);
		schemaBuilder.SetSchemaName("HT_Core_ProjectData_V1");
		schemaBuilder.SetDocumentation("HT_Structural Project root data. Stores persistent ProjectGuid and global configurations.");
		schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
		schemaBuilder.SetWriteAccessLevel(AccessLevel.Vendor);
		schemaBuilder.SetVendorId("HTST");
		schemaBuilder.AddSimpleField("HT_ProjectGuid", typeof(Guid)).SetDocumentation("Unique project identifier matching external SQLite database.");
		schemaBuilder.AddSimpleField("ArchitectureVersion", typeof(int)).SetDocumentation("Storage architecture version.");
		schemaBuilder.AddSimpleField("ProjectSettingsJson", typeof(string)).SetDocumentation("Compact project-level configuration JSON.");
		schemaBuilder.AddSimpleField("LastUpdatedEpoch", typeof(long)).SetDocumentation("Unix timestamp (ms) of the last update.");
		return schemaBuilder.Finish();
	}

	internal static bool spmmH4wlU3IgX82xVjdg()
	{
		return LrAelkwlHbHkjhUiSqb9 == null;
	}
}

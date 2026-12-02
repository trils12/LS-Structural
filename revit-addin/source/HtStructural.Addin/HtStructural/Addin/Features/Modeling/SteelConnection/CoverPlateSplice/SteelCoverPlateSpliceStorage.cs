using System;
using System.IO;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.CoverPlateSplice;

public static class SteelCoverPlateSpliceStorage
{
	private static readonly Guid UVOTHrpnvIp;

	internal static object JuiT5drizSsqEyMZ4rIv;

	private static Schema cseTHGy9G3o()
	{
		Schema schema = Schema.Lookup(UVOTHrpnvIp);
		if (schema == null)
		{
			SchemaBuilder schemaBuilder = new SchemaBuilder(UVOTHrpnvIp);
			schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
			schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
			schemaBuilder.SetSchemaName("SteelCoverPlateSpliceDataSchema");
			schemaBuilder.SetDocumentation("Luu tru thong so lien ket noi dam, noi cot bang ban kep");
			schemaBuilder.AddSimpleField("ConnectionDataJson", typeof(string));
			return schemaBuilder.Finish();
		}
		return schema;
	}

	public static void r2aTHhS6X5o(Element element_0, object object_1)
	{
		if (element_0 != null && object_1 != null)
		{
			try
			{
				Entity entity = new Entity(cseTHGy9G3o());
				string value = JsonConvert.SerializeObject(object_1, Formatting.None);
				entity.Set("ConnectionDataJson", value);
				element_0.SetEntity(entity);
				LogHelper.Log($"SteelCoverPlateSpliceStorage: Da luu cau hinh vao Element {element_0.Id.bqynAg4Pog4()}");
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("SteelCoverPlateSpliceStorage: Loi khi luu vao Element: ", ex);
			}
		}
	}

	public static SteelCoverPlateSpliceConfig? vBITHwyfRX0(Element element_0, string string_0)
	{
		if (element_0 == null)
		{
			return null;
		}
		try
		{
			Schema schema = cseTHGy9G3o();
			Entity entity = element_0.GetEntity(schema);
			if (entity == null || !entity.IsValid())
			{
				return null;
			}
			string value = entity.Get<string>("ConnectionDataJson");
			if (string.IsNullOrEmpty(value))
			{
				return null;
			}
			SteelCoverPlateSpliceConfig steelCoverPlateSpliceConfig = JsonConvert.DeserializeObject<SteelCoverPlateSpliceConfig>(value);
			if (steelCoverPlateSpliceConfig != null && (string.IsNullOrEmpty(string_0) || steelCoverPlateSpliceConfig.Beam2Id == string_0 || steelCoverPlateSpliceConfig.Beam1Id == string_0))
			{
				LogHelper.Log($"SteelCoverPlateSpliceStorage: Da doc cau hinh tu Element {element_0.Id.bqynAg4Pog4()}");
				return steelCoverPlateSpliceConfig;
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("SteelCoverPlateSpliceStorage: Loi khi doc tu Element: ", ex);
		}
		return null;
	}

	public static void lDETHQKFnuZ(object object_1)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Presets", "SteelCoverPlateSplice");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string path = Path.Combine(text, "_last_used.json");
			string contents = JsonConvert.SerializeObject(object_1, Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("SteelCoverPlateSpliceStorage: Loi khi luu _last_used.json: ", ex);
		}
	}

	public static SteelCoverPlateSpliceConfig? OIwTH6qepQ4()
	{
		try
		{
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			string path = Path.Combine(folderPath, "HtStructural", "Presets", "SteelCoverPlateSplice", "_last_used.json");
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<SteelCoverPlateSpliceConfig>(File.ReadAllText(path, Encoding.UTF8));
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("SteelCoverPlateSpliceStorage: Loi khi doc _last_used.json: ", ex);
		}
		return null;
	}

	static SteelCoverPlateSpliceStorage()
	{
		UVOTHrpnvIp = new Guid("DF87AC21-428E-45E5-9C08-654921EFA3B1");
	}

	internal static bool sQZQECreVNabF6srZs9A()
	{
		return JuiT5drizSsqEyMZ4rIv == null;
	}
}

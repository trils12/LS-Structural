using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public static class SteelFrontPlateSpliceConfigStorage
{
	private static readonly Guid OlmTHb3NoVZ;

	private static object RQ4GXYriAMvOmwcjAHxm;

	private static Schema WXUTHTAchBq()
	{
		Schema schema = Schema.Lookup(OlmTHb3NoVZ);
		if (schema != null)
		{
			return schema;
		}
		SchemaBuilder schemaBuilder = new SchemaBuilder(OlmTHb3NoVZ);
		schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
		schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
		schemaBuilder.SetSchemaName("SteelFrontPlateSpliceDataSchema");
		schemaBuilder.SetDocumentation("Luu tru thong so lien ket mat bich doi dau dam");
		schemaBuilder.AddSimpleField("ConnectionDataJson", typeof(string));
		return schemaBuilder.Finish();
	}

	public static void vTITH386TRI(Element element_0, SteelFrontPlateSpliceConfig steelFrontPlateSpliceConfig_0)
	{
		if (element_0 == null || steelFrontPlateSpliceConfig_0 == null)
		{
			return;
		}
		try
		{
			List<SteelFrontPlateSpliceConfig> list = A5yTHPw6AwD(element_0);
			int num = list.FindIndex((SteelFrontPlateSpliceConfig c) => c.Beam2Id == steelFrontPlateSpliceConfig_0.Beam2Id);
			if (num < 0)
			{
				list.Add(steelFrontPlateSpliceConfig_0);
			}
			else
			{
				list[num] = steelFrontPlateSpliceConfig_0;
			}
			string value = JsonConvert.SerializeObject(list);
			Entity entity = new Entity(WXUTHTAchBq());
			entity.Set("ConnectionDataJson", value);
			using Transaction transaction = new Transaction(element_0.Document, "Save Connection Config");
			transaction.Start();
			element_0.SetEntity(entity);
			transaction.Commit();
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu thong tin lien ket vao Beam: ", ex);
		}
	}

	public static SteelFrontPlateSpliceConfig RpATHZRxKWA(Element element_0, string string_0)
	{
		if (element_0 != null && !string.IsNullOrEmpty(string_0))
		{
			try
			{
				return A5yTHPw6AwD(element_0).FirstOrDefault((SteelFrontPlateSpliceConfig c) => c.Beam2Id == string_0 || c.Beam1Id == string_0);
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi load thong tin lien ket tu Beam: ", ex);
			}
			return null;
		}
		return null;
	}

	public static List<SteelFrontPlateSpliceConfig> A5yTHPw6AwD(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				Schema schema = WXUTHTAchBq();
				Entity entity = element_0.GetEntity(schema);
				if (entity.IsValid() && !entity.Schema.GUID.Equals(Guid.Empty))
				{
					string value = entity.Get<string>("ConnectionDataJson");
					if (!string.IsNullOrEmpty(value))
					{
						List<SteelFrontPlateSpliceConfig> list = JsonConvert.DeserializeObject<List<SteelFrontPlateSpliceConfig>>(value);
						if (list != null)
						{
							return list;
						}
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi load toan bo thong tin lien ket tu Beam: ", ex);
			}
			return new List<SteelFrontPlateSpliceConfig>();
		}
		return new List<SteelFrontPlateSpliceConfig>();
	}

	private static string PktTHRq1wWf()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Presets");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "SteelFrontPlateSplice_LastUsed.json");
	}

	public static void s1wTHJFDd6P(object object_1)
	{
		if (object_1 == null)
		{
			return;
		}
		try
		{
			string path = PktTHRq1wWf();
			string contents = JsonConvert.SerializeObject(object_1);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu cau hinh mac dinh cuc bo: ", ex);
		}
	}

	public static SteelFrontPlateSpliceConfig hB9THDKxeQ8()
	{
		try
		{
			string path = PktTHRq1wWf();
			if (File.Exists(path))
			{
				string value = File.ReadAllText(path, Encoding.UTF8);
				if (!string.IsNullOrEmpty(value))
				{
					return JsonConvert.DeserializeObject<SteelFrontPlateSpliceConfig>(value);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load cau hinh mac dinh cuc bo: ", ex);
		}
		return null;
	}

	static SteelFrontPlateSpliceConfigStorage()
	{
		OlmTHb3NoVZ = new Guid("CE4B58F2-A6B1-4A59-8B7C-5F1E5C6B7E1F");
	}

	internal static bool nuKa0priFUFIV2pYrLCM()
	{
		return RQ4GXYriAMvOmwcjAHxm == null;
	}
}

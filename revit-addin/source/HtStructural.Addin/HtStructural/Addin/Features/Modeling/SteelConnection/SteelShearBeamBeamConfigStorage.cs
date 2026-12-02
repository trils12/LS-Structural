using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public static class SteelShearBeamBeamConfigStorage
{
	private static readonly Guid NPUTHqM6VZc;

	private static object rFWlJureeNvASb48vDmb;

	private static Schema AhnTH2HS3Y5()
	{
		Schema schema = Schema.Lookup(NPUTHqM6VZc);
		if (schema == null)
		{
			SchemaBuilder schemaBuilder = new SchemaBuilder(NPUTHqM6VZc);
			schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
			schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
			schemaBuilder.SetSchemaName("SteelShearBeamBeamDataSchema");
			schemaBuilder.SetDocumentation("Luu tru thong so lien ket chiu cat Dam - Dam");
			schemaBuilder.AddSimpleField("ShearBeamBeamDataJson", typeof(string));
			return schemaBuilder.Finish();
		}
		return schema;
	}

	public static void FJATHfxCY1y(Element element_0, SteelShearBeamBeamConfig steelShearBeamBeamConfig_0)
	{
		if (element_0 == null || steelShearBeamBeamConfig_0 == null)
		{
			return;
		}
		try
		{
			List<SteelShearBeamBeamConfig> list = ePBTHytPYur(element_0);
			int num = list.FindIndex((SteelShearBeamBeamConfig c) => c.PrimaryId == steelShearBeamBeamConfig_0.PrimaryId);
			if (num < 0)
			{
				list.Add(steelShearBeamBeamConfig_0);
			}
			else
			{
				list[num] = steelShearBeamBeamConfig_0;
			}
			string value = JsonConvert.SerializeObject(list);
			Entity entity = new Entity(AhnTH2HS3Y5());
			entity.Set("ShearBeamBeamDataJson", value);
			using Transaction transaction = new Transaction(element_0.Document, "Save Shear Beam Beam Config");
			transaction.Start();
			element_0.SetEntity(entity);
			transaction.Commit();
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu thong tin lien ket vao Beam: ", ex);
		}
	}

	public static SteelShearBeamBeamConfig nwoTHIEdyKe(Element element_0, string string_0)
	{
		if (element_0 == null || string.IsNullOrEmpty(string_0))
		{
			return null;
		}
		try
		{
			return ePBTHytPYur(element_0).FirstOrDefault((SteelShearBeamBeamConfig c) => c.PrimaryId == string_0);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load thong tin lien ket tu Beam: ", ex);
		}
		return null;
	}

	public static List<SteelShearBeamBeamConfig> ePBTHytPYur(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				Schema schema = AhnTH2HS3Y5();
				Entity entity = element_0.GetEntity(schema);
				if (entity.IsValid() && !entity.Schema.GUID.Equals(Guid.Empty))
				{
					string value = entity.Get<string>("ShearBeamBeamDataJson");
					if (!string.IsNullOrEmpty(value))
					{
						List<SteelShearBeamBeamConfig> list = JsonConvert.DeserializeObject<List<SteelShearBeamBeamConfig>>(value);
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
			return new List<SteelShearBeamBeamConfig>();
		}
		return new List<SteelShearBeamBeamConfig>();
	}

	private static string K3ETHSQxLLQ()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Presets");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "SteelShearBeamBeam_LastUsed.json");
	}

	public static void NWQTHWEbmXy(object object_1)
	{
		if (object_1 != null)
		{
			try
			{
				string path = K3ETHSQxLLQ();
				string contents = JsonConvert.SerializeObject(object_1);
				File.WriteAllText(path, contents, Encoding.UTF8);
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi luu cau hinh mac dinh cuc bo: ", ex);
			}
		}
	}

	public static SteelShearBeamBeamConfig btRTH8TTec6()
	{
		try
		{
			string path = K3ETHSQxLLQ();
			if (File.Exists(path))
			{
				string value = File.ReadAllText(path, Encoding.UTF8);
				if (!string.IsNullOrEmpty(value))
				{
					return JsonConvert.DeserializeObject<SteelShearBeamBeamConfig>(value);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load cau hinh mac dinh cuc bo: ", ex);
		}
		return null;
	}

	private static string hdrTH53x0C3()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Presets", "SteelShearBeamBeam");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static void vrTTHuQihCs(string string_0, object object_1)
	{
		if (string.IsNullOrEmpty(string_0) || object_1 == null)
		{
			return;
		}
		try
		{
			string path = Path.Combine(hdrTH53x0C3(), string_0 + ".json");
			string contents = JsonConvert.SerializeObject(object_1, Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu preset " + string_0 + ": ", ex);
		}
	}

	public static void DxkTH16s75B(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return;
		}
		try
		{
			string path = Path.Combine(hdrTH53x0C3(), string_0 + ".json");
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi xoa preset " + string_0 + ": ", ex);
		}
	}

	public static SteelShearBeamBeamConfig eJqTH7o3g6d(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			try
			{
				string path = Path.Combine(hdrTH53x0C3(), string_0 + ".json");
				if (File.Exists(path))
				{
					string value = File.ReadAllText(path, Encoding.UTF8);
					if (!string.IsNullOrEmpty(value))
					{
						return JsonConvert.DeserializeObject<SteelShearBeamBeamConfig>(value);
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi load preset " + string_0 + ": ", ex);
			}
			return null;
		}
		return null;
	}

	public static List<string> Sg9THO4btOE()
	{
		List<string> list = new List<string>();
		try
		{
			string[] files = Directory.GetFiles(hdrTH53x0C3(), "*.json");
			foreach (string path in files)
			{
				list.Add(Path.GetFileNameWithoutExtension(path));
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi lay danh sach preset: ", ex);
		}
		return list;
	}

	static SteelShearBeamBeamConfigStorage()
	{
		NPUTHqM6VZc = new Guid("9C7C5A3E-945D-4FDF-87F9-9E6D7E3B6C9A");
	}

	internal static bool B6nthdrelpyHLud6wbDn()
	{
		return rFWlJureeNvASb48vDmb == null;
	}
}

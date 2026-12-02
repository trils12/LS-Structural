using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public static class SteelShearBeamColumnConfigStorage
{
	private static readonly Guid KO3TUVVkFBG;

	private static object xLO6uHreTF8J3wl4uXkk;

	private static Schema YgaTHK8Su3v()
	{
		Schema schema = Schema.Lookup(KO3TUVVkFBG);
		if (schema != null)
		{
			return schema;
		}
		SchemaBuilder schemaBuilder = new SchemaBuilder(KO3TUVVkFBG);
		schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
		schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
		schemaBuilder.SetSchemaName("SteelShearBeamColumnDataSchema");
		schemaBuilder.SetDocumentation("Luu tru thong so lien ket chiu cat Dam - Cot");
		schemaBuilder.AddSimpleField("ShearBeamColumnDataJson", typeof(string));
		return schemaBuilder.Finish();
	}

	public static void eYNTHEJSIr6(Element element_0, SteelShearBeamColumnConfig steelShearBeamColumnConfig_0)
	{
		if (element_0 == null || steelShearBeamColumnConfig_0 == null)
		{
			return;
		}
		try
		{
			List<SteelShearBeamColumnConfig> list = PuZTHoaiOLl(element_0);
			int num = list.FindIndex((SteelShearBeamColumnConfig c) => c.PrimaryId == steelShearBeamColumnConfig_0.PrimaryId);
			if (num >= 0)
			{
				list[num] = steelShearBeamColumnConfig_0;
			}
			else
			{
				list.Add(steelShearBeamColumnConfig_0);
			}
			string value = JsonConvert.SerializeObject(list);
			Entity entity = new Entity(YgaTHK8Su3v());
			entity.Set("ShearBeamColumnDataJson", value);
			using Transaction transaction = new Transaction(element_0.Document, "Save Shear Beam Column Config");
			transaction.Start();
			element_0.SetEntity(entity);
			transaction.Commit();
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu thong tin lien ket vao Beam: ", ex);
		}
	}

	public static SteelShearBeamColumnConfig KOkTH4Z4s7b(Element element_0, string string_0)
	{
		if (element_0 == null || string.IsNullOrEmpty(string_0))
		{
			return null;
		}
		try
		{
			return PuZTHoaiOLl(element_0).FirstOrDefault((SteelShearBeamColumnConfig c) => c.PrimaryId == string_0);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load thong tin lien ket tu Beam: ", ex);
		}
		return null;
	}

	public static List<SteelShearBeamColumnConfig> PuZTHoaiOLl(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				Schema schema = YgaTHK8Su3v();
				Entity entity = element_0.GetEntity(schema);
				if (entity.IsValid() && !entity.Schema.GUID.Equals(Guid.Empty))
				{
					string value = entity.Get<string>("ShearBeamColumnDataJson");
					if (!string.IsNullOrEmpty(value))
					{
						List<SteelShearBeamColumnConfig> list = JsonConvert.DeserializeObject<List<SteelShearBeamColumnConfig>>(value);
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
			return new List<SteelShearBeamColumnConfig>();
		}
		return new List<SteelShearBeamColumnConfig>();
	}

	private static string mZeTHkC10oA()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Presets");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "SteelShearBeamColumn_LastUsed.json");
	}

	public static void fihTHAaaeua(object object_1)
	{
		if (object_1 == null)
		{
			return;
		}
		try
		{
			string path = mZeTHkC10oA();
			string contents = JsonConvert.SerializeObject(object_1);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu cau hinh mac dinh cuc bo: ", ex);
		}
	}

	public static SteelShearBeamColumnConfig XOWTHFGmNCm()
	{
		try
		{
			string path = mZeTHkC10oA();
			if (File.Exists(path))
			{
				string value = File.ReadAllText(path, Encoding.UTF8);
				if (!string.IsNullOrEmpty(value))
				{
					return JsonConvert.DeserializeObject<SteelShearBeamColumnConfig>(value);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load cau hinh mac dinh cuc bo: ", ex);
		}
		return null;
	}

	private static string udKTHY30Cpe()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Presets", "SteelShearBeamColumn");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static void OuGTHdtpq6A(string string_0, object object_1)
	{
		if (string.IsNullOrEmpty(string_0) || object_1 == null)
		{
			return;
		}
		try
		{
			string path = Path.Combine(udKTHY30Cpe(), string_0 + ".json");
			string contents = JsonConvert.SerializeObject(object_1, Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu preset " + string_0 + ": ", ex);
		}
	}

	public static void XffTHpHhdvO(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return;
		}
		try
		{
			string path = Path.Combine(udKTHY30Cpe(), string_0 + ".json");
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

	public static SteelShearBeamColumnConfig zrATHtnV3qC(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			try
			{
				string path = Path.Combine(udKTHY30Cpe(), string_0 + ".json");
				if (File.Exists(path))
				{
					string value = File.ReadAllText(path, Encoding.UTF8);
					if (!string.IsNullOrEmpty(value))
					{
						return JsonConvert.DeserializeObject<SteelShearBeamColumnConfig>(value);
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

	public static List<string> HfTTHz9VKMV()
	{
		List<string> list = new List<string>();
		try
		{
			string[] files = Directory.GetFiles(udKTHY30Cpe(), "*.json");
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

	static SteelShearBeamColumnConfigStorage()
	{
		KO3TUVVkFBG = new Guid("8C7C5A3E-945D-4FDF-87F9-9E6D7E3B6C9A");
	}

	internal static bool UlMIiqre3QmVki3V2nNd()
	{
		return xLO6uHreTF8J3wl4uXkk == null;
	}
}

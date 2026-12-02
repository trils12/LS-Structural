using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public static class SteelColumnBaseConfigStorage
{
	private static readonly Guid U7cTszA2KX4;

	private static object PaqWZSriuWxjujglpu9n;

	private static Schema MjCTsKcxjlG()
	{
		Schema schema = Schema.Lookup(U7cTszA2KX4);
		if (schema == null)
		{
			SchemaBuilder schemaBuilder = new SchemaBuilder(U7cTszA2KX4);
			schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
			schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
			schemaBuilder.SetSchemaName("SteelColumnBaseDataSchema");
			schemaBuilder.SetDocumentation("Luu tru thong so lien ket chan cot cua cot thep");
			schemaBuilder.AddSimpleField("ConnectionDataJson", typeof(string));
			return schemaBuilder.Finish();
		}
		return schema;
	}

	public static void X54TsEO0TBM(Element element_0, object object_1)
	{
		if (element_0 == null || object_1 == null)
		{
			return;
		}
		try
		{
			string value = JsonConvert.SerializeObject(object_1);
			Entity entity = new Entity(MjCTsKcxjlG());
			entity.Set("ConnectionDataJson", value);
			using Transaction transaction = new Transaction(element_0.Document, "Save Column Base Config");
			transaction.Start();
			element_0.SetEntity(entity);
			transaction.Commit();
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu thong tin lien ket vao Column: ", ex);
		}
	}

	public static SteelColumnBaseConfig Oc9Ts4xVH2C(Element element_0)
	{
		if (element_0 == null)
		{
			return null;
		}
		try
		{
			Schema schema = MjCTsKcxjlG();
			Entity entity = element_0.GetEntity(schema);
			if (entity.IsValid() && !entity.Schema.GUID.Equals(Guid.Empty))
			{
				string value = entity.Get<string>("ConnectionDataJson");
				if (!string.IsNullOrEmpty(value))
				{
					return JsonConvert.DeserializeObject<SteelColumnBaseConfig>(value);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load thong tin lien ket tu Column: ", ex);
		}
		return null;
	}

	private static string tNTTsockPYb()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Presets");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "SteelColumnBase_LastUsed.json");
	}

	public static void wgfTskMKtgx(object object_1)
	{
		if (object_1 == null)
		{
			return;
		}
		try
		{
			string path = tNTTsockPYb();
			string contents = JsonConvert.SerializeObject(object_1);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu cau hinh mac dinh cuc bo: ", ex);
		}
	}

	public static SteelColumnBaseConfig QsaTsAarjus()
	{
		try
		{
			string path = tNTTsockPYb();
			if (File.Exists(path))
			{
				string value = File.ReadAllText(path, Encoding.UTF8);
				if (!string.IsNullOrEmpty(value))
				{
					return JsonConvert.DeserializeObject<SteelColumnBaseConfig>(value);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load cau hinh mac dinh cuc bo: ", ex);
		}
		return null;
	}

	private static string TYyTsFmf6lM()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Presets", "SteelColumnBase");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static void dWmTsYG13Uo(string string_0, object object_1)
	{
		if (string.IsNullOrEmpty(string_0) || object_1 == null)
		{
			return;
		}
		try
		{
			string path = Path.Combine(TYyTsFmf6lM(), string_0 + ".json");
			string contents = JsonConvert.SerializeObject(object_1, Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu preset " + string_0 + ": ", ex);
		}
	}

	public static void Gm5Tsd3o8jE(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return;
		}
		try
		{
			string path = Path.Combine(TYyTsFmf6lM(), string_0 + ".json");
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

	public static SteelColumnBaseConfig LGSTspDHXEs(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return null;
		}
		try
		{
			string path = Path.Combine(TYyTsFmf6lM(), string_0 + ".json");
			if (File.Exists(path))
			{
				string value = File.ReadAllText(path, Encoding.UTF8);
				if (!string.IsNullOrEmpty(value))
				{
					return JsonConvert.DeserializeObject<SteelColumnBaseConfig>(value);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load preset " + string_0 + ": ", ex);
		}
		return null;
	}

	public static List<string> SrfTstgW48g()
	{
		List<string> list = new List<string>();
		try
		{
			string[] files = Directory.GetFiles(TYyTsFmf6lM(), "*.json");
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

	static SteelColumnBaseConfigStorage()
	{
		U7cTszA2KX4 = new Guid("CF8C47F9-53B1-4A23-9D2D-8E1E5C6B7A8F");
	}

	internal static bool bE3uSXri14cE3E0hmOiS()
	{
		return PaqWZSriuWxjujglpu9n == null;
	}
}

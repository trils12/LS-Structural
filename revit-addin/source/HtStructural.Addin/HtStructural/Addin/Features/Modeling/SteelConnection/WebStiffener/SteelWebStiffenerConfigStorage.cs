using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.WebStiffener;

public static class SteelWebStiffenerConfigStorage
{
	private static readonly Guid yFSTUrMugug;

	internal static object XbXqQ8reobhgWsQEAvfA;

	private static Schema ph9TUJJdUGL()
	{
		Schema schema = Schema.Lookup(yFSTUrMugug);
		if (schema != null)
		{
			return schema;
		}
		SchemaBuilder schemaBuilder = new SchemaBuilder(yFSTUrMugug);
		schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
		schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
		schemaBuilder.SetSchemaName("SteelWebStiffenerDataSchema");
		schemaBuilder.SetDocumentation("Luu tru thong so suon gia cuong bung dam hoac cot thep");
		schemaBuilder.AddSimpleField("StiffenerDataJson", typeof(string));
		return schemaBuilder.Finish();
	}

	public static void ts8TUDbZrjj(Element element_0, object object_1)
	{
		if (element_0 == null || object_1 == null)
		{
			return;
		}
		try
		{
			Entity entity = new Entity(ph9TUJJdUGL());
			string value = JsonConvert.SerializeObject(object_1, Formatting.None);
			entity.Set("StiffenerDataJson", value);
			element_0.SetEntity(entity);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu thong so suon gia cuong vao Element: ", ex);
		}
	}

	public static SteelWebStiffenerConfig? TlJTUbnOYNt(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				Schema schema = ph9TUJJdUGL();
				Entity entity = element_0.GetEntity(schema);
				if (entity != null && entity.IsValid())
				{
					string value = entity.Get<string>("StiffenerDataJson");
					if (!string.IsNullOrEmpty(value))
					{
						return JsonConvert.DeserializeObject<SteelWebStiffenerConfig>(value);
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi doc thong so suon gia cuong tu Element: ", ex);
			}
			return null;
		}
		return null;
	}

	private static string cFlTUvwYG32()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Presets", "SteelWebStiffener");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static void ABiTUBrpM2C(object object_1)
	{
		try
		{
			string path = Path.Combine(cFlTUvwYG32(), "last_used.json");
			string contents = JsonConvert.SerializeObject(object_1, Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu last_used cho suon gia cuong: ", ex);
		}
	}

	public static SteelWebStiffenerConfig? Ti6TUGZVbau()
	{
		try
		{
			string path = Path.Combine(cFlTUvwYG32(), "last_used.json");
			if (File.Exists(path))
			{
				return JsonConvert.DeserializeObject<SteelWebStiffenerConfig>(File.ReadAllText(path, Encoding.UTF8));
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi doc last_used cho suon gia cuong: ", ex);
		}
		return null;
	}

	public static void cf2TUhgWull(string string_0, object object_1)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				string path = cFlTUvwYG32();
				string text = string.Join("_", string_0.Split(Path.GetInvalidFileNameChars()));
				string path2 = Path.Combine(path, text + ".stiffenercfg");
				string contents = JsonConvert.SerializeObject(object_1, Formatting.Indented);
				File.WriteAllText(path2, contents, Encoding.UTF8);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu preset '" + string_0 + "': ", ex);
		}
	}

	public static SteelWebStiffenerConfig? M4oTUwiTZfr(string string_0)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(string_0))
			{
				return null;
			}
			string path = cFlTUvwYG32();
			string text = string.Join("_", string_0.Split(Path.GetInvalidFileNameChars()));
			string path2 = Path.Combine(path, text + ".stiffenercfg");
			if (File.Exists(path2))
			{
				return JsonConvert.DeserializeObject<SteelWebStiffenerConfig>(File.ReadAllText(path2, Encoding.UTF8));
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi doc preset '" + string_0 + "': ", ex);
		}
		return null;
	}

	public static List<string> kCtTUQauBLH()
	{
		List<string> list = new List<string>();
		try
		{
			string[] files = Directory.GetFiles(cFlTUvwYG32(), "*.stiffenercfg");
			foreach (string path in files)
			{
				list.Add(Path.GetFileNameWithoutExtension(path));
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi liet ke danh sach preset suon gia cuong: ", ex);
		}
		return list.OrderBy((string x) => x).ToList();
	}

	public static bool SHsTU6AsU6h(string string_0)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(string_0))
			{
				return false;
			}
			string path = cFlTUvwYG32();
			string text = string.Join("_", string_0.Split(Path.GetInvalidFileNameChars()));
			string path2 = Path.Combine(path, text + ".stiffenercfg");
			if (File.Exists(path2))
			{
				File.Delete(path2);
				return true;
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi xoa preset '" + string_0 + "': ", ex);
		}
		return false;
	}

	static SteelWebStiffenerConfigStorage()
	{
		yFSTUrMugug = new Guid("D8A41E72-4B8F-4C91-B61A-2C9E5F7B8A31");
	}

	internal static bool E9Ju3srekCXqTjusR21r()
	{
		return XbXqQ8reobhgWsQEAvfA == null;
	}
}

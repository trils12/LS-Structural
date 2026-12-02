using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public static class SteelMomentEndPlateConfigStorage
{
	private static readonly Guid N1BTHjZXev8;

	private static object RuQnPPria7HjY4nqMKT7;

	private static Schema jeJTHsKSAO4()
	{
		Schema schema = Schema.Lookup(N1BTHjZXev8);
		if (schema == null)
		{
			SchemaBuilder schemaBuilder = new SchemaBuilder(N1BTHjZXev8);
			schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
			schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
			schemaBuilder.SetSchemaName("SteelMomentEndPlateDataSchema");
			schemaBuilder.SetDocumentation("Luu tru thong so lien ket mat bich mo-men giua dam va cot");
			schemaBuilder.AddSimpleField("ConnectionDataJson", typeof(string));
			return schemaBuilder.Finish();
		}
		return schema;
	}

	public static void loaTHHSgktn(Element element_0, SteelMomentEndPlateConfig steelMomentEndPlateConfig_0)
	{
		if (element_0 == null || steelMomentEndPlateConfig_0 == null)
		{
			return;
		}
		try
		{
			List<SteelMomentEndPlateConfig> list = FYFTHLRLPs1(element_0);
			int num = list.FindIndex((SteelMomentEndPlateConfig c) => c.ColumnId == steelMomentEndPlateConfig_0.ColumnId);
			if (num >= 0)
			{
				list[num] = steelMomentEndPlateConfig_0;
			}
			else
			{
				list.Add(steelMomentEndPlateConfig_0);
			}
			string value = JsonConvert.SerializeObject(list);
			Entity entity = new Entity(jeJTHsKSAO4());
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

	public static SteelMomentEndPlateConfig nGqTHU7kZRP(Element element_0, string string_0)
	{
		if (element_0 != null && !string.IsNullOrEmpty(string_0))
		{
			try
			{
				return FYFTHLRLPs1(element_0).FirstOrDefault((SteelMomentEndPlateConfig c) => c.ColumnId == string_0);
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi load thong tin lien ket tu Beam: ", ex);
			}
			return null;
		}
		return null;
	}

	public static List<SteelMomentEndPlateConfig> FYFTHLRLPs1(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				Schema schema = jeJTHsKSAO4();
				Entity entity = element_0.GetEntity(schema);
				if (entity.IsValid() && !entity.Schema.GUID.Equals(Guid.Empty))
				{
					string value = entity.Get<string>("ConnectionDataJson");
					if (!string.IsNullOrEmpty(value))
					{
						List<SteelMomentEndPlateConfig> list = JsonConvert.DeserializeObject<List<SteelMomentEndPlateConfig>>(value);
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
			return new List<SteelMomentEndPlateConfig>();
		}
		return new List<SteelMomentEndPlateConfig>();
	}

	private static string dX1THCCg3VX()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Presets");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "SteelMomentEndPlate_LastUsed.json");
	}

	public static void rZ3THiMOteK(object object_1)
	{
		if (object_1 != null)
		{
			try
			{
				string path = dX1THCCg3VX();
				string contents = JsonConvert.SerializeObject(object_1);
				File.WriteAllText(path, contents, Encoding.UTF8);
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi luu cau hinh mac dinh cuc bo: ", ex);
			}
		}
	}

	public static SteelMomentEndPlateConfig lNjTHeIUiIJ()
	{
		try
		{
			string path = dX1THCCg3VX();
			if (File.Exists(path))
			{
				string value = File.ReadAllText(path, Encoding.UTF8);
				if (!string.IsNullOrEmpty(value))
				{
					return JsonConvert.DeserializeObject<SteelMomentEndPlateConfig>(value);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load cau hinh mac dinh cuc bo: ", ex);
		}
		return null;
	}

	private static string xC4THlDhb3d()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Presets", "SteelMomentEndPlate");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static void gNmTHMmRM92(string string_0, object object_1)
	{
		if (!string.IsNullOrEmpty(string_0) && object_1 != null)
		{
			try
			{
				string path = Path.Combine(xC4THlDhb3d(), string_0 + ".json");
				string contents = JsonConvert.SerializeObject(object_1, Formatting.Indented);
				File.WriteAllText(path, contents, Encoding.UTF8);
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi luu preset " + string_0 + ": ", ex);
			}
		}
	}

	public static void wR1TH9BnOCt(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return;
		}
		try
		{
			string path = Path.Combine(xC4THlDhb3d(), string_0 + ".json");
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

	public static SteelMomentEndPlateConfig tJ6THxav5p1(string string_0)
	{
		if (string.IsNullOrEmpty(string_0))
		{
			return null;
		}
		try
		{
			string path = Path.Combine(xC4THlDhb3d(), string_0 + ".json");
			if (File.Exists(path))
			{
				string value = File.ReadAllText(path, Encoding.UTF8);
				if (!string.IsNullOrEmpty(value))
				{
					return JsonConvert.DeserializeObject<SteelMomentEndPlateConfig>(value);
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load preset " + string_0 + ": ", ex);
		}
		return null;
	}

	public static List<string> sT0THmm4Rf2()
	{
		List<string> list = new List<string>();
		try
		{
			string[] files = Directory.GetFiles(xC4THlDhb3d(), "*.json");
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

	static SteelMomentEndPlateConfigStorage()
	{
		N1BTHjZXev8 = new Guid("BE8C47F9-53B1-4A23-9D2D-8E1E5C6B7A8F");
	}

	internal static bool vAJZ20riKQTKu2YlkFBc()
	{
		return RuQnPPria7HjY4nqMKT7 == null;
	}
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public static class SteelColumnTopRafterConfigStorage
{
	private static readonly Guid RwWTUlp2PDO;

	internal static object zTZyESreBUU6h27qjAtZ;

	private static Schema? QLHTUH28W4o()
	{
		Schema schema = Schema.Lookup(RwWTUlp2PDO);
		if (schema == null)
		{
			try
			{
				SchemaBuilder schemaBuilder = new SchemaBuilder(RwWTUlp2PDO);
				schemaBuilder.SetSchemaName("SteelColumnTopRafterDataSchema");
				schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
				schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
				schemaBuilder.SetVendorId("HT-Structural");
				schemaBuilder.AddSimpleField("ConnectionDataJson", typeof(string));
				return schemaBuilder.Finish();
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Khong the tao Schema ExtensibleStorage: ", ex);
				return null;
			}
		}
		return schema;
	}

	public static void oByTUU4vsHb(Element element_0, object object_1)
	{
		if (element_0 == null || object_1 == null)
		{
			return;
		}
		try
		{
			Schema schema = QLHTUH28W4o();
			if (schema != null)
			{
				Entity entity = new Entity(schema);
				string value = JsonConvert.SerializeObject(object_1, Formatting.None);
				entity.Set("ConnectionDataJson", value);
				element_0.SetEntity(entity);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi luu Config vao Element: ", ex);
		}
	}

	public static SteelColumnTopRafterConfig? UkNTULpd7uR(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				Schema schema = QLHTUH28W4o();
				if (schema == null)
				{
					return null;
				}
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
				return JsonConvert.DeserializeObject<SteelColumnTopRafterConfig>(value);
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi doc Config tu Element: ", ex);
				return null;
			}
		}
		return null;
	}

	public static string PtITUC2RpR9()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "SteelConnections");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "ColumnTopRafter_Presets.json");
	}

	public static Dictionary<string, SteelColumnTopRafterConfig> LoadPresets()
	{
		string path = PtITUC2RpR9();
		if (File.Exists(path))
		{
			try
			{
				Dictionary<string, SteelColumnTopRafterConfig> dictionary = JsonConvert.DeserializeObject<Dictionary<string, SteelColumnTopRafterConfig>>(File.ReadAllText(path, Encoding.UTF8)) ?? new Dictionary<string, SteelColumnTopRafterConfig>();
				bool flag = false;
				foreach (KeyValuePair<string, SteelColumnTopRafterConfig> item in IxZTUeJegJi())
				{
					if (!dictionary.ContainsKey(item.Key))
					{
						dictionary[item.Key] = item.Value;
						flag = true;
					}
				}
				if (flag)
				{
					fcbTUiH3ot9(dictionary);
				}
				return dictionary;
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi doc file Preset JSON: ", ex);
				return IxZTUeJegJi();
			}
		}
		Dictionary<string, SteelColumnTopRafterConfig> dictionary2 = IxZTUeJegJi();
		fcbTUiH3ot9(dictionary2);
		return dictionary2;
	}

	public static void fcbTUiH3ot9(Dictionary<string, SteelColumnTopRafterConfig> dictionary_0)
	{
		try
		{
			string path = PtITUC2RpR9();
			string contents = JsonConvert.SerializeObject(dictionary_0, Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi ghi file Preset JSON: ", ex);
		}
	}

	private static Dictionary<string, SteelColumnTopRafterConfig> IxZTUeJegJi()
	{
		return new Dictionary<string, SteelColumnTopRafterConfig>
		{
			["Keo 01 - Mat Bich Xien Standard"] = new SteelColumnTopRafterConfig
			{
				JointType = ColumnTopRafterJointType.EaveSlopedEndPlate,
				PlateThickness = 20.0,
				PlateWidth = 220.0,
				PlateHeight = 600.0,
				ProjectionTop = 50.0,
				ProjectionBottom = 50.0,
				BoltDiameter = "M20",
				BoltGrade = "8.8",
				BoltGauge = 110.0,
				SpacingsYTopOut = "60",
				SpacingsYTopIn = "90",
				SpacingsYBotIn = "90",
				SpacingsYBotOut = "60",
				HasColumnTransverseStiffener = true,
				ColumnTransverseStiffenerThickness = 12.0,
				HasHaunch = false
			},
			["Keo 01a - Mat Bich Phang Standard"] = new SteelColumnTopRafterConfig
			{
				JointType = ColumnTopRafterJointType.ColumnCapFlat,
				CapPlateThickness = 20.0,
				CapPlateWidth = 250.0,
				CapPlateLength = 450.0,
				BoltDiameter = "M20",
				BoltGrade = "8.8",
				BoltGauge = 140.0,
				SpacingsX = "100 150 100",
				HasColumnTransverseStiffener = true,
				ColumnTransverseStiffenerThickness = 12.0
			},
			["Keo 01b - Nut Dinh Noc 2 Keo"] = new SteelColumnTopRafterConfig
			{
				JointType = ColumnTopRafterJointType.RidgeMiddleColumn,
				CapPlateThickness = 25.0,
				CapPlateWidth = 300.0,
				CapPlateLength = 600.0,
				BoltDiameter = "M22",
				BoltGrade = "8.8",
				BoltGauge = 130.0,
				SpacingsX = "120 120",
				HasColumnTransverseStiffener = true,
				ColumnTransverseStiffenerThickness = 14.0
			},
			["Keo 01c - Ban Kep Ngang Han Chup"] = new SteelColumnTopRafterConfig
			{
				JointType = ColumnTopRafterJointType.HorizontalClampedSeat,
				PlateThickness = 20.0,
				CapPlateThickness = 20.0,
				CapPlateWidth = 300.0,
				CapPlateLength = 500.0,
				Clearance = 0.0,
				BoltDiameter = "M20",
				BoltGrade = "8.8",
				BoltGauge = 120.0,
				SpacingsX = "70 90 90 90 70",
				HasFlangeStopPlates = true,
				StopPlateThickness = 12.0,
				StopPlateHeight = 200.0,
				StopPlateProjectionBelow = 80.0,
				StopPlateClearance = 5.0,
				WeldThicknessFlange = 8.0,
				WeldThicknessWeb = 6.0
			}
		};
	}

	static SteelColumnTopRafterConfigStorage()
	{
		RwWTUlp2PDO = new Guid("A8B47E21-4F3D-4C99-92E1-6A7D5F8B1C3E");
	}

	internal static bool DMh1y6reGgJ6aHHJTBGg()
	{
		return zTZyESreBUU6h27qjAtZ == null;
	}
}

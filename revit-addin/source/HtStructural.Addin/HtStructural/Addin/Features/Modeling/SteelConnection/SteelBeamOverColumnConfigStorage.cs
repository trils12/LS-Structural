using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

public static class SteelBeamOverColumnConfigStorage
{
	private static readonly Guid zclTUZoNV6M;

	private static object Acu6Gore2Ibe0saV0M4c;

	private static Schema? gBYTUxgoTDk()
	{
		Schema schema = Schema.Lookup(zclTUZoNV6M);
		if (schema == null)
		{
			try
			{
				SchemaBuilder schemaBuilder = new SchemaBuilder(zclTUZoNV6M);
				schemaBuilder.SetSchemaName("SteelBeamOverColumnDataSchema");
				schemaBuilder.SetReadAccessLevel(AccessLevel.Public);
				schemaBuilder.SetWriteAccessLevel(AccessLevel.Public);
				schemaBuilder.SetVendorId("HT-Structural");
				schemaBuilder.AddSimpleField("ConnectionDataJson", typeof(string));
				return schemaBuilder.Finish();
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Khong the tao Schema ExtensibleStorage cho BeamOverColumn: ", ex);
				return null;
			}
		}
		return schema;
	}

	public static void FUlTUm6mRsn(Element element_0, object object_1)
	{
		if (element_0 == null || object_1 == null)
		{
			return;
		}
		try
		{
			Schema schema = gBYTUxgoTDk();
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

	public static SteelBeamOverColumnConfig? n2aTUjQxTGg(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				Schema schema = gBYTUxgoTDk();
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
				return JsonConvert.DeserializeObject<SteelBeamOverColumnConfig>(value);
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi doc Config tu Element: ", ex);
				return null;
			}
		}
		return null;
	}

	public static string iUvTUN9j983()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "SteelConnections");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "BeamOverColumn_Presets.json");
	}

	public static Dictionary<string, SteelBeamOverColumnConfig> LoadPresets()
	{
		string path = iUvTUN9j983();
		if (File.Exists(path))
		{
			try
			{
				Dictionary<string, SteelBeamOverColumnConfig> dictionary = JsonConvert.DeserializeObject<Dictionary<string, SteelBeamOverColumnConfig>>(File.ReadAllText(path, Encoding.UTF8)) ?? new Dictionary<string, SteelBeamOverColumnConfig>();
				bool flag = false;
				flag = (flag = (flag = (flag = (byte)(0u | (YCRTUc0UOKR(dictionary, "Keo 02 - Gac Bu Long Canh Duoi Phang", "Keo 02 - Dinh Noc Bat Bu Long Canh", BeamOverColumnJointMode.Keo02RidgeFlangeBolted, bool_0: false) ? 1u : 0u)) != 0) | YCRTUc0UOKR(dictionary, "Keo 02a - Gac Keo Doc Vat Dinh Cot", "Keo 02a - Keo Doc Vat Bat Bu Long Canh", BeamOverColumnJointMode.Keo02aSlopedFlangeBolted, bool_0: true)) | YCRTUc0UOKR(dictionary, "Keo 03 - Ban Ma Dung Xo Bung Dam", "Keo 03 - Ban Dung Bat Bung Keo", BeamOverColumnJointMode.Keo03WebPlate, bool_0: false)) | YCRTUc0UOKR(dictionary, "Keo 03b - Gac Truc Tiep Ban Bung Cot", "Keo 03b - Ban Ma Bung Cot Xoay 90 Do", BeamOverColumnJointMode.Keo03bDirectWebSeat, bool_0: false);
				if (dictionary.TryGetValue("Keo 02 - Dinh Noc Bat Bu Long Canh", out var value))
				{
					if (!(value.FinPlateWidth > 160.0))
					{
						value.FinPlateWidth = 220.0;
						flag = true;
					}
					if (!(value.FinPlateHeight > 280.0))
					{
						value.FinPlateHeight = 350.0;
						flag = true;
					}
					if (Math.Abs(value.BoltPitch - 120.0) < 0.1)
					{
						value.BoltPitch = 70.0;
						flag = true;
					}
				}
				if (dictionary.TryGetValue("Keo 02a - Keo Doc Vat Bat Bu Long Canh", out var value2))
				{
					if (value2.NumBoltRows != 2)
					{
						value2.NumBoltRows = 2;
						flag = true;
					}
					if (value2.IsSlopedCap)
					{
						value2.IsSlopedCap = false;
						flag = true;
					}
					if (!value2.KeepBeamWebStiffenersVertical)
					{
						value2.KeepBeamWebStiffenersVertical = true;
						flag = true;
					}
					if (!(value2.BeamWebStiffenerOuterChamferX <= 0.0) || value2.BeamWebStiffenerOuterChamferY > 0.0)
					{
						value2.BeamWebStiffenerOuterChamferX = 0.0;
						value2.BeamWebStiffenerOuterChamferY = 0.0;
						flag = true;
					}
				}
				if (dictionary.TryGetValue("Keo 03 - Ban Dung Bat Bung Keo", out var value3))
				{
					if (value3.NumBoltRows != 2)
					{
						value3.NumBoltRows = 2;
						flag = true;
					}
					if (!(Math.Abs(value3.FinPlateHeight - 240.0) >= 0.1))
					{
						value3.FinPlateHeight = 90.0;
						flag = true;
					}
					if (value3.ClearanceGap < 5.0)
					{
						value3.ClearanceGap = 15.0;
						flag = true;
					}
				}
				if (dictionary.TryGetValue("Keo 03a - Ban Dung Tren Ban Nap", out var value4))
				{
					if (value4.NumBoltRows != 2)
					{
						value4.NumBoltRows = 2;
						flag = true;
					}
					if (Math.Abs(value4.FinPlateHeight - 220.0) < 0.1)
					{
						value4.FinPlateHeight = 160.0;
						flag = true;
					}
				}
				if (dictionary.TryGetValue("Keo 03b - Ban Ma Bung Cot Xoay 90 Do", out var value5))
				{
					if (value5.NumBoltRows != 2)
					{
						value5.NumBoltRows = 2;
						flag = true;
					}
					if (!(value5.FinPlateHeight <= 120.0) || value5.FinPlateHeight < 60.0)
					{
						value5.FinPlateHeight = 90.0;
						flag = true;
					}
					if (!(value5.FinPlateWidth >= 60.0))
					{
						value5.FinPlateWidth = 140.0;
						flag = true;
					}
					if (value5.ClearanceGap < 5.0)
					{
						value5.ClearanceGap = 15.0;
						flag = true;
					}
				}
				foreach (KeyValuePair<string, SteelBeamOverColumnConfig> item in LJBTU3G2RTC())
				{
					if (!dictionary.ContainsKey(item.Key))
					{
						dictionary[item.Key] = item.Value;
						flag = true;
					}
				}
				if (flag)
				{
					wnlTUTnnSuF(dictionary);
				}
				return dictionary;
			}
			catch (Exception ex)
			{
				LogHelper.dJPnYzDI6v1("Loi khi doc file Preset JSON BeamOverColumn: ", ex);
				return LJBTU3G2RTC();
			}
		}
		Dictionary<string, SteelBeamOverColumnConfig> dictionary2 = LJBTU3G2RTC();
		wnlTUTnnSuF(dictionary2);
		return dictionary2;
	}

	private static bool YCRTUc0UOKR(Dictionary<string, SteelBeamOverColumnConfig> dictionary_0, object object_1, object object_2, BeamOverColumnJointMode beamOverColumnJointMode_0, bool bool_0)
	{
		if (dictionary_0.TryGetValue((string)object_1, out var value))
		{
			value.JointMode = beamOverColumnJointMode_0;
			value.IsSlopedCap = bool_0;
			if (!dictionary_0.ContainsKey((string)object_2))
			{
				dictionary_0[(string)object_2] = value;
			}
			dictionary_0.Remove((string)object_1);
			return true;
		}
		return false;
	}

	public static void wnlTUTnnSuF(Dictionary<string, SteelBeamOverColumnConfig> dictionary_0)
	{
		try
		{
			string path = iUvTUN9j983();
			string contents = JsonConvert.SerializeObject(dictionary_0, Formatting.Indented);
			File.WriteAllText(path, contents, Encoding.UTF8);
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi ghi file Preset JSON BeamOverColumn: ", ex);
		}
	}

	private static Dictionary<string, SteelBeamOverColumnConfig> LJBTU3G2RTC()
	{
		return new Dictionary<string, SteelBeamOverColumnConfig>
		{
			["Keo 02 - Dinh Noc Bat Bu Long Canh"] = new SteelBeamOverColumnConfig
			{
				JointMode = BeamOverColumnJointMode.Keo02RidgeFlangeBolted,
				IsSlopedCap = false,
				CapPlateThickness = 20.0,
				CapPlateWidth = 260.0,
				CapPlateLength = 450.0,
				FinPlateThickness = 12.0,
				FinPlateWidth = 220.0,
				FinPlateHeight = 350.0,
				BoltDiameter = "M20",
				BoltGrade = "8.8",
				BoltGauge = 120.0,
				BoltPitch = 70.0,
				NumBoltRows = 3,
				FlangeBoltSpacingsX = "100 150 100",
				HasColumnWebStiffeners = true,
				ColumnWebStiffenerThickness = 12.0,
				AutoColumnWebStiffenerSize = true,
				ColumnWebStiffenerWidth = 100.0,
				ColumnWebStiffenerHeight = 220.0,
				ColumnWebStiffenerInnerChamferX = 15.0,
				ColumnWebStiffenerInnerChamferY = 15.0,
				ColumnWebStiffenerOuterChamferX = 15.0,
				ColumnWebStiffenerOuterChamferY = 15.0
			},
			["Keo 02a - Keo Doc Vat Bat Bu Long Canh"] = new SteelBeamOverColumnConfig
			{
				JointMode = BeamOverColumnJointMode.Keo02aSlopedFlangeBolted,
				IsSlopedCap = false,
				CapPlateThickness = 20.0,
				CapPlateWidth = 260.0,
				CapPlateLength = 450.0,
				BoltDiameter = "M20",
				BoltGrade = "8.8",
				BoltGauge = 120.0,
				BoltPitch = 120.0,
				NumBoltRows = 2,
				FlangeBoltSpacingsX = "120",
				HasColumnWebStiffeners = false,
				HasBeamWebStiffeners = true,
				BeamWebStiffenerThickness = 10.0,
				AutoBeamWebStiffenerSize = true,
				KeepBeamWebStiffenersVertical = true,
				BeamWebStiffenerInnerChamferX = 15.0,
				BeamWebStiffenerInnerChamferY = 15.0,
				BeamWebStiffenerOuterChamferX = 0.0,
				BeamWebStiffenerOuterChamferY = 0.0
			},
			["Keo 03 - Ban Dung Bat Bung Keo"] = new SteelBeamOverColumnConfig
			{
				JointMode = BeamOverColumnJointMode.Keo03WebPlate,
				CapPlateThickness = 16.0,
				CapPlateWidth = 240.0,
				CapPlateLength = 350.0,
				FinPlateThickness = 12.0,
				FinPlateWidth = 140.0,
				FinPlateHeight = 90.0,
				ClearanceGap = 15.0,
				BoltDiameter = "M20",
				BoltGrade = "8.8",
				BoltPitch = 70.0,
				NumBoltRows = 2,
				WebBoltSpacingsY = "60 70 70",
				HasColumnWebStiffeners = true
			},
			["Keo 03a - Ban Dung Tren Ban Nap"] = new SteelBeamOverColumnConfig
			{
				JointMode = BeamOverColumnJointMode.Keo03aWebPlateOnCap,
				CapPlateThickness = 20.0,
				CapPlateWidth = 260.0,
				CapPlateLength = 350.0,
				FinPlateThickness = 12.0,
				FinPlateWidth = 160.0,
				FinPlateHeight = 160.0,
				BoltDiameter = "M20",
				BoltGrade = "8.8",
				BoltGauge = 120.0,
				BoltPitch = 70.0,
				NumBoltRows = 2,
				WebBoltSpacingsY = "60 70 70",
				HasColumnWebStiffeners = true
			},
			["Keo 03b - Ban Ma Bung Cot Xoay 90 Do"] = new SteelBeamOverColumnConfig
			{
				JointMode = BeamOverColumnJointMode.Keo03bDirectWebSeat,
				CapPlateThickness = 16.0,
				CapPlateWidth = 240.0,
				CapPlateLength = 350.0,
				FinPlateThickness = 12.0,
				FinPlateWidth = 140.0,
				FinPlateHeight = 90.0,
				ClearanceGap = 15.0,
				BoltDiameter = "M20",
				BoltGrade = "8.8",
				BoltPitch = 70.0,
				NumBoltRows = 2,
				WebBoltSpacingsY = "60 70 70",
				WeldThicknessFin = 6.0,
				HasColumnWebStiffeners = false,
				HasBeamWebStiffeners = false
			}
		};
	}

	static SteelBeamOverColumnConfigStorage()
	{
		zclTUZoNV6M = new Guid("B7C59E32-5A4F-4D88-81F2-7B8E6F9C2D4A");
	}

	internal static bool cfsaL0refvMmei6QSxDT()
	{
		return Acu6Gore2Ibe0saV0M4c == null;
	}
}

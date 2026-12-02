using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;

namespace HtStructural.Addin.Features.Estimation.Cost;

public static class CostEstimationDatabase
{
	internal static object cclv8twLBk1k6cPor0ff;

	private static string VkeslM9n4xx(string string_0)
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Estimation");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string text2 = string.Join("_", string_0.Split(Path.GetInvalidFileNameChars()));
		return Path.Combine(text, text2 + ".db");
	}

	public static void VtMsl9iGvn1(string string_0)
	{
		string text = VkeslM9n4xx(string_0);
		using (SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text))
		{
			sqliteConnection.Open();
			djxslxasNXN(sqliteConnection);
		}
		agjslmGcEuf(string_0);
	}

	private static void djxslxasNXN(SqliteConnection sqliteConnection_0)
	{
		List<CostFamilySetting> list = new List<CostFamilySetting>();
		bool flag = false;
		try
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			using (SqliteCommand sqliteCommand = new SqliteCommand("PRAGMA table_info(cost_estimation_family_settings)", sqliteConnection_0))
			{
				using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
				while (sqliteDataReader.Read())
				{
					hashSet.Add(sqliteDataReader.GetString(1));
				}
			}
			if (hashSet.Count > 0 && (hashSet.Contains("category") || !hashSet.Contains("original_category") || !hashSet.Contains("target_category") || !hashSet.Contains("concrete_code") || !hashSet.Contains("formwork_code") || !hashSet.Contains("rebar_code")))
			{
				List<string> list2 = new List<string> { "family_name" };
				if (hashSet.Contains("original_category"))
				{
					list2.Add("original_category");
				}
				else if (hashSet.Contains("category"))
				{
					list2.Add("category AS original_category");
				}
				else
				{
					list2.Add("'Ignore' AS original_category");
				}
				if (hashSet.Contains("target_category"))
				{
					list2.Add("target_category");
				}
				else if (hashSet.Contains("category"))
				{
					list2.Add("category AS target_category");
				}
				else
				{
					list2.Add("'Ignore' AS target_category");
				}
				list2.Add((!hashSet.Contains("concrete_code")) ? "'' AS concrete_code" : "concrete_code");
				list2.Add(hashSet.Contains("formwork_code") ? "formwork_code" : "'' AS formwork_code");
				list2.Add((!hashSet.Contains("rebar_code")) ? "'' AS rebar_code" : "rebar_code");
				using (SqliteCommand sqliteCommand2 = new SqliteCommand("SELECT " + string.Join(", ", list2) + " FROM cost_estimation_family_settings", sqliteConnection_0))
				{
					using SqliteDataReader sqliteDataReader2 = sqliteCommand2.ExecuteReader();
					while (sqliteDataReader2.Read())
					{
						list.Add(new CostFamilySetting
						{
							FamilyName = sqliteDataReader2.GetString(0),
							OriginalCategory = ((!sqliteDataReader2.IsDBNull(1)) ? sqliteDataReader2.GetString(1) : "Ignore"),
							TargetCategory = ((!sqliteDataReader2.IsDBNull(2)) ? sqliteDataReader2.GetString(2) : "Ignore"),
							ConcreteCode = ((!sqliteDataReader2.IsDBNull(3)) ? sqliteDataReader2.GetString(3) : string.Empty),
							FormworkCode = (sqliteDataReader2.IsDBNull(4) ? string.Empty : sqliteDataReader2.GetString(4)),
							RebarCode = ((!sqliteDataReader2.IsDBNull(5)) ? sqliteDataReader2.GetString(5) : string.Empty)
						});
					}
				}
				using (SqliteCommand sqliteCommand3 = new SqliteCommand("DROP TABLE IF EXISTS cost_estimation_family_settings", sqliteConnection_0))
				{
					sqliteCommand3.ExecuteNonQuery();
				}
				flag = true;
			}
		}
		catch
		{
		}
		string[] array = new string[4] { "CREATE TABLE IF NOT EXISTS cost_estimation_prices (\r\n                    work_code TEXT PRIMARY KEY,\r\n                    work_name TEXT NOT NULL,\r\n                    unit TEXT NOT NULL,\r\n                    material_price REAL NOT NULL DEFAULT 0,\r\n                    labor_price REAL NOT NULL DEFAULT 0,\r\n                    machine_price REAL NOT NULL DEFAULT 0\r\n                )", "CREATE TABLE IF NOT EXISTS cost_estimation_elements (\r\n                    element_id INTEGER PRIMARY KEY,\r\n                    family_name TEXT,\r\n                    category TEXT NOT NULL,\r\n                    mark TEXT,\r\n                    dimensions TEXT,\r\n                    concrete_volume REAL DEFAULT 0,\r\n                    formwork_area REAL DEFAULT 0,\r\n                    rebar_weight REAL DEFAULT 0,\r\n                    rebar_weight_d10 REAL DEFAULT 0,\r\n                    rebar_weight_d18 REAL DEFAULT 0,\r\n                    rebar_weight_d18plus REAL DEFAULT 0,\r\n                    level_id TEXT,\r\n                    level_name TEXT,\r\n                    level_elevation REAL DEFAULT 0,\r\n                    concrete_code TEXT,\r\n                    formwork_code TEXT,\r\n                    rebar_code TEXT\r\n                )", "CREATE TABLE IF NOT EXISTS cost_estimation_settings (\r\n                    setting_key TEXT PRIMARY KEY,\r\n                    setting_value TEXT NOT NULL\r\n                )", "CREATE TABLE IF NOT EXISTS cost_estimation_family_settings (\r\n                    family_name TEXT PRIMARY KEY,\r\n                    original_category TEXT NOT NULL,\r\n                    target_category TEXT NOT NULL,\r\n                    concrete_code TEXT,\r\n                    formwork_code TEXT,\r\n                    rebar_code TEXT,\r\n                    rebar_member_count_method TEXT DEFAULT 'Default',\r\n                    rebar_member_count_value TEXT DEFAULT ''\r\n                )" };
		for (int i = 0; i < array.Length; i++)
		{
			using SqliteCommand sqliteCommand4 = new SqliteCommand(array[i], sqliteConnection_0);
			sqliteCommand4.ExecuteNonQuery();
		}
		if (flag && list.Count > 0)
		{
			try
			{
				string commandText = "INSERT OR REPLACE INTO cost_estimation_family_settings (family_name, original_category, target_category, concrete_code, formwork_code, rebar_code, rebar_member_count_method, rebar_member_count_value) VALUES (@name, @orig, @target, @cCode, @fCode, @rCode, @mMethod, @mValue)";
				foreach (CostFamilySetting item in list)
				{
					using SqliteCommand sqliteCommand5 = new SqliteCommand(commandText, sqliteConnection_0);
					sqliteCommand5.Parameters.AddWithValue("@name", item.FamilyName);
					sqliteCommand5.Parameters.AddWithValue("@orig", item.OriginalCategory);
					sqliteCommand5.Parameters.AddWithValue("@target", item.TargetCategory);
					sqliteCommand5.Parameters.AddWithValue("@cCode", item.ConcreteCode ?? string.Empty);
					sqliteCommand5.Parameters.AddWithValue("@fCode", item.FormworkCode ?? string.Empty);
					sqliteCommand5.Parameters.AddWithValue("@rCode", item.RebarCode ?? string.Empty);
					sqliteCommand5.Parameters.AddWithValue("@mMethod", item.RebarMemberCountMethod ?? "Default");
					sqliteCommand5.Parameters.AddWithValue("@mValue", item.RebarMemberCountValue ?? string.Empty);
					sqliteCommand5.ExecuteNonQuery();
				}
			}
			catch
			{
			}
		}
		try
		{
			array = new string[6] { "ALTER TABLE cost_estimation_elements ADD COLUMN family_name TEXT", "ALTER TABLE cost_estimation_elements ADD COLUMN rebar_weight_d10 REAL DEFAULT 0", "ALTER TABLE cost_estimation_elements ADD COLUMN rebar_weight_d18 REAL DEFAULT 0", "ALTER TABLE cost_estimation_elements ADD COLUMN rebar_weight_d18plus REAL DEFAULT 0", "ALTER TABLE cost_estimation_family_settings ADD COLUMN rebar_member_count_method TEXT DEFAULT 'Default'", "ALTER TABLE cost_estimation_family_settings ADD COLUMN rebar_member_count_value TEXT DEFAULT ''" };
			foreach (string commandText2 in array)
			{
				try
				{
					using SqliteCommand sqliteCommand6 = new SqliteCommand(commandText2, sqliteConnection_0);
					sqliteCommand6.ExecuteNonQuery();
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	public static void agjslmGcEuf(string string_0)
	{
		string text = VkeslM9n4xx(string_0);
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		List<CostWorkItem> list = new List<CostWorkItem>
		{
			new CostWorkItem
			{
				WorkCode = "AF.11111",
				WorkName = "Bê tông móng mác 250, đá 1x2",
				Unit = "m3",
				MaterialPrice = 1350000.0,
				LaborPrice = 180000.0,
				MachinePrice = 50000.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.81111",
				WorkName = "Ván khuôn móng gỗ",
				Unit = "m2",
				MaterialPrice = 120000.0,
				LaborPrice = 90000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61110",
				WorkName = "Cốt thép móng d < 10mm",
				Unit = "kg",
				MaterialPrice = 16400.0,
				LaborPrice = 4000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61111",
				WorkName = "Cốt thép móng d <= 18mm",
				Unit = "kg",
				MaterialPrice = 16500.0,
				LaborPrice = 4200.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61112",
				WorkName = "Cốt thép móng d > 18mm",
				Unit = "kg",
				MaterialPrice = 16600.0,
				LaborPrice = 4400.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.11211",
				WorkName = "Bê tông cột mác 250, đá 1x2",
				Unit = "m3",
				MaterialPrice = 1420000.0,
				LaborPrice = 260000.0,
				MachinePrice = 60000.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.82111",
				WorkName = "Ván khuôn cột gỗ",
				Unit = "m2",
				MaterialPrice = 150000.0,
				LaborPrice = 140000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61210",
				WorkName = "Cốt thép cột d < 10mm",
				Unit = "kg",
				MaterialPrice = 16600.0,
				LaborPrice = 4800.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61211",
				WorkName = "Cốt thép cột d <= 18mm",
				Unit = "kg",
				MaterialPrice = 16700.0,
				LaborPrice = 5000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61212",
				WorkName = "Cốt thép cột d > 18mm",
				Unit = "kg",
				MaterialPrice = 16800.0,
				LaborPrice = 5200.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.11311",
				WorkName = "Bê tông dầm mác 250, đá 1x2",
				Unit = "m3",
				MaterialPrice = 1380000.0,
				LaborPrice = 220000.0,
				MachinePrice = 55000.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.83111",
				WorkName = "Ván khuôn dầm gỗ",
				Unit = "m2",
				MaterialPrice = 140000.0,
				LaborPrice = 120000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61310",
				WorkName = "Cốt thép dầm d < 10mm",
				Unit = "kg",
				MaterialPrice = 16400.0,
				LaborPrice = 4400.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61311",
				WorkName = "Cốt thép dầm d <= 18mm",
				Unit = "kg",
				MaterialPrice = 16600.0,
				LaborPrice = 4800.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61312",
				WorkName = "Cốt thép dầm d > 18mm",
				Unit = "kg",
				MaterialPrice = 16700.0,
				LaborPrice = 5000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.11411",
				WorkName = "Bê tông sàn mác 250, đá 1x2",
				Unit = "m3",
				MaterialPrice = 1380000.0,
				LaborPrice = 190000.0,
				MachinePrice = 55000.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.84111",
				WorkName = "Ván khuôn sàn gỗ",
				Unit = "m2",
				MaterialPrice = 130000.0,
				LaborPrice = 100000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61410",
				WorkName = "Cốt thép sàn d < 10mm",
				Unit = "kg",
				MaterialPrice = 16400.0,
				LaborPrice = 4000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61411",
				WorkName = "Cốt thép sàn d <= 18mm",
				Unit = "kg",
				MaterialPrice = 16500.0,
				LaborPrice = 4200.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61412",
				WorkName = "Cốt thép sàn d > 18mm",
				Unit = "kg",
				MaterialPrice = 16600.0,
				LaborPrice = 4400.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AI.11111",
				WorkName = "Sản xuất, lắp dựng cột thép hình",
				Unit = "kg",
				MaterialPrice = 28000.0,
				LaborPrice = 8000.0,
				MachinePrice = 2000.0
			},
			new CostWorkItem
			{
				WorkCode = "AI.11211",
				WorkName = "Sản xuất, lắp dựng dầm thép hình",
				Unit = "kg",
				MaterialPrice = 27500.0,
				LaborPrice = 7800.0,
				MachinePrice = 1800.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.11511",
				WorkName = "Bê tông bản thang mác 250, đá 1x2",
				Unit = "m3",
				MaterialPrice = 1450000.0,
				LaborPrice = 300000.0,
				MachinePrice = 60000.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.85111",
				WorkName = "Ván khuôn cầu thang gỗ",
				Unit = "m2",
				MaterialPrice = 160000.0,
				LaborPrice = 180000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61510",
				WorkName = "Cốt thép cầu thang d < 10mm",
				Unit = "kg",
				MaterialPrice = 16500.0,
				LaborPrice = 4600.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61511",
				WorkName = "Cốt thép cầu thang d <= 18mm",
				Unit = "kg",
				MaterialPrice = 16700.0,
				LaborPrice = 5000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61512",
				WorkName = "Cốt thép cầu thang d > 18mm",
				Unit = "kg",
				MaterialPrice = 16800.0,
				LaborPrice = 5200.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.11611",
				WorkName = "Bê tông lanh tô mác 250, đá 1x2",
				Unit = "m3",
				MaterialPrice = 1400000.0,
				LaborPrice = 280000.0,
				MachinePrice = 50000.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.86111",
				WorkName = "Ván khuôn lanh tô gỗ",
				Unit = "m2",
				MaterialPrice = 130000.0,
				LaborPrice = 110000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61610",
				WorkName = "Cốt thép lanh tô d < 10mm",
				Unit = "kg",
				MaterialPrice = 16300.0,
				LaborPrice = 4200.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61611",
				WorkName = "Cốt thép lanh tô d <= 18mm",
				Unit = "kg",
				MaterialPrice = 16500.0,
				LaborPrice = 4600.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61612",
				WorkName = "Cốt thép lanh tô d > 18mm",
				Unit = "kg",
				MaterialPrice = 16600.0,
				LaborPrice = 4800.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.11711",
				WorkName = "Bê tông bổ trụ mác 250, đá 1x2",
				Unit = "m3",
				MaterialPrice = 1410000.0,
				LaborPrice = 270000.0,
				MachinePrice = 50000.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.87111",
				WorkName = "Ván khuôn bổ trụ gỗ",
				Unit = "m2",
				MaterialPrice = 140000.0,
				LaborPrice = 130000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61710",
				WorkName = "Cốt thép bổ trụ d < 10mm",
				Unit = "kg",
				MaterialPrice = 16400.0,
				LaborPrice = 4300.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61711",
				WorkName = "Cốt thép bổ trụ d <= 18mm",
				Unit = "kg",
				MaterialPrice = 16600.0,
				LaborPrice = 4700.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61712",
				WorkName = "Cốt thép bổ trụ d > 18mm",
				Unit = "kg",
				MaterialPrice = 16700.0,
				LaborPrice = 4900.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.11811",
				WorkName = "Bê tông cấu kiện khác mác 250, đá 1x2",
				Unit = "m3",
				MaterialPrice = 1390000.0,
				LaborPrice = 200000.0,
				MachinePrice = 50000.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.88111",
				WorkName = "Ván khuôn cấu kiện khác gỗ",
				Unit = "m2",
				MaterialPrice = 135000.0,
				LaborPrice = 110000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61810",
				WorkName = "Cốt thép cấu kiện khác d < 10mm",
				Unit = "kg",
				MaterialPrice = 16300.0,
				LaborPrice = 4100.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61811",
				WorkName = "Cốt thép cấu kiện khác d <= 18mm",
				Unit = "kg",
				MaterialPrice = 16500.0,
				LaborPrice = 4500.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61812",
				WorkName = "Cốt thép cấu kiện khác d > 18mm",
				Unit = "kg",
				MaterialPrice = 16600.0,
				LaborPrice = 4700.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.11911",
				WorkName = "Bê tông lót móng mác 100, đá 4x6",
				Unit = "m3",
				MaterialPrice = 1100000.0,
				LaborPrice = 150000.0,
				MachinePrice = 40000.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.89111",
				WorkName = "Ván khuôn lót móng gỗ",
				Unit = "m2",
				MaterialPrice = 80000.0,
				LaborPrice = 60000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61911",
				WorkName = "Cốt thép lót móng",
				Unit = "kg",
				MaterialPrice = 0.0,
				LaborPrice = 0.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.11221",
				WorkName = "Bê tông vách mác 250, đá 1x2",
				Unit = "m3",
				MaterialPrice = 1400000.0,
				LaborPrice = 250000.0,
				MachinePrice = 55000.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.82211",
				WorkName = "Ván khuôn vách gỗ",
				Unit = "m2",
				MaterialPrice = 145000.0,
				LaborPrice = 130000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61220",
				WorkName = "Cốt thép vách d < 10mm",
				Unit = "kg",
				MaterialPrice = 16600.0,
				LaborPrice = 4800.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61221",
				WorkName = "Cốt thép vách d <= 18mm",
				Unit = "kg",
				MaterialPrice = 16700.0,
				LaborPrice = 5000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AF.61222",
				WorkName = "Cốt thép vách d > 18mm",
				Unit = "kg",
				MaterialPrice = 16800.0,
				LaborPrice = 5200.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AE.11000",
				WorkName = "Xây tường gạch ống",
				Unit = "m3",
				MaterialPrice = 1450000.0,
				LaborPrice = 380000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AL.11000",
				WorkName = "Xây đá hộc mác 75",
				Unit = "m3",
				MaterialPrice = 950000.0,
				LaborPrice = 320000.0,
				MachinePrice = 0.0
			},
			new CostWorkItem
			{
				WorkCode = "AB.11000",
				WorkName = "Đào đất hố móng bằng máy kết hợp thủ công",
				Unit = "m3",
				MaterialPrice = 0.0,
				LaborPrice = 55000.0,
				MachinePrice = 25000.0
			}
		};
		using (SqliteTransaction sqliteTransaction = sqliteConnection.BeginTransaction())
		{
			foreach (CostWorkItem item in list)
			{
				int num = 0;
				using (SqliteCommand sqliteCommand = new SqliteCommand("UPDATE cost_estimation_prices SET work_name = @name, unit = @unit WHERE work_code = @code", sqliteConnection))
				{
					sqliteCommand.Transaction = sqliteTransaction;
					sqliteCommand.Parameters.AddWithValue("@name", item.WorkName);
					sqliteCommand.Parameters.AddWithValue("@unit", item.Unit);
					sqliteCommand.Parameters.AddWithValue("@code", item.WorkCode);
					num = sqliteCommand.ExecuteNonQuery();
				}
				if (num == 0)
				{
					using SqliteCommand sqliteCommand2 = new SqliteCommand("INSERT INTO cost_estimation_prices (work_code, work_name, unit, material_price, labor_price, machine_price) VALUES (@code, @name, @unit, @mat, @lab, @mac)", sqliteConnection);
					sqliteCommand2.Transaction = sqliteTransaction;
					sqliteCommand2.Parameters.AddWithValue("@code", item.WorkCode);
					sqliteCommand2.Parameters.AddWithValue("@name", item.WorkName);
					sqliteCommand2.Parameters.AddWithValue("@unit", item.Unit);
					sqliteCommand2.Parameters.AddWithValue("@mat", item.MaterialPrice);
					sqliteCommand2.Parameters.AddWithValue("@lab", item.LaborPrice);
					sqliteCommand2.Parameters.AddWithValue("@mac", item.MachinePrice);
					sqliteCommand2.ExecuteNonQuery();
				}
			}
			sqliteTransaction.Commit();
		}
		using (SqliteCommand sqliteCommand3 = new SqliteCommand("UPDATE cost_estimation_prices SET material_price = 1380000 WHERE work_code = 'AF.11311' AND material_price = 140000", sqliteConnection))
		{
			sqliteCommand3.ExecuteNonQuery();
		}
		long num2 = 0L;
		using (SqliteCommand sqliteCommand4 = new SqliteCommand("SELECT COUNT(1) FROM cost_estimation_settings", sqliteConnection))
		{
			num2 = Convert.ToInt64(sqliteCommand4.ExecuteScalar());
		}
		if (num2 != 0L)
		{
			return;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "IgnoreNestedFamilies", "True" },
			{ "SteelKeywords", "H-Shape,I-Section,L-Steel,Box Column,Dầm thép" },
			{ "AutoDetectSteelMaterial", "True" },
			{ "FloorToFoundationKeywords", "móng,foundation,mat,slab on grade" },
			{ "FramingToFoundationKeywords", "giằng móng,dầm móng,grade beam,tie beam" }
		};
		using SqliteTransaction sqliteTransaction2 = sqliteConnection.BeginTransaction();
		foreach (KeyValuePair<string, string> item2 in dictionary)
		{
			using SqliteCommand sqliteCommand5 = new SqliteCommand("INSERT OR REPLACE INTO cost_estimation_settings (setting_key, setting_value) VALUES (@key, @val)", sqliteConnection);
			sqliteCommand5.Transaction = sqliteTransaction2;
			sqliteCommand5.Parameters.AddWithValue("@key", item2.Key);
			sqliteCommand5.Parameters.AddWithValue("@val", item2.Value);
			sqliteCommand5.ExecuteNonQuery();
		}
		sqliteTransaction2.Commit();
	}

	public static List<CostWorkItem> UbYsljRbEah(string string_0)
	{
		string text = VkeslM9n4xx(string_0);
		List<CostWorkItem> list = new List<CostWorkItem>();
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("SELECT work_code, work_name, unit, material_price, labor_price, machine_price FROM cost_estimation_prices ORDER BY work_code", sqliteConnection);
		using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
		while (sqliteDataReader.Read())
		{
			list.Add(new CostWorkItem
			{
				WorkCode = sqliteDataReader.GetString(0),
				WorkName = sqliteDataReader.GetString(1),
				Unit = sqliteDataReader.GetString(2),
				MaterialPrice = sqliteDataReader.GetDouble(3),
				LaborPrice = sqliteDataReader.GetDouble(4),
				MachinePrice = sqliteDataReader.GetDouble(5)
			});
		}
		return list;
	}

	public static void H4lslNKSTPT(string string_0, CostWorkItem costWorkItem_0)
	{
		string text = VkeslM9n4xx(string_0);
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("INSERT OR REPLACE INTO cost_estimation_prices \r\n                            (work_code, work_name, unit, material_price, labor_price, machine_price) \r\n                            VALUES (@code, @name, @unit, @mat, @lab, @mac)", sqliteConnection);
		sqliteCommand.Parameters.AddWithValue("@code", costWorkItem_0.WorkCode);
		sqliteCommand.Parameters.AddWithValue("@name", costWorkItem_0.WorkName);
		sqliteCommand.Parameters.AddWithValue("@unit", costWorkItem_0.Unit);
		sqliteCommand.Parameters.AddWithValue("@mat", costWorkItem_0.MaterialPrice);
		sqliteCommand.Parameters.AddWithValue("@lab", costWorkItem_0.LaborPrice);
		sqliteCommand.Parameters.AddWithValue("@mac", costWorkItem_0.MachinePrice);
		sqliteCommand.ExecuteNonQuery();
	}

	public static List<CostEstimationElement> vnBslc6SJY6(string string_0)
	{
		string text = VkeslM9n4xx(string_0);
		List<CostEstimationElement> list = new List<CostEstimationElement>();
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = new SqliteCommand("SELECT element_id, family_name, category, mark, dimensions, concrete_volume, formwork_area, rebar_weight, \r\n                                   level_id, level_name, level_elevation, concrete_code, formwork_code, rebar_code,\r\n                                   rebar_weight_d10, rebar_weight_d18, rebar_weight_d18plus\r\n                            FROM cost_estimation_elements", sqliteConnection);
		using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
		while (sqliteDataReader.Read())
		{
			list.Add(new CostEstimationElement
			{
				ElementId = sqliteDataReader.GetInt32(0),
				FamilyName = ((!sqliteDataReader.IsDBNull(1)) ? sqliteDataReader.GetString(1) : string.Empty),
				Category = sqliteDataReader.GetString(2),
				Mark = ((!sqliteDataReader.IsDBNull(3)) ? sqliteDataReader.GetString(3) : string.Empty),
				Dimensions = ((!sqliteDataReader.IsDBNull(4)) ? sqliteDataReader.GetString(4) : string.Empty),
				ConcreteVolume = sqliteDataReader.GetDouble(5),
				FormworkArea = sqliteDataReader.GetDouble(6),
				RebarWeight = sqliteDataReader.GetDouble(7),
				LevelId = ((!sqliteDataReader.IsDBNull(8)) ? sqliteDataReader.GetString(8) : string.Empty),
				LevelName = ((!sqliteDataReader.IsDBNull(9)) ? sqliteDataReader.GetString(9) : string.Empty),
				LevelElevation = sqliteDataReader.GetDouble(10),
				ConcreteCode = ((!sqliteDataReader.IsDBNull(11)) ? sqliteDataReader.GetString(11) : string.Empty),
				FormworkCode = ((!sqliteDataReader.IsDBNull(12)) ? sqliteDataReader.GetString(12) : string.Empty),
				RebarCode = ((!sqliteDataReader.IsDBNull(13)) ? sqliteDataReader.GetString(13) : string.Empty),
				RebarWeightD10 = ((sqliteDataReader.FieldCount > 14 && !sqliteDataReader.IsDBNull(14)) ? sqliteDataReader.GetDouble(14) : 0.0),
				RebarWeightD18 = ((sqliteDataReader.FieldCount > 15 && !sqliteDataReader.IsDBNull(15)) ? sqliteDataReader.GetDouble(15) : 0.0),
				RebarWeightD18Plus = ((sqliteDataReader.FieldCount > 16 && !sqliteDataReader.IsDBNull(16)) ? sqliteDataReader.GetDouble(16) : 0.0)
			});
		}
		return list;
	}

	public static void O2ZslTSOOhd(string string_0, List<CostEstimationElement> list_0)
	{
		string text = VkeslM9n4xx(string_0);
		using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
		sqliteConnection.Open();
		using (SqliteCommand sqliteCommand = new SqliteCommand("DELETE FROM cost_estimation_elements", sqliteConnection))
		{
			sqliteCommand.ExecuteNonQuery();
		}
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		using SqliteTransaction sqliteTransaction = sqliteConnection.BeginTransaction();
		string commandText = "INSERT INTO cost_estimation_elements \r\n                                (element_id, family_name, category, mark, dimensions, concrete_volume, formwork_area, rebar_weight, \r\n                                 level_id, level_name, level_elevation, concrete_code, formwork_code, rebar_code,\r\n                                 rebar_weight_d10, rebar_weight_d18, rebar_weight_d18plus) \r\n                                VALUES (@id, @famName, @cat, @mark, @dims, @vol, @fw, @rb, @lvlId, @lvlName, @lvlElev, @cCode, @fCode, @rCode,\r\n                                 @rbD10, @rbD18, @rbD18plus)";
		foreach (CostEstimationElement item in list_0)
		{
			using SqliteCommand sqliteCommand2 = new SqliteCommand(commandText, sqliteConnection);
			sqliteCommand2.Transaction = sqliteTransaction;
			sqliteCommand2.Parameters.AddWithValue("@id", item.ElementId);
			sqliteCommand2.Parameters.AddWithValue("@famName", item.FamilyName ?? string.Empty);
			sqliteCommand2.Parameters.AddWithValue("@cat", item.Category);
			sqliteCommand2.Parameters.AddWithValue("@mark", item.Mark ?? string.Empty);
			sqliteCommand2.Parameters.AddWithValue("@dims", item.Dimensions ?? string.Empty);
			sqliteCommand2.Parameters.AddWithValue("@vol", item.ConcreteVolume);
			sqliteCommand2.Parameters.AddWithValue("@fw", item.FormworkArea);
			sqliteCommand2.Parameters.AddWithValue("@rb", item.RebarWeight);
			sqliteCommand2.Parameters.AddWithValue("@lvlId", item.LevelId ?? string.Empty);
			sqliteCommand2.Parameters.AddWithValue("@lvlName", item.LevelName ?? string.Empty);
			sqliteCommand2.Parameters.AddWithValue("@lvlElev", item.LevelElevation);
			sqliteCommand2.Parameters.AddWithValue("@cCode", item.ConcreteCode ?? string.Empty);
			sqliteCommand2.Parameters.AddWithValue("@fCode", item.FormworkCode ?? string.Empty);
			sqliteCommand2.Parameters.AddWithValue("@rCode", item.RebarCode ?? string.Empty);
			sqliteCommand2.Parameters.AddWithValue("@rbD10", item.RebarWeightD10);
			sqliteCommand2.Parameters.AddWithValue("@rbD18", item.RebarWeightD18);
			sqliteCommand2.Parameters.AddWithValue("@rbD18plus", item.RebarWeightD18Plus);
			sqliteCommand2.ExecuteNonQuery();
		}
		sqliteTransaction.Commit();
	}

	public static string Gtdsl3Zs4c3(string string_0, object object_1, object object_2)
	{
		string text = VkeslM9n4xx(string_0);
		try
		{
			using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
			sqliteConnection.Open();
			using SqliteCommand sqliteCommand = new SqliteCommand("SELECT setting_value FROM cost_estimation_settings WHERE setting_key = @key", sqliteConnection);
			sqliteCommand.Parameters.AddWithValue("@key", object_1);
			object obj = sqliteCommand.ExecuteScalar();
			if (obj != null && obj != DBNull.Value)
			{
				return obj.ToString();
			}
		}
		catch
		{
		}
		return (string)object_2;
	}

	public static void wokslZgyKcR(string string_0, object object_1, object object_2)
	{
		string text = VkeslM9n4xx(string_0);
		try
		{
			using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
			sqliteConnection.Open();
			using SqliteCommand sqliteCommand = new SqliteCommand("INSERT OR REPLACE INTO cost_estimation_settings (setting_key, setting_value) VALUES (@key, @value)", sqliteConnection);
			sqliteCommand.Parameters.AddWithValue("@key", object_1);
			sqliteCommand.Parameters.AddWithValue("@value", object_2);
			sqliteCommand.ExecuteNonQuery();
		}
		catch
		{
		}
	}

	public static List<CostFamilySetting> hItslPiQ4t1(string string_0)
	{
		string text = VkeslM9n4xx(string_0);
		List<CostFamilySetting> list = new List<CostFamilySetting>();
		try
		{
			using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
			sqliteConnection.Open();
			using SqliteCommand sqliteCommand = new SqliteCommand("SELECT family_name, original_category, target_category, concrete_code, formwork_code, rebar_code, rebar_member_count_method, rebar_member_count_value FROM cost_estimation_family_settings", sqliteConnection);
			using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
			while (sqliteDataReader.Read())
			{
				CostFamilySetting costFamilySetting2 = new CostFamilySetting
				{
					FamilyName = sqliteDataReader.GetString(0),
					OriginalCategory = sqliteDataReader.GetString(1),
					TargetCategory = sqliteDataReader.GetString(2),
					ConcreteCode = ((!sqliteDataReader.IsDBNull(3)) ? sqliteDataReader.GetString(3) : string.Empty),
					FormworkCode = ((!sqliteDataReader.IsDBNull(4)) ? sqliteDataReader.GetString(4) : string.Empty),
					RebarCode = ((!sqliteDataReader.IsDBNull(5)) ? sqliteDataReader.GetString(5) : string.Empty)
				};
				string text2 = ((sqliteDataReader.FieldCount > 6 && !sqliteDataReader.IsDBNull(6)) ? sqliteDataReader.GetString(6) : string.Empty);
				string rebarMemberCountValue = ((sqliteDataReader.FieldCount > 7 && !sqliteDataReader.IsDBNull(7)) ? sqliteDataReader.GetString(7) : string.Empty);
				if (string.IsNullOrEmpty(text2))
				{
					if (costFamilySetting2.TargetCategory == "Beam" || costFamilySetting2.TargetCategory == "Floor")
					{
						text2 = "RebarParameter";
						rebarMemberCountValue = "SO_CAU_KIEN";
					}
					else
					{
						text2 = "Manual";
						rebarMemberCountValue = "1";
					}
				}
				costFamilySetting2.RebarMemberCountMethod = text2;
				costFamilySetting2.RebarMemberCountValue = rebarMemberCountValue;
				list.Add(costFamilySetting2);
			}
		}
		catch
		{
		}
		return list;
	}

	public static void IpuslRXmtHd(string string_0, List<CostFamilySetting> list_0)
	{
		string text = VkeslM9n4xx(string_0);
		try
		{
			using SqliteConnection sqliteConnection = new SqliteConnection("Data Source=" + text);
			sqliteConnection.Open();
			using SqliteTransaction sqliteTransaction = sqliteConnection.BeginTransaction();
			string commandText = "INSERT OR REPLACE INTO cost_estimation_family_settings (family_name, original_category, target_category, concrete_code, formwork_code, rebar_code, rebar_member_count_method, rebar_member_count_value) VALUES (@name, @orig, @target, @cCode, @fCode, @rCode, @mMethod, @mValue)";
			foreach (CostFamilySetting item in list_0)
			{
				using SqliteCommand sqliteCommand = new SqliteCommand(commandText, sqliteConnection);
				sqliteCommand.Transaction = sqliteTransaction;
				sqliteCommand.Parameters.AddWithValue("@name", item.FamilyName);
				sqliteCommand.Parameters.AddWithValue("@orig", item.OriginalCategory);
				sqliteCommand.Parameters.AddWithValue("@target", item.TargetCategory);
				sqliteCommand.Parameters.AddWithValue("@cCode", item.ConcreteCode ?? string.Empty);
				sqliteCommand.Parameters.AddWithValue("@fCode", item.FormworkCode ?? string.Empty);
				sqliteCommand.Parameters.AddWithValue("@rCode", item.RebarCode ?? string.Empty);
				sqliteCommand.Parameters.AddWithValue("@mMethod", item.RebarMemberCountMethod ?? "Default");
				sqliteCommand.Parameters.AddWithValue("@mValue", item.RebarMemberCountValue ?? string.Empty);
				sqliteCommand.ExecuteNonQuery();
			}
			sqliteTransaction.Commit();
		}
		catch (Exception ex)
		{
			throw new Exception("Database save error: " + ex.Message, ex);
		}
	}

	internal static bool s3PQmRwLG79XyjOv9T5Z()
	{
		return cclv8twLBk1k6cPor0ff == null;
	}
}

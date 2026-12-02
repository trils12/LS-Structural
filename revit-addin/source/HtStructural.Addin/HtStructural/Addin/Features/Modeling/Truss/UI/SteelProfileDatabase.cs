using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public class SteelProfileDatabase
{
	private static SteelProfileDatabase kdAlMkd3qYb;

	private readonly List<SteelProfile> SbSlMAV56x4 = new List<SteelProfile>();

	private static object eoAW5DQvl1VDx0cEJUEf;

	public static SteelProfileDatabase Instance => kdAlMkd3qYb ?? (kdAlMkd3qYb = new SteelProfileDatabase());

	public string DatabasePath
	{
		get
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Database");
			Directory.CreateDirectory(text);
			return Path.Combine(text, "SteelProfiles_TCVN.db");
		}
	}

	private string ConnectionString => "Data Source=" + DatabasePath + ";";

	public SteelProfileDatabase()
	{
		CsiAssemblyLoader.Initialize();
		W6llM15IY5u();
		X21lMgjphMt();
	}

	private void W6llM15IY5u()
	{
		try
		{
			File.Exists(DatabasePath);
			using SqliteConnection sqliteConnection = new SqliteConnection(ConnectionString);
			sqliteConnection.Open();
			using (SqliteCommand sqliteCommand = new SqliteCommand("\r\n                        CREATE TABLE IF NOT EXISTS SteelProfiles (\r\n                            Name TEXT PRIMARY KEY,\r\n                            Category TEXT NOT NULL,\r\n                            Standard TEXT,\r\n                            Height REAL,\r\n                            Width REAL,\r\n                            WebThickness REAL,\r\n                            FlangeThickness REAL,\r\n                            Radius REAL,\r\n                            AreaCm2 REAL,\r\n                            WeightKgM REAL,\r\n                            IsCustom INTEGER DEFAULT 0,\r\n                            Gap REAL DEFAULT 0\r\n                        );", sqliteConnection))
			{
				sqliteCommand.ExecuteNonQuery();
			}
			ckwlMqfW49a(sqliteConnection);
			using (SqliteCommand sqliteCommand2 = new SqliteCommand("SELECT COUNT(*) FROM SteelProfiles", sqliteConnection))
			{
				if ((long)(sqliteCommand2.ExecuteScalar() ?? ((object)0L)) == 0L)
				{
					y9NlM7M9jFD(sqliteConnection);
				}
			}
			foreach (string item in XMglMOGgyi7())
			{
				using SqliteCommand sqliteCommand3 = new SqliteCommand(item, sqliteConnection);
				sqliteCommand3.ExecuteNonQuery();
			}
		}
		catch (Exception)
		{
		}
	}

	private void y9NlM7M9jFD(SqliteConnection sqliteConnection_0)
	{
		List<SteelProfile> list = EaBlMoMuHcE();
		using SqliteTransaction sqliteTransaction = sqliteConnection_0.BeginTransaction();
		string commandText = "\r\n                    INSERT OR REPLACE INTO SteelProfiles \r\n                    (Name, Category, Standard, Height, Width, WebThickness, FlangeThickness, Radius, AreaCm2, WeightKgM, IsCustom, Gap)\r\n                    VALUES (@Name, @Category, @Standard, @Height, @Width, @WebThickness, @FlangeThickness, @Radius, @AreaCm2, @WeightKgM, @IsCustom, @Gap);";
		foreach (SteelProfile item in list)
		{
			using SqliteCommand sqliteCommand = new SqliteCommand(commandText, sqliteConnection_0, sqliteTransaction);
			sqliteCommand.Parameters.AddWithValue("@Name", item.Name);
			sqliteCommand.Parameters.AddWithValue("@Category", item.Category);
			sqliteCommand.Parameters.AddWithValue("@Standard", item.Standard);
			sqliteCommand.Parameters.AddWithValue("@Height", item.Height);
			sqliteCommand.Parameters.AddWithValue("@Width", item.Width);
			sqliteCommand.Parameters.AddWithValue("@WebThickness", item.WebThickness);
			sqliteCommand.Parameters.AddWithValue("@FlangeThickness", item.FlangeThickness);
			sqliteCommand.Parameters.AddWithValue("@Radius", item.Radius);
			sqliteCommand.Parameters.AddWithValue("@AreaCm2", item.AreaCm2);
			sqliteCommand.Parameters.AddWithValue("@WeightKgM", item.WeightKgM);
			sqliteCommand.Parameters.AddWithValue("@IsCustom", item.IsCustom ? 1 : 0);
			sqliteCommand.Parameters.AddWithValue("@Gap", item.Gap);
			sqliteCommand.ExecuteNonQuery();
		}
		sqliteTransaction.Commit();
	}

	private static IEnumerable<string> XMglMOGgyi7()
	{
		yield return "UPDATE OR REPLACE SteelProfiles SET Name = 'HỘP ' || SUBSTR(Name, 5) WHERE Name LIKE 'BOX %';";
		yield return "UPDATE OR REPLACE SteelProfiles SET Name = 'ỐNG D' || SUBSTR(Name, 7) WHERE Name LIKE 'PIPE D%';";
	}

	private static void ckwlMqfW49a(IDbConnection idbConnection_0)
	{
		try
		{
			bool flag = false;
			using (IDbCommand dbCommand = idbConnection_0.CreateCommand())
			{
				dbCommand.CommandText = "PRAGMA table_info(SteelProfiles);";
				using IDataReader dataReader = dbCommand.ExecuteReader();
				while (dataReader.Read())
				{
					if (string.Equals(dataReader.GetString(1), "Gap", StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				return;
			}
			using IDbCommand dbCommand2 = idbConnection_0.CreateCommand();
			dbCommand2.CommandText = "ALTER TABLE SteelProfiles ADD COLUMN Gap REAL DEFAULT 0;";
			dbCommand2.ExecuteNonQuery();
		}
		catch (Exception)
		{
		}
	}

	public void X21lMgjphMt()
	{
		SbSlMAV56x4.Clear();
		try
		{
			using SqliteConnection sqliteConnection = new SqliteConnection(ConnectionString);
			sqliteConnection.Open();
			using SqliteCommand sqliteCommand = new SqliteCommand("SELECT Name, Category, Standard, Height, Width, WebThickness, FlangeThickness, Radius, AreaCm2, WeightKgM, IsCustom, IFNULL(Gap, 0) FROM SteelProfiles ORDER BY Category, Name", sqliteConnection);
			using SqliteDataReader sqliteDataReader = sqliteCommand.ExecuteReader();
			while (sqliteDataReader.Read())
			{
				SbSlMAV56x4.Add(new SteelProfile
				{
					Name = sqliteDataReader.GetString(0),
					Category = (sqliteDataReader.IsDBNull(1) ? "" : sqliteDataReader.GetString(1)),
					Standard = (sqliteDataReader.IsDBNull(2) ? "" : sqliteDataReader.GetString(2)),
					Height = sqliteDataReader.GetDouble(3),
					Width = sqliteDataReader.GetDouble(4),
					WebThickness = sqliteDataReader.GetDouble(5),
					FlangeThickness = sqliteDataReader.GetDouble(6),
					Radius = sqliteDataReader.GetDouble(7),
					AreaCm2 = sqliteDataReader.GetDouble(8),
					WeightKgM = sqliteDataReader.GetDouble(9),
					IsCustom = (sqliteDataReader.GetInt32(10) == 1),
					Gap = sqliteDataReader.GetDouble(11)
				});
			}
		}
		catch (Exception)
		{
		}
	}

	public List<SteelProfile> zqBlMa6GcYO()
	{
		return new List<SteelProfile>(SbSlMAV56x4);
	}

	public List<SteelProfile> RxflMKHbwUH(string string_0)
	{
		return (from p in SbSlMAV56x4
			where string.Equals(p.Category, string_0, StringComparison.OrdinalIgnoreCase) || string_0 == "ALL"
			orderby p.Name
			select p).ToList();
	}

	public bool hm4lMEJJqLg(SteelProfile steelProfile_0, out string string_0)
	{
		string_0 = null;
		if (steelProfile_0 == null || string.IsNullOrWhiteSpace(steelProfile_0.Name))
		{
			string_0 = "Tên tiết diện đang để trống.";
			return false;
		}
		steelProfile_0.IsCustom = true;
		if (!(steelProfile_0.AreaCm2 > 0.0))
		{
			steelProfile_0.AreaCm2 = InIlM4gisUU(steelProfile_0);
		}
		if (!(steelProfile_0.WeightKgM > 0.0))
		{
			steelProfile_0.WeightKgM = steelProfile_0.AreaCm2 * 0.785;
		}
		try
		{
			using (SqliteConnection sqliteConnection = new SqliteConnection(ConnectionString))
			{
				sqliteConnection.Open();
				using SqliteCommand sqliteCommand = new SqliteCommand("\r\n                        INSERT OR REPLACE INTO SteelProfiles \r\n                        (Name, Category, Standard, Height, Width, WebThickness, FlangeThickness, Radius, AreaCm2, WeightKgM, IsCustom)\r\n                        VALUES (@Name, @Category, @Standard, @Height, @Width, @WebThickness, @FlangeThickness, @Radius, @AreaCm2, @WeightKgM, @IsCustom);", sqliteConnection);
				sqliteCommand.Parameters.AddWithValue("@Name", steelProfile_0.Name);
				sqliteCommand.Parameters.AddWithValue("@Category", steelProfile_0.Category ?? "");
				sqliteCommand.Parameters.AddWithValue("@Standard", steelProfile_0.Standard ?? "Custom Market");
				sqliteCommand.Parameters.AddWithValue("@Height", steelProfile_0.Height);
				sqliteCommand.Parameters.AddWithValue("@Width", steelProfile_0.Width);
				sqliteCommand.Parameters.AddWithValue("@WebThickness", steelProfile_0.WebThickness);
				sqliteCommand.Parameters.AddWithValue("@FlangeThickness", steelProfile_0.FlangeThickness);
				sqliteCommand.Parameters.AddWithValue("@Radius", steelProfile_0.Radius);
				sqliteCommand.Parameters.AddWithValue("@AreaCm2", steelProfile_0.AreaCm2);
				sqliteCommand.Parameters.AddWithValue("@WeightKgM", steelProfile_0.WeightKgM);
				sqliteCommand.Parameters.AddWithValue("@IsCustom", 1);
				sqliteCommand.Parameters.AddWithValue("@Gap", steelProfile_0.Gap);
				sqliteCommand.ExecuteNonQuery();
			}
			X21lMgjphMt();
			if (!SbSlMAV56x4.Any((SteelProfile p) => string.Equals(p.Name, steelProfile_0.Name, StringComparison.OrdinalIgnoreCase)))
			{
				string_0 = "Đã ghi nhưng không đọc lại được '" + steelProfile_0.Name + "' từ " + DatabasePath;
				return false;
			}
			return true;
		}
		catch (Exception ex)
		{
			string_0 = ex.GetType().Name + ": " + ex.Message;
			return false;
		}
	}

	private double InIlM4gisUU(SteelProfile steelProfile_0)
	{
		double num = steelProfile_0.Height / 10.0;
		double num2 = steelProfile_0.Width / 10.0;
		double num3 = steelProfile_0.WebThickness / 10.0;
		double num4 = steelProfile_0.FlangeThickness / 10.0;
		string text = steelProfile_0.Category.ToUpper();
		if (text != null)
		{
			switch (text.Length)
			{
			case 7:
				if (text == "L_ANGLE")
				{
					return num3 * (num2 + num - num3);
				}
				break;
			case 15:
				if (text == "LL_DOUBLE_ANGLE")
				{
					return 2.0 * num3 * (num2 + num - num3);
				}
				break;
			case 6:
			{
				char c = text[0];
				if (c != 'H')
				{
					if (c != 'I' || !(text == "I_BEAM"))
					{
						break;
					}
				}
				else if (!(text == "H_BEAM"))
				{
					break;
				}
				goto IL_0073;
			}
			case 10:
				if (text == "PIPE_ROUND")
				{
					double num5 = num / 2.0;
					double num6 = Math.Max(0.0, num5 - num3);
					return Math.PI * (num5 * num5 - num6 * num6);
				}
				break;
			case 9:
				if (!(text == "C_CHANNEL"))
				{
					break;
				}
				goto IL_0073;
			case 8:
				{
					if (text == "BOX_RECT")
					{
						return 2.0 * (num * num4 + num2 * num3) - 4.0 * num3 * num4;
					}
					break;
				}
				IL_0073:
				return 2.0 * num2 * num4 + (num - 2.0 * num4) * num3;
			}
		}
		return num2 * num;
	}

	private List<SteelProfile> EaBlMoMuHcE()
	{
		return new List<SteelProfile>
		{
			new SteelProfile
			{
				Name = "H100x100x6x8",
				Category = "H_BEAM",
				Standard = "TCVN 7571 / JIS G3192",
				Height = 100.0,
				Width = 100.0,
				WebThickness = 6.0,
				FlangeThickness = 8.0,
				Radius = 8.0,
				AreaCm2 = 21.9,
				WeightKgM = 17.2
			},
			new SteelProfile
			{
				Name = "H125x125x6.5x9",
				Category = "H_BEAM",
				Standard = "TCVN 7571 / JIS G3192",
				Height = 125.0,
				Width = 125.0,
				WebThickness = 6.5,
				FlangeThickness = 9.0,
				Radius = 8.0,
				AreaCm2 = 30.3,
				WeightKgM = 23.8
			},
			new SteelProfile
			{
				Name = "H150x150x7x10",
				Category = "H_BEAM",
				Standard = "TCVN 7571 / JIS G3192",
				Height = 150.0,
				Width = 150.0,
				WebThickness = 7.0,
				FlangeThickness = 10.0,
				Radius = 8.0,
				AreaCm2 = 40.1,
				WeightKgM = 31.5
			},
			new SteelProfile
			{
				Name = "H200x200x8x12",
				Category = "H_BEAM",
				Standard = "TCVN 7571 / JIS G3192",
				Height = 200.0,
				Width = 200.0,
				WebThickness = 8.0,
				FlangeThickness = 12.0,
				Radius = 13.0,
				AreaCm2 = 63.5,
				WeightKgM = 49.9
			},
			new SteelProfile
			{
				Name = "H250x250x9x14",
				Category = "H_BEAM",
				Standard = "TCVN 7571 / JIS G3192",
				Height = 250.0,
				Width = 250.0,
				WebThickness = 9.0,
				FlangeThickness = 14.0,
				Radius = 13.0,
				AreaCm2 = 92.2,
				WeightKgM = 72.4
			},
			new SteelProfile
			{
				Name = "I100x55x4.5x7.5",
				Category = "I_BEAM",
				Standard = "TCVN 7571 / JIS G3192",
				Height = 100.0,
				Width = 55.0,
				WebThickness = 4.5,
				FlangeThickness = 7.5,
				Radius = 6.5,
				AreaCm2 = 12.1,
				WeightKgM = 9.5
			},
			new SteelProfile
			{
				Name = "I150x75x5x7",
				Category = "I_BEAM",
				Standard = "TCVN 7571 / JIS G3192",
				Height = 150.0,
				Width = 75.0,
				WebThickness = 5.0,
				FlangeThickness = 7.0,
				Radius = 8.0,
				AreaCm2 = 17.9,
				WeightKgM = 14.0
			},
			new SteelProfile
			{
				Name = "I200x100x5.5x8",
				Category = "I_BEAM",
				Standard = "TCVN 7571 / JIS G3192",
				Height = 200.0,
				Width = 100.0,
				WebThickness = 5.5,
				FlangeThickness = 8.0,
				Radius = 9.0,
				AreaCm2 = 27.2,
				WeightKgM = 21.3
			},
			new SteelProfile
			{
				Name = "C100x46x4.5",
				Category = "C_CHANNEL",
				Standard = "TCVN 7571-16",
				Height = 100.0,
				Width = 46.0,
				WebThickness = 4.5,
				FlangeThickness = 7.0,
				Radius = 7.0,
				AreaCm2 = 11.9,
				WeightKgM = 9.36
			},
			new SteelProfile
			{
				Name = "C150x65x6.0",
				Category = "C_CHANNEL",
				Standard = "TCVN 7571-16",
				Height = 150.0,
				Width = 65.0,
				WebThickness = 6.0,
				FlangeThickness = 9.0,
				Radius = 9.0,
				AreaCm2 = 23.7,
				WeightKgM = 18.6
			},
			new SteelProfile
			{
				Name = "C200x73x7.0",
				Category = "C_CHANNEL",
				Standard = "TCVN 7571-16",
				Height = 200.0,
				Width = 73.0,
				WebThickness = 7.0,
				FlangeThickness = 11.0,
				Radius = 11.0,
				AreaCm2 = 31.9,
				WeightKgM = 25.1
			},
			new SteelProfile
			{
				Name = "L50x50x4",
				Category = "L_ANGLE",
				Standard = "TCVN 7571-2",
				Height = 50.0,
				Width = 50.0,
				WebThickness = 4.0,
				FlangeThickness = 4.0,
				Radius = 5.5,
				AreaCm2 = 3.89,
				WeightKgM = 3.06
			},
			new SteelProfile
			{
				Name = "L60x60x5",
				Category = "L_ANGLE",
				Standard = "TCVN 7571-2",
				Height = 60.0,
				Width = 60.0,
				WebThickness = 5.0,
				FlangeThickness = 5.0,
				Radius = 6.5,
				AreaCm2 = 5.8,
				WeightKgM = 4.55
			},
			new SteelProfile
			{
				Name = "L75x75x6",
				Category = "L_ANGLE",
				Standard = "TCVN 7571-2",
				Height = 75.0,
				Width = 75.0,
				WebThickness = 6.0,
				FlangeThickness = 6.0,
				Radius = 8.0,
				AreaCm2 = 8.73,
				WeightKgM = 6.85
			},
			new SteelProfile
			{
				Name = "L90x90x7",
				Category = "L_ANGLE",
				Standard = "TCVN 7571-2",
				Height = 90.0,
				Width = 90.0,
				WebThickness = 7.0,
				FlangeThickness = 7.0,
				Radius = 9.0,
				AreaCm2 = 12.2,
				WeightKgM = 9.59
			},
			new SteelProfile
			{
				Name = "L100x100x8",
				Category = "L_ANGLE",
				Standard = "TCVN 7571-2",
				Height = 100.0,
				Width = 100.0,
				WebThickness = 8.0,
				FlangeThickness = 8.0,
				Radius = 10.0,
				AreaCm2 = 15.4,
				WeightKgM = 12.1
			},
			new SteelProfile
			{
				Name = "2L50x50x4-h8",
				Category = "LL_DOUBLE_ANGLE",
				Standard = "TCVN 7571-2",
				Height = 50.0,
				Width = 50.0,
				WebThickness = 4.0,
				Gap = 8.0,
				Radius = 5.5,
				AreaCm2 = 7.78,
				WeightKgM = 6.12
			},
			new SteelProfile
			{
				Name = "2L60x60x5-h8",
				Category = "LL_DOUBLE_ANGLE",
				Standard = "TCVN 7571-2",
				Height = 60.0,
				Width = 60.0,
				WebThickness = 5.0,
				Gap = 8.0,
				Radius = 6.5,
				AreaCm2 = 11.6,
				WeightKgM = 9.1
			},
			new SteelProfile
			{
				Name = "2L75x75x6-h10",
				Category = "LL_DOUBLE_ANGLE",
				Standard = "TCVN 7571-2",
				Height = 75.0,
				Width = 75.0,
				WebThickness = 6.0,
				Gap = 10.0,
				Radius = 8.0,
				AreaCm2 = 17.46,
				WeightKgM = 13.7
			},
			new SteelProfile
			{
				Name = "2L100x100x8-h10",
				Category = "LL_DOUBLE_ANGLE",
				Standard = "TCVN 7571-2",
				Height = 100.0,
				Width = 100.0,
				WebThickness = 8.0,
				Gap = 10.0,
				Radius = 10.0,
				AreaCm2 = 30.8,
				WeightKgM = 24.2
			},
			new SteelProfile
			{
				Name = "HỘP 40x40x1.4",
				Category = "BOX_RECT",
				Standard = "Thuc Te VN",
				Height = 40.0,
				Width = 40.0,
				WebThickness = 1.4,
				FlangeThickness = 1.4,
				Radius = 2.0,
				AreaCm2 = 2.08,
				WeightKgM = 1.63
			},
			new SteelProfile
			{
				Name = "HỘP 50x50x1.8",
				Category = "BOX_RECT",
				Standard = "Thuc Te VN",
				Height = 50.0,
				Width = 50.0,
				WebThickness = 1.8,
				FlangeThickness = 1.8,
				Radius = 2.5,
				AreaCm2 = 3.39,
				WeightKgM = 2.66
			},
			new SteelProfile
			{
				Name = "HỘP 50x50x3.2",
				Category = "BOX_RECT",
				Standard = "Thuc Te VN",
				Height = 50.0,
				Width = 50.0,
				WebThickness = 3.2,
				FlangeThickness = 3.2,
				Radius = 4.5,
				AreaCm2 = 5.76,
				WeightKgM = 4.52
			},
			new SteelProfile
			{
				Name = "HỘP 90x90x3.2",
				Category = "BOX_RECT",
				Standard = "Thuc Te VN",
				Height = 90.0,
				Width = 90.0,
				WebThickness = 3.2,
				FlangeThickness = 3.2,
				Radius = 5.0,
				AreaCm2 = 10.88,
				WeightKgM = 8.54
			},
			new SteelProfile
			{
				Name = "HỘP 100x100x3.2",
				Category = "BOX_RECT",
				Standard = "Thuc Te VN",
				Height = 100.0,
				Width = 100.0,
				WebThickness = 3.2,
				FlangeThickness = 3.2,
				Radius = 5.0,
				AreaCm2 = 12.16,
				WeightKgM = 9.55
			},
			new SteelProfile
			{
				Name = "HỘP 100x100x4.0",
				Category = "BOX_RECT",
				Standard = "Thuc Te VN",
				Height = 100.0,
				Width = 100.0,
				WebThickness = 4.0,
				FlangeThickness = 4.0,
				Radius = 6.0,
				AreaCm2 = 15.0,
				WeightKgM = 11.78
			},
			new SteelProfile
			{
				Name = "HỘP 150x150x4.0",
				Category = "BOX_RECT",
				Standard = "Thuc Te VN",
				Height = 150.0,
				Width = 150.0,
				WebThickness = 4.0,
				FlangeThickness = 4.0,
				Radius = 6.0,
				AreaCm2 = 23.0,
				WeightKgM = 18.06
			},
			new SteelProfile
			{
				Name = "HỘP 50x100x2.5",
				Category = "BOX_RECT",
				Standard = "Thuc Te VN",
				Height = 100.0,
				Width = 50.0,
				WebThickness = 2.5,
				FlangeThickness = 2.5,
				Radius = 4.0,
				AreaCm2 = 7.12,
				WeightKgM = 5.59
			},
			new SteelProfile
			{
				Name = "HỘP 100x200x4.0",
				Category = "BOX_RECT",
				Standard = "Thuc Te VN",
				Height = 200.0,
				Width = 100.0,
				WebThickness = 4.0,
				FlangeThickness = 4.0,
				Radius = 6.0,
				AreaCm2 = 23.0,
				WeightKgM = 18.06
			},
			new SteelProfile
			{
				Name = "ỐNG D60.3x2.5",
				Category = "PIPE_ROUND",
				Standard = "Thuc Te VN",
				Height = 60.3,
				Width = 60.3,
				WebThickness = 2.5,
				FlangeThickness = 2.5,
				Radius = 0.0,
				AreaCm2 = 4.54,
				WeightKgM = 3.56
			},
			new SteelProfile
			{
				Name = "ỐNG D76.1x3.2",
				Category = "PIPE_ROUND",
				Standard = "Thuc Te VN",
				Height = 76.1,
				Width = 76.1,
				WebThickness = 3.2,
				FlangeThickness = 3.2,
				Radius = 0.0,
				AreaCm2 = 7.33,
				WeightKgM = 5.76
			},
			new SteelProfile
			{
				Name = "ỐNG D88.9x3.2",
				Category = "PIPE_ROUND",
				Standard = "Thuc Te VN",
				Height = 88.9,
				Width = 88.9,
				WebThickness = 3.2,
				FlangeThickness = 3.2,
				Radius = 0.0,
				AreaCm2 = 8.62,
				WeightKgM = 6.76
			},
			new SteelProfile
			{
				Name = "ỐNG D114.3x4.5",
				Category = "PIPE_ROUND",
				Standard = "Thuc Te VN",
				Height = 114.3,
				Width = 114.3,
				WebThickness = 4.5,
				FlangeThickness = 4.5,
				Radius = 0.0,
				AreaCm2 = 15.5,
				WeightKgM = 12.18
			},
			new SteelProfile
			{
				Name = "ỐNG D168.3x5.0",
				Category = "PIPE_ROUND",
				Standard = "Thuc Te VN",
				Height = 168.3,
				Width = 168.3,
				WebThickness = 5.0,
				FlangeThickness = 5.0,
				Radius = 0.0,
				AreaCm2 = 25.6,
				WeightKgM = 20.14
			}
		};
	}

	internal static bool Fw5065QvM6jKIistjOOe()
	{
		return eoAW5DQvl1VDx0cEJUEf == null;
	}
}

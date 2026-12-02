using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal static class MongBangProfileDatabase
{
	private static readonly byte[] YlNxiz5UOVA;

	internal static object YyajHX6Cm98nmqotEaMt;

	public static IDbConnection nWBxioe7FKp(string string_0, bool bool_0 = true)
	{
		string directoryName = Path.GetDirectoryName(string_0);
		if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		SqliteConnection sqliteConnection = new SqliteConnection(new SqliteConnectionStringBuilder
		{
			DataSource = string_0,
			Mode = ((!bool_0) ? SqliteOpenMode.ReadWrite : SqliteOpenMode.ReadWriteCreate)
		}.ConnectionString);
		sqliteConnection.Open();
		using SqliteCommand sqliteCommand = sqliteConnection.CreateCommand();
		sqliteCommand.CommandText = "PRAGMA journal_mode = WAL; PRAGMA synchronous = NORMAL; PRAGMA foreign_keys = ON;";
		sqliteCommand.ExecuteNonQuery();
		return sqliteConnection;
	}

	public static bool OUOxikjiKav(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0) && File.Exists(string_0))
		{
			try
			{
				using FileStream fileStream = new FileStream(string_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				if (fileStream.Length < 16L)
				{
					return false;
				}
				byte[] array = new byte[16];
				fileStream.Read(array, 0, 16);
				int num = 0;
				while (true)
				{
					if (num >= YlNxiz5UOVA.Length)
					{
						return true;
					}
					if (array[num] != YlNxiz5UOVA[num])
					{
						break;
					}
					num++;
				}
				return false;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public static void wchxiASM5Ze(IDbConnection idbConnection_0)
	{
		using IDbCommand dbCommand = idbConnection_0.CreateCommand();
		dbCommand.CommandText = "\r\n                    CREATE TABLE IF NOT EXISTS tbl_StripFooting_Meta (\r\n                        Key TEXT PRIMARY KEY,\r\n                        Value TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_StripFooting_TempFootings (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        GridName TEXT,\r\n                        SegmentIndex INTEGER,\r\n                        CenterX REAL,\r\n                        CenterY REAL,\r\n                        StartX REAL,\r\n                        StartY REAL,\r\n                        EndX REAL,\r\n                        EndY REAL,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_StripFooting_JointPads (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        CenterX REAL,\r\n                        CenterY REAL,\r\n                        WidthX REAL,\r\n                        WidthY REAL,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_StripFooting_CapDesignResults (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        StripName TEXT,\r\n                        Story TEXT,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_StripFooting_GradeBeamResults (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        BeamName TEXT,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_StripFooting_StripForces (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        StripName TEXT,\r\n                        ComboName TEXT,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_StripFooting_BeamForces (\r\n                        Id INTEGER PRIMARY KEY AUTOINCREMENT,\r\n                        BeamName TEXT,\r\n                        ComboName TEXT,\r\n                        DataJson TEXT\r\n                    );\r\n\r\n                    CREATE TABLE IF NOT EXISTS tbl_StripFooting_Geometry (\r\n                        Key TEXT PRIMARY KEY,\r\n                        DataJson TEXT\r\n                    );\r\n                ";
		dbCommand.ExecuteNonQuery();
	}

	private static void k6MxiFOVP6v(IDbCommand idbCommand_0, string string_0, object object_1)
	{
		IDbDataParameter dbDataParameter = idbCommand_0.CreateParameter();
		dbDataParameter.ParameterName = string_0;
		dbDataParameter.Value = object_1 ?? DBNull.Value;
		idbCommand_0.Parameters.Add(dbDataParameter);
	}

	public static void jOpxiYqFOhs(string string_0, MongBangProjectState mongBangProjectState_0)
	{
		if (mongBangProjectState_0 != null)
		{
			using (IDbConnection dbConnection = nWBxioe7FKp(string_0))
			{
				wchxiASM5Ze(dbConnection);
				using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
				using (IDbCommand dbCommand = dbConnection.CreateCommand())
				{
					dbCommand.Transaction = dbTransaction;
					dbCommand.CommandText = "\r\n                            DELETE FROM tbl_StripFooting_Meta;\r\n                            DELETE FROM tbl_StripFooting_TempFootings;\r\n                            DELETE FROM tbl_StripFooting_JointPads;\r\n                            DELETE FROM tbl_StripFooting_CapDesignResults;\r\n                            DELETE FROM tbl_StripFooting_GradeBeamResults;\r\n                            DELETE FROM tbl_StripFooting_StripForces;\r\n                            DELETE FROM tbl_StripFooting_BeamForces;\r\n                            DELETE FROM tbl_StripFooting_Geometry;\r\n                        ";
					dbCommand.ExecuteNonQuery();
				}
				IDbCommand pv7bU5kaOWB = dbConnection.CreateCommand();
				try
				{
					pv7bU5kaOWB.Transaction = dbTransaction;
					pv7bU5kaOWB.CommandText = "INSERT INTO tbl_StripFooting_Meta (Key, Value) VALUES (@k, @v);";
					LJNxipREl6r("Version", "1.0");
					LJNxipREl6r("SavedAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
					LJNxipREl6r("Profile", JsonConvert.SerializeObject(mongBangProjectState_0.Profile));
					LJNxipREl6r("CapCoverTop", mongBangProjectState_0.CapCoverTop);
					LJNxipREl6r("CapCoverBot", mongBangProjectState_0.CapCoverBot);
					LJNxipREl6r("CapSafetyFactorTop", mongBangProjectState_0.CapSafetyFactorTop);
					LJNxipREl6r("CapSafetyFactorBot", mongBangProjectState_0.CapSafetyFactorBot);
					LJNxipREl6r("SelectedCapConcreteGrade", mongBangProjectState_0.SelectedCapConcreteGrade);
					LJNxipREl6r("SelectedCapRebarGrade", mongBangProjectState_0.SelectedCapRebarGrade);
					LJNxipREl6r("AllowedRebarDiameters", JsonConvert.SerializeObject(mongBangProjectState_0.AllowedRebarDiameters));
					LJNxipREl6r("SelectedSlabUlsCombo", mongBangProjectState_0.SelectedSlabUlsCombo);
					LJNxipREl6r("AvailableSlabUlsCombos", JsonConvert.SerializeObject(mongBangProjectState_0.AvailableSlabUlsCombos));
					LJNxipREl6r("SelectedBeamMat", mongBangProjectState_0.SelectedBeamMat);
					LJNxipREl6r("SelectedBeamLongRebarGrade", mongBangProjectState_0.SelectedBeamLongRebarGrade);
					LJNxipREl6r("SelectedBeamStirrupRebarGrade", mongBangProjectState_0.SelectedBeamStirrupRebarGrade);
					LJNxipREl6r("GradeBeamCover", mongBangProjectState_0.GradeBeamCover);
					LJNxipREl6r("BeamSafetyFactor", mongBangProjectState_0.BeamSafetyFactor);
					LJNxipREl6r("SelectedBeamUlsCombo", mongBangProjectState_0.SelectedBeamUlsCombo);
					LJNxipREl6r("SelectedBeamSlsCombo", mongBangProjectState_0.SelectedBeamSlsCombo);
					LJNxipREl6r("SelectedBeamSlsLongCombo", mongBangProjectState_0.SelectedBeamSlsLongCombo);
					LJNxipREl6r("AutoCheckCrack", mongBangProjectState_0.AutoCheckCrack);
					LJNxipREl6r("SelectedKsMethodIndex", mongBangProjectState_0.SelectedKsMethodIndex);
					LJNxipREl6r("BearingCapacityRtc", mongBangProjectState_0.BearingCapacityRtc);
					LJNxipREl6r("ExpectedSettlementS", mongBangProjectState_0.ExpectedSettlementS);
					LJNxipREl6r("BowlesSafetyFactor", mongBangProjectState_0.BowlesSafetyFactor);
					LJNxipREl6r("KsSubgrade", mongBangProjectState_0.KsSubgrade);
					LJNxipREl6r("ShouldReleaseBase", mongBangProjectState_0.ShouldReleaseBase);
					LJNxipREl6r("ExportZOffset", mongBangProjectState_0.ExportZOffset);
					LJNxipREl6r("SoilBearingCapacity", mongBangProjectState_0.SoilBearingCapacity);
					LJNxipREl6r("ShowGrid", mongBangProjectState_0.ShowGrid);
					LJNxipREl6r("ShowColumns", mongBangProjectState_0.ShowColumns);
					LJNxipREl6r("ShowBeams", mongBangProjectState_0.ShowBeams);
					LJNxipREl6r("ShowSlabs", mongBangProjectState_0.ShowSlabs);
					LJNxipREl6r("ShowFootingSlab", mongBangProjectState_0.ShowFootingSlab);
					LJNxipREl6r("ShowFootingBeam", mongBangProjectState_0.ShowFootingBeam);
					LJNxipREl6r("ShowBeamRebar", mongBangProjectState_0.ShowBeamRebar);
					LJNxipREl6r("ShowBeamRebarLong", mongBangProjectState_0.ShowBeamRebarLong);
					LJNxipREl6r("ShowBeamRebarStir", mongBangProjectState_0.ShowBeamRebarStir);
					LJNxipREl6r("ShowCapRebarTop", mongBangProjectState_0.ShowCapRebarTop);
					LJNxipREl6r("ShowCapRebarBot", mongBangProjectState_0.ShowCapRebarBot);
					LJNxipREl6r("ShowBeamLabels", mongBangProjectState_0.ShowBeamLabels);
					LJNxipREl6r("ShowBeamSections", mongBangProjectState_0.ShowBeamSections);
					LJNxipREl6r("ShowRefColumns", mongBangProjectState_0.ShowRefColumns);
					LJNxipREl6r("ShowColumnForceP", mongBangProjectState_0.ShowColumnForceP);
					LJNxipREl6r("ShowRequiredArea", mongBangProjectState_0.ShowRequiredArea);
					LJNxipREl6r("TargetSoftware", mongBangProjectState_0.TargetSoftware);
					LJNxipREl6r("ConnectedEtabsFile", mongBangProjectState_0.ConnectedEtabsFile);
					LJNxipREl6r("SelectedStory", mongBangProjectState_0.SelectedStory);
					LJNxipREl6r("SelectedExportStory", mongBangProjectState_0.SelectedExportStory);
					LJNxipREl6r("SelectedMaterial", mongBangProjectState_0.SelectedMaterial);
					LJNxipREl6r("Stories", JsonConvert.SerializeObject(mongBangProjectState_0.Stories));
					LJNxipREl6r("Materials", JsonConvert.SerializeObject(mongBangProjectState_0.Materials));
					LJNxipREl6r("ReactionCombos", JsonConvert.SerializeObject(mongBangProjectState_0.ReactionCombos));
					LJNxipREl6r("SelectedReactionCombo", mongBangProjectState_0.SelectedReactionCombo);
				}
				finally
				{
					if (pv7bU5kaOWB != null)
					{
						pv7bU5kaOWB.Dispose();
					}
				}
				if (mongBangProjectState_0.TempFootings != null && mongBangProjectState_0.TempFootings.Count > 0)
				{
					using IDbCommand dbCommand2 = dbConnection.CreateCommand();
					dbCommand2.Transaction = dbTransaction;
					dbCommand2.CommandText = "\r\n                                INSERT INTO tbl_StripFooting_TempFootings \r\n                                (GridName, SegmentIndex, CenterX, CenterY, StartX, StartY, EndX, EndY, DataJson)\r\n                                VALUES (@g, @s, @cx, @cy, @sx, @sy, @ex, @ey, @json);\r\n                            ";
					foreach (StripFootingOnCanvas tempFooting in mongBangProjectState_0.TempFootings)
					{
						dbCommand2.Parameters.Clear();
						k6MxiFOVP6v(dbCommand2, "@g", tempFooting.GridName);
						k6MxiFOVP6v(dbCommand2, "@s", tempFooting.SegmentIndex);
						k6MxiFOVP6v(dbCommand2, "@cx", tempFooting.CenterX);
						k6MxiFOVP6v(dbCommand2, "@cy", tempFooting.CenterY);
						k6MxiFOVP6v(dbCommand2, "@sx", tempFooting.StartX);
						k6MxiFOVP6v(dbCommand2, "@sy", tempFooting.StartY);
						k6MxiFOVP6v(dbCommand2, "@ex", tempFooting.EndX);
						k6MxiFOVP6v(dbCommand2, "@ey", tempFooting.EndY);
						k6MxiFOVP6v(dbCommand2, "@json", JsonConvert.SerializeObject(tempFooting));
						dbCommand2.ExecuteNonQuery();
					}
				}
				if (mongBangProjectState_0.JointPads != null && mongBangProjectState_0.JointPads.Count > 0)
				{
					using IDbCommand dbCommand3 = dbConnection.CreateCommand();
					dbCommand3.Transaction = dbTransaction;
					dbCommand3.CommandText = "\r\n                                INSERT INTO tbl_StripFooting_JointPads (CenterX, CenterY, WidthX, WidthY, DataJson)\r\n                                VALUES (@cx, @cy, @wx, @wy, @json);\r\n                            ";
					foreach (JointPad jointPad in mongBangProjectState_0.JointPads)
					{
						dbCommand3.Parameters.Clear();
						k6MxiFOVP6v(dbCommand3, "@cx", jointPad.CenterX);
						k6MxiFOVP6v(dbCommand3, "@cy", jointPad.CenterY);
						k6MxiFOVP6v(dbCommand3, "@wx", jointPad.WidthX);
						k6MxiFOVP6v(dbCommand3, "@wy", jointPad.WidthY);
						k6MxiFOVP6v(dbCommand3, "@json", JsonConvert.SerializeObject(jointPad));
						dbCommand3.ExecuteNonQuery();
					}
				}
				if (mongBangProjectState_0.CapStripDesignResults != null && mongBangProjectState_0.CapStripDesignResults.Count > 0)
				{
					using IDbCommand dbCommand4 = dbConnection.CreateCommand();
					dbCommand4.Transaction = dbTransaction;
					dbCommand4.CommandText = "\r\n                                INSERT INTO tbl_StripFooting_CapDesignResults (StripName, Story, DataJson)\r\n                                VALUES (@strip, @story, @json);\r\n                            ";
					using List<SlabDesignResult>.Enumerator enumerator3 = mongBangProjectState_0.CapStripDesignResults.GetEnumerator();
					object obj2;
					SlabDesignResult current3;
					for (; enumerator3.MoveNext(); k6MxiFOVP6v(dbCommand4, "@story", obj2), k6MxiFOVP6v(dbCommand4, "@json", JsonConvert.SerializeObject(current3)), dbCommand4.ExecuteNonQuery())
					{
						current3 = enumerator3.Current;
						dbCommand4.Parameters.Clear();
						EtabsForceResult stripData = current3.StripData;
						object obj;
						if (stripData == null)
						{
							obj = null;
						}
						else
						{
							obj = stripData.StripName;
							if (obj != null)
							{
								goto IL_078f;
							}
						}
						obj = current3.Location ?? "";
						goto IL_078f;
						IL_078f:
						k6MxiFOVP6v(dbCommand4, "@strip", obj);
						EtabsForceResult stripData2 = current3.StripData;
						if (stripData2 == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = stripData2.Story;
							if (obj2 != null)
							{
								continue;
							}
						}
						obj2 = "";
					}
				}
				if (mongBangProjectState_0.GradeBeamDesignResults != null && mongBangProjectState_0.GradeBeamDesignResults.Count > 0)
				{
					using IDbCommand dbCommand5 = dbConnection.CreateCommand();
					dbCommand5.Transaction = dbTransaction;
					dbCommand5.CommandText = "\r\n                                INSERT INTO tbl_StripFooting_GradeBeamResults (BeamName, DataJson)\r\n                                VALUES (@b, @json);\r\n                            ";
					foreach (GradeBeamBatchItem gradeBeamDesignResult in mongBangProjectState_0.GradeBeamDesignResults)
					{
						dbCommand5.Parameters.Clear();
						k6MxiFOVP6v(dbCommand5, "@b", gradeBeamDesignResult.EtabsName ?? gradeBeamDesignResult.Id ?? "");
						k6MxiFOVP6v(dbCommand5, "@json", JsonConvert.SerializeObject(gradeBeamDesignResult));
						dbCommand5.ExecuteNonQuery();
					}
				}
				if (mongBangProjectState_0.EtabsStripForces != null && mongBangProjectState_0.EtabsStripForces.Count > 0)
				{
					using IDbCommand dbCommand6 = dbConnection.CreateCommand();
					dbCommand6.Transaction = dbTransaction;
					dbCommand6.CommandText = "\r\n                                INSERT INTO tbl_StripFooting_StripForces (StripName, ComboName, DataJson)\r\n                                VALUES (@s, @c, @json);\r\n                            ";
					foreach (EtabsForceResult etabsStripForce in mongBangProjectState_0.EtabsStripForces)
					{
						dbCommand6.Parameters.Clear();
						k6MxiFOVP6v(dbCommand6, "@s", etabsStripForce.StripName);
						k6MxiFOVP6v(dbCommand6, "@c", etabsStripForce.ComboName);
						k6MxiFOVP6v(dbCommand6, "@json", JsonConvert.SerializeObject(etabsStripForce));
						dbCommand6.ExecuteNonQuery();
					}
				}
				if (mongBangProjectState_0.EtabsBeamForces != null && mongBangProjectState_0.EtabsBeamForces.Count > 0)
				{
					using IDbCommand dbCommand7 = dbConnection.CreateCommand();
					dbCommand7.Transaction = dbTransaction;
					dbCommand7.CommandText = "\r\n                                INSERT INTO tbl_StripFooting_BeamForces (BeamName, ComboName, DataJson)\r\n                                VALUES (@b, @c, @json);\r\n                            ";
					foreach (EtabsBeamForceItem etabsBeamForce in mongBangProjectState_0.EtabsBeamForces)
					{
						dbCommand7.Parameters.Clear();
						k6MxiFOVP6v(dbCommand7, "@b", etabsBeamForce.BeamElement);
						k6MxiFOVP6v(dbCommand7, "@c", etabsBeamForce.LoadCaseCombo ?? "");
						k6MxiFOVP6v(dbCommand7, "@json", JsonConvert.SerializeObject(etabsBeamForce));
						dbCommand7.ExecuteNonQuery();
					}
				}
				IDbCommand l54bUu5EcZa = dbConnection.CreateCommand();
				try
				{
					l54bUu5EcZa.Transaction = dbTransaction;
					l54bUu5EcZa.CommandText = "INSERT INTO tbl_StripFooting_Geometry (Key, DataJson) VALUES (@k, @json);";
					U91xit4wK8X("GridLinesX", mongBangProjectState_0.GridLinesXJson);
					U91xit4wK8X("GridLinesY", mongBangProjectState_0.GridLinesYJson);
					U91xit4wK8X("Columns", mongBangProjectState_0.ColumnsJson);
					U91xit4wK8X("Beams", mongBangProjectState_0.BeamsJson);
					U91xit4wK8X("Slabs", mongBangProjectState_0.SlabsJson);
					U91xit4wK8X("RefColumns", mongBangProjectState_0.RefColumnsJson);
					U91xit4wK8X("BaseReactions", mongBangProjectState_0.BaseReactionsJson);
				}
				finally
				{
					if (l54bUu5EcZa != null)
					{
						l54bUu5EcZa.Dispose();
					}
				}
				dbTransaction.Commit();
				return;
				void LJNxipREl6r(object object_1, object object_2)
				{
					pv7bU5kaOWB.Parameters.Clear();
					k6MxiFOVP6v(pv7bU5kaOWB, "@k", object_1);
					k6MxiFOVP6v(pv7bU5kaOWB, "@v", (object_2 != null) ? object_2.ToString() : "");
					pv7bU5kaOWB.ExecuteNonQuery();
				}
				void U91xit4wK8X(object object_1, string text)
				{
					if (!string.IsNullOrEmpty(text))
					{
						l54bUu5EcZa.Parameters.Clear();
						k6MxiFOVP6v(l54bUu5EcZa, "@k", object_1);
						k6MxiFOVP6v(l54bUu5EcZa, "@json", text);
						l54bUu5EcZa.ExecuteNonQuery();
					}
				}
			}
		}
		throw new ArgumentNullException("data");
	}

	public static MongBangProjectState K2YxidbQcIf(string string_0)
	{
		if (!File.Exists(string_0))
		{
			throw new FileNotFoundException("Khong tim thay file:", string_0);
		}
		MongBangProjectState mongBangProjectState = new MongBangProjectState();
		using IDbConnection dbConnection = nWBxioe7FKp(string_0, bool_0: false);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		using (IDbCommand dbCommand = dbConnection.CreateCommand())
		{
			dbCommand.CommandText = "SELECT Key, Value FROM tbl_StripFooting_Meta;";
			using IDataReader dataReader = dbCommand.ExecuteReader();
			while (dataReader.Read())
			{
				string key = (dataReader.IsDBNull(0) ? "" : dataReader.GetString(0));
				string value = ((!dataReader.IsDBNull(1)) ? dataReader.GetString(1) : "");
				dictionary[key] = value;
			}
		}
		if (dictionary.TryGetValue("Profile", out var value2) && !string.IsNullOrEmpty(value2))
		{
			try
			{
				mongBangProjectState.Profile = JsonConvert.DeserializeObject<ContinuousFootingProfile>(value2) ?? new ContinuousFootingProfile();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("CapCoverTop", out var value3) && double.TryParse(value3, out var result))
		{
			mongBangProjectState.CapCoverTop = result;
		}
		if (dictionary.TryGetValue("CapCoverBot", out var value4) && double.TryParse(value4, out var result2))
		{
			mongBangProjectState.CapCoverBot = result2;
		}
		if (dictionary.TryGetValue("CapSafetyFactorTop", out var value5) && double.TryParse(value5, out var result3))
		{
			mongBangProjectState.CapSafetyFactorTop = result3;
		}
		if (dictionary.TryGetValue("CapSafetyFactorBot", out var value6) && double.TryParse(value6, out var result4))
		{
			mongBangProjectState.CapSafetyFactorBot = result4;
		}
		if (dictionary.TryGetValue("SelectedCapConcreteGrade", out var value7))
		{
			mongBangProjectState.SelectedCapConcreteGrade = value7;
		}
		if (dictionary.TryGetValue("SelectedCapRebarGrade", out var value8))
		{
			mongBangProjectState.SelectedCapRebarGrade = value8;
		}
		if (dictionary.TryGetValue("AllowedRebarDiameters", out var value9) && !string.IsNullOrEmpty(value9))
		{
			try
			{
				mongBangProjectState.AllowedRebarDiameters = JsonConvert.DeserializeObject<List<CheckableItem>>(value9) ?? new List<CheckableItem>();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("SelectedSlabUlsCombo", out var value10))
		{
			mongBangProjectState.SelectedSlabUlsCombo = value10;
		}
		if (dictionary.TryGetValue("AvailableSlabUlsCombos", out var value11) && !string.IsNullOrEmpty(value11))
		{
			try
			{
				mongBangProjectState.AvailableSlabUlsCombos = JsonConvert.DeserializeObject<List<SlabComboSelectionItem>>(value11) ?? new List<SlabComboSelectionItem>();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("SelectedBeamMat", out var value12))
		{
			mongBangProjectState.SelectedBeamMat = value12;
		}
		if (dictionary.TryGetValue("SelectedBeamLongRebarGrade", out var value13))
		{
			mongBangProjectState.SelectedBeamLongRebarGrade = value13;
		}
		if (dictionary.TryGetValue("SelectedBeamStirrupRebarGrade", out var value14))
		{
			mongBangProjectState.SelectedBeamStirrupRebarGrade = value14;
		}
		if (dictionary.TryGetValue("GradeBeamCover", out var value15) && double.TryParse(value15, out var result5))
		{
			mongBangProjectState.GradeBeamCover = result5;
		}
		if (dictionary.TryGetValue("BeamSafetyFactor", out var value16))
		{
			mongBangProjectState.BeamSafetyFactor = value16;
		}
		if (dictionary.TryGetValue("SelectedBeamUlsCombo", out var value17))
		{
			mongBangProjectState.SelectedBeamUlsCombo = value17;
		}
		if (dictionary.TryGetValue("SelectedBeamSlsCombo", out var value18))
		{
			mongBangProjectState.SelectedBeamSlsCombo = value18;
		}
		if (dictionary.TryGetValue("SelectedBeamSlsLongCombo", out var value19))
		{
			mongBangProjectState.SelectedBeamSlsLongCombo = value19;
		}
		if (dictionary.TryGetValue("AutoCheckCrack", out var value20) && bool.TryParse(value20, out var result6))
		{
			mongBangProjectState.AutoCheckCrack = result6;
		}
		if (dictionary.TryGetValue("SelectedKsMethodIndex", out var value21) && int.TryParse(value21, out var result7))
		{
			mongBangProjectState.SelectedKsMethodIndex = result7;
		}
		if (dictionary.TryGetValue("BearingCapacityRtc", out var value22) && double.TryParse(value22, out var result8))
		{
			mongBangProjectState.BearingCapacityRtc = result8;
		}
		if (dictionary.TryGetValue("ExpectedSettlementS", out var value23) && double.TryParse(value23, out var result9))
		{
			mongBangProjectState.ExpectedSettlementS = result9;
		}
		if (dictionary.TryGetValue("BowlesSafetyFactor", out var value24) && double.TryParse(value24, out var result10))
		{
			mongBangProjectState.BowlesSafetyFactor = result10;
		}
		if (dictionary.TryGetValue("KsSubgrade", out var value25) && double.TryParse(value25, out var result11))
		{
			mongBangProjectState.KsSubgrade = result11;
		}
		if (dictionary.TryGetValue("ShouldReleaseBase", out var value26) && bool.TryParse(value26, out var result12))
		{
			mongBangProjectState.ShouldReleaseBase = result12;
		}
		if (dictionary.TryGetValue("ExportZOffset", out var value27) && double.TryParse(value27, out var result13))
		{
			mongBangProjectState.ExportZOffset = result13;
		}
		if (dictionary.TryGetValue("SoilBearingCapacity", out var value28) && double.TryParse(value28, out var result14))
		{
			mongBangProjectState.SoilBearingCapacity = result14;
		}
		if (dictionary.TryGetValue("ShowGrid", out var value29) && bool.TryParse(value29, out var result15))
		{
			mongBangProjectState.ShowGrid = result15;
		}
		if (dictionary.TryGetValue("ShowColumns", out var value30) && bool.TryParse(value30, out var result16))
		{
			mongBangProjectState.ShowColumns = result16;
		}
		if (dictionary.TryGetValue("ShowBeams", out var value31) && bool.TryParse(value31, out var result17))
		{
			mongBangProjectState.ShowBeams = result17;
		}
		if (dictionary.TryGetValue("ShowSlabs", out var value32) && bool.TryParse(value32, out var result18))
		{
			mongBangProjectState.ShowSlabs = result18;
		}
		if (dictionary.TryGetValue("ShowFootingSlab", out var value33) && bool.TryParse(value33, out var result19))
		{
			mongBangProjectState.ShowFootingSlab = result19;
		}
		if (dictionary.TryGetValue("ShowFootingBeam", out var value34) && bool.TryParse(value34, out var result20))
		{
			mongBangProjectState.ShowFootingBeam = result20;
		}
		if (dictionary.TryGetValue("ShowBeamRebar", out var value35) && bool.TryParse(value35, out var result21))
		{
			mongBangProjectState.ShowBeamRebar = result21;
		}
		if (dictionary.TryGetValue("ShowBeamRebarLong", out var value36) && bool.TryParse(value36, out var result22))
		{
			mongBangProjectState.ShowBeamRebarLong = result22;
		}
		if (dictionary.TryGetValue("ShowBeamRebarStir", out var value37) && bool.TryParse(value37, out var result23))
		{
			mongBangProjectState.ShowBeamRebarStir = result23;
		}
		if (dictionary.TryGetValue("ShowCapRebarTop", out var value38) && bool.TryParse(value38, out var result24))
		{
			mongBangProjectState.ShowCapRebarTop = result24;
		}
		if (dictionary.TryGetValue("ShowCapRebarBot", out var value39) && bool.TryParse(value39, out var result25))
		{
			mongBangProjectState.ShowCapRebarBot = result25;
		}
		if (dictionary.TryGetValue("ShowBeamLabels", out var value40) && bool.TryParse(value40, out var result26))
		{
			mongBangProjectState.ShowBeamLabels = result26;
		}
		if (dictionary.TryGetValue("ShowBeamSections", out var value41) && bool.TryParse(value41, out var result27))
		{
			mongBangProjectState.ShowBeamSections = result27;
		}
		if (dictionary.TryGetValue("ShowRefColumns", out var value42) && bool.TryParse(value42, out var result28))
		{
			mongBangProjectState.ShowRefColumns = result28;
		}
		if (dictionary.TryGetValue("ShowColumnForceP", out var value43) && bool.TryParse(value43, out var result29))
		{
			mongBangProjectState.ShowColumnForceP = result29;
		}
		if (dictionary.TryGetValue("ShowRequiredArea", out var value44) && bool.TryParse(value44, out var result30))
		{
			mongBangProjectState.ShowRequiredArea = result30;
		}
		if (dictionary.TryGetValue("TargetSoftware", out var value45))
		{
			mongBangProjectState.TargetSoftware = value45;
		}
		if (dictionary.TryGetValue("ConnectedEtabsFile", out var value46))
		{
			mongBangProjectState.ConnectedEtabsFile = value46;
		}
		if (dictionary.TryGetValue("SelectedStory", out var value47))
		{
			mongBangProjectState.SelectedStory = value47;
		}
		if (dictionary.TryGetValue("SelectedExportStory", out var value48))
		{
			mongBangProjectState.SelectedExportStory = value48;
		}
		if (dictionary.TryGetValue("SelectedMaterial", out var value49))
		{
			mongBangProjectState.SelectedMaterial = value49;
		}
		if (dictionary.TryGetValue("Stories", out var value50) && !string.IsNullOrEmpty(value50))
		{
			try
			{
				mongBangProjectState.Stories = JsonConvert.DeserializeObject<List<string>>(value50) ?? new List<string>();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("Materials", out var value51) && !string.IsNullOrEmpty(value51))
		{
			try
			{
				mongBangProjectState.Materials = JsonConvert.DeserializeObject<List<string>>(value51) ?? new List<string>();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("ReactionCombos", out var value52) && !string.IsNullOrEmpty(value52))
		{
			try
			{
				mongBangProjectState.ReactionCombos = JsonConvert.DeserializeObject<List<string>>(value52) ?? new List<string>();
			}
			catch
			{
			}
		}
		if (dictionary.TryGetValue("SelectedReactionCombo", out var value53))
		{
			mongBangProjectState.SelectedReactionCombo = value53;
		}
		mongBangProjectState.TempFootings = new List<StripFootingOnCanvas>();
		using (IDbCommand dbCommand2 = dbConnection.CreateCommand())
		{
			dbCommand2.CommandText = "SELECT DataJson FROM tbl_StripFooting_TempFootings ORDER BY Id ASC;";
			using IDataReader dataReader2 = dbCommand2.ExecuteReader();
			while (dataReader2.Read())
			{
				if (dataReader2.IsDBNull(0))
				{
					continue;
				}
				try
				{
					StripFootingOnCanvas stripFootingOnCanvas = JsonConvert.DeserializeObject<StripFootingOnCanvas>(dataReader2.GetString(0));
					if (stripFootingOnCanvas != null)
					{
						mongBangProjectState.TempFootings.Add(stripFootingOnCanvas);
					}
				}
				catch
				{
				}
			}
		}
		mongBangProjectState.JointPads = new List<JointPad>();
		using (IDbCommand dbCommand3 = dbConnection.CreateCommand())
		{
			dbCommand3.CommandText = "SELECT DataJson FROM tbl_StripFooting_JointPads ORDER BY Id ASC;";
			using IDataReader dataReader3 = dbCommand3.ExecuteReader();
			while (dataReader3.Read())
			{
				if (dataReader3.IsDBNull(0))
				{
					continue;
				}
				try
				{
					JointPad jointPad = JsonConvert.DeserializeObject<JointPad>(dataReader3.GetString(0));
					if (jointPad != null)
					{
						mongBangProjectState.JointPads.Add(jointPad);
					}
				}
				catch
				{
				}
			}
		}
		mongBangProjectState.CapStripDesignResults = new List<SlabDesignResult>();
		using (IDbCommand dbCommand4 = dbConnection.CreateCommand())
		{
			dbCommand4.CommandText = "SELECT DataJson FROM tbl_StripFooting_CapDesignResults ORDER BY Id ASC;";
			using IDataReader dataReader4 = dbCommand4.ExecuteReader();
			while (dataReader4.Read())
			{
				if (dataReader4.IsDBNull(0))
				{
					continue;
				}
				try
				{
					SlabDesignResult slabDesignResult = JsonConvert.DeserializeObject<SlabDesignResult>(dataReader4.GetString(0));
					if (slabDesignResult != null)
					{
						mongBangProjectState.CapStripDesignResults.Add(slabDesignResult);
					}
				}
				catch
				{
				}
			}
		}
		mongBangProjectState.GradeBeamDesignResults = new List<GradeBeamBatchItem>();
		using (IDbCommand dbCommand5 = dbConnection.CreateCommand())
		{
			dbCommand5.CommandText = "SELECT DataJson FROM tbl_StripFooting_GradeBeamResults ORDER BY Id ASC;";
			using IDataReader dataReader5 = dbCommand5.ExecuteReader();
			while (dataReader5.Read())
			{
				if (dataReader5.IsDBNull(0))
				{
					continue;
				}
				try
				{
					GradeBeamBatchItem gradeBeamBatchItem = JsonConvert.DeserializeObject<GradeBeamBatchItem>(dataReader5.GetString(0));
					if (gradeBeamBatchItem != null)
					{
						mongBangProjectState.GradeBeamDesignResults.Add(gradeBeamBatchItem);
					}
				}
				catch
				{
				}
			}
		}
		mongBangProjectState.EtabsStripForces = new List<EtabsForceResult>();
		using (IDbCommand dbCommand6 = dbConnection.CreateCommand())
		{
			dbCommand6.CommandText = "SELECT DataJson FROM tbl_StripFooting_StripForces ORDER BY Id ASC;";
			using IDataReader dataReader6 = dbCommand6.ExecuteReader();
			while (dataReader6.Read())
			{
				if (dataReader6.IsDBNull(0))
				{
					continue;
				}
				try
				{
					EtabsForceResult etabsForceResult = JsonConvert.DeserializeObject<EtabsForceResult>(dataReader6.GetString(0));
					if (etabsForceResult != null)
					{
						mongBangProjectState.EtabsStripForces.Add(etabsForceResult);
					}
				}
				catch
				{
				}
			}
		}
		mongBangProjectState.EtabsBeamForces = new List<EtabsBeamForceItem>();
		using (IDbCommand dbCommand7 = dbConnection.CreateCommand())
		{
			dbCommand7.CommandText = "SELECT DataJson FROM tbl_StripFooting_BeamForces ORDER BY Id ASC;";
			using IDataReader dataReader7 = dbCommand7.ExecuteReader();
			while (dataReader7.Read())
			{
				if (dataReader7.IsDBNull(0))
				{
					continue;
				}
				try
				{
					EtabsBeamForceItem etabsBeamForceItem = JsonConvert.DeserializeObject<EtabsBeamForceItem>(dataReader7.GetString(0));
					if (etabsBeamForceItem != null)
					{
						mongBangProjectState.EtabsBeamForces.Add(etabsBeamForceItem);
					}
				}
				catch
				{
				}
			}
		}
		using IDbCommand dbCommand8 = dbConnection.CreateCommand();
		dbCommand8.CommandText = "SELECT Key, DataJson FROM tbl_StripFooting_Geometry;";
		using IDataReader dataReader8 = dbCommand8.ExecuteReader();
		while (dataReader8.Read())
		{
			string a = (dataReader8.IsDBNull(0) ? "" : dataReader8.GetString(0));
			string text = ((!dataReader8.IsDBNull(1)) ? dataReader8.GetString(1) : "");
			if (!string.Equals(a, "GridLinesX", StringComparison.OrdinalIgnoreCase))
			{
				if (string.Equals(a, "GridLinesY", StringComparison.OrdinalIgnoreCase))
				{
					mongBangProjectState.GridLinesYJson = text;
				}
				else if (string.Equals(a, "Columns", StringComparison.OrdinalIgnoreCase))
				{
					mongBangProjectState.ColumnsJson = text;
				}
				else if (!string.Equals(a, "Beams", StringComparison.OrdinalIgnoreCase))
				{
					if (string.Equals(a, "Slabs", StringComparison.OrdinalIgnoreCase))
					{
						mongBangProjectState.SlabsJson = text;
					}
					else if (string.Equals(a, "RefColumns", StringComparison.OrdinalIgnoreCase))
					{
						mongBangProjectState.RefColumnsJson = text;
					}
					else if (string.Equals(a, "BaseReactions", StringComparison.OrdinalIgnoreCase))
					{
						mongBangProjectState.BaseReactionsJson = text;
					}
				}
				else
				{
					mongBangProjectState.BeamsJson = text;
				}
			}
			else
			{
				mongBangProjectState.GridLinesXJson = text;
			}
		}
		return mongBangProjectState;
	}

	static MongBangProfileDatabase()
	{
		YlNxiz5UOVA = Encoding.UTF8.GetBytes("SQLite format 3\0");
	}

	internal static bool KRI7yj6CjG4c9M9GYrS9()
	{
		return YyajHX6Cm98nmqotEaMt == null;
	}
}

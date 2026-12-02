using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using HtStructural.Addin.Core.Storage.BeamRebarDb;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class BeamLayerDatabase
{
	private static readonly Dictionary<string, int> wWfsDT6V71s;

	private static readonly Dictionary<string, int> NX1sD3JlfNE;

	private static readonly object s31sDZdwDJl;

	internal static object jKI2xeweoXLfcMeqFAgk;

	public static string CurrentUser => Environment.UserName + "@" + Environment.MachineName;

	private static string NowUtc => DateTime.UtcNow.ToString("o");

	public static BeamLayerState rwbsJ4bs5l3(string string_0, IEnumerable<string> ienumerable_0)
	{
		List<string> list = PBtsDeY6uUG(ienumerable_0);
		if (list.Count != 0)
		{
			using (IDbConnection idbConnection_ = SqliteConnectionHelper.Open(string_0))
			{
				string text = opGsDlLuT75(idbConnection_, null, list);
				return (text != null) ? U0IsDjRYB64(idbConnection_, null, text) : null;
			}
		}
		return null;
	}

	public static BeamLayerState LB3sJolaQ7F(string string_0, string string_1)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return null;
		}
		using IDbConnection idbConnection_ = SqliteConnectionHelper.Open(string_0);
		return U0IsDjRYB64(idbConnection_, null, string_1);
	}

	public static T HlxsJk2GFih<T>(string string_0, string string_1, string string_2, LayerRowsReadCallback<T> layerRowsReadCallback_0)
	{
		using IDbConnection conn = SqliteConnectionHelper.Open(string_0);
		return layerRowsReadCallback_0(conn, null, string_1, string_2);
	}

	public static List<string> pxDsJFORVaX(string string_0, object object_2)
	{
		using IDbConnection idbConnection_ = SqliteConnectionHelper.Open(string_0);
		return qXHsD9Kyubs(idbConnection_, null, object_2);
	}

	public static int JWGsJYhmFoh(string string_0, IEnumerable<string> ienumerable_0, string string_1, string string_2, string string_3, object object_2, object object_3, object object_4, LayerRowsWriteCallback layerRowsWriteCallback_0)
	{
		List<string> list = PBtsDeY6uUG(ienumerable_0);
		if (list.Count != 0)
		{
			using (IDbConnection dbConnection = SqliteConnectionHelper.Open(string_0))
			{
				using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
				string text = atjsDxM2pZY(dbConnection, dbTransaction, list, string_1, string_2, string_3);
				int num = vlksDNL07dF(dbConnection, dbTransaction, text, "DESIGN")?.Rev ?? 1;
				SqliteConnectionHelper.FDtsJcgnVqG(dbConnection, dbTransaction, text, "DESIGN");
				layerRowsWriteCallback_0(dbConnection, dbTransaction, text, "DESIGN");
				cBvsDc0pr8N(dbConnection, dbTransaction, text, "DESIGN", num, 0, object_2, object_3, object_4);
				dbTransaction.Commit();
				return num;
			}
		}
		throw new ArgumentException("Khong co UniqueId dam de luu lop thiet ke.");
	}

	public static BeamDetailingSaveResult P3bsJd82drB(string string_0, IEnumerable<string> ienumerable_0, string string_1, string string_2, string string_3, LayerRowsWriteCallback layerRowsWriteCallback_0, int? nullable_0, int? nullable_1, bool bool_0)
	{
		List<string> list = PBtsDeY6uUG(ienumerable_0);
		if (list.Count != 0)
		{
			using (IDbConnection dbConnection = SqliteConnectionHelper.Open(string_0))
			{
				using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
				string text = atjsDxM2pZY(dbConnection, dbTransaction, list, string_1, string_2, string_3);
				BeamLayerHeader beamLayerHeader2 = vlksDNL07dF(dbConnection, dbTransaction, text, "DETAILING");
				if (beamLayerHeader2 == null || !nullable_0.HasValue || bool_0 || beamLayerHeader2.Rev == nullable_0.Value)
				{
					int int_ = (nullable_1.HasValue ? nullable_1.Value : (beamLayerHeader2?.BasedOnDesignRev ?? vlksDNL07dF(dbConnection, dbTransaction, text, "DESIGN")?.Rev ?? 0));
					int num = (beamLayerHeader2?.Rev ?? 0) + 1;
					SqliteConnectionHelper.FDtsJcgnVqG(dbConnection, dbTransaction, text, "DETAILING");
					layerRowsWriteCallback_0(dbConnection, dbTransaction, text, "DETAILING");
					cBvsDc0pr8N(dbConnection, dbTransaction, text, "DETAILING", num, int_, "DETAILING", null, null);
					dbTransaction.Commit();
					zXlsDCDumDG(string_0, text, num);
					return new BeamDetailingSaveResult
					{
						Status = DetailingSaveStatus.Saved,
						GroupGuid = text,
						NewRev = num,
						CurrentDbRev = num
					};
				}
				dbTransaction.Rollback();
				return new BeamDetailingSaveResult
				{
					Status = DetailingSaveStatus.Conflict,
					GroupGuid = text,
					CurrentDbRev = beamLayerHeader2.Rev,
					CurrentUpdatedBy = beamLayerHeader2.UpdatedBy,
					CurrentUpdatedUtc = beamLayerHeader2.UpdatedUtc
				};
			}
		}
		throw new ArgumentException("Khong co UniqueId dam de luu lop trien khai.");
	}

	public static void TuCsJpy2mds(string string_0, string string_1, int int_0)
	{
		if (!string.IsNullOrEmpty(string_1))
		{
			using (IDbConnection idbConnection_ = SqliteConnectionHelper.Open(string_0))
			{
				SqliteConnectionHelper.AZusJlqHT5m(idbConnection_, null, "UPDATE cfg_layer SET based_on_design_rev = @r WHERE group_guid = @g AND layer = @l;", "@r", int_0, "@g", string_1, "@l", "DETAILING");
			}
		}
	}

	public static int KM2sJtyIOFZ(string string_0, IEnumerable<string> ienumerable_0, bool bool_0, bool bool_1, string string_1 = null)
	{
		List<string> list = PBtsDeY6uUG(ienumerable_0);
		if (list.Count != 0)
		{
			using (IDbConnection dbConnection = SqliteConnectionHelper.Open(string_0))
			{
				using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
				Dictionary<string, string> yTO3hdTqhCL = GxtsDMAPg5c(dbConnection, dbTransaction, list);
				List<string> list2 = list.Where((string u) => !yTO3hdTqhCL.ContainsKey(u)).ToList();
				if (list2.Count > 0)
				{
					foreach (string item in list2)
					{
						atjsDxM2pZY(dbConnection, dbTransaction, new List<string> { item }, string_1, null, null);
					}
					yTO3hdTqhCL = GxtsDMAPg5c(dbConnection, dbTransaction, list);
				}
				List<string> list3 = yTO3hdTqhCL.Values.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
				foreach (string item2 in list3)
				{
					if (bool_0)
					{
						SqliteConnectionHelper.FDtsJcgnVqG(dbConnection, dbTransaction, item2, "DESIGN");
						SqliteConnectionHelper.AZusJlqHT5m(dbConnection, dbTransaction, "DELETE FROM cfg_layer WHERE group_guid = @g AND layer = @l;", "@g", item2, "@l", "DESIGN");
					}
					if (bool_1)
					{
						SqliteConnectionHelper.FDtsJcgnVqG(dbConnection, dbTransaction, item2, "DETAILING");
						SqliteConnectionHelper.AZusJlqHT5m(dbConnection, dbTransaction, "DELETE FROM cfg_layer WHERE group_guid = @g AND layer = @l;", "@g", item2, "@l", "DETAILING");
					}
					mucsDioXFaW(string_0, item2);
				}
				dbTransaction.Commit();
				return list3.Count;
			}
		}
		return 0;
	}

	public static Dictionary<string, string> HITsJzty310(string string_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		using IDbConnection conn = SqliteConnectionHelper.Open(string_0);
		using IDbCommand dbCommand = SqliteConnectionHelper.CreateCommand(conn, null, "SELECT key, value FROM project_setting;");
		using IDataReader dataReader = dbCommand.ExecuteReader();
		while (dataReader.Read())
		{
			dictionary[SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 0)] = SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 1);
		}
		return dictionary;
	}

	public static void hlGsDV5Z0Vp(string string_0, IDictionary<string, string> idictionary_0)
	{
		using IDbConnection dbConnection = SqliteConnectionHelper.Open(string_0);
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		SqliteConnectionHelper.AZusJlqHT5m(dbConnection, dbTransaction, "DELETE FROM project_setting;");
		foreach (KeyValuePair<string, string> item in idictionary_0)
		{
			SqliteConnectionHelper.AZusJlqHT5m(dbConnection, dbTransaction, "INSERT INTO project_setting(key, value) VALUES(@k, @v);", "@k", item.Key, "@v", item.Value);
		}
		dbTransaction.Commit();
	}

	public static bool Sw3sDnwroPV(string string_0, IEnumerable<string> ienumerable_0)
	{
		List<string> list = PBtsDeY6uUG(ienumerable_0);
		if (list.Count != 0)
		{
			using (IDbConnection idbConnection_ = SqliteConnectionHelper.Open(string_0))
			{
				foreach (string item in list)
				{
					if (SqliteConnectionHelper.VfCsJMuFDAc(idbConnection_, null, "SELECT 1 FROM legacy_migration WHERE legacy_key = @k;", "@k", item) != null)
					{
						return true;
					}
				}
			}
			return false;
		}
		return false;
	}

	public static void k4hsDsGvChq(string string_0, IEnumerable<string> ienumerable_0, object object_2)
	{
		List<string> list = PBtsDeY6uUG(ienumerable_0);
		if (list.Count == 0)
		{
			return;
		}
		using IDbConnection dbConnection = SqliteConnectionHelper.Open(string_0);
		using IDbTransaction dbTransaction = dbConnection.BeginTransaction();
		foreach (string item in list)
		{
			SqliteConnectionHelper.AZusJlqHT5m(dbConnection, dbTransaction, "INSERT OR REPLACE INTO legacy_migration(legacy_key, group_guid, migrated_utc) VALUES(@k, @g, @utc);", "@k", item, "@g", object_2, "@utc", NowUtc);
		}
		dbTransaction.Commit();
	}

	public static void VZOsDH1Tk9b(string string_0, BeamLayerState beamLayerState_0)
	{
		if (beamLayerState_0 == null || string.IsNullOrEmpty(beamLayerState_0.GroupGuid))
		{
			return;
		}
		string key = Key(string_0, beamLayerState_0.GroupGuid);
		lock (s31sDZdwDJl)
		{
			if (beamLayerState_0.Detailing != null)
			{
				wWfsDT6V71s[key] = beamLayerState_0.Detailing.Rev;
			}
			else
			{
				wWfsDT6V71s.Remove(key);
			}
			if (beamLayerState_0.Design != null)
			{
				NX1sD3JlfNE[key] = beamLayerState_0.Design.Rev;
			}
			else
			{
				NX1sD3JlfNE.Remove(key);
			}
		}
	}

	public static int? jyasDU6na1e(string string_0, string string_1)
	{
		if (!string.IsNullOrEmpty(string_1))
		{
			lock (s31sDZdwDJl)
			{
				int value;
				return (!wWfsDT6V71s.TryGetValue(Key(string_0, string_1), out value)) ? ((int?)null) : new int?(value);
			}
		}
		return null;
	}

	public static int? i8LsDLICCPy(string string_0, string string_1)
	{
		if (!string.IsNullOrEmpty(string_1))
		{
			lock (s31sDZdwDJl)
			{
				int value;
				return (!NX1sD3JlfNE.TryGetValue(Key(string_0, string_1), out value)) ? ((int?)null) : new int?(value);
			}
		}
		return null;
	}

	public static void zXlsDCDumDG(string string_0, string string_1, int int_0)
	{
		if (string.IsNullOrEmpty(string_1))
		{
			return;
		}
		lock (s31sDZdwDJl)
		{
			wWfsDT6V71s[Key(string_0, string_1)] = int_0;
		}
	}

	public static void mucsDioXFaW(string string_0, string string_1)
	{
		lock (s31sDZdwDJl)
		{
			string key = Key(string_0, string_1);
			wWfsDT6V71s.Remove(key);
			NX1sD3JlfNE.Remove(key);
		}
	}

	private static string Key(string dbPath, string groupGuid)
	{
		return dbPath + "|" + groupGuid;
	}

	private static List<string> PBtsDeY6uUG(IEnumerable<string> ienumerable_0)
	{
		if (ienumerable_0 != null)
		{
			return (from s in ienumerable_0
				where !string.IsNullOrWhiteSpace(s)
				select s.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		}
		return new List<string>();
	}

	private static string opGsDlLuT75(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, List<string> list_0)
	{
		foreach (string item in list_0)
		{
			object obj = SqliteConnectionHelper.VfCsJMuFDAc(idbConnection_0, idbTransaction_0, "SELECT group_guid FROM beam_member WHERE unique_id = @u;", "@u", item);
			if (obj != null)
			{
				return Convert.ToString(obj);
			}
		}
		return null;
	}

	private static Dictionary<string, string> GxtsDMAPg5c(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, List<string> list_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		foreach (string item in list_0)
		{
			object obj = SqliteConnectionHelper.VfCsJMuFDAc(idbConnection_0, idbTransaction_0, "SELECT group_guid FROM beam_member WHERE unique_id = @u;", "@u", item);
			if (obj != null)
			{
				dictionary[item] = Convert.ToString(obj);
			}
		}
		return dictionary;
	}

	private static List<string> qXHsD9Kyubs(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_2)
	{
		List<string> list = new List<string>();
		using IDbCommand dbCommand = SqliteConnectionHelper.CreateCommand(idbConnection_0, idbTransaction_0, "SELECT unique_id FROM beam_member WHERE group_guid = @g ORDER BY order_index;");
		SqliteConnectionHelper.huHsJemLhVN(dbCommand, "@g", object_2);
		using IDataReader dataReader = dbCommand.ExecuteReader();
		while (dataReader.Read())
		{
			list.Add(SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 0));
		}
		return list;
	}

	private static string atjsDxM2pZY(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, List<string> list_0, string string_0, string string_1, string string_2)
	{
		List<string> list = GxtsDMAPg5c(idbConnection_0, idbTransaction_0, list_0).Values.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
		string B8R3hzJ3VAL;
		if (list.Count != 0)
		{
			if (list.Count != 1)
			{
				B8R3hzJ3VAL = l17sDmTkmh1(idbConnection_0, idbTransaction_0, list);
				bool flag = vlksDNL07dF(idbConnection_0, idbTransaction_0, B8R3hzJ3VAL, "DESIGN") != null;
				foreach (string item in list.Where((string x) => !string.Equals(x, B8R3hzJ3VAL, StringComparison.OrdinalIgnoreCase)))
				{
					BeamLayerHeader beamLayerHeader2 = vlksDNL07dF(idbConnection_0, idbTransaction_0, item, "DESIGN");
					if (!flag && beamLayerHeader2 != null)
					{
						SqliteConnectionHelper.waisJNkTn4H(idbConnection_0, idbTransaction_0, item, B8R3hzJ3VAL, "DESIGN");
						cBvsDc0pr8N(idbConnection_0, idbTransaction_0, B8R3hzJ3VAL, "DESIGN", beamLayerHeader2.Rev, 0, beamLayerHeader2.Source, beamLayerHeader2.EtabsGroup, beamLayerHeader2.Story);
						flag = true;
					}
					BeamLayerHeader beamLayerHeader3 = vlksDNL07dF(idbConnection_0, idbTransaction_0, item, "DETAILING");
					if (vlksDNL07dF(idbConnection_0, idbTransaction_0, B8R3hzJ3VAL, "DETAILING") == null && beamLayerHeader3 != null)
					{
						SqliteConnectionHelper.waisJNkTn4H(idbConnection_0, idbTransaction_0, item, B8R3hzJ3VAL, "DETAILING");
						cBvsDc0pr8N(idbConnection_0, idbTransaction_0, B8R3hzJ3VAL, "DETAILING", beamLayerHeader3.Rev, beamLayerHeader3.BasedOnDesignRev, beamLayerHeader3.Source, beamLayerHeader3.EtabsGroup, beamLayerHeader3.Story);
					}
				}
			}
			else
			{
				B8R3hzJ3VAL = list[0];
			}
		}
		else
		{
			B8R3hzJ3VAL = Guid.NewGuid().ToString("D");
			SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, "INSERT INTO beam_group(group_guid, mark, level_name, doc_title, created_utc, updated_utc) VALUES(@g, @m, @l, @d, @utc, @utc);", "@g", B8R3hzJ3VAL, "@m", string_0, "@l", string_1, "@d", string_2, "@utc", NowUtc);
		}
		for (int num = 0; num < list_0.Count; num++)
		{
			SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, "INSERT OR REPLACE INTO beam_member(unique_id, group_guid, order_index, mark) VALUES(@u, @g, @i, @m);", "@u", list_0[num], "@g", B8R3hzJ3VAL, "@i", num, "@m", string_0);
		}
		if (list_0.Count >= 2)
		{
			HashSet<string> siC3wH5TDSw = new HashSet<string>(list_0, StringComparer.OrdinalIgnoreCase);
			List<string> list2 = (from u in qXHsD9Kyubs(idbConnection_0, idbTransaction_0, B8R3hzJ3VAL)
				where !siC3wH5TDSw.Contains(u)
				select u).ToList();
			if (list2.Count > 0)
			{
				string text = Guid.NewGuid().ToString("D");
				SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, "INSERT INTO beam_group(group_guid, mark, level_name, doc_title, created_utc, updated_utc)\r\n                                        SELECT @s, mark, level_name, doc_title, @utc, @utc FROM beam_group WHERE group_guid = @p;", "@s", text, "@p", B8R3hzJ3VAL, "@utc", NowUtc);
				BeamLayerHeader beamLayerHeader4 = vlksDNL07dF(idbConnection_0, idbTransaction_0, B8R3hzJ3VAL, "DESIGN");
				if (beamLayerHeader4 != null)
				{
					SqliteConnectionHelper.waisJNkTn4H(idbConnection_0, idbTransaction_0, B8R3hzJ3VAL, text, "DESIGN");
					cBvsDc0pr8N(idbConnection_0, idbTransaction_0, text, "DESIGN", beamLayerHeader4.Rev, 0, beamLayerHeader4.Source, beamLayerHeader4.EtabsGroup, beamLayerHeader4.Story);
				}
				BeamLayerHeader beamLayerHeader5 = vlksDNL07dF(idbConnection_0, idbTransaction_0, B8R3hzJ3VAL, "DETAILING");
				if (beamLayerHeader5 != null)
				{
					SqliteConnectionHelper.waisJNkTn4H(idbConnection_0, idbTransaction_0, B8R3hzJ3VAL, text, "DETAILING");
					cBvsDc0pr8N(idbConnection_0, idbTransaction_0, text, "DETAILING", beamLayerHeader5.Rev, beamLayerHeader5.BasedOnDesignRev, beamLayerHeader5.Source, beamLayerHeader5.EtabsGroup, beamLayerHeader5.Story);
				}
				foreach (string item2 in list2)
				{
					SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, "UPDATE beam_member SET group_guid = @s WHERE unique_id = @u;", "@s", text, "@u", item2);
				}
			}
		}
		foreach (string item3 in list.Where((string x) => !string.Equals(x, B8R3hzJ3VAL, StringComparison.OrdinalIgnoreCase)))
		{
			if (qXHsD9Kyubs(idbConnection_0, idbTransaction_0, item3).Count == 0)
			{
				SqliteConnectionHelper.FDtsJcgnVqG(idbConnection_0, idbTransaction_0, item3, "DESIGN");
				SqliteConnectionHelper.FDtsJcgnVqG(idbConnection_0, idbTransaction_0, item3, "DETAILING");
				SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, "DELETE FROM cfg_layer WHERE group_guid = @g;", "@g", item3);
				SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, "DELETE FROM beam_group WHERE group_guid = @g;", "@g", item3);
			}
		}
		SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, "UPDATE beam_group SET mark = COALESCE(@m, mark), level_name = COALESCE(@l, level_name), doc_title = COALESCE(@d, doc_title), updated_utc = @utc WHERE group_guid = @g;", "@m", (!string.IsNullOrWhiteSpace(string_0)) ? string_0 : null, "@l", (!string.IsNullOrWhiteSpace(string_1)) ? string_1 : null, "@d", (!string.IsNullOrWhiteSpace(string_2)) ? string_2 : null, "@utc", NowUtc, "@g", B8R3hzJ3VAL);
		return B8R3hzJ3VAL;
	}

	private static string l17sDmTkmh1(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, List<string> list_0)
	{
		return (from g in list_0
			select new
			{
				G = g,
				Det = vlksDNL07dF(idbConnection_0, idbTransaction_0, g, "DETAILING"),
				Des = vlksDNL07dF(idbConnection_0, idbTransaction_0, g, "DESIGN"),
				Count = qXHsD9Kyubs(idbConnection_0, idbTransaction_0, g).Count
			} into x
			orderby x.Det != null descending
			select x).ThenByDescending(x =>
		{
			BeamLayerHeader det = x.Det;
			object obj;
			if (det != null)
			{
				obj = det.UpdatedUtc;
				if (obj != null)
				{
					goto IL_001b;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_001b;
			IL_001b:
			return (string)obj;
		}).ThenByDescending(x => x.Des?.Rev ?? 0).ThenByDescending(x => x.Count)
			.First()
			.G;
	}

	private static BeamLayerState U0IsDjRYB64(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_0)
	{
		object obj = SqliteConnectionHelper.VfCsJMuFDAc(idbConnection_0, idbTransaction_0, "SELECT mark FROM beam_group WHERE group_guid = @g;", "@g", string_0);
		return new BeamLayerState
		{
			GroupGuid = string_0,
			Mark = ((obj == null) ? null : Convert.ToString(obj)),
			Design = vlksDNL07dF(idbConnection_0, idbTransaction_0, string_0, "DESIGN"),
			Detailing = vlksDNL07dF(idbConnection_0, idbTransaction_0, string_0, "DETAILING")
		};
	}

	private static BeamLayerHeader vlksDNL07dF(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, string string_0, string string_1)
	{
		using IDbCommand dbCommand = SqliteConnectionHelper.CreateCommand(idbConnection_0, idbTransaction_0, "SELECT rev, based_on_design_rev, source, etabs_group, story, updated_utc, updated_by FROM cfg_layer WHERE group_guid = @g AND layer = @l;");
		SqliteConnectionHelper.huHsJemLhVN(dbCommand, "@g", string_0);
		SqliteConnectionHelper.huHsJemLhVN(dbCommand, "@l", string_1);
		using IDataReader dataReader = dbCommand.ExecuteReader();
		if (!dataReader.Read())
		{
			return null;
		}
		return new BeamLayerHeader
		{
			GroupGuid = string_0,
			Layer = string_1,
			Rev = SqliteConnectionHelper.FJ0sJmv0cOB(dataReader, 0),
			BasedOnDesignRev = SqliteConnectionHelper.FJ0sJmv0cOB(dataReader, 1),
			Source = SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 2),
			EtabsGroup = SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 3),
			Story = SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 4),
			UpdatedUtc = SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 5),
			UpdatedBy = SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 6)
		};
	}

	private static void cBvsDc0pr8N(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_2, object object_3, int int_0, int int_1, object object_4, object object_5, object object_6)
	{
		SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, "\r\n                INSERT INTO cfg_layer(group_guid, layer, rev, based_on_design_rev, source, etabs_group, story, updated_utc, updated_by)\r\n                VALUES(@g, @l, @rev, @based, @src, @eg, @st, @utc, @by)\r\n                ON CONFLICT(group_guid, layer) DO UPDATE SET\r\n                    rev = excluded.rev,\r\n                    based_on_design_rev = excluded.based_on_design_rev,\r\n                    source = excluded.source,\r\n                    etabs_group = excluded.etabs_group,\r\n                    story = excluded.story,\r\n                    updated_utc = excluded.updated_utc,\r\n                    updated_by = excluded.updated_by;", "@g", object_2, "@l", object_3, "@rev", int_0, "@based", int_1, "@src", object_4, "@eg", object_5, "@st", object_6, "@utc", NowUtc, "@by", CurrentUser);
	}

	static BeamLayerDatabase()
	{
		wWfsDT6V71s = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		NX1sD3JlfNE = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
		s31sDZdwDJl = new object();
	}

	internal static bool zHXYXKwekgfB61bx49Ra()
	{
		return jKI2xeweoXLfcMeqFAgk == null;
	}
}

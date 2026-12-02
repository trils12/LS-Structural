using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using HtStructural.Addin.Models;
using HtStructural.Addin.Services;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class BeamConfigSqlMapper
{
	private sealed class salms83srTIWrfwo65xX
	{
		public int cFp3sXG2IpB;

		public string Kind;

		public int UWi3s0mrQHN;

		public int wx13s2ycs9r;

		public int lKh3sfGoOTf;

		internal static object gNjnVAr8ofhXaYEbGomu;

		internal static bool tF3UdAr8k2FPG2hsUTM7()
		{
			return gNjnVAr8ofhXaYEbGomu == null;
		}
	}

	internal static object R2xGjSwswH82PKwBOVWw;

	public static LayerRowsWriteCallback EWhntAy9vGD(BeamConfigRepository.BeamConfigData beamConfigData_0)
	{
		return (IDbConnection conn, IDbTransaction tx, string g, string layer) =>
		{
			nOuntFX3HwV(conn, tx, g, layer, beamConfigData_0);
		};
	}

	public static void nOuntFX3HwV(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_1, object object_2, BeamConfigRepository.BeamConfigData beamConfigData_0)
	{
		if (beamConfigData_0 == null)
		{
			return;
		}
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "cfg_header", typeof(BeamConfigRepository.BeamConfigData));
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "cfg_span", typeof(BeamConfigRepository.SpanConfigData));
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "cfg_virtual_support", typeof(BeamConfigRepository.VirtualSupportConfigData));
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "cfg_rebar_set", typeof(RebarSetModel));
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "cfg_stirrup", typeof(BeamStructuralStirrupModel));
		SqliteSchemaHelper.oPpsDBuPRoC(idbConnection_0, idbTransaction_0, "cfg_secondary_beam", typeof(SecondaryBeamInfo));
		SqliteSchemaHelper.Insert(idbConnection_0, idbTransaction_0, "cfg_header", gD8ntdTMj0H(object_1, object_2), beamConfigData_0);
		List<BeamConfigRepository.SpanConfigData> list = beamConfigData_0.Spans ?? new List<BeamConfigRepository.SpanConfigData>();
		for (int i = 0; i < list.Count; i++)
		{
			BeamConfigRepository.SpanConfigData spanConfigData = list[i];
			if (spanConfigData == null)
			{
				continue;
			}
			SqliteSchemaHelper.Insert(idbConnection_0, idbTransaction_0, "cfg_span", gD8ntdTMj0H(object_1, object_2, ("ord", i)), spanConfigData);
			List<BeamConfigRepository.VirtualSupportConfigData> list2 = spanConfigData.VirtualSupports ?? new List<BeamConfigRepository.VirtualSupportConfigData>();
			for (int j = 0; j < list2.Count; j++)
			{
				if (list2[j] != null)
				{
					SqliteSchemaHelper.Insert(idbConnection_0, idbTransaction_0, "cfg_virtual_support", gD8ntdTMj0H(object_1, object_2, ("span_ord", i), ("ord", j)), list2[j]);
				}
			}
		}
		List<RebarSetModel> list3 = beamConfigData_0.RebarSets ?? new List<RebarSetModel>();
		for (int k = 0; k < list3.Count; k++)
		{
			if (list3[k] != null)
			{
				SqliteSchemaHelper.Insert(idbConnection_0, idbTransaction_0, "cfg_rebar_set", gD8ntdTMj0H(object_1, object_2, ("ord", k)), list3[k]);
			}
		}
		List<BeamStructuralStirrupModel> list4 = beamConfigData_0.StructuralStirrups ?? new List<BeamStructuralStirrupModel>();
		for (int l = 0; l < list4.Count; l++)
		{
			BeamStructuralStirrupModel beamStructuralStirrupModel = list4[l];
			if (beamStructuralStirrupModel != null)
			{
				SqliteSchemaHelper.Insert(idbConnection_0, idbTransaction_0, "cfg_stirrup", gD8ntdTMj0H(object_1, object_2, ("ord", l)), beamStructuralStirrupModel);
				PKmntpyqdcZ(idbConnection_0, idbTransaction_0, object_1, object_2, l, "PAIR", beamStructuralStirrupModel.DefinedPairs);
				PKmntpyqdcZ(idbConnection_0, idbTransaction_0, object_1, object_2, l, "VCLOSED", beamStructuralStirrupModel.VerticalClosedRanges);
				MiFnttd29JK(idbConnection_0, idbTransaction_0, object_1, object_2, l, "V", beamStructuralStirrupModel.VerticalIndicesList);
				MiFnttd29JK(idbConnection_0, idbTransaction_0, object_1, object_2, l, "H", beamStructuralStirrupModel.HorizontalIndicesList);
			}
		}
		List<SecondaryBeamInfo> list5 = beamConfigData_0.SecondaryBeams ?? new List<SecondaryBeamInfo>();
		for (int m = 0; m < list5.Count; m++)
		{
			if (list5[m] != null)
			{
				SqliteSchemaHelper.Insert(idbConnection_0, idbTransaction_0, "cfg_secondary_beam", gD8ntdTMj0H(object_1, object_2, ("ord", m)), list5[m]);
			}
		}
		List<double> list6 = beamConfigData_0.MergedSupportParams ?? new List<double>();
		for (int n = 0; n < list6.Count; n++)
		{
			SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, "INSERT INTO cfg_merged_support(group_guid, layer, ord, param) VALUES(@g, @l, @o, @p);", "@g", object_1, "@l", object_2, "@o", n, "@p", list6[n]);
		}
		if (beamConfigData_0.ManualSpanMap != null)
		{
			foreach (KeyValuePair<int, int> item in beamConfigData_0.ManualSpanMap)
			{
				SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, "INSERT INTO cfg_span_map(group_guid, layer, design_span, revit_span) VALUES(@g, @l, @d, @r);", "@g", object_1, "@l", object_2, "@d", item.Key, "@r", item.Value);
			}
		}
		if (beamConfigData_0.GeneralSettings == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item2 in SqliteSchemaHelper.RYPsDwTCwXi(beamConfigData_0.GeneralSettings))
		{
			SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, "INSERT OR REPLACE INTO cfg_setting(group_guid, layer, key, value) VALUES(@g, @l, @k, @v);", "@g", object_1, "@l", object_2, "@k", item2.Key, "@v", item2.Value);
		}
	}

	public static BeamConfigRepository.BeamConfigData jVxntYhukod(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_1, object object_2)
	{
		List<(BeamConfigRepository.BeamConfigData, Dictionary<string, object>)> list = SqliteSchemaHelper.o62sDGroFUV<BeamConfigRepository.BeamConfigData>(idbConnection_0, idbTransaction_0, "cfg_header", "group_guid = @g AND layer = @l", null, new object[4] { "@g", object_1, "@l", object_2 });
		if (list.Count != 0)
		{
			BeamConfigRepository.BeamConfigData item = list[0].Item1;
			List<(BeamConfigRepository.SpanConfigData, Dictionary<string, object>)> list2 = SqliteSchemaHelper.o62sDGroFUV<BeamConfigRepository.SpanConfigData>(idbConnection_0, idbTransaction_0, "cfg_span", "group_guid = @g AND layer = @l", "ord", new object[4] { "@g", object_1, "@l", object_2 });
			List<(BeamConfigRepository.VirtualSupportConfigData, Dictionary<string, object>)> source = SqliteSchemaHelper.o62sDGroFUV<BeamConfigRepository.VirtualSupportConfigData>(idbConnection_0, idbTransaction_0, "cfg_virtual_support", "group_guid = @g AND layer = @l", "span_ord, ord", new object[4] { "@g", object_1, "@l", object_2 });
			item.Spans = new List<BeamConfigRepository.SpanConfigData>();
			foreach (var item6 in list2)
			{
				BeamConfigRepository.SpanConfigData item2 = item6.Item1;
				Dictionary<string, object> item3 = item6.Item2;
				int e5b3sWqvtrs = Convert.ToInt32(item3["ord"]);
				item2.VirtualSupports = source.Where(((BeamConfigRepository.VirtualSupportConfigData Item, Dictionary<string, object> Keys) v) => Convert.ToInt32(v.Keys["span_ord"]) == e5b3sWqvtrs).Select(((BeamConfigRepository.VirtualSupportConfigData Item, Dictionary<string, object> Keys) v) => v.Item).ToList();
				item.Spans.Add(item2);
			}
			item.RebarSets = SqliteSchemaHelper.o62sDGroFUV<RebarSetModel>(idbConnection_0, idbTransaction_0, "cfg_rebar_set", "group_guid = @g AND layer = @l", "ord", new object[4] { "@g", object_1, "@l", object_2 }).Select(((RebarSetModel Item, Dictionary<string, object> Keys) x) => x.Item).ToList();
			List<salms83srTIWrfwo65xX> source2 = sTCntzRjiF5(idbConnection_0, idbTransaction_0, object_1, object_2);
			item.StructuralStirrups = new List<BeamStructuralStirrupModel>();
			foreach (var item7 in SqliteSchemaHelper.o62sDGroFUV<BeamStructuralStirrupModel>(idbConnection_0, idbTransaction_0, "cfg_stirrup", "group_guid = @g AND layer = @l", "ord", new object[4] { "@g", object_1, "@l", object_2 }))
			{
				BeamStructuralStirrupModel item4 = item7.Item1;
				Dictionary<string, object> item5 = item7.Item2;
				int nSn3s5QWDsa = Convert.ToInt32(item5["ord"]);
				List<salms83srTIWrfwo65xX> source3 = (from x in source2
					where x.cFp3sXG2IpB == nSn3s5QWDsa
					orderby x.UWi3s0mrQHN
					select x).ToList();
				item4.DefinedPairs = (from x in source3
					where x.Kind == "PAIR"
					select Tuple.Create(x.wx13s2ycs9r, x.lKh3sfGoOTf)).ToList();
				item4.VerticalClosedRanges = (from x in source3
					where x.Kind == "VCLOSED"
					select Tuple.Create(x.wx13s2ycs9r, x.lKh3sfGoOTf)).ToList();
				item4.VerticalIndicesList = (from x in source3
					where x.Kind == "V"
					select x.wx13s2ycs9r).ToList();
				item4.HorizontalIndicesList = (from x in source3
					where x.Kind == "H"
					select x.wx13s2ycs9r).ToList();
				item.StructuralStirrups.Add(item4);
			}
			item.SecondaryBeams = SqliteSchemaHelper.o62sDGroFUV<SecondaryBeamInfo>(idbConnection_0, idbTransaction_0, "cfg_secondary_beam", "group_guid = @g AND layer = @l", "ord", new object[4] { "@g", object_1, "@l", object_2 }).Select(((SecondaryBeamInfo Item, Dictionary<string, object> Keys) x) => x.Item).ToList();
			item.MergedSupportParams = new List<double>();
			using (IDbCommand dbCommand = SqliteConnectionHelper.CreateCommand(idbConnection_0, idbTransaction_0, "SELECT param FROM cfg_merged_support WHERE group_guid = @g AND layer = @l ORDER BY ord;"))
			{
				SqliteConnectionHelper.huHsJemLhVN(dbCommand, "@g", object_1);
				SqliteConnectionHelper.huHsJemLhVN(dbCommand, "@l", object_2);
				using IDataReader dataReader = dbCommand.ExecuteReader();
				while (dataReader.Read())
				{
					if (!dataReader.IsDBNull(0))
					{
						item.MergedSupportParams.Add(Convert.ToDouble(dataReader.GetValue(0)));
					}
				}
			}
			item.ManualSpanMap = new Dictionary<int, int>();
			using (IDbCommand dbCommand2 = SqliteConnectionHelper.CreateCommand(idbConnection_0, idbTransaction_0, "SELECT design_span, revit_span FROM cfg_span_map WHERE group_guid = @g AND layer = @l;"))
			{
				SqliteConnectionHelper.huHsJemLhVN(dbCommand2, "@g", object_1);
				SqliteConnectionHelper.huHsJemLhVN(dbCommand2, "@l", object_2);
				using IDataReader dataReader2 = dbCommand2.ExecuteReader();
				while (dataReader2.Read())
				{
					item.ManualSpanMap[SqliteConnectionHelper.FJ0sJmv0cOB(dataReader2, 0)] = SqliteConnectionHelper.FJ0sJmv0cOB(dataReader2, 1);
				}
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			using (IDbCommand dbCommand3 = SqliteConnectionHelper.CreateCommand(idbConnection_0, idbTransaction_0, "SELECT key, value FROM cfg_setting WHERE group_guid = @g AND layer = @l;"))
			{
				SqliteConnectionHelper.huHsJemLhVN(dbCommand3, "@g", object_1);
				SqliteConnectionHelper.huHsJemLhVN(dbCommand3, "@l", object_2);
				using IDataReader dataReader3 = dbCommand3.ExecuteReader();
				while (dataReader3.Read())
				{
					dictionary[SqliteConnectionHelper.VJpsJx8iDEu(dataReader3, 0)] = SqliteConnectionHelper.VJpsJx8iDEu(dataReader3, 1);
				}
			}
			if (dictionary.Count <= 0)
			{
				item.GeneralSettings = null;
			}
			else
			{
				BeamDetailingSettings beamDetailingSettings = new BeamDetailingSettings();
				SqliteSchemaHelper.dcCsDQwsyxA(beamDetailingSettings, dictionary);
				beamDetailingSettings.EnsureAnchorMatrixDefaultVersion();
				item.GeneralSettings = beamDetailingSettings;
			}
			return item;
		}
		return null;
	}

	private static Dictionary<string, object> gD8ntdTMj0H(object object_1, object object_2, params (string, object)[] extra)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
		{
			["group_guid"] = object_1,
			["layer"] = object_2
		};
		for (int i = 0; i < extra.Length; i++)
		{
			(string, object) tuple = extra[i];
			string item = tuple.Item1;
			object item2 = tuple.Item2;
			dictionary[item] = item2;
		}
		return dictionary;
	}

	private static void PKmntpyqdcZ(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_1, object object_2, int int_0, object object_3, List<Tuple<int, int>> list_0)
	{
		if (list_0 == null)
		{
			return;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list_0[i] != null)
			{
				SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, "INSERT INTO cfg_stirrup_item(group_guid, layer, stirrup_ord, kind, ord, item1, item2) VALUES(@g, @l, @s, @k, @o, @a, @b);", "@g", object_1, "@l", object_2, "@s", int_0, "@k", object_3, "@o", i, "@a", list_0[i].Item1, "@b", list_0[i].Item2);
			}
		}
	}

	private static void MiFnttd29JK(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_1, object object_2, int int_0, object object_3, List<int> list_0)
	{
		if (list_0 != null)
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				SqliteConnectionHelper.AZusJlqHT5m(idbConnection_0, idbTransaction_0, "INSERT INTO cfg_stirrup_item(group_guid, layer, stirrup_ord, kind, ord, item1, item2) VALUES(@g, @l, @s, @k, @o, @a, NULL);", "@g", object_1, "@l", object_2, "@s", int_0, "@k", object_3, "@o", i, "@a", list_0[i]);
			}
		}
	}

	private static List<salms83srTIWrfwo65xX> sTCntzRjiF5(IDbConnection idbConnection_0, IDbTransaction idbTransaction_0, object object_1, object object_2)
	{
		List<salms83srTIWrfwo65xX> list = new List<salms83srTIWrfwo65xX>();
		using IDbCommand dbCommand = SqliteConnectionHelper.CreateCommand(idbConnection_0, idbTransaction_0, "SELECT stirrup_ord, kind, ord, item1, item2 FROM cfg_stirrup_item WHERE group_guid = @g AND layer = @l;");
		SqliteConnectionHelper.huHsJemLhVN(dbCommand, "@g", object_1);
		SqliteConnectionHelper.huHsJemLhVN(dbCommand, "@l", object_2);
		using IDataReader dataReader = dbCommand.ExecuteReader();
		while (dataReader.Read())
		{
			list.Add(new salms83srTIWrfwo65xX
			{
				cFp3sXG2IpB = SqliteConnectionHelper.FJ0sJmv0cOB(dataReader, 0),
				Kind = SqliteConnectionHelper.VJpsJx8iDEu(dataReader, 1),
				UWi3s0mrQHN = SqliteConnectionHelper.FJ0sJmv0cOB(dataReader, 2),
				wx13s2ycs9r = SqliteConnectionHelper.FJ0sJmv0cOB(dataReader, 3),
				lKh3sfGoOTf = SqliteConnectionHelper.FJ0sJmv0cOB(dataReader, 4)
			});
		}
		return list;
	}

	internal static bool uj1yWuwsQgHuMeEfGbOZ()
	{
		return R2xGjSwswH82PKwBOVWw == null;
	}
}

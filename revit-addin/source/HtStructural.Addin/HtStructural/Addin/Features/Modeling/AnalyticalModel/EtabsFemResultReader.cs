using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public static class EtabsFemResultReader
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public cSapModel M0HG2Ne8PSP;

		public eUnits rooG2cThrQD;

		internal static _003C_003Ec__DisplayClass8_0 LoImeCIpR5KviY6BrtxE;

		internal HtVec EiiG2xciNn6(string name)
		{
			double X = 0.0;
			double Y = 0.0;
			double Z = 0.0;
			Check(M0HG2Ne8PSP.PointObj.GetCoordCartesian(name, ref X, ref Y, ref Z), "tọa độ nút");
			return new HtVec(X, Y, Z);
		}

		internal int k7iG2mK5SyS()
		{
			return M0HG2Ne8PSP.Results.Setup.DeselectAllCasesAndCombosForOutput();
		}

		internal int u2UG2jW7Y2l()
		{
			return M0HG2Ne8PSP.SetPresentUnits(rooG2cThrQD);
		}

		internal static bool VYFDnyIpJgdExGtqBtOt()
		{
			return LoImeCIpR5KviY6BrtxE == null;
		}
	}

	[CompilerGenerated]
	private static string fX2NEurntvN;

	private static object bjJbvO6pVp7MRQ5mr9Q1;

	public static string LastSummary
	{
		[CompilerGenerated]
		get
		{
			return fX2NEurntvN;
		}
		[CompilerGenerated]
		private set
		{
			fX2NEurntvN = value;
		}
	}

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void J33NESWc5Fj([MarshalAs(UnmanagedType.LPWStr)] string string_1, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid clsid, nint reserved, [MarshalAs(UnmanagedType.IUnknown)] out object obj);

	private static void Check(int code, string operation)
	{
		if (code != 0)
		{
			throw new InvalidOperationException($"ETABS: {operation} trả mã {code}.");
		}
	}

	private static double ccfNEWNxyAL(List<HtStationForce> list_0, double double_0)
	{
		if (list_0.Count != 0)
		{
			for (int i = 0; i < list_0.Count - 1; i++)
			{
				HtStationForce htStationForce = list_0[i];
				HtStationForce htStationForce2 = list_0[i + 1];
				if (!(double_0 < htStationForce.X - 1E-08) && double_0 <= htStationForce2.X + 1E-08 && htStationForce2.X - htStationForce.X > 1E-08)
				{
					return htStationForce.M3 + (htStationForce2.M3 - htStationForce.M3) * (double_0 - htStationForce.X) / (htStationForce2.X - htStationForce.X);
				}
			}
			if (Math.Abs(double_0 - list_0.Last().X) >= 1E-05)
			{
				throw new InvalidOperationException("Station ETABS nằm ngoài chiều dài thanh FEM.");
			}
			return list_0.Last().M3;
		}
		throw new InvalidOperationException("Thanh chưa có nội lực FEM.");
	}

	public static (List<BeamMomentComparisonRow>, List<AxialForceComparisonRow>) bBONE8Z8xKx(List<HtBeam> list_0, List<HtColumn> list_1, string string_1 = "UCOMBO1")
	{
		_003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals22 = new _003C_003Ec__DisplayClass8_0();
		LastSummary = "";
		J33NESWc5Fj("CSI.ETABS.API.ETABSObject", out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var obj);
		cOAPI cOAPI2 = (cOAPI)obj;
		CS_0024_003C_003E8__locals22.M0HG2Ne8PSP = cOAPI2.SapModel;
		CS_0024_003C_003E8__locals22.rooG2cThrQD = CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.GetPresentUnits();
		int NumberNames = 0;
		string[] MyName = null;
		string[] MyName2 = null;
		Check(CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.LoadCases.GetNameList(ref NumberNames, ref MyName), "danh sách case");
		Check(CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.RespCombo.GetNameList(ref NumberNames, ref MyName2), "danh sách tổ hợp");
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		string[] array = MyName ?? Array.Empty<string>();
		foreach (string text in array)
		{
			bool Selected = false;
			Check(CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.Results.Setup.GetCaseSelectedForOutput(text, ref Selected), "đọc lựa chọn case");
			if (Selected)
			{
				list.Add(text);
			}
		}
		array = MyName2 ?? Array.Empty<string>();
		foreach (string text2 in array)
		{
			bool Selected2 = false;
			Check(CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.Results.Setup.GetComboSelectedForOutput(text2, ref Selected2), "đọc lựa chọn tổ hợp");
			if (Selected2)
			{
				list2.Add(text2);
			}
		}
		List<BeamMomentComparisonRow> list3 = new List<BeamMomentComparisonRow>();
		List<AxialForceComparisonRow> list4 = new List<AxialForceComparisonRow>();
		int num = 0;
		int num2 = 0;
		try
		{
			Check(CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.SetPresentUnits(eUnits.kN_m_C), "đổi đơn vị kN-m");
			Check(CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.Results.Setup.DeselectAllCasesAndCombosForOutput(), "bỏ chọn kết quả");
			if (!Enumerable.Contains(MyName ?? Array.Empty<string>(), string_1))
			{
				if (!Enumerable.Contains(MyName2 ?? Array.Empty<string>(), string_1))
				{
					throw new InvalidOperationException("ETABS không có trường hợp/tổ hợp đúng tên '" + string_1 + "'.");
				}
				Check(CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.Results.Setup.SetComboSelectedForOutput(string_1), "chọn tổ hợp");
			}
			else
			{
				Check(CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.Results.Setup.SetCaseSelectedForOutput(string_1), "chọn case");
			}
			string[] MyName3 = null;
			Check(CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.FrameObj.GetNameList(ref NumberNames, ref MyName3), "danh sách thanh");
			List<(string, HtVec, HtVec)> list5 = new List<(string, HtVec, HtVec)>();
			array = MyName3;
			foreach (string text3 in array)
			{
				string Point = "";
				string Point2 = "";
				Check(CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.FrameObj.GetPoints(text3, ref Point, ref Point2), "nút thanh");
				list5.Add((text3, CS_0024_003C_003E8__locals22.EiiG2xciNn6(Point), CS_0024_003C_003E8__locals22.EiiG2xciNn6(Point2)));
			}
			foreach (var n3ZG23BZJ1S in (from b in list_0
				where !b.IsNullSection
				select ((string Name, HtVec A, HtVec B, HtBeam Beam, HtColumn Column))(Name: b.Name, A: new HtVec(b.N1.X, b.N1.Y, b.N1.Z), B: new HtVec(b.N2.X, b.N2.Y, b.N2.Z), Beam: b, Column: null)).Concat(list_1.Select((HtColumn htColumn) => ((string Name, HtVec A, HtVec B, HtBeam Beam, HtColumn Column))(Name: htColumn.Name, A: new HtVec(htColumn.NBot.X, htColumn.NBot.Y, htColumn.NBot.Z), B: new HtVec(htColumn.NTop.X, htColumn.NTop.Y, htColumn.NTop.Z), Beam: null, Column: htColumn))))
			{
				List<(string, HtVec, HtVec)> list6 = list5.Where(((string Name, HtVec A, HtVec B) f) =>
				{
					if (!((f.A - n3ZG23BZJ1S.A).Length >= 0.0001) && !((f.B - n3ZG23BZJ1S.B).Length >= 0.0001))
					{
						return true;
					}
					return !((f.A - n3ZG23BZJ1S.B).Length >= 0.0001) && (f.B - n3ZG23BZJ1S.A).Length < 0.0001;
				}).ToList();
				if (list6.Count == 1)
				{
					(string, HtVec, HtVec) tuple = list6[0];
					bool flag = (tuple.Item2 - n3ZG23BZJ1S.A).Length > 0.0001;
					double Ang = 0.0;
					bool Advanced = false;
					Check(CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.FrameObj.GetLocalAxes(tuple.Item1, ref Ang, ref Advanced), "trục thanh");
					if (n3ZG23BZJ1S.Beam == null || (!Advanced && !(Math.Abs(Ang) > 1E-06)))
					{
						if (n3ZG23BZJ1S.Beam != null)
						{
							HtVec[] array2 = FemElementFactory.hnXNWKj0Y98(tuple.Item3 - tuple.Item2, default);
							HtVec[] array3 = FemElementFactory.hnXNWKj0Y98(n3ZG23BZJ1S.B - n3ZG23BZJ1S.A, n3ZG23BZJ1S.Beam.LocalY);
							if (array2[1].Dot(array3[1]) < 0.999999)
							{
								num2++;
								continue;
							}
						}
						int NumberResults = 0;
						string[] Obj = null;
						string[] Elm = null;
						string[] LoadCase = null;
						string[] StepType = null;
						double[] ObjSta = null;
						double[] ElmSta = null;
						double[] StepNum = null;
						double[] P = null;
						double[] V = null;
						double[] V2 = null;
						double[] T = null;
						double[] M = null;
						double[] M2 = null;
						Check(CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.Results.FrameForce(tuple.Item1, eItemTypeElm.ObjectElm, ref NumberResults, ref Obj, ref ObjSta, ref Elm, ref ElmSta, ref LoadCase, ref StepType, ref StepNum, ref P, ref V, ref V2, ref T, ref M, ref M2), "đọc nội lực");
						if (NumberResults != 0)
						{
							if (StepType.Any((string s) => string.Equals(s, "Max", StringComparison.OrdinalIgnoreCase) || string.Equals(s, "Min", StringComparison.OrdinalIgnoreCase)))
							{
								throw new InvalidOperationException("Kết quả ETABS là bao Max/Min; chọn case tĩnh hoặc tổ hợp tuyến tính để so sánh đồng thời.");
							}
							if (StepNum.Distinct().Count() > 1)
							{
								throw new InvalidOperationException("Kết quả ETABS có nhiều bước; cần chọn cùng một bước phân tích.");
							}
							num++;
							if (n3ZG23BZJ1S.Beam == null)
							{
								list4.Add(new AxialForceComparisonRow
								{
									ColumnName = n3ZG23BZJ1S.Name + " / " + tuple.Item1,
									SolverN = n3ZG23BZJ1S.Column.N,
									EtabsN = P.Min()
								});
								continue;
							}
							HtBeam item = n3ZG23BZJ1S.Beam;
							for (int num3 = 0; num3 < NumberResults; num3++)
							{
								double num4 = ((!flag) ? ObjSta[num3] : (item.L - ObjSta[num3]));
								list3.Add(new BeamMomentComparisonRow
								{
									BeamName = $"{item.Name} / {tuple.Item1} @ {num4:F3} m",
									AxisName = item.AxisName,
									Direction = item.Dir,
									SolverMmid = ccfNEWNxyAL(item.Stations, num4),
									EtabsMmid = M2[num3]
								});
							}
						}
						else
						{
							num2++;
						}
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num2++;
				}
			}
			LastSummary = $"ETABS: ghép {num} thanh, chưa ghép {num2}; so sánh tại station thực. Chưa đối chiếu sàn.";
			if (num == 0)
			{
				throw new InvalidOperationException("Không ghép được thanh bằng hai đầu tọa độ. Kiểm tra cùng mô hình, gốc tọa độ và cách chia thanh.");
			}
			return (list3, list4);
		}
		finally
		{
			List<string> D9qG2ZDY60q = new List<string>();
			tBQNE5P2G91(() => CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.Results.Setup.DeselectAllCasesAndCombosForOutput(), "bỏ chọn");
			using (List<string>.Enumerator enumerator2 = list.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					_003C_003Ec__DisplayClass8_0 AufG2RPIM3J = CS_0024_003C_003E8__locals22;
					string c = enumerator2.Current;
					tBQNE5P2G91(() => AufG2RPIM3J.M0HG2Ne8PSP.Results.Setup.SetCaseSelectedForOutput(c), c);
				}
			}
			using (List<string>.Enumerator enumerator2 = list2.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					_003C_003Ec__DisplayClass8_0 ik8G2DiUhwg = CS_0024_003C_003E8__locals22;
					string c2 = enumerator2.Current;
					tBQNE5P2G91(() => ik8G2DiUhwg.M0HG2Ne8PSP.Results.Setup.SetComboSelectedForOutput(c2), c2);
				}
			}
			tBQNE5P2G91(() => CS_0024_003C_003E8__locals22.M0HG2Ne8PSP.SetPresentUnits(CS_0024_003C_003E8__locals22.rooG2cThrQD), "đơn vị");
			if (D9qG2ZDY60q.Count > 0)
			{
				throw new InvalidOperationException("Không khôi phục đầy đủ trạng thái ETABS: " + string.Join(", ", D9qG2ZDY60q));
			}
			void tBQNE5P2G91(Func<int> func_0, object object_1)
			{
				try
				{
					if (func_0() != 0)
					{
						D9qG2ZDY60q.Add((string)object_1);
					}
				}
				catch
				{
					D9qG2ZDY60q.Add((string)object_1);
				}
			}
		}
	}

	static EtabsFemResultReader()
	{
		fX2NEurntvN = "";
	}

	internal static bool N6MT8r6pnUMurLJadqR4()
	{
		return bjJbvO6pVp7MRQ5mr9Q1 == null;
	}
}

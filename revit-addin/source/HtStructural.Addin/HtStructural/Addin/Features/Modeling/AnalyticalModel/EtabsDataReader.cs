using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

internal class EtabsDataReader
{
	private cOAPI IGv9hIeeQwO;

	private cSapModel FHt9hykSJpA;

	[CompilerGenerated]
	private readonly List<string> eFy9hSJ81jG = new List<string>();

	internal static object V3A5wCQpUlbCcLehyZZW;

	public List<string> UnresolvedSectionBeams
	{
		[CompilerGenerated]
		get
		{
			return eFy9hSJ81jG;
		}
	}

	public void IfL9hlmCh7P(cSapModel cSapModel_1)
	{
		FHt9hykSJpA = cSapModel_1;
		IGv9hIeeQwO = null;
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void ti39hMiDOJB([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object tmm9h922ZuZ(string string_0)
	{
		try
		{
			ti39hMiDOJB(string_0, out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
			return ppunk;
		}
		catch
		{
			throw new Exception("Cannot find active object for " + string_0);
		}
	}

	public bool Connect(string softwareType = "ETABS", int? targetPid = null)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return Q6U9hx1yDp1(softwareType, targetPid);
	}

	private bool Q6U9hx1yDp1(string string_0, int? nullable_0)
	{
		try
		{
			string text = ((!(string_0 == "SAFE")) ? "CSI.ETABS.API.ETABSObject" : "CSI.SAFE.API.ETABSObject");
			object obj = null;
			if (nullable_0.HasValue)
			{
				try
				{
					Helper obj2 = new Helper();
					MethodInfo method = typeof(Helper).GetMethod("GetObjectProcess", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (method != null)
					{
						obj = method.Invoke(obj2, new object[2] { text, nullable_0.Value });
					}
				}
				catch
				{
				}
			}
			if (obj == null)
			{
				obj = tmm9h922ZuZ(text);
			}
			if (obj != null)
			{
				IGv9hIeeQwO = (cOAPI)obj;
				FHt9hykSJpA = IGv9hIeeQwO.SapModel;
				if (!FHt9hykSJpA.GetModelIsLocked())
				{
					throw new Exception($"Mô hình {string_0} đang mở khóa (Unlocked) hoặc chưa hoàn thành phân tích. Vui lòng chạy phân tích (Run Analysis) trên {string_0} để sinh kết quả nội lực trước khi kết nối.");
				}
				return true;
			}
			throw new Exception($"Không thể kết nối đến thư viện {string_0} API đang mở. Hãy chắc chắn rằng {string_0} đang chạy.");
		}
		catch (Exception ex)
		{
			if (ex.Message.Contains("Unlock") || ex.Message.Contains("phân tích"))
			{
				throw;
			}
			throw new Exception($"Không thể kết nối đến thư viện {string_0} API đang mở. Hãy chắc chắn rằng {string_0} đang chạy.\nChi tiết: " + ex.Message);
		}
	}

	public (List<double>, List<string>, List<double>, List<string>) bhO9hmlEqu9()
	{
		List<double> list = new List<double>();
		List<string> list2 = new List<string>();
		List<double> list3 = new List<double>();
		List<string> list4 = new List<string>();
		if (FHt9hykSJpA != null)
		{
			try
			{
				(List<double>, List<string>, List<double>, List<string>) tuple = POP9hj4P4dk(FHt9hykSJpA);
				if (tuple.Item1.Count > 0 || tuple.Item3.Count > 0)
				{
					return (tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4);
				}
			}
			catch
			{
			}
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				FHt9hykSJpA.GridSys.GetNameList(ref NumberNames, ref MyName);
				if (NumberNames == 0 || MyName == null)
				{
					return (list, list2, list3, list4);
				}
				string name = MyName[0];
				double Xo = 0.0;
				double Yo = 0.0;
				double RZ = 0.0;
				string GridSysType = "";
				int NumXLines = 0;
				int NumYLines = 0;
				string[] GridLineIDX = null;
				string[] BubbleLocX = null;
				double[] OrdinateX = null;
				double[] OrdinateY = null;
				bool[] VisibleX = null;
				bool[] VisibleY = null;
				string[] GridLineIDY = null;
				string[] BubbleLocY = null;
				if (FHt9hykSJpA.GridSys.GetGridSys_2(name, ref Xo, ref Yo, ref RZ, ref GridSysType, ref NumXLines, ref NumYLines, ref GridLineIDX, ref GridLineIDY, ref OrdinateX, ref OrdinateY, ref VisibleX, ref VisibleY, ref BubbleLocX, ref BubbleLocY) != 0)
				{
					return (list, list2, list3, list4);
				}
				double num = Math.Cos(RZ * Math.PI / 180.0);
				List<(double, string)> list5 = new List<(double, string)>();
				if (NumXLines > 0 && OrdinateX != null)
				{
					for (int i = 0; i < NumXLines; i++)
					{
						bool num2 = VisibleX == null || i >= VisibleX.Length || VisibleX[i];
						bool flag = GridLineIDY == null || i >= GridLineIDY.Length || (!string.IsNullOrEmpty(GridLineIDY[i]) && !string.Equals(GridLineIDY[i], "None", StringComparison.OrdinalIgnoreCase));
						if (num2 && flag)
						{
							list5.Add((Xo + OrdinateX[i] * num, (GridLineIDX != null && i < GridLineIDX.Length) ? GridLineIDX[i] : (i + 1).ToString()));
						}
					}
				}
				List<(double, string)> list6 = new List<(double, string)>();
				if (NumYLines > 0 && OrdinateY != null)
				{
					for (int j = 0; j < NumYLines; j++)
					{
						bool num3 = VisibleY == null || j >= VisibleY.Length || VisibleY[j];
						bool flag2 = BubbleLocY == null || j >= BubbleLocY.Length || (!string.IsNullOrEmpty(BubbleLocY[j]) && !string.Equals(BubbleLocY[j], "None", StringComparison.OrdinalIgnoreCase));
						if (num3 && flag2)
						{
							list6.Add((Yo + OrdinateY[j] * num, (BubbleLocX != null && j < BubbleLocX.Length) ? BubbleLocX[j] : ((char)(65 + j)).ToString()));
						}
					}
				}
				foreach (var item in from p in list5.GroupBy(((double Pos, string Name) p) => Math.Round(p.Pos, 3)).Select((IGrouping<double, (double Pos, string Name)> g) => g.First())
					orderby p.Pos
					select p)
				{
					list.Add(item.Pos);
					list2.Add(item.Name);
				}
				foreach (var item2 in from p in list6.GroupBy(((double Pos, string Name) p) => Math.Round(p.Pos, 3)).Select((IGrouping<double, (double Pos, string Name)> g) => g.First())
					orderby p.Pos
					select p)
				{
					list3.Add(item2.Pos);
					list4.Add(item2.Name);
				}
			}
			catch
			{
			}
			return (list, list2, list3, list4);
		}
		return (list, list2, list3, list4);
	}

	private static (List<double>, List<string>, List<double>, List<string>) POP9hj4P4dk(cSapModel cSapModel_1)
	{
		List<double> list = new List<double>();
		List<string> list2 = new List<string>();
		List<double> list3 = new List<double>();
		List<string> list4 = new List<string>();
		int NumberTables = 0;
		string[] TableKey = null;
		string[] TableName = null;
		int[] ImportType = null;
		cSapModel_1.DatabaseTables.GetAvailableTables(ref NumberTables, ref TableKey, ref TableName, ref ImportType);
		if (TableKey == null || NumberTables == 0)
		{
			return (list, list2, list3, list4);
		}
		string text = null;
		string[] array = TableKey;
		foreach (string text2 in array)
		{
			if (text2.IndexOf("Grid", StringComparison.OrdinalIgnoreCase) >= 0 && text2.IndexOf("Line", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				text = text2;
				break;
			}
		}
		if (text == null)
		{
			text = TableKey.FirstOrDefault((string t) => t.IndexOf("Grid", StringComparison.OrdinalIgnoreCase) >= 0 && t.IndexOf("Defin", StringComparison.OrdinalIgnoreCase) >= 0);
		}
		if (text == null)
		{
			text = TableKey.FirstOrDefault((string t) => t.IndexOf("Grid", StringComparison.OrdinalIgnoreCase) >= 0);
		}
		if (text != null)
		{
			string[] FieldKeyList = new string[0];
			int TableVersion = 0;
			int NumberRecords = 0;
			string[] FieldsKeysIncluded = null;
			string[] TableData = null;
			if (cSapModel_1.DatabaseTables.GetTableForDisplayArray(text, ref FieldKeyList, "All", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || NumberRecords == 0 || FieldsKeysIncluded == null || TableData == null)
			{
				return (list, list2, list3, list4);
			}
			int num = FieldsKeysIncluded.Length;
			int num2 = -1;
			int num3 = -1;
			int num4 = -1;
			int num5 = -1;
			for (int num6 = 0; num6 < FieldsKeysIncluded.Length; num6++)
			{
				string text3 = FieldsKeysIncluded[num6];
				if (num2 < 0 && (text3.Equals("ID", StringComparison.OrdinalIgnoreCase) || text3.Equals("Grid ID", StringComparison.OrdinalIgnoreCase) || text3.Equals("Line ID", StringComparison.OrdinalIgnoreCase)))
				{
					num2 = num6;
				}
				if (num3 < 0 && (text3.IndexOf("Type", StringComparison.OrdinalIgnoreCase) >= 0 || text3.Equals("Direction", StringComparison.OrdinalIgnoreCase) || text3.Equals("Axis", StringComparison.OrdinalIgnoreCase)))
				{
					num3 = num6;
				}
				if (num4 < 0 && text3.IndexOf("Ordinate", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					num4 = num6;
				}
				if (num5 < 0 && (text3.IndexOf("Visible", StringComparison.OrdinalIgnoreCase) >= 0 || text3.IndexOf("Show", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					num5 = num6;
				}
			}
			if (num2 < 0 || num3 < 0 || num4 < 0)
			{
				return (list, list2, list3, list4);
			}
			List<(double, string)> list5 = new List<(double, string)>();
			List<(double, string)> list6 = new List<(double, string)>();
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			for (int num7 = 0; num7 < NumberRecords; num7++)
			{
				string item = TableData[num7 * num + num2] ?? "";
				string text4 = TableData[num7 * num + num3] ?? "";
				string s = TableData[num7 * num + num4] ?? "0";
				string text5 = ((num5 < 0) ? "Yes" : (TableData[num7 * num + num5] ?? "Yes"));
				if (text5.Equals("No", StringComparison.OrdinalIgnoreCase) || text5.Equals("False", StringComparison.OrdinalIgnoreCase) || text5.Equals("None", StringComparison.OrdinalIgnoreCase) || !double.TryParse(s, NumberStyles.Any, invariantCulture, out var result))
				{
					continue;
				}
				if (!text4.StartsWith("X", StringComparison.OrdinalIgnoreCase))
				{
					if (text4.StartsWith("Y", StringComparison.OrdinalIgnoreCase))
					{
						list6.Add((result, item));
					}
				}
				else
				{
					list5.Add((result, item));
				}
			}
			foreach (var item2 in from p in list5.GroupBy(((double Pos, string Name) p) => Math.Round(p.Pos, 3)).Select((IGrouping<double, (double Pos, string Name)> g) => g.First())
				orderby p.Pos
				select p)
			{
				list.Add(item2.Pos);
				list2.Add(item2.Name);
			}
			foreach (var item3 in from p in list6.GroupBy(((double Pos, string Name) p) => Math.Round(p.Pos, 3)).Select((IGrouping<double, (double Pos, string Name)> g) => g.First())
				orderby p.Pos
				select p)
			{
				list3.Add(item3.Pos);
				list4.Add(item3.Name);
			}
			return (list, list2, list3, list4);
		}
		return (list, list2, list3, list4);
	}

	public string Oif9hNuYd52()
	{
		try
		{
			if (FHt9hykSJpA == null)
			{
				return "Chưa kết nối";
			}
			string modelFilename = FHt9hykSJpA.GetModelFilename();
			return string.IsNullOrEmpty(modelFilename) ? "Chưa lưu file" : Path.GetFileName(modelFilename);
		}
		catch
		{
			return "Unknown_File.EDB";
		}
	}

	public List<string> NY99hcnEcYv()
	{
		List<string> list = new List<string>();
		if (FHt9hykSJpA != null)
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (FHt9hykSJpA.RespCombo.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
			{
				list.AddRange(MyName);
			}
			return (from x in list.Where((string x) => !string.IsNullOrWhiteSpace(x)).Distinct()
				orderby x
				select x).ToList();
		}
		return list;
	}

	public List<string> EHn9hToBn1s()
	{
		if (FHt9hykSJpA != null)
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (FHt9hykSJpA.Story.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null)
			{
				return new List<string>();
			}
			return MyName.ToList();
		}
		return new List<string>();
	}

	public List<string> US29h3RKT0v()
	{
		List<string> list = new List<string>();
		if (FHt9hykSJpA != null)
		{
			try
			{
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				if (FHt9hykSJpA.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName) == 0 && NumberItems > 0)
				{
					for (int i = 0; i < NumberItems; i++)
					{
						if (ObjectType[i] == 14)
						{
							list.Add(ObjectName[i]);
						}
					}
				}
			}
			catch
			{
			}
			return list;
		}
		return list;
	}

	public List<EtabsForceResult> DWw9hZptrDl()
	{
		List<EtabsForceResult> list = new List<EtabsForceResult>();
		if (FHt9hykSJpA != null)
		{
			try
			{
				FHt9hykSJpA.SetPresentUnits(eUnits.kN_m_C);
				int NumberNames = 0;
				string[] MyName = null;
				FHt9hykSJpA.RespCombo.GetNameList(ref NumberNames, ref MyName);
				if (MyName != null)
				{
					string[] array = MyName;
					foreach (string name in array)
					{
						try
						{
							FHt9hykSJpA.Results.Setup.SetComboSelectedForOutput(name);
						}
						catch
						{
						}
					}
					try
					{
						FHt9hykSJpA.DatabaseTables.SetLoadCombinationsSelectedForDisplay(ref MyName);
					}
					catch
					{
					}
				}
				int NumberNames2 = 0;
				string[] MyName2 = null;
				FHt9hykSJpA.LoadCases.GetNameList(ref NumberNames2, ref MyName2);
				if (MyName2 != null && MyName2.Length != 0)
				{
					try
					{
						FHt9hykSJpA.DatabaseTables.SetLoadCasesSelectedForDisplay(ref MyName2);
					}
					catch
					{
					}
				}
				string[] FieldKeyList = new string[0];
				string groupName = "";
				int TableVersion = 0;
				string[] FieldsKeysIncluded = null;
				int NumberRecords = 0;
				string[] TableData = null;
				try
				{
					if (FHt9hykSJpA.DatabaseTables.GetTableForDisplayArray("Strip Forces", ref FieldKeyList, groupName, ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || TableData == null || NumberRecords == 0)
					{
						throw new Exception("Không có dữ liệu trong bảng 'Strip Forces'. Hãy đảm bảo ETABS đã hoàn thành phân tích (Run Analysis).");
					}
					Dictionary<string, (double, double, double, double, string, string, string, string, string, double, double, double)> dictionary = new Dictionary<string, (double, double, double, double, string, string, string, string, string, double, double, double)>();
					int num = FieldsKeysIncluded.Length;
					int num2 = u9C9hw1xgGm(FieldsKeysIncluded, "Story");
					int num3 = u9C9hw1xgGm(FieldsKeysIncluded, "StripObject", "Strip");
					int num4 = u9C9hw1xgGm(FieldsKeysIncluded, "Station", "Loc", "StationLoc");
					int num5 = u9C9hw1xgGm(FieldsKeysIncluded, "OutputCase", "Output Case");
					int num6 = u9C9hw1xgGm(FieldsKeysIncluded, "StepType", "Step Type");
					int num7 = u9C9hw1xgGm(FieldsKeysIncluded, "M3");
					int num8 = u9C9hw1xgGm(FieldsKeysIncluded, "V2");
					int num9 = u9C9hw1xgGm(FieldsKeysIncluded, "Width", "CutWidth", "Cut Width", "Strip Width", "StripWidth");
					int num10 = u9C9hw1xgGm(FieldsKeysIncluded, "GlobalX", "Global X");
					int num11 = u9C9hw1xgGm(FieldsKeysIncluded, "GlobalY", "Global Y");
					if (num3 < 0 || num7 < 0)
					{
						string text = string.Join(", ", FieldsKeysIncluded);
						throw new Exception("Bang 'Strip Forces' cua ETABS bi thieu cot Strip hoac M3.\nCac cot API tra ve: " + text);
					}
					if (num4 < 0)
					{
						string text2 = string.Join(", ", FieldsKeysIncluded);
						throw new Exception("Bảng 'Strip Forces' của ETABS bị thiếu cột Vị trí (Station).\nCác cột API trả về: " + text2);
					}
					if (num5 < 0)
					{
						string text3 = string.Join(", ", FieldsKeysIncluded);
						throw new Exception("Bang 'Strip Forces' cua ETABS bi thieu cot OutputCase/Output Case.\nCac cot API tra ve: " + text3);
					}
					for (int j = 0; j < NumberRecords; j++)
					{
						int num12 = j * num;
						string item = "";
						if (num2 >= 0)
						{
							item = TableData[num12 + num2];
						}
						string text4 = "";
						if (num5 >= 0)
						{
							text4 = TableData[num12 + num5];
						}
						string text5 = "";
						if (num6 >= 0)
						{
							text5 = TableData[num12 + num6];
						}
						string text6 = ((!string.IsNullOrEmpty(text5)) ? (text4 + " (" + text5 + ")") : text4);
						string text7 = TableData[num12 + num3];
						double result = 0.0;
						if (num4 >= 0)
						{
							string s = TableData[num12 + num4];
							if (!double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
							{
								double.TryParse(s, out result);
							}
						}
						string key = $"{text7}::{Math.Round(result, 3)}::{text4}";
						double result2 = 0.0;
						string s2 = TableData[num12 + num7];
						if (!double.TryParse(s2, NumberStyles.Any, CultureInfo.InvariantCulture, out result2))
						{
							double.TryParse(s2, out result2);
						}
						double result3 = 0.0;
						if (num8 >= 0)
						{
							string s3 = TableData[num12 + num8];
							if (!double.TryParse(s3, NumberStyles.Any, CultureInfo.InvariantCulture, out result3))
							{
								double.TryParse(s3, out result3);
							}
						}
						double result4 = 1.0;
						if (num9 >= 0)
						{
							string s4 = TableData[num12 + num9];
							if (!double.TryParse(s4, NumberStyles.Any, CultureInfo.InvariantCulture, out result4))
							{
								double.TryParse(s4, out result4);
							}
						}
						double result5 = 0.0;
						if (num10 >= 0)
						{
							string s5 = TableData[num12 + num10];
							if (!double.TryParse(s5, NumberStyles.Any, CultureInfo.InvariantCulture, out result5))
							{
								double.TryParse(s5, out result5);
							}
						}
						double result6 = 0.0;
						if (num11 >= 0)
						{
							string s6 = TableData[num12 + num11];
							if (!double.TryParse(s6, NumberStyles.Any, CultureInfo.InvariantCulture, out result6))
							{
								double.TryParse(s6, out result6);
							}
						}
						if (dictionary.ContainsKey(key))
						{
							(double, double, double, double, string, string, string, string, string, double, double, double) tuple = dictionary[key];
							var (item2, _, _, _, item3, _, _, _, _, _, _, _) = tuple;
							if (!(result2 >= tuple.Item1))
							{
								item2 = result2;
								item3 = text6;
							}
							double item4 = tuple.Item2;
							string item5 = tuple.Item6;
							if (!(result2 <= tuple.Item2))
							{
								item4 = result2;
								item5 = text6;
							}
							double item6 = Math.Max(Math.Abs(tuple.Item3), Math.Abs(result3));
							dictionary[key] = (item2, item4, item6, tuple.Item4, item3, item5, tuple.Item7, tuple.Item8, tuple.Item9, tuple.Item10, tuple.Item11, tuple.Item12);
						}
						else
						{
							dictionary[key] = (result2, result2, result3, result4, text6, text6, item, text7, text4, result, result5, result6);
						}
					}
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					foreach (string key2 in dictionary.Keys)
					{
						string item7 = dictionary[key2].Item7;
						string item8 = dictionary[key2].Item8;
						if (!string.IsNullOrEmpty(item8) && !string.IsNullOrEmpty(item7))
						{
							dictionary2[item8] = item7;
						}
					}
					Dictionary<string, double> dictionary3 = KfF9hRFhQSE(dictionary2);
					Dictionary<string, (double, double, double, double, double, double, double)> dictionary4 = J4Y9hPUU4CI();
					foreach (string key3 in dictionary.Keys)
					{
						(double, double, double, double, string, string, string, string, string, double, double, double) tuple3 = dictionary[key3];
						double stripThickness = ((!dictionary3.ContainsKey(tuple3.Item8)) ? 200.0 : dictionary3[tuple3.Item8]);
						EtabsForceResult etabsForceResult = new EtabsForceResult
						{
							StripName = tuple3.Item8,
							Story = tuple3.Item7,
							ComboName = tuple3.Item9,
							TopComboName = tuple3.Item5,
							BotComboName = tuple3.Item6,
							Direction = "X",
							StripWidth = Math.Round(tuple3.Item4, 3),
							StripThickness = stripThickness,
							PositiveMoment = Math.Round(tuple3.Item2, 2),
							NegativeMoment = Math.Round(tuple3.Item1, 2),
							Station = Math.Round(tuple3.Item10, 3),
							StationX = Math.Round(tuple3.Item11, 4),
							StationY = Math.Round(tuple3.Item12, 4)
						};
						if (dictionary4.TryGetValue(tuple3.Item8, out var value))
						{
							etabsForceResult.StartX = value.Item1;
							etabsForceResult.StartY = value.Item2;
							etabsForceResult.MidX = value.Item3;
							etabsForceResult.MidY = value.Item4;
							etabsForceResult.EndX = value.Item5;
							etabsForceResult.EndY = value.Item6;
							etabsForceResult.MidZ = value.Item7;
							double num13 = Math.Abs(value.Item5 - value.Item1);
							double num14 = Math.Abs(value.Item6 - value.Item2);
							etabsForceResult.Direction = ((num13 < num14) ? "Y" : "X");
							etabsForceResult.Length = Math.Round(Math.Sqrt(Math.Pow(num13, 2.0) + Math.Pow(num14, 2.0)), 3);
							if (Math.Abs(etabsForceResult.StationX) < 0.0001 && Math.Abs(etabsForceResult.StationY) < 0.0001 && etabsForceResult.Length > 0.0)
							{
								double val = etabsForceResult.Station / etabsForceResult.Length;
								val = Math.Max(0.0, Math.Min(1.0, val));
								etabsForceResult.StationX = Math.Round(value.Item1 + val * (value.Item5 - value.Item1), 4);
								etabsForceResult.StationY = Math.Round(value.Item2 + val * (value.Item6 - value.Item2), 4);
							}
						}
						list.Add(etabsForceResult);
					}
					if (list.Count == 0)
					{
						throw new Exception("Không tìm thấy dữ liệu nội lực Strip nào trong bảng 'Strip Forces'. Hãy chắc chắn bạn đã chạy Analyze và thiết lập tổ hợp đúng.");
					}
					try
					{
						HashSet<string> D8WDcfJLjds = new HashSet<string>(list.Select((EtabsForceResult r) => r.ComboName), StringComparer.OrdinalIgnoreCase);
						string[] array2 = MyName?.Where((string c) => !D8WDcfJLjds.Contains(c)).ToArray();
						if (array2 != null && array2.Length != 0)
						{
							List<EtabsForceResult> list2 = Mwb9hQk981a(list, array2, dictionary3, dictionary4);
							if (list2.Count > 0)
							{
								list.AddRange(list2);
							}
						}
					}
					catch
					{
					}
				}
				catch (Exception ex)
				{
					throw new Exception(ex.Message);
				}
			}
			catch (Exception ex2)
			{
				throw new Exception("Lỗi trong quá trình thao tác ETABS: " + ex2.Message);
			}
			return list;
		}
		return list;
	}

	private Dictionary<string, (double, double, double, double, double, double, double)> J4Y9hPUU4CI()
	{
		Dictionary<string, (double, double, double, double, double, double, double)> dictionary = new Dictionary<string, (double, double, double, double, double, double, double)>();
		if (FHt9hykSJpA != null)
		{
			try
			{
				string[] FieldKeyList = new string[0];
				string groupName = "";
				int TableVersion = 0;
				string[] FieldsKeysIncluded = null;
				int NumberRecords = 0;
				string[] TableData = null;
				string[] array = new string[4] { "Strip Object Connectivity", "Design Strip Object Connectivity", "Slab Strip Object Connectivity", "Strip Connectivity" };
				int num = -1;
				string[] array2 = array;
				foreach (string tableKey in array2)
				{
					num = FHt9hykSJpA.DatabaseTables.GetTableForDisplayArray(tableKey, ref FieldKeyList, groupName, ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData);
					if (num == 0 && NumberRecords > 0 && TableData != null && FieldsKeysIncluded != null)
					{
						break;
					}
				}
				if (num != 0 || NumberRecords == 0 || TableData == null || FieldsKeysIncluded == null)
				{
					return dictionary;
				}
				int num2 = FieldsKeysIncluded.Length;
				int num3 = u9C9hw1xgGm(FieldsKeysIncluded, "Name", "StripObject", "Strip Object", "Strip");
				if (num3 < 0)
				{
					return dictionary;
				}
				Dictionary<string, List<(double, double, double)>> dictionary2 = new Dictionary<string, List<(double, double, double)>>();
				List<int> list = new List<int>();
				for (int j = 0; j < num2; j++)
				{
					string text = FieldsKeysIncluded[j];
					if ((text.IndexOf("Point", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Pt", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Joint", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Jt", StringComparison.OrdinalIgnoreCase) >= 0) && j != num3)
					{
						list.Add(j);
					}
				}
				if (list.Count == 0)
				{
					int num4 = u9C9hw1xgGm(FieldsKeysIncluded, "Point1", "Pt1", "StartPoint", "Start Point", "UniqueJtI", "JointI", "Joint I");
					int num5 = u9C9hw1xgGm(FieldsKeysIncluded, "Point2", "Pt2", "EndPoint", "End Point", "UniqueJtJ", "JointJ", "Joint J");
					if (num4 >= 0)
					{
						list.Add(num4);
					}
					if (num5 >= 0)
					{
						list.Add(num5);
					}
				}
				for (int k = 0; k < NumberRecords; k++)
				{
					try
					{
						int num6 = k * num2;
						string key = TableData[num6 + num3];
						if (!dictionary2.ContainsKey(key))
						{
							dictionary2[key] = new List<(double, double, double)>();
						}
						foreach (int item4 in list)
						{
							string text2 = TableData[num6 + item4];
							if (!string.IsNullOrEmpty(text2))
							{
								double X = 0.0;
								double Y = 0.0;
								double Z = 0.0;
								if (FHt9hykSJpA.PointObj.GetCoordCartesian(text2, ref X, ref Y, ref Z) == 0)
								{
									dictionary2[key].Add((X, Y, Z));
								}
							}
						}
					}
					catch
					{
					}
				}
				foreach (KeyValuePair<string, List<(double, double, double)>> item5 in dictionary2)
				{
					string key2 = item5.Key;
					List<(double, double, double)> value = item5.Value;
					if (value.Count == 0)
					{
						continue;
					}
					if (value.Count > 2)
					{
						double num7 = -1.0;
						int index = 0;
						int index2 = 0;
						for (int l = 0; l < value.Count; l++)
						{
							for (int m = l + 1; m < value.Count; m++)
							{
								double num8 = Math.Pow(value[l].Item1 - value[m].Item1, 2.0) + Math.Pow(value[l].Item2 - value[m].Item2, 2.0);
								if (!(num8 <= num7))
								{
									num7 = num8;
									index = l;
									index2 = m;
								}
							}
						}
						(double, double, double) tuple = value[index];
						(double, double, double) tuple2 = value[index2];
						if (!(tuple.Item1 <= tuple2.Item1 + 0.0001) || (Math.Abs(tuple.Item1 - tuple2.Item1) < 0.0001 && tuple.Item2 > tuple2.Item2))
						{
							(double, double, double) tuple3 = tuple;
							tuple = tuple2;
							tuple2 = tuple3;
						}
						double item = (tuple.Item1 + tuple2.Item1) / 2.0;
						double item2 = (tuple.Item2 + tuple2.Item2) / 2.0;
						double item3 = (tuple.Item3 + tuple2.Item3) / 2.0;
						dictionary[key2] = (tuple.Item1, tuple.Item2, item, item2, tuple2.Item1, tuple2.Item2, item3);
					}
					else
					{
						(double, double, double) tuple4 = value[0];
						(double, double, double) tuple5 = value[value.Count - 1];
						dictionary[key2] = (tuple4.Item1, tuple4.Item2, (tuple4.Item1 + tuple5.Item1) / 2.0, (tuple4.Item2 + tuple5.Item2) / 2.0, tuple5.Item1, tuple5.Item2, (tuple4.Item3 + tuple5.Item3) / 2.0);
					}
				}
			}
			catch
			{
			}
			return dictionary;
		}
		return dictionary;
	}

	private Dictionary<string, double> KfF9hRFhQSE(Dictionary<string, string> dictionary_0)
	{
		Dictionary<string, double> dictionary = new Dictionary<string, double>();
		if (FHt9hykSJpA != null)
		{
			try
			{
				Dictionary<string, double> dictionary2 = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
				FN19hDYFDMd(dictionary2);
				if (dictionary2.Count == 0)
				{
					gCr9hbcpTxs(dictionary2);
				}
				if (dictionary2.Count == 0)
				{
					return dictionary;
				}
				int NumberNames = 0;
				string[] MyName = null;
				if (FHt9hykSJpA.AreaObj.GetNameList(ref NumberNames, ref MyName) != 0 || NumberNames == 0 || MyName == null)
				{
					return dictionary;
				}
				Dictionary<string, double> dictionary3 = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
				List<(string, double, List<(double, double)>, double, double, string)> list = new List<(string, double, List<(double, double)>, double, double, string)>();
				string[] array = MyName;
				foreach (string text in array)
				{
					try
					{
						string PropName = "";
						FHt9hykSJpA.AreaObj.GetProperty(text, ref PropName);
						if (string.IsNullOrEmpty(PropName) || PropName.Equals("None", StringComparison.OrdinalIgnoreCase))
						{
							continue;
						}
						double value = 0.0;
						if (!dictionary2.TryGetValue(PropName, out value) || !(value > 0.0))
						{
							continue;
						}
						string text2 = OJR9hvmPkS1(text);
						if (!string.IsNullOrEmpty(text2) && (!dictionary3.ContainsKey(text2) || value > dictionary3[text2]))
						{
							dictionary3[text2] = value;
						}
						int NumberPoints = 0;
						string[] Point = null;
						if (FHt9hykSJpA.AreaObj.GetPoints(text, ref NumberPoints, ref Point) != 0 || NumberPoints <= 0 || Point == null)
						{
							continue;
						}
						List<(double, double)> list2 = new List<(double, double)>();
						double num = double.MaxValue;
						double num2 = double.MinValue;
						string[] array2 = Point;
						foreach (string name in array2)
						{
							double X = 0.0;
							double Y = 0.0;
							double Z = 0.0;
							if (FHt9hykSJpA.PointObj.GetCoordCartesian(name, ref X, ref Y, ref Z) == 0)
							{
								list2.Add((X, Y));
								if (!(Z >= num))
								{
									num = Z;
								}
								if (Z > num2)
								{
									num2 = Z;
								}
							}
						}
						if (list2.Count >= 3)
						{
							list.Add((text, value, list2, num, num2, text2));
						}
					}
					catch
					{
					}
				}
				try
				{
					arU9hBmy0f1(list, dictionary);
				}
				catch
				{
				}
				foreach (KeyValuePair<string, string> item in dictionary_0)
				{
					string key = item.Key;
					string value2 = item.Value;
					if (dictionary.ContainsKey(key))
					{
						continue;
					}
					if (string.IsNullOrEmpty(value2) || !dictionary3.ContainsKey(value2))
					{
						if (dictionary3.Count <= 0)
						{
							continue;
						}
						string text3 = null;
						foreach (string key2 in dictionary3.Keys)
						{
							string text4 = xQg9hhXnNp1(value2);
							string text5 = xQg9hhXnNp1(key2);
							if (!string.IsNullOrEmpty(text4) && !string.IsNullOrEmpty(text5) && text4 == text5)
							{
								text3 = key2;
								break;
							}
						}
						if (text3 == null)
						{
							dictionary[key] = dictionary3.Values.Max();
						}
						else
						{
							dictionary[key] = dictionary3[text3];
						}
					}
					else
					{
						dictionary[key] = dictionary3[value2];
					}
				}
			}
			catch (Exception)
			{
			}
			return dictionary;
		}
		return dictionary;
	}

	private string Fqh9hJ4E77n(double double_0)
	{
		try
		{
			int NumberStories = 0;
			double BaseElevation = 0.0;
			string[] StoryNames = null;
			double[] StoryElevations = null;
			double[] StoryHeights = null;
			bool[] IsMasterStory = null;
			string[] SimilarToStory = null;
			bool[] SpliceAbove = null;
			double[] SpliceHeight = null;
			int[] color = null;
			if (FHt9hykSJpA.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && NumberStories > 0)
			{
				string result = StoryNames[0];
				double num = double.MaxValue;
				for (int i = 0; i < NumberStories; i++)
				{
					double num2 = Math.Abs(double_0 - StoryElevations[i]);
					if (!(num2 >= num))
					{
						num = num2;
						result = StoryNames[i];
					}
				}
				if (num < 1.0)
				{
					return result;
				}
			}
		}
		catch
		{
		}
		return "";
	}

	private void FN19hDYFDMd(Dictionary<string, double> dictionary_0)
	{
		try
		{
			string[] FieldKeyList = new string[0];
			string groupName = "";
			int TableVersion = 0;
			string[] FieldsKeysIncluded = null;
			int NumberRecords = 0;
			string[] TableData = null;
			string[] array = new string[4] { "Slab Section Property Definitions", "Slab Property Definitions", "Shell Section Property Definitions", "Area Section Properties" };
			foreach (string tableKey in array)
			{
				if (FHt9hykSJpA.DatabaseTables.GetTableForDisplayArray(tableKey, ref FieldKeyList, groupName, ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData) != 0 || NumberRecords <= 0 || TableData == null || FieldsKeysIncluded == null)
				{
					continue;
				}
				int num = FieldsKeysIncluded.Length;
				int num2 = u9C9hw1xgGm(FieldsKeysIncluded, "Name", "Section");
				int num3 = u9C9hw1xgGm(FieldsKeysIncluded, "Thickness", "Depth", "SlabThickness", "Slab Thickness", "t");
				if (num2 < 0 || num3 < 0)
				{
					continue;
				}
				for (int j = 0; j < NumberRecords; j++)
				{
					int num4 = j * num;
					string text = TableData[num4 + num2];
					string text2 = TableData[num4 + num3];
					if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2) && double.TryParse(text2, out var result) && result > 0.0)
					{
						double value = Math.Round(result * 1000.0, 0);
						dictionary_0[text] = value;
					}
				}
				if (dictionary_0.Count > 0)
				{
					break;
				}
			}
		}
		catch
		{
		}
	}

	private void gCr9hbcpTxs(Dictionary<string, double> dictionary_0)
	{
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			if (FHt9hykSJpA.PropArea.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null)
			{
				return;
			}
			string[] array = MyName;
			foreach (string text in array)
			{
				try
				{
					eSlabType SlabType = eSlabType.Slab;
					eShellType ShellType = (eShellType)0;
					string MatProp = "";
					double Thickness = 0.0;
					int color = 0;
					string notes = "";
					string GUID = "";
					if (FHt9hykSJpA.PropArea.GetSlab(text, ref SlabType, ref ShellType, ref MatProp, ref Thickness, ref color, ref notes, ref GUID) == 0 && Thickness > 0.0)
					{
						dictionary_0[text] = Math.Round(Thickness * 1000.0, 0);
					}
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

	private string OJR9hvmPkS1(string string_0)
	{
		try
		{
			string Label = "";
			string Story = "";
			if (FHt9hykSJpA.AreaObj.GetLabelFromName(string_0, ref Label, ref Story) == 0 && !string.IsNullOrEmpty(Story))
			{
				return Story;
			}
		}
		catch
		{
		}
		try
		{
			int NumberPoints = 0;
			string[] Point = null;
			if (FHt9hykSJpA.AreaObj.GetPoints(string_0, ref NumberPoints, ref Point) == 0 && NumberPoints > 0 && Point != null)
			{
				double num = 0.0;
				int num2 = 0;
				string[] array = Point;
				foreach (string name in array)
				{
					double X = 0.0;
					double Y = 0.0;
					double Z = 0.0;
					if (FHt9hykSJpA.PointObj.GetCoordCartesian(name, ref X, ref Y, ref Z) == 0)
					{
						num += Z;
						num2++;
					}
				}
				if (num2 > 0)
				{
					return Fqh9hJ4E77n(num / (double)num2);
				}
			}
		}
		catch
		{
		}
		return "";
	}

	private void arU9hBmy0f1(List<(string, double, List<(double, double)>, double, double, string)> list_1, Dictionary<string, double> dictionary_0)
	{
		string[] FieldKeyList = new string[0];
		string groupName = "";
		int TableVersion = 0;
		string[] FieldsKeysIncluded = null;
		int NumberRecords = 0;
		string[] TableData = null;
		string[] array = new string[4] { "Strip Object Connectivity", "Design Strip Object Connectivity", "Slab Strip Object Connectivity", "Strip Connectivity" };
		int num = -1;
		string[] array2 = array;
		foreach (string tableKey in array2)
		{
			num = FHt9hykSJpA.DatabaseTables.GetTableForDisplayArray(tableKey, ref FieldKeyList, groupName, ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData);
			if (num == 0 && NumberRecords > 0 && TableData != null && FieldsKeysIncluded != null)
			{
				break;
			}
		}
		if (num != 0 || NumberRecords == 0 || TableData == null || FieldsKeysIncluded == null)
		{
			return;
		}
		int num2 = FieldsKeysIncluded.Length;
		int num3 = u9C9hw1xgGm(FieldsKeysIncluded, "Name", "StripObject", "Strip Object", "Strip");
		int num4 = u9C9hw1xgGm(FieldsKeysIncluded, "Point1", "Pt1", "StartPoint", "Start Point", "UniqueJtI", "JointI", "Joint I");
		int num5 = u9C9hw1xgGm(FieldsKeysIncluded, "Point2", "Pt2", "EndPoint", "End Point", "UniqueJtJ", "JointJ", "Joint J");
		if (num3 < 0 || num4 < 0 || num5 < 0)
		{
			return;
		}
		for (int j = 0; j < NumberRecords; j++)
		{
			try
			{
				int num6 = j * num2;
				string key = TableData[num6 + num3];
				if (dictionary_0.ContainsKey(key))
				{
					continue;
				}
				string name = TableData[num6 + num4];
				string name2 = TableData[num6 + num5];
				double X = 0.0;
				double Y = 0.0;
				double Z = 0.0;
				double X2 = 0.0;
				double Y2 = 0.0;
				double Z2 = 0.0;
				if (FHt9hykSJpA.PointObj.GetCoordCartesian(name, ref X, ref Y, ref Z) != 0 || FHt9hykSJpA.PointObj.GetCoordCartesian(name2, ref X2, ref Y2, ref Z2) != 0)
				{
					continue;
				}
				double double_ = (X + X2) / 2.0;
				double double_2 = (Y + Y2) / 2.0;
				double num7 = (Z + Z2) / 2.0;
				foreach (var item in list_1)
				{
					if (num7 >= item.Item4 - 0.5 && num7 <= item.Item5 + 0.5 && gU89hGErJVo(double_, double_2, item.Item3))
					{
						dictionary_0[key] = item.Item2;
						break;
					}
				}
			}
			catch
			{
			}
		}
	}

	private bool gU89hGErJVo(double double_0, double double_1, List<(double, double)> list_1)
	{
		int count = list_1.Count;
		bool flag = false;
		double num = list_1[0].Item1;
		double num2 = list_1[0].Item2;
		for (int i = 1; i <= count; i++)
		{
			double item = list_1[i % count].Item1;
			double item2 = list_1[i % count].Item2;
			double num3 = Math.Sqrt(Math.Pow(double_0 - num, 2.0) + Math.Pow(double_1 - num2, 2.0));
			double num4 = Math.Sqrt(Math.Pow(double_0 - item, 2.0) + Math.Pow(double_1 - item2, 2.0));
			double num5 = Math.Sqrt(Math.Pow(item - num, 2.0) + Math.Pow(item2 - num2, 2.0));
			if (Math.Abs(num3 + num4 - num5) >= 1E-05)
			{
				if (!(double_1 <= Math.Min(num2, item2)) && double_1 <= Math.Max(num2, item2) && double_0 <= Math.Max(num, item))
				{
					double num6 = 0.0;
					if (num2 != item2)
					{
						num6 = (double_1 - num2) * (item - num) / (item2 - num2) + num;
					}
					if (num == item || double_0 <= num6)
					{
						flag = !flag;
					}
				}
				num = item;
				num2 = item2;
				continue;
			}
			return true;
		}
		return flag;
	}

	private static string xQg9hhXnNp1(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			string text = string_0.Normalize(NormalizationForm.FormD);
			StringBuilder stringBuilder = new StringBuilder();
			string text2 = text;
			foreach (char c in text2)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && c != ' ')
				{
					stringBuilder.Append(char.ToLowerInvariant(c));
				}
			}
			return stringBuilder.ToString();
		}
		return "";
	}

	private static int u9C9hw1xgGm(object object_1, params string[] possibleNames)
	{
		if (object_1 == null || possibleNames == null)
		{
			return -1;
		}
		string[] array = possibleNames;
		int num = 0;
		int num2;
		while (true)
		{
			if (num >= array.Length)
			{
				for (int i = 0; i < ((Array)object_1).Length; i++)
				{
					array = possibleNames;
					foreach (string b in array)
					{
						if (string.Equals((string?)((object[])object_1)[i], b, StringComparison.OrdinalIgnoreCase))
						{
							return i;
						}
					}
				}
				return -1;
			}
			string value = array[num];
			num2 = Array.IndexOf((string[])object_1, value);
			if (num2 >= 0)
			{
				break;
			}
			num++;
		}
		return num2;
	}

	private List<EtabsForceResult> Mwb9hQk981a(List<EtabsForceResult> list_1, string[] string_0, Dictionary<string, double> dictionary_0, Dictionary<string, (double, double, double, double, double, double, double)> dictionary_1)
	{
		List<EtabsForceResult> list = new List<EtabsForceResult>();
		if (FHt9hykSJpA == null || string_0 == null || string_0.Length == 0)
		{
			return list;
		}
		Dictionary<string, List<EtabsForceResult>> dictionary = new Dictionary<string, List<EtabsForceResult>>(StringComparer.OrdinalIgnoreCase);
		foreach (EtabsForceResult item in list_1)
		{
			string key = $"{item.StripName}::{Math.Round(item.Station, 3)}::{item.ComboName}";
			if (!dictionary.ContainsKey(key))
			{
				dictionary[key] = new List<EtabsForceResult>();
			}
			dictionary[key].Add(item);
		}
		var list2 = (from r in list_1
			select new
			{
				StripName = r.StripName,
				Station = Math.Round(r.Station, 3),
				Story = r.Story,
				StripWidth = r.StripWidth,
				StripThickness = r.StripThickness,
				StationX = r.StationX,
				StationY = r.StationY,
				Direction = r.Direction
			} into x
			group x by $"{x.StripName}::{x.Station}" into g
			select g.First()).ToList();
		foreach (string text in string_0)
		{
			try
			{
				int NumberItems = 0;
				eCNameType[] CNameType = null;
				string[] CName = null;
				double[] SF = null;
				if (FHt9hykSJpA.RespCombo.GetCaseList(text, ref NumberItems, ref CNameType, ref CName, ref SF) != 0 || NumberItems == 0 || CName == null || SF == null)
				{
					continue;
				}
				List<(string, double)> list3 = new List<(string, double)>();
				for (int num2 = 0; num2 < NumberItems; num2++)
				{
					if (CNameType[num2] != eCNameType.LoadCase)
					{
						if (CNameType[num2] != eCNameType.LoadCombo)
						{
							continue;
						}
						try
						{
							int NumberItems2 = 0;
							eCNameType[] CNameType2 = null;
							string[] CName2 = null;
							double[] SF2 = null;
							if (FHt9hykSJpA.RespCombo.GetCaseList(CName[num2], ref NumberItems2, ref CNameType2, ref CName2, ref SF2) != 0 || NumberItems2 <= 0 || CName2 == null)
							{
								continue;
							}
							for (int num3 = 0; num3 < NumberItems2; num3++)
							{
								if (CNameType2[num3] == eCNameType.LoadCase)
								{
									list3.Add((CName2[num3], SF[num2] * SF2[num3]));
								}
							}
						}
						catch
						{
						}
					}
					else
					{
						list3.Add((CName[num2], SF[num2]));
					}
				}
				if (list3.Count == 0)
				{
					continue;
				}
				foreach (var item2 in list2)
				{
					double num4 = 0.0;
					double num5 = 0.0;
					double num6 = 0.0;
					bool flag = false;
					foreach (var item3 in list3)
					{
						string key2 = $"{item2.StripName}::{item2.Station}::{item3.Item1}";
						if (dictionary.TryGetValue(key2, out var value))
						{
							EtabsForceResult etabsForceResult = value[0];
							num4 += item3.Item2 * etabsForceResult.PositiveMoment;
							num5 += item3.Item2 * etabsForceResult.NegativeMoment;
							num6 += Math.Abs(item3.Item2) * Math.Abs(etabsForceResult.NegativeMoment);
							flag = true;
						}
					}
					if (flag)
					{
						double stripThickness = ((!dictionary_0.ContainsKey(item2.StripName)) ? 200.0 : dictionary_0[item2.StripName]);
						EtabsForceResult etabsForceResult2 = new EtabsForceResult
						{
							StripName = item2.StripName,
							Story = item2.Story,
							ComboName = text,
							TopComboName = text,
							BotComboName = text,
							Direction = item2.Direction,
							StripWidth = item2.StripWidth,
							StripThickness = stripThickness,
							PositiveMoment = Math.Round(num4, 2),
							NegativeMoment = Math.Round(num5, 2),
							Station = item2.Station,
							StationX = item2.StationX,
							StationY = item2.StationY
						};
						if (dictionary_1 != null && dictionary_1.TryGetValue(item2.StripName, out var value2))
						{
							etabsForceResult2.StartX = value2.Item1;
							etabsForceResult2.StartY = value2.Item2;
							etabsForceResult2.MidX = value2.Item3;
							etabsForceResult2.MidY = value2.Item4;
							etabsForceResult2.EndX = value2.Item5;
							etabsForceResult2.EndY = value2.Item6;
							etabsForceResult2.MidZ = value2.Item7;
							etabsForceResult2.Length = Math.Round(Math.Sqrt(Math.Pow(value2.Item5 - value2.Item1, 2.0) + Math.Pow(value2.Item6 - value2.Item2, 2.0)), 3);
						}
						list.Add(etabsForceResult2);
					}
				}
			}
			catch
			{
			}
		}
		return list;
	}

	public (List<EtabsBeamGeometry>, List<EtabsColumnGeometry>, List<EtabsSlabGeometry>) lk79h6XaXSf()
	{
		List<EtabsBeamGeometry> list = new List<EtabsBeamGeometry>();
		List<EtabsColumnGeometry> list2 = new List<EtabsColumnGeometry>();
		List<EtabsSlabGeometry> list3 = new List<EtabsSlabGeometry>();
		UnresolvedSectionBeams.Clear();
		if (FHt9hykSJpA != null)
		{
			try
			{
				FHt9hykSJpA.SetPresentUnits(eUnits.kN_m_C);
				Dictionary<string, (double, double, double)> dictionary_ = new Dictionary<string, (double, double, double)>();
				List<double> list_ = JRA9h0Ot5rq();
				int NumberNames = 0;
				string[] MyName = null;
				if (FHt9hykSJpA.FrameObj.GetNameList(ref NumberNames, ref MyName) == 0 && NumberNames > 0 && MyName != null)
				{
					for (int i = 0; i < NumberNames; i++)
					{
						try
						{
							fq69hrslL1V(MyName[i], dictionary_, list, list2);
						}
						catch
						{
						}
					}
				}
				int NumberNames2 = 0;
				string[] MyName2 = null;
				if (FHt9hykSJpA.AreaObj.GetNameList(ref NumberNames2, ref MyName2) == 0 && NumberNames2 > 0 && MyName2 != null)
				{
					for (int j = 0; j < NumberNames2; j++)
					{
						try
						{
							Wfs9hXmwQri(MyName2[j], dictionary_, list3, list_);
						}
						catch
						{
						}
					}
				}
			}
			catch
			{
			}
			return (list, list2, list3);
		}
		return (list, list2, list3);
	}

	private void fq69hrslL1V(string string_0, Dictionary<string, (double, double, double)> dictionary_0, List<EtabsBeamGeometry> list_1, List<EtabsColumnGeometry> list_2)
	{
		string Point = "";
		string Point2 = "";
		FHt9hykSJpA.FrameObj.GetPoints(string_0, ref Point, ref Point2);
		(double, double, double) tuple = QiO9h264McY(Point, dictionary_0);
		(double, double, double) tuple2 = QiO9h264McY(Point2, dictionary_0);
		string Label = "";
		string Story = "";
		FHt9hykSJpA.FrameObj.GetLabelFromName(string_0, ref Label, ref Story);
		string PropName = "";
		string SAuto = "";
		FHt9hykSJpA.FrameObj.GetSection(string_0, ref PropName, ref SAuto);
		string name = PropName;
		bool num = string.IsNullOrWhiteSpace(PropName) || PropName.Equals("None", StringComparison.OrdinalIgnoreCase);
		double width = 0.3;
		double depth = 0.3;
		bool flag = false;
		if (!num)
		{
			try
			{
				string MatProp = "";
				string FileName = "";
				string Notes = "";
				string GUID = "";
				double T = 0.0;
				double T2 = 0.0;
				int Color = 0;
				if (FHt9hykSJpA.PropFrame.GetRectangle(name, ref FileName, ref MatProp, ref T, ref T2, ref Color, ref Notes, ref GUID) == 0 && (!(T2 <= 0.0) || !(T <= 0.0)))
				{
					depth = T;
					width = T2;
					flag = true;
				}
			}
			catch
			{
			}
			if (!flag)
			{
				try
				{
					string MatProp2 = "";
					string FileName2 = "";
					string Notes2 = "";
					string GUID2 = "";
					double T3 = 0.0;
					int Color2 = 0;
					if (FHt9hykSJpA.PropFrame.GetCircle(name, ref FileName2, ref MatProp2, ref T3, ref Color2, ref Notes2, ref GUID2) == 0 && T3 > 0.0)
					{
						width = T3;
						depth = T3;
						flag = true;
					}
				}
				catch
				{
				}
			}
			if (!flag)
			{
				try
				{
					string MatProp3 = "";
					string FileName3 = "";
					string Notes3 = "";
					string GUID3 = "";
					double T4 = 0.0;
					double T5 = 0.0;
					double Area = 0.0;
					double As = 0.0;
					double As2 = 0.0;
					double Torsion = 0.0;
					double I = 0.0;
					double I2 = 0.0;
					double S = 0.0;
					double S2 = 0.0;
					double Z = 0.0;
					double Z2 = 0.0;
					double R = 0.0;
					double R2 = 0.0;
					int Color3 = 0;
					if (FHt9hykSJpA.PropFrame.GetGeneral(name, ref FileName3, ref MatProp3, ref T4, ref T5, ref Area, ref As, ref As2, ref Torsion, ref I, ref I2, ref S, ref S2, ref Z, ref Z2, ref R, ref R2, ref Color3, ref Notes3, ref GUID3) == 0 && (!(T5 <= 0.0) || !(T4 <= 0.0)))
					{
						depth = T4;
						width = T5;
						flag = true;
					}
				}
				catch
				{
				}
			}
		}
		double num2 = Math.Abs(tuple2.Item3 - tuple.Item3);
		double num3 = Math.Sqrt(Math.Pow(tuple2.Item1 - tuple.Item1, 2.0) + Math.Pow(tuple2.Item2 - tuple.Item2, 2.0));
		if (num2 <= num3 * 0.5)
		{
			if (flag)
			{
				list_1.Add(new EtabsBeamGeometry
				{
					Name = string_0,
					Story = Story,
					SectionName = PropName,
					StartX = tuple.Item1,
					StartY = tuple.Item2,
					EndX = tuple2.Item1,
					EndY = tuple2.Item2,
					Width = width,
					Depth = depth
				});
			}
			else if (!UnresolvedSectionBeams.Contains(string_0))
			{
				UnresolvedSectionBeams.Add(string_0);
			}
		}
		else
		{
			list_2.Add(new EtabsColumnGeometry
			{
				Name = string_0,
				Label = Label,
				Story = Story,
				CenterX = (tuple.Item1 + tuple2.Item1) / 2.0,
				CenterY = (tuple.Item2 + tuple2.Item2) / 2.0,
				Width = width,
				Depth = depth
			});
		}
	}

	private void Wfs9hXmwQri(string string_0, Dictionary<string, (double, double, double)> dictionary_0, List<EtabsSlabGeometry> list_1, List<double> list_2 = null)
	{
		int NumberPoints = 0;
		string[] Point = null;
		FHt9hykSJpA.AreaObj.GetPoints(string_0, ref NumberPoints, ref Point);
		if (NumberPoints < 3 || Point == null)
		{
			return;
		}
		string Label = "";
		string Story = "";
		FHt9hykSJpA.AreaObj.GetLabelFromName(string_0, ref Label, ref Story);
		EtabsSlabGeometry etabsSlabGeometry = new EtabsSlabGeometry
		{
			Name = string_0,
			Story = Story
		};
		double num = double.MaxValue;
		double num2 = double.MinValue;
		for (int i = 0; i < NumberPoints; i++)
		{
			(double, double, double) tuple = QiO9h264McY(Point[i], dictionary_0);
			etabsSlabGeometry.BoundaryPoints.Add((tuple.Item1, tuple.Item2));
			if (!(tuple.Item3 >= num))
			{
				num = tuple.Item3;
			}
			if (!(tuple.Item3 <= num2))
			{
				num2 = tuple.Item3;
			}
		}
		if (!(num2 - num <= 0.1))
		{
			return;
		}
		if (list_2 != null && list_2.Count > 0)
		{
			double C13DcyvovlV = (num + num2) / 2.0;
			if (list_2.Min((double e) => Math.Abs(e - C13DcyvovlV)) > 0.1)
			{
				return;
			}
		}
		list_1.Add(etabsSlabGeometry);
	}

	private List<double> JRA9h0Ot5rq()
	{
		List<double> list = new List<double>();
		try
		{
			double BaseElevation = 0.0;
			int NumberStories = 0;
			string[] StoryNames = null;
			double[] StoryElevations = null;
			double[] StoryHeights = null;
			double[] SpliceHeight = null;
			bool[] IsMasterStory = null;
			bool[] SpliceAbove = null;
			string[] SimilarToStory = null;
			int[] color = null;
			if (FHt9hykSJpA.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && StoryElevations != null)
			{
				list.Add(BaseElevation);
				double[] array = StoryElevations;
				foreach (double item in array)
				{
					list.Add(item);
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private (double, double, double) QiO9h264McY(string string_0, Dictionary<string, (double, double, double)> dictionary_0)
	{
		if (!dictionary_0.TryGetValue(string_0, out var value))
		{
			double X = 0.0;
			double Y = 0.0;
			double Z = 0.0;
			FHt9hykSJpA.PointObj.GetCoordCartesian(string_0, ref X, ref Y, ref Z);
			return dictionary_0[string_0] = (X, Y, Z);
		}
		return value;
	}

	public void nH29hfwDcRo()
	{
		if (IGv9hIeeQwO != null)
		{
			if (Marshal.IsComObject(IGv9hIeeQwO))
			{
				Marshal.ReleaseComObject(IGv9hIeeQwO);
			}
			IGv9hIeeQwO = null;
			FHt9hykSJpA = null;
		}
	}

	internal static bool YoC1B6QpLoKqUvsud7Kl()
	{
		return V3A5wCQpUlbCcLehyZZW == null;
	}
}

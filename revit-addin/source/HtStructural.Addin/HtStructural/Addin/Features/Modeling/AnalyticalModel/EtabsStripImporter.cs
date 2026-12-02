using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhSan;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class EtabsStripImporter
{
	private cOAPI m1mmIkXV3lV;

	private cSapModel WXMmIALfAGn;

	[CompilerGenerated]
	private List<string> XLHmIFOCqTp = new List<string>();

	internal static object jZx9LZ6B7H6h4AmeBULb;

	public List<string> LastUnresolvedSectionBeams
	{
		[CompilerGenerated]
		get
		{
			return XLHmIFOCqTp;
		}
		[CompilerGenerated]
		private set
		{
			XLHmIFOCqTp = value;
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void Ox2mI8dqAKo([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static object BsLmI5QFQN7(string string_0)
	{
		Ox2mI8dqAKo(string_0, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public bool Connect(string softwareType = "ETABS", int? targetPid = null)
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		return HbMmIuapDfq(softwareType, targetPid);
	}

	private bool HbMmIuapDfq(string string_0, int? nullable_0)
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
				obj = BsLmI5QFQN7(text);
			}
			if (obj == null)
			{
				string text2;
				if (nullable_0.HasValue)
				{
					int? num = nullable_0;
					text2 = "(PID: " + num + ")";
				}
				else
				{
					text2 = "đang mở";
				}
				throw new Exception("Không thể kết nối đến " + string_0 + " " + text2);
			}
			m1mmIkXV3lV = (cOAPI)obj;
			WXMmIALfAGn = m1mmIkXV3lV.SapModel;
			return true;
		}
		catch (Exception ex)
		{
			throw new Exception("Không thể kết nối đến " + string_0 + " đang mở. Hãy chắc chắn rằng phần mềm đang chạy.\nChi tiết: " + ex.Message);
		}
	}

	public void EuhmI1hXxRv()
	{
		WXMmIALfAGn = null;
		m1mmIkXV3lV = null;
	}

	public (List<EtabsBeamGeometry>, List<EtabsColumnGeometry>, List<EtabsSlabGeometry>) daemI73whUj(string string_0)
	{
		if (WXMmIALfAGn != null)
		{
			EtabsDataReader etabsDataReader2 = new EtabsDataReader();
			etabsDataReader2.IfL9hlmCh7P(WXMmIALfAGn);
			(List<EtabsBeamGeometry>, List<EtabsColumnGeometry>, List<EtabsSlabGeometry>) tuple = etabsDataReader2.lk79h6XaXSf();
			List<EtabsBeamGeometry> list = tuple.Item1;
			List<EtabsColumnGeometry> list2 = tuple.Item2;
			List<EtabsSlabGeometry> list3 = tuple.Item3;
			LastUnresolvedSectionBeams = new List<string>(etabsDataReader2.UnresolvedSectionBeams);
			if (!string.IsNullOrEmpty(string_0) && string_0 != "Tất cả")
			{
				list = list.Where((EtabsBeamGeometry b) => string.Equals(b.Story, string_0, StringComparison.OrdinalIgnoreCase)).ToList();
				list2 = list2.Where((EtabsColumnGeometry c) => string.Equals(c.Story, string_0, StringComparison.OrdinalIgnoreCase)).ToList();
				list3 = list3.Where((EtabsSlabGeometry s) => string.Equals(s.Story, string_0, StringComparison.OrdinalIgnoreCase)).ToList();
			}
			return (list, list2, list3);
		}
		return (new List<EtabsBeamGeometry>(), new List<EtabsColumnGeometry>(), new List<EtabsSlabGeometry>());
	}

	public List<string> h7ZmIOLNUGD()
	{
		if (WXMmIALfAGn != null)
		{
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
				if (WXMmIALfAGn.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && StoryNames != null && StoryNames.Length != 0)
				{
					List<string> list = new List<string>();
					list.Add("Base");
					list.AddRange(StoryNames);
					return list;
				}
				int NumberNames = 0;
				string[] MyName = null;
				if (WXMmIALfAGn.Story.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null && MyName.Length != 0)
				{
					return MyName.ToList();
				}
			}
			catch
			{
			}
			return new List<string>();
		}
		return new List<string>();
	}

	public void cZkmIqioppJ(List<StripModelingData> list_1)
	{
		if (WXMmIALfAGn != null)
		{
			try
			{
				WXMmIALfAGn.SetPresentUnits(eUnits.kN_m_C);
				Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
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
					if (WXMmIALfAGn.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color) == 0 && StoryNames != null && StoryElevations != null)
					{
						dictionary["Base"] = BaseElevation;
						for (int i = 0; i < StoryNames.Length && i < StoryElevations.Length; i++)
						{
							dictionary[StoryNames[i]] = StoryElevations[i];
						}
					}
				}
				catch
				{
				}
				bool modelIsLocked;
				if (modelIsLocked = WXMmIALfAGn.GetModelIsLocked())
				{
					try
					{
						WXMmIALfAGn.Analyze.DeleteResults("", All: true);
					}
					catch
					{
					}
					if (WXMmIALfAGn.GetModelIsLocked())
					{
						try
						{
							WXMmIALfAGn.SetModelIsLocked(Lockit: false);
						}
						catch
						{
						}
					}
				}
				if (WXMmIALfAGn.GetModelIsLocked())
				{
					throw new Exception("ETABS model dang bi Lock (da Run Analysis). Vui long vao ETABS -> Analyze -> Delete Results truoc khi Model sang ETABS.");
				}
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder3 = stringBuilder2;
				StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(17, 1, stringBuilder2);
				handler.AppendLiteral("[Info] wasLocked=");
				handler.AppendFormatted(modelIsLocked);
				stringBuilder3.AppendLine(ref handler);
				if (list_1.Count == 0)
				{
					throw new Exception("Danh sach strip trong.");
				}
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				int TableVersion = 0;
				string[] FieldsKeysIncluded = null;
				int NumberRecords = 0;
				string[] TableData = null;
				WXMmIALfAGn.DatabaseTables.GetTableForEditingArray("Strip Object Connectivity", "All", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData);
				if (FieldsKeysIncluded == null || FieldsKeysIncluded.Length == 0)
				{
					FieldsKeysIncluded = new string[8] { "Name", "Point1", "Point2", "Start Width Left", "Start Width Right", "End Width Left", "End Width Right", "Layer" };
				}
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("[Schema] ");
				handler.AppendFormatted(string.Join(",", FieldsKeysIncluded));
				stringBuilder4.AppendLine(ref handler);
				List<string> list = new List<string>();
				int num = 0;
				List<string> source = (from s in list_1
					select s.StoryName ?? "" into s
					where !string.IsNullOrEmpty(s)
					select s).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
				int num2 = -1;
				for (int num3 = 0; num3 < FieldsKeysIncluded.Length; num3++)
				{
					if (FieldsKeysIncluded[num3].IndexOf("story", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						num2 = num3;
						break;
					}
				}
				if (NumberRecords > 0 && TableData != null && num2 >= 0)
				{
					int num4 = FieldsKeysIncluded.Length;
					for (int num5 = 0; num5 < NumberRecords; num5++)
					{
						string NhkvK0CjuSB = TableData[num5 * num4 + num2] ?? "";
						if (!source.Any((string s) => string.Equals(s, NhkvK0CjuSB, StringComparison.OrdinalIgnoreCase)))
						{
							for (int num6 = 0; num6 < num4; num6++)
							{
								list.Add(TableData[num5 * num4 + num6] ?? "");
							}
							num++;
						}
					}
					stringBuilder2 = stringBuilder;
					StringBuilder stringBuilder5 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(49, 1, stringBuilder2);
					handler.AppendLiteral("[Merge] Kept ");
					handler.AppendFormatted(num);
					handler.AppendLiteral(" existing strips from other stories.");
					stringBuilder5.AppendLine(ref handler);
				}
				foreach (StripModelingData item2 in list_1)
				{
					double z = ((!dictionary.TryGetValue(item2.StoryName ?? "", out var value)) ? item2.Z : value);
					string Name = "";
					WXMmIALfAGn.PointObj.AddCartesian(item2.StartX, item2.StartY, z, ref Name);
					string Name2 = "";
					WXMmIALfAGn.PointObj.AddCartesian(item2.EndX, item2.EndY, z, ref Name2);
					if (string.IsNullOrEmpty(Name) || string.IsNullOrEmpty(Name2))
					{
						stringBuilder2 = stringBuilder;
						StringBuilder stringBuilder6 = stringBuilder2;
						handler = new StringBuilder.AppendInterpolatedStringHandler(47, 4, stringBuilder2);
						handler.AppendLiteral("[Error] Cannot create point for strip at ");
						handler.AppendFormatted(item2.StartX);
						handler.AppendLiteral(",");
						handler.AppendFormatted(item2.StartY);
						handler.AppendLiteral(" to ");
						handler.AppendFormatted(item2.EndX);
						handler.AppendLiteral(",");
						handler.AppendFormatted(item2.EndY);
						stringBuilder6.AppendLine(ref handler);
					}
					else
					{
						string value2 = (item2.StoryName ?? "").Replace(" ", "");
						string text = ((!string.IsNullOrEmpty(item2.StripName)) ? item2.StripName : $"{value2}_AS_{num + 1:D4}");
						string text2 = (item2.CoverLeft / 1000.0).ToString("F4", invariantCulture);
						string text3 = (item2.CoverRight / 1000.0).ToString("F4", invariantCulture);
						string text4 = (string.IsNullOrWhiteSpace(item2.Layer) ? "A" : item2.Layer.Trim());
						string text5 = item2.StoryName ?? "";
						string[] array = FieldsKeysIncluded;
						foreach (string obj4 in array)
						{
							string item = "";
							string text6 = obj4.ToLowerInvariant();
							switch (text6)
							{
							case "name":
							case "strip":
							case "strip object":
								item = text;
								break;
							default:
								if (!text6.Contains("story"))
								{
									if (!text6.Contains("numseg"))
									{
										switch (text6)
										{
										case "startpoint":
										case "pt1":
										case "point1":
											item = Name;
											break;
										case "endpoint":
										case "pt2":
										case "point2":
											item = Name2;
											break;
										case "layer":
										case "design layer":
										case "strip layer":
											item = text4;
											break;
										default:
											if (text6.Contains("wstartleft") || text6.Contains("start width left"))
											{
												item = text2;
											}
											else if (text6.Contains("wstartright") || text6.Contains("start width right"))
											{
												item = text3;
											}
											else if (text6.Contains("wendleft") || text6.Contains("end width left"))
											{
												item = text2;
											}
											else if (text6.Contains("wendright") || text6.Contains("end width right"))
											{
												item = text3;
											}
											else if (!text6.Contains("autowiden"))
											{
												if (text6.Contains("guid"))
												{
													item = "";
												}
											}
											else
											{
												item = ((!item2.IsMiddleStrip) ? "Yes" : "No");
											}
											break;
										}
									}
									else
									{
										item = "1";
									}
								}
								else
								{
									item = text5;
								}
								break;
							}
							list.Add(item);
						}
						num++;
					}
				}
				if (num == 0)
				{
					TLImIa1FNYG(stringBuilder.ToString());
					throw new Exception("Không có Strip nào được tạo điểm thành công.");
				}
				int num8 = list.Count / FieldsKeysIncluded.Length;
				int TableVersion2 = 0;
				string[] TableData2 = list.ToArray();
				int value3 = WXMmIALfAGn.DatabaseTables.SetTableForEditingArray("Strip Object Connectivity", ref TableVersion2, ref FieldsKeysIncluded, num8, ref TableData2);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(22, 2, stringBuilder2);
				handler.AppendLiteral("[SetTable] ret=");
				handler.AppendFormatted(value3);
				handler.AppendLiteral(" count=");
				handler.AppendFormatted(num8);
				stringBuilder7.AppendLine(ref handler);
				int NumFatalErrors = 0;
				int NumErrorMsgs = 0;
				int NumWarnMsgs = 0;
				int NumInfoMsgs = 0;
				string ImportLog = "";
				WXMmIALfAGn.DatabaseTables.ApplyEditedTables(FillImportLog: false, ref NumFatalErrors, ref NumErrorMsgs, ref NumWarnMsgs, ref NumInfoMsgs, ref ImportLog);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(19, 2, stringBuilder2);
				handler.AppendLiteral("[Apply] Fatal=");
				handler.AppendFormatted(NumFatalErrors);
				handler.AppendLiteral(" Err=");
				handler.AppendFormatted(NumErrorMsgs);
				stringBuilder8.AppendLine(ref handler);
				stringBuilder.AppendLine(ImportLog);
				TLImIa1FNYG(stringBuilder.ToString());
				WXMmIALfAGn.View.RefreshView(0, Zoom: false);
				if (NumFatalErrors > 0 || NumErrorMsgs > 0)
				{
					throw new Exception($"Import xong: {num - NumErrorMsgs} OK, {NumErrorMsgs} loi.\nChi tiet: HtStructural\\Logs\\strip_import_log.txt");
				}
				return;
			}
			catch (Exception ex)
			{
				throw new Exception("Lỗi khi vẽ Strip lên ETABS: " + ex.Message);
			}
		}
		throw new Exception("Chưa kết nối ETABS.");
	}

	public void iVgmIgx66VZ()
	{
		if (WXMmIALfAGn == null)
		{
			return;
		}
		try
		{
			if (!WXMmIALfAGn.GetModelIsLocked())
			{
				int TableVersion = 0;
				string[] FieldsKeysIncluded = null;
				int NumberRecords = 0;
				string[] TableData = null;
				WXMmIALfAGn.DatabaseTables.GetTableForEditingArray("Strip Object Connectivity", "All", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData);
				if (FieldsKeysIncluded == null || FieldsKeysIncluded.Length == 0)
				{
					FieldsKeysIncluded = new string[8] { "Name", "Point1", "Point2", "Start Width Left", "Start Width Right", "End Width Left", "End Width Right", "Layer" };
				}
				int TableVersion2 = 0;
				string[] TableData2 = new string[0];
				WXMmIALfAGn.DatabaseTables.SetTableForEditingArray("Strip Object Connectivity", ref TableVersion2, ref FieldsKeysIncluded, 0, ref TableData2);
				int NumFatalErrors = 0;
				int NumErrorMsgs = 0;
				int NumWarnMsgs = 0;
				int NumInfoMsgs = 0;
				string ImportLog = "";
				WXMmIALfAGn.DatabaseTables.ApplyEditedTables(FillImportLog: false, ref NumFatalErrors, ref NumErrorMsgs, ref NumWarnMsgs, ref NumInfoMsgs, ref ImportLog);
				WXMmIALfAGn.View.RefreshView(0, Zoom: false);
				MessageBox.Show("Đã xóa tất cả Strip thành công.", "Hoàn thành", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			else
			{
				MessageBox.Show("ETABS model đang bị Lock (đã Run Analysis). Vui lòng Unlock trước khi xóa Strip.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi xóa Strip trên ETABS: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void TLImIa1FNYG(string string_0)
	{
		try
		{
			File.WriteAllText(Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), "strip_import_log.txt"), string_0, Encoding.UTF8);
		}
		catch
		{
		}
	}

	private List<(double, double, double, string)> N9TmIKrhMh9(Dictionary<string, double> dictionary_0)
	{
		List<(double, double, double, string)> list = new List<(double, double, double, string)>();
		try
		{
			List<double> source = dictionary_0.Values.ToList();
			int NumberNames = 0;
			string[] MyName = null;
			if (WXMmIALfAGn.PointObj.GetNameList(ref NumberNames, ref MyName) != 0 || MyName == null)
			{
				return list;
			}
			string[] array = MyName;
			foreach (string text in array)
			{
				try
				{
					double X = 0.0;
					double Y = 0.0;
					double Tf5vKfJR9ck = 0.0;
					if (WXMmIALfAGn.PointObj.GetCoordCartesian(text, ref X, ref Y, ref Tf5vKfJR9ck) == 0 && source.Any((double tz) => Math.Abs(Tf5vKfJR9ck - tz) < 0.3))
					{
						list.Add((X, Y, Tf5vKfJR9ck, text));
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
		return list;
	}

	private static string OaBmIECjERe(double double_0, double double_1, double double_2, List<(double, double, double, string)> list_1, out double double_3)
	{
		double_3 = double.MaxValue;
		string result = null;
		foreach (var item in list_1)
		{
			if (!(Math.Abs(item.Item3 - double_2) > 0.3))
			{
				double num = (item.Item1 - double_0) * (item.Item1 - double_0) + (item.Item2 - double_1) * (item.Item2 - double_1);
				if (num < double_3)
				{
					double_3 = num;
					result = item.Item4;
				}
			}
		}
		double_3 = Math.Sqrt(double_3);
		return result;
	}

	public (List<double>, List<string>, List<double>, List<string>) PDtmI4X7FUv()
	{
		List<double> list = new List<double>();
		List<string> list2 = new List<string>();
		List<double> list3 = new List<double>();
		List<string> list4 = new List<string>();
		if (WXMmIALfAGn != null)
		{
			try
			{
				(List<double>, List<string>, List<double>, List<string>) tuple = oZ3mIogUOFR(WXMmIALfAGn);
				string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "strip_grid_debug.txt");
				File.WriteAllText(path, $"[Strip] DatabaseTables: xs={tuple.Item1.Count}, ys={tuple.Item3.Count}\nXNames={string.Join(",", tuple.Item2)}\nYNames={string.Join(",", tuple.Item4)}", Encoding.UTF8);
				if (tuple.Item1.Count > 0 || tuple.Item3.Count > 0)
				{
					return (tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4);
				}
				File.AppendAllText(path, "\n[Strip] -> Fallback to GridSys!", Encoding.UTF8);
			}
			catch (Exception ex)
			{
				try
				{
					File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "strip_grid_debug.txt"), "[Strip] DatabaseTables EXCEPTION: " + ex.Message, Encoding.UTF8);
				}
				catch
				{
				}
			}
			try
			{
				int NumberNames = 0;
				string[] MyName = null;
				WXMmIALfAGn.GridSys.GetNameList(ref NumberNames, ref MyName);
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
				if (WXMmIALfAGn.GridSys.GetGridSys_2(name, ref Xo, ref Yo, ref RZ, ref GridSysType, ref NumXLines, ref NumYLines, ref GridLineIDX, ref GridLineIDY, ref OrdinateX, ref OrdinateY, ref VisibleX, ref VisibleY, ref BubbleLocX, ref BubbleLocY) != 0)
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

	private static (List<double>, List<string>, List<double>, List<string>) oZ3mIogUOFR(cSapModel cSapModel_1)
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

	internal static bool NGjBMB6BOA4qvabgT9ZH()
	{
		return jZx9LZ6B7H6h4AmeBULb == null;
	}
}

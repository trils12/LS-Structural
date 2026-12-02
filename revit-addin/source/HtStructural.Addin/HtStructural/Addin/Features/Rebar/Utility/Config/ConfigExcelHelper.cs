using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Models;

namespace HtStructural.Addin.Features.Rebar.Utility.Config;

public static class ConfigExcelHelper
{
	private static readonly Dictionary<BeamRebarType, int> D5Aei5MxkMO;

	internal static object BRMA5sQME2VWqoQg9Og2;

	public static void KDWeiy3gj83(List<BeamConfigItem> list_0, object object_1)
	{
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val2 = val.Workbooks.Add();
				dynamic val3 = val2.ActiveSheet;
				val3.Name = "Summary";
				string[] array = new string[9] { "Mark", "SpanCount", "Width", "Height", "Cover", "Top Rebar", "Bottom Rebar", "Stirrup", "FilePath" };
				for (int i = 0; i < array.Length; i++)
				{
					val3.Cells[1, i + 1].Value2 = array[i];
					val3.Cells[1, i + 1].Font.Bold = true;
					val3.Cells[1, i + 1].Interior.Color = 13691120;
				}
				int num = 2;
				foreach (BeamConfigItem item in list_0)
				{
					val3.Cells[num, 1].Value2 = item.BeamMark;
					val3.Cells[num, 2].Value2 = item.SpanCount;
					val3.Cells[num, 3].Value2 = item.BeamWidth;
					val3.Cells[num, 4].Value2 = item.BeamHeight;
					val3.Cells[num, 5].Value2 = item.Cover;
					val3.Cells[num, 6].Value2 = item.TopRebarSummary;
					val3.Cells[num, 7].Value2 = item.BottomRebarSummary;
					val3.Cells[num, 8].Value2 = item.StirrupSummary;
					val3.Cells[num, 9].Value2 = item.FullPath;
					num++;
				}
				val3.Columns.AutoFit();
				dynamic val4 = val2.Sheets.Add(After: val2.Sheets[val2.Sheets.Count]);
				val4.Name = "Details";
				string[] array2 = new string[10] { "Mark", "Loại (Type)", "Diễn Giải", "SL", "Đk", "Lớp", "a Gối", "a Nhịp", "Neo Trái", "Neo Phải" };
				for (int j = 0; j < array2.Length; j++)
				{
					val4.Cells[1, j + 1].Value2 = array2[j];
					val4.Cells[1, j + 1].Font.Bold = true;
					val4.Cells[1, j + 1].Interior.Color = 13691120;
				}
				num = 2;
				foreach (BeamConfigItem item2 in list_0)
				{
					if (item2.OriginalData?.RebarSets == null)
					{
						continue;
					}
					foreach (RebarSetModel item3 in item2.OriginalData.RebarSets.OrderBy((RebarSetModel r) => (!D5Aei5MxkMO.TryGetValue(r.Type, out var value)) ? 999 : value).ToList())
					{
						val4.Cells[num, 1].Value2 = item2.BeamMark;
						val4.Cells[num, 2].Value2 = item3.Type.ToString();
						val4.Cells[num, 3].Value2 = item3.Name;
						val4.Cells[num, 4].Value2 = item3.Quantity;
						val4.Cells[num, 5].Value2 = item3.Diameter;
						val4.Cells[num, 6].Value2 = item3.LayerIndex;
						val4.Cells[num, 7].Value2 = item3.SpacingSupport;
						val4.Cells[num, 8].Value2 = item3.SpacingCenter;
						val4.Cells[num, 9].Value2 = item3.AnchorLeft;
						val4.Cells[num, 10].Value2 = item3.AnchorRight;
						num++;
					}
				}
				val4.Columns.AutoFit();
				val2.Sheets[1].Activate();
				val2.SaveAs((string)object_1);
				return;
			}
			throw new InvalidOperationException("Microsoft Excel is not installed.");
		}
		finally
		{
			ConfigExcelHelper.CleanupExcel(val, val2);
		}
	}

	public static void OJQeiSHSM2b(List<ColumnConfigFileItem> list_0, object object_1)
	{
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val2 = val.Workbooks.Add();
				dynamic val3 = val2.ActiveSheet;
				val3.Cells[1, 1].Value2 = "HostMark";
				val3.Cells[1, 2].Value2 = "Main Rebar Summary";
				val3.Cells[1, 3].Value2 = "Stirrup Summary";
				val3.Cells[1, 4].Value2 = "Last Saved";
				val3.Cells[1, 5].Value2 = "FilePath (ReadOnly)";
				int count = list_0.Count;
				object[,] array = new object[count, 5];
				for (int i = 0; i < count; i++)
				{
					array[i, 0] = list_0[i].HostMark;
					array[i, 1] = list_0[i].MainRebarSummary;
					array[i, 2] = list_0[i].StirrupSummary;
					array[i, 3] = list_0[i].LastSaved.ToString();
					array[i, 4] = list_0[i].FullPath;
				}
				if (count > 0)
				{
					dynamic val4 = val3.Range[val3.Cells[2, 1], val3.Cells[count + 1, 5]];
					val4.Value2 = array;
				}
				val3.Columns.AutoFit();
				val2.SaveAs((string)object_1);
				return;
			}
			throw new InvalidOperationException("Microsoft Excel is not installed.");
		}
		finally
		{
			ConfigExcelHelper.CleanupExcel(val, val2);
		}
	}

	public static List<BeamConfigItem> ImportBeams(object filePath)
	{
		List<BeamConfigItem> list = new List<BeamConfigItem>();
		dynamic val = null;
		dynamic val2 = null;
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val2 = val.Workbooks.Open((string)filePath);
				dynamic val3 = val2.Worksheets[1];
				dynamic val4 = val3.UsedRange;
				object[,] array = (object[,])val4.Value2;
				if (array != null)
				{
					int length = array.GetLength(0);
					for (int i = 2; i <= length; i++)
					{
						try
						{
							string text = array[i, 1]?.ToString();
							if (!string.IsNullOrWhiteSpace(text))
							{
								BeamConfigRepository.BeamConfigData beamConfigData_ = new BeamConfigRepository.BeamConfigData
								{
									BeamMark = text,
									SpanCount = xnleiW1gm6K(array[i, 2]),
									BeamWidth = QJjei8xEjGA(array[i, 3]),
									BeamHeight = QJjei8xEjGA(array[i, 4]),
									Cover = QJjei8xEjGA(array[i, 5])
								};
								list.Add(new BeamConfigItem(beamConfigData_, ""));
							}
						}
						catch
						{
						}
					}
					return list;
				}
				return list;
			}
			throw new InvalidOperationException("Microsoft Excel is not installed.");
		}
		finally
		{
			ConfigExcelHelper.CleanupExcel(val, val2);
		}
	}

	private static void CleanupExcel(dynamic excelApp, dynamic workbook)
	{
		if (workbook != null)
		{
			workbook.Close(false);
			Marshal.FinalReleaseComObject(workbook);
		}
		if (excelApp != null)
		{
			excelApp.Quit();
			Marshal.FinalReleaseComObject(excelApp);
		}
		GC.Collect();
		GC.WaitForPendingFinalizers();
	}

	private static int xnleiW1gm6K(object object_1)
	{
		if (object_1 != null)
		{
			try
			{
				return Convert.ToInt32(object_1);
			}
			catch
			{
				return 0;
			}
		}
		return 0;
	}

	private static double QJjei8xEjGA(object object_1)
	{
		if (object_1 == null)
		{
			return 0.0;
		}
		try
		{
			return Convert.ToDouble(object_1);
		}
		catch
		{
			return 0.0;
		}
	}

	static ConfigExcelHelper()
	{
		D5Aei5MxkMO = new Dictionary<BeamRebarType, int>
		{
			{
				BeamRebarType.TopMain,
				0
			},
			{
				BeamRebarType.BottomMain,
				1
			},
			{
				BeamRebarType.TopAdd,
				2
			},
			{
				BeamRebarType.BottomAdd,
				3
			},
			{
				BeamRebarType.Stirrup,
				4
			},
			{
				BeamRebarType.SideBar,
				5
			}
		};
	}

	internal static bool pVDhCNQM4Wr8GWip4mJG()
	{
		return BRMA5sQME2VWqoQg9Og2 == null;
	}
}

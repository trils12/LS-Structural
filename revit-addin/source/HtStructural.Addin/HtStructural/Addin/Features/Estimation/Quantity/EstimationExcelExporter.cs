using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public static class EstimationExcelExporter
{
	private static object eTPAVLwLDC8NNbGxVk69;

	public static void obJslCnmcEL(object object_1, string string_0)
	{
		dynamic val = null;
		dynamic val2 = null;
		List<Tuple<string, string, string, string, double, bool>> list = new List<Tuple<string, string, string, string, double, bool>>();
		try
		{
			Type? typeFromProgID = Type.GetTypeFromProgID("Excel.Application");
			if (!(typeFromProgID == null))
			{
				val = Activator.CreateInstance(typeFromProgID);
				val.Visible = false;
				val.DisplayAlerts = false;
				val2 = val.Workbooks.Add();
				dynamic val3 = val2.Worksheets[1];
				val3.Name = "DuToan";
				int num = 1;
				string[] array = new string[9] { "STT", "Mã hiệu", "Tên công tác / Diễn giải", "Đơn vị", "Số lượng", "Dài", "Rộng", "Cao", "Khối lượng" };
				for (int i = 0; i < array.Length; i++)
				{
					val3.Cells[num, i + 1] = array[i];
				}
				dynamic val4 = val3.Range(val3.Cells[num, 1], val3.Cells[num, array.Length]);
				val4.Font.Bold = true;
				val4.Interior.Color = 14277081;
				val4.HorizontalAlignment = 3;
				val4.Borders.LineStyle = 1;
				val3.Columns[1].ColumnWidth = 5;
				val3.Columns[2].ColumnWidth = 15;
				val3.Columns[3].ColumnWidth = 50;
				val3.Columns[4].ColumnWidth = 8;
				val3.Columns[5].ColumnWidth = 8;
				val3.Columns[6].ColumnWidth = 10;
				val3.Columns[7].ColumnWidth = 10;
				val3.Columns[8].ColumnWidth = 10;
				val3.Columns[9].ColumnWidth = 12;
				num++;
				int num2 = 1;
				foreach (EstimationCategory item2 in EstimationDatabase.mkMsia3UIOe(string_0))
				{
					string text = doesli94uvF(num2++);
					string text2 = item2.Name.ToUpper();
					list.Add(new Tuple<string, string, string, string, double, bool>(text, "", text2, "", 0.0, item6: true));
					val3.Cells[num, 1] = text;
					val3.Cells[num, 3] = text2;
					dynamic val5 = val3.Range(val3.Cells[num, 1], val3.Cells[num, array.Length]);
					val5.Font.Bold = true;
					val5.Borders.LineStyle = 1;
					val3.Cells[num, 1].HorizontalAlignment = 3;
					num++;
					List<EstimationWorkItem> list2 = EstimationDatabase.QvZsiouqGfm(string_0, item2.Id);
					int num3 = 1;
					foreach (EstimationWorkItem item3 in list2)
					{
						List<IGrouping<int?, EstimationComponent>> source = (from c in EstimationDatabase.mI0siYuSifw(string_0, item3.Id)
							group c by c.WorkCodeId).OrderBy((IGrouping<int?, EstimationComponent> g) =>
						{
							if (!g.Key.HasValue)
							{
								return "ZZZZ";
							}
							WorkCode workCode2 = EstimationDatabase.lPtseVaEfPW(g.Key.Value);
							object obj3;
							if (workCode2 != null)
							{
								obj3 = workCode2.Code;
								if (obj3 != null)
								{
									goto IL_002e;
								}
							}
							else
							{
								obj3 = null;
							}
							obj3 = "ZZZZ";
							goto IL_002e;
							IL_002e:
							return (string)obj3;
						}).ToList();
						List<int?> list3 = source.Select((IGrouping<int?, EstimationComponent> g) => g.Key).ToList();
						if (item3.WorkCodeId.HasValue && !list3.Contains(item3.WorkCodeId.Value))
						{
							list3.Add(item3.WorkCodeId);
						}
						list3 = list3.OrderBy((int? k) =>
						{
							if (!k.HasValue)
							{
								return "ZZZZ";
							}
							WorkCode workCode2 = EstimationDatabase.lPtseVaEfPW(k.Value);
							object obj3;
							if (workCode2 != null)
							{
								obj3 = workCode2.Code;
								if (obj3 != null)
								{
									goto IL_0020;
								}
							}
							else
							{
								obj3 = null;
							}
							obj3 = "ZZZZ";
							goto IL_0020;
							IL_0020:
							return (string)obj3;
						}).ToList();
						foreach (int? rCl3eaYKcE6 in list3)
						{
							IGrouping<int?, EstimationComponent> grouping = source.FirstOrDefault((IGrouping<int?, EstimationComponent> g) => g.Key == rCl3eaYKcE6);
							List<EstimationComponent> list4 = ((grouping != null) ? grouping.ToList() : new List<EstimationComponent>());
							string text3 = "";
							string text4 = item3.Name;
							string unit = item3.Unit;
							if (!rCl3eaYKcE6.HasValue)
							{
								if (list4.Any())
								{
									text4 = "Khác";
								}
							}
							else
							{
								WorkCode workCode = EstimationDatabase.lPtseVaEfPW(rCl3eaYKcE6.Value);
								if (workCode != null)
								{
									text3 = workCode.Code;
									text4 = workCode.Name;
									unit = workCode.Unit;
								}
							}
							double num4 = list4.Sum((EstimationComponent c) => c.Volume);
							if (!(num4 <= 0.0) || !string.IsNullOrEmpty(text3))
							{
								list.Add(new Tuple<string, string, string, string, double, bool>(num3.ToString(), text3, text4, unit, num4, item6: false));
							}
							val3.Cells[num, 1] = num3.ToString();
							val3.Cells[num, 2] = text3 ?? "";
							val3.Cells[num, 3] = text4 ?? "";
							val3.Cells[num, 4] = unit ?? "";
							val3.Cells[num, 9] = num4;
							dynamic val6 = val3.Range(val3.Cells[num, 1], val3.Cells[num, array.Length]);
							val6.Font.Bold = true;
							val6.Borders.LineStyle = 1;
							val3.Cells[num, 1].HorizontalAlignment = 3;
							val3.Cells[num, 2].HorizontalAlignment = 3;
							val3.Cells[num, 4].HorizontalAlignment = 3;
							val3.Cells[num, 9].NumberFormat = "#,##0.00";
							num++;
							foreach (EstimationComponent item4 in list4)
							{
								if (!(item4.Mark == "DUMMY"))
								{
									val3.Cells[num, 3] = (string.IsNullOrEmpty(item4.Mark) ? "CT chi tiết" : item4.Mark);
									val3.Cells[num, 5] = item4.Quantity;
									double result = 0.0;
									double result2 = 0.0;
									double result3 = 0.0;
									double.TryParse(item4.Length, out result);
									double.TryParse(item4.Width, out result2);
									double.TryParse(item4.Height, out result3);
									if (result != 0.0)
									{
										val3.Cells[num, 6] = result;
									}
									if (result2 != 0.0)
									{
										val3.Cells[num, 7] = result2;
									}
									if (result3 != 0.0)
									{
										val3.Cells[num, 8] = result3;
									}
									val3.Cells[num, 9] = item4.Volume;
									dynamic val7 = val3.Range(val3.Cells[num, 1], val3.Cells[num, array.Length]);
									val7.Borders.LineStyle = 1;
									val3.Cells[num, 5].HorizontalAlignment = 3;
									val3.Cells[num, 6].NumberFormat = "#,##0.00";
									val3.Cells[num, 7].NumberFormat = "#,##0.00";
									val3.Cells[num, 8].NumberFormat = "#,##0.00";
									val3.Cells[num, 9].NumberFormat = "#,##0.00";
									num++;
								}
							}
							num3++;
						}
					}
				}
				if (list.Count > 0)
				{
					dynamic val8 = val2.Worksheets.Add(After: val3);
					val8.Name = "TongHop";
					int num5 = 1;
					string[] array2 = new string[5] { "STT", "Mã hiệu", "Tên công tác", "Đơn vị", "Khối lượng" };
					for (int num6 = 0; num6 < array2.Length; num6++)
					{
						val8.Cells[num5, num6 + 1] = array2[num6];
					}
					dynamic val9 = val8.Range(val8.Cells[num5, 1], val8.Cells[num5, array2.Length]);
					val9.Font.Bold = true;
					val9.Interior.Color = 14277081;
					val9.HorizontalAlignment = 3;
					val9.Borders.LineStyle = 1;
					val8.Columns[1].ColumnWidth = 6;
					val8.Columns[2].ColumnWidth = 15;
					val8.Columns[3].ColumnWidth = 50;
					val8.Columns[4].ColumnWidth = 8;
					val8.Columns[5].ColumnWidth = 15;
					num5++;
					foreach (Tuple<string, string, string, string, double, bool> item5 in list)
					{
						bool item = item5.Item6;
						val8.Cells[num5, 1] = item5.Item1;
						val8.Cells[num5, 2] = item5.Item2;
						val8.Cells[num5, 3] = item5.Item3;
						val8.Cells[num5, 4] = item5.Item4;
						if (item5.Item5 != 0.0 || !item)
						{
							val8.Cells[num5, 5] = item5.Item5;
						}
						dynamic val10 = val8.Range(val8.Cells[num5, 1], val8.Cells[num5, array2.Length]);
						val10.Borders.LineStyle = 1;
						if (item)
						{
							val10.Font.Bold = true;
							val8.Cells[num5, 1].HorizontalAlignment = 3;
						}
						else
						{
							val8.Cells[num5, 1].HorizontalAlignment = 3;
							val8.Cells[num5, 2].HorizontalAlignment = 3;
							val8.Cells[num5, 4].HorizontalAlignment = 3;
							val8.Cells[num5, 5].NumberFormat = "#,##0.00";
						}
						num5++;
					}
				}
				val2.SaveAs((string)object_1);
				return;
			}
			throw new Exception("Microsoft Excel is not installed on this machine.");
		}
		catch (Exception ex)
		{
			throw new Exception("Lỗi khi xuất Excel: " + ex.Message);
		}
		finally
		{
			if (val2 != null)
			{
				try
				{
					val2.Close(false);
				}
				catch
				{
				}
				Marshal.FinalReleaseComObject(val2);
			}
			if (val != null)
			{
				try
				{
					val.Quit();
				}
				catch
				{
				}
				Marshal.FinalReleaseComObject(val);
			}
			GC.Collect();
			GC.WaitForPendingFinalizers();
		}
	}

	private static string doesli94uvF(int int_0)
	{
		if (int_0 < 1)
		{
			return string.Empty;
		}
		if (int_0 < 1000)
		{
			if (int_0 < 900)
			{
				if (int_0 < 500)
				{
					if (int_0 < 400)
					{
						if (int_0 < 100)
						{
							if (int_0 < 90)
							{
								if (int_0 >= 50)
								{
									return "L" + doesli94uvF(int_0 - 50);
								}
								if (int_0 < 40)
								{
									if (int_0 >= 10)
									{
										return "X" + doesli94uvF(int_0 - 10);
									}
									if (int_0 < 9)
									{
										if (int_0 < 5)
										{
											if (int_0 < 4)
											{
												return "I" + doesli94uvF(int_0 - 1);
											}
											return "IV" + doesli94uvF(int_0 - 4);
										}
										return "V" + doesli94uvF(int_0 - 5);
									}
									return "IX" + doesli94uvF(int_0 - 9);
								}
								return "XL" + doesli94uvF(int_0 - 40);
							}
							return "XC" + doesli94uvF(int_0 - 90);
						}
						return "C" + doesli94uvF(int_0 - 100);
					}
					return "CD" + doesli94uvF(int_0 - 400);
				}
				return "D" + doesli94uvF(int_0 - 500);
			}
			return "CM" + doesli94uvF(int_0 - 900);
		}
		return "M" + doesli94uvF(int_0 - 1000);
	}

	internal static bool iPEVwjwLbeyd7xe3EBqF()
	{
		return eTPAVLwLDC8NNbGxVk69 == null;
	}
}

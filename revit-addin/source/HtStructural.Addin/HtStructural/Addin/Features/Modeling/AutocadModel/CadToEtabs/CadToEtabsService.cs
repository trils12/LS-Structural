using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AutocadModel.CadToRevit;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToEtabs;

public class CadToEtabsService
{
	private CadToEtabsViewModel RoIcQbWGX2v;

	private AutoCadTracer LnFcQvA68VX;

	private cOAPI BZscQBcFb8x;

	private cSapModel O5YcQGtZPsh;

	private dynamic JLCcQhlsRRS;

	private List<XYZ> UITcQw9D5vu = new List<XYZ>();

	private XYZ SiScQQoHJOM = XYZ.Zero;

	private double n4wcQ6lvZF6;

	private double zANcQrRPEAy;

	private List<double> gRPcQXeOhf9 = new List<double>();

	private List<double> QbXcQ0q4UJF = new List<double>();

	internal static object CxyEtsrV7lZce7O2hExN;

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void HnncwYtic74([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	public CadToEtabsService(CadToEtabsViewModel cadToEtabsViewModel_1)
	{
		RoIcQbWGX2v = cadToEtabsViewModel_1;
		LnFcQvA68VX = new AutoCadTracer();
	}

	public bool zqpcwd7ax5o()
	{
		bool result;
		if (result = LnFcQvA68VX.UtOcGoZT7Gn())
		{
			try
			{
				JLCcQhlsRRS = AutoCadTracer.GetActiveObject("AutoCAD.Application");
			}
			catch
			{
			}
		}
		return result;
	}

	public bool isOcwpRVhsv()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
		try
		{
			HnncwYtic74("CSI.ETABS.API.ETABSObject", out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
			BZscQBcFb8x = (cOAPI)ppunk;
			if (BZscQBcFb8x != null)
			{
				O5YcQGtZPsh = BZscQBcFb8x.SapModel;
				if (O5YcQGtZPsh != null)
				{
					try
					{
						O5YcQGtZPsh.SetPresentUnits(eUnits.kN_m_C);
					}
					catch
					{
					}
					V8RcwtacU6Z();
					return true;
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			RoIcQbWGX2v.GlobalStatus = "Lá»—i khá»Ÿi táº¡o COM ETABS: " + ex.Message;
			return false;
		}
	}

	private void V8RcwtacU6Z()
	{
		try
		{
			int NumberStories = 0;
			string[] StoryNames = null;
			double[] StoryElevations = null;
			double[] StoryHeights = null;
			bool[] IsMasterStory = null;
			string[] SimilarToStory = null;
			bool[] SpliceAbove = null;
			double[] SpliceHeight = null;
			int[] color = null;
			double BaseElevation = 0.0;
			O5YcQGtZPsh.Story.GetStories_2(ref BaseElevation, ref NumberStories, ref StoryNames, ref StoryElevations, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
			zANcQrRPEAy = BaseElevation;
			RoIcQbWGX2v.EtabsStories.Clear();
			RoIcQbWGX2v.EtabsStories.Add("Base");
			if (StoryNames != null)
			{
				string[] array = StoryNames;
				foreach (string item in array)
				{
					RoIcQbWGX2v.EtabsStories.Add(item);
				}
			}
			int NumberNames = 0;
			string[] MyName = null;
			O5YcQGtZPsh.PropFrame.GetNameList(ref NumberNames, ref MyName);
			RoIcQbWGX2v.FrameSections.Clear();
			if (MyName != null)
			{
				string[] array = MyName;
				foreach (string item2 in array)
				{
					RoIcQbWGX2v.FrameSections.Add(item2);
				}
			}
			int NumberNames2 = 0;
			string[] MyName2 = null;
			O5YcQGtZPsh.PropArea.GetNameList(ref NumberNames2, ref MyName2);
			RoIcQbWGX2v.SlabSections.Clear();
			RoIcQbWGX2v.WallSections.Clear();
			if (MyName2 != null)
			{
				string[] array = MyName2;
				foreach (string item3 in array)
				{
					RoIcQbWGX2v.SlabSections.Add(item3);
					RoIcQbWGX2v.WallSections.Add(item3);
				}
			}
			QD7cwzUWAn3();
		}
		catch (Exception ex)
		{
			RoIcQbWGX2v.GlobalStatus = "Lá»—i táº£i ETABS: " + ex.Message;
		}
	}

	private void QD7cwzUWAn3()
	{
		gRPcQXeOhf9.Clear();
		QbXcQ0q4UJF.Clear();
		if (O5YcQGtZPsh == null)
		{
			return;
		}
		try
		{
			int TableVersion = 0;
			string[] FieldsKeysIncluded = null;
			int NumberRecords = 0;
			string[] TableData = null;
			O5YcQGtZPsh.DatabaseTables.GetTableForEditingArray("Grid Definitions - Grid Lines", "Default", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData);
			if (FieldsKeysIncluded == null || FieldsKeysIncluded.Length == 0 || TableData == null)
			{
				return;
			}
			int num = Array.FindIndex(FieldsKeysIncluded, (string k) => k.Equals("LineType", StringComparison.OrdinalIgnoreCase));
			int num2 = Array.FindIndex(FieldsKeysIncluded, (string k) => k.Equals("Ordinate", StringComparison.OrdinalIgnoreCase));
			if (num < 0 || num2 < 0)
			{
				return;
			}
			for (int num3 = 0; num3 < NumberRecords; num3++)
			{
				string text = TableData[num3 * FieldsKeysIncluded.Length + num];
				if (!double.TryParse(TableData[num3 * FieldsKeysIncluded.Length + num2].Replace("m", "").Replace(" ", ""), NumberStyles.Any, CultureInfo.InvariantCulture, out var result))
				{
					continue;
				}
				if (text.IndexOf("X", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (text.IndexOf("Y", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						QbXcQ0q4UJF.Add(result);
					}
				}
				else
				{
					gRPcQXeOhf9.Add(result);
				}
			}
		}
		catch
		{
		}
	}

	public string MZvcQVlpfNY()
	{
		if (!((JLCcQhlsRRS == null) ? true : false))
		{
			try
			{
				JLCcQhlsRRS.ActiveDocument.Utility.Prompt("\n[Revit] Chon Text/MText tren Cad chua ten Tang: ");
				dynamic val = default;
				object obj = default;
				JLCcQhlsRRS.ActiveDocument.Utility.GetEntity(out val, out obj, "Chon Text: ");
				if (val != null)
				{
					string text = "";
					try
					{
						text = val.TextString;
					}
					catch
					{
					}
					return text.Trim();
				}
			}
			catch
			{
			}
			return "";
		}
		return "";
	}

	public void d0kcQn9b7H5()
	{
		if (!((JLCcQhlsRRS == null) ? true : false))
		{
			try
			{
				JLCcQhlsRRS.ActiveDocument.Utility.Prompt("\n[CadToRevit] Chon Diem Moc Meb (Origin 0,0) tren CAD: ");
				dynamic point = JLCcQhlsRRS.ActiveDocument.Utility.GetPoint(Type.Missing, "Pick Diem Moc: ");
				double[] array = (double[])point;
				SiScQQoHJOM = new XYZ(array[0], array[1], array[2]);
				RoIcQbWGX2v.BasePointText = $"Gá»‘c CAD: (X:{SiScQQoHJOM.X:F0}, Y:{SiScQQoHJOM.Y:F0})";
				RoIcQbWGX2v.GlobalStatus = "Ä\u0090Ã£ cáº\u00adp nháº\u00adt Má»‘c tá»\u008da Ä‘á»™ AutoCAD!";
				return;
			}
			catch (Exception ex)
			{
				RoIcQbWGX2v.GlobalStatus = "Há»§y lá»‡nh Pick gá»‘c: " + ex.Message;
				return;
			}
		}
		RoIcQbWGX2v.GlobalStatus = "ChÆ°a káº¿t ná»‘i CAD.";
	}

	public void ksJcQsJRY8U()
	{
		if (JLCcQhlsRRS == null)
		{
			RoIcQbWGX2v.GlobalStatus = "ChÆ°a káº¿t ná»‘i CAD.";
			return;
		}
		try
		{
			JLCcQhlsRRS.ActiveDocument.Utility.Prompt("\n[HT] Quet chon cac duong GRID Lines tren CAD: ");
			string text = "HT_Grid_" + Guid.NewGuid().ToString("N").Substring(0, 8);
			dynamic val = JLCcQhlsRRS.ActiveDocument.SelectionSets.Add(text);
			val.SelectOnScreen();
			List<double> list = new List<double>();
			List<double> list2 = new List<double>();
			object obj = default;
			object obj2 = default;
			for (int i = 0; i < val.Count; i++)
			{
				dynamic val2 = val.Item(i);
				try
				{
					if (!((val2.ObjectName == "AcDbLine") ? true : false))
					{
						if (val2.ObjectName == "AcDbPolyline" || val2.ObjectName == "AcDb2dPolyline")
						{
							val2.GetBoundingBox(out obj, out obj2);
							double[] array = (double[])obj;
							double[] array2 = (double[])obj2;
							XYZ xYZ = BvscQctNyVk(new XYZ(array[0], array[1], 0.0));
							XYZ xYZ2 = BvscQctNyVk(new XYZ(array2[0], array2[1], 0.0));
							if (!(Math.Abs(xYZ.X - xYZ2.X) >= 0.1))
							{
								list.Add((xYZ.X + xYZ2.X) / 2.0);
							}
							if (Math.Abs(xYZ.Y - xYZ2.Y) < 0.1)
							{
								list2.Add((xYZ.Y + xYZ2.Y) / 2.0);
							}
						}
					}
					else
					{
						double[] array3 = val2.StartPoint;
						double[] array4 = val2.EndPoint;
						XYZ xYZ3 = BvscQctNyVk(new XYZ(array3[0], array3[1], array3[2]));
						XYZ xYZ4 = BvscQctNyVk(new XYZ(array4[0], array4[1], array4[2]));
						if (Math.Abs(xYZ3.X - xYZ4.X) < 0.1)
						{
							list.Add((xYZ3.X + xYZ4.X) / 2.0);
						}
						if (Math.Abs(xYZ3.Y - xYZ4.Y) < 0.1)
						{
							list2.Add((xYZ3.Y + xYZ4.Y) / 2.0);
						}
					}
				}
				catch
				{
				}
			}
			val.Delete();
			if (list.Count != 0 || list2.Count != 0)
			{
				List<double> list3 = lvdcQUHGlXP((from x in list.Distinct()
					orderby x
					select x).ToList(), 0.2);
				List<double> list4 = lvdcQUHGlXP((from y in list2.Distinct()
					orderby y
					select y).ToList(), 0.2);
				gRPcQXeOhf9 = list3;
				QbXcQ0q4UJF = list4;
				RoIcQbWGX2v.ScannedGridX.Clear();
				RoIcQbWGX2v.ScannedGridY.Clear();
				RoIcQbWGX2v.ScannedGrids.Clear();
				for (int num = 0; num < list3.Count; num++)
				{
					RoIcQbWGX2v.ScannedGridX.Add(list3[num] * 1000.0 + SiScQQoHJOM.X);
					RoIcQbWGX2v.ScannedGrids.Add(new ScannedGridItem
					{
						Direction = "X",
						Name = ((char)(65 + num % 26)).ToString(),
						CoordinateValue = list3[num]
					});
				}
				for (int num2 = 0; num2 < list4.Count; num2++)
				{
					RoIcQbWGX2v.ScannedGridY.Add(list4[num2] * 1000.0 + SiScQQoHJOM.Y);
					RoIcQbWGX2v.ScannedGrids.Add(new ScannedGridItem
					{
						Direction = "Y",
						Name = (num2 + 1).ToString(),
						CoordinateValue = list4[num2]
					});
				}
				RoIcQbWGX2v.GridStatus = $"LÆ°á»›i: {list3.Count} trá»¥c X, {list4.Count} trá»¥c Y â€” chÆ°a Ä‘áº©y ETABS";
				RoIcQbWGX2v.GlobalStatus = $"Ä\u0090Ã£ quÃ©t {list3.Count} trá»¥c X + {list4.Count} trá»¥c Y lÃªn canvas. Kiá»ƒm tra rá»“i nháº¥n Push.";
				RoIcQbWGX2v.uFic6cYY2xR();
			}
			else
			{
				RoIcQbWGX2v.GlobalStatus = "KhÃ\u00b4ng tÃ¬m tháº¥y Grid Line ngang/dá»\u008dc nÃ\u00a0o há»£p lá»‡.";
			}
		}
		catch (Exception ex)
		{
			RoIcQbWGX2v.GlobalStatus = "Lá»—i quÃ©t lÆ°á»›i: " + ex.Message;
		}
	}

	private void V4mcQHXbcap()
	{
		if (O5YcQGtZPsh == null || (gRPcQXeOhf9.Count == 0 && QbXcQ0q4UJF.Count == 0))
		{
			return;
		}
		int count = gRPcQXeOhf9.Count;
		int count2 = QbXcQ0q4UJF.Count;
		string[] array = new string[count];
		string[] array2 = new string[count2];
		List<ScannedGridItem> list = RoIcQbWGX2v.ScannedGrids.Where((ScannedGridItem g) => g.Direction == "X").ToList();
		List<ScannedGridItem> list2 = RoIcQbWGX2v.ScannedGrids.Where((ScannedGridItem g) => g.Direction == "Y").ToList();
		for (int num = 0; num < count; num++)
		{
			array[num] = ((num >= list.Count) ? ((char)(65 + num % 26)).ToString() : list[num].Name);
		}
		for (int num2 = 0; num2 < count2; num2++)
		{
			array2[num2] = ((num2 >= list2.Count) ? (num2 + 1).ToString() : list2[num2].Name);
		}
		try
		{
			O5YcQGtZPsh.GridSys.SetGridSys("HT_CAD", 0.0, 0.0, 0.0);
			int TableVersion = 0;
			string[] FieldsKeysIncluded = null;
			int NumberRecords = 0;
			string[] TableData = null;
			O5YcQGtZPsh.DatabaseTables.GetTableForEditingArray("Grid Definitions - Grid Lines", "", ref TableVersion, ref FieldsKeysIncluded, ref NumberRecords, ref TableData);
			if (FieldsKeysIncluded == null || FieldsKeysIncluded.Length == 0)
			{
				return;
			}
			int num3 = Array.FindIndex(FieldsKeysIncluded, (string k) => k.Equals("Name", StringComparison.OrdinalIgnoreCase));
			int num4 = Array.FindIndex(FieldsKeysIncluded, (string k) => k.Equals("LineType", StringComparison.OrdinalIgnoreCase));
			int num5 = Array.FindIndex(FieldsKeysIncluded, (string k) => k.Equals("ID", StringComparison.OrdinalIgnoreCase));
			int num6 = Array.FindIndex(FieldsKeysIncluded, (string k) => k.Equals("Ordinate", StringComparison.OrdinalIgnoreCase));
			int num7 = Array.FindIndex(FieldsKeysIncluded, (string k) => k.Equals("Visible", StringComparison.OrdinalIgnoreCase));
			int num8 = Array.FindIndex(FieldsKeysIncluded, (string k) => k.Equals("BubbleLoc", StringComparison.OrdinalIgnoreCase));
			if (num3 < 0 || num4 < 0 || num5 < 0 || num6 < 0)
			{
				return;
			}
			int num9 = FieldsKeysIncluded.Length;
			List<string[]> list3 = new List<string[]>();
			if (TableData != null && NumberRecords > 0)
			{
				for (int num10 = 0; num10 < NumberRecords; num10++)
				{
					if (!string.Equals(TableData[num10 * num9 + num3], "HT_CAD", StringComparison.OrdinalIgnoreCase))
					{
						string[] array3 = new string[num9];
						Array.Copy(TableData, num10 * num9, array3, 0, num9);
						list3.Add(array3);
					}
				}
			}
			for (int num11 = 0; num11 < count; num11++)
			{
				string[] array4 = new string[num9];
				for (int num12 = 0; num12 < num9; num12++)
				{
					array4[num12] = "";
				}
				array4[num3] = "HT_CAD";
				array4[num4] = "X (Cartesian)";
				array4[num5] = array[num11];
				array4[num6] = gRPcQXeOhf9[num11].ToString(CultureInfo.InvariantCulture) + " m";
				if (num7 >= 0)
				{
					array4[num7] = "Yes";
				}
				if (num8 >= 0)
				{
					array4[num8] = "End";
				}
				list3.Add(array4);
			}
			for (int num13 = 0; num13 < count2; num13++)
			{
				string[] array5 = new string[num9];
				for (int num14 = 0; num14 < num9; num14++)
				{
					array5[num14] = "";
				}
				array5[num3] = "HT_CAD";
				array5[num4] = "Y (Cartesian)";
				array5[num5] = array2[num13];
				array5[num6] = QbXcQ0q4UJF[num13].ToString(CultureInfo.InvariantCulture) + " m";
				if (num7 >= 0)
				{
					array5[num7] = "Yes";
				}
				if (num8 >= 0)
				{
					array5[num8] = "End";
				}
				list3.Add(array5);
			}
			int count3 = list3.Count;
			string[] TableData2 = new string[count3 * num9];
			for (int num15 = 0; num15 < count3; num15++)
			{
				Array.Copy(list3[num15], 0, TableData2, num15 * num9, num9);
			}
			O5YcQGtZPsh.DatabaseTables.SetTableForEditingArray("Grid Definitions - Grid Lines", ref TableVersion, ref FieldsKeysIncluded, count3, ref TableData2);
			int NumFatalErrors = 0;
			int NumErrorMsgs = 0;
			int NumWarnMsgs = 0;
			int NumInfoMsgs = 0;
			string ImportLog = "";
			O5YcQGtZPsh.DatabaseTables.ApplyEditedTables(FillImportLog: false, ref NumFatalErrors, ref NumErrorMsgs, ref NumWarnMsgs, ref NumInfoMsgs, ref ImportLog);
			if (NumFatalErrors > 0 || NumErrorMsgs > 0)
			{
				RoIcQbWGX2v.GlobalStatus = "Lá»—i ETABS Grids: " + ImportLog;
			}
		}
		catch (Exception ex)
		{
			RoIcQbWGX2v.GlobalStatus = "Lá»—i exception Ä‘áº©y LÆ°á»›i: " + ex.Message;
		}
	}

	private List<double> lvdcQUHGlXP(List<double> list_3, double double_2)
	{
		if (list_3.Count != 0)
		{
			List<double> list = new List<double> { list_3[0] };
			for (int i = 1; i < list_3.Count; i++)
			{
				if (!(list_3[i] - list.Last() <= double_2))
				{
					list.Add(list_3[i]);
				}
			}
			return list;
		}
		return list_3;
	}

	public void g02cQLdn5vX()
	{
		if (JLCcQhlsRRS == null)
		{
			RoIcQbWGX2v.GlobalStatus = "ChÆ°a káº¿t ná»‘i CAD.";
			return;
		}
		try
		{
			JLCcQhlsRRS.ActiveDocument.Utility.Prompt("\n[CadToRevit] Pick tuy y tren duong TANG 0.0 tren mat dung CAD: ");
			dynamic point = JLCcQhlsRRS.ActiveDocument.Utility.GetPoint(Type.Missing, "Pick Toa do Y cho tang 0.0: ");
			double[] array = (double[])point;
			n4wcQ6lvZF6 = array[1];
			RoIcQbWGX2v.ZeroElevText = $"Cá»‘t 0.0 láº¥y táº¡i YCAD = {n4wcQ6lvZF6:F0} (mm)";
			RoIcQbWGX2v.GlobalStatus = "Ä\u0090Ã£ chá»‘t máº·t báº±ng má»‘c Y = 0.0!";
			foreach (ScannedLevelItem scannedLevel in RoIcQbWGX2v.ScannedLevels)
			{
				scannedLevel.Elevation = scannedLevel.Elevation * 1000.0 / 1000.0;
			}
		}
		catch (Exception ex)
		{
			RoIcQbWGX2v.GlobalStatus = "Há»§y Pick cá»‘t Z=0: " + ex.Message;
		}
	}

	public void sQ4cQCKmyES()
	{
		if (!((JLCcQhlsRRS == null) ? true : false))
		{
			try
			{
				JLCcQhlsRRS.ActiveDocument.Utility.Prompt("\n[CadToRevit] Quet chon cac duong Cao Do Tang (NGANG): ");
				string text = "HT_Level_" + Guid.NewGuid().ToString("N").Substring(0, 8);
				dynamic val = JLCcQhlsRRS.ActiveDocument.SelectionSets.Add(text);
				val.SelectOnScreen();
				List<double> list = new List<double>();
				object obj = default;
				object obj2 = default;
				for (int i = 0; i < val.Count; i++)
				{
					dynamic val2 = val.Item(i);
					try
					{
						if (!((val2.ObjectName == "AcDbLine") ? true : false))
						{
							if (val2.ObjectName == "AcDbPolyline" || val2.ObjectName == "AcDb2dPolyline")
							{
								val2.GetBoundingBox(out obj, out obj2);
								list.Add(((double[])obj)[1]);
							}
						}
						else
						{
							double[] array = val2.StartPoint;
							double[] array2 = val2.EndPoint;
							if (Math.Abs(array[1] - array2[1]) < 1.0)
							{
								list.Add((array[1] + array2[1]) / 2.0);
							}
						}
					}
					catch
					{
					}
				}
				val.Delete();
				List<double> list_ = (from y in list.Distinct()
					orderby y
					select y).ToList();
				list_ = lvdcQUHGlXP(list_, 100.0);
				RoIcQbWGX2v.ScannedLevels.Clear();
				int num = 1;
				foreach (double item in list_)
				{
					double value = (item - n4wcQ6lvZF6) / 1000.0;
					RoIcQbWGX2v.ScannedLevels.Add(new ScannedLevelItem
					{
						Name = "T" + num,
						Elevation = Math.Round(value, 3)
					});
					num++;
				}
				RoIcQbWGX2v.GlobalStatus = $"Ä\u0090Ã£ quÃ©t vÃ\u00a0 phÃ¡t hiá»‡n {RoIcQbWGX2v.ScannedLevels.Count} cao Ä‘á»™ táº§ng tá»« AutoCAD. Vui lÃ²ng Ä‘á»•i tÃªn á»Ÿ má»¥c hiá»ƒn thá»‹.";
				return;
			}
			catch (Exception ex)
			{
				RoIcQbWGX2v.GlobalStatus = "Lá»—i ScanLevels: " + ex.Message;
				return;
			}
		}
		RoIcQbWGX2v.GlobalStatus = "ChÆ°a káº¿t ná»‘i CAD.";
	}

	public void uPTcQiJsFWt()
	{
		if (O5YcQGtZPsh != null)
		{
			if (RoIcQbWGX2v.ScannedLevels.Count != 0)
			{
				try
				{
					List<ScannedLevelItem> list = RoIcQbWGX2v.ScannedLevels.OrderBy((ScannedLevelItem x) => x.Elevation).ToList();
					int count = list.Count;
					if (count >= 2)
					{
						double elevation = list.First().Elevation;
						int num = count - 1;
						string[] StoryNames = new string[num];
						double[] StoryHeights = new double[num];
						bool[] IsMasterStory = new bool[num];
						string[] SimilarToStory = new string[num];
						bool[] SpliceAbove = new bool[num];
						double[] SpliceHeight = new double[num];
						int[] color = new int[num];
						for (int num2 = 0; num2 < num; num2++)
						{
							ScannedLevelItem scannedLevelItem = list[num2 + 1];
							ScannedLevelItem scannedLevelItem2 = list[num2];
							StoryNames[num2] = (string.IsNullOrWhiteSpace(scannedLevelItem.Name) ? ("T" + (num2 + 1)) : scannedLevelItem.Name);
							StoryHeights[num2] = scannedLevelItem.Elevation - scannedLevelItem2.Elevation;
							IsMasterStory[num2] = true;
							SimilarToStory[num2] = "None";
							color[num2] = 1;
						}
						O5YcQGtZPsh.Story.SetStories_2(elevation, num, ref StoryNames, ref StoryHeights, ref IsMasterStory, ref SimilarToStory, ref SpliceAbove, ref SpliceHeight, ref color);
						V8RcwtacU6Z();
						RoIcQbWGX2v.GlobalStatus = $"Ä\u0090Ã£ Ä‘á»“ng bá»™ {num} táº§ng má»›i sang ETABS thÃ\u00a0nh cÃ\u00b4ng!";
					}
					else
					{
						RoIcQbWGX2v.GlobalStatus = "Cáº§n Ã\u00adt nháº¥t 2 táº§ng (1 Base, 1 Story) Ä‘á»ƒ xuáº¥t.";
					}
					return;
				}
				catch (Exception ex)
				{
					RoIcQbWGX2v.GlobalStatus = "Lá»—i Ä‘áº©y táº§ng vÃ\u00a0o ETABS: " + ex.Message;
					return;
				}
			}
			RoIcQbWGX2v.GlobalStatus = "Danh sÃ¡ch táº§ng siÃªu rá»—ng. Xin quÃ©t CAD trÆ°á»›c.";
		}
		else
		{
			RoIcQbWGX2v.GlobalStatus = "Thiáº¿u káº¿t ná»‘i ETABS.";
		}
	}

	private XYZ dy8cQeHwu7x(XYZ xyz_1)
	{
		double snapTolerance = RoIcQbWGX2v.SnapTolerance;
		double num = snapTolerance / 1000.0;
		XYZ xYZ = BvscQctNyVk(xyz_1);
		double num2 = xYZ.X;
		double num3 = xYZ.Y;
		if (gRPcQXeOhf9 != null && gRPcQXeOhf9.Count > 0)
		{
			double num4 = num;
			foreach (double item in gRPcQXeOhf9)
			{
				double num5 = Math.Abs(xYZ.X - item);
				if (num5 < num4)
				{
					num4 = num5;
					num2 = item;
				}
			}
		}
		if (QbXcQ0q4UJF != null && QbXcQ0q4UJF.Count > 0)
		{
			double num6 = num;
			foreach (double item2 in QbXcQ0q4UJF)
			{
				double num7 = Math.Abs(xYZ.Y - item2);
				if (num7 < num6)
				{
					num6 = num7;
					num3 = item2;
				}
			}
		}
		if (!(Math.Abs(num2 - xYZ.X) <= 0.0001) || Math.Abs(num3 - xYZ.Y) > 0.0001)
		{
			xyz_1 = new XYZ(num2 * 1000.0 + SiScQQoHJOM.X, num3 * 1000.0 + SiScQQoHJOM.Y, xyz_1.Z);
		}
		XYZ xYZ2 = null;
		double num8 = snapTolerance;
		foreach (XYZ item3 in UITcQw9D5vu)
		{
			double num9 = xyz_1.DistanceTo(item3);
			if (num9 < num8)
			{
				num8 = num9;
				xYZ2 = item3;
			}
		}
		if (xYZ2 == null)
		{
			return xyz_1;
		}
		return xYZ2;
	}

	private void kD9cQlJwCMo(XYZ xyz_1)
	{
		if (!UITcQw9D5vu.Any((XYZ n) => n.DistanceTo(xyz_1) < 1.0))
		{
			UITcQw9D5vu.Add(xyz_1);
		}
	}

	public void GUHcQMQUJHr(string string_0)
	{
		ColumnTraceMode columnTraceMode_ = ColumnTraceMode.PickCorners;
		if (Enum.TryParse<ColumnTraceMode>(string_0, out var result))
		{
			columnTraceMode_ = result;
		}
		List<double[][]> list = LnFcQvA68VX.S00chn0eyr8(columnTraceMode_, 6, 25.0, "CAD->ETABS_COL", 250.0);
		foreach (double[][] item in list)
		{
			double x = (item[0][0] + item[1][0]) / 2.0;
			double y = (item[0][1] + item[1][1]) / 2.0;
			double num = Math.Abs(item[1][0] - item[0][0]);
			double num2 = Math.Abs(item[1][1] - item[0][1]);
			XYZ xyz_ = new XYZ(x, y, 0.0);
			XYZ xYZ = dy8cQeHwu7x(xyz_);
			kD9cQlJwCMo(xYZ);
			string text = "Manual_Column";
			PhYcQ9LEnhi(text, CadElementType.Column);
			RoIcQbWGX2v.ScannedElements.Add(new CadElementItem
			{
				Type = CadElementType.Column,
				Layer = text,
				FloorStory = RoIcQbWGX2v.SelectedFloor,
				X1 = xYZ.X,
				Y1 = xYZ.Y,
				X2 = xYZ.X,
				Y2 = xYZ.Y,
				SectionWidth = ((num <= 0.0) ? 500.0 : num),
				SectionHeight = ((num2 <= 0.0) ? 500.0 : num2)
			});
		}
		RoIcQbWGX2v.GlobalStatus = $"Ä\u0090Ã£ quÃ©t vÃ\u00a0 lÆ°u táº¡m {list.Count} cá»™t â€” Táº§ng: {RoIcQbWGX2v.SelectedFloor}.";
	}

	private void PhYcQ9LEnhi(string string_0, CadElementType cadElementType_0)
	{
		if (!RoIcQbWGX2v.LayerMappings.Any((LayerSectionMapping m) => m.LayerName == string_0))
		{
			RoIcQbWGX2v.LayerMappings.Add(new LayerSectionMapping
			{
				LayerName = string_0,
				Type = cadElementType_0,
				EtabsSection = "None"
			});
		}
	}

	public void LOycQxIi5ng(string string_0)
	{
		if (LnFcQvA68VX.lyicGFgONLP(out var double_, out var double_2, 4, 25.0, "CAD->ETABS_BEAM", 250.0))
		{
			XYZ xYZ = dy8cQeHwu7x(new XYZ(double_[0], double_[1], 0.0));
			XYZ xYZ2 = dy8cQeHwu7x(new XYZ(double_2[0], double_2[1], 0.0));
			kD9cQlJwCMo(xYZ);
			kD9cQlJwCMo(xYZ2);
			string text = "Manual_Beam";
			PhYcQ9LEnhi(text, CadElementType.Beam);
			RoIcQbWGX2v.ScannedElements.Add(new CadElementItem
			{
				Type = CadElementType.Beam,
				Layer = text,
				FloorStory = RoIcQbWGX2v.SelectedFloor,
				X1 = xYZ.X,
				Y1 = xYZ.Y,
				X2 = xYZ2.X,
				Y2 = xYZ2.Y
			});
			RoIcQbWGX2v.GlobalStatus = "Ä\u0090Ã£ lÆ°u Dáº§m â€” Táº§ng: " + RoIcQbWGX2v.SelectedFloor + ".";
		}
	}

	public void qoScQmyT3XL(string string_0)
	{
		if (LnFcQvA68VX.lyicGFgONLP(out var double_, out var double_2, 2, 25.0, "CAD->ETABS_WALL", 250.0))
		{
			XYZ xYZ = dy8cQeHwu7x(new XYZ(double_[0], double_[1], 0.0));
			XYZ xYZ2 = dy8cQeHwu7x(new XYZ(double_2[0], double_2[1], 0.0));
			kD9cQlJwCMo(xYZ);
			kD9cQlJwCMo(xYZ2);
			string text = "Manual_Wall";
			PhYcQ9LEnhi(text, CadElementType.Wall);
			RoIcQbWGX2v.ScannedElements.Add(new CadElementItem
			{
				Type = CadElementType.Wall,
				Layer = text,
				FloorStory = RoIcQbWGX2v.SelectedFloor,
				X1 = xYZ.X,
				Y1 = xYZ.Y,
				X2 = xYZ2.X,
				Y2 = xYZ2.Y
			});
			RoIcQbWGX2v.GlobalStatus = "Ä\u0090Ã£ lÆ°u VÃ¡ch â€” Táº§ng: " + RoIcQbWGX2v.SelectedFloor + ".";
		}
	}

	public void VnbcQjTW8na(string string_0)
	{
		RoIcQbWGX2v.GlobalStatus = "TÃ\u00adnh nÄƒng váº½ sÃ\u00a0n Ä‘ang Ä‘Æ°á»£c hoÃ\u00a0n thiá»‡n.";
	}

	public void qTScQNf5808()
	{
		if (JLCcQhlsRRS == null)
		{
			RoIcQbWGX2v.GlobalStatus = "Thiáº¿u káº¿t ná»‘i CAD.";
			return;
		}
		try
		{
			RoIcQbWGX2v.GlobalStatus = "Vui lÃ²ng quÃ©t chá»\u008dn máº·t báº±ng trÃªn AutoCAD...";
			string text = "HT_Batch_" + Guid.NewGuid().ToString("N").Substring(0, 8);
			dynamic val = JLCcQhlsRRS.ActiveDocument.SelectionSets.Add(text);
			val.SelectOnScreen();
			int num = 0;
			int num2 = 0;
			object obj2 = default;
			object obj3 = default;
			for (int i = 0; i < val.Count; i++)
			{
				dynamic val2 = val.Item(i);
				string text2 = val2.Layer;
				if (text2.IndexOf("COL", StringComparison.OrdinalIgnoreCase) < 0 && text2.IndexOf("COT", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (text2.IndexOf("BEAM", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("DAM", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						try
						{
							double[] array = val2.StartPoint;
							double[] array2 = val2.EndPoint;
							XYZ xYZ = dy8cQeHwu7x(new XYZ(array[0], array[1], 0.0));
							XYZ xYZ2 = dy8cQeHwu7x(new XYZ(array2[0], array2[1], 0.0));
							kD9cQlJwCMo(xYZ);
							kD9cQlJwCMo(xYZ2);
							PhYcQ9LEnhi(text2, CadElementType.Beam);
							RoIcQbWGX2v.ScannedElements.Add(new CadElementItem
							{
								Type = CadElementType.Beam,
								Layer = text2,
								FloorStory = RoIcQbWGX2v.SelectedFloor,
								X1 = xYZ.X,
								Y1 = xYZ.Y,
								X2 = xYZ2.X,
								Y2 = xYZ2.Y
							});
							num++;
						}
						catch
						{
						}
					}
				}
				else
				{
					val2.GetBoundingBox(out obj2, out obj3);
					double[] array3 = (double[])obj2;
					double[] array4 = (double[])obj3;
					XYZ xyz_ = new XYZ((array3[0] + array4[0]) / 2.0, (array3[1] + array4[1]) / 2.0, 0.0);
					XYZ xYZ3 = dy8cQeHwu7x(xyz_);
					kD9cQlJwCMo(xYZ3);
					PhYcQ9LEnhi(text2, CadElementType.Column);
					RoIcQbWGX2v.ScannedElements.Add(new CadElementItem
					{
						Type = CadElementType.Column,
						Layer = text2,
						FloorStory = RoIcQbWGX2v.SelectedFloor,
						X1 = xYZ3.X,
						Y1 = xYZ3.Y,
						X2 = xYZ3.X,
						Y2 = xYZ3.Y,
						SectionWidth = ((Math.Abs(array4[0] - array3[0]) <= 0.0) ? 500.0 : Math.Abs(array4[0] - array3[0])),
						SectionHeight = ((Math.Abs(array4[1] - array3[1]) <= 0.0) ? 500.0 : Math.Abs(array4[1] - array3[1]))
					});
					num2++;
				}
			}
			val.Delete();
			RoIcQbWGX2v.GlobalStatus = $"HoÃ\u00a0n táº¥t Auto-Batch! LÆ°u táº¡m lÃªn máº·t báº±ng {num2} Cá»™t, {num} Dáº§m.";
		}
		catch (Exception ex)
		{
			RoIcQbWGX2v.GlobalStatus = "Lá»—i quÃ¡ trÃ¬nh Batch: " + ex.Message;
		}
	}

	private XYZ BvscQctNyVk(XYZ xyz_1)
	{
		return new XYZ((xyz_1.X - SiScQQoHJOM.X) / 1000.0, (xyz_1.Y - SiScQQoHJOM.Y) / 1000.0, (xyz_1.Z - SiScQQoHJOM.Z) / 1000.0);
	}

	private string h9FcQTK3w8g(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			int num = RoIcQbWGX2v.EtabsStories.IndexOf(string_0);
			if (num <= 0)
			{
				return "Base";
			}
			return RoIcQbWGX2v.EtabsStories[num - 1];
		}
		return RoIcQbWGX2v.SelectedBaseStory;
	}

	private void ftlcQ3O3sJP(XYZ xyz_1, XYZ xyz_2, bool bool_0, string string_0, string string_1, string string_2)
	{
		string Name = "";
		XYZ xYZ = BvscQctNyVk(xyz_1);
		XYZ xYZ2 = BvscQctNyVk(xyz_2);
		double x = xYZ.X;
		double y = xYZ.Y;
		double x2 = xYZ2.X;
		double y2 = xYZ2.Y;
		if (bool_0)
		{
			double zI = Jq9cQRfcDur(string_1);
			double zJ = Jq9cQRfcDur(string_2);
			O5YcQGtZPsh.FrameObj.AddByCoord(x, y, zI, x, y, zJ, ref Name, string_0, "1");
		}
		else
		{
			double num = Jq9cQRfcDur(string_2);
			O5YcQGtZPsh.FrameObj.AddByCoord(x, y, num, x2, y2, num, ref Name, string_0, "1");
		}
	}

	private void KA5cQZ0rZUa(XYZ xyz_1, XYZ xyz_2, string string_0, string string_1, string string_2)
	{
		double num = Jq9cQRfcDur(string_1);
		double num2 = Jq9cQRfcDur(string_2);
		XYZ xYZ = BvscQctNyVk(xyz_1);
		XYZ xYZ2 = BvscQctNyVk(xyz_2);
		double[] X = new double[4] { xYZ.X, xYZ2.X, xYZ2.X, xYZ.X };
		double[] Y = new double[4] { xYZ.Y, xYZ2.Y, xYZ2.Y, xYZ.Y };
		double[] Z = new double[4] { num, num, num2, num2 };
		string Name = "";
		O5YcQGtZPsh.AreaObj.AddByCoord(4, ref X, ref Y, ref Z, ref Name, string_0);
	}

	public void vEYcQPgpwr8()
	{
		if (O5YcQGtZPsh != null)
		{
			O5YcQGtZPsh.SetModelIsLocked(Lockit: false);
			if (RoIcQbWGX2v.ScannedLevels.Count >= 2)
			{
				RoIcQbWGX2v.GlobalStatus = "Ä\u0090ang Ä‘áº©y Táº§ng...";
				uPTcQiJsFWt();
			}
			if (gRPcQXeOhf9.Count > 0 || QbXcQ0q4UJF.Count > 0)
			{
				RoIcQbWGX2v.GlobalStatus = "Ä\u0090ang Ä‘áº©y LÆ°á»›i...";
				V4mcQHXbcap();
			}
			if (RoIcQbWGX2v.ScannedElements.Count == 0)
			{
				RoIcQbWGX2v.GlobalStatus = "Ä\u0090Ã£ Ä‘áº©y LÆ°á»›i & Táº§ng. Canvas chÆ°a cÃ³ cáº¥u kiá»‡n.";
				try
				{
					O5YcQGtZPsh.View.RefreshView(0, Zoom: false);
					return;
				}
				catch
				{
					return;
				}
			}
			int num = 0;
			foreach (CadElementItem rngGYRetUqV in RoIcQbWGX2v.ScannedElements)
			{
				string text = RoIcQbWGX2v.LayerMappings.FirstOrDefault((LayerSectionMapping m) => m.LayerName == rngGYRetUqV.Layer)?.EtabsSection;
				if (string.IsNullOrEmpty(text) || text == "None")
				{
					if (rngGYRetUqV.Type != CadElementType.Column)
					{
						if (rngGYRetUqV.Type != CadElementType.Beam)
						{
							if (rngGYRetUqV.Type != CadElementType.Wall)
							{
								if (rngGYRetUqV.Type == CadElementType.Slab)
								{
									text = RoIcQbWGX2v.SelectedSlabSection;
								}
							}
							else
							{
								text = RoIcQbWGX2v.SelectedWallSection;
							}
						}
						else
						{
							text = RoIcQbWGX2v.SelectedBeamSection;
						}
					}
					else
					{
						text = RoIcQbWGX2v.SelectedColumnSection;
					}
				}
				string text2 = ((!string.IsNullOrEmpty(rngGYRetUqV.FloorStory)) ? rngGYRetUqV.FloorStory : RoIcQbWGX2v.SelectedTopStory);
				string string_ = h9FcQTK3w8g(text2);
				if (rngGYRetUqV.Type != CadElementType.Column)
				{
					if (rngGYRetUqV.Type != CadElementType.Beam)
					{
						if (rngGYRetUqV.Type == CadElementType.Wall)
						{
							KA5cQZ0rZUa(new XYZ(rngGYRetUqV.X1, rngGYRetUqV.Y1, 0.0), new XYZ(rngGYRetUqV.X2, rngGYRetUqV.Y2, 0.0), text, string_, text2);
							num++;
						}
					}
					else
					{
						ftlcQ3O3sJP(new XYZ(rngGYRetUqV.X1, rngGYRetUqV.Y1, 0.0), new XYZ(rngGYRetUqV.X2, rngGYRetUqV.Y2, 0.0), bool_0: false, text, string_, text2);
						num++;
					}
				}
				else
				{
					ftlcQ3O3sJP(new XYZ(rngGYRetUqV.X1, rngGYRetUqV.Y1, 0.0), new XYZ(rngGYRetUqV.X1, rngGYRetUqV.Y1, 0.0), bool_0: true, text, string_, text2);
					num++;
				}
			}
			int value = ((RoIcQbWGX2v.ScannedLevels.Count >= 2) ? (RoIcQbWGX2v.ScannedLevels.Count - 1) : 0);
			int count = gRPcQXeOhf9.Count;
			int count2 = QbXcQ0q4UJF.Count;
			RoIcQbWGX2v.GlobalStatus = $"âœ… Ä\u0090áº©y hoÃ\u00a0n táº¥t: {value} táº§ng | {count}X+{count2}Y lÆ°á»›i | {num} cáº¥u kiá»‡n â†’ ETABS.";
			try
			{
				O5YcQGtZPsh.View.RefreshView(0, Zoom: false);
				return;
			}
			catch
			{
				return;
			}
		}
		RoIcQbWGX2v.GlobalStatus = "ChÆ°a káº¿t ná»‘i ETABS!";
	}

	private double Jq9cQRfcDur(string string_0)
	{
		double Elevation = 0.0;
		if (!string.IsNullOrEmpty(string_0))
		{
			if (!(string_0 == "Base"))
			{
				O5YcQGtZPsh.Story.GetElevation(string_0, ref Elevation);
				return Elevation;
			}
			return zANcQrRPEAy;
		}
		return Elevation;
	}

	public void i5vcQJpXPYr(string string_0)
	{
		RoIcQbWGX2v.ParsedSections.Clear();
		if (string.IsNullOrWhiteSpace(string_0))
		{
			return;
		}
		string[] array = string_0.Split(new char[3] { ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			ParsedSectionItem parsedSectionItem = new ParsedSectionItem
			{
				Name = text,
				Type = SectionDefType.Unknown,
				Status = "Chờ xuất..."
			};
			try
			{
				Match match = Regex.Match(text, "^([CDBcdb])\\s*(\\d+)[xX*](\\d+)");
				if (!match.Success)
				{
					Match match2 = Regex.Match(text, "^([VWSvws])\\s*(\\d+)");
					if (match2.Success)
					{
						string text2 = match2.Groups[1].Value.ToUpper();
						parsedSectionItem.Type = ((!(text2 == "V") && !(text2 == "W")) ? SectionDefType.Slab : SectionDefType.Wall);
						parsedSectionItem.Dim1 = double.Parse(match2.Groups[2].Value);
					}
				}
				else
				{
					string text3 = match.Groups[1].Value.ToUpper();
					parsedSectionItem.Type = ((!(text3 == "C")) ? SectionDefType.Beam : SectionDefType.Column);
					parsedSectionItem.Dim1 = double.Parse(match.Groups[2].Value);
					parsedSectionItem.Dim2 = double.Parse(match.Groups[3].Value);
				}
				if (parsedSectionItem.Type != SectionDefType.Unknown)
				{
					RoIcQbWGX2v.ParsedSections.Add(parsedSectionItem);
				}
			}
			catch
			{
			}
		}
		RoIcQbWGX2v.GlobalStatus = $"Đã phân tích xong {RoIcQbWGX2v.ParsedSections.Count} tiết diện hợp lệ.";
	}

	public void AsCcQD3dTaH(List<ParsedSectionItem> list_3)
	{
		if (O5YcQGtZPsh != null)
		{
			if (list_3 == null || list_3.Count == 0)
			{
				RoIcQbWGX2v.GlobalStatus = "Không có tiết diện nào để xuất.";
				return;
			}
			int num = 0;
			int num2 = 0;
			string matProp = "4000Psi";
			int NumberNames = 0;
			string[] MyName = null;
			O5YcQGtZPsh.PropMaterial.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null && MyName.Length != 0)
			{
				string[] array = MyName;
				foreach (string text in array)
				{
					eMatType MatType = eMatType.Steel;
					int SymType = 0;
					O5YcQGtZPsh.PropMaterial.GetTypeOAPI(text, ref MatType, ref SymType);
					if (MatType == eMatType.Concrete)
					{
						matProp = text;
						break;
					}
				}
			}
			foreach (ParsedSectionItem item in list_3)
			{
				try
				{
					int num3 = 1;
					if (item.Type == SectionDefType.Column || item.Type == SectionDefType.Beam)
					{
						double t = item.Dim1 / 100.0;
						double t2 = item.Dim2 / 100.0;
						num3 = O5YcQGtZPsh.PropFrame.SetRectangle(item.Name, matProp, t2, t);
					}
					else if (item.Type != SectionDefType.Wall)
					{
						if (item.Type == SectionDefType.Slab)
						{
							double thickness = item.Dim1 / 100.0;
							num3 = O5YcQGtZPsh.PropArea.SetSlab(item.Name, eSlabType.Slab, eShellType.ShellThin, matProp, thickness);
						}
					}
					else
					{
						double thickness2 = item.Dim1 / 100.0;
						num3 = O5YcQGtZPsh.PropArea.SetWall(item.Name, eWallPropType.Specified, eShellType.ShellThin, matProp, thickness2);
					}
					if (num3 != 0)
					{
						item.Status = "❌ Lỗi ETABS";
						num2++;
					}
					else
					{
						item.Status = "✅ Thành công";
						num++;
					}
				}
				catch (Exception)
				{
					item.Status = "❌ Lỗi Exception";
					num2++;
				}
			}
			V8RcwtacU6Z();
			RoIcQbWGX2v.GlobalStatus = $"Tạo tiết diện xong: {num} thành công, {num2} thất bại.";
		}
		else
		{
			RoIcQbWGX2v.GlobalStatus = "Chưa kết nối ETABS.";
		}
	}

	internal static bool AsuBECrVO6G455619fqP()
	{
		return CxyEtsrV7lZce7O2hExN == null;
	}
}

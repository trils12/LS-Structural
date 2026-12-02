using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongcoc;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class AutoCadFoundationExporter : IDisposable
{
	private dynamic Wqa9ojkpVyA;

	private dynamic UCk9oNvD8ME;

	private dynamic eHF9ocPSMmq;

	private bool UEc9oTR9sXV;

	internal static object DSVKN06Hcq9k3812M8dZ;

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	public static object GetActiveObject(string progId)
	{
		Type typeFromProgID = Type.GetTypeFromProgID(progId);
		if (typeFromProgID == null)
		{
			return null;
		}
		Guid rclsid = typeFromProgID.GUID;
		try
		{
			GetActiveObject(ref rclsid, IntPtr.Zero, out var ppunk);
			return ppunk;
		}
		catch
		{
			return null;
		}
	}

	public static void tD99oHNvHvj(string string_0, Exception exception_0 = null)
	{
		try
		{
			string path = Path.Combine(Path.GetTempPath(), "ExportAutoCadLog.txt");
			string text = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {string_0}";
			if (exception_0 != null)
			{
				text = text + "\r\nException: " + exception_0.Message + "\r\nStackTrace: " + exception_0.StackTrace;
				if (exception_0.InnerException != null)
				{
					text = text + "\r\nInnerException: " + exception_0.InnerException.Message + "\r\nInnerStackTrace: " + exception_0.InnerException.StackTrace;
				}
			}
			text += "\r\n";
			File.AppendAllText(path, text, Encoding.UTF8);
		}
		catch
		{
		}
	}

	public bool Connect()
	{
		tD99oHNvHvj("Connect: Bat dau ket noi AutoCAD...");
		try
		{
			try
			{
				Wqa9ojkpVyA = GetActiveObject("AutoCAD.Application");
				tD99oHNvHvj("Connect: Da lay AutoCAD tu Marshal.GetActiveObject");
			}
			catch (Exception exception_)
			{
				tD99oHNvHvj("Connect: GetActiveObject that bai, bat dau khoi tao instance moi...", exception_);
				Type typeFromProgID = Type.GetTypeFromProgID("AutoCAD.Application");
				if (typeFromProgID == null)
				{
					throw new Exception("Khong tim thay AutoCAD tren he thong.");
				}
				Wqa9ojkpVyA = Activator.CreateInstance(typeFromProgID);
				tD99oHNvHvj("Connect: Da tao moi AutoCAD Application instance");
			}
			if (Wqa9ojkpVyA != null)
			{
				Wqa9ojkpVyA.Visible = true;
				tD99oHNvHvj("Connect: Set AutoCAD Visible = true");
				return true;
			}
			tD99oHNvHvj("Connect: _acadApp is null");
			return false;
		}
		catch (Exception ex)
		{
			tD99oHNvHvj("Connect: Loi ket noi AutoCAD", ex);
			throw new Exception("Khong the ket noi AutoCAD: " + ex.Message);
		}
	}

	public void eZX9oUfsugw()
	{
		tD99oHNvHvj("CreateNewDrawing: Bat dau...");
		try
		{
			dynamic val = Wqa9ojkpVyA.Documents;
			UCk9oNvD8ME = val.Add();
			tD99oHNvHvj("CreateNewDrawing: Da goi Documents.Add()");
			int num = 10;
			while (num > 0)
			{
				try
				{
					eHF9ocPSMmq = UCk9oNvD8ME.ModelSpace;
					tD99oHNvHvj("CreateNewDrawing: Da lay duoc ModelSpace");
					UCk9oNvD8ME.SetVariable("INSUNITS", 4);
					UCk9oNvD8ME.SetVariable("LTSCALE", 100);
					tD99oHNvHvj("CreateNewDrawing: Da thiet lap don vi mm va LTSCALE");
					break;
				}
				catch (Exception exception_)
				{
					tD99oHNvHvj($"CreateNewDrawing: Cho ModelSpace san sang, con lai {num} lan thu...", exception_);
					num--;
					if (num == 0)
					{
						throw;
					}
					Thread.Sleep(500);
				}
			}
		}
		catch (Exception exception_2)
		{
			tD99oHNvHvj("CreateNewDrawing: Loi tao drawing moi", exception_2);
			throw;
		}
	}

	public void dPj9oLtuO4h()
	{
		tD99oHNvHvj("UseActiveDrawing: Bat dau...");
		try
		{
			UCk9oNvD8ME = Wqa9ojkpVyA.ActiveDocument;
			tD99oHNvHvj("UseActiveDrawing: Da lay ActiveDocument");
			int num = 10;
			while (num > 0)
			{
				try
				{
					eHF9ocPSMmq = UCk9oNvD8ME.ModelSpace;
					tD99oHNvHvj("UseActiveDrawing: Da lay duoc ModelSpace");
					break;
				}
				catch (Exception exception_)
				{
					tD99oHNvHvj($"UseActiveDrawing: Cho ModelSpace san sang, con lai {num} lan thu...", exception_);
					num--;
					if (num == 0)
					{
						throw;
					}
					Thread.Sleep(500);
				}
			}
		}
		catch (Exception exception_2)
		{
			tD99oHNvHvj("UseActiveDrawing: Loi lay ActiveDrawing", exception_2);
			throw;
		}
	}

	public void k4S9oCmB9w6(List<AutoCadGridLineDto> list_0, List<AutoCadGridLineDto> list_1, List<FoundationColumnItem> list_2, List<FoundationBeamLine> list_3, List<FoundationCheckResult> list_4, double double_0)
	{
		tD99oHNvHvj("ExportFoundationPlan: Bat dau ke hoach xuat...");
		try
		{
			if (!((eHF9ocPSMmq == null) ? true : false))
			{
				tD99oHNvHvj("ExportFoundationPlan: Dang khoi tao layers...");
				EBG9oewagEq();
				tD99oHNvHvj("ExportFoundationPlan: Dang tao block luoi truc + cot...");
				uI69oiPNytO(list_0, list_1, list_2);
				tD99oHNvHvj("ExportFoundationPlan: Dang ve dai mong va coc...");
				A4r9oxCEepI(list_4, double_0);
				tD99oHNvHvj("ExportFoundationPlan: Dang ve dam mong...");
				pNA9omBLlb4(list_3);
				tD99oHNvHvj("ExportFoundationPlan: Dang ZoomExtents...");
				try
				{
					Wqa9ojkpVyA.ZoomExtents();
				}
				catch (Exception exception_)
				{
					tD99oHNvHvj("ExportFoundationPlan: Loi ZoomExtents", exception_);
				}
				tD99oHNvHvj("ExportFoundationPlan: Dang Regen...");
				try
				{
					UCk9oNvD8ME.Regen(1);
				}
				catch (Exception exception_2)
				{
					tD99oHNvHvj("ExportFoundationPlan: Loi Regen", exception_2);
				}
				tD99oHNvHvj("ExportFoundationPlan: Hoan tat xuat toan bo mat bang mong");
				return;
			}
			throw new InvalidOperationException("Chua khoi tao hoac lay duoc ModelSpace.");
		}
		catch (Exception exception_3)
		{
			tD99oHNvHvj("ExportFoundationPlan: Loi nghiem trong trong qua trinh xuat", exception_3);
			throw;
		}
	}

	private void uI69oiPNytO(List<AutoCadGridLineDto> list_0, List<AutoCadGridLineDto> list_1, List<FoundationColumnItem> list_2)
	{
		try
		{
			try
			{
				dynamic val = UCk9oNvD8ME.Blocks.Item("HT-LAYOUT");
				val.Delete();
			}
			catch
			{
			}
			double[] array = new double[3];
			object obj2 = UCk9oNvD8ME.Blocks.Add(array, "HT-LAYOUT");
			tD99oHNvHvj("DrawLayoutBlock: Da tao block 'HT-LAYOUT'");
			object obj3 = eHF9ocPSMmq;
			eHF9ocPSMmq = obj2;
			hYh9oM1Oq7V(list_0, list_1);
			aNI9o94PPv4(list_2);
			eHF9ocPSMmq = obj3;
			double[] array2 = new double[3];
			eHF9ocPSMmq.InsertBlock(array2, "HT-LAYOUT", 1.0, 1.0, 1.0, 0.0);
			tD99oHNvHvj("DrawLayoutBlock: Da chen block vao ModelSpace");
		}
		catch (Exception exception_)
		{
			tD99oHNvHvj("DrawLayoutBlock: Loi tao block, fallback ve thang vao ModelSpace", exception_);
			hYh9oM1Oq7V(list_0, list_1);
			aNI9o94PPv4(list_2);
		}
	}

	private void EBG9oewagEq()
	{
		igP9olUYPgI("HT-GRID", 8);
		igP9olUYPgI("HT-COLUMN", 5);
		igP9olUYPgI("HT-PILECAP", 3);
		igP9olUYPgI("HT-PILE", 1);
		igP9olUYPgI("HT-BEAM", 6);
		igP9olUYPgI("HT-LABEL", 7);
	}

	private void igP9olUYPgI(string string_0, int int_0)
	{
		try
		{
			dynamic val = UCk9oNvD8ME.Layers;
			dynamic val2;
			try
			{
				val2 = val.Item(string_0);
			}
			catch
			{
				val2 = val.Add(string_0);
			}
			val2.Color = int_0;
		}
		catch (Exception exception_)
		{
			tD99oHNvHvj("CreateLayer '" + string_0 + "' loi", exception_);
		}
	}

	private void hYh9oM1Oq7V(List<AutoCadGridLineDto> list_0, List<AutoCadGridLineDto> list_1)
	{
		if (list_0 == null || list_1 == null)
		{
			return;
		}
		tD99oHNvHvj($"DrawGridLines: So luong GridX = {list_0.Count}, GridY = {list_1.Count}");
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		foreach (AutoCadGridLineDto item in list_0)
		{
			double num5 = item.Value * 1000.0;
			if (!(num5 >= num))
			{
				num = num5;
			}
			if (num5 > num2)
			{
				num2 = num5;
			}
		}
		foreach (AutoCadGridLineDto item2 in list_1)
		{
			double num6 = item2.Value * 1000.0;
			if (!(num6 >= num3))
			{
				num3 = num6;
			}
			if (num6 > num4)
			{
				num4 = num6;
			}
		}
		double num7 = 1500.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			AutoCadGridLineDto autoCadGridLineDto = list_0[i];
			double num8 = autoCadGridLineDto.Value * 1000.0;
			string name = autoCadGridLineDto.Name;
			double[] array = new double[3]
			{
				num8,
				num3 - num7,
				0.0
			};
			double[] array2 = new double[3]
			{
				num8,
				num4 + num7,
				0.0
			};
			try
			{
				dynamic val = eHF9ocPSMmq.AddLine(array, array2);
				val.Layer = "HT-GRID";
				SetLinetypeSafe(val, "DASHED2");
			}
			catch (Exception exception_)
			{
				tD99oHNvHvj($"DrawGridLines: Loi ve duong doc X = {num8}", exception_);
			}
			try
			{
				double[] array3 = new double[3]
				{
					num8,
					num4 + num7 + 300.0,
					0.0
				};
				dynamic val2 = eHF9ocPSMmq.AddText(name, array3, 250.0);
				val2.Layer = "HT-GRID";
				val2.Alignment = 1;
				double[] array4 = new double[3]
				{
					num8,
					num4 + num7 + 300.0,
					0.0
				};
				val2.TextAlignmentPoint = array4;
			}
			catch (Exception exception_2)
			{
				tD99oHNvHvj($"DrawGridLines: Loi ve nhan truc doc X = {num8}", exception_2);
			}
		}
		for (int j = 0; j < list_1.Count; j++)
		{
			AutoCadGridLineDto autoCadGridLineDto2 = list_1[j];
			double num9 = autoCadGridLineDto2.Value * 1000.0;
			string name2 = autoCadGridLineDto2.Name;
			double[] array5 = new double[3]
			{
				num - num7,
				num9,
				0.0
			};
			double[] array6 = new double[3]
			{
				num2 + num7,
				num9,
				0.0
			};
			try
			{
				dynamic val3 = eHF9ocPSMmq.AddLine(array5, array6);
				val3.Layer = "HT-GRID";
				SetLinetypeSafe(val3, "DASHED2");
			}
			catch (Exception exception_3)
			{
				tD99oHNvHvj($"DrawGridLines: Loi ve duong ngang Y = {num9}", exception_3);
			}
			try
			{
				double[] array7 = new double[3]
				{
					num - num7 - 300.0,
					num9,
					0.0
				};
				dynamic val4 = eHF9ocPSMmq.AddText(name2, array7, 250.0);
				val4.Layer = "HT-GRID";
				val4.Alignment = 7;
				double[] array8 = new double[3]
				{
					num - num7 - 300.0,
					num9,
					0.0
				};
				val4.TextAlignmentPoint = array8;
			}
			catch (Exception exception_4)
			{
				tD99oHNvHvj($"DrawGridLines: Loi ve nhan truc ngang Y = {num9}", exception_4);
			}
		}
	}

	private void SetLinetypeSafe(dynamic entity, string linetypeName)
	{
		try
		{
			dynamic val = UCk9oNvD8ME.Linetypes;
			try
			{
				val.Load(linetypeName, "acad.lin");
			}
			catch
			{
			}
			entity.Linetype = linetypeName;
		}
		catch
		{
		}
	}

	private void aNI9o94PPv4(List<FoundationColumnItem> list_0)
	{
		if (list_0 == null)
		{
			return;
		}
		tD99oHNvHvj($"DrawColumns: So luong cot = {list_0.Count}");
		foreach (FoundationColumnItem item in list_0)
		{
			try
			{
				double num = item.X * 1000.0;
				double num2 = item.Y * 1000.0;
				double num3 = item.Width * 1000.0;
				double num4 = item.Height * 1000.0;
				double[] array = new double[8]
				{
					num - num3 / 2.0,
					num2 - num4 / 2.0,
					num + num3 / 2.0,
					num2 - num4 / 2.0,
					num + num3 / 2.0,
					num2 + num4 / 2.0,
					num - num3 / 2.0,
					num2 + num4 / 2.0
				};
				dynamic val = eHF9ocPSMmq.AddLightWeightPolyline(array);
				val.Layer = "HT-COLUMN";
				val.Closed = true;
				if (Math.Abs(item.Angle) > 0.01)
				{
					double[] array2 = new double[3] { num, num2, 0.0 };
					double num5 = item.Angle * Math.PI / 180.0;
					val.Rotate(array2, num5);
				}
			}
			catch (Exception exception_)
			{
				tD99oHNvHvj($"DrawColumns: Loi ve cot tai ({item.X}, {item.Y})", exception_);
			}
		}
	}

	private void A4r9oxCEepI(List<FoundationCheckResult> list_0, double double_0)
	{
		if (list_0 == null)
		{
			return;
		}
		tD99oHNvHvj($"DrawFoundations: So luong mong = {list_0.Count}, pileDiameter = {double_0}");
		double num = double_0 / 2.0;
		foreach (FoundationCheckResult item in list_0)
		{
			if (item.FoundationLayout == null)
			{
				continue;
			}
			double num2 = item.X * 1000.0;
			double num3 = item.Y * 1000.0;
			double num4 = item.FoundationOffsetX * 1000.0;
			double num5 = item.FoundationOffsetY * 1000.0;
			double num6 = item.UserOffsetX * 1000.0;
			double num7 = item.UserOffsetY * 1000.0;
			double num8 = num2 + num4 + num6;
			double num9 = num3 + num5 + num7;
			List<(double, double)> slabProfile = item.FoundationLayout.SlabProfile;
			if (slabProfile != null && slabProfile.Count >= 3)
			{
				double[] array = new double[slabProfile.Count * 2];
				for (int i = 0; i < slabProfile.Count; i++)
				{
					array[i * 2] = num8 + slabProfile[i].Item1 * 1000.0;
					array[i * 2 + 1] = num9 + slabProfile[i].Item2 * 1000.0;
				}
				try
				{
					dynamic val = eHF9ocPSMmq.AddLightWeightPolyline(array);
					val.Layer = "HT-PILECAP";
					val.Closed = true;
					try
					{
						val.ConstantWidth = 0.0;
					}
					catch
					{
					}
				}
				catch (Exception exception_)
				{
					tD99oHNvHvj("DrawFoundations: Loi ve bao dai mong " + item.Label, exception_);
				}
			}
			List<(double, double)> pileCoordinates = item.FoundationLayout.PileCoordinates;
			if (pileCoordinates != null)
			{
				for (int j = 0; j < pileCoordinates.Count; j++)
				{
					double num10 = num8 + pileCoordinates[j].Item1 * 1000.0;
					double num11 = num9 + pileCoordinates[j].Item2 * 1000.0;
					double[] array2 = new double[3] { num10, num11, 0.0 };
					try
					{
						dynamic val2 = eHF9ocPSMmq.AddCircle(array2, num);
						val2.Layer = "HT-PILE";
					}
					catch (Exception exception_2)
					{
						tD99oHNvHvj("DrawFoundations: Loi ve coc cua mong " + item.Label, exception_2);
					}
				}
			}
			try
			{
				double[] array3 = new double[3] { num8, num9, 0.0 };
				string text = item.Label ?? "M?";
				dynamic val3 = eHF9ocPSMmq.AddMText(array3, 500.0, text);
				val3.Layer = "HT-LABEL";
				val3.Height = 200.0;
				val3.AttachmentPoint = 5;
				val3.InsertionPoint = array3;
			}
			catch (Exception exception_3)
			{
				tD99oHNvHvj("DrawFoundations: Loi ve text nhan mong " + item.Label, exception_3);
			}
		}
	}

	private void pNA9omBLlb4(List<FoundationBeamLine> list_0)
	{
		if (list_0 == null)
		{
			return;
		}
		tD99oHNvHvj($"DrawBeams: So luong dam mong = {list_0.Count}");
		foreach (FoundationBeamLine item in list_0)
		{
			try
			{
				double num = item.X1 * 1000.0;
				double num2 = item.Y1 * 1000.0;
				double num3 = item.X2 * 1000.0;
				double num4 = item.Y2 * 1000.0;
				double[] array = new double[3] { num, num2, 0.0 };
				double[] array2 = new double[3] { num3, num4, 0.0 };
				dynamic val = eHF9ocPSMmq.AddLine(array, array2);
				val.Layer = "HT-BEAM";
			}
			catch (Exception exception_)
			{
				tD99oHNvHvj($"DrawBeams: Loi ve dam tu ({item.X1}, {item.Y1}) den ({item.X2}, {item.Y2})", exception_);
			}
		}
	}

	public void SaveAs(string filePath)
	{
		tD99oHNvHvj("SaveAs: Bat dau luu ban ve vao file '" + filePath + "'...");
		try
		{
			if (UCk9oNvD8ME != null)
			{
				UCk9oNvD8ME.SaveAs(filePath);
				tD99oHNvHvj("SaveAs: Luu thanh cong.");
			}
		}
		catch (Exception exception_)
		{
			tD99oHNvHvj("SaveAs: Loi khi luu ban ve '" + filePath + "'", exception_);
			throw;
		}
	}

	public void Dispose()
	{
		if (UEc9oTR9sXV)
		{
			return;
		}
		tD99oHNvHvj("Dispose: Dang don dep tai nguyen COM...");
		if (eHF9ocPSMmq != null)
		{
			try
			{
				Marshal.ReleaseComObject(eHF9ocPSMmq);
			}
			catch
			{
			}
			eHF9ocPSMmq = null;
		}
		if (UCk9oNvD8ME != null)
		{
			try
			{
				Marshal.ReleaseComObject(UCk9oNvD8ME);
			}
			catch
			{
			}
			UCk9oNvD8ME = null;
		}
		if (Wqa9ojkpVyA != null)
		{
			try
			{
				Marshal.ReleaseComObject(Wqa9ojkpVyA);
			}
			catch
			{
			}
			Wqa9ojkpVyA = null;
		}
		UEc9oTR9sXV = true;
		tD99oHNvHvj("Dispose: Da hoan tat don dep.");
	}

	internal static bool zTtegP6HT3THNyuWyvtH()
	{
		return DSVKN06Hcq9k3812M8dZ == null;
	}
}

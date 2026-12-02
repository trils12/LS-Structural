#define TRACE
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.Tinhmongbang;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class AutoCadConnector : IDisposable
{
	private dynamic s4XxVOTEuPy;

	private dynamic ovpxVqi5lm6;

	private dynamic LOmxVgnP7jl;

	private bool TJ0xVaQwET5;

	internal static object WRY9Fr6LloorxDagS62W;

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	public static object GetActiveObject(string progId)
	{
		Type typeFromProgID = Type.GetTypeFromProgID(progId);
		if (!(typeFromProgID == null))
		{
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
		return null;
	}

	public bool Connect()
	{
		try
		{
			try
			{
				s4XxVOTEuPy = GetActiveObject("AutoCAD.Application");
			}
			catch
			{
				Type typeFromProgID = Type.GetTypeFromProgID("AutoCAD.Application");
				if (typeFromProgID == null)
				{
					return false;
				}
				s4XxVOTEuPy = Activator.CreateInstance(typeFromProgID);
			}
			if (!((s4XxVOTEuPy != null) ? true : false))
			{
				return false;
			}
			s4XxVOTEuPy.Visible = true;
			if (s4XxVOTEuPy.Documents.Count == 0)
			{
				s4XxVOTEuPy.Documents.Add();
			}
			ovpxVqi5lm6 = s4XxVOTEuPy.ActiveDocument;
			LOmxVgnP7jl = ovpxVqi5lm6.ModelSpace;
			elHxVWJcmyx();
			return true;
		}
		catch (Exception ex)
		{
			Trace.WriteLine("Loi ket noi AutoCAD: " + ex.Message);
			return false;
		}
	}

	private void elHxVWJcmyx()
	{
		try
		{
			UklxV8OLmrl("HT-GRID", 8);
			UklxV8OLmrl("HT-COLUMN", 5);
			UklxV8OLmrl("HT-STRIPFOOTING", 3);
			UklxV8OLmrl("HT-BEAM", 6);
			UklxV8OLmrl("HT-LABEL", 7);
		}
		catch
		{
		}
	}

	private void UklxV8OLmrl(string string_0, int int_0)
	{
		try
		{
			dynamic val = ovpxVqi5lm6.Layers;
			dynamic val2 = null;
			try
			{
				val2 = val.Item(string_0);
			}
			catch
			{
				val2 = val.Add(string_0);
			}
			if (val2 != null)
			{
				val2.Color = int_0;
			}
		}
		catch
		{
		}
	}

	public void u2WxV5fmcOr(List<dynamic> gridX, List<dynamic> gridY, List<dynamic> columns, ObservableCollection<StripFootingOnCanvas> observableCollection_0)
	{
		if (!((LOmxVgnP7jl == null) ? true : false))
		{
			double num = 5.0;
			double num2 = 0.0;
			double num3 = 10.0;
			double num4 = 0.0;
			double num5 = 10.0;
			if (gridX != null && gridX.Count > 0 && gridY != null && gridY.Count > 0)
			{
				num2 = gridX[0].Value;
				num3 = gridX[gridX.Count - 1].Value;
				num4 = gridY[0].Value;
				num5 = gridY[gridY.Count - 1].Value;
			}
			if (gridX != null)
			{
				foreach (dynamic item in gridX)
				{
					double num6 = item.Value;
					O8txV1rmM4b(new double[3]
					{
						num6,
						num4 - num,
						0.0
					}, new double[3]
					{
						num6,
						num5 + num,
						0.0
					}, "HT-GRID");
					DrawText(item.Name, new double[3]
					{
						num6,
						num4 - num - 1.0,
						0.0
					}, 0.8, "HT-GRID");
					DrawText(item.Name, new double[3]
					{
						num6,
						num5 + num + 0.5,
						0.0
					}, 0.8, "HT-GRID");
				}
			}
			if (gridY != null)
			{
				foreach (dynamic item2 in gridY)
				{
					double num7 = item2.Value;
					O8txV1rmM4b(new double[3]
					{
						num2 - num,
						num7,
						0.0
					}, new double[3]
					{
						num3 + num,
						num7,
						0.0
					}, "HT-GRID");
					DrawText(item2.Name, new double[3]
					{
						num2 - num - 1.0,
						num7,
						0.0
					}, 0.8, "HT-GRID");
					DrawText(item2.Name, new double[3]
					{
						num3 + num + 0.5,
						num7,
						0.0
					}, 0.8, "HT-GRID");
				}
			}
			if (columns != null)
			{
				foreach (dynamic column in columns)
				{
					double num8 = column.X;
					double num9 = column.Y;
					double num10 = column.Width / 1000.0;
					double num11 = column.Height / 1000.0;
					double num12 = column.Angle * Math.PI / 180.0;
					List<StripCoordinate> list = new List<StripCoordinate>
					{
						new StripCoordinate(num8 - num10 / 2.0, num9 - num11 / 2.0),
						new StripCoordinate(num8 + num10 / 2.0, num9 - num11 / 2.0),
						new StripCoordinate(num8 + num10 / 2.0, num9 + num11 / 2.0),
						new StripCoordinate(num8 - num10 / 2.0, num9 + num11 / 2.0)
					};
					double[] array = new double[8];
					for (int i = 0; i < 4; i++)
					{
						double num13 = list[i].X - num8;
						double num14 = list[i].Y - num9;
						double num15 = num8 + num13 * Math.Cos(num12) - num14 * Math.Sin(num12);
						double num16 = num9 + num13 * Math.Sin(num12) + num14 * Math.Cos(num12);
						array[i * 2] = num15;
						array[i * 2 + 1] = num16;
					}
					HOWxV7qjAa1(array, bool_1: true, "HT-COLUMN");
				}
			}
			if (observableCollection_0 != null)
			{
				foreach (StripFootingOnCanvas item3 in observableCollection_0)
				{
					if (item3.SlabProfiles != null)
					{
						foreach (List<StripCoordinate> slabProfile in item3.SlabProfiles)
						{
							if (slabProfile.Count >= 3)
							{
								double[] array2 = new double[slabProfile.Count * 2];
								for (int j = 0; j < slabProfile.Count; j++)
								{
									array2[j * 2] = slabProfile[j].X;
									array2[j * 2 + 1] = slabProfile[j].Y;
								}
								HOWxV7qjAa1(array2, bool_1: true, "HT-STRIPFOOTING");
							}
						}
					}
					if (item3.FrameLine != null && item3.FrameLine.Count >= 2)
					{
						for (int k = 0; k < item3.FrameLine.Count - 1; k++)
						{
							O8txV1rmM4b(new double[3]
							{
								item3.FrameLine[k].X,
								item3.FrameLine[k].Y,
								0.0
							}, new double[3]
							{
								item3.FrameLine[k + 1].X,
								item3.FrameLine[k + 1].Y,
								0.0
							}, "HT-BEAM");
						}
					}
				}
			}
			try
			{
				s4XxVOTEuPy.ZoomExtents();
				return;
			}
			catch
			{
				return;
			}
		}
		throw new InvalidOperationException("Chua ket noi AutoCAD");
	}

	public void gcaxVu1RWpr(out List<StripFootingOnCanvas> list_0)
	{
		list_0 = new List<StripFootingOnCanvas>();
		if (LOmxVgnP7jl == null)
		{
			return;
		}
		try
		{
			int num = LOmxVgnP7jl.Count;
			List<double[]> list = new List<double[]>();
			List<(double[], double[])> list2 = new List<(double[], double[])>();
			for (int i = 0; i < num; i++)
			{
				try
				{
					dynamic val = LOmxVgnP7jl.Item(i);
					string text = val.Layer;
					string text2 = val.ObjectName;
					if (text.IndexOf("HT-STRIPFOOTING", StringComparison.OrdinalIgnoreCase) < 0 || text2.IndexOf("Polyline", StringComparison.OrdinalIgnoreCase) < 0)
					{
						if (text.IndexOf("HT-BEAM", StringComparison.OrdinalIgnoreCase) >= 0 && text2.IndexOf("Line", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							double[] item = val.StartPoint;
							double[] item2 = val.EndPoint;
							list2.Add((item, item2));
						}
					}
					else
					{
						double[] item3 = (double[])(object)val.Coordinates;
						list.Add(item3);
					}
				}
				catch
				{
				}
			}
			foreach (double[] item4 in list)
			{
				StripFootingOnCanvas stripFootingOnCanvas = new StripFootingOnCanvas();
				stripFootingOnCanvas.GridName = "CAD";
				stripFootingOnCanvas.SegmentIndex = 0;
				stripFootingOnCanvas.Profile = new ContinuousFootingProfile();
				List<StripCoordinate> list3 = new List<StripCoordinate>();
				for (int j = 0; j < item4.Length / 2; j++)
				{
					list3.Add(new StripCoordinate(item4[j * 2], item4[j * 2 + 1]));
				}
				stripFootingOnCanvas.SlabProfiles.Add(list3);
				stripFootingOnCanvas.CenterX = list3[0].X;
				stripFootingOnCanvas.CenterY = list3[0].Y;
				list_0.Add(stripFootingOnCanvas);
			}
			foreach (var item5 in list2)
			{
				StripFootingOnCanvas stripFootingOnCanvas2 = new StripFootingOnCanvas();
				stripFootingOnCanvas2.GridName = "CAD_Beam";
				stripFootingOnCanvas2.FrameLine.Add(new StripCoordinate(item5.Item1[0], item5.Item1[1]));
				stripFootingOnCanvas2.FrameLine.Add(new StripCoordinate(item5.Item2[0], item5.Item2[1]));
				stripFootingOnCanvas2.CenterX = (item5.Item1[0] + item5.Item2[0]) / 2.0;
				stripFootingOnCanvas2.CenterY = (item5.Item1[1] + item5.Item2[1]) / 2.0;
				stripFootingOnCanvas2.Profile = new ContinuousFootingProfile();
				list_0.Add(stripFootingOnCanvas2);
			}
		}
		catch (Exception ex)
		{
			Trace.WriteLine("Loi ReadCAD: " + ex.Message);
		}
	}

	private void O8txV1rmM4b(double[] double_0, double[] double_1, string string_0)
	{
		try
		{
			dynamic val = LOmxVgnP7jl.AddLine(double_0, double_1);
			val.Layer = string_0;
		}
		catch
		{
		}
	}

	private void HOWxV7qjAa1(double[] double_0, bool bool_1, string string_0)
	{
		try
		{
			dynamic val = LOmxVgnP7jl.AddLightWeightPolyline(double_0);
			val.Closed = bool_1;
			val.Layer = string_0;
		}
		catch
		{
		}
	}

	private void DrawText(string text, double[] insertPt, double height, string layer)
	{
		try
		{
			dynamic val = LOmxVgnP7jl.AddText(text, insertPt, height);
			val.Layer = layer;
			val.Alignment = 10;
			val.TextAlignmentPoint = insertPt;
		}
		catch
		{
		}
	}

	public void Dispose()
	{
		if (TJ0xVaQwET5)
		{
			return;
		}
		try
		{
			if (LOmxVgnP7jl != null)
			{
				LOmxVgnP7jl = null;
			}
			if (ovpxVqi5lm6 != null)
			{
				ovpxVqi5lm6 = null;
			}
			if (s4XxVOTEuPy != null)
			{
				s4XxVOTEuPy = null;
			}
		}
		catch
		{
		}
		TJ0xVaQwET5 = true;
	}

	internal static bool mulXGM6LMUF8ospHjoCO()
	{
		return WRY9Fr6LloorxDagS62W == null;
	}
}

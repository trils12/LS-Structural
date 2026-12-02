using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class AutoCadPileCapReader : IDisposable
{
	private dynamic MZk9oIlHEF7;

	private dynamic MMZ9oyUDfRN;

	private dynamic fkG9oSyvltw;

	private bool KfV9oWBH6jQ;

	private static object RtsIh66HvxTCFcC0FAv2;

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	public static object GetActiveObject(string progId)
	{
		try
		{
			MethodInfo method = typeof(Marshal).GetMethod("GetActiveObject", new Type[1] { typeof(string) });
			if (method != null)
			{
				return method.Invoke(null, new object[1] { progId });
			}
		}
		catch
		{
		}
		Type typeFromProgID = Type.GetTypeFromProgID(progId);
		if (typeFromProgID == null)
		{
			return null;
		}
		Guid rclsid = typeFromProgID.GUID;
		GetActiveObject(ref rclsid, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public bool Connect()
	{
		try
		{
			MZk9oIlHEF7 = GetActiveObject("AutoCAD.Application");
			if (MZk9oIlHEF7 != null)
			{
				MMZ9oyUDfRN = MZk9oIlHEF7.ActiveDocument;
				fkG9oSyvltw = MMZ9oyUDfRN.ModelSpace;
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	public List<PileCapLayout> gOr9o2Uw2Tc()
	{
		//IL_0889: Unknown result type (might be due to invalid IL or missing references)
		//IL_088e: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0962: Unknown result type (might be due to invalid IL or missing references)
		List<PileCapLayout> list = new List<PileCapLayout>();
		if (!((MMZ9oyUDfRN == null) ? true : false))
		{
			List<(double, double, List<Point>)> list2 = new List<(double, double, List<Point>)>();
			List<(double, double, double)> list3 = new List<(double, double, double)>();
			List<(double, double, string)> list4 = new List<(double, double, string)>();
			int num = fkG9oSyvltw.Count;
			for (int i = 0; i < num; i++)
			{
				try
				{
					dynamic val = fkG9oSyvltw.Item(i);
					string text = val.ObjectName;
					string text2 = val.Layer;
					if (text2.IndexOf("HT-PILECAP", StringComparison.OrdinalIgnoreCase) < 0 || text.IndexOf("Polyline", StringComparison.OrdinalIgnoreCase) < 0)
					{
						if (text2.IndexOf("HT-PILE", StringComparison.OrdinalIgnoreCase) < 0 || text2.IndexOf("CAP", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Circle", StringComparison.OrdinalIgnoreCase) < 0)
						{
							if (text2.IndexOf("HT-LABEL", StringComparison.OrdinalIgnoreCase) < 0 || text.IndexOf("Text", StringComparison.OrdinalIgnoreCase) < 0)
							{
								continue;
							}
							double[] array = val.InsertionPoint;
							string text3 = val.TextString;
							if (text3 != null)
							{
								text3 = text3.Trim();
								if (text3.Contains(";"))
								{
									text3 = text3.Split(';')[^1].Replace("}", "").Trim();
								}
								list4.Add((array[0], array[1], text3));
							}
							continue;
						}
						double[] array2 = val.Center;
						double item = val.Radius;
						list3.Add((array2[0], array2[1], item));
					}
					else
					{
						double[] array3 = val.Coordinates;
						List<Point> list5 = new List<Point>();
						double num2 = 0.0;
						double num3 = 0.0;
						for (int j = 0; j < array3.Length; j += 2)
						{
							list5.Add(new Point(array3[j], array3[j + 1]));
							num2 += array3[j];
							num3 += array3[j + 1];
						}
						if (list5.Count >= 3)
						{
							double item2 = num2 / (double)list5.Count;
							double item3 = num3 / (double)list5.Count;
							list2.Add((item2, item3, list5));
						}
					}
				}
				catch
				{
				}
			}
			double num4 = 50.0;
			{
				foreach (var item4 in list2)
				{
					PileCapLayout pileCapLayout2 = new PileCapLayout();
					pileCapLayout2.BoundaryPoints = item4.Item3;
					pileCapLayout2.X = item4.Item1;
					pileCapLayout2.Y = item4.Item2;
					double num5 = double.MaxValue;
					double num6 = double.MinValue;
					double num7 = double.MaxValue;
					double num8 = double.MinValue;
					foreach (Point item5 in item4.Item3)
					{
						Point current2 = item5;
						if (!(current2.X >= num5))
						{
							num5 = current2.X;
						}
						if (!(current2.X <= num6))
						{
							num6 = current2.X;
						}
						if (!(current2.Y >= num7))
						{
							num7 = current2.Y;
						}
						if (current2.Y > num8)
						{
							num8 = current2.Y;
						}
					}
					foreach (var item6 in list3)
					{
						if (item6.Item1 >= num5 - num4 && item6.Item1 <= num6 + num4 && item6.Item2 >= num7 - num4 && item6.Item2 <= num8 + num4)
						{
							pileCapLayout2.Piles.Add(new Point(item6.Item1, item6.Item2));
						}
					}
					double num9 = double.MaxValue;
					string label = "M?";
					foreach (var item7 in list4)
					{
						double num10 = item7.Item1 - item4.Item1;
						double num11 = item7.Item2 - item4.Item2;
						double num12 = Math.Sqrt(num10 * num10 + num11 * num11);
						if (num12 < num9 && num12 < 2000.0)
						{
							num9 = num12;
							label = item7.Item3;
						}
					}
					pileCapLayout2.Label = label;
					list.Add(pileCapLayout2);
				}
				return list;
			}
		}
		return list;
	}

	public List<FoundationBeamSegment> QbK9ofKIkUm()
	{
		List<FoundationBeamSegment> list = new List<FoundationBeamSegment>();
		if (!((MMZ9oyUDfRN == null) ? true : false))
		{
			int num = fkG9oSyvltw.Count;
			object obj = default;
			object obj2 = default;
			for (int i = 0; i < num; i++)
			{
				dynamic val = fkG9oSyvltw.Item(i);
				string text = val.ObjectName;
				string text2 = val.Layer;
				if (text.IndexOf("Line", StringComparison.OrdinalIgnoreCase) < 0 || text2.IndexOf("HT-BEAM", StringComparison.OrdinalIgnoreCase) < 0)
				{
					continue;
				}
				double[] array = val.StartPoint;
				double[] array2 = val.EndPoint;
				string sectionName = null;
				try
				{
					val.GetXData("HT_STRUCTURAL", out obj, out obj2);
					if (obj2 != null)
					{
						object[] array3 = (object[])obj2;
						if (array3.Length > 1)
						{
							sectionName = array3[1]?.ToString();
						}
					}
				}
				catch
				{
				}
				list.Add(new FoundationBeamSegment
				{
					StartX = array[0],
					StartY = array[1],
					EndX = array2[0],
					EndY = array2[1],
					SectionName = sectionName
				});
			}
			return list;
		}
		return list;
	}

	public void Dispose()
	{
		if (!KfV9oWBH6jQ)
		{
			if (fkG9oSyvltw != null)
			{
				Marshal.ReleaseComObject(fkG9oSyvltw);
				fkG9oSyvltw = null;
			}
			if (MMZ9oyUDfRN != null)
			{
				Marshal.ReleaseComObject(MMZ9oyUDfRN);
				MMZ9oyUDfRN = null;
			}
			if (MZk9oIlHEF7 != null)
			{
				Marshal.ReleaseComObject(MZk9oIlHEF7);
				MZk9oIlHEF7 = null;
			}
			KfV9oWBH6jQ = true;
		}
	}

	internal static bool ItBAgW6HBqYhJQOVPefH()
	{
		return RtsIh66HvxTCFcC0FAv2 == null;
	}
}

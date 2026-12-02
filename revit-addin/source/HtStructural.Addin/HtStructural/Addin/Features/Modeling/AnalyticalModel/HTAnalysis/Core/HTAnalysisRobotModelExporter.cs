using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class HTAnalysisRobotModelExporter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public CultureInfo FHEGfDFrSjQ;

		public Dictionary<string, int> vGwGfb622qR;

		public int lTDGfvyLYFJ;

		public Type cduGfBMa2rN;

		public object nodes;

		public double aMaGfG4eooI;

		public Func<HtColumn, bool> ieZGfh9SB9h;

		internal static _003C_003Ec__DisplayClass3_0 yAKZhGItOIVckal8d57e;

		internal int dNDGfRc6mlu(double x, double y, double z)
		{
			string key = string.Format(FHEGfDFrSjQ, "{0:F4}_{1:F4}_{2:F4}", x, y, z);
			if (!vGwGfb622qR.TryGetValue(key, out var value))
			{
				value = lTDGfvyLYFJ++;
				cduGfBMa2rN.InvokeMember("Create", BindingFlags.InvokeMethod, null, nodes, new object[4] { value, x, y, z });
				vGwGfb622qR[key] = value;
			}
			return value;
		}

		internal bool SUdGfJpDmR1(HtColumn c)
		{
			if (c.NBot != null)
			{
				return Math.Abs(c.NBot.Z - aMaGfG4eooI) < 0.0001;
			}
			return false;
		}

		internal static bool KnNlf9Itq3j1hJfDPhZV()
		{
			return yAKZhGItOIVckal8d57e == null;
		}
	}

	internal static object m2Fp0T6pCjkxtVbKlXL0;

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void GxMN4chvNCg([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid clsid, nint reserved, [MarshalAs(UnmanagedType.IUnknown)] out object obj);

	private static object? Mk2N4TilOye()
	{
		try
		{
			GxMN4chvNCg("Robot.Application", out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var obj);
			return obj;
		}
		catch
		{
			return null;
		}
	}

	public static bool X6dN437p0Yy(HtFemEngine yju4XAN5B8vaWQyoLta7_0, out string string_0)
	{
		string_0 = string.Empty;
		if (yju4XAN5B8vaWQyoLta7_0 != null)
		{
			try
			{
				_003C_003Ec__DisplayClass3_0 CS_0024_003C_003E8__locals16 = new _003C_003Ec__DisplayClass3_0();
				Type typeFromProgID = Type.GetTypeFromProgID("Robot.Application");
				if (!(typeFromProgID == null))
				{
					object obj = Mk2N4TilOye();
					if (obj == null)
					{
						try
						{
							obj = Activator.CreateInstance(typeFromProgID);
						}
						catch (Exception ex)
						{
							string_0 = "Khong the khoi tao doi tuong Robot.Application: " + ex.Message;
							return false;
						}
					}
					if (obj == null)
					{
						string_0 = "Doi tuong Robot.Application = null.";
						return false;
					}
					typeFromProgID.InvokeMember("Visible", BindingFlags.SetProperty, null, obj, new object[1] { true });
					object obj2 = typeFromProgID.InvokeMember("Project", BindingFlags.GetProperty, null, obj, null);
					if (obj2 != null)
					{
						Type type = obj2.GetType();
						type.InvokeMember("New", BindingFlags.InvokeMethod, null, obj2, new object[1] { 25 });
						object obj3 = type.InvokeMember("Structure", BindingFlags.GetProperty, null, obj2, null);
						if (obj3 == null)
						{
							string_0 = "Khong lay duoc Robot.Structure.";
							return false;
						}
						Type type2 = obj3.GetType();
						CS_0024_003C_003E8__locals16.nodes = type2.InvokeMember("Nodes", BindingFlags.GetProperty, null, obj3, null);
						CS_0024_003C_003E8__locals16.cduGfBMa2rN = CS_0024_003C_003E8__locals16.nodes?.GetType();
						object obj4 = type2.InvokeMember("Bars", BindingFlags.GetProperty, null, obj3, null);
						Type type3 = obj4?.GetType();
						if (CS_0024_003C_003E8__locals16.nodes == null || CS_0024_003C_003E8__locals16.cduGfBMa2rN == null || obj4 == null || type3 == null)
						{
							string_0 = "Khong lay duoc Nodes hoac Bars trong Robot Structure.";
							return false;
						}
						CS_0024_003C_003E8__locals16.lTDGfvyLYFJ = 1;
						CS_0024_003C_003E8__locals16.vGwGfb622qR = new Dictionary<string, int>();
						CS_0024_003C_003E8__locals16.FHEGfDFrSjQ = CultureInfo.InvariantCulture;
						int num = 1;
						int num2 = 0;
						foreach (HtColumn column in yju4XAN5B8vaWQyoLta7_0.Columns)
						{
							if (column.NBot != null && column.NTop != null)
							{
								int num3 = CS_0024_003C_003E8__locals16.dNDGfRc6mlu(column.NBot.X, column.NBot.Y, column.NBot.Z);
								int num4 = CS_0024_003C_003E8__locals16.dNDGfRc6mlu(column.NTop.X, column.NTop.Y, column.NTop.Z);
								type3.InvokeMember("Create", BindingFlags.InvokeMethod, null, obj4, new object[3]
								{
									num++,
									num3,
									num4
								});
								num2++;
							}
						}
						int num5 = 0;
						foreach (HtBeam item2 in yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam x) => !x.IsNullSection))
						{
							if (item2.N1 != null && item2.N2 != null)
							{
								int num6 = CS_0024_003C_003E8__locals16.dNDGfRc6mlu(item2.N1.X, item2.N1.Y, item2.N1.Z);
								int num7 = CS_0024_003C_003E8__locals16.dNDGfRc6mlu(item2.N2.X, item2.N2.Y, item2.N2.Z);
								type3.InvokeMember("Create", BindingFlags.InvokeMethod, null, obj4, new object[3]
								{
									num++,
									num6,
									num7
								});
								num5++;
							}
						}
						CS_0024_003C_003E8__locals16.aMaGfG4eooI = (from c in yju4XAN5B8vaWQyoLta7_0.Columns
							where c.NBot != null
							select c.NBot.Z).DefaultIfEmpty(0.0).Min();
						List<int> list = new List<int>();
						foreach (HtColumn item3 in yju4XAN5B8vaWQyoLta7_0.Columns.Where((HtColumn c) => c.NBot != null && Math.Abs(c.NBot.Z - CS_0024_003C_003E8__locals16.aMaGfG4eooI) < 0.0001))
						{
							int item = CS_0024_003C_003E8__locals16.dNDGfRc6mlu(item3.NBot.X, item3.NBot.Y, item3.NBot.Z);
							list.Add(item);
						}
						string_0 = $"Da xuat sang Autodesk Robot thanh cong: {num2} cot, {num5} dam, {CS_0024_003C_003E8__locals16.vGwGfb622qR.Count} nut 3D ({list.Distinct().Count()} nut chan cot).";
						return true;
					}
					string_0 = "Khong lay duoc Robot.Project.";
					return false;
				}
				string_0 = "Khong tim thay phan mem Robot Structural Analysis tren may tinh (chua cai dat hoac chua dang ky COM).";
				return false;
			}
			catch (Exception ex2)
			{
				string_0 = "Loi xuat sang Autodesk Robot: " + ex2.Message;
				return false;
			}
		}
		string_0 = "Du lieu mo hinh rong.";
		return false;
	}

	internal static bool je8KLC6piSmSkIQm5cfl()
	{
		return m2Fp0T6pCjkxtVbKlXL0 == null;
	}
}

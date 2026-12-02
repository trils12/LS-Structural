using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Unsorted;

internal class EtabsConnectionProbe
{
	internal static object DOwPZ2hI2DCTjv2TDZGt;

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void IA0lm2iheR([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	private static void Main()
	{
		try
		{
			IA0lm2iheR("CSI.ETABS.API.ETABSObject", out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
			Console.WriteLine("Connected to ETABS.");
			dynamic val = ppunk;
			dynamic val2 = val.SapModel;
			int num = 0;
			int[] array = null;
			string[] array2 = null;
			val2.SelectObj.GetSelected(ref num, ref array, ref array2);
			Console.WriteLine("Selected Items: " + num);
			if (num > 0)
			{
				for (int i = 0; i < num; i++)
				{
					Console.WriteLine("- Name: " + array2[i] + ", Type: " + array[i]);
				}
			}
			dynamic val3 = val2.Results;
			Type type = val3.GetType();
			Console.WriteLine("RESULTS TYPE: " + type.FullName);
			MethodInfo[] methods = type.GetMethods();
			IEnumerable<string> enumerable = (from m in methods
				where m.Name.Contains("Force")
				select m.Name).Distinct();
			Console.WriteLine("FORCE METHODS:");
			foreach (string item in enumerable)
			{
				Console.WriteLine(" " + item);
			}
			IEnumerable<string> enumerable2 = (from m in methods
				where m.Name.Contains("Strip")
				select m.Name).Distinct();
			Console.WriteLine("STRIP METHODS:");
			foreach (string item2 in enumerable2)
			{
				Console.WriteLine(" " + item2);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
	}

	internal static bool qgV1U1hIfQ1278tCRGme()
	{
		return DOwPZ2hI2DCTjv2TDZGt == null;
	}
}

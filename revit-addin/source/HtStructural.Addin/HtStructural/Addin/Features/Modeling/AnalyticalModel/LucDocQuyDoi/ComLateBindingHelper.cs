using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.LucDocQuyDoi;

internal static class ComLateBindingHelper
{
	internal static object dnCVO26Kgul2r8wWWDBm;

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void lanNTVA7lBP([MarshalAs(UnmanagedType.LPWStr)] string string_0, out Guid guid_0);

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid id, nint reserved, [MarshalAs(UnmanagedType.IUnknown)] out object value);

	public static object Active(string progId)
	{
		lanNTVA7lBP(progId, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var value);
		return value ?? throw new InvalidOperationException("Chưa có phiên phần mềm đang mở.");
	}

	public static object Get(object target, string name)
	{
		return UumNTHklgxv(target, name, BindingFlags.GetProperty, null);
	}

	public static object eAFNTn7xW0T(object object_1, string string_0, params object[] args)
	{
		return UumNTHklgxv(object_1, string_0, BindingFlags.InvokeMethod, args);
	}

	public static void I1cNTsvhhic(object object_1, string string_0, object object_2)
	{
		UumNTHklgxv(object_1, string_0, BindingFlags.SetProperty, new object[1] { object_2 });
	}

	private static object UumNTHklgxv(object object_1, string string_0, BindingFlags bindingFlags_0, object[] object_2)
	{
		if (object_1 != null)
		{
			try
			{
				return object_1.GetType().InvokeMember(string_0, bindingFlags_0, null, object_1, object_2);
			}
			catch (TargetInvocationException ex)
			{
				Exception? innerException = ex.InnerException;
				object obj;
				if (innerException != null)
				{
					obj = innerException.Message;
					if (obj != null)
					{
						goto IL_0037;
					}
				}
				else
				{
					obj = null;
				}
				obj = ex.Message;
				goto IL_0037;
				IL_0037:
				throw new InvalidOperationException(string_0 + ": " + (string?)obj, ex);
			}
		}
		throw new InvalidOperationException("API không trả về đối tượng: " + string_0);
	}

	public static double Number(object value)
	{
		if (value != null)
		{
			double num = Convert.ToDouble(value, CultureInfo.InvariantCulture);
			if (!SeismicCheckCalculator.L4iNcd7Hxhm(num))
			{
				throw new InvalidOperationException("API trả về số liệu không hữu hạn.");
			}
			return num;
		}
		throw new InvalidOperationException("API trả về số liệu trống.");
	}

	public static void Release(object value)
	{
		if (value != null && Marshal.IsComObject(value))
		{
			Marshal.ReleaseComObject(value);
		}
	}

	internal static bool bGVnpI6KaVcUlkg7tEfL()
	{
		return dnCVO26Kgul2r8wWWDBm == null;
	}
}

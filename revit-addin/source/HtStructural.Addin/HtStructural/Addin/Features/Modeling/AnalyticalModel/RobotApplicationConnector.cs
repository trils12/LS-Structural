using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class RobotApplicationConnector : IDisposable
{
	private object Bb3msCjq8Su;

	private bool VSAmsiIUPsN;

	[CompilerGenerated]
	private string rH0mseOtBlf;

	private static object mbQ3KJ6PgvQLOWyvela3;

	public bool IsConnected => VSAmsiIUPsN;

	public string LastError
	{
		[CompilerGenerated]
		get
		{
			return rH0mseOtBlf;
		}
		[CompilerGenerated]
		private set
		{
			rH0mseOtBlf = value;
		}
	}

	public object RobotApplication => Bb3msCjq8Su;

	public bool Connect()
	{
		try
		{
			Process[] processesByName = Process.GetProcessesByName("Robot");
			Process process = null;
			Process[] array = processesByName;
			foreach (Process process2 in array)
			{
				try
				{
					if (process2.MainWindowHandle != IntPtr.Zero)
					{
						process = process2;
					}
					else
					{
						process2.Kill();
					}
				}
				catch
				{
				}
			}
			if (process != null)
			{
				try
				{
					string fileName = process.MainModule.FileName;
					Type typeFromProgID = Type.GetTypeFromProgID("Robot.Application");
					if (typeFromProgID != null)
					{
						string text = typeFromProgID.GUID.ToString("B").ToUpper();
						string subkey = "Software\\Classes\\CLSID\\" + text + "\\LocalServer32";
						using RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(subkey);
						registryKey?.SetValue(null, fileName);
					}
				}
				catch
				{
				}
			}
			Type typeFromProgID2 = Type.GetTypeFromProgID("Robot.Application");
			if (typeFromProgID2 == null)
			{
				LastError = "Không tìm thấy cài đặt Robot Structural Analysis trên máy (Thiếu ProgID).";
				return false;
			}
			Bb3msCjq8Su = Activator.CreateInstance(typeFromProgID2);
			if (Bb3msCjq8Su != null)
			{
				VSAmsiIUPsN = true;
				if (JqKmsn4Fmp7(Bb3msCjq8Su, "Project") != null)
				{
					return true;
				}
				VSAmsiIUPsN = false;
				return false;
			}
		}
		catch (COMException ex) when (ex.ErrorCode == -2147221021)
		{
			VSAmsiIUPsN = false;
			LastError = "Lỗi phân quyền đặc quyền (UAC). Nếu Robot chạy bằng 'Run as Administrator' thì Revit cũng PHẢI chạy bằng 'Run as Administrator' (hoặc ngược lại cả 2 chạy bình thường). Vui lòng kiểm tra lại.";
		}
		catch (Exception ex2)
		{
			VSAmsiIUPsN = false;
			LastError = ex2.Message;
		}
		return VSAmsiIUPsN;
	}

	public object JqKmsn4Fmp7(object object_2, string string_1)
	{
		if (object_2 != null)
		{
			try
			{
				return object_2.GetType().InvokeMember(string_1, BindingFlags.GetProperty, null, object_2, null);
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	public void H6UmssOJ9vK(object object_2, string string_1, object object_3)
	{
		if (object_2 != null)
		{
			try
			{
				object_2.GetType().InvokeMember(string_1, BindingFlags.SetProperty, null, object_2, new object[1] { object_3 });
			}
			catch
			{
			}
		}
	}

	public object m11msHmsXiX(object object_2, string string_1, object[] object_3)
	{
		if (object_2 != null)
		{
			try
			{
				return object_2.GetType().InvokeMember(string_1, BindingFlags.InvokeMethod, null, object_2, object_3);
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	public object fmymsUNgwSW(object object_2, string string_1, object[] object_3, ParameterModifier[] parameterModifier_0)
	{
		if (object_2 == null)
		{
			return null;
		}
		try
		{
			return object_2.GetType().InvokeMember(string_1, BindingFlags.InvokeMethod, null, object_2, object_3, parameterModifier_0, null, null);
		}
		catch
		{
			return null;
		}
	}

	public void Dispose()
	{
		if (Bb3msCjq8Su != null)
		{
			Marshal.ReleaseComObject(Bb3msCjq8Su);
			Bb3msCjq8Su = null;
		}
		VSAmsiIUPsN = false;
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void DGbmsL0VywI([MarshalAs(UnmanagedType.LPWStr)] string string_1, out Guid guid_0);

	public static object GetActiveObject(string progId)
	{
		try
		{
			DGbmsL0VywI(progId, out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
			return ppunk;
		}
		catch
		{
			return null;
		}
	}

	internal static bool SQyNXE6Pa8n4fwQgBi37()
	{
		return mbQ3KJ6PgvQLOWyvela3 == null;
	}
}

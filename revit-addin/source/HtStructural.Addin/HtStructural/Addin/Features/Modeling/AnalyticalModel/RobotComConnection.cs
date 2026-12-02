using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class RobotComConnection : IDisposable
{
	private object HeYm8XnMuHk;

	private readonly List<string> eaDm80eBxoh = new List<string>();

	[CompilerGenerated]
	private bool jPnm82cc0DP;

	[CompilerGenerated]
	private string eXnm8fTRRkM = string.Empty;

	[CompilerGenerated]
	private int zPxm8IlO2Lo;

	[CompilerGenerated]
	private bool CMAm8yOOkRN;

	[CompilerGenerated]
	private string Bt5m8SQDvIY = string.Empty;

	internal static object Cm7dLI6Gc5JoSAyFkZdM;

	public object App => HeYm8XnMuHk;

	public bool LastOk
	{
		[CompilerGenerated]
		get
		{
			return jPnm82cc0DP;
		}
		[CompilerGenerated]
		private set
		{
			jPnm82cc0DP = value;
		}
	}

	public string LastError
	{
		[CompilerGenerated]
		get
		{
			return eXnm8fTRRkM;
		}
		[CompilerGenerated]
		private set
		{
			eXnm8fTRRkM = value;
		}
	}

	public IReadOnlyList<string> Errors => eaDm80eBxoh;

	public int CallCount
	{
		[CompilerGenerated]
		get
		{
			return zPxm8IlO2Lo;
		}
		[CompilerGenerated]
		private set
		{
			zPxm8IlO2Lo = value;
		}
	}

	public bool IsConnected
	{
		[CompilerGenerated]
		get
		{
			return CMAm8yOOkRN;
		}
		[CompilerGenerated]
		private set
		{
			CMAm8yOOkRN = value;
		}
	}

	public string ProcessInfo
	{
		[CompilerGenerated]
		get
		{
			return Bt5m8SQDvIY;
		}
		[CompilerGenerated]
		private set
		{
			Bt5m8SQDvIY = value;
		}
	}

	public bool Connect()
	{
		LastOk = false;
		LastError = string.Empty;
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
						continue;
					}
					LogHelper.Log($"[RobotCom] Kill tien trinh Robot mo coi PID={process2.Id}");
					process2.Kill();
				}
				catch (Exception ex)
				{
					LogHelper.WjZndVAcK3k($"[RobotCom] Khong kiem tra duoc PID={process2.Id}: {ex.Message}");
				}
			}
			if (process == null)
			{
				LastError = "Khong tim thay Robot Structural Analysis dang mo. Hay mo Robot (va mo/tao mot project) truoc khi xuat.";
				eaDm80eBxoh.Add(LastError);
				return false;
			}
			int num = processesByName.Length - 1;
			ProcessInfo = $"PID {process.Id} - \"{process.MainWindowTitle}\"" + ((num <= 0) ? string.Empty : $" (con {num} tien trinh Robot khac)");
			LogHelper.Log("[RobotCom] Robot dang chay: " + ProcessInfo);
			int int_ = processesByName.Length;
			if (!nIym8Jycq30(process))
			{
				LastError = "Robot dang chay voi quyen Administrator con Revit thi khong (khong doc duoc " + $"thong tin tien trinh Robot PID {process.Id}). UAC se chan Revit bam vao " + "phien Robot nay, va Windows se mo mot phien Robot moi rong khong - moi thu se bao loi vo nghia.\n\nCach xu ly: dong Robot roi mo lai BINH THUONG (khong 'Run as administrator'). Hoac chay Revit cung quyen Administrator. Ca hai phai cung muc quyen.";
				eaDm80eBxoh.Add(LastError);
				LogHelper.dJPnYzDI6v1("[RobotCom] " + LastError);
				return false;
			}
			HeYm8XnMuHk = GetActiveObject("Robot.Application");
			if (HeYm8XnMuHk != null)
			{
				LogHelper.Log("[RobotCom] Bam duoc vao phien Robot dang chay qua ROT.");
			}
			if (HeYm8XnMuHk == null)
			{
				bool flag = uZqm8DaDj8S(process);
				Type typeFromProgID = Type.GetTypeFromProgID("Robot.Application");
				if (typeFromProgID == null)
				{
					LastError = "Khong tim thay ProgID 'Robot.Application' - Robot chua cai dat dung cach.";
					eaDm80eBxoh.Add(LastError);
					return false;
				}
				HeYm8XnMuHk = Activator.CreateInstance(typeFromProgID);
				if (!flag)
				{
					LogHelper.WjZndVAcK3k("[RobotCom] Khong ghi duoc registry de bam phien - co the da mo phien Robot moi.");
				}
			}
			if (HeYm8XnMuHk == null)
			{
				LastError = "Khong tao duoc doi tuong Robot.Application.";
				eaDm80eBxoh.Add(LastError);
				return false;
			}
			if (FLMm8bOgJEO(int_))
			{
				IsConnected = true;
				LastOk = true;
				LogHelper.Log("[RobotCom] Ket noi Robot thanh cong va da xac nhan.");
				return true;
			}
			HeYm8XnMuHk = null;
			return false;
		}
		catch (COMException ex2) when (ex2.ErrorCode == -2147221021)
		{
			LastError = "Loi phan quyen (UAC). Neu Robot chay 'Run as Administrator' thi Revit cung PHAI chay Administrator - hoac ca hai cung chay quyen thuong.";
			eaDm80eBxoh.Add(LastError);
			return false;
		}
		catch (Exception exception_)
		{
			LastError = rdCm86MFy0R(exception_);
			eaDm80eBxoh.Add("[Connect] " + LastError);
			return false;
		}
	}

	private static bool nIym8Jycq30(Process process_0)
	{
		try
		{
			return !string.IsNullOrEmpty(process_0.MainModule?.FileName);
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k($"[RobotCom] Khong doc duoc MainModule cua PID {process_0.Id}: {ex.Message}");
			return false;
		}
	}

	private static bool uZqm8DaDj8S(Process process_0)
	{
		try
		{
			string fileName = process_0.MainModule.FileName;
			Type typeFromProgID = Type.GetTypeFromProgID("Robot.Application");
			if (!(typeFromProgID == null))
			{
				string text = typeFromProgID.GUID.ToString("B").ToUpper();
				string subkey = "Software\\Classes\\CLSID\\" + text + "\\LocalServer32";
				using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(subkey))
				{
					if (registryKey == null)
					{
						return false;
					}
					registryKey.SetValue(null, fileName);
				}
				LogHelper.Log("[RobotCom] Spoof CLSID " + text + " -> " + fileName);
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("[RobotCom] Spoof registry that bai: " + ex.Message);
			return false;
		}
	}

	private bool FLMm8bOgJEO(int int_1)
	{
		object obj = Get(HeYm8XnMuHk, "Project");
		if (obj == null)
		{
			LastError = "Ket noi duoc Robot nhung khong doc duoc Project: " + LastError;
			eaDm80eBxoh.Add(LastError);
			return false;
		}
		object obj2 = Get(obj, "Structure");
		object obj3 = ((obj2 == null) ? null : Get(obj2, "Nodes"));
		if (((obj3 != null) ? Get(obj3, "FreeNumber") : null) == null)
		{
			object obj4 = Get(obj, "IsActive");
			bool flag = false;
			if (obj4 != null)
			{
				try
				{
					flag = Convert.ToBoolean(obj4);
				}
				catch
				{
				}
			}
			if (flag)
			{
				int num = Process.GetProcessesByName("Robot").Length;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Ket noi duoc mot phien Robot nhung phien do KHONG dung duoc ");
				stringBuilder.Append("(doc Structure.Nodes.FreeNumber tra loi: ").Append(LastError).Append("). ");
				if (num > int_1)
				{
					StringBuilder stringBuilder2 = stringBuilder;
					StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(36, 2, stringBuilder2);
					handler.AppendLiteral("So tien trinh Robot tang tu ");
					handler.AppendFormatted(int_1);
					handler.AppendLiteral(" len ");
					handler.AppendFormatted(num);
					handler.AppendLiteral(" - ");
					stringBuilder2.Append(ref handler);
					stringBuilder.Append("da co MOT PHIEN ROBOT MOI duoc khoi dong thay vi bam vao phien ban dang mo. ");
				}
				stringBuilder.Append("Cach xu ly: dong het Robot, mo lai DUY NHAT mot phien va mo san mot project, ");
				stringBuilder.Append("roi xuat lai. Neu van loi, hay chay Revit va Robot cung muc quyen ");
				stringBuilder.Append("(cung Administrator hoac cung khong).");
				LastError = stringBuilder.ToString();
				eaDm80eBxoh.Add(LastError);
				LogHelper.dJPnYzDI6v1("[RobotCom] " + LastError);
				return false;
			}
			LogHelper.Log("[RobotCom] Ket noi duoc nhung Robot chua mo project nao - se tao project moi o buoc sau.");
			return true;
		}
		return true;
	}

	public object Get(object target, string property)
	{
		LastOk = false;
		LastError = string.Empty;
		CallCount++;
		if (target != null)
		{
			try
			{
				object? result = target.GetType().InvokeMember(property, BindingFlags.GetProperty, null, target, null);
				LastOk = true;
				return result;
			}
			catch (Exception exception_)
			{
				LastError = "Get('" + property + "'): " + rdCm86MFy0R(exception_);
				vJsm8Q9VDeV(LastError);
				return null;
			}
		}
		LastError = "Get('" + property + "') tren doi tuong null";
		vJsm8Q9VDeV(LastError);
		return null;
	}

	public object BKdm8vF1prK(object object_2, string string_2)
	{
		object obj = object_2;
		string[] array = string_2.Split('.');
		int num = 0;
		string text;
		while (true)
		{
			if (num >= array.Length)
			{
				LastOk = true;
				return obj;
			}
			text = array[num];
			obj = Get(obj, text);
			if (obj == null)
			{
				break;
			}
			num++;
		}
		LastError = $"GetPath('{string_2}') dut tai '{text}': {LastError}";
		return null;
	}

	public bool Set(object target, string property, object value)
	{
		LastOk = false;
		LastError = string.Empty;
		CallCount++;
		if (target != null)
		{
			try
			{
				target.GetType().InvokeMember(property, BindingFlags.SetProperty, null, target, new object[1] { value });
				LastOk = true;
				return true;
			}
			catch (Exception exception_)
			{
				LastError = $"Set('{property}' = {value}): {rdCm86MFy0R(exception_)}";
				vJsm8Q9VDeV(LastError);
				return false;
			}
		}
		LastError = "Set('" + property + "') tren doi tuong null";
		vJsm8Q9VDeV(LastError);
		return false;
	}

	public object iPnm8BEC5XZ(object object_2, string string_2, params object[] args)
	{
		LastOk = false;
		LastError = string.Empty;
		CallCount++;
		if (object_2 == null)
		{
			LastError = "Call('" + string_2 + "') tren doi tuong null";
			vJsm8Q9VDeV(LastError);
			return null;
		}
		try
		{
			object? result = object_2.GetType().InvokeMember(string_2, BindingFlags.InvokeMethod, null, object_2, args);
			LastOk = true;
			return result;
		}
		catch (Exception exception_)
		{
			LastError = $"Call('{string_2}'({yITm8rBa0Pb(args)})): {rdCm86MFy0R(exception_)}";
			vJsm8Q9VDeV(LastError);
			return null;
		}
	}

	public object jerm8GuIPa3(object object_2, string string_2, object[] object_3, ParameterModifier[] parameterModifier_0)
	{
		LastOk = false;
		LastError = string.Empty;
		CallCount++;
		if (object_2 == null)
		{
			LastError = "CallWithRef('" + string_2 + "') tren doi tuong null";
			vJsm8Q9VDeV(LastError);
			return null;
		}
		try
		{
			object? result = object_2.GetType().InvokeMember(string_2, BindingFlags.InvokeMethod, null, object_2, object_3, parameterModifier_0, null, null);
			LastOk = true;
			return result;
		}
		catch (Exception exception_)
		{
			LastError = "CallWithRef('" + string_2 + "'): " + rdCm86MFy0R(exception_);
			vJsm8Q9VDeV(LastError);
			return null;
		}
	}

	public int wVXm8hPeS8J(object object_2, string string_2, params object[] args)
	{
		object obj = iPnm8BEC5XZ(object_2, string_2, args);
		if (!LastOk || obj == null)
		{
			return -1;
		}
		try
		{
			return Convert.ToInt32(obj);
		}
		catch
		{
			LastError = $"Call('{string_2}') tra ve '{obj}' khong ep duoc sang int";
			vJsm8Q9VDeV(LastError);
			return -1;
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void pmmm8w38DEh([MarshalAs(UnmanagedType.LPWStr)] string string_2, out Guid guid_0);

	private static object GetActiveObject(string progId)
	{
		try
		{
			pmmm8w38DEh(progId, out var guid_);
			GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
			return ppunk;
		}
		catch
		{
			return null;
		}
	}

	private void vJsm8Q9VDeV(string string_2)
	{
		eaDm80eBxoh.Add(string_2);
		LogHelper.WjZndVAcK3k("[RobotCom] " + string_2);
	}

	public static string rdCm86MFy0R(Exception exception_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (Exception ex = exception_0; ex != null; ex = ex.InnerException)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" <- ");
			}
			stringBuilder.Append(ex.GetType().Name).Append(": ").Append(ex.Message);
			if (ex is COMException ex2)
			{
				stringBuilder.Append(" (HRESULT 0x").Append(((uint)ex2.ErrorCode).ToString("X8")).Append(')');
			}
		}
		return stringBuilder.ToString();
	}

	private static string yITm8rBa0Pb(object object_2)
	{
		if (object_2 == null || ((Array)object_2).Length == 0)
		{
			return string.Empty;
		}
		string[] array = new string[((Array)object_2).Length];
		int num;
		object obj2;
		for (int i = 0; i < ((Array)object_2).Length; array[num] = (string)obj2, i++)
		{
			num = i;
			object obj = ((object[])object_2)[i];
			if (obj == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = obj.ToString();
				if (obj2 != null)
				{
					continue;
				}
			}
			obj2 = "null";
		}
		return string.Join(", ", array);
	}

	public void Dispose()
	{
		if (HeYm8XnMuHk != null)
		{
			try
			{
				Marshal.ReleaseComObject(HeYm8XnMuHk);
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k("[RobotCom] ReleaseComObject that bai: " + ex.Message);
			}
			HeYm8XnMuHk = null;
		}
		IsConnected = false;
	}

	internal static bool AJf4pm6GTeyv9v5q5fty()
	{
		return Cm7dLI6Gc5JoSAyFkZdM == null;
	}
}

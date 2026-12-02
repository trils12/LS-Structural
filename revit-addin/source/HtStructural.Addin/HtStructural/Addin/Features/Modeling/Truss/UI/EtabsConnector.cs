using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.Truss.UI;

public sealed class EtabsConnector : IDisposable
{
	private cOAPI DARj9wlipSR;

	[CompilerGenerated]
	private cSapModel xHuj9QT7u07;

	[CompilerGenerated]
	private string D00j96nLr63;

	internal static object HFFwkU6XAvPhYlHeuZgk;

	public cSapModel Model
	{
		[CompilerGenerated]
		get
		{
			return xHuj9QT7u07;
		}
		[CompilerGenerated]
		private set
		{
			xHuj9QT7u07 = value;
		}
	}

	public bool IsReady => Model != null;

	public string FilePath
	{
		[CompilerGenerated]
		get
		{
			return D00j96nLr63;
		}
		[CompilerGenerated]
		private set
		{
			D00j96nLr63 = value;
		}
	}

	public EtabsConnector()
	{
		CsiApiAssemblyResolver.Dq7MaVQPbYH();
	}

	public static List<TrussEtabsProcessInfo> b7Yj9vas9Kh()
	{
		List<TrussEtabsProcessInfo> list = new List<TrussEtabsProcessInfo>();
		try
		{
			Process[] processesByName = Process.GetProcessesByName("ETABS");
			foreach (Process process in processesByName)
			{
				try
				{
					string text = process.MainWindowTitle;
					if (string.IsNullOrWhiteSpace(text))
					{
						text = "ETABS";
					}
					list.Add(new TrussEtabsProcessInfo
					{
						Pid = process.Id,
						Title = text
					});
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return list;
	}

	public bool ulEj9BvJUPW(int int_0, out string string_1, bool bool_0 = true)
	{
		string_1 = string.Empty;
		try
		{
			object obj = null;
			try
			{
				Helper obj2 = new Helper();
				MethodInfo method = typeof(Helper).GetMethod("GetObjectProcess", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (method != null)
				{
					obj = method.Invoke(obj2, new object[2] { "CSI.ETABS.API.ETABSObject", int_0 });
				}
			}
			catch
			{
			}
			if (obj == null)
			{
				obj = GetActiveObject("CSI.ETABS.API.ETABSObject");
			}
			if (obj == null)
			{
				string_1 = $"Khong the ket noi den ETABS (PID={int_0}).";
				return false;
			}
			DARj9wlipSR = (cOAPI)obj;
			Model = DARj9wlipSR.SapModel;
			FilePath = Model.GetModelFilename();
			if (bool_0 && !Model.GetModelIsLocked())
			{
				string_1 = "Mo hinh chua duoc phan tich (Chua khoa).\nVui long chay Analysis trong ETABS truoc.";
				return false;
			}
			Model.SetPresentUnits(eUnits.kN_m_C);
			return true;
		}
		catch (COMException ex)
		{
			string_1 = $"Khong the ket noi ETABS (PID={int_0}).\n({ex.Message})";
			return false;
		}
		catch (Exception ex2)
		{
			string_1 = "Loi ket noi: " + ex2.Message;
			return false;
		}
	}

	public bool JDAj9GADoon(out string string_1, bool bool_0 = true)
	{
		string_1 = string.Empty;
		try
		{
			object activeObject = GetActiveObject("CSI.ETABS.API.ETABSObject");
			DARj9wlipSR = (cOAPI)activeObject;
			if (DARj9wlipSR != null)
			{
				Model = DARj9wlipSR.SapModel;
				FilePath = Model.GetModelFilename();
				if (!bool_0 || Model.GetModelIsLocked())
				{
					Model.SetPresentUnits(eUnits.kN_m_C);
					return true;
				}
				string_1 = "Mo hinh chua duoc phan tich (Chua khoa).\nVui long chay Analysis trong ETABS truoc.";
				return false;
			}
			string_1 = "Khong the lay duoc ETABSObject.";
			return false;
		}
		catch (COMException ex)
		{
			string_1 = "Khong tim thay ETABS dang chay.\n(" + ex.Message + ")";
			return false;
		}
		catch (Exception ex2)
		{
			string_1 = "Loi ket noi: " + ex2.Message;
			return false;
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgID", PreserveSig = false)]
	private static extern void hjPj9hGLSuZ([MarshalAs(UnmanagedType.LPWStr)] string string_1, out Guid guid_0);

	public static object GetActiveObject(string progId)
	{
		hjPj9hGLSuZ(progId, out var guid_);
		GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk);
		return ppunk;
	}

	public void Dispose()
	{
		Model = null;
		DARj9wlipSR = null;
	}

	internal static bool uFA93p6XFr4yx7v9EbYe()
	{
		return HFFwkU6XAvPhYlHeuZgk == null;
	}
}

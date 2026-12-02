using System;
using System.Runtime.InteropServices;

namespace HtStructural.Addin.Features.Rebar.Column.Main;

public class ColumnAutoCadConnector : IDisposable
{
	private dynamic zgoCVzIEb0D;

	private dynamic cGhCnV8mcK8;

	private dynamic serCnnttyNd;

	private dynamic Ee2Cns1X68y;

	private bool E9CCnH4Y6vI;

	private static object mA1ogNwg3XJ5SYagM67s;

	public bool IsConnected => zgoCVzIEb0D != null && cGhCnV8mcK8 != null;

	public string DocumentName
	{
		get
		{
			if (!IsConnected)
			{
				return "";
			}
			return (string)cGhCnV8mcK8.Name;
		}
	}

	public string DocumentPath
	{
		get
		{
			if (!IsConnected)
			{
				return "";
			}
			return (string)cGhCnV8mcK8.Path;
		}
	}

	[DllImport("oleaut32.dll", PreserveSig = false)]
	private static extern void GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	private static object BRnCVAtT8jw(string string_0)
	{
		Type typeFromProgID = Type.GetTypeFromProgID(string_0);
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

	public bool Connect(out string errorMsg)
	{
		errorMsg = "";
		try
		{
			object obj = BRnCVAtT8jw("AutoCAD.Application");
			if (obj != null)
			{
				zgoCVzIEb0D = obj;
				cGhCnV8mcK8 = zgoCVzIEb0D.ActiveDocument;
				if (!((cGhCnV8mcK8 == null) ? true : false))
				{
					serCnnttyNd = cGhCnV8mcK8.ModelSpace;
					Ee2Cns1X68y = cGhCnV8mcK8.PaperSpace;
					return true;
				}
				errorMsg = "Khong tim thay ban ve dang mo trong AutoCAD.";
				return false;
			}
			errorMsg = "Khong tim thay phan mem AutoCAD dang chay. Vui long mo AutoCAD truoc.";
			return false;
		}
		catch (Exception ex)
		{
			zgoCVzIEb0D = null;
			cGhCnV8mcK8 = null;
			serCnnttyNd = null;
			Ee2Cns1X68y = null;
			errorMsg = "Loi ket noi AutoCAD: " + ex.Message;
			return false;
		}
	}

	public dynamic KNJCVFrmWQ1()
	{
		return serCnnttyNd;
	}

	public dynamic cyQCVYdHUqX()
	{
		return Ee2Cns1X68y;
	}

	public dynamic grhCVd3ewQy(string string_0)
	{
		if (!string.Equals(string_0, "paper", StringComparison.OrdinalIgnoreCase))
		{
			return serCnnttyNd;
		}
		return Ee2Cns1X68y;
	}

	public dynamic ourCVpkUHCT()
	{
		return cGhCnV8mcK8;
	}

	public dynamic CrrCVtIbYX1()
	{
		return zgoCVzIEb0D;
	}

	public void Dispose()
	{
		if (E9CCnH4Y6vI)
		{
			return;
		}
		if (serCnnttyNd != null)
		{
			try
			{
				Marshal.ReleaseComObject(serCnnttyNd);
			}
			catch
			{
			}
			serCnnttyNd = null;
		}
		if (Ee2Cns1X68y != null)
		{
			try
			{
				Marshal.ReleaseComObject(Ee2Cns1X68y);
			}
			catch
			{
			}
			Ee2Cns1X68y = null;
		}
		if (cGhCnV8mcK8 != null)
		{
			try
			{
				Marshal.ReleaseComObject(cGhCnV8mcK8);
			}
			catch
			{
			}
			cGhCnV8mcK8 = null;
		}
		if (zgoCVzIEb0D != null)
		{
			try
			{
				Marshal.ReleaseComObject(zgoCVzIEb0D);
			}
			catch
			{
			}
			zgoCVzIEb0D = null;
		}
		E9CCnH4Y6vI = true;
	}

	internal static bool CgSVRWwgZliVF0GwTPZF()
	{
		return mA1ogNwg3XJ5SYagM67s == null;
	}
}

using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
// On .NET Framework both InteropServices and ...ComTypes define FILETIME/STATSTG -> disambiguate to ComTypes
using FILETIME = System.Runtime.InteropServices.ComTypes.FILETIME;
using STATSTG = System.Runtime.InteropServices.ComTypes.STATSTG;
using System.Windows;
using System.Windows.Media.Imaging;

namespace HtStructural.Addin.Features.Management.FamilyBrowser;

public static class FamilyThumbnailReader
{
	[ComImport]
	[Guid("0000000b-0000-0000-C000-000000000046")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	private interface g55AkaPD4cgKyAEBprXi
	{
		[PreserveSig]
		int DAahwKkhBoI([MarshalAs(UnmanagedType.LPWStr)] string string_0, uint uint_0, uint uint_1, uint uint_2, out IStream istream_0);

		[PreserveSig]
		int iWrhwENxyR3([MarshalAs(UnmanagedType.LPWStr)] string string_0, nint intptr_0, uint uint_0, uint uint_1, out IStream istream_0);

		[PreserveSig]
		int XKwhw4DCuky([MarshalAs(UnmanagedType.LPWStr)] string string_0, uint uint_0, uint uint_1, uint uint_2, out g55AkaPD4cgKyAEBprXi g55AkaPD4cgKyAEBprXi_0);

		[PreserveSig]
		int hqLhwowa6x6([MarshalAs(UnmanagedType.LPWStr)] string string_0, g55AkaPD4cgKyAEBprXi g55AkaPD4cgKyAEBprXi_0, uint uint_0, nint intptr_0, uint uint_1, out g55AkaPD4cgKyAEBprXi g55AkaPD4cgKyAEBprXi_1);

		[PreserveSig]
		int iQehwkTTt67(uint uint_0, [MarshalAs(UnmanagedType.LPArray)] Guid[] guid_0, nint intptr_0, g55AkaPD4cgKyAEBprXi g55AkaPD4cgKyAEBprXi_0);

		[PreserveSig]
		int DRGhwAZOBCP([MarshalAs(UnmanagedType.LPWStr)] string string_0, g55AkaPD4cgKyAEBprXi g55AkaPD4cgKyAEBprXi_0, [MarshalAs(UnmanagedType.LPWStr)] string string_1, uint uint_0);

		[PreserveSig]
		int F4XhwF1JDlS(uint uint_0);

		[PreserveSig]
		int Q5BhwYBTI5x();

		[PreserveSig]
		int ph7hwdFJJaa(uint uint_0, nint intptr_0, uint uint_1, out nint intptr_1);

		[PreserveSig]
		int uZEhwpmAPlH([MarshalAs(UnmanagedType.LPWStr)] string string_0);

		[PreserveSig]
		int duWhwt5UlhR([MarshalAs(UnmanagedType.LPWStr)] string string_0, [MarshalAs(UnmanagedType.LPWStr)] string string_1);

		[PreserveSig]
		int FbahwzPuQPs([MarshalAs(UnmanagedType.LPWStr)] string string_0, FILETIME filetime_0, FILETIME filetime_1, FILETIME filetime_2);

		[PreserveSig]
		int MfKhQVMJ4vE(ref Guid guid_0);

		[PreserveSig]
		int pUahQnZTt1N(uint uint_0, uint uint_1);

		[PreserveSig]
		int UrFhQsAnuvY(out STATSTG statstg_0, uint uint_0);
	}

	private static readonly string[] NwALGCHL6sQ;

	private static object u6GnKdwSkewa0uOmDnaB;

	[DllImport("ole32.dll", EntryPoint = "StgIsStorageFile")]
	private static extern int mmDLBthQUR5([MarshalAs(UnmanagedType.LPWStr)] string string_1);

	[DllImport("ole32.dll", EntryPoint = "StgOpenStorage")]
	private static extern int s9BLBzyjx3K([MarshalAs(UnmanagedType.LPWStr)] string string_1, nint intptr_0, uint uint_0, nint intptr_1, uint uint_1, out nint intptr_2);

	public static BitmapSource kZ4LGVDILe3(string string_1)
	{
		if (string.IsNullOrEmpty(string_1) || !File.Exists(string_1))
		{
			return null;
		}
		try
		{
			string text = Path.ChangeExtension(string_1, ".png");
			if (File.Exists(text))
			{
				return zbtLGnjGODm(text);
			}
			string text2 = Path.ChangeExtension(string_1, ".jpg");
			if (File.Exists(text2))
			{
				return zbtLGnjGODm(text2);
			}
		}
		catch
		{
		}
		try
		{
			return fR2LGsUETcH(string_1);
		}
		catch
		{
		}
		try
		{
			if (mmDLBthQUR5(string_1) == 0)
			{
				return S69LGHqghVO(string_1);
			}
		}
		catch
		{
		}
		return null;
	}

	private static BitmapSource zbtLGnjGODm(string string_1)
	{
		try
		{
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.UriSource = new Uri(string_1);
			bitmapImage.DecodePixelWidth = 128;
			bitmapImage.EndInit();
			((Freezable)bitmapImage).Freeze();
			return bitmapImage;
		}
		catch
		{
			return null;
		}
	}

	private static BitmapSource fR2LGsUETcH(string string_1)
	{
		try
		{
			return S69LGHqghVO(string_1);
		}
		catch
		{
			return null;
		}
	}

	private static BitmapSource S69LGHqghVO(string string_1)
	{
		nint intptr_ = IntPtr.Zero;
		try
		{
			if (s9BLBzyjx3K(string_1, IntPtr.Zero, 32u, IntPtr.Zero, 0u, out intptr_) != 0 || intptr_ == IntPtr.Zero)
			{
				return null;
			}
			g55AkaPD4cgKyAEBprXi g55AkaPD4cgKyAEBprXi2 = (g55AkaPD4cgKyAEBprXi)Marshal.GetObjectForIUnknown(intptr_);
			string[] nwALGCHL6sQ = NwALGCHL6sQ;
			foreach (string string_2 in nwALGCHL6sQ)
			{
				try
				{
					IStream istream_ = null;
					if (g55AkaPD4cgKyAEBprXi2.iWrhwENxyR3(string_2, IntPtr.Zero, 16u, 0u, out istream_) != 0 || istream_ == null)
					{
						continue;
					}
					try
					{
						istream_.Stat(out var pstatstg, 1);
						int num = (int)pstatstg.cbSize;
						if (num > 0 && num < 10485760)
						{
							byte[] array = new byte[num];
							nint zero = IntPtr.Zero;
							istream_.Read(array, num, zero);
							BitmapSource bitmapSource = O9dLGU0dJh0(array);
							if (bitmapSource != null)
							{
								return bitmapSource;
							}
						}
					}
					finally
					{
						Marshal.ReleaseComObject(istream_);
					}
				}
				catch
				{
				}
			}
			Marshal.ReleaseComObject(g55AkaPD4cgKyAEBprXi2);
		}
		catch
		{
		}
		finally
		{
			if (intptr_ != IntPtr.Zero)
			{
				Marshal.Release(intptr_);
			}
		}
		return null;
	}

	private static BitmapSource O9dLGU0dJh0(byte[] byte_0)
	{
		if (byte_0 != null && byte_0.Length >= 8)
		{
			try
			{
				using MemoryStream stream_ = new MemoryStream(byte_0);
				if (byte_0[0] == 137 && byte_0[1] == 80 && byte_0[2] == 78 && byte_0[3] == 71)
				{
					return f2dLGLnfFd9(stream_);
				}
				if (byte_0[0] == byte.MaxValue && byte_0[1] == 216)
				{
					return f2dLGLnfFd9(stream_);
				}
				if (byte_0[0] != 66)
				{
					return f2dLGLnfFd9(stream_);
				}
				return f2dLGLnfFd9(stream_);
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	private static BitmapSource f2dLGLnfFd9(Stream stream_0)
	{
		try
		{
			stream_0.Position = 0L;
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.StreamSource = stream_0;
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.DecodePixelWidth = 128;
			bitmapImage.EndInit();
			((Freezable)bitmapImage).Freeze();
			return bitmapImage;
		}
		catch
		{
			return null;
		}
	}

	static FamilyThumbnailReader()
	{
		NwALGCHL6sQ = new string[4] { "RevitPreview4.0", "RevitPreview3.0", "RevitPreview2.0", "RevitPreview" };
	}

	internal static bool b5j1aDwSA23nCqlrjGtf()
	{
		return u6GnKdwSkewa0uOmDnaB == null;
	}
}

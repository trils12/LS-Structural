using System;
using System.Runtime.InteropServices;
using System.Text;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

internal static class ApiKeyProtector
{
	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct YBREl1PBd6VjjCfmJgcJ
	{
		public int knvPBph6VAL;

		public nint Xy6PBtRJgy8;
	}

	private const string Prefix = "dpapi:";

	private static readonly byte[] E8AL7J8WRue;

	private static object O8RV86w1yErwcLY5dtJf;

	[DllImport("crypt32.dll", CharSet = CharSet.Unicode, EntryPoint = "CryptProtectData", SetLastError = true)]
	private static extern bool ahwL7cvkEo9(ref YBREl1PBd6VjjCfmJgcJ ybrel1PBd6VjjCfmJgcJ_0, string? string_0, ref YBREl1PBd6VjjCfmJgcJ ybrel1PBd6VjjCfmJgcJ_1, nint intptr_0, nint intptr_1, int int_0, ref YBREl1PBd6VjjCfmJgcJ ybrel1PBd6VjjCfmJgcJ_2);

	[DllImport("crypt32.dll", CharSet = CharSet.Unicode, EntryPoint = "CryptUnprotectData", SetLastError = true)]
	private static extern bool FFlL7T2toRa(ref YBREl1PBd6VjjCfmJgcJ ybrel1PBd6VjjCfmJgcJ_0, nint intptr_0, ref YBREl1PBd6VjjCfmJgcJ ybrel1PBd6VjjCfmJgcJ_1, nint intptr_1, nint intptr_2, int int_0, ref YBREl1PBd6VjjCfmJgcJ ybrel1PBd6VjjCfmJgcJ_2);

	[DllImport("kernel32.dll", EntryPoint = "LocalFree")]
	private static extern nint VAcL73m3LLC(nint intptr_0);

	public static string? IwwL7ZRbYxs(string string_0)
	{
		try
		{
			byte[] array = GtJL7ROZoSw(Encoding.UTF8.GetBytes(string_0), bool_0: true);
			return (array != null) ? ("dpapi:" + Convert.ToBase64String(array)) : null;
		}
		catch
		{
			return null;
		}
	}

	public static string? AQdL7PUergn(string string_0)
	{
		try
		{
			if (string.IsNullOrEmpty(string_0) || !string_0.StartsWith("dpapi:", StringComparison.Ordinal))
			{
				return null;
			}
			byte[] array = GtJL7ROZoSw(Convert.FromBase64String(string_0.Substring("dpapi:".Length)), bool_0: false);
			return (array != null) ? Encoding.UTF8.GetString(array) : null;
		}
		catch
		{
			return null;
		}
	}

	private static byte[]? GtJL7ROZoSw(byte[] byte_1, bool bool_0)
	{
		YBREl1PBd6VjjCfmJgcJ ybrel1PBd6VjjCfmJgcJ_ = default;
		YBREl1PBd6VjjCfmJgcJ ybrel1PBd6VjjCfmJgcJ_2 = default;
		YBREl1PBd6VjjCfmJgcJ ybrel1PBd6VjjCfmJgcJ_3 = default;
		try
		{
			ybrel1PBd6VjjCfmJgcJ_.knvPBph6VAL = byte_1.Length;
			ybrel1PBd6VjjCfmJgcJ_.Xy6PBtRJgy8 = Marshal.AllocHGlobal(byte_1.Length);
			Marshal.Copy(byte_1, 0, ybrel1PBd6VjjCfmJgcJ_.Xy6PBtRJgy8, byte_1.Length);
			ybrel1PBd6VjjCfmJgcJ_2.knvPBph6VAL = E8AL7J8WRue.Length;
			ybrel1PBd6VjjCfmJgcJ_2.Xy6PBtRJgy8 = Marshal.AllocHGlobal(E8AL7J8WRue.Length);
			Marshal.Copy(E8AL7J8WRue, 0, ybrel1PBd6VjjCfmJgcJ_2.Xy6PBtRJgy8, E8AL7J8WRue.Length);
			if (!((!bool_0) ? FFlL7T2toRa(ref ybrel1PBd6VjjCfmJgcJ_, IntPtr.Zero, ref ybrel1PBd6VjjCfmJgcJ_2, IntPtr.Zero, IntPtr.Zero, 1, ref ybrel1PBd6VjjCfmJgcJ_3) : ahwL7cvkEo9(ref ybrel1PBd6VjjCfmJgcJ_, "HtAI", ref ybrel1PBd6VjjCfmJgcJ_2, IntPtr.Zero, IntPtr.Zero, 1, ref ybrel1PBd6VjjCfmJgcJ_3)) || ybrel1PBd6VjjCfmJgcJ_3.Xy6PBtRJgy8 == IntPtr.Zero)
			{
				return null;
			}
			byte[] array = new byte[ybrel1PBd6VjjCfmJgcJ_3.knvPBph6VAL];
			Marshal.Copy(ybrel1PBd6VjjCfmJgcJ_3.Xy6PBtRJgy8, array, 0, ybrel1PBd6VjjCfmJgcJ_3.knvPBph6VAL);
			return array;
		}
		finally
		{
			if (ybrel1PBd6VjjCfmJgcJ_.Xy6PBtRJgy8 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(ybrel1PBd6VjjCfmJgcJ_.Xy6PBtRJgy8);
			}
			if (ybrel1PBd6VjjCfmJgcJ_2.Xy6PBtRJgy8 != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(ybrel1PBd6VjjCfmJgcJ_2.Xy6PBtRJgy8);
			}
			if (ybrel1PBd6VjjCfmJgcJ_3.Xy6PBtRJgy8 != IntPtr.Zero)
			{
				VAcL73m3LLC(ybrel1PBd6VjjCfmJgcJ_3.Xy6PBtRJgy8);
			}
		}
	}

	static ApiKeyProtector()
	{
		E8AL7J8WRue = Encoding.UTF8.GetBytes("HtStructural.HtAI.ApiKey.v1");
	}

	internal static bool mWJKBsw1SunYWh5csFw5()
	{
		return O8RV86w1yErwcLY5dtJf == null;
	}
}

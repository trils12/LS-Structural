using System;

namespace HtStructural.Addin.Features.Management.RC2DLibrary.UI;

public static class RC2DSupportedComponents
{
	public static readonly string[] OtwLIJPJV66;

	private static object SaP7ZMw5SplWHu98e4Mu;

	public static bool Contains(object code)
	{
		return Array.IndexOf(OtwLIJPJV66, (string)code) >= 0;
	}

	public static string[] BfSLIRCc64w(string string_1)
	{
		if (!Contains(string_1) || string_1 == "ASM_BEAM")
		{
			throw new InvalidOperationException("Chọn một Family con đã hỗ trợ. Tổ hợp mặt cắt là bước riêng.");
		}
		if (!(string_1 == "BAR_ROW"))
		{
			return new string[1] { string_1 };
		}
		return new string[2] { "BAR_SINGLE", "BAR_ROW" };
	}

	static RC2DSupportedComponents()
	{
		OtwLIJPJV66 = new string[6] { "SEC_RECT", "BAR_SINGLE", "BAR_ROW", "ST_RECT", "ST_CROSSTIE", "ASM_BEAM" };
	}

	internal static bool OYuL2aw5We4U8vtnDErj()
	{
		return SaP7ZMw5SplWHu98e4Mu == null;
	}
}

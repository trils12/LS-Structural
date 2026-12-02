using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace HtStructural.Addin.Unsorted;

public class ColorSchemeMapping
{
	[CompilerGenerated]
	private string jOYnKvW7CuA = string.Empty;

	[CompilerGenerated]
	private byte TP4nKB6g00a;

	[CompilerGenerated]
	private byte uNunKGTH31A;

	[CompilerGenerated]
	private byte AdEnKhLDbyc;

	internal static object IbOSAnhtnikYx7Yc5SSu;

	public string Type
	{
		[CompilerGenerated]
		get
		{
			return jOYnKvW7CuA;
		}
		[CompilerGenerated]
		set
		{
			jOYnKvW7CuA = value;
		}
	}

	public byte R
	{
		[CompilerGenerated]
		get
		{
			return TP4nKB6g00a;
		}
		[CompilerGenerated]
		set
		{
			TP4nKB6g00a = value;
		}
	}

	public byte G
	{
		[CompilerGenerated]
		get
		{
			return uNunKGTH31A;
		}
		[CompilerGenerated]
		set
		{
			uNunKGTH31A = value;
		}
	}

	public byte B
	{
		[CompilerGenerated]
		get
		{
			return AdEnKhLDbyc;
		}
		[CompilerGenerated]
		set
		{
			AdEnKhLDbyc = value;
		}
	}

	public Color uqGnKDTpJQ3()
	{
		return Color.FromRgb(R, G, B);
	}

	public static ColorSchemeMapping iy9nKb4PYfg(string string_1, Color color_0)
	{
		return new ColorSchemeMapping
		{
			Type = string_1,
			R = color_0.R,
			G = color_0.G,
			B = color_0.B
		};
	}

	internal static bool YooiN6hts5yXNogTGUZY()
	{
		return IbOSAnhtnikYx7Yc5SSu == null;
	}
}

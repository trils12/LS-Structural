using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace HtStructural.Addin.Features.Rebar.Slab.Main;

public sealed class SlabColorOption
{
	[CompilerGenerated]
	private string DniH4M69ypU;

	[CompilerGenerated]
	private string p1YH49Y16hX;

	private static object edF81GwNEeKrrvo3RhdQ;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return DniH4M69ypU;
		}
		[CompilerGenerated]
		set
		{
			DniH4M69ypU = value;
		}
	}

	public string Hex
	{
		[CompilerGenerated]
		get
		{
			return p1YH49Y16hX;
		}
		[CompilerGenerated]
		set
		{
			p1YH49Y16hX = value;
		}
	}

	public Brush PreviewBrush => new SolidColorBrush((Color)ColorConverter.ConvertFromString(Hex));

	internal static bool FyvfjYwN4ENCQPTG9mLZ()
	{
		return edF81GwNEeKrrvo3RhdQ == null;
	}
}

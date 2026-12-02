using System.Text;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.Truss.Models;

public class TrussSupport
{
	public static readonly bool[] PlanarOnly;

	private static object L8xRqjQGFY0Qyc3TvxG5;

	public string NodeKey { get; set; }

	public TrussSupportType Type { get; set; } = TrussSupportType.Pinned;

	public bool[] CustomDof { get; set; } = new bool[6] { true, true, true, true, false, true };

	public double LastX { get; set; }

	public double LastY { get; set; }

	[JsonIgnore]
	public int ResolvedNodeId { get; set; } = -1;

	[JsonIgnore]
	public bool IsOrphan { get; set; }

	[JsonIgnore]
	public string TypeText => Type switch
	{
		TrussSupportType.Custom => "Tuỳ chọn", 
		TrussSupportType.Pinned => "Khớp cố định", 
		TrussSupportType.RollerX => "Gối di động", 
		TrussSupportType.Fixed => "Ngàm", 
		_ => "Tự do", 
	};

	[JsonIgnore]
	public string DofText
	{
		get
		{
			bool[] array = ToEtabsRestraint();
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < 6; i++)
			{
				stringBuilder.Append((!array[i]) ? '0' : '1');
			}
			return stringBuilder.ToString();
		}
	}

	public bool[] ToEtabsRestraint()
	{
		switch (Type)
		{
		case TrussSupportType.Custom:
			if (CustomDof != null && CustomDof.Length == 6)
			{
				return (bool[])CustomDof.Clone();
			}
			return (bool[])PlanarOnly.Clone();
		case TrussSupportType.Pinned:
			return new bool[6] { true, true, true, true, false, true };
		case TrussSupportType.RollerX:
			return new bool[6] { false, true, true, true, false, true };
		default:
			return (bool[])PlanarOnly.Clone();
		case TrussSupportType.Fixed:
			return new bool[6] { true, true, true, true, true, true };
		}
	}

	static TrussSupport()
	{
		PlanarOnly = new bool[6] { false, true, false, true, false, true };
	}

	internal static bool YoUmV4QGY0588oXubkbn()
	{
		return L8xRqjQGFY0Qyc3TvxG5 == null;
	}
}

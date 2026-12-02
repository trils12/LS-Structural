using System;
using Newtonsoft.Json;

namespace HtStructural.Addin.Features.Modeling.Truss.Models;

public class TrussNodalLoad
{
	private static object N6gGvsQGKl8tp3Bdxv2W;

	public string NodeKey { get; set; }

	public string PatternName { get; set; }

	public double Fx { get; set; }

	public double Fz { get; set; }

	public double My { get; set; }

	public double LastX { get; set; }

	public double LastY { get; set; }

	[JsonIgnore]
	public int ResolvedNodeId { get; set; } = -1;

	[JsonIgnore]
	public bool IsOrphan { get; set; }

	[JsonIgnore]
	public bool HasValue => Math.Abs(Fx) + Math.Abs(Fz) + Math.Abs(My) > 1E-09;

	[JsonIgnore]
	public string StatusText
	{
		get
		{
			if (!IsOrphan)
			{
				return "OK";
			}
			return "Mất nút";
		}
	}

	public TrussNodalLoad Clone()
	{
		return (TrussNodalLoad)MemberwiseClone();
	}

	internal static bool jjA9QQQGEgMcGv5HLuA7()
	{
		return N6gGvsQGKl8tp3Bdxv2W == null;
	}
}

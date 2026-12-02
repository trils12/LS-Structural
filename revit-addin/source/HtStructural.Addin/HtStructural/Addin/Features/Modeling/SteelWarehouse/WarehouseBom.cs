using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal sealed class WarehouseBom
{
	[CompilerGenerated]
	private readonly IReadOnlyList<MemberBomItem> EBRMf5pIpyv;

	[CompilerGenerated]
	private readonly IReadOnlyList<ConnectionBomItem> ShwMfuSdkGM;

	[CompilerGenerated]
	private readonly IReadOnlyList<BomSystemSummary> joBMf1sRYZd;

	internal static object xY4vVGQ1iBDv17KskWSU;

	public IReadOnlyList<MemberBomItem> Members
	{
		[CompilerGenerated]
		get
		{
			return EBRMf5pIpyv;
		}
	}

	public IReadOnlyList<ConnectionBomItem> Connections
	{
		[CompilerGenerated]
		get
		{
			return ShwMfuSdkGM;
		}
	}

	public IReadOnlyList<BomSystemSummary> Summaries
	{
		[CompilerGenerated]
		get
		{
			return joBMf1sRYZd;
		}
	}

	public double TotalNetWeightKg => Members.Sum((MemberBomItem item) => item.NetWeightKg) + Connections.Sum((ConnectionBomItem item) => item.NetWeightKg);

	public double TotalWasteWeightKg => Members.Sum((MemberBomItem item) => item.WasteWeightKg) + Connections.Sum((ConnectionBomItem item) => item.WasteWeightKg);

	public double TotalPaintAreaM2 => Members.Sum((MemberBomItem item) => item.PaintAreaM2);

	public WarehouseBom(IEnumerable<MemberBomItem> ienumerable_0, IEnumerable<ConnectionBomItem> ienumerable_1, IEnumerable<BomSystemSummary> ienumerable_2)
	{
		EBRMf5pIpyv = new ReadOnlyCollection<MemberBomItem>(ienumerable_0.ToList());
		ShwMfuSdkGM = new ReadOnlyCollection<ConnectionBomItem>(ienumerable_1.ToList());
		joBMf1sRYZd = new ReadOnlyCollection<BomSystemSummary>(ienumerable_2.ToList());
	}

	internal static bool TlGoNkQ1e2CTgM769mdE()
	{
		return xY4vVGQ1iBDv17KskWSU == null;
	}
}

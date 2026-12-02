using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Application.Commit;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Frames;

internal sealed class CommitAction
{
	[CompilerGenerated]
	private readonly SteelWarehouseCommitActionKind KaGMgy5wm5b;

	[CompilerGenerated]
	private readonly string Cp0MgShvB8n;

	[CompilerGenerated]
	private readonly WarehouseMemberPayload? UkPMgW1QRYe;

	private static object Ga8XQ9Qat4j2ij9fO0lE;

	public SteelWarehouseCommitActionKind Kind
	{
		[CompilerGenerated]
		get
		{
			return KaGMgy5wm5b;
		}
	}

	public string ElementKey
	{
		[CompilerGenerated]
		get
		{
			return Cp0MgShvB8n;
		}
	}

	public WarehouseMemberPayload? Desired
	{
		[CompilerGenerated]
		get
		{
			return UkPMgW1QRYe;
		}
	}

	public CommitAction(SteelWarehouseCommitActionKind steelWarehouseCommitActionKind_1, string string_1, WarehouseMemberPayload? desired)
	{
		KaGMgy5wm5b = steelWarehouseCommitActionKind_1;
		Cp0MgShvB8n = string_1;
		UkPMgW1QRYe = desired;
	}

	internal static bool vkqlqRQaznRB7cwBnLZC()
	{
		return Ga8XQ9Qat4j2ij9fO0lE == null;
	}
}

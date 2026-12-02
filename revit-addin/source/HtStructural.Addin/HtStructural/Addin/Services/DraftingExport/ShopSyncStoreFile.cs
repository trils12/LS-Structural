using System;
using System.Collections.Generic;

namespace HtStructural.Addin.Services.DraftingExport;

internal class ShopSyncStoreFile
{
	private static object x9FTxVwimtI92G34dZU7;

	public int Version { get; set; } = 1;

	public Dictionary<string, ShopDomainSyncState> Entries { get; set; } = new Dictionary<string, ShopDomainSyncState>(StringComparer.OrdinalIgnoreCase);

	internal static bool lO9epKwij4m48jff9mty()
	{
		return x9FTxVwimtI92G34dZU7 == null;
	}
}

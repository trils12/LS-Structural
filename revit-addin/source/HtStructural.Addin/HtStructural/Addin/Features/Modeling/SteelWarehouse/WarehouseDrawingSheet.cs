using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal sealed class WarehouseDrawingSheet
{
	[CompilerGenerated]
	private readonly string Mk4MqLOZOX6;

	[CompilerGenerated]
	private readonly string KrAMqCBxVQR;

	[CompilerGenerated]
	private readonly string anpMqimsdki;

	[CompilerGenerated]
	private readonly IReadOnlyList<string> h3QMqedUdJw;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return Mk4MqLOZOX6;
		}
	}

	public string Number
	{
		[CompilerGenerated]
		get
		{
			return KrAMqCBxVQR;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return anpMqimsdki;
		}
	}

	public IReadOnlyList<string> ViewIds
	{
		[CompilerGenerated]
		get
		{
			return h3QMqedUdJw;
		}
	}

	public WarehouseDrawingSheet(string string_2, string string_3, string string_4, IEnumerable<string> ienumerable_0)
	{
		Mk4MqLOZOX6 = string_2;
		KrAMqCBxVQR = string_3;
		anpMqimsdki = string_4;
		h3QMqedUdJw = new ReadOnlyCollection<string>(ienumerable_0.ToList());
	}
}

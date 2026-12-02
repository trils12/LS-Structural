using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal sealed class WarehouseDrawingPackage
{
	[CompilerGenerated]
	private readonly IReadOnlyList<WarehouseDrawingView> qXfMq9yTqO0;

	[CompilerGenerated]
	private readonly IReadOnlyList<WarehouseDrawingSheet> hrnMqxLdcRY;

	[CompilerGenerated]
	private readonly DrawingTypeSelection? c0wMqm3A1e1;

	public IReadOnlyList<WarehouseDrawingView> Views
	{
		[CompilerGenerated]
		get
		{
			return qXfMq9yTqO0;
		}
	}

	public IReadOnlyList<WarehouseDrawingSheet> Sheets
	{
		[CompilerGenerated]
		get
		{
			return hrnMqxLdcRY;
		}
	}

	public DrawingTypeSelection? TypeSelection
	{
		[CompilerGenerated]
		get
		{
			return c0wMqm3A1e1;
		}
	}

	public WarehouseDrawingPackage(IEnumerable<WarehouseDrawingView> ienumerable_0, IEnumerable<WarehouseDrawingSheet> ienumerable_1, DrawingTypeSelection? typeSelection)
	{
		qXfMq9yTqO0 = new ReadOnlyCollection<WarehouseDrawingView>(ienumerable_0.ToList());
		hrnMqxLdcRY = new ReadOnlyCollection<WarehouseDrawingSheet>(ienumerable_1.ToList());
		c0wMqm3A1e1 = typeSelection;
	}
}

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Drawing;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse;

internal sealed class WarehouseDrawingView
{
	[CompilerGenerated]
	private readonly string Am7MOoF1y7s;

	[CompilerGenerated]
	private readonly string TyxMOksPqih;

	[CompilerGenerated]
	private readonly WarehouseDrawingViewKind zPMMOAHSHp4;

	[CompilerGenerated]
	private readonly IReadOnlyList<WarehouseDrawingLine> jqdMOFZe1Ec;

	[CompilerGenerated]
	private readonly IReadOnlyList<WarehouseDrawingAnnotation> pRnMOYxTxYB;

	public string Id
	{
		[CompilerGenerated]
		get
		{
			return Am7MOoF1y7s;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return TyxMOksPqih;
		}
	}

	public WarehouseDrawingViewKind Kind
	{
		[CompilerGenerated]
		get
		{
			return zPMMOAHSHp4;
		}
	}

	public IReadOnlyList<WarehouseDrawingLine> Lines
	{
		[CompilerGenerated]
		get
		{
			return jqdMOFZe1Ec;
		}
	}

	public IReadOnlyList<WarehouseDrawingAnnotation> Annotations
	{
		[CompilerGenerated]
		get
		{
			return pRnMOYxTxYB;
		}
	}

	public WarehouseDrawingView(string string_2, string string_3, WarehouseDrawingViewKind warehouseDrawingViewKind_1, IEnumerable<WarehouseDrawingLine> ienumerable_0, IEnumerable<WarehouseDrawingAnnotation> ienumerable_1)
	{
		Am7MOoF1y7s = string_2;
		TyxMOksPqih = string_3;
		zPMMOAHSHp4 = warehouseDrawingViewKind_1;
		jqdMOFZe1Ec = new ReadOnlyCollection<WarehouseDrawingLine>(ienumerable_0.ToList());
		pRnMOYxTxYB = new ReadOnlyCollection<WarehouseDrawingAnnotation>(ienumerable_1.ToList());
	}
}

using System.Collections.Generic;
using HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer.Models;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.GenericDetailer;

public static class DrawingViewDefFactory
{
	public static List<DrawingViewDef> Create()
	{
		return new List<DrawingViewDef>
		{
			new DrawingViewDef
			{
				Name = "MẶT ĐỨNG",
				Kind = DrawingViewKind.Front,
				Scale = 10
			},
			new DrawingViewDef
			{
				Name = "MẶT CẠNH",
				Kind = DrawingViewKind.Right,
				Scale = 10
			},
			new DrawingViewDef
			{
				Name = "MẶT BẰNG",
				Kind = DrawingViewKind.Top,
				Scale = 10
			},
			new DrawingViewDef
			{
				Name = "TRỤC ĐO",
				Kind = DrawingViewKind.Iso,
				Scale = 10,
				ShowHidden = false,
				ShowDims = false
			}
		};
	}
}

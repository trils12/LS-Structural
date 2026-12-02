using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class FemFoundationSnapshot
{
	[CompilerGenerated]
	private readonly List<HtPileCapModel> oYENF3yaPNY;

	[CompilerGenerated]
	private readonly List<HtStripFootingModel> LT0NFZSfOH5;

	[CompilerGenerated]
	private readonly List<HtSoilBay> fSWNFPZKSam;

	[CompilerGenerated]
	private readonly List<HtOuterVertex> xS1NFRtLcwV;

	[CompilerGenerated]
	private readonly List<HtTieBeamModel> FKrNFJk7RWQ;

	[CompilerGenerated]
	private readonly string bFYNFDSSWOV;

	[CompilerGenerated]
	private readonly bool RapNFblR2rk;

	[CompilerGenerated]
	private readonly bool qe2NFvFxO37;

	private static object RWKB3Q6ptKFsMbc0fA5d;

	public List<HtPileCapModel> PileCaps
	{
		[CompilerGenerated]
		get
		{
			return oYENF3yaPNY;
		}
	}

	public List<HtStripFootingModel> StripFootings
	{
		[CompilerGenerated]
		get
		{
			return LT0NFZSfOH5;
		}
	}

	public List<HtSoilBay> SoilBays
	{
		[CompilerGenerated]
		get
		{
			return fSWNFPZKSam;
		}
	}

	public List<HtOuterVertex> OuterPolygon
	{
		[CompilerGenerated]
		get
		{
			return xS1NFRtLcwV;
		}
	}

	public List<HtTieBeamModel> TieBeams
	{
		[CompilerGenerated]
		get
		{
			return FKrNFJk7RWQ;
		}
	}

	public string StripDirectionMode
	{
		[CompilerGenerated]
		get
		{
			return bFYNFDSSWOV;
		}
	}

	public bool StripOuterWingMode
	{
		[CompilerGenerated]
		get
		{
			return RapNFblR2rk;
		}
	}

	public bool IsSolved
	{
		[CompilerGenerated]
		get
		{
			return qe2NFvFxO37;
		}
	}

	public FemFoundationSnapshot(FoundationWorkspace foundationWorkspace_0)
	{
		bFYNFDSSWOV = foundationWorkspace_0.StripDirectionMode;
		RapNFblR2rk = foundationWorkspace_0.StripOuterWingMode;
		qe2NFvFxO37 = foundationWorkspace_0.IsSolved;
		xS1NFRtLcwV = foundationWorkspace_0.OuterPolygon.Select((HtOuterVertex v) => new HtOuterVertex
		{
			X = v.X,
			Y = v.Y,
			Type = v.Type
		}).ToList();
		fSWNFPZKSam = foundationWorkspace_0.SoilBays.Select((HtSoilBay b) => new HtSoilBay
		{
			Id = b.Id,
			Label = b.Label,
			X1 = b.X1,
			Y1 = b.Y1,
			X2 = b.X2,
			Y2 = b.Y2,
			HoleX1 = b.HoleX1,
			HoleY1 = b.HoleY1,
			HoleX2 = b.HoleX2,
			HoleY2 = b.HoleY2
		}).ToList();
		LT0NFZSfOH5 = foundationWorkspace_0.StripFootings.Select((HtStripFootingModel s) => new HtStripFootingModel
		{
			Id = s.Id,
			Name = s.Name,
			AxisName = s.AxisName,
			StartColumnId = s.StartColumnId,
			EndColumnId = s.EndColumnId,
			X1 = s.X1,
			Y1 = s.Y1,
			X2 = s.X2,
			Y2 = s.Y2,
			BeamWidth = s.BeamWidth,
			BeamHeight = s.BeamHeight,
			FlangeWidth = s.FlangeWidth,
			FlangeThickness = s.FlangeThickness,
			IsCentric = s.IsCentric,
			BoundarySide = s.BoundarySide,
			SoilModulusCz = s.SoilModulusCz,
			SoilCapacityRtc = s.SoilCapacityRtc,
			ConcreteGrade = s.ConcreteGrade,
			PMax = s.PMax,
			PMin = s.PMin,
			PAvg = s.PAvg,
			MLeft = s.MLeft,
			MMid = s.MMid,
			MRight = s.MRight,
			VMax = s.VMax,
			GoverningCombo = s.GoverningCombo
		}).ToList();
		FKrNFJk7RWQ = foundationWorkspace_0.TieBeams.Select((HtTieBeamModel t) => new HtTieBeamModel
		{
			Id = t.Id,
			Name = t.Name,
			StartCapId = t.StartCapId,
			EndCapId = t.EndCapId,
			X1 = t.X1,
			Y1 = t.Y1,
			X2 = t.X2,
			Y2 = t.Y2,
			Width = t.Width,
			Height = t.Height,
			ClearX1 = t.ClearX1,
			ClearY1 = t.ClearY1,
			ClearX2 = t.ClearX2,
			ClearY2 = t.ClearY2,
			HasClearSpan = t.HasClearSpan
		}).ToList();
		oYENF3yaPNY = foundationWorkspace_0.PileCaps.Select((HtPileCapModel c) =>
		{
			HtPileCapModel htPileCapModel = new HtPileCapModel
			{
				Id = c.Id,
				ColumnId = c.ColumnId,
				ColumnName = c.ColumnName,
				Cx = c.Cx,
				Cy = c.Cy,
				Width = c.Width,
				Length = c.Length,
				Thickness = c.Thickness,
				AngleDeg = c.AngleDeg,
				ConcreteGrade = c.ConcreteGrade,
				ColumnCenterX = c.ColumnCenterX,
				ColumnCenterY = c.ColumnCenterY,
				ColumnWidth = c.ColumnWidth,
				ColumnHeight = c.ColumnHeight,
				PresetType = c.PresetType,
				EccentricityType = c.EccentricityType,
				EdgeDistanceC0 = c.EdgeDistanceC0,
				PileShape = c.PileShape,
				PileDiameter = c.PileDiameter,
				PileSpacing = c.PileSpacing,
				CapShapeType = c.CapShapeType,
				IsFlippedX = c.IsFlippedX,
				IsFlippedY = c.IsFlippedY
			};
			foreach (HtPileModel pile in c.Piles)
			{
				htPileCapModel.Piles.Add(new HtPileModel
				{
					Id = pile.Id,
					PileCapId = pile.PileCapId,
					X = pile.X,
					Y = pile.Y,
					Diameter = pile.Diameter,
					Rallow = pile.Rallow,
					Kz = pile.Kz,
					ActualForce = pile.ActualForce,
					SettlementMm = pile.SettlementMm,
					GoverningCombo = pile.GoverningCombo
				});
			}
			return htPileCapModel;
		}).ToList();
	}

	public void DQiNFTskWa7(FoundationWorkspace foundationWorkspace_0)
	{
		foundationWorkspace_0.PileCaps.Clear();
		foundationWorkspace_0.AllPiles.Clear();
		foreach (HtPileCapModel pileCap in PileCaps)
		{
			foundationWorkspace_0.PileCaps.Add(pileCap);
			foreach (HtPileModel pile in pileCap.Piles)
			{
				foundationWorkspace_0.AllPiles.Add(pile);
			}
		}
		foundationWorkspace_0.StripFootings.Clear();
		foreach (HtStripFootingModel stripFooting in StripFootings)
		{
			foundationWorkspace_0.StripFootings.Add(stripFooting);
		}
		foundationWorkspace_0.SoilBays.Clear();
		foreach (HtSoilBay soilBay in SoilBays)
		{
			foundationWorkspace_0.SoilBays.Add(soilBay);
		}
		foundationWorkspace_0.OuterPolygon.Clear();
		foreach (HtOuterVertex item in OuterPolygon)
		{
			foundationWorkspace_0.OuterPolygon.Add(item);
		}
		foundationWorkspace_0.TieBeams.Clear();
		foreach (HtTieBeamModel tieBeam in TieBeams)
		{
			foundationWorkspace_0.TieBeams.Add(tieBeam);
		}
		foundationWorkspace_0.StripDirectionMode = StripDirectionMode;
		foundationWorkspace_0.StripOuterWingMode = StripOuterWingMode;
		foundationWorkspace_0.IsSolved = IsSolved;
		foundationWorkspace_0.znoNvDXXobd();
	}

	internal static bool RAkWL86pzpnaBSKYnACZ()
	{
		return RWKB3Q6ptKFsMbc0fA5d == null;
	}
}

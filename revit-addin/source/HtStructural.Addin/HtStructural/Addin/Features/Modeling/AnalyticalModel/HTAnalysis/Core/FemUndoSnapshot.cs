using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class FemUndoSnapshot
{
	[CompilerGenerated]
	private readonly string yMTNFwuHpva;

	[CompilerGenerated]
	private readonly List<HtNode> NjANFQyDGaW;

	[CompilerGenerated]
	private readonly List<HtColumn> cK7NF6XNN8X;

	[CompilerGenerated]
	private readonly List<HtBeam> OwUNFr3He7U;

	[CompilerGenerated]
	private readonly List<HtSlab> U5JNFX3cUXf;

	[CompilerGenerated]
	private readonly FemFoundationSnapshot? ytLNF0O7yq3;

	private static object hjbZcv6tnc1QQXQgUOHm;

	public string ActionName
	{
		[CompilerGenerated]
		get
		{
			return yMTNFwuHpva;
		}
	}

	public List<HtNode> Nodes
	{
		[CompilerGenerated]
		get
		{
			return NjANFQyDGaW;
		}
	}

	public List<HtColumn> Columns
	{
		[CompilerGenerated]
		get
		{
			return cK7NF6XNN8X;
		}
	}

	public List<HtBeam> Beams
	{
		[CompilerGenerated]
		get
		{
			return OwUNFr3He7U;
		}
	}

	public List<HtSlab> Slabs
	{
		[CompilerGenerated]
		get
		{
			return U5JNFX3cUXf;
		}
	}

	public FemFoundationSnapshot? Foundation
	{
		[CompilerGenerated]
		get
		{
			return ytLNF0O7yq3;
		}
	}

	public FemUndoSnapshot(string string_1, HtFemEngine yju4XAN5B8vaWQyoLta7_0, FoundationWorkspace? foundationEngine = null)
	{
		yMTNFwuHpva = string_1;
		if (foundationEngine != null)
		{
			ytLNF0O7yq3 = new FemFoundationSnapshot(foundationEngine);
		}
		NjANFQyDGaW = yju4XAN5B8vaWQyoLta7_0.Nodes.Select((HtNode n) => new HtNode
		{
			Id = n.Id,
			Story = n.Story,
			X = n.X,
			Y = n.Y,
			Z = n.Z,
			GridI = n.GridI,
			GridJ = n.GridJ,
			IsStairNode = n.IsStairNode,
			Ux = n.Ux,
			Uy = n.Uy,
			Uz = n.Uz
		}).ToList();
		Dictionary<int, HtNode> FfEGIKxZ53A = Nodes.ToDictionary((HtNode n) => n.Id);
		cK7NF6XNN8X = yju4XAN5B8vaWQyoLta7_0.Columns.Select((HtColumn c) => new HtColumn
		{
			Id = c.Id,
			RevitId = c.RevitId,
			PhysicalId = c.PhysicalId,
			PhysicalUniqueId = c.PhysicalUniqueId,
			PhysicalMark = c.PhysicalMark,
			Name = c.Name,
			Story = c.Story,
			GridI = c.GridI,
			GridJ = c.GridJ,
			NBot = ((c.NBot != null && FfEGIKxZ53A.ContainsKey(c.NBot.Id)) ? FfEGIKxZ53A[c.NBot.Id] : null),
			NTop = ((c.NTop != null && FfEGIKxZ53A.ContainsKey(c.NTop.Id)) ? FfEGIKxZ53A[c.NTop.Id] : null),
			RotationDeg = c.RotationDeg,
			Width = c.Width,
			Height = c.Height,
			L = c.L,
			E = c.E,
			SectionName = c.SectionName
		}).ToList();
		OwUNFr3He7U = yju4XAN5B8vaWQyoLta7_0.Beams.Select((HtBeam b) =>
		{
			HtBeam htBeam = new HtBeam
			{
				Id = b.Id,
				RevitId = b.RevitId,
				PhysicalId = b.PhysicalId,
				PhysicalUniqueId = b.PhysicalUniqueId,
				PhysicalMark = b.PhysicalMark,
				Name = b.Name,
				Story = b.Story,
				N1 = ((b.N1 != null && FfEGIKxZ53A.ContainsKey(b.N1.Id)) ? FfEGIKxZ53A[b.N1.Id] : null),
				N2 = ((b.N2 != null && FfEGIKxZ53A.ContainsKey(b.N2.Id)) ? FfEGIKxZ53A[b.N2.Id] : null),
				Dir = b.Dir,
				AxisName = b.AxisName,
				SpanIdx = b.SpanIdx,
				AxisIdx = b.AxisIdx,
				L = b.L,
				Width = b.Width,
				Height = b.Height,
				E = b.E,
				SectionName = b.SectionName,
				QWall = b.QWall,
				QSlab = b.QSlab,
				QTotal = b.QTotal
			};
			foreach (KeyValuePair<string, double> caseLineLoad in b.CaseLineLoads)
			{
				htBeam.CaseLineLoads[caseLineLoad.Key] = caseLineLoad.Value;
			}
			foreach (HtBeamPartialLoad partialLoad in b.PartialLoads)
			{
				htBeam.PartialLoads.Add(new HtBeamPartialLoad
				{
					LoadCase = partialLoad.LoadCase,
					Q = partialLoad.Q,
					StartOffset = partialLoad.StartOffset,
					Length = partialLoad.Length,
					Description = partialLoad.Description
				});
			}
			return htBeam;
		}).ToList();
		U5JNFX3cUXf = yju4XAN5B8vaWQyoLta7_0.Slabs.Select((HtSlab s) =>
		{
			HtSlab htSlab = new HtSlab
			{
				Id = s.Id,
				RevitId = s.RevitId,
				Name = s.Name,
				Story = s.Story,
				Bay = s.Bay,
				X1 = s.X1,
				X2 = s.X2,
				Y1 = s.Y1,
				Y2 = s.Y2,
				HasOpening = s.HasOpening,
				Thickness = s.Thickness,
				E = s.E,
				Boundary = s.Boundary.Select((HtVec v) => new HtVec(v.X, v.Y, v.Z)).ToList(),
				Holes = s.Holes.Select((List<HtVec> h) => h.Select((HtVec v) => new HtVec(v.X, v.Y, v.Z)).ToList()).ToList(),
				QDead = s.QDead,
				QLive = s.QLive
			};
			foreach (KeyValuePair<string, double> caseLoad in s.CaseLoads)
			{
				htSlab.CaseLoads[caseLoad.Key] = caseLoad.Value;
			}
			return htSlab;
		}).ToList();
	}

	public void dCsNFhhxymD(HtFemEngine yju4XAN5B8vaWQyoLta7_0, FoundationWorkspace? foundationEngine = null)
	{
		yju4XAN5B8vaWQyoLta7_0.Nodes.Clear();
		yju4XAN5B8vaWQyoLta7_0.Nodes.AddRange(Nodes);
		yju4XAN5B8vaWQyoLta7_0.Columns.Clear();
		yju4XAN5B8vaWQyoLta7_0.Columns.AddRange(Columns);
		yju4XAN5B8vaWQyoLta7_0.Beams.Clear();
		yju4XAN5B8vaWQyoLta7_0.Beams.AddRange(Beams);
		yju4XAN5B8vaWQyoLta7_0.Slabs.Clear();
		yju4XAN5B8vaWQyoLta7_0.Slabs.AddRange(Slabs);
		if (Foundation != null && foundationEngine != null)
		{
			Foundation.DQiNFTskWa7(foundationEngine);
		}
	}

	internal static bool aBBw2h6tsbTUsUCDHF5A()
	{
		return hjbZcv6tnc1QQXQgUOHm == null;
	}
}

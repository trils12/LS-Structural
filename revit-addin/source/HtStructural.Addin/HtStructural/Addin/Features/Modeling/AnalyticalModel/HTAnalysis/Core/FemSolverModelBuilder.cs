using System;
using System.Collections.Generic;
using System.Linq;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public static class FemSolverModelBuilder
{
	private static object lawPgS6YUpGvULcjQYfD;

	public static FemSolverModel Create(HtFemEngine e)
	{
		FemSolverModel m = new FemSolverModel();
		e.RevitLoadCases.Clear();
		e.RevitCombinations.Clear();
		string[] array = new string[4] { "Dead", "WALL", "SDL", "LL" };
		foreach (string text in array)
		{
			double num = ((text == "Dead") ? 1 : 0);
			m.QBWNWRMVfiI[text] = num;
			e.RevitLoadCases.Add(new HtRevitLoadCase
			{
				Name = text,
				SelfWeightMultiplier = num
			});
		}
		HtRevitLoadCombination htRevitLoadCombination = new HtRevitLoadCombination
		{
			Name = "UCOMBO1"
		};
		foreach (string key in m.QBWNWRMVfiI.Keys)
		{
			htRevitLoadCombination.Components[key] = 1.2;
		}
		m.Combinations[htRevitLoadCombination.Name] = htRevitLoadCombination;
		e.RevitCombinations.Add(htRevitLoadCombination);
		foreach (HtBeam beam in e.Beams)
		{
			FemMember femMember = new FemMember
			{
				Id = beam.Id,
				Name = beam.Name,
				Beam = beam,
				p8INSwraEM3 = clRN5vXdWvl(beam.N1),
				End = clRN5vXdWvl(beam.N2),
				Section = FemSectionProperties.Rectangle(beam.Width, beam.Height, 30000000.0, 0.2, 25.0),
				By4NS6TFQK1 = new HtVec(0.0, 0.0, 1.0)
			};
			m.Members.Add(femMember);
			double num2;
			if (beam.CaseLineLoads.TryGetValue("WALL", out var value))
			{
				num2 = value;
			}
			else if (beam.IsStairBeam)
			{
				num2 = 4.5;
			}
			else
			{
				num2 = ((!(beam.Dir == "X")) ? 3.5 : 8.5);
			}
			m.Loads.Add(new FemFrameLoad
			{
				PqZNSOVyZdB = beam.Id,
				Case = "WALL",
				JndNSqJn3ot = m.Nodes[femMember.p8INSwraEM3].P,
				End = m.Nodes[femMember.End].P,
				Force = new HtVec(0.0, 0.0, 0.0 - num2),
				GGQNSghhbA2 = new HtVec(0.0, 0.0, 0.0 - num2)
			});
		}
		foreach (HtColumn column in e.Columns)
		{
			int num3 = clRN5vXdWvl(column.NBot);
			int end = clRN5vXdWvl(column.NTop);
			m.Members.Add(new FemMember
			{
				Id = column.Id,
				Name = column.Name,
				Column = column,
				p8INSwraEM3 = num3,
				End = end,
				By4NS6TFQK1 = new HtVec(1.0, 0.0),
				Section = FemSectionProperties.Rectangle(column.Width, column.Height, 30000000.0, 0.2, 25.0)
			});
			if (Math.Abs(m.Nodes[num3].P.Z) < 1E-08)
			{
				m.Nodes[num3].Fixed = Enumerable.Repeat(element: true, 6).ToArray();
			}
		}
		int num4 = 1000000;
		foreach (HtSlab s in e.Slabs.Where((HtSlab htSlab) => !htSlab.HasOpening))
		{
			double elevation = e.Levels.First((HtLevel l) => l.StoryIndex == s.Story).Elevation;
			s.Boundary = new List<HtVec>
			{
				new HtVec(s.X1, s.Y1, elevation),
				new HtVec(s.X2, s.Y1, elevation),
				new HtVec(s.X2, s.Y2, elevation),
				new HtVec(s.X1, s.Y2, elevation)
			};
			m.Panels.Add(new FemPanel
			{
				Id = num4,
				Name = "S" + num4,
				Story = s.Story,
				Uq3NS2pXvGq = s.Boundary,
				Thickness = s.Thickness,
				E = 30000000.0,
				Nu = 0.2,
				B0yNSI3XRve = 25.0
			});
			m.matNWcob2df.Add(new FemPanelLoad
			{
				PanelId = num4,
				Case = "SDL",
				Force = new HtVec(0.0, 0.0, -1.5)
			});
			m.matNWcob2df.Add(new FemPanelLoad
			{
				PanelId = num4,
				Case = "LL",
				Force = new HtVec(0.0, 0.0, -2.0)
			});
			num4++;
		}
		return m;
		int clRN5vXdWvl(HtNode htNode_0)
		{
			return m.AddNode(new HtVec(htNode_0.X, htNode_0.Y, htNode_0.Z));
		}
	}

	internal static bool KEt0cu6YLmJF0ZhGAWZx()
	{
		return lawPgS6YUpGvULcjQYfD == null;
	}
}

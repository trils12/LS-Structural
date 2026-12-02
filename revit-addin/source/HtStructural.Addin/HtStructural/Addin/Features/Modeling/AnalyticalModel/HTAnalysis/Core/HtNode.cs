using System.Collections.Generic;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;

public class HtNode
{
	private static object? iGoJJT6oQ0n6eqLKHGs1;

	public int Id { get; set; }

	public double X { get; set; }

	public double Y { get; set; }

	public double Z { get; set; }

	public int Story { get; set; }

	public double GridI { get; set; }

	public double GridJ { get; set; }

	public bool IsStairNode { get; set; }

	public double Ux { get; set; }

	public double Uy { get; set; }

	public double Uz { get; set; }

	public bool[]? Restraints { get; set; }

	public double[]? Springs { get; set; }

	public List<HtJointLoadAssignment> JointLoads { get; set; } = new List<HtJointLoadAssignment>();

	public HtNode()
	{
	}

	public HtNode(int id, double x, double y, double z, int story, double gridI, double gridJ, bool isStair = false)
	{
		Id = id;
		X = x;
		Y = y;
		Z = z;
		Story = story;
		GridI = gridI;
		GridJ = gridJ;
		IsStairNode = isStair;
	}

	internal static bool TDBDcV6o6lxshVr9co9O()
	{
		return iGoJJT6oQ0n6eqLKHGs1 == null;
	}
}

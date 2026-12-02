using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Estimation.Quantity;

public class JoinPriorityMatrix
{
	[CompilerGenerated]
	private bool[][] POGU0PxDEGC;

	internal static object KAbnf2wGxftRPsny9GoV;

	public bool[][] Matrix
	{
		[CompilerGenerated]
		get
		{
			return POGU0PxDEGC;
		}
		[CompilerGenerated]
		set
		{
			POGU0PxDEGC = value;
		}
	}

	public JoinPriorityMatrix()
	{
		Matrix = new bool[7][];
		for (int i = 0; i < 7; i++)
		{
			Matrix[i] = new bool[7];
		}
		LP9U0cPEY8W();
	}

	public void LP9U0cPEY8W()
	{
		Clear();
		Matrix[1][0] = true;
		Matrix[2][0] = true;
		Matrix[3][0] = true;
		Matrix[4][0] = true;
		Matrix[5][0] = true;
		Matrix[6][0] = true;
		Matrix[2][1] = true;
		Matrix[3][1] = true;
		Matrix[4][1] = true;
		Matrix[5][1] = true;
		Matrix[6][1] = true;
		Matrix[3][2] = true;
		Matrix[4][2] = true;
		Matrix[5][2] = true;
		Matrix[6][2] = true;
		Matrix[4][3] = true;
		Matrix[5][3] = true;
		Matrix[6][3] = true;
		Matrix[5][4] = true;
		Matrix[6][4] = true;
		Matrix[6][5] = true;
	}

	public void Clear()
	{
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 7; j++)
			{
				Matrix[i][j] = false;
			}
		}
	}

	public bool EUIU0TemaBZ(StructuralJoinCategory structuralJoinCategory_0, StructuralJoinCategory structuralJoinCategory_1)
	{
		if (structuralJoinCategory_1 < StructuralJoinCategory.Column || structuralJoinCategory_1 >= (StructuralJoinCategory)7 || structuralJoinCategory_0 < StructuralJoinCategory.Column || structuralJoinCategory_0 >= (StructuralJoinCategory)7)
		{
			return false;
		}
		return Matrix[(int)structuralJoinCategory_1][(int)structuralJoinCategory_0];
	}

	public void hrwU03mrjot(StructuralJoinCategory structuralJoinCategory_0, StructuralJoinCategory structuralJoinCategory_1, bool bool_1)
	{
		if (structuralJoinCategory_0 != structuralJoinCategory_1)
		{
			Matrix[(int)structuralJoinCategory_0][(int)structuralJoinCategory_1] = bool_1;
			if (bool_1)
			{
				Matrix[(int)structuralJoinCategory_1][(int)structuralJoinCategory_0] = false;
			}
		}
	}

	public JoinPriorityMatrix ibEU0ZMbrOE()
	{
		JoinPriorityMatrix joinPriorityMatrix = new JoinPriorityMatrix();
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 7; j++)
			{
				joinPriorityMatrix.Matrix[i][j] = Matrix[i][j];
			}
		}
		return joinPriorityMatrix;
	}

	internal static bool WJ2CtlwGmyblFbyEEVNe()
	{
		return KAbnf2wGxftRPsny9GoV == null;
	}
}

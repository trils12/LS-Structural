using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class InteractionPoint
{
	[CompilerGenerated]
	private double Co0NmBLbfKN;

	[CompilerGenerated]
	private double q4ONmGx8tSA;

	[CompilerGenerated]
	private double B4tNmhGYiOR;

	[CompilerGenerated]
	private double Y9INmweq634;

	[CompilerGenerated]
	private double gPMNmQKoi06;

	private static object PIyuUD6aqcNsAcqk1wCk;

	public double N
	{
		[CompilerGenerated]
		get
		{
			return Co0NmBLbfKN;
		}
		[CompilerGenerated]
		set
		{
			Co0NmBLbfKN = value;
		}
	}

	public double Mx
	{
		[CompilerGenerated]
		get
		{
			return q4ONmGx8tSA;
		}
		[CompilerGenerated]
		set
		{
			q4ONmGx8tSA = value;
		}
	}

	public double My
	{
		[CompilerGenerated]
		get
		{
			return B4tNmhGYiOR;
		}
		[CompilerGenerated]
		set
		{
			B4tNmhGYiOR = value;
		}
	}

	public double ThetaDeg
	{
		[CompilerGenerated]
		get
		{
			return Y9INmweq634;
		}
		[CompilerGenerated]
		set
		{
			Y9INmweq634 = value;
		}
	}

	public double NeutralAxisDepth
	{
		[CompilerGenerated]
		get
		{
			return gPMNmQKoi06;
		}
		[CompilerGenerated]
		set
		{
			gPMNmQKoi06 = value;
		}
	}

	public double Mt => Math.Sqrt(Mx * Mx + My * My);

	public double N_Norm => N / 1.0;

	public double Mt_Norm => Mt / 0.25;

	public double R_Capacity => Math.Sqrt(N_Norm * N_Norm + Mt_Norm * Mt_Norm);

	internal static bool oT2BlL6agEOPE0n0tRc2()
	{
		return PIyuUD6aqcNsAcqk1wCk == null;
	}
}

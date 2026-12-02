using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhMongDonRobot;

[XmlType("RobotPadSteelBar")]
public class RobotPadSteelBar
{
	[CompilerGenerated]
	private int ck69yejIwvM;

	[CompilerGenerated]
	private int pdN9yl6htWH;

	[CompilerGenerated]
	private double Cb89yMtNu5k = 1.0;

	private static object YnFm4KQzXrIFscLK4ppw;

	public int Diameter_mm
	{
		[CompilerGenerated]
		get
		{
			return ck69yejIwvM;
		}
		[CompilerGenerated]
		set
		{
			ck69yejIwvM = value;
		}
	}

	public int Spacing_mm
	{
		[CompilerGenerated]
		get
		{
			return pdN9yl6htWH;
		}
		[CompilerGenerated]
		set
		{
			pdN9yl6htWH = value;
		}
	}

	public double As_per_m => Math.PI * (double)Diameter_mm * (double)Diameter_mm / 4.0 / (double)Spacing_mm * 1000.0;

	public double FS
	{
		[CompilerGenerated]
		get
		{
			return Cb89yMtNu5k;
		}
		[CompilerGenerated]
		set
		{
			Cb89yMtNu5k = value;
		}
	}

	public string Name => $"T{Diameter_mm}a{Spacing_mm}";

	internal static bool p21pTRQz0K9lvlMjyani()
	{
		return YnFm4KQzXrIFscLK4ppw == null;
	}
}

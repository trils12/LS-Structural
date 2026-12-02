using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class ConcreteGradeInfo
{
	[CompilerGenerated]
	private string N9dNx20GkL6 = "B30";

	[CompilerGenerated]
	private double gcXNxfIVPgO = 30.0;

	[CompilerGenerated]
	private double fAPNxIm9md3 = 17.0;

	[CompilerGenerated]
	private double VbjNxy9Rf7K = 1.15;

	[CompilerGenerated]
	private double EKBNxSmsi4u = 32500.0;

	[CompilerGenerated]
	private double WpCNxWJxC7B = 24.0;

	private static object Df89KA6aBJHvLsfDEFyi;

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return N9dNx20GkL6;
		}
		[CompilerGenerated]
		set
		{
			N9dNx20GkL6 = value;
		}
	}

	public double B
	{
		[CompilerGenerated]
		get
		{
			return gcXNxfIVPgO;
		}
		[CompilerGenerated]
		set
		{
			gcXNxfIVPgO = value;
		}
	}

	public double Rb
	{
		[CompilerGenerated]
		get
		{
			return fAPNxIm9md3;
		}
		[CompilerGenerated]
		set
		{
			fAPNxIm9md3 = value;
		}
	}

	public double Rbt
	{
		[CompilerGenerated]
		get
		{
			return VbjNxy9Rf7K;
		}
		[CompilerGenerated]
		set
		{
			VbjNxy9Rf7K = value;
		}
	}

	public double Eb
	{
		[CompilerGenerated]
		get
		{
			return EKBNxSmsi4u;
		}
		[CompilerGenerated]
		set
		{
			EKBNxSmsi4u = value;
		}
	}

	public double Fck
	{
		[CompilerGenerated]
		get
		{
			return WpCNxWJxC7B;
		}
		[CompilerGenerated]
		set
		{
			WpCNxWJxC7B = value;
		}
	}

	public double Fcd => Fck / 1.2;

	public static ConcreteGradeInfo ihPNx0EvAOQ(string string_1)
	{
		ConcreteGradeInfo concreteGradeInfo = new ConcreteGradeInfo();
		concreteGradeInfo.Name = string_1;
		string text = string_1?.ToUpperInvariant();
		if (text != null)
		{
			int length = text.Length;
			if (length == 3)
			{
				switch (text[1])
				{
				case '4':
					goto IL_006b;
				case '5':
					goto IL_0127;
				case '3':
					goto IL_0188;
				case '2':
					goto IL_0220;
				}
			}
		}
		goto IL_001b;
		IL_001b:
		concreteGradeInfo.B = 30.0;
		concreteGradeInfo.Rb = 17.0;
		concreteGradeInfo.Rbt = 1.15;
		concreteGradeInfo.Eb = 32500.0;
		concreteGradeInfo.Fck = 24.0;
		goto IL_02f8;
		IL_02f8:
		return concreteGradeInfo;
		IL_006b:
		if (!(text == "B40"))
		{
			if (!(text == "B45"))
			{
				goto IL_001b;
			}
			concreteGradeInfo.B = 45.0;
			concreteGradeInfo.Rb = 25.0;
			concreteGradeInfo.Rbt = 1.5;
			concreteGradeInfo.Eb = 37500.0;
			concreteGradeInfo.Fck = 36.0;
		}
		else
		{
			concreteGradeInfo.B = 40.0;
			concreteGradeInfo.Rb = 22.0;
			concreteGradeInfo.Rbt = 1.4;
			concreteGradeInfo.Eb = 36000.0;
			concreteGradeInfo.Fck = 32.0;
		}
		goto IL_02f8;
		IL_0188:
		if (text == "B30" || !(text == "B35"))
		{
			goto IL_001b;
		}
		concreteGradeInfo.B = 35.0;
		concreteGradeInfo.Rb = 19.5;
		concreteGradeInfo.Rbt = 1.3;
		concreteGradeInfo.Eb = 34500.0;
		concreteGradeInfo.Fck = 28.0;
		goto IL_02f8;
		IL_0127:
		if (!(text == "B50"))
		{
			goto IL_001b;
		}
		concreteGradeInfo.B = 50.0;
		concreteGradeInfo.Rb = 27.5;
		concreteGradeInfo.Rbt = 1.6;
		concreteGradeInfo.Eb = 39000.0;
		concreteGradeInfo.Fck = 40.0;
		goto IL_02f8;
		IL_0220:
		if (!(text == "B20"))
		{
			if (!(text == "B25"))
			{
				goto IL_001b;
			}
			concreteGradeInfo.B = 25.0;
			concreteGradeInfo.Rb = 14.5;
			concreteGradeInfo.Rbt = 1.05;
			concreteGradeInfo.Eb = 30000.0;
			concreteGradeInfo.Fck = 20.0;
		}
		else
		{
			concreteGradeInfo.B = 20.0;
			concreteGradeInfo.Rb = 11.5;
			concreteGradeInfo.Rbt = 0.9;
			concreteGradeInfo.Eb = 27500.0;
			concreteGradeInfo.Fck = 16.0;
		}
		goto IL_02f8;
	}

	internal static bool xpBARD6aGf2mHMoOpGPU()
	{
		return Df89KA6aBJHvLsfDEFyi == null;
	}
}

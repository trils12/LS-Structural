using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Management.Lookup;

public static class MaterialGradeTables
{
	[CompilerGenerated]
	private static readonly List<ConcreteGradeData> dWPLRm7G6WW;

	[CompilerGenerated]
	private static readonly List<RebarGradeData> XVDLRjnmaCr;

	[CompilerGenerated]
	private static readonly List<ConcreteGradeConversion> JjDLRNr0dP6;

	internal static object bWw1XEwyTFcG8UKqqMxw;

	public static List<ConcreteGradeData> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return dWPLRm7G6WW;
		}
	}

	public static List<RebarGradeData> RebarGrades
	{
		[CompilerGenerated]
		get
		{
			return XVDLRjnmaCr;
		}
	}

	public static List<ConcreteGradeConversion> Conversions
	{
		[CompilerGenerated]
		get
		{
			return JjDLRNr0dP6;
		}
	}

	static MaterialGradeTables()
	{
		dWPLRm7G6WW = new List<ConcreteGradeData>
		{
			new ConcreteGradeData
			{
				Grade = "B15",
				MacEquivalent = "M200",
				Rb = 8.5,
				Rbt = 0.75,
				Eb = 24000.0,
				Rbn = 11.0,
				Rbtn = 1.15
			},
			new ConcreteGradeData
			{
				Grade = "B20",
				MacEquivalent = "M250",
				Rb = 11.5,
				Rbt = 0.9,
				Eb = 27500.0,
				Rbn = 15.0,
				Rbtn = 1.35
			},
			new ConcreteGradeData
			{
				Grade = "B22.5",
				MacEquivalent = "M300",
				Rb = 13.0,
				Rbt = 1.0,
				Eb = 28500.0,
				Rbn = 16.7,
				Rbtn = 1.5
			},
			new ConcreteGradeData
			{
				Grade = "B25",
				MacEquivalent = "M350",
				Rb = 14.5,
				Rbt = 1.05,
				Eb = 30000.0,
				Rbn = 18.5,
				Rbtn = 1.55
			},
			new ConcreteGradeData
			{
				Grade = "B30",
				MacEquivalent = "M400",
				Rb = 17.0,
				Rbt = 1.15,
				Eb = 32500.0,
				Rbn = 22.0,
				Rbtn = 1.75
			},
			new ConcreteGradeData
			{
				Grade = "B35",
				MacEquivalent = "M450",
				Rb = 19.5,
				Rbt = 1.3,
				Eb = 34500.0,
				Rbn = 25.5,
				Rbtn = 1.95
			},
			new ConcreteGradeData
			{
				Grade = "B40",
				MacEquivalent = "M500",
				Rb = 22.0,
				Rbt = 1.4,
				Eb = 36000.0,
				Rbn = 29.0,
				Rbtn = 2.1
			},
			new ConcreteGradeData
			{
				Grade = "B45",
				MacEquivalent = "M600",
				Rb = 25.0,
				Rbt = 1.5,
				Eb = 37500.0,
				Rbn = 32.0,
				Rbtn = 2.25
			},
			new ConcreteGradeData
			{
				Grade = "B50",
				MacEquivalent = "M700",
				Rb = 27.5,
				Rbt = 1.6,
				Eb = 39000.0,
				Rbn = 36.0,
				Rbtn = 2.45
			},
			new ConcreteGradeData
			{
				Grade = "B55",
				MacEquivalent = "M750",
				Rb = 30.0,
				Rbt = 1.7,
				Eb = 39500.0,
				Rbn = 39.5,
				Rbtn = 2.6
			},
			new ConcreteGradeData
			{
				Grade = "B60",
				MacEquivalent = "M800",
				Rb = 33.0,
				Rbt = 1.8,
				Eb = 40000.0,
				Rbn = 43.0,
				Rbtn = 2.75
			}
		};
		XVDLRjnmaCr = new List<RebarGradeData>
		{
			new RebarGradeData
			{
				Grade = "CB240-T",
				Type = "Tron tron",
				Rs = 210.0,
				Rsc = 210.0,
				Rsw = 170.0,
				Es = 200000.0,
				XiR = 0.615
			},
			new RebarGradeData
			{
				Grade = "CB300-T",
				Type = "Tron tron",
				Rs = 260.0,
				Rsc = 260.0,
				Rsw = 210.0,
				Es = 200000.0,
				XiR = 0.571
			},
			new RebarGradeData
			{
				Grade = "CB300-V",
				Type = "Tron van",
				Rs = 260.0,
				Rsc = 260.0,
				Rsw = 210.0,
				Es = 200000.0,
				XiR = 0.571
			},
			new RebarGradeData
			{
				Grade = "CB400-V",
				Type = "Tron van",
				Rs = 350.0,
				Rsc = 350.0,
				Rsw = 280.0,
				Es = 200000.0,
				XiR = 0.533
			},
			new RebarGradeData
			{
				Grade = "CB500-V",
				Type = "Tron van",
				Rs = 435.0,
				Rsc = 400.0,
				Rsw = 300.0,
				Es = 200000.0,
				XiR = 0.493
			}
		};
		JjDLRNr0dP6 = new List<ConcreteGradeConversion>
		{
			new ConcreteGradeConversion
			{
				TcvnGrade = "B15",
				BsStandard = "C15",
				BsFcu = 15.0,
				EuStandard = "C12/15",
				EuFck = 12.0,
				RecommendEb = 24000.0,
				Notes = "BS: Dat fcu = 15 MPa. EN: Dat fck = 12 MPa. De nghi ghi de Mo-dun dan hoi Ec = 24000 MPa de dung do cung TCVN."
			},
			new ConcreteGradeConversion
			{
				TcvnGrade = "B20",
				BsStandard = "C20",
				BsFcu = 20.0,
				EuStandard = "C16/20",
				EuFck = 16.0,
				RecommendEb = 27500.0,
				Notes = "BS: Dat fcu = 20 MPa. EN: Dat fck = 16 MPa. De nghi ghi de Mo-dun dan hoi Ec = 27500 MPa de dung do cung TCVN."
			},
			new ConcreteGradeConversion
			{
				TcvnGrade = "B22.5",
				BsStandard = "C22.5",
				BsFcu = 22.5,
				EuStandard = "C20/25 (gan dung)",
				EuFck = 20.0,
				RecommendEb = 28500.0,
				Notes = "BS: Dat fcu = 22.5 MPa. EN: Dat fck = 20 MPa. De nghi ghi de Mo-dun dan hoi Ec = 28500 MPa de dung do cung TCVN."
			},
			new ConcreteGradeConversion
			{
				TcvnGrade = "B25",
				BsStandard = "C30 (gan dung)",
				BsFcu = 30.0,
				EuStandard = "C25/30",
				EuFck = 25.0,
				RecommendEb = 30000.0,
				Notes = "BS: Dat fcu = 30 MPa. EN: Dat fck = 25 MPa. De nghi ghi de Mo-dun dan hoi Ec = 30000 MPa de dung do cung TCVN."
			},
			new ConcreteGradeConversion
			{
				TcvnGrade = "B30",
				BsStandard = "C40 (gan dung)",
				BsFcu = 40.0,
				EuStandard = "C30/37",
				EuFck = 30.0,
				RecommendEb = 32500.0,
				Notes = "BS: Dat fcu = 40 MPa. EN: Dat fck = 30 MPa. De nghi ghi de Mo-dun dan hoi Ec = 32500 MPa de dung do cung TCVN."
			},
			new ConcreteGradeConversion
			{
				TcvnGrade = "B35",
				BsStandard = "C45",
				BsFcu = 45.0,
				EuStandard = "C35/45",
				EuFck = 35.0,
				RecommendEb = 34500.0,
				Notes = "BS: Dat fcu = 45 MPa. EN: Dat fck = 35 MPa. De nghi ghi de Mo-dun dan hoi Ec = 34500 MPa de dung do cung TCVN."
			},
			new ConcreteGradeConversion
			{
				TcvnGrade = "B40",
				BsStandard = "C50",
				BsFcu = 50.0,
				EuStandard = "C40/50",
				EuFck = 40.0,
				RecommendEb = 36000.0,
				Notes = "BS: Dat fcu = 50 MPa. EN: Dat fck = 40 MPa. De nghi ghi de Mo-dun dan hoi Ec = 36000 MPa de dung do cung TCVN."
			},
			new ConcreteGradeConversion
			{
				TcvnGrade = "B45",
				BsStandard = "C55",
				BsFcu = 55.0,
				EuStandard = "C45/55",
				EuFck = 45.0,
				RecommendEb = 37500.0,
				Notes = "BS: Dat fcu = 55 MPa. EN: Dat fck = 45 MPa. De nghi ghi de Mo-dun dan hoi Ec = 37500 MPa de dung do cung TCVN."
			},
			new ConcreteGradeConversion
			{
				TcvnGrade = "B50",
				BsStandard = "C60",
				BsFcu = 60.0,
				EuStandard = "C50/60",
				EuFck = 50.0,
				RecommendEb = 39000.0,
				Notes = "BS: Dat fcu = 60 MPa. EN: Dat fck = 50 MPa. De nghi ghi de Mo-dun dan hoi Ec = 39000 MPa de dung do cung TCVN."
			},
			new ConcreteGradeConversion
			{
				TcvnGrade = "B60",
				BsStandard = "C75",
				BsFcu = 75.0,
				EuStandard = "C60/75",
				EuFck = 60.0,
				RecommendEb = 40000.0,
				Notes = "BS: Dat fcu = 75 MPa. EN: Dat fck = 60 MPa. De nghi ghi de Mo-dun dan hoi Ec = 40000 MPa de dung do cung TCVN."
			}
		};
	}

	internal static bool hQgwy8wy3epipETl04pl()
	{
		return bWw1XEwyTFcG8UKqqMxw == null;
	}
}

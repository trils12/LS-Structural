using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhCotThepOngTron;

public sealed class SteelPipeColumnCheckResult
{
	[CompilerGenerated]
	private bool jkc9CUN0Pfb;

	[CompilerGenerated]
	private double gQG9CLW6cDQ;

	[CompilerGenerated]
	private string d2h9CC4Dob9 = string.Empty;

	[CompilerGenerated]
	private List<SteelPipeCheckItem> QFX9CiWkk34 = new List<SteelPipeCheckItem>();

	[CompilerGenerated]
	private List<SteelPipeCalcStep> X1f9Ced4AYO = new List<SteelPipeCalcStep>();

	[CompilerGenerated]
	private PipeSectionProperties BDy9Cl62wJv = new PipeSectionProperties();

	[CompilerGenerated]
	private List<string> bN19CMttyIL = new List<string>();

	[CompilerGenerated]
	private string uqW9C9JF2h1 = string.Empty;

	[CompilerGenerated]
	private double lO19Cxx96rI = 1.26;

	[CompilerGenerated]
	private double gSr9CmZ24Dv = 1.26;

	[CompilerGenerated]
	private double GLJ9CjDpbK8;

	[CompilerGenerated]
	private double hk69CNHhctH;

	[CompilerGenerated]
	private double JcX9CcqUveO;

	[CompilerGenerated]
	private double fDh9CTcflEP;

	[CompilerGenerated]
	private double jdc9C3cOC2C;

	[CompilerGenerated]
	private double YFp9CZY8pnL;

	[CompilerGenerated]
	private double Lwg9CPc1WQN;

	[CompilerGenerated]
	private double heq9CRARVFa;

	[CompilerGenerated]
	private double acf9CJVG7Y8;

	[CompilerGenerated]
	private double UAf9CDi5FrJ;

	[CompilerGenerated]
	private double WK09CbxN2QT;

	[CompilerGenerated]
	private double GKr9Cv4GLdQ;

	[CompilerGenerated]
	private double I3h9CB1IaYG;

	[CompilerGenerated]
	private double uOd9CG0Omwa;

	[CompilerGenerated]
	private double W2R9Chnr4Vn;

	[CompilerGenerated]
	private double n249CwKPsMb;

	[CompilerGenerated]
	private double QHs9CQ1h4mU;

	private static object Gyj4rrQARMgl6bNdm2r1;

	public bool IsPassed
	{
		[CompilerGenerated]
		get
		{
			return jkc9CUN0Pfb;
		}
		[CompilerGenerated]
		set
		{
			jkc9CUN0Pfb = value;
		}
	}

	public string OverallText
	{
		get
		{
			if (IsPassed)
			{
				return "DAT YEU CAU";
			}
			return "KHONG DAT";
		}
	}

	public double MaxRatio
	{
		[CompilerGenerated]
		get
		{
			return gQG9CLW6cDQ;
		}
		[CompilerGenerated]
		set
		{
			gQG9CLW6cDQ = value;
		}
	}

	public string MaxRatioPercent => $"{MaxRatio * 100.0:F1}%";

	public string MaxRatioCheckName
	{
		[CompilerGenerated]
		get
		{
			return d2h9CC4Dob9;
		}
		[CompilerGenerated]
		set
		{
			d2h9CC4Dob9 = value;
		}
	}

	public List<SteelPipeCheckItem> Checks
	{
		[CompilerGenerated]
		get
		{
			return QFX9CiWkk34;
		}
		[CompilerGenerated]
		set
		{
			QFX9CiWkk34 = value;
		}
	}

	public List<SteelPipeCalcStep> Steps
	{
		[CompilerGenerated]
		get
		{
			return X1f9Ced4AYO;
		}
		[CompilerGenerated]
		set
		{
			X1f9Ced4AYO = value;
		}
	}

	public PipeSectionProperties SectionProperties
	{
		[CompilerGenerated]
		get
		{
			return BDy9Cl62wJv;
		}
		[CompilerGenerated]
		set
		{
			BDy9Cl62wJv = value;
		}
	}

	public List<string> Warnings
	{
		[CompilerGenerated]
		get
		{
			return bN19CMttyIL;
		}
		[CompilerGenerated]
		set
		{
			bN19CMttyIL = value;
		}
	}

	public string FullExplanationText
	{
		[CompilerGenerated]
		get
		{
			return uqW9C9JF2h1;
		}
		[CompilerGenerated]
		set
		{
			uqW9C9JF2h1 = value;
		}
	}

	public double Cx
	{
		[CompilerGenerated]
		get
		{
			return lO19Cxx96rI;
		}
		[CompilerGenerated]
		set
		{
			lO19Cxx96rI = value;
		}
	}

	public double Cy
	{
		[CompilerGenerated]
		get
		{
			return gSr9CmZ24Dv;
		}
		[CompilerGenerated]
		set
		{
			gSr9CmZ24Dv = value;
		}
	}

	public double NRatio
	{
		[CompilerGenerated]
		get
		{
			return GLJ9CjDpbK8;
		}
		[CompilerGenerated]
		set
		{
			GLJ9CjDpbK8 = value;
		}
	}

	public double LamX
	{
		[CompilerGenerated]
		get
		{
			return hk69CNHhctH;
		}
		[CompilerGenerated]
		set
		{
			hk69CNHhctH = value;
		}
	}

	public double LamBarX
	{
		[CompilerGenerated]
		get
		{
			return JcX9CcqUveO;
		}
		[CompilerGenerated]
		set
		{
			JcX9CcqUveO = value;
		}
	}

	public double LamY
	{
		[CompilerGenerated]
		get
		{
			return fDh9CTcflEP;
		}
		[CompilerGenerated]
		set
		{
			fDh9CTcflEP = value;
		}
	}

	public double LamBarY
	{
		[CompilerGenerated]
		get
		{
			return jdc9C3cOC2C;
		}
		[CompilerGenerated]
		set
		{
			jdc9C3cOC2C = value;
		}
	}

	public double MxRelative
	{
		[CompilerGenerated]
		get
		{
			return YFp9CZY8pnL;
		}
		[CompilerGenerated]
		set
		{
			YFp9CZY8pnL = value;
		}
	}

	public double MyRelative
	{
		[CompilerGenerated]
		get
		{
			return Lwg9CPc1WQN;
		}
		[CompilerGenerated]
		set
		{
			Lwg9CPc1WQN = value;
		}
	}

	public double EtaX
	{
		[CompilerGenerated]
		get
		{
			return heq9CRARVFa;
		}
		[CompilerGenerated]
		set
		{
			heq9CRARVFa = value;
		}
	}

	public double EtaY
	{
		[CompilerGenerated]
		get
		{
			return acf9CJVG7Y8;
		}
		[CompilerGenerated]
		set
		{
			acf9CJVG7Y8 = value;
		}
	}

	public double MefX
	{
		[CompilerGenerated]
		get
		{
			return UAf9CDi5FrJ;
		}
		[CompilerGenerated]
		set
		{
			UAf9CDi5FrJ = value;
		}
	}

	public double MefY
	{
		[CompilerGenerated]
		get
		{
			return WK09CbxN2QT;
		}
		[CompilerGenerated]
		set
		{
			WK09CbxN2QT = value;
		}
	}

	public double PhiEx
	{
		[CompilerGenerated]
		get
		{
			return GKr9Cv4GLdQ;
		}
		[CompilerGenerated]
		set
		{
			GKr9Cv4GLdQ = value;
		}
	}

	public double PhiEy
	{
		[CompilerGenerated]
		get
		{
			return I3h9CB1IaYG;
		}
		[CompilerGenerated]
		set
		{
			I3h9CB1IaYG = value;
		}
	}

	public double LamMax
	{
		[CompilerGenerated]
		get
		{
			return uOd9CG0Omwa;
		}
		[CompilerGenerated]
		set
		{
			uOd9CG0Omwa = value;
		}
	}

	public double LamLimit
	{
		[CompilerGenerated]
		get
		{
			return W2R9Chnr4Vn;
		}
		[CompilerGenerated]
		set
		{
			W2R9Chnr4Vn = value;
		}
	}

	public double AlphaCoef
	{
		[CompilerGenerated]
		get
		{
			return n249CwKPsMb;
		}
		[CompilerGenerated]
		set
		{
			n249CwKPsMb = value;
		}
	}

	public double DOverTLimit
	{
		[CompilerGenerated]
		get
		{
			return QHs9CQ1h4mU;
		}
		[CompilerGenerated]
		set
		{
			QHs9CQ1h4mU = value;
		}
	}

	internal static bool ua6KVGQAJS3ABRd9sE1L()
	{
		return Gyj4rrQARMgl6bNdm2r1 == null;
	}
}

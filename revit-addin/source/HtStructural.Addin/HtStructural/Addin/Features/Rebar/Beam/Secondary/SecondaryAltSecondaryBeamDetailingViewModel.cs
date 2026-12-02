using Autodesk.Revit.DB;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.Secondary;

public class SecondaryAltSecondaryBeamDetailingViewModel : ObservableObject
{
	private Element rdqnGm9iuHE;

	private string SJanGjJSKrt;

	private string mOGnGNMudx3;

	private string leFnGcMmS4A;

	private double J0TnGTpsZ7E;

	private double VwbnG3V1jNq;

	private double FVsnGZW9jpM;

	private double BvonGP7lQ8G;

	private double iFYnGRsgOWX;

	private double d2qnGJmTtlY;

	private double Wc2nGDIMQXW;

	private double DkqnGbEklIm;

	private double QRanGvrlxSV;

	private double UdpnGBe9AxK;

	private Element Y7dnGGWt4NB;

	private Element lf8nGh6VIhL;

	private double XAtnGwZ41jP;

	private double vjenGQbWoWi;

	private string s6KnG6epP7R;

	private string ApAnGrNHwWF;

	private double vBsnGXGPIh3;

	private double i54nG0enWfN;

	private double BljnG2vdwJt;

	private bool HHgnGftZW0S;

	private bool fZbnGIJwoT7;

	private int BVvnGySdB8A = 2;

	private string uO7nGSEPGT5 = "D12";

	private int JCUnGWEt1gl = 2;

	private string OclnG8J0iJG = "D12";

	private string M4NnG5LONLP = "D6";

	private double QXtnGu1jHvQ = 150.0;

	private string P2ynG19PeTq = "Stirrup - 135 deg";

	private string b7hnG7nInxT = "Stirrup - 135 deg";

	private static object jkqiKFhA9VATEQF8Gwy7;

	public Element BeamElement
	{
		get
		{
			return rdqnGm9iuHE;
		}
		set
		{
			rdqnGm9iuHE = value;
			OnPropertyChanged("BeamElement");
		}
	}

	public string Mark
	{
		get
		{
			return SJanGjJSKrt;
		}
		set
		{
			SJanGjJSKrt = value;
			OnPropertyChanged("Mark");
			KkJnGxm9LN7();
		}
	}

	public string TypeName
	{
		get
		{
			return mOGnGNMudx3;
		}
		set
		{
			mOGnGNMudx3 = value;
			OnPropertyChanged("TypeName");
			KkJnGxm9LN7();
		}
	}

	public string DisplayName
	{
		get
		{
			return leFnGcMmS4A;
		}
		set
		{
			leFnGcMmS4A = value;
			OnPropertyChanged("DisplayName");
		}
	}

	[JsonIgnore]
	public XYZ StartPoint
	{
		get
		{
			return new XYZ(J0TnGTpsZ7E, VwbnG3V1jNq, FVsnGZW9jpM);
		}
		set
		{
			if (value != null)
			{
				J0TnGTpsZ7E = value.X;
				VwbnG3V1jNq = value.Y;
				FVsnGZW9jpM = value.Z;
			}
		}
	}

	[JsonIgnore]
	public XYZ EndPoint
	{
		get
		{
			return new XYZ(BvonGP7lQ8G, iFYnGRsgOWX, d2qnGJmTtlY);
		}
		set
		{
			if (value != null)
			{
				BvonGP7lQ8G = value.X;
				iFYnGRsgOWX = value.Y;
				d2qnGJmTtlY = value.Z;
			}
		}
	}

	public double Length
	{
		get
		{
			return Wc2nGDIMQXW;
		}
		set
		{
			Wc2nGDIMQXW = value;
			OnPropertyChanged("Length");
		}
	}

	public double Width
	{
		get
		{
			return DkqnGbEklIm;
		}
		set
		{
			DkqnGbEklIm = value;
			OnPropertyChanged("Width");
		}
	}

	public double Height
	{
		get
		{
			return QRanGvrlxSV;
		}
		set
		{
			QRanGvrlxSV = value;
			OnPropertyChanged("Height");
			if (QRanGvrlxSV > 0.0 && QRanGvrlxSV < 150.0)
			{
				IsShallowBeam = true;
			}
		}
	}

	public double TopElevationM
	{
		get
		{
			return UdpnGBe9AxK;
		}
		set
		{
			UdpnGBe9AxK = value;
			OnPropertyChanged("TopElevationM");
		}
	}

	public Element LeftSupport
	{
		get
		{
			return Y7dnGGWt4NB;
		}
		set
		{
			Y7dnGGWt4NB = value;
			OnPropertyChanged("LeftSupport");
		}
	}

	public Element RightSupport
	{
		get
		{
			return lf8nGh6VIhL;
		}
		set
		{
			lf8nGh6VIhL = value;
			OnPropertyChanged("RightSupport");
		}
	}

	public double LeftSupportWidth
	{
		get
		{
			return XAtnGwZ41jP;
		}
		set
		{
			XAtnGwZ41jP = value;
			OnPropertyChanged("LeftSupportWidth");
		}
	}

	public double RightSupportWidth
	{
		get
		{
			return vjenGQbWoWi;
		}
		set
		{
			vjenGQbWoWi = value;
			OnPropertyChanged("RightSupportWidth");
		}
	}

	public string LeftSupportName
	{
		get
		{
			return s6KnG6epP7R;
		}
		set
		{
			s6KnG6epP7R = value;
			OnPropertyChanged("LeftSupportName");
		}
	}

	public string RightSupportName
	{
		get
		{
			return ApAnGrNHwWF;
		}
		set
		{
			ApAnGrNHwWF = value;
			OnPropertyChanged("RightSupportName");
		}
	}

	public double ClearSpan
	{
		get
		{
			return vBsnGXGPIh3;
		}
		set
		{
			vBsnGXGPIh3 = value;
			OnPropertyChanged("ClearSpan");
		}
	}

	public double LeftOverlap
	{
		get
		{
			return i54nG0enWfN;
		}
		set
		{
			i54nG0enWfN = value;
			OnPropertyChanged("LeftOverlap");
		}
	}

	public double RightOverlap
	{
		get
		{
			return BljnG2vdwJt;
		}
		set
		{
			BljnG2vdwJt = value;
			OnPropertyChanged("RightOverlap");
		}
	}

	public bool IsSelected
	{
		get
		{
			return HHgnGftZW0S;
		}
		set
		{
			HHgnGftZW0S = value;
			OnPropertyChanged("IsSelected");
		}
	}

	public bool IsShallowBeam
	{
		get
		{
			return fZbnGIJwoT7;
		}
		set
		{
			fZbnGIJwoT7 = value;
			OnPropertyChanged("IsShallowBeam");
		}
	}

	public int TopQuantity
	{
		get
		{
			return BVvnGySdB8A;
		}
		set
		{
			BVvnGySdB8A = value;
			OnPropertyChanged("TopQuantity");
			OnPropertyChanged("TopDisplay");
		}
	}

	public string TopDiameter
	{
		get
		{
			return uO7nGSEPGT5;
		}
		set
		{
			uO7nGSEPGT5 = value;
			OnPropertyChanged("TopDiameter");
			OnPropertyChanged("TopDisplay");
		}
	}

	public int BottomQuantity
	{
		get
		{
			return JCUnGWEt1gl;
		}
		set
		{
			JCUnGWEt1gl = value;
			OnPropertyChanged("BottomQuantity");
			OnPropertyChanged("BottomDisplay");
		}
	}

	public string BottomDiameter
	{
		get
		{
			return OclnG8J0iJG;
		}
		set
		{
			OclnG8J0iJG = value;
			OnPropertyChanged("BottomDiameter");
			OnPropertyChanged("BottomDisplay");
		}
	}

	public string StirrupDiameter
	{
		get
		{
			return M4NnG5LONLP;
		}
		set
		{
			M4NnG5LONLP = value;
			OnPropertyChanged("StirrupDiameter");
			OnPropertyChanged("StirrupDisplay");
		}
	}

	public double StirrupSpacing
	{
		get
		{
			return QXtnGu1jHvQ;
		}
		set
		{
			QXtnGu1jHvQ = value;
			OnPropertyChanged("StirrupSpacing");
			OnPropertyChanged("StirrupDisplay");
		}
	}

	public string TopDisplay => $"{TopQuantity}{TopDiameter}";

	public string BottomDisplay => $"{BottomQuantity}{BottomDiameter}";

	public string StirrupDisplay => $"{StirrupDiameter}a{StirrupSpacing}";

	public string SelectedClosedHookName
	{
		get
		{
			return P2ynG19PeTq;
		}
		set
		{
			P2ynG19PeTq = value;
			OnPropertyChanged("SelectedClosedHookName");
			OnPropertyChanged("HookDisplay");
		}
	}

	public string SelectedCHookName
	{
		get
		{
			return b7hnG7nInxT;
		}
		set
		{
			b7hnG7nInxT = value;
			OnPropertyChanged("SelectedCHookName");
			OnPropertyChanged("HookDisplay");
		}
	}

	public string HookDisplay
	{
		get
		{
			if (IsShallowBeam || !(Width >= 150.0) || (TopQuantity <= 1 && BottomQuantity <= 1))
			{
				return SelectedCHookName;
			}
			return SelectedClosedHookName;
		}
	}

	private void KkJnGxm9LN7()
	{
		if (!string.IsNullOrEmpty(Mark) && !string.IsNullOrEmpty(TypeName))
		{
			DisplayName = Mark + " - " + TypeName;
		}
		else if (!string.IsNullOrEmpty(Mark))
		{
			DisplayName = Mark;
		}
		else if (!string.IsNullOrEmpty(TypeName))
		{
			DisplayName = TypeName;
		}
		else
		{
			DisplayName = "Dầm phụ";
		}
	}

	public SecondaryAltSecondaryBeamDetailingViewModel()
	{
		KkJnGxm9LN7();
	}

	internal static bool xF3BGYhAxbsRjkEL4EOC()
	{
		return jkqiKFhA9VATEQF8Gwy7 == null;
	}
}

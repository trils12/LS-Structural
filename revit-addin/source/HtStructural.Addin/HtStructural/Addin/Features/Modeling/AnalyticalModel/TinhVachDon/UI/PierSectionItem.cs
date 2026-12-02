using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public class PierSectionItem : INotifyPropertyChanged
{
	private CanvasRebarLayout t3FNVcfgDAa;

	private bool kpXNVT3CyNw = true;

	private string txfNV3kEUUQ = "W1";

	private string c73NVZufxpl = "Tầng 1";

	private string yqCNVPpV4tW = "Chu nhat";

	private double sQbNVR34iL6 = 1500.0;

	private double XxfNVJHOREb = 250.0;

	private double WJFNVDW03DC = 1000.0;

	private double AICNVbsQxKO;

	private string hDLNVvIoTJm = "B30";

	private string hrfNVBZgend = "CB400-V";

	private double nClNVGkhKx9 = 16.0;

	private double nfjNVhfkXU5 = 150.0;

	private double wF0NVwygJGI = 3300.0;

	private string BOkNVQibSh0 = "Tập trung 2 vùng biên";

	private double AmwNV6WT5Xj = 30.0;

	private double R6lNVrJdlxT = 8.0;

	private double YCMNVXCVPEb = 20.0;

	private double tctNV0G8l5g = 600.0;

	private double PwBNV24W9gy = 12.0;

	private double doSNVf7GpoH = 6.0;

	private double GegNVIYSSlM = 20.0;

	private double drQNVylDsD4 = 6.0;

	private double BGdNVS1AQvK = 3.0;

	private double CdWNVWfgE05 = 8.0;

	private double N0JNV8DU4m8 = 200.0;

	private int L2VNV5Y3Weu = 2;

	private int kmrNVumPlpf = 1;

	private int iJJNV1j7Yhx;

	private string bGCNV7TNwPc = "Chưa tính";

	private bool e1PNVOdx9Hg;

	private double C9tNVqFpSTP = 0.7;

	private double koTNVgbjrI5 = 2.0;

	private string K9mNVabhk3v = "—";

	private string HfJNVKIpTaw = "—";

	private double u64NVEycUKE;

	private double yMZNV4jkS10;

	private double hG4NVoFbPoh;

	private double HJoNVkTKQ5o;

	private double CHxNVAfvs5E;

	private double nVMNVFtcybv;

	private double l8JNVY6UGA9;

	private bool HFfNVdiwh0e;

	private bool kOxNVpaMOPK;

	private bool PfNNVt3Au3A = true;

	[CompilerGenerated]
	private string ojlNVzgnQLQ = "";

	private static object bbK69U6OsAtYvNsDnbDD;

	public CanvasRebarLayout CanvasLayout
	{
		get
		{
			return t3FNVcfgDAa;
		}
		set
		{
			t3FNVcfgDAa = value;
			OnPropertyChanged("CanvasLayout");
			OnPropertyChanged("RebarText");
		}
	}

	public bool IsChecked
	{
		get
		{
			return kpXNVT3CyNw;
		}
		set
		{
			kpXNVT3CyNw = value;
			OnPropertyChanged("IsChecked");
		}
	}

	public string PierName
	{
		get
		{
			return txfNV3kEUUQ;
		}
		set
		{
			txfNV3kEUUQ = value;
			OnPropertyChanged("PierName");
		}
	}

	public string Story
	{
		get
		{
			return c73NVZufxpl;
		}
		set
		{
			c73NVZufxpl = value;
			OnPropertyChanged("Story");
		}
	}

	public string Shape
	{
		get
		{
			return yqCNVPpV4tW;
		}
		set
		{
			yqCNVPpV4tW = value;
			OnPropertyChanged("Shape");
			OnPropertyChanged("DimsText");
			OnPropertyChanged("FullSectionName");
		}
	}

	public double Length
	{
		get
		{
			return sQbNVR34iL6;
		}
		set
		{
			sQbNVR34iL6 = Math.Round(value);
			OnPropertyChanged("Length");
			OnPropertyChanged("DimsText");
			OnPropertyChanged("FullSectionName");
		}
	}

	public double Thickness
	{
		get
		{
			return XxfNVJHOREb;
		}
		set
		{
			XxfNVJHOREb = Math.Round(value);
			OnPropertyChanged("Thickness");
			OnPropertyChanged("DimsText");
			OnPropertyChanged("FullSectionName");
		}
	}

	public double FlangeWidth
	{
		get
		{
			return WJFNVDW03DC;
		}
		set
		{
			WJFNVDW03DC = Math.Round(value);
			OnPropertyChanged("FlangeWidth");
			OnPropertyChanged("DimsText");
			OnPropertyChanged("FullSectionName");
		}
	}

	public double FlangeThickness
	{
		get
		{
			return AICNVbsQxKO;
		}
		set
		{
			AICNVbsQxKO = Math.Round(value);
			OnPropertyChanged("FlangeThickness");
			OnPropertyChanged("DimsText");
			OnPropertyChanged("FullSectionName");
		}
	}

	public string FullSectionName => Shape + " (" + DimsText + ")";

	public string ConcreteGrade
	{
		get
		{
			return hDLNVvIoTJm;
		}
		set
		{
			hDLNVvIoTJm = value;
			OnPropertyChanged("ConcreteGrade");
		}
	}

	public string SteelGrade
	{
		get
		{
			return hrfNVBZgend;
		}
		set
		{
			hrfNVBZgend = value;
			OnPropertyChanged("SteelGrade");
		}
	}

	public double RebarDia
	{
		get
		{
			return nClNVGkhKx9;
		}
		set
		{
			nClNVGkhKx9 = value;
			OnPropertyChanged("RebarDia");
		}
	}

	public double RebarSpacing
	{
		get
		{
			return nfjNVhfkXU5;
		}
		set
		{
			nfjNVhfkXU5 = value;
			OnPropertyChanged("RebarSpacing");
		}
	}

	public double StoryHeight
	{
		get
		{
			return wF0NVwygJGI;
		}
		set
		{
			wF0NVwygJGI = value;
			OnPropertyChanged("StoryHeight");
		}
	}

	public string MaxDC
	{
		get
		{
			return K9mNVabhk3v;
		}
		set
		{
			K9mNVabhk3v = value;
			OnPropertyChanged("MaxDC");
		}
	}

	public string Status
	{
		get
		{
			return HfJNVKIpTaw;
		}
		set
		{
			HfJNVKIpTaw = value;
			OnPropertyChanged("Status");
		}
	}

	public string RebarArrangementType
	{
		get
		{
			return BOkNVQibSh0;
		}
		set
		{
			BOkNVQibSh0 = value;
			OnPropertyChanged("RebarArrangementType");
			OnPropertyChanged("RebarText");
		}
	}

	public double Cover
	{
		get
		{
			return AmwNV6WT5Xj;
		}
		set
		{
			AmwNV6WT5Xj = value;
			OnPropertyChanged("Cover");
			OnPropertyChanged("RebarText");
		}
	}

	public double BoundaryRebarCount
	{
		get
		{
			return R6lNVrJdlxT;
		}
		set
		{
			R6lNVrJdlxT = value;
			OnPropertyChanged("BoundaryRebarCount");
			OnPropertyChanged("RebarText");
		}
	}

	public double BoundaryRebarDia
	{
		get
		{
			return YCMNVXCVPEb;
		}
		set
		{
			YCMNVXCVPEb = value;
			OnPropertyChanged("BoundaryRebarDia");
			OnPropertyChanged("RebarText");
		}
	}

	public double BoundaryLength
	{
		get
		{
			return tctNV0G8l5g;
		}
		set
		{
			tctNV0G8l5g = Math.Round(value);
			OnPropertyChanged("BoundaryLength");
			OnPropertyChanged("RebarText");
		}
	}

	public double DistributedRebarDia
	{
		get
		{
			return PwBNV24W9gy;
		}
		set
		{
			PwBNV24W9gy = value;
			OnPropertyChanged("DistributedRebarDia");
			OnPropertyChanged("RebarText");
		}
	}

	public double DistributedRebarCount
	{
		get
		{
			return doSNVf7GpoH;
		}
		set
		{
			doSNVf7GpoH = value;
			OnPropertyChanged("DistributedRebarCount");
			OnPropertyChanged("RebarText");
		}
	}

	public double FlangeDistributedRebarDia
	{
		get
		{
			return u64NVEycUKE;
		}
		set
		{
			u64NVEycUKE = value;
			OnPropertyChanged("FlangeDistributedRebarDia");
			OnPropertyChanged("RebarText");
		}
	}

	public double FlangeDistributedRebarCount
	{
		get
		{
			return yMZNV4jkS10;
		}
		set
		{
			yMZNV4jkS10 = value;
			OnPropertyChanged("FlangeDistributedRebarCount");
			OnPropertyChanged("RebarText");
		}
	}

	public double RebarDiaPerimeter
	{
		get
		{
			return GegNVIYSSlM;
		}
		set
		{
			GegNVIYSSlM = value;
			OnPropertyChanged("RebarDiaPerimeter");
			OnPropertyChanged("RebarText");
		}
	}

	public double RebarCountLong
	{
		get
		{
			return drQNVylDsD4;
		}
		set
		{
			drQNVylDsD4 = value;
			OnPropertyChanged("RebarCountLong");
			OnPropertyChanged("RebarText");
		}
	}

	public double RebarCountShort
	{
		get
		{
			return BGdNVS1AQvK;
		}
		set
		{
			BGdNVS1AQvK = value;
			OnPropertyChanged("RebarCountShort");
			OnPropertyChanged("RebarText");
		}
	}

	public double ShearRebarDia
	{
		get
		{
			return CdWNVWfgE05;
		}
		set
		{
			CdWNVWfgE05 = value;
			OnPropertyChanged("ShearRebarDia");
			OnPropertyChanged("ShearRebarText");
		}
	}

	public double ShearRebarSpacing
	{
		get
		{
			return N0JNV8DU4m8;
		}
		set
		{
			N0JNV8DU4m8 = value;
			OnPropertyChanged("ShearRebarSpacing");
			OnPropertyChanged("ShearRebarText");
		}
	}

	public int ShearRebarFaces
	{
		get
		{
			return L2VNV5Y3Weu;
		}
		set
		{
			L2VNV5Y3Weu = value;
			OnPropertyChanged("ShearRebarFaces");
			OnPropertyChanged("ShearRebarText");
		}
	}

	public int ShearRebarLegs
	{
		get
		{
			return kmrNVumPlpf;
		}
		set
		{
			kmrNVumPlpf = value;
			OnPropertyChanged("ShearRebarLegs");
			OnPropertyChanged("ShearRebarText");
		}
	}

	public int ShearOutOfPlaneLegs
	{
		get
		{
			return iJJNV1j7Yhx;
		}
		set
		{
			iJJNV1j7Yhx = value;
			OnPropertyChanged("ShearOutOfPlaneLegs");
			OnPropertyChanged("ShearOutOfPlaneRebarText");
		}
	}

	public string ShearSummary
	{
		get
		{
			return bGCNV7TNwPc;
		}
		set
		{
			bGCNV7TNwPc = value;
			OnPropertyChanged("ShearSummary");
		}
	}

	public string ShearRebarText => $"Ø{ShearRebarDia:0}a{ShearRebarSpacing:0} — {ShearRebarFaces} mặt/{ShearRebarLegs} nhánh";

	public string ShearOutOfPlaneRebarText
	{
		get
		{
			if (ShearOutOfPlaneLegs > 0)
			{
				return $"Ø{ShearRebarDia:0}a{ShearRebarSpacing:0} — {ShearOutOfPlaneLegs} nhánh hiệu dụng";
			}
			return "Không khai báo nhánh thép ngoài mặt phẳng";
		}
	}

	public bool ConsiderSlenderness
	{
		get
		{
			return e1PNVOdx9Hg;
		}
		set
		{
			e1PNVOdx9Hg = value;
			OnPropertyChanged("ConsiderSlenderness");
		}
	}

	public double Psi
	{
		get
		{
			return C9tNVqFpSTP;
		}
		set
		{
			C9tNVqFpSTP = value;
			OnPropertyChanged("Psi");
		}
	}

	public double Phil
	{
		get
		{
			return koTNVgbjrI5;
		}
		set
		{
			koTNVgbjrI5 = value;
			OnPropertyChanged("Phil");
		}
	}

	public double MemberLength
	{
		get
		{
			return CHxNVAfvs5E;
		}
		set
		{
			CHxNVAfvs5E = value;
			OnPropertyChanged("MemberLength");
		}
	}

	public double EffectiveLengthX
	{
		get
		{
			return hG4NVoFbPoh;
		}
		set
		{
			hG4NVoFbPoh = value;
			OnPropertyChanged("EffectiveLengthX");
		}
	}

	public double EffectiveLengthY
	{
		get
		{
			return HJoNVkTKQ5o;
		}
		set
		{
			HJoNVkTKQ5o = value;
			OnPropertyChanged("EffectiveLengthY");
		}
	}

	public bool AlreadyPDelta
	{
		get
		{
			return HFfNVdiwh0e;
		}
		set
		{
			HFfNVdiwh0e = value;
			OnPropertyChanged("AlreadyPDelta");
		}
	}

	public bool Determinate
	{
		get
		{
			return kOxNVpaMOPK;
		}
		set
		{
			kOxNVpaMOPK = value;
			OnPropertyChanged("Determinate");
		}
	}

	public bool SectionConfirmed
	{
		get
		{
			return PfNNVt3Au3A;
		}
		set
		{
			PfNNVt3Au3A = value;
			OnPropertyChanged("SectionConfirmed");
		}
	}

	public string ImportNote
	{
		[CompilerGenerated]
		get
		{
			return ojlNVzgnQLQ;
		}
		[CompilerGenerated]
		set
		{
			ojlNVzgnQLQ = value;
		}
	}

	public double ShearH0In
	{
		get
		{
			return nVMNVFtcybv;
		}
		set
		{
			nVMNVFtcybv = value;
			OnPropertyChanged("ShearH0In");
		}
	}

	public double ShearH0Out
	{
		get
		{
			return l8JNVY6UGA9;
		}
		set
		{
			l8JNVY6UGA9 = value;
			OnPropertyChanged("ShearH0Out");
		}
	}

	public double ResolvedMemberLength
	{
		get
		{
			if (!(MemberLength <= 0.0))
			{
				return MemberLength;
			}
			return StoryHeight;
		}
	}

	public double ResolvedL0X
	{
		get
		{
			if (!(EffectiveLengthX <= 0.0))
			{
				return EffectiveLengthX;
			}
			return StoryHeight * Psi;
		}
	}

	public double ResolvedL0Y
	{
		get
		{
			if (!(EffectiveLengthY <= 0.0))
			{
				return EffectiveLengthY;
			}
			return StoryHeight * Psi;
		}
	}

	public double ResolvedH0In
	{
		get
		{
			if (!(ShearH0In <= 0.0))
			{
				return ShearH0In;
			}
			return WallShearCalculator.MX2NMduWStu(Length);
		}
	}

	public double ResolvedH0Out
	{
		get
		{
			if (!(ShearH0Out <= 0.0))
			{
				return ShearH0Out;
			}
			return WallShearCalculator.p2uNMpBogDo(Thickness, Cover);
		}
	}

	public string DimsText
	{
		get
		{
			double value = Math.Round(Length);
			double value2 = Math.Round(Thickness);
			if (WallSectionShapeFactory.bkeNC8f1G1t(Shape))
			{
				double value3 = Math.Round(FlangeWidth);
				double num = Math.Round(FlangeThickness);
				string value4 = ((WallSectionShapeFactory.iOQNC5fcn5f(Shape) && num > 0.0) ? $" tf={num}" : "");
				return $"H={value} W={value3} t={value2}{value4}";
			}
			return $"L={value} x t={value2}";
		}
	}

	public string RebarText
	{
		get
		{
			if (!(RebarArrangementType == "Bố trí canvas"))
			{
				if (!(RebarArrangementType == "Đều theo chu vi"))
				{
					return $"biên {BoundaryRebarCount}Ø{BoundaryRebarDia}/{BoundaryLength} + {DistributedRebarCount}Ø{DistributedRebarDia}";
				}
				return $"chu vi {RebarCountLong}x{RebarCountShort} Ø{RebarDiaPerimeter}";
			}
			if (CanvasLayout != null)
			{
				if (CanvasLayout.RectangleMode)
				{
					return $"Canvas: {CanvasLayout.Rectangles.Count} vùng chữ nhật";
				}
				return $"Canvas Ø{CanvasLayout.BaseDiameter}a{CanvasLayout.BaseSpacing} + {CanvasLayout.Groups.Count} vùng";
			}
			return "Canvas: chưa bố trí";
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool KP0DAL6OHH7VHfsJ2Uxr()
	{
		return bbK69U6OsAtYvNsDnbDD == null;
	}
}

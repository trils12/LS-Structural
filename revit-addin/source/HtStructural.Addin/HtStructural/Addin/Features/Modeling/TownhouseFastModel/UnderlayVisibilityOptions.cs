using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class UnderlayVisibilityOptions : INotifyPropertyChanged
{
	private bool qyFMVQUY779 = true;

	private double aoyMV6CTYQd = 0.35;

	private bool fTWMVrtyDD9 = true;

	private bool YNOMVXd4LLF;

	private bool AVGMV04YRTq = true;

	private double YgpMV2JpuOy = 1200.0;

	private bool gf1MVfCKMki = true;

	private bool fhFMVIvkpav = true;

	private bool csVMVyPNp8G = true;

	private bool uLrMVSIJ9ap = true;

	private bool sxEMVWZ2KgR = true;

	private bool JoFMV8fZtre = true;

	private bool xBIMV5IKN6n = true;

	private bool ABCMVueAdq6 = true;

	private static object? KwoB9VQyJG11F9em7vWa;

	public bool ShowUnderlay
	{
		get
		{
			return qyFMVQUY779;
		}
		set
		{
			if (qyFMVQUY779 != value)
			{
				qyFMVQUY779 = value;
				GaAMVhk4crE("ShowUnderlay");
			}
		}
	}

	public double Opacity
	{
		get
		{
			return aoyMV6CTYQd;
		}
		set
		{
			double num = Math.Max(0.05, Math.Min(1.0, value));
			if (Math.Abs(aoyMV6CTYQd - num) > 0.001)
			{
				aoyMV6CTYQd = num;
				GaAMVhk4crE("Opacity");
			}
		}
	}

	public double CutHeightMm
	{
		get
		{
			return YgpMV2JpuOy;
		}
		set
		{
			double num = Math.Max(50.0, Math.Min(10000.0, value));
			if (Math.Abs(YgpMV2JpuOy - num) > 0.001)
			{
				YgpMV2JpuOy = num;
				GaAMVhk4crE("CutHeightMm");
			}
		}
	}

	public bool ShowWalls
	{
		get
		{
			return fTWMVrtyDD9;
		}
		set
		{
			if (fTWMVrtyDD9 != value)
			{
				fTWMVrtyDD9 = value;
				GaAMVhk4crE("ShowWalls");
			}
		}
	}

	public bool ShowCoreOnly
	{
		get
		{
			return YNOMVXd4LLF;
		}
		set
		{
			if (YNOMVXd4LLF != value)
			{
				YNOMVXd4LLF = value;
				GaAMVhk4crE("ShowCoreOnly");
			}
		}
	}

	public bool ShowWallPlasterLayers
	{
		get
		{
			return AVGMV04YRTq;
		}
		set
		{
			if (AVGMV04YRTq != value)
			{
				AVGMV04YRTq = value;
				GaAMVhk4crE("ShowWallPlasterLayers");
			}
		}
	}

	public bool ShowDoorsWindows
	{
		get
		{
			return gf1MVfCKMki;
		}
		set
		{
			if (gf1MVfCKMki != value)
			{
				gf1MVfCKMki = value;
				GaAMVhk4crE("ShowDoorsWindows");
			}
		}
	}

	public bool ShowColumns
	{
		get
		{
			return fhFMVIvkpav;
		}
		set
		{
			if (fhFMVIvkpav != value)
			{
				fhFMVIvkpav = value;
				GaAMVhk4crE("ShowColumns");
			}
		}
	}

	public bool ShowStairs
	{
		get
		{
			return csVMVyPNp8G;
		}
		set
		{
			if (csVMVyPNp8G != value)
			{
				csVMVyPNp8G = value;
				GaAMVhk4crE("ShowStairs");
			}
		}
	}

	public bool ShowFloors
	{
		get
		{
			return uLrMVSIJ9ap;
		}
		set
		{
			if (uLrMVSIJ9ap != value)
			{
				uLrMVSIJ9ap = value;
				GaAMVhk4crE("ShowFloors");
			}
		}
	}

	public bool ShowFurniture
	{
		get
		{
			return sxEMVWZ2KgR;
		}
		set
		{
			if (sxEMVWZ2KgR != value)
			{
				sxEMVWZ2KgR = value;
				GaAMVhk4crE("ShowFurniture");
			}
		}
	}

	public bool ShowPlumbing
	{
		get
		{
			return JoFMV8fZtre;
		}
		set
		{
			if (JoFMV8fZtre != value)
			{
				JoFMV8fZtre = value;
				GaAMVhk4crE("ShowPlumbing");
			}
		}
	}

	public bool ShowOther
	{
		get
		{
			return xBIMV5IKN6n;
		}
		set
		{
			if (xBIMV5IKN6n != value)
			{
				xBIMV5IKN6n = value;
				GaAMVhk4crE("ShowOther");
			}
		}
	}

	public bool SnapToUnderlay
	{
		get
		{
			return ABCMVueAdq6;
		}
		set
		{
			if (ABCMVueAdq6 != value)
			{
				ABCMVueAdq6 = value;
				GaAMVhk4crE("SnapToUnderlay");
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private void GaAMVhk4crE([CallerMemberName] string? propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public UnderlayVisibilityOptions cx1MVw0hPrj()
	{
		return new UnderlayVisibilityOptions
		{
			ShowUnderlay = ShowUnderlay,
			Opacity = Opacity,
			ShowWalls = ShowWalls,
			ShowCoreOnly = ShowCoreOnly,
			ShowWallPlasterLayers = ShowWallPlasterLayers,
			ShowDoorsWindows = ShowDoorsWindows,
			ShowColumns = ShowColumns,
			ShowStairs = ShowStairs,
			ShowFloors = ShowFloors,
			ShowFurniture = ShowFurniture,
			ShowPlumbing = ShowPlumbing,
			ShowOther = ShowOther,
			SnapToUnderlay = SnapToUnderlay,
			CutHeightMm = CutHeightMm
		};
	}

	internal static bool oiUwSkQyDDqCM40OERhr()
	{
		return KwoB9VQyJG11F9em7vWa == null;
	}
}

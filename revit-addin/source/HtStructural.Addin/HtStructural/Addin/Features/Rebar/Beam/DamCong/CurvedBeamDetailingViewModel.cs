using System;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Beam.DamCong;

public class CurvedBeamDetailingViewModel : ObservableObject
{
	private readonly Document jSlexRj69Wv;

	private readonly CurvedBeamModel CXnexJ3lPjG;

	private bool XyNexDQWdIQ;

	[CompilerGenerated]
	private readonly ObservableCollection<string> x6pexbU5OEe;

	[CompilerGenerated]
	private readonly ObservableCollection<string> nByexvxsY3U;

	[CompilerGenerated]
	private readonly ICommand e5PexBqJRBJ;

	[CompilerGenerated]
	private readonly ICommand YRbexGTK7wL;

	[CompilerGenerated]
	private Action DolexhZrKAW;

	internal static object LfexN1Q94Igp0OdmmS5S;

	public CurvedBeamModel Model => CXnexJ3lPjG;

	public bool ShouldCreateRebar => XyNexDQWdIQ;

	public ObservableCollection<string> MainDiameterList
	{
		[CompilerGenerated]
		get
		{
			return x6pexbU5OEe;
		}
	}

	public ObservableCollection<string> StirrupDiameterList
	{
		[CompilerGenerated]
		get
		{
			return nByexvxsY3U;
		}
	}

	public ICommand DrawCommand
	{
		[CompilerGenerated]
		get
		{
			return e5PexBqJRBJ;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return YRbexGTK7wL;
		}
	}

	public string BeamMark
	{
		get
		{
			return CXnexJ3lPjG.BeamMark;
		}
		set
		{
			CXnexJ3lPjG.BeamMark = value;
			OnPropertyChanged("BeamMark");
		}
	}

	public double Width => Math.Round(CXnexJ3lPjG.Width, 1);

	public double Height => Math.Round(CXnexJ3lPjG.Height, 1);

	public double Length => Math.Round(CXnexJ3lPjG.Length, 1);

	public double Radius => Math.Round(CXnexJ3lPjG.Radius, 1);

	public double Cover
	{
		get
		{
			return CXnexJ3lPjG.Cover;
		}
		set
		{
			CXnexJ3lPjG.Cover = value;
			OnPropertyChanged("Cover");
		}
	}

	public int TopCount
	{
		get
		{
			return CXnexJ3lPjG.TopCount;
		}
		set
		{
			CXnexJ3lPjG.TopCount = value;
			OnPropertyChanged("TopCount");
		}
	}

	public string TopDiameter
	{
		get
		{
			return CXnexJ3lPjG.TopDiameter;
		}
		set
		{
			CXnexJ3lPjG.TopDiameter = value;
			OnPropertyChanged("TopDiameter");
		}
	}

	public int BottomCount
	{
		get
		{
			return CXnexJ3lPjG.BottomCount;
		}
		set
		{
			CXnexJ3lPjG.BottomCount = value;
			OnPropertyChanged("BottomCount");
		}
	}

	public string BottomDiameter
	{
		get
		{
			return CXnexJ3lPjG.BottomDiameter;
		}
		set
		{
			CXnexJ3lPjG.BottomDiameter = value;
			OnPropertyChanged("BottomDiameter");
		}
	}

	public bool CreateSideBars
	{
		get
		{
			return CXnexJ3lPjG.CreateSideBars;
		}
		set
		{
			CXnexJ3lPjG.CreateSideBars = value;
			OnPropertyChanged("CreateSideBars");
			OnPropertyChanged("IsSideBarsEnabled");
		}
	}

	public bool IsSideBarsEnabled => CreateSideBars;

	public int SideCount
	{
		get
		{
			return CXnexJ3lPjG.SideCount;
		}
		set
		{
			CXnexJ3lPjG.SideCount = value;
			OnPropertyChanged("SideCount");
		}
	}

	public string SideDiameter
	{
		get
		{
			return CXnexJ3lPjG.SideDiameter;
		}
		set
		{
			CXnexJ3lPjG.SideDiameter = value;
			OnPropertyChanged("SideDiameter");
		}
	}

	public string StirrupDiameter
	{
		get
		{
			return CXnexJ3lPjG.StirrupDiameter;
		}
		set
		{
			CXnexJ3lPjG.StirrupDiameter = value;
			OnPropertyChanged("StirrupDiameter");
		}
	}

	public double StirrupSpacingGoi
	{
		get
		{
			return CXnexJ3lPjG.StirrupSpacingGoi;
		}
		set
		{
			CXnexJ3lPjG.StirrupSpacingGoi = value;
			OnPropertyChanged("StirrupSpacingGoi");
		}
	}

	public double StirrupSpacingNhip
	{
		get
		{
			return CXnexJ3lPjG.StirrupSpacingNhip;
		}
		set
		{
			CXnexJ3lPjG.StirrupSpacingNhip = value;
			OnPropertyChanged("StirrupSpacingNhip");
		}
	}

	public double StirrupZoneFactor
	{
		get
		{
			return CXnexJ3lPjG.StirrupZoneFactor * 100.0;
		}
		set
		{
			CXnexJ3lPjG.StirrupZoneFactor = value / 100.0;
			OnPropertyChanged("StirrupZoneFactor");
		}
	}

	public bool IsStirrupUniform
	{
		get
		{
			return CXnexJ3lPjG.IsStirrupUniform;
		}
		set
		{
			CXnexJ3lPjG.IsStirrupUniform = value;
			OnPropertyChanged("IsStirrupUniform");
			OnPropertyChanged("IsStirrupZoneEnabled");
		}
	}

	public bool IsStirrupZoneEnabled => !IsStirrupUniform;

	public bool CreateSideStirrups
	{
		get
		{
			return CXnexJ3lPjG.CreateSideStirrups;
		}
		set
		{
			CXnexJ3lPjG.CreateSideStirrups = value;
			OnPropertyChanged("CreateSideStirrups");
		}
	}

	public double SideStirrupSpacing
	{
		get
		{
			return CXnexJ3lPjG.SideStirrupSpacing;
		}
		set
		{
			CXnexJ3lPjG.SideStirrupSpacing = value;
			OnPropertyChanged("SideStirrupSpacing");
		}
	}

	public bool CreateTopExtraBars
	{
		get
		{
			return CXnexJ3lPjG.CreateTopExtraBars;
		}
		set
		{
			CXnexJ3lPjG.CreateTopExtraBars = value;
			OnPropertyChanged("CreateTopExtraBars");
			OnPropertyChanged("IsTopExtraEnabled");
			OnPropertyChanged("IsTopExtraPercentEnabled");
			OnPropertyChanged("IsTopExtraCustomEnabled");
		}
	}

	public bool IsTopExtraEnabled => CreateTopExtraBars;

	public int TopExtraCount
	{
		get
		{
			return CXnexJ3lPjG.TopExtraCount;
		}
		set
		{
			CXnexJ3lPjG.TopExtraCount = value;
			OnPropertyChanged("TopExtraCount");
		}
	}

	public string TopExtraDiameter
	{
		get
		{
			return CXnexJ3lPjG.TopExtraDiameter;
		}
		set
		{
			CXnexJ3lPjG.TopExtraDiameter = value;
			OnPropertyChanged("TopExtraDiameter");
		}
	}

	public double TopExtraLengthFactor
	{
		get
		{
			return CXnexJ3lPjG.TopExtraLengthFactor * 100.0;
		}
		set
		{
			CXnexJ3lPjG.TopExtraLengthFactor = value / 100.0;
			OnPropertyChanged("TopExtraLengthFactor");
		}
	}

	public bool UseCustomTopExtraLength
	{
		get
		{
			return CXnexJ3lPjG.UseCustomTopExtraLength;
		}
		set
		{
			CXnexJ3lPjG.UseCustomTopExtraLength = value;
			OnPropertyChanged("UseCustomTopExtraLength");
			OnPropertyChanged("UsePercentTopExtraLength");
			OnPropertyChanged("IsTopExtraPercentEnabled");
			OnPropertyChanged("IsTopExtraCustomEnabled");
		}
	}

	public bool UsePercentTopExtraLength
	{
		get
		{
			return !CXnexJ3lPjG.UseCustomTopExtraLength;
		}
		set
		{
			CXnexJ3lPjG.UseCustomTopExtraLength = !value;
			OnPropertyChanged("UsePercentTopExtraLength");
			OnPropertyChanged("UseCustomTopExtraLength");
			OnPropertyChanged("IsTopExtraPercentEnabled");
			OnPropertyChanged("IsTopExtraCustomEnabled");
		}
	}

	public double CustomTopExtraLength
	{
		get
		{
			return CXnexJ3lPjG.CustomTopExtraLength;
		}
		set
		{
			CXnexJ3lPjG.CustomTopExtraLength = value;
			OnPropertyChanged("CustomTopExtraLength");
		}
	}

	public bool IsTopExtraPercentEnabled
	{
		get
		{
			if (CreateTopExtraBars)
			{
				return !UseCustomTopExtraLength;
			}
			return false;
		}
	}

	public bool IsTopExtraCustomEnabled
	{
		get
		{
			if (!CreateTopExtraBars)
			{
				return false;
			}
			return UseCustomTopExtraLength;
		}
	}

	public bool UseAnchorageHook
	{
		get
		{
			return CXnexJ3lPjG.UseAnchorageHook;
		}
		set
		{
			CXnexJ3lPjG.UseAnchorageHook = value;
			OnPropertyChanged("UseAnchorageHook");
		}
	}

	public double AnchorageLengthTop
	{
		get
		{
			return CXnexJ3lPjG.AnchorageLengthTop;
		}
		set
		{
			CXnexJ3lPjG.AnchorageLengthTop = value;
			OnPropertyChanged("AnchorageLengthTop");
		}
	}

	public double AnchorageLengthBottom
	{
		get
		{
			return CXnexJ3lPjG.AnchorageLengthBottom;
		}
		set
		{
			CXnexJ3lPjG.AnchorageLengthBottom = value;
			OnPropertyChanged("AnchorageLengthBottom");
		}
	}

	public double AnchorageExtensionTop
	{
		get
		{
			return CXnexJ3lPjG.AnchorageExtensionTop;
		}
		set
		{
			CXnexJ3lPjG.AnchorageExtensionTop = value;
			OnPropertyChanged("AnchorageExtensionTop");
		}
	}

	public double AnchorageExtensionBottom
	{
		get
		{
			return CXnexJ3lPjG.AnchorageExtensionBottom;
		}
		set
		{
			CXnexJ3lPjG.AnchorageExtensionBottom = value;
			OnPropertyChanged("AnchorageExtensionBottom");
		}
	}

	public string Partition
	{
		get
		{
			return CXnexJ3lPjG.Partition;
		}
		set
		{
			CXnexJ3lPjG.Partition = value;
			OnPropertyChanged("Partition");
		}
	}

	public bool Enable3DViewOverrides
	{
		get
		{
			return CXnexJ3lPjG.Enable3DViewOverrides;
		}
		set
		{
			CXnexJ3lPjG.Enable3DViewOverrides = value;
			OnPropertyChanged("Enable3DViewOverrides");
		}
	}

	public bool EnableColorByDiameter
	{
		get
		{
			return CXnexJ3lPjG.EnableColorByDiameter;
		}
		set
		{
			CXnexJ3lPjG.EnableColorByDiameter = value;
			OnPropertyChanged("EnableColorByDiameter");
		}
	}

	public bool InvertVector
	{
		get
		{
			return CXnexJ3lPjG.InvertVector;
		}
		set
		{
			CXnexJ3lPjG.InvertVector = value;
			OnPropertyChanged("InvertVector");
		}
	}

	public event Action RequestClose
	{
		[CompilerGenerated]
		add
		{
			Action action = DolexhZrKAW;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref DolexhZrKAW, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = DolexhZrKAW;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref DolexhZrKAW, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public CurvedBeamDetailingViewModel(Document document_1, CurvedBeamModel curvedBeamModel_1)
	{
		jSlexRj69Wv = document_1;
		CXnexJ3lPjG = curvedBeamModel_1;
		x6pexbU5OEe = new ObservableCollection<string>
		{
			"D6", "D8", "D10", "D12", "D14", "D16", "D18", "D20", "D22", "D25",
			"D28", "D32"
		};
		nByexvxsY3U = new ObservableCollection<string> { "D6", "D8", "D10", "D12" };
		e5PexBqJRBJ = new CurvedBeamRelayCommand(oMgexZ1MvCy);
		YRbexGTK7wL = new CurvedBeamRelayCommand(HH6exPMQZsh);
	}

	private void oMgexZ1MvCy()
	{
		XyNexDQWdIQ = true;
		DolexhZrKAW?.Invoke();
	}

	private void HH6exPMQZsh()
	{
		XyNexDQWdIQ = false;
		DolexhZrKAW?.Invoke();
	}

	internal static bool proD0DQ9o03tRpt8CHGG()
	{
		return LfexN1Q94Igp0OdmmS5S == null;
	}
}

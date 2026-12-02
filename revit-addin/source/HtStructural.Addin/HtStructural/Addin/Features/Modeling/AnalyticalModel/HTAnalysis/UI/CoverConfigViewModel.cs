using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.UI;

public class CoverConfigViewModel : INotifyPropertyChanged
{
	private readonly CoverConfig UdWN4oph7Ze;

	private string CJON4ke18WM = "COLUMN_WALL";

	private double H4GN4ALay6W;

	private double NDWN4FWK8of;

	private double TQiN4YAh2fN;

	private double e8ON4dL9gep;

	private double tCZN4pO6aHw;

	private double Bu2N4tceCHe;

	private double StmN4zrhlUR;

	private double NWiNoV9ivRh;

	private double be1NonjpV2p;

	private double klGNosGZedx;

	private double XqSNoHtnWsb;

	private double nVoNoUEIPyt;

	private double l0VNoLldtOr;

	private double QVdNoCXBJMp;

	private double GGANoigGd67;

	[CompilerGenerated]
	private readonly ICommand UrFNoeLkVv5;

	internal static object jQw3sP6pNfPLS8dPWioK;

	public string SelectedElement
	{
		get
		{
			return CJON4ke18WM;
		}
		set
		{
			if (CJON4ke18WM != value)
			{
				CJON4ke18WM = value;
				OnPropertyChanged("SelectedElement");
				OnPropertyChanged("IsColumnWallVisible");
				OnPropertyChanged("IsBeamVisible");
				OnPropertyChanged("IsSlabVisible");
				OnPropertyChanged("IsFoundationBeamVisible");
				OnPropertyChanged("IsStripSlabVisible");
				OnPropertyChanged("IsPileCapVisible");
			}
		}
	}

	public bool IsColumnWallVisible => SelectedElement == "COLUMN_WALL";

	public bool IsBeamVisible => SelectedElement == "BEAM";

	public bool IsSlabVisible => SelectedElement == "SLAB";

	public bool IsFoundationBeamVisible => SelectedElement == "FOUNDATION_BEAM";

	public bool IsStripSlabVisible => SelectedElement == "STRIP_SLAB";

	public bool IsPileCapVisible => SelectedElement == "PILE_CAP";

	public double ColumnCover
	{
		get
		{
			return H4GN4ALay6W;
		}
		set
		{
			if (Math.Abs(H4GN4ALay6W - value) > 0.001)
			{
				H4GN4ALay6W = value;
				OnPropertyChanged("ColumnCover");
			}
		}
	}

	public double WallCover
	{
		get
		{
			return NDWN4FWK8of;
		}
		set
		{
			if (Math.Abs(NDWN4FWK8of - value) > 0.001)
			{
				NDWN4FWK8of = value;
				OnPropertyChanged("WallCover");
			}
		}
	}

	public double BeamTopCover
	{
		get
		{
			return TQiN4YAh2fN;
		}
		set
		{
			if (Math.Abs(TQiN4YAh2fN - value) > 0.001)
			{
				TQiN4YAh2fN = value;
				OnPropertyChanged("BeamTopCover");
			}
		}
	}

	public double BeamBotCover
	{
		get
		{
			return e8ON4dL9gep;
		}
		set
		{
			if (Math.Abs(e8ON4dL9gep - value) > 0.001)
			{
				e8ON4dL9gep = value;
				OnPropertyChanged("BeamBotCover");
			}
		}
	}

	public double BeamSideCover
	{
		get
		{
			return tCZN4pO6aHw;
		}
		set
		{
			if (Math.Abs(tCZN4pO6aHw - value) > 0.001)
			{
				tCZN4pO6aHw = value;
				OnPropertyChanged("BeamSideCover");
			}
		}
	}

	public double SlabBotCover
	{
		get
		{
			return Bu2N4tceCHe;
		}
		set
		{
			if (Math.Abs(Bu2N4tceCHe - value) > 0.001)
			{
				Bu2N4tceCHe = value;
				OnPropertyChanged("SlabBotCover");
			}
		}
	}

	public double SlabTopCover
	{
		get
		{
			return StmN4zrhlUR;
		}
		set
		{
			if (Math.Abs(StmN4zrhlUR - value) > 0.001)
			{
				StmN4zrhlUR = value;
				OnPropertyChanged("SlabTopCover");
			}
		}
	}

	public double FoundationBeamBotCover
	{
		get
		{
			return NWiNoV9ivRh;
		}
		set
		{
			if (Math.Abs(NWiNoV9ivRh - value) > 0.001)
			{
				NWiNoV9ivRh = value;
				OnPropertyChanged("FoundationBeamBotCover");
			}
		}
	}

	public double FoundationBeamTopCover
	{
		get
		{
			return be1NonjpV2p;
		}
		set
		{
			if (Math.Abs(be1NonjpV2p - value) > 0.001)
			{
				be1NonjpV2p = value;
				OnPropertyChanged("FoundationBeamTopCover");
			}
		}
	}

	public double FoundationBeamSideCover
	{
		get
		{
			return klGNosGZedx;
		}
		set
		{
			if (Math.Abs(klGNosGZedx - value) > 0.001)
			{
				klGNosGZedx = value;
				OnPropertyChanged("FoundationBeamSideCover");
			}
		}
	}

	public double StripSlabBotCover
	{
		get
		{
			return XqSNoHtnWsb;
		}
		set
		{
			if (Math.Abs(XqSNoHtnWsb - value) > 0.001)
			{
				XqSNoHtnWsb = value;
				OnPropertyChanged("StripSlabBotCover");
			}
		}
	}

	public double StripSlabTopCover
	{
		get
		{
			return nVoNoUEIPyt;
		}
		set
		{
			if (Math.Abs(nVoNoUEIPyt - value) > 0.001)
			{
				nVoNoUEIPyt = value;
				OnPropertyChanged("StripSlabTopCover");
			}
		}
	}

	public double PileCapBotCover
	{
		get
		{
			return l0VNoLldtOr;
		}
		set
		{
			if (Math.Abs(l0VNoLldtOr - value) > 0.001)
			{
				l0VNoLldtOr = value;
				OnPropertyChanged("PileCapBotCover");
			}
		}
	}

	public double PileCapTopCover
	{
		get
		{
			return QVdNoCXBJMp;
		}
		set
		{
			if (Math.Abs(QVdNoCXBJMp - value) > 0.001)
			{
				QVdNoCXBJMp = value;
				OnPropertyChanged("PileCapTopCover");
			}
		}
	}

	public double PileCapSideCover
	{
		get
		{
			return GGANoigGd67;
		}
		set
		{
			if (Math.Abs(GGANoigGd67 - value) > 0.001)
			{
				GGANoigGd67 = value;
				OnPropertyChanged("PileCapSideCover");
			}
		}
	}

	public ICommand SelectElementCommand
	{
		[CompilerGenerated]
		get
		{
			return UrFNoeLkVv5;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public CoverConfigViewModel(CoverConfig coverConfig_1, string string_1 = "COLUMN_WALL")
	{
		UdWN4oph7Ze = coverConfig_1 ?? new CoverConfig();
		CJON4ke18WM = ((!string.IsNullOrEmpty(string_1)) ? string_1 : "COLUMN_WALL");
		RbnN4a2LIhh(UdWN4oph7Ze);
		UrFNoeLkVv5 = new RelayCommand((object object_1) =>
		{
			if (object_1 is string text && !string.IsNullOrEmpty(text))
			{
				SelectedElement = text;
			}
		});
	}

	public void RbnN4a2LIhh(CoverConfig coverConfig_1)
	{
		ColumnCover = ((coverConfig_1.ColumnCover <= 0.0) ? 30.0 : coverConfig_1.ColumnCover);
		WallCover = ((coverConfig_1.WallCover <= 0.0) ? 25.0 : coverConfig_1.WallCover);
		BeamTopCover = ((coverConfig_1.BeamTopCover <= 0.0) ? 30.0 : coverConfig_1.BeamTopCover);
		BeamBotCover = ((coverConfig_1.BeamBotCover <= 0.0) ? 30.0 : coverConfig_1.BeamBotCover);
		BeamSideCover = ((coverConfig_1.BeamSideCover <= 0.0) ? 25.0 : coverConfig_1.BeamSideCover);
		SlabBotCover = ((coverConfig_1.SlabBotCover <= 0.0) ? 20.0 : coverConfig_1.SlabBotCover);
		SlabTopCover = ((coverConfig_1.SlabTopCover <= 0.0) ? 20.0 : coverConfig_1.SlabTopCover);
		FoundationBeamBotCover = ((coverConfig_1.FoundationBeamBotCover <= 0.0) ? 50.0 : coverConfig_1.FoundationBeamBotCover);
		FoundationBeamTopCover = ((coverConfig_1.FoundationBeamTopCover <= 0.0) ? 35.0 : coverConfig_1.FoundationBeamTopCover);
		FoundationBeamSideCover = ((coverConfig_1.FoundationBeamSideCover <= 0.0) ? 35.0 : coverConfig_1.FoundationBeamSideCover);
		StripSlabBotCover = ((coverConfig_1.StripSlabBotCover <= 0.0) ? 50.0 : coverConfig_1.StripSlabBotCover);
		StripSlabTopCover = ((coverConfig_1.StripSlabTopCover <= 0.0) ? 35.0 : coverConfig_1.StripSlabTopCover);
		PileCapBotCover = ((coverConfig_1.PileCapBotCover <= 0.0) ? 70.0 : coverConfig_1.PileCapBotCover);
		PileCapTopCover = ((coverConfig_1.PileCapTopCover <= 0.0) ? 40.0 : coverConfig_1.PileCapTopCover);
		PileCapSideCover = ((coverConfig_1.PileCapSideCover <= 0.0) ? 40.0 : coverConfig_1.PileCapSideCover);
	}

	public void j9wN4KMh2v3()
	{
		CoverConfig iuFDqiN2rZs4sFMhuQNt_ = new CoverConfig();
		RbnN4a2LIhh(iuFDqiN2rZs4sFMhuQNt_);
	}

	public void PhZN4EK7xhX()
	{
		UdWN4oph7Ze.ColumnCover = ColumnCover;
		UdWN4oph7Ze.WallCover = WallCover;
		UdWN4oph7Ze.BeamTopCover = BeamTopCover;
		UdWN4oph7Ze.BeamBotCover = BeamBotCover;
		UdWN4oph7Ze.BeamSideCover = BeamSideCover;
		UdWN4oph7Ze.SlabBotCover = SlabBotCover;
		UdWN4oph7Ze.SlabTopCover = SlabTopCover;
		UdWN4oph7Ze.FoundationBeamBotCover = FoundationBeamBotCover;
		UdWN4oph7Ze.FoundationBeamTopCover = FoundationBeamTopCover;
		UdWN4oph7Ze.FoundationBeamSideCover = FoundationBeamSideCover;
		UdWN4oph7Ze.StripSlabBotCover = StripSlabBotCover;
		UdWN4oph7Ze.StripSlabTopCover = StripSlabTopCover;
		UdWN4oph7Ze.PileCapBotCover = PileCapBotCover;
		UdWN4oph7Ze.PileCapTopCover = PileCapTopCover;
		UdWN4oph7Ze.PileCapSideCover = PileCapSideCover;
	}

	protected virtual void OnPropertyChanged(string string_1)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_1));
	}

	[CompilerGenerated]
	private void UoNN44baqjA(object object_1)
	{
		if (object_1 is string text && !string.IsNullOrEmpty(text))
		{
			SelectedElement = text;
		}
	}

	internal static bool PFMMpw6pctXu4dpGgnWC()
	{
		return jQw3sP6pNfPLS8dPWioK == null;
	}
}

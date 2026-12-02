using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Input;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToEtabs;

public class CadToEtabsViewModel : INotifyPropertyChanged
{
	private UIApplication JT5c6K7C2Dk;

	private CadToEtabsService Qj2c6EyqyQg;

	[CompilerGenerated]
	private ObservableCollection<string> bj4c64OPFBW = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> Vl4c6oq4dAZ = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> kidc6kBA61M = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<string> GoOc6A52UYh = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<ScannedLevelItem> Hfyc6Fti29u = new ObservableCollection<ScannedLevelItem>();

	[CompilerGenerated]
	private ObservableCollection<ScannedGridItem> zn3c6YoIRPF = new ObservableCollection<ScannedGridItem>();

	[CompilerGenerated]
	private ObservableCollection<ParsedSectionItem> zZtc6drBU6W = new ObservableCollection<ParsedSectionItem>();

	private string nGbc6prYWEh = "D20x40, C30x30\nV20, S15";

	private string gIMc6tZcLBn = "Dầm";

	[CompilerGenerated]
	private readonly List<string> Bcyc6zO5Zck = new List<string> { "Dầm", "Cột", "Vách", "Sàn" };

	private string WHUcrVyaf0p = "D";

	private int J05crnoq83L = 20;

	private int HDBcrsST6qv = 40;

	private int hqccrH44BDo = 5;

	private int cRHcrUtPDA2 = 30;

	private int XFWcrLu8H0I = 60;

	private int F0ccrCp6H8K = 10;

	[CompilerGenerated]
	private ObservableCollection<CadElementItem> saRcriSlcDg = new ObservableCollection<CadElementItem>();

	[CompilerGenerated]
	private ObservableCollection<LayerSectionMapping> iHbcreLIIVB = new ObservableCollection<LayerSectionMapping>();

	[CompilerGenerated]
	private ObservableCollection<SectionUsageSummary> bibcrlbfsSx = new ObservableCollection<SectionUsageSummary>();

	[CompilerGenerated]
	private List<double> CH5crMqQ2Sm = new List<double>();

	[CompilerGenerated]
	private List<double> EUvcr9iecbT = new List<double>();

	private int aWWcrxQqj1r;

	[CompilerGenerated]
	private EventHandler p8gcrmhdRG7;

	private string ytXcrjtOPoM = "Chưa quét lưới";

	private string f3HcrNPk447;

	[CompilerGenerated]
	private EventHandler<string> IxBcrc4R07x;

	private string aKacrTDc6Z5;

	private string CxKcr3RIr2O;

	private string bcocrZe91R8;

	private string fqucrPO9Fiv;

	private string om8crREVf1A;

	private string Ik5crJwI4ne;

	private double d67crD3SRih = 250.0;

	private string rkAcrbXB7ul = "Chưa kết nối ETABS";

	private string EkAcrvMTR4C = "Chưa nhận CAD";

	private string KkhcrBJJTZR = "Gốc CAD: Chưa thiết lập";

	private string Tk8crGINkSY = "Cốt 0.0: Chưa thiết lập";

	private string eWacrhMfhcS = "Sẵn sàng. Vui lòng kết nối ETABS và CAD.";

	[CompilerGenerated]
	private readonly ICommand seVcrwAlnTu;

	[CompilerGenerated]
	private readonly ICommand o7ecrQbLx7Q;

	[CompilerGenerated]
	private readonly ICommand ij3cr65f4FO;

	[CompilerGenerated]
	private readonly ICommand IFkcrrdfE1G;

	[CompilerGenerated]
	private readonly ICommand CnQcrXQCuXu;

	[CompilerGenerated]
	private readonly ICommand AqAcr0RR1dR;

	[CompilerGenerated]
	private readonly ICommand yfVcr2bhkVu;

	[CompilerGenerated]
	private readonly ICommand NZXcrfKmqWR;

	[CompilerGenerated]
	private readonly ICommand mlMcrI8uUrK;

	[CompilerGenerated]
	private readonly ICommand mXQcrypJCuw;

	[CompilerGenerated]
	private readonly ICommand gmOcrSSC84C;

	[CompilerGenerated]
	private readonly ICommand bLecrWBaQjV;

	[CompilerGenerated]
	private readonly ICommand WsTcr8UV5wj;

	[CompilerGenerated]
	private readonly ICommand kmocr5rlo3l;

	[CompilerGenerated]
	private readonly ICommand bFpcruOEXXY;

	[CompilerGenerated]
	private readonly ICommand D4Jcr15hR70;

	[CompilerGenerated]
	private readonly ICommand E9vcr70qw1B;

	private static object p6VF7xrniqWlFiOc1so4;

	public ObservableCollection<string> EtabsStories
	{
		[CompilerGenerated]
		get
		{
			return bj4c64OPFBW;
		}
		[CompilerGenerated]
		set
		{
			bj4c64OPFBW = value;
		}
	}

	public ObservableCollection<string> FrameSections
	{
		[CompilerGenerated]
		get
		{
			return Vl4c6oq4dAZ;
		}
		[CompilerGenerated]
		set
		{
			Vl4c6oq4dAZ = value;
		}
	}

	public ObservableCollection<string> WallSections
	{
		[CompilerGenerated]
		get
		{
			return kidc6kBA61M;
		}
		[CompilerGenerated]
		set
		{
			kidc6kBA61M = value;
		}
	}

	public ObservableCollection<string> SlabSections
	{
		[CompilerGenerated]
		get
		{
			return GoOc6A52UYh;
		}
		[CompilerGenerated]
		set
		{
			GoOc6A52UYh = value;
		}
	}

	public ObservableCollection<ScannedLevelItem> ScannedLevels
	{
		[CompilerGenerated]
		get
		{
			return Hfyc6Fti29u;
		}
		[CompilerGenerated]
		set
		{
			Hfyc6Fti29u = value;
		}
	}

	public ObservableCollection<ScannedGridItem> ScannedGrids
	{
		[CompilerGenerated]
		get
		{
			return zn3c6YoIRPF;
		}
		[CompilerGenerated]
		set
		{
			zn3c6YoIRPF = value;
		}
	}

	public ObservableCollection<ParsedSectionItem> ParsedSections
	{
		[CompilerGenerated]
		get
		{
			return zZtc6drBU6W;
		}
		[CompilerGenerated]
		set
		{
			zZtc6drBU6W = value;
		}
	}

	public string RawSectionInput
	{
		get
		{
			return nGbc6prYWEh;
		}
		set
		{
			nGbc6prYWEh = value;
			nkWc6I5D6hp("RawSectionInput");
		}
	}

	public string SelectedGenType
	{
		get
		{
			return gIMc6tZcLBn;
		}
		set
		{
			gIMc6tZcLBn = value;
			nkWc6I5D6hp("SelectedGenType");
			US3c6Nv9TKS();
		}
	}

	public List<string> GenTypes
	{
		[CompilerGenerated]
		get
		{
			return Bcyc6zO5Zck;
		}
	}

	public string GenPrefix
	{
		get
		{
			return WHUcrVyaf0p;
		}
		set
		{
			WHUcrVyaf0p = value;
			nkWc6I5D6hp("GenPrefix");
		}
	}

	public int GenBMin
	{
		get
		{
			return J05crnoq83L;
		}
		set
		{
			J05crnoq83L = value;
			nkWc6I5D6hp("GenBMin");
		}
	}

	public int GenBMax
	{
		get
		{
			return HDBcrsST6qv;
		}
		set
		{
			HDBcrsST6qv = value;
			nkWc6I5D6hp("GenBMax");
		}
	}

	public int GenBStep
	{
		get
		{
			return hqccrH44BDo;
		}
		set
		{
			hqccrH44BDo = value;
			nkWc6I5D6hp("GenBStep");
		}
	}

	public int GenHMin
	{
		get
		{
			return cRHcrUtPDA2;
		}
		set
		{
			cRHcrUtPDA2 = value;
			nkWc6I5D6hp("GenHMin");
		}
	}

	public int GenHMax
	{
		get
		{
			return XFWcrLu8H0I;
		}
		set
		{
			XFWcrLu8H0I = value;
			nkWc6I5D6hp("GenHMax");
		}
	}

	public int GenHStep
	{
		get
		{
			return F0ccrCp6H8K;
		}
		set
		{
			F0ccrCp6H8K = value;
			nkWc6I5D6hp("GenHStep");
		}
	}

	public ObservableCollection<CadElementItem> ScannedElements
	{
		[CompilerGenerated]
		get
		{
			return saRcriSlcDg;
		}
		[CompilerGenerated]
		set
		{
			saRcriSlcDg = value;
		}
	}

	public ObservableCollection<LayerSectionMapping> LayerMappings
	{
		[CompilerGenerated]
		get
		{
			return iHbcreLIIVB;
		}
		[CompilerGenerated]
		set
		{
			iHbcreLIIVB = value;
		}
	}

	public ObservableCollection<SectionUsageSummary> CurrentFloorStatistics
	{
		[CompilerGenerated]
		get
		{
			return bibcrlbfsSx;
		}
		[CompilerGenerated]
		set
		{
			bibcrlbfsSx = value;
		}
	}

	public List<double> ScannedGridX
	{
		[CompilerGenerated]
		get
		{
			return CH5crMqQ2Sm;
		}
		[CompilerGenerated]
		set
		{
			CH5crMqQ2Sm = value;
		}
	}

	public List<double> ScannedGridY
	{
		[CompilerGenerated]
		get
		{
			return EUvcr9iecbT;
		}
		[CompilerGenerated]
		set
		{
			EUvcr9iecbT = value;
		}
	}

	public int SelectedTabIndex
	{
		get
		{
			return aWWcrxQqj1r;
		}
		set
		{
			aWWcrxQqj1r = value;
			nkWc6I5D6hp("SelectedTabIndex");
		}
	}

	public string GridStatus
	{
		get
		{
			return ytXcrjtOPoM;
		}
		set
		{
			ytXcrjtOPoM = value;
			nkWc6I5D6hp("GridStatus");
		}
	}

	public int TotalColumns => Enumerable.Count(ScannedElements, (CadElementItem cadElementItem_0) => cadElementItem_0.Type == CadElementType.Column && cadElementItem_0.FloorStory == SelectedFloor);

	public int TotalBeams => Enumerable.Count(ScannedElements, (CadElementItem cadElementItem_0) => cadElementItem_0.Type == CadElementType.Beam && cadElementItem_0.FloorStory == SelectedFloor);

	public int TotalWalls => Enumerable.Count(ScannedElements, (CadElementItem cadElementItem_0) => cadElementItem_0.Type == CadElementType.Wall && cadElementItem_0.FloorStory == SelectedFloor);

	public int TotalSlabs => Enumerable.Count(ScannedElements, (CadElementItem cadElementItem_0) => cadElementItem_0.Type == CadElementType.Slab && cadElementItem_0.FloorStory == SelectedFloor);

	public int GrandTotalColumns => Enumerable.Count(ScannedElements, (CadElementItem e) => e.Type == CadElementType.Column);

	public int GrandTotalBeams => Enumerable.Count(ScannedElements, (CadElementItem e) => e.Type == CadElementType.Beam);

	public int GrandTotalWalls => Enumerable.Count(ScannedElements, (CadElementItem e) => e.Type == CadElementType.Wall);

	public int GrandTotalSlabs => Enumerable.Count(ScannedElements, (CadElementItem e) => e.Type == CadElementType.Slab);

	public string CanvasHeader
	{
		get
		{
			if (string.IsNullOrEmpty(SelectedFloor))
			{
				return "Mặt Bằng 2D — Chưa chọn tầng";
			}
			return $"Mặt Bằng 2D — Tầng: {SelectedFloor}  (Đáy: {SelectedBaseStory} → Đỉnh: {SelectedTopStory})";
		}
	}

	public string SelectedFloor
	{
		get
		{
			return f3HcrNPk447;
		}
		set
		{
			f3HcrNPk447 = value;
			nkWc6I5D6hp("SelectedFloor");
			SelectedTopStory = value;
			List<ScannedLevelItem> list = ScannedLevels.OrderBy((ScannedLevelItem l) => l.Elevation).ToList();
			int num = ((!string.IsNullOrEmpty(value)) ? list.FindIndex((ScannedLevelItem l) => l.Name == value) : (-1));
			SelectedBaseStory = ((num <= 0) ? "Base" : list[num - 1].Name);
			v6Wc6T3RFCX();
			IxBcrc4R07x?.Invoke(this, value);
		}
	}

	public string SelectedBaseStory
	{
		get
		{
			return aKacrTDc6Z5;
		}
		set
		{
			aKacrTDc6Z5 = value;
			nkWc6I5D6hp("SelectedBaseStory");
		}
	}

	public string SelectedTopStory
	{
		get
		{
			return CxKcr3RIr2O;
		}
		set
		{
			CxKcr3RIr2O = value;
			nkWc6I5D6hp("SelectedTopStory");
		}
	}

	public string SelectedBeamSection
	{
		get
		{
			return bcocrZe91R8;
		}
		set
		{
			bcocrZe91R8 = value;
			nkWc6I5D6hp("SelectedBeamSection");
		}
	}

	public string SelectedColumnSection
	{
		get
		{
			return fqucrPO9Fiv;
		}
		set
		{
			fqucrPO9Fiv = value;
			nkWc6I5D6hp("SelectedColumnSection");
		}
	}

	public string SelectedWallSection
	{
		get
		{
			return om8crREVf1A;
		}
		set
		{
			om8crREVf1A = value;
			nkWc6I5D6hp("SelectedWallSection");
		}
	}

	public string SelectedSlabSection
	{
		get
		{
			return Ik5crJwI4ne;
		}
		set
		{
			Ik5crJwI4ne = value;
			nkWc6I5D6hp("SelectedSlabSection");
		}
	}

	public double SnapTolerance
	{
		get
		{
			return d67crD3SRih;
		}
		set
		{
			d67crD3SRih = value;
			nkWc6I5D6hp("SnapTolerance");
		}
	}

	public string EtabsStatusText
	{
		get
		{
			return rkAcrbXB7ul;
		}
		set
		{
			rkAcrbXB7ul = value;
			nkWc6I5D6hp("EtabsStatusText");
		}
	}

	public string CadStatusText
	{
		get
		{
			return EkAcrvMTR4C;
		}
		set
		{
			EkAcrvMTR4C = value;
			nkWc6I5D6hp("CadStatusText");
		}
	}

	public string BasePointText
	{
		get
		{
			return KkhcrBJJTZR;
		}
		set
		{
			KkhcrBJJTZR = value;
			nkWc6I5D6hp("BasePointText");
		}
	}

	public string ZeroElevText
	{
		get
		{
			return Tk8crGINkSY;
		}
		set
		{
			Tk8crGINkSY = value;
			nkWc6I5D6hp("ZeroElevText");
		}
	}

	public string GlobalStatus
	{
		get
		{
			return eWacrhMfhcS;
		}
		set
		{
			eWacrhMfhcS = value;
			nkWc6I5D6hp("GlobalStatus");
		}
	}

	public ICommand ConnectEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return seVcrwAlnTu;
		}
	}

	public ICommand ConnectCadCommand
	{
		[CompilerGenerated]
		get
		{
			return o7ecrQbLx7Q;
		}
	}

	public ICommand BatchExportCommand
	{
		[CompilerGenerated]
		get
		{
			return ij3cr65f4FO;
		}
	}

	public ICommand DrawColumnCommand
	{
		[CompilerGenerated]
		get
		{
			return IFkcrrdfE1G;
		}
	}

	public ICommand DrawFloorCommand
	{
		[CompilerGenerated]
		get
		{
			return CnQcrXQCuXu;
		}
	}

	public ICommand DrawBeamCommand
	{
		[CompilerGenerated]
		get
		{
			return AqAcr0RR1dR;
		}
	}

	public ICommand DrawWallCommand
	{
		[CompilerGenerated]
		get
		{
			return yfVcr2bhkVu;
		}
	}

	public ICommand PickBasePointCommand
	{
		[CompilerGenerated]
		get
		{
			return NZXcrfKmqWR;
		}
	}

	public ICommand ScanGridsCommand
	{
		[CompilerGenerated]
		get
		{
			return mlMcrI8uUrK;
		}
	}

	public ICommand ScanLevelsCommand
	{
		[CompilerGenerated]
		get
		{
			return mXQcrypJCuw;
		}
	}

	public ICommand PickZeroElevCommand
	{
		[CompilerGenerated]
		get
		{
			return gmOcrSSC84C;
		}
	}

	public ICommand PushAllToEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return bLecrWBaQjV;
		}
	}

	public ICommand ClearCanvasCommand
	{
		[CompilerGenerated]
		get
		{
			return WsTcr8UV5wj;
		}
	}

	public ICommand ParseSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return kmocr5rlo3l;
		}
	}

	public ICommand CreateSectionsInEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return bFpcruOEXXY;
		}
	}

	public ICommand GenerateSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return D4Jcr15hR70;
		}
	}

	public ICommand ClearSectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return E9vcr70qw1B;
		}
	}

	public event EventHandler GridsScanned
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = p8gcrmhdRG7;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref p8gcrmhdRG7, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = p8gcrmhdRG7;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref p8gcrmhdRG7, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<string> FloorChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler<string> eventHandler = IxBcrc4R07x;
			EventHandler<string> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<string> value2 = (EventHandler<string>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref IxBcrc4R07x, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler<string> eventHandler = IxBcrc4R07x;
			EventHandler<string> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<string> value2 = (EventHandler<string>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref IxBcrc4R07x, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private void US3c6Nv9TKS()
	{
		if (!(SelectedGenType == "Dầm"))
		{
			if (SelectedGenType == "Cột")
			{
				GenPrefix = "C";
			}
			else if (SelectedGenType == "Vách")
			{
				GenPrefix = "V";
			}
			else if (SelectedGenType == "Sàn")
			{
				GenPrefix = "S";
			}
		}
		else
		{
			GenPrefix = "D";
		}
	}

	public void uFic6cYY2xR()
	{
		p8gcrmhdRG7?.Invoke(this, EventArgs.Empty);
	}

	public void v6Wc6T3RFCX()
	{
		nkWc6I5D6hp("TotalColumns");
		nkWc6I5D6hp("TotalBeams");
		nkWc6I5D6hp("TotalWalls");
		nkWc6I5D6hp("TotalSlabs");
		nkWc6I5D6hp("GrandTotalColumns");
		nkWc6I5D6hp("GrandTotalBeams");
		nkWc6I5D6hp("GrandTotalWalls");
		nkWc6I5D6hp("GrandTotalSlabs");
		nkWc6I5D6hp("CanvasHeader");
		xjbc63N0hnr();
	}

	private void xjbc63N0hnr()
	{
		CurrentFloorStatistics.Clear();
		if (string.IsNullOrEmpty(SelectedFloor))
		{
			return;
		}
		List<CadElementItem> source = ScannedElements.Where((CadElementItem cadElementItem_0) => cadElementItem_0.FloorStory == SelectedFloor).ToList();
		foreach (IGrouping<string, CadElementItem> item in from e in source
			where e.Type == CadElementType.Column
			group e by $"Cot_{e.SectionWidth}x{e.SectionHeight}")
		{
			CurrentFloorStatistics.Add(new SectionUsageSummary
			{
				TypeName = "Cột",
				SectionName = item.Key,
				Count = item.Count()
			});
		}
		foreach (IGrouping<string, CadElementItem> item2 in from cadElementItem_0 in source
			where cadElementItem_0.Type == CadElementType.Beam
			group cadElementItem_0 by VZfc6ZVqroO(cadElementItem_0.Layer, CadElementType.Beam))
		{
			CurrentFloorStatistics.Add(new SectionUsageSummary
			{
				TypeName = "Dầm",
				SectionName = item2.Key,
				Count = item2.Count()
			});
		}
		foreach (IGrouping<string, CadElementItem> item3 in from cadElementItem_0 in source
			where cadElementItem_0.Type == CadElementType.Wall
			group cadElementItem_0 by VZfc6ZVqroO(cadElementItem_0.Layer, CadElementType.Wall))
		{
			CurrentFloorStatistics.Add(new SectionUsageSummary
			{
				TypeName = "Vách",
				SectionName = item3.Key,
				Count = item3.Count()
			});
		}
		foreach (IGrouping<string, CadElementItem> item4 in from cadElementItem_0 in source
			where cadElementItem_0.Type == CadElementType.Slab
			group cadElementItem_0 by VZfc6ZVqroO(cadElementItem_0.Layer, CadElementType.Slab))
		{
			CurrentFloorStatistics.Add(new SectionUsageSummary
			{
				TypeName = "Sàn",
				SectionName = item4.Key,
				Count = item4.Count()
			});
		}
	}

	private string VZfc6ZVqroO(string string_16, CadElementType cadElementType_0)
	{
		LayerSectionMapping layerSectionMapping2 = LayerMappings.FirstOrDefault((LayerSectionMapping m) => m.LayerName == string_16 && m.Type == cadElementType_0);
		if (layerSectionMapping2 == null || string.IsNullOrEmpty(layerSectionMapping2.EtabsSection) || !(layerSectionMapping2.EtabsSection != "None"))
		{
			if (cadElementType_0 != CadElementType.Beam)
			{
				if (cadElementType_0 != CadElementType.Wall)
				{
					if (cadElementType_0 != CadElementType.Slab)
					{
						return "Default";
					}
					return SelectedSlabSection ?? "Default";
				}
				return SelectedWallSection ?? "Default";
			}
			return SelectedBeamSection ?? "Default";
		}
		return layerSectionMapping2.EtabsSection;
	}

	public CadToEtabsViewModel(UIApplication uiapplication_1)
	{
		JT5c6K7C2Dk = uiapplication_1;
		Qj2c6EyqyQg = new CadToEtabsService(this);
		seVcrwAlnTu = new CadToEtabsRelayCommand(KsRc6PMNDHR);
		o7ecrQbLx7Q = new CadToEtabsRelayCommand(d7yc6RalL2N);
		ij3cr65f4FO = new CadToEtabsRelayCommand(wLOc6JL7tqp);
		IFkcrrdfE1G = new CadToEtabsRelayCommand(Cokc6DZRuMf);
		CnQcrXQCuXu = new CadToEtabsRelayCommand(BrYc6blVxgF);
		AqAcr0RR1dR = new CadToEtabsRelayCommand(q66c6v7E9Kx);
		yfVcr2bhkVu = new CadToEtabsRelayCommand(IqFc6Bxr70L);
		NZXcrfKmqWR = new CadToEtabsRelayCommand(JKsc6GeFHMG);
		mlMcrI8uUrK = new CadToEtabsRelayCommand(w2Oc6hdEupn);
		gmOcrSSC84C = new CadToEtabsRelayCommand(Hdic6wpNhPi);
		mXQcrypJCuw = new CadToEtabsRelayCommand(Dfjc6Q49o6c);
		bLecrWBaQjV = new CadToEtabsRelayCommand(cs6c66ldAY7);
		WsTcr8UV5wj = new CadToEtabsRelayCommand(g5Mc6rmAQ0D);
		kmocr5rlo3l = new CadToEtabsRelayCommand(Yfxc6X5kq9D);
		bFpcruOEXXY = new CadToEtabsRelayCommand(IRic60GgrNt);
		D4Jcr15hR70 = new CadToEtabsRelayCommand(TcEc62xdAZn);
		E9vcr70qw1B = new CadToEtabsRelayCommand(y8rc6fvuQf0);
		ScannedElements.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			v6Wc6T3RFCX();
		};
		NotifyCollectionChangedEventHandler value = (object? sender, NotifyCollectionChangedEventArgs e) =>
		{
			if (e.NewItems != null)
			{
				foreach (ScannedGridItem newItem in e.NewItems)
				{
					newItem.PropertyChanged += (object? obj, PropertyChangedEventArgs e2) =>
					{
						if (e2.PropertyName == "Name")
						{
							uFic6cYY2xR();
						}
					};
				}
			}
		};
		ScannedGrids.CollectionChanged += value;
	}

	private void KsRc6PMNDHR(object object_1)
	{
		GlobalStatus = "Đang kết nối ETABS...";
		if (Qj2c6EyqyQg.isOcwpRVhsv())
		{
			EtabsStatusText = "\ud83d\udfe2 Đã kết nối ETABS";
			GlobalStatus = "Đã tải dữ liệu Thiết diện. Chọn Tầng để bắt đầu dựng.";
		}
		else
		{
			EtabsStatusText = "\ud83d\udd34 Lỗi kết nối ETABS";
			GlobalStatus = "Không tìm thấy tiến trình ETABS nào đang mở.";
		}
	}

	private void d7yc6RalL2N(object object_1)
	{
		GlobalStatus = "Đang kết nối AutoCAD...";
		if (!Qj2c6EyqyQg.zqpcwd7ax5o())
		{
			CadStatusText = "\ud83d\udd34 Không tìm thấy CAD";
			GlobalStatus = "Vui lòng mở AutoCAD trước.";
		}
		else
		{
			CadStatusText = "\ud83d\udfe2 CAD Ready";
			GlobalStatus = "Đã liên kết AutoCAD. Hãy chọn gốc tọa độ.";
		}
	}

	private void wLOc6JL7tqp(object object_1)
	{
		Qj2c6EyqyQg.qTScQNf5808();
	}

	private void Cokc6DZRuMf(object object_1)
	{
		string string_ = object_1 as string;
		Qj2c6EyqyQg.GUHcQMQUJHr(string_);
	}

	private void BrYc6blVxgF(object object_1)
	{
		string string_ = object_1 as string;
		Qj2c6EyqyQg.VnbcQjTW8na(string_);
	}

	private void q66c6v7E9Kx(object object_1)
	{
		string string_ = object_1 as string;
		Qj2c6EyqyQg.LOycQxIi5ng(string_);
	}

	private void IqFc6Bxr70L(object object_1)
	{
		string string_ = object_1 as string;
		Qj2c6EyqyQg.qoScQmyT3XL(string_);
	}

	private void JKsc6GeFHMG(object object_1)
	{
		Qj2c6EyqyQg.d0kcQn9b7H5();
	}

	private void w2Oc6hdEupn(object object_1)
	{
		Qj2c6EyqyQg.ksJcQsJRY8U();
	}

	private void Hdic6wpNhPi(object object_1)
	{
		Qj2c6EyqyQg.g02cQLdn5vX();
	}

	private void Dfjc6Q49o6c(object object_1)
	{
		Qj2c6EyqyQg.sQ4cQCKmyES();
	}

	private void cs6c66ldAY7(object object_1)
	{
		Qj2c6EyqyQg.vEYcQPgpwr8();
	}

	private void g5Mc6rmAQ0D(object object_1)
	{
		if (string.IsNullOrEmpty(SelectedFloor))
		{
			ScannedElements.Clear();
			GlobalStatus = "Đã dọn dẹp toàn bộ mặt bằng.";
			return;
		}
		List<CadElementItem> list = ScannedElements.Where((CadElementItem cadElementItem_0) => cadElementItem_0.FloorStory == SelectedFloor).ToList();
		foreach (CadElementItem item in list)
		{
			ScannedElements.Remove(item);
		}
		GlobalStatus = $"Đã dọn dẹp mặt bằng tầng {SelectedFloor} ({list.Count} cấu kiện).";
	}

	private void Yfxc6X5kq9D(object object_1)
	{
		Qj2c6EyqyQg.i5vcQJpXPYr(RawSectionInput);
	}

	private void IRic60GgrNt(object object_1)
	{
		Qj2c6EyqyQg.AsCcQD3dTaH(ParsedSections.ToList());
	}

	private void TcEc62xdAZn(object object_1)
	{
		int num = Math.Min(GenBMin, GenBMax);
		int num2 = Math.Max(GenBMin, GenBMax);
		int num3 = ((GenBStep <= 0) ? 1 : GenBStep);
		int num4 = Math.Min(GenHMin, GenHMax);
		int num5 = Math.Max(GenHMin, GenHMax);
		int num6 = ((GenHStep <= 0) ? 1 : GenHStep);
		bool flag = SelectedGenType == "Vách" || SelectedGenType == "Sàn";
		for (int i = num; i <= num2; i += num3)
		{
			if (!flag)
			{
				for (int j = num4; j <= num5; j += num6)
				{
					string n9jGpxby7NX = $"{GenPrefix}{i}x{j}";
					if (!ParsedSections.Any((ParsedSectionItem x) => x.Name == n9jGpxby7NX))
					{
						ParsedSections.Add(new ParsedSectionItem
						{
							Name = n9jGpxby7NX,
							Type = ((!(SelectedGenType == "Cột")) ? SectionDefType.Beam : SectionDefType.Column),
							Dim1 = i,
							Dim2 = j,
							Status = "Chờ xuất..."
						});
					}
				}
			}
			else
			{
				string VNSGpM7NtHN = $"{GenPrefix}{i}";
				if (!ParsedSections.Any((ParsedSectionItem x) => x.Name == VNSGpM7NtHN))
				{
					ParsedSections.Add(new ParsedSectionItem
					{
						Name = VNSGpM7NtHN,
						Type = ((SelectedGenType == "Vách") ? SectionDefType.Wall : SectionDefType.Slab),
						Dim1 = i,
						Status = "Chờ xuất..."
					});
				}
			}
		}
		GlobalStatus = "Đã sinh xong tổ hợp tiết diện " + SelectedGenType + ".";
	}

	private void y8rc6fvuQf0(object object_1)
	{
		ParsedSections.Clear();
		GlobalStatus = "Đã xóa trắng danh sách tiết diện chờ.";
	}

	protected void nkWc6I5D6hp([CallerMemberName] string prop = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
	}

	[CompilerGenerated]
	private bool YTwc6yBMwDt(CadElementItem cadElementItem_0)
	{
		if (cadElementItem_0.Type == CadElementType.Column)
		{
			return cadElementItem_0.FloorStory == SelectedFloor;
		}
		return false;
	}

	[CompilerGenerated]
	private bool zJdc6Sc4M1r(CadElementItem cadElementItem_0)
	{
		if (cadElementItem_0.Type != CadElementType.Beam)
		{
			return false;
		}
		return cadElementItem_0.FloorStory == SelectedFloor;
	}

	[CompilerGenerated]
	private bool qfhc6Wjsf4m(CadElementItem cadElementItem_0)
	{
		if (cadElementItem_0.Type != CadElementType.Wall)
		{
			return false;
		}
		return cadElementItem_0.FloorStory == SelectedFloor;
	}

	[CompilerGenerated]
	private bool C1Ic68g088I(CadElementItem cadElementItem_0)
	{
		if (cadElementItem_0.Type != CadElementType.Slab)
		{
			return false;
		}
		return cadElementItem_0.FloorStory == SelectedFloor;
	}

	[CompilerGenerated]
	private bool gM8c65e1lxD(CadElementItem cadElementItem_0)
	{
		return cadElementItem_0.FloorStory == SelectedFloor;
	}

	[CompilerGenerated]
	private string tByc6uKYRqh(CadElementItem cadElementItem_0)
	{
		return VZfc6ZVqroO(cadElementItem_0.Layer, CadElementType.Beam);
	}

	[CompilerGenerated]
	private string F0Gc61dVm59(CadElementItem cadElementItem_0)
	{
		return VZfc6ZVqroO(cadElementItem_0.Layer, CadElementType.Wall);
	}

	[CompilerGenerated]
	private string jRXc67w5BUv(CadElementItem cadElementItem_0)
	{
		return VZfc6ZVqroO(cadElementItem_0.Layer, CadElementType.Slab);
	}

	[CompilerGenerated]
	private void lDjc6OoOu1k(object? sender, NotifyCollectionChangedEventArgs e)
	{
		v6Wc6T3RFCX();
	}

	[CompilerGenerated]
	private void ombc6qIZWjo(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems == null)
		{
			return;
		}
		foreach (ScannedGridItem newItem in e.NewItems)
		{
			newItem.PropertyChanged += (object? obj, PropertyChangedEventArgs e2) =>
			{
				if (e2.PropertyName == "Name")
				{
					uFic6cYY2xR();
				}
			};
		}
	}

	[CompilerGenerated]
	private void XdDc6getQMg(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Name")
		{
			uFic6cYY2xR();
		}
	}

	[CompilerGenerated]
	private bool S7Zc6aN5Ec2(CadElementItem cadElementItem_0)
	{
		return cadElementItem_0.FloorStory == SelectedFloor;
	}

	internal static bool bGdVV7rneNZCFETn3bwc()
	{
		return p6VF7xrniqWlFiOc1so4 == null;
	}
}

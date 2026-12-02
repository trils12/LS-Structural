using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.MOHINHDaiMong;

public class ModelEtabsFoundationViewModel : ObservableObject
{
	private UIDocument GuomkxDFyi2;

	private Document AHlmkmbOL7F;

	private readonly EtabsFoundationService BVImkjrkBwu;

	private readonly ModelEtabsFoundationHandler pIgmkNHh7Nw;

	private readonly ExternalEvent MICmkcO7TX3;

	[CompilerGenerated]
	private readonly ICommand ux3mkTDoP4n;

	[CompilerGenerated]
	private readonly ICommand WN6mk3w5Daa;

	[CompilerGenerated]
	private readonly ICommand sJNmkZUv2xp;

	[CompilerGenerated]
	private readonly ICommand N2YmkPnv8gU;

	[CompilerGenerated]
	private ICommand fV9mkRj9d1n;

	private bool M7gmkJPdQso;

	private string zjWmkDb3N4o;

	[CompilerGenerated]
	private readonly ObservableCollection<string> hjomkbqgjfS = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> lkvmkvpHUmK = new ObservableCollection<string>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> oivmkBnYlvF = new ObservableCollection<string>();

	private string OyfmkGXLZAD;

	private string BcpmkhRxlHJ;

	private bool OrHmkw0O3yX = true;

	private string CU3mkQdL1G0;

	private string rnXmk6UsCEu;

	private int qqHmkrfUiZE;

	private bool WHxmkX8jgaZ;

	private string GX2mk0sXGfN = "2";

	private string VyNmk2WQAmB = "2";

	private string leEmkfLQcvH = "300";

	private string K2YmkI2dSE7 = "300";

	private string IqMmkyqVGqD = "800";

	private string SUSmkSKyVje = "900";

	private string TFymkWiQUfm = "0";

	private string GGqmk8LQl3h = "500x500";

	private bool IDumk5m675K;

	private int DIOmku0K1Nf;

	private int zBRmk1QHs0M = 1;

	private bool yo6mk7a4Klm = true;

	private bool GXdmkOk4Y99 = true;

	private bool nGBmkqoLQWx = true;

	private bool R5VmkgmP1sM = true;

	private int DfbmkaIlhcL = -1;

	[CompilerGenerated]
	private EventHandler w18mkKgUg5T;

	[CompilerGenerated]
	private List<dynamic> eOhmkENpGgw = new List<object>();

	[CompilerGenerated]
	private List<dynamic> BCHmk4d95yG = new List<object>();

	[CompilerGenerated]
	private List<dynamic> seqmkoSyMLl = new List<object>();

	[CompilerGenerated]
	private List<dynamic> CD1mkkyvTlQ = new List<object>();

	[CompilerGenerated]
	private List<dynamic> w2umkAfyph9 = new List<object>();

	[CompilerGenerated]
	private ObservableCollection<PileCapFootprint> RTEmkFDdtv6 = new ObservableCollection<PileCapFootprint>();

	internal static object yKnJEK6QvTV7SuFTjhN7;

	public ICommand ConnectEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return ux3mkTDoP4n;
		}
	}

	public ICommand LoadEtabsDataCommand
	{
		[CompilerGenerated]
		get
		{
			return WN6mk3w5Daa;
		}
	}

	public ICommand ExportToEtabsCommand
	{
		[CompilerGenerated]
		get
		{
			return sJNmkZUv2xp;
		}
	}

	public ICommand CreateOnCanvasCommand
	{
		[CompilerGenerated]
		get
		{
			return N2YmkPnv8gU;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return fV9mkRj9d1n;
		}
		[CompilerGenerated]
		set
		{
			fV9mkRj9d1n = value;
		}
	}

	public bool IsEtabsConnected
	{
		get
		{
			return M7gmkJPdQso;
		}
		set
		{
			M7gmkJPdQso = value;
			OnPropertyChanged("IsEtabsConnected");
		}
	}

	public string ConnectedEtabsFile
	{
		get
		{
			return zjWmkDb3N4o;
		}
		set
		{
			zjWmkDb3N4o = value;
			OnPropertyChanged("ConnectedEtabsFile");
		}
	}

	public ObservableCollection<string> Stories
	{
		[CompilerGenerated]
		get
		{
			return hjomkbqgjfS;
		}
	}

	public ObservableCollection<string> Materials
	{
		[CompilerGenerated]
		get
		{
			return lkvmkvpHUmK;
		}
	}

	public ObservableCollection<string> PointSpringProperties
	{
		[CompilerGenerated]
		get
		{
			return oivmkBnYlvF;
		}
	}

	public string SelectedMaterial
	{
		get
		{
			return OyfmkGXLZAD;
		}
		set
		{
			OyfmkGXLZAD = value;
			OnPropertyChanged("SelectedMaterial");
		}
	}

	public string SelectedSpringProperty
	{
		get
		{
			return BcpmkhRxlHJ;
		}
		set
		{
			BcpmkhRxlHJ = value;
			OnPropertyChanged("SelectedSpringProperty");
		}
	}

	public bool IsPlacingMode
	{
		get
		{
			return OrHmkw0O3yX;
		}
		set
		{
			OrHmkw0O3yX = value;
			OnPropertyChanged("IsPlacingMode");
		}
	}

	public string SelectedStory
	{
		get
		{
			return CU3mkQdL1G0;
		}
		set
		{
			CU3mkQdL1G0 = value;
			OnPropertyChanged("SelectedStory");
		}
	}

	public string SelectedExportStory
	{
		get
		{
			return rnXmk6UsCEu;
		}
		set
		{
			rnXmk6UsCEu = value;
			OnPropertyChanged("SelectedExportStory");
		}
	}

	public int SelectedLayoutId
	{
		get
		{
			return qqHmkrfUiZE;
		}
		set
		{
			qqHmkrfUiZE = value;
			OnPropertyChanged("SelectedLayoutId");
			IsCustomPileCountVisible = value == 10;
		}
	}

	public bool IsCustomPileCountVisible
	{
		get
		{
			return WHxmkX8jgaZ;
		}
		set
		{
			WHxmkX8jgaZ = value;
			OnPropertyChanged("IsCustomPileCountVisible");
		}
	}

	public string PileCountX
	{
		get
		{
			return GX2mk0sXGfN;
		}
		set
		{
			GX2mk0sXGfN = value;
			OnPropertyChanged("PileCountX");
		}
	}

	public string PileCountY
	{
		get
		{
			return VyNmk2WQAmB;
		}
		set
		{
			VyNmk2WQAmB = value;
			OnPropertyChanged("PileCountY");
		}
	}

	public string PileDiameterStr
	{
		get
		{
			return leEmkfLQcvH;
		}
		set
		{
			leEmkfLQcvH = value;
			OnPropertyChanged("PileDiameterStr");
		}
	}

	public string MarginBStr
	{
		get
		{
			return K2YmkI2dSE7;
		}
		set
		{
			K2YmkI2dSE7 = value;
			OnPropertyChanged("MarginBStr");
		}
	}

	public string FoundationThicknessStr
	{
		get
		{
			return IqMmkyqVGqD;
		}
		set
		{
			IqMmkyqVGqD = value;
			OnPropertyChanged("FoundationThicknessStr");
		}
	}

	public string DistanceAStr
	{
		get
		{
			return SUSmkSKyVje;
		}
		set
		{
			SUSmkSKyVje = value;
			OnPropertyChanged("DistanceAStr");
		}
	}

	public string RotationAngleStr
	{
		get
		{
			return TFymkWiQUfm;
		}
		set
		{
			TFymkWiQUfm = value;
			OnPropertyChanged("RotationAngleStr");
		}
	}

	public string DummyColumnSizeStr
	{
		get
		{
			return GGqmk8LQl3h;
		}
		set
		{
			GGqmk8LQl3h = value;
			OnPropertyChanged("DummyColumnSizeStr");
		}
	}

	public bool IsOffsetMode
	{
		get
		{
			return IDumk5m675K;
		}
		set
		{
			IDumk5m675K = value;
			OnPropertyChanged("IsOffsetMode");
		}
	}

	public int SelectedEdgeIndex
	{
		get
		{
			return DIOmku0K1Nf;
		}
		set
		{
			DIOmku0K1Nf = value;
			OnPropertyChanged("SelectedEdgeIndex");
		}
	}

	public int SelectedPositionIndex
	{
		get
		{
			return zBRmk1QHs0M;
		}
		set
		{
			zBRmk1QHs0M = value;
			OnPropertyChanged("SelectedPositionIndex");
		}
	}

	public bool ShowGrid
	{
		get
		{
			return yo6mk7a4Klm;
		}
		set
		{
			yo6mk7a4Klm = value;
			OnPropertyChanged("ShowGrid");
		}
	}

	public bool ShowColumns
	{
		get
		{
			return GXdmkOk4Y99;
		}
		set
		{
			GXdmkOk4Y99 = value;
			OnPropertyChanged("ShowColumns");
		}
	}

	public bool ShowBeams
	{
		get
		{
			return nGBmkqoLQWx;
		}
		set
		{
			nGBmkqoLQWx = value;
			OnPropertyChanged("ShowBeams");
		}
	}

	public bool ShowSlabs
	{
		get
		{
			return R5VmkgmP1sM;
		}
		set
		{
			R5VmkgmP1sM = value;
			OnPropertyChanged("ShowSlabs");
		}
	}

	public int SelectedFoundationIndex
	{
		get
		{
			return DfbmkaIlhcL;
		}
		set
		{
			DfbmkaIlhcL = value;
			OnPropertyChanged("SelectedFoundationIndex");
		}
	}

	public List<dynamic> GridLinesX
	{
		[CompilerGenerated]
		get
		{
			return eOhmkENpGgw;
		}
		[CompilerGenerated]
		set
		{
			eOhmkENpGgw = value;
		}
	}

	public List<dynamic> GridLinesY
	{
		[CompilerGenerated]
		get
		{
			return BCHmk4d95yG;
		}
		[CompilerGenerated]
		set
		{
			BCHmk4d95yG = value;
		}
	}

	public List<dynamic> Columns
	{
		[CompilerGenerated]
		get
		{
			return seqmkoSyMLl;
		}
		[CompilerGenerated]
		set
		{
			seqmkoSyMLl = value;
		}
	}

	public List<dynamic> Beams
	{
		[CompilerGenerated]
		get
		{
			return CD1mkkyvTlQ;
		}
		[CompilerGenerated]
		set
		{
			CD1mkkyvTlQ = value;
		}
	}

	public List<dynamic> Slabs
	{
		[CompilerGenerated]
		get
		{
			return w2umkAfyph9;
		}
		[CompilerGenerated]
		set
		{
			w2umkAfyph9 = value;
		}
	}

	public ObservableCollection<PileCapFootprint> TempFoundations
	{
		[CompilerGenerated]
		get
		{
			return RTEmkFDdtv6;
		}
		[CompilerGenerated]
		set
		{
			RTEmkFDdtv6 = value;
		}
	}

	public event EventHandler OnEtabsDataLoaded
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = w18mkKgUg5T;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref w18mkKgUg5T, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = w18mkKgUg5T;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref w18mkKgUg5T, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public ModelEtabsFoundationViewModel(UIDocument uidocument_1)
	{
		GuomkxDFyi2 = uidocument_1;
		AHlmkmbOL7F = uidocument_1.Document;
		BVImkjrkBwu = new EtabsFoundationService();
		pIgmkNHh7Nw = new ModelEtabsFoundationHandler(this);
		MICmkcO7TX3 = ExternalEvent.Create(pIgmkNHh7Nw);
		ux3mkTDoP4n = new RelayCommand(or1mkiXShVb);
		WN6mk3w5Daa = new RelayCommand(pNwmkefoQKf);
		sJNmkZUv2xp = new RelayCommand(mGdmkMbfbBw);
		N2YmkPnv8gU = new RelayCommand(qxtmklxV0mM);
		CloseCommand = new RelayCommand(TNmmk9xlBjD);
	}

	private void or1mkiXShVb(object object_2)
	{
		try
		{
			if (!BVImkjrkBwu.Connect())
			{
				return;
			}
			ConnectedEtabsFile = BVImkjrkBwu.xEpmocbdoaa();
			List<string> list = BVImkjrkBwu.A5KmoTWLgpj();
			Stories.Clear();
			foreach (string item in list)
			{
				Stories.Add(item);
			}
			if (Stories.Count > 0)
			{
				SelectedStory = Stories[0];
				SelectedExportStory = Stories[0];
			}
			List<string> list2 = BVImkjrkBwu.YQBmoP4tNga();
			Materials.Clear();
			foreach (string item2 in list2)
			{
				Materials.Add(item2);
			}
			if (Materials.Count > 0)
			{
				SelectedMaterial = Materials[0];
			}
			List<string> list3 = BVImkjrkBwu.WqxmoRFVuJd();
			PointSpringProperties.Clear();
			foreach (string item3 in list3)
			{
				PointSpringProperties.Add(item3);
			}
			if (PointSpringProperties.Count > 0)
			{
				SelectedSpringProperty = PointSpringProperties[0];
			}
			IsEtabsConnected = true;
			MessageBox.Show("Ket noi ETABS thanh cong!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi ket noi ETABS: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void pNwmkefoQKf(object object_2)
	{
		if (IsEtabsConnected && !string.IsNullOrEmpty(SelectedStory))
		{
			try
			{
				BVImkjrkBwu.s8nmoZDhcjQ(SelectedStory, out List<object> gridX, out List<object> gridY, out List<object> columns, out List<object> beams, out List<object> slabs);
				GridLinesX = gridX;
				GridLinesY = gridY;
				Columns = columns;
				Beams = beams;
				Slabs = slabs;
				TempFoundations.Clear();
				w18mkKgUg5T?.Invoke(this, EventArgs.Empty);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi tải dữ liệu ETABS: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	private void qxtmklxV0mM(object object_2)
	{
		IsPlacingMode = !IsPlacingMode;
	}

	private void mGdmkMbfbBw(object object_2)
	{
		if (!IsEtabsConnected || TempFoundations.Count == 0)
		{
			MessageBox.Show("Chưa có dữ liệu nền móng để xuất, hoặc ETABS chưa kết nối.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		try
		{
			if (!double.TryParse(FoundationThicknessStr, out var result))
			{
				result = 800.0;
			}
			string string_ = SelectedMaterial ?? "4000Psi";
			string string_2 = SelectedSpringProperty ?? "";
			string string_3 = SelectedExportStory ?? SelectedStory;
			int value = BVImkjrkBwu.lpkmoDJ6Us9(string_3, TempFoundations.ToList(), result, string_, string_2);
			MessageBox.Show($"Da xuat {value} dai mong vao ETABS thanh cong!", "Thanh cong", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi xuat ETABS: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void TNmmk9xlBjD(object object_2)
	{
	}

	internal static bool gbwN0U6QB3kj2sjfggQd()
	{
		return yKnJEK6QvTV7SuFTjhN7 == null;
	}
}

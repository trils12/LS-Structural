using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Management.Lookup;

public class StructuralLookupViewModel : INotifyPropertyChanged
{
	private double WE4LRdluoC2 = 220.0;

	private double ojFLRpIpOFs = 25.0;

	private int GpyLRt7P90W = 8;

	private string hdoLRzZJKsW = "Lop duoi";

	private int goXLJVjLlbt = 2;

	private int PUlLJn7s6oX = 18;

	private int N7hLJsX8hO0;

	private int zH6LJHi1ool = 18;

	private double UpeLJUfoscW;

	private double MGvLJLV9uHu;

	private double cwOLJC9G2lU;

	private string GnSLJirntLn;

	private bool HJ4LJeyfX14;

	[CompilerGenerated]
	private readonly List<int> evpLJl79gAK;

	[CompilerGenerated]
	private readonly List<int> KWALJMZ7tjE;

	[CompilerGenerated]
	private readonly List<string> zyTLJ9tJLCL;

	private int WiELJxUEymL = 10;

	private int revLJmkkgwY = 150;

	private double eW4LJjKgYhG;

	private double ky1LJNj7Uxx;

	private double A3iLJc1JODi = 400.0;

	private ObservableCollection<RebarSpacingOption> sVvLJTMuVAT = new ObservableCollection<RebarSpacingOption>();

	[CompilerGenerated]
	private readonly List<int> otMLJ3clxaO;

	[CompilerGenerated]
	private readonly List<int> aDTLJZcnfME;

	private ConcreteGradeData OSMLJPExMAN;

	[CompilerGenerated]
	private readonly ObservableCollection<ConcreteGradeData> ePmLJRiDjyo;

	private RebarGradeData l2bLJJFsBAe;

	private string f7mLJDMnDx8;

	private string cfxLJbhG9Jc = "";

	private SteelProfileData dMmLJvRMBL6;

	private ObservableCollection<SteelProfileData> PaFLJB381YK = new ObservableCollection<SteelProfileData>();

	[CompilerGenerated]
	private readonly ObservableCollection<RebarGradeData> FncLJGrfR6D;

	[CompilerGenerated]
	private readonly List<string> YtKLJhgnhfa;

	private ConcreteGradeConversion shpLJwiLghY;

	[CompilerGenerated]
	private readonly ObservableCollection<ConcreteGradeConversion> g8GLJQ3p4JZ;

	[CompilerGenerated]
	private readonly ICommand MoELJ6VEavx;

	private static object jigWgqwy2br2nJadetQe;

	public List<int> DiameterOptions
	{
		[CompilerGenerated]
		get
		{
			return evpLJl79gAK;
		}
	}

	public List<int> StirrupOptions
	{
		[CompilerGenerated]
		get
		{
			return KWALJMZ7tjE;
		}
	}

	public List<string> LayerOptions
	{
		[CompilerGenerated]
		get
		{
			return zyTLJ9tJLCL;
		}
	}

	public double BeamWidth
	{
		get
		{
			return WE4LRdluoC2;
		}
		set
		{
			WE4LRdluoC2 = value;
			OnPropertyChanged("BeamWidth");
			LhlLR4DKEMs();
		}
	}

	public double ConcreteCover
	{
		get
		{
			return ojFLRpIpOFs;
		}
		set
		{
			ojFLRpIpOFs = value;
			OnPropertyChanged("ConcreteCover");
			LhlLR4DKEMs();
		}
	}

	public int SelectedStirrup
	{
		get
		{
			return GpyLRt7P90W;
		}
		set
		{
			GpyLRt7P90W = value;
			OnPropertyChanged("SelectedStirrup");
			LhlLR4DKEMs();
		}
	}

	public string SelectedLayer
	{
		get
		{
			return hdoLRzZJKsW;
		}
		set
		{
			hdoLRzZJKsW = value;
			OnPropertyChanged("SelectedLayer");
			LhlLR4DKEMs();
		}
	}

	public int Row1Count
	{
		get
		{
			return goXLJVjLlbt;
		}
		set
		{
			goXLJVjLlbt = value;
			OnPropertyChanged("Row1Count");
			LhlLR4DKEMs();
		}
	}

	public int Row1Diameter
	{
		get
		{
			return PUlLJn7s6oX;
		}
		set
		{
			PUlLJn7s6oX = value;
			OnPropertyChanged("Row1Diameter");
			LhlLR4DKEMs();
		}
	}

	public int Row2Count
	{
		get
		{
			return N7hLJsX8hO0;
		}
		set
		{
			N7hLJsX8hO0 = value;
			OnPropertyChanged("Row2Count");
			LhlLR4DKEMs();
		}
	}

	public int Row2Diameter
	{
		get
		{
			return zH6LJHi1ool;
		}
		set
		{
			zH6LJHi1ool = value;
			OnPropertyChanged("Row2Diameter");
			LhlLR4DKEMs();
		}
	}

	public double TotalAs
	{
		get
		{
			return UpeLJUfoscW;
		}
		private set
		{
			UpeLJUfoscW = value;
			OnPropertyChanged("TotalAs");
		}
	}

	public double MinBeamWidth
	{
		get
		{
			return MGvLJLV9uHu;
		}
		private set
		{
			MGvLJLV9uHu = value;
			OnPropertyChanged("MinBeamWidth");
		}
	}

	public double ClearSpacing
	{
		get
		{
			return cwOLJC9G2lU;
		}
		private set
		{
			cwOLJC9G2lU = value;
			OnPropertyChanged("ClearSpacing");
		}
	}

	public string StatusText
	{
		get
		{
			return GnSLJirntLn;
		}
		private set
		{
			GnSLJirntLn = value;
			OnPropertyChanged("StatusText");
		}
	}

	public bool IsPass
	{
		get
		{
			return HJ4LJeyfX14;
		}
		private set
		{
			HJ4LJeyfX14 = value;
			OnPropertyChanged("IsPass");
		}
	}

	public List<int> SlabDiameterOptions
	{
		[CompilerGenerated]
		get
		{
			return otMLJ3clxaO;
		}
	}

	public List<int> SlabSpacingOptions
	{
		[CompilerGenerated]
		get
		{
			return aDTLJZcnfME;
		}
	}

	public int SlabDiameter
	{
		get
		{
			return WiELJxUEymL;
		}
		set
		{
			WiELJxUEymL = value;
			OnPropertyChanged("SlabDiameter");
			VKsLRoUUkYJ();
		}
	}

	public int SlabSpacing
	{
		get
		{
			return revLJmkkgwY;
		}
		set
		{
			revLJmkkgwY = value;
			OnPropertyChanged("SlabSpacing");
			VKsLRoUUkYJ();
		}
	}

	public double SlabArea
	{
		get
		{
			return eW4LJjKgYhG;
		}
		private set
		{
			eW4LJjKgYhG = value;
			OnPropertyChanged("SlabArea");
		}
	}

	public double SlabWeight
	{
		get
		{
			return ky1LJNj7Uxx;
		}
		private set
		{
			ky1LJNj7Uxx = value;
			OnPropertyChanged("SlabWeight");
		}
	}

	public double RequiredSlabArea
	{
		get
		{
			return A3iLJc1JODi;
		}
		set
		{
			A3iLJc1JODi = value;
			OnPropertyChanged("RequiredSlabArea");
			x13LRkahEe9();
		}
	}

	public ObservableCollection<RebarSpacingOption> SuggestedArrangements
	{
		get
		{
			return sVvLJTMuVAT;
		}
		set
		{
			sVvLJTMuVAT = value;
			OnPropertyChanged("SuggestedArrangements");
		}
	}

	public ObservableCollection<ConcreteGradeData> ConcreteGrades
	{
		[CompilerGenerated]
		get
		{
			return ePmLJRiDjyo;
		}
	}

	public ConcreteGradeData SelectedConcrete
	{
		get
		{
			return OSMLJPExMAN;
		}
		set
		{
			OSMLJPExMAN = value;
			OnPropertyChanged("SelectedConcrete");
		}
	}

	public ObservableCollection<RebarGradeData> RebarGrades
	{
		[CompilerGenerated]
		get
		{
			return FncLJGrfR6D;
		}
	}

	public List<string> ProfileTypeOptions
	{
		[CompilerGenerated]
		get
		{
			return YtKLJhgnhfa;
		}
	}

	public RebarGradeData SelectedRebar
	{
		get
		{
			return l2bLJJFsBAe;
		}
		set
		{
			l2bLJJFsBAe = value;
			OnPropertyChanged("SelectedRebar");
		}
	}

	public string SelectedProfileType
	{
		get
		{
			return f7mLJDMnDx8;
		}
		set
		{
			f7mLJDMnDx8 = value;
			OnPropertyChanged("SelectedProfileType");
			mY3LRApesGx();
		}
	}

	public string ProfileSearchQuery
	{
		get
		{
			return cfxLJbhG9Jc;
		}
		set
		{
			cfxLJbhG9Jc = value;
			OnPropertyChanged("ProfileSearchQuery");
			mY3LRApesGx();
		}
	}

	public SteelProfileData SelectedProfile
	{
		get
		{
			return dMmLJvRMBL6;
		}
		set
		{
			dMmLJvRMBL6 = value;
			OnPropertyChanged("SelectedProfile");
		}
	}

	public ObservableCollection<SteelProfileData> FilteredProfiles
	{
		get
		{
			return PaFLJB381YK;
		}
		set
		{
			PaFLJB381YK = value;
			OnPropertyChanged("FilteredProfiles");
		}
	}

	public ObservableCollection<ConcreteGradeConversion> EtabsConversions
	{
		[CompilerGenerated]
		get
		{
			return g8GLJQ3p4JZ;
		}
	}

	public ConcreteGradeConversion SelectedConversion
	{
		get
		{
			return shpLJwiLghY;
		}
		set
		{
			shpLJwiLghY = value;
			OnPropertyChanged("SelectedConversion");
		}
	}

	public ICommand CopyCommand
	{
		[CompilerGenerated]
		get
		{
			return MoELJ6VEavx;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public StructuralLookupViewModel()
	{
		ePmLJRiDjyo = new ObservableCollection<ConcreteGradeData>(MaterialGradeTables.ConcreteGrades);
		SelectedConcrete = ConcreteGrades.FirstOrDefault((ConcreteGradeData c) => c.Grade == "B25");
		FncLJGrfR6D = new ObservableCollection<RebarGradeData>(MaterialGradeTables.RebarGrades);
		SelectedRebar = RebarGrades.FirstOrDefault((RebarGradeData r) => r.Grade == "CB400-V");
		g8GLJQ3p4JZ = new ObservableCollection<ConcreteGradeConversion>(MaterialGradeTables.Conversions);
		SelectedConversion = EtabsConversions.FirstOrDefault((ConcreteGradeConversion c) => c.TcvnGrade == "B25");
		evpLJl79gAK = SectionLookupTables.Rebars.Select((RebarInfo r) => r.Diameter).ToList();
		KWALJMZ7tjE = new List<int> { 6, 8, 10, 12 };
		zyTLJ9tJLCL = new List<string> { "Lop duoi", "Lop tren" };
		otMLJ3clxaO = new List<int> { 6, 8, 10, 12, 14, 16 };
		aDTLJZcnfME = new List<int>
		{
			100, 110, 120, 130, 140, 150, 160, 170, 180, 190,
			200, 220, 250, 300
		};
		YtKLJhgnhfa = new List<string> { "Tat ca", "Thep I", "Thep H", "Thep U", "Thep L" };
		SelectedProfileType = "Tat ca";
		mY3LRApesGx();
		LhlLR4DKEMs();
		VKsLRoUUkYJ();
		x13LRkahEe9();
		MoELJ6VEavx = new RelayCommand(RTlLRF9nFeG);
	}

	private void LhlLR4DKEMs()
	{
		double num = (double)Row1Count * (Math.PI * (double)Row1Diameter * (double)Row1Diameter / 4.0);
		double num2 = (double)Row2Count * (Math.PI * (double)Row2Diameter * (double)Row2Diameter / 4.0);
		TotalAs = Math.Round(num + num2, 1);
		if (Row1Count + Row2Count > 0)
		{
			int num3 = Math.Max(Row1Diameter, (Row2Count > 0) ? Row2Diameter : 0);
			double num4 = ((SelectedLayer == "Lop duoi") ? Math.Max(25.0, num3) : Math.Max(30.0, num3));
			int row1Count = Row1Count;
			if (row1Count > 1)
			{
				MinBeamWidth = Math.Round(2.0 * (ConcreteCover + (double)SelectedStirrup) + (double)(row1Count * Row1Diameter) + (double)(row1Count - 1) * num4, 1);
				ClearSpacing = Math.Round((BeamWidth - 2.0 * (ConcreteCover + (double)SelectedStirrup) - (double)(row1Count * Row1Diameter)) / (double)(row1Count - 1), 1);
				if (ClearSpacing < num4)
				{
					StatusText = $"FAIL: Khoang ho thuc te {ClearSpacing}mm < khoang ho yeu cau {num4}mm. Can be rong dam toi thieu {MinBeamWidth}mm.";
					IsPass = false;
				}
				else
				{
					StatusText = $"PASS: Khoang ho thuc te {ClearSpacing}mm >= khoang ho yeu cau {num4}mm.";
					IsPass = true;
				}
			}
			else
			{
				MinBeamWidth = Math.Round(2.0 * (ConcreteCover + (double)SelectedStirrup) + (double)num3, 1);
				ClearSpacing = BeamWidth - 2.0 * (ConcreteCover + (double)SelectedStirrup) - (double)num3;
				StatusText = "PASS: Chi co 1 thanh trong hang.";
				IsPass = true;
			}
		}
		else
		{
			MinBeamWidth = 0.0;
			ClearSpacing = 0.0;
			StatusText = "Chua chon thep doc";
			IsPass = false;
		}
	}

	private void VKsLRoUUkYJ()
	{
		double num = Math.PI * (double)SlabDiameter * (double)SlabDiameter / 4.0;
		SlabArea = Math.Round(1000.0 / (double)SlabSpacing * num, 1);
		RebarInfo rebarInfo = SectionLookupTables.Rebars.FirstOrDefault((RebarInfo rebarInfo_0) => rebarInfo_0.Diameter == SlabDiameter);
		if (rebarInfo == null)
		{
			SlabWeight = 0.0;
		}
		else
		{
			SlabWeight = Math.Round(1000.0 / (double)SlabSpacing * rebarInfo.Weight, 2);
		}
	}

	private void x13LRkahEe9()
	{
		List<RebarSpacingOption> list = new List<RebarSpacingOption>();
		if (RequiredSlabArea > 0.0)
		{
			foreach (int d in SlabDiameterOptions)
			{
				RebarInfo rebarInfo = SectionLookupTables.Rebars.FirstOrDefault((RebarInfo r) => r.Diameter == d);
				if (rebarInfo == null)
				{
					continue;
				}
				double num = Math.PI * (double)d * (double)d / 4.0;
				foreach (int slabSpacingOption in SlabSpacingOptions)
				{
					double num2 = 1000.0 / (double)slabSpacingOption * num;
					if (num2 >= RequiredSlabArea && num2 <= 1.5 * RequiredSlabArea)
					{
						double num3 = num2 - RequiredSlabArea;
						double value = num3 / RequiredSlabArea * 100.0;
						double value2 = 1000.0 / (double)slabSpacingOption * rebarInfo.Weight;
						list.Add(new RebarSpacingOption
						{
							Diameter = d,
							Spacing = slabSpacingOption,
							Area = Math.Round(num2, 1),
							Weight = Math.Round(value2, 2),
							ExcessArea = Math.Round(num3, 1),
							ExcessPercent = Math.Round(value, 1)
						});
					}
				}
			}
			List<RebarSpacingOption> list2 = list.OrderBy((RebarSpacingOption r) => r.ExcessArea).ToList();
			SuggestedArrangements = new ObservableCollection<RebarSpacingOption>(list2);
		}
		else
		{
			SuggestedArrangements = new ObservableCollection<RebarSpacingOption>();
		}
	}

	private void mY3LRApesGx()
	{
		IEnumerable<SteelProfileData> source = SectionLookupTables.Profiles.AsEnumerable();
		if (!(SelectedProfileType == "Thep I"))
		{
			if (!(SelectedProfileType == "Thep H"))
			{
				if (SelectedProfileType == "Thep U")
				{
					source = source.Where((SteelProfileData p) => p.Type == "U");
				}
				else if (SelectedProfileType == "Thep L")
				{
					source = source.Where((SteelProfileData p) => p.Type == "L");
				}
			}
			else
			{
				source = source.Where((SteelProfileData p) => p.Type == "H");
			}
		}
		else
		{
			source = source.Where((SteelProfileData p) => p.Type == "I");
		}
		if (!string.IsNullOrWhiteSpace(ProfileSearchQuery))
		{
			string bsMPDeY9bQ5 = ProfileSearchQuery.ToLower().Trim();
			source = source.Where((SteelProfileData p) => p.Name.ToLower().Contains(bsMPDeY9bQ5));
		}
		List<SteelProfileData> list = source.ToList();
		FilteredProfiles = new ObservableCollection<SteelProfileData>(list);
		if (list.Count > 0)
		{
			SelectedProfile = list[0];
		}
		else
		{
			SelectedProfile = null;
		}
	}

	private void RTlLRF9nFeG(object object_1)
	{
		if (object_1 is string text && !string.IsNullOrEmpty(text))
		{
			try
			{
				Clipboard.SetText(text);
				MessageBox.Show("Da copy gia tri: \"" + text + "\" vao Clipboard!", "Tra Cuu Ket Cau", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Khong the copy vao Clipboard: " + ex.Message, "Loi Copy", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
		}
	}

	[CompilerGenerated]
	private bool It8LRYbi55i(RebarInfo rebarInfo_0)
	{
		return rebarInfo_0.Diameter == SlabDiameter;
	}

	internal static bool wTXrvQwyfEjSDsT3kyX6()
	{
		return jigWgqwy2br2nJadetQe == null;
	}
}

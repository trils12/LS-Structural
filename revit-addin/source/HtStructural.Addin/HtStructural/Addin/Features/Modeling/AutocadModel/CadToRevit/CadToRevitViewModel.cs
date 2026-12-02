using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToRevit;

public class CadToRevitViewModel : INotifyPropertyChanged
{
	private UIApplication HxbcwLJbSno;

	private Document XrwcwCrPXnV;

	[CompilerGenerated]
	private ObservableCollection<Level> jCQcwiily67 = new ObservableCollection<Level>();

	[CompilerGenerated]
	private ObservableCollection<FamilySymbol> tO1cwew0TGZ = new ObservableCollection<FamilySymbol>();

	[CompilerGenerated]
	private ObservableCollection<FamilySymbol> ubacwlWe4di = new ObservableCollection<FamilySymbol>();

	[CompilerGenerated]
	private ObservableCollection<FamilySymbol> btfcwMi9E1N = new ObservableCollection<FamilySymbol>();

	[CompilerGenerated]
	private ObservableCollection<WallType> Gxmcw9cnUQG = new ObservableCollection<WallType>();

	[CompilerGenerated]
	private ObservableCollection<FloorType> ml7cwx8sCmn = new ObservableCollection<FloorType>();

	private Level tq1cwmlDWLQ;

	private Level raQcwjbpoUc;

	private FamilySymbol iE7cwNFSFmI;

	private FamilySymbol bUecwcgtECr;

	private FamilySymbol X4wcwTDCyi4;

	private WallType fDFcw35K8MC;

	private FloorType b74cwZgSLiR;

	private string icScwPopgJn = "Center";

	[CompilerGenerated]
	private readonly ObservableCollection<string> YQHcwRNdrwf = new ObservableCollection<string> { "Left", "Center", "Right" };

	private double N0KcwJ4pbb7 = 25.0;

	private bool AZwcwDKxBAT = true;

	private double u9NcwbKXxep = 250.0;

	private ColumnTraceMode QWAcwvKhs6L;

	private FloorTraceMode PfhcwBMrgrc;

	[CompilerGenerated]
	private readonly List<DisplayValueOption<ColumnTraceMode>> zKccwGXfWTJ = new List<DisplayValueOption<ColumnTraceMode>>
	{
		new DisplayValueOption<ColumnTraceMode>
		{
			Display = "Pick mép 2 điểm góc chéo",
			Value = ColumnTraceMode.PickCorners
		},
		new DisplayValueOption<ColumnTraceMode>
		{
			Display = "Chọn Block",
			Value = ColumnTraceMode.PickBlock
		},
		new DisplayValueOption<ColumnTraceMode>
		{
			Display = "Chọn Hatch cột",
			Value = ColumnTraceMode.PickHatch
		},
		new DisplayValueOption<ColumnTraceMode>
		{
			Display = "Chọn biên dạng kín",
			Value = ColumnTraceMode.PickPolyline
		}
	};

	[CompilerGenerated]
	private readonly List<DisplayValueOption<FloorTraceMode>> Q3Wcwh3ulBI = new List<DisplayValueOption<FloorTraceMode>>
	{
		new DisplayValueOption<FloorTraceMode>
		{
			Display = "Pick thủ công từng điểm đa giác",
			Value = FloorTraceMode.PickPolygonPoints
		},
		new DisplayValueOption<FloorTraceMode>
		{
			Display = "Pick mép 2 điểm góc chéo (Box)",
			Value = FloorTraceMode.PickBoxCorners
		},
		new DisplayValueOption<FloorTraceMode>
		{
			Display = "Pick 1 Polyline biên khép kín",
			Value = FloorTraceMode.PickClosedPolyline
		}
	};

	private string twScww8bL5l = "200x400";

	private string JhocwQaTQSa = "X: 0.0, Y: 0.0 (mm)";

	private string Lyjcw641SiO = "X: 0.0, Y: 0.0 (feet)";

	[CompilerGenerated]
	private double[] C7ucwrWs9Nl = new double[3];

	[CompilerGenerated]
	private double[] bsacwXsCutA = new double[3];

	private static object mvEhHNrVf2ZBIxoJfwVN;

	public ObservableCollection<Level> Levels
	{
		[CompilerGenerated]
		get
		{
			return jCQcwiily67;
		}
		[CompilerGenerated]
		set
		{
			jCQcwiily67 = value;
		}
	}

	public ObservableCollection<FamilySymbol> ColumnTypes
	{
		[CompilerGenerated]
		get
		{
			return tO1cwew0TGZ;
		}
		[CompilerGenerated]
		set
		{
			tO1cwew0TGZ = value;
		}
	}

	public ObservableCollection<FamilySymbol> PileTypes
	{
		[CompilerGenerated]
		get
		{
			return ubacwlWe4di;
		}
		[CompilerGenerated]
		set
		{
			ubacwlWe4di = value;
		}
	}

	public ObservableCollection<FamilySymbol> BeamTypes
	{
		[CompilerGenerated]
		get
		{
			return btfcwMi9E1N;
		}
		[CompilerGenerated]
		set
		{
			btfcwMi9E1N = value;
		}
	}

	public ObservableCollection<WallType> WallTypes
	{
		[CompilerGenerated]
		get
		{
			return Gxmcw9cnUQG;
		}
		[CompilerGenerated]
		set
		{
			Gxmcw9cnUQG = value;
		}
	}

	public ObservableCollection<FloorType> FloorTypes
	{
		[CompilerGenerated]
		get
		{
			return ml7cwx8sCmn;
		}
		[CompilerGenerated]
		set
		{
			ml7cwx8sCmn = value;
		}
	}

	public Level SelectedBaseLevel
	{
		get
		{
			return tq1cwmlDWLQ;
		}
		set
		{
			tq1cwmlDWLQ = value;
			OnPropertyChanged("SelectedBaseLevel");
		}
	}

	public Level SelectedTopLevel
	{
		get
		{
			return raQcwjbpoUc;
		}
		set
		{
			raQcwjbpoUc = value;
			OnPropertyChanged("SelectedTopLevel");
		}
	}

	public FamilySymbol SelectedColumnType
	{
		get
		{
			return iE7cwNFSFmI;
		}
		set
		{
			iE7cwNFSFmI = value;
			OnPropertyChanged("SelectedColumnType");
		}
	}

	public FamilySymbol SelectedPileType
	{
		get
		{
			return bUecwcgtECr;
		}
		set
		{
			bUecwcgtECr = value;
			OnPropertyChanged("SelectedPileType");
		}
	}

	public FamilySymbol SelectedBeamType
	{
		get
		{
			return X4wcwTDCyi4;
		}
		set
		{
			X4wcwTDCyi4 = value;
			OnPropertyChanged("SelectedBeamType");
		}
	}

	public WallType SelectedWallType
	{
		get
		{
			return fDFcw35K8MC;
		}
		set
		{
			fDFcw35K8MC = value;
			OnPropertyChanged("SelectedWallType");
		}
	}

	public FloorType SelectedFloorType
	{
		get
		{
			return b74cwZgSLiR;
		}
		set
		{
			b74cwZgSLiR = value;
			OnPropertyChanged("SelectedFloorType");
		}
	}

	public string Justification
	{
		get
		{
			return icScwPopgJn;
		}
		set
		{
			icScwPopgJn = value;
			OnPropertyChanged("Justification");
		}
	}

	public ObservableCollection<string> Justifications
	{
		[CompilerGenerated]
		get
		{
			return YQHcwRNdrwf;
		}
	}

	public double FeedbackLineWidth
	{
		get
		{
			return N0KcwJ4pbb7;
		}
		set
		{
			N0KcwJ4pbb7 = value;
			OnPropertyChanged("FeedbackLineWidth");
		}
	}

	public bool EnableAutoTagging
	{
		get
		{
			return AZwcwDKxBAT;
		}
		set
		{
			AZwcwDKxBAT = value;
			OnPropertyChanged("EnableAutoTagging");
		}
	}

	public double TagTextHeight
	{
		get
		{
			return u9NcwbKXxep;
		}
		set
		{
			u9NcwbKXxep = value;
			OnPropertyChanged("TagTextHeight");
		}
	}

	public ColumnTraceMode ColumnMode
	{
		get
		{
			return QWAcwvKhs6L;
		}
		set
		{
			QWAcwvKhs6L = value;
			OnPropertyChanged("ColumnMode");
		}
	}

	public FloorTraceMode FloorMode
	{
		get
		{
			return PfhcwBMrgrc;
		}
		set
		{
			PfhcwBMrgrc = value;
			OnPropertyChanged("FloorMode");
		}
	}

	public List<DisplayValueOption<ColumnTraceMode>> ColumnTraceModes
	{
		[CompilerGenerated]
		get
		{
			return zKccwGXfWTJ;
		}
	}

	public List<DisplayValueOption<FloorTraceMode>> FloorTraceModes
	{
		[CompilerGenerated]
		get
		{
			return Q3Wcwh3ulBI;
		}
	}

	public string NewBeamSize
	{
		get
		{
			return twScww8bL5l;
		}
		set
		{
			twScww8bL5l = value;
			OnPropertyChanged("NewBeamSize");
		}
	}

	public string CadBasePointStr
	{
		get
		{
			return JhocwQaTQSa;
		}
		set
		{
			JhocwQaTQSa = value;
			OnPropertyChanged("CadBasePointStr");
		}
	}

	public string RevitBasePointStr
	{
		get
		{
			return Lyjcw641SiO;
		}
		set
		{
			Lyjcw641SiO = value;
			OnPropertyChanged("RevitBasePointStr");
		}
	}

	public double[] CadBasePointValue
	{
		[CompilerGenerated]
		get
		{
			return C7ucwrWs9Nl;
		}
		[CompilerGenerated]
		set
		{
			C7ucwrWs9Nl = value;
		}
	}

	public double[] RevitBasePointValue
	{
		[CompilerGenerated]
		get
		{
			return bsacwXsCutA;
		}
		[CompilerGenerated]
		set
		{
			bsacwXsCutA = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public CadToRevitViewModel(UIApplication uiapplication_1)
	{
		HxbcwLJbSno = uiapplication_1;
		XrwcwCrPXnV = uiapplication_1.ActiveUIDocument.Document;
		slbcwHWc444();
	}

	private void slbcwHWc444()
	{
		List<Level> list = (from Level l in new FilteredElementCollector(XrwcwCrPXnV).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		foreach (Level item in list)
		{
			Levels.Add(item);
		}
		if (list.Count > 0)
		{
			SelectedBaseLevel = list[0];
			SelectedTopLevel = ((list.Count > 1) ? list[1] : list[0]);
		}
		List<FamilySymbol> list2 = (from FamilySymbol x in new FilteredElementCollector(XrwcwCrPXnV).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsElementType()
			orderby x.Name
			select x).ToList();
		foreach (FamilySymbol item2 in list2)
		{
			ColumnTypes.Add(item2);
		}
		if (list2.Count > 0)
		{
			SelectedColumnType = list2[0];
		}
		List<FamilySymbol> list3 = (from x in new FilteredElementCollector(XrwcwCrPXnV).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsElementType().OfType<FamilySymbol>()
			orderby x.Name
			select x).ToList();
		foreach (FamilySymbol item3 in list3)
		{
			PileTypes.Add(item3);
		}
		if (list3.Count > 0)
		{
			SelectedPileType = list3[0];
		}
		sLjcwUBrmga();
		List<WallType> list4 = (from WallType x in new FilteredElementCollector(XrwcwCrPXnV).OfClass(typeof(WallType))
			orderby x.Name
			select x).ToList();
		foreach (WallType item4 in list4)
		{
			WallTypes.Add(item4);
		}
		if (list4.Count > 0)
		{
			SelectedWallType = list4[0];
		}
		List<FloorType> list5 = (from FloorType x in new FilteredElementCollector(XrwcwCrPXnV).OfClass(typeof(FloorType))
			orderby x.Name
			select x).ToList();
		foreach (FloorType item5 in list5)
		{
			FloorTypes.Add(item5);
		}
		if (list5.Count > 0)
		{
			SelectedFloorType = list5[0];
		}
	}

	public void sLjcwUBrmga(string string_3 = null)
	{
		List<FamilySymbol> list = (from FamilySymbol x in new FilteredElementCollector(XrwcwCrPXnV).OfCategory(BuiltInCategory.OST_StructuralFraming).WhereElementIsElementType()
			orderby x.Name
			select x).ToList();
		BeamTypes.Clear();
		foreach (FamilySymbol item in list)
		{
			BeamTypes.Add(item);
		}
		if (!string.IsNullOrEmpty(string_3))
		{
			FamilySymbol familySymbol = BeamTypes.FirstOrDefault((FamilySymbol x) => x.Name == string_3);
			if (familySymbol == null)
			{
				if (BeamTypes.Count > 0)
				{
					SelectedBeamType = BeamTypes[0];
				}
			}
			else
			{
				SelectedBeamType = familySymbol;
			}
		}
		else if (BeamTypes.Count > 0)
		{
			SelectedBeamType = BeamTypes[0];
		}
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool FLGh15rVIJpRijYs3n8c()
	{
		return mvEhHNrVf2ZBIxoJfwVN == null;
	}
}

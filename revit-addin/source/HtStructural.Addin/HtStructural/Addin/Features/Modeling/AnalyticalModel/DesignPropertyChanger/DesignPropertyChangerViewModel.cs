using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using CSiAPIv1;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.DesignPropertyChanger;

using Parameter = Autodesk.Revit.DB.Parameter;

public class DesignPropertyChangerViewModel : INotifyPropertyChanged
{
	private readonly UIDocument Xagm9PAYdQj;

	private readonly Document KJZm9RgknyX;

	private List<Element> UlCm9J8cRcX;

	[CompilerGenerated]
	private int SfEm9Dbifip;

	[CompilerGenerated]
	private int pmvm9br0jXp;

	[CompilerGenerated]
	private int NQ4m9vC9aIm;

	[CompilerGenerated]
	private int Cg9m9Bi5F7j;

	[CompilerGenerated]
	private List<DesignPropertyElementItem> IiPm9G35nPc = new List<DesignPropertyElementItem>();

	private List<DesignPropertyElementItem> rdhm9hgW3NA = new List<DesignPropertyElementItem>();

	private List<DesignPropertyElementItem> lC4m9wgcWHR = new List<DesignPropertyElementItem>();

	private List<DesignPropertyElementItem> GECm9QxLyVu = new List<DesignPropertyElementItem>();

	private List<DesignPropertyElementItem> rEym96PEscf = new List<DesignPropertyElementItem>();

	[CompilerGenerated]
	private readonly List<double> zTim9rIIgbe = new List<double> { 15.0, 20.0, 25.0, 30.0, 35.0, 40.0, 50.0 };

	private Dictionary<string, MaterialDesignMapping> nKim9X3jka0 = new Dictionary<string, MaterialDesignMapping>(StringComparer.OrdinalIgnoreCase);

	private List<string> curm903MKtF = new List<string>();

	private List<string> gEZm927qfrm = new List<string>();

	private bool Io4m9fflO1C;

	private bool mhZm9IFcbvY;

	private bool re7m9yNVVoS;

	private bool rGqm9SBqRuX;

	private bool Qhdm9W7Htid;

	private bool gfGm98uC5og;

	private bool B3vm95fxCkE = true;

	private bool BKpm9uQ6OIy;

	private string d2Mm9127X5s = "B25";

	private string ovYm9704Uy5 = "CB400V";

	private string u0Bm9OqOmNR = "CB240T";

	private string r8Hm9q7MN0v = "Column";

	private double uGBm9grP9T2 = 30.0;

	[CompilerGenerated]
	private readonly ICommand yDym9aW27SZ;

	[CompilerGenerated]
	private Action KO2m9K71V1J;

	private List<MaterialGradeCheckItem> op9m9EQTB4d = new List<MaterialGradeCheckItem>();

	private static object OWwClK6RA5QYapl4JNoe;

	public UIDocument UiDoc => Xagm9PAYdQj;

	public Document Doc => KJZm9RgknyX;

	public int SelectedColumnsCount
	{
		[CompilerGenerated]
		get
		{
			return SfEm9Dbifip;
		}
		[CompilerGenerated]
		private set
		{
			SfEm9Dbifip = value;
		}
	}

	public int SelectedBeamsCount
	{
		[CompilerGenerated]
		get
		{
			return pmvm9br0jXp;
		}
		[CompilerGenerated]
		private set
		{
			pmvm9br0jXp = value;
		}
	}

	public int SelectedWallsCount
	{
		[CompilerGenerated]
		get
		{
			return NQ4m9vC9aIm;
		}
		[CompilerGenerated]
		private set
		{
			NQ4m9vC9aIm = value;
		}
	}

	public int SelectedSlabsCount
	{
		[CompilerGenerated]
		get
		{
			return Cg9m9Bi5F7j;
		}
		[CompilerGenerated]
		private set
		{
			Cg9m9Bi5F7j = value;
		}
	}

	public int TotalSelectedCount => SelectedColumnsCount + SelectedBeamsCount + SelectedWallsCount + SelectedSlabsCount;

	public List<DesignPropertyElementItem> SelectedElements
	{
		[CompilerGenerated]
		get
		{
			return IiPm9G35nPc;
		}
		[CompilerGenerated]
		private set
		{
			IiPm9G35nPc = value;
		}
	}

	public List<DesignPropertyElementItem> SelectedColumns
	{
		get
		{
			return rdhm9hgW3NA;
		}
		private set
		{
			rdhm9hgW3NA = value;
			OnPropertyChanged("SelectedColumns");
		}
	}

	public List<DesignPropertyElementItem> SelectedBeams
	{
		get
		{
			return lC4m9wgcWHR;
		}
		private set
		{
			lC4m9wgcWHR = value;
			OnPropertyChanged("SelectedBeams");
		}
	}

	public List<DesignPropertyElementItem> SelectedWalls
	{
		get
		{
			return GECm9QxLyVu;
		}
		private set
		{
			GECm9QxLyVu = value;
			OnPropertyChanged("SelectedWalls");
		}
	}

	public List<DesignPropertyElementItem> SelectedSlabs
	{
		get
		{
			return rEym96PEscf;
		}
		private set
		{
			rEym96PEscf = value;
			OnPropertyChanged("SelectedSlabs");
		}
	}

	public List<double> StandardCovers
	{
		[CompilerGenerated]
		get
		{
			return zTim9rIIgbe;
		}
	}

	public List<string> ConcreteGrades
	{
		get
		{
			return curm903MKtF;
		}
		private set
		{
			curm903MKtF = value;
			OnPropertyChanged("ConcreteGrades");
		}
	}

	public List<string> RebarGrades
	{
		get
		{
			return gEZm927qfrm;
		}
		private set
		{
			gEZm927qfrm = value;
			OnPropertyChanged("RebarGrades");
		}
	}

	public bool IsConcreteEnabled
	{
		get
		{
			return Io4m9fflO1C;
		}
		set
		{
			Io4m9fflO1C = value;
			OnPropertyChanged("IsConcreteEnabled");
		}
	}

	public bool IsLongRebarEnabled
	{
		get
		{
			return mhZm9IFcbvY;
		}
		set
		{
			mhZm9IFcbvY = value;
			OnPropertyChanged("IsLongRebarEnabled");
		}
	}

	public bool IsStirrupEnabled
	{
		get
		{
			return re7m9yNVVoS;
		}
		set
		{
			re7m9yNVVoS = value;
			OnPropertyChanged("IsStirrupEnabled");
		}
	}

	public bool IsDesignTypeEnabled
	{
		get
		{
			return rGqm9SBqRuX;
		}
		set
		{
			rGqm9SBqRuX = value;
			OnPropertyChanged("IsDesignTypeEnabled");
		}
	}

	public bool IsCoverEnabled
	{
		get
		{
			return Qhdm9W7Htid;
		}
		set
		{
			Qhdm9W7Htid = value;
			OnPropertyChanged("IsCoverEnabled");
		}
	}

	public bool SyncWithEtabs
	{
		get
		{
			return gfGm98uC5og;
		}
		set
		{
			gfGm98uC5og = value;
			OnPropertyChanged("SyncWithEtabs");
		}
	}

	public bool IsRevitSelectionMode
	{
		get
		{
			return B3vm95fxCkE;
		}
		set
		{
			B3vm95fxCkE = value;
			OnPropertyChanged("IsRevitSelectionMode");
		}
	}

	public bool IsEtabsSelectionMode
	{
		get
		{
			return BKpm9uQ6OIy;
		}
		set
		{
			BKpm9uQ6OIy = value;
			OnPropertyChanged("IsEtabsSelectionMode");
		}
	}

	public string SelectedConcreteGrade
	{
		get
		{
			return d2Mm9127X5s;
		}
		set
		{
			d2Mm9127X5s = value;
			OnPropertyChanged("SelectedConcreteGrade");
		}
	}

	public string SelectedLongRebarGrade
	{
		get
		{
			return ovYm9704Uy5;
		}
		set
		{
			ovYm9704Uy5 = value;
			OnPropertyChanged("SelectedLongRebarGrade");
		}
	}

	public string SelectedStirrupGrade
	{
		get
		{
			return u0Bm9OqOmNR;
		}
		set
		{
			u0Bm9OqOmNR = value;
			OnPropertyChanged("SelectedStirrupGrade");
		}
	}

	public string SelectedDesignType
	{
		get
		{
			return r8Hm9q7MN0v;
		}
		set
		{
			r8Hm9q7MN0v = value;
			OnPropertyChanged("SelectedDesignType");
			OnPropertyChanged("IsDesignTypeColumn");
			OnPropertyChanged("IsDesignTypeBeam");
			OnPropertyChanged("IsDesignTypeWall");
			OnPropertyChanged("IsDesignTypeSlab");
		}
	}

	public bool IsDesignTypeColumn
	{
		get
		{
			return SelectedDesignType == "Column";
		}
		set
		{
			if (value)
			{
				SelectedDesignType = "Column";
			}
		}
	}

	public bool IsDesignTypeBeam
	{
		get
		{
			return SelectedDesignType == "Beam";
		}
		set
		{
			if (value)
			{
				SelectedDesignType = "Beam";
			}
		}
	}

	public bool IsDesignTypeWall
	{
		get
		{
			return SelectedDesignType == "Wall";
		}
		set
		{
			if (value)
			{
				SelectedDesignType = "Wall";
			}
		}
	}

	public bool IsDesignTypeSlab
	{
		get
		{
			return SelectedDesignType == "Slab";
		}
		set
		{
			if (value)
			{
				SelectedDesignType = "Slab";
			}
		}
	}

	public double CoverValueMm
	{
		get
		{
			return uGBm9grP9T2;
		}
		set
		{
			uGBm9grP9T2 = value;
			OnPropertyChanged("CoverValueMm");
			OnPropertyChanged("CoverValueMmText");
		}
	}

	public string CoverValueMmText
	{
		get
		{
			return uGBm9grP9T2.ToString();
		}
		set
		{
			if (double.TryParse(value, out var result))
			{
				uGBm9grP9T2 = result;
				OnPropertyChanged("CoverValueMmText");
				OnPropertyChanged("CoverValueMm");
			}
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return yDym9aW27SZ;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return KO2m9K71V1J;
		}
		[CompilerGenerated]
		set
		{
			KO2m9K71V1J = value;
		}
	}

	public List<MaterialGradeCheckItem> EtabsMaterials
	{
		get
		{
			return op9m9EQTB4d;
		}
		private set
		{
			op9m9EQTB4d = value;
			OnPropertyChanged("EtabsMaterials");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public DesignPropertyChangerViewModel(UIDocument uidocument_1, List<Element> list_10)
	{
		Xagm9PAYdQj = uidocument_1;
		KJZm9RgknyX = uidocument_1?.Document;
		yDym9aW27SZ = new RelayCommand(ExecuteApply);
		g7Xm9iLtIdj();
		try
		{
			Lq0m9HkCFZU(bool_8: true);
		}
		catch
		{
			SelectedElements = new List<DesignPropertyElementItem>();
		}
	}

	public void inym9VOWHQ4()
	{
		Lq0m9HkCFZU(bool_8: false);
	}

	public void yinm9nrQlWY(List<Element> list_10)
	{
	}

	public void Xk6m9s9pgvV()
	{
		Lq0m9HkCFZU(bool_8: true);
	}

	public void Lq0m9HkCFZU(bool bool_8)
	{
		string string_ = "";
		cSapModel cSapModel2 = Bx9m99ZvcZn(ref string_);
		if (cSapModel2 != null)
		{
			cSapModel2.SetPresentUnits(eUnits.kN_m_C);
			g7Xm9iLtIdj();
			Yqjm9lOrD65();
			Hegm9Zs10hE(cSapModel2);
			List<DesignPropertyElementItem> list = new List<DesignPropertyElementItem>();
			int int_ = 0;
			int int_2 = 0;
			int int_3 = 0;
			int int_4 = 0;
			if (!bool_8)
			{
				int NumberNames = 0;
				string[] MyName = null;
				if (cSapModel2.FrameObj.GetNameList(ref NumberNames, ref MyName) == 0 && MyName != null)
				{
					string[] array = MyName;
					foreach (string string_2 in array)
					{
						Behm9Ut7r7g(cSapModel2, string_2, 2, list, ref int_, ref int_2, ref int_3, ref int_4);
					}
				}
				int NumberNames2 = 0;
				string[] MyName2 = null;
				if (cSapModel2.AreaObj.GetNameList(ref NumberNames2, ref MyName2) == 0 && MyName2 != null)
				{
					string[] array = MyName2;
					foreach (string string_3 in array)
					{
						Behm9Ut7r7g(cSapModel2, string_3, 3, list, ref int_, ref int_2, ref int_3, ref int_4);
					}
				}
			}
			else
			{
				int NumberItems = 0;
				int[] ObjectType = null;
				string[] ObjectName = null;
				cSapModel2.SelectObj.GetSelected(ref NumberItems, ref ObjectType, ref ObjectName);
				if (NumberItems == 0 || ObjectType == null || ObjectName == null)
				{
					MessageBox.Show("Khong co cau kien nao dang duoc chon trong ETABS.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
					return;
				}
				for (int j = 0; j < NumberItems; j++)
				{
					string string_4 = ObjectName[j];
					int int_5 = ObjectType[j];
					Behm9Ut7r7g(cSapModel2, string_4, int_5, list, ref int_, ref int_2, ref int_3, ref int_4);
				}
			}
			SelectedColumnsCount = int_;
			SelectedBeamsCount = int_2;
			SelectedWallsCount = int_3;
			SelectedSlabsCount = int_4;
			SelectedElements = list;
			SelectedColumns = list.Where((DesignPropertyElementItem x) => x.Category.StartsWith("Cot", StringComparison.OrdinalIgnoreCase) || x.Category.StartsWith("Cột", StringComparison.OrdinalIgnoreCase)).ToList();
			SelectedBeams = list.Where((DesignPropertyElementItem x) => x.Category.StartsWith("Dam", StringComparison.OrdinalIgnoreCase) || x.Category.StartsWith("Dầm", StringComparison.OrdinalIgnoreCase)).ToList();
			SelectedWalls = list.Where((DesignPropertyElementItem x) => x.Category.StartsWith("Vach", StringComparison.OrdinalIgnoreCase) || x.Category.StartsWith("Vách", StringComparison.OrdinalIgnoreCase)).ToList();
			SelectedSlabs = list.Where((DesignPropertyElementItem x) => x.Category.StartsWith("San", StringComparison.OrdinalIgnoreCase) || x.Category.StartsWith("Sàn", StringComparison.OrdinalIgnoreCase)).ToList();
			SyncWithEtabs = true;
			IsEtabsSelectionMode = true;
			IsRevitSelectionMode = false;
			OnPropertyChanged("SelectedElements");
			OnPropertyChanged("TotalSelectedCount");
			OnPropertyChanged("SelectedColumnsCount");
			OnPropertyChanged("SelectedBeamsCount");
			OnPropertyChanged("SelectedWallsCount");
			OnPropertyChanged("SelectedSlabsCount");
			OnPropertyChanged("SyncWithEtabs");
			OnPropertyChanged("IsEtabsSelectionMode");
			OnPropertyChanged("IsRevitSelectionMode");
		}
		else
		{
			MessageBox.Show(string_, "Loi ket noi ETABS", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void Behm9Ut7r7g(cSapModel cSapModel_0, string string_4, int int_4, List<DesignPropertyElementItem> list_10, ref int int_5, ref int int_6, ref int int_7, ref int int_8)
	{
		string category = "ETABS Doi tuong";
		string sectionName = "-";
		string text = "-";
		string designConcrete = "-";
		string designLongRebar = "-";
		string designStirrup = "-";
		string designCover = "-";
		string text2 = "-";
		switch (int_4)
		{
		case 2:
		{
			string PropName2 = "";
			string SAuto = "";
			cSapModel_0.FrameObj.GetSection(string_4, ref PropName2, ref SAuto);
			sectionName = PropName2;
			eFrameDesignOrientation DesignOrientation = eFrameDesignOrientation.Null;
			cSapModel_0.FrameObj.GetDesignOrientation(string_4, ref DesignOrientation);
			if (DesignOrientation != eFrameDesignOrientation.Column)
			{
				category = "Dầm";
				int_6++;
				text2 = "Beam";
				if (!nKim9X3jka0.TryGetValue(PropName2, out var value2))
				{
					string MatPropLong = "";
					string MatPropConfine = "";
					double CoverTop = 0.0;
					double CoverBot = 0.0;
					double TopLeftArea = 0.0;
					double TopRightArea = 0.0;
					double BotLeftArea = 0.0;
					double BotRightArea = 0.0;
					if (cSapModel_0.PropFrame.GetRebarBeam(PropName2, ref MatPropLong, ref MatPropConfine, ref CoverTop, ref CoverBot, ref TopLeftArea, ref TopRightArea, ref BotLeftArea, ref BotRightArea) == 0)
					{
						designLongRebar = MatPropLong;
						designStirrup = MatPropConfine;
						designCover = Math.Round(CoverTop * 1000.0, 1) + " mm";
					}
				}
				else
				{
					text = value2.MaterialName;
					designConcrete = value2.DesignConcrete;
					designLongRebar = value2.DesignLongRebar;
					designStirrup = value2.DesignStirrup;
					designCover = value2.DesignCover;
				}
			}
			else
			{
				category = "Cột";
				int_5++;
				text2 = "Column";
				if (!nKim9X3jka0.TryGetValue(PropName2, out var value3))
				{
					string MatPropLong2 = "";
					string MatPropConfine2 = "";
					int Pattern = 0;
					int ConfineType = 0;
					double Cover = 0.0;
					int NumberCBars = 0;
					int NumberR3Bars = 0;
					int NumberR2Bars = 0;
					string RebarSize = "";
					string TieSize = "";
					int Number3DirTieBars = 0;
					int Number2DirTieBars = 0;
					double TieSpacingLongit = 0.0;
					bool ToBeDesigned = false;
					if (cSapModel_0.PropFrame.GetRebarColumn(PropName2, ref MatPropLong2, ref MatPropConfine2, ref Pattern, ref ConfineType, ref Cover, ref NumberCBars, ref NumberR3Bars, ref NumberR2Bars, ref RebarSize, ref TieSize, ref TieSpacingLongit, ref Number2DirTieBars, ref Number3DirTieBars, ref ToBeDesigned) == 0)
					{
						designLongRebar = MatPropLong2;
						designStirrup = MatPropConfine2;
						designCover = Math.Round(Cover * 1000.0, 1) + " mm";
					}
				}
				else
				{
					text = value3.MaterialName;
					designConcrete = value3.DesignConcrete;
					designLongRebar = value3.DesignLongRebar;
					designStirrup = value3.DesignStirrup;
					designCover = value3.DesignCover;
				}
			}
			if (string.IsNullOrEmpty(text) || text == "-")
			{
				string MatProp2 = "";
				cSapModel_0.PropFrame.GetMaterial(PropName2, ref MatProp2);
				text = MatProp2;
				designConcrete = MatProp2;
			}
			break;
		}
		case 3:
		{
			string PropName = "";
			cSapModel_0.AreaObj.GetProperty(string_4, ref PropName);
			sectionName = PropName;
			if (!nKim9X3jka0.TryGetValue(PropName, out var value))
			{
				eSlabType SlabType = eSlabType.Slab;
				eShellType ShellType = eShellType.ShellThin;
				string MatProp = "";
				double Thickness = 0.0;
				int color = 0;
				string notes = "";
				string GUID = "";
				if (cSapModel_0.PropArea.GetSlab(PropName, ref SlabType, ref ShellType, ref MatProp, ref Thickness, ref color, ref notes, ref GUID) != 0)
				{
					eWallPropType WallPropType = eWallPropType.Specified;
					if (cSapModel_0.PropArea.GetWall(PropName, ref WallPropType, ref ShellType, ref MatProp, ref Thickness, ref color, ref notes, ref GUID) == 0)
					{
						category = "Vách";
						int_7++;
						text2 = "Wall";
						text = MatProp;
						designConcrete = MatProp;
					}
				}
				else
				{
					category = "Sàn";
					int_8++;
					text2 = "Slab";
					text = MatProp;
					designConcrete = MatProp;
				}
				break;
			}
			text = value.MaterialName;
			designConcrete = value.DesignConcrete;
			text2 = value.DesignType;
			if (!(text2 == "Slab"))
			{
				if (text2 == "Wall")
				{
					category = "Vách";
					int_7++;
				}
			}
			else
			{
				category = "Sàn";
				int_8++;
			}
			break;
		}
		}
		list_10.Add(new DesignPropertyElementItem
		{
			Id = string_4,
			Category = category,
			SectionName = sectionName,
			CurrentMaterial = text,
			DesignConcrete = designConcrete,
			DesignLongRebar = designLongRebar,
			DesignStirrup = designStirrup,
			DesignCover = designCover,
			DesignType = text2
		});
	}

	private void pJvm9LuEu7b()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		Yqjm9lOrD65();
		AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(KJZm9RgknyX);
		List<DesignPropertyElementItem> list = new List<DesignPropertyElementItem>();
		foreach (Element item in UlCm9J8cRcX)
		{
			if (item == null)
			{
				continue;
			}
			Element element = null;
			Element element2 = null;
			ElementId elementId = item.Category?.Id;
			if (elementId != null)
			{
				int num5 = elementId.bqynAg4Pog4();
				if (num5 == -2001330 || num5 == -2001320 || num5 == -2000011 || num5 == -2000032)
				{
					element = item;
					if (analyticalToPhysicalAssociationManager != null)
					{
						ElementId associatedElementId = analyticalToPhysicalAssociationManager.GetAssociatedElementId(item.Id);
						if (associatedElementId != ElementId.InvalidElementId)
						{
							element2 = KJZm9RgknyX.GetElement(associatedElementId);
						}
					}
				}
			}
			if (element == null && element2 == null)
			{
				if (!(item is AnalyticalMember analyticalMember))
				{
					if (item is AnalyticalPanel analyticalPanel)
					{
						element2 = analyticalPanel;
						if (analyticalToPhysicalAssociationManager != null)
						{
							ElementId associatedElementId2 = analyticalToPhysicalAssociationManager.GetAssociatedElementId(analyticalPanel.Id);
							if (associatedElementId2 != ElementId.InvalidElementId)
							{
								element = KJZm9RgknyX.GetElement(associatedElementId2);
							}
						}
					}
				}
				else
				{
					element2 = analyticalMember;
					if (analyticalToPhysicalAssociationManager != null)
					{
						ElementId associatedElementId3 = analyticalToPhysicalAssociationManager.GetAssociatedElementId(analyticalMember.Id);
						if (associatedElementId3 != ElementId.InvalidElementId)
						{
							element = KJZm9RgknyX.GetElement(associatedElementId3);
						}
					}
				}
			}
			if (element == null && element2 == null)
			{
				continue;
			}
			string category = "Khong xac dinh";
			Element element3 = element ?? element2;
			string text = "Column";
			ElementId elementId2 = element3.Category?.Id;
			if (elementId2 != null)
			{
				int num6 = elementId2.bqynAg4Pog4();
				if (num6 == -2001330 || num6 == -2009662)
				{
					bool flag = true;
					if (!(element3 is AnalyticalMember analyticalMember2))
					{
						if (num6 == -2009662)
						{
							AnalyticalMember obj = element3 as AnalyticalMember;
							flag = obj != null && obj.StructuralRole == AnalyticalStructuralRole.StructuralRoleColumn;
						}
					}
					else
					{
						flag = analyticalMember2.StructuralRole == AnalyticalStructuralRole.StructuralRoleColumn;
					}
					if (!flag)
					{
						category = "Dầm";
						num2++;
						text = "Beam";
					}
					else
					{
						category = "Cột";
						num++;
						text = "Column";
					}
				}
				else if (num6 != -2001320)
				{
					if (num6 == -2000011 || num6 == -2009664)
					{
						bool flag2 = true;
						if (element3 is AnalyticalPanel analyticalPanel2)
						{
							flag2 = analyticalPanel2.StructuralRole == AnalyticalStructuralRole.StructuralRoleWall;
						}
						if (flag2)
						{
							category = "Vách";
							num3++;
							text = "Wall";
						}
						else
						{
							category = "Sàn";
							num4++;
							text = "Slab";
						}
					}
					else if (num6 == -2000032)
					{
						category = "Sàn";
						num4++;
						text = "Slab";
					}
				}
				else
				{
					category = "Dầm";
					num2++;
					text = "Beam";
				}
			}
			string sectionName = bu7m9C1c1L6(element, element2);
			string text2 = O2om9mZ1YIT(element, element2, text);
			string currentMaterial = "-";
			string designConcrete = "-";
			string designLongRebar = "-";
			string designStirrup = "-";
			string designCover = "-";
			string designType = text;
			if (string.IsNullOrEmpty(text2) || !nKim9X3jka0.TryGetValue(text2, out var value))
			{
				if (!string.IsNullOrEmpty(text2))
				{
					string key = ((text2.StartsWith("C") || text2.StartsWith("D")) ? text2.Substring(1) : text2);
					if (nKim9X3jka0.TryGetValue(key, out var value2))
					{
						currentMaterial = value2.MaterialName;
						designConcrete = value2.DesignConcrete;
						designLongRebar = value2.DesignLongRebar;
						designStirrup = value2.DesignStirrup;
						designCover = value2.DesignCover;
						designType = value2.DesignType;
					}
				}
			}
			else
			{
				currentMaterial = value.MaterialName;
				designConcrete = value.DesignConcrete;
				designLongRebar = value.DesignLongRebar;
				designStirrup = value.DesignStirrup;
				designCover = value.DesignCover;
				designType = value.DesignType;
			}
			list.Add(new DesignPropertyElementItem
			{
				Id = element3.Id.ToString(),
				Category = category,
				SectionName = sectionName,
				CurrentMaterial = currentMaterial,
				DesignConcrete = designConcrete,
				DesignLongRebar = designLongRebar,
				DesignStirrup = designStirrup,
				DesignCover = designCover,
				DesignType = designType
			});
		}
		SelectedColumnsCount = num;
		SelectedBeamsCount = num2;
		SelectedWallsCount = num3;
		SelectedSlabsCount = num4;
		SelectedElements = list;
		SelectedColumns = list.Where((DesignPropertyElementItem x) => x.Category.StartsWith("Cột", StringComparison.OrdinalIgnoreCase) || x.Category.StartsWith("Cot", StringComparison.OrdinalIgnoreCase)).ToList();
		SelectedBeams = list.Where((DesignPropertyElementItem x) => x.Category.StartsWith("Dầm", StringComparison.OrdinalIgnoreCase) || x.Category.StartsWith("Dam", StringComparison.OrdinalIgnoreCase)).ToList();
		SelectedWalls = list.Where((DesignPropertyElementItem x) => x.Category.StartsWith("Vách", StringComparison.OrdinalIgnoreCase) || x.Category.StartsWith("Vach", StringComparison.OrdinalIgnoreCase)).ToList();
		SelectedSlabs = list.Where((DesignPropertyElementItem x) => x.Category.StartsWith("Sàn", StringComparison.OrdinalIgnoreCase) || x.Category.StartsWith("San", StringComparison.OrdinalIgnoreCase)).ToList();
	}

	private string bu7m9C1c1L6(Element element_0, Element element_1)
	{
		object obj;
		if (!(element_0 is FamilyInstance familyInstance))
		{
			if (element_0 != null)
			{
				ElementId typeId = element_0.GetTypeId();
				if (typeId != ElementId.InvalidElementId)
				{
					Element element = KJZm9RgknyX.GetElement(typeId);
					if (element != null)
					{
						return element.Name;
					}
				}
			}
			if (element_1 is AnalyticalMember analyticalMember)
			{
				foreach (Parameter parameter in analyticalMember.Parameters)
				{
					if (parameter.Definition.Name == "Section Type" && parameter.StorageType == StorageType.ElementId)
					{
						ElementId elementId = parameter.AsElementId();
						if (!(elementId != ElementId.InvalidElementId) || !(KJZm9RgknyX.GetElement(elementId) is FamilySymbol familySymbol))
						{
							break;
						}
						return familySymbol.Name;
					}
				}
			}
			if (element_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = element_0.Name;
				if (obj != null)
				{
					goto IL_00cb;
				}
			}
			if (element_1 == null)
			{
				obj = null;
			}
			else
			{
				obj = element_1.Name;
				if (obj != null)
				{
					goto IL_00cb;
				}
			}
			obj = "N/A";
			goto IL_00cb;
		}
		return familyInstance.Symbol.Name;
		IL_00cb:
		return (string)obj;
	}

	private void g7Xm9iLtIdj()
	{
		List<string> concreteGrades = new List<string> { "B15", "B20", "B22.5", "B25", "B30", "B35", "B40", "B45", "B50" };
		List<string> rebarGrades = new List<string> { "CB240T", "CB300V", "CB400V", "CB500V" };
		string string_ = "";
		cSapModel cSapModel2 = Bx9m99ZvcZn(ref string_);
		if (cSapModel2 == null)
		{
			ConcreteGrades = concreteGrades;
			RebarGrades = rebarGrades;
			return;
		}
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			cSapModel2.PropMaterial.GetNameList(ref NumberNames, ref MyName);
			if (MyName == null || MyName.Length == 0)
			{
				ConcreteGrades = concreteGrades;
				RebarGrades = rebarGrades;
			}
			else
			{
				List<string> list = new List<string>();
				List<string> list2 = new List<string>();
				string[] array = MyName;
				foreach (string text in array)
				{
					eMatType MatType = eMatType.NoDesign;
					int Color = 0;
					string Notes = "";
					string GUID = "";
					cSapModel2.PropMaterial.GetMaterial(text, ref MatType, ref Color, ref Notes, ref GUID);
					switch (MatType)
					{
					case eMatType.Concrete:
						list.Add(text);
						break;
					case eMatType.Rebar:
						list2.Add(text);
						break;
					}
				}
				if (list.Count <= 0)
				{
					ConcreteGrades = concreteGrades;
				}
				else
				{
					ConcreteGrades = list;
				}
				if (list2.Count > 0)
				{
					RebarGrades = list2;
				}
				else
				{
					RebarGrades = rebarGrades;
				}
			}
		}
		catch
		{
			ConcreteGrades = concreteGrades;
			RebarGrades = rebarGrades;
		}
		if (!ConcreteGrades.Contains(SelectedConcreteGrade))
		{
			SelectedConcreteGrade = ConcreteGrades.FirstOrDefault() ?? "B25";
		}
		if (!RebarGrades.Contains(SelectedLongRebarGrade))
		{
			SelectedLongRebarGrade = RebarGrades.FirstOrDefault() ?? "CB400V";
		}
		if (!RebarGrades.Contains(SelectedStirrupGrade))
		{
			SelectedStirrupGrade = RebarGrades.FirstOrDefault() ?? "CB240T";
		}
	}

	private void rnXm9eSgCCU()
	{
	}

	private void Yqjm9lOrD65()
	{
		nKim9X3jka0.Clear();
		string string_ = "";
		cSapModel cSapModel2 = Bx9m99ZvcZn(ref string_);
		if (cSapModel2 == null)
		{
			return;
		}
		try
		{
			cSapModel2.SetPresentUnits(eUnits.kN_m_C);
			int NumberNames = 0;
			string[] MyName = null;
			cSapModel2.PropFrame.GetNameList(ref NumberNames, ref MyName);
			string[] array;
			if (MyName != null)
			{
				array = MyName;
				foreach (string text in array)
				{
					MaterialDesignMapping iXQHvJm94HVDOsrdwav6 = new MaterialDesignMapping();
					string MatProp = "";
					cSapModel2.PropFrame.GetMaterial(text, ref MatProp);
					iXQHvJm94HVDOsrdwav6.MaterialName = MatProp;
					iXQHvJm94HVDOsrdwav6.DesignConcrete = MatProp;
					string MatPropLong = "";
					string MatPropConfine = "";
					int Pattern = 0;
					int ConfineType = 0;
					double Cover = 0.0;
					int NumberCBars = 0;
					int NumberR3Bars = 0;
					int NumberR2Bars = 0;
					string RebarSize = "";
					string TieSize = "";
					int Number3DirTieBars = 0;
					int Number2DirTieBars = 0;
					double TieSpacingLongit = 0.0;
					bool ToBeDesigned = false;
					if (cSapModel2.PropFrame.GetRebarColumn(text, ref MatPropLong, ref MatPropConfine, ref Pattern, ref ConfineType, ref Cover, ref NumberCBars, ref NumberR3Bars, ref NumberR2Bars, ref RebarSize, ref TieSize, ref TieSpacingLongit, ref Number2DirTieBars, ref Number3DirTieBars, ref ToBeDesigned) != 0)
					{
						string MatPropLong2 = "";
						string MatPropConfine2 = "";
						double CoverTop = 0.0;
						double CoverBot = 0.0;
						double TopLeftArea = 0.0;
						double TopRightArea = 0.0;
						double BotLeftArea = 0.0;
						double BotRightArea = 0.0;
						if (cSapModel2.PropFrame.GetRebarBeam(text, ref MatPropLong2, ref MatPropConfine2, ref CoverTop, ref CoverBot, ref TopLeftArea, ref TopRightArea, ref BotLeftArea, ref BotRightArea) == 0)
						{
							iXQHvJm94HVDOsrdwav6.DesignLongRebar = MatPropLong2;
							iXQHvJm94HVDOsrdwav6.DesignStirrup = MatPropConfine2;
							iXQHvJm94HVDOsrdwav6.DesignCover = Math.Round(CoverTop * 1000.0, 1) + " mm";
							iXQHvJm94HVDOsrdwav6.DesignType = "Beam";
						}
					}
					else
					{
						iXQHvJm94HVDOsrdwav6.DesignLongRebar = MatPropLong;
						iXQHvJm94HVDOsrdwav6.DesignStirrup = MatPropConfine;
						iXQHvJm94HVDOsrdwav6.DesignCover = Math.Round(Cover * 1000.0, 1) + " mm";
						iXQHvJm94HVDOsrdwav6.DesignType = "Column";
					}
					nKim9X3jka0[text] = iXQHvJm94HVDOsrdwav6;
				}
			}
			int NumberNames2 = 0;
			string[] MyName2 = null;
			cSapModel2.PropArea.GetNameList(ref NumberNames2, ref MyName2);
			if (MyName2 == null)
			{
				return;
			}
			array = MyName2;
			foreach (string text2 in array)
			{
				MaterialDesignMapping iXQHvJm94HVDOsrdwav7 = new MaterialDesignMapping();
				eSlabType SlabType = eSlabType.Slab;
				eShellType ShellType = eShellType.ShellThin;
				string MatProp2 = "";
				double Thickness = 0.0;
				int color = 0;
				string notes = "";
				string GUID = "";
				if (cSapModel2.PropArea.GetSlab(text2, ref SlabType, ref ShellType, ref MatProp2, ref Thickness, ref color, ref notes, ref GUID) == 0)
				{
					iXQHvJm94HVDOsrdwav7.MaterialName = MatProp2;
					iXQHvJm94HVDOsrdwav7.DesignConcrete = MatProp2;
					iXQHvJm94HVDOsrdwav7.DesignType = "Slab";
					nKim9X3jka0[text2] = iXQHvJm94HVDOsrdwav7;
					continue;
				}
				eWallPropType WallPropType = eWallPropType.Specified;
				if (cSapModel2.PropArea.GetWall(text2, ref WallPropType, ref ShellType, ref MatProp2, ref Thickness, ref color, ref notes, ref GUID) == 0)
				{
					iXQHvJm94HVDOsrdwav7.MaterialName = MatProp2;
					iXQHvJm94HVDOsrdwav7.DesignConcrete = MatProp2;
					iXQHvJm94HVDOsrdwav7.DesignType = "Wall";
					nKim9X3jka0[text2] = iXQHvJm94HVDOsrdwav7;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void ExecuteApply(object parameter)
	{
		cJgm9MC767u(null);
	}

	public void cJgm9MC767u(List<string> list_10)
	{
		if (IsConcreteEnabled || IsLongRebarEnabled || IsStirrupEnabled || IsDesignTypeEnabled || IsCoverEnabled)
		{
			try
			{
				string string_ = "";
				cSapModel cSapModel2 = Bx9m99ZvcZn(ref string_);
				if (cSapModel2 != null)
				{
					cSapModel2.SetPresentUnits(eUnits.kN_m_C);
					int num = 0;
					int num2 = 0;
					HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					List<DesignPropertyElementItem> list = SelectedElements.Where((DesignPropertyElementItem x) => list_10 == null || list_10.Contains(x.Id)).ToList();
					foreach (DesignPropertyElementItem item in list)
					{
						string sectionName = item.SectionName;
						if (!string.IsNullOrEmpty(sectionName) && !(sectionName == "-"))
						{
							string text = SelectedDesignType;
							if (!IsDesignTypeEnabled)
							{
								text = item.DesignType;
							}
							num2++;
							if (!hashSet.Contains(sectionName))
							{
								switch (text)
								{
								case "Column":
								case "Beam":
									rIpm9jxSqvy(cSapModel2, sectionName, text);
									hashSet.Add(sectionName);
									num++;
									break;
								case "Wall":
								case "Slab":
									qaym9N57SBU(cSapModel2, sectionName, text);
									hashSet.Add(sectionName);
									num++;
									break;
								}
							}
						}
					}
					MessageBox.Show($"Da dong bo thanh cong {num2} cau kien ({num} tiet dien) sang ETABS.", "Hoan tat", MessageBoxButton.OK, MessageBoxImage.Asterisk);
					foreach (DesignPropertyElementItem item2 in list)
					{
						if (IsConcreteEnabled)
						{
							item2.DesignConcrete = SelectedConcreteGrade;
						}
						if (IsLongRebarEnabled && (item2.DesignType == "Column" || item2.DesignType == "Beam"))
						{
							item2.DesignLongRebar = SelectedLongRebarGrade;
						}
						if (IsStirrupEnabled && (item2.DesignType == "Column" || item2.DesignType == "Beam"))
						{
							item2.DesignStirrup = SelectedStirrupGrade;
						}
						if (IsCoverEnabled && (item2.DesignType == "Column" || item2.DesignType == "Beam"))
						{
							item2.DesignCover = CoverValueMm + " mm";
						}
						if (IsDesignTypeEnabled)
						{
							item2.DesignType = SelectedDesignType;
						}
					}
					SelectedColumns = new List<DesignPropertyElementItem>(SelectedColumns);
					SelectedBeams = new List<DesignPropertyElementItem>(SelectedBeams);
					SelectedWalls = new List<DesignPropertyElementItem>(SelectedWalls);
					SelectedSlabs = new List<DesignPropertyElementItem>(SelectedSlabs);
					Hegm9Zs10hE(cSapModel2);
				}
				else
				{
					MessageBox.Show(string_, "Loi ket noi ETABS", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				return;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Co loi xay ra: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
				return;
			}
		}
		MessageBox.Show("Vui long tick chon it nhat mot thuoc tinh can thay doi.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private cSapModel Bx9m99ZvcZn(ref string string_4)
	{
		try
		{
			object activeComObject = GetActiveComObject("CSI.ETABS.API.ETABSObject");
			if (activeComObject == null)
			{
				string_4 = "Khong tim thay phien ban ETABS dang chay. Vui long mo ETABS.";
				return null;
			}
			return ((cOAPI)activeComObject).SapModel;
		}
		catch (Exception ex)
		{
			string_4 = "Loi ket noi ETABS: " + ex.Message;
			return null;
		}
	}

	private static object GetActiveComObject(string progId)
	{
		if (ar1m9xL7Dhk(progId, out var guid_) >= 0)
		{
			if (GetActiveObject(ref guid_, IntPtr.Zero, out var ppunk) < 0)
			{
				return null;
			}
			return ppunk;
		}
		return null;
	}

	[DllImport("ole32.dll", EntryPoint = "CLSIDFromProgIDEx")]
	private static extern int ar1m9xL7Dhk([MarshalAs(UnmanagedType.LPWStr)] string string_4, out Guid guid_0);

	[DllImport("oleaut32.dll")]
	private static extern int GetActiveObject(ref Guid rclsid, nint pvReserved, [MarshalAs(UnmanagedType.IUnknown)] out object ppunk);

	private string O2om9mZ1YIT(Element element_0, Element element_1, string string_4)
	{
		Element element = element_0 ?? element_1;
		if (element != null)
		{
			string text = "Default";
			if (!(element_0 is FamilyInstance familyInstance))
			{
				if (element_0 != null)
				{
					ElementId typeId = element_0.GetTypeId();
					if (typeId != ElementId.InvalidElementId)
					{
						Element element2 = KJZm9RgknyX.GetElement(typeId);
						if (element2 != null)
						{
							text = element2.Name;
						}
					}
				}
			}
			else
			{
				text = familyInstance.Symbol.Name;
			}
			if ((text == "Default" || string.IsNullOrEmpty(text)) && element_1 is AnalyticalMember analyticalMember)
			{
				foreach (Parameter parameter in analyticalMember.Parameters)
				{
					if (parameter.Definition.Name == "Section Type" && parameter.StorageType == StorageType.ElementId)
					{
						ElementId elementId = parameter.AsElementId();
						if (elementId != ElementId.InvalidElementId && KJZm9RgknyX.GetElement(elementId) is FamilySymbol familySymbol)
						{
							text = familySymbol.Name;
						}
						break;
					}
				}
			}
			if (text == "Default" || string.IsNullOrEmpty(text))
			{
				text = element.Name;
			}
			if (!string.IsNullOrEmpty(text))
			{
				switch (text)
				{
				case "Analytical Member":
				case "Analytical Panel":
				case "Bang Phan tich":
					break;
				default:
				{
					if (!(string_4 == "Column") && !(string_4 == "Beam"))
					{
						return text;
					}
					string text2 = ((!(string_4 == "Column")) ? "D" : "C");
					if (text.StartsWith(text2))
					{
						return text;
					}
					return text2 + text;
				}
				}
			}
			return "None";
		}
		return null;
	}

	private void rIpm9jxSqvy(cSapModel cSapModel_0, string string_4, string string_5)
	{
		try
		{
			if (IsConcreteEnabled)
			{
				string text = SelectedConcreteGrade.ToString();
				pDSm9cu2ASY(cSapModel_0, text, eMatType.Concrete);
				cSapModel_0.PropFrame.SetMaterial(string_4, text);
			}
			string text2 = SelectedLongRebarGrade.ToString();
			string text3 = SelectedStirrupGrade.ToString();
			pDSm9cu2ASY(cSapModel_0, text2, eMatType.Rebar);
			pDSm9cu2ASY(cSapModel_0, text3, eMatType.Rebar);
			if (!(string_5 == "Column"))
			{
				if (!(string_5 == "Beam"))
				{
					return;
				}
				string MatPropLong = "";
				string MatPropConfine = "";
				double CoverTop = 0.0;
				double CoverBot = 0.0;
				double TopLeftArea = 0.0;
				double TopRightArea = 0.0;
				double BotLeftArea = 0.0;
				double BotRightArea = 0.0;
				if (cSapModel_0.PropFrame.GetRebarBeam(string_4, ref MatPropLong, ref MatPropConfine, ref CoverTop, ref CoverBot, ref TopLeftArea, ref TopRightArea, ref BotLeftArea, ref BotRightArea) == 0)
				{
					if (IsLongRebarEnabled)
					{
						MatPropLong = text2;
					}
					if (IsStirrupEnabled)
					{
						MatPropConfine = text3;
					}
					if (IsCoverEnabled)
					{
						CoverTop = CoverValueMm / 1000.0;
						CoverBot = CoverValueMm / 1000.0;
					}
					cSapModel_0.PropFrame.SetRebarBeam(string_4, MatPropLong, MatPropConfine, CoverTop, CoverBot, TopLeftArea, TopRightArea, BotLeftArea, BotRightArea);
				}
				else
				{
					double num = (IsCoverEnabled ? (CoverValueMm / 1000.0) : 0.04);
					cSapModel_0.PropFrame.SetRebarBeam(string_4, text2, text3, num, num, 0.0, 0.0, 0.0, 0.0);
				}
				return;
			}
			string MatPropLong2 = "";
			string MatPropConfine2 = "";
			int Pattern = 0;
			int ConfineType = 0;
			double Cover = 0.0;
			int NumberCBars = 0;
			int NumberR3Bars = 0;
			int NumberR2Bars = 0;
			string RebarSize = "";
			string TieSize = "";
			int Number3DirTieBars = 0;
			int Number2DirTieBars = 0;
			double TieSpacingLongit = 0.0;
			bool ToBeDesigned = false;
			if (cSapModel_0.PropFrame.GetRebarColumn(string_4, ref MatPropLong2, ref MatPropConfine2, ref Pattern, ref ConfineType, ref Cover, ref NumberCBars, ref NumberR3Bars, ref NumberR2Bars, ref RebarSize, ref TieSize, ref TieSpacingLongit, ref Number2DirTieBars, ref Number3DirTieBars, ref ToBeDesigned) != 0)
			{
				double cover = (IsCoverEnabled ? (CoverValueMm / 1000.0) : 0.04);
				cSapModel_0.PropFrame.SetRebarColumn(string_4, text2, text3, 1, 1, cover, 0, 3, 3, "20d", "10d", 0.1, 3, 3, ToBeDesigned: true);
				return;
			}
			if (IsLongRebarEnabled)
			{
				MatPropLong2 = text2;
			}
			if (IsStirrupEnabled)
			{
				MatPropConfine2 = text3;
			}
			if (IsCoverEnabled)
			{
				Cover = CoverValueMm / 1000.0;
			}
			cSapModel_0.PropFrame.SetRebarColumn(string_4, MatPropLong2, MatPropConfine2, Pattern, ConfineType, Cover, NumberCBars, NumberR3Bars, NumberR2Bars, RebarSize, TieSize, TieSpacingLongit, Number2DirTieBars, Number3DirTieBars, ToBeDesigned);
		}
		catch (Exception)
		{
		}
	}

	private void qaym9N57SBU(cSapModel cSapModel_0, string string_4, string string_5)
	{
		try
		{
			if (!IsConcreteEnabled)
			{
				return;
			}
			string text = SelectedConcreteGrade.ToString();
			pDSm9cu2ASY(cSapModel_0, text, eMatType.Concrete);
			eSlabType SlabType = eSlabType.Slab;
			eShellType ShellType = eShellType.ShellThin;
			string MatProp = "";
			double Thickness = 0.0;
			int color = 0;
			string notes = "";
			string GUID = "";
			if (cSapModel_0.PropArea.GetSlab(string_4, ref SlabType, ref ShellType, ref MatProp, ref Thickness, ref color, ref notes, ref GUID) == 0)
			{
				cSapModel_0.PropArea.SetSlab(string_4, SlabType, ShellType, text, Thickness, color, notes, GUID);
				return;
			}
			eWallPropType WallPropType = eWallPropType.Specified;
			if (cSapModel_0.PropArea.GetWall(string_4, ref WallPropType, ref ShellType, ref MatProp, ref Thickness, ref color, ref notes, ref GUID) == 0)
			{
				cSapModel_0.PropArea.SetWall(string_4, WallPropType, ShellType, text, Thickness, color, notes, GUID);
			}
		}
		catch (Exception)
		{
		}
	}

	private void pDSm9cu2ASY(cSapModel cSapModel_0, string string_4, eMatType eMatType_0)
	{
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			cSapModel_0.PropMaterial.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null && Enumerable.Contains(MyName, string_4))
			{
				return;
			}
			cSapModel_0.PropMaterial.SetMaterial(string_4, eMatType_0);
			switch (eMatType_0)
			{
			case eMatType.Concrete:
			{
				double e2 = 30000000.0;
				string text = SelectedConcreteGrade.ToUpper().Replace("_", ".").Replace("B", "");
				if (!text.Contains("15"))
				{
					if (text.Contains("20"))
					{
						e2 = 27000000.0;
					}
					else if (!text.Contains("22.5"))
					{
						if (text.Contains("25"))
						{
							e2 = 30000000.0;
						}
						else if (!text.Contains("30"))
						{
							if (text.Contains("35"))
							{
								e2 = 34500000.0;
							}
							else if (text.Contains("40"))
							{
								e2 = 36000000.0;
							}
							else if (!text.Contains("45"))
							{
								if (text.Contains("50"))
								{
									e2 = 38000000.0;
								}
							}
							else
							{
								e2 = 37500000.0;
							}
						}
						else
						{
							e2 = 32500000.0;
						}
					}
					else
					{
						e2 = 28500000.0;
					}
				}
				else
				{
					e2 = 24000000.0;
				}
				cSapModel_0.PropMaterial.SetMPIsotropic(string_4, e2, 0.2, 5.5E-06);
				cSapModel_0.PropMaterial.SetWeightAndMass(string_4, 1, 25.0);
				break;
			}
			case eMatType.Rebar:
			{
				double e = 200000000.0;
				cSapModel_0.PropMaterial.SetMPIsotropic(string_4, e, 0.3, 1.2E-05);
				cSapModel_0.PropMaterial.SetWeightAndMass(string_4, 1, 78.5);
				break;
			}
			}
		}
		catch (Exception)
		{
		}
	}

	private ConcreteGrade? kIem9TEag8h(string string_4)
	{
		if (!string.IsNullOrEmpty(string_4))
		{
			string text = string_4.ToUpper().Replace(" ", "").Replace("_", "");
			if (!text.Contains("B15"))
			{
				if (!text.Contains("B20"))
				{
					if (text.Contains("B22.5") || text.Contains("B225"))
					{
						return ConcreteGrade.B22_5;
					}
					if (!text.Contains("B25"))
					{
						if (!text.Contains("B30"))
						{
							if (!text.Contains("B35"))
							{
								if (!text.Contains("B40"))
								{
									if (!text.Contains("B45"))
									{
										if (!text.Contains("B50"))
										{
											if (!text.Contains("B55"))
											{
												if (!text.Contains("B60"))
												{
													return null;
												}
												return ConcreteGrade.B60;
											}
											return ConcreteGrade.B55;
										}
										return ConcreteGrade.B50;
									}
									return ConcreteGrade.B45;
								}
								return ConcreteGrade.B40;
							}
							return ConcreteGrade.B35;
						}
						return ConcreteGrade.B30;
					}
					return ConcreteGrade.B25;
				}
				return ConcreteGrade.B20;
			}
			return ConcreteGrade.B15;
		}
		return null;
	}

	private RebarGrade? dBZm93KrRnv(string string_4)
	{
		if (!string.IsNullOrEmpty(string_4))
		{
			string text = string_4.ToUpper().Replace(" ", "").Replace("_", "")
				.Replace("-", "");
			if (!text.Contains("CB240"))
			{
				if (!text.Contains("CB300T"))
				{
					if (!text.Contains("CB300"))
					{
						if (!text.Contains("CB400"))
						{
							if (!text.Contains("CB500"))
							{
								return null;
							}
							return RebarGrade.CB500V;
						}
						return RebarGrade.CB400V;
					}
					return RebarGrade.CB300V;
				}
				return RebarGrade.CB300T;
			}
			return RebarGrade.CB240T;
		}
		return null;
	}

	private void Hegm9Zs10hE(cSapModel cSapModel_0)
	{
		List<MaterialGradeCheckItem> list = new List<MaterialGradeCheckItem>();
		try
		{
			int NumberNames = 0;
			string[] MyName = null;
			cSapModel_0.PropMaterial.GetNameList(ref NumberNames, ref MyName);
			if (MyName != null)
			{
				string[] array = MyName;
				foreach (string text in array)
				{
					eMatType MatType = eMatType.NoDesign;
					int Color = 0;
					string Notes = "";
					string GUID = "";
					cSapModel_0.PropMaterial.GetMaterial(text, ref MatType, ref Color, ref Notes, ref GUID);
					if (MatType != eMatType.Concrete && MatType != eMatType.Rebar)
					{
						continue;
					}
					string type = ((MatType != eMatType.Concrete) ? "Rebar" : "Concrete");
					string standardGrade = "Khong nhan dien";
					string eValue = "-";
					string wValue = "-";
					string strengthValue = "-";
					string text2 = "Hop le";
					bool isValid = true;
					double E = 0.0;
					double U = 0.0;
					double A = 0.0;
					double G = 0.0;
					cSapModel_0.PropMaterial.GetMPIsotropic(text, ref E, ref U, ref A, ref G);
					double W = 0.0;
					double M = 0.0;
					cSapModel_0.PropMaterial.GetWeightAndMass(text, ref W, ref M);
					if (MatType != eMatType.Concrete)
					{
						if (MatType == eMatType.Rebar)
						{
							RebarGrade? rebarGrade = dBZm93KrRnv(text);
							if (rebarGrade.HasValue)
							{
								standardGrade = rebarGrade.Value.ToString();
								RebarProperties b05F6bjIu0jYBC0XB7u3 = MaterialPropertyTables.yBfjIkkTI0I(rebarGrade.Value);
								double num = b05F6bjIu0jYBC0XB7u3.Es * 1000.0;
								eValue = $"{E:N0} / {num:N0}";
								if (!(Math.Abs(E - num) <= num * 0.01))
								{
									text2 = "Lech E";
									isValid = false;
								}
								wValue = $"{W:F2} / 78.50";
								if (!(Math.Abs(W - 78.5) <= 2.0))
								{
									text2 = ((text2 == "Hop le") ? "Lech W" : (text2 + ", Lech W"));
									isValid = false;
								}
								double Fy = 0.0;
								double Fu = 0.0;
								double EFy = 0.0;
								double EFu = 0.0;
								int SSType = 0;
								int SSHysType = 0;
								double StrainAtHardening = 0.0;
								double StrainUltimate = 0.0;
								bool UseCaltransSSDefaults = false;
								if (cSapModel_0.PropMaterial.GetORebar(text, ref Fy, ref Fu, ref EFy, ref EFu, ref SSType, ref SSHysType, ref StrainAtHardening, ref StrainUltimate, ref UseCaltransSSDefaults) == 0)
								{
									double num2 = Fy / 1000.0;
									double rs = b05F6bjIu0jYBC0XB7u3.Rs;
									double num3 = ((rs == 210.0) ? 240 : ((rs == 260.0) ? 300 : ((rs == 350.0) ? 400 : 500)));
									strengthValue = $"Fy={num2:F0} / Rs={rs:F0},Rsn={num3:F0}";
									if (Math.Abs(num2 - rs) >= 5.0 && !(Math.Abs(num2 - num3) < 5.0))
									{
										text2 = ((text2 == "Hop le") ? "Lech Fy" : (text2 + ", Lech Fy"));
										isValid = false;
									}
								}
								else
								{
									strengthValue = "Loi doc Fy/Fu";
									text2 = ((text2 == "Hop le") ? "Thieu Fy/Fu" : (text2 + ", Thieu Fy/Fu"));
									isValid = false;
								}
							}
							else
							{
								standardGrade = "Khong nhan dien";
								eValue = $"{E:N0} / -";
								wValue = $"{W:F2} / -";
								strengthValue = "-";
								text2 = "Khong map TCVN";
								isValid = false;
							}
						}
					}
					else
					{
						ConcreteGrade? concreteGrade = kIem9TEag8h(text);
						if (concreteGrade.HasValue)
						{
							standardGrade = concreteGrade.Value.ToString().Replace("_", ".");
							ConcreteProperties concrete = MaterialPropertyTables.GetConcrete(concreteGrade.Value);
							double num4 = concrete.Eb * 1000.0;
							eValue = $"{E:N0} / {num4:N0}";
							if (Math.Abs(E - num4) > num4 * 0.01)
							{
								text2 = "Lech E";
								isValid = false;
							}
							wValue = $"{W:F2} / 25.00";
							if (!(Math.Abs(W - 25.0) <= 1.0))
							{
								text2 = ((text2 == "Hop le") ? "Lech W" : (text2 + ", Lech W"));
								isValid = false;
							}
							double Fc = 0.0;
							bool IsLightweight = false;
							double FcsFactor = 0.0;
							int SSType2 = 0;
							int SSHysType2 = 0;
							double StrainAtFc = 0.0;
							double StrainUltimate2 = 0.0;
							double FinalSlope = 0.0;
							double FrictionAngle = 0.0;
							double DilatationalAngle = 0.0;
							if (cSapModel_0.PropMaterial.GetOConcrete_1(text, ref Fc, ref IsLightweight, ref FcsFactor, ref SSType2, ref SSHysType2, ref StrainAtFc, ref StrainUltimate2, ref FinalSlope, ref FrictionAngle, ref DilatationalAngle) != 0)
							{
								strengthValue = "Loi doc Fc";
								text2 = ((!(text2 == "Hop le")) ? (text2 + ", Thieu Fc") : "Thieu Fc");
								isValid = false;
							}
							else
							{
								double num5 = Fc / 1000.0;
								strengthValue = $"{num5:F1} / {concrete.Rbn:F1} (Rbn)";
								double num6 = (double)concreteGrade.Value;
								if (concreteGrade.Value == ConcreteGrade.B15)
								{
									num6 = 15.0;
								}
								else if (concreteGrade.Value == ConcreteGrade.B20)
								{
									num6 = 20.0;
								}
								else if (concreteGrade.Value != ConcreteGrade.B22_5)
								{
									if (concreteGrade.Value != ConcreteGrade.B25)
									{
										if (concreteGrade.Value != ConcreteGrade.B30)
										{
											if (concreteGrade.Value != ConcreteGrade.B35)
											{
												if (concreteGrade.Value != ConcreteGrade.B40)
												{
													if (concreteGrade.Value != ConcreteGrade.B45)
													{
														if (concreteGrade.Value != ConcreteGrade.B50)
														{
															if (concreteGrade.Value != ConcreteGrade.B55)
															{
																if (concreteGrade.Value == ConcreteGrade.B60)
																{
																	num6 = 60.0;
																}
															}
															else
															{
																num6 = 55.0;
															}
														}
														else
														{
															num6 = 50.0;
														}
													}
													else
													{
														num6 = 45.0;
													}
												}
												else
												{
													num6 = 40.0;
												}
											}
											else
											{
												num6 = 35.0;
											}
										}
										else
										{
											num6 = 30.0;
										}
									}
									else
									{
										num6 = 25.0;
									}
								}
								else
								{
									num6 = 22.5;
								}
								if (Math.Abs(num5 - concrete.Rbn) >= 0.5 && !(Math.Abs(num5 - concrete.Rb) < 0.5) && !(Math.Abs(num5 - num6) < 0.5))
								{
									text2 = ((text2 == "Hop le") ? "Lech Cuong do" : (text2 + ", Lech Cuong do"));
									isValid = false;
								}
							}
						}
						else
						{
							standardGrade = "Khong nhan dien";
							eValue = $"{E:N0} / -";
							wValue = $"{W:F2} / -";
							strengthValue = "-";
							text2 = "Khong map TCVN";
							isValid = false;
						}
					}
					list.Add(new MaterialGradeCheckItem
					{
						Name = text,
						Type = type,
						StandardGrade = standardGrade,
						EValue = eValue,
						WValue = wValue,
						StrengthValue = strengthValue,
						Status = text2,
						IsValid = isValid
					});
				}
			}
		}
		catch (Exception)
		{
		}
		EtabsMaterials = list;
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal static bool CmygRB6RFtvBo8AX0hwt()
	{
		return OWwClK6RA5QYapl4JNoe == null;
	}
}

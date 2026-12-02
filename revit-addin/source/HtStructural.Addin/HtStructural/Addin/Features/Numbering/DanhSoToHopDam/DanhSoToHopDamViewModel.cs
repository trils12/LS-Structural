using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Newtonsoft.Json;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Numbering.DanhSoToHopDam;

using Parameter = Autodesk.Revit.DB.Parameter;

public class DanhSoToHopDamViewModel : ObservableObject
{
	[CompilerGenerated]
	private Action? csOUrnNYn3Y;

	[CompilerGenerated]
	private Action? uiBUrsmyD5Y;

	[CompilerGenerated]
	private readonly ObservableCollection<ToHopDamPreviewItem> UdSUrHMWEeI = new ObservableCollection<ToHopDamPreviewItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> o7ZUrU1tEev = new ObservableCollection<string>();

	private string d5yUrLU9Ssu = "Mark";

	private string AfxUrCtD0PP = "{T}-D{P}{N}-{S}";

	private string eYrUriuItDy = "";

	private bool EVXUrekCQ3Y = true;

	private bool Hn0Url2DD6o = true;

	private bool kNtUrMu1oxk = true;

	private bool sbAUr99WOdZ = true;

	private bool KkEUrxs1lLe = true;

	private int vO7UrmjAImP = 1;

	private bool DUhUrjkTR8C = true;

	private double kaOUrNHJNZa = 1.0;

	private bool p5vUrcrBxKJ;

	private bool OnWUrTC4mbh = true;

	private bool D0yUr3IBVya = true;

	private bool j1vUrZokBrb = true;

	private bool jXIUrP5sPpm;

	private string KmEUrRNQCoe = "San sang";

	private bool V3xUrJNZuSk = true;

	private bool RJQUrDegT4o = true;

	private bool dEmUrbPAT4T = true;

	private int tRfUrvkOAE6;

	private int SlvUrBSUV7t;

	private int Mo1UrGgaXUG;

	private bool NofUrhRXCRE;

	private double e5YUrwNKulh;

	private double BcHUrQgXQty = 15000.0;

	[CompilerGenerated]
	private double z20Ur6iHv1E;

	[CompilerGenerated]
	private double tUMUrraj55y = 15000.0;

	[CompilerGenerated]
	private readonly ObservableCollection<BeamSectionFilterItem> dmBUrXIb6hc = new ObservableCollection<BeamSectionFilterItem>();

	[CompilerGenerated]
	private int X5oUr0l9Bh5;

	[CompilerGenerated]
	private int VThUr2lRSti;

	[CompilerGenerated]
	private readonly ICommand C2WUrfNuS6M;

	[CompilerGenerated]
	private readonly ICommand WoJUrIR4MA5;

	[CompilerGenerated]
	private readonly ICommand qgSUryaJn92;

	[CompilerGenerated]
	private readonly ICommand JgIUrSxrk4E;

	[CompilerGenerated]
	private readonly ICommand op3UrWbA34Q;

	[CompilerGenerated]
	private readonly ICommand HIiUr8EF64H;

	[CompilerGenerated]
	private readonly ICommand lZCUr5ulEpW;

	private string JEAUruA4pyX = "";

	private string fFwUr1E3n3q = "";

	private string JvuUr7vWMY0 = "Default";

	[CompilerGenerated]
	private readonly ObservableCollection<string> X5xUrOhDimv = new ObservableCollection<string>();

	[CompilerGenerated]
	private bool wiVUrqyEnYn;

	[CompilerGenerated]
	private readonly ICommand zF2UrgHLN9a;

	[CompilerGenerated]
	private readonly ICommand iSbUraL0K9x;

	[CompilerGenerated]
	private readonly ICommand GyJUrKNCF14;

	[CompilerGenerated]
	private readonly ICommand AdNUrEirTsT;

	[CompilerGenerated]
	private readonly ICommand IsuUr4xlJTM;

	[CompilerGenerated]
	private readonly ICommand GXlUroleLg7;

	[CompilerGenerated]
	private Action? BgnUrkABdZZ;

	private bool gd9UrAg1LoC;

	private static object HpNIWiwBw9BPYV4NZg3W;

	public Action? CloseAction
	{
		[CompilerGenerated]
		get
		{
			return csOUrnNYn3Y;
		}
		[CompilerGenerated]
		set
		{
			csOUrnNYn3Y = value;
		}
	}

	public Action? UpdatePreviewAction
	{
		[CompilerGenerated]
		get
		{
			return uiBUrsmyD5Y;
		}
		[CompilerGenerated]
		set
		{
			uiBUrsmyD5Y = value;
		}
	}

	public ObservableCollection<ToHopDamPreviewItem> PreviewBeams
	{
		[CompilerGenerated]
		get
		{
			return UdSUrHMWEeI;
		}
	}

	public ObservableCollection<string> AvailableParameters
	{
		[CompilerGenerated]
		get
		{
			return o7ZUrU1tEev;
		}
	}

	public string SelectedParameter
	{
		get
		{
			return d5yUrLU9Ssu;
		}
		set
		{
			if (d5yUrLU9Ssu != value)
			{
				d5yUrLU9Ssu = value;
				OnPropertyChanged("SelectedParameter");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public string NameFormat
	{
		get
		{
			return AfxUrCtD0PP;
		}
		set
		{
			if (AfxUrCtD0PP != value)
			{
				AfxUrCtD0PP = value;
				OnPropertyChanged("NameFormat");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public string LevelPrefix
	{
		get
		{
			return eYrUriuItDy;
		}
		set
		{
			if (eYrUriuItDy != value)
			{
				eYrUriuItDy = value;
				OnPropertyChanged("LevelPrefix");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool SeparateByDirection
	{
		get
		{
			return EVXUrekCQ3Y;
		}
		set
		{
			if (EVXUrekCQ3Y != value)
			{
				EVXUrekCQ3Y = value;
				OnPropertyChanged("SeparateByDirection");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool GroupContinuousBeams
	{
		get
		{
			return Hn0Url2DD6o;
		}
		set
		{
			if (Hn0Url2DD6o != value)
			{
				Hn0Url2DD6o = value;
				OnPropertyChanged("GroupContinuousBeams");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool UniqueNamePerBeam
	{
		get
		{
			return kNtUrMu1oxk;
		}
		set
		{
			if (kNtUrMu1oxk != value)
			{
				kNtUrMu1oxk = value;
				OnPropertyChanged("UniqueNamePerBeam");
				OnPropertyChanged("OnlyIndexIfMultiSpan");
				OnPropertyChanged("GroupSegmentsByOldMark");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool OnlyIndexIfMultiSpan
	{
		get
		{
			return sbAUr99WOdZ;
		}
		set
		{
			if (sbAUr99WOdZ != value)
			{
				sbAUr99WOdZ = value;
				OnPropertyChanged("OnlyIndexIfMultiSpan");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool GroupSegmentsByOldMark
	{
		get
		{
			return KkEUrxs1lLe;
		}
		set
		{
			if (KkEUrxs1lLe != value)
			{
				KkEUrxs1lLe = value;
				OnPropertyChanged("GroupSegmentsByOldMark");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public int StartNumber
	{
		get
		{
			return vO7UrmjAImP;
		}
		set
		{
			if (vO7UrmjAImP != value)
			{
				vO7UrmjAImP = value;
				OnPropertyChanged("StartNumber");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool GroupIdenticalBeams
	{
		get
		{
			return DUhUrjkTR8C;
		}
		set
		{
			if (DUhUrjkTR8C != value)
			{
				DUhUrjkTR8C = value;
				OnPropertyChanged("GroupIdenticalBeams");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public double GeometryTolerance
	{
		get
		{
			return kaOUrNHJNZa;
		}
		set
		{
			if (kaOUrNHJNZa != value)
			{
				kaOUrNHJNZa = value;
				OnPropertyChanged("GeometryTolerance");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool CheckBaseLength
	{
		get
		{
			return p5vUrcrBxKJ;
		}
		set
		{
			if (p5vUrcrBxKJ != value)
			{
				p5vUrcrBxKJ = value;
				OnPropertyChanged("CheckBaseLength");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool CheckCutLength
	{
		get
		{
			return OnWUrTC4mbh;
		}
		set
		{
			if (OnWUrTC4mbh != value)
			{
				OnWUrTC4mbh = value;
				OnPropertyChanged("CheckCutLength");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool CheckVolume
	{
		get
		{
			return D0yUr3IBVya;
		}
		set
		{
			if (D0yUr3IBVya != value)
			{
				D0yUr3IBVya = value;
				OnPropertyChanged("CheckVolume");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool CheckSupportConditions
	{
		get
		{
			return j1vUrZokBrb;
		}
		set
		{
			if (j1vUrZokBrb != value)
			{
				j1vUrZokBrb = value;
				OnPropertyChanged("CheckSupportConditions");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool ColorizeBeamsByMark
	{
		get
		{
			return jXIUrP5sPpm;
		}
		set
		{
			if (jXIUrP5sPpm != value)
			{
				jXIUrP5sPpm = value;
				OnPropertyChanged("ColorizeBeamsByMark");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public string StatusText
	{
		get
		{
			return KmEUrRNQCoe;
		}
		set
		{
			KmEUrRNQCoe = value;
			OnPropertyChanged("StatusText");
		}
	}

	public bool FilterDirectionX
	{
		get
		{
			return V3xUrJNZuSk;
		}
		set
		{
			if (V3xUrJNZuSk != value)
			{
				V3xUrJNZuSk = value;
				OnPropertyChanged("FilterDirectionX");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool FilterDirectionY
	{
		get
		{
			return RJQUrDegT4o;
		}
		set
		{
			if (RJQUrDegT4o != value)
			{
				RJQUrDegT4o = value;
				OnPropertyChanged("FilterDirectionY");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public bool FilterDirectionSkew
	{
		get
		{
			return dEmUrbPAT4T;
		}
		set
		{
			if (dEmUrbPAT4T != value)
			{
				dEmUrbPAT4T = value;
				OnPropertyChanged("FilterDirectionSkew");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public int CountDirectionX
	{
		get
		{
			return tRfUrvkOAE6;
		}
		set
		{
			tRfUrvkOAE6 = value;
			OnPropertyChanged("CountDirectionX");
			OnPropertyChanged("DirectionXText");
		}
	}

	public int CountDirectionY
	{
		get
		{
			return SlvUrBSUV7t;
		}
		set
		{
			SlvUrBSUV7t = value;
			OnPropertyChanged("CountDirectionY");
			OnPropertyChanged("DirectionYText");
		}
	}

	public int CountDirectionSkew
	{
		get
		{
			return Mo1UrGgaXUG;
		}
		set
		{
			Mo1UrGgaXUG = value;
			OnPropertyChanged("CountDirectionSkew");
			OnPropertyChanged("DirectionSkewText");
		}
	}

	public string DirectionXText => $"Phương X ({CountDirectionX})";

	public string DirectionYText => $"Phương Y ({CountDirectionY})";

	public string DirectionSkewText => $"Xiên ({CountDirectionSkew})";

	public bool EnableLengthFilter
	{
		get
		{
			return NofUrhRXCRE;
		}
		set
		{
			if (NofUrhRXCRE != value)
			{
				NofUrhRXCRE = value;
				OnPropertyChanged("EnableLengthFilter");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public double MinLengthFilter
	{
		get
		{
			return e5YUrwNKulh;
		}
		set
		{
			if (e5YUrwNKulh != value)
			{
				e5YUrwNKulh = value;
				OnPropertyChanged("MinLengthFilter");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public double MaxLengthFilter
	{
		get
		{
			return BcHUrQgXQty;
		}
		set
		{
			if (BcHUrQgXQty != value)
			{
				BcHUrQgXQty = value;
				OnPropertyChanged("MaxLengthFilter");
				UpdatePreviewAction?.Invoke();
			}
		}
	}

	public double DetectedMinLength
	{
		[CompilerGenerated]
		get
		{
			return z20Ur6iHv1E;
		}
		[CompilerGenerated]
		set
		{
			z20Ur6iHv1E = value;
		}
	}

	public double DetectedMaxLength
	{
		[CompilerGenerated]
		get
		{
			return tUMUrraj55y;
		}
		[CompilerGenerated]
		set
		{
			tUMUrraj55y = value;
		}
	}

	public ObservableCollection<BeamSectionFilterItem> SectionTypeFilters
	{
		[CompilerGenerated]
		get
		{
			return dmBUrXIb6hc;
		}
	}

	public int TotalBeamCount
	{
		[CompilerGenerated]
		get
		{
			return X5oUr0l9Bh5;
		}
		[CompilerGenerated]
		set
		{
			X5oUr0l9Bh5 = value;
		}
	}

	public int FilteredBeamCount
	{
		[CompilerGenerated]
		get
		{
			return VThUr2lRSti;
		}
		[CompilerGenerated]
		set
		{
			VThUr2lRSti = value;
		}
	}

	public string FilterStatsText => $"{FilteredBeamCount}/{TotalBeamCount} dầm";

	public string TypeFilterSummaryText
	{
		get
		{
			int value = Enumerable.Count(SectionTypeFilters, (BeamSectionFilterItem x) => x.IsChecked);
			return $"{value}/{SectionTypeFilters.Count}";
		}
	}

	public ICommand SelectAllDirectionsCommand
	{
		[CompilerGenerated]
		get
		{
			return C2WUrfNuS6M;
		}
	}

	public ICommand SelectOnlyDirectionXCommand
	{
		[CompilerGenerated]
		get
		{
			return WoJUrIR4MA5;
		}
	}

	public ICommand SelectOnlyDirectionYCommand
	{
		[CompilerGenerated]
		get
		{
			return qgSUryaJn92;
		}
	}

	public ICommand SelectOnlyDirectionSkewCommand
	{
		[CompilerGenerated]
		get
		{
			return JgIUrSxrk4E;
		}
	}

	public ICommand ResetLengthRangeCommand
	{
		[CompilerGenerated]
		get
		{
			return op3UrWbA34Q;
		}
	}

	public ICommand SelectAllSectionTypesCommand
	{
		[CompilerGenerated]
		get
		{
			return HIiUr8EF64H;
		}
	}

	public ICommand DeselectAllSectionTypesCommand
	{
		[CompilerGenerated]
		get
		{
			return lZCUr5ulEpW;
		}
	}

	public string ConfigFolderPath
	{
		get
		{
			return JEAUruA4pyX;
		}
		set
		{
			if (JEAUruA4pyX != value)
			{
				JEAUruA4pyX = value;
				OnPropertyChanged("ConfigFolderPath");
				A3kU61ckEeS();
			}
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return fFwUr1E3n3q;
		}
		set
		{
			if (fFwUr1E3n3q != value)
			{
				fFwUr1E3n3q = value;
				OnPropertyChanged("SelectedConfigName");
			}
		}
	}

	public string SelectedConfigItem
	{
		get
		{
			return JvuUr7vWMY0;
		}
		set
		{
			if (JvuUr7vWMY0 != value)
			{
				JvuUr7vWMY0 = value;
				OnPropertyChanged("SelectedConfigItem");
				if (!gd9UrAg1LoC)
				{
					Y6hU6g76g4W();
				}
			}
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		[CompilerGenerated]
		get
		{
			return X5xUrOhDimv;
		}
	}

	public bool IsApplied
	{
		[CompilerGenerated]
		get
		{
			return wiVUrqyEnYn;
		}
		[CompilerGenerated]
		private set
		{
			wiVUrqyEnYn = value;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return zF2UrgHLN9a;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return iSbUraL0K9x;
		}
	}

	public ICommand BrowseConfigFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return GyJUrKNCF14;
		}
	}

	public ICommand SaveConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return AdNUrEirTsT;
		}
	}

	public ICommand DeleteConfigCommand
	{
		[CompilerGenerated]
		get
		{
			return IsuUr4xlJTM;
		}
	}

	public ICommand ResetColorsCommand
	{
		[CompilerGenerated]
		get
		{
			return GXlUroleLg7;
		}
	}

	public Action? ResetColorsAction
	{
		[CompilerGenerated]
		get
		{
			return BgnUrkABdZZ;
		}
		[CompilerGenerated]
		set
		{
			BgnUrkABdZZ = value;
		}
	}

	public void JslU6fqFMnX(List<FamilyInstance> list_0)
	{
		HashSet<string> hashSet = new HashSet<string>();
		hashSet.Add("Mark");
		if (list_0 != null && list_0.Count > 0)
		{
			foreach (Parameter parameter in list_0[0].Parameters)
			{
				if (parameter.StorageType == StorageType.String && !parameter.IsReadOnly)
				{
					hashSet.Add(parameter.Definition.Name);
				}
			}
		}
		AvailableParameters.Clear();
		foreach (string item in hashSet.OrderBy((string s) => s))
		{
			AvailableParameters.Add(item);
		}
		if (!AvailableParameters.Contains(SelectedParameter))
		{
			SelectedParameter = "Mark";
		}
	}

	public bool o9rU6IuIVS2(string string_6)
	{
		if (SectionTypeFilters.Count == 0)
		{
			return true;
		}
		return SectionTypeFilters.FirstOrDefault((BeamSectionFilterItem x) => x.SectionName == string_6)?.IsChecked ?? true;
	}

	public void xcRU6yK1lMe(List<FamilyInstance> list_0, Document document_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		TotalBeamCount = list_0.Count;
		FilteredBeamCount = list_0.Count;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		double num4 = double.MaxValue;
		double num5 = double.MinValue;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (FamilyInstance item in list_0)
		{
			LocationCurve locationCurve = item.Location as LocationCurve;
			if (locationCurve?.Curve != null)
			{
				XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
				double num6 = (locationCurve.Curve.GetEndPoint(1) - endPoint).Normalize().AngleTo(XYZ.BasisX);
				if (!(num6 <= Math.PI / 2.0))
				{
					num6 = Math.PI - num6;
				}
				if (num6 >= Math.PI / 6.0)
				{
					if (num6 <= Math.PI / 3.0)
					{
						num3++;
					}
					else
					{
						num2++;
					}
				}
				else
				{
					num++;
				}
				double num7 = 0.0;
				Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.STRUCTURAL_FRAME_CUT_LENGTH);
				num7 = ((parameter != null) ? UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters) : UnitUtils.ConvertFromInternalUnits(locationCurve.Curve.Length, UnitTypeId.Millimeters));
				if (!(num7 >= num4))
				{
					num4 = num7;
				}
				if (num7 > num5)
				{
					num5 = num7;
				}
			}
			string key = ((item.Symbol == null) ? "Unknown" : item.Symbol.Name);
			if (!dictionary.ContainsKey(key))
			{
				dictionary[key] = 1;
			}
			else
			{
				dictionary[key]++;
			}
		}
		CountDirectionX = num;
		CountDirectionY = num2;
		CountDirectionSkew = num3;
		if (num4 == double.MaxValue)
		{
			num4 = 0.0;
		}
		if (num5 == double.MinValue)
		{
			num5 = 15000.0;
		}
		DetectedMinLength = Math.Floor(num4);
		DetectedMaxLength = Math.Ceiling(num5);
		MinLengthFilter = DetectedMinLength;
		MaxLengthFilter = DetectedMaxLength;
		SectionTypeFilters.Clear();
		foreach (KeyValuePair<string, int> item2 in dictionary.OrderBy((KeyValuePair<string, int> x) => x.Key))
		{
			SectionTypeFilters.Add(new BeamSectionFilterItem
			{
				SectionName = item2.Key,
				BeamCount = item2.Value,
				IsChecked = true,
				OnChanged = () =>
				{
					OnPropertyChanged("TypeFilterSummaryText");
					UpdatePreviewAction?.Invoke();
				}
			});
		}
		OnPropertyChanged("TypeFilterSummaryText");
		OnPropertyChanged("FilterStatsText");
	}

	public DanhSoToHopDamViewModel()
	{
		zF2UrgHLN9a = new DanhSoToHopDamRelayCommand((object object_2) =>
		{
			Apply();
		});
		iSbUraL0K9x = new DanhSoToHopDamRelayCommand((object object_2) =>
		{
			Cancel();
		});
		GyJUrKNCF14 = new DanhSoToHopDamRelayCommand((object object_2) =>
		{
			DCBU67DYVQg();
		});
		AdNUrEirTsT = new DanhSoToHopDamRelayCommand((object object_2) =>
		{
			fMlU6OPL9Zi();
		});
		IsuUr4xlJTM = new DanhSoToHopDamRelayCommand((object object_2) =>
		{
			NNaU6qZFFcH();
		});
		GXlUroleLg7 = new DanhSoToHopDamRelayCommand((object object_2) =>
		{
			ResetColorsAction?.Invoke();
		});
		C2WUrfNuS6M = new DanhSoToHopDamRelayCommand((object object_2) =>
		{
			V3xUrJNZuSk = true;
			RJQUrDegT4o = true;
			dEmUrbPAT4T = true;
			OnPropertyChanged("FilterDirectionX");
			OnPropertyChanged("FilterDirectionY");
			OnPropertyChanged("FilterDirectionSkew");
			UpdatePreviewAction?.Invoke();
		});
		WoJUrIR4MA5 = new DanhSoToHopDamRelayCommand((object object_2) =>
		{
			V3xUrJNZuSk = true;
			RJQUrDegT4o = false;
			dEmUrbPAT4T = false;
			OnPropertyChanged("FilterDirectionX");
			OnPropertyChanged("FilterDirectionY");
			OnPropertyChanged("FilterDirectionSkew");
			UpdatePreviewAction?.Invoke();
		});
		qgSUryaJn92 = new DanhSoToHopDamRelayCommand((object object_2) =>
		{
			V3xUrJNZuSk = false;
			RJQUrDegT4o = true;
			dEmUrbPAT4T = false;
			OnPropertyChanged("FilterDirectionX");
			OnPropertyChanged("FilterDirectionY");
			OnPropertyChanged("FilterDirectionSkew");
			UpdatePreviewAction?.Invoke();
		});
		JgIUrSxrk4E = new DanhSoToHopDamRelayCommand((object object_2) =>
		{
			V3xUrJNZuSk = false;
			RJQUrDegT4o = false;
			dEmUrbPAT4T = true;
			OnPropertyChanged("FilterDirectionX");
			OnPropertyChanged("FilterDirectionY");
			OnPropertyChanged("FilterDirectionSkew");
			UpdatePreviewAction?.Invoke();
		});
		op3UrWbA34Q = new DanhSoToHopDamRelayCommand((object object_2) =>
		{
			MinLengthFilter = DetectedMinLength;
			MaxLengthFilter = DetectedMaxLength;
		});
		HIiUr8EF64H = new DanhSoToHopDamRelayCommand((object object_2) =>
		{
			foreach (BeamSectionFilterItem sectionTypeFilter in SectionTypeFilters)
			{
				sectionTypeFilter.IsChecked = true;
			}
			OnPropertyChanged("TypeFilterSummaryText");
			UpdatePreviewAction?.Invoke();
		});
		lZCUr5ulEpW = new DanhSoToHopDamRelayCommand((object object_2) =>
		{
			foreach (BeamSectionFilterItem sectionTypeFilter2 in SectionTypeFilters)
			{
				sectionTypeFilter2.IsChecked = false;
			}
			OnPropertyChanged("TypeFilterSummaryText");
			UpdatePreviewAction?.Invoke();
		});
		woOU6W2AdDI();
		A3kU61ckEeS();
		Y6hU6g76g4W();
	}

	private void Apply()
	{
		IsApplied = true;
		CloseAction?.Invoke();
	}

	private void Cancel()
	{
		IsApplied = false;
		CloseAction?.Invoke();
	}

	private string YPCU6S3j46A()
	{
		string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "DanhSoToHopDam");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return Path.Combine(text, "global.json");
	}

	private void woOU6W2AdDI()
	{
		try
		{
			string path = YPCU6S3j46A();
			if (File.Exists(path))
			{
				GlobalConfig globalConfig = JsonConvert.DeserializeObject<GlobalConfig>(File.ReadAllText(path));
				if (globalConfig != null && !string.IsNullOrEmpty(globalConfig.ConfigFolderPath) && Directory.Exists(globalConfig.ConfigFolderPath))
				{
					JEAUruA4pyX = globalConfig.ConfigFolderPath;
					return;
				}
			}
		}
		catch
		{
		}
		ConfigFolderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "DanhSoToHopDam");
	}

	private void ym3U68TZCb6()
	{
		try
		{
			string contents = JsonConvert.SerializeObject(new GlobalConfig
			{
				ConfigFolderPath = ConfigFolderPath
			}, Formatting.Indented);
			File.WriteAllText(YPCU6S3j46A(), contents);
		}
		catch
		{
		}
	}

	private string mjvU65FOI5g()
	{
		if (string.IsNullOrEmpty(ConfigFolderPath) || !Directory.Exists(ConfigFolderPath))
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HT-Structural", "DanhSoToHopDam");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			return text;
		}
		return ConfigFolderPath;
	}

	private string adKU6uIbUG6(string string_6)
	{
		if (string.IsNullOrEmpty(string_6))
		{
			string_6 = "Default";
		}
		return Path.Combine(mjvU65FOI5g(), string_6 + ".json");
	}

	private void A3kU61ckEeS()
	{
		gd9UrAg1LoC = true;
		try
		{
			string selectedConfigItem = SelectedConfigItem;
			SavedConfigs.Clear();
			string path = mjvU65FOI5g();
			if (Directory.Exists(path))
			{
				string[] files = Directory.GetFiles(path, "*.json");
				for (int i = 0; i < files.Length; i++)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(files[i]);
					if (fileNameWithoutExtension != "global")
					{
						SavedConfigs.Add(fileNameWithoutExtension);
					}
				}
			}
			if (!SavedConfigs.Contains("Default"))
			{
				SavedConfigs.Insert(0, "Default");
			}
			if (!string.IsNullOrEmpty(selectedConfigItem) && SavedConfigs.Contains(selectedConfigItem))
			{
				SelectedConfigItem = selectedConfigItem;
			}
			else
			{
				SelectedConfigItem = "Default";
			}
		}
		finally
		{
			gd9UrAg1LoC = false;
		}
	}

	private void DCBU67DYVQg()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.SelectedPath = ConfigFolderPath;
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			ConfigFolderPath = folderBrowserDialog.SelectedPath;
			ym3U68TZCb6();
		}
	}

	private void fMlU6OPL9Zi()
	{
		if (!string.IsNullOrEmpty(SelectedConfigName))
		{
			if (!SelectedConfigName.Equals("global", StringComparison.OrdinalIgnoreCase))
			{
				DanhSoToHopDamSettings value = new DanhSoToHopDamSettings
				{
					NameFormat = NameFormat,
					LevelPrefix = LevelPrefix,
					SeparateByDirection = SeparateByDirection,
					GroupContinuousBeams = GroupContinuousBeams,
					UniqueNamePerBeam = UniqueNamePerBeam,
					OnlyIndexIfMultiSpan = OnlyIndexIfMultiSpan,
					GroupSegmentsByOldMark = GroupSegmentsByOldMark,
					SelectedParameter = SelectedParameter,
					StartNumber = StartNumber,
					GroupIdenticalBeams = GroupIdenticalBeams,
					GeometryTolerance = GeometryTolerance,
					CheckBaseLength = CheckBaseLength,
					CheckCutLength = CheckCutLength,
					CheckVolume = CheckVolume,
					CheckSupportConditions = CheckSupportConditions,
					ColorizeBeamsByMark = ColorizeBeamsByMark,
					FilterDirectionX = FilterDirectionX,
					FilterDirectionY = FilterDirectionY,
					FilterDirectionSkew = FilterDirectionSkew,
					EnableLengthFilter = EnableLengthFilter,
					MinLengthFilter = MinLengthFilter,
					MaxLengthFilter = MaxLengthFilter
				};
				try
				{
					string path = adKU6uIbUG6(SelectedConfigName);
					string contents = JsonConvert.SerializeObject(value, Formatting.Indented);
					File.WriteAllText(path, contents, Encoding.UTF8);
					if (!SavedConfigs.Contains(SelectedConfigName))
					{
						SavedConfigs.Add(SelectedConfigName);
					}
					gd9UrAg1LoC = true;
					SelectedConfigItem = SelectedConfigName;
					gd9UrAg1LoC = false;
					Autodesk.Revit.UI.TaskDialog.Show("Hoan tat", "Da luu cau hinh '" + SelectedConfigName + "' thanh cong!");
					return;
				}
				catch (Exception ex)
				{
					Autodesk.Revit.UI.TaskDialog.Show("Loi", "Khong the luu cau hinh: " + ex.Message);
					return;
				}
			}
			Autodesk.Revit.UI.TaskDialog.Show("Thong bao", "Khong the luu ten cau hinh la 'global'!");
		}
		else
		{
			Autodesk.Revit.UI.TaskDialog.Show("Thong bao", "Vui long nhap ten cau hinh de luu!");
		}
	}

	private void NNaU6qZFFcH()
	{
		if (string.IsNullOrEmpty(SelectedConfigItem) || SelectedConfigItem == "Default")
		{
			Autodesk.Revit.UI.TaskDialog.Show("Canh bao", "Khong the xoa cau hinh mac dinh (Default)!");
			return;
		}
		string path = adKU6uIbUG6(SelectedConfigItem);
		if (!File.Exists(path) || Autodesk.Revit.UI.TaskDialog.Show("Xac nhan", "Bạn co chac chan muon xoa cau hinh '" + SelectedConfigItem + "' khong?", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) != TaskDialogResult.Yes)
		{
			return;
		}
		try
		{
			File.Delete(path);
			string selectedConfigItem = SelectedConfigItem;
			A3kU61ckEeS();
			SelectedConfigName = "";
			Autodesk.Revit.UI.TaskDialog.Show("Hoan tat", "Da xoa cau hinh '" + selectedConfigItem + "'!");
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Loi", "Khong the xoa file cau hinh: " + ex.Message);
		}
	}

	private void Y6hU6g76g4W()
	{
		try
		{
			string path = adKU6uIbUG6(SelectedConfigItem);
			if (!File.Exists(path))
			{
				if (SelectedConfigItem == "Default")
				{
					AfxUrCtD0PP = "{T}-D{P}{N}-{S}";
					eYrUriuItDy = "";
					EVXUrekCQ3Y = true;
					Hn0Url2DD6o = true;
					kNtUrMu1oxk = true;
					sbAUr99WOdZ = true;
					KkEUrxs1lLe = true;
					d5yUrLU9Ssu = "Mark";
					vO7UrmjAImP = 1;
					DUhUrjkTR8C = true;
					kaOUrNHJNZa = 1.0;
					p5vUrcrBxKJ = false;
					OnWUrTC4mbh = true;
					D0yUr3IBVya = true;
					j1vUrZokBrb = true;
					jXIUrP5sPpm = false;
					V3xUrJNZuSk = true;
					RJQUrDegT4o = true;
					dEmUrbPAT4T = true;
					NofUrhRXCRE = false;
					OnPropertyChanged("NameFormat");
					OnPropertyChanged("LevelPrefix");
					OnPropertyChanged("SeparateByDirection");
					OnPropertyChanged("GroupContinuousBeams");
					OnPropertyChanged("UniqueNamePerBeam");
					OnPropertyChanged("OnlyIndexIfMultiSpan");
					OnPropertyChanged("GroupSegmentsByOldMark");
					OnPropertyChanged("SelectedParameter");
					OnPropertyChanged("StartNumber");
					OnPropertyChanged("GroupIdenticalBeams");
					OnPropertyChanged("GeometryTolerance");
					OnPropertyChanged("CheckBaseLength");
					OnPropertyChanged("CheckCutLength");
					OnPropertyChanged("CheckVolume");
					OnPropertyChanged("CheckSupportConditions");
					OnPropertyChanged("ColorizeBeamsByMark");
					OnPropertyChanged("FilterDirectionX");
					OnPropertyChanged("FilterDirectionY");
					OnPropertyChanged("FilterDirectionSkew");
					OnPropertyChanged("EnableLengthFilter");
					UpdatePreviewAction?.Invoke();
				}
				return;
			}
			DanhSoToHopDamSettings danhSoToHopDamSettings = JsonConvert.DeserializeObject<DanhSoToHopDamSettings>(File.ReadAllText(path, Encoding.UTF8));
			if (danhSoToHopDamSettings != null)
			{
				AfxUrCtD0PP = danhSoToHopDamSettings.NameFormat;
				eYrUriuItDy = danhSoToHopDamSettings.LevelPrefix;
				EVXUrekCQ3Y = danhSoToHopDamSettings.SeparateByDirection;
				Hn0Url2DD6o = danhSoToHopDamSettings.GroupContinuousBeams;
				kNtUrMu1oxk = danhSoToHopDamSettings.UniqueNamePerBeam;
				sbAUr99WOdZ = danhSoToHopDamSettings.OnlyIndexIfMultiSpan;
				KkEUrxs1lLe = danhSoToHopDamSettings.GroupSegmentsByOldMark;
				d5yUrLU9Ssu = danhSoToHopDamSettings.SelectedParameter ?? "Mark";
				vO7UrmjAImP = danhSoToHopDamSettings.StartNumber;
				DUhUrjkTR8C = danhSoToHopDamSettings.GroupIdenticalBeams;
				kaOUrNHJNZa = danhSoToHopDamSettings.GeometryTolerance;
				p5vUrcrBxKJ = danhSoToHopDamSettings.CheckBaseLength;
				OnWUrTC4mbh = danhSoToHopDamSettings.CheckCutLength;
				D0yUr3IBVya = danhSoToHopDamSettings.CheckVolume;
				j1vUrZokBrb = danhSoToHopDamSettings.CheckSupportConditions;
				jXIUrP5sPpm = danhSoToHopDamSettings.ColorizeBeamsByMark;
				V3xUrJNZuSk = danhSoToHopDamSettings.FilterDirectionX;
				RJQUrDegT4o = danhSoToHopDamSettings.FilterDirectionY;
				dEmUrbPAT4T = danhSoToHopDamSettings.FilterDirectionSkew;
				NofUrhRXCRE = danhSoToHopDamSettings.EnableLengthFilter;
				if (danhSoToHopDamSettings.MinLengthFilter > 0.0)
				{
					e5YUrwNKulh = danhSoToHopDamSettings.MinLengthFilter;
				}
				if (!(danhSoToHopDamSettings.MaxLengthFilter <= 0.0))
				{
					BcHUrQgXQty = danhSoToHopDamSettings.MaxLengthFilter;
				}
				OnPropertyChanged("NameFormat");
				OnPropertyChanged("LevelPrefix");
				OnPropertyChanged("SeparateByDirection");
				OnPropertyChanged("GroupContinuousBeams");
				OnPropertyChanged("UniqueNamePerBeam");
				OnPropertyChanged("OnlyIndexIfMultiSpan");
				OnPropertyChanged("GroupSegmentsByOldMark");
				OnPropertyChanged("SelectedParameter");
				OnPropertyChanged("StartNumber");
				OnPropertyChanged("GroupIdenticalBeams");
				OnPropertyChanged("GeometryTolerance");
				OnPropertyChanged("CheckBaseLength");
				OnPropertyChanged("CheckCutLength");
				OnPropertyChanged("CheckVolume");
				OnPropertyChanged("CheckSupportConditions");
				OnPropertyChanged("ColorizeBeamsByMark");
				OnPropertyChanged("FilterDirectionX");
				OnPropertyChanged("FilterDirectionY");
				OnPropertyChanged("FilterDirectionSkew");
				OnPropertyChanged("EnableLengthFilter");
				OnPropertyChanged("MinLengthFilter");
				OnPropertyChanged("MaxLengthFilter");
				UpdatePreviewAction?.Invoke();
			}
		}
		catch (Exception ex)
		{
			Autodesk.Revit.UI.TaskDialog.Show("Loi", "Khong the load cau hinh: " + ex.Message);
		}
	}

	[CompilerGenerated]
	private void NQeU6acQgol()
	{
		OnPropertyChanged("TypeFilterSummaryText");
		UpdatePreviewAction?.Invoke();
	}

	[CompilerGenerated]
	private void atKU6K5WhXf(object object_2)
	{
		Apply();
	}

	[CompilerGenerated]
	private void xjeU6EvbU7S(object object_2)
	{
		Cancel();
	}

	[CompilerGenerated]
	private void kGVU64uM54Z(object object_2)
	{
		DCBU67DYVQg();
	}

	[CompilerGenerated]
	private void mhLU6oYx7Rn(object object_2)
	{
		fMlU6OPL9Zi();
	}

	[CompilerGenerated]
	private void kaxU6kTXa8J(object object_2)
	{
		NNaU6qZFFcH();
	}

	[CompilerGenerated]
	private void PylU6A9QkR7(object object_2)
	{
		ResetColorsAction?.Invoke();
	}

	[CompilerGenerated]
	private void FnGU6FypnUg(object object_2)
	{
		V3xUrJNZuSk = true;
		RJQUrDegT4o = true;
		dEmUrbPAT4T = true;
		OnPropertyChanged("FilterDirectionX");
		OnPropertyChanged("FilterDirectionY");
		OnPropertyChanged("FilterDirectionSkew");
		UpdatePreviewAction?.Invoke();
	}

	[CompilerGenerated]
	private void osTU6YqFWTK(object object_2)
	{
		V3xUrJNZuSk = true;
		RJQUrDegT4o = false;
		dEmUrbPAT4T = false;
		OnPropertyChanged("FilterDirectionX");
		OnPropertyChanged("FilterDirectionY");
		OnPropertyChanged("FilterDirectionSkew");
		UpdatePreviewAction?.Invoke();
	}

	[CompilerGenerated]
	private void A9LU6d6jqL7(object object_2)
	{
		V3xUrJNZuSk = false;
		RJQUrDegT4o = true;
		dEmUrbPAT4T = false;
		OnPropertyChanged("FilterDirectionX");
		OnPropertyChanged("FilterDirectionY");
		OnPropertyChanged("FilterDirectionSkew");
		UpdatePreviewAction?.Invoke();
	}

	[CompilerGenerated]
	private void zeVU6pZ29vH(object object_2)
	{
		V3xUrJNZuSk = false;
		RJQUrDegT4o = false;
		dEmUrbPAT4T = true;
		OnPropertyChanged("FilterDirectionX");
		OnPropertyChanged("FilterDirectionY");
		OnPropertyChanged("FilterDirectionSkew");
		UpdatePreviewAction?.Invoke();
	}

	[CompilerGenerated]
	private void GVFU6tWM7AW(object object_2)
	{
		MinLengthFilter = DetectedMinLength;
		MaxLengthFilter = DetectedMaxLength;
	}

	[CompilerGenerated]
	private void DdOU6ziaSVn(object object_2)
	{
		foreach (BeamSectionFilterItem sectionTypeFilter in SectionTypeFilters)
		{
			sectionTypeFilter.IsChecked = true;
		}
		OnPropertyChanged("TypeFilterSummaryText");
		UpdatePreviewAction?.Invoke();
	}

	[CompilerGenerated]
	private void bcyUrVV5ROA(object object_2)
	{
		foreach (BeamSectionFilterItem sectionTypeFilter in SectionTypeFilters)
		{
			sectionTypeFilter.IsChecked = false;
		}
		OnPropertyChanged("TypeFilterSummaryText");
		UpdatePreviewAction?.Invoke();
	}

	internal static bool TUwyKXwBQT2SJc8mgGTg()
	{
		return HpNIWiwBw9BPYV4NZg3W == null;
	}
}

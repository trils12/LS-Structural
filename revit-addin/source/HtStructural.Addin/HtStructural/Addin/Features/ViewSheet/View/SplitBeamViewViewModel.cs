using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Foundation.Detail;
using HtStructural.Addin.Features.ViewSheet.ViewArranger;

namespace HtStructural.Addin.Features.ViewSheet.View;

using Parameter = Autodesk.Revit.DB.Parameter;

using View = Autodesk.Revit.DB.View;
using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public class SplitBeamViewViewModel : ObservableObject
{
	private readonly Document os5LLRIhUO0;

	private readonly object EEYLLJy90um;

	private double E1PLLDmSSuh;

	private double HO8LLbCiupf;

	private string pa8LLvSRZIG;

	private FamilySymbol uZQLLBNhayA;

	[CompilerGenerated]
	private ObservableCollection<FamilySymbol> kMrLLG07wke;

	private double sGhLLhsQRue;

	private bool GDDLLwu3tVS;

	private bool DMcLLQMG1v7;

	[CompilerGenerated]
	private readonly ICommand cQ4LL6KWTE9;

	[CompilerGenerated]
	private readonly ICommand qnaLLrcw9bm;

	[CompilerGenerated]
	private Action IEYLLX0B86C;

	private readonly SplitBeamViewConfigStorage wr7LL05q1bc;

	[CompilerGenerated]
	private readonly ICommand qgPLL2p3tbE;

	private int pfELLfAyQEV;

	private double nbrLLIgqu2Z;

	[CompilerGenerated]
	private ObservableCollection<ElementDisplayItem<ViewSheet>> SpoLLyviMtv;

	private ElementDisplayItem<ViewSheet> UAKLLS84V0M;

	private static object r6MntqwX5C1r2lac214Q;

	public ObservableCollection<FamilySymbol> BreakLineFamilies
	{
		[CompilerGenerated]
		get
		{
			return kMrLLG07wke;
		}
		[CompilerGenerated]
		set
		{
			kMrLLG07wke = value;
		}
	}

	public double MaxSegmentLength
	{
		get
		{
			return E1PLLDmSSuh;
		}
		set
		{
			E1PLLDmSSuh = value;
			OnPropertyChanged("MaxSegmentLength");
		}
	}

	public double SplitOffset
	{
		get
		{
			return HO8LLbCiupf;
		}
		set
		{
			HO8LLbCiupf = value;
			OnPropertyChanged("SplitOffset");
		}
	}

	public double BreakLineExtension
	{
		get
		{
			return sGhLLhsQRue;
		}
		set
		{
			sGhLLhsQRue = value;
			OnPropertyChanged("BreakLineExtension");
		}
	}

	public bool IsSplitColumn
	{
		get
		{
			return GDDLLwu3tVS;
		}
		set
		{
			GDDLLwu3tVS = value;
			OnPropertyChanged("IsSplitColumn");
			auFLLjG2HNG();
		}
	}

	public bool UseMarkNaming
	{
		get
		{
			return DMcLLQMG1v7;
		}
		set
		{
			DMcLLQMG1v7 = value;
			OnPropertyChanged("UseMarkNaming");
			auFLLjG2HNG();
		}
	}

	public string NamingFormat
	{
		get
		{
			return pa8LLvSRZIG;
		}
		set
		{
			pa8LLvSRZIG = value;
			OnPropertyChanged("NamingFormat");
		}
	}

	public FamilySymbol SelectedBreakLine
	{
		get
		{
			return uZQLLBNhayA;
		}
		set
		{
			uZQLLBNhayA = value;
			OnPropertyChanged("SelectedBreakLine");
		}
	}

	public ICommand SplitCommand
	{
		[CompilerGenerated]
		get
		{
			return cQ4LL6KWTE9;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return qnaLLrcw9bm;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return IEYLLX0B86C;
		}
		[CompilerGenerated]
		set
		{
			IEYLLX0B86C = value;
		}
	}

	public ICommand OpenGuideImageCommand
	{
		[CompilerGenerated]
		get
		{
			return qgPLL2p3tbE;
		}
	}

	public int ViewScale => pfELLfAyQEV;

	public double SheetWidth
	{
		get
		{
			return nbrLLIgqu2Z;
		}
		set
		{
			nbrLLIgqu2Z = value;
			OnPropertyChanged("SheetWidth");
			gvWLL3ID2LO();
		}
	}

	public ObservableCollection<ElementDisplayItem<ViewSheet>> Sheets
	{
		[CompilerGenerated]
		get
		{
			return SpoLLyviMtv;
		}
		[CompilerGenerated]
		set
		{
			SpoLLyviMtv = value;
		}
	}

	public ElementDisplayItem<ViewSheet> SelectedSheet
	{
		get
		{
			return UAKLLS84V0M;
		}
		set
		{
			UAKLLS84V0M = value;
			OnPropertyChanged("SelectedSheet");
		}
	}

	private void auFLLjG2HNG()
	{
		if (!UseMarkNaming)
		{
			if (!IsSplitColumn)
			{
				NamingFormat = "{OriginalName} Đoạn {Index}-{Total}";
			}
			else
			{
				NamingFormat = "{OriginalName} ĐOẠN {Index}-{Total}";
			}
		}
		else if (IsSplitColumn)
		{
			NamingFormat = "CHI TIẾT CỘT {Mark} - ĐOẠN {Index}-{Total}";
		}
		else
		{
			NamingFormat = "CHI TIẾT DẦM {Mark} - ĐOẠN {Index}-{Total}";
		}
	}

	public SplitBeamViewViewModel(Document document_1, View view_0)
	{
		os5LLRIhUO0 = document_1;
		EEYLLJy90um = view_0;
		wr7LL05q1bc = new SplitBeamViewConfigStorage();
		SplitBeamViewSettings YxaPZ2YV0g6 = wr7LL05q1bc.Load();
		pfELLfAyQEV = view_0.Scale;
		SheetWidth = YxaPZ2YV0g6.SheetWidth;
		SplitOffset = YxaPZ2YV0g6.SplitOffset;
		BreakLineExtension = YxaPZ2YV0g6.BreakLineExtension;
		NamingFormat = YxaPZ2YV0g6.NamingFormat;
		List<FamilySymbol> list = (from FamilySymbol x in new FilteredElementCollector(document_1).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_DetailComponents)
			where x.Name.Contains("Break") || x.FamilyName.Contains("Break") || x.Name.Contains("Net ngat")
			select x).ToList();
		BreakLineFamilies = new ObservableCollection<FamilySymbol>(list);
		if (BreakLineFamilies.Any())
		{
			if (!string.IsNullOrEmpty(YxaPZ2YV0g6.BreakLineFamilyName))
			{
				SelectedBreakLine = BreakLineFamilies.FirstOrDefault((FamilySymbol x) => x.Name == YxaPZ2YV0g6.BreakLineFamilyName);
			}
			if (SelectedBreakLine == null)
			{
				SelectedBreakLine = BreakLineFamilies.First();
			}
		}
		GYlLLTZ2965();
		cQ4LL6KWTE9 = new RelayCommand(SvOLLZORDZm);
		qnaLLrcw9bm = new RelayCommand(pgwLLc9CK3q);
		qgPLL2p3tbE = new RelayCommand(JiZLLNlqml7);
	}

	private void JiZLLNlqml7(object object_3)
	{
		try
		{
			string text = Path.Combine(Path.GetTempPath(), "ht_structural_split_guide_v3.png");
			Assembly assembly = typeof(SplitBeamViewViewModel).Assembly;
			string name = "HtStructural.Addin.Resources.Images.split_view_guide.png";
			using (Stream stream = assembly.GetManifestResourceStream(name))
			{
				if (stream == null)
				{
					string text2 = string.Join("\n", assembly.GetManifestResourceNames());
					TaskDialog.Show("Error", "Không tìm thấy Resource ảnh trong DLL.\nCác Resource hiện có:\n" + text2);
					return;
				}
				using FileStream destination = File.Create(text);
				stream.CopyTo(destination);
			}
			if (File.Exists(text))
			{
				Process.Start(new ProcessStartInfo(text)
				{
					UseShellExecute = true
				});
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void pgwLLc9CK3q(object object_3)
	{
		usGLLPauHf4();
		CloseAction?.Invoke();
	}

	private void GYlLLTZ2965()
	{
		List<ViewSheet> source = (from ViewSheet s in new FilteredElementCollector(os5LLRIhUO0).OfClass(typeof(ViewSheet))
			where !s.IsPlaceholder
			orderby s.SheetNumber
			select s).ToList();
		Sheets = new ObservableCollection<ElementDisplayItem<ViewSheet>>(source.Select((ViewSheet s) => new ElementDisplayItem<ViewSheet>(s.SheetNumber + " - " + s.Name, s)));
		Parameter parameter = ((Element)EEYLLJy90um).get_Parameter(BuiltInParameter.VIEWPORT_SHEET_NUMBER);
		if (parameter != null && !string.IsNullOrEmpty(parameter.AsString()))
		{
			string swRPZInskP1 = parameter.AsString();
			SelectedSheet = Sheets.FirstOrDefault((ElementDisplayItem<ViewSheet> s) => s.Element.SheetNumber == swRPZInskP1);
		}
	}

	private void gvWLL3ID2LO()
	{
		MaxSegmentLength = SheetWidth * (double)ViewScale;
	}

	private void SvOLLZORDZm(object object_3)
	{
		try
		{
			BeamViewSplitter beamViewSplitter2 = new BeamViewSplitter(os5LLRIhUO0);
			List<ElementId> list = beamViewSplitter2.rE1LUd0SZ64((View)EEYLLJy90um, MaxSegmentLength, SplitOffset, BreakLineExtension, SelectedBreakLine, NamingFormat, IsSplitColumn);
			if (list == null || !list.Any())
			{
				TaskDialog.Show("Thông báo", "Chiều dài View hiện tại nhỏ hơn chiều dài phân đoạn, không cần chia.");
			}
			if (SelectedSheet != null && list.Any())
			{
				beamViewSplitter2.rhuLLHGchoZ((View)EEYLLJy90um, SelectedSheet.Element, list, IsSplitColumn);
			}
			usGLLPauHf4();
			CloseAction?.Invoke();
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", ex.Message);
		}
	}

	private void usGLLPauHf4()
	{
		SplitBeamViewSettings splitBeamViewSettings = new SplitBeamViewSettings
		{
			SheetWidth = SheetWidth,
			SplitOffset = SplitOffset,
			BreakLineExtension = BreakLineExtension,
			NamingFormat = NamingFormat
		};
		FamilySymbol selectedBreakLine = SelectedBreakLine;
		object obj;
		if (selectedBreakLine == null)
		{
			obj = null;
		}
		else
		{
			obj = selectedBreakLine.Name;
			if (obj != null)
			{
				goto IL_0051;
			}
		}
		obj = string.Empty;
		goto IL_0051;
		IL_0051:
		splitBeamViewSettings.BreakLineFamilyName = (string)obj;
		SplitBeamViewSettings settings = splitBeamViewSettings;
		wr7LL05q1bc.Save(settings);
	}

	internal static bool Lg9HNEwXuY25Au0DvlmN()
	{
		return r6MntqwX5C1r2lac214Q == null;
	}
}

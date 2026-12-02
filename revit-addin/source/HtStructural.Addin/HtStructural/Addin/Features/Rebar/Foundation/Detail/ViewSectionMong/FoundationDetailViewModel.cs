using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Foundation.Detail.ViewSectionMong;

using Parameter = Autodesk.Revit.DB.Parameter;

public class FoundationDetailViewModel : ObservableObject
{
	private readonly UIDocument o7KiNq34E25;

	private readonly Document QuXiNgE9M2u;

	[CompilerGenerated]
	private readonly ObservableCollection<FoundationSectionItem> ofTiNaSK48h = new ObservableCollection<FoundationSectionItem>();

	private FoundationSectionItem bpSiNKR3Bbo;

	private double VKOiNEYRriJ = 500.0;

	private ObservableCollection<string> ARViN4hlX0u = new ObservableCollection<string>();

	private string MpqiNoSg6k9 = "Default";

	private int E12iNk6OTYI = 25;

	private int TB5iNAXlZMZ = 25;

	private string RCLiNFfufVM = string.Empty;

	private static object l1vppOQVTVnqUPfSRs0G;

	public ObservableCollection<FoundationSectionItem> Foundations
	{
		[CompilerGenerated]
		get
		{
			return ofTiNaSK48h;
		}
	}

	public FoundationSectionItem SelectedFoundation
	{
		get
		{
			return bpSiNKR3Bbo;
		}
		set
		{
			bpSiNKR3Bbo = value;
			OnPropertyChanged("SelectedFoundation");
		}
	}

	public double SectionCutOffset
	{
		get
		{
			return VKOiNEYRriJ;
		}
		set
		{
			VKOiNEYRriJ = value;
			OnPropertyChanged("SectionCutOffset");
		}
	}

	public ObservableCollection<string> SavedConfigs
	{
		get
		{
			return ARViN4hlX0u;
		}
		set
		{
			ARViN4hlX0u = value;
			OnPropertyChanged("SavedConfigs");
		}
	}

	public string SelectedConfigName
	{
		get
		{
			return MpqiNoSg6k9;
		}
		set
		{
			MpqiNoSg6k9 = value;
			OnPropertyChanged("SelectedConfigName");
		}
	}

	public int CalloutScale
	{
		get
		{
			return E12iNk6OTYI;
		}
		set
		{
			E12iNk6OTYI = value;
			OnPropertyChanged("CalloutScale");
		}
	}

	public int SectionScale
	{
		get
		{
			return TB5iNAXlZMZ;
		}
		set
		{
			TB5iNAXlZMZ = value;
			OnPropertyChanged("SectionScale");
		}
	}

	public string ConfigDirectory
	{
		get
		{
			return RCLiNFfufVM;
		}
		set
		{
			RCLiNFfufVM = value;
			OnPropertyChanged("ConfigDirectory");
		}
	}

	public FoundationDetailViewModel(UIDocument uidocument_1, List<Element> list_0)
	{
		o7KiNq34E25 = uidocument_1;
		QuXiNgE9M2u = uidocument_1.Document;
		BajiNOkAdds(list_0);
	}

	private void BajiNOkAdds(List<Element> list_0)
	{
		Foundations.Clear();
		foreach (IGrouping<string, Element> item2 in list_0.GroupBy((Element elem) =>
		{
			string text = string.Empty;
			Parameter parameter = elem.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter != null && parameter.HasValue)
			{
				text = parameter.AsString();
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				text = elem.Name;
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				text = $"ID_{elem.Id.bqynAg4Pog4()}";
			}
			return text;
		}))
		{
			Element element_ = item2.First();
			string key = item2.Key;
			FoundationSectionItem item = new FoundationSectionItem(element_, key, QuXiNgE9M2u);
			Foundations.Add(item);
		}
		if (Foundations.Any())
		{
			SelectedFoundation = Foundations.First();
		}
	}

	internal static bool l2O75CQV3IxqaUOVf98Q()
	{
		return l1vppOQVTVnqUPfSRs0G == null;
	}
}

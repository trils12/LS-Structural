using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Rebar.Utility.Config;

public class BeamConfigItem : ObservableObject
{
	private BeamConfigRepository.BeamConfigData mwsei7lp2ut;

	private string iVneiOqIhjl;

	private string cakeiqN55lP;

	private static readonly Dictionary<BeamRebarType, int> MwUeignaraV;

	private static object FeO7YuQMk4iDHGewWQRX;

	public BeamConfigRepository.BeamConfigData OriginalData => mwsei7lp2ut;

	public string FullPath => cakeiqN55lP;

	public IEnumerable<RebarSetModel> SortedRebarSets
	{
		get
		{
			if (mwsei7lp2ut?.RebarSets != null)
			{
				return mwsei7lp2ut.RebarSets.OrderBy((RebarSetModel r) => MwUeignaraV.TryGetValue(r.Type, out var value) ? value : 999);
			}
			return Enumerable.Empty<RebarSetModel>();
		}
	}

	public string TopRebarSummary
	{
		get
		{
			if (mwsei7lp2ut.RebarSets != null)
			{
				List<string> values = (from r in mwsei7lp2ut.RebarSets
					where r.Type.ToString().Contains("Top")
					group r by r.Diameter into g
					select $"{g.Sum((RebarSetModel x) => x.Quantity)}D{g.Key}").ToList();
				return string.Join(" + ", values);
			}
			return "";
		}
	}

	public string BottomRebarSummary
	{
		get
		{
			if (mwsei7lp2ut.RebarSets != null)
			{
				List<string> values = (from r in mwsei7lp2ut.RebarSets
					where r.Type.ToString().Contains("Bottom")
					group r by r.Diameter into g
					select $"{g.Sum((RebarSetModel x) => x.Quantity)}D{g.Key}").ToList();
				return string.Join(" + ", values);
			}
			return "";
		}
	}

	public string StirrupSummary
	{
		get
		{
			if (mwsei7lp2ut.RebarSets == null)
			{
				return "";
			}
			List<string> values = mwsei7lp2ut.RebarSets.Where((RebarSetModel r) => r.Type.ToString().Contains("Stirrup")).Select((RebarSetModel s) =>
			{
				string text = (s.StirrupDist.ToString().Contains("Uniform") ? $"a{s.SpacingSupport}" : $"a{s.SpacingSupport}/{s.SpacingCenter}");
				return "D" + s.Diameter + text;
			}).Distinct()
				.ToList();
			return string.Join("; ", values);
		}
	}

	public string RelativePath
	{
		get
		{
			return iVneiOqIhjl;
		}
		set
		{
			iVneiOqIhjl = value;
			OnPropertyChanged("RelativePath");
		}
	}

	public string BeamMark
	{
		get
		{
			return Path.GetFileNameWithoutExtension(cakeiqN55lP);
		}
		set
		{
			OnPropertyChanged("BeamMark");
		}
	}

	public int SpanCount
	{
		get
		{
			return mwsei7lp2ut.SpanCount;
		}
		set
		{
			mwsei7lp2ut.SpanCount = value;
			OnPropertyChanged("SpanCount");
		}
	}

	public double BeamWidth
	{
		get
		{
			return mwsei7lp2ut.BeamWidth;
		}
		set
		{
			mwsei7lp2ut.BeamWidth = value;
			OnPropertyChanged("BeamWidth");
		}
	}

	public double BeamHeight
	{
		get
		{
			return mwsei7lp2ut.BeamHeight;
		}
		set
		{
			mwsei7lp2ut.BeamHeight = value;
			OnPropertyChanged("BeamHeight");
		}
	}

	public double Cover
	{
		get
		{
			return mwsei7lp2ut.Cover;
		}
		set
		{
			mwsei7lp2ut.Cover = value;
			OnPropertyChanged("Cover");
		}
	}

	public DateTime LastSaved
	{
		get
		{
			return mwsei7lp2ut.LastSaved;
		}
		set
		{
			mwsei7lp2ut.LastSaved = value;
			OnPropertyChanged("LastSaved");
		}
	}

	public BeamConfigItem(BeamConfigRepository.BeamConfigData beamConfigData_1, string string_1)
	{
		mwsei7lp2ut = beamConfigData_1;
		cakeiqN55lP = string_1;
		iVneiOqIhjl = Path.GetFileName(string_1);
	}

	static BeamConfigItem()
	{
		MwUeignaraV = new Dictionary<BeamRebarType, int>
		{
			{
				BeamRebarType.TopMain,
				0
			},
			{
				BeamRebarType.BottomMain,
				1
			},
			{
				BeamRebarType.TopAdd,
				2
			},
			{
				BeamRebarType.BottomAdd,
				3
			},
			{
				BeamRebarType.Stirrup,
				4
			},
			{
				BeamRebarType.SideBar,
				5
			},
			{
				BeamRebarType.ColumnMain,
				100
			},
			{
				BeamRebarType.ColumnStirrup,
				101
			},
			{
				BeamRebarType.ColumnDowelBase,
				102
			},
			{
				BeamRebarType.ColumnDowelTop,
				103
			}
		};
	}

	internal static bool pXyeFRQMAa3tySrxWZPr()
	{
		return FeO7YuQMk4iDHGewWQRX == null;
	}
}

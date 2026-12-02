using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel;

public class ColumnConfigFileItem : ObservableObject
{
	private ColumnConfigRepository.ColumnConfigData qRYeeH71tDn;

	private string pPFeeUykNW9;

	private ObservableCollection<ColumnRebarConfigRow> Fu6eeL969Et;

	private static object mp0wRSQMtMRfflxGQshI;

	public ColumnConfigRepository.ColumnConfigData OriginalData => qRYeeH71tDn;

	public string ColumnMark => Path.GetFileNameWithoutExtension(pPFeeUykNW9);

	public string HostMark
	{
		get
		{
			return qRYeeH71tDn.HostMark;
		}
		set
		{
			if (qRYeeH71tDn.HostMark != value)
			{
				qRYeeH71tDn.HostMark = value;
				OnPropertyChanged("HostMark");
			}
		}
	}

	public int StoryCount
	{
		get
		{
			if (qRYeeH71tDn?.MainRebars == null)
			{
				return 0;
			}
			return qRYeeH71tDn.MainRebars.Select((ColumnConfigRepository.MainRebarConfig m) => m.StoryIndex).Distinct().Count();
		}
	}

	public DateTime LastSaved
	{
		get
		{
			return qRYeeH71tDn.LastSaved;
		}
		set
		{
			if (qRYeeH71tDn.LastSaved != value)
			{
				qRYeeH71tDn.LastSaved = value;
				OnPropertyChanged("LastSaved");
			}
		}
	}

	public string FullPath
	{
		get
		{
			return pPFeeUykNW9;
		}
		set
		{
			pPFeeUykNW9 = value;
			OnPropertyChanged("FullPath");
		}
	}

	public string MainRebarSummary
	{
		get
		{
			if (qRYeeH71tDn.MainRebars == null || !qRYeeH71tDn.MainRebars.Any())
			{
				return "None";
			}
			IGrouping<int, ColumnConfigRepository.MainRebarConfig> grouping = (from m in qRYeeH71tDn.MainRebars
				where !m.IsDowel
				group m by m.StoryIndex).FirstOrDefault();
			if (grouping == null)
			{
				return "None";
			}
			return string.Join("; ", (from m in grouping
				group m by m.Diameter).Select((IGrouping<string, ColumnConfigRepository.MainRebarConfig> g) =>
			{
				int value = g.Sum((ColumnConfigRepository.MainRebarConfig x) => x.QuantityB * 2 + Math.Max(0, (x.QuantityH - 2) * 2));
				return $"{value}D{g.Key}";
			}));
		}
	}

	public string StirrupSummary
	{
		get
		{
			if (qRYeeH71tDn.Stirrups == null || !qRYeeH71tDn.Stirrups.Any())
			{
				return "None";
			}
			return string.Join("; ", qRYeeH71tDn.Stirrups.Select((ColumnConfigRepository.StirrupConfig s) => $"D{s.Diameter}@{s.SpacingCenter}"));
		}
	}

	public ObservableCollection<ColumnRebarConfigRow> SortedRebarDetails
	{
		get
		{
			if (Fu6eeL969Et == null)
			{
				MpNeesoO0VW();
			}
			return Fu6eeL969Et;
		}
	}

	public ColumnConfigFileItem(ColumnConfigRepository.ColumnConfigData columnConfigData_1, string string_1)
	{
		qRYeeH71tDn = columnConfigData_1;
		pPFeeUykNW9 = string_1;
	}

	public void MpNeesoO0VW()
	{
		List<ColumnRebarConfigRow> list = new List<ColumnRebarConfigRow>();
		if (qRYeeH71tDn?.MainRebars != null)
		{
			foreach (ColumnConfigRepository.MainRebarConfig item in qRYeeH71tDn.MainRebars.OrderBy((ColumnConfigRepository.MainRebarConfig x) => x.StoryIndex))
			{
				List<string> list2 = new List<string>();
				if (item.IsDowel)
				{
					list2.Add("Dowel");
				}
				if (item.HasTopAnchor)
				{
					list2.Add("Top Anchor");
				}
				list.Add(new ColumnRebarConfigRow
				{
					SourceMainRebar = item,
					Type = "Main",
					StoryIndex = item.StoryIndex,
					Diameter = item.Diameter,
					QuantityB = item.QuantityB,
					QuantityH = item.QuantityH,
					SpacingSupport = 0.0,
					SpacingCenter = 0.0,
					LapLength = item.LapLength,
					Note = string.Join(", ", list2)
				});
			}
		}
		if (qRYeeH71tDn?.Stirrups != null)
		{
			foreach (ColumnConfigRepository.StirrupConfig item2 in qRYeeH71tDn.Stirrups.OrderBy((ColumnConfigRepository.StirrupConfig x) => x.StoryIndex))
			{
				list.Add(new ColumnRebarConfigRow
				{
					SourceStirrup = item2,
					Type = "Stirrup",
					StoryIndex = item2.StoryIndex,
					Diameter = item2.Diameter,
					QuantityB = 0,
					QuantityH = 0,
					SpacingSupport = item2.SpacingSupport,
					SpacingCenter = item2.SpacingCenter,
					LapLength = 0.0,
					Note = item2.DistributionType
				});
			}
		}
		List<ColumnRebarConfigRow> list3 = (from r in list
			orderby r.StoryIndex, (!(r.Type == "Main")) ? 1 : 0
			select r).ToList();
		Fu6eeL969Et = new ObservableCollection<ColumnRebarConfigRow>(list3);
		OnPropertyChanged("SortedRebarDetails");
	}

	internal static bool sJpOYwQMzswChcCnHPnm()
	{
		return mp0wRSQMtMRfflxGQshI == null;
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class PlanBeamItem : INotifyPropertyChanged
{
	private bool _isSelected;

	private PlanMatchStatus _status = PlanMatchStatus.NoRevitMatch;

	private string _revitBeamMark;

	private int _revitSpanCount;

	internal static object KD3SJR65ctVQ7TjATuKL;

	public string EtabsGroupName { get; set; }

	public string StoryName { get; set; }

	public int EtabsSpanCount { get; set; }

	public string RevitBeamMark
	{
		get
		{
			return _revitBeamMark;
		}
		set
		{
			_revitBeamMark = value;
			OnPropertyChanged("RevitBeamMark");
		}
	}

	public int RevitSpanCount
	{
		get
		{
			return _revitSpanCount;
		}
		set
		{
			_revitSpanCount = value;
			OnPropertyChanged("RevitSpanCount");
		}
	}

	public string TopCSRebar { get; set; }

	public string BotCSRebar { get; set; }

	public string StirrupSummary { get; set; }

	[XmlIgnore]
	public MultiSpanDesignResult DesignResult { get; set; }

	[XmlIgnore]
	public List<BeamBatchItem> SpanItems { get; set; }

	public PlanMatchStatus Status
	{
		get
		{
			return _status;
		}
		set
		{
			_status = value;
			OnPropertyChanged("Status");
			OnPropertyChanged("StatusText");
			OnPropertyChanged("StatusColor");
		}
	}

	public string StatusText => Status switch
	{
		PlanMatchStatus.NoEtabsDesign => "Khong co thiet ke ETABS", 
		PlanMatchStatus.Matched => "Da co config", 
		PlanMatchStatus.NoConfig => "Chua co config", 
		PlanMatchStatus.SpanMismatch => "Lech so nhip", 
		PlanMatchStatus.NoRevitMatch => "Khong khop Revit", 
		_ => "Khong ro", 
	};

	public string StatusColor => Status switch
	{
		PlanMatchStatus.NoEtabsDesign => "#9E9E9E", 
		PlanMatchStatus.Matched => "#4CAF50", 
		PlanMatchStatus.NoConfig => "#FF9800", 
		PlanMatchStatus.SpanMismatch => "#FF5722", 
		PlanMatchStatus.NoRevitMatch => "#F44336", 
		_ => "#9E9E9E", 
	};

	public bool CanPush
	{
		get
		{
			if (Status != PlanMatchStatus.Matched)
			{
				return Status == PlanMatchStatus.NoConfig;
			}
			return true;
		}
	}

	[XmlIgnore]
	public List<string> SpanNamesAndLengths
	{
		get
		{
			List<string> list = new List<string>();
			if (SpanItems != null)
			{
				List<List<string>> list2 = BeamDesignToRevitMapper.hC5j24mFAQZ(SpanItems);
				int num = ((list2.Count > 0) ? list2.Max((List<string> c) => c.Count) : 0);
				if (num <= 0)
				{
					List<IGrouping<string, BeamBatchItem>> list3 = (from b in SpanItems
						group b by b.EtabsName).ToList();
					for (int num2 = 0; num2 < list3.Count; num2++)
					{
						BeamBatchItem beamBatchItem = list3[num2].First();
						list.Add($"Nhip {num2 + 1} ({beamBatchItem.EtabsName}): L = {Math.Round(beamBatchItem.SpanLength)} mm");
					}
				}
				else
				{
					int sJCBu3XuAPa;
					for (sJCBu3XuAPa = 0; sJCBu3XuAPa < num; sJCBu3XuAPa++)
					{
						List<string> KYeBuPuw3GU = (from c in list2
							where sJCBu3XuAPa < c.Count
							select c[sJCBu3XuAPa]).Distinct().ToList();
						List<BeamBatchItem> list4 = SpanItems.Where((BeamBatchItem b) => KYeBuPuw3GU.Contains(b.EtabsName)).ToList();
						if (list4.Count != 0)
						{
							BeamBatchItem beamBatchItem2 = list4.First();
							list.Add($"Nhip {sJCBu3XuAPa + 1} ({beamBatchItem2.EtabsName}): L = {Math.Round(beamBatchItem2.SpanLength)} mm");
						}
					}
				}
				return list;
			}
			return list;
		}
	}

	public string RevitUniqueId { get; set; }

	public double X1 { get; set; }

	public double Y1 { get; set; }

	public double X2 { get; set; }

	public double Y2 { get; set; }

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			_isSelected = value;
			OnPropertyChanged("IsSelected");
		}
	}

	[XmlIgnore]
	public BeamConfigRepository.BeamConfigData DiskConfig { get; set; }

	[XmlIgnore]
	public string SpanInfo => $"{EtabsSpanCount}/{RevitSpanCount}";

	[XmlIgnore]
	public string Dimension
	{
		get
		{
			if (SpanItems != null && SpanItems.Count > 0)
			{
				return $"{SpanItems[0].b:F0}x{SpanItems[0].h:F0}";
			}
			return "";
		}
	}

	[XmlIgnore]
	public string MainRebarText => TopCSRebar + " / " + BotCSRebar;

	[XmlIgnore]
	public string AddRebarText
	{
		get
		{
			if (SpanItems == null || SpanItems.Count == 0)
			{
				return "—";
			}
			List<string> list = (from x in SpanItems
				select ExtractAddOnly(x.RebarProvidedTop) into s
				where !string.IsNullOrEmpty(s)
				select s).Distinct().ToList();
			List<string> list2 = (from x in SpanItems
				select ExtractAddOnly(x.RebarProvidedBot) into s
				where !string.IsNullOrEmpty(s)
				select s).Distinct().ToList();
			string text = ((list.Count <= 0) ? "—" : string.Join(",", list));
			string text2 = ((list2.Count <= 0) ? "—" : string.Join(",", list2));
			if (!(text == "—") || !(text2 == "—"))
			{
				return "T: " + text + " / B: " + text2;
			}
			return "—";
		}
	}

	[XmlIgnore]
	public List<PlanBeamSpanDetail> SpanDetails
	{
		get
		{
			List<PlanBeamSpanDetail> list = new List<PlanBeamSpanDetail>();
			if (SpanItems != null)
			{
				List<List<string>> list2 = BeamDesignToRevitMapper.hC5j24mFAQZ(SpanItems);
				int num = ((list2.Count > 0) ? list2.Max((List<string> c) => c.Count) : 0);
				if (num <= 0)
				{
					List<IGrouping<string, BeamBatchItem>> list3 = (from b in SpanItems
						group b by b.EtabsName).ToList();
					for (int num2 = 0; num2 < list3.Count; num2++)
					{
						List<BeamBatchItem> g = list3[num2].ToList();
						AddSpanDetail(list, g, num2);
					}
				}
				else
				{
					int XAuBuDk3SDv;
					for (XAuBuDk3SDv = 0; XAuBuDk3SDv < num; XAuBuDk3SDv++)
					{
						List<string> ujsBuvLtlY8 = (from c in list2
							where XAuBuDk3SDv < c.Count
							select c[XAuBuDk3SDv]).Distinct().ToList();
						List<BeamBatchItem> list4 = SpanItems.Where((BeamBatchItem b) => ujsBuvLtlY8.Contains(b.EtabsName)).ToList();
						if (list4.Count != 0)
						{
							AddSpanDetail(list, list4, XAuBuDk3SDv);
						}
					}
				}
				return list;
			}
			return list;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	private string ExtractCsOnly(string rebarText)
	{
		if (string.IsNullOrEmpty(rebarText))
		{
			return "—";
		}
		int num = rebarText.IndexOf('+');
		if (num >= 0)
		{
			return rebarText.Substring(0, num).Trim();
		}
		return rebarText;
	}

	private string ExtractAddOnly(string rebarText)
	{
		if (string.IsNullOrEmpty(rebarText))
		{
			return "";
		}
		int num = rebarText.IndexOf('+');
		if (num >= 0)
		{
			return rebarText.Substring(num + 1).Trim();
		}
		return "";
	}

	private void AddSpanDetail(List<PlanBeamSpanDetail> list, List<BeamBatchItem> g, int idx)
	{
		BeamBatchItem beamBatchItem = g.FirstOrDefault((BeamBatchItem x) => x.Location == "Start") ?? g[0];
		BeamBatchItem beamBatchItem2 = g.FirstOrDefault((BeamBatchItem x) => x.Location == "Mid") ?? g[0];
		BeamBatchItem beamBatchItem3 = g.FirstOrDefault((BeamBatchItem x) => x.Location == "End") ?? g[0];
		string text = ExtractCsOnly(beamBatchItem2.RebarProvidedTop);
		string text2 = ExtractCsOnly(beamBatchItem2.RebarProvidedBot);
		string addLayer = GetAddLayer(beamBatchItem.RebarProvidedTop, 1);
		string addLayer2 = GetAddLayer(beamBatchItem3.RebarProvidedTop, 1);
		string addLayer3 = GetAddLayer(beamBatchItem2.RebarProvidedBot, 1);
		string addLayer4 = GetAddLayer(beamBatchItem.RebarProvidedTop, 2);
		string addLayer5 = GetAddLayer(beamBatchItem3.RebarProvidedTop, 2);
		string addLayer6 = GetAddLayer(beamBatchItem2.RebarProvidedBot, 2);
		string addLayer7 = GetAddLayer(beamBatchItem.RebarProvidedTop, 3);
		string addLayer8 = GetAddLayer(beamBatchItem3.RebarProvidedTop, 3);
		string addLayer9 = GetAddLayer(beamBatchItem2.RebarProvidedBot, 3);
		List<string> list2 = new List<string>();
		if (!string.IsNullOrEmpty(addLayer))
		{
			list2.Add("Trái: " + addLayer);
		}
		if (!string.IsNullOrEmpty(addLayer2))
		{
			list2.Add("Phải: " + addLayer2);
		}
		if (!string.IsNullOrEmpty(addLayer3))
		{
			list2.Add("Dưới: " + addLayer3);
		}
		List<string> list3 = new List<string>();
		if (!string.IsNullOrEmpty(addLayer4))
		{
			list3.Add("Trái: " + addLayer4);
		}
		if (!string.IsNullOrEmpty(addLayer5))
		{
			list3.Add("Phải: " + addLayer5);
		}
		if (!string.IsNullOrEmpty(addLayer6))
		{
			list3.Add("Dưới: " + addLayer6);
		}
		List<string> list4 = new List<string>();
		if (!string.IsNullOrEmpty(addLayer7))
		{
			list4.Add("Trái: " + addLayer7);
		}
		if (!string.IsNullOrEmpty(addLayer8))
		{
			list4.Add("Phải: " + addLayer8);
		}
		if (!string.IsNullOrEmpty(addLayer9))
		{
			list4.Add("Dưới: " + addLayer9);
		}
		string revitSpanName = "Chưa có config";
		string revitDimension = "—";
		string revitLength = "—";
		if (!string.IsNullOrEmpty(RevitUniqueId))
		{
			if (DiskConfig != null && DiskConfig.Spans != null && DiskConfig.Spans.Count > 0)
			{
				int num = idx;
				if (DiskConfig.ManualSpanMap != null && DiskConfig.ManualSpanMap.TryGetValue(idx, out var value))
				{
					num = value;
				}
				if (num < 0 || num >= DiskConfig.Spans.Count)
				{
					revitSpanName = "Lệch số nhịp";
				}
				else
				{
					BeamConfigRepository.SpanConfigData spanConfigData = DiskConfig.Spans[num];
					revitSpanName = $"Nhịp {num + 1}";
					revitDimension = $"{spanConfigData.Width:F0}x{spanConfigData.Height:F0}";
					revitLength = $"{Math.Round(spanConfigData.Length):F0} mm";
				}
			}
		}
		else
		{
			revitSpanName = "Không khớp Revit";
		}
		list.Add(new PlanBeamSpanDetail
		{
			SpanName = $"Nhịp {idx + 1} ({beamBatchItem.EtabsName})",
			EtabsFrameName = beamBatchItem.EtabsName,
			Dimension = $"{beamBatchItem.b:F0}x{beamBatchItem.h:F0}",
			EtabsDimension = $"{beamBatchItem.b:F0}x{beamBatchItem.h:F0}",
			EtabsLength = $"{Math.Round(beamBatchItem.SpanLength):F0} mm",
			RevitSpanName = revitSpanName,
			RevitDimension = revitDimension,
			RevitLength = revitLength,
			MainRebar = text + " / " + text2,
			Stirrup = (beamBatchItem.StirrupProvided ?? ""),
			AddL1 = ((list2.Count <= 0) ? "—" : string.Join(", ", list2)),
			AddL2 = ((list3.Count <= 0) ? "—" : string.Join(", ", list3)),
			AddL3 = ((list4.Count <= 0) ? "—" : string.Join(", ", list4))
		});
	}

	private string GetAddLayer(string rebarText, int layerIndex)
	{
		if (!string.IsNullOrEmpty(rebarText))
		{
			string[] array = rebarText.Split('+');
			if (array.Length > layerIndex)
			{
				return array[layerIndex].Trim();
			}
			return "";
		}
		return "";
	}

	protected void OnPropertyChanged([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	internal static bool XAFEmp65T4ueokXHTvrv()
	{
		return KD3SJR65ctVQ7TjATuKL == null;
	}
}

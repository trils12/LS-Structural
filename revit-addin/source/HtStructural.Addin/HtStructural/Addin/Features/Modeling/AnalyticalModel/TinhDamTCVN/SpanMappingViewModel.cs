using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public class SpanMappingViewModel : INotifyPropertyChanged
{
	[CompilerGenerated]
	private static readonly Dictionary<string, Dictionary<int, int>> MmEjQzqHIN4;

	private string bKoj6VCMwvD;

	private List<BeamBatchItem> fY1j6nkD5cv;

	private List<string> RqFj6sNXwQB;

	private static readonly string[] gi4j6HNM23F;

	[CompilerGenerated]
	private readonly ObservableCollection<object> fehj6UfSQs3 = new ObservableCollection<object>();

	private object rbNj6LdsA4m;

	[CompilerGenerated]
	private readonly ObservableCollection<SpanMappingRow> drOj6CeP0LT = new ObservableCollection<SpanMappingRow>();

	[CompilerGenerated]
	private readonly ObservableCollection<SpanPreviewItem> HFrj6iy3RZl = new ObservableCollection<SpanPreviewItem>();

	[CompilerGenerated]
	private readonly ObservableCollection<SpanPreviewItem> Ehvj6eLh7b7 = new ObservableCollection<SpanPreviewItem>();

	[CompilerGenerated]
	private readonly ICommand jtnj6lJTYdk;

	private string zeAj6M6lWB2;

	private static object BS6OUQ6W9B6yHGSiSdEl;

	public static Dictionary<string, Dictionary<int, int>> GlobalManualSpanMaps
	{
		[CompilerGenerated]
		get
		{
			return MmEjQzqHIN4;
		}
	}

	public ObservableCollection<object> RevitGroups
	{
		[CompilerGenerated]
		get
		{
			return fehj6UfSQs3;
		}
	}

	public object SelectedRevitGroup
	{
		get
		{
			return rbNj6LdsA4m;
		}
		set
		{
			rbNj6LdsA4m = value;
			NWBjQpReBsa("SelectedRevitGroup");
			XxVjQossN9H();
		}
	}

	public ObservableCollection<SpanMappingRow> MappingRows
	{
		[CompilerGenerated]
		get
		{
			return drOj6CeP0LT;
		}
	}

	public ObservableCollection<SpanPreviewItem> DesignedSpanPreviews
	{
		[CompilerGenerated]
		get
		{
			return HFrj6iy3RZl;
		}
	}

	public ObservableCollection<SpanPreviewItem> RevitSpanPreviews
	{
		[CompilerGenerated]
		get
		{
			return Ehvj6eLh7b7;
		}
	}

	public ICommand ReverseDirectionCommand
	{
		[CompilerGenerated]
		get
		{
			return jtnj6lJTYdk;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SpanMappingViewModel(string string_3, List<BeamBatchItem> list_2, List<string> list_3, string string_4 = null, string string_5 = null, IEnumerable<object> ienumerable_0 = null)
	{
		bKoj6VCMwvD = string_3;
		fY1j6nkD5cv = list_2;
		RqFj6sNXwQB = list_3;
		zeAj6M6lWB2 = string_5;
		jtnj6lJTYdk = new RelayCommand((object object_2) =>
		{
			hNejQAxevQN();
		});
		EwTjQEtlNW4(string_4, string_5, ienumerable_0);
	}

	private void EwTjQEtlNW4(string string_3, string string_4, IEnumerable<object> ienumerable_0)
	{
		RevitGroups.Clear();
		List<object> sharedDetailingGroups = BeamConfigRepository.SharedDetailingGroups;
		if (sharedDetailingGroups != null && sharedDetailingGroups.Count > 0)
		{
			foreach (object item in sharedDetailingGroups)
			{
				if (item == null)
				{
					continue;
				}
				if (!string.IsNullOrEmpty(string_4))
				{
					try
					{
						dynamic val = item;
						string text = val.LevelName as string;
						if (!string.IsNullOrEmpty(text) && !YU2jQ4NOabc(text, string_4))
						{
							continue;
						}
					}
					catch
					{
					}
				}
				RevitGroups.Add(item);
			}
		}
		if (RevitGroups.Count == 0 && ienumerable_0 != null)
		{
			foreach (object item2 in ienumerable_0)
			{
				if (item2 == null)
				{
					continue;
				}
				RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW = null;
				if (!(item2 is BeamChainMatchRow beamChainMatchRow2))
				{
					if (item2 is RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW2)
					{
						tEVBk5Gb89e7Wet6HiBW = tEVBk5Gb89e7Wet6HiBW2;
					}
				}
				else
				{
					tEVBk5Gb89e7Wet6HiBW = beamChainMatchRow2.Chain as RevitDesignDataPusher.tEVBk5Gb89e7Wet6HiBW;
				}
				if (tEVBk5Gb89e7Wet6HiBW == null || (!string.IsNullOrEmpty(string_4) && !string.IsNullOrEmpty(tEVBk5Gb89e7Wet6HiBW.LevelName) && !YU2jQ4NOabc(tEVBk5Gb89e7Wet6HiBW.LevelName, string_4)))
				{
					continue;
				}
				RevitBeamGroupInfo revitBeamGroupInfo = new RevitBeamGroupInfo
				{
					Name = (string.IsNullOrEmpty(tEVBk5Gb89e7Wet6HiBW.Name) ? "Dầm Revit" : tEVBk5Gb89e7Wet6HiBW.Name),
					LevelName = tEVBk5Gb89e7Wet6HiBW.LevelName,
					HostElement = tEVBk5Gb89e7Wet6HiBW.RevitElements?.FirstOrDefault(),
					BeamWidth = (tEVBk5Gb89e7Wet6HiBW.Spans?.FirstOrDefault()?.WidthMm ?? 220.0),
					BeamHeight = (tEVBk5Gb89e7Wet6HiBW.Spans?.FirstOrDefault()?.HeightMm ?? 400.0)
				};
				if (tEVBk5Gb89e7Wet6HiBW.Spans != null)
				{
					foreach (RevitDesignDataPusher.fgcbYdGbRSuMprIevHQI span in tEVBk5Gb89e7Wet6HiBW.Spans)
					{
						double num = span.LengthMm;
						if (!(num > 0.0) && span.StationEndM > span.StationStartM)
						{
							num = (span.StationEndM - span.StationStartM) * 1000.0;
						}
						if (!(num > 0.0) && span.StartPointFeet != null && span.EndPointFeet != null)
						{
							num = span.StartPointFeet.DistanceTo(span.EndPointFeet) * 304.8;
						}
						revitBeamGroupInfo.Spans.Add(new RevitSpanSegment
						{
							Length = ((num <= 0.0) ? 1000.0 : num),
							StartPoint = span.StartPointFeet,
							EndPoint = span.EndPointFeet,
							HostElement = (span.HostElement ?? revitBeamGroupInfo.HostElement)
						});
					}
				}
				RevitGroups.Add(revitBeamGroupInfo);
			}
		}
		if (RevitGroups.Count == 0 && sharedDetailingGroups != null && sharedDetailingGroups.Count > 0)
		{
			foreach (object item3 in sharedDetailingGroups)
			{
				RevitGroups.Add(item3);
			}
		}
		if (!string.IsNullOrEmpty(string_3) && RevitGroups.Count > 0)
		{
			object obj2 = RevitGroups.FirstOrDefault((object g) => string.Equals(((dynamic)g).HostElement?.UniqueId, string_3, StringComparison.OrdinalIgnoreCase));
			if (obj2 != null)
			{
				SelectedRevitGroup = obj2;
				return;
			}
		}
		if (RevitGroups.Count > 0 && fY1j6nkD5cv != null && fY1j6nkD5cv.Count > 0)
		{
			double num2 = (fY1j6nkD5cv.Min((BeamBatchItem b) => Math.Min(b.X1, b.X2)) + fY1j6nkD5cv.Max((BeamBatchItem b) => Math.Max(b.X1, b.X2))) / 2.0;
			double num3 = (fY1j6nkD5cv.Min((BeamBatchItem b) => Math.Min(b.Y1, b.Y2)) + fY1j6nkD5cv.Max((BeamBatchItem b) => Math.Max(b.Y1, b.Y2))) / 2.0;
			object obj3 = null;
			double num4 = double.MaxValue;
			foreach (object revitGroup in RevitGroups)
			{
				try
				{
					dynamic val2 = revitGroup;
					dynamic val3 = val2.Spans;
					if (val3 != null && val3.Count > 0)
					{
						dynamic val4 = val3[0];
						dynamic val5 = val3[val3.Count - 1];
						double num5 = (double)val4.StartPoint.X * 0.3048;
						double num6 = (double)val4.StartPoint.Y * 0.3048;
						double num7 = (double)val5.EndPoint.X * 0.3048;
						double num8 = (double)val5.EndPoint.Y * 0.3048;
						double num9 = (num5 + num7) / 2.0;
						double num10 = (num6 + num8) / 2.0;
						double num11 = Math.Sqrt(Math.Pow(num9 - num2, 2.0) + Math.Pow(num10 - num3, 2.0));
						if (num11 < num4)
						{
							num4 = num11;
							obj3 = revitGroup;
						}
					}
				}
				catch
				{
				}
			}
			if (obj3 != null && num4 <= 3.0)
			{
				SelectedRevitGroup = obj3;
				return;
			}
		}
		if (RevitGroups.Count > 0)
		{
			object obj5 = RevitGroups.FirstOrDefault((object g) => string.Equals(((dynamic)g).Name, bKoj6VCMwvD, StringComparison.OrdinalIgnoreCase));
			SelectedRevitGroup = obj5 ?? RevitGroups[0];
		}
	}

	private static bool YU2jQ4NOabc(string string_3, string string_4)
	{
		if (string.IsNullOrWhiteSpace(string_3) || string.IsNullOrWhiteSpace(string_4))
		{
			return false;
		}
		string text = string_3.Trim().Normalize(NormalizationForm.FormC);
		string text2 = string_4.Trim().Normalize(NormalizationForm.FormC);
		if (!string.Equals(text, text2, StringComparison.OrdinalIgnoreCase))
		{
			if (text.EndsWith(text2, StringComparison.OrdinalIgnoreCase) || text2.EndsWith(text, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			if (text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return true;
			}
			int num = EtabsNamingConnector.lRqjfO5angh(text);
			int num2 = EtabsNamingConnector.lRqjfO5angh(text2);
			if (num <= 0 || num != num2)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	private void XxVjQossN9H()
	{
		MappingRows.Clear();
		DesignedSpanPreviews.Clear();
		RevitSpanPreviews.Clear();
		if (SelectedRevitGroup == null || RqFj6sNXwQB == null)
		{
			return;
		}
		dynamic selectedRevitGroup = SelectedRevitGroup;
		dynamic val = selectedRevitGroup.Spans;
		bool flag = false;
		bool flag2;
		if ((!(flag2 = RqFj6sNXwQB.Count > 0)) ? ((object)flag2) : (flag2 & (val.Count > 0)))
		{
			string iVwBTGrJPUv = RqFj6sNXwQB[0];
			string jEHBThaG1eg = RqFj6sNXwQB[RqFj6sNXwQB.Count - 1];
			BeamBatchItem beamBatchItem = fY1j6nkD5cv.FirstOrDefault((BeamBatchItem b) => b.EtabsName == iVwBTGrJPUv);
			BeamBatchItem beamBatchItem2 = fY1j6nkD5cv.FirstOrDefault((BeamBatchItem b) => b.EtabsName == jEHBThaG1eg);
			if (beamBatchItem != null && beamBatchItem2 != null)
			{
				double num = (beamBatchItem.X1 + beamBatchItem.X2) / 2.0;
				double num2 = (beamBatchItem.Y1 + beamBatchItem.Y2) / 2.0;
				double num3 = (beamBatchItem2.X1 + beamBatchItem2.X2) / 2.0;
				double num4 = (beamBatchItem2.Y1 + beamBatchItem2.Y2) / 2.0;
				double num5 = num3 - num;
				double num6 = num4 - num2;
				dynamic val2 = val[0];
				dynamic val3 = val[val.Count - 1];
				double num7 = (val2.StartPoint.X + val2.EndPoint.X) / 2 * 0.3048;
				double num8 = (val2.StartPoint.Y + val2.EndPoint.Y) / 2 * 0.3048;
				double num9 = (val3.StartPoint.X + val3.EndPoint.X) / 2 * 0.3048;
				double num10 = (val3.StartPoint.Y + val3.EndPoint.Y) / 2 * 0.3048;
				double num11 = num9 - num7;
				double num12 = num10 - num8;
				if (num5 * num11 + num6 * num12 < 0.0)
				{
					flag = true;
				}
			}
		}
		List<RevitSpanOption> list = new List<RevitSpanOption>
		{
			new RevitSpanOption
			{
				Index = -1,
				DisplayName = "-- Không map (Không vẽ) --"
			}
		};
		for (int num13 = 0; num13 < val.Count; num13++)
		{
			dynamic val4 = val[num13];
			double a = val4.Length;
			list.Add(new RevitSpanOption
			{
				Index = num13,
				DisplayName = $"Nhịp {num13 + 1} (L = {Math.Round(a)}mm)"
			});
		}
		List<SpanPreviewItem> list2 = new List<SpanPreviewItem>();
		double num14 = 0.0;
		for (int num15 = 0; num15 < RqFj6sNXwQB.Count; num15++)
		{
			string QA3BTQlhJAC = RqFj6sNXwQB[num15];
			List<BeamBatchItem> source = fY1j6nkD5cv.Where((BeamBatchItem b) => b.EtabsName == QA3BTQlhJAC).ToList();
			BeamBatchItem beamBatchItem3 = source.FirstOrDefault((BeamBatchItem b) => b.Location == "Mid") ?? source.FirstOrDefault();
			double num16 = 0.0;
			if (beamBatchItem3 != null)
			{
				num16 = beamBatchItem3.SpanLength;
			}
			num14 += num16;
			list2.Add(new SpanPreviewItem
			{
				Name = $"Nhịp {num15 + 1}\nL={Math.Round(num16)}mm\n({QA3BTQlhJAC})",
				Length = num16,
				Color = gi4j6HNM23F[num15 % gi4j6HNM23F.Length]
			});
		}
		if (!(num14 > 0.0))
		{
			num14 = 1.0;
		}
		foreach (SpanPreviewItem item in list2)
		{
			item.VisualWidth = Math.Max(70.0, item.Length / num14 * 620.0);
			DesignedSpanPreviews.Add(item);
		}
		List<SpanPreviewItem> list3 = new List<SpanPreviewItem>();
		double num17 = 0.0;
		for (int num18 = 0; num18 < val.Count; num18++)
		{
			dynamic val5 = val[num18];
			double num19 = val5.Length;
			num17 += num19;
			list3.Add(new SpanPreviewItem
			{
				Name = $"Revit Nhịp {num18 + 1}\nL={Math.Round(num19)}mm",
				Length = num19,
				Color = gi4j6HNM23F[num18 % gi4j6HNM23F.Length]
			});
		}
		if (num17 <= 0.0)
		{
			num17 = 1.0;
		}
		foreach (SpanPreviewItem item2 in list3)
		{
			item2.VisualWidth = Math.Max(70.0, item2.Length / num17 * 620.0);
			RevitSpanPreviews.Add(item2);
		}
		for (int num20 = 0; num20 < RqFj6sNXwQB.Count; num20++)
		{
			string xr1BTr2mGLJ = RqFj6sNXwQB[num20];
			List<BeamBatchItem> source2 = fY1j6nkD5cv.Where((BeamBatchItem b) => b.EtabsName == xr1BTr2mGLJ).ToList();
			BeamBatchItem beamBatchItem4 = source2.FirstOrDefault((BeamBatchItem b) => b.Location == "Start");
			BeamBatchItem beamBatchItem5 = source2.FirstOrDefault((BeamBatchItem b) => b.Location == "Mid");
			BeamBatchItem beamBatchItem6 = source2.FirstOrDefault((BeamBatchItem b) => b.Location == "End");
			BeamBatchItem beamBatchItem7 = beamBatchItem5 ?? beamBatchItem4 ?? beamBatchItem6 ?? source2.FirstOrDefault();
			double etabsLength = 0.0;
			double num21 = 0.0;
			double num22 = 0.0;
			double num23 = 0.0;
			double num24 = 0.0;
			string string_ = "-";
			string string_2 = "-";
			string stirrupInfo = "-";
			if (beamBatchItem7 == null)
			{
				goto IL_0035;
			}
			etabsLength = beamBatchItem7.SpanLength;
			num21 = beamBatchItem7.X1;
			num22 = beamBatchItem7.Y1;
			num23 = beamBatchItem7.X2;
			num24 = beamBatchItem7.Y2;
			object obj;
			if (beamBatchItem4 != null)
			{
				obj = beamBatchItem4.RebarProvidedTop;
				if (obj != null)
				{
					goto IL_037c;
				}
			}
			else
			{
				obj = null;
			}
			obj = beamBatchItem7.RebarProvidedTop ?? "-";
			goto IL_037c;
			IL_0392:
			object obj2;
			string_2 = (string)obj2;
			object obj3;
			if (beamBatchItem4 == null)
			{
				obj3 = null;
			}
			else
			{
				obj3 = beamBatchItem4.StirrupProvided;
				if (obj3 != null)
				{
					goto IL_03aa;
				}
			}
			obj3 = beamBatchItem7.StirrupProvided ?? "-";
			goto IL_03aa;
			IL_037c:
			string_ = (string)obj;
			if (beamBatchItem5 != null)
			{
				obj2 = beamBatchItem5.RebarProvidedBot;
				if (obj2 != null)
				{
					goto IL_0392;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = beamBatchItem7.RebarProvidedBot ?? "-";
			goto IL_0392;
			IL_03aa:
			stirrupInfo = (string)obj3;
			goto IL_0035;
			IL_0035:
			string designedSpanName = $"Nhịp {num20 + 1} ({xr1BTr2mGLJ})";
			int num25 = -1;
			double num26 = 999999.0;
			for (int num27 = 0; num27 < val.Count; num27++)
			{
				dynamic val6 = val[num27];
				double num28 = val6.StartPoint.X * 0.3048;
				double num29 = val6.StartPoint.Y * 0.3048;
				double num30 = val6.EndPoint.X * 0.3048;
				double num31 = val6.EndPoint.Y * 0.3048;
				double num32 = Math.Sqrt(Math.Pow(num28 - num21, 2.0) + Math.Pow(num29 - num22, 2.0));
				double num33 = Math.Sqrt(Math.Pow(num30 - num23, 2.0) + Math.Pow(num31 - num24, 2.0));
				double num34 = Math.Sqrt(Math.Pow(num28 - num23, 2.0) + Math.Pow(num29 - num24, 2.0));
				double num35 = Math.Sqrt(Math.Pow(num30 - num21, 2.0) + Math.Pow(num31 - num22, 2.0));
				double num36 = Math.Min(num32 + num33, num34 + num35);
				if (!(num36 >= 1.6) && num36 < num26)
				{
					num26 = num36;
					num25 = num27;
				}
			}
			if (num25 == -1)
			{
				num25 = ((!flag) ? ((object)num20) : (val.Count - 1 - num20));
				if ((flag2 = num25 < 0) || ((flag2 | (num25 >= val.Count)) ? true : false))
				{
					num25 = -1;
				}
			}
			var (topMainInfo, topAddInfo) = J2TjQkcgiiZ(string_);
			var (bottomMainInfo, bottomAddInfo) = J2TjQkcgiiZ(string_2);
			MappingRows.Add(new SpanMappingRow
			{
				DesignedSpanIndex = num20,
				DesignedSpanName = designedSpanName,
				EtabsLength = etabsLength,
				TopMainInfo = topMainInfo,
				TopAddInfo = topAddInfo,
				BottomMainInfo = bottomMainInfo,
				BottomAddInfo = bottomAddInfo,
				StirrupInfo = stirrupInfo,
				RevitSpansList = list,
				RevitSpansReference = val,
				RevitSection = $"{(object?)selectedRevitGroup.BeamWidth}x{(object?)selectedRevitGroup.BeamHeight}",
				SelectedRevitSpanIndex = num25
			});
		}
	}

	private static (string, string) J2TjQkcgiiZ(string string_3)
	{
		if (string.IsNullOrEmpty(string_3) || string_3 == "-")
		{
			return ("-", "-");
		}
		string[] array = string_3.Split(new char[1] { '+' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 0)
		{
			string item = array[0].Trim();
			string item2 = ((array.Length <= 1) ? "-" : string.Join(" + ", from p in array.Skip(1)
				select p.Trim()));
			return (item, item2);
		}
		return ("-", "-");
	}

	private void hNejQAxevQN()
	{
		if (MappingRows == null || MappingRows.Count == 0 || SelectedRevitGroup == null)
		{
			return;
		}
		dynamic selectedRevitGroup = SelectedRevitGroup;
		dynamic val = selectedRevitGroup.Spans;
		if (val == null)
		{
			return;
		}
		int num = val.Count;
		foreach (SpanMappingRow mappingRow in MappingRows)
		{
			if (mappingRow.SelectedRevitSpanIndex >= 0)
			{
				int num2 = num - 1 - mappingRow.SelectedRevitSpanIndex;
				if (num2 >= 0 && num2 < num)
				{
					mappingRow.SelectedRevitSpanIndex = num2;
				}
			}
		}
	}

	public void OL2jQFNeAXf()
	{
		if (SelectedRevitGroup == null)
		{
			return;
		}
		dynamic selectedRevitGroup = SelectedRevitGroup;
		string text = selectedRevitGroup.HostElement?.UniqueId;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (SpanMappingRow mappingRow in MappingRows)
		{
			if (mappingRow.SelectedRevitSpanIndex >= 0)
			{
				dictionary[mappingRow.DesignedSpanIndex] = mappingRow.SelectedRevitSpanIndex;
			}
		}
		MmEjQzqHIN4[text] = dictionary;
	}

	public string HbejQYM0u1K()
	{
		if (SelectedRevitGroup == null)
		{
			return null;
		}
		dynamic selectedRevitGroup = SelectedRevitGroup;
		return selectedRevitGroup.HostElement?.UniqueId;
	}

	public string pWJjQdifchA()
	{
		if (SelectedRevitGroup == null)
		{
			return null;
		}
		dynamic selectedRevitGroup = SelectedRevitGroup;
		return selectedRevitGroup.Name;
	}

	protected void NWBjQpReBsa([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}

	static SpanMappingViewModel()
	{
		MmEjQzqHIN4 = new Dictionary<string, Dictionary<int, int>>();
		gi4j6HNM23F = new string[6] { "#2B5B84", "#1E5631", "#A84B2A", "#5C3C82", "#2F6F74", "#9A2D43" };
	}

	[CompilerGenerated]
	private void n04jQty3cwA(object object_2)
	{
		hNejQAxevQN();
	}

	internal static bool vjWRgN6WxJxY1N6gY9uV()
	{
		return BS6OUQ6W9B6yHGSiSdEl == null;
	}
}

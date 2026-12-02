using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Autodesk.Revit.DB;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

using Parameter = Autodesk.Revit.DB.Parameter;

internal class BeamDesignToRevitMapper
{
	public class btGd1FBZ7In3EuSRZVhY
	{
		[CompilerGenerated]
		private int QDnBZqRyM2O;

		[CompilerGenerated]
		private readonly List<string> zA9BZgL6ZRQ = new List<string>();

		[CompilerGenerated]
		private readonly List<string> NttBZa1p0EJ = new List<string>();

		[CompilerGenerated]
		private readonly List<string> AwyBZKT7nlh = new List<string>();

		internal static object sjcEAGIDYfV6kxXV0cVD;

		public int SavedCount
		{
			[CompilerGenerated]
			get
			{
				return QDnBZqRyM2O;
			}
			[CompilerGenerated]
			set
			{
				QDnBZqRyM2O = value;
			}
		}

		public List<string> SavedGroups
		{
			[CompilerGenerated]
			get
			{
				return zA9BZgL6ZRQ;
			}
		}

		public List<string> UnmatchedGroups
		{
			[CompilerGenerated]
			get
			{
				return NttBZa1p0EJ;
			}
		}

		public List<string> Errors
		{
			[CompilerGenerated]
			get
			{
				return AwyBZKT7nlh;
			}
		}

		public string AIGBZOg0UIy()
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(35, 1, stringBuilder2);
			handler.AppendLiteral("Da luu cau hinh thep cho ");
			handler.AppendFormatted(SavedCount);
			handler.AppendLiteral(" nhom dam.");
			stringBuilder3.AppendLine(ref handler);
			if (UnmatchedGroups.Count > 0)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(21, 2, stringBuilder2);
				handler.AppendLiteral("Khong khop Revit (");
				handler.AppendFormatted(UnmatchedGroups.Count);
				handler.AppendLiteral("): ");
				handler.AppendFormatted(string.Join(", ", UnmatchedGroups));
				stringBuilder4.AppendLine(ref handler);
			}
			if (Errors.Count > 0)
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(8, 2, stringBuilder2);
				handler.AppendLiteral("Loi (");
				handler.AppendFormatted(Errors.Count);
				handler.AppendLiteral("): ");
				handler.AppendFormatted(string.Join("\n", Errors));
				stringBuilder5.AppendLine(ref handler);
			}
			return stringBuilder.ToString().Trim();
		}

		internal static bool p2hVC0IDdhM1hUr7xict()
		{
			return sjcEAGIDYfV6kxXV0cVD == null;
		}
	}

	internal struct QPMv3xBZE1JUNuqO1kLO(XYZ xyz_1, XYZ xyz_2) : IEquatable<QPMv3xBZE1JUNuqO1kLO>
	{
		public readonly XYZ TgJBZ40QF6y = xyz_1;

		public readonly XYZ P1 = xyz_2;

		internal static object YKSdhfIDtLEe8oSSaRV6;

		public bool Equals(QPMv3xBZE1JUNuqO1kLO other)
		{
			if (TgJBZ40QF6y.DistanceTo(other.TgJBZ40QF6y) >= 125.0 / 762.0)
			{
				return false;
			}
			return P1.DistanceTo(other.P1) < 125.0 / 762.0;
		}

		public override bool Equals(object obj)
		{
			if (!(obj is QPMv3xBZE1JUNuqO1kLO other))
			{
				return false;
			}
			return Equals(other);
		}

		public override int GetHashCode()
		{
			return 0;
		}

		internal static bool VLXQigIDzc4cnksoJwsL()
		{
			return YKSdhfIDtLEe8oSSaRV6 == null;
		}
	}

	private static object AfXtHT683sei4wExolyO;

	public btGd1FBZ7In3EuSRZVhY qXhj2OfsEE7(Document document_0, IList<BeamBatchItem> ilist_0, BeamRebarConfig beamRebarConfig_0, XYZ xyz_0, ICollection<string> icollection_0 = null, BeamDesignInput beamDesignInput_0 = null, int int_0 = 0, Dictionary<string, string> dictionary_0 = null, string string_0 = null)
	{
		btGd1FBZ7In3EuSRZVhY btGd1FBZ7In3EuSRZVhY2 = new btGd1FBZ7In3EuSRZVhY();
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			btGd1FBZ7In3EuSRZVhY2.Errors.Add("Khong co BeamBatchItem nao de xu ly.");
			return btGd1FBZ7In3EuSRZVhY2;
		}
		Dictionary<string, Element> dictionary_1 = BWVj2ocji6c(document_0);
		foreach (IGrouping<string, BeamBatchItem> item in from b in ilist_0
			where !string.IsNullOrEmpty(b.GroupName)
			group b by b.GroupName)
		{
			string key = item.Key;
			if (icollection_0 == null || icollection_0.Contains(key))
			{
				try
				{
					aQQj2gyI3Gu(document_0, key, item.ToList(), beamRebarConfig_0, beamDesignInput_0, dictionary_1, btGd1FBZ7In3EuSRZVhY2, null, int_0, null, xyz_0, dictionary_0, string_0);
				}
				catch (Exception ex)
				{
					btGd1FBZ7In3EuSRZVhY2.Errors.Add(key + ": " + ex.Message);
				}
			}
		}
		return btGd1FBZ7In3EuSRZVhY2;
	}

	public btGd1FBZ7In3EuSRZVhY QyKj2qW0bqT(Document document_0, IList<BeamBatchItem> ilist_0, BeamRebarConfig beamRebarConfig_0, BeamDesignInput beamDesignInput_0, Dictionary<string, string> dictionary_0, XYZ xyz_0, int int_0 = 0, Dictionary<string, string> dictionary_1 = null, string string_0 = null)
	{
		btGd1FBZ7In3EuSRZVhY btGd1FBZ7In3EuSRZVhY2 = new btGd1FBZ7In3EuSRZVhY();
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			btGd1FBZ7In3EuSRZVhY2.Errors.Add("Khong co BeamBatchItem nao de xu ly.");
			return btGd1FBZ7In3EuSRZVhY2;
		}
		Dictionary<string, Element> dictionary_2 = new Dictionary<string, Element>();
		foreach (IGrouping<string, BeamBatchItem> item in from b in ilist_0
			where !string.IsNullOrEmpty(b.GroupName)
			group b by b.GroupName)
		{
			string key = item.Key;
			if (!dictionary_0.TryGetValue(key, out var value) || string.IsNullOrEmpty(value))
			{
				btGd1FBZ7In3EuSRZVhY2.UnmatchedGroups.Add(key);
				continue;
			}
			try
			{
				aQQj2gyI3Gu(document_0, key, item.ToList(), beamRebarConfig_0, beamDesignInput_0, dictionary_2, btGd1FBZ7In3EuSRZVhY2, value, int_0, null, xyz_0, dictionary_1, string_0);
			}
			catch (Exception ex)
			{
				btGd1FBZ7In3EuSRZVhY2.Errors.Add(key + ": " + ex.Message);
			}
		}
		return btGd1FBZ7In3EuSRZVhY2;
	}

	private void aQQj2gyI3Gu(Document document_0, string string_0, List<BeamBatchItem> list_0, BeamRebarConfig beamRebarConfig_0, BeamDesignInput beamDesignInput_0, Dictionary<string, Element> dictionary_0, btGd1FBZ7In3EuSRZVhY btGd1FBZ7In3EuSRZVhY_0, string string_1, int int_0, IList<Element> ilist_0, XYZ xyz_0, Dictionary<string, string> dictionary_1, string string_2)
	{
		List<List<string>> source = hC5j24mFAQZ(list_0);
		List<string> qmMBPhb8YPr = source.OrderByDescending((List<string> c) => c.Count).FirstOrDefault() ?? new List<string>();
		int count = qmMBPhb8YPr.Count;
		if (count != 0)
		{
			List<BeamSpanDesignInput> list = fbgj2E42jBJ(list_0, qmMBPhb8YPr, beamRebarConfig_0, beamDesignInput_0);
			if (list.Count != 0)
			{
				MultiSpanDesignResult multiSpanDesignResult;
				try
				{
					multiSpanDesignResult = MultiSpanBeamDesigner.sfpjy5ORPiu(list_0, qmMBPhb8YPr);
				}
				catch (Exception ex)
				{
					btGd1FBZ7In3EuSRZVhY_0.Errors.Add(string_0 + ": Loi tinh toan - " + ex.Message);
					return;
				}
				if (!multiSpanDesignResult.SpanResults.Any((SpanRebarResult sr) => sr.Bottom_CS == "OverLimit" || sr.Top_Left == "OverLimit" || sr.Top_Right == "OverLimit"))
				{
					List<RebarSetModel> list_1 = DesignResultRebarMapper.FoAjfsRVSrD(multiSpanDesignResult, count);
					List<Element> list2 = new List<Element>();
					if (string.IsNullOrEmpty(string_1))
					{
						IList<Element> list3 = ilist_0;
						if (list3 == null)
						{
							list3 = new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming).Cast<Element>()
								.ToList();
						}
						list2 = R9mj2ATAIvF(document_0, string_0, list_0, dictionary_0, list3, xyz_0, int_0);
					}
					else
					{
						string[] array = string_1.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
						foreach (string uniqueId in array)
						{
							Element element = document_0.GetElement(uniqueId);
							if (element != null)
							{
								list2.Add(element);
							}
						}
					}
					if (list2.Count != 0)
					{
						bool flag = false;
						foreach (Element item in list2)
						{
							if (flag)
							{
								break;
							}
							string uniqueId2 = item.UniqueId;
							string text = "";
							Parameter parameter = item.get_Parameter(BuiltInParameter.DOOR_NUMBER);
							object obj;
							if (parameter != null)
							{
								obj = parameter.AsString();
								if (obj != null)
								{
									goto IL_014c;
								}
							}
							else
							{
								obj = null;
							}
							obj = "";
							goto IL_014c;
							IL_014c:
							text = (string)obj;
							if (string.IsNullOrEmpty(text))
							{
								text = string_0;
							}
							BeamBatchItem beamBatchItem_ = list_0.FirstOrDefault((BeamBatchItem b) => b.Location == "Mid" && b.EtabsName == qmMBPhb8YPr[0]) ?? list_0.First();
							BeamConfigRepository.BeamConfigData beamConfigData = fFUj2kevvuK(text, count, beamBatchItem_, list, list_1, qmMBPhb8YPr, list_0, xyz_0);
							if (SpanMappingViewModel.GlobalManualSpanMaps.TryGetValue(uniqueId2, out var value))
							{
								beamConfigData.ManualSpanMap = value;
							}
							string text2 = list_0.FirstOrDefault()?.StoryName;
							string value2 = null;
							if (dictionary_1 != null && !string.IsNullOrEmpty(text2))
							{
								dictionary_1.TryGetValue(text2.Trim().Normalize(NormalizationForm.FormC), out value2);
							}
							if (string.IsNullOrEmpty(value2) || !Directory.Exists(value2))
							{
								value2 = string_2;
							}
							if (!string.IsNullOrEmpty(value2) && !Directory.Exists(value2))
							{
								value2 = null;
							}
							try
							{
								BeamConfigRepository.oqxnzU7thhb(list2, beamConfigData, text, value2, "ETABS", string_0, text2);
								flag = true;
							}
							catch (Exception ex2)
							{
								btGd1FBZ7In3EuSRZVhY_0.Errors.Add($"{string_0} (Revit ID: {item.Id.bqynAg4Pog4()}): {ex2.Message}");
							}
						}
						if (flag)
						{
							btGd1FBZ7In3EuSRZVhY_0.SavedCount++;
							btGd1FBZ7In3EuSRZVhY_0.SavedGroups.Add(string_0);
						}
					}
					else
					{
						btGd1FBZ7In3EuSRZVhY_0.UnmatchedGroups.Add(string_0);
					}
				}
				else
				{
					btGd1FBZ7In3EuSRZVhY_0.Errors.Add(string_0 + ": Co mat cat vuot gioi han (OverLimit) — khong push.");
				}
			}
			else
			{
				btGd1FBZ7In3EuSRZVhY_0.Errors.Add(string_0 + ": Khong lap rap duoc SpanForceEnvelope.");
			}
		}
		else
		{
			btGd1FBZ7In3EuSRZVhY_0.Errors.Add(string_0 + ": Khong co EtabsName.");
		}
	}

	public List<BeamRebarTableRow> g8Xj2a14lGY(IList<BeamBatchItem> ilist_0, BeamRebarConfig beamRebarConfig_0, BeamDesignInput beamDesignInput_0)
	{
		List<BeamRebarTableRow> list = new List<BeamRebarTableRow>();
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return list;
		}
		foreach (IGrouping<string, BeamBatchItem> item in from b in ilist_0
			where !string.IsNullOrEmpty(b.GroupName)
			group b by b.GroupName)
		{
			string key = item.Key;
			List<BeamBatchItem> list2 = item.ToList();
			List<string> ienumerable_ = (from b in list2
				select b.EtabsName into n
				where !string.IsNullOrEmpty(n)
				select n).Distinct().ToList();
			List<string> bepBP6nyRBX = BeamGroupSpatialSorter.pmujwoMY94D(list2, ienumerable_);
			int count = bepBP6nyRBX.Count;
			if (count == 0)
			{
				continue;
			}
			List<BeamSpanDesignInput> list3 = fbgj2E42jBJ(list2, bepBP6nyRBX, beamRebarConfig_0, beamDesignInput_0);
			if (list3.Count == 0)
			{
				continue;
			}
			MultiSpanDesignResult multiSpanDesignResult;
			try
			{
				multiSpanDesignResult = MultiSpanBeamDesigner.sfpjy5ORPiu(list2, bepBP6nyRBX);
			}
			catch
			{
				continue;
			}
			if (!multiSpanDesignResult.SpanResults.Any((SpanRebarResult sr) => sr.Bottom_CS == "OverLimit" || sr.Top_Left == "OverLimit" || sr.Top_Right == "OverLimit"))
			{
				List<RebarSetModel> list_ = DesignResultRebarMapper.FoAjfsRVSrD(multiSpanDesignResult, count);
				BeamBatchItem beamBatchItem_ = list2.FirstOrDefault((BeamBatchItem b) => b.Location == "Mid" && b.EtabsName == bepBP6nyRBX[0]) ?? list2.First();
				BeamConfigRepository.BeamConfigData beamConfigData_ = fFUj2kevvuK(key, count, beamBatchItem_, list3, list_, bepBP6nyRBX, list2);
				List<BeamRebarTableRow> collection = wcHj2KWCKtI(beamConfigData_);
				list.AddRange(collection);
			}
		}
		return list;
	}

	private List<BeamRebarTableRow> wcHj2KWCKtI(BeamConfigRepository.BeamConfigData beamConfigData_0)
	{
		List<BeamRebarTableRow> list = new List<BeamRebarTableRow>();
		int anhBPu1CxrR;
		for (anhBPu1CxrR = 0; anhBPu1CxrR < beamConfigData_0.SpanCount; anhBPu1CxrR++)
		{
			BeamConfigRepository.SpanConfigData spanConfigData = beamConfigData_0.Spans.FirstOrDefault((BeamConfigRepository.SpanConfigData s) => s.Index == anhBPu1CxrR);
			if (spanConfigData == null)
			{
				continue;
			}
			string text = beamConfigData_0.BeamMark;
			if (!string.IsNullOrEmpty(text) && text.EndsWith("-"))
			{
				text = text.TrimEnd('-');
			}
			string sTT = $"{text}-{anhBPu1CxrR + 1}";
			BeamRebarTableRow beamRebarTableRow = new BeamRebarTableRow
			{
				BeamMark = text,
				STT = sTT,
				SpanName = $"Nhịp {anhBPu1CxrR + 1}",
				Dimension = $"{(int)Math.Round(spanConfigData.Width)}x{(int)Math.Round(spanConfigData.Height)}"
			};
			if (anhBPu1CxrR == 0)
			{
				RebarSetModel rebarSetModel = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopMain && x.LayerIndex == 1);
				if (rebarSetModel != null)
				{
					beamRebarTableRow.Main1Top = $"{rebarSetModel.Quantity}{rebarSetModel.Diameter}";
				}
				RebarSetModel rebarSetModel2 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopMain && x.LayerIndex == 2);
				if (rebarSetModel2 != null)
				{
					beamRebarTableRow.Main2Top = $"{rebarSetModel2.Quantity}{rebarSetModel2.Diameter}";
				}
				RebarSetModel rebarSetModel3 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopMain && x.LayerIndex == 3);
				if (rebarSetModel3 != null)
				{
					beamRebarTableRow.Main3Top = $"{rebarSetModel3.Quantity}{rebarSetModel3.Diameter}";
				}
				RebarSetModel rebarSetModel4 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomMain && x.LayerIndex == 1);
				if (rebarSetModel4 != null)
				{
					beamRebarTableRow.Main1Bot = $"{rebarSetModel4.Quantity}{rebarSetModel4.Diameter}";
				}
				RebarSetModel rebarSetModel5 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomMain && x.LayerIndex == 2);
				if (rebarSetModel5 != null)
				{
					beamRebarTableRow.Main2Bot = $"{rebarSetModel5.Quantity}{rebarSetModel5.Diameter}";
				}
				RebarSetModel rebarSetModel6 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomMain && x.LayerIndex == 3);
				if (rebarSetModel6 != null)
				{
					beamRebarTableRow.Main3Bot = $"{rebarSetModel6.Quantity}{rebarSetModel6.Diameter}";
				}
			}
			RebarSetModel rebarSetModel7 = beamConfigData_0.RebarSets.Where((RebarSetModel x) => x.Type == BeamRebarType.Stirrup && x.StartSupportIndex == anhBPu1CxrR).ToList().FirstOrDefault();
			if (rebarSetModel7 != null)
			{
				string value = ((rebarSetModel7.Quantity <= 2) ? "" : $"({rebarSetModel7.Quantity}s)");
				beamRebarTableRow.StirrupLeft = $"{rebarSetModel7.Diameter}a{rebarSetModel7.SpacingSupport}{value}";
				beamRebarTableRow.StirrupMiddle = $"{rebarSetModel7.Diameter}a{rebarSetModel7.SpacingCenter}{value}";
				beamRebarTableRow.StirrupRight = $"{rebarSetModel7.Diameter}a{rebarSetModel7.SpacingSupport}{value}";
			}
			RebarSetModel rebarSetModel8 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.LayerIndex == 1 && x.StartSupportIndex == anhBPu1CxrR);
			if (rebarSetModel8 != null)
			{
				beamRebarTableRow.AddL1LeftTop = $"{rebarSetModel8.Quantity}{rebarSetModel8.Diameter}";
			}
			RebarSetModel rebarSetModel9 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.LayerIndex == 2 && x.StartSupportIndex == anhBPu1CxrR);
			if (rebarSetModel9 != null)
			{
				beamRebarTableRow.AddL2LeftTop = $"{rebarSetModel9.Quantity}{rebarSetModel9.Diameter}";
			}
			RebarSetModel rebarSetModel10 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.LayerIndex == 3 && x.StartSupportIndex == anhBPu1CxrR);
			if (rebarSetModel10 != null)
			{
				beamRebarTableRow.AddL3LeftTop = $"{rebarSetModel10.Quantity}{rebarSetModel10.Diameter}";
			}
			RebarSetModel rebarSetModel11 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.LayerIndex == 1 && x.StartSupportIndex == anhBPu1CxrR + 1);
			if (rebarSetModel11 != null)
			{
				beamRebarTableRow.AddL1RightTop = $"{rebarSetModel11.Quantity}{rebarSetModel11.Diameter}";
			}
			RebarSetModel rebarSetModel12 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.LayerIndex == 2 && x.StartSupportIndex == anhBPu1CxrR + 1);
			if (rebarSetModel12 != null)
			{
				beamRebarTableRow.AddL2RightTop = $"{rebarSetModel12.Quantity}{rebarSetModel12.Diameter}";
			}
			RebarSetModel rebarSetModel13 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.TopAdd && x.LayerIndex == 3 && x.StartSupportIndex == anhBPu1CxrR + 1);
			if (rebarSetModel13 != null)
			{
				beamRebarTableRow.AddL3RightTop = $"{rebarSetModel13.Quantity}{rebarSetModel13.Diameter}";
			}
			RebarSetModel rebarSetModel14 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomAdd && x.LayerIndex == 1 && x.StartSupportIndex == anhBPu1CxrR);
			if (rebarSetModel14 != null)
			{
				beamRebarTableRow.AddL1MidBot = $"{rebarSetModel14.Quantity}{rebarSetModel14.Diameter}";
			}
			RebarSetModel rebarSetModel15 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomAdd && x.LayerIndex == 2 && x.StartSupportIndex == anhBPu1CxrR);
			if (rebarSetModel15 != null)
			{
				beamRebarTableRow.AddL2MidBot = $"{rebarSetModel15.Quantity}{rebarSetModel15.Diameter}";
			}
			RebarSetModel rebarSetModel16 = beamConfigData_0.RebarSets.FirstOrDefault((RebarSetModel x) => x.Type == BeamRebarType.BottomAdd && x.LayerIndex == 3 && x.StartSupportIndex == anhBPu1CxrR);
			if (rebarSetModel16 != null)
			{
				beamRebarTableRow.AddL3MidBot = $"{rebarSetModel16.Quantity}{rebarSetModel16.Diameter}";
			}
			list.Add(beamRebarTableRow);
		}
		return list;
	}

	private List<BeamSpanDesignInput> fbgj2E42jBJ(List<BeamBatchItem> list_0, List<string> list_1, BeamRebarConfig beamRebarConfig_0, BeamDesignInput beamDesignInput_0 = null)
	{
		List<BeamSpanDesignInput> list = new List<BeamSpanDesignInput>();
		List<List<string>> list2 = hC5j24mFAQZ(list_0);
		for (int i = 0; i < list_1.Count; i++)
		{
			HashSet<string> STFBP7sTnXC = new HashSet<string>();
			foreach (List<string> item2 in list2)
			{
				if (i < item2.Count)
				{
					STFBP7sTnXC.Add(item2[i]);
				}
			}
			if (i < list_1.Count && !STFBP7sTnXC.Contains(list_1[i]))
			{
				STFBP7sTnXC.Add(list_1[i]);
			}
			List<BeamBatchItem> source = list_0.Where((BeamBatchItem b) => STFBP7sTnXC.Contains(b.EtabsName)).ToList();
			List<BeamBatchItem> list3 = source.Where((BeamBatchItem b) => b.Location == "Start").ToList();
			List<BeamBatchItem> list4 = source.Where((BeamBatchItem b) => b.Location == "Mid").ToList();
			List<BeamBatchItem> list5 = source.Where((BeamBatchItem b) => b.Location == "End").ToList();
			BeamBatchItem beamBatchItem = list3.OrderByDescending((BeamBatchItem b) => Math.Abs(b.MomentTop)).FirstOrDefault();
			BeamBatchItem beamBatchItem2 = list4.OrderByDescending((BeamBatchItem b) => Math.Abs(b.MomentBot)).FirstOrDefault();
			BeamBatchItem beamBatchItem3 = list5.OrderByDescending((BeamBatchItem b) => Math.Abs(b.MomentTop)).FirstOrDefault();
			BeamBatchItem beamBatchItem4 = beamBatchItem2 ?? beamBatchItem ?? beamBatchItem3 ?? source.FirstOrDefault();
			if (beamBatchItem4 != null)
			{
				double width = ((beamBatchItem4.b <= 0.0) ? 200.0 : beamBatchItem4.b);
				double height = ((beamBatchItem4.h <= 0.0) ? 500.0 : beamBatchItem4.h);
				double cover = ((beamBatchItem4.Cover <= 0.0) ? 30.0 : beamBatchItem4.Cover);
				double m_supLeft = ((list3.Count > 0) ? list3.Max((BeamBatchItem b) => Math.Abs(b.MomentTop)) : (beamBatchItem?.MomentTop ?? 0.0));
				double m_span = ((list4.Count > 0) ? list4.Max((BeamBatchItem b) => Math.Abs(b.MomentBot)) : (beamBatchItem2?.MomentBot ?? 0.0));
				double m_supRight = ((list5.Count > 0) ? list5.Max((BeamBatchItem b) => Math.Abs(b.MomentTop)) : (beamBatchItem3?.MomentTop ?? 0.0));
				double q_left = ((list3.Count > 0) ? list3.Max((BeamBatchItem b) => Math.Abs(b.ShearQ)) : (beamBatchItem?.ShearQ ?? 0.0));
				double q_mid = ((list4.Count > 0) ? list4.Max((BeamBatchItem b) => Math.Abs(b.ShearQ)) : (beamBatchItem2?.ShearQ ?? 0.0));
				double q_right = ((list5.Count > 0) ? list5.Max((BeamBatchItem b) => Math.Abs(b.ShearQ)) : (beamBatchItem3?.ShearQ ?? 0.0));
				double m_ser_span = ((list4.Count > 0) ? list4.Max((BeamBatchItem b) => Math.Abs(b.MomentServiceSBot)) : (beamBatchItem2?.MomentServiceSBot ?? 0.0));
				double m_dh_span = ((list4.Count > 0) ? list4.Max((BeamBatchItem b) => Math.Abs(b.MomentServiceLBot)) : (beamBatchItem2?.MomentServiceLBot ?? 0.0));
				double m_ser_supLeft = ((list3.Count > 0) ? list3.Max((BeamBatchItem b) => Math.Abs(b.MomentServiceSTop)) : (beamBatchItem?.MomentServiceSTop ?? 0.0));
				double m_dh_supLeft = ((list3.Count > 0) ? list3.Max((BeamBatchItem b) => Math.Abs(b.MomentServiceLTop)) : (beamBatchItem?.MomentServiceLTop ?? 0.0));
				double m_ser_supRight = ((list5.Count > 0) ? list5.Max((BeamBatchItem b) => Math.Abs(b.MomentServiceSTop)) : (beamBatchItem3?.MomentServiceSTop ?? 0.0));
				double m_dh_supRight = ((list5.Count > 0) ? list5.Max((BeamBatchItem b) => Math.Abs(b.MomentServiceLTop)) : (beamBatchItem3?.MomentServiceLTop ?? 0.0));
				BeamSpanDesignInput item = new BeamSpanDesignInput
				{
					SpanIndex = i + 1,
					SpanLength = ((beamBatchItem4.SpanLength <= 0.0) ? 4000.0 : beamBatchItem4.SpanLength),
					Width = width,
					Height = height,
					Cover = cover,
					AnalysisMode = beamBatchItem4.AnalysisMode,
					ConcreteGrade = (beamDesignInput_0?.ConcreteGrade ?? ConcreteGrade.B25),
					LongitudinalRebarGrade = (beamDesignInput_0?.LongitudinalRebarGrade ?? RebarGrade.CB400V),
					StirrupRebarGrade = (beamDesignInput_0?.StirrupRebarGrade ?? RebarGrade.CB240T),
					M_supLeft = m_supLeft,
					M_span = m_span,
					M_supRight = m_supRight,
					Q_left = q_left,
					Q_mid = q_mid,
					Q_right = q_right,
					M_ser_span = m_ser_span,
					M_dh_span = m_dh_span,
					M_ser_supLeft = m_ser_supLeft,
					M_dh_supLeft = m_dh_supLeft,
					M_ser_supRight = m_ser_supRight,
					M_dh_supRight = m_dh_supRight,
					CrackLimitShort = 0.4,
					CrackLimitLong = 0.3
				};
				list.Add(item);
			}
		}
		return list;
	}

	public static List<List<string>> hC5j24mFAQZ(List<BeamBatchItem> list_0)
	{
		List<List<string>> list = new List<List<string>>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		var list2 = (from b in list_0
			where !string.IsNullOrEmpty(b.EtabsName)
			group b by b.EtabsName).Select((IGrouping<string, BeamBatchItem> g) =>
		{
			BeamBatchItem any = g.FirstOrDefault((BeamBatchItem b) => b.Location == "Mid") ?? g.First();
			return new
			{
				Name = g.Key,
				Items = g.ToList(),
				Any = any
			};
		}).ToList();
		if (list2.Count != 0)
		{
			List<object> list3 = new List<object>(list2);
			while (list3.Count > 0)
			{
				List<object> list4 = new List<object>();
				list4.Add((dynamic)list3[0]);
				List<object> list5 = list4;
				list3.RemoveAt(0);
				bool flag = true;
				while (flag)
				{
					flag = false;
					for (int num = list3.Count - 1; num >= 0; num--)
					{
						dynamic val = list3[num];
						bool flag2 = false;
						foreach (dynamic item2 in list5)
						{
							if (BeamConfigRepository.IsSpansCollinear(val.Any.X1, val.Any.Y1, val.Any.X2, val.Any.Y2, item2.Any.X1, item2.Any.Y1, item2.Any.X2, item2.Any.Y2))
							{
								flag2 = true;
								break;
							}
						}
						if (flag2)
						{
							list5.Add(val);
							list3.RemoveAt(num);
							flag = true;
						}
					}
				}
				List<BeamBatchItem> list_1 = list5.SelectMany((dynamic f) => (IEnumerable<BeamBatchItem>)f.Items).ToList();
				List<string> ienumerable_ = list5.Select((dynamic f) => (string)f.Name).ToList();
				List<string> item = BeamGroupSpatialSorter.pmujwoMY94D(list_1, ienumerable_);
				list.Add(item);
			}
			return list;
		}
		return list;
	}

	internal Dictionary<string, Element> BWVj2ocji6c(Document document_0, ElementId elementId_0 = null, IList<Element> ilist_0 = null)
	{
		Dictionary<string, Element> dictionary = new Dictionary<string, Element>();
		IEnumerable<Element> enumerable;
		if (ilist_0 == null || ilist_0.Count <= 0)
		{
			FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming);
			if (elementId_0 != null && elementId_0 != ElementId.InvalidElementId)
			{
				filteredElementCollector = filteredElementCollector.WherePasses(new ElementLevelFilter(elementId_0));
			}
			enumerable = filteredElementCollector;
		}
		else
		{
			enumerable = ilist_0;
		}
		foreach (Element item in enumerable)
		{
			string text = item.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
			if (!string.IsNullOrEmpty(text) && !dictionary.ContainsKey(text))
			{
				dictionary[text] = item;
			}
		}
		return dictionary;
	}

	private BeamConfigRepository.BeamConfigData fFUj2kevvuK(string string_0, int int_0, BeamBatchItem beamBatchItem_0, List<BeamSpanDesignInput> list_0, List<RebarSetModel> list_1, List<string> list_2, List<BeamBatchItem> list_3, XYZ xyz_0 = null)
	{
		double byDBZYONs7k = ((xyz_0 == null) ? 0.0 : (xyz_0.X * 0.3048));
		double IDZBZdkyMPr = ((xyz_0 == null) ? 0.0 : (xyz_0.Y * 0.3048));
		List<BeamConfigRepository.SpanConfigData> list = list_0.Select((BeamSpanDesignInput env, int idx) =>
		{
			double x = 0.0;
			double y = 0.0;
			double x2 = 0.0;
			double y2 = 0.0;
			if (list_2 != null && idx < list_2.Count && list_3 != null)
			{
				string Hj5BZtIVaUD = list_2[idx];
				List<BeamBatchItem> source = list_3.Where((BeamBatchItem b) => b.EtabsName == Hj5BZtIVaUD).ToList();
				BeamBatchItem beamBatchItem2 = source.FirstOrDefault((BeamBatchItem b) => b.Location == "Mid") ?? source.FirstOrDefault() ?? beamBatchItem_0;
				if (beamBatchItem2 != null)
				{
					x = beamBatchItem2.X1 + byDBZYONs7k;
					y = beamBatchItem2.Y1 + IDZBZdkyMPr;
					x2 = beamBatchItem2.X2 + byDBZYONs7k;
					y2 = beamBatchItem2.Y2 + IDZBZdkyMPr;
				}
			}
			return new BeamConfigRepository.SpanConfigData
			{
				Index = idx,
				Length = env.SpanLength,
				Width = env.Width,
				Height = env.Height,
				LeftSupportWidth = 200.0,
				RightSupportWidth = 200.0,
				LeftSupportHeight = 0.0,
				RightSupportHeight = 0.0,
				X1 = x,
				Y1 = y,
				X2 = x2,
				Y2 = y2
			};
		}).ToList();
		List<BeamStructuralStirrupModel> list2 = new List<BeamStructuralStirrupModel>();
		for (int num = 0; num < list.Count; num++)
		{
			string bFxBPVB34ca = ((list_2 != null && num < list_2.Count) ? list_2[num] : null);
			BeamBatchItem beamBatchItem = ((bFxBPVB34ca != null && list_3 != null) ? list_3.FirstOrDefault((BeamBatchItem b) => b.EtabsName == bFxBPVB34ca) : null);
			string diameter = ((beamBatchItem != null && beamBatchItem.StirrupDiam > 0) ? $"D{beamBatchItem.StirrupDiam}" : "D8");
			double num2 = ((beamBatchItem != null && beamBatchItem.StirrupSpacing > 0) ? beamBatchItem.StirrupSpacing : 100);
			double spacingCenter = ((num2 * 2.0 <= 200.0) ? (num2 * 2.0) : 200.0);
			BeamStructuralStirrupModel item = new BeamStructuralStirrupModel
			{
				SpanIndex = num,
				SpanName = $"Nhip {num + 1}",
				Diameter = diameter,
				SpacingSupport = num2,
				SpacingCenter = spacingCenter,
				DistributionType = StirrupDistributionType.Files3Zone,
				VerticalIndicesString = "",
				HorizontalIndicesString = ""
			};
			list2.Add(item);
		}
		return new BeamConfigRepository.BeamConfigData
		{
			LastSaved = DateTime.Now,
			BeamMark = string_0,
			RebarInRevitSpace = false,
			SpanCount = int_0,
			BeamWidth = (beamBatchItem_0?.b ?? ((list_0.Count <= 0) ? 200.0 : list_0[0].Width)),
			BeamHeight = (beamBatchItem_0?.h ?? ((list_0.Count <= 0) ? 500.0 : list_0[0].Height)),
			Cover = (beamBatchItem_0?.Cover ?? 30.0),
			Spans = list,
			RebarSets = list_1,
			StructuralStirrups = list2
		};
	}

	private List<Element> R9mj2ATAIvF(Document document_0, string string_0, List<BeamBatchItem> list_0, Dictionary<string, Element> dictionary_0, IList<Element> ilist_0, XYZ xyz_0, int int_0, List<string> list_1 = null)
	{
		List<Element> list = new List<Element>();
		List<List<string>> list2 = hC5j24mFAQZ(list_0);
		switch (int_0)
		{
		case 0:
		case 1:
		{
			string text = ((int_0 == 1 && list2.Count > 0 && list2[0].Count > 0) ? list2[0][0] : string_0);
			string text2;
			if (int_0 == 1)
			{
				text2 = string_0;
			}
			else
			{
				text2 = ((list2.Count > 0 && list2[0].Count > 0) ? list2[0][0] : null);
			}
			foreach (Element item in ilist_0)
			{
				Parameter parameter3 = item.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				object obj3;
				if (parameter3 != null)
				{
					obj3 = parameter3.AsString();
					if (obj3 != null)
					{
						goto IL_005c;
					}
				}
				else
				{
					obj3 = null;
				}
				obj3 = "";
				goto IL_005c;
				IL_005c:
				if (string.Equals((string?)obj3, text, StringComparison.OrdinalIgnoreCase))
				{
					list.Add(item);
				}
			}
			if (list.Count == 0 && !string.IsNullOrEmpty(text2))
			{
				foreach (Element item2 in ilist_0)
				{
					Parameter parameter4 = item2.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					object obj4;
					if (parameter4 != null)
					{
						obj4 = parameter4.AsString();
						if (obj4 != null)
						{
							goto IL_0284;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = "";
					goto IL_0284;
					IL_0284:
					if (string.Equals((string?)obj4, text2, StringComparison.OrdinalIgnoreCase))
					{
						list.Add(item2);
					}
				}
			}
			list_1?.Add($"[GROUP: {string_0}] Map theo Ten (Method={int_0}): Tim thay {list.Count} dam Revit co cung Mark '{text}'.");
			break;
		}
		case 3:
			foreach (Element item3 in ilist_0)
			{
				Parameter parameter = item3.get_Parameter(BuiltInParameter.DOOR_NUMBER);
				object obj;
				if (parameter != null)
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						goto IL_00f6;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_00f6;
				IL_00f6:
				if (string.Equals((string?)obj, string_0, StringComparison.OrdinalIgnoreCase))
				{
					list.Add(item3);
				}
			}
			if (list.Count == 0 && list2.Count > 0 && list2[0].Count > 0)
			{
				string b = list2[0][0];
				foreach (Element item4 in ilist_0)
				{
					Parameter parameter2 = item4.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					object obj2;
					if (parameter2 != null)
					{
						obj2 = parameter2.AsString();
						if (obj2 != null)
						{
							goto IL_0444;
						}
					}
					else
					{
						obj2 = null;
					}
					obj2 = "";
					goto IL_0444;
					IL_0444:
					if (string.Equals((string?)obj2, b, StringComparison.OrdinalIgnoreCase))
					{
						list.Add(item4);
					}
				}
			}
			if (list.Count != 0)
			{
				break;
			}
			foreach (List<string> hm1BPCOZEDB in list2)
			{
				List<BeamBatchItem> list_3 = list_0.Where((BeamBatchItem beamBatchItem) => hm1BPCOZEDB.Contains(beamBatchItem.EtabsName)).ToList();
				Element eZSBPeuTEgf = YNkj2dNR4u6(hm1BPCOZEDB, list_3, ilist_0, xyz_0, string_0, list_1);
				if (eZSBPeuTEgf != null && !list.Any((Element x) => x.UniqueId == eZSBPeuTEgf.UniqueId))
				{
					list.Add(eZSBPeuTEgf);
				}
			}
			break;
		case 2:
			foreach (List<string> mnWBPsaVOit in list2)
			{
				List<BeamBatchItem> list_2 = list_0.Where((BeamBatchItem beamBatchItem) => mnWBPsaVOit.Contains(beamBatchItem.EtabsName)).ToList();
				Element psABPUND5n3 = YNkj2dNR4u6(mnWBPsaVOit, list_2, ilist_0, xyz_0, string_0, list_1);
				if (psABPUND5n3 != null && !list.Any((Element x) => x.UniqueId == psABPUND5n3.UniqueId))
				{
					list.Add(psABPUND5n3);
				}
			}
			break;
		}
		return list;
	}

	public PlanMatchStatus Mggj2F1oI28(Document document_0, string string_0, List<BeamBatchItem> list_0, BeamRebarConfig beamRebarConfig_0, XYZ xyz_0, BeamDesignInput beamDesignInput_0 = null, int int_0 = 0, string string_1 = null)
	{
		List<Element> list = new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming).Cast<Element>()
			.ToList();
		List<Element> list2 = R9mj2ATAIvF(document_0, string_0, list_0, new Dictionary<string, Element>(), list, xyz_0, int_0);
		if (list2.Count != 0)
		{
			List<List<string>> list3 = hC5j24mFAQZ(list_0);
			int count = (list3.OrderByDescending((List<string> c) => c.Count).FirstOrDefault() ?? new List<string>()).Count;
			bool flag = true;
			foreach (Element item in list2)
			{
				BeamConfigRepository.BeamConfigData beamConfigData = O2cj2zRGZnB(item, list, null, string_1);
				if (beamConfigData != null)
				{
					bool flag2 = false;
					if (beamConfigData.Spans != null && beamConfigData.Spans.Count > 0)
					{
						if (int_0 == 0 || int_0 == 1 || int_0 == 3)
						{
							flag2 = beamConfigData.Spans.Count == count;
						}
						else
						{
							double num = xyz_0.X * 0.3048;
							double num2 = xyz_0.Y * 0.3048;
							foreach (List<string> item2 in list3)
							{
								bool flag3 = true;
								foreach (string KKpBPMD3PlZ in item2)
								{
									BeamBatchItem beamBatchItem = list_0.Where((BeamBatchItem b) => b.EtabsName == KKpBPMD3PlZ).ToList().FirstOrDefault();
									if (beamBatchItem != null)
									{
										double IutBPxLgv3g = beamBatchItem.X1 + num;
										double fV6BPmKiasw = beamBatchItem.Y1 + num2;
										double nkpBPjuKMDv = beamBatchItem.X2 + num;
										double MJlBPNTmu4P = beamBatchItem.Y2 + num2;
										if (beamConfigData.Spans.FirstOrDefault((BeamConfigRepository.SpanConfigData s) =>
										{
											if (!(Math.Abs(s.X1 - IutBPxLgv3g) >= 0.3) && Math.Abs(s.Y1 - fV6BPmKiasw) < 0.3 && Math.Abs(s.X2 - nkpBPjuKMDv) < 0.3 && !(Math.Abs(s.Y2 - MJlBPNTmu4P) >= 0.3))
											{
												return true;
											}
											return !(Math.Abs(s.X1 - nkpBPjuKMDv) >= 0.3) && Math.Abs(s.Y1 - MJlBPNTmu4P) < 0.3 && Math.Abs(s.X2 - IutBPxLgv3g) < 0.3 && Math.Abs(s.Y2 - fV6BPmKiasw) < 0.3;
										}) == null)
										{
											flag3 = false;
											break;
										}
									}
								}
								if (flag3)
								{
									flag2 = true;
									break;
								}
							}
						}
					}
					if (!flag2)
					{
						flag = false;
						break;
					}
					continue;
				}
				flag = false;
				break;
			}
			if (flag)
			{
				return PlanMatchStatus.Matched;
			}
			return PlanMatchStatus.NoConfig;
		}
		return PlanMatchStatus.NoRevitMatch;
	}

	internal (PlanMatchStatus, string) IeOj2Yar5Sw(string string_0, List<BeamBatchItem> list_0, Dictionary<string, Element> dictionary_0, IList<Element> ilist_0, XYZ xyz_0, int int_0 = 0, List<string> list_1 = null, string string_1 = null)
	{
		Document document_ = ilist_0.FirstOrDefault()?.Document;
		List<Element> list = R9mj2ATAIvF(document_, string_0, list_0, dictionary_0, ilist_0, xyz_0, int_0, list_1);
		if (list.Count != 0)
		{
			string item = string.Join(";", list.Select((Element e) => e.UniqueId));
			List<List<string>> list2 = hC5j24mFAQZ(list_0);
			int count = (list2.OrderByDescending((List<string> c) => c.Count).FirstOrDefault() ?? new List<string>()).Count;
			bool flag = true;
			foreach (Element item2 in list)
			{
				BeamConfigRepository.BeamConfigData beamConfigData = O2cj2zRGZnB(item2, ilist_0, list_1, string_1);
				if (beamConfigData != null)
				{
					bool flag2 = false;
					if (beamConfigData.Spans != null && beamConfigData.Spans.Count > 0)
					{
						if (int_0 == 0 || int_0 == 1 || int_0 == 3)
						{
							flag2 = beamConfigData.Spans.Count == count;
						}
						else
						{
							double num = xyz_0.X * 0.3048;
							double num2 = xyz_0.Y * 0.3048;
							foreach (List<string> item3 in list2)
							{
								bool flag3 = true;
								foreach (string gOBBPTEA4jW in item3)
								{
									BeamBatchItem beamBatchItem = list_0.Where((BeamBatchItem b) => b.EtabsName == gOBBPTEA4jW).ToList().FirstOrDefault();
									if (beamBatchItem != null)
									{
										double MwvBPZ6K6um = beamBatchItem.X1 + num;
										double MhRBPPsoXo6 = beamBatchItem.Y1 + num2;
										double DWdBPRD1878 = beamBatchItem.X2 + num;
										double uD3BPJhUyNv = beamBatchItem.Y2 + num2;
										if (beamConfigData.Spans.FirstOrDefault((BeamConfigRepository.SpanConfigData s) => (!(Math.Abs(s.X1 - MwvBPZ6K6um) >= 0.3) && Math.Abs(s.Y1 - MhRBPPsoXo6) < 0.3 && Math.Abs(s.X2 - DWdBPRD1878) < 0.3 && !(Math.Abs(s.Y2 - uD3BPJhUyNv) >= 0.3)) || (!(Math.Abs(s.X1 - DWdBPRD1878) >= 0.3) && Math.Abs(s.Y1 - uD3BPJhUyNv) < 0.3 && Math.Abs(s.X2 - MwvBPZ6K6um) < 0.3 && Math.Abs(s.Y2 - MhRBPPsoXo6) < 0.3)) == null)
										{
											flag3 = false;
											break;
										}
									}
								}
								if (flag3)
								{
									flag2 = true;
									break;
								}
							}
						}
					}
					if (!flag2)
					{
						flag = false;
						break;
					}
					continue;
				}
				flag = false;
				break;
			}
			return ((!flag) ? PlanMatchStatus.NoConfig : PlanMatchStatus.Matched, item);
		}
		list_1?.Add("[GROUP: " + string_0 + "] Gom nhieu spans: Khong tim thay dam Revit nao phu hop.");
		list_1?.Add("  ==> KET QUA: KHONG THE SO KHOP!\n");
		return (PlanMatchStatus.NoRevitMatch, null);
	}

	private Element YNkj2dNR4u6(List<string> list_0, List<BeamBatchItem> list_1, IList<Element> ilist_0, XYZ xyz_0, string string_0 = "", List<string> list_2 = null)
	{
		list_2?.Add($"[GROUP: {string_0}] Gom {list_0.Count} spans: {string.Join(", ", list_0)}");
		if (ilist_0 == null || ilist_0.Count == 0 || list_0.Count == 0)
		{
			list_2?.Add("  -> Khong co dam Revit nao de so khop hoac frames ETABS rong.");
			list_2?.Add("  ==> KET QUA: KHONG THE SO KHOP!\n");
			return null;
		}
		XYZ xYZ = xyz_0 ?? XYZ.Zero;
		string lGdBPbD1UWN = list_0[0];
		BeamBatchItem? obj = list_1.Where((BeamBatchItem b) => b.EtabsName == lGdBPbD1UWN).ToList().FirstOrDefault() ?? list_1.First();
		double x = obj.X1 * 3.28084 + xYZ.X;
		double y = obj.Y1 * 3.28084 + xYZ.Y;
		double x2 = obj.X2 * 3.28084 + xYZ.X;
		double y2 = obj.Y2 * 3.28084 + xYZ.Y;
		XYZ xYZ2 = new XYZ(x, y, 0.0);
		XYZ xYZ3 = new XYZ(x2, y2, 0.0);
		_ = 0.5 * (xYZ2 + xYZ3);
		list_2?.Add($"  ETABS First Span '{lGdBPbD1UWN}' (da cong offset): Start=({xYZ2.X * 0.3048:F3}, {xYZ2.Y * 0.3048:F3})m, End=({xYZ3.X * 0.3048:F3}, {xYZ3.Y * 0.3048:F3})m");
		List<XYZ> list = new List<XYZ>();
		foreach (string yCMBPBPXsgu in list_0)
		{
			BeamBatchItem beamBatchItem = list_1.Where((BeamBatchItem b) => b.EtabsName == yCMBPBPXsgu).ToList().FirstOrDefault();
			if (beamBatchItem != null)
			{
				list.Add(new XYZ(beamBatchItem.X1 * 3.28084 + xYZ.X, beamBatchItem.Y1 * 3.28084 + xYZ.Y, 0.0));
				list.Add(new XYZ(beamBatchItem.X2 * 3.28084 + xYZ.X, beamBatchItem.Y2 * 3.28084 + xYZ.Y, 0.0));
			}
		}
		XYZ xYZ4 = XYZ.Zero;
		XYZ xYZ5 = XYZ.Zero;
		if (list.Count < 2)
		{
			xYZ4 = xYZ2;
			xYZ5 = xYZ3;
		}
		else
		{
			double num = -1.0;
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				for (int num3 = num2 + 1; num3 < list.Count; num3++)
				{
					double num4 = list[num2].DistanceTo(list[num3]);
					if (!(num4 <= num))
					{
						num = num4;
						xYZ4 = list[num2];
						xYZ5 = list[num3];
					}
				}
			}
		}
		list_2?.Add($"  ETABS Group Bound: Start=({xYZ4.X * 0.3048:F3}, {xYZ4.Y * 0.3048:F3})m, End=({xYZ5.X * 0.3048:F3}, {xYZ5.Y * 0.3048:F3})m");
		Element element = null;
		double num5 = double.MaxValue;
		string value = "";
		double num6 = 3.9370078740157477;
		double num7 = 1.9685039370078738;
		foreach (Element item in ilist_0)
		{
			if (!(item.Location is LocationCurve { Curve: var curve }))
			{
				continue;
			}
			XYZ xYZ6 = new XYZ(curve.GetEndPoint(0).X, curve.GetEndPoint(0).Y, 0.0);
			XYZ xYZ7 = new XYZ(curve.GetEndPoint(1).X, curve.GetEndPoint(1).Y, 0.0);
			XYZ xYZ8 = 0.5 * (xYZ6 + xYZ7);
			Parameter parameter = item.get_Parameter(BuiltInParameter.DOOR_NUMBER);
			object obj2;
			if (parameter != null)
			{
				obj2 = parameter.AsString();
				if (obj2 != null)
				{
					goto IL_038f;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "";
			goto IL_038f;
			IL_038f:
			string value2 = (string)obj2;
			string name = item.Name;
			string value3 = item.Id.bqynAg4Pog4().ToString();
			double num8 = xYZ6.DistanceTo(xYZ2);
			double num9 = xYZ7.DistanceTo(xYZ3);
			double num10 = xYZ6.DistanceTo(xYZ3);
			double num11 = xYZ7.DistanceTo(xYZ2);
			if ((num8 >= num6 || num9 >= num6) && (num10 >= num6 || !(num11 < num6)))
			{
				double num12 = xYZ6.DistanceTo(xYZ4);
				double num13 = xYZ7.DistanceTo(xYZ5);
				double num14 = xYZ6.DistanceTo(xYZ5);
				double num15 = xYZ7.DistanceTo(xYZ4);
				if ((num12 >= num6 || num13 >= num6) && (num14 >= num6 || !(num15 < num6)))
				{
					double num16 = vlLj2p62DLK(xYZ6, xYZ4, xYZ5);
					double num17 = vlLj2p62DLK(xYZ7, xYZ4, xYZ5);
					if (num16 >= num7 || !(num17 < num7))
					{
						if (0.5 * (num16 + num17) < 9.84251968503937)
						{
							list_2?.Add($"    [Lech Tim] Revit ID={value3} '{value2}': Lech tim Start={num16 * 0.3048:F3}m, End={num17 * 0.3048:F3}m (collinearTolerance={num7 * 0.3048:F2}m)");
						}
						continue;
					}
					double val = MFKj2tunXJi(xYZ4, xYZ6, xYZ7);
					double val2 = MFKj2tunXJi(xYZ5, xYZ6, xYZ7);
					double num18 = Math.Min(val, val2);
					double num19 = Math.Max(val, val2);
					if (num18 > 1.3 || !(num19 >= -0.3))
					{
						list_2?.Add($"    [Collinear but No Overlap] Revit ID={value3} '{value2}': tInterval=[{num18:F2}, {num19:F2}]");
						continue;
					}
					XYZ xYZ9 = xYZ5 - xYZ4;
					XYZ source = xYZ7 - xYZ6;
					double num20 = xYZ9.AngleTo(source);
					if (!(num20 <= Math.PI / 2.0))
					{
						num20 = Math.PI - num20;
					}
					if (num20 >= Math.PI / 12.0)
					{
						list_2?.Add($"    [Collinear but Angle Too Large] Revit ID={value3} '{value2}': Angle={num20 * 180.0 / Math.PI:F1} deg");
						continue;
					}
					XYZ source2 = 0.5 * (xYZ4 + xYZ5);
					double num21 = xYZ8.DistanceTo(source2) + 1.0;
					list_2?.Add($"    -> Revit ID={value3} '{value2}' ({name}): KHOP FUZZY (collinear)! DistToLineStart={num16 * 0.3048:F3}m, DistToLineEnd={num17 * 0.3048:F3}m, tInterval=[{num18:F2}, {num19:F2}], score={num21 * 0.3048:F3}m");
					if (num21 < num5)
					{
						num5 = num21;
						element = item;
						value = $"Fuzzy Collinear Overlap Match (tInterval=[{num18:F2}, {num19:F2}], score={num21 * 0.3048:F3}m)";
					}
				}
				else
				{
					double num22 = Math.Min(num12 + num13, num14 + num15) + 0.1;
					list_2?.Add($"    -> Revit ID={value3} '{value2}' ({name}): KHOP ENTIRE GROUP! Score={num22 * 0.3048:F3}m");
					if (num22 < num5)
					{
						num5 = num22;
						element = item;
						value = $"Entire Group Match (score={num22 * 0.3048:F3}m)";
					}
				}
			}
			else
			{
				double num23 = Math.Min(num8 + num9, num10 + num11);
				list_2?.Add($"    -> Revit ID={value3} '{value2}' ({name}): KHOP FIRST SPAN! Score={num23 * 0.3048:F3}m");
				if (num23 < num5)
				{
					num5 = num23;
					element = item;
					value = $"First Span Match (score={num23 * 0.3048:F3}m)";
				}
			}
		}
		if (element == null)
		{
			list_2?.Add("  ==> KET QUA: KHONG THE SO KHOP!\n");
			goto IL_0e9e;
		}
		Parameter parameter2 = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj3;
		if (parameter2 != null)
		{
			obj3 = parameter2.AsString();
			if (obj3 != null)
			{
				goto IL_0e08;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "";
		goto IL_0e08;
		IL_0e9e:
		return element;
		IL_0e08:
		string value4 = (string)obj3;
		list_2?.Add($"  ==> CHON MATCH: Revit ID={element.Id.bqynAg4Pog4()} '{value4}' qua '{value}'\n");
		goto IL_0e9e;
	}

	private double vlLj2p62DLK(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		XYZ xYZ = xyz_2 - xyz_1;
		XYZ xYZ2 = xyz_0 - xyz_1;
		if (xYZ.GetLength() >= 1E-06)
		{
			XYZ xYZ3 = xYZ.Normalize();
			double num = xYZ2.DotProduct(xYZ3);
			XYZ source = xyz_1 + xYZ3 * num;
			return xyz_0.DistanceTo(source);
		}
		return xYZ2.GetLength();
	}

	private double MFKj2tunXJi(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		XYZ xYZ = xyz_2 - xyz_1;
		XYZ xYZ2 = xyz_0 - xyz_1;
		double length = xYZ.GetLength();
		if (length >= 1E-06)
		{
			XYZ source = xYZ.Normalize();
			return xYZ2.DotProduct(source) / length;
		}
		return 0.0;
	}

	public BeamConfigRepository.BeamConfigData O2cj2zRGZnB(Element element_0, IEnumerable<Element> ienumerable_0, List<string> list_0 = null, string string_0 = null)
	{
		if (element_0 != null)
		{
			BeamConfigRepository.BeamConfigData beamConfigData = BeamConfigRepository.yyenzC66aJr(element_0, element_0.UniqueId, element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString(), null, string_0);
			if (beamConfigData == null || beamConfigData.Spans == null || beamConfigData.Spans.Count <= 0)
			{
				if (element_0.Location is LocationCurve { Curve: var curve })
				{
					XYZ endPoint = curve.GetEndPoint(0);
					XYZ endPoint2 = curve.GetEndPoint(1);
					XYZ xYZ = new XYZ(endPoint.X, endPoint.Y, 0.0);
					XYZ xYZ2 = new XYZ(endPoint2.X, endPoint2.Y, 0.0);
					XYZ xYZ3 = (xYZ2 - xYZ).Normalize();
					double num = 2.0;
					double num2 = Math.PI / 12.0;
					Document document = element_0.Document;
					IEnumerable<Element> enumerable = ienumerable_0;
					if (enumerable == null || !enumerable.Any() || enumerable.Count() < 5)
					{
						ElementId levelId = element_0.LevelId;
						FilteredElementCollector filteredElementCollector = new FilteredElementCollector(document).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming);
						if (levelId != null && levelId != ElementId.InvalidElementId)
						{
							filteredElementCollector = filteredElementCollector.WherePasses(new ElementLevelFilter(levelId));
						}
						enumerable = filteredElementCollector.Cast<Element>().ToList();
					}
					list_0?.Add($"  [Fallback Search] Target={element_0.Id.bqynAg4Pog4()} (Mark={element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()}). Tim trong {enumerable.Count()} dam dong truc.");
					foreach (Element item in enumerable)
					{
						if (item.Id == element_0.Id || !(item.Location is LocationCurve { Curve: var curve2 }))
						{
							continue;
						}
						XYZ endPoint3 = curve2.GetEndPoint(0);
						XYZ endPoint4 = curve2.GetEndPoint(1);
						if (Math.Abs(endPoint3.Z - endPoint.Z) > 5.0)
						{
							continue;
						}
						XYZ xYZ4 = new XYZ(endPoint3.X, endPoint3.Y, 0.0);
						XYZ xYZ5 = new XYZ(endPoint4.X, endPoint4.Y, 0.0);
						XYZ source = (xYZ5 - xYZ4).Normalize();
						double num3 = xYZ3.AngleTo(source);
						if (!(num3 <= Math.PI / 2.0))
						{
							num3 = Math.PI - num3;
						}
						if (num3 > num2)
						{
							continue;
						}
						XYZ xYZ6 = xYZ2 - xYZ;
						XYZ xYZ7 = xYZ4 - xYZ;
						XYZ xYZ8 = xYZ5 - xYZ;
						if (xYZ6.GetLength() < 1E-06)
						{
							continue;
						}
						XYZ xYZ9 = xYZ6.Normalize();
						double num4 = xYZ7.DotProduct(xYZ9);
						XYZ source2 = xYZ + xYZ9 * num4;
						double num5 = xYZ4.DistanceTo(source2);
						double num6 = xYZ8.DotProduct(xYZ9);
						XYZ source3 = xYZ + xYZ9 * num6;
						double num7 = xYZ5.DistanceTo(source3);
						if (num5 > num || num7 > num)
						{
							continue;
						}
						double num8 = Math.Min(Math.Min(xYZ.DistanceTo(xYZ4), xYZ.DistanceTo(xYZ5)), Math.Min(xYZ2.DistanceTo(xYZ4), xYZ2.DistanceTo(xYZ5)));
						if (num8 > 30.0)
						{
							continue;
						}
						Parameter parameter = item.get_Parameter(BuiltInParameter.DOOR_NUMBER);
						object obj;
						if (parameter != null)
						{
							obj = parameter.AsString();
							if (obj != null)
							{
								goto IL_0307;
							}
						}
						else
						{
							obj = null;
						}
						obj = "";
						goto IL_0307;
						IL_0307:
						string text = (string)obj;
						BeamConfigRepository.BeamConfigData beamConfigData2 = BeamConfigRepository.yyenzC66aJr(item, item.UniqueId, text, null, string_0);
						list_0?.Add($"    Checking elem={item.Id.bqynAg4Pog4()} (Mark={text}): Angle={num3 * 180.0 / Math.PI:F1} deg, DistStart={num5 * 304.8:F1}mm, DistEnd={num7 * 304.8:F1}mm, Gap={num8 * 304.8:F1}mm, HasConfig={beamConfigData2 != null}");
						if (beamConfigData2 != null && beamConfigData2.Spans != null && beamConfigData2.Spans.Count > 0)
						{
							list_0?.Add($"    ==> CHON CONFIG TU DAM DONG TRUC: ID={item.Id.bqynAg4Pog4()} (Mark={text})");
							return beamConfigData2;
						}
					}
					list_0?.Add("  ==> KHONG TIM THAY CONFIG FALLBACK DONG TRUC.");
					return null;
				}
				return null;
			}
			list_0?.Add("  -> Load config truc tiep tu UniqueId '" + element_0.UniqueId + "' thanh cong.");
			return beamConfigData;
		}
		return null;
	}

	internal static bool GwKci968ZXneUKpGbnx8()
	{
		return AfXtHT683sei4wExolyO == null;
	}
}

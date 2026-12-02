using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.RevitToCadBridge.Models;

using Floor = Autodesk.Revit.DB.Floor;
using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using Wall = Autodesk.Revit.DB.Wall;

public static class FoundationDetailExtractor
{
	private struct h9HpShJUYN2N8WTaBf3V(double double_0, double double_1)
	{
		public double X = double_0;

		public double Y = double_1;

		internal static object xE1aoy25Vdlcxsn76xlK;

		internal static bool WJn79I25nJXbQPWZZgBe()
		{
			return xE1aoy25Vdlcxsn76xlK == null;
		}
	}

	private sealed class aDFDwxJUd45ICEa6Fkbb
	{
		public double EchJUpg5AZm;

		public double uSlJUtCDdJe;

		public double yqtJUzd0VPh;

		public List<XYZ> FPZJLV4pp4h = new List<XYZ>();

		internal static object pHIUqS25H56buU8C7YCW;

		internal static bool PTh0xX25UgkC1M7itEUm()
		{
			return pHIUqS25H56buU8C7YCW == null;
		}
	}

	private sealed class g20TjyJLn3KCCSoliBEG
	{
		public double yRwJLstUjYH;

		public double a2uJLHUPj8E;

		public double vCnJLUfnJRr;

		public double L3cJLLZkYfa;

		public double jriJLCQbreM;

		public double WMaJLi5WfwE;

		public double QFcJLeIhijG;

		public bool dFwJLl6XfO8;

		public bool TbeJLMwxVWf;

		public double K3EJL9c8dZK;

		public List<aDFDwxJUd45ICEa6Fkbb> Qh8JLxHCBd4 = new List<aDFDwxJUd45ICEa6Fkbb>();

		private static object UwwYHo25CFtob9x0l4GW;

		public double DxMm => BridgeDocumentContext.QGVeGvTfyTK(Math.Max(0.0, a2uJLHUPj8E - yRwJLstUjYH));

		public double DyMm => BridgeDocumentContext.QGVeGvTfyTK(Math.Max(0.0, L3cJLLZkYfa - vCnJLUfnJRr));

		public double DzMm => BridgeDocumentContext.QGVeGvTfyTK(Math.Max(0.0, WMaJLi5WfwE - jriJLCQbreM));

		public double PlanAreaEstMm2 => DxMm * DyMm;

		internal static bool aKuaQa25igpL55YquAqa()
		{
			return UwwYHo25CFtob9x0l4GW == null;
		}
	}

	private sealed class fPdq7rJLmslarAUr9W9i
	{
		public Element HLLJLjbppsG;

		public long oKRJLN2ZlW2;

		public double YGuJLcd5RxZ;

		public double Uc9JLTifiKQ;

		public double EmhJL3lbE6v;

		public double CYOJLZIE6eb;

		public double EdVJLPYXu94;

		public double LengthMm;

		public bool zLAJLRmVHuZ;

		public string hEKJLJIZs8p;

		public string ABaJLDjj27T;

		internal static object wgJXHL25lfjjhejcOAwW;

		internal static bool Ie6Hdi25Ml8ilKkXrU0O()
		{
			return wgJXHL25lfjjhejcOAwW == null;
		}
	}

	private sealed class KyPgSCJLbUWJHeFdy4G2
	{
		public Element i4qJLv1iOQY;

		public long ILlJLB30S69;

		public string YvCJLGgspjq;

		public string rcBJLhhjZtH;

		public string FZhJLwaoJqM;

		public bool kH9JLQSsPrE;

		public double pjwJL62nFtH;

		public double aZnJLrbvRsj;

		public double cnwJLXFhIxv;

		public double kkGJL0HRQj6;

		public double tJoJL2uMAf8;

		public double KoIJLfLsuv1;

		public List<g20TjyJLn3KCCSoliBEG> b0XJLIp2sF4 = new List<g20TjyJLn3KCCSoliBEG>();

		public List<fPdq7rJLmslarAUr9W9i> sF7JLyJkuum = new List<fPdq7rJLmslarAUr9W9i>();

		public List<fPdq7rJLmslarAUr9W9i> zqmJLSRdp8C = new List<fPdq7rJLmslarAUr9W9i>();

		public List<long> XiLJLWVFRV0 = new List<long>();

		public long? SBcJL8gV2DH;

		public double? X1pJL5b3iPQ;

		public double? H04JLuIl0PG;

		private static object SpNDlj25xD5kAFWPwcBr;

		internal static bool WPCpBy25mWO5VQWbhDbR()
		{
			return SpNDlj25xD5kAFWPwcBr == null;
		}
	}

	private sealed class YmtTsIJL1LD9VYGDgw7o
	{
		public Element MsyJL7HDeF9;

		public long lhqJLObffGH;

		public string Mark;

		public double TyrJLqItDQ3;

		public double HWwJLgrUofQ;

		public double lpcJLaBVFxy;

		public double Fs0JLKYwLr7;

		public double QfMJLEwucbg;

		public double zK2JL4NgBZN;

		public XYZ DNNJLooOniX;

		public XYZ swBJLkFgano;

		internal static object LnGbDQ25Nn16DsHhJU7Q;

		internal static bool BkrG6225cEwXJFpRtYRO()
		{
			return LnGbDQ25Nn16DsHhJU7Q == null;
		}
	}

	private sealed class hdBYlQJLA9Fk7F7eTQeK
	{
		public Wall J2VJLFKfYZU;

		public double QkrJLYbTqUo;

		public double hcaJLdoe8UA;

		public double pBxJLpUKvkZ;

		public double ml1JLtsxgoK;

		public double YosJLz9p1q4;

		public double SwlJCVclWe3;

		public double WidthMm;

		public bool I5KJCnoXsa2;

		internal static object RUQuap253LniMarsaOa8;

		internal static bool t0RoYT25ZLBgkkokgRNw()
		{
			return RUQuap253LniMarsaOa8 == null;
		}
	}

	private sealed class oMvyW8JCsopppxoq5oFO
	{
		public FamilyInstance LieJCHaDCl2;

		public string Mark;

		public double UUcJCUeG110;

		public double uxpJCL0n8yL;

		public double ztNJCCSxT6L;

		public double C7gJCiX2cWo;

		public double FOCJCeXWBgm;

		public double GXbJClXEyO8;

		public double tBjJCMoq8Be;

		public double LqTJC96dxLJ;

		internal static object KY7itf25Rsg48dVva9DF;

		internal static bool wUx35325JteJxidnkI0I()
		{
			return KY7itf25Rsg48dVva9DF == null;
		}
	}

	private sealed class YtClgRJCxLbD9xBoum3i
	{
		public Guid Id;

		public string Mark;

		public string GridXName;

		public string GridYName;

		public double ySYJCmMuLC6;

		public double m3XJCj56qB6;

		public bool ISFJCNWLAQN;

		public double bFxJCcTbOiN;

		public double NiKJCTrdq7o;

		public double qBnJC3g4LkT;

		public double efrJCZbanCi;

		public double iy8JCP7EChU;

		public int Nx;

		public int Ny;

		public double JIkJCRWeMUt;

		public string VeeJCJyAFpK;

		public HashSet<long> elDJCD5p6mq = new HashSet<long>();

		private static object iEU2h525bRbpQ417rTWQ;

		internal static bool HTkiTJ25vWIijt29lB5Q()
		{
			return iEU2h525bRbpQ417rTWQ == null;
		}
	}

	private sealed class PZFjN0JCb938Jfm8iehu
	{
		public string Kind;

		public string Bs8JCvyZWsG;

		public bool cHRJCBPoXsH;

		public string G1xJCG3Jh85;

		public string sQQJChrnZdu;

		public Dictionary<string, object> F1bJCwaSwU0;

		public double SbTJCQ8Yidd;

		public double rO7JC6x9LV1;

		public double FVSJCrSTnQH;

		public List<long> K5UJCX4yyYZ = new List<long>();

		private static object PShSR725GQPTWDbOuONC;

		internal static bool Jcpreu25hGywnyUUFUqN()
		{
			return PShSR725GQPTWDbOuONC == null;
		}
	}

	private sealed class OqS0u8JC0pmvv8beUCyV
	{
		public double oTJJC28whOe;

		public double HkYJCfXBgLc;

		public Dictionary<string, object> xxWJCIkmbxM;

		private static object yZ9VQb25QxZLVEoq2o6b;

		internal static bool amRwSj256FYfw5pY6Thb()
		{
			return yZ9VQb25QxZLVEoq2o6b == null;
		}
	}

	private static readonly object TWAe6qSwt1w;

	private static readonly double[] JXYe6gJ0f9E;

	private static readonly string[] AFQe6aEBk2u;

	private static readonly string[] kwCe6KKlfAo;

	private static object HWDG1wQja2c2PUVLurfE;

	public static List<Dictionary<string, object>> mQTeQQnfaKV(BridgeDocumentContext bridgeDocumentContext_0, BridgeExportOptions bridgeExportOptions_0, ISet<long> iset_0, IList<Dictionary<string, object>> ilist_0, List<string> list_0, out Dictionary<string, object> dictionary_0)
	{
		dictionary_0 = null;
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		if (bridgeDocumentContext_0 == null || bridgeDocumentContext_0.Doc == null)
		{
			return list;
		}
		if (bridgeExportOptions_0 == null)
		{
			bridgeExportOptions_0 = new BridgeExportOptions();
		}
		if (list_0 == null)
		{
			list_0 = new List<string>();
		}
		Document doc = bridgeDocumentContext_0.Doc;
		string text = vbGe6Icnjvh(bridgeExportOptions_0.ConcreteGrade, "B25");
		string text2 = v5te6yR7mut(bridgeExportOptions_0.MainSteelGrade, "CB400-V");
		string text3 = v5te6yR7mut(bridgeExportOptions_0.StirrupSteelGrade, "CB240-T");
		IList<Element> list2;
		try
		{
			list2 = new FilteredElementCollector(doc).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements();
		}
		catch (Exception ex)
		{
			list_0.Add("Khong the quet phan tu OST_StructuralFoundation: " + ex.Message);
			return list;
		}
		if (list2 == null || list2.Count == 0)
		{
			return list;
		}
		Dictionary<string, object> dictionary = bridgeDocumentContext_0.u4YeG2jm050();
		List<YtClgRJCxLbD9xBoum3i> list_1 = KbdeQudTuTC(ilist_0, dictionary);
		List<YmtTsIJL1LD9VYGDgw7o> list_2 = g0FeQARWC8n(doc);
		List<hdBYlQJLA9Fk7F7eTQeK> list_3 = cBTeQF5uS6A(doc);
		List<oMvyW8JCsopppxoq5oFO> list_4 = XuseQYcbA1n(doc);
		Dictionary<long, long> dictionary2 = new Dictionary<long, long>();
		Dictionary<long, List<long>> dictionary3 = new Dictionary<long, List<long>>();
		for (int i = 0; i < list2.Count; i++)
		{
			if (!(list2[i] is FamilyInstance { IsValidObject: not false } familyInstance))
			{
				continue;
			}
			try
			{
				ICollection<ElementId> subComponentIds = familyInstance.GetSubComponentIds();
				if (subComponentIds == null || subComponentIds.Count <= 0)
				{
					continue;
				}
				long num = familyInstance.Id.HRlnAakAwKx();
				List<long> list3 = new List<long>();
				foreach (ElementId item in subComponentIds)
				{
					if (!(item == null) && !(item == ElementId.InvalidElementId))
					{
						long num2 = item.HRlnAakAwKx();
						dictionary2[num2] = num;
						list3.Add(num2);
					}
				}
				if (list3.Count > 0)
				{
					dictionary3[num] = list3;
				}
			}
			catch
			{
			}
		}
		HashSet<long> hashSet_ = null;
		if (bridgeExportOptions_0.Scope == BridgeScopeMode.SelectedLevels && bridgeExportOptions_0.SelectedLevelIds != null && bridgeExportOptions_0.SelectedLevelIds.Count > 0)
		{
			hashSet_ = new HashSet<long>(bridgeExportOptions_0.SelectedLevelIds);
		}
		Dictionary<long, fPdq7rJLmslarAUr9W9i> dictionary4 = new Dictionary<long, fPdq7rJLmslarAUr9W9i>();
		List<fPdq7rJLmslarAUr9W9i> list4 = new List<fPdq7rJLmslarAUr9W9i>();
		List<KyPgSCJLbUWJHeFdy4G2> list5 = new List<KyPgSCJLbUWJHeFdy4G2>();
		List<KyPgSCJLbUWJHeFdy4G2> list6 = new List<KyPgSCJLbUWJHeFdy4G2>();
		using (Options options_ = new Options
		{
			ComputeReferences = false,
			DetailLevel = ViewDetailLevel.Medium
		})
		{
			for (int j = 0; j < list2.Count; j++)
			{
				Element element = list2[j];
				if (element == null || !element.IsValidObject)
				{
					continue;
				}
				try
				{
					long num3 = element.Id.HRlnAakAwKx();
					List<g20TjyJLn3KCCSoliBEG> list7 = o4DeQKwqQUX(element, options_);
					BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
					if (list7.Count == 0 && boundingBoxXYZ == null)
					{
						continue;
					}
					string text4 = xWZe62PBAov(doc, element);
					string string_ = Dcoe60lb7ep(element);
					if (element is WallFoundation || element is Floor || !YBPeQo5u84o(element, num3, text4, list7, boundingBoxXYZ, dictionary2.ContainsKey(num3), out var fPdq7rJLmslarAUr9W9i_))
					{
						KyPgSCJLbUWJHeFdy4G2 kyPgSCJLbUWJHeFdy4G = WqkeQkDbtLO(element, num3, string_, text4, list7, boundingBoxXYZ);
						if (kyPgSCJLbUWJHeFdy4G != null)
						{
							if (!q4pe6C1sRRP(kyPgSCJLbUWJHeFdy4G))
							{
								list6.Add(kyPgSCJLbUWJHeFdy4G);
							}
							else
							{
								list5.Add(kyPgSCJLbUWJHeFdy4G);
							}
						}
					}
					else
					{
						dictionary4[num3] = fPdq7rJLmslarAUr9W9i_;
						list4.Add(fPdq7rJLmslarAUr9W9i_);
					}
				}
				catch (Exception ex2)
				{
					list_0.Add("Bo qua phan tu mong ID " + element.Id.HRlnAakAwKx().ToString((IFormatProvider?)TWAe6qSwt1w) + ": " + ex2.Message);
				}
			}
		}
		List<KyPgSCJLbUWJHeFdy4G2> list8 = new List<KyPgSCJLbUWJHeFdy4G2>();
		for (int k = 0; k < list6.Count; k++)
		{
			KyPgSCJLbUWJHeFdy4G2 kyPgSCJLbUWJHeFdy4G2 = list6[k];
			double num4 = BridgeDocumentContext.QGVeGvTfyTK(kyPgSCJLbUWJHeFdy4G2.KoIJLfLsuv1 - kyPgSCJLbUWJHeFdy4G2.tJoJL2uMAf8);
			if (num4 >= 30.0 && num4 <= 240.0 && kyPgSCJLbUWJHeFdy4G2.sF7JLyJkuum.Count == 0 && !kyPgSCJLbUWJHeFdy4G2.kH9JLQSsPrE)
			{
				bool flag = false;
				for (int l = 0; l < list6.Count; l++)
				{
					if (k != l)
					{
						KyPgSCJLbUWJHeFdy4G2 kyPgSCJLbUWJHeFdy4G3 = list6[l];
						if (!(BridgeDocumentContext.QGVeGvTfyTK(kyPgSCJLbUWJHeFdy4G3.KoIJLfLsuv1 - kyPgSCJLbUWJHeFdy4G3.tJoJL2uMAf8) <= num4 + 40.0) && Math.Abs(BridgeDocumentContext.QGVeGvTfyTK(kyPgSCJLbUWJHeFdy4G3.tJoJL2uMAf8 - kyPgSCJLbUWJHeFdy4G2.KoIJLfLsuv1)) <= 80.0 && kyPgSCJLbUWJHeFdy4G2.pjwJL62nFtH <= kyPgSCJLbUWJHeFdy4G3.pjwJL62nFtH + BridgeDocumentContext.A9CeGB6unEF(120.0) && kyPgSCJLbUWJHeFdy4G2.aZnJLrbvRsj >= kyPgSCJLbUWJHeFdy4G3.aZnJLrbvRsj - BridgeDocumentContext.A9CeGB6unEF(120.0) && kyPgSCJLbUWJHeFdy4G2.cnwJLXFhIxv <= kyPgSCJLbUWJHeFdy4G3.cnwJLXFhIxv + BridgeDocumentContext.A9CeGB6unEF(120.0) && kyPgSCJLbUWJHeFdy4G2.kkGJL0HRQj6 >= kyPgSCJLbUWJHeFdy4G3.kkGJL0HRQj6 - BridgeDocumentContext.A9CeGB6unEF(120.0))
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					list5.Add(kyPgSCJLbUWJHeFdy4G2);
					continue;
				}
			}
			list8.Add(kyPgSCJLbUWJHeFdy4G2);
		}
		List<KyPgSCJLbUWJHeFdy4G2> list9 = new List<KyPgSCJLbUWJHeFdy4G2>();
		for (int m = 0; m < list8.Count; m++)
		{
			KyPgSCJLbUWJHeFdy4G2 kyPgSCJLbUWJHeFdy4G4 = list8[m];
			if (WlCe6icrvVf(bridgeDocumentContext_0, (Element)(object)kyPgSCJLbUWJHeFdy4G4, iset_0, hashSet_, dictionary3))
			{
				list9.Add(kyPgSCJLbUWJHeFdy4G4);
			}
		}
		HashSet<long> hashSet = new HashSet<long>();
		List<fPdq7rJLmslarAUr9W9i> list10 = new List<fPdq7rJLmslarAUr9W9i>();
		for (int n = 0; n < list9.Count; n++)
		{
			KyPgSCJLbUWJHeFdy4G2 kyPgSCJLbUWJHeFdy4G5 = list9[n];
			U8Ue6UndlHW(kyPgSCJLbUWJHeFdy4G5, list5);
			for (int num5 = 0; num5 < kyPgSCJLbUWJHeFdy4G5.sF7JLyJkuum.Count; num5++)
			{
				list10.Add(kyPgSCJLbUWJHeFdy4G5.sF7JLyJkuum[num5]);
			}
			if (dictionary3.TryGetValue(kyPgSCJLbUWJHeFdy4G5.ILlJLB30S69, out var value))
			{
				for (int num6 = 0; num6 < value.Count; num6++)
				{
					long num7 = value[num6];
					kyPgSCJLbUWJHeFdy4G5.XiLJLWVFRV0.Add(num7);
					if (dictionary4.TryGetValue(num7, out var value2))
					{
						Jlae6hSoWNi(kyPgSCJLbUWJHeFdy4G5.zqmJLSRdp8C, value2);
						if (hashSet.Add(num7))
						{
							list10.Add(value2);
						}
					}
				}
			}
			double num8 = BridgeDocumentContext.A9CeGB6unEF(180.0);
			double num9 = BridgeDocumentContext.A9CeGB6unEF(450.0);
			double num10 = (kyPgSCJLbUWJHeFdy4G5.KoIJLfLsuv1 - kyPgSCJLbUWJHeFdy4G5.tJoJL2uMAf8) * 0.85 + BridgeDocumentContext.A9CeGB6unEF(100.0);
			for (int num11 = 0; num11 < list4.Count; num11++)
			{
				fPdq7rJLmslarAUr9W9i fPdq7rJLmslarAUr9W9i2 = list4[num11];
				if (hashSet.Contains(fPdq7rJLmslarAUr9W9i2.oKRJLN2ZlW2) || (dictionary2.TryGetValue(fPdq7rJLmslarAUr9W9i2.oKRJLN2ZlW2, out var value3) && value3 != kyPgSCJLbUWJHeFdy4G5.ILlJLB30S69) || fPdq7rJLmslarAUr9W9i2.YGuJLcd5RxZ < kyPgSCJLbUWJHeFdy4G5.pjwJL62nFtH - num8 || fPdq7rJLmslarAUr9W9i2.YGuJLcd5RxZ > kyPgSCJLbUWJHeFdy4G5.aZnJLrbvRsj + num8 || fPdq7rJLmslarAUr9W9i2.Uc9JLTifiKQ < kyPgSCJLbUWJHeFdy4G5.cnwJLXFhIxv - num8 || fPdq7rJLmslarAUr9W9i2.Uc9JLTifiKQ > kyPgSCJLbUWJHeFdy4G5.kkGJL0HRQj6 + num8)
				{
					continue;
				}
				double num12 = fPdq7rJLmslarAUr9W9i2.CYOJLZIE6eb - kyPgSCJLbUWJHeFdy4G5.tJoJL2uMAf8;
				if (!(num12 < 0.0 - num9) && !(num12 > num10) && !(fPdq7rJLmslarAUr9W9i2.EmhJL3lbE6v >= kyPgSCJLbUWJHeFdy4G5.tJoJL2uMAf8 - BridgeDocumentContext.A9CeGB6unEF(200.0)))
				{
					Jlae6hSoWNi(kyPgSCJLbUWJHeFdy4G5.zqmJLSRdp8C, fPdq7rJLmslarAUr9W9i2);
					if (hashSet.Add(fPdq7rJLmslarAUr9W9i2.oKRJLN2ZlW2))
					{
						list10.Add(fPdq7rJLmslarAUr9W9i2);
					}
				}
			}
		}
		for (int num13 = 0; num13 < list4.Count; num13++)
		{
			fPdq7rJLmslarAUr9W9i fPdq7rJLmslarAUr9W9i3 = list4[num13];
			if (!hashSet.Contains(fPdq7rJLmslarAUr9W9i3.oKRJLN2ZlW2) && fPdq7rJLmslarAUr9W9i3.HLLJLjbppsG != null && Tmhe6ewYNQH(bridgeDocumentContext_0, fPdq7rJLmslarAUr9W9i3.HLLJLjbppsG, fPdq7rJLmslarAUr9W9i3.oKRJLN2ZlW2, iset_0, hashSet_))
			{
				list10.Add(fPdq7rJLmslarAUr9W9i3);
			}
		}
		List<PZFjN0JCb938Jfm8iehu> list11 = new List<PZFjN0JCb938Jfm8iehu>();
		for (int num14 = 0; num14 < list9.Count; num14++)
		{
			KyPgSCJLbUWJHeFdy4G2 kyPgSCJLbUWJHeFdy4G6 = list9[num14];
			try
			{
				PZFjN0JCb938Jfm8iehu pZFjN0JCb938Jfm8iehu = IhweQ6GUmeK(bridgeDocumentContext_0, bridgeExportOptions_0, kyPgSCJLbUWJHeFdy4G6, text, text2, text3, list_2, list_3, list_4, list_1, list_0);
				if (pZFjN0JCb938Jfm8iehu != null)
				{
					list11.Add(pZFjN0JCb938Jfm8iehu);
				}
			}
			catch (Exception ex3)
			{
				list_0.Add("Khong the trich xuat mong '" + (kyPgSCJLbUWJHeFdy4G6.rcBJLhhjZtH ?? kyPgSCJLbUWJHeFdy4G6.ILlJLB30S69.ToString((IFormatProvider?)TWAe6qSwt1w)) + "': " + ex3.Message);
			}
		}
		List<object> list12 = new List<object>();
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HashSet<long> hashSet3 = new HashSet<long>();
		ff9eQy9REc8(bridgeDocumentContext_0, list11, hashSet2, hashSet3, list_0, list, list12);
		if (list10.Count > 0)
		{
			NrbeQI0GASS(bridgeDocumentContext_0, bridgeExportOptions_0, list10, hashSet3, text, text2, text3, hashSet2, list);
		}
		if (!bridgeExportOptions_0.IncludeFoundationPlan || list12.Count <= 0)
		{
			dictionary_0 = null;
		}
		else
		{
			object value4 = ((dictionary != null && dictionary.TryGetValue("x", out var value5) && value5 != null) ? value5 : new List<object>());
			object value6 = ((dictionary != null && dictionary.TryGetValue("y", out var value7) && value7 != null) ? value7 : new List<object>());
			double num15 = ((bridgeExportOptions_0.PlanScale <= 0.0) ? 100.0 : bridgeExportOptions_0.PlanScale);
			string value8 = BridgeDocumentContext.j6QeG6XvvT7("FPLAN:" + bridgeDocumentContext_0.DocumentKey).ToString();
			dictionary_0 = new Dictionary<string, object>
			{
				["planId"] = value8,
				["title"] = "MẶT BẰNG MÓNG",
				["scale"] = num15,
				["gridsX"] = value4,
				["gridsY"] = value6,
				["autoJunctions"] = true,
				["placements"] = list12
			};
		}
		return list;
	}

	private static PZFjN0JCb938Jfm8iehu IhweQ6GUmeK(BridgeDocumentContext bridgeDocumentContext_0, BridgeExportOptions bridgeExportOptions_0, object object_2, object object_3, object object_4, object object_5, List<YmtTsIJL1LD9VYGDgw7o> list_0, List<hdBYlQJLA9Fk7F7eTQeK> list_1, List<oMvyW8JCsopppxoq5oFO> list_2, List<YtClgRJCxLbD9xBoum3i> list_3, List<string> list_4)
	{
		List<fPdq7rJLmslarAUr9W9i> list = new List<fPdq7rJLmslarAUr9W9i>();
		for (int i = 0; i < ((KyPgSCJLbUWJHeFdy4G2)object_2).sF7JLyJkuum.Count; i++)
		{
			Jlae6hSoWNi(list, ((KyPgSCJLbUWJHeFdy4G2)object_2).sF7JLyJkuum[i]);
		}
		for (int j = 0; j < ((KyPgSCJLbUWJHeFdy4G2)object_2).zqmJLSRdp8C.Count; j++)
		{
			Jlae6hSoWNi(list, ((KyPgSCJLbUWJHeFdy4G2)object_2).zqmJLSRdp8C[j]);
		}
		List<h9HpShJUYN2N8WTaBf3V> list2 = DooeQdgVeVI(bridgeDocumentContext_0, (List<g20TjyJLn3KCCSoliBEG>)object_2);
		ByOeQpUhnPS(((KyPgSCJLbUWJHeFdy4G2)object_2).i4qJLv1iOQY, list2, out var h9HpShJUYN2N8WTaBf3V_, out var h9HpShJUYN2N8WTaBf3V_2);
		JHqe63LWo9w(list2, h9HpShJUYN2N8WTaBf3V_, out var double_, out var double_2);
		JHqe63LWo9w(list2, h9HpShJUYN2N8WTaBf3V_2, out var double_3, out var double_4);
		double val = double_2 - double_;
		double val2 = double_4 - double_3;
		double num = Math.Max(val, val2);
		double num2 = Math.Min(val, val2);
		PZFjN0JCb938Jfm8iehu pZFjN0JCb938Jfm8iehu;
		if (list.Count > 0)
		{
			pZFjN0JCb938Jfm8iehu = XG2eQ0i6Zc5(bridgeDocumentContext_0, bridgeExportOptions_0, object_2, list, list2, object_3, object_4, object_5, list_0, list_2, list_3);
		}
		else
		{
			pZFjN0JCb938Jfm8iehu = ((!((KyPgSCJLbUWJHeFdy4G2)object_2).kH9JLQSsPrE && (num2 <= 1.0 || !(num / num2 >= 3.5) || !(num >= 2500.0))) ? EsReQfO2wRk(bridgeDocumentContext_0, bridgeExportOptions_0, object_2, list2, object_3, object_4, object_5, list_0, list_2, list_3) : RMmeQ2CYkgs(bridgeDocumentContext_0, bridgeExportOptions_0, object_2, list2, object_3, object_4, object_5, list_0, list_1, list_3, list_4));
		}
		if (pZFjN0JCb938Jfm8iehu != null)
		{
			pZFjN0JCb938Jfm8iehu.K5UJCX4yyYZ = ltQeQr3pDfJ((List<fPdq7rJLmslarAUr9W9i>)object_2);
			if (pZFjN0JCb938Jfm8iehu.F1bJCwaSwU0 != null)
			{
				pZFjN0JCb938Jfm8iehu.F1bJCwaSwU0["sourceRevitIds"] = ucceQXtIs8M(pZFjN0JCb938Jfm8iehu.K5UJCX4yyYZ);
			}
		}
		return pZFjN0JCb938Jfm8iehu;
	}

	private static List<long> ltQeQr3pDfJ(List<fPdq7rJLmslarAUr9W9i> list_0)
	{
		HashSet<long> hashSet = new HashSet<long>();
		if (list_0 != null)
		{
			if (((KyPgSCJLbUWJHeFdy4G2)(object)list_0).ILlJLB30S69 > 0L)
			{
				hashSet.Add(((KyPgSCJLbUWJHeFdy4G2)(object)list_0).ILlJLB30S69);
			}
			if (((KyPgSCJLbUWJHeFdy4G2)(object)list_0).SBcJL8gV2DH.HasValue && ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).SBcJL8gV2DH.Value > 0L)
			{
				hashSet.Add(((KyPgSCJLbUWJHeFdy4G2)(object)list_0).SBcJL8gV2DH.Value);
			}
			for (int i = 0; i < ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).XiLJLWVFRV0.Count; i++)
			{
				if (((KyPgSCJLbUWJHeFdy4G2)(object)list_0).XiLJLWVFRV0[i] > 0L)
				{
					hashSet.Add(((KyPgSCJLbUWJHeFdy4G2)(object)list_0).XiLJLWVFRV0[i]);
				}
			}
			for (int j = 0; j < ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).sF7JLyJkuum.Count; j++)
			{
				long oKRJLN2ZlW = ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).sF7JLyJkuum[j].oKRJLN2ZlW2;
				if (oKRJLN2ZlW > 0L)
				{
					hashSet.Add(oKRJLN2ZlW);
				}
			}
			for (int k = 0; k < ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).zqmJLSRdp8C.Count; k++)
			{
				long oKRJLN2ZlW2 = ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).zqmJLSRdp8C[k].oKRJLN2ZlW2;
				if (oKRJLN2ZlW2 > 0L)
				{
					hashSet.Add(oKRJLN2ZlW2);
				}
			}
		}
		List<long> list = new List<long>(hashSet);
		list.Sort();
		return list;
	}

	private static List<object> ucceQXtIs8M(IEnumerable<long> ienumerable_0)
	{
		List<object> list = new List<object>();
		if (ienumerable_0 != null)
		{
			foreach (long item in ienumerable_0)
			{
				list.Add(item);
			}
			return list;
		}
		return list;
	}

	private static PZFjN0JCb938Jfm8iehu XG2eQ0i6Zc5(BridgeDocumentContext bridgeDocumentContext_0, BridgeExportOptions bridgeExportOptions_0, object object_2, List<fPdq7rJLmslarAUr9W9i> list_0, List<h9HpShJUYN2N8WTaBf3V> list_1, object object_3, object object_4, object object_5, List<YmtTsIJL1LD9VYGDgw7o> list_2, List<oMvyW8JCsopppxoq5oFO> list_3, List<YtClgRJCxLbD9xBoum3i> list_4)
	{
		ByOeQpUhnPS(((KyPgSCJLbUWJHeFdy4G2)object_2).i4qJLv1iOQY, list_1, out var h9HpShJUYN2N8WTaBf3V_, out var h9HpShJUYN2N8WTaBf3V_2);
		hh7e6VxissV(ref h9HpShJUYN2N8WTaBf3V_, ref h9HpShJUYN2N8WTaBf3V_2);
		JHqe63LWo9w(list_1, h9HpShJUYN2N8WTaBf3V_, out var double_, out var double_2);
		JHqe63LWo9w(list_1, h9HpShJUYN2N8WTaBf3V_2, out var double_3, out var double_4);
		double num = 0.5 * (double_ + double_2);
		double num2 = 0.5 * (double_3 + double_4);
		h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V2 = new h9HpShJUYN2N8WTaBf3V(h9HpShJUYN2N8WTaBf3V_.X * num + h9HpShJUYN2N8WTaBf3V_2.X * num2, h9HpShJUYN2N8WTaBf3V_.Y * num + h9HpShJUYN2N8WTaBf3V_2.Y * num2);
		List<h9HpShJUYN2N8WTaBf3V> list = new List<h9HpShJUYN2N8WTaBf3V>(list_1.Count);
		for (int i = 0; i < list_1.Count; i++)
		{
			list.Add(ywue6TJrovF(list_1[i], h9HpShJUYN2N8WTaBf3V2, h9HpShJUYN2N8WTaBf3V_, h9HpShJUYN2N8WTaBf3V_2));
		}
		List<h9HpShJUYN2N8WTaBf3V> list2 = BCFe6MBPwrK(XK8e6lkRxTF(list));
		double double_5 = Math.Max(double_2 - double_, 500.0);
		double double_6 = Math.Max(double_4 - double_3, 500.0);
		double num3 = MeWe6uYNDEl(fN6e61D2EGN(double_5, 10.0), 500.0, 20000.0);
		double num4 = MeWe6uYNDEl(fN6e61D2EGN(double_6, 10.0), 500.0, 20000.0);
		bool flag = true;
		if (list2.Count >= 3)
		{
			double num5 = Math.Abs(hMOe6jVN7UF(list2));
			double num6 = Math.Max(1.0, (double_2 - double_) * (double_4 - double_3));
			if (list2.Count != 4 || Math.Abs(num5 - num6) > 0.04 * num6)
			{
				flag = false;
			}
		}
		double double_7 = uOhe6BfXrs0(list_0);
		double_7 = MeWe6uYNDEl(fN6e61D2EGN(double_7, 10.0), 150.0, 3000.0);
		string text = tZEe6G6yUwl(list_0, double_7);
		double num7 = MeWe6uYNDEl(fN6e61D2EGN(BridgeDocumentContext.QGVeGvTfyTK(((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1 - ((KyPgSCJLbUWJHeFdy4G2)object_2).tJoJL2uMAf8), 10.0), 300.0, 5000.0);
		double num8 = Math.Round(bridgeDocumentContext_0.Bh7eGwltOY6(((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1), 0);
		List<h9HpShJUYN2N8WTaBf3V> list3 = new List<h9HpShJUYN2N8WTaBf3V>(list_0.Count);
		double num9 = 0.0;
		for (int j = 0; j < list_0.Count; j++)
		{
			bridgeDocumentContext_0.qmmeGQHG1aI(new XYZ(list_0[j].YGuJLcd5RxZ, list_0[j].Uc9JLTifiKQ, 0.0), out var double_8, out var double_9);
			h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V3 = ywue6TJrovF(new h9HpShJUYN2N8WTaBf3V(double_8, double_9), h9HpShJUYN2N8WTaBf3V2, h9HpShJUYN2N8WTaBf3V_, h9HpShJUYN2N8WTaBf3V_2);
			list3.Add(new h9HpShJUYN2N8WTaBf3V(Math.Round(h9HpShJUYN2N8WTaBf3V3.X, 0), Math.Round(h9HpShJUYN2N8WTaBf3V3.Y, 0)));
			double num10 = BridgeDocumentContext.QGVeGvTfyTK(list_0[j].CYOJLZIE6eb - ((KyPgSCJLbUWJHeFdy4G2)object_2).tJoJL2uMAf8);
			if (!(num10 <= num9))
			{
				num9 = num10;
			}
		}
		list3.Sort((h9HpShJUYN2N8WTaBf3V a, h9HpShJUYN2N8WTaBf3V b) =>
		{
			int num22 = Math.Round(a.Y / 20.0).CompareTo(Math.Round(b.Y / 20.0));
			return (num22 == 0) ? a.X.CompareTo(b.X) : num22;
		});
		XYZ xyz_ = new XYZ(0.5 * (((KyPgSCJLbUWJHeFdy4G2)object_2).pjwJL62nFtH + ((KyPgSCJLbUWJHeFdy4G2)object_2).aZnJLrbvRsj), 0.5 * (((KyPgSCJLbUWJHeFdy4G2)object_2).cnwJLXFhIxv + ((KyPgSCJLbUWJHeFdy4G2)object_2).kkGJL0HRQj6), ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1);
		bridgeDocumentContext_0.T4heGXEjl4o(xyz_, out var string_, out var _, out var string_2, out var _);
		List<Dictionary<string, object>> list4 = YaYeQSnq85P(bridgeDocumentContext_0, object_2, h9HpShJUYN2N8WTaBf3V2, h9HpShJUYN2N8WTaBf3V_, h9HpShJUYN2N8WTaBf3V_2, num3, num4, list_2, list_4, string_, out var bool_);
		List<object> list5 = new List<object>();
		if (!flag && list2.Count >= 3 && Fcxe69Y5PXt(list2))
		{
			List<h9HpShJUYN2N8WTaBf3V> list6 = new List<h9HpShJUYN2N8WTaBf3V>(list3);
			for (int num11 = 0; num11 < list4.Count; num11++)
			{
				double double_12 = ToDouble(list4[num11]["offsetX"], 0.0);
				double double_13 = ToDouble(list4[num11]["offsetY"], 0.0);
				list6.Add(new h9HpShJUYN2N8WTaBf3V(double_12, double_13));
			}
			bool flag2 = false;
			for (int num12 = 0; num12 < list6.Count; num12++)
			{
				if (!(jnye6xO5sik(list2, list6[num12]) >= -35.0))
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				List<h9HpShJUYN2N8WTaBf3V> list7 = new List<h9HpShJUYN2N8WTaBf3V>(list2);
				double num13 = Math.Min(250.0, double_7 * 0.5 + 100.0);
				for (int num14 = 0; num14 < list6.Count; num14++)
				{
					h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V4 = list6[num14];
					list7.Add(new h9HpShJUYN2N8WTaBf3V(h9HpShJUYN2N8WTaBf3V4.X - num13, h9HpShJUYN2N8WTaBf3V4.Y - num13));
					list7.Add(new h9HpShJUYN2N8WTaBf3V(h9HpShJUYN2N8WTaBf3V4.X + num13, h9HpShJUYN2N8WTaBf3V4.Y - num13));
					list7.Add(new h9HpShJUYN2N8WTaBf3V(h9HpShJUYN2N8WTaBf3V4.X + num13, h9HpShJUYN2N8WTaBf3V4.Y + num13));
					list7.Add(new h9HpShJUYN2N8WTaBf3V(h9HpShJUYN2N8WTaBf3V4.X - num13, h9HpShJUYN2N8WTaBf3V4.Y + num13));
				}
				List<h9HpShJUYN2N8WTaBf3V> list8 = BCFe6MBPwrK(XK8e6lkRxTF(list7));
				if (list8.Count >= 3 && Fcxe69Y5PXt(list8))
				{
					list2 = list8;
				}
			}
			List<h9HpShJUYN2N8WTaBf3V> list9 = new List<h9HpShJUYN2N8WTaBf3V>(list2.Count);
			for (int num15 = 0; num15 < list2.Count; num15++)
			{
				list9.Add(new h9HpShJUYN2N8WTaBf3V(Math.Round(list2[num15].X, 0), Math.Round(list2[num15].Y, 0)));
			}
			list9 = BCFe6MBPwrK(list9);
			if (list9.Count < 3 || !Fcxe69Y5PXt(list9))
			{
				flag = true;
			}
			else
			{
				list2 = list9;
				uoOe6ZAYPL0(list2, out var double_14, out var double_15, out var double_16, out var double_17);
				num3 = MeWe6uYNDEl(Math.Round(double_15 - double_14, 0), 500.0, 20000.0);
				num4 = MeWe6uYNDEl(Math.Round(double_17 - double_16, 0), 500.0, 20000.0);
				for (int num16 = 0; num16 < list3.Count; num16++)
				{
					list3[num16] = s1me6mNbJed(list2, list3[num16], 5.0);
				}
				for (int num17 = 0; num17 < list4.Count; num17++)
				{
					h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_3 = new h9HpShJUYN2N8WTaBf3V(ToDouble(list4[num17]["offsetX"], 0.0), ToDouble(list4[num17]["offsetY"], 0.0));
					h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V5 = s1me6mNbJed(list2, h9HpShJUYN2N8WTaBf3V_3, 5.0);
					list4[num17]["offsetX"] = Math.Round(h9HpShJUYN2N8WTaBf3V5.X, 0);
					list4[num17]["offsetY"] = Math.Round(h9HpShJUYN2N8WTaBf3V5.Y, 0);
				}
				for (int num18 = 0; num18 < list2.Count; num18++)
				{
					list5.Add(new List<object>
					{
						list2[num18].X,
						list2[num18].Y
					});
				}
			}
		}
		if (flag)
		{
			for (int num19 = 0; num19 < list3.Count; num19++)
			{
				num3 = MeWe6uYNDEl(Math.Max(num3, 2.0 * Math.Abs(list3[num19].X) + 100.0), 500.0, 20000.0);
				num4 = MeWe6uYNDEl(Math.Max(num4, 2.0 * Math.Abs(list3[num19].Y) + 100.0), 500.0, 20000.0);
				list3[num19] = new h9HpShJUYN2N8WTaBf3V(MeWe6uYNDEl(list3[num19].X, (0.0 - num3) * 0.5 + 10.0, num3 * 0.5 - 10.0), MeWe6uYNDEl(list3[num19].Y, (0.0 - num4) * 0.5 + 10.0, num4 * 0.5 - 10.0));
			}
			bake6P0MNEf(list4, num3, num4);
		}
		List<object> list10 = new List<object>(list3.Count);
		for (int num20 = 0; num20 < list3.Count; num20++)
		{
			list10.Add(new Dictionary<string, object>
			{
				["x"] = Math.Round(list3[num20].X, 0),
				["y"] = Math.Round(list3[num20].Y, 0),
				["name"] = "P" + (num20 + 1).ToString((IFormatProvider?)TWAe6qSwt1w)
			});
		}
		double? num21 = null;
		if (!(num9 < 30.0) && num9 <= num7 * 0.5)
		{
			num21 = Math.Round(num9, 0);
		}
		string value;
		if (text == "Bored")
		{
			value = ((double_7 < 800.0) ? "8d20" : "12d20");
		}
		else
		{
			value = ((double_7 < 400.0) ? "4d16" : "6d18");
		}
		string value2 = ((num7 < 700.0) ? "" : "d12a200");
		string text2 = ((num3 * num4 <= 9000000.0 && !(num7 >= 900.0)) ? "d16a150" : "d16a150");
		string text3 = ((num7 < 900.0) ? null : "d12a200");
		qdseQ7kreU0(bridgeDocumentContext_0.Doc, bridgeExportOptions_0, ((KyPgSCJLbUWJHeFdy4G2)object_2).i4qJLv1iOQY, ((KyPgSCJLbUWJHeFdy4G2)object_2).tJoJL2uMAf8, ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1, h9HpShJUYN2N8WTaBf3V_, h9HpShJUYN2N8WTaBf3V_2, text2, text2, text3, text3, bool_0: true, out var dictionary_, out var dictionary_2);
		string value3 = ((dictionary_2 == null) ? null : "d12a1000");
		Dictionary<string, object> value4 = V2ieQ1IhSoT(bridgeDocumentContext_0, object_2, list_3);
		Dictionary<string, object> value5 = NYue6LWgsyI(object_2);
		Dictionary<string, object> f1bJCwaSwU = new Dictionary<string, object>
		{
			["kind"] = "PileCap",
			["mark"] = ((!string.IsNullOrWhiteSpace(((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH)) ? ((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH : "DC1"),
			["count"] = 1.0,
			["concrete"] = object_3,
			["steel"] = object_4,
			["tieSteel"] = object_5,
			["topLevel"] = num8,
			["h"] = num7,
			["bottomCover"] = null,
			["sideCover"] = null,
			["topCover"] = null,
			["lean"] = value5,
			["columns"] = list4.Cast<object>().ToList(),
			["bottom"] = dictionary_,
			["top"] = dictionary_2,
			["chairs"] = value3,
			["groundBeam"] = value4,
			["gridXName"] = string_,
			["gridYName"] = string_2,
			["outline"] = list5,
			["bx"] = num3,
			["by"] = num4,
			["pileKind"] = text,
			["pileSize"] = double_7,
			["piles"] = list10,
			["pileEmbed"] = ((!num21.HasValue) ? null : ((object)num21.Value)),
			["pileDowels"] = value,
			["pileDowelAnchor"] = null,
			["pileDowelBelow"] = null,
			["pileDowelEnd"] = "Straight",
			["pileDowelHookLeg"] = null,
			["phcPlugPlate"] = true,
			["sideBars"] = value2
		};
		double fVSJCrSTnQH = Math.Atan2(h9HpShJUYN2N8WTaBf3V_.Y, h9HpShJUYN2N8WTaBf3V_.X) * 180.0 / Math.PI;
		string g1xJCG3Jh = QQHe6wEodTf(num3, num4, list5, num7, num8, text, double_7, list3, list4, dictionary_, dictionary_2, bool_);
		bool bool_2;
		return new PZFjN0JCb938Jfm8iehu
		{
			Kind = "PileCap",
			Bs8JCvyZWsG = wDwe6fUImIa(((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH, out bool_2),
			cHRJCBPoXsH = bool_2,
			G1xJCG3Jh85 = g1xJCG3Jh,
			sQQJChrnZdu = ((KyPgSCJLbUWJHeFdy4G2)object_2).YvCJLGgspjq,
			F1bJCwaSwU0 = f1bJCwaSwU,
			SbTJCQ8Yidd = h9HpShJUYN2N8WTaBf3V2.X,
			rO7JC6x9LV1 = h9HpShJUYN2N8WTaBf3V2.Y,
			FVSJCrSTnQH = fVSJCrSTnQH
		};
	}

	private static PZFjN0JCb938Jfm8iehu RMmeQ2CYkgs(BridgeDocumentContext bridgeDocumentContext_0, BridgeExportOptions bridgeExportOptions_0, object object_2, List<h9HpShJUYN2N8WTaBf3V> list_0, object object_3, object object_4, object object_5, List<YmtTsIJL1LD9VYGDgw7o> list_1, List<hdBYlQJLA9Fk7F7eTQeK> list_2, List<YtClgRJCxLbD9xBoum3i> list_3, List<string> list_4)
	{
		AlNeQtACpHw(((KyPgSCJLbUWJHeFdy4G2)object_2).i4qJLv1iOQY, list_0, out var h9HpShJUYN2N8WTaBf3V_, out var h9HpShJUYN2N8WTaBf3V_2);
		JHqe63LWo9w(list_0, h9HpShJUYN2N8WTaBf3V_, out var double_, out var double_2);
		JHqe63LWo9w(list_0, h9HpShJUYN2N8WTaBf3V_2, out var double_3, out var double_4);
		double num = Math.Max(1000.0, double_2 - double_);
		double num2 = Math.Max(500.0, double_4 - double_3);
		double num3 = 0.5 * (double_3 + double_4);
		double num4 = 0.5 * (double_ + double_2);
		h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_3 = new h9HpShJUYN2N8WTaBf3V(h9HpShJUYN2N8WTaBf3V_.X * num4 + h9HpShJUYN2N8WTaBf3V_2.X * num3, h9HpShJUYN2N8WTaBf3V_.Y * num4 + h9HpShJUYN2N8WTaBf3V_2.Y * num3);
		XYZ xyz_ = new XYZ(0.5 * (((KyPgSCJLbUWJHeFdy4G2)object_2).pjwJL62nFtH + ((KyPgSCJLbUWJHeFdy4G2)object_2).aZnJLrbvRsj), 0.5 * (((KyPgSCJLbUWJHeFdy4G2)object_2).cnwJLXFhIxv + ((KyPgSCJLbUWJHeFdy4G2)object_2).kkGJL0HRQj6), ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1);
		bridgeDocumentContext_0.T4heGXEjl4o(xyz_, out var string_, out var _, out var string_2, out var _);
		List<OqS0u8JC0pmvv8beUCyV> list = ifAeQWOl275(bridgeDocumentContext_0, object_2, h9HpShJUYN2N8WTaBf3V_3, h9HpShJUYN2N8WTaBf3V_, h9HpShJUYN2N8WTaBf3V_2, num, num2, list_1, list_3, string_);
		double fVSJCrSTnQH = Math.Atan2(h9HpShJUYN2N8WTaBf3V_.Y, h9HpShJUYN2N8WTaBf3V_.X) * 180.0 / Math.PI;
		double num5 = Math.Round(bridgeDocumentContext_0.Bh7eGwltOY6(((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1), 0);
		double num6 = BridgeDocumentContext.QGVeGvTfyTK(((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1 - ((KyPgSCJLbUWJHeFdy4G2)object_2).tJoJL2uMAf8);
		Dictionary<string, object> value = NYue6LWgsyI(object_2);
		Dictionary<string, object> dictionary_2;
		if (list.Count != 0)
		{
			list.Sort((OqS0u8JC0pmvv8beUCyV a, OqS0u8JC0pmvv8beUCyV b) => a.oTJJC28whOe.CompareTo(b.oTJJC28whOe));
			List<OqS0u8JC0pmvv8beUCyV> list2 = new List<OqS0u8JC0pmvv8beUCyV>();
			for (int num7 = 0; num7 < list.Count; num7++)
			{
				if (list2.Count == 0 || !(list[num7].oTJJC28whOe - list2[list2.Count - 1].oTJJC28whOe < 1000.0))
				{
					list2.Add(list[num7]);
				}
				else
				{
					list_4.Add("Mong bang '" + (((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH ?? ((KyPgSCJLbUWJHeFdy4G2)object_2).ILlJLB30S69.ToString((IFormatProvider?)TWAe6qSwt1w)) + "': gop cot qua gan (< 1000mm) de dam bao dieu kien nhip mong bang.");
				}
			}
			double oTJJC28whOe = list2[0].oTJJC28whOe;
			double oTJJC28whOe2 = list2[list2.Count - 1].oTJJC28whOe;
			double num8 = -0.5 * num;
			double num9 = 0.5 * num;
			double double_7 = Math.Max(0.0, oTJJC28whOe - num8);
			double double_8 = Math.Max(0.0, num9 - oTJJC28whOe2);
			double num10 = 300.0;
			for (int num11 = 0; num11 < list2.Count; num11++)
			{
				double num12 = ToDouble(list2[num11].xxWJCIkmbxM["h"], 300.0);
				if (!(num12 <= num10))
				{
					num10 = num12;
				}
			}
			double num13 = MeWe6uYNDEl(fN6e61D2EGN(num2, 10.0), 600.0, 20000.0);
			zMCe6sUiYEY((List<g20TjyJLn3KCCSoliBEG>)object_2, num13, num6, num10, out var double_9, out var double_10, out var double_11, out var double_12);
			h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V2 = new h9HpShJUYN2N8WTaBf3V(h9HpShJUYN2N8WTaBf3V_3.X + h9HpShJUYN2N8WTaBf3V_.X * oTJJC28whOe, h9HpShJUYN2N8WTaBf3V_3.Y + h9HpShJUYN2N8WTaBf3V_.Y * oTJJC28whOe);
			List<object> list3 = new List<object>(list2.Count);
			List<object> list4 = new List<object>(Math.Max(0, list2.Count - 1));
			for (int num14 = 0; num14 < list2.Count; num14++)
			{
				Dictionary<string, object> xxWJCIkmbxM = list2[num14].xxWJCIkmbxM;
				double num15 = MeWe6uYNDEl(ToDouble(xxWJCIkmbxM["b"], 300.0), 150.0, 3000.0);
				double num16 = MeWe6uYNDEl(Math.Min(ToDouble(xxWJCIkmbxM["h"], 300.0), num13 - 20.0), 150.0, 3000.0);
				double num17 = ((num14 != 0) ? Math.Max(1000.0 * (double)num14, Math.Round(list2[num14].oTJJC28whOe - oTJJC28whOe, 0)) : 0.0);
				if (num14 > 0)
				{
					double num18 = ToDouble(((Dictionary<string, object>)list3[num14 - 1])["offsetX"], 0.0);
					if (num17 - num18 < 1000.0)
					{
						num17 = num18 + 1000.0;
					}
				}
				double num19 = Math.Max(0.0, 0.5 * (num13 - num16) - 1.0);
				double num20 = MeWe6uYNDEl(Math.Round(list2[num14].HkYJCfXBgLc, 0), 0.0 - num19, num19);
				xxWJCIkmbxM["b"] = num15;
				xxWJCIkmbxM["h"] = num16;
				xxWJCIkmbxM["offsetX"] = num17;
				xxWJCIkmbxM["offsetY"] = num20;
				list3.Add(xxWJCIkmbxM);
				if (num14 > 0)
				{
					list4.Add(new Dictionary<string, object>
					{
						["topAdd"] = ((double_10 < 900.0) ? "2d18" : "3d20"),
						["bottomAddLeft"] = ((double_10 < 900.0) ? "2d20" : "3d20"),
						["bottomAddRight"] = ((double_10 < 900.0) ? "2d20" : "3d20"),
						["stirrups"] = "d8a100/200"
					});
				}
			}
			double num21 = ToDouble(((Dictionary<string, object>)list3[0])["b"], 300.0);
			double num22 = ToDouble(((Dictionary<string, object>)list3[list3.Count - 1])["b"], 300.0);
			double num23 = Math.Max(Math.Ceiling(num21 * 0.5 / 10.0) * 10.0, fN6e61D2EGN(double_7, 10.0));
			double num24 = Math.Max(Math.Ceiling(num22 * 0.5 / 10.0) * 10.0, fN6e61D2EGN(double_8, 10.0));
			qdseQ7kreU0(bridgeDocumentContext_0.Doc, bridgeExportOptions_0, ((KyPgSCJLbUWJHeFdy4G2)object_2).i4qJLv1iOQY, ((KyPgSCJLbUWJHeFdy4G2)object_2).tJoJL2uMAf8, ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1, h9HpShJUYN2N8WTaBf3V_, h9HpShJUYN2N8WTaBf3V_2, "d10a200", "d12a150", null, null, bool_0: false, out var dictionary_, out dictionary_2);
			if (string.IsNullOrWhiteSpace(dictionary_["y"] as string))
			{
				dictionary_["y"] = "d12a150";
			}
			string value2 = ((double_9 < 450.0) ? "3d18" : "4d18");
			string value3 = ((double_9 < 450.0) ? "3d20" : "4d20");
			string value4 = ((double_10 - double_11 < 550.0) ? null : "2d12");
			Dictionary<string, object> f1bJCwaSwU = new Dictionary<string, object>
			{
				["kind"] = "StripFooting",
				["mark"] = ((!string.IsNullOrWhiteSpace(((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH)) ? ((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH : "MB1"),
				["count"] = 1.0,
				["concrete"] = object_3,
				["steel"] = object_4,
				["tieSteel"] = object_5,
				["topLevel"] = num5,
				["h"] = double_10,
				["bottomCover"] = null,
				["sideCover"] = null,
				["topCover"] = null,
				["lean"] = value,
				["columns"] = list3,
				["bottom"] = dictionary_,
				["top"] = null,
				["chairs"] = null,
				["groundBeam"] = null,
				["gridXName"] = string_,
				["gridYName"] = string_2,
				["flangeWidth"] = num13,
				["flangeH"] = double_11,
				["flangeEdgeH"] = double_12,
				["ribB"] = double_9,
				["leftOverhang"] = num23,
				["rightOverhang"] = num24,
				["ribTop"] = value2,
				["ribBottom"] = value3,
				["ribSideBars"] = value4,
				["overhangStirrups"] = "d8a150",
				["useShopStockSplit"] = null,
				["supportAddExtentFactor"] = null,
				["spans"] = list4
			};
			bool bool_;
			return new PZFjN0JCb938Jfm8iehu
			{
				Kind = "StripFooting",
				Bs8JCvyZWsG = wDwe6fUImIa(((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH, out bool_),
				cHRJCBPoXsH = bool_,
				G1xJCG3Jh85 = "STRIP_RIB|" + ((KyPgSCJLbUWJHeFdy4G2)object_2).YvCJLGgspjq,
				sQQJChrnZdu = ((KyPgSCJLbUWJHeFdy4G2)object_2).YvCJLGgspjq,
				F1bJCwaSwU0 = f1bJCwaSwU,
				SbTJCQ8Yidd = h9HpShJUYN2N8WTaBf3V2.X,
				rO7JC6x9LV1 = h9HpShJUYN2N8WTaBf3V2.Y,
				FVSJCrSTnQH = fVSJCrSTnQH
			};
		}
		hdBYlQJLA9Fk7F7eTQeK hdBYlQJLA9Fk7F7eTQeK2 = qFQe6H7WNsF(object_2, list_2);
		double num25 = MeWe6uYNDEl(fN6e61D2EGN(hdBYlQJLA9Fk7F7eTQeK2?.WidthMm ?? Math.Min(300.0, num2 * 0.35), 10.0), 100.0, 800.0);
		double num26 = MeWe6uYNDEl(fN6e61D2EGN(num2, 10.0), Math.Max(500.0, num25 + 200.0), 20000.0);
		if (!(num26 >= num25 + 200.0))
		{
			num25 = MeWe6uYNDEl(num26 - 200.0, 100.0, 800.0);
			num26 = Math.Max(num26, num25 + 200.0);
		}
		double num27 = MeWe6uYNDEl(fN6e61D2EGN(num6, 10.0), 200.0, 1500.0);
		double num28 = MeWe6uYNDEl(num27, 150.0, num27);
		double num29 = MeWe6uYNDEl(fN6e61D2EGN(num, 10.0), 1000.0, 60000.0);
		string value5 = ((hdBYlQJLA9Fk7F7eTQeK2 != null && hdBYlQJLA9Fk7F7eTQeK2.I5KJCnoXsa2) ? "d12a200" : "");
		qdseQ7kreU0(bridgeDocumentContext_0.Doc, bridgeExportOptions_0, ((KyPgSCJLbUWJHeFdy4G2)object_2).i4qJLv1iOQY, ((KyPgSCJLbUWJHeFdy4G2)object_2).tJoJL2uMAf8, ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1, h9HpShJUYN2N8WTaBf3V_, h9HpShJUYN2N8WTaBf3V_2, "d10a200", "d12a150", null, null, bool_0: false, out var dictionary_3, out dictionary_2);
		if (string.IsNullOrWhiteSpace(dictionary_3["y"] as string))
		{
			dictionary_3["y"] = "d12a150";
		}
		h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V3 = new h9HpShJUYN2N8WTaBf3V(h9HpShJUYN2N8WTaBf3V_.X * double_ + h9HpShJUYN2N8WTaBf3V_2.X * num3, h9HpShJUYN2N8WTaBf3V_.Y * double_ + h9HpShJUYN2N8WTaBf3V_2.Y * num3);
		Dictionary<string, object> f1bJCwaSwU2 = new Dictionary<string, object>
		{
			["kind"] = "StripFooting",
			["mark"] = ((!string.IsNullOrWhiteSpace(((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH)) ? ((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH : "MB1"),
			["count"] = 1.0,
			["concrete"] = object_3,
			["steel"] = object_4,
			["tieSteel"] = object_5,
			["topLevel"] = num5,
			["h"] = num27,
			["bottomCover"] = null,
			["sideCover"] = null,
			["topCover"] = null,
			["lean"] = value,
			["columns"] = new List<object>(),
			["bottom"] = dictionary_3,
			["top"] = null,
			["chairs"] = null,
			["groundBeam"] = null,
			["gridXName"] = string_,
			["gridYName"] = string_2,
			["flangeWidth"] = num26,
			["flangeH"] = num27,
			["flangeEdgeH"] = num28,
			["ribB"] = num25,
			["leftOverhang"] = 0.0,
			["rightOverhang"] = 0.0,
			["ribTop"] = "3d18",
			["ribBottom"] = "3d20",
			["ribSideBars"] = null,
			["overhangStirrups"] = "d8a150",
			["useShopStockSplit"] = null,
			["supportAddExtentFactor"] = null,
			["spans"] = new List<object>(),
			["stripType"] = "UnderWall",
			["wallLength"] = num29,
			["wallDowels"] = value5,
			["wallDowelProjection"] = 0.0
		};
		bool bool_2;
		return new PZFjN0JCb938Jfm8iehu
		{
			Kind = "StripFooting",
			Bs8JCvyZWsG = wDwe6fUImIa(((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH, out bool_2),
			cHRJCBPoXsH = bool_2,
			G1xJCG3Jh85 = "STRIP_WALL|" + ((KyPgSCJLbUWJHeFdy4G2)object_2).YvCJLGgspjq,
			sQQJChrnZdu = ((KyPgSCJLbUWJHeFdy4G2)object_2).YvCJLGgspjq,
			F1bJCwaSwU0 = f1bJCwaSwU2,
			SbTJCQ8Yidd = h9HpShJUYN2N8WTaBf3V3.X,
			rO7JC6x9LV1 = h9HpShJUYN2N8WTaBf3V3.Y,
			FVSJCrSTnQH = fVSJCrSTnQH
		};
	}

	private static PZFjN0JCb938Jfm8iehu EsReQfO2wRk(BridgeDocumentContext bridgeDocumentContext_0, BridgeExportOptions bridgeExportOptions_0, object object_2, List<h9HpShJUYN2N8WTaBf3V> list_0, object object_3, object object_4, object object_5, List<YmtTsIJL1LD9VYGDgw7o> list_1, List<oMvyW8JCsopppxoq5oFO> list_2, List<YtClgRJCxLbD9xBoum3i> list_3)
	{
		ByOeQpUhnPS(((KyPgSCJLbUWJHeFdy4G2)object_2).i4qJLv1iOQY, list_0, out var h9HpShJUYN2N8WTaBf3V_, out var h9HpShJUYN2N8WTaBf3V_2);
		hh7e6VxissV(ref h9HpShJUYN2N8WTaBf3V_, ref h9HpShJUYN2N8WTaBf3V_2);
		JHqe63LWo9w(list_0, h9HpShJUYN2N8WTaBf3V_, out var double_, out var double_2);
		JHqe63LWo9w(list_0, h9HpShJUYN2N8WTaBf3V_2, out var double_3, out var double_4);
		double num = 0.5 * (double_ + double_2);
		double num2 = 0.5 * (double_3 + double_4);
		h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_3 = new h9HpShJUYN2N8WTaBf3V(h9HpShJUYN2N8WTaBf3V_.X * num + h9HpShJUYN2N8WTaBf3V_2.X * num2, h9HpShJUYN2N8WTaBf3V_.Y * num + h9HpShJUYN2N8WTaBf3V_2.Y * num2);
		double num3 = MeWe6uYNDEl(fN6e61D2EGN(Math.Max(500.0, double_2 - double_), 10.0), 500.0, 20000.0);
		double num4 = MeWe6uYNDEl(fN6e61D2EGN(Math.Max(500.0, double_4 - double_3), 10.0), 500.0, 20000.0);
		double num5 = MeWe6uYNDEl(fN6e61D2EGN(BridgeDocumentContext.QGVeGvTfyTK(((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1 - ((KyPgSCJLbUWJHeFdy4G2)object_2).tJoJL2uMAf8), 10.0), 300.0, 5000.0);
		double num6 = Math.Round(bridgeDocumentContext_0.Bh7eGwltOY6(((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1), 0);
		XYZ xyz_ = new XYZ(0.5 * (((KyPgSCJLbUWJHeFdy4G2)object_2).pjwJL62nFtH + ((KyPgSCJLbUWJHeFdy4G2)object_2).aZnJLrbvRsj), 0.5 * (((KyPgSCJLbUWJHeFdy4G2)object_2).cnwJLXFhIxv + ((KyPgSCJLbUWJHeFdy4G2)object_2).kkGJL0HRQj6), ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1);
		bridgeDocumentContext_0.T4heGXEjl4o(xyz_, out var string_, out var _, out var string_2, out var _);
		List<Dictionary<string, object>> list = YaYeQSnq85P(bridgeDocumentContext_0, object_2, h9HpShJUYN2N8WTaBf3V_3, h9HpShJUYN2N8WTaBf3V_, h9HpShJUYN2N8WTaBf3V_2, num3, num4, list_1, list_3, string_, out var bool_);
		bake6P0MNEf(list, num3, num4);
		Y0Re6nlvgM4(bridgeDocumentContext_0, (List<g20TjyJLn3KCCSoliBEG>)object_2, h9HpShJUYN2N8WTaBf3V_3, h9HpShJUYN2N8WTaBf3V_, h9HpShJUYN2N8WTaBf3V_2, num3, num4, num5, list, out var string_3, out var double_7, out var double_8, out var double_9, out var double_10, out var double_11);
		bool flag = !string.Equals(string_3, "Sloped", StringComparison.OrdinalIgnoreCase);
		string text = ((num3 < 2400.0 && !(num4 >= 2400.0)) ? "d14a150" : "d16a150");
		string text2 = ((flag && num5 >= 800.0 && list.Count > 1) ? "d12a200" : null);
		qdseQ7kreU0(bridgeDocumentContext_0.Doc, bridgeExportOptions_0, ((KyPgSCJLbUWJHeFdy4G2)object_2).i4qJLv1iOQY, ((KyPgSCJLbUWJHeFdy4G2)object_2).tJoJL2uMAf8, ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1, h9HpShJUYN2N8WTaBf3V_, h9HpShJUYN2N8WTaBf3V_2, text, text, text2, text2, flag, out var dictionary_, out var dictionary_2);
		if (!flag)
		{
			dictionary_2 = null;
		}
		string value = ((dictionary_2 == null) ? null : "d12a1000");
		Dictionary<string, object> value2 = V2ieQ1IhSoT(bridgeDocumentContext_0, object_2, list_2);
		Dictionary<string, object> value3 = NYue6LWgsyI(object_2);
		Dictionary<string, object> f1bJCwaSwU = new Dictionary<string, object>
		{
			["kind"] = "IsolatedFooting",
			["mark"] = ((!string.IsNullOrWhiteSpace(((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH)) ? ((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH : "M1"),
			["count"] = 1.0,
			["concrete"] = object_3,
			["steel"] = object_4,
			["tieSteel"] = object_5,
			["topLevel"] = num6,
			["h"] = num5,
			["bottomCover"] = null,
			["sideCover"] = null,
			["topCover"] = null,
			["lean"] = value3,
			["columns"] = list.Cast<object>().ToList(),
			["bottom"] = dictionary_,
			["top"] = dictionary_2,
			["chairs"] = value,
			["groundBeam"] = value2,
			["gridXName"] = string_,
			["gridYName"] = string_2,
			["bx"] = num3,
			["by"] = num4,
			["profile"] = string_3,
			["edgeH"] = double_7,
			["topMargin"] = double_8,
			["stepBx"] = double_9,
			["stepBy"] = double_10,
			["stepH"] = double_11
		};
		double fVSJCrSTnQH = Math.Atan2(h9HpShJUYN2N8WTaBf3V_.Y, h9HpShJUYN2N8WTaBf3V_.X) * 180.0 / Math.PI;
		string g1xJCG3Jh = O3ke6QMSq7E(num3, num4, num5, num6, string_3, double_7, double_9, double_10, double_11, list, dictionary_, dictionary_2, bool_);
		bool bool_2;
		return new PZFjN0JCb938Jfm8iehu
		{
			Kind = "IsolatedFooting",
			Bs8JCvyZWsG = wDwe6fUImIa(((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH, out bool_2),
			cHRJCBPoXsH = bool_2,
			G1xJCG3Jh85 = g1xJCG3Jh,
			sQQJChrnZdu = ((KyPgSCJLbUWJHeFdy4G2)object_2).YvCJLGgspjq,
			F1bJCwaSwU0 = f1bJCwaSwU,
			SbTJCQ8Yidd = h9HpShJUYN2N8WTaBf3V_3.X,
			rO7JC6x9LV1 = h9HpShJUYN2N8WTaBf3V_3.Y,
			FVSJCrSTnQH = fVSJCrSTnQH
		};
	}

	private static void NrbeQI0GASS(BridgeDocumentContext bridgeDocumentContext_0, BridgeExportOptions bridgeExportOptions_0, List<fPdq7rJLmslarAUr9W9i> list_0, HashSet<long> hashSet_0, object object_2, object object_3, object object_4, HashSet<string> hashSet_1, List<Dictionary<string, object>> list_1)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		List<IGrouping<string, fPdq7rJLmslarAUr9W9i>> list = list_0.GroupBy((fPdq7rJLmslarAUr9W9i p) =>
		{
			string text4 = (string.IsNullOrWhiteSpace(p.hEKJLJIZs8p) ? "SquarePrecast" : p.hEKJLJIZs8p);
			double num19 = fN6e61D2EGN(p.EdVJLPYXu94, 50.0);
			double num20 = fN6e61D2EGN(p.LengthMm, 500.0);
			return text4 + "|" + num19.ToString("0", (IFormatProvider?)TWAe6qSwt1w) + "|" + num20.ToString("0", (IFormatProvider?)TWAe6qSwt1w);
		}).OrderBy((IGrouping<string, fPdq7rJLmslarAUr9W9i> g) => g.Key, StringComparer.Ordinal).ToList();
		int num = 1;
		int num2 = 1;
		int num3 = 1;
		for (int num4 = 0; num4 < list.Count; num4++)
		{
			List<fPdq7rJLmslarAUr9W9i> list2 = list[num4].ToList();
			fPdq7rJLmslarAUr9W9i fPdq7rJLmslarAUr9W9i2 = list2[0];
			string text = ((!string.IsNullOrWhiteSpace(fPdq7rJLmslarAUr9W9i2.hEKJLJIZs8p)) ? fPdq7rJLmslarAUr9W9i2.hEKJLJIZs8p : "SquarePrecast");
			double num5 = list2.Average((fPdq7rJLmslarAUr9W9i x) => x.EdVJLPYXu94);
			double val = list2.Average((fPdq7rJLmslarAUr9W9i x) => x.LengthMm);
			if (text == "Bored" && num5 < 500.0)
			{
				text = "Phc";
			}
			double num6;
			double num7;
			if (!(text == "Bored"))
			{
				if (!(text == "Phc"))
				{
					text = "SquarePrecast";
					num6 = MeWe6uYNDEl(fN6e61D2EGN(num5, 50.0), 200.0, 600.0);
					num7 = MeWe6uYNDEl(fN6e61D2EGN(Math.Max(val, 6000.0), 500.0), 2500.0, 30000.0);
				}
				else
				{
					num6 = MeWe6uYNDEl(fN6e61D2EGN(num5, 50.0), 200.0, 1200.0);
					num7 = MeWe6uYNDEl(fN6e61D2EGN(Math.Max(val, 6000.0), 500.0), 2500.0, 30000.0);
				}
			}
			else
			{
				num6 = MeWe6uYNDEl(fN6e61D2EGN(num5, 50.0), 500.0, 3000.0);
				num7 = MeWe6uYNDEl(fN6e61D2EGN(Math.Max(val, 6000.0), 500.0), 3000.0, 120000.0);
			}
			string text2;
			if (text == "Bored")
			{
				text2 = "CKN";
			}
			else
			{
				text2 = ((!(text == "Phc")) ? "PC" : "PHC");
			}
			int num8;
			if (text == "Bored")
			{
				num8 = num3++;
			}
			else
			{
				num8 = ((!(text == "Phc")) ? num++ : num2++);
			}
			string text3 = text2 + num8.ToString((IFormatProvider?)TWAe6qSwt1w);
			while (hashSet_1.Contains(text3))
			{
				num8++;
				text3 = text2 + num8.ToString((IFormatProvider?)TWAe6qSwt1w);
			}
			hashSet_1.Add(text3);
			double num9 = Math.Round(bridgeDocumentContext_0.Bh7eGwltOY6(fPdq7rJLmslarAUr9W9i2.CYOJLZIE6eb), 0);
			string value = (string)((!(text == "SquarePrecast") && !(text == "Phc")) ? object_2 : vbGe6Icnjvh(bridgeExportOptions_0.ConcreteGrade, "B30"));
			string value2 = "";
			int num10 = 3;
			double num11 = 0.0;
			double num12 = 0.0;
			double num13 = 0.0;
			string value3 = "";
			string value4 = "";
			string value5 = "";
			string value6;
			double? num14;
			string value7;
			double num15;
			string value8;
			double num16;
			string value9;
			bool flag;
			bool flag2;
			if (!(text == "Bored"))
			{
				if (!(text == "Phc"))
				{
					if (num6 > 300.0)
					{
						value6 = ((num6 > 400.0) ? "8d20" : "8d18");
					}
					else
					{
						value6 = "4d18";
					}
					num14 = 25.0;
					value7 = "d8a50";
					num15 = ((num7 < 4000.0) ? 300.0 : 500.0);
					value8 = ((num7 < 4000.0) ? "" : "d8a100");
					num16 = ((num7 < 4000.0) ? 0.0 : 500.0);
					value9 = "d8a200";
					flag = false;
					flag2 = true;
					value2 = "d6a50";
					num10 = 3;
					num11 = 8.0;
					num12 = 150.0;
					num13 = 0.0;
					value3 = "d25";
					value4 = "d14";
				}
				else
				{
					if (num6 > 350.0)
					{
						value6 = ((num6 > 500.0) ? "12d9" : "10d9");
					}
					else
					{
						value6 = "8d9";
					}
					num14 = null;
					value7 = "d5a50";
					num15 = ((num7 < 4000.0) ? 300.0 : 500.0);
					value8 = ((num7 < 4000.0) ? "" : "d5a80");
					num16 = ((num7 < 4000.0) ? 0.0 : 500.0);
					value9 = "d5a100";
					flag = true;
					flag2 = false;
				}
			}
			else
			{
				if (num6 > 800.0)
				{
					value6 = ((num6 > 1200.0) ? "20d25" : "16d22");
				}
				else
				{
					value6 = "12d20";
				}
				num14 = 75.0;
				value7 = "d10a100";
				num15 = Math.Min(2000.0, Math.Floor(num7 * 0.25 / 100.0) * 100.0);
				value8 = "";
				num16 = 0.0;
				value9 = "d10a200";
				flag = true;
				flag2 = false;
				value5 = "d16a2000";
			}
			if (bridgeExportOptions_0.RebarMode == BridgeRebarSourceMode.PreferRevit3DRebar)
			{
				for (int num17 = 0; num17 < list2.Count; num17++)
				{
					if (list2[num17].HLLJLjbppsG != null && BcyeQq0tkOm(bridgeDocumentContext_0.Doc, list2[num17].HLLJLjbppsG, text, out var string_, out var string_2))
					{
						if (!string.IsNullOrWhiteSpace(string_))
						{
							value6 = string_;
						}
						if (!string.IsNullOrWhiteSpace(string_2))
						{
							value9 = string_2;
						}
						break;
					}
				}
			}
			HashSet<long> hashSet = new HashSet<long>();
			for (int num18 = 0; num18 < list2.Count; num18++)
			{
				long oKRJLN2ZlW = list2[num18].oKRJLN2ZlW2;
				if (oKRJLN2ZlW > 0L && (hashSet_0 == null || !hashSet_0.Contains(oKRJLN2ZlW)))
				{
					hashSet.Add(oKRJLN2ZlW);
				}
			}
			List<long> list3 = new List<long>(hashSet);
			list3.Sort();
			Guid guid = BridgeDocumentContext.j6QeG6XvvT7("PILE:" + bridgeDocumentContext_0.DocumentKey + ":" + list[num4].Key);
			Dictionary<string, object> item = new Dictionary<string, object>
			{
				["kind"] = "Pile",
				["id"] = guid.ToString(),
				["mark"] = text3,
				["count"] = (double)list2.Count,
				["sourceRevitIds"] = ucceQXtIs8M(list3),
				["concrete"] = value,
				["steel"] = object_3,
				["tieSteel"] = object_4,
				["topLevel"] = num9,
				["h"] = num7,
				["lean"] = new Dictionary<string, object>
				{
					["enabled"] = false,
					["thickness"] = 100.0,
					["offset"] = 100.0,
					["grade"] = "B7.5"
				},
				["columns"] = new List<object>(),
				["bottom"] = null,
				["top"] = null,
				["type"] = text,
				["size"] = num6,
				["length"] = num7,
				["segments"] = 1.0,
				["hasTip"] = flag2,
				["mainBars"] = value6,
				["cover"] = ((!num14.HasValue) ? null : ((object)num14.Value)),
				["tieDense"] = value7,
				["denseLength"] = num15,
				["tieMid"] = value8,
				["midLength"] = num16,
				["tieNormal"] = value9,
				["spiral"] = flag,
				["headMesh"] = value2,
				["headMeshLayers"] = (double)num10,
				["plateThickness"] = num11,
				["plateHeight"] = num12,
				["tipLength"] = num13,
				["tipBar"] = value3,
				["liftHook"] = value4,
				["cageLength"] = 0.0,
				["dowelProjection"] = 0.0,
				["stiffenerRing"] = value5,
				["wallThickness"] = 0.0
			};
			list_1.Add(item);
		}
	}

	private static void ff9eQy9REc8(BridgeDocumentContext bridgeDocumentContext_0, List<PZFjN0JCb938Jfm8iehu> list_0, HashSet<string> hashSet_0, HashSet<long> hashSet_1, List<string> list_1, List<Dictionary<string, object>> list_2, List<object> list_3)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		List<PZFjN0JCb938Jfm8iehu> list = new List<PZFjN0JCb938Jfm8iehu>();
		List<PZFjN0JCb938Jfm8iehu> list2 = new List<PZFjN0JCb938Jfm8iehu>();
		for (int i = 0; i < list_0.Count; i++)
		{
			if (!string.Equals(list_0[i].Kind, "StripFooting", StringComparison.OrdinalIgnoreCase))
			{
				list.Add(list_0[i]);
			}
			else
			{
				list2.Add(list_0[i]);
			}
		}
		List<IGrouping<string, PZFjN0JCb938Jfm8iehu>> list3 = (from x in list
			where x.cHRJCBPoXsH && !string.IsNullOrWhiteSpace(x.Bs8JCvyZWsG)
			group x by x.Bs8JCvyZWsG.ToUpperInvariant() + "||" + x.G1xJCG3Jh85 into g
			orderby g.Count() descending
			select g).ThenBy((IGrouping<string, PZFjN0JCb938Jfm8iehu> g) => g.First().Bs8JCvyZWsG, StringComparer.OrdinalIgnoreCase).ToList();
		Dictionary<string, (Guid, string, Dictionary<string, object>, List<PZFjN0JCb938Jfm8iehu>)> dictionary = new Dictionary<string, (Guid, string, Dictionary<string, object>, List<PZFjN0JCb938Jfm8iehu>)>();
		for (int num = 0; num < list3.Count; num++)
		{
			List<PZFjN0JCb938Jfm8iehu> list4 = list3[num].ToList();
			PZFjN0JCb938Jfm8iehu pZFjN0JCb938Jfm8iehu = list4[0];
			string bs8JCvyZWsG = pZFjN0JCb938Jfm8iehu.Bs8JCvyZWsG;
			string text = bs8JCvyZWsG;
			int num2 = 2;
			while (hashSet_0.Contains(text))
			{
				text = bs8JCvyZWsG + "-" + num2++.ToString((IFormatProvider?)TWAe6qSwt1w);
			}
			if (!string.Equals(text, bs8JCvyZWsG, StringComparison.OrdinalIgnoreCase))
			{
				list_1.Add("Mong '" + bs8JCvyZWsG + "' co nhieu kich thuoc/bo tri khac nhau trong Revit: tach thanh '" + text + "'.");
			}
			hashSet_0.Add(text);
			List<string> values = list4.Select((PZFjN0JCb938Jfm8iehu m) => m.sQQJChrnZdu ?? "").OrderBy((string s) => s, StringComparer.Ordinal).ToList();
			Guid item = BridgeDocumentContext.j6QeG6XvvT7("FND:" + bridgeDocumentContext_0.DocumentKey + ":" + string.Join("|", values));
			pZFjN0JCb938Jfm8iehu.F1bJCwaSwU0["id"] = item.ToString();
			pZFjN0JCb938Jfm8iehu.F1bJCwaSwU0["mark"] = text;
			if (dictionary.ContainsKey(pZFjN0JCb938Jfm8iehu.G1xJCG3Jh85))
			{
				dictionary[pZFjN0JCb938Jfm8iehu.G1xJCG3Jh85 + "##" + text] = (item, text, pZFjN0JCb938Jfm8iehu.F1bJCwaSwU0, list4);
			}
			else
			{
				dictionary[pZFjN0JCb938Jfm8iehu.G1xJCG3Jh85] = (item, text, pZFjN0JCb938Jfm8iehu.F1bJCwaSwU0, list4);
			}
		}
		List<PZFjN0JCb938Jfm8iehu> list5 = list.Where((PZFjN0JCb938Jfm8iehu x) => !x.cHRJCBPoXsH || string.IsNullOrWhiteSpace(x.Bs8JCvyZWsG)).ToList();
		for (int num3 = 0; num3 < list5.Count; num3++)
		{
			PZFjN0JCb938Jfm8iehu pZFjN0JCb938Jfm8iehu2 = list5[num3];
			if (!dictionary.TryGetValue(pZFjN0JCb938Jfm8iehu2.G1xJCG3Jh85, out var value))
			{
				string text2 = ((!string.Equals(pZFjN0JCb938Jfm8iehu2.Kind, "PileCap", StringComparison.OrdinalIgnoreCase)) ? "M" : "DC");
				int num4 = 1;
				while (hashSet_0.Contains(text2 + num4.ToString((IFormatProvider?)TWAe6qSwt1w)))
				{
					num4++;
				}
				string text3 = text2 + num4.ToString((IFormatProvider?)TWAe6qSwt1w);
				hashSet_0.Add(text3);
				List<PZFjN0JCb938Jfm8iehu> item2 = new List<PZFjN0JCb938Jfm8iehu> { pZFjN0JCb938Jfm8iehu2 };
				Guid item3 = BridgeDocumentContext.j6QeG6XvvT7("FND:" + bridgeDocumentContext_0.DocumentKey + ":AUTO:" + text3 + ":" + pZFjN0JCb938Jfm8iehu2.sQQJChrnZdu);
				pZFjN0JCb938Jfm8iehu2.F1bJCwaSwU0["id"] = item3.ToString();
				pZFjN0JCb938Jfm8iehu2.F1bJCwaSwU0["mark"] = text3;
				dictionary[pZFjN0JCb938Jfm8iehu2.G1xJCG3Jh85] = (item3, text3, pZFjN0JCb938Jfm8iehu2.F1bJCwaSwU0, item2);
			}
			else
			{
				value.Item4.Add(pZFjN0JCb938Jfm8iehu2);
			}
		}
		List<(Guid, string, Dictionary<string, object>, List<PZFjN0JCb938Jfm8iehu>)> list6 = dictionary.Values.OrderBy(((Guid Id, string Mark, Dictionary<string, object> Dict, List<PZFjN0JCb938Jfm8iehu> Members) g) => g.Mark, StringComparer.OrdinalIgnoreCase).ToList();
		for (int num5 = 0; num5 < list6.Count; num5++)
		{
			(Guid, string, Dictionary<string, object>, List<PZFjN0JCb938Jfm8iehu>) tuple = list6[num5];
			List<string> values2 = tuple.Item4.Select((PZFjN0JCb938Jfm8iehu m) => m.sQQJChrnZdu ?? "").OrderBy((string s) => s, StringComparer.Ordinal).ToList();
			string value2 = BridgeDocumentContext.j6QeG6XvvT7("FND:" + bridgeDocumentContext_0.DocumentKey + ":" + tuple.Item2 + ":" + string.Join("|", values2)).ToString();
			HashSet<long> hashSet = new HashSet<long>();
			for (int num6 = 0; num6 < tuple.Item4.Count; num6++)
			{
				List<long> k5UJCX4yyYZ = tuple.Item4[num6].K5UJCX4yyYZ;
				if (k5UJCX4yyYZ != null)
				{
					for (int num7 = 0; num7 < k5UJCX4yyYZ.Count; num7++)
					{
						hashSet.Add(k5UJCX4yyYZ[num7]);
						hashSet_1?.Add(k5UJCX4yyYZ[num7]);
					}
				}
			}
			List<long> list7 = new List<long>(hashSet);
			list7.Sort();
			tuple.Item3["id"] = value2;
			tuple.Item3["mark"] = tuple.Item2;
			tuple.Item3["count"] = (double)tuple.Item4.Count;
			tuple.Item3["sourceRevitIds"] = ucceQXtIs8M(list7);
			list_2.Add(tuple.Item3);
			for (int num8 = 0; num8 < tuple.Item4.Count; num8++)
			{
				PZFjN0JCb938Jfm8iehu pZFjN0JCb938Jfm8iehu3 = tuple.Item4[num8];
				list_3.Add(new Dictionary<string, object>
				{
					["id"] = value2,
					["mark"] = tuple.Item2,
					["at"] = new List<object>
					{
						Math.Round(pZFjN0JCb938Jfm8iehu3.SbTJCQ8Yidd, 1),
						Math.Round(pZFjN0JCb938Jfm8iehu3.rO7JC6x9LV1, 1)
					},
					["rotation"] = Math.Round(pZFjN0JCb938Jfm8iehu3.FVSJCrSTnQH, 3)
				});
			}
		}
		int num9 = 1;
		for (int num10 = 0; num10 < list2.Count; num10++)
		{
			PZFjN0JCb938Jfm8iehu pZFjN0JCb938Jfm8iehu4 = list2[num10];
			string text4;
			if (!pZFjN0JCb938Jfm8iehu4.cHRJCBPoXsH || string.IsNullOrWhiteSpace(pZFjN0JCb938Jfm8iehu4.Bs8JCvyZWsG))
			{
				while (hashSet_0.Contains("MB" + num9.ToString((IFormatProvider?)TWAe6qSwt1w)))
				{
					num9++;
				}
				text4 = "MB" + num9++.ToString((IFormatProvider?)TWAe6qSwt1w);
			}
			else
			{
				text4 = pZFjN0JCb938Jfm8iehu4.Bs8JCvyZWsG;
				int num11 = 2;
				while (hashSet_0.Contains(text4))
				{
					text4 = pZFjN0JCb938Jfm8iehu4.Bs8JCvyZWsG + "-" + num11++.ToString((IFormatProvider?)TWAe6qSwt1w);
				}
			}
			hashSet_0.Add(text4);
			string value3 = BridgeDocumentContext.j6QeG6XvvT7("FND:STRIP:" + bridgeDocumentContext_0.DocumentKey + ":" + (pZFjN0JCb938Jfm8iehu4.sQQJChrnZdu ?? num10.ToString((IFormatProvider?)TWAe6qSwt1w))).ToString();
			List<long> list8 = new List<long>();
			if (pZFjN0JCb938Jfm8iehu4.K5UJCX4yyYZ != null)
			{
				foreach (long item4 in new HashSet<long>(pZFjN0JCb938Jfm8iehu4.K5UJCX4yyYZ))
				{
					list8.Add(item4);
					hashSet_1?.Add(item4);
				}
				list8.Sort();
			}
			pZFjN0JCb938Jfm8iehu4.F1bJCwaSwU0["id"] = value3;
			pZFjN0JCb938Jfm8iehu4.F1bJCwaSwU0["mark"] = text4;
			pZFjN0JCb938Jfm8iehu4.F1bJCwaSwU0["count"] = 1.0;
			pZFjN0JCb938Jfm8iehu4.F1bJCwaSwU0["sourceRevitIds"] = ucceQXtIs8M(list8);
			list_2.Add(pZFjN0JCb938Jfm8iehu4.F1bJCwaSwU0);
			list_3.Add(new Dictionary<string, object>
			{
				["id"] = value3,
				["mark"] = text4,
				["at"] = new List<object>
				{
					Math.Round(pZFjN0JCb938Jfm8iehu4.SbTJCQ8Yidd, 1),
					Math.Round(pZFjN0JCb938Jfm8iehu4.rO7JC6x9LV1, 1)
				},
				["rotation"] = Math.Round(pZFjN0JCb938Jfm8iehu4.FVSJCrSTnQH, 3)
			});
		}
	}

	private static List<Dictionary<string, object>> YaYeQSnq85P(BridgeDocumentContext bridgeDocumentContext_0, object object_2, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_2, double double_1, double double_2, List<YmtTsIJL1LD9VYGDgw7o> list_0, List<YtClgRJCxLbD9xBoum3i> list_1, object object_3, out bool bool_0)
	{
		bool_0 = false;
		List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
		double num = BridgeDocumentContext.A9CeGB6unEF(120.0);
		double num2 = ((KyPgSCJLbUWJHeFdy4G2)object_2).tJoJL2uMAf8 - BridgeDocumentContext.A9CeGB6unEF(150.0);
		double num3 = ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1 + BridgeDocumentContext.A9CeGB6unEF(600.0);
		List<(double, YmtTsIJL1LD9VYGDgw7o, h9HpShJUYN2N8WTaBf3V)> list2 = new List<(double, YmtTsIJL1LD9VYGDgw7o, h9HpShJUYN2N8WTaBf3V)>();
		for (int i = 0; i < list_0.Count; i++)
		{
			YmtTsIJL1LD9VYGDgw7o ymtTsIJL1LD9VYGDgw7o = list_0[i];
			if (ymtTsIJL1LD9VYGDgw7o.TyrJLqItDQ3 >= ((KyPgSCJLbUWJHeFdy4G2)object_2).pjwJL62nFtH - num && !(ymtTsIJL1LD9VYGDgw7o.TyrJLqItDQ3 > ((KyPgSCJLbUWJHeFdy4G2)object_2).aZnJLrbvRsj + num) && !(ymtTsIJL1LD9VYGDgw7o.HWwJLgrUofQ < ((KyPgSCJLbUWJHeFdy4G2)object_2).cnwJLXFhIxv - num) && !(ymtTsIJL1LD9VYGDgw7o.HWwJLgrUofQ > ((KyPgSCJLbUWJHeFdy4G2)object_2).kkGJL0HRQj6 + num) && !(ymtTsIJL1LD9VYGDgw7o.lpcJLaBVFxy < num2) && !(ymtTsIJL1LD9VYGDgw7o.lpcJLaBVFxy > num3) && !(ymtTsIJL1LD9VYGDgw7o.Fs0JLKYwLr7 <= ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1 + BridgeDocumentContext.A9CeGB6unEF(150.0)))
			{
				bridgeDocumentContext_0.qmmeGQHG1aI(new XYZ(ymtTsIJL1LD9VYGDgw7o.TyrJLqItDQ3, ymtTsIJL1LD9VYGDgw7o.HWwJLgrUofQ, 0.0), out var double_3, out var double_4);
				h9HpShJUYN2N8WTaBf3V item = ywue6TJrovF(new h9HpShJUYN2N8WTaBf3V(double_3, double_4), h9HpShJUYN2N8WTaBf3V_0, h9HpShJUYN2N8WTaBf3V_1, h9HpShJUYN2N8WTaBf3V_2);
				if (!(Math.Abs(item.X) > double_1 * 0.5 + 150.0) && !(Math.Abs(item.Y) > double_2 * 0.5 + 150.0))
				{
					list2.Add((item.X, ymtTsIJL1LD9VYGDgw7o, item));
				}
			}
		}
		list2.Sort(((double LocalX, YmtTsIJL1LD9VYGDgw7o Col, h9HpShJUYN2N8WTaBf3V LocalCenter) a, (double LocalX, YmtTsIJL1LD9VYGDgw7o Col, h9HpShJUYN2N8WTaBf3V LocalCenter) b) => a.LocalX.CompareTo(b.LocalX));
		for (int num4 = 0; num4 < list2.Count; num4++)
		{
			YmtTsIJL1LD9VYGDgw7o item2 = list2[num4].Item2;
			h9HpShJUYN2N8WTaBf3V item3 = list2[num4].Item3;
			XOte6R4NeM3((XYZ)(object)item2, h9HpShJUYN2N8WTaBf3V_1, h9HpShJUYN2N8WTaBf3V_2, out var double_5, out var double_6);
			double_5 = MeWe6uYNDEl(fN6e61D2EGN(Math.Min(double_5, double_1), 10.0), 150.0, 3000.0);
			double_6 = MeWe6uYNDEl(fN6e61D2EGN(Math.Min(double_6, double_2), 10.0), 150.0, 3000.0);
			Dictionary<string, object> item4 = tBBeQ8Zv0SF(bridgeDocumentContext_0, (string)(object)item2, double_5, double_6, item3.X, item3.Y, ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1, list_1, object_3, num4 + 1, out var bool_1);
			if (bool_1)
			{
				bool_0 = true;
			}
			list.Add(item4);
		}
		if (list.Count == 0)
		{
			double num5 = MeWe6uYNDEl(fN6e61D2EGN(Math.Min(300.0, double_1 * 0.4), 50.0), 150.0, 600.0);
			double num6 = MeWe6uYNDEl(fN6e61D2EGN(Math.Min(300.0, double_2 * 0.4), 50.0), 150.0, 600.0);
			list.Add(new Dictionary<string, object>
			{
				["columnId"] = null,
				["mark"] = "C1",
				["b"] = num5,
				["h"] = num6,
				["offsetX"] = 0.0,
				["offsetY"] = 0.0,
				["nx"] = (double)((num5 < 350.0) ? 2 : 3),
				["ny"] = (double)((num6 < 350.0) ? 2 : 3),
				["dowelDia"] = 18.0,
				["ties"] = "d8a200",
				["neckHeight"] = 0.0,
				["inSchedule"] = true,
				["gridName"] = object_3
			});
		}
		return list;
	}

	private static List<OqS0u8JC0pmvv8beUCyV> ifAeQWOl275(BridgeDocumentContext bridgeDocumentContext_0, object object_2, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_2, double double_1, double double_2, List<YmtTsIJL1LD9VYGDgw7o> list_0, List<YtClgRJCxLbD9xBoum3i> list_1, object object_3)
	{
		List<OqS0u8JC0pmvv8beUCyV> list = new List<OqS0u8JC0pmvv8beUCyV>();
		double num = ((KyPgSCJLbUWJHeFdy4G2)object_2).tJoJL2uMAf8 - BridgeDocumentContext.A9CeGB6unEF(150.0);
		double num2 = ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1 + BridgeDocumentContext.A9CeGB6unEF(600.0);
		int num3 = 1;
		for (int i = 0; i < list_0.Count; i++)
		{
			YmtTsIJL1LD9VYGDgw7o ymtTsIJL1LD9VYGDgw7o = list_0[i];
			if (ymtTsIJL1LD9VYGDgw7o.lpcJLaBVFxy >= num && !(ymtTsIJL1LD9VYGDgw7o.lpcJLaBVFxy > num2) && !(ymtTsIJL1LD9VYGDgw7o.Fs0JLKYwLr7 <= ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1 + BridgeDocumentContext.A9CeGB6unEF(150.0)))
			{
				bridgeDocumentContext_0.qmmeGQHG1aI(new XYZ(ymtTsIJL1LD9VYGDgw7o.TyrJLqItDQ3, ymtTsIJL1LD9VYGDgw7o.HWwJLgrUofQ, 0.0), out var double_3, out var double_4);
				h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V2 = ywue6TJrovF(new h9HpShJUYN2N8WTaBf3V(double_3, double_4), h9HpShJUYN2N8WTaBf3V_0, h9HpShJUYN2N8WTaBf3V_1, h9HpShJUYN2N8WTaBf3V_2);
				if (!(Math.Abs(h9HpShJUYN2N8WTaBf3V2.X) > double_1 * 0.5 + 150.0) && !(Math.Abs(h9HpShJUYN2N8WTaBf3V2.Y) > double_2 * 0.5 + 100.0))
				{
					XOte6R4NeM3((XYZ)(object)ymtTsIJL1LD9VYGDgw7o, h9HpShJUYN2N8WTaBf3V_1, h9HpShJUYN2N8WTaBf3V_2, out var double_5, out var double_6);
					double_5 = MeWe6uYNDEl(fN6e61D2EGN(double_5, 10.0), 150.0, 3000.0);
					double_6 = MeWe6uYNDEl(fN6e61D2EGN(Math.Min(double_6, double_2), 10.0), 150.0, 3000.0);
					Dictionary<string, object> xxWJCIkmbxM = tBBeQ8Zv0SF(bridgeDocumentContext_0, (string)(object)ymtTsIJL1LD9VYGDgw7o, double_5, double_6, h9HpShJUYN2N8WTaBf3V2.X, h9HpShJUYN2N8WTaBf3V2.Y, ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1, list_1, object_3, num3++, out var _);
					list.Add(new OqS0u8JC0pmvv8beUCyV
					{
						oTJJC28whOe = h9HpShJUYN2N8WTaBf3V2.X,
						HkYJCfXBgLc = h9HpShJUYN2N8WTaBf3V2.Y,
						xxWJCIkmbxM = xxWJCIkmbxM
					});
				}
			}
		}
		return list;
	}

	private static Dictionary<string, object> tBBeQ8Zv0SF(BridgeDocumentContext bridgeDocumentContext_0, string string_2, double double_1, double double_2, double double_3, double double_4, double double_5, List<YtClgRJCxLbD9xBoum3i> list_0, object object_2, int int_0, out bool bool_0)
	{
		XYZ xyz_ = new XYZ(((YmtTsIJL1LD9VYGDgw7o)(object)string_2).TyrJLqItDQ3, ((YmtTsIJL1LD9VYGDgw7o)(object)string_2).HWwJLgrUofQ, ((YmtTsIJL1LD9VYGDgw7o)(object)string_2).lpcJLaBVFxy);
		bridgeDocumentContext_0.qmmeGQHG1aI(xyz_, out var double_6, out var double_7);
		bridgeDocumentContext_0.T4heGXEjl4o(xyz_, out var string_3, out var double_8, out var string_4, out var double_9);
		double double_10 = bridgeDocumentContext_0.Bh7eGwltOY6(double_5);
		YtClgRJCxLbD9xBoum3i ytClgRJCxLbD9xBoum3i = j6peQ5Phat3(string_2, double_6, double_7, double_10, string_3, double_8, string_4, double_9, list_0);
		bool_0 = ytClgRJCxLbD9xBoum3i != null;
		string value;
		if (string.IsNullOrWhiteSpace(((YmtTsIJL1LD9VYGDgw7o)(object)string_2).Mark))
		{
			value = ((ytClgRJCxLbD9xBoum3i != null && !string.IsNullOrWhiteSpace(ytClgRJCxLbD9xBoum3i.Mark)) ? ytClgRJCxLbD9xBoum3i.Mark : ("C" + int_0.ToString((IFormatProvider?)TWAe6qSwt1w)));
		}
		else
		{
			value = ((YmtTsIJL1LD9VYGDgw7o)(object)string_2).Mark;
		}
		int val = ((ytClgRJCxLbD9xBoum3i != null && ytClgRJCxLbD9xBoum3i.Nx >= 2) ? ytClgRJCxLbD9xBoum3i.Nx : Gtge6WkCLmD(double_1));
		int val2 = ((ytClgRJCxLbD9xBoum3i != null && ytClgRJCxLbD9xBoum3i.Ny >= 2) ? ytClgRJCxLbD9xBoum3i.Ny : Gtge6WkCLmD(double_2));
		double double_11;
		if (ytClgRJCxLbD9xBoum3i != null && !(ytClgRJCxLbD9xBoum3i.JIkJCRWeMUt < 10.0))
		{
			double_11 = xu6e6SVGvQL(ytClgRJCxLbD9xBoum3i.JIkJCRWeMUt);
		}
		else
		{
			double_11 = ((Math.Max(double_1, double_2) < 400.0) ? 18.0 : 20.0);
		}
		double_11 = MeWe6uYNDEl(double_11, 10.0, 40.0);
		string value2 = ((ytClgRJCxLbD9xBoum3i != null && !string.IsNullOrWhiteSpace(ytClgRJCxLbD9xBoum3i.VeeJCJyAFpK)) ? ytClgRJCxLbD9xBoum3i.VeeJCJyAFpK : "d8a200");
		return new Dictionary<string, object>
		{
			["columnId"] = ytClgRJCxLbD9xBoum3i?.Id.ToString(),
			["mark"] = value,
			["b"] = double_1,
			["h"] = double_2,
			["offsetX"] = Math.Round(double_3, 0),
			["offsetY"] = Math.Round(double_4, 0),
			["nx"] = (double)Math.Max(2, val),
			["ny"] = (double)Math.Max(2, val2),
			["dowelDia"] = double_11,
			["ties"] = value2,
			["neckHeight"] = 0.0,
			["inSchedule"] = ytClgRJCxLbD9xBoum3i == null,
			["gridName"] = (string.IsNullOrWhiteSpace(string_3) ? object_2 : string_3)
		};
	}

	private static YtClgRJCxLbD9xBoum3i j6peQ5Phat3(string string_2, double double_1, double double_2, double double_3, string string_3, double double_4, string string_4, double double_5, List<YtClgRJCxLbD9xBoum3i> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list_0[i].elDJCD5p6mq.Contains(((YmtTsIJL1LD9VYGDgw7o)(object)string_2).lhqJLObffGH))
			{
				return list_0[i];
			}
		}
		double num = Math.Max(400.0, 0.75 * Math.Max(((YmtTsIJL1LD9VYGDgw7o)(object)string_2).QfMJLEwucbg, ((YmtTsIJL1LD9VYGDgw7o)(object)string_2).zK2JL4NgBZN));
		YtClgRJCxLbD9xBoum3i ytClgRJCxLbD9xBoum3i = null;
		double num2 = double.MaxValue;
		for (int j = 0; j < list_0.Count; j++)
		{
			YtClgRJCxLbD9xBoum3i ytClgRJCxLbD9xBoum3i2 = list_0[j];
			if (ytClgRJCxLbD9xBoum3i2.ISFJCNWLAQN)
			{
				double num3 = double_1 - ytClgRJCxLbD9xBoum3i2.bFxJCcTbOiN;
				double num4 = double_2 - ytClgRJCxLbD9xBoum3i2.NiKJCTrdq7o;
				double num5 = Math.Sqrt(num3 * num3 + num4 * num4);
				if (num5 <= num && Math.Abs(ytClgRJCxLbD9xBoum3i2.qBnJC3g4LkT - double_3) <= 3000.0 && num5 < num2)
				{
					num2 = num5;
					ytClgRJCxLbD9xBoum3i = ytClgRJCxLbD9xBoum3i2;
				}
			}
		}
		if (ytClgRJCxLbD9xBoum3i == null)
		{
			YtClgRJCxLbD9xBoum3i ytClgRJCxLbD9xBoum3i3 = null;
			double num6 = double.MaxValue;
			for (int k = 0; k < list_0.Count; k++)
			{
				YtClgRJCxLbD9xBoum3i ytClgRJCxLbD9xBoum3i4 = list_0[k];
				if (string.Equals(ytClgRJCxLbD9xBoum3i4.GridXName, string_3, StringComparison.OrdinalIgnoreCase) && string.Equals(ytClgRJCxLbD9xBoum3i4.GridYName, string_4, StringComparison.OrdinalIgnoreCase))
				{
					double num7 = Math.Abs(ytClgRJCxLbD9xBoum3i4.ySYJCmMuLC6 - double_4) + Math.Abs(ytClgRJCxLbD9xBoum3i4.m3XJCj56qB6 - double_5);
					if (num7 <= 500.0 && num7 < num6)
					{
						num6 = num7;
						ytClgRJCxLbD9xBoum3i3 = ytClgRJCxLbD9xBoum3i4;
					}
				}
			}
			if (ytClgRJCxLbD9xBoum3i3 == null)
			{
				if (!string.IsNullOrWhiteSpace(((YmtTsIJL1LD9VYGDgw7o)(object)string_2).Mark))
				{
					List<YtClgRJCxLbD9xBoum3i> list = new List<YtClgRJCxLbD9xBoum3i>();
					for (int l = 0; l < list_0.Count; l++)
					{
						if (string.Equals(list_0[l].Mark, ((YmtTsIJL1LD9VYGDgw7o)(object)string_2).Mark, StringComparison.OrdinalIgnoreCase))
						{
							list.Add(list_0[l]);
						}
					}
					if (list.Count == 1)
					{
						return list[0];
					}
				}
				return null;
			}
			return ytClgRJCxLbD9xBoum3i3;
		}
		return ytClgRJCxLbD9xBoum3i;
	}

	private static List<YtClgRJCxLbD9xBoum3i> KbdeQudTuTC(IList<Dictionary<string, object>> ilist_0, Dictionary<string, object> dictionary_0)
	{
		List<YtClgRJCxLbD9xBoum3i> list = new List<YtClgRJCxLbD9xBoum3i>();
		if (ilist_0 == null || ilist_0.Count == 0)
		{
			return list;
		}
		Dictionary<string, double> dictionary = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		Dictionary<string, double> dictionary2 = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
		if (dictionary_0 != null)
		{
			if (dictionary_0.TryGetValue("x", out var value) && value is IList list2)
			{
				foreach (object item in list2)
				{
					if (item is IDictionary<string, object> idictionary_)
					{
						string text = Eeqe67A7LnP(idictionary_, "name");
						if (!string.IsNullOrWhiteSpace(text))
						{
							dictionary[text] = PL6e6OD1wM9(idictionary_, "coord", 0.0);
						}
					}
				}
			}
			if (dictionary_0.TryGetValue("y", out var value2) && value2 is IList list3)
			{
				foreach (object item2 in list3)
				{
					if (item2 is IDictionary<string, object> idictionary_2)
					{
						string text2 = Eeqe67A7LnP(idictionary_2, "name");
						if (!string.IsNullOrWhiteSpace(text2))
						{
							dictionary2[text2] = PL6e6OD1wM9(idictionary_2, "coord", 0.0);
						}
					}
				}
			}
		}
		for (int i = 0; i < ilist_0.Count; i++)
		{
			Dictionary<string, object> dictionary3 = ilist_0[i];
			if (dictionary3 == null)
			{
				continue;
			}
			string text3 = Eeqe67A7LnP(dictionary3, "id");
			if (string.IsNullOrWhiteSpace(text3) || !Guid.TryParse(text3, out var result))
			{
				continue;
			}
			YtClgRJCxLbD9xBoum3i ytClgRJCxLbD9xBoum3i = new YtClgRJCxLbD9xBoum3i
			{
				Id = result,
				Mark = (Eeqe67A7LnP(dictionary3, "mark") ?? "C1"),
				GridXName = (Eeqe67A7LnP(dictionary3, "gridXName") ?? ""),
				GridYName = (Eeqe67A7LnP(dictionary3, "gridYName") ?? ""),
				ySYJCmMuLC6 = PL6e6OD1wM9(dictionary3, "gridOffsetX", 0.0),
				m3XJCj56qB6 = PL6e6OD1wM9(dictionary3, "gridOffsetY", 0.0),
				efrJCZbanCi = 300.0,
				iy8JCP7EChU = 300.0,
				Nx = 3,
				Ny = 3,
				JIkJCRWeMUt = 18.0,
				VeeJCJyAFpK = "d8a200"
			};
			if (!dictionary3.ContainsKey("centerXMm") || !dictionary3.ContainsKey("centerYMm"))
			{
				if (!dictionary.TryGetValue(ytClgRJCxLbD9xBoum3i.GridXName, out var value3) || !dictionary2.TryGetValue(ytClgRJCxLbD9xBoum3i.GridYName, out var value4))
				{
					if (dictionary3.ContainsKey("gx") && dictionary3.ContainsKey("gy"))
					{
						double num = PL6e6OD1wM9(dictionary3, "gx", 0.0);
						double num2 = PL6e6OD1wM9(dictionary3, "gy", 0.0);
						if (!(Math.Abs(num) <= 1E-06) || Math.Abs(num2) > 1E-06 || Math.Abs(ytClgRJCxLbD9xBoum3i.ySYJCmMuLC6) > 1E-06 || Math.Abs(ytClgRJCxLbD9xBoum3i.m3XJCj56qB6) > 1E-06)
						{
							ytClgRJCxLbD9xBoum3i.bFxJCcTbOiN = num + ytClgRJCxLbD9xBoum3i.ySYJCmMuLC6;
							ytClgRJCxLbD9xBoum3i.NiKJCTrdq7o = num2 + ytClgRJCxLbD9xBoum3i.m3XJCj56qB6;
							ytClgRJCxLbD9xBoum3i.ISFJCNWLAQN = true;
						}
					}
				}
				else
				{
					ytClgRJCxLbD9xBoum3i.bFxJCcTbOiN = value3 + ytClgRJCxLbD9xBoum3i.ySYJCmMuLC6;
					ytClgRJCxLbD9xBoum3i.NiKJCTrdq7o = value4 + ytClgRJCxLbD9xBoum3i.m3XJCj56qB6;
					ytClgRJCxLbD9xBoum3i.ISFJCNWLAQN = true;
				}
			}
			else
			{
				ytClgRJCxLbD9xBoum3i.bFxJCcTbOiN = PL6e6OD1wM9(dictionary3, "centerXMm", 0.0);
				ytClgRJCxLbD9xBoum3i.NiKJCTrdq7o = PL6e6OD1wM9(dictionary3, "centerYMm", 0.0);
				ytClgRJCxLbD9xBoum3i.ISFJCNWLAQN = true;
			}
			string[] array = new string[3] { "revitBottomElementIds", "revitElementIds", "elementIds" };
			for (int j = 0; j < array.Length; j++)
			{
				if (!dictionary3.TryGetValue(array[j], out var value5) || !(value5 is IEnumerable enumerable) || value5 is string)
				{
					continue;
				}
				foreach (object item3 in enumerable)
				{
					if (item3 != null && long.TryParse(Convert.ToString(item3, (IFormatProvider?)TWAe6qSwt1w), NumberStyles.Integer, (IFormatProvider?)TWAe6qSwt1w, out var result2))
					{
						ytClgRJCxLbD9xBoum3i.elDJCD5p6mq.Add(result2);
					}
				}
			}
			if (dictionary3.TryGetValue("stories", out var value6) && value6 is IEnumerable enumerable2 && !(value6 is string))
			{
				foreach (object item4 in enumerable2)
				{
					if (item4 is IDictionary<string, object> idictionary_3)
					{
						ytClgRJCxLbD9xBoum3i.qBnJC3g4LkT = PL6e6OD1wM9(idictionary_3, "bottomLevel", 0.0);
						ytClgRJCxLbD9xBoum3i.efrJCZbanCi = PL6e6OD1wM9(idictionary_3, "b", 300.0);
						ytClgRJCxLbD9xBoum3i.iy8JCP7EChU = PL6e6OD1wM9(idictionary_3, "h", 300.0);
						ytClgRJCxLbD9xBoum3i.Nx = Math.Max(2, (int)Math.Round(PL6e6OD1wM9(idictionary_3, "nx", 3.0)));
						ytClgRJCxLbD9xBoum3i.Ny = Math.Max(2, (int)Math.Round(PL6e6OD1wM9(idictionary_3, "ny", 3.0)));
						double num3 = PL6e6OD1wM9(idictionary_3, "diaCorner", 18.0);
						double val = PL6e6OD1wM9(idictionary_3, "diaMid", num3);
						ytClgRJCxLbD9xBoum3i.JIkJCRWeMUt = xu6e6SVGvQL(Math.Max(num3, val));
						double num4 = xu6e6SVGvQL(PL6e6OD1wM9(idictionary_3, "tieDia", 8.0));
						double num5 = Math.Max(50.0, Math.Round(PL6e6OD1wM9(idictionary_3, "tieNormal", 200.0), 0));
						ytClgRJCxLbD9xBoum3i.VeeJCJyAFpK = "d" + num4.ToString("0", (IFormatProvider?)TWAe6qSwt1w) + "a" + num5.ToString("0", (IFormatProvider?)TWAe6qSwt1w);
						break;
					}
				}
			}
			list.Add(ytClgRJCxLbD9xBoum3i);
		}
		return list;
	}

	private static Dictionary<string, object> V2ieQ1IhSoT(BridgeDocumentContext bridgeDocumentContext_0, object object_2, List<oMvyW8JCsopppxoq5oFO> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		double num = BridgeDocumentContext.A9CeGB6unEF(250.0);
		double num2 = ((KyPgSCJLbUWJHeFdy4G2)object_2).pjwJL62nFtH - num;
		double num3 = ((KyPgSCJLbUWJHeFdy4G2)object_2).aZnJLrbvRsj + num;
		double num4 = ((KyPgSCJLbUWJHeFdy4G2)object_2).cnwJLXFhIxv - num;
		double num5 = ((KyPgSCJLbUWJHeFdy4G2)object_2).kkGJL0HRQj6 + num;
		double num6 = ((KyPgSCJLbUWJHeFdy4G2)object_2).tJoJL2uMAf8 - BridgeDocumentContext.A9CeGB6unEF(100.0);
		double num7 = ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1 + BridgeDocumentContext.A9CeGB6unEF(2200.0);
		oMvyW8JCsopppxoq5oFO oMvyW8JCsopppxoq5oFO2 = null;
		double num8 = double.MaxValue;
		for (int i = 0; i < list_0.Count; i++)
		{
			oMvyW8JCsopppxoq5oFO oMvyW8JCsopppxoq5oFO3 = list_0[i];
			if (oMvyW8JCsopppxoq5oFO3.GXbJClXEyO8 >= num6 && !(oMvyW8JCsopppxoq5oFO3.FOCJCeXWBgm > num7) && (((!(oMvyW8JCsopppxoq5oFO3.UUcJCUeG110 < num2) && oMvyW8JCsopppxoq5oFO3.UUcJCUeG110 <= num3 && oMvyW8JCsopppxoq5oFO3.uxpJCL0n8yL >= num4 && oMvyW8JCsopppxoq5oFO3.uxpJCL0n8yL <= num5) | (!(oMvyW8JCsopppxoq5oFO3.ztNJCCSxT6L < num2) && oMvyW8JCsopppxoq5oFO3.ztNJCCSxT6L <= num3 && oMvyW8JCsopppxoq5oFO3.C7gJCiX2cWo >= num4 && oMvyW8JCsopppxoq5oFO3.C7gJCiX2cWo <= num5)) || aY2e6Jcpx7A(oMvyW8JCsopppxoq5oFO3.UUcJCUeG110, oMvyW8JCsopppxoq5oFO3.uxpJCL0n8yL, oMvyW8JCsopppxoq5oFO3.ztNJCCSxT6L, oMvyW8JCsopppxoq5oFO3.C7gJCiX2cWo, num2, num4, num3, num5)))
			{
				double num9 = Math.Abs(oMvyW8JCsopppxoq5oFO3.GXbJClXEyO8 - ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1);
				if (num9 < num8)
				{
					num8 = num9;
					oMvyW8JCsopppxoq5oFO2 = oMvyW8JCsopppxoq5oFO3;
				}
			}
		}
		if (oMvyW8JCsopppxoq5oFO2 != null)
		{
			string value = (string.IsNullOrWhiteSpace(oMvyW8JCsopppxoq5oFO2.Mark) ? "ĐK1" : oMvyW8JCsopppxoq5oFO2.Mark);
			return new Dictionary<string, object>
			{
				["enabled"] = true,
				["mark"] = value,
				["b"] = MeWe6uYNDEl(fN6e61D2EGN(oMvyW8JCsopppxoq5oFO2.tBjJCMoq8Be, 10.0), 150.0, 1500.0),
				["h"] = MeWe6uYNDEl(fN6e61D2EGN(oMvyW8JCsopppxoq5oFO2.LqTJC96dxLJ, 10.0), 200.0, 2000.0),
				["topLevel"] = Math.Round(bridgeDocumentContext_0.Bh7eGwltOY6(oMvyW8JCsopppxoq5oFO2.GXbJClXEyO8), 0)
			};
		}
		return null;
	}

	private static void qdseQ7kreU0(Document document_0, BridgeExportOptions bridgeExportOptions_0, Element element_0, double double_1, double double_2, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1, string string_2, string string_3, string string_4, string string_5, bool bool_0, out Dictionary<string, object> dictionary_0, out Dictionary<string, object> dictionary_1)
	{
		string text = string_2;
		string text2 = string_3;
		string text3 = ((!bool_0) ? null : string_4);
		string text4 = ((!bool_0) ? null : string_5);
		string value = "Bent";
		string value2 = "Bent";
		if (bridgeExportOptions_0 != null && bridgeExportOptions_0.RebarMode == BridgeRebarSourceMode.PreferRevit3DRebar && element_0 != null)
		{
			try
			{
				IList<Rebar> list = RebarHostData.GetRebarHostData(element_0)?.GetRebarsInHost();
				if (list != null && list.Count > 0)
				{
					double num = 0.5 * (double_1 + double_2);
					double num2 = 0.0;
					double num3 = 0.0;
					double num4 = 0.0;
					double num5 = 0.0;
					for (int i = 0; i < list.Count; i++)
					{
						Rebar rebar = list[i];
						if (rebar == null || !rebar.IsValidObject || !X1KeQO0NlcL(document_0, rebar, h9HpShJUYN2N8WTaBf3V_0, h9HpShJUYN2N8WTaBf3V_1, out var bool_1, out var double_3, out var double_4, out var double_5, out var bool_2))
						{
							continue;
						}
						double num6 = xu6e6SVGvQL(double_4);
						double num7 = MeWe6uYNDEl(fN6e61D2EGN(double_5, 10.0), 50.0, 400.0);
						string text5 = "d" + num6.ToString("0", (IFormatProvider?)TWAe6qSwt1w) + "a" + num7.ToString("0", (IFormatProvider?)TWAe6qSwt1w);
						double num8 = Math.PI * num6 * num6 * 0.25 * (1000.0 / num7);
						if (double_3 > num)
						{
							if (!bool_0)
							{
								continue;
							}
							if (!bool_1 || num8 <= num4)
							{
								if (!bool_1 && num8 > num5)
								{
									num5 = num8;
									text4 = text5;
								}
							}
							else
							{
								num4 = num8;
								text3 = text5;
								value2 = (bool_2 ? "Bent" : "Straight");
							}
						}
						else if (!bool_1 || num8 <= num2)
						{
							if (!bool_1 && num8 > num3)
							{
								num3 = num8;
								text2 = text5;
							}
						}
						else
						{
							num2 = num8;
							text = text5;
							value = (bool_2 ? "Bent" : "Straight");
						}
					}
					if (!bool_0 || string.IsNullOrWhiteSpace(text3) || !string.IsNullOrWhiteSpace(text4))
					{
						if (bool_0 && string.IsNullOrWhiteSpace(text3) && !string.IsNullOrWhiteSpace(text4))
						{
							text3 = text4;
						}
					}
					else
					{
						text4 = text3;
					}
				}
			}
			catch
			{
			}
		}
		dictionary_0 = new Dictionary<string, object>
		{
			["x"] = ((!string.IsNullOrWhiteSpace(text)) ? text : "d14a150"),
			["y"] = (string.IsNullOrWhiteSpace(text2) ? "d14a150" : text2),
			["endKind"] = value,
			["layerOrder"] = "Auto",
			["legLength"] = null
		};
		if (bool_0 && (!string.IsNullOrWhiteSpace(text3) || !string.IsNullOrWhiteSpace(text4)))
		{
			dictionary_1 = new Dictionary<string, object>
			{
				["x"] = text3,
				["y"] = text4,
				["endKind"] = value2,
				["layerOrder"] = "Auto",
				["legLength"] = null
			};
		}
		else
		{
			dictionary_1 = null;
		}
	}

	private static bool X1KeQO0NlcL(Document document_0, Rebar rebar_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1, out bool bool_0, out double double_1, out double double_2, out double double_3, out bool bool_1)
	{
		bool_0 = true;
		double_1 = 0.0;
		double_2 = 14.0;
		double_3 = 150.0;
		bool_1 = true;
		double_2 = uXXeQgNRrGm(document_0, rebar_0);
		if (double_2 > 0.0)
		{
			IList<Curve> centerlineCurves;
			try
			{
				centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
			}
			catch
			{
				return false;
			}
			if (centerlineCurves == null || centerlineCurves.Count == 0)
			{
				return false;
			}
			Curve curve = null;
			double num = 0.0;
			bool flag = false;
			for (int i = 0; i < centerlineCurves.Count; i++)
			{
				Curve curve2 = centerlineCurves[i];
				if (curve2 == null)
				{
					continue;
				}
				XYZ endPoint = curve2.GetEndPoint(0);
				XYZ endPoint2 = curve2.GetEndPoint(1);
				double num2 = endPoint2.X - endPoint.X;
				double num3 = endPoint2.Y - endPoint.Y;
				double num4 = endPoint2.Z - endPoint.Z;
				double num5 = Math.Sqrt(num2 * num2 + num3 * num3 + num4 * num4);
				if (num5 < 0.0001)
				{
					continue;
				}
				double num6 = Math.Abs(num4) / num5;
				if (!(num6 > 0.65) || BridgeDocumentContext.QGVeGvTfyTK(num5) < 60.0)
				{
					if (num6 < 0.35 && num5 > num)
					{
						num = num5;
						curve = curve2;
					}
				}
				else
				{
					flag = true;
				}
			}
			if (!(curve == null) && BridgeDocumentContext.QGVeGvTfyTK(num) >= 300.0)
			{
				XYZ endPoint3 = curve.GetEndPoint(0);
				XYZ endPoint4 = curve.GetEndPoint(1);
				double_1 = 0.5 * (endPoint3.Z + endPoint4.Z);
				double num7 = endPoint4.X - endPoint3.X;
				double num8 = endPoint4.Y - endPoint3.Y;
				double num9 = Math.Sqrt(num7 * num7 + num8 * num8);
				if (num9 >= 1E-06)
				{
					num7 /= num9;
					num8 /= num9;
					double num10 = Math.Abs(num7 * h9HpShJUYN2N8WTaBf3V_0.X + num8 * h9HpShJUYN2N8WTaBf3V_0.Y);
					double num11 = Math.Abs(num7 * h9HpShJUYN2N8WTaBf3V_1.X + num8 * h9HpShJUYN2N8WTaBf3V_1.Y);
					bool_0 = num10 >= num11;
					bool flag2 = false;
					try
					{
						ElementId hookTypeId = rebar_0.GetHookTypeId(0);
						ElementId hookTypeId2 = rebar_0.GetHookTypeId(1);
						flag2 = (hookTypeId != null && hookTypeId != ElementId.InvalidElementId) || (hookTypeId2 != null && hookTypeId2 != ElementId.InvalidElementId);
					}
					catch
					{
					}
					bool_1 = flag | flag2;
					double_3 = QaueQa2dB42(rebar_0);
					return double_3 > 0.0;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static bool BcyeQq0tkOm(Document document_0, Element element_0, string string_2, out string string_3, out string string_4)
	{
		string_3 = null;
		string_4 = null;
		try
		{
			IList<Rebar> list = RebarHostData.GetRebarHostData(element_0)?.GetRebarsInHost();
			if (list == null || list.Count == 0)
			{
				return false;
			}
			int num = 0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			for (int i = 0; i < list.Count; i++)
			{
				Rebar rebar = list[i];
				if (rebar == null || !rebar.IsValidObject)
				{
					continue;
				}
				double num5 = uXXeQgNRrGm(document_0, rebar);
				IList<Curve> centerlineCurves = rebar.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeOnlyPlanarCurves, 0);
				if (centerlineCurves == null || centerlineCurves.Count == 0)
				{
					continue;
				}
				double num6 = 0.0;
				double num7 = 0.0;
				for (int j = 0; j < centerlineCurves.Count; j++)
				{
					XYZ endPoint = centerlineCurves[j].GetEndPoint(0);
					XYZ endPoint2 = centerlineCurves[j].GetEndPoint(1);
					num6 += Math.Abs(endPoint2.Z - endPoint.Z);
					double num8 = endPoint2.X - endPoint.X;
					double num9 = endPoint2.Y - endPoint.Y;
					num7 += Math.Sqrt(num8 * num8 + num9 * num9);
				}
				if (!(num6 > num7 * 2.0) || BridgeDocumentContext.QGVeGvTfyTK(num6) < 1000.0)
				{
					if (rebar.Quantity >= 3)
					{
						double num10 = QaueQa2dB42(rebar);
						if (num10 >= 40.0 && num10 <= 350.0 && num10 > num4)
						{
							num4 = num10;
							num3 = num5;
						}
					}
				}
				else
				{
					num += Math.Max(1, rebar.Quantity);
					if (num5 > num2)
					{
						num2 = num5;
					}
				}
			}
			if (num > 0 && num2 > 0.0)
			{
				if (!(string_2 == "SquarePrecast"))
				{
					if (string_2 == "Bored" && num >= 6)
					{
						double num11 = MeWe6uYNDEl(xu6e6SVGvQL(num2), 14.0, 40.0);
						string_3 = num.ToString((IFormatProvider?)TWAe6qSwt1w) + "d" + num11.ToString("0", (IFormatProvider?)TWAe6qSwt1w);
					}
				}
				else
				{
					int num12;
					if (num <= 6)
					{
						num12 = 4;
					}
					else
					{
						num12 = ((num > 10) ? 12 : 8);
					}
					double num13 = MeWe6uYNDEl(xu6e6SVGvQL(num2), 12.0, 32.0);
					string_3 = num12.ToString((IFormatProvider?)TWAe6qSwt1w) + "d" + num13.ToString("0", (IFormatProvider?)TWAe6qSwt1w);
				}
			}
			if (num3 > 0.0 && num4 > 0.0 && string_2 != "Phc")
			{
				double num14 = MeWe6uYNDEl(xu6e6SVGvQL(num3), 6.0, 16.0);
				double num15 = MeWe6uYNDEl(fN6e61D2EGN(num4, 10.0), 50.0, 300.0);
				string_4 = "d" + num14.ToString("0", (IFormatProvider?)TWAe6qSwt1w) + "a" + num15.ToString("0", (IFormatProvider?)TWAe6qSwt1w);
			}
			return string_3 != null || string_4 != null;
		}
		catch
		{
			return false;
		}
	}

	private static double uXXeQgNRrGm(Document document_0, Element element_0)
	{
		if (document_0 == null || element_0 == null)
		{
			return 0.0;
		}
		try
		{
			ElementId typeId = element_0.GetTypeId();
			if (typeId == null || typeId == ElementId.InvalidElementId)
			{
				return 0.0;
			}
			Element element = document_0.GetElement(typeId);
			if (element == null)
			{
				return 0.0;
			}
			Parameter parameter = element.get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
			if (parameter != null && parameter.StorageType == StorageType.Double)
			{
				double num = BridgeDocumentContext.QGVeGvTfyTK(parameter.AsDouble());
				if (num > 3.0 && num < 60.0)
				{
					return num;
				}
			}
		}
		catch
		{
		}
		return 0.0;
	}

	private static double QaueQa2dB42(Rebar rebar_0)
	{
		try
		{
			if (rebar_0.LayoutRule == RebarLayoutRule.Single || rebar_0.Quantity <= 1)
			{
				return 150.0;
			}
			double num = BridgeDocumentContext.QGVeGvTfyTK(rebar_0.MaxSpacing);
			if (!(num < 40.0) && num <= 500.0)
			{
				return num;
			}
			RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
			if (shapeDrivenAccessor != null)
			{
				double num2 = BridgeDocumentContext.QGVeGvTfyTK(shapeDrivenAccessor.ArrayLength);
				if (!(num2 <= 50.0) && rebar_0.Quantity > 1)
				{
					return num2 / (double)(rebar_0.Quantity - 1);
				}
			}
		}
		catch
		{
		}
		return 150.0;
	}

	private static List<g20TjyJLn3KCCSoliBEG> o4DeQKwqQUX(Element element_0, Options options_0)
	{
		List<g20TjyJLn3KCCSoliBEG> list = new List<g20TjyJLn3KCCSoliBEG>();
		if (element_0 == null || !element_0.IsValidObject)
		{
			return list;
		}
		using (GeometryElement geometryElement = element_0.get_Geometry(options_0))
		{
			if (geometryElement != null)
			{
				yJFeQEsxFs9(geometryElement, list);
			}
		}
		return list;
	}

	private static void yJFeQEsxFs9(GeometryElement geometryElement_0, List<g20TjyJLn3KCCSoliBEG> list_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid solid))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				using GeometryElement geometryElement = geometryInstance.GetInstanceGeometry();
				if (geometryElement != null)
				{
					yJFeQEsxFs9(geometryElement, list_0);
				}
			}
			else if (solid.Volume > 1E-06 && solid.Faces != null && solid.Faces.Size > 0)
			{
				g20TjyJLn3KCCSoliBEG g20TjyJLn3KCCSoliBEG2 = h7ueQ4AlDUE(solid);
				if (g20TjyJLn3KCCSoliBEG2 != null)
				{
					list_0.Add(g20TjyJLn3KCCSoliBEG2);
				}
			}
		}
	}

	private static g20TjyJLn3KCCSoliBEG h7ueQ4AlDUE(Solid solid_0)
	{
		double num = double.MaxValue;
		double num2 = double.MinValue;
		double num3 = double.MaxValue;
		double num4 = double.MinValue;
		double num5 = double.MaxValue;
		double num6 = double.MinValue;
		bool flag = false;
		bool dFwJLl6XfO = false;
		bool tbeJLMwxVWf = false;
		double num7 = double.MaxValue;
		List<aDFDwxJUd45ICEa6Fkbb> list = new List<aDFDwxJUd45ICEa6Fkbb>();
		foreach (Face face in solid_0.Faces)
		{
			if (face is CylindricalFace)
			{
				dFwJLl6XfO = true;
			}
			else if (face is PlanarFace planarFace)
			{
				double z = planarFace.FaceNormal.Z;
				if (z <= 0.92)
				{
					if (z > 0.18 && z <= 0.92 && planarFace.Area > 0.25)
					{
						tbeJLMwxVWf = true;
						foreach (EdgeArray edgeLoop in planarFace.EdgeLoops)
						{
							foreach (Edge item in edgeLoop)
							{
								IList<XYZ> list2 = item.Tessellate();
								if (list2 == null)
								{
									continue;
								}
								for (int i = 0; i < list2.Count; i++)
								{
									if (!(list2[i].Z >= num7))
									{
										num7 = list2[i].Z;
									}
								}
							}
						}
					}
				}
				else
				{
					aDFDwxJUd45ICEa6Fkbb aDFDwxJUd45ICEa6Fkbb2 = new aDFDwxJUd45ICEa6Fkbb
					{
						EchJUpg5AZm = planarFace.Origin.Z,
						uSlJUtCDdJe = z,
						yqtJUzd0VPh = planarFace.Area
					};
					EdgeArray edgeArray = null;
					double num8 = 0.0;
					foreach (EdgeArray edgeLoop2 in planarFace.EdgeLoops)
					{
						double num9 = 0.0;
						foreach (Edge item2 in edgeLoop2)
						{
							Curve curve = item2.AsCurve();
							if (curve != null)
							{
								num9 += curve.Length;
							}
						}
						if (num9 > num8)
						{
							num8 = num9;
							edgeArray = edgeLoop2;
						}
					}
					if (edgeArray != null)
					{
						foreach (Edge item3 in edgeArray)
						{
							IList<XYZ> list3 = item3.Tessellate();
							if (list3 != null && list3.Count != 0)
							{
								int num10 = ((list3.Count <= 1) ? 1 : (list3.Count - 1));
								for (int j = 0; j < num10; j++)
								{
									aDFDwxJUd45ICEa6Fkbb2.FPZJLV4pp4h.Add(list3[j]);
								}
							}
						}
					}
					list.Add(aDFDwxJUd45ICEa6Fkbb2);
				}
			}
			Mesh mesh = null;
			try
			{
				mesh = face.Triangulate();
			}
			catch
			{
			}
			if (!(mesh != null))
			{
				continue;
			}
			IList<XYZ> vertices = mesh.Vertices;
			if (vertices == null)
			{
				continue;
			}
			for (int k = 0; k < vertices.Count; k++)
			{
				XYZ xYZ = vertices[k];
				if (xYZ != null)
				{
					if (xYZ.X < num)
					{
						num = xYZ.X;
					}
					if (!(xYZ.X <= num2))
					{
						num2 = xYZ.X;
					}
					if (!(xYZ.Y >= num3))
					{
						num3 = xYZ.Y;
					}
					if (!(xYZ.Y <= num4))
					{
						num4 = xYZ.Y;
					}
					if (!(xYZ.Z >= num5))
					{
						num5 = xYZ.Z;
					}
					if (!(xYZ.Z <= num6))
					{
						num6 = xYZ.Z;
					}
					flag = true;
				}
			}
		}
		if (flag)
		{
			return new g20TjyJLn3KCCSoliBEG
			{
				yRwJLstUjYH = num,
				a2uJLHUPj8E = num2,
				vCnJLUfnJRr = num3,
				L3cJLLZkYfa = num4,
				jriJLCQbreM = num5,
				WMaJLi5WfwE = num6,
				QFcJLeIhijG = solid_0.Volume,
				dFwJLl6XfO8 = dFwJLl6XfO,
				TbeJLMwxVWf = tbeJLMwxVWf,
				K3EJL9c8dZK = ((num7 >= 8.988465674311579E+307) ? num5 : num7),
				Qh8JLxHCBd4 = list
			};
		}
		return null;
	}

	private static bool YBPeQo5u84o(Element element_0, long long_0, string string_2, List<g20TjyJLn3KCCSoliBEG> list_0, BoundingBoxXYZ boundingBoxXYZ_0, bool bool_0, out fPdq7rJLmslarAUr9W9i fPdq7rJLmslarAUr9W9i_0)
	{
		fPdq7rJLmslarAUr9W9i_0 = null;
		bool flag = false;
		double num;
		double num2;
		double num3;
		double num4;
		double num5;
		double num6;
		if (list_0 == null || list_0.Count <= 0)
		{
			if (boundingBoxXYZ_0 == null)
			{
				return false;
			}
			num = boundingBoxXYZ_0.Min.X;
			num2 = boundingBoxXYZ_0.Max.X;
			num3 = boundingBoxXYZ_0.Min.Y;
			num4 = boundingBoxXYZ_0.Max.Y;
			num5 = boundingBoxXYZ_0.Min.Z;
			num6 = boundingBoxXYZ_0.Max.Z;
		}
		else
		{
			num = list_0.Min((g20TjyJLn3KCCSoliBEG s) => s.yRwJLstUjYH);
			num2 = list_0.Max((g20TjyJLn3KCCSoliBEG s) => s.a2uJLHUPj8E);
			num3 = list_0.Min((g20TjyJLn3KCCSoliBEG s) => s.vCnJLUfnJRr);
			num4 = list_0.Max((g20TjyJLn3KCCSoliBEG s) => s.L3cJLLZkYfa);
			num5 = list_0.Min((g20TjyJLn3KCCSoliBEG s) => s.jriJLCQbreM);
			num6 = list_0.Max((g20TjyJLn3KCCSoliBEG s) => s.WMaJLi5WfwE);
			flag = list_0.Any((g20TjyJLn3KCCSoliBEG s) => s.dFwJLl6XfO8);
		}
		double num7 = BridgeDocumentContext.QGVeGvTfyTK(Math.Max(0.0, num2 - num));
		double num8 = BridgeDocumentContext.QGVeGvTfyTK(Math.Max(0.0, num4 - num3));
		double num9 = BridgeDocumentContext.QGVeGvTfyTK(Math.Max(0.0, num6 - num5));
		double num10 = Math.Max(num7, num8);
		double num11 = Math.Min(num7, num8);
		if (!(num10 >= 120.0) || !(num9 >= 600.0))
		{
			return false;
		}
		string string_3 = aLXe68DMUBV(string_2);
		bool flag2 = HlZe65Jkgbp(string_3, "dai") || HlZe65Jkgbp(string_3, "cap") || HlZe65Jkgbp(string_3, "footing") || HlZe65Jkgbp(string_3, "mong don") || HlZe65Jkgbp(string_3, "mong bang") || HlZe65Jkgbp(string_3, "strip");
		bool flag3 = (HlZe65Jkgbp(string_3, "coc") || HlZe65Jkgbp(string_3, "pile") || HlZe65Jkgbp(string_3, "phc") || HlZe65Jkgbp(string_3, "spun") || HlZe65Jkgbp(string_3, "bored") || HlZe65Jkgbp(string_3, "khoan nhoi")) && !flag2;
		bool num12 = !(num10 > 2500.0) && num11 >= 120.0 && Math.Abs(num7 - num8) <= Math.Max(150.0, 0.45 * num10) && num9 / Math.Max(1.0, num10) >= 2.5 && num9 >= 1500.0;
		bool flag4 = bool_0 && num10 <= 2000.0 && num9 / Math.Max(1.0, num10) >= 1.5;
		if (num12 || flag3 || flag4)
		{
			if (list_0 != null && list_0.Count > 1)
			{
				double num13 = list_0.Max((g20TjyJLn3KCCSoliBEG s) => Math.Max(s.DxMm, s.DyMm));
				double num14 = list_0.Min((g20TjyJLn3KCCSoliBEG s) => Math.Max(s.DxMm, s.DyMm));
				if (num13 >= 900.0 && num13 > num14 * 1.6)
				{
					return false;
				}
			}
			double double_ = VrNe6D6PEoV(list_0, num7, num8, out var bool_1);
			bool flag5 = (flag | bool_1) || HlZe65Jkgbp(string_3, "phc") || HlZe65Jkgbp(string_3, "tron") || HlZe65Jkgbp(string_3, "bored") || HlZe65Jkgbp(string_3, "nhoi") || HlZe65Jkgbp(string_3, "spun");
			string hEKJLJIZs8p = zWke6v8d4aA(string_3, flag5, double_);
			fPdq7rJLmslarAUr9W9i_0 = new fPdq7rJLmslarAUr9W9i
			{
				HLLJLjbppsG = element_0,
				oKRJLN2ZlW2 = long_0,
				YGuJLcd5RxZ = 0.5 * (num + num2),
				Uc9JLTifiKQ = 0.5 * (num3 + num4),
				EmhJL3lbE6v = num5,
				CYOJLZIE6eb = num6,
				EdVJLPYXu94 = MeWe6uYNDEl(double_, 150.0, 3000.0),
				LengthMm = Math.Max(1000.0, num9),
				zLAJLRmVHuZ = flag5,
				hEKJLJIZs8p = hEKJLJIZs8p,
				ABaJLDjj27T = string_2
			};
			return true;
		}
		return false;
	}

	private static KyPgSCJLbUWJHeFdy4G2 WqkeQkDbtLO(Element element_0, long long_0, string string_2, string string_3, List<g20TjyJLn3KCCSoliBEG> list_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		KyPgSCJLbUWJHeFdy4G2 kyPgSCJLbUWJHeFdy4G = new KyPgSCJLbUWJHeFdy4G2
		{
			i4qJLv1iOQY = element_0,
			ILlJLB30S69 = long_0,
			YvCJLGgspjq = (element_0.UniqueId ?? long_0.ToString((IFormatProvider?)TWAe6qSwt1w)),
			rcBJLhhjZtH = string_2,
			FZhJLwaoJqM = string_3,
			kH9JLQSsPrE = (element_0 is WallFoundation)
		};
		if (list_0 == null || list_0.Count <= 1 || element_0 is WallFoundation || element_0 is Floor)
		{
			if (list_0 != null && list_0.Count > 0)
			{
				kyPgSCJLbUWJHeFdy4G.b0XJLIp2sF4.AddRange(list_0);
			}
		}
		else
		{
			g20TjyJLn3KCCSoliBEG g20TjyJLn3KCCSoliBEG2 = list_0.OrderByDescending((g20TjyJLn3KCCSoliBEG s) => s.PlanAreaEstMm2 * Math.Min(s.DzMm, 2500.0)).First();
			double jriJLCQbreM = g20TjyJLn3KCCSoliBEG2.jriJLCQbreM;
			double wMaJLi5WfwE = g20TjyJLn3KCCSoliBEG2.WMaJLi5WfwE;
			double planAreaEstMm = g20TjyJLn3KCCSoliBEG2.PlanAreaEstMm2;
			List<g20TjyJLn3KCCSoliBEG> list = new List<g20TjyJLn3KCCSoliBEG>();
			for (int num = 0; num < list_0.Count; num++)
			{
				g20TjyJLn3KCCSoliBEG g20TjyJLn3KCCSoliBEG3 = list_0[num];
				double num2 = Math.Max(g20TjyJLn3KCCSoliBEG3.DxMm, g20TjyJLn3KCCSoliBEG3.DyMm);
				if (g20TjyJLn3KCCSoliBEG3 == g20TjyJLn3KCCSoliBEG2 || !(num2 <= 1800.0) || !(g20TjyJLn3KCCSoliBEG3.PlanAreaEstMm2 < planAreaEstMm * 0.45) || !(g20TjyJLn3KCCSoliBEG3.jriJLCQbreM < jriJLCQbreM - BridgeDocumentContext.A9CeGB6unEF(300.0)) || !(g20TjyJLn3KCCSoliBEG3.WMaJLi5WfwE <= wMaJLi5WfwE - BridgeDocumentContext.A9CeGB6unEF(30.0)))
				{
					if (g20TjyJLn3KCCSoliBEG3 == g20TjyJLn3KCCSoliBEG2 || !(g20TjyJLn3KCCSoliBEG3.DzMm >= 40.0) || !(g20TjyJLn3KCCSoliBEG3.DzMm <= 250.0) || !(Math.Abs(BridgeDocumentContext.QGVeGvTfyTK(g20TjyJLn3KCCSoliBEG3.WMaJLi5WfwE - jriJLCQbreM)) <= 50.0) || !(g20TjyJLn3KCCSoliBEG3.DxMm >= g20TjyJLn3KCCSoliBEG2.DxMm * 0.9))
					{
						list.Add(g20TjyJLn3KCCSoliBEG3);
						continue;
					}
					kyPgSCJLbUWJHeFdy4G.X1pJL5b3iPQ = MeWe6uYNDEl(fN6e61D2EGN(g20TjyJLn3KCCSoliBEG3.DzMm, 10.0), 50.0, 250.0);
					double num3 = 0.5 * Math.Max(0.0, g20TjyJLn3KCCSoliBEG3.DxMm - g20TjyJLn3KCCSoliBEG2.DxMm);
					kyPgSCJLbUWJHeFdy4G.H04JLuIl0PG = MeWe6uYNDEl(fN6e61D2EGN((num3 <= 10.0) ? 100.0 : num3, 10.0), 0.0, 400.0);
					continue;
				}
				double double_ = woye6bwjWbZ(g20TjyJLn3KCCSoliBEG3, out var bool_);
				bool flag = g20TjyJLn3KCCSoliBEG3.dFwJLl6XfO8 | bool_;
				kyPgSCJLbUWJHeFdy4G.sF7JLyJkuum.Add(new fPdq7rJLmslarAUr9W9i
				{
					HLLJLjbppsG = element_0,
					oKRJLN2ZlW2 = long_0,
					YGuJLcd5RxZ = 0.5 * (g20TjyJLn3KCCSoliBEG3.yRwJLstUjYH + g20TjyJLn3KCCSoliBEG3.a2uJLHUPj8E),
					Uc9JLTifiKQ = 0.5 * (g20TjyJLn3KCCSoliBEG3.vCnJLUfnJRr + g20TjyJLn3KCCSoliBEG3.L3cJLLZkYfa),
					EmhJL3lbE6v = g20TjyJLn3KCCSoliBEG3.jriJLCQbreM,
					CYOJLZIE6eb = g20TjyJLn3KCCSoliBEG3.WMaJLi5WfwE,
					EdVJLPYXu94 = MeWe6uYNDEl(double_, 150.0, 3000.0),
					LengthMm = Math.Max(1000.0, g20TjyJLn3KCCSoliBEG3.DzMm),
					zLAJLRmVHuZ = flag,
					hEKJLJIZs8p = zWke6v8d4aA(aLXe68DMUBV(string_3), flag, double_),
					ABaJLDjj27T = string_3
				});
			}
			if (list.Count == 0)
			{
				list.Add(g20TjyJLn3KCCSoliBEG2);
			}
			kyPgSCJLbUWJHeFdy4G.b0XJLIp2sF4 = list;
		}
		if (kyPgSCJLbUWJHeFdy4G.b0XJLIp2sF4.Count <= 0)
		{
			if (boundingBoxXYZ_0 == null)
			{
				return null;
			}
			kyPgSCJLbUWJHeFdy4G.pjwJL62nFtH = boundingBoxXYZ_0.Min.X;
			kyPgSCJLbUWJHeFdy4G.aZnJLrbvRsj = boundingBoxXYZ_0.Max.X;
			kyPgSCJLbUWJHeFdy4G.cnwJLXFhIxv = boundingBoxXYZ_0.Min.Y;
			kyPgSCJLbUWJHeFdy4G.kkGJL0HRQj6 = boundingBoxXYZ_0.Max.Y;
			kyPgSCJLbUWJHeFdy4G.tJoJL2uMAf8 = boundingBoxXYZ_0.Min.Z;
			kyPgSCJLbUWJHeFdy4G.KoIJLfLsuv1 = boundingBoxXYZ_0.Max.Z;
		}
		else
		{
			kyPgSCJLbUWJHeFdy4G.pjwJL62nFtH = kyPgSCJLbUWJHeFdy4G.b0XJLIp2sF4.Min((g20TjyJLn3KCCSoliBEG s) => s.yRwJLstUjYH);
			kyPgSCJLbUWJHeFdy4G.aZnJLrbvRsj = kyPgSCJLbUWJHeFdy4G.b0XJLIp2sF4.Max((g20TjyJLn3KCCSoliBEG s) => s.a2uJLHUPj8E);
			kyPgSCJLbUWJHeFdy4G.cnwJLXFhIxv = kyPgSCJLbUWJHeFdy4G.b0XJLIp2sF4.Min((g20TjyJLn3KCCSoliBEG s) => s.vCnJLUfnJRr);
			kyPgSCJLbUWJHeFdy4G.kkGJL0HRQj6 = kyPgSCJLbUWJHeFdy4G.b0XJLIp2sF4.Max((g20TjyJLn3KCCSoliBEG s) => s.L3cJLLZkYfa);
			kyPgSCJLbUWJHeFdy4G.tJoJL2uMAf8 = kyPgSCJLbUWJHeFdy4G.b0XJLIp2sF4.Min((g20TjyJLn3KCCSoliBEG s) => s.jriJLCQbreM);
			kyPgSCJLbUWJHeFdy4G.KoIJLfLsuv1 = kyPgSCJLbUWJHeFdy4G.b0XJLIp2sF4.Max((g20TjyJLn3KCCSoliBEG s) => s.WMaJLi5WfwE);
		}
		double num4 = BridgeDocumentContext.QGVeGvTfyTK(kyPgSCJLbUWJHeFdy4G.aZnJLrbvRsj - kyPgSCJLbUWJHeFdy4G.pjwJL62nFtH);
		double num5 = BridgeDocumentContext.QGVeGvTfyTK(kyPgSCJLbUWJHeFdy4G.kkGJL0HRQj6 - kyPgSCJLbUWJHeFdy4G.cnwJLXFhIxv);
		double num6 = BridgeDocumentContext.QGVeGvTfyTK(kyPgSCJLbUWJHeFdy4G.KoIJLfLsuv1 - kyPgSCJLbUWJHeFdy4G.tJoJL2uMAf8);
		if (!(num4 >= 250.0) || num5 < 250.0 || !(num6 >= 30.0))
		{
			return null;
		}
		return kyPgSCJLbUWJHeFdy4G;
	}

	private static List<YmtTsIJL1LD9VYGDgw7o> g0FeQARWC8n(Document document_0)
	{
		List<YmtTsIJL1LD9VYGDgw7o> list = new List<YmtTsIJL1LD9VYGDgw7o>();
		try
		{
			IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements();
			for (int i = 0; i < list2.Count; i++)
			{
				Element element = list2[i];
				if (element == null || !element.IsValidObject)
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				double z = boundingBoxXYZ.Min.Z;
				double z2 = boundingBoxXYZ.Max.Z;
				if (BridgeDocumentContext.QGVeGvTfyTK(z2 - z) < 250.0)
				{
					continue;
				}
				XYZ xYZ = new XYZ(0.5 * (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X), 0.5 * (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y), z);
				XYZ basisX = XYZ.BasisX;
				XYZ basisY = XYZ.BasisY;
				double double_ = BridgeDocumentContext.QGVeGvTfyTK(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X);
				double double_2 = BridgeDocumentContext.QGVeGvTfyTK(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y);
				if (element is FamilyInstance familyInstance)
				{
					if (familyInstance.Location is LocationPoint { Point: not null } locationPoint)
					{
						xYZ = locationPoint.Point;
					}
					Transform transform = familyInstance.GetTransform();
					if (transform != null)
					{
						basisX = transform.BasisX;
						basisY = transform.BasisY;
					}
					if (hIhe6rln9KE(document_0, familyInstance, out var double_3, out var double_4))
					{
						double_ = double_3;
						double_2 = double_4;
					}
				}
				list.Add(new YmtTsIJL1LD9VYGDgw7o
				{
					MsyJL7HDeF9 = element,
					lhqJLObffGH = element.Id.HRlnAakAwKx(),
					Mark = Dcoe60lb7ep(element),
					TyrJLqItDQ3 = xYZ.X,
					HWwJLgrUofQ = xYZ.Y,
					lpcJLaBVFxy = z,
					Fs0JLKYwLr7 = z2,
					QfMJLEwucbg = MeWe6uYNDEl(double_, 150.0, 3000.0),
					zK2JL4NgBZN = MeWe6uYNDEl(double_2, 150.0, 3000.0),
					DNNJLooOniX = basisX,
					swBJLkFgano = basisY
				});
			}
		}
		catch
		{
		}
		return list;
	}

	private static List<hdBYlQJLA9Fk7F7eTQeK> cBTeQF5uS6A(Document document_0)
	{
		List<hdBYlQJLA9Fk7F7eTQeK> list = new List<hdBYlQJLA9Fk7F7eTQeK>();
		try
		{
			IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_Walls).OfClass(typeof(Wall)).WhereElementIsNotElementType()
				.ToElements();
			for (int i = 0; i < list2.Count; i++)
			{
				if (list2[i] is Wall { IsValidObject: not false, Location: LocationCurve location } wall && !(location.Curve == null))
				{
					BoundingBoxXYZ boundingBoxXYZ = ((Element)wall).get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						XYZ endPoint = location.Curve.GetEndPoint(0);
						XYZ endPoint2 = location.Curve.GetEndPoint(1);
						double double_ = BridgeDocumentContext.QGVeGvTfyTK(wall.Width);
						Parameter parameter = ((Element)wall).get_Parameter(BuiltInParameter.WALL_STRUCTURAL_SIGNIFICANT);
						bool i5KJCnoXsa = parameter != null && parameter.AsInteger() == 1;
						list.Add(new hdBYlQJLA9Fk7F7eTQeK
						{
							J2VJLFKfYZU = wall,
							QkrJLYbTqUo = endPoint.X,
							hcaJLdoe8UA = endPoint.Y,
							pBxJLpUKvkZ = endPoint2.X,
							ml1JLtsxgoK = endPoint2.Y,
							YosJLz9p1q4 = boundingBoxXYZ.Min.Z,
							SwlJCVclWe3 = boundingBoxXYZ.Max.Z,
							WidthMm = MeWe6uYNDEl(double_, 100.0, 1000.0),
							I5KJCnoXsa2 = i5KJCnoXsa
						});
					}
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private static List<oMvyW8JCsopppxoq5oFO> XuseQYcbA1n(Document document_0)
	{
		List<oMvyW8JCsopppxoq5oFO> list = new List<oMvyW8JCsopppxoq5oFO>();
		try
		{
			IList<Element> list2 = new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType()
				.ToElements();
			for (int i = 0; i < list2.Count; i++)
			{
				if (!(list2[i] is FamilyInstance { IsValidObject: not false, Location: LocationCurve location } familyInstance) || location.Curve == null)
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ = ((Element)familyInstance).get_BoundingBox((View)null);
				if (boundingBoxXYZ == null)
				{
					continue;
				}
				XYZ endPoint = location.Curve.GetEndPoint(0);
				XYZ endPoint2 = location.Curve.GetEndPoint(1);
				double num = Math.Abs(endPoint2.Z - endPoint.Z);
				double length = location.Curve.Length;
				if (!(length < 0.5) && !(num > length * 0.5))
				{
					double double_ = 220.0;
					double double_2 = BridgeDocumentContext.QGVeGvTfyTK(boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z);
					if (hIhe6rln9KE(document_0, familyInstance, out var double_3, out var double_4))
					{
						double_ = double_3;
						double_2 = double_4;
					}
					list.Add(new oMvyW8JCsopppxoq5oFO
					{
						LieJCHaDCl2 = familyInstance,
						Mark = Dcoe60lb7ep(familyInstance),
						UUcJCUeG110 = endPoint.X,
						uxpJCL0n8yL = endPoint.Y,
						ztNJCCSxT6L = endPoint2.X,
						C7gJCiX2cWo = endPoint2.Y,
						FOCJCeXWBgm = boundingBoxXYZ.Min.Z,
						GXbJClXEyO8 = boundingBoxXYZ.Max.Z,
						tBjJCMoq8Be = MeWe6uYNDEl(double_, 150.0, 1500.0),
						LqTJC96dxLJ = MeWe6uYNDEl(double_2, 200.0, 2500.0)
					});
				}
			}
		}
		catch
		{
		}
		return list;
	}

	private static List<h9HpShJUYN2N8WTaBf3V> DooeQdgVeVI(BridgeDocumentContext bridgeDocumentContext_0, List<g20TjyJLn3KCCSoliBEG> list_0)
	{
		aDFDwxJUd45ICEa6Fkbb aDFDwxJUd45ICEa6Fkbb2 = null;
		double num = -1.0;
		for (int i = 0; i < ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).b0XJLIp2sF4.Count; i++)
		{
			g20TjyJLn3KCCSoliBEG g20TjyJLn3KCCSoliBEG2 = ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).b0XJLIp2sF4[i];
			for (int j = 0; j < g20TjyJLn3KCCSoliBEG2.Qh8JLxHCBd4.Count; j++)
			{
				aDFDwxJUd45ICEa6Fkbb aDFDwxJUd45ICEa6Fkbb3 = g20TjyJLn3KCCSoliBEG2.Qh8JLxHCBd4[j];
				if (aDFDwxJUd45ICEa6Fkbb3.FPZJLV4pp4h.Count >= 3)
				{
					double yqtJUzd0VPh = aDFDwxJUd45ICEa6Fkbb3.yqtJUzd0VPh;
					if (yqtJUzd0VPh > num)
					{
						num = yqtJUzd0VPh;
						aDFDwxJUd45ICEa6Fkbb2 = aDFDwxJUd45ICEa6Fkbb3;
					}
				}
			}
		}
		if (aDFDwxJUd45ICEa6Fkbb2 == null || aDFDwxJUd45ICEa6Fkbb2.FPZJLV4pp4h.Count < 3)
		{
			double double_ = bridgeDocumentContext_0.nP1eGGjFaLX(((KyPgSCJLbUWJHeFdy4G2)(object)list_0).pjwJL62nFtH);
			double double_2 = bridgeDocumentContext_0.nP1eGGjFaLX(((KyPgSCJLbUWJHeFdy4G2)(object)list_0).aZnJLrbvRsj);
			double double_3 = bridgeDocumentContext_0.SdGeGh20NOl(((KyPgSCJLbUWJHeFdy4G2)(object)list_0).cnwJLXFhIxv);
			double double_4 = bridgeDocumentContext_0.SdGeGh20NOl(((KyPgSCJLbUWJHeFdy4G2)(object)list_0).kkGJL0HRQj6);
			return new List<h9HpShJUYN2N8WTaBf3V>
			{
				new h9HpShJUYN2N8WTaBf3V(double_, double_3),
				new h9HpShJUYN2N8WTaBf3V(double_2, double_3),
				new h9HpShJUYN2N8WTaBf3V(double_2, double_4),
				new h9HpShJUYN2N8WTaBf3V(double_, double_4)
			};
		}
		List<h9HpShJUYN2N8WTaBf3V> list = new List<h9HpShJUYN2N8WTaBf3V>(aDFDwxJUd45ICEa6Fkbb2.FPZJLV4pp4h.Count);
		for (int k = 0; k < aDFDwxJUd45ICEa6Fkbb2.FPZJLV4pp4h.Count; k++)
		{
			bridgeDocumentContext_0.qmmeGQHG1aI(aDFDwxJUd45ICEa6Fkbb2.FPZJLV4pp4h[k], out var double_5, out var double_6);
			list.Add(new h9HpShJUYN2N8WTaBf3V(double_5, double_6));
		}
		return list;
	}

	private static void ByOeQpUhnPS(object object_2, List<h9HpShJUYN2N8WTaBf3V> list_0, out h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, out h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1)
	{
		if (object_2 is FamilyInstance familyInstance)
		{
			try
			{
				Transform transform = familyInstance.GetTransform();
				if (transform != null)
				{
					double x = transform.BasisX.X;
					double y = transform.BasisX.Y;
					double num = Math.Sqrt(x * x + y * y);
					if (num > 1E-06)
					{
						h9HpShJUYN2N8WTaBf3V_0 = new h9HpShJUYN2N8WTaBf3V(x / num, y / num);
						h9HpShJUYN2N8WTaBf3V_1 = new h9HpShJUYN2N8WTaBf3V(0.0 - h9HpShJUYN2N8WTaBf3V_0.Y, h9HpShJUYN2N8WTaBf3V_0.X);
						return;
					}
				}
			}
			catch
			{
			}
		}
		RcNeQzIsLAm(list_0, out h9HpShJUYN2N8WTaBf3V_0, out h9HpShJUYN2N8WTaBf3V_1);
	}

	private static void AlNeQtACpHw(Element element_0, List<h9HpShJUYN2N8WTaBf3V> list_0, out h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, out h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1)
	{
		if (element_0.Location is LocationCurve locationCurve && locationCurve.Curve != null)
		{
			XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
			XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
			double num = endPoint2.X - endPoint.X;
			double num2 = endPoint2.Y - endPoint.Y;
			if (Math.Sqrt(num * num + num2 * num2) > 1E-06)
			{
				double num3;
				for (num3 = Math.Atan2(num2, num); num3 <= -1.5707953267948966; num3 += Math.PI)
				{
				}
				while (num3 > 1.5707973267948965)
				{
					num3 -= Math.PI;
				}
				h9HpShJUYN2N8WTaBf3V_0 = new h9HpShJUYN2N8WTaBf3V(Math.Cos(num3), Math.Sin(num3));
				h9HpShJUYN2N8WTaBf3V_1 = new h9HpShJUYN2N8WTaBf3V(0.0 - h9HpShJUYN2N8WTaBf3V_0.Y, h9HpShJUYN2N8WTaBf3V_0.X);
				return;
			}
		}
		RcNeQzIsLAm(list_0, out var h9HpShJUYN2N8WTaBf3V_2, out var _);
		double num4;
		for (num4 = Math.Atan2(h9HpShJUYN2N8WTaBf3V_2.Y, h9HpShJUYN2N8WTaBf3V_2.X); num4 <= -1.5707953267948966; num4 += Math.PI)
		{
		}
		while (num4 > 1.5707973267948965)
		{
			num4 -= Math.PI;
		}
		h9HpShJUYN2N8WTaBf3V_0 = new h9HpShJUYN2N8WTaBf3V(Math.Cos(num4), Math.Sin(num4));
		h9HpShJUYN2N8WTaBf3V_1 = new h9HpShJUYN2N8WTaBf3V(0.0 - h9HpShJUYN2N8WTaBf3V_0.Y, h9HpShJUYN2N8WTaBf3V_0.X);
	}

	private static void RcNeQzIsLAm(List<h9HpShJUYN2N8WTaBf3V> list_0, out h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, out h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1)
	{
		if (list_0 != null && list_0.Count >= 2)
		{
			double num = 0.0;
			h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V2 = new h9HpShJUYN2N8WTaBf3V(1.0, 0.0);
			for (int i = 0; i < list_0.Count; i++)
			{
				h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V3 = list_0[i];
				h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V4 = list_0[(i + 1) % list_0.Count];
				double num2 = h9HpShJUYN2N8WTaBf3V4.X - h9HpShJUYN2N8WTaBf3V3.X;
				double num3 = h9HpShJUYN2N8WTaBf3V4.Y - h9HpShJUYN2N8WTaBf3V3.Y;
				double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
				if (!(num4 <= num))
				{
					num = num4;
					h9HpShJUYN2N8WTaBf3V2 = new h9HpShJUYN2N8WTaBf3V(num2 / num4, num3 / num4);
				}
			}
			if (num > 1.0)
			{
				h9HpShJUYN2N8WTaBf3V_0 = h9HpShJUYN2N8WTaBf3V2;
				h9HpShJUYN2N8WTaBf3V_1 = new h9HpShJUYN2N8WTaBf3V(0.0 - h9HpShJUYN2N8WTaBf3V_0.Y, h9HpShJUYN2N8WTaBf3V_0.X);
				return;
			}
		}
		h9HpShJUYN2N8WTaBf3V_0 = new h9HpShJUYN2N8WTaBf3V(1.0, 0.0);
		h9HpShJUYN2N8WTaBf3V_1 = new h9HpShJUYN2N8WTaBf3V(0.0, 1.0);
	}

	private static void hh7e6VxissV(ref h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, ref h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1)
	{
		double num;
		for (num = Math.Atan2(h9HpShJUYN2N8WTaBf3V_0.Y, h9HpShJUYN2N8WTaBf3V_0.X); num > 0.7853991633974483; num -= Math.PI / 2.0)
		{
		}
		for (; num <= -0.7853971633974483; num += Math.PI / 2.0)
		{
		}
		if (!(Math.Abs(num) >= 1E-05))
		{
			num = 0.0;
		}
		h9HpShJUYN2N8WTaBf3V_0 = new h9HpShJUYN2N8WTaBf3V(Math.Cos(num), Math.Sin(num));
		h9HpShJUYN2N8WTaBf3V_1 = new h9HpShJUYN2N8WTaBf3V(0.0 - h9HpShJUYN2N8WTaBf3V_0.Y, h9HpShJUYN2N8WTaBf3V_0.X);
	}

	private static void Y0Re6nlvgM4(BridgeDocumentContext bridgeDocumentContext_0, List<g20TjyJLn3KCCSoliBEG> list_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_2, double double_1, double double_2, double double_3, List<Dictionary<string, object>> list_1, out string string_2, out double double_4, out double double_5, out double double_6, out double double_7, out double double_8)
	{
		string_2 = "Flat";
		double_4 = Math.Min(300.0, double_3);
		double_5 = 100.0;
		double_6 = Math.Max(300.0, Math.Round(double_1 * 0.6 / 50.0) * 50.0);
		double_7 = Math.Max(300.0, Math.Round(double_2 * 0.6 / 50.0) * 50.0);
		double_8 = Math.Min(300.0, Math.Max(100.0, double_3 * 0.4));
		if (!(double_3 >= 400.0) || ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).b0XJLIp2sF4.Count == 0)
		{
			return;
		}
		aDFDwxJUd45ICEa6Fkbb aDFDwxJUd45ICEa6Fkbb2 = null;
		bool flag = false;
		double num = 0.0;
		for (int i = 0; i < ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).b0XJLIp2sF4.Count; i++)
		{
			g20TjyJLn3KCCSoliBEG g20TjyJLn3KCCSoliBEG2 = ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).b0XJLIp2sF4[i];
			for (int j = 0; j < g20TjyJLn3KCCSoliBEG2.Qh8JLxHCBd4.Count; j++)
			{
				aDFDwxJUd45ICEa6Fkbb aDFDwxJUd45ICEa6Fkbb3 = g20TjyJLn3KCCSoliBEG2.Qh8JLxHCBd4[j];
				double num2 = BridgeDocumentContext.QGVeGvTfyTK(aDFDwxJUd45ICEa6Fkbb3.EchJUpg5AZm - ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).tJoJL2uMAf8);
				double num3 = BridgeDocumentContext.QGVeGvTfyTK(((KyPgSCJLbUWJHeFdy4G2)(object)list_0).KoIJLfLsuv1 - aDFDwxJUd45ICEa6Fkbb3.EchJUpg5AZm);
				if (num2 < 160.0 || !(num3 >= 120.0) || aDFDwxJUd45ICEa6Fkbb3.FPZJLV4pp4h.Count < 3)
				{
					if (!(num3 > 25.0) && aDFDwxJUd45ICEa6Fkbb3.FPZJLV4pp4h.Count >= 3)
					{
						double num4 = aDFDwxJUd45ICEa6Fkbb3.yqtJUzd0VPh * 304.8 * 304.8;
						if (num4 < double_1 * double_2 * 0.8 && num4 > 90000.0)
						{
							aDFDwxJUd45ICEa6Fkbb2 = aDFDwxJUd45ICEa6Fkbb3;
						}
					}
				}
				else
				{
					flag = true;
					num = aDFDwxJUd45ICEa6Fkbb3.EchJUpg5AZm;
				}
			}
		}
		if (flag && aDFDwxJUd45ICEa6Fkbb2 != null)
		{
			List<h9HpShJUYN2N8WTaBf3V> list = new List<h9HpShJUYN2N8WTaBf3V>();
			for (int k = 0; k < aDFDwxJUd45ICEa6Fkbb2.FPZJLV4pp4h.Count; k++)
			{
				bridgeDocumentContext_0.qmmeGQHG1aI(aDFDwxJUd45ICEa6Fkbb2.FPZJLV4pp4h[k], out var double_9, out var double_10);
				list.Add(ywue6TJrovF(new h9HpShJUYN2N8WTaBf3V(double_9, double_10), h9HpShJUYN2N8WTaBf3V_0, h9HpShJUYN2N8WTaBf3V_1, h9HpShJUYN2N8WTaBf3V_2));
			}
			uoOe6ZAYPL0(list, out var double_11, out var double_12, out var double_13, out var double_14);
			double num5 = fN6e61D2EGN(double_12 - double_11, 10.0);
			double num6 = fN6e61D2EGN(double_14 - double_13, 10.0);
			double num7 = fN6e61D2EGN(BridgeDocumentContext.QGVeGvTfyTK(((KyPgSCJLbUWJHeFdy4G2)(object)list_0).KoIJLfLsuv1 - num), 10.0);
			if (num7 >= 100.0 && num7 <= double_3 - 160.0 && num5 >= 300.0 && num5 <= double_1 && num6 >= 300.0 && num6 <= double_2)
			{
				bool flag2 = true;
				for (int l = 0; l < list_1.Count; l++)
				{
					double num8 = Math.Abs(ToDouble(list_1[l]["offsetX"], 0.0));
					double num9 = Math.Abs(ToDouble(list_1[l]["offsetY"], 0.0));
					double num10 = ToDouble(list_1[l]["b"], 300.0);
					double num11 = ToDouble(list_1[l]["h"], 300.0);
					if (!(num8 + num10 * 0.5 <= num5 * 0.5 - 1.0) || !(num9 + num11 * 0.5 <= num6 * 0.5 - 1.0))
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					string_2 = "Stepped";
					double_6 = num5;
					double_7 = num6;
					double_8 = num7;
					return;
				}
			}
		}
		bool flag3 = false;
		double num12 = ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).KoIJLfLsuv1;
		for (int m = 0; m < ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).b0XJLIp2sF4.Count; m++)
		{
			if (((KyPgSCJLbUWJHeFdy4G2)(object)list_0).b0XJLIp2sF4[m].TbeJLMwxVWf)
			{
				flag3 = true;
				if (((KyPgSCJLbUWJHeFdy4G2)(object)list_0).b0XJLIp2sF4[m].K3EJL9c8dZK < num12)
				{
					num12 = ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).b0XJLIp2sF4[m].K3EJL9c8dZK;
				}
			}
		}
		if (flag3)
		{
			double double_15 = fN6e61D2EGN(BridgeDocumentContext.QGVeGvTfyTK(num12 - ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).tJoJL2uMAf8), 10.0);
			double_15 = MeWe6uYNDEl(double_15, 200.0, double_3 - 50.0);
			if (double_15 >= 200.0 && double_15 < double_3 - 30.0)
			{
				string_2 = "Sloped";
				double_4 = double_15;
				double_5 = 100.0;
			}
		}
	}

	private static void zMCe6sUiYEY(List<g20TjyJLn3KCCSoliBEG> list_0, double double_1, double double_2, double double_3, out double double_4, out double double_5, out double double_6, out double double_7)
	{
		double num = MeWe6uYNDEl(fN6e61D2EGN(Math.Max(300.0, double_3), 50.0), 200.0, Math.Min(2000.0, double_1 - 200.0));
		double_4 = num;
		double_5 = MeWe6uYNDEl(fN6e61D2EGN(Math.Max(double_2, 500.0), 10.0), 400.0, 5000.0);
		double_6 = MeWe6uYNDEl(fN6e61D2EGN(Math.Min(350.0, double_5 - 150.0), 10.0), 150.0, double_5 - 100.0);
		double_7 = MeWe6uYNDEl(Math.Min(250.0, double_6), 150.0, double_6);
		for (int i = 0; i < ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).b0XJLIp2sF4.Count; i++)
		{
			g20TjyJLn3KCCSoliBEG g20TjyJLn3KCCSoliBEG2 = ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).b0XJLIp2sF4[i];
			for (int j = 0; j < g20TjyJLn3KCCSoliBEG2.Qh8JLxHCBd4.Count; j++)
			{
				double num2 = BridgeDocumentContext.QGVeGvTfyTK(g20TjyJLn3KCCSoliBEG2.Qh8JLxHCBd4[j].EchJUpg5AZm - ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).tJoJL2uMAf8);
				if (!(num2 < 150.0) && num2 <= double_5 - 100.0)
				{
					double_6 = MeWe6uYNDEl(fN6e61D2EGN(num2, 10.0), 150.0, double_5 - 100.0);
					double_7 = (g20TjyJLn3KCCSoliBEG2.TbeJLMwxVWf ? MeWe6uYNDEl(fN6e61D2EGN(BridgeDocumentContext.QGVeGvTfyTK(g20TjyJLn3KCCSoliBEG2.K3EJL9c8dZK - ((KyPgSCJLbUWJHeFdy4G2)(object)list_0).tJoJL2uMAf8), 10.0), 150.0, double_6) : double_6);
					break;
				}
			}
		}
		if (double_1 < double_4 + 200.0)
		{
			double_4 = MeWe6uYNDEl(double_1 - 200.0, 200.0, 2000.0);
		}
	}

	private static hdBYlQJLA9Fk7F7eTQeK qFQe6H7WNsF(object object_2, List<hdBYlQJLA9Fk7F7eTQeK> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		double num = BridgeDocumentContext.A9CeGB6unEF(150.0);
		double num2 = ((KyPgSCJLbUWJHeFdy4G2)object_2).pjwJL62nFtH - num;
		double num3 = ((KyPgSCJLbUWJHeFdy4G2)object_2).aZnJLrbvRsj + num;
		double num4 = ((KyPgSCJLbUWJHeFdy4G2)object_2).cnwJLXFhIxv - num;
		double num5 = ((KyPgSCJLbUWJHeFdy4G2)object_2).kkGJL0HRQj6 + num;
		for (int i = 0; i < list_0.Count; i++)
		{
			hdBYlQJLA9Fk7F7eTQeK hdBYlQJLA9Fk7F7eTQeK2 = list_0[i];
			if (hdBYlQJLA9Fk7F7eTQeK2.YosJLz9p1q4 <= ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1 + BridgeDocumentContext.A9CeGB6unEF(400.0) && !(hdBYlQJLA9Fk7F7eTQeK2.SwlJCVclWe3 <= ((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1 + BridgeDocumentContext.A9CeGB6unEF(150.0)))
			{
				double num6 = 0.5 * (hdBYlQJLA9Fk7F7eTQeK2.QkrJLYbTqUo + hdBYlQJLA9Fk7F7eTQeK2.pBxJLpUKvkZ);
				double num7 = 0.5 * (hdBYlQJLA9Fk7F7eTQeK2.hcaJLdoe8UA + hdBYlQJLA9Fk7F7eTQeK2.ml1JLtsxgoK);
				if (num6 >= num2 && num6 <= num3 && num7 >= num4 && num7 <= num5)
				{
					return hdBYlQJLA9Fk7F7eTQeK2;
				}
			}
		}
		return null;
	}

	private static void U8Ue6UndlHW(KyPgSCJLbUWJHeFdy4G2 kyPgSCJLbUWJHeFdy4G2_0, List<KyPgSCJLbUWJHeFdy4G2> list_0)
	{
		if (kyPgSCJLbUWJHeFdy4G2_0.X1pJL5b3iPQ.HasValue || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			KyPgSCJLbUWJHeFdy4G2 kyPgSCJLbUWJHeFdy4G = list_0[i];
			if (kyPgSCJLbUWJHeFdy4G.ILlJLB30S69 != kyPgSCJLbUWJHeFdy4G2_0.ILlJLB30S69 && !(Math.Abs(BridgeDocumentContext.QGVeGvTfyTK(kyPgSCJLbUWJHeFdy4G2_0.tJoJL2uMAf8 - kyPgSCJLbUWJHeFdy4G.KoIJLfLsuv1)) > 80.0) && kyPgSCJLbUWJHeFdy4G.pjwJL62nFtH <= kyPgSCJLbUWJHeFdy4G2_0.pjwJL62nFtH + BridgeDocumentContext.A9CeGB6unEF(150.0) && kyPgSCJLbUWJHeFdy4G.aZnJLrbvRsj >= kyPgSCJLbUWJHeFdy4G2_0.aZnJLrbvRsj - BridgeDocumentContext.A9CeGB6unEF(150.0) && kyPgSCJLbUWJHeFdy4G.cnwJLXFhIxv <= kyPgSCJLbUWJHeFdy4G2_0.cnwJLXFhIxv + BridgeDocumentContext.A9CeGB6unEF(150.0) && kyPgSCJLbUWJHeFdy4G.kkGJL0HRQj6 >= kyPgSCJLbUWJHeFdy4G2_0.kkGJL0HRQj6 - BridgeDocumentContext.A9CeGB6unEF(150.0))
			{
				double double_ = BridgeDocumentContext.QGVeGvTfyTK(kyPgSCJLbUWJHeFdy4G.KoIJLfLsuv1 - kyPgSCJLbUWJHeFdy4G.tJoJL2uMAf8);
				double num = BridgeDocumentContext.QGVeGvTfyTK(Math.Max(0.0, kyPgSCJLbUWJHeFdy4G2_0.pjwJL62nFtH - kyPgSCJLbUWJHeFdy4G.pjwJL62nFtH));
				kyPgSCJLbUWJHeFdy4G2_0.SBcJL8gV2DH = kyPgSCJLbUWJHeFdy4G.ILlJLB30S69;
				kyPgSCJLbUWJHeFdy4G2_0.X1pJL5b3iPQ = MeWe6uYNDEl(fN6e61D2EGN(double_, 10.0), 50.0, 250.0);
				kyPgSCJLbUWJHeFdy4G2_0.H04JLuIl0PG = ((!(num <= 5.0) && !(num > 400.0)) ? fN6e61D2EGN(num, 10.0) : 100.0);
				break;
			}
		}
	}

	private static Dictionary<string, object> NYue6LWgsyI(object object_2)
	{
		double val = ((!((KyPgSCJLbUWJHeFdy4G2)object_2).X1pJL5b3iPQ.HasValue) ? 100.0 : ((KyPgSCJLbUWJHeFdy4G2)object_2).X1pJL5b3iPQ.Value);
		double val2 = ((!((KyPgSCJLbUWJHeFdy4G2)object_2).H04JLuIl0PG.HasValue) ? 100.0 : ((KyPgSCJLbUWJHeFdy4G2)object_2).H04JLuIl0PG.Value);
		return new Dictionary<string, object>
		{
			["enabled"] = true,
			["thickness"] = Math.Max(50.0, val),
			["offset"] = Math.Max(0.0, val2),
			["grade"] = "B7.5"
		};
	}

	private static bool q4pe6C1sRRP(object object_2)
	{
		if (!(BridgeDocumentContext.QGVeGvTfyTK(((KyPgSCJLbUWJHeFdy4G2)object_2).KoIJLfLsuv1 - ((KyPgSCJLbUWJHeFdy4G2)object_2).tJoJL2uMAf8) <= 260.0) || ((KyPgSCJLbUWJHeFdy4G2)object_2).sF7JLyJkuum.Count > 0)
		{
			return false;
		}
		string string_ = aLXe68DMUBV(((KyPgSCJLbUWJHeFdy4G2)object_2).FZhJLwaoJqM + " " + ((KyPgSCJLbUWJHeFdy4G2)object_2).rcBJLhhjZtH);
		if (HlZe65Jkgbp(string_, "lot") || HlZe65Jkgbp(string_, "lean") || HlZe65Jkgbp(string_, "b7.5") || HlZe65Jkgbp(string_, "b10"))
		{
			return true;
		}
		return HlZe65Jkgbp(string_, "m100");
	}

	private static bool WlCe6icrvVf(BridgeDocumentContext bridgeDocumentContext_0, Element element_0, ISet<long> iset_0, HashSet<long> hashSet_0, Dictionary<long, List<long>> dictionary_0)
	{
		if (iset_0 == null)
		{
			if (hashSet_0 == null || hashSet_0.Count <= 0)
			{
				return true;
			}
			Level level = bridgeDocumentContext_0.TsSeGrC5QYt(((KyPgSCJLbUWJHeFdy4G2)(object)element_0).i4qJLv1iOQY);
			if (level == null || !hashSet_0.Contains(level.Id.HRlnAakAwKx()))
			{
				return false;
			}
			return true;
		}
		if (!iset_0.Contains(((KyPgSCJLbUWJHeFdy4G2)(object)element_0).ILlJLB30S69))
		{
			if (dictionary_0.TryGetValue(((KyPgSCJLbUWJHeFdy4G2)(object)element_0).ILlJLB30S69, out var value))
			{
				for (int i = 0; i < value.Count; i++)
				{
					if (iset_0.Contains(value[i]))
					{
						return true;
					}
				}
			}
			return false;
		}
		return true;
	}

	private static bool Tmhe6ewYNQH(BridgeDocumentContext bridgeDocumentContext_0, Element element_0, long long_0, ISet<long> iset_0, HashSet<long> hashSet_0)
	{
		if (iset_0 == null)
		{
			if (hashSet_0 == null || hashSet_0.Count <= 0)
			{
				return true;
			}
			Level level = bridgeDocumentContext_0.TsSeGrC5QYt(element_0);
			if (level == null)
			{
				return false;
			}
			return hashSet_0.Contains(level.Id.HRlnAakAwKx());
		}
		return iset_0.Contains(long_0);
	}

	private static List<h9HpShJUYN2N8WTaBf3V> XK8e6lkRxTF(List<h9HpShJUYN2N8WTaBf3V> list_0)
	{
		List<h9HpShJUYN2N8WTaBf3V> result = new List<h9HpShJUYN2N8WTaBf3V>();
		if (list_0 == null || list_0.Count == 0)
		{
			return result;
		}
		List<h9HpShJUYN2N8WTaBf3V> list = new List<h9HpShJUYN2N8WTaBf3V>(list_0);
		list.Sort((h9HpShJUYN2N8WTaBf3V a, h9HpShJUYN2N8WTaBf3V b) =>
		{
			int num4 = a.X.CompareTo(b.X);
			return (num4 != 0) ? num4 : a.Y.CompareTo(b.Y);
		});
		List<h9HpShJUYN2N8WTaBf3V> list2 = new List<h9HpShJUYN2N8WTaBf3V>(list.Count);
		for (int num = 0; num < list.Count; num++)
		{
			if (list2.Count == 0 || p7le6cgvwDO(list2[list2.Count - 1], list[num]) > 1.0)
			{
				list2.Add(list[num]);
			}
		}
		if (list2.Count >= 3)
		{
			List<h9HpShJUYN2N8WTaBf3V> list3 = new List<h9HpShJUYN2N8WTaBf3V>();
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				while (list3.Count >= 2 && cDUe6N13rwJ(list3[list3.Count - 2], list3[list3.Count - 1], list2[num2]) <= 0.001)
				{
					list3.RemoveAt(list3.Count - 1);
				}
				list3.Add(list2[num2]);
			}
			List<h9HpShJUYN2N8WTaBf3V> list4 = new List<h9HpShJUYN2N8WTaBf3V>();
			for (int num3 = list2.Count - 1; num3 >= 0; num3--)
			{
				while (list4.Count >= 2 && cDUe6N13rwJ(list4[list4.Count - 2], list4[list4.Count - 1], list2[num3]) <= 0.001)
				{
					list4.RemoveAt(list4.Count - 1);
				}
				list4.Add(list2[num3]);
			}
			list3.RemoveAt(list3.Count - 1);
			list4.RemoveAt(list4.Count - 1);
			list3.AddRange(list4);
			return list3;
		}
		return list2;
	}

	private static List<h9HpShJUYN2N8WTaBf3V> BCFe6MBPwrK(List<h9HpShJUYN2N8WTaBf3V> list_0)
	{
		List<h9HpShJUYN2N8WTaBf3V> list = new List<h9HpShJUYN2N8WTaBf3V>();
		if (list_0 == null || list_0.Count < 3)
		{
			return list;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			if (list.Count == 0 || p7le6cgvwDO(list[list.Count - 1], list_0[i]) > 5.0)
			{
				list.Add(list_0[i]);
			}
		}
		if (list.Count > 1 && p7le6cgvwDO(list[0], list[list.Count - 1]) <= 5.0)
		{
			list.RemoveAt(list.Count - 1);
		}
		if (list.Count >= 3)
		{
			if (!(hMOe6jVN7UF(list) >= 0.0))
			{
				list.Reverse();
			}
			bool flag = true;
			while (flag && list.Count >= 4)
			{
				flag = false;
				for (int j = 0; j < list.Count; j++)
				{
					h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_ = list[(j - 1 + list.Count) % list.Count];
					h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V2 = list[j];
					h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_2 = list[(j + 1) % list.Count];
					double num = p7le6cgvwDO(h9HpShJUYN2N8WTaBf3V_, h9HpShJUYN2N8WTaBf3V2);
					double num2 = p7le6cgvwDO(h9HpShJUYN2N8WTaBf3V2, h9HpShJUYN2N8WTaBf3V_2);
					double num3 = (h9HpShJUYN2N8WTaBf3V2.X - h9HpShJUYN2N8WTaBf3V_.X) * (h9HpShJUYN2N8WTaBf3V_2.Y - h9HpShJUYN2N8WTaBf3V2.Y) - (h9HpShJUYN2N8WTaBf3V2.Y - h9HpShJUYN2N8WTaBf3V_.Y) * (h9HpShJUYN2N8WTaBf3V_2.X - h9HpShJUYN2N8WTaBf3V2.X);
					if (!(num >= 5.0) || num2 < 5.0 || !(num3 > 0.02 * num * num2))
					{
						list.RemoveAt(j);
						flag = true;
						break;
					}
				}
			}
			return list;
		}
		return list;
	}

	private static bool Fcxe69Y5PXt(List<h9HpShJUYN2N8WTaBf3V> list_0)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return false;
		}
		if (hMOe6jVN7UF(list_0) > 1.0)
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V2 = list_0[i];
				h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V3 = list_0[(i + 1) % list_0.Count];
				h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V4 = list_0[(i + 2) % list_0.Count];
				if (!((h9HpShJUYN2N8WTaBf3V3.X - h9HpShJUYN2N8WTaBf3V2.X) * (h9HpShJUYN2N8WTaBf3V4.Y - h9HpShJUYN2N8WTaBf3V3.Y) - (h9HpShJUYN2N8WTaBf3V3.Y - h9HpShJUYN2N8WTaBf3V2.Y) * (h9HpShJUYN2N8WTaBf3V4.X - h9HpShJUYN2N8WTaBf3V3.X) > 1E-06))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private static double jnye6xO5sik(List<h9HpShJUYN2N8WTaBf3V> list_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0)
	{
		double num = double.MaxValue;
		for (int i = 0; i < list_0.Count; i++)
		{
			h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V2 = list_0[i];
			h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V3 = list_0[(i + 1) % list_0.Count];
			double num2 = h9HpShJUYN2N8WTaBf3V3.X - h9HpShJUYN2N8WTaBf3V2.X;
			double num3 = h9HpShJUYN2N8WTaBf3V3.Y - h9HpShJUYN2N8WTaBf3V2.Y;
			double num4 = Math.Sqrt(num2 * num2 + num3 * num3);
			if (num4 >= 1E-06)
			{
				double num5 = ((h9HpShJUYN2N8WTaBf3V_0.X - h9HpShJUYN2N8WTaBf3V2.X) * (0.0 - num3) + (h9HpShJUYN2N8WTaBf3V_0.Y - h9HpShJUYN2N8WTaBf3V2.Y) * num2) / num4;
				if (num5 < num)
				{
					num = num5;
				}
			}
		}
		return num;
	}

	private static h9HpShJUYN2N8WTaBf3V s1me6mNbJed(List<h9HpShJUYN2N8WTaBf3V> list_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, double double_1)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return h9HpShJUYN2N8WTaBf3V_0;
		}
		if (jnye6xO5sik(list_0, h9HpShJUYN2N8WTaBf3V_0) < double_1)
		{
			double num = 0.0;
			double num2 = 0.0;
			for (int i = 0; i < list_0.Count; i++)
			{
				num += list_0[i].X;
				num2 += list_0[i].Y;
			}
			num /= (double)list_0.Count;
			num2 /= (double)list_0.Count;
			double num3 = 0.0;
			double num4 = 1.0;
			for (int j = 0; j < 24; j++)
			{
				double num5 = 0.5 * (num3 + num4);
				h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1 = new h9HpShJUYN2N8WTaBf3V(h9HpShJUYN2N8WTaBf3V_0.X + (num - h9HpShJUYN2N8WTaBf3V_0.X) * num5, h9HpShJUYN2N8WTaBf3V_0.Y + (num2 - h9HpShJUYN2N8WTaBf3V_0.Y) * num5);
				if (jnye6xO5sik(list_0, h9HpShJUYN2N8WTaBf3V_1) < double_1)
				{
					num3 = num5;
				}
				else
				{
					num4 = num5;
				}
			}
			return new h9HpShJUYN2N8WTaBf3V(h9HpShJUYN2N8WTaBf3V_0.X + (num - h9HpShJUYN2N8WTaBf3V_0.X) * num4, h9HpShJUYN2N8WTaBf3V_0.Y + (num2 - h9HpShJUYN2N8WTaBf3V_0.Y) * num4);
		}
		return h9HpShJUYN2N8WTaBf3V_0;
	}

	private static double hMOe6jVN7UF(List<h9HpShJUYN2N8WTaBf3V> list_0)
	{
		if (list_0 == null || list_0.Count < 3)
		{
			return 0.0;
		}
		double num = 0.0;
		for (int i = 0; i < list_0.Count; i++)
		{
			h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V2 = list_0[i];
			h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V3 = list_0[(i + 1) % list_0.Count];
			num += h9HpShJUYN2N8WTaBf3V2.X * h9HpShJUYN2N8WTaBf3V3.Y - h9HpShJUYN2N8WTaBf3V3.X * h9HpShJUYN2N8WTaBf3V2.Y;
		}
		return 0.5 * num;
	}

	private static double cDUe6N13rwJ(h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_2)
	{
		return (h9HpShJUYN2N8WTaBf3V_1.X - h9HpShJUYN2N8WTaBf3V_0.X) * (h9HpShJUYN2N8WTaBf3V_2.Y - h9HpShJUYN2N8WTaBf3V_0.Y) - (h9HpShJUYN2N8WTaBf3V_1.Y - h9HpShJUYN2N8WTaBf3V_0.Y) * (h9HpShJUYN2N8WTaBf3V_2.X - h9HpShJUYN2N8WTaBf3V_0.X);
	}

	private static double p7le6cgvwDO(h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1)
	{
		double num = h9HpShJUYN2N8WTaBf3V_0.X - h9HpShJUYN2N8WTaBf3V_1.X;
		double num2 = h9HpShJUYN2N8WTaBf3V_0.Y - h9HpShJUYN2N8WTaBf3V_1.Y;
		return Math.Sqrt(num * num + num2 * num2);
	}

	private static h9HpShJUYN2N8WTaBf3V ywue6TJrovF(h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_2, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_3)
	{
		double num = h9HpShJUYN2N8WTaBf3V_0.X - h9HpShJUYN2N8WTaBf3V_1.X;
		double num2 = h9HpShJUYN2N8WTaBf3V_0.Y - h9HpShJUYN2N8WTaBf3V_1.Y;
		return new h9HpShJUYN2N8WTaBf3V(num * h9HpShJUYN2N8WTaBf3V_2.X + num2 * h9HpShJUYN2N8WTaBf3V_2.Y, num * h9HpShJUYN2N8WTaBf3V_3.X + num2 * h9HpShJUYN2N8WTaBf3V_3.Y);
	}

	private static void JHqe63LWo9w(List<h9HpShJUYN2N8WTaBf3V> list_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, out double double_1, out double double_2)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			double_1 = 0.0;
			double_2 = 0.0;
			return;
		}
		double_1 = double.MaxValue;
		double_2 = double.MinValue;
		for (int i = 0; i < list_0.Count; i++)
		{
			double num = list_0[i].X * h9HpShJUYN2N8WTaBf3V_0.X + list_0[i].Y * h9HpShJUYN2N8WTaBf3V_0.Y;
			if (!(num >= double_1))
			{
				double_1 = num;
			}
			if (!(num <= double_2))
			{
				double_2 = num;
			}
		}
	}

	private static void uoOe6ZAYPL0(List<h9HpShJUYN2N8WTaBf3V> list_0, out double double_1, out double double_2, out double double_3, out double double_4)
	{
		double_1 = double.MaxValue;
		double_2 = double.MinValue;
		double_3 = double.MaxValue;
		double_4 = double.MinValue;
		for (int i = 0; i < list_0.Count; i++)
		{
			if (!(list_0[i].X >= double_1))
			{
				double_1 = list_0[i].X;
			}
			if (!(list_0[i].X <= double_2))
			{
				double_2 = list_0[i].X;
			}
			if (!(list_0[i].Y >= double_3))
			{
				double_3 = list_0[i].Y;
			}
			if (!(list_0[i].Y <= double_4))
			{
				double_4 = list_0[i].Y;
			}
		}
	}

	private static void bake6P0MNEf(List<Dictionary<string, object>> list_0, double double_1, double double_2)
	{
		if (list_0 != null)
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				Dictionary<string, object> dictionary = list_0[i];
				double num = MeWe6uYNDEl(Math.Min(ToDouble(dictionary["b"], 300.0), double_1 - 10.0), 150.0, 3000.0);
				double num2 = MeWe6uYNDEl(Math.Min(ToDouble(dictionary["h"], 300.0), double_2 - 10.0), 150.0, 3000.0);
				double num3 = Math.Max(0.0, 0.5 * (double_1 - num) - 1.0);
				double num4 = Math.Max(0.0, 0.5 * (double_2 - num2) - 1.0);
				dictionary["b"] = num;
				dictionary["h"] = num2;
				dictionary["offsetX"] = Math.Round(MeWe6uYNDEl(ToDouble(dictionary["offsetX"], 0.0), 0.0 - num3, num3), 0);
				dictionary["offsetY"] = Math.Round(MeWe6uYNDEl(ToDouble(dictionary["offsetY"], 0.0), 0.0 - num4, num4), 0);
			}
		}
	}

	private static void XOte6R4NeM3(XYZ xyz_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_0, h9HpShJUYN2N8WTaBf3V h9HpShJUYN2N8WTaBf3V_1, out double double_1, out double double_2)
	{
		double x = ((YmtTsIJL1LD9VYGDgw7o)(object)xyz_0).DNNJLooOniX.X;
		double y = ((YmtTsIJL1LD9VYGDgw7o)(object)xyz_0).DNNJLooOniX.Y;
		double num = Math.Sqrt(x * x + y * y);
		if (num >= 1E-06)
		{
			x /= num;
			y /= num;
			double num2 = 0.0 - y;
			double num3 = x;
			double num4 = 0.5 * ((YmtTsIJL1LD9VYGDgw7o)(object)xyz_0).QfMJLEwucbg;
			double num5 = 0.5 * ((YmtTsIJL1LD9VYGDgw7o)(object)xyz_0).zK2JL4NgBZN;
			double num6 = Math.Abs(x * h9HpShJUYN2N8WTaBf3V_0.X + y * h9HpShJUYN2N8WTaBf3V_0.Y) * num4 + Math.Abs(num2 * h9HpShJUYN2N8WTaBf3V_0.X + num3 * h9HpShJUYN2N8WTaBf3V_0.Y) * num5;
			double num7 = Math.Abs(x * h9HpShJUYN2N8WTaBf3V_1.X + y * h9HpShJUYN2N8WTaBf3V_1.Y) * num4 + Math.Abs(num2 * h9HpShJUYN2N8WTaBf3V_1.X + num3 * h9HpShJUYN2N8WTaBf3V_1.Y) * num5;
			double_1 = 2.0 * num6;
			double_2 = 2.0 * num7;
		}
		else
		{
			double_1 = ((YmtTsIJL1LD9VYGDgw7o)(object)xyz_0).QfMJLEwucbg;
			double_2 = ((YmtTsIJL1LD9VYGDgw7o)(object)xyz_0).zK2JL4NgBZN;
		}
	}

	private static bool aY2e6Jcpx7A(double double_1, double double_2, double double_3, double double_4, double double_5, double double_6, double double_7, double double_8)
	{
		for (int i = 0; i <= 8; i++)
		{
			double num = (double)i / 8.0;
			double num2 = double_1 + (double_3 - double_1) * num;
			double num3 = double_2 + (double_4 - double_2) * num;
			if (!(num2 < double_5) && num2 <= double_7 && num3 >= double_6 && num3 <= double_8)
			{
				return true;
			}
		}
		return false;
	}

	private static double VrNe6D6PEoV(List<g20TjyJLn3KCCSoliBEG> list_0, double double_1, double double_2, out bool bool_0)
	{
		bool_0 = false;
		if (list_0 == null || list_0.Count <= 0)
		{
			return Math.Min(double_1, double_2);
		}
		return woye6bwjWbZ(list_0.OrderByDescending((g20TjyJLn3KCCSoliBEG s) => s.QFcJLeIhijG).First(), out bool_0);
	}

	private static double woye6bwjWbZ(object object_2, out bool bool_0)
	{
		bool_0 = ((g20TjyJLn3KCCSoliBEG)object_2).dFwJLl6XfO8;
		if (((g20TjyJLn3KCCSoliBEG)object_2).Qh8JLxHCBd4 != null && ((g20TjyJLn3KCCSoliBEG)object_2).Qh8JLxHCBd4.Count > 0)
		{
			aDFDwxJUd45ICEa6Fkbb aDFDwxJUd45ICEa6Fkbb2 = ((g20TjyJLn3KCCSoliBEG)object_2).Qh8JLxHCBd4.OrderByDescending((aDFDwxJUd45ICEa6Fkbb f) => f.yqtJUzd0VPh).First();
			if (aDFDwxJUd45ICEa6Fkbb2.FPZJLV4pp4h.Count >= 8)
			{
				bool_0 = true;
			}
			if (bool_0 && aDFDwxJUd45ICEa6Fkbb2.yqtJUzd0VPh > 0.0001)
			{
				double num = aDFDwxJUd45ICEa6Fkbb2.yqtJUzd0VPh * 304.8 * 304.8;
				return 2.0 * Math.Sqrt(num / Math.PI);
			}
		}
		return Math.Min(((g20TjyJLn3KCCSoliBEG)object_2).DxMm, ((g20TjyJLn3KCCSoliBEG)object_2).DyMm);
	}

	private static string zWke6v8d4aA(string string_2, bool bool_0, double double_1)
	{
		if (HlZe65Jkgbp(string_2, "phc") || HlZe65Jkgbp(string_2, "spun") || HlZe65Jkgbp(string_2, "ly tam") || HlZe65Jkgbp(string_2, "du ung luc"))
		{
			return "Phc";
		}
		if (HlZe65Jkgbp(string_2, "bored") || HlZe65Jkgbp(string_2, "nhoi") || HlZe65Jkgbp(string_2, "barrette"))
		{
			return "Bored";
		}
		if (HlZe65Jkgbp(string_2, "vuong") || HlZe65Jkgbp(string_2, "square"))
		{
			return "SquarePrecast";
		}
		if (bool_0)
		{
			if (double_1 < 550.0)
			{
				return "Phc";
			}
			return "Bored";
		}
		return "SquarePrecast";
	}

	private static double uOhe6BfXrs0(List<fPdq7rJLmslarAUr9W9i> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return 300.0;
		}
		return (from p in list_0
			group p by Math.Round(p.EdVJLPYXu94 / 10.0) * 10.0 into g
			orderby g.Count() descending
			select g).First().Key;
	}

	private static string tZEe6G6yUwl(List<fPdq7rJLmslarAUr9W9i> list_0, double double_1)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return "SquarePrecast";
		}
		string key = (from p in list_0
			group p by (!string.IsNullOrWhiteSpace(p.hEKJLJIZs8p)) ? p.hEKJLJIZs8p : "SquarePrecast" into g
			orderby g.Count() descending
			select g).First().Key;
		if (!(key == "Bored") || !(double_1 < 500.0))
		{
			return key;
		}
		return "Phc";
	}

	private static void Jlae6hSoWNi(List<fPdq7rJLmslarAUr9W9i> list_0, object object_2)
	{
		if (object_2 == null)
		{
			return;
		}
		for (int i = 0; i < list_0.Count; i++)
		{
			double num = BridgeDocumentContext.QGVeGvTfyTK(Math.Abs(list_0[i].YGuJLcd5RxZ - ((fPdq7rJLmslarAUr9W9i)object_2).YGuJLcd5RxZ));
			double num2 = BridgeDocumentContext.QGVeGvTfyTK(Math.Abs(list_0[i].Uc9JLTifiKQ - ((fPdq7rJLmslarAUr9W9i)object_2).Uc9JLTifiKQ));
			if (!(num >= 80.0) && num2 < 80.0)
			{
				return;
			}
		}
		list_0.Add((fPdq7rJLmslarAUr9W9i)object_2);
	}

	private static string QQHe6wEodTf(double double_1, double double_2, List<object> list_0, double double_3, double double_4, string string_2, double double_5, List<h9HpShJUYN2N8WTaBf3V> list_1, List<Dictionary<string, object>> list_2, Dictionary<string, object> dictionary_0, Dictionary<string, object> dictionary_1, bool bool_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PC|").Append(Math.Round(double_1 / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w)).Append('x')
			.Append(Math.Round(double_2 / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w));
		stringBuilder.Append('|').Append(Math.Round(double_3 / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w)).Append('|')
			.Append(Math.Round(double_4 / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w));
		stringBuilder.Append('|').Append(string_2).Append(Math.Round(double_5 / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w));
		stringBuilder.Append('|').Append((list_0 == null) ? "0" : list_0.Count.ToString((IFormatProvider?)TWAe6qSwt1w));
		stringBuilder.Append('|');
		for (int i = 0; i < list_1.Count; i++)
		{
			stringBuilder.Append(Math.Round(list_1[i].X / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w)).Append(',').Append(Math.Round(list_1[i].Y / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w))
				.Append(';');
		}
		stringBuilder.Append('|');
		B6qe66EEI34(stringBuilder, list_2);
		stringBuilder.Append('|').Append((dictionary_0 == null) ? "" : (Convert.ToString(dictionary_0["x"], (IFormatProvider?)TWAe6qSwt1w) + "+" + Convert.ToString(dictionary_0["y"], (IFormatProvider?)TWAe6qSwt1w)));
		stringBuilder.Append('|').Append((dictionary_1 == null) ? "" : (Convert.ToString(dictionary_1["x"], (IFormatProvider?)TWAe6qSwt1w) + "+" + Convert.ToString(dictionary_1["y"], (IFormatProvider?)TWAe6qSwt1w)));
		stringBuilder.Append('|').Append((!bool_0) ? "L0" : "L1");
		return stringBuilder.ToString();
	}

	private static string O3ke6QMSq7E(double double_1, double double_2, double double_3, double double_4, string string_2, double double_5, double double_6, double double_7, double double_8, List<Dictionary<string, object>> list_0, Dictionary<string, object> dictionary_0, Dictionary<string, object> dictionary_1, bool bool_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ISO|").Append(Math.Round(double_1 / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w)).Append('x')
			.Append(Math.Round(double_2 / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w));
		stringBuilder.Append('|').Append(Math.Round(double_3 / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w)).Append('|')
			.Append(Math.Round(double_4 / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w));
		stringBuilder.Append('|').Append(string_2);
		if (!(string_2 == "Sloped"))
		{
			if (string_2 == "Stepped")
			{
				stringBuilder.Append(':').Append(Math.Round(double_6 / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w)).Append('x')
					.Append(Math.Round(double_7 / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w))
					.Append('x')
					.Append(Math.Round(double_8 / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w));
			}
		}
		else
		{
			stringBuilder.Append(':').Append(Math.Round(double_5 / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w));
		}
		stringBuilder.Append('|');
		B6qe66EEI34(stringBuilder, list_0);
		stringBuilder.Append('|').Append((dictionary_0 == null) ? "" : (Convert.ToString(dictionary_0["x"], (IFormatProvider?)TWAe6qSwt1w) + "+" + Convert.ToString(dictionary_0["y"], (IFormatProvider?)TWAe6qSwt1w)));
		stringBuilder.Append('|').Append((dictionary_1 == null) ? "" : (Convert.ToString(dictionary_1["x"], (IFormatProvider?)TWAe6qSwt1w) + "+" + Convert.ToString(dictionary_1["y"], (IFormatProvider?)TWAe6qSwt1w)));
		stringBuilder.Append('|').Append((!bool_0) ? "L0" : "L1");
		return stringBuilder.ToString();
	}

	private static void B6qe66EEI34(StringBuilder stringBuilder_0, List<Dictionary<string, object>> list_0)
	{
		if (list_0 != null)
		{
			for (int i = 0; i < list_0.Count; i++)
			{
				Dictionary<string, object> dictionary = list_0[i];
				stringBuilder_0.Append(Math.Round(ToDouble(dictionary["b"], 300.0) / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w)).Append('x').Append(Math.Round(ToDouble(dictionary["h"], 300.0) / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w))
					.Append('@')
					.Append(Math.Round(ToDouble(dictionary["offsetX"], 0.0) / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w))
					.Append(',')
					.Append(Math.Round(ToDouble(dictionary["offsetY"], 0.0) / 10.0).ToString((IFormatProvider?)TWAe6qSwt1w))
					.Append(':')
					.Append(ToDouble(dictionary["dowelDia"], 18.0).ToString("0", (IFormatProvider?)TWAe6qSwt1w))
					.Append(';');
			}
		}
	}

	private static bool hIhe6rln9KE(Document document_0, Element element_0, out double double_1, out double double_2)
	{
		double_1 = 0.0;
		double_2 = 0.0;
		Element element_1 = null;
		try
		{
			ElementId typeId = element_0.GetTypeId();
			if (typeId != null && typeId != ElementId.InvalidElementId)
			{
				element_1 = document_0.GetElement(typeId);
			}
		}
		catch
		{
		}
		string[] object_ = new string[5] { "b", "B", "Width", "Chiều rộng", "Be rong" };
		string[] object_2 = new string[6] { "h", "H", "Depth", "Height", "Chiều cao", "Chieu cao" };
		double_1 = Rkje6XaIk2q(element_0, element_1, new BuiltInParameter[2]
		{
			BuiltInParameter.FAMILY_WIDTH_PARAM,
			BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH
		}, object_);
		double_2 = Rkje6XaIk2q(element_0, element_1, new BuiltInParameter[2]
		{
			BuiltInParameter.FAMILY_HEIGHT_PARAM,
			BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT
		}, object_2);
		if (double_1 < 100.0)
		{
			return false;
		}
		return double_2 >= 100.0;
	}

	private static double Rkje6XaIk2q(Element element_0, Element element_1, object object_2, object object_3)
	{
		for (int i = 0; i < ((Array)object_2).Length; i++)
		{
			if (element_0 != null)
			{
				Parameter parameter = element_0.get_Parameter((BuiltInParameter)((long[])object_2)[i]);
				if (parameter != null && parameter.StorageType == StorageType.Double && parameter.AsDouble() > 0.0001)
				{
					return BridgeDocumentContext.QGVeGvTfyTK(parameter.AsDouble());
				}
			}
			if (element_1 != null)
			{
				Parameter parameter2 = element_1.get_Parameter((BuiltInParameter)((long[])object_2)[i]);
				if (parameter2 != null && parameter2.StorageType == StorageType.Double && parameter2.AsDouble() > 0.0001)
				{
					return BridgeDocumentContext.QGVeGvTfyTK(parameter2.AsDouble());
				}
			}
		}
		for (int j = 0; j < ((Array)object_3).Length; j++)
		{
			if (element_0 != null)
			{
				Parameter parameter3 = element_0.LookupParameter((string)((object[])object_3)[j]);
				if (parameter3 != null && parameter3.StorageType == StorageType.Double && parameter3.AsDouble() > 0.0001)
				{
					return BridgeDocumentContext.QGVeGvTfyTK(parameter3.AsDouble());
				}
			}
			if (element_1 != null)
			{
				Parameter parameter4 = element_1.LookupParameter((string)((object[])object_3)[j]);
				if (parameter4 != null && parameter4.StorageType == StorageType.Double && parameter4.AsDouble() > 0.0001)
				{
					return BridgeDocumentContext.QGVeGvTfyTK(parameter4.AsDouble());
				}
			}
		}
		return 0.0;
	}

	private static string Dcoe60lb7ep(Element element_0)
	{
		if (element_0 != null)
		{
			try
			{
				string text = element_0.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
				if (!string.IsNullOrWhiteSpace(text))
				{
					return text.Trim();
				}
				ElementId typeId = element_0.GetTypeId();
				if (typeId != null && typeId != ElementId.InvalidElementId)
				{
					Element element = element_0.Document.GetElement(typeId);
					if (element != null)
					{
						string text2 = element.get_Parameter(BuiltInParameter.WINDOW_TYPE_ID)?.AsString();
						if (!string.IsNullOrWhiteSpace(text2))
						{
							return text2.Trim();
						}
					}
				}
			}
			catch
			{
			}
			return "";
		}
		return "";
	}

	private static string xWZe62PBAov(Document document_0, Element element_0)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (element_0 != null && !string.IsNullOrWhiteSpace(element_0.Name))
		{
			stringBuilder.Append(element_0.Name).Append(' ');
		}
		try
		{
			ElementId elementId = element_0?.GetTypeId();
			if (document_0 != null && elementId != null && elementId != ElementId.InvalidElementId && document_0.GetElement(elementId) is ElementType elementType)
			{
				if (!string.IsNullOrWhiteSpace(elementType.FamilyName))
				{
					stringBuilder.Append(elementType.FamilyName).Append(' ');
				}
				if (!string.IsNullOrWhiteSpace(elementType.Name))
				{
					stringBuilder.Append(elementType.Name);
				}
			}
		}
		catch
		{
		}
		return stringBuilder.ToString();
	}

	private static string wDwe6fUImIa(string string_2, out bool bool_0)
	{
		bool_0 = false;
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			string text = string_2.Trim().Replace(" ", "");
			if (text.Length == 0 || text.Length > 16)
			{
				return null;
			}
			bool_0 = true;
			return text;
		}
		return null;
	}

	private static string vbGe6Icnjvh(string string_2, object object_2)
	{
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			string text = string_2.Trim().ToUpperInvariant();
			int num = text.IndexOfAny(new char[2] { ' ', '(' });
			if (num > 0)
			{
				text = text.Substring(0, num);
			}
			for (int i = 0; i < AFQe6aEBk2u.Length; i++)
			{
				if (string.Equals(AFQe6aEBk2u[i], text, StringComparison.OrdinalIgnoreCase))
				{
					return AFQe6aEBk2u[i];
				}
			}
			switch (text)
			{
			case "M200":
				return "B15";
			case "B22.5":
			case "M300":
				return "B25";
			case "M250":
				return "B20";
			case "M400":
				return "B30";
			case "M350":
				return "B25";
			}
		}
		return (string)object_2;
	}

	private static string v5te6yR7mut(string string_2, object object_2)
	{
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			string text = string_2.Trim().ToUpperInvariant().Replace(" ", "");
			for (int i = 0; i < kwCe6KKlfAo.Length; i++)
			{
				if (string.Equals(kwCe6KKlfAo[i], text, StringComparison.OrdinalIgnoreCase))
				{
					return kwCe6KKlfAo[i];
				}
			}
			if (text.IndexOf("240", StringComparison.OrdinalIgnoreCase) >= 0 || text == "CI" || text == "AI")
			{
				return "CB240-T";
			}
			if (text.IndexOf("500", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				return "CB500-V";
			}
			if (text.IndexOf("400", StringComparison.OrdinalIgnoreCase) >= 0 || text == "CIII" || text == "AIII")
			{
				return "CB400-V";
			}
			if (text.IndexOf("300", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (text.EndsWith("T", StringComparison.OrdinalIgnoreCase))
				{
					return "CB300-T";
				}
				return "CB300-V";
			}
		}
		return (string)object_2;
	}

	private static double xu6e6SVGvQL(double double_1)
	{
		double num = JXYe6gJ0f9E[0];
		double num2 = Math.Abs(double_1 - num);
		for (int i = 1; i < JXYe6gJ0f9E.Length; i++)
		{
			double num3 = Math.Abs(double_1 - JXYe6gJ0f9E[i]);
			if (!(num3 >= num2))
			{
				num2 = num3;
				num = JXYe6gJ0f9E[i];
			}
		}
		return num;
	}

	private static int Gtge6WkCLmD(double double_1)
	{
		if (double_1 > 300.0)
		{
			if (double_1 > 500.0)
			{
				if (double_1 > 750.0)
				{
					return 5;
				}
				return 4;
			}
			return 3;
		}
		return 2;
	}

	private static string aLXe68DMUBV(string string_2)
	{
		if (string.IsNullOrEmpty(string_2))
		{
			return string.Empty;
		}
		string text = string_2.Normalize(NormalizationForm.FormD);
		StringBuilder stringBuilder = new StringBuilder(text.Length);
		foreach (char c in text)
		{
			if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
			{
				if (c == 'đ' || c == 'Đ')
				{
					stringBuilder.Append('d');
				}
				else
				{
					stringBuilder.Append(char.ToLowerInvariant(c));
				}
			}
		}
		return stringBuilder.ToString();
	}

	private static bool HlZe65Jkgbp(string string_2, string string_3)
	{
		if (string.IsNullOrEmpty(string_2) || string.IsNullOrEmpty(string_3))
		{
			return false;
		}
		return string_2.IndexOf(string_3, StringComparison.OrdinalIgnoreCase) >= 0;
	}

	private static double MeWe6uYNDEl(double double_1, double double_2, double double_3)
	{
		return Math.Max(double_2, Math.Min(double_3, double_1));
	}

	private static double fN6e61D2EGN(double double_1, double double_2)
	{
		if (double_2 > 0.0)
		{
			return Math.Round(double_1 / double_2) * double_2;
		}
		return Math.Round(double_1);
	}

	private static string Eeqe67A7LnP(IDictionary<string, object> idictionary_0, string string_2)
	{
		if (idictionary_0 != null)
		{
			if (!idictionary_0.TryGetValue(string_2, out var value) || value == null)
			{
				foreach (KeyValuePair<string, object> item in idictionary_0)
				{
					if (string.Equals(item.Key, string_2, StringComparison.OrdinalIgnoreCase) && item.Value != null)
					{
						return Convert.ToString(item.Value, (IFormatProvider?)TWAe6qSwt1w);
					}
				}
				return null;
			}
			return Convert.ToString(value, (IFormatProvider?)TWAe6qSwt1w);
		}
		return null;
	}

	private static double PL6e6OD1wM9(IDictionary<string, object> idictionary_0, string string_2, double double_1)
	{
		if (idictionary_0 != null)
		{
			if (!idictionary_0.TryGetValue(string_2, out var value) || value == null)
			{
				foreach (KeyValuePair<string, object> item in idictionary_0)
				{
					if (string.Equals(item.Key, string_2, StringComparison.OrdinalIgnoreCase) && item.Value != null)
					{
						return ToDouble(item.Value, double_1);
					}
				}
				return double_1;
			}
			return ToDouble(value, double_1);
		}
		return double_1;
	}

	private static double ToDouble(object v, double def)
	{
		if (v == null)
		{
			return def;
		}
		if (v is double)
		{
			return (double)v;
		}
		if (!(v is float num))
		{
			if (!(v is int num2))
			{
				if (v is long num3)
				{
					return num3;
				}
				if (!double.TryParse(Convert.ToString(v, (IFormatProvider?)TWAe6qSwt1w), NumberStyles.Float, (IFormatProvider?)TWAe6qSwt1w, out var result))
				{
					return def;
				}
				return result;
			}
			return num2;
		}
		return num;
	}

	static FoundationDetailExtractor()
	{
		TWAe6qSwt1w = CultureInfo.InvariantCulture;
		JXYe6gJ0f9E = new double[14]
		{
			6.0, 8.0, 10.0, 12.0, 14.0, 16.0, 18.0, 20.0, 22.0, 25.0,
			28.0, 32.0, 36.0, 40.0
		};
		AFQe6aEBk2u = new string[11]
		{
			"B12.5", "B15", "B20", "B25", "B30", "B35", "B40", "B45", "B50", "B55",
			"B60"
		};
		kwCe6KKlfAo = new string[5] { "CB240-T", "CB300-T", "CB300-V", "CB400-V", "CB500-V" };
	}

	internal static bool QmLGxCQjKmYPMYU9JoZ3()
	{
		return HWDG1wQja2c2PUVLurfE == null;
	}
}

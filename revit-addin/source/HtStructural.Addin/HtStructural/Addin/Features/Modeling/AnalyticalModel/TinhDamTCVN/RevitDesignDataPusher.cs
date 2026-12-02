using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.HTAnalysis.Core;
using HtStructural.Addin.Features.Rebar.Foundation.Main;
using HtStructural.Addin.Models.V2;
using HtStructural.Addin.Features.Rebar.Foundation;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Rebar.Foundation.CoreFoundation;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class RevitDesignDataPusher
{
	public class fgcbYdGbRSuMprIevHQI
	{
		[CompilerGenerated]
		private int Ln4GbJjhk4o;

		[CompilerGenerated]
		private Element Y6iGbD9b62r;

		[CompilerGenerated]
		private double raqGbbdHrLu;

		[CompilerGenerated]
		private double sJmGbvguhfg;

		[CompilerGenerated]
		private double AsxGbByryCX;

		[CompilerGenerated]
		private double WARGbGv4qiy = 300.0;

		[CompilerGenerated]
		private double bdrGbhsvBVV = 300.0;

		[CompilerGenerated]
		private double R2xGbwZWGGn;

		[CompilerGenerated]
		private double duJGbQVGYEp;

		[CompilerGenerated]
		private double PKnGb6PiypV;

		[CompilerGenerated]
		private double EVrGbrjYP9T;

		[CompilerGenerated]
		private XYZ hPsGbXOyoqw;

		[CompilerGenerated]
		private XYZ JIvGb0oMCgX;

		[CompilerGenerated]
		private List<HtBeam> mM4Gb2KIgQi = new List<HtBeam>();

		[CompilerGenerated]
		private List<double> OllGbf46Kkk = new List<double>();

		[CompilerGenerated]
		private bool B97GbIMjsSk;

		[CompilerGenerated]
		private string m6mGbyvZHbA = string.Empty;

		[CompilerGenerated]
		private string Wr3GbSOpTIA = string.Empty;

		[CompilerGenerated]
		private string g0vGbWfrNpt = string.Empty;

		private static object CXo37uIaDsYrMbJtv0GL;

		public int Index
		{
			[CompilerGenerated]
			get
			{
				return Ln4GbJjhk4o;
			}
			[CompilerGenerated]
			set
			{
				Ln4GbJjhk4o = value;
			}
		}

		public Element HostElement
		{
			[CompilerGenerated]
			get
			{
				return Y6iGbD9b62r;
			}
			[CompilerGenerated]
			set
			{
				Y6iGbD9b62r = value;
			}
		}

		public double LengthMm
		{
			[CompilerGenerated]
			get
			{
				return raqGbbdHrLu;
			}
			[CompilerGenerated]
			set
			{
				raqGbbdHrLu = value;
			}
		}

		public double WidthMm
		{
			[CompilerGenerated]
			get
			{
				return sJmGbvguhfg;
			}
			[CompilerGenerated]
			set
			{
				sJmGbvguhfg = value;
			}
		}

		public double HeightMm
		{
			[CompilerGenerated]
			get
			{
				return AsxGbByryCX;
			}
			[CompilerGenerated]
			set
			{
				AsxGbByryCX = value;
			}
		}

		public double LeftSupportWidth
		{
			[CompilerGenerated]
			get
			{
				return WARGbGv4qiy;
			}
			[CompilerGenerated]
			set
			{
				WARGbGv4qiy = value;
			}
		}

		public double RightSupportWidth
		{
			[CompilerGenerated]
			get
			{
				return bdrGbhsvBVV;
			}
			[CompilerGenerated]
			set
			{
				bdrGbhsvBVV = value;
			}
		}

		public double LeftSupportHeight
		{
			[CompilerGenerated]
			get
			{
				return R2xGbwZWGGn;
			}
			[CompilerGenerated]
			set
			{
				R2xGbwZWGGn = value;
			}
		}

		public double RightSupportHeight
		{
			[CompilerGenerated]
			get
			{
				return duJGbQVGYEp;
			}
			[CompilerGenerated]
			set
			{
				duJGbQVGYEp = value;
			}
		}

		public double StationStartM
		{
			[CompilerGenerated]
			get
			{
				return PKnGb6PiypV;
			}
			[CompilerGenerated]
			set
			{
				PKnGb6PiypV = value;
			}
		}

		public double StationEndM
		{
			[CompilerGenerated]
			get
			{
				return EVrGbrjYP9T;
			}
			[CompilerGenerated]
			set
			{
				EVrGbrjYP9T = value;
			}
		}

		public XYZ StartPointFeet
		{
			[CompilerGenerated]
			get
			{
				return hPsGbXOyoqw;
			}
			[CompilerGenerated]
			set
			{
				hPsGbXOyoqw = value;
			}
		}

		public XYZ EndPointFeet
		{
			[CompilerGenerated]
			get
			{
				return JIvGb0oMCgX;
			}
			[CompilerGenerated]
			set
			{
				JIvGb0oMCgX = value;
			}
		}

		public List<HtBeam> FemSegments
		{
			[CompilerGenerated]
			get
			{
				return mM4Gb2KIgQi;
			}
			[CompilerGenerated]
			set
			{
				mM4Gb2KIgQi = value;
			}
		}

		public List<double> InnerDivisions
		{
			[CompilerGenerated]
			get
			{
				return OllGbf46Kkk;
			}
			[CompilerGenerated]
			set
			{
				OllGbf46Kkk = value;
			}
		}

		public bool IsCantilever
		{
			[CompilerGenerated]
			get
			{
				return B97GbIMjsSk;
			}
			[CompilerGenerated]
			set
			{
				B97GbIMjsSk = value;
			}
		}

		public string TopRebarText
		{
			[CompilerGenerated]
			get
			{
				return m6mGbyvZHbA;
			}
			[CompilerGenerated]
			set
			{
				m6mGbyvZHbA = value;
			}
		}

		public string BotRebarText
		{
			[CompilerGenerated]
			get
			{
				return Wr3GbSOpTIA;
			}
			[CompilerGenerated]
			set
			{
				Wr3GbSOpTIA = value;
			}
		}

		public string StirrupText
		{
			[CompilerGenerated]
			get
			{
				return g0vGbWfrNpt;
			}
			[CompilerGenerated]
			set
			{
				g0vGbWfrNpt = value;
			}
		}

		internal static bool B9wsxGIabXE4xIFgThAB()
		{
			return CXo37uIaDsYrMbJtv0GL == null;
		}
	}

	public class tEVBk5Gb89e7Wet6HiBW
	{
		[CompilerGenerated]
		private string gMDGb53IXla = Guid.NewGuid().ToString();

		[CompilerGenerated]
		private string A3DGbuVaNkN = "";

		[CompilerGenerated]
		private int f9lGb1Ujo9l;

		[CompilerGenerated]
		private string lJ8Gb7UWYNe = "";

		[CompilerGenerated]
		private string qaHGbOAoZcA = "X";

		[CompilerGenerated]
		private XYZ igkGbqObiSZ = XYZ.BasisX;

		[CompilerGenerated]
		private XYZ d1DGbgDOjY5 = XYZ.Zero;

		[CompilerGenerated]
		private double SAFGbaAlUgO;

		[CompilerGenerated]
		private List<Element> Mb9GbKRFlmT = new List<Element>();

		[CompilerGenerated]
		private List<fgcbYdGbRSuMprIevHQI> f7rGbEUGCwp = new List<fgcbYdGbRSuMprIevHQI>();

		[CompilerGenerated]
		private List<SecondaryBeamInfo> JUVGb4MU8DI = new List<SecondaryBeamInfo>();

		[CompilerGenerated]
		private List<BeamSupportNode> gLiGbobN6V2 = new List<BeamSupportNode>();

		internal static object k8AoSFIaBmLGdeDYFrAu;

		public string Id
		{
			[CompilerGenerated]
			get
			{
				return gMDGb53IXla;
			}
			[CompilerGenerated]
			set
			{
				gMDGb53IXla = value;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return A3DGbuVaNkN;
			}
			[CompilerGenerated]
			set
			{
				A3DGbuVaNkN = value;
			}
		}

		public int Story
		{
			[CompilerGenerated]
			get
			{
				return f9lGb1Ujo9l;
			}
			[CompilerGenerated]
			set
			{
				f9lGb1Ujo9l = value;
			}
		}

		public string LevelName
		{
			[CompilerGenerated]
			get
			{
				return lJ8Gb7UWYNe;
			}
			[CompilerGenerated]
			set
			{
				lJ8Gb7UWYNe = value;
			}
		}

		public string Dir
		{
			[CompilerGenerated]
			get
			{
				return qaHGbOAoZcA;
			}
			[CompilerGenerated]
			set
			{
				qaHGbOAoZcA = value;
			}
		}

		public XYZ Direction
		{
			[CompilerGenerated]
			get
			{
				return igkGbqObiSZ;
			}
			[CompilerGenerated]
			set
			{
				igkGbqObiSZ = value;
			}
		}

		public XYZ OriginPointFeet
		{
			[CompilerGenerated]
			get
			{
				return d1DGbgDOjY5;
			}
			[CompilerGenerated]
			set
			{
				d1DGbgDOjY5 = value;
			}
		}

		public double TotalLengthFeet
		{
			[CompilerGenerated]
			get
			{
				return SAFGbaAlUgO;
			}
			[CompilerGenerated]
			set
			{
				SAFGbaAlUgO = value;
			}
		}

		public double TotalLengthM => TotalLengthFeet * 0.3048;

		public List<Element> RevitElements
		{
			[CompilerGenerated]
			get
			{
				return Mb9GbKRFlmT;
			}
			[CompilerGenerated]
			set
			{
				Mb9GbKRFlmT = value;
			}
		}

		public List<fgcbYdGbRSuMprIevHQI> Spans
		{
			[CompilerGenerated]
			get
			{
				return f7rGbEUGCwp;
			}
			[CompilerGenerated]
			set
			{
				f7rGbEUGCwp = value;
			}
		}

		public List<SecondaryBeamInfo> SecondaryBeams
		{
			[CompilerGenerated]
			get
			{
				return JUVGb4MU8DI;
			}
			[CompilerGenerated]
			set
			{
				JUVGb4MU8DI = value;
			}
		}

		public List<BeamSupportNode> Nodes
		{
			[CompilerGenerated]
			get
			{
				return gLiGbobN6V2;
			}
			[CompilerGenerated]
			set
			{
				gLiGbobN6V2 = value;
			}
		}

		internal static bool EnCUpvIaGhtR4LX30jwY()
		{
			return k8AoSFIaBmLGdeDYFrAu == null;
		}
	}

	private class reGVNmGbkSeXq0DvQwb2 : IEqualityComparer<Element>
	{
		internal static object GqC2SkIaw5BEbReXPods;

		public bool Equals(Element x, Element y)
		{
			if (x != null && y != null)
			{
				return x.Id.bqynAg4Pog4() == y.Id.bqynAg4Pog4();
			}
			return x == y;
		}

		public int GetHashCode(Element obj)
		{
			return obj?.Id.bqynAg4Pog4() ?? 0;
		}

		internal static bool frjUdTIaQHjZJ7xXmrOm()
		{
			return GqC2SkIaw5BEbReXPods == null;
		}
	}

	private struct i2ZFD8GbAP8OBQaxhob3
	{
		public int Qty;

		public string Diameter;

		public int LayerIndex;
	}

	private static object AcHg8P6YOfTnXAmVGPhn;

	public static bool AsJN7emfK5q(Document document_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int int_0, out string string_0)
	{
		string_0 = string.Empty;
		if (document_0 != null && (yju4XAN5B8vaWQyoLta7_0 != null || int_0 == 3))
		{
			int int_1 = 0;
			int int_2 = 0;
			int int_3 = 0;
			int int_4 = 0;
			List<string> list = new List<string>();
			HTAnalysisViewModel? activeInstance = HTAnalysisViewModel.ActiveInstance;
			bool flag = activeInstance != null && activeInstance.FoundationEngine?.PileCaps?.Count > 0;
			if (int_0 == 3 || ((int_0 == 0) & flag))
			{
				try
				{
					QInN7ln7H54(document_0, out int_4, list);
				}
				catch (Exception ex)
				{
					list.Add("Loi xu ly dong bo dai mong coc: " + ex.Message);
				}
			}
			if (int_0 != 3 || int_4 != 0)
			{
				AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(document_0);
				if (int_0 == 0 || int_0 == 1)
				{
					try
					{
						xtSN7jSSdHL(document_0, yju4XAN5B8vaWQyoLta7_0, analyticalToPhysicalAssociationManager, out int_1, out int_2, list);
					}
					catch (Exception ex2)
					{
						list.Add("Loi xu ly dong bo dam: " + ex2.Message);
					}
				}
				if (int_0 == 0 || int_0 == 2)
				{
					try
					{
						F76N75N0WDk(document_0, yju4XAN5B8vaWQyoLta7_0, analyticalToPhysicalAssociationManager, out int_3, list);
					}
					catch (Exception ex3)
					{
						list.Add("Loi xu ly dong bo cot: " + ex3.Message);
					}
				}
				List<string> list2 = new List<string>();
				if (int_0 == 0 || int_0 == 1)
				{
					list2.Add($"Dam: {int_1} chuoi ({int_2} phan doan dam Revit)");
				}
				if (int_0 == 0 || int_0 == 2)
				{
					list2.Add($"Cot: {int_3} cot Revit");
				}
				if (int_0 == 3 || (int_0 == 0 && int_4 > 0))
				{
					list2.Add($"Dai coc: {int_4} dai mong Revit");
				}
				string text = string.Join(" | ", list2);
				if (list.Count > 0)
				{
					string_0 = "Da day du lieu vao Revit [" + text + "]. Canh bao: " + string.Join("; ", list.Take(3));
				}
				else
				{
					string_0 = "Da day thanh cong du lieu thep vao Revit [" + text + "]. Mo Tool Ve Thep de xem ngay!";
				}
				return true;
			}
			string_0 = ((list.Count <= 0) ? "Khong dong bo duoc dai mong coc nao tu HT-Analysis vao Revit." : string.Join("; ", list));
			return false;
		}
		string_0 = "Tai lieu Revit hoac du lieu FEM khong hop le.";
		return false;
	}

	private static void QInN7ln7H54(Document document_0, out int int_0, List<string> list_0)
	{
		int_0 = 0;
		FoundationWorkspace tJ0Ku2NvcgRpSI7lxVT2 = HTAnalysisViewModel.ActiveInstance?.FoundationEngine;
		if (tJ0Ku2NvcgRpSI7lxVT2 == null || tJ0Ku2NvcgRpSI7lxVT2.PileCaps == null || tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Count == 0)
		{
			list_0.Add("Chua co dai mong coc nao trong HT-Analysis.");
			return;
		}
		if (!tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Any((HtPileCapModel c) => !string.IsNullOrWhiteSpace(c.RebarChosenBotX) || !string.IsNullOrWhiteSpace(c.RebarChosenBotY) || c.AsBotX > 0.01 || c.AsBotY > 0.01) && (tJ0Ku2NvcgRpSI7lxVT2.IsSolved || tJ0Ku2NvcgRpSI7lxVT2.PileCaps.Any((HtPileCapModel c) => !(Math.Abs(c.Mxx) <= 0.01) || Math.Abs(c.Myy) > 0.01)))
		{
			FoundationDesignCalculator.rOPNqQQ7iZj(tJ0Ku2NvcgRpSI7lxVT2);
		}
		FoundationSlabGlobalSettings foundationSlabGlobalSettings = FoundationSlabConfigStorage.p4fijKL2ywl();
		string string_ = ((!string.IsNullOrEmpty(foundationSlabGlobalSettings?.ConfigFolderPath) && Directory.Exists(foundationSlabGlobalSettings.ConfigFolderPath)) ? foundationSlabGlobalSettings.ConfigFolderPath : FoundationSlabConfigStorage.RR8ij4GSjuL());
		List<Element> list = (from e in new FilteredElementCollector(document_0).OfCategory(BuiltInCategory.OST_StructuralFoundation).WhereElementIsNotElementType().ToElements()
			where m2mN7MkkEKy(document_0, e)
			select e).ToList();
		if (list.Count != 0)
		{
			HashSet<long> hashSet = new HashSet<long>();
			{
				foreach (HtPileCapModel pileCap in tJ0Ku2NvcgRpSI7lxVT2.PileCaps)
				{
					try
					{
						Element element = YgdN79ktOho(pileCap, list, hashSet);
						if (element == null)
						{
							continue;
						}
						hashSet.Add(element.Id.HRlnAakAwKx());
						Parameter parameter = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
						object obj;
						if (parameter != null)
						{
							string text = parameter.AsString();
							if (text != null)
							{
								obj = text.Trim();
								if (obj != null)
								{
									goto IL_0142;
								}
							}
							else
							{
								obj = null;
							}
						}
						else
						{
							obj = null;
						}
						obj = "";
						goto IL_0142;
						IL_0142:
						string text2 = (string)obj;
						if (string.IsNullOrEmpty(text2) && !string.IsNullOrWhiteSpace(pileCap.Name))
						{
							text2 = pileCap.Name.Trim();
							if (document_0.IsModifiable)
							{
								Parameter parameter2 = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
								if (parameter2 != null && !parameter2.IsReadOnly)
								{
									parameter2.Set(text2);
								}
							}
						}
						if (string.IsNullOrEmpty(text2))
						{
							text2 = $"ID_{element.Id.HRlnAakAwKx()}";
						}
						(string, double) tuple = CjfN7xGeCln(pileCap.RebarChosenBotX, pileCap.AsBotX, Math.Max(0.3, pileCap.Width), "D14", 150.0);
						string item = tuple.Item1;
						double item2 = tuple.Item2;
						(string, double) tuple2 = CjfN7xGeCln(pileCap.RebarChosenBotY, pileCap.AsBotY, Math.Max(0.3, pileCap.Length), "D14", 150.0);
						string item3 = tuple2.Item1;
						double item4 = tuple2.Item2;
						(string, double) tuple3 = CjfN7xGeCln(pileCap.RebarChosenTopX, pileCap.AsTopX, Math.Max(0.3, pileCap.Width), "D12", 200.0);
						string item5 = tuple3.Item1;
						double item6 = tuple3.Item2;
						(string, double) tuple4 = CjfN7xGeCln(pileCap.RebarChosenTopY, pileCap.AsTopY, Math.Max(0.3, pileCap.Length), "D12", 200.0);
						string item7 = tuple4.Item1;
						double item8 = tuple4.Item2;
						double num = ((pileCap.Thickness <= 0.1) ? 800.0 : (pileCap.Thickness * 1000.0));
						BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
						if (boundingBoxXYZ != null)
						{
							double num2 = (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
							if (num2 >= 150.0 && num2 < 5000.0)
							{
								num = num2;
							}
						}
						FoundationSlabConfigData foundationSlabConfigData = FoundationSlabConfigStorage.E0EijkdGODB(string_, text2) ?? new FoundationSlabConfigData
						{
							Mark = text2,
							CoverTop = 50.0,
							CoverBottom = 70.0,
							CoverSide = 50.0,
							TopLayerName = "Thép lớp trên",
							BottomLayerName = "Thép lớp dưới",
							ReinforceLayerName = "Thép gia cường",
							SideVerticalLayerName = "Thép hông đứng",
							SideHorizontalLayerName = "Thép hông ngang",
							ConstructionLayerName = "Thép cấu tạo"
						};
						foundationSlabConfigData.Mark = text2;
						if (foundationSlabConfigData.TopRebarList == null)
						{
							foundationSlabConfigData.TopRebarList = new List<FoundationRebarSetConfig>();
						}
						if (foundationSlabConfigData.BottomRebarList == null)
						{
							foundationSlabConfigData.BottomRebarList = new List<FoundationRebarSetConfig>();
						}
						if (foundationSlabConfigData.BottomReinforceList == null)
						{
							foundationSlabConfigData.BottomReinforceList = new List<FoundationReinforceConfig>();
						}
						if (foundationSlabConfigData.SideVerticalRebarList == null)
						{
							foundationSlabConfigData.SideVerticalRebarList = new List<FoundationRebarSetConfig>();
						}
						if (foundationSlabConfigData.SideHorizontalRebarList == null)
						{
							foundationSlabConfigData.SideHorizontalRebarList = new List<FoundationRebarSetConfig>();
						}
						if (foundationSlabConfigData.ConstructionRebarList == null)
						{
							foundationSlabConfigData.ConstructionRebarList = new List<FoundationConstructionConfig>();
						}
						if (foundationSlabConfigData.OtherConstructionRebarList == null)
						{
							foundationSlabConfigData.OtherConstructionRebarList = new List<FoundationOtherConstructionConfig>();
						}
						double double_ = Math.Max(100.0, Math.Round(num - Math.Max(35.0, foundationSlabConfigData.CoverTop) - Math.Max(50.0, foundationSlabConfigData.CoverBottom), 0));
						aj8N7ms86Ux(foundationSlabConfigData.BottomRebarList, "X", item, item2, double_);
						aj8N7ms86Ux(foundationSlabConfigData.BottomRebarList, "Y", item3, item4, double_);
						aj8N7ms86Ux(foundationSlabConfigData.TopRebarList, "X", item5, item6, double_);
						aj8N7ms86Ux(foundationSlabConfigData.TopRebarList, "Y", item7, item8, double_);
						FoundationSlabConfigStorage.h8cijog2IMh(foundationSlabConfigData, string_);
						if (document_0.IsModifiable)
						{
							LwdN7ucxxic(element, "HT_Mong_ThepDuoiX", $"{item}a{item2:F0}");
							LwdN7ucxxic(element, "HT_Mong_ThepDuoiY", $"{item3}a{item4:F0}");
							LwdN7ucxxic(element, "HT_Mong_ThepTrenX", $"{item5}a{item6:F0}");
							LwdN7ucxxic(element, "HT_Mong_ThepTrenY", $"{item7}a{item8:F0}");
							LwdN7ucxxic(element, "HT_Mong_AsBotX", $"{pileCap.AsBotX:F2} cm2");
							LwdN7ucxxic(element, "HT_Mong_AsBotY", $"{pileCap.AsBotY:F2} cm2");
						}
						int_0++;
					}
					catch (Exception ex)
					{
						list_0.Add("Dai coc " + pileCap.Name + ": " + ex.Message);
					}
				}
				return;
			}
		}
		list_0.Add("Khong tim thay dai mong Structural Foundation nao trong Revit.");
	}

	private static bool m2mN7MkkEKy(Document document_0, Element element_0)
	{
		if (element_0 != null && element_0.IsValidObject)
		{
			BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox((View)null);
			if (boundingBoxXYZ == null)
			{
				return false;
			}
			double num = (boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X) * 304.8;
			double num2 = (boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y) * 304.8;
			double num3 = (boundingBoxXYZ.Max.Z - boundingBoxXYZ.Min.Z) * 304.8;
			if (num3 >= 150.0)
			{
				string text = (document_0.GetElement(element_0.GetTypeId())?.Name + " " + element_0.Name).ToLowerInvariant();
				bool num4 = text.IndexOf("coc", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("pile", StringComparison.OrdinalIgnoreCase) >= 0;
				bool flag = text.IndexOf("dai", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("cap", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("mong", StringComparison.OrdinalIgnoreCase) >= 0;
				if (!num4 || flag || num3 <= Math.Max(num, num2) * 1.8)
				{
					if (!(num >= 450.0))
					{
						return false;
					}
					return num2 >= 450.0;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static Element YgdN79ktOho(HtPileCapModel htPileCapModel_0, List<Element> list_0, HashSet<long> hashSet_0)
	{
		if (htPileCapModel_0 == null || list_0 == null || list_0.Count == 0)
		{
			return null;
		}
		string qvhGvSLhQdh = (htPileCapModel_0.Name ?? "").Trim();
		if (!string.IsNullOrEmpty(qvhGvSLhQdh))
		{
			Element element = list_0.FirstOrDefault((Element e) => !hashSet_0.Contains(e.Id.HRlnAakAwKx()) && string.Equals(e.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString()?.Trim(), qvhGvSLhQdh, StringComparison.OrdinalIgnoreCase));
			if (element != null)
			{
				return element;
			}
		}
		Element result = null;
		double num = 0.75;
		foreach (Element item in list_0)
		{
			if (hashSet_0.Contains(item.Id.HRlnAakAwKx()))
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				double num2 = (boundingBoxXYZ.Min.X + boundingBoxXYZ.Max.X) * 0.5 * 0.3048;
				double num3 = (boundingBoxXYZ.Min.Y + boundingBoxXYZ.Max.Y) * 0.5 * 0.3048;
				double num4 = Math.Sqrt(Math.Pow(num2 - htPileCapModel_0.Cx, 2.0) + Math.Pow(num3 - htPileCapModel_0.Cy, 2.0));
				if (num4 <= num)
				{
					num = num4;
					result = item;
				}
			}
		}
		return result;
	}

	private static (string, double) CjfN7xGeCln(string string_0, double double_0, double double_1, object object_1, double double_2)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Match match = Regex.Match(string_0.Trim(), "(?:d|D|φ|Φ|ø|Ø|phi)\\s*(\\d+)\\s*(?:@|a|A|/)\\s*(\\d+)");
			if (match.Success && int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && double.TryParse(match.Groups[2].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var result2) && result >= 6 && result2 >= 50.0)
			{
				return ($"D{result}", Math.Round(result2, 0));
			}
		}
		if (double_0 <= 0.01)
		{
			return ((string)object_1, double_2);
		}
		double num = double_0 / Math.Max(0.3, double_1);
		if (num > 5.5)
		{
			if (num > 7.8)
			{
				if (num > 10.5)
				{
					if (num > 14.0)
					{
						if (num > 18.0)
						{
							if (num > 23.0)
							{
								return ("D25", 150.0);
							}
							return ("D22", 150.0);
						}
						return ("D20", 150.0);
					}
					return ("D18", 150.0);
				}
				return ("D16", 150.0);
			}
			return ("D14", 150.0);
		}
		return ("D12", 150.0);
	}

	private static void aj8N7ms86Ux(List<FoundationRebarSetConfig> list_0, string string_0, string string_1, double double_0, double double_1)
	{
		FoundationRebarSetConfig foundationRebarSetConfig = list_0.FirstOrDefault((FoundationRebarSetConfig x) => x != null && string.Equals(x.Direction, string_0, StringComparison.OrdinalIgnoreCase));
		if (foundationRebarSetConfig == null)
		{
			foundationRebarSetConfig = new FoundationRebarSetConfig
			{
				Direction = string_0,
				BendEnabled = true,
				BendLength = double_1,
				IsEnabled = true
			};
			list_0.Add(foundationRebarSetConfig);
		}
		foundationRebarSetConfig.Diameter = string_1;
		foundationRebarSetConfig.Spacing = double_0;
		foundationRebarSetConfig.IsEnabled = true;
		if (foundationRebarSetConfig.BendLength <= 0.0)
		{
			foundationRebarSetConfig.BendEnabled = true;
			foundationRebarSetConfig.BendLength = double_1;
		}
	}

	private static void xtSN7jSSdHL(Document document_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0, out int int_0, out int int_1, List<string> list_0)
	{
		int_0 = 0;
		int_1 = 0;
		List<HtBeam> list = yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam b) => !b.IsNullSection && b.Width > 0.0 && b.Height > 0.0 && b.N1 != null && b.N2 != null).ToList();
		if (list.Count == 0)
		{
			return;
		}
		Dictionary<int, Element> dictionary = new Dictionary<int, Element>();
		HashSet<Element> hashSet = new HashSet<Element>(new reGVNmGbkSeXq0DvQwb2());
		foreach (HtBeam item in list)
		{
			Element element = O7lN77JQTcU(document_0, item.PhysicalId, item.RevitId, analyticalToPhysicalAssociationManager_0);
			if (element != null && element.IsValidObject)
			{
				dictionary[item.Id] = element;
				hashSet.Add(element);
			}
		}
		List<tEVBk5Gb89e7Wet6HiBW> list2 = ((hashSet.Count > 0) ? X45N73giZdB(document_0, hashSet.ToList(), yju4XAN5B8vaWQyoLta7_0) : EMFN7vP2QdW(list, yju4XAN5B8vaWQyoLta7_0));
		if (list2.Count == 0)
		{
			return;
		}
		iVSN7BMVGle(list2, list);
		foreach (tEVBk5Gb89e7Wet6HiBW item2 in list2)
		{
			try
			{
				if (item2.Spans.Count == 0 || item2.RevitElements.Count == 0 || !item2.Spans.Any((fgcbYdGbRSuMprIevHQI s) => s.FemSegments.Count > 0))
				{
					continue;
				}
				BeamDetailingSettingsStorage.BeamConfigData beamConfigData = dDfN7hNRjGf(item2, yju4XAN5B8vaWQyoLta7_0);
				if (beamConfigData != null)
				{
					string text = JsonSerializerHelper.McUnYeWLV6q(beamConfigData);
					o7rN7JR905G(document_0, item2.RevitElements, text, beamConfigData.BeamMark, "TinhDam", "Designed");
					try
					{
						BeamConfigRepository.sHKnzLONQM0(item2.RevitElements, text, beamConfigData.BeamMark, null, "FEM", item2.Name, Convert.ToString(item2.Story));
					}
					catch (Exception ex)
					{
						list_0.Add($"Chuoi dam {item2.Name} ({item2.Story}): khong luu duoc vao CSDL cau hinh dam - {ex.Message}");
					}
					try
					{
						_ = item2.RevitElements[0].UniqueId;
					}
					catch
					{
					}
					int_0++;
					int_1 += item2.RevitElements.Count;
				}
			}
			catch (Exception ex2)
			{
				list_0.Add($"Chuoi dam {item2.Name} ({item2.Story}): {ex2.Message}");
			}
		}
	}

	public static void DtjN7NGbQfJ(Document document_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int? nullable_0 = null)
	{
		if (document_0 == null || yju4XAN5B8vaWQyoLta7_0 == null)
		{
			return;
		}
		try
		{
			List<Grid> list = new FilteredElementCollector(document_0).OfClass(typeof(Grid)).Cast<Grid>().ToList();
			if (list.Count > 0)
			{
				yju4XAN5B8vaWQyoLta7_0.Grids.Clear();
				foreach (Grid item in list)
				{
					if (item.Curve is Line line)
					{
						XYZ endPoint = line.GetEndPoint(0);
						XYZ endPoint2 = line.GetEndPoint(1);
						double num = endPoint.X * 0.3048;
						double num2 = endPoint.Y * 0.3048;
						double num3 = endPoint2.X * 0.3048;
						double num4 = endPoint2.Y * 0.3048;
						yju4XAN5B8vaWQyoLta7_0.Grids.Add(new HtGridLine
						{
							Id = item.Id.bqynAg4Pog4(),
							Name = item.Name,
							X1 = num,
							Y1 = num2,
							X2 = num3,
							Y2 = num4,
							Direction = ((Math.Abs(num3 - num) < Math.Abs(num4 - num2)) ? "Y" : "X")
						});
					}
				}
			}
			double value = 0.0;
			try
			{
				BasePoint projectBasePoint = BasePoint.GetProjectBasePoint(document_0);
				if (projectBasePoint != null)
				{
					value = projectBasePoint.Position.Z;
				}
			}
			catch
			{
			}
			List<Level> list2 = (from Level l in new FilteredElementCollector(document_0).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList();
			if (!(Math.Abs(value) >= 1E-06) && list2.Count > 0)
			{
				value = list2[0].ProjectElevation - list2[0].Elevation;
			}
			if (list2.Count > 0 && (yju4XAN5B8vaWQyoLta7_0.Levels == null || yju4XAN5B8vaWQyoLta7_0.Levels.Count == 0 || yju4XAN5B8vaWQyoLta7_0.IsBenchmarkModel))
			{
				yju4XAN5B8vaWQyoLta7_0.Levels.Clear();
				for (int num5 = 0; num5 < list2.Count; num5++)
				{
					Level level = list2[num5];
					yju4XAN5B8vaWQyoLta7_0.Levels.Add(new HtLevel
					{
						Id = num5,
						RevitId = level.Id.bqynAg4Pog4(),
						Name = level.Name,
						Elevation = level.Elevation * 0.3048,
						DisplayElevation = level.Elevation * 0.3048,
						StoryIndex = num5
					});
				}
			}
			List<FamilyInstance> list3 = new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralColumns).Cast<FamilyInstance>()
				.ToList();
			List<HtPhysicalColumnDto> list4 = new List<HtPhysicalColumnDto>();
			using (List<FamilyInstance>.Enumerator enumerator2 = list3.GetEnumerator())
			{
				FamilyInstance current2;
				string mark;
				string sectionName;
				XYZ xYZ;
				double num6;
				double num7;
				double rotationDeg;
				int gycGvqZp12G;
				int lCxGvOSZjLS;
				double num8;
				double num9;
				string text;
				for (; enumerator2.MoveNext(); list4.Add(new HtPhysicalColumnDto
				{
					Id = current2.Id.bqynAg4Pog4(),
					Mark = mark,
					SectionName = sectionName,
					X = xYZ.X * 0.3048,
					Y = xYZ.Y * 0.3048,
					Width = ((num6 <= 0.0) ? 0.22 : num6),
					Height = ((num7 <= 0.0) ? 0.22 : num7),
					RotationDeg = rotationDeg,
					Story = gycGvqZp12G,
					TopStory = lCxGvOSZjLS,
					ZMin = num8,
					ZMax = num9,
					LevelName = text
				}))
				{
					current2 = enumerator2.Current;
					xYZ = XYZ.Zero;
					if (!(current2.Location is LocationPoint locationPoint))
					{
						if (current2.Location is LocationCurve locationCurve)
						{
							xYZ = (locationCurve.Curve.GetEndPoint(0) + locationCurve.Curve.GetEndPoint(1)) * 0.5;
						}
					}
					else
					{
						xYZ = locationPoint.Point;
					}
					num6 = 0.22;
					num7 = 0.22;
					try
					{
						if (current2.Symbol != null)
						{
							num6 = OkmN72imuNw(current2.Symbol, "b", "Width", "B", "b cột") / 1000.0;
							num7 = OkmN72imuNw(current2.Symbol, "h", "Height", "H", "h cột") / 1000.0;
							if (!(num6 > 0.0))
							{
								num6 = KVMN7fspI7C(current2.Symbol, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH) / 1000.0;
							}
							if (num7 <= 0.0)
							{
								num7 = KVMN7fspI7C(current2.Symbol, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT) / 1000.0;
							}
						}
					}
					catch
					{
					}
					rotationDeg = 0.0;
					if (current2.Location is LocationPoint locationPoint2)
					{
						rotationDeg = locationPoint2.Rotation * 180.0 / Math.PI;
					}
					Parameter parameter = ((Element)current2).get_Parameter(BuiltInParameter.DOOR_NUMBER);
					object obj3;
					if (parameter != null)
					{
						obj3 = parameter.AsString();
						if (obj3 != null)
						{
							goto IL_027d;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = current2.Name;
					goto IL_027d;
					IL_0297:
					object obj4;
					sectionName = (string)obj4;
					BoundingBoxXYZ boundingBoxXYZ = ((Element)current2).get_BoundingBox((View)null);
					num8 = (boundingBoxXYZ?.Min.Z ?? xYZ.Z) * 0.3048;
					num9 = (boundingBoxXYZ?.Max.Z ?? xYZ.Z) * 0.3048;
					gycGvqZp12G = UHPN7Odq2KK(num8);
					lCxGvOSZjLS = UHPN7Odq2KK(num9);
					text = "";
					try
					{
						ElementId uOTGvKdvCO6 = ((Element)current2).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM)?.AsElementId();
						ElementId AykGvEOU1I5 = ((Element)current2).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM)?.AsElementId();
						if (uOTGvKdvCO6 != null && uOTGvKdvCO6 != ElementId.InvalidElementId)
						{
							HtLevel htLevel = yju4XAN5B8vaWQyoLta7_0.Levels?.FirstOrDefault((HtLevel l) => l.RevitId == uOTGvKdvCO6.bqynAg4Pog4());
							if (htLevel != null)
							{
								gycGvqZp12G = htLevel.StoryIndex;
							}
						}
						if (AykGvEOU1I5 != null && AykGvEOU1I5 != ElementId.InvalidElementId)
						{
							HtLevel htLevel2 = yju4XAN5B8vaWQyoLta7_0.Levels?.FirstOrDefault((HtLevel l) => l.RevitId == AykGvEOU1I5.bqynAg4Pog4());
							if (htLevel2 != null)
							{
								lCxGvOSZjLS = htLevel2.StoryIndex;
								text = htLevel2.Name;
							}
						}
					}
					catch
					{
					}
					if (!string.IsNullOrEmpty(text))
					{
						continue;
					}
					List<HtLevel> levels = yju4XAN5B8vaWQyoLta7_0.Levels;
					object obj6;
					if (levels != null)
					{
						HtLevel? htLevel3 = levels.FirstOrDefault((HtLevel l) => l.StoryIndex == lCxGvOSZjLS || l.StoryIndex == gycGvqZp12G);
						if (htLevel3 != null)
						{
							obj6 = htLevel3.Name;
							if (obj6 != null)
							{
								goto IL_05cf;
							}
						}
						else
						{
							obj6 = null;
						}
					}
					else
					{
						obj6 = null;
					}
					obj6 = "";
					goto IL_05cf;
					IL_027d:
					mark = (string)obj3;
					FamilySymbol symbol = current2.Symbol;
					if (symbol != null)
					{
						obj4 = symbol.Name;
						if (obj4 != null)
						{
							goto IL_0297;
						}
					}
					else
					{
						obj4 = null;
					}
					obj4 = "";
					goto IL_0297;
					IL_05cf:
					text = (string)obj6;
				}
			}
			yju4XAN5B8vaWQyoLta7_0.PhysicalColumns.Clear();
			yju4XAN5B8vaWQyoLta7_0.PhysicalColumns.AddRange(list4);
			List<FamilyInstance> list5 = (from FamilyInstance fi in new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming)
				where fi.Location is LocationCurve
				select fi).ToList();
			List<HtPhysicalBeamDto> list6 = new List<HtPhysicalBeamDto>();
			foreach (FamilyInstance item2 in list5)
			{
				if (!(item2.Location is LocationCurve { Curve: Line curve }))
				{
					continue;
				}
				XYZ endPoint3 = curve.GetEndPoint(0);
				XYZ endPoint4 = curve.GetEndPoint(1);
				double num10 = eBwN7rewNPM(item2) / 1000.0;
				double num11 = ehWN7Xgx4Ty(item2) / 1000.0;
				Parameter parameter2 = ((Element)item2).get_Parameter(BuiltInParameter.DOOR_NUMBER);
				object obj7;
				if (parameter2 != null)
				{
					obj7 = parameter2.AsString();
					if (obj7 != null)
					{
						goto IL_0719;
					}
				}
				else
				{
					obj7 = null;
				}
				obj7 = item2.Name;
				goto IL_0719;
				IL_0733:
				object obj8;
				string sectionName2 = (string)obj8;
				double num12 = endPoint3.Z * 0.3048;
				double num13 = endPoint4.Z * 0.3048;
				double double_ = Math.Max(num12, num13);
				int WmwGvoPBBd8 = UHPN7Odq2KK(double_);
				string text2 = "";
				try
				{
					ElementId At7GvAE61u6 = ((Element)item2).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM)?.AsElementId();
					if (At7GvAE61u6 == null || At7GvAE61u6 == ElementId.InvalidElementId)
					{
						At7GvAE61u6 = item2.LevelId;
					}
					if (At7GvAE61u6 != null && At7GvAE61u6 != ElementId.InvalidElementId)
					{
						HtLevel htLevel4 = yju4XAN5B8vaWQyoLta7_0.Levels?.FirstOrDefault((HtLevel l) => l.RevitId == At7GvAE61u6.bqynAg4Pog4());
						if (htLevel4 == null)
						{
							Element element = document_0.GetElement(At7GvAE61u6);
							Level mZZGvYkoVV0 = element as Level;
							if (mZZGvYkoVV0 != null)
							{
								text2 = mZZGvYkoVV0.Name;
								HtLevel htLevel5 = yju4XAN5B8vaWQyoLta7_0.Levels?.FirstOrDefault((HtLevel l) => string.Equals(l.Name, mZZGvYkoVV0.Name, StringComparison.OrdinalIgnoreCase));
								if (htLevel5 != null)
								{
									WmwGvoPBBd8 = htLevel5.StoryIndex;
								}
							}
						}
						else
						{
							WmwGvoPBBd8 = htLevel4.StoryIndex;
							text2 = htLevel4.Name;
						}
					}
				}
				catch
				{
				}
				if (!string.IsNullOrEmpty(text2))
				{
					goto IL_08c9;
				}
				List<HtLevel> levels2 = yju4XAN5B8vaWQyoLta7_0.Levels;
				object obj10;
				if (levels2 != null)
				{
					HtLevel? htLevel6 = levels2.FirstOrDefault((HtLevel l) => l.StoryIndex == WmwGvoPBBd8);
					if (htLevel6 != null)
					{
						obj10 = htLevel6.Name;
						if (obj10 != null)
						{
							goto IL_0a81;
						}
					}
					else
					{
						obj10 = null;
					}
				}
				else
				{
					obj10 = null;
				}
				obj10 = "";
				goto IL_0a81;
				IL_08c9:
				RimN70tYMGc(item2, curve, num10, out var xyz_, out var xyz_2, out var double_2);
				string mark2;
				list6.Add(new HtPhysicalBeamDto
				{
					Id = item2.Id.bqynAg4Pog4(),
					Mark = mark2,
					SectionName = sectionName2,
					X1 = xyz_.X * 0.3048,
					Y1 = xyz_.Y * 0.3048,
					Z1 = num12,
					X2 = xyz_2.X * 0.3048,
					Y2 = xyz_2.Y * 0.3048,
					Z2 = num13,
					LocX1 = endPoint3.X * 0.3048,
					LocY1 = endPoint3.Y * 0.3048,
					LocX2 = endPoint4.X * 0.3048,
					LocY2 = endPoint4.Y * 0.3048,
					YOffset = double_2 * 0.3048,
					Width = ((num10 <= 0.0) ? 0.22 : num10),
					Height = ((num11 <= 0.0) ? 0.4 : num11),
					Story = WmwGvoPBBd8,
					LevelName = text2
				});
				continue;
				IL_0719:
				mark2 = (string)obj7;
				FamilySymbol symbol2 = item2.Symbol;
				if (symbol2 != null)
				{
					obj8 = symbol2.Name;
					if (obj8 != null)
					{
						goto IL_0733;
					}
				}
				else
				{
					obj8 = null;
				}
				obj8 = "";
				goto IL_0733;
				IL_0a81:
				text2 = (string)obj10;
				goto IL_08c9;
			}
			yju4XAN5B8vaWQyoLta7_0.PhysicalBeams.Clear();
			yju4XAN5B8vaWQyoLta7_0.PhysicalBeams.AddRange(list6);
			if ((!yju4XAN5B8vaWQyoLta7_0.IsBenchmarkModel && yju4XAN5B8vaWQyoLta7_0.Columns.Count != 0) || list4.Count <= 0)
			{
				return;
			}
			yju4XAN5B8vaWQyoLta7_0.IsBenchmarkModel = false;
			yju4XAN5B8vaWQyoLta7_0.Columns.Clear();
			int num14 = 1;
			foreach (HtPhysicalColumnDto item3 in list4)
			{
				yju4XAN5B8vaWQyoLta7_0.Columns.Add(new HtColumn
				{
					Id = item3.Id,
					RevitId = item3.Id,
					PhysicalId = item3.Id,
					Name = (string.IsNullOrEmpty(item3.Mark) ? $"C{num14++}" : item3.Mark),
					Story = item3.TopStory,
					Width = item3.Width,
					Height = item3.Height,
					RotationDeg = item3.RotationDeg,
					NBot = new HtNode(0, item3.X, item3.Y, item3.ZMin, item3.Story, 0.0, 0.0),
					NTop = new HtNode(0, item3.X, item3.Y, item3.ZMax, item3.TopStory, 0.0, 0.0)
				});
			}
		}
		catch
		{
		}
		int UHPN7Odq2KK(double num15)
		{
			if (yju4XAN5B8vaWQyoLta7_0.Levels == null || yju4XAN5B8vaWQyoLta7_0.Levels.Count == 0)
			{
				return 0;
			}
			return yju4XAN5B8vaWQyoLta7_0.Levels.OrderBy((HtLevel l) => Math.Abs(l.Elevation - num15)).First().StoryIndex;
		}
	}

	public static List<tEVBk5Gb89e7Wet6HiBW> pSIN7cNkHFE(Document document_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, int? nullable_0 = null, IEnumerable<Element> ienumerable_0 = null)
	{
		if (document_0 == null || yju4XAN5B8vaWQyoLta7_0 == null)
		{
			return new List<tEVBk5Gb89e7Wet6HiBW>();
		}
		DtjN7NGbQfJ(document_0, yju4XAN5B8vaWQyoLta7_0, nullable_0);
		List<HtBeam> list = yju4XAN5B8vaWQyoLta7_0.Beams.Where((HtBeam b) => !b.IsNullSection && b.Width > 0.0 && b.Height > 0.0 && b.N1 != null && b.N2 != null).ToList();
		if (nullable_0.HasValue)
		{
			list = list.Where((HtBeam b) => b.Story == nullable_0.Value).ToList();
		}
		AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager = AnalyticalToPhysicalAssociationManager.GetAnalyticalToPhysicalAssociationManager(document_0);
		HashSet<Element> hashSet = new HashSet<Element>(new reGVNmGbkSeXq0DvQwb2());
		if (ienumerable_0 != null)
		{
			foreach (Element item in ienumerable_0)
			{
				if (item is FamilyInstance { Location: LocationCurve location } familyInstance && location.Curve is Line)
				{
					hashSet.Add(familyInstance);
				}
			}
		}
		foreach (HtBeam item2 in list)
		{
			try
			{
				Element element = O7lN77JQTcU(document_0, item2.PhysicalId, item2.RevitId, analyticalToPhysicalAssociationManager);
				if (element != null && element.IsValidObject)
				{
					hashSet.Add(element);
				}
			}
			catch
			{
			}
		}
		if (hashSet.Count == 0 || ienumerable_0 == null)
		{
			try
			{
				List<FamilyInstance> list2 = (from FamilyInstance fi in new FilteredElementCollector(document_0).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming)
					where fi.Location is LocationCurve
					select fi).ToList();
				if (!nullable_0.HasValue || yju4XAN5B8vaWQyoLta7_0.Levels == null || nullable_0.Value < 0 || nullable_0.Value >= yju4XAN5B8vaWQyoLta7_0.Levels.Count)
				{
					foreach (FamilyInstance item3 in list2)
					{
						hashSet.Add(item3);
					}
				}
				else
				{
					HtLevel htLevel = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == nullable_0.Value);
					if (htLevel != null)
					{
						double num = 0.0;
						try
						{
							BasePoint projectBasePoint = BasePoint.GetProjectBasePoint(document_0);
							if (projectBasePoint != null)
							{
								num = projectBasePoint.Position.Z;
							}
						}
						catch
						{
						}
						if (!(Math.Abs(num) >= 1E-06))
						{
							Level level = new FilteredElementCollector(document_0).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault();
							if (level != null)
							{
								num = level.ProjectElevation - level.Elevation;
							}
						}
						double elevation = htLevel.Elevation;
						foreach (FamilyInstance item4 in list2)
						{
							if (!(item4.Location is LocationCurve { Curve: Line curve }))
							{
								continue;
							}
							ElementId elementId = ((Element)item4).get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM)?.AsElementId();
							if (elementId == null || elementId == ElementId.InvalidElementId)
							{
								elementId = item4.LevelId;
							}
							if (elementId != null && elementId != ElementId.InvalidElementId)
							{
								long T1pGvspSqKd = elementId.bqynAg4Pog4();
								if (htLevel.RevitId > 0 && T1pGvspSqKd == htLevel.RevitId)
								{
									hashSet.Add(item4);
									continue;
								}
								HtLevel htLevel2 = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.RevitId == T1pGvspSqKd);
								if (htLevel2 != null)
								{
									if (htLevel2.StoryIndex == htLevel.StoryIndex)
									{
										hashSet.Add(item4);
									}
									continue;
								}
								Element element2 = document_0.GetElement(elementId);
								Level JaBGvHspboj = element2 as Level;
								if (JaBGvHspboj != null)
								{
									if (string.Equals(JaBGvHspboj.Name, htLevel.Name, StringComparison.OrdinalIgnoreCase))
									{
										hashSet.Add(item4);
										continue;
									}
									HtLevel htLevel3 = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => string.Equals(l.Name, JaBGvHspboj.Name, StringComparison.OrdinalIgnoreCase));
									if (htLevel3 != null)
									{
										if (htLevel3.StoryIndex == htLevel.StoryIndex)
										{
											hashSet.Add(item4);
										}
										continue;
									}
								}
							}
							double fqYGbtly3VS = curve.GetEndPoint(0).Z * 0.3048;
							double rbWGbzc2PAr = (curve.GetEndPoint(0).Z - num) * 0.3048;
							HtLevel htLevel4 = yju4XAN5B8vaWQyoLta7_0.Levels.OrderBy((HtLevel l) => Math.Min(Math.Abs(l.Elevation - fqYGbtly3VS), Math.Abs(l.Elevation - rbWGbzc2PAr))).FirstOrDefault();
							if (htLevel4 != null && htLevel4.StoryIndex == htLevel.StoryIndex && Math.Min(Math.Abs(fqYGbtly3VS - elevation), Math.Abs(rbWGbzc2PAr - elevation)) <= 0.8)
							{
								hashSet.Add(item4);
							}
						}
					}
				}
			}
			catch
			{
			}
		}
		List<tEVBk5Gb89e7Wet6HiBW> list3 = ((hashSet.Count > 0) ? X45N73giZdB(document_0, hashSet.ToList(), yju4XAN5B8vaWQyoLta7_0) : EMFN7vP2QdW(list, yju4XAN5B8vaWQyoLta7_0));
		if (list3.Count > 0)
		{
			iVSN7BMVGle(list3, list);
		}
		return list3;
	}

	private static string ia3N7Tkp2Rl(List<string> list_0, object object_1)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return (string)object_1;
		}
		if (list_0.Count != 1)
		{
			string text = list_0[0];
			int num = text.LastIndexOf('.');
			if (num > 0)
			{
				string TL1GvL0b7K7 = text.Substring(0, num);
				if (list_0.All((string m) => m.StartsWith(TL1GvL0b7K7 + ".")))
				{
					return TL1GvL0b7K7;
				}
			}
			int num2 = text.LastIndexOf('-');
			if (num2 > 2)
			{
				string w8qGviZkmb0 = text.Substring(0, num2);
				if (list_0.All((string m) => m.StartsWith(w8qGviZkmb0 + "-")))
				{
					return w8qGviZkmb0;
				}
			}
			string text2 = text;
			for (int num3 = 1; num3 < list_0.Count; num3++)
			{
				int num4;
				for (num4 = 0; num4 < text2.Length && num4 < list_0[num3].Length && text2[num4] == list_0[num3][num4]; num4++)
				{
				}
				text2 = text2.Substring(0, num4);
				if (text2.Length == 0)
				{
					break;
				}
			}
			text2 = text2.TrimEnd('.', '-', '_');
			if (text2.Length < 2)
			{
				return string.Join(", ", list_0);
			}
			return text2;
		}
		return list_0[0];
	}

	private static List<tEVBk5Gb89e7Wet6HiBW> X45N73giZdB(Document document_0, List<Element> list_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		List<tEVBk5Gb89e7Wet6HiBW> list = new List<tEVBk5Gb89e7Wet6HiBW>();
		HashSet<int> hashSet = new HashSet<int>();
		List<(Element, Line, double, double, string)> list2 = new List<(Element, Line, double, double, string)>();
		foreach (Element item8 in list_0)
		{
			if (!(item8 is FamilyInstance { Location: LocationCurve { Curve: Line curve } } familyInstance))
			{
				continue;
			}
			double item = eBwN7rewNPM(familyInstance);
			double item2 = ehWN7Xgx4Ty(familyInstance);
			Parameter parameter = ((Element)familyInstance).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			object obj;
			if (parameter != null)
			{
				obj = parameter.AsString();
				if (obj != null)
				{
					goto IL_0083;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_0083;
			IL_0083:
			string item3 = (string)obj;
			list2.Add((item8, curve, item, item2, item3));
		}
		for (int i = 0; i < list2.Count; i++)
		{
			(Element, Line, double, double, string) item4 = list2[i];
			int item5 = item4.Item1.Id.bqynAg4Pog4();
			if (hashSet.Contains(item5))
			{
				continue;
			}
			List<(Element, Line, double, double, string)> list3 = new List<(Element, Line, double, double, string)> { item4 };
			hashSet.Add(item5);
			XYZ ftrGvMB3sFs = item4.Item2.Direction;
			if (!(ftrGvMB3sFs.X >= -0.001) || (Math.Abs(ftrGvMB3sFs.X) < 0.001 && ftrGvMB3sFs.Y < -0.001))
			{
				ftrGvMB3sFs = -ftrGvMB3sFs;
			}
			bool flag = true;
			while (flag)
			{
				flag = false;
				for (int j = 0; j < list2.Count; j++)
				{
					(Element, Line, double, double, string) item6 = list2[j];
					int item7 = item6.Item1.Id.bqynAg4Pog4();
					if (hashSet.Contains(item7) || Math.Abs(item6.Item2.Direction.DotProduct(ftrGvMB3sFs)) < 0.95 || Math.Abs(item6.Item2.GetEndPoint(0).Z - item4.Item2.GetEndPoint(0).Z) * 304.8 > 100.0)
					{
						continue;
					}
					XYZ xYZ = item6.Item2.GetEndPoint(0) - item4.Item2.GetEndPoint(0);
					XYZ xYZ2 = new XYZ(xYZ.X, xYZ.Y, 0.0);
					XYZ xYZ3 = new XYZ(ftrGvMB3sFs.X, ftrGvMB3sFs.Y, 0.0).Normalize();
					double num = xYZ2.DotProduct(xYZ3);
					if ((xYZ2 - xYZ3 * num).GetLength() * 304.8 > 60.0)
					{
						continue;
					}
					bool flag2 = false;
					foreach (var item9 in list3)
					{
						double num2 = item6.Item2.GetEndPoint(0).DistanceTo(item9.Item2.GetEndPoint(0)) * 304.8;
						double num3 = item6.Item2.GetEndPoint(0).DistanceTo(item9.Item2.GetEndPoint(1)) * 304.8;
						double num4 = item6.Item2.GetEndPoint(1).DistanceTo(item9.Item2.GetEndPoint(0)) * 304.8;
						double num5 = item6.Item2.GetEndPoint(1).DistanceTo(item9.Item2.GetEndPoint(1)) * 304.8;
						if (!(num2 >= 2500.0) || num3 < 2500.0 || num4 < 2500.0 || num5 < 2500.0)
						{
							flag2 = true;
							break;
						}
					}
					if (flag2)
					{
						list3.Add(item6);
						hashSet.Add(item7);
						flag = true;
					}
				}
			}
			XYZ nYVGvlegmGx = list3[0].Item2.GetEndPoint(0);
			list3 = list3.OrderBy(((Element Elem, Line Line, double WidthMm, double HeightMm, string Mark) b) =>
			{
				double val = (b.Line.GetEndPoint(0) - nYVGvlegmGx).DotProduct(ftrGvMB3sFs);
				double val2 = (b.Line.GetEndPoint(1) - nYVGvlegmGx).DotProduct(ftrGvMB3sFs);
				return Math.Min(val, val2);
			}).ToList();
			tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW2 = XdgN7ZwdFQH(document_0, list3, ftrGvMB3sFs, yju4XAN5B8vaWQyoLta7_0);
			if (tEVBk5Gb89e7Wet6HiBW2 != null && tEVBk5Gb89e7Wet6HiBW2.Spans.Count > 0)
			{
				list.Add(tEVBk5Gb89e7Wet6HiBW2);
			}
		}
		return list;
	}

	private static tEVBk5Gb89e7Wet6HiBW XdgN7ZwdFQH(Document document_0, List<(Element, Line, double, double, string)> list_0, XYZ xyz_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		double num = double.MaxValue;
		double num2 = double.MinValue;
		XYZ endPoint = list_0[0].Item2.GetEndPoint(0);
		foreach (var item4 in list_0)
		{
			double num3 = (item4.Item2.GetEndPoint(0) - endPoint).DotProduct(xyz_0);
			double num4 = (item4.Item2.GetEndPoint(1) - endPoint).DotProduct(xyz_0);
			if (!(num3 >= num))
			{
				num = num3;
			}
			if (!(num3 <= num2))
			{
				num2 = num3;
			}
			if (!(num4 >= num))
			{
				num = num4;
			}
			if (num4 > num2)
			{
				num2 = num4;
			}
		}
		XYZ xYZ = endPoint + xyz_0 * num;
		double num5 = num2 - num;
		if (num5 > 0.5)
		{
			string text = ((Math.Abs(xyz_0.X) < Math.Abs(xyz_0.Y)) ? "Y" : "X");
			int num6 = 0;
			string levelName = "";
			if (yju4XAN5B8vaWQyoLta7_0.Levels != null && yju4XAN5B8vaWQyoLta7_0.Levels.Count > 0)
			{
				double hGGGvmW9lZS = xYZ.Z * 0.3048;
				HtLevel htLevel = yju4XAN5B8vaWQyoLta7_0.Levels.OrderBy((HtLevel l) => Math.Abs(l.Elevation - hGGGvmW9lZS)).FirstOrDefault();
				if (htLevel != null)
				{
					num6 = htLevel.StoryIndex;
					levelName = htLevel.Name;
				}
			}
			try
			{
				Element item = list_0[0].Item1;
				ElementId AlFGvNCiR01 = item?.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM)?.AsElementId();
				if (AlFGvNCiR01 == null || AlFGvNCiR01 == ElementId.InvalidElementId)
				{
					AlFGvNCiR01 = item?.LevelId;
				}
				if (AlFGvNCiR01 != null && AlFGvNCiR01 != ElementId.InvalidElementId)
				{
					Level iIcGvcSaH2r = item.Document?.GetElement(AlFGvNCiR01) as Level;
					if (iIcGvcSaH2r != null && !string.IsNullOrEmpty(iIcGvcSaH2r.Name))
					{
						levelName = iIcGvcSaH2r.Name;
						if (yju4XAN5B8vaWQyoLta7_0.Levels != null && yju4XAN5B8vaWQyoLta7_0.Levels.Count > 0)
						{
							HtLevel htLevel2 = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.RevitId == AlFGvNCiR01.bqynAg4Pog4() || string.Equals(l.Name, iIcGvcSaH2r.Name, StringComparison.OrdinalIgnoreCase));
							if (htLevel2 != null)
							{
								num6 = htLevel2.StoryIndex;
							}
						}
					}
				}
			}
			catch
			{
			}
			string name = ia3N7Tkp2Rl((from m in list_0.Select(((Element Elem, Line Line, double WidthMm, double HeightMm, string Mark) e) => e.Mark)
				where !string.IsNullOrWhiteSpace(m)
				select m).Distinct().ToList(), $"D_{text}_T{num6 + 1}");
			tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW2 = new tEVBk5Gb89e7Wet6HiBW
			{
				Name = name,
				Story = num6,
				LevelName = levelName,
				Dir = text,
				Direction = xyz_0,
				OriginPointFeet = xYZ,
				RevitElements = list_0.Select(((Element Elem, Line Line, double WidthMm, double HeightMm, string Mark) e) => e.Elem).ToList()
			};
			double iqkGv9oCjsl = xYZ.Z * 0.3048;
			double num7 = num5 * 0.3048;
			tEVBk5Gb89e7Wet6HiBW2.TotalLengthFeet = num5;
			List<BeamSupportNode> list = new List<BeamSupportNode>();
			XYZ xYZ2 = new XYZ(xYZ.X, xYZ.Y, 0.0);
			XYZ xYZ3 = new XYZ(xyz_0.X, xyz_0.Y, 0.0).Normalize();
			if (!yju4XAN5B8vaWQyoLta7_0.IsBenchmarkModel)
			{
				foreach (HtColumn y7rGv3BEtZG in yju4XAN5B8vaWQyoLta7_0.Columns)
				{
					if (y7rGv3BEtZG.NTop == null || y7rGv3BEtZG.NBot == null)
					{
						continue;
					}
					bool flag = !(y7rGv3BEtZG.NTop.Z < iqkGv9oCjsl - 1.0) && y7rGv3BEtZG.NBot.Z < iqkGv9oCjsl - 0.4;
					bool flag2 = false;
					if (!(y7rGv3BEtZG.NBot.Z < iqkGv9oCjsl - 0.25) && y7rGv3BEtZG.NTop.Z > iqkGv9oCjsl + 0.3 && !yju4XAN5B8vaWQyoLta7_0.Columns.Any((HtColumn cUnder) => cUnder.NTop != null && cUnder.NBot != null && cUnder.NTop.Z >= iqkGv9oCjsl - 1.0 && cUnder.NBot.Z < iqkGv9oCjsl - 0.4 && Math.Sqrt(Math.Pow(cUnder.NTop.X - y7rGv3BEtZG.NBot.X, 2.0) + Math.Pow(cUnder.NTop.Y - y7rGv3BEtZG.NBot.Y, 2.0)) < 0.45))
					{
						flag2 = true;
					}
					if (!flag && !flag2)
					{
						continue;
					}
					HtNode htNode = ((!flag) ? y7rGv3BEtZG.NBot : y7rGv3BEtZG.NTop);
					XYZ xYZ4 = new XYZ(htNode.X / 0.3048, htNode.Y / 0.3048, 0.0) - xYZ2;
					double num8 = xYZ4.DotProduct(xYZ3);
					if ((xYZ4 - xYZ3 * num8).GetLength() * 304.8 <= 450.0 && num8 >= -1.0 && num8 <= num5 + 1.0)
					{
						double num9 = Math.Max(0.0, Math.Min(num7, num8 * 0.3048));
						bool flag3 = !(num9 > 0.35) || num9 >= num7 - 0.35;
						if (!flag2)
						{
							list.Add(new BeamSupportNode
							{
								PositionM = Math.Round(num9, 2),
								Name = (string.IsNullOrEmpty(y7rGv3BEtZG.Name) ? "Cột" : ("Cột " + y7rGv3BEtZG.Name)),
								NodeType = "COLUMN",
								Role = "SUPPORT",
								DefaultRole = "SUPPORT",
								IsLocked = flag3,
								Note = ((!flag3) ? "Gối cột đỡ dầm" : "Gối cột cố định biên")
							});
						}
						else
						{
							list.Add(new BeamSupportNode
							{
								PositionM = Math.Round(num9, 2),
								Name = (string.IsNullOrEmpty(y7rGv3BEtZG.Name) ? "Cột cấy" : ("Cột cấy " + y7rGv3BEtZG.Name)),
								NodeType = "PLANTING_COLUMN",
								Role = "SECONDARY",
								DefaultRole = "SECONDARY",
								IsLocked = false,
								Note = "Cột cấy gác dầm (Bố trí đai treo)"
							});
						}
					}
				}
			}
			try
			{
				XYZ xYZ5 = xYZ + xyz_0 * num5;
				double x = Math.Min(xYZ.X, xYZ5.X) - 2.5;
				double y = Math.Min(xYZ.Y, xYZ5.Y) - 2.5;
				double z = Math.Min(xYZ.Z, xYZ5.Z) - 5.0;
				double x2 = Math.Max(xYZ.X, xYZ5.X) + 2.5;
				double y2 = Math.Max(xYZ.Y, xYZ5.Y) + 2.5;
				BoundingBoxIntersectsFilter filter = new BoundingBoxIntersectsFilter(new Outline(maximumPoint: new XYZ(x2, y2, Math.Max(xYZ.Z, xYZ5.Z) + 3.0), minimumPoint: new XYZ(x, y, z)));
				List<Element> list2 = (from e in new FilteredElementCollector(document_0).WherePasses(filter)
					where e.Category != null && (e.Category.Id.bqynAg4Pog4() == -2001330 || e.Category.Id.bqynAg4Pog4() == -2000011 || e.Category.Id.bqynAg4Pog4() == -2001320)
					select e).ToList();
				double z2 = xYZ.Z;
				List<(Element, BoundingBoxXYZ, XYZ)> list3 = new List<(Element, BoundingBoxXYZ, XYZ)>();
				foreach (Element item5 in list2)
				{
					if (item5.Category == null)
					{
						continue;
					}
					int num10 = item5.Category.Id.bqynAg4Pog4();
					if (num10 == -2001330 || num10 == -2000011)
					{
						BoundingBoxXYZ boundingBoxXYZ = item5.get_BoundingBox((View)null);
						if (boundingBoxXYZ != null && boundingBoxXYZ.Max.Z >= z2 - 3.5 && boundingBoxXYZ.Min.Z < z2 - 1.0)
						{
							XYZ xYZ6 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) * 0.5;
							list3.Add((item5, boundingBoxXYZ, new XYZ(xYZ6.X, xYZ6.Y, 0.0)));
						}
					}
				}
				foreach (Element PN0GvRKtNfF in list2)
				{
					if (tEVBk5Gb89e7Wet6HiBW2.RevitElements.Any((Element re) => re.Id.bqynAg4Pog4() == PN0GvRKtNfF.Id.bqynAg4Pog4()))
					{
						continue;
					}
					BoundingBoxXYZ boundingBoxXYZ2 = PN0GvRKtNfF.get_BoundingBox((View)null);
					if (boundingBoxXYZ2 == null)
					{
						continue;
					}
					bool flag4 = PN0GvRKtNfF.Category.Id.bqynAg4Pog4() == -2001320;
					bool flag5 = PN0GvRKtNfF.Category.Id.bqynAg4Pog4() == -2000011;
					double num11 = 0.0;
					bool flag6 = false;
					bool flag7 = false;
					if (!flag4)
					{
						XYZ xYZ7 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) * 0.5;
						XYZ GIEGvDwEMoI = new XYZ(xYZ7.X, xYZ7.Y, 0.0);
						XYZ xYZ8 = GIEGvDwEMoI - xYZ2;
						num11 = xYZ8.DotProduct(xYZ3);
						double num12 = (xYZ8 - xYZ3 * num11).GetLength() * 304.8;
						bool flag8 = !(boundingBoxXYZ2.Max.Z < z2 - 3.5) && boundingBoxXYZ2.Min.Z < z2 - 1.0;
						if (!flag5 && boundingBoxXYZ2.Min.Z >= z2 - 0.8 && boundingBoxXYZ2.Max.Z > z2 + 1.0)
						{
							if (list3.Any(((Element Elem, BoundingBoxXYZ BB, XYZ CenterXY) su) => su.CenterXY.DistanceTo(GIEGvDwEMoI) * 304.8 < 450.0))
							{
								continue;
							}
							flag7 = true;
						}
						if ((flag8 | flag7) && num12 <= 450.0 && num11 >= -1.5 && num11 <= num5 + 1.5)
						{
							flag6 = true;
						}
					}
					else if (PN0GvRKtNfF.Location is LocationCurve { Curve: Line curve })
					{
						XYZ endPoint2 = curve.GetEndPoint(0);
						XYZ endPoint3 = curve.GetEndPoint(1);
						double num13 = (endPoint2 - xYZ).DotProduct(xyz_0);
						double num14 = (endPoint3 - xYZ).DotProduct(xyz_0);
						XYZ xYZ9 = endPoint2 - xYZ - xyz_0 * num13;
						XYZ xYZ10 = endPoint3 - xYZ - xyz_0 * num14;
						double val = xYZ9.GetLength() * 304.8;
						double val2 = xYZ10.GetLength() * 304.8;
						if (!(Math.Min(val, val2) > 400.0) || xYZ9.DotProduct(xYZ10) <= 0.0)
						{
							double num15 = (endPoint3.X - endPoint2.X) * xyz_0.Y - (endPoint3.Y - endPoint2.Y) * xyz_0.X;
							if (Math.Abs(num15) <= 0.001)
							{
								num11 = (num13 + num14) * 0.5;
								flag6 = !(num11 < -1.0) && num11 <= num5 + 1.0;
							}
							else
							{
								double num16 = ((xYZ.X - endPoint2.X) * xyz_0.Y - (xYZ.Y - endPoint2.Y) * xyz_0.X) / num15;
								if (num16 >= -0.15 && num16 <= 1.15)
								{
									num11 = (endPoint2 + (endPoint3 - endPoint2) * Math.Max(0.0, Math.Min(1.0, num16)) - xYZ).DotProduct(xyz_0);
									flag6 = !(num11 < -1.0) && num11 <= num5 + 1.0;
								}
							}
						}
					}
					if (!flag6)
					{
						continue;
					}
					double num17 = Math.Max(0.0, Math.Min(num7, num11 * 0.3048));
					double item2 = list_0[0].Item4;
					if (!flag4)
					{
						bool flag9 = !(num17 > 0.35) || num17 >= num7 - 0.35;
						if (!flag7)
						{
							list.Add(new BeamSupportNode
							{
								PositionM = Math.Round(num17, 2),
								Name = ((!flag5) ? ("Cột " + PN0GvRKtNfF.Name) : ("Vách " + PN0GvRKtNfF.Name)),
								NodeType = ((!flag5) ? "COLUMN" : "WALL"),
								Role = "SUPPORT",
								DefaultRole = "SUPPORT",
								IsLocked = (flag5 | flag9),
								Note = (flag5 ? "Gối vách cố định" : ((!flag9) ? "Gối cột đỡ dầm" : "Gối cột cố định biên")),
								IntersectingElementId = PN0GvRKtNfF.Id.bqynAg4Pog4()
							});
						}
						else
						{
							list.Add(new BeamSupportNode
							{
								PositionM = Math.Round(num17, 2),
								Name = "Cột cấy " + PN0GvRKtNfF.Name,
								NodeType = "PLANTING_COLUMN",
								Role = "SECONDARY",
								DefaultRole = "SECONDARY",
								IsLocked = false,
								Note = "Cột cấy gác dầm (Bố trí đai treo)",
								IntersectingElementId = PN0GvRKtNfF.Id.bqynAg4Pog4()
							});
						}
					}
					else
					{
						double num18 = ehWN7Xgx4Ty(PN0GvRKtNfF);
						bool flag10 = !(num17 > 0.35) || num17 >= num7 - 0.35;
						double item3 = list_0[0].Item3;
						double num19 = eBwN7rewNPM(PN0GvRKtNfF);
						bool flag11 = !flag10 && (num18 < item2 - 1.0 || !(num19 >= item3 - 1.0) || (num18 <= item2 + 10.0 && !(num19 > item3 + 10.0)));
						list.Add(new BeamSupportNode
						{
							PositionM = Math.Round(num17, 2),
							Name = "Dầm " + PN0GvRKtNfF.Name,
							NodeType = "BEAM",
							Role = ((!flag11) ? "SUPPORT" : "SECONDARY"),
							DefaultRole = ((!flag11) ? "SUPPORT" : "SECONDARY"),
							IsLocked = flag10,
							Note = (flag11 ? "Dầm phụ đai treo" : ((!flag10) ? "Dầm đỡ chia nhịp" : "Dầm chính đỡ đầu dầm")),
							IntersectingElementId = PN0GvRKtNfF.Id.bqynAg4Pog4()
						});
					}
				}
			}
			catch
			{
			}
			foreach (BeamSupportNode item6 in list)
			{
				if (item6.NodeType == "PLANTING_COLUMN")
				{
					item6.Role = "SUPPORT";
					item6.DefaultRole = "SUPPORT";
				}
			}
			list = list.OrderBy((BeamSupportNode n) => n.PositionM).ToList();
			List<BeamSupportNode> list4 = new List<BeamSupportNode>();
			foreach (BeamSupportNode item7 in list)
			{
				if (list4.Count != 0)
				{
					BeamSupportNode beamSupportNode2 = list4.Last();
					if (Math.Abs(item7.PositionM - beamSupportNode2.PositionM) >= 0.4)
					{
						list4.Add(item7);
					}
					else if (!(item7.Role == "SUPPORT") || !(beamSupportNode2.Role != "SUPPORT"))
					{
						if (beamSupportNode2.Role == "SUPPORT" && item7.Role != "SUPPORT")
						{
							continue;
						}
						if (!(item7.Role == "SUPPORT") || !(beamSupportNode2.Role == "SUPPORT"))
						{
							if (item7.NodeType == "PLANTING_COLUMN" && beamSupportNode2.NodeType != "PLANTING_COLUMN")
							{
								list4[list4.Count - 1] = item7;
							}
						}
						else if (!(item7.NodeType != "BEAM") || !(beamSupportNode2.NodeType == "BEAM"))
						{
							if (item7.IsLocked && !beamSupportNode2.IsLocked)
							{
								list4[list4.Count - 1] = item7;
							}
						}
						else
						{
							list4[list4.Count - 1] = item7;
						}
					}
					else
					{
						list4[list4.Count - 1] = item7;
					}
				}
				else
				{
					list4.Add(item7);
				}
			}
			if (list4.Count <= 0)
			{
				list4.Add(new BeamSupportNode
				{
					PositionM = 0.0,
					Name = "Gối A",
					NodeType = "COLUMN",
					Role = "SUPPORT",
					IsLocked = true
				});
				list4.Add(new BeamSupportNode
				{
					PositionM = Math.Round(num7, 2),
					Name = "Gối B",
					NodeType = "COLUMN",
					Role = "SUPPORT",
					IsLocked = true
				});
			}
			else
			{
				if (list4[0].PositionM <= 0.35)
				{
					list4[0].PositionM = 0.0;
				}
				else
				{
					list4.Insert(0, new BeamSupportNode
					{
						PositionM = 0.0,
						Name = "Đầu tự do Console",
						NodeType = "FREE_TIP",
						Role = "CANTILEVER",
						IsLocked = true,
						Note = "Console mút trái"
					});
				}
				double positionM = list4.Last().PositionM;
				if (num7 - positionM <= 0.35)
				{
					list4.Last().PositionM = Math.Round(num7, 2);
				}
				else
				{
					list4.Add(new BeamSupportNode
					{
						PositionM = Math.Round(num7, 2),
						Name = "Đầu tự do Console",
						NodeType = "FREE_TIP",
						Role = "CANTILEVER",
						IsLocked = true,
						Note = "Console mút phải"
					});
				}
			}
			foreach (BeamSupportNode item8 in list4)
			{
				item8.DefaultRole = item8.Role;
			}
			tEVBk5Gb89e7Wet6HiBW2.Nodes = list4.OrderBy((BeamSupportNode n) => n.PositionM).ToList();
			GnoN7PxG87x(tEVBk5Gb89e7Wet6HiBW2);
			return tEVBk5Gb89e7Wet6HiBW2;
		}
		return null;
	}

	public static void GnoN7PxG87x(tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_0)
	{
		if (tEVBk5Gb89e7Wet6HiBW_0 == null || tEVBk5Gb89e7Wet6HiBW_0.Nodes == null || tEVBk5Gb89e7Wet6HiBW_0.Nodes.Count < 2)
		{
			return;
		}
		tEVBk5Gb89e7Wet6HiBW_0.Spans.Clear();
		tEVBk5Gb89e7Wet6HiBW_0.SecondaryBeams.Clear();
		foreach (BeamSupportNode item2 in tEVBk5Gb89e7Wet6HiBW_0.Nodes.Where((BeamSupportNode n) => n.Role == "SECONDARY"))
		{
			Element element = null;
			try
			{
				Document document = tEVBk5Gb89e7Wet6HiBW_0.RevitElements.FirstOrDefault()?.Document;
				if (document != null && item2.IntersectingElementId > 0)
				{
					element = document.GetElement(ElementIdCompat.KSInAEUoaV8(item2.IntersectingElementId));
				}
			}
			catch
			{
			}
			double width = 275.0 / 381.0;
			double height = 1.1482939632545932;
			if (element != null)
			{
				try
				{
					BoundingBoxXYZ boundingBoxXYZ = element.get_BoundingBox((View)null);
					if (boundingBoxXYZ != null)
					{
						double val = Math.Abs(boundingBoxXYZ.Max.X - boundingBoxXYZ.Min.X);
						double val2 = Math.Abs(boundingBoxXYZ.Max.Y - boundingBoxXYZ.Min.Y);
						double num = Math.Min(val, val2);
						if (num > 0.2 && num < 4.0)
						{
							width = num;
						}
					}
				}
				catch
				{
				}
			}
			tEVBk5Gb89e7Wet6HiBW_0.SecondaryBeams.Add(new SecondaryBeamInfo
			{
				Element = element,
				CenterParam = item2.PositionM / 0.3048,
				Width = width,
				Height = height,
				Mark = item2.Name
			});
		}
		List<BeamSupportNode> list = (from n in tEVBk5Gb89e7Wet6HiBW_0.Nodes
			where n.Role == "SUPPORT" || n.Role == "CANTILEVER"
			orderby n.PositionM
			select n).ToList();
		if (list.Count < 2)
		{
			return;
		}
		for (int num2 = 0; num2 < list.Count - 1; num2++)
		{
			BeamSupportNode beamSupportNode2 = list[num2];
			BeamSupportNode beamSupportNode3 = list[num2 + 1];
			double num3 = beamSupportNode3.PositionM - beamSupportNode2.PositionM;
			if (!(num3 >= 0.2))
			{
				continue;
			}
			bool isCantilever = beamSupportNode2.Role == "CANTILEVER" || beamSupportNode3.Role == "CANTILEVER";
			double leftSupportWidth = ((!(beamSupportNode2.Role == "CANTILEVER")) ? 300 : 0);
			double rightSupportWidth = ((!(beamSupportNode3.Role == "CANTILEVER")) ? 300 : 0);
			double widthMm = 220.0;
			double heightMm = 400.0;
			Element hostElement = tEVBk5Gb89e7Wet6HiBW_0.RevitElements.FirstOrDefault();
			if (tEVBk5Gb89e7Wet6HiBW_0.RevitElements.Count > 0)
			{
				double num4 = (beamSupportNode2.PositionM + beamSupportNode3.PositionM) * 0.5 / 0.3048;
				XYZ xYZ = tEVBk5Gb89e7Wet6HiBW_0.OriginPointFeet + tEVBk5Gb89e7Wet6HiBW_0.Direction * num4;
				Element element2 = null;
				double num5 = double.MaxValue;
				foreach (Element revitElement in tEVBk5Gb89e7Wet6HiBW_0.RevitElements)
				{
					if (revitElement is FamilyInstance { Location: LocationCurve { Curve: Line curve } })
					{
						XYZ endPoint = curve.GetEndPoint(0);
						XYZ endPoint2 = curve.GetEndPoint(1);
						XYZ source = (endPoint + endPoint2) * 0.5;
						double num6 = xYZ.DistanceTo(source);
						if (num6 < num5)
						{
							num5 = num6;
							element2 = revitElement;
						}
					}
				}
				if (element2 != null)
				{
					hostElement = element2;
					double num7 = eBwN7rewNPM(element2);
					double num8 = ehWN7Xgx4Ty(element2);
					if (num7 > 50.0)
					{
						widthMm = num7;
					}
					if (num8 > 50.0)
					{
						heightMm = num8;
					}
				}
			}
			fgcbYdGbRSuMprIevHQI item = new fgcbYdGbRSuMprIevHQI
			{
				Index = tEVBk5Gb89e7Wet6HiBW_0.Spans.Count,
				LengthMm = Math.Round(num3 * 1000.0, 0),
				WidthMm = widthMm,
				HeightMm = heightMm,
				LeftSupportWidth = leftSupportWidth,
				RightSupportWidth = rightSupportWidth,
				IsCantilever = isCantilever,
				StationStartM = beamSupportNode2.PositionM,
				StationEndM = beamSupportNode3.PositionM,
				StartPointFeet = tEVBk5Gb89e7Wet6HiBW_0.OriginPointFeet + tEVBk5Gb89e7Wet6HiBW_0.Direction * (beamSupportNode2.PositionM / 0.3048),
				EndPointFeet = tEVBk5Gb89e7Wet6HiBW_0.OriginPointFeet + tEVBk5Gb89e7Wet6HiBW_0.Direction * (beamSupportNode3.PositionM / 0.3048),
				HostElement = hostElement
			};
			tEVBk5Gb89e7Wet6HiBW_0.Spans.Add(item);
		}
	}

	public static List<BeamChainMatchRow> dVfN7R7wLeh(List<tEVBk5Gb89e7Wet6HiBW> list_0, object object_1)
	{
		List<BeamChainMatchRow> list = new List<BeamChainMatchRow>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		foreach (tEVBk5Gb89e7Wet6HiBW item in list_0)
		{
			BeamChainMatchRow beamChainMatchRow2 = new BeamChainMatchRow
			{
				ChainId = item.Id,
				ChainName = item.Name,
				Story = ((!string.IsNullOrEmpty(item.LevelName)) ? item.LevelName : ((item.Story != 0) ? $"Tầng {item.Story + 1}" : "MÓNG")),
				StoryIndex = item.Story,
				RevitSpansCount = item.Spans.Count,
				FemAxis = (string.IsNullOrEmpty(item.Dir) ? "Trục" : ("Trục " + item.Dir)),
				Chain = item
			};
			List<HtBeam> list2 = item.Spans.SelectMany((fgcbYdGbRSuMprIevHQI fgcbYdGbRSuMprIevHQI4) => fgcbYdGbRSuMprIevHQI4.FemSegments).Distinct().ToList();
			beamChainMatchRow2.FemSpansCount = list2.Count;
			if (list2.Count <= 0)
			{
				beamChainMatchRow2.FemChainName = "(Chưa có)";
				beamChainMatchRow2.FemSpansCount = 0;
				beamChainMatchRow2.MatchStatus = "NO_FEM";
				beamChainMatchRow2.Reason = "Chưa dựng dầm FEM trên trục này";
			}
			else
			{
				string name = list2.First().Name;
				string name2 = list2.Last().Name;
				beamChainMatchRow2.FemChainName = ((list2.Count != 1) ? $"{name}..{name2} ({list2.Count} FEM)" : name);
				if (!item.Spans.All((fgcbYdGbRSuMprIevHQI fgcbYdGbRSuMprIevHQI4) => fgcbYdGbRSuMprIevHQI4.FemSegments.Count > 0))
				{
					beamChainMatchRow2.MatchStatus = "MISMATCH_SPANS";
					int value = Enumerable.Count(item.Spans, (fgcbYdGbRSuMprIevHQI fgcbYdGbRSuMprIevHQI4) => fgcbYdGbRSuMprIevHQI4.FemSegments.Count > 0);
					beamChainMatchRow2.Reason = $"Lệch nhịp: {value}/{item.Spans.Count} nhịp có FEM";
				}
				else
				{
					beamChainMatchRow2.MatchStatus = "MATCHED";
					beamChainMatchRow2.Reason = $"Khớp hoàn hảo ({item.Spans.Count}/{item.Spans.Count} nhịp)";
				}
			}
			foreach (BeamSupportNode node in item.Nodes)
			{
				beamChainMatchRow2.Nodes.Add(node);
			}
			if (item.Spans.Count > 0)
			{
				fgcbYdGbRSuMprIevHQI fgcbYdGbRSuMprIevHQI2 = item.Spans.First();
				fgcbYdGbRSuMprIevHQI fgcbYdGbRSuMprIevHQI3 = item.Spans.Last();
				beamChainMatchRow2.X1 = (fgcbYdGbRSuMprIevHQI2.StartPointFeet?.X ?? 0.0) * 0.3048;
				beamChainMatchRow2.Y1 = (fgcbYdGbRSuMprIevHQI2.StartPointFeet?.Y ?? 0.0) * 0.3048;
				beamChainMatchRow2.X2 = (fgcbYdGbRSuMprIevHQI3.EndPointFeet?.X ?? 0.0) * 0.3048;
				beamChainMatchRow2.Y2 = (fgcbYdGbRSuMprIevHQI3.EndPointFeet?.Y ?? 0.0) * 0.3048;
			}
			for (int num = 0; num < item.Spans.Count; num++)
			{
				fgcbYdGbRSuMprIevHQI s = item.Spans[num];
				wKAN7G87Jh6(s);
				BeamSpanMatchRow beamSpanMatchRow2 = new BeamSpanMatchRow
				{
					ChainId = item.Id,
					ChainName = item.Name,
					Story = ((!string.IsNullOrEmpty(item.LevelName)) ? item.LevelName : ((item.Story != 0) ? $"Tầng {item.Story + 1}" : "MÓNG")),
					StoryIndex = item.Story,
					SpanIndex = num,
					TotalSpansInChain = item.Spans.Count,
					SpanLengthM = Math.Round(s.LengthMm / 1000.0, 2),
					RevitElementId = ((s.HostElement != null) ? s.HostElement.Id.bqynAg4Pog4() : 0)
				};
				Element hostElement = s.HostElement;
				object obj;
				if (hostElement != null)
				{
					obj = hostElement.Name;
					if (obj != null)
					{
						goto IL_0272;
					}
				}
				else
				{
					obj = null;
				}
				obj = "";
				goto IL_0272;
				IL_0272:
				beamSpanMatchRow2.RevitElementName = (string)obj;
				beamSpanMatchRow2.Section = $"{s.WidthMm:F0}x{s.HeightMm:F0}";
				beamSpanMatchRow2.BeamWidthM = s.WidthMm / 1000.0;
				beamSpanMatchRow2.BeamHeightM = s.HeightMm / 1000.0;
				beamSpanMatchRow2.FemSegmentsCount = s.FemSegments.Count;
				beamSpanMatchRow2.FemNames = string.Join(", ", s.FemSegments.Select((HtBeam b) => b.Name));
				beamSpanMatchRow2.TopRebar = s.TopRebarText ?? "";
				beamSpanMatchRow2.BotRebar = s.BotRebarText ?? "";
				beamSpanMatchRow2.Stirrup = s.StirrupText ?? "";
				BeamSpanMatchRow beamSpanMatchRow3 = beamSpanMatchRow2;
				string matchStatus;
				if (s.FemSegments.Count != 0)
				{
					matchStatus = ((s.FemSegments.Count != 1) ? "MATCHED_MERGED" : "MATCHED_1TO1");
				}
				else
				{
					matchStatus = "UNMATCHED";
				}
				beamSpanMatchRow3.MatchStatus = matchStatus;
				beamSpanMatchRow2.X1 = (s.StartPointFeet?.X ?? 0.0) * 0.3048;
				beamSpanMatchRow2.Y1 = (s.StartPointFeet?.Y ?? 0.0) * 0.3048;
				beamSpanMatchRow2.X2 = (s.EndPointFeet?.X ?? 0.0) * 0.3048;
				beamSpanMatchRow2.Y2 = (s.EndPointFeet?.Y ?? 0.0) * 0.3048;
				beamSpanMatchRow2.InnerFemDivisions = new List<double>(s.InnerDivisions);
				BeamSpanMatchRow beamSpanMatchRow4 = beamSpanMatchRow2;
				if (s.FemSegments.Count > 0)
				{
					List<string> values = s.FemSegments.Select((HtBeam b) => $"{Math.Round(b.Width * 1000.0):F0}x{Math.Round(b.Height * 1000.0):F0}").Distinct().ToList();
					beamSpanMatchRow4.FemSection = string.Join(", ", values);
					if (s.FemSegments.Any((HtBeam b) => !(Math.Abs(Math.Round(b.Width * 1000.0) - s.WidthMm) <= 10.0) || Math.Abs(Math.Round(b.Height * 1000.0) - s.HeightMm) > 10.0))
					{
						beamSpanMatchRow4.HasSectionMismatch = true;
						beamSpanMatchRow4.Note = $"Khác tiết diện: Revit {s.WidthMm:F0}x{s.HeightMm:F0} ≠ ETABS {beamSpanMatchRow4.FemSection}";
					}
				}
				beamChainMatchRow2.Spans.Add(beamSpanMatchRow4);
			}
			List<BeamSpanMatchRow> list3 = beamChainMatchRow2.Spans.Where((BeamSpanMatchRow sp) => sp.HasSectionMismatch).ToList();
			if (list3.Count > 0)
			{
				beamChainMatchRow2.HasSectionMismatch = true;
				if (beamChainMatchRow2.MatchStatus == "MATCHED")
				{
					string value2 = string.Join(", ", list3.Select((BeamSpanMatchRow sp) => $"N{sp.SpanIndex + 1} ({sp.Section} ≠ E:{sp.FemSection})"));
					beamChainMatchRow2.Reason = $"Khớp {beamChainMatchRow2.RevitSpansCount} nhịp nhưng khác tiết diện tại: {value2}";
				}
			}
			list.Add(beamChainMatchRow2);
		}
		return list;
	}

	private static void o7rN7JR905G(object object_1, IEnumerable<Element> ienumerable_0, object object_2, object object_3, string string_0 = null, string string_1 = null)
	{
	}

	public static bool GkuN7DNDUCe(tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_0, object object_1, HtFemEngine yju4XAN5B8vaWQyoLta7_0, out string string_0)
	{
		return jK4N7bFElhr(null, null, tEVBk5Gb89e7Wet6HiBW_0, object_1, yju4XAN5B8vaWQyoLta7_0, out string_0);
	}

	public static bool jK4N7bFElhr(string string_0, string string_1, tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_0, object object_1, HtFemEngine yju4XAN5B8vaWQyoLta7_0, out string string_2)
	{
		string_2 = string.Empty;
		if (tEVBk5Gb89e7Wet6HiBW_0 == null || tEVBk5Gb89e7Wet6HiBW_0.RevitElements.Count == 0 || tEVBk5Gb89e7Wet6HiBW_0.Spans.Count == 0)
		{
			string_2 = "Không có phần tử hoặc nhịp dầm hợp lệ.";
			return false;
		}
		try
		{
			BeamDetailingSettingsStorage.BeamConfigData beamConfigData = dDfN7hNRjGf(tEVBk5Gb89e7Wet6HiBW_0, yju4XAN5B8vaWQyoLta7_0);
			if (beamConfigData != null)
			{
				string text = JsonSerializerHelper.McUnYeWLV6q(beamConfigData);
				o7rN7JR905G(object_1, tEVBk5Gb89e7Wet6HiBW_0.RevitElements, text, beamConfigData.BeamMark, "HTAnalysis", "Designed");
				try
				{
					_ = tEVBk5Gb89e7Wet6HiBW_0.RevitElements[0].UniqueId;
				}
				catch
				{
				}
				string value = "";
				try
				{
					BeamConfigRepository.sHKnzLONQM0(tEVBk5Gb89e7Wet6HiBW_0.RevitElements, text, beamConfigData.BeamMark, string_0, "FEM", tEVBk5Gb89e7Wet6HiBW_0.Name, (!string.IsNullOrEmpty(string_1)) ? string_1 : Convert.ToString(tEVBk5Gb89e7Wet6HiBW_0.Story));
				}
				catch (Exception ex)
				{
					value = " (Chưa lưu vào CSDL cấu hình dầm: " + ex.Message + ")";
				}
				string_2 = $"Đã lưu cấu hình {tEVBk5Gb89e7Wet6HiBW_0.Name} ({tEVBk5Gb89e7Wet6HiBW_0.Spans.Count} nhịp) vào CSDL cấu hình dầm.{value}";
				return true;
			}
			string_2 = "Không thể đóng gói cấu hình dầm.";
			return false;
		}
		catch (Exception ex2)
		{
			string_2 = "Lỗi khi đẩy sang Tool Vẽ Thép: " + ex2.Message;
			return false;
		}
	}

	private static List<tEVBk5Gb89e7Wet6HiBW> EMFN7vP2QdW(List<HtBeam> list_0, object object_1)
	{
		List<tEVBk5Gb89e7Wet6HiBW> list = new List<tEVBk5Gb89e7Wet6HiBW>();
		foreach (var item2 in (from b in list_0
			group b by new { b.Story, b.Dir }).ToList())
		{
			List<HtBeam> list2 = item2.OrderBy((HtBeam b) => (!(b.Dir == "X")) ? Math.Min(b.N1?.Y ?? 0.0, b.N2?.Y ?? 0.0) : Math.Min(b.N1?.X ?? 0.0, b.N2?.X ?? 0.0)).ToList();
			for (int num = 0; num < list2.Count; num++)
			{
				HtBeam htBeam = list2[num];
				if (htBeam.N1 != null && htBeam.N2 != null)
				{
					XYZ xYZ = new XYZ(htBeam.N1.X / 0.3048, htBeam.N1.Y / 0.3048, htBeam.N1.Z / 0.3048);
					XYZ xYZ2 = new XYZ(htBeam.N2.X / 0.3048, htBeam.N2.Y / 0.3048, htBeam.N2.Z / 0.3048);
					XYZ xYZ3 = xYZ2 - xYZ;
					double length = xYZ3.GetLength();
					XYZ direction;
					if (length <= 1E-06)
					{
						direction = ((!(htBeam.Dir == "X")) ? XYZ.BasisY : XYZ.BasisX);
					}
					else
					{
						direction = xYZ3.Normalize();
					}
					tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW2 = new tEVBk5Gb89e7Wet6HiBW
					{
						Name = $"D_{htBeam.Dir}_{htBeam.Id}",
						Story = htBeam.Story,
						Dir = htBeam.Dir,
						Direction = direction,
						OriginPointFeet = xYZ,
						TotalLengthFeet = length
					};
					fgcbYdGbRSuMprIevHQI item = new fgcbYdGbRSuMprIevHQI
					{
						Index = 0,
						LengthMm = Math.Round(htBeam.L * 1000.0, 0),
						WidthMm = Math.Round(htBeam.Width * 1000.0, 0),
						HeightMm = Math.Round(htBeam.Height * 1000.0, 0),
						StationStartM = 0.0,
						StationEndM = htBeam.L,
						StartPointFeet = xYZ,
						EndPointFeet = xYZ2,
						FemSegments = new List<HtBeam> { htBeam }
					};
					tEVBk5Gb89e7Wet6HiBW2.Spans.Add(item);
					list.Add(tEVBk5Gb89e7Wet6HiBW2);
				}
			}
		}
		return list;
	}

	public static void iVSN7BMVGle(List<tEVBk5Gb89e7Wet6HiBW> list_0, List<HtBeam> list_1)
	{
		foreach (tEVBk5Gb89e7Wet6HiBW item in list_0)
		{
			XYZ NZYGvw0hud5 = item.Direction;
			XYZ eylGvhscn9b = item.OriginPointFeet;
			XYZ xYZ = new XYZ(NZYGvw0hud5.X, NZYGvw0hud5.Y, 0.0).Normalize();
			double num = eylGvhscn9b.Z * 0.3048;
			foreach (fgcbYdGbRSuMprIevHQI span in item.Spans)
			{
				span.FemSegments.Clear();
			}
			foreach (HtBeam item2 in list_1)
			{
				if (item2.N1 == null || item2.N2 == null || item2.Dir != item.Dir)
				{
					continue;
				}
				double num2 = (item2.N1.Z + item2.N2.Z) * 0.5;
				if (item.Story != item2.Story && !(Math.Abs(num2) < 0.001) && !(Math.Abs(num2 - num) <= 0.8))
				{
					continue;
				}
				XYZ xYZ2 = new XYZ(item2.N1.X / 0.3048, item2.N1.Y / 0.3048, 0.0);
				XYZ xYZ3 = new XYZ(item2.N2.X / 0.3048, item2.N2.Y / 0.3048, 0.0);
				XYZ xYZ4 = new XYZ(eylGvhscn9b.X, eylGvhscn9b.Y, 0.0);
				XYZ xYZ5 = (xYZ2 + xYZ3) * 0.5 - xYZ4;
				double num3 = xYZ5.DotProduct(xYZ);
				double num4 = (xYZ5 - xYZ * num3).GetLength() * 304.8;
				double num5 = Math.Max(500.0, Math.Max(item2.Width, 0.3) * 1000.0 * 1.5);
				if (!(num4 <= num5))
				{
					continue;
				}
				double val = (xYZ2 - xYZ4).DotProduct(xYZ) * 0.3048;
				double val2 = (xYZ3 - xYZ4).DotProduct(xYZ) * 0.3048;
				double num6 = Math.Min(val, val2);
				double num7 = Math.Max(val, val2);
				for (int i = 0; i < item.Spans.Count; i++)
				{
					fgcbYdGbRSuMprIevHQI fgcbYdGbRSuMprIevHQI2 = item.Spans[i];
					double stationStartM = fgcbYdGbRSuMprIevHQI2.StationStartM;
					double stationEndM = fgcbYdGbRSuMprIevHQI2.StationEndM;
					double num8 = Math.Min(num7, stationEndM) - Math.Max(num6, stationStartM);
					double num9 = Math.Min(0.25, Math.Min(Math.Max(0.05, num7 - num6), Math.Max(0.05, stationEndM - stationStartM)) * 0.25);
					if (!(num8 < num9) && !fgcbYdGbRSuMprIevHQI2.FemSegments.Contains(item2))
					{
						fgcbYdGbRSuMprIevHQI2.FemSegments.Add(item2);
					}
				}
			}
			foreach (fgcbYdGbRSuMprIevHQI span2 in item.Spans)
			{
				span2.InnerDivisions.Clear();
				if (span2.FemSegments.Count > 1)
				{
					span2.FemSegments = span2.FemSegments.OrderBy((HtBeam b) =>
					{
						double num13 = (b.N1.X + b.N2.X) * 0.5;
						return (new XYZ(y: (b.N1.Y + b.N2.Y) * 0.5 / 0.3048, x: num13 / 0.3048, z: 0.0) - eylGvhscn9b).DotProduct(NZYGvw0hud5);
					}).ToList();
					double num10 = Math.Max(0.1, span2.StationEndM - span2.StationStartM);
					for (int num11 = 0; num11 < span2.FemSegments.Count - 1; num11++)
					{
						HtBeam htBeam = span2.FemSegments[num11];
						double val3 = (new XYZ(htBeam.N1.X / 0.3048, htBeam.N1.Y / 0.3048, 0.0) - new XYZ(eylGvhscn9b.X, eylGvhscn9b.Y, 0.0)).DotProduct(xYZ) * 0.3048;
						double val4 = (new XYZ(htBeam.N2.X / 0.3048, htBeam.N2.Y / 0.3048, 0.0) - new XYZ(eylGvhscn9b.X, eylGvhscn9b.Y, 0.0)).DotProduct(xYZ) * 0.3048;
						double num12 = (Math.Max(val3, val4) - span2.StationStartM) / num10;
						if (!(num12 <= 0.05) && num12 < 0.95)
						{
							span2.InnerDivisions.Add(Math.Round(num12, 3));
						}
					}
				}
				wKAN7G87Jh6(span2);
			}
		}
	}

	public static void wKAN7G87Jh6(fgcbYdGbRSuMprIevHQI fgcbYdGbRSuMprIevHQI_0)
	{
		if (fgcbYdGbRSuMprIevHQI_0.FemSegments == null || fgcbYdGbRSuMprIevHQI_0.FemSegments.Count == 0)
		{
			fgcbYdGbRSuMprIevHQI_0.TopRebarText = "";
			fgcbYdGbRSuMprIevHQI_0.BotRebarText = "";
			fgcbYdGbRSuMprIevHQI_0.StirrupText = "";
			return;
		}
		HtBeam htBeam = fgcbYdGbRSuMprIevHQI_0.FemSegments.First();
		HtBeam htBeam2 = fgcbYdGbRSuMprIevHQI_0.FemSegments.Last();
		HtBeam htBeam3 = fgcbYdGbRSuMprIevHQI_0.FemSegments.OrderByDescending((HtBeam x) => x.Mmid).FirstOrDefault() ?? htBeam;
		string text;
		if (string.IsNullOrWhiteSpace(htBeam.RebarTopLeft))
		{
			if (string.IsNullOrWhiteSpace(htBeam.RebarTopMid))
			{
				text = (string.IsNullOrWhiteSpace(htBeam.RebarTopRight) ? (fgcbYdGbRSuMprIevHQI_0.FemSegments.Select((HtBeam b) => (!string.IsNullOrWhiteSpace(b.RebarTopLeft)) ? b.RebarTopLeft : b.RebarTopMid).FirstOrDefault((string x) => !string.IsNullOrWhiteSpace(x)) ?? "") : htBeam.RebarTopRight);
			}
			else
			{
				text = htBeam.RebarTopMid;
			}
		}
		else
		{
			text = htBeam.RebarTopLeft;
		}
		string text2;
		if (string.IsNullOrWhiteSpace(htBeam3.RebarTopMid))
		{
			text2 = (string.IsNullOrWhiteSpace(htBeam.RebarTopMid) ? (fgcbYdGbRSuMprIevHQI_0.FemSegments.Select((HtBeam b) => b.RebarTopMid).FirstOrDefault((string x) => !string.IsNullOrWhiteSpace(x)) ?? "") : htBeam.RebarTopMid);
		}
		else
		{
			text2 = htBeam3.RebarTopMid;
		}
		string text3;
		if (string.IsNullOrWhiteSpace(htBeam2.RebarTopRight))
		{
			if (string.IsNullOrWhiteSpace(htBeam2.RebarTopMid))
			{
				text3 = (string.IsNullOrWhiteSpace(htBeam2.RebarTopLeft) ? ((from b in fgcbYdGbRSuMprIevHQI_0.FemSegments.AsEnumerable().Reverse()
					select (!string.IsNullOrWhiteSpace(b.RebarTopRight)) ? b.RebarTopRight : b.RebarTopMid).FirstOrDefault((string x) => !string.IsNullOrWhiteSpace(x)) ?? "") : htBeam2.RebarTopLeft);
			}
			else
			{
				text3 = htBeam2.RebarTopMid;
			}
		}
		else
		{
			text3 = htBeam2.RebarTopRight;
		}
		if (string.IsNullOrWhiteSpace(text2))
		{
			string text4 = (string.IsNullOrWhiteSpace(text) ? text3 : text);
			if (!string.IsNullOrWhiteSpace(text4))
			{
				text2 = text4.Split('+')[0].Trim();
			}
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = text2;
		}
		if (string.IsNullOrWhiteSpace(text3))
		{
			text3 = text2;
		}
		string text5 = "";
		if (!string.IsNullOrWhiteSpace(text) || !string.IsNullOrWhiteSpace(text2) || !string.IsNullOrWhiteSpace(text3))
		{
			text5 = $"{text} | {text2} | {text3}";
		}
		string text6;
		if (string.IsNullOrWhiteSpace(htBeam.RebarBottomLeft))
		{
			text6 = ((!string.IsNullOrWhiteSpace(htBeam.RebarBottomMid)) ? htBeam.RebarBottomMid : (fgcbYdGbRSuMprIevHQI_0.FemSegments.Select((HtBeam b) => b.RebarBottomLeft).FirstOrDefault((string x) => !string.IsNullOrWhiteSpace(x)) ?? ""));
		}
		else
		{
			text6 = htBeam.RebarBottomLeft;
		}
		string text7;
		if (string.IsNullOrWhiteSpace(htBeam3.RebarBottomMid))
		{
			if (string.IsNullOrWhiteSpace(htBeam3.RebarBottomLeft))
			{
				text7 = (string.IsNullOrWhiteSpace(htBeam3.RebarBottomRight) ? (fgcbYdGbRSuMprIevHQI_0.FemSegments.Select((HtBeam b) => string.IsNullOrWhiteSpace(b.RebarBottomMid) ? b.RebarBottomLeft : b.RebarBottomMid).FirstOrDefault((string x) => !string.IsNullOrWhiteSpace(x)) ?? "") : htBeam3.RebarBottomRight);
			}
			else
			{
				text7 = htBeam3.RebarBottomLeft;
			}
		}
		else
		{
			text7 = htBeam3.RebarBottomMid;
		}
		string text8;
		if (string.IsNullOrWhiteSpace(htBeam2.RebarBottomRight))
		{
			text8 = (string.IsNullOrWhiteSpace(htBeam2.RebarBottomMid) ? ((from b in fgcbYdGbRSuMprIevHQI_0.FemSegments.AsEnumerable().Reverse()
				select b.RebarBottomRight).FirstOrDefault((string x) => !string.IsNullOrWhiteSpace(x)) ?? "") : htBeam2.RebarBottomMid);
		}
		else
		{
			text8 = htBeam2.RebarBottomRight;
		}
		if (string.IsNullOrWhiteSpace(text6) && !string.IsNullOrWhiteSpace(text7))
		{
			text6 = text7.Split('+')[0].Trim();
		}
		if (string.IsNullOrWhiteSpace(text8) && !string.IsNullOrWhiteSpace(text7))
		{
			text8 = text7.Split('+')[0].Trim();
		}
		if (fgcbYdGbRSuMprIevHQI_0.FemSegments.Count > 1)
		{
			List<string> list = new List<string>();
			if (!string.IsNullOrWhiteSpace(text7))
			{
				list.Add(text7);
			}
			foreach (HtBeam femSegment in fgcbYdGbRSuMprIevHQI_0.FemSegments)
			{
				if (!string.IsNullOrWhiteSpace(femSegment.RebarBottomMid))
				{
					list.Add(femSegment.RebarBottomMid);
				}
			}
			for (int num = 0; num < fgcbYdGbRSuMprIevHQI_0.FemSegments.Count - 1; num++)
			{
				if (!string.IsNullOrWhiteSpace(fgcbYdGbRSuMprIevHQI_0.FemSegments[num].RebarBottomRight))
				{
					list.Add(fgcbYdGbRSuMprIevHQI_0.FemSegments[num].RebarBottomRight);
				}
				if (!string.IsNullOrWhiteSpace(fgcbYdGbRSuMprIevHQI_0.FemSegments[num + 1].RebarBottomLeft))
				{
					list.Add(fgcbYdGbRSuMprIevHQI_0.FemSegments[num + 1].RebarBottomLeft);
				}
			}
			if (list.Count > 0)
			{
				text7 = (from c in list
					orderby c.Split('+').Length descending, c.Length descending
					select c).First();
			}
		}
		if (string.IsNullOrWhiteSpace(text7))
		{
			text7 = ((!string.IsNullOrWhiteSpace(text6)) ? text6 : text8);
		}
		string text9 = "";
		if (!string.IsNullOrWhiteSpace(text6) || !string.IsNullOrWhiteSpace(text7) || !string.IsNullOrWhiteSpace(text8))
		{
			text9 = $"{text6} | {text7} | {text8}";
		}
		string text10;
		if (string.IsNullOrWhiteSpace(htBeam.RebarStirrup))
		{
			text10 = ((!string.IsNullOrWhiteSpace(htBeam.RebarStirrupLeft)) ? htBeam.RebarStirrupLeft : fgcbYdGbRSuMprIevHQI_0.FemSegments.Select((HtBeam b) => string.IsNullOrWhiteSpace(b.RebarStirrup) ? b.RebarStirrupLeft : b.RebarStirrup).FirstOrDefault((string x) => !string.IsNullOrWhiteSpace(x)));
		}
		else
		{
			text10 = htBeam.RebarStirrup;
		}
		fgcbYdGbRSuMprIevHQI_0.TopRebarText = ((!string.IsNullOrWhiteSpace(text5)) ? text5 : "(Chưa tính)");
		fgcbYdGbRSuMprIevHQI_0.BotRebarText = (string.IsNullOrWhiteSpace(text9) ? "(Chưa tính)" : text9);
		fgcbYdGbRSuMprIevHQI_0.StirrupText = (string.IsNullOrWhiteSpace(text10) ? "--" : text10);
	}

	public static BeamDetailingSettingsStorage.BeamConfigData dDfN7hNRjGf(tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		BeamDetailingSettingsStorage.BeamConfigData beamConfigData = new BeamDetailingSettingsStorage.BeamConfigData();
		int count = tEVBk5Gb89e7Wet6HiBW_0.Spans.Count;
		beamConfigData.BeamMark = tEVBk5Gb89e7Wet6HiBW_0.Name;
		beamConfigData.UniqueId = tEVBk5Gb89e7Wet6HiBW_0.RevitElements[0].UniqueId;
		beamConfigData.SpanCount = count;
		beamConfigData.RebarInRevitSpace = true;
		beamConfigData.Cover = 25.0;
		beamConfigData.BeamWidth = tEVBk5Gb89e7Wet6HiBW_0.Spans.Max((fgcbYdGbRSuMprIevHQI s) => s.WidthMm);
		beamConfigData.BeamHeight = tEVBk5Gb89e7Wet6HiBW_0.Spans.Max((fgcbYdGbRSuMprIevHQI s) => s.HeightMm);
		if (beamConfigData.BeamHeight < 650.0)
		{
			beamConfigData.SideBarLayers = 0;
		}
		else
		{
			beamConfigData.SideBarMinHeight = 650.0;
			beamConfigData.SideBarDiameter = 12;
			int sideBarLayers = (int)Math.Max(1.0, Math.Floor((beamConfigData.BeamHeight - 400.0) / 300.0));
			beamConfigData.SideBarLayers = sideBarLayers;
			beamConfigData.SideBarAnchor = 200.0;
			beamConfigData.SideBarContinuous = true;
			beamConfigData.SideBarTieDiameter = "D8";
			beamConfigData.SideBarTieSpacing = 300.0;
		}
		List<BeamDetailingSettingsStorage.SpanConfigData> list = new List<BeamDetailingSettingsStorage.SpanConfigData>();
		for (int num = 0; num < count; num++)
		{
			fgcbYdGbRSuMprIevHQI fgcbYdGbRSuMprIevHQI2 = tEVBk5Gb89e7Wet6HiBW_0.Spans[num];
			list.Add(new BeamDetailingSettingsStorage.SpanConfigData
			{
				Index = num,
				Length = fgcbYdGbRSuMprIevHQI2.LengthMm,
				Width = fgcbYdGbRSuMprIevHQI2.WidthMm,
				Height = fgcbYdGbRSuMprIevHQI2.HeightMm,
				LeftSupportWidth = fgcbYdGbRSuMprIevHQI2.LeftSupportWidth,
				RightSupportWidth = fgcbYdGbRSuMprIevHQI2.RightSupportWidth,
				LeftSupportHeight = fgcbYdGbRSuMprIevHQI2.LeftSupportHeight,
				RightSupportHeight = fgcbYdGbRSuMprIevHQI2.RightSupportHeight,
				X1 = fgcbYdGbRSuMprIevHQI2.StartPointFeet.X * 0.3048,
				Y1 = fgcbYdGbRSuMprIevHQI2.StartPointFeet.Y * 0.3048,
				X2 = fgcbYdGbRSuMprIevHQI2.EndPointFeet.X * 0.3048,
				Y2 = fgcbYdGbRSuMprIevHQI2.EndPointFeet.Y * 0.3048
			});
		}
		beamConfigData.Spans = list;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int num2 = 0; num2 < count; num2++)
		{
			foreach (HtBeam femSegment in tEVBk5Gb89e7Wet6HiBW_0.Spans[num2].FemSegments)
			{
				dictionary[femSegment.Id] = num2;
			}
		}
		beamConfigData.ManualSpanMap = dictionary;
		List<SecondaryBeamInfo> list2 = new List<SecondaryBeamInfo>();
		if (tEVBk5Gb89e7Wet6HiBW_0.SecondaryBeams != null)
		{
			foreach (SecondaryBeamInfo secondaryBeam in tEVBk5Gb89e7Wet6HiBW_0.SecondaryBeams)
			{
				list2.Add(new SecondaryBeamInfo
				{
					Element = secondaryBeam.Element,
					CenterParam = secondaryBeam.CenterParam,
					Width = ((secondaryBeam.Width > 10.0) ? secondaryBeam.Width : Math.Round(secondaryBeam.Width * 304.8, 0)),
					Height = ((secondaryBeam.Height > 10.0) ? secondaryBeam.Height : Math.Round(secondaryBeam.Height * 304.8, 0)),
					Mark = secondaryBeam.Mark
				});
			}
		}
		foreach (SecondaryBeamInfo UH5GvrhGbYp in XCkN7QICwBN(tEVBk5Gb89e7Wet6HiBW_0, yju4XAN5B8vaWQyoLta7_0))
		{
			if (!list2.Any((SecondaryBeamInfo x) => Math.Abs(x.CenterParam - UH5GvrhGbYp.CenterParam) < 0.5))
			{
				list2.Add(UH5GvrhGbYp);
			}
		}
		beamConfigData.SecondaryBeams = list2;
		List<RebarSetModel> list3 = new List<RebarSetModel>();
		eNTN7wAcogL(tEVBk5Gb89e7Wet6HiBW_0, bool_0: true, out var int_, out var string_);
		RebarSetModel rebarSetModel = new RebarSetModel
		{
			Type = BeamRebarType.TopMain,
			LayerIndex = 1,
			Quantity = int_,
			Diameter = string_,
			StartSupportIndex = 0,
			EndSupportIndex = count,
			IsAutoAnchor = true,
			ExpansionMode = 0
		};
		rebarSetModel.UpdateName();
		list3.Add(rebarSetModel);
		eNTN7wAcogL(tEVBk5Gb89e7Wet6HiBW_0, bool_0: false, out var int_2, out var string_2);
		RebarSetModel rebarSetModel2 = new RebarSetModel
		{
			Type = BeamRebarType.BottomMain,
			LayerIndex = 1,
			Quantity = int_2,
			Diameter = string_2,
			StartSupportIndex = 0,
			EndSupportIndex = count,
			IsAutoAnchor = true,
			ExpansionMode = 0
		};
		rebarSetModel2.UpdateName();
		list3.Add(rebarSetModel2);
		if (tEVBk5Gb89e7Wet6HiBW_0.Spans[0].FemSegments.Count > 0)
		{
			HtBeam htBeam = tEVBk5Gb89e7Wet6HiBW_0.Spans[0].FemSegments.First();
			foreach (i2ZFD8GbAP8OBQaxhob3 item in DZMN7yeSAu8(double_0: (tEVBk5Gb89e7Wet6HiBW_0.Spans[0].WidthMm <= 0.0) ? 220.0 : tEVBk5Gb89e7Wet6HiBW_0.Spans[0].WidthMm, string_0: htBeam.RebarTopLeft, int_0: int_))
			{
				if (item.Qty > 0)
				{
					double anchorRight = Math.Round(Math.Max(100.0, tEVBk5Gb89e7Wet6HiBW_0.Spans[0].LengthMm - tEVBk5Gb89e7Wet6HiBW_0.Spans[0].LeftSupportWidth / 2.0 - tEVBk5Gb89e7Wet6HiBW_0.Spans[0].RightSupportWidth / 2.0) / 4.0 / 50.0) * 50.0;
					RebarSetModel rebarSetModel3 = new RebarSetModel
					{
						Type = BeamRebarType.TopAdd,
						LayerIndex = item.LayerIndex,
						Quantity = item.Qty,
						Diameter = item.Diameter,
						StartSupportIndex = 0,
						EndSupportIndex = 0,
						AnchorRight = anchorRight,
						IsAutoAnchor = true
					};
					rebarSetModel3.UpdateName();
					list3.Add(rebarSetModel3);
				}
			}
		}
		for (int num3 = 1; num3 < count; num3++)
		{
			fgcbYdGbRSuMprIevHQI fgcbYdGbRSuMprIevHQI3 = tEVBk5Gb89e7Wet6HiBW_0.Spans[num3 - 1];
			fgcbYdGbRSuMprIevHQI fgcbYdGbRSuMprIevHQI4 = tEVBk5Gb89e7Wet6HiBW_0.Spans[num3];
			double double_ = Math.Min((fgcbYdGbRSuMprIevHQI3.WidthMm <= 0.0) ? 220.0 : fgcbYdGbRSuMprIevHQI3.WidthMm, (fgcbYdGbRSuMprIevHQI4.WidthMm <= 0.0) ? 220.0 : fgcbYdGbRSuMprIevHQI4.WidthMm);
			List<i2ZFD8GbAP8OBQaxhob3> list4 = ((fgcbYdGbRSuMprIevHQI4.FemSegments.Count <= 0) ? new List<i2ZFD8GbAP8OBQaxhob3>() : DZMN7yeSAu8(fgcbYdGbRSuMprIevHQI4.FemSegments.First().RebarTopLeft, int_, double_));
			List<i2ZFD8GbAP8OBQaxhob3> list5 = ((fgcbYdGbRSuMprIevHQI3.FemSegments.Count <= 0) ? new List<i2ZFD8GbAP8OBQaxhob3>() : DZMN7yeSAu8(fgcbYdGbRSuMprIevHQI3.FemSegments.Last().RebarTopRight, int_, double_));
			List<i2ZFD8GbAP8OBQaxhob3> list6 = list4;
			if (list5.Count <= list4.Count)
			{
				if (list5.Count == list4.Count && list5.Count > 0)
				{
					int num4 = list4.Sum((i2ZFD8GbAP8OBQaxhob3 b) => b.Qty);
					if (list5.Sum((i2ZFD8GbAP8OBQaxhob3 b) => b.Qty) > num4)
					{
						list6 = list5;
					}
				}
			}
			else
			{
				list6 = list5;
			}
			if (list6.Count == 0 && list4.Count > 0)
			{
				list6 = list4;
			}
			foreach (i2ZFD8GbAP8OBQaxhob3 item2 in list6)
			{
				if (item2.Qty > 0)
				{
					double num5 = Math.Max(100.0, fgcbYdGbRSuMprIevHQI3.LengthMm - fgcbYdGbRSuMprIevHQI3.LeftSupportWidth / 2.0 - fgcbYdGbRSuMprIevHQI3.RightSupportWidth / 2.0);
					double num6 = Math.Max(100.0, fgcbYdGbRSuMprIevHQI4.LengthMm - fgcbYdGbRSuMprIevHQI4.LeftSupportWidth / 2.0 - fgcbYdGbRSuMprIevHQI4.RightSupportWidth / 2.0);
					double anchorLeft = Math.Round(num5 / 4.0 / 50.0) * 50.0;
					double anchorRight2 = Math.Round(num6 / 4.0 / 50.0) * 50.0;
					RebarSetModel rebarSetModel4 = new RebarSetModel
					{
						Type = BeamRebarType.TopAdd,
						LayerIndex = item2.LayerIndex,
						Quantity = item2.Qty,
						Diameter = item2.Diameter,
						StartSupportIndex = num3,
						EndSupportIndex = num3,
						AnchorLeft = anchorLeft,
						AnchorRight = anchorRight2,
						IsAutoAnchor = true
					};
					rebarSetModel4.UpdateName();
					list3.Add(rebarSetModel4);
				}
			}
		}
		if (tEVBk5Gb89e7Wet6HiBW_0.Spans[count - 1].FemSegments.Count > 0)
		{
			HtBeam htBeam2 = tEVBk5Gb89e7Wet6HiBW_0.Spans[count - 1].FemSegments.Last();
			foreach (i2ZFD8GbAP8OBQaxhob3 item3 in DZMN7yeSAu8(double_0: (tEVBk5Gb89e7Wet6HiBW_0.Spans[count - 1].WidthMm <= 0.0) ? 220.0 : tEVBk5Gb89e7Wet6HiBW_0.Spans[count - 1].WidthMm, string_0: htBeam2.RebarTopRight, int_0: int_))
			{
				if (item3.Qty > 0)
				{
					double anchorLeft2 = Math.Round(Math.Max(100.0, tEVBk5Gb89e7Wet6HiBW_0.Spans[count - 1].LengthMm - tEVBk5Gb89e7Wet6HiBW_0.Spans[count - 1].LeftSupportWidth / 2.0 - tEVBk5Gb89e7Wet6HiBW_0.Spans[count - 1].RightSupportWidth / 2.0) / 4.0 / 50.0) * 50.0;
					RebarSetModel rebarSetModel5 = new RebarSetModel
					{
						Type = BeamRebarType.TopAdd,
						LayerIndex = item3.LayerIndex,
						Quantity = item3.Qty,
						Diameter = item3.Diameter,
						StartSupportIndex = count,
						EndSupportIndex = count,
						AnchorLeft = anchorLeft2,
						IsAutoAnchor = true
					};
					rebarSetModel5.UpdateName();
					list3.Add(rebarSetModel5);
				}
			}
		}
		for (int num7 = 0; num7 < count; num7++)
		{
			fgcbYdGbRSuMprIevHQI fgcbYdGbRSuMprIevHQI5 = tEVBk5Gb89e7Wet6HiBW_0.Spans[num7];
			if (fgcbYdGbRSuMprIevHQI5.FemSegments.Count == 0)
			{
				continue;
			}
			double double_2 = ((fgcbYdGbRSuMprIevHQI5.WidthMm <= 0.0) ? 220.0 : fgcbYdGbRSuMprIevHQI5.WidthMm);
			List<i2ZFD8GbAP8OBQaxhob3> list7 = new List<i2ZFD8GbAP8OBQaxhob3>();
			int num8 = 0;
			foreach (HtBeam femSegment2 in fgcbYdGbRSuMprIevHQI5.FemSegments)
			{
				List<i2ZFD8GbAP8OBQaxhob3> list8 = DZMN7yeSAu8(femSegment2.RebarBottomMid, int_2, double_2);
				int num9 = list8.Sum((i2ZFD8GbAP8OBQaxhob3 b) => b.Qty);
				if (list8.Count > list7.Count || (list8.Count == list7.Count && num9 > num8))
				{
					list7 = list8;
					num8 = num9;
				}
			}
			for (int num10 = 0; num10 < fgcbYdGbRSuMprIevHQI5.FemSegments.Count - 1; num10++)
			{
				string[] array = new string[2]
				{
					fgcbYdGbRSuMprIevHQI5.FemSegments[num10].RebarBottomRight,
					fgcbYdGbRSuMprIevHQI5.FemSegments[num10 + 1].RebarBottomLeft
				};
				foreach (string text in array)
				{
					if (!string.IsNullOrWhiteSpace(text))
					{
						List<i2ZFD8GbAP8OBQaxhob3> list9 = DZMN7yeSAu8(text, int_2, double_2);
						int num12 = list9.Sum((i2ZFD8GbAP8OBQaxhob3 b) => b.Qty);
						if (list9.Count > list7.Count || (list9.Count == list7.Count && num12 > num8))
						{
							list7 = list9;
							num8 = num12;
						}
					}
				}
			}
			foreach (i2ZFD8GbAP8OBQaxhob3 item4 in list7)
			{
				if (item4.Qty > 0)
				{
					double num13 = Math.Max(100.0, fgcbYdGbRSuMprIevHQI5.LengthMm - fgcbYdGbRSuMprIevHQI5.LeftSupportWidth / 2.0 - fgcbYdGbRSuMprIevHQI5.RightSupportWidth / 2.0);
					double anchorLeft3 = Math.Round(num13 * 0.15 / 50.0) * 50.0;
					double anchorRight3 = Math.Round(num13 * 0.15 / 50.0) * 50.0;
					RebarSetModel rebarSetModel6 = new RebarSetModel
					{
						Type = BeamRebarType.BottomAdd,
						LayerIndex = item4.LayerIndex,
						Quantity = item4.Qty,
						Diameter = item4.Diameter,
						StartSupportIndex = num7,
						EndSupportIndex = num7 + 1,
						AnchorLeft = anchorLeft3,
						AnchorRight = anchorRight3,
						IsAutoAnchor = true
					};
					rebarSetModel6.UpdateName();
					list3.Add(rebarSetModel6);
				}
			}
		}
		List<BeamStructuralStirrupModel> list10 = new List<BeamStructuralStirrupModel>();
		for (int num14 = 0; num14 < count; num14++)
		{
			fgcbYdGbRSuMprIevHQI fgcbYdGbRSuMprIevHQI6 = tEVBk5Gb89e7Wet6HiBW_0.Spans[num14];
			string diameter = "D8";
			double num15 = 100.0;
			double num16 = 200.0;
			if (fgcbYdGbRSuMprIevHQI6.FemSegments.Count > 0)
			{
				foreach (HtBeam femSegment3 in fgcbYdGbRSuMprIevHQI6.FemSegments)
				{
					C3cN78DqZxy(femSegment3.RebarStirrupLeft, femSegment3.RebarStirrupMid, out var string_3, out var double_3, out var double_4);
					diameter = string_3;
					if (double_3 > 0.0 && double_3 < num15)
					{
						num15 = double_3;
					}
					if (double_4 > 0.0 && double_4 < num16)
					{
						num16 = double_4;
					}
				}
			}
			RebarSetModel rebarSetModel7 = new RebarSetModel
			{
				Type = BeamRebarType.Stirrup,
				Diameter = diameter,
				StirrupDist = StirrupDistributionType.Files3Zone,
				SpacingSupport = num15,
				SpacingCenter = num16,
				StartSupportIndex = num14,
				EndSupportIndex = num14 + 1
			};
			rebarSetModel7.UpdateName();
			list3.Add(rebarSetModel7);
			list10.Add(new BeamStructuralStirrupModel
			{
				SpanIndex = num14,
				SpanName = $"Span {num14 + 1}",
				Diameter = diameter,
				SpacingSupport = num15,
				SpacingCenter = num16,
				DistributionType = StirrupDistributionType.Files3Zone
			});
		}
		beamConfigData.RebarSets = list3;
		beamConfigData.StructuralStirrups = list10;
		return beamConfigData;
	}

	private static void eNTN7wAcogL(tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_0, bool bool_0, out int int_0, out string string_0)
	{
		int_0 = 2;
		string_0 = "D16";
		int num = 16;
		int num2 = 2;
		foreach (fgcbYdGbRSuMprIevHQI span in tEVBk5Gb89e7Wet6HiBW_0.Spans)
		{
			foreach (HtBeam femSegment in span.FemSegments)
			{
				string string_1;
				if (bool_0)
				{
					string_1 = ((!string.IsNullOrEmpty(femSegment.RebarTopMid)) ? femSegment.RebarTopMid : femSegment.RebarTopLeft);
				}
				else
				{
					string_1 = ((!string.IsNullOrEmpty(femSegment.RebarBottomMid)) ? femSegment.RebarBottomMid : femSegment.RebarBottomLeft);
				}
				(int, int, string) tuple = wbDN7IhXdTD(string_1);
				if (tuple.Item1 > num2)
				{
					(num2, _, _) = tuple;
				}
				if (tuple.Item2 > num)
				{
					num = tuple.Item2;
				}
			}
		}
		int_0 = Math.Max(2, num2);
		string_0 = $"D{num}";
	}

	private static List<SecondaryBeamInfo> XCkN7QICwBN(tEVBk5Gb89e7Wet6HiBW tEVBk5Gb89e7Wet6HiBW_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0)
	{
		List<SecondaryBeamInfo> list = new List<SecondaryBeamInfo>();
		if (tEVBk5Gb89e7Wet6HiBW_0.Spans.Count != 0)
		{
			XYZ originPointFeet = tEVBk5Gb89e7Wet6HiBW_0.OriginPointFeet;
			XYZ direction = tEVBk5Gb89e7Wet6HiBW_0.Direction;
			{
				foreach (HtBeam beam in yju4XAN5B8vaWQyoLta7_0.Beams)
				{
					if (beam.IsNullSection || beam.N1 == null || beam.N2 == null || beam.Dir == tEVBk5Gb89e7Wet6HiBW_0.Dir)
					{
						continue;
					}
					bool flag = uI7N76a1rgQ(beam.N1, originPointFeet, direction, out var double_);
					bool flag2 = uI7N76a1rgQ(beam.N2, originPointFeet, direction, out var double_2);
					if (flag | flag2)
					{
						double num = ((!flag) ? double_2 : double_);
						double y1JGv0RRl7q = num * 304.8;
						if (!tEVBk5Gb89e7Wet6HiBW_0.Spans.Any((fgcbYdGbRSuMprIevHQI s) => !(Math.Abs(y1JGv0RRl7q - s.StationStartM * 1000.0) >= 300.0) || Math.Abs(y1JGv0RRl7q - s.StationEndM * 1000.0) < 300.0) && y1JGv0RRl7q > 150.0)
						{
							list.Add(new SecondaryBeamInfo
							{
								CenterParam = num,
								Width = Math.Round(beam.Width * 1000.0, 0),
								Height = Math.Round(beam.Height * 1000.0, 0),
								Mark = (string.IsNullOrEmpty(beam.PhysicalMark) ? beam.Name : beam.PhysicalMark)
							});
						}
					}
				}
				return list;
			}
		}
		return list;
	}

	private static bool uI7N76a1rgQ(HtNode htNode_0, XYZ xyz_0, XYZ xyz_1, out double double_0)
	{
		double_0 = 0.0;
		if (htNode_0 != null)
		{
			XYZ xYZ = new XYZ(htNode_0.X / 0.3048, htNode_0.Y / 0.3048, htNode_0.Z / 0.3048) - xyz_0;
			double_0 = xYZ.DotProduct(xyz_1);
			return (xYZ - xyz_1 * double_0).GetLength() * 304.8 <= 150.0;
		}
		return false;
	}

	public static double eBwN7rewNPM(object object_1)
	{
		if (object_1 is FamilyInstance { Symbol: var symbol } familyInstance)
		{
			double num = OkmN72imuNw(symbol, "b", "Width", "B", "b_beam");
			if (num <= 0.0)
			{
				num = KVMN7fspI7C(symbol, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH);
			}
			if (!(num > 0.0))
			{
				num = OkmN72imuNw(familyInstance, "b", "Width", "B");
			}
			if (num > 0.0)
			{
				return num;
			}
		}
		return 220.0;
	}

	public static double ehWN7Xgx4Ty(object object_1)
	{
		if (object_1 is FamilyInstance { Symbol: var symbol } familyInstance)
		{
			double num = OkmN72imuNw(symbol, "h", "Height", "H", "h_beam");
			if (!(num > 0.0))
			{
				num = KVMN7fspI7C(symbol, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT);
			}
			if (!(num > 0.0))
			{
				num = OkmN72imuNw(familyInstance, "h", "Height", "H");
			}
			if (!(num <= 0.0))
			{
				return num;
			}
		}
		return 400.0;
	}

	public static void RimN70tYMGc(Element element_0, Curve curve_0, double double_0, out XYZ xyz_0, out XYZ xyz_1, out double double_1)
	{
		XYZ endPoint = curve_0.GetEndPoint(0);
		XYZ endPoint2 = curve_0.GetEndPoint(1);
		xyz_0 = endPoint;
		xyz_1 = endPoint2;
		double_1 = 0.0;
		XYZ xYZ = endPoint2 - endPoint;
		double length = xYZ.GetLength();
		if (!(length >= 0.001))
		{
			return;
		}
		XYZ xYZ2 = xYZ / length;
		XYZ xYZ3 = new XYZ(0.0 - xYZ2.Y, xYZ2.X, 0.0);
		Solid solid = null;
		try
		{
			using Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Fine,
				ComputeReferences = false
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (geometryElement != null)
			{
				foreach (GeometryObject item in geometryElement)
				{
					if (item is Solid { Volume: not (<=0.0001) } solid2)
					{
						if (solid == null || solid2.Volume > solid.Volume)
						{
							solid = solid2;
						}
					}
					else
					{
						if (!(item is GeometryInstance geometryInstance))
						{
							continue;
						}
						GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
						if (!(instanceGeometry != null))
						{
							continue;
						}
						foreach (GeometryObject item2 in instanceGeometry)
						{
							if (item2 is Solid { Volume: >0.0001 } solid3 && (solid == null || solid3.Volume > solid.Volume))
							{
								solid = solid3;
							}
						}
					}
				}
			}
		}
		catch
		{
		}
		if (!(solid != null) || solid.Volume <= 0.0001)
		{
			double num = ((double_0 <= 0.0) ? 0.22 : double_0) / 0.3048;
			int num2 = element_0.get_Parameter(BuiltInParameter.Y_JUSTIFICATION)?.AsInteger() ?? 1;
			if (num2 != 0)
			{
				if (num2 == 3)
				{
					double_1 = (0.0 - num) * 0.5;
				}
			}
			else
			{
				double_1 = num * 0.5;
			}
			double num3 = element_0.get_Parameter(BuiltInParameter.Y_OFFSET_VALUE)?.AsDouble() ?? 0.0;
			double_1 += num3;
		}
		else
		{
			XYZ xYZ4 = solid.ComputeCentroid();
			double_1 = (xYZ4 - endPoint).DotProduct(xYZ3);
		}
		xyz_0 = endPoint + xYZ3 * double_1;
		xyz_1 = endPoint2 + xYZ3 * double_1;
	}

	private static double OkmN72imuNw(Element element_0, params string[] paramNames)
	{
		if (element_0 == null)
		{
			return 0.0;
		}
		int num = 0;
		Parameter parameter;
		while (true)
		{
			if (num < paramNames.Length)
			{
				string name = paramNames[num];
				parameter = element_0.LookupParameter(name);
				if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
				{
					break;
				}
				num++;
				continue;
			}
			return 0.0;
		}
		double num2 = parameter.AsDouble();
		if (num2 > 0.0)
		{
			return num2 * 304.8;
		}
		return 0.0;
	}

	private static double KVMN7fspI7C(Element element_0, BuiltInParameter builtInParameter_0)
	{
		if (element_0 == null)
		{
			return 0.0;
		}
		Parameter parameter = element_0.get_Parameter(builtInParameter_0);
		if (parameter == null || !parameter.HasValue || parameter.StorageType != StorageType.Double)
		{
			return 0.0;
		}
		double num = parameter.AsDouble();
		if (num > 0.0)
		{
			return num * 304.8;
		}
		return 0.0;
	}

	private static (int, int, string) wbDN7IhXdTD(string string_0)
	{
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			Match match = Regex.Match(string_0.Split('+')[0].Trim(), "(\\d+)\\s*[dDøØ]\\s*(\\d+)");
			if (!match.Success)
			{
				return (2, 16, "D16");
			}
			int item = int.Parse(match.Groups[1].Value);
			int num = int.Parse(match.Groups[2].Value);
			return (item, num, $"D{num}");
		}
		return (2, 16, "D16");
	}

	private static List<i2ZFD8GbAP8OBQaxhob3> DZMN7yeSAu8(string string_0, int int_0, double double_0)
	{
		List<i2ZFD8GbAP8OBQaxhob3> list = new List<i2ZFD8GbAP8OBQaxhob3>();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Split(new char[1] { '+' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length > 1)
			{
				int num = 2;
				Match match = Regex.Match(array[0].Trim(), "(\\d+)\\s*[dDøØ]\\s*(\\d+)");
				if (match.Success)
				{
					num = int.Parse(match.Groups[1].Value);
				}
				if (array.Length != 2)
				{
					if (array.Length != 3)
					{
						for (int i = 1; i < array.Length; i++)
						{
							Match match2 = Regex.Match(array[i].Trim(), "(\\d+)\\s*[dDøØ]\\s*(\\d+)");
							if (match2.Success)
							{
								int num2 = int.Parse(match2.Groups[1].Value);
								int value = int.Parse(match2.Groups[2].Value);
								if (num2 > 0)
								{
									list.Add(new i2ZFD8GbAP8OBQaxhob3
									{
										Qty = num2,
										Diameter = $"D{value}",
										LayerIndex = i
									});
								}
							}
						}
					}
					else
					{
						Match match3 = Regex.Match(array[1].Trim(), "(\\d+)\\s*[dDøØ]\\s*(\\d+)");
						int num3 = 0;
						int value2 = 0;
						if (match3.Success)
						{
							num3 = int.Parse(match3.Groups[1].Value);
							value2 = int.Parse(match3.Groups[2].Value);
						}
						int num4 = ((num < 3 && (num3 < 2 || !(double_0 <= 250.0)) && (num + num3 <= 3 || !(double_0 <= 250.0))) ? 1 : 2);
						if (num3 > 0)
						{
							list.Add(new i2ZFD8GbAP8OBQaxhob3
							{
								Qty = num3,
								Diameter = $"D{value2}",
								LayerIndex = num4
							});
						}
						Match match4 = Regex.Match(array[2].Trim(), "(\\d+)\\s*[dDøØ]\\s*(\\d+)");
						if (match4.Success)
						{
							int num5 = int.Parse(match4.Groups[1].Value);
							int value3 = int.Parse(match4.Groups[2].Value);
							if (num5 > 0)
							{
								list.Add(new i2ZFD8GbAP8OBQaxhob3
								{
									Qty = num5,
									Diameter = $"D{value3}",
									LayerIndex = num4 + 1
								});
							}
						}
					}
				}
				else
				{
					Match match5 = Regex.Match(array[1].Trim(), "(\\d+)\\s*[dDøØ]\\s*(\\d+)");
					if (match5.Success)
					{
						int num6 = int.Parse(match5.Groups[1].Value);
						int value4 = int.Parse(match5.Groups[2].Value);
						if (num6 > 0)
						{
							int layerIndex = ((num <= 2) ? ((num6 == 1) ? 1 : 2) : 2);
							list.Add(new i2ZFD8GbAP8OBQaxhob3
							{
								Qty = num6,
								Diameter = $"D{value4}",
								LayerIndex = layerIndex
							});
						}
					}
				}
				return list;
			}
			return list;
		}
		return list;
	}

	private static List<(int, string)> epRN7SEarwH(string string_0)
	{
		List<(int, string)> list = new List<(int, string)>();
		if (!string.IsNullOrWhiteSpace(string_0))
		{
			string[] array = string_0.Split('+');
			for (int i = 1; i < array.Length; i++)
			{
				Match match = Regex.Match(array[i].Trim(), "(\\d+)\\s*[dDøØ]\\s*(\\d+)");
				if (match.Success)
				{
					int item = int.Parse(match.Groups[1].Value);
					int value = int.Parse(match.Groups[2].Value);
					list.Add((item, $"D{value}"));
				}
			}
			return list;
		}
		return list;
	}

	private static int WfDN7WQ3Ko4(int int_0, int int_1, double double_0)
	{
		if (int_1 >= 2 || double_0 <= 250.0 || int_0 + int_1 > 3)
		{
			return 2;
		}
		return 1;
	}

	private static void C3cN78DqZxy(string string_0, object object_1, out string string_1, out double double_0, out double double_1)
	{
		string_1 = "D8";
		double_0 = 100.0;
		double_1 = 200.0;
		string text = (string)(string.IsNullOrEmpty(string_0) ? object_1 : string_0);
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		Match match = Regex.Match(text, "[φdDøØ](\\d+)");
		if (match.Success)
		{
			string_1 = "D" + match.Groups[1].Value;
		}
		Match match2 = Regex.Match(text, "a(\\d+)(?:/(\\d+))?");
		if (match2.Success)
		{
			double.TryParse(match2.Groups[1].Value, out double_0);
			if (match2.Groups[2].Success)
			{
				double.TryParse(match2.Groups[2].Value, out double_1);
			}
			else
			{
				double_1 = double_0 * 2.0;
			}
		}
	}

	private static void F76N75N0WDk(Document document_0, HtFemEngine yju4XAN5B8vaWQyoLta7_0, AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0, out int int_0, List<string> list_0)
	{
		int_0 = 0;
		List<HtColumn> list = yju4XAN5B8vaWQyoLta7_0.Columns.Where((HtColumn c) => !(c.Width <= 0.0) && c.Height > 0.0).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (HtColumn LEMGvfIinvC in list)
		{
			try
			{
				Element element = O7lN77JQTcU(document_0, LEMGvfIinvC.PhysicalId, LEMGvfIinvC.RevitId, analyticalToPhysicalAssociationManager_0);
				if (element == null || !element.IsValidObject)
				{
					continue;
				}
				HtLevel? htLevel = yju4XAN5B8vaWQyoLta7_0.Levels.FirstOrDefault((HtLevel l) => l.StoryIndex == LEMGvfIinvC.Story);
				object obj;
				if (htLevel != null)
				{
					obj = htLevel.Name;
					if (obj != null)
					{
						goto IL_00a0;
					}
				}
				else
				{
					obj = null;
				}
				obj = $"Tang {LEMGvfIinvC.Story}";
				goto IL_00a0;
				IL_00a0:
				string etabsStory = (string)obj;
				(int, int) tuple = xnYN71joErJ(element, LEMGvfIinvC);
				int item = tuple.Item1;
				int item2 = tuple.Item2;
				int value = ((LEMGvfIinvC.RebarDiameter <= 0) ? 18 : LEMGvfIinvC.RebarDiameter);
				string text = $"D{value}";
				HtStorageService.Column.b1c3hgb5CE6(element, new HtStorageService.SKWoba3hhk9OdlQQaYOD
				{
					EtabsStory = etabsStory,
					EtabsLabel = (string.IsNullOrEmpty(LEMGvfIinvC.GroupName) ? LEMGvfIinvC.Name : LEMGvfIinvC.GroupName),
					QuantityB = item,
					QuantityH = item2,
					RebarDiameter = text,
					StirrupDiameter = $"d{((LEMGvfIinvC.StirrupDiameter <= 0) ? 8 : LEMGvfIinvC.StirrupDiameter)}",
					StirrupSpacing = ((LEMGvfIinvC.StirrupSpacingSpan <= 0) ? 200 : LEMGvfIinvC.StirrupSpacingSpan),
					StirrupSupportA = ((LEMGvfIinvC.StirrupSpacingSupport <= 0) ? 100 : LEMGvfIinvC.StirrupSpacingSupport),
					ForceN = LEMGvfIinvC.N,
					ForceMx = LEMGvfIinvC.M3_top,
					ForceMy = LEMGvfIinvC.M2_top,
					SafetyFactor = ((LEMGvfIinvC.SafetyFactor <= 0.0) ? 1.0 : LEMGvfIinvC.SafetyFactor),
					Status = "Designed"
				});
				LwdN7ucxxic(element, "HT_Cot_ThepChu_B", $"{item}{text}");
				LwdN7ucxxic(element, "HT_Cot_ThepChu_H", $"{item2}{text}");
				string string_;
				if (string.IsNullOrEmpty(LEMGvfIinvC.StirrupAsw))
				{
					string_ = "d8a100/200";
				}
				else
				{
					string_ = ((LEMGvfIinvC.StirrupBranches <= 2) ? $"d{((LEMGvfIinvC.StirrupDiameter <= 0) ? 8 : LEMGvfIinvC.StirrupDiameter)}a{((LEMGvfIinvC.StirrupSpacingSupport <= 0) ? 100 : LEMGvfIinvC.StirrupSpacingSupport)}/{((LEMGvfIinvC.StirrupSpacingSpan <= 0) ? 200 : LEMGvfIinvC.StirrupSpacingSpan)}" : $"{LEMGvfIinvC.StirrupBranches}d{((LEMGvfIinvC.StirrupDiameter <= 0) ? 8 : LEMGvfIinvC.StirrupDiameter)}a{((LEMGvfIinvC.StirrupSpacingSupport <= 0) ? 100 : LEMGvfIinvC.StirrupSpacingSupport)}/{((LEMGvfIinvC.StirrupSpacingSpan <= 0) ? 200 : LEMGvfIinvC.StirrupSpacingSpan)}");
				}
				LwdN7ucxxic(element, "HT_Cot_ThepDai_Chinh", string_);
				LwdN7ucxxic(element, "HT_Cot_NoiLuc_N", $"{LEMGvfIinvC.N:F1} kN");
				LwdN7ucxxic(element, "HT_Cot_NoiLuc_Mx", $"{LEMGvfIinvC.M3_top:F1} kNm");
				LwdN7ucxxic(element, "HT_Cot_NoiLuc_My", $"{LEMGvfIinvC.M2_top:F1} kNm");
				LwdN7ucxxic(element, "HT_Cot_HamLuong", $"{LEMGvfIinvC.SteelRatio:F2}%");
				LwdN7ucxxic(element, "HT_Cot_HeSo_FS", $"{LEMGvfIinvC.SafetyFactor:F2}");
				LwdN7ucxxic(element, "HT_Cot_Nhan_Etabs", $"{(string.IsNullOrEmpty(LEMGvfIinvC.GroupName) ? LEMGvfIinvC.Name : LEMGvfIinvC.GroupName)} ({LEMGvfIinvC.TotalRebarBars}d{value})");
				string value2 = (string.IsNullOrWhiteSpace(LEMGvfIinvC.GroupName) ? LEMGvfIinvC.Name : LEMGvfIinvC.GroupName);
				if (!string.IsNullOrEmpty(value2))
				{
					Parameter parameter = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					if (parameter != null && !parameter.IsReadOnly)
					{
						parameter.Set(value2);
					}
				}
				int_0++;
			}
			catch (Exception ex)
			{
				list_0.Add($"Cot {LEMGvfIinvC.Name} ({LEMGvfIinvC.Story}): {ex.Message}");
			}
		}
	}

	private static void LwdN7ucxxic(Element element_0, string string_0, string string_1)
	{
		if (element_0 != null)
		{
			Parameter parameter = element_0.LookupParameter(string_0);
			if (parameter != null && !parameter.IsReadOnly && parameter.StorageType == StorageType.String)
			{
				parameter.Set(string_1 ?? "");
			}
		}
	}

	private static (int, int) xnYN71joErJ(object object_1, HtColumn htColumn_0)
	{
		int num = Math.Max(2, htColumn_0.RebarNy);
		int num2 = Math.Max(2, htColumn_0.RebarNx);
		if (object_1 is FamilyInstance familyInstance)
		{
			double num3 = 0.0;
			double num4 = 0.0;
			if (familyInstance.Document.GetElement(familyInstance.GetTypeId()) is ElementType elementType)
			{
				foreach (Parameter parameter3 in elementType.Parameters)
				{
					string text = parameter3.Definition.Name.ToLower();
					if (num3 == 0.0)
					{
						switch (text)
						{
						case "b":
						case "width":
						case "rộng":
						case "b bề rộng":
							num3 = parameter3.AsDouble() * 304.8;
							break;
						}
					}
					if (num4 == 0.0)
					{
						switch (text)
						{
						case "h":
						case "depth":
						case "sâu":
						case "length":
						case "h chiều cao":
							num4 = parameter3.AsDouble() * 304.8;
							break;
						}
					}
				}
			}
			if (num3 == 0.0 || num4 == 0.0)
			{
				foreach (Parameter parameter4 in familyInstance.Parameters)
				{
					string text2 = parameter4.Definition.Name.ToLower();
					if (num3 == 0.0)
					{
						switch (text2)
						{
						case "b":
						case "width":
						case "rộng":
							num3 = parameter4.AsDouble() * 304.8;
							break;
						}
					}
					if (num4 == 0.0)
					{
						switch (text2)
						{
						case "h":
						case "depth":
						case "sâu":
						case "length":
							num4 = parameter4.AsDouble() * 304.8;
							break;
						}
					}
				}
			}
			double num5 = ((htColumn_0.B <= 0.0) ? (htColumn_0.Width * 1000.0) : htColumn_0.B);
			double num6 = ((htColumn_0.H <= 0.0) ? (htColumn_0.Height * 1000.0) : htColumn_0.H);
			if (!(num3 <= 0.0) && num4 > 0.0 && Math.Abs(num5 - num6) > 10.0)
			{
				if (Math.Abs(num6 - num3) >= Math.Abs(num5 - num3))
				{
					return (num, num2);
				}
				return (num2, num);
			}
			if (familyInstance.Location is LocationPoint { Rotation: var num7 })
			{
				while (num7 > Math.PI)
				{
					num7 -= Math.PI * 2.0;
				}
				for (; num7 < -Math.PI; num7 += Math.PI * 2.0)
				{
				}
				if (Math.Abs(Math.Abs(num7) - Math.PI / 2.0) < 0.25)
				{
					return (num2, num);
				}
			}
		}
		return (num, num2);
	}

	private static Element O7lN77JQTcU(Document document_0, int int_0, int int_1, AnalyticalToPhysicalAssociationManager analyticalToPhysicalAssociationManager_0)
	{
		if (document_0 != null)
		{
			try
			{
				if (int_0 > 0)
				{
					Element element = document_0.GetElement(ElementIdCompat.KSInAEUoaV8(int_0));
					if (element != null && element.IsValidObject)
					{
						return element;
					}
				}
			}
			catch
			{
			}
			try
			{
				if (int_1 > 0 && analyticalToPhysicalAssociationManager_0 != null)
				{
					ISet<ElementId> associatedElementIds = analyticalToPhysicalAssociationManager_0.GetAssociatedElementIds(ElementIdCompat.KSInAEUoaV8(int_1));
					if (associatedElementIds != null && associatedElementIds.Count > 0)
					{
						Element element2 = document_0.GetElement(associatedElementIds.First());
						if (element2 != null && element2.IsValidObject)
						{
							return element2;
						}
					}
				}
			}
			catch
			{
			}
			return null;
		}
		return null;
	}

	internal static bool EaYwPw6Yql2tktRf4k6c()
	{
		return AcHg8P6YOfTnXAmVGPhn == null;
	}
}

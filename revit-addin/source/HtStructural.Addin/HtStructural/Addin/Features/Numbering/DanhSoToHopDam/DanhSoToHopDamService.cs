using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.Numbering.DanhSoToHopDam;

using Parameter = Autodesk.Revit.DB.Parameter;

public class DanhSoToHopDamService
{
	public class bYym2ZPnQBiFPnpQZ6V2
	{
		[CompilerGenerated]
		private ElementId Ys1Pn6Psmuw;

		[CompilerGenerated]
		private BoundingBoxXYZ CMoPnrUyEpX;

		[CompilerGenerated]
		private Curve QGbPnXpsglA;

		[CompilerGenerated]
		private XYZ onTPn0fxAeV;

		internal static object yoQNRcXpIVvdVQstP3FU;

		public ElementId Id
		{
			[CompilerGenerated]
			get
			{
				return Ys1Pn6Psmuw;
			}
			[CompilerGenerated]
			set
			{
				Ys1Pn6Psmuw = value;
			}
		}

		public BoundingBoxXYZ BBox
		{
			[CompilerGenerated]
			get
			{
				return CMoPnrUyEpX;
			}
			[CompilerGenerated]
			set
			{
				CMoPnrUyEpX = value;
			}
		}

		public Curve LocationCurve
		{
			[CompilerGenerated]
			get
			{
				return QGbPnXpsglA;
			}
			[CompilerGenerated]
			set
			{
				QGbPnXpsglA = value;
			}
		}

		public XYZ LocationPoint
		{
			[CompilerGenerated]
			get
			{
				return onTPn0fxAeV;
			}
			[CompilerGenerated]
			set
			{
				onTPn0fxAeV = value;
			}
		}

		internal static bool rR2Z7nXpyd1IF65ZiUgq()
		{
			return yoQNRcXpIVvdVQstP3FU == null;
		}
	}

	public class q8xCeXPn24InB9ujLyqo
	{
		[CompilerGenerated]
		private FamilyInstance ycnPnfwH2At;

		[CompilerGenerated]
		private string rhaPnIEp3qk = "";

		[CompilerGenerated]
		private double vYmPnyMurtx;

		[CompilerGenerated]
		private double DXQPnS3j16y;

		[CompilerGenerated]
		private double RHIPnWfsU8X;

		[CompilerGenerated]
		private XYZ vN0Pn8ORC0p = new XYZ();

		[CompilerGenerated]
		private XYZ W5IPn5gFsVC = new XYZ();

		private static object zeVy2hXpWMslPdcmJ5nY;

		public FamilyInstance Instance
		{
			[CompilerGenerated]
			get
			{
				return ycnPnfwH2At;
			}
			[CompilerGenerated]
			set
			{
				ycnPnfwH2At = value;
			}
		}

		public string SectionName
		{
			[CompilerGenerated]
			get
			{
				return rhaPnIEp3qk;
			}
			[CompilerGenerated]
			set
			{
				rhaPnIEp3qk = value;
			}
		}

		public double BaseLength
		{
			[CompilerGenerated]
			get
			{
				return vYmPnyMurtx;
			}
			[CompilerGenerated]
			set
			{
				vYmPnyMurtx = value;
			}
		}

		public double CutLength
		{
			[CompilerGenerated]
			get
			{
				return DXQPnS3j16y;
			}
			[CompilerGenerated]
			set
			{
				DXQPnS3j16y = value;
			}
		}

		public double Volume
		{
			[CompilerGenerated]
			get
			{
				return RHIPnWfsU8X;
			}
			[CompilerGenerated]
			set
			{
				RHIPnWfsU8X = value;
			}
		}

		public XYZ P0
		{
			[CompilerGenerated]
			get
			{
				return vN0Pn8ORC0p;
			}
			[CompilerGenerated]
			set
			{
				vN0Pn8ORC0p = value;
			}
		}

		public XYZ P1
		{
			[CompilerGenerated]
			get
			{
				return W5IPn5gFsVC;
			}
			[CompilerGenerated]
			set
			{
				W5IPn5gFsVC = value;
			}
		}

		public q8xCeXPn24InB9ujLyqo(FamilyInstance familyInstance_1, Document document_0)
		{
			Instance = familyInstance_1;
			FamilySymbol symbol = familyInstance_1.Symbol;
			SectionName = ((symbol == null) ? "Unknown" : symbol.Name);
			if (familyInstance_1.Location is LocationCurve locationCurve && locationCurve.Curve != null)
			{
				P0 = locationCurve.Curve.GetEndPoint(0);
				P1 = locationCurve.Curve.GetEndPoint(1);
				double length = locationCurve.Curve.Length;
				BaseLength = UnitUtils.ConvertFromInternalUnits(length, UnitTypeId.Millimeters);
			}
			Parameter parameter = ((Element)familyInstance_1).get_Parameter(BuiltInParameter.STRUCTURAL_FRAME_CUT_LENGTH);
			if (parameter == null)
			{
				CutLength = BaseLength;
			}
			else
			{
				double value = parameter.AsDouble();
				CutLength = UnitUtils.ConvertFromInternalUnits(value, UnitTypeId.Millimeters);
			}
			Parameter parameter2 = ((Element)familyInstance_1).get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED);
			if (parameter2 != null)
			{
				double value2 = parameter2.AsDouble();
				Volume = UnitUtils.ConvertFromInternalUnits(value2, UnitTypeId.CubicMeters);
			}
			else
			{
				Volume = 0.0;
			}
		}

		internal static bool YiB3mEXp81I58hG5YXyp()
		{
			return zeVy2hXpWMslPdcmJ5nY == null;
		}
	}

	public class zP79H1Pnue8Cn12jg9rv
	{
		[CompilerGenerated]
		private List<q8xCeXPn24InB9ujLyqo> X2DPn1Bd3vv = new List<q8xCeXPn24InB9ujLyqo>();

		[CompilerGenerated]
		private string vxGPn7Ev8nQ = "";

		[CompilerGenerated]
		private int qrgPnOFg5cv;

		[CompilerGenerated]
		private string GNaPnq4MOHM = "";

		[CompilerGenerated]
		private string ixGPngTjYcY = "";

		[CompilerGenerated]
		private List<string> VB4PnaGMljl = new List<string>();

		[CompilerGenerated]
		private string UjrPnK3mFYY = "";

		[CompilerGenerated]
		private string BvQPnEZlXi4 = "";

		private static object ugNiQsXpuqOR0VgRciWc;

		public List<q8xCeXPn24InB9ujLyqo> Segments
		{
			[CompilerGenerated]
			get
			{
				return X2DPn1Bd3vv;
			}
			[CompilerGenerated]
			set
			{
				X2DPn1Bd3vv = value;
			}
		}

		public string DirectionGroup
		{
			[CompilerGenerated]
			get
			{
				return vxGPn7Ev8nQ;
			}
			[CompilerGenerated]
			set
			{
				vxGPn7Ev8nQ = value;
			}
		}

		public int GroupIndex
		{
			[CompilerGenerated]
			get
			{
				return qrgPnOFg5cv;
			}
			[CompilerGenerated]
			set
			{
				qrgPnOFg5cv = value;
			}
		}

		public string LevelName
		{
			[CompilerGenerated]
			get
			{
				return GNaPnq4MOHM;
			}
			[CompilerGenerated]
			set
			{
				GNaPnq4MOHM = value;
			}
		}

		public string SupportCategory
		{
			[CompilerGenerated]
			get
			{
				return ixGPngTjYcY;
			}
			[CompilerGenerated]
			set
			{
				ixGPngTjYcY = value;
			}
		}

		public List<string> SupportsList
		{
			[CompilerGenerated]
			get
			{
				return VB4PnaGMljl;
			}
			[CompilerGenerated]
			set
			{
				VB4PnaGMljl = value;
			}
		}

		public string OldMarksDisplay
		{
			[CompilerGenerated]
			get
			{
				return UjrPnK3mFYY;
			}
			[CompilerGenerated]
			set
			{
				UjrPnK3mFYY = value;
			}
		}

		public string NewMarkName
		{
			[CompilerGenerated]
			get
			{
				return BvQPnEZlXi4;
			}
			[CompilerGenerated]
			set
			{
				BvQPnEZlXi4 = value;
			}
		}

		internal static bool qXvkwaXp1llEM5QF0Vxr()
		{
			return ugNiQsXpuqOR0VgRciWc == null;
		}
	}

	private class VOnhB5Pn4tw2P7kDQO9E
	{
		[CompilerGenerated]
		private readonly FamilyInstance aJiPnos156S;

		[CompilerGenerated]
		private readonly LocationCurve dbqPnkwbsHi;

		[CompilerGenerated]
		private readonly XYZ HE4PnA0rP3h;

		[CompilerGenerated]
		private readonly XYZ hD2PnFXBktX;

		[CompilerGenerated]
		private readonly XYZ m6RPnYc8kZq;

		[CompilerGenerated]
		private readonly XYZ qegPndPVUVc;

		private static object tqQt42XpOLwFUg6qpRk2;

		public FamilyInstance Instance
		{
			[CompilerGenerated]
			get
			{
				return aJiPnos156S;
			}
		}

		public LocationCurve LocationCurve
		{
			[CompilerGenerated]
			get
			{
				return dbqPnkwbsHi;
			}
		}

		public XYZ P0
		{
			[CompilerGenerated]
			get
			{
				return HE4PnA0rP3h;
			}
		}

		public XYZ P1
		{
			[CompilerGenerated]
			get
			{
				return hD2PnFXBktX;
			}
		}

		public XYZ Center
		{
			[CompilerGenerated]
			get
			{
				return m6RPnYc8kZq;
			}
		}

		public XYZ Direction
		{
			[CompilerGenerated]
			get
			{
				return qegPndPVUVc;
			}
		}

		public VOnhB5Pn4tw2P7kDQO9E(FamilyInstance familyInstance_1)
		{
			aJiPnos156S = familyInstance_1;
			dbqPnkwbsHi = familyInstance_1.Location as LocationCurve;
			if (LocationCurve != null && LocationCurve.Curve != null)
			{
				HE4PnA0rP3h = LocationCurve.Curve.GetEndPoint(0);
				hD2PnFXBktX = LocationCurve.Curve.GetEndPoint(1);
				m6RPnYc8kZq = (P0 + P1) / 2.0;
				qegPndPVUVc = (P1 - P0).Normalize();
			}
		}

		internal static bool k7xPbjXpqV5b5geOABFb()
		{
			return tqQt42XpOLwFUg6qpRk2 == null;
		}
	}

	private readonly Document HKnU6sqjg5f;

	private readonly List<FamilyInstance> NnlU6HIev2D;

	private readonly DanhSoToHopDamViewModel rmlU6UP2lSq;

	private List<bYym2ZPnQBiFPnpQZ6V2> n9ZU6Lo3tgM = new List<bYym2ZPnQBiFPnpQZ6V2>();

	private List<bYym2ZPnQBiFPnpQZ6V2> Qc4U6CCk2O4 = new List<bYym2ZPnQBiFPnpQZ6V2>();

	internal static object bkS5irwB9GjOkDlRIqMi;

	private void UlYUQgTPyAi()
	{
		try
		{
			List<FamilyInstance> list = new FilteredElementCollector(HKnU6sqjg5f).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralColumns).Cast<FamilyInstance>()
				.ToList();
			n9ZU6Lo3tgM = new List<bYym2ZPnQBiFPnpQZ6V2>();
			foreach (FamilyInstance item in list)
			{
				n9ZU6Lo3tgM.Add(new bYym2ZPnQBiFPnpQZ6V2
				{
					Id = item.Id,
					BBox = ((Element)item).get_BoundingBox((View)null),
					LocationPoint = (item.Location as LocationPoint)?.Point,
					LocationCurve = (item.Location as LocationCurve)?.Curve
				});
			}
			List<FamilyInstance> list2 = new FilteredElementCollector(HKnU6sqjg5f).OfClass(typeof(FamilyInstance)).OfCategory(BuiltInCategory.OST_StructuralFraming).Cast<FamilyInstance>()
				.ToList();
			Qc4U6CCk2O4 = new List<bYym2ZPnQBiFPnpQZ6V2>();
			foreach (FamilyInstance item2 in list2)
			{
				Qc4U6CCk2O4.Add(new bYym2ZPnQBiFPnpQZ6V2
				{
					Id = item2.Id,
					BBox = ((Element)item2).get_BoundingBox((View)null),
					LocationCurve = (item2.Location as LocationCurve)?.Curve
				});
			}
		}
		catch (Exception)
		{
		}
	}

	public DanhSoToHopDamService(Document document_1, List<FamilyInstance> list_3, DanhSoToHopDamViewModel xvgviiU60dY1YgYPchC3_1)
	{
		HKnU6sqjg5f = document_1;
		NnlU6HIev2D = list_3;
		rmlU6UP2lSq = xvgviiU60dY1YgYPchC3_1;
	}

	public List<ToHopDamPreviewItem> vyYUQah6vu9()
	{
		UlYUQgTPyAi();
		List<VOnhB5Pn4tw2P7kDQO9E> list = (from b in NnlU6HIev2D
			select new VOnhB5Pn4tw2P7kDQO9E(b) into w
			where w.LocationCurve != null
			select w).ToList();
		List<zP79H1Pnue8Cn12jg9rv> list2 = new List<zP79H1Pnue8Cn12jg9rv>();
		List<VOnhB5Pn4tw2P7kDQO9E> list3 = new List<VOnhB5Pn4tw2P7kDQO9E>();
		List<VOnhB5Pn4tw2P7kDQO9E> list4 = new List<VOnhB5Pn4tw2P7kDQO9E>();
		List<VOnhB5Pn4tw2P7kDQO9E> list5 = new List<VOnhB5Pn4tw2P7kDQO9E>();
		int num = 0;
		foreach (VOnhB5Pn4tw2P7kDQO9E item2 in list)
		{
			string string_ = ((item2.Instance.Symbol == null) ? "Unknown" : item2.Instance.Symbol.Name);
			if (!rmlU6UP2lSq.o9rU6IuIVS2(string_))
			{
				continue;
			}
			if (rmlU6UP2lSq.EnableLengthFilter)
			{
				double num2 = 0.0;
				Parameter parameter = ((Element)item2.Instance).get_Parameter(BuiltInParameter.STRUCTURAL_FRAME_CUT_LENGTH);
				if (parameter == null)
				{
					if (item2.LocationCurve?.Curve != null)
					{
						num2 = UnitUtils.ConvertFromInternalUnits(item2.LocationCurve.Curve.Length, UnitTypeId.Millimeters);
					}
				}
				else
				{
					num2 = UnitUtils.ConvertFromInternalUnits(parameter.AsDouble(), UnitTypeId.Millimeters);
				}
				if (num2 < rmlU6UP2lSq.MinLengthFilter || (rmlU6UP2lSq.MaxLengthFilter > 0.0 && num2 > rmlU6UP2lSq.MaxLengthFilter))
				{
					continue;
				}
			}
			double num3 = item2.Direction.AngleTo(XYZ.BasisX);
			if (!(num3 <= Math.PI / 2.0))
			{
				num3 = Math.PI - num3;
			}
			if (num3 >= Math.PI / 6.0)
			{
				if (num3 <= Math.PI / 3.0)
				{
					if (rmlU6UP2lSq.FilterDirectionSkew)
					{
						list5.Add(item2);
						num++;
					}
				}
				else if (rmlU6UP2lSq.FilterDirectionY)
				{
					list4.Add(item2);
					num++;
				}
			}
			else if (rmlU6UP2lSq.FilterDirectionX)
			{
				list3.Add(item2);
				num++;
			}
		}
		rmlU6UP2lSq.FilteredBeamCount = num;
		if (!rmlU6UP2lSq.SeparateByDirection)
		{
			List<zP79H1Pnue8Cn12jg9rv> list6 = new List<zP79H1Pnue8Cn12jg9rv>();
			GL0UQ4Kk3GE(list3, "X", list6);
			GL0UQ4Kk3GE(list4, "Y", list6);
			GL0UQ4Kk3GE(list5, "S", list6);
			int num4 = 1;
			foreach (zP79H1Pnue8Cn12jg9rv item3 in list6)
			{
				item3.GroupIndex = num4;
				num4++;
			}
			list2.AddRange(list6);
		}
		else
		{
			GL0UQ4Kk3GE(list3, "X", list2);
			GL0UQ4Kk3GE(list4, "Y", list2);
			GL0UQ4Kk3GE(list5, "S", list2);
		}
		foreach (zP79H1Pnue8Cn12jg9rv item4 in list2)
		{
			vyGUQYvhk50(item4);
		}
		if (!rmlU6UP2lSq.GroupIdenticalBeams)
		{
			int num5 = rmlU6UP2lSq.StartNumber;
			foreach (zP79H1Pnue8Cn12jg9rv item5 in list2)
			{
				string newMarkName = BneUQkDJcOX(item5, num5);
				item5.NewMarkName = newMarkName;
				num5++;
			}
		}
		else
		{
			A3YUQommMaZ(list2);
		}
		List<ToHopDamPreviewItem> list7 = new List<ToHopDamPreviewItem>();
		foreach (zP79H1Pnue8Cn12jg9rv item6 in list2)
		{
			string sectionsDisplay = string.Join(" | ", item6.Segments.Select((q8xCeXPn24InB9ujLyqo s) => s.SectionName));
			string supportsDisplay = string.Join(" | ", item6.SupportsList);
			string oldMark = string.Join(", ", from s in item6.Segments.Select((q8xCeXPn24InB9ujLyqo q8xCeXPn24InB9ujLyqo_0) =>
				{
					Parameter parameter3 = ey3UQEeb8cj(q8xCeXPn24InB9ujLyqo_0.Instance);
					return (parameter3 != null) ? (parameter3.AsString() ?? "") : "";
				}).Distinct()
				where !string.IsNullOrEmpty(s)
				select s);
			string newMarkName2 = item6.NewMarkName;
			if (!rmlU6UP2lSq.UniqueNamePerBeam)
			{
				newMarkName2 = newMarkName2.Replace("-{S}", "").Replace(".{S}", "").Replace("_{S}", "")
					.Replace("{S}", "");
			}
			else
			{
				bool flag = true;
				if (rmlU6UP2lSq.OnlyIndexIfMultiSpan && item6.Segments.Count <= 1)
				{
					flag = false;
				}
				if (!flag)
				{
					newMarkName2 = newMarkName2.Replace("-{S}", "").Replace(".{S}", "").Replace("_{S}", "")
						.Replace("{S}", "");
				}
				else
				{
					List<string> list8 = new List<string>();
					int num6 = 1;
					string text = null;
					for (int num7 = 0; num7 < item6.Segments.Count; num7++)
					{
						q8xCeXPn24InB9ujLyqo q8xCeXPn24InB9ujLyqo2 = item6.Segments[num7];
						Parameter parameter2 = ey3UQEeb8cj(q8xCeXPn24InB9ujLyqo2.Instance);
						object obj;
						if (parameter2 != null)
						{
							obj = parameter2.AsString();
							if (obj != null)
							{
								goto IL_05cf;
							}
						}
						else
						{
							obj = null;
						}
						obj = "";
						goto IL_05cf;
						IL_05cf:
						string text2 = (string)obj;
						if (num7 > 0 && (!rmlU6UP2lSq.GroupSegmentsByOldMark || text2 != text))
						{
							num6++;
						}
						text = text2;
						string item = item6.NewMarkName.Replace("{S}", num6.ToString());
						list8.Add(item);
					}
					newMarkName2 = string.Join(", ", list8);
				}
			}
			list7.Add(new ToHopDamPreviewItem
			{
				DirectionGroup = item6.DirectionGroup,
				GroupIndex = item6.GroupIndex,
				SpanCount = item6.Segments.Count,
				SectionsDisplay = sectionsDisplay,
				SupportsDisplay = supportsDisplay,
				OldMark = oldMark,
				NewMark = newMarkName2,
				MemberIds = item6.Segments.Select((q8xCeXPn24InB9ujLyqo s) => s.Instance.Id).ToList()
			});
		}
		return list7;
	}

	public void Fo7UQK02Twt(IEnumerable<ToHopDamPreviewItem> ienumerable_0)
	{
		using TransactionGroup transactionGroup = new TransactionGroup(HKnU6sqjg5f, "Danh so to hop dam");
		transactionGroup.Start();
		using (Transaction transaction = new Transaction(HKnU6sqjg5f, "Gan Mark cho To Hop Dam"))
		{
			transaction.Start();
			foreach (ToHopDamPreviewItem item in ienumerable_0)
			{
				if (item.MemberIds.Count != 1)
				{
					string[] array = item.NewMark.Split(new string[1] { ", " }, StringSplitOptions.RemoveEmptyEntries);
					for (int i = 0; i < item.MemberIds.Count; i++)
					{
						Element element = HKnU6sqjg5f.GetElement(item.MemberIds[i]);
						if (element != null)
						{
							Parameter parameter = ey3UQEeb8cj(element as FamilyInstance);
							if (parameter != null && !parameter.IsReadOnly)
							{
								string value = ((i >= array.Length) ? item.NewMark : array[i]);
								parameter.Set(value);
							}
						}
					}
					continue;
				}
				Element element2 = HKnU6sqjg5f.GetElement(item.MemberIds[0]);
				if (element2 != null)
				{
					Parameter parameter2 = ey3UQEeb8cj(element2 as FamilyInstance);
					if (parameter2 != null && !parameter2.IsReadOnly)
					{
						parameter2.Set(item.NewMark);
					}
				}
			}
			transaction.Commit();
		}
		transactionGroup.Assimilate();
	}

	private Parameter ey3UQEeb8cj(FamilyInstance familyInstance_0)
	{
		if (familyInstance_0 == null)
		{
			return null;
		}
		string selectedParameter = rmlU6UP2lSq.SelectedParameter;
		if (!string.IsNullOrEmpty(selectedParameter) && !(selectedParameter == "Mark"))
		{
			return familyInstance_0.LookupParameter(selectedParameter);
		}
		return ((Element)familyInstance_0).get_Parameter(BuiltInParameter.DOOR_NUMBER);
	}

	private void GL0UQ4Kk3GE(List<VOnhB5Pn4tw2P7kDQO9E> list_3, string string_0, List<zP79H1Pnue8Cn12jg9rv> list_4)
	{
		if (list_3.Count == 0)
		{
			return;
		}
		List<List<VOnhB5Pn4tw2P7kDQO9E>> list = new List<List<VOnhB5Pn4tw2P7kDQO9E>>();
		double OrQPssWP3Iy = 0.049212598425196846;
		List<VOnhB5Pn4tw2P7kDQO9E> list2 = list_3.ToList();
		List<VOnhB5Pn4tw2P7kDQO9E> list3 = new List<VOnhB5Pn4tw2P7kDQO9E>();
		if (string_0 == "X" || string_0 == "Y")
		{
			while (list2.Count > 0)
			{
				VOnhB5Pn4tw2P7kDQO9E vonhB5Pn4tw2P7kDQO9E_ = list2.OrderBy((VOnhB5Pn4tw2P7kDQO9E b) => wxDUQz8fgsZ(b, string_0)).First();
				double dD9PsCDGKCp = wxDUQz8fgsZ(vonhB5Pn4tw2P7kDQO9E_, string_0);
				List<VOnhB5Pn4tw2P7kDQO9E> list4 = list2.Where((VOnhB5Pn4tw2P7kDQO9E b) => Math.Abs(wxDUQz8fgsZ(b, string_0) - dD9PsCDGKCp) <= OrQPssWP3Iy).ToList();
				if (!(string_0 == "X"))
				{
					list3.AddRange(list4.OrderBy((VOnhB5Pn4tw2P7kDQO9E b) => b.Center.Y));
				}
				else
				{
					list3.AddRange(list4.OrderBy((VOnhB5Pn4tw2P7kDQO9E b) => b.Center.X));
				}
				foreach (VOnhB5Pn4tw2P7kDQO9E item2 in list4)
				{
					list2.Remove(item2);
				}
			}
		}
		else
		{
			list3 = (from b in list_3
				orderby wxDUQz8fgsZ(b, string_0), b.Center.X
				select b).ToList();
		}
		if (list3.Count > 0)
		{
			List<VOnhB5Pn4tw2P7kDQO9E> list5 = new List<VOnhB5Pn4tw2P7kDQO9E> { list3[0] };
			double num = wxDUQz8fgsZ(list3[0], string_0);
			for (int num2 = 1; num2 < list3.Count; num2++)
			{
				VOnhB5Pn4tw2P7kDQO9E vOnhB5Pn4tw2P7kDQO9E = list3[num2];
				double num3 = wxDUQz8fgsZ(vOnhB5Pn4tw2P7kDQO9E, string_0);
				if (!((!(Math.Abs(num3 - num) > OrQPssWP3Iy) && tJyU6VZcgd2(list3[0], vOnhB5Pn4tw2P7kDQO9E, string_0)) & WnoUQttCN4h(list5, vOnhB5Pn4tw2P7kDQO9E)))
				{
					list.Add(list5);
					list5 = new List<VOnhB5Pn4tw2P7kDQO9E> { vOnhB5Pn4tw2P7kDQO9E };
					num = num3;
				}
				else
				{
					list5.Add(vOnhB5Pn4tw2P7kDQO9E);
					num = list5.Average((VOnhB5Pn4tw2P7kDQO9E b) => wxDUQz8fgsZ(b, string_0));
				}
			}
			list.Add(list5);
		}
		int num4 = 1;
		foreach (List<VOnhB5Pn4tw2P7kDQO9E> item3 in list)
		{
			List<VOnhB5Pn4tw2P7kDQO9E> list6 = item3.ToList();
			list6 = ((string_0 == "Y") ? item3.OrderBy((VOnhB5Pn4tw2P7kDQO9E b) => b.Center.Y).ToList() : item3.OrderBy((VOnhB5Pn4tw2P7kDQO9E b) => b.Center.X).ToList());
			zP79H1Pnue8Cn12jg9rv zP79H1Pnue8Cn12jg9rv2 = new zP79H1Pnue8Cn12jg9rv
			{
				DirectionGroup = string_0,
				GroupIndex = num4
			};
			foreach (VOnhB5Pn4tw2P7kDQO9E item4 in list6)
			{
				q8xCeXPn24InB9ujLyqo item = new q8xCeXPn24InB9ujLyqo(item4.Instance, HKnU6sqjg5f);
				zP79H1Pnue8Cn12jg9rv2.Segments.Add(item);
				if (string.IsNullOrEmpty(zP79H1Pnue8Cn12jg9rv2.LevelName) && item4.Instance.LevelId != ElementId.InvalidElementId && HKnU6sqjg5f.GetElement(item4.Instance.LevelId) is Level level)
				{
					zP79H1Pnue8Cn12jg9rv2.LevelName = level.Name;
				}
			}
			list_4.Add(zP79H1Pnue8Cn12jg9rv2);
			num4++;
		}
	}

	private void A3YUQommMaZ(List<zP79H1Pnue8Cn12jg9rv> list_3)
	{
		HashSet<zP79H1Pnue8Cn12jg9rv> hashSet = new HashSet<zP79H1Pnue8Cn12jg9rv>();
		int num = rmlU6UP2lSq.StartNumber;
		foreach (zP79H1Pnue8Cn12jg9rv item in list_3)
		{
			if (hashSet.Contains(item))
			{
				continue;
			}
			List<zP79H1Pnue8Cn12jg9rv> list = new List<zP79H1Pnue8Cn12jg9rv> { item };
			hashSet.Add(item);
			foreach (zP79H1Pnue8Cn12jg9rv item2 in list_3)
			{
				if (!hashSet.Contains(item2) && (!rmlU6UP2lSq.SeparateByDirection || !(item.DirectionGroup != item2.DirectionGroup)) && !(item.LevelName != item2.LevelName) && C4tUQARdBnJ(item, item2))
				{
					list.Add(item2);
					hashSet.Add(item2);
				}
			}
			foreach (zP79H1Pnue8Cn12jg9rv item3 in list)
			{
				item3.NewMarkName = BneUQkDJcOX(item3, num);
			}
			num++;
		}
	}

	private string BneUQkDJcOX(zP79H1Pnue8Cn12jg9rv zP79H1Pnue8Cn12jg9rv_0, int int_0)
	{
		string newValue = ((!string.IsNullOrWhiteSpace(rmlU6UP2lSq.LevelPrefix)) ? rmlU6UP2lSq.LevelPrefix : zP79H1Pnue8Cn12jg9rv_0.LevelName);
		string newValue2 = (rmlU6UP2lSq.SeparateByDirection ? zP79H1Pnue8Cn12jg9rv_0.DirectionGroup : "");
		return rmlU6UP2lSq.NameFormat.Replace("{T}", newValue).Replace("{P}", newValue2).Replace("{N}", int_0.ToString());
	}

	private bool C4tUQARdBnJ(zP79H1Pnue8Cn12jg9rv zP79H1Pnue8Cn12jg9rv_0, zP79H1Pnue8Cn12jg9rv zP79H1Pnue8Cn12jg9rv_1)
	{
		if (zP79H1Pnue8Cn12jg9rv_0.Segments.Count == zP79H1Pnue8Cn12jg9rv_1.Segments.Count)
		{
			int count = zP79H1Pnue8Cn12jg9rv_0.Segments.Count;
			bool flag = true;
			for (int i = 0; i < count; i++)
			{
				if (!D7eUQFM7Vgi(zP79H1Pnue8Cn12jg9rv_0.Segments[i], zP79H1Pnue8Cn12jg9rv_1.Segments[i]))
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
			bool result = true;
			for (int j = 0; j < count; j++)
			{
				if (!D7eUQFM7Vgi(zP79H1Pnue8Cn12jg9rv_0.Segments[j], zP79H1Pnue8Cn12jg9rv_1.Segments[count - 1 - j]))
				{
					result = false;
					break;
				}
			}
			return result;
		}
		return false;
	}

	private bool D7eUQFM7Vgi(q8xCeXPn24InB9ujLyqo q8xCeXPn24InB9ujLyqo_0, q8xCeXPn24InB9ujLyqo q8xCeXPn24InB9ujLyqo_1)
	{
		if (q8xCeXPn24InB9ujLyqo_0.SectionName != q8xCeXPn24InB9ujLyqo_1.SectionName)
		{
			return false;
		}
		double num = rmlU6UP2lSq.GeometryTolerance / 100.0;
		if (rmlU6UP2lSq.CheckBaseLength)
		{
			double num2 = Math.Abs(q8xCeXPn24InB9ujLyqo_0.BaseLength - q8xCeXPn24InB9ujLyqo_1.BaseLength);
			double num3 = q8xCeXPn24InB9ujLyqo_0.BaseLength * num;
			if (num2 > num3)
			{
				return false;
			}
		}
		if (rmlU6UP2lSq.CheckCutLength)
		{
			double num4 = Math.Abs(q8xCeXPn24InB9ujLyqo_0.CutLength - q8xCeXPn24InB9ujLyqo_1.CutLength);
			double num5 = q8xCeXPn24InB9ujLyqo_0.CutLength * num;
			if (!(num4 <= num5))
			{
				return false;
			}
		}
		if (rmlU6UP2lSq.CheckVolume)
		{
			double num6 = Math.Abs(q8xCeXPn24InB9ujLyqo_0.Volume - q8xCeXPn24InB9ujLyqo_1.Volume);
			double num7 = q8xCeXPn24InB9ujLyqo_0.Volume * num;
			if (!(num6 <= num7))
			{
				return false;
			}
		}
		return true;
	}

	private void vyGUQYvhk50(zP79H1Pnue8Cn12jg9rv zP79H1Pnue8Cn12jg9rv_0)
	{
		zP79H1Pnue8Cn12jg9rv_0.SupportsList.Clear();
		List<XYZ> list = new List<XYZ>();
		for (int i = 0; i < zP79H1Pnue8Cn12jg9rv_0.Segments.Count; i++)
		{
			list.Add(zP79H1Pnue8Cn12jg9rv_0.Segments[i].P0);
		}
		list.Add(zP79H1Pnue8Cn12jg9rv_0.Segments[zP79H1Pnue8Cn12jg9rv_0.Segments.Count - 1].P1);
		List<ElementId> list_ = zP79H1Pnue8Cn12jg9rv_0.Segments.Select((q8xCeXPn24InB9ujLyqo s) => s.Instance.Id).ToList();
		foreach (XYZ item2 in list)
		{
			string item = NCcUQd1Els7(item2, list_);
			zP79H1Pnue8Cn12jg9rv_0.SupportsList.Add(item);
		}
		if (zP79H1Pnue8Cn12jg9rv_0.Segments.Count != 1)
		{
			if (!zP79H1Pnue8Cn12jg9rv_0.SupportsList.Any((string s) => s == "Cot"))
			{
				zP79H1Pnue8Cn12jg9rv_0.SupportCategory = "Nhieu nhip - Chi goi dam";
			}
			else
			{
				zP79H1Pnue8Cn12jg9rv_0.SupportCategory = "Nhieu nhip - Hon hop";
			}
		}
		else if (!zP79H1Pnue8Cn12jg9rv_0.SupportsList.Any((string s) => s == "Cot"))
		{
			zP79H1Pnue8Cn12jg9rv_0.SupportCategory = "1 nhip - Goi dam";
		}
		else
		{
			zP79H1Pnue8Cn12jg9rv_0.SupportCategory = "1 nhip - Goi cot";
		}
	}

	private string NCcUQd1Els7(XYZ xyz_0, List<ElementId> list_3)
	{
		double double_ = 250.0 / 381.0;
		foreach (bYym2ZPnQBiFPnpQZ6V2 item in n9ZU6Lo3tgM)
		{
			if (pkSUQpnVEeK(xyz_0, item, double_))
			{
				return "Cot";
			}
		}
		foreach (bYym2ZPnQBiFPnpQZ6V2 item2 in Qc4U6CCk2O4)
		{
			if (!list_3.Contains(item2.Id) && pkSUQpnVEeK(xyz_0, item2, double_))
			{
				return "Dam";
			}
		}
		return "Console";
	}

	private bool pkSUQpnVEeK(XYZ xyz_0, bYym2ZPnQBiFPnpQZ6V2 bYym2ZPnQBiFPnpQZ6V2_0, double double_0)
	{
		if (bYym2ZPnQBiFPnpQZ6V2_0.BBox == null)
		{
			return false;
		}
		if (xyz_0.X >= bYym2ZPnQBiFPnpQZ6V2_0.BBox.Min.X - double_0 && xyz_0.X <= bYym2ZPnQBiFPnpQZ6V2_0.BBox.Max.X + double_0 && xyz_0.Y >= bYym2ZPnQBiFPnpQZ6V2_0.BBox.Min.Y - double_0 && !(xyz_0.Y > bYym2ZPnQBiFPnpQZ6V2_0.BBox.Max.Y + double_0) && xyz_0.Z >= bYym2ZPnQBiFPnpQZ6V2_0.BBox.Min.Z - double_0 && xyz_0.Z <= bYym2ZPnQBiFPnpQZ6V2_0.BBox.Max.Z + double_0)
		{
			if (!(bYym2ZPnQBiFPnpQZ6V2_0.LocationCurve != null))
			{
				if (bYym2ZPnQBiFPnpQZ6V2_0.LocationPoint != null)
				{
					return bYym2ZPnQBiFPnpQZ6V2_0.LocationPoint.DistanceTo(xyz_0) <= double_0 + 0.3;
				}
			}
			else
			{
				try
				{
					return bYym2ZPnQBiFPnpQZ6V2_0.LocationCurve.Distance(xyz_0) <= double_0 + 0.3;
				}
				catch
				{
				}
			}
			return true;
		}
		return false;
	}

	private bool WnoUQttCN4h(List<VOnhB5Pn4tw2P7kDQO9E> list_3, VOnhB5Pn4tw2P7kDQO9E vonhB5Pn4tw2P7kDQO9E_0)
	{
		double num = 3.9370078740157477;
		foreach (VOnhB5Pn4tw2P7kDQO9E item in list_3)
		{
			double num2 = item.Center.DistanceTo(vonhB5Pn4tw2P7kDQO9E_0.Center);
			double num3 = ((!(item.LocationCurve?.Curve != null)) ? 0.0 : item.LocationCurve.Curve.Length);
			double num4 = ((!(vonhB5Pn4tw2P7kDQO9E_0.LocationCurve?.Curve != null)) ? 0.0 : vonhB5Pn4tw2P7kDQO9E_0.LocationCurve.Curve.Length);
			if (!(num2 - (num3 + num4) / 2.0 > num))
			{
				return true;
			}
		}
		return false;
	}

	private double wxDUQz8fgsZ(VOnhB5Pn4tw2P7kDQO9E vonhB5Pn4tw2P7kDQO9E_0, string string_0)
	{
		if (!(string_0 == "X"))
		{
			if (!(string_0 == "Y"))
			{
				double y = vonhB5Pn4tw2P7kDQO9E_0.Direction.Y;
				double num = 0.0 - vonhB5Pn4tw2P7kDQO9E_0.Direction.X;
				double num2 = 0.0 - (y * vonhB5Pn4tw2P7kDQO9E_0.P0.X + num * vonhB5Pn4tw2P7kDQO9E_0.P0.Y);
				if (!(vonhB5Pn4tw2P7kDQO9E_0.Direction.X >= 0.0) || (Math.Abs(vonhB5Pn4tw2P7kDQO9E_0.Direction.X) < 1E-06 && vonhB5Pn4tw2P7kDQO9E_0.Direction.Y < 0.0))
				{
					num2 = 0.0 - num2;
				}
				return num2;
			}
			return vonhB5Pn4tw2P7kDQO9E_0.Center.X;
		}
		return vonhB5Pn4tw2P7kDQO9E_0.Center.Y;
	}

	private bool tJyU6VZcgd2(VOnhB5Pn4tw2P7kDQO9E vonhB5Pn4tw2P7kDQO9E_0, VOnhB5Pn4tw2P7kDQO9E vonhB5Pn4tw2P7kDQO9E_1, string string_0)
	{
		if (string_0 == "X" || string_0 == "Y")
		{
			return true;
		}
		double num = vonhB5Pn4tw2P7kDQO9E_0.Direction.AngleTo(vonhB5Pn4tw2P7kDQO9E_1.Direction);
		if (!(num <= Math.PI / 2.0))
		{
			num = Math.PI - num;
		}
		return num < Math.PI / 18.0;
	}

	[CompilerGenerated]
	private string hNNU6n3Rg6S(q8xCeXPn24InB9ujLyqo q8xCeXPn24InB9ujLyqo_0)
	{
		Parameter parameter = ey3UQEeb8cj(q8xCeXPn24InB9ujLyqo_0.Instance);
		if (parameter != null)
		{
			return parameter.AsString() ?? "";
		}
		return "";
	}

	internal static bool AA1iwbwBxKv7hnQ9AZlJ()
	{
		return bkS5irwB9GjOkDlRIqMi == null;
	}
}

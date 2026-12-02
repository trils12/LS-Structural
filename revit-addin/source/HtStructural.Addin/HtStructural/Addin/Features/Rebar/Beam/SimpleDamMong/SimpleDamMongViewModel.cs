using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Utility;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Unsorted;

namespace HtStructural.Addin.Features.Rebar.Beam.SimpleDamMong;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class SimpleDamMongViewModel : INotifyPropertyChanged
{
	private class E9j3hqJVcSN85tW2FDry
	{
		[CompilerGenerated]
		private Element Ig5JVTuxbyM;

		[CompilerGenerated]
		private double AfQJV3xiseS;

		[CompilerGenerated]
		private double Qk5JVZRUEqF;

		internal static object ElKmVS2y2UMQeFP39fgq;

		public Element Element
		{
			[CompilerGenerated]
			get
			{
				return Ig5JVTuxbyM;
			}
			[CompilerGenerated]
			set
			{
				Ig5JVTuxbyM = value;
			}
		}

		public double MinProj
		{
			[CompilerGenerated]
			get
			{
				return AfQJV3xiseS;
			}
			[CompilerGenerated]
			set
			{
				AfQJV3xiseS = value;
			}
		}

		public double MaxProj
		{
			[CompilerGenerated]
			get
			{
				return Qk5JVZRUEqF;
			}
			[CompilerGenerated]
			set
			{
				Qk5JVZRUEqF = value;
			}
		}

		internal static bool Nc2HWI2yffqohei7Z0L5()
		{
			return ElKmVS2y2UMQeFP39fgq == null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass151_0
	{
		public double HEgJVbtcc3n;

		public double yB6JVvnNCA6;

		public double orQJVBmWrqW;

		public double XEqJVGD5Em7;

		public double hjeJVhOPjub;

		public XYZ U5TJVwvgod4;

		public XYZ esEJVQQwJQL;

		public double ulDJV67dMGJ;

		public XYZ SibJVrWrFMv;

		public XYZ BLkJVXIi6ya;

		internal static _003C_003Ec__DisplayClass151_0 cFYLNF2y1AnsvkO0DVYs;

		internal XYZ bAyJVRGbQTW(double xDist)
		{
			double num = HEgJVbtcc3n + (xDist - yB6JVvnNCA6) * orQJVBmWrqW;
			double num2 = XEqJVGD5Em7 + (xDist - yB6JVvnNCA6) * hjeJVhOPjub;
			double num3 = 0.5 * (num + num2) - U5TJVwvgod4.Z;
			return U5TJVwvgod4 + xDist * esEJVQQwJQL + ulDJV67dMGJ * SibJVrWrFMv + num3 * BLkJVXIi6ya;
		}

		internal XYZ oLLJVJJjdOS(double xDist)
		{
			double num = HEgJVbtcc3n + (xDist - yB6JVvnNCA6) * orQJVBmWrqW;
			return U5TJVwvgod4 + xDist * esEJVQQwJQL + ulDJV67dMGJ * SibJVrWrFMv + (num - U5TJVwvgod4.Z) * BLkJVXIi6ya;
		}

		internal XYZ nfPJVDfBN0n(double xDist)
		{
			double num = XEqJVGD5Em7 + (xDist - yB6JVvnNCA6) * hjeJVhOPjub;
			return U5TJVwvgod4 + xDist * esEJVQQwJQL + ulDJV67dMGJ * SibJVrWrFMv + (num - U5TJVwvgod4.Z) * BLkJVXIi6ya;
		}

		internal static bool ceijyT2y7KjbQRNgMpm5()
		{
			return cFYLNF2y1AnsvkO0DVYs == null;
		}
	}

	private readonly UIDocument rNKecl9Gxi2;

	private readonly Document EETecMvw4W5;

	private readonly object fSDec9d76X4;

	private double qSOecxM28Gf;

	private double je3ecmtuJqs;

	private double G6HecjXGA9p;

	private int UmIecNYv3gf = 3;

	private int LK0eccxcITG = 3;

	private double iFxecTNITQC = 100.0;

	private double VDfec3xfdFu = 200.0;

	private bool gmkecZUZuii = true;

	private int hltecP22V3c = 1;

	private double qGVecR8Tfha = 300.0;

	private double rrMecJjBy1L = 50.0;

	private bool IdpecDHLBft = true;

	private bool J2pecb56Jfx;

	private double ruBecvdj6ZB = 250.0;

	private double RKEecBxVdvu = 250.0;

	private string aCUecGKtqcs = "Đến mép thép dưới";

	private string JXxech6nCb3 = "Khong phat hien";

	private string g0becwKflDP = "Khong phat hien";

	private Element YpJecQC0pc3;

	private Element VFJec6rfbQP;

	private List<E9j3hqJVcSN85tW2FDry> xU5ecr9LdxX = new List<E9j3hqJVcSN85tW2FDry>();

	[CompilerGenerated]
	private List<RebarBarType> V1FecXegoY0 = new List<RebarBarType>();

	[CompilerGenerated]
	private List<RebarHookType> zF2ec04K2Ga = new List<RebarHookType>();

	[CompilerGenerated]
	private readonly List<string> kOZec28PM5r = new List<string> { "Đến mép thép dưới", "Chiều dài cố định" };

	private RebarBarType qlAecff3rPI;

	private RebarBarType tjpecIR3Ucu;

	private RebarBarType XV3ecyNZafh;

	private RebarBarType zPIecS3o0Uw;

	private RebarBarType oOOecWVfWNS;

	private RebarHookType mh2ec8yZdLc;

	private RebarHookType raLec5vBtOg;

	[CompilerGenerated]
	private Action tqqecudND75;

	[CompilerGenerated]
	private Action pDSec1JFxML;

	[CompilerGenerated]
	private readonly ICommand RBGec7PJx9D;

	[CompilerGenerated]
	private readonly ICommand N9kecO0O1wt;

	private string rvfecqObeIY = "Chia zone L/4";

	[CompilerGenerated]
	private readonly List<string> ijKecgAsPde = new List<string> { "Chia deu", "Chia zone L/4" };

	internal static object IBOBe8QxPtMchXcSUOOw;

	public List<RebarBarType> AvailableBarTypes
	{
		[CompilerGenerated]
		get
		{
			return V1FecXegoY0;
		}
		[CompilerGenerated]
		set
		{
			V1FecXegoY0 = value;
		}
	}

	public List<RebarHookType> AvailableHookTypes
	{
		[CompilerGenerated]
		get
		{
			return zF2ec04K2Ga;
		}
		[CompilerGenerated]
		set
		{
			zF2ec04K2Ga = value;
		}
	}

	public List<string> TopHookMethods
	{
		[CompilerGenerated]
		get
		{
			return kOZec28PM5r;
		}
	}

	public Action CloseAction
	{
		[CompilerGenerated]
		get
		{
			return tqqecudND75;
		}
		[CompilerGenerated]
		set
		{
			tqqecudND75 = value;
		}
	}

	public Action CancelAction
	{
		[CompilerGenerated]
		get
		{
			return pDSec1JFxML;
		}
		[CompilerGenerated]
		set
		{
			pDSec1JFxML = value;
		}
	}

	public ICommand CreateRebarCommand
	{
		[CompilerGenerated]
		get
		{
			return RBGec7PJx9D;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return N9kecO0O1wt;
		}
	}

	public double BeamWidthMm
	{
		get
		{
			return qSOecxM28Gf;
		}
		set
		{
			qSOecxM28Gf = value;
			OnPropertyChanged("BeamWidthMm");
		}
	}

	public double BeamHeightMm
	{
		get
		{
			return je3ecmtuJqs;
		}
		set
		{
			je3ecmtuJqs = value;
			OnPropertyChanged("BeamHeightMm");
		}
	}

	public double BeamLengthMm
	{
		get
		{
			return G6HecjXGA9p;
		}
		set
		{
			G6HecjXGA9p = value;
			OnPropertyChanged("BeamLengthMm");
		}
	}

	public int TopBarQty
	{
		get
		{
			return UmIecNYv3gf;
		}
		set
		{
			UmIecNYv3gf = ((value >= 0) ? value : 0);
			OnPropertyChanged("TopBarQty");
		}
	}

	public int BottomBarQty
	{
		get
		{
			return LK0eccxcITG;
		}
		set
		{
			LK0eccxcITG = ((value >= 0) ? value : 0);
			OnPropertyChanged("BottomBarQty");
		}
	}

	public double StirrupSpacingDense
	{
		get
		{
			return iFxecTNITQC;
		}
		set
		{
			iFxecTNITQC = ((value > 0.0) ? value : 100.0);
			OnPropertyChanged("StirrupSpacingDense");
		}
	}

	public double StirrupSpacingSparse
	{
		get
		{
			return VDfec3xfdFu;
		}
		set
		{
			VDfec3xfdFu = ((value > 0.0) ? value : 200.0);
			OnPropertyChanged("StirrupSpacingSparse");
		}
	}

	public List<string> StirrupMethods
	{
		[CompilerGenerated]
		get
		{
			return ijKecgAsPde;
		}
	}

	public string SelectedStirrupMethod
	{
		get
		{
			return rvfecqObeIY;
		}
		set
		{
			rvfecqObeIY = value;
			OnPropertyChanged("SelectedStirrupMethod");
			OnPropertyChanged("IsZoneMethod");
		}
	}

	public bool IsZoneMethod => SelectedStirrupMethod == "Chia zone L/4";

	public bool UseSideBars
	{
		get
		{
			return gmkecZUZuii;
		}
		set
		{
			gmkecZUZuii = value;
			OnPropertyChanged("UseSideBars");
		}
	}

	public int SideBarLayers
	{
		get
		{
			return hltecP22V3c;
		}
		set
		{
			hltecP22V3c = ((value >= 0) ? value : 0);
			OnPropertyChanged("SideBarLayers");
		}
	}

	public double CrossTieSpacing
	{
		get
		{
			return qGVecR8Tfha;
		}
		set
		{
			qGVecR8Tfha = ((value > 0.0) ? value : 200.0);
			OnPropertyChanged("CrossTieSpacing");
		}
	}

	public double CoverMm
	{
		get
		{
			return rrMecJjBy1L;
		}
		set
		{
			rrMecJjBy1L = ((value >= 0.0) ? value : 0.0);
			OnPropertyChanged("CoverMm");
		}
	}

	public bool UseTopHooks
	{
		get
		{
			return IdpecDHLBft;
		}
		set
		{
			IdpecDHLBft = value;
			OnPropertyChanged("UseTopHooks");
		}
	}

	public bool UseBottomHooks
	{
		get
		{
			return J2pecb56Jfx;
		}
		set
		{
			J2pecb56Jfx = value;
			OnPropertyChanged("UseBottomHooks");
		}
	}

	public double TopHookLengthMm
	{
		get
		{
			return ruBecvdj6ZB;
		}
		set
		{
			ruBecvdj6ZB = ((value >= 0.0) ? value : 0.0);
			OnPropertyChanged("TopHookLengthMm");
		}
	}

	public double BottomHookLengthMm
	{
		get
		{
			return RKEecBxVdvu;
		}
		set
		{
			RKEecBxVdvu = ((value >= 0.0) ? value : 0.0);
			OnPropertyChanged("BottomHookLengthMm");
		}
	}

	public string SelectedTopHookMethod
	{
		get
		{
			return aCUecGKtqcs;
		}
		set
		{
			aCUecGKtqcs = value;
			OnPropertyChanged("SelectedTopHookMethod");
			OnPropertyChanged("IsTopHookFixed");
		}
	}

	public bool IsTopHookFixed
	{
		get
		{
			if (UseTopHooks)
			{
				return SelectedTopHookMethod == "Chiều dài cố định";
			}
			return false;
		}
	}

	public string StartSupportName
	{
		get
		{
			return JXxech6nCb3;
		}
		set
		{
			JXxech6nCb3 = value;
			OnPropertyChanged("StartSupportName");
		}
	}

	public string EndSupportName
	{
		get
		{
			return g0becwKflDP;
		}
		set
		{
			g0becwKflDP = value;
			OnPropertyChanged("EndSupportName");
		}
	}

	public int SpanCount
	{
		get
		{
			if (xU5ecr9LdxX.Count > 1)
			{
				return xU5ecr9LdxX.Count - 1;
			}
			return 1;
		}
	}

	public RebarBarType SelectedTopBarType
	{
		get
		{
			return qlAecff3rPI;
		}
		set
		{
			qlAecff3rPI = value;
			OnPropertyChanged("SelectedTopBarType");
		}
	}

	public RebarBarType SelectedBottomBarType
	{
		get
		{
			return tjpecIR3Ucu;
		}
		set
		{
			tjpecIR3Ucu = value;
			OnPropertyChanged("SelectedBottomBarType");
		}
	}

	public RebarBarType SelectedStirrupBarType
	{
		get
		{
			return XV3ecyNZafh;
		}
		set
		{
			XV3ecyNZafh = value;
			OnPropertyChanged("SelectedStirrupBarType");
		}
	}

	public RebarBarType SelectedSideBarType
	{
		get
		{
			return zPIecS3o0Uw;
		}
		set
		{
			zPIecS3o0Uw = value;
			OnPropertyChanged("SelectedSideBarType");
		}
	}

	public RebarBarType SelectedCrossTieBarType
	{
		get
		{
			return oOOecWVfWNS;
		}
		set
		{
			oOOecWVfWNS = value;
			OnPropertyChanged("SelectedCrossTieBarType");
		}
	}

	public RebarHookType SelectedMainHookType
	{
		get
		{
			return mh2ec8yZdLc;
		}
		set
		{
			mh2ec8yZdLc = value;
			OnPropertyChanged("SelectedMainHookType");
		}
	}

	public RebarHookType SelectedStirrupHookType
	{
		get
		{
			return raLec5vBtOg;
		}
		set
		{
			raLec5vBtOg = value;
			OnPropertyChanged("SelectedStirrupHookType");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public SimpleDamMongViewModel(UIDocument uidocument_1, Document document_1, FamilyInstance familyInstance_0)
	{
		rNKecl9Gxi2 = uidocument_1;
		EETecMvw4W5 = document_1;
		fSDec9d76X4 = familyInstance_0;
		TW9eNKGRsBa();
		sh6eNEsM0pI();
		VMdeN42Wm6T();
		tNnecswhV1q();
		RBGec7PJx9D = new SimpleDamMongRelayCommand(FIbeNAT5j7c);
		N9kecO0O1wt = new SimpleDamMongRelayCommand(ws7ecHd1eIy);
	}

	private void TW9eNKGRsBa()
	{
		FamilySymbol symbol = ((FamilyInstance)fSDec9d76X4).Symbol;
		Parameter parameter = symbol.LookupParameter("b") ?? symbol.LookupParameter("B") ?? symbol.LookupParameter("Width") ?? symbol.LookupParameter("width") ?? ((Element)fSDec9d76X4).LookupParameter("b") ?? ((Element)fSDec9d76X4).LookupParameter("B");
		Parameter parameter2 = symbol.LookupParameter("h") ?? symbol.LookupParameter("H") ?? symbol.LookupParameter("Height") ?? symbol.LookupParameter("height") ?? ((Element)fSDec9d76X4).LookupParameter("h") ?? ((Element)fSDec9d76X4).LookupParameter("H");
		double num = parameter?.AsDouble() ?? 1.0;
		double num2 = parameter2?.AsDouble() ?? 2.0;
		BeamWidthMm = num * 304.8;
		BeamHeightMm = num2 * 304.8;
		if (((Element)fSDec9d76X4).Location is LocationCurve { Curve: Line curve })
		{
			BeamLengthMm = curve.Length * 304.8;
			return;
		}
		BoundingBoxXYZ boundingBoxXYZ = ((Element)fSDec9d76X4).get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			BeamLengthMm = 4000.0;
			return;
		}
		XYZ xYZ = boundingBoxXYZ.Max - boundingBoxXYZ.Min;
		BeamLengthMm = xYZ.GetLength() * 304.8;
	}

	private void sh6eNEsM0pI()
	{
		AvailableBarTypes = (from RebarBarType x in new FilteredElementCollector(EETecMvw4W5).OfClass(typeof(RebarBarType))
			orderby x.BarModelDiameter
			select x).ToList();
		AvailableHookTypes = new FilteredElementCollector(EETecMvw4W5).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList();
		if (AvailableBarTypes.Count > 0)
		{
			SelectedTopBarType = AvailableBarTypes.FirstOrDefault((RebarBarType x) => x.Name.Contains("18") || x.Name.Contains("D18") || x.Name.Contains("d18")) ?? AvailableBarTypes.Last();
			SelectedBottomBarType = AvailableBarTypes.FirstOrDefault((RebarBarType x) => x.Name.Contains("18") || x.Name.Contains("D18") || x.Name.Contains("d18")) ?? AvailableBarTypes.Last();
			SelectedStirrupBarType = AvailableBarTypes.FirstOrDefault((RebarBarType x) => x.Name.Contains("8") || x.Name.Contains("D8") || x.Name.Contains("d8") || x.Name.Contains("D10") || x.Name.Contains("d10")) ?? AvailableBarTypes.First();
			SelectedSideBarType = AvailableBarTypes.FirstOrDefault((RebarBarType x) => x.Name.Contains("12") || x.Name.Contains("D12") || x.Name.Contains("d12")) ?? AvailableBarTypes.First();
			SelectedCrossTieBarType = AvailableBarTypes.FirstOrDefault((RebarBarType x) => x.Name.Contains("8") || x.Name.Contains("D8") || x.Name.Contains("d8")) ?? AvailableBarTypes.First();
		}
		if (AvailableHookTypes.Count > 0)
		{
			SelectedMainHookType = AvailableHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("90") || x.Name.Contains("Standard - 90")) ?? AvailableHookTypes.First();
			SelectedStirrupHookType = AvailableHookTypes.FirstOrDefault((RebarHookType x) => x.Name.Contains("135") || x.Name.Contains("Stirrup - 135")) ?? AvailableHookTypes.First();
		}
	}

	private void VMdeN42Wm6T()
	{
		if (!(((Element)fSDec9d76X4).Location is LocationCurve { Curve: Line curve }))
		{
			return;
		}
		XYZ endPoint = curve.GetEndPoint(0);
		XYZ endPoint2 = curve.GetEndPoint(1);
		double L = curve.Length;
		XYZ source = curve.Direction.Normalize();
		BoundingBoxXYZ boundingBoxXYZ = ((Element)fSDec9d76X4).get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return;
		}
		double z = boundingBoxXYZ.Min.Z - 1.5;
		double z2 = boundingBoxXYZ.Max.Z + 3.0;
		XYZ minimumPoint = new XYZ(boundingBoxXYZ.Min.X - 1.5, boundingBoxXYZ.Min.Y - 1.5, z);
		XYZ maximumPoint = new XYZ(boundingBoxXYZ.Max.X + 1.5, boundingBoxXYZ.Max.Y + 1.5, z2);
		Outline outline = new Outline(minimumPoint, maximumPoint);
		ElementMulticategoryFilter filter = new ElementMulticategoryFilter(new List<BuiltInCategory>
		{
			BuiltInCategory.OST_StructuralColumns,
			BuiltInCategory.OST_StructuralFraming
		});
		BoundingBoxIntersectsFilter filter2 = new BoundingBoxIntersectsFilter(outline);
		LogicalAndFilter filter3 = new LogicalAndFilter(filter, filter2);
		List<Element> list = new FilteredElementCollector(EETecMvw4W5).WherePasses(filter3).WhereElementIsNotElementType().ToList();
		List<E9j3hqJVcSN85tW2FDry> list2 = new List<E9j3hqJVcSN85tW2FDry>();
		foreach (Element item in list)
		{
			if (item.Id == ((Element)fSDec9d76X4).Id)
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox((View)null);
			if (boundingBoxXYZ2 == null)
			{
				continue;
			}
			double num = double.MaxValue;
			double num2 = double.MinValue;
			XYZ[] array = wj8ecVafsMo(boundingBoxXYZ2);
			for (int i = 0; i < array.Length; i++)
			{
				double num3 = (array[i] - endPoint).DotProduct(source);
				if (!(num3 >= num))
				{
					num = num3;
				}
				if (!(num3 <= num2))
				{
					num2 = num3;
				}
			}
			if (num < L + 1.5 && num2 > -1.5)
			{
				list2.Add(new E9j3hqJVcSN85tW2FDry
				{
					Element = item,
					MinProj = num,
					MaxProj = num2
				});
			}
		}
		list2 = list2.OrderBy((E9j3hqJVcSN85tW2FDry s) => s.MinProj).ToList();
		List<E9j3hqJVcSN85tW2FDry> list3 = new List<E9j3hqJVcSN85tW2FDry>();
		foreach (E9j3hqJVcSN85tW2FDry item2 in list2)
		{
			if (list3.Count != 0)
			{
				E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry = list3.Last();
				if (!(e9j3hqJVcSN85tW2FDry.Element.Id == item2.Element.Id) && !(Math.Abs(item2.MinProj - e9j3hqJVcSN85tW2FDry.MinProj) < 0.9842519685039369))
				{
					list3.Add(item2);
				}
			}
			else
			{
				list3.Add(item2);
			}
		}
		xU5ecr9LdxX = list3;
		E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry2 = xU5ecr9LdxX.FirstOrDefault((E9j3hqJVcSN85tW2FDry s) => s.MinProj < 1.5);
		E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry3 = xU5ecr9LdxX.LastOrDefault((E9j3hqJVcSN85tW2FDry s) => s.MaxProj > L - 1.5);
		if (e9j3hqJVcSN85tW2FDry2 != null)
		{
			YpJecQC0pc3 = e9j3hqJVcSN85tW2FDry2.Element;
		}
		else
		{
			YpJecQC0pc3 = U2KeNohf3Tu(endPoint, 1.5);
		}
		if (e9j3hqJVcSN85tW2FDry3 == null || (e9j3hqJVcSN85tW2FDry2 != null && !(e9j3hqJVcSN85tW2FDry2.Element.Id != e9j3hqJVcSN85tW2FDry3.Element.Id)))
		{
			VFJec6rfbQP = U2KeNohf3Tu(endPoint2, 1.5);
		}
		else
		{
			VFJec6rfbQP = e9j3hqJVcSN85tW2FDry3.Element;
		}
		StartSupportName = ((YpJecQC0pc3 == null) ? "Dau Console (Tudo)" : JldeNkuKXaS(YpJecQC0pc3));
		EndSupportName = ((VFJec6rfbQP != null) ? JldeNkuKXaS(VFJec6rfbQP) : "Dau Console (Tudo)");
		OnPropertyChanged("SpanCount");
	}

	private Element U2KeNohf3Tu(XYZ xyz_0, double double_9)
	{
		ElementCategoryFilter filter = new ElementCategoryFilter(BuiltInCategory.OST_StructuralFoundation);
		XYZ minimumPoint = new XYZ(xyz_0.X - double_9, xyz_0.Y - double_9, xyz_0.Z - 5.0);
		XYZ maximumPoint = new XYZ(xyz_0.X + double_9, xyz_0.Y + double_9, xyz_0.Z + 2.0);
		BoundingBoxIntersectsFilter filter2 = new BoundingBoxIntersectsFilter(new Outline(minimumPoint, maximumPoint));
		LogicalAndFilter filter3 = new LogicalAndFilter(filter, filter2);
		foreach (Element item in new FilteredElementCollector(EETecMvw4W5).WherePasses(filter3).WhereElementIsNotElementType().ToList())
		{
			if (!(item.Id == ((Element)fSDec9d76X4).Id))
			{
				return item;
			}
		}
		return null;
	}

	private string JldeNkuKXaS(Element element_2)
	{
		string text = element_2.get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
		if (string.IsNullOrEmpty(text))
		{
			text = element_2.Name;
		}
		string text2 = "Goi";
		Category category = element_2.Category;
		if (category != null)
		{
			switch ((long)category.Id.bqynAg4Pog4())
			{
			case -2001330L:
				text2 = "Cot";
				break;
			case -2001300L:
				text2 = "Mong";
				break;
			case -2001320L:
				text2 = "Dam Giao";
				break;
			}
		}
		return text2 + " [" + text + "]";
	}

	private void FIbeNAT5j7c(object object_2)
	{
		if (SelectedTopBarType == null || SelectedBottomBarType == null || SelectedStirrupBarType == null)
		{
			TaskDialog.Show("Error", "Vui long chon du loai thep!");
			return;
		}
		using TransactionGroup transactionGroup = new TransactionGroup(EETecMvw4W5, "Bo Tri Thep Dam Mong Don Gian");
		transactionGroup.Start();
		using Transaction transaction = new Transaction(EETecMvw4W5, "Ve Thep");
		transaction.Start();
		try
		{
			_003C_003Ec__DisplayClass151_0 CS_0024_003C_003E8__locals183 = new _003C_003Ec__DisplayClass151_0();
			if (!(((Element)fSDec9d76X4).Location is LocationCurve { Curve: Line curve }))
			{
				throw new Exception("Location cua dam phai la Line thang!");
			}
			CS_0024_003C_003E8__locals183.U5TJVwvgod4 = curve.GetEndPoint(0);
			curve.GetEndPoint(1);
			double length = curve.Length;
			CS_0024_003C_003E8__locals183.esEJVQQwJQL = curve.Direction.Normalize();
			Transform transform = ((Instance)fSDec9d76X4).GetTransform();
			XYZ xYZ = ((Math.Abs(CS_0024_003C_003E8__locals183.esEJVQQwJQL.Z) <= 0.999) ? XYZ.BasisZ : XYZ.BasisX);
			CS_0024_003C_003E8__locals183.SibJVrWrFMv = xYZ.CrossProduct(CS_0024_003C_003E8__locals183.esEJVQQwJQL).Normalize();
			if (CS_0024_003C_003E8__locals183.SibJVrWrFMv.IsZeroLength())
			{
				CS_0024_003C_003E8__locals183.SibJVrWrFMv = (transform.BasisY - transform.BasisY.DotProduct(CS_0024_003C_003E8__locals183.esEJVQQwJQL) * CS_0024_003C_003E8__locals183.esEJVQQwJQL).Normalize();
			}
			CS_0024_003C_003E8__locals183.BLkJVXIi6ya = CS_0024_003C_003E8__locals183.esEJVQQwJQL.CrossProduct(CS_0024_003C_003E8__locals183.SibJVrWrFMv).Normalize();
			if (!(CS_0024_003C_003E8__locals183.BLkJVXIi6ya.Z >= 0.0))
			{
				CS_0024_003C_003E8__locals183.BLkJVXIi6ya = -CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
				CS_0024_003C_003E8__locals183.SibJVrWrFMv = -CS_0024_003C_003E8__locals183.SibJVrWrFMv;
			}
			double num = BeamWidthMm / 304.8;
			double num2 = BeamHeightMm / 304.8;
			double num3 = CoverMm / 304.8;
			double num4 = 125.0 / 762.0;
			wE2eNFB0kD6(EETecMvw4W5, (FamilyInstance)fSDec9d76X4, CoverMm);
			BoundingBoxXYZ boundingBoxXYZ = ((Element)fSDec9d76X4).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				goto IL_08db;
			}
			Options options = new Options
			{
				DetailLevel = ViewDetailLevel.Fine
			};
			GeometryElement geometryElement = ((Element)fSDec9d76X4).get_Geometry(options);
			object obj;
			if ((object)geometryElement == null)
			{
				obj = null;
			}
			else
			{
				obj = geometryElement.GetBoundingBox();
				if (obj != null)
				{
					goto IL_10ae;
				}
			}
			obj = new BoundingBoxXYZ
			{
				Min = CS_0024_003C_003E8__locals183.U5TJVwvgod4 - new XYZ(1.0, 1.0, 1.0),
				Max = CS_0024_003C_003E8__locals183.U5TJVwvgod4 + new XYZ(1.0, 1.0, 1.0)
			};
			goto IL_10ae;
			IL_10ae:
			boundingBoxXYZ = (BoundingBoxXYZ)obj;
			goto IL_08db;
			IL_0ae5:
			object obj2;
			string text = (string)obj2;
			List<Rebar> list = new List<Rebar>();
			double num5 = num3;
			double num6 = length - num3;
			if (YpJecQC0pc3 != null)
			{
				BoundingBoxXYZ boundingBoxXYZ2 = YpJecQC0pc3.get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					double num7 = double.MaxValue;
					double num8 = double.MinValue;
					XYZ[] array = wj8ecVafsMo(boundingBoxXYZ2);
					for (int i = 0; i < array.Length; i++)
					{
						double num9 = (array[i] - CS_0024_003C_003E8__locals183.U5TJVwvgod4).DotProduct(CS_0024_003C_003E8__locals183.esEJVQQwJQL);
						if (!(num9 >= num7))
						{
							num7 = num9;
						}
						if (!(num9 <= num8))
						{
							num8 = num9;
						}
					}
					num5 = num7 + num4;
				}
			}
			if (VFJec6rfbQP != null)
			{
				BoundingBoxXYZ boundingBoxXYZ3 = VFJec6rfbQP.get_BoundingBox((View)null);
				if (boundingBoxXYZ3 != null)
				{
					double num10 = double.MaxValue;
					double num11 = double.MinValue;
					XYZ[] array = wj8ecVafsMo(boundingBoxXYZ3);
					for (int i = 0; i < array.Length; i++)
					{
						double num12 = (array[i] - CS_0024_003C_003E8__locals183.U5TJVwvgod4).DotProduct(CS_0024_003C_003E8__locals183.esEJVQQwJQL);
						if (num12 < num10)
						{
							num10 = num12;
						}
						if (num12 > num11)
						{
							num11 = num12;
						}
					}
					num6 = num11 - num4;
				}
			}
			if (!(num5 >= num3))
			{
				num5 = num3;
			}
			if (!(num6 <= length - num3))
			{
				num6 = length - num3;
			}
			double num13 = 125.0 / 762.0;
			double double_ = StirrupSpacingDense / 304.8;
			double num14 = StirrupSpacingSparse / 304.8;
			if (xU5ecr9LdxX.Count > 1)
			{
				for (int j = 0; j < xU5ecr9LdxX.Count - 1; j++)
				{
					E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry = xU5ecr9LdxX[j];
					E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry2 = xU5ecr9LdxX[j + 1];
					double num15 = e9j3hqJVcSN85tW2FDry.MaxProj;
					double num16 = e9j3hqJVcSN85tW2FDry2.MinProj;
					if (!(num15 >= 0.0))
					{
						num15 = 0.0;
					}
					if (!(num16 <= length))
					{
						num16 = length;
					}
					double num17 = num16 - num15;
					if (num17 <= 125.0 / 381.0)
					{
						continue;
					}
					if (IsZoneMethod)
					{
						DEeeNYhI3MB(num15, num16, num17, num13, double_, num14, num, num2, num3, CS_0024_003C_003E8__locals183.esEJVQQwJQL, CS_0024_003C_003E8__locals183.SibJVrWrFMv, CS_0024_003C_003E8__locals183.BLkJVXIi6ya, (double xDist) =>
						{
							double num45 = CS_0024_003C_003E8__locals183.XEqJVGD5Em7 + (xDist - CS_0024_003C_003E8__locals183.yB6JVvnNCA6) * CS_0024_003C_003E8__locals183.hjeJVhOPjub;
							return CS_0024_003C_003E8__locals183.U5TJVwvgod4 + xDist * CS_0024_003C_003E8__locals183.esEJVQQwJQL + CS_0024_003C_003E8__locals183.ulDJV67dMGJ * CS_0024_003C_003E8__locals183.SibJVrWrFMv + (num45 - CS_0024_003C_003E8__locals183.U5TJVwvgod4.Z) * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
						}, (double xDist) =>
						{
							double num45 = CS_0024_003C_003E8__locals183.HEgJVbtcc3n + (xDist - CS_0024_003C_003E8__locals183.yB6JVvnNCA6) * CS_0024_003C_003E8__locals183.orQJVBmWrqW;
							return CS_0024_003C_003E8__locals183.U5TJVwvgod4 + xDist * CS_0024_003C_003E8__locals183.esEJVQQwJQL + CS_0024_003C_003E8__locals183.ulDJV67dMGJ * CS_0024_003C_003E8__locals183.SibJVrWrFMv + (num45 - CS_0024_003C_003E8__locals183.U5TJVwvgod4.Z) * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
						}, text, $"Nhip {j + 1}", list);
						continue;
					}
					double num18 = num17 - 2.0 * num13;
					if (num18 > 0.0)
					{
						braeNdrnYxH(num15 + num13, num18, num14, num, num2, num3, CS_0024_003C_003E8__locals183.esEJVQQwJQL, CS_0024_003C_003E8__locals183.SibJVrWrFMv, CS_0024_003C_003E8__locals183.BLkJVXIi6ya, (double xDist) =>
						{
							double num45 = CS_0024_003C_003E8__locals183.XEqJVGD5Em7 + (xDist - CS_0024_003C_003E8__locals183.yB6JVvnNCA6) * CS_0024_003C_003E8__locals183.hjeJVhOPjub;
							return CS_0024_003C_003E8__locals183.U5TJVwvgod4 + xDist * CS_0024_003C_003E8__locals183.esEJVQQwJQL + CS_0024_003C_003E8__locals183.ulDJV67dMGJ * CS_0024_003C_003E8__locals183.SibJVrWrFMv + (num45 - CS_0024_003C_003E8__locals183.U5TJVwvgod4.Z) * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
						}, (double xDist) =>
						{
							double num45 = CS_0024_003C_003E8__locals183.HEgJVbtcc3n + (xDist - CS_0024_003C_003E8__locals183.yB6JVvnNCA6) * CS_0024_003C_003E8__locals183.orQJVBmWrqW;
							return CS_0024_003C_003E8__locals183.U5TJVwvgod4 + xDist * CS_0024_003C_003E8__locals183.esEJVQQwJQL + CS_0024_003C_003E8__locals183.ulDJV67dMGJ * CS_0024_003C_003E8__locals183.SibJVrWrFMv + (num45 - CS_0024_003C_003E8__locals183.U5TJVwvgod4.Z) * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
						}, text, $"Thep dai chia deu Nhip {j + 1}", list);
					}
				}
			}
			else
			{
				double num19 = length;
				double num20 = 0.0;
				double num21 = length;
				if (YpJecQC0pc3 != null)
				{
					E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry3 = xU5ecr9LdxX.FirstOrDefault((E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry_0) => e9j3hqJVcSN85tW2FDry_0.Element.Id == YpJecQC0pc3.Id);
					if (e9j3hqJVcSN85tW2FDry3 != null)
					{
						num20 = e9j3hqJVcSN85tW2FDry3.MaxProj;
					}
				}
				if (VFJec6rfbQP != null)
				{
					E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry4 = xU5ecr9LdxX.FirstOrDefault((E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry_0) => e9j3hqJVcSN85tW2FDry_0.Element.Id == VFJec6rfbQP.Id);
					if (e9j3hqJVcSN85tW2FDry4 != null)
					{
						num21 = e9j3hqJVcSN85tW2FDry4.MinProj;
					}
				}
				if (!(num20 >= 0.0))
				{
					num20 = 0.0;
				}
				if (!(num21 <= length))
				{
					num21 = length;
				}
				num19 = num21 - num20;
				if (num19 > 0.0)
				{
					if (IsZoneMethod)
					{
						DEeeNYhI3MB(num20, num21, num19, num13, double_, num14, num, num2, num3, CS_0024_003C_003E8__locals183.esEJVQQwJQL, CS_0024_003C_003E8__locals183.SibJVrWrFMv, CS_0024_003C_003E8__locals183.BLkJVXIi6ya, (double xDist) =>
						{
							double num45 = CS_0024_003C_003E8__locals183.XEqJVGD5Em7 + (xDist - CS_0024_003C_003E8__locals183.yB6JVvnNCA6) * CS_0024_003C_003E8__locals183.hjeJVhOPjub;
							return CS_0024_003C_003E8__locals183.U5TJVwvgod4 + xDist * CS_0024_003C_003E8__locals183.esEJVQQwJQL + CS_0024_003C_003E8__locals183.ulDJV67dMGJ * CS_0024_003C_003E8__locals183.SibJVrWrFMv + (num45 - CS_0024_003C_003E8__locals183.U5TJVwvgod4.Z) * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
						}, (double xDist) =>
						{
							double num45 = CS_0024_003C_003E8__locals183.HEgJVbtcc3n + (xDist - CS_0024_003C_003E8__locals183.yB6JVvnNCA6) * CS_0024_003C_003E8__locals183.orQJVBmWrqW;
							return CS_0024_003C_003E8__locals183.U5TJVwvgod4 + xDist * CS_0024_003C_003E8__locals183.esEJVQQwJQL + CS_0024_003C_003E8__locals183.ulDJV67dMGJ * CS_0024_003C_003E8__locals183.SibJVrWrFMv + (num45 - CS_0024_003C_003E8__locals183.U5TJVwvgod4.Z) * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
						}, text, "Nhip 1", list);
					}
					else
					{
						double num22 = num19 - 2.0 * num13;
						if (num22 > 0.0)
						{
							braeNdrnYxH(num20 + num13, num22, num14, num, num2, num3, CS_0024_003C_003E8__locals183.esEJVQQwJQL, CS_0024_003C_003E8__locals183.SibJVrWrFMv, CS_0024_003C_003E8__locals183.BLkJVXIi6ya, (double xDist) =>
							{
								double num45 = CS_0024_003C_003E8__locals183.XEqJVGD5Em7 + (xDist - CS_0024_003C_003E8__locals183.yB6JVvnNCA6) * CS_0024_003C_003E8__locals183.hjeJVhOPjub;
								return CS_0024_003C_003E8__locals183.U5TJVwvgod4 + xDist * CS_0024_003C_003E8__locals183.esEJVQQwJQL + CS_0024_003C_003E8__locals183.ulDJV67dMGJ * CS_0024_003C_003E8__locals183.SibJVrWrFMv + (num45 - CS_0024_003C_003E8__locals183.U5TJVwvgod4.Z) * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
							}, (double xDist) =>
							{
								double num45 = CS_0024_003C_003E8__locals183.HEgJVbtcc3n + (xDist - CS_0024_003C_003E8__locals183.yB6JVvnNCA6) * CS_0024_003C_003E8__locals183.orQJVBmWrqW;
								return CS_0024_003C_003E8__locals183.U5TJVwvgod4 + xDist * CS_0024_003C_003E8__locals183.esEJVQQwJQL + CS_0024_003C_003E8__locals183.ulDJV67dMGJ * CS_0024_003C_003E8__locals183.SibJVrWrFMv + (num45 - CS_0024_003C_003E8__locals183.U5TJVwvgod4.Z) * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
							}, text, "Thep dai chia deu Nhip 1", list);
						}
					}
				}
			}
			int topBarQty = TopBarQty;
			Rebar rebar = null;
			double barModelDiameter;
			double barModelDiameter2;
			double barModelDiameter3;
			if (topBarQty > 0)
			{
				double num23 = (0.0 - num) / 2.0 + num3 + barModelDiameter + barModelDiameter2 / 2.0;
				double arrayLength = num / 2.0 - num3 - barModelDiameter - barModelDiameter2 / 2.0 - num23;
				double num24 = 0.0 - num3 - barModelDiameter - barModelDiameter2 / 2.0;
				double num25 = TopHookLengthMm / 304.8;
				if (UseTopHooks && SelectedTopHookMethod == "Đến mép thép dưới")
				{
					num25 = num2 - 2.0 * num3 - 2.0 * barModelDiameter - barModelDiameter2 / 2.0 - barModelDiameter3;
				}
				if (num25 < 0.49212598425196846)
				{
					num25 = 0.49212598425196846;
				}
				XYZ xYZ2 = CS_0024_003C_003E8__locals183.oLLJVJJjdOS(num5) + num23 * CS_0024_003C_003E8__locals183.SibJVrWrFMv + num24 * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
				XYZ xYZ3 = CS_0024_003C_003E8__locals183.oLLJVJJjdOS(num6) + num23 * CS_0024_003C_003E8__locals183.SibJVrWrFMv + num24 * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
				List<Curve> list2 = new List<Curve>();
				if (UseTopHooks)
				{
					XYZ endpoint = xYZ2 - num25 * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
					XYZ endpoint2 = xYZ3 - num25 * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
					list2.Add(Line.CreateBound(endpoint, xYZ2));
					list2.Add(Line.CreateBound(xYZ2, xYZ3));
					list2.Add(Line.CreateBound(xYZ3, endpoint2));
				}
				else
				{
					list2.Add(Line.CreateBound(xYZ2, xYZ3));
				}
				rebar = RebarApiCompat.CreateFromCurves(EETecMvw4W5, RebarStyle.Standard, SelectedTopBarType, null, null, fSDec9d76X4, CS_0024_003C_003E8__locals183.SibJVrWrFMv, list2, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar != null)
				{
					RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
					if (topBarQty <= 1)
					{
						shapeDrivenAccessor.SetLayoutAsSingle();
					}
					else
					{
						bool barsOnNormalSide = shapeDrivenAccessor.Normal.IsZeroLength() || CS_0024_003C_003E8__locals183.SibJVrWrFMv.DotProduct(shapeDrivenAccessor.Normal) >= 0.0;
						shapeDrivenAccessor.SetLayoutAsFixedNumber(topBarQty, arrayLength, barsOnNormalSide, includeFirstBar: true, includeLastBar: true);
					}
					JMVecn5Qmhr(rebar, "ThepChu", text);
					list.Add(rebar);
				}
			}
			int bottomBarQty = BottomBarQty;
			Rebar rebar2 = null;
			if (bottomBarQty > 0)
			{
				double num26 = (0.0 - num) / 2.0 + num3 + barModelDiameter + barModelDiameter3 / 2.0;
				double arrayLength2 = num / 2.0 - num3 - barModelDiameter - barModelDiameter3 / 2.0 - num26;
				double num27 = num3 + barModelDiameter + barModelDiameter3 / 2.0;
				double num28 = BottomHookLengthMm / 304.8;
				if (!(num28 >= 0.49212598425196846))
				{
					num28 = 0.49212598425196846;
				}
				XYZ xYZ4 = CS_0024_003C_003E8__locals183.nfPJVDfBN0n(num5) + num26 * CS_0024_003C_003E8__locals183.SibJVrWrFMv + num27 * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
				XYZ xYZ5 = CS_0024_003C_003E8__locals183.nfPJVDfBN0n(num6) + num26 * CS_0024_003C_003E8__locals183.SibJVrWrFMv + num27 * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
				List<Curve> list3 = new List<Curve>();
				if (!UseBottomHooks)
				{
					list3.Add(Line.CreateBound(xYZ4, xYZ5));
				}
				else
				{
					XYZ endpoint3 = xYZ4 + num28 * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
					XYZ endpoint4 = xYZ5 + num28 * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
					list3.Add(Line.CreateBound(endpoint3, xYZ4));
					list3.Add(Line.CreateBound(xYZ4, xYZ5));
					list3.Add(Line.CreateBound(xYZ5, endpoint4));
				}
				rebar2 = RebarApiCompat.CreateFromCurves(EETecMvw4W5, RebarStyle.Standard, SelectedBottomBarType, null, null, fSDec9d76X4, CS_0024_003C_003E8__locals183.SibJVrWrFMv, list3, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
				if (rebar2 != null)
				{
					RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar2.GetShapeDrivenAccessor();
					if (bottomBarQty <= 1)
					{
						shapeDrivenAccessor2.SetLayoutAsSingle();
					}
					else
					{
						bool barsOnNormalSide2 = shapeDrivenAccessor2.Normal.IsZeroLength() || CS_0024_003C_003E8__locals183.SibJVrWrFMv.DotProduct(shapeDrivenAccessor2.Normal) >= 0.0;
						shapeDrivenAccessor2.SetLayoutAsFixedNumber(bottomBarQty, arrayLength2, barsOnNormalSide2, includeFirstBar: true, includeLastBar: true);
					}
					JMVecn5Qmhr(rebar2, "ThepChu", text);
					list.Add(rebar2);
				}
			}
			int num29 = (UseSideBars ? SideBarLayers : 0);
			double barModelDiameter4;
			double barModelDiameter5;
			if (num29 > 0)
			{
				double num30 = num3 + barModelDiameter + barModelDiameter2;
				double num31 = (num2 - num30 - (num3 + barModelDiameter + barModelDiameter3)) / (double)(num29 + 1);
				double num32 = (0.0 - num) / 2.0 + num3 + barModelDiameter + barModelDiameter4 / 2.0;
				double arrayLength3 = num / 2.0 - num3 - barModelDiameter - barModelDiameter4 / 2.0 - num32;
				double double_2 = (0.0 - num) / 2.0 + num3;
				double double_3 = num / 2.0 - num3;
				for (int num33 = 1; num33 <= num29; num33++)
				{
					double num34 = num3 + barModelDiameter + barModelDiameter3 + (double)num33 * num31;
					XYZ endpoint5 = CS_0024_003C_003E8__locals183.nfPJVDfBN0n(num3) + num32 * CS_0024_003C_003E8__locals183.SibJVrWrFMv + num34 * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
					XYZ endpoint6 = CS_0024_003C_003E8__locals183.nfPJVDfBN0n(length - num3) + num32 * CS_0024_003C_003E8__locals183.SibJVrWrFMv + num34 * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
					List<Curve> curves = new List<Curve> { Line.CreateBound(endpoint5, endpoint6) };
					Rebar rebar3 = RebarApiCompat.CreateFromCurves(EETecMvw4W5, RebarStyle.Standard, SelectedSideBarType, null, null, fSDec9d76X4, CS_0024_003C_003E8__locals183.SibJVrWrFMv, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Left, useExistingShapeIfPossible: true, createNewShape: true);
					if (rebar3 != null)
					{
						RebarShapeDrivenAccessor shapeDrivenAccessor3 = rebar3.GetShapeDrivenAccessor();
						bool barsOnNormalSide3 = shapeDrivenAccessor3.Normal.IsZeroLength() || CS_0024_003C_003E8__locals183.SibJVrWrFMv.DotProduct(shapeDrivenAccessor3.Normal) >= 0.0;
						shapeDrivenAccessor3.SetLayoutAsFixedNumber(2, arrayLength3, barsOnNormalSide3, includeFirstBar: true, includeLastBar: true);
						JMVecn5Qmhr(rebar3, "ThepChu", text);
						list.Add(rebar3);
					}
					double double_4 = num34 - (barModelDiameter4 + barModelDiameter5) / 2.0;
					if (xU5ecr9LdxX.Count > 1)
					{
						for (int num35 = 0; num35 < xU5ecr9LdxX.Count - 1; num35++)
						{
							double maxProj = xU5ecr9LdxX[num35].MaxProj;
							double num36 = xU5ecr9LdxX[num35 + 1].MinProj - maxProj - 2.0 * num13;
							if (!(num36 <= 0.0))
							{
								ml6eNtPoj3q(maxProj + num13, num36, double_2, double_3, double_4, CS_0024_003C_003E8__locals183.esEJVQQwJQL, CS_0024_003C_003E8__locals183.SibJVrWrFMv, CS_0024_003C_003E8__locals183.BLkJVXIi6ya, (double xDist) =>
								{
									double num45 = CS_0024_003C_003E8__locals183.XEqJVGD5Em7 + (xDist - CS_0024_003C_003E8__locals183.yB6JVvnNCA6) * CS_0024_003C_003E8__locals183.hjeJVhOPjub;
									return CS_0024_003C_003E8__locals183.U5TJVwvgod4 + xDist * CS_0024_003C_003E8__locals183.esEJVQQwJQL + CS_0024_003C_003E8__locals183.ulDJV67dMGJ * CS_0024_003C_003E8__locals183.SibJVrWrFMv + (num45 - CS_0024_003C_003E8__locals183.U5TJVwvgod4.Z) * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
								}, text, $"Dai moc L{num33} Nhip {num35 + 1}", list);
							}
						}
						continue;
					}
					double num37 = 0.0;
					double num38 = length;
					if (YpJecQC0pc3 != null)
					{
						E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry5 = xU5ecr9LdxX.FirstOrDefault((E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry_0) => e9j3hqJVcSN85tW2FDry_0.Element.Id == YpJecQC0pc3.Id);
						if (e9j3hqJVcSN85tW2FDry5 != null)
						{
							num37 = e9j3hqJVcSN85tW2FDry5.MaxProj;
						}
					}
					if (VFJec6rfbQP != null)
					{
						E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry6 = xU5ecr9LdxX.FirstOrDefault((E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry_0) => e9j3hqJVcSN85tW2FDry_0.Element.Id == VFJec6rfbQP.Id);
						if (e9j3hqJVcSN85tW2FDry6 != null)
						{
							num38 = e9j3hqJVcSN85tW2FDry6.MinProj;
						}
					}
					double num39 = num38 - num37 - 2.0 * num13;
					if (!(num39 <= 0.0))
					{
						ml6eNtPoj3q(num37 + num13, num39, double_2, double_3, double_4, CS_0024_003C_003E8__locals183.esEJVQQwJQL, CS_0024_003C_003E8__locals183.SibJVrWrFMv, CS_0024_003C_003E8__locals183.BLkJVXIi6ya, (double xDist) =>
						{
							double num45 = CS_0024_003C_003E8__locals183.XEqJVGD5Em7 + (xDist - CS_0024_003C_003E8__locals183.yB6JVvnNCA6) * CS_0024_003C_003E8__locals183.hjeJVhOPjub;
							return CS_0024_003C_003E8__locals183.U5TJVwvgod4 + xDist * CS_0024_003C_003E8__locals183.esEJVQQwJQL + CS_0024_003C_003E8__locals183.ulDJV67dMGJ * CS_0024_003C_003E8__locals183.SibJVrWrFMv + (num45 - CS_0024_003C_003E8__locals183.U5TJVwvgod4.Z) * CS_0024_003C_003E8__locals183.BLkJVXIi6ya;
						}, text, $"Dai moc L{num33}", list);
					}
				}
			}
			EETecMvw4W5.Regenerate();
			foreach (Rebar item in list)
			{
				if (item != null && item.IsValidObject && ((Element)item).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.AsString() == "ThepChu")
				{
					RebarApiCompat.EUneVZb3gip(item, (Element)fSDec9d76X4, list);
				}
			}
			transaction.Commit();
			transactionGroup.Assimilate();
			SaveCurrentSettings();
			TaskDialog.Show("Thanh Cong", "Da bo tri thep dam mong don gian thanh cong!");
			CloseAction?.Invoke();
			return;
			IL_08db:
			XYZ xYZ6 = 0.5 * (boundingBoxXYZ.Min + boundingBoxXYZ.Max);
			CS_0024_003C_003E8__locals183.ulDJV67dMGJ = 0.0;
			try
			{
				IntersectionResult intersectionResult = Line.CreateUnbound(CS_0024_003C_003E8__locals183.U5TJVwvgod4, CS_0024_003C_003E8__locals183.esEJVQQwJQL).Project(xYZ6);
				double num40 = ((intersectionResult != null) ? (xYZ6 - intersectionResult.XYZPoint).DotProduct(CS_0024_003C_003E8__locals183.SibJVrWrFMv) : (xYZ6 - CS_0024_003C_003E8__locals183.U5TJVwvgod4).DotProduct(CS_0024_003C_003E8__locals183.SibJVrWrFMv));
				if (Math.Abs(num40) <= num * 0.65)
				{
					CS_0024_003C_003E8__locals183.ulDJV67dMGJ = num40;
				}
			}
			catch
			{
				double num41 = (xYZ6 - CS_0024_003C_003E8__locals183.U5TJVwvgod4).DotProduct(CS_0024_003C_003E8__locals183.SibJVrWrFMv);
				if (Math.Abs(num41) <= num * 0.65)
				{
					CS_0024_003C_003E8__locals183.ulDJV67dMGJ = num41;
				}
			}
			CS_0024_003C_003E8__locals183.yB6JVvnNCA6 = length * 0.3;
			double num42 = length * 0.7;
			XYZ xyz_ = CS_0024_003C_003E8__locals183.U5TJVwvgod4 + CS_0024_003C_003E8__locals183.esEJVQQwJQL * CS_0024_003C_003E8__locals183.yB6JVvnNCA6;
			XYZ xyz_2 = CS_0024_003C_003E8__locals183.U5TJVwvgod4 + CS_0024_003C_003E8__locals183.esEJVQQwJQL * num42;
			CS_0024_003C_003E8__locals183.HEgJVbtcc3n = icGeNzOVHp3((Element)fSDec9d76X4, xyz_, bool_3: true);
			double num43 = icGeNzOVHp3((Element)fSDec9d76X4, xyz_2, bool_3: true);
			CS_0024_003C_003E8__locals183.XEqJVGD5Em7 = CS_0024_003C_003E8__locals183.HEgJVbtcc3n - num2;
			double num44 = num42 - CS_0024_003C_003E8__locals183.yB6JVvnNCA6;
			CS_0024_003C_003E8__locals183.orQJVBmWrqW = ((num44 <= 0.001) ? 0.0 : ((num43 - CS_0024_003C_003E8__locals183.HEgJVbtcc3n) / num44));
			CS_0024_003C_003E8__locals183.hjeJVhOPjub = CS_0024_003C_003E8__locals183.orQJVBmWrqW;
			barModelDiameter = SelectedStirrupBarType.BarModelDiameter;
			barModelDiameter2 = SelectedTopBarType.BarModelDiameter;
			barModelDiameter3 = SelectedBottomBarType.BarModelDiameter;
			barModelDiameter4 = SelectedSideBarType.BarModelDiameter;
			barModelDiameter5 = SelectedCrossTieBarType.BarModelDiameter;
			Parameter parameter = ((Element)fSDec9d76X4).get_Parameter(BuiltInParameter.DOOR_NUMBER);
			if (parameter == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = parameter.AsString();
				if (obj2 != null)
				{
					goto IL_0ae5;
				}
			}
			obj2 = "DM1";
			goto IL_0ae5;
		}
		catch (Exception ex)
		{
			transaction.RollBack();
			transactionGroup.RollBack();
			TaskDialog.Show("Loi", "Loi khi tao thep: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void wE2eNFB0kD6(Document document_1, FamilyInstance familyInstance_0, double double_9)
	{
		try
		{
			double gFbJV2htbPR = double_9 / 304.8;
			RebarCoverType rebarCoverType = new FilteredElementCollector(document_1).OfClass(typeof(RebarCoverType)).Cast<RebarCoverType>().FirstOrDefault((RebarCoverType c) => Math.Abs(c.CoverDistance - gFbJV2htbPR) < 0.0016404199475065617);
			if (rebarCoverType == null)
			{
				rebarCoverType = RebarCoverType.Create(document_1, $"HT_Cover_{double_9}mm", gFbJV2htbPR);
			}
			if (rebarCoverType != null)
			{
				((Element)familyInstance_0).get_Parameter(BuiltInParameter.CLEAR_COVER_TOP)?.Set(rebarCoverType.Id);
				((Element)familyInstance_0).get_Parameter(BuiltInParameter.CLEAR_COVER_BOTTOM)?.Set(rebarCoverType.Id);
				((Element)familyInstance_0).get_Parameter(BuiltInParameter.CLEAR_COVER_OTHER)?.Set(rebarCoverType.Id);
			}
		}
		catch
		{
		}
	}

	private void DEeeNYhI3MB(double double_9, double double_10, double double_11, double double_12, double double_13, double double_14, double double_15, double double_16, double double_17, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, Func<double, XYZ> func_0, Func<double, XYZ> func_1, string string_3, string string_4, List<Rebar> list_4)
	{
		double num = double_11 / 4.0;
		double num2 = num - double_12;
		if (!(num2 <= 0.0))
		{
			braeNdrnYxH(double_9 + double_12, num2, double_13, double_15, double_16, double_17, xyz_0, xyz_1, xyz_2, func_0, func_1, string_3, "Dai " + string_4 + " Zone 1", list_4);
		}
		double num3 = double_11 / 2.0;
		if (!(num3 <= 0.0))
		{
			braeNdrnYxH(double_9 + num, num3, double_14, double_15, double_16, double_17, xyz_0, xyz_1, xyz_2, func_0, func_1, string_3, "Dai " + string_4 + " Zone 2", list_4);
		}
		double num4 = double_11 / 4.0;
		double num5 = num4 - double_12;
		if (num5 > 0.0)
		{
			braeNdrnYxH(double_10 - num4, num5, double_13, double_15, double_16, double_17, xyz_0, xyz_1, xyz_2, func_0, func_1, string_3, "Dai " + string_4 + " Zone 3", list_4);
		}
	}

	private void braeNdrnYxH(double double_9, double double_10, double double_11, double double_12, double double_13, double double_14, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, Func<double, XYZ> func_0, Func<double, XYZ> func_1, string string_3, string string_4, List<Rebar> list_4)
	{
		double num = ((SelectedStirrupBarType == null) ? (10.0 / 381.0) : SelectedStirrupBarType.XyyndMBU1Rg());
		if (!(num > 0.0))
		{
			num = 10.0 / 381.0;
		}
		double num2 = num / 2.0;
		XYZ xYZ = func_0(double_9);
		XYZ xYZ2 = func_1(double_9);
		double num3 = double_12 / 2.0 - double_14 - num2;
		if (!(num3 > 0.01))
		{
			num3 = double_12 / 2.0 - double_14;
		}
		XYZ xYZ3 = xYZ2 - num3 * xyz_1 - (double_14 + num2) * xyz_2;
		XYZ xYZ4 = xYZ2 + num3 * xyz_1 - (double_14 + num2) * xyz_2;
		XYZ xYZ5 = xYZ + num3 * xyz_1 + (double_14 + num2) * xyz_2;
		XYZ xYZ6 = xYZ - num3 * xyz_1 + (double_14 + num2) * xyz_2;
		List<Curve> curves = new List<Curve>
		{
			Line.CreateBound(xYZ3, xYZ4),
			Line.CreateBound(xYZ4, xYZ5),
			Line.CreateBound(xYZ5, xYZ6),
			Line.CreateBound(xYZ6, xYZ3)
		};
		RebarHookType rebarHookType = SelectedStirrupHookType ?? new FilteredElementCollector(EETecMvw4W5).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
		Rebar rebar = RebarApiCompat.CreateFromCurves(EETecMvw4W5, RebarStyle.StirrupTie, SelectedStirrupBarType, rebarHookType, rebarHookType, fSDec9d76X4, xyz_0, curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: false);
		if (rebar == null)
		{
			rebar = RebarApiCompat.CreateFromCurves(EETecMvw4W5, RebarStyle.StirrupTie, SelectedStirrupBarType, null, null, fSDec9d76X4, xyz_0, curves, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
		}
		if (rebar == null)
		{
			return;
		}
		try
		{
			EETecMvw4W5.Regenerate();
			RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
			if (shapeDrivenAccessor != null)
			{
				ElementId shapeId = rebar.GetShapeId();
				if (!(EETecMvw4W5.GetElement(shapeId) is RebarShape rebarShape) || (!rebarShape.Name.Contains("M_T1") && !rebarShape.Name.Contains("T1")))
				{
					RebarShape rebarShape2 = new FilteredElementCollector(EETecMvw4W5).OfClass(typeof(RebarShape)).Cast<RebarShape>().FirstOrDefault((RebarShape s) => s.Name.Contains("M_T1") || s.Name.Contains("T1"));
					if (rebarShape2 != null)
					{
						try
						{
							shapeDrivenAccessor.SetRebarShapeId(rebarShape2.Id);
						}
						catch
						{
						}
					}
				}
			}
			bUdeNpOwdKn(rebar, xYZ3, xYZ4, xYZ5, xYZ6, xyz_1, xyz_2);
		}
		catch
		{
		}
		if (rebarHookType != null)
		{
			Parameter parameter = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_ELEM_HOOK_START_TYPE);
			if (parameter != null && !parameter.IsReadOnly && parameter.AsElementId() == ElementId.InvalidElementId)
			{
				parameter.Set(rebarHookType.Id);
			}
			Parameter parameter2 = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_ELEM_HOOK_END_TYPE);
			if (parameter2 != null && !parameter2.IsReadOnly && parameter2.AsElementId() == ElementId.InvalidElementId)
			{
				parameter2.Set(rebarHookType.Id);
			}
		}
		RebarShapeDrivenAccessor shapeDrivenAccessor2 = rebar.GetShapeDrivenAccessor();
		XYZ normal = shapeDrivenAccessor2.Normal;
		bool barsOnNormalSide = normal.IsZeroLength() || xyz_0.DotProduct(normal) >= 0.0;
		shapeDrivenAccessor2.SetLayoutAsMaximumSpacing(double_11, double_10, barsOnNormalSide, includeFirstBar: true, includeLastBar: true);
		JMVecn5Qmhr(rebar, string_4, string_3);
		list_4.Add(rebar);
	}

	private void bUdeNpOwdKn(Rebar rebar_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, XYZ xyz_4, XYZ xyz_5)
	{
		if (rebar_0 == null)
		{
			return;
		}
		try
		{
			rebar_0.Document.Regenerate();
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, true, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves == null || centerlineCurves.Count < 2)
			{
				return;
			}
			XYZ endPoint = centerlineCurves[0].GetEndPoint(0);
			XYZ endPoint2 = centerlineCurves[centerlineCurves.Count - 1].GetEndPoint(1);
			double num = Math.Max(xyz_0.DotProduct(xyz_5), xyz_1.DotProduct(xyz_5));
			double num2 = Math.Min(xyz_0.DotProduct(xyz_4), xyz_3.DotProduct(xyz_4));
			double num3 = Math.Max(xyz_1.DotProduct(xyz_4), xyz_2.DotProduct(xyz_4));
			double num4 = endPoint.DotProduct(xyz_5);
			double num5 = endPoint2.DotProduct(xyz_5);
			double num6 = endPoint.DotProduct(xyz_4);
			double num7 = endPoint2.DotProduct(xyz_4);
			double num8 = 0.05;
			bool flag = !(num4 <= num + num8) || num6 < num2 - num8 || num6 > num3 + num8;
			bool flag2 = !(num5 <= num + num8) || num7 < num2 - num8 || num7 > num3 + num8;
			if (!(flag | flag2))
			{
				return;
			}
			RebarShapeDrivenAccessor shapeDrivenAccessor = rebar_0.GetShapeDrivenAccessor();
			if (shapeDrivenAccessor == null)
			{
				return;
			}
			Type type = shapeDrivenAccessor.GetType();
			MethodInfo methodInfo = type.GetMethod("GetHookOrientation") ?? type.GetMethod("GetTerminationOrientation");
			MethodInfo methodInfo2 = type.GetMethod("SetHookOrientation") ?? type.GetMethod("SetTerminationOrientation");
			if (methodInfo != null && methodInfo2 != null)
			{
				Type parameterType = methodInfo2.GetParameters()[1].ParameterType;
				object obj = Enum.Parse(parameterType, "Left");
				object obj2 = Enum.Parse(parameterType, "Right");
				if (flag)
				{
					object obj3 = ((!(methodInfo.Invoke(shapeDrivenAccessor, new object[1] { 0 })?.ToString() == "Right")) ? obj2 : obj);
					methodInfo2.Invoke(shapeDrivenAccessor, new object[2] { 0, obj3 });
				}
				if (flag2)
				{
					object obj4 = ((!(methodInfo.Invoke(shapeDrivenAccessor, new object[1] { 1 })?.ToString() == "Right")) ? obj2 : obj);
					methodInfo2.Invoke(shapeDrivenAccessor, new object[2] { 1, obj4 });
				}
			}
		}
		catch
		{
		}
	}

	private void ml6eNtPoj3q(double double_9, double double_10, double double_11, double double_12, double double_13, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, Func<double, XYZ> func_0, string string_3, string string_4, List<Rebar> list_4)
	{
		XYZ endpoint = func_0(double_9) + double_11 * xyz_1 + double_13 * xyz_2;
		XYZ endpoint2 = func_0(double_9) + double_12 * xyz_1 + double_13 * xyz_2;
		List<Curve> curves = new List<Curve> { Line.CreateBound(endpoint, endpoint2) };
		Rebar rebar = RebarApiCompat.CreateFromCurves(EETecMvw4W5, RebarStyle.StirrupTie, SelectedCrossTieBarType, SelectedStirrupHookType, SelectedStirrupHookType, fSDec9d76X4, xyz_0, curves, HTRebarHookOrientation.Left, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
		if (rebar == null)
		{
			return;
		}
		RebarShape rebarShape = new FilteredElementCollector(EETecMvw4W5).OfClass(typeof(RebarShape)).Cast<RebarShape>().FirstOrDefault((RebarShape s) => s.Name.Contains("M_01"));
		if (rebarShape != null)
		{
			try
			{
				rebar.GetShapeDrivenAccessor().SetRebarShapeId(rebarShape.Id);
			}
			catch
			{
			}
		}
		double spacing = CrossTieSpacing / 304.8;
		RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
		XYZ normal = shapeDrivenAccessor.Normal;
		bool barsOnNormalSide = normal.IsZeroLength() || xyz_0.DotProduct(normal) >= 0.0;
		shapeDrivenAccessor.SetLayoutAsMaximumSpacing(spacing, double_10, barsOnNormalSide, includeFirstBar: true, includeLastBar: true);
		JMVecn5Qmhr(rebar, string_4, string_3);
		list_4.Add(rebar);
	}

	private double icGeNzOVHp3(Element element_2, XYZ xyz_0, bool bool_3)
	{
		if (element_2 == null)
		{
			return xyz_0.Z;
		}
		Options options = new Options
		{
			ComputeReferences = true,
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = element_2.get_Geometry(options);
		double dEeJVyIQUYA;
		bool xHDJVStoFOk;
		if (geometryElement != null)
		{
			dEeJVyIQUYA = ((!bool_3) ? 99999 : (-99999));
			xHDJVStoFOk = false;
			foreach (GeometryObject item in geometryElement)
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (!(symbolGeometry != null))
					{
						continue;
					}
					foreach (GeometryObject item2 in symbolGeometry)
					{
						if (item2 is Solid object_)
						{
							rDKecefMqLc(object_, geometryInstance.Transform);
						}
					}
				}
				else if (item is Solid object_2)
				{
					rDKecefMqLc(object_2, null);
				}
			}
			if (xHDJVStoFOk && !(Math.Abs(dEeJVyIQUYA) >= 10000.0))
			{
				return dEeJVyIQUYA;
			}
		}
		BoundingBoxXYZ boundingBoxXYZ = element_2.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return xyz_0.Z;
		}
		if (bool_3)
		{
			return boundingBoxXYZ.Max.Z;
		}
		return boundingBoxXYZ.Min.Z;
		void rDKecefMqLc(object obj, Transform transform_0)
		{
			if (!((GeometryObject)obj == null) && ((Solid)obj).Volume > 0.0)
			{
				foreach (Face face in ((Solid)obj).Faces)
				{
					if (face is PlanarFace planarFace)
					{
						XYZ xYZ = ((transform_0 != null) ? transform_0.OfVector(planarFace.FaceNormal).Normalize() : planarFace.FaceNormal);
						XYZ xYZ2 = ((transform_0 == null) ? planarFace.Origin : transform_0.OfPoint(planarFace.Origin));
						if (Math.Abs(xYZ.Z) > 0.1)
						{
							if (!bool_3 || !(xYZ.Z > 0.5))
							{
								if (!bool_3 && xYZ.Z < -0.5)
								{
									double num = xYZ2.Z - (xYZ.X * (xyz_0.X - xYZ2.X) + xYZ.Y * (xyz_0.Y - xYZ2.Y)) / xYZ.Z;
									XYZ xYZ3 = new XYZ(xyz_0.X, xyz_0.Y, num);
									XYZ point = ((transform_0 != null) ? transform_0.Inverse.OfPoint(xYZ3) : xYZ3);
									IntersectionResult intersectionResult = planarFace.Project(point);
									if (intersectionResult != null && intersectionResult.Distance < 0.05 && num < dEeJVyIQUYA)
									{
										dEeJVyIQUYA = num;
										xHDJVStoFOk = true;
									}
								}
							}
							else
							{
								double num2 = xYZ2.Z - (xYZ.X * (xyz_0.X - xYZ2.X) + xYZ.Y * (xyz_0.Y - xYZ2.Y)) / xYZ.Z;
								XYZ xYZ4 = new XYZ(xyz_0.X, xyz_0.Y, num2);
								XYZ point2 = ((transform_0 == null) ? xYZ4 : transform_0.Inverse.OfPoint(xYZ4));
								IntersectionResult intersectionResult2 = planarFace.Project(point2);
								if (intersectionResult2 != null && intersectionResult2.Distance < 0.05 && num2 > dEeJVyIQUYA)
								{
									dEeJVyIQUYA = num2;
									xHDJVStoFOk = true;
								}
							}
						}
					}
				}
			}
		}
	}

	private XYZ[] wj8ecVafsMo(BoundingBoxXYZ boundingBoxXYZ_0)
	{
		return new XYZ[8]
		{
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Min.Z),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Min.Z),
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Min.Z),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Min.Z),
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Max.Z),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Min.Y, boundingBoxXYZ_0.Max.Z),
			new XYZ(boundingBoxXYZ_0.Min.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Max.Z),
			new XYZ(boundingBoxXYZ_0.Max.X, boundingBoxXYZ_0.Max.Y, boundingBoxXYZ_0.Max.Z)
		};
	}

	private void JMVecn5Qmhr(Rebar rebar_0, string string_3, string string_4)
	{
		try
		{
			((Element)rebar_0).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(string_3);
			Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.NUMBER_PARTITION_PARAM);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(string_4);
			}
		}
		catch
		{
		}
	}

	private void tNnecswhV1q()
	{
		try
		{
			SimpleDamMongSettings rZdJVqh7V9H = SimpleDamMongSettings.Load();
			TopBarQty = rZdJVqh7V9H.TopBarQty;
			BottomBarQty = rZdJVqh7V9H.BottomBarQty;
			StirrupSpacingDense = rZdJVqh7V9H.StirrupSpacingDense;
			StirrupSpacingSparse = rZdJVqh7V9H.StirrupSpacingSparse;
			SelectedStirrupMethod = rZdJVqh7V9H.SelectedStirrupMethod;
			UseSideBars = rZdJVqh7V9H.UseSideBars;
			SideBarLayers = rZdJVqh7V9H.SideBarLayers;
			CrossTieSpacing = rZdJVqh7V9H.CrossTieSpacing;
			CoverMm = rZdJVqh7V9H.CoverMm;
			UseTopHooks = rZdJVqh7V9H.UseTopHooks;
			UseBottomHooks = rZdJVqh7V9H.UseBottomHooks;
			TopHookLengthMm = rZdJVqh7V9H.TopHookLengthMm;
			BottomHookLengthMm = rZdJVqh7V9H.BottomHookLengthMm;
			SelectedTopHookMethod = rZdJVqh7V9H.SelectedTopHookMethod;
			if (!string.IsNullOrEmpty(rZdJVqh7V9H.SelectedTopBarTypeName) && AvailableBarTypes.Count > 0)
			{
				RebarBarType rebarBarType = AvailableBarTypes.FirstOrDefault((RebarBarType x) => x.Name == rZdJVqh7V9H.SelectedTopBarTypeName);
				if (rebarBarType != null)
				{
					SelectedTopBarType = rebarBarType;
				}
			}
			if (!string.IsNullOrEmpty(rZdJVqh7V9H.SelectedBottomBarTypeName) && AvailableBarTypes.Count > 0)
			{
				RebarBarType rebarBarType2 = AvailableBarTypes.FirstOrDefault((RebarBarType x) => x.Name == rZdJVqh7V9H.SelectedBottomBarTypeName);
				if (rebarBarType2 != null)
				{
					SelectedBottomBarType = rebarBarType2;
				}
			}
			if (!string.IsNullOrEmpty(rZdJVqh7V9H.SelectedStirrupBarTypeName) && AvailableBarTypes.Count > 0)
			{
				RebarBarType rebarBarType3 = AvailableBarTypes.FirstOrDefault((RebarBarType x) => x.Name == rZdJVqh7V9H.SelectedStirrupBarTypeName);
				if (rebarBarType3 != null)
				{
					SelectedStirrupBarType = rebarBarType3;
				}
			}
			if (!string.IsNullOrEmpty(rZdJVqh7V9H.SelectedSideBarTypeName) && AvailableBarTypes.Count > 0)
			{
				RebarBarType rebarBarType4 = AvailableBarTypes.FirstOrDefault((RebarBarType x) => x.Name == rZdJVqh7V9H.SelectedSideBarTypeName);
				if (rebarBarType4 != null)
				{
					SelectedSideBarType = rebarBarType4;
				}
			}
			if (!string.IsNullOrEmpty(rZdJVqh7V9H.SelectedCrossTieBarTypeName) && AvailableBarTypes.Count > 0)
			{
				RebarBarType rebarBarType5 = AvailableBarTypes.FirstOrDefault((RebarBarType x) => x.Name == rZdJVqh7V9H.SelectedCrossTieBarTypeName);
				if (rebarBarType5 != null)
				{
					SelectedCrossTieBarType = rebarBarType5;
				}
			}
			if (!string.IsNullOrEmpty(rZdJVqh7V9H.SelectedMainHookTypeName) && AvailableHookTypes.Count > 0)
			{
				RebarHookType rebarHookType = AvailableHookTypes.FirstOrDefault((RebarHookType x) => x.Name == rZdJVqh7V9H.SelectedMainHookTypeName);
				if (rebarHookType != null)
				{
					SelectedMainHookType = rebarHookType;
				}
			}
			if (!string.IsNullOrEmpty(rZdJVqh7V9H.SelectedStirrupHookTypeName) && AvailableHookTypes.Count > 0)
			{
				RebarHookType rebarHookType2 = AvailableHookTypes.FirstOrDefault((RebarHookType x) => x.Name == rZdJVqh7V9H.SelectedStirrupHookTypeName);
				if (rebarHookType2 != null)
				{
					SelectedStirrupHookType = rebarHookType2;
				}
			}
		}
		catch
		{
		}
	}

	private void SaveCurrentSettings()
	{
		try
		{
			SimpleDamMongSettings simpleDamMongSettings = new SimpleDamMongSettings
			{
				TopBarQty = TopBarQty,
				BottomBarQty = BottomBarQty,
				StirrupSpacingDense = StirrupSpacingDense,
				StirrupSpacingSparse = StirrupSpacingSparse,
				SelectedStirrupMethod = SelectedStirrupMethod,
				UseSideBars = UseSideBars,
				SideBarLayers = SideBarLayers,
				CrossTieSpacing = CrossTieSpacing,
				CoverMm = CoverMm,
				UseTopHooks = UseTopHooks,
				UseBottomHooks = UseBottomHooks,
				TopHookLengthMm = TopHookLengthMm,
				BottomHookLengthMm = BottomHookLengthMm,
				SelectedTopHookMethod = SelectedTopHookMethod
			};
			RebarBarType selectedTopBarType = SelectedTopBarType;
			object obj;
			if (selectedTopBarType != null)
			{
				obj = selectedTopBarType.Name;
				if (obj != null)
				{
					goto IL_00c6;
				}
			}
			else
			{
				obj = null;
			}
			obj = "";
			goto IL_00c6;
			IL_0148:
			object obj2;
			simpleDamMongSettings.SelectedMainHookTypeName = (string)obj2;
			RebarHookType selectedStirrupHookType = SelectedStirrupHookType;
			object obj3;
			if (selectedStirrupHookType != null)
			{
				obj3 = selectedStirrupHookType.Name;
				if (obj3 != null)
				{
					goto IL_01aa;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "";
			goto IL_01aa;
			IL_011a:
			object obj4;
			simpleDamMongSettings.SelectedSideBarTypeName = (string)obj4;
			RebarBarType selectedCrossTieBarType = SelectedCrossTieBarType;
			object obj5;
			if (selectedCrossTieBarType == null)
			{
				obj5 = null;
			}
			else
			{
				obj5 = selectedCrossTieBarType.Name;
				if (obj5 != null)
				{
					goto IL_0131;
				}
			}
			obj5 = "";
			goto IL_0131;
			IL_00e3:
			object obj6;
			simpleDamMongSettings.SelectedBottomBarTypeName = (string)obj6;
			RebarBarType selectedStirrupBarType = SelectedStirrupBarType;
			object obj7;
			if (selectedStirrupBarType != null)
			{
				obj7 = selectedStirrupBarType.Name;
				if (obj7 != null)
				{
					goto IL_0103;
				}
			}
			else
			{
				obj7 = null;
			}
			obj7 = "";
			goto IL_0103;
			IL_00c6:
			simpleDamMongSettings.SelectedTopBarTypeName = (string)obj;
			RebarBarType selectedBottomBarType = SelectedBottomBarType;
			if (selectedBottomBarType != null)
			{
				obj6 = selectedBottomBarType.Name;
				if (obj6 != null)
				{
					goto IL_00e3;
				}
			}
			else
			{
				obj6 = null;
			}
			obj6 = "";
			goto IL_00e3;
			IL_0131:
			simpleDamMongSettings.SelectedCrossTieBarTypeName = (string)obj5;
			RebarHookType selectedMainHookType = SelectedMainHookType;
			if (selectedMainHookType == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedMainHookType.Name;
				if (obj2 != null)
				{
					goto IL_0148;
				}
			}
			obj2 = "";
			goto IL_0148;
			IL_0103:
			simpleDamMongSettings.SelectedStirrupBarTypeName = (string)obj7;
			RebarBarType selectedSideBarType = SelectedSideBarType;
			if (selectedSideBarType == null)
			{
				obj4 = null;
			}
			else
			{
				obj4 = selectedSideBarType.Name;
				if (obj4 != null)
				{
					goto IL_011a;
				}
			}
			obj4 = "";
			goto IL_011a;
			IL_01aa:
			simpleDamMongSettings.SelectedStirrupHookTypeName = (string)obj3;
			simpleDamMongSettings.Save();
		}
		catch
		{
		}
	}

	private void ws7ecHd1eIy(object object_2)
	{
		CancelAction?.Invoke();
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private bool bbXecU9YUay(E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry_0)
	{
		return e9j3hqJVcSN85tW2FDry_0.Element.Id == YpJecQC0pc3.Id;
	}

	[CompilerGenerated]
	private bool WgCecLrK8lU(E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry_0)
	{
		return e9j3hqJVcSN85tW2FDry_0.Element.Id == VFJec6rfbQP.Id;
	}

	[CompilerGenerated]
	private bool U89ecCyJ6hX(E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry_0)
	{
		return e9j3hqJVcSN85tW2FDry_0.Element.Id == YpJecQC0pc3.Id;
	}

	[CompilerGenerated]
	private bool tWieciF4VMx(E9j3hqJVcSN85tW2FDry e9j3hqJVcSN85tW2FDry_0)
	{
		return e9j3hqJVcSN85tW2FDry_0.Element.Id == VFJec6rfbQP.Id;
	}

	internal static bool F2vAHSQxRgOqkZuUcD00()
	{
		return IBOBe8QxPtMchXcSUOOw == null;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Wall.ShearWallDetailing;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Wall.DimTagWall;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;
using Wall = Autodesk.Revit.DB.Wall;

public class AutoDimRebarMcnWallService
{
	private class hA6AY6R9wd680qFEZ7mx
	{
		[CompilerGenerated]
		private Rebar aEcR9QUvbmv;

		[CompilerGenerated]
		private double cYHR967lFbl;

		[CompilerGenerated]
		private double k6PR9rkcJBA;

		private static object pAHK0t0tIy0LponTX8qF;

		public Rebar Bar
		{
			[CompilerGenerated]
			get
			{
				return aEcR9QUvbmv;
			}
			[CompilerGenerated]
			set
			{
				aEcR9QUvbmv = value;
			}
		}

		public double X
		{
			[CompilerGenerated]
			get
			{
				return cYHR967lFbl;
			}
			[CompilerGenerated]
			set
			{
				cYHR967lFbl = value;
			}
		}

		public double Diameter
		{
			[CompilerGenerated]
			get
			{
				return k6PR9rkcJBA;
			}
			[CompilerGenerated]
			set
			{
				k6PR9rkcJBA = value;
			}
		}

		internal static bool FkkGnp0ty4O5Yl39yFZq()
		{
			return pAHK0t0tIy0LponTX8qF == null;
		}
	}

	private class GDDvaSR9XpJ2V6SQ2s38
	{
		[CompilerGenerated]
		private double SNjR90V4JKG;

		[CompilerGenerated]
		private double mU5R925VepA;

		[CompilerGenerated]
		private List<Rebar> hYPR9fDqdAq = new List<Rebar>();

		internal static object HPTTDT0tWmcsu4rinW99;

		public double X
		{
			[CompilerGenerated]
			get
			{
				return SNjR90V4JKG;
			}
			[CompilerGenerated]
			set
			{
				SNjR90V4JKG = value;
			}
		}

		public double Diameter
		{
			[CompilerGenerated]
			get
			{
				return mU5R925VepA;
			}
			[CompilerGenerated]
			set
			{
				mU5R925VepA = value;
			}
		}

		public List<Rebar> Bars
		{
			[CompilerGenerated]
			get
			{
				return hYPR9fDqdAq;
			}
			[CompilerGenerated]
			set
			{
				hYPR9fDqdAq = value;
			}
		}

		internal static bool FthfoD0t88yQBLTuKF4g()
		{
			return HPTTDT0tWmcsu4rinW99 == null;
		}
	}

	private class WD7OWvR9IkgEn2EMUbgb
	{
		[CompilerGenerated]
		private List<Rebar> zGmR9ywgMN7 = new List<Rebar>();

		[CompilerGenerated]
		private double Y1NR9SocfRO;

		[CompilerGenerated]
		private double M6ZR9WZGW3c;

		private static object GAgl0c0tu9oCudEIKygO;

		public List<Rebar> Bars
		{
			[CompilerGenerated]
			get
			{
				return zGmR9ywgMN7;
			}
			[CompilerGenerated]
			set
			{
				zGmR9ywgMN7 = value;
			}
		}

		public double MinX
		{
			[CompilerGenerated]
			get
			{
				return Y1NR9SocfRO;
			}
			[CompilerGenerated]
			set
			{
				Y1NR9SocfRO = value;
			}
		}

		public double MaxX
		{
			[CompilerGenerated]
			get
			{
				return M6ZR9WZGW3c;
			}
			[CompilerGenerated]
			set
			{
				M6ZR9WZGW3c = value;
			}
		}

		internal static bool cSiw4s0t1dP655HYRr60()
		{
			return GAgl0c0tu9oCudEIKygO == null;
		}
	}

	private class z6uT67R98Zs7u30jw32x
	{
		[CompilerGenerated]
		private List<Rebar> zXmR95uuVlq = new List<Rebar>();

		internal static object yI9FYY0tO5M2vUOnIill;

		public List<Rebar> Rebars
		{
			[CompilerGenerated]
			get
			{
				return zXmR95uuVlq;
			}
			[CompilerGenerated]
			set
			{
				zXmR95uuVlq = value;
			}
		}

		internal static bool mTRvSy0tqjouCTftr6FK()
		{
			return yI9FYY0tO5M2vUOnIill == null;
		}
	}

	private readonly UIDocument MD2C53WeQeR;

	private readonly Document NJmC5ZSQ921;

	private readonly AutoDimRebarMcnWallSettings vO7C5PhkyHs;

	private Type EvSC5R2ikBg;

	private Type paHC5JyYq1w;

	private object hlnC5DxTnym;

	private bool NfEC5byrcCC;

	private object OZCC5vLPumm;

	internal static object sSV0s8wFqnOlbKe1H6bb;

	public AutoDimRebarMcnWallService(UIDocument uidocument_1, AutoDimRebarMcnWallSettings autoDimRebarMcnWallSettings_1)
	{
		MD2C53WeQeR = uidocument_1;
		NJmC5ZSQ921 = uidocument_1.Document;
		vO7C5PhkyHs = autoDimRebarMcnWallSettings_1;
		FN2C85uBTYa();
	}

	private void FN2C85uBTYa()
	{
		try
		{
			paHC5JyYq1w = kIVC8ul3x1B("Autodesk.Revit.DB.Structure.RebarBendingDetailType");
			EvSC5R2ikBg = kIVC8ul3x1B("Autodesk.Revit.DB.Structure.RebarBendingDetail");
			if (EvSC5R2ikBg != null)
			{
				hlnC5DxTnym = EvSC5R2ikBg.GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.Name == "Create" && m.GetParameters().Length >= 6) ?? EvSC5R2ikBg.GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.Name == "Create" && m.GetParameters().Length == 4);
			}
			if (paHC5JyYq1w != null && (MethodInfo?)hlnC5DxTnym != null)
			{
				NfEC5byrcCC = true;
				OZCC5vLPumm = new FilteredElementCollector(NJmC5ZSQ921).OfClass(paHC5JyYq1w).FirstOrDefault();
			}
		}
		catch
		{
			NfEC5byrcCC = false;
		}
	}

	private Type kIVC8ul3x1B(string string_0)
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			try
			{
				string name = assembly.GetName().Name;
				if (!name.Equals("RevitAPI", StringComparison.OrdinalIgnoreCase) && !name.Equals("RevitAPIUI", StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				string location = assembly.Location;
				if (!string.IsNullOrEmpty(location) && location.IndexOf("Autodesk", StringComparison.OrdinalIgnoreCase) >= 0 && location.IndexOf("Proxy", StringComparison.OrdinalIgnoreCase) < 0 && location.IndexOf("TestRunner", StringComparison.OrdinalIgnoreCase) < 0)
				{
					Type type = assembly.GetType(string_0);
					if (type != null && type.FullName == string_0 && !type.FullName.Contains("Proxy") && !type.Namespace.Contains("Proxy"))
					{
						return type;
					}
				}
			}
			catch
			{
			}
		}
		assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly2 in assemblies)
		{
			try
			{
				string name2 = assembly2.GetName().Name;
				if (string.IsNullOrEmpty(name2) || name2.Contains("Proxy") || name2.Contains("TestRunner"))
				{
					continue;
				}
				string location2 = assembly2.Location;
				if (!string.IsNullOrEmpty(location2) && (location2.IndexOf("Proxy", StringComparison.OrdinalIgnoreCase) >= 0 || location2.IndexOf("TestRunner", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					continue;
				}
				Type type2 = assembly2.GetType(string_0);
				if (!(type2 != null) || !(type2.FullName == string_0) || type2.FullName.Contains("Proxy") || type2.Namespace.Contains("Proxy"))
				{
					goto IL_0202;
				}
				return type2;
			}
			catch
			{
				goto IL_0202;
			}
			IL_0202:
			try
			{
				Type[] types = assembly2.GetTypes();
				foreach (Type type3 in types)
				{
					if (type3 != null && type3.FullName == string_0 && !type3.FullName.Contains("Proxy") && !type3.Namespace.Contains("Proxy"))
					{
						return type3;
					}
				}
			}
			catch (ReflectionTypeLoadException ex)
			{
				if (ex.Types == null)
				{
					continue;
				}
				Type[] types = ex.Types;
				foreach (Type type4 in types)
				{
					if (type4 != null && type4.FullName == string_0 && !type4.FullName.Contains("Proxy") && !type4.Namespace.Contains("Proxy"))
					{
						return type4;
					}
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private ViewSection FIUC81sSU5q(Wall wall_0)
	{
		if (wall_0 != null)
		{
			if (!(wall_0.Location is LocationCurve { Curve: var curve }))
			{
				return null;
			}
			XYZ endPoint = curve.GetEndPoint(0);
			XYZ endPoint2 = curve.GetEndPoint(1);
			XYZ xYZ = (endPoint2 - endPoint).Normalize();
			XYZ.BasisZ.CrossProduct(xYZ).Normalize();
			XYZ xYZ2 = (endPoint + endPoint2) / 2.0;
			double num = 0.0;
			double ELTR97uqBLS = 10.0;
			BoundingBoxXYZ boundingBoxXYZ = ((Element)wall_0).get_BoundingBox((View)null);
			if (boundingBoxXYZ != null)
			{
				num = boundingBoxXYZ.Min.Z;
				ELTR97uqBLS = boundingBoxXYZ.Max.Z;
			}
			double num2 = ELTR97uqBLS - 1.3123359580052494;
			try
			{
				List<Element> source = (from x in new FilteredElementCollector(NJmC5ZSQ921).OfCategory(BuiltInCategory.OST_StructuralFraming).OfClass(typeof(FamilyInstance)).WhereElementIsNotElementType()
					where x.get_BoundingBox((View)null) != null && x.get_BoundingBox((View)null).Min.Z < ELTR97uqBLS + 0.1 && x.get_BoundingBox((View)null).Max.Z > ELTR97uqBLS - 3.0
					select x).ToList();
				if (source.Any())
				{
					double num3 = source.Min((Element b) => b.get_BoundingBox((View)null).Min.Z);
					if (!(num3 >= ELTR97uqBLS) && num3 > num)
					{
						num2 = num3;
					}
				}
			}
			catch
			{
			}
			double num4 = ((vO7C5PhkyHs.McnOffsetFromBeamBottom <= 0.0) ? 300.0 : vO7C5PhkyHs.McnOffsetFromBeamBottom) / 304.8;
			double num5 = num2 - num4;
			if (num5 < num)
			{
				num5 = (num + ELTR97uqBLS) / 2.0;
			}
			Transform identity = Transform.Identity;
			identity.Origin = new XYZ(xYZ2.X, xYZ2.Y, num5);
			identity.BasisZ = XYZ.BasisZ.Negate();
			identity.BasisX = xYZ;
			identity.BasisY = identity.BasisZ.CrossProduct(identity.BasisX).Normalize();
			double width = wall_0.Width;
			double length = curve.Length;
			double num6 = ((vO7C5PhkyHs.McnCropViewDepth <= 0.0) ? 600.0 : vO7C5PhkyHs.McnCropViewDepth) / 304.8;
			double num7 = ((vO7C5PhkyHs.McnCropMarginLeftRight <= 0.0) ? 300.0 : vO7C5PhkyHs.McnCropMarginLeftRight) / 304.8;
			double num8 = ((vO7C5PhkyHs.McnCropMarginTop <= 0.0) ? 200.0 : vO7C5PhkyHs.McnCropMarginTop) / 304.8;
			double num9 = ((vO7C5PhkyHs.McnCropMarginBottom <= 0.0) ? 200.0 : vO7C5PhkyHs.McnCropMarginBottom) / 304.8;
			double num10 = length / 2.0 + num7;
			double y = width / 2.0 + num8;
			double num11 = width / 2.0 + num9;
			BoundingBoxXYZ boundingBoxXYZ2 = new BoundingBoxXYZ();
			boundingBoxXYZ2.Transform = identity;
			boundingBoxXYZ2.Min = new XYZ(0.0 - num10, 0.0 - num11, (0.0 - num6) / 2.0);
			boundingBoxXYZ2.Max = new XYZ(num10, y, num6 / 2.0);
			ViewFamilyType viewFamilyType = null;
			if (!string.IsNullOrEmpty(vO7C5PhkyHs.SelectedSectionViewTypeName))
			{
				viewFamilyType = new FilteredElementCollector(NJmC5ZSQ921).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.Name == vO7C5PhkyHs.SelectedSectionViewTypeName);
			}
			if (viewFamilyType == null)
			{
				viewFamilyType = new FilteredElementCollector(NJmC5ZSQ921).OfClass(typeof(ViewFamilyType)).Cast<ViewFamilyType>().FirstOrDefault((ViewFamilyType x) => x.ViewFamily == ViewFamily.Section || x.ViewFamily == ViewFamily.Detail);
			}
			if (viewFamilyType == null)
			{
				return null;
			}
			ViewSection viewSection = null;
			viewSection = ((viewFamilyType.ViewFamily != ViewFamily.Detail) ? ViewSection.CreateSection(NJmC5ZSQ921, viewFamilyType.Id, boundingBoxXYZ2) : ViewSection.CreateDetail(NJmC5ZSQ921, viewFamilyType.Id, boundingBoxXYZ2));
			if (viewSection != null)
			{
				string text = XmlC87GrGlQ(vO7C5PhkyHs.McnViewNameRule, wall_0);
				int num12 = 1;
				string gZ0R9gKL1xW = text;
				while (new FilteredElementCollector(NJmC5ZSQ921).OfClass(typeof(View)).Any((Element v) => v.Name.Equals(gZ0R9gKL1xW, StringComparison.OrdinalIgnoreCase)))
				{
					gZ0R9gKL1xW = $"{text} ({num12++})";
				}
				try
				{
					viewSection.Name = gZ0R9gKL1xW;
				}
				catch
				{
				}
				try
				{
					viewSection.Scale = 20;
				}
				catch
				{
				}
			}
			return viewSection;
		}
		return null;
	}

	private string XmlC87GrGlQ(string string_0, Wall wall_0)
	{
		Parameter parameter = ((Element)wall_0).get_Parameter(BuiltInParameter.DOOR_NUMBER);
		object obj;
		if (parameter == null)
		{
			obj = null;
		}
		else
		{
			obj = parameter.AsString();
			if (obj != null)
			{
				goto IL_002f;
			}
		}
		obj = ((Element)wall_0).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
		goto IL_002f;
		IL_002f:
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			text = $"Vách {wall_0.Id.Value}";
		}
		Level obj2 = NJmC5ZSQ921.GetElement(wall_0.LevelId) as Level;
		object obj3;
		if (obj2 != null)
		{
			obj3 = obj2.Name;
			if (obj3 != null)
			{
				goto IL_0089;
			}
		}
		else
		{
			obj3 = null;
		}
		obj3 = "";
		goto IL_0089;
		IL_0089:
		string newValue = (string)obj3;
		if (string.IsNullOrEmpty(string_0))
		{
			string_0 = "{Mark} MCN {Level}";
		}
		return string_0.Replace("{Mark}", text).Replace("{Level}", newValue).Replace("{Id}", wall_0.Id.Value.ToString());
	}

	public void HN6C8OiUemn()
	{
		View activeView = NJmC5ZSQ921.ActiveView;
		if (activeView == null)
		{
			return;
		}
		if (!vO7C5PhkyHs.IsCreateMcnView)
		{
			List<Tuple<View, Wall>> list = new List<Tuple<View, Wall>>();
			if (activeView is ViewSheet)
			{
				ICollection<ElementId> elementIds = MD2C53WeQeR.Selection.GetElementIds();
				List<Viewport> list2 = new List<Viewport>();
				foreach (ElementId item5 in elementIds)
				{
					if (NJmC5ZSQ921.GetElement(item5) is Viewport item)
					{
						list2.Add(item);
					}
				}
				if (!list2.Any())
				{
					TaskDialog.Show("Thong bao", "Vui long chon cac Viewport tren Sheet de chay ghi chu.");
					return;
				}
				foreach (Viewport item6 in list2)
				{
					if (NJmC5ZSQ921.GetElement(item6.ViewId) is View view && (view is ViewSection || view is ViewPlan || view is ViewDrafting))
					{
						Wall wall = DH4C8q80hRj(view);
						if (wall != null)
						{
							list.Add(Tuple.Create(view, wall));
						}
					}
				}
				if (!list.Any())
				{
					TaskDialog.Show("Thong bao", "Khong tim thay vach nao hop le trong cac Viewport duoc chon.");
					return;
				}
			}
			else
			{
				if (!(activeView is ViewSection) && !(activeView is ViewDrafting) && !(activeView is ViewPlan))
				{
					TaskDialog.Show("Thong bao", "Vui long chay tool trong Plan/Section View hoac chon cac Viewport tren Sheet.");
					return;
				}
				Wall wall2 = DH4C8q80hRj(activeView);
				if (wall2 == null)
				{
					TaskDialog.Show("Thong bao", "Khong tim thay vach nao giao cat hoac duoc chon.");
					return;
				}
				list.Add(Tuple.Create(activeView, wall2));
			}
			using TransactionGroup transactionGroup = new TransactionGroup(NJmC5ZSQ921, "Ghi Chu MCN Vach");
			transactionGroup.Start();
			foreach (Tuple<View, Wall> item7 in list)
			{
				View item2 = item7.Item1;
				Wall item3 = item7.Item2;
				using Transaction transaction = new Transaction(NJmC5ZSQ921, "Ghi Chu Chi Tiet MCN Vach");
				transaction.Start();
				Av3C8g62WNB(item2, item3);
				transaction.Commit();
			}
			transactionGroup.Assimilate();
			return;
		}
		List<Wall> list3 = new List<Wall>();
		ICollection<ElementId> elementIds2 = MD2C53WeQeR.Selection.GetElementIds();
		if (elementIds2 != null && elementIds2.Any())
		{
			foreach (ElementId item8 in elementIds2)
			{
				if (NJmC5ZSQ921.GetElement(item8) is Wall item4)
				{
					list3.Add(item4);
				}
			}
		}
		if (!list3.Any())
		{
			list3 = (from Wall w in new FilteredElementCollector(NJmC5ZSQ921, activeView.Id).OfClass(typeof(Wall))
				where ((Element)w).get_BoundingBox((View)null) != null
				orderby ((Element)w).get_BoundingBox((View)null).Min.Z
				select w).ToList();
		}
		if (!list3.Any())
		{
			TaskDialog.Show("Thong bao", "Khong tim thay vach nao trong View hien tai de tao MCN.");
			return;
		}
		List<ViewSection> list4 = new List<ViewSection>();
		using (TransactionGroup transactionGroup2 = new TransactionGroup(NJmC5ZSQ921, "Tao cac View & Ghi Chu MCN Vach"))
		{
			transactionGroup2.Start();
			foreach (Wall item9 in list3)
			{
				ViewSection viewSection = null;
				using (Transaction transaction2 = new Transaction(NJmC5ZSQ921, "Tao View MCN Vach"))
				{
					transaction2.Start();
					viewSection = FIUC81sSU5q(item9);
					transaction2.Commit();
				}
				if (viewSection != null)
				{
					using (Transaction transaction3 = new Transaction(NJmC5ZSQ921, "Ghi Chu Chi Tiet MCN Vach"))
					{
						transaction3.Start();
						Av3C8g62WNB(viewSection, item9);
						transaction3.Commit();
					}
					list4.Add(viewSection);
				}
			}
			transactionGroup2.Assimilate();
		}
		if (list4.Any())
		{
			try
			{
				MD2C53WeQeR.ActiveView = list4.First();
			}
			catch
			{
			}
		}
	}

	private Wall DH4C8q80hRj(View view_0)
	{
		foreach (ElementId elementId in MD2C53WeQeR.Selection.GetElementIds())
		{
			if (NJmC5ZSQ921.GetElement(elementId) is Wall result)
			{
				return result;
			}
		}
		return new FilteredElementCollector(NJmC5ZSQ921, view_0.Id).OfClass(typeof(Wall)).Cast<Wall>().FirstOrDefault();
	}

	private void Av3C8g62WNB(View view_0, Wall wall_0)
	{
		LogHelper.Log($"--- Bat dau ghi chu MCN Vach: {wall_0.Name} (Id={wall_0.Id}) ---");
		WpkC5C4vv6O(view_0, wall_0);
		List<Rebar> list = new FilteredElementCollector(NJmC5ZSQ921, view_0.Id).OfClass(typeof(Rebar)).Cast<Rebar>().Where((Rebar r) =>
		{
			ElementId hostId = r.GetHostId();
			if (!(hostId == wall_0.Id))
			{
				Element element = NJmC5ZSQ921.GetElement(hostId);
				if (element is FamilyInstance)
				{
					return true;
				}
				return element is Wall;
			}
			return true;
		})
			.ToList();
		if (!list.Any())
		{
			LogHelper.WjZndVAcK3k("Khong co rebar nao trong vach.");
			return;
		}
		XYZ viewDirection = view_0.ViewDirection;
		XYZ c4UR9pnaDw4 = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		List<Rebar> list2 = new List<Rebar>();
		List<Rebar> list3 = new List<Rebar>();
		foreach (Rebar item4 in list)
		{
			string text = "";
			try
			{
				Parameter parameter = item4.LookupParameter("@HT_RebarTag");
				object obj;
				if (parameter == null)
				{
					obj = null;
				}
				else
				{
					obj = parameter.AsString();
					if (obj != null)
					{
						goto IL_1905;
					}
				}
				obj = "";
				goto IL_1905;
				IL_1905:
				text = (string)obj;
			}
			catch
			{
			}
			if (text.IndexOf("ThepChu", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Thep chu", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				list2.Add(item4);
				continue;
			}
			if (text.IndexOf("DaiBien", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("dai bien", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("DaiChinh", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("DaiMoc", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("C link", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("dai C", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("Clink", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("đai biên", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				list3.Add(item4);
				continue;
			}
			IList<Curve> list4 = HEtC5nRNpGP(item4);
			if (!list4.Any())
			{
				continue;
			}
			bool flag = false;
			foreach (Curve item5 in list4)
			{
				if (!(item5.Length < 0.49212598425196846) && !(Math.Abs(item5.ComputeDerivatives(0.5, normalized: true).BasisX.Normalize().DotProduct(viewDirection)) <= 0.8))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list3.Add(item4);
			}
			else
			{
				list2.Add(item4);
			}
		}
		LogHelper.Log($"Phan loai: {list2.Count} thep dung (chu), {list3.Count} thep dai/moc.");
		List<Wall> list5 = fHeC5VgZnF5(view_0, wall_0, c4UR9pnaDw4);
		Wall wall_1 = list5.OrderBy((Wall w) => ((Element)w).get_BoundingBox(view_0)?.Min.DotProduct(c4UR9pnaDw4) ?? 0.0).First();
		Wall wall_2 = list5.OrderBy((Wall w) => ((Element)w).get_BoundingBox(view_0)?.Min.DotProduct(c4UR9pnaDw4) ?? 0.0).Last();
		tVNC5HchGkH(wall_1, view_0, out var _, out var reference_2, out var reference_3, out var reference_4, out var nullable_, out var nullable_2, out var nullable_3, out var nullable_4, out var boundingBoxXYZ_);
		tVNC5HchGkH(wall_2, view_0, out reference_4, out var _, out reference_3, out reference_2, out nullable_4, out var nullable_5, out nullable_3, out nullable_2, out var boundingBoxXYZ_2);
		tVNC5HchGkH(wall_0, view_0, out reference_2, out reference_3, out var reference_6, out var reference_7, out nullable_2, out nullable_3, out var nullable_6, out var nullable_7, out var boundingBoxXYZ_3);
		if (boundingBoxXYZ_3 == null)
		{
			return;
		}
		XYZ xYZ = (boundingBoxXYZ_3.Min + boundingBoxXYZ_3.Max) / 2.0;
		double num = Math.Abs(c4UR9pnaDw4.DotProduct(boundingBoxXYZ_3.Max - boundingBoxXYZ_3.Min)) / 2.0;
		double num2 = Math.Abs(upDirection.DotProduct(boundingBoxXYZ_3.Max - boundingBoxXYZ_3.Min)) / 2.0;
		double num3 = nullable_ ?? ((boundingBoxXYZ_ == null) ? (xYZ.DotProduct(c4UR9pnaDw4) - num) : ((boundingBoxXYZ_.Min + boundingBoxXYZ_.Max).DotProduct(c4UR9pnaDw4) / 2.0 - Math.Abs(c4UR9pnaDw4.DotProduct(boundingBoxXYZ_.Max - boundingBoxXYZ_.Min)) / 2.0));
		double num4 = nullable_5 ?? ((boundingBoxXYZ_2 == null) ? (xYZ.DotProduct(c4UR9pnaDw4) + num) : ((boundingBoxXYZ_2.Min + boundingBoxXYZ_2.Max).DotProduct(c4UR9pnaDw4) / 2.0 + Math.Abs(c4UR9pnaDw4.DotProduct(boundingBoxXYZ_2.Max - boundingBoxXYZ_2.Min)) / 2.0));
		double num5 = nullable_7 ?? (xYZ.DotProduct(upDirection) - num2);
		double num6 = nullable_6 ?? (xYZ.DotProduct(upDirection) + num2);
		double num7 = num3 - 250.0 / 381.0;
		double num8 = num4 + 250.0 / 381.0;
		List<Rebar> list6 = new List<Rebar>();
		foreach (Rebar item6 in list2)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item6).get_BoundingBox(view_0);
			if (boundingBoxXYZ == null)
			{
				list6.Add(item6);
				continue;
			}
			double num9 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max).DotProduct(c4UR9pnaDw4) / 2.0;
			if (num9 >= num7 && num9 <= num8)
			{
				list6.Add(item6);
			}
		}
		list2 = list6;
		List<Rebar> list7 = new List<Rebar>();
		foreach (Rebar item7 in list3)
		{
			BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item7).get_BoundingBox(view_0);
			if (boundingBoxXYZ2 == null)
			{
				list7.Add(item7);
				continue;
			}
			double num10 = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max).DotProduct(c4UR9pnaDw4) / 2.0;
			if (num10 >= num7 && num10 <= num8)
			{
				list7.Add(item7);
			}
		}
		list3 = list7;
		LogHelper.Log($"Sau khi loc pham vi vach: {list2.Count} thep dung, {list3.Count} thep dai/moc.");
		List<Tuple<Reference, double>> list8 = new List<Tuple<Reference, double>>();
		foreach (Wall item8 in list5)
		{
			try
			{
				Options options = new Options
				{
					ComputeReferences = true,
					IncludeNonVisibleObjects = true
				};
				GeometryElement geometryElement = ((Element)item8).get_Geometry(options);
				if (!(geometryElement != null))
				{
					continue;
				}
				List<Solid> list9 = new List<Solid>();
				RPBC5UBNfPN(geometryElement, list9);
				foreach (Solid item9 in list9)
				{
					if (item9 == null || item9.Faces == null)
					{
						continue;
					}
					foreach (Face face in item9.Faces)
					{
						if (face is PlanarFace planarFace && face.Reference != null && Math.Abs(planarFace.FaceNormal.DotProduct(c4UR9pnaDw4)) > 0.9)
						{
							double item = planarFace.Evaluate(planarFace.GetBoundingBox().Min).DotProduct(c4UR9pnaDw4);
							list8.Add(new Tuple<Reference, double>(face.Reference, item));
						}
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k("Loi khi lay geometry de tim vertical faces: " + ex.Message);
			}
		}
		List<Rebar> source = list2.Concat(list3).ToList();
		List<z6uT67R98Zs7u30jw32x> list10 = new List<z6uT67R98Zs7u30jw32x>();
		if (source.Any())
		{
			List<Rebar> list11 = source.OrderBy((Rebar r) => lrEC8YkwmTU(r, c4UR9pnaDw4, view_0)).ToList();
			z6uT67R98Zs7u30jw32x z6uT67R98Zs7u30jw32x2 = new z6uT67R98Zs7u30jw32x();
			z6uT67R98Zs7u30jw32x2.Rebars.Add(list11[0]);
			list10.Add(z6uT67R98Zs7u30jw32x2);
			for (int num11 = 1; num11 < list11.Count; num11++)
			{
				double num12 = lrEC8YkwmTU(list11[num11 - 1], c4UR9pnaDw4, view_0);
				if (Math.Abs(lrEC8YkwmTU(list11[num11], c4UR9pnaDw4, view_0) - num12) > 2.6246719160104988)
				{
					z6uT67R98Zs7u30jw32x2 = new z6uT67R98Zs7u30jw32x();
					list10.Add(z6uT67R98Zs7u30jw32x2);
				}
				z6uT67R98Zs7u30jw32x2.Rebars.Add(list11[num11]);
			}
		}
		DimensionType dimensionType = pRXC8dZTvy1();
		if (reference_6 != null && reference_7 != null && dimensionType != null)
		{
			try
			{
				double num13 = vO7C5PhkyHs.DimOffsetX / 304.8;
				Line line = Line.CreateUnbound(xYZ - c4UR9pnaDw4 * (num + num13), upDirection);
				List<Tuple<Reference, double>> list12 = new List<Tuple<Reference, double>>
				{
					new Tuple<Reference, double>(reference_7, num5),
					new Tuple<Reference, double>(reference_6, num6)
				};
				List<Tuple<Reference, double>> list13 = new List<Tuple<Reference, double>>();
				foreach (Tuple<Reference, double> b2ERxssbpJ7 in list12)
				{
					if (b2ERxssbpJ7.Item1 != null && !list13.Any((Tuple<Reference, double> u) => Math.Abs(u.Item2 - b2ERxssbpJ7.Item2) < 0.016404199475065617))
					{
						list13.Add(b2ERxssbpJ7);
					}
				}
				list13 = list13.OrderBy((Tuple<Reference, double> x) => x.Item2).ToList();
				ReferenceArray referenceArray = new ReferenceArray();
				foreach (Tuple<Reference, double> item10 in list13)
				{
					referenceArray.Append(item10.Item1);
				}
				if (referenceArray.Size >= 2)
				{
					NJmC5ZSQ921.Create.NewDimension(view_0, line, referenceArray, dimensionType);
				}
			}
			catch (Exception ex2)
			{
				LogHelper.dJPnYzDI6v1("Loi khi tao dim chieu day vach ben trai", ex2);
			}
		}
		int num14 = 0;
		foreach (z6uT67R98Zs7u30jw32x item11 in list10)
		{
			num14++;
			List<Rebar> list14 = item11.Rebars.Intersect(list2).ToList();
			List<Rebar> list15 = item11.Rebars.Intersect(list3).ToList();
			if (!list14.Any() && !list15.Any())
			{
				continue;
			}
			double K2NRxL7w7Kw = item11.Rebars.Min((Rebar r) => lrEC8YkwmTU(r, c4UR9pnaDw4, view_0));
			double JckRxCR2PdC = item11.Rebars.Max((Rebar r) => lrEC8YkwmTU(r, c4UR9pnaDw4, view_0));
			double? num15 = null;
			Reference reference = null;
			double? num16 = null;
			Reference reference2 = null;
			List<Tuple<Reference, double>> source2 = (from f in list8
				where f.Item2 <= K2NRxL7w7Kw + 125.0 / 762.0
				orderby f.Item2 descending
				select f).ToList();
			if (!source2.Any())
			{
				num15 = K2NRxL7w7Kw - 0.09842519685039369;
			}
			else
			{
				reference = source2.First().Item1;
				num15 = source2.First().Item2;
			}
			List<Tuple<Reference, double>> source3 = (from f in list8
				where f.Item2 >= JckRxCR2PdC - 125.0 / 762.0
				orderby f.Item2
				select f).ToList();
			if (!source3.Any())
			{
				num16 = JckRxCR2PdC + 0.09842519685039369;
			}
			else
			{
				reference2 = source3.First().Item1;
				num16 = source3.First().Item2;
			}
			double num17 = num16.Value - num15.Value;
			XYZ xYZ2 = (num15.Value + num16.Value) / 2.0 * c4UR9pnaDw4 + (num5 + num6) / 2.0 * upDirection + xYZ.DotProduct(view_0.ViewDirection) * view_0.ViewDirection;
			double double_ = (num16.Value - num15.Value) / 2.0;
			double num18 = (num6 - num5) / 2.0;
			List<Rebar> list16 = new List<Rebar>();
			List<Rebar> list17 = new List<Rebar>();
			List<Rebar> list18 = new List<Rebar>();
			foreach (Rebar item12 in list15)
			{
				string text2 = "";
				try
				{
					Parameter parameter2 = item12.LookupParameter("@HT_RebarTag");
					object obj3;
					if (parameter2 == null)
					{
						obj3 = null;
					}
					else
					{
						obj3 = parameter2.AsString();
						if (obj3 != null)
						{
							goto IL_079b;
						}
					}
					obj3 = "";
					goto IL_079b;
					IL_079b:
					text2 = (string)obj3;
				}
				catch
				{
				}
				IList<Curve> list19 = HEtC5nRNpGP(item12);
				if (!list19.Any())
				{
					continue;
				}
				double num19 = double.MaxValue;
				double num20 = double.MinValue;
				foreach (Curve item13 in list19)
				{
					double num21 = item13.GetEndPoint(0).DotProduct(c4UR9pnaDw4);
					double num22 = item13.GetEndPoint(1).DotProduct(c4UR9pnaDw4);
					if (!(num21 >= num19))
					{
						num19 = num21;
					}
					if (!(num21 <= num20))
					{
						num20 = num21;
					}
					if (!(num22 >= num19))
					{
						num19 = num22;
					}
					if (num22 > num20)
					{
						num20 = num22;
					}
				}
				double num23 = num20 - num19;
				_ = wall_0.Width;
				if (text2.IndexOf("DaiMoc", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("C link", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("dai C", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("Clink", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					list18.Add(item12);
				}
				else if (text2.IndexOf("DaiChinh", StringComparison.OrdinalIgnoreCase) < 0)
				{
					if (text2.IndexOf("DaiBien", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("dai bien", StringComparison.OrdinalIgnoreCase) >= 0 || text2.IndexOf("đai biên", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						if (num23 <= num17 - 250.0 / 381.0)
						{
							list17.Add(item12);
						}
						else
						{
							list16.Add(item12);
						}
					}
					else if (num23 >= 125.0 / 381.0)
					{
						if (num23 <= num17 - 250.0 / 381.0)
						{
							list17.Add(item12);
						}
						else
						{
							list16.Add(item12);
						}
					}
					else
					{
						list18.Add(item12);
					}
				}
				else
				{
					list16.Add(item12);
				}
			}
			List<WD7OWvR9IkgEn2EMUbgb> list20 = new List<WD7OWvR9IkgEn2EMUbgb>();
			double num24 = 0.0;
			double num25 = 0.0;
			bool flag2 = false;
			Reference reference_8 = null;
			Reference reference_9 = null;
			double? nullable_8 = null;
			double? nullable_9 = null;
			Reference reference_10 = null;
			Reference reference_11 = null;
			double? nullable_10 = null;
			double? nullable_11 = null;
			if (list17.Count >= 2)
			{
				try
				{
					List<Rebar> source4 = list17.OrderBy((Rebar s) => lrEC8YkwmTU(s, c4UR9pnaDw4, view_0)).ToList();
					Rebar rebar_ = source4.First();
					Rebar rebar_2 = source4.Last();
					SykC59ZMPVs(rebar_, view_0, c4UR9pnaDw4, upDirection, out reference_8, out nullable_8, out reference_9, out nullable_9);
					SykC59ZMPVs(rebar_2, view_0, c4UR9pnaDw4, upDirection, out reference_10, out nullable_10, out reference_11, out nullable_11);
					if (!nullable_9.HasValue || !nullable_10.HasValue)
					{
						LogHelper.WjZndVAcK3k("[ZONE] Khong lay duoc toa do lbrX hoac rblX tu dai bien");
					}
					else
					{
						double num26 = Math.Round((nullable_9.Value - num15.Value) * 304.8 / 50.0) * 50.0;
						num24 = num15.Value + num26 / 304.8;
						double num27 = Math.Round((num16.Value - nullable_10.Value) * 304.8 / 50.0) * 50.0;
						num25 = num16.Value - num27 / 304.8;
						if (num24 >= num25)
						{
							LogHelper.WjZndVAcK3k($"[ZONE] Toa do dai bien lam tron khong hop le (sep1_2 >= sep2_3): sep1_2 = {num24 * 304.8:F0}mm, sep2_3 = {num25 * 304.8:F0}mm");
						}
						else
						{
							flag2 = true;
							LogHelper.Log($"[ZONE] Chia duoc 3 zone tu dai bien (lam tron chan 50mm): sep1_2 = {num24 * 304.8:F0}mm, sep2_3 = {num25 * 304.8:F0}mm");
						}
					}
				}
				catch (Exception ex3)
				{
					LogHelper.WjZndVAcK3k("Loi khi phan vung theo dai bien: " + ex3.Message);
				}
			}
			if (!flag2)
			{
				double num28 = Math.Round(0.2 * num17 * 304.8 / 50.0) * 50.0 / 304.8;
				num24 = num15.Value + num28;
				num25 = num16.Value - num28;
				flag2 = true;
				LogHelper.Log($"[ZONE-FALLBACK] Su dung chia mac dinh lam tron chan 50mm: sep1_2 = {num24 * 304.8:F0}mm, sep2_3 = {num25 * 304.8:F0}mm");
			}
			if (flag2)
			{
				WD7OWvR9IkgEn2EMUbgb wD7OWvR9IkgEn2EMUbgb = new WD7OWvR9IkgEn2EMUbgb
				{
					MinX = num15.Value,
					MaxX = num24
				};
				WD7OWvR9IkgEn2EMUbgb wD7OWvR9IkgEn2EMUbgb2 = new WD7OWvR9IkgEn2EMUbgb
				{
					MinX = num24,
					MaxX = num25
				};
				WD7OWvR9IkgEn2EMUbgb wD7OWvR9IkgEn2EMUbgb3 = new WD7OWvR9IkgEn2EMUbgb
				{
					MinX = num25,
					MaxX = num16.Value
				};
				foreach (Rebar item14 in list14)
				{
					double num29 = lrEC8YkwmTU(item14, c4UR9pnaDw4, view_0);
					if (num29 > num24 + 0.049212598425196846)
					{
						if (num29 < num25 - 0.049212598425196846)
						{
							wD7OWvR9IkgEn2EMUbgb2.Bars.Add(item14);
						}
						else
						{
							wD7OWvR9IkgEn2EMUbgb3.Bars.Add(item14);
						}
					}
					else
					{
						wD7OWvR9IkgEn2EMUbgb.Bars.Add(item14);
					}
				}
				list20.Add(wD7OWvR9IkgEn2EMUbgb);
				list20.Add(wD7OWvR9IkgEn2EMUbgb2);
				list20.Add(wD7OWvR9IkgEn2EMUbgb3);
			}
			LogHelper.Log($"Cum {num14}: clusterZones count = {list20.Count}");
			Reference reference3 = reference ?? reference_8;
			Reference reference4 = reference2 ?? reference_11;
			Reference reference5 = null;
			Reference reference6 = null;
			double item2 = 0.0;
			double item3 = 0.0;
			if (list20.Count == 3)
			{
				try
				{
					item2 = list20[0].MaxX;
					item3 = list20[1].MaxX;
					Tuple<Reference, Reference> tuple = fwBC5iEBEBx(view_0, wall_0, list20, num15.Value, num16.Value, num5, num6, xYZ2, c4UR9pnaDw4, upDirection);
					reference5 = tuple.Item1;
					reference6 = tuple.Item2;
					LogHelper.Log("[ZONE] DrawBoundingBoxes done: refSep1_2=" + ((reference5 == null) ? "null" : "OK") + ", refSep2_3=" + ((reference6 == null) ? "null" : "OK"));
				}
				catch (Exception ex4)
				{
					LogHelper.dJPnYzDI6v1("Loi khi ve duong bao khuat va ghi chu thep chu cho cum", ex4);
				}
			}
			double dimOffsetY = vO7C5PhkyHs.DimOffsetY;
			double num30 = dimOffsetY / 304.8;
			if (list20.Count == 3 && reference3 != null && reference4 != null && dimensionType != null)
			{
				try
				{
					Line line2 = Line.CreateUnbound(xYZ2 - upDirection * (num18 + num30), c4UR9pnaDw4);
					List<Tuple<Reference, double>> list21 = new List<Tuple<Reference, double>>();
					list21.Add(new Tuple<Reference, double>(reference3, num15.Value));
					if (reference5 != null)
					{
						list21.Add(new Tuple<Reference, double>(reference5, item2));
					}
					if (reference6 != null)
					{
						list21.Add(new Tuple<Reference, double>(reference6, item3));
					}
					list21.Add(new Tuple<Reference, double>(reference4, num16.Value));
					List<Tuple<Reference, double>> list22 = new List<Tuple<Reference, double>>();
					foreach (Tuple<Reference, double> Lu8Rxen5tsg in list21)
					{
						if (Lu8Rxen5tsg.Item1 != null && !list22.Any((Tuple<Reference, double> u) => Math.Abs(u.Item2 - Lu8Rxen5tsg.Item2) < 0.016404199475065617))
						{
							list22.Add(Lu8Rxen5tsg);
						}
					}
					list22 = list22.OrderBy((Tuple<Reference, double> x) => x.Item2).ToList();
					ReferenceArray referenceArray2 = new ReferenceArray();
					foreach (Tuple<Reference, double> item15 in list22)
					{
						referenceArray2.Append(item15.Item1);
					}
					if (referenceArray2.Size >= 2)
					{
						NJmC5ZSQ921.Create.NewDimension(view_0, line2, referenceArray2, dimensionType);
					}
				}
				catch (Exception ex5)
				{
					LogHelper.dJPnYzDI6v1("Loi khi tao dim phan vung cho cum", ex5);
				}
			}
			if (reference3 != null && reference4 != null && dimensionType != null)
			{
				try
				{
					double num31 = (dimOffsetY + 150.0) / 304.8;
					Line line3 = Line.CreateUnbound(xYZ2 - upDirection * (num18 + num31), c4UR9pnaDw4);
					List<Tuple<Reference, double>> list23 = new List<Tuple<Reference, double>>
					{
						new Tuple<Reference, double>(reference3, num15.Value),
						new Tuple<Reference, double>(reference4, num16.Value)
					};
					List<Tuple<Reference, double>> list24 = new List<Tuple<Reference, double>>();
					foreach (Tuple<Reference, double> JjLRxMtnpr2 in list23)
					{
						if (JjLRxMtnpr2.Item1 != null && !list24.Any((Tuple<Reference, double> u) => Math.Abs(u.Item2 - JjLRxMtnpr2.Item2) < 0.016404199475065617))
						{
							list24.Add(JjLRxMtnpr2);
						}
					}
					list24 = list24.OrderBy((Tuple<Reference, double> x) => x.Item2).ToList();
					ReferenceArray referenceArray3 = new ReferenceArray();
					foreach (Tuple<Reference, double> item16 in list24)
					{
						referenceArray3.Append(item16.Item1);
					}
					if (referenceArray3.Size >= 2)
					{
						NJmC5ZSQ921.Create.NewDimension(view_0, line3, referenceArray3, dimensionType);
					}
				}
				catch (Exception ex6)
				{
					LogHelper.dJPnYzDI6v1("Loi khi tao dim tong the cho cum", ex6);
				}
			}
			int num32 = 0;
			foreach (WD7OWvR9IkgEn2EMUbgb item17 in list20)
			{
				num32++;
				if (vO7C5PhkyHs.IsTagMainBar && item17.Bars.Any())
				{
					BnWC8abYW9n(view_0, wall_0, item17, num32, list20.Count, xYZ2, double_, num18, c4UR9pnaDw4, upDirection);
				}
			}
			Ol2C84rG4SC(view_0, wall_0, list16, list17, list18, xYZ2, double_, num18, c4UR9pnaDw4, upDirection);
		}
	}

	private void BnWC8abYW9n(View view_0, Wall wall_0, WD7OWvR9IkgEn2EMUbgb wd7OWvR9IkgEn2EMUbgb_0, int int_0, int int_1, XYZ xyz_0, double double_0, double double_1, XYZ xyz_1, XYZ xyz_2)
	{
		FamilySymbol familySymbol = null;
		if (!string.IsNullOrEmpty(vO7C5PhkyHs.SelectedTagTypeName))
		{
			familySymbol = new FilteredElementCollector(NJmC5ZSQ921).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol familySymbol_0) => familySymbol_0.Name == vO7C5PhkyHs.SelectedTagTypeName);
		}
		if (familySymbol == null)
		{
			return;
		}
		List<Reference> list = new List<Reference>();
		foreach (Rebar bar in wd7OWvR9IkgEn2EMUbgb_0.Bars)
		{
			List<Reference> list2 = zLKC8zhIHIr(view_0, bar);
			if (list2 != null)
			{
				list.AddRange(list2);
			}
		}
		if (!list.Any())
		{
			return;
		}
		double num = xyz_0.DotProduct(xyz_2) - double_1;
		double num2 = vO7C5PhkyHs.TagOffsetY / 304.8;
		double num3 = num - num2;
		XYZ xYZ = (wd7OWvR9IkgEn2EMUbgb_0.MinX + wd7OWvR9IkgEn2EMUbgb_0.MaxX) / 2.0 * xyz_1 + num3 * xyz_2 + xyz_0.DotProduct(view_0.ViewDirection) * view_0.ViewDirection;
		try
		{
			IndependentTag independentTag = IndependentTag.Create(NJmC5ZSQ921, view_0.Id, list[0], addLeader: false, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, xYZ);
			try
			{
				independentTag.ChangeTypeId(familySymbol.Id);
			}
			catch
			{
			}
			if (list.Count > 1)
			{
				try
				{
					independentTag.AddReferences(list.Skip(1).ToList());
				}
				catch
				{
				}
			}
			try
			{
				independentTag.HasLeader = false;
			}
			catch
			{
			}
			try
			{
				independentTag.TagHeadPosition = xYZ;
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k($"Khong the tao MultiTag cho Zone {int_0}: {ex.Message}");
		}
	}

	private bool DP2C8KTiI3a(Parameter parameter_0)
	{
		if (parameter_0 == null)
		{
			return false;
		}
		try
		{
			string name = parameter_0.Definition.Name;
			if (name.Equals("Quantity", StringComparison.OrdinalIgnoreCase) || name.Equals("Count", StringComparison.OrdinalIgnoreCase) || name.Equals("Rebar Set Quantity", StringComparison.OrdinalIgnoreCase) || name.Equals("Spacing", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		catch
		{
		}
		try
		{
			int num = parameter_0.Id.bqynAg4Pog4();
			if (num == -1017012 || num == -1017013 || num == -1017011)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private Parameter bFbC8ECxGaJ(Rebar rebar_0, Wall wall_0)
	{
		try
		{
			string text = ((Element)wall_0).get_Parameter(BuiltInParameter.DOOR_NUMBER)?.AsString();
			if (string.IsNullOrEmpty(text))
			{
				text = "CW1";
			}
			ShearWallConfigData shearWallConfigData = ShearWallConfigStorage.T5ZCS9vk9rk(NJmC5ZSQ921, text);
			if (shearWallConfigData != null && !string.IsNullOrEmpty(shearWallConfigData.SelectedQuantityParameter))
			{
				Parameter parameter = rebar_0.LookupParameter(shearWallConfigData.SelectedQuantityParameter);
				if (parameter != null && !parameter.IsReadOnly && !DP2C8KTiI3a(parameter))
				{
					return parameter;
				}
			}
		}
		catch
		{
		}
		string[] array = new string[5] { "HT_RebarNumber", "HT_SoLuong", "HT_So_luong", "SoLuong", "Số lượng" };
		foreach (string name in array)
		{
			try
			{
				Parameter parameter2 = rebar_0.LookupParameter(name);
				if (parameter2 != null && !parameter2.IsReadOnly && !DP2C8KTiI3a(parameter2))
				{
					return parameter2;
				}
			}
			catch
			{
			}
		}
		return null;
	}

	private void Ol2C84rG4SC(View view_0, Wall wall_0, List<Rebar> list_0, List<Rebar> list_1, List<Rebar> list_2, XYZ xyz_0, double double_0, double double_1, XYZ xyz_1, XYZ xyz_2)
	{
		try
		{
			LogHelper.Log($"Phan loai Stirrups: {list_0.Count} dai ngoai, {list_1.Count} dai bien, {list_2.Count} dai moc.");
			if (!vO7C5PhkyHs.IsCreateBendingDetail)
			{
				return;
			}
			double num = ((!vO7C5PhkyHs.IsBendingDetailAbove) ? (-1.0) : 1.0);
			double num2 = vO7C5PhkyHs.BendingDetailOffsetY / 304.8;
			if (!(num2 > 0.0))
			{
				num2 = 1.4763779527559056;
			}
			double num3 = vO7C5PhkyHs.BendingDetailOffsetX / 304.8;
			if (!(num3 > 0.0))
			{
				num3 = 1.3123359580052494;
			}
			double num4 = double_1 + num2;
			double num5 = num4 + num3;
			double num6 = num5 + num3;
			if (list_0.Any())
			{
				double double_2 = num * num5;
				AeUC8AQROZj(view_0, wall_0, list_0.First(), double_2, xyz_0, double_0, double_1, xyz_1, xyz_2);
			}
			if (list_1.Any())
			{
				List<Rebar> list = list_1.OrderBy((Rebar s) => lrEC8YkwmTU(s, xyz_1, view_0)).ToList();
				Rebar rebar_ = list.First();
				double double_3 = num * num6;
				AeUC8AQROZj(view_0, wall_0, rebar_, double_3, xyz_0, double_0, double_1, xyz_1, xyz_2);
				if (list.Count > 1)
				{
					Rebar rebar_2 = list.Last();
					if (Math.Abs(lrEC8YkwmTU(rebar_, xyz_1, view_0) - lrEC8YkwmTU(rebar_2, xyz_1, view_0)) > 250.0 / 381.0)
					{
						AeUC8AQROZj(view_0, wall_0, rebar_2, double_3, xyz_0, double_0, double_1, xyz_1, xyz_2);
					}
				}
			}
			if (!list_2.Any())
			{
				return;
			}
			List<Rebar> list2 = list_2.OrderBy((Rebar s) => lrEC8YkwmTU(s, xyz_1, view_0)).ToList();
			List<Rebar> list3 = new List<Rebar>();
			foreach (Rebar item in list2)
			{
				double mu1RxTjntVc = lrEC8YkwmTU(item, xyz_1, view_0);
				if (!list3.Any((Rebar g) => Math.Abs(lrEC8YkwmTU(g, xyz_1, view_0) - mu1RxTjntVc) < 0.9842519685039369))
				{
					list3.Add(item);
				}
			}
			double double_4 = num * num4;
			foreach (Rebar item2 in list3)
			{
				AeUC8AQROZj(view_0, wall_0, item2, double_4, xyz_0, double_0, double_1, xyz_1, xyz_2);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi thuc hien ghi chu/tag cho thep dai", ex);
		}
	}

	private void t8ZC8oSGVkh(View view_0, Wall wall_0, Rebar rebar_0, string string_0, double double_0, double double_1, XYZ xyz_0, double double_2, double double_3, XYZ xyz_1, XYZ xyz_2)
	{
		FamilySymbol familySymbol = null;
		if (!string.IsNullOrEmpty(string_0))
		{
			familySymbol = new FilteredElementCollector(NJmC5ZSQ921).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol x) => x.Name == string_0);
		}
		if (familySymbol == null)
		{
			return;
		}
		Reference reference = ysoC8p4oUll(view_0, rebar_0);
		if (reference == null)
		{
			return;
		}
		XYZ pnt = xyz_0 + xyz_1 * (double_2 + double_0 / 304.8) + xyz_2 * (double_1 / 304.8);
		try
		{
			IndependentTag independentTag = IndependentTag.Create(NJmC5ZSQ921, view_0.Id, reference, addLeader: true, TagMode.TM_ADDBY_CATEGORY, TagOrientation.Horizontal, pnt);
			try
			{
				independentTag.ChangeTypeId(familySymbol.Id);
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	private void KMnC8kCHtiE(View view_0, Element element_0, string string_0, double double_0, double double_1, XYZ xyz_0, double double_2, XYZ xyz_1, XYZ xyz_2, bool bool_1 = false, TagOrientation tagOrientation_0 = TagOrientation.Horizontal)
	{
		FamilySymbol familySymbol = null;
		if (!string.IsNullOrEmpty(string_0))
		{
			familySymbol = new FilteredElementCollector(NJmC5ZSQ921).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol x) => x.Name == string_0);
		}
		if (familySymbol == null)
		{
			return;
		}
		Reference reference = ysoC8p4oUll(view_0, element_0);
		if (reference == null)
		{
			return;
		}
		double num = (bool_1 ? (-1.0) : 1.0);
		XYZ xYZ = xyz_0 + xyz_1 * (num * (double_2 + double_0 / 304.8)) + xyz_2 * (double_1 / 304.8);
		try
		{
			IndependentTag independentTag = IndependentTag.Create(NJmC5ZSQ921, view_0.Id, reference, addLeader: true, TagMode.TM_ADDBY_CATEGORY, tagOrientation_0, xYZ);
			try
			{
				independentTag.ChangeTypeId(familySymbol.Id);
			}
			catch
			{
			}
			try
			{
				independentTag.LeaderEndCondition = LeaderEndCondition.Free;
			}
			catch
			{
			}
			try
			{
				BoundingBoxXYZ boundingBoxXYZ = element_0.get_BoundingBox(view_0);
				if (boundingBoxXYZ != null)
				{
					XYZ pointEnd = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
					independentTag.SetLeaderEnd(reference, pointEnd);
				}
			}
			catch
			{
			}
			try
			{
				independentTag.TagHeadPosition = xYZ;
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	private void AeUC8AQROZj(View view_0, Wall wall_0, Rebar rebar_0, double double_0, XYZ xyz_0, double double_1, double double_2, XYZ xyz_1, XYZ xyz_2)
	{
		if (!NfEC5byrcCC || (MethodInfo?)hlnC5DxTnym == null)
		{
			return;
		}
		Element element = null;
		if (!string.IsNullOrEmpty(vO7C5PhkyHs.SelectedBendingDetailTypeName))
		{
			element = new FilteredElementCollector(NJmC5ZSQ921).OfClass(paHC5JyYq1w).FirstOrDefault((Element element_0) => element_0.Name == vO7C5PhkyHs.SelectedBendingDetailTypeName);
		}
		if (element == null)
		{
			element = (Element)OZCC5vLPumm;
		}
		if (element == null)
		{
			return;
		}
		XYZ xYZ = lrEC8YkwmTU(rebar_0, xyz_1, view_0) * xyz_1 + xyz_0.DotProduct(view_0.ViewDirection) * view_0.ViewDirection + (xyz_0.DotProduct(xyz_2) + double_0) * xyz_2;
		try
		{
			Element element2 = null;
			int num = ((MethodBase)hlnC5DxTnym).GetParameters().Length;
			if (num < 6)
			{
				if (num == 4)
				{
					object[] parameters = new object[4] { NJmC5ZSQ921, view_0.Id, rebar_0.Id, xYZ };
					element2 = ((MethodBase)hlnC5DxTnym).Invoke((object?)null, parameters) as Element;
					if (element2 != null)
					{
						try
						{
							element2.ChangeTypeId(element.Id);
						}
						catch
						{
						}
					}
				}
			}
			else
			{
				try
				{
					object[] parameters2 = new object[7] { NJmC5ZSQ921, view_0.Id, rebar_0.Id, 0, element, xYZ, 0.0 };
					element2 = ((MethodBase)hlnC5DxTnym).Invoke((object?)null, parameters2) as Element;
				}
				catch
				{
					try
					{
						object[] parameters3 = new object[7] { NJmC5ZSQ921, view_0.Id, rebar_0.Id, 1, element, xYZ, 0.0 };
						element2 = ((MethodBase)hlnC5DxTnym).Invoke((object?)null, parameters3) as Element;
					}
					catch
					{
					}
				}
			}
			if (element2 == null)
			{
				return;
			}
			try
			{
				element2.ChangeTypeId(element.Id);
			}
			catch
			{
			}
			FamilySymbol familySymbol = null;
			string GBXRxbKQMFn = "";
			double num2 = double_1 * 2.0;
			BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
			bool flag = false;
			if (boundingBoxXYZ != null)
			{
				double num3 = Math.Abs(xyz_1.DotProduct(boundingBoxXYZ.Max - boundingBoxXYZ.Min)) / num2;
				if (num3 <= 0.8)
				{
					if (num3 < 0.15 || !(num3 <= 0.45))
					{
						GBXRxbKQMFn = vO7C5PhkyHs.SelectedHookTagTypeName;
						flag = true;
					}
					else
					{
						GBXRxbKQMFn = vO7C5PhkyHs.SelectedStirrupTagTypeName;
					}
				}
				else
				{
					GBXRxbKQMFn = vO7C5PhkyHs.SelectedStirrupTagTypeName;
				}
			}
			if (!string.IsNullOrEmpty(GBXRxbKQMFn))
			{
				familySymbol = new FilteredElementCollector(NJmC5ZSQ921).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().FirstOrDefault((FamilySymbol x) => x.Name == GBXRxbKQMFn);
			}
			if (familySymbol == null)
			{
				return;
			}
			try
			{
				XYZ xYZ2 = xYZ;
				if (!flag)
				{
					double num4 = vO7C5PhkyHs.StirrupTagOffsetX / 304.8;
					double num5 = vO7C5PhkyHs.StirrupTagOffsetY / 304.8;
					xYZ2 = xYZ + xyz_1 * num4 + xyz_2 * num5;
				}
				else
				{
					double num6 = vO7C5PhkyHs.HookTagOffsetX / 304.8;
					double num7 = vO7C5PhkyHs.HookTagOffsetY / 304.8;
					xYZ2 = xYZ + xyz_1 * num6 + xyz_2 * num7;
				}
				TagOrientation tagOrientation = (flag ? TagOrientation.Vertical : TagOrientation.Horizontal);
				IndependentTag independentTag = null;
				try
				{
					Reference referenceToTag = new Reference(element2);
					independentTag = IndependentTag.Create(NJmC5ZSQ921, view_0.Id, referenceToTag, addLeader: false, TagMode.TM_ADDBY_CATEGORY, tagOrientation, xYZ2);
				}
				catch
				{
					Reference reference = ysoC8p4oUll(view_0, rebar_0);
					if (reference != null)
					{
						independentTag = IndependentTag.Create(NJmC5ZSQ921, view_0.Id, reference, addLeader: false, TagMode.TM_ADDBY_CATEGORY, tagOrientation, xYZ2);
					}
				}
				if (independentTag != null)
				{
					try
					{
						independentTag.ChangeTypeId(familySymbol.Id);
					}
					catch
					{
					}
					try
					{
						independentTag.HasLeader = false;
					}
					catch
					{
					}
					try
					{
						independentTag.TagHeadPosition = xYZ2;
						return;
					}
					catch
					{
						return;
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.WjZndVAcK3k("Khong the tao tag cho Bending Detail: " + ex.Message);
			}
		}
		catch
		{
		}
	}

	private List<WD7OWvR9IkgEn2EMUbgb> FvGC8FIliFc(View view_0, List<Rebar> list_0, XYZ xyz_0)
	{
		List<WD7OWvR9IkgEn2EMUbgb> list = new List<WD7OWvR9IkgEn2EMUbgb>();
		if (list_0.Any())
		{
			List<hA6AY6R9wd680qFEZ7mx> list2 = new List<hA6AY6R9wd680qFEZ7mx>();
			foreach (Rebar item in list_0)
			{
				double diameter = 10.0;
				try
				{
					Parameter parameter = ((Element)item).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
					if (parameter != null)
					{
						diameter = parameter.AsDouble() * 304.8;
					}
				}
				catch
				{
				}
				int numberOfBarPositions = item.NumberOfBarPositions;
				for (int i = 0; i < numberOfBarPositions; i++)
				{
					try
					{
						double x = item.GetShapeDrivenAccessor().GetBarPositionTransform(i).Origin.DotProduct(xyz_0);
						list2.Add(new hA6AY6R9wd680qFEZ7mx
						{
							Bar = item,
							X = x,
							Diameter = diameter
						});
					}
					catch
					{
						double x2 = lrEC8YkwmTU(item, xyz_0, view_0);
						list2.Add(new hA6AY6R9wd680qFEZ7mx
						{
							Bar = item,
							X = x2,
							Diameter = diameter
						});
						break;
					}
				}
			}
			list2 = list2.OrderBy((hA6AY6R9wd680qFEZ7mx b) => b.X).ToList();
			List<GDDvaSR9XpJ2V6SQ2s38> list3 = new List<GDDvaSR9XpJ2V6SQ2s38>();
			foreach (hA6AY6R9wd680qFEZ7mx bd in list2)
			{
				GDDvaSR9XpJ2V6SQ2s38 gDDvaSR9XpJ2V6SQ2s = list3.FirstOrDefault((GDDvaSR9XpJ2V6SQ2s38 p) => Math.Abs(p.X - bd.X) < 0.049212598425196846);
				if (gDDvaSR9XpJ2V6SQ2s == null)
				{
					list3.Add(new GDDvaSR9XpJ2V6SQ2s38
					{
						X = bd.X,
						Diameter = bd.Diameter,
						Bars = new List<Rebar> { bd.Bar }
					});
				}
				else if (!gDDvaSR9XpJ2V6SQ2s.Bars.Contains(bd.Bar))
				{
					gDDvaSR9XpJ2V6SQ2s.Bars.Add(bd.Bar);
				}
			}
			list3 = list3.OrderBy((GDDvaSR9XpJ2V6SQ2s38 p) => p.X).ToList();
			if (list3.Count >= 2)
			{
				if (list3.Select((GDDvaSR9XpJ2V6SQ2s38 p) => Math.Round(p.Diameter, 1)).Distinct().ToList()
					.Count > 1)
				{
					List<List<GDDvaSR9XpJ2V6SQ2s38>> list4 = new List<List<GDDvaSR9XpJ2V6SQ2s38>>();
					List<GDDvaSR9XpJ2V6SQ2s38> list5 = new List<GDDvaSR9XpJ2V6SQ2s38> { list3[0] };
					list4.Add(list5);
					for (int num = 1; num < list3.Count; num++)
					{
						GDDvaSR9XpJ2V6SQ2s38 gDDvaSR9XpJ2V6SQ2s2 = list3[num - 1];
						GDDvaSR9XpJ2V6SQ2s38 gDDvaSR9XpJ2V6SQ2s3 = list3[num];
						if (Math.Abs(gDDvaSR9XpJ2V6SQ2s3.Diameter - gDDvaSR9XpJ2V6SQ2s2.Diameter) <= 0.5)
						{
							list5.Add(gDDvaSR9XpJ2V6SQ2s3);
							continue;
						}
						list5 = new List<GDDvaSR9XpJ2V6SQ2s38> { gDDvaSR9XpJ2V6SQ2s3 };
						list4.Add(list5);
					}
					if (list4.Count >= 2 && list4.Count <= 4)
					{
						foreach (List<GDDvaSR9XpJ2V6SQ2s38> item2 in list4)
						{
							WD7OWvR9IkgEn2EMUbgb wD7OWvR9IkgEn2EMUbgb = new WD7OWvR9IkgEn2EMUbgb();
							foreach (GDDvaSR9XpJ2V6SQ2s38 item3 in item2)
							{
								foreach (Rebar bar in item3.Bars)
								{
									if (!wD7OWvR9IkgEn2EMUbgb.Bars.Contains(bar))
									{
										wD7OWvR9IkgEn2EMUbgb.Bars.Add(bar);
									}
								}
							}
							wD7OWvR9IkgEn2EMUbgb.MinX = item2.First().X;
							wD7OWvR9IkgEn2EMUbgb.MaxX = item2.Last().X;
							list.Add(wD7OWvR9IkgEn2EMUbgb);
						}
						return list;
					}
				}
				List<double> list6 = new List<double>();
				for (int num2 = 0; num2 < list3.Count - 1; num2++)
				{
					list6.Add(list3[num2 + 1].X - list3[num2].X);
				}
				double num3 = list6.Min();
				double num4 = list6.Max();
				int num5 = -1;
				int num6 = -1;
				if (!(num4 <= 1.35 * num3) && list3.Count > 5)
				{
					double num7 = list6.Take(Math.Min(3, list6.Count)).Average();
					double num8 = list6.Skip(Math.Max(0, list6.Count - 3)).Average();
					for (int num9 = 0; num9 < list6.Count - 1; num9++)
					{
						if (!(list6[num9] <= 1.35 * num7) && list6[num9] > 0.39370078740157477)
						{
							num5 = num9;
							break;
						}
					}
					int num10 = list6.Count - 1;
					while (num10 > 0)
					{
						if (list6[num10] <= 1.35 * num8 || !(list6[num10] > 0.39370078740157477))
						{
							num10--;
							continue;
						}
						num6 = num10;
						break;
					}
				}
				if (num5 == -1 || num6 == -1 || num5 >= num6)
				{
					WD7OWvR9IkgEn2EMUbgb wD7OWvR9IkgEn2EMUbgb2 = new WD7OWvR9IkgEn2EMUbgb();
					wD7OWvR9IkgEn2EMUbgb2.Bars.AddRange(list_0);
					wD7OWvR9IkgEn2EMUbgb2.MinX = list3.First().X;
					wD7OWvR9IkgEn2EMUbgb2.MaxX = list3.Last().X;
					list.Add(wD7OWvR9IkgEn2EMUbgb2);
				}
				else
				{
					WD7OWvR9IkgEn2EMUbgb wD7OWvR9IkgEn2EMUbgb3 = new WD7OWvR9IkgEn2EMUbgb();
					for (int num11 = 0; num11 <= num5; num11++)
					{
						foreach (Rebar bar2 in list3[num11].Bars)
						{
							if (!wD7OWvR9IkgEn2EMUbgb3.Bars.Contains(bar2))
							{
								wD7OWvR9IkgEn2EMUbgb3.Bars.Add(bar2);
							}
						}
					}
					wD7OWvR9IkgEn2EMUbgb3.MinX = list3[0].X;
					wD7OWvR9IkgEn2EMUbgb3.MaxX = list3[num5].X;
					list.Add(wD7OWvR9IkgEn2EMUbgb3);
					WD7OWvR9IkgEn2EMUbgb wD7OWvR9IkgEn2EMUbgb4 = new WD7OWvR9IkgEn2EMUbgb();
					for (int num12 = num5 + 1; num12 <= num6; num12++)
					{
						foreach (Rebar bar3 in list3[num12].Bars)
						{
							if (!wD7OWvR9IkgEn2EMUbgb4.Bars.Contains(bar3))
							{
								wD7OWvR9IkgEn2EMUbgb4.Bars.Add(bar3);
							}
						}
					}
					wD7OWvR9IkgEn2EMUbgb4.MinX = list3[num5 + 1].X;
					wD7OWvR9IkgEn2EMUbgb4.MaxX = list3[num6].X;
					list.Add(wD7OWvR9IkgEn2EMUbgb4);
					WD7OWvR9IkgEn2EMUbgb wD7OWvR9IkgEn2EMUbgb5 = new WD7OWvR9IkgEn2EMUbgb();
					for (int num13 = num6 + 1; num13 < list3.Count; num13++)
					{
						foreach (Rebar bar4 in list3[num13].Bars)
						{
							if (!wD7OWvR9IkgEn2EMUbgb5.Bars.Contains(bar4))
							{
								wD7OWvR9IkgEn2EMUbgb5.Bars.Add(bar4);
							}
						}
					}
					wD7OWvR9IkgEn2EMUbgb5.MinX = list3[num6 + 1].X;
					wD7OWvR9IkgEn2EMUbgb5.MaxX = list3[list3.Count - 1].X;
					list.Add(wD7OWvR9IkgEn2EMUbgb5);
				}
				return list;
			}
			WD7OWvR9IkgEn2EMUbgb wD7OWvR9IkgEn2EMUbgb6 = new WD7OWvR9IkgEn2EMUbgb();
			wD7OWvR9IkgEn2EMUbgb6.Bars.AddRange(list_0);
			wD7OWvR9IkgEn2EMUbgb6.MinX = list3.FirstOrDefault()?.X ?? 0.0;
			wD7OWvR9IkgEn2EMUbgb6.MaxX = wD7OWvR9IkgEn2EMUbgb6.MinX;
			list.Add(wD7OWvR9IkgEn2EMUbgb6);
			return list;
		}
		return list;
	}

	private double lrEC8YkwmTU(Rebar rebar_0, XYZ xyz_0, View view_0)
	{
		try
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)rebar_0).get_BoundingBox(view_0);
			if (boundingBoxXYZ != null)
			{
				return (boundingBoxXYZ.Min + boundingBoxXYZ.Max).DotProduct(xyz_0) / 2.0;
			}
		}
		catch
		{
		}
		XYZ xYZ = XYZ.Zero;
		try
		{
			IList<Curve> source = HEtC5nRNpGP(rebar_0);
			if (source.Any())
			{
				xYZ = source.First().Evaluate(0.5, normalized: true);
			}
		}
		catch
		{
			try
			{
				BoundingBoxXYZ boundingBoxXYZ2 = ((Element)rebar_0).get_BoundingBox((View)null);
				if (boundingBoxXYZ2 != null)
				{
					xYZ = (boundingBoxXYZ2.Min + boundingBoxXYZ2.Max) / 2.0;
				}
			}
			catch
			{
			}
		}
		return xYZ.DotProduct(xyz_0);
	}

	private DimensionType pRXC8dZTvy1()
	{
		DimensionType dimensionType = null;
		if (!string.IsNullOrEmpty(vO7C5PhkyHs.SelectedDimensionTypeName))
		{
			dimensionType = new FilteredElementCollector(NJmC5ZSQ921).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType dimensionType_0) => dimensionType_0.Name == vO7C5PhkyHs.SelectedDimensionTypeName);
		}
		if (dimensionType == null)
		{
			dimensionType = new FilteredElementCollector(NJmC5ZSQ921).OfClass(typeof(DimensionType)).Cast<DimensionType>().FirstOrDefault((DimensionType x) => x.StyleType == DimensionStyleType.Linear);
		}
		return dimensionType;
	}

	private Reference ysoC8p4oUll(View view_0, Element element_0)
	{
		return LocC8tLvamN(view_0, element_0);
	}

	private Reference LocC8tLvamN(View view_0, Element element_0)
	{
		if (element_0 is Rebar rebar)
		{
			try
			{
				IList<Subelement> subelements = rebar.GetSubelements();
				if (subelements != null && subelements.Count > 0)
				{
					Reference reference = subelements[0].GetReference();
					if (reference != null)
					{
						return reference;
					}
				}
			}
			catch
			{
			}
		}
		return new Reference(element_0);
	}

	private List<Reference> zLKC8zhIHIr(View view_0, Element element_0)
	{
		List<Reference> list = new List<Reference>();
		if (element_0 is Rebar rebar)
		{
			try
			{
				IList<Subelement> subelements = rebar.GetSubelements();
				if (subelements != null && subelements.Count > 0)
				{
					foreach (Subelement item in subelements)
					{
						Reference reference = item.GetReference();
						if (reference != null)
						{
							list.Add(reference);
						}
					}
				}
			}
			catch
			{
			}
		}
		if (list.Count == 0)
		{
			list.Add(new Reference(element_0));
		}
		return list;
	}

	private List<Wall> fHeC5VgZnF5(View view_0, Wall wall_0, XYZ xyz_0)
	{
		List<Wall> list = new List<Wall> { wall_0 };
		try
		{
			List<Wall> list2 = (from Wall w in new FilteredElementCollector(NJmC5ZSQ921, view_0.Id).OfClass(typeof(Wall))
				where w.Id != wall_0.Id
				select w).ToList();
			bool flag = true;
			while (flag)
			{
				flag = false;
				foreach (Wall uTFRxwKKXWx in list2.ToList())
				{
					if (list.Any((Wall c) => c.Id == uTFRxwKKXWx.Id))
					{
						continue;
					}
					BoundingBoxXYZ boundingBoxXYZ = ((Element)uTFRxwKKXWx).get_BoundingBox(view_0);
					if (boundingBoxXYZ == null)
					{
						continue;
					}
					double num = boundingBoxXYZ.Min.DotProduct(xyz_0);
					double num2 = boundingBoxXYZ.Max.DotProduct(xyz_0);
					foreach (Wall item in list)
					{
						BoundingBoxXYZ boundingBoxXYZ2 = ((Element)item).get_BoundingBox(view_0);
						if (boundingBoxXYZ2 != null)
						{
							double num3 = boundingBoxXYZ2.Min.DotProduct(xyz_0);
							double num4 = boundingBoxXYZ2.Max.DotProduct(xyz_0);
							if (!(Math.Abs(num2 - num3) >= 125.0 / 762.0) || Math.Abs(num4 - num) < 125.0 / 762.0)
							{
								list.Add(uTFRxwKKXWx);
								list2.Remove(uTFRxwKKXWx);
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi tim chuoi vach ghep: " + ex.Message);
		}
		return list;
	}

	private IList<Curve> HEtC5nRNpGP(Rebar rebar_0)
	{
		try
		{
			IList<Curve> centerlineCurves = rebar_0.GetCenterlineCurves(false, false, false, MultiplanarOption.IncludeAllMultiplanarCurves, 0);
			if (centerlineCurves != null && centerlineCurves.Any())
			{
				return centerlineCurves;
			}
		}
		catch
		{
		}
		try
		{
			IList<Curve> list = rebar_0.GetShapeDrivenAccessor().ComputeDrivingCurves();
			if (list != null && list.Any())
			{
				return list;
			}
		}
		catch
		{
		}
		return new List<Curve>();
	}

	private Wall B6vC5sNx6lr(View view_0, double double_0, XYZ xyz_0, Wall wall_0)
	{
		List<Wall> list = (from Wall w in new FilteredElementCollector(NJmC5ZSQ921, view_0.Id).OfClass(typeof(Wall))
			where w.Id != wall_0.Id
			select w).ToList();
		Wall result = null;
		double num = double.MaxValue;
		foreach (Wall item in list)
		{
			BoundingBoxXYZ boundingBoxXYZ = ((Element)item).get_BoundingBox(view_0);
			if (boundingBoxXYZ != null)
			{
				double num2 = boundingBoxXYZ.Min.DotProduct(xyz_0);
				double num3 = boundingBoxXYZ.Max.DotProduct(xyz_0);
				double val = Math.Abs(num2 - double_0);
				double val2 = Math.Abs(num3 - double_0);
				double num4 = Math.Min(val, val2);
				if (num4 < num && num4 < 0.9842519685039369)
				{
					num = num4;
					result = item;
				}
			}
		}
		return result;
	}

	private void tVNC5HchGkH(Wall wall_0, View view_0, out Reference reference_0, out Reference reference_1, out Reference reference_2, out Reference reference_3, out double? nullable_0, out double? nullable_1, out double? nullable_2, out double? nullable_3, out BoundingBoxXYZ boundingBoxXYZ_0)
	{
		reference_0 = (reference_1 = (reference_2 = (reference_3 = null)));
		nullable_0 = (nullable_1 = (nullable_2 = (nullable_3 = null)));
		boundingBoxXYZ_0 = ((Element)wall_0).get_BoundingBox(view_0);
		XYZ rightDirection = view_0.RightDirection;
		XYZ upDirection = view_0.UpDirection;
		try
		{
			IList<Reference> sideFaces = HostObjectUtils.GetSideFaces(wall_0, ShellLayerType.Exterior);
			IList<Reference> sideFaces2 = HostObjectUtils.GetSideFaces(wall_0, ShellLayerType.Interior);
			if (sideFaces.Any() && sideFaces2.Any())
			{
				Reference reference = sideFaces.First();
				Reference reference2 = sideFaces2.First();
				Face face = wall_0.GetGeometryObjectFromReference(reference) as Face;
				Face face2 = wall_0.GetGeometryObjectFromReference(reference2) as Face;
				if (face != null && face2 != null)
				{
					double num = face.Evaluate(face.GetBoundingBox().Min).DotProduct(upDirection);
					double num2 = face2.Evaluate(face2.GetBoundingBox().Min).DotProduct(upDirection);
					if (!(num <= num2))
					{
						reference_2 = reference;
						nullable_2 = num;
						reference_3 = reference2;
						nullable_3 = num2;
					}
					else
					{
						reference_2 = reference2;
						nullable_2 = num2;
						reference_3 = reference;
						nullable_3 = num;
					}
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Khong the lay side faces qua HostObjectUtils: " + ex.Message);
		}
		if (reference_2 == null || reference_3 == null)
		{
			List<Tuple<Reference, double>> list = new List<Tuple<Reference, double>>();
			try
			{
				Options options = new Options
				{
					ComputeReferences = true,
					IncludeNonVisibleObjects = true
				};
				GeometryElement geometryElement = ((Element)wall_0).get_Geometry(options);
				if (geometryElement != null)
				{
					List<Solid> list2 = new List<Solid>();
					RPBC5UBNfPN(geometryElement, list2);
					foreach (Solid item3 in list2)
					{
						foreach (Face face5 in item3.Faces)
						{
							if (face5 is PlanarFace planarFace && face5.Reference != null && Math.Abs(planarFace.FaceNormal.DotProduct(upDirection)) > 0.9)
							{
								double item = planarFace.Evaluate(planarFace.GetBoundingBox().Min).DotProduct(upDirection);
								list.Add(new Tuple<Reference, double>(face5.Reference, item));
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				LogHelper.WjZndVAcK3k("Loi khi lay geometry goc de tim horizontal faces: " + ex2.Message);
			}
			if (list.Count >= 2)
			{
				list = list.OrderBy((Tuple<Reference, double> x) => x.Item2).ToList();
				reference_3 = list.First().Item1;
				nullable_3 = list.First().Item2;
				reference_2 = list.Last().Item1;
				nullable_2 = list.Last().Item2;
			}
		}
		List<Tuple<Reference, double>> list3 = new List<Tuple<Reference, double>>();
		try
		{
			Options options2 = new Options
			{
				ComputeReferences = true,
				IncludeNonVisibleObjects = true
			};
			GeometryElement geometryElement2 = ((Element)wall_0).get_Geometry(options2);
			if (geometryElement2 != null)
			{
				List<Solid> list4 = new List<Solid>();
				RPBC5UBNfPN(geometryElement2, list4);
				foreach (Solid item4 in list4)
				{
					foreach (Face face6 in item4.Faces)
					{
						if (face6 is PlanarFace planarFace2 && face6.Reference != null && Math.Abs(planarFace2.FaceNormal.DotProduct(rightDirection)) > 0.9)
						{
							double item2 = planarFace2.Evaluate(planarFace2.GetBoundingBox().Min).DotProduct(rightDirection);
							list3.Add(new Tuple<Reference, double>(face6.Reference, item2));
						}
					}
				}
			}
		}
		catch (Exception ex3)
		{
			LogHelper.WjZndVAcK3k("Loi khi lay geometry goc de tim vertical faces: " + ex3.Message);
		}
		if (list3.Count >= 2)
		{
			list3 = list3.OrderBy((Tuple<Reference, double> x) => x.Item2).ToList();
			reference_0 = list3.First().Item1;
			nullable_0 = list3.First().Item2;
			reference_1 = list3.Last().Item1;
			nullable_1 = list3.Last().Item2;
		}
		XYZ xYZ = ((boundingBoxXYZ_0 != null) ? ((boundingBoxXYZ_0.Min + boundingBoxXYZ_0.Max) / 2.0) : XYZ.Zero);
		double num3 = ((boundingBoxXYZ_0 != null) ? (Math.Abs(rightDirection.DotProduct(boundingBoxXYZ_0.Max - boundingBoxXYZ_0.Min)) / 2.0) : 0.0);
		double num4 = ((boundingBoxXYZ_0 != null) ? (Math.Abs(upDirection.DotProduct(boundingBoxXYZ_0.Max - boundingBoxXYZ_0.Min)) / 2.0) : 0.0);
		if (!nullable_0.HasValue)
		{
			nullable_0 = xYZ.DotProduct(rightDirection) - num3;
		}
		if (!nullable_1.HasValue)
		{
			nullable_1 = xYZ.DotProduct(rightDirection) + num3;
		}
		if (!nullable_3.HasValue)
		{
			nullable_3 = xYZ.DotProduct(upDirection) - num4;
		}
		if (!nullable_2.HasValue)
		{
			nullable_2 = xYZ.DotProduct(upDirection) + num4;
		}
	}

	private void RPBC5UBNfPN(GeometryElement geometryElement_0, List<Solid> list_0)
	{
		if (geometryElement_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid solid))
			{
				if (item is GeometryInstance geometryInstance)
				{
					try
					{
						RPBC5UBNfPN(geometryInstance.GetInstanceGeometry(), list_0);
					}
					catch
					{
					}
					try
					{
						RPBC5UBNfPN(geometryInstance.GetSymbolGeometry(), list_0);
					}
					catch
					{
					}
				}
				continue;
			}
			try
			{
				if (solid.Faces != null && solid.Faces.Size > 0)
				{
					list_0.Add(solid);
				}
			}
			catch
			{
			}
		}
	}

	private void Y0WC5Lj5UbY(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, List<Tuple<Reference, double>> list_1, List<Tuple<Reference, double>> list_2)
	{
		foreach (Solid item3 in list_0)
		{
			try
			{
				foreach (Face face in item3.Faces)
				{
					if (!(face is PlanarFace planarFace) || face.Reference == null)
					{
						continue;
					}
					XYZ faceNormal = planarFace.FaceNormal;
					XYZ xYZ = planarFace.Evaluate(planarFace.GetBoundingBox().Min);
					if (Math.Abs(faceNormal.DotProduct(xyz_0)) <= 0.9)
					{
						if (Math.Abs(faceNormal.DotProduct(xyz_1)) > 0.9)
						{
							double item = xYZ.DotProduct(xyz_1);
							list_2.Add(new Tuple<Reference, double>(face.Reference, item));
						}
					}
					else
					{
						double item2 = xYZ.DotProduct(xyz_0);
						list_1.Add(new Tuple<Reference, double>(face.Reference, item2));
					}
				}
			}
			catch
			{
			}
		}
	}

	private void WpkC5C4vv6O(View view_0, Wall wall_0)
	{
		List<ElementId> list = new List<ElementId>();
		if (vO7C5PhkyHs.CleanupTags)
		{
			try
			{
				List<ElementId> list2 = (from t in new FilteredElementCollector(NJmC5ZSQ921, view_0.Id).OfClass(typeof(IndependentTag))
					select t.Id).ToList();
				if (list2.Any())
				{
					list.AddRange(list2);
				}
			}
			catch
			{
			}
		}
		if (vO7C5PhkyHs.CleanupDimensions)
		{
			try
			{
				List<ElementId> list3 = (from Dimension d in new FilteredElementCollector(NJmC5ZSQ921, view_0.Id).OfClass(typeof(Dimension))
					where !(d is SpotDimension)
					select d.Id).ToList();
				if (list3.Any())
				{
					list.AddRange(list3);
				}
			}
			catch
			{
			}
		}
		if (vO7C5PhkyHs.CleanupBendingDetails)
		{
			try
			{
				List<ElementId> list4 = (from x in new FilteredElementCollector(NJmC5ZSQ921, view_0.Id).OfCategory(BuiltInCategory.OST_MultiSurface).WhereElementIsNotElementType()
					select x.Id).ToList();
				if (list4.Any())
				{
					list.AddRange(list4);
				}
			}
			catch
			{
			}
		}
		if (vO7C5PhkyHs.CleanupDetailLines)
		{
			try
			{
				List<ElementId> list5 = (from l in new FilteredElementCollector(NJmC5ZSQ921, view_0.Id).OfCategory(BuiltInCategory.OST_Lines).WhereElementIsNotElementType()
					select l.Id).ToList();
				if (list5.Any())
				{
					list.AddRange(list5);
				}
			}
			catch
			{
			}
		}
		if (vO7C5PhkyHs.CleanupTextNotes)
		{
			try
			{
				List<ElementId> list6 = (from tn in new FilteredElementCollector(NJmC5ZSQ921, view_0.Id).OfClass(typeof(TextNote))
					select tn.Id).ToList();
				if (list6.Any())
				{
					list.AddRange(list6);
				}
			}
			catch
			{
			}
		}
		if (!list.Any())
		{
			return;
		}
		try
		{
			NJmC5ZSQ921.Delete(list);
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi xoa batch, dang thu xoa tung phan tu: " + ex.Message);
			foreach (ElementId item in list)
			{
				try
				{
					NJmC5ZSQ921.Delete(item);
				}
				catch
				{
				}
			}
		}
	}

	private Tuple<Reference, Reference> fwBC5iEBEBx(View view_0, Wall wall_0, List<WD7OWvR9IkgEn2EMUbgb> list_0, double double_0, double double_1, double double_2, double double_3, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		Reference item = null;
		Reference item2 = null;
		GraphicsStyle graphicsStyle = wSbC5MKufRt(NJmC5ZSQ921, vO7C5PhkyHs.SelectedDetailLineStyleName);
		TextNoteType textNoteType = null;
		if (!string.IsNullOrEmpty(vO7C5PhkyHs.SelectedTextTypeName))
		{
			textNoteType = new FilteredElementCollector(NJmC5ZSQ921).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().FirstOrDefault((TextNoteType textNoteType_0) => textNoteType_0.Name == vO7C5PhkyHs.SelectedTextTypeName);
		}
		if (textNoteType == null)
		{
			textNoteType = new FilteredElementCollector(NJmC5ZSQ921).OfClass(typeof(TextNoteType)).Cast<TextNoteType>().FirstOrDefault();
		}
		if (list_0.Count >= 3)
		{
			double maxX = list_0[0].MaxX;
			double maxX2 = list_0[1].MaxX;
			double num = vO7C5PhkyHs.BoxOffsetBottom / 304.8;
			double num2 = double_2 - num;
			double num3 = double_3 + vO7C5PhkyHs.BoxOffsetTop / 304.8;
			for (int num4 = 0; num4 < 3; num4++)
			{
				double num5 = 0.0;
				double num6 = 0.0;
				if (num4 != 0)
				{
					if (num4 != 1)
					{
						num5 = maxX2;
						num6 = double_1 + vO7C5PhkyHs.BoxOffsetLeftRight / 304.8;
					}
					else
					{
						num5 = maxX + 0.09842519685039369;
						num6 = maxX2 - 0.09842519685039369;
					}
				}
				else
				{
					num5 = double_0 - vO7C5PhkyHs.BoxOffsetLeftRight / 304.8;
					num6 = maxX;
				}
				if (!(num5 < num6))
				{
					num5 = (maxX + maxX2) / 2.0 - 25.0 / 762.0;
					num6 = (maxX + maxX2) / 2.0 + 25.0 / 762.0;
				}
				XYZ xYZ = num5 * xyz_1 + num2 * xyz_2 + xyz_0.DotProduct(view_0.ViewDirection) * view_0.ViewDirection;
				XYZ xYZ2 = num6 * xyz_1 + num2 * xyz_2 + xyz_0.DotProduct(view_0.ViewDirection) * view_0.ViewDirection;
				XYZ xYZ3 = num6 * xyz_1 + num3 * xyz_2 + xyz_0.DotProduct(view_0.ViewDirection) * view_0.ViewDirection;
				XYZ xYZ4 = num5 * xyz_1 + num3 * xyz_2 + xyz_0.DotProduct(view_0.ViewDirection) * view_0.ViewDirection;
				DetailCurve item3 = null;
				DetailCurve detailCurve = null;
				DetailCurve item4 = null;
				DetailCurve detailCurve2 = null;
				try
				{
					item3 = NJmC5ZSQ921.Create.NewDetailCurve(view_0, Line.CreateBound(xYZ, xYZ2));
				}
				catch
				{
				}
				try
				{
					detailCurve = NJmC5ZSQ921.Create.NewDetailCurve(view_0, Line.CreateBound(xYZ2, xYZ3));
				}
				catch
				{
				}
				try
				{
					item4 = NJmC5ZSQ921.Create.NewDetailCurve(view_0, Line.CreateBound(xYZ3, xYZ4));
				}
				catch
				{
				}
				try
				{
					detailCurve2 = NJmC5ZSQ921.Create.NewDetailCurve(view_0, Line.CreateBound(xYZ4, xYZ));
				}
				catch
				{
				}
				List<DetailCurve> list = new List<DetailCurve> { item3, detailCurve, item4, detailCurve2 };
				if (graphicsStyle != null)
				{
					foreach (DetailCurve item5 in list)
					{
						if (item5 != null)
						{
							try
							{
								item5.LineStyle = graphicsStyle;
							}
							catch
							{
							}
						}
					}
				}
				if (num4 != 0 || detailCurve == null)
				{
					if (num4 == 2 && detailCurve2 != null)
					{
						item2 = new Reference(detailCurve2);
					}
				}
				else
				{
					item = new Reference(detailCurve);
				}
			}
			try
			{
				NJmC5ZSQ921.Regenerate();
			}
			catch
			{
			}
			return new Tuple<Reference, Reference>(item, item2);
		}
		return new Tuple<Reference, Reference>(null, null);
	}

	private double nDxC5e46UxT(WD7OWvR9IkgEn2EMUbgb wd7OWvR9IkgEn2EMUbgb_0, XYZ xyz_0, View view_0)
	{
		double num = double.MinValue;
		foreach (Rebar bar in wd7OWvR9IkgEn2EMUbgb_0.Bars)
		{
			int numberOfBarPositions = bar.NumberOfBarPositions;
			for (int i = 0; i < numberOfBarPositions; i++)
			{
				try
				{
					double num2 = bar.GetShapeDrivenAccessor().GetBarPositionTransform(i).Origin.DotProduct(xyz_0);
					if (num2 > num)
					{
						num = num2;
					}
				}
				catch
				{
					double num3 = lrEC8YkwmTU(bar, xyz_0, view_0);
					if (num3 > num)
					{
						num = num3;
					}
				}
			}
		}
		return num;
	}

	private double z3HC5ltAw2D(WD7OWvR9IkgEn2EMUbgb wd7OWvR9IkgEn2EMUbgb_0, XYZ xyz_0, View view_0)
	{
		double num = double.MaxValue;
		foreach (Rebar bar in wd7OWvR9IkgEn2EMUbgb_0.Bars)
		{
			int numberOfBarPositions = bar.NumberOfBarPositions;
			for (int i = 0; i < numberOfBarPositions; i++)
			{
				try
				{
					double num2 = bar.GetShapeDrivenAccessor().GetBarPositionTransform(i).Origin.DotProduct(xyz_0);
					if (num2 < num)
					{
						num = num2;
					}
				}
				catch
				{
					double num3 = lrEC8YkwmTU(bar, xyz_0, view_0);
					if (num3 < num)
					{
						num = num3;
					}
				}
			}
		}
		return num;
	}

	private GraphicsStyle wSbC5MKufRt(Document document_1, string string_0)
	{
		Category category = Category.GetCategory(document_1, BuiltInCategory.OST_Lines);
		if (category != null)
		{
			if (!string.IsNullOrEmpty(string_0))
			{
				Category category2 = category.SubCategories.Cast<Category>().FirstOrDefault((Category x) => x.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
				if (category2 != null)
				{
					return category2.GetGraphicsStyle(GraphicsStyleType.Projection);
				}
			}
			Category category3 = category.SubCategories.Cast<Category>().FirstOrDefault((Category x) => x.Name.Contains("Hidden") || x.Name.Contains("Khuat") || x.Name.Contains("Dashed") || x.Name.Contains("Dem"));
			if (category3 != null)
			{
				return category3.GetGraphicsStyle(GraphicsStyleType.Projection);
			}
			if (category.SubCategories.Size > 0)
			{
				return category.SubCategories.Cast<Category>().First().GetGraphicsStyle(GraphicsStyleType.Projection);
			}
		}
		return null;
	}

	private void SykC59ZMPVs(Rebar rebar_0, View view_0, XYZ xyz_0, XYZ xyz_1, out Reference reference_0, out double? nullable_0, out Reference reference_1, out double? nullable_1)
	{
		reference_0 = (reference_1 = null);
		nullable_0 = (nullable_1 = null);
		double double_ = double.MaxValue;
		double double_2 = double.MinValue;
		try
		{
			Options options = new Options
			{
				ComputeReferences = true,
				View = view_0
			};
			GeometryElement geometryElement_ = ((Element)rebar_0).get_Geometry(options);
			hWxC5xWSjKF(geometryElement_, xyz_0, xyz_1, ref reference_0, ref nullable_0, ref reference_1, ref nullable_1, ref double_, ref double_2);
			if (reference_0 == null || reference_1 == null)
			{
				Options options2 = new Options
				{
					ComputeReferences = true
				};
				GeometryElement geometryElement_2 = ((Element)rebar_0).get_Geometry(options2);
				hWxC5xWSjKF(geometryElement_2, xyz_0, xyz_1, ref reference_0, ref nullable_0, ref reference_1, ref nullable_1, ref double_, ref double_2);
			}
		}
		catch (Exception ex)
		{
			LogHelper.WjZndVAcK3k("Loi khi quet geometry lay reference: " + ex.Message);
		}
		if (reference_0 != null && reference_1 != null && nullable_0.HasValue && nullable_1.HasValue)
		{
			return;
		}
		double num = lrEC8YkwmTU(rebar_0, xyz_0, view_0);
		double num2 = YwQC5mEfaST(rebar_0, xyz_0);
		if (!(num2 > 0.0))
		{
			double num3 = 25.0 / 762.0;
			try
			{
				Parameter parameter = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
				if (parameter != null)
				{
					num3 = parameter.AsDouble();
				}
			}
			catch
			{
			}
			num2 = num3;
		}
		Reference reference = LocC8tLvamN(view_0, rebar_0);
		if (reference_0 == null)
		{
			reference_0 = reference;
		}
		if (reference_1 == null)
		{
			reference_1 = reference;
		}
		nullable_0 = num - num2 / 2.0;
		nullable_1 = num + num2 / 2.0;
	}

	private void hWxC5xWSjKF(GeometryElement geometryElement_0, XYZ xyz_0, XYZ xyz_1, ref Reference reference_0, ref double? nullable_0, ref Reference reference_1, ref double? nullable_1, ref double double_0, ref double double_1)
	{
		if (geometryElement_0 == null)
		{
			return;
		}
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Line line))
			{
				if (!(item is Solid solid))
				{
					if (item is GeometryInstance geometryInstance)
					{
						try
						{
							hWxC5xWSjKF(geometryInstance.GetInstanceGeometry(), xyz_0, xyz_1, ref reference_0, ref nullable_0, ref reference_1, ref nullable_1, ref double_0, ref double_1);
						}
						catch
						{
						}
						try
						{
							hWxC5xWSjKF(geometryInstance.GetSymbolGeometry(), xyz_0, xyz_1, ref reference_0, ref nullable_0, ref reference_1, ref nullable_1, ref double_0, ref double_1);
						}
						catch
						{
						}
					}
					continue;
				}
				try
				{
					if (solid.Faces == null || solid.Faces.Size == 0)
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace planarFace && face.Reference != null && Math.Abs(planarFace.FaceNormal.DotProduct(xyz_0)) > 0.9)
						{
							double num = planarFace.Evaluate(planarFace.GetBoundingBox().Min).DotProduct(xyz_0);
							if (!(num >= double_0))
							{
								double_0 = num;
								reference_0 = face.Reference;
								nullable_0 = num;
							}
							if (num > double_1)
							{
								double_1 = num;
								reference_1 = face.Reference;
								nullable_1 = num;
							}
						}
					}
				}
				catch
				{
				}
			}
			else if (line.Reference != null && Math.Abs(line.Direction.DotProduct(xyz_1)) > 0.9)
			{
				double num2 = line.Evaluate(0.5, normalized: true).DotProduct(xyz_0);
				if (!(num2 >= double_0))
				{
					double_0 = num2;
					reference_0 = line.Reference;
					nullable_0 = num2;
				}
				if (num2 > double_1)
				{
					double_1 = num2;
					reference_1 = line.Reference;
					nullable_1 = num2;
				}
			}
		}
	}

	private double YwQC5mEfaST(Rebar rebar_0, XYZ xyz_0)
	{
		try
		{
			IList<Curve> list = HEtC5nRNpGP(rebar_0);
			if (list.Any())
			{
				double num = double.MaxValue;
				double num2 = double.MinValue;
				foreach (Curve item in list)
				{
					double num3 = item.GetEndPoint(0).DotProduct(xyz_0);
					double num4 = item.GetEndPoint(1).DotProduct(xyz_0);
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
				return num2 - num;
			}
		}
		catch
		{
		}
		return 0.0;
	}

	[CompilerGenerated]
	private bool RgtC5jZjmXo(FamilySymbol familySymbol_0)
	{
		return familySymbol_0.Name == vO7C5PhkyHs.SelectedTagTypeName;
	}

	[CompilerGenerated]
	private bool dlIC5NeKQme(Element element_0)
	{
		return element_0.Name == vO7C5PhkyHs.SelectedBendingDetailTypeName;
	}

	[CompilerGenerated]
	private bool UQxC5ckT0on(DimensionType dimensionType_0)
	{
		return dimensionType_0.Name == vO7C5PhkyHs.SelectedDimensionTypeName;
	}

	[CompilerGenerated]
	private bool K8XC5Twdphn(TextNoteType textNoteType_0)
	{
		return textNoteType_0.Name == vO7C5PhkyHs.SelectedTextTypeName;
	}

	internal static bool oA9YL2wFgluefoluViTm()
	{
		return sSV0s8wFqnOlbKe1H6bb == null;
	}
}

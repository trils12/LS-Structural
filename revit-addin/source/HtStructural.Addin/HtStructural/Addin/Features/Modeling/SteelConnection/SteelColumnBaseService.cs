using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Autodesk.AdvanceSteel.CADAccess;
using Autodesk.AdvanceSteel.ConstructionTypes;
using Autodesk.AdvanceSteel.DocumentManagement;
using Autodesk.AdvanceSteel.Geometry;
using Autodesk.AdvanceSteel.Modelling;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Steel;
using Autodesk.SteelConnectionsDB;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

using Parameter = Autodesk.Revit.DB.Parameter;

public class SteelColumnBaseService
{
	public class M0Isty3xC6a4ORA241AV
	{
		[CompilerGenerated]
		private bool WoY3xiWI6LI;

		[CompilerGenerated]
		private double odr3xeSbeDU = 300.0;

		[CompilerGenerated]
		private double USo3xl7MLg8 = 200.0;

		[CompilerGenerated]
		private double Ov83xM1HDos = 8.0;

		[CompilerGenerated]
		private double Qsk3x9WHsmo = 12.0;

		[CompilerGenerated]
		private double dmy3xxcXMd9 = 276.0;

		[CompilerGenerated]
		private double IWB3xmTSnog = 96.0;

		[CompilerGenerated]
		private double Mp53xjbmBS7;

		[CompilerGenerated]
		private double WwE3xNYymJd;

		[CompilerGenerated]
		private double tpd3xcs6r1X;

		[CompilerGenerated]
		private double AuL3xTXtjkA;

		[CompilerGenerated]
		private double rnU3x3w7clI;

		[CompilerGenerated]
		private XYZ A0L3xZv2vw6 = XYZ.Zero;

		[CompilerGenerated]
		private XYZ AHO3xPOIieM = XYZ.BasisX;

		[CompilerGenerated]
		private XYZ Wcc3xRp9rNR = XYZ.BasisY;

		[CompilerGenerated]
		private XYZ zSP3xJbrFAB = XYZ.BasisZ;

		internal static object tUHlH7rOWLXIYunT1fwG;

		public bool IsSolidProbeSuccess
		{
			[CompilerGenerated]
			get
			{
				return WoY3xiWI6LI;
			}
			[CompilerGenerated]
			set
			{
				WoY3xiWI6LI = value;
			}
		}

		public double TotalDepth
		{
			[CompilerGenerated]
			get
			{
				return odr3xeSbeDU;
			}
			[CompilerGenerated]
			set
			{
				odr3xeSbeDU = value;
			}
		}

		public double FlangeWidth
		{
			[CompilerGenerated]
			get
			{
				return USo3xl7MLg8;
			}
			[CompilerGenerated]
			set
			{
				USo3xl7MLg8 = value;
			}
		}

		public double WebThickness
		{
			[CompilerGenerated]
			get
			{
				return Ov83xM1HDos;
			}
			[CompilerGenerated]
			set
			{
				Ov83xM1HDos = value;
			}
		}

		public double FlangeThickness
		{
			[CompilerGenerated]
			get
			{
				return Qsk3x9WHsmo;
			}
			[CompilerGenerated]
			set
			{
				Qsk3x9WHsmo = value;
			}
		}

		public double StiffenerLength
		{
			[CompilerGenerated]
			get
			{
				return dmy3xxcXMd9;
			}
			[CompilerGenerated]
			set
			{
				dmy3xxcXMd9 = value;
			}
		}

		public double StiffenerWidth
		{
			[CompilerGenerated]
			get
			{
				return IWB3xmTSnog;
			}
			[CompilerGenerated]
			set
			{
				IWB3xmTSnog = value;
			}
		}

		public double SlopeTop
		{
			[CompilerGenerated]
			get
			{
				return Mp53xjbmBS7;
			}
			[CompilerGenerated]
			set
			{
				Mp53xjbmBS7 = value;
			}
		}

		public double SlopeBot
		{
			[CompilerGenerated]
			get
			{
				return WwE3xNYymJd;
			}
			[CompilerGenerated]
			set
			{
				WwE3xNYymJd = value;
			}
		}

		public double CenterLocalX
		{
			[CompilerGenerated]
			get
			{
				return tpd3xcs6r1X;
			}
			[CompilerGenerated]
			set
			{
				tpd3xcs6r1X = value;
			}
		}

		public double CenterLocalY
		{
			[CompilerGenerated]
			get
			{
				return AuL3xTXtjkA;
			}
			[CompilerGenerated]
			set
			{
				AuL3xTXtjkA = value;
			}
		}

		public double CenterLocalZ
		{
			[CompilerGenerated]
			get
			{
				return rnU3x3w7clI;
			}
			[CompilerGenerated]
			set
			{
				rnU3x3w7clI = value;
			}
		}

		public XYZ CenterPointWcs
		{
			[CompilerGenerated]
			get
			{
				return A0L3xZv2vw6;
			}
			[CompilerGenerated]
			set
			{
				A0L3xZv2vw6 = value;
			}
		}

		public XYZ VFlange
		{
			[CompilerGenerated]
			get
			{
				return AHO3xPOIieM;
			}
			[CompilerGenerated]
			set
			{
				AHO3xPOIieM = value;
			}
		}

		public XYZ VWeb
		{
			[CompilerGenerated]
			get
			{
				return Wcc3xRp9rNR;
			}
			[CompilerGenerated]
			set
			{
				Wcc3xRp9rNR = value;
			}
		}

		public XYZ VAxis
		{
			[CompilerGenerated]
			get
			{
				return zSP3xJbrFAB;
			}
			[CompilerGenerated]
			set
			{
				zSP3xJbrFAB = value;
			}
		}

		internal static bool ASKnoerO8KR2YYaOp14E()
		{
			return tUHlH7rOWLXIYunT1fwG == null;
		}
	}

	public class Ys8mv73xD1wxwVKGlK8E
	{
		[CompilerGenerated]
		private List<double> B9O3xbY90ns = new List<double>();

		[CompilerGenerated]
		private double po03xv0friP;

		internal static object rKAN3QrOuSU3tjkLO2P7;

		public List<double> Coords
		{
			[CompilerGenerated]
			get
			{
				return B9O3xbY90ns;
			}
			[CompilerGenerated]
			set
			{
				B9O3xbY90ns = value;
			}
		}

		public double Spacing
		{
			[CompilerGenerated]
			get
			{
				return po03xv0friP;
			}
			[CompilerGenerated]
			set
			{
				po03xv0friP = value;
			}
		}

		internal static bool qV5oerrO1lyCv5v7uPt8()
		{
			return rKAN3QrOuSU3tjkLO2P7 == null;
		}
	}

	[CompilerGenerated]
	private static string bnssl2nYCmb;

	private static object ldDFtVwLwBT6StS8GVKh;

	public static string LastErrorMessage
	{
		[CompilerGenerated]
		get
		{
			return bnssl2nYCmb;
		}
		[CompilerGenerated]
		set
		{
			bnssl2nYCmb = value;
		}
	}

	public static bool ysBslbhiA4C(Autodesk.Revit.DB.Document document_0, object object_1, double double_0, double double_1, double double_2, string string_1, string string_2, double double_3, double double_4, List<double> list_0, List<double> list_1, double double_5, bool bool_0, double double_6, double double_7, double double_8, List<double> list_2, double double_9, double double_10, double double_11, bool bool_1, double double_12, double double_13, double double_14, List<double> list_3, double double_15, double double_16, double double_17, bool bool_2, List<string> list_4, out List<string> list_5)
	{
		LastErrorMessage = "";
		list_5 = new List<string>();
		if (list_4 != null && list_4.Count > 0)
		{
			LogHelper.Log($"SteelColumnBaseService: Bat dau xoa {list_4.Count} doi tuong cu...");
			List<string> list = list_4.Where((string h) => h.StartsWith("RevitVoid:")).ToList();
			if (list.Count > 0)
			{
				try
				{
					using Autodesk.Revit.DB.Transaction transaction = new Autodesk.Revit.DB.Transaction(document_0, "HT Delete Old Void Cutter");
					transaction.Start();
					foreach (string item in list)
					{
						if (long.TryParse(item.Substring("RevitVoid:".Length), out var result))
						{
							ElementId elementId = ElementIdCompat.KSInAEUoaV8((int)result);
							if (document_0.GetElement(elementId) != null)
							{
								document_0.Delete(elementId);
							}
						}
					}
					transaction.Commit();
				}
				catch (Exception ex)
				{
					LogHelper.WjZndVAcK3k("Loi khi xoa Void cu: " + ex.Message);
				}
			}
		}
		if (XttslQLWcJW(document_0, new Reference((Element)object_1)) == null)
		{
			try
			{
				List<Solid> list2 = pOqslv717sm((Element)object_1);
				Transform transform = ((Instance)object_1).GetTransform();
				XYZ xYZ = transform.BasisZ.Normalize();
				XYZ origin = transform.Origin;
				if (list2.Count <= 0)
				{
					origin = jdJslwSlU5l(object_1);
				}
				else
				{
					XYZ xYZ2 = transform.BasisX.Normalize();
					XYZ xYZ3 = transform.BasisY.Normalize();
					XYZ xYZ4 = transform.BasisZ.Normalize();
					tn8slG7kTGO(list2, transform.Origin, xYZ2, xYZ3, xYZ4, out var double_18, out var double_19, out var double_20, out var double_21, out var double_22, out var double_23);
					double num = double_19 - double_18;
					double num2 = double_21 - double_20;
					double num3 = double_23 - double_22;
					if (num3 < num || !(num3 >= num2))
					{
						if (num2 < num || !(num2 >= num3))
						{
							xYZ = xYZ2;
							origin = transform.Origin + xYZ2 * (double_18 / 304.8);
						}
						else
						{
							xYZ = xYZ3;
							origin = transform.Origin + xYZ3 * (double_20 / 304.8);
						}
					}
					else
					{
						xYZ = xYZ4;
						origin = transform.Origin + xYZ4 * (double_22 / 304.8);
					}
					if (xYZ.Z < -0.1)
					{
						xYZ = -xYZ;
						double num4 = Math.Max(num, Math.Max(num2, num3));
						origin -= xYZ * (num4 / 304.8);
					}
				}
				if (!bool_2)
				{
					LogHelper.Log("SteelColumnBaseService: Bo qua Cut Geometry chan cot theo tuy chon cua nguoi dung.");
				}
				else
				{
					using Autodesk.Revit.DB.Transaction transaction2 = new Autodesk.Revit.DB.Transaction(document_0, "HT Shorten Column Base Void");
					transaction2.Start();
					XYZ xyz_ = origin;
					double double_24 = 800.0;
					double double_25 = 800.0;
					if (VoidCutterFamilyService.cL9TLHXQrPk(document_0, (Element)object_1, xyz_, xYZ, double_24, double_25, double_0, out var elementId_) && elementId_ != null && elementId_ != ElementId.InvalidElementId)
					{
						list_5.Add($"RevitVoid:{elementId_.bqynAg4Pog4()}");
					}
					transaction2.Commit();
				}
			}
			catch (Exception ex2)
			{
				LogHelper.WjZndVAcK3k("Khong the thuc hien Void Cut chan cot ngoai Transaction: " + ex2.Message);
			}
		}
		using FabricationTransaction fabricationTransaction = new FabricationTransaction(document_0, isReadOnly: false, "Tao Lien Ket Chan Cot");
		try
		{
			LogHelper.Log("SteelColumnBaseService: Bat dau thuc hien tao lien ket");
			if (list_4 != null && list_4.Count > 0)
			{
				foreach (string item2 in list_4)
				{
					try
					{
						if (!string.IsNullOrEmpty(item2) && !item2.StartsWith("RevitVoid:"))
						{
							FilerObject filerObjectByHandle = FilerObject.GetFilerObjectByHandle(item2);
							if (filerObjectByHandle != null)
							{
								filerObjectByHandle.DelFromDb();
								filerObjectByHandle.Dispose();
							}
						}
					}
					catch (Exception ex3)
					{
						LogHelper.WjZndVAcK3k("Loi khi xoa doi tuong cu handle " + item2 + ": " + ex3.Message);
					}
				}
			}
			List<Solid> list3 = pOqslv717sm((Element)object_1);
			Transform transform2 = ((Instance)object_1).GetTransform();
			XYZ xYZ5 = transform2.BasisZ.Normalize();
			XYZ origin2 = transform2.Origin;
			double num5 = 3000.0;
			if (list3.Count <= 0)
			{
				origin2 = jdJslwSlU5l(object_1);
			}
			else
			{
				XYZ xYZ6 = transform2.BasisX.Normalize();
				XYZ xYZ7 = transform2.BasisY.Normalize();
				XYZ xYZ8 = transform2.BasisZ.Normalize();
				tn8slG7kTGO(list3, transform2.Origin, xYZ6, xYZ7, xYZ8, out var double_26, out var double_27, out var double_28, out var double_29, out var double_30, out var double_31);
				double num6 = double_27 - double_26;
				double num7 = double_29 - double_28;
				double num8 = double_31 - double_30;
				if (num8 < num6 || !(num8 >= num7))
				{
					if (num7 < num6 || !(num7 >= num8))
					{
						xYZ5 = xYZ6;
						num5 = num6;
						origin2 = transform2.Origin + xYZ6 * (double_26 / 304.8);
					}
					else
					{
						xYZ5 = xYZ7;
						num5 = num7;
						origin2 = transform2.Origin + xYZ7 * (double_28 / 304.8);
					}
				}
				else
				{
					xYZ5 = xYZ8;
					num5 = num8;
					origin2 = transform2.Origin + xYZ8 * (double_30 / 304.8);
				}
				if (xYZ5.Z < -0.1)
				{
					xYZ5 = -xYZ5;
					origin2 -= xYZ5 * (num5 / 304.8);
				}
			}
			M0Isty3xC6a4ORA241AV m0Isty3xC6a4ORA241AV = uJRslhwexOM(list3, origin2, xYZ5, transform2, 15.0);
			XYZ xYZ9 = ((!m0Isty3xC6a4ORA241AV.IsSolidProbeSuccess) ? transform2.BasisX.Normalize() : m0Isty3xC6a4ORA241AV.VWeb);
			XYZ xYZ10 = ((!m0Isty3xC6a4ORA241AV.IsSolidProbeSuccess) ? transform2.BasisY.Normalize() : m0Isty3xC6a4ORA241AV.VFlange);
			XYZ xYZ11 = xYZ5;
			XYZ xYZ12 = ((!m0Isty3xC6a4ORA241AV.IsSolidProbeSuccess) ? origin2 : m0Isty3xC6a4ORA241AV.CenterPointWcs);
			double x = xYZ12.X * 304.8;
			double y = xYZ12.Y * 304.8;
			double z = xYZ12.Z * 304.8;
			Vector3d vector3d = new Vector3d(xYZ9.X, xYZ9.Y, xYZ9.Z);
			Vector3d vector3d2 = new Vector3d(xYZ10.X, xYZ10.Y, xYZ10.Z);
			Vector3d vector3d3 = new Vector3d(xYZ11.X, xYZ11.Y, xYZ11.Z);
			Point3d point3d = new Point3d(x, y, z);
			new Autodesk.AdvanceSteel.Geometry.Plane(point3d, vector3d, vector3d2);
			LogHelper.Log($"Column base point (feet): {xYZ12}, asOrigin (mm): {point3d.x}, {point3d.y}, {point3d.z}");
			FilerObject filerObject = XttslQLWcJW(document_0, new Reference((Element)object_1));
			if (filerObject == null)
			{
				LogHelper.WjZndVAcK3k("Khong the lay FilerObject cua cot thep (co the do la cot to hop vat/Blend). Tiep tuc tao Plate, Anchors, Welds va Stiffeners doc lap...");
			}
			Point3d point3d2 = point3d;
			Plate plate = new Plate(new Autodesk.AdvanceSteel.Geometry.Plane(point3d2, vector3d, vector3d2), point3d2, double_1, double_2);
			plate.Thickness = double_0;
			plate.Portioning = 0.0;
			plate.WriteToDb();
			list_5.Add(plate.Handle);
			LogHelper.Log("SteelColumnBaseService: Da tao xong Plate");
			if (filerObject is AtomicElement atomicElement)
			{
				try
				{
					BeamShortening beamShortening = new BeamShortening();
					atomicElement.AddFeature(beamShortening);
					Vector3d zWCS = new Vector3d(0.0 - xYZ11.X, 0.0 - xYZ11.Y, 0.0 - xYZ11.Z);
					beamShortening.Set(point3d2, zWCS);
					list_5.Add(beamShortening.Handle);
					LogHelper.Log($"SteelColumnBaseService: Da tao xong Shorten chan cot len {double_0}mm");
				}
				catch (Exception ex4)
				{
					LogHelper.WjZndVAcK3k("Khong the tao Shorten chan cot: " + ex4.Message);
				}
			}
			string text = string_1;
			if (!(string_1 == "DIN 7990"))
			{
				switch (string_1)
				{
				case "ISO 4014":
					text = "4014";
					break;
				case "Anchor":
					text = "US Hooked Anchors";
					break;
				case "AnchorM":
					text = "Anchors L - PN";
					break;
				}
			}
			else
			{
				text = "7990";
			}
			string grade = string_2;
			string boltAssembly = "Mu2S";
			switch (text)
			{
			case "7990":
			{
				string text2;
				switch (string_2)
				{
				case "8.8":
				case "10.9":
				case "10.9S":
					text2 = "5.6";
					break;
				default:
					text2 = "4.6";
					break;
				}
				grade = text2;
				boltAssembly = "MuS";
				break;
			}
			case "4014":
				grade = ((!(string_2 == "8.8")) ? "10.9" : "8.8");
				boltAssembly = "Mu2S";
				break;
			case "ASTM A325":
				grade = "10.9";
				boltAssembly = "Mu2S";
				break;
			case "ASTM A490":
				grade = "10.9";
				boltAssembly = "Mu2S";
				break;
			case "US Hooked Anchors":
				grade = "10.9";
				boltAssembly = "MuS";
				break;
			case "Anchors L - PN":
				grade = ((!(string_2 == "8.8")) ? "4.6" : "8.8");
				boltAssembly = "MuS";
				break;
			}
			List<double> list_6 = owcsl6gvTXX(list_0);
			List<double> list4 = owcsl6gvTXX(list_1);
			foreach (Ys8mv73xD1wxwVKGlK8E item3 in Ji9slrIiNHB(list_6))
			{
				foreach (double item4 in list4)
				{
					int count = item3.Coords.Count;
					int ny = 1;
					double spacing = item3.Spacing;
					double dy = 0.0;
					double num9 = item3.Coords[0];
					double num10 = item3.Coords[item3.Coords.Count - 1];
					double num11 = (num9 + num10) / 2.0;
					Point3d point3d3 = new Point3d(point3d.x + vector3d.x * num11 + vector3d2.x * item4, point3d.y + vector3d.y * num11 + vector3d2.y * item4, point3d.z + vector3d.z * num11 + vector3d2.z * item4);
					Point3d ptRef = new Point3d(point3d3.x - vector3d3.x * double_0, point3d3.y - vector3d3.y * double_0, point3d3.z - vector3d3.z * double_0);
					ScrewBoltPattern screwBoltPattern = ((!(text == "US Hooked Anchors") && !(text == "Anchors L - PN")) ? ((ScrewBoltPattern)new FinitRectScrewBoltPattern(point3d3, ptRef, vector3d, vector3d2)
					{
						Nx = count,
						Ny = ny,
						Dx = spacing,
						Dy = dy
					}) : ((ScrewBoltPattern)new AnchorPattern(point3d3, ptRef, vector3d, vector3d2)
					{
						Nx = count,
						Ny = ny,
						Dx = spacing,
						Dy = dy,
						ScrewLength = double_4
					}));
					screwBoltPattern.Standard = text;
					screwBoltPattern.Grade = grade;
					screwBoltPattern.BoltAssembly = boltAssembly;
					screwBoltPattern.ScrewDiameter = double_3;
					FilerObject[] elems = ((!(filerObject != null)) ? new FilerObject[1] { plate } : new FilerObject[2] { plate, filerObject });
					screwBoltPattern.Connect(elems, AtomicElement.eAssemblyLocation.kOnSite);
					screwBoltPattern.WriteToDb();
					list_5.Add(screwBoltPattern.Handle);
				}
			}
			LogHelper.Log("SteelColumnBaseService: Da tao xong tat ca nhom bu long doc lap");
			try
			{
				WeldPoint weldPoint = new WeldPoint(point3d, vector3d, vector3d2);
				weldPoint.Thickness = double_5;
				weldPoint.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
				FilerObject[] elems2 = ((filerObject != null) ? new FilerObject[2] { plate, filerObject } : new FilerObject[1] { plate });
				weldPoint.Connect(elems2, AtomicElement.eAssemblyLocation.kInShop);
				weldPoint.WriteToDb();
				list_5.Add(weldPoint.Handle);
				LogHelper.Log("SteelColumnBaseService: Da tao xong duong han WeldPoint");
			}
			catch (Exception ex5)
			{
				LogHelper.dJPnYzDI6v1("Loi khi tao WeldPoint nhung van tiep tuc: ", ex5);
			}
			double num12 = ((!m0Isty3xC6a4ORA241AV.IsSolidProbeSuccess) ? 300.0 : m0Isty3xC6a4ORA241AV.TotalDepth);
			if (m0Isty3xC6a4ORA241AV.IsSolidProbeSuccess)
			{
				_ = m0Isty3xC6a4ORA241AV.FlangeWidth;
			}
			if (m0Isty3xC6a4ORA241AV.IsSolidProbeSuccess)
			{
				_ = m0Isty3xC6a4ORA241AV.FlangeThickness;
			}
			double num13 = ((!m0Isty3xC6a4ORA241AV.IsSolidProbeSuccess) ? 8.0 : m0Isty3xC6a4ORA241AV.WebThickness);
			if (bool_0 && double_6 > 0.0 && double_7 > 0.0 && double_8 > 0.0 && list_2 != null)
			{
				try
				{
					List<double> list5 = new List<double>();
					foreach (double item5 in list_2)
					{
						bool flag = false;
						foreach (double item6 in list5)
						{
							if (!(Math.Abs(item6 - item5) >= 0.1))
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							list5.Add(item5);
						}
					}
					foreach (double item7 in list5)
					{
						Point3d point3d4 = new Point3d(point3d.x + vector3d.x * (num13 / 2.0) + vector3d2.x * item7, point3d.y + vector3d.y * (num13 / 2.0) + vector3d2.y * item7, point3d.z + vector3d.z * (num13 / 2.0) + vector3d2.z * item7);
						double num14 = Math.Max(0.0, Math.Min(double_9, Math.Min(double_7, double_8) - 5.0));
						double num15 = Math.Max(0.0, Math.Min(double_10, double_7 - num14 - 5.0));
						double num16 = Math.Max(0.0, Math.Min(double_11, double_8 - num14 - 5.0));
						Autodesk.AdvanceSteel.Geometry.Plane plane = new Autodesk.AdvanceSteel.Geometry.Plane(point3d4, vector3d, vector3d3);
						List<Point3d> list6 = new List<Point3d>();
						if (num14 <= 1.0)
						{
							list6.Add(STmsl0ffRjA(point3d4, vector3d, vector3d3, 0.0, 0.0));
						}
						else
						{
							list6.Add(STmsl0ffRjA(point3d4, vector3d, vector3d3, num14, 0.0));
						}
						list6.Add(STmsl0ffRjA(point3d4, vector3d, vector3d3, double_7, 0.0));
						if (!(num16 <= 1.0))
						{
							list6.Add(STmsl0ffRjA(point3d4, vector3d, vector3d3, double_7, double_8 - num16));
						}
						if (num15 <= 1.0)
						{
							if (!(num16 > 1.0))
							{
								list6.Add(STmsl0ffRjA(point3d4, vector3d, vector3d3, double_7, double_8));
							}
						}
						else
						{
							list6.Add(STmsl0ffRjA(point3d4, vector3d, vector3d3, double_7 - num15, double_8));
						}
						list6.Add(STmsl0ffRjA(point3d4, vector3d, vector3d3, 0.0, double_8));
						if (!(num14 <= 1.0))
						{
							list6.Add(STmsl0ffRjA(point3d4, vector3d, vector3d3, 0.0, num14));
						}
						Point3d[] arrVerticesWCS = list6.ToArray();
						Plate plate2 = new Plate(plane, arrVerticesWCS);
						plate2.Thickness = double_6;
						plate2.Portioning = 0.5;
						plate2.WriteToDb();
						if (!string.IsNullOrEmpty(plate2.Handle))
						{
							list_5.Add(plate2.Handle);
							try
							{
								double double_32 = ((num14 <= 1.0) ? 0.0 : num14) + (double_7 - ((num14 <= 1.0) ? 0.0 : num14)) / 2.0;
								WeldPoint weldPoint2 = new WeldPoint(STmsl0ffRjA(point3d4, vector3d, vector3d3, double_32, 0.0), vector3d, vector3d2);
								weldPoint2.Thickness = double_5;
								weldPoint2.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
								weldPoint2.Connect(new FilerObject[2] { plate, plate2 }, AtomicElement.eAssemblyLocation.kInShop);
								weldPoint2.WriteToDb();
								list_5.Add(weldPoint2.Handle);
							}
							catch (Exception ex6)
							{
								LogHelper.WjZndVAcK3k("Loi khi tao duong han suon bung phai: " + ex6.Message);
							}
						}
						Point3d point3d5 = new Point3d(point3d.x - vector3d.x * (num13 / 2.0) + vector3d2.x * item7, point3d.y - vector3d.y * (num13 / 2.0) + vector3d2.y * item7, point3d.z - vector3d.z * (num13 / 2.0) + vector3d2.z * item7);
						Autodesk.AdvanceSteel.Geometry.Plane plane2 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d5, -vector3d, vector3d3);
						List<Point3d> list7 = new List<Point3d>();
						if (num14 <= 1.0)
						{
							list7.Add(STmsl0ffRjA(point3d5, -vector3d, vector3d3, 0.0, 0.0));
						}
						else
						{
							list7.Add(STmsl0ffRjA(point3d5, -vector3d, vector3d3, num14, 0.0));
						}
						list7.Add(STmsl0ffRjA(point3d5, -vector3d, vector3d3, double_7, 0.0));
						if (!(num16 <= 1.0))
						{
							list7.Add(STmsl0ffRjA(point3d5, -vector3d, vector3d3, double_7, double_8 - num16));
						}
						if (num15 <= 1.0)
						{
							if (!(num16 > 1.0))
							{
								list7.Add(STmsl0ffRjA(point3d5, -vector3d, vector3d3, double_7, double_8));
							}
						}
						else
						{
							list7.Add(STmsl0ffRjA(point3d5, -vector3d, vector3d3, double_7 - num15, double_8));
						}
						list7.Add(STmsl0ffRjA(point3d5, -vector3d, vector3d3, 0.0, double_8));
						if (!(num14 <= 1.0))
						{
							list7.Add(STmsl0ffRjA(point3d5, -vector3d, vector3d3, 0.0, num14));
						}
						Point3d[] arrVerticesWCS2 = list7.ToArray();
						Plate plate3 = new Plate(plane2, arrVerticesWCS2);
						plate3.Thickness = double_6;
						plate3.Portioning = 0.5;
						plate3.WriteToDb();
						if (!string.IsNullOrEmpty(plate3.Handle))
						{
							list_5.Add(plate3.Handle);
							try
							{
								double double_33 = ((num14 <= 1.0) ? 0.0 : num14) + (double_7 - ((num14 <= 1.0) ? 0.0 : num14)) / 2.0;
								WeldPoint weldPoint3 = new WeldPoint(STmsl0ffRjA(point3d5, -vector3d, vector3d3, double_33, 0.0), vector3d, vector3d2);
								weldPoint3.Thickness = double_5;
								weldPoint3.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
								weldPoint3.Connect(new FilerObject[2] { plate, plate3 }, AtomicElement.eAssemblyLocation.kInShop);
								weldPoint3.WriteToDb();
								list_5.Add(weldPoint3.Handle);
							}
							catch (Exception ex7)
							{
								LogHelper.WjZndVAcK3k("Loi khi tao duong han suon bung trai: " + ex7.Message);
							}
						}
					}
					LogHelper.Log("SteelColumnBaseService: Da tao xong gia cuong ban bung (Web Stiffeners)");
				}
				catch (Exception ex8)
				{
					LogHelper.dJPnYzDI6v1("Loi khi tao gia cuong ban bung: ", ex8);
				}
			}
			if (bool_1 && double_12 > 0.0 && double_13 > 0.0 && double_14 > 0.0 && list_3 != null)
			{
				try
				{
					List<double> list8 = new List<double>();
					foreach (double item8 in list_3)
					{
						bool flag2 = false;
						foreach (double item9 in list8)
						{
							if (!(Math.Abs(item9 - item8) >= 0.1))
							{
								flag2 = true;
								break;
							}
						}
						if (!flag2)
						{
							list8.Add(item8);
						}
					}
					double slopeTop = m0Isty3xC6a4ORA241AV.SlopeTop;
					double num17 = 0.0 - m0Isty3xC6a4ORA241AV.SlopeBot;
					double num18 = Math.Max(0.0, Math.Min(double_15, Math.Min(double_13, double_14) - 5.0));
					double num19 = Math.Max(0.0, Math.Min(double_16, double_13 - num18 - 5.0));
					double num20 = Math.Max(0.0, Math.Min(double_17, double_14 - num18 - 5.0));
					foreach (double item10 in list8)
					{
						Point3d point3d6 = new Point3d(point3d.x + vector3d2.x * (num12 / 2.0) + vector3d.x * item10, point3d.y + vector3d2.y * (num12 / 2.0) + vector3d.y * item10, point3d.z + vector3d2.z * (num12 / 2.0) + vector3d.z * item10);
						Autodesk.AdvanceSteel.Geometry.Plane plane3 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d6, vector3d2, vector3d3);
						List<Point3d> list9 = new List<Point3d>();
						if (num18 <= 1.0)
						{
							list9.Add(STmsl0ffRjA(point3d6, vector3d2, vector3d3, 0.0, 0.0));
						}
						else
						{
							list9.Add(STmsl0ffRjA(point3d6, vector3d2, vector3d3, num18, 0.0));
						}
						list9.Add(STmsl0ffRjA(point3d6, vector3d2, vector3d3, double_13, 0.0));
						if (!(num20 <= 1.0))
						{
							list9.Add(STmsl0ffRjA(point3d6, vector3d2, vector3d3, double_13, double_14 - num20));
						}
						double num21 = double_14 * slopeTop;
						double num22 = Math.Max(num21, double_13 - ((num19 <= 1.0) ? 0.0 : num19));
						if (num19 <= 1.0 || !(num22 > num21 + 1.0))
						{
							if (!(num20 > 1.0) && num22 > num21 + 1.0)
							{
								list9.Add(STmsl0ffRjA(point3d6, vector3d2, vector3d3, double_13, double_14));
							}
						}
						else
						{
							list9.Add(STmsl0ffRjA(point3d6, vector3d2, vector3d3, num22, double_14));
						}
						list9.Add(STmsl0ffRjA(point3d6, vector3d2, vector3d3, num21, double_14));
						if (!(num18 <= 1.0))
						{
							list9.Add(STmsl0ffRjA(point3d6, vector3d2, vector3d3, num18 * slopeTop, num18));
						}
						Point3d[] arrVerticesWCS3 = list9.ToArray();
						Plate plate4 = new Plate(plane3, arrVerticesWCS3);
						plate4.Thickness = double_12;
						plate4.Portioning = 0.5;
						plate4.WriteToDb();
						if (!string.IsNullOrEmpty(plate4.Handle))
						{
							list_5.Add(plate4.Handle);
							try
							{
								double double_34 = ((num18 <= 1.0) ? 0.0 : num18) + (double_13 - ((num18 <= 1.0) ? 0.0 : num18)) / 2.0;
								WeldPoint weldPoint4 = new WeldPoint(STmsl0ffRjA(point3d6, vector3d2, vector3d3, double_34, 0.0), vector3d, vector3d2);
								weldPoint4.Thickness = double_5;
								weldPoint4.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
								weldPoint4.Connect(new FilerObject[2] { plate, plate4 }, AtomicElement.eAssemblyLocation.kInShop);
								weldPoint4.WriteToDb();
								list_5.Add(weldPoint4.Handle);
							}
							catch (Exception ex9)
							{
								LogHelper.WjZndVAcK3k("Loi khi tao duong han suon canh tren: " + ex9.Message);
							}
						}
						Point3d point3d7 = new Point3d(point3d.x - vector3d2.x * (num12 / 2.0) + vector3d.x * item10, point3d.y - vector3d2.y * (num12 / 2.0) + vector3d.y * item10, point3d.z - vector3d2.z * (num12 / 2.0) + vector3d.z * item10);
						Autodesk.AdvanceSteel.Geometry.Plane plane4 = new Autodesk.AdvanceSteel.Geometry.Plane(point3d7, -vector3d2, vector3d3);
						List<Point3d> list10 = new List<Point3d>();
						if (num18 <= 1.0)
						{
							list10.Add(STmsl0ffRjA(point3d7, -vector3d2, vector3d3, 0.0, 0.0));
						}
						else
						{
							list10.Add(STmsl0ffRjA(point3d7, -vector3d2, vector3d3, num18, 0.0));
						}
						list10.Add(STmsl0ffRjA(point3d7, -vector3d2, vector3d3, double_13, 0.0));
						if (!(num20 <= 1.0))
						{
							list10.Add(STmsl0ffRjA(point3d7, -vector3d2, vector3d3, double_13, double_14 - num20));
						}
						double num23 = double_14 * num17;
						double num24 = Math.Max(num23, double_13 - ((num19 <= 1.0) ? 0.0 : num19));
						if (num19 <= 1.0 || !(num24 > num23 + 1.0))
						{
							if (!(num20 > 1.0) && num24 > num23 + 1.0)
							{
								list10.Add(STmsl0ffRjA(point3d7, -vector3d2, vector3d3, double_13, double_14));
							}
						}
						else
						{
							list10.Add(STmsl0ffRjA(point3d7, -vector3d2, vector3d3, num24, double_14));
						}
						list10.Add(STmsl0ffRjA(point3d7, -vector3d2, vector3d3, num23, double_14));
						if (!(num18 <= 1.0))
						{
							list10.Add(STmsl0ffRjA(point3d7, -vector3d2, vector3d3, num18 * num17, num18));
						}
						Point3d[] arrVerticesWCS4 = list10.ToArray();
						Plate plate5 = new Plate(plane4, arrVerticesWCS4);
						plate5.Thickness = double_12;
						plate5.Portioning = 0.5;
						plate5.WriteToDb();
						if (!string.IsNullOrEmpty(plate5.Handle))
						{
							list_5.Add(plate5.Handle);
							try
							{
								double double_35 = ((num18 <= 1.0) ? 0.0 : num18) + (double_13 - ((num18 <= 1.0) ? 0.0 : num18)) / 2.0;
								WeldPoint weldPoint5 = new WeldPoint(STmsl0ffRjA(point3d7, -vector3d2, vector3d3, double_35, 0.0), vector3d, vector3d2);
								weldPoint5.Thickness = double_5;
								weldPoint5.AssemblyLocation = AtomicElement.eAssemblyLocation.kInShop;
								weldPoint5.Connect(new FilerObject[2] { plate, plate5 }, AtomicElement.eAssemblyLocation.kInShop);
								weldPoint5.WriteToDb();
								list_5.Add(weldPoint5.Handle);
							}
							catch (Exception ex10)
							{
								LogHelper.WjZndVAcK3k("Loi khi tao duong han suon canh duoi: " + ex10.Message);
							}
						}
					}
					LogHelper.Log("SteelColumnBaseService: Da tao xong gia cuong ban canh (Flange Stiffeners)");
				}
				catch (Exception ex11)
				{
					LogHelper.dJPnYzDI6v1("Loi khi tao gia cuong ban canh: ", ex11);
				}
			}
			fabricationTransaction.Commit();
			LogHelper.Log("SteelColumnBaseService: Giao dich thoi gian thuc da hoan thanh");
			return true;
		}
		catch (Exception ex12)
		{
			LogHelper.dJPnYzDI6v1("Loi trong qua trinh tao lien ket chan cot: ", ex12);
			LastErrorMessage = ex12.Message;
			fabricationTransaction.CancelTransaction();
			return false;
		}
	}

	public static List<Solid> pOqslv717sm(Element element_0)
	{
		List<Solid> list = new List<Solid>();
		if (element_0 != null)
		{
			Options options = new Options
			{
				ComputeReferences = true,
				DetailLevel = ViewDetailLevel.Fine,
				IncludeNonVisibleObjects = true
			};
			GeometryElement geometryElement = element_0.get_Geometry(options);
			if (!(geometryElement == null))
			{
				dGvslB3h2eI(geometryElement, list);
				return list;
			}
			return list;
		}
		return list;
	}

	private static void dGvslB3h2eI(GeometryElement geometryElement_0, List<Solid> list_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid { Volume: >1E-06 } solid))
			{
				if (!(item is GeometryInstance geometryInstance))
				{
					continue;
				}
				GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
				if (!(instanceGeometry != null))
				{
					GeometryElement symbolGeometry = geometryInstance.GetSymbolGeometry();
					if (symbolGeometry != null)
					{
						dGvslB3h2eI(symbolGeometry, list_0);
					}
				}
				else
				{
					dGvslB3h2eI(instanceGeometry, list_0);
				}
			}
			else
			{
				list_0.Add(solid);
			}
		}
	}

	public static void tn8slG7kTGO(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, XYZ xyz_2, XYZ xyz_3, out double double_0, out double double_1, out double double_2, out double double_3, out double double_4, out double double_5)
	{
		double_0 = 999999.0;
		double_1 = -999999.0;
		double_2 = 999999.0;
		double_3 = -999999.0;
		double_4 = 999999.0;
		double_5 = -999999.0;
		foreach (Solid item in list_0)
		{
			foreach (Edge edge in item.Edges)
			{
				IList<XYZ> list = edge.Tessellate();
				if (list == null)
				{
					continue;
				}
				foreach (XYZ item2 in list)
				{
					XYZ xYZ = item2 - xyz_0;
					double num = xYZ.DotProduct(xyz_1) * 304.8;
					double num2 = xYZ.DotProduct(xyz_2) * 304.8;
					double num3 = xYZ.DotProduct(xyz_3) * 304.8;
					if (!(num >= double_0))
					{
						double_0 = num;
					}
					if (!(num <= double_1))
					{
						double_1 = num;
					}
					if (!(num2 >= double_2))
					{
						double_2 = num2;
					}
					if (!(num2 <= double_3))
					{
						double_3 = num2;
					}
					if (!(num3 >= double_4))
					{
						double_4 = num3;
					}
					if (num3 > double_5)
					{
						double_5 = num3;
					}
				}
			}
		}
	}

	public static M0Isty3xC6a4ORA241AV uJRslhwexOM(List<Solid> list_0, XYZ xyz_0, XYZ xyz_1, Transform transform_0, double double_0)
	{
		M0Isty3xC6a4ORA241AV m0Isty3xC6a4ORA241AV = new M0Isty3xC6a4ORA241AV();
		XYZ xYZ = xyz_0 + xyz_1 * (double_0 / 304.8);
		List<XYZ> list = new List<XYZ>();
		foreach (Solid item4 in list_0)
		{
			foreach (Edge edge in item4.Edges)
			{
				IList<XYZ> list2 = edge.Tessellate();
				if (list2 == null || list2.Count < 2)
				{
					continue;
				}
				for (int i = 0; i < list2.Count - 1; i++)
				{
					XYZ xYZ2 = list2[i];
					XYZ xYZ3 = list2[i + 1];
					double num = (xYZ2 - xYZ).DotProduct(xyz_1);
					double num2 = (xYZ3 - xYZ).DotProduct(xyz_1);
					if ((!(num > 0.0) && !(num2 < 0.0)) || (!(num < 0.0) && num2 <= 0.0))
					{
						double num3 = num2 - num;
						double num4 = ((Math.Abs(num3) <= 1E-06) ? 0.5 : ((0.0 - num) / num3));
						XYZ item = xYZ2 + num4 * (xYZ3 - xYZ2);
						list.Add(item);
					}
				}
			}
		}
		if (list.Count >= 4)
		{
			XYZ xYZ4 = (transform_0.BasisX - xyz_1 * transform_0.BasisX.DotProduct(xyz_1)).Normalize();
			if (xYZ4.IsZeroLength())
			{
				xYZ4 = transform_0.BasisX;
			}
			XYZ xYZ5 = (transform_0.BasisY - xyz_1 * transform_0.BasisY.DotProduct(xyz_1)).Normalize();
			if (xYZ5.IsZeroLength())
			{
				xYZ5 = transform_0.BasisY;
			}
			if (!(xYZ4.CrossProduct(xYZ5).DotProduct(xyz_1) >= 0.0))
			{
				xYZ5 = -xYZ5;
			}
			double num5 = 999999.0;
			double num6 = -999999.0;
			double num7 = 999999.0;
			double num8 = -999999.0;
			foreach (XYZ item5 in list)
			{
				XYZ xYZ6 = item5 - xYZ;
				double num9 = xYZ6.DotProduct(xYZ5) * 304.8;
				double num10 = xYZ6.DotProduct(xYZ4) * 304.8;
				if (!(num9 >= num7))
				{
					num7 = num9;
				}
				if (!(num9 <= num8))
				{
					num8 = num9;
				}
				if (!(num10 >= num5))
				{
					num5 = num10;
				}
				if (num10 > num6)
				{
					num6 = num10;
				}
			}
			double num11 = num8 - num7;
			double num12 = num6 - num5;
			XYZ xYZ7 = xYZ5;
			XYZ xYZ8 = xYZ4;
			double num13 = num7;
			double num14 = num8;
			double num15 = (num5 + num6) / 2.0;
			double num16 = num12;
			if (num12 <= num11 * 1.1)
			{
				xYZ8 = xYZ7.CrossProduct(xyz_1).Normalize();
				if (!(xYZ8.DotProduct(xYZ4) >= 0.0))
				{
					xYZ8 = -xYZ8;
					xYZ7 = -xYZ7;
					double num17 = num13;
					num13 = 0.0 - num14;
					num14 = 0.0 - num17;
				}
			}
			else
			{
				xYZ7 = xYZ4;
				xYZ8 = xyz_1.CrossProduct(xYZ7).Normalize();
				num13 = num5;
				num14 = num6;
				num15 = (num7 + num8) / 2.0;
				num16 = num11;
			}
			double num18 = (num7 + num8) / 2.0;
			List<double> list3 = new List<double>();
			foreach (XYZ item6 in list)
			{
				XYZ xYZ9 = item6 - xYZ;
				double num19 = xYZ9.DotProduct(xYZ7) * 304.8;
				double item2 = xYZ9.DotProduct(xYZ8) * 304.8;
				if (Math.Abs(num19 - num18) < num11 * 0.25)
				{
					list3.Add(item2);
				}
			}
			double num20 = 8.0;
			if (list3.Count >= 2)
			{
				double num21 = list3.Min();
				double num22 = list3.Max() - num21;
				if (num22 > 2.0 && num22 < num16 * 0.7)
				{
					num20 = num22;
				}
			}
			double num23 = Math.Max(6.0, Math.Min(35.0, num11 * 0.05));
			double stiffenerLength = Math.Max(50.0, num11 - 2.0 * num23);
			double stiffenerWidth = Math.Max(30.0, (num16 - num20) / 2.0);
			double num24 = 150.0;
			XYZ xYZ10 = xyz_0 + xyz_1 * ((double_0 + num24) / 304.8);
			List<XYZ> list4 = new List<XYZ>();
			foreach (Solid item7 in list_0)
			{
				foreach (Edge edge2 in item7.Edges)
				{
					IList<XYZ> list5 = edge2.Tessellate();
					if (list5 == null || list5.Count < 2)
					{
						continue;
					}
					for (int j = 0; j < list5.Count - 1; j++)
					{
						XYZ xYZ11 = list5[j];
						XYZ xYZ12 = list5[j + 1];
						double num25 = (xYZ11 - xYZ10).DotProduct(xyz_1);
						double num26 = (xYZ12 - xYZ10).DotProduct(xyz_1);
						if ((!(num25 > 0.0) && !(num26 < 0.0)) || (!(num25 < 0.0) && num26 <= 0.0))
						{
							double num27 = num26 - num25;
							double num28 = ((Math.Abs(num27) <= 1E-06) ? 0.5 : ((0.0 - num25) / num27));
							XYZ item3 = xYZ11 + num28 * (xYZ12 - xYZ11);
							list4.Add(item3);
						}
					}
				}
			}
			double num29 = 0.0;
			double num30 = 0.0;
			if (list4.Count >= 4)
			{
				double num31 = 999999.0;
				double num32 = -999999.0;
				foreach (XYZ item8 in list4)
				{
					double num33 = (item8 - xYZ10).DotProduct(xYZ7) * 304.8;
					if (!(num33 >= num31))
					{
						num31 = num33;
					}
					if (num33 > num32)
					{
						num32 = num33;
					}
				}
				num29 = (num32 - num14) / num24;
				num30 = (num31 - num13) / num24;
			}
			double num34 = num14 - double_0 * num29;
			double num35 = num13 - double_0 * num30;
			double totalDepth = num34 - num35;
			double num36 = (num34 + num35) / 2.0;
			m0Isty3xC6a4ORA241AV.IsSolidProbeSuccess = true;
			m0Isty3xC6a4ORA241AV.TotalDepth = totalDepth;
			m0Isty3xC6a4ORA241AV.FlangeWidth = num16;
			m0Isty3xC6a4ORA241AV.WebThickness = num20;
			m0Isty3xC6a4ORA241AV.FlangeThickness = num23;
			m0Isty3xC6a4ORA241AV.StiffenerLength = stiffenerLength;
			m0Isty3xC6a4ORA241AV.StiffenerWidth = stiffenerWidth;
			m0Isty3xC6a4ORA241AV.SlopeTop = num29;
			m0Isty3xC6a4ORA241AV.SlopeBot = num30;
			m0Isty3xC6a4ORA241AV.VFlange = xYZ7;
			m0Isty3xC6a4ORA241AV.VWeb = xYZ8;
			m0Isty3xC6a4ORA241AV.VAxis = xyz_1;
			m0Isty3xC6a4ORA241AV.CenterLocalX = 0.0;
			m0Isty3xC6a4ORA241AV.CenterLocalY = num15;
			m0Isty3xC6a4ORA241AV.CenterLocalZ = num36;
			m0Isty3xC6a4ORA241AV.CenterPointWcs = xyz_0 + xYZ7 * (num36 / 304.8) + xYZ8 * (num15 / 304.8);
			return m0Isty3xC6a4ORA241AV;
		}
		m0Isty3xC6a4ORA241AV.IsSolidProbeSuccess = false;
		return m0Isty3xC6a4ORA241AV;
	}

	public static XYZ jdJslwSlU5l(object object_1)
	{
		Autodesk.Revit.DB.Document document = ((Element)object_1).Document;
		List<Solid> list = pOqslv717sm((Element)object_1);
		if (list.Count <= 0)
		{
			XYZ result = XYZ.Zero;
			if (!(((Element)object_1).Location is LocationPoint locationPoint))
			{
				if (((Element)object_1).Location is LocationCurve locationCurve)
				{
					XYZ endPoint = locationCurve.Curve.GetEndPoint(0);
					XYZ endPoint2 = locationCurve.Curve.GetEndPoint(1);
					result = ((endPoint.Z >= endPoint2.Z) ? endPoint2 : endPoint);
				}
			}
			else
			{
				double num = 0.0;
				Parameter parameter = ((Element)object_1).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM);
				if (parameter != null && parameter.HasValue)
				{
					ElementId id = parameter.AsElementId();
					if (document.GetElement(id) is Level level)
					{
						num = level.Elevation;
					}
				}
				double num2 = 0.0;
				Parameter parameter2 = ((Element)object_1).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_OFFSET_PARAM);
				if (parameter2 != null && parameter2.HasValue)
				{
					num2 = parameter2.AsDouble();
				}
				double z = num + num2;
				result = new XYZ(locationPoint.Point.X, locationPoint.Point.Y, z);
			}
			return result;
		}
		Transform transform = ((Instance)object_1).GetTransform();
		XYZ xYZ = transform.BasisX.Normalize();
		XYZ xYZ2 = transform.BasisY.Normalize();
		XYZ xYZ3 = transform.BasisZ.Normalize();
		tn8slG7kTGO(list, transform.Origin, xYZ, xYZ2, xYZ3, out var double_, out var double_2, out var double_3, out var double_4, out var double_5, out var double_6);
		double num3 = double_2 - double_;
		double num4 = double_4 - double_3;
		double num5 = double_6 - double_5;
		XYZ xYZ4 = xYZ3;
		double num6 = double_5;
		double num7 = num5;
		if (num3 < num4 || !(num3 >= num5))
		{
			if (!(num4 < num3) && num4 >= num5)
			{
				xYZ4 = xYZ2;
				num6 = double_3;
				num7 = num4;
			}
		}
		else
		{
			xYZ4 = xYZ;
			num6 = double_;
			num7 = num3;
		}
		if (!(xYZ4.Z >= -0.1))
		{
			xYZ4 = -xYZ4;
			num6 = 0.0 - num6 - num7;
		}
		XYZ xYZ5 = transform.Origin + xYZ4 * (num6 / 304.8);
		M0Isty3xC6a4ORA241AV m0Isty3xC6a4ORA241AV = uJRslhwexOM(list, xYZ5, xYZ4, transform, 15.0);
		if (m0Isty3xC6a4ORA241AV.IsSolidProbeSuccess)
		{
			return m0Isty3xC6a4ORA241AV.CenterPointWcs - xYZ4 * 0.049212598425196846;
		}
		return xYZ5;
	}

	private static FilerObject? XttslQLWcJW(Autodesk.Revit.DB.Document document_0, Reference reference_0)
	{
		try
		{
			Autodesk.AdvanceSteel.DocumentManagement.Document currentDocument = DocumentManager.GetCurrentDocument();
			if (currentDocument != null)
			{
				OpenDatabase currentDatabase = currentDocument.CurrentDatabase;
				if (currentDatabase != null)
				{
					Element element = document_0.GetElement(reference_0);
					if (SteelElementProperties.GetSteelElementProperties(element) != null)
					{
						Guid fabricationUniqueID = SteelElementProperties.GetFabricationUniqueID(document_0, reference_0);
						return FilerObject.GetFilerObjectByHandle(currentDatabase.getUidDictionary().GetHandle(fabricationUniqueID));
					}
					LogHelper.Log($"GetFilerObject: Cot ID {element.Id} la cot to hop vat/Blend. Tao phan tu Advance Steel doc lap.");
					return null;
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi lay FilerObject tu Reference: ", ex);
			LastErrorMessage = "Loi khi lay FilerObject tu Revit Element: " + ex.Message;
		}
		return null;
	}

	private static List<double> owcsl6gvTXX(List<double> list_0)
	{
		List<double> list = new List<double>();
		if (list_0 == null || list_0.Count == 0)
		{
			list.Add(0.0);
			return list;
		}
		double num = 0.0;
		foreach (double item in list_0)
		{
			num += item;
		}
		double num2 = (0.0 - num) / 2.0;
		list.Add(num2);
		foreach (double item2 in list_0)
		{
			num2 += item2;
			list.Add(num2);
		}
		return list;
	}

	private static List<Ys8mv73xD1wxwVKGlK8E> Ji9slrIiNHB(List<double> list_0)
	{
		List<Ys8mv73xD1wxwVKGlK8E> list = new List<Ys8mv73xD1wxwVKGlK8E>();
		if (list_0 == null || list_0.Count == 0)
		{
			return list;
		}
		List<double> list2 = new List<double>(list_0);
		list2.Sort();
		int num = 0;
		while (num < list2.Count)
		{
			Ys8mv73xD1wxwVKGlK8E ys8mv73xD1wxwVKGlK8E = new Ys8mv73xD1wxwVKGlK8E();
			ys8mv73xD1wxwVKGlK8E.Coords.Add(list2[num]);
			if (num != list2.Count - 1)
			{
				double num2 = list2[num + 1] - list2[num];
				ys8mv73xD1wxwVKGlK8E.Coords.Add(list2[num + 1]);
				int i;
				for (i = num + 1; i + 1 < list2.Count && Math.Abs(list2[i + 1] - list2[i] - num2) < 0.1; i++)
				{
					ys8mv73xD1wxwVKGlK8E.Coords.Add(list2[i + 1]);
				}
				ys8mv73xD1wxwVKGlK8E.Spacing = num2;
				list.Add(ys8mv73xD1wxwVKGlK8E);
				num = i + 1;
				continue;
			}
			ys8mv73xD1wxwVKGlK8E.Spacing = 0.0;
			list.Add(ys8mv73xD1wxwVKGlK8E);
			break;
		}
		return list;
	}

	private static double? gRlslXfV2vn(Element element_0, string[] string_1)
	{
		foreach (string name in string_1)
		{
			Parameter parameter = element_0.LookupParameter(name);
			if (parameter != null && parameter.HasValue)
			{
				return parameter.AsDouble() * 304.8;
			}
		}
		return null;
	}

	private static Point3d STmsl0ffRjA(Point3d point3d_0, Vector3d vector3d_0, Vector3d vector3d_1, double double_0, double double_1)
	{
		return new Point3d(point3d_0.x + vector3d_0.x * double_0 + vector3d_1.x * double_1, point3d_0.y + vector3d_0.y * double_0 + vector3d_1.y * double_1, point3d_0.z + vector3d_0.z * double_0 + vector3d_1.z * double_1);
	}

	static SteelColumnBaseService()
	{
		bnssl2nYCmb = "";
	}

	internal static bool NTl6xYwLQpF0QZLFrrnO()
	{
		return ldDFtVwLwBT6StS8GVKh == null;
	}
}

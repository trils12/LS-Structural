using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;

namespace HtStructural.Addin.Features.Modeling.SteelConnection;

using Parameter = Autodesk.Revit.DB.Parameter;

public static class RevitBoltFamilyService
{
	public class vOv0clhmK5nNVLCUP4pD : IFamilyLoadOptions
	{
		internal static object dy1gw7y6zjkh03YAEla2;

		public bool OnFamilyFound(bool bool_0, out bool bool_1)
		{
			bool_1 = true;
			return true;
		}

		public bool OnSharedFamilyFound(Family family_0, bool bool_0, out FamilySource familySource_0, out bool bool_1)
		{
			familySource_0 = FamilySource.Family;
			bool_1 = true;
			return true;
		}

		internal static bool CX3VyYyrV2HIRugfXAis()
		{
			return dy1gw7y6zjkh03YAEla2 == null;
		}
	}

	private static object KQwetorlHNLffvCEc0Nf;

	public static FamilySymbol? p0mTLMj98Mm(Document document_0, double double_0, string string_0 = "@HT_BuLong_LienKet")
	{
		try
		{
			EmbeddedFamilyExtractor.J9Gl9oImXOU();
			string targetBuLongFolder = EmbeddedFamilyExtractor.TargetBuLongFolder;
			Directory.CreateDirectory(targetBuLongFolder);
			string text = Path.Combine(targetBuLongFolder, string_0 + ".rfa");
			Family family = new FilteredElementCollector(document_0).OfClass(typeof(Family)).Cast<Family>().FirstOrDefault((Family f) => f.Name.Equals(string_0, StringComparison.OrdinalIgnoreCase));
			if (family == null && File.Exists(text))
			{
				try
				{
					if (document_0.LoadFamily(text, new vOv0clhmK5nNVLCUP4pD(), out family))
					{
						LogHelper.Log("RevitBoltFamilyService: Da nap Family " + string_0 + " tu " + text);
					}
				}
				catch (Exception ex)
				{
					LogHelper.WjZndVAcK3k("Khong the nap " + text + ": " + ex.Message);
				}
			}
			if (family != null)
			{
				string text2 = "D" + Math.Round(double_0);
				ISet<ElementId> familySymbolIds = family.GetFamilySymbolIds();
				FamilySymbol familySymbol = null;
				FamilySymbol familySymbol2 = null;
				foreach (ElementId item in familySymbolIds)
				{
					if (document_0.GetElement(item) is FamilySymbol familySymbol3)
					{
						if (familySymbol2 == null)
						{
							familySymbol2 = familySymbol3;
						}
						if (familySymbol3.Name.Equals(text2, StringComparison.OrdinalIgnoreCase) || familySymbol3.Name.Equals("M" + Math.Round(double_0), StringComparison.OrdinalIgnoreCase))
						{
							familySymbol = familySymbol3;
							break;
						}
					}
				}
				if (familySymbol == null && familySymbol2 != null)
				{
					try
					{
						familySymbol = familySymbol2.Duplicate(text2) as FamilySymbol;
						if (familySymbol != null)
						{
							double value = double_0 / 304.8;
							double value2 = (double_0 + 2.0) / 304.8;
							Parameter parameter = familySymbol.LookupParameter("D");
							if (parameter != null && !parameter.IsReadOnly)
							{
								parameter.Set(value);
							}
							Parameter parameter2 = familySymbol.LookupParameter("D-LoBL");
							if (parameter2 != null && !parameter2.IsReadOnly)
							{
								parameter2.Set(value2);
							}
							Parameter parameter3 = familySymbol.LookupParameter("Lo");
							if (parameter3 != null && !parameter3.IsReadOnly)
							{
								parameter3.Set(double_0 * 2.0 / 304.8);
							}
							Parameter parameter4 = familySymbol.LookupParameter("L");
							if (parameter4 != null && !parameter4.IsReadOnly)
							{
								parameter4.Set(double_0 * 1.5 / 304.8);
							}
							LogHelper.Log($"RevitBoltFamilyService: Da tao Type bu-long moi '{text2}' voi duong kinh {double_0}mm.");
						}
					}
					catch (Exception ex2)
					{
						LogHelper.WjZndVAcK3k("Khong the duplicate Type " + text2 + ": " + ex2.Message);
						familySymbol = familySymbol2;
					}
				}
				if (familySymbol != null && !familySymbol.IsActive)
				{
					familySymbol.Activate();
				}
				return familySymbol ?? familySymbol2;
			}
			LogHelper.WjZndVAcK3k("RevitBoltFamilyService: Khong tim thay Family " + string_0 + " trong Document hoac dia.");
			return null;
		}
		catch (Exception ex3)
		{
			LogHelper.dJPnYzDI6v1("Loi khi lay/nap FamilySymbol bu-long: ", ex3);
			return null;
		}
	}

	public static ElementId KP6TL9kvRAf(Document document_0, FamilySymbol familySymbol_0, XYZ xyz_0, XYZ xyz_1, double double_0, bool bool_0 = false, Reference? hostFaceRef = null, Face? hostFace = null, Element? hostElement = null, XYZ? refDirection = null)
	{
		if (familySymbol_0 != null)
		{
			try
			{
				if (!familySymbol_0.IsActive)
				{
					familySymbol_0.Activate();
				}
				XYZ xYZ = xyz_1.Normalize();
				XYZ xYZ2 = ((refDirection == null || refDirection.GetLength() <= 0.0001) ? XYZ.BasisX : refDirection.Normalize());
				xYZ2 -= xYZ2.DotProduct(xYZ) * xYZ;
				if (!(xYZ2.GetLength() >= 0.001))
				{
					xYZ2 = ((Math.Abs(xYZ.Z) >= 0.8) ? xYZ.CrossProduct(XYZ.BasisX) : xYZ.CrossProduct(XYZ.BasisZ));
				}
				xYZ2 = xYZ2.Normalize();
				FamilyInstance familyInstance = null;
				if (hostFaceRef != null)
				{
					try
					{
						familyInstance = document_0.Create.NewFamilyInstance(hostFaceRef, xyz_0, xYZ2, familySymbol_0);
						if (familyInstance != null)
						{
							LogHelper.Log($"RevitBoltFamilyService: Da dat bu-long Place on Face (Reference) tai {xyz_0}");
						}
					}
					catch (Exception ex)
					{
						LogHelper.WjZndVAcK3k("Khong the dat BuLong qua hostFaceRef: " + ex.Message);
					}
				}
				if (familyInstance == null && hostElement != null)
				{
					try
					{
						familyInstance = document_0.Create.NewFamilyInstance(xyz_0, familySymbol_0, xYZ2, hostElement, StructuralType.NonStructural);
						if (familyInstance != null)
						{
							LogHelper.Log($"RevitBoltFamilyService: Da dat bu-long Place on Work Plane (hostElement) tai {xyz_0}");
						}
					}
					catch (Exception ex2)
					{
						LogHelper.WjZndVAcK3k("Khong the dat BuLong qua hostElement: " + ex2.Message);
					}
				}
				if (familyInstance == null && hostFace != null)
				{
					try
					{
						familyInstance = document_0.Create.NewFamilyInstance(hostFace, xyz_0, xYZ2, familySymbol_0);
						if (familyInstance != null)
						{
							LogHelper.Log($"RevitBoltFamilyService: Da dat bu-long Place on Face (Face) tai {xyz_0}");
						}
					}
					catch (Exception ex3)
					{
						LogHelper.WjZndVAcK3k("Khong the dat BuLong qua hostFace: " + ex3.Message);
					}
				}
				if (familyInstance == null)
				{
					try
					{
						Plane plane = Plane.CreateByNormalAndOrigin(xYZ, xyz_0);
						SketchPlane host = SketchPlane.Create(document_0, plane);
						familyInstance = document_0.Create.NewFamilyInstance(xyz_0, familySymbol_0, host, StructuralType.NonStructural);
						if (familyInstance != null)
						{
							LogHelper.Log($"RevitBoltFamilyService: Da dat bu-long Place on SketchPlane tai {xyz_0}");
						}
					}
					catch (Exception ex4)
					{
						LogHelper.WjZndVAcK3k("Khong the dat BuLong qua SketchPlane: " + ex4.Message);
					}
				}
				if (familyInstance == null)
				{
					return ElementId.InvalidElementId;
				}
				if (familyInstance.CanFlipWorkPlane)
				{
					try
					{
						if (!bool_0)
						{
							familyInstance.IsWorkPlaneFlipped = true;
							LogHelper.Log($"RevitBoltFamilyService: Da set IsWorkPlaneFlipped = true cho bu-long {familyInstance.Id}");
						}
					}
					catch (Exception ex5)
					{
						LogHelper.WjZndVAcK3k("Khong the flip WorkPlane bu-long: " + ex5.Message);
					}
				}
				if (familyInstance.CanFlipFacing)
				{
					try
					{
						bool flag = familyInstance.FacingOrientation.DotProduct(xYZ) < 0.0;
						if (bool_0)
						{
							flag = !flag;
						}
						if (flag)
						{
							familyInstance.flipFacing();
							LogHelper.Log($"RevitBoltFamilyService: Da flipFacing bu-long {familyInstance.Id}");
						}
					}
					catch (Exception ex6)
					{
						LogHelper.WjZndVAcK3k("Khong the flipFacing bu-long: " + ex6.Message);
					}
				}
				Parameter parameter = familyInstance.LookupParameter("KC_noi") ?? familyInstance.LookupParameter("KC_Noi") ?? familyInstance.LookupParameter("kc_noi") ?? familyInstance.LookupParameter("Grip") ?? familyInstance.LookupParameter("LienKet");
				if (parameter != null && !parameter.IsReadOnly)
				{
					parameter.Set(double_0 / 304.8);
				}
				return familyInstance.Id;
			}
			catch (Exception ex7)
			{
				LogHelper.dJPnYzDI6v1("Loi khi dat FamilyInstance bu-long: ", ex7);
				return ElementId.InvalidElementId;
			}
		}
		return ElementId.InvalidElementId;
	}

	internal static bool HyJCXfrlUj3dblGiUpYx()
	{
		return KQwetorlHNLffvCEc0Nf == null;
	}
}

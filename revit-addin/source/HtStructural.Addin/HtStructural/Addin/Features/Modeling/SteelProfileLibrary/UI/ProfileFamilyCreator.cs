using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;
using HtStructural.Addin.Features.Modeling.SteelStair.UI;
using HtStructural.Addin.Features.Modeling.Truss.UI;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary.UI;

public class ProfileFamilyCreator
{
	private readonly CustomProfileRepository UCLlVl7mAie = new CustomProfileRepository();

	internal static object k5M0WYQDzvOUHQHvTF8N;

	public ProfileDefinition Create(Application app, ProfileDefinition definition, IList<Curve> customCurves = null)
	{
		if (app != null)
		{
			Validate(definition, customCurves != null);
			if (customCurves != null && customCurves.Count > 0 && (definition.CurveLoops == null || definition.CurveLoops.Count == 0))
			{
				definition.CurveLoops = ProfileCurveLoopHelper.nUAlVzYnmSP(customCurves, out var ilist_);
				customCurves = ilist_;
			}
			EmbeddedFamilyExtractor.J9Gl9oImXOU();
			string text = Path.Combine(EmbeddedFamilyExtractor.TargetTemplateFolder, "Metric Profile.rft");
			if (File.Exists(text))
			{
				definition.RfaPath = UCLlVl7mAie.ctrezk3Fs7F(definition);
				Directory.CreateDirectory(Path.GetDirectoryName(definition.RfaPath));
				Document document = app.NewFamilyDocument(text);
				if (document != null)
				{
					try
					{
						using (Transaction transaction = new Transaction(document, "HT Create Steel Profile"))
						{
							transaction.Start();
							SketchPlane sketchPlane = new FilteredElementCollector(document).OfClass(typeof(SketchPlane)).Cast<SketchPlane>().FirstOrDefault();
							a8Dezz4tdKO(document, definition);
							IList<Curve> list = ((customCurves != null && customCurves.Count > 0) ? customCurves : E7GlVVZETFb(definition));
							View view = document.ActiveView;
							if (view == null || view.IsTemplate)
							{
								view = new FilteredElementCollector(document).OfClass(typeof(View)).Cast<View>().FirstOrDefault((View v) =>
								{
									if (v.IsTemplate)
									{
										return false;
									}
									return v.ViewType == ViewType.FloorPlan || v.ViewType == ViewType.EngineeringPlan || v.ViewType == ViewType.DraftingView;
								});
							}
							List<DetailCurve> list2 = new List<DetailCurve>();
							foreach (Curve item in list)
							{
								if (view == null)
								{
									if (sketchPlane == null)
									{
										if (sketchPlane != null)
										{
											document.FamilyCreate.NewModelCurve(item, sketchPlane);
										}
									}
									else
									{
										document.FamilyCreate.NewSymbolicCurve(item, sketchPlane);
									}
								}
								else
								{
									DetailCurve detailCurve = document.FamilyCreate.NewDetailCurve(view, item);
									if (detailCurve != null)
									{
										list2.Add(detailCurve);
									}
								}
							}
							if (view != null && (customCurves == null || customCurves.Count == 0))
							{
								f79lVLwotIQ(document, view, definition, list2);
							}
							TransactionStatus transactionStatus = transaction.Commit();
							if (transactionStatus != TransactionStatus.Committed)
							{
								throw new InvalidOperationException("Revit khong commit duoc Profile Family. Trang thai: " + transactionStatus);
							}
						}
						document.SaveAs(definition.RfaPath, new SaveAsOptions
						{
							OverwriteExistingFile = true
						});
						definition.IsTrussCompatible = DGClVeCsA0G(definition.Category);
						UCLlVl7mAie.RihezFMhsuE(definition);
						SteelProfileDatabase.Instance.hm4lMEJJqLg(definition.ToSteelProfile(), out var _);
						return definition;
					}
					finally
					{
						document.Close(saveModified: false);
					}
				}
				throw new InvalidOperationException("Khong the mo Family Document tu Metric Profile.rft.");
			}
			throw new FileNotFoundException("Khong tim thay Metric Profile.rft da dong goi.", text);
		}
		throw new ArgumentNullException("app");
	}

	private static void a8Dezz4tdKO(Document document_0, ProfileDefinition profileDefinition_0)
	{
		FamilyManager familyManager = document_0.FamilyManager;
		if (familyManager.CurrentType == null)
		{
			string typeName = (string.IsNullOrWhiteSpace(profileDefinition_0.Name) ? "Default" : profileDefinition_0.Name);
			familyManager.NewType(typeName);
		}
		Add(familyManager, "h", profileDefinition_0.Height);
		Add(familyManager, "b", profileDefinition_0.Width);
		Add(familyManager, "tw", profileDefinition_0.WebThickness);
		Add(familyManager, "tf", profileDefinition_0.FlangeThickness);
	}

	private static void Add(FamilyManager manager, string name, double valueMm)
	{
		if (valueMm > 0.0)
		{
			FamilyParameter familyParameter = manager.get_Parameter(name);
			if (familyParameter == null)
			{
				familyParameter = manager.AddParameter(name, GroupTypeId.Geometry, SpecTypeId.Length, isInstance: false);
			}
			manager.Set(familyParameter, UnitUtils.ConvertToInternalUnits(valueMm, UnitTypeId.Millimeters));
		}
	}

	public static IList<Curve> E7GlVVZETFb(ProfileDefinition profileDefinition_0)
	{
		double num = profileDefinition_0.Height / 304.8;
		double num2 = profileDefinition_0.Width / 304.8;
		double num3 = profileDefinition_0.WebThickness / 304.8;
		double num4 = profileDefinition_0.FlangeThickness / 304.8;
		if (!(profileDefinition_0.Category == "BOX_RECT"))
		{
			if (!(profileDefinition_0.Category == "PIPE_ROUND"))
			{
				if (!(profileDefinition_0.Category == "C_CHANNEL"))
				{
					if (!(profileDefinition_0.Category == "L_ANGLE"))
					{
						return zEqlVUiwnR1(num, num2, num3, num4);
					}
					return LShape(num, num2, num3, num4);
				}
				return nTmlVHfcvkB(num, num2, num3, num4);
			}
			return ppClVskVveE(num2, num3);
		}
		return FeylVnV3lYJ(num, num2, num3);
	}

	private static IList<Curve> FeylVnV3lYJ(double double_0, double double_1, double double_2)
	{
		List<Curve> list = new List<Curve>();
		XYZ xYZ = new XYZ((0.0 - double_1) / 2.0, (0.0 - double_0) / 2.0, 0.0);
		XYZ xYZ2 = new XYZ(double_1 / 2.0, (0.0 - double_0) / 2.0, 0.0);
		XYZ xYZ3 = new XYZ(double_1 / 2.0, double_0 / 2.0, 0.0);
		XYZ xYZ4 = new XYZ((0.0 - double_1) / 2.0, double_0 / 2.0, 0.0);
		list.Add(Line.CreateBound(xYZ, xYZ2));
		list.Add(Line.CreateBound(xYZ2, xYZ3));
		list.Add(Line.CreateBound(xYZ3, xYZ4));
		list.Add(Line.CreateBound(xYZ4, xYZ));
		if (double_2 > 0.0 && double_2 < double_1 / 2.0 && double_2 < double_0 / 2.0)
		{
			double num = double_1 / 2.0 - double_2;
			double num2 = double_0 / 2.0 - double_2;
			XYZ xYZ5 = new XYZ(0.0 - num, 0.0 - num2, 0.0);
			XYZ xYZ6 = new XYZ(num, 0.0 - num2, 0.0);
			XYZ xYZ7 = new XYZ(num, num2, 0.0);
			XYZ xYZ8 = new XYZ(0.0 - num, num2, 0.0);
			list.Add(Line.CreateBound(xYZ5, xYZ6));
			list.Add(Line.CreateBound(xYZ6, xYZ7));
			list.Add(Line.CreateBound(xYZ7, xYZ8));
			list.Add(Line.CreateBound(xYZ8, xYZ5));
		}
		return list;
	}

	private static IList<Curve> ppClVskVveE(double double_0, double double_1)
	{
		List<Curve> list = new List<Curve>();
		double num = double_0 / 2.0;
		if (!(num > 0.0))
		{
			num = 0.1;
		}
		list.Add(Arc.Create(XYZ.Zero, num, 0.0, Math.PI, XYZ.BasisX, XYZ.BasisY));
		list.Add(Arc.Create(XYZ.Zero, num, Math.PI, Math.PI * 2.0, XYZ.BasisX, XYZ.BasisY));
		if (double_1 > 0.0 && double_1 < num)
		{
			double radius = num - double_1;
			list.Add(Arc.Create(XYZ.Zero, radius, 0.0, Math.PI, XYZ.BasisX, XYZ.BasisY));
			list.Add(Arc.Create(XYZ.Zero, radius, Math.PI, Math.PI * 2.0, XYZ.BasisX, XYZ.BasisY));
		}
		return list;
	}

	private static IList<Curve> nTmlVHfcvkB(double double_0, double double_1, double double_2, double double_3)
	{
		if (!(double_3 > 0.0))
		{
			double_3 = double_2;
		}
		double x = (0.0 - double_1) / 2.0;
		double x2 = double_1 / 2.0;
		double x3 = (0.0 - double_1) / 2.0 + double_2;
		double y = (0.0 - double_0) / 2.0;
		double y2 = double_0 / 2.0;
		double y3 = (0.0 - double_0) / 2.0 + double_3;
		double y4 = double_0 / 2.0 - double_3;
		XYZ[] array = new XYZ[8]
		{
			new XYZ(x, y, 0.0),
			new XYZ(x2, y, 0.0),
			new XYZ(x2, y3, 0.0),
			new XYZ(x3, y3, 0.0),
			new XYZ(x3, y4, 0.0),
			new XYZ(x2, y4, 0.0),
			new XYZ(x2, y2, 0.0),
			new XYZ(x, y2, 0.0)
		};
		List<Curve> list = new List<Curve>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(Line.CreateBound(array[i], array[(i + 1) % array.Length]));
		}
		return list;
	}

	private static IList<Curve> LShape(double h, double b, double tw, double tf)
	{
		if (!(tf > 0.0))
		{
			tf = tw;
		}
		double x = (0.0 - b) / 2.0;
		double x2 = b / 2.0;
		double x3 = (0.0 - b) / 2.0 + tw;
		double y = (0.0 - h) / 2.0;
		double y2 = h / 2.0;
		double y3 = (0.0 - h) / 2.0 + tf;
		XYZ[] array = new XYZ[6]
		{
			new XYZ(x, y, 0.0),
			new XYZ(x2, y, 0.0),
			new XYZ(x2, y3, 0.0),
			new XYZ(x3, y3, 0.0),
			new XYZ(x3, y2, 0.0),
			new XYZ(x, y2, 0.0)
		};
		List<Curve> list = new List<Curve>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(Line.CreateBound(array[i], array[(i + 1) % array.Length]));
		}
		return list;
	}

	private static IList<Curve> zEqlVUiwnR1(double double_0, double double_1, double double_2, double double_3)
	{
		double num = double_1 / 2.0;
		double num2 = double_0 / 2.0;
		double num3 = double_2 / 2.0;
		XYZ[] array = new XYZ[12]
		{
			new XYZ(0.0 - num, 0.0 - num2, 0.0),
			new XYZ(num, 0.0 - num2, 0.0),
			new XYZ(num, 0.0 - num2 + double_3, 0.0),
			new XYZ(num3, 0.0 - num2 + double_3, 0.0),
			new XYZ(num3, num2 - double_3, 0.0),
			new XYZ(num, num2 - double_3, 0.0),
			new XYZ(num, num2, 0.0),
			new XYZ(0.0 - num, num2, 0.0),
			new XYZ(0.0 - num, num2 - double_3, 0.0),
			new XYZ(0.0 - num3, num2 - double_3, 0.0),
			new XYZ(0.0 - num3, 0.0 - num2 + double_3, 0.0),
			new XYZ(0.0 - num, 0.0 - num2 + double_3, 0.0)
		};
		List<Curve> list = new List<Curve>();
		for (int i = 0; i < array.Length; i++)
		{
			list.Add(Line.CreateBound(array[i], array[(i + 1) % array.Length]));
		}
		return list;
	}

	private static void f79lVLwotIQ(Document document_0, View view_0, ProfileDefinition profileDefinition_0, List<DetailCurve> list_0)
	{
		if (document_0 == null || view_0 == null || profileDefinition_0 == null || list_0 == null || list_0.Count == 0)
		{
			return;
		}
		FamilyManager familyManager = document_0.FamilyManager;
		FamilyParameter familyParameter_ = familyManager.get_Parameter("h");
		FamilyParameter familyParameter_2 = familyManager.get_Parameter("b");
		FamilyParameter familyParameter = familyManager.get_Parameter("tw");
		FamilyParameter familyParameter2 = familyManager.get_Parameter("tf");
		double num = profileDefinition_0.Height / 304.8;
		double num2 = profileDefinition_0.Width / 304.8;
		double num3 = profileDefinition_0.WebThickness / 304.8;
		double num4 = profileDefinition_0.FlangeThickness / 304.8;
		ReferencePlane referencePlane = null;
		ReferencePlane referencePlane2 = null;
		foreach (ReferencePlane item in new FilteredElementCollector(document_0).OfClass(typeof(ReferencePlane)).Cast<ReferencePlane>())
		{
			XYZ normal = item.Normal;
			if (Math.Abs(normal.Y) <= 0.8)
			{
				if (Math.Abs(normal.X) > 0.8)
				{
					referencePlane2 = item;
				}
			}
			else
			{
				referencePlane = item;
			}
		}
		try
		{
			if ((!(profileDefinition_0.Category == "H_BEAM") && !(profileDefinition_0.Category == "I_BEAM")) || list_0.Count < 12)
			{
				if (!(profileDefinition_0.Category == "C_CHANNEL") || list_0.Count < 8)
				{
					if (!(profileDefinition_0.Category == "BOX_RECT") || list_0.Count < 4)
					{
						if (profileDefinition_0.Category == "L_ANGLE" && list_0.Count >= 6)
						{
							MNclViPeTOf(document_0, view_0, list_0[0], list_0[4], familyParameter_, new XYZ(num2 / 2.0 + 0.1, (0.0 - num) / 2.0, 0.0), new XYZ(num2 / 2.0 + 0.1, num / 2.0, 0.0));
							MNclViPeTOf(document_0, view_0, list_0[5], list_0[1], familyParameter_2, new XYZ((0.0 - num2) / 2.0, num / 2.0 + 0.1, 0.0), new XYZ(num2 / 2.0, num / 2.0 + 0.1, 0.0));
							if (familyParameter2 != null)
							{
								MNclViPeTOf(document_0, view_0, list_0[0], list_0[2], familyParameter2, new XYZ(0.0, (0.0 - num) / 2.0, 0.0), new XYZ(0.0, (0.0 - num) / 2.0 + num4, 0.0));
							}
							if (familyParameter != null)
							{
								MNclViPeTOf(document_0, view_0, list_0[5], list_0[3], familyParameter, new XYZ((0.0 - num2) / 2.0, 0.0, 0.0), new XYZ((0.0 - num2) / 2.0 + num3, 0.0, 0.0));
							}
						}
						return;
					}
					if (referencePlane != null)
					{
						TpilVCs1RGh(document_0, view_0, list_0[0], referencePlane, list_0[2], new XYZ(num2 / 2.0 + 0.2, (0.0 - num) / 2.0, 0.0), new XYZ(num2 / 2.0 + 0.2, num / 2.0, 0.0));
					}
					if (referencePlane2 != null)
					{
						TpilVCs1RGh(document_0, view_0, list_0[3], referencePlane2, list_0[1], new XYZ((0.0 - num2) / 2.0, num / 2.0 + 0.2, 0.0), new XYZ(num2 / 2.0, num / 2.0 + 0.2, 0.0));
					}
					MNclViPeTOf(document_0, view_0, list_0[0], list_0[2], familyParameter_, new XYZ(num2 / 2.0 + 0.1, (0.0 - num) / 2.0, 0.0), new XYZ(num2 / 2.0 + 0.1, num / 2.0, 0.0));
					MNclViPeTOf(document_0, view_0, list_0[3], list_0[1], familyParameter_2, new XYZ((0.0 - num2) / 2.0, num / 2.0 + 0.1, 0.0), new XYZ(num2 / 2.0, num / 2.0 + 0.1, 0.0));
					if (familyParameter != null && list_0.Count >= 8)
					{
						MNclViPeTOf(document_0, view_0, list_0[0], list_0[4], familyParameter, new XYZ(0.0, (0.0 - num) / 2.0, 0.0), new XYZ(0.0, (0.0 - num) / 2.0 + num3, 0.0));
						MNclViPeTOf(document_0, view_0, list_0[2], list_0[6], familyParameter, new XYZ(0.0, num / 2.0 - num3, 0.0), new XYZ(0.0, num / 2.0, 0.0));
						MNclViPeTOf(document_0, view_0, list_0[3], list_0[7], familyParameter, new XYZ((0.0 - num2) / 2.0, 0.0, 0.0), new XYZ((0.0 - num2) / 2.0 + num3, 0.0, 0.0));
						MNclViPeTOf(document_0, view_0, list_0[1], list_0[5], familyParameter, new XYZ(num2 / 2.0 - num3, 0.0, 0.0), new XYZ(num2 / 2.0, 0.0, 0.0));
					}
				}
				else
				{
					if (referencePlane != null)
					{
						TpilVCs1RGh(document_0, view_0, list_0[0], referencePlane, list_0[6], new XYZ(num2 / 2.0 + 0.2, (0.0 - num) / 2.0, 0.0), new XYZ(num2 / 2.0 + 0.2, num / 2.0, 0.0));
					}
					MNclViPeTOf(document_0, view_0, list_0[0], list_0[6], familyParameter_, new XYZ(num2 / 2.0 + 0.1, (0.0 - num) / 2.0, 0.0), new XYZ(num2 / 2.0 + 0.1, num / 2.0, 0.0));
					MNclViPeTOf(document_0, view_0, list_0[7], list_0[1], familyParameter_2, new XYZ((0.0 - num2) / 2.0, num / 2.0 + 0.1, 0.0), new XYZ(num2 / 2.0, num / 2.0 + 0.1, 0.0));
					if (familyParameter != null)
					{
						MNclViPeTOf(document_0, view_0, list_0[7], list_0[3], familyParameter, new XYZ((0.0 - num2) / 2.0, 0.0, 0.0), new XYZ((0.0 - num2) / 2.0 + num3, 0.0, 0.0));
					}
					if (familyParameter2 != null)
					{
						MNclViPeTOf(document_0, view_0, list_0[6], list_0[4], familyParameter2, new XYZ(num2 / 2.0 + 0.05, num / 2.0 - num4, 0.0), new XYZ(num2 / 2.0 + 0.05, num / 2.0, 0.0));
						MNclViPeTOf(document_0, view_0, list_0[0], list_0[2], familyParameter2, new XYZ(num2 / 2.0 + 0.05, (0.0 - num) / 2.0, 0.0), new XYZ(num2 / 2.0 + 0.05, (0.0 - num) / 2.0 + num4, 0.0));
					}
				}
			}
			else
			{
				if (referencePlane != null)
				{
					TpilVCs1RGh(document_0, view_0, list_0[0], referencePlane, list_0[6], new XYZ(num2 / 2.0 + 0.2, (0.0 - num) / 2.0, 0.0), new XYZ(num2 / 2.0 + 0.2, num / 2.0, 0.0));
				}
				if (referencePlane2 != null)
				{
					TpilVCs1RGh(document_0, view_0, list_0[11], referencePlane2, list_0[1], new XYZ((0.0 - num2) / 2.0, num / 2.0 + 0.2, 0.0), new XYZ(num2 / 2.0, num / 2.0 + 0.2, 0.0));
				}
				if (referencePlane2 != null)
				{
					TpilVCs1RGh(document_0, view_0, list_0[9], referencePlane2, list_0[3], new XYZ((0.0 - num3) / 2.0, 0.0, 0.0), new XYZ(num3 / 2.0, 0.0, 0.0));
				}
				MNclViPeTOf(document_0, view_0, list_0[0], list_0[6], familyParameter_, new XYZ(num2 / 2.0 + 0.1, (0.0 - num) / 2.0, 0.0), new XYZ(num2 / 2.0 + 0.1, num / 2.0, 0.0));
				MNclViPeTOf(document_0, view_0, list_0[11], list_0[1], familyParameter_2, new XYZ((0.0 - num2) / 2.0, num / 2.0 + 0.1, 0.0), new XYZ(num2 / 2.0, num / 2.0 + 0.1, 0.0));
				if (familyParameter != null)
				{
					MNclViPeTOf(document_0, view_0, list_0[9], list_0[3], familyParameter, new XYZ((0.0 - num3) / 2.0, 0.0, 0.0), new XYZ(num3 / 2.0, 0.0, 0.0));
				}
				if (familyParameter2 != null)
				{
					MNclViPeTOf(document_0, view_0, list_0[6], list_0[4], familyParameter2, new XYZ(num2 / 2.0 + 0.05, num / 2.0 - num4, 0.0), new XYZ(num2 / 2.0 + 0.05, num / 2.0, 0.0));
					MNclViPeTOf(document_0, view_0, list_0[6], list_0[8], familyParameter2, new XYZ((0.0 - num2) / 2.0 - 0.05, num / 2.0 - num4, 0.0), new XYZ((0.0 - num2) / 2.0 - 0.05, num / 2.0, 0.0));
					MNclViPeTOf(document_0, view_0, list_0[0], list_0[2], familyParameter2, new XYZ(num2 / 2.0 + 0.05, (0.0 - num) / 2.0, 0.0), new XYZ(num2 / 2.0 + 0.05, (0.0 - num) / 2.0 + num4, 0.0));
					MNclViPeTOf(document_0, view_0, list_0[0], list_0[10], familyParameter2, new XYZ((0.0 - num2) / 2.0 - 0.05, (0.0 - num) / 2.0, 0.0), new XYZ((0.0 - num2) / 2.0 - 0.05, (0.0 - num) / 2.0 + num4, 0.0));
				}
			}
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException("Khong the gan day du Dimension/FamilyLabel cho Profile " + profileDefinition_0.Category + ".", innerException);
		}
	}

	private static void TpilVCs1RGh(Document document_0, View view_0, CurveElement curveElement_0, ReferencePlane referencePlane_0, CurveElement curveElement_1, XYZ xyz_0, XYZ xyz_1)
	{
		if (document_0 == null || view_0 == null || curveElement_0 == null || referencePlane_0 == null || curveElement_1 == null)
		{
			return;
		}
		try
		{
			ReferenceArray referenceArray = new ReferenceArray();
			referenceArray.Append(curveElement_0.GeometryCurve.Reference);
			referenceArray.Append(referencePlane_0.GetReference());
			referenceArray.Append(curveElement_1.GeometryCurve.Reference);
			Line line = Line.CreateBound(xyz_0, xyz_1);
			Dimension dimension = document_0.FamilyCreate.NewDimension(view_0, line, referenceArray);
			if (dimension != null)
			{
				dimension.AreSegmentsEqual = true;
			}
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException("Khong tao duoc rang buoc doi xung EQ cho Profile.", innerException);
		}
	}

	private static void MNclViPeTOf(Document document_0, View view_0, CurveElement curveElement_0, CurveElement curveElement_1, FamilyParameter familyParameter_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (document_0 == null || view_0 == null || curveElement_0 == null || curveElement_1 == null || familyParameter_0 == null)
		{
			return;
		}
		try
		{
			ReferenceArray referenceArray = new ReferenceArray();
			referenceArray.Append(curveElement_0.GeometryCurve.Reference);
			referenceArray.Append(curveElement_1.GeometryCurve.Reference);
			Line line = Line.CreateBound(xyz_0, xyz_1);
			Dimension dimension = document_0.FamilyCreate.NewDimension(view_0, line, referenceArray);
			if (dimension == null)
			{
				throw new InvalidOperationException("Revit khong tao duoc Dimension cho " + familyParameter_0.Definition.Name + ".");
			}
			dimension.FamilyLabel = familyParameter_0;
			if (dimension.FamilyLabel == null)
			{
				throw new InvalidOperationException("Dimension khong nhan FamilyLabel " + familyParameter_0.Definition.Name + ".");
			}
		}
		catch (Exception innerException)
		{
			throw new InvalidOperationException("Khong gan duoc FamilyLabel cho Dimension Profile.", innerException);
		}
	}

	public static bool DGClVeCsA0G(string string_0)
	{
		switch (string_0)
		{
		case "H_BEAM":
		case "I_BEAM":
		case "BOX_RECT":
		case "PIPE_ROUND":
		case "C_CHANNEL":
			return true;
		default:
			return string_0 == "L_ANGLE";
		}
	}

	private static void Validate(ProfileDefinition d, bool isCustom)
	{
		if (d == null || string.IsNullOrWhiteSpace(d.Name))
		{
			throw new ArgumentException("Nhap ten profile.");
		}
		if (!isCustom)
		{
			if (d.Height <= 0.0 || d.Width <= 0.0)
			{
				throw new ArgumentException("Chieu cao va chieu rong phai lon hon 0.");
			}
			if (d.Category != "PIPE_ROUND" && (d.WebThickness <= 0.0 || d.FlangeThickness <= 0.0))
			{
				throw new ArgumentException("Nhap chieu day hop le.");
			}
		}
	}

	internal static bool zDo1s1QbVBLanYYj0Y5o()
	{
		return k5M0WYQDzvOUHQHvTF8N == null;
	}
}

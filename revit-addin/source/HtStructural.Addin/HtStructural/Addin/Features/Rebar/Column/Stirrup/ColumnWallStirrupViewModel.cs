using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Models;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Rebar.Column.Stirrup;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class ColumnWallStirrupViewModel : ObservableObject
{
	private readonly Document Qm5H1kGogVE;

	private readonly List<Rebar> P2ZH1AyymQX;

	private readonly Element mfSH1F5UJCg;

	private readonly List<ColumnWallStirrupSpan> i1iH1YmT0SJ;

	private readonly string GK9H1dEE0By;

	[CompilerGenerated]
	private readonly ICommand VKQH1p4Z07J;

	[CompilerGenerated]
	private readonly ICommand TB4H1tTetas;

	[CompilerGenerated]
	private bool ua1H1z3PD3C;

	[CompilerGenerated]
	private List<string> Ng3H7V6m0sS;

	private string xWDH7nf3qQV;

	private double qM7H7s6uu9t = 4.0;

	private double CCGH7HseNi4 = 50.0;

	private double nYeH7UnoTD4 = 50.0;

	private bool u1DH7L254Z5;

	private static object gBKl2PwNQ3WHVUDdFYIn;

	public List<ColumnWallStirrupSpan> Spans => i1iH1YmT0SJ;

	public ICommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return VKQH1p4Z07J;
		}
	}

	public ICommand RePickCommand
	{
		[CompilerGenerated]
		get
		{
			return TB4H1tTetas;
		}
	}

	public bool ShouldRePick
	{
		[CompilerGenerated]
		get
		{
			return ua1H1z3PD3C;
		}
		[CompilerGenerated]
		private set
		{
			ua1H1z3PD3C = value;
		}
	}

	public List<string> StirrupGroups
	{
		[CompilerGenerated]
		get
		{
			return Ng3H7V6m0sS;
		}
		[CompilerGenerated]
		private set
		{
			Ng3H7V6m0sS = value;
		}
	}

	public string ActiveConfigGroup
	{
		get
		{
			return xWDH7nf3qQV;
		}
		set
		{
			xWDH7nf3qQV = value;
			OnPropertyChanged("ActiveConfigGroup");
			foreach (ColumnWallStirrupSpan item in i1iH1YmT0SJ)
			{
				item.XhQn0QjDTHh(value);
			}
		}
	}

	public double ZoneDivisor
	{
		get
		{
			return qM7H7s6uu9t;
		}
		set
		{
			qM7H7s6uu9t = value;
			OnPropertyChanged("ZoneDivisor");
			foreach (ColumnWallStirrupSpan span in Spans)
			{
				span.ZoneDivisor = value;
			}
		}
	}

	public double SupportRounding
	{
		get
		{
			return CCGH7HseNi4;
		}
		set
		{
			CCGH7HseNi4 = value;
			OnPropertyChanged("SupportRounding");
			foreach (ColumnWallStirrupSpan span in Spans)
			{
				span.SupportRounding = value;
			}
		}
	}

	public double EndOffset
	{
		get
		{
			return nYeH7UnoTD4;
		}
		set
		{
			nYeH7UnoTD4 = value;
			OnPropertyChanged("EndOffset");
			foreach (ColumnWallStirrupSpan span in Spans)
			{
				span.EndOffset = value;
			}
		}
	}

	public ColumnWallStirrupViewModel(Document document_1, List<Rebar> list_3, Element element_1, List<ColumnWallStirrupSpan> list_4, string string_2)
	{
		Qm5H1kGogVE = document_1;
		P2ZH1AyymQX = list_3;
		mfSH1F5UJCg = element_1;
		i1iH1YmT0SJ = list_4;
		GK9H1dEE0By = string_2;
		StirrupGroups = new List<string> { "All" };
		List<string> collection = (from n in (from rebar_0 in P2ZH1AyymQX
				select Qm5H1kGogVE.GetElement(rebar_0.GetShapeId()) as RebarShape into s
				where s != null
				select s.Name).Distinct()
			orderby n
			select n).ToList();
		StirrupGroups.AddRange(collection);
		xWDH7nf3qQV = "All";
		bool flag = i1iH1YmT0SJ.Any((ColumnWallStirrupSpan s) => s.ValidGroups.Count > 1 || (s.ValidGroups.ContainsKey("All") && s.ValidGroups["All"].IsUniformMode));
		foreach (ColumnWallStirrupSpan item in i1iH1YmT0SJ)
		{
			item.PropertyChanged += PFeH117pREJ;
			if (flag)
			{
				qM7H7s6uu9t = item.ZoneDivisor;
				CCGH7HseNi4 = item.SupportRounding;
				nYeH7UnoTD4 = item.EndOffset;
			}
			else
			{
				item.ZoneDivisor = ZoneDivisor;
				item.SupportRounding = SupportRounding;
				item.EndOffset = EndOffset;
			}
			item.XhQn0QjDTHh(xWDH7nf3qQV);
		}
		if (!flag)
		{
			ColumnWallStirrupSettings columnWallStirrupSettings = ColumnWallStirrupSettings.Get(GK9H1dEE0By);
			if (columnWallStirrupSettings != null)
			{
				ZoneDivisor = columnWallStirrupSettings.ZoneDivisor;
				SupportRounding = columnWallStirrupSettings.SupportRounding;
				nYeH7UnoTD4 = columnWallStirrupSettings.ZoneDivisor * 20.0;
				foreach (ColumnWallStirrupSpan item2 in i1iH1YmT0SJ)
				{
					item2.XhQn0QjDTHh("All");
					item2.IsUniformMode = columnWallStirrupSettings.IsUniformMode;
					item2.SpacingSupport = columnWallStirrupSettings.SpacingSupport;
					item2.SpacingCenter = columnWallStirrupSettings.SpacingCenter;
					item2.SpacingUniform = columnWallStirrupSettings.SpacingUniform;
					if (columnWallStirrupSettings.GroupSettings == null)
					{
						continue;
					}
					foreach (KeyValuePair<string, ColumnWallSpacingData> groupSetting in columnWallStirrupSettings.GroupSettings)
					{
						if (StirrupGroups.Contains(groupSetting.Key))
						{
							item2.ValidGroups[groupSetting.Key] = groupSetting.Value;
						}
					}
				}
			}
		}
		else
		{
			OnPropertyChanged("ZoneDivisor");
			OnPropertyChanged("SupportRounding");
			OnPropertyChanged("EndOffset");
		}
		VKQH1p4Z07J = new BeamRelayCommand((object object_2) =>
		{
			vsTH1qpNVb8();
		});
		TB4H1tTetas = new BeamRelayCommand((object object_2) =>
		{
			JCFH17O0uym();
		});
	}

	private void PFeH117pREJ(object sender, PropertyChangedEventArgs e)
	{
		if (u1DH7L254Z5)
		{
			return;
		}
		ColumnWallStirrupSpan bAdZhHYoVxo = sender as ColumnWallStirrupSpan;
		if (bAdZhHYoVxo == null || !bAdZhHYoVxo.IsSelected || (!(e.PropertyName == "SpacingSupport") && !(e.PropertyName == "SpacingCenter") && !(e.PropertyName == "SpacingUniform") && !(e.PropertyName == "IsZoneMode")))
		{
			return;
		}
		u1DH7L254Z5 = true;
		try
		{
			foreach (ColumnWallStirrupSpan item in i1iH1YmT0SJ.Where((ColumnWallStirrupSpan x) => x.IsSelected && x != bAdZhHYoVxo))
			{
				item.IsUniformMode = bAdZhHYoVxo.IsUniformMode;
				item.SpacingSupport = bAdZhHYoVxo.SpacingSupport;
				item.SpacingCenter = bAdZhHYoVxo.SpacingCenter;
				item.SpacingUniform = bAdZhHYoVxo.SpacingUniform;
			}
		}
		finally
		{
			u1DH7L254Z5 = false;
		}
	}

	private void JCFH17O0uym()
	{
		ShouldRePick = true;
		BySH1OFLRWr();
	}

	private void BySH1OFLRWr()
	{
		foreach (Window window in Application.Current.Windows)
		{
			if (window.DataContext == this)
			{
				window.Close();
				break;
			}
		}
	}

	private void vsTH1qpNVb8()
	{
		if (i1iH1YmT0SJ.Count > 0)
		{
			ColumnWallStirrupSpan columnWallStirrupSpan = i1iH1YmT0SJ[0];
			ColumnWallStirrupSettings columnWallStirrupSettings = new ColumnWallStirrupSettings
			{
				ZoneDivisor = ZoneDivisor,
				SupportRounding = SupportRounding,
				IsUniformMode = columnWallStirrupSpan.IsUniformMode,
				SpacingSupport = columnWallStirrupSpan.SpacingSupport,
				SpacingCenter = columnWallStirrupSpan.SpacingCenter,
				SpacingUniform = columnWallStirrupSpan.SpacingUniform,
				GroupSettings = new Dictionary<string, ColumnWallSpacingData>()
			};
			foreach (KeyValuePair<string, ColumnWallSpacingData> validGroup in columnWallStirrupSpan.ValidGroups)
			{
				columnWallStirrupSettings.GroupSettings[validGroup.Key] = validGroup.Value;
			}
			ColumnWallStirrupSettings.Save(GK9H1dEE0By, columnWallStirrupSettings);
		}
		using (Transaction transaction = new Transaction(Qm5H1kGogVE, "Save Column Data"))
		{
			transaction.Start();
			ColumnWallStirrupStorage.WjNsLgrScPe(mfSH1F5UJCg, i1iH1YmT0SJ);
			transaction.Commit();
		}
		using Transaction transaction2 = new Transaction(Qm5H1kGogVE, "Tạo đai Cột/Vách");
		transaction2.Start();
		try
		{
			foreach (Rebar item in P2ZH1AyymQX)
			{
				string key = ((Qm5H1kGogVE.GetElement(item.GetShapeId()) is RebarShape rebarShape) ? rebarShape.Name : "Unknown");
				XYZ xYZ = XYZ.Zero;
				IList<Curve> list = item.GetShapeDrivenAccessor().ComputeDrivingCurves();
				if (list.Count > 0)
				{
					xYZ = list[0].GetEndPoint(0);
				}
				_ = xYZ.Z;
				foreach (ColumnWallStirrupSpan span in Spans)
				{
					ColumnWallSpacingData columnWallSpacingData = null;
					if (span.ValidGroups.ContainsKey(key))
					{
						columnWallSpacingData = span.ValidGroups[key];
					}
					else
					{
						columnWallSpacingData = ((!span.ValidGroups.ContainsKey("All")) ? new ColumnWallSpacingData
						{
							IsUniformMode = false,
							SpacingSupport = 100.0,
							SpacingCenter = 200.0
						} : span.ValidGroups["All"]);
					}
					XYZ startPoint = span.StartPoint;
					XYZ endPoint = span.EndPoint;
					XYZ xYZ2 = (endPoint - startPoint).Normalize();
					double num = startPoint.DistanceTo(endPoint);
					double num2 = EndOffset.UkxndTOb2wG();
					if (!(num2 * 2.0 >= num))
					{
						XYZ xYZ3 = startPoint + xYZ2 * num2;
						XYZ xYZ4 = endPoint - xYZ2 * num2;
						double num3 = xYZ3.DistanceTo(xYZ4);
						double num4 = SupportRounding.UkxndTOb2wG();
						double num5 = num3 / qM7H7s6uu9t;
						double num6 = ((num4 <= 0.001) ? num5 : (Math.Round(num5 / num4) * num4));
						double num7 = num3 - 2.0 * num6;
						XYZ xYZ5 = xYZ3 + xYZ2 * num6;
						XYZ xYZ6 = xYZ5 + xYZ2 * num7;
						if (columnWallSpacingData.IsUniformMode)
						{
							J7BH1gVlQrt(xYZ3, xYZ4, columnWallSpacingData.SpacingUniform, item, xYZ2, bool_2: true, bool_3: true, "DaiChinh_Goi");
							continue;
						}
						J7BH1gVlQrt(xYZ3, xYZ5, columnWallSpacingData.SpacingSupport, item, xYZ2, bool_2: true, bool_3: true, "DaiChinh_Goi");
						J7BH1gVlQrt(xYZ5, xYZ6, columnWallSpacingData.SpacingCenter, item, xYZ2, bool_2: false, bool_3: false, "DaiChinh_Nhip");
						J7BH1gVlQrt(xYZ6, xYZ4, columnWallSpacingData.SpacingSupport, item, xYZ2, bool_2: true, bool_3: true, "DaiChinh_Goi");
					}
				}
			}
			if (P2ZH1AyymQX.Count > 0)
			{
				List<ElementId> elementIds = P2ZH1AyymQX.Select((Rebar r) => r.Id).ToList();
				Qm5H1kGogVE.Delete(elementIds);
			}
			transaction2.Commit();
			BySH1OFLRWr();
		}
		catch (Exception ex)
		{
			if (transaction2.GetStatus() == TransactionStatus.Started)
			{
				transaction2.RollBack();
			}
			TaskDialog.Show("Error", ex.Message);
		}
	}

	private void J7BH1gVlQrt(XYZ xyz_0, XYZ xyz_1, double double_3, Rebar rebar_0, XYZ xyz_2, bool bool_2 = true, bool bool_3 = true, string string_2 = null)
	{
		if (!(double_3 >= 1.0))
		{
			return;
		}
		double num = xyz_0.DistanceTo(xyz_1);
		double num2 = double_3.UkxndTOb2wG();
		if (!(num2 >= 0.001) || !(num >= 0.001))
		{
			return;
		}
		XYZ xyz_3 = (xyz_0 + xyz_1) * 0.5;
		Element element = zLJH1a06xHT(xyz_3);
		if (element == null)
		{
			element = mfSH1F5UJCg;
		}
		XYZ xYZ = XYZ.Zero;
		IList<Curve> list = rebar_0.GetShapeDrivenAccessor().ComputeDrivingCurves();
		if (list.Count > 0)
		{
			xYZ = list[0].GetEndPoint(0);
		}
		XYZ translation = xyz_0 - xYZ;
		if (Math.Abs(xyz_2.Z) > 0.99)
		{
			translation = new XYZ(0.0, 0.0, xyz_0.Z - xYZ.Z);
		}
		ICollection<ElementId> collection = ElementTransformUtils.CopyElement(Qm5H1kGogVE, rebar_0.Id, translation);
		if (collection.Count == 0)
		{
			return;
		}
		ElementId id = collection.First();
		if (!(Qm5H1kGogVE.GetElement(id) is Rebar rebar))
		{
			return;
		}
		try
		{
			rebar.SetHostId(Qm5H1kGogVE, element.Id);
		}
		catch
		{
		}
		RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
		bool barsOnNormalSide = shapeDrivenAccessor.Normal.DotProduct(xyz_2) >= 0.0;
		shapeDrivenAccessor.SetLayoutAsMaximumSpacing(num2, num, barsOnNormalSide, bool_2, bool_3);
		try
		{
			rebar.IncludeFirstBar = bool_2;
		}
		catch
		{
		}
		try
		{
			rebar.IncludeLastBar = bool_3;
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(string_2))
		{
			return;
		}
		try
		{
			Parameter parameter = ((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
			if (parameter != null && !parameter.IsReadOnly)
			{
				parameter.Set(string_2);
			}
		}
		catch
		{
		}
	}

	private Element zLJH1a06xHT(XYZ xyz_0)
	{
		if (RJCH1KNlCRR(mfSH1F5UJCg, xyz_0))
		{
			return mfSH1F5UJCg;
		}
		FilteredElementCollector filteredElementCollector = new FilteredElementCollector(Qm5H1kGogVE);
		ElementCategoryFilter filter = new ElementCategoryFilter(BuiltInCategory.OST_StructuralColumns);
		ElementCategoryFilter filter2 = new ElementCategoryFilter(BuiltInCategory.OST_Walls);
		LogicalOrFilter filter3 = new LogicalOrFilter(filter, filter2);
		double num = 0.5;
		XYZ minimumPoint = xyz_0 - new XYZ(num, num, num);
		XYZ maximumPoint = xyz_0 + new XYZ(num, num, num);
		BoundingBoxIntersectsFilter filter4 = new BoundingBoxIntersectsFilter(new Outline(minimumPoint, maximumPoint));
		foreach (Element item in filteredElementCollector.WherePasses(filter3).WherePasses(filter4).ToElements())
		{
			if (RJCH1KNlCRR(item, xyz_0))
			{
				return item;
			}
		}
		return null;
	}

	private bool RJCH1KNlCRR(Element element_1, XYZ xyz_0)
	{
		BoundingBoxXYZ boundingBoxXYZ = element_1.get_BoundingBox((View)null);
		if (boundingBoxXYZ == null)
		{
			return false;
		}
		if (xyz_0.Z < boundingBoxXYZ.Min.Z - 0.1 || xyz_0.Z > boundingBoxXYZ.Max.Z + 0.1)
		{
			return false;
		}
		Options options = new Options
		{
			DetailLevel = ViewDetailLevel.Fine
		};
		GeometryElement geometryElement = element_1.get_Geometry(options);
		if (!(geometryElement == null))
		{
			foreach (GeometryObject item in geometryElement)
			{
				if (item is Solid { Volume: >0.0 } && xyz_0.X >= boundingBoxXYZ.Min.X && xyz_0.X <= boundingBoxXYZ.Max.X && xyz_0.Y >= boundingBoxXYZ.Min.Y && !(xyz_0.Y > boundingBoxXYZ.Max.Y))
				{
					return true;
				}
			}
			return false;
		}
		return false;
	}

	[CompilerGenerated]
	private RebarShape nnUH1E52Jwc(Rebar rebar_0)
	{
		return Qm5H1kGogVE.GetElement(rebar_0.GetShapeId()) as RebarShape;
	}

	[CompilerGenerated]
	private void ByUH14u4Ge2(object object_2)
	{
		vsTH1qpNVb8();
	}

	[CompilerGenerated]
	private void QvcH1oa1m7p(object object_2)
	{
		JCFH17O0uym();
	}

	internal static bool WOFub4wN64hQyU6R9V1Y()
	{
		return gBKl2PwNQ3WHVUDdFYIn == null;
	}
}

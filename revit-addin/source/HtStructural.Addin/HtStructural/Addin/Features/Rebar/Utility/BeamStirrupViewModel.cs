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
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Rebar.Utility;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class BeamStirrupViewModel : ObservableObject
{
	private readonly Document jJXHwkZZ6th;

	private readonly List<Rebar> UeSHwAPQrlf;

	private readonly object EOyHwFTRe86;

	private readonly List<BeamStirrupSpan> lpnHwYbJj9R;

	private readonly string hZGHwdNIvRt;

	private Dictionary<string, RebarBarType> V2qHwp6W1ty;

	private Dictionary<string, RebarShape> fNrHwt7mJyx;

	[CompilerGenerated]
	private readonly ICommand RhZHwzn9vFB;

	[CompilerGenerated]
	private readonly ICommand ph6HQVfwvCb;

	[CompilerGenerated]
	private bool a3kHQnVDPMD;

	[CompilerGenerated]
	private List<string> KV5HQsZMRdh = new List<string>();

	private string HquHQHktJZ4;

	private double YENHQU1Mjnu = 4.0;

	private double bHqHQLi2ayq = 50.0;

	private double b7uHQCXXSke = 50.0;

	private bool mUMHQiM14Jo;

	private static object rxIbBtwjFuCfdolvSxBP;

	public List<BeamStirrupSpan> Spans => lpnHwYbJj9R;

	public ICommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return RhZHwzn9vFB;
		}
	}

	public ICommand RePickCommand
	{
		[CompilerGenerated]
		get
		{
			return ph6HQVfwvCb;
		}
	}

	public bool ShouldRePick
	{
		[CompilerGenerated]
		get
		{
			return a3kHQnVDPMD;
		}
		[CompilerGenerated]
		private set
		{
			a3kHQnVDPMD = value;
		}
	}

	public List<string> StirrupGroups
	{
		[CompilerGenerated]
		get
		{
			return KV5HQsZMRdh;
		}
		[CompilerGenerated]
		set
		{
			KV5HQsZMRdh = value;
		}
	}

	public string ActiveConfigGroup
	{
		get
		{
			return HquHQHktJZ4;
		}
		set
		{
			HquHQHktJZ4 = value;
			OnPropertyChanged("ActiveConfigGroup");
			if (lpnHwYbJj9R == null)
			{
				return;
			}
			foreach (BeamStirrupSpan item in lpnHwYbJj9R)
			{
				item.I7FnBFKSf6E(HquHQHktJZ4);
			}
		}
	}

	public double ZoneDivisor
	{
		get
		{
			return YENHQU1Mjnu;
		}
		set
		{
			YENHQU1Mjnu = value;
			OnPropertyChanged("ZoneDivisor");
			if (Spans == null)
			{
				return;
			}
			foreach (BeamStirrupSpan span in Spans)
			{
				span.ZoneDivisor = value;
			}
		}
	}

	public double SupportRounding
	{
		get
		{
			return bHqHQLi2ayq;
		}
		set
		{
			bHqHQLi2ayq = value;
			OnPropertyChanged("SupportRounding");
			if (Spans == null)
			{
				return;
			}
			foreach (BeamStirrupSpan span in Spans)
			{
				span.SupportRounding = value;
			}
		}
	}

	public double EndOffset
	{
		get
		{
			return b7uHQCXXSke;
		}
		set
		{
			b7uHQCXXSke = value;
			OnPropertyChanged("EndOffset");
			if (Spans == null)
			{
				return;
			}
			foreach (BeamStirrupSpan span in Spans)
			{
				span.EndOffset = value;
			}
		}
	}

	public BeamStirrupViewModel(Document document_1, List<Rebar> list_3, FamilyInstance familyInstance_0, List<BeamStirrupSpan> list_4, string string_2)
	{
		jJXHwkZZ6th = document_1;
		UeSHwAPQrlf = list_3;
		EOyHwFTRe86 = familyInstance_0;
		lpnHwYbJj9R = list_4;
		hZGHwdNIvRt = string_2;
		List<RebarBarType> source = (from RebarBarType x in new FilteredElementCollector(jJXHwkZZ6th).OfClass(typeof(RebarBarType))
			orderby x.Name
			select x).ToList();
		List<RebarShape> source2 = (from RebarShape x in new FilteredElementCollector(jJXHwkZZ6th).OfClass(typeof(RebarShape))
			orderby x.Name
			select x).ToList();
		List<string> availableBarTypes = source.Select((RebarBarType x) => x.Name).ToList();
		List<string> availableShapes = source2.Select((RebarShape x) => x.Name).ToList();
		V2qHwp6W1ty = source.ToDictionary((RebarBarType x) => x.Name, (RebarBarType x) => x);
		fNrHwt7mJyx = source2.ToDictionary((RebarShape x) => x.Name, (RebarShape x) => x);
		StirrupGroups.Add("All");
		foreach (string item in (from n in (from rebar_0 in UeSHwAPQrlf
				select jJXHwkZZ6th.GetElement(rebar_0.GetShapeId())?.Name into n
				where !string.IsNullOrEmpty(n)
				select n).Distinct()
			orderby n
			select n).ToList())
		{
			StirrupGroups.Add(item);
		}
		HquHQHktJZ4 = "All";
		string selectedBarType = "";
		string selectedShape = "";
		if (UeSHwAPQrlf.Count > 0 && UeSHwAPQrlf[0] != null)
		{
			if (jJXHwkZZ6th.GetElement(UeSHwAPQrlf[0].GetTypeId()) is RebarBarType rebarBarType)
			{
				selectedBarType = rebarBarType.Name;
			}
			if (jJXHwkZZ6th.GetElement(UeSHwAPQrlf[0].GetShapeId()) is RebarShape rebarShape)
			{
				selectedShape = rebarShape.Name;
			}
		}
		bool flag;
		if (flag = lpnHwYbJj9R.Count > 0 && !string.IsNullOrEmpty(lpnHwYbJj9R[0].SelectedBarType))
		{
			YENHQU1Mjnu = lpnHwYbJj9R[0].ZoneDivisor;
			bHqHQLi2ayq = lpnHwYbJj9R[0].SupportRounding;
			OnPropertyChanged("ZoneDivisor");
			OnPropertyChanged("SupportRounding");
		}
		foreach (BeamStirrupSpan item2 in lpnHwYbJj9R)
		{
			item2.PropertyChanged += RXRHw1F00lh;
			item2.BeamName = hZGHwdNIvRt;
			item2.AvailableBarTypes = availableBarTypes;
			item2.AvailableShapes = availableShapes;
			item2.ValidGroups.ContainsKey("All");
			if (flag)
			{
				if (string.IsNullOrEmpty(item2.SelectedBarType))
				{
					item2.SelectedBarType = selectedBarType;
				}
				if (string.IsNullOrEmpty(item2.SelectedShape))
				{
					item2.SelectedShape = selectedShape;
				}
			}
			else
			{
				item2.ZoneDivisor = ZoneDivisor;
				item2.SupportRounding = SupportRounding;
				item2.SelectedBarType = selectedBarType;
				item2.SelectedShape = selectedShape;
			}
			item2.I7FnBFKSf6E(HquHQHktJZ4);
		}
		if (!flag)
		{
			BeamStirrupSetting beamStirrupSetting = BeamStirrupDataStorage.Get(hZGHwdNIvRt);
			if (beamStirrupSetting != null)
			{
				foreach (BeamStirrupSpan item3 in lpnHwYbJj9R)
				{
					item3.IsUniformMode = beamStirrupSetting.IsUniformMode;
					item3.SpacingSupport = beamStirrupSetting.SpacingSupport;
					item3.SpacingCenter = beamStirrupSetting.SpacingCenter;
					item3.SpacingUniform = beamStirrupSetting.SpacingUniform;
				}
			}
		}
		RhZHwzn9vFB = new BeamRelayCommand((object object_3) =>
		{
			uKMHwqktoGT();
		});
		ph6HQVfwvCb = new BeamRelayCommand((object object_3) =>
		{
			EArHw78TI56();
		});
	}

	private void RXRHw1F00lh(object sender, PropertyChangedEventArgs e)
	{
		if (mUMHQiM14Jo)
		{
			return;
		}
		BeamStirrupSpan FlSZmTRpLLy = sender as BeamStirrupSpan;
		if (FlSZmTRpLLy == null || !FlSZmTRpLLy.IsSelected || (!(e.PropertyName == "SelectedBarType") && !(e.PropertyName == "SelectedShape") && !(e.PropertyName == "DistributionMode") && !(e.PropertyName == "IsZoneMode") && !(e.PropertyName == "SpacingSupport") && !(e.PropertyName == "SpacingCenter") && !(e.PropertyName == "SpacingUniform")))
		{
			return;
		}
		mUMHQiM14Jo = true;
		try
		{
			foreach (BeamStirrupSpan item in lpnHwYbJj9R.Where((BeamStirrupSpan x) => x.IsSelected && x != FlSZmTRpLLy))
			{
				switch (e.PropertyName)
				{
				case "DistributionMode":
					item.DistributionMode = FlSZmTRpLLy.DistributionMode;
					break;
				case "SelectedShape":
					item.SelectedShape = FlSZmTRpLLy.SelectedShape;
					break;
				case "SpacingUniform":
					item.SpacingUniform = FlSZmTRpLLy.SpacingUniform;
					break;
				case "SpacingCenter":
					item.SpacingCenter = FlSZmTRpLLy.SpacingCenter;
					break;
				case "SpacingSupport":
					item.SpacingSupport = FlSZmTRpLLy.SpacingSupport;
					break;
				case "SelectedBarType":
					item.SelectedBarType = FlSZmTRpLLy.SelectedBarType;
					break;
				case "IsZoneMode":
					item.IsZoneMode = FlSZmTRpLLy.IsZoneMode;
					break;
				}
			}
		}
		finally
		{
			mUMHQiM14Jo = false;
		}
	}

	private void EArHw78TI56()
	{
		ShouldRePick = true;
		JqhHwOXIIir();
	}

	private void JqhHwOXIIir()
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

	private void uKMHwqktoGT()
	{
		if (lpnHwYbJj9R.Count > 0)
		{
			BeamStirrupSpan beamStirrupSpan = lpnHwYbJj9R[0];
			BeamStirrupSetting setting = new BeamStirrupSetting
			{
				IsUniformMode = beamStirrupSpan.IsUniformMode,
				SpacingSupport = beamStirrupSpan.SpacingSupport,
				SpacingCenter = beamStirrupSpan.SpacingCenter,
				SpacingUniform = beamStirrupSpan.SpacingUniform
			};
			BeamStirrupDataStorage.Save(hZGHwdNIvRt, setting);
		}
		using (Transaction transaction = new Transaction(jJXHwkZZ6th, "Save Beam Data"))
		{
			transaction.Start();
			BeamStirrupSchemaStorage.gNFsLidoO5D((Element)EOyHwFTRe86, lpnHwYbJj9R);
			transaction.Commit();
		}
		using Transaction transaction2 = new Transaction(jJXHwkZZ6th, "Tạo thép đai dầm");
		transaction2.Start();
		try
		{
			Line line = (((Element)EOyHwFTRe86).Location as LocationCurve).Curve as Line;
			XYZ direction = line.Direction;
			(from rebar_0 in UeSHwAPQrlf
				group rebar_0 by (jJXHwkZZ6th.GetElement(rebar_0.GetShapeId()) is RebarShape rebarShape2) ? rebarShape2.Name : "Unknown").ToDictionary((IGrouping<string, Rebar> g) => g.Key, (IGrouping<string, Rebar> g) => g.ToList());
			foreach (Rebar item in UeSHwAPQrlf)
			{
				RebarBarType rebarBarType = jJXHwkZZ6th.GetElement(item.GetTypeId()) as RebarBarType;
				RebarShape rebarShape = jJXHwkZZ6th.GetElement(item.GetShapeId()) as RebarShape;
				object obj;
				if (rebarShape == null)
				{
					obj = null;
				}
				else
				{
					obj = rebarShape.Name;
					if (obj != null)
					{
						goto IL_0130;
					}
				}
				obj = "";
				goto IL_0130;
				IL_0130:
				string key = (string)obj;
				RebarHookType rebarHookType_ = null;
				RebarHookType rebarHookType_2 = null;
				if (item.GetHookTypeId(0) != ElementId.InvalidElementId)
				{
					rebarHookType_ = jJXHwkZZ6th.GetElement(item.GetHookTypeId(0)) as RebarHookType;
				}
				if (item.GetHookTypeId(1) != ElementId.InvalidElementId)
				{
					rebarHookType_2 = jJXHwkZZ6th.GetElement(item.GetHookTypeId(1)) as RebarHookType;
				}
				XYZ xYZ = XYZ.Zero;
				IList<Curve> list = item.GetShapeDrivenAccessor().ComputeDrivingCurves();
				if (list.Count > 0)
				{
					xYZ = list[0].GetEndPoint(0);
				}
				XYZ xyz_ = hDvHwaoCBiA(xYZ, line.Origin, direction);
				foreach (BeamStirrupSpan span in Spans)
				{
					StirrupSpacingGroup stirrupSpacingGroup2 = null;
					if (!span.ValidGroups.ContainsKey(key))
					{
						if (span.ValidGroups.ContainsKey("All"))
						{
							stirrupSpacingGroup2 = span.ValidGroups["All"];
						}
					}
					else
					{
						stirrupSpacingGroup2 = span.ValidGroups[key];
					}
					if (stirrupSpacingGroup2 == null)
					{
						continue;
					}
					RebarBarType rebarBarType_ = rebarBarType;
					if (!string.IsNullOrEmpty(span.SelectedBarType) && V2qHwp6W1ty != null && V2qHwp6W1ty.ContainsKey(span.SelectedBarType))
					{
						rebarBarType_ = V2qHwp6W1ty[span.SelectedBarType];
					}
					RebarShape rebarShape_ = rebarShape;
					if (!string.IsNullOrEmpty(span.SelectedShape) && fNrHwt7mJyx != null && fNrHwt7mJyx.ContainsKey(span.SelectedShape))
					{
						rebarShape_ = fNrHwt7mJyx[span.SelectedShape];
					}
					XYZ xYZ2 = (span.EndPoint - span.StartPoint).Normalize();
					double num = EndOffset.UkxndTOb2wG();
					if (!(num * 2.0 >= span.Length.UkxndTOb2wG()))
					{
						XYZ xYZ3 = span.StartPoint + xYZ2 * num;
						XYZ xYZ4 = span.EndPoint - xYZ2 * num;
						double num2 = xYZ3.DistanceTo(xYZ4);
						double num3 = SupportRounding.UkxndTOb2wG();
						double num4 = num2 / YENHQU1Mjnu;
						double num5 = ((num3 <= 0.001) ? num4 : (Math.Round(num4 / num3) * num3));
						double num6 = num2 - 2.0 * num5;
						XYZ xYZ5 = xYZ3 + xYZ2 * num5;
						XYZ xYZ6 = xYZ5 + xYZ2 * num6;
						XYZ xyz_2 = xYZ4;
						if (stirrupSpacingGroup2.IsZoneMode)
						{
							IlUHwgLR2nA(xYZ3, xYZ5, stirrupSpacingGroup2.SpacingSupport, rebarBarType_, rebarShape_, rebarHookType_, rebarHookType_2, item, direction, xyz_, xYZ);
							IlUHwgLR2nA(xYZ5, xYZ6, stirrupSpacingGroup2.SpacingCenter, rebarBarType_, rebarShape_, rebarHookType_, rebarHookType_2, item, direction, xyz_, xYZ, bool_2: false, bool_3: false);
							IlUHwgLR2nA(xYZ6, xyz_2, stirrupSpacingGroup2.SpacingSupport, rebarBarType_, rebarShape_, rebarHookType_, rebarHookType_2, item, direction, xyz_, xYZ);
						}
						else
						{
							IlUHwgLR2nA(xYZ3, xYZ4, stirrupSpacingGroup2.SpacingUniform, rebarBarType_, rebarShape_, rebarHookType_, rebarHookType_2, item, direction, xyz_, xYZ);
						}
					}
				}
			}
			if (UeSHwAPQrlf.Count > 0)
			{
				List<ElementId> elementIds = UeSHwAPQrlf.Select((Rebar r) => r.Id).ToList();
				jJXHwkZZ6th.Delete(elementIds);
			}
			transaction2.Commit();
			JqhHwOXIIir();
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

	private void IlUHwgLR2nA(XYZ xyz_0, XYZ xyz_1, double double_3, RebarBarType rebarBarType_0, RebarShape rebarShape_0, RebarHookType rebarHookType_0, RebarHookType rebarHookType_1, Rebar rebar_0, XYZ xyz_2, XYZ xyz_3, XYZ xyz_4, bool bool_2 = true, bool bool_3 = true)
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
		XYZ translation = xyz_0 - xyz_3;
		ICollection<ElementId> collection = ElementTransformUtils.CopyElement(jJXHwkZZ6th, rebar_0.Id, translation);
		if (collection.Count == 0)
		{
			return;
		}
		ElementId id = collection.First();
		if (!(jJXHwkZZ6th.GetElement(id) is Rebar rebar))
		{
			return;
		}
		try
		{
			rebar.SetHostId(jJXHwkZZ6th, ((Element)EOyHwFTRe86).Id);
		}
		catch
		{
		}
		if (rebarBarType_0 != null && rebar.GetTypeId() != rebarBarType_0.Id)
		{
			rebar.ChangeTypeId(rebarBarType_0.Id);
		}
		RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
		XYZ normal = shapeDrivenAccessor.Normal;
		XYZ xYZ = (xyz_1 - xyz_0).Normalize();
		if (xYZ.IsZeroLength())
		{
			xYZ = xyz_2;
		}
		bool barsOnNormalSide = normal.DotProduct(xYZ) >= 0.0;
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
	}

	private XYZ hDvHwaoCBiA(XYZ xyz_0, XYZ xyz_1, XYZ xyz_2)
	{
		double num = (xyz_0 - xyz_1).DotProduct(xyz_2);
		return xyz_1 + xyz_2 * num;
	}

	[CompilerGenerated]
	private string rEnHwKwKLwx(Rebar rebar_0)
	{
		return jJXHwkZZ6th.GetElement(rebar_0.GetShapeId())?.Name;
	}

	[CompilerGenerated]
	private void zdlHwExDCvr(object object_3)
	{
		uKMHwqktoGT();
	}

	[CompilerGenerated]
	private void D7AHw4bPKFR(object object_3)
	{
		EArHw78TI56();
	}

	[CompilerGenerated]
	private string WxwHwoc9pfk(Rebar rebar_0)
	{
		if (jJXHwkZZ6th.GetElement(rebar_0.GetShapeId()) is RebarShape rebarShape)
		{
			return rebarShape.Name;
		}
		return "Unknown";
	}

	internal static bool aalcsswjYu2x2Ab68ACP()
	{
		return rxIbBtwjFuCfdolvSxBP == null;
	}
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Services;
using HtStructural.Addin.Features.Rebar.Beam;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;

namespace HtStructural.Addin.Features.Rebar.Utility;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class StirrupCanvasViewModel : ObservableObject
{
	private readonly Document Kv7Hht48p7n;

	private readonly object W8fHhzjCaeF;

	[CompilerGenerated]
	private readonly List<BeamStirrupSpan> kb5HwVh4HYf;

	private readonly string plVHwnx6UKm;

	[CompilerGenerated]
	private readonly double JqVHws8AuZ1;

	[CompilerGenerated]
	private readonly double iMuHwH8JRsY;

	[CompilerGenerated]
	private double EQkHwUnTZVI;

	[CompilerGenerated]
	private bool oesHwLNQ4TE;

	private double ePGHwCatc90 = 200.0;

	[CompilerGenerated]
	private readonly ICommand dXjHwiDkZ8y;

	[CompilerGenerated]
	private readonly ICommand UPIHwebZMw6;

	[CompilerGenerated]
	private readonly ICommand jonHwlty8Kx;

	[CompilerGenerated]
	private readonly ICommand tfoHwMNu1JD;

	[CompilerGenerated]
	private double bBjHw9grr8d = 300.0;

	[CompilerGenerated]
	private double ukZHwxrShcC = 400.0;

	[CompilerGenerated]
	private double XXyHwmk2faH = 300.0;

	[CompilerGenerated]
	private double X4XHwjHsbq2 = 400.0;

	[CompilerGenerated]
	private double HswHwNGlD5r;

	private double Q7BHwcjmDc5 = 4.0;

	private double L3BHwTEmQX4 = 1.0;

	private double zgxHw3hpx5I = 50.0;

	[CompilerGenerated]
	private readonly ObservableCollection<StirrupLine> XJ5HwZPDgk6 = new ObservableCollection<StirrupLine>();

	[CompilerGenerated]
	private readonly ObservableCollection<StirrupDisplayLine> D1dHwPf25v2 = new ObservableCollection<StirrupDisplayLine>();

	[CompilerGenerated]
	private readonly ObservableCollection<string> V0pHwRwt6pP = new ObservableCollection<string>();

	private string nOZHwJhQq8F;

	[CompilerGenerated]
	private readonly ObservableCollection<string> ykfHwDCO1JM = new ObservableCollection<string>();

	[CompilerGenerated]
	private string AurHwbYdhTi;

	[CompilerGenerated]
	private string WKwHwvJTcqZ;

	[CompilerGenerated]
	private readonly ObservableCollection<string> AyLHwB6VaAh = new ObservableCollection<string>();

	[CompilerGenerated]
	private string YtiHwGxvgkH;

	[CompilerGenerated]
	private double tSOHwhboe2C;

	[CompilerGenerated]
	private double e9mHwwGlKs5;

	internal static object b6h5dJwjqQmCxEQa6ClK;

	public List<BeamStirrupSpan> Spans
	{
		[CompilerGenerated]
		get
		{
			return kb5HwVh4HYf;
		}
	}

	public string HostMark => plVHwnx6UKm;

	public double BeamWidth
	{
		[CompilerGenerated]
		get
		{
			return JqVHws8AuZ1;
		}
	}

	public double BeamHeight
	{
		[CompilerGenerated]
		get
		{
			return iMuHwH8JRsY;
		}
	}

	public double Cover
	{
		[CompilerGenerated]
		get
		{
			return EQkHwUnTZVI;
		}
		[CompilerGenerated]
		set
		{
			EQkHwUnTZVI = value;
		}
	}

	public bool IsInnerLegsUniform
	{
		[CompilerGenerated]
		get
		{
			return oesHwLNQ4TE;
		}
		[CompilerGenerated]
		set
		{
			oesHwLNQ4TE = value;
		}
	}

	public double InnerLegsSpacing
	{
		get
		{
			return ePGHwCatc90;
		}
		set
		{
			ePGHwCatc90 = value;
			OnPropertyChanged("InnerLegsSpacing");
		}
	}

	public ICommand CreateCommand
	{
		[CompilerGenerated]
		get
		{
			return dXjHwiDkZ8y;
		}
	}

	public ICommand AddVerticalLegCommand
	{
		[CompilerGenerated]
		get
		{
			return UPIHwebZMw6;
		}
	}

	public ICommand AddHorizontalLegCommand
	{
		[CompilerGenerated]
		get
		{
			return jonHwlty8Kx;
		}
	}

	public ICommand ClearLegsCommand
	{
		[CompilerGenerated]
		get
		{
			return tfoHwMNu1JD;
		}
	}

	public double CanvasScaleWidth
	{
		[CompilerGenerated]
		get
		{
			return bBjHw9grr8d;
		}
		[CompilerGenerated]
		set
		{
			bBjHw9grr8d = value;
		}
	}

	public double CanvasScaleHeight
	{
		[CompilerGenerated]
		get
		{
			return ukZHwxrShcC;
		}
		[CompilerGenerated]
		set
		{
			ukZHwxrShcC = value;
		}
	}

	public double CanvasWidth
	{
		[CompilerGenerated]
		get
		{
			return XXyHwmk2faH;
		}
		[CompilerGenerated]
		set
		{
			XXyHwmk2faH = value;
		}
	}

	public double CanvasHeight
	{
		[CompilerGenerated]
		get
		{
			return X4XHwjHsbq2;
		}
		[CompilerGenerated]
		set
		{
			X4XHwjHsbq2 = value;
		}
	}

	public double Scale
	{
		[CompilerGenerated]
		get
		{
			return HswHwNGlD5r;
		}
		[CompilerGenerated]
		private set
		{
			HswHwNGlD5r = value;
		}
	}

	public double ZoneDivisor
	{
		get
		{
			return Q7BHwcjmDc5;
		}
		set
		{
			Q7BHwcjmDc5 = value;
			OnPropertyChanged("ZoneDivisor");
			PKbHhIh6dCO();
		}
	}

	public double SupportRounding
	{
		get
		{
			return L3BHwTEmQX4;
		}
		set
		{
			L3BHwTEmQX4 = value;
			OnPropertyChanged("SupportRounding");
			PKbHhIh6dCO();
		}
	}

	public double EndOffset
	{
		get
		{
			return zgxHw3hpx5I;
		}
		set
		{
			zgxHw3hpx5I = value;
			OnPropertyChanged("EndOffset");
			PKbHhIh6dCO();
		}
	}

	public ObservableCollection<StirrupLine> StirrupLines
	{
		[CompilerGenerated]
		get
		{
			return XJ5HwZPDgk6;
		}
	}

	public ObservableCollection<StirrupDisplayLine> DisplayLines
	{
		[CompilerGenerated]
		get
		{
			return D1dHwPf25v2;
		}
	}

	public ObservableCollection<string> BarTypes
	{
		[CompilerGenerated]
		get
		{
			return V0pHwRwt6pP;
		}
	}

	public string SelectedBarType
	{
		get
		{
			return nOZHwJhQq8F;
		}
		set
		{
			nOZHwJhQq8F = value;
			OnPropertyChanged("SelectedBarType");
			c9uHhf4TjRG();
		}
	}

	public ObservableCollection<string> HookTypes
	{
		[CompilerGenerated]
		get
		{
			return ykfHwDCO1JM;
		}
	}

	public string SelectedOuterHook
	{
		[CompilerGenerated]
		get
		{
			return AurHwbYdhTi;
		}
		[CompilerGenerated]
		set
		{
			AurHwbYdhTi = value;
		}
	}

	public string SelectedInnerHook
	{
		[CompilerGenerated]
		get
		{
			return WKwHwvJTcqZ;
		}
		[CompilerGenerated]
		set
		{
			WKwHwvJTcqZ = value;
		}
	}

	public ObservableCollection<string> RebarShapes
	{
		[CompilerGenerated]
		get
		{
			return AyLHwB6VaAh;
		}
	}

	public string SelectedRebarShape
	{
		[CompilerGenerated]
		get
		{
			return YtiHwGxvgkH;
		}
		[CompilerGenerated]
		set
		{
			YtiHwGxvgkH = value;
		}
	}

	public double OffsetX
	{
		[CompilerGenerated]
		get
		{
			return tSOHwhboe2C;
		}
		[CompilerGenerated]
		private set
		{
			tSOHwhboe2C = value;
		}
	}

	public double OffsetY
	{
		[CompilerGenerated]
		get
		{
			return e9mHwwGlKs5;
		}
		[CompilerGenerated]
		private set
		{
			e9mHwwGlKs5 = value;
		}
	}

	public StirrupCanvasViewModel(Document document_1, FamilyInstance familyInstance_0, List<BeamStirrupSpan> list_1, double double_14, double double_15, double double_16, string string_4)
	{
		Kv7Hht48p7n = document_1;
		W8fHhzjCaeF = familyInstance_0;
		kb5HwVh4HYf = list_1;
		plVHwnx6UKm = string_4;
		JqVHws8AuZ1 = double_14;
		iMuHwH8JRsY = double_15;
		Cover = double_16;
		foreach (RebarBarType item in new FilteredElementCollector(Kv7Hht48p7n).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().ToList())
		{
			BarTypes.Add(item.Name);
		}
		if (BarTypes.Count > 0)
		{
			SelectedBarType = BarTypes[0];
		}
		List<RebarHookType> list = new FilteredElementCollector(Kv7Hht48p7n).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().ToList();
		foreach (RebarHookType item2 in list)
		{
			HookTypes.Add(item2.Name);
		}
		RebarHookType rebarHookType = list.FirstOrDefault((RebarHookType x) => x.Name.Contains("135"));
		if (rebarHookType == null)
		{
			if (HookTypes.Count > 0)
			{
				SelectedOuterHook = HookTypes[0];
				SelectedInnerHook = HookTypes[0];
			}
		}
		else
		{
			SelectedOuterHook = rebarHookType.Name;
			SelectedInnerHook = rebarHookType.Name;
		}
		List<RebarShape> list2 = new FilteredElementCollector(Kv7Hht48p7n).OfClass(typeof(RebarShape)).Cast<RebarShape>().ToList();
		foreach (RebarShape item3 in list2)
		{
			RebarShapes.Add(item3.Name);
		}
		RebarShape rebarShape = list2.FirstOrDefault((RebarShape x) => x.Name.Contains("T1") || x.Name.Contains("M_00"));
		if (rebarShape == null)
		{
			if (RebarShapes.Count > 0)
			{
				SelectedRebarShape = RebarShapes[0];
			}
		}
		else
		{
			SelectedRebarShape = rebarShape.Name;
		}
		dXjHwiDkZ8y = new BeamRelayCommand((object object_3) =>
		{
			x5aHh1oxHs2();
		});
		UPIHwebZMw6 = new BeamRelayCommand((object object_3) =>
		{
			oXvHh8WpoYB();
		});
		jonHwlty8Kx = new BeamRelayCommand((object object_3) =>
		{
			yjrHh53i6U1();
		});
		tfoHwMNu1JD = new BeamRelayCommand((object object_3) =>
		{
			UhOHhupQWGp();
		});
		DQaHhyOiWBE();
		wn3HhWVXjp9();
		m6oHh0mJFdS();
	}

	private void m6oHh0mJFdS()
	{
		BeamStirrupGlobalSettings beamStirrupGlobalSettings = BeamStirrupGlobalSettings.Load();
		if (beamStirrupGlobalSettings != null)
		{
			if (BarTypes.Contains(beamStirrupGlobalSettings.SelectedBarType))
			{
				SelectedBarType = beamStirrupGlobalSettings.SelectedBarType;
			}
			if (HookTypes.Contains(beamStirrupGlobalSettings.SelectedOuterHook))
			{
				SelectedOuterHook = beamStirrupGlobalSettings.SelectedOuterHook;
			}
			if (HookTypes.Contains(beamStirrupGlobalSettings.SelectedInnerHook))
			{
				SelectedInnerHook = beamStirrupGlobalSettings.SelectedInnerHook;
			}
			if (RebarShapes.Contains(beamStirrupGlobalSettings.SelectedRebarShape))
			{
				SelectedRebarShape = beamStirrupGlobalSettings.SelectedRebarShape;
			}
			ZoneDivisor = beamStirrupGlobalSettings.ZoneDivisor;
			SupportRounding = beamStirrupGlobalSettings.SupportRounding;
			EndOffset = beamStirrupGlobalSettings.EndOffset;
			IsInnerLegsUniform = beamStirrupGlobalSettings.IsInnerLegsUniform;
			if (beamStirrupGlobalSettings.InnerLegsSpacing > 0.0)
			{
				InnerLegsSpacing = beamStirrupGlobalSettings.InnerLegsSpacing;
			}
		}
	}

	private void P76Hh2aZdFx()
	{
		BeamStirrupGlobalSettings.Save(new BeamStirrupGlobalSettings
		{
			SelectedBarType = SelectedBarType,
			SelectedOuterHook = SelectedOuterHook,
			SelectedInnerHook = SelectedInnerHook,
			SelectedRebarShape = SelectedRebarShape,
			ZoneDivisor = ZoneDivisor,
			SupportRounding = SupportRounding,
			EndOffset = EndOffset,
			Cover = Cover,
			IsInnerLegsUniform = IsInnerLegsUniform,
			InnerLegsSpacing = InnerLegsSpacing
		});
	}

	private void c9uHhf4TjRG()
	{
		if (Spans == null)
		{
			return;
		}
		foreach (BeamStirrupSpan span in Spans)
		{
			span.SelectedBarType = SelectedBarType;
		}
	}

	private void PKbHhIh6dCO()
	{
		if (Spans == null)
		{
			return;
		}
		foreach (BeamStirrupSpan span in Spans)
		{
			span.ZoneDivisor = ZoneDivisor;
			span.SupportRounding = SupportRounding;
			span.EndOffset = EndOffset;
		}
	}

	private void DQaHhyOiWBE()
	{
		double num = CanvasWidth - 80.0;
		double num2 = CanvasHeight - 80.0;
		double val = num / BeamWidth;
		double val2 = num2 / BeamHeight;
		Scale = Math.Min(val, val2);
		double num3 = BeamWidth * Scale;
		double num4 = BeamHeight * Scale;
		OffsetX = (CanvasWidth - num3) / 2.0;
		OffsetY = (CanvasHeight - num4) / 2.0;
		dblHhSwphqu();
	}

	private void dblHhSwphqu()
	{
		DisplayLines.Clear();
		foreach (StirrupLine stirrupLine in StirrupLines)
		{
			DisplayLines.Add(new StirrupDisplayLine
			{
				X1 = stirrupLine.X1 * Scale + OffsetX,
				Y1 = stirrupLine.Y1 * Scale + OffsetY,
				X2 = stirrupLine.X2 * Scale + OffsetX,
				Y2 = stirrupLine.Y2 * Scale + OffsetY
			});
		}
	}

	private void wn3HhWVXjp9()
	{
		StirrupLines.Clear();
		double cover = Cover;
		double num = cover;
		double num2 = BeamWidth - cover;
		double num3 = cover;
		double num4 = BeamHeight - cover;
		AddLine(num, num3, num2, num3);
		AddLine(num2, num3, num2, num4);
		AddLine(num2, num4, num, num4);
		AddLine(num, num4, num, num3);
	}

	private void AddLine(double x1, double y1, double x2, double y2)
	{
		StirrupLines.Add(new StirrupLine
		{
			X1 = x1,
			Y1 = y1,
			X2 = x2,
			Y2 = y2
		});
		dblHhSwphqu();
	}

	private void oXvHh8WpoYB()
	{
		double CfHZm9qmxOR;
		double num = (CfHZm9qmxOR = Cover);
		double A0YZmxOwgnU = BeamWidth - num;
		List<StirrupLine> list = StirrupLines.Where((StirrupLine l) => !(Math.Abs(l.X1 - l.X2) >= 0.001) && l.X1 > CfHZm9qmxOR + 1.0 && l.X1 < A0YZmxOwgnU - 1.0).ToList();
		int num2 = list.Count + 1;
		foreach (StirrupLine item in list)
		{
			StirrupLines.Remove(item);
		}
		for (int num3 = 1; num3 <= num2; num3++)
		{
			double num4 = (double)num3 / (double)(num2 + 1);
			double num5 = CfHZm9qmxOR + (A0YZmxOwgnU - CfHZm9qmxOR) * num4;
			AddLine(num5, num, num5, BeamHeight - num);
		}
	}

	private void yjrHh53i6U1()
	{
		double HMqZmjWGx9a;
		double num = (HMqZmjWGx9a = Cover);
		double hE5ZmNqE2XB = BeamHeight - num;
		double x = num;
		double x2 = BeamWidth - num;
		List<StirrupLine> list = StirrupLines.Where((StirrupLine l) => !(Math.Abs(l.Y1 - l.Y2) >= 0.001) && l.Y1 > HMqZmjWGx9a + 1.0 && l.Y1 < hE5ZmNqE2XB - 1.0).ToList();
		int num2 = list.Count + 1;
		foreach (StirrupLine item in list)
		{
			StirrupLines.Remove(item);
		}
		for (int num3 = 1; num3 <= num2; num3++)
		{
			double num4 = (double)num3 / (double)(num2 + 1);
			double num5 = HMqZmjWGx9a + (hE5ZmNqE2XB - HMqZmjWGx9a) * num4;
			AddLine(x, num5, x2, num5);
		}
	}

	private void UhOHhupQWGp()
	{
		StirrupLines.Clear();
		wn3HhWVXjp9();
		dblHhSwphqu();
	}

	private void x5aHh1oxHs2()
	{
		iGUHha32bMR("Starting CreateStirrups...");
		if (StirrupLines.Count != 0)
		{
			if (Spans != null && Spans.Count != 0)
			{
				using (Transaction transaction = new Transaction(Kv7Hht48p7n, "Create Canvas Stirrups"))
				{
					transaction.Start();
					try
					{
						RebarBarType rebarBarType = new FilteredElementCollector(Kv7Hht48p7n).OfClass(typeof(RebarBarType)).Cast<RebarBarType>().FirstOrDefault((RebarBarType rebarBarType_0) => rebarBarType_0.Name == SelectedBarType);
						if (rebarBarType == null)
						{
							iGUHha32bMR("Bar Type '" + SelectedBarType + "' not found.");
						}
						RebarHookType rebarHookType = new FilteredElementCollector(Kv7Hht48p7n).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType rebarHookType3) => rebarHookType3.Name == SelectedOuterHook);
						if (rebarHookType == null)
						{
							iGUHha32bMR("Outer Hook '" + SelectedOuterHook + "' not found.");
						}
						RebarHookType rebarHookType2 = new FilteredElementCollector(Kv7Hht48p7n).OfClass(typeof(RebarHookType)).Cast<RebarHookType>().FirstOrDefault((RebarHookType rebarHookType3) => rebarHookType3.Name == SelectedInnerHook);
						if (rebarHookType2 == null)
						{
							iGUHha32bMR("Inner Hook '" + SelectedInnerHook + "' not found.");
						}
						if (((Element)W8fHhzjCaeF).Location is LocationCurve locationCurve)
						{
							Line obj = locationCurve.Curve as Line;
							obj.GetEndPoint(0);
							XYZ direction = obj.Direction;
							XYZ basisZ = XYZ.BasisZ;
							XYZ xYZ = direction.CrossProduct(basisZ);
							iGUHha32bMR($"Beam Dir: {direction}, Side: {xYZ}");
							foreach (BeamStirrupSpan span in Spans)
							{
								iGUHha32bMR($"Processing Span {span.Index}: L={span.Length}");
								XYZ startPoint = span.StartPoint;
								BoundingBoxXYZ boundingBoxXYZ = ((Element)W8fHhzjCaeF).get_BoundingBox((View)null);
								XYZ xYZ2 = startPoint;
								if (boundingBoxXYZ != null)
								{
									XYZ xYZ3 = (boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0;
									IntersectionResult intersectionResult = Line.CreateUnbound(span.StartPoint, direction).Project(xYZ3);
									if (intersectionResult != null)
									{
										XYZ xYZ4 = xYZ3 - intersectionResult.XYZPoint;
										xYZ2 = span.StartPoint + xYZ4;
									}
								}
								XYZ xYZ5 = xYZ2 - xYZ * (BeamWidth.UkxndTOb2wG() / 2.0) + basisZ * (BeamHeight.UkxndTOb2wG() / 2.0);
								List<List<StirrupLine>> list = C4pHhKvv7Ui(StirrupLines);
								iGUHha32bMR($"  Found {list.Count} leg groups.");
								foreach (List<StirrupLine> item in list)
								{
									List<Curve> list2 = new List<Curve>();
									foreach (StirrupLine item2 in item)
									{
										XYZ xYZ6 = xYZ5 + xYZ * item2.X1.UkxndTOb2wG() - basisZ * item2.Y1.UkxndTOb2wG();
										XYZ xYZ7 = xYZ5 + xYZ * item2.X2.UkxndTOb2wG() - basisZ * item2.Y2.UkxndTOb2wG();
										if (!xYZ6.IsAlmostEqualTo(xYZ7))
										{
											list2.Add(Line.CreateBound(xYZ6, xYZ7));
										}
									}
									iGUHha32bMR($"    Group has {list2.Count} curves.");
									List<Curve> list3 = new List<Curve>(list2);
									while (list3.Count > 0)
									{
										List<Curve> list4 = xjQHh7VsUFW(list3, out var list_);
										if (list4.Count > 0)
										{
											bool flag;
											RebarHookType rebarHookType_ = ((flag = list4.First().GetEndPoint(0).IsAlmostEqualTo(list4.Last().GetEndPoint(1), 0.01)) ? rebarHookType : rebarHookType2);
											RebarHookType rebarHookType_2 = ((!flag) ? rebarHookType2 : rebarHookType);
											double num = double.MaxValue;
											double num2 = double.MinValue;
											double num3 = double.MaxValue;
											double num4 = double.MinValue;
											foreach (Curve item3 in list4)
											{
												XYZ[] array = new XYZ[2]
												{
													item3.GetEndPoint(0),
													item3.GetEndPoint(1)
												};
												for (int num5 = 0; num5 < array.Length; num5++)
												{
													XYZ xYZ8 = array[num5] - xYZ5;
													double val = xYZ8.DotProduct(xYZ);
													double val2 = xYZ8.DotProduct(basisZ);
													num = Math.Min(num, val);
													num2 = Math.Max(num2, val);
													num3 = Math.Min(num3, val2);
													num4 = Math.Max(num4, val2);
												}
											}
											double num6 = Math.Abs(num2 - num);
											double num7 = Math.Abs(num4 - num3);
											bool flag2 = num6 > num7;
											bool bool_ = (!flag && IsInnerLegsUniform) & flag2;
											A0VHhqgVA3O(list4, rebarBarType, rebarHookType_, rebarHookType_2, span, bool_);
										}
										list3 = list_;
									}
								}
							}
							transaction.Commit();
							LscHh47BDsY();
						}
						else
						{
							iGUHha32bMR("Beam Location is null.");
						}
						return;
					}
					catch (Exception ex)
					{
						if (transaction.GetStatus() == TransactionStatus.Started)
						{
							transaction.RollBack();
						}
						iGUHha32bMR("Error: " + ex.Message);
						TaskDialog.Show("Error", ex.Message);
						return;
					}
					finally
					{
						iGUHha32bMR("Finished CreateStirrups.");
					}
				}
			}
			iGUHha32bMR("Spans list is null or empty. Aborting.");
		}
		else
		{
			iGUHha32bMR("StirrupLines count is 0. Aborting.");
		}
	}

	private List<Curve> xjQHh7VsUFW(List<Curve> list_1, out List<Curve> list_2)
	{
		list_2 = new List<Curve>(list_1);
		if (list_1.Count != 0)
		{
			List<Curve> list = new List<Curve>();
			Curve curve = list_2[0];
			list_2.RemoveAt(0);
			list.Add(curve);
			XYZ xYZ = curve.GetEndPoint(1);
			bool flag = true;
			while (flag)
			{
				flag = false;
				for (int i = 0; i < list_2.Count; i++)
				{
					Curve curve2 = list_2[i];
					XYZ endPoint = curve2.GetEndPoint(0);
					XYZ endPoint2 = curve2.GetEndPoint(1);
					if (!YtgHhOY9N9Z(endPoint, xYZ))
					{
						if (YtgHhOY9N9Z(endPoint2, xYZ))
						{
							curve2 = Line.CreateBound(endPoint2, endPoint);
							list.Add(curve2);
							xYZ = endPoint;
							list_2.RemoveAt(i);
							flag = true;
							break;
						}
						continue;
					}
					list.Add(curve2);
					xYZ = endPoint2;
					list_2.RemoveAt(i);
					flag = true;
					break;
				}
				if (YtgHhOY9N9Z(xYZ, list[0].GetEndPoint(0)))
				{
					break;
				}
			}
			if (!YtgHhOY9N9Z(list[0].GetEndPoint(0), xYZ))
			{
				XYZ xyz_ = list[0].GetEndPoint(0);
				flag = true;
				while (flag)
				{
					flag = false;
					for (int j = 0; j < list_2.Count; j++)
					{
						Curve curve3 = list_2[j];
						XYZ endPoint3 = curve3.GetEndPoint(0);
						XYZ endPoint4 = curve3.GetEndPoint(1);
						if (!YtgHhOY9N9Z(endPoint3, xyz_))
						{
							if (YtgHhOY9N9Z(endPoint4, xyz_))
							{
								list.Insert(0, curve3);
								xyz_ = endPoint3;
								list_2.RemoveAt(j);
								flag = true;
								break;
							}
							continue;
						}
						curve3 = Line.CreateBound(endPoint4, endPoint3);
						list.Insert(0, curve3);
						xyz_ = endPoint4;
						list_2.RemoveAt(j);
						flag = true;
						break;
					}
				}
			}
			return list;
		}
		return new List<Curve>();
	}

	private bool YtgHhOY9N9Z(XYZ xyz_0, XYZ xyz_1)
	{
		double num = 0.0033;
		return xyz_0.DistanceTo(xyz_1) < num;
	}

	private void A0VHhqgVA3O(List<Curve> list_1, RebarBarType rebarBarType_0, RebarHookType rebarHookType_0, RebarHookType rebarHookType_1, BeamStirrupSpan beamStirrupSpan_0, bool bool_1 = false)
	{
		try
		{
			double num = beamStirrupSpan_0.Length - 2.0 * beamStirrupSpan_0.EndOffset;
			double num2 = 0.0;
			double num3 = 0.0;
			int num4;
			if (!beamStirrupSpan_0.IsZoneMode)
			{
				num4 = 0;
			}
			else
			{
				num4 = ((!bool_1) ? 1 : 0);
				if (num4 != 0)
				{
					double num5 = num / beamStirrupSpan_0.ZoneDivisor;
					num2 = ((!(beamStirrupSpan_0.SupportRounding <= 0.0)) ? (Math.Round(num5 / beamStirrupSpan_0.SupportRounding) * beamStirrupSpan_0.SupportRounding) : num5);
					num3 = num - 2.0 * num2;
					goto IL_0055;
				}
			}
			num = beamStirrupSpan_0.Length - 2.0 * beamStirrupSpan_0.EndOffset;
			goto IL_0055;
			IL_0055:
			XYZ xYZ = (beamStirrupSpan_0.EndPoint - beamStirrupSpan_0.StartPoint).Normalize();
			XYZ xYZ2 = beamStirrupSpan_0.StartPoint + xYZ * beamStirrupSpan_0.EndOffset.UkxndTOb2wG();
			if (num4 == 0)
			{
				double double_ = ((!bool_1) ? beamStirrupSpan_0.SpacingUniform : InnerLegsSpacing);
				vt2HhguRgnH(list_1, rebarBarType_0, rebarHookType_0, rebarHookType_1, xYZ, xYZ2, num, double_, beamStirrupSpan_0.StartPoint);
				return;
			}
			if (!(num2 <= 0.0))
			{
				vt2HhguRgnH(list_1, rebarBarType_0, rebarHookType_0, rebarHookType_1, xYZ, xYZ2, num2, beamStirrupSpan_0.SpacingSupport, beamStirrupSpan_0.StartPoint);
			}
			if (!(num3 <= 0.0))
			{
				XYZ xyz_ = xYZ2 + xYZ * num2.UkxndTOb2wG();
				vt2HhguRgnH(list_1, rebarBarType_0, rebarHookType_0, rebarHookType_1, xYZ, xyz_, num3, beamStirrupSpan_0.SpacingCenter, beamStirrupSpan_0.StartPoint, bool_1: false, bool_2: false);
			}
			if (num2 > 0.0)
			{
				XYZ xyz_2 = xYZ2 + xYZ * (num2 + num3).UkxndTOb2wG();
				vt2HhguRgnH(list_1, rebarBarType_0, rebarHookType_0, rebarHookType_1, xYZ, xyz_2, num2, beamStirrupSpan_0.SpacingSupport, beamStirrupSpan_0.StartPoint);
			}
		}
		catch (Exception ex)
		{
			iGUHha32bMR("    Rebar Creation Error: " + ex.Message);
		}
	}

	private void vt2HhguRgnH(List<Curve> list_1, RebarBarType rebarBarType_0, RebarHookType rebarHookType_0, RebarHookType rebarHookType_1, XYZ xyz_0, XYZ xyz_1, double double_14, double double_15, XYZ xyz_2, bool bool_1 = true, bool bool_2 = true)
	{
		XYZ vector = xyz_1 - xyz_2;
		List<Curve> list = new List<Curve>();
		Transform transform = Transform.CreateTranslation(vector);
		foreach (Curve item in list_1)
		{
			list.Add(item.CreateTransformed(transform));
		}
		try
		{
			Rebar rebar = null;
			try
			{
				rebar = RebarApiCompat.CreateFromCurves(Kv7Hht48p7n, RebarStyle.StirrupTie, rebarBarType_0, rebarHookType_0, rebarHookType_1, W8fHhzjCaeF, xyz_0, list, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: true, createNewShape: true);
			}
			catch
			{
				rebar = RebarApiCompat.CreateFromCurves(Kv7Hht48p7n, RebarStyle.StirrupTie, rebarBarType_0, rebarHookType_0, rebarHookType_1, W8fHhzjCaeF, xyz_0, list, HTRebarHookOrientation.Right, HTRebarHookOrientation.Right, useExistingShapeIfPossible: false, createNewShape: true);
			}
			if (rebar == null)
			{
				return;
			}
			iGUHha32bMR("    Rebar created successfully.");
			double arrayLength = double_14.UkxndTOb2wG();
			double num = double_15.UkxndTOb2wG();
			if (!(num >= 0.001))
			{
				num = 0.5;
			}
			RebarShapeDrivenAccessor shapeDrivenAccessor = rebar.GetShapeDrivenAccessor();
			if (shapeDrivenAccessor != null)
			{
				shapeDrivenAccessor.SetLayoutAsMaximumSpacing(num, arrayLength, barsOnNormalSide: true, bool_1, bool_2);
				try
				{
					rebar.IncludeFirstBar = bool_1;
				}
				catch
				{
				}
				try
				{
					rebar.IncludeLastBar = bool_2;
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
			iGUHha32bMR("    Single Rebar Set Error: " + ex.Message);
		}
	}

	private void iGUHha32bMR(string string_4)
	{
		try
		{
			File.AppendAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs", "RevitAddinLog.txt"), $"{DateTime.Now}: {string_4}{Environment.NewLine}");
		}
		catch
		{
		}
	}

	private List<List<StirrupLine>> C4pHhKvv7Ui(ObservableCollection<StirrupLine> observableCollection_5)
	{
		List<List<StirrupLine>> list = new List<List<StirrupLine>>();
		HashSet<StirrupLine> hashSet = new HashSet<StirrupLine>();
		foreach (StirrupLine item in observableCollection_5)
		{
			if (hashSet.Contains(item))
			{
				continue;
			}
			List<StirrupLine> list2 = new List<StirrupLine>();
			Queue<StirrupLine> queue = new Queue<StirrupLine>();
			queue.Enqueue(item);
			hashSet.Add(item);
			while (queue.Count > 0)
			{
				StirrupLine stirrupLine = queue.Dequeue();
				list2.Add(stirrupLine);
				foreach (StirrupLine item2 in observableCollection_5)
				{
					if (!hashSet.Contains(item2) && IsConnected(stirrupLine, item2))
					{
						hashSet.Add(item2);
						queue.Enqueue(item2);
					}
				}
			}
			list.Add(list2);
		}
		return list;
	}

	private bool IsConnected(StirrupLine a, StirrupLine b)
	{
		double double_ = 0.5;
		if (RYSHhEndMBa(a.X1, a.Y1, b.X1, b.Y1, double_) || RYSHhEndMBa(a.X1, a.Y1, b.X2, b.Y2, double_) || RYSHhEndMBa(a.X2, a.Y2, b.X1, b.Y1, double_))
		{
			return true;
		}
		return RYSHhEndMBa(a.X2, a.Y2, b.X2, b.Y2, double_);
	}

	private bool RYSHhEndMBa(double double_14, double double_15, double double_16, double double_17, double double_18)
	{
		if (Math.Abs(double_14 - double_16) >= double_18)
		{
			return false;
		}
		return Math.Abs(double_15 - double_17) < double_18;
	}

	private void LscHh47BDsY()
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

	[CompilerGenerated]
	private void SluHhogXNJE(object object_3)
	{
		x5aHh1oxHs2();
	}

	[CompilerGenerated]
	private void nT6HhkxPqQL(object object_3)
	{
		oXvHh8WpoYB();
	}

	[CompilerGenerated]
	private void RnpHhAH9Sl0(object object_3)
	{
		yjrHh53i6U1();
	}

	[CompilerGenerated]
	private void tlMHhFrwdQI(object object_3)
	{
		UhOHhupQWGp();
	}

	[CompilerGenerated]
	private bool nDfHhYwdo3R(RebarBarType rebarBarType_0)
	{
		return rebarBarType_0.Name == SelectedBarType;
	}

	[CompilerGenerated]
	private bool RgcHhd8ge5f(RebarHookType rebarHookType_0)
	{
		return rebarHookType_0.Name == SelectedOuterHook;
	}

	[CompilerGenerated]
	private bool NI0HhpWb8Ru(RebarHookType rebarHookType_0)
	{
		return rebarHookType_0.Name == SelectedInnerHook;
	}

	internal static bool LtqnO4wjgM7JIsh7cUrL()
	{
		return b6h5dJwjqQmCxEQa6ClK == null;
	}
}

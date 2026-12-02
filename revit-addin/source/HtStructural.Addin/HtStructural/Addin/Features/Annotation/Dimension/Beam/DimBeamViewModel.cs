using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Models;
using HtStructural.Addin.Unsorted;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Annotation.Dimension.Offset;

namespace HtStructural.Addin.Features.Annotation.Dimension.Beam;

using Dimension = Autodesk.Revit.DB.Dimension;

public class DimBeamViewModel : ObservableObject
{
	private readonly UIDocument tkjHL53kxGa;

	private readonly Document dXkHLuKmEFI;

	private readonly object nj8HL1wOgUw;

	private string hqvHL7uVGQ6 = "MH1.png";

	private bool St6HLOd4MAN = true;

	private bool eagHLqIkLHD = true;

	private bool Y1bHLgXdBX5 = true;

	[CompilerGenerated]
	private bool fM3HLacmslB;

	[CompilerGenerated]
	private bool jbUHLK7cEvY;

	private bool jKOHLElClD8;

	private bool EKIHL4h1NHv;

	private bool tCcHLolvaZa = true;

	private bool fNEHLkKavFa = true;

	private bool kw7HLAe8YU9;

	private bool nlHHLFe4Ot2;

	private bool HTtHLY4dFb8;

	private bool R6vHLd0nRiA;

	private bool aGcHLpyMdCy = true;

	private bool sWBHLtQ1D5c = true;

	private double BELHLzgtiL7 = 0.6;

	private double kmnHCVYMU7V = 1.0;

	private bool lV1HCn6jhr4;

	[CompilerGenerated]
	private bool YnUHCs4SM8B;

	[CompilerGenerated]
	private bool G6KHCH191id = true;

	[CompilerGenerated]
	private bool ycEHCUG2qCE = true;

	[CompilerGenerated]
	private bool lfvHCLZD9fZ = true;

	[CompilerGenerated]
	private double OD2HCCbL8it = 500.0;

	[CompilerGenerated]
	private double aNfHCieQEiV = 500.0;

	[CompilerGenerated]
	private List<DimensionTypeItem> drYHCeoQJ7W;

	[CompilerGenerated]
	private DimensionTypeItem lgOHCl7yX0J;

	[CompilerGenerated]
	private BeamRelayCommand c7eHCMQSIXs;

	[CompilerGenerated]
	private BeamRelayCommand YLLHC9q0Oqe;

	internal static object mJvMfWwxVW9gxlS0jt1t;

	public bool DimGrid
	{
		[CompilerGenerated]
		get
		{
			return fM3HLacmslB;
		}
		[CompilerGenerated]
		set
		{
			fM3HLacmslB = value;
		}
	}

	public bool DimTotal
	{
		[CompilerGenerated]
		get
		{
			return jbUHLK7cEvY;
		}
		[CompilerGenerated]
		set
		{
			jbUHLK7cEvY = value;
		}
	}

	public bool DimBeam
	{
		get
		{
			return jKOHLElClD8;
		}
		set
		{
			jKOHLElClD8 = value;
			OnPropertyChanged("DimBeam");
		}
	}

	public bool DimBeamCenter
	{
		get
		{
			return EKIHL4h1NHv;
		}
		set
		{
			EKIHL4h1NHv = value;
			OnPropertyChanged("DimBeamCenter");
		}
	}

	public bool DimBeamLeftEdge
	{
		get
		{
			return tCcHLolvaZa;
		}
		set
		{
			tCcHLolvaZa = value;
			OnPropertyChanged("DimBeamLeftEdge");
		}
	}

	public bool DimBeamRightEdge
	{
		get
		{
			return fNEHLkKavFa;
		}
		set
		{
			fNEHLkKavFa = value;
			OnPropertyChanged("DimBeamRightEdge");
		}
	}

	public bool DimFloor
	{
		get
		{
			return kw7HLAe8YU9;
		}
		set
		{
			kw7HLAe8YU9 = value;
			OnPropertyChanged("DimFloor");
		}
	}

	public bool DimFloorOutside
	{
		get
		{
			return nlHHLFe4Ot2;
		}
		set
		{
			nlHHLFe4Ot2 = value;
			OnPropertyChanged("DimFloorOutside");
		}
	}

	public bool DimFloorIntersection
	{
		get
		{
			return HTtHLY4dFb8;
		}
		set
		{
			HTtHLY4dFb8 = value;
			OnPropertyChanged("DimFloorIntersection");
		}
	}

	public bool DimOpening
	{
		get
		{
			return R6vHLd0nRiA;
		}
		set
		{
			R6vHLd0nRiA = value;
			OnPropertyChanged("DimOpening");
		}
	}

	public bool DimAxis
	{
		get
		{
			return aGcHLpyMdCy;
		}
		set
		{
			aGcHLpyMdCy = value;
			OnPropertyChanged("DimAxis");
		}
	}

	public bool AutoMoveSmallDimText
	{
		get
		{
			return sWBHLtQ1D5c;
		}
		set
		{
			sWBHLtQ1D5c = value;
			OnPropertyChanged("AutoMoveSmallDimText");
		}
	}

	public double TextOffsetFactor
	{
		get
		{
			return BELHLzgtiL7;
		}
		set
		{
			BELHLzgtiL7 = value;
			OnPropertyChanged("TextOffsetFactor");
		}
	}

	public double TextMoveThreshold
	{
		get
		{
			return kmnHCVYMU7V;
		}
		set
		{
			kmnHCVYMU7V = value;
			OnPropertyChanged("TextMoveThreshold");
		}
	}

	public bool DimDiagonalBeam
	{
		get
		{
			return lV1HCn6jhr4;
		}
		set
		{
			lV1HCn6jhr4 = value;
			OnPropertyChanged("DimDiagonalBeam");
		}
	}

	public string DisplayedImagePath
	{
		get
		{
			return hqvHL7uVGQ6;
		}
		set
		{
			hqvHL7uVGQ6 = value;
			OnPropertyChanged("DisplayedImagePath");
		}
	}

	public bool LeftOrBot
	{
		get
		{
			return St6HLOd4MAN;
		}
		set
		{
			St6HLOd4MAN = value;
			bG2HLjEy5vo();
			OnPropertyChanged("LeftOrBot");
		}
	}

	public bool GridBeam
	{
		get
		{
			return eagHLqIkLHD;
		}
		set
		{
			eagHLqIkLHD = value;
			bG2HLjEy5vo();
			OnPropertyChanged("GridBeam");
		}
	}

	public bool RightOrTop
	{
		get
		{
			return Y1bHLgXdBX5;
		}
		set
		{
			Y1bHLgXdBX5 = value;
			bG2HLjEy5vo();
			OnPropertyChanged("RightOrTop");
		}
	}

	public bool Top
	{
		[CompilerGenerated]
		get
		{
			return YnUHCs4SM8B;
		}
		[CompilerGenerated]
		set
		{
			YnUHCs4SM8B = value;
		}
	}

	public bool Bot
	{
		[CompilerGenerated]
		get
		{
			return G6KHCH191id;
		}
		[CompilerGenerated]
		set
		{
			G6KHCH191id = value;
		}
	}

	public bool Left
	{
		[CompilerGenerated]
		get
		{
			return ycEHCUG2qCE;
		}
		[CompilerGenerated]
		set
		{
			ycEHCUG2qCE = value;
		}
	}

	public bool Right
	{
		[CompilerGenerated]
		get
		{
			return lfvHCLZD9fZ;
		}
		[CompilerGenerated]
		set
		{
			lfvHCLZD9fZ = value;
		}
	}

	public double BeammToDim
	{
		[CompilerGenerated]
		get
		{
			return OD2HCCbL8it;
		}
		[CompilerGenerated]
		set
		{
			OD2HCCbL8it = value;
		}
	}

	public double KC2Dim
	{
		[CompilerGenerated]
		get
		{
			return aNfHCieQEiV;
		}
		[CompilerGenerated]
		set
		{
			aNfHCieQEiV = value;
		}
	}

	public List<DimensionTypeItem> ListDimType
	{
		[CompilerGenerated]
		get
		{
			return drYHCeoQJ7W;
		}
		[CompilerGenerated]
		set
		{
			drYHCeoQJ7W = value;
		}
	}

	public DimensionTypeItem SelectDimType
	{
		[CompilerGenerated]
		get
		{
			return lgOHCl7yX0J;
		}
		[CompilerGenerated]
		set
		{
			lgOHCl7yX0J = value;
		}
	}

	public BeamRelayCommand AutoDimCm
	{
		[CompilerGenerated]
		get
		{
			return c7eHCMQSIXs;
		}
		[CompilerGenerated]
		set
		{
			c7eHCMQSIXs = value;
		}
	}

	public BeamRelayCommand SelectCm
	{
		[CompilerGenerated]
		get
		{
			return YLLHC9q0Oqe;
		}
		[CompilerGenerated]
		set
		{
			YLLHC9q0Oqe = value;
		}
	}

	public DimBeamViewModel(UIDocument uidocument_1, Document document_1)
	{
		tkjHL53kxGa = uidocument_1;
		dXkHLuKmEFI = document_1;
		nj8HL1wOgUw = document_1.ActiveView;
		lecHLNES5hG();
		w37HLxYVimd();
		AutoDimCm = new BeamRelayCommand(fU9HLcvTAcI);
		SelectCm = new BeamRelayCommand(AAyHLXGpLO8);
	}

	private void w37HLxYVimd()
	{
		DimBeamSettings VdoZU8rSMe2 = DimBeamSettings.Load();
		DimBeam = VdoZU8rSMe2.DimBeam;
		DimBeamCenter = VdoZU8rSMe2.DimBeamCenter;
		DimBeamLeftEdge = VdoZU8rSMe2.DimBeamLeftEdge;
		DimBeamRightEdge = VdoZU8rSMe2.DimBeamRightEdge;
		DimFloor = VdoZU8rSMe2.DimFloor;
		DimFloorOutside = VdoZU8rSMe2.DimFloorOutside;
		DimFloorIntersection = VdoZU8rSMe2.DimFloorIntersection;
		DimOpening = VdoZU8rSMe2.DimOpening;
		DimAxis = VdoZU8rSMe2.DimAxis;
		AutoMoveSmallDimText = VdoZU8rSMe2.AutoMoveSmallDimText;
		TextOffsetFactor = VdoZU8rSMe2.TextOffsetFactor;
		TextMoveThreshold = VdoZU8rSMe2.TextMoveThreshold;
		DimDiagonalBeam = VdoZU8rSMe2.DimDiagonalBeam;
		BeammToDim = VdoZU8rSMe2.BeammToDim;
		KC2Dim = VdoZU8rSMe2.KC2Dim;
		if (!string.IsNullOrEmpty(VdoZU8rSMe2.SelectedDimTypeName) && ListDimType != null)
		{
			DimensionTypeItem zPZfQ2nP0xgCvVR3ZA15 = ListDimType.FirstOrDefault((DimensionTypeItem x) => x.Name == VdoZU8rSMe2.SelectedDimTypeName);
			if (zPZfQ2nP0xgCvVR3ZA15 != null)
			{
				SelectDimType = zPZfQ2nP0xgCvVR3ZA15;
			}
		}
	}

	private void C7UHLm8UADH()
	{
		DimBeamSettings dimBeamSettings = new DimBeamSettings
		{
			DimBeam = DimBeam,
			DimBeamCenter = DimBeamCenter,
			DimBeamLeftEdge = DimBeamLeftEdge,
			DimBeamRightEdge = DimBeamRightEdge,
			DimFloor = DimFloor,
			DimFloorOutside = DimFloorOutside,
			DimFloorIntersection = DimFloorIntersection,
			DimOpening = DimOpening,
			DimAxis = DimAxis,
			AutoMoveSmallDimText = AutoMoveSmallDimText,
			TextOffsetFactor = TextOffsetFactor,
			TextMoveThreshold = TextMoveThreshold,
			DimDiagonalBeam = DimDiagonalBeam,
			BeammToDim = BeammToDim,
			KC2Dim = KC2Dim
		};
		DimensionTypeItem selectDimType = SelectDimType;
		object obj;
		if (selectDimType != null)
		{
			obj = selectDimType.Name;
			if (obj != null)
			{
				goto IL_00d5;
			}
		}
		else
		{
			obj = null;
		}
		obj = string.Empty;
		goto IL_00d5;
		IL_00d5:
		dimBeamSettings.SelectedDimTypeName = (string)obj;
		dimBeamSettings.Save();
	}

	private void bG2HLjEy5vo()
	{
		if (LeftOrBot && GridBeam && RightOrTop)
		{
			DisplayedImagePath = "MH1.png";
		}
		else if (LeftOrBot && GridBeam && !RightOrTop)
		{
			DisplayedImagePath = "MH3.png";
		}
		else if (!GridBeam || !RightOrTop || LeftOrBot)
		{
			if (LeftOrBot || !GridBeam || RightOrTop)
			{
				if (LeftOrBot || GridBeam || RightOrTop)
				{
					if (!LeftOrBot || GridBeam || !RightOrTop)
					{
						if (!LeftOrBot || GridBeam || RightOrTop)
						{
							if (!LeftOrBot && !GridBeam && RightOrTop)
							{
								DisplayedImagePath = "MH8.png";
							}
						}
						else
						{
							DisplayedImagePath = "MH7.png";
						}
					}
					else
					{
						DisplayedImagePath = "MH6.png";
					}
				}
				else
				{
					DisplayedImagePath = "MH5.png";
				}
			}
			else
			{
				DisplayedImagePath = "MH2.png";
			}
		}
		else
		{
			DisplayedImagePath = "MH4.png";
		}
	}

	private void lecHLNES5hG()
	{
		ListDimType = (from DimensionType x in new FilteredElementCollector(dXkHLuKmEFI).OfClass(typeof(DimensionType))
			where x.StyleType == DimensionStyleType.Linear || x.StyleType == DimensionStyleType.LinearFixed
			select new DimensionTypeItem(x)).eJknA5rUl9i((DimensionTypeItem x) => x.Dim.Name).ToList();
		ListDimType.Insert(0, new DimensionTypeItem(null));
		SelectDimType = ListDimType.FirstOrDefault();
	}

	private void fU9HLcvTAcI(object object_3)
	{
		C7UHLm8UADH();
		bool num = DimBeam && (DimBeamCenter || DimBeamLeftEdge || DimBeamRightEdge);
		bool flag = DimFloor && (DimFloorOutside || DimFloorIntersection);
		if (num || flag || DimOpening || DimAxis || DimDiagonalBeam)
		{
			if (DimBeam)
			{
				LeftOrBot = DimBeamLeftEdge;
				RightOrTop = DimBeamRightEdge;
				GridBeam = DimAxis;
			}
			while (true)
			{
				List<Element> list = new List<Element>();
				try
				{
					List<BuiltInCategory> list2 = new List<BuiltInCategory>();
					if (DimBeam || DimDiagonalBeam)
					{
						list2.Add(BuiltInCategory.OST_StructuralFraming);
					}
					if (DimFloor)
					{
						list2.Add(BuiltInCategory.OST_Floors);
					}
					if (DimAxis)
					{
						list2.Add(BuiltInCategory.OST_Grids);
					}
					if (DimOpening)
					{
						list2.Add(BuiltInCategory.OST_GenericModel);
					}
					if (list2.Count == 0)
					{
						TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_NoCategorySelected);
						break;
					}
					ColumnAltColumnSelectionFilter selectionFilter = new ColumnAltColumnSelectionFilter(list2);
					list = tkjHL53kxGa.Selection.PickElementsByRectangle(selectionFilter, "Kéo chuột quét chọn đối tượng để dim (ESC để quay lại bảng lệnh)").ToList();
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
				catch (Exception ex2)
				{
					TaskDialog.Show(Strings.Common_Dialog_Error, ex2.Message);
					break;
				}
				if (list.Count >= 2)
				{
					XYZ xyz_;
					try
					{
						xyz_ = tkjHL53kxGa.Selection.PickPoint("Chọn điểm đặt đường Dimension (ESC để quay lại bảng lệnh)");
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						break;
					}
					catch (Exception ex4)
					{
						TaskDialog.Show(Strings.Common_Dialog_Error, ex4.Message);
						continue;
					}
					using Transaction transaction = new Transaction(dXkHLuKmEFI, "Create Auto Dim");
					transaction.Start();
					BoundingBoxXYZ boundingBoxXYZ = null;
					if (list.Count > 0)
					{
						try
						{
							List<XYZ> list3 = new List<XYZ>();
							foreach (Element item in list)
							{
								if (!(item is Grid))
								{
									BoundingBoxXYZ boundingBoxXYZ2 = item.get_BoundingBox((View)nj8HL1wOgUw);
									if (boundingBoxXYZ2 != null)
									{
										list3.Add(boundingBoxXYZ2.Min);
										list3.Add(boundingBoxXYZ2.Max);
									}
								}
							}
							if (list3.Count > 0)
							{
								boundingBoxXYZ = new BoundingBoxXYZ();
								boundingBoxXYZ.Min = new XYZ(list3.Min((XYZ p) => p.X), list3.Min((XYZ p) => p.Y), list3.Min((XYZ p) => p.Z));
								boundingBoxXYZ.Max = new XYZ(list3.Max((XYZ p) => p.X), list3.Max((XYZ p) => p.Y), list3.Max((XYZ p) => p.Z));
							}
						}
						catch
						{
						}
					}
					HashSet<Grid> hashSet = list.Where((Element x) => x.Category != null && x.Category.Id.bqynAg4Pog4() == -2000220).Cast<Grid>().ToHashSet();
					if (DimAxis && boundingBoxXYZ != null)
					{
						try
						{
							foreach (Grid item2 in (from Grid g in new FilteredElementCollector(dXkHLuKmEFI, ((Element)nj8HL1wOgUw).Id).OfClass(typeof(Grid))
								where !g.IsCurved
								select g).ToList())
							{
								BoundingBoxXYZ boundingBoxXYZ3 = ((Element)item2).get_BoundingBox((View)nj8HL1wOgUw);
								if (boundingBoxXYZ3 != null && !(boundingBoxXYZ.Min.X > boundingBoxXYZ3.Max.X) && boundingBoxXYZ.Max.X >= boundingBoxXYZ3.Min.X && boundingBoxXYZ.Min.Y <= boundingBoxXYZ3.Max.Y && boundingBoxXYZ.Max.Y >= boundingBoxXYZ3.Min.Y)
								{
									hashSet.Add(item2);
								}
							}
						}
						catch
						{
						}
					}
					List<Element> list4 = list.Where((Element x) => x.Category != null && x.Category.Id.bqynAg4Pog4() == -2001320).ToList();
					List<Floor> list5 = list.Where((Element x) => x.Category != null && x.Category.Id.bqynAg4Pog4() == -2000032).Cast<Floor>().ToList();
					XYZ xYZ = kuPHLZOk00F(list, xyz_);
					ReferenceArray referenceArray = new ReferenceArray();
					List<Grid> list6 = new List<Grid>();
					XYZ xYZ2 = xYZ.Normalize();
					double num2 = Math.Abs(xYZ2.DotProduct(XYZ.BasisX));
					double num3 = Math.Abs(xYZ2.DotProduct(XYZ.BasisY));
					List<Grid> source = hashSet.ToList();
					if (num2 <= num3)
					{
						list6 = ((!DimAxis) ? new List<Grid>() : source.Where((Grid grid_0) =>
						{
							Line line2 = gVqHLJ7P28G(grid_0);
							return line2 != null && line2.Direction.qRLndZvBxFg(XYZ.BasisX);
						}).ToList());
					}
					else
					{
						list6 = ((!DimAxis) ? new List<Grid>() : source.Where((Grid grid_0) =>
						{
							Line line2 = gVqHLJ7P28G(grid_0);
							return line2 != null && line2.Direction.qRLndZvBxFg(XYZ.BasisY);
						}).ToList());
					}
					if (DimBeam && list4.Count > 0)
					{
						List<BeamGeometryEntry> list7 = (from x in list4
							where (x.Location as LocationCurve)?.Curve is Line line2 && line2.Direction.qRLndZvBxFg(XYZ.BasisX)
							select new BeamGeometryEntry
							{
								Element = x,
								Info = new BeamGeometryInfo(x)
							} into x
							where x.Info.TopFace != null && x.Info.BotFace != null
							select x).ToList();
						List<BeamGeometryEntry> list8 = (from x in list4
							where (x.Location as LocationCurve)?.Curve is Line line2 && line2.Direction.qRLndZvBxFg(XYZ.BasisY)
							select new BeamGeometryEntry
							{
								Element = x,
								Info = new BeamGeometryInfo(x)
							} into x
							where x.Info.LeftFace != null && x.Info.RightFace != null
							select x).ToList();
						if (num2 <= num3 || list8.Count <= 0)
						{
							if (list7.Count > 0)
							{
								pNXHLPYb5HN(list7, referenceArray, xYZ, list6);
							}
						}
						else
						{
							pNXHLPYb5HN(list8, referenceArray, xYZ, list6);
						}
					}
					if (!DimFloor || list5.Count <= 0)
					{
						if (DimAxis && !DimBeam && list5.Count == 0 && list6.Count > 0)
						{
							foreach (Grid item3 in list6)
							{
								referenceArray.Append(new Reference(item3));
							}
						}
					}
					else
					{
						bool bool_ = DimBeam && list4.Count > 0;
						DJsHLRlYlxE(list5, referenceArray, xYZ, boundingBoxXYZ, list6, bool_);
					}
					if (referenceArray.Size > 1)
					{
						SimplePlane simplePlane2 = ((View)nj8HL1wOgUw).yLJndcTeV0Z();
						if (simplePlane2 != null)
						{
							XYZ xYZ3 = xyz_.eHpndf32whA(simplePlane2);
							if (xYZ3 != null)
							{
								ReferenceArray referenceArray2 = RA6HL3Do1QF(referenceArray, xYZ, list4);
								if (referenceArray2.Size > 1)
								{
									Line line = Line.CreateBound(xYZ3 - xYZ * 100.0, xYZ3 + xYZ * 100.0);
									Dimension dimension = null;
									dimension = ((SelectDimType?.Name == "<None>" || SelectDimType == null) ? dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray2) : dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray2, SelectDimType.Dim));
									if (AutoMoveSmallDimText && dimension != null)
									{
										try
										{
											new DimensionTextOffsetHelper(dimension, TextOffsetFactor).B1Bsn6xX9ev(TextMoveThreshold);
										}
										catch
										{
										}
									}
								}
							}
						}
					}
					transaction.Commit();
				}
				else
				{
					TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_Need2ElementsForDim);
				}
			}
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_PleaseSelectDimOption);
		}
	}

	private ReferenceArray P3SHLTWr7Th(ReferenceArray referenceArray_0, XYZ xyz_0, double double_4 = 0.01)
	{
		if (referenceArray_0 == null || referenceArray_0.Size == 0)
		{
			return new ReferenceArray();
		}
		List<(Reference, double, string)> list = new List<(Reference, double, string)>();
		for (int i = 0; i < referenceArray_0.Size; i++)
		{
			Reference reference = referenceArray_0.get_Item(i);
			try
			{
				double num = 0.0;
				string text = null;
				try
				{
					text = reference.ConvertToStableRepresentation(dXkHLuKmEFI);
				}
				catch
				{
					text = reference.ElementId.ToString();
				}
				if (reference.GlobalPoint != null)
				{
					num = reference.GlobalPoint.DotProduct(xyz_0);
				}
				else
				{
					try
					{
						Element element = dXkHLuKmEFI.GetElement(reference.ElementId);
						if (element != null)
						{
							Options options = new Options
							{
								ComputeReferences = true,
								View = (View)nj8HL1wOgUw
							};
							GeometryElement geometryElement = element.get_Geometry(options);
							if (geometryElement != null)
							{
								foreach (GeometryObject item in geometryElement)
								{
									if (!(item is Solid { Volume: >0.0 } solid))
									{
										if (item is Edge { Reference: not null } edge && edge.Reference.ConvertToStableRepresentation(dXkHLuKmEFI) == text)
										{
											Curve curve = edge.AsCurve();
											if (curve != null)
											{
												num = curve.GetEndPoint(0).DotProduct(xyz_0);
												break;
											}
										}
										continue;
									}
									foreach (Face face in solid.Faces)
									{
										if (face.Reference != null && face.Reference.ConvertToStableRepresentation(dXkHLuKmEFI) == text && face is PlanarFace planarFace)
										{
											num = planarFace.Origin.DotProduct(xyz_0);
											break;
										}
									}
								}
							}
							if (num == 0.0)
							{
								if (element.Location is LocationPoint locationPoint)
								{
									num = locationPoint.Point.DotProduct(xyz_0);
								}
								else if (element.Location is LocationCurve locationCurve && locationCurve.Curve != null)
								{
									num = ((locationCurve.Curve.GetEndPoint(0) + locationCurve.Curve.GetEndPoint(1)) / 2.0).DotProduct(xyz_0);
								}
							}
						}
					}
					catch
					{
					}
				}
				list.Add((reference, num, text));
			}
			catch
			{
			}
		}
		list.Sort(((Reference refItem, double position, string stableRep) a, (Reference refItem, double position, string stableRep) b) => a.position.CompareTo(b.position));
		ReferenceArray referenceArray = new ReferenceArray();
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<ElementId> hashSet2 = new HashSet<ElementId>();
		HashSet<double> hashSet3 = new HashSet<double>();
		foreach (var item2 in list)
		{
			Element element2 = dXkHLuKmEFI.GetElement(item2.Item1.ElementId);
			double sfrZU1KOgUd = Math.Round(item2.Item2 / double_4) * double_4;
			bool flag = hashSet3.Any((double p) => Math.Abs(p - sfrZU1KOgUd) < double_4);
			if (element2 is Grid)
			{
				if (!hashSet2.Contains(item2.Item1.ElementId) && !flag)
				{
					referenceArray.Append(item2.Item1);
					hashSet2.Add(item2.Item1.ElementId);
					hashSet3.Add(sfrZU1KOgUd);
				}
			}
			else if (!hashSet.Contains(item2.Item3) && !flag)
			{
				referenceArray.Append(item2.Item1);
				hashSet.Add(item2.Item3);
				hashSet3.Add(sfrZU1KOgUd);
			}
		}
		return referenceArray;
	}

	private ReferenceArray RA6HL3Do1QF(ReferenceArray referenceArray_0, XYZ xyz_0, List<Element> list_1, double double_4 = 0.01)
	{
		if (referenceArray_0 == null || referenceArray_0.Size == 0)
		{
			return new ReferenceArray();
		}
		HashSet<ElementId> hashSet = new HashSet<ElementId>();
		if (list_1 != null)
		{
			foreach (Element item2 in list_1)
			{
				hashSet.Add(item2.Id);
			}
		}
		List<(Reference, double, string, bool)> list = new List<(Reference, double, string, bool)>();
		for (int i = 0; i < referenceArray_0.Size; i++)
		{
			Reference reference = referenceArray_0.get_Item(i);
			try
			{
				double num = 0.0;
				string text = null;
				bool item = hashSet.Contains(reference.ElementId);
				try
				{
					text = reference.ConvertToStableRepresentation(dXkHLuKmEFI);
				}
				catch
				{
					text = reference.ElementId.ToString();
				}
				if (reference.GlobalPoint == null)
				{
					Element element = dXkHLuKmEFI.GetElement(reference.ElementId);
					if (element != null)
					{
						try
						{
							Options options = new Options
							{
								ComputeReferences = true,
								View = (View)nj8HL1wOgUw
							};
							GeometryElement geometryElement = element.get_Geometry(options);
							if (geometryElement != null)
							{
								foreach (GeometryObject item3 in geometryElement)
								{
									if (!(item3 is Solid { Volume: >0.0 } solid))
									{
										continue;
									}
									foreach (Face face in solid.Faces)
									{
										if (face.Reference == null)
										{
											continue;
										}
										try
										{
											if (!(face.Reference.ConvertToStableRepresentation(dXkHLuKmEFI) == text))
											{
												continue;
											}
											num = face.Evaluate(new UV(0.5, 0.5)).DotProduct(xyz_0);
											break;
										}
										catch
										{
										}
									}
								}
							}
						}
						catch
						{
						}
						if (num == 0.0 && element is Grid grid_)
						{
							try
							{
								Line line = gVqHLJ7P28G(grid_);
								if (line != null)
								{
									num = line.GetEndPoint(0).DotProduct(xyz_0);
								}
							}
							catch
							{
							}
						}
						if (num == 0.0)
						{
							if (!(element.Location is LocationPoint locationPoint))
							{
								if (element.Location is LocationCurve locationCurve && locationCurve.Curve != null)
								{
									num = ((locationCurve.Curve.GetEndPoint(0) + locationCurve.Curve.GetEndPoint(1)) / 2.0).DotProduct(xyz_0);
								}
							}
							else
							{
								num = locationPoint.Point.DotProduct(xyz_0);
							}
						}
					}
				}
				else
				{
					num = reference.GlobalPoint.DotProduct(xyz_0);
				}
				list.Add((reference, num, text, item));
			}
			catch
			{
			}
		}
		list.Sort(((Reference refItem, double position, string stableRep, bool isBeam) a, (Reference refItem, double position, string stableRep, bool isBeam) b) =>
		{
			int num3 = a.position.CompareTo(b.position);
			if ((double)Math.Abs(num3) >= double_4 * 10.0 || a.isBeam == b.isBeam)
			{
				return num3;
			}
			return (!a.isBeam) ? 1 : (-1);
		});
		ReferenceArray referenceArray = new ReferenceArray();
		HashSet<string> hashSet2 = new HashSet<string>();
		HashSet<ElementId> hashSet3 = new HashSet<ElementId>();
		Dictionary<double, (Reference, bool, string)> dictionary = new Dictionary<double, (Reference, bool, string)>();
		foreach (var item4 in list)
		{
			Element element2 = dXkHLuKmEFI.GetElement(item4.Item1.ElementId);
			double key = Math.Round(item4.Item2 / double_4) * double_4;
			if (!(element2 is Grid))
			{
				if (hashSet2.Contains(item4.Item3))
				{
					continue;
				}
				bool flag = true;
				if (dictionary.ContainsKey(key))
				{
					(Reference, bool, string) tuple = dictionary[key];
					if (item4.Item4 || !tuple.Item2)
					{
						if (!item4.Item4 || tuple.Item2)
						{
							if (item4.Item4 == tuple.Item2)
							{
								if (!(item4.Item3 == tuple.Item3))
								{
									if (!item4.Item4)
									{
										Element element3 = dXkHLuKmEFI.GetElement(item4.Item1.ElementId);
										Element element4 = dXkHLuKmEFI.GetElement(tuple.Item1.ElementId);
										if (element3 != null && element4 != null && element3.Id == element4.Id)
										{
											flag = false;
										}
									}
									else
									{
										flag = false;
									}
								}
								else
								{
									flag = false;
								}
							}
						}
						else
						{
							ReferenceArray referenceArray2 = new ReferenceArray();
							for (int num2 = 0; num2 < referenceArray.Size; num2++)
							{
								Reference reference2 = referenceArray.get_Item(num2);
								try
								{
									if (reference2.ConvertToStableRepresentation(dXkHLuKmEFI) != tuple.Item3)
									{
										referenceArray2.Append(reference2);
									}
								}
								catch
								{
									if (reference2.ElementId != tuple.Item1.ElementId)
									{
										referenceArray2.Append(reference2);
									}
								}
							}
							referenceArray = referenceArray2;
							hashSet2.Remove(tuple.Item3);
							if (dXkHLuKmEFI.GetElement(tuple.Item1.ElementId) is Grid)
							{
								hashSet3.Remove(tuple.Item1.ElementId);
							}
							dictionary[key] = (item4.Item1, item4.Item4, item4.Item3);
							flag = true;
						}
					}
					else
					{
						flag = false;
					}
				}
				if (flag)
				{
					referenceArray.Append(item4.Item1);
					hashSet2.Add(item4.Item3);
					dictionary[key] = (item4.Item1, item4.Item4, item4.Item3);
				}
			}
			else if (!hashSet3.Contains(item4.Item1.ElementId) && !dictionary.ContainsKey(key))
			{
				referenceArray.Append(item4.Item1);
				hashSet3.Add(item4.Item1.ElementId);
				dictionary[key] = (item4.Item1, false, item4.Item3);
			}
		}
		return referenceArray;
	}

	private XYZ kuPHLZOk00F(List<Element> list_1, XYZ xyz_0)
	{
		int num = 0;
		int num2 = 0;
		foreach (Element item in list_1)
		{
			Line line = null;
			if (item.Location is LocationCurve { Curve: Line curve })
			{
				line = curve;
			}
			if (item is Grid { Curve: Line curve2 })
			{
				line = curve2;
			}
			if (line == null)
			{
				continue;
			}
			XYZ xYZ = line.GetEndPoint(1) - line.GetEndPoint(0);
			if (!xYZ.IsZeroLength())
			{
				xYZ = new XYZ(xYZ.X, xYZ.Y, 0.0).Normalize();
				if (Math.Abs(xYZ.DotProduct(XYZ.BasisX)) <= Math.Abs(xYZ.DotProduct(XYZ.BasisY)))
				{
					num2++;
				}
				else
				{
					num++;
				}
			}
		}
		if (num != num2)
		{
			return ((num <= num2) ? XYZ.BasisY : XYZ.BasisX).CrossProduct(XYZ.BasisZ).Normalize();
		}
		BoundingBoxXYZ cropBox = ((View)nj8HL1wOgUw).CropBox;
		XYZ xYZ2 = (cropBox.Max + cropBox.Min) / 2.0;
		XYZ xYZ3 = xyz_0 - xYZ2;
		if (!(Math.Abs(xYZ3.X) <= Math.Abs(xYZ3.Y)))
		{
			return XYZ.BasisY;
		}
		return XYZ.BasisX;
	}

	private void pNXHLPYb5HN(List<BeamGeometryEntry> list_1, ReferenceArray referenceArray_0, XYZ xyz_0, List<Grid> list_2)
	{
		HashSet<double> hashSet = new HashSet<double>();
		HashSet<double> hashSet2 = new HashSet<double>();
		foreach (BeamGeometryEntry item3 in list_1)
		{
			BeamGeometryInfo info = item3.Info;
			Element element = item3.Element;
			_ = info.transform;
			if (DimBeamCenter && element is FamilyInstance familyInstance)
			{
				try
				{
					XYZ xYZ = xyz_0.Normalize();
					double num = Math.Abs(xYZ.DotProduct(XYZ.BasisX));
					double num2 = Math.Abs(xYZ.DotProduct(XYZ.BasisY));
					if (num <= num2)
					{
						IList<Reference> references = familyInstance.GetReferences(FamilyInstanceReferenceType.CenterLeftRight);
						if (references != null && references.Count > 0)
						{
							referenceArray_0.Append(references[0]);
						}
					}
					else
					{
						IList<Reference> references2 = familyInstance.GetReferences(FamilyInstanceReferenceType.CenterFrontBack);
						if (references2 != null && references2.Count > 0)
						{
							referenceArray_0.Append(references2[0]);
						}
					}
				}
				catch
				{
				}
			}
			if (!DimBeamLeftEdge && !DimBeamRightEdge)
			{
				continue;
			}
			try
			{
				Options options = new Options
				{
					ComputeReferences = true,
					View = (View)nj8HL1wOgUw
				};
				GeometryElement geometryElement = element.get_Geometry(options);
				if (!(geometryElement != null))
				{
					continue;
				}
				List<(Reference, double)> list = new List<(Reference, double)>();
				foreach (GeometryObject item4 in geometryElement)
				{
					if (!(item4 is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face.Reference != null)
						{
							XYZ xYZ2 = face.ComputeNormal(new UV(0.5, 0.5));
							if (Math.Abs(xYZ2.Z) < 0.0001 && Math.Abs(xYZ2.DotProduct(xyz_0)) > 0.9999)
							{
								double num3 = face.Evaluate(new UV(0.5, 0.5)).DotProduct(xyz_0);
								list.Add((face.Reference, num3));
								hashSet.Add(Math.Round(num3, 4));
							}
						}
					}
				}
				if (list.Count < 2)
				{
					if (list.Count == 1)
					{
						double JKoZUoK5yL6 = Math.Round(list[0].Item2, 4);
						if (!hashSet2.Any((double p) => Math.Abs(p - JKoZUoK5yL6) < 0.01) && (DimBeamLeftEdge || DimBeamRightEdge))
						{
							referenceArray_0.Append(list[0].Item1);
							hashSet2.Add(JKoZUoK5yL6);
						}
					}
					continue;
				}
				list.Sort(((Reference reference, double position) a, (Reference reference, double position) b) => a.position.CompareTo(b.position));
				double item = list.First().Item2;
				double item2 = list.Last().Item2;
				double sQYZUKBaWDw = Math.Round(item, 4);
				double vWNZUEZLVY4 = Math.Round(item2, 4);
				if (DimBeamLeftEdge && !hashSet2.Any((double p) => Math.Abs(p - sQYZUKBaWDw) < 0.01))
				{
					referenceArray_0.Append(list.First().Item1);
					hashSet2.Add(sQYZUKBaWDw);
				}
				if (DimBeamRightEdge && !hashSet2.Any((double p) => Math.Abs(p - vWNZUEZLVY4) < 0.01))
				{
					referenceArray_0.Append(list.Last().Item1);
					hashSet2.Add(vWNZUEZLVY4);
				}
			}
			catch
			{
				if (DimBeamLeftEdge && info.LeftFace != null && info.LeftFace.Reference != null)
				{
					try
					{
						if (dXkHLuKmEFI.GetElement(info.LeftFace.Reference.ElementId) != null)
						{
							double value = info.LeftFace.Origin.DotProduct(xyz_0);
							double yL8ZUA5lfi9 = Math.Round(value, 4);
							if (!hashSet2.Any((double p) => Math.Abs(p - yL8ZUA5lfi9) < 0.01))
							{
								referenceArray_0.Append(info.LeftFace.Reference);
								hashSet2.Add(yL8ZUA5lfi9);
								hashSet.Add(yL8ZUA5lfi9);
							}
						}
					}
					catch
					{
					}
				}
				if (!DimBeamRightEdge || !(info.RightFace != null) || info.RightFace.Reference == null)
				{
					continue;
				}
				try
				{
					if (dXkHLuKmEFI.GetElement(info.RightFace.Reference.ElementId) != null)
					{
						double value2 = info.RightFace.Origin.DotProduct(xyz_0);
						double Oh6ZUYFO5ch = Math.Round(value2, 4);
						if (!hashSet2.Any((double p) => Math.Abs(p - Oh6ZUYFO5ch) < 0.01))
						{
							referenceArray_0.Append(info.RightFace.Reference);
							hashSet2.Add(Oh6ZUYFO5ch);
							hashSet.Add(Oh6ZUYFO5ch);
						}
					}
				}
				catch
				{
				}
			}
		}
		if (!DimAxis || list_2.Count <= 0)
		{
			return;
		}
		foreach (Grid item5 in list_2)
		{
			try
			{
				Line line = gVqHLJ7P28G(item5);
				if (!(line != null))
				{
					referenceArray_0.Append(new Reference(item5));
					continue;
				}
				double value3 = line.GetEndPoint(0).DotProduct(xyz_0);
				double cPsZUtfc0gF = Math.Round(value3, 4);
				bool flag = hashSet.Any((double beamPos) => Math.Abs(beamPos - cPsZUtfc0gF) < 0.01);
				bool flag2 = hashSet2.Any((double p) => Math.Abs(p - cPsZUtfc0gF) < 0.01);
				if (!flag && !flag2)
				{
					referenceArray_0.Append(new Reference(item5));
					hashSet2.Add(cPsZUtfc0gF);
				}
			}
			catch
			{
			}
		}
	}

	private void DJsHLRlYlxE(List<Floor> list_1, ReferenceArray referenceArray_0, XYZ xyz_0, BoundingBoxXYZ boundingBoxXYZ_0, List<Grid> list_2, bool bool_20)
	{
		List<(Reference, double)> list = new List<(Reference, double)>();
		Options options = new Options
		{
			ComputeReferences = true,
			View = (View)nj8HL1wOgUw
		};
		foreach (Floor item4 in list_1)
		{
			try
			{
				GeometryElement geometryElement = ((Element)item4).get_Geometry(options);
				if (geometryElement == null)
				{
					continue;
				}
				foreach (GeometryObject item5 in geometryElement)
				{
					if (!(item5 is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Edge edge in solid.Edges)
					{
						Reference reference = edge.Reference;
						if (reference == null)
						{
							continue;
						}
						Curve curve = edge.AsCurve();
						if (!(curve is Line line))
						{
							if (!(curve is Arc arc))
							{
								continue;
							}
							XYZ xYZ = (arc.GetEndPoint(1) - arc.GetEndPoint(0)).Normalize();
							if (!xYZ.IsZeroLength() && Math.Abs(xYZ.DotProduct(xyz_0)) < 0.0001)
							{
								XYZ endPoint = arc.GetEndPoint(0);
								XYZ endPoint2 = arc.GetEndPoint(1);
								bool flag = true;
								if (boundingBoxXYZ_0 != null)
								{
									flag = dN3HLf0weuN(endPoint, boundingBoxXYZ_0) || dN3HLf0weuN(endPoint2, boundingBoxXYZ_0);
								}
								if (flag)
								{
									double item = arc.GetEndPoint(0).DotProduct(xyz_0);
									list.Add((reference, item));
								}
							}
							continue;
						}
						XYZ xYZ2 = (line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize();
						if (!xYZ2.IsZeroLength() && Math.Abs(xYZ2.DotProduct(xyz_0)) < 0.0001)
						{
							XYZ endPoint3 = line.GetEndPoint(0);
							XYZ endPoint4 = line.GetEndPoint(1);
							bool flag2 = true;
							if (boundingBoxXYZ_0 != null)
							{
								flag2 = dN3HLf0weuN(endPoint3, boundingBoxXYZ_0) || dN3HLf0weuN(endPoint4, boundingBoxXYZ_0) || C91HLIalELC(line, boundingBoxXYZ_0);
							}
							if (flag2)
							{
								double item2 = line.GetEndPoint(0).DotProduct(xyz_0);
								list.Add((reference, item2));
							}
						}
					}
				}
			}
			catch
			{
			}
		}
		if (list.Count > 0)
		{
			list.Sort(((Reference reference, double position) a, (Reference reference, double position) b) => a.position.CompareTo(b.position));
			List<(Reference, double)> list2 = new List<(Reference, double)> { list[0] };
			for (int num = 1; num < list.Count; num++)
			{
				if (!(Math.Abs(list[num].Item2 - list2[list2.Count - 1].Item2) <= 0.01))
				{
					list2.Add(list[num]);
				}
			}
			foreach (var item6 in list2)
			{
				Reference item3 = item6.Item1;
				referenceArray_0.Append(item3);
			}
		}
		if (!DimAxis || bool_20 || list_2.Count <= 0)
		{
			return;
		}
		foreach (Grid item7 in list_2)
		{
			referenceArray_0.Append(new Reference(item7));
		}
	}

	private Line gVqHLJ7P28G(Grid grid_0)
	{
		if (grid_0 != null)
		{
			new Options
			{
				View = (View)nj8HL1wOgUw,
				ComputeReferences = true,
				IncludeNonVisibleObjects = true
			};
			IList<Curve> curvesInView = grid_0.GetCurvesInView(DatumExtentType.ViewSpecific, (View)nj8HL1wOgUw);
			int index = 0;
			if (curvesInView != null && curvesInView.Count > 0)
			{
				double num = -1.0;
				for (int i = 0; i < curvesInView.Count; i++)
				{
					if (curvesInView[i] is Line { Length: var length } && !(length <= num))
					{
						num = length;
						index = i;
					}
				}
				if (curvesInView[index] is Line result)
				{
					return result;
				}
			}
			if (!(grid_0.Curve is Line result2))
			{
				return null;
			}
			return result2;
		}
		return null;
	}

	private void nmOHLDIxR98(List<BeamGeometryEntry> list_1, List<Grid> list_2, XYZ xyz_0, XYZ xyz_1)
	{
		SimplePlane simplePlane2 = ((View)nj8HL1wOgUw).yLJndcTeV0Z();
		if (simplePlane2 == null)
		{
			return;
		}
		XYZ xYZ = xyz_0.eHpndf32whA(simplePlane2);
		if (xYZ == null)
		{
			return;
		}
		ReferenceArray referenceArray = new ReferenceArray();
		HashSet<double> hashSet = new HashSet<double>();
		HashSet<double> hashSet2 = new HashSet<double>();
		foreach (BeamGeometryEntry item3 in list_1)
		{
			BeamGeometryInfo info = item3.Info;
			Element element = item3.Element;
			_ = info.transform;
			if (DimBeamCenter && element is FamilyInstance familyInstance)
			{
				try
				{
					IList<Reference> references = familyInstance.GetReferences(FamilyInstanceReferenceType.CenterLeftRight);
					if (references != null && references.Count > 0)
					{
						referenceArray.Append(references[0]);
					}
				}
				catch
				{
				}
			}
			if (!DimBeamLeftEdge && !DimBeamRightEdge)
			{
				continue;
			}
			try
			{
				Options options = new Options
				{
					ComputeReferences = true,
					View = (View)nj8HL1wOgUw
				};
				GeometryElement geometryElement = element.get_Geometry(options);
				if (!(geometryElement != null))
				{
					continue;
				}
				List<(Reference, double)> list = new List<(Reference, double)>();
				foreach (GeometryObject item4 in geometryElement)
				{
					if (!(item4 is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face.Reference != null)
						{
							XYZ xYZ2 = face.ComputeNormal(new UV(0.5, 0.5));
							if (Math.Abs(xYZ2.Z) < 0.0001 && Math.Abs(xYZ2.DotProduct(xyz_1)) > 0.9999)
							{
								double num = face.Evaluate(new UV(0.5, 0.5)).DotProduct(xyz_1);
								list.Add((face.Reference, num));
								hashSet.Add(Math.Round(num, 4));
							}
						}
					}
				}
				if (list.Count < 2)
				{
					if (list.Count == 1)
					{
						double FCUZLUZhIxS = Math.Round(list[0].Item2, 4);
						if (!hashSet2.Any((double p) => Math.Abs(p - FCUZLUZhIxS) < 0.01) && (DimBeamLeftEdge || DimBeamRightEdge))
						{
							referenceArray.Append(list[0].Item1);
							hashSet2.Add(FCUZLUZhIxS);
						}
					}
					continue;
				}
				list.Sort(((Reference reference, double position) a, (Reference reference, double position) b) => a.position.CompareTo(b.position));
				double item = list.First().Item2;
				double item2 = list.Last().Item2;
				double Vo7ZLnQ6qN0 = Math.Round(item, 4);
				double AuuZLsAAt73 = Math.Round(item2, 4);
				if (DimBeamLeftEdge && !hashSet2.Any((double p) => Math.Abs(p - Vo7ZLnQ6qN0) < 0.01))
				{
					referenceArray.Append(list.First().Item1);
					hashSet2.Add(Vo7ZLnQ6qN0);
				}
				if (DimBeamRightEdge && !hashSet2.Any((double p) => Math.Abs(p - AuuZLsAAt73) < 0.01))
				{
					referenceArray.Append(list.Last().Item1);
					hashSet2.Add(AuuZLsAAt73);
				}
			}
			catch
			{
				if (DimBeamLeftEdge && info.LeftFace != null && info.LeftFace.Reference != null)
				{
					try
					{
						if (dXkHLuKmEFI.GetElement(info.LeftFace.Reference.ElementId) != null)
						{
							double value = info.LeftFace.Origin.DotProduct(xyz_1);
							double slWZLCtdOPy = Math.Round(value, 4);
							if (!hashSet2.Any((double p) => Math.Abs(p - slWZLCtdOPy) < 0.01))
							{
								referenceArray.Append(info.LeftFace.Reference);
								hashSet2.Add(slWZLCtdOPy);
								hashSet.Add(slWZLCtdOPy);
							}
						}
					}
					catch
					{
					}
				}
				if (!DimBeamRightEdge || !(info.RightFace != null) || info.RightFace.Reference == null)
				{
					continue;
				}
				try
				{
					if (dXkHLuKmEFI.GetElement(info.RightFace.Reference.ElementId) != null)
					{
						double value2 = info.RightFace.Origin.DotProduct(xyz_1);
						double rCCZLedFgwU = Math.Round(value2, 4);
						if (!hashSet2.Any((double p) => Math.Abs(p - rCCZLedFgwU) < 0.01))
						{
							referenceArray.Append(info.RightFace.Reference);
							hashSet2.Add(rCCZLedFgwU);
							hashSet.Add(rCCZLedFgwU);
						}
					}
				}
				catch
				{
				}
			}
		}
		if (DimAxis)
		{
			foreach (Grid item5 in list_2)
			{
				try
				{
					Line line = gVqHLJ7P28G(item5);
					if (!(line != null))
					{
						referenceArray.Append(new Reference(item5));
						continue;
					}
					double value3 = line.GetEndPoint(0).DotProduct(xyz_1);
					double cpSZL9tYA8N = Math.Round(value3, 4);
					bool flag = hashSet.Any((double beamPos) => Math.Abs(beamPos - cpSZL9tYA8N) < 0.01);
					bool flag2 = hashSet2.Any((double p) => Math.Abs(p - cpSZL9tYA8N) < 0.01);
					if (!flag && !flag2)
					{
						referenceArray.Append(new Reference(item5));
						hashSet2.Add(cpSZL9tYA8N);
					}
				}
				catch
				{
				}
			}
		}
		ReferenceArray referenceArray2 = P3SHLTWr7Th(referenceArray, xyz_1);
		if (referenceArray2.Size <= 1)
		{
			return;
		}
		Line line2 = Line.CreateBound(xYZ - xyz_1 * 100.0, xYZ + xyz_1 * 100.0);
		Dimension dimension = null;
		dimension = ((!(SelectDimType?.Name == "<None>") && SelectDimType != null) ? dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, referenceArray2, SelectDimType.Dim) : dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, referenceArray2));
		if (!AutoMoveSmallDimText || dimension == null)
		{
			return;
		}
		try
		{
			new DimensionTextOffsetHelper(dimension, TextOffsetFactor).B1Bsn6xX9ev(TextMoveThreshold);
		}
		catch
		{
		}
	}

	private void X10HLbZNkE1(List<BeamGeometryEntry> list_1, List<Grid> list_2, XYZ xyz_0, XYZ xyz_1)
	{
		SimplePlane simplePlane2 = ((View)nj8HL1wOgUw).yLJndcTeV0Z();
		if (simplePlane2 == null)
		{
			return;
		}
		XYZ xYZ = xyz_0.eHpndf32whA(simplePlane2);
		if (xYZ == null)
		{
			return;
		}
		ReferenceArray referenceArray = new ReferenceArray();
		HashSet<double> hashSet = new HashSet<double>();
		HashSet<double> hashSet2 = new HashSet<double>();
		foreach (BeamGeometryEntry item3 in list_1)
		{
			BeamGeometryInfo info = item3.Info;
			Element element = item3.Element;
			_ = info.transform;
			if (DimBeamCenter && element is FamilyInstance familyInstance)
			{
				try
				{
					IList<Reference> references = familyInstance.GetReferences(FamilyInstanceReferenceType.CenterFrontBack);
					if (references != null && references.Count > 0)
					{
						referenceArray.Append(references[0]);
					}
				}
				catch
				{
				}
			}
			if (!DimBeamLeftEdge && !DimBeamRightEdge)
			{
				continue;
			}
			try
			{
				Options options = new Options
				{
					ComputeReferences = true,
					View = (View)nj8HL1wOgUw
				};
				GeometryElement geometryElement = element.get_Geometry(options);
				if (!(geometryElement != null))
				{
					continue;
				}
				List<(Reference, double)> list = new List<(Reference, double)>();
				foreach (GeometryObject item4 in geometryElement)
				{
					if (!(item4 is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face.Reference != null)
						{
							XYZ xYZ2 = face.ComputeNormal(new UV(0.5, 0.5));
							if (Math.Abs(xYZ2.Z) < 0.0001 && Math.Abs(xYZ2.DotProduct(xyz_1)) > 0.9999)
							{
								double num = face.Evaluate(new UV(0.5, 0.5)).DotProduct(xyz_1);
								list.Add((face.Reference, num));
								hashSet.Add(Math.Round(num, 4));
							}
						}
					}
				}
				if (list.Count < 2)
				{
					if (list.Count == 1)
					{
						double sGbZLTdn2Mb = Math.Round(list[0].Item2, 4);
						if (!hashSet2.Any((double p) => Math.Abs(p - sGbZLTdn2Mb) < 0.01) && (DimBeamLeftEdge || DimBeamRightEdge))
						{
							referenceArray.Append(list[0].Item1);
							hashSet2.Add(sGbZLTdn2Mb);
						}
					}
					continue;
				}
				list.Sort(((Reference reference, double position) a, (Reference reference, double position) b) => a.position.CompareTo(b.position));
				double item = list.First().Item2;
				double item2 = list.Last().Item2;
				double WgKZLjRmcAn = Math.Round(item, 4);
				double jmWZLN8MDm6 = Math.Round(item2, 4);
				if (DimBeamLeftEdge && !hashSet2.Any((double p) => Math.Abs(p - WgKZLjRmcAn) < 0.01))
				{
					referenceArray.Append(list.First().Item1);
					hashSet2.Add(WgKZLjRmcAn);
				}
				if (DimBeamRightEdge && !hashSet2.Any((double p) => Math.Abs(p - jmWZLN8MDm6) < 0.01))
				{
					referenceArray.Append(list.Last().Item1);
					hashSet2.Add(jmWZLN8MDm6);
				}
			}
			catch
			{
				if (DimBeamLeftEdge && info.LeftFace != null && info.LeftFace.Reference != null)
				{
					try
					{
						if (dXkHLuKmEFI.GetElement(info.LeftFace.Reference.ElementId) != null)
						{
							double value = info.LeftFace.Origin.DotProduct(xyz_1);
							double Lk2ZLZ2J8Wf = Math.Round(value, 4);
							if (!hashSet2.Any((double p) => Math.Abs(p - Lk2ZLZ2J8Wf) < 0.01))
							{
								referenceArray.Append(info.LeftFace.Reference);
								hashSet2.Add(Lk2ZLZ2J8Wf);
								hashSet.Add(Lk2ZLZ2J8Wf);
							}
						}
					}
					catch
					{
					}
				}
				if (!DimBeamRightEdge || !(info.RightFace != null) || info.RightFace.Reference == null)
				{
					continue;
				}
				try
				{
					if (dXkHLuKmEFI.GetElement(info.RightFace.Reference.ElementId) != null)
					{
						double value2 = info.RightFace.Origin.DotProduct(xyz_1);
						double zxnZLRdIEPx = Math.Round(value2, 4);
						if (!hashSet2.Any((double p) => Math.Abs(p - zxnZLRdIEPx) < 0.01))
						{
							referenceArray.Append(info.RightFace.Reference);
							hashSet2.Add(zxnZLRdIEPx);
							hashSet.Add(zxnZLRdIEPx);
						}
					}
				}
				catch
				{
				}
			}
		}
		if (DimAxis)
		{
			foreach (Grid item5 in list_2)
			{
				try
				{
					if (!(item5.Curve is Line line))
					{
						referenceArray.Append(new Reference(item5));
						continue;
					}
					double value3 = line.GetEndPoint(0).DotProduct(xyz_1);
					double qJuZLbeDSNQ = Math.Round(value3, 4);
					bool flag = hashSet.Any((double beamPos) => Math.Abs(beamPos - qJuZLbeDSNQ) < 0.01);
					bool flag2 = hashSet2.Any((double p) => Math.Abs(p - qJuZLbeDSNQ) < 0.01);
					if (!flag && !flag2)
					{
						referenceArray.Append(new Reference(item5));
						hashSet2.Add(qJuZLbeDSNQ);
					}
				}
				catch
				{
				}
			}
		}
		ReferenceArray referenceArray2 = P3SHLTWr7Th(referenceArray, xyz_1);
		if (referenceArray2.Size <= 1)
		{
			return;
		}
		Line line2 = Line.CreateBound(xYZ - xyz_1 * 100.0, xYZ + xyz_1 * 100.0);
		Dimension dimension = null;
		dimension = ((!(SelectDimType?.Name == "<None>") && SelectDimType != null) ? dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, referenceArray2, SelectDimType.Dim) : dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, referenceArray2));
		if (!AutoMoveSmallDimText || dimension == null)
		{
			return;
		}
		try
		{
			new DimensionTextOffsetHelper(dimension, TextOffsetFactor).B1Bsn6xX9ev(TextMoveThreshold);
		}
		catch
		{
		}
	}

	private void FFuHLvWR0oC(List<Floor> list_1, List<Grid> list_2, XYZ xyz_0, XYZ xyz_1, BoundingBoxXYZ boundingBoxXYZ_0 = null)
	{
		SimplePlane simplePlane2 = ((View)nj8HL1wOgUw).yLJndcTeV0Z();
		if (simplePlane2 == null)
		{
			return;
		}
		XYZ xYZ = xyz_0.eHpndf32whA(simplePlane2);
		if (xYZ == null)
		{
			return;
		}
		List<(Reference, double)> list = new List<(Reference, double)>();
		Options options = new Options
		{
			ComputeReferences = true,
			View = (View)nj8HL1wOgUw
		};
		foreach (Floor item4 in list_1)
		{
			try
			{
				GeometryElement geometryElement = ((Element)item4).get_Geometry(options);
				if (geometryElement == null)
				{
					continue;
				}
				foreach (GeometryObject item5 in geometryElement)
				{
					if (!(item5 is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Edge edge in solid.Edges)
					{
						Reference reference = edge.Reference;
						if (reference == null)
						{
							continue;
						}
						Curve curve = edge.AsCurve();
						if (!(curve is Line line))
						{
							if (!(curve is Arc arc))
							{
								continue;
							}
							XYZ xYZ2 = (arc.GetEndPoint(1) - arc.GetEndPoint(0)).Normalize();
							if (!xYZ2.IsZeroLength() && Math.Abs(xYZ2.DotProduct(xyz_1)) < 0.0001)
							{
								XYZ endPoint = arc.GetEndPoint(0);
								XYZ endPoint2 = arc.GetEndPoint(1);
								bool flag = true;
								if (boundingBoxXYZ_0 != null)
								{
									flag = dN3HLf0weuN(endPoint, boundingBoxXYZ_0) || dN3HLf0weuN(endPoint2, boundingBoxXYZ_0);
								}
								if (flag)
								{
									double item = arc.GetEndPoint(0).DotProduct(xyz_1);
									list.Add((reference, item));
								}
							}
							continue;
						}
						XYZ xYZ3 = (line.GetEndPoint(1) - line.GetEndPoint(0)).Normalize();
						if (!xYZ3.IsZeroLength() && Math.Abs(xYZ3.DotProduct(xyz_1)) < 0.0001)
						{
							XYZ endPoint3 = line.GetEndPoint(0);
							XYZ endPoint4 = line.GetEndPoint(1);
							bool flag2 = true;
							if (boundingBoxXYZ_0 != null)
							{
								flag2 = dN3HLf0weuN(endPoint3, boundingBoxXYZ_0) || dN3HLf0weuN(endPoint4, boundingBoxXYZ_0) || C91HLIalELC(line, boundingBoxXYZ_0);
							}
							if (flag2)
							{
								double item2 = line.GetEndPoint(0).DotProduct(xyz_1);
								list.Add((reference, item2));
							}
						}
					}
				}
			}
			catch
			{
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		list.Sort(((Reference reference, double position) a, (Reference reference, double position) b) => a.position.CompareTo(b.position));
		List<(Reference, double)> list2 = new List<(Reference, double)> { list[0] };
		for (int num = 1; num < list.Count; num++)
		{
			if (!(Math.Abs(list[num].Item2 - list2[list2.Count - 1].Item2) <= 0.01))
			{
				list2.Add(list[num]);
			}
		}
		ReferenceArray referenceArray = new ReferenceArray();
		foreach (var item6 in list2)
		{
			Reference item3 = item6.Item1;
			referenceArray.Append(item3);
		}
		if (DimAxis && list_2.Count > 0)
		{
			foreach (Grid item7 in list_2)
			{
				referenceArray.Append(new Reference(item7));
			}
		}
		ReferenceArray referenceArray2 = P3SHLTWr7Th(referenceArray, xyz_1);
		if (referenceArray2.Size <= 1)
		{
			return;
		}
		Line line2 = Line.CreateBound(xYZ - xyz_1 * 100.0, xYZ + xyz_1 * 100.0);
		Dimension dimension = null;
		dimension = ((!(SelectDimType?.Name == "<None>") && SelectDimType != null) ? dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, referenceArray2, SelectDimType.Dim) : dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, referenceArray2));
		if (!AutoMoveSmallDimText || dimension == null)
		{
			return;
		}
		try
		{
			new DimensionTextOffsetHelper(dimension, TextOffsetFactor).cESsnwsaX1d();
		}
		catch
		{
		}
	}

	private void Tw3HLBXPfyA(List<Element> list_1, XYZ xyz_0, XYZ xyz_1)
	{
		List<Element> list = list_1.Where((Element x) =>
		{
			if (x.Category == null)
			{
				return false;
			}
			return x.Category.Id.bqynAg4Pog4() == -2000151 || x.Name.ToLower().Contains("opening") || x.Name.ToLower().Contains("lỗ");
		}).ToList();
		if (list.Count == 0)
		{
			return;
		}
		SimplePlane simplePlane2 = ((View)nj8HL1wOgUw).yLJndcTeV0Z();
		if (simplePlane2 == null)
		{
			return;
		}
		XYZ xYZ = xyz_0.eHpndf32whA(simplePlane2);
		if (xYZ == null)
		{
			return;
		}
		ReferenceArray referenceArray = new ReferenceArray();
		foreach (Element item in list)
		{
			try
			{
				Options options = new Options
				{
					View = (View)nj8HL1wOgUw,
					ComputeReferences = true
				};
				GeometryElement geometryElement = item.get_Geometry(options);
				if (geometryElement == null)
				{
					continue;
				}
				foreach (GeometryObject item2 in geometryElement)
				{
					if (!(item2 is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace { Reference: not null } planarFace && Math.Abs(planarFace.FaceNormal.Z) < 0.1)
						{
							referenceArray.Append(planarFace.Reference);
						}
					}
				}
			}
			catch
			{
			}
		}
		ReferenceArray referenceArray2 = P3SHLTWr7Th(referenceArray, xyz_1);
		if (referenceArray2.Size <= 1)
		{
			return;
		}
		Line line = Line.CreateBound(xYZ - xyz_1 * 100.0, xYZ + xyz_1 * 100.0);
		Dimension dimension = null;
		dimension = ((!(SelectDimType?.Name == "<None>") && SelectDimType != null) ? dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray2, SelectDimType.Dim) : dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray2));
		if (!AutoMoveSmallDimText || dimension == null)
		{
			return;
		}
		try
		{
			new DimensionTextOffsetHelper(dimension, TextOffsetFactor).B1Bsn6xX9ev(TextMoveThreshold);
		}
		catch
		{
		}
	}

	private void M9BHLGJ0kd1(List<BeamGeometryInfo> list_1, List<Grid> list_2)
	{
		bool flag = ((!DimBeam) ? Right : DimBeamRightEdge);
		bool flag2 = ((!DimBeam) ? Left : DimBeamLeftEdge);
		bool flag3 = DimBeam && DimBeamCenter;
		if (flag | flag2 | flag3)
		{
			GxPHLhDofsk(list_1, list_2, flag3);
		}
	}

	private void GxPHLhDofsk(List<BeamGeometryInfo> list_1, List<Grid> list_2, bool bool_20 = false)
	{
		ReferenceArray referenceArray = new ReferenceArray();
		List<BeamGeometryInfo> list = list_1.OrderByDescending((BeamGeometryInfo x) => x.XMax).eJknA5rUl9i((BeamGeometryInfo x) => x.YMin.sfunASuj1ym()).eJknA5rUl9i((BeamGeometryInfo x) => x.TopFace.Origin.Y.sfunASuj1ym())
			.eJknA5rUl9i((BeamGeometryInfo x) => x.BotFace.Origin.Y.sfunASuj1ym())
			.ToList();
		if (list.Count == 0)
		{
			return;
		}
		double num = list.OrderByDescending((BeamGeometryInfo x) => x.XMax).FirstOrDefault().XMax + BeammToDim.UkxndTOb2wG();
		Line line = XYZ.Zero.gNyndPZbfJc(num).JgmndNl868s(XYZ.BasisY);
		double num2 = double.MaxValue;
		Reference reference = null;
		double num3 = double.MinValue;
		Reference reference2 = null;
		HashSet<double> hashSet = new HashSet<double>();
		foreach (BeamGeometryInfo item in list)
		{
			Transform transform = item.transform;
			if (bool_20 && item.BeamCurve != null)
			{
				_ = (item.BeamCurve.GetEndPoint(0) + item.BeamCurve.GetEndPoint(1)) / 2.0;
			}
			double YcQZLwL7RSK = transform.OfPoint(item.TopFace.Origin).Y.sfunASuj1ym();
			bool flag = list_2.All((Grid x) =>
			{
				Line obj = x.Curve as Line;
				return (object)obj == null || obj.GetEndPoint(0).Y.sfunASuj1ym() != YcQZLwL7RSK;
			});
			bool flag2 = hashSet.Any((double p) => Math.Abs(p - YcQZLwL7RSK) < 0.01);
			if (flag && !flag2 && ((!DimBeam) ? RightOrTop : DimBeamRightEdge))
			{
				referenceArray.Append(item.TopFace.Reference);
				hashSet.Add(YcQZLwL7RSK);
				double y = item.TopFace.Origin.Y;
				if (!(y >= num2))
				{
					num2 = y;
					reference = item.TopFace.Reference;
				}
				if (y > num3)
				{
					num3 = y;
					reference2 = item.TopFace.Reference;
				}
			}
			double NyCZLQ7hfCj = transform.OfPoint(item.BotFace.Origin).Y.sfunASuj1ym();
			bool flag3 = list_2.All((Grid x) =>
			{
				Line obj = x.Curve as Line;
				return (object)obj == null || obj.GetEndPoint(0).Y.sfunASuj1ym() != NyCZLQ7hfCj;
			});
			bool flag4 = hashSet.Any((double p) => Math.Abs(p - NyCZLQ7hfCj) < 0.01);
			if (flag3 && !flag4 && ((!DimBeam) ? LeftOrBot : DimBeamLeftEdge))
			{
				referenceArray.Append(item.BotFace.Reference);
				hashSet.Add(NyCZLQ7hfCj);
				double y2 = item.BotFace.Origin.Y;
				if (!(y2 >= num2))
				{
					num2 = y2;
					reference = item.BotFace.Reference;
				}
				if (y2 > num3)
				{
					num3 = y2;
					reference2 = item.BotFace.Reference;
				}
			}
		}
		foreach (Grid item2 in list_2)
		{
			double num4 = (item2.Curve as Line)?.GetEndPoint(0).Y ?? 0.0;
			double SEEZLrdOUA0 = Math.Round(num4, 4);
			if (!hashSet.Any((double p) => Math.Abs(p - SEEZLrdOUA0) < 0.01))
			{
				referenceArray.Append(new Reference(item2));
				hashSet.Add(SEEZLrdOUA0);
			}
			if (!(num4 >= num2))
			{
				num2 = num4;
				reference = new Reference(item2);
			}
			if (num4 > num3)
			{
				num3 = num4;
				reference2 = new Reference(item2);
			}
		}
		if (referenceArray.Size > 1)
		{
			if (SelectDimType?.Name == "<None>" || SelectDimType == null)
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray);
			}
			else
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray, SelectDimType.Dim);
			}
		}
		double num5 = 0.0;
		if (!DimGrid)
		{
			num5 = num + KC2Dim.UkxndTOb2wG();
		}
		else
		{
			ReferenceArray egWZL01JK8M = new ReferenceArray();
			list_2.ForEach((Grid x) =>
			{
				egWZL01JK8M.Append(new Reference(x));
			});
			double num6 = num + KC2Dim.UkxndTOb2wG();
			Line line2 = XYZ.Zero.gNyndPZbfJc(num6).JgmndNl868s(XYZ.BasisY);
			if (egWZL01JK8M.Size > 1)
			{
				if (SelectDimType?.Name == "<None>" || SelectDimType == null)
				{
					dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, egWZL01JK8M);
				}
				else
				{
					dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, egWZL01JK8M, SelectDimType.Dim);
				}
			}
			num5 = num6 + KC2Dim.UkxndTOb2wG();
		}
		if (DimTotal && reference != null && reference2 != null)
		{
			Line line3 = XYZ.Zero.gNyndPZbfJc(num5).JgmndNl868s(XYZ.BasisY);
			ReferenceArray referenceArray2 = new ReferenceArray();
			referenceArray2.Append(reference);
			referenceArray2.Append(reference2);
			if (!(SelectDimType?.Name == "<None>") && SelectDimType != null)
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line3, referenceArray2, SelectDimType.Dim);
			}
			else
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line3, referenceArray2);
			}
		}
	}

	private void ua5HLwitkGO(List<BeamGeometryInfo> list_1, List<Grid> list_2, bool bool_20 = false)
	{
		ReferenceArray referenceArray = new ReferenceArray();
		List<BeamGeometryInfo> list = list_1.OrderBy((BeamGeometryInfo x) => x.XMin).eJknA5rUl9i((BeamGeometryInfo x) => x.TopFace.Origin.Y.sfunASuj1ym()).eJknA5rUl9i((BeamGeometryInfo x) => x.BotFace.Origin.Y.sfunASuj1ym())
			.ToList();
		if (list.Count == 0)
		{
			return;
		}
		double num = list_1.OrderBy((BeamGeometryInfo x) => x.XMin).FirstOrDefault().XMin - BeammToDim.UkxndTOb2wG();
		double num2 = num - KC2Dim.UkxndTOb2wG();
		Line line = XYZ.Zero.gNyndPZbfJc(num).JgmndNl868s(XYZ.BasisY);
		double num3 = double.MaxValue;
		Reference reference = null;
		Reference reference2 = null;
		double num4 = double.MinValue;
		HashSet<double> hashSet = new HashSet<double>();
		foreach (BeamGeometryInfo item in list)
		{
			Transform transform = item.transform;
			if (bool_20)
			{
				_ = item.BeamCurve != null;
			}
			double jNsZLSvdWiI = transform.OfPoint(item.TopFace.Origin).Y.sfunASuj1ym();
			bool flag = list_2.All((Grid x) =>
			{
				Line obj = x.Curve as Line;
				return (object)obj == null || obj.GetEndPoint(0).Y.sfunASuj1ym() != jNsZLSvdWiI;
			});
			bool flag2 = hashSet.Any((double p) => Math.Abs(p - jNsZLSvdWiI) < 0.01);
			if (flag && !flag2 && ((!DimBeam) ? RightOrTop : DimBeamRightEdge))
			{
				referenceArray.Append(item.TopFace.Reference);
				hashSet.Add(jNsZLSvdWiI);
				double y = item.TopFace.Origin.Y;
				if (!(y >= num3))
				{
					num3 = y;
					reference = item.TopFace.Reference;
				}
				if (y > num4)
				{
					num4 = y;
					reference2 = item.TopFace.Reference;
				}
			}
			double wvUZLW6itrH = transform.OfPoint(item.BotFace.Origin).Y.sfunASuj1ym();
			bool flag3 = list_2.All((Grid x) =>
			{
				Line obj = x.Curve as Line;
				return (object)obj == null || obj.GetEndPoint(0).Y.sfunASuj1ym() != wvUZLW6itrH;
			});
			bool flag4 = hashSet.Any((double p) => Math.Abs(p - wvUZLW6itrH) < 0.01);
			if (flag3 && !flag4 && ((!DimBeam) ? LeftOrBot : DimBeamLeftEdge))
			{
				referenceArray.Append(item.BotFace.Reference);
				hashSet.Add(wvUZLW6itrH);
				double y2 = item.BotFace.Origin.Y;
				if (!(y2 >= num3))
				{
					num3 = y2;
					reference = item.BotFace.Reference;
				}
				if (y2 > num4)
				{
					num4 = y2;
					reference2 = item.BotFace.Reference;
				}
			}
		}
		foreach (Grid item2 in list_2)
		{
			double num5 = (item2.Curve as Line)?.GetEndPoint(0).Y ?? 0.0;
			double RLiZL56Rk9e = Math.Round(num5, 4);
			if (!hashSet.Any((double p) => Math.Abs(p - RLiZL56Rk9e) < 0.01))
			{
				referenceArray.Append(new Reference(item2));
				hashSet.Add(RLiZL56Rk9e);
			}
			if (!(num5 >= num3))
			{
				num3 = num5;
				reference = new Reference(item2);
			}
			if (num5 > num4)
			{
				num4 = num5;
				reference2 = new Reference(item2);
			}
		}
		if (referenceArray.Size > 1)
		{
			if (SelectDimType?.Name == "<None>" || SelectDimType == null)
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray);
			}
			else
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray, SelectDimType.Dim);
			}
		}
		if (DimGrid)
		{
			double double_ = num - KC2Dim.UkxndTOb2wG();
			Line line2 = XYZ.Zero.gNyndPZbfJc(double_).JgmndNl868s(XYZ.BasisY);
			ReferenceArray J76ZL1FlU9s = new ReferenceArray();
			list_2.ForEach((Grid x) =>
			{
				J76ZL1FlU9s.Append(new Reference(x));
			});
			if (J76ZL1FlU9s.Size > 1)
			{
				if (SelectDimType?.Name == "<None>" || SelectDimType == null)
				{
					dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, J76ZL1FlU9s);
				}
				else
				{
					dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, J76ZL1FlU9s, SelectDimType.Dim);
				}
			}
			num2 -= KC2Dim.UkxndTOb2wG();
		}
		if (DimTotal && reference2 != null && reference != null)
		{
			Line line3 = XYZ.Zero.gNyndPZbfJc(num2).JgmndNl868s(XYZ.BasisY);
			ReferenceArray referenceArray2 = new ReferenceArray();
			referenceArray2.Append(reference);
			referenceArray2.Append(reference2);
			if (!(SelectDimType?.Name == "<None>") && SelectDimType != null)
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line3, referenceArray2, SelectDimType.Dim);
			}
			else
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line3, referenceArray2);
			}
		}
	}

	private void lcIHLQRkMox(List<BeamGeometryInfo> list_1, List<Grid> list_2)
	{
		bool flag = ((!DimBeam) ? Bot : DimBeamLeftEdge);
		bool flag2 = ((!DimBeam) ? Top : DimBeamRightEdge);
		bool flag3 = DimBeam && DimBeamCenter;
		if (flag | flag2 | flag3)
		{
			fqlHL6Epqvj(list_1, list_2, flag3);
		}
	}

	private void fqlHL6Epqvj(List<BeamGeometryInfo> list_1, List<Grid> list_2, bool bool_20 = false)
	{
		ReferenceArray referenceArray = new ReferenceArray();
		List<BeamGeometryInfo> list = list_1.OrderBy((BeamGeometryInfo beamGeometryInfo) => beamGeometryInfo.YMin).eJknA5rUl9i((BeamGeometryInfo beamGeometryInfo) => beamGeometryInfo.LeftFace.Origin.X.sfunASuj1ym()).eJknA5rUl9i((BeamGeometryInfo beamGeometryInfo) => beamGeometryInfo.RightFace.Origin.X.sfunASuj1ym());
		if (!list.Any())
		{
			return;
		}
		double num = list.OrderBy((BeamGeometryInfo beamGeometryInfo) => beamGeometryInfo.YMin).FirstOrDefault().YMin - BeammToDim.UkxndTOb2wG();
		double num2 = num - KC2Dim.UkxndTOb2wG();
		Line line = XYZ.Zero.tenndR2IKY2(num).JgmndNl868s(XYZ.BasisX);
		double num3 = double.MaxValue;
		Reference reference = null;
		double num4 = double.MinValue;
		Reference reference2 = null;
		HashSet<double> hashSet = new HashSet<double>();
		foreach (BeamGeometryInfo item in list)
		{
			Transform transform = item.transform;
			if (bool_20)
			{
				_ = item.BeamCurve != null;
			}
			double htWZLapJmQH = transform.OfPoint(item.LeftFace.Origin).X.sfunASuj1ym();
			bool flag = list_2.All((Grid grid) =>
			{
				Line obj = grid.Curve as Line;
				return (object)obj == null || obj.GetEndPoint(0).X.sfunASuj1ym() != htWZLapJmQH;
			});
			bool flag2 = hashSet.Any((double p) => Math.Abs(p - htWZLapJmQH) < 0.01);
			if (flag && !flag2 && ((!DimBeam) ? LeftOrBot : DimBeamLeftEdge))
			{
				referenceArray.Append(item.LeftFace.Reference);
				hashSet.Add(htWZLapJmQH);
				double x = item.LeftFace.Origin.X;
				if (!(x >= num3))
				{
					num3 = x;
					reference = item.LeftFace.Reference;
				}
				if (x > num4)
				{
					num4 = x;
					reference2 = item.LeftFace.Reference;
				}
			}
			double scpZLKb2m9D = transform.OfPoint(item.RightFace.Origin).X.sfunASuj1ym();
			bool flag3 = list_2.All((Grid grid) =>
			{
				Line obj = grid.Curve as Line;
				return (object)obj == null || obj.GetEndPoint(0).X.sfunASuj1ym() != scpZLKb2m9D;
			});
			bool flag4 = hashSet.Any((double p) => Math.Abs(p - scpZLKb2m9D) < 0.01);
			if (flag3 && !flag4 && ((!DimBeam) ? RightOrTop : DimBeamRightEdge))
			{
				referenceArray.Append(item.RightFace.Reference);
				hashSet.Add(scpZLKb2m9D);
				double x2 = item.RightFace.Origin.X;
				if (!(x2 >= num3))
				{
					num3 = x2;
					reference = item.RightFace.Reference;
				}
				if (x2 > num4)
				{
					num4 = x2;
					reference2 = item.RightFace.Reference;
				}
			}
		}
		foreach (Grid item2 in list_2)
		{
			double num5 = (item2.Curve as Line)?.GetEndPoint(0).X ?? 0.0;
			double MF9ZL4xV5pt = Math.Round(num5, 4);
			if (!hashSet.Any((double p) => Math.Abs(p - MF9ZL4xV5pt) < 0.01))
			{
				referenceArray.Append(new Reference(item2));
				hashSet.Add(MF9ZL4xV5pt);
			}
			if (!(num5 >= num3))
			{
				num3 = num5;
				reference = new Reference(item2);
			}
			if (num5 > num4)
			{
				num4 = num5;
				reference2 = new Reference(item2);
			}
		}
		if (referenceArray.Size <= 1)
		{
			return;
		}
		if (SelectDimType?.Name == "<None>" || SelectDimType == null)
		{
			dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray);
		}
		else
		{
			dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray, SelectDimType.Dim);
		}
		if (DimGrid && list_2.Count > 1)
		{
			double double_ = num - KC2Dim.UkxndTOb2wG();
			Line line2 = XYZ.Zero.tenndR2IKY2(double_).JgmndNl868s(XYZ.BasisX);
			ReferenceArray goNZLkfGvwf = new ReferenceArray();
			list_2.ForEach((Grid element) =>
			{
				goNZLkfGvwf.Append(new Reference(element));
			});
			if (SelectDimType?.Name == "<None>" || SelectDimType == null)
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, goNZLkfGvwf);
			}
			else
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, goNZLkfGvwf, SelectDimType.Dim);
			}
			num2 -= KC2Dim.UkxndTOb2wG();
		}
		if (DimTotal && reference2 != null && reference != null)
		{
			Line line3 = XYZ.Zero.tenndR2IKY2(num2).JgmndNl868s(XYZ.BasisX);
			ReferenceArray referenceArray2 = new ReferenceArray();
			referenceArray2.Append(reference2);
			referenceArray2.Append(reference);
			if (!(SelectDimType?.Name == "<None>") && SelectDimType != null)
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line3, referenceArray2, SelectDimType.Dim);
			}
			else
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line3, referenceArray2);
			}
		}
	}

	private void KL9HLraffog(List<BeamGeometryInfo> list_1, List<Grid> list_2, bool bool_20 = false)
	{
		ReferenceArray referenceArray = new ReferenceArray();
		List<BeamGeometryInfo> list = list_1.OrderByDescending((BeamGeometryInfo beamGeometryInfo) => beamGeometryInfo.YMax).eJknA5rUl9i((BeamGeometryInfo beamGeometryInfo) => beamGeometryInfo.LeftFace.Origin.X.sfunASuj1ym()).eJknA5rUl9i((BeamGeometryInfo beamGeometryInfo) => beamGeometryInfo.RightFace.Origin.X.sfunASuj1ym());
		if (!list.Any())
		{
			return;
		}
		double num = list.OrderByDescending((BeamGeometryInfo beamGeometryInfo) => beamGeometryInfo.YMax).FirstOrDefault().YMax + BeammToDim.UkxndTOb2wG();
		double num2 = double.MaxValue;
		Reference reference = null;
		double num3 = double.MinValue;
		Reference reference2 = null;
		double num4 = num + KC2Dim.UkxndTOb2wG();
		Line line = XYZ.Zero.tenndR2IKY2(num).JgmndNl868s(XYZ.BasisX);
		HashSet<double> hashSet = new HashSet<double>();
		foreach (BeamGeometryInfo item in list)
		{
			Transform transform = item.transform;
			if (bool_20)
			{
				_ = item.BeamCurve != null;
			}
			double Yk8ZLpxuDlI = transform.OfPoint(item.LeftFace.Origin).X.sfunASuj1ym();
			bool flag = list_2.All((Grid grid) =>
			{
				Line obj = grid.Curve as Line;
				return (object)obj == null || obj.GetEndPoint(0).X.sfunASuj1ym() != Yk8ZLpxuDlI;
			});
			bool flag2 = hashSet.Any((double p) => Math.Abs(p - Yk8ZLpxuDlI) < 0.01);
			if (flag && !flag2 && ((!DimBeam) ? LeftOrBot : DimBeamLeftEdge))
			{
				referenceArray.Append(item.LeftFace.Reference);
				hashSet.Add(Yk8ZLpxuDlI);
				double x = item.LeftFace.Origin.X;
				if (!(x >= num2))
				{
					num2 = x;
					reference = item.LeftFace.Reference;
				}
				if (x > num3)
				{
					num3 = x;
					reference2 = item.LeftFace.Reference;
				}
			}
			double noaZLtQpOXA = transform.OfPoint(item.RightFace.Origin).X.sfunASuj1ym();
			bool flag3 = list_2.All((Grid grid) =>
			{
				Line obj = grid.Curve as Line;
				return (object)obj == null || obj.GetEndPoint(0).X.sfunASuj1ym() != noaZLtQpOXA;
			});
			bool flag4 = hashSet.Any((double p) => Math.Abs(p - noaZLtQpOXA) < 0.01);
			if (flag3 && !flag4 && ((!DimBeam) ? RightOrTop : DimBeamRightEdge))
			{
				referenceArray.Append(item.RightFace.Reference);
				hashSet.Add(noaZLtQpOXA);
				double x2 = item.RightFace.Origin.X;
				if (!(x2 >= num2))
				{
					num2 = x2;
					reference = item.RightFace.Reference;
				}
				if (x2 > num3)
				{
					num3 = x2;
					reference2 = item.RightFace.Reference;
				}
			}
		}
		foreach (Grid item2 in list_2)
		{
			double num5 = (item2.Curve as Line)?.GetEndPoint(0).X ?? 0.0;
			double KSMZCV6gGRm = Math.Round(num5, 4);
			if (!hashSet.Any((double p) => Math.Abs(p - KSMZCV6gGRm) < 0.01))
			{
				referenceArray.Append(new Reference(item2));
				hashSet.Add(KSMZCV6gGRm);
			}
			if (!(num5 >= num2))
			{
				num2 = num5;
				reference = new Reference(item2);
			}
			if (num5 > num3)
			{
				num3 = num5;
				reference2 = new Reference(item2);
			}
		}
		if (referenceArray.Size > 1)
		{
			if (SelectDimType?.Name == "<None>" || SelectDimType == null)
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray);
			}
			else
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray, SelectDimType.Dim);
			}
		}
		if (DimGrid && list_2.Count > 1)
		{
			num4 += KC2Dim.UkxndTOb2wG();
			double double_ = num + KC2Dim.UkxndTOb2wG();
			Line line2 = XYZ.Zero.tenndR2IKY2(double_).JgmndNl868s(XYZ.BasisX);
			ReferenceArray RxpZCssM3h9 = new ReferenceArray();
			list_2.ForEach((Grid element) =>
			{
				RxpZCssM3h9.Append(new Reference(element));
			});
			if (RxpZCssM3h9.Size > 1)
			{
				if (SelectDimType?.Name == "<None>" || SelectDimType == null)
				{
					dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, RxpZCssM3h9);
				}
				else
				{
					dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line2, RxpZCssM3h9, SelectDimType.Dim);
				}
			}
		}
		if (DimTotal && reference != null && reference2 != null)
		{
			ReferenceArray referenceArray2 = new ReferenceArray();
			referenceArray2.Append(reference);
			referenceArray2.Append(reference2);
			Line line3 = XYZ.Zero.tenndR2IKY2(num4).JgmndNl868s(XYZ.BasisX);
			if (!(SelectDimType?.Name == "<None>") && SelectDimType != null)
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line3, referenceArray2, SelectDimType.Dim);
			}
			else
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line3, referenceArray2);
			}
		}
	}

	private void AAyHLXGpLO8(object object_3)
	{
		if (object_3 is Window window)
		{
			window.Close();
		}
		TaskDialog.Show(Strings.Common_Msg_DimBeam, Strings.Common_Msg_SelectFeatureInDev);
	}

	private void uC6HL0HS8xh(List<Floor> list_1, List<Grid> list_2)
	{
		foreach (Floor GrhZCUZ7EPC in list_1)
		{
			BeamGeometryInfo beamGeometryInfo = new BeamGeometryInfo(GrhZCUZ7EPC);
			ReferenceArray referenceArray = new ReferenceArray();
			if (DimFloorOutside)
			{
				if (beamGeometryInfo.LeftFace != null)
				{
					referenceArray.Append(beamGeometryInfo.LeftFace.Reference);
				}
				if (beamGeometryInfo.RightFace != null)
				{
					referenceArray.Append(beamGeometryInfo.RightFace.Reference);
				}
				if (beamGeometryInfo.TopFace != null)
				{
					referenceArray.Append(beamGeometryInfo.TopFace.Reference);
				}
				if (beamGeometryInfo.BotFace != null)
				{
					referenceArray.Append(beamGeometryInfo.BotFace.Reference);
				}
			}
			if (DimFloorIntersection)
			{
				(from Floor f in new FilteredElementCollector(dXkHLuKmEFI).OfClass(typeof(Floor))
					where f.Id != GrhZCUZ7EPC.Id
					select f).ToList();
			}
			if (referenceArray.Size <= 1)
			{
				continue;
			}
			BoundingBoxXYZ boundingBoxXYZ = ((Element)GrhZCUZ7EPC).get_BoundingBox((View)nj8HL1wOgUw);
			object obj;
			if (boundingBoxXYZ != null)
			{
				obj = boundingBoxXYZ.Min;
				if (obj != null)
				{
					goto IL_0073;
				}
			}
			else
			{
				obj = null;
			}
			obj = XYZ.Zero;
			goto IL_0073;
			IL_0073:
			Line line = ((XYZ)obj).JgmndNl868s(XYZ.BasisY);
			if (SelectDimType?.Name == "<None>" || SelectDimType == null)
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray);
			}
			else
			{
				dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray, SelectDimType.Dim);
			}
		}
	}

	private void v6uHL236YY6(List<Element> list_1)
	{
		foreach (Element item in list_1.Where((Element x) =>
		{
			if (x.Category == null)
			{
				return false;
			}
			return x.Category.Id.bqynAg4Pog4() == -2000151 || x.Name.ToLower().Contains("opening") || x.Name.ToLower().Contains("lỗ");
		}).ToList())
		{
			try
			{
				Options options = new Options
				{
					View = (View)nj8HL1wOgUw,
					ComputeReferences = true
				};
				GeometryElement geometryElement = item.get_Geometry(options);
				if (geometryElement == null)
				{
					continue;
				}
				ReferenceArray referenceArray = new ReferenceArray();
				foreach (GeometryObject item2 in geometryElement)
				{
					if (!(item2 is Solid { Volume: >0.0 } solid))
					{
						continue;
					}
					foreach (Face face in solid.Faces)
					{
						if (face is PlanarFace { Reference: not null } planarFace && Math.Abs(planarFace.FaceNormal.Z) < 0.1)
						{
							referenceArray.Append(planarFace.Reference);
						}
					}
				}
				if (referenceArray.Size <= 1)
				{
					continue;
				}
				BoundingBoxXYZ boundingBoxXYZ = item.get_BoundingBox((View)nj8HL1wOgUw);
				if (boundingBoxXYZ != null)
				{
					Line line = ((boundingBoxXYZ.Min + boundingBoxXYZ.Max) / 2.0).JgmndNl868s(XYZ.BasisY);
					if (!(SelectDimType?.Name == "<None>") && SelectDimType != null)
					{
						dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray, SelectDimType.Dim);
					}
					else
					{
						dXkHLuKmEFI.Create.NewDimension((View)nj8HL1wOgUw, line, referenceArray);
					}
				}
			}
			catch
			{
			}
		}
	}

	private bool dN3HLf0weuN(XYZ xyz_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		if (boundingBoxXYZ_0 == null || xyz_0 == null)
		{
			return true;
		}
		if (xyz_0.X < boundingBoxXYZ_0.Min.X || !(xyz_0.X <= boundingBoxXYZ_0.Max.X) || !(xyz_0.Y >= boundingBoxXYZ_0.Min.Y) || !(xyz_0.Y <= boundingBoxXYZ_0.Max.Y) || !(xyz_0.Z >= boundingBoxXYZ_0.Min.Z))
		{
			return false;
		}
		return xyz_0.Z <= boundingBoxXYZ_0.Max.Z;
	}

	private bool C91HLIalELC(Line line_0, BoundingBoxXYZ boundingBoxXYZ_0)
	{
		if (boundingBoxXYZ_0 != null && !(line_0 == null))
		{
			XYZ endPoint = line_0.GetEndPoint(0);
			XYZ endPoint2 = line_0.GetEndPoint(1);
			bool num = (!(endPoint.X >= boundingBoxXYZ_0.Min.X) && !(endPoint2.X < boundingBoxXYZ_0.Min.X)) || (!(endPoint.X < boundingBoxXYZ_0.Min.X) && endPoint2.X < boundingBoxXYZ_0.Min.X);
			bool flag = (!(endPoint.X > boundingBoxXYZ_0.Max.X) && !(endPoint2.X <= boundingBoxXYZ_0.Max.X)) || (!(endPoint.X <= boundingBoxXYZ_0.Max.X) && endPoint2.X <= boundingBoxXYZ_0.Max.X);
			bool flag2 = (!(endPoint.Y >= boundingBoxXYZ_0.Min.Y) && !(endPoint2.Y < boundingBoxXYZ_0.Min.Y)) || (!(endPoint.Y < boundingBoxXYZ_0.Min.Y) && endPoint2.Y < boundingBoxXYZ_0.Min.Y);
			bool flag3 = (!(endPoint.Y > boundingBoxXYZ_0.Max.Y) && !(endPoint2.Y <= boundingBoxXYZ_0.Max.Y)) || (!(endPoint.Y <= boundingBoxXYZ_0.Max.Y) && endPoint2.Y <= boundingBoxXYZ_0.Max.Y);
			return num | flag | flag2 | flag3;
		}
		return false;
	}

	private bool OgUHLyfYR4Y(Dimension dimension_0)
	{
		if (dimension_0 != null)
		{
			try
			{
				if (dimension_0.Segments.Size <= 0)
				{
					if (dimension_0.Value.HasValue && dimension_0.Value.HasValue)
					{
						if (!(Math.Abs(dimension_0.Value.Value) >= 0.01))
						{
							return true;
						}
					}
					else
					{
						try
						{
							string valueString = dimension_0.ValueString;
							if (valueString != null && (valueString.Trim() == "0" || valueString.Trim() == "0.0" || valueString.Trim() == "0,0"))
							{
								return true;
							}
						}
						catch
						{
						}
					}
				}
				else
				{
					foreach (DimensionSegment segment in dimension_0.Segments)
					{
						if (!segment.Value.HasValue || !segment.Value.HasValue)
						{
							try
							{
								string valueString2 = segment.ValueString;
								if (valueString2 == null || (!(valueString2.Trim() == "0") && !(valueString2.Trim() == "0.0") && !(valueString2.Trim() == "0,0")))
								{
									continue;
								}
								return true;
							}
							catch
							{
							}
						}
						else if (Math.Abs(segment.Value.Value) < 0.01)
						{
							return true;
						}
					}
				}
			}
			catch
			{
				return false;
			}
			return false;
		}
		return false;
	}

	public void z7NHLSS6Vxd()
	{
		while (true)
		{
			DimBeamWindow dimBeamWindow2 = new DimBeamWindow
			{
				DataContext = this
			};
			if (dimBeamWindow2.ShowDialog() != true)
			{
				break;
			}
			dimBeamWindow2.Close();
			C7UHLm8UADH();
			fU9HLcvTAcI(null);
		}
		C7UHLm8UADH();
	}

	[CompilerGenerated]
	private bool plgHLWlw8Ew(Grid grid_0)
	{
		Line line = gVqHLJ7P28G(grid_0);
		if (line != null)
		{
			return line.Direction.qRLndZvBxFg(XYZ.BasisY);
		}
		return false;
	}

	[CompilerGenerated]
	private bool A1eHL8JRprH(Grid grid_0)
	{
		Line line = gVqHLJ7P28G(grid_0);
		if (line != null)
		{
			return line.Direction.qRLndZvBxFg(XYZ.BasisX);
		}
		return false;
	}

	internal static bool Qb8pBXwxnnlmObf4Hiu1()
	{
		return mJvMfWwxVW9gxlS0jt1t == null;
	}
}

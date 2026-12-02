using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin.Features.Numbering.RanhDat;

using Parameter = Autodesk.Revit.DB.Parameter;

public class RanhDatViewModel : ObservableObject
{
	private UIDocument XdRUGj5Mu0L;

	private Document RMYUGNg9oqi;

	private readonly RanhDatSettings NL9UGcDM5RU;

	private readonly RanhDatExternalEventHandler J6bUGTQqExb;

	private readonly ExternalEvent Wa4UG3kUjBl;

	[CompilerGenerated]
	private readonly ObservableCollection<RanhDatPointItem> O8DUGZHeGGL;

	[CompilerGenerated]
	private readonly ObservableCollection<string> uP2UGPBcPL2;

	[CompilerGenerated]
	private readonly ObservableCollection<string> n42UGRfEfKA;

	[CompilerGenerated]
	private readonly ObservableCollection<string> QMOUGJE7crA;

	[CompilerGenerated]
	private readonly ObservableCollection<Level> tpjUGD19RDs;

	[CompilerGenerated]
	private readonly ObservableCollection<FloorType> R2eUGbIwXM8;

	private string kfyUGvMh4r7 = "ModelLine";

	private string jihUGBHYusL = "ProjectBasePoint";

	private string i2wUGG1IlGE = "m";

	private bool Q2SUGhTsWvA;

	private bool sarUGwD2MfK = true;

	private double GTgUGQgSe7h = 500.0;

	private double yQiUG6YKHoQ = 2.5;

	private Level? AUPUGryq1Sy;

	private FloorType? CrdUGXQSjqh;

	[CompilerGenerated]
	private readonly ICommand ShNUG00jps0;

	[CompilerGenerated]
	private readonly ICommand QbJUG2ohbkv;

	[CompilerGenerated]
	private readonly ICommand WVYUGf3oprQ;

	[CompilerGenerated]
	private readonly ICommand GitUGIinGkp;

	[CompilerGenerated]
	private readonly ICommand sG6UGyMoCje;

	[CompilerGenerated]
	private readonly ICommand HtFUGSG03rm;

	[CompilerGenerated]
	private readonly ICommand xyqUGWZDx9m;

	[CompilerGenerated]
	private Action? aeeUG8BYZ23;

	[CompilerGenerated]
	private Action<bool>? xBwUG5dINqy;

	[CompilerGenerated]
	private bool QYJUGu8Lh7J;

	internal static object UbrwjnwbYDFGh4d6uwCj;

	public ObservableCollection<RanhDatPointItem> Points
	{
		[CompilerGenerated]
		get
		{
			return O8DUGZHeGGL;
		}
	}

	public ObservableCollection<string> DrawTypes
	{
		[CompilerGenerated]
		get
		{
			return uP2UGPBcPL2;
		}
	}

	public ObservableCollection<string> CoordinateOrigins
	{
		[CompilerGenerated]
		get
		{
			return n42UGRfEfKA;
		}
	}

	public ObservableCollection<string> InputUnits
	{
		[CompilerGenerated]
		get
		{
			return QMOUGJE7crA;
		}
	}

	public ObservableCollection<Level> Levels
	{
		[CompilerGenerated]
		get
		{
			return tpjUGD19RDs;
		}
	}

	public ObservableCollection<FloorType> FloorTypes
	{
		[CompilerGenerated]
		get
		{
			return R2eUGbIwXM8;
		}
	}

	public string SelectedDrawType
	{
		get
		{
			return kfyUGvMh4r7;
		}
		set
		{
			if (kfyUGvMh4r7 != value)
			{
				kfyUGvMh4r7 = value;
				OnPropertyChanged("SelectedDrawType");
				OnPropertyChanged("IsFloorSettingsVisible");
			}
		}
	}

	public bool IsFloorSettingsVisible => SelectedDrawType == "Floor";

	public string SelectedCoordinateOrigin
	{
		get
		{
			return jihUGBHYusL;
		}
		set
		{
			if (jihUGBHYusL != value)
			{
				jihUGBHYusL = value;
				OnPropertyChanged("SelectedCoordinateOrigin");
			}
		}
	}

	public string SelectedInputUnit
	{
		get
		{
			return i2wUGG1IlGE;
		}
		set
		{
			if (i2wUGG1IlGE != value)
			{
				i2wUGG1IlGE = value;
				OnPropertyChanged("SelectedInputUnit");
			}
		}
	}

	public bool DrawAbsoluteCoordinate
	{
		get
		{
			return Q2SUGhTsWvA;
		}
		set
		{
			if (Q2SUGhTsWvA != value)
			{
				Q2SUGhTsWvA = value;
				OnPropertyChanged("DrawAbsoluteCoordinate");
				OnPropertyChanged("IsCoordinateOriginEnabled");
			}
		}
	}

	public bool IsCoordinateOriginEnabled => !DrawAbsoluteCoordinate;

	public bool DrawPoints
	{
		get
		{
			return sarUGwD2MfK;
		}
		set
		{
			if (sarUGwD2MfK != value)
			{
				sarUGwD2MfK = value;
				OnPropertyChanged("DrawPoints");
			}
		}
	}

	public double PointRadius
	{
		get
		{
			return GTgUGQgSe7h;
		}
		set
		{
			if (GTgUGQgSe7h != value)
			{
				GTgUGQgSe7h = value;
				OnPropertyChanged("PointRadius");
			}
		}
	}

	public double TextHeight
	{
		get
		{
			return yQiUG6YKHoQ;
		}
		set
		{
			if (yQiUG6YKHoQ != value)
			{
				yQiUG6YKHoQ = value;
				OnPropertyChanged("TextHeight");
			}
		}
	}

	public Level? SelectedLevel
	{
		get
		{
			return AUPUGryq1Sy;
		}
		set
		{
			if (AUPUGryq1Sy != value)
			{
				AUPUGryq1Sy = value;
				OnPropertyChanged("SelectedLevel");
			}
		}
	}

	public FloorType? SelectedFloorType
	{
		get
		{
			return CrdUGXQSjqh;
		}
		set
		{
			if (CrdUGXQSjqh != value)
			{
				CrdUGXQSjqh = value;
				OnPropertyChanged("SelectedFloorType");
			}
		}
	}

	public ICommand AddPointCommand
	{
		[CompilerGenerated]
		get
		{
			return ShNUG00jps0;
		}
	}

	public ICommand DeletePointCommand
	{
		[CompilerGenerated]
		get
		{
			return QbJUG2ohbkv;
		}
	}

	public ICommand ClearAllCommand
	{
		[CompilerGenerated]
		get
		{
			return WVYUGf3oprQ;
		}
	}

	public ICommand SwapXYCommand
	{
		[CompilerGenerated]
		get
		{
			return GitUGIinGkp;
		}
	}

	public ICommand PasteFromExcelCommand
	{
		[CompilerGenerated]
		get
		{
			return sG6UGyMoCje;
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return HtFUGSG03rm;
		}
	}

	public ICommand CancelCommand
	{
		[CompilerGenerated]
		get
		{
			return xyqUGWZDx9m;
		}
	}

	public Action? CloseAction
	{
		[CompilerGenerated]
		get
		{
			return aeeUG8BYZ23;
		}
		[CompilerGenerated]
		set
		{
			aeeUG8BYZ23 = value;
		}
	}

	public Action<bool>? ShowHideWindowAction
	{
		[CompilerGenerated]
		get
		{
			return xBwUG5dINqy;
		}
		[CompilerGenerated]
		set
		{
			xBwUG5dINqy = value;
		}
	}

	public bool DialogResult
	{
		[CompilerGenerated]
		get
		{
			return QYJUGu8Lh7J;
		}
		[CompilerGenerated]
		private set
		{
			QYJUGu8Lh7J = value;
		}
	}

	public RanhDatViewModel(UIDocument uidocument_1)
	{
		XdRUGj5Mu0L = uidocument_1;
		RMYUGNg9oqi = uidocument_1.Document;
		NL9UGcDM5RU = RanhDatSettings.Load();
		J6bUGTQqExb = new RanhDatExternalEventHandler();
		Wa4UG3kUjBl = ExternalEvent.Create(J6bUGTQqExb);
		O8DUGZHeGGL = new ObservableCollection<RanhDatPointItem>();
		uP2UGPBcPL2 = new ObservableCollection<string> { "ModelLine", "DetailLine", "Floor", "PropertyLine" };
		n42UGRfEfKA = new ObservableCollection<string> { "ProjectBasePoint", "SurveyPoint", "InternalOrigin", "PickedPoint" };
		QMOUGJE7crA = new ObservableCollection<string> { "m", "mm" };
		List<Level> list = (from Level l in new FilteredElementCollector(RMYUGNg9oqi).OfClass(typeof(Level))
			orderby l.Elevation
			select l).ToList();
		tpjUGD19RDs = new ObservableCollection<Level>(list);
		List<FloorType> list2 = (from FloorType f in new FilteredElementCollector(RMYUGNg9oqi).OfClass(typeof(FloorType))
			orderby f.Name
			select f).ToList();
		R2eUGbIwXM8 = new ObservableCollection<FloorType>(list2);
		ShNUG00jps0 = new BeamRelayCommand(oCxUBASNuCb);
		QbJUG2ohbkv = new BeamRelayCommand(U6cUBFjJIZl);
		WVYUGf3oprQ = new BeamRelayCommand(afMUBYvTtKZ);
		GitUGIinGkp = new BeamRelayCommand(WSQUBdK0Obo);
		sG6UGyMoCje = new BeamRelayCommand(sd5UBpgVCNp);
		HtFUGSG03rm = new BeamRelayCommand(ExecuteApply);
		xyqUGWZDx9m = new BeamRelayCommand(ovsUBtT5tPk);
		kfyUGvMh4r7 = ((!DrawTypes.Contains(NL9UGcDM5RU.DrawType)) ? "ModelLine" : NL9UGcDM5RU.DrawType);
		jihUGBHYusL = ((!CoordinateOrigins.Contains(NL9UGcDM5RU.CoordinateOrigin)) ? "ProjectBasePoint" : NL9UGcDM5RU.CoordinateOrigin);
		i2wUGG1IlGE = ((!InputUnits.Contains(NL9UGcDM5RU.InputUnit)) ? "m" : NL9UGcDM5RU.InputUnit);
		sarUGwD2MfK = NL9UGcDM5RU.DrawPoints;
		Q2SUGhTsWvA = NL9UGcDM5RU.DrawAbsoluteCoordinate;
		GTgUGQgSe7h = NL9UGcDM5RU.PointRadius;
		yQiUG6YKHoQ = NL9UGcDM5RU.TextHeight;
		if (!string.IsNullOrEmpty(NL9UGcDM5RU.SelectedLevel))
		{
			SelectedLevel = Levels.FirstOrDefault((Level level_1) => level_1.Name == NL9UGcDM5RU.SelectedLevel) ?? Levels.FirstOrDefault();
		}
		if (SelectedLevel == null)
		{
			if (XdRUGj5Mu0L.ActiveView.GenLevel != null)
			{
				SelectedLevel = Levels.FirstOrDefault((Level level_1) => level_1.Id == XdRUGj5Mu0L.ActiveView.GenLevel.Id);
			}
			SelectedLevel = SelectedLevel ?? Levels.FirstOrDefault();
		}
		if (!string.IsNullOrEmpty(NL9UGcDM5RU.SelectedFloorType))
		{
			SelectedFloorType = FloorTypes.FirstOrDefault((FloorType floorType_1) => floorType_1.Name == NL9UGcDM5RU.SelectedFloorType) ?? FloorTypes.FirstOrDefault();
		}
		SelectedFloorType = SelectedFloorType ?? FloorTypes.FirstOrDefault();
		Points.Add(new RanhDatPointItem
		{
			Name = "A",
			X = "0",
			Y = "0"
		});
		Points.Add(new RanhDatPointItem
		{
			Name = "B",
			X = "10",
			Y = "0"
		});
		Points.Add(new RanhDatPointItem
		{
			Name = "C",
			X = "10",
			Y = "10"
		});
		Points.Add(new RanhDatPointItem
		{
			Name = "D",
			X = "0",
			Y = "10"
		});
	}

	private void oCxUBASNuCb(object object_2)
	{
		int count = Points.Count;
		string name = qJsUBzcdMjs(count);
		Points.Add(new RanhDatPointItem
		{
			Name = name,
			X = "0",
			Y = "0"
		});
	}

	private void U6cUBFjJIZl(object object_2)
	{
		if (object_2 is RanhDatPointItem item)
		{
			Points.Remove(item);
		}
		else if (Points.Count > 0)
		{
			Points.RemoveAt(Points.Count - 1);
		}
	}

	private void afMUBYvTtKZ(object object_2)
	{
		Points.Clear();
	}

	private void WSQUBdK0Obo(object object_2)
	{
		foreach (RanhDatPointItem point in Points)
		{
			string x = point.X;
			point.X = point.Y;
			point.Y = x;
		}
	}

	private void sd5UBpgVCNp(object object_2)
	{
		try
		{
			if (!Clipboard.ContainsText())
			{
				MessageBox.Show("Khong co du lieu van ban trong Clipboard.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			string text = Clipboard.GetText();
			LbHUGV4MXUE(text);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Co loi khi doc clipboard: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void ExecuteApply(object obj)
	{
		if (Points.Count >= 2)
		{
			if (!(SelectedDrawType == "Floor") || Points.Count >= 3)
			{
				foreach (RanhDatPointItem point in Points)
				{
					if (!double.TryParse(point.X.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var result) || !double.TryParse(point.Y.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out result))
					{
						MessageBox.Show("Toa do cua diem '" + point.Name + "' khong dung dinh dang so.", "Loi du lieu", MessageBoxButton.OK, MessageBoxImage.Hand);
						return;
					}
				}
				NL9UGcDM5RU.DrawType = SelectedDrawType;
				NL9UGcDM5RU.CoordinateOrigin = SelectedCoordinateOrigin;
				NL9UGcDM5RU.InputUnit = SelectedInputUnit;
				NL9UGcDM5RU.DrawPoints = DrawPoints;
				NL9UGcDM5RU.DrawAbsoluteCoordinate = DrawAbsoluteCoordinate;
				NL9UGcDM5RU.PointRadius = PointRadius;
				NL9UGcDM5RU.TextHeight = TextHeight;
				if (SelectedLevel != null)
				{
					NL9UGcDM5RU.SelectedLevel = SelectedLevel.Name;
				}
				if (SelectedFloorType != null)
				{
					NL9UGcDM5RU.SelectedFloorType = SelectedFloorType.Name;
				}
				RanhDatSettings.Save(NL9UGcDM5RU);
				J6bUGTQqExb.NBYUGE8Qy2H((UIApplication uiapplication_0) =>
				{
					v4QUGnA2CEq(uiapplication_0);
				});
				Wa4UG3kUjBl.Raise();
			}
			else
			{
				MessageBox.Show("Ve san yeu cau it nhat 3 diem de tao dien tich khep kin.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			MessageBox.Show("Vui long nhap it nhat 2 diem de ve ranh dat.", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void ovsUBtT5tPk(object object_2)
	{
		DialogResult = false;
		CloseAction?.Invoke();
	}

	private string qJsUBzcdMjs(int int_0)
	{
		string text = string.Empty;
		for (int num = int_0; num >= 0; num = num / 26 - 1)
		{
			text = (char)(65 + num % 26) + text;
		}
		return text;
	}

	public void LbHUGV4MXUE(string string_3)
	{
		if (string.IsNullOrWhiteSpace(string_3))
		{
			return;
		}
		string[] array = string_3.Split(new string[2] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
		if (Points.Count <= 4 && Points.All((RanhDatPointItem p) =>
		{
			if (p.X == "0" || (p.X == "10" && p.Y == "0") || (p.X == "10" && p.Y == "10"))
			{
				return true;
			}
			return p.X == "0" && p.Y == "10";
		}))
		{
			Points.Clear();
		}
		int count = Points.Count;
		string[] array2 = array;
		for (int num = 0; num < array2.Length; num++)
		{
			string[] array3 = array2[num].Split(new char[4] { '\t', ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			if (array3.Length < 2 || array3[0].ToLower().Contains("diem") || array3[0].ToLower().Contains("ten") || array3[0].ToLower().Contains("point") || array3[0].ToLower().Contains("x") || array3[0].ToLower().Contains("y") || array3[0].ToLower().Contains("toa do"))
			{
				continue;
			}
			string name = "";
			string text = "";
			string text2 = "";
			if (array3.Length < 3)
			{
				if (array3.Length == 2)
				{
					text = array3[0];
					text2 = array3[1];
					name = qJsUBzcdMjs(count++);
				}
			}
			else
			{
				name = array3[0];
				text = array3[1];
				text2 = array3[2];
			}
			string text3 = text.Replace(',', '.');
			string text4 = text2.Replace(',', '.');
			if (double.TryParse(text3, NumberStyles.Any, CultureInfo.InvariantCulture, out var result) && double.TryParse(text4, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
			{
				Points.Add(new RanhDatPointItem
				{
					Name = name,
					X = text3,
					Y = text4
				});
			}
		}
	}

	public void v4QUGnA2CEq(UIApplication uiapplication_0)
	{
		UIDocument uIDocument = (XdRUGj5Mu0L = uiapplication_0.ActiveUIDocument);
		RMYUGNg9oqi = uIDocument.Document;
		try
		{
			rHtUGi3Voxt("--- BAT DAU THUC THI RANH DAT TRONG MODELESS ---");
			XYZ xYZ = XYZ.Zero;
			if (!DrawAbsoluteCoordinate)
			{
				rHtUGi3Voxt("Goc toa do lua chon: " + SelectedCoordinateOrigin);
				if (SelectedCoordinateOrigin == "PickedPoint")
				{
					try
					{
						((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
						{
							ShowHideWindowAction?.Invoke(obj: false);
						}));
						SelectionPromptBanner.Show("VẼ RANH ĐẤT - CHỌN ĐIỂM ĐẶT MỐC", "Click chọn một điểm bất kỳ trên màn hình Revit để làm gốc tọa độ đặt ranh đất", "Nhấn ESC để hủy bỏ");
						xYZ = uIDocument.Selection.PickPoint("Pick mot diem tren ban ve de lam vi tri dat cho diem dau tien cua ranh dat.");
						rHtUGi3Voxt($"Diem pick tren man hinh: {xYZ}");
					}
					catch (Autodesk.Revit.Exceptions.OperationCanceledException)
					{
						rHtUGi3Voxt("Nguoi dung huy pick diem.");
						return;
					}
					finally
					{
						SelectionPromptBanner.kgo9bEPQU1();
						((DispatcherObject)Application.Current).Dispatcher.Invoke((Action)(() =>
						{
							ShowHideWindowAction?.Invoke(obj: true);
						}));
					}
				}
				else if (!(SelectedCoordinateOrigin == "ProjectBasePoint"))
				{
					if (!(SelectedCoordinateOrigin == "SurveyPoint"))
					{
						xYZ = XYZ.Zero;
						rHtUGi3Voxt($"Lay origin tu InternalOrigin: {xYZ}");
					}
					else
					{
						xYZ = qdZUGHxepNv(RMYUGNg9oqi);
						rHtUGi3Voxt($"Lay origin tu SurveyPoint: {xYZ}");
					}
				}
				else
				{
					xYZ = PafUGs94heE(RMYUGNg9oqi);
					rHtUGi3Voxt($"Lay origin tu ProjectBasePoint: {xYZ}");
				}
			}
			double num = ((SelectedInputUnit == "m") ? 3.280839895013123 : 0.0032808398950131233);
			rHtUGi3Voxt($"Don vi dau vao: {SelectedInputUnit}, scale to Feet: {num}");
			double num2 = 0.0;
			double num3 = 0.0;
			XYZ xYZ2 = XYZ.Zero;
			BasePoint basePoint = new FilteredElementCollector(RMYUGNg9oqi).OfClass(typeof(BasePoint)).Cast<BasePoint>().FirstOrDefault((BasePoint bp) => !bp.IsShared);
			if (basePoint != null)
			{
				xYZ2 = basePoint.Position;
			}
			BasePoint basePoint2 = new FilteredElementCollector(RMYUGNg9oqi).OfClass(typeof(BasePoint)).Cast<BasePoint>().FirstOrDefault((BasePoint bp) => bp.IsShared);
			if (basePoint2 != null)
			{
				Parameter parameter = ((Element)basePoint2).get_Parameter(BuiltInParameter.BASEPOINT_EASTWEST_PARAM);
				Parameter parameter2 = ((Element)basePoint2).get_Parameter(BuiltInParameter.BASEPOINT_NORTHSOUTH_PARAM);
				if (parameter != null)
				{
					num2 = parameter.AsDouble();
				}
				if (parameter2 != null)
				{
					num3 = parameter2.AsDouble();
				}
				rHtUGi3Voxt($"Doc duoc tu Survey Point - E/W: {num2}, N/S: {num3}");
			}
			if (num2 == 0.0 && num3 == 0.0 && basePoint != null)
			{
				Parameter parameter3 = ((Element)basePoint).get_Parameter(BuiltInParameter.BASEPOINT_EASTWEST_PARAM);
				Parameter parameter4 = ((Element)basePoint).get_Parameter(BuiltInParameter.BASEPOINT_NORTHSOUTH_PARAM);
				if (parameter3 != null)
				{
					num2 = parameter3.AsDouble();
				}
				if (parameter4 != null)
				{
					num3 = parameter4.AsDouble();
				}
				rHtUGi3Voxt($"Doc duoc tu Project Base Point - E/W: {num2}, N/S: {num3}");
			}
			if (num2 == 0.0 && num3 == 0.0)
			{
				ProjectLocation activeProjectLocation = RMYUGNg9oqi.ActiveProjectLocation;
				if (activeProjectLocation != null)
				{
					ProjectPosition projectPosition = activeProjectLocation.GetProjectPosition(xYZ2);
					if (projectPosition != null)
					{
						num2 = projectPosition.EastWest;
						num3 = projectPosition.NorthSouth;
					}
				}
				rHtUGi3Voxt($"Doc duoc tu ActiveProjectLocation - E/W: {num2}, N/S: {num3}");
			}
			bool flag = false;
			if (!(Math.Abs(num2) <= 10000.0) || Math.Abs(num3) > 10000.0)
			{
				if (Math.Abs(num2) <= Math.Abs(num3))
				{
					flag = false;
					rHtUGi3Voxt("Phat hien he toa do mo hinh dang map nguoc (Chuan trac dia): E/W = Y_Excel, N/S = X_Excel");
				}
				else
				{
					flag = true;
					rHtUGi3Voxt("Phat hien he toa do mo hinh dang map thang: E/W = X_Excel, N/S = Y_Excel");
				}
			}
			else
			{
				flag = false;
				rHtUGi3Voxt("He toa do mo hinh bang 0. Mac dinh map theo chuan trac dia: E/W = Y_Excel, N/S = X_Excel");
			}
			double num4 = 0.0;
			double num5 = 0.0;
			if (Points.Count > 0)
			{
				double num6 = double.Parse(Points[0].X, CultureInfo.InvariantCulture) * num;
				double num7 = double.Parse(Points[0].Y, CultureInfo.InvariantCulture) * num;
				if (!flag)
				{
					num4 = num7;
					num5 = num6;
				}
				else
				{
					num4 = num6;
					num5 = num7;
				}
				rHtUGi3Voxt($"Diem dau tien (A) - UI X(North): {Points[0].X}, Y(East): {Points[0].Y}. RevitX: {num4 / num}, RevitY: {num5 / num}");
			}
			List<XYZ> list = new List<XYZ>();
			foreach (RanhDatPointItem point in Points)
			{
				double num8 = double.Parse(point.X, CultureInfo.InvariantCulture) * num;
				double num9 = double.Parse(point.Y, CultureInfo.InvariantCulture) * num;
				double num10 = ((!flag) ? num9 : num8);
				double num11 = (flag ? num9 : num8);
				double z = 0.0;
				if (SelectedLevel == null || (!(SelectedDrawType == "ModelLine") && !(SelectedDrawType == "Floor")))
				{
					if (RMYUGNg9oqi.ActiveView.GenLevel != null)
					{
						z = RMYUGNg9oqi.ActiveView.GenLevel.Elevation;
					}
				}
				else
				{
					z = SelectedLevel.Elevation;
				}
				XYZ item;
				if (DrawAbsoluteCoordinate)
				{
					double x = num10 - num4;
					double y = num11 - num5;
					item = xYZ2 + new XYZ(x, y, z);
				}
				else
				{
					double x2 = num10 - num4;
					double y2 = num11 - num5;
					item = xYZ + new XYZ(x2, y2, z);
				}
				list.Add(item);
			}
			rHtUGi3Voxt($"Da quy doi xong {list.Count} diem ve dang {(DrawAbsoluteCoordinate ? "tuyet doi" : "tuong doi")} quanh origin: {xYZ}");
			bool flag2 = false;
			foreach (XYZ item2 in list)
			{
				if (!(item2.X <= 25000.0) || item2.Y > 25000.0 || item2.X < -25000.0 || item2.Y < -25000.0)
				{
					flag2 = true;
					break;
				}
			}
			if (flag2)
			{
				TaskDialog.Show("Loi toa do", "Toa do ve nam ngoai gioi han thiet ke cua Revit (30,000 feet).\n\nVui long kiem tra lai he toa do.");
				return;
			}
			using Transaction transaction = new Transaction(RMYUGNg9oqi, "HT Ve Ranh Dat");
			transaction.Start();
			if (SelectedDrawType == "ModelLine")
			{
				Level level = SelectedLevel ?? RMYUGNg9oqi.ActiveView.GenLevel ?? p3AUGUdTxLO(RMYUGNg9oqi);
				if (level == null)
				{
					TaskDialog.Show("Loi", "Khong tim thay Level nao trong du an de ve Model Line.");
					return;
				}
				Plane plane = Plane.CreateByNormalAndOrigin(XYZ.BasisZ, new XYZ(0.0, 0.0, level.Elevation));
				SketchPlane sketchPlane = SketchPlane.Create(RMYUGNg9oqi, plane);
				for (int num12 = 0; num12 < list.Count; num12++)
				{
					XYZ xYZ3 = list[num12];
					XYZ xYZ4 = list[(num12 + 1) % list.Count];
					if (!xYZ3.IsAlmostEqualTo(xYZ4))
					{
						Line geometryCurve = Line.CreateBound(xYZ3, xYZ4);
						RMYUGNg9oqi.Create.NewModelCurve(geometryCurve, sketchPlane);
					}
				}
			}
			else if (SelectedDrawType == "DetailLine")
			{
				View activeView = RMYUGNg9oqi.ActiveView;
				if (!uVsUGC93HrC(activeView))
				{
					TaskDialog.Show("Loi", "Kieu ve Detail Line chi ho tro tren View 2D (Mat bang, Drafting, Detail...).");
					return;
				}
				for (int num13 = 0; num13 < list.Count; num13++)
				{
					XYZ xYZ5 = list[num13];
					XYZ xYZ6 = list[(num13 + 1) % list.Count];
					if (!xYZ5.IsAlmostEqualTo(xYZ6))
					{
						Line geometryCurve2 = Line.CreateBound(xYZ5, xYZ6);
						RMYUGNg9oqi.Create.NewDetailCurve(activeView, geometryCurve2);
					}
				}
			}
			else if (SelectedDrawType == "Floor")
			{
				if (list.Count < 3)
				{
					TaskDialog.Show("Loi", "Ve san (Floor) yeu cau it nhat 3 diem de tao bien dang khep kin.");
					return;
				}
				Level level2 = SelectedLevel ?? RMYUGNg9oqi.ActiveView.GenLevel ?? p3AUGUdTxLO(RMYUGNg9oqi);
				FloorType floorType = SelectedFloorType ?? L6YUGLmXyTv(RMYUGNg9oqi);
				if (level2 == null || floorType == null)
				{
					TaskDialog.Show("Loi", "Khong tim thay Level hoac Floor Type hop le de tao san.");
					return;
				}
				CurveLoop curveLoop = new CurveLoop();
				for (int num14 = 0; num14 < list.Count; num14++)
				{
					XYZ xYZ7 = list[num14];
					XYZ xYZ8 = list[(num14 + 1) % list.Count];
					if (!xYZ7.IsAlmostEqualTo(xYZ8))
					{
						XYZ endpoint = new XYZ(xYZ7.X, xYZ7.Y, level2.Elevation);
						XYZ endpoint2 = new XYZ(xYZ8.X, xYZ8.Y, level2.Elevation);
						curveLoop.Append(Line.CreateBound(endpoint, endpoint2));
					}
				}
				Floor.Create(RMYUGNg9oqi, new List<CurveLoop> { curveLoop }, floorType.Id, level2.Id);
			}
			else if (SelectedDrawType == "PropertyLine")
			{
				List<Curve> list2 = new List<Curve>();
				for (int num15 = 0; num15 < list.Count; num15++)
				{
					XYZ xYZ9 = list[num15];
					XYZ xYZ10 = list[(num15 + 1) % list.Count];
					if (!xYZ9.IsAlmostEqualTo(xYZ10))
					{
						list2.Add(Line.CreateBound(xYZ9, xYZ10));
					}
				}
				MethodInfo methodInfo = typeof(PropertyLine).GetMethods(BindingFlags.Static | BindingFlags.Public).FirstOrDefault((MethodInfo m) => m.Name == "Create" && m.GetParameters().Length == 2 && m.GetParameters()[1].ParameterType == typeof(IList<Curve>));
				if (!(methodInfo != null))
				{
					TaskDialog.Show("Thong bao", "Tinh nang ve Property Line chi ho tro tu Revit 2027 tro len.");
					transaction.RollBack();
					return;
				}
				methodInfo.Invoke(null, new object[2] { RMYUGNg9oqi, list2 });
			}
			if (DrawPoints)
			{
				View activeView2 = RMYUGNg9oqi.ActiveView;
				if (uVsUGC93HrC(activeView2))
				{
					double num16 = PointRadius / 304.8;
					ElementId defaultElementTypeId = RMYUGNg9oqi.GetDefaultElementTypeId(ElementTypeGroup.TextNoteType);
					for (int num17 = 0; num17 < list.Count; num17++)
					{
						XYZ xYZ11 = list[num17];
						XYZ xYZ12 = new XYZ(xYZ11.X, xYZ11.Y, (activeView2.GenLevel != null) ? activeView2.GenLevel.Elevation : 0.0);
						string name = Points[num17].Name;
						Arc geometryCurve3 = Arc.Create(Plane.CreateByNormalAndOrigin(XYZ.BasisZ, xYZ12), num16, 0.0, Math.PI * 2.0);
						RMYUGNg9oqi.Create.NewDetailCurve(activeView2, geometryCurve3);
						Line geometryCurve4 = Line.CreateBound(xYZ12 - num16 * 1.5 * XYZ.BasisX, xYZ12 + num16 * 1.5 * XYZ.BasisX);
						Line geometryCurve5 = Line.CreateBound(xYZ12 - num16 * 1.5 * XYZ.BasisY, xYZ12 + num16 * 1.5 * XYZ.BasisY);
						RMYUGNg9oqi.Create.NewDetailCurve(activeView2, geometryCurve4);
						RMYUGNg9oqi.Create.NewDetailCurve(activeView2, geometryCurve5);
						XYZ xYZ13 = num16 * 1.2 * (XYZ.BasisX + XYZ.BasisY).Normalize();
						XYZ position = xYZ12 + xYZ13;
						TextNote.Create(RMYUGNg9oqi, activeView2.Id, position, name, defaultElementTypeId);
					}
				}
			}
			if (DrawAbsoluteCoordinate)
			{
				try
				{
					ProjectLocation activeProjectLocation2 = RMYUGNg9oqi.ActiveProjectLocation;
					if (activeProjectLocation2 != null)
					{
						ProjectPosition projectPosition2 = null;
						MethodInfo method = activeProjectLocation2.GetType().GetMethod("GetProjectPosition", new Type[1] { typeof(XYZ) });
						if (method != null)
						{
							projectPosition2 = (ProjectPosition)method.Invoke(activeProjectLocation2, new object[1] { xYZ2 });
						}
						else
						{
							MethodInfo method2 = activeProjectLocation2.GetType().GetMethod("get_ProjectPosition", new Type[1] { typeof(XYZ) });
							if (method2 != null)
							{
								projectPosition2 = (ProjectPosition)method2.Invoke(activeProjectLocation2, new object[1] { xYZ2 });
							}
						}
						double elevation = projectPosition2?.Elevation ?? 0.0;
						double angle = projectPosition2?.Angle ?? 0.0;
						ProjectPosition projectPosition3 = RMYUGNg9oqi.Application.Create.NewProjectPosition(num4, num5, elevation, angle);
						if (projectPosition3 != null)
						{
							if (basePoint2 != null)
							{
								bool pinned = basePoint2.Pinned;
								basePoint2.Pinned = false;
								activeProjectLocation2.SetProjectPosition(xYZ2, projectPosition3);
								basePoint2.Pinned = pinned;
							}
							else
							{
								activeProjectLocation2.SetProjectPosition(xYZ2, projectPosition3);
							}
							rHtUGi3Voxt($"Da thiet lap ProjectPosition tai Project Base Point vat ly: EastWest(Y_Excel)={num4}, NorthSouth(X_Excel)={num5}");
						}
					}
				}
				catch (Exception ex2)
				{
					rHtUGi3Voxt("Loi khi thiet lap ProjectPosition: " + ex2.Message + "\n" + ex2.StackTrace);
				}
			}
			transaction.Commit();
			rHtUGi3Voxt("Commit transaction ve ranh dat thanh cong trong Modeless.");
		}
		catch (Exception ex3)
		{
			rHtUGi3Voxt("Loi nghiem trong trong DrawBoundaryInternal: " + ex3.Message + "\nStacktrace: " + ex3.StackTrace);
			TaskDialog.Show("Loi", "Co loi xay ra trong qua trinh ve: " + ex3.Message);
		}
	}

	private static XYZ PafUGs94heE(Document document_1)
	{
		BasePoint basePoint = new FilteredElementCollector(document_1).OfClass(typeof(BasePoint)).Cast<BasePoint>().FirstOrDefault((BasePoint bp) => !bp.IsShared);
		if (basePoint != null)
		{
			return basePoint.Position;
		}
		return XYZ.Zero;
	}

	private static XYZ qdZUGHxepNv(Document document_1)
	{
		BasePoint basePoint = new FilteredElementCollector(document_1).OfClass(typeof(BasePoint)).Cast<BasePoint>().FirstOrDefault((BasePoint bp) => bp.IsShared);
		if (basePoint != null)
		{
			return basePoint.Position;
		}
		return XYZ.Zero;
	}

	private static Level p3AUGUdTxLO(Document document_1)
	{
		return new FilteredElementCollector(document_1).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault();
	}

	private static FloorType L6YUGLmXyTv(Document document_1)
	{
		return new FilteredElementCollector(document_1).OfClass(typeof(FloorType)).Cast<FloorType>().FirstOrDefault();
	}

	private static bool uVsUGC93HrC(View view_0)
	{
		if (view_0 == null)
		{
			return false;
		}
		string text = view_0.ViewType.ToString();
		if (!text.Contains("Plan") && !text.Contains("Drafting") && !text.Contains("Detail") && !text.Contains("Elevation"))
		{
			return text.Contains("Section");
		}
		return true;
	}

	private static void rHtUGi3Voxt(string string_3)
	{
		try
		{
			string contents = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {string_3}\r\n";
			File.AppendAllText("f:\\00_HtCode\\RanhDat_Log.txt", contents, Encoding.UTF8);
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private bool RgRUGeG058b(Level level_1)
	{
		return level_1.Name == NL9UGcDM5RU.SelectedLevel;
	}

	[CompilerGenerated]
	private bool YWjUGlxo31C(Level level_1)
	{
		return level_1.Id == XdRUGj5Mu0L.ActiveView.GenLevel.Id;
	}

	[CompilerGenerated]
	private bool M9NUGMhCN4T(FloorType floorType_1)
	{
		return floorType_1.Name == NL9UGcDM5RU.SelectedFloorType;
	}

	[CompilerGenerated]
	private void YeXUG9IRNMy(UIApplication uiapplication_0)
	{
		v4QUGnA2CEq(uiapplication_0);
	}

	[CompilerGenerated]
	private void tRsUGxd8Md8()
	{
		ShowHideWindowAction?.Invoke(obj: false);
	}

	[CompilerGenerated]
	private void eKEUGmWCal9()
	{
		ShowHideWindowAction?.Invoke(obj: true);
	}

	internal static bool jPimcywbdRRyxLdtYjry()
	{
		return UbrwjnwbYDFGh4d6uwCj == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Unsorted;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.Column.Main;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class ModelColumnWindow : BaseWindow, IComponentConnector
{
	private sealed class zytbDgTdmGJbsMBgDevV
	{
		[CompilerGenerated]
		private int mIbTdjdxLmU;

		[CompilerGenerated]
		private XYZ FPxTdNBLSq3;

		[CompilerGenerated]
		private FamilySymbol EcFTdcVVoD8;

		[CompilerGenerated]
		private double Lu3TdT4wkHR;

		[CompilerGenerated]
		private double PtETd3DioAs;

		[CompilerGenerated]
		private double ra3TdZf1oEh;

		[CompilerGenerated]
		private bool Oj3TdP3bDCG;

		[CompilerGenerated]
		private bool APtTdR0gkXX;

		[CompilerGenerated]
		private bool ULTTdJipbma;

		[CompilerGenerated]
		private string mmjTdDcqYI5 = string.Empty;

		[CompilerGenerated]
		private string MRwTdbTm6aK = string.Empty;

		[CompilerGenerated]
		private string pNUTdvBXXTJ = "CenterRadio";

		private static object z6lDmXr2e7Mg7Zd7V8it;

		public int Id
		{
			[CompilerGenerated]
			get
			{
				return mIbTdjdxLmU;
			}
			[CompilerGenerated]
			set
			{
				mIbTdjdxLmU = value;
			}
		}

		public XYZ Point
		{
			[CompilerGenerated]
			get
			{
				return FPxTdNBLSq3;
			}
			[CompilerGenerated]
			set
			{
				FPxTdNBLSq3 = value;
			}
		}

		public FamilySymbol Symbol
		{
			[CompilerGenerated]
			get
			{
				return EcFTdcVVoD8;
			}
			[CompilerGenerated]
			set
			{
				EcFTdcVVoD8 = value;
			}
		}

		public double OffsetX
		{
			[CompilerGenerated]
			get
			{
				return Lu3TdT4wkHR;
			}
			[CompilerGenerated]
			set
			{
				Lu3TdT4wkHR = value;
			}
		}

		public double OffsetY
		{
			[CompilerGenerated]
			get
			{
				return PtETd3DioAs;
			}
			[CompilerGenerated]
			set
			{
				PtETd3DioAs = value;
			}
		}

		public double RotationAngle
		{
			[CompilerGenerated]
			get
			{
				return ra3TdZf1oEh;
			}
			[CompilerGenerated]
			set
			{
				ra3TdZf1oEh = value;
			}
		}

		public bool MirrorX
		{
			[CompilerGenerated]
			get
			{
				return Oj3TdP3bDCG;
			}
			[CompilerGenerated]
			set
			{
				Oj3TdP3bDCG = value;
			}
		}

		public bool MirrorY
		{
			[CompilerGenerated]
			get
			{
				return APtTdR0gkXX;
			}
			[CompilerGenerated]
			set
			{
				APtTdR0gkXX = value;
			}
		}

		public bool IsSelected
		{
			[CompilerGenerated]
			get
			{
				return ULTTdJipbma;
			}
			[CompilerGenerated]
			set
			{
				ULTTdJipbma = value;
			}
		}

		public string GridAName
		{
			[CompilerGenerated]
			get
			{
				return mmjTdDcqYI5;
			}
			[CompilerGenerated]
			set
			{
				mmjTdDcqYI5 = value;
			}
		}

		public string GridBName
		{
			[CompilerGenerated]
			get
			{
				return MRwTdbTm6aK;
			}
			[CompilerGenerated]
			set
			{
				MRwTdbTm6aK = value;
			}
		}

		public string Justification
		{
			[CompilerGenerated]
			get
			{
				return pNUTdvBXXTJ;
			}
			[CompilerGenerated]
			set
			{
				pNUTdvBXXTJ = value;
			}
		}

		internal static bool Yh94Idr2l6CRt0J62v2C()
		{
			return z6lDmXr2e7Mg7Zd7V8it == null;
		}
	}

	private sealed class x9MkwoTdBNU2EYOuabfB
	{
		[CompilerGenerated]
		private XYZ SgwTdGRh5IS;

		[CompilerGenerated]
		private Autodesk.Revit.DB.Grid fnHTdhcL3nh;

		[CompilerGenerated]
		private Autodesk.Revit.DB.Grid eoVTdwmSKSs;

		internal static object he2ayIr29ihj89e5sG8x;

		public XYZ Point
		{
			[CompilerGenerated]
			get
			{
				return SgwTdGRh5IS;
			}
			[CompilerGenerated]
			set
			{
				SgwTdGRh5IS = value;
			}
		}

		public Autodesk.Revit.DB.Grid GridA
		{
			[CompilerGenerated]
			get
			{
				return fnHTdhcL3nh;
			}
			[CompilerGenerated]
			set
			{
				fnHTdhcL3nh = value;
			}
		}

		public Autodesk.Revit.DB.Grid GridB
		{
			[CompilerGenerated]
			get
			{
				return eoVTdwmSKSs;
			}
			[CompilerGenerated]
			set
			{
				eoVTdwmSKSs = value;
			}
		}

		internal static bool lfNFPMr2xPHNY6ptGKeb()
		{
			return he2ayIr29ihj89e5sG8x == null;
		}
	}

	private sealed class N8aI9tTdQpMFxlcCqdfx
	{
		[CompilerGenerated]
		private readonly string phMTdrYsNPo;

		[CompilerGenerated]
		private readonly FamilySymbol sdpTdXsPb2g;

		private static object ebvb8Br2jm3cFcsvCLE1;

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return phMTdrYsNPo;
			}
		}

		public FamilySymbol Symbol
		{
			[CompilerGenerated]
			get
			{
				return sdpTdXsPb2g;
			}
		}

		public N8aI9tTdQpMFxlcCqdfx(string string_1, FamilySymbol familySymbol_1)
		{
			phMTdrYsNPo = string_1 ?? throw new ArgumentNullException("displayName");
			sdpTdXsPb2g = familySymbol_1 ?? throw new ArgumentNullException("symbol");
		}

		public override string ToString()
		{
			return DisplayName;
		}

		public static string LJeTd6dYPQb(Element element_0)
		{
			if (element_0 != null)
			{
				string name = element_0.Name;
				if (!string.IsNullOrWhiteSpace(name))
				{
					return name;
				}
				return $"ID {element_0.Id.bqynAg4Pog4()}";
			}
			return "Unknown";
		}

		internal static bool zP7rrYr2NSwtQA58wFjH()
		{
			return ebvb8Br2jm3cFcsvCLE1 == null;
		}
	}

	[DataContract]
	private sealed class ModelColumnConfig
	{
		private static ModelColumnConfig TPcBD7r2TwJ0MQW1ojPK;

		[DataMember]
		public string LastFamilyName { get; set; } = string.Empty;

		[DataMember]
		public string LastTypeName { get; set; } = string.Empty;

		public static ModelColumnConfig Load()
		{
			try
			{
				string configPath = GetConfigPath();
				if (File.Exists(configPath))
				{
					using FileStream stream = File.OpenRead(configPath);
					if (new DataContractJsonSerializer(typeof(ModelColumnConfig)).ReadObject(stream) is ModelColumnConfig result)
					{
						return result;
					}
				}
			}
			catch
			{
			}
			return new ModelColumnConfig();
		}

		public void Save()
		{
			try
			{
				using MemoryStream memoryStream = new MemoryStream();
				new DataContractJsonSerializer(typeof(ModelColumnConfig)).WriteObject(memoryStream, this);
				File.WriteAllBytes(GetConfigPath(), memoryStream.ToArray());
			}
			catch
			{
			}
		}

		private static string GetConfigPath()
		{
			string text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HTStructural");
			Directory.CreateDirectory(text);
			return System.IO.Path.Combine(text, "model-column-config.json");
		}

		internal static bool QQRV1Ir23rLabqDZVhQR()
		{
			return TPcBD7r2TwJ0MQW1ojPK == null;
		}
	}

	private readonly UIDocument TGRnx2lDU1d;

	private readonly Document jslnxfYPxjW;

	private readonly ModelColumnConfig UDbnxI6wTN1 = ModelColumnConfig.Load();

	private readonly List<zytbDgTdmGJbsMBgDevV> IvrnxylOeMq = new List<zytbDgTdmGJbsMBgDevV>();

	private List<Autodesk.Revit.DB.Grid> T1RnxSNqvs4 = new List<Autodesk.Revit.DB.Grid>();

	private readonly Dictionary<string, List<FamilySymbol>> aLonxWaxHGC = new Dictionary<string, List<FamilySymbol>>();

	private double dGnnx8YREGL = 1.0;

	private double Fj8nx5WFAid;

	private double hehnxuwX9fB;

	private double A1Znx1LHlBo;

	private double Nf1nx7XCeNJ;

	private double ngbnxOIQLND = 40.0;

	private double RaOnxqJ9YA5 = 40.0;

	private Point EjinxgNo7I2;

	private bool eZgnxaUX6YI;

	private Point UhHnxKBrlPE;

	private bool VHpnxElrA4S;

	private bool rYgnxohZThV;

	internal static object E2RKJPhaKqmh7Za3T4KR;

	public ModelColumnWindow(UIDocument uidocument_1)
	{
		TGRnx2lDU1d = uidocument_1 ?? throw new ArgumentNullException("uiDoc");
		jslnxfYPxjW = uidocument_1.Document ?? throw new ArgumentNullException("Document");
		InitializeComponent();
		Ifnn9kYhtxS();
	}

	private void Ifnn9kYhtxS()
	{
		znan9YRQ4Hk();
		dxWn9pwIgvg();
		((ButtonBase)SelectAllButton).Click += zZanxvw39Vr;
		((ButtonBase)ClearSelectionButton).Click += K0RnxB1UUJw;
		((ButtonBase)CancelWindowButton).Click += LHQnxGWXA1Y;
		((ButtonBase)PlaceButton).Click += R19nxh443by;
		zDen9zNnf57();
		w37nxVRDUgi();
		aHXnxn7eXdp();
		((FrameworkElement)DrawingCanvas).SizeChanged += xmOnxje90DH;
		kk5n9A5LALG();
	}

	private void kk5n9A5LALG()
	{
		((System.Windows.Controls.Primitives.ToggleButton)TopLeftRadio).Checked += Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)TopCenterRadio).Checked += Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)TopRightRadio).Checked += Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)CenterLeftRadio).Checked += Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)CenterRadio).Checked += Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)CenterRightRadio).Checked += Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)BottomLeftRadio).Checked += Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)BottomCenterRadio).Checked += Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)BottomRightRadio).Checked += Ycnnx361igo;
	}

	private void n1Jn9Fl6bMY()
	{
		((System.Windows.Controls.Primitives.ToggleButton)TopLeftRadio).Checked -= Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)TopCenterRadio).Checked -= Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)TopRightRadio).Checked -= Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)CenterLeftRadio).Checked -= Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)CenterRadio).Checked -= Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)CenterRightRadio).Checked -= Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)BottomLeftRadio).Checked -= Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)BottomCenterRadio).Checked -= Ycnnx361igo;
		((System.Windows.Controls.Primitives.ToggleButton)BottomRightRadio).Checked -= Ycnnx361igo;
	}

	private void znan9YRQ4Hk()
	{
		((Selector)FamilyComboBox).SelectionChanged += biCnxNlSsTG;
		((Selector)TypeComboBox).SelectionChanged += NZcnxcyBL0K;
	}

	private void O8En9dPdonj()
	{
		((Selector)FamilyComboBox).SelectionChanged -= biCnxNlSsTG;
		((Selector)TypeComboBox).SelectionChanged -= NZcnxcyBL0K;
	}

	private void dxWn9pwIgvg()
	{
		((TextBoxBase)OffsetXTextBox).TextChanged += VLlnxJPu2W1;
		((TextBoxBase)OffsetYTextBox).TextChanged += VLlnxJPu2W1;
		((TextBoxBase)RotationTextBox).TextChanged += HN5nxDElMy4;
		((System.Windows.Controls.Primitives.ToggleButton)MirrorXCheckBox).Checked += HMYnxbUxZDS;
		((System.Windows.Controls.Primitives.ToggleButton)MirrorXCheckBox).Unchecked += HMYnxbUxZDS;
		((System.Windows.Controls.Primitives.ToggleButton)MirrorYCheckBox).Checked += HMYnxbUxZDS;
		((System.Windows.Controls.Primitives.ToggleButton)MirrorYCheckBox).Unchecked += HMYnxbUxZDS;
	}

	private void Y96n9tHVR9q()
	{
		((TextBoxBase)OffsetXTextBox).TextChanged -= VLlnxJPu2W1;
		((TextBoxBase)OffsetYTextBox).TextChanged -= VLlnxJPu2W1;
		((TextBoxBase)RotationTextBox).TextChanged -= HN5nxDElMy4;
		((System.Windows.Controls.Primitives.ToggleButton)MirrorXCheckBox).Checked -= HMYnxbUxZDS;
		((System.Windows.Controls.Primitives.ToggleButton)MirrorXCheckBox).Unchecked -= HMYnxbUxZDS;
		((System.Windows.Controls.Primitives.ToggleButton)MirrorYCheckBox).Checked -= HMYnxbUxZDS;
		((System.Windows.Controls.Primitives.ToggleButton)MirrorYCheckBox).Unchecked -= HMYnxbUxZDS;
	}

	private void zDen9zNnf57()
	{
		aLonxWaxHGC.Clear();
		try
		{
			List<FamilySymbol> list = new FilteredElementCollector(jslnxfYPxjW).OfClass(typeof(FamilySymbol)).Cast<FamilySymbol>().Where((FamilySymbol sym) =>
			{
				if (sym != null && sym.Category?.Id.bqynAg4Pog4() == -2000100)
				{
					return true;
				}
				return sym != null && sym.Category?.Id.bqynAg4Pog4() == -2001330;
			})
				.ToList();
			if (list.Count == 0)
			{
				TaskDialog.Show("Thong bao", "Khong tim thay Family cot nao trong du an.");
				return;
			}
			foreach (FamilySymbol item in list)
			{
				if (item != null && item.Family != null)
				{
					string text = item.Family.Name;
					if (string.IsNullOrWhiteSpace(text))
					{
						text = "Unknown Family";
					}
					if (!aLonxWaxHGC.ContainsKey(text))
					{
						aLonxWaxHGC[text] = new List<FamilySymbol>();
					}
					aLonxWaxHGC[text].Add(item);
				}
			}
			List<string> list2 = aLonxWaxHGC.Keys.OrderBy((string f) => f).ToList();
			((ItemsControl)FamilyComboBox).ItemsSource = list2;
			if (string.IsNullOrWhiteSpace(UDbnxI6wTN1.LastFamilyName) || !aLonxWaxHGC.ContainsKey(UDbnxI6wTN1.LastFamilyName))
			{
				if (list2.Count > 0)
				{
					((Selector)FamilyComboBox).SelectedIndex = 0;
				}
				return;
			}
			((Selector)FamilyComboBox).SelectedItem = UDbnxI6wTN1.LastFamilyName;
			if (!string.IsNullOrWhiteSpace(UDbnxI6wTN1.LastTypeName))
			{
				FamilySymbol familySymbol = aLonxWaxHGC[UDbnxI6wTN1.LastFamilyName].FirstOrDefault((FamilySymbol familySymbol_0) => familySymbol_0.Name.Equals(UDbnxI6wTN1.LastTypeName, StringComparison.OrdinalIgnoreCase));
				if (familySymbol != null)
				{
					((Selector)TypeComboBox).SelectedItem = familySymbol;
				}
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", "Khong the nap danh sach cot: " + ex.Message);
		}
	}

	private void w37nxVRDUgi()
	{
		try
		{
			List<Level> list = (from Level l in new FilteredElementCollector(jslnxfYPxjW).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList();
			((ItemsControl)BaseLevelComboBox).ItemsSource = list;
			((ItemsControl)TopLevelComboBox).ItemsSource = list;
			if (jslnxfYPxjW.ActiveView is ViewPlan { GenLevel: not null } viewPlan)
			{
				Level fhFTd2BwZqF = viewPlan.GenLevel;
				((Selector)BaseLevelComboBox).SelectedItem = fhFTd2BwZqF;
				Level level = list.FirstOrDefault((Level l) => l.Elevation > fhFTd2BwZqF.Elevation);
				if (level != null)
				{
					((Selector)TopLevelComboBox).SelectedItem = level;
				}
				else
				{
					((Selector)TopLevelComboBox).SelectedItem = fhFTd2BwZqF;
				}
			}
			else if (list.Count > 0)
			{
				((Selector)BaseLevelComboBox).SelectedIndex = 0;
				if (list.Count <= 1)
				{
					((Selector)TopLevelComboBox).SelectedIndex = 0;
				}
				else
				{
					((Selector)TopLevelComboBox).SelectedIndex = 1;
				}
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", "Khong the tai danh sach Level: " + ex.Message);
		}
	}

	private void aHXnxn7eXdp()
	{
		try
		{
			T1RnxSNqvs4 = new FilteredElementCollector(jslnxfYPxjW, jslnxfYPxjW.ActiveView.Id).OfClass(typeof(Autodesk.Revit.DB.Grid)).Cast<Autodesk.Revit.DB.Grid>().ToList();
			List<x9MkwoTdBNU2EYOuabfB> list = wyknxXqB1Vo(T1RnxSNqvs4);
			IvrnxylOeMq.Clear();
			int num = 0;
			FamilySymbol symbol = null;
			if (((Selector)TypeComboBox).SelectedItem is FamilySymbol familySymbol)
			{
				symbol = familySymbol;
			}
			foreach (x9MkwoTdBNU2EYOuabfB item in list)
			{
				IvrnxylOeMq.Add(new zytbDgTdmGJbsMBgDevV
				{
					Id = num++,
					Point = item.Point,
					Symbol = symbol,
					OffsetX = 0.0,
					OffsetY = 0.0,
					RotationAngle = 0.0,
					MirrorX = false,
					MirrorY = false,
					IsSelected = false,
					GridAName = item.GridA.Name,
					GridBName = item.GridB.Name,
					Justification = "CenterRadio"
				});
			}
			Kqgnxs2Sti3();
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Loi", "Khong the khoi tao luoi va cot: " + ex.Message);
		}
	}

	private void Kqgnxs2Sti3()
	{
		Fj8nx5WFAid = double.MaxValue;
		hehnxuwX9fB = double.MinValue;
		A1Znx1LHlBo = double.MaxValue;
		Nf1nx7XCeNJ = double.MinValue;
		bool flag = false;
		foreach (Autodesk.Revit.DB.Grid item in T1RnxSNqvs4)
		{
			Curve curve = item.Curve;
			if (!(curve == null))
			{
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				Fj8nx5WFAid = Math.Min(Fj8nx5WFAid, Math.Min(endPoint.X, endPoint2.X));
				hehnxuwX9fB = Math.Max(hehnxuwX9fB, Math.Max(endPoint.X, endPoint2.X));
				A1Znx1LHlBo = Math.Min(A1Znx1LHlBo, Math.Min(endPoint.Y, endPoint2.Y));
				Nf1nx7XCeNJ = Math.Max(Nf1nx7XCeNJ, Math.Max(endPoint.Y, endPoint2.Y));
				flag = true;
			}
		}
		foreach (zytbDgTdmGJbsMBgDevV item2 in IvrnxylOeMq)
		{
			Fj8nx5WFAid = Math.Min(Fj8nx5WFAid, item2.Point.X);
			hehnxuwX9fB = Math.Max(hehnxuwX9fB, item2.Point.X);
			A1Znx1LHlBo = Math.Min(A1Znx1LHlBo, item2.Point.Y);
			Nf1nx7XCeNJ = Math.Max(Nf1nx7XCeNJ, item2.Point.Y);
			flag = true;
		}
		if (!flag)
		{
			Fj8nx5WFAid = -50.0;
			hehnxuwX9fB = 50.0;
			A1Znx1LHlBo = -50.0;
			Nf1nx7XCeNJ = 50.0;
		}
	}

	private void AutoFit()
	{
		double num = ((FrameworkElement)DrawingCanvas).ActualWidth;
		double num2 = ((FrameworkElement)DrawingCanvas).ActualHeight;
		if (!(num > 0.0))
		{
			num = 700.0;
		}
		if (!(num2 > 0.0))
		{
			num2 = 600.0;
		}
		double num3 = hehnxuwX9fB - Fj8nx5WFAid;
		double num4 = Nf1nx7XCeNJ - A1Znx1LHlBo;
		if (!(num3 > 0.0))
		{
			num3 = 1.0;
		}
		if (!(num4 > 0.0))
		{
			num4 = 1.0;
		}
		ngbnxOIQLND = 45.0;
		RaOnxqJ9YA5 = 45.0;
		double val = (num - ngbnxOIQLND * 2.0) / num3;
		double val2 = (num2 - RaOnxqJ9YA5 * 2.0) / num4;
		dGnnx8YREGL = Math.Min(val, val2);
		if (dGnnx8YREGL <= 0.0)
		{
			dGnnx8YREGL = 1.0;
		}
		CanvasScaleTransform.ScaleX = 1.0;
		CanvasScaleTransform.ScaleY = 1.0;
		N7Ynx4mK28Q.X = 0.0;
		N7Ynx4mK28Q.Y = 0.0;
	}

	private double W05nxHxJcwo(double double_7)
	{
		return ngbnxOIQLND + (double_7 - Fj8nx5WFAid) * dGnnx8YREGL;
	}

	private double XCnnxUpS7fM(double double_7)
	{
		return RaOnxqJ9YA5 + (Nf1nx7XCeNJ - double_7) * dGnnx8YREGL;
	}

	private Point e3CnxLI0B8I(Point point_2)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform n7Ynx4mK28Q = N7Ynx4mK28Q;
		double num = (point_2.X - n7Ynx4mK28Q.X) / canvasScaleTransform.ScaleX;
		double num2 = (point_2.Y - n7Ynx4mK28Q.Y) / canvasScaleTransform.ScaleY;
		double num3 = (num - ngbnxOIQLND) / dGnnx8YREGL + Fj8nx5WFAid;
		double num4 = Nf1nx7XCeNJ - (num2 - RaOnxqJ9YA5) / dGnnx8YREGL;
		return new Point(num3, num4);
	}

	private void f8AnxCVQPFh()
	{
		//IL_044a: Unknown result type (might be due to invalid IL or missing references)
		((System.Windows.Controls.Panel)DrawingCanvas).Children.Clear();
		((System.Windows.Controls.Panel)DrawingCanvas).Children.Add((UIElement)SelectionBox);
		System.Windows.Media.Color color = (System.Windows.Media.Color)FindResource("PrimaryColor");
		_ = (System.Windows.Media.Color)FindResource("TextDisabledColor");
		System.Windows.Media.Color color2 = (System.Windows.Media.Color)FindResource("AccentColor");
		foreach (Autodesk.Revit.DB.Grid item in T1RnxSNqvs4)
		{
			Curve curve = item.Curve;
			if (!(curve == null))
			{
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				double num = W05nxHxJcwo(endPoint.X);
				double num2 = XCnnxUpS7fM(endPoint.Y);
				double num3 = W05nxHxJcwo(endPoint2.X);
				double num4 = XCnnxUpS7fM(endPoint2.Y);
				System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
				line.X1 = num;
				line.Y1 = num2;
				line.X2 = num3;
				line.Y2 = num4;
				line.Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(65, 65, 80));
				line.StrokeThickness = 1.0;
				line.StrokeDashArray = new DoubleCollection(new double[2] { 5.0, 5.0 });
				System.Windows.Shapes.Line element = line;
				((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(element);
				uoQnxiCQtak(item.Name, num, num2);
				uoQnxiCQtak(item.Name, num3, num4);
			}
		}
		foreach (zytbDgTdmGJbsMBgDevV item2 in IvrnxylOeMq)
		{
			FamilySymbol symbol = item2.Symbol;
			if (symbol == null)
			{
				continue;
			}
			double double_ = 0.984;
			double double_2 = 0.984;
			cqpnxQkNCJa(symbol, out double_, out double_2);
			if (!(jslnxfYPxjW.ActiveView is ViewPlan viewPlan))
			{
				continue;
			}
			XYZ xyz_ = viewPlan.RightDirection.Normalize();
			XYZ xyz_2 = viewPlan.UpDirection.Normalize();
			XYZ xYZ = WpTnxRLMwwm(item2, xyz_, xyz_2);
			XYZ xYZ2 = item2.Point + xYZ;
			double num5 = W05nxHxJcwo(xYZ2.X);
			double num6 = XCnnxUpS7fM(xYZ2.Y);
			if (item2.OffsetX != 0.0 || item2.OffsetY != 0.0 || item2.Justification != "CenterRadio")
			{
				double x = W05nxHxJcwo(item2.Point.X);
				double y = XCnnxUpS7fM(item2.Point.Y);
				System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
				line.X1 = x;
				line.Y1 = y;
				line.X2 = num5;
				line.Y2 = num6;
				line.Stroke = new SolidColorBrush(color2);
				line.StrokeThickness = 1.0;
				line.StrokeDashArray = new DoubleCollection(new double[2] { 3.0, 3.0 });
				line.IsHitTestVisible = false;
				System.Windows.Shapes.Line element2 = line;
				((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(element2);
			}
			double num7 = double_ * dGnnx8YREGL;
			double num8 = double_2 * dGnnx8YREGL;
			double num9 = 12.0;
			if (!(num7 >= num9) || num8 < num9)
			{
				if (double_2 <= 0.0 || !(double_ > 0.0))
				{
					num7 = num9;
					num8 = num9;
				}
				else
				{
					double num10 = double_ / double_2;
					if (double_ <= double_2)
					{
						num7 = num9;
						num8 = num9 / num10;
					}
					else
					{
						num7 = num9 * num10;
						num8 = num9;
					}
				}
			}
			System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle
			{
				Width = num7,
				Height = num8,
				StrokeThickness = (item2.IsSelected ? 2.5 : 1.5),
				Stroke = (item2.IsSelected ? new SolidColorBrush(color) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(225, 225, 240))),
				Fill = (item2.IsSelected ? new SolidColorBrush(System.Windows.Media.Color.FromArgb(120, color.R, color.G, color.B)) : new SolidColorBrush(System.Windows.Media.Color.FromArgb(90, 80, 85, 105))),
				Tag = item2
			};
			Canvas.SetLeft(rectangle, num5 - num7 / 2.0);
			Canvas.SetTop(rectangle, num6 - num8 / 2.0);
			rectangle.RenderTransformOrigin = new Point(0.5, 0.5);
			RotateTransform renderTransform = new RotateTransform
			{
				Angle = item2.RotationAngle
			};
			rectangle.RenderTransform = renderTransform;
			((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(rectangle);
			System.Windows.Shapes.Ellipse element3 = new System.Windows.Shapes.Ellipse
			{
				Width = 5.0,
				Height = 5.0,
				Fill = new SolidColorBrush(color2),
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element3, W05nxHxJcwo(item2.Point.X) - 2.5);
			Canvas.SetTop(element3, XCnnxUpS7fM(item2.Point.Y) - 2.5);
			((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(element3);
			double num11 = Math.Max(num7, num8) / 2.0 + 2.0;
			TextBlock child = new TextBlock
			{
				Text = symbol.Name,
				FontSize = 8.5,
				Foreground = ((!item2.IsSelected) ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(180, 180, 195)) : new SolidColorBrush(color)),
				HorizontalAlignment = HorizontalAlignment.Center,
				VerticalAlignment = VerticalAlignment.Center,
				FontWeight = (item2.IsSelected ? FontWeights.Bold : FontWeights.Normal),
				IsHitTestVisible = false
			};
			Border element4 = new Border
			{
				Child = child,
				Width = 100.0,
				Height = 14.0,
				IsHitTestVisible = false
			};
			Canvas.SetLeft(element4, num5 - 50.0);
			Canvas.SetTop(element4, num6 + num11);
			((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(element4);
		}
	}

	private void uoQnxiCQtak(string string_0, double double_7, double double_8)
	{
		_ = (System.Windows.Media.Color)FindResource("PrimaryColor");
		System.Windows.Media.Color color = (System.Windows.Media.Color)FindResource("TextPrimaryColor");
		System.Windows.Shapes.Ellipse element = new System.Windows.Shapes.Ellipse
		{
			Width = 20.0,
			Height = 20.0,
			Fill = new SolidColorBrush(System.Windows.Media.Color.FromRgb(15, 15, 26)),
			Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(90, 90, 110)),
			StrokeThickness = 1.2,
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element, double_7 - 10.0);
		Canvas.SetTop(element, double_8 - 10.0);
		((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(element);
		TextBlock child = new TextBlock
		{
			Text = string_0,
			FontSize = 10.0,
			FontWeight = FontWeights.Bold,
			Foreground = new SolidColorBrush(color),
			HorizontalAlignment = HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		Border element2 = new Border
		{
			Width = 20.0,
			Height = 20.0,
			Child = child,
			IsHitTestVisible = false
		};
		Canvas.SetLeft(element2, double_7 - 10.0);
		Canvas.SetTop(element2, double_8 - 10.0);
		((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(element2);
	}

	private void Xh6nxeW3BP0(object sender, MouseWheelEventArgs e)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform n7Ynx4mK28Q = N7Ynx4mK28Q;
		double num = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
		double num2 = canvasScaleTransform.ScaleX * num;
		if (num2 >= 0.05 && !(num2 > 80.0))
		{
			Point position = e.GetPosition((UIElement)sender);
			double num3 = (position.X - n7Ynx4mK28Q.X) / canvasScaleTransform.ScaleX;
			double num4 = (position.Y - n7Ynx4mK28Q.Y) / canvasScaleTransform.ScaleY;
			canvasScaleTransform.ScaleX = num2;
			canvasScaleTransform.ScaleY = num2;
			n7Ynx4mK28Q.X = position.X - num3 * num2;
			n7Ynx4mK28Q.Y = position.Y - num4 * num2;
			e.Handled = true;
		}
	}

	private void uv9nxlRGnRK(object sender, MouseButtonEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		Point position = e.GetPosition((UIElement)sender);
		int num = -1;
		double num2 = double.MaxValue;
		for (int i = 0; i < IvrnxylOeMq.Count; i++)
		{
			zytbDgTdmGJbsMBgDevV zytbDgTdmGJbsMBgDevV2 = IvrnxylOeMq[i];
			if (jslnxfYPxjW.ActiveView is ViewPlan viewPlan)
			{
				XYZ xyz_ = viewPlan.RightDirection.Normalize();
				XYZ xyz_2 = viewPlan.UpDirection.Normalize();
				XYZ xYZ = WpTnxRLMwwm(zytbDgTdmGJbsMBgDevV2, xyz_, xyz_2);
				XYZ xYZ2 = zytbDgTdmGJbsMBgDevV2.Point + xYZ;
				double num3 = W05nxHxJcwo(xYZ2.X);
				double num4 = XCnnxUpS7fM(xYZ2.Y);
				ScaleTransform canvasScaleTransform = CanvasScaleTransform;
				TranslateTransform n7Ynx4mK28Q = N7Ynx4mK28Q;
				double num5 = num3 * canvasScaleTransform.ScaleX + n7Ynx4mK28Q.X;
				double num6 = num4 * canvasScaleTransform.ScaleY + n7Ynx4mK28Q.Y;
				double num7 = Math.Sqrt(Math.Pow(num5 - position.X, 2.0) + Math.Pow(num6 - position.Y, 2.0));
				if (num7 < num2)
				{
					num2 = num7;
					num = i;
				}
			}
		}
		double num8 = 25.0;
		if (num >= 0 && num2 < num8)
		{
			zytbDgTdmGJbsMBgDevV zytbDgTdmGJbsMBgDevV3 = IvrnxylOeMq[num];
			if ((Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2)
			{
				zytbDgTdmGJbsMBgDevV3.IsSelected = !zytbDgTdmGJbsMBgDevV3.IsSelected;
			}
			else
			{
				foreach (zytbDgTdmGJbsMBgDevV item in IvrnxylOeMq)
				{
					if (item.Id != zytbDgTdmGJbsMBgDevV3.Id)
					{
						item.IsSelected = false;
					}
				}
				zytbDgTdmGJbsMBgDevV3.IsSelected = !zytbDgTdmGJbsMBgDevV3.IsSelected;
			}
			CqLnxT2cCBJ();
			f8AnxCVQPFh();
		}
		else
		{
			VHpnxElrA4S = true;
			UhHnxKBrlPE = e.GetPosition((IInputElement)DrawingCanvas);
			((FrameworkElement)SelectionBox).Width = 0.0;
			((FrameworkElement)SelectionBox).Height = 0.0;
			Canvas.SetLeft((UIElement)SelectionBox, UhHnxKBrlPE.X);
			Canvas.SetTop((UIElement)SelectionBox, UhHnxKBrlPE.Y);
			((UIElement)SelectionBox).Visibility = System.Windows.Visibility.Visible;
			((UIElement)sender).CaptureMouse();
		}
	}

	private void DhhnxMevFvj(object sender, MouseButtonEventArgs e)
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Invalid comparison between Unknown and I4
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if (!VHpnxElrA4S)
		{
			return;
		}
		VHpnxElrA4S = false;
		((UIElement)SelectionBox).Visibility = System.Windows.Visibility.Collapsed;
		((UIElement)sender).ReleaseMouseCapture();
		Point position = e.GetPosition((IInputElement)DrawingCanvas);
		double num = Math.Min(UhHnxKBrlPE.X, position.X);
		double num2 = Math.Min(UhHnxKBrlPE.Y, position.Y);
		double num3 = Math.Abs(UhHnxKBrlPE.X - position.X);
		double num4 = Math.Abs(UhHnxKBrlPE.Y - position.Y);
		if (!(num3 <= 4.0) && num4 > 4.0)
		{
			if ((Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2)
			{
				foreach (zytbDgTdmGJbsMBgDevV item in IvrnxylOeMq)
				{
					item.IsSelected = false;
				}
			}
			foreach (zytbDgTdmGJbsMBgDevV item2 in IvrnxylOeMq)
			{
				if (jslnxfYPxjW.ActiveView is ViewPlan viewPlan)
				{
					XYZ xyz_ = viewPlan.RightDirection.Normalize();
					XYZ xyz_2 = viewPlan.UpDirection.Normalize();
					XYZ xYZ = WpTnxRLMwwm(item2, xyz_, xyz_2);
					XYZ xYZ2 = item2.Point + xYZ;
					double num5 = W05nxHxJcwo(xYZ2.X);
					double num6 = XCnnxUpS7fM(xYZ2.Y);
					if (num5 >= num && num5 <= num + num3 && num6 >= num2 && num6 <= num2 + num4)
					{
						item2.IsSelected = true;
					}
				}
			}
			CqLnxT2cCBJ();
			f8AnxCVQPFh();
		}
		else
		{
			if ((Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2)
			{
				return;
			}
			foreach (zytbDgTdmGJbsMBgDevV item3 in IvrnxylOeMq)
			{
				item3.IsSelected = false;
			}
			CqLnxT2cCBJ();
			f8AnxCVQPFh();
		}
	}

	private void c9Rnx9kXGge(object sender, MouseEventArgs e)
	{
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (!eZgnxaUX6YI)
		{
			if (VHpnxElrA4S)
			{
				Point position = e.GetPosition((IInputElement)DrawingCanvas);
				double length = Math.Min(UhHnxKBrlPE.X, position.X);
				double length2 = Math.Min(UhHnxKBrlPE.Y, position.Y);
				double width = Math.Abs(UhHnxKBrlPE.X - position.X);
				double height = Math.Abs(UhHnxKBrlPE.Y - position.Y);
				Canvas.SetLeft((UIElement)SelectionBox, length);
				Canvas.SetTop((UIElement)SelectionBox, length2);
				((FrameworkElement)SelectionBox).Width = width;
				((FrameworkElement)SelectionBox).Height = height;
			}
		}
		else
		{
			Point position2 = e.GetPosition((UIElement)sender);
			Vector val = position2 - EjinxgNo7I2;
			N7Ynx4mK28Q.X += val.X;
			N7Ynx4mK28Q.Y += val.Y;
			EjinxgNo7I2 = position2;
		}
	}

	private void bwWnxxXaD5b(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		eZgnxaUX6YI = true;
		EjinxgNo7I2 = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
		e.Handled = true;
	}

	private void WZZnxm5OlJJ(object sender, MouseButtonEventArgs e)
	{
		eZgnxaUX6YI = false;
		((UIElement)sender).ReleaseMouseCapture();
		e.Handled = true;
	}

	private void xmOnxje90DH(object sender, SizeChangedEventArgs e)
	{
		AutoFit();
		f8AnxCVQPFh();
	}

	private void biCnxNlSsTG(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)FamilyComboBox).SelectedItem is string key && aLonxWaxHGC.ContainsKey(key))
		{
			((ItemsControl)TypeComboBox).ItemsSource = aLonxWaxHGC[key];
			if (aLonxWaxHGC[key].Count > 0)
			{
				((Selector)TypeComboBox).SelectedIndex = 0;
			}
		}
		else
		{
			((ItemsControl)TypeComboBox).ItemsSource = null;
		}
	}

	private void NZcnxcyBL0K(object sender, SelectionChangedEventArgs e)
	{
		if (!(((Selector)TypeComboBox).SelectedItem is FamilySymbol familySymbol))
		{
			return;
		}
		List<zytbDgTdmGJbsMBgDevV> list = IvrnxylOeMq.Where((zytbDgTdmGJbsMBgDevV c) => c.IsSelected).ToList();
		if (list.Count <= 0)
		{
			UDbnxI6wTN1.LastFamilyName = familySymbol.Family.Name;
			UDbnxI6wTN1.LastTypeName = familySymbol.Name;
			UDbnxI6wTN1.Save();
			foreach (zytbDgTdmGJbsMBgDevV item in IvrnxylOeMq)
			{
				if (!item.IsSelected && (item.Symbol == null || item.Symbol.Family.Name == familySymbol.Family.Name))
				{
					item.Symbol = familySymbol;
				}
				else if (item.Symbol == null)
				{
					item.Symbol = familySymbol;
				}
			}
			f8AnxCVQPFh();
			return;
		}
		foreach (zytbDgTdmGJbsMBgDevV item2 in list)
		{
			item2.Symbol = familySymbol;
		}
		f8AnxCVQPFh();
	}

	private void CqLnxT2cCBJ()
	{
		List<zytbDgTdmGJbsMBgDevV> TFNTdObD0y9 = IvrnxylOeMq.Where((zytbDgTdmGJbsMBgDevV c) => c.IsSelected).ToList();
		if (TFNTdObD0y9.Count != 0)
		{
			SelectionInfoText.Text = $"Đã chọn: {TFNTdObD0y9.Count} cột";
			((UIElement)SelectionPropertiesPanel).IsEnabled = true;
			O8En9dPdonj();
			Y96n9tHVR9q();
			if (TFNTdObD0y9.Count != 1)
			{
				bool flag = TFNTdObD0y9.All((zytbDgTdmGJbsMBgDevV c) => c.Symbol?.Family?.Name == TFNTdObD0y9[0].Symbol?.Family?.Name);
				bool flag2 = TFNTdObD0y9.All((zytbDgTdmGJbsMBgDevV c) => c.Symbol?.Id == TFNTdObD0y9[0].Symbol?.Id);
				bool flag3 = TFNTdObD0y9.All((zytbDgTdmGJbsMBgDevV c) => Math.Abs(c.OffsetX - TFNTdObD0y9[0].OffsetX) < 0.001);
				bool flag4 = TFNTdObD0y9.All((zytbDgTdmGJbsMBgDevV c) => Math.Abs(c.OffsetY - TFNTdObD0y9[0].OffsetY) < 0.001);
				bool flag5 = TFNTdObD0y9.All((zytbDgTdmGJbsMBgDevV c) => Math.Abs(c.RotationAngle - TFNTdObD0y9[0].RotationAngle) < 0.001);
				bool flag6 = TFNTdObD0y9.All((zytbDgTdmGJbsMBgDevV c) => c.MirrorX == TFNTdObD0y9[0].MirrorX);
				bool flag7 = TFNTdObD0y9.All((zytbDgTdmGJbsMBgDevV c) => c.MirrorY == TFNTdObD0y9[0].MirrorY);
				if (!flag)
				{
					((Selector)FamilyComboBox).SelectedIndex = -1;
					((ItemsControl)TypeComboBox).ItemsSource = null;
				}
				else
				{
					string name = TFNTdObD0y9[0].Symbol.Family.Name;
					((Selector)FamilyComboBox).SelectedItem = name;
					if (aLonxWaxHGC.ContainsKey(name))
					{
						((ItemsControl)TypeComboBox).ItemsSource = aLonxWaxHGC[name];
						if (flag2)
						{
							FamilySymbol familySymbol = aLonxWaxHGC[name].FirstOrDefault((FamilySymbol t) => t.Id == TFNTdObD0y9[0].Symbol.Id);
							if (familySymbol != null)
							{
								((Selector)TypeComboBox).SelectedItem = familySymbol;
							}
						}
						else
						{
							((Selector)TypeComboBox).SelectedIndex = -1;
						}
					}
				}
				((System.Windows.Controls.TextBox)OffsetXTextBox).Text = (flag3 ? (TFNTdObD0y9[0].OffsetX * 304.8).ToString("0.##") : string.Empty);
				((System.Windows.Controls.TextBox)OffsetYTextBox).Text = ((!flag4) ? string.Empty : (TFNTdObD0y9[0].OffsetY * 304.8).ToString("0.##"));
				((System.Windows.Controls.TextBox)RotationTextBox).Text = ((!flag5) ? string.Empty : TFNTdObD0y9[0].RotationAngle.ToString("0.##"));
				((System.Windows.Controls.Primitives.ToggleButton)MirrorXCheckBox).IsChecked = ((!flag6) ? ((bool?)null) : new bool?(TFNTdObD0y9[0].MirrorX));
				((System.Windows.Controls.Primitives.ToggleButton)MirrorYCheckBox).IsChecked = ((!flag7) ? ((bool?)null) : new bool?(TFNTdObD0y9[0].MirrorY));
			}
			else
			{
				zytbDgTdmGJbsMBgDevV SalTdg1Bsr2 = TFNTdObD0y9[0];
				((System.Windows.Controls.TextBox)OffsetXTextBox).Text = (SalTdg1Bsr2.OffsetX * 304.8).ToString("0.##");
				((System.Windows.Controls.TextBox)OffsetYTextBox).Text = (SalTdg1Bsr2.OffsetY * 304.8).ToString("0.##");
				((System.Windows.Controls.TextBox)RotationTextBox).Text = SalTdg1Bsr2.RotationAngle.ToString("0.##");
				((System.Windows.Controls.Primitives.ToggleButton)MirrorXCheckBox).IsChecked = SalTdg1Bsr2.MirrorX;
				((System.Windows.Controls.Primitives.ToggleButton)MirrorYCheckBox).IsChecked = SalTdg1Bsr2.MirrorY;
				if (SalTdg1Bsr2.Symbol != null && SalTdg1Bsr2.Symbol.Family != null)
				{
					string name2 = SalTdg1Bsr2.Symbol.Family.Name;
					((Selector)FamilyComboBox).SelectedItem = name2;
					if (aLonxWaxHGC.ContainsKey(name2))
					{
						((ItemsControl)TypeComboBox).ItemsSource = aLonxWaxHGC[name2];
						FamilySymbol familySymbol2 = aLonxWaxHGC[name2].FirstOrDefault((FamilySymbol t) => t.Id == SalTdg1Bsr2.Symbol.Id);
						if (familySymbol2 != null)
						{
							((Selector)TypeComboBox).SelectedItem = familySymbol2;
						}
					}
				}
			}
			znan9YRQ4Hk();
			dxWn9pwIgvg();
			sGZnxPONDOE();
			return;
		}
		SelectionInfoText.Text = "Chưa chọn cột nào";
		((UIElement)SelectionPropertiesPanel).IsEnabled = false;
		Y96n9tHVR9q();
		((System.Windows.Controls.TextBox)OffsetXTextBox).Text = string.Empty;
		((System.Windows.Controls.TextBox)OffsetYTextBox).Text = string.Empty;
		((System.Windows.Controls.TextBox)RotationTextBox).Text = string.Empty;
		((System.Windows.Controls.Primitives.ToggleButton)MirrorXCheckBox).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)MirrorYCheckBox).IsChecked = false;
		dxWn9pwIgvg();
		O8En9dPdonj();
		if (string.IsNullOrWhiteSpace(UDbnxI6wTN1.LastFamilyName) || !aLonxWaxHGC.ContainsKey(UDbnxI6wTN1.LastFamilyName))
		{
			List<string> list = aLonxWaxHGC.Keys.OrderBy((string f) => f).ToList();
			if (list.Count > 0)
			{
				((Selector)FamilyComboBox).SelectedIndex = 0;
				if (aLonxWaxHGC.ContainsKey(list[0]))
				{
					((ItemsControl)TypeComboBox).ItemsSource = aLonxWaxHGC[list[0]];
					if (aLonxWaxHGC[list[0]].Count > 0)
					{
						((Selector)TypeComboBox).SelectedIndex = 0;
					}
				}
			}
		}
		else
		{
			((Selector)FamilyComboBox).SelectedItem = UDbnxI6wTN1.LastFamilyName;
			((ItemsControl)TypeComboBox).ItemsSource = aLonxWaxHGC[UDbnxI6wTN1.LastFamilyName];
			if (!string.IsNullOrWhiteSpace(UDbnxI6wTN1.LastTypeName))
			{
				FamilySymbol familySymbol3 = aLonxWaxHGC[UDbnxI6wTN1.LastFamilyName].FirstOrDefault((FamilySymbol t) => t.Name.Equals(UDbnxI6wTN1.LastTypeName, StringComparison.OrdinalIgnoreCase));
				if (familySymbol3 != null)
				{
					((Selector)TypeComboBox).SelectedItem = familySymbol3;
				}
			}
		}
		znan9YRQ4Hk();
		n1Jn9Fl6bMY();
		((System.Windows.Controls.Primitives.ToggleButton)TopLeftRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)TopCenterRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)TopRightRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)CenterLeftRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)CenterRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)CenterRightRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)BottomLeftRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)BottomCenterRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)BottomRightRadio).IsChecked = false;
		kk5n9A5LALG();
	}

	private void Ycnnx361igo(object sender, RoutedEventArgs e)
	{
		if (sender is RadioButton { IsChecked: var isChecked } radioButton && isChecked == true)
		{
			NtEnxZ57FC6(radioButton.Name);
		}
	}

	private void NtEnxZ57FC6(string string_0)
	{
		List<zytbDgTdmGJbsMBgDevV> list = IvrnxylOeMq.Where((zytbDgTdmGJbsMBgDevV c) => c.IsSelected).ToList();
		if (list.Count == 0)
		{
			return;
		}
		foreach (zytbDgTdmGJbsMBgDevV item in list)
		{
			item.Justification = string_0;
			item.OffsetX = 0.0;
			item.OffsetY = 0.0;
		}
		n1Jn9Fl6bMY();
		Y96n9tHVR9q();
		((System.Windows.Controls.TextBox)OffsetXTextBox).Text = "0";
		((System.Windows.Controls.TextBox)OffsetYTextBox).Text = "0";
		dxWn9pwIgvg();
		kk5n9A5LALG();
		f8AnxCVQPFh();
	}

	private void sGZnxPONDOE()
	{
		List<zytbDgTdmGJbsMBgDevV> list = IvrnxylOeMq.Where((zytbDgTdmGJbsMBgDevV c) => c.IsSelected).ToList();
		if (list.Count == 0)
		{
			return;
		}
		n1Jn9Fl6bMY();
		((System.Windows.Controls.Primitives.ToggleButton)TopLeftRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)TopCenterRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)TopRightRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)CenterLeftRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)CenterRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)CenterRightRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)BottomLeftRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)BottomCenterRadio).IsChecked = false;
		((System.Windows.Controls.Primitives.ToggleButton)BottomRightRadio).IsChecked = false;
		if (list.Count > 0)
		{
			zytbDgTdmGJbsMBgDevV UOPTdKSBL99 = list[0];
			if (list.All((zytbDgTdmGJbsMBgDevV c) => c.Justification == UOPTdKSBL99.Justification))
			{
				switch (UOPTdKSBL99.Justification)
				{
				case "CenterLeftRadio":
					((System.Windows.Controls.Primitives.ToggleButton)CenterLeftRadio).IsChecked = true;
					break;
				case "BottomCenterRadio":
					((System.Windows.Controls.Primitives.ToggleButton)BottomCenterRadio).IsChecked = true;
					break;
				case "BottomLeftRadio":
					((System.Windows.Controls.Primitives.ToggleButton)BottomLeftRadio).IsChecked = true;
					break;
				case "CenterRightRadio":
					((System.Windows.Controls.Primitives.ToggleButton)CenterRightRadio).IsChecked = true;
					break;
				case "TopCenterRadio":
					((System.Windows.Controls.Primitives.ToggleButton)TopCenterRadio).IsChecked = true;
					break;
				case "TopLeftRadio":
					((System.Windows.Controls.Primitives.ToggleButton)TopLeftRadio).IsChecked = true;
					break;
				case "TopRightRadio":
					((System.Windows.Controls.Primitives.ToggleButton)TopRightRadio).IsChecked = true;
					break;
				case "BottomRightRadio":
					((System.Windows.Controls.Primitives.ToggleButton)BottomRightRadio).IsChecked = true;
					break;
				case "CenterRadio":
					((System.Windows.Controls.Primitives.ToggleButton)CenterRadio).IsChecked = true;
					break;
				}
			}
		}
		kk5n9A5LALG();
	}

	private XYZ WpTnxRLMwwm(zytbDgTdmGJbsMBgDevV zytbDgTdmGJbsMBgDevV_0, XYZ xyz_0, XYZ xyz_1)
	{
		if (zytbDgTdmGJbsMBgDevV_0 == null)
		{
			return XYZ.Zero;
		}
		FamilySymbol symbol = zytbDgTdmGJbsMBgDevV_0.Symbol;
		if (symbol == null)
		{
			return XYZ.Zero;
		}
		double double_ = 0.984;
		double double_2 = 0.984;
		cqpnxQkNCJa(symbol, out double_, out double_2);
		double num = zytbDgTdmGJbsMBgDevV_0.RotationAngle * Math.PI / 180.0;
		double num2 = Math.Abs(Math.Cos(num));
		double num3 = Math.Abs(Math.Sin(num));
		double num4 = num2 * double_ + num3 * double_2;
		double num5 = num3 * double_ + num2 * double_2;
		double num6 = 0.0;
		double num7 = 0.0;
		switch (zytbDgTdmGJbsMBgDevV_0.Justification)
		{
		case "CenterLeftRadio":
			num6 = num4 / 2.0;
			num7 = 0.0;
			break;
		case "TopCenterRadio":
			num6 = 0.0;
			num7 = (0.0 - num5) / 2.0;
			break;
		case "CenterRadio":
			num6 = 0.0;
			num7 = 0.0;
			break;
		case "BottomRightRadio":
			num6 = (0.0 - num4) / 2.0;
			num7 = num5 / 2.0;
			break;
		case "BottomCenterRadio":
			num6 = 0.0;
			num7 = num5 / 2.0;
			break;
		case "TopRightRadio":
			num6 = (0.0 - num4) / 2.0;
			num7 = (0.0 - num5) / 2.0;
			break;
		case "CenterRightRadio":
			num6 = (0.0 - num4) / 2.0;
			num7 = 0.0;
			break;
		case "TopLeftRadio":
			num6 = num4 / 2.0;
			num7 = (0.0 - num5) / 2.0;
			break;
		case "BottomLeftRadio":
			num6 = num4 / 2.0;
			num7 = num5 / 2.0;
			break;
		}
		if (zytbDgTdmGJbsMBgDevV_0.MirrorX)
		{
			num6 = 0.0 - num6;
		}
		if (zytbDgTdmGJbsMBgDevV_0.MirrorY)
		{
			num7 = 0.0 - num7;
		}
		double value = num6 + zytbDgTdmGJbsMBgDevV_0.OffsetX;
		double value2 = num7 + zytbDgTdmGJbsMBgDevV_0.OffsetY;
		return xyz_0.Multiply(value) + xyz_1.Multiply(value2);
	}

	private void VLlnxJPu2W1(object sender, TextChangedEventArgs e)
	{
		List<zytbDgTdmGJbsMBgDevV> list = IvrnxylOeMq.Where((zytbDgTdmGJbsMBgDevV c) => c.IsSelected).ToList();
		if (list.Count == 0)
		{
			return;
		}
		bool flag = false;
		if (!string.IsNullOrWhiteSpace(((System.Windows.Controls.TextBox)OffsetXTextBox).Text) && double.TryParse(((System.Windows.Controls.TextBox)OffsetXTextBox).Text, out var result))
		{
			double offsetX = result / 304.8;
			foreach (zytbDgTdmGJbsMBgDevV item in list)
			{
				item.OffsetX = offsetX;
			}
			flag = true;
		}
		if (!string.IsNullOrWhiteSpace(((System.Windows.Controls.TextBox)OffsetYTextBox).Text) && double.TryParse(((System.Windows.Controls.TextBox)OffsetYTextBox).Text, out var result2))
		{
			double offsetY = result2 / 304.8;
			foreach (zytbDgTdmGJbsMBgDevV item2 in list)
			{
				item2.OffsetY = offsetY;
			}
			flag = true;
		}
		if (flag)
		{
			sGZnxPONDOE();
			f8AnxCVQPFh();
		}
	}

	private void HN5nxDElMy4(object sender, TextChangedEventArgs e)
	{
		List<zytbDgTdmGJbsMBgDevV> list = IvrnxylOeMq.Where((zytbDgTdmGJbsMBgDevV c) => c.IsSelected).ToList();
		if (list.Count == 0 || string.IsNullOrWhiteSpace(((System.Windows.Controls.TextBox)RotationTextBox).Text) || !double.TryParse(((System.Windows.Controls.TextBox)RotationTextBox).Text, out var result))
		{
			return;
		}
		foreach (zytbDgTdmGJbsMBgDevV item in list)
		{
			item.RotationAngle = result;
		}
		f8AnxCVQPFh();
	}

	private void HMYnxbUxZDS(object sender, RoutedEventArgs e)
	{
		List<zytbDgTdmGJbsMBgDevV> kkSTdoIQiLb = IvrnxylOeMq.Where((zytbDgTdmGJbsMBgDevV c) => c.IsSelected).ToList();
		if (kkSTdoIQiLb.Count == 0)
		{
			return;
		}
		bool? isChecked = ((System.Windows.Controls.Primitives.ToggleButton)MirrorXCheckBox).IsChecked;
		bool? isChecked2 = ((System.Windows.Controls.Primitives.ToggleButton)MirrorYCheckBox).IsChecked;
		if (!isChecked.HasValue && !isChecked2.HasValue)
		{
			return;
		}
		foreach (zytbDgTdmGJbsMBgDevV item in kkSTdoIQiLb)
		{
			if (isChecked.HasValue && item.MirrorX != isChecked.Value)
			{
				item.MirrorX = isChecked.Value;
				item.OffsetX = 0.0 - item.OffsetX;
			}
			if (isChecked2.HasValue && item.MirrorY != isChecked2.Value)
			{
				item.MirrorY = isChecked2.Value;
				item.OffsetY = 0.0 - item.OffsetY;
			}
		}
		Y96n9tHVR9q();
		if (kkSTdoIQiLb.Count == 1)
		{
			((System.Windows.Controls.TextBox)OffsetXTextBox).Text = (kkSTdoIQiLb[0].OffsetX * 304.8).ToString("0.##");
			((System.Windows.Controls.TextBox)OffsetYTextBox).Text = (kkSTdoIQiLb[0].OffsetY * 304.8).ToString("0.##");
		}
		else
		{
			bool flag = kkSTdoIQiLb.All((zytbDgTdmGJbsMBgDevV c) => Math.Abs(c.OffsetX - kkSTdoIQiLb[0].OffsetX) < 0.001);
			bool flag2 = kkSTdoIQiLb.All((zytbDgTdmGJbsMBgDevV c) => Math.Abs(c.OffsetY - kkSTdoIQiLb[0].OffsetY) < 0.001);
			((System.Windows.Controls.TextBox)OffsetXTextBox).Text = ((!flag) ? string.Empty : (kkSTdoIQiLb[0].OffsetX * 304.8).ToString("0.##"));
			((System.Windows.Controls.TextBox)OffsetYTextBox).Text = (flag2 ? (kkSTdoIQiLb[0].OffsetY * 304.8).ToString("0.##") : string.Empty);
		}
		dxWn9pwIgvg();
		sGZnxPONDOE();
		f8AnxCVQPFh();
	}

	private void zZanxvw39Vr(object sender, RoutedEventArgs e)
	{
		foreach (zytbDgTdmGJbsMBgDevV item in IvrnxylOeMq)
		{
			item.IsSelected = true;
		}
		CqLnxT2cCBJ();
		f8AnxCVQPFh();
	}

	private void K0RnxB1UUJw(object sender, RoutedEventArgs e)
	{
		foreach (zytbDgTdmGJbsMBgDevV item in IvrnxylOeMq)
		{
			item.IsSelected = false;
		}
		CqLnxT2cCBJ();
		f8AnxCVQPFh();
	}

	private void LHQnxGWXA1Y(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void R19nxh443by(object sender, RoutedEventArgs e)
	{
		if (IvrnxylOeMq.Count == 0)
		{
			TaskDialog.Show("Thong bao", "Khong co cot nao de dung.");
		}
		else if (jslnxfYPxjW.ActiveView is ViewPlan viewPlan)
		{
			Level level = ((Selector)BaseLevelComboBox).SelectedItem as Level;
			Level level2 = ((Selector)TopLevelComboBox).SelectedItem as Level;
			if (level == null || level2 == null)
			{
				TaskDialog.Show("Loi", "Vui long chon day du Tang chan va Tang dinh.");
				return;
			}
			if (level2.Elevation > level.Elevation)
			{
				Hide();
				int num = 0;
				using Transaction transaction = new Transaction(jslnxfYPxjW, "Dung cot tu mat bang canvas");
				transaction.Start();
				XYZ xyz_ = viewPlan.RightDirection.Normalize();
				XYZ xyz_2 = viewPlan.UpDirection.Normalize();
				foreach (zytbDgTdmGJbsMBgDevV item in IvrnxylOeMq)
				{
					FamilySymbol symbol = item.Symbol;
					if (symbol == null)
					{
						continue;
					}
					symbol = nlsnxw0CPWk(symbol);
					if (symbol == null)
					{
						continue;
					}
					XYZ xYZ = WpTnxRLMwwm(item, xyz_, xyz_2);
					XYZ xYZ2 = item.Point + xYZ;
					try
					{
						FamilyInstance familyInstance = jslnxfYPxjW.Create.NewFamilyInstance(xYZ2, symbol, level, (symbol.Category.Id.bqynAg4Pog4() == -2001330) ? StructuralType.Column : StructuralType.NonStructural);
						if (familyInstance != null)
						{
							num++;
							((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_BASE_LEVEL_PARAM)?.Set(level.Id);
							((Element)familyInstance).get_Parameter(BuiltInParameter.FAMILY_TOP_LEVEL_PARAM)?.Set(level2.Id);
							if (item.RotationAngle != 0.0)
							{
								Autodesk.Revit.DB.Line axis = Autodesk.Revit.DB.Line.CreateBound(xYZ2, xYZ2 + XYZ.BasisZ);
								double angle = item.RotationAngle * Math.PI / 180.0;
								ElementTransformUtils.RotateElement(jslnxfYPxjW, familyInstance.Id, axis, angle);
							}
						}
					}
					catch
					{
					}
				}
				if (num <= 0)
				{
					transaction.RollBack();
					TaskDialog.Show("Canh bao", "Khong co cot nao duoc dung.");
					Show();
					return;
				}
				transaction.Commit();
				TaskDialog.Show("Hoan thanh", $"Da dung {num} cot.");
				if (((Selector)TypeComboBox).SelectedItem is FamilySymbol familySymbol)
				{
					UDbnxI6wTN1.LastFamilyName = familySymbol.Family.Name;
					UDbnxI6wTN1.LastTypeName = familySymbol.Name;
					UDbnxI6wTN1.Save();
				}
				Close();
				return;
			}
			TaskDialog.Show("Canh bao", "Tang dinh phai co cao do lon hon Tang chan.");
		}
		else
		{
			TaskDialog.Show("Loi", "Vui long chay cong cu tren View Mat Bang.");
		}
	}

	private static FamilySymbol? nlsnxw0CPWk(FamilySymbol familySymbol_0)
	{
		if (!familySymbol_0.IsActive)
		{
			try
			{
				familySymbol_0.Activate();
			}
			catch (Exception ex)
			{
				TaskDialog.Show("Loi", "Khong the kich hoat loai cot: " + ex.Message);
				return null;
			}
		}
		return familySymbol_0;
	}

	private bool cqpnxQkNCJa(FamilySymbol familySymbol_0, out double double_7, out double double_8)
	{
		double_7 = 0.0;
		double_8 = 0.0;
		if (!ElTnxrQhVRa(familySymbol_0, BuiltInParameter.STRUCTURAL_SECTION_COMMON_WIDTH, out double_7) || !ElTnxrQhVRa(familySymbol_0, BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT, out double_8) || !(double_7 > 0.0) || !(double_8 > 0.0))
		{
			double_7 = HmYnx6YqZsk(familySymbol_0, new string[6] { "Width", "B", "b", "Width/Diameter", "Kich thuoc a", "a" });
			double_8 = HmYnx6YqZsk(familySymbol_0, new string[6] { "Depth", "H", "h", "Height", "Kich thuoc b", "b" });
			if (!(double_7 > 0.0))
			{
				double_7 = 0.984;
			}
			if (!(double_8 > 0.0))
			{
				double_8 = 0.984;
			}
			return true;
		}
		return true;
	}

	private static double HmYnx6YqZsk(Element element_0, IEnumerable<string> ienumerable_0)
	{
		foreach (string item in ienumerable_0)
		{
			Parameter parameter = element_0.LookupParameter(item);
			if (parameter != null && parameter.StorageType == StorageType.Double && parameter.HasValue)
			{
				return parameter.AsDouble();
			}
		}
		return 0.0;
	}

	private static bool ElTnxrQhVRa(Element element_0, BuiltInParameter builtInParameter_0, out double double_7)
	{
		double_7 = 0.0;
		Parameter parameter = element_0.get_Parameter(builtInParameter_0);
		if (parameter == null || parameter.StorageType != StorageType.Double || !parameter.HasValue)
		{
			return false;
		}
		double_7 = parameter.AsDouble();
		return true;
	}

	private List<x9MkwoTdBNU2EYOuabfB> wyknxXqB1Vo(IList<Autodesk.Revit.DB.Grid> ilist_0)
	{
		List<x9MkwoTdBNU2EYOuabfB> list = new List<x9MkwoTdBNU2EYOuabfB>();
		if (ilist_0 == null || ilist_0.Count < 2)
		{
			return list;
		}
		for (int i = 0; i < ilist_0.Count; i++)
		{
			Autodesk.Revit.DB.Grid grid = ilist_0[i];
			Curve curve = grid.Curve;
			if (curve == null)
			{
				continue;
			}
			for (int j = i + 1; j < ilist_0.Count; j++)
			{
				Autodesk.Revit.DB.Grid grid2 = ilist_0[j];
				Curve curve2 = grid2.Curve;
				if (curve2 == null)
				{
					continue;
				}
				try
				{
					if (curve.qO1np1TCxXM(curve2) == SetComparisonResult.Disjoint)
					{
						continue;
					}
					foreach (XYZ item in curve.nHrnp71Eh1Q(curve2))
					{
						list.Add(new x9MkwoTdBNU2EYOuabfB
						{
							Point = item,
							GridA = grid,
							GridB = grid2
						});
					}
				}
				catch
				{
				}
			}
		}
		return list;
	}


	[CompilerGenerated]
	private bool drOnx00oxLl(FamilySymbol familySymbol_0)
	{
		return familySymbol_0.Name.Equals(UDbnxI6wTN1.LastTypeName, StringComparison.OrdinalIgnoreCase);
	}

	internal static bool HlBPithaESBjx6MTW54n()
	{
		return E2RKJPhaKqmh7Za3T4KR == null;
	}
}

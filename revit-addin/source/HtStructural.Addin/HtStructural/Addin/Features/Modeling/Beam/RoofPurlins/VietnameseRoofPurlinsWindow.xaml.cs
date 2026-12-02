using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.UI.Core;
using Microsoft.Win32;
using HtStructural.Addin.Features.Rebar.Column.Main;
using HtStructural.Addin.Features.Modeling.SteelConnection;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.Beam.RoofPurlins;

using Parameter = Autodesk.Revit.DB.Parameter;

public partial class VietnameseRoofPurlinsWindow : BaseWindow, INotifyPropertyChanged, IComponentConnector, IStyleConnector
{
	public class rn9dqfTFtf6eUpvdonGL
	{
		[CompilerGenerated]
		private Plane wdVTFzVPeRI;

		[CompilerGenerated]
		private Element esCTYVK4Agb;

		[CompilerGenerated]
		private PlanarFace I9ITYnHBlRe;

		[CompilerGenerated]
		private string ML5TYsaDyXD;

		[CompilerGenerated]
		private List<XYZ> HHRTYH6HNV2;

		internal static object ePgEeGrXfIiOVXMDJB7P;

		public Plane Plane
		{
			[CompilerGenerated]
			get
			{
				return wdVTFzVPeRI;
			}
			[CompilerGenerated]
			set
			{
				wdVTFzVPeRI = value;
			}
		}

		public Element Element
		{
			[CompilerGenerated]
			get
			{
				return esCTYVK4Agb;
			}
			[CompilerGenerated]
			set
			{
				esCTYVK4Agb = value;
			}
		}

		public PlanarFace Face
		{
			[CompilerGenerated]
			get
			{
				return I9ITYnHBlRe;
			}
			[CompilerGenerated]
			set
			{
				I9ITYnHBlRe = value;
			}
		}

		public string Description
		{
			[CompilerGenerated]
			get
			{
				return ML5TYsaDyXD;
			}
			[CompilerGenerated]
			set
			{
				ML5TYsaDyXD = value;
			}
		}

		public List<XYZ> BoundaryPoints3D
		{
			[CompilerGenerated]
			get
			{
				return HHRTYH6HNV2;
			}
			[CompilerGenerated]
			set
			{
				HHRTYH6HNV2 = value;
			}
		}

		internal static bool GjTNX4rXIgP88XrsYR9R()
		{
			return ePgEeGrXfIiOVXMDJB7P == null;
		}
	}

	public class wIqjR5TYU5CnTWMlBQiC
	{
		[CompilerGenerated]
		private int C3sTYLIpAHf;

		[CompilerGenerated]
		private FamilySymbol IgkTYCtMjKb;

		[CompilerGenerated]
		private double OPtTYiVn6TK;

		[CompilerGenerated]
		private RoofBeamDirectionType pwjTYe9Xu0f;

		[CompilerGenerated]
		private System.Windows.Media.Color wn7TYlV12ls;

		internal static object Uj8K4jrXSr6Q6b8ucMi9;

		public int LayerIndex
		{
			[CompilerGenerated]
			get
			{
				return C3sTYLIpAHf;
			}
			[CompilerGenerated]
			set
			{
				C3sTYLIpAHf = value;
			}
		}

		public FamilySymbol BeamType
		{
			[CompilerGenerated]
			get
			{
				return IgkTYCtMjKb;
			}
			[CompilerGenerated]
			set
			{
				IgkTYCtMjKb = value;
			}
		}

		public double Spacing
		{
			[CompilerGenerated]
			get
			{
				return OPtTYiVn6TK;
			}
			[CompilerGenerated]
			set
			{
				OPtTYiVn6TK = value;
			}
		}

		public RoofBeamDirectionType DirectionType
		{
			[CompilerGenerated]
			get
			{
				return pwjTYe9Xu0f;
			}
			[CompilerGenerated]
			set
			{
				pwjTYe9Xu0f = value;
			}
		}

		public System.Windows.Media.Color Color
		{
			[CompilerGenerated]
			get
			{
				return wn7TYlV12ls;
			}
			[CompilerGenerated]
			set
			{
				wn7TYlV12ls = value;
			}
		}

		internal static bool V2DMyFrXWSlW6piQaDO4()
		{
			return Uj8K4jrXSr6Q6b8ucMi9 == null;
		}
	}

	[DataContract]
	private class PurlinSettings
	{
		internal static PurlinSettings A0KeyErX5wbpLyqirPpK;

		[DataMember]
		public bool Layer1Enabled { get; set; }

		[DataMember]
		public string Layer1BeamTypeId { get; set; }

		[DataMember]
		public double Layer1Spacing { get; set; }

		[DataMember]
		public int Layer1Direction { get; set; }

		[DataMember]
		public int Layer1ColorR { get; set; }

		[DataMember]
		public int Layer1ColorG { get; set; }

		[DataMember]
		public int Layer1ColorB { get; set; }

		[DataMember]
		public string Layer1ParameterName { get; set; }

		[DataMember]
		public bool Layer2Enabled { get; set; }

		[DataMember]
		public string Layer2BeamTypeId { get; set; }

		[DataMember]
		public double Layer2Spacing { get; set; }

		[DataMember]
		public int Layer2Direction { get; set; }

		[DataMember]
		public int Layer2ColorR { get; set; }

		[DataMember]
		public int Layer2ColorG { get; set; }

		[DataMember]
		public int Layer2ColorB { get; set; }

		[DataMember]
		public string Layer2ParameterName { get; set; }

		[DataMember]
		public bool Layer3Enabled { get; set; }

		[DataMember]
		public string Layer3BeamTypeId { get; set; }

		[DataMember]
		public double Layer3Spacing { get; set; }

		[DataMember]
		public int Layer3Direction { get; set; }

		[DataMember]
		public int Layer3ColorR { get; set; }

		[DataMember]
		public int Layer3ColorG { get; set; }

		[DataMember]
		public int Layer3ColorB { get; set; }

		[DataMember]
		public string Layer3ParameterName { get; set; }

		[DataMember]
		public double BaseOffsetZ { get; set; }

		[DataMember]
		public string SelectedFamilyId { get; set; }

		internal static bool wvTTLarXuBxmBR0WH5W8()
		{
			return A0KeyErX5wbpLyqirPpK == null;
		}
	}

	private readonly UIDocument MSMnLIAfOgV;

	private readonly UIApplication tdgnLy6ooEK;

	private readonly Document gWTnLS1SYMI;

	private readonly List<rn9dqfTFtf6eUpvdonGL> Ry4nLWbvFT6 = new List<rn9dqfTFtf6eUpvdonGL>();

	private readonly ObservableCollection<PurlinLayerConfig> gXVnL84ik6Q = new ObservableCollection<PurlinLayerConfig>();

	private List<Family> t6xnL5CakPO = new List<Family>();

	private List<BeamTypeWrapper> HQgnLuQZ084 = new List<BeamTypeWrapper>();

	private readonly ObservableCollection<string> xC2nL10IL3j = new ObservableCollection<string> { "<Tự động>" };

	private Family euPnL77yUTM;

	[CompilerGenerated]
	private readonly List<RoofBeamDirectionOption> hlxnLOFZI3v = new List<RoofBeamDirectionOption>
	{
		new RoofBeamDirectionOption(RoofBeamDirectionType.Horizontal, "Nằm ngang (Horizontal)"),
		new RoofBeamDirectionOption(RoofBeamDirectionType.Slope, "Dốc mái (Slope)")
	};

	private double ePTnLqBp0XZ = Math.PI / 6.0;

	private double rMAnLgXverU = Math.PI / 6.0;

	private double rvVnLaHLdXx = 1.0;

	private double ECFnLKIpJWK;

	private double oEunLEq75Ap;

	private bool MOtnL46ajGw = true;

	private Point uEZnLocEWt8;

	private bool dbFnLkT9sRn;

	private bool rvbnLAhfBxZ;

	private readonly ExternalEvent gCEnLFbhsTM;

	private readonly VietnameseRoofPurlinsHandler vetnLYEIDOG;

	private bool cPenLp2hpAP;

	private static object QXSO3nhajXDsGWsqiu6R;

	public ObservableCollection<PurlinLayerConfig> Layers => gXVnL84ik6Q;

	public List<BeamTypeWrapper> AvailableBeamTypes => HQgnLuQZ084;

	public ObservableCollection<string> AvailableParameterNames => xC2nL10IL3j;

	public List<RoofBeamDirectionOption> DirectionTypesList
	{
		[CompilerGenerated]
		get
		{
			return hlxnLOFZI3v;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public VietnameseRoofPurlinsWindow(UIDocument uidocument_1)
	{
		MSMnLIAfOgV = uidocument_1;
		tdgnLy6ooEK = uidocument_1?.Application;
		gWTnLS1SYMI = uidocument_1?.Document;
		vetnLYEIDOG = new VietnameseRoofPurlinsHandler(this);
		gCEnLFbhsTM = ExternalEvent.Create(vetnLYEIDOG);
		InitializeComponent();
		DataContext = this;
		m96nLn4XYWX();
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			vcXnLB3vh6u();
			LoadSavedSettings();
			JTfnL99mJHY();
		};
		if (gWTnLS1SYMI != null)
		{
			CUFnLsawZlg();
			return;
		}
		((UIElement)PickPlanesButton).IsEnabled = false;
		((UIElement)CreateButton).IsEnabled = false;
	}

	private void m96nLn4XYWX()
	{
		gXVnL84ik6Q.Clear();
		gXVnL84ik6Q.Add(new PurlinLayerConfig
		{
			LayerIndex = 1,
			IsEnabled = true,
			Spacing = 1200.0,
			Color = System.Windows.Media.Color.FromRgb(220, 50, 50),
			DirectionType = RoofBeamDirectionType.Horizontal
		});
		gXVnL84ik6Q.Add(new PurlinLayerConfig
		{
			LayerIndex = 2,
			IsEnabled = true,
			Spacing = 800.0,
			Color = System.Windows.Media.Color.FromRgb(50, 200, 50),
			DirectionType = RoofBeamDirectionType.Slope
		});
		gXVnL84ik6Q.Add(new PurlinLayerConfig
		{
			LayerIndex = 3,
			IsEnabled = false,
			Spacing = 350.0,
			Color = System.Windows.Media.Color.FromRgb(50, 50, 220),
			DirectionType = RoofBeamDirectionType.Horizontal
		});
	}

	private void CUFnLsawZlg()
	{
		try
		{
			List<Family> list = (from FamilySymbol fs in new FilteredElementCollector(gWTnLS1SYMI).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralFraming)
				select fs.Family into f
				where f != null
				group f by f.Id into g
				select g.First() into f
				orderby f.Name
				select f).ToList();
			t6xnL5CakPO = list;
			((ItemsControl)FamilyComboBox).ItemsSource = t6xnL5CakPO;
			((ItemsControl)FamilyComboBox).DisplayMemberPath = "Name";
			if (t6xnL5CakPO.Count > 0)
			{
				((Selector)FamilyComboBox).SelectedIndex = 0;
				SAXnLHUusfK(t6xnL5CakPO[0]);
			}
		}
		catch (Exception ex)
		{
			aQynL6wu6H7("Error load families: " + ex.Message, bool_5: true);
		}
	}

	private void SAXnLHUusfK(Family family_1)
	{
		try
		{
			if (family_1 == null)
			{
				HQgnLuQZ084.Clear();
				return;
			}
			euPnL77yUTM = family_1;
			List<BeamTypeWrapper> hQgnLuQZ = (from FamilySymbol fs in new FilteredElementCollector(gWTnLS1SYMI).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralFraming)
				where fs.Family.Id.bqynAg4Pog4() == family_1.Id.bqynAg4Pog4()
				orderby fs.Name
				select new BeamTypeWrapper(fs)).ToList();
			HQgnLuQZ084 = hQgnLuQZ;
			OnPropertyChanged("AvailableBeamTypes");
			xC2nL10IL3j.Clear();
			xC2nL10IL3j.Add("<Tự động>");
			if (HQgnLuQZ084.Count > 0)
			{
				FamilySymbol familySymbol = HQgnLuQZ084[0].FamilySymbol;
				List<string> list = new List<string>();
				foreach (Parameter parameter in familySymbol.Parameters)
				{
					if (parameter.StorageType == StorageType.Double && !string.IsNullOrEmpty(parameter.Definition.Name))
					{
						list.Add(parameter.Definition.Name);
					}
				}
				list.Sort();
				foreach (string item in list)
				{
					xC2nL10IL3j.Add(item);
				}
			}
			foreach (PurlinLayerConfig Xm6TYm4TMti in gXVnL84ik6Q)
			{
				if (HQgnLuQZ084.Count > 0)
				{
					BeamTypeWrapper beamTypeWrapper2 = HQgnLuQZ084.FirstOrDefault((BeamTypeWrapper w) => Xm6TYm4TMti.BeamType != null && w.FamilySymbol.Id.bqynAg4Pog4() == Xm6TYm4TMti.BeamType.Id.bqynAg4Pog4());
					if (beamTypeWrapper2 == null)
					{
						Xm6TYm4TMti.SelectedBeamTypeWrapper = HQgnLuQZ084[0];
					}
					else
					{
						Xm6TYm4TMti.SelectedBeamTypeWrapper = beamTypeWrapper2;
					}
				}
			}
			vcXnLB3vh6u();
			JTfnL99mJHY();
		}
		catch (Exception ex)
		{
			aQynL6wu6H7("Error load beam types: " + ex.Message, bool_5: true);
		}
	}

	private void X3anLUrHnyO(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)FamilyComboBox).SelectedItem is Family family_)
		{
			SAXnLHUusfK(family_);
		}
	}

	public double zwinLLVm2be(FamilySymbol familySymbol_0, string string_0 = "<Tự động>")
	{
		if (familySymbol_0 == null)
		{
			return 0.5;
		}
		if (!string.IsNullOrEmpty(string_0) && string_0 != "<Tự động>")
		{
			Parameter parameter = familySymbol_0.LookupParameter(string_0);
			if (parameter != null && parameter.HasValue && parameter.StorageType == StorageType.Double)
			{
				double num = parameter.AsDouble();
				if (num > 0.001)
				{
					return num;
				}
			}
		}
		BuiltInParameter[] array = new BuiltInParameter[1] { BuiltInParameter.STRUCTURAL_SECTION_COMMON_HEIGHT };
		foreach (BuiltInParameter parameterId in array)
		{
			Parameter parameter2 = ((Element)familySymbol_0).get_Parameter(parameterId);
			if (parameter2 != null && parameter2.HasValue && parameter2.StorageType == StorageType.Double)
			{
				double num2 = parameter2.AsDouble();
				if (num2 > 0.001)
				{
					return num2;
				}
			}
		}
		string[] array2 = new string[11]
		{
			"h", "H", "Height", "height", "Depth", "depth", "d", "D", "Chieu cao", "ChieuCao",
			"C.Cao"
		};
		int i = 0;
		while (true)
		{
			if (i < array2.Length)
			{
				string name = array2[i];
				Parameter parameter3 = familySymbol_0.LookupParameter(name);
				if (parameter3 != null && parameter3.HasValue && parameter3.StorageType == StorageType.Double)
				{
					double num3 = parameter3.AsDouble();
					if (num3 > 0.001)
					{
						return num3;
					}
				}
				i++;
				continue;
			}
			try
			{
				double num4 = 0.0;
				foreach (Parameter parameter4 in familySymbol_0.Parameters)
				{
					if (parameter4 != null && parameter4.HasValue && parameter4.StorageType == StorageType.Double)
					{
						double num5 = parameter4.AsDouble();
						if (num5 >= 0.09 && num5 <= 2.8 && num5 > num4)
						{
							num4 = num5;
						}
					}
				}
				if (num4 <= 0.001)
				{
					break;
				}
				return num4;
			}
			catch
			{
			}
			break;
		}
		return 0.5;
	}

	private void WscnLCqUeJs(object sender, RoutedEventArgs e)
	{
		if (MSMnLIAfOgV == null || gWTnLS1SYMI == null)
		{
			return;
		}
		Hide();
		try
		{
			SelectionPromptBanner.Show("CHỌN CÁC MẶT MÁI / SÀN DỐC", "Click các mặt phẳng dốc để dựng xà gồ (Nhấn ESC để kết thúc)", "ESC khi chọn xong");
			while (true)
			{
				try
				{
					Autodesk.Revit.DB.Reference reference = MSMnLIAfOgV.Selection.PickObject(ObjectType.Face, "Chọn mặt phẳng dốc của Mái (ESC khi chọn xong)");
					Element element = gWTnLS1SYMI.GetElement(reference);
					if (element == null || !(element.GetGeometryObjectFromReference(reference) is Face face) || !(face is PlanarFace planarFace))
					{
						continue;
					}
					Autodesk.Revit.DB.Transform transform = null;
					if (element is Instance instance)
					{
						transform = instance.GetTransform();
					}
					Plane plane = null;
					List<XYZ> list = new List<XYZ>();
					try
					{
						Options options = new Options
						{
							ComputeReferences = true,
							DetailLevel = ViewDetailLevel.Fine
						};
						GeometryElement geometryElement = element.get_Geometry(options);
						if (geometryElement != null)
						{
							string string_ = reference.ConvertToStableRepresentation(gWTnLS1SYMI);
							if (SDlnLi55Rxa(geometryElement, string_) is PlanarFace planarFace2)
							{
								plane = planarFace2.GetSurface() as Plane;
								list = HMPnLe7nAu4(planarFace2, null);
							}
						}
					}
					catch
					{
					}
					if (plane == null || list.Count < 3)
					{
						plane = planarFace.GetSurface() as Plane;
						if (plane != null)
						{
							XYZ origin = plane.Origin;
							XYZ normal = plane.Normal;
							if (transform != null && !transform.IsIdentity)
							{
								origin = transform.OfPoint(origin);
								normal = transform.OfVector(normal).Normalize();
								plane = Plane.CreateByNormalAndOrigin(normal, origin);
							}
							list = HMPnLe7nAu4(planarFace, transform);
						}
					}
					if (plane == null || list.Count < 3)
					{
						continue;
					}
					string value = element.Name ?? "Unknown";
					Category category = element.Category;
					object obj2;
					if (category == null)
					{
						obj2 = null;
					}
					else
					{
						obj2 = category.Name;
						if (obj2 != null)
						{
							goto IL_00a1;
						}
					}
					obj2 = "Roof";
					goto IL_00a1;
					IL_00a1:
					string value2 = (string)obj2;
					Ry4nLWbvFT6.Add(new rn9dqfTFtf6eUpvdonGL
					{
						Plane = plane,
						Element = element,
						Face = planarFace,
						Description = $"{value2}: {value} (#{(short)(Ry4nLWbvFT6.Count + 1)})",
						BoundaryPoints3D = list
					});
					string value3 = string.Join(" | ", from p in list.Take(2)
						select $"({p.X:F2},{p.Y:F2},{p.Z:F2})");
					aQynL6wu6H7($"Đã thêm mặt phẳng #{Ry4nLWbvFT6.Count}. Điểm: {value3}", bool_5: false);
				}
				catch (Autodesk.Revit.Exceptions.OperationCanceledException)
				{
					break;
				}
			}
		}
		catch (Exception ex2)
		{
			aQynL6wu6H7("Lỗi khi chọn: " + ex2.Message, bool_5: true);
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			Show();
			MOtnL46ajGw = true;
			RLMnLMxUdOC();
			vcXnLB3vh6u();
			JTfnL99mJHY();
		}
	}

	private Face SDlnLi55Rxa(GeometryElement geometryElement_0, string string_0)
	{
		foreach (GeometryObject item in geometryElement_0)
		{
			if (!(item is Solid solid) || solid.Faces.Size <= 0)
			{
				if (item is GeometryInstance geometryInstance)
				{
					GeometryElement instanceGeometry = geometryInstance.GetInstanceGeometry();
					Face face = SDlnLi55Rxa(instanceGeometry, string_0);
					if (face != null)
					{
						return face;
					}
				}
				continue;
			}
			foreach (Face face2 in solid.Faces)
			{
				if (face2.Reference != null && face2.Reference.ConvertToStableRepresentation(gWTnLS1SYMI) == string_0)
				{
					return face2;
				}
			}
		}
		return null;
	}

	private List<XYZ> HMPnLe7nAu4(PlanarFace planarFace_0, Autodesk.Revit.DB.Transform transform_0)
	{
		List<XYZ> list = new List<XYZ>();
		try
		{
			IList<CurveLoop> edgesAsCurveLoops = planarFace_0.GetEdgesAsCurveLoops();
			if (edgesAsCurveLoops != null && edgesAsCurveLoops.Count > 0)
			{
				foreach (Curve item in edgesAsCurveLoops[0])
				{
					XYZ xYZ = item.GetEndPoint(0);
					if (transform_0 != null && !transform_0.IsIdentity)
					{
						xYZ = transform_0.OfPoint(xYZ);
					}
					list.Add(xYZ);
				}
			}
		}
		catch
		{
			list.Clear();
			EdgeArrayArray edgeLoops = planarFace_0.EdgeLoops;
			if (edgeLoops != null && edgeLoops.Size > 0)
			{
				foreach (Edge item2 in edgeLoops.get_Item(0))
				{
					Curve curve = item2.AsCurve();
					if (curve != null)
					{
						XYZ xYZ2 = curve.GetEndPoint(0);
						if (transform_0 != null && !transform_0.IsIdentity)
						{
							xYZ2 = transform_0.OfPoint(xYZ2);
						}
						list.Add(xYZ2);
					}
				}
			}
		}
		return list;
	}

	private void u07nLlyqiI2(object sender, RoutedEventArgs e)
	{
		Ry4nLWbvFT6.Clear();
		RLMnLMxUdOC();
		vcXnLB3vh6u();
		JTfnL99mJHY();
		aQynL6wu6H7("Đã xóa tất cả các mặt phẳng đã chọn.", bool_5: false);
	}

	private void RLMnLMxUdOC()
	{
		if (Ry4nLWbvFT6.Count != 0)
		{
			SelectedPlanesTextBlock.Text = $"Đã chọn {Ry4nLWbvFT6.Count} mặt phẳng:\n" + string.Join("\n", Ry4nLWbvFT6.Select((rn9dqfTFtf6eUpvdonGL p, int i) => $"{i + 1}. {p.Description}"));
		}
		else
		{
			SelectedPlanesTextBlock.Text = "Chưa chọn mặt phẳng nào. Bấm 'Chọn mặt phẳng' và chọn các mặt dốc của mái trên 3D.";
		}
	}

	private void JTfnL99mJHY()
	{
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0493: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		if (DrawingCanvas == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)DrawingCanvas).Children.Clear();
		if (Ry4nLWbvFT6.Count != 0)
		{
			try
			{
				List<XYZ> list = new List<XYZ>();
				foreach (rn9dqfTFtf6eUpvdonGL item3 in Ry4nLWbvFT6)
				{
					foreach (XYZ item4 in item3.BoundaryPoints3D)
					{
						list.Add(RoofPurlinGeometryHelper.zErlQm0ivha(item4, ePTnLqBp0XZ, rMAnLgXverU));
					}
				}
				if (list.Count == 0)
				{
					return;
				}
				double num = list.Min((XYZ p) => p.X);
				double num2 = list.Max((XYZ p) => p.X);
				double num3 = list.Min((XYZ p) => p.Z);
				double num4 = list.Max((XYZ p) => p.Z);
				double num5 = num2 - num;
				double num6 = num4 - num3;
				double num7 = ((FrameworkElement)DrawingCanvas).ActualWidth;
				double num8 = ((FrameworkElement)DrawingCanvas).ActualHeight;
				if (num7 <= 0.0)
				{
					num7 = 600.0;
				}
				if (num8 <= 0.0)
				{
					num8 = 400.0;
				}
				if (MOtnL46ajGw)
				{
					double val = (num7 - 80.0) / ((num5 <= 0.0) ? 1.0 : num5);
					double val2 = (num8 - 80.0) / ((num6 <= 0.0) ? 1.0 : num6);
					rvVnLaHLdXx = Math.Min(val, val2);
					if (!(rvVnLaHLdXx >= 0.1))
					{
						rvVnLaHLdXx = 1.0;
					}
					ECFnLKIpJWK = num7 / 2.0 - (num2 + num) / 2.0 * rvVnLaHLdXx;
					oEunLEq75Ap = num8 / 2.0 + (num4 + num3) / 2.0 * rvVnLaHLdXx;
					MOtnL46ajGw = false;
				}
				foreach (rn9dqfTFtf6eUpvdonGL item5 in Ry4nLWbvFT6)
				{
					Polygon polygon = new Polygon();
					polygon.Stroke = (SolidColorBrush)FindResource("TextDisabledBrush");
					polygon.StrokeThickness = 1.0;
					polygon.StrokeDashArray = new DoubleCollection(new double[2] { 4.0, 3.0 });
					polygon.Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(15, byte.MaxValue, byte.MaxValue, byte.MaxValue));
					Polygon polygon2 = polygon;
					foreach (XYZ item6 in item5.BoundaryPoints3D)
					{
						Point value = RoofPurlinGeometryHelper.FhwlQjmSku5(RoofPurlinGeometryHelper.zErlQm0ivha(item6, ePTnLqBp0XZ, rMAnLgXverU), rvVnLaHLdXx, ECFnLKIpJWK, oEunLEq75Ap);
						polygon2.Points.Add(value);
					}
					((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(polygon2);
				}
				List<double> list2 = new List<double>();
				foreach (PurlinLayerConfig item7 in gXVnL84ik6Q)
				{
					list2.Add(zwinLLVm2be(item7.BeamType, item7.SelectedParameterName));
				}
				double double_ = 0.0;
				if (double.TryParse(((System.Windows.Controls.TextBox)OffsetZTextBox).Text, out var result))
				{
					double_ = result / 304.8;
				}
				List<bool> list_ = gXVnL84ik6Q.Select((PurlinLayerConfig l) => l.IsEnabled).ToList();
				List<double> list3 = RoofPurlinGeometryHelper.PuIlQMP9g0N(double_, list2, list_);
				for (int num9 = 0; num9 < gXVnL84ik6Q.Count; num9++)
				{
					PurlinLayerConfig purlinLayerConfig = gXVnL84ik6Q[num9];
					if (!purlinLayerConfig.IsEnabled || purlinLayerConfig.BeamType == null || !(purlinLayerConfig.Spacing > 0.0))
					{
						continue;
					}
					double num10 = list3[num9];
					double double_2 = purlinLayerConfig.Spacing / 304.8;
					SolidColorBrush stroke = new SolidColorBrush(purlinLayerConfig.Color);
					foreach (rn9dqfTFtf6eUpvdonGL item8 in Ry4nLWbvFT6)
					{
						(XYZ, XYZ) tuple = RoofPurlinGeometryHelper.eZolQl0yDeg(item8.Plane.Normal);
						XYZ item = tuple.Item1;
						XYZ item2 = tuple.Item2;
						XYZ xyz_ = ((purlinLayerConfig.DirectionType == RoofBeamDirectionType.Horizontal) ? item : item2);
						XYZ CQhTYNlSA6l = -item8.Plane.Normal * num10;
						foreach (PurlinSegment item9 in RoofPurlinGeometryHelper.tTilQxj6kks(item8.BoundaryPoints3D.Select((XYZ p) => p + CQhTYNlSA6l).ToList(), item8.Plane.Normal, xyz_, double_2))
						{
							XYZ xyz_2 = RoofPurlinGeometryHelper.zErlQm0ivha(item9.Start, ePTnLqBp0XZ, rMAnLgXverU);
							XYZ xyz_3 = RoofPurlinGeometryHelper.zErlQm0ivha(item9.End, ePTnLqBp0XZ, rMAnLgXverU);
							Point val3 = RoofPurlinGeometryHelper.FhwlQjmSku5(xyz_2, rvVnLaHLdXx, ECFnLKIpJWK, oEunLEq75Ap);
							Point val4 = RoofPurlinGeometryHelper.FhwlQjmSku5(xyz_3, rvVnLaHLdXx, ECFnLKIpJWK, oEunLEq75Ap);
							System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
							{
								X1 = val3.X,
								Y1 = val3.Y,
								X2 = val4.X,
								Y2 = val4.Y,
								Stroke = stroke,
								StrokeThickness = 2.5
							};
							((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(element);
						}
					}
				}
				return;
			}
			catch (Exception)
			{
				return;
			}
		}
		TextBlock element2 = new TextBlock
		{
			Text = "CHƯA CÓ DỮ LIỆU XEM TRƯỚC\n\nVui lòng bấm 'Pick Mặt Phẳng' và chọn các mặt dốc mái từ Revit để mô phỏng hệ xà gồ 3D tương tác.",
			TextAlignment = TextAlignment.Center,
			Foreground = (SolidColorBrush)FindResource("TextDisabledBrush"),
			FontSize = 13.0,
			FontWeight = FontWeights.Bold
		};
		Canvas.SetLeft(element2, 50.0);
		Canvas.SetTop(element2, 100.0);
		((System.Windows.Controls.Panel)DrawingCanvas).Children.Add(element2);
	}

	private void RT5nLxqOFB4(object sender, MouseWheelEventArgs e)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		double num = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
		double num2 = rvVnLaHLdXx * num;
		if (num2 >= 0.05 && !(num2 > 200.0))
		{
			Point position = e.GetPosition((IInputElement)DrawingCanvas);
			ECFnLKIpJWK = position.X - (position.X - ECFnLKIpJWK) * num;
			oEunLEq75Ap = position.Y - (position.Y - oEunLEq75Ap) * num;
			rvVnLaHLdXx = num2;
			JTfnL99mJHY();
		}
	}

	private void xq9nLmKRy0s(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		dbFnLkT9sRn = true;
		uEZnLocEWt8 = e.GetPosition((IInputElement)DrawingCanvas);
		((UIElement)DrawingCanvas).CaptureMouse();
	}

	private void sojnLjXixTu(object sender, MouseButtonEventArgs e)
	{
		dbFnLkT9sRn = false;
		((UIElement)DrawingCanvas).ReleaseMouseCapture();
	}

	private void mnJnLNouDnZ(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		rvbnLAhfBxZ = true;
		uEZnLocEWt8 = e.GetPosition((IInputElement)DrawingCanvas);
		((UIElement)DrawingCanvas).CaptureMouse();
	}

	private void JT5nLcEMc20(object sender, MouseButtonEventArgs e)
	{
		rvbnLAhfBxZ = false;
		((UIElement)DrawingCanvas).ReleaseMouseCapture();
	}

	private void QNDnLT6jSOW(object sender, System.Windows.Input.MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (dbFnLkT9sRn)
		{
			Point position = e.GetPosition((IInputElement)DrawingCanvas);
			Vector val = position - uEZnLocEWt8;
			ECFnLKIpJWK += val.X;
			oEunLEq75Ap += val.Y;
			uEZnLocEWt8 = position;
			JTfnL99mJHY();
		}
		else if (rvbnLAhfBxZ)
		{
			Point position2 = e.GetPosition((IInputElement)DrawingCanvas);
			Vector val2 = position2 - uEZnLocEWt8;
			ePTnLqBp0XZ += val2.X * 0.007;
			rMAnLgXverU += val2.Y * 0.007;
			uEZnLocEWt8 = position2;
			JTfnL99mJHY();
		}
	}

	private void yB7nL3afSyQ(object sender, RoutedEventArgs e)
	{
		ePTnLqBp0XZ = Math.PI / 6.0;
		rMAnLgXverU = Math.PI / 6.0;
		MOtnL46ajGw = true;
		JTfnL99mJHY();
	}

	private void egrnLZ2QxFR(object sender, RoutedEventArgs e)
	{
		vcXnLB3vh6u();
		JTfnL99mJHY();
	}

	private void II5nLPkbbgh(object sender, SelectionChangedEventArgs e)
	{
		vcXnLB3vh6u();
		JTfnL99mJHY();
	}

	private void G8mnLRZohZH(object sender, SelectionChangedEventArgs e)
	{
		JTfnL99mJHY();
	}

	private void NvvnLJdXAoo(object sender, SelectionChangedEventArgs e)
	{
		JTfnL99mJHY();
	}

	private void bZInLDJcEKF(object sender, TextChangedEventArgs e)
	{
		if (sender is System.Windows.Controls.TextBox { DataContext: PurlinLayerConfig dataContext } textBox && double.TryParse(textBox.Text, out var result))
		{
			dataContext.Spacing = result;
		}
		vcXnLB3vh6u();
		JTfnL99mJHY();
	}

	private void QLnnLbn0SIk(object sender, TextChangedEventArgs e)
	{
		JTfnL99mJHY();
	}

	private void e73nLvBDC5N(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.Button { Tag: PurlinLayerConfig tag })
		{
			ColorDialog colorDialog = new ColorDialog();
			colorDialog.Color = System.Drawing.Color.FromArgb(tag.Color.A, tag.Color.R, tag.Color.G, tag.Color.B);
			if (colorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
			{
				System.Drawing.Color color = colorDialog.Color;
				tag.Color = System.Windows.Media.Color.FromRgb(color.R, color.G, color.B);
			}
			JTfnL99mJHY();
		}
	}

	private void vcXnLB3vh6u()
	{
		if (CreateButton == null || LayersDataGrid == null)
		{
			return;
		}
		bool flag = Ry4nLWbvFT6.Count > 0;
		bool flag2 = gXVnL84ik6Q.Any((PurlinLayerConfig l) => l.IsEnabled);
		bool flag3 = gXVnL84ik6Q.All((PurlinLayerConfig layer) =>
		{
			if (!layer.IsEnabled)
			{
				return true;
			}
			return !(layer.Spacing <= 0.0) && layer.BeamType != null;
		});
		((UIElement)CreateButton).IsEnabled = (gWTnLS1SYMI != null) & flag & flag2 & flag3;
	}

	private void Su4nLGlELlk(object sender, RoutedEventArgs e)
	{
		if (gWTnLS1SYMI == null || tdgnLy6ooEK == null)
		{
			return;
		}
		if (Ry4nLWbvFT6.Count != 0)
		{
			List<PurlinLayerConfig> list = gXVnL84ik6Q.Where((PurlinLayerConfig l) => l.IsEnabled).ToList();
			if (list.Count != 0)
			{
				List<wIqjR5TYU5CnTWMlBQiC> list2 = new List<wIqjR5TYU5CnTWMlBQiC>();
				foreach (PurlinLayerConfig item in list)
				{
					list2.Add(new wIqjR5TYU5CnTWMlBQiC
					{
						LayerIndex = item.LayerIndex,
						BeamType = item.BeamType,
						Spacing = item.Spacing,
						DirectionType = item.DirectionType,
						Color = item.Color
					});
				}
				double result = 0.0;
				double.TryParse(((System.Windows.Controls.TextBox)OffsetZTextBox).Text, out result);
				vetnLYEIDOG.u7enCVyqWd1(list2, result, Ry4nLWbvFT6);
				gCEnLFbhsTM.Raise();
			}
			else
			{
				System.Windows.MessageBox.Show("Vui lòng bật ít nhất 1 lớp xà gồ để dựng.", "Thông Báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
		}
		else
		{
			System.Windows.MessageBox.Show("Vui lòng chọn ít nhất 1 mặt dốc mái.", "Thông Báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void jc6nLhyYkfq(object sender, RoutedEventArgs e)
	{
		Close();
	}

	internal void GAunLwl2GcQ(List<wIqjR5TYU5CnTWMlBQiC> list_4, double double_5, List<rn9dqfTFtf6eUpvdonGL> list_5)
	{
		try
		{
			aQynL6wu6H7("=== BẮT ĐẦU DỰNG HỆ XÀ GỒ ===", bool_5: false);
			BeamSystemType beamSystemType = new FilteredElementCollector(gWTnLS1SYMI).OfClass(typeof(BeamSystemType)).Cast<BeamSystemType>().FirstOrDefault();
			if (beamSystemType != null)
			{
				List<double> list = new List<double>();
				int vHLTYT3H8S7;
				for (vHLTYT3H8S7 = 1; vHLTYT3H8S7 <= 3; vHLTYT3H8S7++)
				{
					PurlinLayerConfig purlinLayerConfig = gXVnL84ik6Q.FirstOrDefault((PurlinLayerConfig l) => l.LayerIndex == vHLTYT3H8S7);
					list.Add((purlinLayerConfig != null && purlinLayerConfig.BeamType != null) ? zwinLLVm2be(purlinLayerConfig.BeamType, purlinLayerConfig.SelectedParameterName) : 0.5);
				}
				double double_6 = double_5 / 304.8;
				List<bool> list_6 = gXVnL84ik6Q.Select((PurlinLayerConfig l) => l.IsEnabled).ToList();
				List<double> list2 = RoofPurlinGeometryHelper.PuIlQMP9g0N(double_6, list, list_6);
				int num = 0;
				using TransactionGroup transactionGroup = new TransactionGroup(gWTnLS1SYMI, "Dung Xa Go Mai Viet Nam");
				transactionGroup.Start();
				int num2 = 0;
				foreach (rn9dqfTFtf6eUpvdonGL item3 in list_5)
				{
					num2++;
					aQynL6wu6H7($"Xử lý mặt phẳng {num2}/{list_5.Count}...", bool_5: false);
					foreach (wIqjR5TYU5CnTWMlBQiC item4 in list_4)
					{
						aQynL6wu6H7($"  → Dựng Lớp {item4.LayerIndex} ({item4.DirectionType})...", bool_5: false);
						double num3 = list2[item4.LayerIndex - 1];
						using Transaction transaction = new Transaction(gWTnLS1SYMI, $"Dung Xa Go Lop {item4.LayerIndex} Mat {num2}");
						transaction.Start();
						Plane plane = item3.Plane;
						XYZ Ix9TYZoqMkQ = -plane.Normal * num3;
						Plane S4VTYP0miFB = Plane.CreateByNormalAndOrigin(plane.Normal, plane.Origin + Ix9TYZoqMkQ);
						SketchPlane sketchPlane = SketchPlane.Create(gWTnLS1SYMI, S4VTYP0miFB);
						if (sketchPlane != null)
						{
							double num4 = 0.001;
							List<Curve> list3 = new List<Curve>();
							List<XYZ> list4 = item3.BoundaryPoints3D.Select((XYZ p) => RoofPurlinGeometryHelper.P5KlQ9eJaBI(p + Ix9TYZoqMkQ, S4VTYP0miFB.Origin, S4VTYP0miFB.Normal)).ToList();
							for (int num5 = 0; num5 < list4.Count; num5++)
							{
								XYZ xYZ = list4[num5];
								XYZ xYZ2 = list4[(num5 + 1) % list4.Count];
								if (!(xYZ.DistanceTo(xYZ2) <= num4))
								{
									list3.Add(Autodesk.Revit.DB.Line.CreateBound(xYZ, xYZ2));
								}
							}
							if (list3.Count >= 3)
							{
								CurveLoop curveLoop = null;
								try
								{
									curveLoop = CurveLoop.Create(list3);
								}
								catch (Exception ex)
								{
									transaction.RollBack();
									aQynL6wu6H7($"  [ERROR] CurveLoop không kín ở Lớp {item4.LayerIndex}: {ex.Message}", bool_5: true);
									goto end_IL_0273;
								}
								if (curveLoop == null || curveLoop.IsOpen())
								{
									transaction.RollBack();
									aQynL6wu6H7($"  [ERROR] Biên dạng chưa kín ở Lớp {item4.LayerIndex}", bool_5: true);
									continue;
								}
								(XYZ, XYZ) tuple = RoofPurlinGeometryHelper.eZolQl0yDeg(plane.Normal);
								XYZ item = tuple.Item1;
								XYZ item2 = tuple.Item2;
								XYZ xYZ3 = ((item4.DirectionType != RoofBeamDirectionType.Horizontal) ? item2 : item);
								double num6 = xYZ3.DotProduct(S4VTYP0miFB.Normal);
								XYZ direction = (xYZ3 - S4VTYP0miFB.Normal * num6).Normalize();
								BeamSystem beamSystem = BeamSystem.Create(gWTnLS1SYMI, curveLoop.ToList(), sketchPlane, direction, is3d: false);
								if (beamSystem != null)
								{
									beamSystem.BeamSystemType = beamSystemType;
									Parameter parameter = beamSystem.Parameters.Cast<Parameter>().FirstOrDefault((Parameter p) => p.Definition.Name.Equals("Beam Type", StringComparison.OrdinalIgnoreCase));
									if (parameter != null && !parameter.IsReadOnly && item4.BeamType != null)
									{
										if (!item4.BeamType.IsActive)
										{
											item4.BeamType.Activate();
										}
										parameter.Set(item4.BeamType.Id);
									}
									Parameter parameter2 = beamSystem.Parameters.Cast<Parameter>().FirstOrDefault((Parameter p) => p.Definition.Name.Equals("Layout Rule", StringComparison.OrdinalIgnoreCase));
									if (parameter2 != null && !parameter2.IsReadOnly)
									{
										parameter2.Set(1);
									}
									Parameter parameter3 = beamSystem.Parameters.Cast<Parameter>().FirstOrDefault((Parameter p) => p.Definition.Name.Equals("Fixed Spacing", StringComparison.OrdinalIgnoreCase));
									if (parameter3 != null && !parameter3.IsReadOnly)
									{
										parameter3.Set(item4.Spacing / 304.8);
									}
									transaction.Commit();
									XXEnLQjlKFK(beamSystem, item4.Color);
									num++;
								}
								else
								{
									transaction.RollBack();
									aQynL6wu6H7($"  [ERROR] BeamSystem.Create trả về null ở Lớp {item4.LayerIndex}", bool_5: true);
								}
							}
							else
							{
								transaction.RollBack();
								aQynL6wu6H7($"  [ERROR] Số lượng biên dạng không đủ vẽ cho Lớp {item4.LayerIndex}", bool_5: true);
							}
						}
						else
						{
							transaction.RollBack();
							aQynL6wu6H7($"  [ERROR] Không thể tạo SketchPlane cho Lớp {item4.LayerIndex}", bool_5: true);
						}
						end_IL_0273:;
					}
				}
				if (num <= 0)
				{
					transactionGroup.RollBack();
					aQynL6wu6H7("=== DỰNG HÌNH THẤT BẠI: Tất cả các diện mái đều lỗi ===", bool_5: true);
					((TextBlock)StatusTextBlock).Foreground = System.Windows.Media.Brushes.Red;
					return;
				}
				transactionGroup.Commit();
				aQynL6wu6H7($"=== DỰNG HÌNH THÀNH CÔNG: Đã tạo {num} Beam System ===", bool_5: false);
				((TextBlock)StatusTextBlock).Foreground = System.Windows.Media.Brushes.Green;
				System.Windows.MessageBox.Show($"Đã tạo thành công {num} hệ xà gồ trong Revit!", "Hoàn Thành", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			System.Windows.MessageBox.Show("Không tìm thấy kiểu BeamSystemType nào trong dự án. Vui lòng tạo Beam System trước.", "Lỗi hệ thống", MessageBoxButton.OK, MessageBoxImage.Hand);
			aQynL6wu6H7("Thất bại: Thiếu BeamSystemType.", bool_5: true);
		}
		catch (Exception ex2)
		{
			aQynL6wu6H7("Error modeling: " + ex2.Message, bool_5: true);
			System.Windows.MessageBox.Show("Lỗi trong quá trình dựng hình: " + ex2.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void XXEnLQjlKFK(BeamSystem beamSystem_0, System.Windows.Media.Color color_0)
	{
		try
		{
			if (MSMnLIAfOgV == null || MSMnLIAfOgV.ActiveView == null)
			{
				return;
			}
			Autodesk.Revit.DB.Color color = new Autodesk.Revit.DB.Color(color_0.R, color_0.G, color_0.B);
			ElementId elementId = ElementId.InvalidElementId;
			foreach (FillPatternElement item in new FilteredElementCollector(gWTnLS1SYMI).OfClass(typeof(FillPatternElement)))
			{
				if (item.GetFillPattern().IsSolidFill)
				{
					elementId = item.Id;
					break;
				}
			}
			OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
			overrideGraphicSettings.SetProjectionLineColor(color);
			overrideGraphicSettings.SetCutLineColor(color);
			if (elementId != ElementId.InvalidElementId)
			{
				overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId);
				overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
				overrideGraphicSettings.SetSurfaceForegroundPatternVisible(fillPatternVisible: true);
				overrideGraphicSettings.SetCutForegroundPatternId(elementId);
				overrideGraphicSettings.SetCutForegroundPatternColor(color);
				overrideGraphicSettings.SetCutForegroundPatternVisible(fillPatternVisible: true);
			}
			using Transaction transaction = new Transaction(gWTnLS1SYMI, "Gán màu đồ họa xà gồ");
			transaction.Start();
			MSMnLIAfOgV.ActiveView.SetElementOverrides(beamSystem_0.Id, overrideGraphicSettings);
			ICollection<ElementId> beamIds = beamSystem_0.GetBeamIds();
			if (beamIds != null)
			{
				foreach (ElementId item2 in beamIds)
				{
					MSMnLIAfOgV.ActiveView.SetElementOverrides(item2, overrideGraphicSettings);
				}
			}
			transaction.Commit();
		}
		catch
		{
		}
	}

	private void aQynL6wu6H7(string string_0, bool bool_5)
	{
		if (StatusTextBlock != null)
		{
			if (bool_5)
			{
				object statusTextBlock = StatusTextBlock;
				((TextBlock)statusTextBlock).Text = ((TextBlock)statusTextBlock).Text + "\n[ERROR] " + string_0;
				((TextBlock)StatusTextBlock).Foreground = System.Windows.Media.Brushes.Red;
			}
			else
			{
				object statusTextBlock2 = StatusTextBlock;
				((TextBlock)statusTextBlock2).Text = ((TextBlock)statusTextBlock2).Text + "\n" + string_0;
				((TextBlock)StatusTextBlock).Foreground = (SolidColorBrush)FindResource("TextPrimaryBrush");
			}
			(((FrameworkElement)StatusTextBlock).Parent as ScrollViewer)?.ScrollToEnd();
		}
	}

	private static string d4NnLr771IU()
	{
		string text = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HTStructural");
		Directory.CreateDirectory(text);
		return System.IO.Path.Combine(text, "VietnameseRoofPurlinsSettings.json");
	}

	private void f8bnLX85uDJ(object sender, RoutedEventArgs e)
	{
		try
		{
			if (gWTnLS1SYMI == null)
			{
				return;
			}
			PurlinLayerConfig purlinLayerConfig = gXVnL84ik6Q.FirstOrDefault((PurlinLayerConfig l) => l.LayerIndex == 1);
			PurlinLayerConfig purlinLayerConfig2 = gXVnL84ik6Q.FirstOrDefault((PurlinLayerConfig l) => l.LayerIndex == 2);
			PurlinLayerConfig purlinLayerConfig3 = gXVnL84ik6Q.FirstOrDefault((PurlinLayerConfig l) => l.LayerIndex == 3);
			PurlinSettings purlinSettings = new PurlinSettings
			{
				Layer1Enabled = (purlinLayerConfig?.IsEnabled ?? true),
				Layer1Spacing = (purlinLayerConfig?.Spacing ?? 1200.0),
				Layer1Direction = (int)(purlinLayerConfig?.DirectionType ?? RoofBeamDirectionType.Horizontal),
				Layer1ColorR = (purlinLayerConfig?.Color.R ?? byte.MaxValue),
				Layer1ColorG = (purlinLayerConfig?.Color.G ?? 0),
				Layer1ColorB = (purlinLayerConfig?.Color.B ?? 0)
			};
			object obj;
			if (purlinLayerConfig != null)
			{
				obj = purlinLayerConfig.SelectedParameterName;
				if (obj != null)
				{
					goto IL_010a;
				}
			}
			else
			{
				obj = null;
			}
			obj = "<Tự động>";
			goto IL_010a;
			IL_0194:
			object obj2;
			purlinSettings.Layer2ParameterName = (string)obj2;
			purlinSettings.Layer3Enabled = purlinLayerConfig3?.IsEnabled ?? false;
			purlinSettings.Layer3Spacing = purlinLayerConfig3?.Spacing ?? 350.0;
			purlinSettings.Layer3Direction = (int)(purlinLayerConfig3?.DirectionType ?? RoofBeamDirectionType.Horizontal);
			purlinSettings.Layer3ColorR = purlinLayerConfig3?.Color.R ?? 0;
			purlinSettings.Layer3ColorG = purlinLayerConfig3?.Color.G ?? 0;
			purlinSettings.Layer3ColorB = purlinLayerConfig3?.Color.B ?? byte.MaxValue;
			object obj3;
			if (purlinLayerConfig3 != null)
			{
				obj3 = purlinLayerConfig3.SelectedParameterName;
				if (obj3 != null)
				{
					goto IL_022b;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "<Tự động>";
			goto IL_022b;
			IL_010a:
			purlinSettings.Layer1ParameterName = (string)obj;
			purlinSettings.Layer2Enabled = purlinLayerConfig2?.IsEnabled ?? true;
			purlinSettings.Layer2Spacing = purlinLayerConfig2?.Spacing ?? 800.0;
			purlinSettings.Layer2Direction = (int)(purlinLayerConfig2?.DirectionType ?? RoofBeamDirectionType.Slope);
			purlinSettings.Layer2ColorR = purlinLayerConfig2?.Color.R ?? 0;
			purlinSettings.Layer2ColorG = purlinLayerConfig2?.Color.G ?? byte.MaxValue;
			purlinSettings.Layer2ColorB = purlinLayerConfig2?.Color.B ?? 0;
			if (purlinLayerConfig2 != null)
			{
				obj2 = purlinLayerConfig2.SelectedParameterName;
				if (obj2 != null)
				{
					goto IL_0194;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "<Tự động>";
			goto IL_0194;
			IL_022b:
			purlinSettings.Layer3ParameterName = (string)obj3;
			purlinSettings.BaseOffsetZ = (double.TryParse(((System.Windows.Controls.TextBox)OffsetZTextBox).Text, out var result) ? result : 0.0);
			purlinSettings.SelectedFamilyId = ((!(((Selector)FamilyComboBox).SelectedItem is Family family)) ? null : family.Id.bqynAg4Pog4().ToString());
			PurlinSettings purlinSettings2 = purlinSettings;
			if (purlinLayerConfig?.BeamType != null)
			{
				purlinSettings2.Layer1BeamTypeId = purlinLayerConfig.BeamType.UniqueId;
			}
			if (purlinLayerConfig2?.BeamType != null)
			{
				purlinSettings2.Layer2BeamTypeId = purlinLayerConfig2.BeamType.UniqueId;
			}
			if (purlinLayerConfig3?.BeamType != null)
			{
				purlinSettings2.Layer3BeamTypeId = purlinLayerConfig3.BeamType.UniqueId;
			}
			Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
			{
				Filter = "Cau hinh JSON (*.json)|*.json",
				FileName = "VietnameseRoofPurlinsSettings.json",
				Title = "Luu cau hinh xa go mai"
			};
			if (saveFileDialog.ShowDialog() == true)
			{
				string fileName = saveFileDialog.FileName;
				using (MemoryStream memoryStream = new MemoryStream())
				{
					new DataContractJsonSerializer(typeof(PurlinSettings)).WriteObject(memoryStream, purlinSettings2);
					File.WriteAllBytes(fileName, memoryStream.ToArray());
				}
				try
				{
					string destFileName = d4NnLr771IU();
					File.Copy(fileName, destFileName, overwrite: true);
				}
				catch
				{
				}
				aQynL6wu6H7("Da luu cau hinh vao: " + System.IO.Path.GetFileName(fileName), bool_5: false);
			}
		}
		catch (Exception ex)
		{
			aQynL6wu6H7("Error saving settings: " + ex.Message, bool_5: true);
		}
	}

	private void ooGnL0S2Tum(object sender, RoutedEventArgs e)
	{
		try
		{
			Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog
			{
				Filter = "Cau hinh JSON (*.json)|*.json",
				Title = "Tai cau hinh xa go mai"
			};
			if (openFileDialog.ShowDialog() == true)
			{
				string fileName = openFileDialog.FileName;
				LoadSavedSettings(fileName);
				try
				{
					string destFileName = d4NnLr771IU();
					File.Copy(fileName, destFileName, overwrite: true);
				}
				catch
				{
				}
				aQynL6wu6H7("Da nap cau hinh tu: " + System.IO.Path.GetFileName(fileName), bool_5: false);
			}
		}
		catch (Exception ex)
		{
			aQynL6wu6H7("Error loading settings: " + ex.Message, bool_5: true);
		}
	}

	private void LoadSavedSettings()
	{
		string path = d4NnLr771IU();
		if (File.Exists(path))
		{
			LoadSavedSettings(path);
		}
	}

	private void LoadSavedSettings(string path)
	{
		try
		{
			if (gWTnLS1SYMI == null || !File.Exists(path))
			{
				return;
			}
			PurlinSettings purlinSettings;
			using (FileStream stream = File.OpenRead(path))
			{
				purlinSettings = new DataContractJsonSerializer(typeof(PurlinSettings)).ReadObject(stream) as PurlinSettings;
			}
			if (purlinSettings == null)
			{
				return;
			}
			PurlinLayerConfig purlinLayerConfig = gXVnL84ik6Q.FirstOrDefault((PurlinLayerConfig l) => l.LayerIndex == 1);
			if (purlinLayerConfig != null)
			{
				purlinLayerConfig.IsEnabled = purlinSettings.Layer1Enabled;
				purlinLayerConfig.Spacing = purlinSettings.Layer1Spacing;
				purlinLayerConfig.DirectionType = (RoofBeamDirectionType)purlinSettings.Layer1Direction;
				purlinLayerConfig.Color = System.Windows.Media.Color.FromRgb((byte)purlinSettings.Layer1ColorR, (byte)purlinSettings.Layer1ColorG, (byte)purlinSettings.Layer1ColorB);
				if (!string.IsNullOrEmpty(purlinSettings.Layer1BeamTypeId))
				{
					purlinLayerConfig.BeamType = gIbnL26gFXw(purlinSettings.Layer1BeamTypeId);
				}
			}
			PurlinLayerConfig purlinLayerConfig2 = gXVnL84ik6Q.FirstOrDefault((PurlinLayerConfig l) => l.LayerIndex == 2);
			if (purlinLayerConfig2 != null)
			{
				purlinLayerConfig2.IsEnabled = purlinSettings.Layer2Enabled;
				purlinLayerConfig2.Spacing = purlinSettings.Layer2Spacing;
				purlinLayerConfig2.DirectionType = (RoofBeamDirectionType)purlinSettings.Layer2Direction;
				purlinLayerConfig2.Color = System.Windows.Media.Color.FromRgb((byte)purlinSettings.Layer2ColorR, (byte)purlinSettings.Layer2ColorG, (byte)purlinSettings.Layer2ColorB);
				if (!string.IsNullOrEmpty(purlinSettings.Layer2BeamTypeId))
				{
					purlinLayerConfig2.BeamType = gIbnL26gFXw(purlinSettings.Layer2BeamTypeId);
				}
			}
			PurlinLayerConfig purlinLayerConfig3 = gXVnL84ik6Q.FirstOrDefault((PurlinLayerConfig l) => l.LayerIndex == 3);
			if (purlinLayerConfig3 != null)
			{
				purlinLayerConfig3.IsEnabled = purlinSettings.Layer3Enabled;
				purlinLayerConfig3.Spacing = purlinSettings.Layer3Spacing;
				purlinLayerConfig3.DirectionType = (RoofBeamDirectionType)purlinSettings.Layer3Direction;
				purlinLayerConfig3.Color = System.Windows.Media.Color.FromRgb((byte)purlinSettings.Layer3ColorR, (byte)purlinSettings.Layer3ColorG, (byte)purlinSettings.Layer3ColorB);
				if (!string.IsNullOrEmpty(purlinSettings.Layer3BeamTypeId))
				{
					purlinLayerConfig3.BeamType = gIbnL26gFXw(purlinSettings.Layer3BeamTypeId);
				}
			}
			((System.Windows.Controls.TextBox)OffsetZTextBox).Text = purlinSettings.BaseOffsetZ.ToString("F0");
			if (!string.IsNullOrEmpty(purlinSettings.SelectedFamilyId) && int.TryParse(purlinSettings.SelectedFamilyId, out var result) && gWTnLS1SYMI.GetElement(ElementIdCompat.KSInAEUoaV8(result)) is Family family)
			{
				((Selector)FamilyComboBox).SelectedItem = family;
				SAXnLHUusfK(family);
			}
			if (purlinLayerConfig != null)
			{
				purlinLayerConfig.SelectedParameterName = purlinSettings.Layer1ParameterName ?? "<Tự động>";
			}
			if (purlinLayerConfig2 != null)
			{
				purlinLayerConfig2.SelectedParameterName = purlinSettings.Layer2ParameterName ?? "<Tự động>";
			}
			if (purlinLayerConfig3 != null)
			{
				purlinLayerConfig3.SelectedParameterName = purlinSettings.Layer3ParameterName ?? "<Tự động>";
			}
			vcXnLB3vh6u();
			JTfnL99mJHY();
		}
		catch
		{
		}
	}

	private FamilySymbol gIbnL26gFXw(string string_0)
	{
		try
		{
			if (gWTnLS1SYMI.GetElement(string_0) is FamilySymbol result)
			{
				return result;
			}
		}
		catch
		{
			try
			{
				foreach (FamilySymbol item in new FilteredElementCollector(gWTnLS1SYMI).OfClass(typeof(FamilySymbol)).OfCategory(BuiltInCategory.OST_StructuralFraming).Cast<FamilySymbol>())
				{
					if (item.UniqueId == string_0)
					{
						return item;
					}
				}
			}
			catch
			{
			}
		}
		return null;
	}


	[CompilerGenerated]
	private void bfonLfIZtZw(object sender, RoutedEventArgs e)
	{
		vcXnLB3vh6u();
		LoadSavedSettings();
		JTfnL99mJHY();
	}

	internal static bool xDj9tIhaNYTXnwTUB6ud()
	{
		return QXSO3nhajXDsGWsqiu6R == null;
	}
}

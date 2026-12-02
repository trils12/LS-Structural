using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Rebar.Column.Main;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.SteelConnection.WebStiffener;

public partial class SteelWebStiffenerWindow : BaseWindow, IComponentConnector
{
	internal global::System.Windows.Media.Media3D.OrthographicCamera h6yniG5Okyr;
	private SteelWebStiffenerHandler ep8nCAsR80R;

	private ExternalEvent JOAnCF3Zvn2;

	private UIApplication LkZnCYHePtr;

	private UIDocument ouonCd8seT3;

	private Document ho3nCpsSSKZ;

	private object q9snCtsD2hR;

	private bool PDRnCzCAbjV;

	private bool POSniVpLVeR;

	private double MuRninhWTMC = 300.0;

	private double SlbnisUdCFc = 200.0;

	private double DoMniHkxkuh = 12.0;

	private double eB3niUCEkSv = 8.0;

	private double GExniLmcuJ1 = 3000.0;

	private bool PuiniCmuG3w;

	private double WVdniiJeGHn = 300.0;

	private double AFanie96VLw = 300.0;

	private double ByAnilSKhRL = 200.0;

	private double anAniMYef12 = 200.0;

	private double RjKni9OnX6N;

	private double AyPnixe5xnE;

	private List<Solid> hsEnimqQQoA = new List<Solid>();

	private XYZ Xy5nijWmVW9 = XYZ.Zero;

	private XYZ cYNniNOk0XK = XYZ.BasisX;

	private XYZ cVInicPCFwp = XYZ.BasisY;

	private XYZ qGKniTHZ9L0 = XYZ.BasisZ;

	private MeshGeometry3D Pr4ni3EwVJy = new MeshGeometry3D();

	private MeshGeometry3D RtiniZ0k20n = new MeshGeometry3D();

	private double c3oniP4pcJG = 45.0;

	private double HqWniRIvS4t = 30.0;

	private double PAqniJ2Jg31 = 1200.0;

	private Vector3D gJAniDHR0eI = new Vector3D(0.0, 0.0, 0.0);

	private Point pBqnib0yuLB;

	private bool dSwnivpwQyP;

	private List<WebStiffenerPreviewDimension> UivniBbgX8L = new List<WebStiffenerPreviewDimension>();

	private bool vTwniwCkwuX;

	private static object OCTlROhaDOcyFPELCua3;

	public SteelWebStiffenerWindow(UIApplication uiapplication_1, SteelWebStiffenerHandler steelWebStiffenerHandler_1, ExternalEvent externalEvent_1, FamilyInstance familyInstance_0)
	{
		InitializeComponent();
		LkZnCYHePtr = uiapplication_1;
		ouonCd8seT3 = uiapplication_1.ActiveUIDocument;
		ho3nCpsSSKZ = ouonCd8seT3.Document;
		ep8nCAsR80R = steelWebStiffenerHandler_1;
		JOAnCF3Zvn2 = externalEvent_1;
		q9snCtsD2hR = familyInstance_0;
		fQRnCjByfPD();
		dYlnC3xCVki();
		PDRnCzCAbjV = true;
		PTpnChK5auG();
	}

	private void fQRnCjByfPD()
	{
		try
		{
			if (q9snCtsD2hR == null)
			{
				return;
			}
			POSniVpLVeR = ((Element)q9snCtsD2hR).Category != null && ((Element)q9snCtsD2hR).Category.Id.bqynAg4Pog4() == -2001330;
			MuRninhWTMC = 300.0;
			SlbnisUdCFc = 200.0;
			DoMniHkxkuh = 12.0;
			eB3niUCEkSv = 8.0;
			List<Solid> list = SteelWebStiffenerService.FXMTU4DwMOn((Element)q9snCtsD2hR);
			Autodesk.Revit.DB.Transform transform = ((Instance)q9snCtsD2hR).GetTransform();
			XYZ xyz_;
			XYZ xYZ4;
			if (!(((Element)q9snCtsD2hR).Location is LocationCurve locationCurve) || !(locationCurve.Curve != null))
			{
				XYZ xYZ = transform.BasisX.Normalize();
				XYZ xYZ2 = transform.BasisY.Normalize();
				XYZ xYZ3 = transform.BasisZ.Normalize();
				SteelWebStiffenerService.jXRTUKcsDMS(list, transform.Origin, xYZ, xYZ2, xYZ3, out var double_, out var double_2, out var double_3, out var double_4, out var double_5, out var double_6);
				double num = double_2 - double_;
				double num2 = double_4 - double_3;
				double num3 = double_6 - double_5;
				if (num < num2 || !(num >= num3))
				{
					if (num2 < num || !(num2 >= num3))
					{
						xyz_ = xYZ3;
						GExniLmcuJ1 = num3;
						xYZ4 = transform.Origin + xYZ3 * (double_5 / 304.8);
					}
					else
					{
						xyz_ = xYZ2;
						GExniLmcuJ1 = num2;
						xYZ4 = transform.Origin + xYZ2 * (double_3 / 304.8);
					}
				}
				else
				{
					xyz_ = xYZ;
					GExniLmcuJ1 = num;
					xYZ4 = transform.Origin + xYZ * (double_ / 304.8);
				}
			}
			else
			{
				Curve curve = locationCurve.Curve;
				XYZ endPoint = curve.GetEndPoint(0);
				XYZ endPoint2 = curve.GetEndPoint(1);
				GExniLmcuJ1 = curve.Length * 304.8;
				xyz_ = (endPoint2 - endPoint).Normalize();
				xYZ4 = endPoint;
			}
			PuiniCmuG3w = false;
			WVdniiJeGHn = MuRninhWTMC;
			AFanie96VLw = MuRninhWTMC;
			ByAnilSKhRL = SlbnisUdCFc;
			anAniMYef12 = SlbnisUdCFc;
			RjKni9OnX6N = 0.0;
			AyPnixe5xnE = 0.0;
			hsEnimqQQoA = list;
			Xy5nijWmVW9 = xYZ4;
			cYNniNOk0XK = xyz_;
			if (list.Count > 0)
			{
				SteelWebStiffenerService.UY8TUgrdPu3(list, xYZ4, xyz_, transform, GExniLmcuJ1, out RjKni9OnX6N, out AyPnixe5xnE, out cVInicPCFwp, out qGKniTHZ9L0);
				Pr4ni3EwVJy = new MeshGeometry3D();
				RtiniZ0k20n = new MeshGeometry3D();
				foreach (Solid item in list)
				{
					foreach (Face face in item.Faces)
					{
						Mesh mesh = face.Triangulate();
						if (!(mesh == null))
						{
							for (int i = 0; i < mesh.NumTriangles; i++)
							{
								MeshTriangle meshTriangle = mesh.get_Triangle(i);
								XYZ xyz_2 = meshTriangle.get_Vertex(0);
								XYZ xyz_3 = meshTriangle.get_Vertex(1);
								XYZ xyz_4 = meshTriangle.get_Vertex(2);
								Point3D value = j8dnC2EJy6p(xyz_2, Xy5nijWmVW9, cYNniNOk0XK, qGKniTHZ9L0, cVInicPCFwp);
								Point3D value2 = j8dnC2EJy6p(xyz_3, Xy5nijWmVW9, cYNniNOk0XK, qGKniTHZ9L0, cVInicPCFwp);
								Point3D value3 = j8dnC2EJy6p(xyz_4, Xy5nijWmVW9, cYNniNOk0XK, qGKniTHZ9L0, cVInicPCFwp);
								int count = Pr4ni3EwVJy.Positions.Count;
								Pr4ni3EwVJy.Positions.Add(value);
								Pr4ni3EwVJy.Positions.Add(value2);
								Pr4ni3EwVJy.Positions.Add(value3);
								Pr4ni3EwVJy.TriangleIndices.Add(count);
								Pr4ni3EwVJy.TriangleIndices.Add(count + 1);
								Pr4ni3EwVJy.TriangleIndices.Add(count + 2);
							}
						}
					}
					foreach (Edge edge in item.Edges)
					{
						IList<XYZ> list2 = edge.Tessellate();
						if (list2 != null && list2.Count >= 2)
						{
							for (int j = 0; j < list2.Count - 1; j++)
							{
								Point3D point3D_ = j8dnC2EJy6p(list2[j], Xy5nijWmVW9, cYNniNOk0XK, qGKniTHZ9L0, cVInicPCFwp);
								Point3D point3D_2 = j8dnC2EJy6p(list2[j + 1], Xy5nijWmVW9, cYNniNOk0XK, qGKniTHZ9L0, cVInicPCFwp);
								h5knCXr5Zhv(RtiniZ0k20n, point3D_, point3D_2, 1.2);
							}
						}
					}
				}
				SteelWebStiffenerConfig steelWebStiffenerConfig_ = new SteelWebStiffenerConfig
				{
					AutoFitDepth = true,
					AutoFitWidth = true
				};
				SteelWebStiffenerService.LMJEPkhmuW5X6koPoYxp lMJEPkhmuW5X6koPoYxp = SteelWebStiffenerService.aBHTUE0dvdI(list, xYZ4, xyz_, transform, 100.0, GExniLmcuJ1, steelWebStiffenerConfig_, RjKni9OnX6N, AyPnixe5xnE, cVInicPCFwp, qGKniTHZ9L0);
				SteelWebStiffenerService.LMJEPkhmuW5X6koPoYxp lMJEPkhmuW5X6koPoYxp2 = SteelWebStiffenerService.aBHTUE0dvdI(list, xYZ4, xyz_, transform, Math.Max(200.0, GExniLmcuJ1 - 100.0), GExniLmcuJ1, steelWebStiffenerConfig_, RjKni9OnX6N, AyPnixe5xnE, cVInicPCFwp, qGKniTHZ9L0);
				if (lMJEPkhmuW5X6koPoYxp.IsSolidProbeSuccess && lMJEPkhmuW5X6koPoYxp2.IsSolidProbeSuccess)
				{
					WVdniiJeGHn = lMJEPkhmuW5X6koPoYxp.TotalDepth;
					AFanie96VLw = lMJEPkhmuW5X6koPoYxp2.TotalDepth;
					ByAnilSKhRL = lMJEPkhmuW5X6koPoYxp.FlangeWidth;
					anAniMYef12 = lMJEPkhmuW5X6koPoYxp2.FlangeWidth;
					SlbnisUdCFc = ByAnilSKhRL;
					eB3niUCEkSv = lMJEPkhmuW5X6koPoYxp.WebThickness;
					DoMniHkxkuh = Math.Max(6.0, (WVdniiJeGHn - lMJEPkhmuW5X6koPoYxp.StiffenerLength) / 2.0);
					if (!(Math.Abs(WVdniiJeGHn - AFanie96VLw) <= 15.0) || Math.Abs(RjKni9OnX6N) > 0.01 || Math.Abs(AyPnixe5xnE) > 0.01)
					{
						PuiniCmuG3w = true;
					}
				}
			}
			string value4 = ((!POSniVpLVeR) ? "Dầm" : "Cột");
			MemberNameTextBlock.Text = $"{value4}: {((Element)q9snCtsD2hR).Name} (ID: {((Element)q9snCtsD2hR).Id.bqynAg4Pog4()})";
			if (PuiniCmuG3w)
			{
				MemberDimsTextBlock.Text = $"Kích thước (Tiết diện thay đổi PEB): H={Math.Round(WVdniiJeGHn)}~{Math.Round(AFanie96VLw)} × B={Math.Round(ByAnilSKhRL)}~{Math.Round(anAniMYef12)} (tf={DoMniHkxkuh}, tw={eB3niUCEkSv}) — Dài {Math.Round(GExniLmcuJ1)}mm";
			}
			else
			{
				MemberDimsTextBlock.Text = $"Kích thước: H={Math.Round(MuRninhWTMC)} × B={Math.Round(SlbnisUdCFc)} (tf={DoMniHkxkuh}, tw={eB3niUCEkSv}) — Dài {Math.Round(GExniLmcuJ1)}mm";
			}
			SteelWebStiffenerConfig steelWebStiffenerConfig = SteelWebStiffenerConfigStorage.TlJTUbnOYNt((Element)q9snCtsD2hR);
			if (steelWebStiffenerConfig == null)
			{
				steelWebStiffenerConfig = SteelWebStiffenerConfigStorage.Ti6TUGZVbau();
			}
			if (steelWebStiffenerConfig != null)
			{
				XSHnCNxv2u3(steelWebStiffenerConfig);
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi doc thong tin cau kien: ", ex);
		}
	}

	private void XSHnCNxv2u3(SteelWebStiffenerConfig steelWebStiffenerConfig_0)
	{
		((Selector)DistributionModeComboBox).SelectedIndex = (int)steelWebStiffenerConfig_0.DistributionMode;
		((Selector)OriginRefComboBox).SelectedIndex = (int)steelWebStiffenerConfig_0.OriginReference;
		((Selector)SidePlacementComboBox).SelectedIndex = (int)steelWebStiffenerConfig_0.SidePlacement;
		((Selector)AlignmentModeComboBox).SelectedIndex = (int)steelWebStiffenerConfig_0.AlignmentMode;
		((System.Windows.Controls.TextBox)SpacingListTextBox).Text = steelWebStiffenerConfig_0.SpacingListText;
		((System.Windows.Controls.TextBox)StepSpacingTextBox).Text = steelWebStiffenerConfig_0.StepSpacing.ToString(CultureInfo.InvariantCulture);
		((System.Windows.Controls.TextBox)NumberOfStiffenersTextBox).Text = steelWebStiffenerConfig_0.NumberOfStiffeners.ToString();
		((System.Windows.Controls.TextBox)StartOffsetTextBox).Text = steelWebStiffenerConfig_0.StartOffset.ToString(CultureInfo.InvariantCulture);
		((System.Windows.Controls.TextBox)EndOffsetTextBox).Text = steelWebStiffenerConfig_0.EndOffset.ToString(CultureInfo.InvariantCulture);
		((System.Windows.Controls.TextBox)CountStartOffsetTextBox).Text = steelWebStiffenerConfig_0.StartOffset.ToString(CultureInfo.InvariantCulture);
		((System.Windows.Controls.TextBox)CountEndOffsetTextBox).Text = steelWebStiffenerConfig_0.EndOffset.ToString(CultureInfo.InvariantCulture);
		((System.Windows.Controls.TextBox)CustomOffsetsTextBox).Text = steelWebStiffenerConfig_0.CustomOffsetsText;
		((System.Windows.Controls.TextBox)ThicknessTextBox).Text = steelWebStiffenerConfig_0.Thickness.ToString(CultureInfo.InvariantCulture);
		((System.Windows.Controls.TextBox)FlangeSetbackTextBox).Text = steelWebStiffenerConfig_0.FlangeEdgeSetback.ToString(CultureInfo.InvariantCulture);
		((System.Windows.Controls.Primitives.ToggleButton)AutoFitDepthCheckBox).IsChecked = steelWebStiffenerConfig_0.AutoFitDepth;
		((System.Windows.Controls.TextBox)CustomLengthTextBox).Text = steelWebStiffenerConfig_0.CustomLength.ToString(CultureInfo.InvariantCulture);
		((UIElement)CustomLengthTextBox).IsEnabled = !steelWebStiffenerConfig_0.AutoFitDepth;
		((System.Windows.Controls.Primitives.ToggleButton)AutoFitWidthCheckBox).IsChecked = steelWebStiffenerConfig_0.AutoFitWidth;
		((System.Windows.Controls.TextBox)CustomWidthTextBox).Text = steelWebStiffenerConfig_0.CustomWidth.ToString(CultureInfo.InvariantCulture);
		((UIElement)CustomWidthTextBox).IsEnabled = !steelWebStiffenerConfig_0.AutoFitWidth;
		((System.Windows.Controls.TextBox)InnerChamferXTextBox).Text = steelWebStiffenerConfig_0.InnerChamferX.ToString(CultureInfo.InvariantCulture);
		((System.Windows.Controls.TextBox)InnerChamferYTextBox).Text = steelWebStiffenerConfig_0.InnerChamferY.ToString(CultureInfo.InvariantCulture);
		((System.Windows.Controls.TextBox)OuterChamferXTextBox).Text = steelWebStiffenerConfig_0.OuterChamferX.ToString(CultureInfo.InvariantCulture);
		((System.Windows.Controls.TextBox)OuterChamferYTextBox).Text = steelWebStiffenerConfig_0.OuterChamferY.ToString(CultureInfo.InvariantCulture);
		((System.Windows.Controls.TextBox)WeldWebTextBox).Text = steelWebStiffenerConfig_0.WeldThicknessWeb.ToString(CultureInfo.InvariantCulture);
		((System.Windows.Controls.TextBox)WeldFlangeTextBox).Text = steelWebStiffenerConfig_0.WeldThicknessFlange.ToString(CultureInfo.InvariantCulture);
		txQnCTsQee2();
	}

	private SteelWebStiffenerConfig? GxwnCcfmi0u()
	{
		try
		{
			SteelWebStiffenerConfig steelWebStiffenerConfig = new SteelWebStiffenerConfig();
			steelWebStiffenerConfig.DistributionMode = ((((Selector)DistributionModeComboBox).SelectedIndex >= 0) ? ((StiffenerDistributionMode)((Selector)DistributionModeComboBox).SelectedIndex) : StiffenerDistributionMode.SpacingList);
			steelWebStiffenerConfig.OriginReference = ((((Selector)OriginRefComboBox).SelectedIndex >= 0) ? ((StiffenerOriginReference)((Selector)OriginRefComboBox).SelectedIndex) : StiffenerOriginReference.Start);
			steelWebStiffenerConfig.SidePlacement = ((((Selector)SidePlacementComboBox).SelectedIndex >= 0) ? ((StiffenerSidePlacement)((Selector)SidePlacementComboBox).SelectedIndex) : StiffenerSidePlacement.BothSides);
			steelWebStiffenerConfig.AlignmentMode = ((((Selector)AlignmentModeComboBox).SelectedIndex >= 0) ? ((StiffenerAlignmentMode)((Selector)AlignmentModeComboBox).SelectedIndex) : StiffenerAlignmentMode.PerpendicularToAxis);
			steelWebStiffenerConfig.SpacingListText = ((System.Windows.Controls.TextBox)SpacingListTextBox).Text.Trim();
			double.TryParse(((System.Windows.Controls.TextBox)StepSpacingTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result);
			steelWebStiffenerConfig.StepSpacing = ((result <= 0.0) ? 300.0 : result);
			int.TryParse(((System.Windows.Controls.TextBox)NumberOfStiffenersTextBox).Text, out var result2);
			steelWebStiffenerConfig.NumberOfStiffeners = ((result2 <= 0) ? 4 : result2);
			if (steelWebStiffenerConfig.DistributionMode != StiffenerDistributionMode.UniformStep)
			{
				if (steelWebStiffenerConfig.DistributionMode == StiffenerDistributionMode.EqualCount)
				{
					double.TryParse(((System.Windows.Controls.TextBox)CountStartOffsetTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result3);
					double.TryParse(((System.Windows.Controls.TextBox)CountEndOffsetTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result4);
					steelWebStiffenerConfig.StartOffset = result3;
					steelWebStiffenerConfig.EndOffset = result4;
				}
			}
			else
			{
				double.TryParse(((System.Windows.Controls.TextBox)StartOffsetTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result5);
				double.TryParse(((System.Windows.Controls.TextBox)EndOffsetTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result6);
				steelWebStiffenerConfig.StartOffset = result5;
				steelWebStiffenerConfig.EndOffset = result6;
			}
			steelWebStiffenerConfig.CustomOffsetsText = ((System.Windows.Controls.TextBox)CustomOffsetsTextBox).Text.Trim();
			double.TryParse(((System.Windows.Controls.TextBox)ThicknessTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result7);
			steelWebStiffenerConfig.Thickness = ((result7 <= 0.0) ? 10.0 : result7);
			double.TryParse(((System.Windows.Controls.TextBox)FlangeSetbackTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result8);
			steelWebStiffenerConfig.FlangeEdgeSetback = result8;
			steelWebStiffenerConfig.AutoFitDepth = ((System.Windows.Controls.Primitives.ToggleButton)AutoFitDepthCheckBox).IsChecked == true;
			double.TryParse(((System.Windows.Controls.TextBox)CustomLengthTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result9);
			steelWebStiffenerConfig.CustomLength = ((result9 <= 0.0) ? (MuRninhWTMC - 2.0 * DoMniHkxkuh) : result9);
			steelWebStiffenerConfig.AutoFitWidth = ((System.Windows.Controls.Primitives.ToggleButton)AutoFitWidthCheckBox).IsChecked == true;
			double.TryParse(((System.Windows.Controls.TextBox)CustomWidthTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result10);
			steelWebStiffenerConfig.CustomWidth = ((result10 <= 0.0) ? ((SlbnisUdCFc - eB3niUCEkSv) / 2.0) : result10);
			double.TryParse(((System.Windows.Controls.TextBox)InnerChamferXTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result11);
			double.TryParse(((System.Windows.Controls.TextBox)InnerChamferYTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result12);
			steelWebStiffenerConfig.InnerChamferX = Math.Max(0.0, result11);
			steelWebStiffenerConfig.InnerChamferY = Math.Max(0.0, result12);
			double.TryParse(((System.Windows.Controls.TextBox)OuterChamferXTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result13);
			double.TryParse(((System.Windows.Controls.TextBox)OuterChamferYTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result14);
			steelWebStiffenerConfig.OuterChamferX = Math.Max(0.0, result13);
			steelWebStiffenerConfig.OuterChamferY = Math.Max(0.0, result14);
			double.TryParse(((System.Windows.Controls.TextBox)WeldWebTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result15);
			double.TryParse(((System.Windows.Controls.TextBox)WeldFlangeTextBox).Text, NumberStyles.Any, CultureInfo.InvariantCulture, out var result16);
			steelWebStiffenerConfig.WeldThicknessWeb = Math.Max(0.0, result15);
			steelWebStiffenerConfig.WeldThicknessFlange = Math.Max(0.0, result16);
			return steelWebStiffenerConfig;
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi doc config tu UI: ", ex);
			return null;
		}
	}

	private void txQnCTsQee2()
	{
		if (SpacingListPanel != null && UniformStepPanel != null && EqualCountPanel != null && SpecificOffsetsPanel != null)
		{
			int selectedIndex = ((Selector)DistributionModeComboBox).SelectedIndex;
			((UIElement)SpacingListPanel).Visibility = ((selectedIndex != 0) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			((UIElement)UniformStepPanel).Visibility = ((selectedIndex != 1) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			((UIElement)EqualCountPanel).Visibility = ((selectedIndex != 2) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
			SpecificOffsetsPanel.Visibility = ((selectedIndex != 3) ? System.Windows.Visibility.Collapsed : System.Windows.Visibility.Visible);
		}
	}

	private void dYlnC3xCVki()
	{
		try
		{
			List<string> list = SteelWebStiffenerConfigStorage.kCtTUQauBLH();
			((ItemsControl)PresetComboBox).ItemsSource = list;
			if (list.Count > 0)
			{
				((Selector)PresetComboBox).SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			LogHelper.dJPnYzDI6v1("Loi khi load presets: ", ex);
		}
	}

	private void wDHnCZqtUxm(object sender, SelectionChangedEventArgs e)
	{
		if (PDRnCzCAbjV && ((Selector)PresetComboBox).SelectedItem != null)
		{
			SteelWebStiffenerConfig steelWebStiffenerConfig = SteelWebStiffenerConfigStorage.M4oTUwiTZfr(((Selector)PresetComboBox).SelectedItem.ToString());
			if (steelWebStiffenerConfig != null)
			{
				PDRnCzCAbjV = false;
				XSHnCNxv2u3(steelWebStiffenerConfig);
				PDRnCzCAbjV = true;
				PTpnChK5auG();
			}
		}
	}

	private void lojnCPD0YV2(object sender, RoutedEventArgs e)
	{
		string text = PresetNameTextBox.Text.Trim();
		if (string.IsNullOrEmpty(text))
		{
			MessageBox.Show("Vui lòng nhập tên mẫu thiết lập trước khi lưu.", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		SteelWebStiffenerConfig steelWebStiffenerConfig = GxwnCcfmi0u();
		if (steelWebStiffenerConfig != null)
		{
			SteelWebStiffenerConfigStorage.cf2TUhgWull(text, steelWebStiffenerConfig);
			dYlnC3xCVki();
			((Selector)PresetComboBox).SelectedItem = text;
			MessageBox.Show("Đã lưu mẫu thiết lập '" + text + "' thành công.", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void lb0nCRVHDGf(object sender, RoutedEventArgs e)
	{
		if (((Selector)PresetComboBox).SelectedItem != null)
		{
			string text = ((Selector)PresetComboBox).SelectedItem.ToString();
			if (MessageBox.Show("Bạn có chắc muốn xóa mẫu thiết lập '" + text + "'?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				SteelWebStiffenerConfigStorage.SHsTU6AsU6h(text);
				dYlnC3xCVki();
			}
		}
	}

	private void hNOnCJAfNo8(object sender, RoutedEventArgs e)
	{
		if (PDRnCzCAbjV)
		{
			PTpnChK5auG();
		}
	}

	private void gN6nCDGLBoy(object sender, SelectionChangedEventArgs e)
	{
		if (PDRnCzCAbjV)
		{
			txQnCTsQee2();
			PTpnChK5auG();
		}
	}

	private void vP9nCbWkABE(object sender, RoutedEventArgs e)
	{
		if (PDRnCzCAbjV && CustomLengthTextBox != null)
		{
			((UIElement)CustomLengthTextBox).IsEnabled = ((System.Windows.Controls.Primitives.ToggleButton)AutoFitDepthCheckBox).IsChecked != true;
			PTpnChK5auG();
		}
	}

	private void c9onCvfEoMP(object sender, RoutedEventArgs e)
	{
		if (PDRnCzCAbjV && CustomWidthTextBox != null)
		{
			((UIElement)CustomWidthTextBox).IsEnabled = ((System.Windows.Controls.Primitives.ToggleButton)AutoFitWidthCheckBox).IsChecked != true;
			PTpnChK5auG();
		}
	}

	private void LjQnCBhVBk2(object sender, RoutedEventArgs e)
	{
		PTpnChK5auG();
	}

	private void I8lnCGPcc5j(object sender, RoutedPropertyChangedEventArgs<double> e)
	{
		if (PDRnCzCAbjV)
		{
			PTpnChK5auG();
		}
	}

	private void PTpnChK5auG()
	{
		if (!PDRnCzCAbjV || naWnihLYm0l == null)
		{
			return;
		}
		SteelWebStiffenerConfig steelWebStiffenerConfig = GxwnCcfmi0u();
		if (steelWebStiffenerConfig == null)
		{
			return;
		}
		Model3DGroup model3DGroup = new Model3DGroup();
		UivniBbgX8L.Clear();
		model3DGroup.Children.Add(new AmbientLight(System.Windows.Media.Color.FromRgb(120, 120, 120)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue), new Vector3D(-1.0, 1.0, -1.5)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(150, 150, 160), new Vector3D(1.0, -1.0, 1.0)));
		model3DGroup.Children.Add(new DirectionalLight(System.Windows.Media.Color.FromRgb(100, 100, 110), new Vector3D(0.0, 0.0, -1.0)));
		double num = ((RangeBase)TransparencySlider)?.Value ?? 0.0;
		byte a = (byte)Math.Max(30, (int)(255.0 * (1.0 - num / 100.0)));
		System.Windows.Media.Color color = System.Windows.Media.Color.FromArgb(a, 37, 99, 235);
		System.Windows.Media.Color color_ = System.Windows.Media.Color.FromArgb(a, 124, 58, 237);
		System.Windows.Media.Color color2 = System.Windows.Media.Color.FromRgb(15, 23, 42);
		System.Windows.Media.Color color3 = System.Windows.Media.Color.FromRgb(245, 158, 11);
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		MeshGeometry3D meshGeometry3D2 = new MeshGeometry3D();
		Math.Min(GExniLmcuJ1, 1200.0);
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color)));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		if (Pr4ni3EwVJy.Positions.Count > 0)
		{
			model3DGroup.Children.Add(new GeometryModel3D(Pr4ni3EwVJy, materialGroup)
			{
				BackMaterial = materialGroup
			});
		}
		List<double> list = SteelWebStiffenerService.h9ITUkWYoZ9(GExniLmcuJ1, steelWebStiffenerConfig);
		List<double> list2 = new List<double>();
		double num2 = 0.0;
		double num3 = 0.0;
		double d = 0.0;
		if (steelWebStiffenerConfig.AlignmentMode != StiffenerAlignmentMode.PerpendicularToTopFlange)
		{
			if (steelWebStiffenerConfig.AlignmentMode == StiffenerAlignmentMode.PerpendicularToBottomFlange)
			{
				d = AyPnixe5xnE;
			}
		}
		else
		{
			d = RjKni9OnX6N;
		}
		Math.Atan(d);
		foreach (double item in list)
		{
			SteelWebStiffenerService.LMJEPkhmuW5X6koPoYxp lMJEPkhmuW5X6koPoYxp = SteelWebStiffenerService.aBHTUE0dvdI(hsEnimqQQoA, Xy5nijWmVW9, cYNniNOk0XK, ((Instance)q9snCtsD2hR).GetTransform(), item, GExniLmcuJ1, steelWebStiffenerConfig, RjKni9OnX6N, AyPnixe5xnE, cVInicPCFwp, qGKniTHZ9L0);
			if (lMJEPkhmuW5X6koPoYxp.IsSolidProbeSuccess)
			{
				list2.Add(lMJEPkhmuW5X6koPoYxp.CenterLocalX);
				double stiffenerLength = lMJEPkhmuW5X6koPoYxp.StiffenerLength;
				double stiffenerWidth = lMJEPkhmuW5X6koPoYxp.StiffenerWidth;
				double thickness = steelWebStiffenerConfig.Thickness;
				double webThickness = lMJEPkhmuW5X6koPoYxp.WebThickness;
				double double_ = Math.Atan(lMJEPkhmuW5X6koPoYxp.LocalSlope);
				if (!(num2 > 0.0))
				{
					num2 = stiffenerLength;
				}
				if (!(num3 > 0.0))
				{
					num3 = stiffenerWidth;
				}
				if (steelWebStiffenerConfig.SidePlacement == StiffenerSidePlacement.BothSides || steelWebStiffenerConfig.SidePlacement == StiffenerSidePlacement.LeftSideOnly)
				{
					double num4 = webThickness / 2.0;
					double double_2 = num4 + stiffenerWidth;
					Wk8nCrE7uH6(model3DGroup, meshGeometry3D, lMJEPkhmuW5X6koPoYxp.CenterLocalX, num4, double_2, stiffenerLength, thickness, steelWebStiffenerConfig, bool_4: true, double_, lMJEPkhmuW5X6koPoYxp.CenterLocalZ, color_);
				}
				if (steelWebStiffenerConfig.SidePlacement == StiffenerSidePlacement.BothSides || steelWebStiffenerConfig.SidePlacement == StiffenerSidePlacement.RightSideOnly)
				{
					double num5 = (0.0 - webThickness) / 2.0;
					double double_3 = num5 - stiffenerWidth;
					Wk8nCrE7uH6(model3DGroup, meshGeometry3D, lMJEPkhmuW5X6koPoYxp.CenterLocalX, double_3, num5, stiffenerLength, thickness, steelWebStiffenerConfig, bool_4: false, double_, lMJEPkhmuW5X6koPoYxp.CenterLocalZ, color_);
				}
			}
		}
		object showDimsCheckBox = ShowDimsCheckBox;
		if (showDimsCheckBox != null && ((System.Windows.Controls.Primitives.ToggleButton)showDimsCheckBox).IsChecked == true)
		{
			double z = Math.Max(WVdniiJeGHn, AFanie96VLw) / 2.0 + 35.0;
			if (list2.Count > 0)
			{
				double x = list2[0];
				BCynC079tj0(meshGeometry3D2, UivniBbgX8L, new Point3D(x, eB3niUCEkSv / 2.0 + num3, (0.0 - num2) / 2.0), new Point3D(x, eB3niUCEkSv / 2.0 + num3, num2 / 2.0), new Vector3D(0.0, 1.0, 0.0), 25.0, $"Ls={Math.Round(num2)}");
				BCynC079tj0(meshGeometry3D2, UivniBbgX8L, new Point3D(x, eB3niUCEkSv / 2.0, (0.0 - num2) / 2.0), new Point3D(x, eB3niUCEkSv / 2.0 + num3, (0.0 - num2) / 2.0), new Vector3D(0.0, 0.0, -1.0), 25.0, $"Ws={Math.Round(num3)}");
			}
			if (list2.Count > 1)
			{
				for (int i = 0; i < list2.Count - 1; i++)
				{
					double num6 = list2[i];
					double num7 = list2[i + 1];
					double a2 = num7 - num6;
					BCynC079tj0(meshGeometry3D2, UivniBbgX8L, new Point3D(num6, 0.0, z), new Point3D(num7, 0.0, z), new Vector3D(0.0, 0.0, 1.0), 35.0, $"{Math.Round(a2)}");
				}
			}
		}
		if (RtiniZ0k20n.Positions.Count > 0)
		{
			DiffuseMaterial material = new DiffuseMaterial(new SolidColorBrush(color2));
			model3DGroup.Children.Add(new GeometryModel3D(RtiniZ0k20n, material));
		}
		if (meshGeometry3D.Positions.Count > 0)
		{
			DiffuseMaterial material2 = new DiffuseMaterial(new SolidColorBrush(color2));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D, material2));
		}
		if (meshGeometry3D2.Positions.Count > 0)
		{
			DiffuseMaterial material3 = new DiffuseMaterial(new SolidColorBrush(color3));
			model3DGroup.Children.Add(new GeometryModel3D(meshGeometry3D2, material3));
		}
		naWnihLYm0l.Content = model3DGroup;
		KnFnC153K26();
	}

	private void hRpnCw20jwC(Model3DGroup model3DGroup_0, MeshGeometry3D meshGeometry3D_2, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, System.Windows.Media.Color color_0)
	{
		AWSnCQaxHgR(model3DGroup_0, meshGeometry3D_2, 0.0, double_13, (0.0 - double_16) / 2.0, double_16 / 2.0, (0.0 - double_17) / 2.0, double_17 / 2.0, double_14 / 2.0 - double_18, double_14 / 2.0, double_15 / 2.0 - double_18, double_15 / 2.0, color_0);
		AWSnCQaxHgR(model3DGroup_0, meshGeometry3D_2, 0.0, double_13, (0.0 - double_16) / 2.0, double_16 / 2.0, (0.0 - double_17) / 2.0, double_17 / 2.0, (0.0 - double_14) / 2.0, (0.0 - double_14) / 2.0 + double_18, (0.0 - double_15) / 2.0, (0.0 - double_15) / 2.0 + double_18, color_0);
		AWSnCQaxHgR(model3DGroup_0, meshGeometry3D_2, 0.0, double_13, (0.0 - double_19) / 2.0, double_19 / 2.0, (0.0 - double_19) / 2.0, double_19 / 2.0, (0.0 - double_14) / 2.0 + double_18, double_14 / 2.0 - double_18, (0.0 - double_15) / 2.0 + double_18, double_15 / 2.0 - double_18, color_0);
	}

	private void AWSnCQaxHgR(Model3DGroup model3DGroup_0, MeshGeometry3D meshGeometry3D_2, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, double double_19, double double_20, double double_21, double double_22, System.Windows.Media.Color color_0)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D[] array = new Point3D[8]
		{
			new Point3D(double_13, double_15, double_19),
			new Point3D(double_14, double_17, double_21),
			new Point3D(double_14, double_18, double_21),
			new Point3D(double_13, double_16, double_19),
			new Point3D(double_13, double_15, double_20),
			new Point3D(double_14, double_17, double_22),
			new Point3D(double_14, double_18, double_22),
			new Point3D(double_13, double_16, double_20)
		};
		Point3D[] array2 = array;
		foreach (Point3D value in array2)
		{
			meshGeometry3D.Positions.Add(value);
		}
		int[] array3 = new int[36]
		{
			0, 2, 1, 0, 3, 2, 4, 5, 6, 4,
			6, 7, 0, 1, 5, 0, 5, 4, 2, 3,
			7, 2, 7, 6, 0, 4, 7, 0, 7, 3,
			1, 2, 6, 1, 6, 5
		};
		foreach (int value2 in array3)
		{
			meshGeometry3D.TriangleIndices.Add(value2);
		}
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
		int[][] array4 = new int[12][]
		{
			new int[2] { 0, 1 },
			new int[2] { 1, 2 },
			new int[2] { 2, 3 },
			new int[2] { 3, 0 },
			new int[2] { 4, 5 },
			new int[2] { 5, 6 },
			new int[2] { 6, 7 },
			new int[2] { 7, 4 },
			new int[2] { 0, 4 },
			new int[2] { 1, 5 },
			new int[2] { 2, 6 },
			new int[2] { 3, 7 }
		};
		foreach (int[] array5 in array4)
		{
			h5knCXr5Zhv(meshGeometry3D_2, array[array5[0]], array[array5[1]], 1.2);
		}
	}

	private void XwZnC6JePH7(Model3DGroup model3DGroup_0, MeshGeometry3D meshGeometry3D_2, double double_13, double double_14, double double_15, double double_16, double double_17, double double_18, System.Windows.Media.Color color_0)
	{
		MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
		Point3D[] array = new Point3D[8]
		{
			new Point3D(double_13, double_15, double_17),
			new Point3D(double_14, double_15, double_17),
			new Point3D(double_14, double_16, double_17),
			new Point3D(double_13, double_16, double_17),
			new Point3D(double_13, double_15, double_18),
			new Point3D(double_14, double_15, double_18),
			new Point3D(double_14, double_16, double_18),
			new Point3D(double_13, double_16, double_18)
		};
		Point3D[] array2 = array;
		foreach (Point3D value in array2)
		{
			meshGeometry3D.Positions.Add(value);
		}
		int[] array3 = new int[36]
		{
			0, 2, 1, 0, 3, 2, 4, 5, 6, 4,
			6, 7, 0, 1, 5, 0, 5, 4, 2, 3,
			7, 2, 7, 6, 0, 4, 7, 0, 7, 3,
			1, 2, 6, 1, 6, 5
		};
		foreach (int value2 in array3)
		{
			meshGeometry3D.TriangleIndices.Add(value2);
		}
		MaterialGroup materialGroup = new MaterialGroup();
		materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
		materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(40, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 25.0));
		model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
		{
			BackMaterial = materialGroup
		});
		int[][] array4 = new int[12][]
		{
			new int[2] { 0, 1 },
			new int[2] { 1, 2 },
			new int[2] { 2, 3 },
			new int[2] { 3, 0 },
			new int[2] { 4, 5 },
			new int[2] { 5, 6 },
			new int[2] { 6, 7 },
			new int[2] { 7, 4 },
			new int[2] { 0, 4 },
			new int[2] { 1, 5 },
			new int[2] { 2, 6 },
			new int[2] { 3, 7 }
		};
		foreach (int[] array5 in array4)
		{
			h5knCXr5Zhv(meshGeometry3D_2, array[array5[0]], array[array5[1]], 1.2);
		}
	}

	private void Wk8nCrE7uH6(Model3DGroup model3DGroup_0, MeshGeometry3D meshGeometry3D_2, double double_13, double double_14, double double_15, double double_16, double double_17, SteelWebStiffenerConfig steelWebStiffenerConfig_0, bool bool_4, double double_18, double double_19, System.Windows.Media.Color color_0)
	{
		//IL_0683: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0399: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		double num = double_16 / 2.0;
		double num2 = Math.Cos(double_18);
		double num3 = Math.Sin(double_18);
		double num4 = double_17 / 2.0;
		double val = Math.Abs(double_15 - double_14);
		double num5 = Math.Min(steelWebStiffenerConfig_0.InnerChamferX, val);
		double num6 = Math.Min(steelWebStiffenerConfig_0.InnerChamferY, num);
		double num7 = Math.Min(steelWebStiffenerConfig_0.OuterChamferX, val);
		double num8 = Math.Min(steelWebStiffenerConfig_0.OuterChamferY, num);
		List<Point> list = new List<Point>();
		if (bool_4)
		{
			list.Add(new Point(double_14 + num5, 0.0 - num));
			list.Add(new Point(double_15 - num7, 0.0 - num));
			if (!(num7 <= 0.0) || num8 > 0.0)
			{
				list.Add(new Point(double_15, 0.0 - num + num8));
			}
			if (!(num7 <= 0.0) || num8 > 0.0)
			{
				list.Add(new Point(double_15, num - num8));
			}
			list.Add(new Point(double_15 - num7, num));
			list.Add(new Point(double_14 + num5, num));
			if (!(num5 <= 0.0) || num6 > 0.0)
			{
				list.Add(new Point(double_14, num - num6));
				list.Add(new Point(double_14, 0.0 - num + num6));
			}
		}
		else
		{
			list.Add(new Point(double_15 - num5, 0.0 - num));
			list.Add(new Point(double_14 + num7, 0.0 - num));
			if (num7 > 0.0 || num8 > 0.0)
			{
				list.Add(new Point(double_14, 0.0 - num + num8));
			}
			if (num7 > 0.0 || num8 > 0.0)
			{
				list.Add(new Point(double_14, num - num8));
			}
			list.Add(new Point(double_14 + num7, num));
			list.Add(new Point(double_15 - num5, num));
			if (!(num5 <= 0.0) || num6 > 0.0)
			{
				list.Add(new Point(double_15, num - num6));
				list.Add(new Point(double_15, 0.0 - num + num6));
			}
		}
		List<Point> list2 = new List<Point>();
		Point val2;
		foreach (Point item in list)
		{
			Point current = item;
			if (list2.Count != 0)
			{
				double x = current.X;
				val2 = list2.Last();
				if (!(Math.Abs(x - val2.X) > 0.1))
				{
					double y = current.Y;
					val2 = list2.Last();
					if (!(Math.Abs(y - val2.Y) > 0.1))
					{
						continue;
					}
				}
			}
			list2.Add(current);
		}
		if (list2.Count > 2)
		{
			val2 = list2[0];
			double x2 = val2.X;
			val2 = list2.Last();
			if (Math.Abs(x2 - val2.X) <= 0.1)
			{
				val2 = list2[0];
				double y2 = val2.Y;
				val2 = list2.Last();
				if (Math.Abs(y2 - val2.Y) <= 0.1)
				{
					list2.RemoveAt(list2.Count - 1);
				}
			}
		}
		int count = list2.Count;
		if (count >= 3)
		{
			MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
			for (int i = 0; i < count; i++)
			{
				val2 = list2[i];
				double x3 = val2.X;
				val2 = list2[i];
				double y3 = val2.Y;
				double x4 = double_13 - num4 * num2 - y3 * num3;
				double z = double_19 - num4 * num3 + y3 * num2;
				meshGeometry3D.Positions.Add(new Point3D(x4, x3, z));
			}
			for (int j = 0; j < count; j++)
			{
				val2 = list2[j];
				double x5 = val2.X;
				val2 = list2[j];
				double y4 = val2.Y;
				double x6 = double_13 + num4 * num2 - y4 * num3;
				double z2 = double_19 + num4 * num3 + y4 * num2;
				meshGeometry3D.Positions.Add(new Point3D(x6, x5, z2));
			}
			for (int k = 0; k < count; k++)
			{
				int num9 = (k + 1) % count;
				int num10 = k;
				int num11 = num9;
				int num12 = k + count;
				int num13 = num9 + count;
				meshGeometry3D.TriangleIndices.Add(num10);
				meshGeometry3D.TriangleIndices.Add(num11);
				meshGeometry3D.TriangleIndices.Add(num13);
				meshGeometry3D.TriangleIndices.Add(num10);
				meshGeometry3D.TriangleIndices.Add(num13);
				meshGeometry3D.TriangleIndices.Add(num12);
				h5knCXr5Zhv(meshGeometry3D_2, meshGeometry3D.Positions[num10], meshGeometry3D.Positions[num11], 1.2);
				h5knCXr5Zhv(meshGeometry3D_2, meshGeometry3D.Positions[num12], meshGeometry3D.Positions[num13], 1.2);
				h5knCXr5Zhv(meshGeometry3D_2, meshGeometry3D.Positions[num10], meshGeometry3D.Positions[num12], 1.2);
			}
			for (int l = 1; l < count - 1; l++)
			{
				meshGeometry3D.TriangleIndices.Add(0);
				meshGeometry3D.TriangleIndices.Add(l + 1);
				meshGeometry3D.TriangleIndices.Add(l);
			}
			for (int m = 1; m < count - 1; m++)
			{
				meshGeometry3D.TriangleIndices.Add(count);
				meshGeometry3D.TriangleIndices.Add(count + m);
				meshGeometry3D.TriangleIndices.Add(count + m + 1);
			}
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(color_0)));
			materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(System.Windows.Media.Color.FromArgb(50, byte.MaxValue, byte.MaxValue, byte.MaxValue)), 30.0));
			model3DGroup_0.Children.Add(new GeometryModel3D(meshGeometry3D, materialGroup)
			{
				BackMaterial = materialGroup
			});
		}
	}

	private static void h5knCXr5Zhv(MeshGeometry3D meshGeometry3D_2, Point3D point3D_0, Point3D point3D_1, double double_13)
	{
		Vector3D vector3D = point3D_1 - point3D_0;
		if (vector3D.Length >= 1E-06)
		{
			vector3D.Normalize();
			Vector3D vector = ((Math.Abs(vector3D.Z) <= 0.9) ? new Vector3D(0.0, 0.0, 1.0) : new Vector3D(1.0, 0.0, 0.0));
			Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, vector);
			vector3D2.Normalize();
			vector = Vector3D.CrossProduct(vector3D2, vector3D);
			vector.Normalize();
			double num = double_13 / 2.0;
			Vector3D vector3D3 = vector3D2 * num;
			Vector3D vector3D4 = vector * num;
			Point3D[] array = new Point3D[8]
			{
				point3D_0 - vector3D3 - vector3D4,
				point3D_0 + vector3D3 - vector3D4,
				point3D_0 + vector3D3 + vector3D4,
				point3D_0 - vector3D3 + vector3D4,
				point3D_1 - vector3D3 - vector3D4,
				point3D_1 + vector3D3 - vector3D4,
				point3D_1 + vector3D3 + vector3D4,
				point3D_1 - vector3D3 + vector3D4
			};
			int count = meshGeometry3D_2.Positions.Count;
			Point3D[] array2 = array;
			foreach (Point3D value in array2)
			{
				meshGeometry3D_2.Positions.Add(value);
			}
			int[][] array3 = new int[6][]
			{
				new int[4] { 0, 1, 2, 3 },
				new int[4] { 4, 7, 6, 5 },
				new int[4] { 0, 4, 5, 1 },
				new int[4] { 1, 5, 6, 2 },
				new int[4] { 2, 6, 7, 3 },
				new int[4] { 3, 7, 4, 0 }
			};
			foreach (int[] array4 in array3)
			{
				meshGeometry3D_2.TriangleIndices.Add(count + array4[0]);
				meshGeometry3D_2.TriangleIndices.Add(count + array4[1]);
				meshGeometry3D_2.TriangleIndices.Add(count + array4[2]);
				meshGeometry3D_2.TriangleIndices.Add(count + array4[0]);
				meshGeometry3D_2.TriangleIndices.Add(count + array4[2]);
				meshGeometry3D_2.TriangleIndices.Add(count + array4[3]);
			}
		}
	}

	private static void BCynC079tj0(MeshGeometry3D meshGeometry3D_2, List<WebStiffenerPreviewDimension> list_2, Point3D point3D_0, Point3D point3D_1, Vector3D vector3D_1, double double_13, string string_0)
	{
		if (vector3D_1.Length <= 0.0001)
		{
			vector3D_1 = new Vector3D(0.0, 0.0, 1.0);
		}
		else
		{
			vector3D_1.Normalize();
		}
		Point3D point3D = point3D_0 + vector3D_1 * double_13;
		Point3D point3D2 = point3D_1 + vector3D_1 * double_13;
		h5knCXr5Zhv(meshGeometry3D_2, point3D, point3D2, 1.2);
		h5knCXr5Zhv(meshGeometry3D_2, point3D_0, point3D + vector3D_1 * 12.0, 0.6);
		h5knCXr5Zhv(meshGeometry3D_2, point3D_1, point3D2 + vector3D_1 * 12.0, 0.6);
		Vector3D vector3D = point3D2 - point3D;
		if (!(vector3D.Length <= 0.0001))
		{
			vector3D.Normalize();
		}
		Vector3D vector3D2 = vector3D + vector3D_1;
		if (vector3D2.Length > 0.0001)
		{
			vector3D2.Normalize();
		}
		h5knCXr5Zhv(meshGeometry3D_2, point3D - vector3D2 * 8.0, point3D + vector3D2 * 8.0, 1.5);
		h5knCXr5Zhv(meshGeometry3D_2, point3D2 - vector3D2 * 8.0, point3D2 + vector3D2 * 8.0, 1.5);
		Point3D point3D3 = new Point3D((point3D.X + point3D2.X) / 2.0, (point3D.Y + point3D2.Y) / 2.0, (point3D.Z + point3D2.Z) / 2.0);
		list_2.Add(new WebStiffenerPreviewDimension
		{
			Point3D = point3D3,
			P1 = point3D,
			P2 = point3D2,
			OffsetDir = vector3D_1,
			Text = string_0
		});
	}

	private static Point3D j8dnC2EJy6p(XYZ xyz_4, XYZ xyz_5, XYZ xyz_6, XYZ xyz_7, XYZ xyz_8)
	{
		XYZ xYZ = xyz_4 - xyz_5;
		double x = xYZ.DotProduct(xyz_6) * 304.8;
		double y = xYZ.DotProduct(xyz_7) * 304.8;
		double z = xYZ.DotProduct(xyz_8) * 304.8;
		return new Point3D(x, y, z);
	}

	private void aifnCfZ0hPw()
	{
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0509: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		if (PreviewCanvas == null || h6yniG5Okyr == null)
		{
			return;
		}
		((System.Windows.Controls.Panel)PreviewCanvas).Children.Clear();
		zF1nCyxk3cu((Canvas)PreviewCanvas);
		object showDimsCheckBox = ShowDimsCheckBox;
		if (showDimsCheckBox == null || ((System.Windows.Controls.Primitives.ToggleButton)showDimsCheckBox).IsChecked != true)
		{
			return;
		}
		double num = ((FrameworkElement)PreviewCanvas).ActualWidth;
		double num2 = ((FrameworkElement)PreviewCanvas).ActualHeight;
		if (num <= 0.0 || num2 <= 0.0)
		{
			if (!(((FrameworkElement)PreviewCanvas).Parent is FrameworkElement { ActualWidth: >0.0, ActualHeight: >0.0 } frameworkElement))
			{
				num = 600.0;
				num2 = 500.0;
			}
			else
			{
				num = frameworkElement.ActualWidth;
				num2 = frameworkElement.ActualHeight;
			}
		}
		Point value;
		Size desiredSize;
		foreach (WebStiffenerPreviewDimension item in UivniBbgX8L)
		{
			System.Windows.Point? val = vXlnCIX0dGp(item.Point3D, h6yniG5Okyr, num, num2);
			System.Windows.Point? val2 = vXlnCIX0dGp(item.P1, h6yniG5Okyr, num, num2);
			System.Windows.Point? val3 = vXlnCIX0dGp(item.P2, h6yniG5Okyr, num, num2);
			if (!val.HasValue || !val2.HasValue || !val3.HasValue)
			{
				continue;
			}
			value = val3.Value;
			double x = value.X;
			value = val2.Value;
			double num3 = x - value.X;
			value = val3.Value;
			double y = value.Y;
			value = val2.Value;
			double num4 = y - value.Y;
			double num5 = Math.Atan2(num4, num3) * 180.0 / Math.PI;
			if (num5 <= 90.0)
			{
				if (num5 < -90.0)
				{
					num5 += 180.0;
				}
			}
			else
			{
				num5 -= 180.0;
			}
			double num6 = Math.Sqrt(num3 * num3 + num4 * num4);
			double num7 = 0.0;
			double num8 = -1.0;
			if (num6 > 0.001)
			{
				num7 = (0.0 - num4) / num6;
				num8 = num3 / num6;
				if (num8 > 0.0)
				{
					num7 = 0.0 - num7;
					num8 = 0.0 - num8;
				}
			}
			double num9 = 9.0;
			value = val.Value;
			double num10 = value.X + num7 * num9;
			value = val.Value;
			double num11 = value.Y + num8 * num9;
			TextBlock textBlock = new TextBlock
			{
				Text = item.Text,
				FontSize = 11.0,
				FontWeight = FontWeights.SemiBold,
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(byte.MaxValue, byte.MaxValue, byte.MaxValue)),
				RenderTransformOrigin = new Point(0.5, 0.5),
				RenderTransform = new RotateTransform(num5)
			};
			textBlock.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			desiredSize = textBlock.DesiredSize;
			double width = desiredSize.Width;
			desiredSize = textBlock.DesiredSize;
			double height = desiredSize.Height;
			Canvas.SetLeft(textBlock, num10 - width / 2.0);
			Canvas.SetTop(textBlock, num11 - height / 2.0);
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(textBlock);
		}
		System.Windows.Point? val4 = vXlnCIX0dGp(new Point3D(0.0, 0.0, 0.0), h6yniG5Okyr, num, num2);
		System.Windows.Point? val5 = vXlnCIX0dGp(new Point3D(GExniLmcuJ1, 0.0, 0.0), h6yniG5Okyr, num, num2);
		if (val4.HasValue)
		{
			Border border = new Border
			{
				Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 15, 23, 42)),
				BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(59, 130, 246)),
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(4.0),
				Padding = new Thickness(6.0, 2.0, 6.0, 2.0),
				Child = new TextBlock
				{
					Text = "▶ ĐẦU (X=0)",
					FontSize = 10.0,
					FontWeight = FontWeights.Bold,
					Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(147, 197, 253))
				}
			};
			border.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			value = val4.Value;
			double x2 = value.X;
			desiredSize = border.DesiredSize;
			Canvas.SetLeft(border, x2 - desiredSize.Width / 2.0);
			value = val4.Value;
			Canvas.SetTop(border, value.Y + 30.0);
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(border);
		}
		if (val5.HasValue)
		{
			Border border2 = new Border
			{
				Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 15, 23, 42)),
				BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(59, 130, 246)),
				BorderThickness = new Thickness(1.0),
				CornerRadius = new CornerRadius(4.0),
				Padding = new Thickness(6.0, 2.0, 6.0, 2.0),
				Child = new TextBlock
				{
					Text = $"◀ CUỐI (X={Math.Round(GExniLmcuJ1)})",
					FontSize = 10.0,
					FontWeight = FontWeights.Bold,
					Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(147, 197, 253))
				}
			};
			border2.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
			value = val5.Value;
			double x3 = value.X;
			desiredSize = border2.DesiredSize;
			Canvas.SetLeft(border2, x3 - desiredSize.Width / 2.0);
			value = val5.Value;
			Canvas.SetTop(border2, value.Y + 30.0);
			((System.Windows.Controls.Panel)PreviewCanvas).Children.Add(border2);
		}
	}

	public static System.Windows.Point? vXlnCIX0dGp(Point3D point3D_0, object object_8, double double_13, double double_14)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (object_8 == null || double_13 <= 0.0 || !(double_14 > 0.0))
		{
			return null;
		}
		Vector3D lookDirection = ((ProjectionCamera)object_8).LookDirection;
		if (lookDirection.Length >= 1E-06)
		{
			lookDirection.Normalize();
			Vector3D vector = ((ProjectionCamera)object_8).UpDirection;
			if (!(vector.Length >= 1E-06))
			{
				vector = new Vector3D(0.0, 0.0, 1.0);
			}
			vector.Normalize();
			Vector3D vector3D = Vector3D.CrossProduct(lookDirection, vector);
			if (vector3D.Length >= 1E-06)
			{
				vector3D.Normalize();
				vector = Vector3D.CrossProduct(vector3D, lookDirection);
				vector.Normalize();
				Vector3D vector2 = point3D_0 - ((ProjectionCamera)object_8).Position;
				double num = Vector3D.DotProduct(vector2, vector3D);
				double num2 = Vector3D.DotProduct(vector2, vector);
				double num3 = ((OrthographicCamera)object_8).Width;
				if (!(num3 > 0.0))
				{
					num3 = 1000.0;
				}
				double num4 = num3 * (double_14 / double_13);
				double num5 = (num / num3 + 0.5) * double_13;
				double num6 = ((0.0 - num2) / num4 + 0.5) * double_14;
				return new Point(num5, num6);
			}
			return null;
		}
		return null;
	}

	private void zF1nCyxk3cu(Canvas canvas_0)
	{
		StackPanel JRZTYJlLgdt = new StackPanel
		{
			Orientation = Orientation.Vertical,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 15, 23, 42)),
			Margin = new Thickness(10.0)
		};
		Border element = new Border
		{
			Child = JRZTYJlLgdt,
			BorderBrush = new SolidColorBrush(System.Windows.Media.Color.FromRgb(51, 65, 85)),
			BorderThickness = new Thickness(1.0),
			CornerRadius = new CornerRadius(6.0),
			Padding = new Thickness(8.0, 6.0, 8.0, 6.0)
		};
		Action<string, string, System.Windows.Media.Color> action = (string title, string profileInfo, System.Windows.Media.Color color) =>
		{
			StackPanel stackPanel = new StackPanel
			{
				Orientation = Orientation.Horizontal,
				Margin = new Thickness(0.0, 2.5, 0.0, 2.5)
			};
			System.Windows.Shapes.Rectangle element2 = new System.Windows.Shapes.Rectangle
			{
				Width = 12.0,
				Height = 12.0,
				Fill = new SolidColorBrush(color),
				Stroke = new SolidColorBrush(System.Windows.Media.Color.FromRgb(203, 213, 225)),
				StrokeThickness = 1.0,
				RadiusX = 2.0,
				RadiusY = 2.0,
				Margin = new Thickness(0.0, 2.0, 7.0, 0.0),
				VerticalAlignment = VerticalAlignment.Top
			};
			StackPanel stackPanel2 = new StackPanel
			{
				Orientation = Orientation.Vertical
			};
			TextBlock element3 = new TextBlock
			{
				Text = title,
				FontSize = 10.5,
				FontWeight = FontWeights.SemiBold,
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(241, 245, 249)),
				VerticalAlignment = VerticalAlignment.Center
			};
			stackPanel2.Children.Add(element3);
			if (!string.IsNullOrEmpty(profileInfo))
			{
				TextBlock element4 = new TextBlock
				{
					Text = profileInfo,
					FontSize = 9.5,
					Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(148, 163, 184)),
					Margin = new Thickness(0.0, 1.0, 0.0, 0.0)
				};
				stackPanel2.Children.Add(element4);
			}
			stackPanel.Children.Add(element2);
			stackPanel.Children.Add(stackPanel2);
			JRZTYJlLgdt.Children.Add(stackPanel);
		};
		string text = (POSniVpLVeR ? "Cột thép" : "Dầm thép");
		string text2 = ((q9snCtsD2hR == null) ? "Member" : $"{((Element)q9snCtsD2hR).Name} (ID: {((Element)q9snCtsD2hR).Id.bqynAg4Pog4()})");
		action(arg2: PuiniCmuG3w ? $"Tiết diện thay đổi: H={Math.Round(WVdniiJeGHn)}~{Math.Round(AFanie96VLw)} × B={Math.Round(ByAnilSKhRL)}~{Math.Round(anAniMYef12)} (tf={DoMniHkxkuh}, tw={eB3niUCEkSv})" : $"H={Math.Round(MuRninhWTMC)} × B={Math.Round(SlbnisUdCFc)} (tf={DoMniHkxkuh}, tw={eB3niUCEkSv})", arg1: text + ": " + text2, arg3: System.Windows.Media.Color.FromRgb(37, 99, 235));
		action("Sườn gia cường bụng", "Tấm thép thích ứng hình học + Hàn", System.Windows.Media.Color.FromRgb(124, 58, 237));
		string text3 = ((Math.Abs(RjKni9OnX6N) >= 0.005) ? $"Dốc {Math.Round(RjKni9OnX6N * 100.0, 1)}%" : "Phẳng");
		string text4 = ((Math.Abs(AyPnixe5xnE) >= 0.005) ? $"Dốc {Math.Round(AyPnixe5xnE * 100.0, 1)}%" : "Phẳng");
		action("Định hướng Cánh", "Cánh Trên: " + text3 + " | Cánh Dưới: " + text4, System.Windows.Media.Color.FromRgb(16, 185, 129));
		Canvas.SetLeft(element, 10.0);
		Canvas.SetTop(element, 10.0);
		canvas_0.Children.Add(element);
	}

	private void PZbnCSjIHAV(object sender, RoutedEventArgs e)
	{
		SteelWebStiffenerConfig dbXTYbGKhA7 = GxwnCcfmi0u();
		if (dbXTYbGKhA7 == null)
		{
			return;
		}
		SteelWebStiffenerConfigStorage.ABiTUBrpM2C(dbXTYbGKhA7);
		ep8nCAsR80R.kvhTmhyDBp((UIApplication app) =>
		{
			if (SteelWebStiffenerService.t6JTUqdSSJX(app.ActiveUIDocument.Document, list_0: dbXTYbGKhA7.CreatedHandles, object_1: q9snCtsD2hR, steelWebStiffenerConfig_0: dbXTYbGKhA7, list_1: out var list_))
			{
				dbXTYbGKhA7.CreatedHandles = list_;
				SteelWebStiffenerConfigStorage.ts8TUDbZrjj((Element)q9snCtsD2hR, dbXTYbGKhA7);
				TaskDialog.Show("HtStructural", "Đã tạo thành công các tấm sườn gia cường bụng!");
			}
			else
			{
				TaskDialog.Show("HtStructural", "Lỗi khi tạo sườn gia cường: " + SteelWebStiffenerService.LastErrorMessage);
			}
		});
		JOAnCF3Zvn2.Raise();
	}

	private void PgcnCWGMmP5(object sender, RoutedEventArgs e)
	{
		SteelWebStiffenerConfig ApqTYGbs5Ns = GxwnCcfmi0u();
		if (ApqTYGbs5Ns == null)
		{
			return;
		}
		SteelWebStiffenerConfigStorage.ABiTUBrpM2C(ApqTYGbs5Ns);
		Hide();
		try
		{
			SelectionPromptBanner.Show("Sườn Gia Cường", "Chọn các Cột/Dầm thép cần gán sườn gia cường hàng loạt...");
			IList<Autodesk.Revit.DB.Reference> QsATYhe4TG8 = ouonCd8seT3.Selection.PickObjects(ObjectType.Element, new WebStiffenerMemberSelectionFilter(), "Quét chọn các cột hoặc dầm thép cần gán sườn gia cường.");
			if (QsATYhe4TG8 == null || QsATYhe4TG8.Count == 0)
			{
				Show();
				return;
			}
			ep8nCAsR80R.kvhTmhyDBp((UIApplication app) =>
			{
				Document document = app.ActiveUIDocument.Document;
				int num = 0;
				int num2 = 0;
				foreach (Autodesk.Revit.DB.Reference item in QsATYhe4TG8)
				{
					if (document.GetElement(item) is FamilyInstance familyInstance)
					{
						SteelWebStiffenerConfig steelWebStiffenerConfig = SteelWebStiffenerConfigStorage.TlJTUbnOYNt(familyInstance);
						List<string> list_ = ((steelWebStiffenerConfig != null) ? steelWebStiffenerConfig.CreatedHandles : new List<string>());
						if (SteelWebStiffenerService.t6JTUqdSSJX(document, familyInstance, ApqTYGbs5Ns, list_, out var list_2))
						{
							SteelWebStiffenerConfig steelWebStiffenerConfig2 = ApqTYGbs5Ns.Clone();
							steelWebStiffenerConfig2.CreatedHandles = list_2;
							SteelWebStiffenerConfigStorage.ts8TUDbZrjj(familyInstance, steelWebStiffenerConfig2);
							num++;
						}
						else
						{
							num2++;
						}
					}
				}
				MessageBox.Show($"Hoàn tất dựng sườn gia cường hàng loạt:\n- Thành công: {num}\n- Thất bại: {num2}", "HtStructural", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			});
			JOAnCF3Zvn2.Raise();
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
			Show();
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			Show();
		}
	}

	private void GBvnC8CsxEE(object sender, RoutedEventArgs e)
	{
		uVGnC5vPgWC();
	}

	public void uVGnC5vPgWC()
	{
		Hide();
		try
		{
			SelectionPromptBanner.Show("Sườn Gia Cường", "Chọn Cột hoặc Dầm thép mới...");
			Autodesk.Revit.DB.Reference reference = ouonCd8seT3.Selection.PickObject(ObjectType.Element, new WebStiffenerMemberSelectionFilter(), "Chọn một Cột hoặc Dầm thép.");
			if (reference != null && ho3nCpsSSKZ.GetElement(reference) is FamilyInstance familyInstance)
			{
				q9snCtsD2hR = familyInstance;
				fQRnCjByfPD();
				PTpnChK5auG();
			}
		}
		catch (Autodesk.Revit.Exceptions.OperationCanceledException)
		{
		}
		finally
		{
			SelectionPromptBanner.kgo9bEPQU1();
			Show();
		}
	}

	private void tTqnCupJam7(object sender, RoutedEventArgs e)
	{
		Close();
	}

	private void KnFnC153K26()
	{
		if (h6yniG5Okyr != null)
		{
			double num = c3oniP4pcJG * Math.PI / 180.0;
			double num2 = HqWniRIvS4t * Math.PI / 180.0;
			double num3 = PAqniJ2Jg31 * Math.Cos(num2) * Math.Sin(num);
			double num4 = (0.0 - PAqniJ2Jg31) * Math.Cos(num2) * Math.Cos(num);
			double num5 = PAqniJ2Jg31 * Math.Sin(num2);
			Vector3D vector3D = new Vector3D(0.0 - num3, 0.0 - num4, 0.0 - num5);
			if (vector3D.Length <= 0.0001)
			{
				vector3D = new Vector3D(0.0, 1.0, 0.0);
			}
			else
			{
				vector3D.Normalize();
			}
			Vector3D vector = Vector3D.CrossProduct(vector2: new Vector3D(0.0, 0.0, 1.0), vector1: vector3D);
			if (vector.Length <= 0.0001)
			{
				vector = new Vector3D(1.0, 0.0, 0.0);
			}
			else
			{
				vector.Normalize();
			}
			Vector3D upDirection = Vector3D.CrossProduct(vector, vector3D);
			upDirection.Normalize();
			Point3D point3D = new Point3D(GExniLmcuJ1 / 2.0, 0.0, 0.0) + gJAniDHR0eI;
			Point3D position = new Point3D(point3D.X + num3, point3D.Y + num4, point3D.Z + num5);
			((ProjectionCamera)h6yniG5Okyr).Position = position;
			((ProjectionCamera)h6yniG5Okyr).LookDirection = new Vector3D(point3D.X - position.X, point3D.Y - position.Y, point3D.Z - position.Z);
			((ProjectionCamera)h6yniG5Okyr).UpDirection = upDirection;
			((OrthographicCamera)h6yniG5Okyr).Width = PAqniJ2Jg31;
			aifnCfZ0hPw();
		}
	}

	private void Dj9nC7Oai4F(object sender, MouseWheelEventArgs e)
	{
		if (e.Delta <= 0)
		{
			PAqniJ2Jg31 = Math.Min(60000.0, PAqniJ2Jg31 * 1.1);
		}
		else
		{
			PAqniJ2Jg31 = Math.Max(150.0, PAqniJ2Jg31 * 0.9);
		}
		KnFnC153K26();
	}

	private void XoqnCO1bBl0(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		dSwnivpwQyP = true;
		pBqnib0yuLB = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void GnEnCqmoARd(object sender, MouseButtonEventArgs e)
	{
		dSwnivpwQyP = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void cjwnCg4EnJU(object sender, MouseEventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (!dSwnivpwQyP)
		{
			return;
		}
		Point position = e.GetPosition((UIElement)sender);
		double num = position.X - pBqnib0yuLB.X;
		double num2 = position.Y - pBqnib0yuLB.Y;
		pBqnib0yuLB = position;
		if (Keyboard.IsKeyDown((Key)118) || Keyboard.IsKeyDown((Key)119) || e.MiddleButton == MouseButtonState.Pressed || e.RightButton == MouseButtonState.Pressed)
		{
			Vector3D vector3D = ((ProjectionCamera)h6yniG5Okyr).LookDirection;
			if (vector3D.Length <= 0.0001)
			{
				vector3D = new Vector3D(0.0, 1.0, 0.0);
			}
			else
			{
				vector3D.Normalize();
			}
			Vector3D vector = ((ProjectionCamera)h6yniG5Okyr).UpDirection;
			if (vector.Length <= 0.0001)
			{
				vector = new Vector3D(0.0, 0.0, 1.0);
			}
			else
			{
				vector.Normalize();
			}
			Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, vector);
			if (vector3D2.Length <= 0.0001)
			{
				vector3D2 = new Vector3D(1.0, 0.0, 0.0);
			}
			else
			{
				vector3D2.Normalize();
			}
			vector = Vector3D.CrossProduct(vector3D2, vector3D);
			vector.Normalize();
			double num3 = PAqniJ2Jg31 / 600.0;
			gJAniDHR0eI += (-vector3D2 * num + vector * num2) * num3;
		}
		else
		{
			c3oniP4pcJG = (c3oniP4pcJG - num * 0.5) % 360.0;
			HqWniRIvS4t = Math.Max(-85.0, Math.Min(85.0, HqWniRIvS4t - num2 * 0.5));
		}
		KnFnC153K26();
	}

	private void VCKnCamAuSt(object sender, SizeChangedEventArgs e)
	{
		PTpnChK5auG();
	}

	private void xNonCK3X0rh(object sender, RoutedEventArgs e)
	{
		c3oniP4pcJG = 45.0;
		HqWniRIvS4t = 25.0;
		PAqniJ2Jg31 = Math.Max(1200.0, GExniLmcuJ1 * 0.9);
		gJAniDHR0eI = new Vector3D(0.0, 0.0, 0.0);
		KnFnC153K26();
	}

	private void zrAnCEXnpZ4(object sender, RoutedEventArgs e)
	{
		c3oniP4pcJG = 0.0;
		HqWniRIvS4t = 0.0;
		PAqniJ2Jg31 = Math.Max(1200.0, GExniLmcuJ1 * 0.9);
		gJAniDHR0eI = new Vector3D(0.0, 0.0, 0.0);
		KnFnC153K26();
	}

	private void oC1nC4nko8B(object sender, RoutedEventArgs e)
	{
		c3oniP4pcJG = 90.0;
		HqWniRIvS4t = 0.0;
		PAqniJ2Jg31 = Math.Max(1000.0, Math.Max(WVdniiJeGHn, AFanie96VLw) * 2.5);
		gJAniDHR0eI = new Vector3D(0.0, 0.0, 0.0);
		KnFnC153K26();
	}

	private void Q2KnCoWp9vE(object sender, RoutedEventArgs e)
	{
		c3oniP4pcJG = 0.0;
		HqWniRIvS4t = 89.9;
		PAqniJ2Jg31 = Math.Max(1200.0, GExniLmcuJ1 * 0.9);
		gJAniDHR0eI = new Vector3D(0.0, 0.0, 0.0);
		KnFnC153K26();
	}

	private void A2jnCktdZvM(object sender, RoutedEventArgs e)
	{
		xNonCK3X0rh(sender, e);
	}


	internal static bool R2g2x0habct7KCgdrTbq()
	{
		return OCTlROhaDOcyFPELCua3 == null;
	}
}

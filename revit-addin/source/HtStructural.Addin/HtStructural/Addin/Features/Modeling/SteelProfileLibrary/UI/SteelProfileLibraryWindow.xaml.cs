using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Handlers;
using HtStructural.Addin.Features.Modeling.SteelProfileLibrary.Models;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.SteelProfileLibrary.UI;

public partial class SteelProfileLibraryWindow : BaseWindow, IComponentConnector
{
	private readonly UIApplication teaezP7Qu4s;

	private string LoRezR7smYq = "H_BEAM";

	private readonly SteelProfileLibraryHandler zb6ezJnnohu;

	private readonly ExternalEvent WuTezDDIRKG;

	private readonly CustomProfileRepository IwkezbXfFan = new CustomProfileRepository();

	private IList<Curve> ofGezv8Fxmt;

	private bool iDHezBpeZX7;

	private static object aBnVs6QDuot5tSPRI2kx;

	public SteelProfileLibraryWindow(UIApplication uiapplication_1)
	{
		teaezP7Qu4s = uiapplication_1;
		InitializeComponent();
		zb6ezJnnohu = new SteelProfileLibraryHandler();
		WuTezDDIRKG = ExternalEvent.Create(zb6ezJnnohu);
		zb6ezJnnohu.OnCreateCompleted = (ProfileCreationResult profileCreationResult_0, string string_1) =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				if (!string.IsNullOrEmpty(string_1) || profileCreationResult_0 == null)
				{
					StatusText.Text = "Loi tao Profile: " + string_1;
				}
				else
				{
					StatusText.Text = profileCreationResult_0.MHrlnbcFnnx();
					zWPezeWTfRB();
				}
			}));
		};
		zb6ezJnnohu.OnDetailLinesAnalyzed = (DetailLineProfileAnalysis a8AYOMlVERNDKH3YYci3_0) =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				AZHezUMvhwQ(a8AYOMlVERNDKH3YYci3_0);
			}));
		};
		zb6ezJnnohu.OnPlacementStarted = () =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)Hide);
		};
		zb6ezJnnohu.OnPlacementCompleted = () =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				Show();
				Activate();
			}));
		};
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			DC6ezVTDoat();
			WGeezi8r3q7();
			zWPezeWTfRB();
		};
	}

	private void zG7etzgwII7(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { Tag: string tag })
		{
			LoRezR7smYq = tag;
			ofGezv8Fxmt = null;
			if (CreateBeamCheckBox != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)CreateBeamCheckBox).IsChecked = true;
			}
			if (CreateColumnCheckBox != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)CreateColumnCheckBox).IsChecked = true;
			}
			DC6ezVTDoat();
			iFUezngutXG();
			WGeezi8r3q7();
		}
	}

	private void DC6ezVTDoat()
	{
		StatusText.Text = "Mẫu tiết diện hiện tại: " + LoRezR7smYq;
		bool flag = LoRezR7smYq == "PIPE_ROUND";
		bool flag2 = ProfileFamilyCreator.DGClVeCsA0G(LoRezR7smYq);
		if (FlangeBox != null)
		{
			((UIElement)FlangeBox).IsEnabled = !flag;
		}
		if (CreateBeamCheckBox != null)
		{
			((UIElement)CreateBeamCheckBox).IsEnabled = flag2;
		}
		if (CreateColumnCheckBox != null)
		{
			((UIElement)CreateColumnCheckBox).IsEnabled = flag2;
		}
		if (!flag2)
		{
			if (CreateBeamCheckBox != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)CreateBeamCheckBox).IsChecked = false;
			}
			if (CreateColumnCheckBox != null)
			{
				((System.Windows.Controls.Primitives.ToggleButton)CreateColumnCheckBox).IsChecked = false;
			}
		}
		if (TrussCompatText != null)
		{
			bool flag3 = flag2;
			TrussCompatText.Text = ((!flag3) ? "⚠ Tiết diện tùy chỉnh từ Detail Line" : "✔ Mẫu tiết diện chuẩn (Profile Loop)");
			TrussCompatText.Foreground = ((!flag3) ? ((TryFindResource("TextSecondaryBrush") as Brush) ?? Brushes.Gray) : ((TryFindResource("PrimaryBrush") as Brush) ?? Brushes.DodgerBlue));
		}
	}

	private void iFUezngutXG()
	{
		if (!(LoRezR7smYq == "H_BEAM"))
		{
			if (LoRezR7smYq == "C_CHANNEL")
			{
				((System.Windows.Controls.TextBox)NameBox).Text = "C200x73x7.0x10";
				((System.Windows.Controls.TextBox)HeightBox).Text = "200";
				((System.Windows.Controls.TextBox)WidthBox).Text = "73";
				((System.Windows.Controls.TextBox)WebBox).Text = "7.0";
				((System.Windows.Controls.TextBox)FlangeBox).Text = "10.0";
			}
			else if (!(LoRezR7smYq == "BOX_RECT"))
			{
				if (!(LoRezR7smYq == "PIPE_ROUND"))
				{
					if (LoRezR7smYq == "L_ANGLE")
					{
						((System.Windows.Controls.TextBox)NameBox).Text = "L100x100x8";
						((System.Windows.Controls.TextBox)HeightBox).Text = "100";
						((System.Windows.Controls.TextBox)WidthBox).Text = "100";
						((System.Windows.Controls.TextBox)WebBox).Text = "8.0";
						((System.Windows.Controls.TextBox)FlangeBox).Text = "8.0";
					}
				}
				else
				{
					((System.Windows.Controls.TextBox)NameBox).Text = "ONG D114.3x4.5";
					((System.Windows.Controls.TextBox)HeightBox).Text = "114.3";
					((System.Windows.Controls.TextBox)WidthBox).Text = "114.3";
					((System.Windows.Controls.TextBox)WebBox).Text = "4.5";
					((System.Windows.Controls.TextBox)FlangeBox).Text = "4.5";
				}
			}
			else
			{
				((System.Windows.Controls.TextBox)NameBox).Text = "HOP 150x100x4.5";
				((System.Windows.Controls.TextBox)HeightBox).Text = "150";
				((System.Windows.Controls.TextBox)WidthBox).Text = "100";
				((System.Windows.Controls.TextBox)WebBox).Text = "4.5";
				((System.Windows.Controls.TextBox)FlangeBox).Text = "4.5";
			}
		}
		else
		{
			((System.Windows.Controls.TextBox)NameBox).Text = "H300x150x6.5x9";
			((System.Windows.Controls.TextBox)HeightBox).Text = "300";
			((System.Windows.Controls.TextBox)WidthBox).Text = "150";
			((System.Windows.Controls.TextBox)WebBox).Text = "6.5";
			((System.Windows.Controls.TextBox)FlangeBox).Text = "9.0";
		}
	}

	private void CS4ezsk5MAu(object sender, RoutedEventArgs e)
	{
		try
		{
			ProfileDefinition profileDefinition = new ProfileDefinition
			{
				Name = ((System.Windows.Controls.TextBox)NameBox).Text.Trim(),
				Category = LoRezR7smYq,
				Height = dbiez9IqRoP(((System.Windows.Controls.TextBox)HeightBox).Text),
				Width = dbiez9IqRoP(((System.Windows.Controls.TextBox)WidthBox).Text),
				WebThickness = dbiez9IqRoP(((System.Windows.Controls.TextBox)WebBox).Text),
				FlangeThickness = dbiez9IqRoP(((System.Windows.Controls.TextBox)FlangeBox).Text),
				SteelGrade = GradeBox.Text.Trim(),
				CreateBeamType = (((System.Windows.Controls.Primitives.ToggleButton)CreateBeamCheckBox).IsChecked == true),
				CreateColumnType = (((System.Windows.Controls.Primitives.ToggleButton)CreateColumnCheckBox).IsChecked == true),
				CreateProfileRfa = (((System.Windows.Controls.Primitives.ToggleButton)CreateProfileCheckBox).IsChecked == true),
				PlaceAfterCreate = (((System.Windows.Controls.Primitives.ToggleButton)PlaceAfterCreateCheckBox).IsChecked == true),
				PlacementTarget = ((((Selector)PlacementTargetComboBox).SelectedValue as string) ?? "Beam")
			};
			if (profileDefinition.CreateBeamType || profileDefinition.CreateColumnType || profileDefinition.CreateProfileRfa)
			{
				zb6ezJnnohu.Action = ProfileLibraryAction.CreateTemplate;
				zb6ezJnnohu.Definition = profileDefinition;
				zb6ezJnnohu.CustomCurves = ofGezv8Fxmt;
				WuTezDDIRKG.Raise();
				StatusText.Text = (profileDefinition.PlaceAfterCreate ? "Đang tạo Type; sau đó Revit sẽ chuyển sang lệnh dựng cấu kiện..." : "Đang tạo tiết diện, nạp Type Dầm/Cột và ghi metadata...");
				return;
			}
			throw new InvalidOperationException("Hãy chọn ít nhất một đầu ra cần tạo.");
		}
		catch (Exception ex)
		{
			StatusText.Text = "Loi: " + ex.Message;
		}
	}

	private void kGnezH1jrwk(object sender, RoutedEventArgs e)
	{
		zb6ezJnnohu.Action = ProfileLibraryAction.PickDetailLines;
		WuTezDDIRKG.Raise();
		StatusText.Text = "Quet chon cac Detail Line tren mat bang Revit...";
	}

	private void AZHezUMvhwQ(DetailLineProfileAnalysis a8AYOMlVERNDKH3YYci3_0)
	{
		TextBlock statusText;
		object obj;
		if (a8AYOMlVERNDKH3YYci3_0 == null || !a8AYOMlVERNDKH3YYci3_0.IsValid)
		{
			statusText = StatusText;
			if (a8AYOMlVERNDKH3YYci3_0 == null)
			{
				obj = null;
			}
			else
			{
				obj = a8AYOMlVERNDKH3YYci3_0.ErrorMessage;
				if (obj != null)
				{
					goto IL_0028;
				}
			}
			obj = "Khong nhan duoc Detail Line.";
			goto IL_0028;
		}
		ofGezv8Fxmt = a8AYOMlVERNDKH3YYci3_0.CenteredCurves;
		LoRezR7smYq = a8AYOMlVERNDKH3YYci3_0.DetectedCategory;
		if (a8AYOMlVERNDKH3YYci3_0.Definition != null)
		{
			((System.Windows.Controls.TextBox)NameBox).Text = a8AYOMlVERNDKH3YYci3_0.Definition.Name;
			((System.Windows.Controls.TextBox)HeightBox).Text = a8AYOMlVERNDKH3YYci3_0.Definition.Height.ToString("F1", CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)WidthBox).Text = a8AYOMlVERNDKH3YYci3_0.Definition.Width.ToString("F1", CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)WebBox).Text = a8AYOMlVERNDKH3YYci3_0.Definition.WebThickness.ToString("F1", CultureInfo.InvariantCulture);
			((System.Windows.Controls.TextBox)FlangeBox).Text = a8AYOMlVERNDKH3YYci3_0.Definition.FlangeThickness.ToString("F1", CultureInfo.InvariantCulture);
		}
		DC6ezVTDoat();
		WGeezi8r3q7();
		StatusText.Text = "Da nhan " + (ofGezv8Fxmt?.Count ?? 0) + " Detail Line (Dang: " + LoRezR7smYq + "). Kiem tra roi bam Tao Profile.";
		return;
		IL_0028:
		statusText.Text = "Loi: " + (string?)obj;
	}

	private void Aw0ezLVnlDB(object sender, TextChangedEventArgs e)
	{
		WGeezi8r3q7();
	}

	private void iWvezCSdDNN(object sender, SizeChangedEventArgs e)
	{
		WGeezi8r3q7();
	}

	private void WGeezi8r3q7()
	{
		try
		{
			if (ProfilePreviewCanvas == null || !(((FrameworkElement)ProfilePreviewCanvas).ActualWidth >= 20.0) || ((FrameworkElement)ProfilePreviewCanvas).ActualHeight < 20.0)
			{
				return;
			}
			((System.Windows.Controls.Panel)ProfilePreviewCanvas).Children.Clear();
			double num = HFCezxgymsP(((System.Windows.Controls.TextBox)WidthBox)?.Text, 150.0);
			double num2 = HFCezxgymsP(((System.Windows.Controls.TextBox)HeightBox)?.Text, 300.0);
			double webThickness = HFCezxgymsP(((System.Windows.Controls.TextBox)WebBox)?.Text, 6.5);
			double flangeThickness = HFCezxgymsP(((System.Windows.Controls.TextBox)FlangeBox)?.Text, 9.0);
			if (num <= 0.0)
			{
				num = 150.0;
			}
			if (!(num2 > 0.0))
			{
				num2 = 300.0;
			}
			double actualWidth = ((FrameworkElement)ProfilePreviewCanvas).ActualWidth;
			double actualHeight = ((FrameworkElement)ProfilePreviewCanvas).ActualHeight;
			double num3 = 35.0;
			double num4 = Math.Min((actualWidth - 70.0) / num, (actualHeight - 70.0) / num2);
			if (!(num4 > 0.0))
			{
				num4 = 1.0;
			}
			double num5 = actualWidth / 2.0;
			double num6 = actualHeight / 2.0;
			Brush stroke = (TryFindResource("PrimaryBrush") as Brush) ?? Brushes.DodgerBlue;
			if (!(TryFindResource("CardBackgroundBrush") is Brush))
			{
				_ = Brushes.DarkSlateGray;
			}
			Brush stroke2 = (TryFindResource("TextSecondaryBrush") as Brush) ?? Brushes.Gray;
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = num3 / 2.0,
				Y1 = num6,
				X2 = actualWidth - num3 / 2.0,
				Y2 = num6,
				Stroke = stroke2,
				StrokeDashArray = new DoubleCollection { 4.0, 4.0 },
				StrokeThickness = 0.8
			};
			System.Windows.Shapes.Line element2 = new System.Windows.Shapes.Line
			{
				X1 = num5,
				Y1 = num3 / 2.0,
				X2 = num5,
				Y2 = actualHeight - num3 / 2.0,
				Stroke = stroke2,
				StrokeDashArray = new DoubleCollection { 4.0, 4.0 },
				StrokeThickness = 0.8
			};
			((System.Windows.Controls.Panel)ProfilePreviewCanvas).Children.Add(element);
			((System.Windows.Controls.Panel)ProfilePreviewCanvas).Children.Add(element2);
			IList<Curve> list = ((ofGezv8Fxmt != null && ofGezv8Fxmt.Count > 0) ? ofGezv8Fxmt : ProfileFamilyCreator.E7GlVVZETFb(new ProfileDefinition
			{
				Category = LoRezR7smYq,
				Height = num2,
				Width = num,
				WebThickness = webThickness,
				FlangeThickness = flangeThickness
			}));
			foreach (Curve item in list)
			{
				if (!(item is Autodesk.Revit.DB.Line line))
				{
					if (item is Arc { Center: var center } arc)
					{
						double num7 = arc.Radius * 304.8 * num4;
						double num8 = num5 + center.X * 304.8 * num4;
						double num9 = num6 - center.Y * 304.8 * num4;
						System.Windows.Shapes.Ellipse element3 = new System.Windows.Shapes.Ellipse
						{
							Width = num7 * 2.0,
							Height = num7 * 2.0,
							Stroke = stroke,
							StrokeThickness = 1.8
						};
						Canvas.SetLeft(element3, num8 - num7);
						Canvas.SetTop(element3, num9 - num7);
						((System.Windows.Controls.Panel)ProfilePreviewCanvas).Children.Add(element3);
					}
				}
				else
				{
					XYZ endPoint = line.GetEndPoint(0);
					XYZ endPoint2 = line.GetEndPoint(1);
					double x = num5 + endPoint.X * 304.8 * num4;
					double y = num6 - endPoint.Y * 304.8 * num4;
					double x2 = num5 + endPoint2.X * 304.8 * num4;
					double y2 = num6 - endPoint2.Y * 304.8 * num4;
					System.Windows.Shapes.Line element4 = new System.Windows.Shapes.Line
					{
						X1 = x,
						Y1 = y,
						X2 = x2,
						Y2 = y2,
						Stroke = stroke,
						StrokeThickness = 1.8
					};
					((System.Windows.Controls.Panel)ProfilePreviewCanvas).Children.Add(element4);
				}
			}
			if (PreviewInfoText != null)
			{
				PreviewInfoText.Text = string.Format(CultureInfo.InvariantCulture, "{0} | {1:F0}×{2:F0} mm", LoRezR7smYq, num2, num);
			}
		}
		catch
		{
		}
	}

	private void zWPezeWTfRB()
	{
		if (ProfilesDataGrid != null)
		{
			List<ProfileLibraryItem> itemsSource = (from p in IwkezbXfFan.o6jezY95HSp()
				select new ProfileLibraryItem
				{
					Name = p.Name,
					Category = p.Category,
					DimensionsText = string.Format(CultureInfo.InvariantCulture, "{0:F0} × {1:F0}", p.Height, p.Width),
					ThicknessText = string.Format(CultureInfo.InvariantCulture, "tw:{0:F1} / tf:{1:F1}", p.WebThickness, p.FlangeThickness),
					ProfileCategoryText = (ProfileFamilyCreator.DGClVeCsA0G(p.Category) ? "Chuẩn" : "Detail Line"),
					BeamTypeText = F5Lezmelee2(p.BeamFamilyName, p.BeamTypeName),
					ColumnTypeText = F5Lezmelee2(p.ColumnFamilyName, p.ColumnTypeName),
					RfaPath = p.RfaPath
				}).ToList();
			((ItemsControl)ProfilesDataGrid).ItemsSource = itemsSource;
		}
	}

	private void dYwezlPepy4(object sender, RoutedEventArgs e)
	{
		try
		{
			string rootPath = IwkezbXfFan.RootPath;
			if (!Directory.Exists(rootPath))
			{
				Directory.CreateDirectory(rootPath);
			}
			Process.Start("explorer.exe", rootPath);
		}
		catch (Exception ex)
		{
			StatusText.Text = "Loi mo thu muc: " + ex.Message;
		}
	}

	private void URDezMBf6h2(object sender, RoutedEventArgs e)
	{
		zWPezeWTfRB();
		StatusText.Text = "Da lam moi danh sach Profile.";
	}

	private static double dbiez9IqRoP(string string_1)
	{
		if (!double.TryParse(string_1, NumberStyles.Float, CultureInfo.CurrentCulture, out var result) && !double.TryParse(string_1, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			throw new ArgumentException("Kích thước phải là số hợp lệ.");
		}
		return result;
	}

	private static double HFCezxgymsP(string string_1, double double_0)
	{
		if (double.TryParse(string_1, NumberStyles.Float, CultureInfo.CurrentCulture, out var result) || double.TryParse(string_1, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
		{
			return result;
		}
		return double_0;
	}

	private static string F5Lezmelee2(string string_1, string string_2)
	{
		if (!string.IsNullOrWhiteSpace(string_1))
		{
			return string_1 + " : " + string_2;
		}
		return string.Empty;
	}


	[CompilerGenerated]
	private void xPIezjJRMGL(ProfileCreationResult profileCreationResult_0, string string_1)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			if (!string.IsNullOrEmpty(string_1) || profileCreationResult_0 == null)
			{
				StatusText.Text = "Loi tao Profile: " + string_1;
			}
			else
			{
				StatusText.Text = profileCreationResult_0.MHrlnbcFnnx();
				zWPezeWTfRB();
			}
		}));
	}

	[CompilerGenerated]
	private void WWQezNF99C7(DetailLineProfileAnalysis a8AYOMlVERNDKH3YYci3_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			AZHezUMvhwQ(a8AYOMlVERNDKH3YYci3_0);
		}));
	}

	[CompilerGenerated]
	private void eDqezcaNSX7()
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)Hide);
	}

	[CompilerGenerated]
	private void W0NezTIlLmA()
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			Show();
			Activate();
		}));
	}

	[CompilerGenerated]
	private void gpKez3R8Nn0()
	{
		Show();
		Activate();
	}

	[CompilerGenerated]
	private void WgDezZTaY8h(object sender, RoutedEventArgs e)
	{
		DC6ezVTDoat();
		WGeezi8r3q7();
		zWPezeWTfRB();
	}

	internal static bool BZnuRPQD1OvkaR1Ru4nX()
	{
		return aBnVs6QDuot5tSPRI2kx == null;
	}
}

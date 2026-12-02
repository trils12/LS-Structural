using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Rebar.Foundation;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Management.QuanlyGhiChu;

using ViewSheet = Autodesk.Revit.DB.ViewSheet;

public partial class QuanlyGhiChuWindow : BaseWindow, INotifyPropertyChanged, IComponentConnector
{
	[CompilerGenerated]
	private readonly ObservableCollection<CoordinationNote> EfBLPLy3u4p = new ObservableCollection<CoordinationNote>();

	[CompilerGenerated]
	private readonly ObservableCollection<CoordinationNote> JGHLPC2x5Ka = new ObservableCollection<CoordinationNote>();

	[CompilerGenerated]
	private readonly ObservableCollection<ReviewSheetItem> pE8LPio78FS = new ObservableCollection<ReviewSheetItem>();

	private CoordinationNote O1ELPemraxk;

	private string oYeLPlJZq1I = string.Empty;

	private string vHRLPMGryNH = "ALL";

	private string GXhLP9TJnQr = "Select";

	private int iS7LPx4dk3L = 1;

	private bool RQuLPmq5sdn;

	private Point WVfLPjWJHjy;

	private UIElement ysOLPN0Uj8c;

	private System.Windows.Controls.TextBox FqBLPcKXwgM;

	private System.Windows.Controls.TextBox GpyLPTaZ9RG;

	private UIElement DmgLP3W79oM;

	private Point rd0LPZ02W1I;

	private bool O0tLPPfPAmZ;

	private readonly Stack<UIElement> bUrLPRfgOdV = new Stack<UIElement>();

	private readonly Stack<UIElement> AklLPJmyUYJ = new Stack<UIElement>();

	private readonly Dictionary<string, byte[]> StRLPDWRbMi = new Dictionary<string, byte[]>();

	private double EWlLPbVbiI5 = 120.0;

	private double mUqLPvNYmn8 = 1.0;

	private bool W1CLPBK4oJi;

	private Point cShLPGjQrB6;

	private double kD8LPhTf6PB;

	private double TscLPwvNWWH;

	private UIElement z6SLPQeqnI4;

	private Point ClRLP6qwGJJ;

	private bool sebLPr2Vlyh;

	private System.Windows.Media.Color elNLPX6GrVW = System.Windows.Media.Color.FromRgb(byte.MaxValue, 102, 52);

	private double xJWLP0squrl = 3.0;

	private double LucLP2yHE8I = 1.0;

	private string HR4LPfUWKm0 = "Straight";

	private readonly UIApplication uWTLPI84KXd;

	private readonly Document jYiLPyHx3Br;

	private readonly ReviewSheetHandler gOPLPSH6IEg;

	private readonly ExternalEvent toMLPWwEDwv;

	private string pFyLP8oB2AC = string.Empty;

	private bool BmlLPuJ2oZ1;

	internal static object ier3SKwysV8kt9hYWERZ;

	public ObservableCollection<CoordinationNote> Notes
	{
		[CompilerGenerated]
		get
		{
			return EfBLPLy3u4p;
		}
	}

	public ObservableCollection<CoordinationNote> FilteredNotes
	{
		[CompilerGenerated]
		get
		{
			return JGHLPC2x5Ka;
		}
	}

	public ObservableCollection<ReviewSheetItem> ReviewSheets
	{
		[CompilerGenerated]
		get
		{
			return pE8LPio78FS;
		}
	}

	public CoordinationNote SelectedNote
	{
		get
		{
			return O1ELPemraxk;
		}
		set
		{
			if (O1ELPemraxk != value)
			{
				Y7yLZim8dHv();
				EtRLZ9TFTRJ();
				O1ELPemraxk = value;
				uGrLZtX9I7u("SelectedNote");
				MChL3KrJbsi();
			}
		}
	}

	public string SearchKeyword
	{
		get
		{
			return oYeLPlJZq1I;
		}
		set
		{
			if (!(oYeLPlJZq1I == value))
			{
				oYeLPlJZq1I = value;
				uGrLZtX9I7u("SearchKeyword");
				lv4L3q9B2Yv();
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public QuanlyGhiChuWindow(UIApplication uiapplication_1)
	{
		uWTLPI84KXd = uiapplication_1;
		jYiLPyHx3Br = uiapplication_1?.ActiveUIDocument?.Document;
		gOPLPSH6IEg = new ReviewSheetHandler();
		toMLPWwEDwv = ExternalEvent.Create(gOPLPSH6IEg);
		InitializeComponent();
		DataContext = this;
		foreach (CoordinationNote item in NoteStorage.Load())
		{
			Notes.Add(item);
		}
		lv4L3q9B2Yv();
		if (FilteredNotes.Count <= 0)
		{
			ylZLZWIHUlX(null, null);
		}
		else
		{
			SelectedNote = FilteredNotes[0];
		}
		vGbLZ4ZM6ZS();
		lgJL3F3J4It();
		HtmlReportBrowser.Navigated += (object sender, NavigationEventArgs e) =>
		{
			XjZLZEnd696(HtmlReportBrowser, bool_6: true);
		};
		PreviewKeyDown += Window_PreviewKeyDown;
		Closed += (object? sender, EventArgs e) =>
		{
			toMLPWwEDwv?.Dispose();
		};
	}

	private void lv4L3q9B2Yv()
	{
		FilteredNotes.Clear();
		string q = (SearchKeyword ?? string.Empty).Trim().ToLowerInvariant();
		string fbbPDC60nuL = vHRLPMGryNH;
		foreach (CoordinationNote item in Notes.Where((CoordinationNote n) => (fbbPDC60nuL == "ALL" || string.Equals(n.Status, fbbPDC60nuL, StringComparison.OrdinalIgnoreCase)) && (string.IsNullOrWhiteSpace(q) || (n.Title + " " + n.Description + " " + n.Owner + " " + n.ReviewSheetNumber + " " + n.ReviewSheetName + " " + n.ProjectName + " " + n.ReportName).ToLowerInvariant().Contains(q))))
		{
			FilteredNotes.Add(item);
		}
		if (SelectedNote != null && !FilteredNotes.Contains(SelectedNote))
		{
			SelectedNote = FilteredNotes.FirstOrDefault();
		}
	}

	private void cZ4L3gdobx7(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)StatusFilterCombo)?.SelectedItem is ComboBoxItem { Tag: string tag })
		{
			vHRLPMGryNH = tag;
			lv4L3q9B2Yv();
		}
	}

	private void eswL3a19FmU(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)NotesListBox).SelectedItem is CoordinationNote selectedNote)
		{
			SelectedNote = selectedNote;
		}
	}

	private void MChL3KrJbsi()
	{
		pHVLZP3P71W();
		((System.Windows.Controls.Panel)AnnotationCanvas).Children.Clear();
		bUrLPRfgOdV.Clear();
		AklLPJmyUYJ.Clear();
		iS7LPx4dk3L = 1;
		if (SelectedNote != null)
		{
			byte[] array = null;
			if (StRLPDWRbMi.TryGetValue(SelectedNote.Id, out var value))
			{
				array = value;
			}
			else if (!string.IsNullOrWhiteSpace(SelectedNote.ImageFile) && File.Exists(SelectedNote.ImageFile))
			{
				try
				{
					array = File.ReadAllBytes(SelectedNote.ImageFile);
				}
				catch
				{
				}
			}
			if (array == null || array.Length == 0)
			{
				PreviewImage.Source = null;
				((UIElement)EmptyState).Visibility = System.Windows.Visibility.Visible;
			}
			else
			{
				LA0L3EsAPT3(array);
				kgdL3oGfCl1(SelectedNote.VectorDataJson);
			}
		}
		else
		{
			PreviewImage.Source = null;
			((UIElement)EmptyState).Visibility = System.Windows.Visibility.Visible;
		}
	}

	private void LA0L3EsAPT3(byte[] byte_0)
	{
		try
		{
			using (MemoryStream streamSource = new MemoryStream(byte_0))
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.StreamSource = streamSource;
				bitmapImage.EndInit();
				PreviewImage.Source = bitmapImage;
				((FrameworkElement)ImageAnnotationSurface).Width = Math.Max(1, bitmapImage.PixelWidth);
				((FrameworkElement)ImageAnnotationSurface).Height = Math.Max(1, bitmapImage.PixelHeight);
				((FrameworkElement)WorkspaceCanvas).Width = (double)bitmapImage.PixelWidth + EWlLPbVbiI5 * 2.0;
				((FrameworkElement)WorkspaceCanvas).Height = (double)bitmapImage.PixelHeight + EWlLPbVbiI5 * 2.0;
				((FrameworkElement)AnnotationCanvas).Width = ((FrameworkElement)WorkspaceCanvas).Width;
				((FrameworkElement)AnnotationCanvas).Height = ((FrameworkElement)WorkspaceCanvas).Height;
				Canvas.SetLeft((UIElement)ImageAnnotationSurface, EWlLPbVbiI5);
				Canvas.SetTop((UIElement)ImageAnnotationSurface, EWlLPbVbiI5);
			}
			((UIElement)EmptyState).Visibility = System.Windows.Visibility.Collapsed;
			QAlLZDyhDlk(1.0);
		}
		catch (Exception ex)
		{
			StatusText.Text = "Loi khi tai anh: " + ex.Message;
		}
	}

	private string ClcL3403byn()
	{
		List<NoteMarkupShape> list = new List<NoteMarkupShape>();
		foreach (UIElement child in ((System.Windows.Controls.Panel)AnnotationCanvas).Children)
		{
			if (child is FrameworkElement { Tag: NoteMarkupShape tag } frameworkElement)
			{
				if (!(child is System.Windows.Shapes.Line) && !(child is Polyline))
				{
					tag.Left = Canvas.GetLeft(frameworkElement);
					tag.Top = Canvas.GetTop(frameworkElement);
				}
				list.Add(tag);
			}
		}
		return JsonSerializerHelper.McUnYeWLV6q(list);
	}

	private void kgdL3oGfCl1(string string_5)
	{
		if (string.IsNullOrWhiteSpace(string_5) || string_5 == "[]")
		{
			return;
		}
		try
		{
			List<NoteMarkupShape> list = JsonSerializerHelper.cGBnYC0I6N9<List<NoteMarkupShape>>(string_5);
			if (list == null)
			{
				return;
			}
			foreach (NoteMarkupShape item in list)
			{
				UIElement uIElement = y2pL3kWXBBP(item);
				if (uIElement != null)
				{
					((System.Windows.Controls.Panel)AnnotationCanvas).Children.Add(uIElement);
					if (item.Tool == "Bubble" && item.BubbleNumber >= iS7LPx4dk3L)
					{
						iS7LPx4dk3L = item.BubbleNumber + 1;
					}
				}
			}
		}
		catch
		{
		}
	}

	private UIElement y2pL3kWXBBP(NoteMarkupShape noteMarkupShape_0)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush solidColorBrush = new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(noteMarkupShape_0.StrokeColor ?? "#FFFF6634"));
		SolidColorBrush solidColorBrush2 = ((!string.IsNullOrWhiteSpace(noteMarkupShape_0.FillColor)) ? new SolidColorBrush((System.Windows.Media.Color)ColorConverter.ConvertFromString(noteMarkupShape_0.FillColor)) : null);
		string tool = noteMarkupShape_0.Tool;
		if (tool != null)
		{
			switch (tool.Length)
			{
			case 5:
			{
				char c = tool[0];
				if (c == 'A')
				{
					if (tool == "Arrow" && noteMarkupShape_0.Points.Count >= 2)
					{
						Canvas canvas = pgJLZsFuG0b(new Point(noteMarkupShape_0.Points[0][0], noteMarkupShape_0.Points[0][1]), solidColorBrush, noteMarkupShape_0.StrokeThickness, noteMarkupShape_0.Opacity);
						UE8LZHHphJJ(canvas, new Point(noteMarkupShape_0.Points[0][0], noteMarkupShape_0.Points[0][1]), new Point(noteMarkupShape_0.Points[1][0], noteMarkupShape_0.Points[1][1]));
						canvas.Tag = noteMarkupShape_0;
						return canvas;
					}
				}
				else if (c == 'S' && tool == "Stamp")
				{
					Border border2 = fUeLZL31KTZ(noteMarkupShape_0.StampType, solidColorBrush);
					border2.Tag = noteMarkupShape_0;
					Canvas.SetLeft(border2, noteMarkupShape_0.Left);
					Canvas.SetTop(border2, noteMarkupShape_0.Top);
					return border2;
				}
				break;
			}
			case 4:
			{
				char c = tool[0];
				if (c == 'B')
				{
					if (tool == "Blur")
					{
						System.Windows.Shapes.Rectangle rectangle = new System.Windows.Shapes.Rectangle
						{
							Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(235, 15, 18, 25)),
							Stroke = solidColorBrush,
							StrokeThickness = 1.0,
							Width = noteMarkupShape_0.Width,
							Height = noteMarkupShape_0.Height,
							Tag = noteMarkupShape_0
						};
						Canvas.SetLeft(rectangle, noteMarkupShape_0.Left);
						Canvas.SetTop(rectangle, noteMarkupShape_0.Top);
						return rectangle;
					}
				}
				else if (c == 'L')
				{
					if (tool == "Line" && noteMarkupShape_0.Points.Count >= 2)
					{
						return new System.Windows.Shapes.Line
						{
							Stroke = solidColorBrush,
							StrokeThickness = noteMarkupShape_0.StrokeThickness,
							Opacity = noteMarkupShape_0.Opacity,
							X1 = noteMarkupShape_0.Points[0][0],
							Y1 = noteMarkupShape_0.Points[0][1],
							X2 = noteMarkupShape_0.Points[1][0],
							Y2 = noteMarkupShape_0.Points[1][1],
							Tag = noteMarkupShape_0
						};
					}
				}
				else if (c == 'T' && tool == "Text")
				{
					TextBlock textBlock = new TextBlock
					{
						Text = noteMarkupShape_0.Text,
						Foreground = solidColorBrush,
						Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 20, 24, 32)),
						Padding = new Thickness(6.0),
						FontSize = noteMarkupShape_0.FontSize,
						MaxWidth = 350.0,
						TextWrapping = TextWrapping.Wrap,
						Tag = noteMarkupShape_0
					};
					Canvas.SetLeft(textBlock, noteMarkupShape_0.Left);
					Canvas.SetTop(textBlock, noteMarkupShape_0.Top);
					return textBlock;
				}
				break;
			}
			case 7:
			{
				char c = tool[0];
				if (c == 'C')
				{
					if (tool == "Callout")
					{
						TextBlock textBlock2 = new TextBlock
						{
							Text = noteMarkupShape_0.Text,
							Foreground = solidColorBrush,
							Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(230, 20, 24, 32)),
							Padding = new Thickness(6.0),
							FontSize = noteMarkupShape_0.FontSize,
							MaxWidth = 350.0,
							TextWrapping = TextWrapping.Wrap,
							Tag = noteMarkupShape_0
						};
						Canvas.SetLeft(textBlock2, noteMarkupShape_0.Left);
						Canvas.SetTop(textBlock2, noteMarkupShape_0.Top);
						return textBlock2;
					}
				}
				else if (c == 'E' && tool == "Ellipse")
				{
					System.Windows.Shapes.Ellipse ellipse = new System.Windows.Shapes.Ellipse
					{
						Stroke = solidColorBrush,
						StrokeThickness = noteMarkupShape_0.StrokeThickness,
						Opacity = noteMarkupShape_0.Opacity,
						Fill = (solidColorBrush2 ?? new SolidColorBrush(System.Windows.Media.Color.FromArgb(25, solidColorBrush.Color.R, solidColorBrush.Color.G, solidColorBrush.Color.B))),
						Width = noteMarkupShape_0.Width,
						Height = noteMarkupShape_0.Height,
						Tag = noteMarkupShape_0
					};
					Canvas.SetLeft(ellipse, noteMarkupShape_0.Left);
					Canvas.SetTop(ellipse, noteMarkupShape_0.Top);
					return ellipse;
				}
				break;
			}
			case 9:
				if (tool == "Rectangle")
				{
					System.Windows.Shapes.Rectangle rectangle2 = new System.Windows.Shapes.Rectangle
					{
						Stroke = solidColorBrush,
						StrokeThickness = noteMarkupShape_0.StrokeThickness,
						Opacity = noteMarkupShape_0.Opacity,
						Fill = (solidColorBrush2 ?? new SolidColorBrush(System.Windows.Media.Color.FromArgb(25, solidColorBrush.Color.R, solidColorBrush.Color.G, solidColorBrush.Color.B))),
						Width = noteMarkupShape_0.Width,
						Height = noteMarkupShape_0.Height,
						Tag = noteMarkupShape_0
					};
					Canvas.SetLeft(rectangle2, noteMarkupShape_0.Left);
					Canvas.SetTop(rectangle2, noteMarkupShape_0.Top);
					return rectangle2;
				}
				break;
			case 3:
			{
				if (!(tool == "Pen"))
				{
					break;
				}
				Polyline polyline = new Polyline
				{
					Stroke = solidColorBrush,
					StrokeThickness = noteMarkupShape_0.StrokeThickness,
					Opacity = noteMarkupShape_0.Opacity,
					StrokeLineJoin = PenLineJoin.Round,
					Tag = noteMarkupShape_0
				};
				{
					foreach (double[] point in noteMarkupShape_0.Points)
					{
						polyline.Points.Add(new Point(point[0], point[1]));
					}
					return polyline;
				}
			}
			case 6:
				if (tool == "Bubble")
				{
					Border border = fGqLZUEmST5(noteMarkupShape_0.BubbleNumber, solidColorBrush);
					border.Tag = noteMarkupShape_0;
					Canvas.SetLeft(border, noteMarkupShape_0.Left);
					Canvas.SetTop(border, noteMarkupShape_0.Top);
					return border;
				}
				break;
			}
		}
		return null;
	}

	private void CmUL3ATQ4Ky(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.Button { Tag: string tag })
		{
			Y7yLZim8dHv();
			EtRLZ9TFTRJ();
			GXhLP9TJnQr = tag;
			lgJL3F3J4It();
			StatusText.Text = "Cong cu: " + P9pL3Y60SXK(tag) + ".";
		}
	}

	private void lgJL3F3J4It()
	{
		System.Windows.Controls.Button[] array = new System.Windows.Controls.Button[13]
		{
			(System.Windows.Controls.Button)BtnToolSelect,
			(System.Windows.Controls.Button)BtnToolPan,
			(System.Windows.Controls.Button)BtnToolPen,
			(System.Windows.Controls.Button)BtnToolLine,
			(System.Windows.Controls.Button)BtnToolArrow,
			(System.Windows.Controls.Button)BtnToolRect,
			(System.Windows.Controls.Button)BtnToolEllipse,
			(System.Windows.Controls.Button)BtnToolText,
			(System.Windows.Controls.Button)BtnToolCallout,
			(System.Windows.Controls.Button)BtnToolBubble,
			(System.Windows.Controls.Button)BtnToolStamp,
			(System.Windows.Controls.Button)BtnToolBlur,
			(System.Windows.Controls.Button)BtnToolEraser
		};
		Brush brush = (Brush)(TryFindResource("ModeActiveBrush") ?? TryFindResource("HoverBgBrush") ?? TryFindResource("PanelBgBrush") ?? new SolidColorBrush(System.Windows.Media.Color.FromRgb(32, 45, 58)));
		Brush brush2 = (Brush)(TryFindResource("AccentBrush") ?? TryFindResource("PrimaryBrush") ?? Brushes.DodgerBlue);
		Brush brush3 = (Brush)(TryFindResource("BorderBrush") ?? Brushes.Transparent);
		System.Windows.Controls.Button[] array2 = array;
		foreach (System.Windows.Controls.Button button in array2)
		{
			if (button != null)
			{
				bool flag = (string)button.Tag == GXhLP9TJnQr;
				button.BorderBrush = (flag ? brush2 : brush3);
				button.Background = (flag ? brush : Brushes.Transparent);
			}
		}
	}

	private string P9pL3Y60SXK(string string_5)
	{
		return string_5 switch
		{
			"Pen" => "But ve tu do (P)", 
			"Arrow" => "Mui ten (A)", 
			"Ellipse" => "Hinh tron / Elip (E)", 
			"Stamp" => "Tem trang thai", 
			"Eraser" => "Tay xoa doi tuong", 
			"Text" => "Van ban ghi chu (T)", 
			"Select" => "Chon / Di chuyen doi tuong (V)", 
			"Bubble" => "Con dau so thu tu (1, 2, 3...)", 
			"Blur" => "Che mo (B)", 
			"Callout" => "Leader chi dan (C)", 
			"Pan" => "Pan khung nhin (H / Chuot giua)", 
			"Rectangle" => "Khung chu nhat (R)", 
			"Line" => "Duong thang (L)", 
			_ => string_5, 
		};
	}

	private void VOiL3dgkXkB(object sender, MouseButtonEventArgs e)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		if (e.OriginalSource is System.Windows.Controls.TextBox)
		{
			return;
		}
		if (!(GXhLP9TJnQr == "Select"))
		{
			if (GXhLP9TJnQr == "Eraser")
			{
				lxkLZT8Mt8o(sender, e);
			}
			else if (GXhLP9TJnQr == "Callout")
			{
				gVoLZexZujn(sender, e);
			}
			else
			{
				if (PreviewImage.Source == null)
				{
					return;
				}
				WVfLPjWJHjy = e.GetPosition((IInputElement)AnnotationCanvas);
				RQuLPmq5sdn = true;
				if (!(GXhLP9TJnQr == "Text"))
				{
					if (!(GXhLP9TJnQr == "Bubble"))
					{
						if (GXhLP9TJnQr == "Stamp")
						{
							string text = ((((Selector)StampTypeCombo)?.SelectedItem as ComboBoxItem)?.Tag as string) ?? "CAN_SUA";
							Border border = fUeLZL31KTZ(text, new SolidColorBrush(elNLPX6GrVW));
							Canvas.SetLeft(border, WVfLPjWJHjy.X - 45.0);
							Canvas.SetTop(border, WVfLPjWJHjy.Y - 14.0);
							NoteMarkupShape tag = new NoteMarkupShape
							{
								Tool = "Stamp",
								StampType = text,
								Left = WVfLPjWJHjy.X - 45.0,
								Top = WVfLPjWJHjy.Y - 14.0,
								StrokeColor = "#" + elNLPX6GrVW.ToString().Substring(1)
							};
							border.Tag = tag;
							((System.Windows.Controls.Panel)AnnotationCanvas).Children.Add(border);
							bUrLPRfgOdV.Push(border);
							AklLPJmyUYJ.Clear();
							RQuLPmq5sdn = false;
							e.Handled = true;
						}
						else
						{
							ysOLPN0Uj8c = aO6L3zH90vJ(GXhLP9TJnQr, WVfLPjWJHjy);
							if (ysOLPN0Uj8c != null)
							{
								((System.Windows.Controls.Panel)AnnotationCanvas).Children.Add(ysOLPN0Uj8c);
							}
							e.Handled = true;
						}
					}
					else
					{
						int num = iS7LPx4dk3L++;
						Border border2 = fGqLZUEmST5(num, new SolidColorBrush(elNLPX6GrVW));
						Canvas.SetLeft(border2, WVfLPjWJHjy.X - 14.0);
						Canvas.SetTop(border2, WVfLPjWJHjy.Y - 14.0);
						NoteMarkupShape tag2 = new NoteMarkupShape
						{
							Tool = "Bubble",
							BubbleNumber = num,
							Left = WVfLPjWJHjy.X - 14.0,
							Top = WVfLPjWJHjy.Y - 14.0,
							StrokeColor = "#" + elNLPX6GrVW.ToString().Substring(1)
						};
						border2.Tag = tag2;
						((System.Windows.Controls.Panel)AnnotationCanvas).Children.Add(border2);
						bUrLPRfgOdV.Push(border2);
						AklLPJmyUYJ.Clear();
						RQuLPmq5sdn = false;
						e.Handled = true;
					}
				}
				else
				{
					FqBLPcKXwgM = new System.Windows.Controls.TextBox
					{
						Width = 200.0,
						MinHeight = 32.0,
						Text = "Nhập nội dung...",
						AcceptsReturn = true,
						TextWrapping = TextWrapping.Wrap,
						Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(235, 20, 24, 32)),
						Foreground = new SolidColorBrush(elNLPX6GrVW),
						BorderBrush = new SolidColorBrush(elNLPX6GrVW),
						Padding = new Thickness(6.0),
						FontSize = 13.0,
						Opacity = LucLP2yHE8I
					};
					Canvas.SetLeft(FqBLPcKXwgM, WVfLPjWJHjy.X);
					Canvas.SetTop(FqBLPcKXwgM, WVfLPjWJHjy.Y);
					FqBLPcKXwgM.KeyDown += QeILZCLC2Fb;
					FqBLPcKXwgM.LostFocus += (object obj, RoutedEventArgs e2) =>
					{
						Y7yLZim8dHv();
					};
					((System.Windows.Controls.Panel)AnnotationCanvas).Children.Add(FqBLPcKXwgM);
					FqBLPcKXwgM.SelectAll();
					FqBLPcKXwgM.Focus();
					RQuLPmq5sdn = false;
					e.Handled = true;
				}
			}
		}
		else
		{
			UvPLZjP659J(sender, e);
		}
	}

	private void AM1L3p7hs8r(object sender, System.Windows.Input.MouseEventArgs e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (!(GXhLP9TJnQr == "Select"))
		{
			if (GXhLP9TJnQr == "Callout")
			{
				nm8LZlYTcKs(sender, e);
			}
			else if (RQuLPmq5sdn && ysOLPN0Uj8c != null)
			{
				Point position = e.GetPosition((IInputElement)AnnotationCanvas);
				LcSLZVWn0dE(ysOLPN0Uj8c, WVfLPjWJHjy, position);
				e.Handled = true;
			}
		}
		else
		{
			SGBLZNGKkWZ(sender, e);
		}
	}

	private void KTyL3tOM2A7(object sender, MouseButtonEventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (GXhLP9TJnQr == "Select")
		{
			YUQLZc74BAc(sender, e);
		}
		else if (!(GXhLP9TJnQr == "Callout"))
		{
			if (RQuLPmq5sdn && ysOLPN0Uj8c != null)
			{
				Point position = e.GetPosition((IInputElement)AnnotationCanvas);
				LcSLZVWn0dE(ysOLPN0Uj8c, WVfLPjWJHjy, position);
				mjfLZnH0ALA(ysOLPN0Uj8c, GXhLP9TJnQr, WVfLPjWJHjy, position);
				RQuLPmq5sdn = false;
				bUrLPRfgOdV.Push(ysOLPN0Uj8c);
				AklLPJmyUYJ.Clear();
				ysOLPN0Uj8c = null;
				e.Handled = true;
			}
		}
		else
		{
			pNOLZMity5w(sender, e);
		}
	}

	private UIElement aO6L3zH90vJ(string string_5, Point point_4)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush solidColorBrush = new SolidColorBrush(elNLPX6GrVW);
		return string_5 switch
		{
			"Pen" => (UIElement)new Polyline
			{
				Stroke = solidColorBrush,
				StrokeThickness = xJWLP0squrl,
				Opacity = LucLP2yHE8I,
				StrokeLineJoin = PenLineJoin.Round,
				Points = new PointCollection { point_4 }
			}, 
			"Line" => new System.Windows.Shapes.Line
			{
				Stroke = solidColorBrush,
				StrokeThickness = xJWLP0squrl,
				Opacity = LucLP2yHE8I,
				X1 = point_4.X,
				Y1 = point_4.Y,
				X2 = point_4.X,
				Y2 = point_4.Y
			}, 
			"Arrow" => pgJLZsFuG0b(point_4, solidColorBrush, xJWLP0squrl, LucLP2yHE8I), 
			"Rectangle" => new System.Windows.Shapes.Rectangle
			{
				Stroke = solidColorBrush,
				StrokeThickness = xJWLP0squrl,
				Opacity = LucLP2yHE8I,
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(25, elNLPX6GrVW.R, elNLPX6GrVW.G, elNLPX6GrVW.B))
			}, 
			"Ellipse" => new System.Windows.Shapes.Ellipse
			{
				Stroke = solidColorBrush,
				StrokeThickness = xJWLP0squrl,
				Opacity = LucLP2yHE8I,
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(25, elNLPX6GrVW.R, elNLPX6GrVW.G, elNLPX6GrVW.B))
			}, 
			"Blur" => new System.Windows.Shapes.Rectangle
			{
				Fill = new SolidColorBrush(System.Windows.Media.Color.FromArgb(235, 15, 18, 25)),
				Stroke = solidColorBrush,
				StrokeThickness = 1.0,
				Opacity = LucLP2yHE8I
			}, 
			_ => null, 
		};
	}

	private void LcSLZVWn0dE(UIElement uielement_3, Point point_4, Point point_5)
	{
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		double length = Math.Min(point_4.X, point_5.X);
		double length2 = Math.Min(point_4.Y, point_5.Y);
		double width = Math.Abs(point_5.X - point_4.X);
		double height = Math.Abs(point_5.Y - point_4.Y);
		if (!(uielement_3 is Polyline polyline))
		{
			if (uielement_3 is System.Windows.Shapes.Line line)
			{
				line.X2 = point_5.X;
				line.Y2 = point_5.Y;
			}
			else if (!(uielement_3 is System.Windows.Shapes.Rectangle rectangle))
			{
				if (uielement_3 is System.Windows.Shapes.Ellipse ellipse)
				{
					Canvas.SetLeft(ellipse, length);
					Canvas.SetTop(ellipse, length2);
					ellipse.Width = width;
					ellipse.Height = height;
				}
				else if (uielement_3 is Canvas canvas && canvas.Children.Count >= 2)
				{
					UE8LZHHphJJ(canvas, point_4, point_5);
				}
			}
			else
			{
				Canvas.SetLeft(rectangle, length);
				Canvas.SetTop(rectangle, length2);
				rectangle.Width = width;
				rectangle.Height = height;
			}
		}
		else
		{
			polyline.Points.Add(point_5);
		}
	}

	private void mjfLZnH0ALA(UIElement uielement_3, string string_5, Point point_4, Point point_5)
	{
		string strokeColor = "#" + elNLPX6GrVW.ToString().Substring(1);
		NoteMarkupShape noteMarkupShape2 = new NoteMarkupShape
		{
			Tool = string_5,
			StrokeColor = strokeColor,
			StrokeThickness = xJWLP0squrl,
			Opacity = LucLP2yHE8I,
			Left = Math.Min(point_4.X, point_5.X),
			Top = Math.Min(point_4.Y, point_5.Y),
			Width = Math.Abs(point_5.X - point_4.X),
			Height = Math.Abs(point_5.Y - point_4.Y)
		};
		if (!(uielement_3 is Polyline polyline))
		{
			if (uielement_3 is System.Windows.Shapes.Line || uielement_3 is Canvas)
			{
				noteMarkupShape2.Points = new List<double[]>
				{
					new double[2] { point_4.X, point_4.Y },
					new double[2] { point_5.X, point_5.Y }
				};
			}
		}
		else
		{
			noteMarkupShape2.Points = polyline.Points.Select((Point p) => new double[2] { p.X, p.Y }).ToList();
		}
		if (uielement_3 is FrameworkElement frameworkElement)
		{
			frameworkElement.Tag = noteMarkupShape2;
		}
	}

	private Canvas pgJLZsFuG0b(Point point_4, Brush brush_0, double double_6, double double_7)
	{
		return new Canvas
		{
			Opacity = double_7,
			Children = 
			{
				(UIElement)new System.Windows.Shapes.Line
				{
					Stroke = brush_0,
					StrokeThickness = double_6,
					X1 = point_4.X,
					Y1 = point_4.Y,
					X2 = point_4.X,
					Y2 = point_4.Y
				},
				(UIElement)new Polygon
				{
					Fill = brush_0,
					Points = new PointCollection()
				}
			}
		};
	}

	private void UE8LZHHphJJ(Canvas canvas_0, Point point_4, Point point_5)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		if (canvas_0.Children.Count >= 2)
		{
			System.Windows.Shapes.Line line = (System.Windows.Shapes.Line)canvas_0.Children[0];
			line.X1 = point_4.X;
			line.Y1 = point_4.Y;
			line.X2 = point_5.X;
			line.Y2 = point_5.Y;
			Polygon polygon = (Polygon)canvas_0.Children[1];
			double num = Math.Atan2(point_5.Y - point_4.Y, point_5.X - point_4.X);
			polygon.Points = new PointCollection
			{
				point_5,
				new Point(point_5.X - 14.0 * Math.Cos(num - Math.PI / 6.0), point_5.Y - 14.0 * Math.Sin(num - Math.PI / 6.0)),
				new Point(point_5.X - 14.0 * Math.Cos(num + Math.PI / 6.0), point_5.Y - 14.0 * Math.Sin(num + Math.PI / 6.0))
			};
		}
	}

	private Border fGqLZUEmST5(int int_1, Brush brush_0)
	{
		Border border = new Border
		{
			Width = 28.0,
			Height = 28.0,
			CornerRadius = new CornerRadius(14.0),
			Background = brush_0,
			BorderBrush = Brushes.White,
			BorderThickness = new Thickness(1.5),
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		TextBlock child = new TextBlock
		{
			Text = int_1.ToString(),
			FontWeight = FontWeights.Bold,
			FontSize = 13.0,
			Foreground = Brushes.White,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		border.Child = child;
		return border;
	}

	private Border fUeLZL31KTZ(string string_5, Brush brush_0)
	{
		string text;
		System.Windows.Media.Color color;
		switch (string_5)
		{
		case "DA_DUYET":
			text = "ĐÃ DUYỆT";
			color = System.Windows.Media.Color.FromArgb(220, 46, 125, 50);
			break;
		default:
			text = "CẦN SỬA";
			color = System.Windows.Media.Color.FromArgb(220, 233, 30, 99);
			break;
		case "LAM_RO":
			text = "LÀM RÕ";
			color = System.Windows.Media.Color.FromArgb(220, 142, 36, 170);
			break;
		case "XUNG_DOT":
			text = "XUNG ĐỘT";
			color = System.Windows.Media.Color.FromArgb(220, 229, 57, 53);
			break;
		case "KIEM_TRA":
			text = "KIỂM TRA";
			color = System.Windows.Media.Color.FromArgb(220, 251, 140, 0);
			break;
		}
		Border border = new Border
		{
			CornerRadius = new CornerRadius(4.0),
			Background = new SolidColorBrush(color),
			BorderBrush = Brushes.White,
			BorderThickness = new Thickness(1.5),
			Padding = new Thickness(10.0, 4.0, 10.0, 4.0)
		};
		TextBlock child = new TextBlock
		{
			Text = text,
			FontWeight = FontWeights.Bold,
			FontSize = 12.0,
			Foreground = Brushes.White,
			HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
			VerticalAlignment = VerticalAlignment.Center
		};
		border.Child = child;
		return border;
	}

	private void QeILZCLC2Fb(object sender, System.Windows.Input.KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6 && (int)Keyboard.Modifiers == 2)
		{
			Y7yLZim8dHv();
			e.Handled = true;
		}
	}

	private void Y7yLZim8dHv()
	{
		if (FqBLPcKXwgM != null)
		{
			string text = FqBLPcKXwgM.Text.Trim();
			double left = Canvas.GetLeft(FqBLPcKXwgM);
			double top = Canvas.GetTop(FqBLPcKXwgM);
			((System.Windows.Controls.Panel)AnnotationCanvas).Children.Remove(FqBLPcKXwgM);
			FqBLPcKXwgM = null;
			if (!string.IsNullOrWhiteSpace(text) && !(text == "Nhập nội dung..."))
			{
				string strokeColor = "#" + elNLPX6GrVW.ToString().Substring(1);
				NoteMarkupShape tag = new NoteMarkupShape
				{
					Tool = "Text",
					Text = text,
					Left = left,
					Top = top,
					FontSize = 13.0,
					StrokeColor = strokeColor
				};
				TextBlock textBlock = new TextBlock
				{
					Text = text,
					Foreground = new SolidColorBrush(elNLPX6GrVW),
					Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(220, 20, 24, 32)),
					Padding = new Thickness(6.0),
					FontSize = 13.0,
					MaxWidth = 350.0,
					TextWrapping = TextWrapping.Wrap,
					Tag = tag
				};
				Canvas.SetLeft(textBlock, left);
				Canvas.SetTop(textBlock, top);
				((System.Windows.Controls.Panel)AnnotationCanvas).Children.Add(textBlock);
				bUrLPRfgOdV.Push(textBlock);
				AklLPJmyUYJ.Clear();
			}
		}
	}

	private void gVoLZexZujn(object sender, MouseButtonEventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		if (!(GXhLP9TJnQr != "Callout") && PreviewImage.Source != null && !(e.OriginalSource is System.Windows.Controls.TextBox))
		{
			rd0LPZ02W1I = e.GetPosition((IInputElement)AnnotationCanvas);
			O0tLPPfPAmZ = true;
			DmgLP3W79oM = DVcLZxRQ0tr(rd0LPZ02W1I);
			((System.Windows.Controls.Panel)AnnotationCanvas).Children.Add(DmgLP3W79oM);
			((UIElement)AnnotationCanvas).CaptureMouse();
			e.Handled = true;
		}
	}

	private void nm8LZlYTcKs(object sender, System.Windows.Input.MouseEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (O0tLPPfPAmZ && DmgLP3W79oM != null)
		{
			Point position = e.GetPosition((IInputElement)AnnotationCanvas);
			TrZLZmmGTo9(DmgLP3W79oM, rd0LPZ02W1I, position);
			e.Handled = true;
		}
	}

	private void pNOLZMity5w(object sender, MouseButtonEventArgs e)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (!O0tLPPfPAmZ || DmgLP3W79oM == null)
		{
			return;
		}
		((UIElement)AnnotationCanvas).ReleaseMouseCapture();
		Point position = e.GetPosition((IInputElement)AnnotationCanvas);
		TrZLZmmGTo9(DmgLP3W79oM, rd0LPZ02W1I, position);
		O0tLPPfPAmZ = false;
		GpyLPTaZ9RG = new System.Windows.Controls.TextBox
		{
			Width = 200.0,
			MinHeight = 32.0,
			Text = "Nhập chú thích...",
			AcceptsReturn = true,
			TextWrapping = TextWrapping.Wrap,
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(235, 20, 24, 32)),
			Foreground = new SolidColorBrush(elNLPX6GrVW),
			BorderBrush = new SolidColorBrush(elNLPX6GrVW),
			Padding = new Thickness(6.0),
			FontSize = 13.0,
			Opacity = LucLP2yHE8I
		};
		Canvas.SetLeft(GpyLPTaZ9RG, position.X);
		Canvas.SetTop(GpyLPTaZ9RG, position.Y);
		GpyLPTaZ9RG.Tag = DmgLP3W79oM;
		GpyLPTaZ9RG.KeyDown += (object obj, System.Windows.Input.KeyEventArgs e2) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Invalid comparison between Unknown and I4
			if ((int)e2.Key == 6 && (int)Keyboard.Modifiers == 2)
			{
				EtRLZ9TFTRJ();
				e2.Handled = true;
			}
		};
		GpyLPTaZ9RG.LostFocus += (object obj, RoutedEventArgs e2) =>
		{
			EtRLZ9TFTRJ();
		};
		((System.Windows.Controls.Panel)AnnotationCanvas).Children.Add(GpyLPTaZ9RG);
		GpyLPTaZ9RG.SelectAll();
		GpyLPTaZ9RG.Focus();
		e.Handled = true;
	}

	private void EtRLZ9TFTRJ()
	{
		if (GpyLPTaZ9RG == null)
		{
			return;
		}
		string text = GpyLPTaZ9RG.Text.Trim();
		double left = Canvas.GetLeft(GpyLPTaZ9RG);
		double top = Canvas.GetTop(GpyLPTaZ9RG);
		UIElement uIElement = GpyLPTaZ9RG.Tag as UIElement;
		((System.Windows.Controls.Panel)AnnotationCanvas).Children.Remove(GpyLPTaZ9RG);
		GpyLPTaZ9RG = null;
		if (string.IsNullOrWhiteSpace(text) || text == "Nhập chú thích...")
		{
			if (uIElement != null)
			{
				((System.Windows.Controls.Panel)AnnotationCanvas).Children.Remove(uIElement);
			}
			return;
		}
		string strokeColor = "#" + elNLPX6GrVW.ToString().Substring(1);
		NoteMarkupShape tag = new NoteMarkupShape
		{
			Tool = "Callout",
			Text = text,
			Left = left,
			Top = top,
			FontSize = 13.0,
			LeaderType = HR4LPfUWKm0,
			StrokeColor = strokeColor
		};
		TextBlock textBlock = new TextBlock
		{
			Text = text,
			Foreground = new SolidColorBrush(elNLPX6GrVW),
			Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(230, 20, 24, 32)),
			Padding = new Thickness(6.0),
			FontSize = 13.0,
			MaxWidth = 350.0,
			TextWrapping = TextWrapping.Wrap,
			Tag = tag
		};
		Canvas.SetLeft(textBlock, left);
		Canvas.SetTop(textBlock, top);
		((System.Windows.Controls.Panel)AnnotationCanvas).Children.Add(textBlock);
		bUrLPRfgOdV.Push(textBlock);
		AklLPJmyUYJ.Clear();
		DmgLP3W79oM = null;
	}

	private UIElement DVcLZxRQ0tr(Point point_4)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		SolidColorBrush solidColorBrush = new SolidColorBrush(elNLPX6GrVW);
		if (HR4LPfUWKm0 == "Elbow")
		{
			return new Polyline
			{
				Stroke = solidColorBrush,
				StrokeThickness = xJWLP0squrl,
				Opacity = LucLP2yHE8I,
				StrokeLineJoin = PenLineJoin.Round,
				Points = new PointCollection { point_4, point_4, point_4 },
				IsHitTestVisible = false
			};
		}
		if (HR4LPfUWKm0 == "Arrow")
		{
			return pgJLZsFuG0b(point_4, solidColorBrush, xJWLP0squrl, LucLP2yHE8I);
		}
		return new System.Windows.Shapes.Line
		{
			Stroke = solidColorBrush,
			StrokeThickness = xJWLP0squrl,
			Opacity = LucLP2yHE8I,
			X1 = point_4.X,
			Y1 = point_4.Y,
			X2 = point_4.X,
			Y2 = point_4.Y,
			IsHitTestVisible = false
		};
	}

	private void TrZLZmmGTo9(UIElement uielement_3, Point point_4, Point point_5)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (!(uielement_3 is System.Windows.Shapes.Line line))
		{
			if (uielement_3 is Polyline polyline)
			{
				polyline.Points = new PointCollection
				{
					point_4,
					new Point(point_4.X, point_5.Y),
					point_5
				};
			}
			else if (uielement_3 is Canvas canvas_)
			{
				UE8LZHHphJJ(canvas_, point_4, point_5);
			}
		}
		else
		{
			line.X2 = point_5.X;
			line.Y2 = point_5.Y;
		}
	}

	private void UvPLZjP659J(object sender, MouseButtonEventArgs e)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (!(GXhLP9TJnQr != "Select") && !(e.OriginalSource is System.Windows.Controls.TextBox))
		{
			UIElement uIElement = Wc5LZ32TRpZ((Visual)AnnotationCanvas, e.GetPosition((IInputElement)AnnotationCanvas));
			if (uIElement == null)
			{
				pHVLZP3P71W();
				return;
			}
			z6SLPQeqnI4 = uIElement;
			ClRLP6qwGJJ = e.GetPosition((IInputElement)AnnotationCanvas);
			sebLPr2Vlyh = true;
			((UIElement)AnnotationCanvas).CaptureMouse();
			StatusText.Text = "Da chon doi tuong. Keo de di chuyen, Delete de xoa.";
			e.Handled = true;
		}
	}

	private void SGBLZNGKkWZ(object sender, System.Windows.Input.MouseEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (sebLPr2Vlyh && z6SLPQeqnI4 != null)
		{
			Point position = e.GetPosition((IInputElement)AnnotationCanvas);
			double double_ = position.X - ClRLP6qwGJJ.X;
			double double_2 = position.Y - ClRLP6qwGJJ.Y;
			lriLZZQGBYF(z6SLPQeqnI4, double_, double_2);
			ClRLP6qwGJJ = position;
			e.Handled = true;
		}
	}

	private void YUQLZc74BAc(object sender, MouseButtonEventArgs e)
	{
		if (sebLPr2Vlyh)
		{
			((UIElement)AnnotationCanvas).ReleaseMouseCapture();
			sebLPr2Vlyh = false;
			e.Handled = true;
		}
	}

	private void lxkLZT8Mt8o(object sender, MouseButtonEventArgs e)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (!(GXhLP9TJnQr != "Eraser"))
		{
			UIElement uIElement = Wc5LZ32TRpZ((Visual)AnnotationCanvas, e.GetPosition((IInputElement)AnnotationCanvas));
			if (uIElement != null)
			{
				((System.Windows.Controls.Panel)AnnotationCanvas).Children.Remove(uIElement);
				StatusText.Text = "Da xoa mot doi tuong chu thich.";
				e.Handled = true;
			}
		}
	}

	private static UIElement Wc5LZ32TRpZ(Visual visual_0, Point point_4)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		DependencyObject val = VisualTreeHelper.HitTest(visual_0, point_4)?.VisualHit;
		while (val != null && (object)val != visual_0)
		{
			DependencyObject parent = VisualTreeHelper.GetParent(val);
			if ((object)parent != visual_0)
			{
				val = parent;
				continue;
			}
			return val as UIElement;
		}
		return null;
	}

	private static void lriLZZQGBYF(UIElement uielement_3, double double_6, double double_7)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (uielement_3 is System.Windows.Shapes.Line line)
		{
			line.X1 += double_6;
			line.Y1 += double_7;
			line.X2 += double_6;
			line.Y2 += double_7;
		}
		else if (uielement_3 is Polyline polyline)
		{
			for (int i = 0; i < polyline.Points.Count; i++)
			{
				PointCollection points = polyline.Points;
				int index = i;
				Point val = polyline.Points[i];
				double num = val.X + double_6;
				val = polyline.Points[i];
				points[index] = new Point(num, val.Y + double_7);
			}
		}
		else
		{
			double left = Canvas.GetLeft(uielement_3);
			double top = Canvas.GetTop(uielement_3);
			Canvas.SetLeft(uielement_3, double.IsNaN(left) ? double_6 : (left + double_6));
			Canvas.SetTop(uielement_3, (!double.IsNaN(top)) ? (top + double_7) : double_7);
		}
	}

	private void pHVLZP3P71W()
	{
		z6SLPQeqnI4 = null;
		sebLPr2Vlyh = false;
	}

	private void IiVLZRFj1HY()
	{
		if (z6SLPQeqnI4 != null)
		{
			((System.Windows.Controls.Panel)AnnotationCanvas).Children.Remove(z6SLPQeqnI4);
			pHVLZP3P71W();
			StatusText.Text = "Da xoa doi tuong chu thich.";
		}
	}

	private void HVOLZJpBiNF(object sender, MouseWheelEventArgs e)
	{
		if (PreviewImage.Source != null)
		{
			double num = ((e.Delta <= 0) ? 0.8695652173913044 : 1.15);
			QAlLZDyhDlk(mUqLPvNYmn8 * num);
			e.Handled = true;
		}
	}

	private void QAlLZDyhDlk(double double_6)
	{
		mUqLPvNYmn8 = Math.Max(0.1, Math.Min(16.0, double_6));
		fGxLP5LM7qH.ScaleX = mUqLPvNYmn8;
		fGxLP5LM7qH.ScaleY = mUqLPvNYmn8;
		ZoomStatusText.Text = "Zoom: " + Math.Round(mUqLPvNYmn8 * 100.0) + "%";
	}

	private void iBrLZb0RIt0(object sender, MouseButtonEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (e.ChangedButton == MouseButton.Middle || (GXhLP9TJnQr == "Pan" && e.ChangedButton == MouseButton.Left))
		{
			W1CLPBK4oJi = true;
			cShLPGjQrB6 = e.GetPosition((IInputElement)PreviewHost);
			kD8LPhTf6PB = PreviewScroll.HorizontalOffset;
			TscLPwvNWWH = PreviewScroll.VerticalOffset;
			((UIElement)PreviewHost).CaptureMouse();
			e.Handled = true;
		}
	}

	private void m75LZvMa2XM(object sender, System.Windows.Input.MouseEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (W1CLPBK4oJi)
		{
			Point position = e.GetPosition((IInputElement)PreviewHost);
			PreviewScroll.ScrollToHorizontalOffset(kD8LPhTf6PB - (position.X - cShLPGjQrB6.X));
			PreviewScroll.ScrollToVerticalOffset(TscLPwvNWWH - (position.Y - cShLPGjQrB6.Y));
			e.Handled = true;
		}
	}

	private void yxILZB42IaS(object sender, MouseButtonEventArgs e)
	{
		if (W1CLPBK4oJi)
		{
			((UIElement)PreviewHost).ReleaseMouseCapture();
			W1CLPBK4oJi = false;
			e.Handled = true;
		}
	}

	private void LfQLZG8R877(object sender, RoutedEventArgs e)
	{
		if (sender is System.Windows.Controls.Button { Tag: string tag })
		{
			switch (tag)
			{
			case "ZoomFit":
				QAlLZDyhDlk(1.0);
				break;
			case "ZoomOut":
				QAlLZDyhDlk(mUqLPvNYmn8 / 1.25);
				break;
			case "ZoomIn":
				QAlLZDyhDlk(mUqLPvNYmn8 * 1.25);
				break;
			}
		}
	}

	private void DxCLZhBXjb1(object sender, RoutedEventArgs e)
	{
		if (((Selector)StrokeColorCombo)?.SelectedItem is ComboBoxItem { Tag: string tag })
		{
			elNLPX6GrVW = (System.Windows.Media.Color)ColorConverter.ConvertFromString(tag);
		}
		if (((Selector)StrokeWidthCombo)?.SelectedItem is ComboBoxItem comboBoxItem2 && double.TryParse(comboBoxItem2.Tag as string, out var result))
		{
			xJWLP0squrl = result;
		}
		if (z6SLPQeqnI4 != null)
		{
			MS4LZQaJwTr(z6SLPQeqnI4);
		}
	}

	private void OKnLZwQt1M4(object sender, SelectionChangedEventArgs e)
	{
		if (((Selector)LeaderTypeCombo)?.SelectedItem is ComboBoxItem { Tag: string tag })
		{
			HR4LPfUWKm0 = tag;
		}
	}

	private void MS4LZQaJwTr(UIElement uielement_3)
	{
		if (uielement_3 == null)
		{
			return;
		}
		SolidColorBrush solidColorBrush = new SolidColorBrush(elNLPX6GrVW);
		if (!(uielement_3 is Shape shape))
		{
			if (!(uielement_3 is TextBlock textBlock))
			{
				if (!(uielement_3 is Canvas canvas))
				{
					return;
				}
				{
					foreach (Shape item in canvas.Children.OfType<Shape>())
					{
						item.Stroke = solidColorBrush;
						item.StrokeThickness = xJWLP0squrl;
						if (item is Polygon polygon)
						{
							polygon.Fill = solidColorBrush;
						}
					}
					return;
				}
			}
			textBlock.Foreground = solidColorBrush;
		}
		else
		{
			shape.Stroke = solidColorBrush;
			shape.StrokeThickness = xJWLP0squrl;
		}
	}

	private void rLZLZ6RITLQ(object sender, RoutedEventArgs e)
	{
		Y7yLZim8dHv();
		if (bUrLPRfgOdV.Count != 0)
		{
			UIElement uIElement = bUrLPRfgOdV.Pop();
			((System.Windows.Controls.Panel)AnnotationCanvas).Children.Remove(uIElement);
			AklLPJmyUYJ.Push(uIElement);
			StatusText.Text = "Da hoan tac.";
		}
	}

	private void i6xLZrnWMUC(object sender, RoutedEventArgs e)
	{
		if (AklLPJmyUYJ.Count != 0)
		{
			UIElement uIElement = AklLPJmyUYJ.Pop();
			((System.Windows.Controls.Panel)AnnotationCanvas).Children.Add(uIElement);
			bUrLPRfgOdV.Push(uIElement);
			StatusText.Text = "Da lam lai.";
		}
	}

	private void yr7LZXGZUSX(object sender, RoutedEventArgs e)
	{
		Y7yLZim8dHv();
		((System.Windows.Controls.Panel)AnnotationCanvas).Children.Clear();
		bUrLPRfgOdV.Clear();
		AklLPJmyUYJ.Clear();
		iS7LPx4dk3L = 1;
		pHVLZP3P71W();
		StatusText.Text = "Da xoa toan bo net ve chu thich tren anh.";
	}

	private void c2dLZ0IwoC3(object sender, RoutedEventArgs e)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((DispatcherPriority)5, (Delegate)new Action(n1MLZ2fjxX7));
	}

	private void n1MLZ2fjxX7()
	{
		try
		{
			Hide();
			ScreenCaptureOverlay screenCaptureOverlay2 = new ScreenCaptureOverlay();
			screenCaptureOverlay2.ShowDialog();
			Show();
			Activate();
			if (!string.IsNullOrWhiteSpace(screenCaptureOverlay2.ErrorMessage))
			{
				StatusText.Text = "Khong the chup man hinh.";
				System.Windows.MessageBox.Show("Khong the chup man hinh:\n" + screenCaptureOverlay2.ErrorMessage, "Quan ly ghi chu", MessageBoxButton.OK, MessageBoxImage.Hand);
			}
			else if (screenCaptureOverlay2.Result != null)
			{
				CoordinationNote coordinationNote2 = sRRLZufo5VJ();
				Notes.Insert(0, coordinationNote2);
				lv4L3q9B2Yv();
				SelectedNote = coordinationNote2;
				StRLPDWRbMi[coordinationNote2.Id] = screenCaptureOverlay2.Result;
				LA0L3EsAPT3(screenCaptureOverlay2.Result);
				StatusText.Text = "Da chup man hinh moi. Ban co the ve chu thich va bam Luu.";
			}
		}
		catch (Exception ex)
		{
			Show();
			Activate();
			StatusText.Text = "Khong the chup man hinh: " + ex.Message;
		}
	}

	private void oagLZfiFgfb(object sender, RoutedEventArgs e)
	{
		try
		{
			if (System.Windows.Clipboard.ContainsImage())
			{
				BitmapSource image = System.Windows.Clipboard.GetImage();
				if (image != null)
				{
					PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
					pngBitmapEncoder.Frames.Add(BitmapFrame.Create(image));
					byte[] array;
					using (MemoryStream memoryStream = new MemoryStream())
					{
						pngBitmapEncoder.Save(memoryStream);
						array = memoryStream.ToArray();
					}
					CoordinationNote coordinationNote2 = sRRLZufo5VJ();
					coordinationNote2.Title = "Ghi chú dán lúc " + DateTime.Now.ToString("HH:mm");
					Notes.Insert(0, coordinationNote2);
					lv4L3q9B2Yv();
					SelectedNote = coordinationNote2;
					StRLPDWRbMi[coordinationNote2.Id] = array;
					LA0L3EsAPT3(array);
					StatusText.Text = "Da dan anh tu Clipboard thanh cong.";
				}
			}
			else
			{
				StatusText.Text = "Clipboard khong chua hinh anh.";
			}
		}
		catch (Exception ex)
		{
			StatusText.Text = "Khong the doc Clipboard: " + ex.Message;
		}
	}

	private void xTsLZIwReqg(object sender, RoutedEventArgs e)
	{
		try
		{
			if (PreviewImage.Source != null)
			{
				byte[] array = DOBLZSWqhwl();
				if (array != null && array.Length != 0)
				{
					using (MemoryStream streamSource = new MemoryStream(array))
					{
						BitmapImage bitmapImage = new BitmapImage();
						bitmapImage.BeginInit();
						bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
						bitmapImage.StreamSource = streamSource;
						bitmapImage.EndInit();
						System.Windows.Clipboard.SetImage(bitmapImage);
					}
					StatusText.Text = "Da sao chep anh chu thich vao Clipboard! Ban co the paste ngay vao Zalo/Teams.";
				}
			}
			else
			{
				StatusText.Text = "Chua co hinh anh de sao chep.";
			}
		}
		catch (Exception ex)
		{
			StatusText.Text = "Khong the sao chep vao Clipboard: " + ex.Message;
		}
	}

	private void xvELZy1t6qQ(object sender, RoutedEventArgs e)
	{
		if (SelectedNote == null)
		{
			return;
		}
		try
		{
			Y7yLZim8dHv();
			EtRLZ9TFTRJ();
			SelectedNote.VectorDataJson = ClcL3403byn();
			if (PreviewImage.Source == null)
			{
				NoteStorage.b53L3Jp1Hvb(SelectedNote);
			}
			else
			{
				byte[] array = DOBLZSWqhwl();
				NoteStorage.Save(SelectedNote, array);
				StRLPDWRbMi[SelectedNote.Id] = array;
			}
			StatusText.Text = "Da luu ghi chu thanh cong: " + SelectedNote.Title;
		}
		catch (Exception ex)
		{
			StatusText.Text = "Loi khi luu ghi chu: " + ex.Message;
		}
	}

	private byte[] DOBLZSWqhwl()
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		if (!(PreviewImage.Source is BitmapSource bitmapSource))
		{
			return null;
		}
		int num = Math.Max(1, bitmapSource.PixelWidth);
		int num2 = Math.Max(1, bitmapSource.PixelHeight);
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			int num3 = Math.Max(num, (int)((FrameworkElement)WorkspaceCanvas).Width);
			int num4 = Math.Max(num2, (int)((FrameworkElement)WorkspaceCanvas).Height);
			double left = Canvas.GetLeft((UIElement)ImageAnnotationSurface);
			double top = Canvas.GetTop((UIElement)ImageAnnotationSurface);
			Rect rectangle = new Rect(double.IsNaN(left) ? EWlLPbVbiI5 : left, double.IsNaN(top) ? EWlLPbVbiI5 : top, (double)num, (double)num2);
			Rect rectangle2 = new Rect(0.0, 0.0, (double)num3, (double)num4);
			drawingContext.DrawRectangle(new SolidColorBrush(System.Windows.Media.Color.FromRgb(36, 40, 48)), null, rectangle2);
			drawingContext.DrawImage(bitmapSource, rectangle);
			if (((FrameworkElement)AnnotationCanvas).ActualWidth > 0.0 && ((FrameworkElement)AnnotationCanvas).ActualHeight > 0.0)
			{
				VisualBrush brush = new VisualBrush((Visual)AnnotationCanvas)
				{
					Stretch = Stretch.Fill,
					AlignmentX = AlignmentX.Left,
					AlignmentY = AlignmentY.Top
				};
				drawingContext.DrawRectangle(brush, null, rectangle2);
			}
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)Math.Ceiling(Math.Max(num, ((FrameworkElement)WorkspaceCanvas).Width)), (int)Math.Ceiling(Math.Max(num2, ((FrameworkElement)WorkspaceCanvas).Height)), 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(drawingVisual);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using MemoryStream memoryStream = new MemoryStream();
		pngBitmapEncoder.Save(memoryStream);
		return memoryStream.ToArray();
	}

	private void ylZLZWIHUlX(object sender, RoutedEventArgs e)
	{
		CoordinationNote coordinationNote2 = sRRLZufo5VJ();
		Notes.Insert(0, coordinationNote2);
		lv4L3q9B2Yv();
		SelectedNote = coordinationNote2;
		StatusText.Text = "Da tao ghi chu moi.";
	}

	private void CRhLZ8thFgL(object sender, RoutedEventArgs e)
	{
		CoordinationNote coordinationNote2 = new CoordinationNote
		{
			ProjectName = (string.IsNullOrWhiteSpace(SelectedNote?.ProjectName) ? "Dự án mới" : SelectedNote.ProjectName),
			ReportName = "Báo cáo " + DateTime.Now.ToString("yyyy-MM-dd HHmm"),
			Title = "Ghi chú đợt mới"
		};
		Notes.Insert(0, coordinationNote2);
		lv4L3q9B2Yv();
		SelectedNote = coordinationNote2;
		StatusText.Text = "Da tao dot bao cao moi.";
	}

	private void nppLZ5URQlK(object sender, RoutedEventArgs e)
	{
		if (SelectedNote != null && System.Windows.MessageBox.Show("Ban co chac muon xoa ghi chu “" + SelectedNote.Title + "” khong?", "Xac nhan xoa", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
		{
			CoordinationNote selectedNote = SelectedNote;
			NoteStorage.Delete(selectedNote);
			StRLPDWRbMi.Remove(selectedNote.Id);
			Notes.Remove(selectedNote);
			lv4L3q9B2Yv();
			SelectedNote = FilteredNotes.FirstOrDefault();
			StatusText.Text = "Da xoa ghi chu.";
		}
	}

	private CoordinationNote sRRLZufo5VJ()
	{
		return new CoordinationNote
		{
			Title = "Ghi chú mới",
			ProjectName = ((!string.IsNullOrWhiteSpace(SelectedNote?.ProjectName)) ? SelectedNote.ProjectName : "Dự án mặc định"),
			ReportName = (string.IsNullOrWhiteSpace(SelectedNote?.ReportName) ? "Báo cáo chung" : SelectedNote.ReportName)
		};
	}

	private void c0LLZ1SYiiN(object sender, RoutedEventArgs e)
	{
		object obj;
		if (SelectedNote != null || Notes.Count != 0)
		{
			CoordinationNote selectedNote = SelectedNote;
			if (selectedNote == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedNote.ProjectName;
				if (obj != null)
				{
					goto IL_0027;
				}
			}
			obj = "DuAn";
			goto IL_0027;
		}
		System.Windows.MessageBox.Show("Chua co ghi chu nao de xuat bao cao.", "Xuat bao cao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		return;
		IL_0048:
		object obj2;
		string eWnPJ5UQkSt = (string)obj2;
		string AH3PJ8H7aIr;
		List<CoordinationNote> list = Notes.Where((CoordinationNote n) => string.Equals(n.ProjectName, AH3PJ8H7aIr, StringComparison.OrdinalIgnoreCase) && string.Equals(n.ReportName, eWnPJ5UQkSt, StringComparison.OrdinalIgnoreCase)).ToList();
		if (list.Count == 0)
		{
			list = Notes.ToList();
		}
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
		{
			Description = "Chon thu muc xuat Bao cao HTML"
		};
		if (folderBrowserDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
		{
			string folder = System.IO.Path.Combine(folderBrowserDialog.SelectedPath, NoteStorage.ebRL3DAo7QP(AH3PJ8H7aIr, "DuAn"), NoteStorage.ebRL3DAo7QP(eWnPJ5UQkSt, "BaoCao"));
			string text = (pFyLP8oB2AC = NoteHtmlReportExporter.Export(list, folder, "Báo cáo phối hợp - " + eWnPJ5UQkSt));
			StatusText.Text = "Da xuat bao cao HTML thanh cong: " + text;
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
		return;
		IL_0027:
		AH3PJ8H7aIr = (string)obj;
		CoordinationNote selectedNote2 = SelectedNote;
		if (selectedNote2 != null)
		{
			obj2 = selectedNote2.ReportName;
			if (obj2 != null)
			{
				goto IL_0048;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "BaoCao";
		goto IL_0048;
	}

	private void CfuLZ7Fg0lu(object sender, SelectionChangedEventArgs e)
	{
		if (sender is System.Windows.Controls.TabControl tabControl && e.Source == tabControl && tabControl.SelectedIndex == 1)
		{
			x4HLZqXRaTc();
		}
	}

	private void thbLZOvD3sf(object sender, RoutedEventArgs e)
	{
		x4HLZqXRaTc();
	}

	private void x4HLZqXRaTc()
	{
		try
		{
			CoordinationNote selectedNote = SelectedNote;
			object obj;
			if (selectedNote != null)
			{
				obj = selectedNote.ProjectName;
				if (obj != null)
				{
					goto IL_0019;
				}
			}
			else
			{
				obj = null;
			}
			obj = "DuAn";
			goto IL_0019;
			IL_0037:
			object obj2;
			string zgKPJ70O0Cv = (string)obj2;
			string QEYPJ1hpGCm;
			List<CoordinationNote> list = Notes.Where((CoordinationNote n) => string.Equals(n.ProjectName, QEYPJ1hpGCm, StringComparison.OrdinalIgnoreCase) && string.Equals(n.ReportName, zgKPJ70O0Cv, StringComparison.OrdinalIgnoreCase)).ToList();
			if (list.Count == 0)
			{
				list = Notes.ToList();
			}
			string folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "HtStructural", "LiveReport");
			string uriString = (pFyLP8oB2AC = NoteHtmlReportExporter.Export(list, folder, "Bản xem trước Báo cáo - " + zgKPJ70O0Cv));
			HtmlReportBrowser.Navigate(new Uri(uriString));
			StatusText.Text = "Da cap nhat ban xem truoc Bao cao HTML truc tiep.";
			return;
			IL_0019:
			QEYPJ1hpGCm = (string)obj;
			CoordinationNote selectedNote2 = SelectedNote;
			if (selectedNote2 != null)
			{
				obj2 = selectedNote2.ReportName;
				if (obj2 != null)
				{
					goto IL_0037;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "BaoCao";
			goto IL_0037;
		}
		catch (Exception ex)
		{
			StatusText.Text = "Khong the tao ban xem truoc: " + ex.Message;
		}
	}

	private void x1lLZg6rqHT(object sender, RoutedEventArgs e)
	{
		try
		{
			HtmlReportBrowser.InvokeScript("eval", "window.print();");
		}
		catch
		{
			if (!string.IsNullOrWhiteSpace(pFyLP8oB2AC) && File.Exists(pFyLP8oB2AC))
			{
				Process.Start(new ProcessStartInfo(pFyLP8oB2AC)
				{
					UseShellExecute = true
				});
			}
		}
	}

	private void dewLZacG6ho(object sender, RoutedEventArgs e)
	{
		if (!string.IsNullOrWhiteSpace(pFyLP8oB2AC) && File.Exists(pFyLP8oB2AC))
		{
			Process.Start(new ProcessStartInfo(pFyLP8oB2AC)
			{
				UseShellExecute = true
			});
		}
		else
		{
			c0LLZ1SYiiN(sender, e);
		}
	}

	private void RuyLZKlWvXK(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrWhiteSpace(pFyLP8oB2AC) || !File.Exists(pFyLP8oB2AC))
		{
			Process.Start("explorer.exe", NoteStorage.RootFolder);
		}
		else
		{
			Process.Start("explorer.exe", "/select,\"" + pFyLP8oB2AC + "\"");
		}
	}

	private static void XjZLZEnd696(object object_2, bool bool_6)
	{
		if (object_2 == null)
		{
			return;
		}
		try
		{
			FieldInfo field = typeof(System.Windows.Controls.WebBrowser).GetField("_axIWebBrowser2", BindingFlags.Instance | BindingFlags.NonPublic);
			if (field != null)
			{
				object value = field.GetValue(object_2);
				value?.GetType().InvokeMember("Silent", BindingFlags.SetProperty, null, value, new object[1] { bool_6 });
			}
		}
		catch
		{
		}
	}

	private void vGbLZ4ZM6ZS()
	{
		ReviewSheets.Clear();
		if (jYiLPyHx3Br == null)
		{
			return;
		}
		try
		{
			foreach (ViewSheet item in from ViewSheet x in new FilteredElementCollector(jYiLPyHx3Br).OfClass(typeof(ViewSheet))
				where !x.IsTemplate
				orderby x.SheetNumber
				select x)
			{
				ReviewSheets.Add(new ReviewSheetItem
				{
					UniqueId = item.UniqueId,
					SheetNumber = item.SheetNumber,
					SheetName = item.Name
				});
			}
		}
		catch
		{
		}
	}

	private void LVxLZoNtMDx(object sender, RoutedEventArgs e)
	{
		gOPLPSH6IEg.aD2L33KOOX9((UIApplication uiapplication_1) =>
		{
			((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(vGbLZ4ZM6ZS), Array.Empty<object>());
		});
		toMLPWwEDwv.Raise();
		StatusText.Text = "Dang lam moi danh sach Sheet tu Revit...";
	}

	private void BBLLZk8enEu(object sender, SelectionChangedEventArgs e)
	{
	}

	private void sKULZAdIgEE(object sender, RoutedEventArgs e)
	{
		object selectedItem = ((Selector)ReviewSheetsList).SelectedItem;
		ReviewSheetItem bZNPJqj4Ojl = selectedItem as ReviewSheetItem;
		if (bZNPJqj4Ojl == null)
		{
			StatusText.Text = "Hay chon Sheet can nap vao Canvas truoc.";
			return;
		}
		StatusText.Text = "Dang xuat Sheet HD " + bZNPJqj4Ojl.SheetNumber + " sang Canvas...";
		gOPLPSH6IEg.aD2L33KOOX9((UIApplication app) =>
		{
			try
			{
				Document document = app.ActiveUIDocument?.Document;
				ViewSheet viewSheet = document?.GetElement(bZNPJqj4Ojl.UniqueId) as ViewSheet;
				if (document == null || viewSheet == null)
				{
					throw new InvalidOperationException("Khong tim thay Sheet trong model.");
				}
				string text = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "HtStructural", "ReviewCanvas");
				Directory.CreateDirectory(text);
				string text2 = "review_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
				ImageExportOptions imageExportOptions = new ImageExportOptions
				{
					ExportRange = ExportRange.SetOfViews,
					FilePath = System.IO.Path.Combine(text, text2),
					HLRandWFViewsFileType = ImageFileType.PNG,
					ShadowViewsFileType = ImageFileType.PNG,
					ZoomType = ZoomFitType.FitToPage,
					FitDirection = FitDirectionType.Horizontal,
					PixelSize = 3840
				};
				imageExportOptions.SetViewsAndSheets(new List<ElementId> { viewSheet.Id });
				document.ExportImage(imageExportOptions);
				string text3 = Directory.GetFiles(text, text2 + "*.png").OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault();
				if (string.IsNullOrWhiteSpace(text3) || !File.Exists(text3))
				{
					throw new InvalidOperationException("Revit khong tao duoc file PNG cho Sheet nay.");
				}
				byte[] gZYPJKPaH3v = File.ReadAllBytes(text3);
				((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					CoordinationNote coordinationNote2 = sRRLZufo5VJ();
					coordinationNote2.Title = "Review Sheet " + bZNPJqj4Ojl.SheetNumber;
					coordinationNote2.ReviewSheetNumber = bZNPJqj4Ojl.SheetNumber;
					coordinationNote2.ReviewSheetName = bZNPJqj4Ojl.SheetName;
					coordinationNote2.ReviewSheetUniqueId = bZNPJqj4Ojl.UniqueId;
					Notes.Insert(0, coordinationNote2);
					lv4L3q9B2Yv();
					SelectedNote = coordinationNote2;
					StRLPDWRbMi[coordinationNote2.Id] = gZYPJKPaH3v;
					LA0L3EsAPT3(gZYPJKPaH3v);
					((Selector)CenterTabControl).SelectedIndex = 0;
					StatusText.Text = "Canvas HD cua Sheet " + bZNPJqj4Ojl.SheetNumber + " da san sang.";
				}), Array.Empty<object>());
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					StatusText.Text = "Khong the tao canvas HD: " + ex3.Message;
				}), Array.Empty<object>());
			}
		});
		toMLPWwEDwv.Raise();
	}

	private void eimLZF80A9k(object sender, RoutedEventArgs e)
	{
		if (SelectedNote == null || !SelectedNote.HasReviewSheet)
		{
			return;
		}
		string hYHPJYEvyQG = SelectedNote.ReviewSheetUniqueId;
		string D2mPJdropLY = SelectedNote.ReviewSheetNumber;
		gOPLPSH6IEg.aD2L33KOOX9((UIApplication app) =>
		{
			try
			{
				UIDocument activeUIDocument = app.ActiveUIDocument;
				Document document = activeUIDocument?.Document;
				if (document != null)
				{
					ViewSheet GXIPDnkcYpC = document.GetElement(hYHPJYEvyQG) as ViewSheet;
					if (GXIPDnkcYpC == null)
					{
						GXIPDnkcYpC = new FilteredElementCollector(document).OfClass(typeof(ViewSheet)).Cast<ViewSheet>().FirstOrDefault((ViewSheet s) => s.SheetNumber == D2mPJdropLY);
					}
					if (GXIPDnkcYpC != null)
					{
						activeUIDocument.ActiveView = GXIPDnkcYpC;
						((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
						{
							StatusText.Text = "Da mo Sheet " + GXIPDnkcYpC.SheetNumber + " trong Revit.";
						}), Array.Empty<object>());
					}
					else
					{
						((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
						{
							StatusText.Text = "Khong tim thay Sheet " + D2mPJdropLY + " trong model.";
						}), Array.Empty<object>());
					}
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					StatusText.Text = "Loi khi chuyen View: " + ex3.Message;
				}), Array.Empty<object>());
			}
		});
		toMLPWwEDwv.Raise();
	}

	private void wSyLZY9VqhV(object sender, SelectionChangedEventArgs e)
	{
	}

	private void Window_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Invalid comparison between Unknown and I4
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Invalid comparison between Unknown and I4
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Invalid comparison between Unknown and I4
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Invalid comparison between Unknown and I4
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Invalid comparison between Unknown and I4
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Invalid comparison between Unknown and I4
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected I4, but got Unknown
		if (e.OriginalSource is System.Windows.Controls.TextBox)
		{
			return;
		}
		if ((int)e.Key != 91)
		{
			if ((int)e.Key != 65 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2)
			{
				if ((int)e.Key != 46 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2)
				{
					if ((int)e.Key != 62 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2)
					{
						if ((int)e.Key != 69 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2)
						{
							if ((int)e.Key != 68 || (Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2)
							{
								if ((int)e.Key != 32 || z6SLPQeqnI4 == null)
								{
									if ((int)Keyboard.Modifiers == 0)
									{
										Key key = e.Key;
										switch (key - 44)
										{
										case (System.Windows.Input.Key)3:
										case (System.Windows.Input.Key)5:
										case (System.Windows.Input.Key)6:
										case (System.Windows.Input.Key)8:
										case (System.Windows.Input.Key)9:
										case (System.Windows.Input.Key)10:
										case (System.Windows.Input.Key)12:
										case (System.Windows.Input.Key)14:
										case (System.Windows.Input.Key)16:
										case (System.Windows.Input.Key)20:
											break;
										case 0:
											sMrLZdZ7sQK("Arrow");
											e.Handled = true;
											break;
										case (System.Windows.Input.Key)21:
											sMrLZdZ7sQK("Select");
											e.Handled = true;
											break;
										case (System.Windows.Input.Key)11:
											sMrLZdZ7sQK("Line");
											e.Handled = true;
											break;
										case (System.Windows.Input.Key)7:
											sMrLZdZ7sQK("Pan");
											e.Handled = true;
											break;
										case (System.Windows.Input.Key)1:
											sMrLZdZ7sQK("Blur");
											e.Handled = true;
											break;
										case (System.Windows.Input.Key)13:
											sMrLZdZ7sQK("Bubble");
											e.Handled = true;
											break;
										case (System.Windows.Input.Key)18:
											sMrLZdZ7sQK("Stamp");
											e.Handled = true;
											break;
										case (System.Windows.Input.Key)19:
											sMrLZdZ7sQK("Text");
											e.Handled = true;
											break;
										case (System.Windows.Input.Key)2:
											sMrLZdZ7sQK("Callout");
											e.Handled = true;
											break;
										case (System.Windows.Input.Key)17:
											sMrLZdZ7sQK("Rectangle");
											e.Handled = true;
											break;
										case (System.Windows.Input.Key)4:
											sMrLZdZ7sQK("Ellipse");
											e.Handled = true;
											break;
										case (System.Windows.Input.Key)15:
											sMrLZdZ7sQK("Pen");
											e.Handled = true;
											break;
										}
									}
								}
								else
								{
									IiVLZRFj1HY();
									e.Handled = true;
								}
							}
							else
							{
								i6xLZrnWMUC(null, null);
								e.Handled = true;
							}
						}
						else
						{
							rLZLZ6RITLQ(null, null);
							e.Handled = true;
						}
					}
					else
					{
						xvELZy1t6qQ(null, null);
						e.Handled = true;
					}
				}
				else
				{
					xTsLZIwReqg(null, null);
					e.Handled = true;
				}
			}
			else
			{
				oagLZfiFgfb(null, null);
				e.Handled = true;
			}
		}
		else
		{
			c2dLZ0IwoC3(null, null);
			e.Handled = true;
		}
	}

	private void sMrLZdZ7sQK(string string_5)
	{
		Y7yLZim8dHv();
		EtRLZ9TFTRJ();
		GXhLP9TJnQr = string_5;
		lgJL3F3J4It();
		StatusText.Text = "Cong cu: " + P9pL3Y60SXK(string_5) + ".";
	}

	private void XoPLZpaxSbq(object sender, System.Windows.Input.KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 32 && z6SLPQeqnI4 != null)
		{
			IiVLZRFj1HY();
			e.Handled = true;
		}
	}

	private void uGrLZtX9I7u([CallerMemberName] string name = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
	}


	[CompilerGenerated]
	private void GeoLZztb3AI(object sender, NavigationEventArgs e)
	{
		XjZLZEnd696(HtmlReportBrowser, bool_6: true);
	}

	[CompilerGenerated]
	private void U5JLPVY3veT(object? sender, EventArgs e)
	{
		toMLPWwEDwv?.Dispose();
	}

	[CompilerGenerated]
	private void dsELPnwhbTK(object sender, RoutedEventArgs e)
	{
		Y7yLZim8dHv();
	}

	[CompilerGenerated]
	private void RRxLPsnlmDZ(object sender, System.Windows.Input.KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if ((int)e.Key == 6 && (int)Keyboard.Modifiers == 2)
		{
			EtRLZ9TFTRJ();
			e.Handled = true;
		}
	}

	[CompilerGenerated]
	private void wHeLPHosMIV(object sender, RoutedEventArgs e)
	{
		EtRLZ9TFTRJ();
	}

	[CompilerGenerated]
	private void OsHLPURpGGx(UIApplication uiapplication_1)
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)new Action(vGbLZ4ZM6ZS), Array.Empty<object>());
	}

	internal static bool uQunHxwyHIORMwMuSsU7()
	{
		return ier3SKwysV8kt9hYWERZ == null;
	}
}

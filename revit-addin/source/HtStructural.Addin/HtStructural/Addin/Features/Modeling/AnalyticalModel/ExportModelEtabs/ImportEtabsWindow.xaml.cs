using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.RevitExportEtabs;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.ExportModelEtabs;

public partial class ImportEtabsWindow : BaseWindow, IComponentConnector
{
	private ImportEtabsViewModel CmemzoYx9gr;

	private ImportEtabsHandler xNqmzkwHkkE;

	private ExternalEvent APLmzAqbJVQ;

	private Point mKBmzFlpy1F;

	private bool nJImzYdEADE;

	private bool E57mzpWWd7E;

	internal static object Vn401D6rNWRUmTKFvkO0;

	public ImportEtabsWindow(UIDocument uidocument_0)
	{
		InitializeComponent();
		CmemzoYx9gr = new ImportEtabsViewModel(uidocument_0);
		DataContext = CmemzoYx9gr;
		xNqmzkwHkkE = new ImportEtabsHandler();
		APLmzAqbJVQ = ExternalEvent.Create(xNqmzkwHkkE);
		xNqmzkwHkkE.OnCompleted = kVsmz5JjguB;
		CmemzoYx9gr.SelectedStoryChanged += () =>
		{
			v55mzKSL2mQ();
		};
	}

	private void qJnmzSeHks9(object sender, RoutedEventArgs e)
	{
		CmemzoYx9gr.W7ymtq7Mojf();
		if (CmemzoYx9gr.IsConnected && CmemzoYx9gr.ImportData != null)
		{
			KjHmzaR1fDh();
			v55mzKSL2mQ();
		}
	}

	private void xcemzWWQN6N(object sender, RoutedEventArgs e)
	{
		if (CmemzoYx9gr.ImportData != null)
		{
			CmemzoYx9gr.IsBusy = true;
			CmemzoYx9gr.StatusMessage = "Dang nhap model vao Revit...";
			xNqmzkwHkkE.ImportData = CmemzoYx9gr.WcvmtainPyr();
			xNqmzkwHkkE.Options = CmemzoYx9gr.RM8mtgpuL7L();
			APLmzAqbJVQ.Raise();
		}
		else
		{
			CmemzoYx9gr.StatusMessage = "Chua co du lieu. Ket noi ETABS truoc.";
		}
	}

	private void CaJmz8uPkvm(object sender, RoutedEventArgs e)
	{
		if (CmemzoYx9gr.ImportData == null)
		{
			CmemzoYx9gr.PreviewSectionsStatus = "Chua co du lieu.";
			return;
		}
		CmemzoYx9gr.PreviewSectionsStatus = "Dang tao tiet dien...";
		xNqmzkwHkkE.ImportData = CmemzoYx9gr.WcvmtainPyr();
		xNqmzkwHkkE.Options = CmemzoYx9gr.RM8mtgpuL7L();
		xNqmzkwHkkE.PreviewSectionsOnly = true;
		xNqmzkwHkkE.OnCompleted = (EtabsModelImporter.HKUTnCvFfI7gAEgnnvHr hkutnCvFfI7gAEgnnvHr_0) =>
		{
			((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
			{
				xNqmzkwHkkE.PreviewSectionsOnly = false;
				xNqmzkwHkkE.OnCompleted = kVsmz5JjguB;
				if (!hkutnCvFfI7gAEgnnvHr_0.Success)
				{
					CmemzoYx9gr.PreviewSectionsStatus = "Loi: " + string.Join("; ", hkutnCvFfI7gAEgnnvHr_0.Errors);
				}
				else
				{
					int value = hkutnCvFfI7gAEgnnvHr_0.ColumnCount + hkutnCvFfI7gAEgnnvHr_0.BeamCount + hkutnCvFfI7gAEgnnvHr_0.WallCount + hkutnCvFfI7gAEgnnvHr_0.FloorCount;
					CmemzoYx9gr.PreviewSectionsStatus = $"Da tao {value} tiet dien (Col:{hkutnCvFfI7gAEgnnvHr_0.ColumnCount}, Beam:{hkutnCvFfI7gAEgnnvHr_0.BeamCount}, Wall:{hkutnCvFfI7gAEgnnvHr_0.WallCount}, Floor:{hkutnCvFfI7gAEgnnvHr_0.FloorCount})";
				}
			}));
		};
		APLmzAqbJVQ.Raise();
	}

	private void kVsmz5JjguB(EtabsModelImporter.HKUTnCvFfI7gAEgnnvHr hkutnCvFfI7gAEgnnvHr_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			CmemzoYx9gr.IsBusy = false;
			if (!hkutnCvFfI7gAEgnnvHr_0.Success)
			{
				string text = string.Join("; ", hkutnCvFfI7gAEgnnvHr_0.Errors);
				CmemzoYx9gr.StatusMessage = "Loi: " + text;
			}
			else
			{
				CmemzoYx9gr.StatusMessage = "Thanh cong! " + hkutnCvFfI7gAEgnnvHr_0.Summary;
				if (hkutnCvFfI7gAEgnnvHr_0.Warnings.Count > 0)
				{
					CmemzoYx9gr.StatusMessage += $" ({hkutnCvFfI7gAEgnnvHr_0.Warnings.Count} canh bao)";
				}
			}
		}));
	}

	private void e9Mmzuab43v(object sender, SelectionChangedEventArgs e)
	{
		if (CmemzoYx9gr?.ImportData != null)
		{
			v55mzKSL2mQ();
		}
	}

	private void Qnpmz1s4ocm(object sender, RoutedEventArgs e)
	{
		if (CmemzoYx9gr?.ImportData != null)
		{
			v55mzKSL2mQ();
		}
	}

	private void nudmz7FjHxB(object sender, MouseWheelEventArgs e)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ScaleTransform canvasScaleTransform = CanvasScaleTransform;
		TranslateTransform brrmzdMr34l = BrrmzdMr34l;
		double num = ((e.Delta <= 0) ? (5.0 / 6.0) : 1.2);
		double num2 = canvasScaleTransform.ScaleX * num;
		if (num2 >= 0.1 && num2 <= 50.0)
		{
			Point position = e.GetPosition((UIElement)sender);
			double num3 = (position.X - brrmzdMr34l.X) / canvasScaleTransform.ScaleX;
			double num4 = (position.Y - brrmzdMr34l.Y) / canvasScaleTransform.ScaleY;
			canvasScaleTransform.ScaleX = num2;
			canvasScaleTransform.ScaleY = num2;
			brrmzdMr34l.X = position.X - num3 * num2;
			brrmzdMr34l.Y = position.Y - num4 * num2;
		}
	}

	private void FqTmzOlFL5y(object sender, MouseButtonEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		nJImzYdEADE = true;
		mKBmzFlpy1F = e.GetPosition((UIElement)sender);
		((UIElement)sender).CaptureMouse();
	}

	private void cxImzqNirqA(object sender, MouseButtonEventArgs e)
	{
		nJImzYdEADE = false;
		((UIElement)sender).ReleaseMouseCapture();
	}

	private void B4CmzgDVnge(object sender, MouseEventArgs e)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (nJImzYdEADE)
		{
			Point position = e.GetPosition((UIElement)sender);
			Vector val = position - mKBmzFlpy1F;
			BrrmzdMr34l.X += val.X;
			BrrmzdMr34l.Y += val.Y;
			mKBmzFlpy1F = position;
		}
	}

	private void KjHmzaR1fDh()
	{
		CanvasScaleTransform.ScaleX = 1.0;
		CanvasScaleTransform.ScaleY = 1.0;
		BrrmzdMr34l.X = 0.0;
		BrrmzdMr34l.Y = 0.0;
	}

	private void v55mzKSL2mQ()
	{
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		((Panel)PreviewCanvas).Children.Clear();
		EtabsExportData importData = CmemzoYx9gr.ImportData;
		if (importData == null)
		{
			return;
		}
		FrameworkElement obj = ((FrameworkElement)PreviewCanvas).Parent as FrameworkElement;
		double num = obj?.ActualWidth ?? ((FrameworkElement)PreviewCanvas).ActualWidth;
		double num2 = obj?.ActualHeight ?? ((FrameworkElement)PreviewCanvas).ActualHeight;
		if (num <= 0.0 || num2 <= 0.0)
		{
			return;
		}
		(double, double)? tuple = CmemzoYx9gr.TTUmtOL9Kgl();
		List<EtabsFrameInfo> list = importData.Frames ?? new List<EtabsFrameInfo>();
		if (tuple.HasValue)
		{
			double SZGvFv1DrRW = tuple.Value.Item1 - 0.01;
			double CFdvFBQEd1S = tuple.Value.Item2 + 0.01;
			list = list.Where((EtabsFrameInfo f) =>
			{
				double num21 = Math.Min(f.Z1, f.Z2);
				return !(num21 < SZGvFv1DrRW) && num21 <= CFdvFBQEd1S;
			}).ToList();
		}
		List<EtabsAreaInfo> list2 = importData.Areas ?? new List<EtabsAreaInfo>();
		if (tuple.HasValue)
		{
			double eGVvFh4iXZn = tuple.Value.Item1 - 0.01;
			double ik5vFwj6OoQ = tuple.Value.Item2 + 0.01;
			list2 = list2.Where((EtabsAreaInfo a) =>
			{
				if (a.Z == null || a.Z.Length == 0)
				{
					return false;
				}
				double num21 = a.Z.Min();
				return !(num21 < eGVvFh4iXZn) && num21 <= ik5vFwj6OoQ;
			}).ToList();
		}
		double weHvFPsYLX4 = double.MaxValue;
		double num3 = double.MinValue;
		double num4 = double.MaxValue;
		double ykuvFDladPN = double.MinValue;
		if (importData.Grids != null)
		{
			foreach (EtabsGridInfo grid in importData.Grids)
			{
				if (!(grid.Direction == "X"))
				{
					num4 = Math.Min(num4, grid.Coordinate);
					ykuvFDladPN = Math.Max(ykuvFDladPN, grid.Coordinate);
				}
				else
				{
					weHvFPsYLX4 = Math.Min(weHvFPsYLX4, grid.Coordinate);
					num3 = Math.Max(num3, grid.Coordinate);
				}
			}
		}
		foreach (EtabsFrameInfo item15 in list)
		{
			weHvFPsYLX4 = Math.Min(weHvFPsYLX4, Math.Min(item15.X1, item15.X2));
			num3 = Math.Max(num3, Math.Max(item15.X1, item15.X2));
			num4 = Math.Min(num4, Math.Min(item15.Y1, item15.Y2));
			ykuvFDladPN = Math.Max(ykuvFDladPN, Math.Max(item15.Y1, item15.Y2));
		}
		foreach (EtabsAreaInfo item16 in list2)
		{
			if (item16.X != null)
			{
				for (int num5 = 0; num5 < item16.NumPoints; num5++)
				{
					weHvFPsYLX4 = Math.Min(weHvFPsYLX4, item16.X[num5]);
					num3 = Math.Max(num3, item16.X[num5]);
					num4 = Math.Min(num4, item16.Y[num5]);
					ykuvFDladPN = Math.Max(ykuvFDladPN, item16.Y[num5]);
				}
			}
		}
		if (!(weHvFPsYLX4 < num3) || num4 >= ykuvFDladPN)
		{
			return;
		}
		double num6 = 40.0;
		double num7 = num - 80.0;
		double num8 = num2 - 80.0;
		double num9 = num3 - weHvFPsYLX4;
		double num10 = ykuvFDladPN - num4;
		double CWLvFRr2iwG = Math.Min(num7 / num9, num8 / num10);
		double num11 = num9 * CWLvFRr2iwG;
		double num12 = num10 * CWLvFRr2iwG;
		double TjqvFZGqmmD = num6 + (num7 - num11) / 2.0;
		double dlyvFJbgpis = num6 + (num8 - num12) / 2.0;
		Func<double, double, (double, double)> func = (double num21, double num22) =>
		{
			double item13 = TjqvFZGqmmD + (num21 - weHvFPsYLX4) * CWLvFRr2iwG;
			double item14 = dlyvFJbgpis + (ykuvFDladPN - num22) * CWLvFRr2iwG;
			return (item13, item14);
		};
		if (importData.Grids != null)
		{
			SolidColorBrush stroke = new SolidColorBrush(Color.FromArgb(60, 180, 180, 180));
			foreach (EtabsGridInfo grid2 in importData.Grids)
			{
				if (!(grid2.Direction == "X"))
				{
					double item = func(0.0, grid2.Coordinate).Item2;
					double num13 = TjqvFZGqmmD - 15.0;
					double x = TjqvFZGqmmD + num11 + 15.0;
					Line element = new Line
					{
						X1 = num13,
						Y1 = item,
						X2 = x,
						Y2 = item,
						Stroke = stroke,
						StrokeThickness = 0.5,
						StrokeDashArray = new DoubleCollection { 4.0, 2.0 }
					};
					((Panel)PreviewCanvas).Children.Add(element);
					TextBlock element2 = new TextBlock
					{
						Text = grid2.Name,
						FontSize = 10.0,
						Foreground = new SolidColorBrush(Color.FromRgb(150, 150, 150))
					};
					Canvas.SetLeft(element2, num13 - 20.0);
					Canvas.SetTop(element2, item - 7.0);
					((Panel)PreviewCanvas).Children.Add(element2);
				}
				else
				{
					double item2 = func(grid2.Coordinate, 0.0).Item1;
					double num14 = dlyvFJbgpis - 15.0;
					double y = dlyvFJbgpis + num12 + 15.0;
					Line element3 = new Line
					{
						X1 = item2,
						Y1 = num14,
						X2 = item2,
						Y2 = y,
						Stroke = stroke,
						StrokeThickness = 0.5,
						StrokeDashArray = new DoubleCollection { 4.0, 2.0 }
					};
					((Panel)PreviewCanvas).Children.Add(element3);
					TextBlock element4 = new TextBlock
					{
						Text = grid2.Name,
						FontSize = 10.0,
						Foreground = new SolidColorBrush(Color.FromRgb(150, 150, 150))
					};
					Canvas.SetLeft(element4, item2 - 5.0);
					Canvas.SetTop(element4, num14 - 15.0);
					((Panel)PreviewCanvas).Children.Add(element4);
				}
			}
		}
		if (CmemzoYx9gr.ShowFloors)
		{
			foreach (EtabsAreaInfo item17 in list2.Where((EtabsAreaInfo a) => a.AreaType == "Floor"))
			{
				if (item17.X != null && item17.NumPoints >= 3)
				{
					Polygon polygon = new Polygon
					{
						Fill = new SolidColorBrush(Color.FromArgb(30, 0, 180, 160)),
						Stroke = new SolidColorBrush(Color.FromArgb(80, 0, 180, 160)),
						StrokeThickness = 0.5
					};
					for (int num15 = 0; num15 < item17.NumPoints; num15++)
					{
						var (num16, num17) = func(item17.X[num15], item17.Y[num15]);
						polygon.Points.Add(new Point(num16, num17));
					}
					((Panel)PreviewCanvas).Children.Add(polygon);
				}
			}
		}
		if (CmemzoYx9gr.ShowWalls)
		{
			foreach (EtabsAreaInfo item18 in list2.Where((EtabsAreaInfo a) => a.AreaType == "Wall"))
			{
				if (item18.X != null && item18.NumPoints >= 2)
				{
					for (int num18 = 0; num18 < item18.NumPoints; num18++)
					{
						int num19 = (num18 + 1) % item18.NumPoints;
						(double, double) tuple3 = func(item18.X[num18], item18.Y[num18]);
						double item3 = tuple3.Item1;
						double item4 = tuple3.Item2;
						(double, double) tuple4 = func(item18.X[num19], item18.Y[num19]);
						double item5 = tuple4.Item1;
						double item6 = tuple4.Item2;
						Line element5 = new Line
						{
							X1 = item3,
							Y1 = item4,
							X2 = item5,
							Y2 = item6,
							Stroke = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 152, 0)),
							StrokeThickness = 3.0
						};
						((Panel)PreviewCanvas).Children.Add(element5);
					}
				}
			}
		}
		if (CmemzoYx9gr.ShowBeams)
		{
			foreach (EtabsFrameInfo item19 in list.Where((EtabsFrameInfo f) => f.FrameType == "Beam"))
			{
				(double, double) tuple5 = func(item19.X1, item19.Y1);
				double item7 = tuple5.Item1;
				double item8 = tuple5.Item2;
				(double, double) tuple6 = func(item19.X2, item19.Y2);
				double item9 = tuple6.Item1;
				double item10 = tuple6.Item2;
				Line element6 = new Line
				{
					X1 = item7,
					Y1 = item8,
					X2 = item9,
					Y2 = item10,
					Stroke = new SolidColorBrush(Color.FromRgb(0, 151, 167)),
					StrokeThickness = 1.5
				};
				((Panel)PreviewCanvas).Children.Add(element6);
			}
		}
		if (!CmemzoYx9gr.ShowColumns)
		{
			return;
		}
		foreach (EtabsFrameInfo item20 in list.Where((EtabsFrameInfo f) => f.FrameType == "Column"))
		{
			(double, double) tuple7 = func(item20.X1, item20.Y1);
			double item11 = tuple7.Item1;
			double item12 = tuple7.Item2;
			double num20 = 8.0;
			Rectangle element7 = new Rectangle
			{
				Width = num20,
				Height = num20,
				Fill = new SolidColorBrush(Color.FromRgb(229, 57, 53)),
				Stroke = new SolidColorBrush(Color.FromRgb(183, 28, 28)),
				StrokeThickness = 0.5
			};
			Canvas.SetLeft(element7, item11 - 4.0);
			Canvas.SetTop(element7, item12 - 4.0);
			((Panel)PreviewCanvas).Children.Add(element7);
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		base.OnClosed(e);
		APLmzAqbJVQ?.Dispose();
	}


	[CompilerGenerated]
	private void gqVmzEjhoUr()
	{
		v55mzKSL2mQ();
	}

	[CompilerGenerated]
	private void aUImz4X9B7Y(EtabsModelImporter.HKUTnCvFfI7gAEgnnvHr hkutnCvFfI7gAEgnnvHr_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			xNqmzkwHkkE.PreviewSectionsOnly = false;
			xNqmzkwHkkE.OnCompleted = kVsmz5JjguB;
			if (!hkutnCvFfI7gAEgnnvHr_0.Success)
			{
				CmemzoYx9gr.PreviewSectionsStatus = "Loi: " + string.Join("; ", hkutnCvFfI7gAEgnnvHr_0.Errors);
			}
			else
			{
				int value = hkutnCvFfI7gAEgnnvHr_0.ColumnCount + hkutnCvFfI7gAEgnnvHr_0.BeamCount + hkutnCvFfI7gAEgnnvHr_0.WallCount + hkutnCvFfI7gAEgnnvHr_0.FloorCount;
				CmemzoYx9gr.PreviewSectionsStatus = $"Da tao {value} tiet dien (Col:{hkutnCvFfI7gAEgnnvHr_0.ColumnCount}, Beam:{hkutnCvFfI7gAEgnnvHr_0.BeamCount}, Wall:{hkutnCvFfI7gAEgnnvHr_0.WallCount}, Floor:{hkutnCvFfI7gAEgnnvHr_0.FloorCount})";
			}
		}));
	}

	internal static bool Ocjo116rcl9BpYig0uZL()
	{
		return Vn401D6rNWRUmTKFvkO0 == null;
	}
}

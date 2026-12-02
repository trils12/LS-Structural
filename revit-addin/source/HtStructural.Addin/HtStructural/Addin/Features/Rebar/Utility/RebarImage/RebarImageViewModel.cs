using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarImage;

using Parameter = Autodesk.Revit.DB.Parameter;

using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RebarImageViewModel : INotifyPropertyChanged
{
	private readonly UIApplication taVenRyjiAe;

	private readonly Document shRenJGH8gq;

	private readonly RebarImageEventHandler n5HenDRIxLy;

	private readonly ExternalEvent gr6enbOmDx5;

	private readonly Dispatcher I4cenvBAW41;

	private string fskenB2Qv0S = "WholeProject";

	[CompilerGenerated]
	private readonly ObservableCollection<string> b6fenGpDu8T = new ObservableCollection<string> { "Tất cả", "Dầm (Beam)", "Cột (Column)", "Móng (Foundation)", "Sàn (Slab)" };

	private string nG6enhqj8oe = "Tất cả";

	[CompilerGenerated]
	private readonly ObservableCollection<string> mTfenwajIqD = new ObservableCollection<string>();

	private string QhuenQLjDJp = "Tất cả";

	private string sd7en6phh3C = "";

	private string P95enrryQik = "";

	private string T22enX2q0Oo = "";

	private double YM0en0RHNGE = 2.5;

	private double Wween2iNWq4 = 14.0;

	private double ErTenf5GoFl = 280.0;

	private double CkmenImCrkQ = 150.0;

	[CompilerGenerated]
	private readonly ObservableCollection<string> TOUenyPkKac = new ObservableCollection<string> { "#FF2741", "#000000", "#0000FF", "#008000", "#FFA500", "#808080" };

	private string tl2enSuYr1n = "#FF2741";

	private string kV4enWGZvt8 = "#000000";

	private bool uehen8nJ34f = true;

	private int CX3en5ousDe = 5;

	[CompilerGenerated]
	private readonly ObservableCollection<int> xQOenuNYWae = new ObservableCollection<int> { 1, 5, 10, 20, 30, 50 };

	private string Aoxen1IWBMs = "";

	private string hcPen7o5pOa = "Sẵn sàng (Bấm Quét để xem trước)";

	private double ag2enOcTZ9q = 90.0;

	[CompilerGenerated]
	private readonly ObservableCollection<RebarImageItem> saoenq0Hoyd = new ObservableCollection<RebarImageItem>();

	[CompilerGenerated]
	private readonly ICommand NGVeng6xeFp;

	[CompilerGenerated]
	private readonly ICommand hXsenaF8aDb;

	[CompilerGenerated]
	private readonly ICommand a8PenKu6qN2;

	[CompilerGenerated]
	private readonly ICommand LoMenEiVYvp;

	[CompilerGenerated]
	private readonly ICommand pNlen4HIbif;

	[CompilerGenerated]
	private readonly ICommand kvqenosM1tl;

	[CompilerGenerated]
	private readonly ICommand uXnenkg4VSj;

	[CompilerGenerated]
	private readonly ICommand kmIenA70Bv2;

	[CompilerGenerated]
	private readonly ICommand W1FenF9GSqK;

	[CompilerGenerated]
	private readonly ICommand SvTenYAnZY7;

	private static object RvTJPRQeWBOeEUOS7lkE;

	public string Scope
	{
		get
		{
			return fskenB2Qv0S;
		}
		set
		{
			fskenB2Qv0S = value;
			xfNenHYpZKe("Scope");
		}
	}

	public ObservableCollection<string> Categories
	{
		[CompilerGenerated]
		get
		{
			return b6fenGpDu8T;
		}
	}

	public string SelectedCategory
	{
		get
		{
			return nG6enhqj8oe;
		}
		set
		{
			nG6enhqj8oe = value;
			xfNenHYpZKe("SelectedCategory");
		}
	}

	public ObservableCollection<string> Partitions
	{
		[CompilerGenerated]
		get
		{
			return mTfenwajIqD;
		}
	}

	public string SelectedPartition
	{
		get
		{
			return QhuenQLjDJp;
		}
		set
		{
			QhuenQLjDJp = value;
			xfNenHYpZKe("SelectedPartition");
		}
	}

	public string HostMarkFilter
	{
		get
		{
			return sd7en6phh3C;
		}
		set
		{
			sd7en6phh3C = value;
			xfNenHYpZKe("HostMarkFilter");
		}
	}

	public string ParamNameFilter
	{
		get
		{
			return P95enrryQik;
		}
		set
		{
			P95enrryQik = value;
			xfNenHYpZKe("ParamNameFilter");
		}
	}

	public string ParamValueFilter
	{
		get
		{
			return T22enX2q0Oo;
		}
		set
		{
			T22enX2q0Oo = value;
			xfNenHYpZKe("ParamValueFilter");
		}
	}

	public double StrokeWidth
	{
		get
		{
			return YM0en0RHNGE;
		}
		set
		{
			YM0en0RHNGE = value;
			xfNenHYpZKe("StrokeWidth");
		}
	}

	public double FontSize
	{
		get
		{
			return Wween2iNWq4;
		}
		set
		{
			Wween2iNWq4 = value;
			xfNenHYpZKe("FontSize");
		}
	}

	public double ImageWidth
	{
		get
		{
			return ErTenf5GoFl;
		}
		set
		{
			ErTenf5GoFl = value;
			xfNenHYpZKe("ImageWidth");
			bUqenUN0rw6();
			SKxenTKXQxQ();
		}
	}

	public double ImageHeight
	{
		get
		{
			return CkmenImCrkQ;
		}
		set
		{
			CkmenImCrkQ = value;
			xfNenHYpZKe("ImageHeight");
			bUqenUN0rw6();
			SKxenTKXQxQ();
		}
	}

	public ObservableCollection<string> ColorsList
	{
		[CompilerGenerated]
		get
		{
			return TOUenyPkKac;
		}
	}

	public string SelectedLineColor
	{
		get
		{
			return tl2enSuYr1n;
		}
		set
		{
			tl2enSuYr1n = value;
			xfNenHYpZKe("SelectedLineColor");
			xfNenHYpZKe("SelectedLineColorBrush");
			bUqenUN0rw6();
			SKxenTKXQxQ();
		}
	}

	public string SelectedTextColor
	{
		get
		{
			return kV4enWGZvt8;
		}
		set
		{
			kV4enWGZvt8 = value;
			xfNenHYpZKe("SelectedTextColor");
			xfNenHYpZKe("SelectedTextColorBrush");
			bUqenUN0rw6();
			SKxenTKXQxQ();
		}
	}

	public SolidColorBrush SelectedLineColorBrush
	{
		get
		{
			try
			{
				return new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(SelectedLineColor));
			}
			catch
			{
				return System.Windows.Media.Brushes.Red;
			}
		}
	}

	public SolidColorBrush SelectedTextColorBrush
	{
		get
		{
			try
			{
				return new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(SelectedTextColor));
			}
			catch
			{
				return System.Windows.Media.Brushes.Black;
			}
		}
	}

	public bool IncludeHooks
	{
		get
		{
			return uehen8nJ34f;
		}
		set
		{
			uehen8nJ34f = value;
			xfNenHYpZKe("IncludeHooks");
		}
	}

	public int SelectedRoundFactor
	{
		get
		{
			return CX3en5ousDe;
		}
		set
		{
			if (value < 1)
			{
				value = 1;
			}
			CX3en5ousDe = value;
			xfNenHYpZKe("SelectedRoundFactor");
			xfNenHYpZKe("SelectedRoundFactorText");
			bUqenUN0rw6();
			SKxenTKXQxQ();
		}
	}

	public string SelectedRoundFactorText
	{
		get
		{
			return CX3en5ousDe.ToString();
		}
		set
		{
			if (int.TryParse(value, out var result) && result >= 1 && CX3en5ousDe != result)
			{
				CX3en5ousDe = result;
				xfNenHYpZKe("SelectedRoundFactorText");
				xfNenHYpZKe("SelectedRoundFactor");
				bUqenUN0rw6();
				SKxenTKXQxQ();
			}
		}
	}

	public ObservableCollection<int> RoundFactors
	{
		[CompilerGenerated]
		get
		{
			return xQOenuNYWae;
		}
	}

	public string SaveSvgDirectory
	{
		get
		{
			return Aoxen1IWBMs;
		}
		set
		{
			Aoxen1IWBMs = value;
			xfNenHYpZKe("SaveSvgDirectory");
		}
	}

	public string StatusMessage
	{
		get
		{
			return hcPen7o5pOa;
		}
		set
		{
			hcPen7o5pOa = value;
			xfNenHYpZKe("StatusMessage");
		}
	}

	public double RowHeight
	{
		get
		{
			return ag2enOcTZ9q;
		}
		set
		{
			if (value < 40.0)
			{
				value = 40.0;
			}
			ag2enOcTZ9q = value;
			xfNenHYpZKe("RowHeight");
			bUqenUN0rw6();
			SKxenTKXQxQ();
		}
	}

	public ObservableCollection<RebarImageItem> PreviewGroups
	{
		[CompilerGenerated]
		get
		{
			return saoenq0Hoyd;
		}
	}

	public ICommand SelectFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return NGVeng6xeFp;
		}
	}

	public ICommand ScanPreviewCommand
	{
		[CompilerGenerated]
		get
		{
			return hXsenaF8aDb;
		}
	}

	public ICommand DeleteOldImagesCommand
	{
		[CompilerGenerated]
		get
		{
			return a8PenKu6qN2;
		}
	}

	public ICommand RunUpdateCommand
	{
		[CompilerGenerated]
		get
		{
			return LoMenEiVYvp;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return pNlen4HIbif;
		}
	}

	public ICommand SelectLineColorCommand
	{
		[CompilerGenerated]
		get
		{
			return kvqenosM1tl;
		}
	}

	public ICommand SelectTextColorCommand
	{
		[CompilerGenerated]
		get
		{
			return uXnenkg4VSj;
		}
	}

	public ICommand SelectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return kmIenA70Bv2;
		}
	}

	public ICommand DeselectAllCommand
	{
		[CompilerGenerated]
		get
		{
			return W1FenF9GSqK;
		}
	}

	public ICommand SelectNeedsUpdateCommand
	{
		[CompilerGenerated]
		get
		{
			return SvTenYAnZY7;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void xfNenHYpZKe([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private void bUqenUN0rw6()
	{
		foreach (RebarImageItem previewGroup in PreviewGroups)
		{
			if (previewGroup.RepresentativeRebar != null)
			{
				DrawingGroup drawingGroup = RebarImageRebarShapeImageRenderer.TIteV21PA40(previewGroup.RepresentativeRebar, ImageWidth, ImageHeight, StrokeWidth, FontSize, SelectedLineColor, "#FFFFFF", IncludeHooks, bool_1: false, SelectedRoundFactor);
				previewGroup.ShapeImage = ((drawingGroup != null) ? new DrawingImage(drawingGroup) : null);
			}
		}
	}

	public RebarImageViewModel(UIApplication uiapplication_0, RebarImageEventHandler rtjVO9eVbSGCYJBUvY08_1, ExternalEvent externalEvent_1)
	{
		taVenRyjiAe = uiapplication_0;
		shRenJGH8gq = uiapplication_0.ActiveUIDocument.Document;
		n5HenDRIxLy = rtjVO9eVbSGCYJBUvY08_1;
		gr6enbOmDx5 = externalEvent_1;
		I4cenvBAW41 = Dispatcher.CurrentDispatcher;
		El3eneGBtgr();
		string saveSvgDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Rebar_SVG_Exports");
		SaveSvgDirectory = saveSvgDirectory;
		Q5Zen3iJBn0();
		NGVeng6xeFp = new RebarImageRelayCommand(ttHenlQf0F5);
		hXsenaF8aDb = new RebarImageRelayCommand(NrRenMIl0EH);
		a8PenKu6qN2 = new RebarImageRelayCommand(rGeencdxk2P);
		LoMenEiVYvp = new RebarImageRelayCommand(VFJenx0Fjsx, q3Xen9F7X8I);
		pNlen4HIbif = new RebarImageRelayCommand(s1EenmEyxMn);
		kvqenosM1tl = new RebarImageRelayCommand(GdRenjwWsK4);
		uXnenkg4VSj = new RebarImageRelayCommand(AYDenNGJMtZ);
		kmIenA70Bv2 = new RebarImageRelayCommand(aCBenL2ZCvR);
		W1FenF9GSqK = new RebarImageRelayCommand(g6wenCNor1g);
		SvTenYAnZY7 = new RebarImageRelayCommand(WbbenirvU57);
	}

	private void aCBenL2ZCvR(object object_1)
	{
		foreach (RebarImageItem previewGroup in PreviewGroups)
		{
			previewGroup.IsSelected = true;
		}
	}

	private void g6wenCNor1g(object object_1)
	{
		foreach (RebarImageItem previewGroup in PreviewGroups)
		{
			previewGroup.IsSelected = false;
		}
	}

	private void WbbenirvU57(object object_1)
	{
		foreach (RebarImageItem previewGroup in PreviewGroups)
		{
			previewGroup.IsSelected = previewGroup.Status == "Cần cập nhật";
		}
	}

	private void El3eneGBtgr()
	{
		Partitions.Clear();
		Partitions.Add("Tất cả");
		Partitions.Add("Chưa gán Partition");
		try
		{
			foreach (string item in (from s in (from s in new FilteredElementCollector(shRenJGH8gq).OfClass(typeof(Rebar)).Cast<Rebar>().Select((Rebar r) =>
					{
						Parameter parameter = r.LookupParameter("Partition");
						object obj2;
						if (parameter == null)
						{
							obj2 = null;
						}
						else
						{
							obj2 = parameter.AsString();
							if (obj2 != null)
							{
								goto IL_0021;
							}
						}
						obj2 = "";
						goto IL_0021;
						IL_0021:
						return (string)obj2;
					})
					where !string.IsNullOrEmpty(s)
					select s).Distinct()
				orderby s
				select s).ToList())
			{
				Partitions.Add(item);
			}
		}
		catch
		{
		}
	}

	private void ttHenlQf0F5(object object_1)
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = "Chọn thư mục lưu tệp SVG và PNG";
		folderBrowserDialog.SelectedPath = ((!Directory.Exists(SaveSvgDirectory)) ? Environment.GetFolderPath(Environment.SpecialFolder.Personal) : SaveSvgDirectory);
		if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
		{
			SaveSvgDirectory = folderBrowserDialog.SelectedPath;
			SKxenTKXQxQ();
		}
	}

	private void NrRenMIl0EH(object object_1)
	{
		try
		{
			StatusMessage = "Đang quét cốt thép trong dự án...";
			PreviewGroups.Clear();
			List<Rebar> list = RebarImageRebarShapeImageRenderer.HleeVS9JQN5(shRenJGH8gq, taVenRyjiAe.ActiveUIDocument, Scope, SelectedCategory, SelectedPartition, HostMarkFilter, ParamNameFilter, ParamValueFilter);
			if (list.Count == 0)
			{
				StatusMessage = "Không tìm thấy thanh thép nào thỏa mãn bộ lọc!";
				return;
			}
			var list2 = (from g in list.GroupBy((Rebar rebar_0) =>
				{
					Parameter parameter4 = rebar_0.LookupParameter("Partition");
					string text4 = ((parameter4 == null) ? "" : parameter4.AsString());
					if (string.IsNullOrEmpty(text4))
					{
						text4 = "Chưa gán";
					}
					string value2 = "";
					try
					{
						ElementId hostId = rebar_0.GetHostId();
						if (hostId != ElementId.InvalidElementId)
						{
							Element element = shRenJGH8gq.GetElement(hostId);
							if (element != null)
							{
								Parameter parameter5 = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
								if (parameter5 == null || !parameter5.HasValue)
								{
									Parameter parameter6 = element.LookupParameter("Mark");
									value2 = ((parameter6 != null && parameter6.HasValue) ? parameter6.AsString() : element.Name);
								}
								else
								{
									value2 = parameter5.AsString();
								}
							}
						}
					}
					catch
					{
					}
					if (string.IsNullOrEmpty(value2))
					{
						value2 = "Chưa gán";
					}
					Parameter parameter7 = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_NUMBER);
					object obj3;
					if (parameter7 != null)
					{
						obj3 = parameter7.AsString();
						if (obj3 != null)
						{
							goto IL_00fc;
						}
					}
					else
					{
						obj3 = null;
					}
					obj3 = "0";
					goto IL_00fc;
					IL_00fc:
					string rebarNumber = (string)obj3;
					string signature2 = RebarImageRebarShapeImageRenderer.T8heVrrnjU2(rebar_0, StrokeWidth, FontSize, SelectedLineColor, SelectedTextColor, IncludeHooks);
					return new
					{
						PartitionName = text4,
						RebarNumber = rebarNumber,
						Signature = signature2
					};
				})
				orderby g.Key.PartitionName, (!int.TryParse(g.Key.RebarNumber, out var result)) ? 99999 : result
				select g).ToList();
			int num = 0;
			string text = null;
			foreach (var item in list2)
			{
				string signature = item.Key.Signature;
				List<Rebar> list3 = item.ToList();
				Rebar rebar = list3.First();
				List<string> list4 = new List<string>();
				string[] array = new string[12]
				{
					"A", "B", "C", "D", "E", "F", "G", "H", "J", "K",
					"O", "R"
				};
				foreach (string text2 in array)
				{
					Parameter parameter = rebar.LookupParameter(text2);
					if (parameter != null && parameter.HasValue)
					{
						double num3 = Math.Round(parameter.AsDouble() * 304.8);
						if (num3 > 1.0)
						{
							list4.Add($"{text2}={num3}");
						}
					}
				}
				Parameter parameter2 = ((Element)rebar).get_Parameter(BuiltInParameter.REBAR_BAR_DIAMETER);
				object obj;
				if (parameter2 == null)
				{
					obj = null;
				}
				else
				{
					obj = parameter2.AsValueString();
					if (obj != null)
					{
						goto IL_03db;
					}
				}
				obj = "";
				goto IL_03db;
				IL_03db:
				string diameter = (string)obj;
				string text3 = "Cần cập nhật";
				Parameter parameter3 = ((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_IMAGE);
				if (parameter3 != null && parameter3.HasValue)
				{
					ElementId id = parameter3.AsElementId();
					if (shRenJGH8gq.GetElement(id) is ImageType imageType)
					{
						string value = RebarImageRebarShapeImageRenderer.OT2eVwVXDGj($"{signature}_{StrokeWidth}_{FontSize}_{SelectedLineColor}_{SelectedTextColor}_{IncludeHooks}_{SelectedRoundFactor}_{ImageWidth}_{ImageHeight}");
						if (imageType.Name.Contains(value))
						{
							text3 = "Đã đồng bộ";
						}
					}
				}
				if (item.Key.PartitionName != text)
				{
					num++;
					text = item.Key.PartitionName;
				}
				DrawingGroup drawingGroup = RebarImageRebarShapeImageRenderer.TIteV21PA40(rebar, ImageWidth, ImageHeight, StrokeWidth, FontSize, SelectedLineColor, "#FFFFFF", IncludeHooks, bool_1: false, SelectedRoundFactor);
				ImageSource shapeImage = ((drawingGroup != null) ? new DrawingImage(drawingGroup) : null);
				PreviewGroups.Add(new RebarImageItem
				{
					IsSelected = (text3 == "Cần cập nhật"),
					PartitionName = item.Key.PartitionName,
					HostMark = "",
					RebarNumber = item.Key.RebarNumber,
					Diameter = diameter,
					ShapeImage = shapeImage,
					KichThuoc = string.Join(", ", list4),
					Quantity = list3.Sum((Rebar r) => r.Quantity),
					Status = text3,
					RowColor = ((num % 2 != 0) ? "Transparent" : "#15FFFFFF"),
					RepresentativeRebar = rebar,
					Signature = signature,
					Rebars = list3
				});
			}
			StatusMessage = $"Đã tìm thấy {list.Count} thanh thép, phân loại thành {PreviewGroups.Count} tổ hợp hình dạng.";
			SKxenTKXQxQ();
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi khi quét: " + ex.Message;
		}
	}

	private bool q3Xen9F7X8I(object object_1)
	{
		if (PreviewGroups.Count > 0)
		{
			return PreviewGroups.Any((RebarImageItem x) => x.IsSelected);
		}
		return false;
	}

	private void VFJenx0Fjsx(object object_1)
	{
		if (!string.IsNullOrWhiteSpace(SaveSvgDirectory))
		{
			try
			{
				if (!Directory.Exists(SaveSvgDirectory))
				{
					Directory.CreateDirectory(SaveSvgDirectory);
				}
			}
			catch (Exception ex)
			{
				System.Windows.MessageBox.Show("Lỗi tạo thư mục lưu trữ: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
				StatusMessage = "Lỗi tạo thư mục lưu trữ: " + ex.Message;
				return;
			}
			StatusMessage = "Đang chạy cập nhật hình dạng thép vào Revit...";
			n5HenDRIxLy.ActionToRun = (UIApplication uiapplication_0) =>
			{
				Document document = uiapplication_0.ActiveUIDocument.Document;
				int qZcRA2Oi76W = 0;
				int oGsRAfpkc62 = 0;
				List<string> bgSRAI0rJEh = new List<string>();
				try
				{
					List<RebarImageItem> list = PreviewGroups.Where((RebarImageItem g) => g.IsSelected).ToList();
					using Transaction transaction = new Transaction(document, "HT: Gán ảnh Rebar");
					transaction.Start();
					Dictionary<string, ElementId> dictionary = (from ImageType it in new FilteredElementCollector(document).OfClass(typeof(ImageType))
						group it by it.Name.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? it.Name.Substring(0, it.Name.Length - 4) : it.Name).ToDictionary((IGrouping<string, ImageType> g) => g.Key, (IGrouping<string, ImageType> g) => g.First().Id);
					Dictionary<string, ElementId> dictionary2 = new Dictionary<string, ElementId>();
					foreach (RebarImageItem item in list)
					{
						string signature = item.Signature;
						string text = RebarImageRebarShapeImageRenderer.OT2eVwVXDGj($"{signature}_{StrokeWidth}_{FontSize}_{SelectedLineColor}_{SelectedTextColor}_{IncludeHooks}_{SelectedRoundFactor}_{ImageWidth}_{ImageHeight}");
						string text2 = ((!(document.GetElement(item.RepresentativeRebar.GetShapeId()) is RebarShape rebarShape)) ? "UnknownShape" : rebarShape.Name);
						string text3 = "HT_Rebar_" + text2 + "_" + text;
						ElementId elementId = ElementId.InvalidElementId;
						ElementId value2;
						if (dictionary2.TryGetValue(text3, out var value))
						{
							elementId = value;
						}
						else if (!dictionary.TryGetValue(text3, out value2))
						{
							try
							{
								string text4 = Path.Combine(SaveSvgDirectory, text3 + ".svg");
								string text5 = Path.Combine(SaveSvgDirectory, text3 + ".png");
								RebarImageRebarShapeImageRenderer.q5OeVy5KKnT(item.RepresentativeRebar, text4, StrokeWidth, FontSize, SelectedLineColor, SelectedTextColor, IncludeHooks, SelectedRoundFactor, ImageWidth, ImageHeight);
								RebarImageRebarShapeImageRenderer.okSeVf6Mp7E(item.RepresentativeRebar, text5, StrokeWidth, FontSize, SelectedLineColor, SelectedTextColor, IncludeHooks, SelectedRoundFactor, ImageWidth, ImageHeight);
								if (File.Exists(text5))
								{
									elementId = RebarImageRebarShapeImageRenderer.JCXeVWYNfyU(document, text5);
									if (elementId != ElementId.InvalidElementId)
									{
										dictionary2[text3] = elementId;
									}
								}
								if (File.Exists(text4))
								{
									File.Delete(text4);
								}
							}
							catch (Exception ex2)
							{
								int num = oGsRAfpkc62;
								oGsRAfpkc62 = num + 1;
								bgSRAI0rJEh.Add("Nhóm " + item.RebarNumber + ": " + ex2.Message);
								continue;
							}
						}
						else
						{
							elementId = value2;
							dictionary2[text3] = value2;
							try
							{
								string text6 = Path.Combine(SaveSvgDirectory, text3 + ".svg");
								string text7 = Path.Combine(SaveSvgDirectory, text3 + ".png");
								RebarImageRebarShapeImageRenderer.q5OeVy5KKnT(item.RepresentativeRebar, text6, StrokeWidth, FontSize, SelectedLineColor, SelectedTextColor, IncludeHooks, SelectedRoundFactor, ImageWidth, ImageHeight);
								RebarImageRebarShapeImageRenderer.okSeVf6Mp7E(item.RepresentativeRebar, text7, StrokeWidth, FontSize, SelectedLineColor, SelectedTextColor, IncludeHooks, SelectedRoundFactor, ImageWidth, ImageHeight);
								if (document.GetElement(value2) is ImageType imageType && File.Exists(text7))
								{
									imageType.ReloadFrom(new ImageTypeOptions(text7, useRelativePath: false, ImageTypeSource.Import));
								}
								if (File.Exists(text6))
								{
									File.Delete(text6);
								}
							}
							catch (Exception ex3)
							{
								int num = oGsRAfpkc62;
								oGsRAfpkc62 = num + 1;
								bgSRAI0rJEh.Add("Cập nhật ảnh cho nhóm " + item.RebarNumber + " từ đường dẫn mới thất bại: " + ex3.Message);
							}
						}
						if (elementId != ElementId.InvalidElementId)
						{
							foreach (Rebar rebar in item.Rebars)
							{
								try
								{
									Parameter parameter = ((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_IMAGE) ?? throw new Exception("Tham số ALL_MODEL_IMAGE (Ảnh) không tồn tại trên Rebar instance.");
									if (parameter.IsReadOnly)
									{
										throw new Exception("Tham số ALL_MODEL_IMAGE (Ảnh) đang bị khóa (ReadOnly).");
									}
									parameter.Set(elementId);
									int num = qZcRA2Oi76W;
									qZcRA2Oi76W = num + 1;
								}
								catch (Exception ex4)
								{
									int num = oGsRAfpkc62;
									oGsRAfpkc62 = num + 1;
									bgSRAI0rJEh.Add($"Gán thép ID {rebar.Id.bqynAg4Pog4()} trong nhóm {item.RebarNumber}: {ex4.Message}");
								}
							}
						}
					}
					int EFoRAWsGggS = RebarImageRebarShapeImageRenderer.IrUeV56ebwq(document);
					transaction.Commit();
					I4cenvBAW41.Invoke((Action)(() =>
					{
						string text8 = $"Đã cập nhật gán ảnh cho {qZcRA2Oi76W} thanh thép thành công! (Dọn dẹp {EFoRAWsGggS} ảnh thừa).";
						if (oGsRAfpkc62 > 0)
						{
							text8 = text8 + $"\n\nCó {oGsRAfpkc62} lỗi xảy ra:\n" + string.Join("\n", bgSRAI0rJEh.Distinct().Take(5));
							System.Windows.MessageBox.Show(text8, "Kết quả cập nhật", MessageBoxButton.OK, MessageBoxImage.Exclamation);
						}
						else
						{
							System.Windows.MessageBox.Show(text8, "Kết quả cập nhật", MessageBoxButton.OK, MessageBoxImage.Asterisk);
						}
						StatusMessage = text8;
						NrRenMIl0EH(null);
					}));
				}
				catch (Exception ex5)
				{
					Exception ex6 = ex5;
					Exception ex7 = ex6;
					I4cenvBAW41.Invoke((Action)(() =>
					{
						StatusMessage = "Lỗi khi thực thi: " + ex7.Message;
					}));
				}
			};
			gr6enbOmDx5.Raise();
		}
		else
		{
			System.Windows.MessageBox.Show("Vui lòng chọn thư mục lưu trữ trước khi chạy cập nhật!", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void s1EenmEyxMn(object object_1)
	{
		if (object_1 is Window window)
		{
			window.Close();
		}
	}

	private void GdRenjwWsK4(object object_1)
	{
		try
		{
			using ColorDialog colorDialog = new ColorDialog();
			colorDialog.FullOpen = true;
			try
			{
				System.Windows.Media.Color color = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(SelectedLineColor);
				colorDialog.Color = System.Drawing.Color.FromArgb(color.A, color.R, color.G, color.B);
			}
			catch
			{
			}
			if (colorDialog.ShowDialog() == DialogResult.OK)
			{
				System.Drawing.Color color2 = colorDialog.Color;
				SelectedLineColor = $"#{color2.R:X2}{color2.G:X2}{color2.B:X2}";
			}
		}
		catch
		{
		}
	}

	private void AYDenNGJMtZ(object object_1)
	{
		try
		{
			using ColorDialog colorDialog = new ColorDialog();
			colorDialog.FullOpen = true;
			try
			{
				System.Windows.Media.Color color = (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(SelectedTextColor);
				colorDialog.Color = System.Drawing.Color.FromArgb(color.A, color.R, color.G, color.B);
			}
			catch
			{
			}
			if (colorDialog.ShowDialog() == DialogResult.OK)
			{
				System.Drawing.Color color2 = colorDialog.Color;
				SelectedTextColor = $"#{color2.R:X2}{color2.G:X2}{color2.B:X2}";
			}
		}
		catch
		{
		}
	}

	private void rGeencdxk2P(object object_1)
	{
		try
		{
			List<RebarImageItem> kAbRAOQkvkR = PreviewGroups.Where((RebarImageItem g) => g.IsSelected).ToList();
			if (kAbRAOQkvkR.Count == 0)
			{
				StatusMessage = "Vui lòng chọn ít nhất một tổ hợp hình dạng thép để xóa ảnh!";
				return;
			}
			StatusMessage = "Đang thực hiện xóa ảnh hình dạng của các thanh thép được chọn...";
			n5HenDRIxLy.ActionToRun = (UIApplication app) =>
			{
				Document document = app.ActiveUIDocument.Document;
				int wHYRAqQpZHk = 0;
				try
				{
					using Transaction transaction = new Transaction(document, "HT: Xóa ảnh Rebar");
					transaction.Start();
					foreach (RebarImageItem item in kAbRAOQkvkR)
					{
						foreach (Rebar rebar in item.Rebars)
						{
							Parameter parameter = ((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_IMAGE);
							if (parameter != null && !parameter.IsReadOnly && parameter.HasValue)
							{
								parameter.Set(ElementId.InvalidElementId);
								int num = wHYRAqQpZHk;
								wHYRAqQpZHk = num + 1;
							}
						}
						try
						{
							string signature = item.Signature;
							string text = RebarImageRebarShapeImageRenderer.OT2eVwVXDGj($"{signature}_{StrokeWidth}_{FontSize}_{SelectedLineColor}_{SelectedTextColor}_{IncludeHooks}_{SelectedRoundFactor}_{ImageWidth}_{ImageHeight}");
							string text2 = ((!(document.GetElement(item.RepresentativeRebar.GetShapeId()) is RebarShape rebarShape)) ? "UnknownShape" : rebarShape.Name);
							string text3 = "HT_Rebar_" + text2 + "_" + text;
							string path = Path.Combine(SaveSvgDirectory, text3 + ".svg");
							string path2 = Path.Combine(SaveSvgDirectory, text3 + ".png");
							if (File.Exists(path))
							{
								File.Delete(path);
							}
							if (File.Exists(path2))
							{
								File.Delete(path2);
							}
						}
						catch
						{
						}
					}
					int GrpRAKh8MJE = RebarImageRebarShapeImageRenderer.IrUeV56ebwq(document);
					transaction.Commit();
					I4cenvBAW41.Invoke((Action)(() =>
					{
						StatusMessage = $"Đã xóa ảnh hình dạng của {wHYRAqQpZHk} thanh thép thành công! (Dọn dẹp {GrpRAKh8MJE} ảnh thừa).";
						NrRenMIl0EH(null);
					}));
				}
				catch (Exception ex2)
				{
					Exception ex3 = ex2;
					Exception ex4 = ex3;
					I4cenvBAW41.Invoke((Action)(() =>
					{
						StatusMessage = "Lỗi khi thực thi xóa: " + ex4.Message;
					}));
				}
			};
			gr6enbOmDx5.Raise();
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi khi chuẩn bị xóa: " + ex.Message;
		}
	}

	private void SKxenTKXQxQ()
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "RebarImage");
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string path = Path.Combine(text, "config.json");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("{");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
			handler.AppendLiteral("  \"StrokeWidth\": ");
			handler.AppendFormatted(StrokeWidth, "F1");
			handler.AppendLiteral(",");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(15, 1, stringBuilder2);
			handler.AppendLiteral("  \"FontSize\": ");
			handler.AppendFormatted(FontSize, "F1");
			handler.AppendLiteral(",");
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(17, 1, stringBuilder2);
			handler.AppendLiteral("  \"ImageWidth\": ");
			handler.AppendFormatted(ImageWidth, "F1");
			handler.AppendLiteral(",");
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(18, 1, stringBuilder2);
			handler.AppendLiteral("  \"ImageHeight\": ");
			handler.AppendFormatted(ImageHeight, "F1");
			handler.AppendLiteral(",");
			stringBuilder6.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
			handler.AppendLiteral("  \"SelectedLineColor\": \"");
			handler.AppendFormatted(SelectedLineColor);
			handler.AppendLiteral("\",");
			stringBuilder7.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder8 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
			handler.AppendLiteral("  \"SelectedTextColor\": \"");
			handler.AppendFormatted(SelectedTextColor);
			handler.AppendLiteral("\",");
			stringBuilder8.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder9 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(19, 1, stringBuilder2);
			handler.AppendLiteral("  \"IncludeHooks\": ");
			handler.AppendFormatted((!IncludeHooks) ? "false" : "true");
			handler.AppendLiteral(",");
			stringBuilder9.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder10 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
			handler.AppendLiteral("  \"RowHeight\": ");
			handler.AppendFormatted(RowHeight, "F1");
			handler.AppendLiteral(",");
			stringBuilder10.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder11 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(26, 1, stringBuilder2);
			handler.AppendLiteral("  \"SelectedRoundFactor\": ");
			handler.AppendFormatted(SelectedRoundFactor);
			handler.AppendLiteral(",");
			stringBuilder11.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder12 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(24, 1, stringBuilder2);
			handler.AppendLiteral("  \"SaveSvgDirectory\": \"");
			handler.AppendFormatted(SaveSvgDirectory.Replace("\\", "\\\\"));
			handler.AppendLiteral("\"");
			stringBuilder12.AppendLine(ref handler);
			stringBuilder.AppendLine("}");
			File.WriteAllText(path, stringBuilder.ToString(), Encoding.UTF8);
		}
		catch
		{
		}
	}

	private void Q5Zen3iJBn0()
	{
		try
		{
			string path = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "RebarImage"), "config.json");
			if (!File.Exists(path))
			{
				return;
			}
			string[] array = File.ReadAllText(path).Split('\n');
			foreach (string text in array)
			{
				int num = text.IndexOf(':');
				if (num <= 0)
				{
					continue;
				}
				string text2 = text.Substring(0, num).Trim(' ', '"', ',');
				string text3 = text.Substring(num + 1).Trim(' ', '"', ',', '\r');
				switch (text2)
				{
				case "StrokeWidth":
					StrokeWidth = double.Parse(text3);
					break;
				case "SaveSvgDirectory":
				{
					string text4 = text3.Replace("\\\\", "\\");
					if (!string.IsNullOrWhiteSpace(text4))
					{
						SaveSvgDirectory = text4;
					}
					break;
				}
				case "RowHeight":
					RowHeight = double.Parse(text3);
					break;
				case "SelectedTextColor":
					SelectedTextColor = text3;
					break;
				case "ImageHeight":
					ImageHeight = double.Parse(text3);
					break;
				case "IncludeHooks":
					IncludeHooks = bool.Parse(text3);
					break;
				case "ImageWidth":
					ImageWidth = double.Parse(text3);
					break;
				case "FontSize":
					FontSize = double.Parse(text3);
					break;
				case "SelectedLineColor":
					SelectedLineColor = text3;
					break;
				case "SelectedRoundFactor":
					SelectedRoundFactor = int.Parse(text3);
					break;
				}
			}
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private dynamic opOenZuK6lF(Rebar rebar_0)
	{
		Parameter parameter = rebar_0.LookupParameter("Partition");
		string text = ((parameter == null) ? "" : parameter.AsString());
		if (string.IsNullOrEmpty(text))
		{
			text = "Chưa gán";
		}
		string value = "";
		try
		{
			ElementId hostId = rebar_0.GetHostId();
			if (hostId != ElementId.InvalidElementId)
			{
				Element element = shRenJGH8gq.GetElement(hostId);
				if (element != null)
				{
					Parameter parameter2 = element.get_Parameter(BuiltInParameter.DOOR_NUMBER);
					if (parameter2 == null || !parameter2.HasValue)
					{
						Parameter parameter3 = element.LookupParameter("Mark");
						value = ((parameter3 != null && parameter3.HasValue) ? parameter3.AsString() : element.Name);
					}
					else
					{
						value = parameter2.AsString();
					}
				}
			}
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(value))
		{
			value = "Chưa gán";
		}
		Parameter parameter4 = ((Element)rebar_0).get_Parameter(BuiltInParameter.REBAR_NUMBER);
		object obj2;
		if (parameter4 != null)
		{
			obj2 = parameter4.AsString();
			if (obj2 != null)
			{
				goto IL_00fc;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "0";
		goto IL_00fc;
		IL_00fc:
		string rebarNumber = (string)obj2;
		string signature = RebarImageRebarShapeImageRenderer.T8heVrrnjU2(rebar_0, StrokeWidth, FontSize, SelectedLineColor, SelectedTextColor, IncludeHooks);
		return new
		{
			PartitionName = text,
			RebarNumber = rebarNumber,
			Signature = signature
		};
	}

	[CompilerGenerated]
	private void V0penPFVGjF(UIApplication uiapplication_0)
	{
		Document document = uiapplication_0.ActiveUIDocument.Document;
		int qZcRA2Oi76W = 0;
		int oGsRAfpkc62 = 0;
		List<string> bgSRAI0rJEh = new List<string>();
		try
		{
			List<RebarImageItem> list = PreviewGroups.Where((RebarImageItem g) => g.IsSelected).ToList();
			using Transaction transaction = new Transaction(document, "HT: Gán ảnh Rebar");
			transaction.Start();
			Dictionary<string, ElementId> dictionary = (from ImageType it in new FilteredElementCollector(document).OfClass(typeof(ImageType))
				group it by it.Name.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ? it.Name.Substring(0, it.Name.Length - 4) : it.Name).ToDictionary((IGrouping<string, ImageType> g) => g.Key, (IGrouping<string, ImageType> g) => g.First().Id);
			Dictionary<string, ElementId> dictionary2 = new Dictionary<string, ElementId>();
			foreach (RebarImageItem item in list)
			{
				string signature = item.Signature;
				string text = RebarImageRebarShapeImageRenderer.OT2eVwVXDGj($"{signature}_{StrokeWidth}_{FontSize}_{SelectedLineColor}_{SelectedTextColor}_{IncludeHooks}_{SelectedRoundFactor}_{ImageWidth}_{ImageHeight}");
				string text2 = ((!(document.GetElement(item.RepresentativeRebar.GetShapeId()) is RebarShape rebarShape)) ? "UnknownShape" : rebarShape.Name);
				string text3 = "HT_Rebar_" + text2 + "_" + text;
				ElementId elementId = ElementId.InvalidElementId;
				ElementId value2;
				if (dictionary2.TryGetValue(text3, out var value))
				{
					elementId = value;
				}
				else if (!dictionary.TryGetValue(text3, out value2))
				{
					try
					{
						string text4 = Path.Combine(SaveSvgDirectory, text3 + ".svg");
						string text5 = Path.Combine(SaveSvgDirectory, text3 + ".png");
						RebarImageRebarShapeImageRenderer.q5OeVy5KKnT(item.RepresentativeRebar, text4, StrokeWidth, FontSize, SelectedLineColor, SelectedTextColor, IncludeHooks, SelectedRoundFactor, ImageWidth, ImageHeight);
						RebarImageRebarShapeImageRenderer.okSeVf6Mp7E(item.RepresentativeRebar, text5, StrokeWidth, FontSize, SelectedLineColor, SelectedTextColor, IncludeHooks, SelectedRoundFactor, ImageWidth, ImageHeight);
						if (File.Exists(text5))
						{
							elementId = RebarImageRebarShapeImageRenderer.JCXeVWYNfyU(document, text5);
							if (elementId != ElementId.InvalidElementId)
							{
								dictionary2[text3] = elementId;
							}
						}
						if (File.Exists(text4))
						{
							File.Delete(text4);
						}
					}
					catch (Exception ex)
					{
						int num = oGsRAfpkc62;
						oGsRAfpkc62 = num + 1;
						bgSRAI0rJEh.Add("Nhóm " + item.RebarNumber + ": " + ex.Message);
						continue;
					}
				}
				else
				{
					elementId = value2;
					dictionary2[text3] = value2;
					try
					{
						string text6 = Path.Combine(SaveSvgDirectory, text3 + ".svg");
						string text7 = Path.Combine(SaveSvgDirectory, text3 + ".png");
						RebarImageRebarShapeImageRenderer.q5OeVy5KKnT(item.RepresentativeRebar, text6, StrokeWidth, FontSize, SelectedLineColor, SelectedTextColor, IncludeHooks, SelectedRoundFactor, ImageWidth, ImageHeight);
						RebarImageRebarShapeImageRenderer.okSeVf6Mp7E(item.RepresentativeRebar, text7, StrokeWidth, FontSize, SelectedLineColor, SelectedTextColor, IncludeHooks, SelectedRoundFactor, ImageWidth, ImageHeight);
						if (document.GetElement(value2) is ImageType imageType && File.Exists(text7))
						{
							imageType.ReloadFrom(new ImageTypeOptions(text7, useRelativePath: false, ImageTypeSource.Import));
						}
						if (File.Exists(text6))
						{
							File.Delete(text6);
						}
					}
					catch (Exception ex2)
					{
						int num = oGsRAfpkc62;
						oGsRAfpkc62 = num + 1;
						bgSRAI0rJEh.Add("Cập nhật ảnh cho nhóm " + item.RebarNumber + " từ đường dẫn mới thất bại: " + ex2.Message);
					}
				}
				if (!(elementId != ElementId.InvalidElementId))
				{
					continue;
				}
				foreach (Rebar rebar in item.Rebars)
				{
					try
					{
						Parameter parameter = ((Element)rebar).get_Parameter(BuiltInParameter.ALL_MODEL_IMAGE) ?? throw new Exception("Tham số ALL_MODEL_IMAGE (Ảnh) không tồn tại trên Rebar instance.");
						if (parameter.IsReadOnly)
						{
							throw new Exception("Tham số ALL_MODEL_IMAGE (Ảnh) đang bị khóa (ReadOnly).");
						}
						parameter.Set(elementId);
						int num = qZcRA2Oi76W;
						qZcRA2Oi76W = num + 1;
					}
					catch (Exception ex3)
					{
						int num = oGsRAfpkc62;
						oGsRAfpkc62 = num + 1;
						bgSRAI0rJEh.Add($"Gán thép ID {rebar.Id.bqynAg4Pog4()} trong nhóm {item.RebarNumber}: {ex3.Message}");
					}
				}
			}
			int EFoRAWsGggS = RebarImageRebarShapeImageRenderer.IrUeV56ebwq(document);
			transaction.Commit();
			I4cenvBAW41.Invoke((Action)(() =>
			{
				string text8 = $"Đã cập nhật gán ảnh cho {qZcRA2Oi76W} thanh thép thành công! (Dọn dẹp {EFoRAWsGggS} ảnh thừa).";
				if (oGsRAfpkc62 > 0)
				{
					text8 = text8 + $"\n\nCó {oGsRAfpkc62} lỗi xảy ra:\n" + string.Join("\n", bgSRAI0rJEh.Distinct().Take(5));
					System.Windows.MessageBox.Show(text8, "Kết quả cập nhật", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
				else
				{
					System.Windows.MessageBox.Show(text8, "Kết quả cập nhật", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				StatusMessage = text8;
				NrRenMIl0EH(null);
			}));
		}
		catch (Exception ex4)
		{
			Exception ex5 = ex4;
			Exception ex6 = ex5;
			I4cenvBAW41.Invoke((Action)(() =>
			{
				StatusMessage = "Lỗi khi thực thi: " + ex6.Message;
			}));
		}
	}

	internal static bool SsgAAwQe8OvNVcg6eCrs()
	{
		return RvTJPRQeWBOeEUOS7lkE == null;
	}
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.ViewModels;
using HtStructural.Addin.Features.Rebar.Beam.Main;
using HtStructural.Addin.Features.Rebar.Column.Main;

namespace HtStructural.Addin.Features.Rebar.Column.Marks;

using Parameter = Autodesk.Revit.DB.Parameter;

public class AssignColumnMarksViewModel : INotifyPropertyChanged
{
	private UIApplication qsFHuggOE6T;

	private Document Yn6Hua8lDQA;

	private UIDocument ee8HuKSqC57;

	private List<List<ColumnStack>> NHqHuEZ3yU5;

	private List<ElementId> RugHu4myWWU;

	private string jY8Huo07liQ = "C";

	private string lxMHukdZbpN = "1";

	private bool d4cHuAXgZpm;

	private string w53HuFfEdK4 = "CC";

	private string TBtHuYRGrvv = "1";

	[CompilerGenerated]
	private readonly List<string> X4EHudZDWA9 = new List<string> { "Trụ liên tục ➔ Trụ chính ➔ Trụ cấy", "Từ dưới lên trên (Theo cao độ chân)", "Theo số tầng giảm dần", "Theo tọa độ mặt bằng" };

	private int jgEHuptgnLl;

	[CompilerGenerated]
	private readonly List<string> P25HutCm23h = new List<string> { "Dưới lên trên (Y tăng dần)", "Trái qua phải (X tăng dần)", "Trên xuống dưới (Y giảm dần)" };

	private int ij7HuzOK80T;

	private bool merH1VOhkiv = true;

	[CompilerGenerated]
	private ObservableCollection<ColumnMarkPreviewItem> weLH1nnyy7D = new ObservableCollection<ColumnMarkPreviewItem>();

	private ColumnMarkPreviewItem d7pH1suXtAI;

	[CompilerGenerated]
	private ICommand owqH1HgwckY;

	[CompilerGenerated]
	private ICommand KZ1H1UnF1Gj;

	[CompilerGenerated]
	private ICommand LpKH1Lodc09;

	[CompilerGenerated]
	private ICommand kkQH1CyAP3B;

	[CompilerGenerated]
	private ICommand JJ4H1iXIFfw;

	private List<Element> s63H1eZW7Zm;

	internal static object ztmuUOwNx6hdaKip7tWx;

	public string Prefix
	{
		get
		{
			return jY8Huo07liQ;
		}
		set
		{
			jY8Huo07liQ = value;
			vAoHuQgrPt0("Prefix");
			XXfHuINmoA5();
		}
	}

	public string StartIndex
	{
		get
		{
			return lxMHukdZbpN;
		}
		set
		{
			lxMHukdZbpN = value;
			vAoHuQgrPt0("StartIndex");
			XXfHuINmoA5();
		}
	}

	public bool SeparatePlantedPrefix
	{
		get
		{
			return d4cHuAXgZpm;
		}
		set
		{
			d4cHuAXgZpm = value;
			vAoHuQgrPt0("SeparatePlantedPrefix");
			XXfHuINmoA5();
		}
	}

	public string PlantedPrefix
	{
		get
		{
			return w53HuFfEdK4;
		}
		set
		{
			w53HuFfEdK4 = value;
			vAoHuQgrPt0("PlantedPrefix");
			XXfHuINmoA5();
		}
	}

	public string PlantedStartIndex
	{
		get
		{
			return TBtHuYRGrvv;
		}
		set
		{
			TBtHuYRGrvv = value;
			vAoHuQgrPt0("PlantedStartIndex");
			XXfHuINmoA5();
		}
	}

	public List<string> PriorityOptions
	{
		[CompilerGenerated]
		get
		{
			return X4EHudZDWA9;
		}
	}

	public int PriorityIndex
	{
		get
		{
			return jgEHuptgnLl;
		}
		set
		{
			if (jgEHuptgnLl != value)
			{
				jgEHuptgnLl = value;
				vAoHuQgrPt0("PriorityIndex");
				uS6HurEQGMs();
			}
		}
	}

	public List<string> DirectionOptions
	{
		[CompilerGenerated]
		get
		{
			return P25HutCm23h;
		}
	}

	public int DirectionIndex
	{
		get
		{
			return ij7HuzOK80T;
		}
		set
		{
			if (ij7HuzOK80T != value)
			{
				ij7HuzOK80T = value;
				vAoHuQgrPt0("DirectionIndex");
				uS6HurEQGMs();
			}
		}
	}

	public bool IsColorize
	{
		get
		{
			return merH1VOhkiv;
		}
		set
		{
			merH1VOhkiv = value;
			vAoHuQgrPt0("IsColorize");
		}
	}

	public ObservableCollection<ColumnMarkPreviewItem> PreviewGroups
	{
		[CompilerGenerated]
		get
		{
			return weLH1nnyy7D;
		}
		[CompilerGenerated]
		set
		{
			weLH1nnyy7D = value;
		}
	}

	public ColumnMarkPreviewItem SelectedRow
	{
		get
		{
			return d7pH1suXtAI;
		}
		set
		{
			d7pH1suXtAI = value;
			vAoHuQgrPt0("SelectedRow");
		}
	}

	public ICommand ApplyCommand
	{
		[CompilerGenerated]
		get
		{
			return owqH1HgwckY;
		}
		[CompilerGenerated]
		set
		{
			owqH1HgwckY = value;
		}
	}

	public ICommand CloseCommand
	{
		[CompilerGenerated]
		get
		{
			return KZ1H1UnF1Gj;
		}
		[CompilerGenerated]
		set
		{
			KZ1H1UnF1Gj = value;
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return LpKH1Lodc09;
		}
		[CompilerGenerated]
		set
		{
			LpKH1Lodc09 = value;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return kkQH1CyAP3B;
		}
		[CompilerGenerated]
		set
		{
			kkQH1CyAP3B = value;
		}
	}

	public ICommand RefreshCommand
	{
		[CompilerGenerated]
		get
		{
			return JJ4H1iXIFfw;
		}
		[CompilerGenerated]
		set
		{
			JJ4H1iXIFfw = value;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void vAoHuQgrPt0([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public AssignColumnMarksViewModel(UIApplication uiapplication_1, List<ElementId> list_5 = null)
	{
		qsFHuggOE6T = uiapplication_1;
		ee8HuKSqC57 = uiapplication_1.ActiveUIDocument;
		Yn6Hua8lDQA = ee8HuKSqC57.Document;
		RugHu4myWWU = list_5;
		ApplyCommand = new BeamRelayCommand(ExecuteApply);
		CloseCommand = new BeamRelayCommand((object o) =>
		{
			(o as Window)?.Close();
		});
		MoveUpCommand = new BeamRelayCommand(xt2HuXa9YJ6, ub8Hu0su5WF);
		MoveDownCommand = new BeamRelayCommand(zqkHu2WK4cE, xrsHuf5wyQN);
		RefreshCommand = new BeamRelayCommand((object object_1) =>
		{
			uS6HurEQGMs();
		});
		C1BHu62WJCe();
	}

	private void C1BHu62WJCe()
	{
		try
		{
			s63H1eZW7Zm = YP8HuypwJEE();
			if (s63H1eZW7Zm != null && s63H1eZW7Zm.Count != 0)
			{
				uS6HurEQGMs();
			}
		}
		catch (Exception ex)
		{
			TaskDialog.Show("Error", "Error loading preview: " + ex.Message);
		}
	}

	private void uS6HurEQGMs()
	{
		if (s63H1eZW7Zm != null && s63H1eZW7Zm.Count != 0)
		{
			List<ColumnStack> list_ = vpUHu7E7fZo(s63H1eZW7Zm);
			list_ = e0XHu11w0dv(list_);
			NHqHuEZ3yU5 = VDEHuuuD6Lk(list_);
			XXfHuINmoA5();
		}
	}

	private void xt2HuXa9YJ6(object object_1)
	{
		if (SelectedRow == null || NHqHuEZ3yU5 == null)
		{
			return;
		}
		int num = PreviewGroups.IndexOf(SelectedRow);
		if (num > 0 && num < NHqHuEZ3yU5.Count)
		{
			List<ColumnStack> value = NHqHuEZ3yU5[num];
			NHqHuEZ3yU5[num] = NHqHuEZ3yU5[num - 1];
			NHqHuEZ3yU5[num - 1] = value;
			XXfHuINmoA5();
			if (num - 1 >= 0 && num - 1 < PreviewGroups.Count)
			{
				SelectedRow = PreviewGroups[num - 1];
			}
		}
	}

	private bool ub8Hu0su5WF(object object_1)
	{
		if (SelectedRow == null)
		{
			return false;
		}
		return PreviewGroups.IndexOf(SelectedRow) > 0;
	}

	private void zqkHu2WK4cE(object object_1)
	{
		if (SelectedRow == null || NHqHuEZ3yU5 == null)
		{
			return;
		}
		int num = PreviewGroups.IndexOf(SelectedRow);
		if (num >= 0 && num < NHqHuEZ3yU5.Count - 1)
		{
			List<ColumnStack> value = NHqHuEZ3yU5[num];
			NHqHuEZ3yU5[num] = NHqHuEZ3yU5[num + 1];
			NHqHuEZ3yU5[num + 1] = value;
			XXfHuINmoA5();
			if (num + 1 < PreviewGroups.Count)
			{
				SelectedRow = PreviewGroups[num + 1];
			}
		}
	}

	private bool xrsHuf5wyQN(object object_1)
	{
		if (SelectedRow != null)
		{
			return PreviewGroups.IndexOf(SelectedRow) < PreviewGroups.Count - 1;
		}
		return false;
	}

	private void XXfHuINmoA5()
	{
		if (NHqHuEZ3yU5 == null)
		{
			return;
		}
		PreviewGroups.Clear();
		int num = ((!int.TryParse(StartIndex, out var result)) ? 1 : result);
		int num2 = ((!int.TryParse(PlantedStartIndex, out var result2)) ? 1 : result2);
		foreach (List<ColumnStack> item in NHqHuEZ3yU5)
		{
			ColumnStack columnStack = item.First();
			string proposedMark;
			if (!SeparatePlantedPrefix || columnStack.Role != ColumnRole.Planted)
			{
				proposedMark = $"{Prefix}{num}";
				num++;
			}
			else
			{
				proposedMark = $"{PlantedPrefix}{num2}";
				num2++;
			}
			string description = $"{columnStack.Stories.Count} Tầng";
			List<string> values = columnStack.Stories.Select((ColumnStackStory s) => $"{s.Width:F0}x{s.Depth:F0}").Distinct().ToList();
			string section = string.Join(";", values);
			string roleText = columnStack.Role switch
			{
				ColumnRole.Planted => "Trụ cấy", 
				ColumnRole.MainPartial => "Trụ chính", 
				ColumnRole.Continuous => "Trụ liên tục", 
				_ => "Khác", 
			};
			PreviewGroups.Add(new ColumnMarkPreviewItem
			{
				ProposedMark = proposedMark,
				Role = columnStack.Role,
				RoleText = roleText,
				Count = item.Sum((ColumnStack c) => c.Columns.Count),
				ChainCount = item.Count,
				Description = description,
				Section = section
			});
		}
	}

	private void ExecuteApply(object parameter)
	{
		Window window = parameter as Window;
		try
		{
			if (NHqHuEZ3yU5 == null || NHqHuEZ3yU5.Count == 0)
			{
				C1BHu62WJCe();
				if (NHqHuEZ3yU5 == null || NHqHuEZ3yU5.Count == 0)
				{
					TaskDialog.Show(Strings.Common_Dialog_Notice, "Không có cột nào để xử lý.");
					return;
				}
			}
			gwHHuSQGasx(NHqHuEZ3yU5);
			TaskDialog.Show(Strings.Common_Dialog_Completed, "Đã đánh tên cột hoàn tất.");
			window?.Close();
		}
		catch (Exception ex)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, "Có lỗi xảy ra: " + ex.Message);
		}
	}

	private List<Element> YP8HuypwJEE()
	{
		if (RugHu4myWWU == null || RugHu4myWWU.Count <= 0)
		{
			ICollection<ElementId> elementIds = ee8HuKSqC57.Selection.GetElementIds();
			if (elementIds.Count > 0)
			{
				List<Element> list = new List<Element>();
				foreach (ElementId item in elementIds)
				{
					Element element = Yn6Hua8lDQA.GetElement(item);
					if (element != null && element.Category.Id.bqynAg4Pog4() == -2001330)
					{
						list.Add(element);
					}
				}
				if (list.Count > 0)
				{
					return list;
				}
			}
			return new FilteredElementCollector(Yn6Hua8lDQA, Yn6Hua8lDQA.ActiveView.Id).OfCategory(BuiltInCategory.OST_StructuralColumns).WhereElementIsNotElementType().ToElements()
				.ToList();
		}
		List<Element> list2 = new List<Element>();
		foreach (ElementId item2 in RugHu4myWWU)
		{
			Element element2 = Yn6Hua8lDQA.GetElement(item2);
			if (element2 != null && element2.Category.Id.bqynAg4Pog4() == -2001330)
			{
				list2.Add(element2);
			}
		}
		return list2;
	}

	private void gwHHuSQGasx(List<List<ColumnStack>> list_5)
	{
		using (Transaction transaction = new Transaction(Yn6Hua8lDQA, "Assign Column Marks"))
		{
			FailureHandlingOptions failureHandlingOptions = transaction.GetFailureHandlingOptions();
			failureHandlingOptions.SetFailuresPreprocessor(new ColumnMarkFailuresPreprocessor());
			transaction.SetFailureHandlingOptions(failureHandlingOptions);
			transaction.Start();
			for (int i = 0; i < list_5.Count; i++)
			{
				List<ColumnStack> list = list_5[i];
				string value = ((i >= PreviewGroups.Count) ? $"{Prefix}{i + 1}" : PreviewGroups[i].ProposedMark);
				foreach (ColumnStack item in list)
				{
					foreach (Element column in item.Columns)
					{
						Parameter parameter = column.get_Parameter(BuiltInParameter.DOOR_NUMBER);
						if (parameter != null && !parameter.IsReadOnly)
						{
							parameter.Set(value);
						}
					}
				}
			}
			transaction.Commit();
		}
		if (IsColorize)
		{
			lnDHuWi44bD(list_5);
		}
	}

	private void lnDHuWi44bD(List<List<ColumnStack>> list_5)
	{
		using Transaction transaction = new Transaction(Yn6Hua8lDQA, "Colorize Columns");
		transaction.Start();
		ElementId elementId = (from FillPatternElement p in new FilteredElementCollector(Yn6Hua8lDQA).OfClass(typeof(FillPatternElement))
			where p.GetFillPattern().IsSolidFill
			select p).ToList().FirstOrDefault()?.Id;
		if (elementId != null)
		{
			int count = list_5.Count;
			List<Color> list = Ps7Hu86NJJv(count);
			int num = 0;
			foreach (List<ColumnStack> item in list_5)
			{
				Color color = list[num % list.Count];
				OverrideGraphicSettings overrideGraphicSettings = new OverrideGraphicSettings();
				overrideGraphicSettings.SetSurfaceForegroundPatternId(elementId);
				overrideGraphicSettings.SetSurfaceForegroundPatternColor(color);
				overrideGraphicSettings.SetCutForegroundPatternId(elementId);
				overrideGraphicSettings.SetCutForegroundPatternColor(color);
				foreach (ColumnStack item2 in item)
				{
					foreach (Element column in item2.Columns)
					{
						try
						{
							Yn6Hua8lDQA.ActiveView.SetElementOverrides(column.Id, overrideGraphicSettings);
						}
						catch
						{
						}
					}
				}
				num++;
			}
		}
		transaction.Commit();
	}

	private List<Color> Ps7Hu86NJJv(int int_2)
	{
		List<Color> list = new List<Color>();
		if (int_2 != 0)
		{
			for (int i = 0; i < int_2; i++)
			{
				double double_ = (double)i * 360.0 / (double)int_2;
				list.Add(LX9Hu5uF93W(double_, 0.8, 0.9));
			}
			return list;
		}
		return list;
	}

	private Color LX9Hu5uF93W(double double_0, double double_1, double double_2)
	{
		int num = Convert.ToInt32(Math.Floor(double_0 / 60.0)) % 6;
		double num2 = double_0 / 60.0 - Math.Floor(double_0 / 60.0);
		double_2 *= 255.0;
		int num3 = Convert.ToInt32(double_2);
		int num4 = Convert.ToInt32(double_2 * (1.0 - double_1));
		int num5 = Convert.ToInt32(double_2 * (1.0 - num2 * double_1));
		int num6 = Convert.ToInt32(double_2 * (1.0 - (1.0 - num2) * double_1));
		return num switch
		{
			0 => new Color((byte)num3, (byte)num6, (byte)num4), 
			4 => new Color((byte)num6, (byte)num4, (byte)num3), 
			3 => new Color((byte)num4, (byte)num5, (byte)num3), 
			2 => new Color((byte)num4, (byte)num3, (byte)num6), 
			1 => new Color((byte)num5, (byte)num3, (byte)num4), 
			_ => new Color((byte)num3, (byte)num4, (byte)num5), 
		};
	}

	private List<List<ColumnStack>> VDEHuuuD6Lk(List<ColumnStack> list_5)
	{
		List<List<ColumnStack>> list = new List<List<ColumnStack>>();
		foreach (ColumnStack item in list_5)
		{
			bool flag = false;
			foreach (List<ColumnStack> item2 in list)
			{
				ColumnStack pmRg87H1ZFJOqsUvf7UK_ = item2.First();
				if (item.M8CH1Ds7etB(pmRg87H1ZFJOqsUvf7UK_))
				{
					item2.Add(item);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(new List<ColumnStack> { item });
			}
		}
		return list;
	}

	private List<ColumnStack> e0XHu11w0dv(List<ColumnStack> list_5)
	{
		IOrderedEnumerable<ColumnStack> orderedEnumerable = PriorityIndex switch
		{
			2 => from c in list_5
				orderby c.Stories.Count descending, c.MinElevation
				select c, 
			0 => list_5.OrderBy((ColumnStack c) => (int)c.Role), 
			1 => list_5.OrderBy((ColumnStack c) => c.MinElevation), 
			_ => null, 
		};
		switch (DirectionIndex)
		{
		case 2:
			if (orderedEnumerable != null)
			{
				return orderedEnumerable.ThenByDescending((ColumnStack c) => c.Location.Y).ThenBy((ColumnStack c) => c.Location.X).ToList();
			}
			return (from c in list_5
				orderby c.Location.Y descending, c.Location.X
				select c).ToList();
		default:
			if (orderedEnumerable != null)
			{
				return orderedEnumerable.ThenBy((ColumnStack c) => c.Location.Y).ThenBy((ColumnStack c) => c.Location.X).ToList();
			}
			return (from c in list_5
				orderby c.Location.Y, c.Location.X
				select c).ToList();
		case 0:
			if (orderedEnumerable != null)
			{
				return orderedEnumerable.ThenBy((ColumnStack c) => c.Location.Y).ThenBy((ColumnStack c) => c.Location.X).ToList();
			}
			return (from c in list_5
				orderby c.Location.Y, c.Location.X
				select c).ToList();
		case 1:
			if (orderedEnumerable != null)
			{
				return orderedEnumerable.ThenBy((ColumnStack c) => c.Location.X).ThenBy((ColumnStack c) => c.Location.Y).ToList();
			}
			return (from c in list_5
				orderby c.Location.X, c.Location.Y
				select c).ToList();
		}
	}

	private List<ColumnStack> vpUHu7E7fZo(List<Element> list_5)
	{
		List<ColumnStack> list = new List<ColumnStack>();
		foreach (Element item in list_5)
		{
			if (item.Location is LocationPoint locationPoint)
			{
				XYZ LK0ZhVBdPqU = locationPoint.Point;
				ColumnStack columnStack = list.FirstOrDefault((ColumnStack c) => LQFHuOADBZ9(c.Location, LK0ZhVBdPqU));
				if (columnStack == null)
				{
					columnStack = new ColumnStack(Yn6Hua8lDQA)
					{
						Location = LK0ZhVBdPqU
					};
					list.Add(columnStack);
				}
				columnStack.n7YH1RdFDFD(item);
			}
		}
		foreach (ColumnStack item2 in list)
		{
			item2.KVlH1JyDRJn();
		}
		if (list.Count > 0)
		{
			double num = list.Min((ColumnStack c) => c.MinElevation);
			double num2 = list.Max((ColumnStack c) => c.MaxElevation);
			double num3 = 1.0;
			foreach (ColumnStack item3 in list)
			{
				bool flag = Math.Abs(item3.MinElevation - num) < num3;
				bool flag2 = Math.Abs(item3.MaxElevation - num2) < num3;
				if (!(flag & flag2))
				{
					if (!flag || flag2)
					{
						item3.Role = ColumnRole.Planted;
					}
					else
					{
						item3.Role = ColumnRole.MainPartial;
					}
				}
				else
				{
					item3.Role = ColumnRole.Continuous;
				}
			}
		}
		return list;
	}

	private bool LQFHuOADBZ9(XYZ xyz_0, XYZ xyz_1)
	{
		if (Math.Abs(xyz_0.X - xyz_1.X) >= 0.5)
		{
			return false;
		}
		return Math.Abs(xyz_0.Y - xyz_1.Y) < 0.5;
	}

	[CompilerGenerated]
	private void oEiHuqGyPjv(object object_1)
	{
		uS6HurEQGMs();
	}

	internal static bool K65Nc2wNmMd0rJMQPwZe()
	{
		return ztmuUOwNx6hdaKip7tWx == null;
	}
}

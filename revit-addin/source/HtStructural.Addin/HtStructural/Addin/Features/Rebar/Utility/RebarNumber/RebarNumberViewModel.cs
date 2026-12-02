using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Data;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Rebar.Utility.RebarNumber;

using Parameter = Autodesk.Revit.DB.Parameter;
using Rebar = Autodesk.Revit.DB.Structure.Rebar;

public class RebarNumberViewModel : INotifyPropertyChanged
{
	private UIApplication i0aeLz1XPph;

	private Document UR5eCVH83gA;

	private ExternalEvent Eh9eCnpJD9D;

	private RebarNumberEventHandler ShMeCsECF3X;

	[CompilerGenerated]
	private ObservableCollection<string> sAqeCHJAqq2 = new ObservableCollection<string> { "Dầm (Beam)", "Cột (Column)", "Móng (Foundation)", "Sàn (Slab)" };

	private string L05eCUZP7WL;

	private RebarNumberSortingRule MeveCLana4t;

	private string uP9eCC7g2v9;

	[CompilerGenerated]
	private ObservableCollection<RebarNumberSortingRule> SZYeCim4urb = new ObservableCollection<RebarNumberSortingRule>();

	[CompilerGenerated]
	private ObservableCollection<string> NYleCeHcD4g = new ObservableCollection<string>();

	[CompilerGenerated]
	private ObservableCollection<RebarNumberGroup> qrJeClqo35Z = new ObservableCollection<RebarNumberGroup>();

	private ICollectionView eEreCMAkuub;

	private bool zxieC9WBGTg = true;

	private string KWmeCxjbTjo = "Tất cả";

	[CompilerGenerated]
	private ObservableCollection<string> Ty2eCmQTTUB = new ObservableCollection<string> { "Tất cả" };

	private int J2PeCjy0LWk = 100;

	private string cDVeCNT5jtl = "";

	private bool bEMeCcvJkMl;

	private string l6eeCTu5xk3 = "1";

	private string yMXeC3JxYwP = "Sẵn sàng (Setup quy tắc trước khi Scan)";

	[CompilerGenerated]
	private readonly ICommand OHxeCZQXrLf;

	[CompilerGenerated]
	private readonly ICommand GmoeCP0c1a3;

	[CompilerGenerated]
	private readonly ICommand d0YeCR0vfF2;

	[CompilerGenerated]
	private readonly ICommand QkueCJk4ku9;

	private static object stWU2gQMb3ApwnynIXPQ;

	public ObservableCollection<string> Categories
	{
		[CompilerGenerated]
		get
		{
			return sAqeCHJAqq2;
		}
		[CompilerGenerated]
		set
		{
			sAqeCHJAqq2 = value;
		}
	}

	public string SelectedCategory
	{
		get
		{
			return L05eCUZP7WL;
		}
		set
		{
			L05eCUZP7WL = value;
			XeQeLu5BBH1("SelectedCategory");
			W4aeLOm3GJy();
		}
	}

	public RebarNumberSortingRule SelectedRule
	{
		get
		{
			return MeveCLana4t;
		}
		set
		{
			MeveCLana4t = value;
			XeQeLu5BBH1("SelectedRule");
			XeQeLu5BBH1("SortByLength");
			XeQeLu5BBH1("SortByDiameter");
			XeQeLu5BBH1("SortByElevation");
		}
	}

	public bool SortByLength
	{
		get
		{
			return SelectedRule?.SortByLength ?? false;
		}
		set
		{
			if (SelectedRule != null)
			{
				SelectedRule.SortByLength = value;
				XeQeLu5BBH1("SortByLength");
				HD7eLYSCXyL();
			}
		}
	}

	public bool SortByDiameter
	{
		get
		{
			return SelectedRule?.SortByDiameter ?? false;
		}
		set
		{
			if (SelectedRule != null)
			{
				SelectedRule.SortByDiameter = value;
				XeQeLu5BBH1("SortByDiameter");
				HD7eLYSCXyL();
			}
		}
	}

	public bool SortByElevation
	{
		get
		{
			return SelectedRule?.SortByElevation ?? false;
		}
		set
		{
			if (SelectedRule != null)
			{
				SelectedRule.SortByElevation = value;
				XeQeLu5BBH1("SortByElevation");
				HD7eLYSCXyL();
			}
		}
	}

	public string SelectedRole
	{
		get
		{
			return uP9eCC7g2v9;
		}
		set
		{
			uP9eCC7g2v9 = value;
			XeQeLu5BBH1("SelectedRole");
		}
	}

	public ObservableCollection<RebarNumberSortingRule> SortingRules
	{
		[CompilerGenerated]
		get
		{
			return SZYeCim4urb;
		}
		[CompilerGenerated]
		set
		{
			SZYeCim4urb = value;
		}
	}

	public ObservableCollection<string> CurrentRolesPriority
	{
		[CompilerGenerated]
		get
		{
			return NYleCeHcD4g;
		}
		[CompilerGenerated]
		set
		{
			NYleCeHcD4g = value;
		}
	}

	public ObservableCollection<RebarNumberGroup> RebarGroups
	{
		[CompilerGenerated]
		get
		{
			return qrJeClqo35Z;
		}
		[CompilerGenerated]
		set
		{
			qrJeClqo35Z = value;
		}
	}

	public ICollectionView RebarGroupsView
	{
		get
		{
			if (eEreCMAkuub == null)
			{
				eEreCMAkuub = CollectionViewSource.GetDefaultView(RebarGroups);
				eEreCMAkuub.Filter = gQXeL1BTnP1;
			}
			return eEreCMAkuub;
		}
	}

	public bool ApplyOnlyToSelectedCategory
	{
		get
		{
			return zxieC9WBGTg;
		}
		set
		{
			zxieC9WBGTg = value;
			XeQeLu5BBH1("ApplyOnlyToSelectedCategory");
		}
	}

	public string FilterCategory
	{
		get
		{
			return KWmeCxjbTjo;
		}
		set
		{
			KWmeCxjbTjo = value;
			XeQeLu5BBH1("FilterCategory");
			ICollectionView rebarGroupsView = RebarGroupsView;
			if (rebarGroupsView != null)
			{
				rebarGroupsView.Refresh();
			}
		}
	}

	public ObservableCollection<string> FilterCategories
	{
		[CompilerGenerated]
		get
		{
			return Ty2eCmQTTUB;
		}
		[CompilerGenerated]
		set
		{
			Ty2eCmQTTUB = value;
		}
	}

	public int RowHeight
	{
		get
		{
			return J2PeCjy0LWk;
		}
		set
		{
			J2PeCjy0LWk = value;
			XeQeLu5BBH1("RowHeight");
		}
	}

	public string FilterPartition
	{
		get
		{
			return cDVeCNT5jtl;
		}
		set
		{
			cDVeCNT5jtl = value;
			XeQeLu5BBH1("FilterPartition");
			ICollectionView rebarGroupsView = RebarGroupsView;
			if (rebarGroupsView != null)
			{
				rebarGroupsView.Refresh();
			}
		}
	}

	public bool ShowOnlyConflicts
	{
		get
		{
			return bEMeCcvJkMl;
		}
		set
		{
			bEMeCcvJkMl = value;
			XeQeLu5BBH1("ShowOnlyConflicts");
			ICollectionView rebarGroupsView = RebarGroupsView;
			if (rebarGroupsView != null)
			{
				rebarGroupsView.Refresh();
			}
		}
	}

	public string StartNumber
	{
		get
		{
			return l6eeCTu5xk3;
		}
		set
		{
			l6eeCTu5xk3 = value;
			XeQeLu5BBH1("StartNumber");
			HD7eLYSCXyL();
		}
	}

	public string StatusMessage
	{
		get
		{
			return yMXeC3JxYwP;
		}
		set
		{
			yMXeC3JxYwP = value;
			XeQeLu5BBH1("StatusMessage");
		}
	}

	public ICommand MoveUpCommand
	{
		[CompilerGenerated]
		get
		{
			return OHxeCZQXrLf;
		}
	}

	public ICommand MoveDownCommand
	{
		[CompilerGenerated]
		get
		{
			return GmoeCP0c1a3;
		}
	}

	public ICommand ScanRebarsCommand
	{
		[CompilerGenerated]
		get
		{
			return d0YeCR0vfF2;
		}
	}

	public ICommand ApplyNumberingCommand
	{
		[CompilerGenerated]
		get
		{
			return QkueCJk4ku9;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	[DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
	private static extern bool yxdeL5nx7en(nint intptr_0);

	protected void XeQeLu5BBH1([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	private bool gQXeL1BTnP1(object object_1)
	{
		if (!(object_1 is RebarNumberGroup rebarNumberGroup2))
		{
			return false;
		}
		if (ShowOnlyConflicts && rebarNumberGroup2.RowGroupColor != "#40FF3333")
		{
			return false;
		}
		if (string.IsNullOrEmpty(FilterCategory) || !(FilterCategory != "Tất cả") || !(rebarNumberGroup2.CategoryName != FilterCategory))
		{
			if (!string.IsNullOrEmpty(FilterPartition) && !rebarNumberGroup2.PartitionName.ToLower().Contains(FilterPartition.ToLower()))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public RebarNumberViewModel(UIApplication uiapplication_1, RebarNumberEventHandler rebarNumberEventHandler_1, ExternalEvent externalEvent_1)
	{
		i0aeLz1XPph = uiapplication_1;
		UR5eCVH83gA = uiapplication_1.ActiveUIDocument.Document;
		ShMeCsECF3X = rebarNumberEventHandler_1;
		Eh9eCnpJD9D = externalEvent_1;
		O0MeL7UyiJc();
		SelectedCategory = Categories.FirstOrDefault();
		OHxeCZQXrLf = new RebarNumberRelayCommand(x8ueLanIMHr, uNKeLgtAbY7);
		GmoeCP0c1a3 = new RebarNumberRelayCommand(bwEeLEEVSv8, icVeLKxt8IT);
		d0YeCR0vfF2 = new RebarNumberRelayCommand(uGYeLo3NZBu);
		QkueCJk4ku9 = new RebarNumberRelayCommand(rINeLAG0dod, MITeLk4InCy);
	}

	private void O0MeL7UyiJc()
	{
		SortingRules.Add(new RebarNumberSortingRule
		{
			CategoryName = "Dầm (Beam)",
			RolesPriority = new List<string>
			{
				"ThepChuTren", "ThepChuDuoi", "GiaCuongTrenL1", "GiaCuongTrenL2", "GiaCuongTrenL3", "GiaCuongDuoiL1", "GiaCuongDuoiL2", "GiaCuongDuoiL3", "ThepGia", "DaiChinh",
				"DaiChinh_CauTao"
			},
			SortByLength = true,
			SortByDiameter = true
		});
		SortingRules.Add(new RebarNumberSortingRule
		{
			CategoryName = "Cột (Column)",
			RolesPriority = new List<string> { "ThepChu", "Thép cắm (Plug)", "DaiChoMong", "DaiChinh" },
			SortByLength = true,
			SortByDiameter = true,
			SortByElevation = true
		});
		SortingRules.Add(new RebarNumberSortingRule
		{
			CategoryName = "Móng (Foundation)",
			RolesPriority = new List<string>
			{
				"Chủ dưới", "Chủ trên", "Gia cường dưới", "Gia cường trên", "Bản móng lớp dưới", "Bản móng lớp trên", "Thép dọc Hông", "Đai chính Gối", "Đai chính Mid", "Đai đứng C Gối",
				"Đai đứng C mid"
			},
			SortByLength = true,
			SortByDiameter = true
		});
		SortingRules.Add(new RebarNumberSortingRule
		{
			CategoryName = "Sàn (Slab)",
			RolesPriority = new List<string> { "BotX", "BotY", "TopX", "TopY", "TopExtra", "Thép chống (C-Hook)", "Cấu tạo Mũ" },
			SortByLength = true,
			SortByDiameter = true
		});
	}

	private void W4aeLOm3GJy()
	{
		SelectedRule = SortingRules.FirstOrDefault((RebarNumberSortingRule rebarNumberSortingRule_1) => rebarNumberSortingRule_1.CategoryName == SelectedCategory) ?? SortingRules.First();
		CurrentRolesPriority.Clear();
		if (SelectedRule != null)
		{
			foreach (string item in SelectedRule.RolesPriority)
			{
				CurrentRolesPriority.Add(item);
			}
		}
		XeQeLu5BBH1("SortByLength");
		XeQeLu5BBH1("SortByDiameter");
		XeQeLu5BBH1("SortByElevation");
	}

	private void v4neLqEeYdO(List<RebarNumberGroup> list_0)
	{
		if (SelectedRule == null)
		{
			return;
		}
		List<string> list = (from p in list_0
			where p.CategoryName == SelectedCategory
			select p.RoleMatched).Distinct().ToList();
		if (list.Count == 0)
		{
			return;
		}
		List<string> CZJRY5SAtu5 = new List<string>();
		foreach (string item in SelectedRule.RolesPriority)
		{
			if (list.Contains(item))
			{
				CZJRY5SAtu5.Add(item);
			}
		}
		List<string> collection = (from r in list
			where !CZJRY5SAtu5.Contains(r)
			orderby RebarRoleResolver.P8MeCQvcIy7(r), r
			select r).ToList();
		CZJRY5SAtu5.AddRange(collection);
		SelectedRule.RolesPriority = CZJRY5SAtu5;
		CurrentRolesPriority.Clear();
		foreach (string item2 in CZJRY5SAtu5)
		{
			CurrentRolesPriority.Add(item2);
		}
	}

	private bool uNKeLgtAbY7(object object_1)
	{
		if (!string.IsNullOrEmpty(SelectedRole))
		{
			return CurrentRolesPriority.IndexOf(SelectedRole) > 0;
		}
		return false;
	}

	private void x8ueLanIMHr(object object_1)
	{
		int num = CurrentRolesPriority.IndexOf(SelectedRole);
		if (num > 0)
		{
			string text = CurrentRolesPriority[num];
			CurrentRolesPriority.RemoveAt(num);
			CurrentRolesPriority.Insert(num - 1, text);
			SelectedRole = text;
			YLPeL4uMG5U();
			HD7eLYSCXyL();
		}
	}

	private bool icVeLKxt8IT(object object_1)
	{
		if (!string.IsNullOrEmpty(SelectedRole))
		{
			int num = CurrentRolesPriority.IndexOf(SelectedRole);
			if (num < 0)
			{
				return false;
			}
			return num < CurrentRolesPriority.Count - 1;
		}
		return false;
	}

	private void bwEeLEEVSv8(object object_1)
	{
		int num = CurrentRolesPriority.IndexOf(SelectedRole);
		if (num >= 0 && num < CurrentRolesPriority.Count - 1)
		{
			string text = CurrentRolesPriority[num];
			CurrentRolesPriority.RemoveAt(num);
			CurrentRolesPriority.Insert(num + 1, text);
			SelectedRole = text;
			YLPeL4uMG5U();
			HD7eLYSCXyL();
		}
	}

	private void YLPeL4uMG5U()
	{
		if (SelectedRule != null)
		{
			SelectedRule.RolesPriority = CurrentRolesPriority.ToList();
		}
	}

	private void uGYeLo3NZBu(object object_1)
	{
		StatusMessage = "Đang quét danh sách thép trong dự án...";
		RebarGroups.Clear();
		RebarNumberingService.rEneLxHrFfs(UR5eCVH83gA, SelectedRule, out var list_);
		if (ApplyOnlyToSelectedCategory)
		{
			list_ = list_.Where((RebarNumberGroup rebarNumberGroup_0) => rebarNumberGroup_0.CategoryName == SelectedCategory).ToList();
		}
		v4neLqEeYdO(list_);
		if (int.TryParse(StartNumber, out var result))
		{
			RebarNumberingService.hhqeLjJyEIa(list_, SortingRules.ToList(), result);
		}
		RebarNumberingService.RD4eLNjUe0U(UR5eCVH83gA, list_);
		List<RebarNumberGroup> list = (from p in list_
			orderby p.PartitionName, (!int.TryParse(p.NewNumber, out var result2)) ? 9999 : result2
			select p).ToList();
		int num = 0;
		string text = null;
		foreach (RebarNumberGroup item in list)
		{
			if (item.PartitionName != text)
			{
				num++;
				text = item.PartitionName;
			}
			if (item.RowGroupColor != "#40FF3333")
			{
				item.RowGroupColor = ((num % 2 != 0) ? "Transparent" : "#15FFFFFF");
			}
			RebarGroups.Add(item);
		}
		List<string> list2 = RebarGroups.Select((RebarNumberGroup x) => x.CategoryName).Distinct().ToList();
		FilterCategories.Clear();
		FilterCategories.Add("Tất cả");
		foreach (string item2 in list2)
		{
			FilterCategories.Add(item2);
		}
		FilterCategory = "Tất cả";
		int num2 = Enumerable.Count(RebarGroups, (RebarNumberGroup x) => x.RowGroupColor == "#40FF3333");
		if (num2 <= 0)
		{
			StatusMessage = $"Đã tìm thấy {RebarGroups.Count} nhóm thép trong dự án.";
		}
		else
		{
			StatusMessage = $"Đã tìm thấy {RebarGroups.Count} nhóm thép. CẢNH BÁO: Phát hiện {num2} nhóm bị trùng số hiệu với cấu kiện khác (dòng màu đỏ)!";
		}
	}

	private bool MITeLk4InCy(object object_1)
	{
		return RebarGroups.Count > 0;
	}

	private void rINeLAG0dod(object object_1)
	{
		StatusMessage = "Đang thiết lập số hiệu...";
		ShMeCsECF3X.ActionToRun = (UIApplication uiapplication_1) =>
		{
			UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
			try
			{
				using (Transaction transaction = new Transaction(UR5eCVH83gA, "HT: Cập nhật Rebar Number"))
				{
					transaction.Start();
					List<RebarNumberGroup> list_ = RebarGroups.Where((RebarNumberGroup x) => x.IsSelected).ToList();
					RebarNumberingService.iD1eLcWJAo6(UR5eCVH83gA, list_);
					transaction.Commit();
				}
				StatusMessage = "Đã thay đổi số hiệu thành công!";
				uGYeLo3NZBu(null);
			}
			catch (RebarNumberConflictException rebarNumberConflictException)
			{
				StatusMessage = "Lỗi: " + rebarNumberConflictException.Message.Replace("\n", " ");
				TaskDialog taskDialog = new TaskDialog("Trùng Lặp Số Hiệu Thép")
				{
					MainInstruction = "Phát hiện trùng lặp số hiệu trong phân vùng '" + rebarNumberConflictException.PartitionName + "'",
					MainContent = rebarNumberConflictException.Message
				};
				if (rebarNumberConflictException.ConflictingElementIds.Count > 0)
				{
					taskDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink1, "Chọn và hiển thị các thanh thép trùng trên 3D", "Chọn " + rebarNumberConflictException.ConflictingElementIds.Count + " thanh thép đang chiếm giữ số hiệu trùng trong mô hình để kiểm tra.");
				}
				taskDialog.CommonButtons = TaskDialogCommonButtons.Close;
				taskDialog.DefaultButton = TaskDialogResult.Close;
				if (taskDialog.Show() == TaskDialogResult.CommandLink1 && rebarNumberConflictException.ConflictingElementIds.Count > 0)
				{
					try
					{
						activeUIDocument.Selection.SetElementIds(rebarNumberConflictException.ConflictingElementIds);
						activeUIDocument.ShowElements(rebarNumberConflictException.ConflictingElementIds);
						activeUIDocument.RefreshActiveView();
						yxdeL5nx7en(Process.GetCurrentProcess().MainWindowHandle);
						return;
					}
					catch (Exception ex)
					{
						TaskDialog.Show("Error", "Không thể hiển thị đối tượng: " + ex.Message);
						return;
					}
				}
			}
			catch (Exception ex2)
			{
				StatusMessage = "Lỗi: " + ex2.Message;
				TaskDialog.Show("Error", ex2.ToString());
			}
		};
		Eh9eCnpJD9D.Raise();
	}

	public void nNLeLFYefDU(List<RebarNumberGroup> list_0)
	{
		if (list_0 == null || list_0.Count == 0)
		{
			return;
		}
		ShMeCsECF3X.ActionToRun = (UIApplication app) =>
		{
			UIDocument activeUIDocument = app.ActiveUIDocument;
			Document document = activeUIDocument.Document;
			try
			{
				List<ElementId> list = new List<ElementId>();
				foreach (RebarNumberGroup item in list_0)
				{
					if (item.RepresentativeRebar != null)
					{
						Rebar representativeRebar = item.RepresentativeRebar;
						list.Add(representativeRebar.Id);
						if (item.RowGroupColor == "#40FF3333" && int.TryParse(item.NewNumber, out var result))
						{
							string Sl9RYywQ38F = item.PartitionName;
							foreach (Rebar item2 in new FilteredElementCollector(document).OfClass(typeof(Rebar)).Cast<Rebar>().Where((Rebar r) =>
							{
								Parameter parameter2 = r.LookupParameter("Partition");
								return parameter2 != null && parameter2.AsString() == Sl9RYywQ38F;
							}))
							{
								if (!(item2.Id == representativeRebar.Id))
								{
									Parameter parameter = ((Element)item2).get_Parameter(BuiltInParameter.REBAR_NUMBER);
									if (parameter != null && int.TryParse(parameter.AsString(), out var result2) && result2 == result)
									{
										list.Add(item2.Id);
									}
								}
							}
						}
					}
				}
				if (list.Count > 0)
				{
					activeUIDocument.Selection.SetElementIds(list);
					activeUIDocument.ShowElements(list);
					activeUIDocument.RefreshActiveView();
				}
			}
			catch
			{
			}
		};
		Eh9eCnpJD9D.Raise();
	}

	public void HD7eLYSCXyL()
	{
		if (RebarGroups == null || RebarGroups.Count == 0)
		{
			return;
		}
		List<RebarNumberGroup> list = RebarGroups.ToList();
		if (int.TryParse(StartNumber, out var result))
		{
			RebarNumberingService.hhqeLjJyEIa(list, SortingRules.ToList(), result);
		}
		RebarNumberingService.RD4eLNjUe0U(UR5eCVH83gA, list);
		List<RebarNumberGroup> list2 = (from p in list
			orderby p.PartitionName, (!int.TryParse(p.NewNumber, out var result2)) ? 9999 : result2
			select p).ToList();
		RebarGroups.Clear();
		int num = 0;
		string text = null;
		foreach (RebarNumberGroup item in list2)
		{
			if (item.PartitionName != text)
			{
				num++;
				text = item.PartitionName;
			}
			if (item.RowGroupColor != "#40FF3333")
			{
				item.RowGroupColor = ((num % 2 == 0) ? "#15FFFFFF" : "Transparent");
			}
			RebarGroups.Add(item);
		}
		int num2 = Enumerable.Count(RebarGroups, (RebarNumberGroup x) => x.RowGroupColor == "#40FF3333");
		if (num2 <= 0)
		{
			StatusMessage = $"Đã tìm thấy {RebarGroups.Count} nhóm thép trong dự án.";
		}
		else
		{
			StatusMessage = $"Đã tìm thấy {RebarGroups.Count} nhóm thép. CẢNH BÁO: Phát hiện {num2} nhóm bị trùng số hiệu với cấu kiện khác (dòng màu đỏ)!";
		}
	}

	[CompilerGenerated]
	private bool mTjeLdPd60j(RebarNumberSortingRule rebarNumberSortingRule_1)
	{
		return rebarNumberSortingRule_1.CategoryName == SelectedCategory;
	}

	[CompilerGenerated]
	private bool XfYeLpUsH5r(RebarNumberGroup rebarNumberGroup_0)
	{
		return rebarNumberGroup_0.CategoryName == SelectedCategory;
	}

	[CompilerGenerated]
	private void G4JeLtL8idy(UIApplication uiapplication_1)
	{
		UIDocument activeUIDocument = uiapplication_1.ActiveUIDocument;
		try
		{
			using (Transaction transaction = new Transaction(UR5eCVH83gA, "HT: Cập nhật Rebar Number"))
			{
				transaction.Start();
				List<RebarNumberGroup> list_ = RebarGroups.Where((RebarNumberGroup x) => x.IsSelected).ToList();
				RebarNumberingService.iD1eLcWJAo6(UR5eCVH83gA, list_);
				transaction.Commit();
			}
			StatusMessage = "Đã thay đổi số hiệu thành công!";
			uGYeLo3NZBu(null);
		}
		catch (RebarNumberConflictException rebarNumberConflictException)
		{
			StatusMessage = "Lỗi: " + rebarNumberConflictException.Message.Replace("\n", " ");
			TaskDialog taskDialog = new TaskDialog("Trùng Lặp Số Hiệu Thép")
			{
				MainInstruction = "Phát hiện trùng lặp số hiệu trong phân vùng '" + rebarNumberConflictException.PartitionName + "'",
				MainContent = rebarNumberConflictException.Message
			};
			if (rebarNumberConflictException.ConflictingElementIds.Count > 0)
			{
				taskDialog.AddCommandLink(TaskDialogCommandLinkId.CommandLink1, "Chọn và hiển thị các thanh thép trùng trên 3D", "Chọn " + rebarNumberConflictException.ConflictingElementIds.Count + " thanh thép đang chiếm giữ số hiệu trùng trong mô hình để kiểm tra.");
			}
			taskDialog.CommonButtons = TaskDialogCommonButtons.Close;
			taskDialog.DefaultButton = TaskDialogResult.Close;
			if (taskDialog.Show() == TaskDialogResult.CommandLink1 && rebarNumberConflictException.ConflictingElementIds.Count > 0)
			{
				try
				{
					activeUIDocument.Selection.SetElementIds(rebarNumberConflictException.ConflictingElementIds);
					activeUIDocument.ShowElements(rebarNumberConflictException.ConflictingElementIds);
					activeUIDocument.RefreshActiveView();
					yxdeL5nx7en(Process.GetCurrentProcess().MainWindowHandle);
					return;
				}
				catch (Exception ex)
				{
					TaskDialog.Show("Error", "Không thể hiển thị đối tượng: " + ex.Message);
					return;
				}
			}
		}
		catch (Exception ex2)
		{
			StatusMessage = "Lỗi: " + ex2.Message;
			TaskDialog.Show("Error", ex2.ToString());
		}
	}

	internal static bool aH72XSQMvljaAo19r7y1()
	{
		return stWU2gQMb3ApwnynIXPQ == null;
	}
}

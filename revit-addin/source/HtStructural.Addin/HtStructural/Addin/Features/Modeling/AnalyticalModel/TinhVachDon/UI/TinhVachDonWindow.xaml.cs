using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.Engine.Ktv;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhVachDon.UI;

public partial class TinhVachDonWindow : BaseWindow, IComponentConnector
{
	[CompilerGenerated]
	private readonly TinhVachDonViewModel tIQNsaTN7W1;

	private double mp1NsKY5Nfw = 1.0;

	private bool BKBNsErw6sZ = true;

	private bool pB5Ns48ZM4n;

	internal static object zqIcQC6Ojq2ld9MERMBj;

	public TinhVachDonViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return tIQNsaTN7W1;
		}
	}

	public TinhVachDonWindow(TinhVachDonViewModel tinhVachDonViewModel_1)
	{
		InitializeComponent();
		tIQNsaTN7W1 = tinhVachDonViewModel_1;
		DataContext = ViewModel;
		Loaded += pNXNnE8ol84;
	}

	private void pNXNnE8ol84(object sender, RoutedEventArgs e)
	{
		BKBNsErw6sZ = false;
		q9DNsetTBSE();
		y6FNn4Yi4Xw();
		UpdateCanvas();
	}

	private void UpdateCanvas()
	{
		if (KtvCanvas != null && ViewModel != null)
		{
			((WallSectionCanvas)KtvCanvas).W2HjzQS8p53(ViewModel.KtvParams, ViewModel.CurrentMesh, ViewModel.CurrentSlice, ViewModel.CurrentHorizontalSlice, ViewModel.SelectedKtvResult, ViewModel.CurrentCompressionTriangles, (double?)ViewModel.CurrentNeutralAxisTheta, (double?)ViewModel.CurrentNeutralAxisDepth, ViewModel.Current3DHull, ViewModel.CurrentFullSlice2Branches, ViewModel.CurrentStrainStressResult);
		}
	}

	private void y6FNn4Yi4Xw()
	{
		if (ViewModel?.KtvParams == null)
		{
			return;
		}
		WallSectionGeometry ktvParams = ViewModel.KtvParams;
		if (DoorWidthLbl != null)
		{
			DoorWidthLbl.Text = $"{Math.Round(ktvParams.ClearDoorOpening)} mm";
		}
		if (TotalAreaLbl != null && ViewModel.CurrentMesh != null)
		{
			TotalAreaLbl.Text = $"{ViewModel.CurrentMesh.TotalArea / 1000000.0:F3} m²";
		}
		if (CentroidLbl != null && ViewModel.CurrentMesh != null)
		{
			CentroidLbl.Text = $"{ViewModel.CurrentMesh.Centroid.X:F1}, {ViewModel.CurrentMesh.Centroid.Y:F1}";
		}
		if (ViewModel.CurrentMesh == null || !(ViewModel.CurrentMesh.TotalArea > 1.0))
		{
			return;
		}
		double num = 0.0;
		foreach (SectionRebarPoint rebar in ViewModel.CurrentMesh.Rebars)
		{
			num += rebar.Area;
		}
		double value = num / ViewModel.CurrentMesh.TotalArea * 100.0;
		if (RhoSteelBadge != null)
		{
			RhoSteelBadge.Text = $"μ = {value:F2}%";
		}
		if (TotalSteelLbl != null)
		{
			TotalSteelLbl.Text = $"{ViewModel.CurrentMesh.Rebars.Count} thanh — {Math.Round(num):N0} mm²";
		}
	}

	private void Cf0Nno6jNuW(object sender, RoutedEventArgs e)
	{
		try
		{
			GetVachEtabsWindow getVachEtabsWindow2 = new GetVachEtabsWindow(this);
			getVachEtabsWindow2.Owner = this;
			getVachEtabsWindow2.ShowDialog();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Khong the ket noi ETABS: " + ex.Message, "Thong bao", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void d8aNnkKKVC1(object sender, RoutedEventArgs e)
	{
		if (!BKBNsErw6sZ)
		{
			ViewModel.aCXjtXwFP48();
			y6FNn4Yi4Xw();
			UpdateCanvas();
		}
	}

	private void VW3NnAbA3vv(object sender, RoutedEventArgs e)
	{
		if (!BKBNsErw6sZ && ViewModel != null)
		{
			ViewModel.KaDjtIhFqJL();
			jcFNsBZbhSa(sender, e);
			int count = ViewModel.BatchSummaryResults.Count;
			int num = Enumerable.Count(ViewModel.BatchSummaryResults, (PierCheckResultItem r) => r.IsOverallPassed);
			int num2 = count - num;
			if (num2 <= 0)
			{
				MessageBox.Show($"Hoan tat tinh toan {count} cau kien vach theo tang!\n• 100% vach deu DAT yeu cau an toan TCVN 5574:2018 & TCVN 9386:2012.", "Tong Hop Kiem Toan Vach", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			MessageBox.Show($"Hoan tat tinh toan {count} cau kien vach theo tang!\n• Dat yeu cau: {num}\n• Vuot tai: {num2} (Can kiem tra tang tiet dien hoac tang thep).", "Tong Hop Kiem Toan Vach", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
	}

	private void x1mNnFEKnSS(object sender, RoutedEventArgs e)
	{
		SfINnYWUAeI(sender, e);
	}

	private void SfINnYWUAeI(object sender, RoutedEventArgs e)
	{
		if (ViewModel?.KtvParams != null)
		{
			(bool, double, double, int, double) tuple = ViewModel.zumjtSsKq50();
			mIcNsVNbZZ2();
			y6FNn4Yi4Xw();
			UpdateCanvas();
			if (!tuple.Item1)
			{
				MessageBox.Show($"Da tang thep len muc toi da (Nhom A: O{(int)tuple.Item2}, Nhom B: O{(int)tuple.Item3}a{tuple.Item4}) nhung CF = {tuple.Item5:F3} van vuot tai!\n" + "Khuyen nghi: Vui long tang be day vach hoac tang cap do ben be tong de dam bao kha nang chiu luc.", "Canh Bao Vuot Tai", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else
			{
				MessageBox.Show($"Tu dong toi uu thep thanh cong cho {ViewModel.SelectedPier} ({ViewModel.SelectedStory})!\n• Thep bien (Nhom A): O{(int)tuple.Item2}\n• Thep than (Nhom B): O{(int)tuple.Item3}a{tuple.Item4}\n• CF max = {tuple.Item5:F3} <= 0.95 (Dat yeu cau an toan TCVN 5574:2018)", "Toi Uu Cot Thep", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
	}

	private void du7Nnd2MNgi(object sender, RoutedEventArgs e)
	{
		if (ViewModel != null)
		{
			int value = ViewModel.KdXjtWmcKkv();
			mIcNsVNbZZ2();
			y6FNn4Yi4Xw();
			UpdateCanvas();
			MessageBox.Show($"Da toi uu thep cho {ViewModel.SelectedPier} qua tat ca cac tang!\n• Da cap nhat {value} dai tang trong bang Story Rules theo noi luc giam dan tu chan den dinh thap.", "Toi Uu Thep Theo Tang", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void KlSNnpVck9a(object sender, RoutedEventArgs e)
	{
		if (ViewModel != null)
		{
			int value = ViewModel.gLYjt2TGn8u();
			y6FNn4Yi4Xw();
			UpdateCanvas();
			MessageBox.Show($"Đã gán nhanh cấu hình tiết diện & cốt thép cho {value} tầng của vách {ViewModel.SelectedPier}!\n• Thép biên (A): Ø{ViewModel.KtvParams.DiameterGroupA:F0} ({ViewModel.KtvParams.BarsPerBoundaryCorner} thanh/góc, Lb={ViewModel.KtvParams.BoundaryLengthLb:F0}mm)\n• Thép thân (B): Ø{ViewModel.KtvParams.DiameterGroupB:F0}a{ViewModel.KtvParams.SpacingGroupB}\n" + "Tất cả các tầng của vách này đã được đồng bộ 100%.", "Gán Nhanh Nhiều Tầng", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void acqNnta8jwb(object sender, RoutedEventArgs e)
	{
		KlSNnpVck9a(sender, e);
	}

	private void uiCNnzgH4OV(object sender, RoutedEventArgs e)
	{
		if (ViewModel != null)
		{
			var (num, value) = ViewModel.Gbmjt8oDqHH();
			jcFNsBZbhSa(sender, e);
			if (num == 0)
			{
				MessageBox.Show("100% cac vach trong cong trinh deu da DAT yeu cau an toan (CF <= 1.0)!", "Kiem Toan Toan Bo Cong Trinh", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				return;
			}
			MessageBox.Show($"Da quet toan bo cong trinh: Phat hien {num} vach vuot tai.\n• Da tu dong nang cap thep cho {value} dai tang.\n" + "Vui long kiem tra bang Tong Hop Cong Trinh ben duoi.", "Toi Uu Hang Loat Toan Bo Vach", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
	}

	private void mIcNsVNbZZ2()
	{
		if (DiaGroupACb != null)
		{
			for (int i = 0; i < ((ItemsControl)DiaGroupACb).Items.Count; i++)
			{
				if (((ItemsControl)DiaGroupACb).Items[i] is ComboBoxItem comboBoxItem && comboBoxItem.Content.ToString().Contains($"Ø{(int)ViewModel.KtvParams.DiameterGroupA}"))
				{
					((Selector)DiaGroupACb).SelectedIndex = i;
					break;
				}
			}
		}
		if (DiaGroupBCb == null)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			if (num < ((ItemsControl)DiaGroupBCb).Items.Count)
			{
				if (((ItemsControl)DiaGroupBCb).Items[num] is ComboBoxItem comboBoxItem2 && comboBoxItem2.Content.ToString().Contains($"Ø{(int)ViewModel.KtvParams.DiameterGroupB}"))
				{
					break;
				}
				num++;
				continue;
			}
			return;
		}
		((Selector)DiaGroupBCb).SelectedIndex = num;
	}

	private void qxZNsnx7OIa(object sender, RoutedEventArgs e)
	{
		try
		{
			bool flag;
			string text = ((flag = BatchSummaryContainer != null && ((UIElement)BatchSummaryContainer).Visibility == Visibility.Visible) ? Path.Combine(Path.GetTempPath(), $"TongHop_KiemToan_Vach_CongTrinh_{DateTime.Now:yyyyMMdd_HHmmss}.html") : Path.Combine(Path.GetTempPath(), $"ThuyetMinh_Vach_{ViewModel.SelectedPier}_{ViewModel.SelectedStory}_{DateTime.Now:yyyyMMdd_HHmmss}.html"));
			string contents = ((!flag) ? YwoNssTbCY3() : gPQNsLIgyIc());
			File.WriteAllText(text, contents, Encoding.UTF8);
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
		catch (Exception ex)
		{
			MessageBox.Show("Loi khi xuat thuyet minh: " + ex.Message, "Loi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private string YwoNssTbCY3()
	{
		string xTeBKIoT2V5 = ViewModel.SelectedPier;
		PierSectionItem? pierSectionItem2 = ViewModel.Walls.FirstOrDefault();
		object obj;
		if (pierSectionItem2 == null)
		{
			obj = null;
		}
		else
		{
			obj = pierSectionItem2.ConcreteGrade;
			if (obj != null)
			{
				goto IL_0036;
			}
		}
		obj = "B30";
		goto IL_0036;
		IL_005d:
		object obj2;
		SteelGradeInfo wIWiAANx8TOu1f0IVHqU_ = SteelGradeInfo.EBdNxu6Jj2q((string)obj2);
		List<string> list = (from s in (from f in ViewModel.Forces
				where f.IsChecked && f.PierName.Equals(xTeBKIoT2V5, StringComparison.OrdinalIgnoreCase)
				select f.Story).Distinct()
			orderby s
			select s).ToList();
		if (list.Count == 0)
		{
			list.Add(ViewModel.SelectedStory);
		}
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		int num = 1;
		WallSectionGeometry ktvParams = ViewModel.KtvParams;
		MeshedSectionData meshedSectionData = null;
		PierForceDemand pierForceDemand = null;
		ConcreteGradeInfo concreteGradeInfo;
		foreach (string PUfBKuuyjWw in list)
		{
			PierSectionItem pierSectionItem3 = ViewModel.Walls.FirstOrDefault((PierSectionItem w) => w.PierName.Equals(xTeBKIoT2V5, StringComparison.OrdinalIgnoreCase) && w.Story.Equals(PUfBKuuyjWw, StringComparison.OrdinalIgnoreCase)) ?? ViewModel.Walls.FirstOrDefault((PierSectionItem w) => w.PierName.Equals(xTeBKIoT2V5, StringComparison.OrdinalIgnoreCase));
			WallSectionGeometry wallSectionGeometry = new WallSectionGeometry();
			wallSectionGeometry.ShapeType = ktvParams.ShapeType;
			wallSectionGeometry.Lx = ktvParams.Lx;
			wallSectionGeometry.Ly = ktvParams.Ly;
			wallSectionGeometry.T1 = ktvParams.T1;
			wallSectionGeometry.T2 = ktvParams.T2;
			wallSectionGeometry.T3 = ktvParams.T3;
			wallSectionGeometry.T4 = ktvParams.T4;
			wallSectionGeometry.L1 = ktvParams.L1;
			wallSectionGeometry.L2 = ktvParams.L2;
			wallSectionGeometry.RectL = ktvParams.RectL;
			wallSectionGeometry.RectT = ktvParams.RectT;
			wallSectionGeometry.Cover = ktvParams.Cover;
			wallSectionGeometry.BoundaryLengthLb = ktvParams.BoundaryLengthLb;
			wallSectionGeometry.DiameterGroupA = ktvParams.DiameterGroupA;
			wallSectionGeometry.BarsPerBoundaryCorner = ktvParams.BarsPerBoundaryCorner;
			wallSectionGeometry.DiameterGroupB = ktvParams.DiameterGroupB;
			wallSectionGeometry.SpacingGroupB = ktvParams.SpacingGroupB;
			if (pierSectionItem3 != null)
			{
				if (!(pierSectionItem3.Length <= 0.0))
				{
					wallSectionGeometry.RectL = pierSectionItem3.Length;
				}
				if (!(pierSectionItem3.Thickness <= 0.0))
				{
					wallSectionGeometry.RectT = pierSectionItem3.Thickness;
					double num2 = (wallSectionGeometry.T4 = pierSectionItem3.Thickness);
					double num3 = (wallSectionGeometry.T3 = num2);
					double t = (wallSectionGeometry.T2 = num3);
					wallSectionGeometry.T1 = t;
				}
				if (!(pierSectionItem3.BoundaryRebarDia <= 0.0))
				{
					wallSectionGeometry.DiameterGroupA = pierSectionItem3.BoundaryRebarDia;
				}
				if (!(pierSectionItem3.DistributedRebarDia <= 0.0))
				{
					wallSectionGeometry.DiameterGroupB = pierSectionItem3.DistributedRebarDia;
				}
				if (!(pierSectionItem3.RebarSpacing <= 0.0))
				{
					wallSectionGeometry.SpacingGroupB = pierSectionItem3.RebarSpacing;
				}
				if (!(pierSectionItem3.BoundaryLength <= 0.0))
				{
					wallSectionGeometry.BoundaryLengthLb = pierSectionItem3.BoundaryLength;
				}
			}
			if (ViewModel.StoryRules != null && ViewModel.StoryRules.Count > 0)
			{
				StoryRebarRule storyRebarRule2 = ViewModel.StoryRules.FirstOrDefault((StoryRebarRule r) => r.s1JNxJeJdBo(PUfBKuuyjWw));
				if (storyRebarRule2 != null)
				{
					wallSectionGeometry.DiameterGroupA = storyRebarRule2.DiameterGroupA;
					wallSectionGeometry.DiameterGroupB = storyRebarRule2.DiameterGroupB;
					wallSectionGeometry.SpacingGroupB = storyRebarRule2.SpacingGroupB;
					wallSectionGeometry.BoundaryLengthLb = storyRebarRule2.BoundaryLengthLb;
				}
			}
			MeshedSectionData meshedSectionData2 = WallSectionMesher.oZ8NmcayNkx(wallSectionGeometry);
			if (meshedSectionData == null)
			{
				meshedSectionData = meshedSectionData2;
			}
			InteractionDiagramCalculator etgs8GNmYRsyVyPMCJGB_ = new InteractionDiagramCalculator(meshedSectionData2, concreteGradeInfo, wIWiAANx8TOu1f0IVHqU_);
			List<PierForceInputItem> list2 = ViewModel.Forces.Where((PierForceInputItem f) => f.IsChecked && f.PierName.Equals(xTeBKIoT2V5, StringComparison.OrdinalIgnoreCase) && f.Story.Equals(PUfBKuuyjWw, StringComparison.OrdinalIgnoreCase)).ToList();
			if (list2.Count == 0)
			{
				list2 = ViewModel.Forces.Where((PierForceInputItem f) => f.IsChecked && f.PierName.Equals(xTeBKIoT2V5, StringComparison.OrdinalIgnoreCase)).ToList();
			}
			double num6 = 0.0;
			double num7 = 0.0;
			PierForceDemand pierForceDemand2 = null;
			foreach (PierForceInputItem item in list2)
			{
				double double_ = 0.0 - item.P;
				PierForceDemand pierForceDemand3 = PierDemandBuilder.CwjNj1ummtF(item.Story, item.PierName, item.LoadCombo, item.Location, double_, item.M3, item.M2, item.V2, item.V3, etgs8GNmYRsyVyPMCJGB_, concreteGradeInfo, meshedSectionData2.TotalArea);
				if (!(pierForceDemand3.CapacityFactor <= num6))
				{
					num6 = pierForceDemand3.CapacityFactor;
					pierForceDemand2 = pierForceDemand3;
				}
				if (pierForceDemand3.SeismicAxialRatio > num7)
				{
					num7 = pierForceDemand3.SeismicAxialRatio;
				}
			}
			if (pierForceDemand2 == null && list2.Count > 0)
			{
				PierForceInputItem pierForceInputItem2 = list2[0];
				pierForceDemand2 = PierDemandBuilder.CwjNj1ummtF(pierForceInputItem2.Story, pierForceInputItem2.PierName, pierForceInputItem2.LoadCombo, pierForceInputItem2.Location, 0.0 - pierForceInputItem2.P, pierForceInputItem2.M3, pierForceInputItem2.M2, pierForceInputItem2.V2, pierForceInputItem2.V3, etgs8GNmYRsyVyPMCJGB_, concreteGradeInfo, meshedSectionData2.TotalArea);
			}
			if (pierForceDemand == null)
			{
				pierForceDemand = pierForceDemand2;
			}
			object obj3;
			if (pierForceDemand2 != null)
			{
				obj3 = pierForceDemand2.ComboName;
				if (obj3 != null)
				{
					goto IL_0492;
				}
			}
			else
			{
				obj3 = null;
			}
			obj3 = "CB1";
			goto IL_0492;
			IL_0492:
			string text = (string)obj3;
			object obj4;
			if (pierForceDemand2 != null)
			{
				obj4 = pierForceDemand2.Station;
				if (obj4 != null)
				{
					goto IL_04ac;
				}
			}
			else
			{
				obj4 = null;
			}
			obj4 = "Bottom";
			goto IL_04ac;
			IL_04ac:
			string text2 = (string)obj4;
			string value = ((!string.IsNullOrEmpty(text2) && text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) < 0) ? (text + " (" + text2 + ")") : text);
			double value2 = pierForceDemand2?.DemandN ?? 0.0;
			double num8 = pierForceDemand2?.DemandMx ?? 0.0;
			double num9 = pierForceDemand2?.DemandMy ?? 0.0;
			double num10 = Math.Sqrt(num8 * num8 + num9 * num9);
			_ = pierForceDemand2?.CapacityN;
			double value3 = pierForceDemand2?.CapacityMt ?? 0.0;
			double num11 = pierForceDemand2?.CapacityFactor ?? 0.0;
			double num12 = pierForceDemand2?.SeismicAxialRatio ?? 0.0;
			double num13 = pierForceDemand2?.EtaX ?? 1.0;
			string value4 = ((!(num11 > 1.0) && num12 <= 0.4) ? "<span class='highlight'>ĐẠT</span>" : "<span class='danger'>VƯỢT</span>");
			string value5 = $"Ø{wallSectionGeometry.DiameterGroupA:F0} ({wallSectionGeometry.BarsPerBoundaryCorner}c/góc, Lb={wallSectionGeometry.BoundaryLengthLb:F0})";
			string value6 = $"Ø{wallSectionGeometry.DiameterGroupB:F0}a{wallSectionGeometry.SpacingGroupB}";
			string value7 = ((wallSectionGeometry.ShapeType != WallSectionShapeType.Shape401) ? $"{wallSectionGeometry.RectL:F0}x{wallSectionGeometry.RectT:F0}" : $"{wallSectionGeometry.Lx:F0}x{wallSectionGeometry.Ly:F0}x{wallSectionGeometry.T1:F0}");
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder stringBuilder4 = stringBuilder3;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(612, 16, stringBuilder3);
			handler.AppendLiteral("\r\n            <tr>\r\n                <td class='text-center'>");
			handler.AppendFormatted(num++);
			handler.AppendLiteral("</td>\r\n                <td class='text-center'><strong>");
			handler.AppendFormatted(PUfBKuuyjWw);
			handler.AppendLiteral("</strong></td>\r\n                <td class='text-center'>");
			handler.AppendFormatted(value7);
			handler.AppendLiteral("</td>\r\n                <td class='text-center'>");
			handler.AppendFormatted(value5);
			handler.AppendLiteral("</td>\r\n                <td class='text-center'>");
			handler.AppendFormatted(value6);
			handler.AppendLiteral("</td>\r\n                <td class='text-left'>");
			handler.AppendFormatted(value);
			handler.AppendLiteral("</td>\r\n                <td>");
			handler.AppendFormatted(value2, "F0");
			handler.AppendLiteral("</td>\r\n                <td>");
			handler.AppendFormatted(num8, "F0");
			handler.AppendLiteral("</td>\r\n                <td>");
			handler.AppendFormatted(num9, "F0");
			handler.AppendLiteral("</td>\r\n                <td>");
			handler.AppendFormatted(num10, "F0");
			handler.AppendLiteral("</td>\r\n                <td>");
			handler.AppendFormatted(value3, "F0");
			handler.AppendLiteral("</td>\r\n                <td class='text-center ");
			handler.AppendFormatted((num11 > 1.0) ? "danger" : "highlight");
			handler.AppendLiteral("'>");
			handler.AppendFormatted(num11, "F3");
			handler.AppendLiteral("</td>\r\n                <td class='text-center ");
			handler.AppendFormatted((num12 > 0.4) ? "danger" : "highlight");
			handler.AppendLiteral("'>");
			handler.AppendFormatted(num12, "F3");
			handler.AppendLiteral("</td>\r\n                <td class='text-center'>");
			handler.AppendFormatted(value4);
			handler.AppendLiteral("</td>\r\n            </tr>");
			stringBuilder4.AppendLine(ref handler);
			stringBuilder3 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder3;
			handler = new StringBuilder.AppendInterpolatedStringHandler(1545, 22, stringBuilder3);
			handler.AppendLiteral("\r\n    <div class='story-card'>\r\n        <div class='story-header'>\r\n            <span>TẦNG: <strong>");
			handler.AppendFormatted(PUfBKuuyjWw);
			handler.AppendLiteral("</strong> &bull; TIẾT DIỆN: <strong>");
			handler.AppendFormatted(value7);
			handler.AppendLiteral(" mm</strong> &bull; COMBO CHI PHỐI: <strong>");
			handler.AppendFormatted(value);
			handler.AppendLiteral("</strong></span>\r\n            <span>KẾT LUẬN: ");
			handler.AppendFormatted(value4);
			handler.AppendLiteral("</span>\r\n        </div>\r\n        <div class='story-body'>\r\n            <div class='rebar-grid'>\r\n                <div class='rebar-col'>\r\n                    <strong>CỐT THÉP VÙNG BIÊN (NHÓM A):</strong><br/>\r\n                    &bull; Đường kính: <strong>Ø");
			handler.AppendFormatted(wallSectionGeometry.DiameterGroupA, "F0");
			handler.AppendLiteral("</strong> &bull; Số lượng: <strong>");
			handler.AppendFormatted(wallSectionGeometry.BarsPerBoundaryCorner);
			handler.AppendLiteral(" thanh / góc biên</strong><br/>\r\n                    &bull; Chiều dài đoạn biên gia cường: <strong>Lb = ");
			handler.AppendFormatted(wallSectionGeometry.BoundaryLengthLb, "F0");
			handler.AppendLiteral(" mm</strong>\r\n                </div>\r\n                <div class='rebar-col'>\r\n                    <strong>CỐT THÉP VÙNG THÂN (NHÓM B):</strong><br/>\r\n                    &bull; Lưới thép phân bố 2 lớp: <strong>Ø");
			handler.AppendFormatted(wallSectionGeometry.DiameterGroupB, "F0");
			handler.AppendLiteral("a");
			handler.AppendFormatted(wallSectionGeometry.SpacingGroupB);
			handler.AppendLiteral("</strong> (s = ");
			handler.AppendFormatted(wallSectionGeometry.SpacingGroupB);
			handler.AppendLiteral(" mm)<br/>\r\n                    &bull; Lớp bê tông bảo vệ: <strong>abv = ");
			handler.AppendFormatted(wallSectionGeometry.Cover);
			handler.AppendLiteral(" mm</strong>\r\n                </div>\r\n            </div>\r\n            <div class='calc-summary'>\r\n                &bull; Lực dọc: <strong>N_Ed = ");
			handler.AppendFormatted(value2, "F0");
			handler.AppendLiteral(" kN</strong> &bull; Moment bậc I: <strong>M_I = ");
			handler.AppendFormatted(Math.Round(num10 / Math.Max(1.0, num13)), "F0");
			handler.AppendLiteral(" kNm</strong> &bull; Hệ số uốn dọc: <strong>η = ");
			handler.AppendFormatted(num13, "F3");
			handler.AppendLiteral("</strong><br/>\r\n                &bull; Moment tính toán bậc II: <strong>M_Ed = ");
			handler.AppendFormatted(num10, "F0");
			handler.AppendLiteral(" kNm</strong> (Mx = ");
			handler.AppendFormatted(num8, "F0");
			handler.AppendLiteral(", My = ");
			handler.AppendFormatted(num9, "F0");
			handler.AppendLiteral(")<br/>\r\n                &bull; Khả năng chịu uốn giới hạn: <strong>M_Rd = ");
			handler.AppendFormatted(value3, "F0");
			handler.AppendLiteral(" kNm</strong> &bull; <strong>Hệ số khả năng chịu lực: CF = ");
			handler.AppendFormatted(num11, "F3");
			handler.AppendLiteral(" ");
			handler.AppendFormatted((num11 > 1.0) ? "> 1.00 (VƯỢT)" : "≤ 1.00 (ĐẠT)");
			handler.AppendLiteral("</strong><br/>\r\n                &bull; Tỉ số nén danh định kháng chấn: <strong>ν = ");
			handler.AppendFormatted(num12, "F3");
			handler.AppendLiteral(" ");
			handler.AppendFormatted((num12 > 0.4) ? "> 0.40 (VƯỢT)" : "≤ 0.40 (ĐẠT KHÁNG CHẤN DCM)");
			handler.AppendLiteral("</strong>\r\n            </div>\r\n        </div>\r\n    </div>");
			stringBuilder5.AppendLine(ref handler);
		}
		double num14 = pierForceDemand?.DemandMx ?? 0.0;
		double num15 = pierForceDemand?.DemandMy ?? 0.0;
		double num16 = ((Math.Sqrt(num14 * num14 + num15 * num15) <= 0.0001) ? 0.0 : (Math.Atan2(num15, num14) * 180.0 / Math.PI));
		if (!(num16 >= 0.0))
		{
			num16 += 360.0;
		}
		double double_2 = 0.35 * ((ktvParams.ShapeType != WallSectionShapeType.Rect) ? Math.Max(ktvParams.Lx, ktvParams.Ly) : ktvParams.RectL);
		string value8 = UFUNsHeLWwv(ktvParams, meshedSectionData ?? ViewModel.CurrentMesh, num16, double_2);
		string value9 = ngENsUP6xaT(ViewModel.CurrentHorizontalSlice, num14, num15, pierForceDemand?.CapacityFactor ?? 0.8);
		return $"<!DOCTYPE html>\r\n<html>\r\n<head>\r\n    <meta charset='utf-8'/>\r\n    <title>Thuyết Minh Tính Toán Vách BTCT - {xTeBKIoT2V5}</title>\r\n    <style>\r\n        body {{ font-family: 'Segoe UI', Arial, sans-serif; font-size: 12px; line-height: 1.5; padding: 25px 35px; color: #0f172a; background: #ffffff; }}\r\n        h1 {{ font-size: 16px; color: #0f766e; text-align: center; margin-bottom: 3px; text-transform: uppercase; font-weight: 700; }}\r\n        p.subtitle {{ text-align: center; font-style: italic; color: #64748b; margin-top: 0; margin-bottom: 16px; font-size: 11px; }}\r\n        h2 {{ font-size: 13px; color: #0f172a; border-bottom: 2px solid #0d9488; padding-bottom: 3px; margin-top: 18px; margin-bottom: 8px; text-transform: uppercase; font-weight: 700; }}\r\n        table {{ width: 100%; border-collapse: collapse; margin-top: 6px; font-size: 11px; }}\r\n        th, td {{ border: 1px solid #cbd5e1; padding: 5px 6px; text-align: right; }}\r\n        th {{ background: #f8fafc; text-align: center; font-weight: 600; color: #1e293b; }}\r\n        .text-center {{ text-align: center; }}\r\n        .text-left {{ text-align: left; }}\r\n        .highlight {{ color: #16a34a; font-weight: bold; }}\r\n        .danger {{ color: #dc2626; font-weight: bold; }}\r\n        .formula-box {{ background: #f8fafc; border-left: 3px solid #0d9488; padding: 8px 12px; margin: 8px 0; font-family: 'Consolas', monospace; font-size: 11px; }}\r\n        .story-card {{ border: 1px solid #cbd5e1; border-radius: 4px; margin-bottom: 10px; background: #ffffff; break-inside: avoid; }}\r\n        .story-header {{ background: #f1f5f9; padding: 6px 12px; font-size: 11.5px; border-bottom: 1px solid #cbd5e1; display: flex; justify-content: space-between; }}\r\n        .story-body {{ padding: 8px 12px; font-size: 11px; }}\r\n        .rebar-grid {{ display: flex; gap: 15px; margin-bottom: 6px; background: #f8fafc; padding: 6px 10px; border-radius: 3px; }}\r\n        .rebar-col {{ flex: 1; }}\r\n        .calc-summary {{ line-height: 1.6; margin-top: 4px; }}\r\n        .flex-container {{ display: flex; gap: 16px; margin-top: 8px; justify-content: space-around; }}\r\n        .svg-card {{ flex: 1; border: 1px solid #cbd5e1; border-radius: 4px; padding: 8px; text-align: center; background: #ffffff; }}\r\n        .svg-caption {{ font-size: 10.5px; font-weight: 600; color: #475569; margin-top: 4px; }}\r\n    </style>\r\n</head>\r\n<body>\r\n    <h1>THUYẾT MINH TÍNH TOÁN KẾT CẤU VÁCH &amp; LÕI THANG MÁY BTCT</h1>\r\n    <p class='subtitle'>Cấu kiện: <strong>{xTeBKIoT2V5}</strong> (Tất cả các tầng) &bull; Tiêu chuẩn thiết kế: TCVN 5574:2018 &bull; TCVN 9386:2012</p>\r\n\r\n    <h2>1. THÔNG TIN CHUNG &amp; VẬT LIỆU THIẾT KẾ</h2>\r\n    <p>&bull; Tên cấu kiện vách/lõi: <strong>{xTeBKIoT2V5}</strong> &bull; Dạng tiết diện hình học: <strong>{ktvParams.ShapeType}</strong></p>\r\n    <p>&bull; Vật liệu Bê tông: <strong>B30</strong> (Cấp độ bền chịu nén Rb = 17.0 MPa, Rbt = 1.15 MPa, Mô đun đàn hồi Eb = 32,500 MPa, Biến dạng giới hạn nén εb2 = 0.0035).</p>\r\n    <p>&bull; Vật liệu Cốt thép: <strong>CB400-V</strong> (Cường độ tính toán Rs = Rsc = 350 MPa, Cốt đai Rsw = 280 MPa, Mô đun đàn hồi Es = 200,000 MPa, Biến dạng giới hạn kéo εsu = 0.0250).</p>\r\n    <p>&bull; Phương pháp tính toán: <strong>Mô hình biến dạng phi tuyến (Nonlinear Fiber Model)</strong> theo Mục 6.1.4.4 TCVN 5574:2018 và kiểm tra uốn dọc η theo Mục 8.1.2.4.2.</p>\r\n\r\n    <h2>2. BẢN VẼ MINH HỌA TIẾT DIỆN &amp; BIỂU ĐỒ LÁT CẮT KHẢ NĂNG CHỊU LỰC</h2>\r\n    <div class='flex-container'>\r\n        <div class='svg-card'>\r\n            {value8}\r\n            <div class='svg-caption'>Hình 1: Mặt cắt 2D vách, bố trí cốt thép biên (Cam), cốt thép thân (Xanh) &amp; Trục trung hòa NA</div>\r\n        </div>\r\n        <div class='svg-card'>\r\n            {value9}\r\n            <div class='svg-caption'>Hình 2: Mặt bằng lát cắt khả năng chịu uốn Mx - My tại cao độ lực dọc tính toán N_Ed</div>\r\n        </div>\r\n    </div>\r\n\r\n    <h2>3. DIỄN GIẢI KIỂM TOÁN TỪNG TẦNG CỦA VÁCH (TỔ HỢP NGUY HIỂM NHẤT)</h2>\r\n    <p style='font-style: italic; color: #475569; margin-top: -4px;'>Mỗi tầng được kiểm toán qua tất cả các tổ hợp tải trọng và chỉ trình bày tổ hợp nguy hiểm nhất (Max CF) để đảm bảo tinh gọn, rõ ràng:</p>\r\n{stringBuilder}\r\n\r\n    <h2>4. BẢNG TỔNG HỢP KIỂM TOÁN TOÀN BỘ CÁC TẦNG CỦA VÁCH {xTeBKIoT2V5}</h2>\r\n    <table>\r\n        <thead>\r\n            <tr>\r\n                <th rowspan='2'>STT</th>\r\n                <th rowspan='2'>Tầng</th>\r\n                <th rowspan='2'>Kích Thước<br/>(mm)</th>\r\n                <th colspan='2'>Bố Trí Cốt Thép Dọc</th>\r\n                <th rowspan='2'>Combo Nguy Hiểm<br/>(Governing)</th>\r\n                <th rowspan='2'>N<br/>(kN)</th>\r\n                <th rowspan='2'>Mx<br/>(kNm)</th>\r\n                <th rowspan='2'>My<br/>(kNm)</th>\r\n                <th rowspan='2'>M_Ed<br/>(kNm)</th>\r\n                <th rowspan='2'>M_Rd<br/>(kNm)</th>\r\n                <th rowspan='2'>Hệ Số<br/>CF</th>\r\n                <th rowspan='2'>Tỉ Số<br/>&nu;</th>\r\n                <th rowspan='2'>Kết Luận</th>\r\n            </tr>\r\n            <tr>\r\n                <th>Thép Vùng Biên (A)</th>\r\n                <th>Thép Vùng Thân (B)</th>\r\n            </tr>\r\n        </thead>\r\n        <tbody>\r\n{stringBuilder2}\r\n        </tbody>\r\n    </table>\r\n\r\n    <table style='margin-top: 35px; border: none;'>\r\n        <tr style='border: none;'>\r\n            <td style='border: none; text-align: center; width: 33%; font-weight: bold;'>NGƯỜI LẬP THUYẾT MINH<br/><br/><br/><br/>Kỹ sư Kết cấu</td>\r\n            <td style='border: none; text-align: center; width: 33%; font-weight: bold;'>NGƯỜI KIỂM TRA<br/><br/><br/><br/>Chủ trì Kết cấu</td>\r\n            <td style='border: none; text-align: center; width: 33%; font-weight: bold;'>ĐƠN VỊ TƯ VẤN THIẾT KẾ<br/><br/><br/><br/>HtStructural Design System</td>\r\n        </tr>\r\n    </table>\r\n</body>\r\n</html>";
		IL_0036:
		concreteGradeInfo = ConcreteGradeInfo.ihPNx0EvAOQ((string)obj);
		PierSectionItem? pierSectionItem4 = ViewModel.Walls.FirstOrDefault();
		if (pierSectionItem4 != null)
		{
			obj2 = pierSectionItem4.SteelGrade;
			if (obj2 != null)
			{
				goto IL_005d;
			}
		}
		else
		{
			obj2 = null;
		}
		obj2 = "CB400-V";
		goto IL_005d;
	}

	private string UFUNsHeLWwv(WallSectionGeometry wallSectionGeometry_0, MeshedSectionData? mesh, double double_1, double double_2)
	{
		if (mesh == null || mesh.Triangles.Count == 0)
		{
			return "<p>Không có dữ liệu mặt cắt</p>";
		}
		double num = ((wallSectionGeometry_0.ShapeType == WallSectionShapeType.Shape401) ? wallSectionGeometry_0.Lx : wallSectionGeometry_0.RectL);
		double val = ((wallSectionGeometry_0.ShapeType != WallSectionShapeType.Shape401) ? wallSectionGeometry_0.RectT : wallSectionGeometry_0.Ly);
		double value = 420.0;
		double value2 = 260.0;
		double thfBKO2vbwu = Math.Min(340.0 / Math.Max(100.0, num), 180.0 / Math.Max(100.0, val));
		double ffmBK7Swh1a = 210.0;
		double B1wBKqnEDwQ = 130.0;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(158, 2, stringBuilder2);
		handler.AppendLiteral("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 ");
		handler.AppendFormatted(value);
		handler.AppendLiteral(" ");
		handler.AppendFormatted(value2);
		handler.AppendLiteral("' width='100%' height='240' style='background: #ffffff; border: 1px solid #e2e8f0; border-radius: 4px;'>");
		stringBuilder3.AppendLine(ref handler);
		foreach (SectionTriangle triangle in mesh.Triangles)
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(75, 3, stringBuilder2);
			handler.AppendLiteral("  <polygon points='");
			handler.AppendFormatted(i5hNsgOQMs8(triangle.P1));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(i5hNsgOQMs8(triangle.P2));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(i5hNsgOQMs8(triangle.P3));
			handler.AppendLiteral("' fill='#f8fafc' stroke='#cbd5e1' stroke-width='0.5'/>");
			stringBuilder4.AppendLine(ref handler);
		}
		double num2 = double_1 * Math.PI / 180.0;
		double num3 = Math.Cos(num2);
		double num4 = Math.Sin(num2);
		double num5 = double.MinValue;
		foreach (SectionTriangle triangle2 in mesh.Triangles)
		{
			double num6 = triangle2.P1.X * num3 + triangle2.P1.Y * num4;
			double num7 = triangle2.P2.X * num3 + triangle2.P2.Y * num4;
			double num8 = triangle2.P3.X * num3 + triangle2.P3.Y * num4;
			if (!(num6 <= num5))
			{
				num5 = num6;
			}
			if (!(num7 <= num5))
			{
				num5 = num7;
			}
			if (num8 > num5)
			{
				num5 = num8;
			}
		}
		foreach (SectionTriangle item in TriangleClipper.PPGNmJH5LXO(mesh.Triangles, num3, num4, 0.0 - (num5 - double_2)))
		{
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(69, 3, stringBuilder2);
			handler.AppendLiteral("  <polygon points='");
			handler.AppendFormatted(i5hNsgOQMs8(item.P1));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(i5hNsgOQMs8(item.P2));
			handler.AppendLiteral(" ");
			handler.AppendFormatted(i5hNsgOQMs8(item.P3));
			handler.AppendLiteral("' fill='rgba(34, 197, 94, 0.25)' stroke='none'/>");
			stringBuilder5.AppendLine(ref handler);
		}
		double num9 = num5 - double_2;
		double num10 = num9 * num3;
		double num11 = num9 * num4;
		double num12 = 0.0 - num4;
		double num13 = num3;
		double num14 = Math.Max(num, val) * 0.7 + 60.0;
		SectionPoint2D sectionPoint2D2 = new SectionPoint2D(num10 - num12 * num14, num11 - num13 * num14);
		SectionPoint2D sectionPoint2D3 = new SectionPoint2D(num10 + num12 * num14, num11 + num13 * num14);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(92, 4, stringBuilder2);
		handler.AppendLiteral("  <line x1='");
		handler.AppendFormatted(ffmBK7Swh1a + sectionPoint2D2.X * thfBKO2vbwu, "F1");
		handler.AppendLiteral("' y1='");
		handler.AppendFormatted(B1wBKqnEDwQ - sectionPoint2D2.Y * thfBKO2vbwu, "F1");
		handler.AppendLiteral("' x2='");
		handler.AppendFormatted(ffmBK7Swh1a + sectionPoint2D3.X * thfBKO2vbwu, "F1");
		handler.AppendLiteral("' y2='");
		handler.AppendFormatted(B1wBKqnEDwQ - sectionPoint2D3.Y * thfBKO2vbwu, "F1");
		handler.AppendLiteral("' stroke='#d97706' stroke-width='1.8' stroke-dasharray='6,3'/>");
		stringBuilder6.AppendLine(ref handler);
		foreach (SectionRebarPoint rebar in mesh.Rebars)
		{
			string value3 = ((rebar.Group == RebarGroupType.GroupA) ? "#d97706" : "#0284c7");
			double value4 = Math.Max(2.0, rebar.Diameter / 2.0 * thfBKO2vbwu * 0.85);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder7 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(72, 4, stringBuilder2);
			handler.AppendLiteral("  <circle cx='");
			handler.AppendFormatted(ffmBK7Swh1a + rebar.Coordinate.X * thfBKO2vbwu, "F1");
			handler.AppendLiteral("' cy='");
			handler.AppendFormatted(B1wBKqnEDwQ - rebar.Coordinate.Y * thfBKO2vbwu, "F1");
			handler.AppendLiteral("' r='");
			handler.AppendFormatted(value4, "F1");
			handler.AppendLiteral("' fill='");
			handler.AppendFormatted(value3);
			handler.AppendLiteral("' stroke='#0f172a' stroke-width='0.6'/>");
			stringBuilder7.AppendLine(ref handler);
		}
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(90, 4, stringBuilder2);
		handler.AppendLiteral("  <line x1='");
		handler.AppendFormatted(ffmBK7Swh1a - 40.0);
		handler.AppendLiteral("' y1='");
		handler.AppendFormatted(B1wBKqnEDwQ);
		handler.AppendLiteral("' x2='");
		handler.AppendFormatted(ffmBK7Swh1a + 40.0);
		handler.AppendLiteral("' y2='");
		handler.AppendFormatted(B1wBKqnEDwQ);
		handler.AppendLiteral("' stroke='#ef4444' stroke-width='1' stroke-dasharray='4,2'/>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(90, 4, stringBuilder2);
		handler.AppendLiteral("  <line x1='");
		handler.AppendFormatted(ffmBK7Swh1a);
		handler.AppendLiteral("' y1='");
		handler.AppendFormatted(B1wBKqnEDwQ - 40.0);
		handler.AppendLiteral("' x2='");
		handler.AppendFormatted(ffmBK7Swh1a);
		handler.AppendLiteral("' y2='");
		handler.AppendFormatted(B1wBKqnEDwQ + 40.0);
		handler.AppendLiteral("' stroke='#ef4444' stroke-width='1' stroke-dasharray='4,2'/>");
		stringBuilder9.AppendLine(ref handler);
		stringBuilder.AppendLine("</svg>");
		return stringBuilder.ToString();
		string i5hNsgOQMs8(SectionPoint2D sectionPoint2D_0)
		{
			return $"{ffmBK7Swh1a + sectionPoint2D_0.X * thfBKO2vbwu:F1},{B1wBKqnEDwQ - sectionPoint2D_0.Y * thfBKO2vbwu:F1}";
		}
	}

	private string ngENsUP6xaT(List<InteractionPoint>? slice, double double_1, double double_2, double double_3)
	{
		double num = 420.0;
		double num2 = 260.0;
		double num3 = 210.0;
		double num4 = 130.0;
		double num5 = 1200.0;
		if (slice != null && slice.Count > 0)
		{
			foreach (InteractionPoint item in slice)
			{
				if (!(Math.Abs(item.Mx) <= num5))
				{
					num5 = Math.Abs(item.Mx);
				}
				if (Math.Abs(item.My) > num5)
				{
					num5 = Math.Abs(item.My);
				}
			}
		}
		if (!(Math.Abs(double_1) * 1.2 <= num5))
		{
			num5 = Math.Abs(double_1) * 1.2;
		}
		if (!(Math.Abs(double_2) * 1.2 <= num5))
		{
			num5 = Math.Abs(double_2) * 1.2;
		}
		num5 *= 1.25;
		double num6 = Math.Min(num, num2) / 2.0 - 30.0;
		double num7 = num6 / num5;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder3 = stringBuilder2;
		StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(158, 2, stringBuilder2);
		handler.AppendLiteral("<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 ");
		handler.AppendFormatted(num);
		handler.AppendLiteral(" ");
		handler.AppendFormatted(num2);
		handler.AppendLiteral("' width='100%' height='240' style='background: #ffffff; border: 1px solid #e2e8f0; border-radius: 4px;'>");
		stringBuilder3.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder4 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(74, 3, stringBuilder2);
		handler.AppendLiteral("  <circle cx='");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("' cy='");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("' r='");
		handler.AppendFormatted(num6 * 0.5, "F1");
		handler.AppendLiteral("' fill='none' stroke='#e2e8f0' stroke-width='1'/>");
		stringBuilder4.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder5 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(74, 3, stringBuilder2);
		handler.AppendLiteral("  <circle cx='");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("' cy='");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("' r='");
		handler.AppendFormatted(num6, "F1");
		handler.AppendLiteral("' fill='none' stroke='#e2e8f0' stroke-width='1'/>");
		stringBuilder5.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder6 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(69, 4, stringBuilder2);
		handler.AppendLiteral("  <line x1='");
		handler.AppendFormatted(num3 - num6 - 15.0);
		handler.AppendLiteral("' y1='");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("' x2='");
		handler.AppendFormatted(num3 + num6 + 15.0);
		handler.AppendLiteral("' y2='");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("' stroke='#94a3b8' stroke-width='1.2'/>");
		stringBuilder6.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder7 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(69, 4, stringBuilder2);
		handler.AppendLiteral("  <line x1='");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("' y1='");
		handler.AppendFormatted(num4 + num6 + 15.0);
		handler.AppendLiteral("' x2='");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("' y2='");
		handler.AppendFormatted(num4 - num6 - 15.0);
		handler.AppendLiteral("' stroke='#94a3b8' stroke-width='1.2'/>");
		stringBuilder7.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder8 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(80, 2, stringBuilder2);
		handler.AppendLiteral("  <text x='");
		handler.AppendFormatted(num3 + num6 + 18.0);
		handler.AppendLiteral("' y='");
		handler.AppendFormatted(num4 + 4.0);
		handler.AppendLiteral("' fill='#475569' font-size='10' font-family='Consolas'>Mx</text>");
		stringBuilder8.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder9 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(80, 2, stringBuilder2);
		handler.AppendLiteral("  <text x='");
		handler.AppendFormatted(num3 - 8.0);
		handler.AppendLiteral("' y='");
		handler.AppendFormatted(num4 - num6 - 18.0);
		handler.AppendLiteral("' fill='#475569' font-size='10' font-family='Consolas'>My</text>");
		stringBuilder9.AppendLine(ref handler);
		if (slice != null && slice.Count > 2)
		{
			StringBuilder stringBuilder10 = new StringBuilder();
			for (int i = 0; i < slice.Count; i++)
			{
				double value = num3 + slice[i].Mx * num7;
				double value2 = num4 - slice[i].My * num7;
				if (i != 0)
				{
					stringBuilder2 = stringBuilder10;
					StringBuilder stringBuilder11 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder2);
					handler.AppendLiteral("L ");
					handler.AppendFormatted(value, "F1");
					handler.AppendLiteral(" ");
					handler.AppendFormatted(value2, "F1");
					handler.AppendLiteral(" ");
					stringBuilder11.Append(ref handler);
				}
				else
				{
					stringBuilder2 = stringBuilder10;
					StringBuilder stringBuilder12 = stringBuilder2;
					handler = new StringBuilder.AppendInterpolatedStringHandler(4, 2, stringBuilder2);
					handler.AppendLiteral("M ");
					handler.AppendFormatted(value, "F1");
					handler.AppendLiteral(" ");
					handler.AppendFormatted(value2, "F1");
					handler.AppendLiteral(" ");
					stringBuilder12.Append(ref handler);
				}
			}
			stringBuilder10.Append("Z");
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder13 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(80, 1, stringBuilder2);
			handler.AppendLiteral("  <path d='");
			handler.AppendFormatted(stringBuilder10);
			handler.AppendLiteral("' fill='rgba(14, 165, 233, 0.12)' stroke='#0284c7' stroke-width='2'/>");
			stringBuilder13.AppendLine(ref handler);
		}
		double num8 = num3 + double_1 * num7;
		double num9 = num4 - double_2 * num7;
		double num10 = ((double_3 <= 0.0001) ? 1.0 : double_3);
		double num11 = double_1 / num10;
		double num12 = double_2 / num10;
		double num13 = num3 + num11 * num7;
		double num14 = num4 - num12 * num7;
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder14 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(92, 4, stringBuilder2);
		handler.AppendLiteral("  <line x1='");
		handler.AppendFormatted(num3);
		handler.AppendLiteral("' y1='");
		handler.AppendFormatted(num4);
		handler.AppendLiteral("' x2='");
		handler.AppendFormatted(num13, "F1");
		handler.AppendLiteral("' y2='");
		handler.AppendFormatted(num14, "F1");
		handler.AppendLiteral("' stroke='#d97706' stroke-width='1.2' stroke-dasharray='4,3'/>");
		stringBuilder14.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder15 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(80, 2, stringBuilder2);
		handler.AppendLiteral("  <circle cx='");
		handler.AppendFormatted(num8, "F1");
		handler.AppendLiteral("' cy='");
		handler.AppendFormatted(num9, "F1");
		handler.AppendLiteral("' r='5' fill='#d97706' stroke='#ffffff' stroke-width='1.5'/>");
		stringBuilder15.AppendLine(ref handler);
		string value3 = ((double_3 > 1.0) ? "#dc2626" : "#16a34a");
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder16 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(51, 3, stringBuilder2);
		handler.AppendLiteral("  <circle cx='");
		handler.AppendFormatted(num13, "F1");
		handler.AppendLiteral("' cy='");
		handler.AppendFormatted(num14, "F1");
		handler.AppendLiteral("' r='4' fill='");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("' stroke='none'/>");
		stringBuilder16.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder17 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(102, 4, stringBuilder2);
		handler.AppendLiteral("  <text x='");
		handler.AppendFormatted(num8 + 8.0, "F1");
		handler.AppendLiteral("' y='");
		handler.AppendFormatted(num9 - 4.0, "F1");
		handler.AppendLiteral("' fill='#0f172a' font-size='10' font-family='Consolas' font-weight='bold'>L(");
		handler.AppendFormatted(double_1, "F0");
		handler.AppendLiteral(", ");
		handler.AppendFormatted(double_2, "F0");
		handler.AppendLiteral(")</text>");
		stringBuilder17.AppendLine(ref handler);
		stringBuilder2 = stringBuilder;
		StringBuilder stringBuilder18 = stringBuilder2;
		handler = new StringBuilder.AppendInterpolatedStringHandler(95, 5, stringBuilder2);
		handler.AppendLiteral("  <text x='");
		handler.AppendFormatted(num13 + 8.0, "F1");
		handler.AppendLiteral("' y='");
		handler.AppendFormatted(num14 - 4.0, "F1");
		handler.AppendLiteral("' fill='");
		handler.AppendFormatted(value3);
		handler.AppendLiteral("' font-size='10' font-family='Consolas' font-weight='bold'>C(");
		handler.AppendFormatted(num11, "F0");
		handler.AppendLiteral(", ");
		handler.AppendFormatted(num12, "F0");
		handler.AppendLiteral(")</text>");
		stringBuilder18.AppendLine(ref handler);
		stringBuilder.AppendLine("</svg>");
		return stringBuilder.ToString();
	}

	private string gPQNsLIgyIc()
	{
		StringBuilder stringBuilder = new StringBuilder();
		int count = ViewModel.BatchSummaryResults.Count;
		int num = Enumerable.Count(ViewModel.BatchSummaryResults, (PierCheckResultItem r) => r.IsOverallPassed);
		int value = count - num;
		int num2 = 1;
		foreach (PierCheckResultItem batchSummaryResult in ViewModel.BatchSummaryResults)
		{
			string value2 = (batchSummaryResult.IsOverallPassed ? "highlight" : "danger");
			string value3 = (batchSummaryResult.IsOverallPassed ? "ĐẠT" : "VƯỢT");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(514, 14, stringBuilder2);
			handler.AppendLiteral("\r\n            <tr>\r\n                <td class='text-center'>");
			handler.AppendFormatted(num2++);
			handler.AppendLiteral("</td>\r\n                <td class='text-center'><strong>");
			handler.AppendFormatted(batchSummaryResult.PierName);
			handler.AppendLiteral("</strong></td>\r\n                <td class='text-center'>");
			handler.AppendFormatted(batchSummaryResult.Story);
			handler.AppendLiteral("</td>\r\n                <td class='text-center'>");
			handler.AppendFormatted(batchSummaryResult.ShapeName);
			handler.AppendLiteral("</td>\r\n                <td>");
			handler.AppendFormatted(batchSummaryResult.RebarInfo);
			handler.AppendLiteral("</td>\r\n                <td style='text-align: left;'>");
			handler.AppendFormatted(batchSummaryResult.GoverningCombo);
			handler.AppendLiteral("</td>\r\n                <td>");
			handler.AppendFormatted(batchSummaryResult.DemandN, "F0");
			handler.AppendLiteral("</td>\r\n                <td>");
			handler.AppendFormatted(batchSummaryResult.DemandMx, "F0");
			handler.AppendLiteral("</td>\r\n                <td>");
			handler.AppendFormatted(batchSummaryResult.DemandMy, "F0");
			handler.AppendLiteral("</td>\r\n                <td class='");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("'>");
			handler.AppendFormatted(batchSummaryResult.MaxCapacityFactor, "F3");
			handler.AppendLiteral("</td>\r\n                <td>");
			handler.AppendFormatted(batchSummaryResult.MaxSeismicNu, "F3");
			handler.AppendLiteral("</td>\r\n                <td class='text-center ");
			handler.AppendFormatted(value2);
			handler.AppendLiteral("'>");
			handler.AppendFormatted(value3);
			handler.AppendLiteral("</td>\r\n            </tr>");
			stringBuilder2.AppendLine(ref handler);
		}
		return $"<!DOCTYPE html>\r\n<html>\r\n<head>\r\n    <meta charset='utf-8'/>\r\n    <title>Bảng Tổng Hợp Kiểm Toán Vách BTCT Toàn Bộ Công Trình - HtStructural</title>\r\n    <style>\r\n        @page {{ size: A4 landscape; margin: 12mm; }}\r\n        body {{ font-family: 'Segoe UI', Arial, sans-serif; font-size: 11.5px; line-height: 1.4; padding: 20px; color: #222; }}\r\n        h1 {{ font-size: 16px; color: #147D87; text-align: center; margin-bottom: 4px; text-transform: uppercase; }}\r\n        p.subtitle {{ text-align: center; font-style: italic; color: #666; margin-top: 0; margin-bottom: 15px; font-size: 11px; }}\r\n        .summary-box {{ display: flex; justify-content: space-around; background: #F8FAFC; border: 1px solid #CBD5E1; border-radius: 4px; padding: 8px 15px; margin-bottom: 15px; font-size: 12px; }}\r\n        .summary-item {{ font-weight: bold; }}\r\n        table {{ width: 100%; border-collapse: collapse; margin-top: 8px; font-size: 11px; }}\r\n        th, td {{ border: 1px solid #CBD5E1; padding: 5px 6px; text-align: right; }}\r\n        th {{ background: #E2E8F0; text-align: center; font-weight: 600; color: #1E293B; }}\r\n        .text-center {{ text-align: center; }}\r\n        .highlight {{ color: #15803D; font-weight: bold; }}\r\n        .danger {{ color: #DC2626; font-weight: bold; background: #FEF2F2; }}\r\n    </style>\r\n</head>\r\n<body>\r\n    <h1>BẢNG TỔNG HỢP KIỂM TOÁN KHẢ NĂNG CHỊU LỰC TOÀN BỘ VÁCH &amp; LÕI BTCT</h1>\r\n    <p class='subtitle'>Tiêu chuẩn áp dụng: TCVN 5574:2018 &amp; TCVN 9386:2012 &bull; Phương pháp Biểu đồ tương tác 3D biến dạng phi tuyến</p>\r\n\r\n    <div class='summary-box'>\r\n        <div class='summary-item'>Tổng số cấu kiện tính toán: <span style='color: #0284C7;'>{count} cấu kiện</span></div>\r\n        <div class='summary-item'>Đạt yêu cầu an toàn: <span style='color: #16A34A;'>{num} / {count} ({((count <= 0) ? 0.0 : ((double)num * 100.0 / (double)count)):F1}%)</span></div>\r\n        <div class='summary-item'>Vượt tải (Cần tăng thép/tiết diện): <span style='color: #DC2626;'>{value} cấu kiện</span></div>\r\n    </div>\r\n\r\n    <table>\r\n        <thead>\r\n            <tr>\r\n                <th style='width: 35px;'>STT</th>\r\n                <th style='width: 70px;'>Phần Tử</th>\r\n                <th style='width: 80px;'>Tầng</th>\r\n                <th style='width: 85px;'>Tiết Diện</th>\r\n                <th style='width: 140px;'>Bố Trí Thép</th>\r\n                <th>Tổ Hợp Nguy Hiểm Nhất</th>\r\n                <th style='width: 65px;'>N (kN)</th>\r\n                <th style='width: 65px;'>Mx (kNm)</th>\r\n                <th style='width: 65px;'>My (kNm)</th>\r\n                <th style='width: 60px;'>CF Max</th>\r\n                <th style='width: 55px;'>&nu; Max</th>\r\n                <th style='width: 60px;'>Kết Luận</th>\r\n            </tr>\r\n        </thead>\r\n        <tbody>\r\n{stringBuilder}\r\n        </tbody>\r\n    </table>\r\n\r\n    <div style='margin-top: 25px; display: flex; justify-content: space-between; font-size: 11px;'>\r\n        <div><em>* Ghi chú: CF = Max(M_d/M_rd, N_d/N_rd) &le; 1.00; &nu; = N_d/(R_b &bull; A_c) &le; 0.40 theo tiêu chuẩn kháng chấn TCVN 9386.</em></div>\r\n        <div style='text-align: right;'><strong>NGƯỜI LẬP BẢNG TỔNG HỢP</strong><br/><br/><br/>HtStructural Design System</div>\r\n    </div>\r\n</body>\r\n</html>";
	}

	private void gu9NsCn2v73(object sender, SelectionChangedEventArgs e)
	{
		if (!BKBNsErw6sZ && ViewModel != null)
		{
			if (((Selector)PierSelectCb).SelectedItem is ComboBoxItem comboBoxItem)
			{
				string selectedPier = comboBoxItem.Content.ToString().Split(' ')[0];
				ViewModel.SelectedPier = selectedPier;
				q9DNsetTBSE();
			}
			d8aNnkKKVC1(sender, e);
		}
	}

	private void COfNsiIkKLM(object sender, SelectionChangedEventArgs e)
	{
		if (BKBNsErw6sZ || ViewModel == null)
		{
			return;
		}
		if (((Selector)StorySelectCb).SelectedItem is ComboBoxItem comboBoxItem)
		{
			string text = comboBoxItem.Content.ToString();
			string selectedStory = text.Split(' ')[0];
			ViewModel.SelectedStory = selectedStory;
			if (ViewModel.StoryRules != null)
			{
				foreach (StoryRebarRule storyRule in ViewModel.StoryRules)
				{
					if (storyRule.s1JNxJeJdBo(text))
					{
						ViewModel.KtvParams.DiameterGroupA = storyRule.DiameterGroupA;
						ViewModel.KtvParams.DiameterGroupB = storyRule.DiameterGroupB;
						ViewModel.KtvParams.SpacingGroupB = storyRule.SpacingGroupB;
						ViewModel.KtvParams.BoundaryLengthLb = storyRule.BoundaryLengthLb;
						mIcNsVNbZZ2();
						break;
					}
				}
			}
		}
		d8aNnkKKVC1(sender, e);
	}

	private void q9DNsetTBSE()
	{
		if (ShapeTypeCb != null && ViewModel?.KtvParams != null)
		{
			switch (ViewModel.KtvParams.ShapeType)
			{
			case WallSectionShapeType.ShapeC:
				((Selector)ShapeTypeCb).SelectedIndex = 4;
				((UIElement)Shape401FieldsPanel).Visibility = Visibility.Collapsed;
				ShapeTypeBadge.Text = "Chữ C";
				break;
			case WallSectionShapeType.ShapeL:
				((Selector)ShapeTypeCb).SelectedIndex = 2;
				((UIElement)Shape401FieldsPanel).Visibility = Visibility.Collapsed;
				ShapeTypeBadge.Text = "Chữ L";
				break;
			case WallSectionShapeType.Rect:
				((Selector)ShapeTypeCb).SelectedIndex = 1;
				((UIElement)Shape401FieldsPanel).Visibility = Visibility.Collapsed;
				ShapeTypeBadge.Text = "Chữ Nhật";
				break;
			case WallSectionShapeType.Shape401:
				((Selector)ShapeTypeCb).SelectedIndex = 0;
				((UIElement)Shape401FieldsPanel).Visibility = Visibility.Visible;
				ShapeTypeBadge.Text = "Shape 401";
				break;
			case WallSectionShapeType.ShapeT:
				((Selector)ShapeTypeCb).SelectedIndex = 3;
				((UIElement)Shape401FieldsPanel).Visibility = Visibility.Collapsed;
				ShapeTypeBadge.Text = "Chữ T";
				break;
			}
		}
	}

	private void iZbNslHbdeF(object sender, SelectionChangedEventArgs e)
	{
		if (!BKBNsErw6sZ)
		{
			d8aNnkKKVC1(sender, e);
		}
	}

	private void bMkNsMOZpmE(object sender, SelectionChangedEventArgs e)
	{
		if (!BKBNsErw6sZ)
		{
			if (((Selector)ShapeTypeCb).SelectedIndex != 0)
			{
				ViewModel.KtvParams.ShapeType = WallSectionShapeType.Rect;
				((UIElement)Shape401FieldsPanel).Visibility = Visibility.Collapsed;
				ShapeTypeBadge.Text = "Chữ Nhật";
			}
			else
			{
				ViewModel.KtvParams.ShapeType = WallSectionShapeType.Shape401;
				((UIElement)Shape401FieldsPanel).Visibility = Visibility.Visible;
				ShapeTypeBadge.Text = "Shape 401";
			}
			d8aNnkKKVC1(sender, e);
		}
	}

	private void HgGNs9lB7Mj(object sender, SelectionChangedEventArgs e)
	{
		if (!BKBNsErw6sZ)
		{
			d8aNnkKKVC1(sender, e);
		}
	}

	private void y17NsxVqonh(object sender, SelectionChangedEventArgs e)
	{
		if (!BKBNsErw6sZ)
		{
			d8aNnkKKVC1(sender, e);
		}
	}

	private void DdWNsmyi0sh(object sender, SelectionChangedEventArgs e)
	{
		if (BKBNsErw6sZ || ViewModel?.KtvParams == null)
		{
			return;
		}
		if (((Selector)DiaGroupACb).SelectedItem is ComboBoxItem comboBoxItem)
		{
			string text = comboBoxItem.Content.ToString();
			if (!text.Contains("Ø20"))
			{
				if (text.Contains("Ø22"))
				{
					ViewModel.KtvParams.DiameterGroupA = 22.0;
				}
				else if (!text.Contains("Ø25"))
				{
					if (text.Contains("Ø28"))
					{
						ViewModel.KtvParams.DiameterGroupA = 28.0;
					}
					else if (text.Contains("Ø32"))
					{
						ViewModel.KtvParams.DiameterGroupA = 32.0;
					}
				}
				else
				{
					ViewModel.KtvParams.DiameterGroupA = 25.0;
				}
			}
			else
			{
				ViewModel.KtvParams.DiameterGroupA = 20.0;
			}
		}
		d8aNnkKKVC1(sender, e);
	}

	private void dbtNsjeweJ6(object sender, SelectionChangedEventArgs e)
	{
		if (BKBNsErw6sZ || ViewModel?.KtvParams == null)
		{
			return;
		}
		if (((Selector)DiaGroupBCb).SelectedItem is ComboBoxItem comboBoxItem)
		{
			string text = comboBoxItem.Content.ToString();
			if (!text.Contains("Ø12"))
			{
				if (!text.Contains("Ø14"))
				{
					if (text.Contains("Ø16"))
					{
						ViewModel.KtvParams.DiameterGroupB = 16.0;
					}
					else if (text.Contains("Ø18"))
					{
						ViewModel.KtvParams.DiameterGroupB = 18.0;
					}
					else if (text.Contains("Ø20"))
					{
						ViewModel.KtvParams.DiameterGroupB = 20.0;
					}
				}
				else
				{
					ViewModel.KtvParams.DiameterGroupB = 14.0;
				}
			}
			else
			{
				ViewModel.KtvParams.DiameterGroupB = 12.0;
			}
		}
		d8aNnkKKVC1(sender, e);
	}

	private void XYcNsNADyRk(object sender, TextChangedEventArgs e)
	{
		if (!BKBNsErw6sZ)
		{
			d8aNnkKKVC1(sender, e);
		}
	}

	private void hdkNscQceTb(object sender, RoutedEventArgs e)
	{
		jF4NsJhH726((Button)TabCadBtn);
		((UIElement)KtvCanvas).Visibility = Visibility.Visible;
		((WallSectionCanvas)KtvCanvas).OB6jzwqkjq8(KtvCanvasMode.CadSection);
	}

	private void h2gNsTahK1w(object sender, RoutedEventArgs e)
	{
		jF4NsJhH726((Button)TabNaBtn);
		((UIElement)KtvCanvas).Visibility = Visibility.Visible;
		UpdateCanvas();
		((WallSectionCanvas)KtvCanvas).OB6jzwqkjq8(KtvCanvasMode.NeutralAxisZone);
	}

	private void JXWNs3QCXEY(object sender, RoutedEventArgs e)
	{
		jF4NsJhH726((Button)TabSliceBtn);
		((UIElement)KtvCanvas).Visibility = Visibility.Visible;
		UpdateCanvas();
		((WallSectionCanvas)KtvCanvas).OB6jzwqkjq8(KtvCanvasMode.SliceMxMy);
	}

	private void Da0NsZTyIyG(object sender, RoutedEventArgs e)
	{
		jF4NsJhH726((Button)TabPmBtn);
		((UIElement)KtvCanvas).Visibility = Visibility.Visible;
		UpdateCanvas();
		((WallSectionCanvas)KtvCanvas).OB6jzwqkjq8(KtvCanvasMode.PmDiagram);
	}

	private void lIlNsPL66kR(object sender, RoutedEventArgs e)
	{
		jF4NsJhH726((Button)Tab3dBtn);
		((UIElement)KtvCanvas).Visibility = Visibility.Visible;
		UpdateCanvas();
		((WallSectionCanvas)KtvCanvas).OB6jzwqkjq8(KtvCanvasMode.Diagram3D);
	}

	private void XEKNsRaZtek(object sender, RoutedEventArgs e)
	{
		jF4NsJhH726((Button)TabContourBtn);
		((UIElement)KtvCanvas).Visibility = Visibility.Visible;
		UpdateCanvas();
		((WallSectionCanvas)KtvCanvas).OB6jzwqkjq8(KtvCanvasMode.StressStrainContour);
	}

	private void jF4NsJhH726(Button button_0)
	{
		Style style = (Style)FindResource("DefaultButtonStyle");
		Style style2 = (Style)FindResource("PrimaryButtonStyle");
		if (TabCadBtn != null)
		{
			((FrameworkElement)TabCadBtn).Style = style;
		}
		if (TabNaBtn != null)
		{
			((FrameworkElement)TabNaBtn).Style = style;
		}
		if (TabSliceBtn != null)
		{
			((FrameworkElement)TabSliceBtn).Style = style;
		}
		if (TabPmBtn != null)
		{
			((FrameworkElement)TabPmBtn).Style = style;
		}
		if (Tab3dBtn != null)
		{
			((FrameworkElement)Tab3dBtn).Style = style;
		}
		if (TabContourBtn != null)
		{
			((FrameworkElement)TabContourBtn).Style = style;
		}
		if (button_0 != null)
		{
			button_0.Style = style2;
		}
	}

	private void oVcNsDuVTOm(object sender, RoutedEventArgs e)
	{
		whGNswsLo5G((Button)BottomTabForcesBtn);
		PDyNshebJr8((UIElement)ForcesContainer);
	}

	private void XeeNsbb7X0R(object sender, RoutedEventArgs e)
	{
		whGNswsLo5G((Button)BottomTabWallsBtn);
		PDyNshebJr8((UIElement)WallsContainer);
	}

	private void bc2NsvmP9R0(object sender, RoutedEventArgs e)
	{
		whGNswsLo5G((Button)BottomTabResultsBtn);
		PDyNshebJr8((UIElement)KtvResultsContainer);
	}

	private void jcFNsBZbhSa(object sender, RoutedEventArgs e)
	{
		whGNswsLo5G((Button)BottomTabBatchBtn);
		PDyNshebJr8((UIElement)BatchSummaryContainer);
	}

	private void qDGNsGmEjBt(object sender, RoutedEventArgs e)
	{
		whGNswsLo5G((Button)BottomTabRulesBtn);
		PDyNshebJr8((UIElement)StoryRulesContainer);
	}

	private void PDyNshebJr8(UIElement uielement_0)
	{
		if (ForcesContainer != null)
		{
			((UIElement)ForcesContainer).Visibility = Visibility.Collapsed;
		}
		if (WallsContainer != null)
		{
			((UIElement)WallsContainer).Visibility = Visibility.Collapsed;
		}
		if (KtvResultsContainer != null)
		{
			((UIElement)KtvResultsContainer).Visibility = Visibility.Collapsed;
		}
		if (BatchSummaryContainer != null)
		{
			((UIElement)BatchSummaryContainer).Visibility = Visibility.Collapsed;
		}
		if (StoryRulesContainer != null)
		{
			((UIElement)StoryRulesContainer).Visibility = Visibility.Collapsed;
		}
		if (uielement_0 != null)
		{
			uielement_0.Visibility = Visibility.Visible;
		}
	}

	private void whGNswsLo5G(Button button_0)
	{
		Style style = (Style)FindResource("DefaultButtonStyle");
		Style style2 = (Style)FindResource("PrimaryButtonStyle");
		if (BottomTabForcesBtn != null)
		{
			((FrameworkElement)BottomTabForcesBtn).Style = style;
		}
		if (BottomTabWallsBtn != null)
		{
			((FrameworkElement)BottomTabWallsBtn).Style = style;
		}
		if (BottomTabResultsBtn != null)
		{
			((FrameworkElement)BottomTabResultsBtn).Style = style;
		}
		if (BottomTabBatchBtn != null)
		{
			((FrameworkElement)BottomTabBatchBtn).Style = style;
		}
		if (BottomTabRulesBtn != null)
		{
			((FrameworkElement)BottomTabRulesBtn).Style = style;
		}
		if (button_0 != null)
		{
			button_0.Style = style2;
		}
	}

	private void L98NsQjou9Y(object sender, RoutedEventArgs e)
	{
		try
		{
			string text = Clipboard.GetText();
			if (!string.IsNullOrWhiteSpace(text))
			{
				int num = ViewModel.HKtjt6jGPl1(text);
				if (num > 0)
				{
					y6FNn4Yi4Xw();
					UpdateCanvas();
					MessageBox.Show($"Đã dán thành công {num} tổ hợp nội lực từ Clipboard!", "Dán Nội Lực", MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				else
				{
					MessageBox.Show("Không tìm thấy dữ liệu hợp lệ trong Clipboard!\nFormat chuẩn (phân tách bởi Tab):\nPier\tStory\tCombo\tP\tM3\tM2\tV2\tV3", "Lỗi Dữ Liệu", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				}
			}
			else
			{
				MessageBox.Show("Clipboard trống! Vui lòng sao chép dữ liệu từ Excel hoặc ETABS trước khi dán.", "Thông Báo", MessageBoxButton.OK, MessageBoxImage.Asterisk);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Lỗi khi đọc Clipboard: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Hand);
		}
	}

	private void l54Ns6ipEWt(object sender, RoutedEventArgs e)
	{
		ViewModel?.Forces.Add(new PierForceInputItem
		{
			IsChecked = true,
			PierName = ViewModel.SelectedPier,
			Story = ViewModel.SelectedStory,
			LoadCombo = $"CB{ViewModel.Forces.Count + 1}",
			P = -5000.0,
			M3 = 1000.0,
			M2 = 200.0,
			V2 = 300.0,
			V3 = 50.0,
			Location = "Bottom"
		});
		ViewModel?.aCXjtXwFP48();
		y6FNn4Yi4Xw();
		UpdateCanvas();
	}

	private void lWWNsr2h7kH(object sender, RoutedEventArgs e)
	{
		if (ViewModel?.SelectedForce != null)
		{
			ViewModel.Forces.Remove(ViewModel.SelectedForce);
			ViewModel.aCXjtXwFP48();
			y6FNn4Yi4Xw();
			UpdateCanvas();
		}
		else if (((Selector)ForcesDataGrid)?.SelectedItem is PierForceInputItem item)
		{
			ViewModel?.Forces.Remove(item);
			ViewModel?.aCXjtXwFP48();
			y6FNn4Yi4Xw();
			UpdateCanvas();
		}
	}

	private void sLrNsX8ftbB(object sender, RoutedEventArgs e)
	{
		ViewModel?.Walls.Add(new PierSectionItem
		{
			IsChecked = true,
			PierName = $"W{ViewModel.Walls.Count + 1}",
			Story = ViewModel.SelectedStory,
			Shape = "Chữ nhật",
			Length = 2000.0,
			Thickness = 300.0,
			ConcreteGrade = "B30",
			SteelGrade = "CB400-V",
			BoundaryRebarDia = 20.0,
			DistributedRebarDia = 14.0,
			RebarSpacing = 200.0,
			BoundaryLength = 400.0,
			StoryHeight = 3600.0
		});
	}

	private void bhQNs0VjoDJ(object sender, RoutedEventArgs e)
	{
		if (ViewModel?.SelectedWall != null)
		{
			ViewModel.Walls.Remove(ViewModel.SelectedWall);
		}
		else if (((Selector)WallsDataGrid)?.SelectedItem is PierSectionItem item)
		{
			ViewModel?.Walls.Remove(item);
		}
	}

	private void EOpNs2aw0VI(object sender, SelectionChangedEventArgs e)
	{
		if (!BKBNsErw6sZ && ViewModel != null && ((Selector)WallsDataGrid).SelectedItem is PierSectionItem pSDq32NVjSkAordVBfEt_)
		{
			ViewModel.cCEjtQlayhT(pSDq32NVjSkAordVBfEt_);
			q9DNsetTBSE();
			y6FNn4Yi4Xw();
			UpdateCanvas();
		}
	}

	private void vxsNsfhoTJS(object sender, MouseButtonEventArgs e)
	{
		if (!(((Selector)BatchSummaryDataGrid).SelectedItem is PierCheckResultItem pierCheckResultItem) || ViewModel == null)
		{
			return;
		}
		ViewModel.SelectedPier = pierCheckResultItem.PierName;
		ViewModel.SelectedStory = pierCheckResultItem.Story;
		if (PierSelectCb != null)
		{
			for (int i = 0; i < ((ItemsControl)PierSelectCb).Items.Count; i++)
			{
				if (((ItemsControl)PierSelectCb).Items[i] is ComboBoxItem comboBoxItem && comboBoxItem.Content.ToString().Contains(pierCheckResultItem.PierName))
				{
					((Selector)PierSelectCb).SelectedIndex = i;
					break;
				}
			}
		}
		if (StorySelectCb != null)
		{
			for (int j = 0; j < ((ItemsControl)StorySelectCb).Items.Count; j++)
			{
				if (((ItemsControl)StorySelectCb).Items[j] is ComboBoxItem comboBoxItem2 && comboBoxItem2.Content.ToString().Contains(pierCheckResultItem.Story))
				{
					((Selector)StorySelectCb).SelectedIndex = j;
					break;
				}
			}
		}
		ViewModel.aCXjtXwFP48();
		q9DNsetTBSE();
		y6FNn4Yi4Xw();
		UpdateCanvas();
		hdkNscQceTb(sender, e);
		bc2NsvmP9R0(sender, e);
	}

	private void X1iNsIL4Wlj(object sender, RoutedEventArgs e)
	{
		mp1NsKY5Nfw *= 1.2;
		((WallSectionCanvas)KtvCanvas).VvJjz6ISswk(mp1NsKY5Nfw);
	}

	private void NxJNsy9osXM(object sender, RoutedEventArgs e)
	{
		mp1NsKY5Nfw *= 0.8;
		((WallSectionCanvas)KtvCanvas).VvJjz6ISswk(mp1NsKY5Nfw);
	}

	private void klQNsS7otwK(object sender, RoutedEventArgs e)
	{
		mp1NsKY5Nfw = 1.0;
		((WallSectionCanvas)KtvCanvas).VvJjz6ISswk(mp1NsKY5Nfw);
	}

	private void OG3NsWSdkn1(object sender, RoutedEventArgs e)
	{
		((WallSectionCanvas)KtvCanvas).wObjzrsUb0s();
	}

	private void gdtNs89J9V0(object sender, RoutedEventArgs e)
	{
		ViewModel?.StoryRules.Add(new StoryRebarRule
		{
			RuleId = ViewModel.StoryRules.Count + 1,
			RuleName = $"Dải Tầng {ViewModel.StoryRules.Count + 1}",
			DiameterGroupA = 22.0,
			DiameterGroupB = 14.0,
			SpacingGroupB = 200.0,
			BoundaryLengthLb = 500.0,
			Note = "Dải tầng mới bổ sung"
		});
	}

	private void hLnNs5CQtKw(object sender, SelectionChangedEventArgs e)
	{
		if (!BKBNsErw6sZ && ViewModel != null)
		{
			UpdateCanvas();
		}
	}

	public void YBwNsuSj0Sy()
	{
		try
		{
			if (PierSelectCb == null || ViewModel?.Walls == null)
			{
				return;
			}
			_ = ((ComboBox)PierSelectCb).Text;
			((ItemsControl)PierSelectCb).Items.Clear();
			List<string> list = (from p in ViewModel.Walls.Select((PierSectionItem w) => w.PierName).Distinct()
				orderby p
				select p).ToList();
			if (list.Count == 0 && ViewModel.Forces != null)
			{
				list = (from p in ViewModel.Forces.Select((PierForceInputItem f) => f.PierName).Distinct()
					orderby p
					select p).ToList();
			}
			foreach (string item in list)
			{
				((ItemsControl)PierSelectCb).Items.Add(new ComboBoxItem
				{
					Content = item
				});
			}
			if (((ItemsControl)PierSelectCb).Items.Count > 0)
			{
				((Selector)PierSelectCb).SelectedIndex = 0;
			}
			HnXNsq3HD8g();
		}
		catch
		{
		}
	}

	public void B6CNs17Ivpg()
	{
		HnXNsq3HD8g();
	}

	public void HP5Ns7clDcb()
	{
		HnXNsq3HD8g();
	}

	public void bMnNsOZvbP8()
	{
		HnXNsq3HD8g();
	}

	private void HnXNsq3HD8g()
	{
		try
		{
			ViewModel?.aCXjtXwFP48();
			y6FNn4Yi4Xw();
			UpdateCanvas();
		}
		catch
		{
		}
	}


	internal static bool Hu4ncw6ONrEMEjEMfgrw()
	{
		return zqIcQC6Ojq2ld9MERMBj == null;
	}
}

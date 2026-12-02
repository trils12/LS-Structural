using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Management.Family;

using Family = Autodesk.Revit.DB.Family;

public partial class FamilyManagerWindow : BaseWindow, IComponentConnector, IStyleConnector
{
	public class p0VA3cTuZdeUk6jOsTkX
	{
		[CompilerGenerated]
		private string DcsTuPUKQZZ = string.Empty;

		[CompilerGenerated]
		private string hviTuRbrTZr = "0 KB";

		[CompilerGenerated]
		private Category Hi9TuJ2bG8o;

		[CompilerGenerated]
		private long Pf5TuDAKbJr;

		[CompilerGenerated]
		private List<Category> ztATubCisUn = new List<Category>();

		private static object EMV1tUrP8oDTde0jKh6n;

		public string CategoryName
		{
			[CompilerGenerated]
			get
			{
				return DcsTuPUKQZZ;
			}
			[CompilerGenerated]
			set
			{
				DcsTuPUKQZZ = value;
			}
		}

		public string TotalSize
		{
			[CompilerGenerated]
			get
			{
				return hviTuRbrTZr;
			}
			[CompilerGenerated]
			set
			{
				hviTuRbrTZr = value;
			}
		}

		public Category Category
		{
			[CompilerGenerated]
			get
			{
				return Hi9TuJ2bG8o;
			}
			[CompilerGenerated]
			set
			{
				Hi9TuJ2bG8o = value;
			}
		}

		public long TotalSizeBytes
		{
			[CompilerGenerated]
			get
			{
				return Pf5TuDAKbJr;
			}
			[CompilerGenerated]
			set
			{
				Pf5TuDAKbJr = value;
			}
		}

		public List<Category> SubCategories
		{
			[CompilerGenerated]
			get
			{
				return ztATubCisUn;
			}
			[CompilerGenerated]
			set
			{
				ztATubCisUn = value;
			}
		}

		internal static bool mMch07rP5amKLjDPKPeT()
		{
			return EMV1tUrP8oDTde0jKh6n == null;
		}
	}

	public class A13dDnTuvgILQiEcN30v
	{
		[CompilerGenerated]
		private string AUjTuBVqG0r = string.Empty;

		[CompilerGenerated]
		private string afoTuGPNfuR = string.Empty;

		[CompilerGenerated]
		private Family IxDTuhokfsR;

		[CompilerGenerated]
		private Category HZvTuwvRVuE;

		[CompilerGenerated]
		private int yd2TuQNOlOv;

		[CompilerGenerated]
		private long G0JTu6idfxf;

		internal static object vYjXYDrP1mkCtmIGb0qt;

		public string FamilyName
		{
			[CompilerGenerated]
			get
			{
				return AUjTuBVqG0r;
			}
			[CompilerGenerated]
			set
			{
				AUjTuBVqG0r = value;
			}
		}

		public string SizeInfo
		{
			[CompilerGenerated]
			get
			{
				return afoTuGPNfuR;
			}
			[CompilerGenerated]
			set
			{
				afoTuGPNfuR = value;
			}
		}

		public Family Family
		{
			[CompilerGenerated]
			get
			{
				return IxDTuhokfsR;
			}
			[CompilerGenerated]
			set
			{
				IxDTuhokfsR = value;
			}
		}

		public Category Category
		{
			[CompilerGenerated]
			get
			{
				return HZvTuwvRVuE;
			}
			[CompilerGenerated]
			set
			{
				HZvTuwvRVuE = value;
			}
		}

		public int InstanceCount
		{
			[CompilerGenerated]
			get
			{
				return yd2TuQNOlOv;
			}
			[CompilerGenerated]
			set
			{
				yd2TuQNOlOv = value;
			}
		}

		public long FileSizeBytes
		{
			[CompilerGenerated]
			get
			{
				return G0JTu6idfxf;
			}
			[CompilerGenerated]
			set
			{
				G0JTu6idfxf = value;
			}
		}

		internal static bool CRJPBErP74MrtDlnOKTu()
		{
			return vYjXYDrP1mkCtmIGb0qt == null;
		}
	}

	private readonly UIApplication Bswrd6p5HT;

	private readonly UIDocument MJerpmRv78;

	private readonly Document nbprtEp5kq;

	private ObservableCollection<p0VA3cTuZdeUk6jOsTkX> TPTrzb8Xkf = new ObservableCollection<p0VA3cTuZdeUk6jOsTkX>();

	private ObservableCollection<A13dDnTuvgILQiEcN30v> ioMXV3gTv1 = new ObservableCollection<A13dDnTuvgILQiEcN30v>();

	private ObservableCollection<A13dDnTuvgILQiEcN30v> ItZXnYIEea = new ObservableCollection<A13dDnTuvgILQiEcN30v>();

	private bool ilrXsjZJQF;

	private bool gR9XHdM7G5;

	private static object wD2g2fh13dL1CvfZ2TZV;

	public FamilyManagerWindow(UIApplication uiapplication_1)
	{
		InitializeComponent();
		if (uiapplication_1 == null)
		{
			throw new ArgumentNullException("app");
		}
		Bswrd6p5HT = uiapplication_1;
		MJerpmRv78 = uiapplication_1.ActiveUIDocument ?? throw new InvalidOperationException("No active UIDocument");
		nbprtEp5kq = MJerpmRv78.Document ?? throw new InvalidOperationException("No active Document");
		((ItemsControl)CategoryDataGrid).ItemsSource = TPTrzb8Xkf;
		((ItemsControl)FamilyDataGrid).ItemsSource = ItZXnYIEea;
		((System.Windows.Controls.Control)BtnAllFamilies).Background = Brushes.DarkGreen;
		((System.Windows.Controls.Control)BtnAllFamilies).Foreground = Brushes.White;
		((System.Windows.Controls.Control)BtnUsedFamilies).Background = Brushes.LightGray;
		((System.Windows.Controls.Control)BtnUsedFamilies).Foreground = Brushes.Black;
		Loaded += k8vr1Galr9;
	}

	private void k8vr1Galr9(object sender, RoutedEventArgs e)
	{
		v1Br7ne5HP();
	}

	private void v1Br7ne5HP()
	{
		try
		{
			StatusTextBlock.Text = Strings.Common_Msg_LoadingData;
			TPTrzb8Xkf.Clear();
			ioMXV3gTv1.Clear();
			ItZXnYIEea.Clear();
			foreach (IGrouping<string, Family> item in from g in (from f in (from Family f in new FilteredElementCollector(nbprtEp5kq).OfClass(typeof(Family))
						where f.FamilyCategory != null
						orderby f.FamilyCategory?.Name, f.Name
						select f).ToList()
					where f.FamilyCategory != null
					group f by f.FamilyCategory.Name).ToList()
				orderby g.Key
				select g)
			{
				string key = item.Key;
				List<IGrouping<Category, Family>> list = (from f in item
					group f by f.FamilyCategory).ToList();
				Category category = list.FirstOrDefault()?.Key;
				if (category == null)
				{
					continue;
				}
				p0VA3cTuZdeUk6jOsTkX p0VA3cTuZdeUk6jOsTkX2 = new p0VA3cTuZdeUk6jOsTkX
				{
					CategoryName = key,
					Category = category,
					SubCategories = (from g in list
						select g.Key into c
						where c != null
						select c).ToList()
				};
				long num = 0L;
				foreach (IGrouping<Category, Family> item2 in list)
				{
					Category key2 = item2.Key;
					if (key2 == null)
					{
						continue;
					}
					foreach (Family item3 in item2)
					{
						A13dDnTuvgILQiEcN30v a13dDnTuvgILQiEcN30v = AbarO3t0Uf(item3, key2);
						ioMXV3gTv1.Add(a13dDnTuvgILQiEcN30v);
						num += a13dDnTuvgILQiEcN30v.FileSizeBytes;
					}
				}
				p0VA3cTuZdeUk6jOsTkX2.TotalSizeBytes = num;
				p0VA3cTuZdeUk6jOsTkX2.TotalSize = uNdraAbfs3(num);
				TPTrzb8Xkf.Add(p0VA3cTuZdeUk6jOsTkX2);
			}
			HEGrKw3NSY();
			StatusTextBlock.Text = string.Format(Strings.Common_Msg_LoadedFamilies, ioMXV3gTv1.Count, TPTrzb8Xkf.Count);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			StatusTextBlock.Text = Strings.Common_Msg_ErrorLoadingData;
		}
	}

	private A13dDnTuvgILQiEcN30v AbarO3t0Uf(Family family_0, Category category_0)
	{
		A13dDnTuvgILQiEcN30v a13dDnTuvgILQiEcN30v = new A13dDnTuvgILQiEcN30v
		{
			FamilyName = family_0.Name,
			Family = family_0,
			Category = category_0
		};
		ISet<ElementId> familySymbolIds = family_0.GetFamilySymbolIds();
		int num = 0;
		foreach (ElementId a0uTuXctewP in familySymbolIds)
		{
			if (nbprtEp5kq.GetElement(a0uTuXctewP) is FamilySymbol)
			{
				int num2 = (from FamilyInstance fi in new FilteredElementCollector(nbprtEp5kq).OfClass(typeof(FamilyInstance))
					where fi.Symbol?.Id == a0uTuXctewP
					select fi).Count();
				num += num2;
			}
		}
		a13dDnTuvgILQiEcN30v.InstanceCount = num;
		int count = familySymbolIds.Count;
		long fileSizeBytes = Math.Max(50000, count * 30000);
		a13dDnTuvgILQiEcN30v.FileSizeBytes = fileSizeBytes;
		a13dDnTuvgILQiEcN30v.SizeInfo = $"{uNdraAbfs3(a13dDnTuvgILQiEcN30v.FileSizeBytes)} ({num} instances)";
		return a13dDnTuvgILQiEcN30v;
	}

	private Dictionary<string, List<IGrouping<Category, Family>>> FrmrqEA2a3(List<IGrouping<Category, Family>> list_0)
	{
		Dictionary<string, List<IGrouping<Category, Family>>> dictionary = new Dictionary<string, List<IGrouping<Category, Family>>>();
		foreach (IGrouping<Category, Family> item in list_0)
		{
			Category key = item.Key;
			if (key != null)
			{
				string key2 = di5rgQ0yDp(key);
				if (!dictionary.ContainsKey(key2))
				{
					dictionary[key2] = new List<IGrouping<Category, Family>>();
				}
				dictionary[key2].Add(item);
			}
		}
		return dictionary;
	}

	private string di5rgQ0yDp(Category category_0)
	{
		if (category_0 == null)
		{
			return "Khác";
		}
		string text = category_0.Name.ToLower();
		CategoryType categoryType = category_0.CategoryType;
		if (text.Contains("structural") || (text.Contains("column") && !text.Contains("schedule")) || text.Contains("framing") || text.Contains("foundation") || text.Contains("brace") || text.Contains("truss"))
		{
			return "Structural";
		}
		if (text.Contains("wall") || text.Contains("door") || text.Contains("window") || text.Contains("floor") || text.Contains("ceiling") || text.Contains("roof") || text.Contains("ramp") || text.Contains("stair") || text.Contains("railing") || text.Contains("baluster"))
		{
			return "Architectural";
		}
		if (categoryType == CategoryType.Annotation || text.Contains("tag") || text.Contains("dimension") || text.Contains("text") || text.Contains("symbol") || text.Contains("detail") || text.Contains("callout") || text.Contains("section") || text.Contains("elevation") || text.Contains("title") || text.Contains("view"))
		{
			return "Annotations";
		}
		if (text.Contains("mechanical") || text.Contains("electrical") || text.Contains("plumbing") || text.Contains("pipe") || text.Contains("duct") || text.Contains("cable") || text.Contains("conduit") || text.Contains("fixture"))
		{
			return "MEP";
		}
		if (!text.Contains("generic") && categoryType != CategoryType.Model)
		{
			return "Khác";
		}
		return "Generic";
	}

	private string uNdraAbfs3(long long_0)
	{
		if (long_0 >= 1024L)
		{
			if (long_0 < 1048576L)
			{
				return $"{(double)long_0 / 1024.0:F0} KB";
			}
			return $"{(double)long_0 / 1048576.0:F2} MB";
		}
		return $"{long_0} B";
	}

	private void HEGrKw3NSY()
	{
		ItZXnYIEea.Clear();
		IEnumerable<A13dDnTuvgILQiEcN30v> source = ioMXV3gTv1.AsEnumerable();
		if (ilrXsjZJQF)
		{
			source = source.Where((A13dDnTuvgILQiEcN30v f) => f.InstanceCount > 0);
		}
		foreach (A13dDnTuvgILQiEcN30v item in from f in source
			orderby f.Category?.Name, f.FamilyName
			select f)
		{
			ItZXnYIEea.Add(item);
		}
	}

	private void YJirEtXGTa(object sender, SelectionChangedEventArgs e)
	{
		if (!(((Selector)CategoryDataGrid).SelectedItem is p0VA3cTuZdeUk6jOsTkX p0VA3cTuZdeUk6jOsTkX2))
		{
			HEGrKw3NSY();
			return;
		}
		ItZXnYIEea.Clear();
		HashSet<ElementId> lCuTu2CEBZ8 = (from c in p0VA3cTuZdeUk6jOsTkX2.SubCategories
			where c != null
			select c.Id).ToHashSet();
		IEnumerable<A13dDnTuvgILQiEcN30v> source = ioMXV3gTv1.Where((A13dDnTuvgILQiEcN30v f) => f.Category != null && lCuTu2CEBZ8.Contains(f.Category.Id));
		if (ilrXsjZJQF)
		{
			source = source.Where((A13dDnTuvgILQiEcN30v f) => f.InstanceCount > 0);
		}
		foreach (A13dDnTuvgILQiEcN30v item in from f in source
			orderby f.Category?.Name, f.FamilyName
			select f)
		{
			ItZXnYIEea.Add(item);
		}
	}

	private void HrOr4QeM5m(object sender, RoutedEventArgs e)
	{
		ilrXsjZJQF = false;
		((System.Windows.Controls.Control)BtnAllFamilies).Background = Brushes.DarkGreen;
		((System.Windows.Controls.Control)BtnAllFamilies).Foreground = Brushes.White;
		((System.Windows.Controls.Control)BtnUsedFamilies).Background = Brushes.LightGray;
		((System.Windows.Controls.Control)BtnUsedFamilies).Foreground = Brushes.Black;
		if (!(((Selector)CategoryDataGrid).SelectedItem is p0VA3cTuZdeUk6jOsTkX))
		{
			HEGrKw3NSY();
		}
		else
		{
			YJirEtXGTa(null, null);
		}
	}

	private void xCGro7O8MM(object sender, RoutedEventArgs e)
	{
		ilrXsjZJQF = true;
		((System.Windows.Controls.Control)BtnUsedFamilies).Background = Brushes.DarkGreen;
		((System.Windows.Controls.Control)BtnUsedFamilies).Foreground = Brushes.White;
		((System.Windows.Controls.Control)BtnAllFamilies).Background = Brushes.LightGray;
		((System.Windows.Controls.Control)BtnAllFamilies).Foreground = Brushes.Black;
		if (!(((Selector)CategoryDataGrid).SelectedItem is p0VA3cTuZdeUk6jOsTkX))
		{
			HEGrKw3NSY();
		}
		else
		{
			YJirEtXGTa(null, null);
		}
	}

	private void C9DrkwlXPx(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button { Tag: var tag }))
		{
			return;
		}
		A13dDnTuvgILQiEcN30v KbYTuInEgXW = tag as A13dDnTuvgILQiEcN30v;
		if (KbYTuInEgXW == null)
		{
			return;
		}
		Family family = KbYTuInEgXW.Family;
		if (family == null)
		{
			return;
		}
		if (KbYTuInEgXW.InstanceCount <= 0)
		{
			if (MessageBox.Show("Bạn có chắc chắn muốn xóa family '" + family.Name + "' không?", Strings.Common_Dialog_Confirm, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
			{
				return;
			}
		}
		else if (MessageBox.Show($"Family '{family.Name}' đang được sử dụng bởi {KbYTuInEgXW.InstanceCount} instance(s).\n\n" + "Xóa family sẽ xóa tất cả types và instances.\n\nBạn có chắc chắn muốn xóa family này không?", Strings.Common_Dialog_Warning, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			using (Transaction transaction = new Transaction(nbprtEp5kq, string.Format(Strings.Common_Msg_DeleteFamily, family.Name)))
			{
				transaction.Start();
				nbprtEp5kq.Delete(family.Id);
				transaction.Commit();
			}
			ioMXV3gTv1.Remove(KbYTuInEgXW);
			ItZXnYIEea.Remove(KbYTuInEgXW);
			p0VA3cTuZdeUk6jOsTkX p0VA3cTuZdeUk6jOsTkX2 = TPTrzb8Xkf.FirstOrDefault((p0VA3cTuZdeUk6jOsTkX c) => c.Category?.Id == KbYTuInEgXW.Category?.Id);
			if (p0VA3cTuZdeUk6jOsTkX2 != null)
			{
				p0VA3cTuZdeUk6jOsTkX2.TotalSizeBytes -= KbYTuInEgXW.FileSizeBytes;
				p0VA3cTuZdeUk6jOsTkX2.TotalSize = uNdraAbfs3(p0VA3cTuZdeUk6jOsTkX2.TotalSizeBytes);
			}
			StatusTextBlock.Text = string.Format(Strings.Common_Msg_DeletedFamily, family.Name);
			MessageBox.Show(string.Format(Strings.Common_Msg_DeletedFamily, family.Name), Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
			StatusTextBlock.Text = string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message);
		}
	}

	private void H7hrAblvvy(object sender, RoutedEventArgs e)
	{
		if (!(sender is Button { Tag: A13dDnTuvgILQiEcN30v { Family: { } family } }))
		{
			return;
		}
		List<ElementId> list = family.GetFamilySymbolIds().ToList();
		if (list.Count != 0)
		{
			if (list.Count != 1)
			{
				List<FamilySymbol> list2 = (from elementId_0 in list
					select nbprtEp5kq.GetElement(elementId_0) as FamilySymbol into s
					where s != null
					select s).ToList();
				if (list2.Count == 0)
				{
					return;
				}
				FamilyTypeSelectionWindow familyTypeSelectionWindow2 = new FamilyTypeSelectionWindow(list2, family.Name);
				if (familyTypeSelectionWindow2.ShowDialog() != true || familyTypeSelectionWindow2.SelectedSymbol == null)
				{
					return;
				}
				FamilySymbol dRpTu829YaK = familyTypeSelectionWindow2.SelectedSymbol;
				int num = (from FamilyInstance fi in new FilteredElementCollector(nbprtEp5kq).OfClass(typeof(FamilyInstance))
					where fi.Symbol?.Id == dRpTu829YaK.Id
					select fi).Count();
				if (num > 0)
				{
					if (MessageBox.Show($"Type '{dRpTu829YaK.Name}' đang được sử dụng bởi {num} instance(s).\n\n" + Strings.Common_Msg_ConfirmDeleteType, Strings.Common_Dialog_Warning, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
					{
						return;
					}
				}
				else if (MessageBox.Show("Bạn có chắc chắn muốn xóa type '" + dRpTu829YaK.Name + "' không?", Strings.Common_Dialog_Confirm, MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
				{
					return;
				}
				try
				{
					using (Transaction transaction = new Transaction(nbprtEp5kq, string.Format(Strings.Common_Msg_DeleteFamilyType, dRpTu829YaK.Name)))
					{
						transaction.Start();
						nbprtEp5kq.Delete(dRpTu829YaK.Id);
						transaction.Commit();
					}
					v1Br7ne5HP();
					StatusTextBlock.Text = string.Format(Strings.Common_Msg_DeletedTypeSuccess, dRpTu829YaK.Name);
					MessageBox.Show(string.Format(Strings.Common_Msg_SuccessDeletedType, dRpTu829YaK.Name), Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
					return;
				}
				catch (Exception ex)
				{
					MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
					StatusTextBlock.Text = string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message);
					return;
				}
			}
			if (MessageBox.Show("Family '" + family.Name + "' chỉ có 1 type. Xóa type này sẽ xóa luôn family.\n\n" + Strings.Common_Msg_ConfirmDeleteType, Strings.Common_Dialog_Warning, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) != MessageBoxResult.Yes)
			{
				return;
			}
			try
			{
				FamilySymbol h3xTuSIav7v = nbprtEp5kq.GetElement(list[0]) as FamilySymbol;
				if (h3xTuSIav7v == null)
				{
					return;
				}
				int num2 = (from FamilyInstance fi in new FilteredElementCollector(nbprtEp5kq).OfClass(typeof(FamilyInstance))
					where fi.Symbol?.Id == h3xTuSIav7v.Id
					select fi).Count();
				if (num2 <= 0 || MessageBox.Show($"Type '{h3xTuSIav7v.Name}' đang được sử dụng bởi {num2} instance(s).\n\n" + Strings.Common_Msg_ConfirmDeleteType, Strings.Common_Dialog_Warning, MessageBoxButton.YesNo, MessageBoxImage.Exclamation) == MessageBoxResult.Yes)
				{
					using (Transaction transaction2 = new Transaction(nbprtEp5kq, string.Format(Strings.Common_Msg_DeleteFamilyType, h3xTuSIav7v.Name)))
					{
						transaction2.Start();
						nbprtEp5kq.Delete(h3xTuSIav7v.Id);
						transaction2.Commit();
					}
					v1Br7ne5HP();
					StatusTextBlock.Text = string.Format(Strings.Common_Msg_DeletedTypeSuccess, h3xTuSIav7v.Name);
					MessageBox.Show(string.Format(Strings.Common_Msg_SuccessDeletedType, h3xTuSIav7v.Name), Strings.Common_Dialog_Completed, MessageBoxButton.OK, MessageBoxImage.Asterisk);
				}
				return;
			}
			catch (Exception ex2)
			{
				MessageBox.Show(string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message), Strings.Common_Dialog_Error, MessageBoxButton.OK, MessageBoxImage.Hand);
				StatusTextBlock.Text = string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message);
				return;
			}
		}
		MessageBox.Show(Strings.Common_Msg_NoTypeToDelete, Strings.Common_Dialog_Notice, MessageBoxButton.OK, MessageBoxImage.Asterisk);
	}

	private void QlJrFcyO6h(object sender, RoutedEventArgs e)
	{
		Close();
	}


	[CompilerGenerated]
	private FamilySymbol fXXrYtOh44(ElementId elementId_0)
	{
		return nbprtEp5kq.GetElement(elementId_0) as FamilySymbol;
	}

	internal static bool q3u8QNh1Zl31nMaDbiM0()
	{
		return wD2g2fh13dL1CvfZ2TZV == null;
	}
}

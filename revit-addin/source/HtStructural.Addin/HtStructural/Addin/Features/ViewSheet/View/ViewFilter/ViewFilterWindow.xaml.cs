using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

namespace HtStructural.Addin.Features.ViewSheet.View.ViewFilter;

using View = Autodesk.Revit.DB.View;

public partial class ViewFilterWindow : BaseWindow, IComponentConnector
{
	private sealed class pPVkCgT4qoFvlANtGflU
	{
		[CompilerGenerated]
		private readonly OverrideGraphicSettings ej4T4gfI5us;

		[CompilerGenerated]
		private readonly bool oGrT4aZmnhc;

		internal static object QHtl0SrQHhMfK9oQYQ3R;

		public OverrideGraphicSettings Overrides
		{
			[CompilerGenerated]
			get
			{
				return ej4T4gfI5us;
			}
		}

		public bool IsVisible
		{
			[CompilerGenerated]
			get
			{
				return oGrT4aZmnhc;
			}
		}

		public pPVkCgT4qoFvlANtGflU(OverrideGraphicSettings overrideGraphicSettings_1, bool bool_1)
		{
			ej4T4gfI5us = overrideGraphicSettings_1 ?? new OverrideGraphicSettings();
			oGrT4aZmnhc = bool_1;
		}

		internal static bool XhCiIrrQUUs7bGpex50o()
		{
			return QHtl0SrQHhMfK9oQYQ3R == null;
		}
	}

	private sealed class cs0jOnT4K2n18YHOw2fc
	{
		[CompilerGenerated]
		private readonly View PtXT4EPcHQ7;

		[CompilerGenerated]
		private readonly string HQ0T44YmI2r;

		[CompilerGenerated]
		private readonly ElementId agNT4oQet6D;

		private static object DF9pBhrQCqXJxF4kKmpW;

		public View View
		{
			[CompilerGenerated]
			get
			{
				return PtXT4EPcHQ7;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return HQ0T44YmI2r;
			}
		}

		public ElementId ViewId
		{
			[CompilerGenerated]
			get
			{
				return agNT4oQet6D;
			}
		}

		public cs0jOnT4K2n18YHOw2fc(View view_1)
		{
			PtXT4EPcHQ7 = view_1;
			HQ0T44YmI2r = view_1.Name;
			agNT4oQet6D = view_1.Id;
		}

		internal static bool dE5SBDrQii5O79d6Jpmh()
		{
			return DF9pBhrQCqXJxF4kKmpW == null;
		}
	}

	private sealed class vXaq8PT4k7dOATlj4cvK : ObservableObject
	{
		private bool rlcT4dBh3pu;

		private bool nwNT4pMNDUt;

		[CompilerGenerated]
		private readonly ParameterFilterElement N9GT4t57X2P;

		[CompilerGenerated]
		private readonly string q3pT4z2ilBy;

		[CompilerGenerated]
		private readonly ElementId FQuToVBVYYF;

		[CompilerGenerated]
		private Brush BFxTonXuxI4 = Brushes.Transparent;

		[CompilerGenerated]
		private Brush q7HTospcmqr = Brushes.Black;

		internal static object M5AoUprQlfNKeMD6Em9n;

		public ParameterFilterElement FilterElement
		{
			[CompilerGenerated]
			get
			{
				return N9GT4t57X2P;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return q3pT4z2ilBy;
			}
		}

		public ElementId FilterId
		{
			[CompilerGenerated]
			get
			{
				return FQuToVBVYYF;
			}
		}

		public bool IsNew
		{
			get
			{
				return nwNT4pMNDUt;
			}
			set
			{
				if (nwNT4pMNDUt != value)
				{
					nwNT4pMNDUt = value;
					uFdT4AkpkJc();
					OnPropertyChanged("IsNew");
				}
			}
		}

		public bool ExistsInAllTargets
		{
			get
			{
				return rlcT4dBh3pu;
			}
			set
			{
				if (rlcT4dBh3pu != value)
				{
					rlcT4dBh3pu = value;
					uFdT4AkpkJc();
					OnPropertyChanged("ExistsInAllTargets");
				}
			}
		}

		public Brush Background
		{
			[CompilerGenerated]
			get
			{
				return BFxTonXuxI4;
			}
			[CompilerGenerated]
			private set
			{
				BFxTonXuxI4 = value;
			}
		}

		public Brush Foreground
		{
			[CompilerGenerated]
			get
			{
				return q7HTospcmqr;
			}
			[CompilerGenerated]
			private set
			{
				q7HTospcmqr = value;
			}
		}

		private vXaq8PT4k7dOATlj4cvK(ParameterFilterElement parameterFilterElement_1, bool bool_2)
		{
			N9GT4t57X2P = parameterFilterElement_1;
			q3pT4z2ilBy = parameterFilterElement_1.Name;
			FQuToVBVYYF = parameterFilterElement_1.Id;
			nwNT4pMNDUt = bool_2;
			uFdT4AkpkJc();
		}

		private void uFdT4AkpkJc()
		{
			if (!IsNew)
			{
				if (ExistsInAllTargets)
				{
					Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(240, 240, 240));
					Foreground = Brushes.Black;
				}
				else
				{
					Background = Brushes.Transparent;
					Foreground = Brushes.Black;
				}
			}
			else
			{
				Background = new SolidColorBrush(System.Windows.Media.Color.FromRgb(231, 250, 236));
				Foreground = new SolidColorBrush(System.Windows.Media.Color.FromRgb(0, 122, 204));
			}
			OnPropertyChanged("Background");
			OnPropertyChanged("Foreground");
		}

		public static vXaq8PT4k7dOATlj4cvK WyBT4Fc7LaC(ParameterFilterElement parameterFilterElement_1)
		{
			return new vXaq8PT4k7dOATlj4cvK(parameterFilterElement_1, bool_2: false);
		}

		public static vXaq8PT4k7dOATlj4cvK uD0T4YB3FeN(ParameterFilterElement parameterFilterElement_1, bool bool_2)
		{
			return new vXaq8PT4k7dOATlj4cvK(parameterFilterElement_1, bool_2);
		}

		internal static bool KevjjhrQM2bWfkjggL4O()
		{
			return M5AoUprQlfNKeMD6Em9n == null;
		}
	}

	private readonly UIApplication TXvkBb5VF9;

	private readonly Document hP3kG7L5FF;

	private readonly ObservableCollection<cs0jOnT4K2n18YHOw2fc> Ibakh6alKR = new ObservableCollection<cs0jOnT4K2n18YHOw2fc>();

	private readonly ObservableCollection<cs0jOnT4K2n18YHOw2fc> N3Skw7yPxk = new ObservableCollection<cs0jOnT4K2n18YHOw2fc>();

	private readonly ObservableCollection<vXaq8PT4k7dOATlj4cvK> DwwkQbpiXa = new ObservableCollection<vXaq8PT4k7dOATlj4cvK>();

	private readonly ObservableCollection<vXaq8PT4k7dOATlj4cvK> xg6k6WHexp = new ObservableCollection<vXaq8PT4k7dOATlj4cvK>();

	private ICollectionView? RqYkrqvnJe;

	private ICollectionView? XFIkXDiMD6;

	private bool gtBk0aMV33;

	private bool YyJk2HL50J;

	private bool GrAkf3Vyea;

	private bool q98kIIGsFn;

	internal static object WkLZnchqEtM5praJm4Vn;

	public ViewFilterWindow(UIApplication uiapplication_1)
	{
		if (uiapplication_1 != null)
		{
			TXvkBb5VF9 = uiapplication_1;
			UIDocument activeUIDocument = TXvkBb5VF9.ActiveUIDocument;
			object obj;
			if (activeUIDocument != null)
			{
				obj = activeUIDocument.Document;
				if (obj != null)
				{
					hP3kG7L5FF = (Document)obj;
					InitializeComponent();
					TmnkHv6i5P();
					z6SkUA2b3C();
					wJxkLbwnrD();
					return;
				}
			}
			else
			{
				obj = null;
			}
			throw new InvalidOperationException("No active document.");
		}
		throw new ArgumentNullException("uiApp");
	}

	private void TmnkHv6i5P()
	{
		((ItemsControl)lb_source_views).ItemsSource = Ibakh6alKR;
		((ItemsControl)lb_dest_views).ItemsSource = N3Skw7yPxk;
		((ItemsControl)lb_source_filters).ItemsSource = DwwkQbpiXa;
		((ItemsControl)lb_dest_filters).ItemsSource = xg6k6WHexp;
		RqYkrqvnJe = CollectionViewSource.GetDefaultView(((ItemsControl)lb_source_views).ItemsSource);
		XFIkXDiMD6 = CollectionViewSource.GetDefaultView(((ItemsControl)lb_dest_views).ItemsSource);
	}

	private void z6SkUA2b3C()
	{
		((System.Windows.Controls.Primitives.ToggleButton)rb_views).Checked += (object sender, RoutedEventArgs e) =>
		{
			if (!GrAkf3Vyea)
			{
				gtBk0aMV33 = false;
				wJxkLbwnrD();
			}
		};
		((System.Windows.Controls.Primitives.ToggleButton)rb_templates).Checked += (object sender, RoutedEventArgs e) =>
		{
			if (!GrAkf3Vyea)
			{
				gtBk0aMV33 = true;
				wJxkLbwnrD();
			}
		};
		((TextBoxBase)txt_search_source).TextChanged += (object sender, TextChangedEventArgs e) =>
		{
			iLUkia0kEL();
		};
		((TextBoxBase)txt_search_dest).TextChanged += (object sender, TextChangedEventArgs e) =>
		{
			hL7keXA78b();
		};
		((Selector)lb_source_views).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			vkYklPc2oM();
		};
		((Selector)lb_dest_views).SelectionChanged += (object sender, SelectionChangedEventArgs e) =>
		{
			lIlkMLOLln();
		};
		((ButtonBase)btn_push).Click += (object sender, RoutedEventArgs e) =>
		{
			SHIkxUEMdo();
		};
		((ButtonBase)btn_pull).Click += (object sender, RoutedEventArgs e) =>
		{
			FVQkmqyFF1();
		};
		((ButtonBase)btn_execute).Click += (object sender, RoutedEventArgs e) =>
		{
			fH5kjcPyhw();
		};
		((ButtonBase)btn_close).Click += (object sender, RoutedEventArgs e) =>
		{
			Close();
		};
	}

	private void wJxkLbwnrD()
	{
		try
		{
			GrAkf3Vyea = true;
			ElementId LyyToLDP3XE = (((Selector)lb_source_views).SelectedItem as cs0jOnT4K2n18YHOw2fc)?.ViewId;
			HashSet<ElementId> IhUToCRlIdt = (from cs0jOnT4K2n18YHOw2fc v in ((ListBox)lb_dest_views).SelectedItems
				select v.ViewId).ToHashSet();
			Ibakh6alKR.Clear();
			N3Skw7yPxk.Clear();
			DwwkQbpiXa.Clear();
			xg6k6WHexp.Clear();
			YyJk2HL50J = false;
			foreach (View item2 in DuUkC93lD8(gtBk0aMV33))
			{
				cs0jOnT4K2n18YHOw2fc item = new cs0jOnT4K2n18YHOw2fc(item2);
				Ibakh6alKR.Add(item);
				N3Skw7yPxk.Add(new cs0jOnT4K2n18YHOw2fc(item2));
			}
			ICollectionView? rqYkrqvnJe = RqYkrqvnJe;
			if (rqYkrqvnJe != null)
			{
				rqYkrqvnJe.Refresh();
			}
			ICollectionView? xFIkXDiMD = XFIkXDiMD6;
			if (xFIkXDiMD != null)
			{
				xFIkXDiMD.Refresh();
			}
			if (LyyToLDP3XE != null)
			{
				cs0jOnT4K2n18YHOw2fc cs0jOnT4K2n18YHOw2fc2 = Ibakh6alKR.FirstOrDefault((cs0jOnT4K2n18YHOw2fc v) => v.ViewId == LyyToLDP3XE);
				if (cs0jOnT4K2n18YHOw2fc2 != null)
				{
					((Selector)lb_source_views).SelectedItem = cs0jOnT4K2n18YHOw2fc2;
				}
			}
			if (IhUToCRlIdt.Count <= 0)
			{
				if (N3Skw7yPxk.Count > 0)
				{
					((ListBox)lb_dest_views).SelectedItems.Add(N3Skw7yPxk[0]);
				}
			}
			else
			{
				((ListBox)lb_dest_views).SelectedItems.Clear();
				foreach (cs0jOnT4K2n18YHOw2fc item3 in N3Skw7yPxk.Where((cs0jOnT4K2n18YHOw2fc v) => IhUToCRlIdt.Contains(v.ViewId)))
				{
					((ListBox)lb_dest_views).SelectedItems.Add(item3);
				}
				if (((ListBox)lb_dest_views).SelectedItems.Count == 0 && N3Skw7yPxk.Count > 0)
				{
					((ListBox)lb_dest_views).SelectedItems.Add(N3Skw7yPxk[0]);
				}
			}
			vkYklPc2oM();
			lIlkMLOLln();
		}
		finally
		{
			GrAkf3Vyea = false;
		}
	}

	private IEnumerable<View> DuUkC93lD8(bool bool_5)
	{
		return (from View v in new FilteredElementCollector(hP3kG7L5FF).OfClass(typeof(View))
			where v.IsTemplate == bool_5 && !v.IsAssemblyView && v.ViewType != ViewType.Internal
			select v).OrderBy((View v) => v.Name, StringComparer.CurrentCultureIgnoreCase);
	}

	private void iLUkia0kEL()
	{
		string text = ((System.Windows.Controls.TextBox)txt_search_source).Text ?? string.Empty;
		string rNFTo9aMbix = text.Trim();
		RqYkrqvnJe.Filter = ((!string.IsNullOrEmpty(rNFTo9aMbix)) ? ((Predicate<object>)((object o) => o is cs0jOnT4K2n18YHOw2fc cs0jOnT4K2n18YHOw2fc2 && cs0jOnT4K2n18YHOw2fc2.Name.IndexOf(rNFTo9aMbix, StringComparison.CurrentCultureIgnoreCase) >= 0)) : null);
		RqYkrqvnJe.Refresh();
	}

	private void hL7keXA78b()
	{
		string text = ((System.Windows.Controls.TextBox)txt_search_dest).Text ?? string.Empty;
		string BU6TomcUnuN = text.Trim();
		XFIkXDiMD6.Filter = (string.IsNullOrEmpty(BU6TomcUnuN) ? null : ((Predicate<object>)((object o) => o is cs0jOnT4K2n18YHOw2fc cs0jOnT4K2n18YHOw2fc2 && cs0jOnT4K2n18YHOw2fc2.Name.IndexOf(BU6TomcUnuN, StringComparison.CurrentCultureIgnoreCase) >= 0)));
		XFIkXDiMD6.Refresh();
	}

	private void vkYklPc2oM()
	{
		DwwkQbpiXa.Clear();
		if (!(((Selector)lb_source_views).SelectedItem is cs0jOnT4K2n18YHOw2fc cs0jOnT4K2n18YHOw2fc2))
		{
			return;
		}
		foreach (ElementId filter in cs0jOnT4K2n18YHOw2fc2.View.GetFilters())
		{
			if (hP3kG7L5FF.GetElement(filter) is ParameterFilterElement parameterFilterElement_)
			{
				DwwkQbpiXa.Add(vXaq8PT4k7dOATlj4cvK.WyBT4Fc7LaC(parameterFilterElement_));
			}
		}
	}

	private void lIlkMLOLln()
	{
		if (YyJk2HL50J || GrAkf3Vyea)
		{
			jpjk90jhtP();
			return;
		}
		xg6k6WHexp.Clear();
		cs0jOnT4K2n18YHOw2fc cs0jOnT4K2n18YHOw2fc2 = ((ListBox)lb_dest_views).SelectedItems.Cast<cs0jOnT4K2n18YHOw2fc>().FirstOrDefault();
		if (cs0jOnT4K2n18YHOw2fc2 == null)
		{
			return;
		}
		foreach (ElementId filter in cs0jOnT4K2n18YHOw2fc2.View.GetFilters())
		{
			if (hP3kG7L5FF.GetElement(filter) is ParameterFilterElement parameterFilterElement_)
			{
				xg6k6WHexp.Add(vXaq8PT4k7dOATlj4cvK.uD0T4YB3FeN(parameterFilterElement_, bool_2: false));
			}
		}
		jpjk90jhtP();
	}

	private void jpjk90jhtP()
	{
		List<cs0jOnT4K2n18YHOw2fc> list = ((ListBox)lb_dest_views).SelectedItems.Cast<cs0jOnT4K2n18YHOw2fc>().ToList();
		if (list.Count != 0)
		{
			foreach (vXaq8PT4k7dOATlj4cvK item in xg6k6WHexp)
			{
				ElementId GZWToN1VmU8 = item.FilterId;
				bool existsInAllTargets = list.All((cs0jOnT4K2n18YHOw2fc v) => v.View.GetFilters().Contains(GZWToN1VmU8));
				item.ExistsInAllTargets = existsInAllTargets;
			}
			return;
		}
		foreach (vXaq8PT4k7dOATlj4cvK item2 in xg6k6WHexp)
		{
			item2.ExistsInAllTargets = false;
		}
	}

	private void SHIkxUEMdo()
	{
		if (((ListBox)lb_source_filters).SelectedItems.Count != 0)
		{
			foreach (vXaq8PT4k7dOATlj4cvK dJxToT81RNM in ((ListBox)lb_source_filters).SelectedItems.Cast<vXaq8PT4k7dOATlj4cvK>())
			{
				if (!xg6k6WHexp.Any((vXaq8PT4k7dOATlj4cvK f) => f.FilterId == dJxToT81RNM.FilterId))
				{
					xg6k6WHexp.Add(vXaq8PT4k7dOATlj4cvK.uD0T4YB3FeN(dJxToT81RNM.FilterElement, bool_2: true));
				}
			}
			YyJk2HL50J = true;
			jpjk90jhtP();
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn ít nhất một filter ở danh sách nguồn.");
		}
	}

	private void FVQkmqyFF1()
	{
		if (((ListBox)lb_dest_filters).SelectedItems.Count == 0)
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn filter cần xóa ở danh sách đích.");
			return;
		}
		foreach (vXaq8PT4k7dOATlj4cvK item in ((ListBox)lb_dest_filters).SelectedItems.Cast<vXaq8PT4k7dOATlj4cvK>().ToList())
		{
			xg6k6WHexp.Remove(item);
		}
		YyJk2HL50J = true;
		jpjk90jhtP();
	}

	private void fH5kjcPyhw()
	{
		if (xg6k6WHexp.Count != 0)
		{
			if (((Selector)lb_source_views).SelectedItem is cs0jOnT4K2n18YHOw2fc cs0jOnT4K2n18YHOw2fc2)
			{
				List<View> list = (from cs0jOnT4K2n18YHOw2fc v in ((ListBox)lb_dest_views).SelectedItems
					select v.View).ToList();
				if (list.Count != 0)
				{
					List<ElementId> CrTToZKQ747 = xg6k6WHexp.Select((vXaq8PT4k7dOATlj4cvK f) => f.FilterId).ToList();
					Dictionary<ElementId, pPVkCgT4qoFvlANtGflU> dictionary = bEtkNEAva0(cs0jOnT4K2n18YHOw2fc2.View, CrTToZKQ747);
					using Transaction transaction = new Transaction(hP3kG7L5FF, "Copy View Filters");
					try
					{
						transaction.Start();
						int num = 0;
						int num2 = 0;
						int num3 = 0;
						foreach (View item in list)
						{
							HashSet<ElementId> NapToJrugnT = item.GetFilters().ToHashSet();
							List<ElementId> list2 = CrTToZKQ747.Where((ElementId id) => !NapToJrugnT.Contains(id)).ToList();
							List<ElementId> list3 = NapToJrugnT.Where((ElementId id) => !CrTToZKQ747.Contains(id)).ToList();
							List<ElementId> first = CrTToZKQ747.Where(NapToJrugnT.Contains).ToList();
							foreach (ElementId item2 in list3)
							{
								try
								{
									item.RemoveFilter(item2);
									num2++;
								}
								catch
								{
								}
							}
							foreach (ElementId item3 in list2)
							{
								try
								{
									item.AddFilter(item3);
									num++;
								}
								catch
								{
								}
							}
							foreach (ElementId item4 in first.Concat(list2))
							{
								if (dictionary.TryGetValue(item4, out var value))
								{
									try
									{
										item.SetFilterOverrides(item4, value.Overrides);
										item.SetFilterVisibility(item4, value.IsVisible);
										num3++;
									}
									catch
									{
									}
								}
							}
						}
						transaction.Commit();
						TaskDialog.Show(Strings.Common_Msg_Complete, string.Format(CultureInfo.CurrentCulture, "Đã áp dụng filter cho {0} view.\nThêm: {1} | Xóa: {2} | Cập nhật: {3}", list.Count, num, num2, num3));
						YyJk2HL50J = false;
						jpjk90jhtP();
						return;
					}
					catch (Exception ex)
					{
						if (transaction.HasStarted())
						{
							transaction.RollBack();
						}
						TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
						return;
					}
				}
				TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn ít nhất một view đích.");
			}
			else
			{
				TaskDialog.Show(Strings.Common_Dialog_Notice, "Vui lòng chọn view nguồn.");
			}
		}
		else
		{
			TaskDialog.Show(Strings.Common_Dialog_Notice, "Danh sách filter đích đang trống.");
		}
	}

	private Dictionary<ElementId, pPVkCgT4qoFvlANtGflU> bEtkNEAva0(View view_0, IEnumerable<ElementId> ienumerable_0)
	{
		Dictionary<ElementId, pPVkCgT4qoFvlANtGflU> dictionary = new Dictionary<ElementId, pPVkCgT4qoFvlANtGflU>();
		foreach (ElementId item in ienumerable_0)
		{
			try
			{
				OverrideGraphicSettings filterOverrides = view_0.GetFilterOverrides(item);
				bool filterVisibility = view_0.GetFilterVisibility(item);
				dictionary[item] = new pPVkCgT4qoFvlANtGflU(filterOverrides, filterVisibility);
			}
			catch
			{
			}
		}
		return dictionary;
	}


	[CompilerGenerated]
	private void N6YkcaQtm6(object sender, RoutedEventArgs e)
	{
		if (!GrAkf3Vyea)
		{
			gtBk0aMV33 = false;
			wJxkLbwnrD();
		}
	}

	[CompilerGenerated]
	private void mn1kTrrnVY(object sender, RoutedEventArgs e)
	{
		if (!GrAkf3Vyea)
		{
			gtBk0aMV33 = true;
			wJxkLbwnrD();
		}
	}

	[CompilerGenerated]
	private void Um4k3QoW3c(object sender, TextChangedEventArgs e)
	{
		iLUkia0kEL();
	}

	[CompilerGenerated]
	private void JDhkZ9Ul7p(object sender, TextChangedEventArgs e)
	{
		hL7keXA78b();
	}

	[CompilerGenerated]
	private void YBKkPtUKAt(object sender, SelectionChangedEventArgs e)
	{
		vkYklPc2oM();
	}

	[CompilerGenerated]
	private void F0ykRSwbNd(object sender, SelectionChangedEventArgs e)
	{
		lIlkMLOLln();
	}

	[CompilerGenerated]
	private void SOWkJFr0n8(object sender, RoutedEventArgs e)
	{
		SHIkxUEMdo();
	}

	[CompilerGenerated]
	private void iqakDf9hgT(object sender, RoutedEventArgs e)
	{
		FVQkmqyFF1();
	}

	[CompilerGenerated]
	private void nsxkbfOAKk(object sender, RoutedEventArgs e)
	{
		fH5kjcPyhw();
	}

	[CompilerGenerated]
	private void khkkvffU5b(object sender, RoutedEventArgs e)
	{
		Close();
	}

	internal static bool hJ4DM9hq495Tnc2tC2ij()
	{
		return WkLZnchqEtM5praJm4Vn == null;
	}
}

using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Baml2006;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Threading;
using System.Xaml;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.StairFamily.UI;

namespace HtStructural.Addin.Features.Rebar.Foundation.MongBang;

public partial class Mongbangdetailwindow : BaseWindow, IComponentConnector, IStyleConnector
{
	private static MethodInfo cnRCzpoaVdN;

	private static bool rWNCztT7Ae5;

	private readonly MongBangDetailViewModel z9SCzznsqMr;

	private readonly DispatcherTimer CfOiVVNKZFJ;

	private bool mbriVnbNWav;

	[CompilerGenerated]
	private MongBangPlanCanvas UKoiVs5dNvc;

	[CompilerGenerated]
	private MongBangDetailCanvas z42iVHiaV27;

	private bool kQ3iVUPGluH;

	internal static object FCA2IswpojaV7hZS7XDL;

	internal MongBangPlanCanvas PlanCanvas
	{
		[CompilerGenerated]
		get
		{
			return UKoiVs5dNvc;
		}
		[CompilerGenerated]
		private set
		{
			UKoiVs5dNvc = value;
		}
	}

	internal MongBangDetailCanvas ShopCanvas
	{
		[CompilerGenerated]
		get
		{
			return z42iVHiaV27;
		}
		[CompilerGenerated]
		private set
		{
			z42iVHiaV27 = value;
		}
	}

	public Mongbangdetailwindow(MongBangDetailViewModel u5J9vvCktVW2tKqLEEL1_1)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		tM2CzKiTVIL();
		KfhCzoSruvP();
		z9SCzznsqMr = u5J9vvCktVW2tKqLEEL1_1 ?? throw new ArgumentNullException("viewModel");
		DataContext = z9SCzznsqMr;
		CfOiVVNKZFJ = new DispatcherTimer
		{
			Interval = TimeSpan.FromMilliseconds(60.0)
		};
		CfOiVVNKZFJ.Tick += JtmCzPm6vll;
		xEPCzxNUXGR();
		ce3CzjQKJA7();
		Loaded += mCSCz3P3AGj;
		Closed += lc1CzZ99XI5;
		PreviewKeyDown += YWGCz9DaLuZ;
	}

	private void YWGCz9DaLuZ(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 13 && z9SCzznsqMr != null && z9SCzznsqMr.IsPickTitleBlockRegionMode)
		{
			z9SCzznsqMr.lSUCA1KB6c0();
			e.Handled = true;
		}
	}

	private void xEPCzxNUXGR()
	{
		z9SCzznsqMr.PlanCanvasUpdated += hMqCzJSdDUB;
		z9SCzznsqMr.ShopPageUpdated += cn2CzDre5lr;
		z9SCzznsqMr.FitPlanRequested += FoVCzb1xEMC;
		z9SCzznsqMr.FitShopRequested += EBJCzvZui0P;
		z9SCzznsqMr.ModelDataEdited += drUCzR787DT;
		z9SCzznsqMr.CloseRequested += SIxCzBJriEv;
		z9SCzznsqMr.RequestClose += SIxCzBJriEv;
		z9SCzznsqMr.RequestHide += GEjCzGivQMW;
		z9SCzznsqMr.RequestHideWindow += GEjCzGivQMW;
		z9SCzznsqMr.RequestShow += RwSCzhD6FFi;
		z9SCzznsqMr.RequestShowWindow += RwSCzhD6FFi;
	}

	private void fKBCzmryYPs()
	{
		z9SCzznsqMr.PlanCanvasUpdated -= hMqCzJSdDUB;
		z9SCzznsqMr.ShopPageUpdated -= cn2CzDre5lr;
		z9SCzznsqMr.FitPlanRequested -= FoVCzb1xEMC;
		z9SCzznsqMr.FitShopRequested -= EBJCzvZui0P;
		z9SCzznsqMr.ModelDataEdited -= drUCzR787DT;
		z9SCzznsqMr.CloseRequested -= SIxCzBJriEv;
		z9SCzznsqMr.RequestClose -= SIxCzBJriEv;
		z9SCzznsqMr.RequestHide -= GEjCzGivQMW;
		z9SCzznsqMr.RequestHideWindow -= GEjCzGivQMW;
		z9SCzznsqMr.RequestShow -= RwSCzhD6FFi;
		z9SCzznsqMr.RequestShowWindow -= RwSCzhD6FFi;
	}

	private void ce3CzjQKJA7()
	{
		if (PlanCanvas != null)
		{
			PlanCanvas.StripClicked += u5kCzwWbCbl;
			PlanCanvas.StripDoubleClicked += gtHCzQ4OhFe;
			PlanCanvas.ColumnSupportClicked += PrQCz6SGnxA;
			PlanCanvas.StripLengthPicked += dZ2CzrujkMb;
			PlanCanvas.NewStripDrawn += igHCzXXYAxD;
			PlanCanvas.StripExtendedOrTrimmed += hm7Cz04LlQa;
			PlanCanvas.ColumnRemoveRequested += j1WCz27jhy2;
			PlanCanvas.CanvasHintChanged += C8TCzfYVGME;
		}
		if (ShopCanvas != null)
		{
			ShopCanvas.SectionCutDragged += fNsCzIO9dwX;
			ShopCanvas.TagOffsetDragged += qjaCzygMQWZ;
			ShopCanvas.ViewBlockDragged += qakCzSa4x5O;
			ShopCanvas.StirrupPairPicked += gRrCzWQT4I0;
			ShopCanvas.TitleBlockRegionPicked += jiyCzcy2Nvn;
			ShopCanvas.PickTitleBlockRegionCancelled += PP7CzTigpe2;
		}
	}

	private void JETCzNxiXmX()
	{
		if (PlanCanvas != null)
		{
			PlanCanvas.StripClicked -= u5kCzwWbCbl;
			PlanCanvas.StripDoubleClicked -= gtHCzQ4OhFe;
			PlanCanvas.ColumnSupportClicked -= PrQCz6SGnxA;
			PlanCanvas.StripLengthPicked -= dZ2CzrujkMb;
			PlanCanvas.NewStripDrawn -= igHCzXXYAxD;
			PlanCanvas.StripExtendedOrTrimmed -= hm7Cz04LlQa;
			PlanCanvas.ColumnRemoveRequested -= j1WCz27jhy2;
			PlanCanvas.CanvasHintChanged -= C8TCzfYVGME;
		}
		if (ShopCanvas != null)
		{
			ShopCanvas.SectionCutDragged -= fNsCzIO9dwX;
			ShopCanvas.TagOffsetDragged -= qjaCzygMQWZ;
			ShopCanvas.ViewBlockDragged -= qakCzSa4x5O;
			ShopCanvas.StirrupPairPicked -= gRrCzWQT4I0;
			ShopCanvas.TitleBlockRegionPicked -= jiyCzcy2Nvn;
			ShopCanvas.PickTitleBlockRegionCancelled -= PP7CzTigpe2;
		}
	}

	private void jiyCzcy2Nvn(Point point_0, Point point_1)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		z9SCzznsqMr?.J5NCAuV324B(point_0, point_1);
	}

	private void PP7CzTigpe2()
	{
		z9SCzznsqMr?.lSUCA1KB6c0();
	}

	private void mCSCz3P3AGj(object sender, RoutedEventArgs e)
	{
		yYVCza5POht(() =>
		{
			if (PlanCanvas != null && z9SCzznsqMr.PlanData != null)
			{
				PlanCanvas.p58iiCDlXHZ(z9SCzznsqMr.PlanData, z9SCzznsqMr.SelectedStrip, z9SCzznsqMr.MultiSelectedStrips, bool_7: true);
			}
			if (z9SCzznsqMr.IsDetailWorkspaceActive)
			{
				if (z9SCzznsqMr.CurrentShopPage != null && ShopCanvas != null)
				{
					ShopCanvas.ptXiMM1LUc2(z9SCzznsqMr.CurrentShopPage, bool_8: true);
				}
				else if (z9SCzznsqMr.SelectedStrip != null)
				{
					z9SCzznsqMr.z6mCAYomB6f(bool_27: true);
				}
			}
			CtOCzgqnhxd(z9SCzznsqMr.MultiSelectedStrips, z9SCzznsqMr.SelectedStrip);
		});
	}

	private void lc1CzZ99XI5(object sender, EventArgs e)
	{
		CfOiVVNKZFJ.Stop();
		CfOiVVNKZFJ.Tick -= JtmCzPm6vll;
		JETCzNxiXmX();
		fKBCzmryYPs();
	}

	private void JtmCzPm6vll(object sender, EventArgs e)
	{
		CfOiVVNKZFJ.Stop();
		if (z9SCzznsqMr.IsDetailWorkspaceActive)
		{
			z9SCzznsqMr.z6mCAYomB6f(bool_27: false);
		}
		if (z9SCzznsqMr.IsPlanWorkspaceActive && PlanCanvas != null)
		{
			PlanCanvas.p58iiCDlXHZ(z9SCzznsqMr.PlanData, z9SCzznsqMr.SelectedStrip, z9SCzznsqMr.MultiSelectedStrips, bool_7: false);
		}
	}

	private void drUCzR787DT()
	{
		yYVCza5POht(() =>
		{
			CfOiVVNKZFJ.Stop();
			CfOiVVNKZFJ.Start();
		});
	}

	private void hMqCzJSdDUB(MongBangPlanData mongBangPlanData_0, MongBangStripModel akwrFHC4PUYRcdoe76H6_0, IList<MongBangStripModel> ilist_0, bool bool_4)
	{
		yYVCza5POht(() =>
		{
			if (PlanCanvas != null)
			{
				PlanCanvas.p58iiCDlXHZ(mongBangPlanData_0, akwrFHC4PUYRcdoe76H6_0, ilist_0, bool_4);
			}
			CtOCzgqnhxd(ilist_0, akwrFHC4PUYRcdoe76H6_0);
		});
	}

	private void cn2CzDre5lr(MongBangDetailSheet mongBangDetailSheet_0, bool bool_4)
	{
		yYVCza5POht(() =>
		{
			if (ShopCanvas != null)
			{
				ShopCanvas.ptXiMM1LUc2(mongBangDetailSheet_0, bool_4);
			}
		});
	}

	private void FoVCzb1xEMC()
	{
		yYVCza5POht(() =>
		{
			PlanCanvas?.p7EiiejVls0();
		});
	}

	private void EBJCzvZui0P()
	{
		yYVCza5POht(() =>
		{
			ShopCanvas?.Ql7iMxKP1Aa();
		});
	}

	private void SIxCzBJriEv()
	{
		yYVCza5POht(Close);
	}

	private void GEjCzGivQMW()
	{
		yYVCza5POht(Hide);
	}

	private void RwSCzhD6FFi()
	{
		yYVCza5POht(() =>
		{
			Show();
			Activate();
		});
	}

	private void u5kCzwWbCbl(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, bool bool_4)
	{
		z9SCzznsqMr.V99CAhGgyXQ(akwrFHC4PUYRcdoe76H6_0, bool_4);
	}

	private void gtHCzQ4OhFe(MongBangStripModel akwrFHC4PUYRcdoe76H6_0)
	{
		z9SCzznsqMr.UpnCAQO611m(akwrFHC4PUYRcdoe76H6_0);
	}

	private void PrQCz6SGnxA(MongBangPlanColumn mongBangPlanColumn_0)
	{
		z9SCzznsqMr.qhUCA65K7Sm(mongBangPlanColumn_0);
	}

	private void dZ2CzrujkMb(Point point_0, Point point_1)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		z9SCzznsqMr.FLJCAe46lSR(point_0, point_1);
	}

	private void igHCzXXYAxD(Point point_0, Point point_1)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		z9SCzznsqMr.tXUCAMEUOv8(point_0, point_1);
	}

	private void hm7Cz04LlQa(MongBangStripModel akwrFHC4PUYRcdoe76H6_0, Point point_0, Point point_1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		z9SCzznsqMr.NO0CAlXQ4p2(akwrFHC4PUYRcdoe76H6_0, point_0, point_1);
	}

	private void j1WCz27jhy2(MongBangPlanColumn mongBangPlanColumn_0, bool bool_4)
	{
		z9SCzznsqMr.c0ICArOiIFu(mongBangPlanColumn_0, bool_4);
	}

	private void C8TCzfYVGME(string string_0)
	{
		if (!string.IsNullOrEmpty(string_0))
		{
			z9SCzznsqMr.PlanCanvasHintText = string_0;
		}
	}

	private void fNsCzIO9dwX(int int_0, double double_0)
	{
		z9SCzznsqMr.TuoCAzBWM9u(int_0, double_0);
	}

	private void qjaCzygMQWZ(int int_0, Point point_0)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		z9SCzznsqMr.a49CFVtYfLV(int_0, point_0);
	}

	private void qakCzSa4x5O(string string_0, double double_0, double double_1)
	{
		z9SCzznsqMr.UVxCFnBSPEl(string_0, double_0, double_1);
	}

	private void gRrCzWQT4I0(int int_0, int int_1)
	{
		z9SCzznsqMr.as4CFs65vyb(int_0, int_1);
	}

	private void RrLCz84i21M(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			textBox.SelectAll();
		}
	}

	private void SWrCz5wCYQ2(object sender, MouseButtonEventArgs e)
	{
		if (sender is TextBox { IsKeyboardFocusWithin: false } textBox)
		{
			e.Handled = true;
			textBox.Focus();
		}
	}

	private void uw8CzuPJP24(object sender, KeyEventArgs e)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		if (!(sender is TextBox textBox))
		{
			return;
		}
		if ((int)e.Key != 6)
		{
			if ((int)e.Key == 13)
			{
				textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateTarget();
				Keyboard.ClearFocus();
				e.Handled = true;
			}
		}
		else
		{
			textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
			textBox.MoveFocus(new TraversalRequest((FocusNavigationDirection)0));
			e.Handled = true;
		}
	}

	private void Q84Cz1wihto(object sender, KeyEventArgs e)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		if (!(sender is TextBox textBox))
		{
			return;
		}
		if ((int)e.Key == 6)
		{
			textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
			string a = textBox.Tag as string;
			if (string.Equals(a, "TopSpan", StringComparison.Ordinal))
			{
				if (z9SCzznsqMr.ApplyTopSpanPresetCommand != null && z9SCzznsqMr.ApplyTopSpanPresetCommand.CanExecute(null))
				{
					z9SCzznsqMr.ApplyTopSpanPresetCommand.Execute(null);
				}
			}
			else if (string.Equals(a, "BotSupport", StringComparison.Ordinal) && z9SCzznsqMr.ApplyBotSupportPresetCommand != null && z9SCzznsqMr.ApplyBotSupportPresetCommand.CanExecute(null))
			{
				z9SCzznsqMr.ApplyBotSupportPresetCommand.Execute(null);
			}
			e.Handled = true;
		}
		else if ((int)e.Key == 13)
		{
			textBox.GetBindingExpression(TextBox.TextProperty)?.UpdateTarget();
			Keyboard.ClearFocus();
			e.Handled = true;
		}
	}

	private void xmuCz7d9ukg(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)e.Key == 32 && !(e.OriginalSource is TextBox) && z9SCzznsqMr.RemoveSelectedSupportCommand != null && z9SCzznsqMr.RemoveSelectedSupportCommand.CanExecute(null))
		{
			z9SCzznsqMr.RemoveSelectedSupportCommand.Execute(null);
			e.Handled = true;
		}
	}

	private void pUVCzOS1OEO(object sender, SelectionChangedEventArgs e)
	{
		if (mbriVnbNWav || StripsListBox == null)
		{
			return;
		}
		List<MongBangStripModel> list = ((ListBox)StripsListBox).SelectedItems.OfType<MongBangStripModel>().ToList();
		if (list.Count == 0)
		{
			return;
		}
		mbriVnbNWav = true;
		try
		{
			MongBangStripModel akwrFHC4PUYRcdoe76H6_ = ((e.AddedItems == null || e.AddedItems.Count <= 0) ? list.LastOrDefault() : (e.AddedItems[e.AddedItems.Count - 1] as MongBangStripModel));
			z9SCzznsqMr.psFCAwLdH0l(list, akwrFHC4PUYRcdoe76H6_);
		}
		finally
		{
			mbriVnbNWav = false;
		}
	}

	private void OG8Czqc9yFl(object sender, MouseButtonEventArgs e)
	{
		object obj = e?.OriginalSource;
		DependencyObject val = (DependencyObject)((obj is DependencyObject) ? obj : null);
		while (true)
		{
			if (val == null)
			{
				MongBangStripModel mongBangStripModel = z9SCzznsqMr.SelectedStrip ?? (((Selector)StripsListBox)?.SelectedItem as MongBangStripModel);
				if (mongBangStripModel != null)
				{
					z9SCzznsqMr.UpnCAQO611m(mongBangStripModel);
				}
				break;
			}
			if (!(val is CheckBox))
			{
				val = VisualTreeHelper.GetParent(val);
				continue;
			}
			break;
		}
	}

	private void CtOCzgqnhxd(IList<MongBangStripModel> ilist_0, MongBangStripModel akwrFHC4PUYRcdoe76H6_0)
	{
		if (mbriVnbNWav || StripsListBox == null)
		{
			return;
		}
		mbriVnbNWav = true;
		try
		{
			if (ilist_0 == null || ilist_0.Count <= 1)
			{
				if (akwrFHC4PUYRcdoe76H6_0 == null)
				{
					((ListBox)StripsListBox).SelectedItems.Clear();
				}
				else if (((ListBox)StripsListBox).SelectedItems.Count != 1 || ((ListBox)StripsListBox).SelectedItems[0] != akwrFHC4PUYRcdoe76H6_0)
				{
					((ListBox)StripsListBox).SelectedItems.Clear();
					if (((ItemsControl)StripsListBox).Items.Contains(akwrFHC4PUYRcdoe76H6_0))
					{
						((ListBox)StripsListBox).SelectedItems.Add(akwrFHC4PUYRcdoe76H6_0);
					}
				}
			}
			else
			{
				((ListBox)StripsListBox).SelectedItems.Clear();
				foreach (MongBangStripModel item in ilist_0)
				{
					if (item != null && ((ItemsControl)StripsListBox).Items.Contains(item))
					{
						((ListBox)StripsListBox).SelectedItems.Add(item);
					}
				}
			}
			if (akwrFHC4PUYRcdoe76H6_0 != null && ((ItemsControl)StripsListBox).Items.Contains(akwrFHC4PUYRcdoe76H6_0))
			{
				((ListBox)StripsListBox).ScrollIntoView((object)akwrFHC4PUYRcdoe76H6_0);
			}
		}
		finally
		{
			mbriVnbNWav = false;
		}
	}

	private void yYVCza5POht(Action action_1)
	{
		if (action_1 != null)
		{
			if (((DispatcherObject)this).Dispatcher.CheckAccess())
			{
				action_1();
			}
			else
			{
				((DispatcherObject)this).Dispatcher.Invoke(action_1);
			}
		}
	}

	private void tM2CzKiTVIL()
	{
		if (!kQ3iVUPGluH && !SaTCzESvnVC())
		{
			InitializeComponent();
		}
	}

	private bool SaTCzESvnVC()
	{
		int count = Resources.MergedDictionaries.Count;
		try
		{
			Assembly assembly = typeof(Mongbangdetailwindow).Assembly;
			string name = assembly.GetName().Name + ".g.resources";
			using Stream stream = assembly.GetManifestResourceStream(name);
			if (stream != null)
			{
				using (ResourceReader resourceReader = new ResourceReader(stream))
				{
					Stream stream2 = null;
					IDictionaryEnumerator enumerator = resourceReader.GetEnumerator();
					while (enumerator.MoveNext())
					{
						string text = enumerator.Key as string;
						if (!string.IsNullOrEmpty(text) && (string.Equals(text, "htstructural/addin/features/rebar/foundation/mongbang/mongbangdetailwindow.baml", StringComparison.OrdinalIgnoreCase) || text.EndsWith("/mongbangdetailwindow.baml", StringComparison.OrdinalIgnoreCase)))
						{
							if (!(enumerator.Value is Stream stream3))
							{
								if (enumerator.Value is byte[] buffer)
								{
									stream2 = new MemoryStream(buffer);
								}
							}
							else
							{
								stream2 = stream3;
							}
							break;
						}
					}
					if (stream2 != null)
					{
						Uri uri = new Uri("pack://application:,,,/LSTool;component/htstructural/addin/features/rebar/foundation/mongbang/mongbangdetailwindow.xaml", UriKind.Absolute);
						XamlReaderSettings xamlReaderSettings = new XamlReaderSettings
						{
							LocalAssembly = assembly,
							BaseUri = uri
						};
						using (stream2)
						{
							using Baml2006Reader baml2006Reader = new Baml2006Reader(stream2, xamlReaderSettings);
							MethodInfo methodInfo = Od0Cz4WKP2T();
							ParameterInfo[] array = ((!(methodInfo != null)) ? null : methodInfo.GetParameters());
							if (!(methodInfo != null) || array == null || array.Length != 5)
							{
								if (!(methodInfo != null) || array == null || array.Length != 4)
								{
									XamlObjectWriterSettings settings = new XamlObjectWriterSettings
									{
										RootObjectInstance = this
									};
									using XamlObjectWriter xamlWriter = new XamlObjectWriter(baml2006Reader.SchemaContext, settings);
									XamlServices.Transform(baml2006Reader, xamlWriter);
								}
								else
								{
									methodInfo.Invoke(null, new object[4] { baml2006Reader, false, this, uri });
								}
							}
							else
							{
								methodInfo.Invoke(null, new object[5] { baml2006Reader, false, this, null, uri });
							}
						}
						kQ3iVUPGluH = true;
						return true;
					}
					return false;
				}
			}
			return false;
		}
		catch (Exception)
		{
			while (Resources.MergedDictionaries.Count > count)
			{
				Resources.MergedDictionaries.RemoveAt(Resources.MergedDictionaries.Count - 1);
			}
			Content = null;
			kQ3iVUPGluH = false;
			return false;
		}
	}

	private static MethodInfo Od0Cz4WKP2T()
	{
		if (!rWNCztT7Ae5)
		{
			rWNCztT7Ae5 = true;
			try
			{
				Type type = typeof(FrameworkElement).Assembly.GetType("System.Windows.Markup.WpfXamlLoader", throwOnError: false);
				if (type == null)
				{
					return null;
				}
				MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
				MethodInfo methodInfo = null;
				foreach (MethodInfo methodInfo2 in methods)
				{
					if (string.Equals(methodInfo2.Name, "LoadBaml", StringComparison.Ordinal))
					{
						ParameterInfo[] parameters = methodInfo2.GetParameters();
						if (parameters.Length == 5)
						{
							cnRCzpoaVdN = methodInfo2;
							return cnRCzpoaVdN;
						}
						if (parameters.Length == 4 && methodInfo == null)
						{
							methodInfo = methodInfo2;
						}
					}
				}
				cnRCzpoaVdN = methodInfo;
			}
			catch
			{
				cnRCzpoaVdN = null;
			}
			return cnRCzpoaVdN;
		}
		return cnRCzpoaVdN;
	}

	private void KfhCzoSruvP()
	{
		PlanCanvas = new MongBangPlanCanvas
		{
			Name = "PlanCanvas",
			ClipToBounds = true
		};
		PlanCanvas.SetBinding(MongBangPlanCanvas.FnPieCLei1l, new Binding("PlanToolMode")
		{
			Mode = BindingMode.TwoWay
		});
		PlanCanvas.SetBinding(MongBangPlanCanvas.AEFiei4KRKk, new Binding("IsOsnapEnabled")
		{
			Mode = BindingMode.TwoWay
		});
		PlanCanvas.SetBinding(MongBangPlanCanvas.OwqieeoLev2, new Binding("PlanOsnapModes")
		{
			Mode = BindingMode.TwoWay
		});
		PlanCanvas.SetBinding(MongBangPlanCanvas.Cs2ielyiW3Z, new Binding("IsOrthoEnabled")
		{
			Mode = BindingMode.TwoWay
		});
		if (PlanCanvasHost != null)
		{
			((Panel)PlanCanvasHost).Children.Clear();
			((Panel)PlanCanvasHost).Children.Add(PlanCanvas);
		}
		ShopCanvas = new MongBangDetailCanvas
		{
			Name = "ShopCanvas",
			ClipToBounds = true
		};
		ShopCanvas.SetBinding(MongBangDetailCanvas.OoiiMkNJ6sb, new Binding("IsPickStirrupMode")
		{
			Mode = BindingMode.TwoWay
		});
		ShopCanvas.SetBinding(MongBangDetailCanvas.JNRiMAFbZv2, new Binding("IsClosedStirrupType")
		{
			Mode = BindingMode.OneWay
		});
		ShopCanvas.SetBinding(MongBangDetailCanvas.hWBiMFGkQbk, new Binding("IsPickTitleBlockRegionMode")
		{
			Mode = BindingMode.TwoWay
		});
		if (ShopCanvasHost != null)
		{
			((Decorator)ShopCanvasHost).Child = ShopCanvas;
		}
	}


	[CompilerGenerated]
	private void eqlCzkpb8MP()
	{
		if (PlanCanvas != null && z9SCzznsqMr.PlanData != null)
		{
			PlanCanvas.p58iiCDlXHZ(z9SCzznsqMr.PlanData, z9SCzznsqMr.SelectedStrip, z9SCzznsqMr.MultiSelectedStrips, bool_7: true);
		}
		if (z9SCzznsqMr.IsDetailWorkspaceActive)
		{
			if (z9SCzznsqMr.CurrentShopPage != null && ShopCanvas != null)
			{
				ShopCanvas.ptXiMM1LUc2(z9SCzznsqMr.CurrentShopPage, bool_8: true);
			}
			else if (z9SCzznsqMr.SelectedStrip != null)
			{
				z9SCzznsqMr.z6mCAYomB6f(bool_27: true);
			}
		}
		CtOCzgqnhxd(z9SCzznsqMr.MultiSelectedStrips, z9SCzznsqMr.SelectedStrip);
	}

	[CompilerGenerated]
	private void PqTCzAwFl93()
	{
		CfOiVVNKZFJ.Stop();
		CfOiVVNKZFJ.Start();
	}

	[CompilerGenerated]
	private void ubACzFSYisT()
	{
		PlanCanvas?.p7EiiejVls0();
	}

	[CompilerGenerated]
	private void tk5CzY9ITkk()
	{
		ShopCanvas?.Ql7iMxKP1Aa();
	}

	[CompilerGenerated]
	private void ETnCzdQnBvA()
	{
		Show();
		Activate();
	}

	internal static bool NJEK9Awpk5RpgdYhSbQ1()
	{
		return FCA2IswpojaV7hZS7XDL == null;
	}
}

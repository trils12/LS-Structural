using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Autodesk.Revit.UI;

namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public partial class HtAICopilotPane : Page, IDockablePaneProvider, IHtAiCopilotView, INotifyPropertyChanged, IComponentConnector, IStyleConnector
{
	private readonly HtAiExternalHandler PfiLurGkkDi;

	private readonly ExternalEvent SWLLuXv2hIb;

	private double csLLu0nRwys;

	private double xoULu20dij0 = 46.0;

	[CompilerGenerated]
	private readonly HtAiCopilotViewModel xmmLufbOv5I;

	private bool WhlLuIDoxIC;

	private bool XYyLuyePL42;

	private static object Vxy4QxwuO1FNYnj6Lvdw;

	public HtAiCopilotViewModel ViewModel
	{
		[CompilerGenerated]
		get
		{
			return xmmLufbOv5I;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public HtAICopilotPane()
	{
		InitializeComponent();
		PfiLurGkkDi = new HtAiExternalHandler();
		PfiLurGkkDi.View = this;
		try
		{
			SWLLuXv2hIb = ExternalEvent.Create(PfiLurGkkDi);
		}
		catch
		{
			SWLLuXv2hIb = null;
		}
		xmmLufbOv5I = new HtAiCopilotViewModel(null, SWLLuXv2hIb, PfiLurGkkDi);
		DataContext = ViewModel;
	}

	public HtAICopilotPane(HtAiCopilotViewModel htAiCopilotViewModel_1)
	{
		InitializeComponent();
		PfiLurGkkDi = null;
		SWLLuXv2hIb = null;
		xmmLufbOv5I = htAiCopilotViewModel_1 ?? throw new ArgumentNullException("vm");
		DataContext = ViewModel;
	}

	public void SetupDockablePane(DockablePaneProviderData dockablePaneProviderData_0)
	{
		dockablePaneProviderData_0.FrameworkElement = this;
		dockablePaneProviderData_0.InitialState = new DockablePaneState
		{
			DockPosition = DockPosition.Tabbed,
			TabBehind = DockablePanes.BuiltInDockablePanes.ProjectBrowser
		};
	}

	private void AIrL570gVIR(object sender, RoutedEventArgs e)
	{
		ViewModel.jccLWJh3aUO(0);
	}

	private void BnfL5O2CIau(object sender, RoutedEventArgs e)
	{
		ViewModel.jccLWJh3aUO(1);
	}

	private void RX9L5qB0y00(object sender, RoutedEventArgs e)
	{
		ViewModel.jccLWJh3aUO(2);
	}

	private void RmNL5gqS8yq(object sender, RoutedEventArgs e)
	{
		ViewModel.HOfLW0ImI0k();
	}

	private void BAnL5aejEJj(object sender, RoutedEventArgs e)
	{
		ViewModel.Bs0LWDgGFYQ();
		((UIElement)TxtPromptInput)?.Focus();
	}

	private void gqRL5KWTr2n(object sender, MouseButtonEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: AiChatSession dataContext })
		{
			ViewModel.XOSLWBiIrly(dataContext);
			((ScrollViewer)ChatScrollViewer)?.ScrollToEnd();
		}
	}

	private void FkqL5E1sH15(object sender, RoutedEventArgs e)
	{
		if (sender is Button { DataContext: AiChatSession dataContext })
		{
			ViewModel.uItLWGlXU8I(dataContext);
		}
	}

	private void JJNL548wDkO(object sender, RoutedEventArgs e)
	{
		ViewModel.UecLWhTdB27();
	}

	private void hlTL5onY9kv(object sender, RoutedEventArgs e)
	{
		ViewModel.SelectedPromptSubTabIndex = 0;
	}

	private void bbOL5kCQ08e(object sender, RoutedEventArgs e)
	{
		ViewModel.SelectedPromptSubTabIndex = 1;
	}

	private void MqAL5AyRkH2(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: AiSavedPrompt dataContext })
		{
			ViewModel.KAWLWQpJZic(dataContext);
			((UIElement)TxtPromptInput)?.Focus();
			if (TxtPromptInput != null)
			{
				((System.Windows.Controls.TextBox)TxtPromptInput).CaretIndex = ((System.Windows.Controls.TextBox)TxtPromptInput).Text.Length;
			}
		}
	}

	private void aK4L5F8oJUw(object sender, RoutedEventArgs e)
	{
		if (sender is Button { DataContext: AiSavedPrompt dataContext })
		{
			ViewModel.AJZLW6RqhW6(dataContext);
		}
	}

	private void tnSL5YO2hsl(object sender, RoutedEventArgs e)
	{
		if (sender is Button { DataContext: AiChatMessageViewModel dataContext })
		{
			ViewModel.MY7LWrC8aoF(dataContext.Content);
		}
	}

	private void XqxL5dMY5mr(object sender, RoutedEventArgs e)
	{
		ViewModel.NNbLWRRi7qn();
	}

	private void wFTL5pB6bPG(object sender, RoutedEventArgs e)
	{
		if (sender is Button { DataContext: AiPromptChip dataContext })
		{
			ViewModel.PromptText = dataContext.PromptText;
			((UIElement)TxtPromptInput).Focus();
			((System.Windows.Controls.TextBox)TxtPromptInput).CaretIndex = ((System.Windows.Controls.TextBox)TxtPromptInput).Text.Length;
		}
	}

	private void MIbL5tITCbT(object sender, RoutedEventArgs e)
	{
		ViewModel.cDHLWZJclJk();
	}

	private void zhXL5zi0fqe(object sender, RoutedEventArgs e)
	{
		ViewModel.mbPLWPOjNgU();
	}

	private void VwiLuVNYqUp(object sender, RoutedEventArgs e)
	{
		ViewModel.mOSLSO9Oplh();
	}

	private void H46LunHCsGr(object sender, RoutedEventArgs e)
	{
		if (sender is FrameworkElement { DataContext: AiImageAttachment dataContext })
		{
			ViewModel.ltKLS7AM118(dataContext);
			e.Handled = true;
		}
	}

	private void bDtLusIvg03(object sender, MouseWheelEventArgs e)
	{
		if (sender is ScrollViewer { ScrollableWidth: not (<=0.0) } scrollViewer)
		{
			scrollViewer.ScrollToHorizontalOffset(scrollViewer.HorizontalOffset - (double)e.Delta * 0.5);
			e.Handled = true;
		}
	}

	private void I3BLuH1tfhN(object sender, DragStartedEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Point position = Mouse.GetPosition(this);
		csLLu0nRwys = position.Y;
		xoULu20dij0 = ((TxtPromptInput != null && !(((FrameworkElement)TxtPromptInput).ActualHeight <= 0.0)) ? ((FrameworkElement)TxtPromptInput).ActualHeight : 46.0);
	}

	private void Uc0LuUfJGw9(object sender, DragDeltaEventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (TxtPromptInput != null)
		{
			Point position = Mouse.GetPosition(this);
			double y = position.Y;
			double num = csLLu0nRwys - y;
			double num2 = Math.Max(46.0, Math.Min(360.0, xoULu20dij0 + num));
			((FrameworkElement)TxtPromptInput).MinHeight = num2;
			((FrameworkElement)TxtPromptInput).MaxHeight = num2;
			((FrameworkElement)TxtPromptInput).Height = num2;
		}
	}

	private void HNDLuLd2w3M(object sender, MouseButtonEventArgs e)
	{
		if (TxtPromptInput != null)
		{
			((FrameworkElement)TxtPromptInput).Height = double.NaN;
			((FrameworkElement)TxtPromptInput).MinHeight = 46.0;
			((FrameworkElement)TxtPromptInput).MaxHeight = 140.0;
			e.Handled = true;
		}
	}

	private void hg7LuCeDEP6(object sender, RoutedEventArgs e)
	{
		ViewModel.m3cLSaoQILV();
	}

	private void MZVLuilX0ll(object sender, RoutedEventArgs e)
	{
		if (((FrameworkElement)BtnAttachMenu)?.ContextMenu != null)
		{
			((FrameworkElement)BtnAttachMenu).ContextMenu.PlacementTarget = (UIElement)BtnAttachMenu;
			((FrameworkElement)BtnAttachMenu).ContextMenu.IsOpen = true;
		}
	}

	private void sW7LueLuAtM(object sender, RoutedEventArgs e)
	{
		ViewModel.kGZLSAqZvPZ();
	}

	private void kwKLulZn7Ky(object sender, RoutedEventArgs e)
	{
		ViewModel.ipFLSoN1SQh();
	}

	private void OYNLuMppIMG(object sender, RoutedEventArgs e)
	{
		ViewModel.YaTLSEqlbyI();
	}

	public void kYRLu9MnFPU()
	{
		((DispatcherObject)this).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
		{
			((UIElement)ChatScrollViewer)?.UpdateLayout();
			((ScrollViewer)ChatScrollViewer)?.ScrollToEnd();
		}), (DispatcherPriority)6, Array.Empty<object>());
	}

	private async void QA1LuxWukXK(object sender, RoutedEventArgs e)
	{
		await ViewModel.JdkLW8c6PsA();
		kYRLu9MnFPU();
	}

	private async void oQFLumI9ySR(object sender, KeyEventArgs e)
	{
		if ((Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2 && (int)e.Key == 65)
		{
			try
			{
				if (Clipboard.ContainsImage())
				{
					BitmapSource image = Clipboard.GetImage();
					if (image != null)
					{
						using (MemoryStream memoryStream = new MemoryStream())
						{
							PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
							pngBitmapEncoder.Frames.Add(BitmapFrame.Create(image));
							pngBitmapEncoder.Save(memoryStream);
							string string_ = Convert.ToBase64String(memoryStream.ToArray());
							ViewModel.VG8LSujir4D(string_, $"Clipboard #{ViewModel.AttachedImages.Count + 1}");
						}
						e.Handled = true;
						return;
					}
				}
				if (Clipboard.ContainsFileDropList())
				{
					StringCollection fileDropList = Clipboard.GetFileDropList();
					if (fileDropList != null && fileDropList.Count > 0)
					{
						List<string> list = new List<string>();
						StringEnumerator enumerator = fileDropList.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								string current = enumerator.Current;
								if (!string.IsNullOrWhiteSpace(current) && File.Exists(current))
								{
									list.Add(current);
								}
							}
						}
						finally
						{
							if (enumerator is IDisposable disposable)
							{
								disposable.Dispose();
							}
						}
						if (list.Count > 0)
						{
							ViewModel.GuNLSKqExLw(list);
							e.Handled = true;
							return;
						}
					}
				}
			}
			catch
			{
			}
		}
		if ((int)e.Key == 6 && !Keyboard.IsKeyDown((Key)116) && !Keyboard.IsKeyDown((Key)117))
		{
			e.Handled = true;
			await ViewModel.JdkLW8c6PsA();
			kYRLu9MnFPU();
		}
	}

	private void Ur3LujEeNef(object sender, DragEventArgs e)
	{
		if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			e.Effects = DragDropEffects.Copy;
			e.Handled = true;
		}
	}

	private void a3ELuN0vqhC(object sender, DragEventArgs e)
	{
		try
		{
			if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop) && e.Data.GetData(DataFormats.FileDrop) is string[] array && array.Length != 0)
			{
				ViewModel.GuNLSKqExLw(array);
				e.Handled = true;
			}
		}
		catch (Exception ex)
		{
			ViewModel.prpLWfP6SWp("Loi keo tha tep: " + ex.Message);
		}
	}

	private void Tt2LucsBxKY(string? string_0, ref string? string_1)
	{
		string text = string_1;
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			string text2 = AiImageAttachment.HOwLqvckb4K(string_0);
			if (!string.IsNullOrEmpty(text2))
			{
				string text3 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "AiExports");
				if (!Directory.Exists(text3))
				{
					Directory.CreateDirectory(text3);
				}
				text = Path.Combine(text3, "ChatImage_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png");
				byte[] bytes = Convert.FromBase64String(text2);
				File.WriteAllBytes(text, bytes);
				string_1 = text;
			}
		}
		if (!string.IsNullOrEmpty(text) && File.Exists(text))
		{
			Process.Start(new ProcessStartInfo(text)
			{
				UseShellExecute = true
			});
		}
	}

	private void t3OLuToKjDq(object sender, MouseButtonEventArgs e)
	{
		try
		{
			object originalSource = e.OriginalSource;
			DependencyObject val = (DependencyObject)((originalSource is DependencyObject) ? originalSource : null);
			while (true)
			{
				if (val == null || val == sender)
				{
					if (sender is FrameworkElement { DataContext: AiImageAttachment dataContext })
					{
						string string_ = dataContext.FilePath;
						Tt2LucsBxKY(dataContext.Base64, ref string_);
						dataContext.FilePath = string_;
					}
					break;
				}
				if (!(val is ButtonBase))
				{
					val = VisualTreeHelper.GetParent(val);
					continue;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			ViewModel.prpLWfP6SWp("Khong the mo hinh anh: " + ex.Message);
		}
	}

	private void xspLu3N7B6O(object sender, MouseButtonEventArgs e)
	{
		try
		{
			if (sender is FrameworkElement frameworkElement)
			{
				if (frameworkElement.DataContext is AiImageAttachment aiImageAttachment2)
				{
					string string_ = aiImageAttachment2.FilePath;
					Tt2LucsBxKY(aiImageAttachment2.Base64, ref string_);
					aiImageAttachment2.FilePath = string_;
				}
				else if (frameworkElement.DataContext is AiChatMessageViewModel zGiXrVLqY0RqOFHf2kR5)
				{
					string string_2 = zGiXrVLqY0RqOFHf2kR5.AttachedImageFilePath;
					Tt2LucsBxKY(zGiXrVLqY0RqOFHf2kR5.AttachedImageBase64, ref string_2);
					zGiXrVLqY0RqOFHf2kR5.AttachedImageFilePath = string_2;
				}
			}
		}
		catch (Exception ex)
		{
			ViewModel.prpLWfP6SWp("Khong the mo hinh anh: " + ex.Message);
		}
	}

	private void SYiLuZPigjq(object sender, RoutedEventArgs e)
	{
		try
		{
			if (sender is FrameworkElement { DataContext: AiChatMessageViewModel dataContext })
			{
				string attachedFilePath = dataContext.AttachedFilePath;
				if (string.IsNullOrEmpty(attachedFilePath) || !File.Exists(attachedFilePath))
				{
					ViewModel.prpLWfP6SWp("Tep khong con ton tai tren o dia.");
					return;
				}
				Process.Start(new ProcessStartInfo(attachedFilePath)
				{
					UseShellExecute = true
				});
			}
		}
		catch (Exception ex)
		{
			ViewModel.prpLWfP6SWp("Khong the mo tep: " + ex.Message);
		}
	}

	private void oW3LuPKS6mm(object sender, RoutedEventArgs e)
	{
		try
		{
			if (sender is FrameworkElement { DataContext: AiChatMessageViewModel dataContext })
			{
				string attachedFilePath = dataContext.AttachedFilePath;
				if (string.IsNullOrEmpty(attachedFilePath) || !File.Exists(attachedFilePath))
				{
					ViewModel.prpLWfP6SWp("Khong tim thay duong dan thu muc cua tep.");
					return;
				}
				Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + attachedFilePath + "\"")
				{
					UseShellExecute = true
				});
			}
		}
		catch (Exception ex)
		{
			ViewModel.prpLWfP6SWp("Khong the mo thu muc: " + ex.Message);
		}
	}

	private async void YOVLuRjHiVU(object sender, RoutedEventArgs e)
	{
		await ViewModel.YdHLWy0GLau();
	}

	private async void DdlLuJKB3rw(object sender, RoutedEventArgs e)
	{
		await ViewModel.OsXLWS4sWgC();
	}

	private void zKALuD4BH4d(object sender, RoutedEventArgs e)
	{
		ViewModel.HTCLW21O8w6();
	}

	private void xB2LubL2otn(object sender, RoutedEventArgs e)
	{
		ViewModel.aoILS5REcnA();
	}

	private void EUwLuvEejZT(object sender, RoutedEventArgs e)
	{
		h1dLuh7Z0wn();
	}

	private void kPnLuBeaWa3(object sender, RoutedEventArgs e)
	{
		if (!WhlLuIDoxIC)
		{
			ViewModel.ApiKey = ((PasswordBox)PwdApiKey).Password;
		}
	}

	private void D82LuGNCWmF(object sender, RoutedEventArgs e)
	{
		bool flag;
		if (!(flag = ((UIElement)TxtApiKeyPlain).Visibility != Visibility.Visible))
		{
			h1dLuh7Z0wn();
		}
		((UIElement)TxtApiKeyPlain).Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		((UIElement)PwdApiKey).Visibility = (flag ? Visibility.Collapsed : Visibility.Visible);
		((ContentControl)BtnToggleApiKey).Content = ((!flag) ? "Hiện" : "Ẩn");
	}

	private void h1dLuh7Z0wn()
	{
		string text = ViewModel.ApiKey ?? string.Empty;
		if (((PasswordBox)PwdApiKey).Password == text)
		{
			return;
		}
		WhlLuIDoxIC = true;
		try
		{
			((PasswordBox)PwdApiKey).Password = text;
		}
		finally
		{
			WhlLuIDoxIC = false;
		}
	}

	private void sKbLuwQXFcL(object sender, RoutedEventArgs e)
	{
		if (sender is Button { DataContext: AiChatMessageViewModel dataContext })
		{
			ViewModel.YddLWYSXiGp(dataContext, bool_6: true);
		}
	}

	private void JbdLuQOCsM6(object sender, RoutedEventArgs e)
	{
		if (sender is Button { DataContext: AiChatMessageViewModel dataContext })
		{
			ViewModel.YddLWYSXiGp(dataContext, bool_6: false);
		}
	}

	public void OnViewportCaptured(string? string_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			if (!string.IsNullOrWhiteSpace(string_0))
			{
				ViewModel.VG8LSujir4D(string_0, $"Viewport #{ViewModel.AttachedImages.Count + 1}");
			}
		}));
	}

	public void OnElementsPicked(string string_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			ViewModel.XqELSFw9x5V(string_0);
			((UIElement)TxtPromptInput).Focus();
			((System.Windows.Controls.TextBox)TxtPromptInput).CaretIndex = ((System.Windows.Controls.TextBox)TxtPromptInput).Text.Length;
		}));
	}

	public void OnSkillActionExecuted(string string_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			string string_1 = ((!string_0.Contains("\n")) ? string_0 : "✓ Đã hoàn tất tác vụ.");
			ViewModel.prpLWfP6SWp(string_1);
			ViewModel.gLXLWTu8nMl(string_0);
			kYRLu9MnFPU();
		}));
	}

	public void UpdateActiveScope(string string_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			ViewModel.ActiveScopeText = string_0;
			ViewModel.prpLWfP6SWp("Da cap nhat Scope: " + string_0);
		}));
	}

	public void ShowStatusNotification(string string_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			ViewModel.prpLWfP6SWp(string_0);
		}));
	}

	protected virtual void OnPropertyChanged(string string_0)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_0));
	}

	[CompilerGenerated]
	private void VVsLu6g2duh()
	{
		((UIElement)ChatScrollViewer)?.UpdateLayout();
		((ScrollViewer)ChatScrollViewer)?.ScrollToEnd();
	}

	internal static bool W2fpkuwuqvk7lZHSwl1f()
	{
		return Vxy4QxwuO1FNYnj6Lvdw == null;
	}
}

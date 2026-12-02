using System;
using System.Collections;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Autodesk.Revit.UI;
using Autodesk.Windows;
using HtStructural.Addin.Features.Modeling.SteelConnection;

namespace HtStructural.Addin;

public static class ContextMenuService
{
	private static bool IBBsCpg5672;

	private static UIApplication POjsCtm4ckZ;

	private static object xuJsCzlVO6y;

	internal static object FoMEjXwUd1Ean2EI3n8h;

	public static void Initialize(UIApplication uiApp)
	{
		POjsCtm4ckZ = uiApp;
		if (LogHelper.SFNndHM4qyH() == null)
		{
			LogHelper.Initialize(null, $"ContextMenuDebug_{DateTime.Now:yyyyMMdd_HHmmss}.log");
		}
	}

	public static void QTVsCE3cnMd()
	{
		if (IBBsCpg5672)
		{
			return;
		}
		try
		{
			if (Application.Current != null && Application.Current.MainWindow != null)
			{
				xuJsCzlVO6y = Application.Current.MainWindow;
				((UIElement)xuJsCzlVO6y).PreviewMouseRightButtonUp += K7XsCoc1aF4;
				IBBsCpg5672 = true;
				LogHelper.Log("[ContextMenuService] Registered via Application.Current.MainWindow.");
				return;
			}
			try
			{
				nint applicationWindow = ComponentManager.ApplicationWindow;
				if (applicationWindow != IntPtr.Zero)
				{
					HwndSource hwndSource = HwndSource.FromHwnd(applicationWindow);
					if (hwndSource != null && hwndSource.RootVisual is FrameworkElement frameworkElement)
					{
						xuJsCzlVO6y = frameworkElement;
						((UIElement)xuJsCzlVO6y).PreviewMouseRightButtonUp += K7XsCoc1aF4;
						IBBsCpg5672 = true;
						LogHelper.Log("[ContextMenuService] Registered via ComponentManager.ApplicationWindow (HwndSource).");
						return;
					}
				}
			}
			catch (Exception ex)
			{
				LogHelper.Log("[ContextMenuService] Error trying HwndSource: " + ex.Message);
			}
			LogHelper.Log("[ContextMenuService] Failed to register: Could not find Revit Main Window.");
		}
		catch (Exception ex2)
		{
			LogHelper.Log("[ContextMenuService] Error registering: " + ex2.Message);
		}
	}

	public static void YOnsC4hWJO6()
	{
		if (!IBBsCpg5672)
		{
			return;
		}
		try
		{
			if (xuJsCzlVO6y != null)
			{
				((UIElement)xuJsCzlVO6y).PreviewMouseRightButtonUp -= K7XsCoc1aF4;
				xuJsCzlVO6y = null;
			}
			IBBsCpg5672 = false;
			LogHelper.Log("[ContextMenuService] Unregistered successfully.");
		}
		catch (Exception ex)
		{
			LogHelper.Log("[ContextMenuService] Error unregistering: " + ex.Message);
		}
	}

	private static void K7XsCoc1aF4(object object_2, object object_3)
	{
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		try
		{
			LogHelper.Log("[ContextMenuService] Right click detected.");
			int valueOrDefault = (POjsCtm4ckZ?.ActiveUIDocument?.Selection?.GetElementIds().Count).GetValueOrDefault();
			LogHelper.Log($"[ContextMenuService] Selection count: {valueOrDefault}");
			if (valueOrDefault > 0)
			{
				DispatcherTimer nBT3C3hkMRx = new DispatcherTimer();
				nBT3C3hkMRx.Interval = TimeSpan.FromMilliseconds(200.0);
				nBT3C3hkMRx.Tick += (object? sender, EventArgs e) =>
				{
					nBT3C3hkMRx.Stop();
					cfCsCkvcQOc();
				};
				nBT3C3hkMRx.Start();
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("[ContextMenuService] Error in handler: " + ex.Message);
		}
	}

	private static void cfCsCkvcQOc()
	{
		try
		{
			LogHelper.Log("[ContextMenuService] Attempting to inject items...");
			bool flag = false;
			foreach (PresentationSource currentSource in PresentationSource.CurrentSources)
			{
				if (currentSource.RootVisual is FrameworkElement dependencyObject_)
				{
					System.Windows.Controls.ContextMenu contextMenu = cZksCAEUvYI<System.Windows.Controls.ContextMenu>((DependencyObject)(object)dependencyObject_);
					if (contextMenu != null && contextMenu.IsOpen)
					{
						LogHelper.Log("[ContextMenuService] Found open ContextMenu!");
						CcCsCYUr8dV(contextMenu);
						flag = true;
						return;
					}
				}
			}
			if (!flag)
			{
				LogHelper.Log("[ContextMenuService] Could not find any open ContextMenu.");
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("[ContextMenuService] Error adding items: " + ex.Message);
		}
	}

	private static T cZksCAEUvYI<T>(DependencyObject dependencyObject_0) where T : DependencyObject
	{
		for (int i = 0; i < VisualTreeHelper.GetChildrenCount(dependencyObject_0); i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(dependencyObject_0, i);
			T val = (T)(object)((child is T) ? child : null);
			if (val == null)
			{
				T val2 = cZksCAEUvYI<T>(child);
				if (val2 != null)
				{
					return val2;
				}
				continue;
			}
			return val;
		}
		return default;
	}

	private static void CcCsCYUr8dV(ItemsControl itemsControl_0)
	{
		foreach (object item in (IEnumerable)itemsControl_0.Items)
		{
			if (item is System.Windows.Controls.MenuItem { Header: not null } menuItem && menuItem.Header.ToString() == "HT Modify Tools")
			{
				return;
			}
		}
		itemsControl_0.Items.Add(new Separator());
		System.Windows.Controls.MenuItem menuItem2 = new System.Windows.Controls.MenuItem
		{
			Header = "HT Modify Tools",
			FontWeight = FontWeights.Bold
		};
		menuItem2.Items.Add(hG8sCdP7O0O("Move (MV)", PostableCommand.Move));
		menuItem2.Items.Add(hG8sCdP7O0O("Copy (CO)", PostableCommand.Copy));
		menuItem2.Items.Add(hG8sCdP7O0O("Rotate (RO)", PostableCommand.Rotate));
		menuItem2.Items.Add(hG8sCdP7O0O("Align (AL)", PostableCommand.Align));
		menuItem2.Items.Add(new Separator());
		menuItem2.Items.Add(hG8sCdP7O0O("Mirror (Pick Axis)", PostableCommand.MirrorPickAxis));
		menuItem2.Items.Add(hG8sCdP7O0O("Mirror (Draw Axis)", PostableCommand.MirrorDrawAxis));
		menuItem2.Items.Add(new Separator());
		menuItem2.Items.Add(hG8sCdP7O0O("Offset (OF)", PostableCommand.Offset));
		menuItem2.Items.Add(hG8sCdP7O0O("Trim/Extend (TR)", PostableCommand.TrimOrExtendToCorner));
		itemsControl_0.Items.Add(menuItem2);
	}

	private static System.Windows.Controls.MenuItem hG8sCdP7O0O(string string_0, PostableCommand postableCommand_0)
	{
		System.Windows.Controls.MenuItem menuItem = new System.Windows.Controls.MenuItem();
		menuItem.Header = string_0;
		menuItem.Click += (object sender, RoutedEventArgs e) =>
		{
			try
			{
				RevitCommandId revitCommandId = RevitCommandId.LookupPostableCommandId(postableCommand_0);
				if (revitCommandId == null || !POjsCtm4ckZ.CanPostCommand(revitCommandId))
				{
					Autodesk.Revit.UI.TaskDialog.Show("Error", "Cannot execute command.");
				}
				else
				{
					POjsCtm4ckZ.PostCommand(revitCommandId);
				}
			}
			catch (Exception ex)
			{
				LogHelper.Log("[ContextMenuService] Error executing " + string_0 + ": " + ex.Message);
			}
		};
		return menuItem;
	}

	internal static bool i8I4MowUpwnj10myScCj()
	{
		return FoMEjXwUd1Ean2EI3n8h == null;
	}
}

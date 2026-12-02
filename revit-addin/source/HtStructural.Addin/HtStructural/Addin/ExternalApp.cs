#define TRACE
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Threading;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Events;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;
using HtStructural.Addin.Features.Management.FolderManager;
using HtStructural.Addin.Features.Detailing.QuickRebarSchedule;
using HtStructural.Addin.Features.Setup.HtMCP.UI;
using HtStructural.Addin.Features.Setup.Management;
using HtStructural.Addin.Features.Numbering.ToaDoCoc;
using HtStructural.Addin.Features.Rebar.Slab.FloorRebar;
using HtStructural.Addin.Localization;
using HtStructural.Addin.Features.Setup.UpdaterManager;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;
using HtStructural.Addin.Features.Management.FamilyBrowser;
using HtStructural.Addin.Features.Setup.About;
using HtStructural.Addin.Features.Management.AutoBackup;
using HtStructural.Addin.Features.Management.RC2DLibrary.UI;
using HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;
using HtStructural.Addin.Features.Setup.HtAI.UI;
using HtStructural.Addin.Features.Setup.CommandPalette;
using HtStructural.Addin.Features.Numbering.DanhSoTenMongGroup;

namespace HtStructural.Addin;

public class ExternalApp : IExternalApplication
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static UnhandledExceptionEventHandler _003C_003E9__14_0;

		public static DispatcherUnhandledExceptionEventHandler _003C_003E9__14_1;

		public static EventHandler<ApplicationInitializedEventArgs> _003C_003E9__14_2;

		public static Func<Exception, bool> _003C_003E9__14_6;

		public static Func<Exception, string> _003C_003E9__14_7;

		public static Func<Type, bool> _003C_003E9__35_0;

		public static Func<Type, bool> _003C_003E9__35_2;

		public static Func<Type, bool> _003C_003E9__35_3;

		public static Func<Type, bool> _003C_003E9__35_4;

		public static Func<Type, bool> _003C_003E9__35_5;

		public static Func<Type, bool> _003C_003E9__35_6;

		public static Func<string, bool> _003C_003E9__37_0;

		private static _003C_003Ec hNWmt2rmZ95cNyu9pQC0;

		static _003C_003Ec()
		{
			_003C_003E9 = new _003C_003Ec();
		}

		internal void _003COnStartup_003Eb__14_0(object sender, UnhandledExceptionEventArgs e)
		{
			Exception ex = e.ExceptionObject as Exception;
			LogCrash("AppDomain.UnhandledException", ex);
		}

		internal void _003COnStartup_003Eb__14_1(object sender, DispatcherUnhandledExceptionEventArgs e)
		{
			LogCrash("DispatcherUnhandledException", e.Exception);
		}

		internal void _003COnStartup_003Eb__14_2(object? sender, ApplicationInitializedEventArgs e)
		{
			try
			{
				if (sender is Autodesk.Revit.ApplicationServices.Application app)
				{
					RegisterProjectTemplate(app);
				}
			}
			catch (Exception ex)
			{
				LogHelper.Log("[Template] Error in ApplicationInitialized: " + ex.Message);
			}
			try
			{
				if (McpWebSocketServer.Instance.ExternalEvent == null)
				{
					McpExternalEventHandler handler = new McpExternalEventHandler();
					McpWebSocketServer.Instance.ExternalEvent = ExternalEvent.Create(handler);
				}
				McpWebSocketServer.Instance.Start();
				LogHelper.Log($"[MCP] Auto-started server on ws://127.0.0.1:{McpWebSocketServer.Instance.RunningPort}");
			}
			catch (Exception ex2)
			{
				LogHelper.Log("[MCP] Error auto-starting McpServer: " + ex2.Message);
			}
		}

		internal bool _003COnStartup_003Eb__14_6(Exception e)
		{
			return e != null;
		}

		internal string _003COnStartup_003Eb__14_7(Exception e)
		{
			return e.Message;
		}

		internal bool _003CAddFallbackCommands_003Eb__35_0(Type t)
		{
			try
			{
				return typeof(IExternalCommand).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface;
			}
			catch
			{
				return false;
			}
		}

		internal bool _003CAddFallbackCommands_003Eb__35_2(Type t)
		{
			if (!(t != typeof(AboutCommand)))
			{
				return false;
			}
			return t != typeof(TabManagerCommand);
		}

		internal bool _003CAddFallbackCommands_003Eb__35_3(Type t)
		{
			return t != typeof(CreateGuideExcelTemplateCommand);
		}

		internal bool _003CAddFallbackCommands_003Eb__35_4(Type t)
		{
			return t != typeof(AutoCrankRebarCommand);
		}

		internal bool _003CAddFallbackCommands_003Eb__35_5(Type t)
		{
			return t != typeof(DanhSoTenMongGroupCommand);
		}

		internal bool _003CAddFallbackCommands_003Eb__35_6(Type t)
		{
			if (t.FullName == null)
			{
				return true;
			}
			return !t.FullName.StartsWith("HtStructural.Addin.Features.Setup.HtMCP.Tools");
		}

		internal bool _003CUpdateRevitIniFile_003Eb__37_0(string p)
		{
			if (p.Trim().StartsWith("HT Structural=", StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			return !p.Trim().Contains("HT_Template2024.rte");
		}

		internal static bool MGF6XvrmPckRPNbglgHM()
		{
			return hNWmt2rmZ95cNyu9pQC0 == null;
		}
	}

	public const string TabGen = "LSTool-Gen";

	public const string TabModelQS = "LSTool-3D";

	public const string TabDesign = "LSTool-Design";

	public const string TabRebar = "LSTool-Rebar";

	public const string TabName = "LSTool-Gen";

	public static readonly DockablePaneId CommandPalettePaneId;

	private static CommandPalettePane _commandPalettePane;

	public static readonly DockablePaneId AiCopilotPaneId;

	private static HtAICopilotPane _aiCopilotPane;

	private static readonly HashSet<Type> _handledCommandTypes;

	private static readonly HashSet<string> _registeredButtonNames;

	public static UIControlledApplication CachedUiCtrApp;

	public static UIApplication CachedUiApp;

	internal static object fttEZChIyR0qoNGDWXXo;

	private static string GetUniqueButtonName(string baseName)
	{
		if (_registeredButtonNames.Add(baseName))
		{
			return baseName;
		}
		int num = 2;
		string text;
		do
		{
			text = $"{baseName}_{num++}";
		}
		while (!_registeredButtonNames.Add(text));
		return text;
	}

	public Result OnStartup(UIControlledApplication application)
	{
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Expected Obj, but got Unknown
		CachedUiCtrApp = application;
		AppDomain.CurrentDomain.UnhandledException += (object sender, UnhandledExceptionEventArgs e) =>
		{
			Exception ex7 = e.ExceptionObject as Exception;
			LogCrash("AppDomain.UnhandledException", ex7);
		};
		if (System.Windows.Application.Current != null)
		{
			System.Windows.Application current = System.Windows.Application.Current;
			DispatcherUnhandledExceptionEventHandler val = _003C_003Ec._003C_003E9__14_1;
			if (val == null)
			{
				DispatcherUnhandledExceptionEventHandler val2 = (object sender, DispatcherUnhandledExceptionEventArgs e) =>
				{
					LogCrash("DispatcherUnhandledException", e.Exception);
				};
				_003C_003Ec._003C_003E9__14_1 = val2;
				val = val2;
			}
			current.DispatcherUnhandledException += val;
		}
		CsiAssemblyLoader.Initialize();
		try
		{
			LanguageManager.Initialize();
			TryCreateTab(application, "LSTool-Gen");
			TryCreateTab(application, "LSTool-3D");
			TryCreateTab(application, "LSTool-Design");
			TryCreateTab(application, "LSTool-Rebar");
			AddGeneralUtilities(application, _handledCommandTypes);
			BuildRibbonFromLayout(application, "LSTool-Gen", RibbonCommandRegistry.KEXn3EUTXGn(), _handledCommandTypes);
			BuildRibbonFromLayout(application, "LSTool-3D", RibbonCommandRegistry.v9Tn34FUV8Q(), _handledCommandTypes);
			BuildRibbonFromLayout(application, "LSTool-Design", RibbonCommandRegistry.Xsdn3oh2W2u(), _handledCommandTypes);
			BuildRibbonFromLayout(application, "LSTool-Rebar", RibbonCommandRegistry.hZSn3kMvKkd(), _handledCommandTypes);
			TabVisibilityStorage.aBCnp9KVfmL(application);
			LogHelper.Initialize(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Logs"), $"HtStructural_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			LogHelper.Log("Application Started");
			application.ControlledApplication.ApplicationInitialized += (object? sender, ApplicationInitializedEventArgs e) =>
			{
				try
				{
					if (sender is Autodesk.Revit.ApplicationServices.Application app)
					{
						RegisterProjectTemplate(app);
					}
				}
				catch (Exception ex7)
				{
					LogHelper.Log("[Template] Error in ApplicationInitialized: " + ex7.Message);
				}
				try
				{
					if (McpWebSocketServer.Instance.ExternalEvent == null)
					{
						McpExternalEventHandler handler = new McpExternalEventHandler();
						McpWebSocketServer.Instance.ExternalEvent = ExternalEvent.Create(handler);
					}
					McpWebSocketServer.Instance.Start();
					LogHelper.Log($"[MCP] Auto-started server on ws://127.0.0.1:{McpWebSocketServer.Instance.RunningPort}");
				}
				catch (Exception ex8)
				{
					LogHelper.Log("[MCP] Error auto-starting McpServer: " + ex8.Message);
				}
			};
			LicenseGuard.nWenY3fRfYw();
			LanguageManager.LanguageChanged += (Action)(() =>
			{
				UpdateRibbonLanguage(application);
			});
			try
			{
				if (_commandPalettePane == null)
				{
					_commandPalettePane = new CommandPalettePane();
					application.RegisterDockablePane(CommandPalettePaneId, "HT Command Palette", _commandPalettePane);
				}
			}
			catch (Exception ex)
			{
				SafeTrace("[ExternalApp] Error registering CommandPalettePane: " + ex.Message + "\n" + ex.StackTrace);
			}
			try
			{
				if (_aiCopilotPane == null)
				{
					_aiCopilotPane = new HtAICopilotPane();
					application.RegisterDockablePane(AiCopilotPaneId, "HT AI Copilot", _aiCopilotPane);
				}
			}
			catch (Exception ex2)
			{
				SafeTrace("[ExternalApp] Error registering AiCopilotPane: " + ex2.Message + "\n" + ex2.StackTrace);
			}
			try
			{
				AddInId appAddInId = application.ActiveAddInId;
				application.ControlledApplication.DocumentOpened += (object? sender, DocumentOpenedEventArgs e) =>
				{
					try
					{
						PileCoordinateSettings pileCoordinateSettings = PileCoordinateSettings.Load();
						if (pileCoordinateSettings != null && pileCoordinateSettings.AutoUpdate)
						{
							PileCoordinateUpdater.PUgUhs4h9He(e.Document);
						}
					}
					catch
					{
					}
					TryRegisterRebarScheduleUpdater(appAddInId, e.Document);
				};
				application.ControlledApplication.DocumentCreated += (object? sender, DocumentCreatedEventArgs e) =>
				{
					try
					{
						PileCoordinateSettings pileCoordinateSettings = PileCoordinateSettings.Load();
						if (pileCoordinateSettings != null && pileCoordinateSettings.AutoUpdate)
						{
							PileCoordinateUpdater.PUgUhs4h9He(e.Document);
						}
					}
					catch
					{
					}
					TryRegisterRebarScheduleUpdater(appAddInId, e.Document);
				};
			}
			catch
			{
			}
			try
			{
				IdentityCloneDetectorUpdater.WVqsP8cd4Up(application);
			}
			catch (Exception ex3)
			{
				SafeTrace("[ExternalApp] Error registering HTIdentityUpdater: " + ex3.Message);
			}
			try
			{
				AutoBackupService.Initialize(application);
			}
			catch (Exception ex4)
			{
				SafeTrace("[ExternalApp] Error initializing AutoBackupService: " + ex4.Message);
			}
			application.Idling += OnIdling;
			return Result.Succeeded;
		}
		catch (Exception ex5)
		{
			SafeTrace(ex5.ToString());
			string text = ex5.Message;
			if (ex5 is ReflectionTypeLoadException { LoaderExceptions: not null, LoaderExceptions: var loaderExceptions })
			{
				IEnumerable<string> values = (from e in loaderExceptions
					where e != null
					select e.Message).Distinct();
				text = text + "\nLoaderExceptions:\n" + string.Join("\n", values);
			}
			SafeTrace("[ExternalApp] Startup error: " + text);
			TaskDialog.Show("LSTool-Gen", "Startup error: " + text);
			return Result.Failed;
		}
	}

	private static void SafeTrace(string message)
	{
		try
		{
			Trace.WriteLine(message);
		}
		catch
		{
		}
	}

	private static void TryRegisterRebarScheduleUpdater(AddInId addInId, Document doc)
	{
		try
		{
			if (doc != null && !doc.IsFamilyDocument)
			{
				QuickRebarScheduleConfigStorage.N5aBnTRH31pC8RPqTJN2 n5aBnTRH31pC8RPqTJN = QuickRebarScheduleConfigStorage.xHXCNQDMvJW();
				if (n5aBnTRH31pC8RPqTJN != null && n5aBnTRH31pC8RPqTJN.IsAutoUpdate)
				{
					QuickRebarScheduleUpdater.qteCTgr8Qud(addInId, n5aBnTRH31pC8RPqTJN.LapSpliceRatio, n5aBnTRH31pC8RPqTJN.wjLRHZPljqk, n5aBnTRH31pC8RPqTJN.ArQRHP2WkLo, n5aBnTRH31pC8RPqTJN.UseSegmentSumLength);
				}
			}
		}
		catch
		{
		}
	}

	private static void LogCrash(string source, Exception ex)
	{
		try
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "HtStructural", "Logs");
			Directory.CreateDirectory(text);
			string text2 = Path.Combine(text, $"CrashLog_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("=== CRASH LOG ===");
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder2);
			handler.AppendLiteral("Time: ");
			handler.AppendFormatted(DateTime.Now, "yyyy-MM-dd HH:mm:ss.fff");
			stringBuilder3.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder4 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(8, 1, stringBuilder2);
			handler.AppendLiteral("Source: ");
			handler.AppendFormatted(source);
			stringBuilder4.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder5 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(16, 1, stringBuilder2);
			handler.AppendLiteral("Exception Type: ");
			handler.AppendFormatted(ex?.GetType().FullName);
			stringBuilder5.AppendLine(ref handler);
			stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder6 = stringBuilder2;
			handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
			handler.AppendLiteral("Message: ");
			handler.AppendFormatted(ex?.Message);
			stringBuilder6.AppendLine(ref handler);
			stringBuilder.AppendLine("Stack Trace:");
			stringBuilder.AppendLine(ex?.StackTrace);
			if (ex?.InnerException != null)
			{
				stringBuilder.AppendLine("\n--- Inner Exception ---");
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder7 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(6, 1, stringBuilder2);
				handler.AppendLiteral("Type: ");
				handler.AppendFormatted(ex.InnerException.GetType().FullName);
				stringBuilder7.AppendLine(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder8 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(9, 1, stringBuilder2);
				handler.AppendLiteral("Message: ");
				handler.AppendFormatted(ex.InnerException.Message);
				stringBuilder8.AppendLine(ref handler);
				stringBuilder.AppendLine("Stack Trace:");
				stringBuilder.AppendLine(ex.InnerException.StackTrace);
			}
			File.WriteAllText(text2, stringBuilder.ToString());
			SafeTrace("[CRASH] Log written to: " + text2);
		}
		catch
		{
		}
	}

	private void OnIdling(object sender, IdlingEventArgs e)
	{
		if (sender is UIApplication uIApplication)
		{
			CachedUiApp = uIApplication;
			CachedUiCtrApp.Idling -= OnIdling;
			ContextMenuService.Initialize(uIApplication);
			ContextMenuService.QTVsCE3cnMd();
		}
	}

	public Result OnShutdown(UIControlledApplication application)
	{
		try
		{
			AutoBackupService.VKSL96Ro6CI(application);
			McpWebSocketServer.Instance.BR6LKPK0D6m();
			LicenseGuard.K1qnY0M4eef();
			ContextMenuService.YOnsC4hWJO6();
			IdentityCloneDetectorUpdater.mxNsP5uwdAx(application);
		}
		catch (Exception ex)
		{
			SafeTrace("[ExternalApp] Error stopping services on shutdown: " + ex.Message);
		}
		return Result.Succeeded;
	}

	private static void UpdateRibbonLanguage(UIControlledApplication uiApp)
	{
		try
		{
			List<RibbonCommandRegistry.t33WEHTtKVNZ7himCKQE> list = new List<RibbonCommandRegistry.t33WEHTtKVNZ7himCKQE>();
			list.AddRange(RibbonCommandRegistry.KEXn3EUTXGn());
			list.AddRange(RibbonCommandRegistry.v9Tn34FUV8Q());
			list.AddRange(RibbonCommandRegistry.Xsdn3oh2W2u());
			list.AddRange(RibbonCommandRegistry.hZSn3kMvKkd());
			Dictionary<string, (string, string)> textLookup = new Dictionary<string, (string, string)>(StringComparer.OrdinalIgnoreCase);
			Dictionary<string, string> pulldownLookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			foreach (RibbonCommandRegistry.t33WEHTtKVNZ7himCKQE item in list)
			{
				CollectButtonTexts(item.Items, textLookup, pulldownLookup);
			}
			string[] array = new string[4] { "LSTool-Gen", "LSTool-3D", "LSTool-Design", "LSTool-Rebar" };
			foreach (string tabName in array)
			{
				try
				{
					foreach (RibbonPanel ribbonPanel in uiApp.GetRibbonPanels(tabName))
					{
						UpdatePanelItems(ribbonPanel.GetItems(), textLookup, pulldownLookup);
					}
				}
				catch
				{
				}
			}
			SafeTrace("[ExternalApp] Ribbon language updated to: " + LanguageManager.CurrentLanguage);
		}
		catch (Exception ex)
		{
			SafeTrace("[ExternalApp] Error updating ribbon language: " + ex.Message);
		}
	}

	private static void CollectButtonTexts(IReadOnlyList<RibbonCommandRegistry.JracvWTtfhx8snxZ0xbx> items, Dictionary<string, (string text, string tooltip)> textLookup, Dictionary<string, string> pulldownLookup)
	{
		foreach (RibbonCommandRegistry.JracvWTtfhx8snxZ0xbx item2 in items)
		{
			if (item2 is RibbonCommandRegistry.btJFdCTtIdl5XmTgYDlJ btJFdCTtIdl5XmTgYDlJ)
			{
				RibbonCommandAttribute ribbonCommandAttribute2 = btJFdCTtIdl5XmTgYDlJ.CommandType.GetCustomAttributes(typeof(RibbonCommandAttribute), inherit: false).Cast<RibbonCommandAttribute>().FirstOrDefault();
				string key;
				if (string.IsNullOrWhiteSpace(btJFdCTtIdl5XmTgYDlJ.OverrideName))
				{
					key = (string.IsNullOrWhiteSpace(ribbonCommandAttribute2?.Name) ? btJFdCTtIdl5XmTgYDlJ.IconBaseName : ribbonCommandAttribute2.Name);
				}
				else
				{
					key = btJFdCTtIdl5XmTgYDlJ.OverrideName;
				}
				string text;
				if (string.IsNullOrWhiteSpace(btJFdCTtIdl5XmTgYDlJ.OverrideText))
				{
					text = (string.IsNullOrWhiteSpace(ribbonCommandAttribute2?.Text) ? btJFdCTtIdl5XmTgYDlJ.IconBaseName : ribbonCommandAttribute2.Text);
				}
				else
				{
					text = btJFdCTtIdl5XmTgYDlJ.OverrideText;
				}
				string item;
				if (string.IsNullOrWhiteSpace(btJFdCTtIdl5XmTgYDlJ.OverrideTooltip))
				{
					item = (string.IsNullOrWhiteSpace(ribbonCommandAttribute2?.Tooltip) ? text : ribbonCommandAttribute2.Tooltip);
				}
				else
				{
					item = btJFdCTtIdl5XmTgYDlJ.OverrideTooltip;
				}
				textLookup[key] = (text, item);
			}
			else if (item2 is RibbonCommandRegistry.pw1JXETt1QC5wvrCaPOW pw1JXETt1QC5wvrCaPOW)
			{
				pulldownLookup[pw1JXETt1QC5wvrCaPOW.Name] = pw1JXETt1QC5wvrCaPOW.Text;
				CollectButtonTexts(pw1JXETt1QC5wvrCaPOW.Buttons.Cast<RibbonCommandRegistry.JracvWTtfhx8snxZ0xbx>().ToArray(), textLookup, pulldownLookup);
			}
			else if (item2 is RibbonCommandRegistry.kdw8KmTtgnkcO5rTW8HG kdw8KmTtgnkcO5rTW8HG)
			{
				CollectButtonTexts(kdw8KmTtgnkcO5rTW8HG.Items, textLookup, pulldownLookup);
			}
		}
	}

	private static void UpdatePanelItems(IList<RibbonItem> items, Dictionary<string, (string text, string tooltip)> textLookup, Dictionary<string, string> pulldownLookup)
	{
		foreach (RibbonItem item in items)
		{
			if (!(item is PulldownButton pulldownButton))
			{
				if (item is PushButton pushButton && textLookup.TryGetValue(pushButton.Name, out (string, string) value))
				{
					(pushButton.ItemText, pushButton.ToolTip) = value;
				}
			}
			else
			{
				if (pulldownLookup.TryGetValue(pulldownButton.Name, out var value2))
				{
					pulldownButton.ItemText = value2;
				}
				UpdatePanelItems(pulldownButton.GetItems().Cast<RibbonItem>().ToList(), textLookup, pulldownLookup);
			}
		}
	}

	private static void TryCreateTab(UIControlledApplication uiApp, string name)
	{
		try
		{
			uiApp.CreateRibbonTab(name);
		}
		catch (Autodesk.Revit.Exceptions.ArgumentException)
		{
		}
	}

	private static RibbonPanel GetOrCreatePanel(UIControlledApplication uiApp, string tab, string panelName)
	{
		return uiApp.GetRibbonPanels(tab).FirstOrDefault((RibbonPanel p) => p.Name.Equals(panelName, StringComparison.OrdinalIgnoreCase)) ?? uiApp.CreateRibbonPanel(tab, panelName);
	}

	private static void BuildRibbonFromLayout(UIControlledApplication application, string tabName, IReadOnlyList<RibbonCommandRegistry.t33WEHTtKVNZ7himCKQE> panels, HashSet<Type> handled)
	{
		foreach (RibbonCommandRegistry.t33WEHTtKVNZ7himCKQE panel in panels)
		{
			RibbonPanel orCreatePanel = GetOrCreatePanel(application, tabName, panel.Name);
			foreach (RibbonCommandRegistry.JracvWTtfhx8snxZ0xbx item in panel.Items)
			{
				AddRibbonItem(orCreatePanel, item, handled);
			}
		}
	}

	private static void AddRibbonItem(RibbonPanel panel, object itemDef, HashSet<Type> handled)
	{
		if (itemDef is RibbonCommandRegistry.btJFdCTtIdl5XmTgYDlJ pushButton)
		{
			AddPushButton(panel, pushButton, handled);
		}
		else if (itemDef is RibbonCommandRegistry.pw1JXETt1QC5wvrCaPOW pulldown)
		{
			AddPulldown(panel, pulldown, handled);
		}
		else if (itemDef is RibbonCommandRegistry.kdw8KmTtgnkcO5rTW8HG stack)
		{
			AddStack(panel, stack, handled);
		}
	}

	private static void AddStack(RibbonPanel panel, RibbonCommandRegistry.kdw8KmTtgnkcO5rTW8HG stack, HashSet<Type> handled)
	{
		if (stack.Items.Count == 0)
		{
			return;
		}
		List<RibbonItemData> list = new List<RibbonItemData>(stack.Items.Count);
		List<RibbonCommandRegistry.JracvWTtfhx8snxZ0xbx> list2 = new List<RibbonCommandRegistry.JracvWTtfhx8snxZ0xbx>(stack.Items.Count);
		foreach (RibbonCommandRegistry.JracvWTtfhx8snxZ0xbx item in stack.Items)
		{
			if (item is RibbonCommandRegistry.btJFdCTtIdl5XmTgYDlJ btJFdCTtIdl5XmTgYDlJ)
			{
				list.Add(CreatePushButtonData(btJFdCTtIdl5XmTgYDlJ));
				list2.Add(btJFdCTtIdl5XmTgYDlJ);
			}
			else if (item is RibbonCommandRegistry.pw1JXETt1QC5wvrCaPOW pw1JXETt1QC5wvrCaPOW)
			{
				list.Add(CreatePulldownData(pw1JXETt1QC5wvrCaPOW));
				list2.Add(pw1JXETt1QC5wvrCaPOW);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		int count = list.Count;
		IList<RibbonItem> list3;
		if (count == 1)
		{
			list3 = new RibbonItem[1] { panel.AddItem(list[0]) };
		}
		else
		{
			list3 = ((count != 2) ? panel.AddStackedItems(list[0], list[1], list[2]) : panel.AddStackedItems(list[0], list[1]));
		}
		IList<RibbonItem> list4 = list3;
		for (int i = 0; i < list4.Count; i++)
		{
			RibbonCommandRegistry.JracvWTtfhx8snxZ0xbx jracvWTtfhx8snxZ0xbx = list2[i];
			RibbonItem ribbonItem = list4[i];
			if (!(jracvWTtfhx8snxZ0xbx is RibbonCommandRegistry.btJFdCTtIdl5XmTgYDlJ btJFdCTtIdl5XmTgYDlJ2) || !(ribbonItem is PushButton))
			{
				if (jracvWTtfhx8snxZ0xbx is RibbonCommandRegistry.pw1JXETt1QC5wvrCaPOW definition && ribbonItem is PulldownButton pulldown)
				{
					PopulatePulldown(pulldown, definition, handled);
				}
			}
			else
			{
				handled.Add(btJFdCTtIdl5XmTgYDlJ2.CommandType);
			}
		}
	}

	private static void AddPulldown(RibbonPanel panel, RibbonCommandRegistry.pw1JXETt1QC5wvrCaPOW pulldown, HashSet<Type> handled)
	{
		PulldownButtonData itemData = CreatePulldownData(pulldown);
		if (panel.AddItem(itemData) is PulldownButton pulldown2)
		{
			PopulatePulldown(pulldown2, pulldown, handled);
		}
	}

	private static void AddPushButton(RibbonPanel panel, RibbonCommandRegistry.btJFdCTtIdl5XmTgYDlJ pushButton, HashSet<Type> handled)
	{
		PushButtonData itemData = CreatePushButtonData(pushButton);
		if (panel.AddItem(itemData) is PushButton)
		{
			handled.Add(pushButton.CommandType);
		}
	}

	private static PushButtonData CreatePushButtonData(RibbonCommandRegistry.btJFdCTtIdl5XmTgYDlJ definition)
	{
		Type commandType = definition.CommandType;
		RibbonCommandAttribute ribbonCommandAttribute2 = commandType.GetCustomAttributes(typeof(RibbonCommandAttribute), inherit: false).Cast<RibbonCommandAttribute>().FirstOrDefault();
		string baseName;
		if (string.IsNullOrWhiteSpace(definition.OverrideName))
		{
			baseName = (string.IsNullOrWhiteSpace(ribbonCommandAttribute2?.Name) ? definition.IconBaseName : ribbonCommandAttribute2.Name);
		}
		else
		{
			baseName = definition.OverrideName;
		}
		string uniqueButtonName = GetUniqueButtonName(baseName);
		string text;
		if (string.IsNullOrWhiteSpace(definition.OverrideText))
		{
			text = ((!string.IsNullOrWhiteSpace(ribbonCommandAttribute2?.Text)) ? ribbonCommandAttribute2.Text : definition.IconBaseName);
		}
		else
		{
			text = definition.OverrideText;
		}
		string toolTip;
		if (string.IsNullOrWhiteSpace(definition.OverrideTooltip))
		{
			toolTip = (string.IsNullOrWhiteSpace(ribbonCommandAttribute2?.Tooltip) ? text : ribbonCommandAttribute2.Tooltip);
		}
		else
		{
			toolTip = definition.OverrideTooltip;
		}
		PushButtonData pushButtonData = new PushButtonData(uniqueButtonName, text, commandType.Assembly.Location, commandType.FullName)
		{
			ToolTip = toolTip
		};
		string directoryName = Path.GetDirectoryName(commandType.Assembly.Location);
		string text2 = ((!string.IsNullOrWhiteSpace(directoryName)) ? Path.Combine(directoryName, "Resources", "Images", "Icons") : string.Empty);
		SafeTrace($"[ICON DEBUG] Command: {definition.IconBaseName}, AsmDir: {directoryName}, IconsDir: {text2}");
		string iconBaseName = definition.IconBaseName;
		if (!string.IsNullOrWhiteSpace(text2) && Directory.Exists(text2))
		{
			string text3 = Path.Combine(text2, iconBaseName + "_32.png");
			bool flag;
			if (!(flag = File.Exists(text3)))
			{
				text3 = Path.Combine(text2, iconBaseName + ".png");
				flag = File.Exists(text3);
			}
			if (!flag)
			{
				text3 = Path.Combine(text2, iconBaseName + ".svg");
				flag = File.Exists(text3);
			}
			SafeTrace($"[ICON DEBUG] {iconBaseName}: LargePath={text3}, Found={flag}");
			if (!flag)
			{
				pushButtonData.LargeImage = RibbonIconLoader.r7JnFd20K1W();
			}
			else
			{
				pushButtonData.LargeImage = RibbonIconLoader.FjLnFYi5UNh(text3);
			}
			string text4 = Path.Combine(text2, iconBaseName + "_16.png");
			bool flag2;
			if (!(flag2 = File.Exists(text4)))
			{
				text4 = Path.Combine(text2, iconBaseName + ".png");
				flag2 = File.Exists(text4);
			}
			if (!flag2)
			{
				text4 = Path.Combine(text2, iconBaseName + ".svg");
				flag2 = File.Exists(text4);
			}
			if (!flag2)
			{
				pushButtonData.Image = RibbonIconLoader.deQnFp2Vp8Q();
			}
			else
			{
				pushButtonData.Image = RibbonIconLoader.FjLnFYi5UNh(text4);
			}
		}
		else
		{
			SafeTrace("[ICON DEBUG] IconsDir không tồn tại hoặc rỗng: " + text2);
			pushButtonData.LargeImage = RibbonIconLoader.r7JnFd20K1W();
			pushButtonData.Image = RibbonIconLoader.deQnFp2Vp8Q();
		}
		if (commandType == typeof(UserGuideCommand))
		{
			string text5 = (string.IsNullOrWhiteSpace(directoryName) ? string.Empty : Path.Combine(directoryName, "Resources", "Images", "course_icon_32.png"));
			if (File.Exists(text5))
			{
				pushButtonData.LargeImage = RibbonIconLoader.FjLnFYi5UNh(text5);
			}
			string text6 = ((!string.IsNullOrWhiteSpace(directoryName)) ? Path.Combine(directoryName, "Resources", "Images", "course_icon_16.png") : string.Empty);
			if (File.Exists(text6))
			{
				pushButtonData.Image = RibbonIconLoader.FjLnFYi5UNh(text6);
			}
		}
		if (commandType == typeof(QuanlyGhiChuCommand))
		{
			pushButtonData.LargeImage = RibbonIconLoader.GrinFtBrwTb(bool_0: false);
			pushButtonData.Image = RibbonIconLoader.GrinFtBrwTb(bool_0: true);
		}
		if (commandType != typeof(LicenseManagerCommand) && commandType != typeof(TabManagerCommand) && commandType != typeof(AboutCommand))
		{
			pushButtonData.AvailabilityClassName = typeof(LicenseCommandAvailability).FullName;
		}
		return pushButtonData;
	}

	private static PulldownButtonData CreatePulldownData(RibbonCommandRegistry.pw1JXETt1QC5wvrCaPOW pulldown)
	{
		PulldownButtonData pulldownButtonData = new PulldownButtonData(pulldown.Name, pulldown.Text)
		{
			Image = RibbonIconLoader.deQnFp2Vp8Q(),
			LargeImage = RibbonIconLoader.r7JnFd20K1W()
		};
		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		string text = ((!string.IsNullOrWhiteSpace(directoryName)) ? Path.Combine(directoryName, "Resources", "Images", "Icons") : string.Empty);
		string text2 = pulldown.Name;
		switch (text2)
		{
		case "ExportEtabsTools":
			text2 = "ExportEtabsCommand";
			break;
		case "McdBeamGroup":
			text2 = "BeamPresentation2D";
			break;
		default:
			if (pulldown.Buttons != null && pulldown.Buttons.Count > 0)
			{
				string text3 = pulldown.Buttons[0].IconBaseName;
				if (text3 == "BeamPresentation2DCommand")
				{
					text3 = "BeamPresentation2D";
				}
				if (!string.IsNullOrWhiteSpace(text) && (File.Exists(Path.Combine(text, text3 + "_32.png")) || File.Exists(Path.Combine(text, text3 + ".png"))))
				{
					text2 = text3;
				}
			}
			break;
		case "AnalyticalModelTools":
			text2 = "AnalyticalModelCommand";
			break;
		}
		if (!string.IsNullOrWhiteSpace(text) && Directory.Exists(text))
		{
			string text4 = Path.Combine(text, text2 + "_32.png");
			if (!File.Exists(text4))
			{
				text4 = Path.Combine(text, text2 + ".png");
			}
			if (File.Exists(text4))
			{
				pulldownButtonData.LargeImage = RibbonIconLoader.FjLnFYi5UNh(text4);
			}
			string text5 = Path.Combine(text, text2 + "_16.png");
			if (!File.Exists(text5))
			{
				text5 = Path.Combine(text, text2 + ".png");
			}
			if (File.Exists(text5))
			{
				pulldownButtonData.Image = RibbonIconLoader.FjLnFYi5UNh(text5);
			}
		}
		if (pulldown.Name == "RevitCourseTools")
		{
			string text6 = ((!string.IsNullOrWhiteSpace(directoryName)) ? Path.Combine(directoryName, "Resources", "Images", "course_icon_32.png") : string.Empty);
			if (File.Exists(text6))
			{
				pulldownButtonData.LargeImage = RibbonIconLoader.FjLnFYi5UNh(text6);
			}
			string text7 = ((!string.IsNullOrWhiteSpace(directoryName)) ? Path.Combine(directoryName, "Resources", "Images", "course_icon_16.png") : string.Empty);
			if (File.Exists(text7))
			{
				pulldownButtonData.Image = RibbonIconLoader.FjLnFYi5UNh(text7);
			}
		}
		return pulldownButtonData;
	}

	private static void PopulatePulldown(PulldownButton pulldown, RibbonCommandRegistry.pw1JXETt1QC5wvrCaPOW definition, HashSet<Type> handled)
	{
		foreach (RibbonCommandRegistry.btJFdCTtIdl5XmTgYDlJ button in definition.Buttons)
		{
			PushButtonData buttonData = CreatePushButtonData(button);
			if (pulldown.AddPushButton(buttonData) != null)
			{
				handled.Add(button.CommandType);
			}
		}
	}

	private static void AddGeneralUtilities(UIControlledApplication application, HashSet<Type> handled)
	{
		RibbonPanel orCreatePanel = GetOrCreatePanel(application, "LSTool-Gen", "General");
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string directoryName = Path.GetDirectoryName(executingAssembly.Location);
		SplitButtonData itemData = new SplitButtonData("GeneralTools", "Tài khoản");
		if (orCreatePanel.AddItem(itemData) is SplitButton splitButton)
		{
			PushButtonData pushButtonData = new PushButtonData("LicenseManager", "Tài khoản", executingAssembly.Location, typeof(LicenseManagerCommand).FullName)
			{
				ToolTip = "Đăng nhập hoặc quản lý tài khoản và kích hoạt license."
			};
			string iconsDir = ((!string.IsNullOrWhiteSpace(directoryName)) ? Path.Combine(directoryName, "Resources", "Images", "Icons") : string.Empty);
			LoadConventionIcon(pushButtonData, iconsDir, "LicenseManagerCommand");
			PushButton pushButton = splitButton.AddPushButton(pushButtonData);
			if (pushButton != null)
			{
				handled.Add(typeof(LicenseManagerCommand));
				splitButton.CurrentButton = pushButton;
			}
			PushButtonData pushButtonData2 = new PushButtonData("HT_TabManager", "Quản lý Tab", executingAssembly.Location, typeof(TabManagerCommand).FullName)
			{
				ToolTip = "Quản lý bật/tắt Tab Ribbon"
			};
			LoadConventionIcon(pushButtonData2, iconsDir, "TabManagerCommand");
			if (splitButton.AddPushButton(pushButtonData2) != null)
			{
				handled.Add(typeof(TabManagerCommand));
			}
			PushButtonData pushButtonData3 = new PushButtonData("ToggleCommandPalette", "Tìm kiếm", executingAssembly.Location, typeof(CommandPaletteCommand).FullName)
			{
				ToolTip = "Mở bảng lệnh (Command Palette)"
			};
			LoadConventionIcon(pushButtonData3, iconsDir, "ToggleCommandPaletteCommand");
			if (splitButton.AddPushButton(pushButtonData3) != null)
			{
				handled.Add(typeof(CommandPaletteCommand));
			}
			PushButtonData pushButtonData4 = new PushButtonData("AboutHTStructural", "Giới thiệu", executingAssembly.Location, typeof(AboutCommand).FullName)
			{
				ToolTip = "Thông tin add-in HT Structural"
			};
			LoadConventionIcon(pushButtonData4, iconsDir, "AboutCommand");
			if (splitButton.AddPushButton(pushButtonData4) != null)
			{
				handled.Add(typeof(AboutCommand));
			}
			PushButtonData pushButtonData5 = new PushButtonData("HT_FamilyBrowser", RibbonStrings.Ribbon_Btn_Thvin, executingAssembly.Location, typeof(FamilyBrowserCommand).FullName)
			{
				ToolTip = RibbonStrings.Ribbon_Tip_Qunlvloadfamilytth
			};
			LoadConventionIcon(pushButtonData5, iconsDir, "FamilyBrowserCommand");
			if (splitButton.AddPushButton(pushButtonData5) != null)
			{
				handled.Add(typeof(FamilyBrowserCommand));
			}
			PushButtonData pushButtonData6 = new PushButtonData("HT_GenerateThumbnails", RibbonStrings.Ribbon_Btn_ToThumbnail, executingAssembly.Location, typeof(GenerateFamilyThumbnailsCommand).FullName)
			{
				ToolTip = RibbonStrings.Ribbon_Tip_Tngtonhthumbnailcho
			};
			LoadConventionIcon(pushButtonData6, iconsDir, "GenerateThumbnailsCommand");
			if (splitButton.AddPushButton(pushButtonData6) != null)
			{
				handled.Add(typeof(GenerateFamilyThumbnailsCommand));
			}
			PushButtonData pushButtonData7 = new PushButtonData("HT_FamilyManager", RibbonStrings.Ribbon_Btn_QunlFamily, executingAssembly.Location, typeof(FamilyManagerCommand).FullName)
			{
				ToolTip = RibbonStrings.Ribbon_Tip_QunlFamily
			};
			LoadConventionIcon(pushButtonData7, iconsDir, "FamilyManagerCommand");
			if (splitButton.AddPushButton(pushButtonData7) != null)
			{
				handled.Add(typeof(FamilyManagerCommand));
			}
			PushButtonData pushButtonData8 = new PushButtonData("HT_Rc2DLibrary", "Thư viện RC 2D", executingAssembly.Location, typeof(RC2DLibraryCommand).FullName)
			{
				ToolTip = "Kiểm tra gói RC 2D và sinh Family mặt cắt dầm có tham số.",
				AvailabilityClassName = typeof(LicenseCommandAvailability).FullName
			};
			LoadConventionIcon(pushButtonData8, iconsDir, "Rc2DLibraryCommand");
			if (splitButton.AddPushButton(pushButtonData8) != null)
			{
				handled.Add(typeof(RC2DLibraryCommand));
			}
			PushButtonData pushButtonData9 = new PushButtonData("SyncTutorialDatabase", "Đồng Bộ Tool", executingAssembly.Location, typeof(SyncTutorialDatabaseCommand).FullName)
			{
				ToolTip = "Đồng bộ danh sách lệnh lên Google Sheets Hướng Dẫn Công Cụ"
			};
			LoadConventionIcon(pushButtonData9, iconsDir, "SyncTutorialDatabaseCommand");
			if (splitButton.AddPushButton(pushButtonData9) != null)
			{
				handled.Add(typeof(SyncTutorialDatabaseCommand));
			}
			PushButtonData pushButtonData10 = new PushButtonData("HT_UpdaterManager", "Quản lý Updater", executingAssembly.Location, typeof(UpdaterManagerCommand).FullName)
			{
				ToolTip = "Kiểm tra, chuyển đổi sang Tùy chọn (Optional) hoặc gỡ bỏ Updater để tránh cảnh báo khi Synchronize with Central."
			};
			LoadConventionIcon(pushButtonData10, iconsDir, "UpdaterManagerCommand");
			if (splitButton.AddPushButton(pushButtonData10) != null)
			{
				handled.Add(typeof(UpdaterManagerCommand));
			}
			splitButton.IsSynchronizedWithCurrentItem = false;
		}
		PushButtonData pushButtonData11 = new PushButtonData("HT_RevitCourse", "Hướng Dẫn SD", executingAssembly.Location, typeof(UserGuideCommand).FullName)
		{
			ToolTip = "Hướng dẫn sử dụng công cụ"
		};
		string iconsDir2 = ((!string.IsNullOrWhiteSpace(directoryName)) ? Path.Combine(directoryName, "Resources", "Images", "Icons") : string.Empty);
		LoadConventionIcon(pushButtonData11, iconsDir2, "RevitCourseCommand");
		if (orCreatePanel.AddItem(pushButtonData11) is PushButton)
		{
			handled.Add(typeof(UserGuideCommand));
		}
		PushButtonData pushButtonData12 = new PushButtonData("HT_FolderManager", "Quản Lý\nThư Mục", executingAssembly.Location, typeof(FolderManagerCommand).FullName)
		{
			ToolTip = "Tạo cấu trúc thư mục dự án chuẩn và quản lý tệp tin chuyên nghiệp"
		};
		LoadConventionIcon(pushButtonData12, iconsDir2, "FolderManagerCommand");
		if (orCreatePanel.AddItem(pushButtonData12) is PushButton)
		{
			handled.Add(typeof(FolderManagerCommand));
		}
		PushButtonData pushButtonData13 = new PushButtonData("HT_AutoBackup", "Tự Động\nSao Lưu", executingAssembly.Location, typeof(AutoBackupManagerCommand).FullName)
		{
			ToolTip = "Cấu hình tự động sao lưu, cảnh báo nhắc lưu và quản lý lịch sử bản sao lưu mô hình Revit"
		};
		LoadConventionIcon(pushButtonData13, iconsDir2, "AutoBackupCommand");
		if (orCreatePanel.AddItem(pushButtonData13) is PushButton)
		{
			handled.Add(typeof(AutoBackupManagerCommand));
		}
		PushButtonData pushButtonData14 = new PushButtonData("HT_McpServer", "MCP Server", executingAssembly.Location, typeof(McpServerCommand).FullName)
		{
			ToolTip = "Khởi chạy máy chủ giao tiếp Model Context Protocol cho AI"
		};
		LoadConventionIcon(pushButtonData14, iconsDir2, "RevitMcpCommand");
		if (orCreatePanel.AddItem(pushButtonData14) is PushButton)
		{
			handled.Add(typeof(McpServerCommand));
		}
	}

	private static void LoadConventionIcon(ButtonData data, string iconsDir, string iconBaseName)
	{
		if (string.IsNullOrWhiteSpace(iconsDir) || !Directory.Exists(iconsDir))
		{
			data.LargeImage = RibbonIconLoader.r7JnFd20K1W();
			data.Image = RibbonIconLoader.deQnFp2Vp8Q();
			return;
		}
		string text = Path.Combine(iconsDir, iconBaseName + "_32.png");
		if (!File.Exists(text))
		{
			text = Path.Combine(iconsDir, iconBaseName + ".png");
		}
		data.LargeImage = (File.Exists(text) ? RibbonIconLoader.FjLnFYi5UNh(text) : RibbonIconLoader.r7JnFd20K1W());
		string text2 = Path.Combine(iconsDir, iconBaseName + "_16.png");
		if (!File.Exists(text2))
		{
			text2 = Path.Combine(iconsDir, iconBaseName + ".png");
		}
		data.Image = ((!File.Exists(text2)) ? RibbonIconLoader.deQnFp2Vp8Q() : RibbonIconLoader.FjLnFYi5UNh(text2));
	}

	private static void AddFallbackCommands(UIControlledApplication application, HashSet<Type> handled)
	{
		try
		{
			List<Type> list = (from t in Assembly.GetExecutingAssembly().kRmnprdjHeS().Where((Type t) =>
				{
					try
					{
						return typeof(IExternalCommand).IsAssignableFrom(t) && !t.IsAbstract && !t.IsInterface;
					}
					catch
					{
						return false;
					}
				})
				where !handled.Contains(t)
				where t != typeof(AboutCommand) && t != typeof(TabManagerCommand)
				where t != typeof(CreateGuideExcelTemplateCommand)
				where t != typeof(AutoCrankRebarCommand)
				where t != typeof(DanhSoTenMongGroupCommand)
				where t.FullName == null || !t.FullName.StartsWith("HtStructural.Addin.Features.Setup.HtMCP.Tools")
				select t).ToList();
			if (list.Count == 0)
			{
				return;
			}
			RibbonPanel orCreatePanel = GetOrCreatePanel(application, "LSTool-Gen", "General");
			foreach (Type item in list)
			{
				try
				{
					PushButtonData itemData = CreatePushButtonData(new RibbonCommandRegistry.btJFdCTtIdl5XmTgYDlJ(item, null, null, null, "cmd"));
					if (orCreatePanel.AddItem(itemData) is PushButton)
					{
						handled.Add(item);
					}
				}
				catch (Exception ex)
				{
					SafeTrace("[ExternalApp] Failed to add fallback command " + item.Name + ": " + ex.Message);
				}
			}
		}
		catch (Exception ex2)
		{
			SafeTrace("[ExternalApp] Error in AddFallbackCommands: " + ex2.Message);
		}
	}

	private static void RegisterProjectTemplate(object app)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
			if (string.IsNullOrEmpty(directoryName))
			{
				return;
			}
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HtStructural", "Template", "HT_Template2024.rte");
			if (!File.Exists(text))
			{
				text = Path.Combine(directoryName, "Resources", "Template", "HT_Template2024.rte");
			}
			if (!File.Exists(text))
			{
				text = Path.Combine(directoryName, "Template", "HT_Template2024.rte");
			}
			if (!File.Exists(text))
			{
				string path = Path.Combine(directoryName, "Resources", "Template");
				if (Directory.Exists(path))
				{
					string text2 = Directory.GetFiles(path, "*.rte").FirstOrDefault();
					if (!string.IsNullOrEmpty(text2))
					{
						text = text2;
					}
				}
			}
			if (File.Exists(text))
			{
				UpdateRevitIniFile(text);
				LogHelper.Log("[Template] Successfully registered Project Template: '" + text + "'");
			}
			else
			{
				LogHelper.Log("[Template] Template file not found in assembly directory: " + directoryName);
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("[Template] Failed to register project template: " + ex.Message);
		}
	}

	private static void UpdateRevitIniFile(string templatePath)
	{
		try
		{
			string item = "HT Structural=" + templatePath;
			List<string> list = new List<string>();
			string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Autodesk", "Revit");
			if (Directory.Exists(path))
			{
				string[] directories = Directory.GetDirectories(path, "Autodesk Revit *");
				for (int i = 0; i < directories.Length; i++)
				{
					string text = Path.Combine(directories[i], "Revit.ini");
					if (File.Exists(text))
					{
						list.Add(text);
					}
				}
			}
			string path2 = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Autodesk");
			if (Directory.Exists(path2))
			{
				string[] directories = Directory.GetDirectories(path2, "RVT *");
				for (int i = 0; i < directories.Length; i++)
				{
					string text2 = Path.Combine(directories[i], "UserDataCache", "Revit.ini");
					if (File.Exists(text2))
					{
						list.Add(text2);
					}
				}
			}
			foreach (string item2 in list)
			{
				try
				{
					List<string> list2 = File.ReadAllLines(item2, Encoding.UTF8).ToList();
					bool flag = false;
					for (int j = 0; j < list2.Count; j++)
					{
						string text3 = list2[j].Trim();
						if (text3.StartsWith("DefaultTemplate=", StringComparison.OrdinalIgnoreCase))
						{
							List<string> list3 = (from p in text3.Substring("DefaultTemplate=".Length).Split(',')
								where !p.Trim().StartsWith("HT Structural=", StringComparison.OrdinalIgnoreCase) && !p.Trim().Contains("HT_Template2024.rte")
								select p).ToList();
							list3.Insert(0, item);
							string text4 = "DefaultTemplate=" + string.Join(",", list3);
							if (!string.Equals(text3, text4, StringComparison.Ordinal))
							{
								list2[j] = text4;
								flag = true;
							}
						}
					}
					if (flag)
					{
						File.WriteAllLines(item2, list2, Encoding.UTF8);
						LogHelper.Log("[Template] Updated Revit.ini: " + item2);
					}
				}
				catch
				{
				}
			}
		}
		catch (Exception ex)
		{
			LogHelper.Log("[Template] Error updating Revit.ini: " + ex.Message);
		}
	}

	static ExternalApp()
	{
		CommandPalettePaneId = new DockablePaneId(new Guid("B8A5E1C3-7F2A-4B6E-9C1D-8D5E3A2F6B7C"));
		AiCopilotPaneId = new DockablePaneId(new Guid("D7F1E2A4-3B5C-4F8A-9D2E-1A2B3C4D5E6F"));
		_handledCommandTypes = new HashSet<Type>();
		_registeredButtonNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
	}

	internal static bool mZoTV3hISTZovVx0MKpF()
	{
		return fttEZChIyR0qoNGDWXXo == null;
	}
}

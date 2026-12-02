#define TRACE
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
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
using System.Windows.Media;
using System.Windows.Shapes;
using Autodesk.Revit.DB;
using Autodesk.Revit.Exceptions;
using Autodesk.Revit.UI;
using HtStructural.Addin.Localization;
using HtStructural.Addin.UI.Core;
using HtStructural.Addin.Features.Modeling.SteelConnection;
using HtStructural.Addin.Features.Modeling.AnalyticalModel;

using Point = System.Windows.Point;

namespace HtStructural.Addin.Features.Modeling.GridLevel;

public partial class CreateGridAndLevelWindow : BaseWindow, IComponentConnector
{
	private readonly UIDocument ARGfmAHcMR;

	private readonly Document bJBfjPegID;

	private readonly ObservableCollection<GridSpacingRowItem> Bp5fND4slK;

	private readonly ObservableCollection<GridSpacingRowItem> cFafc7mGUk;

	private readonly ObservableCollection<LevelRowItem> hfMfTQ8pps;

	private readonly GridNamingScheme H8Wf3E5iTU;

	private readonly GridNamingScheme IuvfZD04Kb;

	private readonly GridNamingScheme aSTfPN5wbT;

	private readonly string dKefRycm9M;

	private bool XAAfJ6prFl;

	private Point LRxfDpqY93;

	private double VeUfbePJYb = 1.0;

	private double uOlfvQy7Sb = 1.0;

	private XYZ wr9fBPdTJZ;

	private bool kMcfGGjSDl;

	private static object vIIlPPh1SHXPXmdLd7Lv;

	private void Log(string message)
	{
		try
		{
			string text = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}";
			Trace.WriteLine(text);
			if (!string.IsNullOrEmpty(dKefRycm9M))
			{
				File.AppendAllText(dKefRycm9M, text + Environment.NewLine, Encoding.UTF8);
			}
		}
		catch
		{
		}
	}

	public CreateGridAndLevelWindow(UIDocument uidocument_1)
	{
		try
		{
			string text = "E:\\00_HT Structural";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			dKefRycm9M = System.IO.Path.Combine(text, $"CreateGridAndLevelWindow_{DateTime.Now:yyyyMMdd_HHmmss}.log");
			Log("=== CreateGridAndLevelWindow Constructor Started ===");
		}
		catch
		{
			dKefRycm9M = null;
		}
		try
		{
			Log("Checking UIDocument...");
			ARGfmAHcMR = uidocument_1 ?? throw new System.ArgumentNullException("uiDoc");
			Log("UIDocument OK");
			Log("Checking Document...");
			bJBfjPegID = uidocument_1.Document ?? throw new System.ArgumentNullException("Document");
			Log("Document OK");
			Log("Initializing collections...");
			Bp5fND4slK = new ObservableCollection<GridSpacingRowItem>();
			cFafc7mGUk = new ObservableCollection<GridSpacingRowItem>();
			hfMfTQ8pps = new ObservableCollection<LevelRowItem>();
			Log("Collections initialized");
			Log("Initializing naming rules...");
			H8Wf3E5iTU = new GridNamingScheme
			{
				Prefix = "",
				Suffix = "",
				StartNumber = 1,
				UseLetters = true
			};
			IuvfZD04Kb = new GridNamingScheme
			{
				Prefix = "",
				Suffix = "",
				StartNumber = 1,
				UseLetters = false
			};
			aSTfPN5wbT = new GridNamingScheme
			{
				Prefix = "Level ",
				Suffix = "",
				StartNumber = 1,
				UseLetters = false
			};
			Log("Naming rules initialized");
			Log("Calling InitializeComponent()...");
			InitializeComponent();
			Log("InitializeComponent() completed");
			Log("Calling InitializeData()...");
			KgP2DcgLMf();
			Log("InitializeData() completed");
			Log("Calling SetupEventHandlers()...");
			LyW2bwsGHR();
			Log("SetupEventHandlers() completed");
			Loaded += (object sender, RoutedEventArgs e) =>
			{
				try
				{
					Log("Window Loaded event - Updating previews");
					zVN2ENBf1F();
					e0N2oMoQ9Z();
					Log("Previews updated successfully");
				}
				catch (Exception ex2)
				{
					Log("ERROR in Loaded event: " + ex2.Message + "\n" + ex2.StackTrace);
				}
			};
			Log("=== Constructor completed successfully ===");
		}
		catch (Exception ex)
		{
			Log("ERROR in constructor: " + ex.Message + "\n" + ex.StackTrace);
			if (ex.InnerException != null)
			{
				Log("Inner Exception: " + ex.InnerException.Message + "\n" + ex.InnerException.StackTrace);
			}
			throw;
		}
	}

	private void KgP2DcgLMf()
	{
		try
		{
			Log("InitializeData() - Setting ItemsSource");
			Log("Checking GridXDataGrid...");
			if (GridXDataGrid != null)
			{
				Log("GridXDataGrid OK");
				Log("Checking GridYDataGrid...");
				if (GridYDataGrid != null)
				{
					Log("GridYDataGrid OK");
					Log("Checking LevelDataGrid...");
					if (LevelDataGrid == null)
					{
						throw new System.InvalidOperationException("LevelDataGrid is null");
					}
					Log("LevelDataGrid OK");
					Log("Setting ItemsSource...");
					((ItemsControl)GridXDataGrid).ItemsSource = Bp5fND4slK;
					((ItemsControl)GridYDataGrid).ItemsSource = cFafc7mGUk;
					((ItemsControl)LevelDataGrid).ItemsSource = hfMfTQ8pps;
					Log("ItemsSource set");
					Bp5fND4slK.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
					{
						if (GridPreviewCanvas != null)
						{
							zVN2ENBf1F();
						}
					};
					cFafc7mGUk.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
					{
						if (GridPreviewCanvas != null)
						{
							zVN2ENBf1F();
						}
					};
					hfMfTQ8pps.CollectionChanged += (object? sender, NotifyCollectionChangedEventArgs e) =>
					{
						if (LevelPreviewCanvas != null)
						{
							e0N2oMoQ9Z();
						}
					};
					Log("Loading existing grids...");
					rrE2vSTMNd();
					Log($"Loaded {Bp5fND4slK.Count} X grids, {cFafc7mGUk.Count} Y grids");
					Log("Loading existing levels...");
					WU32B3bLjB();
					Log($"Loaded {hfMfTQ8pps.Count} levels");
					if (Bp5fND4slK.Count == 0)
					{
						Log("Adding default GridX");
						Mbi2wpvt3C();
					}
					if (cFafc7mGUk.Count == 0)
					{
						Log("Adding default GridY");
						XI62fLpNHj();
					}
					if (hfMfTQ8pps.Count == 0)
					{
						Log("Adding default Level");
						ip72u1TyHj();
					}
					Log("InitializeData() - Completed");
					return;
				}
				throw new System.InvalidOperationException("GridYDataGrid is null");
			}
			throw new System.InvalidOperationException("GridXDataGrid is null");
		}
		catch (Exception ex)
		{
			Log("ERROR in InitializeData: " + ex.Message + "\n" + ex.StackTrace);
			if (ex.InnerException != null)
			{
				Log("Inner Exception: " + ex.InnerException.Message + "\n" + ex.InnerException.StackTrace);
			}
			throw;
		}
	}

	private void LyW2bwsGHR()
	{
		try
		{
			Log("SetupEventHandlers() - Starting");
			Log("Setting GridX controls...");
			if (GridXPrefixTextBox != null)
			{
				((System.Windows.Controls.TextBox)GridXPrefixTextBox).Text = H8Wf3E5iTU.Prefix;
				Log("GridXPrefixTextBox set");
				if (GridXSuffixTextBox != null)
				{
					((System.Windows.Controls.TextBox)GridXSuffixTextBox).Text = H8Wf3E5iTU.Suffix;
					Log("GridXSuffixTextBox set");
					if (GridXStartNumberTextBox == null)
					{
						throw new System.InvalidOperationException("GridXStartNumberTextBox is null");
					}
					((System.Windows.Controls.TextBox)GridXStartNumberTextBox).Text = H8Wf3E5iTU.StartNumber.ToString();
					Log("GridXStartNumberTextBox set");
					if (GridXUseLettersCheckBox != null)
					{
						((System.Windows.Controls.Primitives.ToggleButton)GridXUseLettersCheckBox).IsChecked = H8Wf3E5iTU.UseLetters;
						Log("GridXUseLettersCheckBox set");
						Log("Setting GridY controls...");
						if (GridYPrefixTextBox != null)
						{
							((System.Windows.Controls.TextBox)GridYPrefixTextBox).Text = IuvfZD04Kb.Prefix;
							Log("GridYPrefixTextBox set");
							if (GridYSuffixTextBox == null)
							{
								throw new System.InvalidOperationException("GridYSuffixTextBox is null");
							}
							((System.Windows.Controls.TextBox)GridYSuffixTextBox).Text = IuvfZD04Kb.Suffix;
							Log("GridYSuffixTextBox set");
							if (GridYStartNumberTextBox != null)
							{
								((System.Windows.Controls.TextBox)GridYStartNumberTextBox).Text = IuvfZD04Kb.StartNumber.ToString();
								Log("GridYStartNumberTextBox set");
								if (GridYUseLettersCheckBox != null)
								{
									((System.Windows.Controls.Primitives.ToggleButton)GridYUseLettersCheckBox).IsChecked = IuvfZD04Kb.UseLetters;
									Log("GridYUseLettersCheckBox set");
									Log("Setting Level controls...");
									if (LevelPrefixTextBox == null)
									{
										throw new System.InvalidOperationException("LevelPrefixTextBox is null");
									}
									((System.Windows.Controls.TextBox)LevelPrefixTextBox).Text = aSTfPN5wbT.Prefix;
									Log("LevelPrefixTextBox set");
									if (LevelSuffixTextBox != null)
									{
										((System.Windows.Controls.TextBox)LevelSuffixTextBox).Text = aSTfPN5wbT.Suffix;
										Log("LevelSuffixTextBox set");
										if (LevelStartNumberTextBox != null)
										{
											((System.Windows.Controls.TextBox)LevelStartNumberTextBox).Text = aSTfPN5wbT.StartNumber.ToString();
											Log("LevelStartNumberTextBox set");
											Log("Setting DataGrid handlers...");
											if (GridXDataGrid == null)
											{
												throw new System.InvalidOperationException("GridXDataGrid is null");
											}
											((DataGrid)GridXDataGrid).CellEditEnding += (object? sender, DataGridCellEditEndingEventArgs e) =>
											{
												if (GridPreviewCanvas != null)
												{
													zVN2ENBf1F();
												}
											};
											Log("GridXDataGrid handler set");
											if (GridYDataGrid != null)
											{
												((DataGrid)GridYDataGrid).CellEditEnding += (object? sender, DataGridCellEditEndingEventArgs e) =>
												{
													if (GridPreviewCanvas != null)
													{
														zVN2ENBf1F();
													}
												};
												Log("GridYDataGrid handler set");
												if (LevelDataGrid == null)
												{
													throw new System.InvalidOperationException("LevelDataGrid is null");
												}
												((DataGrid)LevelDataGrid).CellEditEnding += (object? sender, DataGridCellEditEndingEventArgs e) =>
												{
													D1E21kS1vM();
													if (LevelPreviewCanvas != null)
													{
														e0N2oMoQ9Z();
													}
												};
												Log("LevelDataGrid handler set");
												Log("SetupEventHandlers() - Completed");
												return;
											}
											throw new System.InvalidOperationException("GridYDataGrid is null");
										}
										throw new System.InvalidOperationException("LevelStartNumberTextBox is null");
									}
									throw new System.InvalidOperationException("LevelSuffixTextBox is null");
								}
								throw new System.InvalidOperationException("GridYUseLettersCheckBox is null");
							}
							throw new System.InvalidOperationException("GridYStartNumberTextBox is null");
						}
						throw new System.InvalidOperationException("GridYPrefixTextBox is null");
					}
					throw new System.InvalidOperationException("GridXUseLettersCheckBox is null");
				}
				throw new System.InvalidOperationException("GridXSuffixTextBox is null");
			}
			throw new System.InvalidOperationException("GridXPrefixTextBox is null");
		}
		catch (Exception ex)
		{
			Log("ERROR in SetupEventHandlers: " + ex.Message + "\n" + ex.StackTrace);
			if (ex.InnerException != null)
			{
				Log("Inner Exception: " + ex.InnerException.Message + "\n" + ex.InnerException.StackTrace);
			}
			throw;
		}
	}

	private void rrE2vSTMNd()
	{
		try
		{
			Log("LoadExistingGrids() - Starting");
			if (bJBfjPegID != null)
			{
				List<Autodesk.Revit.DB.Grid> list = new FilteredElementCollector(bJBfjPegID).OfClass(typeof(Autodesk.Revit.DB.Grid)).Cast<Autodesk.Revit.DB.Grid>().ToList();
				Log($"LoadExistingGrids() - Found {list.Count} grids");
				foreach (Autodesk.Revit.DB.Grid item in list)
				{
					if (!(item.Curve is Autodesk.Revit.DB.Line { Direction: var direction }))
					{
						continue;
					}
					if (Math.Abs(direction.X) >= 0.1 || !(Math.Abs(direction.Y) > 0.9))
					{
						if (Math.Abs(direction.X) > 0.9 && Math.Abs(direction.Y) < 0.1)
						{
							GridSpacingRowItem hwBYphnEZIuZiGMhrR46 = new GridSpacingRowItem(cFafc7mGUk.Count);
							hwBYphnEZIuZiGMhrR46.Name = item.Name;
							cFafc7mGUk.Add(hwBYphnEZIuZiGMhrR46);
						}
					}
					else
					{
						GridSpacingRowItem hwBYphnEZIuZiGMhrR47 = new GridSpacingRowItem(Bp5fND4slK.Count);
						hwBYphnEZIuZiGMhrR47.Name = item.Name;
						Bp5fND4slK.Add(hwBYphnEZIuZiGMhrR47);
					}
				}
				Log($"LoadExistingGrids() - Loaded {Bp5fND4slK.Count} X grids, {cFafc7mGUk.Count} Y grids");
			}
			else
			{
				Log("LoadExistingGrids() - Document is null, skipping");
			}
		}
		catch (Exception ex)
		{
			Log("ERROR loading grids: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void WU32B3bLjB()
	{
		try
		{
			Log("LoadExistingLevels() - Starting");
			if (bJBfjPegID == null)
			{
				Log("LoadExistingLevels() - Document is null, skipping");
				return;
			}
			List<Level> list = (from Level l in new FilteredElementCollector(bJBfjPegID).OfClass(typeof(Level))
				orderby l.Elevation
				select l).ToList();
			Log($"LoadExistingLevels() - Found {list.Count} levels");
			foreach (Level item in list)
			{
				LevelRowItem levelRowItem = new LevelRowItem(hfMfTQ8pps.Count, item.Elevation.swCnd3aqcXu());
				levelRowItem.Name = item.Name;
				hfMfTQ8pps.Add(levelRowItem);
			}
			Log($"LoadExistingLevels() - Loaded {hfMfTQ8pps.Count} levels");
		}
		catch (Exception ex)
		{
			Log("ERROR loading levels: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void Mox2G9m3SM(object sender, RoutedEventArgs e)
	{
		Mbi2wpvt3C();
		zVN2ENBf1F();
	}

	private void xj32hPN436(object sender, RoutedEventArgs e)
	{
		if (((Selector)GridXDataGrid).SelectedItem is GridSpacingRowItem item)
		{
			Bp5fND4slK.Remove(item);
			ntk2QiGqLj();
			if (GridPreviewCanvas != null)
			{
				zVN2ENBf1F();
			}
		}
		else if (Bp5fND4slK.Count > 0)
		{
			Bp5fND4slK.RemoveAt(Bp5fND4slK.Count - 1);
			ntk2QiGqLj();
			if (GridPreviewCanvas != null)
			{
				zVN2ENBf1F();
			}
		}
	}

	private void Mbi2wpvt3C()
	{
		double double_ = ((Bp5fND4slK.Count != 0) ? 6000 : 0);
		GridSpacingRowItem HgxT1EqUloy = new GridSpacingRowItem(Bp5fND4slK.Count, double_);
		HgxT1EqUloy.Name = H8Wf3E5iTU.h0xnRfHkqCr(Bp5fND4slK.Count);
		HgxT1EqUloy.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "Distance" || e.PropertyName == "Name")
			{
				try
				{
					if (HgxT1EqUloy.Index == 0 && HgxT1EqUloy.Distance != 0.0)
					{
						HgxT1EqUloy.Distance = 0.0;
					}
					if (GridPreviewCanvas != null)
					{
						zVN2ENBf1F();
					}
				}
				catch (Exception ex)
				{
					Log("ERROR in AddGridX PropertyChanged: " + ex.Message);
				}
			}
		};
		Bp5fND4slK.Add(HgxT1EqUloy);
	}

	private void ntk2QiGqLj()
	{
		for (int i = 0; i < Bp5fND4slK.Count; i++)
		{
			Bp5fND4slK[i].Index = i;
			Bp5fND4slK[i].Name = H8Wf3E5iTU.h0xnRfHkqCr(i);
			if (i == 0)
			{
				Bp5fND4slK[i].Distance = 0.0;
			}
		}
	}

	private void eC126IOscB(object sender, SelectionChangedEventArgs e)
	{
		if (GridPreviewCanvas != null)
		{
			zVN2ENBf1F();
		}
		if (GridXDataGrid != null && ((Selector)GridXDataGrid).SelectedItem is GridSpacingRowItem { Index: 0 } hwBYphnEZIuZiGMhrR46)
		{
			hwBYphnEZIuZiGMhrR46.Distance = 0.0;
		}
	}

	private void M0h2rOAMHL(object sender, RoutedEventArgs e)
	{
		try
		{
			if (GridXQuickCountTextBox == null)
			{
				return;
			}
			if (int.TryParse(GridXQuickCountTextBox.Text, out var result) && result > 0)
			{
				Bp5fND4slK.Clear();
				for (int i = 0; i < result; i++)
				{
					Mbi2wpvt3C();
				}
				ntk2QiGqLj();
				if (GridPreviewCanvas != null)
				{
					zVN2ENBf1F();
				}
			}
			else
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_PleaseEnterValidNumber);
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in GridXQuickAddButton_Click: " + ex.Message + "\n" + ex.StackTrace);
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void l1X2Xwp51I(object sender, RoutedEventArgs e)
	{
		try
		{
			if (Bp5fND4slK.Count > 1)
			{
				List<string> list = new List<string>();
				for (int i = 0; i < Bp5fND4slK.Count; i++)
				{
					list.Add(Bp5fND4slK[i].Name);
				}
				list.Reverse();
				for (int j = 0; j < Bp5fND4slK.Count; j++)
				{
					Bp5fND4slK[j].Name = list[j];
				}
				if (GridPreviewCanvas != null)
				{
					zVN2ENBf1F();
				}
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in ReverseGridXButton_Click: " + ex.Message + "\n" + ex.StackTrace);
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void QxL203jU3R(object sender, RoutedEventArgs e)
	{
		XI62fLpNHj();
		if (GridPreviewCanvas != null)
		{
			zVN2ENBf1F();
		}
	}

	private void kff22ZvVJF(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)GridYDataGrid).SelectedItem is GridSpacingRowItem item))
		{
			if (cFafc7mGUk.Count > 0)
			{
				cFafc7mGUk.RemoveAt(cFafc7mGUk.Count - 1);
				eAX2IY1rdq();
				if (GridPreviewCanvas != null)
				{
					zVN2ENBf1F();
				}
			}
		}
		else
		{
			cFafc7mGUk.Remove(item);
			eAX2IY1rdq();
			if (GridPreviewCanvas != null)
			{
				zVN2ENBf1F();
			}
		}
	}

	private void XI62fLpNHj()
	{
		double double_ = ((cFafc7mGUk.Count != 0) ? 6000 : 0);
		GridSpacingRowItem e3pT1kSonFY = new GridSpacingRowItem(cFafc7mGUk.Count, double_);
		e3pT1kSonFY.Name = IuvfZD04Kb.h0xnRfHkqCr(cFafc7mGUk.Count);
		e3pT1kSonFY.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "Distance" || e.PropertyName == "Name")
			{
				try
				{
					if (e3pT1kSonFY.Index == 0 && e3pT1kSonFY.Distance != 0.0)
					{
						e3pT1kSonFY.Distance = 0.0;
					}
					if (GridPreviewCanvas != null)
					{
						zVN2ENBf1F();
					}
				}
				catch (Exception ex)
				{
					Log("ERROR in AddGridY PropertyChanged: " + ex.Message);
				}
			}
		};
		cFafc7mGUk.Add(e3pT1kSonFY);
	}

	private void eAX2IY1rdq()
	{
		for (int i = 0; i < cFafc7mGUk.Count; i++)
		{
			cFafc7mGUk[i].Index = i;
			cFafc7mGUk[i].Name = IuvfZD04Kb.h0xnRfHkqCr(i);
			if (i == 0)
			{
				cFafc7mGUk[i].Distance = 0.0;
			}
		}
	}

	private void pfN2yNln4a(object sender, SelectionChangedEventArgs e)
	{
		if (GridPreviewCanvas != null)
		{
			zVN2ENBf1F();
		}
		if (GridYDataGrid != null && ((Selector)GridYDataGrid).SelectedItem is GridSpacingRowItem { Index: 0 } hwBYphnEZIuZiGMhrR46)
		{
			hwBYphnEZIuZiGMhrR46.Distance = 0.0;
		}
	}

	private void uJc2Sg8mbo(object sender, RoutedEventArgs e)
	{
		try
		{
			if (GridYQuickCountTextBox == null)
			{
				return;
			}
			if (!int.TryParse(GridYQuickCountTextBox.Text, out var result) || result <= 0)
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_PleaseEnterValidNumber);
				return;
			}
			cFafc7mGUk.Clear();
			for (int i = 0; i < result; i++)
			{
				XI62fLpNHj();
			}
			eAX2IY1rdq();
			if (GridPreviewCanvas != null)
			{
				zVN2ENBf1F();
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in GridYQuickAddButton_Click: " + ex.Message + "\n" + ex.StackTrace);
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void l6G2WV5oQd(object sender, RoutedEventArgs e)
	{
		try
		{
			if (cFafc7mGUk.Count > 1)
			{
				List<string> list = new List<string>();
				for (int i = 0; i < cFafc7mGUk.Count; i++)
				{
					list.Add(cFafc7mGUk[i].Name);
				}
				list.Reverse();
				for (int j = 0; j < cFafc7mGUk.Count; j++)
				{
					cFafc7mGUk[j].Name = list[j];
				}
				if (GridPreviewCanvas != null)
				{
					zVN2ENBf1F();
				}
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in ReverseGridYButton_Click: " + ex.Message + "\n" + ex.StackTrace);
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void shj28OVSim(object sender, RoutedEventArgs e)
	{
		ip72u1TyHj();
		if (LevelPreviewCanvas != null)
		{
			e0N2oMoQ9Z();
		}
	}

	private void uo525pEKUC(object sender, RoutedEventArgs e)
	{
		if (!(((Selector)LevelDataGrid).SelectedItem is LevelRowItem item))
		{
			if (hfMfTQ8pps.Count > 0)
			{
				hfMfTQ8pps.RemoveAt(hfMfTQ8pps.Count - 1);
				Dtg2774El8();
				if (LevelPreviewCanvas != null)
				{
					e0N2oMoQ9Z();
				}
			}
		}
		else
		{
			hfMfTQ8pps.Remove(item);
			Dtg2774El8();
			if (LevelPreviewCanvas != null)
			{
				e0N2oMoQ9Z();
			}
		}
	}

	private void ip72u1TyHj()
	{
		double double_ = 0.0;
		double double_2 = 3000.0;
		if (hfMfTQ8pps.Count > 0)
		{
			LevelRowItem levelRowItem = hfMfTQ8pps[hfMfTQ8pps.Count - 1];
			double_ = levelRowItem.Elevation + levelRowItem.Distance;
		}
		LevelRowItem levelRowItem2 = new LevelRowItem(hfMfTQ8pps.Count, double_, double_2);
		levelRowItem2.Name = aSTfPN5wbT.h0xnRfHkqCr(hfMfTQ8pps.Count);
		levelRowItem2.PropertyChanged += (object? sender, PropertyChangedEventArgs e) =>
		{
			if (e.PropertyName == "Elevation" || e.PropertyName == "Distance" || e.PropertyName == "Name")
			{
				try
				{
					D1E21kS1vM();
					if (LevelPreviewCanvas != null)
					{
						e0N2oMoQ9Z();
					}
				}
				catch (Exception ex)
				{
					Log("ERROR in AddLevel PropertyChanged: " + ex.Message);
				}
			}
		};
		hfMfTQ8pps.Add(levelRowItem2);
	}

	private void D1E21kS1vM()
	{
		for (int i = 0; i < hfMfTQ8pps.Count; i++)
		{
			if (i != 0)
			{
				hfMfTQ8pps[i].Elevation = hfMfTQ8pps[i - 1].Elevation + hfMfTQ8pps[i - 1].Distance;
			}
			else
			{
				hfMfTQ8pps[i].Elevation = 0.0;
			}
		}
	}

	private void Dtg2774El8()
	{
		D1E21kS1vM();
		for (int i = 0; i < hfMfTQ8pps.Count; i++)
		{
			hfMfTQ8pps[i].Index = i;
			hfMfTQ8pps[i].Name = aSTfPN5wbT.h0xnRfHkqCr(i);
		}
	}

	private void E632OuaiGm(object sender, SelectionChangedEventArgs e)
	{
		if (LevelPreviewCanvas != null)
		{
			e0N2oMoQ9Z();
		}
	}

	private void p162qKtNGm(object sender, RoutedEventArgs e)
	{
		try
		{
			if (LevelQuickCountTextBox == null)
			{
				return;
			}
			if (int.TryParse(LevelQuickCountTextBox.Text, out var result) && result > 0)
			{
				hfMfTQ8pps.Clear();
				for (int i = 0; i < result; i++)
				{
					ip72u1TyHj();
				}
				Dtg2774El8();
				D1E21kS1vM();
				if (LevelPreviewCanvas != null)
				{
					e0N2oMoQ9Z();
				}
			}
			else
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_PleaseEnterValidFloorCount);
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in LevelQuickAddButton_Click: " + ex.Message + "\n" + ex.StackTrace);
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex.Message));
		}
	}

	private void SvS2g3yIew(object sender, RoutedEventArgs e)
	{
		try
		{
			FZR2aZGkhv();
			ntk2QiGqLj();
			eAX2IY1rdq();
			if (GridPreviewCanvas != null)
			{
				zVN2ENBf1F();
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in GridNamingRule_Changed: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void FZR2aZGkhv()
	{
		try
		{
			if (GridXPrefixTextBox != null)
			{
				H8Wf3E5iTU.Prefix = ((System.Windows.Controls.TextBox)GridXPrefixTextBox).Text ?? "";
			}
			if (GridXSuffixTextBox != null)
			{
				H8Wf3E5iTU.Suffix = ((System.Windows.Controls.TextBox)GridXSuffixTextBox).Text ?? "";
			}
			if (GridXStartNumberTextBox != null && int.TryParse(((System.Windows.Controls.TextBox)GridXStartNumberTextBox).Text, out var result))
			{
				H8Wf3E5iTU.StartNumber = result;
			}
			if (GridXUseLettersCheckBox != null)
			{
				H8Wf3E5iTU.UseLetters = ((System.Windows.Controls.Primitives.ToggleButton)GridXUseLettersCheckBox).IsChecked ?? true;
			}
			if (GridYPrefixTextBox != null)
			{
				IuvfZD04Kb.Prefix = ((System.Windows.Controls.TextBox)GridYPrefixTextBox).Text ?? "";
			}
			if (GridYSuffixTextBox != null)
			{
				IuvfZD04Kb.Suffix = ((System.Windows.Controls.TextBox)GridYSuffixTextBox).Text ?? "";
			}
			if (GridYStartNumberTextBox != null && int.TryParse(((System.Windows.Controls.TextBox)GridYStartNumberTextBox).Text, out var result2))
			{
				IuvfZD04Kb.StartNumber = result2;
			}
			if (GridYUseLettersCheckBox != null)
			{
				IuvfZD04Kb.UseLetters = ((System.Windows.Controls.Primitives.ToggleButton)GridYUseLettersCheckBox).IsChecked == true;
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in UpdateGridNamingRules: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void ieB2Kmd7AJ(object sender, RoutedEventArgs e)
	{
		try
		{
			if (LevelPrefixTextBox != null)
			{
				aSTfPN5wbT.Prefix = ((System.Windows.Controls.TextBox)LevelPrefixTextBox).Text ?? "";
			}
			if (LevelSuffixTextBox != null)
			{
				aSTfPN5wbT.Suffix = ((System.Windows.Controls.TextBox)LevelSuffixTextBox).Text ?? "";
			}
			if (LevelStartNumberTextBox != null && int.TryParse(((System.Windows.Controls.TextBox)LevelStartNumberTextBox).Text, out var result))
			{
				aSTfPN5wbT.StartNumber = result;
			}
			Dtg2774El8();
			if (LevelPreviewCanvas != null)
			{
				e0N2oMoQ9Z();
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in LevelNamingRule_Changed: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void zVN2ENBf1F()
	{
		try
		{
			if (GridPreviewCanvas == null)
			{
				Log("UpdateGridPreview() - Canvas is null, skipping");
				return;
			}
			((System.Windows.Controls.Panel)GridPreviewCanvas).Children.Clear();
			if (Bp5fND4slK.Count == 0 && cFafc7mGUk.Count == 0)
			{
				return;
			}
			double num = Bp5fND4slK.Where((GridSpacingRowItem g, int i) => i > 0).Sum((GridSpacingRowItem g) => g.Distance);
			double num2 = cFafc7mGUk.Where((GridSpacingRowItem g, int i) => i > 0).Sum((GridSpacingRowItem g) => g.Distance);
			if (!(num > 0.0))
			{
				num = 1.0;
			}
			if (!(num2 > 0.0))
			{
				num2 = 1.0;
			}
			double num3 = 2.0;
			double val = 700.0 / (num + 4.0);
			double val2 = 500.0 / (num2 + 4.0);
			double num4 = Math.Min(val, val2) * VeUfbePJYb;
			double num5 = 50.0 + num3 * num4;
			double num6 = 50.0 + num3 * num4;
			double num7 = num6;
			for (int num8 = 0; num8 < cFafc7mGUk.Count; num8++)
			{
				GridSpacingRowItem hwBYphnEZIuZiGMhrR46 = cFafc7mGUk[num8];
				if (num8 > 0)
				{
					num7 += hwBYphnEZIuZiGMhrR46.Distance * num4;
				}
				System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
				{
					X1 = num5 - num3 * num4,
					Y1 = num7,
					X2 = num5 + num * num4 + num3 * num4,
					Y2 = num7,
					Stroke = Brushes.Blue,
					StrokeThickness = 2.0
				};
				((System.Windows.Controls.Panel)GridPreviewCanvas).Children.Add(element);
				TextBlock element2 = new TextBlock
				{
					Text = hwBYphnEZIuZiGMhrR46.Name,
					FontSize = 12.0,
					FontWeight = FontWeights.Bold,
					Foreground = Brushes.Blue,
					Margin = new Thickness(num5 + num * num4 + num3 * num4 + 10.0, num7 - 10.0, 0.0, 0.0)
				};
				((System.Windows.Controls.Panel)GridPreviewCanvas).Children.Add(element2);
			}
			double num9 = num5;
			for (int num10 = 0; num10 < Bp5fND4slK.Count; num10++)
			{
				GridSpacingRowItem hwBYphnEZIuZiGMhrR47 = Bp5fND4slK[num10];
				if (num10 > 0)
				{
					num9 += hwBYphnEZIuZiGMhrR47.Distance * num4;
				}
				System.Windows.Shapes.Line element3 = new System.Windows.Shapes.Line
				{
					X1 = num9,
					Y1 = num6 - num3 * num4,
					X2 = num9,
					Y2 = num6 + num2 * num4 + num3 * num4,
					Stroke = Brushes.Red,
					StrokeThickness = 2.0
				};
				((System.Windows.Controls.Panel)GridPreviewCanvas).Children.Add(element3);
				TextBlock element4 = new TextBlock
				{
					Text = hwBYphnEZIuZiGMhrR47.Name,
					FontSize = 12.0,
					FontWeight = FontWeights.Bold,
					Foreground = Brushes.Red,
					Margin = new Thickness(num9 - 20.0, num6 - num3 * num4 - 25.0, 0.0, 0.0)
				};
				((System.Windows.Controls.Panel)GridPreviewCanvas).Children.Add(element4);
			}
			aE324OWw6T(num5, num6, num, num2, num4, num3);
		}
		catch (Exception ex)
		{
			Log("ERROR in UpdateGridPreview: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void aE324OWw6T(double double_2, double double_3, double double_4, double double_5, double double_6, double double_7)
	{
		try
		{
			double num = double_3 + double_5 * double_6 + double_7 * double_6 + 50.0;
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = double_2,
				Y1 = num,
				X2 = double_2 + double_4 * double_6,
				Y2 = num,
				Stroke = Brushes.Black,
				StrokeThickness = 1.5
			};
			((System.Windows.Controls.Panel)GridPreviewCanvas).Children.Add(element);
			System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
			line.X1 = double_2;
			line.Y1 = double_3;
			line.X2 = double_2;
			line.Y2 = num;
			line.Stroke = Brushes.Black;
			line.StrokeThickness = 0.5;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 5.0, 5.0 });
			System.Windows.Shapes.Line element2 = line;
			((System.Windows.Controls.Panel)GridPreviewCanvas).Children.Add(element2);
			line = new System.Windows.Shapes.Line();
			line.X1 = double_2 + double_4 * double_6;
			line.Y1 = double_3;
			line.X2 = double_2 + double_4 * double_6;
			line.Y2 = num;
			line.Stroke = Brushes.Black;
			line.StrokeThickness = 0.5;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 5.0, 5.0 });
			System.Windows.Shapes.Line element3 = line;
			((System.Windows.Controls.Panel)GridPreviewCanvas).Children.Add(element3);
			TextBlock element4 = new TextBlock
			{
				Text = $"Tổng: {double_4:F0}",
				FontSize = 11.0,
				FontWeight = FontWeights.Bold,
				Foreground = Brushes.Black,
				Background = Brushes.White,
				Padding = new Thickness(4.0),
				Margin = new Thickness(double_2 + double_4 * double_6 / 2.0 - 40.0, num - 10.0, 0.0, 0.0)
			};
			((System.Windows.Controls.Panel)GridPreviewCanvas).Children.Add(element4);
			double num2 = double_2 + double_4 * double_6 + double_7 * double_6 + 50.0;
			System.Windows.Shapes.Line element5 = new System.Windows.Shapes.Line
			{
				X1 = num2,
				Y1 = double_3,
				X2 = num2,
				Y2 = double_3 + double_5 * double_6,
				Stroke = Brushes.Black,
				StrokeThickness = 1.5
			};
			((System.Windows.Controls.Panel)GridPreviewCanvas).Children.Add(element5);
			line = new System.Windows.Shapes.Line();
			line.X1 = double_2;
			line.Y1 = double_3;
			line.X2 = num2;
			line.Y2 = double_3;
			line.Stroke = Brushes.Black;
			line.StrokeThickness = 0.5;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 5.0, 5.0 });
			System.Windows.Shapes.Line element6 = line;
			((System.Windows.Controls.Panel)GridPreviewCanvas).Children.Add(element6);
			line = new System.Windows.Shapes.Line();
			line.X1 = double_2;
			line.Y1 = double_3 + double_5 * double_6;
			line.X2 = num2;
			line.Y2 = double_3 + double_5 * double_6;
			line.Stroke = Brushes.Black;
			line.StrokeThickness = 0.5;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 5.0, 5.0 });
			System.Windows.Shapes.Line element7 = line;
			((System.Windows.Controls.Panel)GridPreviewCanvas).Children.Add(element7);
			TextBlock element8 = new TextBlock
			{
				Text = $"Tổng: {double_5:F0}",
				FontSize = 11.0,
				FontWeight = FontWeights.Bold,
				Foreground = Brushes.Black,
				Background = Brushes.White,
				Padding = new Thickness(4.0),
				Margin = new Thickness(num2 - 10.0, double_3 + double_5 * double_6 / 2.0 - 10.0, 0.0, 0.0),
				RenderTransform = new RotateTransform(90.0, 0.0, 0.0)
			};
			((System.Windows.Controls.Panel)GridPreviewCanvas).Children.Add(element8);
		}
		catch (Exception ex)
		{
			Log("ERROR in DrawTotalGridDimensions: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void e0N2oMoQ9Z()
	{
		try
		{
			if (LevelPreviewCanvas != null)
			{
				((System.Windows.Controls.Panel)LevelPreviewCanvas).Children.Clear();
				if (hfMfTQ8pps.Count == 0)
				{
					return;
				}
				double num = hfMfTQ8pps.Max((LevelRowItem l) => l.Elevation);
				double num2 = hfMfTQ8pps.Min((LevelRowItem l) => l.Elevation);
				double num3 = num - num2;
				if (!(num3 > 0.0))
				{
					num3 = 1.0;
				}
				double num4 = 500.0 / num3 * uOlfvQy7Sb;
				double num5 = 50.0;
				double num6 = 50.0;
				double num7 = 400.0;
				foreach (LevelRowItem item in hfMfTQ8pps.OrderBy((LevelRowItem l) => l.Elevation))
				{
					double num8 = num6 + (num - item.Elevation) * num4;
					System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
					{
						X1 = num5,
						Y1 = num8,
						X2 = num5 + num7,
						Y2 = num8,
						Stroke = Brushes.Black,
						StrokeThickness = 2.0
					};
					((System.Windows.Controls.Panel)LevelPreviewCanvas).Children.Add(element);
					TextBlock element2 = new TextBlock
					{
						Text = (item.Name ?? ""),
						FontSize = 12.0,
						FontWeight = FontWeights.Bold,
						Foreground = Brushes.Black,
						Margin = new Thickness(num5 + num7 + 10.0, num8 - 10.0, 0.0, 0.0)
					};
					((System.Windows.Controls.Panel)LevelPreviewCanvas).Children.Add(element2);
					TextBlock element3 = new TextBlock
					{
						Text = $"{item.Elevation:F0} mm",
						FontSize = 10.0,
						Foreground = Brushes.Gray,
						Margin = new Thickness(num5 + num7 + 10.0, num8 + 5.0, 0.0, 0.0)
					};
					((System.Windows.Controls.Panel)LevelPreviewCanvas).Children.Add(element3);
				}
				rgF2kKbh3R(num5, num6, num, num2, num4, num7);
			}
			else
			{
				Log("UpdateLevelPreview() - Canvas is null, skipping");
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in UpdateLevelPreview: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void rgF2kKbh3R(double double_2, double double_3, double double_4, double double_5, double double_6, double double_7)
	{
		try
		{
			double num = double_4 - double_5;
			double num2 = double_2 + double_7 + 150.0;
			System.Windows.Shapes.Line element = new System.Windows.Shapes.Line
			{
				X1 = num2,
				Y1 = double_3 + (double_4 - double_4) * double_6,
				X2 = num2,
				Y2 = double_3 + (double_4 - double_5) * double_6,
				Stroke = Brushes.Black,
				StrokeThickness = 1.0
			};
			((System.Windows.Controls.Panel)LevelPreviewCanvas).Children.Add(element);
			System.Windows.Shapes.Line line = new System.Windows.Shapes.Line();
			line.X1 = double_2;
			line.Y1 = double_3;
			line.X2 = num2;
			line.Y2 = double_3;
			line.Stroke = Brushes.Black;
			line.StrokeThickness = 0.5;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 5.0, 5.0 });
			System.Windows.Shapes.Line element2 = line;
			((System.Windows.Controls.Panel)LevelPreviewCanvas).Children.Add(element2);
			line = new System.Windows.Shapes.Line();
			line.X1 = double_2;
			line.Y1 = double_3 + num * double_6;
			line.X2 = num2;
			line.Y2 = double_3 + num * double_6;
			line.Stroke = Brushes.Black;
			line.StrokeThickness = 0.5;
			line.StrokeDashArray = new DoubleCollection(new double[2] { 5.0, 5.0 });
			System.Windows.Shapes.Line element3 = line;
			((System.Windows.Controls.Panel)LevelPreviewCanvas).Children.Add(element3);
			TextBlock element4 = new TextBlock
			{
				Text = $"{num:F0} mm",
				FontSize = 11.0,
				Foreground = Brushes.Black,
				Background = Brushes.White,
				Margin = new Thickness(num2 - 10.0, double_3 + num * double_6 / 2.0 - 10.0, 0.0, 0.0),
				RenderTransform = new RotateTransform(90.0, 0.0, 0.0)
			};
			((System.Windows.Controls.Panel)LevelPreviewCanvas).Children.Add(element4);
		}
		catch (Exception ex)
		{
			Log("ERROR in DrawLevelDimensions: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void VgY2AQxhB3(object sender, RoutedEventArgs e)
	{
		R9BfUp4mXi();
	}

	private void HLG2FS42Zs(object sender, RoutedEventArgs e)
	{
		try
		{
			if (hfMfTQ8pps.Count != 0)
			{
				using (Transaction transaction = new Transaction(bJBfjPegID, Strings.Common_Msg_CreateLevel))
				{
					transaction.Start();
					int num = 0;
					int num2 = 0;
					foreach (LevelRowItem J8HT1Y0SYUW in hfMfTQ8pps.OrderBy((LevelRowItem l) => l.Elevation))
					{
						try
						{
							if (new FilteredElementCollector(bJBfjPegID).OfClass(typeof(Level)).Cast<Level>().FirstOrDefault((Level l) => l.Name == J8HT1Y0SYUW.Name) == null)
							{
								double elevation = J8HT1Y0SYUW.Elevation.UkxndTOb2wG();
								Level.Create(bJBfjPegID, elevation).Name = J8HT1Y0SYUW.Name;
								num++;
							}
							else
							{
								num2++;
							}
						}
						catch (Exception)
						{
							num2++;
						}
					}
					if (num <= 0)
					{
						transaction.RollBack();
						TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotCreateLevel);
					}
					else
					{
						transaction.Commit();
						TaskDialog.Show(Strings.Common_Dialog_Completed, string.Format(Strings.Common_Msg_CreatedLevels, num) + ((num2 <= 0) ? "" : $"\n{num2} level thất bại."));
					}
					return;
				}
			}
			TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_PleaseAddAtLeastOneLevel);
		}
		catch (Exception ex2)
		{
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message));
		}
	}

	private void uHA2YFNiCk(object sender, MouseWheelEventArgs e)
	{
		try
		{
			if (e.Delta <= 0)
			{
				VeUfbePJYb /= 1.1;
			}
			else
			{
				VeUfbePJYb *= 1.1;
			}
			if (!(VeUfbePJYb >= 0.1))
			{
				VeUfbePJYb = 0.1;
			}
			if (VeUfbePJYb > 5.0)
			{
				VeUfbePJYb = 5.0;
			}
			zVN2ENBf1F();
			e.Handled = true;
		}
		catch (Exception ex)
		{
			Log("ERROR in GridPreviewCanvas_MouseWheel: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void Dx82dkhdOT(object sender, MouseButtonEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (GridPreviewCanvas != null)
			{
				XAAfJ6prFl = true;
				LRxfDpqY93 = e.GetPosition((IInputElement)GridPreviewCanvas);
				((UIElement)GridPreviewCanvas).CaptureMouse();
				e.Handled = true;
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in GridPreviewCanvas_MouseLeftButtonDown: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void Ytd2pBUqeE(object sender, MouseEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (XAAfJ6prFl && GridPreviewCanvas != null && GridPreviewScrollViewer != null)
			{
				Point position = e.GetPosition((IInputElement)GridPreviewCanvas);
				Vector val = position - LRxfDpqY93;
				GridPreviewScrollViewer.ScrollToHorizontalOffset(GridPreviewScrollViewer.HorizontalOffset - val.X);
				GridPreviewScrollViewer.ScrollToVerticalOffset(GridPreviewScrollViewer.VerticalOffset - val.Y);
				LRxfDpqY93 = position;
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in GridPreviewCanvas_MouseMove: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void iGv2ttte9o(object sender, MouseButtonEventArgs e)
	{
		try
		{
			if (GridPreviewCanvas != null)
			{
				XAAfJ6prFl = false;
				((UIElement)GridPreviewCanvas).ReleaseMouseCapture();
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in GridPreviewCanvas_MouseLeftButtonUp: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void oKl2zpjPTK(object sender, MouseWheelEventArgs e)
	{
		try
		{
			if (e.Delta <= 0)
			{
				uOlfvQy7Sb /= 1.1;
			}
			else
			{
				uOlfvQy7Sb *= 1.1;
			}
			if (!(uOlfvQy7Sb >= 0.1))
			{
				uOlfvQy7Sb = 0.1;
			}
			if (uOlfvQy7Sb > 5.0)
			{
				uOlfvQy7Sb = 5.0;
			}
			e0N2oMoQ9Z();
			e.Handled = true;
		}
		catch (Exception ex)
		{
			Log("ERROR in LevelPreviewCanvas_MouseWheel: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void U6VfVsCDmF(object sender, MouseButtonEventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (LevelPreviewCanvas != null)
			{
				XAAfJ6prFl = true;
				LRxfDpqY93 = e.GetPosition((IInputElement)LevelPreviewCanvas);
				((UIElement)LevelPreviewCanvas).CaptureMouse();
				e.Handled = true;
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in LevelPreviewCanvas_MouseLeftButtonDown: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void wRrfn9SBma(object sender, MouseEventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (XAAfJ6prFl && LevelPreviewCanvas != null && LevelPreviewScrollViewer != null)
			{
				Point position = e.GetPosition((IInputElement)LevelPreviewCanvas);
				Vector val = position - LRxfDpqY93;
				LevelPreviewScrollViewer.ScrollToHorizontalOffset(LevelPreviewScrollViewer.HorizontalOffset - val.X);
				LevelPreviewScrollViewer.ScrollToVerticalOffset(LevelPreviewScrollViewer.VerticalOffset - val.Y);
				LRxfDpqY93 = position;
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in LevelPreviewCanvas_MouseMove: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void JeKfs79i2S(object sender, MouseButtonEventArgs e)
	{
		try
		{
			if (LevelPreviewCanvas != null)
			{
				XAAfJ6prFl = false;
				((UIElement)LevelPreviewCanvas).ReleaseMouseCapture();
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in LevelPreviewCanvas_MouseLeftButtonUp: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	private void c2nfH5ygnn(object sender, RoutedEventArgs e)
	{
		try
		{
			WindowState windowState = WindowState;
			bool topmost = Topmost;
			bool isEnabled = IsEnabled;
			try
			{
				if (PickPointStatusText != null)
				{
					PickPointStatusText.Text = Strings.Common_Msg_SelectingPoint;
					PickPointStatusText.Foreground = new SolidColorBrush(Colors.Gray);
				}
				Hide();
				Topmost = false;
				IsEnabled = false;
				XYZ xYZ;
				try
				{
					SelectionPromptBanner.Show("CHỌN ĐIỂM GỐC LƯỚI", "Chọn điểm gốc để đặt hệ lưới trục", "Nhấn ESC để hủy");
					xYZ = ARGfmAHcMR.Selection.PickPoint(Strings.Common_Msg_SelectPointForGrid);
				}
				finally
				{
					SelectionPromptBanner.kgo9bEPQU1();
				}
				wr9fBPdTJZ = xYZ;
				if (PickPointStatusText != null)
				{
					PickPointStatusText.Text = $"Đã chọn: X={xYZ.X:F2}, Y={xYZ.Y:F2}, Z={xYZ.Z:F2}";
					PickPointStatusText.Foreground = new SolidColorBrush(Colors.DarkGreen);
				}
				Log("Pick point successful, automatically creating grids...");
				R9BfUp4mXi();
			}
			catch (Autodesk.Revit.Exceptions.OperationCanceledException)
			{
				if (PickPointStatusText != null)
				{
					PickPointStatusText.Text = Strings.Common_Msg_CancelledSelection;
					PickPointStatusText.Foreground = new SolidColorBrush(Colors.DarkRed);
				}
			}
			catch (Exception ex2)
			{
				Log("ERROR in PickPointButton_Click: " + ex2.Message + "\n" + ex2.StackTrace);
				if (PickPointStatusText != null)
				{
					PickPointStatusText.Text = string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message);
					PickPointStatusText.Foreground = new SolidColorBrush(Colors.DarkRed);
				}
				TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex2.Message));
			}
			finally
			{
				Show();
				Activate();
				WindowState = windowState;
				Topmost = topmost;
				IsEnabled = isEnabled;
			}
		}
		catch (Exception ex3)
		{
			Log("ERROR in PickPointButton_Click (outer): " + ex3.Message + "\n" + ex3.StackTrace);
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message));
		}
	}

	private void R9BfUp4mXi()
	{
		try
		{
			FZR2aZGkhv();
			if (Bp5fND4slK.Count == 0 && cFafc7mGUk.Count == 0)
			{
				TaskDialog.Show(Strings.Common_Dialog_Warning, Strings.Common_Msg_PleaseAddAtLeastOneGrid);
				return;
			}
			Document document = ARGfmAHcMR?.Document;
			if (document != null)
			{
				XYZ xYZ = wr9fBPdTJZ ?? XYZ.Zero;
				if (wr9fBPdTJZ == null && TaskDialog.Show(Strings.Common_Dialog_Warning, "Bạn chưa chọn điểm đặt lưới. Sử dụng điểm gốc (0,0,0)?\n\nNhấn 'Yes' để tiếp tục, 'No' để chọn điểm.", TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No) == TaskDialogResult.No)
				{
					return;
				}
				using Transaction transaction = new Transaction(document, Strings.Common_Msg_CreateGrid);
				transaction.Start();
				int num = 0;
				int num2 = 0;
				double num3 = 2000.0.UkxndTOb2wG();
				double num4 = Bp5fND4slK.Where((GridSpacingRowItem g, int i) => i > 0).Sum((GridSpacingRowItem g) => g.Distance.UkxndTOb2wG());
				double num5 = cFafc7mGUk.Where((GridSpacingRowItem g, int i) => i > 0).Sum((GridSpacingRowItem g) => g.Distance.UkxndTOb2wG());
				double num6 = xYZ.X;
				for (int num7 = 0; num7 < Bp5fND4slK.Count; num7++)
				{
					GridSpacingRowItem hwBYphnEZIuZiGMhrR46 = Bp5fND4slK[num7];
					try
					{
						if (num7 == 0)
						{
							hwBYphnEZIuZiGMhrR46.Distance = 0.0;
							goto IL_014a;
						}
						if (hwBYphnEZIuZiGMhrR46.Distance > 0.0)
						{
							num6 += hwBYphnEZIuZiGMhrR46.Distance.UkxndTOb2wG();
							goto IL_014a;
						}
						num2++;
						continue;
						IL_014a:
						XYZ endpoint = new XYZ(num6, xYZ.Y - num3, xYZ.Z);
						XYZ endpoint2 = new XYZ(num6, xYZ.Y + num5 + num3, xYZ.Z);
						Autodesk.Revit.DB.Line line = Autodesk.Revit.DB.Line.CreateBound(endpoint, endpoint2);
						Autodesk.Revit.DB.Grid.Create(document, line).Name = hwBYphnEZIuZiGMhrR46.Name;
						num++;
					}
					catch (Exception ex)
					{
						Log("Error creating grid X " + hwBYphnEZIuZiGMhrR46.Name + ": " + ex.Message);
						num2++;
					}
				}
				double num8 = xYZ.Y;
				for (int num9 = 0; num9 < cFafc7mGUk.Count; num9++)
				{
					GridSpacingRowItem hwBYphnEZIuZiGMhrR47 = cFafc7mGUk[num9];
					try
					{
						if (num9 != 0)
						{
							if (hwBYphnEZIuZiGMhrR47.Distance > 0.0)
							{
								num8 += hwBYphnEZIuZiGMhrR47.Distance.UkxndTOb2wG();
								goto IL_022c;
							}
							num2++;
							continue;
						}
						hwBYphnEZIuZiGMhrR47.Distance = 0.0;
						goto IL_022c;
						IL_022c:
						XYZ endpoint3 = new XYZ(xYZ.X - num3, num8, xYZ.Z);
						XYZ endpoint4 = new XYZ(xYZ.X + num4 + num3, num8, xYZ.Z);
						Autodesk.Revit.DB.Line line2 = Autodesk.Revit.DB.Line.CreateBound(endpoint3, endpoint4);
						Autodesk.Revit.DB.Grid.Create(document, line2).Name = hwBYphnEZIuZiGMhrR47.Name;
						num++;
					}
					catch (Exception ex2)
					{
						Log("Error creating grid Y " + hwBYphnEZIuZiGMhrR47.Name + ": " + ex2.Message);
						num2++;
					}
				}
				if (num > 0)
				{
					transaction.Commit();
					TaskDialog.Show(Strings.Common_Dialog_Completed, string.Format(Strings.Common_Msg_CreatedGrids, num) + ((num2 <= 0) ? "" : $"\n{num2} lưới thất bại."));
				}
				else
				{
					transaction.RollBack();
					TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotCreateGrid);
				}
				return;
			}
			TaskDialog.Show(Strings.Common_Dialog_Error, Strings.Common_Msg_CannotAccessRevitDoc);
		}
		catch (Exception ex3)
		{
			Log("ERROR in CreateGridsInRevit: " + ex3.Message + "\n" + ex3.StackTrace);
			TaskDialog.Show(Strings.Common_Dialog_Error, string.Format(Strings.Common_Msg_ErrorPrefix, ex3.Message));
		}
	}


	[CompilerGenerated]
	private void pT4fLGZW5h(object sender, RoutedEventArgs e)
	{
		try
		{
			Log("Window Loaded event - Updating previews");
			zVN2ENBf1F();
			e0N2oMoQ9Z();
			Log("Previews updated successfully");
		}
		catch (Exception ex)
		{
			Log("ERROR in Loaded event: " + ex.Message + "\n" + ex.StackTrace);
		}
	}

	[CompilerGenerated]
	private void IcQfC3Ae70(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (GridPreviewCanvas != null)
		{
			zVN2ENBf1F();
		}
	}

	[CompilerGenerated]
	private void kG9fi4CLKf(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (GridPreviewCanvas != null)
		{
			zVN2ENBf1F();
		}
	}

	[CompilerGenerated]
	private void v48feWJgnN(object? sender, NotifyCollectionChangedEventArgs e)
	{
		if (LevelPreviewCanvas != null)
		{
			e0N2oMoQ9Z();
		}
	}

	[CompilerGenerated]
	private void vFHfloGc8K(object? sender, DataGridCellEditEndingEventArgs e)
	{
		if (GridPreviewCanvas != null)
		{
			zVN2ENBf1F();
		}
	}

	[CompilerGenerated]
	private void JtSfMwV8JO(object? sender, DataGridCellEditEndingEventArgs e)
	{
		if (GridPreviewCanvas != null)
		{
			zVN2ENBf1F();
		}
	}

	[CompilerGenerated]
	private void M2Uf9DqUBC(object? sender, DataGridCellEditEndingEventArgs e)
	{
		D1E21kS1vM();
		if (LevelPreviewCanvas != null)
		{
			e0N2oMoQ9Z();
		}
	}

	[CompilerGenerated]
	private void vTrfxMLB2q(object? sender, PropertyChangedEventArgs e)
	{
		if (!(e.PropertyName == "Elevation") && !(e.PropertyName == "Distance") && !(e.PropertyName == "Name"))
		{
			return;
		}
		try
		{
			D1E21kS1vM();
			if (LevelPreviewCanvas != null)
			{
				e0N2oMoQ9Z();
			}
		}
		catch (Exception ex)
		{
			Log("ERROR in AddLevel PropertyChanged: " + ex.Message);
		}
	}

	internal static bool p27HKMh1WgGJYVPPtf2s()
	{
		return vIIlPPh1SHXPXmdLd7Lv == null;
	}
}

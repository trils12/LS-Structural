using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel.Views;

public partial class TownhouseWorkspaceWindow : BaseWindow, IComponentConnector
{
	private string GGQlXNY5nOv = string.Empty;

	private DateTime IC6lXcYVSTO = DateTime.MinValue;

	private bool CM3lXTO1K5W;

	internal static object QdkHvNQrUmhbhdr2LZ1c;

	private TownhouseWorkspaceViewModel ViewModel => (TownhouseWorkspaceViewModel)DataContext;

	public TownhouseWorkspaceWindow(TownhouseWorkspaceViewModel? segzxflXE8DpRxa9Iyw9_0 = null)
	{
		DataContext = segzxflXE8DpRxa9Iyw9_0 ?? new TownhouseWorkspaceViewModel();
		InitializeComponent();
		Loaded += (object sender, RoutedEventArgs e) =>
		{
			if (CanvasHost != null)
			{
				CanvasHost.Element3DSelected += (object? obj, ElementClickedEventArgs elementClickedEventArgs_0) =>
				{
					ViewModel.cWUlf2rautK(elementClickedEventArgs_0.ElementId, elementClickedEventArgs_0.IsExtended);
				};
				CanvasHost.Elements3DSelected += (object? obj, ElementsSelectedEventArgs elementsSelectedEventArgs_0) =>
				{
					ViewModel.C4ElffZBn23(elementsSelectedEventArgs_0.ElementIds, elementsSelectedEventArgs_0.IsExtended);
				};
				CanvasHost.CadEntityHovered += (object? object_2, CadEntity? cadEntity_0) =>
				{
					ViewModel.HoveredCadEntity = cadEntity_0;
				};
				CanvasHost.CadEntitySelected += (object? object_2, CadEntity? cadEntity_0) =>
				{
					ViewModel.SelectedCadEntity = cadEntity_0;
				};
			}
		};
	}

	private void CanvasHost_PointerPressed(object? sender, CanvasPointerEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		ViewModel.ykml0TEH64Q(e, (Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2);
	}

	private void CanvasHost_PointerMoved(object? sender, CanvasPointerEventArgs e)
	{
		ViewModel.kHkl0PT3E3N(e);
	}

	private void CanvasHost_OperationFinishRequested(object? sender, EventArgs e)
	{
		ViewModel.s2Wl0JAN5y8();
	}

	private void CanvasHost_SelectionBoxCompleted(object? sender, SelectionRectangleEventArgs e)
	{
		ViewModel.GIbl03g4XG9(e);
	}

	private void CanvasHost_GripMoveCompleted(object? sender, VertexDragEventArgs e)
	{
		ViewModel.V8Sl0ZNDq48(e);
	}

	private void MnAlXiFyYTC(object sender, RoutedEventArgs e)
	{
		CanvasHost.nZZlKWLRRGO();
	}

	private void GrwlXeae9vw(object sender, RoutedEventArgs e)
	{
		CanvasHost.ZoomIn();
	}

	private void MFAlXlfbApZ(object sender, RoutedEventArgs e)
	{
		CanvasHost.ZoomOut();
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Invalid comparison between Unknown and I4
		//IL_0366: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Invalid comparison between Unknown and I4
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_037d: Invalid comparison between Unknown and I4
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Invalid comparison between Unknown and I4
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Invalid comparison between Unknown and I4
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Invalid comparison between Unknown and I4
		//IL_073c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0743: Invalid comparison between Unknown and I4
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Invalid comparison between Unknown and I4
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Invalid comparison between Unknown and I4
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Invalid comparison between Unknown and I4
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Invalid comparison between Unknown and I4
		//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Invalid comparison between Unknown and I4
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Invalid comparison between Unknown and I4
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Invalid comparison between Unknown and I4
		//IL_072a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0731: Invalid comparison between Unknown and I4
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Invalid comparison between Unknown and I4
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Invalid comparison between Unknown and I4
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Invalid comparison between Unknown and I4
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Invalid comparison between Unknown and I4
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Invalid comparison between Unknown and I4
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Invalid comparison between Unknown and I4
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Invalid comparison between Unknown and I4
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Invalid comparison between Unknown and I4
		//IL_085f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0866: Invalid comparison between Unknown and I4
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		if (e.OriginalSource is TextBox || e.OriginalSource is PasswordBox)
		{
			return;
		}
		if ((Keyboard.Modifiers & (ModifierKeys)2) == (ModifierKeys)2 && (int)e.Key == 69 && ViewModel.UndoCommand.CanExecute(null))
		{
			ViewModel.UndoCommand.Execute(null);
			e.Handled = true;
		}
		else if ((Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2 || (int)e.Key != 68 || !ViewModel.RedoCommand.CanExecute(null))
		{
			if ((Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2 || (int)e.Key != 62)
			{
				if ((Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2 || (int)e.Key != 58)
				{
					if ((int)e.Key != 6)
					{
						if ((int)e.Key != 32 || !ViewModel.DeleteSelectionCommand.CanExecute(null))
						{
							if ((Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2 || (int)e.Key != 47 || !ViewModel.DuplicateSelectionCommand.CanExecute(null))
							{
								if ((Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2 || (int)e.Key != 46 || !ViewModel.CopySelectionCommand.CanExecute(null))
								{
									if ((Keyboard.Modifiers & (ModifierKeys)2) != (ModifierKeys)2 || (int)e.Key != 65 || !ViewModel.PasteSelectionCommand.CanExecute(null))
									{
										if ((int)e.Key == 13)
										{
											GGQlXNY5nOv = string.Empty;
											if (ViewModel.IsSelectionTool)
											{
												if (ViewModel.ClearSelectionCommand.CanExecute(null))
												{
													ViewModel.ClearSelectionCommand.Execute(null);
												}
											}
											else
											{
												ViewModel.Ok2l0Du9iBj();
											}
											e.Handled = true;
										}
										else if ((int)e.Key != 19 || !ViewModel.NextLevelCommand.CanExecute(null))
										{
											if ((int)e.Key != 20 || !ViewModel.PreviousLevelCommand.CanExecute(null))
											{
												if ((int)e.Key == 18)
												{
													if (ViewModel.IsColumnTool && ViewModel.ToggleColumnAnchorCommand.CanExecute(null))
													{
														ViewModel.ToggleColumnAnchorCommand.Execute(null);
														e.Handled = true;
														return;
													}
													if (ViewModel.IsBeamOrWallTool && ViewModel.ToggleBeamAlignmentCommand.CanExecute(null))
													{
														ViewModel.ToggleBeamAlignmentCommand.Execute(null);
														e.Handled = true;
														return;
													}
												}
												if ((int)e.Key == 3)
												{
													if (ViewModel.IsColumnTool && ViewModel.RotateColumnCommand.CanExecute(null))
													{
														ViewModel.RotateColumnCommand.Execute(null);
														e.Handled = true;
														return;
													}
													if (ViewModel.IsBeamOrWallTool && ViewModel.ToggleBeamAlignmentCommand.CanExecute(null))
													{
														ViewModel.ToggleBeamAlignmentCommand.Execute(null);
														e.Handled = true;
														return;
													}
												}
												if ((int)e.Key != 60 || !ViewModel.IsBeamTool || !ViewModel.ToggleBeamDrawModeCommand.CanExecute(null))
												{
													if ((int)e.Key != 92 || !ViewModel.ToggleSnapCommand.CanExecute(null))
													{
														if ((int)e.Key != 97 || !ViewModel.ToggleOrthoCommand.CanExecute(null))
														{
															if ((int)Keyboard.Modifiers != 0 || (int)e.Key < 44 || (int)e.Key > 69)
															{
																return;
															}
															string text = ((object)e.Key/*cast due to constrained. prefix*/).ToString().ToUpperInvariant();
															DateTime utcNow = DateTime.UtcNow;
															if (!((utcNow - IC6lXcYVSTO).TotalMilliseconds > 800.0))
															{
																GGQlXNY5nOv += text;
															}
															else
															{
																GGQlXNY5nOv = text;
															}
															IC6lXcYVSTO = utcNow;
															if (!(GGQlXNY5nOv == "MV") && !(GGQlXNY5nOv == "M"))
															{
																if (GGQlXNY5nOv == "CO" || GGQlXNY5nOv == "CC" || GGQlXNY5nOv == "C")
																{
																	ViewModel.ActivateCopyToolCommand.Execute(null);
																	GGQlXNY5nOv = string.Empty;
																	e.Handled = true;
																}
																else if (!(GGQlXNY5nOv == "AL") && !(GGQlXNY5nOv == "A"))
																{
																	if (GGQlXNY5nOv == "OF" || GGQlXNY5nOv == "O")
																	{
																		ViewModel.ActivateOffsetToolCommand.Execute(null);
																		GGQlXNY5nOv = string.Empty;
																		e.Handled = true;
																	}
																	else if (!(GGQlXNY5nOv == "TR") && !(GGQlXNY5nOv == "T"))
																	{
																		if (GGQlXNY5nOv == "EX" || GGQlXNY5nOv == "E")
																		{
																			ViewModel.ActivateExtendToolCommand.Execute(null);
																			GGQlXNY5nOv = string.Empty;
																			e.Handled = true;
																		}
																		else if (GGQlXNY5nOv == "DI" || GGQlXNY5nOv == "DIM")
																		{
																			ViewModel.ActivateMeasureToolCommand.Execute(null);
																			GGQlXNY5nOv = string.Empty;
																			e.Handled = true;
																		}
																		else if (GGQlXNY5nOv == "CS")
																		{
																			ViewModel.CreateSimilarCommand.Execute(null);
																			GGQlXNY5nOv = string.Empty;
																			e.Handled = true;
																		}
																	}
																	else
																	{
																		ViewModel.ActivateTrimExtendToolCommand.Execute(null);
																		GGQlXNY5nOv = string.Empty;
																		e.Handled = true;
																	}
																}
																else
																{
																	ViewModel.ActivateAlignToolCommand.Execute(null);
																	GGQlXNY5nOv = string.Empty;
																	e.Handled = true;
																}
															}
															else
															{
																ViewModel.ActivateMoveToolCommand.Execute(null);
																GGQlXNY5nOv = string.Empty;
																e.Handled = true;
															}
														}
														else
														{
															ViewModel.ToggleOrthoCommand.Execute(null);
															e.Handled = true;
														}
													}
													else
													{
														ViewModel.ToggleSnapCommand.Execute(null);
														e.Handled = true;
													}
												}
												else
												{
													ViewModel.ToggleBeamDrawModeCommand.Execute(null);
													e.Handled = true;
												}
											}
											else
											{
												ViewModel.PreviousLevelCommand.Execute(null);
												e.Handled = true;
											}
										}
										else
										{
											ViewModel.NextLevelCommand.Execute(null);
											e.Handled = true;
										}
									}
									else
									{
										ViewModel.PasteSelectionCommand.Execute(null);
										e.Handled = true;
									}
								}
								else
								{
									ViewModel.CopySelectionCommand.Execute(null);
									e.Handled = true;
								}
							}
							else
							{
								ViewModel.DuplicateSelectionCommand.Execute(null);
								e.Handled = true;
							}
						}
						else
						{
							ViewModel.DeleteSelectionCommand.Execute(null);
							e.Handled = true;
						}
					}
					else
					{
						ViewModel.s2Wl0JAN5y8();
						e.Handled = true;
					}
				}
				else
				{
					ViewModel.OpenDraftCommand.Execute(null);
					e.Handled = true;
				}
			}
			else
			{
				if ((Keyboard.Modifiers & (ModifierKeys)4) != (ModifierKeys)4)
				{
					ViewModel.SaveDraftCommand.Execute(null);
				}
				else
				{
					ViewModel.SaveDraftAsCommand.Execute(null);
				}
				e.Handled = true;
			}
		}
		else
		{
			ViewModel.RedoCommand.Execute(null);
			e.Handled = true;
		}
	}

	protected override void OnClosed(EventArgs e)
	{
		base.OnClosed(e);
		try
		{
			ViewModel?.vxAl0M20tOD();
		}
		catch
		{
		}
	}


	[CompilerGenerated]
	private void yjglXMpH8Zo(object sender, RoutedEventArgs e)
	{
		if (CanvasHost != null)
		{
			CanvasHost.Element3DSelected += (object? obj, ElementClickedEventArgs elementClickedEventArgs_0) =>
			{
				ViewModel.cWUlf2rautK(elementClickedEventArgs_0.ElementId, elementClickedEventArgs_0.IsExtended);
			};
			CanvasHost.Elements3DSelected += (object? obj, ElementsSelectedEventArgs elementsSelectedEventArgs_0) =>
			{
				ViewModel.C4ElffZBn23(elementsSelectedEventArgs_0.ElementIds, elementsSelectedEventArgs_0.IsExtended);
			};
			CanvasHost.CadEntityHovered += (object? object_2, CadEntity? cadEntity_0) =>
			{
				ViewModel.HoveredCadEntity = cadEntity_0;
			};
			CanvasHost.CadEntitySelected += (object? object_2, CadEntity? cadEntity_0) =>
			{
				ViewModel.SelectedCadEntity = cadEntity_0;
			};
		}
	}

	[CompilerGenerated]
	private void SBslX9yiITJ(object? sender, ElementClickedEventArgs elementClickedEventArgs_0)
	{
		ViewModel.cWUlf2rautK(elementClickedEventArgs_0.ElementId, elementClickedEventArgs_0.IsExtended);
	}

	[CompilerGenerated]
	private void z0plXxrEbQ9(object? sender, ElementsSelectedEventArgs elementsSelectedEventArgs_0)
	{
		ViewModel.C4ElffZBn23(elementsSelectedEventArgs_0.ElementIds, elementsSelectedEventArgs_0.IsExtended);
	}

	[CompilerGenerated]
	private void VkFlXm6meoi(object? object_2, CadEntity? cadEntity_0)
	{
		ViewModel.HoveredCadEntity = cadEntity_0;
	}

	[CompilerGenerated]
	private void VkulXjqUMcp(object? object_2, CadEntity? cadEntity_0)
	{
		ViewModel.SelectedCadEntity = cadEntity_0;
	}

	internal static bool Vke4wJQrLAAWLeO78Xyn()
	{
		return QdkHvNQrUmhbhdr2LZ1c == null;
	}
}

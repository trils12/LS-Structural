using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.UI.Core;

namespace HtStructural.Addin.Features.Modeling.AutocadModel.CadToRevit;

public partial class CadToRevitWindow : BaseWindow, IComponentConnector
{
	private readonly CadToRevitViewModel BoTcwgo2Br7;

	private readonly CadToRevitHandler MGrcwa6IYc4;

	private readonly ExternalEvent uwGcwKujyIp;

	private bool vfrcwETtlF6;

	private bool Mb4cw4AlqNs;

	internal static object QacyUrrVS7GB0S8tlFfq;

	public CadToRevitWindow(CadToRevitViewModel cadToRevitViewModel_1)
	{
		InitializeComponent();
		BoTcwgo2Br7 = cadToRevitViewModel_1;
		DataContext = BoTcwgo2Br7;
		MGrcwa6IYc4 = new CadToRevitHandler(this, BoTcwgo2Br7);
		uwGcwKujyIp = ExternalEvent.Create(MGrcwa6IYc4);
	}

	private void FWWcwfc46Eq(object sender, RoutedEventArgs e)
	{
		if (!vfrcwETtlF6)
		{
			we5cw7YgoKY("Select a Base Point in Revit Model...");
			CadToRevitPayload item = new CadToRevitPayload
			{
				Mode = CadToRevitMode.SyncRevitOrigin
			};
			MGrcwa6IYc4.PayloadQueue.Enqueue(item);
			uwGcwKujyIp.Raise();
		}
	}

	private async void DFgcwIT5QNu(object sender, RoutedEventArgs e)
	{
		if (vfrcwETtlF6)
		{
			return;
		}
		vfrcwETtlF6 = true;
		we5cw7YgoKY("Đang liên kết AutoCAD...");
		await Task.Run(() =>
		{
			using AutoCadTracer autoCadTracer = new AutoCadTracer();
			if (!autoCadTracer.UtOcGoZT7Gn())
			{
				we5cw7YgoKY("Error: Không thể kết nối AutoCAD.");
				vfrcwETtlF6 = false;
			}
			else
			{
				we5cw7YgoKY("AutoCAD Linked. Pick AutoCAD Base Point (Press ESC to cancel).");
				if (!autoCadTracer.D5FcGkPM87I(out var rmmGFdmNoU9))
				{
					we5cw7YgoKY("Đã hủy quá trình dóng lưới/chọn gốc.");
				}
				else
				{
					new CadToRevitPayload().Mode = CadToRevitMode.SyncRevitOrigin;
					((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
					{
						BoTcwgo2Br7.CadBasePointValue = rmmGFdmNoU9;
						BoTcwgo2Br7.CadBasePointStr = $"X: {rmmGFdmNoU9[0]:F1}, Y: {rmmGFdmNoU9[1]:F1} (mm)";
					}));
					we5cw7YgoKY("Đã kết nối gốc AutoCAD.");
				}
			}
		});
		vfrcwETtlF6 = false;
	}

	private async void g9Kcwyo7JqA(object sender, RoutedEventArgs e)
	{
		if (vfrcwETtlF6 || BoTcwgo2Br7.SelectedColumnType == null || BoTcwgo2Br7.SelectedBaseLevel == null || BoTcwgo2Br7.SelectedTopLevel == null)
		{
			return;
		}
		vfrcwETtlF6 = true;
		Button obj = sender as Button;
		string text;
		if (obj != null)
		{
			object tag = obj.Tag;
			if (tag != null)
			{
				text = tag.ToString();
				if (text != null)
				{
					goto IL_00ac;
				}
			}
		}
		text = "PickCorners";
		goto IL_00ac;
		IL_00ac:
		if (!Enum.TryParse<ColumnTraceMode>(text, out var jsEGYVIEouU))
		{
			jsEGYVIEouU = ColumnTraceMode.PickCorners;
		}
		FamilySymbol P0EGYsOOxZ8 = BoTcwgo2Br7.SelectedColumnType;
		ElementId DZeGYHxWMIl = BoTcwgo2Br7.SelectedBaseLevel.Id;
		ElementId A4rGYUt98yx = BoTcwgo2Br7.SelectedTopLevel?.Id;
		double jJMGYn58KCV = BoTcwgo2Br7.FeedbackLineWidth;
		we5cw7YgoKY($"Đang kết nối AutoCAD... Chế độ: {jsEGYVIEouU}");
		await Task.Run(() =>
		{
			using AutoCadTracer autoCadTracer = new AutoCadTracer();
			if (!autoCadTracer.UtOcGoZT7Gn())
			{
				we5cw7YgoKY("Error: Khong the ket noi AutoCAD.");
				vfrcwETtlF6 = false;
				return;
			}
			we5cw7YgoKY($"AutoCAD đã mở mở. Mode: {jsEGYVIEouU} (Nhấn ESC để hủy).");
			double num = ((!BoTcwgo2Br7.EnableAutoTagging) ? 0.0 : BoTcwgo2Br7.TagTextHeight);
			FamilySymbol selectedColumnType = BoTcwgo2Br7.SelectedColumnType;
			object obj2;
			if (selectedColumnType != null)
			{
				obj2 = selectedColumnType.Name;
				if (obj2 != null)
				{
					goto IL_00be;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "Column";
			goto IL_00be;
			IL_00be:
			string string_ = (string)obj2;
			while (true)
			{
				if (jsEGYVIEouU != ColumnTraceMode.PickCorners)
				{
					List<double[][]> list = autoCadTracer.S00chn0eyr8(jsEGYVIEouU, 6, jJMGYn58KCV, string_, num);
					if (list.Count == 0)
					{
						break;
					}
					foreach (double[][] item3 in list)
					{
						CadToRevitPayload item = new CadToRevitPayload
						{
							Mode = CadToRevitMode.Column,
							Points = new List<double[]>
							{
								item3[0],
								item3[1]
							},
							ColumnType = P0EGYsOOxZ8,
							LevelBotId = DZeGYHxWMIl,
							LevelTopId = A4rGYUt98yx
						};
						MGrcwa6IYc4.PayloadQueue.Enqueue(item);
						uwGcwKujyIp.Raise();
					}
				}
				else
				{
					double[] double_ = null;
					double[] double_2 = null;
					if (!autoCadTracer.j29cGAVhNf4(out double_, out double_2, 6, jJMGYn58KCV, string_, num))
					{
						break;
					}
					CadToRevitPayload item2 = new CadToRevitPayload
					{
						Mode = CadToRevitMode.Column,
						Points = new List<double[]> { double_, double_2 },
						ColumnType = P0EGYsOOxZ8,
						LevelBotId = DZeGYHxWMIl,
						LevelTopId = A4rGYUt98yx
					};
					MGrcwa6IYc4.PayloadQueue.Enqueue(item2);
					uwGcwKujyIp.Raise();
				}
			}
		});
		vfrcwETtlF6 = false;
		we5cw7YgoKY("Đã hoàn tất dóng hình/chọn.");
	}

	private async void HB7cwSyWh2y(object sender, RoutedEventArgs e)
	{
		if (vfrcwETtlF6 || BoTcwgo2Br7.SelectedPileType == null || BoTcwgo2Br7.SelectedBaseLevel == null)
		{
			return;
		}
		vfrcwETtlF6 = true;
		Button obj = sender as Button;
		string text;
		if (obj != null)
		{
			object tag = obj.Tag;
			if (tag != null)
			{
				text = tag.ToString();
				if (text != null)
				{
					goto IL_00a1;
				}
			}
		}
		text = "PickBlock";
		goto IL_00a1;
		IL_00a1:
		if (!Enum.TryParse<PileTraceMode>(text, out var OK9GYiqMupi))
		{
			OK9GYiqMupi = PileTraceMode.PickBlock;
		}
		FamilySymbol UdBGYlEDD7c = BoTcwgo2Br7.SelectedPileType;
		ElementId D9qGYM9Hb6R = BoTcwgo2Br7.SelectedBaseLevel.Id;
		double puiGYe4yyTc = BoTcwgo2Br7.FeedbackLineWidth;
		we5cw7YgoKY($"Đang kết nối AutoCAD... Chế độ cọc: {OK9GYiqMupi}");
		await Task.Run(() =>
		{
			using AutoCadTracer autoCadTracer = new AutoCadTracer();
			if (!autoCadTracer.UtOcGoZT7Gn())
			{
				we5cw7YgoKY("Error: Không thể kết nối AutoCAD.");
				vfrcwETtlF6 = false;
				return;
			}
			we5cw7YgoKY($"AutoCAD đã mở. Mode cọc: {OK9GYiqMupi} (Nhấn ESC để hủy).");
			double double_ = ((!BoTcwgo2Br7.EnableAutoTagging) ? 0.0 : BoTcwgo2Br7.TagTextHeight);
			FamilySymbol selectedPileType = BoTcwgo2Br7.SelectedPileType;
			object obj2;
			if (selectedPileType == null)
			{
				obj2 = null;
			}
			else
			{
				obj2 = selectedPileType.Name;
				if (obj2 != null)
				{
					goto IL_0099;
				}
			}
			obj2 = "Pile";
			goto IL_0099;
			IL_0099:
			string string_ = (string)obj2;
			while (true)
			{
				List<CadPileData> list = autoCadTracer.s2Kchs2r3ip(OK9GYiqMupi, 1, puiGYe4yyTc, string_, double_);
				if (list == null || list.Count == 0)
				{
					break;
				}
				CadToRevitPayload item = new CadToRevitPayload
				{
					Mode = CadToRevitMode.Pile,
					Piles = list,
					PileType = UdBGYlEDD7c,
					LevelBotId = D9qGYM9Hb6R
				};
				MGrcwa6IYc4.PayloadQueue.Enqueue(item);
				uwGcwKujyIp.Raise();
			}
		});
		vfrcwETtlF6 = false;
		we5cw7YgoKY("Đã hoàn tất dóng cọc từ CAD.");
	}

	private async void YBGcwWHCCqi(object sender, RoutedEventArgs e)
	{
		if (vfrcwETtlF6 || BoTcwgo2Br7.SelectedBeamType == null || BoTcwgo2Br7.SelectedBaseLevel == null)
		{
			return;
		}
		string WhOGYNFfNnG = "Center";
		if (sender is Button { Tag: not null } button)
		{
			WhOGYNFfNnG = button.Tag.ToString();
		}
		vfrcwETtlF6 = true;
		FamilySymbol YUZGYmuVD3P = BoTcwgo2Br7.SelectedBeamType;
		ElementId XLiGYjA4vL1 = BoTcwgo2Br7.SelectedBaseLevel.Id;
		_ = BoTcwgo2Br7.FeedbackLineWidth;
		we5cw7YgoKY("Đang liên kết AutoCAD...");
		await Task.Run(() =>
		{
			using AutoCadTracer autoCadTracer = new AutoCadTracer();
			if (!autoCadTracer.UtOcGoZT7Gn())
			{
				we5cw7YgoKY("Error: Không thể kết nối AutoCAD.");
				vfrcwETtlF6 = false;
				return;
			}
			double feedbackLineWidth = BoTcwgo2Br7.FeedbackLineWidth;
			double double_ = ((!BoTcwgo2Br7.EnableAutoTagging) ? 0.0 : BoTcwgo2Br7.TagTextHeight);
			FamilySymbol selectedBeamType = BoTcwgo2Br7.SelectedBeamType;
			object obj;
			if (selectedBeamType != null)
			{
				obj = selectedBeamType.Name;
				if (obj != null)
				{
					goto IL_008d;
				}
			}
			else
			{
				obj = null;
			}
			obj = "Beam";
			goto IL_008d;
			IL_008d:
			string string_ = (string)obj;
			we5cw7YgoKY("AutoCAD đã kết nối. Nhấn chọn điểm đầu cuối để vẽ Dầm (Nhấn ESC để dừng).");
			double[] double_2;
			double[] double_3;
			while (autoCadTracer.lyicGFgONLP(out double_2, out double_3, 4, feedbackLineWidth, string_, double_))
			{
				CadToRevitPayload item = new CadToRevitPayload
				{
					Mode = CadToRevitMode.Beam,
					Points = new List<double[]> { double_2, double_3 },
					BeamType = YUZGYmuVD3P,
					LevelId = XLiGYjA4vL1,
					JustificationInput = WhOGYNFfNnG
				};
				MGrcwa6IYc4.PayloadQueue.Enqueue(item);
				uwGcwKujyIp.Raise();
			}
		});
		vfrcwETtlF6 = false;
		we5cw7YgoKY("Đã hoàn tất dóng hình/chọn.");
	}

	private async void nxTcw8iT8R8(object sender, RoutedEventArgs e)
	{
		if (vfrcwETtlF6 || BoTcwgo2Br7.SelectedWallType == null || BoTcwgo2Br7.SelectedBaseLevel == null)
		{
			return;
		}
		string DCHGFqNOZB1 = "Center";
		if (sender is Button { Tag: not null } button)
		{
			DCHGFqNOZB1 = button.Tag.ToString();
		}
		vfrcwETtlF6 = true;
		WallType RsuGF1JIKS8 = BoTcwgo2Br7.SelectedWallType;
		ElementId x4UGF7u0fRU = BoTcwgo2Br7.SelectedBaseLevel.Id;
		ElementId HsUGFOc4hfu = BoTcwgo2Br7.SelectedTopLevel?.Id;
		we5cw7YgoKY("Đang liên kết AutoCAD...");
		await Task.Run(() =>
		{
			using AutoCadTracer autoCadTracer = new AutoCadTracer();
			if (!autoCadTracer.UtOcGoZT7Gn())
			{
				we5cw7YgoKY("Error: Không thể kết nối AutoCAD.");
				vfrcwETtlF6 = false;
				return;
			}
			double feedbackLineWidth = BoTcwgo2Br7.FeedbackLineWidth;
			double double_ = (BoTcwgo2Br7.EnableAutoTagging ? BoTcwgo2Br7.TagTextHeight : 0.0);
			WallType selectedWallType = BoTcwgo2Br7.SelectedWallType;
			object obj;
			if (selectedWallType == null)
			{
				obj = null;
			}
			else
			{
				obj = selectedWallType.Name;
				if (obj != null)
				{
					goto IL_007d;
				}
			}
			obj = "Wall";
			goto IL_007d;
			IL_007d:
			string string_ = (string)obj;
			we5cw7YgoKY("AutoCAD đã kết nối. Nhấn chọn điểm đầu cuối để vẽ Vách (Nhấn ESC để dừng).");
			double[] double_2;
			double[] double_3;
			while (autoCadTracer.lyicGFgONLP(out double_2, out double_3, 1, feedbackLineWidth, string_, double_))
			{
				CadToRevitPayload item = new CadToRevitPayload
				{
					Mode = CadToRevitMode.Wall,
					Points = new List<double[]> { double_2, double_3 },
					WallType = RsuGF1JIKS8,
					LevelId = x4UGF7u0fRU,
					LevelTopId = HsUGFOc4hfu,
					JustificationInput = DCHGFqNOZB1
				};
				MGrcwa6IYc4.PayloadQueue.Enqueue(item);
				uwGcwKujyIp.Raise();
			}
		});
		vfrcwETtlF6 = false;
		we5cw7YgoKY("Đã hoàn tất dóng hình/chọn.");
	}

	private async void Aaccw5DRMgj(object sender, RoutedEventArgs e)
	{
		if (vfrcwETtlF6 || BoTcwgo2Br7.SelectedFloorType == null || BoTcwgo2Br7.SelectedBaseLevel == null)
		{
			return;
		}
		vfrcwETtlF6 = true;
		Button obj = sender as Button;
		string text;
		if (obj != null)
		{
			object tag = obj.Tag;
			if (tag != null)
			{
				text = tag.ToString();
				if (text != null)
				{
					goto IL_007d;
				}
			}
		}
		text = "PickPolygonPoints";
		goto IL_007d;
		IL_007d:
		if (!Enum.TryParse<FloorTraceMode>(text, out var nTbGFKJQIrP))
		{
			nTbGFKJQIrP = FloorTraceMode.PickPolygonPoints;
		}
		FloorType MVuGF4UmYXY = BoTcwgo2Br7.SelectedFloorType;
		ElementId vfLGFokv7nV = BoTcwgo2Br7.SelectedBaseLevel.Id;
		double nmpGFEQeKEA = BoTcwgo2Br7.FeedbackLineWidth;
		we5cw7YgoKY($"Connecting to AutoCAD... Mode: {nTbGFKJQIrP}");
		await Task.Run(() =>
		{
			using AutoCadTracer autoCadTracer = new AutoCadTracer();
			if (!autoCadTracer.UtOcGoZT7Gn())
			{
				we5cw7YgoKY("Error: Khong the ket noi AutoCAD.");
				vfrcwETtlF6 = false;
				return;
			}
			we5cw7YgoKY($"AutoCAD Linked. Mode: {nTbGFKJQIrP} (Press ESC to Finish).");
			double num = ((!BoTcwgo2Br7.EnableAutoTagging) ? 0.0 : BoTcwgo2Br7.TagTextHeight);
			FloorType selectedFloorType = BoTcwgo2Br7.SelectedFloorType;
			object obj2;
			if (selectedFloorType != null)
			{
				obj2 = selectedFloorType.Name;
				if (obj2 != null)
				{
					goto IL_00be;
				}
			}
			else
			{
				obj2 = null;
			}
			obj2 = "Floor";
			goto IL_00be;
			IL_00be:
			string string_ = (string)obj2;
			while (true)
			{
				if (nTbGFKJQIrP != FloorTraceMode.PickClosedPolyline)
				{
					if (nTbGFKJQIrP == FloorTraceMode.PickBlock || nTbGFKJQIrP == FloorTraceMode.PickHatch)
					{
						ColumnTraceMode columnTraceMode_ = ((nTbGFKJQIrP == FloorTraceMode.PickBlock) ? ColumnTraceMode.PickBlock : ColumnTraceMode.PickHatch);
						List<double[][]> list = autoCadTracer.S00chn0eyr8(columnTraceMode_, 3, nmpGFEQeKEA, string_, num);
						if (list == null || list.Count == 0)
						{
							break;
						}
						foreach (double[][] item4 in list)
						{
							double[] array = item4[0];
							double[] array2 = item4[1];
							List<double[]> points = new List<double[]>
							{
								array,
								new double[3]
								{
									array2[0],
									array[1],
									0.0
								},
								array2,
								new double[3]
								{
									array[0],
									array2[1],
									0.0
								}
							};
							CadToRevitPayload item = new CadToRevitPayload
							{
								Mode = CadToRevitMode.Floor,
								Points = points,
								FloorType = MVuGF4UmYXY,
								LevelId = vfLGFokv7nV
							};
							MGrcwa6IYc4.PayloadQueue.Enqueue(item);
							uwGcwKujyIp.Raise();
						}
					}
					else
					{
						bool flag = false;
						List<double[]> list_ = new List<double[]>();
						double[] double_;
						double[] double_2;
						if (nTbGFKJQIrP != FloorTraceMode.PickBoxCorners)
						{
							flag = autoCadTracer.YGschVpTW7O(out list_, 3, nmpGFEQeKEA, string_, num);
						}
						else if (autoCadTracer.j29cGAVhNf4(out double_, out double_2, 3, nmpGFEQeKEA, string_, num))
						{
							flag = true;
							list_ = new List<double[]>
							{
								double_,
								new double[3]
								{
									double_2[0],
									double_[1],
									0.0
								},
								double_2,
								new double[3]
								{
									double_[0],
									double_2[1],
									0.0
								}
							};
						}
						if (!flag)
						{
							break;
						}
						CadToRevitPayload item2 = new CadToRevitPayload
						{
							Mode = CadToRevitMode.Floor,
							Points = list_,
							FloorType = MVuGF4UmYXY,
							LevelId = vfLGFokv7nV
						};
						MGrcwa6IYc4.PayloadQueue.Enqueue(item2);
						uwGcwKujyIp.Raise();
					}
				}
				else
				{
					List<List<double[]>> list2 = autoCadTracer.Q6lchHjRKJW(3, nmpGFEQeKEA, string_, num);
					if (list2 == null || list2.Count == 0)
					{
						break;
					}
					foreach (List<double[]> item5 in list2)
					{
						CadToRevitPayload item3 = new CadToRevitPayload
						{
							Mode = CadToRevitMode.Floor,
							Points = item5,
							FloorType = MVuGF4UmYXY,
							LevelId = vfLGFokv7nV
						};
						MGrcwa6IYc4.PayloadQueue.Enqueue(item3);
						uwGcwKujyIp.Raise();
					}
				}
			}
		});
		vfrcwETtlF6 = false;
		we5cw7YgoKY("Đã hoàn tất dóng hình/chọn.");
	}

	private async void gn5cwuBNyk7(object sender, RoutedEventArgs e)
	{
		if (vfrcwETtlF6)
		{
			return;
		}
		vfrcwETtlF6 = true;
		we5cw7YgoKY("Đang liên kết AutoCAD...");
		await Task.Run(() =>
		{
			using AutoCadTracer autoCadTracer = new AutoCadTracer();
			if (autoCadTracer.UtOcGoZT7Gn())
			{
				we5cw7YgoKY("AutoCAD Linked. Quét chọn HỆ LƯỚI trên AutoCAD rồi nhấn Enter/Space...");
				if (!autoCadTracer.Pp9chUqRo4n(out var list_))
				{
					we5cw7YgoKY("Không quét được hệ lưới nào hoặc đã huỷ.");
				}
				else
				{
					CadToRevitPayload item = new CadToRevitPayload
					{
						Mode = CadToRevitMode.GridSystem,
						Grids = list_
					};
					MGrcwa6IYc4.PayloadQueue.Enqueue(item);
					uwGcwKujyIp.Raise();
					we5cw7YgoKY($"Đã quét được {list_.Count} lưới trục. Đang xử lý...");
				}
			}
			else
			{
				we5cw7YgoKY("Error: Không thể kết nối AutoCAD.");
				vfrcwETtlF6 = false;
			}
		});
		vfrcwETtlF6 = false;
	}

	private void t8jcw13ox7Q(object sender, RoutedEventArgs e)
	{
		if (vfrcwETtlF6)
		{
			return;
		}
		string newBeamSize = BoTcwgo2Br7.NewBeamSize;
		if (string.IsNullOrWhiteSpace(newBeamSize) || (!newBeamSize.Contains("x") && !newBeamSize.Contains("X")))
		{
			we5cw7YgoKY("Vui lòng nhập định dạng bxh (VD: 200x400)");
			return;
		}
		string[] array = newBeamSize.Split(new char[2] { 'x', 'X' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 2 || !double.TryParse(array[0], out var result) || !double.TryParse(array[1], out var result2))
		{
			we5cw7YgoKY("Lỗi định dạng kích thước.");
			return;
		}
		if (BoTcwgo2Br7.SelectedBeamType == null)
		{
			we5cw7YgoKY("Vui lòng chọn 1 Beam Type mẫu trên danh sách (để nhân bản).");
			return;
		}
		CadToRevitPayload item = new CadToRevitPayload
		{
			Mode = CadToRevitMode.CreateBeamType,
			BeamType = BoTcwgo2Br7.SelectedBeamType,
			NewBeamSize = newBeamSize.Trim(),
			NewBeamWidth = result,
			NewBeamHeight = result2
		};
		MGrcwa6IYc4.PayloadQueue.Enqueue(item);
		uwGcwKujyIp.Raise();
	}

	public void we5cw7YgoKY(string string_0)
	{
		((DispatcherObject)this).Dispatcher.Invoke<string>((Func<string>)(() => StatusText.Text = string_0));
	}


	[CompilerGenerated]
	private void w1ncwOkoUe2()
	{
		using AutoCadTracer autoCadTracer = new AutoCadTracer();
		if (!autoCadTracer.UtOcGoZT7Gn())
		{
			we5cw7YgoKY("Error: Không thể kết nối AutoCAD.");
			vfrcwETtlF6 = false;
			return;
		}
		we5cw7YgoKY("AutoCAD Linked. Pick AutoCAD Base Point (Press ESC to cancel).");
		if (!autoCadTracer.D5FcGkPM87I(out var rmmGFdmNoU9))
		{
			we5cw7YgoKY("Đã hủy quá trình dóng lưới/chọn gốc.");
			return;
		}
		new CadToRevitPayload().Mode = CadToRevitMode.SyncRevitOrigin;
		((DispatcherObject)this).Dispatcher.Invoke((Action)(() =>
		{
			BoTcwgo2Br7.CadBasePointValue = rmmGFdmNoU9;
			BoTcwgo2Br7.CadBasePointStr = $"X: {rmmGFdmNoU9[0]:F1}, Y: {rmmGFdmNoU9[1]:F1} (mm)";
		}));
		we5cw7YgoKY("Đã kết nối gốc AutoCAD.");
	}

	[CompilerGenerated]
	private void z7UcwqyVFBo()
	{
		using AutoCadTracer autoCadTracer = new AutoCadTracer();
		if (autoCadTracer.UtOcGoZT7Gn())
		{
			we5cw7YgoKY("AutoCAD Linked. Quét chọn HỆ LƯỚI trên AutoCAD rồi nhấn Enter/Space...");
			if (!autoCadTracer.Pp9chUqRo4n(out var list_))
			{
				we5cw7YgoKY("Không quét được hệ lưới nào hoặc đã huỷ.");
				return;
			}
			CadToRevitPayload item = new CadToRevitPayload
			{
				Mode = CadToRevitMode.GridSystem,
				Grids = list_
			};
			MGrcwa6IYc4.PayloadQueue.Enqueue(item);
			uwGcwKujyIp.Raise();
			we5cw7YgoKY($"Đã quét được {list_.Count} lưới trục. Đang xử lý...");
		}
		else
		{
			we5cw7YgoKY("Error: Không thể kết nối AutoCAD.");
			vfrcwETtlF6 = false;
		}
	}

	internal static bool C0IRw1rVWksybskgKRFK()
	{
		return QacyUrrVS7GB0S8tlFfq == null;
	}
}

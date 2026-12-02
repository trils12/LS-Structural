using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using HtStructural.Addin.Features.Detailing.QuickRebarSchedule;

namespace HtStructural.Addin.Features.Setup.UpdaterManager;

public class UpdaterManagerViewModel : INotifyPropertyChanged
{
	private readonly UIApplication uAXLa3ZEND4;

	private readonly Document KU1LaZk5Vnn;

	private ObservableCollection<UpdaterInfoItem> LMsLaPCJVor = new ObservableCollection<UpdaterInfoItem>();

	private UpdaterInfoItem pOFLaRjn16r;

	private string EBhLaJSVVOp;

	private bool V6wLaDdee12;

	[CompilerGenerated]
	private readonly ICommand AO9LabdOnqc;

	[CompilerGenerated]
	private readonly ICommand Yx0LavOj0j7;

	[CompilerGenerated]
	private readonly ICommand J4MLaBji2Fm;

	[CompilerGenerated]
	private readonly ICommand TmQLaGXDT7U;

	internal static object juuQrdw7R42tMGuukBuT;

	public ObservableCollection<UpdaterInfoItem> Updaters
	{
		get
		{
			return LMsLaPCJVor;
		}
		set
		{
			LMsLaPCJVor = value;
			OnPropertyChanged("Updaters");
		}
	}

	public UpdaterInfoItem SelectedUpdater
	{
		get
		{
			return pOFLaRjn16r;
		}
		set
		{
			pOFLaRjn16r = value;
			OnPropertyChanged("SelectedUpdater");
			OnPropertyChanged("CanExecuteSelectedAction");
		}
	}

	public string StatusMessage
	{
		get
		{
			return EBhLaJSVVOp;
		}
		set
		{
			EBhLaJSVVOp = value;
			OnPropertyChanged("StatusMessage");
		}
	}

	public bool HasMandatoryWarning
	{
		get
		{
			return V6wLaDdee12;
		}
		set
		{
			V6wLaDdee12 = value;
			OnPropertyChanged("HasMandatoryWarning");
		}
	}

	public bool CanExecuteSelectedAction => SelectedUpdater != null;

	public ICommand ScanCommand
	{
		[CompilerGenerated]
		get
		{
			return AO9LabdOnqc;
		}
	}

	public ICommand FixSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return Yx0LavOj0j7;
		}
	}

	public ICommand FixAllHtCommand
	{
		[CompilerGenerated]
		get
		{
			return J4MLaBji2Fm;
		}
	}

	public ICommand RemoveSelectedCommand
	{
		[CompilerGenerated]
		get
		{
			return TmQLaGXDT7U;
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public UpdaterManagerViewModel(UIApplication uiapplication_1, Document document_1)
	{
		uAXLa3ZEND4 = uiapplication_1;
		KU1LaZk5Vnn = document_1;
		AO9LabdOnqc = new UpdaterManagerRelayCommand((object object_1) =>
		{
			XeQLaCleDZd();
		});
		Yx0LavOj0j7 = new UpdaterManagerRelayCommand((object object_1) =>
		{
			kwyLaeHun2o();
		}, (object object_1) => SelectedUpdater != null);
		J4MLaBji2Fm = new UpdaterManagerRelayCommand((object object_1) =>
		{
			NDGLaliM44g();
		});
		TmQLaGXDT7U = new UpdaterManagerRelayCommand((object object_1) =>
		{
			V1iLaMQ1wi0();
		}, (object object_1) => SelectedUpdater != null);
		XeQLaCleDZd();
	}

	public void XeQLaCleDZd()
	{
		try
		{
			Updaters.Clear();
			bool flag = false;
			IList<UpdaterInfo> registeredUpdaterInfos = UpdaterRegistry.GetRegisteredUpdaterInfos();
			if (registeredUpdaterInfos != null)
			{
				foreach (UpdaterInfo item2 in registeredUpdaterInfos)
				{
					string text = item2.UpdaterName ?? "Không tên";
					string text2 = item2.ApplicationName ?? "";
					string additionalInfo = item2.AdditionalInformation ?? "";
					bool isOptional = item2.IsOptional;
					UpdaterId id = null;
					string text3 = "";
					if (text.IndexOf("HT Quick Rebar", StringComparison.OrdinalIgnoreCase) < 0)
					{
						if (text.IndexOf("HT Structural Identity", StringComparison.OrdinalIgnoreCase) >= 0)
						{
							text3 = "8F145AC8-42A9-4E68-9A7B-D1C0F83491E2";
							id = new UpdaterId(uAXLa3ZEND4.ActiveAddInId, new Guid(text3));
						}
						else if (text.IndexOf("DimOffset", StringComparison.OrdinalIgnoreCase) < 0)
						{
							if (text.IndexOf("PileCoordinate", StringComparison.OrdinalIgnoreCase) >= 0)
							{
								text3 = "7C3F5C2D-1B4E-4F7A-9C8D-2E5F6A7B9C2D";
								id = new UpdaterId(new AddInId(new Guid("9c4202a4-86fd-4b95-9f8a-9d5aeb16f7a9")), new Guid(text3));
							}
						}
						else
						{
							text3 = "8A3F5C2D-1B4E-4F7A-9C8D-2E5F6A7B9C1D";
							id = new UpdaterId(new AddInId(new Guid("9c4202a4-86fd-4b95-9f8a-9d5aeb16f7a9")), new Guid(text3));
						}
					}
					else
					{
						text3 = "A3B5C7D9-1234-4A8E-9C7B-6F2A5B8E9D00";
						id = new UpdaterId(uAXLa3ZEND4.ActiveAddInId, new Guid(text3));
					}
					bool flag2 = gLZLaiPU9m5(text3, text);
					if (!isOptional)
					{
						flag = true;
					}
					UpdaterInfoItem item = new UpdaterInfoItem
					{
						Id = id,
						GuidString = (string.IsNullOrEmpty(text3) ? "(Bên thứ ba quản lý)" : text3),
						Name = text,
						AdditionalInfo = additionalInfo,
						ModuleName = ((!flag2) ? ((!string.IsNullOrEmpty(text2)) ? text2 : "Third-Party") : "HtStructural"),
						IsHtStructural = flag2,
						IsOptional = isOptional,
						IsRegistered = true
					};
					Updaters.Add(item);
				}
			}
			HasMandatoryWarning = flag;
			if (Updaters.Count == 0)
			{
				StatusMessage = "Không có Updater nào đang được đăng ký trong phiên làm việc Revit hiện hành.";
			}
			else if (!flag)
			{
				StatusMessage = $"Quét hoàn tất: {Updaters.Count} Updater. Tất cả đều an toàn (Optional) hoặc đã được cấu hình đúng chuẩn.";
			}
			else
			{
				StatusMessage = $"Phát hiện {Updaters.Count} Updater. CẢNH BÁO: Có Updater ở chế độ Bắt buộc (Mandatory) có thể gây cảnh báo khi Sync trên máy khác.";
			}
			if (Updaters.Count > 0 && SelectedUpdater == null)
			{
				SelectedUpdater = Updaters.FirstOrDefault((UpdaterInfoItem u) => !u.IsOptional) ?? Updaters.First();
			}
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi khi quét Updater: " + ex.Message;
		}
	}

	private bool gLZLaiPU9m5(string string_1, string string_2)
	{
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			if (string_2.StartsWith("HT ", StringComparison.Ordinal) || string_2.StartsWith("HT_", StringComparison.Ordinal))
			{
				return true;
			}
			if (!string_2.StartsWith("HT Structural", StringComparison.OrdinalIgnoreCase))
			{
				if (string_1.Equals("A3B5C7D9-1234-4A8E-9C7B-6F2A5B8E9D00", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				if (string_1.Equals("8F145AC8-42A9-4E68-9A7B-D1C0F83491E2", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				if (string_1.Equals("8A3F5C2D-1B4E-4F7A-9C8D-2E5F6A7B9C1D", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				if (string_1.Equals("7C3F5C2D-1B4E-4F7A-9C8D-2E5F6A7B9C2D", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void kwyLaeHun2o()
	{
		if (SelectedUpdater == null)
		{
			return;
		}
		try
		{
			if (!SelectedUpdater.GuidString.Equals("A3B5C7D9-1234-4A8E-9C7B-6F2A5B8E9D00", StringComparison.OrdinalIgnoreCase) && SelectedUpdater.Name.IndexOf("HT Quick Rebar", StringComparison.OrdinalIgnoreCase) < 0)
			{
				TaskDialog.Show("Thông báo", "Updater '" + SelectedUpdater.Name + "' không cần cấu hình lại hoặc thuộc module khác.");
			}
			else
			{
				QuickRebarScheduleConfigStorage.N5aBnTRH31pC8RPqTJN2 n5aBnTRH31pC8RPqTJN = QuickRebarScheduleConfigStorage.xHXCNQDMvJW() ?? new QuickRebarScheduleConfigStorage.N5aBnTRH31pC8RPqTJN2();
				QuickRebarScheduleUpdater.qteCTgr8Qud(uAXLa3ZEND4.ActiveAddInId, n5aBnTRH31pC8RPqTJN.LapSpliceRatio, n5aBnTRH31pC8RPqTJN.wjLRHZPljqk, n5aBnTRH31pC8RPqTJN.ArQRHP2WkLo, n5aBnTRH31pC8RPqTJN.UseSegmentSumLength);
			}
			XeQLaCleDZd();
			dyXLa9qFdVN();
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi khi thiết lập: " + ex.Message;
		}
	}

	private void NDGLaliM44g()
	{
		try
		{
			QuickRebarScheduleConfigStorage.N5aBnTRH31pC8RPqTJN2 n5aBnTRH31pC8RPqTJN = QuickRebarScheduleConfigStorage.xHXCNQDMvJW() ?? new QuickRebarScheduleConfigStorage.N5aBnTRH31pC8RPqTJN2();
			QuickRebarScheduleUpdater.qteCTgr8Qud(uAXLa3ZEND4.ActiveAddInId, n5aBnTRH31pC8RPqTJN.LapSpliceRatio, n5aBnTRH31pC8RPqTJN.wjLRHZPljqk, n5aBnTRH31pC8RPqTJN.ArQRHP2WkLo, n5aBnTRH31pC8RPqTJN.UseSegmentSumLength);
			XeQLaCleDZd();
			dyXLa9qFdVN();
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi khi thiết lập tất cả: " + ex.Message;
		}
	}

	private void V1iLaMQ1wi0()
	{
		if (SelectedUpdater == null || MessageBox.Show("Bạn có chắc chắn muốn gỡ bỏ Updater '" + SelectedUpdater.Name + "' khỏi Document hiện tại không?\n\nSau khi gỡ bỏ, Updater này sẽ không còn tự động cập nhật dữ liệu trong phiên làm việc này.", "Xác nhận gỡ bỏ", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
		{
			return;
		}
		try
		{
			UpdaterId id = SelectedUpdater.Id;
			if (id == null)
			{
				StatusMessage = "Không thể tự động gỡ Updater bên thứ ba '" + SelectedUpdater.Name + "' do thiếu định danh ID từ Revit API.";
			}
			else
			{
				if (KU1LaZk5Vnn != null)
				{
					try
					{
						UpdaterRegistry.RemoveDocumentTriggers(id, KU1LaZk5Vnn);
					}
					catch
					{
					}
					try
					{
						UpdaterRegistry.UnregisterUpdater(id, KU1LaZk5Vnn);
					}
					catch
					{
					}
				}
				try
				{
					UpdaterRegistry.RemoveAllTriggers(id);
				}
				catch
				{
				}
				try
				{
					UpdaterRegistry.UnregisterUpdater(id);
				}
				catch
				{
				}
				StatusMessage = "Đã gỡ bỏ thành công Updater '" + SelectedUpdater.Name + "'.";
			}
			XeQLaCleDZd();
		}
		catch (Exception ex)
		{
			StatusMessage = "Lỗi khi gỡ bỏ: " + ex.Message;
		}
	}

	private void dyXLa9qFdVN()
	{
		StatusMessage = "Đã cập nhật trạng thái Optional = true. HÃY BẤM 'SYNCHRONIZE WITH CENTRAL' ĐỂ ĐỒNG BỘ LÊN MÁY CHỦ.";
		TaskDialog.Show("Đã cấu hình thành công", "Đã đăng ký Updater thành công với cờ Tùy chọn (isOptional = true)!\n\nBước quan trọng tiếp theo:\nVui lòng bấm 'Synchronize with Central' (hoặc Save) một lần để Revit đồng bộ cờ Optional này lên Central Model.\n\nKể từ đó, tất cả các máy khác trong nhóm dự án (dù không cài Add-in) sẽ không còn bị hiện cảnh báo nữa!");
	}

	protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[CompilerGenerated]
	private void CbfLaxk3UwB(object object_1)
	{
		XeQLaCleDZd();
	}

	[CompilerGenerated]
	private void wUYLamuZqKX(object object_1)
	{
		kwyLaeHun2o();
	}

	[CompilerGenerated]
	private bool KfGLajQ22Rc(object object_1)
	{
		return SelectedUpdater != null;
	}

	[CompilerGenerated]
	private void vjWLaNTfKRP(object object_1)
	{
		NDGLaliM44g();
	}

	[CompilerGenerated]
	private void YuDLacHp0s6(object object_1)
	{
		V1iLaMQ1wi0();
	}

	[CompilerGenerated]
	private bool XYmLaTGKfu6(object object_1)
	{
		return SelectedUpdater != null;
	}

	internal static bool W2NgZDw7JlXx9YQu3jsG()
	{
		return juuQrdw7R42tMGuukBuT == null;
	}
}

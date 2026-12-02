using System;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace HtStructural.Addin.Features.Modeling.AnalyticalModel.TinhDamTCVN;

public static class ElementIdentityHelper
{
	internal static object i5xhkpwese925AseSLS5;

	public static bool AprsP2PKcP6(Element element_0, out ElementIdentity elementIdentity_0)
	{
		elementIdentity_0 = null;
		if (element_0 == null)
		{
			return false;
		}
		try
		{
			ElementIdentitySchemaFields elementIdentitySchemaFields2 = HtSchemaRegistry.UlbsRy4BicQ();
			Entity entity = element_0.GetEntity(elementIdentitySchemaFields2.Schema);
			if (!entity.IsValid())
			{
				return false;
			}
			elementIdentity_0 = new ElementIdentity
			{
				ObjectGuid = entity.Get<Guid>(elementIdentitySchemaFields2.ObjectGuidField),
				ParentGuid = entity.Get<Guid>(elementIdentitySchemaFields2.ParentGuidField),
				DataVersion = entity.Get<int>(elementIdentitySchemaFields2.DataVersionField),
				SourceModule = (entity.Get<string>(elementIdentitySchemaFields2.SourceModuleField) ?? string.Empty),
				Status = (entity.Get<string>(elementIdentitySchemaFields2.StatusField) ?? string.Empty),
				CreatedEpoch = entity.Get<long>(elementIdentitySchemaFields2.CreatedEpochField),
				ModifiedEpoch = entity.Get<long>(elementIdentitySchemaFields2.ModifiedEpochField)
			};
			return elementIdentity_0.ObjectGuid != Guid.Empty;
		}
		catch
		{
			return false;
		}
	}

	public static ElementIdentity nncsPf1pdYF(Element element_0, string string_0 = "Core")
	{
		if (element_0 == null)
		{
			throw new ArgumentNullException("element");
		}
		if (AprsP2PKcP6(element_0, out var aPkkpnsPbpj40fRfhVTm_))
		{
			return aPkkpnsPbpj40fRfhVTm_;
		}
		ElementIdentity elementIdentity2 = new ElementIdentity
		{
			ObjectGuid = Guid.NewGuid(),
			ParentGuid = Guid.Empty,
			DataVersion = 1,
			SourceModule = string_0,
			Status = "Draft",
			CreatedEpoch = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
			ModifiedEpoch = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
		};
		tOxsPI37Brl(element_0, elementIdentity2);
		return elementIdentity2;
	}

	public static void tOxsPI37Brl(Element element_0, ElementIdentity elementIdentity_0)
	{
		if (element_0 != null)
		{
			if (elementIdentity_0 == null)
			{
				throw new ArgumentNullException("identity");
			}
			ElementIdentitySchemaFields elementIdentitySchemaFields2 = HtSchemaRegistry.UlbsRy4BicQ();
			Entity entity = new Entity(elementIdentitySchemaFields2.Schema);
			entity.Set(elementIdentitySchemaFields2.ObjectGuidField, elementIdentity_0.ObjectGuid);
			entity.Set(elementIdentitySchemaFields2.ParentGuidField, elementIdentity_0.ParentGuid);
			entity.Set(elementIdentitySchemaFields2.DataVersionField, elementIdentity_0.DataVersion);
			entity.Set(elementIdentitySchemaFields2.SourceModuleField, elementIdentity_0.SourceModule ?? "Core");
			entity.Set(elementIdentitySchemaFields2.StatusField, elementIdentity_0.Status ?? "Draft");
			entity.Set(elementIdentitySchemaFields2.CreatedEpochField, elementIdentity_0.CreatedEpoch);
			entity.Set(elementIdentitySchemaFields2.ModifiedEpochField, DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
			element_0.SetEntity(entity);
			return;
		}
		throw new ArgumentNullException("element");
	}

	public static void HADsPyraZpy(Element element_0, string string_0 = "Core", Guid? nullable_0 = null)
	{
		if (element_0 != null)
		{
			Guid guid = nullable_0 ?? Guid.Empty;
			if (guid == Guid.Empty && AprsP2PKcP6(element_0, out var aPkkpnsPbpj40fRfhVTm_))
			{
				guid = aPkkpnsPbpj40fRfhVTm_.ObjectGuid;
			}
			ElementIdentity elementIdentity_2 = new ElementIdentity
			{
				ObjectGuid = Guid.NewGuid(),
				ParentGuid = guid,
				DataVersion = 1,
				SourceModule = string_0,
				Status = "Unsynced",
				CreatedEpoch = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),
				ModifiedEpoch = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
			};
			tOxsPI37Brl(element_0, elementIdentity_2);
		}
	}

	internal static bool l6F2s7weHf7GT7FyJvyx()
	{
		return i5xhkpwese925AseSLS5 == null;
	}
}

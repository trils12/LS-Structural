using System;
using System.Runtime.CompilerServices;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public readonly struct DraftProjectId : IEquatable<DraftProjectId>
{
	public static readonly DraftProjectId dZdlqjZYXUe;

	[CompilerGenerated]
	private readonly Guid qnklqNUkgT2;

	private static object QtsRNfQrdWSAEFvrEM6y;

	public Guid Value
	{
		[CompilerGenerated]
		get
		{
			return qnklqNUkgT2;
		}
	}

	public bool IsEmpty => Value == Guid.Empty;

	public DraftProjectId(Guid guid_1)
	{
		if (!(guid_1 != Guid.Empty))
		{
			throw new ArgumentException("Project ID khong duoc rong.", "value");
		}
		qnklqNUkgT2 = guid_1;
	}

	public static DraftProjectId hL3lqmdKZnj()
	{
		return new DraftProjectId(Guid.NewGuid());
	}

	public bool Equals(DraftProjectId other)
	{
		return Value.Equals(other.Value);
	}

	public override bool Equals(object? obj)
	{
		if (obj is DraftProjectId other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return Value.GetHashCode();
	}

	public override string ToString()
	{
		return Value.ToString("N");
	}

	public static bool operator ==(DraftProjectId draftProjectId_1, DraftProjectId draftProjectId_2)
	{
		return draftProjectId_1.Equals(draftProjectId_2);
	}

	public static bool operator !=(DraftProjectId draftProjectId_1, DraftProjectId draftProjectId_2)
	{
		return !draftProjectId_1.Equals(draftProjectId_2);
	}

	internal static bool cyxmlDQrpIiRdUoJaWIX()
	{
		return QtsRNfQrdWSAEFvrEM6y == null;
	}
}

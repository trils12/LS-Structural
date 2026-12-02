using System;
using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.TownhouseFastModel.Domain.Validation;

namespace HtStructural.Addin.Features.Modeling.TownhouseFastModel;

public sealed class DraftValidationMessage
{
	[CompilerGenerated]
	private readonly ValidationSeverity XiglOYsW5nV;

	[CompilerGenerated]
	private readonly string DhYlOd8jk4G;

	[CompilerGenerated]
	private readonly string xB4lOpOtyWw;

	[CompilerGenerated]
	private readonly DraftEntityId? xK8lOt4lFM8;

	[CompilerGenerated]
	private readonly DraftLevelId? FoHlOzvmhDk;

	public ValidationSeverity Severity
	{
		[CompilerGenerated]
		get
		{
			return XiglOYsW5nV;
		}
	}

	public string Code
	{
		[CompilerGenerated]
		get
		{
			return DhYlOd8jk4G;
		}
	}

	public string Message
	{
		[CompilerGenerated]
		get
		{
			return xB4lOpOtyWw;
		}
	}

	public DraftEntityId? EntityId
	{
		[CompilerGenerated]
		get
		{
			return xK8lOt4lFM8;
		}
	}

	public DraftLevelId? LevelId
	{
		[CompilerGenerated]
		get
		{
			return FoHlOzvmhDk;
		}
	}

	public DraftValidationMessage(ValidationSeverity validationSeverity_1, string string_2, string string_3, DraftEntityId? nullable_1 = null, DraftLevelId? nullable_2 = null)
	{
		if (!string.IsNullOrWhiteSpace(string_2))
		{
			if (string.IsNullOrWhiteSpace(string_3))
			{
				throw new ArgumentException("Validation message khong duoc rong.", "message");
			}
			XiglOYsW5nV = validationSeverity_1;
			DhYlOd8jk4G = string_2.Trim();
			xB4lOpOtyWw = string_3.Trim();
			xK8lOt4lFM8 = nullable_1;
			FoHlOzvmhDk = nullable_2;
			return;
		}
		throw new ArgumentException("Validation code khong duoc rong.", "code");
	}
}

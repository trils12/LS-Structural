using System.Runtime.CompilerServices;
using HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain.Validation;

namespace HtStructural.Addin.Features.Modeling.SteelWarehouse.Domain;

internal sealed class WarehouseValidationIssue
{
	[CompilerGenerated]
	private readonly string d7yMSq1SOFt;

	[CompilerGenerated]
	private readonly string R3DMSgGQwXN;

	[CompilerGenerated]
	private readonly ValidationSeverity GqjMSalANqo;

	[CompilerGenerated]
	private readonly string? tkoMSKTaYbb;

	private static object SKCN7oQ7DWBlHfc6KKpG;

	public string Code
	{
		[CompilerGenerated]
		get
		{
			return d7yMSq1SOFt;
		}
	}

	public string Message
	{
		[CompilerGenerated]
		get
		{
			return R3DMSgGQwXN;
		}
	}

	public ValidationSeverity Severity
	{
		[CompilerGenerated]
		get
		{
			return GqjMSalANqo;
		}
	}

	public string? Target
	{
		[CompilerGenerated]
		get
		{
			return tkoMSKTaYbb;
		}
	}

	public WarehouseValidationIssue(string string_2, string string_3, ValidationSeverity validationSeverity_1, string? target = null)
	{
		d7yMSq1SOFt = string_2;
		R3DMSgGQwXN = string_3;
		GqjMSalANqo = validationSeverity_1;
		tkoMSKTaYbb = target;
	}

	internal static bool DQ9BFWQ7ba3De26PZD6b()
	{
		return SKCN7oQ7DWBlHfc6KKpG == null;
	}
}

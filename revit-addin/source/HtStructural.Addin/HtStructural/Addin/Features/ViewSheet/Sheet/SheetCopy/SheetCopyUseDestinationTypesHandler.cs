using Autodesk.Revit.DB;

namespace HtStructural.Addin.Features.ViewSheet.Sheet.SheetCopy;

internal class SheetCopyUseDestinationTypesHandler : IDuplicateTypeNamesHandler
{
	private static object gJ8EFqwJi0EuJqx4ExPg;

	public DuplicateTypeAction OnDuplicateTypeNamesFound(DuplicateTypeNamesHandlerArgs duplicateTypeNamesHandlerArgs_0)
	{
		return DuplicateTypeAction.UseDestinationTypes;
	}

	internal static bool RSIfZ4wJeI6wMYNMImjI()
	{
		return gJ8EFqwJi0EuJqx4ExPg == null;
	}
}

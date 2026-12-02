namespace HtStructural.Addin.Features.Setup.HtAI.UI;

public interface IHtAiCopilotView
{
	void OnViewportCaptured(string? string_0);

	void OnElementsPicked(string string_0);

	void OnSkillActionExecuted(string string_0);

	void UpdateActiveScope(string string_0);

	void ShowStatusNotification(string string_0);
}

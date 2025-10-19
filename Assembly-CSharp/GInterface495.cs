using System;
using System.Threading.Tasks;
using EFT.UI.Screens;

// Token: 0x02001FC4 RID: 8132
public interface GInterface495<T> : GInterface494<T> where T : struct, Enum
{
	// Token: 0x170029D3 RID: 10707
	// (get) Token: 0x0600FAA2 RID: 64162
	bool Root { get; }

	// Token: 0x170029D4 RID: 10708
	// (get) Token: 0x0600FAA3 RID: 64163
	bool Queued { get; }

	// Token: 0x170029D5 RID: 10709
	// (get) Token: 0x0600FAA4 RID: 64164
	bool KeyScreen { get; }

	// Token: 0x170029D6 RID: 10710
	// (set) Token: 0x0600FAA5 RID: 64165
	bool Disabled { set; }

	// Token: 0x170029D7 RID: 10711
	// (get) Token: 0x0600FAA6 RID: 64166
	GInterface495<T> PreviousScreen { get; }

	// Token: 0x170029D8 RID: 10712
	// (get) Token: 0x0600FAA7 RID: 64167
	GInterface495<T> RootScreen { get; }

	// Token: 0x0600FAA8 RID: 64168
	void RestoreScreen();

	// Token: 0x0600FAA9 RID: 64169
	void ShowScreenAsPrevious();

	// Token: 0x0600FAAA RID: 64170
	void QueueScreen(EScreenState screenState);

	// Token: 0x0600FAAB RID: 64171
	void ShowScreen(EScreenState screenState);

	// Token: 0x0600FAAC RID: 64172
	Task<bool> ShowPreviousKeyScreen();

	// Token: 0x0600FAAD RID: 64173
	Task<bool> ReturnToRootScreen();

	// Token: 0x0600FAAE RID: 64174
	Task<bool> CloseSelf(bool forced);

	// Token: 0x0600FAAF RID: 64175
	void CloseScreenForced();
}

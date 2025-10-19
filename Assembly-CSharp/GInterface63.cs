using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// Token: 0x02000A2C RID: 2604
public interface GInterface63<T> where T : GClass1081<T>, new()
{
	// Token: 0x17000C43 RID: 3139
	// (get) Token: 0x0600547A RID: 21626
	IReadOnlyList<GClass1080<T>> Presets { get; }

	// Token: 0x0600547B RID: 21627
	Task RefreshPresetList();

	// Token: 0x0600547C RID: 21628
	Task<GClass1080<T>> CreateNewPreset(string name, T settingsGroup);

	// Token: 0x0600547D RID: 21629
	Task RemovePreset(GClass1080<T> preset);
}

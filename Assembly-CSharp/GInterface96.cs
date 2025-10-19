using System;

// Token: 0x02000B26 RID: 2854
public interface GInterface96
{
	// Token: 0x1400010E RID: 270
	// (add) Token: 0x06005AA8 RID: 23208
	// (remove) Token: 0x06005AA9 RID: 23209
	event Action<int> Occupied;

	// Token: 0x1400010F RID: 271
	// (add) Token: 0x06005AAA RID: 23210
	// (remove) Token: 0x06005AAB RID: 23211
	event Action<int> Released;

	// Token: 0x17000D23 RID: 3363
	// (get) Token: 0x06005AAC RID: 23212
	bool IsOccupied { get; }

	// Token: 0x06005AAD RID: 23213
	void Occupy();

	// Token: 0x06005AAE RID: 23214
	void Release();
}

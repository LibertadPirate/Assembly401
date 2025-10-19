using System;
using EFT.InputSystem;

// Token: 0x02001378 RID: 4984
public interface IInputTree
{
	// Token: 0x06009F68 RID: 40808
	void AddWithLowPriority(InputNode node);

	// Token: 0x06009F69 RID: 40809
	void Add(InputNode node);

	// Token: 0x06009F6A RID: 40810
	void Remove(InputNode node);

	// Token: 0x06009F6B RID: 40811
	bool Contains(InputNode node);
}

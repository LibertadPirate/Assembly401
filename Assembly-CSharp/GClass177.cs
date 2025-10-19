using System;
using EFT;

// Token: 0x020002DA RID: 730
public abstract class GClass177<T> : GClass176<T> where T : GClass26
{
	// Token: 0x0600156E RID: 5486 RVA: 0x0018419B File Offset: 0x0018239B
	public GClass177(BotOwner bot)
	{
		this.BotOwner_0 = bot;
	}

	// Token: 0x0400102B RID: 4139
	[NonSerialized]
	public BotOwner BotOwner_0;
}

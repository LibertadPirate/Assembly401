using System;

// Token: 0x02000FF4 RID: 4084
public interface GInterface175
{
	// Token: 0x170012C6 RID: 4806
	// (get) Token: 0x06007E7F RID: 32383
	int Count { get; }

	// Token: 0x170012C7 RID: 4807
	// (get) Token: 0x06007E80 RID: 32384
	BotCreationDataClass Data { get; }

	// Token: 0x170012C8 RID: 4808
	// (get) Token: 0x06007E81 RID: 32385
	bool CanBeRemoved { get; }

	// Token: 0x170012C9 RID: 4809
	// (get) Token: 0x06007E82 RID: 32386
	float CreatedTime { get; }

	// Token: 0x170012CA RID: 4810
	// (get) Token: 0x06007E83 RID: 32387
	// (set) Token: 0x06007E84 RID: 32388
	float LastCheckTime { get; set; }

	// Token: 0x06007E85 RID: 32389
	void OnDelayFinished();
}

using System;
using Audio.AmbientSubsystem.PathMoverStrategy;

// Token: 0x02000B5A RID: 2906
public interface GInterface106
{
	// Token: 0x17000D3F RID: 3391
	// (get) Token: 0x06005BCE RID: 23502
	bool IsCompleted { get; }

	// Token: 0x17000D40 RID: 3392
	// (get) Token: 0x06005BCF RID: 23503
	EMovementStrategy MovementStrategy { get; }

	// Token: 0x14000116 RID: 278
	// (add) Token: 0x06005BD0 RID: 23504
	// (remove) Token: 0x06005BD1 RID: 23505
	event Action MovementCompleted;

	// Token: 0x06005BD2 RID: 23506
	void Execute();

	// Token: 0x06005BD3 RID: 23507
	void SetSpeed(float duration);

	// Token: 0x06005BD4 RID: 23508
	void Stop(bool resetPosition = false);
}

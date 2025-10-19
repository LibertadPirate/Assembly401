using System;
using EFT;

// Token: 0x02000631 RID: 1585
public interface IPlayerStateContainerBehaviour : IStateBehaviour
{
	// Token: 0x170008AA RID: 2218
	// (get) Token: 0x06003572 RID: 13682
	// (set) Token: 0x06003573 RID: 13683
	bool DefaultState { get; set; }

	// Token: 0x170008AB RID: 2219
	// (get) Token: 0x06003574 RID: 13684
	// (set) Token: 0x06003575 RID: 13685
	EPlayerState PlayerStateName { get; set; }

	// Token: 0x170008AC RID: 2220
	// (get) Token: 0x06003576 RID: 13686
	// (set) Token: 0x06003577 RID: 13687
	BaseMovementState EncapsulatedState { get; set; }

	// Token: 0x170008AD RID: 2221
	// (get) Token: 0x06003578 RID: 13688
	int FullNameHash { get; }

	// Token: 0x06003579 RID: 13689
	void Init(Func<EPlayerState, int, bool, BaseMovementState> newStateFunc);

	// Token: 0x0600357A RID: 13690
	void Deinit();
}

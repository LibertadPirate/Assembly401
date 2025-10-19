using System;
using AnimationEventSystem;

// Token: 0x02000D7F RID: 3455
public interface IEventsConsumer
{
	// Token: 0x06006A0F RID: 27151
	void ReceiveEvent(AnimationEvent @event, IAnimator animator, in AnimatorStateInfoWrapper stateInfo, float normalizedTime);
}

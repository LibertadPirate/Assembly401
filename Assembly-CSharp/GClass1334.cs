using System;
using System.Collections.Generic;
using AnimationEventSystem;

// Token: 0x02000D8A RID: 3466
public class GClass1334 : GClass1332<AnimationEventsStateBehaviour, GClass1330>
{
	// Token: 0x06006A67 RID: 27239 RVA: 0x0042D96C File Offset: 0x0042BB6C
	public override GClass1330 InternalCreate(AnimationEventsStateBehaviour behaviour, GClass1312 state)
	{
		GClass1330 gclass = base.InternalCreate(behaviour, state);
		gclass.FullName = behaviour.FullName;
		gclass.FullNameHash = behaviour.FullNameHash;
		gclass.EventsContainer = (behaviour.EventsContainer.Clone() as AnimationEventsContainer);
		gclass.AnimationEvents = new List<AnimationEvent>();
		foreach (AnimationEvent animationEvent in behaviour.AnimationEvents)
		{
			gclass.AnimationEvents.Add((AnimationEvent)animationEvent.Clone());
		}
		return gclass;
	}
}

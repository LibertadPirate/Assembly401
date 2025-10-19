using System;
using Cutscene;
using uLipSync;
using UnityEngine;

// Token: 0x020009F6 RID: 2550
public class GClass1047
{
	// Token: 0x0600530E RID: 21262 RVA: 0x001AF6D1 File Offset: 0x001AD8D1
	public GClass1047(GameObject target, GClass1047.ESyncTime syncTime, Cutscene.AnimationEvent[] events)
	{
		this.EsyncTime_0 = syncTime;
		this.AnimationEvent_0 = events;
		this.LipSyncPlayer_0 = LipSyncPlayer.GetPlayer(target);
	}

	// Token: 0x0600530F RID: 21263 RVA: 0x001AF6FA File Offset: 0x001AD8FA
	public void OnStateExit(float normalizedTime, float stateDuration)
	{
		if (this.LipSyncPlayer_0.IsPlaying && this.EsyncTime_0 == GClass1047.ESyncTime.Animation)
		{
			this.LipSyncPlayer_0.ContinueDetachedPlay();
		}
		this.AnimationEvent_1 = null;
	}

	// Token: 0x06005310 RID: 21264 RVA: 0x001AF723 File Offset: 0x001AD923
	public void OnStateUpdate(float normalizedTime, float stateDuration)
	{
		this.method_0(normalizedTime, stateDuration);
	}

	// Token: 0x06005311 RID: 21265 RVA: 0x003D723C File Offset: 0x003D543C
	public void method_0(float normalizedTime, float stateDuration)
	{
		bool flag = false;
		if (this.EsyncTime_0 == GClass1047.ESyncTime.Animation && this.AnimationEvent_1 != null)
		{
			float num = this.method_1(this.AnimationEvent_1, normalizedTime, stateDuration);
			if (num >= 0f && num < 1f)
			{
				this.LipSyncPlayer_0.UpdatePlay(num);
			}
			else
			{
				this.LipSyncPlayer_0.StopPlay();
				this.AnimationEvent_1 = null;
			}
		}
		else if (this.EsyncTime_0 == GClass1047.ESyncTime.AudioSystem && this.AnimationEvent_1 != null && !this.LipSyncPlayer_0.IsPlaying)
		{
			this.AnimationEvent_1 = null;
			flag = true;
		}
		if (flag)
		{
			return;
		}
		int num2 = this.AnimationEvent_0.Length;
		for (int i = 0; i < num2; i++)
		{
			Cutscene.AnimationEvent animationEvent = this.AnimationEvent_0[i];
			if (animationEvent != null && this.AnimationEvent_1 != animationEvent)
			{
				float num3 = this.method_1(animationEvent, normalizedTime, stateDuration);
				if ((num3 < 0.5f || animationEvent != this.AnimationEvent_2) && num3 >= 0f && num3 < 1f)
				{
					this.AnimationEvent_1 = animationEvent;
					this.AnimationEvent_2 = animationEvent;
					BakedData backedDataForPlay = animationEvent.fire.GetBackedDataForPlay();
					this.LipSyncPlayer_0.StartPlay(backedDataForPlay);
					if (this.EsyncTime_0 == GClass1047.ESyncTime.AudioSystem)
					{
						this.LipSyncPlayer_0.ContinueDetachedPlay();
					}
				}
			}
		}
	}

	// Token: 0x06005312 RID: 21266 RVA: 0x001AF72D File Offset: 0x001AD92D
	public float method_1(Cutscene.AnimationEvent @event, float normalizedTime, float stateDuration)
	{
		return (normalizedTime - @event.time) * stateDuration / @event.duration;
	}

	// Token: 0x0400499F RID: 18847
	[NonSerialized]
	public Cutscene.AnimationEvent[] AnimationEvent_0;

	// Token: 0x040049A0 RID: 18848
	[NonSerialized]
	public Cutscene.AnimationEvent AnimationEvent_1;

	// Token: 0x040049A1 RID: 18849
	[NonSerialized]
	public Cutscene.AnimationEvent AnimationEvent_2;

	// Token: 0x040049A2 RID: 18850
	[NonSerialized]
	public GClass1047.ESyncTime EsyncTime_0 = GClass1047.ESyncTime.AudioSystem;

	// Token: 0x040049A3 RID: 18851
	[NonSerialized]
	public LipSyncPlayer LipSyncPlayer_0;

	// Token: 0x0200264C RID: 9804
	public enum ESyncTime
	{
		// Token: 0x0400E020 RID: 57376
		Animation,
		// Token: 0x0400E021 RID: 57377
		AudioSystem
	}
}

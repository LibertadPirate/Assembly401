using System;
using System.Collections.Generic;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000A9D RID: 2717
public class GClass1143 : GClass1141
{
	// Token: 0x0600574C RID: 22348 RVA: 0x003E3DAC File Offset: 0x003E1FAC
	public GClass1143(SpatialAudioSystem spatialSystem, Transform listenerTransform, GClass1128 propagationCalculator, LoggerClass logger) : base(spatialSystem, listenerTransform, logger)
	{
		this.Gclass1128_0 = propagationCalculator;
		this.Action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3575>(new Action<GClass3575>(this.method_6));
		base.ObstructionEffect = 0f;
	}

	// Token: 0x0600574D RID: 22349 RVA: 0x001B26CF File Offset: 0x001B08CF
	public void method_6(GClass3575 stateChangedEvent)
	{
		base.ForceUpdate();
	}

	// Token: 0x0600574E RID: 22350 RVA: 0x001B26D7 File Offset: 0x001B08D7
	public override void OnForceUpdate()
	{
		this.Bool_2 = true;
	}

	// Token: 0x0600574F RID: 22351 RVA: 0x003E3E14 File Offset: 0x003E2014
	public override void OnUpdate()
	{
		if (!this.SourceContainerClass.IsValid)
		{
			return;
		}
		Vector3 vector3_ = base.Vector3_0;
		this.Bool_1 = this.method_7(this.SourceContainerClass.CurrentPosition, vector3_);
		if (this.Bool_1 && !this.Bool_2)
		{
			return;
		}
		this.Gclass1128_0.ManualUpdate(this.SourceContainerClass, vector3_, this.Bool_2);
		if (this.Bool_2)
		{
			base.UpdateOcclusionEffects(this.SourceContainerClass, true);
			this.Bool_3 = true;
		}
		base.OnUpdate();
	}

	// Token: 0x06005750 RID: 22352 RVA: 0x003E3E9C File Offset: 0x003E209C
	public override void OnLateUpdate()
	{
		if (!this.SourceContainerClass.IsValid)
		{
			return;
		}
		if (this.Bool_1 && !this.Bool_2)
		{
			return;
		}
		this.Gclass1128_0.ManualLateUpdate();
		if (this.Bool_3)
		{
			base.UpdateOcclusionEffects(this.SourceContainerClass, true);
			this.Bool_2 = false;
			this.Bool_3 = false;
		}
		base.OnLateUpdate();
	}

	// Token: 0x06005751 RID: 22353 RVA: 0x003E3EFC File Offset: 0x003E20FC
	public override void OnUpdateOcclusionEffects(SourceContainerClass sourceContainer, bool updateImmediately = false)
	{
		if (!this.method_10())
		{
			base.ForceUpdate();
		}
		this.method_9(sourceContainer);
		base.method_5(sourceContainer);
		Vector3 currentPosition = sourceContainer.CurrentPosition;
		if (this.Bool_1 && !updateImmediately && !this.Bool_2)
		{
			return;
		}
		if (sourceContainer.IsOutOfHearingRangeWithOffset(5f))
		{
			return;
		}
		base.PropagationEffect = this.Gclass1128_0.GetScore();
		for (int i = 0; i < sourceContainer.Count; i++)
		{
			BetterSource source = sourceContainer[i];
			this.CalculateFinalOcclusionParams(sourceContainer.CurrentAudioRoom, source, currentPosition);
			this.ApplyOcclusionToSource(source, updateImmediately);
		}
		base.method_5(sourceContainer);
		base.OnUpdateOcclusionEffects(sourceContainer, updateImmediately);
	}

	// Token: 0x06005752 RID: 22354 RVA: 0x001B26E0 File Offset: 0x001B08E0
	public bool method_7(Vector3 soundPos, Vector3 listenerPos)
	{
		if (GClass940.IsPositionIdentical(soundPos, this.Vector3_0, 1f) && GClass940.IsPositionIdentical(listenerPos, this.Vector3_1, 1f))
		{
			return true;
		}
		this.Vector3_0 = soundPos;
		this.Vector3_1 = listenerPos;
		return false;
	}

	// Token: 0x06005753 RID: 22355 RVA: 0x003E3FA0 File Offset: 0x003E21A0
	public override void ApplyOcclusionToSource(BetterSource source, bool updateImmediately = false)
	{
		this.method_8(source);
		GClass1127 parameters;
		if (this.Dictionary_0.TryGetValue(source.GetInstanceID(), out parameters))
		{
			this.Gclass1127_0.Apply(parameters);
		}
		base.ApplyOcclusionToSource(source, updateImmediately);
	}

	// Token: 0x06005754 RID: 22356 RVA: 0x003E3FE0 File Offset: 0x003E21E0
	public void method_8(BetterSource source)
	{
		int instanceID = source.GetInstanceID();
		GClass1127 gclass;
		if (!this.Dictionary_0.TryGetValue(instanceID, out gclass))
		{
			gclass = new GClass1127();
			this.Dictionary_0.Add(instanceID, gclass);
		}
		gclass.Apply(this.Gclass1127_0);
	}

	// Token: 0x06005755 RID: 22357 RVA: 0x003E4024 File Offset: 0x003E2224
	public void method_9(SourceContainerClass container)
	{
		if (!container.IsValid)
		{
			return;
		}
		for (int i = 0; i < container.Count; i++)
		{
			BetterSource betterSource = container[i];
			GClass1127 parameters;
			if (!this.Dictionary_0.TryGetValue(betterSource.GetInstanceID(), out parameters))
			{
				this.method_8(betterSource);
			}
			else
			{
				this.Gclass1127_0.Apply(parameters);
				this.ApplyOcclusionToSource(betterSource, true);
			}
		}
	}

	// Token: 0x06005756 RID: 22358 RVA: 0x001B2719 File Offset: 0x001B0919
	public bool method_10()
	{
		return base.PropagationEffect > 0f != this.SpatialAudioSystem_0.IsSourceInListenerRoom(this.SourceContainerClass);
	}

	// Token: 0x06005757 RID: 22359 RVA: 0x003E4088 File Offset: 0x003E2288
	public override void Dispose()
	{
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = null;
		Dictionary<int, GClass1127> dictionary_ = this.Dictionary_0;
		if (dictionary_ != null)
		{
			dictionary_.Clear();
		}
		if (this.Gclass1128_0 != null)
		{
			this.SpatialAudioSystem_0.ReturnCalculator<GClass1128>(this.Gclass1128_0);
			this.Gclass1128_0 = null;
		}
		base.Dispose();
	}

	// Token: 0x04004CEA RID: 19690
	[NonSerialized]
	public Dictionary<int, GClass1127> Dictionary_0 = new Dictionary<int, GClass1127>(20);

	// Token: 0x04004CEB RID: 19691
	[NonSerialized]
	public GClass1128 Gclass1128_0;

	// Token: 0x04004CEC RID: 19692
	[NonSerialized]
	public new Vector3 Vector3_0 = Vector3.zero;

	// Token: 0x04004CED RID: 19693
	[NonSerialized]
	public Vector3 Vector3_1 = Vector3.zero;

	// Token: 0x04004CEE RID: 19694
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04004CEF RID: 19695
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04004CF0 RID: 19696
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04004CF1 RID: 19697
	[NonSerialized]
	public Action Action_0;
}

using System;
using System.Collections.Generic;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000A9E RID: 2718
public class GClass1144 : GClass1141
{
	// Token: 0x06005758 RID: 22360 RVA: 0x003E40E4 File Offset: 0x003E22E4
	public GClass1144(SpatialAudioSystem spatialSystem, Transform listenerTransform, GClass1128 obstructionCalculator, GClass1128 propagationCalculator, LoggerClass logger) : base(spatialSystem, listenerTransform, logger)
	{
		this.Gclass1128_0 = obstructionCalculator;
		this.Gclass1128_1 = propagationCalculator;
		this.Action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3575>(new Action<GClass3575>(this.method_6));
	}

	// Token: 0x06005759 RID: 22361 RVA: 0x001B273E File Offset: 0x001B093E
	public override void SetAudioSourceContainer(SourceContainerClass sourceContainer)
	{
		base.SetAudioSourceContainer(sourceContainer);
	}

	// Token: 0x0600575A RID: 22362 RVA: 0x001B2747 File Offset: 0x001B0947
	public void method_6(GClass3575 stateChangedEvent)
	{
		base.ForceUpdate();
	}

	// Token: 0x0600575B RID: 22363 RVA: 0x001B274F File Offset: 0x001B094F
	public override void OnForceUpdate()
	{
		this.Bool_2 = true;
	}

	// Token: 0x0600575C RID: 22364 RVA: 0x003E414C File Offset: 0x003E234C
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
		this.Gclass1128_1.ManualUpdate(this.SourceContainerClass, vector3_, this.Bool_2);
		if (base.PropagationEffect <= 0f)
		{
			this.Gclass1128_0.ManualUpdate(this.SourceContainerClass, vector3_, this.Bool_2);
		}
		if (this.Bool_2)
		{
			base.UpdateOcclusionEffects(this.SourceContainerClass, true);
			this.Bool_3 = true;
		}
		base.OnUpdate();
	}

	// Token: 0x0600575D RID: 22365 RVA: 0x003E41F8 File Offset: 0x003E23F8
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
		this.Gclass1128_1.ManualLateUpdate();
		if (base.PropagationEffect <= 0f)
		{
			this.Gclass1128_0.ManualLateUpdate();
		}
		if (this.Bool_3)
		{
			base.UpdateOcclusionEffects(this.SourceContainerClass, true);
			this.Bool_2 = false;
			this.Bool_3 = false;
		}
		base.OnLateUpdate();
	}

	// Token: 0x0600575E RID: 22366 RVA: 0x003E4270 File Offset: 0x003E2470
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
		base.PropagationEffect = this.Gclass1128_1.GetScore();
		base.ObstructionEffect = this.Gclass1128_0.GetScore();
		for (int i = 0; i < sourceContainer.Count; i++)
		{
			BetterSource source = sourceContainer[i];
			this.CalculateFinalOcclusionParams(sourceContainer.CurrentAudioRoom, source, currentPosition);
			this.ApplyOcclusionToSource(source, updateImmediately);
		}
		base.method_5(sourceContainer);
		base.OnUpdateOcclusionEffects(sourceContainer, updateImmediately);
	}

	// Token: 0x0600575F RID: 22367 RVA: 0x001B2758 File Offset: 0x001B0958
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

	// Token: 0x06005760 RID: 22368 RVA: 0x003E4324 File Offset: 0x003E2524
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

	// Token: 0x06005761 RID: 22369 RVA: 0x003E4364 File Offset: 0x003E2564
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

	// Token: 0x06005762 RID: 22370 RVA: 0x003E43A8 File Offset: 0x003E25A8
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

	// Token: 0x06005763 RID: 22371 RVA: 0x001B2791 File Offset: 0x001B0991
	public bool method_10()
	{
		return base.PropagationEffect > 0f != this.SpatialAudioSystem_0.IsSourceInListenerRoom(this.SourceContainerClass);
	}

	// Token: 0x06005764 RID: 22372 RVA: 0x003E440C File Offset: 0x003E260C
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
		if (this.Gclass1128_1 != null)
		{
			this.SpatialAudioSystem_0.ReturnCalculator<GClass1128>(this.Gclass1128_1);
			this.Gclass1128_1 = null;
		}
		base.Dispose();
	}

	// Token: 0x04004CF2 RID: 19698
	[NonSerialized]
	public Dictionary<int, GClass1127> Dictionary_0 = new Dictionary<int, GClass1127>(20);

	// Token: 0x04004CF3 RID: 19699
	[NonSerialized]
	public GClass1128 Gclass1128_0;

	// Token: 0x04004CF4 RID: 19700
	[NonSerialized]
	public GClass1128 Gclass1128_1;

	// Token: 0x04004CF5 RID: 19701
	[NonSerialized]
	public new Vector3 Vector3_0 = Vector3.zero;

	// Token: 0x04004CF6 RID: 19702
	[NonSerialized]
	public Vector3 Vector3_1 = Vector3.zero;

	// Token: 0x04004CF7 RID: 19703
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04004CF8 RID: 19704
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04004CF9 RID: 19705
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04004CFA RID: 19706
	[NonSerialized]
	public Action Action_0;
}

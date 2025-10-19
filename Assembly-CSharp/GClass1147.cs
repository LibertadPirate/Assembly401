using System;
using System.Collections.Generic;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000AA4 RID: 2724
public class GClass1147 : GClass1141
{
	// Token: 0x0600577B RID: 22395 RVA: 0x001B2838 File Offset: 0x001B0A38
	public GClass1147(SpatialAudioSystem audioSystem, Transform listenerTransform, GClass1128 obstructionCalculator, GClass1128 propagationCalculator, LoggerClass logger) : base(audioSystem, listenerTransform, logger)
	{
		this.Gclass1128_0 = obstructionCalculator;
		this.Gclass1128_1 = propagationCalculator;
	}

	// Token: 0x0600577C RID: 22396 RVA: 0x003E4E7C File Offset: 0x003E307C
	public override void OnUpdateOcclusionEffects(SourceContainerClass sourceContainer, bool updateImmediately = false)
	{
		this.method_8(sourceContainer);
		base.method_5(sourceContainer);
		if (!sourceContainer.IsPlaying && !updateImmediately)
		{
			return;
		}
		Vector3 currentPosition = sourceContainer.CurrentPosition;
		Vector3 vector3_ = base.Vector3_0;
		if (this.method_6(currentPosition, vector3_) && !updateImmediately)
		{
			return;
		}
		this.Vector3_0 = currentPosition;
		this.Vector3_1 = vector3_;
		if (sourceContainer.IsOutOfHearingRangeWithOffset(5f))
		{
			return;
		}
		base.PropagationEffect = this.Gclass1128_1.CalculateScore(vector3_, sourceContainer);
		if (base.PropagationEffect <= 0f)
		{
			base.ObstructionEffect = this.Gclass1128_0.CalculateScore(vector3_, sourceContainer);
		}
		for (int i = 0; i < sourceContainer.Count; i++)
		{
			BetterSource source = sourceContainer[i];
			this.CalculateFinalOcclusionParams(sourceContainer.CurrentAudioRoom, source, currentPosition);
			this.ApplyOcclusionToSource(source, updateImmediately);
		}
		base.method_5(sourceContainer);
		base.OnUpdateOcclusionEffects(sourceContainer, updateImmediately);
	}

	// Token: 0x0600577D RID: 22397 RVA: 0x001B2876 File Offset: 0x001B0A76
	public bool method_6(Vector3 soundPos, Vector3 listenerPos)
	{
		return GClass940.IsPositionIdentical(soundPos, this.Vector3_0, 1f) && GClass940.IsPositionIdentical(listenerPos, this.Vector3_1, 1f);
	}

	// Token: 0x0600577E RID: 22398 RVA: 0x003E4F4C File Offset: 0x003E314C
	public override void ApplyOcclusionToSource(BetterSource source, bool updateImmediately = false)
	{
		this.method_7(source);
		GClass1127 parameters;
		if (this.Dictionary_0.TryGetValue(source.GetInstanceID(), out parameters))
		{
			this.Gclass1127_0.Apply(parameters);
		}
		base.ApplyOcclusionToSource(source, updateImmediately);
	}

	// Token: 0x0600577F RID: 22399 RVA: 0x003E4F8C File Offset: 0x003E318C
	public void method_7(BetterSource source)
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

	// Token: 0x06005780 RID: 22400 RVA: 0x003E4FD0 File Offset: 0x003E31D0
	public void method_8(SourceContainerClass container)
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
				this.method_7(betterSource);
			}
			else
			{
				this.Gclass1127_0.Apply(parameters);
				this.ApplyOcclusionToSource(betterSource, true);
			}
		}
	}

	// Token: 0x06005781 RID: 22401 RVA: 0x001B289E File Offset: 0x001B0A9E
	public override void Dispose()
	{
		this.Dictionary_0.Clear();
		this.Gclass1128_0.Dispose();
		this.Gclass1128_1.Dispose();
		base.Dispose();
	}

	// Token: 0x04004D04 RID: 19716
	[NonSerialized]
	public Dictionary<int, GClass1127> Dictionary_0 = new Dictionary<int, GClass1127>(20);

	// Token: 0x04004D05 RID: 19717
	[NonSerialized]
	public GClass1128 Gclass1128_0;

	// Token: 0x04004D06 RID: 19718
	[NonSerialized]
	public GClass1128 Gclass1128_1;

	// Token: 0x04004D07 RID: 19719
	[NonSerialized]
	public new Vector3 Vector3_0 = Vector3.zero;

	// Token: 0x04004D08 RID: 19720
	[NonSerialized]
	public Vector3 Vector3_1 = Vector3.zero;
}

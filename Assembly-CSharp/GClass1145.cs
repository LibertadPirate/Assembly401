using System;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000A9F RID: 2719
public class GClass1145 : GClass1141
{
	// Token: 0x06005765 RID: 22373 RVA: 0x001B27B6 File Offset: 0x001B09B6
	public GClass1145(SpatialAudioSystem audioSystem, Transform listenerTransform, GClass1128 obstructionCalculator, LoggerClass logger) : base(audioSystem, listenerTransform, logger)
	{
		this.Gclass1128_0 = obstructionCalculator;
	}

	// Token: 0x06005766 RID: 22374 RVA: 0x003E4488 File Offset: 0x003E2688
	public override void OnUpdateOcclusionEffects(SourceContainerClass sourceContainer, bool updateImmediately = false)
	{
		Vector3 currentPosition = sourceContainer.CurrentPosition;
		Vector3 vector3_ = base.Vector3_0;
		if (sourceContainer.IsOutOfHearingRangeWithOffset(5f))
		{
			return;
		}
		base.PropagationEffect = (base.ObstructionEffect = this.Gclass1128_0.CalculateScore(vector3_, sourceContainer));
		for (int i = 0; i < sourceContainer.Count; i++)
		{
			BetterSource source = sourceContainer[i];
			this.CalculateFinalOcclusionParams(sourceContainer.CurrentAudioRoom, source, currentPosition);
			this.ApplyOcclusionToSource(source, updateImmediately);
		}
		base.method_5(sourceContainer);
		base.OnUpdateOcclusionEffects(sourceContainer, updateImmediately);
	}

	// Token: 0x06005767 RID: 22375 RVA: 0x001B27C9 File Offset: 0x001B09C9
	public override void Dispose()
	{
		this.Gclass1128_0.Dispose();
		base.Dispose();
	}

	// Token: 0x04004CFB RID: 19707
	[NonSerialized]
	public GClass1128 Gclass1128_0;
}

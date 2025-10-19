using System;
using System.Collections.Generic;
using Audio.SpatialSystem;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000AA3 RID: 2723
public class GClass1146 : GClass1141
{
	// Token: 0x06005772 RID: 22386 RVA: 0x003E4784 File Offset: 0x003E2984
	public GClass1146(SpatialAudioSystem audioSystem, Transform listenerTransform, LoggerClass logger) : base(audioSystem, listenerTransform, logger)
	{
		this.Gclass1180_0 = new GClass1180(256, 128, 64);
	}

	// Token: 0x06005773 RID: 22387 RVA: 0x003E47E8 File Offset: 0x003E29E8
	public override void SetAudioSourceContainer(SourceContainerClass sourceContainer)
	{
		this.method_6();
		if (!sourceContainer.IsValid)
		{
			return;
		}
		ESoundOcclusionType esoundOcclusionType = this.method_7(sourceContainer);
		if (esoundOcclusionType == ESoundOcclusionType.None)
		{
			return;
		}
		BetterSource betterSource = sourceContainer[0];
		betterSource.SetOcclusionVolumeFactor(0f);
		betterSource.UpdateSourceVolume(1f);
		betterSource.SetLowPassFilterParameters(20f, 1f, true);
		base.SetAudioSourceContainer(sourceContainer);
		int id = sourceContainer.ID;
		SourceContainerClass sourceContainerClass;
		if (this.Dictionary_2.TryGetValue(id, out sourceContainerClass))
		{
			GClass1129 calculator;
			if (this.Dictionary_0.TryGetValue(id, out calculator))
			{
				this.SpatialAudioSystem_0.ReturnCalculator<GClass1129>(calculator);
				this.Dictionary_0.Remove(id);
			}
			GInterface89 calculator2;
			if (this.Dictionary_1.TryGetValue(id, out calculator2))
			{
				this.SpatialAudioSystem_0.ReturnCalculator<GInterface89>(calculator2);
				this.Dictionary_1.Remove(id);
			}
			this.Dictionary_3.Remove(id);
			this.Dictionary_2.Remove(id);
		}
		this.List_0.Remove(id);
		if (esoundOcclusionType == ESoundOcclusionType.Propagation)
		{
			GClass1129 value = this.SpatialAudioSystem_0.WithdrawCalculator<GClass1129>();
			this.Dictionary_0[id] = value;
		}
		else
		{
			GClass1170 value2 = this.SpatialAudioSystem_0.WithdrawCalculator<GClass1170>();
			this.Dictionary_1[id] = value2;
		}
		this.Dictionary_2[id] = sourceContainer;
		this.Dictionary_3[id] = false;
	}

	// Token: 0x06005774 RID: 22388 RVA: 0x003E492C File Offset: 0x003E2B2C
	public void method_6()
	{
		if (this.List_0.Count == 0)
		{
			return;
		}
		foreach (int key in this.List_0)
		{
			GClass1129 calculator;
			if (this.Dictionary_0.TryGetValue(key, out calculator))
			{
				this.SpatialAudioSystem_0.ReturnCalculator<GClass1129>(calculator);
				this.Dictionary_0.Remove(key);
			}
			GInterface89 calculator2;
			if (this.Dictionary_1.TryGetValue(key, out calculator2))
			{
				this.SpatialAudioSystem_0.ReturnCalculator<GInterface89>(calculator2);
				this.Dictionary_1.Remove(key);
			}
			this.Dictionary_3.Remove(key);
			this.Dictionary_2.Remove(key);
		}
		this.List_0.Clear();
	}

	// Token: 0x06005775 RID: 22389 RVA: 0x003E4A00 File Offset: 0x003E2C00
	public override void OnUpdate()
	{
		base.OnUpdate();
		this.method_6();
		foreach (KeyValuePair<int, SourceContainerClass> keyValuePair in this.Dictionary_2)
		{
			int num;
			SourceContainerClass sourceContainerClass;
			keyValuePair.Deconstruct(out num, out sourceContainerClass);
			int num2 = num;
			SourceContainerClass sourceContainerClass2 = sourceContainerClass;
			if (!sourceContainerClass2.IsValid)
			{
				this.List_0.Add(num2);
			}
			else
			{
				if (this.method_7(sourceContainerClass2) == ESoundOcclusionType.Propagation)
				{
					GClass1129 gclass;
					if (!this.Dictionary_0.TryGetValue(num2, out gclass))
					{
						continue;
					}
					gclass.ManualUpdate(sourceContainerClass2, base.Vector3_0, true);
				}
				else
				{
					GInterface89 ginterface;
					if (!this.Dictionary_1.TryGetValue(num2, out ginterface))
					{
						continue;
					}
					if (!ginterface.IsCalculationInProgress)
					{
						float sqrMagnitude = (sourceContainerClass2.CurrentPosition - base.Vector3_0).sqrMagnitude;
						float num3 = this.Gclass1180_0.CalculateQualityFactorSq(sqrMagnitude, sourceContainerClass2.SqrMaxDistance);
						num3 = Mathf.Min(num3, sourceContainerClass2.MaxOcclusionQualityFactor);
						ginterface.StartCalculation(base.Vector3_0, sourceContainerClass2.CurrentPosition, sourceContainerClass2.MaxDistance, num3, default(JobHandle));
					}
				}
				this.Dictionary_3[num2] = true;
			}
		}
	}

	// Token: 0x06005776 RID: 22390 RVA: 0x003E4B50 File Offset: 0x003E2D50
	public override void OnLateUpdate()
	{
		base.OnLateUpdate();
		this.method_6();
		foreach (KeyValuePair<int, SourceContainerClass> keyValuePair in this.Dictionary_2)
		{
			int num;
			SourceContainerClass sourceContainerClass;
			keyValuePair.Deconstruct(out num, out sourceContainerClass);
			int num2 = num;
			SourceContainerClass sourceContainerClass2 = sourceContainerClass;
			bool flag;
			if (!sourceContainerClass2.IsValid)
			{
				this.List_0.Add(num2);
			}
			else if (!this.Dictionary_3.TryGetValue(num2, out flag) || flag)
			{
				if (this.method_7(sourceContainerClass2) == ESoundOcclusionType.Propagation)
				{
					GClass1129 gclass;
					if (!this.Dictionary_0.TryGetValue(num2, out gclass))
					{
						continue;
					}
					gclass.ManualLateUpdate();
					if (!gclass.LastHandle.IsCompleted)
					{
						continue;
					}
					base.OcclusionEffect = (base.PropagationEffect = gclass.GetScore());
				}
				else
				{
					GInterface89 ginterface;
					if (!this.Dictionary_1.TryGetValue(num2, out ginterface))
					{
						continue;
					}
					ginterface.UpdateCalculationStep(default(JobHandle));
					if (!ginterface.LastJobHandle.IsCompleted)
					{
						continue;
					}
					ginterface.CompleteCalculation();
					base.ObstructionEffect = ginterface.GetNormalizedPathScore();
				}
				if (sourceContainerClass2.IsOutOfHearingRangeWithOffset(5f))
				{
					this.List_0.Add(num2);
				}
				else
				{
					base.UpdateOcclusionEffects(sourceContainerClass2, true);
				}
			}
		}
	}

	// Token: 0x06005777 RID: 22391 RVA: 0x003E4CBC File Offset: 0x003E2EBC
	public override void OnUpdateOcclusionEffects(SourceContainerClass sourceContainer, bool updateImmediately = false)
	{
		BetterSource source = sourceContainer[0];
		this.CalculateFinalOcclusionParams(sourceContainer.CurrentAudioRoom, source, sourceContainer.CurrentPosition);
		this.ApplyOcclusionToSource(source, updateImmediately);
		this.List_0.Add(sourceContainer.ID);
	}

	// Token: 0x06005778 RID: 22392 RVA: 0x001B2805 File Offset: 0x001B0A05
	public override void ApplyOcclusionToSource(BetterSource source, bool updateImmediately = false)
	{
		if (Mathf.Approximately(this.Gclass1127_0.OcclusionVolumeFactor, 0f))
		{
			source.Release();
			return;
		}
		base.ApplyOcclusionToSource(source, updateImmediately);
		source.UpdateSourceVolume(1f);
	}

	// Token: 0x06005779 RID: 22393 RVA: 0x003E4D00 File Offset: 0x003E2F00
	public ESoundOcclusionType method_7(SourceContainerClass container)
	{
		if (!this.SpatialAudioSystem_0.IsSourceAndListenerOutdoor(container.CurrentAudioRoom) && this.SpatialAudioSystem_0.IsSourceInListenerRoom(container))
		{
			return ESoundOcclusionType.None;
		}
		if (container.OcclusionTest == EOcclusionTest.OneShotPropagation)
		{
			return ESoundOcclusionType.Propagation;
		}
		if (container.OcclusionTest != EOcclusionTest.OneShotFullOcclusion)
		{
			throw new Exception(string.Format("Can't handle not proposed occlusion test : {0}", container.OcclusionTest));
		}
		if (!this.SpatialAudioSystem_0.IsSourceAndListenerInCommonOutdoor(container.CurrentAudioRoom) && (!this.SpatialAudioSystem_0.IsSourceInListenerRoom(container) || !this.SpatialAudioSystem_0.IsSourceAndListenerOutdoor(container.CurrentAudioRoom)))
		{
			return ESoundOcclusionType.Propagation;
		}
		return ESoundOcclusionType.Obstruction;
	}

	// Token: 0x0600577A RID: 22394 RVA: 0x003E4D9C File Offset: 0x003E2F9C
	public override void Dispose()
	{
		foreach (KeyValuePair<int, GClass1129> keyValuePair in this.Dictionary_0)
		{
			int num;
			GClass1129 gclass;
			keyValuePair.Deconstruct(out num, out gclass);
			GClass1129 calculator = gclass;
			this.SpatialAudioSystem_0.ReturnCalculator<GClass1129>(calculator);
		}
		foreach (KeyValuePair<int, GInterface89> keyValuePair2 in this.Dictionary_1)
		{
			int num;
			GInterface89 ginterface;
			keyValuePair2.Deconstruct(out num, out ginterface);
			GInterface89 calculator2 = ginterface;
			this.SpatialAudioSystem_0.ReturnCalculator<GInterface89>(calculator2);
		}
		this.Dictionary_0.Clear();
		this.Dictionary_1.Clear();
		base.Dispose();
	}

	// Token: 0x04004CFE RID: 19710
	[NonSerialized]
	public GClass1180 Gclass1180_0;

	// Token: 0x04004CFF RID: 19711
	[NonSerialized]
	public Dictionary<int, GClass1129> Dictionary_0 = new Dictionary<int, GClass1129>();

	// Token: 0x04004D00 RID: 19712
	[NonSerialized]
	public Dictionary<int, GInterface89> Dictionary_1 = new Dictionary<int, GInterface89>();

	// Token: 0x04004D01 RID: 19713
	[NonSerialized]
	public Dictionary<int, SourceContainerClass> Dictionary_2 = new Dictionary<int, SourceContainerClass>();

	// Token: 0x04004D02 RID: 19714
	[NonSerialized]
	public Dictionary<int, bool> Dictionary_3 = new Dictionary<int, bool>();

	// Token: 0x04004D03 RID: 19715
	[NonSerialized]
	public List<int> List_0 = new List<int>();
}

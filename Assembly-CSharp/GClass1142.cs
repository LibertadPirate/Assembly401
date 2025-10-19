using System;
using System.Collections.Generic;
using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;
using UnityEngine;

// Token: 0x02000A9C RID: 2716
public class GClass1142 : GClass1141
{
	// Token: 0x06005740 RID: 22336 RVA: 0x003E3888 File Offset: 0x003E1A88
	public GClass1142(SpatialAudioSystem spatialSystem, Transform listenerTransform, AudioOcclusionSettings occlusionSettings, GClass1128 obstructionCalculator, GClass1128 propagationCalculator, LoggerClass logger) : base(spatialSystem, listenerTransform, logger)
	{
		this.AudioOcclusionSettings_0 = occlusionSettings;
		this.SpatialAudioSystem_1 = spatialSystem;
		this.Gclass1128_0 = obstructionCalculator;
		this.Gclass1128_1 = propagationCalculator;
		this.Action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3575>(new Action<GClass3575>(this.method_6));
		this.Float_4 = 0f;
		this.Float_5 = 0f;
	}

	// Token: 0x06005741 RID: 22337 RVA: 0x001B268B File Offset: 0x001B088B
	public override void SetAudioSourceContainer(SourceContainerClass sourceContainer)
	{
		this.Bool_1 = base.Boolean_0;
		base.SetAudioSourceContainer(sourceContainer);
	}

	// Token: 0x06005742 RID: 22338 RVA: 0x001B26A0 File Offset: 0x001B08A0
	public void method_6(GClass3575 stateChangedEvent)
	{
		base.ForceUpdate();
	}

	// Token: 0x06005743 RID: 22339 RVA: 0x001B26A8 File Offset: 0x001B08A8
	public override void OnForceUpdate()
	{
		this.Bool_3 = true;
	}

	// Token: 0x06005744 RID: 22340 RVA: 0x003E3914 File Offset: 0x003E1B14
	public override void OnUpdate()
	{
		if (!this.SourceContainerClass.IsValid)
		{
			return;
		}
		Vector3 vector3_ = base.Vector3_0;
		this.Gclass1128_1.ManualUpdate(this.SourceContainerClass, vector3_, this.Bool_3);
		if (!base.Boolean_0)
		{
			this.Gclass1128_0.ManualUpdate(this.SourceContainerClass, vector3_, this.Bool_3);
		}
		if (this.Bool_3)
		{
			base.UpdateOcclusionEffects(this.SourceContainerClass, true);
			this.Bool_4 = true;
		}
		base.OnUpdate();
	}

	// Token: 0x06005745 RID: 22341 RVA: 0x003E3990 File Offset: 0x003E1B90
	public override void OnLateUpdate()
	{
		if (!this.SourceContainerClass.IsValid)
		{
			return;
		}
		this.Gclass1128_1.ManualLateUpdate();
		if (!base.Boolean_0)
		{
			this.Gclass1128_0.ManualLateUpdate();
		}
		if (this.Bool_4)
		{
			base.UpdateOcclusionEffects(this.SourceContainerClass, true);
			this.Bool_3 = false;
			this.Bool_4 = false;
		}
		base.OnLateUpdate();
	}

	// Token: 0x06005746 RID: 22342 RVA: 0x003E39F4 File Offset: 0x003E1BF4
	public override void OnUpdateOcclusionEffects(SourceContainerClass sourceContainer, bool updateImmediately = false)
	{
		if (!this.method_9())
		{
			base.ForceUpdate();
		}
		Vector3 currentPosition = sourceContainer.CurrentPosition;
		if (sourceContainer.IsOutOfHearingRangeWithOffset(5f))
		{
			return;
		}
		float score = this.Gclass1128_1.GetScore();
		float num = this.AudioOcclusionSettings_0.commonSettings.smoothingFactor * Time.deltaTime;
		this.Float_4 = ((score <= 0f) ? Mathf.MoveTowards(this.Float_4, 0f, num) : Mathf.Lerp(this.Float_4, score, Mathf.Clamp01(num)));
		this.Float_4 = Mathf.Clamp01(this.Float_4);
		base.PropagationEffect = this.Float_4;
		float score2 = this.Gclass1128_0.GetScore();
		this.Float_5 = ((score2 <= 0f || score > 0f) ? Mathf.MoveTowards(this.Float_5, 0f, num) : Mathf.Lerp(this.Float_5, score2, Mathf.Clamp01(num)));
		this.Float_5 = Mathf.Clamp01(this.Float_5);
		base.ObstructionEffect = this.Float_5;
		if (base.Boolean_0 != this.Bool_1)
		{
			Vector3 positionOffset = base.Boolean_0 ? Vector3.zero : new Vector3(0f, this.AudioOcclusionSettings_0.commonSettings.playerObstructionYOffset, 0f);
			this.SourceContainerClass.SetPositionOffset(positionOffset);
			this.Gclass1128_0.Reset();
			this.Bool_1 = base.Boolean_0;
		}
		bool flag = base.Boolean_0 != this.Bool_2;
		bool flag2 = base.Boolean_0 ? (Mathf.Abs(this.Float_4 - this.Float_6) > this.AudioOcclusionSettings_0.commonSettings.effectChangeThreshold) : (Mathf.Abs(this.Float_5 - this.Float_7) > this.AudioOcclusionSettings_0.commonSettings.effectChangeThreshold);
		bool flag3 = updateImmediately || flag || flag2;
		this.Bool_2 = base.Boolean_0;
		this.Float_6 = this.Float_4;
		this.Float_7 = this.Float_5;
		if (!flag3)
		{
			this.method_8(sourceContainer);
			base.method_5(sourceContainer);
			return;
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

	// Token: 0x06005747 RID: 22343 RVA: 0x003E3C48 File Offset: 0x003E1E48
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

	// Token: 0x06005748 RID: 22344 RVA: 0x003E3C88 File Offset: 0x003E1E88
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

	// Token: 0x06005749 RID: 22345 RVA: 0x003E3CCC File Offset: 0x003E1ECC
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

	// Token: 0x0600574A RID: 22346 RVA: 0x001B26B1 File Offset: 0x001B08B1
	public bool method_9()
	{
		return base.Boolean_0 != this.SpatialAudioSystem_1.IsSourceInListenerRoom(this.SourceContainerClass);
	}

	// Token: 0x0600574B RID: 22347 RVA: 0x003E3D30 File Offset: 0x003E1F30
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

	// Token: 0x04004CDC RID: 19676
	[NonSerialized]
	public AudioOcclusionSettings AudioOcclusionSettings_0;

	// Token: 0x04004CDD RID: 19677
	[NonSerialized]
	public float Float_4;

	// Token: 0x04004CDE RID: 19678
	[NonSerialized]
	public float Float_5;

	// Token: 0x04004CDF RID: 19679
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04004CE0 RID: 19680
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04004CE1 RID: 19681
	[NonSerialized]
	public float Float_6 = -1f;

	// Token: 0x04004CE2 RID: 19682
	[NonSerialized]
	public float Float_7 = -1f;

	// Token: 0x04004CE3 RID: 19683
	[NonSerialized]
	public Dictionary<int, GClass1127> Dictionary_0 = new Dictionary<int, GClass1127>(20);

	// Token: 0x04004CE4 RID: 19684
	[NonSerialized]
	public GClass1128 Gclass1128_0;

	// Token: 0x04004CE5 RID: 19685
	[NonSerialized]
	public GClass1128 Gclass1128_1;

	// Token: 0x04004CE6 RID: 19686
	[NonSerialized]
	public SpatialAudioSystem SpatialAudioSystem_1;

	// Token: 0x04004CE7 RID: 19687
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04004CE8 RID: 19688
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04004CE9 RID: 19689
	[NonSerialized]
	public Action Action_0;
}

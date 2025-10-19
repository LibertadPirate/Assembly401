using System;
using System.Runtime.CompilerServices;
using Audio.Effects;
using Audio.SpatialSystem;
using EFT;
using UnityEngine;

// Token: 0x02000AA5 RID: 2725
public abstract class GClass1141 : GInterface87, GInterface86
{
	// Token: 0x06005782 RID: 22402 RVA: 0x001B28C7 File Offset: 0x001B0AC7
	public static GClass1141 Create(Transform listenerTransform, EOcclusionTest test, LoggerClass logger)
	{
		return GClass1148.Create(listenerTransform, test, logger);
	}

	// Token: 0x06005783 RID: 22403 RVA: 0x003E5034 File Offset: 0x003E3234
	public GClass1141(SpatialAudioSystem audioSystem, Transform listenerTransform, LoggerClass logger)
	{
		this.SpatialAudioSystem_0 = audioSystem;
		this.Transform_0 = listenerTransform;
		this.LoggerClass = logger;
		this.SourceContainerClass = new SourceContainerClass();
		this.Gclass1156_0 = new GClass1156();
		this.Gclass1154_0 = new GClass1154();
		this.Gclass1153_0 = new GClass1153(listenerTransform);
		this.Gclass1155_0 = new GClass1155(this.Gclass1156_0, this.LoggerClass);
		this.Gclass1161_0 = new GClass1161();
	}

	// Token: 0x17000C8D RID: 3213
	// (get) Token: 0x06005784 RID: 22404 RVA: 0x001B28D1 File Offset: 0x001B0AD1
	public Vector3 Vector3_0
	{
		get
		{
			if (!(GamePlayerOwner.MyPlayer == null))
			{
				return GamePlayerOwner.MyPlayer.PlayerColliderPointOnCenterAxis(0.5f);
			}
			return this.Transform_0.position;
		}
	}

	// Token: 0x17000C8E RID: 3214
	// (get) Token: 0x06005785 RID: 22405 RVA: 0x001B28FB File Offset: 0x001B0AFB
	// (set) Token: 0x06005786 RID: 22406 RVA: 0x001B2903 File Offset: 0x001B0B03
	public float PropagationEffect { get; set; }

	// Token: 0x17000C8F RID: 3215
	// (get) Token: 0x06005787 RID: 22407 RVA: 0x001B290C File Offset: 0x001B0B0C
	// (set) Token: 0x06005788 RID: 22408 RVA: 0x001B2914 File Offset: 0x001B0B14
	public float ObstructionEffect { get; set; }

	// Token: 0x17000C90 RID: 3216
	// (get) Token: 0x06005789 RID: 22409 RVA: 0x001B291D File Offset: 0x001B0B1D
	// (set) Token: 0x0600578A RID: 22410 RVA: 0x001B2925 File Offset: 0x001B0B25
	public float OcclusionEffect { get; set; }

	// Token: 0x17000C91 RID: 3217
	// (get) Token: 0x0600578B RID: 22411 RVA: 0x001B292E File Offset: 0x001B0B2E
	public bool Boolean_0
	{
		get
		{
			return this.PropagationEffect > 0f;
		}
	}

	// Token: 0x0600578C RID: 22412 RVA: 0x001B293D File Offset: 0x001B0B3D
	public void ForceUpdate()
	{
		this.OnForceUpdate();
	}

	// Token: 0x0600578D RID: 22413 RVA: 0x001B2945 File Offset: 0x001B0B45
	public virtual void OnForceUpdate()
	{
	}

	// Token: 0x0600578E RID: 22414 RVA: 0x001B2947 File Offset: 0x001B0B47
	public virtual void SetAudioSourceContainer(SourceContainerClass sourceContainer)
	{
		this.SourceContainerClass = sourceContainer;
	}

	// Token: 0x0600578F RID: 22415 RVA: 0x001B2950 File Offset: 0x001B0B50
	public void UpdateOcclusionEffects(SourceContainerClass container, bool updateImmediately = false)
	{
		if (!this.Bool_0 && container.IsValid)
		{
			this.OnUpdateOcclusionEffects(container, updateImmediately);
			return;
		}
	}

	// Token: 0x06005790 RID: 22416 RVA: 0x001B296B File Offset: 0x001B0B6B
	public void ManualUpdate()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.OnUpdate();
	}

	// Token: 0x06005791 RID: 22417 RVA: 0x001B297C File Offset: 0x001B0B7C
	public void ManualLateUpdate()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.OnLateUpdate();
	}

	// Token: 0x06005792 RID: 22418 RVA: 0x001B298D File Offset: 0x001B0B8D
	public virtual void OnUpdateOcclusionEffects(SourceContainerClass sourceContainer, bool updateImmediately = false)
	{
	}

	// Token: 0x06005793 RID: 22419 RVA: 0x001B298F File Offset: 0x001B0B8F
	public virtual void OnUpdate()
	{
	}

	// Token: 0x06005794 RID: 22420 RVA: 0x001B2991 File Offset: 0x001B0B91
	public virtual void OnLateUpdate()
	{
	}

	// Token: 0x06005795 RID: 22421 RVA: 0x003E50B8 File Offset: 0x003E32B8
	public virtual void CalculateFinalOcclusionParams(ISpatialAudioRoom currentSourceRoom, BetterSource source, Vector3 sourcePos)
	{
		AudioGroupOcclusionSettings spatialSettings = source.SpatialSettings;
		Vector3 vector3_ = this.Vector3_0;
		this.OcclusionEffect = Mathf.Clamp01(this.CalculateTotalEffect() * this.SpatialAudioSystem_0.GetEnvironmentFactor(currentSourceRoom, spatialSettings));
		AnimationCurve curve = this.Boolean_0 ? spatialSettings.propagationEQPreset.lpfSettings.distanceCurve : spatialSettings.obstructionEQPreset.lpfSettings.distanceCurve;
		AnimationCurve curve2 = this.Boolean_0 ? spatialSettings.propagationEQPreset.hpfSettings.distanceCurve : spatialSettings.obstructionEQPreset.hpfSettings.distanceCurve;
		this.Gclass1127_0.IsolationFactor = this.SpatialAudioSystem_0.GetIsolationFactor(currentSourceRoom);
		this.Gclass1127_0.DistancePercentage = this.Gclass1154_0.Compute(vector3_, source, this.LoggerClass);
		this.Gclass1127_0.DistanceHiCutFrequency = this.method_2(curve);
		this.Gclass1127_0.DistanceLowCutFrequency = this.method_2(curve2);
		this.Gclass1127_0.ObstructionVolumeFactor = this.method_3(spatialSettings.obstructionEQPreset.volumeCurve, this.ObstructionEffect);
		this.Gclass1127_0.PropagationVolumeFactor = this.method_3(spatialSettings.propagationEQPreset.volumeCurve, this.PropagationEffect);
		this.Gclass1127_0.OcclusionVolumeFactor = this.method_0(currentSourceRoom, sourcePos, vector3_, spatialSettings);
		this.Gclass1127_0.OcclusionRolloffScale = this.method_4(spatialSettings.rolloffScale);
		float lowPassResonance;
		float highPassResonance;
		this.Gclass1161_0.Compute(vector3_, sourcePos, spatialSettings, this.Boolean_0, out lowPassResonance, out highPassResonance);
		this.Gclass1127_0.LowPassResonance = lowPassResonance;
		this.Gclass1127_0.HighPassResonance = highPassResonance;
	}

	// Token: 0x06005796 RID: 22422 RVA: 0x003E5244 File Offset: 0x003E3444
	public virtual void ApplyOcclusionToSource(BetterSource source, bool updateImmediately = false)
	{
		AudioGroupOcclusionSettings spatialSettings = source.SpatialSettings;
		GStruct89 w = this.Gclass1153_0.Calculate(source.Position);
		float heightDistance = Mathf.Abs(source.Position.y - this.Transform_0.position.y);
		bool isInDiffEvn = this.SpatialAudioSystem_0.IsSourceAndListenerInDiffEnvironment(this.SourceContainerClass.CurrentAudioRoom);
		AudioOcclusionEQPreset audioOcclusionEQPreset = this.Boolean_0 ? spatialSettings.propagationEQPreset : spatialSettings.obstructionEQPreset;
		GStruct89 influencedWeights = this.Gclass1153_0.Influence(w, audioOcclusionEQPreset.rotationCoefficient, audioOcclusionEQPreset.distanceCoefficient, this.Gclass1127_0.DistancePercentage);
		float cutoffFreq;
		float cutoffFreq2;
		this.Gclass1155_0.Compute(audioOcclusionEQPreset, this.OcclusionEffect, influencedWeights, heightDistance, this.Boolean_0, this.SpatialAudioSystem_0.OcclusionSettings.commonSettings.floorHeight, this.Gclass1127_0.IsolationFactor, isInDiffEvn, out cutoffFreq, out cutoffFreq2);
		source.SetOcclusionVolumeFactor(this.Gclass1127_0.OcclusionVolumeFactor);
		source.SetOcclusionRolloffScale(this.Gclass1127_0.OcclusionRolloffScale);
		source.SetLowPassFilterParameters(cutoffFreq, this.Gclass1127_0.LowPassResonance, updateImmediately);
		source.SetHighPassFilterParameters(cutoffFreq2, this.Gclass1127_0.HighPassResonance, updateImmediately);
	}

	// Token: 0x06005797 RID: 22423 RVA: 0x001B2993 File Offset: 0x001B0B93
	public virtual float CalculateTotalEffect()
	{
		return Mathf.Clamp01(this.Boolean_0 ? this.PropagationEffect : this.ObstructionEffect);
	}

	// Token: 0x06005798 RID: 22424 RVA: 0x003E5370 File Offset: 0x003E3570
	public float method_0(ISpatialAudioRoom sourceRoom, Vector3 sourcePos, Vector3 listenerPos, AudioGroupOcclusionSettings settings)
	{
		bool isInDiffEnv = this.SpatialAudioSystem_0.IsSourceAndListenerInDiffEnvironment(sourceRoom);
		if (this.Boolean_0)
		{
			this.Gclass1127_0.PropagationVolumeFactor = this.method_1(sourceRoom, settings.propagationEQPreset, this.Gclass1127_0.PropagationVolumeFactor, isInDiffEnv, this.Gclass1127_0.IsolationFactor);
		}
		float heightDiff = Mathf.Abs(sourcePos.y - listenerPos.y);
		float time = this.Gclass1156_0.Compute(heightDiff, this.SpatialAudioSystem_0.OcclusionSettings.commonSettings.floorHeight, this.LoggerClass);
		float num = this.Boolean_0 ? settings.propagationEQPreset.heightVolumeCurve.Evaluate(time) : settings.obstructionEQPreset.heightVolumeCurve.Evaluate(time);
		if (this.Boolean_0)
		{
			num = Mathf.Lerp(1f, num, GClass2313.LogarithmicInterpolation(this.OcclusionEffect));
			this.Gclass1127_0.PropagationVolumeFactor = Mathf.Clamp01(this.Gclass1127_0.PropagationVolumeFactor * num);
		}
		else
		{
			this.Gclass1127_0.ObstructionVolumeFactor = Mathf.Clamp01(this.Gclass1127_0.ObstructionVolumeFactor * num);
		}
		if (!this.Boolean_0)
		{
			return this.Gclass1127_0.ObstructionVolumeFactor;
		}
		return this.Gclass1127_0.PropagationVolumeFactor;
	}

	// Token: 0x06005799 RID: 22425 RVA: 0x003E54A8 File Offset: 0x003E36A8
	public float method_1(ISpatialAudioRoom sourceRoom, AudioOcclusionEQPreset preset, float baseVol, bool isInDiffEnv, float isolationFactor)
	{
		baseVol = Mathf.Max(baseVol, preset.environmentVolumeThresholds.baseValue);
		if (isInDiffEnv)
		{
			float b = sourceRoom.Type.IsOutdoor() ? preset.environmentVolumeThresholds.outdoorToIndoor : preset.environmentVolumeThresholds.indoorToOutdoor;
			baseVol = Mathf.Max(baseVol, b);
			baseVol = Mathf.Lerp(baseVol, preset.environmentVolumeThresholds.diffEnvironmentIsolated, isolationFactor);
		}
		else if (sourceRoom.IsIsolated != this.SpatialAudioSystem_0.ListenerCurrentRoom.IsIsolated)
		{
			baseVol = Mathf.Lerp(baseVol, preset.environmentVolumeThresholds.diffRoomsTypeIsolated, isolationFactor);
		}
		else
		{
			baseVol = Mathf.Lerp(baseVol, preset.environmentVolumeThresholds.indoorIsolated, isolationFactor);
		}
		return baseVol;
	}

	// Token: 0x0600579A RID: 22426 RVA: 0x001B29B0 File Offset: 0x001B0BB0
	public float method_2(AnimationCurve curve)
	{
		return curve.Evaluate(this.Gclass1127_0.DistancePercentage);
	}

	// Token: 0x0600579B RID: 22427 RVA: 0x001B29C3 File Offset: 0x001B0BC3
	public float method_3(AnimationCurve volumeCurve, float value)
	{
		if (value <= 0f)
		{
			return 1f;
		}
		return volumeCurve.Evaluate(value);
	}

	// Token: 0x0600579C RID: 22428 RVA: 0x001B29DA File Offset: 0x001B0BDA
	public float method_4(float maxScale)
	{
		if (this.Boolean_0 && maxScale < 1f)
		{
			return Mathf.Lerp(maxScale, 1f, this.OcclusionEffect);
		}
		return 1f;
	}

	// Token: 0x0600579D RID: 22429 RVA: 0x001B2A03 File Offset: 0x001B0C03
	public void method_5(SourceContainerClass container)
	{
		if (!container.IsValid)
		{
			return;
		}
		container.UpdateOcclusionData(this);
	}

	// Token: 0x0600579E RID: 22430 RVA: 0x001B2A15 File Offset: 0x001B0C15
	public virtual void Dispose()
	{
		this.Gclass1127_0.Dispose();
		this.Bool_0 = true;
	}

	// Token: 0x04004D09 RID: 19721
	[NonSerialized]
	public const float Float_0 = 5f;

	// Token: 0x04004D0A RID: 19722
	[NonSerialized]
	public GClass1127 Gclass1127_0 = new GClass1127();

	// Token: 0x04004D0B RID: 19723
	[NonSerialized]
	public SpatialAudioSystem SpatialAudioSystem_0;

	// Token: 0x04004D0C RID: 19724
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04004D0D RID: 19725
	[NonSerialized]
	public LoggerClass LoggerClass;

	// Token: 0x04004D0E RID: 19726
	[NonSerialized]
	public SourceContainerClass SourceContainerClass;

	// Token: 0x04004D0F RID: 19727
	[NonSerialized]
	public GClass1156 Gclass1156_0;

	// Token: 0x04004D10 RID: 19728
	[NonSerialized]
	public GClass1154 Gclass1154_0;

	// Token: 0x04004D11 RID: 19729
	[NonSerialized]
	public GClass1153 Gclass1153_0;

	// Token: 0x04004D12 RID: 19730
	[NonSerialized]
	public GClass1155 Gclass1155_0;

	// Token: 0x04004D13 RID: 19731
	[NonSerialized]
	public GClass1161 Gclass1161_0;

	// Token: 0x04004D14 RID: 19732
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004D15 RID: 19733
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x04004D16 RID: 19734
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x04004D17 RID: 19735
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;
}

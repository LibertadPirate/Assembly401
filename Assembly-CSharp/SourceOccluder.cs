using System;
using System.Collections.Generic;
using Audio.AmbientSubsystem;
using Audio.SpatialSystem;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000721 RID: 1825
public class SourceOccluder : MonoBehaviour
{
	// Token: 0x06003C25 RID: 15397 RVA: 0x0019F65F File Offset: 0x0019D85F
	public void Awake()
	{
		if (this._sources.Length == 0)
		{
			this.CollectSources();
		}
		if (SpatialAudioSystem.Initialized)
		{
			this.method_0();
			return;
		}
		this.action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3576>(new Action<GClass3576>(this.method_1));
	}

	// Token: 0x06003C26 RID: 15398 RVA: 0x0019F69A File Offset: 0x0019D89A
	public void method_0()
	{
		this.spatialAudioSystem_0 = MonoBehaviourSingleton<SpatialAudioSystem>.Instance;
		this.method_2();
		this.method_3();
		this.bool_0 = true;
	}

	// Token: 0x06003C27 RID: 15399 RVA: 0x0019F6BA File Offset: 0x0019D8BA
	public void method_1(GClass3576 initEvent)
	{
		this.method_0();
	}

	// Token: 0x06003C28 RID: 15400 RVA: 0x0019F6C2 File Offset: 0x0019D8C2
	public void CollectSources()
	{
		this._sources = base.GetComponentsInChildren<AudioSource>();
	}

	// Token: 0x06003C29 RID: 15401 RVA: 0x0036144C File Offset: 0x0035F64C
	public void method_2()
	{
		bool flag = this._customOutputGroup != null;
		bool flag2 = this._includeInAudioCulling && MonoBehaviourSingleton<AmbientAudioSystem>.Instantiated;
		foreach (AudioSource audioSource in this._sources)
		{
			if (flag)
			{
				audioSource.outputAudioMixerGroup = this._customOutputGroup;
			}
			if (flag2)
			{
				MonoBehaviourSingleton<AmbientAudioSystem>.Instance.RegisterInAudioCulling(audioSource, audioSource.loop);
			}
		}
	}

	// Token: 0x06003C2A RID: 15402 RVA: 0x003614B8 File Offset: 0x0035F6B8
	public void method_3()
	{
		this.betterSource_0 = new BetterSource[this._sources.Length];
		for (int i = 0; i < this._sources.Length; i++)
		{
			AudioSource audioSource = this._sources[i];
			SimpleSource simpleSource = MonoBehaviourSingleton<BetterAudio>.Instance.CreateBetterSourceWithParentSettings<SimpleSource>(audioSource, this._groupType, this._enabledLowPassFilter, this._enabledHighPassFilter);
			simpleSource.UpdateVolume = this._allowSourceVolumeUpdate;
			if (simpleSource.EnableSpatialization)
			{
				simpleSource.EnableReverb = this._enabledReverb;
			}
			this.betterSource_0[i] = simpleSource;
			if (this._customOutputGroup != null)
			{
				simpleSource.SetMixerGroup(this._customOutputGroup);
			}
			int num = this.spatialAudioSystem_0.ProcessSourceOcclusion(simpleSource, this._occlusionTest, default(Vector3));
			this.spatialAudioSystem_0.PauseContainerUpdate(num);
			this.dictionary_0[audioSource.GetInstanceID()] = num;
		}
	}

	// Token: 0x06003C2B RID: 15403 RVA: 0x00361598 File Offset: 0x0035F798
	public void LateUpdate()
	{
		if (!this.bool_0)
		{
			return;
		}
		this.int_0 = (this.int_0 + 1) % this.UpdateEveryFrames;
		for (int i = this.int_0; i < this._sources.Length; i += this.UpdateEveryFrames)
		{
			AudioSource audioSource = this._sources[i];
			int containerID;
			if (this.dictionary_0.TryGetValue(audioSource.GetInstanceID(), out containerID))
			{
				if (!audioSource.isActiveAndEnabled)
				{
					this.spatialAudioSystem_0.PauseContainerUpdate(containerID);
				}
				else
				{
					this.spatialAudioSystem_0.ResumeContainerUpdate(containerID);
				}
			}
		}
	}

	// Token: 0x06003C2C RID: 15404 RVA: 0x00361620 File Offset: 0x0035F820
	public void OnDestroy()
	{
		this.dictionary_0.Clear();
		Action action = this.action_0;
		if (action != null)
		{
			action();
		}
		if (this._includeInAudioCulling && MonoBehaviourSingleton<AmbientAudioSystem>.Instantiated)
		{
			foreach (AudioSource source in this._sources)
			{
				MonoBehaviourSingleton<AmbientAudioSystem>.Instance.RemoveFromAudioCulling(source);
			}
		}
	}

	// Token: 0x0400319F RID: 12703
	[SerializeField]
	private AudioMixerGroup _customOutputGroup;

	// Token: 0x040031A0 RID: 12704
	[SerializeField]
	private AudioSource[] _sources;

	// Token: 0x040031A1 RID: 12705
	[SerializeField]
	private bool _includeInAudioCulling = true;

	// Token: 0x040031A2 RID: 12706
	[SerializeField]
	private BetterAudio.AudioSourceGroupType _groupType = BetterAudio.AudioSourceGroupType.Environment;

	// Token: 0x040031A3 RID: 12707
	[SerializeField]
	private EOcclusionTest _occlusionTest = EOcclusionTest.ContinuousPropagated;

	// Token: 0x040031A4 RID: 12708
	[SerializeField]
	private bool _enabledLowPassFilter = true;

	// Token: 0x040031A5 RID: 12709
	[SerializeField]
	private bool _enabledHighPassFilter = true;

	// Token: 0x040031A6 RID: 12710
	[SerializeField]
	private bool _allowSourceVolumeUpdate = true;

	// Token: 0x040031A7 RID: 12711
	[SerializeField]
	private bool _enabledReverb;

	// Token: 0x040031A8 RID: 12712
	public int UpdateEveryFrames = 20;

	// Token: 0x040031A9 RID: 12713
	private int int_0;

	// Token: 0x040031AA RID: 12714
	private readonly Dictionary<int, int> dictionary_0 = new Dictionary<int, int>();

	// Token: 0x040031AB RID: 12715
	private BetterSource[] betterSource_0 = Array.Empty<BetterSource>();

	// Token: 0x040031AC RID: 12716
	private SpatialAudioSystem spatialAudioSystem_0;

	// Token: 0x040031AD RID: 12717
	private bool bool_0;

	// Token: 0x040031AE RID: 12718
	private Action action_0;
}

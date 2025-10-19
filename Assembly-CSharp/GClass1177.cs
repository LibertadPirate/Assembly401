using System;
using System.Runtime.CompilerServices;
using Audio.ConfiguredAudioPlayer;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000B0A RID: 2826
public class GClass1177 : GInterface90
{
	// Token: 0x060059DA RID: 23002 RVA: 0x001B40A7 File Offset: 0x001B22A7
	public GClass1177(BetterAudio betterAudio, BetterAudio.AudioSourceGroupType groupType, AudioMixerGroup mixerGroup)
	{
		this.BetterSource_0 = betterAudio.GetSource(groupType, true, true);
		this.BetterSource_0.SetMixerGroup(mixerGroup);
		this.BetterAudio_0 = betterAudio;
		this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Idle;
	}

	// Token: 0x060059DB RID: 23003 RVA: 0x003EDAE8 File Offset: 0x003EBCE8
	public void method_0(AudioClipConfig config)
	{
		this.BetterSource_0.SetClip(0, config.clip);
		this.BetterSource_0.SetBaseVolume(config.volume);
		this.BetterSource_0.SetPitch(config.pitch);
		this.BetterSource_0.Loop = config.loop;
		this.BetterSource_0.Play(config.clip, null, 1f, config.volume, true, !config.loop);
	}

	// Token: 0x060059DC RID: 23004 RVA: 0x003EDB64 File Offset: 0x003EBD64
	public void Play(AudioClipConfig config)
	{
		if (this.EplayerState_0 == Audio.ConfiguredAudioPlayer.EPlayerState.Uninitialized)
		{
			return;
		}
		if (config.clip == null)
		{
			GClass722.Instance.LogError(string.Format("Failed play {0}, clip is null", typeof(GClass1177)), Array.Empty<object>());
			return;
		}
		if (config.Equals(this.AudioClipConfig_0))
		{
			return;
		}
		if (this.EplayerState_0 != Audio.ConfiguredAudioPlayer.EPlayerState.Idle)
		{
			this.Stop(true, null);
		}
		this.method_0(config);
		this.AudioClipConfig_0 = config;
		if (config.fadeInTime > 0f)
		{
			this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Fading;
			this.BetterSource_0.VolumeFadeIn(config.fadeInTime, new Action(this.method_3));
			return;
		}
		this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Playing;
	}

	// Token: 0x060059DD RID: 23005 RVA: 0x003EDC14 File Offset: 0x003EBE14
	public void Stop(bool allowFadeout = false, Action onStopped = null)
	{
		GClass1177.Class809 @class = new GClass1177.Class809();
		@class.gclass1177_0 = this;
		@class.onStopped = onStopped;
		if (this.EplayerState_0 == Audio.ConfiguredAudioPlayer.EPlayerState.Uninitialized)
		{
			return;
		}
		if (allowFadeout && this.AudioClipConfig_0 != null && this.AudioClipConfig_0.fadeOutTime > 0f)
		{
			this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Fading;
			BetterSource betterSource_ = this.BetterSource_0;
			if (betterSource_ == null)
			{
				return;
			}
			betterSource_.VolumeFadeOut(this.AudioClipConfig_0.fadeOutTime, new Action(@class.method_0));
			return;
		}
		else
		{
			BetterSource betterSource_2 = this.BetterSource_0;
			if (betterSource_2 != null)
			{
				betterSource_2.Stop(0f);
			}
			this.AudioClipConfig_0 = null;
			this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Idle;
			Action onStopped2 = @class.onStopped;
			if (onStopped2 == null)
			{
				return;
			}
			onStopped2();
			return;
		}
	}

	// Token: 0x060059DE RID: 23006 RVA: 0x001B40D8 File Offset: 0x001B22D8
	public void method_1(Action onStopped = null)
	{
		BetterSource betterSource_ = this.BetterSource_0;
		if (betterSource_ != null)
		{
			betterSource_.Stop(0f);
		}
		this.AudioClipConfig_0 = null;
		this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Idle;
		if (onStopped != null)
		{
			onStopped();
		}
	}

	// Token: 0x060059DF RID: 23007 RVA: 0x003EDCC8 File Offset: 0x003EBEC8
	public void Release(bool allowFadeout = false, Action onReleased = null)
	{
		GClass1177.Class810 @class = new GClass1177.Class810();
		@class.onReleased = onReleased;
		if (this.EplayerState_0 == Audio.ConfiguredAudioPlayer.EPlayerState.Uninitialized)
		{
			return;
		}
		if (this.BetterAudio_0 != null && this.BetterSource_0 != null)
		{
			this.Stop(allowFadeout, new Action(@class.method_0));
			this.method_2(this.BetterSource_0, allowFadeout);
			return;
		}
		Action onReleased2 = @class.onReleased;
		if (onReleased2 == null)
		{
			return;
		}
		onReleased2();
	}

	// Token: 0x060059E0 RID: 23008 RVA: 0x003EDD38 File Offset: 0x003EBF38
	public void method_2(BetterSource source, bool allowFadeout)
	{
		if (source == null)
		{
			return;
		}
		if (!allowFadeout)
		{
			source.Release();
			return;
		}
		AudioClipConfig audioClipConfig_ = this.AudioClipConfig_0;
		float num = (audioClipConfig_ != null) ? audioClipConfig_.fadeOutTime : 0f;
		this.BetterAudio_0.AddToAudioSourceQueue(source, AudioSettings.dspTime + (double)num);
	}

	// Token: 0x060059E1 RID: 23009 RVA: 0x001B4107 File Offset: 0x001B2307
	[CompilerGenerated]
	public void method_3()
	{
		this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Playing;
	}

	// Token: 0x04004FB6 RID: 20406
	[NonSerialized]
	public Audio.ConfiguredAudioPlayer.EPlayerState EplayerState_0;

	// Token: 0x04004FB7 RID: 20407
	[NonSerialized]
	public BetterSource BetterSource_0;

	// Token: 0x04004FB8 RID: 20408
	[NonSerialized]
	public AudioClipConfig AudioClipConfig_0;

	// Token: 0x04004FB9 RID: 20409
	[NonSerialized]
	public BetterAudio BetterAudio_0;

	// Token: 0x020026BD RID: 9917
	[CompilerGenerated]
	public class Class809
	{
		// Token: 0x06011A75 RID: 72309 RVA: 0x00237B82 File Offset: 0x00235D82
		public void method_0()
		{
			this.gclass1177_0.method_1(this.onStopped);
		}

		// Token: 0x0400E1F1 RID: 57841
		public GClass1177 gclass1177_0;

		// Token: 0x0400E1F2 RID: 57842
		public Action onStopped;
	}

	// Token: 0x020026BE RID: 9918
	[CompilerGenerated]
	public class Class810
	{
		// Token: 0x06011A77 RID: 72311 RVA: 0x00237B9D File Offset: 0x00235D9D
		public void method_0()
		{
			Action action = this.onReleased;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400E1F3 RID: 57843
		public Action onReleased;
	}
}

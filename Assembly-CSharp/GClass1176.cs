using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.ConfiguredAudioPlayer;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000B07 RID: 2823
public class GClass1176 : GInterface90
{
	// Token: 0x060059CB RID: 22987 RVA: 0x003ED790 File Offset: 0x003EB990
	public GClass1176(BetterAudio betterAudio, BetterAudio.AudioSourceGroupType groupType, AudioMixerGroup mixerGroup)
	{
		this.BetterAudio_0 = betterAudio;
		this.MonoBehaviour_0 = betterAudio;
		this.BetterSource_0 = betterAudio.GetSource(groupType, true, true);
		this.BetterSource_1 = betterAudio.GetSource(groupType, true, true);
		this.BetterSource_0.SetMixerGroup(mixerGroup);
		this.BetterSource_1.SetMixerGroup(mixerGroup);
		this.BetterSource_2 = this.BetterSource_0;
		this.BetterSource_3 = this.BetterSource_1;
		this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Idle;
	}

	// Token: 0x060059CC RID: 22988 RVA: 0x003ED814 File Offset: 0x003EBA14
	public void method_0(BetterSource source, AudioClipConfig config)
	{
		source.SetClip(0, config.clip);
		source.SetBaseVolume(config.volume);
		source.SetPitch(config.pitch);
		source.Loop = config.loop;
		source.Play(config.clip, null, 1f, config.volume, true, !config.loop);
	}

	// Token: 0x060059CD RID: 22989 RVA: 0x001B401A File Offset: 0x001B221A
	public void method_1(AudioClipConfig config)
	{
		this.Queue_0.Clear();
		this.Queue_0.Enqueue(config);
	}

	// Token: 0x060059CE RID: 22990 RVA: 0x001B4033 File Offset: 0x001B2233
	public AudioClipConfig method_2()
	{
		if (this.Queue_0.Count <= 0)
		{
			return null;
		}
		return this.Queue_0.Dequeue();
	}

	// Token: 0x060059CF RID: 22991 RVA: 0x003ED874 File Offset: 0x003EBA74
	public void Play(AudioClipConfig config)
	{
		if (this.EplayerState_0 == Audio.ConfiguredAudioPlayer.EPlayerState.Uninitialized)
		{
			return;
		}
		if (((config != null) ? config.clip : null) == null)
		{
			GClass722.Instance.LogError(string.Format("Failed play {0}, clip is null", typeof(GClass1176)), Array.Empty<object>());
			return;
		}
		if (config.Equals(this.AudioClipConfig_0))
		{
			return;
		}
		if (this.EplayerState_0 == Audio.ConfiguredAudioPlayer.EPlayerState.Transitioning)
		{
			this.method_1(config);
			return;
		}
		if (this.MonoBehaviour_0 == null)
		{
			GClass722.Instance.LogError("Coroutine runner not found, cannot start audio transition.", Array.Empty<object>());
			return;
		}
		this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Transitioning;
		this.Coroutine_0 = this.MonoBehaviour_0.StartCoroutine(this.method_3(config));
	}

	// Token: 0x060059D0 RID: 22992 RVA: 0x001B4050 File Offset: 0x001B2250
	public IEnumerator method_3(AudioClipConfig newConfig)
	{
		AudioClipConfig audioClipConfig_ = this.AudioClipConfig_0;
		if (audioClipConfig_ != null)
		{
			this.method_0(this.BetterSource_3, newConfig);
			this.BetterSource_3.VolumeFadeIn(newConfig.fadeInTime, null);
			this.BetterSource_2.VolumeFadeOut(audioClipConfig_.fadeOutTime, null);
			float seconds = Mathf.Max(newConfig.fadeInTime, audioClipConfig_.fadeOutTime);
			yield return new WaitForSeconds(seconds);
			BetterSource betterSource_ = this.BetterSource_3;
			BetterSource betterSource_2 = this.BetterSource_2;
			this.BetterSource_2 = betterSource_;
			this.BetterSource_3 = betterSource_2;
			this.BetterSource_3.Stop(0f);
		}
		else
		{
			this.method_0(this.BetterSource_2, newConfig);
			this.BetterSource_2.VolumeFadeIn(newConfig.fadeInTime, null);
			yield return new WaitForSeconds(newConfig.fadeInTime);
		}
		this.Coroutine_0 = null;
		this.AudioClipConfig_0 = newConfig;
		this.method_4();
		yield break;
	}

	// Token: 0x060059D1 RID: 22993 RVA: 0x003ED924 File Offset: 0x003EBB24
	public void method_4()
	{
		AudioClipConfig audioClipConfig = this.method_2();
		if (audioClipConfig != null)
		{
			this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Idle;
			this.Play(audioClipConfig);
			return;
		}
		this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Idle;
	}

	// Token: 0x060059D2 RID: 22994 RVA: 0x003ED958 File Offset: 0x003EBB58
	public void Stop(bool allowFadeout = false, Action onStopped = null)
	{
		GClass1176.Class806 @class = new GClass1176.Class806();
		@class.gclass1176_0 = this;
		@class.onStopped = onStopped;
		if (this.EplayerState_0 == Audio.ConfiguredAudioPlayer.EPlayerState.Uninitialized)
		{
			return;
		}
		bool flag = this.EplayerState_0 == Audio.ConfiguredAudioPlayer.EPlayerState.Transitioning;
		this.Queue_0.Clear();
		if (this.Coroutine_0 != null)
		{
			this.MonoBehaviour_0.StopCoroutine(this.Coroutine_0);
			this.Coroutine_0 = null;
		}
		if (allowFadeout && this.AudioClipConfig_0 != null)
		{
			if (flag)
			{
				this.BetterSource_3.Stop(0f);
			}
			this.BetterSource_2.VolumeFadeOut(this.AudioClipConfig_0.fadeOutTime, new Action(@class.method_0));
			return;
		}
		this.method_7();
		this.AudioClipConfig_0 = null;
		this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Idle;
		Action onStopped2 = @class.onStopped;
		if (onStopped2 == null)
		{
			return;
		}
		onStopped2();
	}

	// Token: 0x060059D3 RID: 22995 RVA: 0x001B4066 File Offset: 0x001B2266
	public void method_5(Action onStopped = null)
	{
		this.method_7();
		this.AudioClipConfig_0 = null;
		this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Idle;
		if (onStopped != null)
		{
			onStopped();
		}
	}

	// Token: 0x060059D4 RID: 22996 RVA: 0x003EDA24 File Offset: 0x003EBC24
	public void Release(bool allowFadeout = false, Action onReleased = null)
	{
		GClass1176.Class807 @class = new GClass1176.Class807();
		@class.onReleased = onReleased;
		if (this.EplayerState_0 == Audio.ConfiguredAudioPlayer.EPlayerState.Uninitialized)
		{
			return;
		}
		if (this.BetterAudio_0 != null)
		{
			this.Stop(allowFadeout, new Action(@class.method_0));
			this.method_6(this.BetterSource_0, allowFadeout);
			this.method_6(this.BetterSource_1, allowFadeout);
		}
		else
		{
			Action onReleased2 = @class.onReleased;
			if (onReleased2 != null)
			{
				onReleased2();
			}
		}
		this.EplayerState_0 = Audio.ConfiguredAudioPlayer.EPlayerState.Uninitialized;
	}

	// Token: 0x060059D5 RID: 22997 RVA: 0x003EDA9C File Offset: 0x003EBC9C
	public void method_6(BetterSource source, bool allowFadeout)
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

	// Token: 0x060059D6 RID: 22998 RVA: 0x001B4085 File Offset: 0x001B2285
	public void method_7()
	{
		this.BetterSource_0.Stop(0f);
		this.BetterSource_1.Stop(0f);
	}

	// Token: 0x04004FA6 RID: 20390
	[NonSerialized]
	public Audio.ConfiguredAudioPlayer.EPlayerState EplayerState_0;

	// Token: 0x04004FA7 RID: 20391
	[NonSerialized]
	public BetterSource BetterSource_0;

	// Token: 0x04004FA8 RID: 20392
	[NonSerialized]
	public BetterSource BetterSource_1;

	// Token: 0x04004FA9 RID: 20393
	[NonSerialized]
	public BetterSource BetterSource_2;

	// Token: 0x04004FAA RID: 20394
	[NonSerialized]
	public BetterSource BetterSource_3;

	// Token: 0x04004FAB RID: 20395
	[NonSerialized]
	public AudioClipConfig AudioClipConfig_0;

	// Token: 0x04004FAC RID: 20396
	[NonSerialized]
	public Queue<AudioClipConfig> Queue_0 = new Queue<AudioClipConfig>();

	// Token: 0x04004FAD RID: 20397
	[NonSerialized]
	public MonoBehaviour MonoBehaviour_0;

	// Token: 0x04004FAE RID: 20398
	[NonSerialized]
	public BetterAudio BetterAudio_0;

	// Token: 0x04004FAF RID: 20399
	[NonSerialized]
	public Coroutine Coroutine_0;

	// Token: 0x020026BA RID: 9914
	[CompilerGenerated]
	public class Class806
	{
		// Token: 0x06011A6B RID: 72299 RVA: 0x00237B25 File Offset: 0x00235D25
		public void method_0()
		{
			this.gclass1176_0.method_5(this.onStopped);
		}

		// Token: 0x0400E1EA RID: 57834
		public GClass1176 gclass1176_0;

		// Token: 0x0400E1EB RID: 57835
		public Action onStopped;
	}

	// Token: 0x020026BB RID: 9915
	[CompilerGenerated]
	public class Class807
	{
		// Token: 0x06011A6D RID: 72301 RVA: 0x00237B40 File Offset: 0x00235D40
		public void method_0()
		{
			Action action = this.onReleased;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400E1EC RID: 57836
		public Action onReleased;
	}
}

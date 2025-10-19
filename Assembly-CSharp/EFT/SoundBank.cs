using System;
using System.Linq;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001244 RID: 4676
	[Serializable]
	public class SoundBank : ScriptableObject
	{
		// Token: 0x17001636 RID: 5686
		// (get) Token: 0x06009361 RID: 37729 RVA: 0x001DAC16 File Offset: 0x001D8E16
		public float RandomVolume
		{
			get
			{
				if (this.DeltaVolume <= 0f)
				{
					return this.BaseVolume;
				}
				return this.BaseVolume + UnityEngine.Random.Range(-this.DeltaVolume, 0f);
			}
		}

		// Token: 0x17001637 RID: 5687
		// (get) Token: 0x06009362 RID: 37730 RVA: 0x001DAC44 File Offset: 0x001D8E44
		public float RandomPitch
		{
			get
			{
				return this.BasePitch + UnityEngine.Random.Range(-this.DeltaPitch, this.DeltaPitch);
			}
		}

		// Token: 0x17001638 RID: 5688
		// (get) Token: 0x06009363 RID: 37731 RVA: 0x001DAC5F File Offset: 0x001D8E5F
		// (set) Token: 0x06009364 RID: 37732 RVA: 0x001DAC7B File Offset: 0x001D8E7B
		public float ClipLength
		{
			get
			{
				if (this.CustomLength != 0f)
				{
					return this.CustomLength;
				}
				return this._clipLiength;
			}
			set
			{
				this._clipLiength = value;
			}
		}

		// Token: 0x17001639 RID: 5689
		// (get) Token: 0x06009365 RID: 37733 RVA: 0x001DAC84 File Offset: 0x001D8E84
		public float[] BlendValues
		{
			get
			{
				return this.BlendOptions.Values;
			}
		}

		// Token: 0x06009366 RID: 37734 RVA: 0x004B75D4 File Offset: 0x004B57D4
		public void Shuffle(byte ln)
		{
			if (this._shuffle == null || this._shuffle.Length < (int)ln)
			{
				this._shuffle = new byte[(int)ln];
			}
			for (byte b = 0; b < ln; b += 1)
			{
				this._shuffle[(int)b] = b;
			}
			for (byte b2 = 0; b2 < ln; b2 += 1)
			{
				int num = UnityEngine.Random.Range(0, (int)(ln - 1));
				byte b3 = this._shuffle[num];
				this._shuffle[num] = this._shuffle[(int)b2];
				this._shuffle[(int)b2] = b3;
			}
			this._shuffleIndex = ln;
		}

		// Token: 0x06009367 RID: 37735 RVA: 0x001DAC91 File Offset: 0x001D8E91
		public int GetRandomClipIndex(int ln)
		{
			if (ln > 1)
			{
				if (this._shuffleIndex < 1)
				{
					this.Shuffle((byte)ln);
				}
				this._shuffleIndex -= 1;
				return (int)this._shuffle[(int)this._shuffleIndex];
			}
			return 0;
		}

		// Token: 0x06009368 RID: 37736 RVA: 0x004B7658 File Offset: 0x004B5858
		public AudioClip PickSingleClip(int environment)
		{
			EnvironmentVariety environmentVariety = this.Environments[this.HasEnvironment ? environment : 0];
			AudioClip result = null;
			this.method_0(environmentVariety[0], ref result);
			return result;
		}

		// Token: 0x06009369 RID: 37737 RVA: 0x004B768C File Offset: 0x004B588C
		public void PickClipsByDistance(ref AudioClip clip1, ref AudioClip clip2, ref float proportions, int environment, float distance)
		{
			EnvironmentVariety environmentVariety = this.Environments[this.HasEnvironment ? environment : 0];
			if (this.BlendOptions == null)
			{
				this.method_0(environmentVariety[0], ref clip1);
				return;
			}
			int num = 0;
			while (num < this.BlendValues.Length && distance >= this.BlendValues[num])
			{
				num++;
			}
			switch (num)
			{
			case 0:
				this.method_0(environmentVariety[0], ref clip1);
				break;
			case 1:
				this.method_0(environmentVariety[0], ref clip1);
				this.method_0(environmentVariety[1], ref clip2);
				break;
			case 2:
				this.method_0(environmentVariety[1], ref clip1);
				break;
			case 3:
				this.method_0(environmentVariety[1], ref clip1);
				this.method_0(environmentVariety[2], ref clip2);
				break;
			case 4:
				this.method_0(environmentVariety[2], ref clip1);
				break;
			}
			if (num % 2 != 0)
			{
				proportions = Mathf.InverseLerp(this.BlendValues[num], this.BlendValues[num - 1], distance);
				return;
			}
			proportions = 1f;
		}

		// Token: 0x0600936A RID: 37738 RVA: 0x004B7798 File Offset: 0x004B5998
		public void method_0(DistanceVarity clips, ref AudioClip clip)
		{
			int length = clips.Length;
			if (length == 0)
			{
				return;
			}
			int i = this.GetRandomClipIndex(length) % length;
			clip = clips[i];
		}

		// Token: 0x0600936B RID: 37739 RVA: 0x004B77C4 File Offset: 0x004B59C4
		public float PlayOn(BetterSource source, EnvironmentType pos = EnvironmentType.Outdoor, float distance = 0f, float volume = 1f, bool forceStereo = false, bool oneShot = true)
		{
			AudioClip audioClip = null;
			AudioClip audioClip2 = null;
			float balance = 1f;
			this.PickClipsByDistance(ref audioClip, ref audioClip2, ref balance, (int)pos, distance);
			if (audioClip == null && audioClip2 == null)
			{
				return 0f;
			}
			float maxDistance = source.MaxDistance;
			if (distance > maxDistance)
			{
				return 0f;
			}
			if (source.OcclusionVolumeFactor <= 0f)
			{
				return 0f;
			}
			source.SetRolloff(this.Rolloff);
			source.Play(audioClip, audioClip2, balance, volume, forceStereo, oneShot);
			return Mathf.Max((audioClip != null) ? audioClip.length : 0f, (audioClip2 != null) ? audioClip2.length : 0f);
		}

		// Token: 0x0600936C RID: 37740 RVA: 0x004B7874 File Offset: 0x004B5A74
		public float PlayWithConstantRolloffDistance(BetterSource source, EnvironmentType pos = EnvironmentType.Outdoor, float distance = 0f, float volume = 1f, float blendParameter = 0f, bool forceStereo = false)
		{
			AudioClip audioClip = null;
			AudioClip audioClip2 = null;
			float balance = 1f;
			this.PickClipsByDistance(ref audioClip, ref audioClip2, ref balance, (int)pos, blendParameter);
			if (audioClip == null && audioClip2 == null)
			{
				return 0f;
			}
			float maxDistance = source.source1.maxDistance;
			if (distance > maxDistance)
			{
				return 0f;
			}
			volume = volume * this.Rolloff / maxDistance;
			source.Play(audioClip, audioClip2, balance, volume, forceStereo, true);
			return Mathf.Max((audioClip != null) ? audioClip.length : 0f, (audioClip2 != null) ? audioClip2.length : 0f);
		}

		// Token: 0x0600936D RID: 37741 RVA: 0x004B7918 File Offset: 0x004B5B18
		public float PlayWithCustomRolloffDistance(BetterSource source, EnvironmentType pos = EnvironmentType.Outdoor, float distance = 0f, float volume = 1f, float blendParameter = 0f, bool forceStereo = false, float customRolloff = 120f)
		{
			AudioClip audioClip = null;
			AudioClip audioClip2 = null;
			float balance = 1f;
			this.PickClipsByDistance(ref audioClip, ref audioClip2, ref balance, (int)pos, blendParameter);
			if (audioClip == null && audioClip2 == null)
			{
				return 0f;
			}
			float maxDistance = source.source1.maxDistance;
			if (distance > maxDistance)
			{
				return 0f;
			}
			volume = volume * customRolloff / maxDistance;
			source.Play(audioClip, audioClip2, balance, volume, forceStereo, true);
			return Mathf.Max((audioClip != null) ? audioClip.length : 0f, (audioClip2 != null) ? audioClip2.length : 0f);
		}

		// Token: 0x0600936E RID: 37742 RVA: 0x004B79B8 File Offset: 0x004B5BB8
		public void Play(BetterSource source, EnvironmentType pos = EnvironmentType.Outdoor, float distance = 0f, float volume = 1f, float blendParameter = 0f, bool forceStereo = false, bool oneShot = true)
		{
			AudioClip audioClip = null;
			AudioClip audioClip2 = null;
			float balance = 1f;
			this.PickClipsByDistance(ref audioClip, ref audioClip2, ref balance, (int)pos, blendParameter);
			if (audioClip == null && audioClip2 == null)
			{
				return;
			}
			float maxDistance = source.MaxDistance;
			if (distance > maxDistance)
			{
				return;
			}
			volume = Mathf.Clamp01(volume);
			source.SetPitch(this.RandomPitch);
			source.Play(audioClip, audioClip2, balance, volume, forceStereo, oneShot);
		}

		// Token: 0x0600936F RID: 37743 RVA: 0x004B7A24 File Offset: 0x004B5C24
		public float PlayOnScheduled(BetterSource source, double time, EnvironmentType pos = EnvironmentType.Outdoor, float distance = 0f, float volume = 1f)
		{
			AudioClip audioClip = null;
			AudioClip audioClip2 = null;
			float balance = 1f;
			this.PickClipsByDistance(ref audioClip, ref audioClip2, ref balance, (int)pos, distance);
			if (audioClip == null && audioClip2 == null)
			{
				return 0f;
			}
			source.SetRolloff(this.Rolloff);
			source.Play(audioClip, audioClip2, balance, volume, false, true);
			source.PlayScheduled(time);
			return Mathf.Max((audioClip != null) ? audioClip.length : 0f, (audioClip2 != null) ? audioClip2.length : 0f);
		}

		// Token: 0x06009370 RID: 37744 RVA: 0x004B7AB4 File Offset: 0x004B5CB4
		public float PickClips(float distance, ref AudioClip clip1, ref AudioClip clip2, ref float proportions, EnvironmentType pos = EnvironmentType.Outdoor)
		{
			this.PickClipsByDistance(ref clip1, ref clip2, ref proportions, (int)pos, distance);
			return Mathf.Max((clip1 != null) ? clip1.length : 0f, (clip2 != null) ? clip2.length : 0f);
		}

		// Token: 0x06009371 RID: 37745 RVA: 0x004B7B04 File Offset: 0x004B5D04
		public void method_1(BetterSource source, float d)
		{
			if (source == null)
			{
				return;
			}
			AudioClip clip = source.GetClip(1);
			if (clip == null)
			{
				return;
			}
			int num;
			if (this.Environments[0].Clips[1].Clips.Contains(clip))
			{
				num = 1;
			}
			else
			{
				if (!this.Environments[0].Clips[2].Clips.Contains(clip))
				{
					return;
				}
				num = 3;
			}
			source.Balance(Mathf.InverseLerp(this.BlendValues[num], this.BlendValues[num - 1], d));
		}

		// Token: 0x06009372 RID: 37746 RVA: 0x004B7B8C File Offset: 0x004B5D8C
		public int method_2(AudioClip audioClip)
		{
			for (int i = 0; i < 2; i++)
			{
				if (this.Environments[0].Clips[i].Clips.Contains(audioClip))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x04007B14 RID: 31508
		public float CustomLength;

		// Token: 0x04007B15 RID: 31509
		public float BaseVolume = 1f;

		// Token: 0x04007B16 RID: 31510
		public float BasePitch = 1f;

		// Token: 0x04007B17 RID: 31511
		public float DeltaVolume;

		// Token: 0x04007B18 RID: 31512
		public float DeltaPitch;

		// Token: 0x04007B19 RID: 31513
		public float Rolloff = 100f;

		// Token: 0x04007B1A RID: 31514
		public bool IgnoreOcclusion;

		// Token: 0x04007B1B RID: 31515
		public bool Physical;

		// Token: 0x04007B1C RID: 31516
		public bool HasEnvironment;

		// Token: 0x04007B1D RID: 31517
		public BetterAudio.AudioSourceGroupType SourceType = BetterAudio.AudioSourceGroupType.Environment;

		// Token: 0x04007B1E RID: 31518
		public bool AllowLimitedPlay;

		// Token: 0x04007B1F RID: 31519
		[SerializeField]
		private float _clipLiength;

		// Token: 0x04007B20 RID: 31520
		public EnvironmentVariety[] Environments = new EnvironmentVariety[Enum.GetNames(typeof(EnvironmentType)).Length];

		// Token: 0x04007B21 RID: 31521
		public DistanceBlendOptions BlendOptions;

		// Token: 0x04007B22 RID: 31522
		private byte[] _shuffle;

		// Token: 0x04007B23 RID: 31523
		private byte _shuffleIndex;
	}
}

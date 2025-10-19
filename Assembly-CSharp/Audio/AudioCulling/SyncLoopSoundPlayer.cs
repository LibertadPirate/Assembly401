using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.AudioCulling
{
	// Token: 0x02000B1A RID: 2842
	public class SyncLoopSoundPlayer : MonoBehaviour
	{
		// Token: 0x06005A25 RID: 23077 RVA: 0x001B4529 File Offset: 0x001B2729
		public void Awake()
		{
			this.method_0();
			if (this._playOnAwake)
			{
				this.Play();
			}
		}

		// Token: 0x06005A26 RID: 23078 RVA: 0x001B453F File Offset: 0x001B273F
		public void OnEnable()
		{
			if (!this.bool_0 && this._playOnAwake)
			{
				this.Play();
			}
		}

		// Token: 0x06005A27 RID: 23079 RVA: 0x003EE12C File Offset: 0x003EC32C
		public void method_0()
		{
			this.float_1 = this._clip.length;
			if (this._sources.Length == 0)
			{
				this.method_1();
			}
			foreach (AudioSource audioSource in this._sources)
			{
				audioSource.outputAudioMixerGroup = this._outputMixerGroup;
				audioSource.playOnAwake = false;
				audioSource.loop = false;
				if (this._useSoundDelayCalculation)
				{
					audioSource.clip = this._clip;
				}
			}
		}

		// Token: 0x06005A28 RID: 23080 RVA: 0x001B4557 File Offset: 0x001B2757
		public void method_1()
		{
			this._sources = base.GetComponentsInChildren<AudioSource>();
		}

		// Token: 0x06005A29 RID: 23081 RVA: 0x001B4565 File Offset: 0x001B2765
		public void Play()
		{
			if (this.bool_0)
			{
				return;
			}
			this.Stop();
			if (!base.gameObject.activeInHierarchy)
			{
				return;
			}
			this.bool_0 = true;
			this.coroutine_0 = base.StartCoroutine(this.method_2());
		}

		// Token: 0x06005A2A RID: 23082 RVA: 0x001B459D File Offset: 0x001B279D
		public IEnumerator method_2()
		{
			SyncLoopSoundPlayer.Class813 @class = new SyncLoopSoundPlayer.Class813(0);
			@class.syncLoopSoundPlayer_0 = this;
			return @class;
		}

		// Token: 0x06005A2B RID: 23083 RVA: 0x003EE1A0 File Offset: 0x003EC3A0
		public void method_3(AudioSource source)
		{
			if (this._useSoundDelayCalculation)
			{
				float delay = GClass2313.CalculatePhysicSoundDelay(source.transform.position);
				source.PlayDelayed(delay);
				return;
			}
			source.PlayOneShot(this._clip);
		}

		// Token: 0x06005A2C RID: 23084 RVA: 0x001B45AC File Offset: 0x001B27AC
		public void Stop()
		{
			this.TryStopCoroutine(ref this.coroutine_0);
			this.bool_0 = false;
		}

		// Token: 0x06005A2D RID: 23085 RVA: 0x001B45C1 File Offset: 0x001B27C1
		public void OnDisable()
		{
			this.Stop();
		}

		// Token: 0x06005A2E RID: 23086 RVA: 0x001B45C9 File Offset: 0x001B27C9
		public void OnDestroy()
		{
			this.Stop();
		}

		// Token: 0x04004FE6 RID: 20454
		private const float float_0 = 0.005f;

		// Token: 0x04004FE7 RID: 20455
		[SerializeField]
		private AudioSource[] _sources;

		// Token: 0x04004FE8 RID: 20456
		[SerializeField]
		private AudioClip _clip;

		// Token: 0x04004FE9 RID: 20457
		[SerializeField]
		private AudioMixerGroup _outputMixerGroup;

		// Token: 0x04004FEA RID: 20458
		[SerializeField]
		private bool _playOnAwake = true;

		// Token: 0x04004FEB RID: 20459
		[SerializeField]
		private bool _useSoundDelayCalculation;

		// Token: 0x04004FEC RID: 20460
		private bool bool_0;

		// Token: 0x04004FED RID: 20461
		private float float_1;

		// Token: 0x04004FEE RID: 20462
		private float float_2;

		// Token: 0x04004FEF RID: 20463
		private Coroutine coroutine_0;
	}
}

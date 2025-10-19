using System;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.Vehicles.BTR
{
	// Token: 0x02000A5A RID: 2650
	public class VehicleRotationSoundPlayer : MonoBehaviour, GInterface218, GInterface77, IDisposable
	{
		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06005558 RID: 21848 RVA: 0x001B1128 File Offset: 0x001AF328
		public float Single_0
		{
			get
			{
				return this.float_3 * this._volumeMult;
			}
		}

		// Token: 0x06005559 RID: 21849 RVA: 0x001B1137 File Offset: 0x001AF337
		public void Awake()
		{
			this.method_0();
		}

		// Token: 0x0600555A RID: 21850 RVA: 0x001B113F File Offset: 0x001AF33F
		public void Start()
		{
			this.float_2 = Time.realtimeSinceStartup;
			this.float_0 = this.float_1;
		}

		// Token: 0x0600555B RID: 21851 RVA: 0x001B1158 File Offset: 0x001AF358
		public void UpdateRotation(float rotationAngle)
		{
			this.float_1 = rotationAngle;
			this.CheckRotation();
		}

		// Token: 0x0600555C RID: 21852 RVA: 0x001B1167 File Offset: 0x001AF367
		public void SetBaseVolume(float volume)
		{
			this.float_3 = Mathf.Clamp01(volume);
			this.betterSource_0.SetBaseVolume(this.Single_0);
		}

		// Token: 0x0600555D RID: 21853 RVA: 0x003DC764 File Offset: 0x003DA964
		public void method_0()
		{
			this.betterSource_0 = MonoBehaviourSingleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.Environment, true, true);
			this.betterSource_0.SetBaseVolume(this.Single_0);
			this.betterSource_0.SetMixerGroup(this._output);
			this.betterSource_0.SetRolloff(this._maxDistance);
			this.betterSource_0.SetParent(base.transform, false);
			this.betterSource_0.Loop = true;
		}

		// Token: 0x0600555E RID: 21854 RVA: 0x003DC7D8 File Offset: 0x003DA9D8
		public void method_1()
		{
			this.bool_0 = true;
			this.betterSource_0.SetBaseVolume(this.Single_0);
			this.betterSource_0.source1.PlayOneShot(this._startClip);
			this.betterSource_0.Loop = true;
			this.betterSource_0.source1.time = UnityEngine.Random.Range(0f, this._loopClip.length);
			this.betterSource_0.Play(this._loopClip, null, 1f, 1f, false, false);
		}

		// Token: 0x0600555F RID: 21855 RVA: 0x001B1186 File Offset: 0x001AF386
		public void method_2()
		{
			this.bool_0 = false;
			this.betterSource_0.source1.Stop();
			this.betterSource_0.source1.PlayOneShot(this._endClip, this.float_3);
		}

		// Token: 0x06005560 RID: 21856 RVA: 0x003DC864 File Offset: 0x003DAA64
		public void CheckRotation()
		{
			if (this.method_5())
			{
				if (!this.bool_0 && this.method_3())
				{
					this.method_1();
					this.method_4(this._startClip.length);
				}
				this.float_0 = this.float_1;
				return;
			}
			if (this.bool_0 && this.method_3())
			{
				this.method_2();
				this.method_4(this._endClip.length);
			}
		}

		// Token: 0x06005561 RID: 21857 RVA: 0x001B11BB File Offset: 0x001AF3BB
		public bool method_3()
		{
			return Time.realtimeSinceStartup - this.float_2 > 0f;
		}

		// Token: 0x06005562 RID: 21858 RVA: 0x001B11D0 File Offset: 0x001AF3D0
		public void method_4(float clipLength)
		{
			this.float_2 = Time.realtimeSinceStartup + clipLength + this._rotationPlaySoundCooldown;
		}

		// Token: 0x06005563 RID: 21859 RVA: 0x001B11E6 File Offset: 0x001AF3E6
		public bool method_5()
		{
			return Mathf.Abs(this.float_1 - this.float_0) >= this._rotationChangeThreshold;
		}

		// Token: 0x06005564 RID: 21860 RVA: 0x001B1205 File Offset: 0x001AF405
		public void Dispose()
		{
			BetterSource betterSource = this.betterSource_0;
			if (betterSource != null)
			{
				betterSource.Stop(0f);
			}
			BetterSource betterSource2 = this.betterSource_0;
			if (betterSource2 == null)
			{
				return;
			}
			betterSource2.Release();
		}

		// Token: 0x04004B57 RID: 19287
		[SerializeField]
		private float _rotationPlaySoundCooldown = 0.1f;

		// Token: 0x04004B58 RID: 19288
		[SerializeField]
		private float _rotationChangeThreshold = 0.01f;

		// Token: 0x04004B59 RID: 19289
		[SerializeField]
		private float _maxDistance = 60f;

		// Token: 0x04004B5A RID: 19290
		[SerializeField]
		private AudioClip _startClip;

		// Token: 0x04004B5B RID: 19291
		[SerializeField]
		private AudioClip _loopClip;

		// Token: 0x04004B5C RID: 19292
		[SerializeField]
		private AudioClip _endClip;

		// Token: 0x04004B5D RID: 19293
		[SerializeField]
		private float _volumeMult = 0.9f;

		// Token: 0x04004B5E RID: 19294
		[SerializeField]
		private AudioMixerGroup _output;

		// Token: 0x04004B5F RID: 19295
		private float float_0;

		// Token: 0x04004B60 RID: 19296
		private float float_1;

		// Token: 0x04004B61 RID: 19297
		private float float_2;

		// Token: 0x04004B62 RID: 19298
		private float float_3 = 1f;

		// Token: 0x04004B63 RID: 19299
		private bool bool_0;

		// Token: 0x04004B64 RID: 19300
		private BetterSource betterSource_0;
	}
}

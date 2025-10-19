using System;
using EFT;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.Vehicles.BTR
{
	// Token: 0x02000A57 RID: 2647
	public class BtrDoorSoundHandler : MonoBehaviour
	{
		// Token: 0x0600553D RID: 21821 RVA: 0x003DC140 File Offset: 0x003DA340
		public void Awake()
		{
			this.bool_0 = false;
			this._filter.OnValueChanged += this.method_0;
			this._filter.OnEnd += this.OnFilterEnd;
			if (MonoBehaviourSingleton<BetterAudio>.Instantiated)
			{
				this.audioMixerGroup_0 = MonoBehaviourSingleton<BetterAudio>.Instance.CommonAmbientOutEffectsMixer;
			}
		}

		// Token: 0x0600553E RID: 21822 RVA: 0x001B0F62 File Offset: 0x001AF162
		public void method_0(float value)
		{
			if (!this._filter.Direction && value <= this._closeEndSoundFilterValue && value > 0f && !this.bool_0)
			{
				this.bool_0 = true;
				this.method_1(this._closeEndSound);
			}
		}

		// Token: 0x0600553F RID: 21823 RVA: 0x001B0F9D File Offset: 0x001AF19D
		public void OnDestroy()
		{
			if (this._filter != null)
			{
				this._filter.OnValueChanged -= this.method_0;
				this._filter.OnEnd -= this.OnFilterEnd;
			}
		}

		// Token: 0x06005540 RID: 21824 RVA: 0x001B0FDB File Offset: 0x001AF1DB
		public void OnFilterEnd(bool onEnabled, bool isOn)
		{
			if (onEnabled && isOn)
			{
				this.method_1(this._openSound);
				return;
			}
			if (onEnabled)
			{
				this.method_1(this._closeStartSound);
				return;
			}
			if (!isOn)
			{
				this.bool_0 = false;
			}
		}

		// Token: 0x06005541 RID: 21825 RVA: 0x001B1009 File Offset: 0x001AF209
		public void SetEnvironment(EnvironmentType environmentType)
		{
			this.environmentType_0 = environmentType;
			this.audioMixerGroup_0 = this.method_2();
		}

		// Token: 0x06005542 RID: 21826 RVA: 0x003DC19C File Offset: 0x003DA39C
		public void method_1(SoundBank bank)
		{
			if (!MonoBehaviourSingleton<BetterAudio>.Instantiated)
			{
				return;
			}
			AudioClip clip = bank.PickSingleClip((int)this.environmentType_0);
			MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(this._hingeTransform.position, clip, BetterAudio.AudioSourceGroupType.Environment, (int)bank.Rolloff, bank.BaseVolume, EOcclusionTest.None, this.audioMixerGroup_0, true, true, true, true);
		}

		// Token: 0x06005543 RID: 21827 RVA: 0x003DC1F0 File Offset: 0x003DA3F0
		public AudioMixerGroup method_2()
		{
			BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
			if (this.environmentType_0 != EnvironmentType.Outdoor)
			{
				return instance.AmbientInMixer;
			}
			return instance.CommonAmbientOutEffectsMixer;
		}

		// Token: 0x04004B2C RID: 19244
		[SerializeField]
		private HysteresisFilter _filter;

		// Token: 0x04004B2D RID: 19245
		[SerializeField]
		private Transform _hingeTransform;

		// Token: 0x04004B2E RID: 19246
		[SerializeField]
		private float _closeEndSoundFilterValue;

		// Token: 0x04004B2F RID: 19247
		[SerializeField]
		private SoundBank _openSound;

		// Token: 0x04004B30 RID: 19248
		[SerializeField]
		private SoundBank _closeStartSound;

		// Token: 0x04004B31 RID: 19249
		[SerializeField]
		private SoundBank _closeEndSound;

		// Token: 0x04004B32 RID: 19250
		private bool bool_0;

		// Token: 0x04004B33 RID: 19251
		private AudioMixerGroup audioMixerGroup_0;

		// Token: 0x04004B34 RID: 19252
		private EnvironmentType environmentType_0;
	}
}

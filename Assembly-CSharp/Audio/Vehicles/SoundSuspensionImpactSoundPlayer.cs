using System;
using EFT.Vehicle.Vehicles;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.Vehicles
{
	// Token: 0x02000A4F RID: 2639
	public class SoundSuspensionImpactSoundPlayer : MonoBehaviour
	{
		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06005507 RID: 21767 RVA: 0x001B0DBC File Offset: 0x001AEFBC
		// (set) Token: 0x06005508 RID: 21768 RVA: 0x001B0DC4 File Offset: 0x001AEFC4
		public int Int32_0
		{
			get
			{
				return this.int_0;
			}
			set
			{
				this.int_0 = value;
			}
		}

		// Token: 0x06005509 RID: 21769 RVA: 0x003DB658 File Offset: 0x003D9858
		public void Init(GInterface76 suspensionController)
		{
			this.ginterface76_0 = suspensionController;
			if (this._suspensionSpring == null)
			{
				this._suspensionSpring = base.GetComponent<VehicleSuspensionSpring>();
				Debug.LogWarning("suspension spring field is null, try to get component on go: " + base.name);
			}
			if (this._suspensionSpring == null)
			{
				Debug.LogError("suspension spring is null on go: " + base.name);
				return;
			}
			this.Int32_0 = this._rolloff * this._rolloff;
			this.float_1 = Time.realtimeSinceStartup;
			this.bool_0 = true;
		}

		// Token: 0x0600550A RID: 21770 RVA: 0x003DB6E4 File Offset: 0x003D98E4
		public void TryPlayImpactSound(AudioMixerGroup mixerGroup)
		{
			if (!this.bool_0)
			{
				return;
			}
			float num = this.ginterface76_0.CalculateVolume(this._suspensionSpring.SuspensionForce.magnitude);
			bool flag = Time.realtimeSinceStartup - this.float_1 > this.ginterface76_0.PlayingTimeThresholdSeconds;
			float randomPitch = this.ginterface76_0.GetRandomPitch();
			if (num >= 0.5f && flag && !this.ginterface76_0.IsOutOfRange(base.transform.position, this.Int32_0))
			{
				this.method_0(num, randomPitch, mixerGroup);
				this.float_1 = Time.realtimeSinceStartup;
			}
		}

		// Token: 0x0600550B RID: 21771 RVA: 0x003DB780 File Offset: 0x003D9980
		public void method_0(float volume, float pitch, AudioMixerGroup mixerGroup)
		{
			if (MonoBehaviourSingleton<BetterAudio>.Instance == null)
			{
				return;
			}
			AudioClip impactClip = this.ginterface76_0.GetImpactClip();
			MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(base.transform.position, impactClip, 30f, BetterAudio.AudioSourceGroupType.Impacts, this._rolloff, volume, EOcclusionTest.None, mixerGroup, false).SetPitch(pitch);
		}

		// Token: 0x04004AE9 RID: 19177
		private const float float_0 = 0.5f;

		// Token: 0x04004AEA RID: 19178
		[SerializeField]
		private VehicleSuspensionSpring _suspensionSpring;

		// Token: 0x04004AEB RID: 19179
		[SerializeField]
		private int _rolloff = 30;

		// Token: 0x04004AEC RID: 19180
		private GInterface76 ginterface76_0;

		// Token: 0x04004AED RID: 19181
		private bool bool_0;

		// Token: 0x04004AEE RID: 19182
		private float float_1;

		// Token: 0x04004AEF RID: 19183
		private int int_0;
	}
}

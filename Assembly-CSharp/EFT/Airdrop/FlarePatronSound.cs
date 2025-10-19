using System;
using Audio.SpatialSystem;
using UnityEngine;

namespace EFT.Airdrop
{
	// Token: 0x020015C5 RID: 5573
	public class FlarePatronSound : MonoBehaviour
	{
		// Token: 0x0600B034 RID: 45108 RVA: 0x001ED40F File Offset: 0x001EB60F
		public virtual void Init(float lifetime)
		{
			this.method_0();
			this.method_1(lifetime);
		}

		// Token: 0x0600B035 RID: 45109 RVA: 0x001ED41E File Offset: 0x001EB61E
		public virtual void Update()
		{
		}

		// Token: 0x0600B036 RID: 45110 RVA: 0x005138B4 File Offset: 0x00511AB4
		public void method_0()
		{
			this.method_2();
			this.betterSource_0 = MonoBehaviourSingleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.Environment, true, true);
			this.betterSource_0.SetMixerGroup(MonoBehaviourSingleton<BetterAudio>.Instance.GunshotMixerGroup);
			this.betterSource_0.SetBaseVolume(this._volume);
			this.betterSource_0.SetRolloff(this._rolloff);
			this.betterSource_0.StartTrackingPosition(base.transform, default(Vector3));
			this.betterSource_0.Loop = true;
			if (MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
			{
				MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(base.gameObject, this.betterSource_0, EOcclusionTest.ContinuousPropagated, 30000f, default(Vector3), false);
			}
		}

		// Token: 0x0600B037 RID: 45111 RVA: 0x00513968 File Offset: 0x00511B68
		public void method_1(float lifetime)
		{
			this.betterSource_0.Play(this._audioClip, null, 1f, this._volume, false, false);
			if (!this.betterSource_0.VolumeFadeOut(lifetime, new Action(this.method_2)))
			{
				this.method_2();
			}
		}

		// Token: 0x0600B038 RID: 45112 RVA: 0x005139B4 File Offset: 0x00511BB4
		public void method_2()
		{
			if (this.betterSource_0 == null)
			{
				return;
			}
			this.betterSource_0.Stop(0f);
			this.betterSource_0.StopTrackingPosition();
			this.betterSource_0.Loop = false;
			this.betterSource_0.Release();
			this.betterSource_0 = null;
		}

		// Token: 0x0600B039 RID: 45113 RVA: 0x001ED420 File Offset: 0x001EB620
		public void OnDestroy()
		{
			this.method_2();
		}

		// Token: 0x04008EC7 RID: 36551
		[SerializeField]
		private AudioClip _audioClip;

		// Token: 0x04008EC8 RID: 36552
		[SerializeField]
		private float _volume = 0.5f;

		// Token: 0x04008EC9 RID: 36553
		[SerializeField]
		private float _rolloff = 25f;

		// Token: 0x04008ECA RID: 36554
		private BetterSource betterSource_0;
	}
}

using System;
using EFT.EnvironmentEffect;
using UnityEngine;

namespace EFT.Airdrop
{
	// Token: 0x020015C4 RID: 5572
	public class FireworkFlarePatronSound : FlarePatronSound
	{
		// Token: 0x0600B02D RID: 45101 RVA: 0x001ED374 File Offset: 0x001EB574
		public override void Init(float lifetime)
		{
			base.Init(lifetime);
			this.method_4();
			this.float_0 = Time.realtimeSinceStartup + this._shotPlayingDelay;
		}

		// Token: 0x0600B02E RID: 45102 RVA: 0x001ED395 File Offset: 0x001EB595
		public override void Update()
		{
			base.Update();
			if (Time.realtimeSinceStartup >= this.float_0 && !this.bool_0)
			{
				this.method_5();
				this.bool_0 = true;
			}
		}

		// Token: 0x0600B02F RID: 45103 RVA: 0x00513854 File Offset: 0x00511A54
		public void method_3(Vector3 position, SoundBank soundBank, bool isDistant)
		{
			float distance = CameraClass.Instance.Distance(position);
			EnvironmentType environmentByPos = EnvironmentManager.Instance.GetEnvironmentByPos(position);
			BetterAudio instance = MonoBehaviourSingleton<BetterAudio>.Instance;
			if (isDistant)
			{
				instance.PlayAtPointDistant(position, soundBank, distance, 1f, 1f, environmentByPos, EOcclusionTest.OneShotPropagation, null, true);
				return;
			}
			instance.PlayAtPoint(position, soundBank, distance, 1f, -1f, environmentByPos, EOcclusionTest.OneShotPropagation, false, false);
		}

		// Token: 0x0600B030 RID: 45104 RVA: 0x001ED3BF File Offset: 0x001EB5BF
		public void method_4()
		{
			this.method_3(base.transform.position, this._fireworkLaunchBank, false);
		}

		// Token: 0x0600B031 RID: 45105 RVA: 0x001ED3D9 File Offset: 0x001EB5D9
		public void method_5()
		{
			this.method_3(base.transform.position, this._fireworkShotBank, true);
		}

		// Token: 0x0600B032 RID: 45106 RVA: 0x001ED3F3 File Offset: 0x001EB5F3
		public void OnDisable()
		{
			this.bool_0 = false;
		}

		// Token: 0x04008EC2 RID: 36546
		[SerializeField]
		private SoundBank _fireworkShotBank;

		// Token: 0x04008EC3 RID: 36547
		[SerializeField]
		private SoundBank _fireworkLaunchBank;

		// Token: 0x04008EC4 RID: 36548
		[SerializeField]
		private float _shotPlayingDelay = 3f;

		// Token: 0x04008EC5 RID: 36549
		private float float_0;

		// Token: 0x04008EC6 RID: 36550
		private bool bool_0;
	}
}

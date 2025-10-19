using System;
using System.Collections;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT.Interactive;
using UnityEngine;

namespace EFT
{
	// Token: 0x0200123F RID: 4671
	public class ExfiltrationTimerSoundPlayer : MonoBehaviour
	{
		// Token: 0x0600934E RID: 37710 RVA: 0x001DAB7C File Offset: 0x001D8D7C
		public void Awake()
		{
			if (Singleton<GameWorld>.Instantiated && this._exfiltrationPoint != null)
			{
				Singleton<GameWorld>.Instance.AfterGameStarted += this.method_0;
			}
		}

		// Token: 0x0600934F RID: 37711 RVA: 0x004B7388 File Offset: 0x004B5588
		public void method_0()
		{
			if (this._exfiltrationPoint.Status == this._targetRequiredStatus)
			{
				this.method_1(this._exfiltrationPoint, this._exfiltrationPoint.Status);
				return;
			}
			this._exfiltrationPoint.OnStatusChanged += this.method_1;
		}

		// Token: 0x06009350 RID: 37712 RVA: 0x004B73D8 File Offset: 0x004B55D8
		public void method_1(ExfiltrationPoint point, EExfiltrationStatus status)
		{
			if (!this.bool_0 && point.Status == this._targetRequiredStatus && this.method_2())
			{
				float num = Singleton<AbstractGame>.Instance.GameTimer.PastTimeSeconds() - (float)this._exfiltrationPoint.Settings.StartTime;
				if (num > 0f)
				{
					return;
				}
				this.StopBehaviourTimer(ref this.ienumerator_0);
				this.ienumerator_0 = this.StartBehaviourTimer(Mathf.Abs(num), new Action(this.PlaySound));
				this.bool_0 = true;
			}
		}

		// Token: 0x06009351 RID: 37713 RVA: 0x004B7460 File Offset: 0x004B5660
		public bool method_2()
		{
			if (!(this._exfiltrationPoint == null) && this._exfiltrationPoint.HasRequirements)
			{
				ExfiltrationRequirement[] requirements = this._exfiltrationPoint.Requirements;
				for (int i = 0; i < requirements.Length; i++)
				{
					if (requirements[i].Requirement == ERequirementState.Timer)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06009352 RID: 37714 RVA: 0x004B74B8 File Offset: 0x004B56B8
		public void PlaySound()
		{
			if (!MonoBehaviourSingleton<BetterAudio>.Instantiated)
			{
				return;
			}
			BetterSource betterSource;
			if (MonoBehaviourSingleton<BetterAudio>.Instance.TryPlayAtPoint(out betterSource, base.transform.position, this._openSound.GetClip(), this._groupType, this._openSound.GetMaxDistance(), this._openSound.GetVolume(), EOcclusionTest.None, null, this._spatialize, false, true, this._enabledHighPassFilter))
			{
				betterSource.EnableReverb = this._enabledReverb;
				if (MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
				{
					MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(base.gameObject, betterSource, EOcclusionTest.ContinuousPropagated, 30000f, default(Vector3), false);
				}
			}
		}

		// Token: 0x06009353 RID: 37715 RVA: 0x004B7554 File Offset: 0x004B5754
		public void OnDestroy()
		{
			this.StopBehaviourTimer(ref this.ienumerator_0);
			if (Singleton<GameWorld>.Instantiated)
			{
				Singleton<GameWorld>.Instance.AfterGameStarted -= this.method_0;
			}
			if (this._exfiltrationPoint != null)
			{
				this._exfiltrationPoint.OnStatusChanged += this.method_1;
			}
		}

		// Token: 0x04007B04 RID: 31492
		[SerializeField]
		private ExfiltrationPoint _exfiltrationPoint;

		// Token: 0x04007B05 RID: 31493
		[SerializeField]
		private EExfiltrationStatus _targetRequiredStatus;

		// Token: 0x04007B06 RID: 31494
		[SerializeField]
		private AudioSingleClipContainer _openSound;

		// Token: 0x04007B07 RID: 31495
		[SerializeField]
		private BetterAudio.AudioSourceGroupType _groupType = BetterAudio.AudioSourceGroupType.Environment;

		// Token: 0x04007B08 RID: 31496
		[SerializeField]
		private bool _spatialize;

		// Token: 0x04007B09 RID: 31497
		[SerializeField]
		private bool _enabledHighPassFilter;

		// Token: 0x04007B0A RID: 31498
		[SerializeField]
		private bool _enabledReverb;

		// Token: 0x04007B0B RID: 31499
		private bool bool_0;

		// Token: 0x04007B0C RID: 31500
		private bool bool_1;

		// Token: 0x04007B0D RID: 31501
		private IEnumerator ienumerator_0;
	}
}

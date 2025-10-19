using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200146D RID: 5229
	public class HideoutCameraFlashlight : MonoBehaviour
	{
		// Token: 0x17001932 RID: 6450
		// (get) Token: 0x0600A78E RID: 42894 RVA: 0x001E754B File Offset: 0x001E574B
		// (set) Token: 0x0600A78F RID: 42895 RVA: 0x001E7553 File Offset: 0x001E5753
		public bool IsActive { get; set; }

		// Token: 0x0600A790 RID: 42896 RVA: 0x001E755C File Offset: 0x001E575C
		public void Awake()
		{
			this.float_0 = this._flashlight.intensity;
			this.bool_0 = this._startsActivated;
			if (!this._startsActivated)
			{
				this._flashlight.intensity = 0f;
			}
		}

		// Token: 0x0600A791 RID: 42897 RVA: 0x001E7593 File Offset: 0x001E5793
		public void OnEnable()
		{
			this.SetState(this.IsActive);
		}

		// Token: 0x0600A792 RID: 42898 RVA: 0x004F6A64 File Offset: 0x004F4C64
		public void SetState(bool active)
		{
			if (this._flashlight == null)
			{
				return;
			}
			this.IsActive = active;
			if (!(base.gameObject == null) && base.gameObject.activeInHierarchy)
			{
				if (active != this.bool_0)
				{
					this.bool_0 = active;
					HideoutCameraFlashlight.TransitionSettings transitionSettings = this.bool_0 ? this._turnOnTransition : this._turnOffTransition;
					float endValue = this.bool_0 ? this.float_0 : 0f;
					this._flashlight.DOKill(false);
					this._flashlight.DOIntensity(endValue, transitionSettings.TransitionTime).SetEase(transitionSettings.TransitionType);
					return;
				}
			}
		}

		// Token: 0x0400876A RID: 34666
		[SerializeField]
		private Light _flashlight;

		// Token: 0x0400876B RID: 34667
		[SerializeField]
		private HideoutCameraFlashlight.TransitionSettings _turnOnTransition;

		// Token: 0x0400876C RID: 34668
		[SerializeField]
		private HideoutCameraFlashlight.TransitionSettings _turnOffTransition;

		// Token: 0x0400876D RID: 34669
		[SerializeField]
		private bool _startsActivated;

		// Token: 0x0400876E RID: 34670
		private bool bool_0;

		// Token: 0x0400876F RID: 34671
		private float float_0;

		// Token: 0x04008770 RID: 34672
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x02002E18 RID: 11800
		[Serializable]
		public struct TransitionSettings
		{
			// Token: 0x04010041 RID: 65601
			public float TransitionTime;

			// Token: 0x04010042 RID: 65602
			public Ease TransitionType;
		}
	}
}

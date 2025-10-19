using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012A6 RID: 4774
	public class ParticleIntensityFromAnimator : MonoBehaviour
	{
		// Token: 0x060098AC RID: 39084 RVA: 0x004C58A4 File Offset: 0x004C3AA4
		public void Awake()
		{
			this.float_1 = this._minMaxParamValues.x;
			this.float_2 = this._minMaxEmissionValue.x;
			this.vector2_0 = new Vector2(0f, this._minMaxParamValues.y - this._minMaxParamValues.x);
			this.vector2_1 = new Vector2(0f, this._minMaxEmissionValue.y - this._minMaxEmissionValue.x);
		}

		// Token: 0x060098AD RID: 39085 RVA: 0x004C5924 File Offset: 0x004C3B24
		public void Update()
		{
			if (!this._animator.enabled)
			{
				return;
			}
			this.float_0 = this._animator.GetFloat(this._animatorParam);
			if (this.float_0 <= this._minMaxParamValues.x)
			{
				this._targetParticle.Stop(true);
				return;
			}
			if (!this._targetParticle.isPlaying)
			{
				this._targetParticle.Play(true);
			}
		}

		// Token: 0x04007D11 RID: 32017
		[SerializeField]
		private Animator _animator;

		// Token: 0x04007D12 RID: 32018
		[SerializeField]
		private ParticleSystem _targetParticle;

		// Token: 0x04007D13 RID: 32019
		[SerializeField]
		private string _animatorParam;

		// Token: 0x04007D14 RID: 32020
		[SerializeField]
		private Vector2 _minMaxParamValues;

		// Token: 0x04007D15 RID: 32021
		[SerializeField]
		private Vector2 _minMaxEmissionValue;

		// Token: 0x04007D16 RID: 32022
		private float float_0;

		// Token: 0x04007D17 RID: 32023
		private Vector2 vector2_0;

		// Token: 0x04007D18 RID: 32024
		private Vector2 vector2_1;

		// Token: 0x04007D19 RID: 32025
		private float float_1;

		// Token: 0x04007D1A RID: 32026
		private float float_2;
	}
}

using System;
using UnityEngine;

namespace EFT.Animals
{
	// Token: 0x020020F3 RID: 8435
	public class Bird : MonoBehaviour
	{
		// Token: 0x060107E2 RID: 67554 RVA: 0x0062EB0C File Offset: 0x0062CD0C
		public void SetDirection(Vector3 direction, float commonSpeedMult)
		{
			if (commonSpeedMult != 0f && !(direction == Vector3.zero))
			{
				this.Carina.forward = direction;
				float target = (this.vector3_0.x - direction.x) * this._directionChangeSensitivity;
				this.float_0 = Mathf.SmoothDampAngle(this.float_0, target, ref this.float_1, this._shaftAngleSmooth);
				this.Carina.Rotate(direction, this.float_0);
				float num;
				if (direction.y > this._switchToSoarPoint)
				{
					this._animator.SetTrigger(Bird.int_0);
					num = 1f + Mathf.InverseLerp(this._switchToSoarPoint, 1f, direction.y) * this._directionToFlap;
				}
				else
				{
					this._animator.SetTrigger(Bird.int_1);
					num = 1f + Mathf.InverseLerp(this._switchToSoarPoint, -1f, direction.y) * this._directionToFlap;
				}
				this._animator.SetFloat(Bird.int_2, num * commonSpeedMult * this._speedToFlap);
				this.vector3_0 = direction;
				return;
			}
		}

		// Token: 0x0400CB09 RID: 51977
		[SerializeField]
		private Animator _animator;

		// Token: 0x0400CB0A RID: 51978
		[SerializeField]
		public Transform Carina;

		// Token: 0x0400CB0B RID: 51979
		[SerializeField]
		private float _shaftAngleSmooth = 0.1f;

		// Token: 0x0400CB0C RID: 51980
		[SerializeField]
		private float _directionChangeSensitivity = 360f;

		// Token: 0x0400CB0D RID: 51981
		[SerializeField]
		private float _switchToSoarPoint = -0.05f;

		// Token: 0x0400CB0E RID: 51982
		[SerializeField]
		private float _speedToFlap = 0.1f;

		// Token: 0x0400CB0F RID: 51983
		[SerializeField]
		private float _directionToFlap = 1f;

		// Token: 0x0400CB10 RID: 51984
		private Vector3 vector3_0;

		// Token: 0x0400CB11 RID: 51985
		private float float_0;

		// Token: 0x0400CB12 RID: 51986
		private float float_1;

		// Token: 0x0400CB13 RID: 51987
		private static readonly int int_0 = Animator.StringToHash("flight");

		// Token: 0x0400CB14 RID: 51988
		private static readonly int int_1 = Animator.StringToHash("soar");

		// Token: 0x0400CB15 RID: 51989
		private static readonly int int_2 = Animator.StringToHash("speedMult");
	}
}

using System;
using UnityEngine;

namespace EFT.Utilities
{
	// Token: 0x020015A2 RID: 5538
	public class XCoordRotation : MonoBehaviour
	{
		// Token: 0x17001ACF RID: 6863
		// (get) Token: 0x0600AF0F RID: 44815 RVA: 0x001EC74B File Offset: 0x001EA94B
		// (set) Token: 0x0600AF10 RID: 44816 RVA: 0x001EC753 File Offset: 0x001EA953
		public float CurrentYaw { get; set; }

		// Token: 0x0600AF11 RID: 44817 RVA: 0x001EC75C File Offset: 0x001EA95C
		public void Init(Transform model)
		{
			this._rotator = model;
			this.CurrentYaw = model.eulerAngles.y;
		}

		// Token: 0x0600AF12 RID: 44818 RVA: 0x0050E6B0 File Offset: 0x0050C8B0
		public void Rotate(float angle)
		{
			float rotation = this.CurrentYaw - angle * this._rotationSpeed;
			this.SetRotation(rotation);
		}

		// Token: 0x0600AF13 RID: 44819 RVA: 0x001EC776 File Offset: 0x001EA976
		public void SetRotation(float yaw)
		{
			if (this._rotator == null)
			{
				return;
			}
			this.CurrentYaw = this.method_0(yaw);
			this._rotator.localRotation = Quaternion.Euler(0f, this.CurrentYaw, 0f);
		}

		// Token: 0x0600AF14 RID: 44820 RVA: 0x001EC7B4 File Offset: 0x001EA9B4
		public float method_0(float value)
		{
			if (value >= 360f)
			{
				value -= 360f;
			}
			else if (value < 0f)
			{
				value += 360f;
			}
			return value;
		}

		// Token: 0x04008DCE RID: 36302
		[SerializeField]
		private float _rotationSpeed = 0.3f;

		// Token: 0x04008DCF RID: 36303
		private Transform _rotator;
	}
}

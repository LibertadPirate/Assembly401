using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D50 RID: 7504
	public class MapZoomer : MonoBehaviour
	{
		// Token: 0x0600E5B1 RID: 58801 RVA: 0x005A9F78 File Offset: 0x005A8178
		public void Start()
		{
			if (this._fullMap != null)
			{
				this.rectTransform_0 = (RectTransform)this._fullMap.transform;
			}
			if (this.rectTransform_0 == null)
			{
				return;
			}
			this.rectTransform_0.localScale = new Vector3(this.float_0, this.float_0, 1f);
			this.rectTransform_0.localPosition = Vector3.zero;
			this._zoomScroll.value = Mathf.InverseLerp(0.95f, -1f, this.rectTransform_0.localScale.y);
		}

		// Token: 0x0600E5B2 RID: 58802 RVA: 0x005AA014 File Offset: 0x005A8214
		public void FixedUpdate()
		{
			if (this.rectTransform_0.Equals(null))
			{
				return;
			}
			float num = Input.GetAxis("Mouse ScrollWheel") / this.scrollSensitivity;
			float axis = Input.GetAxis("Mouse X");
			float axis2 = Input.GetAxis("Mouse Y");
			Vector3 localScale = this.rectTransform_0.localScale;
			float num2 = localScale.x + num;
			float num3 = localScale.y + num;
			if (num2 > this.float_0 && num2 < this.float_1 && (this.vector3_1.x != num2 || this.vector3_1.y != num3))
			{
				this.rectTransform_0.localScale = new Vector3(num2, num3, 1f);
				this.vector3_1 = this.rectTransform_0.localScale;
				this._zoomScroll.value = Mathf.InverseLerp(0.95f, -1f, localScale.y);
			}
			if (!Input.GetMouseButton(0))
			{
				return;
			}
			this.rectTransform_0.localPosition = this.method_0(axis, axis2);
		}

		// Token: 0x0600E5B3 RID: 58803 RVA: 0x005AA110 File Offset: 0x005A8310
		public Vector3 method_0(float h, float v)
		{
			Vector3 localPosition = this.rectTransform_0.localPosition;
			float num = localPosition.x + h * this.float_2;
			float num2 = localPosition.y + v * this.float_2;
			Vector3 localScale = this.rectTransform_0.localScale;
			float num3 = (localScale.x <= this.float_0 + 0.1f) ? this.minCof : this.maxCof;
			float num4 = (localScale.y <= this.float_0 + 0.1f) ? this.minCof : this.maxCof;
			if (Math.Abs(num) > Mathf.Abs(this.rectTransform_0.sizeDelta.x * this.rectTransform_0.localScale.x / num3 / 2f))
			{
				num = Mathf.Sign(num) * this.rectTransform_0.sizeDelta.x * this.rectTransform_0.localScale.x / num3 / 2f;
			}
			if (Math.Abs(num2) > Mathf.Abs(this.rectTransform_0.sizeDelta.y * this.rectTransform_0.localScale.y / num4 / 2f))
			{
				num2 = Mathf.Sign(num2) * this.rectTransform_0.sizeDelta.y * this.rectTransform_0.localScale.y / num4 / 2f;
			}
			return new Vector3(num, num2);
		}

		// Token: 0x0400ADD8 RID: 44504
		[SerializeField]
		private float minCof = 5f;

		// Token: 0x0400ADD9 RID: 44505
		[SerializeField]
		private float maxCof = 2f;

		// Token: 0x0400ADDA RID: 44506
		[SerializeField]
		private float scrollSensitivity = 2f;

		// Token: 0x0400ADDB RID: 44507
		[SerializeField]
		private GameObject _fullMap;

		// Token: 0x0400ADDC RID: 44508
		[SerializeField]
		private Scrollbar _zoomScroll;

		// Token: 0x0400ADDD RID: 44509
		private RectTransform rectTransform_0;

		// Token: 0x0400ADDE RID: 44510
		private Vector3 vector3_0;

		// Token: 0x0400ADDF RID: 44511
		private Vector3 vector3_1;

		// Token: 0x0400ADE0 RID: 44512
		private float float_0 = 0.35f;

		// Token: 0x0400ADE1 RID: 44513
		private float float_1 = 0.9f;

		// Token: 0x0400ADE2 RID: 44514
		private float float_2 = 30f;
	}
}

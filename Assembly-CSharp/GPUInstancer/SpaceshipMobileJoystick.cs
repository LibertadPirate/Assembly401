using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GPUInstancer
{
	// Token: 0x02000C33 RID: 3123
	public class SpaceshipMobileJoystick : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IDragHandler
	{
		// Token: 0x060060B3 RID: 24755 RVA: 0x001B88BB File Offset: 0x001B6ABB
		public void Start()
		{
			this.image_0 = base.GetComponent<Image>();
			this.image_1 = base.transform.GetChild(0).GetComponent<Image>();
			this.inputDirection = Vector3.zero;
		}

		// Token: 0x060060B4 RID: 24756 RVA: 0x004031FC File Offset: 0x004013FC
		public virtual void OnDrag(PointerEventData data)
		{
			this.vector2_0 = Vector2.zero;
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.image_0.rectTransform, data.position, data.pressEventCamera, out this.vector2_0))
			{
				this.inputDirection.x = this.vector2_0.x / this.image_0.rectTransform.sizeDelta.x * 2f + (float)((this.image_0.rectTransform.pivot.x == 1f) ? 1 : -1);
				this.inputDirection.z = this.vector2_0.y / this.image_0.rectTransform.sizeDelta.y * 2f + (float)((this.image_0.rectTransform.pivot.y == 1f) ? 1 : -1);
				this.inputDirection = Vector3.ClampMagnitude(this.inputDirection, 1f);
				this.image_1.rectTransform.anchoredPosition = new Vector3(this.inputDirection.x * (this.image_0.rectTransform.sizeDelta.x / 3f), this.inputDirection.z * (this.image_0.rectTransform.sizeDelta.y / 3f));
			}
		}

		// Token: 0x060060B5 RID: 24757 RVA: 0x001B88EB File Offset: 0x001B6AEB
		public virtual void OnPointerDown(PointerEventData data)
		{
			this.OnDrag(data);
		}

		// Token: 0x060060B6 RID: 24758 RVA: 0x001B88F4 File Offset: 0x001B6AF4
		public virtual void OnPointerUp(PointerEventData data)
		{
			this.inputDirection = Vector3.zero;
			this.image_1.rectTransform.anchoredPosition = Vector3.zero;
		}

		// Token: 0x0400554E RID: 21838
		[HideInInspector]
		public Vector3 inputDirection;

		// Token: 0x0400554F RID: 21839
		private Image image_0;

		// Token: 0x04005550 RID: 21840
		private Image image_1;

		// Token: 0x04005551 RID: 21841
		private Vector2 vector2_0;
	}
}

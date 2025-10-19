using System;
using EFT.UI.WeaponModding;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F77 RID: 8055
	[ExecuteInEditMode]
	public class CameraViewporter : MonoBehaviour
	{
		// Token: 0x17002995 RID: 10645
		// (get) Token: 0x0600F87A RID: 63610 RVA: 0x0021FAFF File Offset: 0x0021DCFF
		public Camera TargetCamera
		{
			get
			{
				return this._weaponPreview.WeaponPreviewCamera;
			}
		}

		// Token: 0x0600F87B RID: 63611 RVA: 0x0021FB0C File Offset: 0x0021DD0C
		public void OnEnable()
		{
			this.rectTransform_0 = (base.transform as RectTransform);
			this.canvas_0 = base.GetComponentInParent<Canvas>();
			if (this.TargetCamera != null)
			{
				this.TargetCamera.enabled = true;
			}
		}

		// Token: 0x0600F87C RID: 63612 RVA: 0x005F03D4 File Offset: 0x005EE5D4
		public void Update()
		{
			if (this.rectTransform_0 == null || this.canvas_0 == null)
			{
				return;
			}
			if (this.TargetCamera == null)
			{
				return;
			}
			switch (this.canvas_0.renderMode)
			{
			case RenderMode.ScreenSpaceOverlay:
			{
				Vector3 vector = base.transform.TransformPoint(this.rectTransform_0.rect.min);
				Vector3 vector2 = base.transform.TransformPoint(this.rectTransform_0.rect.max);
				Vector2 vector3 = new Vector2(vector.x / (float)Screen.width, vector.y / (float)Screen.height);
				Vector2 a = new Vector2(vector2.x / (float)Screen.width, vector2.y / (float)Screen.height);
				this.TargetCamera.rect = new Rect(vector3.x, vector3.y, (a - vector3).x, (a - vector3).y);
				return;
			}
			case RenderMode.ScreenSpaceCamera:
			{
				Vector3 position = base.transform.TransformPoint(this.rectTransform_0.rect.min);
				Vector3 position2 = base.transform.TransformPoint(this.rectTransform_0.rect.max);
				Vector3 vector4 = this.canvas_0.worldCamera.WorldToViewportPoint(position);
				Vector3 a2 = this.canvas_0.worldCamera.WorldToViewportPoint(position2);
				this.TargetCamera.rect = new Rect(vector4.x, vector4.y, (a2 - vector4).x, (a2 - vector4).y);
				return;
			}
			case RenderMode.WorldSpace:
				return;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x0600F87D RID: 63613 RVA: 0x005F05AC File Offset: 0x005EE7AC
		public Vector2 WorldToLocalScreenPosition(Vector3 worldPosition)
		{
			Vector3 vector = this.TargetCamera.WorldToViewportPoint(worldPosition);
			Vector2 size = this.rectTransform_0.rect.size;
			return new Vector2(size.x * vector.x, size.y * vector.y);
		}

		// Token: 0x0600F87E RID: 63614 RVA: 0x0021FB45 File Offset: 0x0021DD45
		public void OnDisable()
		{
			if (this.TargetCamera != null)
			{
				this.TargetCamera.enabled = false;
			}
		}

		// Token: 0x0400BE61 RID: 48737
		[SerializeField]
		private WeaponPreview _weaponPreview;

		// Token: 0x0400BE62 RID: 48738
		private Canvas canvas_0;

		// Token: 0x0400BE63 RID: 48739
		private RectTransform rectTransform_0;
	}
}

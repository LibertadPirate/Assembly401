using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F3E RID: 7998
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform))]
	public class PixelPerfectSpriteScaler : UIBehaviour
	{
		// Token: 0x0600F68C RID: 63116 RVA: 0x005EB008 File Offset: 0x005E9208
		public override void Awake()
		{
			base.Awake();
			this.image_0 = base.gameObject.GetComponent<Image>();
			this.rectTransform_0 = base.gameObject.GetComponent<RectTransform>();
			this.vector2_0 = this.rectTransform_0.offsetMin;
			this.vector2_1 = this.rectTransform_0.offsetMax;
			Vector2 anchorMin = this.rectTransform_0.anchorMin;
			Vector2 anchorMax = this.rectTransform_0.anchorMax;
			bool flag = this._sidesToScale.HasFlag(PixelPerfectSpriteScaler.EScaleSide.Top) && !anchorMax.y.ApproxEquals(1f);
			bool flag2 = this._sidesToScale.HasFlag(PixelPerfectSpriteScaler.EScaleSide.Left) && !anchorMin.x.ApproxEquals(0f);
			bool flag3 = this._sidesToScale.HasFlag(PixelPerfectSpriteScaler.EScaleSide.Bottom) && !anchorMin.y.ApproxEquals(0f);
			bool flag4 = this._sidesToScale.HasFlag(PixelPerfectSpriteScaler.EScaleSide.Right) && !anchorMax.x.ApproxEquals(1f);
			if (flag || flag2 || flag3 || flag4)
			{
				base.enabled = false;
				Debug.LogError("PixelPerfectSpriteScaler is placed on a wrong Image " + base.gameObject.name + "\n" + this.GetFullPath());
			}
		}

		// Token: 0x0600F68D RID: 63117 RVA: 0x0021E282 File Offset: 0x0021C482
		public override void OnEnable()
		{
			base.OnEnable();
			GClass3825.OnResolutionChanged += this.method_0;
			this.method_1();
		}

		// Token: 0x0600F68E RID: 63118 RVA: 0x0021E2A1 File Offset: 0x0021C4A1
		public override void OnDisable()
		{
			base.OnDisable();
			GClass3825.OnResolutionChanged -= this.method_0;
		}

		// Token: 0x0600F68F RID: 63119 RVA: 0x0021E2BA File Offset: 0x0021C4BA
		public void method_0()
		{
			this.method_1();
		}

		// Token: 0x0600F690 RID: 63120 RVA: 0x005EB168 File Offset: 0x005E9368
		public void method_1()
		{
			Vector3 lossyScale = base.transform.lossyScale;
			float num = Math.Min(lossyScale.x, lossyScale.y);
			if (this.image_0 != null)
			{
				if (num.ApproxEquals(this.image_0.pixelsPerUnitMultiplier))
				{
					return;
				}
				this.image_0.pixelsPerUnitMultiplier = num;
				this.image_0.SetVerticesDirty();
			}
			Vector2 offsetMin = this.rectTransform_0.offsetMin;
			Vector2 offsetMax = this.rectTransform_0.offsetMax;
			if (this._sidesToScale.HasFlag(PixelPerfectSpriteScaler.EScaleSide.Top))
			{
				offsetMax.y = this.vector2_1.y / num;
			}
			if (this._sidesToScale.HasFlag(PixelPerfectSpriteScaler.EScaleSide.Left))
			{
				offsetMin.x = this.vector2_0.x / num;
			}
			if (this._sidesToScale.HasFlag(PixelPerfectSpriteScaler.EScaleSide.Bottom))
			{
				offsetMin.y = this.vector2_0.y / num;
			}
			if (this._sidesToScale.HasFlag(PixelPerfectSpriteScaler.EScaleSide.Right))
			{
				offsetMax.x = this.vector2_1.x / num;
			}
			this.rectTransform_0.offsetMin = offsetMin;
			this.rectTransform_0.offsetMax = offsetMax;
		}

		// Token: 0x0400BD03 RID: 48387
		[SerializeField]
		private PixelPerfectSpriteScaler.EScaleSide _sidesToScale = PixelPerfectSpriteScaler.EScaleSide.All;

		// Token: 0x0400BD04 RID: 48388
		private Image image_0;

		// Token: 0x0400BD05 RID: 48389
		private RectTransform rectTransform_0;

		// Token: 0x0400BD06 RID: 48390
		private Vector2 vector2_0;

		// Token: 0x0400BD07 RID: 48391
		private Vector2 vector2_1;

		// Token: 0x0200364E RID: 13902
		[Flags]
		public enum EScaleSide
		{
			// Token: 0x04011CE7 RID: 72935
			Top = 1,
			// Token: 0x04011CE8 RID: 72936
			Left = 2,
			// Token: 0x04011CE9 RID: 72937
			Bottom = 4,
			// Token: 0x04011CEA RID: 72938
			Right = 8,
			// Token: 0x04011CEB RID: 72939
			All = 15
		}
	}
}

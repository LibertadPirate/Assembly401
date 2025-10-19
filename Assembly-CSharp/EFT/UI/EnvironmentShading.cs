using System;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001DE7 RID: 7655
	public class EnvironmentShading : SerializedMonoBehaviour
	{
		// Token: 0x0600EA76 RID: 60022 RVA: 0x005B9F98 File Offset: 0x005B8198
		public void SetDefaultShading(CanvasGroup canvasGroup)
		{
			CanvasGroup canvasGroup2;
			if (this._environmentShadings.TryGetValue(EShadingType.None, out canvasGroup2))
			{
				EnvironmentShading.smethod_0(canvasGroup2);
			}
			this._environmentShadings[EShadingType.None] = canvasGroup;
			this.ResetShading();
		}

		// Token: 0x0600EA77 RID: 60023 RVA: 0x002149D9 File Offset: 0x00212BD9
		public void ResetShading()
		{
			this.SetShading(this.eshadingType_0, true);
		}

		// Token: 0x0600EA78 RID: 60024 RVA: 0x005B9FD0 File Offset: 0x005B81D0
		public void SetShading(EShadingType type, bool force = false)
		{
			if (!force && this.eshadingType_0 == type)
			{
				return;
			}
			foreach (KeyValuePair<EShadingType, CanvasGroup> keyValuePair in this._environmentShadings)
			{
				EShadingType eshadingType;
				CanvasGroup canvasGroup;
				keyValuePair.Deconstruct(out eshadingType, out canvasGroup);
				EShadingType eshadingType2 = eshadingType;
				CanvasGroup canvasGroup2 = canvasGroup;
				if (eshadingType2 == type)
				{
					this.eshadingType_0 = type;
					this.canvasGroup_0 = canvasGroup2;
					this.SetShadingVisibility(this.bool_0, 0f);
					this.canvasGroup_0.gameObject.SetActive(true);
				}
				else
				{
					EnvironmentShading.smethod_0(canvasGroup2);
				}
			}
		}

		// Token: 0x0600EA79 RID: 60025 RVA: 0x005BA074 File Offset: 0x005B8274
		public void SetShadingVisibility(bool visible, float duration = 0.8f)
		{
			this.bool_0 = visible;
			if (this.canvasGroup_0 == null)
			{
				return;
			}
			this.canvasGroup_0.DOKill(false);
			float num = visible ? 1f : 0f;
			if (duration.IsZero())
			{
				this.canvasGroup_0.alpha = num;
				return;
			}
			float num2 = Math.Abs(this.canvasGroup_0.alpha - num);
			this.canvasGroup_0.DOFade(num, duration * num2);
		}

		// Token: 0x0600EA7A RID: 60026 RVA: 0x002149E8 File Offset: 0x00212BE8
		public static void smethod_0(CanvasGroup canvasGroup)
		{
			canvasGroup.DOKill(false);
			canvasGroup.alpha = 0f;
			canvasGroup.gameObject.SetActive(false);
		}

		// Token: 0x0400B21A RID: 45594
		private const float float_0 = 0.8f;

		// Token: 0x0400B21B RID: 45595
		[SerializeField]
		private Dictionary<EShadingType, CanvasGroup> _environmentShadings;

		// Token: 0x0400B21C RID: 45596
		private bool bool_0;

		// Token: 0x0400B21D RID: 45597
		private CanvasGroup canvasGroup_0;

		// Token: 0x0400B21E RID: 45598
		private EShadingType eshadingType_0;
	}
}

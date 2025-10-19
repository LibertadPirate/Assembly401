using System;
using System.Collections;
using TMPro;
using UnityEngine;

namespace EFT.AnimationSequencePlayer
{
	// Token: 0x020021B6 RID: 8630
	public class SubtitleHandler : MonoBehaviour
	{
		// Token: 0x06010C06 RID: 68614 RVA: 0x0022E29B File Offset: 0x0022C49B
		public void Awake()
		{
			GClass4065.OnSubtitleChanged += this.method_0;
			this._layoutRoot.gameObject.SetActive(false);
		}

		// Token: 0x06010C07 RID: 68615 RVA: 0x0022E2BF File Offset: 0x0022C4BF
		public void OnDestroy()
		{
			GClass4065.OnSubtitleChanged -= this.method_0;
		}

		// Token: 0x06010C08 RID: 68616 RVA: 0x0063B20C File Offset: 0x0063940C
		public void method_0(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				this._layoutRoot.gameObject.SetActive(false);
				return;
			}
			this._layoutRoot.gameObject.SetActive(true);
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
			}
			this.coroutine_0 = base.StartCoroutine(this.method_1(text));
		}

		// Token: 0x06010C09 RID: 68617 RVA: 0x0022E2D2 File Offset: 0x0022C4D2
		public IEnumerator method_1(string text)
		{
			SubtitleHandler.Class3636 @class = new SubtitleHandler.Class3636(0);
			@class.subtitleHandler_0 = this;
			@class.text = text;
			return @class;
		}

		// Token: 0x0400CD63 RID: 52579
		[SerializeField]
		private RectTransform _layoutRoot;

		// Token: 0x0400CD64 RID: 52580
		[SerializeField]
		private TMP_Text _subtitle;

		// Token: 0x0400CD65 RID: 52581
		private Coroutine coroutine_0;
	}
}

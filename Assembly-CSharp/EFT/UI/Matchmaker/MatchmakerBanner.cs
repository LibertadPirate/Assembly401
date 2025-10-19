using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FDD RID: 8157
	public class MatchmakerBanner : UIElement
	{
		// Token: 0x0600FB96 RID: 64406 RVA: 0x0022200D File Offset: 0x0022020D
		public void Init(string bannerName, string description, Sprite sprite)
		{
			this.BannerName = bannerName;
			this.BannerDescription = description;
			this._bannerImage.sprite = sprite;
		}

		// Token: 0x0600FB97 RID: 64407 RVA: 0x005FCCA4 File Offset: 0x005FAEA4
		public void SetSelected(bool value)
		{
			if (this.bool_0 != !value)
			{
				return;
			}
			this.bool_0 = value;
			if (this.bool_0)
			{
				this._bannerCanvasGroup.alpha = 1f;
			}
			this._imageCanvasGroup.SoftChange(this.bool_0, ref this.coroutine_0, new Action(this.method_0), 2f);
		}

		// Token: 0x0600FB98 RID: 64408 RVA: 0x00222029 File Offset: 0x00220229
		public override void Close()
		{
			if (this.coroutine_0 != null)
			{
				StaticManager.KillCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
			base.Close();
			UnityEngine.Object.DestroyImmediate(base.gameObject);
		}

		// Token: 0x0600FB9A RID: 64410 RVA: 0x0022205E File Offset: 0x0022025E
		[CompilerGenerated]
		public void method_0()
		{
			if (!this.bool_0)
			{
				this._bannerCanvasGroup.alpha = 0f;
			}
			this.coroutine_0 = null;
		}

		// Token: 0x0400C194 RID: 49556
		[SerializeField]
		private Image _bannerImage;

		// Token: 0x0400C195 RID: 49557
		[SerializeField]
		private CanvasGroup _imageCanvasGroup;

		// Token: 0x0400C196 RID: 49558
		[SerializeField]
		private CanvasGroup _bannerCanvasGroup;

		// Token: 0x0400C197 RID: 49559
		[HideInInspector]
		public string BannerName;

		// Token: 0x0400C198 RID: 49560
		[HideInInspector]
		public string BannerDescription;

		// Token: 0x0400C199 RID: 49561
		private const float float_0 = 2f;

		// Token: 0x0400C19A RID: 49562
		private bool bool_0;

		// Token: 0x0400C19B RID: 49563
		private Coroutine coroutine_0;
	}
}

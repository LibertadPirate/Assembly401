using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200142C RID: 5164
	public class AreaRequirementIcon : AreaIcon
	{
		// Token: 0x0600A5E0 RID: 42464 RVA: 0x001E6172 File Offset: 0x001E4372
		public void Show(AreaData data, AreaRequirement requirement)
		{
			this.UI.Dispose();
			this.areaRequirement_0 = requirement;
			base.SetData(data);
		}

		// Token: 0x0600A5E1 RID: 42465 RVA: 0x001E618D File Offset: 0x001E438D
		public override void SetLevel()
		{
			base.SetLevel(this.areaRequirement_0.RequiredLevel);
		}

		// Token: 0x0600A5E2 RID: 42466 RVA: 0x004F3364 File Offset: 0x004F1564
		public override void SetStatus()
		{
			if (this == null)
			{
				return;
			}
			TweenerCore<Color, Color, ColorOptions> backImageFade = this.BackImageFade;
			if (backImageFade != null)
			{
				backImageFade.Pause<TweenerCore<Color, Color, ColorOptions>>();
			}
			base.BackgroundImage.sprite = (this.areaRequirement_0.Fulfilled ? base.DefaultSprite : base.ErrorSprite);
			base.LockedIcon.SetActive(false);
			base.UnlockedIcon.SetActive(false);
			base.ReadyToUpgradeIcon.SetActive(false);
			base.ConstructingIcon.SetActive(false);
			base.UpgradingIcon.SetActive(false);
		}

		// Token: 0x0400864F RID: 34383
		private AreaRequirement areaRequirement_0;
	}
}

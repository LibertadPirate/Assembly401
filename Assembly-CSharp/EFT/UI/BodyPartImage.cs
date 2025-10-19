using System;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.UI.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D95 RID: 7573
	public class BodyPartImage : UIElement
	{
		// Token: 0x0600E7F0 RID: 59376 RVA: 0x0021281A File Offset: 0x00210A1A
		public void Show(IHealthController healthController, EBodyPart bodyPart)
		{
			this.ehealthColorScheme_0 = Singleton<SharedGameSettingsClass>.Instance.Game.Settings.HealthColor;
			this.float_1 = -1f;
			this.ihealthController_0 = healthController;
			this.ebodyPart_0 = bodyPart;
			base.ShowGameObject();
		}

		// Token: 0x0600E7F1 RID: 59377 RVA: 0x005B1C10 File Offset: 0x005AFE10
		public void Update()
		{
			if (this.ihealthController_0 == null)
			{
				return;
			}
			float normalized = this.ihealthController_0.GetBodyPartHealth(this.ebodyPart_0, false).Normalized;
			if (Math.Abs(normalized - this.float_1) < Mathf.Epsilon)
			{
				return;
			}
			this.float_1 = normalized;
			bool destroyed = this.ihealthController_0.IsBodyPartDestroyed(this.ebodyPart_0);
			this._bodyPartImage.color = this.ehealthColorScheme_0.GetBodyPartColor(this.float_1, destroyed).Saturation(0.5f);
		}

		// Token: 0x0400AFA9 RID: 44969
		private const float float_0 = 0.5f;

		// Token: 0x0400AFAA RID: 44970
		[SerializeField]
		private Image _bodyPartImage;

		// Token: 0x0400AFAB RID: 44971
		private IHealthController ihealthController_0;

		// Token: 0x0400AFAC RID: 44972
		private EBodyPart ebodyPart_0;

		// Token: 0x0400AFAD RID: 44973
		private float float_1;

		// Token: 0x0400AFAE RID: 44974
		private EHealthColorScheme ehealthColorScheme_0;
	}
}

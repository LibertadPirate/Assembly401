using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EFT.HealthSystem;
using EFT.UI.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Health
{
	// Token: 0x0200205C RID: 8284
	public class BodyPartView : UIElement
	{
		// Token: 0x060101C2 RID: 65986 RVA: 0x002270D1 File Offset: 0x002252D1
		public void Awake()
		{
			this.color_0 = this._healthBarBorder.color;
		}

		// Token: 0x060101C3 RID: 65987 RVA: 0x006141C0 File Offset: 0x006123C0
		public void Show(IHealthController healthController, EBodyPart bodyPart, SimpleTooltip tooltip, GClass2198 damageHistory = null)
		{
			this.bool_0 = true;
			base.ShowGameObject();
			this.ihealthController_0 = healthController;
			this.ebodyPart_0 = bodyPart;
			this._effectsPanel.Show(healthController, bodyPart, tooltip);
			this.UI.AddDisposable<EffectsPanel>(this._effectsPanel);
			this._button.Show(healthController, bodyPart);
			this.UI.AddDisposable<HealthBarButton>(this._button);
			if (damageHistory != null)
			{
				this._damagePanel.Show(healthController, bodyPart, damageHistory);
			}
			this.Update();
			this.bool_0 = false;
		}

		// Token: 0x060101C4 RID: 65988 RVA: 0x002270E4 File Offset: 0x002252E4
		public void SetEffectsFilter(IEnumerable<Type> effectsFilter)
		{
			this._effectsPanel.SetEffectsFilter(effectsFilter);
		}

		// Token: 0x060101C5 RID: 65989 RVA: 0x00614248 File Offset: 0x00612448
		public void Update()
		{
			ValueStruct bodyPartHealth = this.ihealthController_0.GetBodyPartHealth(this.ebodyPart_0, false);
			float maximum = bodyPartHealth.Maximum;
			float current = bodyPartHealth.Current;
			float num = (maximum / current < 2f) ? GClass869.Floor(current, 0) : GClass869.Ceil(current, 0);
			if (Math.Abs(num - this.float_1) < Mathf.Epsilon)
			{
				return;
			}
			bool flag = this.ebodyPart_0 != EBodyPart.Common && this.ihealthController_0.IsBodyPartDestroyed(this.ebodyPart_0);
			this.float_1 = num;
			float normalized = bodyPartHealth.Normalized;
			this._valueText.text = string.Format("{0}/{1}", num, maximum);
			this._valueText.color = ((normalized > 0.15f) ? Color.white : Color.red);
			this._image.color = (flag ? new Color(0f, 0f, 0f, 1f) : ((normalized > 0.8f) ? new Color(1f, 0f, 0f, 0f) : new Color(1f, 0f, 0f, 1f - normalized / 0.8f)));
			if (!this.bool_0 && !GClass2340.InRaid)
			{
				this._healthBar.DOKill(false);
				this._healthBar.DOFillAmount(bodyPartHealth.Normalized, 1f).SetEase(Ease.OutCubic);
			}
			else
			{
				this._healthBar.fillAmount = bodyPartHealth.Normalized;
			}
			this._healthBar.color = EHealthColorScheme.GreenToRed.GetBodyPartColor(normalized / 0.8f, flag);
			this._healthBarBorder.color = (flag ? Color.red : this.color_0);
			this._brokenCross.gameObject.SetActive(flag);
		}

		// Token: 0x0400C5E8 RID: 50664
		private const float float_0 = 1f;

		// Token: 0x0400C5E9 RID: 50665
		[SerializeField]
		private CustomTextMeshProUGUI _valueText;

		// Token: 0x0400C5EA RID: 50666
		[SerializeField]
		private Image _healthBar;

		// Token: 0x0400C5EB RID: 50667
		[SerializeField]
		private Image _healthBarBorder;

		// Token: 0x0400C5EC RID: 50668
		[SerializeField]
		private Image _image;

		// Token: 0x0400C5ED RID: 50669
		[SerializeField]
		private Image _brokenCross;

		// Token: 0x0400C5EE RID: 50670
		[SerializeField]
		private EffectsPanel _effectsPanel;

		// Token: 0x0400C5EF RID: 50671
		[SerializeField]
		private DamagePanel _damagePanel;

		// Token: 0x0400C5F0 RID: 50672
		[SerializeField]
		private HealthBarButton _button;

		// Token: 0x0400C5F1 RID: 50673
		private Color color_0;

		// Token: 0x0400C5F2 RID: 50674
		private IHealthController ihealthController_0;

		// Token: 0x0400C5F3 RID: 50675
		private EBodyPart ebodyPart_0;

		// Token: 0x0400C5F4 RID: 50676
		private float float_1 = float.MinValue;

		// Token: 0x0400C5F5 RID: 50677
		private bool bool_0 = true;
	}
}

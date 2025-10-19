using System;
using System.Runtime.CompilerServices;
using EFT.UI;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.Hideout
{
	// Token: 0x0200141B RID: 5147
	public class BonusPanel : UIElement
	{
		// Token: 0x0600A562 RID: 42338 RVA: 0x004F1268 File Offset: 0x004EF468
		public void Show(SkillBonusAbstractClass bonus, Sprite sprite)
		{
			BonusPanel.Class1977 @class = new BonusPanel.Class1977();
			@class.bonusPanel_0 = this;
			base.ShowGameObject();
			this._icon.sprite = sprite;
			this._icon.SetNativeSize();
			this.skillBonusAbstractClass = bonus;
			@class.hoverTrigger = base.GameObject.GetOrAddComponent<HoverTrigger>();
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			@class.hoverTrigger.OnHoverStart += @class.method_0;
			@class.hoverTrigger.OnHoverEnd += @class.method_1;
			this.UI.AddDisposable(new Action(@class.method_2));
			this.UI.AddDisposable(new Action(@class.method_3));
		}

		// Token: 0x0600A563 RID: 42339 RVA: 0x004F1324 File Offset: 0x004EF524
		public void UpdateView(ELightStatus lightStatus, bool activeProduction, ELevelType levelType)
		{
			double num = this.skillBonusAbstractClass.ResultValue;
			if (levelType == ELevelType.Current)
			{
				if (!this.skillBonusAbstractClass.Passive && lightStatus != ELightStatus.Working)
				{
					num = 0.0;
					this.string_2 = "hideout/bonus_is_inactive_due_to_energy";
				}
				else if (this.skillBonusAbstractClass.Production && !activeProduction)
				{
					num = 0.0;
					this.string_2 = "hideout/bonus_is_inactive_due_to_production_state";
				}
				else
				{
					this.string_2 = string.Empty;
				}
			}
			this._description.text = this.skillBonusAbstractClass.LocalizationKey.Localized(null);
			this._effect.text = ((!string.IsNullOrEmpty(this.skillBonusAbstractClass.ValueFormat)) ? string.Format(this.skillBonusAbstractClass.ValueFormat, num) : string.Empty);
			if ((num.IsZero() || !this.skillBonusAbstractClass.IsPositive) && !(this.skillBonusAbstractClass is GClass1815))
			{
				this._effect.text = "<color=red>" + this._effect.text + "</color>";
			}
		}

		// Token: 0x0600A564 RID: 42340 RVA: 0x004F1438 File Offset: 0x004EF638
		public void UpdateIcon([CanBeNull] Texture2D resultValue)
		{
			if (this == null || this._icon == null)
			{
				return;
			}
			if (resultValue == null)
			{
				this._icon.sprite = null;
				return;
			}
			Sprite sprite = Sprite.Create(resultValue, new Rect(0f, 0f, (float)resultValue.width, (float)resultValue.height), Vector2.one * 0.5f);
			this._icon.sprite = sprite;
		}

		// Token: 0x0600A565 RID: 42341 RVA: 0x001E5CFA File Offset: 0x001E3EFA
		public override void Close()
		{
			this.simpleTooltip_0.Close();
			base.Close();
		}

		// Token: 0x040085EC RID: 34284
		private const string string_0 = "hideout/bonus_is_inactive_due_to_energy";

		// Token: 0x040085ED RID: 34285
		private const string string_1 = "hideout/bonus_is_inactive_due_to_production_state";

		// Token: 0x040085EE RID: 34286
		[SerializeField]
		private Image _icon;

		// Token: 0x040085EF RID: 34287
		[SerializeField]
		private TextMeshProUGUI _description;

		// Token: 0x040085F0 RID: 34288
		[SerializeField]
		private TextMeshProUGUI _effect;

		// Token: 0x040085F1 RID: 34289
		private SkillBonusAbstractClass skillBonusAbstractClass;

		// Token: 0x040085F2 RID: 34290
		private string string_2;

		// Token: 0x040085F3 RID: 34291
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x02002DDB RID: 11739
		[CompilerGenerated]
		public class Class1977
		{
			// Token: 0x060134EB RID: 79083 RVA: 0x006BF028 File Offset: 0x006BD228
			public void method_0(PointerEventData eventData)
			{
				if (!string.IsNullOrEmpty(this.bonusPanel_0.string_2))
				{
					this.bonusPanel_0.simpleTooltip_0.Show("<color=red>" + this.bonusPanel_0.string_2.Localized(null) + "</color>", null, 0f, null);
				}
			}

			// Token: 0x060134EC RID: 79084 RVA: 0x00249AC7 File Offset: 0x00247CC7
			public void method_1(PointerEventData eventData)
			{
				this.bonusPanel_0.simpleTooltip_0.Close();
			}

			// Token: 0x060134ED RID: 79085 RVA: 0x00249AD9 File Offset: 0x00247CD9
			public void method_2()
			{
				this.hoverTrigger.OnHoverStart -= this.method_0;
			}

			// Token: 0x060134EE RID: 79086 RVA: 0x00249AF2 File Offset: 0x00247CF2
			public void method_3()
			{
				this.hoverTrigger.OnHoverEnd -= this.method_1;
			}

			// Token: 0x0400FF5F RID: 65375
			public BonusPanel bonusPanel_0;

			// Token: 0x0400FF60 RID: 65376
			public HoverTrigger hoverTrigger;
		}
	}
}

using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EC9 RID: 7881
	public class SkillIcon : UIElement
	{
		// Token: 0x0600F2B4 RID: 62132 RVA: 0x0021B189 File Offset: 0x00219389
		public void Awake()
		{
			HoverTrigger orAddComponent = this._icon.gameObject.GetOrAddComponent<HoverTrigger>();
			orAddComponent.OnHoverStart += this.method_1;
			orAddComponent.OnHoverEnd += this.method_2;
		}

		// Token: 0x0600F2B5 RID: 62133 RVA: 0x0021B1BE File Offset: 0x002193BE
		[CanBeNull]
		public static Sprite smethod_0(SkillClass skill)
		{
			return EFTHardSettings.Instance.StaticIcons.SkillIdSprites.GetValueOrDefault(skill.Id);
		}

		// Token: 0x0600F2B6 RID: 62134 RVA: 0x005DCC90 File Offset: 0x005DAE90
		public void Show(SkillClass skill, [CanBeNull] IHealthController healthController, Action<bool, PointerEventData> onHover)
		{
			SkillIcon.Class3053 @class = new SkillIcon.Class3053();
			@class.healthController = healthController;
			@class.skillIcon_0 = this;
			@class.skill = skill;
			base.ShowGameObject();
			this.bool_0 = !@class.skill.Locked;
			this._alphaBlockedSkill.SetUnlockStatus(this.bool_0);
			this.action_0 = onHover;
			this.skillClass = @class.skill;
			if (@class.healthController != null)
			{
				@class.healthController.StimulatorBuffEvent += this.method_0;
				this.UI.AddDisposable(new Action(@class.method_0));
				foreach (GInterface377 ginterface in @class.healthController.GetAllActiveEffects(EBodyPart.Head).OfType<GInterface377>())
				{
					foreach (IPlayerBuff buff in ginterface.ActiveBuffs.Where(new Func<IPlayerBuff, bool>(SkillIcon.Class3052.class3052_0.method_0)))
					{
						this.method_0(buff);
					}
				}
			}
			this._classIcon.Set(@class.skill.Class);
			this._icon.sprite = SkillIcon.smethod_0(@class.skill);
			this.UI.BindEvent(@class.skill.SkillLevelChanged, new Action(@class.method_1));
		}

		// Token: 0x0600F2B7 RID: 62135 RVA: 0x005DCE24 File Offset: 0x005DB024
		public void method_0(IPlayerBuff buff)
		{
			if (buff.Settings.BuffType == EStimulatorBuffType.SkillRate && !(buff.Settings.SkillName != this.skillClass.Id.ToString()))
			{
				if (buff.Active)
				{
					this._skillBuffIcon.Show(buff);
				}
				else
				{
					this._skillBuffIcon.Close();
				}
				this._levelPanel.SetLevel(this.skillClass);
				return;
			}
		}

		// Token: 0x0600F2BA RID: 62138 RVA: 0x0021B200 File Offset: 0x00219400
		[CompilerGenerated]
		public void method_1(PointerEventData eventData)
		{
			if (!this.bool_0)
			{
				return;
			}
			this.action_0(true, eventData);
		}

		// Token: 0x0600F2BB RID: 62139 RVA: 0x0021B218 File Offset: 0x00219418
		[CompilerGenerated]
		public void method_2(PointerEventData eventData)
		{
			if (!this.bool_0)
			{
				return;
			}
			this.action_0(false, eventData);
		}

		// Token: 0x0400B975 RID: 47477
		[SerializeField]
		private Image _border;

		// Token: 0x0400B976 RID: 47478
		[SerializeField]
		private TextMeshProUGUI _progress;

		// Token: 0x0400B977 RID: 47479
		[SerializeField]
		private Image _icon;

		// Token: 0x0400B978 RID: 47480
		[SerializeField]
		private SkillLevelPanel _levelPanel;

		// Token: 0x0400B979 RID: 47481
		[SerializeField]
		private SkillClassIcon _classIcon;

		// Token: 0x0400B97A RID: 47482
		[SerializeField]
		private HoverTooltipArea _alphaBlockedSkill;

		// Token: 0x0400B97B RID: 47483
		[SerializeField]
		private SkillBuffIcon _skillBuffIcon;

		// Token: 0x0400B97C RID: 47484
		private SkillClass skillClass;

		// Token: 0x0400B97D RID: 47485
		private static readonly Color color_0 = new Color32(183, 112, 0, byte.MaxValue);

		// Token: 0x0400B97E RID: 47486
		private Action<bool, PointerEventData> action_0;

		// Token: 0x0400B97F RID: 47487
		private bool bool_0;

		// Token: 0x020035BE RID: 13758
		[CompilerGenerated]
		[Serializable]
		public class Class3052
		{
			// Token: 0x06014F7C RID: 85884 RVA: 0x0025BB5C File Offset: 0x00259D5C
			public bool method_0(IPlayerBuff x)
			{
				return x.Active;
			}

			// Token: 0x04011AEB RID: 72427
			public static readonly SkillIcon.Class3052 class3052_0 = new SkillIcon.Class3052();

			// Token: 0x04011AEC RID: 72428
			public static Func<IPlayerBuff, bool> func_0;
		}

		// Token: 0x020035BF RID: 13759
		[CompilerGenerated]
		public class Class3053
		{
			// Token: 0x06014F7E RID: 85886 RVA: 0x0025BB6C File Offset: 0x00259D6C
			public void method_0()
			{
				this.healthController.StimulatorBuffEvent -= this.skillIcon_0.method_0;
			}

			// Token: 0x06014F7F RID: 85887 RVA: 0x00704034 File Offset: 0x00702234
			public void method_1()
			{
				bool isEliteLevel = this.skillIcon_0.skillClass.IsEliteLevel;
				float num = (float)Math.Round((double)(this.skill.LevelProgress * (float)this.skill.LevelExp), 2);
				this.skillIcon_0._progress.text = (isEliteLevel ? ("<color=#c5c3b2>" + "maxed".Localized(null) + "</color>") : string.Format("<color=#c5c3b2><b>{0}</b></color>/{1}", num, this.skill.LevelExp.ToString()));
				this.skillIcon_0._border.color = (isEliteLevel ? SkillIcon.color_0 : Color.white);
				this.skillIcon_0._levelPanel.SetLevel(this.skillIcon_0.skillClass);
			}

			// Token: 0x04011AED RID: 72429
			public IHealthController healthController;

			// Token: 0x04011AEE RID: 72430
			public SkillIcon skillIcon_0;

			// Token: 0x04011AEF RID: 72431
			public SkillClass skill;
		}
	}
}

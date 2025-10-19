using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001ECC RID: 7884
	public class SkillPanel : UIElement
	{
		// Token: 0x0600F2C0 RID: 62144 RVA: 0x005DCF28 File Offset: 0x005DB128
		public void Show(SkillClass skill, IHealthController healthController)
		{
			base.ShowGameObject();
			this.skillClass = skill;
			this.ihealthController_0 = healthController;
			this._alphaBlockedSkill.SetUnlockStatus(!this.skillClass.Locked, false);
			this._name.text = this.skillClass.Id.ToString().Localized(null);
			this.skillTooltip_0 = ItemUiContext.Instance.SkillTooltip;
			this._skillIcon.Show(this.skillClass, this.ihealthController_0, new Action<bool, PointerEventData>(this.method_2));
			this.UI.AddDisposable<SkillIcon>(this._skillIcon);
			this.gclass3822_0 = this.UI.AddViewList<SkillManager.SkillBuffAbstractClass, BuffIcon>(this.skillClass.Buffs.Where(new Func<SkillManager.SkillBuffAbstractClass, bool>(SkillPanel.Class3055.class3055_0.method_0)).OrderBy(new Func<SkillManager.SkillBuffAbstractClass, SkillManager.EBuffType>(SkillPanel.Class3055.class3055_0.method_1)), this._buffIconTemplate, this._buffsContainer, new Action<SkillManager.SkillBuffAbstractClass, BuffIcon>(this.method_3));
			this.UI.AddDisposable<GClass3822<SkillManager.SkillBuffAbstractClass, BuffIcon>>(this.gclass3822_0);
			this.UI.AddDisposable(this.skillClass.SkillExperienceChanged.Bind(new Action(this.method_1)));
			foreach (IPlayerBuff buff in this.ihealthController_0.GetAllActiveEffects(EBodyPart.Head).OfType<GInterface377>().SelectMany(new Func<GInterface377, IEnumerable<IPlayerBuff>>(SkillPanel.Class3055.class3055_0.method_2)))
			{
				this.method_0(buff);
			}
			this.ihealthController_0.StimulatorBuffEvent += this.method_0;
			this.UI.AddDisposable(new Action(this.method_4));
		}

		// Token: 0x0600F2C1 RID: 62145 RVA: 0x0021B240 File Offset: 0x00219440
		public void method_0(IPlayerBuff buff)
		{
			if (buff.Settings.BuffType == EStimulatorBuffType.SkillRate && !(buff.Settings.SkillName != this.skillClass.Id.ToString()))
			{
				this.method_1();
				return;
			}
		}

		// Token: 0x0600F2C2 RID: 62146 RVA: 0x005DD124 File Offset: 0x005DB324
		public void method_1()
		{
			bool isEliteLevel = this.skillClass.IsEliteLevel;
			int buff = this.skillClass.Buff;
			bool flag = buff != 0;
			int summaryLevel = this.skillClass.SummaryLevel;
			this._level.text = (flag ? string.Format("{0}<color={1}>{2}</color>", "Level ".Localized(null), (buff > 0) ? "#54C1FFFF" : "#C40000FF", summaryLevel) : (isEliteLevel ? "<color=#c78b2c>ELITE Level</color>".Localized(null) : string.Format("{0}{1}", "Level ".Localized(null), summaryLevel)));
			this._effectivenessDown.SetActive(this.skillClass.Effectiveness < 1f && GClass2340.InRaid && !isEliteLevel);
			this._effectivenessUp.SetActive(this.skillClass.Effectiveness > 1f && GClass2340.InRaid && !isEliteLevel);
			this._currentProgressFill.sprite = (isEliteLevel ? this._eliteFillSprite : this._normalFillSprite);
			this._currentProgressFill.fillAmount = (isEliteLevel ? 1f : this.skillClass.LevelProgress);
			float baseProgress = this.skillClass.BaseProgress;
			this._baseProgressFill.fillAmount = (isEliteLevel ? 0f : baseProgress);
			object obj = this.skillClass.PointsEarned < this.skillClass.Current || this.skillClass.PointsEarned.Equals(this.skillClass.Current);
			bool flag2 = this.skillClass.PointsEarned > 0f;
			object obj2 = obj;
			if (obj2 == null)
			{
				Debug.LogError(string.Format("Skill {0} PointsEarned: {1} > Current: {2}.", this.skillClass.Id, this.skillClass.PointsEarned, this.skillClass.Current) + "PointsEarned must be equal or less than Current progress. Disabling current progress visualization");
			}
			bool flag3 = (obj2 & flag2) != null && !this.skillClass.IsEliteLevel && this.skillClass.ProgressValue > 0f;
			this._currentProgressValueGameObject.SetActive(flag3);
			if (flag3)
			{
				this._currentProgressValueTransform.anchorMin = new Vector2(isEliteLevel ? 0f : this.skillClass.LevelProgress, 1f);
				this._currentProgressValueTransform.anchorMax = new Vector2(isEliteLevel ? 0f : this.skillClass.LevelProgress, 1f);
				this._currentProgressValueText.text = string.Format("<color=#77af36>+{0}</color>", this.skillClass.ProgressValue);
			}
			this.gclass3822_0.UpdateItems(new Action<BuffIcon>(SkillPanel.Class3055.class3055_0.method_4));
		}

		// Token: 0x0600F2C4 RID: 62148 RVA: 0x0021B287 File Offset: 0x00219487
		[CompilerGenerated]
		public void method_2(bool hover, PointerEventData eventData)
		{
			if (hover)
			{
				this.skillTooltip_0.Show(this.skillClass);
				return;
			}
			this.skillTooltip_0.Close();
		}

		// Token: 0x0600F2C5 RID: 62149 RVA: 0x0021B2A9 File Offset: 0x002194A9
		[CompilerGenerated]
		public void method_3(SkillManager.SkillBuffAbstractClass buff, BuffIcon buffIcon)
		{
			buffIcon.Show(buff, this.skillClass);
		}

		// Token: 0x0600F2C6 RID: 62150 RVA: 0x0021B2B8 File Offset: 0x002194B8
		[CompilerGenerated]
		public void method_4()
		{
			this.ihealthController_0.StimulatorBuffEvent -= this.method_0;
		}

		// Token: 0x0400B982 RID: 47490
		[SerializeField]
		private TextMeshProUGUI _level;

		// Token: 0x0400B983 RID: 47491
		[SerializeField]
		private TextMeshProUGUI _name;

		// Token: 0x0400B984 RID: 47492
		[SerializeField]
		private BuffIcon _buffIconTemplate;

		// Token: 0x0400B985 RID: 47493
		[SerializeField]
		private Transform _buffsContainer;

		// Token: 0x0400B986 RID: 47494
		[SerializeField]
		private Image _currentProgressFill;

		// Token: 0x0400B987 RID: 47495
		[SerializeField]
		private Image _baseProgressFill;

		// Token: 0x0400B988 RID: 47496
		[SerializeField]
		private RectTransform _currentProgressValueTransform;

		// Token: 0x0400B989 RID: 47497
		[SerializeField]
		private TextMeshProUGUI _currentProgressValueText;

		// Token: 0x0400B98A RID: 47498
		[SerializeField]
		private GameObject _currentProgressValueGameObject;

		// Token: 0x0400B98B RID: 47499
		[SerializeField]
		private SkillIcon _skillIcon;

		// Token: 0x0400B98C RID: 47500
		[SerializeField]
		private Sprite _normalFillSprite;

		// Token: 0x0400B98D RID: 47501
		[SerializeField]
		private Sprite _eliteFillSprite;

		// Token: 0x0400B98E RID: 47502
		[SerializeField]
		private CanvasGroup _alphaBlockedSkill;

		// Token: 0x0400B98F RID: 47503
		[SerializeField]
		private GameObject _effectivenessUp;

		// Token: 0x0400B990 RID: 47504
		[SerializeField]
		private GameObject _effectivenessDown;

		// Token: 0x0400B991 RID: 47505
		private const string string_0 = "UI/Skills/CurrentLevel";

		// Token: 0x0400B992 RID: 47506
		private const string string_1 = "UI/Skills/Bonuses";

		// Token: 0x0400B993 RID: 47507
		private const string string_2 = "UI/Skills/EliteBonuses";

		// Token: 0x0400B994 RID: 47508
		private SkillTooltip skillTooltip_0;

		// Token: 0x0400B995 RID: 47509
		private GClass3822<SkillManager.SkillBuffAbstractClass, BuffIcon> gclass3822_0;

		// Token: 0x0400B996 RID: 47510
		private SkillClass skillClass;

		// Token: 0x0400B997 RID: 47511
		private IHealthController ihealthController_0;

		// Token: 0x020035C1 RID: 13761
		[CompilerGenerated]
		[Serializable]
		public class Class3055
		{
			// Token: 0x06014F84 RID: 85892 RVA: 0x0025BBB5 File Offset: 0x00259DB5
			public bool method_0(SkillManager.SkillBuffAbstractClass buff)
			{
				return !buff.HidenForPlayers;
			}

			// Token: 0x06014F85 RID: 85893 RVA: 0x0025BBC0 File Offset: 0x00259DC0
			public SkillManager.EBuffType method_1(SkillManager.SkillBuffAbstractClass buff)
			{
				return buff.BuffType;
			}

			// Token: 0x06014F86 RID: 85894 RVA: 0x0025BBC8 File Offset: 0x00259DC8
			public IEnumerable<IPlayerBuff> method_2(GInterface377 effect)
			{
				return effect.ActiveBuffs.Where(new Func<IPlayerBuff, bool>(SkillPanel.Class3055.class3055_0.method_3));
			}

			// Token: 0x06014F87 RID: 85895 RVA: 0x0025BBF4 File Offset: 0x00259DF4
			public bool method_3(IPlayerBuff x)
			{
				return x.Active;
			}

			// Token: 0x06014F88 RID: 85896 RVA: 0x0025BBFC File Offset: 0x00259DFC
			public void method_4(BuffIcon buffIcon)
			{
				buffIcon.UpdateBuff();
				buffIcon.UpdateVisibility();
			}

			// Token: 0x04011AF1 RID: 72433
			public static readonly SkillPanel.Class3055 class3055_0 = new SkillPanel.Class3055();

			// Token: 0x04011AF2 RID: 72434
			public static Func<SkillManager.SkillBuffAbstractClass, bool> func_0;

			// Token: 0x04011AF3 RID: 72435
			public static Func<SkillManager.SkillBuffAbstractClass, SkillManager.EBuffType> func_1;

			// Token: 0x04011AF4 RID: 72436
			public static Func<IPlayerBuff, bool> func_2;

			// Token: 0x04011AF5 RID: 72437
			public static Func<GInterface377, IEnumerable<IPlayerBuff>> func_3;

			// Token: 0x04011AF6 RID: 72438
			public static Action<BuffIcon> action_0;
		}
	}
}

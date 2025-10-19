using System;
using System.Linq;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001ED1 RID: 7889
	public class SkillTooltip : Tooltip
	{
		// Token: 0x0600F2D8 RID: 62168 RVA: 0x005DD730 File Offset: 0x005DB930
		public void Show(SkillClass skill)
		{
			SkillTooltip.Class3061 @class = new SkillTooltip.Class3061();
			@class.skill = skill;
			@class.skillTooltip_0 = this;
			base.Show(new Vector2(25f, -25f), 0f);
			this._name.text = @class.skill.Id.ToStringNoBox<ESkillId>().Localized(null);
			string str = "";
			if (GClass2340.InRaid && !@class.skill.IsEliteLevel)
			{
				if (@class.skill.Effectiveness > 1f)
				{
					str = string.Format("\n\n<color=#54C1FFFF>{0}: {1}%</color>", "SKILLS_SPEED_UP".Localized(null), (int)(@class.skill.Effectiveness * 100f));
				}
				else if (@class.skill.Effectiveness < 1f)
				{
					str = string.Format("\n\n<color=#C40000FF>{0}: {1}%</color>", "SKILLS_SPEED_DOWN".Localized(null), (int)(@class.skill.Effectiveness * 100f));
				}
			}
			this._description.text = (@class.skill.Id.ToString() + "Description").Localized(null) + "\n\n" + (@class.skill.Id.ToString() + "LevelingUpDescription").Localized(null) + str;
			this._classIcon.Set(@class.skill.Class);
			@class.buffPanels = this.UI.AddViewList<SkillManager.SkillBuffAbstractClass, BuffPanel>(@class.skill.Buffs.OrderBy(new Func<SkillManager.SkillBuffAbstractClass, SkillManager.EBuffType>(SkillTooltip.Class3060.class3060_0.method_0)), this._buffPanelTemplate, this._buffContainer, new Action<SkillManager.SkillBuffAbstractClass, BuffPanel>(@class.method_0));
			this.UI.BindEvent(@class.skill.SkillExperienceChanged, new Action(@class.method_1));
			this.Display();
		}

		// Token: 0x0400B9AC RID: 47532
		[SerializeField]
		private SkillClassIcon _classIcon;

		// Token: 0x0400B9AD RID: 47533
		[SerializeField]
		private TextMeshProUGUI _name;

		// Token: 0x0400B9AE RID: 47534
		[SerializeField]
		private SkillLevelPanel _levelPanel;

		// Token: 0x0400B9AF RID: 47535
		[SerializeField]
		private TextMeshProUGUI _description;

		// Token: 0x0400B9B0 RID: 47536
		[SerializeField]
		private Image _currentProgressFill;

		// Token: 0x0400B9B1 RID: 47537
		[SerializeField]
		private Image _baseProgressFill;

		// Token: 0x0400B9B2 RID: 47538
		[SerializeField]
		private TextMeshProUGUI _level;

		// Token: 0x0400B9B3 RID: 47539
		[SerializeField]
		private TextMeshProUGUI _progress;

		// Token: 0x0400B9B4 RID: 47540
		[SerializeField]
		private Transform _buffContainer;

		// Token: 0x0400B9B5 RID: 47541
		[SerializeField]
		private BuffPanel _buffPanelTemplate;

		// Token: 0x0400B9B6 RID: 47542
		[SerializeField]
		private Sprite _baseFillSprite;

		// Token: 0x0400B9B7 RID: 47543
		[SerializeField]
		private Sprite _normalFillSprite;

		// Token: 0x0400B9B8 RID: 47544
		[SerializeField]
		private Sprite _eliteFillSprite;

		// Token: 0x0400B9B9 RID: 47545
		[SerializeField]
		private GameObject _effectivenessUp;

		// Token: 0x0400B9BA RID: 47546
		[SerializeField]
		private GameObject _effectivenessDown;

		// Token: 0x0400B9BB RID: 47547
		[SerializeField]
		private RectTransform _currentProgressValueTransform;

		// Token: 0x0400B9BC RID: 47548
		[SerializeField]
		private TextMeshProUGUI _currentProgressValueText;

		// Token: 0x0400B9BD RID: 47549
		[SerializeField]
		private GameObject _currentProgressValueGameObject;

		// Token: 0x020035C7 RID: 13767
		[CompilerGenerated]
		[Serializable]
		public class Class3060
		{
			// Token: 0x06014F98 RID: 85912 RVA: 0x0025BD4B File Offset: 0x00259F4B
			public SkillManager.EBuffType method_0(SkillManager.SkillBuffAbstractClass buff)
			{
				return buff.BuffType;
			}

			// Token: 0x06014F99 RID: 85913 RVA: 0x0025BD53 File Offset: 0x00259F53
			public void method_1(BuffPanel buffPanel)
			{
				buffPanel.UpdateBuff();
				buffPanel.UpdateVisibility();
			}

			// Token: 0x04011B05 RID: 72453
			public static readonly SkillTooltip.Class3060 class3060_0 = new SkillTooltip.Class3060();

			// Token: 0x04011B06 RID: 72454
			public static Func<SkillManager.SkillBuffAbstractClass, SkillManager.EBuffType> func_0;

			// Token: 0x04011B07 RID: 72455
			public static Action<BuffPanel> action_0;
		}

		// Token: 0x020035C8 RID: 13768
		[CompilerGenerated]
		public class Class3061
		{
			// Token: 0x06014F9B RID: 85915 RVA: 0x0025BD69 File Offset: 0x00259F69
			public void method_0(SkillManager.SkillBuffAbstractClass buff, BuffPanel buffPanel)
			{
				buffPanel.Show(this.skill, buff);
			}

			// Token: 0x06014F9C RID: 85916 RVA: 0x00704140 File Offset: 0x00702340
			public void method_1()
			{
				bool isEliteLevel = this.skill.IsEliteLevel;
				this.skillTooltip_0._levelPanel.SetLevel(this.skill);
				this.skillTooltip_0._currentProgressFill.sprite = (isEliteLevel ? this.skillTooltip_0._eliteFillSprite : this.skillTooltip_0._normalFillSprite);
				this.skillTooltip_0._currentProgressFill.fillAmount = (isEliteLevel ? 1f : this.skill.LevelProgress);
				this.skillTooltip_0._baseProgressFill.sprite = this.skillTooltip_0._baseFillSprite;
				float baseProgress = this.skill.BaseProgress;
				bool flag = this.skill.PointsEarned > 0f;
				this.skillTooltip_0._baseProgressFill.fillAmount = (isEliteLevel ? 0f : baseProgress);
				this.skillTooltip_0._effectivenessDown.SetActive(this.skill.Effectiveness < 1f && GClass2340.InRaid && !isEliteLevel);
				this.skillTooltip_0._effectivenessUp.SetActive(this.skill.Effectiveness > 1f && GClass2340.InRaid && !isEliteLevel);
				bool flag2;
				if (!(flag2 = (this.skill.PointsEarned < this.skill.Current || this.skill.PointsEarned.Equals(this.skill.Current))))
				{
					Debug.LogError(string.Format("Skill {0} PointsEarned: {1} > Current: {2}.", this.skill.Id, this.skill.PointsEarned, this.skill.Current) + "PointsEarned must be equal or less than Current progress. Disabling current progress visualization");
				}
				bool flag3 = flag && flag2 && !this.skill.IsEliteLevel && this.skill.ProgressValue > 0f;
				this.skillTooltip_0._currentProgressValueGameObject.SetActive(flag3);
				if (flag3)
				{
					this.skillTooltip_0._currentProgressValueTransform.anchorMin = new Vector2(isEliteLevel ? 0f : this.skill.LevelProgress, 1f);
					this.skillTooltip_0._currentProgressValueTransform.anchorMax = new Vector2(isEliteLevel ? 0f : this.skill.LevelProgress, 1f);
					this.skillTooltip_0._currentProgressValueText.text = string.Format("<color=#77af36>+{0}</color>", this.skill.ProgressValue);
				}
				this.skillTooltip_0._level.text = (isEliteLevel ? "<color=#c78b2c>ELITE Level</color>".Localized(null) : ("Level ".Localized(null) + this.skill.SummaryLevel.ToString()));
				this.skillTooltip_0._progress.text = (isEliteLevel ? ("<color=#c5c3b2>" + "maxed".Localized(null) + "</color>") : string.Format("<color=#c5c3b2><b>{0}</b></color>/{1}", (float)Math.Round((double)(this.skill.LevelProgress * (float)this.skill.LevelExp), 2), this.skill.LevelExp));
				this.buffPanels.UpdateItems(new Action<BuffPanel>(SkillTooltip.Class3060.class3060_0.method_1));
			}

			// Token: 0x04011B08 RID: 72456
			public SkillClass skill;

			// Token: 0x04011B09 RID: 72457
			public SkillTooltip skillTooltip_0;

			// Token: 0x04011B0A RID: 72458
			public GClass3822<SkillManager.SkillBuffAbstractClass, BuffPanel> buffPanels;
		}
	}
}

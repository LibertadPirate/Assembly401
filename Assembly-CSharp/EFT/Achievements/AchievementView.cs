using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using AchievementsSystem;
using EFT.Quests;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.Achievements
{
	// Token: 0x020021A7 RID: 8615
	public class AchievementView : UIElement, GInterface519, GInterface489, IDisposable
	{
		// Token: 0x17002C7E RID: 11390
		// (get) Token: 0x06010BB8 RID: 68536 RVA: 0x0022DFC8 File Offset: 0x0022C1C8
		// (set) Token: 0x06010BB9 RID: 68537 RVA: 0x0022DFD0 File Offset: 0x0022C1D0
		public AchievementTaskClass Achievement { get; set; }

		// Token: 0x06010BBA RID: 68538 RVA: 0x0022DFD9 File Offset: 0x0022C1D9
		public void Awake()
		{
		}

		// Token: 0x06010BBB RID: 68539 RVA: 0x0063A388 File Offset: 0x00638588
		public void Show(AchievementTaskClass model, AbstractAchievementControllerClass achievementsController, NotesTaskDescriptionShort description, IBackEndSession session)
		{
			base.ShowGameObject();
			this.iBackEndSession = session;
			this.abstractAchievementControllerClass = achievementsController;
			this.Achievement = model;
			this.method_0();
			this.method_2();
			this.method_1();
			this.notesTaskDescriptionShort_0 = description;
			this._globalProgressText.alpha = ((session.SessionMode == ESessionMode.Pve) ? 0f : 1f);
			this._progressBar.gameObject.SetActive(this.Achievement.Template.ShowProgressBar);
			this._progressBar.Init(new Action<PointerEventData>(this.ShowConditionsTooltip), new Action<PointerEventData>(this.HideConditionsTooltip));
		}

		// Token: 0x06010BBC RID: 68540 RVA: 0x0063A430 File Offset: 0x00638630
		public void method_0()
		{
			this._achievementIconView.Show(this.Achievement.StatusData.UnlockDate != 0, this.Achievement.Template, this.iBackEndSession, new Action<PointerEventData>(this.ShowRewardsTooltip), new Action<PointerEventData>(this.HideRewardsTooltip));
			switch (this.Achievement.Template.Rarity)
			{
			case EAchievementRarity.Common:
				this._templateBackground.sprite = this._commonBackground;
				return;
			case EAchievementRarity.Rare:
				this._templateBackground.sprite = this._rareBackground;
				return;
			case EAchievementRarity.Legendary:
				this._templateBackground.sprite = this._legendaryBackground;
				return;
			default:
				return;
			}
		}

		// Token: 0x06010BBD RID: 68541 RVA: 0x0063A4E0 File Offset: 0x006386E0
		public void method_1()
		{
			if (this.Achievement.Conditions.IsNullOrEmpty<KeyValuePair<EQuestStatus, GClass1631>>())
			{
				return;
			}
			double num = 0.0;
			double num2 = 0.0;
			if (this.Achievement.Conditions.Count > 0)
			{
				GClass1631 value = this.Achievement.Conditions.First<KeyValuePair<EQuestStatus, GClass1631>>().Value;
				if (value.Count == 1)
				{
					Condition condition = value[0];
					ConditionProgressChecker conditionProgressChecker = this.Achievement.ProgressCheckers[condition];
					if (this.Achievement.IsConditionDone(condition))
					{
						num = (double)condition.value;
					}
					else if (conditionProgressChecker.HasGetter())
					{
						num = conditionProgressChecker.CurrentValue;
					}
					num2 = (double)condition.value;
					num = Math.Min(num, num2);
				}
				else
				{
					foreach (Condition condition2 in value)
					{
						if (this.Achievement.IsConditionDone(condition2))
						{
							num += 1.0;
						}
					}
					num2 = (double)value.Count;
				}
			}
			this._progressText.text = string.Format("{0}/{1}", num, num2);
			this._progressBarImage.fillAmount = (float)(num / num2);
			float globalProgressPercent = this.Achievement.StatusData.GlobalProgressPercent;
			this._globalProgressText.text = (globalProgressPercent.ApproxEquals(0f) ? "0%" : ((globalProgressPercent < 0.1f) ? "0.1%<" : string.Format("{0}%", (float)Math.Round((double)globalProgressPercent, 1))));
		}

		// Token: 0x06010BBE RID: 68542 RVA: 0x0063A690 File Offset: 0x00638890
		public void method_2()
		{
			this._titleText.text = this.Achievement.Template.Title;
			this._descriptionText.text = this.Achievement.Template.Description;
			CultureInfo cultureInfo = new CultureInfo(CultureInfo.CurrentUICulture.Name);
			string format = cultureInfo.DateTimeFormat.ShortDatePattern + " " + cultureInfo.DateTimeFormat.ShortTimePattern;
			this._unlockDateText.text = ((this.Achievement.StatusData.UnlockDate == 0) ? "Achievements/Tab/NotReceivedYet".Localized(null) : (EFTDateTimeClass.LocalDateTimeFromUnixTime((double)this.Achievement.StatusData.UnlockDate).ToString(format) ?? ""));
			Graphic unlockDateText = this._unlockDateText;
			Color color;
			if (this.Achievement.StatusData.UnlockDate != 0)
			{
				if (this.Achievement.Template.Rarity == EAchievementRarity.Legendary)
				{
					color = this._legendaryUnlockDateTextColor;
					goto IL_F9;
				}
			}
			color = this._unlockDateText.color;
			IL_F9:
			unlockDateText.color = color;
		}

		// Token: 0x06010BBF RID: 68543 RVA: 0x0063A79C File Offset: 0x0063899C
		public void ShowRewardsTooltip(PointerEventData eventData)
		{
			IReadOnlyList<QuestRewardDataClass> readOnlyList;
			if (!this.Achievement.Rewards.IsNullOrEmpty<KeyValuePair<EQuestStatus, IReadOnlyList<QuestRewardDataClass>>>() && this.Achievement.Rewards.TryGetValue(EQuestStatus.Success, out readOnlyList) && !readOnlyList.IsNullOrEmpty<QuestRewardDataClass>())
			{
				ItemUiContext.Instance.TaskRewardsTooltip.Show(this.Achievement.Template.Title, readOnlyList);
			}
		}

		// Token: 0x06010BC0 RID: 68544 RVA: 0x0022DFDB File Offset: 0x0022C1DB
		public void HideRewardsTooltip(PointerEventData eventData)
		{
			ItemUiContext.Instance.TaskRewardsTooltip.Close();
		}

		// Token: 0x06010BC1 RID: 68545 RVA: 0x0063A7F8 File Offset: 0x006389F8
		public void ShowConditionsTooltip(PointerEventData eventData)
		{
			if (this.Achievement.Template.ShowConditions)
			{
				ItemUiContext.Instance.TaskConditionsTooltip.Show(this.Achievement.Template.Title, this.Achievement.ProgressCheckers, this.Achievement.Template.Conditions[EQuestStatus.AvailableForFinish], this.Achievement.IsDone());
			}
		}

		// Token: 0x06010BC2 RID: 68546 RVA: 0x0022DFEC File Offset: 0x0022C1EC
		public void HideConditionsTooltip(PointerEventData eventData)
		{
			ItemUiContext.Instance.TaskConditionsTooltip.Close();
		}

		// Token: 0x0400CD26 RID: 52518
		[SerializeField]
		private Image _templateBackground;

		// Token: 0x0400CD27 RID: 52519
		[SerializeField]
		private TMP_Text _titleText;

		// Token: 0x0400CD28 RID: 52520
		[SerializeField]
		private TMP_Text _descriptionText;

		// Token: 0x0400CD29 RID: 52521
		[SerializeField]
		private HoverTrigger _progressBar;

		// Token: 0x0400CD2A RID: 52522
		[SerializeField]
		private Image _progressBarImage;

		// Token: 0x0400CD2B RID: 52523
		[SerializeField]
		private TMP_Text _progressText;

		// Token: 0x0400CD2C RID: 52524
		[SerializeField]
		private TMP_Text _globalProgressText;

		// Token: 0x0400CD2D RID: 52525
		[SerializeField]
		private TMP_Text _unlockDateText;

		// Token: 0x0400CD2E RID: 52526
		[SerializeField]
		private Color _legendaryUnlockDateTextColor;

		// Token: 0x0400CD2F RID: 52527
		[SerializeField]
		private AchievementIconView _achievementIconView;

		// Token: 0x0400CD30 RID: 52528
		[SerializeField]
		private List<TextMeshProUGUI> _labels;

		// Token: 0x0400CD31 RID: 52529
		[SerializeField]
		private Sprite _commonBackground;

		// Token: 0x0400CD32 RID: 52530
		[SerializeField]
		private Sprite _rareBackground;

		// Token: 0x0400CD33 RID: 52531
		[SerializeField]
		private Sprite _legendaryBackground;

		// Token: 0x0400CD34 RID: 52532
		private NotesTaskDescriptionShort notesTaskDescriptionShort_0;

		// Token: 0x0400CD35 RID: 52533
		private AbstractAchievementControllerClass abstractAchievementControllerClass;

		// Token: 0x0400CD36 RID: 52534
		private IBackEndSession iBackEndSession;

		// Token: 0x0400CD37 RID: 52535
		[CompilerGenerated]
		private AchievementTaskClass achievementTaskClass;
	}
}

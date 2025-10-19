using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Quests;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001EF1 RID: 7921
	public class QuestListItem : UIElement
	{
		// Token: 0x0600F397 RID: 62359 RVA: 0x0021BD1F File Offset: 0x00219F1F
		public void Awake()
		{
			this._questButton.onClick.AddListener(delegate()
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.ButtonBottomBarClick);
				Action<QuestListItem> onSelect = this._onSelect;
				if (onSelect == null)
				{
					return;
				}
				onSelect(this);
			});
		}

		// Token: 0x0600F398 RID: 62360 RVA: 0x0021BD3D File Offset: 0x00219F3D
		public void Init(QuestClass quest, Action<QuestListItem> onSelect)
		{
			this.Quest = quest;
			this._onSelect = onSelect;
			base.ShowGameObject();
			this.UpdateView();
			this.Quest.OnStatusChanged += this.OnQuestStatusChanged;
		}

		// Token: 0x0600F399 RID: 62361 RVA: 0x005E07EC File Offset: 0x005DE9EC
		public void UpdateView()
		{
			this._title.text = this.Quest.Template.Name;
			this._typeIcon.sprite = EFTHardSettings.Instance.StaticIcons.QuestIconTypeSprites[this.Quest.IconType];
			this._starIcon.gameObject.SetActive(this.Quest.Template.KeyQuest);
			GameObject gameObject = this._status.gameObject;
			bool active;
			if (this.Quest.QuestStatus != EQuestStatus.Locked && this.Quest.QuestStatus != EQuestStatus.AvailableForStart)
			{
				if (this.Quest.QuestStatus != EQuestStatus.FailRestartable)
				{
					active = true;
					goto IL_AC;
				}
			}
			active = !this.Quest.IsViewed;
			IL_AC:
			gameObject.SetActive(active);
			if (this._status.gameObject.activeSelf)
			{
				if (this.Quest.IsViewed)
				{
					this._status.text = ("QuestStatus" + this.Quest.QuestStatus.ToString()).Localized(null);
					this._status.color = this._textColors["Status" + this.Quest.QuestStatus.ToString()];
				}
				else
				{
					this._status.text = "QuestIsNew".Localized(null);
					this._status.color = this._textColors["IsNew"];
				}
				if (this._isSelected)
				{
					this._status.color = this._textColors["Selected"];
				}
			}
			this._lockedIcon.gameObject.SetActive(this.Quest.QuestStatus == EQuestStatus.Locked && !this._isSelected);
			this._scavBackground.gameObject.SetActive(this.Quest.Template.PlayerGroup.IsScav());
			this._background.color = (this._isSelected ? this._backColors["Selected"] : this._backColors[this.Quest.QuestStatus.ToStringNoBox<EQuestStatus>()]);
			this._scavBackground.color = (this._isSelected ? this._scavBackColors["Selected"] : this._scavBackColors[this.Quest.QuestStatus.ToStringNoBox<EQuestStatus>()]);
			this._title.color = (this._isSelected ? this._textColors["Selected"] : this._textColors["Title"]);
			this._selectedIcon.gameObject.SetActive(this._isSelected);
			this._timer.color = (this._isSelected ? this._textColors["Selected"] : this._textColors["Timer"]);
			this._timerIcon.color = (this._isSelected ? this._textColors["Selected"] : Color.white);
			this._lockedIcon.color = (this._isSelected ? this._textColors["Selected"] : Color.white);
			this._timer.gameObject.SetActive(true);
			this._timerIcon.gameObject.SetActive(true);
			this.UpdateDailyView(this.Quest as GClass3996, this._isSelected);
			this.PrepareTimer();
		}

		// Token: 0x0600F39A RID: 62362 RVA: 0x0021BD70 File Offset: 0x00219F70
		public void PrepareTimer()
		{
			this.StopTimer();
			this._timerCancellation = new CancellationTokenSource();
			this.UpdateTimer(this._timerCancellation.Token).HandleExceptions();
		}

		// Token: 0x0600F39B RID: 62363 RVA: 0x005E0B70 File Offset: 0x005DED70
		public void UpdateDailyView(GClass3996 daily, bool isSelected)
		{
			if (daily == null)
			{
				return;
			}
			if (!isSelected)
			{
				switch (daily.QuestStatus)
				{
				case EQuestStatus.AvailableForStart:
					this._timer.color = this._textColors["IsNew"];
					break;
				case EQuestStatus.Started:
				case EQuestStatus.AvailableForFinish:
					this._timer.color = this._textColors["StatusStarted"];
					break;
				case EQuestStatus.Success:
					this._timer.color = this._textColors["StatusAvailableForFinish"];
					break;
				}
			}
			this._timerIcon.gameObject.SetActive(false);
			this._dailyBackground.SetActive(true);
		}

		// Token: 0x0600F39C RID: 62364 RVA: 0x0021BD99 File Offset: 0x00219F99
		public void SetSelected(bool selected)
		{
			this._isSelected = selected;
			this.UpdateView();
		}

		// Token: 0x0600F39D RID: 62365 RVA: 0x0021BDA8 File Offset: 0x00219FA8
		public void OnQuestStatusChanged(QuestClass quest, bool notify)
		{
			this.UpdateView();
		}

		// Token: 0x0600F39E RID: 62366 RVA: 0x005E0C18 File Offset: 0x005DEE18
		public Task UpdateTimer(CancellationToken token)
		{
			QuestListItem.<UpdateTimer>d__27 <UpdateTimer>d__;
			<UpdateTimer>d__.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			<UpdateTimer>d__.questListItem_0 = this;
			<UpdateTimer>d__.token = token;
			<UpdateTimer>d__.int_0 = -1;
			<UpdateTimer>d__.asyncTaskMethodBuilder_0.Start<QuestListItem.<UpdateTimer>d__27>(ref <UpdateTimer>d__);
			return <UpdateTimer>d__.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F39F RID: 62367 RVA: 0x005E0C64 File Offset: 0x005DEE64
		public bool HandleDailyTimer(GClass3996 dailyQuest)
		{
			if (dailyQuest == null)
			{
				return false;
			}
			if (!dailyQuest.NeedCountdown)
			{
				return false;
			}
			if (dailyQuest.ExpirationDate - EFTDateTimeClass.UtcNowUnixInt < 0)
			{
				return false;
			}
			TimeSpan timeSpan = TimeSpan.FromSeconds((double)(dailyQuest.ExpirationDate - EFTDateTimeClass.UtcNowUnixInt));
			if (this._timer != null)
			{
				this._timer.SetMonospaceText(timeSpan.DailyQuestFormat(), true);
			}
			return true;
		}

		// Token: 0x0600F3A0 RID: 62368 RVA: 0x005E0CC8 File Offset: 0x005DEEC8
		public bool HandleDefaultTimer(int timeToFail)
		{
			if (timeToFail > 0)
			{
				if (this.Quest.QuestStatus == EQuestStatus.Started)
				{
					TimeSpan timeSpan = TimeSpan.FromSeconds((double)timeToFail);
					this._timer.SetMonospaceText(timeSpan.DailyQuestFormat(), true);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600F3A1 RID: 62369 RVA: 0x0021BDB0 File Offset: 0x00219FB0
		public void StopTimer()
		{
			if (this._timerCancellation == null)
			{
				return;
			}
			CancellationTokenSource timerCancellation = this._timerCancellation;
			if (timerCancellation != null)
			{
				timerCancellation.Cancel();
			}
			CancellationTokenSource timerCancellation2 = this._timerCancellation;
			if (timerCancellation2 != null)
			{
				timerCancellation2.Dispose();
			}
			this._timerCancellation = null;
		}

		// Token: 0x0600F3A2 RID: 62370 RVA: 0x0021BDE4 File Offset: 0x00219FE4
		public override void Close()
		{
			this.Quest.OnStatusChanged -= this.OnQuestStatusChanged;
			this.StopTimer();
			base.Close();
		}

		// Token: 0x0400BA7D RID: 47741
		[SerializeField]
		private Button _questButton;

		// Token: 0x0400BA7E RID: 47742
		[SerializeField]
		private Image _typeIcon;

		// Token: 0x0400BA7F RID: 47743
		[SerializeField]
		private CustomTextMeshProUGUI _title;

		// Token: 0x0400BA80 RID: 47744
		[SerializeField]
		private Image _starIcon;

		// Token: 0x0400BA81 RID: 47745
		[SerializeField]
		private CustomTextMeshProUGUI _status;

		// Token: 0x0400BA82 RID: 47746
		[SerializeField]
		private Image _lockedIcon;

		// Token: 0x0400BA83 RID: 47747
		[SerializeField]
		private CustomTextMeshProUGUI _timer;

		// Token: 0x0400BA84 RID: 47748
		[SerializeField]
		private Image _timerIcon;

		// Token: 0x0400BA85 RID: 47749
		[SerializeField]
		private Image _selectedIcon;

		// Token: 0x0400BA86 RID: 47750
		[SerializeField]
		private Image _background;

		// Token: 0x0400BA87 RID: 47751
		[SerializeField]
		private GameObject _dailyBackground;

		// Token: 0x0400BA88 RID: 47752
		[SerializeField]
		private Image _scavBackground;

		// Token: 0x0400BA89 RID: 47753
		[SerializeField]
		private ColorMap _backColors;

		// Token: 0x0400BA8A RID: 47754
		[SerializeField]
		private ColorMap _scavBackColors;

		// Token: 0x0400BA8B RID: 47755
		[SerializeField]
		private ColorMap _textColors;

		// Token: 0x0400BA8C RID: 47756
		public QuestClass Quest;

		// Token: 0x0400BA8D RID: 47757
		private Action<QuestListItem> _onSelect;

		// Token: 0x0400BA8E RID: 47758
		private bool _isSelected;

		// Token: 0x0400BA8F RID: 47759
		private IEnumerator _timerWorker;

		// Token: 0x0400BA90 RID: 47760
		private CancellationTokenSource _timerCancellation;
	}
}

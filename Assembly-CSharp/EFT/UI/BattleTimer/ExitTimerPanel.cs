using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Comfort.Common;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.BattleTimer
{
	// Token: 0x02001FD7 RID: 8151
	public class ExitTimerPanel : TimerPanel
	{
		// Token: 0x170029EB RID: 10731
		// (get) Token: 0x0600FB65 RID: 64357 RVA: 0x00221D51 File Offset: 0x0021FF51
		public bool CanBeShown
		{
			get
			{
				return !this.bool_2 || this._point.Status != EExfiltrationStatus.Hidden;
			}
		}

		// Token: 0x170029EC RID: 10732
		// (get) Token: 0x0600FB66 RID: 64358 RVA: 0x00221D6E File Offset: 0x0021FF6E
		public bool IsVisible
		{
			get
			{
				return base.gameObject.activeSelf;
			}
		}

		// Token: 0x0600FB67 RID: 64359 RVA: 0x005FC19C File Offset: 0x005FA39C
		public virtual void Show(DateTime dateTime, EPlayerSide side, int index, StringBuilder stringBuilder, bool subscribe, string profileId, ExfiltrationPoint point = null, bool isActiveBufferZoneTimer = false)
		{
			this._itemsObject.SetActive(false);
			this.dateTime_1 = dateTime;
			this._point = point;
			this.eplayerSide_0 = side;
			this.int_1 = index;
			this.string_2 = profileId;
			this.bool_0 = BufferZoneControllerClass.Instance.IsBufferZoneExists;
			this.bool_1 = (this._point == null);
			this.bool_2 = (this._point is SecretExfiltrationPoint);
			base.Show(dateTime, stringBuilder);
			if (subscribe)
			{
				this.method_0();
				this.UI.AddDisposable(LocaleManagerClass.LocaleManagerClass.AddLocaleUpdateListener(new Action(this.method_0)));
			}
			this.color_0 = this._defaultTimerBackgroundColor;
			this.SetVisitedStatus(ExitTimerPanel.EVisitedStatus.NotVisited);
			if (this._discountStats != null)
			{
				this._discountStats.SetActive(false);
			}
		}

		// Token: 0x0600FB68 RID: 64360 RVA: 0x005FC274 File Offset: 0x005FA474
		public void method_0()
		{
			if (this == null)
			{
				return;
			}
			this._pointName.text = ((!this.bool_0 || !this.bool_1) ? this._point.Settings.Name.Localized(null) : "Buffer_zone_timer".Localized(null));
			this._pointName.color = ((!this.bool_0 || !this.bool_1) ? this._defaultTimerColor : this._bufferZoneTextColor);
			if (this.bool_0 && this.bool_1)
			{
				this.method_2();
			}
			else
			{
				bool flag = this._point is SecretExfiltrationPoint;
				this._pointStatusLabel.text = ((this.eplayerSide_0 == EPlayerSide.Savage) ? "EXIT".Localized(null) : "EXFIL".Localized(null)) + (flag ? "??" : ((this.int_1 >= 10) ? this.int_1.ToString() : ("0" + this.int_1.ToString())));
			}
			this.UpdateVisitedStatus();
		}

		// Token: 0x0600FB69 RID: 64361 RVA: 0x00221D7B File Offset: 0x0021FF7B
		public void SetVisitedStatus(ExitTimerPanel.EVisitedStatus visited)
		{
			this.evisitedStatus_0 = (this.bool_1 ? ExitTimerPanel.EVisitedStatus.BufferZone : visited);
			this.UpdateVisitedStatus();
			this.SetTimerTextActive();
		}

		// Token: 0x0600FB6A RID: 64362 RVA: 0x00221D9B File Offset: 0x0021FF9B
		public void RedrawCurrentVisitedStatus()
		{
			if (this._point == null)
			{
				return;
			}
			this.SetVisitedStatus((this._point.Status != EExfiltrationStatus.NotPresent) ? ExitTimerPanel.EVisitedStatus.Visited : ExitTimerPanel.EVisitedStatus.Locked);
		}

		// Token: 0x0600FB6B RID: 64363 RVA: 0x00221DC4 File Offset: 0x0021FFC4
		public void ForceLockedStatus()
		{
			if (this._point == null)
			{
				return;
			}
			this.evisitedStatus_0 = ExitTimerPanel.EVisitedStatus.Locked;
			this.UpdateVisitedStatus();
		}

		// Token: 0x0600FB6C RID: 64364 RVA: 0x005FC388 File Offset: 0x005FA588
		public void UpdateVisitedStatus()
		{
			this._pointStatusLabel.color = ((this.evisitedStatus_0 == ExitTimerPanel.EVisitedStatus.NotVisited) ? this._notVisitedTextColor : ((this.evisitedStatus_0 == ExitTimerPanel.EVisitedStatus.Visited) ? this._visitedTextColor : this._lockedTextColor));
			if (ExfiltrationControllerClass.Instance.IsMyPlayerBanned())
			{
				this._pointStatusLabel.color = this._lockedTextColor;
			}
			if (this.bool_2)
			{
				this._pointStatusLabel.color = this._secretExitTextColor;
				this._pointName.color = this._secretExitTextColor;
			}
			if (this.evisitedStatus_0 != ExitTimerPanel.EVisitedStatus.Visited)
			{
				return;
			}
			if (!this._point.HasRequirements)
			{
				return;
			}
			this._itemsObject.SetActive(this._point.UnmetRequirements(this.string_2).Any(new Func<ExfiltrationRequirement, bool>(ExitTimerPanel.Class3272.class3272_0.method_0)));
			float num = this.method_1(this.string_2);
			this._totalDiscount.SetText("{0:1}%", num);
			this._fencerRep.SetText("{0:2}", this._point.FenceRep);
			if (this._discountStats != null)
			{
				this._discountStats.SetActive(this._itemsObject.activeSelf);
			}
			if (num.ApproxEquals(0f) || this.bool_2)
			{
				this._discountStats.SetActive(false);
			}
			string[] tips = this._point.GetTips(this.string_2);
			this._itemsToBringLabel.text = string.Join("\n", tips);
		}

		// Token: 0x0600FB6D RID: 64365 RVA: 0x005FC50C File Offset: 0x005FA70C
		public float method_1(string profileId)
		{
			ExitTimerPanel.Class3273 @class = new ExitTimerPanel.Class3273();
			@class.profileId = profileId;
			IPlayer player = Singleton<GameWorld>.Instance.RegisteredPlayers.FirstOrDefault(new Func<IPlayer, bool>(@class.method_0));
			if (player == null)
			{
				return 0f;
			}
			MarkOfUnknownItemClass markOfUnknown;
			player.HasMarkOfUnknown(out markOfUnknown);
			return Mathf.Clamp01(1f - (float)player.Profile.GetExfiltrationPrice(100000, markOfUnknown) / 100000f) * 100f;
		}

		// Token: 0x0600FB6E RID: 64366 RVA: 0x005FC580 File Offset: 0x005FA780
		public void SetTimerColor(EMainTimerState status)
		{
			this._timerImage.color = ((status == EMainTimerState.StayInEpOutside) ? this._warningTimerBackgroundColor : this._defaultTimerBackgroundColor);
			if (this.bool_1 && this.bool_0)
			{
				bool flag = BufferZoneControllerClass.Instance.GetPlayerBufferZoneUsageTimeLeft(this.string_2) <= 10;
				this._timerImage.color = (flag ? this._warningTimerBackgroundColor : this._bufferZoneBackgroundColor);
				base.TimerText.color = (flag ? this._warningTimerColor : this._bufferZoneTextColor);
			}
		}

		// Token: 0x0600FB6F RID: 64367 RVA: 0x005FC60C File Offset: 0x005FA80C
		public void method_2()
		{
			this._pointStatusLabel.gameObject.SetActive(false);
			this._bufferZoneTimerIcon.gameObject.SetActive(true);
			this._backgroundImage.color = ((BufferZoneControllerClass.Instance.GetPlayerBufferZoneUsageTimeLeft(this.string_2) <= 10) ? this._warningTimerBackgroundColor : this._bufferZoneBackgroundColor);
		}

		// Token: 0x0600FB70 RID: 64368 RVA: 0x005FC668 File Offset: 0x005FA868
		public virtual void SetTimerTextActive()
		{
			if (this._point == null)
			{
				base.TimerText.gameObject.SetActive(this.bool_0);
				return;
			}
			bool flag = this._point.Settings.Chance < 100f && this.evisitedStatus_0 != ExitTimerPanel.EVisitedStatus.Visited;
			bool flag2 = this._point.Settings.MaxTime > 0f;
			bool flag3 = this.dateTime_1.CompareTo(EFTDateTimeClass.UtcNow) > 0;
			bool active = flag || flag2 || flag3 || this.method_3();
			base.TimerText.gameObject.SetActive(active);
		}

		// Token: 0x0600FB71 RID: 64369 RVA: 0x005FC710 File Offset: 0x005FA910
		public bool method_3()
		{
			if (!(this._point == null) && this._point.HasRequirements)
			{
				ExfiltrationRequirement[] requirements = this._point.Requirements;
				for (int i = 0; i < requirements.Length; i++)
				{
					if (requirements[i].Requirement == ERequirementState.Timer)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x0600FB72 RID: 64370 RVA: 0x005FC768 File Offset: 0x005FA968
		public TimeSpan GetTimerRequirementTime()
		{
			float num = Singleton<AbstractGame>.Instance.GameTimer.PastTimeSeconds() - (float)this._point.Settings.StartTime;
			int seconds = 0;
			if (num < 0f)
			{
				seconds = Mathf.Abs(Mathf.RoundToInt(num));
			}
			return new TimeSpan(0, 0, seconds);
		}

		// Token: 0x0600FB73 RID: 64371 RVA: 0x005FC7B8 File Offset: 0x005FA9B8
		public TimeSpan method_4()
		{
			float num = Singleton<AbstractGame>.Instance.GameTimer.EscapeTimeSeconds();
			this.int_2 = BufferZoneControllerClass.Instance.GetPlayerBufferZoneUsageTimeLeft(this.string_2);
			bool flag;
			if (!(flag = (num <= 600f)))
			{
				return new TimeSpan(0, 0, this.int_2);
			}
			if (flag && (float)this.int_2 > num)
			{
				return new TimeSpan(0, 0, (int)num);
			}
			return new TimeSpan(0, 0, this.int_2);
		}

		// Token: 0x0600FB74 RID: 64372 RVA: 0x005FC82C File Offset: 0x005FAA2C
		public override void UpdateTimer()
		{
			base.UpdateTimer();
			if (this.bool_0)
			{
				if (BufferZoneControllerClass.Instance.GetPlayerBufferZoneUsageTimeLeft(this.string_2) <= 10)
				{
					this._timerImage.color = this._warningTimerBackgroundColor;
					base.TimerText.color = this._warningTimerColor;
					this._backgroundImage.color = this._warningTimerColor;
				}
				return;
			}
			bool flag = this.TimeSpan.TotalSeconds <= 10.0;
			if (this.evisitedStatus_0 == ExitTimerPanel.EVisitedStatus.Visited)
			{
				base.TimerText.color = (flag ? this._warningTimerColor : this._defaultTimerColor);
			}
			if (this.evisitedStatus_0 == ExitTimerPanel.EVisitedStatus.BufferZone)
			{
				this._backgroundImage.color = (flag ? this._warningTimerColor : this._bufferZoneBackgroundColor);
				base.TimerText.color = (flag ? this._warningTimerColor : this._defaultTimerColor);
			}
		}

		// Token: 0x0600FB75 RID: 64373 RVA: 0x005FC914 File Offset: 0x005FAB14
		public override void SetTimerText(TimeSpan timeSpan)
		{
			if (this.method_3() && this.evisitedStatus_0 == ExitTimerPanel.EVisitedStatus.Visited)
			{
				base.SetTimerText(this.GetTimerRequirementTime());
				return;
			}
			if (this.evisitedStatus_0 == ExitTimerPanel.EVisitedStatus.BufferZone)
			{
				base.SetTimerText(this.method_4());
				return;
			}
			if (this.evisitedStatus_0 == ExitTimerPanel.EVisitedStatus.Visited)
			{
				base.SetTimerText(timeSpan);
				return;
			}
			base.TimerText.text = "??:??:??";
		}

		// Token: 0x0600FB76 RID: 64374 RVA: 0x00221DE2 File Offset: 0x0021FFE2
		public IEnumerator Co_ChangeColor(Color to)
		{
			ExitTimerPanel.Class3274 @class = new ExitTimerPanel.Class3274(0);
			@class.exitTimerPanel_0 = this;
			@class.to = to;
			return @class;
		}

		// Token: 0x0400C153 RID: 49491
		private const string string_1 = "Buffer_zone_timer";

		// Token: 0x0400C154 RID: 49492
		private const int int_0 = 10;

		// Token: 0x0400C155 RID: 49493
		[SerializeField]
		protected GameObject _itemsObject;

		// Token: 0x0400C156 RID: 49494
		[SerializeField]
		private CustomTextMeshProUGUI _itemsToBringLabel;

		// Token: 0x0400C157 RID: 49495
		[SerializeField]
		private CustomTextMeshProUGUI _pointStatusLabel;

		// Token: 0x0400C158 RID: 49496
		[SerializeField]
		private CustomTextMeshProUGUI _pointName;

		// Token: 0x0400C159 RID: 49497
		[SerializeField]
		private Image _backgroundImage;

		// Token: 0x0400C15A RID: 49498
		[SerializeField]
		private Image _requirementImage;

		// Token: 0x0400C15B RID: 49499
		[SerializeField]
		private Image _timerImage;

		// Token: 0x0400C15C RID: 49500
		[SerializeField]
		private Image _bufferZoneTimerIcon;

		// Token: 0x0400C15D RID: 49501
		[SerializeField]
		private Color _visitedTextColor;

		// Token: 0x0400C15E RID: 49502
		[SerializeField]
		private Color _notVisitedTextColor;

		// Token: 0x0400C15F RID: 49503
		[SerializeField]
		private Color _lockedTextColor;

		// Token: 0x0400C160 RID: 49504
		[SerializeField]
		private Color _secretExitTextColor;

		// Token: 0x0400C161 RID: 49505
		[SerializeField]
		private Color _bufferZoneBackgroundColor;

		// Token: 0x0400C162 RID: 49506
		[SerializeField]
		private Color _bufferZoneTextColor;

		// Token: 0x0400C163 RID: 49507
		[SerializeField]
		private Color _defaultTimerColor;

		// Token: 0x0400C164 RID: 49508
		[SerializeField]
		private Color _warningTimerColor;

		// Token: 0x0400C165 RID: 49509
		[SerializeField]
		private Color _defaultTimerBackgroundColor;

		// Token: 0x0400C166 RID: 49510
		[SerializeField]
		private Color _warningTimerBackgroundColor;

		// Token: 0x0400C167 RID: 49511
		[SerializeField]
		private GameObject _discountStats;

		// Token: 0x0400C168 RID: 49512
		[SerializeField]
		private TextMeshProUGUI _totalDiscount;

		// Token: 0x0400C169 RID: 49513
		[SerializeField]
		private TextMeshProUGUI _fencerRep;

		// Token: 0x0400C16A RID: 49514
		private Color color_0;

		// Token: 0x0400C16B RID: 49515
		protected ExfiltrationPoint _point;

		// Token: 0x0400C16C RID: 49516
		private Coroutine coroutine_0;

		// Token: 0x0400C16D RID: 49517
		private DateTime dateTime_1;

		// Token: 0x0400C16E RID: 49518
		private ExitTimerPanel.EVisitedStatus evisitedStatus_0;

		// Token: 0x0400C16F RID: 49519
		private EPlayerSide eplayerSide_0;

		// Token: 0x0400C170 RID: 49520
		private int int_1;

		// Token: 0x0400C171 RID: 49521
		private string string_2;

		// Token: 0x0400C172 RID: 49522
		private bool bool_0;

		// Token: 0x0400C173 RID: 49523
		private bool bool_1;

		// Token: 0x0400C174 RID: 49524
		private int int_2;

		// Token: 0x0400C175 RID: 49525
		private bool bool_2;

		// Token: 0x02003704 RID: 14084
		public enum EVisitedStatus
		{
			// Token: 0x04011F2B RID: 73515
			NotVisited,
			// Token: 0x04011F2C RID: 73516
			Visited,
			// Token: 0x04011F2D RID: 73517
			Locked,
			// Token: 0x04011F2E RID: 73518
			BufferZone
		}

		// Token: 0x02003705 RID: 14085
		[CompilerGenerated]
		[Serializable]
		public class Class3272
		{
			// Token: 0x06015385 RID: 86917 RVA: 0x0025E8F1 File Offset: 0x0025CAF1
			public bool method_0(ExfiltrationRequirement rq)
			{
				return !(rq is GClass3697);
			}

			// Token: 0x04011F2F RID: 73519
			public static readonly ExitTimerPanel.Class3272 class3272_0 = new ExitTimerPanel.Class3272();

			// Token: 0x04011F30 RID: 73520
			public static Func<ExfiltrationRequirement, bool> func_0;
		}

		// Token: 0x02003706 RID: 14086
		[CompilerGenerated]
		public class Class3273
		{
			// Token: 0x06015387 RID: 86919 RVA: 0x0025E907 File Offset: 0x0025CB07
			public bool method_0(IPlayer x)
			{
				return x.ProfileId == this.profileId;
			}

			// Token: 0x04011F31 RID: 73521
			public string profileId;
		}
	}
}

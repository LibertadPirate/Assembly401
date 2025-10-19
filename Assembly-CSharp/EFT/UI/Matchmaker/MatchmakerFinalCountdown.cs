using System;
using EFT.InputSystem;
using EFT.UI.Screens;
using TMPro;
using UnityEngine;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FF6 RID: 8182
	public class MatchmakerFinalCountdown : EftScreen<MatchmakerFinalCountdown.FinalCountdownScreenClass, MatchmakerFinalCountdown>
	{
		// Token: 0x0600FD53 RID: 64851 RVA: 0x002234A3 File Offset: 0x002216A3
		public override void Show(MatchmakerFinalCountdown.FinalCountdownScreenClass controller)
		{
			this.Show(controller.ActiveProfile, controller.GameStartTime);
		}

		// Token: 0x0600FD54 RID: 64852 RVA: 0x002234B7 File Offset: 0x002216B7
		public void Show(Profile activeProfile, DateTime gameStartTime)
		{
			this.ShowGameObject(false);
			this.dateTime_0 = gameStartTime;
			this._namePanel.Set(activeProfile);
		}

		// Token: 0x0600FD55 RID: 64853 RVA: 0x00601AE8 File Offset: 0x005FFCE8
		public void Update()
		{
			TimeSpan timeSpan = this.dateTime_0 - EFTDateTimeClass.Now;
			timeSpan = ((timeSpan.TotalSeconds < 0.0) ? new TimeSpan(0L) : timeSpan);
			string text = string.Format("{0:D2}:{1:D2}.{2:D3}", (int)timeSpan.TotalMinutes, timeSpan.Seconds, timeSpan.Milliseconds);
			this._time.SetMonospaceText(text, true);
		}

		// Token: 0x0600FD56 RID: 64854 RVA: 0x002234D3 File Offset: 0x002216D3
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0400C27F RID: 49791
		[SerializeField]
		private TextMeshProUGUI _time;

		// Token: 0x0400C280 RID: 49792
		[SerializeField]
		private PlayerNamePanel _namePanel;

		// Token: 0x0400C281 RID: 49793
		private DateTime dateTime_0;

		// Token: 0x0200374B RID: 14155
		public class FinalCountdownScreenClass : CurrentScreenSingletonClass.GClass3861<MatchmakerFinalCountdown.FinalCountdownScreenClass, MatchmakerFinalCountdown>
		{
			// Token: 0x170034E0 RID: 13536
			// (get) Token: 0x06015443 RID: 87107 RVA: 0x0025F1B5 File Offset: 0x0025D3B5
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.FinalCountdown;
				}
			}

			// Token: 0x170034E1 RID: 13537
			// (get) Token: 0x06015444 RID: 87108 RVA: 0x0025F1B9 File Offset: 0x0025D3B9
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170034E2 RID: 13538
			// (get) Token: 0x06015445 RID: 87109 RVA: 0x0025F1BC File Offset: 0x0025D3BC
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x06015446 RID: 87110 RVA: 0x0025F1BF File Offset: 0x0025D3BF
			public FinalCountdownScreenClass(Profile activeProfile, DateTime gameStartTime)
			{
				this.ActiveProfile = activeProfile;
				this.GameStartTime = gameStartTime;
			}

			// Token: 0x04012008 RID: 73736
			public readonly Profile ActiveProfile;

			// Token: 0x04012009 RID: 73737
			public readonly DateTime GameStartTime;
		}
	}
}

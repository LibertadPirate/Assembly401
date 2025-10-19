using System;

namespace EFT
{
	// Token: 0x020012C8 RID: 4808
	public interface IPlayerVoipController
	{
		// Token: 0x17001707 RID: 5895
		// (get) Token: 0x06009AE5 RID: 39653
		BindableStateClass<EVoipControllerStatus> Status { get; }

		// Token: 0x17001708 RID: 5896
		// (get) Token: 0x06009AE6 RID: 39654
		BindableStateClass<bool> HasInteraction { get; }

		// Token: 0x17001709 RID: 5897
		// (get) Token: 0x06009AE7 RID: 39655
		BindableStateClass<bool> TalkDetected { get; }

		// Token: 0x1700170A RID: 5898
		// (get) Token: 0x06009AE8 RID: 39656
		TimeSpan TimeToNextStatus { get; }

		// Token: 0x06009AE9 RID: 39657
		EVoipControllerStatus ToggleTalk();

		// Token: 0x06009AEA RID: 39658
		EVoipControllerStatus StopTalk();

		// Token: 0x06009AEB RID: 39659
		void ReportAbuse();

		// Token: 0x06009AEC RID: 39660
		void ForceMuteVoIP(bool enable);

		// Token: 0x1400024F RID: 591
		// (add) Token: 0x06009AED RID: 39661
		// (remove) Token: 0x06009AEE RID: 39662
		event Action<string> AbuseNotification;
	}
}

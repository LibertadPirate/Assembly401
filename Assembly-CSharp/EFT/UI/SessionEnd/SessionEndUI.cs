using System;
using EFT.UI.Screens;

namespace EFT.UI.SessionEnd
{
	// Token: 0x02001FAC RID: 8108
	public class SessionEndUI : MonoBehaviourSingleton<SessionEndUI>
	{
		// Token: 0x0600FA48 RID: 64072 RVA: 0x005F862C File Offset: 0x005F682C
		public override void Awake()
		{
			base.Awake();
			CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
			instance.RegisterScreen<SessionResultExitStatus.GClass3899, SessionResultExitStatus>(EEftScreenType.ExitStatus, this.SessionResultExitStatus);
			instance.RegisterScreen<SessionResultKillList.GClass3910, SessionResultKillList>(EEftScreenType.KillList, this.SessionResultKillList);
			instance.RegisterScreen<SessionResultStatistics.GClass3911, SessionResultStatistics>(EEftScreenType.SessionStatistics, this.SessionResultStatistics);
			instance.RegisterScreen<SessionResultExperienceCount.GClass3909, SessionResultExperienceCount>(EEftScreenType.SessionExperience, this.SessionResultExperienceCount);
			instance.RegisterScreen<HealthTreatmentScreen.GClass3898, HealthTreatmentScreen>(EEftScreenType.HealthTreatment, this.HealthTreatmentScreen);
			instance.RegisterScreen<OtherPlayerProfileScreen.GClass3883, OtherPlayerProfileScreen>(EEftScreenType.OtherPlayerProfile, this.OtherPlayerProfileScreen);
		}

		// Token: 0x0600FA49 RID: 64073 RVA: 0x005F8698 File Offset: 0x005F6898
		public override void OnDestroy()
		{
			base.OnDestroy();
			CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
			instance.ReleaseScreen<SessionResultExitStatus.GClass3899, SessionResultExitStatus>(EEftScreenType.ExitStatus, this.SessionResultExitStatus);
			instance.ReleaseScreen<SessionResultKillList.GClass3910, SessionResultKillList>(EEftScreenType.KillList, this.SessionResultKillList);
			instance.ReleaseScreen<SessionResultStatistics.GClass3911, SessionResultStatistics>(EEftScreenType.SessionStatistics, this.SessionResultStatistics);
			instance.ReleaseScreen<SessionResultExperienceCount.GClass3909, SessionResultExperienceCount>(EEftScreenType.SessionExperience, this.SessionResultExperienceCount);
			instance.ReleaseScreen<HealthTreatmentScreen.GClass3898, HealthTreatmentScreen>(EEftScreenType.HealthTreatment, this.HealthTreatmentScreen);
			instance.ReleaseScreen<OtherPlayerProfileScreen.GClass3883, OtherPlayerProfileScreen>(EEftScreenType.OtherPlayerProfile, this.OtherPlayerProfileScreen);
		}

		// Token: 0x0400C01C RID: 49180
		public SessionResultExitStatus SessionResultExitStatus;

		// Token: 0x0400C01D RID: 49181
		public SessionResultKillList SessionResultKillList;

		// Token: 0x0400C01E RID: 49182
		public SessionResultStatistics SessionResultStatistics;

		// Token: 0x0400C01F RID: 49183
		public SessionResultExperienceCount SessionResultExperienceCount;

		// Token: 0x0400C020 RID: 49184
		public HealthTreatmentScreen HealthTreatmentScreen;

		// Token: 0x0400C021 RID: 49185
		public OtherPlayerProfileScreen OtherPlayerProfileScreen;
	}
}

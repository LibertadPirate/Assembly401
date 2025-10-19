using System;
using Comfort.Common;
using Dissonance.Networking;
using Dissonance.Networking.Client;
using EFT.BufferZone;
using EFT.Interactive;
using EFT.UI;

namespace EFT
{
	// Token: 0x02001294 RID: 4756
	public abstract class CommonNetworkGame<TSession, TPlayerOwner, TRaidSettings> : NetworkGame<TPlayerOwner> where TSession : IBackEndSession where TPlayerOwner : GamePlayerOwner where TRaidSettings : IRaidSettings<TRaidSettings>
	{
		// Token: 0x060097D9 RID: 38873 RVA: 0x004C3440 File Offset: 0x004C1640
		public static T smethod_1<T>(TSession session, ClientGameWorld gameWorld, ProfileStatusClass profileStatus, TRaidSettings raidSettings, Profile savageProfile, InsuranceCompanyClass insurance, IInputTree inputTree, GameUI gameUI, MetricsEventsClass metricsEvents, MetricsCollectorClass metricsCollector, EUpdateQueue updateQueue, TimeSpan sessionTime, Action runCallback, Callback<ExitStatus, TimeSpan, MetricsClass> callback) where T : CommonNetworkGame<TSession, TPlayerOwner, TRaidSettings>
		{
			T t = AbstractGame.Create<T>(updateQueue, new TimeSpan?(sessionTime), "GAME");
			t.clientGameWorld_0 = gameWorld;
			t.profile_0 = session.Profile;
			t.profile_1 = savageProfile;
			t.profileStatusClass = profileStatus;
			t.iBackEndSession = session;
			t.insuranceCompanyClass = insurance;
			t.esideType_0 = raidSettings.Side;
			t.iInputTree = inputTree;
			t.gameUI_0 = gameUI;
			t.action_2 = runCallback;
			t.callback_0 = callback;
			t.location_0 = raidSettings.SelectedLocation;
			t.eraidMode_0 = raidSettings.RaidMode;
			t.metricsEventsClass = metricsEvents;
			t.metricsCollectorClass = metricsCollector;
			t.gclass2656_0 = new GClass2656();
			t.bufferZoneDataReciever_0 = new BufferZoneDataReciever();
			ClientHearingTable.Instance = t;
			TrafficCounters.Reset();
			Singleton<MetricsCollectorClass>.Instance = t.metricsCollectorClass;
			WorldInteractiveObject.InteractionShouldBeConfirmed = true;
			return t;
		}

		// Token: 0x060097DA RID: 38874 RVA: 0x001DCB70 File Offset: 0x001DAD70
		public CommonNetworkGame()
		{
		}

		// Token: 0x04007CA4 RID: 31908
		protected TSession gparam_1;
	}
}

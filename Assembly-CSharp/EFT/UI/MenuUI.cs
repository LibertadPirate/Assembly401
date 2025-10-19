using System;
using EFT.UI.Matchmaker;
using EFT.UI.Screens;
using UI.Hideout;

namespace EFT.UI
{
	// Token: 0x02001E5B RID: 7771
	public class MenuUI : MonoBehaviourSingleton<MenuUI>
	{
		// Token: 0x0600EF5E RID: 61278 RVA: 0x005CE614 File Offset: 0x005CC814
		public override void Awake()
		{
			base.Awake();
			CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
			instance.RegisterScreen<TradingScreen.GClass3890, TradingScreen>(EEftScreenType.Traders, this.TradingScreen);
			instance.RegisterScreen<TraderScreensGroup.GClass3888, TraderScreensGroup>(EEftScreenType.Trader, this.TraderScreensGroup);
			instance.RegisterScreen<TradingScreen.GClass3890, TradingScreen>(EEftScreenType.FleaMarket, this.TradingScreen);
			instance.RegisterScreen<MatchMakerSideSelectionScreen.GClass3919, MatchMakerSideSelectionScreen>(EEftScreenType.SelectRaidSide, this.MatchMakerSideSelectionScreen);
			instance.RegisterScreen<MatchMakerSelectionLocationScreen.GClass3918, MatchMakerSelectionLocationScreen>(EEftScreenType.SelectLocation, this.MatchMakerSelectionLocationScreen);
			instance.RegisterScreen<GClass3915, MatchmakerKeyAccessScreen>(EEftScreenType.KeyAccess, this.MatchmakerKeyAccessScreen);
			instance.RegisterScreen<MatchmakerMapPointsScreen.GClass3916, MatchmakerMapPointsScreen>(EEftScreenType.MapPoints, this.MatchmakerMapPoints);
			instance.RegisterScreen<MatchMakerAcceptScreen.GClass3914, MatchMakerAcceptScreen>(EEftScreenType.MatchMakerAccept, this.MatchMakerAcceptScreen);
			instance.RegisterScreen<MatchmakerInsuranceScreen.GClass3913, MatchmakerInsuranceScreen>(EEftScreenType.Insurance, this.MatchmakerInsuranceScreen);
			instance.RegisterScreen<MatchmakerTimeHasCome.TimeHasComeScreenClass, MatchmakerTimeHasCome>(EEftScreenType.TimeHasCome, this.MatchmakerTimeHasCome);
			instance.RegisterScreen<MatchmakerOfflineRaidScreen.CreateRaidSettingsForProfileClass, MatchmakerOfflineRaidScreen>(EEftScreenType.OfflineRaid, this.MatchmakerOfflineRaidScreen);
			instance.RegisterScreen<MatchmakerFinalCountdown.FinalCountdownScreenClass, MatchmakerFinalCountdown>(EEftScreenType.FinalCountdown, this.MatchmakerFinalCountdown);
			instance.RegisterScreen<HideoutAreaTransferItemsScreen.GClass3902, HideoutAreaTransferItemsScreen>(EEftScreenType.HideoutAreaItemsTransfer, this.HideoutAreaTransferItemsScreen);
			instance.RegisterScreen<EquipmentBuildsScreen.GClass3870, EquipmentBuildsScreen>(EEftScreenType.EquipmentBuilds, this.EquipmentBuildsScreen);
			instance.RegisterScreen<OtherPlayerProfileScreen.GClass3883, OtherPlayerProfileScreen>(EEftScreenType.OtherPlayerProfile, this.OtherPlayerProfileScreen);
			instance.RegisterScreen<NewsHubScreen.GClass3882, NewsHubScreen>(EEftScreenType.NewsHub, this.NewsHubScreen);
			instance.RegisterScreen<HideoutMannequinEquipmentScreen.GClass3904, HideoutMannequinEquipmentScreen>(EEftScreenType.HideoutAreaMannequinEquipment, this.HideoutMannequinEquipmentScreen);
			instance.RegisterScreen<HideoutCircleOfCultistsScreen.GClass3903, HideoutCircleOfCultistsScreen>(EEftScreenType.HideoutCircleOfCultists, this.HideoutCircleOfCultistsScreen);
			instance.RegisterScreen<ObtainPrestigeScreen.GClass3908, ObtainPrestigeScreen>(EEftScreenType.ObtainPrestige, this.ObtainPrestigeScreen);
			instance.RegisterScreen<EventDialogScreen.GClass3863, EventDialogScreen>(EEftScreenType.EventDialog, this.EventDialogScreen);
		}

		// Token: 0x0600EF5F RID: 61279 RVA: 0x005CE744 File Offset: 0x005CC944
		public override void OnDestroy()
		{
			base.OnDestroy();
			CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
			instance.ReleaseScreen<TradingScreen.GClass3890, TradingScreen>(EEftScreenType.Traders, this.TradingScreen);
			instance.ReleaseScreen<TradingScreen.GClass3890, TradingScreen>(EEftScreenType.FleaMarket, this.TradingScreen);
			instance.ReleaseScreen<MatchMakerSideSelectionScreen.GClass3919, MatchMakerSideSelectionScreen>(EEftScreenType.SelectRaidSide, this.MatchMakerSideSelectionScreen);
			instance.ReleaseScreen<MatchMakerSelectionLocationScreen.GClass3918, MatchMakerSelectionLocationScreen>(EEftScreenType.SelectLocation, this.MatchMakerSelectionLocationScreen);
			instance.ReleaseScreen<GClass3915, MatchmakerKeyAccessScreen>(EEftScreenType.KeyAccess, this.MatchmakerKeyAccessScreen);
			instance.ReleaseScreen<MatchmakerMapPointsScreen.GClass3916, MatchmakerMapPointsScreen>(EEftScreenType.MapPoints, this.MatchmakerMapPoints);
			instance.ReleaseScreen<MatchMakerAcceptScreen.GClass3914, MatchMakerAcceptScreen>(EEftScreenType.MatchMakerAccept, this.MatchMakerAcceptScreen);
			instance.ReleaseScreen<MatchmakerInsuranceScreen.GClass3913, MatchmakerInsuranceScreen>(EEftScreenType.Insurance, this.MatchmakerInsuranceScreen);
			instance.ReleaseScreen<MatchmakerTimeHasCome.TimeHasComeScreenClass, MatchmakerTimeHasCome>(EEftScreenType.TimeHasCome, this.MatchmakerTimeHasCome);
			instance.ReleaseScreen<MatchmakerOfflineRaidScreen.CreateRaidSettingsForProfileClass, MatchmakerOfflineRaidScreen>(EEftScreenType.OfflineRaid, this.MatchmakerOfflineRaidScreen);
			instance.ReleaseScreen<MatchmakerFinalCountdown.FinalCountdownScreenClass, MatchmakerFinalCountdown>(EEftScreenType.FinalCountdown, this.MatchmakerFinalCountdown);
			instance.ReleaseScreen<HideoutAreaTransferItemsScreen.GClass3902, HideoutAreaTransferItemsScreen>(EEftScreenType.HideoutAreaItemsTransfer, this.HideoutAreaTransferItemsScreen);
			instance.ReleaseScreen<EquipmentBuildsScreen.GClass3870, EquipmentBuildsScreen>(EEftScreenType.EquipmentBuilds, this.EquipmentBuildsScreen);
			instance.ReleaseScreen<OtherPlayerProfileScreen.GClass3883, OtherPlayerProfileScreen>(EEftScreenType.OtherPlayerProfile, this.OtherPlayerProfileScreen);
			instance.ReleaseScreen<NewsHubScreen.GClass3882, NewsHubScreen>(EEftScreenType.NewsHub, this.NewsHubScreen);
			instance.ReleaseScreen<HideoutMannequinEquipmentScreen.GClass3904, HideoutMannequinEquipmentScreen>(EEftScreenType.HideoutAreaMannequinEquipment, this.HideoutMannequinEquipmentScreen);
			instance.ReleaseScreen<HideoutCircleOfCultistsScreen.GClass3903, HideoutCircleOfCultistsScreen>(EEftScreenType.HideoutCircleOfCultists, this.HideoutCircleOfCultistsScreen);
			instance.ReleaseScreen<ObtainPrestigeScreen.GClass3908, ObtainPrestigeScreen>(EEftScreenType.ObtainPrestige, this.ObtainPrestigeScreen);
			instance.ReleaseScreen<EventDialogScreen.GClass3863, EventDialogScreen>(EEftScreenType.EventDialog, this.EventDialogScreen);
		}

		// Token: 0x0400B639 RID: 46649
		public TraderScreensGroup TraderScreensGroup;

		// Token: 0x0400B63A RID: 46650
		public TradingScreen TradingScreen;

		// Token: 0x0400B63B RID: 46651
		public MatchMakerSideSelectionScreen MatchMakerSideSelectionScreen;

		// Token: 0x0400B63C RID: 46652
		public MatchMakerSelectionLocationScreen MatchMakerSelectionLocationScreen;

		// Token: 0x0400B63D RID: 46653
		public MatchmakerKeyAccessScreen MatchmakerKeyAccessScreen;

		// Token: 0x0400B63E RID: 46654
		public MatchmakerMapPointsScreen MatchmakerMapPoints;

		// Token: 0x0400B63F RID: 46655
		public MatchMakerAcceptScreen MatchMakerAcceptScreen;

		// Token: 0x0400B640 RID: 46656
		public MatchmakerInsuranceScreen MatchmakerInsuranceScreen;

		// Token: 0x0400B641 RID: 46657
		public MatchmakerTimeHasCome MatchmakerTimeHasCome;

		// Token: 0x0400B642 RID: 46658
		public MatchmakerOfflineRaidScreen MatchmakerOfflineRaidScreen;

		// Token: 0x0400B643 RID: 46659
		public MatchmakerFinalCountdown MatchmakerFinalCountdown;

		// Token: 0x0400B644 RID: 46660
		public OperationQueueIndicator OperationQueueIndicator;

		// Token: 0x0400B645 RID: 46661
		public HideoutAreaTransferItemsScreen HideoutAreaTransferItemsScreen;

		// Token: 0x0400B646 RID: 46662
		public EquipmentBuildsScreen EquipmentBuildsScreen;

		// Token: 0x0400B647 RID: 46663
		public OtherPlayerProfileScreen OtherPlayerProfileScreen;

		// Token: 0x0400B648 RID: 46664
		public NewsHubScreen NewsHubScreen;

		// Token: 0x0400B649 RID: 46665
		public HideoutMannequinEquipmentScreen HideoutMannequinEquipmentScreen;

		// Token: 0x0400B64A RID: 46666
		public HideoutCircleOfCultistsScreen HideoutCircleOfCultistsScreen;

		// Token: 0x0400B64B RID: 46667
		public ObtainPrestigeScreen ObtainPrestigeScreen;

		// Token: 0x0400B64C RID: 46668
		public EventDialogScreen EventDialogScreen;
	}
}

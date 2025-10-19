using System;
using EFT.HandBook;
using EFT.Hideout;
using EFT.UI.Chat;
using EFT.UI.Screens;
using EFT.UI.Settings;
using EFT.UI.WeaponModding;

namespace EFT.UI
{
	// Token: 0x02001DA2 RID: 7586
	public class CommonUI : MonoBehaviourSingleton<CommonUI>
	{
		// Token: 0x0600E848 RID: 59464 RVA: 0x005B2640 File Offset: 0x005B0840
		public override void Awake()
		{
			base.Awake();
			CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
			instance.RegisterScreen<EftBattleUIScreen.GClass3865, BattleUIScreen<EftBattleUIScreen.GClass3865, EEftScreenType>>(EEftScreenType.BattleUI, this.EftBattleUIScreen);
			instance.RegisterScreen<MenuScreen.GClass3877, MenuScreen>(EEftScreenType.MainMenu, this.MenuScreen);
			instance.RegisterScreen<ReconnectionScreen.GClass3885, ReconnectionScreen>(EEftScreenType.Reconnect, this.ReconnectionScreen);
			instance.RegisterScreen<TransferItemsScreen.GClass3894, TransferItemsScreen>(EEftScreenType.TransferItems, this.TransferItemsScreen);
			instance.RegisterScreen<InventoryScreen.GClass3871, InventoryScreen>(EEftScreenType.Inventory, this.InventoryScreen);
			instance.RegisterScreen<ScavengerInventoryScreen.GClass3887, ScavengerInventoryScreen>(EEftScreenType.ScavInventory, this.ScavengerInventoryScreen);
			instance.RegisterScreen<WeaponModdingScreen.GClass3922, WeaponModdingScreen>(EEftScreenType.WeaponModding, this.WeaponModdingScreen);
			instance.RegisterScreen<EditBuildScreen.GClass3881, EditBuildScreen>(EEftScreenType.EditBuild, this.EditBuildScreen);
			instance.RegisterScreen<SettingsScreen.GClass3895, SettingsScreen>(EEftScreenType.Settings, this.SettingsScreen);
			instance.RegisterScreen<HandbookScreen.GClass3862, HandbookScreen>(EEftScreenType.Handbook, this.HandbookScreen);
			instance.RegisterScreen<HideoutScreenRear.GClass3921, HideoutScreenRear>(EEftScreenType.Hideout, this.HideoutScreenRear);
			instance.RegisterScreen<TraderDialogScreen.BTRDialogClass, TraderDialogScreen>(EEftScreenType.TraderDialog, this.TraderDialogScreen);
			instance.RegisterScreen<TransferItemsInRaidScreen.GClass3893, TransferItemsInRaidScreen>(EEftScreenType.TransferItemsInRaid, this.TransferItemsInRaidScreen);
		}

		// Token: 0x0600E849 RID: 59465 RVA: 0x005B270C File Offset: 0x005B090C
		public override void OnDestroy()
		{
			base.OnDestroy();
			CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
			instance.ReleaseScreen<EftBattleUIScreen.GClass3865, BattleUIScreen<EftBattleUIScreen.GClass3865, EEftScreenType>>(EEftScreenType.BattleUI, this.EftBattleUIScreen);
			instance.ReleaseScreen<MenuScreen.GClass3877, MenuScreen>(EEftScreenType.MainMenu, this.MenuScreen);
			instance.ReleaseScreen<ReconnectionScreen.GClass3885, ReconnectionScreen>(EEftScreenType.Reconnect, this.ReconnectionScreen);
			instance.ReleaseScreen<TransferItemsScreen.GClass3894, TransferItemsScreen>(EEftScreenType.TransferItems, this.TransferItemsScreen);
			instance.ReleaseScreen<InventoryScreen.GClass3871, InventoryScreen>(EEftScreenType.Inventory, this.InventoryScreen);
			instance.ReleaseScreen<ScavengerInventoryScreen.GClass3887, ScavengerInventoryScreen>(EEftScreenType.ScavInventory, this.ScavengerInventoryScreen);
			instance.ReleaseScreen<WeaponModdingScreen.GClass3922, WeaponModdingScreen>(EEftScreenType.WeaponModding, this.WeaponModdingScreen);
			instance.ReleaseScreen<EditBuildScreen.GClass3881, EditBuildScreen>(EEftScreenType.EditBuild, this.EditBuildScreen);
			instance.ReleaseScreen<SettingsScreen.GClass3895, SettingsScreen>(EEftScreenType.Settings, this.SettingsScreen);
			instance.ReleaseScreen<HandbookScreen.GClass3862, HandbookScreen>(EEftScreenType.Handbook, this.HandbookScreen);
			instance.ReleaseScreen<HideoutScreenRear.GClass3921, HideoutScreenRear>(EEftScreenType.Hideout, this.HideoutScreenRear);
			instance.ReleaseScreen<TraderDialogScreen.BTRDialogClass, TraderDialogScreen>(EEftScreenType.TraderDialog, this.TraderDialogScreen);
			instance.ReleaseScreen<TransferItemsInRaidScreen.GClass3893, TransferItemsInRaidScreen>(EEftScreenType.TransferItemsInRaid, this.TransferItemsInRaidScreen);
		}

		// Token: 0x0400AFE4 RID: 45028
		public EftBattleUIScreen EftBattleUIScreen;

		// Token: 0x0400AFE5 RID: 45029
		public MenuScreen MenuScreen;

		// Token: 0x0400AFE6 RID: 45030
		public ReconnectionScreen ReconnectionScreen;

		// Token: 0x0400AFE7 RID: 45031
		public TransferItemsScreen TransferItemsScreen;

		// Token: 0x0400AFE8 RID: 45032
		public InventoryScreen InventoryScreen;

		// Token: 0x0400AFE9 RID: 45033
		public ScavengerInventoryScreen ScavengerInventoryScreen;

		// Token: 0x0400AFEA RID: 45034
		public WeaponModdingScreen WeaponModdingScreen;

		// Token: 0x0400AFEB RID: 45035
		public EditBuildScreen EditBuildScreen;

		// Token: 0x0400AFEC RID: 45036
		public SettingsScreen SettingsScreen;

		// Token: 0x0400AFED RID: 45037
		public HandbookScreen HandbookScreen;

		// Token: 0x0400AFEE RID: 45038
		public ChatScreen ChatScreen;

		// Token: 0x0400AFEF RID: 45039
		public HideoutScreenRear HideoutScreenRear;

		// Token: 0x0400AFF0 RID: 45040
		public HideoutScreenOverlay HideoutScreenOverlay;

		// Token: 0x0400AFF1 RID: 45041
		public TraderDialogScreen TraderDialogScreen;

		// Token: 0x0400AFF2 RID: 45042
		public TransferItemsInRaidScreen TransferItemsInRaidScreen;
	}
}

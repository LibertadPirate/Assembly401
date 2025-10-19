using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Screens;
using JsonType;

// Token: 0x02001015 RID: 4117
public abstract class TransitInteractionControllerAbstractClass : TransitControllerAbstractClass
{
	// Token: 0x170012FF RID: 4863
	// (get) Token: 0x06007F7E RID: 32638 RVA: 0x001CCED8 File Offset: 0x001CB0D8
	// (set) Token: 0x06007F7F RID: 32639 RVA: 0x001CCEE0 File Offset: 0x001CB0E0
	public ActionsReturnClass AvailableInteractionState { get; set; }

	// Token: 0x06007F80 RID: 32640 RVA: 0x00474750 File Offset: 0x00472950
	public TransitInteractionControllerAbstractClass(BackendConfigSettingsClass.TransitSettingsClass settings, LocationSettingsClass.Location.TransitParameters[] parameters)
	{
		TransitInteractionControllerAbstractClass.Class1176 @class = new TransitInteractionControllerAbstractClass.Class1176();
		base..ctor(settings, parameters);
		@class.TransitInteractionControllerAbstractClass = this;
		@class.player = GamePlayerOwner.MyPlayer;
		if (@class.player == null)
		{
			return;
		}
		@class.player.InventoryController.AddItemEvent += this.method_6;
		this.CompositeDisposableClass.AddDisposable(new Action(@class.method_0));
	}

	// Token: 0x06007F81 RID: 32641 RVA: 0x004747E0 File Offset: 0x004729E0
	public void method_6(GEventArgs2 addItemEventArgs)
	{
		Player myPlayer = GamePlayerOwner.MyPlayer;
		if (myPlayer == null)
		{
			return;
		}
		this.List_0.Clear();
		foreach (TransitPoint transitPoint in this.HashSet_0)
		{
			string text;
			if (this.method_11(myPlayer, transitPoint.parameters.id, out text))
			{
				this.List_0.Add(transitPoint);
			}
		}
		foreach (TransitPoint item in this.List_0)
		{
			this.HashSet_0.Remove(item);
		}
		if (this.List_0.Count <= 0)
		{
			return;
		}
		this.method_8(this.List_0, myPlayer, false);
	}

	// Token: 0x06007F82 RID: 32642 RVA: 0x004748D4 File Offset: 0x00472AD4
	public bool method_7(TransitPoint transitPoint)
	{
		Player myPlayer = GamePlayerOwner.MyPlayer;
		string text;
		return myPlayer == null || !transitPoint.parameters.hideIfNoKey || this.method_11(myPlayer, transitPoint.parameters.id, out text);
	}

	// Token: 0x06007F83 RID: 32643 RVA: 0x0047491C File Offset: 0x00472B1C
	public void method_8(ICollection<TransitPoint> activePoints, Player player, bool eventOnly = false)
	{
		if (player == null)
		{
			return;
		}
		TransitDataClass transitDataClass = this.summonedTransits[player.ProfileId];
		bool flag = transitDataClass != null && transitDataClass.events;
		MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.SetTransits(activePoints, flag);
		if (eventOnly)
		{
			if (flag)
			{
				MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.ShowTimer(true, false);
			}
		}
		else
		{
			MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.ShowTimer(true, false);
		}
		Action<ICollection<TransitPoint>> onSetTimers = this.OnSetTimers;
		if (onSetTimers == null)
		{
			return;
		}
		onSetTimers(activePoints);
	}

	// Token: 0x06007F84 RID: 32644 RVA: 0x001CCEE9 File Offset: 0x001CB0E9
	public bool method_9(string locationId, out LocationSettingsClass.Location location)
	{
		return Singleton<ClientApplication<ISession>>.Instance.GetClientBackEndSession().LocationSettings.locations.TryGetValue(locationId, out location);
	}

	// Token: 0x06007F85 RID: 32645 RVA: 0x004749A0 File Offset: 0x00472BA0
	public bool method_10(int pointId, out string[] accessKeys)
	{
		accessKeys = null;
		LocationSettingsClass.Location location;
		if (!this.method_9(this.Dictionary_0[pointId].parameters.target, out location))
		{
			return false;
		}
		accessKeys = ((location != null) ? location.AccessKeys : null);
		return accessKeys != null && accessKeys.Length != 0;
	}

	// Token: 0x06007F86 RID: 32646 RVA: 0x004749EC File Offset: 0x00472BEC
	public bool method_11(Player player, int pointId, out string keyId)
	{
		TransitInteractionControllerAbstractClass.Class1177 @class = new TransitInteractionControllerAbstractClass.Class1177();
		@class.player = player;
		keyId = string.Empty;
		if (!this.method_10(pointId, out @class.accessKeys))
		{
			return true;
		}
		if (@class.player.Side == EPlayerSide.Savage)
		{
			return false;
		}
		IEnumerable<Item> playerItems = @class.player.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment);
		Item item = (playerItems != null) ? playerItems.FirstOrDefault(new Func<Item, bool>(@class.method_0)) : null;
		if (item == null)
		{
			return false;
		}
		keyId = item.Id;
		return true;
	}

	// Token: 0x06007F87 RID: 32647 RVA: 0x00474A6C File Offset: 0x00472C6C
	public void method_12(int pointId)
	{
		TransitPoint transitPoint;
		if (!this.Dictionary_0.TryGetValue(pointId, out transitPoint))
		{
			return;
		}
		MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.SwitchTimers(transitPoint.Description, true);
		MonoBehaviourSingleton<GameUI>.Instance.TimerPanel.ShowTimer(true, false);
	}

	// Token: 0x06007F88 RID: 32648 RVA: 0x001CCF0B File Offset: 0x001CB10B
	public override bool DisableExits(Player player)
	{
		if (base.DisableExits(player))
		{
			ExfiltrationControllerClass.Instance.DisableExitsInteraction();
		}
		return true;
	}

	// Token: 0x06007F89 RID: 32649 RVA: 0x001CCF21 File Offset: 0x001CB121
	public override bool EnableExits(Player player)
	{
		if (base.EnableExits(player))
		{
			ExfiltrationControllerClass.Instance.EnableExitsInteraction();
		}
		return true;
	}

	// Token: 0x06007F8A RID: 32650 RVA: 0x001CCF37 File Offset: 0x001CB137
	public void method_13()
	{
		NotificationManagerClass.DisplayWarningNotification("Transit/AccessNotGranted".Localized(null), ENotificationDurationType.Default);
	}

	// Token: 0x06007F8B RID: 32651 RVA: 0x00474AB4 File Offset: 0x00472CB4
	public void method_14(int pointId, Player player, EDateTime time)
	{
		TransitInteractionControllerAbstractClass.Class1178 @class = new TransitInteractionControllerAbstractClass.Class1178();
		@class.TransitInteractionControllerAbstractClass = this;
		@class.player = player;
		@class.pointId = pointId;
		@class.time = time;
		NotificationManagerClass.DisplaySingletonNotification("Transit/LONG_TAP_TO_INTERACT".Localized(null), ENotificationDurationType.Default);
		if (!this.method_11(@class.player, @class.pointId, out @class.keyId))
		{
			this.method_18(@class.player);
			this.method_13();
			return;
		}
		this.method_12(@class.pointId);
		if (this.ActionsReturnClass == null)
		{
			this.ActionsReturnClass = new ActionsReturnClass();
			this.ActionsReturnClass.Actions.Add(new ActionsTypesClass
			{
				Name = "Transit/Interaction",
				Action = new Action(@class.method_0)
			});
		}
		else
		{
			this.ActionsReturnClass.Actions[0].Action = new Action(@class.method_1);
		}
		this.AvailableInteractionState = this.ActionsReturnClass;
		@class.player.ForceInteractionsChanged();
	}

	// Token: 0x06007F8C RID: 32652 RVA: 0x00474BB0 File Offset: 0x00472DB0
	public void method_15(Player player, int pointId, string keyId, EDateTime time)
	{
		TransitInteractionControllerAbstractClass.Class1179 @class = new TransitInteractionControllerAbstractClass.Class1179();
		@class.player = player;
		@class.TransitInteractionControllerAbstractClass = this;
		@class.pointId = pointId;
		@class.keyId = keyId;
		@class.time = time;
		@class.gameUI = MonoBehaviourSingleton<GameUI>.Instance;
		if (!(@class.player.CurrentState is IdleStateClass))
		{
			NotificationManagerClass.DisplayMessageNotification("NeedIdle".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null);
			return;
		}
		@class.gameUI.LocationTransitTimerPanel.Show(2f, "Confirmation {0:F1}");
		@class.player.CurrentManagedState.Plant(true, true, 2f, new Action<bool>(@class.method_0));
	}

	// Token: 0x06007F8D RID: 32653 RVA: 0x00474C60 File Offset: 0x00472E60
	public void method_16(Player player, int pointId, string keyId, EDateTime time)
	{
		TransitInteractionControllerAbstractClass.Class1180 @class = new TransitInteractionControllerAbstractClass.Class1180();
		@class.player = player;
		@class.TransitInteractionControllerAbstractClass = this;
		@class.pointId = pointId;
		@class.keyId = keyId;
		@class.time = time;
		ClientPlayer clientPlayer = @class.player as ClientPlayer;
		if (clientPlayer != null)
		{
			clientPlayer.GetTraderServicesDataFromServer("656f0f98d80a697f855d34b1");
		}
		TransferItemsInRaidScreen.GClass3893 gclass = new TransferItemsInRaidScreen.GClass3893(@class.player.Profile, @class.player.InventoryController, @class.player.AbstractQuestControllerClass, new InsuranceCompanyClass(null, @class.player.Profile), base.TransferItemsController);
		gclass.ShowScreen(EScreenState.Queued);
		gclass.OnClose += @class.method_0;
	}

	// Token: 0x06007F8E RID: 32654 RVA: 0x00474D08 File Offset: 0x00472F08
	public EDateTime method_17()
	{
		TarkovApplication tarkovApplication;
		if (!TarkovApplication.Exist(out tarkovApplication))
		{
			return EDateTime.CURR;
		}
		return tarkovApplication.CurrentRaidSettings.SelectedDateTime;
	}

	// Token: 0x06007F8F RID: 32655 RVA: 0x001CCF4A File Offset: 0x001CB14A
	public void method_18(Player player)
	{
		this.AvailableInteractionState = null;
		player.ForceInteractionsChanged();
		MonoBehaviourSingleton<GameUI>.Instance.LocationTransitGroupSize.Close();
		MonoBehaviourSingleton<GameUI>.Instance.LocationTransitTimerPanel.Close();
	}

	// Token: 0x06007F90 RID: 32656 RVA: 0x001CCF77 File Offset: 0x001CB177
	public override void InactivePointNotification(int playerId, int pointId)
	{
		NotificationManagerClass.DisplayWarningNotification("Transit/InactivePoint".Localized(null), ENotificationDurationType.Default);
		this.method_12(pointId);
	}

	// Token: 0x04006BD8 RID: 27608
	[NonSerialized]
	public const string String_0 = "Transit/LONG_TAP_TO_INTERACT";

	// Token: 0x04006BD9 RID: 27609
	[NonSerialized]
	public const string String_1 = "Transit/AccessNotGranted";

	// Token: 0x04006BDA RID: 27610
	[NonSerialized]
	public const string String_2 = "Transit/InactivePoint";

	// Token: 0x04006BDB RID: 27611
	[NonSerialized]
	public const string String_3 = "Transit/Interaction";

	// Token: 0x04006BDC RID: 27612
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

	// Token: 0x04006BDD RID: 27613
	[NonSerialized]
	public HashSet<TransitPoint> HashSet_0 = new HashSet<TransitPoint>();

	// Token: 0x04006BDE RID: 27614
	[NonSerialized]
	public List<TransitPoint> List_0 = new List<TransitPoint>();

	// Token: 0x04006BDF RID: 27615
	[NonSerialized]
	public ActionsReturnClass ActionsReturnClass;

	// Token: 0x04006BE0 RID: 27616
	[NonSerialized]
	public const float Float_0 = 2f;

	// Token: 0x04006BE1 RID: 27617
	[CompilerGenerated]
	[NonSerialized]
	public ActionsReturnClass ActionsReturnClass_1;

	// Token: 0x0200295F RID: 10591
	[CompilerGenerated]
	public class Class1176
	{
		// Token: 0x0601229C RID: 74396 RVA: 0x0023D8D2 File Offset: 0x0023BAD2
		public void method_0()
		{
			this.player.InventoryController.AddItemEvent -= this.TransitInteractionControllerAbstractClass.method_6;
		}

		// Token: 0x0400ECEB RID: 60651
		public TransitInteractionControllerAbstractClass TransitInteractionControllerAbstractClass;

		// Token: 0x0400ECEC RID: 60652
		public Player player;
	}

	// Token: 0x02002960 RID: 10592
	[CompilerGenerated]
	public class Class1177
	{
		// Token: 0x0601229E RID: 74398 RVA: 0x0023D8FD File Offset: 0x0023BAFD
		public bool method_0(Item equippedItem)
		{
			return this.player.InventoryController.Examined(equippedItem) && this.accessKeys.Contains(equippedItem.StringTemplateId);
		}

		// Token: 0x0400ECED RID: 60653
		public Player player;

		// Token: 0x0400ECEE RID: 60654
		public string[] accessKeys;
	}

	// Token: 0x02002961 RID: 10593
	[CompilerGenerated]
	public class Class1178
	{
		// Token: 0x060122A0 RID: 74400 RVA: 0x0023D92D File Offset: 0x0023BB2D
		public void method_0()
		{
			this.TransitInteractionControllerAbstractClass.method_15(this.player, this.pointId, this.keyId, this.time);
		}

		// Token: 0x060122A1 RID: 74401 RVA: 0x0023D952 File Offset: 0x0023BB52
		public void method_1()
		{
			this.TransitInteractionControllerAbstractClass.method_15(this.player, this.pointId, this.keyId, this.time);
		}

		// Token: 0x0400ECEF RID: 60655
		public TransitInteractionControllerAbstractClass TransitInteractionControllerAbstractClass;

		// Token: 0x0400ECF0 RID: 60656
		public Player player;

		// Token: 0x0400ECF1 RID: 60657
		public int pointId;

		// Token: 0x0400ECF2 RID: 60658
		public string keyId;

		// Token: 0x0400ECF3 RID: 60659
		public EDateTime time;
	}

	// Token: 0x02002962 RID: 10594
	[CompilerGenerated]
	public class Class1179
	{
		// Token: 0x060122A3 RID: 74403 RVA: 0x0067EC54 File Offset: 0x0067CE54
		public void method_0(bool successful)
		{
			this.gameUI.LocationTransitTimerPanel.Close();
			if (!successful)
			{
				return;
			}
			this.player.MovementContext.ResetCanUsePropState();
			this.TransitInteractionControllerAbstractClass.method_16(this.player, this.pointId, this.keyId, this.time);
		}

		// Token: 0x0400ECF4 RID: 60660
		public GameUI gameUI;

		// Token: 0x0400ECF5 RID: 60661
		public Player player;

		// Token: 0x0400ECF6 RID: 60662
		public TransitInteractionControllerAbstractClass TransitInteractionControllerAbstractClass;

		// Token: 0x0400ECF7 RID: 60663
		public int pointId;

		// Token: 0x0400ECF8 RID: 60664
		public string keyId;

		// Token: 0x0400ECF9 RID: 60665
		public EDateTime time;
	}

	// Token: 0x02002963 RID: 10595
	[CompilerGenerated]
	public class Class1180
	{
		// Token: 0x060122A5 RID: 74405 RVA: 0x0023D987 File Offset: 0x0023BB87
		public void method_0()
		{
			this.player.vmethod_3(this.TransitInteractionControllerAbstractClass, this.pointId, this.keyId, this.time);
		}

		// Token: 0x0400ECFA RID: 60666
		public Player player;

		// Token: 0x0400ECFB RID: 60667
		public TransitInteractionControllerAbstractClass TransitInteractionControllerAbstractClass;

		// Token: 0x0400ECFC RID: 60668
		public int pointId;

		// Token: 0x0400ECFD RID: 60669
		public string keyId;

		// Token: 0x0400ECFE RID: 60670
		public EDateTime time;
	}
}

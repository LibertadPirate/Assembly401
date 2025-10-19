using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

// Token: 0x020011F9 RID: 4601
public class RunddansControllerClass : RunddansControllerAbstractClass
{
	// Token: 0x06009056 RID: 36950 RVA: 0x001D8A07 File Offset: 0x001D6C07
	public RunddansControllerClass(BackendConfigSettingsClass.GClass1748 settings, LocationSettingsClass.Location location) : base(settings, location)
	{
	}

	// Token: 0x06009057 RID: 36951 RVA: 0x004AE2EC File Offset: 0x004AC4EC
	public ActionsReturnClass GetAvailableInteraction(GamePlayerOwner owner, int objectId)
	{
		RunddansControllerClass.Class1458 @class = new RunddansControllerClass.Class1458();
		@class.RunddansControllerClass = this;
		@class.objectId = objectId;
		@class.owner = owner;
		@class.player = @class.owner.Player;
		TransitInteractionControllerAbstractClass transitInteractionControllerAbstractClass;
		TransitDataClass transitDataClass;
		if (!base.IsValid<TransitInteractionControllerAbstractClass>(@class.player, out transitInteractionControllerAbstractClass, out transitDataClass) || !transitDataClass.events)
		{
			return null;
		}
		EventObject eventObject;
		if (!this.Objects.TryGetValue(@class.objectId, out eventObject))
		{
			Debug.LogError(string.Format("EventObject with id {0} not found)", @class.objectId));
			return null;
		}
		string name = string.Empty;
		Action action;
		switch (eventObject.State)
		{
		case EventObject.EState.Ready:
			name = "Generator/FillTheTank";
			action = new Action(@class.method_0);
			goto IL_D3;
		case EventObject.EState.Broken:
			name = "Generator/Repair";
			action = new Action(@class.method_1);
			goto IL_D3;
		}
		return null;
		IL_D3:
		return this.method_7(name, action);
	}

	// Token: 0x06009058 RID: 36952 RVA: 0x004AE3D8 File Offset: 0x004AC5D8
	public ActionsReturnClass method_7(string name, Action action)
	{
		if (name != null && action != null)
		{
			if (this.ActionsReturnClass == null)
			{
				this.ActionsReturnClass = new ActionsReturnClass();
				this.ActionsReturnClass.Actions.Add(new ActionsTypesClass
				{
					Name = name,
					Action = action
				});
			}
			else
			{
				this.ActionsReturnClass.Actions[0].Name = name;
				this.ActionsReturnClass.Actions[0].Action = action;
			}
			return this.ActionsReturnClass;
		}
		return null;
	}

	// Token: 0x06009059 RID: 36953 RVA: 0x004AE45C File Offset: 0x004AC65C
	public void method_8(Player player, int objectId)
	{
		Item item;
		if (!base.method_5(player, out item))
		{
			this.method_13();
			return;
		}
		player.vmethod_5(this, objectId, EventObject.EInteraction.Run);
	}

	// Token: 0x0600905A RID: 36954 RVA: 0x004AE484 File Offset: 0x004AC684
	public void method_9(GamePlayerOwner owner, int objectId)
	{
		RunddansControllerClass.Class1457 @class = new RunddansControllerClass.Class1457();
		@class.RunddansControllerClass = this;
		@class.objectId = objectId;
		if (!(owner.Player.CurrentState is IdleStateClass))
		{
			this.method_12();
			return;
		}
		@class.player = owner.Player;
		bool multitool;
		float num = this.method_11(@class.player, out multitool);
		GlobalEventHandlerClass.CreateEvent<GClass3574>().Invoke("Generator/Repair", EInteractionStatus.Started);
		MonoBehaviourSingleton<GameUI>.Instance.EventStatePanel.StartAction("Repairing generator {0:F1}", num);
		owner.Player.CurrentManagedState.Plant(true, multitool, num, new Action<bool>(@class.method_0));
	}

	// Token: 0x0600905B RID: 36955 RVA: 0x004AE520 File Offset: 0x004AC720
	public bool method_10(Item item)
	{
		StashGridClass stashGridClass = ((item != null) ? item.Parent.Container : null) as StashGridClass;
		if (stashGridClass == null)
		{
			return false;
		}
		GStruct154<GClass3413> gstruct = stashGridClass.Remove(item, false);
		if (!gstruct.Failed)
		{
			return true;
		}
		Debug.LogError(gstruct.Error);
		return false;
	}

	// Token: 0x0600905C RID: 36956 RVA: 0x004AE56C File Offset: 0x004AC76C
	public float method_11(Player player, out bool hasMultiTool)
	{
		IEnumerable<Item> playerItems = player.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Equipment);
		hasMultiTool = (playerItems.OfType<MultitoolsItemClass>().FirstOrDefault<MultitoolsItemClass>() != null);
		if (!hasMultiTool)
		{
			return this.Gclass1748_0.repairSec;
		}
		return this.Gclass1748_0.multitoolRepairSec;
	}

	// Token: 0x0600905D RID: 36957 RVA: 0x001D8A11 File Offset: 0x001D6C11
	public override void OnTriggerStateChanged(EventObject.EState state)
	{
		base.OnTriggerStateChanged(state);
		if (GamePlayerOwner.MyPlayer != null)
		{
			GamePlayerOwner.MyPlayer.ForceInteractionsChanged();
		}
	}

	// Token: 0x0600905E RID: 36958 RVA: 0x004AE5B8 File Offset: 0x004AC7B8
	public void method_12()
	{
		NotificationManagerClass.DisplayMessageNotification("Generator/NeedIdle".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null);
	}

	// Token: 0x0600905F RID: 36959 RVA: 0x001D8A31 File Offset: 0x001D6C31
	public void method_13()
	{
		NotificationManagerClass.DisplayWarningNotification("Generator/NoRequiredItem".Localized(null), ENotificationDurationType.Default);
	}

	// Token: 0x06009060 RID: 36960 RVA: 0x001D8A44 File Offset: 0x001D6C44
	public void method_14()
	{
		NotificationManagerClass.DisplayWarningNotification("Generator/NonInteractive".Localized(null), ENotificationDurationType.Default);
	}

	// Token: 0x0400791F RID: 31007
	[NonSerialized]
	public const string String_1 = "Generator/FillTheTank";

	// Token: 0x04007920 RID: 31008
	[NonSerialized]
	public const string String_2 = "Generator/Repair";

	// Token: 0x04007921 RID: 31009
	[NonSerialized]
	public const string String_3 = "Generator/NoRequiredItem";

	// Token: 0x04007922 RID: 31010
	[NonSerialized]
	public const string String_4 = "Generator/NeedIdle";

	// Token: 0x04007923 RID: 31011
	[NonSerialized]
	public const string String_5 = "Generator/NonInteractive";

	// Token: 0x04007924 RID: 31012
	[NonSerialized]
	public const string String_6 = "Repairing generator {0:F1}";

	// Token: 0x04007925 RID: 31013
	[NonSerialized]
	public ActionsReturnClass ActionsReturnClass;

	// Token: 0x02002A79 RID: 10873
	[CompilerGenerated]
	public class Class1457
	{
		// Token: 0x06012A39 RID: 76345 RVA: 0x00242D48 File Offset: 0x00240F48
		public void method_0(bool successful)
		{
			MonoBehaviourSingleton<GameUI>.Instance.EventStatePanel.StopAction();
			GlobalEventHandlerClass.CreateEvent<GClass3574>().Invoke("Generator/Repair", EInteractionStatus.Finished);
			if (successful)
			{
				this.player.vmethod_5(this.RunddansControllerClass, this.objectId, EventObject.EInteraction.Repair);
			}
		}

		// Token: 0x0400F153 RID: 61779
		public Player player;

		// Token: 0x0400F154 RID: 61780
		public RunddansControllerClass RunddansControllerClass;

		// Token: 0x0400F155 RID: 61781
		public int objectId;
	}

	// Token: 0x02002A7A RID: 10874
	[CompilerGenerated]
	public class Class1458
	{
		// Token: 0x06012A3B RID: 76347 RVA: 0x00242D8C File Offset: 0x00240F8C
		public void method_0()
		{
			this.RunddansControllerClass.method_8(this.player, this.objectId);
		}

		// Token: 0x06012A3C RID: 76348 RVA: 0x00242DA5 File Offset: 0x00240FA5
		public void method_1()
		{
			this.RunddansControllerClass.method_9(this.owner, this.objectId);
		}

		// Token: 0x0400F156 RID: 61782
		public RunddansControllerClass RunddansControllerClass;

		// Token: 0x0400F157 RID: 61783
		public Player player;

		// Token: 0x0400F158 RID: 61784
		public int objectId;

		// Token: 0x0400F159 RID: 61785
		public GamePlayerOwner owner;
	}
}

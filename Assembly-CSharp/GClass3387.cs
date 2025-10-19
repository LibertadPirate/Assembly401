using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02001ACA RID: 6858
public class GClass3387 : InventoryController
{
	// Token: 0x1700239D RID: 9117
	// (get) Token: 0x0600D10F RID: 53519 RVA: 0x00201C09 File Offset: 0x001FFE09
	public override MongoID NextId
	{
		get
		{
			return this.BackendIdGenerator_0.NextId;
		}
	}

	// Token: 0x0600D110 RID: 53520 RVA: 0x00201C16 File Offset: 0x001FFE16
	public override void RollBack()
	{
		this.BackendIdGenerator_0.RollBack();
	}

	// Token: 0x0600D111 RID: 53521 RVA: 0x0056A2D0 File Offset: 0x005684D0
	public GClass3387(IBackEndSession backendSession, Profile profile, string mainProfileId) : base(profile, false)
	{
		this.Profile_0 = profile;
		this.IBackEndSession = backendSession;
		this.String_2 = mainProfileId;
		this.BackendIdGenerator_0 = new BackendIdGenerator(this.Profile_0);
		this.IBackEndSession.ExamineRequestFailed = new Action<string>(this.method_29);
		BackendConfigSettingsClass.GClass1737[] restrictionsInRaid = Singleton<BackendConfigSettingsClass>.Instance.RestrictionsInRaid;
		Dictionary<string, int> dictionary_;
		if (restrictionsInRaid == null)
		{
			dictionary_ = new Dictionary<string, int>();
		}
		else
		{
			dictionary_ = restrictionsInRaid.ToDictionary(new Func<BackendConfigSettingsClass.GClass1737, string>(GClass3387.Class2481.class2481_0.method_0), new Func<BackendConfigSettingsClass.GClass1737, int>(GClass3387.Class2481.class2481_0.method_1));
		}
		this.Dictionary_0 = dictionary_;
		base.RootItem.CurrentAddress = base.CreateItemAddress();
		if (base.QuestStashItem != null)
		{
			base.QuestStashItem.CurrentAddress = base.CreateItemAddress();
		}
		if (base.QuestRaidItem != null)
		{
			base.QuestRaidItem.CurrentAddress = base.CreateItemAddress();
		}
		if (base.Inventory.Stash != null)
		{
			base.Inventory.Stash.CurrentAddress = base.CreateItemAddress();
		}
		if (base.Inventory.SortingTable != null)
		{
			base.Inventory.SortingTable.CurrentAddress = base.CreateItemAddress();
		}
		if (base.Inventory.HideoutCustomizationStash != null)
		{
			base.Inventory.HideoutCustomizationStash.CurrentAddress = base.CreateItemAddress();
		}
		if (!base.Inventory.HideoutAreaStashes.IsNullOrEmpty<KeyValuePair<EAreaType, CompoundItem>>())
		{
			foreach (KeyValuePair<EAreaType, CompoundItem> keyValuePair in base.Inventory.HideoutAreaStashes)
			{
				EAreaType eareaType;
				CompoundItem compoundItem;
				keyValuePair.Deconstruct(out eareaType, out compoundItem);
				compoundItem.CurrentAddress = base.CreateItemAddress();
			}
		}
	}

	// Token: 0x0600D112 RID: 53522 RVA: 0x00201C23 File Offset: 0x001FFE23
	public void method_28(string itemId)
	{
		if (!this.Profile_0.ForgetInEncyclopedia(itemId))
		{
			UnityEngine.Debug.LogError("It's not even here, what are you trying to forget?");
		}
	}

	// Token: 0x0600D113 RID: 53523 RVA: 0x00201C42 File Offset: 0x001FFE42
	public void Heal(Item item, EBodyPart bodyPart, int count)
	{
		this.vmethod_1(new GClass3529(base.method_12(), this, item, bodyPart, count), new Callback(GClass3387.Class2481.class2481_0.method_2));
	}

	// Token: 0x0600D114 RID: 53524 RVA: 0x00201C78 File Offset: 0x001FFE78
	public void Eat(Item item, int count)
	{
		this.vmethod_1(new GClass3528(base.method_12(), this, item, count), new Callback(GClass3387.Class2481.class2481_0.method_3));
	}

	// Token: 0x0600D115 RID: 53525 RVA: 0x0056A49C File Offset: 0x0056869C
	public override void vmethod_1(BaseInventoryOperationClass operation, Callback networkCallback)
	{
		GClass3387.Class2482 @class = new GClass3387.Class2482();
		@class.gclass3387_0 = this;
		@class.operation = operation;
		@class.networkCallback = networkCallback;
		GClass3471 gclass = @class.operation.ToBaseInventoryCommand(this.String_2);
		GClass3496.DialogProgressInventoryCommand dialogProgressInventoryCommand = gclass as GClass3496.DialogProgressInventoryCommand;
		if (dialogProgressInventoryCommand != null)
		{
			if (this.DialogProgressInventoryCommand_0 == null)
			{
				this.DialogProgressInventoryCommand_0 = new GClass3496.DialogProgressInventoryCommand();
			}
			this.DialogProgressInventoryCommand_0.Append(dialogProgressInventoryCommand);
			if (dialogProgressInventoryCommand.Queued)
			{
				base.vmethod_1(@class.operation, @class.networkCallback);
				return;
			}
			gclass = this.DialogProgressInventoryCommand_0;
			this.DialogProgressInventoryCommand_0 = null;
		}
		if (gclass.Queued)
		{
			this.IBackEndSession.SendOperationQueued(gclass, new Action<Callback>(@class.method_0), @class.networkCallback);
			return;
		}
		this.IBackEndSession.SendOperationRightNow(gclass, new Callback(@class.method_1));
	}

	// Token: 0x0600D116 RID: 53526 RVA: 0x0056A568 File Offset: 0x00568768
	public override BaseInventoryOperationClass ConvertOperationResultToOperation(IRaiseEvents operationResult)
	{
		GClass3442 gclass = operationResult as GClass3442;
		if (gclass != null)
		{
			return new GClass3523(base.method_12(), this, gclass);
		}
		GClass3429 gclass2 = operationResult as GClass3429;
		if (gclass2 == null)
		{
			return base.ConvertOperationResultToOperation(operationResult);
		}
		return new GClass3506(base.method_12(), this, gclass2);
	}

	// Token: 0x0600D117 RID: 53527 RVA: 0x0056A5AC File Offset: 0x005687AC
	public override bool IsLimitedAtAddress(string templateId, ItemAddress address, out int limit)
	{
		InventoryEquipment inventoryEquipment;
		return this.Dictionary_0.TryGetValue(templateId, out limit) && limit >= 0 && base.Inventory.IsEquipmentAddress(address, out inventoryEquipment);
	}

	// Token: 0x0600D118 RID: 53528 RVA: 0x00201CAD File Offset: 0x001FFEAD
	public override bool IsAllowedToSort(CompoundItem item)
	{
		ItemAddress currentAddress = item.CurrentAddress;
		return ((currentAddress != null) ? currentAddress.GetOwner() : null) == this;
	}

	// Token: 0x0600D119 RID: 53529 RVA: 0x00201CC4 File Offset: 0x001FFEC4
	public override GClass3393 FindQuestGridToPickUp(Item item)
	{
		return base.Inventory.QuestStashItems.Grid.FindLocationForItem(item);
	}

	// Token: 0x0600D11A RID: 53530 RVA: 0x00201CDC File Offset: 0x001FFEDC
	public override void GetTraderServicesDataFromServer(string traderId)
	{
		UnityEngine.Debug.LogError("You can't get trader services data from BackendInventoryController");
	}

	// Token: 0x0600D11B RID: 53531 RVA: 0x00201CE8 File Offset: 0x001FFEE8
	[CompilerGenerated]
	public void method_29(string item)
	{
		this.method_28(item);
		if (Singleton<HandbookClass>.Instantiated)
		{
			Singleton<HandbookClass>.Instance.Forget(item);
		}
	}

	// Token: 0x0600D11C RID: 53532 RVA: 0x00201D03 File Offset: 0x001FFF03
	[CompilerGenerated]
	[DebuggerHidden]
	public void method_30(BaseInventoryOperationClass operation, Callback callback)
	{
		base.vmethod_1(operation, callback);
	}

	// Token: 0x0400A23B RID: 41531
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x0400A23C RID: 41532
	[NonSerialized]
	public IBackEndSession IBackEndSession;

	// Token: 0x0400A23D RID: 41533
	[NonSerialized]
	public string String_2;

	// Token: 0x0400A23E RID: 41534
	[NonSerialized]
	public Dictionary<string, int> Dictionary_0;

	// Token: 0x0400A23F RID: 41535
	[NonSerialized]
	public BackendIdGenerator BackendIdGenerator_0;

	// Token: 0x0400A240 RID: 41536
	[NonSerialized]
	public GClass3496.DialogProgressInventoryCommand DialogProgressInventoryCommand_0;

	// Token: 0x020031DF RID: 12767
	public class GClass3448
	{
		// Token: 0x04010D07 RID: 68871
		public string parentItem;

		// Token: 0x04010D08 RID: 68872
		public string container;

		// Token: 0x04010D09 RID: 68873
		public LocationInGrid location;
	}

	// Token: 0x020031E0 RID: 12768
	[Serializable]
	public class FullItemLocationSerializer : ISerializer<GClass3387.GClass3448>
	{
		// Token: 0x060142F8 RID: 82680 RVA: 0x002537C9 File Offset: 0x002519C9
		public GClass3387.GClass3448 Deserialize()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060142F9 RID: 82681 RVA: 0x002537D0 File Offset: 0x002519D0
		public object Serialize(GClass3387.GClass3448 t)
		{
			this.Id = t.parentItem;
			this.Container = t.container;
			this.location = t.location;
			return this;
		}

		// Token: 0x04010D0A RID: 68874
		[JsonProperty("id")]
		public string Id;

		// Token: 0x04010D0B RID: 68875
		[JsonProperty("container")]
		public string Container;

		// Token: 0x04010D0C RID: 68876
		[JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
		public LocationInGrid location;
	}

	// Token: 0x020031E1 RID: 12769
	[CompilerGenerated]
	[Serializable]
	public class Class2481
	{
		// Token: 0x060142FD RID: 82685 RVA: 0x00253813 File Offset: 0x00251A13
		public string method_0(BackendConfigSettingsClass.GClass1737 restriction)
		{
			return restriction.TemplateId;
		}

		// Token: 0x060142FE RID: 82686 RVA: 0x0025381B File Offset: 0x00251A1B
		public int method_1(BackendConfigSettingsClass.GClass1737 restriction)
		{
			return restriction.MaxInLobby;
		}

		// Token: 0x060142FF RID: 82687 RVA: 0x00253823 File Offset: 0x00251A23
		public void method_2(IResult error)
		{
		}

		// Token: 0x06014300 RID: 82688 RVA: 0x00253825 File Offset: 0x00251A25
		public void method_3(IResult error)
		{
		}

		// Token: 0x04010D0D RID: 68877
		public static readonly GClass3387.Class2481 class2481_0 = new GClass3387.Class2481();

		// Token: 0x04010D0E RID: 68878
		public static Func<BackendConfigSettingsClass.GClass1737, string> func_0;

		// Token: 0x04010D0F RID: 68879
		public static Func<BackendConfigSettingsClass.GClass1737, int> func_1;

		// Token: 0x04010D10 RID: 68880
		public static Callback callback_0;

		// Token: 0x04010D11 RID: 68881
		public static Callback callback_1;
	}

	// Token: 0x020031E2 RID: 12770
	[CompilerGenerated]
	public class Class2482
	{
		// Token: 0x06014302 RID: 82690 RVA: 0x0025382F File Offset: 0x00251A2F
		public void method_0(Callback result)
		{
			this.gclass3387_0.method_30(this.operation, result);
		}

		// Token: 0x06014303 RID: 82691 RVA: 0x00253843 File Offset: 0x00251A43
		public void method_1(IResult result)
		{
			this.gclass3387_0.method_30(this.operation, this.networkCallback);
		}

		// Token: 0x04010D12 RID: 68882
		public GClass3387 gclass3387_0;

		// Token: 0x04010D13 RID: 68883
		public BaseInventoryOperationClass operation;

		// Token: 0x04010D14 RID: 68884
		public Callback networkCallback;
	}
}

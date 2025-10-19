using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

// Token: 0x02001B2A RID: 6954
public class GClass3498 : GClass3475<GClass3408>, GInterface443, GInterface438, GInterface446, GInterface192
{
	// Token: 0x17002415 RID: 9237
	// (get) Token: 0x0600D320 RID: 54048 RVA: 0x00203902 File Offset: 0x00201B02
	public Item Item1
	{
		get
		{
			return this.Item;
		}
	}

	// Token: 0x17002416 RID: 9238
	// (get) Token: 0x0600D321 RID: 54049 RVA: 0x0020390A File Offset: 0x00201B0A
	public ItemAddress From1
	{
		get
		{
			return this.ItemAddress_0;
		}
	}

	// Token: 0x17002417 RID: 9239
	// (get) Token: 0x0600D322 RID: 54050 RVA: 0x00203912 File Offset: 0x00201B12
	public ItemAddress To1
	{
		get
		{
			return null;
		}
	}

	// Token: 0x0600D323 RID: 54051 RVA: 0x0056DCDC File Offset: 0x0056BEDC
	public GClass3498(ushort id, TraderControllerClass controller, GClass3408 discardResult, string zoneId, Vector3 position, Quaternion rotation, IPlayer player, float setupTime) : base(id, controller, discardResult)
	{
		this.Item = discardResult.Item;
		this.String_0 = zoneId;
		this.Vector3_0 = position;
		this.Quaternion_0 = rotation;
		this.Iplayer_0 = player;
		this.ItemAddress_0 = this.Item.Parent;
		this.Float_0 = setupTime;
	}

	// Token: 0x0600D324 RID: 54052 RVA: 0x0056DD38 File Offset: 0x0056BF38
	public override Task<IResult> ExecuteInternal()
	{
		GClass3498.Struct917 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.gclass3498_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3498.Struct917>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600D325 RID: 54053 RVA: 0x00203915 File Offset: 0x00201B15
	public override string ToString()
	{
		return string.Format("{0} removing {1} from {2} to position {3}", new object[]
		{
			base.ToString(),
			this.Item.ToFullString(),
			this.ItemAddress_0,
			this.Vector3_0
		});
	}

	// Token: 0x0600D326 RID: 54054 RVA: 0x0056DD7C File Offset: 0x0056BF7C
	public void method_8(IKillableLootItem killable)
	{
		LootItem lootItem = killable as LootItem;
		if (lootItem != null && this.Item.Id.Equals(lootItem.ItemId))
		{
			StaticManager.Instance.StopBehaviourTimer(ref this.Ienumerator_0);
			Singleton<GInterface169>.Instance.OnLootItemDestroyed -= this.method_8;
			IPlayer lastOwner = lootItem.LastOwner;
			if (((lastOwner != null) ? lastOwner.ProfileId : null) == GamePlayerOwner.MyPlayer.ProfileId && MonoBehaviourSingleton<GameUI>.Instantiated)
			{
				MonoBehaviourSingleton<GameUI>.Instance.BattleUiPanelExtraction.Close();
			}
		}
	}

	// Token: 0x0600D327 RID: 54055 RVA: 0x0056DE10 File Offset: 0x0056C010
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1979
		{
			Operation = this,
			ItemId = this.Item.Id,
			ZoneId = this.String_0,
			Position = this.Vector3_0,
			Rotation = this.Quaternion_0,
			SetupTime = this.Float_0
		};
	}

	// Token: 0x0600D328 RID: 54056 RVA: 0x0056DE74 File Offset: 0x0056C074
	public override void Dispose()
	{
		base.Dispose();
		if (base.Status == EOperationStatus.Succeeded && Singleton<GInterface169>.Instantiated)
		{
			Singleton<GInterface169>.Instance.SetupItem(this.Item, this.Iplayer_0, this.Vector3_0, this.Quaternion_0);
			Singleton<GInterface169>.Instance.OnLootItemDestroyed += this.method_8;
			this.Ienumerator_0 = StaticManager.Instance.StartBehaviourTimer(this.Float_0, new Action(this.method_9));
			return;
		}
	}

	// Token: 0x0600D329 RID: 54057 RVA: 0x00203955 File Offset: 0x00201B55
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException23(this);
	}

	// Token: 0x0600D32A RID: 54058 RVA: 0x0056DEF4 File Offset: 0x0056C0F4
	[CompilerGenerated]
	public void method_9()
	{
		if (Singleton<GInterface169>.Instantiated)
		{
			Singleton<GInterface169>.Instance.DestroyLoot(this.Item.Id);
		}
		if (this.Iplayer_0 != null)
		{
			this.Iplayer_0.PlantItemLocalOnly(this.Item, this.String_0);
			this.Iplayer_0.UpdateInteractionCast();
		}
	}

	// Token: 0x0400A32F RID: 41775
	public readonly Item Item;

	// Token: 0x0400A330 RID: 41776
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400A331 RID: 41777
	[NonSerialized]
	public Quaternion Quaternion_0;

	// Token: 0x0400A332 RID: 41778
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A333 RID: 41779
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400A334 RID: 41780
	[NonSerialized]
	public ItemAddress ItemAddress_0;

	// Token: 0x0400A335 RID: 41781
	[NonSerialized]
	public IPlayer Iplayer_0;

	// Token: 0x0400A336 RID: 41782
	[NonSerialized]
	public IEnumerator Ienumerator_0;
}

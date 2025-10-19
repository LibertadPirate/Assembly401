using System;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200020C RID: 524
[Serializable]
public class AILootPoint : IAICorePointLink
{
	// Token: 0x17000337 RID: 823
	// (get) Token: 0x06000C6C RID: 3180 RVA: 0x0017DDAB File Offset: 0x0017BFAB
	public string LootableContainerId
	{
		get
		{
			return this._lootableContainerId;
		}
	}

	// Token: 0x17000338 RID: 824
	// (get) Token: 0x06000C6D RID: 3181 RVA: 0x0017DDB3 File Offset: 0x0017BFB3
	public string LootSpawnId
	{
		get
		{
			return this._lootSpawnId;
		}
	}

	// Token: 0x17000339 RID: 825
	// (get) Token: 0x06000C6E RID: 3182 RVA: 0x0017DDBB File Offset: 0x0017BFBB
	public AICorePoint CorePointInGame
	{
		get
		{
			return this.Core;
		}
	}

	// Token: 0x1700033A RID: 826
	// (get) Token: 0x06000C6F RID: 3183 RVA: 0x0017DDC3 File Offset: 0x0017BFC3
	public Vector3 Position
	{
		get
		{
			return this._pos;
		}
	}

	// Token: 0x1700033B RID: 827
	// (get) Token: 0x06000C70 RID: 3184 RVA: 0x0017DDCB File Offset: 0x0017BFCB
	public Item SpawnedItem
	{
		get
		{
			return this.SpawnedItem_1;
		}
	}

	// Token: 0x1700033C RID: 828
	// (get) Token: 0x06000C71 RID: 3185 RVA: 0x0017DDD3 File Offset: 0x0017BFD3
	public EAiLootPointType Type
	{
		get
		{
			LootableContainer lootableContainer = this.LootableContainer;
			bool flag;
			if (lootableContainer == null)
			{
				flag = (null != null);
			}
			else
			{
				TraderControllerClass itemOwner = lootableContainer.ItemOwner;
				flag = (((itemOwner != null) ? itemOwner.RootItem : null) != null);
			}
			if (flag)
			{
				return EAiLootPointType.Container;
			}
			if (this.SpawnedItem == null)
			{
				return EAiLootPointType.Empty;
			}
			return EAiLootPointType.Item;
		}
	}

	// Token: 0x06000C72 RID: 3186 RVA: 0x0029958C File Offset: 0x0029778C
	public AILootPoint(int id, Vector3 stayPoint, Vector3 lookPoint, LootableContainer lootable, AICorePoint core)
	{
		this.Id = id;
		this._pos = stayPoint;
		this.LookPoint = lookPoint;
		this._lootableContainerId = lootable.Id;
		this._lootSpawnId = null;
		this.Core = core;
		this._coreId = this.Core.Id;
	}

	// Token: 0x06000C73 RID: 3187 RVA: 0x002995E4 File Offset: 0x002977E4
	public AILootPoint(int id, Vector3 stayPoint, Vector3 lookPoint, LootPoint lootable, AICorePoint core)
	{
		this.Id = id;
		this._pos = stayPoint;
		this.LookPoint = lookPoint;
		this._lootableContainerId = null;
		this._lootSpawnId = lootable.Id;
		this.Core = core;
		this._coreId = this.Core.Id;
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x0017DE02 File Offset: 0x0017C002
	public void RestoreLoot(LootItemPositionClass item)
	{
		this.SpawnedItem_1 = item.Item;
	}

	// Token: 0x06000C75 RID: 3189 RVA: 0x0017DE10 File Offset: 0x0017C010
	public void RestoreContainer(LootableContainer container)
	{
		this.LootableContainer = container;
	}

	// Token: 0x06000C76 RID: 3190 RVA: 0x0017DE19 File Offset: 0x0017C019
	public void Restore(AICorePointHolder coresHolder)
	{
		this.Core = coresHolder.GetCorePoint(this._coreId);
	}

	// Token: 0x06000C77 RID: 3191 RVA: 0x0029963C File Offset: 0x0029783C
	public void DrawGizmos(int index)
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawWireSphere(this._pos, 0.1f);
		Vector3 vector = this._pos + Vector3.up * (1f + 0.004f * (float)index);
		Gizmos.DrawWireSphere(vector, 0.1f);
		Gizmos.DrawLine(vector, this.LookPoint);
		Gizmos.DrawLine(vector, this._pos);
		Gizmos.DrawWireSphere(this.LookPoint, 0.1f);
	}

	// Token: 0x06000C78 RID: 3192 RVA: 0x0017DE2D File Offset: 0x0017C02D
	public bool Empty()
	{
		return this.LootableContainer == null && this.SpawnedItem_1 == null;
	}

	// Token: 0x06000C79 RID: 3193 RVA: 0x0017DE48 File Offset: 0x0017C048
	public bool IsFree(int idBot)
	{
		if (!this.IsLocked)
		{
			return true;
		}
		if (idBot == this.LockerId)
		{
			return true;
		}
		if (this.LockedUntile < Time.time)
		{
			this.IsLocked = false;
			return true;
		}
		return false;
	}

	// Token: 0x06000C7A RID: 3194 RVA: 0x0017DE76 File Offset: 0x0017C076
	public void LockFor(int ownerId, float period)
	{
		this.LockerId = ownerId;
		this.LockedUntile = Time.time + period;
		this.IsLocked = true;
	}

	// Token: 0x06000C7B RID: 3195 RVA: 0x0017DE93 File Offset: 0x0017C093
	public void DisposeSpawnedItem()
	{
		this.SpawnedItem_1 = null;
	}

	// Token: 0x04000ADE RID: 2782
	[SerializeField]
	public Vector3 _pos;

	// Token: 0x04000ADF RID: 2783
	[NonSerialized]
	public AICorePoint Core;

	// Token: 0x04000AE0 RID: 2784
	[SerializeField]
	public int _coreId;

	// Token: 0x04000AE1 RID: 2785
	public LootableContainer LootableContainer;

	// Token: 0x04000AE2 RID: 2786
	[SerializeField]
	public string _lootableContainerId;

	// Token: 0x04000AE3 RID: 2787
	[SerializeField]
	public string _lootSpawnId;

	// Token: 0x04000AE4 RID: 2788
	public LootPoint LootSpawn;

	// Token: 0x04000AE5 RID: 2789
	[SerializeField]
	public Vector3 LookPoint;

	// Token: 0x04000AE6 RID: 2790
	public int Id;

	// Token: 0x04000AE7 RID: 2791
	[NonSerialized]
	public float LockedUntile;

	// Token: 0x04000AE8 RID: 2792
	[NonSerialized]
	public bool IsLocked;

	// Token: 0x04000AE9 RID: 2793
	[NonSerialized]
	public int LockerId;

	// Token: 0x04000AEA RID: 2794
	public int ClusterId;

	// Token: 0x04000AEB RID: 2795
	[NonSerialized]
	public Item SpawnedItem_1;
}

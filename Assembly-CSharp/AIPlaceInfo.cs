using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using UnityEngine;

// Token: 0x020004E2 RID: 1250
[RequireComponent(typeof(BoxCollider))]
public class AIPlaceInfo : MonoBehaviour, IPhysicsTrigger
{
	// Token: 0x14000069 RID: 105
	// (add) Token: 0x06002993 RID: 10643 RVA: 0x0031D18C File Offset: 0x0031B38C
	// (remove) Token: 0x06002994 RID: 10644 RVA: 0x0031D1C4 File Offset: 0x0031B3C4
	public event Action<Player> OnPlayerEnter;

	// Token: 0x1400006A RID: 106
	// (add) Token: 0x06002995 RID: 10645 RVA: 0x0031D1FC File Offset: 0x0031B3FC
	// (remove) Token: 0x06002996 RID: 10646 RVA: 0x0031D234 File Offset: 0x0031B434
	public event Action<Player> OnPlayerExit;

	// Token: 0x17000717 RID: 1815
	// (get) Token: 0x06002997 RID: 10647 RVA: 0x0019230D File Offset: 0x0019050D
	public string Description { get; } = "AIPlaceInfo";

	// Token: 0x06002998 RID: 10648 RVA: 0x0031D26C File Offset: 0x0031B46C
	public void Awake()
	{
		base.gameObject.layer = LayerMaskClass.TriggersLayer;
		this.Collider = base.GetComponent<BoxCollider>();
		if (this.Collider == null)
		{
			Debug.LogError("collider not found", base.gameObject);
			this.IsOnTrigger = false;
			return;
		}
		if (!this.Collider.enabled)
		{
			this.IsOnTrigger = false;
		}
	}

	// Token: 0x06002999 RID: 10649 RVA: 0x0031D2D4 File Offset: 0x0031B4D4
	public List<ThrowGrenadePlace> CheckAllStart()
	{
		List<ThrowGrenadePlace> list = new List<ThrowGrenadePlace>();
		for (int i = 0; i < this.GrenadePlaces.Length; i++)
		{
			ThrowGrenadePlace throwGrenadePlace = this.GrenadePlaces[i];
			this.Refresh();
			if (!throwGrenadePlace.IsValid(this.Id, true))
			{
				list.Add(throwGrenadePlace);
			}
		}
		return list;
	}

	// Token: 0x0600299A RID: 10650 RVA: 0x00192315 File Offset: 0x00190515
	public int GetCount(Func<Player, bool> isGood)
	{
		return this._playersInside.Count(isGood);
	}

	// Token: 0x0600299B RID: 10651 RVA: 0x00192323 File Offset: 0x00190523
	public int GetCount()
	{
		return this._playersInside.Count<Player>();
	}

	// Token: 0x0600299C RID: 10652 RVA: 0x00192330 File Offset: 0x00190530
	public IEnumerator<int> CheckAllPoints(bool shallRepeat)
	{
		AIPlaceInfo.Class293 @class = new AIPlaceInfo.Class293(0);
		@class.aiplaceInfo_0 = this;
		@class.shallRepeat = shallRepeat;
		return @class;
	}

	// Token: 0x0600299D RID: 10653 RVA: 0x0031D320 File Offset: 0x0031B520
	public void OnDrawGizmosSelected()
	{
		if (this.GrenadePlaces != null)
		{
			for (int i = 0; i < this.GrenadePlaces.Length; i++)
			{
				ThrowGrenadePlace throwGrenadePlace = this.GrenadePlaces[i];
				if (throwGrenadePlace != null)
				{
					throwGrenadePlace.DrawGizmos();
				}
			}
		}
	}

	// Token: 0x0600299E RID: 10654 RVA: 0x0031D360 File Offset: 0x0031B560
	public void Refresh()
	{
		ThrowGrenadePlace[] componentsInChildren = base.GetComponentsInChildren<ThrowGrenadePlace>();
		this.GrenadePlaces = componentsInChildren.ToArray<ThrowGrenadePlace>();
	}

	// Token: 0x0600299F RID: 10655 RVA: 0x0031D380 File Offset: 0x0031B580
	public void Init(IEnumerable<Door> allDoors, BotsController botsController)
	{
		if (this._isInited)
		{
			return;
		}
		this._isInited = true;
		this._botsController = botsController;
		ThrowGrenadePlace[] grenadePlaces = this.GrenadePlaces;
		for (int i = 0; i < grenadePlaces.Length; i++)
		{
			grenadePlaces[i].Init(allDoors);
		}
		if (this.InfoLogicAllEnemy != null)
		{
			this.InfoLogicAllEnemy.Init(this, botsController);
		}
	}

	// Token: 0x060029A0 RID: 10656 RVA: 0x00192346 File Offset: 0x00190546
	public virtual void OnEnterPlace(Player player)
	{
		this._playersInside.Add(player);
		Action<Player> onPlayerEnter = this.OnPlayerEnter;
		if (onPlayerEnter == null)
		{
			return;
		}
		onPlayerEnter(player);
	}

	// Token: 0x060029A1 RID: 10657 RVA: 0x00192366 File Offset: 0x00190566
	public virtual void OnLeavePlace(Player player)
	{
		this._playersInside.Remove(player);
		Action<Player> onPlayerExit = this.OnPlayerExit;
		if (onPlayerExit == null)
		{
			return;
		}
		onPlayerExit(player);
	}

	// Token: 0x060029A2 RID: 10658 RVA: 0x0031D3E0 File Offset: 0x0031B5E0
	public void OnTriggerExit(Collider col)
	{
		if (!this.IsOnTrigger)
		{
			return;
		}
		Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
		if (playerByCollider == null)
		{
			return;
		}
		if (playerByCollider.AIData == null)
		{
			return;
		}
		playerByCollider.AIData.LeavePlace(this);
		this.OnLeavePlace(playerByCollider);
	}

	// Token: 0x060029A3 RID: 10659 RVA: 0x0031D428 File Offset: 0x0031B628
	public void OnTriggerEnter(Collider col)
	{
		if (!this.IsOnTrigger)
		{
			return;
		}
		Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(col);
		if (playerByCollider == null)
		{
			return;
		}
		if (playerByCollider.AIData == null)
		{
			return;
		}
		playerByCollider.AIData.AddPlaceInfo(this);
		this.OnEnterPlace(playerByCollider);
	}

	// Token: 0x060029A4 RID: 10660 RVA: 0x00192386 File Offset: 0x00190586
	public void OnDestroy()
	{
		if (this.InfoLogicAllEnemy != null)
		{
			this.InfoLogicAllEnemy.Dispose();
		}
		this.OnPlayerEnter = null;
		this.OnPlayerExit = null;
	}

	// Token: 0x060029A5 RID: 10661 RVA: 0x001923AF File Offset: 0x001905AF
	public virtual void EditorCheck()
	{
		if (this.InfoLogicAllEnemy != null)
		{
			this.InfoLogicAllEnemy.EditorCheck();
		}
	}

	// Token: 0x17000718 RID: 1816
	// (get) Token: 0x060029A7 RID: 10663 RVA: 0x001923F6 File Offset: 0x001905F6
	// (set) Token: 0x060029A8 RID: 10664 RVA: 0x001923FE File Offset: 0x001905FE
	public bool enabled
	{
		get
		{
			return base.enabled;
		}
		set
		{
			base.enabled = value;
		}
	}

	// Token: 0x0400212E RID: 8494
	public int AreaId;

	// Token: 0x0400212F RID: 8495
	public string Id;

	// Token: 0x04002130 RID: 8496
	public ThrowGrenadePlace[] GrenadePlaces;

	// Token: 0x04002131 RID: 8497
	public BoxCollider Collider;

	// Token: 0x04002132 RID: 8498
	public bool IsOnTrigger = true;

	// Token: 0x04002133 RID: 8499
	public bool BlockGrenade;

	// Token: 0x04002134 RID: 8500
	public bool IsDark;

	// Token: 0x04002135 RID: 8501
	public bool IsMute;

	// Token: 0x04002136 RID: 8502
	public bool IsInside;

	// Token: 0x04002137 RID: 8503
	public bool AtrZone;

	// Token: 0x04002138 RID: 8504
	private bool _isInited;

	// Token: 0x04002139 RID: 8505
	private readonly HashSet<Player> _playersInside = new HashSet<Player>();

	// Token: 0x0400213C RID: 8508
	public AIPlaceInfoLogic InfoLogicAllEnemy;

	// Token: 0x0400213D RID: 8509
	public ECoverPointSpecial CoversSpecial;

	// Token: 0x0400213E RID: 8510
	private BotsController _botsController;

	// Token: 0x04002140 RID: 8512
	public bool UseAsCoverGroupId = true;
}

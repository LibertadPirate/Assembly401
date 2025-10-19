using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000508 RID: 1288
[Serializable]
public class ServerRoomColliderArea : MonoBehaviour, IPhysicsTriggerWithStay, IPhysicsTrigger
{
	// Token: 0x17000741 RID: 1857
	// (get) Token: 0x06002A9D RID: 10909 RVA: 0x0019302E File Offset: 0x0019122E
	public BoxCollider AreaCollider
	{
		get
		{
			return this.areaCollider;
		}
	}

	// Token: 0x17000742 RID: 1858
	// (get) Token: 0x06002A9E RID: 10910 RVA: 0x00193036 File Offset: 0x00191236
	public virtual string Description { get; } = "ServerRoomColliderArea";

	// Token: 0x1400006B RID: 107
	// (add) Token: 0x06002A9F RID: 10911 RVA: 0x00321468 File Offset: 0x0031F668
	// (remove) Token: 0x06002AA0 RID: 10912 RVA: 0x003214A0 File Offset: 0x0031F6A0
	public event EventHandler<GEventArgs0> OnTriggerArea;

	// Token: 0x06002AA1 RID: 10913 RVA: 0x0019303E File Offset: 0x0019123E
	public void Awake()
	{
		base.gameObject.layer = LayerMaskClass.TriggersLayer;
		if (this.areaCollider == null)
		{
			this.areaCollider = base.gameObject.GetComponent<BoxCollider>();
		}
	}

	// Token: 0x06002AA2 RID: 10914 RVA: 0x003214D8 File Offset: 0x0031F6D8
	public void OnTriggerEnter(Collider coll)
	{
		IPlayerOwner alivePlayerBridgeByCollider = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByCollider(coll);
		IPlayer player = (alivePlayerBridgeByCollider != null) ? alivePlayerBridgeByCollider.iPlayer : null;
		if (player == null)
		{
			return;
		}
		this._playersColliders[coll] = player;
	}

	// Token: 0x06002AA3 RID: 10915 RVA: 0x00321510 File Offset: 0x0031F710
	public void OnTriggerStay(Collider coll, Collider triggerCollider)
	{
		IPlayer player;
		if (!this._playersColliders.TryGetValue(coll, out player))
		{
			return;
		}
		Vector3 point = player.PlayerColliderPointOnCenterAxis(0.5f);
		int num;
		if (this._playersTriggerCounter.TryGetValue(player.Id, out num))
		{
			if (num > 0 || (this._validatePlayerCenterInside && !GClass369.PointInOABB(point, this.areaCollider)))
			{
				return;
			}
			if (num == 0)
			{
				this.method_0(player);
				Dictionary<int, int> playersTriggerCounter = this._playersTriggerCounter;
				int id = player.Id;
				int num2 = playersTriggerCounter[id];
				playersTriggerCounter[id] = num2 + 1;
				return;
			}
		}
		else
		{
			if (this._validatePlayerCenterInside && !GClass369.PointInOABB(point, this.areaCollider))
			{
				return;
			}
			this._playersTriggerCounter.Add(player.Id, 1);
			this.method_0(player);
		}
	}

	// Token: 0x06002AA4 RID: 10916 RVA: 0x003215C8 File Offset: 0x0031F7C8
	public void OnTriggerExit(Collider coll)
	{
		IPlayerOwner alivePlayerBridgeByCollider = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByCollider(coll);
		IPlayer player = (alivePlayerBridgeByCollider != null) ? alivePlayerBridgeByCollider.iPlayer : null;
		if (player == null)
		{
			return;
		}
		int id = player.Id;
		int num;
		if (this._playersTriggerCounter.TryGetValue(id, out num))
		{
			num--;
			this._playersTriggerCounter[id] = num;
			if (num == 0)
			{
				this.method_1(player);
				this._playersTriggerCounter.Remove(id);
				this._playersColliders.Remove(coll);
			}
		}
	}

	// Token: 0x06002AA5 RID: 10917 RVA: 0x00321640 File Offset: 0x0031F840
	public void method_0(IPlayer player)
	{
		GEventArgs0 e = new GEventArgs0
		{
			TriggerEventType = GEventArgs0.ETriggerEventType.TriggerEnter,
			Player = player
		};
		EventHandler<GEventArgs0> onTriggerArea = this.OnTriggerArea;
		if (onTriggerArea == null)
		{
			return;
		}
		onTriggerArea(this, e);
	}

	// Token: 0x06002AA6 RID: 10918 RVA: 0x00321674 File Offset: 0x0031F874
	public void method_1(IPlayer player)
	{
		GEventArgs0 e = new GEventArgs0
		{
			TriggerEventType = GEventArgs0.ETriggerEventType.TriggerExit,
			Player = player
		};
		EventHandler<GEventArgs0> onTriggerArea = this.OnTriggerArea;
		if (onTriggerArea == null)
		{
			return;
		}
		onTriggerArea(this, e);
	}

	// Token: 0x06002AA7 RID: 10919 RVA: 0x0019306E File Offset: 0x0019126E
	public BoxCollider GetCollider()
	{
		if (this.areaCollider == null)
		{
			this.areaCollider = base.gameObject.GetComponent<BoxCollider>();
			return this.areaCollider;
		}
		return this.areaCollider;
	}

	// Token: 0x17000743 RID: 1859
	// (get) Token: 0x06002AA9 RID: 10921 RVA: 0x001930C6 File Offset: 0x001912C6
	// (set) Token: 0x06002AAA RID: 10922 RVA: 0x001930CE File Offset: 0x001912CE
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

	// Token: 0x040021FC RID: 8700
	[SerializeField]
	private BoxCollider areaCollider;

	// Token: 0x040021FD RID: 8701
	[SerializeField]
	private bool _validatePlayerCenterInside = true;

	// Token: 0x040021FE RID: 8702
	private Dictionary<int, int> _playersTriggerCounter = new Dictionary<int, int>();

	// Token: 0x040021FF RID: 8703
	private Dictionary<Collider, IPlayer> _playersColliders = new Dictionary<Collider, IPlayer>();
}

using System;
using System.Collections.Generic;
using Audio.SpatialSystem;
using EFT;
using Unity.AI.Navigation;
using UnityEngine;

// Token: 0x02000507 RID: 1287
public class BaseSpatialRoom : MonoBehaviour, ISpatialRoom
{
	// Token: 0x17000740 RID: 1856
	// (get) Token: 0x06002A92 RID: 10898 RVA: 0x00192F9A File Offset: 0x0019119A
	public short ID
	{
		get
		{
			return this._id;
		}
	}

	// Token: 0x06002A93 RID: 10899 RVA: 0x00192FA2 File Offset: 0x001911A2
	public List<ISpatialPortal> GetPortals()
	{
		return this.list_0;
	}

	// Token: 0x06002A94 RID: 10900 RVA: 0x003211A0 File Offset: 0x0031F3A0
	public void Init()
	{
		foreach (ServerRoomColliderArea serverRoomColliderArea in this.Areas)
		{
			serverRoomColliderArea.OnTriggerArea += this.method_0;
		}
	}

	// Token: 0x06002A95 RID: 10901 RVA: 0x00192FAA File Offset: 0x001911AA
	public void AddPortal(ServerSpatialPortal serverSpatialPortal)
	{
		this.list_0.Add(serverSpatialPortal);
	}

	// Token: 0x06002A96 RID: 10902 RVA: 0x00192FB8 File Offset: 0x001911B8
	public void SetId(short servRoomId)
	{
		this._id = servRoomId;
	}

	// Token: 0x06002A97 RID: 10903 RVA: 0x00321200 File Offset: 0x0031F400
	public void method_0(object sender, GEventArgs0 e)
	{
		if (!MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			return;
		}
		IPlayer player = e.Player;
		if (player != null && player.HealthController.IsAlive)
		{
			int id = player.Id;
			if (e.TriggerEventType == GEventArgs0.ETriggerEventType.TriggerEnter)
			{
				uint num;
				if (this.dictionary_0.TryGetValue(id, out num))
				{
					if (num == 0U)
					{
						player.AIData.roomLogicLogic.AddRoom(this);
					}
					Dictionary<int, uint> dictionary = this.dictionary_0;
					int key = id;
					uint num2 = dictionary[key];
					dictionary[key] = num2 + 1U;
				}
				else
				{
					this.dictionary_0.Add(id, 1U);
					player.AIData.roomLogicLogic.AddRoom(this);
				}
			}
			uint num3;
			if (e.TriggerEventType == GEventArgs0.ETriggerEventType.TriggerExit && this.dictionary_0.TryGetValue(id, out num3))
			{
				num3 -= 1U;
				this.dictionary_0[id] = num3;
				if (num3 == 0U)
				{
					player.AIData.roomLogicLogic.RemoveRoom(this);
					this.dictionary_0.Remove(id);
				}
			}
			return;
		}
	}

	// Token: 0x06002A98 RID: 10904 RVA: 0x00192FC1 File Offset: 0x001911C1
	public void SetPosition(Transform transformPosition)
	{
		base.transform.position = transformPosition.position;
		base.transform.rotation = transformPosition.rotation;
		base.transform.localScale = transformPosition.localScale;
	}

	// Token: 0x06002A99 RID: 10905 RVA: 0x003212F0 File Offset: 0x0031F4F0
	public void AddColliders(List<AudioTriggerArea> roomColliders)
	{
		foreach (AudioTriggerArea audioTriggerArea in roomColliders)
		{
			GameObject gameObject = new GameObject(audioTriggerArea.name);
			gameObject.transform.SetParent(base.transform);
			BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
			ServerRoomColliderArea serverRoomColliderArea = gameObject.AddComponent<ServerRoomColliderArea>();
			gameObject.AddComponent<NavMeshModifier>().ignoreFromBuild = true;
			this.Areas.Add(serverRoomColliderArea);
			serverRoomColliderArea.GetCollider();
			boxCollider.center = audioTriggerArea.AreaCollider.center;
			boxCollider.size = audioTriggerArea.AreaCollider.size;
			boxCollider.transform.localPosition = audioTriggerArea.transform.localPosition;
			boxCollider.transform.localRotation = audioTriggerArea.transform.localRotation;
			boxCollider.transform.localScale = audioTriggerArea.transform.localScale;
			boxCollider.gameObject.layer = LayerMaskClass.TriggersLayer;
			boxCollider.isTrigger = true;
		}
	}

	// Token: 0x06002A9A RID: 10906 RVA: 0x00192FF6 File Offset: 0x001911F6
	public void OnDestroy()
	{
		this.method_1();
	}

	// Token: 0x06002A9B RID: 10907 RVA: 0x00321408 File Offset: 0x0031F608
	public void method_1()
	{
		foreach (ServerRoomColliderArea serverRoomColliderArea in this.Areas)
		{
			serverRoomColliderArea.OnTriggerArea -= this.method_0;
		}
	}

	// Token: 0x040021F8 RID: 8696
	public List<ServerRoomColliderArea> Areas = new List<ServerRoomColliderArea>();

	// Token: 0x040021F9 RID: 8697
	private readonly Dictionary<int, uint> dictionary_0 = new Dictionary<int, uint>();

	// Token: 0x040021FA RID: 8698
	[SerializeField]
	private short _id = -1;

	// Token: 0x040021FB RID: 8699
	private List<ISpatialPortal> list_0 = new List<ISpatialPortal>();
}

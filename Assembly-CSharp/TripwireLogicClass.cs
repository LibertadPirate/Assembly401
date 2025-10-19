using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x020015AC RID: 5548
public class TripwireLogicClass : ISynchronizableObject
{
	// Token: 0x17001AD9 RID: 6873
	// (get) Token: 0x0600AF50 RID: 44880 RVA: 0x001EC952 File Offset: 0x001EAB52
	public GInterface278 GInterface278_0
	{
		get
		{
			return Singleton<GameWorld>.Instance;
		}
	}

	// Token: 0x17001ADA RID: 6874
	// (get) Token: 0x0600AF51 RID: 44881 RVA: 0x001EC959 File Offset: 0x001EAB59
	// (set) Token: 0x0600AF52 RID: 44882 RVA: 0x001EC961 File Offset: 0x001EAB61
	public ETripwireState? Nullable_0 { get; set; }

	// Token: 0x17001ADB RID: 6875
	// (get) Token: 0x0600AF53 RID: 44883 RVA: 0x001EC96A File Offset: 0x001EAB6A
	public Transform Transform_0
	{
		get
		{
			return this.TripwireSynchronizableObject_0.transform;
		}
	}

	// Token: 0x17001ADC RID: 6876
	// (get) Token: 0x0600AF54 RID: 44884 RVA: 0x001EC977 File Offset: 0x001EAB77
	public Rigidbody Rigidbody_0
	{
		get
		{
			return this.TripwireSynchronizableObject_0.GetComponent<Rigidbody>();
		}
	}

	// Token: 0x0600AF55 RID: 44885 RVA: 0x001EC984 File Offset: 0x001EAB84
	public void SetSyncObject(SynchronizableObject syncObject)
	{
		this.TripwireSynchronizableObject_0 = (syncObject as TripwireSynchronizableObject);
		this.SynchronizableObjectType_0 = syncObject.Type;
	}

	// Token: 0x0600AF56 RID: 44886 RVA: 0x0050F754 File Offset: 0x0050D954
	public void Init(int objectId, Vector3 position, Vector3 rotation)
	{
		this.TripwireSynchronizableObject_0.gameObject.SetActive(true);
		this.TripwireSynchronizableObject_0.ObjectId = objectId;
		this.Transform_0.position = position;
		this.Transform_0.rotation = Quaternion.Euler(rotation);
		this.TripwireSynchronizableObject_0.IsInited = true;
		this.TripwireSynchronizableObject_0.IsActive = true;
		this.TripwireSynchronizableObject_0.IsStatic = true;
		EFTPhysicsClass.GClass745.SupportRigidbody(this.Rigidbody_0, 1f, null);
		this.Rigidbody_0.useGravity = false;
	}

	// Token: 0x0600AF57 RID: 44887 RVA: 0x001EC99E File Offset: 0x001EAB9E
	public void InitStaticObject()
	{
	}

	// Token: 0x0600AF58 RID: 44888 RVA: 0x001EC9A0 File Offset: 0x001EABA0
	public void ManualUpdate(float deltaTime)
	{
	}

	// Token: 0x0600AF59 RID: 44889 RVA: 0x0050F7DC File Offset: 0x0050D9DC
	public void UpdateSyncObjectData(ref AirplaneDataPacketStruct packet)
	{
		if (this.TripwireSynchronizableObject_0.ObjectId != packet.ObjectId)
		{
			Debug.LogError(string.Format("Error! Try to update object with id {0} by packet with object Id {1}", this.TripwireSynchronizableObject_0.ObjectId, packet.ObjectId));
			return;
		}
		this.Transform_0.position = packet.Position;
		this.Transform_0.rotation = Quaternion.Euler(packet.Rotation);
		this.TripwireSynchronizableObject_0.IsActive = packet.IsActive;
		GStruct45 tripwireDataPacket = packet.PacketData.TripwireDataPacket;
		ETripwireState? nullable_ = this.Nullable_0;
		ETripwireState state = tripwireDataPacket.State;
		if (nullable_.GetValueOrDefault() == state & nullable_ != null)
		{
			return;
		}
		switch (tripwireDataPacket.State)
		{
		case ETripwireState.Wait:
			this.method_0(tripwireDataPacket.GrenadeItemId, tripwireDataPacket.GrenadeTemplateId, tripwireDataPacket.PlayerId, tripwireDataPacket.FromPosition, tripwireDataPacket.ToPosition);
			break;
		case ETripwireState.Active:
			this.TripwireSynchronizableObject_0.SetGrenadeState(true);
			break;
		case ETripwireState.Exploding:
			this.TripwireSynchronizableObject_0.StartExplosion();
			break;
		case ETripwireState.Inert:
			this.TripwireSynchronizableObject_0.DisableTripwire();
			break;
		}
		this.Nullable_0 = new ETripwireState?(tripwireDataPacket.State);
	}

	// Token: 0x0600AF5A RID: 44890 RVA: 0x0050F910 File Offset: 0x0050DB10
	public void method_0(string itemId, string templateId, string profileId, Vector3 fromPosition, Vector3 toPosition)
	{
		ThrowWeapItemClass throwWeapItemClass = Singleton<ItemFactoryClass>.Instance.CreateItem(itemId, templateId, null) as ThrowWeapItemClass;
		if (throwWeapItemClass == null)
		{
			Debug.LogError("Item with id " + itemId + " is not throw weapon");
			return;
		}
		this.TripwireSynchronizableObject_0.SetupGrenade(throwWeapItemClass, profileId, fromPosition, toPosition);
	}

	// Token: 0x0600AF5B RID: 44891 RVA: 0x001EC9A2 File Offset: 0x001EABA2
	public void TriggerTripwire()
	{
		this.TripwireSynchronizableObject_0.SetGrenadeState(true);
	}

	// Token: 0x0600AF5C RID: 44892 RVA: 0x0050F95C File Offset: 0x0050DB5C
	public void CollisionEnter(Collider colliderComponent)
	{
		if (this.TripwireSynchronizableObject_0.TripwireState == ETripwireState.None)
		{
			return;
		}
		if (colliderComponent.isTrigger)
		{
			return;
		}
		int layer = colliderComponent.gameObject.layer;
		if (!GClass1458.Contains(LayerMaskClass.TripwireCheckLayerMask, layer))
		{
			return;
		}
		Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(colliderComponent);
		if (playerByCollider != null && playerByCollider.IsAI && GClass856.IsTrue100(playerByCollider.AIData.BotOwner.Settings.FileSettings.Mind.CHANCE_TO_IGNORE_TRIPWIRE))
		{
			return;
		}
		this.GInterface278_0.TriggerTripwire(this.TripwireSynchronizableObject_0);
	}

	// Token: 0x0600AF5D RID: 44893 RVA: 0x001EC9B0 File Offset: 0x001EABB0
	public void TakeFromPool()
	{
		this.TripwireSynchronizableObject_0.gameObject.SetActive(true);
		this.TripwireSynchronizableObject_0.IsActive = true;
	}

	// Token: 0x0600AF5E RID: 44894 RVA: 0x0050F9F0 File Offset: 0x0050DBF0
	public void ReturnToPool()
	{
		this.TripwireSynchronizableObject_0.ObjectId = 0;
		this.TripwireSynchronizableObject_0.IsActive = false;
		this.TripwireSynchronizableObject_0.IsInited = false;
		this.TripwireSynchronizableObject_0.IsStatic = false;
		this.TripwireSynchronizableObject_0.gameObject.SetActive(false);
		this.TripwireSynchronizableObject_0.Reset();
		this.Nullable_0 = null;
		EFTPhysicsClass.GClass745.SupportRigidbody(this.Rigidbody_0, 1f, null);
	}

	// Token: 0x04008E16 RID: 36374
	[NonSerialized]
	public TripwireSynchronizableObject TripwireSynchronizableObject_0;

	// Token: 0x04008E17 RID: 36375
	[NonSerialized]
	public SynchronizableObjectType SynchronizableObjectType_0;

	// Token: 0x04008E18 RID: 36376
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008E19 RID: 36377
	[CompilerGenerated]
	[NonSerialized]
	public ETripwireState? Nullable_0_1;
}

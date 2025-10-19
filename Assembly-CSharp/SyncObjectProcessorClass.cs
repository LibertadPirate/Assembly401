using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT;
using EFT.AssetsManager;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x020015B2 RID: 5554
public class SyncObjectProcessorClass : IDisposable
{
	// Token: 0x0600AF7E RID: 44926 RVA: 0x0050FC80 File Offset: 0x0050DE80
	public static ISynchronizableObject GetSyncObjectStrategyByType(SynchronizableObjectType type)
	{
		if (type == SynchronizableObjectType.Tripwire)
		{
			return new TripwireLogicClass();
		}
		if (Singleton<AbstractGame>.Instance.GameType == EGameType.Offline)
		{
			if (type == SynchronizableObjectType.AirDrop)
			{
				return new AirdropLogicClass(true);
			}
			if (type != SynchronizableObjectType.AirPlane)
			{
				throw new ArgumentOutOfRangeException();
			}
			return new AirplaneLogicClass(true);
		}
		else
		{
			if (type == SynchronizableObjectType.AirDrop)
			{
				return new AirdropLogicClass(false);
			}
			if (type != SynchronizableObjectType.AirPlane)
			{
				throw new ArgumentOutOfRangeException();
			}
			return new AirplaneLogicClass(false);
		}
	}

	// Token: 0x17001ADF RID: 6879
	// (get) Token: 0x0600AF7F RID: 44927 RVA: 0x001ECA78 File Offset: 0x001EAC78
	public LevelPhysicsSettings Settings
	{
		get
		{
			if (this.LevelPhysicsSettings_0 == null)
			{
				this.LevelPhysicsSettings_0 = GClass870.FindUnityObjectOfType<LevelPhysicsSettings>();
			}
			return this.LevelPhysicsSettings_0;
		}
	}

	// Token: 0x17001AE0 RID: 6880
	// (get) Token: 0x0600AF80 RID: 44928 RVA: 0x001ECA99 File Offset: 0x001EAC99
	public byte TakeSynchronizedObjectId
	{
		get
		{
			this.Byte_0 += 1;
			if (this.Byte_0 == 255)
			{
				this.Byte_0 = 0;
				Debug.LogError("Reached Max value of unique identificator. Now objects may be not working correctly");
			}
			return this.Byte_0;
		}
	}

	// Token: 0x0600AF81 RID: 44929 RVA: 0x001ECACE File Offset: 0x001EACCE
	public IEnumerable<SynchronizableObject> GetSynchronizableObjects()
	{
		SyncObjectProcessorClass.Class2124 @class = new SyncObjectProcessorClass.Class2124(-2);
		@class.SyncObjectProcessorClass = this;
		return @class;
	}

	// Token: 0x0600AF82 RID: 44930 RVA: 0x001ECADE File Offset: 0x001EACDE
	public void method_0(AirdropManagerAbstractClass airdropManager, GInterface279 data = null)
	{
		this.Byte_0 = 0;
		this.LevelPhysicsSettings_0 = GClass870.FindUnityObjectOfType<LevelPhysicsSettings>();
		this.AirdropManager = airdropManager;
		this.TripwireManager = new GClass2649(Singleton<GameWorld>.Instance);
		this.Ginterface279_0 = data;
	}

	// Token: 0x0600AF83 RID: 44931 RVA: 0x0050FCD8 File Offset: 0x0050DED8
	public void WriteSyncObjects(ref GStruct164 packet)
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			SynchronizableObject synchronizableObject = this.List_0[i];
			if (synchronizableObject.IsInited)
			{
				AirplaneDataPacketStruct item = default(AirplaneDataPacketStruct);
				synchronizableObject.UpdateSyncObjectData(ref item);
				packet.SynchronizableObjectPackets.Add(item);
			}
		}
		this.RemoveNonActiveAndStaticObjects();
	}

	// Token: 0x0600AF84 RID: 44932 RVA: 0x0050FD34 File Offset: 0x0050DF34
	public void ManualUpdate(float deltaTime)
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			if (this.List_0[i].IsInited)
			{
				this.List_0[i].ManualUpdate(deltaTime);
			}
		}
	}

	// Token: 0x0600AF85 RID: 44933 RVA: 0x001ECB10 File Offset: 0x001EAD10
	public void InitStaticObject(SynchronizableObject synchronizableObject)
	{
		synchronizableObject.InitStaticObject();
		this.List_0.Remove(synchronizableObject);
		this.List_1.Add(synchronizableObject);
		synchronizableObject.OnUpdateRequired += this.method_1;
	}

	// Token: 0x0600AF86 RID: 44934 RVA: 0x001ECB43 File Offset: 0x001EAD43
	public void InitSyncObject(SynchronizableObject syncObject, Vector3 position, Vector3 rotation, int objectId = -1)
	{
		if (objectId == -1)
		{
			objectId = (int)this.TakeSynchronizedObjectId;
		}
		syncObject.Init(objectId, position, rotation);
		syncObject.OnUpdateRequired += this.method_1;
	}

	// Token: 0x0600AF87 RID: 44935 RVA: 0x0050FD7C File Offset: 0x0050DF7C
	public void RemoveNonActiveAndStaticObjects()
	{
		for (int i = this.List_0.Count - 1; i >= 0; i--)
		{
			SynchronizableObject synchronizableObject = this.List_0[i];
			if (synchronizableObject.IsStatic)
			{
				this.List_0.Remove(synchronizableObject);
				this.List_1.Add(synchronizableObject);
			}
		}
		List<SynchronizableObject> list = this.GetSynchronizableObjects().ToList<SynchronizableObject>();
		for (int j = 0; j < list.Count; j++)
		{
			SynchronizableObject synchronizableObject2 = list[j];
			if (!synchronizableObject2.IsActive)
			{
				this.List_1.Remove(synchronizableObject2);
				this.List_0.Remove(synchronizableObject2);
				synchronizableObject2.OnUpdateRequired -= this.method_1;
				this.ReturnToPool(synchronizableObject2);
			}
		}
	}

	// Token: 0x0600AF88 RID: 44936 RVA: 0x001ECB70 File Offset: 0x001EAD70
	public void method_1(SynchronizableObject synchronizableObject)
	{
		if (!this.List_1.Contains(synchronizableObject))
		{
			return;
		}
		this.List_0.Add(synchronizableObject);
		this.List_1.Remove(synchronizableObject);
	}

	// Token: 0x0600AF89 RID: 44937 RVA: 0x001ECB9A File Offset: 0x001EAD9A
	public SynchronizableObject method_2(AirplaneDataPacketStruct packet)
	{
		return this.TakeFromPool(packet.ObjectType);
	}

	// Token: 0x0600AF8A RID: 44938 RVA: 0x0050FE38 File Offset: 0x0050E038
	public SynchronizableObject TakeFromPool(SynchronizableObjectType type)
	{
		SynchronizableObject synchronizableObject = Singleton<PoolManagerClass>.Instance.CreateFromPool<SynchronizableObject>(ResourceKeyManagerAbstractClass.SynchronizableObjectPath[type]);
		synchronizableObject.SetLogic(SyncObjectProcessorClass.GetSyncObjectStrategyByType(synchronizableObject.Type));
		synchronizableObject.TakeFromPool();
		this.List_0.Add(synchronizableObject);
		return synchronizableObject;
	}

	// Token: 0x0600AF8B RID: 44939 RVA: 0x001ECBA8 File Offset: 0x001EADA8
	public void ReturnToPool(SynchronizableObject synchronizableObject)
	{
		this.List_0.Remove(synchronizableObject);
		synchronizableObject.ReturnToPool();
		AssetPoolObject.ReturnToPool(synchronizableObject.gameObject, true);
	}

	// Token: 0x0600AF8C RID: 44940 RVA: 0x001ECBC9 File Offset: 0x001EADC9
	public void Dispose()
	{
		this.Byte_0 = 0;
		this.List_0.Clear();
		this.List_1.Clear();
		AirdropManagerAbstractClass airdropManager = this.AirdropManager;
		if (airdropManager != null)
		{
			airdropManager.Dispose();
		}
		this.AirdropManager = null;
		this.TripwireManager = null;
	}

	// Token: 0x04008E27 RID: 36391
	[NonSerialized]
	public List<SynchronizableObject> List_0 = new List<SynchronizableObject>();

	// Token: 0x04008E28 RID: 36392
	[NonSerialized]
	public List<SynchronizableObject> List_1 = new List<SynchronizableObject>();

	// Token: 0x04008E29 RID: 36393
	[NonSerialized]
	public LevelPhysicsSettings LevelPhysicsSettings_0;

	// Token: 0x04008E2A RID: 36394
	[NonSerialized]
	public byte Byte_0;

	// Token: 0x04008E2B RID: 36395
	[NonSerialized]
	public GInterface279 Ginterface279_0;

	// Token: 0x04008E2C RID: 36396
	public AirdropManagerAbstractClass AirdropManager;

	// Token: 0x04008E2D RID: 36397
	public GClass2649 TripwireManager;
}

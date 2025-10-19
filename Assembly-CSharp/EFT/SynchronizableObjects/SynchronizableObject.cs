using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.SynchronizableObjects
{
	// Token: 0x020015B1 RID: 5553
	public class SynchronizableObject : SerializedMonoBehaviour
	{
		// Token: 0x17001ADD RID: 6877
		// (get) Token: 0x0600AF6E RID: 44910 RVA: 0x001EC9DF File Offset: 0x001EABDF
		// (set) Token: 0x0600AF6F RID: 44911 RVA: 0x001EC9E7 File Offset: 0x001EABE7
		public ESynchronizableObjectState? ObjectState { get; set; }

		// Token: 0x140002B0 RID: 688
		// (add) Token: 0x0600AF70 RID: 44912 RVA: 0x0050FBC4 File Offset: 0x0050DDC4
		// (remove) Token: 0x0600AF71 RID: 44913 RVA: 0x0050FBFC File Offset: 0x0050DDFC
		public event Action<SynchronizableObject> OnUpdateRequired
		{
			[CompilerGenerated]
			add
			{
				Action<SynchronizableObject> action = this.action_0;
				Action<SynchronizableObject> action2;
				do
				{
					action2 = action;
					Action<SynchronizableObject> value2 = (Action<SynchronizableObject>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<SynchronizableObject>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<SynchronizableObject> action = this.action_0;
				Action<SynchronizableObject> action2;
				do
				{
					action2 = action;
					Action<SynchronizableObject> value2 = (Action<SynchronizableObject>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<SynchronizableObject>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17001ADE RID: 6878
		// (get) Token: 0x0600AF72 RID: 44914 RVA: 0x001EC9F0 File Offset: 0x001EABF0
		public ISynchronizableObject Logic
		{
			get
			{
				return this.iSynchronizableObject;
			}
		}

		// Token: 0x0600AF73 RID: 44915 RVA: 0x001EC9F8 File Offset: 0x001EABF8
		public void Init(int objectId, Vector3 position, Vector3 rotation)
		{
			this.iSynchronizableObject.Init(objectId, position, rotation);
		}

		// Token: 0x0600AF74 RID: 44916 RVA: 0x001ECA08 File Offset: 0x001EAC08
		public void InitStaticObject()
		{
			this.iSynchronizableObject.InitStaticObject();
		}

		// Token: 0x0600AF75 RID: 44917 RVA: 0x001ECA15 File Offset: 0x001EAC15
		public void SetLogic(ISynchronizableObject synchronizableLogic)
		{
			this.iSynchronizableObject = synchronizableLogic;
			this.iSynchronizableObject.SetSyncObject(this);
		}

		// Token: 0x0600AF76 RID: 44918 RVA: 0x001ECA2A File Offset: 0x001EAC2A
		public void UpdateSyncObjectData(ref AirplaneDataPacketStruct packet)
		{
			this.iSynchronizableObject.UpdateSyncObjectData(ref packet);
		}

		// Token: 0x0600AF77 RID: 44919 RVA: 0x001ECA38 File Offset: 0x001EAC38
		public void ManualUpdate(float deltaTime)
		{
			this.iSynchronizableObject.ManualUpdate(deltaTime);
		}

		// Token: 0x0600AF78 RID: 44920 RVA: 0x0050FC34 File Offset: 0x0050DE34
		public virtual void Deserialize(EFTReaderClass reader)
		{
			this.ObjectId = (int)reader.ReadUShort();
			base.transform.position = reader.ReadVector3();
			base.transform.rotation = Quaternion.Euler(reader.ReadVector3());
			this.UniqueId = (int)reader.ReadByte();
		}

		// Token: 0x0600AF79 RID: 44921 RVA: 0x001ECA46 File Offset: 0x001EAC46
		public void CollisionEnter(Collider colliderComponent)
		{
			this.iSynchronizableObject.CollisionEnter(colliderComponent);
		}

		// Token: 0x0600AF7A RID: 44922 RVA: 0x001ECA54 File Offset: 0x001EAC54
		public void TakeFromPool()
		{
			this.iSynchronizableObject.TakeFromPool();
		}

		// Token: 0x0600AF7B RID: 44923 RVA: 0x001ECA61 File Offset: 0x001EAC61
		public void ReturnToPool()
		{
			this.iSynchronizableObject.ReturnToPool();
		}

		// Token: 0x0600AF7C RID: 44924 RVA: 0x001ECA6E File Offset: 0x001EAC6E
		public void UpdateRequired()
		{
		}

		// Token: 0x04008E1E RID: 36382
		private ISynchronizableObject iSynchronizableObject;

		// Token: 0x04008E1F RID: 36383
		public SynchronizableObjectType Type;

		// Token: 0x04008E20 RID: 36384
		public int ObjectId;

		// Token: 0x04008E21 RID: 36385
		public int UniqueId;

		// Token: 0x04008E22 RID: 36386
		public bool IsActive;

		// Token: 0x04008E23 RID: 36387
		public bool IsInited;

		// Token: 0x04008E24 RID: 36388
		public bool IsStatic;

		// Token: 0x04008E25 RID: 36389
		[CompilerGenerated]
		private ESynchronizableObjectState? nullable_0;

		// Token: 0x04008E26 RID: 36390
		[CompilerGenerated]
		private Action<SynchronizableObject> action_0;
	}
}

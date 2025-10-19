using System;
using System.Collections.Generic;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x020015AD RID: 5549
public class SynchronizableObjectLogicProcessorClass : SyncObjectProcessorClass
{
	// Token: 0x0600AF60 RID: 44896 RVA: 0x0050FA6C File Offset: 0x0050DC6C
	public void ProcessSyncObjectPackets(List<AirplaneDataPacketStruct> synchronizableObjectPackets)
	{
		for (int i = 0; i < synchronizableObjectPackets.Count; i++)
		{
			AirplaneDataPacketStruct airplaneDataPacketStruct = synchronizableObjectPackets[i];
			if (!airplaneDataPacketStruct.Develop)
			{
				SynchronizableObject synchronizableObject = this.method_4(airplaneDataPacketStruct.ObjectId);
				if (synchronizableObject != null && !synchronizableObject.IsInited)
				{
					base.InitSyncObject(synchronizableObject, airplaneDataPacketStruct.Position, airplaneDataPacketStruct.Rotation, airplaneDataPacketStruct.ObjectId);
				}
				if (synchronizableObject == null)
				{
					synchronizableObject = base.method_2(airplaneDataPacketStruct);
					base.InitSyncObject(synchronizableObject, airplaneDataPacketStruct.Position, airplaneDataPacketStruct.Rotation, airplaneDataPacketStruct.ObjectId);
				}
				synchronizableObject.UpdateSyncObjectData(ref airplaneDataPacketStruct);
			}
		}
		this.method_3(synchronizableObjectPackets);
		base.RemoveNonActiveAndStaticObjects();
		synchronizableObjectPackets.Clear();
		base.ManualUpdate(Time.deltaTime);
	}

	// Token: 0x0600AF61 RID: 44897 RVA: 0x0050FB24 File Offset: 0x0050DD24
	public void method_3(List<AirplaneDataPacketStruct> synchronizableObjectPackets)
	{
		for (int i = 0; i < synchronizableObjectPackets.Count; i++)
		{
			if (synchronizableObjectPackets[i].Outdated)
			{
				base.ReturnToPool(this.method_4(synchronizableObjectPackets[i].ObjectId));
			}
		}
	}

	// Token: 0x0600AF62 RID: 44898 RVA: 0x0050FB68 File Offset: 0x0050DD68
	public SynchronizableObject method_4(int objectID)
	{
		foreach (SynchronizableObject synchronizableObject in base.GetSynchronizableObjects())
		{
			if (synchronizableObject.ObjectId == objectID)
			{
				return synchronizableObject;
			}
		}
		return null;
	}

	// Token: 0x04008E1A RID: 36378
	public AirdropEventClass ServerAirdropManager;
}

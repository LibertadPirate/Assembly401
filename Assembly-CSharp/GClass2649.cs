using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x020015B6 RID: 5558
public class GClass2649 : IDisposable
{
	// Token: 0x0600AF94 RID: 44948 RVA: 0x001ECC71 File Offset: 0x001EAE71
	public GClass2649(GInterface278 gameWorld)
	{
		this.Ginterface278_0 = gameWorld;
	}

	// Token: 0x0600AF95 RID: 44949 RVA: 0x001ECC8B File Offset: 0x001EAE8B
	public void AddTripwire(TripwireSynchronizableObject tripwire)
	{
		this.List_0.Add(tripwire);
	}

	// Token: 0x0600AF96 RID: 44950 RVA: 0x001ECC99 File Offset: 0x001EAE99
	public void RemoveTripwire(TripwireSynchronizableObject tripwire)
	{
		this.List_0.Remove(tripwire);
	}

	// Token: 0x0600AF97 RID: 44951 RVA: 0x0050FECC File Offset: 0x0050E0CC
	public TripwireSynchronizableObject GetTripwireById(int objectId)
	{
		GClass2649.Class2125 @class = new GClass2649.Class2125();
		@class.objectId = objectId;
		return this.List_0.FirstOrDefault(new Func<TripwireSynchronizableObject, bool>(@class.method_0));
	}

	// Token: 0x0600AF98 RID: 44952 RVA: 0x0050FF00 File Offset: 0x0050E100
	public void TriggerTripwireByHit(int netId, IPlayer player)
	{
		GClass2649.Class2126 @class = new GClass2649.Class2126();
		@class.netId = netId;
		TripwireSynchronizableObject tripwireSynchronizableObject = this.List_0.FirstOrDefault(new Func<TripwireSynchronizableObject, bool>(@class.method_0));
		if (tripwireSynchronizableObject == null)
		{
			return;
		}
		Vector3 position = player.Transform.position;
		Vector3 position2 = tripwireSynchronizableObject.transform.position;
		BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
		float num = (instance != null) ? instance.TripwiresSettings.ShotSqrDistance : new BackendConfigSettingsClass.TripwiresGlobalSettings().ShotSqrDistance;
		if (Vector3.SqrMagnitude(position - position2) > num)
		{
			return;
		}
		this.Ginterface278_0.TriggerTripwire(tripwireSynchronizableObject);
	}

	// Token: 0x0600AF99 RID: 44953 RVA: 0x001ECCA8 File Offset: 0x001EAEA8
	public void Dispose()
	{
		this.List_0.Clear();
	}

	// Token: 0x04008E34 RID: 36404
	[NonSerialized]
	public List<TripwireSynchronizableObject> List_0 = new List<TripwireSynchronizableObject>();

	// Token: 0x04008E35 RID: 36405
	[NonSerialized]
	public GInterface278 Ginterface278_0;

	// Token: 0x02002F13 RID: 12051
	[CompilerGenerated]
	public class Class2125
	{
		// Token: 0x060137FB RID: 79867 RVA: 0x0024BBC3 File Offset: 0x00249DC3
		public bool method_0(TripwireSynchronizableObject tripwire)
		{
			return tripwire.ObjectId == this.objectId;
		}

		// Token: 0x0401042D RID: 66605
		public int objectId;
	}

	// Token: 0x02002F14 RID: 12052
	[CompilerGenerated]
	public class Class2126
	{
		// Token: 0x060137FD RID: 79869 RVA: 0x0024BBDB File Offset: 0x00249DDB
		public bool method_0(TripwireSynchronizableObject foundTripwire)
		{
			return foundTripwire.NetId == this.netId;
		}

		// Token: 0x0401042E RID: 66606
		public int netId;
	}
}

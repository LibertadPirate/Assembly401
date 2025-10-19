using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Airdrop;
using EFT.SynchronizableObjects;
using UnityEngine;

// Token: 0x020015BA RID: 5562
public abstract class AirdropManagerAbstractClass : IDisposable
{
	// Token: 0x17001AEB RID: 6891
	// (get) Token: 0x0600AFCE RID: 45006 RVA: 0x001ECF58 File Offset: 0x001EB158
	public bool IsInited
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x0600AFCF RID: 45007 RVA: 0x001ECF60 File Offset: 0x001EB160
	public virtual void Init(bool enableAirdrops)
	{
		this.List_1 = LocationScene.GetAll<AirdropPoint>().ToList<AirdropPoint>();
		this.Bool_0 = true;
	}

	// Token: 0x0600AFD0 RID: 45008 RVA: 0x001ECF79 File Offset: 0x001EB179
	public virtual void ManualUpdate(float deltaTime)
	{
	}

	// Token: 0x0600AFD1 RID: 45009 RVA: 0x001ECF7B File Offset: 0x001EB17B
	public virtual void AirdropEvent(long buttonClickLastTime)
	{
	}

	// Token: 0x0600AFD2 RID: 45010 RVA: 0x001ECF7D File Offset: 0x001EB17D
	public virtual void AddProjectile(GameObject projectile, float expiredTime)
	{
	}

	// Token: 0x0600AFD3 RID: 45011 RVA: 0x001ECF7F File Offset: 0x001EB17F
	public virtual void OnFlareSuccessEvent(bool canSendAirdrop)
	{
	}

	// Token: 0x0600AFD4 RID: 45012 RVA: 0x00510FB8 File Offset: 0x0050F1B8
	public virtual Task<bool> InitContainerLoot(AirdropSynchronizableObject container, string containerId)
	{
		AirdropManagerAbstractClass.Struct812 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<AirdropManagerAbstractClass.Struct812>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600AFD5 RID: 45013 RVA: 0x00510FF4 File Offset: 0x0050F1F4
	public GameObject TakeAirdropPoint(bool takeNearbyPoint = false, Vector3 position = default(Vector3))
	{
		if (this.List_1.Count == 0)
		{
			Debug.LogError("There is no available AirdropPoints");
			return null;
		}
		this.List_1.RemoveAll(new Predicate<AirdropPoint>(AirdropManagerAbstractClass.Class2127.class2127_0.method_0));
		List<AirdropPoint> list_ = this.List_1;
		AirdropPoint airdropPoint;
		if (takeNearbyPoint)
		{
			bool flag = true;
			int num = 0;
			while (flag && num < 10000)
			{
				flag = false;
				for (int i = 0; i < list_.Count - 1; i++)
				{
					if (Vector3.Distance(list_[i].transform.position, position) > Vector3.Distance(list_[i + 1].transform.position, position))
					{
						List<AirdropPoint> list = list_;
						int index = i;
						List<AirdropPoint> list2 = list_;
						int index2 = i + 1;
						AirdropPoint value = list_[i + 1];
						AirdropPoint value2 = list_[i];
						list[index] = value;
						list2[index2] = value2;
						flag = true;
					}
				}
				num++;
			}
			if (num == 10000)
			{
				Debug.LogError("Exit by sanity counter");
			}
			airdropPoint = list_[0];
		}
		else
		{
			airdropPoint = list_[UnityEngine.Random.Range(0, this.List_1.Count)];
		}
		this.List_1.Remove(airdropPoint);
		this.method_0(airdropPoint.transform.position);
		return airdropPoint.gameObject;
	}

	// Token: 0x0600AFD6 RID: 45014 RVA: 0x00511150 File Offset: 0x0050F350
	public void method_0(Vector3 pointPosition)
	{
		List<AirdropPoint> list = new List<AirdropPoint>();
		foreach (AirdropPoint airdropPoint in this.List_1)
		{
			if (Vector3.Distance(airdropPoint.transform.position, pointPosition) < (float)this.Gclass1423_0.AirdropPointDeactivateDistance)
			{
				this.List_0.Add(airdropPoint);
				list.Add(airdropPoint);
			}
		}
		foreach (AirdropPoint item in list)
		{
			if (this.List_1.Contains(item))
			{
				this.List_1.Remove(item);
			}
		}
		if (this.List_1.Count == 0)
		{
			this.method_1();
		}
	}

	// Token: 0x0600AFD7 RID: 45015 RVA: 0x001ECF81 File Offset: 0x001EB181
	public void method_1()
	{
		if (this.List_0.Count == 0)
		{
			Debug.LogError("There is no deactivated airdrop points");
			return;
		}
		this.List_1.AddRange(this.List_0);
		this.List_0.Clear();
	}

	// Token: 0x0600AFD8 RID: 45016 RVA: 0x001ECFB7 File Offset: 0x001EB1B7
	public virtual void Dispose()
	{
		this.Bool_0 = false;
	}

	// Token: 0x0600AFD9 RID: 45017 RVA: 0x001ECFC0 File Offset: 0x001EB1C0
	public AirdropManagerAbstractClass()
	{
	}

	// Token: 0x04008E6F RID: 36463
	[NonSerialized]
	public List<AirdropPoint> List_0 = new List<AirdropPoint>();

	// Token: 0x04008E70 RID: 36464
	[NonSerialized]
	public List<AirdropPoint> List_1 = new List<AirdropPoint>();

	// Token: 0x04008E71 RID: 36465
	[NonSerialized]
	public TimerClass TimerClass = new TimerClass(false);

	// Token: 0x04008E72 RID: 36466
	[NonSerialized]
	public LocationSettingsClass.Location.GClass1423 Gclass1423_0;

	// Token: 0x04008E73 RID: 36467
	public LocationSettingsClass.Location.GClass1423[] AirdropParameters;

	// Token: 0x04008E74 RID: 36468
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x02002F16 RID: 12054
	[CompilerGenerated]
	[Serializable]
	public class Class2127
	{
		// Token: 0x06013802 RID: 79874 RVA: 0x0024BC0D File Offset: 0x00249E0D
		public bool method_0(AirdropPoint point)
		{
			return point == null || point.gameObject == null;
		}

		// Token: 0x04010433 RID: 66611
		public static readonly AirdropManagerAbstractClass.Class2127 class2127_0 = new AirdropManagerAbstractClass.Class2127();

		// Token: 0x04010434 RID: 66612
		public static Predicate<AirdropPoint> predicate_0;
	}
}

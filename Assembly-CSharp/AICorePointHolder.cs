using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000204 RID: 516
public class AICorePointHolder : MonoBehaviour
{
	// Token: 0x06000C01 RID: 3073 RVA: 0x0017DA12 File Offset: 0x0017BC12
	public static List<AICorePoint> GetAllTestObjects(bool canUseCache = false)
	{
		if (AICorePointHolder.aicorePointHolder_0 != null && canUseCache)
		{
			return AICorePointHolder.aicorePointHolder_0.CorePoints;
		}
		AICorePointHolder.aicorePointHolder_0 = UnityEngine.Object.FindObjectOfType<AICorePointHolder>();
		return AICorePointHolder.aicorePointHolder_0.CorePoints;
	}

	// Token: 0x06000C02 RID: 3074 RVA: 0x002974A4 File Offset: 0x002956A4
	public static AICorePoint GetClosest(Vector3 pos)
	{
		AICorePointHolder.Class136 @class = new AICorePointHolder.Class136();
		@class.pos = pos;
		@class.all = AICorePointHolder.GetAllTestObjects(false);
		int nearEntity = GClass369.GetNearEntity(@class.all.Count, new Func<int, Vector3>(@class.method_0));
		return @class.all[nearEntity];
	}

	// Token: 0x06000C03 RID: 3075 RVA: 0x002974F4 File Offset: 0x002956F4
	public static AICorePoint GetAnyPointToConnect(Vector3 pos)
	{
		AICorePointHolder.Class137 @class = new AICorePointHolder.Class137();
		@class.pos = pos;
		@class.all = AICorePointHolder.GetAllTestObjects(true);
		int nearEntity = GClass369.GetNearEntity(@class.all.Count, new Func<int, Vector3>(@class.method_0));
		AICorePoint aicorePoint = @class.all[nearEntity];
		if (AICorePointHolder.smethod_0(@class.pos, aicorePoint.Position))
		{
			return aicorePoint;
		}
		foreach (AICorePoint aicorePoint2 in @class.all)
		{
			if (AICorePointHolder.smethod_0(@class.pos, aicorePoint2.Position))
			{
				return aicorePoint2;
			}
		}
		return null;
	}

	// Token: 0x06000C04 RID: 3076 RVA: 0x002975B8 File Offset: 0x002957B8
	public static bool smethod_0(Vector3 f, Vector3 t)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		NavMeshPath navMeshPath2 = new NavMeshPath();
		return NavMesh.CalculatePath(f, t, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete && NavMesh.CalculatePath(t, f, -1, navMeshPath2) && navMeshPath2.status == NavMeshPathStatus.PathComplete;
	}

	// Token: 0x06000C05 RID: 3077 RVA: 0x002975FC File Offset: 0x002957FC
	public AICorePoint GetCorePoint(int corePointId)
	{
		AICorePointHolder.Class138 @class = new AICorePointHolder.Class138();
		@class.corePointId = corePointId;
		AICorePoint aicorePoint = this.CorePoints.FirstOrDefault(new Func<AICorePoint, bool>(@class.method_0));
		aicorePoint == null;
		return aicorePoint;
	}

	// Token: 0x06000C06 RID: 3078 RVA: 0x00297638 File Offset: 0x00295838
	public static AICorePoint GetCorePointStatic(int corePointId, bool canUseCache)
	{
		AICorePointHolder.Class139 @class = new AICorePointHolder.Class139();
		@class.corePointId = corePointId;
		AICorePoint aicorePoint = AICorePointHolder.GetAllTestObjects(canUseCache).FirstOrDefault(new Func<AICorePoint, bool>(@class.method_0));
		if (aicorePoint == null)
		{
			Debug.LogError(string.Format("!blocker can't find core point id :{0}", @class.corePointId));
		}
		return aicorePoint;
	}

	// Token: 0x06000C07 RID: 3079 RVA: 0x0017DA42 File Offset: 0x0017BC42
	public void AddCorePoint(AICorePoint corePoint)
	{
		corePoint.transform.SetParent(base.transform);
		this.CorePoints.Add(corePoint);
	}

	// Token: 0x06000C08 RID: 3080 RVA: 0x0017DA61 File Offset: 0x0017BC61
	public void OnDrawGizmos()
	{
		if (this.IsAlwaysDraw)
		{
			this.method_0();
		}
	}

	// Token: 0x06000C09 RID: 3081 RVA: 0x0017DA71 File Offset: 0x0017BC71
	public void OnDrawGizmosSelected()
	{
		if (!this.IsAlwaysDraw)
		{
			this.method_0();
		}
	}

	// Token: 0x06000C0A RID: 3082 RVA: 0x0029768C File Offset: 0x0029588C
	public void method_0()
	{
		foreach (AICorePoint aicorePoint in this.CorePoints)
		{
			if (!(aicorePoint == null))
			{
				aicorePoint.Restore(this.CorePoints);
				aicorePoint.GizmosDrawWays(this.DrawHeight);
			}
		}
	}

	// Token: 0x06000C0B RID: 3083 RVA: 0x0017DA81 File Offset: 0x0017BC81
	public void Refresh()
	{
		AICorePointHolder.aicorePointHolder_0 = null;
	}

	// Token: 0x04000A9D RID: 2717
	public float DrawHeight = 10f;

	// Token: 0x04000A9E RID: 2718
	private static AICorePointHolder aicorePointHolder_0;

	// Token: 0x04000A9F RID: 2719
	public List<AICorePoint> CorePoints;

	// Token: 0x04000AA0 RID: 2720
	public bool IsAlwaysDraw;

	// Token: 0x02002239 RID: 8761
	[CompilerGenerated]
	public class Class136
	{
		// Token: 0x06010DBC RID: 69052 RVA: 0x0022F4A5 File Offset: 0x0022D6A5
		public Vector3 method_0(int i)
		{
			return this.all[i].Position - this.pos;
		}

		// Token: 0x0400D02B RID: 53291
		public List<AICorePoint> all;

		// Token: 0x0400D02C RID: 53292
		public Vector3 pos;
	}

	// Token: 0x0200223A RID: 8762
	[CompilerGenerated]
	public class Class137
	{
		// Token: 0x06010DBE RID: 69054 RVA: 0x0022F4CB File Offset: 0x0022D6CB
		public Vector3 method_0(int i)
		{
			return this.all[i].Position - this.pos;
		}

		// Token: 0x0400D02D RID: 53293
		public List<AICorePoint> all;

		// Token: 0x0400D02E RID: 53294
		public Vector3 pos;
	}

	// Token: 0x0200223B RID: 8763
	[CompilerGenerated]
	public class Class138
	{
		// Token: 0x06010DC0 RID: 69056 RVA: 0x0022F4F1 File Offset: 0x0022D6F1
		public bool method_0(AICorePoint x)
		{
			return x.Id == this.corePointId;
		}

		// Token: 0x0400D02F RID: 53295
		public int corePointId;
	}

	// Token: 0x0200223C RID: 8764
	[CompilerGenerated]
	public class Class139
	{
		// Token: 0x06010DC2 RID: 69058 RVA: 0x0022F509 File Offset: 0x0022D709
		public bool method_0(AICorePoint x)
		{
			return x.Id == this.corePointId;
		}

		// Token: 0x0400D030 RID: 53296
		public int corePointId;
	}
}

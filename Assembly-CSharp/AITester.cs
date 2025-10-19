using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000214 RID: 532
public class AITester : MonoBehaviour
{
	// Token: 0x1700034C RID: 844
	// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x0017E0AA File Offset: 0x0017C2AA
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x06000CB5 RID: 3253 RVA: 0x0029A230 File Offset: 0x00298430
	public static AITester GetTester(EAITester id)
	{
		AITester.Class147 @class = new AITester.Class147();
		@class.id = id;
		AITester[] array = GClass870.FindUnityObjectsOfType<AITester>();
		if (array != null && array.Length != 0)
		{
			return array.FirstOrDefault(new Func<AITester, bool>(@class.method_0));
		}
		return null;
	}

	// Token: 0x06000CB6 RID: 3254 RVA: 0x0029A26C File Offset: 0x0029846C
	public void OnDrawGizmosSelected()
	{
		if (this.navGraphVoxelSimple_0 != null && this.Id == EAITester.FindVoxel)
		{
			Vector3 size = this.navGraphVoxelSimple_0.GetSize();
			float d = 1f;
			Gizmos.DrawWireCube(this.navGraphVoxelSimple_0.Position + size * 0.5f, size * d);
			Gizmos.DrawWireCube(this.navGraphVoxelSimple_0.Position, Vector3.one * 0.01f);
		}
	}

	// Token: 0x06000CB7 RID: 3255 RVA: 0x0017E0B7 File Offset: 0x0017C2B7
	public void DebugDrawSet(NavGraphVoxelSimple voxel)
	{
		this.navGraphVoxelSimple_0 = voxel;
	}

	// Token: 0x04000B15 RID: 2837
	public EAITester Id;

	// Token: 0x04000B16 RID: 2838
	private NavGraphVoxelSimple navGraphVoxelSimple_0;

	// Token: 0x02002244 RID: 8772
	[CompilerGenerated]
	public class Class147
	{
		// Token: 0x06010DE3 RID: 69091 RVA: 0x0022F6B0 File Offset: 0x0022D8B0
		public bool method_0(AITester x)
		{
			return x.gameObject.activeInHierarchy && x.Id == this.id;
		}

		// Token: 0x0400D04B RID: 53323
		public EAITester id;
	}
}

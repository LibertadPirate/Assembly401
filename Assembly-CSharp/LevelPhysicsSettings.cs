using System;
using UnityEngine;

// Token: 0x020005E9 RID: 1513
public class LevelPhysicsSettings : MonoBehaviour
{
	// Token: 0x06003136 RID: 12598 RVA: 0x00197725 File Offset: 0x00195925
	public void Awake()
	{
		if (LevelPhysicsSettings.levelPhysicsSettings_0 != null)
		{
			Debug.LogError("multiple LevelPhysicsSetup on one level", this);
			return;
		}
		this.method_0();
		LevelPhysicsSettings.levelPhysicsSettings_0 = this;
	}

	// Token: 0x06003137 RID: 12599 RVA: 0x0019774C File Offset: 0x0019594C
	public void OnDestroy()
	{
		if (this == LevelPhysicsSettings.levelPhysicsSettings_0)
		{
			LevelPhysicsSettings.levelPhysicsSettings_0 = null;
		}
	}

	// Token: 0x06003138 RID: 12600 RVA: 0x003359C0 File Offset: 0x00333BC0
	public Bounds GetGlobalBounds()
	{
		Bounds mbpBounds = this._mbpBounds;
		mbpBounds.center = base.transform.TransformPoint(this._mbpBounds.center);
		return mbpBounds;
	}

	// Token: 0x06003139 RID: 12601 RVA: 0x003359F4 File Offset: 0x00333BF4
	public void method_0()
	{
		Bounds bounds = this.GetGlobalBounds();
		int num = this._mbpSubdivisions;
		if (BackendConfigAbstractClass.Config.Physics.OverrideMBPSettings)
		{
			bounds = BackendConfigAbstractClass.Config.Physics.OverrideMBPBounds;
			num = BackendConfigAbstractClass.Config.Physics.OverrideMBPSubdivisions;
		}
		Physics.RebuildBroadphaseRegions(bounds, num);
		Debug.LogFormat("physics mbp settings applied: {0} {1}", new object[]
		{
			bounds,
			num
		});
	}

	// Token: 0x040026DE RID: 9950
	private const int int_0 = 16;

	// Token: 0x040026DF RID: 9951
	[SerializeField]
	private Bounds _mbpBounds;

	// Token: 0x040026E0 RID: 9952
	[Range(1f, 16f)]
	[SerializeField]
	private int _mbpSubdivisions = 1;

	// Token: 0x040026E1 RID: 9953
	private static LevelPhysicsSettings levelPhysicsSettings_0;
}

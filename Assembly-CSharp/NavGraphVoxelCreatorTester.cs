using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000238 RID: 568
public class NavGraphVoxelCreatorTester : MonoBehaviour
{
	// Token: 0x17000375 RID: 885
	// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x0017ED02 File Offset: 0x0017CF02
	// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x0017ED0A File Offset: 0x0017CF0A
	public bool Inited { get; set; }

	// Token: 0x17000376 RID: 886
	// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x0017ED13 File Offset: 0x0017CF13
	public bool HaveVoxel
	{
		get
		{
			return this.navGraphVoxel_0 != null;
		}
	}

	// Token: 0x06000DD4 RID: 3540 RVA: 0x0017ED1E File Offset: 0x0017CF1E
	public void Refresh()
	{
		if (UnityEngine.Object.FindObjectsOfType<BotZone>() != null)
		{
			this.navGraphContainer_0 = NavGraphContainer.CreateOfFind();
			this.Inited = true;
		}
	}

	// Token: 0x06000DD5 RID: 3541 RVA: 0x0017ED39 File Offset: 0x0017CF39
	public void TurnOff()
	{
		this.Inited = false;
	}

	// Token: 0x06000DD6 RID: 3542 RVA: 0x0029F760 File Offset: 0x0029D960
	public void UpdateTest()
	{
		if (this.Inited && !(this.navGraphContainer_0 == null))
		{
			Vector3 position = base.transform.position;
			NavGraphVoxel voxelSafe = this.navGraphContainer_0.GetVoxelSafe(position, false);
			if ((int)voxelSafe.Id != this.CurVoxelId)
			{
				this.navGraphVoxel_0 = voxelSafe;
				this.CurVoxelId = (int)voxelSafe.Id;
			}
			return;
		}
	}

	// Token: 0x06000DD7 RID: 3543 RVA: 0x0029F7C0 File Offset: 0x0029D9C0
	public void RefreshPosition()
	{
		Vector3 position = base.transform.position;
		NavGraphVoxel voxelSafe = this.navGraphContainer_0.GetVoxelSafe(position, false);
		this.navGraphVoxel_0 = voxelSafe;
		this.CurVoxelId = (int)voxelSafe.Id;
	}

	// Token: 0x06000DD8 RID: 3544 RVA: 0x0017ED42 File Offset: 0x0017CF42
	public void DoTest()
	{
		if (this.navGraphVoxel_0 != null)
		{
			GClass417.CachePathesToVoxel(this.navGraphVoxel_0, true);
		}
	}

	// Token: 0x06000DD9 RID: 3545 RVA: 0x0017ED58 File Offset: 0x0017CF58
	public void Update()
	{
		this.UpdateTest();
	}

	// Token: 0x06000DDA RID: 3546 RVA: 0x0029F7FC File Offset: 0x0029D9FC
	public void OnDrawGizmos()
	{
		if (this.Inited && !(this.navGraphContainer_0 == null))
		{
			if (this.navGraphVoxel_0 != null)
			{
				this.navGraphVoxel_0.OnDrawGizmos(Color.blue, 1f);
			}
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(base.transform.position, 0.5f);
			Gizmos.DrawWireSphere(base.transform.position, 0.65f);
			Gizmos.DrawWireSphere(base.transform.position, 0.6f);
			return;
		}
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(base.transform.position, 0.5f);
	}

	// Token: 0x04000BE6 RID: 3046
	public bool WithLogs;

	// Token: 0x04000BE7 RID: 3047
	private NavGraphContainer navGraphContainer_0;

	// Token: 0x04000BE8 RID: 3048
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x04000BE9 RID: 3049
	public int CurVoxelId;

	// Token: 0x04000BEA RID: 3050
	private NavGraphVoxel navGraphVoxel_0;
}

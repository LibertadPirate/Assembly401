using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000236 RID: 566
public class NavGraphVoxelAffectorTester : MonoBehaviour
{
	// Token: 0x17000374 RID: 884
	// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x0017EC4C File Offset: 0x0017CE4C
	// (set) Token: 0x06000DC7 RID: 3527 RVA: 0x0017EC54 File Offset: 0x0017CE54
	public bool Inited { get; set; }

	// Token: 0x06000DC8 RID: 3528 RVA: 0x0017EC5D File Offset: 0x0017CE5D
	public int AffectedElements()
	{
		if (this.gclass589_0 == null)
		{
			return -1;
		}
		return this.gclass589_0.AffectedElements();
	}

	// Token: 0x06000DC9 RID: 3529 RVA: 0x0017EC74 File Offset: 0x0017CE74
	public int AffectedDoorElements()
	{
		if (this.gclass589_0 == null)
		{
			return -1;
		}
		return this.gclass589_0.AffectedDoorElements();
	}

	// Token: 0x06000DCA RID: 3530 RVA: 0x0017EC8B File Offset: 0x0017CE8B
	public void Refresh()
	{
		if (this.navGraphContainer_0 == null)
		{
			this.navGraphContainer_0 = NavGraphContainer.CreateOfFind();
			this.gclass589_0 = new GClass589();
			this.Inited = true;
		}
	}

	// Token: 0x06000DCB RID: 3531 RVA: 0x0017ECB8 File Offset: 0x0017CEB8
	public void TurnOff()
	{
		this.Inited = false;
	}

	// Token: 0x06000DCC RID: 3532 RVA: 0x0029F69C File Offset: 0x0029D89C
	public void UpdateTest()
	{
		if (this.Inited && !(this.navGraphContainer_0 == null))
		{
			Vector3 position = base.transform.position;
			this.gclass589_0.SetPos(position, this.WithLogs);
			return;
		}
	}

	// Token: 0x06000DCD RID: 3533 RVA: 0x0017ECC1 File Offset: 0x0017CEC1
	public void Update()
	{
		this.UpdateTest();
	}

	// Token: 0x06000DCE RID: 3534 RVA: 0x0029F6E0 File Offset: 0x0029D8E0
	public void OnDrawGizmos()
	{
		if (this.Inited && !(this.navGraphContainer_0 == null))
		{
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(base.transform.position, 0.5f);
			try
			{
				this.gclass589_0.TryDrawAffectionGizmos();
			}
			catch (Exception)
			{
				Gizmos.DrawLine(base.transform.position, this.gclass589_0.GetVoxelPos());
			}
			return;
		}
	}

	// Token: 0x04000BDB RID: 3035
	public bool WithLogs;

	// Token: 0x04000BDC RID: 3036
	private NavGraphContainer navGraphContainer_0;

	// Token: 0x04000BDD RID: 3037
	private GClass589 gclass589_0;

	// Token: 0x04000BDE RID: 3038
	[CompilerGenerated]
	private bool bool_0;
}

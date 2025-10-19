using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200022E RID: 558
public class NavGraphClosestPointTester : MonoBehaviour
{
	// Token: 0x17000362 RID: 866
	// (get) Token: 0x06000D63 RID: 3427 RVA: 0x0017E76C File Offset: 0x0017C96C
	// (set) Token: 0x06000D64 RID: 3428 RVA: 0x0017E774 File Offset: 0x0017C974
	public bool Inited { get; set; }

	// Token: 0x06000D65 RID: 3429 RVA: 0x0017E77D File Offset: 0x0017C97D
	public void Refresh()
	{
		if (UnityEngine.Object.FindObjectsOfType<BotZone>() != null)
		{
			this.navGraphContainer_0 = NavGraphContainer.CreateOfFind();
			this.gclass589_0 = new GClass589();
			this.Inited = true;
		}
	}

	// Token: 0x06000D66 RID: 3430 RVA: 0x0017E7A3 File Offset: 0x0017C9A3
	public void TurnOff()
	{
		this.Inited = false;
	}

	// Token: 0x06000D67 RID: 3431 RVA: 0x0029D630 File Offset: 0x0029B830
	public void UpdateTest()
	{
		if (this.Inited && !(this.navGraphContainer_0 == null))
		{
			Vector3 position = base.transform.position;
			this.gclass589_0.SetPos(position, this.navGraphContainer_0);
			return;
		}
	}

	// Token: 0x06000D68 RID: 3432 RVA: 0x0017E7AC File Offset: 0x0017C9AC
	public void Update()
	{
		this.UpdateTest();
	}

	// Token: 0x06000D69 RID: 3433 RVA: 0x0017E7B4 File Offset: 0x0017C9B4
	public void OnDrawGizmos()
	{
		if (this.Inited && !(this.navGraphContainer_0 == null))
		{
			Gizmos.color = Color.green;
			Gizmos.DrawSphere(base.transform.position, 0.5f);
			return;
		}
	}

	// Token: 0x04000B93 RID: 2963
	private NavGraphContainer navGraphContainer_0;

	// Token: 0x04000B94 RID: 2964
	private GClass589 gclass589_0;

	// Token: 0x04000B95 RID: 2965
	[CompilerGenerated]
	private bool bool_0;
}

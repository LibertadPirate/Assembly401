using System;
using UnityEngine;

// Token: 0x020005C3 RID: 1475
public class MineDirectionalColliders : MonoBehaviour, IPhysicsTrigger
{
	// Token: 0x0600304A RID: 12362 RVA: 0x00196A4D File Offset: 0x00194C4D
	public void Awake()
	{
		this.mineDirectional_0 = base.GetComponentInParent<MineDirectional>();
		if (this.mineDirectional_0 != null)
		{
			return;
		}
		Debug.LogError(base.gameObject.name + " mine parent not found");
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x0600304B RID: 12363 RVA: 0x00196A8A File Offset: 0x00194C8A
	public void OnTriggerEnter(Collider collider)
	{
		this.mineDirectional_0.OnTriggerEnter(collider);
	}

	// Token: 0x0600304C RID: 12364 RVA: 0x00196A98 File Offset: 0x00194C98
	public void OnTriggerExit(Collider collider)
	{
		this.mineDirectional_0.OnTriggerExit(collider);
	}

	// Token: 0x17000819 RID: 2073
	// (get) Token: 0x0600304D RID: 12365 RVA: 0x00196AA6 File Offset: 0x00194CA6
	public string Description
	{
		get
		{
			return "MineDirectionalColliders";
		}
	}

	// Token: 0x1700081A RID: 2074
	// (get) Token: 0x0600304F RID: 12367 RVA: 0x00196AB5 File Offset: 0x00194CB5
	// (set) Token: 0x06003050 RID: 12368 RVA: 0x00196ABD File Offset: 0x00194CBD
	public bool enabled
	{
		get
		{
			return base.enabled;
		}
		set
		{
			base.enabled = value;
		}
	}

	// Token: 0x04002625 RID: 9765
	private MineDirectional mineDirectional_0;
}

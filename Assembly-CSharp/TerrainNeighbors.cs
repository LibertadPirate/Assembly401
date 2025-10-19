using System;
using UnityEngine;

// Token: 0x0200084C RID: 2124
[RequireComponent(typeof(Terrain))]
public class TerrainNeighbors : MonoBehaviour
{
	// Token: 0x060044A8 RID: 17576 RVA: 0x001A559F File Offset: 0x001A379F
	public void Awake()
	{
		this.method_0();
	}

	// Token: 0x060044A9 RID: 17577 RVA: 0x001A55A7 File Offset: 0x001A37A7
	public void OnValidate()
	{
		this.method_0();
	}

	// Token: 0x060044AA RID: 17578 RVA: 0x001A55AF File Offset: 0x001A37AF
	public void method_0()
	{
		base.GetComponent<Terrain>().SetNeighbors(this.Left, this.Top, this.Right, this.Bottom);
	}

	// Token: 0x0400384E RID: 14414
	public Terrain Left;

	// Token: 0x0400384F RID: 14415
	public Terrain Right;

	// Token: 0x04003850 RID: 14416
	public Terrain Top;

	// Token: 0x04003851 RID: 14417
	public Terrain Bottom;
}

using System;
using EFT;
using UnityEngine;

// Token: 0x020004F3 RID: 1267
public class LookDirections : MonoBehaviour
{
	// Token: 0x1700071B RID: 1819
	// (get) Token: 0x060029EE RID: 10734 RVA: 0x001927BB File Offset: 0x001909BB
	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
	}

	// Token: 0x1700071C RID: 1820
	// (get) Token: 0x060029EF RID: 10735 RVA: 0x001927C8 File Offset: 0x001909C8
	public bool HaveLookSide
	{
		get
		{
			return this.UseLookSide;
		}
	}

	// Token: 0x1700071D RID: 1821
	// (get) Token: 0x060029F0 RID: 10736 RVA: 0x001927D0 File Offset: 0x001909D0
	public int LookIndexes
	{
		get
		{
			if (!this.UseLookSide)
			{
				return 0;
			}
			return 1;
		}
	}

	// Token: 0x060029F1 RID: 10737 RVA: 0x001927DD File Offset: 0x001909DD
	public void OnDrawGizmosSelected()
	{
		if (this.UseLookSide)
		{
			Gizmos.DrawRay(base.transform.position, this.dir);
		}
	}

	// Token: 0x060029F2 RID: 10738 RVA: 0x001927FD File Offset: 0x001909FD
	public int GetOwnerId()
	{
		return -1;
	}

	// Token: 0x060029F3 RID: 10739 RVA: 0x00192800 File Offset: 0x00190A00
	public void SetOwner(BotOwner owner)
	{
	}

	// Token: 0x060029F4 RID: 10740 RVA: 0x00192802 File Offset: 0x00190A02
	public void NormalizeLookSide()
	{
		this.dir = GClass855.NormalizeFastSelf(this.dir);
	}

	// Token: 0x04002181 RID: 8577
	public bool UseLookSide;

	// Token: 0x04002182 RID: 8578
	public Vector3 dir = Vector3.zero;
}

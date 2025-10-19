using System;
using UnityEngine;

// Token: 0x020003AC RID: 940
public class BotSearchPoint
{
	// Token: 0x06001E11 RID: 7697 RVA: 0x0018AE48 File Offset: 0x00189048
	public BotSearchPoint(Vector3 position, EBotSearchPoint typeSearch)
	{
		this.Position = position;
		this.TypeSearch = typeSearch;
	}

	// Token: 0x06001E12 RID: 7698 RVA: 0x0018AE5E File Offset: 0x0018905E
	public override string ToString()
	{
		return string.Format("Position:{0}   TypeSearch:{1}", this.Position, this.TypeSearch.ToString());
	}

	// Token: 0x06001E13 RID: 7699 RVA: 0x0018AE86 File Offset: 0x00189086
	public virtual void Come()
	{
	}

	// Token: 0x040015DA RID: 5594
	public Vector3 Position;

	// Token: 0x040015DB RID: 5595
	public EBotSearchPoint TypeSearch;
}

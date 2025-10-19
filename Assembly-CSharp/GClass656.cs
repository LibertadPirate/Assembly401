using System;
using System.Collections.Generic;

// Token: 0x0200053D RID: 1341
public class GClass656
{
	// Token: 0x17000782 RID: 1922
	// (get) Token: 0x06002BDB RID: 11227 RVA: 0x00193C1D File Offset: 0x00191E1D
	public int Count
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x06002BDC RID: 11228 RVA: 0x00193C2A File Offset: 0x00191E2A
	public void Enqueue(GClass654 newReq)
	{
		this.List_0.Add(newReq);
	}

	// Token: 0x06002BDD RID: 11229 RVA: 0x00193C38 File Offset: 0x00191E38
	public GClass654 Dequeue()
	{
		if (this.List_0.Count == 0)
		{
			return null;
		}
		GClass654 result = this.List_0[0];
		this.List_0.RemoveAt(0);
		return result;
	}

	// Token: 0x06002BDE RID: 11230 RVA: 0x00325788 File Offset: 0x00323988
	public void FinishTimedOutRequests()
	{
		for (int i = this.List_0.Count - 1; i >= 0; i--)
		{
			GClass654 gclass = this.List_0[i];
			if (gclass.CheckTimedOut())
			{
				this.List_0.RemoveAt(i);
				gclass.FinishWithTimeout();
			}
		}
	}

	// Token: 0x040022F7 RID: 8951
	[NonSerialized]
	public List<GClass654> List_0 = new List<GClass654>();
}

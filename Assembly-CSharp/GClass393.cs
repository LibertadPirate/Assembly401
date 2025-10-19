using System;
using UnityEngine;

// Token: 0x02000134 RID: 308
public class GClass393 : IAICorePointLink
{
	// Token: 0x1700023D RID: 573
	// (get) Token: 0x0600084E RID: 2126 RVA: 0x0017ADE2 File Offset: 0x00178FE2
	public int OwnerId
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x0600084F RID: 2127 RVA: 0x0017ADEA File Offset: 0x00178FEA
	public AICorePoint CorePointInGame
	{
		get
		{
			return this.AicorePoint_0;
		}
	}

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x06000850 RID: 2128 RVA: 0x0017ADF2 File Offset: 0x00178FF2
	public Vector3 Position
	{
		get
		{
			return this.GroupPoint_0.Position;
		}
	}

	// Token: 0x06000851 RID: 2129 RVA: 0x0017ADFF File Offset: 0x00178FFF
	public GClass393(AICorePoint corePoint, GroupPoint parent)
	{
		this.GroupPoint_0 = parent;
		this.AicorePoint_0 = corePoint;
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x06000852 RID: 2130 RVA: 0x0017AE15 File Offset: 0x00179015
	public bool IsSpotted
	{
		get
		{
			if (this.Bool_1)
			{
				return true;
			}
			if (!this.Bool_0)
			{
				return false;
			}
			if (this.Float_0 < Time.time)
			{
				this.Bool_0 = false;
				return false;
			}
			return true;
		}
	}

	// Token: 0x06000853 RID: 2131 RVA: 0x0017AE42 File Offset: 0x00179042
	public bool IsFreeById(int botId)
	{
		return this.OwnerId <= 0 || this.OwnerId == botId;
	}

	// Token: 0x06000854 RID: 2132 RVA: 0x0028770C File Offset: 0x0028590C
	public void Spotted(float period)
	{
		if (this.Bool_0)
		{
			float a = Time.time + period;
			this.Float_0 = Mathf.Max(a, this.Float_0);
			return;
		}
		this.Bool_0 = true;
		this.Float_0 = Time.time + period;
	}

	// Token: 0x06000855 RID: 2133 RVA: 0x0017AE58 File Offset: 0x00179058
	public void Block()
	{
		this.Bool_1 = true;
	}

	// Token: 0x06000856 RID: 2134 RVA: 0x0017AE61 File Offset: 0x00179061
	public void Unblock()
	{
		this.Bool_1 = false;
	}

	// Token: 0x06000857 RID: 2135 RVA: 0x0017AE6A File Offset: 0x0017906A
	public void SetOwner(int id)
	{
		this.Int_0 = id;
	}

	// Token: 0x0400076A RID: 1898
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400076B RID: 1899
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400076C RID: 1900
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400076D RID: 1901
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400076E RID: 1902
	[NonSerialized]
	public AICorePoint AicorePoint_0;

	// Token: 0x0400076F RID: 1903
	[NonSerialized]
	public GroupPoint GroupPoint_0;
}

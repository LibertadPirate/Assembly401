using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001212 RID: 4626
public class GClass2295
{
	// Token: 0x17001607 RID: 5639
	// (get) Token: 0x06009110 RID: 37136 RVA: 0x001D9128 File Offset: 0x001D7328
	public int CountPerFrame
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x06009111 RID: 37137 RVA: 0x001D9130 File Offset: 0x001D7330
	public GClass2295(int countPerFrame, int objectsCount = 0, bool autoUpdate = true)
	{
		this.List_0 = new List<int>(objectsCount);
		this.Dictionary_0 = new Dictionary<int, int>(objectsCount);
		this.Bool_0 = autoUpdate;
		this.SetCountPerFrame(countPerFrame);
	}

	// Token: 0x06009112 RID: 37138 RVA: 0x001D915E File Offset: 0x001D735E
	public void method_0(int id)
	{
		this.List_0.Add(id);
		this.method_1();
	}

	// Token: 0x06009113 RID: 37139 RVA: 0x004B08B4 File Offset: 0x004AEAB4
	public void method_1()
	{
		this.Dictionary_0.Clear();
		for (int i = 0; i < this.List_0.Count; i++)
		{
			this.Dictionary_0[this.List_0[i]] = i;
		}
	}

	// Token: 0x06009114 RID: 37140 RVA: 0x001D9172 File Offset: 0x001D7372
	public void method_2(int id)
	{
		this.List_0.Remove(id);
		this.method_1();
		if (this.Int_1 >= this.List_0.Count)
		{
			this.Int_1 = this.List_0.Count - 1;
		}
	}

	// Token: 0x06009115 RID: 37141 RVA: 0x001D91AD File Offset: 0x001D73AD
	public void Register(object someObject)
	{
		this.method_0(someObject.GetHashCode());
	}

	// Token: 0x06009116 RID: 37142 RVA: 0x001D91BB File Offset: 0x001D73BB
	public void Unregister(object someObject)
	{
		this.method_2(someObject.GetHashCode());
	}

	// Token: 0x06009117 RID: 37143 RVA: 0x001D91C9 File Offset: 0x001D73C9
	public void FrameTick()
	{
		if (this.List_0.Count > 0)
		{
			this.Int_1 = (this.Int_1 + this.CountPerFrame) % this.List_0.Count;
			return;
		}
		this.Int_1 = 0;
	}

	// Token: 0x06009118 RID: 37144 RVA: 0x001D9200 File Offset: 0x001D7400
	public void method_3()
	{
		if (this.Int_2 != Time.frameCount)
		{
			this.FrameTick();
			this.Int_2 = Time.frameCount;
		}
	}

	// Token: 0x06009119 RID: 37145 RVA: 0x004B08FC File Offset: 0x004AEAFC
	public bool method_4(int id)
	{
		if (this.Bool_0)
		{
			this.method_3();
		}
		if (this.Int_0 >= this.List_0.Count)
		{
			return true;
		}
		int num = this.Dictionary_0[id];
		int num2 = this.Int_1 + this.Int_0 - 1;
		int num3 = this.List_0.Count - 1;
		int num4 = num3 - num2;
		if (num4 >= 0)
		{
			return this.Int_1 <= num && num <= num2;
		}
		return (this.Int_1 <= num && num <= num3) || (0 <= num && num <= -num4 - 1);
	}

	// Token: 0x0600911A RID: 37146 RVA: 0x001D9220 File Offset: 0x001D7420
	public bool IsMyTurn(object someObject)
	{
		return this.method_4(someObject.GetHashCode());
	}

	// Token: 0x0600911B RID: 37147 RVA: 0x001D922E File Offset: 0x001D742E
	public void SetCountPerFrame(int countPerFrame)
	{
		this.Int_0 = countPerFrame;
	}

	// Token: 0x04007997 RID: 31127
	[NonSerialized]
	public int Int_0;

	// Token: 0x04007998 RID: 31128
	[NonSerialized]
	public List<int> List_0;

	// Token: 0x04007999 RID: 31129
	[NonSerialized]
	public Dictionary<int, int> Dictionary_0;

	// Token: 0x0400799A RID: 31130
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400799B RID: 31131
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400799C RID: 31132
	[NonSerialized]
	public int Int_2;
}

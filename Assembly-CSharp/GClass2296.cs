using System;
using UnityEngine;

// Token: 0x02001213 RID: 4627
public class GClass2296
{
	// Token: 0x17001608 RID: 5640
	// (get) Token: 0x0600911C RID: 37148 RVA: 0x001D9237 File Offset: 0x001D7437
	public int CountFrames
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x0600911D RID: 37149 RVA: 0x001D923F File Offset: 0x001D743F
	public GClass2296(int countFrames, bool autoUpdate = true)
	{
		this.Bool_0 = autoUpdate;
		this.SetCountFrames(countFrames);
	}

	// Token: 0x0600911E RID: 37150 RVA: 0x001D9255 File Offset: 0x001D7455
	public void SetCountFrames(int countFrames)
	{
		this.Int_0 = countFrames;
	}

	// Token: 0x0600911F RID: 37151 RVA: 0x001D925E File Offset: 0x001D745E
	public void FrameTick()
	{
		this.Int_1++;
		if (this.Int_1 >= this.Int_0)
		{
			this.Int_1 = 0;
		}
	}

	// Token: 0x06009120 RID: 37152 RVA: 0x001D9283 File Offset: 0x001D7483
	public void method_0()
	{
		if (this.Int_2 != Time.frameCount)
		{
			this.FrameTick();
			this.Int_2 = Time.frameCount;
		}
	}

	// Token: 0x06009121 RID: 37153 RVA: 0x001D92A3 File Offset: 0x001D74A3
	public bool HasTimeCome()
	{
		if (this.Bool_0)
		{
			this.method_0();
		}
		return this.Int_1 == 0;
	}

	// Token: 0x0400799D RID: 31133
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400799E RID: 31134
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400799F RID: 31135
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040079A0 RID: 31136
	[NonSerialized]
	public int Int_2;
}

using System;

// Token: 0x02001831 RID: 6193
public class GClass3054
{
	// Token: 0x0600C374 RID: 50036 RVA: 0x001F9322 File Offset: 0x001F7522
	public GClass3054(string effectName)
	{
		this.Text = effectName;
	}

	// Token: 0x17001F0A RID: 7946
	// (get) Token: 0x0600C375 RID: 50037 RVA: 0x001F9331 File Offset: 0x001F7531
	public virtual string NameDisplay
	{
		get
		{
			return this.Text;
		}
	}

	// Token: 0x17001F0B RID: 7947
	// (get) Token: 0x0600C376 RID: 50038 RVA: 0x001F9339 File Offset: 0x001F7539
	public virtual int TimeLeft
	{
		get
		{
			return int.MaxValue;
		}
	}

	// Token: 0x17001F0C RID: 7948
	// (get) Token: 0x0600C377 RID: 50039 RVA: 0x001F9340 File Offset: 0x001F7540
	public virtual string TimeLeftDisplay
	{
		get
		{
			return this.NameDisplay;
		}
	}

	// Token: 0x17001F0D RID: 7949
	// (get) Token: 0x0600C378 RID: 50040 RVA: 0x001F9348 File Offset: 0x001F7548
	public virtual string TimeLeftApproximatelyDisplay
	{
		get
		{
			return this.NameDisplay;
		}
	}

	// Token: 0x04009AA1 RID: 39585
	public string Text;
}

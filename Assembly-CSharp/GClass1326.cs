using System;

// Token: 0x02000CD0 RID: 3280
public abstract class GClass1326
{
	// Token: 0x06006590 RID: 26000 RVA: 0x001BBFED File Offset: 0x001BA1ED
	public GClass1326(float duration, string name)
	{
		this.Duration = duration;
		this.Name = name;
	}

	// Token: 0x17000E31 RID: 3633
	// (get) Token: 0x06006591 RID: 26001
	public abstract bool IsLooped { get; }

	// Token: 0x06006592 RID: 26002 RVA: 0x001BC003 File Offset: 0x001BA203
	public override string ToString()
	{
		return string.Format("Name: {0}, Duration: {1}", this.Name, this.Duration);
	}

	// Token: 0x0400597A RID: 22906
	public readonly float Duration;

	// Token: 0x0400597B RID: 22907
	public readonly string Name;
}

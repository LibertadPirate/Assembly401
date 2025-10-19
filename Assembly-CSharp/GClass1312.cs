using System;

// Token: 0x02000CC7 RID: 3271
public abstract class GClass1312 : IDisposable
{
	// Token: 0x0600653F RID: 25919 RVA: 0x001BBB8E File Offset: 0x001B9D8E
	public GClass1312(string name, int hash)
	{
		this.Name = name;
		this.Hash = hash;
	}

	// Token: 0x06006540 RID: 25920 RVA: 0x001BBBB0 File Offset: 0x001B9DB0
	public GClass1328 GetBehavior(int index)
	{
		return this.Gclass1328_0[index];
	}

	// Token: 0x06006541 RID: 25921 RVA: 0x00420A00 File Offset: 0x0041EC00
	public T GetBehavior<T>() where T : GClass1328
	{
		for (int i = 0; i < this.Gclass1328_0.Length; i++)
		{
			if (this.Gclass1328_0[i] is T)
			{
				return (T)((object)this.Gclass1328_0[i]);
			}
		}
		return default(T);
	}

	// Token: 0x17000E2B RID: 3627
	// (get) Token: 0x06006542 RID: 25922 RVA: 0x001BBBBA File Offset: 0x001B9DBA
	public int BehaviorsCount
	{
		get
		{
			return this.Gclass1328_0.Length;
		}
	}

	// Token: 0x06006543 RID: 25923 RVA: 0x001BBBC4 File Offset: 0x001B9DC4
	public override string ToString()
	{
		return string.Format("[{0}] Name: {1}", base.GetType().Name, this.Name);
	}

	// Token: 0x06006544 RID: 25924 RVA: 0x001BBBE1 File Offset: 0x001B9DE1
	public virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			this.Gclass1328_0 = null;
		}
	}

	// Token: 0x06006545 RID: 25925 RVA: 0x001BBBED File Offset: 0x001B9DED
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06006546 RID: 25926 RVA: 0x00420A48 File Offset: 0x0041EC48
	public ~GClass1312()
	{
		this.Dispose(false);
	}

	// Token: 0x06006547 RID: 25927 RVA: 0x00420A78 File Offset: 0x0041EC78
	public virtual void ResetCache()
	{
		for (int i = 0; i < this.Gclass1328_0.Length; i++)
		{
			this.Gclass1328_0[i].ResetCache();
		}
	}

	// Token: 0x04005952 RID: 22866
	public readonly int Hash;

	// Token: 0x04005953 RID: 22867
	public readonly string Name;

	// Token: 0x04005954 RID: 22868
	[NonSerialized]
	public GClass1328[] Gclass1328_0 = new GClass1328[0];
}

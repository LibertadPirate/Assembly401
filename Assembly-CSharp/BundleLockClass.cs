using System;
using System.Runtime.CompilerServices;

// Token: 0x02000EBF RID: 3775
public class BundleLockClass : IBundleLock
{
	// Token: 0x1700103F RID: 4159
	// (get) Token: 0x0600744C RID: 29772 RVA: 0x001C601F File Offset: 0x001C421F
	// (set) Token: 0x0600744D RID: 29773 RVA: 0x001C6027 File Offset: 0x001C4227
	public int MaxConcurrentOperations { get; set; }

	// Token: 0x0600744E RID: 29774 RVA: 0x001C6030 File Offset: 0x001C4230
	public BundleLockClass(int maxConcurrentOperations)
	{
		this.MaxConcurrentOperations = maxConcurrentOperations;
	}

	// Token: 0x17001040 RID: 4160
	// (get) Token: 0x0600744F RID: 29775 RVA: 0x001C603F File Offset: 0x001C423F
	public bool IsLocked
	{
		get
		{
			return this.Int_1 >= this.MaxConcurrentOperations;
		}
	}

	// Token: 0x06007450 RID: 29776 RVA: 0x001C6052 File Offset: 0x001C4252
	public void Lock()
	{
		this.Int_1++;
	}

	// Token: 0x06007451 RID: 29777 RVA: 0x001C6062 File Offset: 0x001C4262
	public void Unlock()
	{
		this.Int_1--;
	}

	// Token: 0x0400642F RID: 25647
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04006430 RID: 25648
	[NonSerialized]
	public int Int_1;
}

using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;

// Token: 0x02000E89 RID: 3721
public struct Struct263
{
	// Token: 0x1700100D RID: 4109
	// (get) Token: 0x060072DA RID: 29402 RVA: 0x001C51AB File Offset: 0x001C33AB
	// (set) Token: 0x060072DB RID: 29403 RVA: 0x001C51B3 File Offset: 0x001C33B3
	public bool wasExecuted { readonly get; set; }

	// Token: 0x060072DC RID: 29404 RVA: 0x001C51BC File Offset: 0x001C33BC
	public Struct263(Action action, [CanBeNull] JobYieldClass jobYield)
	{
		this.action = action;
		this.jobYield = jobYield;
		this.wasExecuted = false;
		this.jobStageName = ((jobYield != null) ? jobYield.CurrentStageName : null);
	}

	// Token: 0x060072DD RID: 29405 RVA: 0x001C51E5 File Offset: 0x001C33E5
	public void Execute()
	{
		this.wasExecuted = true;
		this.action();
	}

	// Token: 0x04006386 RID: 25478
	public Action action;

	// Token: 0x04006387 RID: 25479
	public JobYieldClass jobYield;

	// Token: 0x04006388 RID: 25480
	public string jobStageName;

	// Token: 0x04006389 RID: 25481
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}

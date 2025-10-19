using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200044D RID: 1101
public class GClass526 : GClass429
{
	// Token: 0x170005C6 RID: 1478
	// (get) Token: 0x060023C9 RID: 9161 RVA: 0x0018EBC0 File Offset: 0x0018CDC0
	// (set) Token: 0x060023CA RID: 9162 RVA: 0x0018EBC8 File Offset: 0x0018CDC8
	public bool CanDropItem { get; set; }

	// Token: 0x060023CB RID: 9163 RVA: 0x0018EBD1 File Offset: 0x0018CDD1
	public GClass526(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060023CC RID: 9164 RVA: 0x0018EBDA File Offset: 0x0018CDDA
	public void Activate()
	{
		this.BotOwner_0.PatrollingData.OnPatrolPointCome += this.method_1;
		this.BotOwner_0.ItemDropper.OnItemDrop += this.method_0;
	}

	// Token: 0x060023CD RID: 9165 RVA: 0x0018EC14 File Offset: 0x0018CE14
	public void method_0(Item obj)
	{
		this.CanDropItem = false;
	}

	// Token: 0x060023CE RID: 9166 RVA: 0x0018EC1D File Offset: 0x0018CE1D
	public void method_1(PatrolPointContainer obj)
	{
		this.CanDropItem = true;
	}

	// Token: 0x060023CF RID: 9167 RVA: 0x0018EC26 File Offset: 0x0018CE26
	public void Dispose()
	{
		this.BotOwner_0.ItemDropper.OnItemDrop -= this.method_0;
		this.BotOwner_0.PatrollingData.OnPatrolPointCome -= this.method_1;
	}

	// Token: 0x04001953 RID: 6483
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}

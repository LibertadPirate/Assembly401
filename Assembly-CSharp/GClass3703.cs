using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;

// Token: 0x02001CB8 RID: 7352
public class GClass3703 : ExfiltrationRequirement
{
	// Token: 0x0600E0B5 RID: 57525 RVA: 0x00597EB4 File Offset: 0x005960B4
	public bool AddOperationAffectRequirement(GEventArgs2 args)
	{
		return args.To.Container.ID == this.RequiredSlot.ToString() || args.Item.StringTemplateId == this.Id;
	}

	// Token: 0x0600E0B6 RID: 57526 RVA: 0x00597F04 File Offset: 0x00596104
	public bool RemoveOperationAffectRequirement(GEventArgs3 args)
	{
		return args.From.Container.ID == this.RequiredSlot.ToString() || args.Item.StringTemplateId == this.Id;
	}

	// Token: 0x0600E0B7 RID: 57527 RVA: 0x00597F54 File Offset: 0x00596154
	public override void Enter(Player player, ExfiltrationPoint point)
	{
		GClass3703.Class2661 @class = new GClass3703.Class2661();
		@class.gclass3703_0 = this;
		@class.point = point;
		@class.player = player;
		@class.addHandler = new Action<GEventArgs2>(@class.method_0);
		@class.removeHandler = new Action<GEventArgs3>(@class.method_1);
		@class.player.InventoryController.AddItemEvent += @class.addHandler;
		@class.player.InventoryController.RemoveItemEvent += @class.removeHandler;
		this.Dictionary_0.Add(@class.player, new Action(@class.method_2));
	}

	// Token: 0x0600E0B8 RID: 57528 RVA: 0x0020D858 File Offset: 0x0020BA58
	public override void Exit(Player player, ExfiltrationPoint point)
	{
		if (this.Dictionary_0.ContainsKey(player))
		{
			this.Dictionary_0[player]();
			this.Dictionary_0.Remove(player);
		}
	}

	// Token: 0x0600E0B9 RID: 57529 RVA: 0x00597FEC File Offset: 0x005961EC
	public override void OnDestroy()
	{
		foreach (KeyValuePair<Player, Action> keyValuePair in this.Dictionary_0)
		{
			keyValuePair.Value();
		}
		this.Dictionary_0.Clear();
	}

	// Token: 0x0400A9C6 RID: 43462
	[NonSerialized]
	public Dictionary<Player, Action> Dictionary_0 = new Dictionary<Player, Action>();

	// Token: 0x0200333C RID: 13116
	[CompilerGenerated]
	public class Class2661
	{
		// Token: 0x0601476C RID: 83820 RVA: 0x002564AD File Offset: 0x002546AD
		public void method_0(GEventArgs2 args)
		{
			if (args.Status == CommandStatus.Succeed && this.gclass3703_0.AddOperationAffectRequirement(args))
			{
				this.point.Proceed(this.player, false);
			}
		}

		// Token: 0x0601476D RID: 83821 RVA: 0x002564D8 File Offset: 0x002546D8
		public void method_1(GEventArgs3 args)
		{
			if (args.Status == CommandStatus.Succeed && this.gclass3703_0.RemoveOperationAffectRequirement(args))
			{
				this.point.Proceed(this.player, false);
			}
		}

		// Token: 0x0601476E RID: 83822 RVA: 0x00256503 File Offset: 0x00254703
		public void method_2()
		{
			this.player.InventoryController.AddItemEvent -= this.addHandler;
			this.player.InventoryController.RemoveItemEvent -= this.removeHandler;
		}

		// Token: 0x040111F2 RID: 70130
		public GClass3703 gclass3703_0;

		// Token: 0x040111F3 RID: 70131
		public ExfiltrationPoint point;

		// Token: 0x040111F4 RID: 70132
		public Player player;

		// Token: 0x040111F5 RID: 70133
		public Action<GEventArgs2> addHandler;

		// Token: 0x040111F6 RID: 70134
		public Action<GEventArgs3> removeHandler;
	}
}

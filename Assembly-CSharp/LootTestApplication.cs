using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.InventoryLogic;

// Token: 0x0200070D RID: 1805
public class LootTestApplication : ClientApplication<BackendDummyClass.GClass2321>
{
	// Token: 0x06003B81 RID: 15233 RVA: 0x0035EA04 File Offset: 0x0035CC04
	public override Task StartTask()
	{
		LootTestApplication.Struct93 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.lootTestApplication_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<LootTestApplication.Struct93>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06003B83 RID: 15235 RVA: 0x0019EF52 File Offset: 0x0019D152
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_1()
	{
		return base.StartTask();
	}

	// Token: 0x0200245F RID: 9311
	[CompilerGenerated]
	[Serializable]
	public class Class505
	{
		// Token: 0x060113E1 RID: 70625 RVA: 0x00233415 File Offset: 0x00231615
		public bool method_0(KeyValuePair<MongoID, ItemTemplate> x)
		{
			return x.Value.Prefab != null;
		}

		// Token: 0x060113E2 RID: 70626 RVA: 0x00233429 File Offset: 0x00231629
		public IEnumerable<ResourceKey> method_1(KeyValuePair<MongoID, ItemTemplate> x)
		{
			return x.Value.AllResources;
		}

		// Token: 0x060113E3 RID: 70627 RVA: 0x00233437 File Offset: 0x00231637
		public string method_2(ResourceKey x)
		{
			return x.path;
		}

		// Token: 0x0400D772 RID: 55154
		public static readonly LootTestApplication.Class505 class505_0 = new LootTestApplication.Class505();

		// Token: 0x0400D773 RID: 55155
		public static Func<KeyValuePair<MongoID, ItemTemplate>, bool> func_0;

		// Token: 0x0400D774 RID: 55156
		public static Func<KeyValuePair<MongoID, ItemTemplate>, IEnumerable<ResourceKey>> func_1;

		// Token: 0x0400D775 RID: 55157
		public static Func<ResourceKey, string> func_2;
	}
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.InventoryLogic;

// Token: 0x020015C6 RID: 5574
public class GClass2656
{
	// Token: 0x0600B03B RID: 45115 RVA: 0x00513A0C File Offset: 0x00511C0C
	public Task ParseAirdropContainerData(byte[] data)
	{
		GClass2656.Struct815 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.data = data;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2656.Struct815>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600B03C RID: 45116 RVA: 0x00513A50 File Offset: 0x00511C50
	public static Task<Item> smethod_0(EFTReaderClass reader)
	{
		GClass2656.Struct816 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Item>.Create();
		@struct.reader = reader;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2656.Struct816>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x02002F1D RID: 12061
	[CompilerGenerated]
	[Serializable]
	public class Class2131
	{
		// Token: 0x0601381A RID: 79898 RVA: 0x0024BCD5 File Offset: 0x00249ED5
		public IEnumerable<ResourceKey> method_0(Item x)
		{
			return x.Template.AllResources;
		}

		// Token: 0x04010452 RID: 66642
		public static readonly GClass2656.Class2131 class2131_0 = new GClass2656.Class2131();

		// Token: 0x04010453 RID: 66643
		public static Func<Item, IEnumerable<ResourceKey>> func_0;
	}

	// Token: 0x02002F1E RID: 12062
	[CompilerGenerated]
	public class Class2132
	{
		// Token: 0x0601381C RID: 79900 RVA: 0x0024BCEA File Offset: 0x00249EEA
		public Item method_0()
		{
			return this.reader.ReadEFTItemDescriptor().Deserialize(null);
		}

		// Token: 0x04010454 RID: 66644
		public EFTReaderClass reader;
	}
}

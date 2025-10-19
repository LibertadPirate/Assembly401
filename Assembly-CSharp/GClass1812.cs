using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Token: 0x02000F9F RID: 3999
public abstract class GClass1812
{
	// Token: 0x06007CC1 RID: 31937 RVA: 0x0046C390 File Offset: 0x0046A590
	public static Task<ItemFactoryClass> CreateItemFactory(this GInterface19 backendSession, ItemFactoryClass itemFactory = null)
	{
		GClass1812.Struct283 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<ItemFactoryClass>.Create();
		@struct.backendSession = backendSession;
		@struct.itemFactory = itemFactory;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1812.Struct283>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06007CC2 RID: 31938 RVA: 0x0046C3DC File Offset: 0x0046A5DC
	public static Task<ItemFactoryClass> CreateItemFactory(this IBackendInterface<ISession> backendSession, ItemFactoryClass itemFactory = null)
	{
		GClass1812.Struct284 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<ItemFactoryClass>.Create();
		@struct.backendSession = backendSession;
		@struct.itemFactory = itemFactory;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1812.Struct284>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06007CC3 RID: 31939 RVA: 0x001CB4DC File Offset: 0x001C96DC
	public static Task<ItemFactoryClass> GetItemFactoryCreationTask(this IBackendInterface<ISession> backendSession, ItemFactoryClass itemFactory = null)
	{
		if (GClass1812.Task_0 == null)
		{
			backendSession.PrepareItemTemplatesForItemFactory(itemFactory);
		}
		return GClass1812.Task_0;
	}

	// Token: 0x06007CC4 RID: 31940 RVA: 0x001CB4F2 File Offset: 0x001C96F2
	public static void FreeItemFactoryCreationTaskLink(this IBackendInterface<ISession> backendSession)
	{
		GClass1812.Task_0 = null;
	}

	// Token: 0x06007CC5 RID: 31941 RVA: 0x0046C428 File Offset: 0x0046A628
	public static Task PrepareItemTemplatesForItemFactory(this IBackendInterface<ISession> backendSession, ItemFactoryClass itemFactory = null)
	{
		GClass1812.Struct285 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.backendSession = backendSession;
		@struct.itemFactory = itemFactory;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass1812.Struct285>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x04006A4E RID: 27214
	[NonSerialized]
	public static Task<ItemFactoryClass> Task_0;

	// Token: 0x02002912 RID: 10514
	[CompilerGenerated]
	public class Class1126
	{
		// Token: 0x060121C8 RID: 74184 RVA: 0x0023CF1D File Offset: 0x0023B11D
		public void method_0()
		{
			this.itemTemplates.Init();
		}

		// Token: 0x0400EBE3 RID: 60387
		public GClass1408 itemTemplates;
	}

	// Token: 0x02002913 RID: 10515
	[CompilerGenerated]
	public class Class1127
	{
		// Token: 0x060121CA RID: 74186 RVA: 0x0023CF32 File Offset: 0x0023B132
		public void method_0()
		{
			this.itemTemplates.Init();
		}

		// Token: 0x0400EBE4 RID: 60388
		public GClass1408 itemTemplates;
	}
}

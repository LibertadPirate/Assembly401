using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

// Token: 0x02001F29 RID: 7977
public class GClass3820<T, U> : GClass3819<T, U> where U : GInterface489
{
	// Token: 0x17002943 RID: 10563
	// (get) Token: 0x0600F5D8 RID: 62936 RVA: 0x0021DA13 File Offset: 0x0021BC13
	// (set) Token: 0x0600F5D9 RID: 62937 RVA: 0x0021DA1B File Offset: 0x0021BC1B
	public Task InitTask { get; set; } = Task.CompletedTask;

	// Token: 0x0600F5DA RID: 62938 RVA: 0x005E9BF8 File Offset: 0x005E7DF8
	public Task InitAsync(IEnumerable<T> items, Func<T, U> templateFactory, Func<T, Transform> container, Action<T, U> showAction)
	{
		GClass3820<T, U>.Struct1159 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3820_0 = this;
		@struct.items = items;
		@struct.templateFactory = templateFactory;
		@struct.container = container;
		@struct.showAction = showAction;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3820<T, U>.Struct1159>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600F5DB RID: 62939 RVA: 0x0021DA24 File Offset: 0x0021BC24
	public void method_5()
	{
		this.Int_0 = 0;
	}

	// Token: 0x0600F5DC RID: 62940 RVA: 0x005E9C5C File Offset: 0x005E7E5C
	public Task method_6()
	{
		GClass3820<T, U>.Struct1158 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3820_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3820<T, U>.Struct1158>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600F5DD RID: 62941 RVA: 0x0021DA2D File Offset: 0x0021BC2D
	public override void Dispose()
	{
		base.Dispose();
		base.Event_0 -= this.method_5;
	}

	// Token: 0x0400BCB9 RID: 48313
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400BCBA RID: 48314
	[CompilerGenerated]
	[NonSerialized]
	public Task Task_0;

	// Token: 0x0200363F RID: 13887
	[CompilerGenerated]
	public class Class3132
	{
		// Token: 0x060150D2 RID: 86226 RVA: 0x007091DC File Offset: 0x007073DC
		public U method_0(T item)
		{
			U template = this.templateFactory(item);
			return this.gclass3820_0.method_2(template);
		}

		// Token: 0x04011CB0 RID: 72880
		public Func<T, U> templateFactory;

		// Token: 0x04011CB1 RID: 72881
		public GClass3820<T, U> gclass3820_0;
	}
}

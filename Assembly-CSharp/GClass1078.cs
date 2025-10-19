using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Bsg.GameSettings;

// Token: 0x02000A28 RID: 2600
public class GClass1078<T, U> : GameSetting<U>
{
	// Token: 0x0600545C RID: 21596 RVA: 0x001B0677 File Offset: 0x001AE877
	public GClass1078(GameSetting<T> baseSetting, Func<T, U> propertyGetter, Func<U, Task> propertySetter) : base(string.Empty, null)
	{
		this.GameSetting_0 = baseSetting;
		this.Func_0 = propertyGetter;
		this.Func_1 = propertySetter;
	}

	// Token: 0x0600545D RID: 21597 RVA: 0x001B069A File Offset: 0x001AE89A
	public override U GetValue()
	{
		return this.Func_0(this.GameSetting_0);
	}

	// Token: 0x0600545E RID: 21598 RVA: 0x001B06B2 File Offset: 0x001AE8B2
	public override Task SetValue(U value)
	{
		return this.Func_1(value);
	}

	// Token: 0x0600545F RID: 21599 RVA: 0x001B06C0 File Offset: 0x001AE8C0
	public override void TakeValueFrom(GameSetting<U> other)
	{
		this.Func_1(other.Value).HandleExceptions();
	}

	// Token: 0x06005460 RID: 21600 RVA: 0x001B06D8 File Offset: 0x001AE8D8
	public override Action Bind(Action<U> handler)
	{
		return this.GameSetting_0.Bind(this.method_0(handler));
	}

	// Token: 0x06005461 RID: 21601 RVA: 0x001B06EC File Offset: 0x001AE8EC
	public override Action Subscribe(Action<U> handler)
	{
		return this.GameSetting_0.Subscribe(this.method_0(handler));
	}

	// Token: 0x06005462 RID: 21602 RVA: 0x001B0700 File Offset: 0x001AE900
	public override Action BindWithoutValue(IHandler handler)
	{
		return this.GameSetting_0.BindWithoutValue(handler);
	}

	// Token: 0x06005463 RID: 21603 RVA: 0x001B070E File Offset: 0x001AE90E
	public override void ResetToDefault()
	{
	}

	// Token: 0x06005464 RID: 21604 RVA: 0x001B0710 File Offset: 0x001AE910
	public override void ForceApply()
	{
		this.GameSetting_0.ForceApply();
	}

	// Token: 0x06005465 RID: 21605 RVA: 0x003DA9F8 File Offset: 0x003D8BF8
	public override bool HasSameValue(GameSetting<U> other)
	{
		if (GameSetting<U>.IsNullable)
		{
			bool flag = base.Value == null;
			bool flag2 = other.Value == null;
			if (flag || flag2)
			{
				return flag == flag2;
			}
		}
		U value = other.Value;
		return value.Equals(base.Value);
	}

	// Token: 0x06005466 RID: 21606 RVA: 0x001B071D File Offset: 0x001AE91D
	public Action<T> method_0(Action<U> handler)
	{
		GClass1078<T, U>.Class771 @class = new GClass1078<T, U>.Class771();
		@class.gclass1078_0 = this;
		@class.handler = handler;
		return new Action<T>(@class.method_0);
	}

	// Token: 0x04004AA2 RID: 19106
	[NonSerialized]
	public Func<T, U> Func_0;

	// Token: 0x04004AA3 RID: 19107
	[NonSerialized]
	public Func<U, Task> Func_1;

	// Token: 0x04004AA4 RID: 19108
	[NonSerialized]
	public GameSetting<T> GameSetting_0;

	// Token: 0x02002671 RID: 9841
	[CompilerGenerated]
	public class Class771
	{
		// Token: 0x060119A4 RID: 72100 RVA: 0x00669B54 File Offset: 0x00667D54
		public void method_0(T baseValue)
		{
			U obj = this.gclass1078_0.Func_0(baseValue);
			Action<U> action = this.handler;
			if (action == null)
			{
				return;
			}
			action(obj);
		}

		// Token: 0x0400E0B7 RID: 57527
		public GClass1078<T, U> gclass1078_0;

		// Token: 0x0400E0B8 RID: 57528
		public Action<U> handler;
	}
}

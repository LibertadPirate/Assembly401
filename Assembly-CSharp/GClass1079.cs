using System;
using System.Threading.Tasks;
using Bsg.GameSettings;
using Diz.Binding;

// Token: 0x02000A2B RID: 2603
public class GClass1079<T> : GInterface62<T>, IBindable<T>
{
	// Token: 0x06005473 RID: 21619 RVA: 0x001B07A6 File Offset: 0x001AE9A6
	public GClass1079(GameSetting<T> gameSetting, Func<T, Task<T>> setter = null)
	{
		this.GameSetting_0 = gameSetting;
		this.Func_0 = (setter ?? new Func<T, Task<T>>(this.method_0));
	}

	// Token: 0x06005474 RID: 21620 RVA: 0x001B07CC File Offset: 0x001AE9CC
	public Action Bind(Action<T> handler)
	{
		return this.GameSetting_0.Bind(handler);
	}

	// Token: 0x06005475 RID: 21621 RVA: 0x001B07DA File Offset: 0x001AE9DA
	public Action Subscribe(Action<T> handler)
	{
		return this.GameSetting_0.Subscribe(handler);
	}

	// Token: 0x06005476 RID: 21622 RVA: 0x001B07E8 File Offset: 0x001AE9E8
	public Action BindWithoutValue(IHandler handler)
	{
		return this.GameSetting_0.BindWithoutValue(handler);
	}

	// Token: 0x17000C42 RID: 3138
	// (get) Token: 0x06005477 RID: 21623 RVA: 0x001B07F6 File Offset: 0x001AE9F6
	public T Value
	{
		get
		{
			return this.GameSetting_0.Value;
		}
	}

	// Token: 0x06005478 RID: 21624 RVA: 0x001B0803 File Offset: 0x001AEA03
	public Task<T> Set(T t)
	{
		return this.Func_0(t);
	}

	// Token: 0x06005479 RID: 21625 RVA: 0x001B0811 File Offset: 0x001AEA11
	public Task<T> method_0(T t)
	{
		this.GameSetting_0.Value = t;
		return Task.FromResult<T>(this.GameSetting_0.Value);
	}

	// Token: 0x04004AA9 RID: 19113
	[NonSerialized]
	public GameSetting<T> GameSetting_0;

	// Token: 0x04004AAA RID: 19114
	[NonSerialized]
	public Func<T, Task<T>> Func_0;
}

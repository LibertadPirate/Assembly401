using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;

// Token: 0x02000A23 RID: 2595
public abstract class GClass1071<T> : GInterface65<T>, IDisposable where T : GClass1081<T>
{
	// Token: 0x17000C37 RID: 3127
	// (get) Token: 0x06005420 RID: 21536 RVA: 0x001B0494 File Offset: 0x001AE694
	// (set) Token: 0x06005421 RID: 21537 RVA: 0x001B049C File Offset: 0x001AE69C
	public bool Boolean_0 { get; set; }

	// Token: 0x17000C38 RID: 3128
	// (get) Token: 0x06005422 RID: 21538 RVA: 0x001B04A5 File Offset: 0x001AE6A5
	public bool IsBound
	{
		get
		{
			return this.Gparam_0 != null;
		}
	}

	// Token: 0x06005423 RID: 21539 RVA: 0x003DA6AC File Offset: 0x003D88AC
	public void BindTo(T settingsGroup, bool previewMode = false)
	{
		if (this.IsBound)
		{
			throw new Exception("This BaseSettingsController for " + typeof(T).Name + " is already bound!");
		}
		this.Gparam_0 = settingsGroup;
		this.Bool_0 = previewMode;
		this.Boolean_0 = true;
		this.CreateBindings();
		this.Boolean_0 = false;
	}

	// Token: 0x06005424 RID: 21540
	public abstract void CreateBindings();

	// Token: 0x06005425 RID: 21541
	public abstract T SettingsGroupFactory();

	// Token: 0x06005426 RID: 21542 RVA: 0x001B04B5 File Offset: 0x001AE6B5
	public void method_0<U>(GameSetting<U> gameSetting, Action<U> handler)
	{
		this.method_2(gameSetting.Bind(handler));
	}

	// Token: 0x06005427 RID: 21543 RVA: 0x001B04C4 File Offset: 0x001AE6C4
	public void method_1<U>(GameSetting<U> gameSetting, Action<U> handler)
	{
		this.method_2(gameSetting.Subscribe(handler));
	}

	// Token: 0x06005428 RID: 21544 RVA: 0x001B04D3 File Offset: 0x001AE6D3
	public void method_2(Action action)
	{
		this.List_0.Add(action);
	}

	// Token: 0x06005429 RID: 21545 RVA: 0x003DA708 File Offset: 0x003D8908
	public void Dispose()
	{
		foreach (Action action in this.List_0)
		{
			action();
		}
		this.Gparam_0 = default(T);
	}

	// Token: 0x0600542A RID: 21546 RVA: 0x001B04E1 File Offset: 0x001AE6E1
	public GClass1071()
	{
	}

	// Token: 0x04004A97 RID: 19095
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x04004A98 RID: 19096
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04004A99 RID: 19097
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04004A9A RID: 19098
	[NonSerialized]
	public List<Action> List_0 = new List<Action>();
}

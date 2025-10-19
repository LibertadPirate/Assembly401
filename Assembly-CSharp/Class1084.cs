using System;
using System.Runtime.CompilerServices;
using System.Threading;
using ChartAndGraph;

// Token: 0x02000F13 RID: 3859
public abstract class Class1084 : GInterface163
{
	// Token: 0x17001105 RID: 4357
	// (get) Token: 0x0600781A RID: 30746 RVA: 0x001C896F File Offset: 0x001C6B6F
	// (set) Token: 0x0600781B RID: 30747 RVA: 0x001C8977 File Offset: 0x001C6B77
	public string Name
	{
		get
		{
			return this.String_0;
		}
		set
		{
			this.String_1 = this.String_0;
			this.String_0 = value;
			if (this.action_0 != null)
			{
				this.action_0(this.String_1, this);
			}
		}
	}

	// Token: 0x17001106 RID: 4358
	// (get) Token: 0x0600781C RID: 30748 RVA: 0x001C89A6 File Offset: 0x001C6BA6
	// (set) Token: 0x0600781D RID: 30749 RVA: 0x001C89AE File Offset: 0x001C6BAE
	public object UserData { get; set; }

	// Token: 0x17001107 RID: 4359
	// (get) Token: 0x0600781E RID: 30750 RVA: 0x001C89B7 File Offset: 0x001C6BB7
	// (set) Token: 0x0600781F RID: 30751 RVA: 0x001C89BF File Offset: 0x001C6BBF
	public ChartDynamicMaterial Material { get; set; }

	// Token: 0x06007820 RID: 30752 RVA: 0x001C89C8 File Offset: 0x001C6BC8
	public Class1084(string name)
	{
		this.String_0 = name;
	}

	// Token: 0x14000193 RID: 403
	// (add) Token: 0x06007821 RID: 30753 RVA: 0x004606F0 File Offset: 0x0045E8F0
	// (remove) Token: 0x06007822 RID: 30754 RVA: 0x00460728 File Offset: 0x0045E928
	public event Action<string, GInterface163> NameChanged
	{
		[CompilerGenerated]
		add
		{
			Action<string, GInterface163> action = this.action_0;
			Action<string, GInterface163> action2;
			do
			{
				action2 = action;
				Action<string, GInterface163> value2 = (Action<string, GInterface163>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string, GInterface163>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, GInterface163> action = this.action_0;
			Action<string, GInterface163> action2;
			do
			{
				action2 = action;
				Action<string, GInterface163> value2 = (Action<string, GInterface163>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string, GInterface163>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06007823 RID: 30755 RVA: 0x001C89D7 File Offset: 0x001C6BD7
	public void CancelNameChange()
	{
		this.String_0 = this.String_1;
	}

	// Token: 0x040065B7 RID: 26039
	[NonSerialized]
	public string String_0;

	// Token: 0x040065B8 RID: 26040
	[NonSerialized]
	public string String_1;

	// Token: 0x040065B9 RID: 26041
	[CompilerGenerated]
	[NonSerialized]
	public object Object_0;

	// Token: 0x040065BA RID: 26042
	[CompilerGenerated]
	[NonSerialized]
	public ChartDynamicMaterial ChartDynamicMaterial_0;

	// Token: 0x040065BB RID: 26043
	[CompilerGenerated]
	private Action<string, GInterface163> action_0;
}

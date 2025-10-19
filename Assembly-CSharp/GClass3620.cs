using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.Dialogs;
using UnityEngine;

// Token: 0x02001C34 RID: 7220
public abstract class GClass3620 : IDisposable
{
	// Token: 0x0600DAF7 RID: 56055 RVA: 0x00208CE6 File Offset: 0x00206EE6
	public GClass3620(GInterface460 context, GClass3665 template)
	{
		this.Context = context;
		this.Template = template;
		this.MongoID_0 = this.Template.Id;
	}

	// Token: 0x14000399 RID: 921
	// (add) Token: 0x0600DAF8 RID: 56056 RVA: 0x00581C38 File Offset: 0x0057FE38
	// (remove) Token: 0x0600DAF9 RID: 56057 RVA: 0x00581C70 File Offset: 0x0057FE70
	public event Action<GClass3625> OnExecuteLine
	{
		[CompilerGenerated]
		add
		{
			Action<GClass3625> action = this.action_0;
			Action<GClass3625> action2;
			do
			{
				action2 = action;
				Action<GClass3625> value2 = (Action<GClass3625>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3625>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass3625> action = this.action_0;
			Action<GClass3625> action2;
			do
			{
				action2 = action;
				Action<GClass3625> value2 = (Action<GClass3625>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3625>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170025CB RID: 9675
	// (get) Token: 0x0600DAFA RID: 56058 RVA: 0x00208D18 File Offset: 0x00206F18
	// (set) Token: 0x0600DAFB RID: 56059 RVA: 0x00208D20 File Offset: 0x00206F20
	public bool IsBlocked { get; set; }

	// Token: 0x170025CC RID: 9676
	// (get) Token: 0x0600DAFC RID: 56060 RVA: 0x00208D29 File Offset: 0x00206F29
	public MongoID Id
	{
		get
		{
			return this.Template.Id;
		}
	}

	// Token: 0x170025CD RID: 9677
	// (get) Token: 0x0600DAFD RID: 56061 RVA: 0x00208D36 File Offset: 0x00206F36
	// (set) Token: 0x0600DAFE RID: 56062 RVA: 0x00208D3E File Offset: 0x00206F3E
	public IEnumerable<GClass3625> Lines { get; set; }

	// Token: 0x170025CE RID: 9678
	// (get) Token: 0x0600DAFF RID: 56063 RVA: 0x00208D47 File Offset: 0x00206F47
	// (set) Token: 0x0600DB00 RID: 56064 RVA: 0x00208D4F File Offset: 0x00206F4F
	public EDialogSide DialogSide { get; set; }

	// Token: 0x0600DB01 RID: 56065 RVA: 0x00581CA8 File Offset: 0x0057FEA8
	public void method_0(IEnumerable<GClass3625> lines)
	{
		this.Lines = lines;
		foreach (GClass3625 line in this.Lines)
		{
			this.method_1(line);
		}
	}

	// Token: 0x0600DB02 RID: 56066 RVA: 0x00581D00 File Offset: 0x0057FF00
	public void method_1(GClass3625 line)
	{
		GClass3620.Class2616 @class = new GClass3620.Class2616();
		@class.line = line;
		@class.gclass3620_0 = this;
		@class.line.OnRedrawDialog += @class.method_1;
		this.CompositeDisposableClass.AddDisposable(new Action(@class.method_0));
	}

	// Token: 0x0600DB03 RID: 56067 RVA: 0x00581D50 File Offset: 0x0057FF50
	public void method_2(GClass3625 line)
	{
		if (this.IsBlocked)
		{
			Debug.LogError(string.Format("Trying to execute line {0} while dialog {1} is blocked", line.Template.Id, this.Id));
			return;
		}
		this.IsBlocked = true;
		Action<GClass3625> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(line);
	}

	// Token: 0x0600DB04 RID: 56068 RVA: 0x00581DA8 File Offset: 0x0057FFA8
	public bool ExecuteLineByIndex(int index)
	{
		if (this.Lines == null)
		{
			return false;
		}
		List<GClass3625> list = this.Lines.ToList<GClass3625>();
		if (index < 0 || index >= list.Count)
		{
			return false;
		}
		GClass3625 gclass = list[index];
		if (!gclass.IsActiveAndInteractive)
		{
			return false;
		}
		gclass.Execute();
		return true;
	}

	// Token: 0x0600DB05 RID: 56069 RVA: 0x00208D58 File Offset: 0x00206F58
	public virtual void Dispose()
	{
		this.CompositeDisposableClass.Dispose();
	}

	// Token: 0x0400A761 RID: 42849
	[CompilerGenerated]
	private Action<GClass3625> action_0;

	// Token: 0x0400A762 RID: 42850
	public readonly GInterface460 Context;

	// Token: 0x0400A763 RID: 42851
	public readonly GClass3665 Template;

	// Token: 0x0400A764 RID: 42852
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A765 RID: 42853
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

	// Token: 0x0400A766 RID: 42854
	[NonSerialized]
	public MongoID MongoID_0;

	// Token: 0x0400A767 RID: 42855
	[CompilerGenerated]
	[NonSerialized]
	public IEnumerable<GClass3625> Ienumerable_0;

	// Token: 0x0400A768 RID: 42856
	[CompilerGenerated]
	[NonSerialized]
	public EDialogSide EdialogSide_0;

	// Token: 0x020032F4 RID: 13044
	[CompilerGenerated]
	public class Class2616
	{
		// Token: 0x0601467A RID: 83578 RVA: 0x00255C02 File Offset: 0x00253E02
		public void method_0()
		{
			this.line.OnRedrawDialog -= this.method_1;
		}

		// Token: 0x0601467B RID: 83579 RVA: 0x00255C1B File Offset: 0x00253E1B
		public void method_1()
		{
			this.gclass3620_0.method_2(this.line);
		}

		// Token: 0x040110C5 RID: 69829
		public GClass3625 line;

		// Token: 0x040110C6 RID: 69830
		public GClass3620 gclass3620_0;
	}
}

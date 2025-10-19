using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Dialogs;
using UnityEngine;

// Token: 0x02001C39 RID: 7225
public abstract class GClass3625
{
	// Token: 0x0600DB2B RID: 56107 RVA: 0x00208FB2 File Offset: 0x002071B2
	public GClass3625(GClass3666 template, GInterface460 context)
	{
		this.Template = template;
		this.GInterface460_0 = context;
	}

	// Token: 0x1400039A RID: 922
	// (add) Token: 0x0600DB2C RID: 56108 RVA: 0x005827D4 File Offset: 0x005809D4
	// (remove) Token: 0x0600DB2D RID: 56109 RVA: 0x0058280C File Offset: 0x00580A0C
	public event Action OnRedrawDialog
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170025D2 RID: 9682
	// (get) Token: 0x0600DB2E RID: 56110 RVA: 0x00208FCF File Offset: 0x002071CF
	public GInterface460 GInterface460_0 { get; }

	// Token: 0x170025D3 RID: 9683
	// (get) Token: 0x0600DB2F RID: 56111 RVA: 0x00208FD7 File Offset: 0x002071D7
	public GClass3666 Template { get; }

	// Token: 0x170025D4 RID: 9684
	// (get) Token: 0x0600DB30 RID: 56112 RVA: 0x00208FDF File Offset: 0x002071DF
	public virtual IReadOnlyList<GClass3629> Actions
	{
		get
		{
			return this.Template.Actions;
		}
	}

	// Token: 0x170025D5 RID: 9685
	// (get) Token: 0x0600DB31 RID: 56113 RVA: 0x00208FEC File Offset: 0x002071EC
	public GClass4067 AnimationData
	{
		get
		{
			return this.Template.AnimationData;
		}
	}

	// Token: 0x170025D6 RID: 9686
	// (get) Token: 0x0600DB32 RID: 56114 RVA: 0x00208FF9 File Offset: 0x002071F9
	public virtual GClass3666.EDialogLineIconType IconType
	{
		get
		{
			return this.Template.IconType;
		}
	}

	// Token: 0x170025D7 RID: 9687
	// (get) Token: 0x0600DB33 RID: 56115 RVA: 0x00209006 File Offset: 0x00207206
	public EDialogSide DialogSide
	{
		get
		{
			return this.Template.DialogSide;
		}
	}

	// Token: 0x170025D8 RID: 9688
	// (get) Token: 0x0600DB34 RID: 56116 RVA: 0x00209013 File Offset: 0x00207213
	public string SpeakerName
	{
		get
		{
			if (this.DialogSide != EDialogSide.Npc)
			{
				return this.GInterface460_0.Profile.Nickname;
			}
			return (this.GInterface460_0.Trader.Id + " Nickname").Localized(null);
		}
	}

	// Token: 0x170025D9 RID: 9689
	// (get) Token: 0x0600DB35 RID: 56117
	public abstract GClass3623 LineTextConstructor { get; }

	// Token: 0x170025DA RID: 9690
	// (get) Token: 0x0600DB36 RID: 56118 RVA: 0x0020904F File Offset: 0x0020724F
	public Sprite Icon
	{
		get
		{
			return EFTHardSettings.Instance.StaticIcons.DialogLineSprites[this.IconType];
		}
	}

	// Token: 0x0600DB37 RID: 56119 RVA: 0x0020906B File Offset: 0x0020726B
	public void Execute()
	{
		this.ExecuteInternal();
	}

	// Token: 0x0600DB38 RID: 56120 RVA: 0x00209073 File Offset: 0x00207273
	public virtual void ExecuteInternal()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0400A771 RID: 42865
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x0400A772 RID: 42866
	public bool IsActiveAndInteractive = true;

	// Token: 0x0400A773 RID: 42867
	[CompilerGenerated]
	[NonSerialized]
	public GInterface460 Ginterface460_0;

	// Token: 0x0400A774 RID: 42868
	[CompilerGenerated]
	[NonSerialized]
	public GClass3666 Gclass3666_0;
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.Communications;
using EFT.UI;
using UnityEngine;

// Token: 0x02001E14 RID: 7700
public abstract class ItemInfoInteractionsAbstractClass<T> : GClass3752 where T : struct, Enum
{
	// Token: 0x140003D7 RID: 983
	// (add) Token: 0x0600EC5B RID: 60507 RVA: 0x005C1504 File Offset: 0x005BF704
	// (remove) Token: 0x0600EC5C RID: 60508 RVA: 0x005C153C File Offset: 0x005BF73C
	public event Action OnRedrawRequired
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140003D8 RID: 984
	// (add) Token: 0x0600EC5D RID: 60509 RVA: 0x005C1574 File Offset: 0x005BF774
	// (remove) Token: 0x0600EC5E RID: 60510 RVA: 0x005C15AC File Offset: 0x005BF7AC
	public event Action OnCloseRequired
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002852 RID: 10322
	// (get) Token: 0x0600EC5F RID: 60511 RVA: 0x002162E1 File Offset: 0x002144E1
	public virtual IEnumerable<T> SubInteractions { get; } = Enumerable.Empty<T>();

	// Token: 0x17002853 RID: 10323
	// (get) Token: 0x0600EC60 RID: 60512 RVA: 0x002162E9 File Offset: 0x002144E9
	public virtual IEnumerable<T> AllInteractions
	{
		get
		{
			return ItemInfoInteractionsAbstractClass<T>.Ienumerable_1;
		}
	}

	// Token: 0x17002854 RID: 10324
	// (get) Token: 0x0600EC61 RID: 60513 RVA: 0x002162F0 File Offset: 0x002144F0
	public virtual bool ExaminationRequired
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17002855 RID: 10325
	// (get) Token: 0x0600EC62 RID: 60514 RVA: 0x002162F3 File Offset: 0x002144F3
	public virtual Dictionary<T, string> CustomNames
	{
		get
		{
			return null;
		}
	}

	// Token: 0x17002856 RID: 10326
	// (get) Token: 0x0600EC63 RID: 60515 RVA: 0x002162F6 File Offset: 0x002144F6
	public IEnumerable<DynamicInteractionClass> DynamicInteractions
	{
		get
		{
			return this.Dictionary_0.Values;
		}
	}

	// Token: 0x17002857 RID: 10327
	// (get) Token: 0x0600EC64 RID: 60516 RVA: 0x00216303 File Offset: 0x00214503
	public virtual bool HasIcons
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17002858 RID: 10328
	// (get) Token: 0x0600EC65 RID: 60517 RVA: 0x00216306 File Offset: 0x00214506
	public virtual bool HasInteractions
	{
		get
		{
			return true;
		}
	}

	// Token: 0x0600EC66 RID: 60518 RVA: 0x00216309 File Offset: 0x00214509
	public ItemInfoInteractionsAbstractClass(ItemUiContext uiContext)
	{
		this.ItemUiContext_0 = uiContext;
	}

	// Token: 0x0600EC67 RID: 60519
	public abstract void ExecuteInteractionInternal(T interaction);

	// Token: 0x0600EC68 RID: 60520
	public abstract bool IsActive(T button);

	// Token: 0x0600EC69 RID: 60521
	public abstract IResult IsInteractive(T button);

	// Token: 0x0600EC6A RID: 60522 RVA: 0x0021632E File Offset: 0x0021452E
	public void method_0()
	{
		Action action_ = this.Action_2;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600EC6B RID: 60523 RVA: 0x00216340 File Offset: 0x00214540
	public void method_1()
	{
		Action action_ = this.Action_3;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600EC6C RID: 60524 RVA: 0x00216352 File Offset: 0x00214552
	public virtual Action SubscribeOnRedraw()
	{
		GClass3752.Event_0 += this.method_0;
		return new Action(this.method_4);
	}

	// Token: 0x0600EC6D RID: 60525 RVA: 0x00216371 File Offset: 0x00214571
	public virtual bool TryGetCustomIcon(T key, out Sprite icon)
	{
		icon = null;
		return false;
	}

	// Token: 0x0600EC6E RID: 60526 RVA: 0x00216377 File Offset: 0x00214577
	public virtual Action SubscribeOnClose()
	{
		GClass3752.Event_0 += this.method_0;
		return new Action(this.method_5);
	}

	// Token: 0x0600EC6F RID: 60527 RVA: 0x005C15E4 File Offset: 0x005BF7E4
	public void method_2(string id, string key, Action callback, Sprite icon = null)
	{
		DynamicInteractionClass dynamicInteractionClass = new DynamicInteractionClass(id, key, callback, icon);
		this.Dictionary_0.Add(dynamicInteractionClass.Key, dynamicInteractionClass);
	}

	// Token: 0x0600EC70 RID: 60528 RVA: 0x00216396 File Offset: 0x00214596
	public void method_3(string key)
	{
		this.Dictionary_0.Remove(key);
	}

	// Token: 0x0600EC71 RID: 60529 RVA: 0x002163A5 File Offset: 0x002145A5
	public virtual void CreateSubInteractions(T parentInteraction, ISubInteractions subInteractionsWrapper)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600EC72 RID: 60530 RVA: 0x002163AC File Offset: 0x002145AC
	public bool HasSubInteractions(T interaction)
	{
		return this.SubInteractions.Contains(interaction);
	}

	// Token: 0x0600EC73 RID: 60531 RVA: 0x005C1610 File Offset: 0x005BF810
	public IResult IsInteractionAvailable(T interaction)
	{
		if (this.IsActive(interaction))
		{
			return this.IsInteractive(interaction);
		}
		return new FailedResult(string.Empty, 0);
	}

	// Token: 0x0600EC74 RID: 60532 RVA: 0x005C163C File Offset: 0x005BF83C
	public bool ExecuteDynamicInteraction(string dynamicInteraction)
	{
		DynamicInteractionClass dynamicInteractionClass;
		if (!this.Dictionary_0.TryGetValue(dynamicInteraction, out dynamicInteractionClass))
		{
			return false;
		}
		dynamicInteractionClass.Execute();
		return true;
	}

	// Token: 0x0600EC75 RID: 60533 RVA: 0x005C1664 File Offset: 0x005BF864
	public bool ExecuteInteraction(T interaction)
	{
		IResult result = this.IsInteractionAvailable(interaction);
		if (result.Succeed)
		{
			this.ExecuteInteractionInternal(interaction);
			return true;
		}
		if (!string.IsNullOrEmpty(result.Error))
		{
			NotificationManagerClass.DisplaySingletonWarningNotification(result.Error.Localized(null), ENotificationDurationType.Default);
		}
		return false;
	}

	// Token: 0x0600EC77 RID: 60535 RVA: 0x002163C6 File Offset: 0x002145C6
	[CompilerGenerated]
	public void method_4()
	{
		GClass3752.Event_0 -= this.method_0;
	}

	// Token: 0x0600EC78 RID: 60536 RVA: 0x002163D9 File Offset: 0x002145D9
	[CompilerGenerated]
	public void method_5()
	{
		GClass3752.Event_0 -= this.method_0;
	}

	// Token: 0x0400B3BD RID: 46013
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_2;

	// Token: 0x0400B3BE RID: 46014
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_3;

	// Token: 0x0400B3BF RID: 46015
	[CompilerGenerated]
	[NonSerialized]
	public IEnumerable<T> Ienumerable_0;

	// Token: 0x0400B3C0 RID: 46016
	[NonSerialized]
	public ItemUiContext ItemUiContext_0;

	// Token: 0x0400B3C1 RID: 46017
	[NonSerialized]
	public Dictionary<string, DynamicInteractionClass> Dictionary_0 = new Dictionary<string, DynamicInteractionClass>();

	// Token: 0x0400B3C2 RID: 46018
	[NonSerialized]
	public static IEnumerable<T> Ienumerable_1 = GClass866<T>.Values;
}

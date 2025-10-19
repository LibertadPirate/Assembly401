using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.Binding;

// Token: 0x02001D4F RID: 7503
public class ActionsReturnClass
{
	// Token: 0x0600E5AB RID: 58795 RVA: 0x00210BE4 File Offset: 0x0020EDE4
	public void InitSelected()
	{
		if (this.Actions.Count == 0)
		{
			return;
		}
		this.SelectedAction = this.Actions.FirstOrDefault(new Func<ActionsTypesClass, bool>(ActionsReturnClass.Class2737.class2737_0.method_0));
	}

	// Token: 0x0600E5AC RID: 58796 RVA: 0x00210C24 File Offset: 0x0020EE24
	public void DefaultSelected()
	{
		if (this.SelectedAction == null)
		{
			this.InitSelected();
		}
	}

	// Token: 0x0600E5AD RID: 58797 RVA: 0x005A9E44 File Offset: 0x005A8044
	public void SelectNextAction()
	{
		if (this.Actions.Count != 0)
		{
			if (!this.Actions.All(new Func<ActionsTypesClass, bool>(ActionsReturnClass.Class2737.class2737_0.method_1)))
			{
				int num = this.Actions.IndexOf(this.SelectedAction);
				do
				{
					num = (num + 1) % this.Actions.Count;
				}
				while (this.Actions[num].Disabled);
				this.SelectAction(this.Actions[num]);
				return;
			}
		}
	}

	// Token: 0x0600E5AE RID: 58798 RVA: 0x005A9ED8 File Offset: 0x005A80D8
	public void SelectPreviousAction()
	{
		if (this.Actions.Count != 0)
		{
			if (!this.Actions.All(new Func<ActionsTypesClass, bool>(ActionsReturnClass.Class2737.class2737_0.method_2)))
			{
				int num = this.Actions.IndexOf(this.SelectedAction);
				do
				{
					num = (num - 1 + this.Actions.Count) % this.Actions.Count;
				}
				while (this.Actions[num].Disabled);
				this.SelectAction(this.Actions[num]);
				return;
			}
		}
	}

	// Token: 0x0600E5AF RID: 58799 RVA: 0x00210C34 File Offset: 0x0020EE34
	public void SelectAction(ActionsTypesClass action)
	{
		this.SelectedAction = action;
		this.CurrentActionChanged.Invoke();
	}

	// Token: 0x0400ADD4 RID: 44500
	public List<ActionsTypesClass> Actions = new List<ActionsTypesClass>();

	// Token: 0x0400ADD5 RID: 44501
	public ActionsTypesClass SelectedAction;

	// Token: 0x0400ADD6 RID: 44502
	public string Error;

	// Token: 0x0400ADD7 RID: 44503
	[NonSerialized]
	public BindableEvent CurrentActionChanged = new BindableEvent();

	// Token: 0x020033A7 RID: 13223
	[CompilerGenerated]
	[Serializable]
	public class Class2737
	{
		// Token: 0x060148FE RID: 84222 RVA: 0x00257357 File Offset: 0x00255557
		public bool method_0(ActionsTypesClass x)
		{
			return !x.Disabled;
		}

		// Token: 0x060148FF RID: 84223 RVA: 0x00257362 File Offset: 0x00255562
		public bool method_1(ActionsTypesClass x)
		{
			return x.Disabled;
		}

		// Token: 0x06014900 RID: 84224 RVA: 0x0025736A File Offset: 0x0025556A
		public bool method_2(ActionsTypesClass x)
		{
			return x.Disabled;
		}

		// Token: 0x0401138E RID: 70542
		public static readonly ActionsReturnClass.Class2737 class2737_0 = new ActionsReturnClass.Class2737();

		// Token: 0x0401138F RID: 70543
		public static Func<ActionsTypesClass, bool> func_0;

		// Token: 0x04011390 RID: 70544
		public static Func<ActionsTypesClass, bool> func_1;

		// Token: 0x04011391 RID: 70545
		public static Func<ActionsTypesClass, bool> func_2;
	}
}

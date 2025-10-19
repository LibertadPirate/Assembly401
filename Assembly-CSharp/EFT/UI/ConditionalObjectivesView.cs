using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Quests;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EEA RID: 7914
	public abstract class ConditionalObjectivesView<TObjectiveView> : UIElement, GInterface487 where TObjectiveView : ObjectiveView<TObjectiveView>
	{
		// Token: 0x0600F372 RID: 62322
		public abstract void CreateViewList(GClass1631 conditions);

		// Token: 0x0600F373 RID: 62323 RVA: 0x0021BB6A File Offset: 0x00219D6A
		public virtual void Show<TConditional>(GClass3999<TConditional> controller, TraderControllerClass itemController, GClass1631 conditions, IConditional conditional) where TConditional : AbstractQuestClass<TConditional>
		{
			this.ItemController = itemController;
			this.iconditional_0 = conditional;
			this.gclass1631_0 = conditions;
			this.list_0.Clear();
			base.ShowGameObject();
			this.method_2(this.gclass1631_0);
			this.method_0();
		}

		// Token: 0x0600F374 RID: 62324 RVA: 0x005DF9E4 File Offset: 0x005DDBE4
		public void method_0()
		{
			foreach (Condition key in this.gclass1631_0)
			{
				ConditionalObjectivesView<TObjectiveView>.Class3084 @class = new ConditionalObjectivesView<TObjectiveView>.Class3084();
				@class.conditionalObjectivesView_0 = this;
				@class.condition = this.iconditional_0.ProgressCheckers[key];
				@class.condition.OnConditionChanged += this.method_1;
				this.list_0.Add(new Action(@class.method_0));
			}
		}

		// Token: 0x0600F375 RID: 62325 RVA: 0x0021BBA5 File Offset: 0x00219DA5
		public void method_1(ConditionProgressChecker obj)
		{
			this.method_2(this.gclass1631_0);
		}

		// Token: 0x0600F376 RID: 62326 RVA: 0x0021BBB3 File Offset: 0x00219DB3
		public void method_2(GClass1631 conditions)
		{
			if (!(this == null) && !(base.gameObject == null) && base.gameObject.activeSelf)
			{
				this.CreateViewList(conditions);
				return;
			}
			Debug.LogWarning("Trying to update conditions while it's not active.");
		}

		// Token: 0x0600F377 RID: 62327 RVA: 0x005DFA80 File Offset: 0x005DDC80
		public static GClass1630<Condition> GetChildConditions(GClass1631 questConditions)
		{
			List<GClass1630<Condition>> list = questConditions.Select(new Func<Condition, GClass1630<Condition>>(ConditionalObjectivesView<TObjectiveView>.Class3083.class3083_0.method_0)).ToList<GClass1630<Condition>>();
			GClass1630<Condition> gclass = new GClass1630<Condition>();
			for (int i = list.Count - 1; i >= 0; i--)
			{
				GClass1630<Condition> gclass2 = list[i];
				for (int j = gclass2.Count - 1; j >= 0; j--)
				{
					Condition newItem = gclass2[j];
					gclass.Add(newItem);
				}
			}
			return gclass;
		}

		// Token: 0x0600F378 RID: 62328 RVA: 0x0021BBEB File Offset: 0x00219DEB
		public void CloseView()
		{
			this.Close();
		}

		// Token: 0x0600F379 RID: 62329 RVA: 0x005DFB04 File Offset: 0x005DDD04
		public override void Close()
		{
			foreach (Action action in this.list_0)
			{
				action();
			}
			if (this.ViewList != null)
			{
				this.ViewList.Dispose();
			}
			this.list_0.Clear();
			base.Close();
		}

		// Token: 0x0600F37A RID: 62330 RVA: 0x0021BBF3 File Offset: 0x00219DF3
		public ConditionalObjectivesView()
		{
		}

		// Token: 0x0400BA52 RID: 47698
		[SerializeField]
		protected RectTransform _container;

		// Token: 0x0400BA53 RID: 47699
		private IConditional iconditional_0;

		// Token: 0x0400BA54 RID: 47700
		private GClass1631 gclass1631_0 = new GClass1631();

		// Token: 0x0400BA55 RID: 47701
		private readonly List<Action> list_0 = new List<Action>();

		// Token: 0x0400BA56 RID: 47702
		protected TraderControllerClass ItemController;

		// Token: 0x0400BA57 RID: 47703
		protected GClass3822<Condition, TObjectiveView> ViewList;

		// Token: 0x020035DB RID: 13787
		[CompilerGenerated]
		[Serializable]
		public class Class3083
		{
			// Token: 0x06014FC9 RID: 85961 RVA: 0x0025BFE0 File Offset: 0x0025A1E0
			public GClass1630<Condition> method_0(Condition x)
			{
				return x.ChildConditions;
			}

			// Token: 0x04011B3D RID: 72509
			public static readonly ConditionalObjectivesView<TObjectiveView>.Class3083 class3083_0 = new ConditionalObjectivesView<TObjectiveView>.Class3083();

			// Token: 0x04011B3E RID: 72510
			public static Func<Condition, GClass1630<Condition>> func_0;
		}

		// Token: 0x020035DC RID: 13788
		[CompilerGenerated]
		public class Class3084
		{
			// Token: 0x06014FCB RID: 85963 RVA: 0x0025BFF0 File Offset: 0x0025A1F0
			public void method_0()
			{
				this.condition.OnConditionChanged -= this.conditionalObjectivesView_0.method_1;
			}

			// Token: 0x04011B3F RID: 72511
			public ConditionProgressChecker condition;

			// Token: 0x04011B40 RID: 72512
			public ConditionalObjectivesView<T> conditionalObjectivesView_0;
		}
	}
}

using System;
using System.Runtime.CompilerServices;

// Token: 0x02000CCB RID: 3275
public abstract class GClass1323
{
	// Token: 0x06006550 RID: 25936 RVA: 0x001BBC68 File Offset: 0x001B9E68
	public static void AddParameter(this FastAnimatorControllerClass controllerData, SpeedAnimParamClass parameter)
	{
		controllerData.List_0.Add(parameter);
		parameter.FastAnimatorControllerClass = controllerData;
	}

	// Token: 0x06006551 RID: 25937 RVA: 0x001BBC7D File Offset: 0x001B9E7D
	public static void RemoveParameter(this FastAnimatorControllerClass controllerData, SpeedAnimParamClass parameter)
	{
		controllerData.List_0.Remove(parameter);
		parameter.FastAnimatorControllerClass = null;
	}

	// Token: 0x06006552 RID: 25938 RVA: 0x001BBC93 File Offset: 0x001B9E93
	public static void AddLayer(this FastAnimatorControllerClass controllerData, GClass1316 layerStateMachine)
	{
		controllerData.List_1.Add(layerStateMachine);
		layerStateMachine.FastAnimatorControllerClass = controllerData;
	}

	// Token: 0x06006553 RID: 25939 RVA: 0x001BBCA8 File Offset: 0x001B9EA8
	public static void RemoveLayer(this FastAnimatorControllerClass controllerData, GClass1316 layerStateMachine)
	{
		controllerData.List_1.Remove(layerStateMachine);
		layerStateMachine.FastAnimatorControllerClass = null;
	}

	// Token: 0x06006554 RID: 25940 RVA: 0x00420B2C File Offset: 0x0041ED2C
	public static void AddStateMachine(this GClass1315 parentInnerStateMachine, GClass1317 childInnerStateMachine)
	{
		if (GClass1323.smethod_0(parentInnerStateMachine, childInnerStateMachine))
		{
			parentInnerStateMachine.List_0.Add(childInnerStateMachine);
			parentInnerStateMachine.List_0.Sort(new Comparison<GClass1315>(GClass1323.Class905.class905_0.method_0));
			childInnerStateMachine.Gclass1315_0 = parentInnerStateMachine;
		}
	}

	// Token: 0x06006555 RID: 25941 RVA: 0x001BBCBE File Offset: 0x001B9EBE
	public static bool smethod_0(GClass1315 parent, GClass1317 child)
	{
		return true;
	}

	// Token: 0x06006556 RID: 25942 RVA: 0x001BBCC1 File Offset: 0x001B9EC1
	public static void RemoveStateMachine(this GClass1315 innerStateMachine, GClass1317 layerStateMachine)
	{
		innerStateMachine.List_0.Remove(layerStateMachine);
		layerStateMachine.Gclass1315_0 = null;
	}

	// Token: 0x06006557 RID: 25943 RVA: 0x001BBCD7 File Offset: 0x001B9ED7
	public static void AddState(this GClass1315 stateMachine, CurrentStateAbstractClass state)
	{
		stateMachine.List_1.Add(state);
		state.Gclass1313_0 = stateMachine;
	}

	// Token: 0x06006558 RID: 25944 RVA: 0x001BBCEC File Offset: 0x001B9EEC
	public static void SortStates(this GClass1315 stateMachine)
	{
		stateMachine.List_1.Sort(new Comparison<CurrentStateAbstractClass>(GClass1323.Class905.class905_0.method_1));
	}

	// Token: 0x06006559 RID: 25945 RVA: 0x001BBD18 File Offset: 0x001B9F18
	public static void RemoveState(this GClass1315 stateMachine, CurrentStateAbstractClass state)
	{
		stateMachine.List_1.Remove(state);
		state.Gclass1313_0 = null;
	}

	// Token: 0x0600655A RID: 25946 RVA: 0x00420B80 File Offset: 0x0041ED80
	public static void AddTransition(this CurrentStateAbstractClass stateMachine, TransitionClass transition)
	{
		stateMachine.List_0.Add(transition);
		if (transition.HasExitTime)
		{
			stateMachine._outTransitions__WITH_EXIT_TIME.Add(transition);
		}
		else
		{
			stateMachine._outTransitions__NO_EXIT_TIME.Add(transition);
		}
		for (int i = 0; i < stateMachine.List_0.Count; i++)
		{
			stateMachine.List_0[i].OrderIndex = i;
		}
	}

	// Token: 0x0600655B RID: 25947 RVA: 0x001BBD2E File Offset: 0x001B9F2E
	public static void SortTransitions(this CurrentStateAbstractClass stateMachine)
	{
		stateMachine.List_0.Sort(new Comparison<TransitionClass>(GClass1323.Class905.class905_0.method_2));
	}

	// Token: 0x0600655C RID: 25948 RVA: 0x001BBD5A File Offset: 0x001B9F5A
	public static void RemoveTransition(this CurrentStateAbstractClass stateMachine, TransitionClass transition)
	{
		stateMachine.List_0.Remove(transition);
		if (transition.HasExitTime)
		{
			stateMachine._outTransitions__WITH_EXIT_TIME.Remove(transition);
			return;
		}
		stateMachine._outTransitions__NO_EXIT_TIME.Remove(transition);
	}

	// Token: 0x0600655D RID: 25949 RVA: 0x00420BE4 File Offset: 0x0041EDE4
	public static void AddBehavior(this GClass1312 abstractState, GClass1328 behavior)
	{
		int behaviorsCount = abstractState.BehaviorsCount;
		Array.Resize<GClass1328>(ref abstractState.Gclass1328_0, behaviorsCount + 1);
		abstractState.Gclass1328_0[behaviorsCount] = behavior;
	}

	// Token: 0x02002762 RID: 10082
	[CompilerGenerated]
	[Serializable]
	public class Class905
	{
		// Token: 0x06011C32 RID: 72754 RVA: 0x00238D5D File Offset: 0x00236F5D
		public int method_0(GClass1315 m1, GClass1315 m2)
		{
			return string.CompareOrdinal(m1.Name, m2.Name);
		}

		// Token: 0x06011C33 RID: 72755 RVA: 0x00238D70 File Offset: 0x00236F70
		public int method_1(CurrentStateAbstractClass s1, CurrentStateAbstractClass s2)
		{
			return string.CompareOrdinal(s1.Name, s2.Name);
		}

		// Token: 0x06011C34 RID: 72756 RVA: 0x00238D83 File Offset: 0x00236F83
		public int method_2(TransitionClass t1, TransitionClass t2)
		{
			return string.CompareOrdinal(t1.DestinationState.Name, t2.DestinationState.Name);
		}

		// Token: 0x0400E481 RID: 58497
		public static readonly GClass1323.Class905 class905_0 = new GClass1323.Class905();

		// Token: 0x0400E482 RID: 58498
		public static Comparison<GClass1315> comparison_0;

		// Token: 0x0400E483 RID: 58499
		public static Comparison<CurrentStateAbstractClass> comparison_1;

		// Token: 0x0400E484 RID: 58500
		public static Comparison<TransitionClass> comparison_2;
	}
}

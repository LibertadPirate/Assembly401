using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020005F7 RID: 1527
public class TriggerColliderSearcher : MonoBehaviour
{
	// Token: 0x1400009B RID: 155
	// (add) Token: 0x060031D5 RID: 12757 RVA: 0x00337F10 File Offset: 0x00336110
	// (remove) Token: 0x060031D6 RID: 12758 RVA: 0x00337F64 File Offset: 0x00336164
	public event Action<IPhysicsTrigger> OnEnter
	{
		add
		{
			foreach (TriggerColliderSearcher.Class422 @class in this.list_0)
			{
				@class.OnEnter += value;
			}
		}
		remove
		{
			foreach (TriggerColliderSearcher.Class422 @class in this.list_0)
			{
				@class.OnEnter -= value;
			}
		}
	}

	// Token: 0x1400009C RID: 156
	// (add) Token: 0x060031D7 RID: 12759 RVA: 0x00337FB8 File Offset: 0x003361B8
	// (remove) Token: 0x060031D8 RID: 12760 RVA: 0x0033800C File Offset: 0x0033620C
	public event Action<IPhysicsTrigger> OnExit
	{
		add
		{
			foreach (TriggerColliderSearcher.Class422 @class in this.list_0)
			{
				@class.OnExit += value;
			}
		}
		remove
		{
			foreach (TriggerColliderSearcher.Class422 @class in this.list_0)
			{
				@class.OnExit -= value;
			}
		}
	}

	// Token: 0x17000849 RID: 2121
	// (get) Token: 0x060031D9 RID: 12761 RVA: 0x00197D2F File Offset: 0x00195F2F
	// (set) Token: 0x060031DA RID: 12762 RVA: 0x00338060 File Offset: 0x00336260
	public Transform OverrideTransformPosition
	{
		get
		{
			return this.transform_0;
		}
		set
		{
			this.transform_0 = value;
			foreach (TriggerColliderSearcher.Class422 @class in this.list_0)
			{
				@class.OverrideTransformPosition = this.transform_0;
			}
		}
	}

	// Token: 0x1700084A RID: 2122
	// (get) Token: 0x060031DB RID: 12763 RVA: 0x00197D37 File Offset: 0x00195F37
	// (set) Token: 0x060031DC RID: 12764 RVA: 0x00197D3F File Offset: 0x00195F3F
	public bool IsInited { get; set; }

	// Token: 0x060031DD RID: 12765 RVA: 0x003380C0 File Offset: 0x003362C0
	public void Init(Collider collider, LayerMask castLayerMask)
	{
		this._collider = collider;
		this._castLayerMask = castLayerMask;
		this.list_0.Clear();
		this.class422_0 = new TriggerColliderSearcher.Class422("DefaultCore", this._collider, 9999f);
		this.list_0.Add(this.class422_0);
		if ((this._castLayerMask & LayerMaskClass.DisablerCullingObjectLayerMask) != 0)
		{
			this.class422_1 = new TriggerColliderSearcher.Class422("HoboCore", this._collider, EFTHardSettings.Instance.HoboCastTimeBreakInterval);
			this.list_0.Add(this.class422_1);
		}
		this.IsInited = true;
	}

	// Token: 0x060031DE RID: 12766 RVA: 0x00338160 File Offset: 0x00336360
	public void ConnectToCharacterController(ICharacterController characterController)
	{
		this.icharacterController_0 = characterController;
		foreach (TriggerColliderSearcher.Class422 @class in this.list_0)
		{
			@class.Connect(new Func<Bounds>(this.method_0));
		}
	}

	// Token: 0x060031DF RID: 12767 RVA: 0x003381C4 File Offset: 0x003363C4
	public void ManualUpdate(float deltaTime, bool isCloseToCamera = true)
	{
		if (!this.IsEnabled)
		{
			return;
		}
		EFTPhysicsClass.GClass747.EWorldType eworldType = EFTPhysicsClass.GClass747.EWorldType.VolumePropagationAndEnvironmentSwitcherTriggers;
		if (isCloseToCamera)
		{
			eworldType |= EFTPhysicsClass.GClass747.EWorldType.Default;
		}
		this.class422_0.ManualUpdate(eworldType, this._castLayerMask);
		TriggerColliderSearcher.Class422 @class = this.class422_1;
		if (@class == null)
		{
			return;
		}
		@class.ManualUpdate(EFTPhysicsClass.GClass747.EWorldType.DisablerCullingObjectTriggers, this._castLayerMask);
	}

	// Token: 0x060031E1 RID: 12769 RVA: 0x00197D5B File Offset: 0x00195F5B
	[CompilerGenerated]
	public Bounds method_0()
	{
		return this.icharacterController_0.bounds;
	}

	// Token: 0x04002756 RID: 10070
	public const int MAX_COLLIDERS = 512;

	// Token: 0x04002757 RID: 10071
	public const int MAX_WORLDS_COLLIDERS = 8;

	// Token: 0x04002758 RID: 10072
	[SerializeField]
	private Collider _collider;

	// Token: 0x04002759 RID: 10073
	[SerializeField]
	private LayerMask _castLayerMask;

	// Token: 0x0400275A RID: 10074
	private ICharacterController icharacterController_0;

	// Token: 0x0400275B RID: 10075
	private Transform transform_0;

	// Token: 0x0400275C RID: 10076
	private TriggerColliderSearcher.Class422 class422_0;

	// Token: 0x0400275D RID: 10077
	[CanBeNull]
	private TriggerColliderSearcher.Class422 class422_1;

	// Token: 0x0400275E RID: 10078
	private List<TriggerColliderSearcher.Class422> list_0 = new List<TriggerColliderSearcher.Class422>();

	// Token: 0x0400275F RID: 10079
	public bool IsEnabled;

	// Token: 0x04002760 RID: 10080
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x020023C4 RID: 9156
	public class Class422
	{
		// Token: 0x14000475 RID: 1141
		// (add) Token: 0x0601122E RID: 70190 RVA: 0x00650FF8 File Offset: 0x0064F1F8
		// (remove) Token: 0x0601122F RID: 70191 RVA: 0x00651030 File Offset: 0x0064F230
		public event Action<IPhysicsTrigger> OnEnter
		{
			[CompilerGenerated]
			add
			{
				Action<IPhysicsTrigger> action = this.action_0;
				Action<IPhysicsTrigger> action2;
				do
				{
					action2 = action;
					Action<IPhysicsTrigger> value2 = (Action<IPhysicsTrigger>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<IPhysicsTrigger>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<IPhysicsTrigger> action = this.action_0;
				Action<IPhysicsTrigger> action2;
				do
				{
					action2 = action;
					Action<IPhysicsTrigger> value2 = (Action<IPhysicsTrigger>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<IPhysicsTrigger>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x14000476 RID: 1142
		// (add) Token: 0x06011230 RID: 70192 RVA: 0x00651068 File Offset: 0x0064F268
		// (remove) Token: 0x06011231 RID: 70193 RVA: 0x006510A0 File Offset: 0x0064F2A0
		public event Action<IPhysicsTrigger> OnExit
		{
			[CompilerGenerated]
			add
			{
				Action<IPhysicsTrigger> action = this.action_1;
				Action<IPhysicsTrigger> action2;
				do
				{
					action2 = action;
					Action<IPhysicsTrigger> value2 = (Action<IPhysicsTrigger>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<IPhysicsTrigger>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<IPhysicsTrigger> action = this.action_1;
				Action<IPhysicsTrigger> action2;
				do
				{
					action2 = action;
					Action<IPhysicsTrigger> value2 = (Action<IPhysicsTrigger>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<IPhysicsTrigger>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06011232 RID: 70194 RVA: 0x006510D8 File Offset: 0x0064F2D8
		public Class422(string name, Collider collider, float timeBreakerInterval = 9999f)
		{
			this.String_0 = name;
			this.Collider_0 = collider;
			this.Ienumerator_0 = this.method_0();
			this.Long_0 = (long)(timeBreakerInterval * 10000f);
			this.Collider_2 = new Collider[8][];
			for (int i = 0; i < 8; i++)
			{
				this.Collider_2[i] = new Collider[512];
			}
		}

		// Token: 0x06011233 RID: 70195 RVA: 0x00232310 File Offset: 0x00230510
		public void Connect(Func<Bounds> boundsGetter)
		{
			this.Func_0 = boundsGetter;
		}

		// Token: 0x06011234 RID: 70196 RVA: 0x006511A8 File Offset: 0x0064F3A8
		public void ManualUpdate(EFTPhysicsClass.GClass747.EWorldType physicsWorldTypeMask, LayerMask castLayerMask)
		{
			this.EworldType_0 = physicsWorldTypeMask;
			this.LayerMask_0 = castLayerMask;
			this.Ienumerator_0.MoveNext();
			for (int i = 0; i < this.List_1.Count; i++)
			{
				Collider collider = this.List_1[i];
				this.method_3(collider);
			}
		}

		// Token: 0x06011235 RID: 70197 RVA: 0x00232319 File Offset: 0x00230519
		public IEnumerator method_0()
		{
			TriggerColliderSearcher.Class422.Class423 @class = new TriggerColliderSearcher.Class422.Class423(0);
			@class.class422_0 = this;
			return @class;
		}

		// Token: 0x06011236 RID: 70198 RVA: 0x006511FC File Offset: 0x0064F3FC
		public void method_1(Collider collider)
		{
			this.List_0.Add(collider);
			bool flag = false;
			collider.GetComponents(typeof(IPhysicsTrigger), this.List_2);
			List<IPhysicsTrigger> list = this.Gclass834_0.Withdraw();
			int i = 0;
			while (i < this.List_2.Count)
			{
				IPhysicsTrigger physicsTrigger = this.List_2[i] as IPhysicsTrigger;
				list.Add(physicsTrigger);
				if (physicsTrigger is IPhysicsTriggerWithStay)
				{
					flag = true;
				}
				try
				{
					physicsTrigger.OnTriggerEnter(this.Collider_0);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
				try
				{
					IL_79:
					Action<IPhysicsTrigger> action = this.action_0;
					if (action != null)
					{
						action(physicsTrigger);
					}
				}
				catch (Exception exception2)
				{
					UnityEngine.Debug.LogException(exception2);
				}
				i++;
				continue;
				goto IL_79;
			}
			this.Dictionary_0[collider] = list;
			if (flag)
			{
				this.List_1.Add(collider);
			}
		}

		// Token: 0x06011237 RID: 70199 RVA: 0x006512E0 File Offset: 0x0064F4E0
		public void method_2(Collider collider, int index)
		{
			this.List_0.RemoveAt(index);
			this.List_1.Remove(collider);
			List<IPhysicsTrigger> list = this.Dictionary_0[collider];
			int i = 0;
			while (i < list.Count)
			{
				IPhysicsTrigger physicsTrigger = list[i];
				try
				{
					physicsTrigger.OnTriggerExit(this.Collider_0);
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception);
				}
				try
				{
					IL_4E:
					Action<IPhysicsTrigger> action = this.action_1;
					if (action != null)
					{
						action(physicsTrigger);
					}
				}
				catch (Exception exception2)
				{
					UnityEngine.Debug.LogException(exception2);
				}
				i++;
				continue;
				goto IL_4E;
			}
			this.Gclass834_0.Return(list);
			this.Dictionary_0.Remove(collider);
		}

		// Token: 0x06011238 RID: 70200 RVA: 0x00651394 File Offset: 0x0064F594
		public void method_3(Collider collider)
		{
			List<IPhysicsTrigger> list = this.Dictionary_0[collider];
			for (int i = 0; i < list.Count; i++)
			{
				IPhysicsTriggerWithStay physicsTriggerWithStay = list[i] as IPhysicsTriggerWithStay;
				if (physicsTriggerWithStay != null)
				{
					try
					{
						physicsTriggerWithStay.OnTriggerStay(this.Collider_0, collider);
					}
					catch (Exception exception)
					{
						UnityEngine.Debug.LogException(exception);
					}
				}
			}
		}

		// Token: 0x0400D558 RID: 54616
		[NonSerialized]
		public string String_0;

		// Token: 0x0400D559 RID: 54617
		[NonSerialized]
		public Collider Collider_0;

		// Token: 0x0400D55A RID: 54618
		[NonSerialized]
		public LayerMask LayerMask_0;

		// Token: 0x0400D55B RID: 54619
		[NonSerialized]
		public Func<Bounds> Func_0;

		// Token: 0x0400D55C RID: 54620
		public Transform OverrideTransformPosition;

		// Token: 0x0400D55D RID: 54621
		[NonSerialized]
		public EFTPhysicsClass.GClass747.EWorldType EworldType_0;

		// Token: 0x0400D55E RID: 54622
		[NonSerialized]
		public Collider[] Collider_1 = new Collider[512];

		// Token: 0x0400D55F RID: 54623
		[NonSerialized]
		public Collider[][] Collider_2;

		// Token: 0x0400D560 RID: 54624
		[NonSerialized]
		public List<Collider> List_0 = new List<Collider>(512);

		// Token: 0x0400D561 RID: 54625
		[NonSerialized]
		public List<Collider> List_1 = new List<Collider>(512);

		// Token: 0x0400D562 RID: 54626
		[NonSerialized]
		public Dictionary<Collider, List<IPhysicsTrigger>> Dictionary_0 = new Dictionary<Collider, List<IPhysicsTrigger>>(512);

		// Token: 0x0400D563 RID: 54627
		[NonSerialized]
		public GClass834<IPhysicsTrigger> Gclass834_0 = new GClass834<IPhysicsTrigger>(512, 2);

		// Token: 0x0400D564 RID: 54628
		[NonSerialized]
		public List<Component> List_2 = new List<Component>(4);

		// Token: 0x0400D565 RID: 54629
		[CompilerGenerated]
		private Action<IPhysicsTrigger> action_0;

		// Token: 0x0400D566 RID: 54630
		[CompilerGenerated]
		private Action<IPhysicsTrigger> action_1;

		// Token: 0x0400D567 RID: 54631
		[NonSerialized]
		public IEnumerator Ienumerator_0;

		// Token: 0x0400D568 RID: 54632
		[NonSerialized]
		public long Long_0;

		// Token: 0x0400D569 RID: 54633
		[NonSerialized]
		public Stopwatch Stopwatch_0 = new Stopwatch();
	}
}

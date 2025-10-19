using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

// Token: 0x020006EE RID: 1774
public class GClass875
{
	// Token: 0x06003A80 RID: 14976 RVA: 0x0019E450 File Offset: 0x0019C650
	public static bool Add(GuidComponent guidComponent)
	{
		if (GClass875.Gclass875_0 == null)
		{
			GClass875.Gclass875_0 = new GClass875();
		}
		return GClass875.Gclass875_0.method_0(guidComponent);
	}

	// Token: 0x06003A81 RID: 14977 RVA: 0x0019E46E File Offset: 0x0019C66E
	public static void Remove(Guid guid)
	{
		if (GClass875.Gclass875_0 == null)
		{
			GClass875.Gclass875_0 = new GClass875();
		}
		GClass875.Gclass875_0.method_1(guid);
	}

	// Token: 0x06003A82 RID: 14978 RVA: 0x0019E48C File Offset: 0x0019C68C
	public static GameObject ResolveGuid(Guid guid, Action<GameObject> onAddCallback, Action onRemoveCallback)
	{
		if (GClass875.Gclass875_0 == null)
		{
			GClass875.Gclass875_0 = new GClass875();
		}
		return GClass875.Gclass875_0.method_2(guid, onAddCallback, onRemoveCallback);
	}

	// Token: 0x06003A83 RID: 14979 RVA: 0x0019E4AC File Offset: 0x0019C6AC
	public static GameObject ResolveGuid(Guid guid, Action onDestroyCallback)
	{
		if (GClass875.Gclass875_0 == null)
		{
			GClass875.Gclass875_0 = new GClass875();
		}
		return GClass875.Gclass875_0.method_2(guid, null, onDestroyCallback);
	}

	// Token: 0x06003A84 RID: 14980 RVA: 0x0019E4CC File Offset: 0x0019C6CC
	public static GameObject ResolveGuid(Guid guid)
	{
		if (GClass875.Gclass875_0 == null)
		{
			GClass875.Gclass875_0 = new GClass875();
		}
		return GClass875.Gclass875_0.method_2(guid, null, null);
	}

	// Token: 0x06003A85 RID: 14981 RVA: 0x0019E4EC File Offset: 0x0019C6EC
	public GClass875()
	{
		this.Dictionary_0 = new Dictionary<Guid, GClass875.Struct92>();
	}

	// Token: 0x06003A86 RID: 14982 RVA: 0x00353C84 File Offset: 0x00351E84
	public bool method_0(GuidComponent guidComponent)
	{
		Guid guid = guidComponent.GetGuid();
		GClass875.Struct92 @struct = new GClass875.Struct92(guidComponent);
		if (!this.Dictionary_0.ContainsKey(guid))
		{
			this.Dictionary_0.Add(guid, @struct);
			return true;
		}
		GClass875.Struct92 struct2 = this.Dictionary_0[guid];
		if (struct2.go != null && struct2.go != guidComponent.gameObject)
		{
			if (!Application.isPlaying)
			{
				Debug.LogWarningFormat(guidComponent, "Guid Collision Detected while creating {0}.\nAssigning new Guid.", new object[]
				{
					(guidComponent != null) ? guidComponent.name : "NULL"
				});
			}
			return false;
		}
		struct2.go = @struct.go;
		struct2.HandleAddCallback();
		this.Dictionary_0[guid] = struct2;
		return true;
	}

	// Token: 0x06003A87 RID: 14983 RVA: 0x00353D40 File Offset: 0x00351F40
	public void method_1(Guid guid)
	{
		GClass875.Struct92 @struct;
		if (this.Dictionary_0.TryGetValue(guid, out @struct))
		{
			@struct.HandleRemoveCallback();
		}
		this.Dictionary_0.Remove(guid);
	}

	// Token: 0x06003A88 RID: 14984 RVA: 0x00353D74 File Offset: 0x00351F74
	public GameObject method_2(Guid guid, Action<GameObject> onAddCallback, Action onRemoveCallback)
	{
		GClass875.Struct92 @struct;
		if (this.Dictionary_0.TryGetValue(guid, out @struct))
		{
			if (onAddCallback != null)
			{
				@struct.OnAdd += onAddCallback;
			}
			if (onRemoveCallback != null)
			{
				@struct.OnRemove += onRemoveCallback;
			}
			this.Dictionary_0[guid] = @struct;
			return @struct.go;
		}
		if (onAddCallback != null)
		{
			@struct.OnAdd += onAddCallback;
		}
		if (onRemoveCallback != null)
		{
			@struct.OnRemove += onRemoveCallback;
		}
		this.Dictionary_0.Add(guid, @struct);
		return null;
	}

	// Token: 0x04002ED2 RID: 11986
	[NonSerialized]
	public static GClass875 Gclass875_0;

	// Token: 0x04002ED3 RID: 11987
	[NonSerialized]
	public Dictionary<Guid, GClass875.Struct92> Dictionary_0;

	// Token: 0x02002442 RID: 9282
	public struct Struct92
	{
		// Token: 0x1400047D RID: 1149
		// (add) Token: 0x060113BA RID: 70586 RVA: 0x006544C0 File Offset: 0x006526C0
		// (remove) Token: 0x060113BB RID: 70587 RVA: 0x006544F8 File Offset: 0x006526F8
		public event Action<GameObject> OnAdd
		{
			[CompilerGenerated]
			add
			{
				Action<GameObject> action = this.action_0;
				Action<GameObject> action2;
				do
				{
					action2 = action;
					Action<GameObject> value2 = (Action<GameObject>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<GameObject>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<GameObject> action = this.action_0;
				Action<GameObject> action2;
				do
				{
					action2 = action;
					Action<GameObject> value2 = (Action<GameObject>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<GameObject>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400047E RID: 1150
		// (add) Token: 0x060113BC RID: 70588 RVA: 0x00654530 File Offset: 0x00652730
		// (remove) Token: 0x060113BD RID: 70589 RVA: 0x00654568 File Offset: 0x00652768
		public event Action OnRemove
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x060113BE RID: 70590 RVA: 0x00233315 File Offset: 0x00231515
		public Struct92(GuidComponent comp)
		{
			this.go = comp.gameObject;
			this.action_1 = null;
			this.action_0 = null;
		}

		// Token: 0x060113BF RID: 70591 RVA: 0x00233331 File Offset: 0x00231531
		public void HandleAddCallback()
		{
			if (this.action_0 != null)
			{
				this.action_0(this.go);
			}
		}

		// Token: 0x060113C0 RID: 70592 RVA: 0x0023334C File Offset: 0x0023154C
		public void HandleRemoveCallback()
		{
			if (this.action_1 != null)
			{
				this.action_1();
			}
		}

		// Token: 0x0400D700 RID: 55040
		public GameObject go;

		// Token: 0x0400D701 RID: 55041
		[CompilerGenerated]
		private Action<GameObject> action_0;

		// Token: 0x0400D702 RID: 55042
		[CompilerGenerated]
		private Action action_1;
	}
}

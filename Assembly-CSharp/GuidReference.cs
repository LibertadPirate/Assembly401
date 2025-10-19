using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020006EF RID: 1775
[Serializable]
public class GuidReference : ISerializationCallbackReceiver
{
	// Token: 0x17000955 RID: 2389
	// (get) Token: 0x06003A89 RID: 14985 RVA: 0x0019E4FF File Offset: 0x0019C6FF
	public byte[] AsBytes
	{
		get
		{
			return this.serializedGuid;
		}
	}

	// Token: 0x17000956 RID: 2390
	// (get) Token: 0x06003A8A RID: 14986 RVA: 0x0019E507 File Offset: 0x0019C707
	public Guid ObjectGuid
	{
		get
		{
			return this.Guid;
		}
	}

	// Token: 0x17000957 RID: 2391
	// (get) Token: 0x06003A8B RID: 14987 RVA: 0x0019E50F File Offset: 0x0019C70F
	public string ObjectGuidString
	{
		get
		{
			return this.Guid.ToString("N");
		}
	}

	// Token: 0x06003A8C RID: 14988 RVA: 0x0019E521 File Offset: 0x0019C721
	public static bool operator ==(GuidReference a, GuidReference b)
	{
		return a.Guid == b.Guid;
	}

	// Token: 0x06003A8D RID: 14989 RVA: 0x0019E534 File Offset: 0x0019C734
	public static bool operator !=(GuidReference a, GuidReference b)
	{
		return !(a == b);
	}

	// Token: 0x140000B6 RID: 182
	// (add) Token: 0x06003A8E RID: 14990 RVA: 0x00353DE0 File Offset: 0x00351FE0
	// (remove) Token: 0x06003A8F RID: 14991 RVA: 0x00353E18 File Offset: 0x00352018
	public event Action<GameObject> OnGuidAdded;

	// Token: 0x140000B7 RID: 183
	// (add) Token: 0x06003A90 RID: 14992 RVA: 0x00353E50 File Offset: 0x00352050
	// (remove) Token: 0x06003A91 RID: 14993 RVA: 0x00353E88 File Offset: 0x00352088
	public event Action OnGuidRemoved;

	// Token: 0x17000958 RID: 2392
	// (get) Token: 0x06003A92 RID: 14994 RVA: 0x0019E540 File Offset: 0x0019C740
	// (set) Token: 0x06003A93 RID: 14995 RVA: 0x0019E57B File Offset: 0x0019C77B
	public GameObject gameObject
	{
		get
		{
			if (this.IsCacheSet)
			{
				return this.CachedReference;
			}
			this.CachedReference = GClass875.ResolveGuid(this.Guid, this.AddDelegate, this.RemoveDelegate);
			this.IsCacheSet = true;
			return this.CachedReference;
		}
		set
		{
		}
	}

	// Token: 0x06003A94 RID: 14996 RVA: 0x00353EC0 File Offset: 0x003520C0
	public GuidReference()
	{
		this.OnGuidAdded = new Action<GameObject>(GuidReference.Class499.class499_0.method_0);
		this.OnGuidRemoved = new Action(GuidReference.Class499.class499_0.method_1);
		base..ctor();
	}

	// Token: 0x06003A95 RID: 14997 RVA: 0x00353F20 File Offset: 0x00352120
	public GuidReference(byte[] guidBytes)
	{
		this.OnGuidAdded = new Action<GameObject>(GuidReference.Class499.class499_0.method_2);
		this.OnGuidRemoved = new Action(GuidReference.Class499.class499_0.method_3);
		base..ctor();
		this.serializedGuid = guidBytes;
		this.OnAfterDeserialize();
	}

	// Token: 0x06003A96 RID: 14998 RVA: 0x00353F8C File Offset: 0x0035218C
	public GuidReference(GuidComponent target)
	{
		this.OnGuidAdded = new Action<GameObject>(GuidReference.Class499.class499_0.method_4);
		this.OnGuidRemoved = new Action(GuidReference.Class499.class499_0.method_5);
		base..ctor();
		this.Guid = target.GetGuid();
	}

	// Token: 0x06003A97 RID: 14999 RVA: 0x0019E57D File Offset: 0x0019C77D
	public void method_0(GameObject go)
	{
		this.CachedReference = go;
		this.OnGuidAdded(go);
	}

	// Token: 0x06003A98 RID: 15000 RVA: 0x0019E592 File Offset: 0x0019C792
	public void method_1()
	{
		this.CachedReference = null;
		this.IsCacheSet = false;
		this.OnGuidRemoved();
	}

	// Token: 0x06003A99 RID: 15001 RVA: 0x0019E5AD File Offset: 0x0019C7AD
	public void OnBeforeSerialize()
	{
		this.serializedGuid = this.Guid.ToByteArray();
	}

	// Token: 0x06003A9A RID: 15002 RVA: 0x00353FF8 File Offset: 0x003521F8
	public void OnAfterDeserialize()
	{
		this.CachedReference = null;
		this.IsCacheSet = false;
		if (this.serializedGuid == null || this.serializedGuid.Length != 16)
		{
			this.serializedGuid = new byte[16];
		}
		this.Guid = new Guid(this.serializedGuid);
		this.AddDelegate = new Action<GameObject>(this.method_0);
		this.RemoveDelegate = new Action(this.method_1);
	}

	// Token: 0x06003A9B RID: 15003 RVA: 0x0035406C File Offset: 0x0035226C
	public override string ToString()
	{
		return new Guid(this.serializedGuid).ToString();
	}

	// Token: 0x06003A9C RID: 15004 RVA: 0x00354094 File Offset: 0x00352294
	public T GetComponent<T>()
	{
		if (this.gameObject != null)
		{
			return this.gameObject.GetComponent<T>();
		}
		return default(T);
	}

	// Token: 0x04002ED4 RID: 11988
	[NonSerialized]
	public GameObject CachedReference;

	// Token: 0x04002ED5 RID: 11989
	[NonSerialized]
	public bool IsCacheSet;

	// Token: 0x04002ED6 RID: 11990
	[SerializeField]
	public byte[] serializedGuid;

	// Token: 0x04002ED7 RID: 11991
	[NonSerialized]
	public Guid Guid;

	// Token: 0x04002EDA RID: 11994
	[NonSerialized]
	public Action<GameObject> AddDelegate;

	// Token: 0x04002EDB RID: 11995
	[NonSerialized]
	public Action RemoveDelegate;

	// Token: 0x02002443 RID: 9283
	[CompilerGenerated]
	[Serializable]
	public class Class499
	{
		// Token: 0x060113C3 RID: 70595 RVA: 0x00233375 File Offset: 0x00231575
		public void method_0(GameObject go)
		{
		}

		// Token: 0x060113C4 RID: 70596 RVA: 0x00233377 File Offset: 0x00231577
		public void method_1()
		{
		}

		// Token: 0x060113C5 RID: 70597 RVA: 0x00233379 File Offset: 0x00231579
		public void method_2(GameObject go)
		{
		}

		// Token: 0x060113C6 RID: 70598 RVA: 0x0023337B File Offset: 0x0023157B
		public void method_3()
		{
		}

		// Token: 0x060113C7 RID: 70599 RVA: 0x0023337D File Offset: 0x0023157D
		public void method_4(GameObject go)
		{
		}

		// Token: 0x060113C8 RID: 70600 RVA: 0x0023337F File Offset: 0x0023157F
		public void method_5()
		{
		}

		// Token: 0x0400D703 RID: 55043
		public static readonly GuidReference.Class499 class499_0 = new GuidReference.Class499();

		// Token: 0x0400D704 RID: 55044
		public static Action<GameObject> action_0;

		// Token: 0x0400D705 RID: 55045
		public static Action action_1;

		// Token: 0x0400D706 RID: 55046
		public static Action<GameObject> action_2;

		// Token: 0x0400D707 RID: 55047
		public static Action action_3;

		// Token: 0x0400D708 RID: 55048
		public static Action<GameObject> action_4;

		// Token: 0x0400D709 RID: 55049
		public static Action action_5;
	}
}

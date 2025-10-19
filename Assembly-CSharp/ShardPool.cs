using System;
using UnityEngine;

// Token: 0x0200090E RID: 2318
public class ShardPool : MonoBehaviour
{
	// Token: 0x17000AF4 RID: 2804
	// (get) Token: 0x06004AF1 RID: 19185 RVA: 0x001A99D4 File Offset: 0x001A7BD4
	public static int ShardsUsed
	{
		get
		{
			ShardPool.CheckPool();
			return ShardPool.shardPool_0.int_0;
		}
	}

	// Token: 0x17000AF5 RID: 2805
	// (get) Token: 0x06004AF2 RID: 19186 RVA: 0x001A99E5 File Offset: 0x001A7BE5
	public bool IsPopulated
	{
		get
		{
			return this.shards != null;
		}
	}

	// Token: 0x17000AF6 RID: 2806
	// (get) Token: 0x06004AF3 RID: 19187 RVA: 0x003ABC6C File Offset: 0x003A9E6C
	public static Shard NextShard
	{
		get
		{
			ShardPool.CheckPool();
			if (ShardPool.Boolean_0)
			{
				Shard[] array = ShardPool.shardPool_0.shards;
				ShardPool shardPool = ShardPool.shardPool_0;
				int num = shardPool.int_0;
				shardPool.int_0 = num + 1;
				return array[num];
			}
			return null;
		}
	}

	// Token: 0x17000AF7 RID: 2807
	// (get) Token: 0x06004AF4 RID: 19188 RVA: 0x001A99F0 File Offset: 0x001A7BF0
	public static bool Boolean_0
	{
		get
		{
			return ShardPool.shardPool_0.int_0 + 1 < ShardPool.shardPool_0.shards.Length;
		}
	}

	// Token: 0x06004AF5 RID: 19189 RVA: 0x001A9A0C File Offset: 0x001A7C0C
	public void Awake()
	{
		ShardPool.shardPool_0 = this;
		this.PopulatePool();
	}

	// Token: 0x06004AF6 RID: 19190 RVA: 0x001A9A1A File Offset: 0x001A7C1A
	public static void CheckPool()
	{
		if (ShardPool.shardPool_0 == null)
		{
			ShardPool.smethod_0();
		}
		ShardPool.shardPool_0.PopulatePool();
	}

	// Token: 0x06004AF7 RID: 19191 RVA: 0x001A9A38 File Offset: 0x001A7C38
	public static void smethod_0()
	{
		ShardPool.shardPool_0 = (GClass870.FindUnityObjectOfType(typeof(ShardPool)) as ShardPool);
		if (ShardPool.shardPool_0 != null)
		{
			return;
		}
		ShardPool.shardPool_0 = new GameObject("_Shard Pool").AddComponent<ShardPool>();
	}

	// Token: 0x06004AF8 RID: 19192 RVA: 0x003ABCA8 File Offset: 0x003A9EA8
	public void PopulatePool()
	{
		if (this.IsPopulated && this.shards.Length == this.maxPoolSize)
		{
			return;
		}
		if (this.shards != null)
		{
			Shard[] array = this.shards;
			for (int i = 0; i < array.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(array[i].gameObject);
			}
		}
		this.shards = new Shard[this.maxPoolSize];
		for (int j = 0; j < this.maxPoolSize; j++)
		{
			this.shards[j] = new GameObject("Shard").AddComponent<Shard>();
			this.shards[j].transform.parent = base.transform;
		}
	}

	// Token: 0x0400417E RID: 16766
	private static ShardPool shardPool_0;

	// Token: 0x0400417F RID: 16767
	[HideInInspector]
	[SerializeField]
	private Shard[] shards;

	// Token: 0x04004180 RID: 16768
	[SerializeField]
	private int maxPoolSize;

	// Token: 0x04004181 RID: 16769
	private int int_0;
}

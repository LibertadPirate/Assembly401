using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008D1 RID: 2257
[Serializable]
public class MyParticleSystem : MonoBehaviour
{
	// Token: 0x17000AD9 RID: 2777
	// (get) Token: 0x0600492C RID: 18732 RVA: 0x001A8854 File Offset: 0x001A6A54
	// (set) Token: 0x0600492D RID: 18733 RVA: 0x001A885C File Offset: 0x001A6A5C
	public int InitialPoolSize
	{
		get
		{
			return this._initialPoolSize;
		}
		set
		{
			this._initialPoolSize = Mathf.Max(0, value);
		}
	}

	// Token: 0x17000ADA RID: 2778
	// (get) Token: 0x0600492E RID: 18734 RVA: 0x001A886B File Offset: 0x001A6A6B
	// (set) Token: 0x0600492F RID: 18735 RVA: 0x001A8873 File Offset: 0x001A6A73
	public int MaxPoolSize
	{
		get
		{
			return this._maxPoolSize;
		}
		set
		{
			this._maxPoolSize = Mathf.Max(this.InitialPoolSize, value);
		}
	}

	// Token: 0x06004930 RID: 18736 RVA: 0x0039E01C File Offset: 0x0039C21C
	public void Start()
	{
		this._parent = base.transform;
		for (int i = 0; i < this.InitialPoolSize; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.System.gameObject);
			gameObject.transform.parent = this._parent;
			ParticlePoolItem particlePoolItem = gameObject.AddComponent<ParticlePoolItem>();
			particlePoolItem.Init(new Action<ParticlePoolItem>(this.method_0));
			this._freeSystems.Enqueue(particlePoolItem);
			this._poolSize++;
		}
	}

	// Token: 0x06004931 RID: 18737 RVA: 0x001A8887 File Offset: 0x001A6A87
	public void method_0(ParticlePoolItem item)
	{
		this._usedSystems.Remove(item);
		this._freeSystems.Enqueue(item);
	}

	// Token: 0x06004932 RID: 18738 RVA: 0x0039E09C File Offset: 0x0039C29C
	public void Play(Vector3 pos, Vector3 rot)
	{
		ParticlePoolItem particlePoolItem;
		if (this._freeSystems.Count != 0)
		{
			particlePoolItem = this._freeSystems.Dequeue();
			this._usedSystems.Add(particlePoolItem);
			particlePoolItem.UseItem(pos, rot);
			return;
		}
		if (this._poolSize < this.MaxPoolSize)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.System.gameObject);
			gameObject.transform.parent = this._parent;
			particlePoolItem = gameObject.AddComponent<ParticlePoolItem>();
			particlePoolItem.Init(new Action<ParticlePoolItem>(this.method_0));
			this._usedSystems.Add(particlePoolItem);
			particlePoolItem.UseItem(pos, rot);
			this._poolSize++;
			return;
		}
		particlePoolItem = this._usedSystems[0];
		this._usedSystems.RemoveAt(0);
		particlePoolItem.Stop();
		particlePoolItem.UseItem(pos, rot);
		this._usedSystems.Add(particlePoolItem);
	}

	// Token: 0x04003EC9 RID: 16073
	public string Name;

	// Token: 0x04003ECA RID: 16074
	public ParticleSystem System;

	// Token: 0x04003ECB RID: 16075
	private int _initialPoolSize = 15;

	// Token: 0x04003ECC RID: 16076
	private Transform _parent;

	// Token: 0x04003ECD RID: 16077
	private int _maxPoolSize = 60;

	// Token: 0x04003ECE RID: 16078
	private List<ParticlePoolItem> _usedSystems = new List<ParticlePoolItem>();

	// Token: 0x04003ECF RID: 16079
	private Queue<ParticlePoolItem> _freeSystems = new Queue<ParticlePoolItem>();

	// Token: 0x04003ED0 RID: 16080
	private int _poolSize;
}

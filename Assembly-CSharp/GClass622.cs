using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

// Token: 0x020004CC RID: 1228
public class GClass622<T, U, V>
{
	// Token: 0x1700070B RID: 1803
	public V this[U subKey]
	{
		get
		{
			V result;
			if (!this.TryGetValue(subKey, out result))
			{
				string str = "sub key not found: ";
				U u = subKey;
				throw new KeyNotFoundException(str + ((u != null) ? u.ToString() : null));
			}
			return result;
		}
	}

	// Token: 0x1700070C RID: 1804
	public V this[T primaryKey]
	{
		get
		{
			V result;
			if (!this.TryGetValue(primaryKey, out result))
			{
				string str = "primary key not found: ";
				T t = primaryKey;
				throw new KeyNotFoundException(str + ((t != null) ? t.ToString() : null));
			}
			return result;
		}
	}

	// Token: 0x1700070D RID: 1805
	// (get) Token: 0x0600291F RID: 10527 RVA: 0x0031B244 File Offset: 0x00319444
	public List<V> Values
	{
		get
		{
			this.ReaderWriterLockSlim_0.EnterReadLock();
			List<V> result;
			try
			{
				result = this.Dictionary_0.Values.ToList<V>();
			}
			finally
			{
				this.ReaderWriterLockSlim_0.ExitReadLock();
			}
			return result;
		}
	}

	// Token: 0x1700070E RID: 1806
	// (get) Token: 0x06002920 RID: 10528 RVA: 0x0031B28C File Offset: 0x0031948C
	public int Count
	{
		get
		{
			this.ReaderWriterLockSlim_0.EnterReadLock();
			int count;
			try
			{
				count = this.Dictionary_0.Count;
			}
			finally
			{
				this.ReaderWriterLockSlim_0.ExitReadLock();
			}
			return count;
		}
	}

	// Token: 0x06002921 RID: 10529 RVA: 0x0031B2D0 File Offset: 0x003194D0
	public void Associate(U subKey, T primaryKey)
	{
		this.ReaderWriterLockSlim_0.EnterUpgradeableReadLock();
		try
		{
			if (!this.Dictionary_0.ContainsKey(primaryKey))
			{
				throw new KeyNotFoundException(string.Format("The base dictionary does not contain the key '{0}'", primaryKey));
			}
			if (this.Dictionary_1.ContainsKey(primaryKey))
			{
				this.ReaderWriterLockSlim_0.EnterWriteLock();
				try
				{
					if (this.Dictionary_2.ContainsKey(this.Dictionary_1[primaryKey]))
					{
						this.Dictionary_2.Remove(this.Dictionary_1[primaryKey]);
					}
					this.Dictionary_1.Remove(primaryKey);
				}
				finally
				{
					this.ReaderWriterLockSlim_0.ExitWriteLock();
				}
			}
			this.Dictionary_2[subKey] = primaryKey;
			this.Dictionary_1[primaryKey] = subKey;
		}
		finally
		{
			this.ReaderWriterLockSlim_0.ExitUpgradeableReadLock();
		}
	}

	// Token: 0x06002922 RID: 10530 RVA: 0x0031B3B8 File Offset: 0x003195B8
	public bool TryGetValue(U subKey, out V val)
	{
		val = default(V);
		this.ReaderWriterLockSlim_0.EnterReadLock();
		try
		{
			T key;
			if (this.Dictionary_2.TryGetValue(subKey, out key))
			{
				return this.Dictionary_0.TryGetValue(key, out val);
			}
		}
		finally
		{
			this.ReaderWriterLockSlim_0.ExitReadLock();
		}
		return false;
	}

	// Token: 0x06002923 RID: 10531 RVA: 0x0031B418 File Offset: 0x00319618
	public bool TryGetValue(T primaryKey, out V val)
	{
		this.ReaderWriterLockSlim_0.EnterReadLock();
		bool result;
		try
		{
			result = this.Dictionary_0.TryGetValue(primaryKey, out val);
		}
		finally
		{
			this.ReaderWriterLockSlim_0.ExitReadLock();
		}
		return result;
	}

	// Token: 0x06002924 RID: 10532 RVA: 0x0031B460 File Offset: 0x00319660
	public bool ContainsKey(U subKey)
	{
		V v;
		return this.TryGetValue(subKey, out v);
	}

	// Token: 0x06002925 RID: 10533 RVA: 0x0031B478 File Offset: 0x00319678
	public bool ContainsKey(T primaryKey)
	{
		V v;
		return this.TryGetValue(primaryKey, out v);
	}

	// Token: 0x06002926 RID: 10534 RVA: 0x0031B490 File Offset: 0x00319690
	public void Remove(T primaryKey)
	{
		this.ReaderWriterLockSlim_0.EnterWriteLock();
		try
		{
			if (this.Dictionary_1.ContainsKey(primaryKey))
			{
				if (this.Dictionary_2.ContainsKey(this.Dictionary_1[primaryKey]))
				{
					this.Dictionary_2.Remove(this.Dictionary_1[primaryKey]);
				}
				this.Dictionary_1.Remove(primaryKey);
			}
			this.Dictionary_0.Remove(primaryKey);
		}
		finally
		{
			this.ReaderWriterLockSlim_0.ExitWriteLock();
		}
	}

	// Token: 0x06002927 RID: 10535 RVA: 0x0031B520 File Offset: 0x00319720
	public void Remove(U subKey)
	{
		this.ReaderWriterLockSlim_0.EnterWriteLock();
		try
		{
			this.Dictionary_0.Remove(this.Dictionary_2[subKey]);
			this.Dictionary_1.Remove(this.Dictionary_2[subKey]);
			this.Dictionary_2.Remove(subKey);
		}
		finally
		{
			this.ReaderWriterLockSlim_0.ExitWriteLock();
		}
	}

	// Token: 0x06002928 RID: 10536 RVA: 0x0031B594 File Offset: 0x00319794
	public void Add(T primaryKey, V val)
	{
		this.ReaderWriterLockSlim_0.EnterWriteLock();
		try
		{
			this.Dictionary_0.Add(primaryKey, val);
		}
		finally
		{
			this.ReaderWriterLockSlim_0.ExitWriteLock();
		}
	}

	// Token: 0x06002929 RID: 10537 RVA: 0x00191FA6 File Offset: 0x001901A6
	public void Add(T primaryKey, U subKey, V val)
	{
		this.Add(primaryKey, val);
		this.Associate(subKey, primaryKey);
	}

	// Token: 0x0600292A RID: 10538 RVA: 0x0031B5D8 File Offset: 0x003197D8
	public V[] CloneValues()
	{
		this.ReaderWriterLockSlim_0.EnterReadLock();
		V[] result;
		try
		{
			V[] array = new V[this.Dictionary_0.Values.Count];
			this.Dictionary_0.Values.CopyTo(array, 0);
			result = array;
		}
		finally
		{
			this.ReaderWriterLockSlim_0.ExitReadLock();
		}
		return result;
	}

	// Token: 0x0600292B RID: 10539 RVA: 0x0031B63C File Offset: 0x0031983C
	public T[] ClonePrimaryKeys()
	{
		this.ReaderWriterLockSlim_0.EnterReadLock();
		T[] result;
		try
		{
			T[] array = new T[this.Dictionary_0.Keys.Count];
			this.Dictionary_0.Keys.CopyTo(array, 0);
			result = array;
		}
		finally
		{
			this.ReaderWriterLockSlim_0.ExitReadLock();
		}
		return result;
	}

	// Token: 0x0600292C RID: 10540 RVA: 0x0031B6A0 File Offset: 0x003198A0
	public U[] CloneSubKeys()
	{
		this.ReaderWriterLockSlim_0.EnterReadLock();
		U[] result;
		try
		{
			U[] array = new U[this.Dictionary_2.Keys.Count];
			this.Dictionary_2.Keys.CopyTo(array, 0);
			result = array;
		}
		finally
		{
			this.ReaderWriterLockSlim_0.ExitReadLock();
		}
		return result;
	}

	// Token: 0x0600292D RID: 10541 RVA: 0x0031B704 File Offset: 0x00319904
	public void Clear()
	{
		this.ReaderWriterLockSlim_0.EnterWriteLock();
		try
		{
			this.Dictionary_0.Clear();
			this.Dictionary_2.Clear();
			this.Dictionary_1.Clear();
		}
		finally
		{
			this.ReaderWriterLockSlim_0.ExitWriteLock();
		}
	}

	// Token: 0x0600292E RID: 10542 RVA: 0x0031B75C File Offset: 0x0031995C
	public IEnumerator<KeyValuePair<T, V>> GetEnumerator()
	{
		this.ReaderWriterLockSlim_0.EnterReadLock();
		IEnumerator<KeyValuePair<T, V>> result;
		try
		{
			result = this.Dictionary_0.GetEnumerator();
		}
		finally
		{
			this.ReaderWriterLockSlim_0.ExitReadLock();
		}
		return result;
	}

	// Token: 0x04002096 RID: 8342
	[NonSerialized]
	public Dictionary<T, V> Dictionary_0 = new Dictionary<T, V>();

	// Token: 0x04002097 RID: 8343
	[NonSerialized]
	public Dictionary<T, U> Dictionary_1 = new Dictionary<T, U>();

	// Token: 0x04002098 RID: 8344
	[NonSerialized]
	public Dictionary<U, T> Dictionary_2 = new Dictionary<U, T>();

	// Token: 0x04002099 RID: 8345
	[NonSerialized]
	public ReaderWriterLockSlim ReaderWriterLockSlim_0 = new ReaderWriterLockSlim();
}

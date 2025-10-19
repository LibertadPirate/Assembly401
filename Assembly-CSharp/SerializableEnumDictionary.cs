using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020006CD RID: 1741
[Serializable]
public abstract class SerializableEnumDictionary<TEnum, T> : Dictionary<TEnum, T>, ISerializationCallbackReceiver where TEnum : struct, Enum
{
	// Token: 0x060039CD RID: 14797 RVA: 0x0019DA91 File Offset: 0x0019BC91
	public SerializableEnumDictionary() : base(GClass866<TEnum>.Count, GClass866<TEnum>.EqualityComparer)
	{
	}

	// Token: 0x060039CE RID: 14798 RVA: 0x00351410 File Offset: 0x0034F610
	[CanBeNull]
	public T GetValueOrDefault(TEnum key)
	{
		T result;
		if (!base.TryGetValue(key, out result))
		{
			return default(T);
		}
		return result;
	}

	// Token: 0x060039CF RID: 14799 RVA: 0x00351434 File Offset: 0x0034F634
	public void OnAfterDeserialize()
	{
		base.Clear();
		for (int i = 0; i < this._keys.Count; i++)
		{
			TEnum key;
			if (GClass866<TEnum>.TryDeserializeValue(this._keys[i], out key))
			{
				base[key] = this._values[i];
			}
		}
	}

	// Token: 0x060039D0 RID: 14800 RVA: 0x00351488 File Offset: 0x0034F688
	public void OnBeforeSerialize()
	{
		this._keys.Clear();
		this._values.Clear();
		foreach (KeyValuePair<TEnum, T> keyValuePair in this)
		{
			TEnum tenum;
			T t;
			keyValuePair.Deconstruct(out tenum, out t);
			TEnum value = tenum;
			T item = t;
			this._keys.Add(GClass866<TEnum>.SerializeValue(value));
			this._values.Add(item);
		}
	}

	// Token: 0x04002E2B RID: 11819
	[SerializeField]
	[HideInInspector]
	public List<string> _keys = new List<string>();

	// Token: 0x04002E2C RID: 11820
	[SerializeField]
	[HideInInspector]
	public List<T> _values = new List<T>();
}

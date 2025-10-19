using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001217 RID: 4631
public abstract class GClass2299<T, U> : Dictionary<T, U>, ISerializationCallbackReceiver
{
	// Token: 0x06009150 RID: 37200 RVA: 0x004B0CBC File Offset: 0x004AEEBC
	public void OnAfterDeserialize()
	{
		base.Clear();
		int num = 0;
		while (num < this._keyData.Count && num < this._valueData.Count)
		{
			base[this._keyData[num]] = this._valueData[num];
			num++;
		}
	}

	// Token: 0x06009151 RID: 37201 RVA: 0x004B0D14 File Offset: 0x004AEF14
	public void OnBeforeSerialize()
	{
		this._keyData.Clear();
		this._valueData.Clear();
		foreach (KeyValuePair<T, U> keyValuePair in this)
		{
			this._keyData.Add(keyValuePair.Key);
			this._valueData.Add(keyValuePair.Value);
		}
	}

	// Token: 0x06009152 RID: 37202 RVA: 0x001D95EC File Offset: 0x001D77EC
	public GClass2299()
	{
	}

	// Token: 0x040079AD RID: 31149
	[SerializeField]
	[HideInInspector]
	public List<T> _keyData = new List<T>();

	// Token: 0x040079AE RID: 31150
	[SerializeField]
	[HideInInspector]
	public List<U> _valueData = new List<U>();
}

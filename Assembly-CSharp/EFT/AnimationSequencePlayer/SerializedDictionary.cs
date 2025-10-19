using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFT.AnimationSequencePlayer
{
	// Token: 0x020021B5 RID: 8629
	public abstract class SerializedDictionary<TValue> : MonoBehaviour where TValue : class
	{
		// Token: 0x06010BF8 RID: 68600 RVA: 0x0022E1A8 File Offset: 0x0022C3A8
		public virtual void Awake()
		{
			this.InitializeDictionary();
		}

		// Token: 0x06010BF9 RID: 68601 RVA: 0x0063AF98 File Offset: 0x00639198
		public virtual void InitializeDictionary()
		{
			this._dictionary = new Dictionary<string, TValue>();
			foreach (SerializableKeyValuePair<TValue> serializableKeyValuePair in this.entries)
			{
				if (!string.IsNullOrEmpty(serializableKeyValuePair.key) && serializableKeyValuePair.value != null)
				{
					if (!this._dictionary.ContainsKey(serializableKeyValuePair.key))
					{
						this._dictionary.Add(serializableKeyValuePair.key, serializableKeyValuePair.value);
					}
					else
					{
						Debug.LogWarning(string.Concat(new string[]
						{
							"Duplicate key '",
							serializableKeyValuePair.key,
							"' found in ",
							base.GetType().Name,
							". Only the first entry will be used."
						}));
					}
				}
			}
		}

		// Token: 0x06010BFA RID: 68602 RVA: 0x0063B07C File Offset: 0x0063927C
		public void Add(string key, TValue value)
		{
			if (string.IsNullOrEmpty(key))
			{
				Debug.LogError("Cannot add element with null or empty key");
				return;
			}
			if (this._dictionary == null)
			{
				this.InitializeDictionary();
			}
			if (!this._dictionary.TryAdd(key, value))
			{
				Debug.LogWarning("Key '" + key + "' already exists in the dictionary. Use Set method to replace the value.");
				return;
			}
			this.entries.Add(new SerializableKeyValuePair<TValue>
			{
				key = key,
				value = value
			});
		}

		// Token: 0x06010BFB RID: 68603 RVA: 0x0063B0F0 File Offset: 0x006392F0
		public void Set(string key, TValue value)
		{
			if (string.IsNullOrEmpty(key))
			{
				Debug.LogError("Cannot set element with null or empty key");
				return;
			}
			if (this._dictionary == null)
			{
				this.InitializeDictionary();
			}
			this._dictionary[key] = value;
			bool flag = false;
			for (int i = 0; i < this.entries.Count; i++)
			{
				if (this.entries[i].key == key)
				{
					this.entries[i].value = value;
					flag = true;
					IL_75:
					if (!flag)
					{
						this.entries.Add(new SerializableKeyValuePair<TValue>
						{
							key = key,
							value = value
						});
					}
					return;
				}
			}
			goto IL_75;
		}

		// Token: 0x06010BFC RID: 68604 RVA: 0x0063B194 File Offset: 0x00639394
		public bool Remove(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return false;
			}
			if (this._dictionary == null)
			{
				this.InitializeDictionary();
			}
			if (!this._dictionary.Remove(key))
			{
				return false;
			}
			for (int i = this.entries.Count - 1; i >= 0; i--)
			{
				if (!(this.entries[i].key != key))
				{
					this.entries.RemoveAt(i);
					return true;
				}
			}
			return true;
		}

		// Token: 0x06010BFD RID: 68605 RVA: 0x0022E1B0 File Offset: 0x0022C3B0
		public bool TryGetValue(string key, out TValue value)
		{
			if (this._dictionary == null)
			{
				this.InitializeDictionary();
			}
			return this._dictionary.TryGetValue(key, out value);
		}

		// Token: 0x06010BFE RID: 68606 RVA: 0x0022E1CD File Offset: 0x0022C3CD
		public bool ContainsKey(string key)
		{
			if (this._dictionary == null)
			{
				this.InitializeDictionary();
			}
			return this._dictionary.ContainsKey(key);
		}

		// Token: 0x06010BFF RID: 68607 RVA: 0x0022E1E9 File Offset: 0x0022C3E9
		public List<string> GetAllKeys()
		{
			if (this._dictionary == null)
			{
				this.InitializeDictionary();
			}
			return new List<string>(this._dictionary.Keys);
		}

		// Token: 0x06010C00 RID: 68608 RVA: 0x0022E209 File Offset: 0x0022C409
		public List<TValue> GetAllValues()
		{
			if (this._dictionary == null)
			{
				this.InitializeDictionary();
			}
			return new List<TValue>(this._dictionary.Values);
		}

		// Token: 0x06010C01 RID: 68609 RVA: 0x0022E229 File Offset: 0x0022C429
		public void Clear()
		{
			Dictionary<string, TValue> dictionary = this._dictionary;
			if (dictionary != null)
			{
				dictionary.Clear();
			}
			this.entries.Clear();
		}

		// Token: 0x17002C83 RID: 11395
		// (get) Token: 0x06010C02 RID: 68610 RVA: 0x0022E247 File Offset: 0x0022C447
		public int Count
		{
			get
			{
				if (this._dictionary == null)
				{
					this.InitializeDictionary();
				}
				return this._dictionary.Count;
			}
		}

		// Token: 0x17002C84 RID: 11396
		public TValue this[string key]
		{
			get
			{
				if (this._dictionary == null)
				{
					this.InitializeDictionary();
				}
				return this._dictionary[key];
			}
			set
			{
				this.Set(key, value);
			}
		}

		// Token: 0x06010C05 RID: 68613 RVA: 0x0022E288 File Offset: 0x0022C488
		public SerializedDictionary()
		{
		}

		// Token: 0x0400CD61 RID: 52577
		[SerializeField]
		protected List<SerializableKeyValuePair<TValue>> entries = new List<SerializableKeyValuePair<TValue>>();

		// Token: 0x0400CD62 RID: 52578
		protected Dictionary<string, TValue> _dictionary;
	}
}

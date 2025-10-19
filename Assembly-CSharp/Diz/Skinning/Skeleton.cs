using System;
using System.Collections.Generic;
using UnityEngine;

namespace Diz.Skinning
{
	// Token: 0x02000E72 RID: 3698
	public class Skeleton : MonoBehaviour, ISerializationCallbackReceiver
	{
		// Token: 0x0600726D RID: 29293 RVA: 0x0044FFD4 File Offset: 0x0044E1D4
		public void OnBeforeSerialize()
		{
			this._keys.Clear();
			this._values.Clear();
			foreach (KeyValuePair<string, Transform> keyValuePair in this.Bones)
			{
				this._keys.Add(keyValuePair.Key);
				this._values.Add(keyValuePair.Value);
			}
		}

		// Token: 0x0600726E RID: 29294 RVA: 0x0045005C File Offset: 0x0044E25C
		public void OnAfterDeserialize()
		{
			this.Bones.Clear();
			int count = this._keys.Count;
			for (int i = 0; i < count; i++)
			{
				this.Bones.Add(this._keys[i], this._values[i]);
			}
		}

		// Token: 0x0400635E RID: 25438
		public Dictionary<string, Transform> Bones = new Dictionary<string, Transform>();

		// Token: 0x0400635F RID: 25439
		[SerializeField]
		private List<string> _keys = new List<string>();

		// Token: 0x04006360 RID: 25440
		[SerializeField]
		private List<Transform> _values = new List<Transform>();
	}
}

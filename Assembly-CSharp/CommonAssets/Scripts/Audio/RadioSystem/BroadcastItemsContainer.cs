using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CommonAssets.Scripts.Audio.RadioSystem
{
	// Token: 0x02000E51 RID: 3665
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/BroadcastGridContainer", fileName = "BroadcastGridContainer")]
	[Serializable]
	public class BroadcastItemsContainer : ScriptableObject
	{
		// Token: 0x060071BE RID: 29118 RVA: 0x001C4590 File Offset: 0x001C2790
		public void OnEnable()
		{
			this.method_1();
		}

		// Token: 0x060071BF RID: 29119 RVA: 0x001C4598 File Offset: 0x001C2798
		public void OnValidate()
		{
			this.method_0();
		}

		// Token: 0x060071C0 RID: 29120 RVA: 0x001C45A0 File Offset: 0x001C27A0
		public void OnDisable()
		{
			this.method_1();
		}

		// Token: 0x060071C1 RID: 29121 RVA: 0x0044DA14 File Offset: 0x0044BC14
		public void method_0()
		{
			foreach (KeyValuePair<EBroadcastItemType, BroadcastItemsContainer.BroadcastItemsDataContainer> keyValuePair in this._broadcastItemsData)
			{
				EBroadcastItemType ebroadcastItemType;
				BroadcastItemsContainer.BroadcastItemsDataContainer broadcastItemsDataContainer;
				keyValuePair.Deconstruct(out ebroadcastItemType, out broadcastItemsDataContainer);
				EBroadcastItemType itemType = ebroadcastItemType;
				BroadcastItemsContainer.BroadcastItemsDataContainer broadcastItemsDataContainer2 = broadcastItemsDataContainer;
				for (int i = broadcastItemsDataContainer2.Count - 1; i >= 0; i--)
				{
					BroadcastItemData broadcastItemData = broadcastItemsDataContainer2[i];
					AudioClip audioClip = (broadcastItemData != null) ? broadcastItemData.clip : null;
					if (!(audioClip == null))
					{
						broadcastItemData.clipIndex = i;
						broadcastItemData.clipLength = audioClip.length;
						broadcastItemData.itemType = itemType;
					}
				}
			}
		}

		// Token: 0x060071C2 RID: 29122 RVA: 0x0044DACC File Offset: 0x0044BCCC
		public void method_1()
		{
			foreach (KeyValuePair<EBroadcastItemType, BroadcastItemsContainer.BroadcastItemsDataContainer> keyValuePair in this._broadcastItemsData)
			{
				EBroadcastItemType ebroadcastItemType;
				BroadcastItemsContainer.BroadcastItemsDataContainer broadcastItemsDataContainer;
				keyValuePair.Deconstruct(out ebroadcastItemType, out broadcastItemsDataContainer);
				BroadcastItemsContainer.BroadcastItemsDataContainer broadcastItemsDataContainer2 = broadcastItemsDataContainer;
				for (int i = broadcastItemsDataContainer2.Count - 1; i >= 0; i--)
				{
					BroadcastItemData broadcastItemData = broadcastItemsDataContainer2[i];
					if (((broadcastItemData != null) ? broadcastItemData.clip : null) == null)
					{
						broadcastItemsDataContainer2.Remove(broadcastItemData);
					}
				}
			}
		}

		// Token: 0x060071C3 RID: 29123 RVA: 0x0044DB68 File Offset: 0x0044BD68
		public bool TryGetContent(EBroadcastItemType broadcastItemType, int index, out AudioClip clip)
		{
			clip = null;
			BroadcastItemsContainer.BroadcastItemsDataContainer broadcastItemsDataContainer;
			if (!this._broadcastItemsData.TryGetValue(broadcastItemType, out broadcastItemsDataContainer))
			{
				return false;
			}
			if (broadcastItemsDataContainer != null && broadcastItemsDataContainer.Count > index)
			{
				BroadcastItemData broadcastItemData = broadcastItemsDataContainer[index];
				clip = ((broadcastItemData != null) ? broadcastItemData.clip : null);
				return clip != null;
			}
			return false;
		}

		// Token: 0x060071C4 RID: 29124 RVA: 0x0044DBB8 File Offset: 0x0044BDB8
		public bool TryGetRandomBroadcastData(EBroadcastItemType broadcastItemType, out BroadcastItemData data)
		{
			data = null;
			BroadcastItemsContainer.BroadcastItemsDataContainer broadcastItemsDataContainer;
			return this._broadcastItemsData.TryGetValue(broadcastItemType, out broadcastItemsDataContainer) && broadcastItemsDataContainer.TryGetRandomData(out data);
		}

		// Token: 0x04006292 RID: 25234
		[SerializeField]
		private BroadcastItemsContainer.BroadcastItemsData _broadcastItemsData;

		// Token: 0x02002823 RID: 10275
		[Serializable]
		public class BroadcastItemsData : SerializableEnumDictionary<EBroadcastItemType, BroadcastItemsContainer.BroadcastItemsDataContainer>
		{
		}

		// Token: 0x02002824 RID: 10276
		[Serializable]
		public class BroadcastItemsDataContainer : IEnumerable<BroadcastItemData>, IEnumerable
		{
			// Token: 0x17002EBD RID: 11965
			public BroadcastItemData this[int i]
			{
				get
				{
					return this._data[i];
				}
			}

			// Token: 0x17002EBE RID: 11966
			// (get) Token: 0x06011F16 RID: 73494 RVA: 0x0023B079 File Offset: 0x00239279
			public int Count
			{
				get
				{
					return this._data.Count;
				}
			}

			// Token: 0x06011F17 RID: 73495 RVA: 0x0023B086 File Offset: 0x00239286
			public void Add(BroadcastItemData data)
			{
				this._data.Add(data);
			}

			// Token: 0x06011F18 RID: 73496 RVA: 0x0023B094 File Offset: 0x00239294
			public bool Remove(BroadcastItemData data)
			{
				return this._data.Remove(data);
			}

			// Token: 0x06011F19 RID: 73497 RVA: 0x0023B0A2 File Offset: 0x002392A2
			public bool TryGetRandomData(out BroadcastItemData data)
			{
				return this.ExclusiveRandomizer.TryGetRandomObject(this._data, out data);
			}

			// Token: 0x06011F1A RID: 73498 RVA: 0x0023B0B6 File Offset: 0x002392B6
			public IEnumerator<BroadcastItemData> GetEnumerator()
			{
				return this._data.GetEnumerator();
			}

			// Token: 0x06011F1B RID: 73499 RVA: 0x0023B0C8 File Offset: 0x002392C8
			public IEnumerator GetEnumerator_1()
			{
				return this.GetEnumerator();
			}

			// Token: 0x0400E75B RID: 59227
			[SerializeField]
			public List<BroadcastItemData> _data = new List<BroadcastItemData>();

			// Token: 0x0400E75C RID: 59228
			[NonSerialized]
			public GClass1503<BroadcastItemData> ExclusiveRandomizer = new GClass1503<BroadcastItemData>();
		}
	}
}

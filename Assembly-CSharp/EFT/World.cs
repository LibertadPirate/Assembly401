using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using EFT.Interactive;
using UnityEngine;

namespace EFT
{
	// Token: 0x02000F92 RID: 3986
	public abstract class World : MonoBehaviour
	{
		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x06007C8D RID: 31885 RVA: 0x001CB2AA File Offset: 0x001C94AA
		public IReadOnlyDictionary<string, int> Interactables
		{
			get
			{
				return this.dictionary_0;
			}
		}

		// Token: 0x06007C8E RID: 31886 RVA: 0x0046BC20 File Offset: 0x00469E20
		public static T smethod_0<T>(GameWorld gameWorld, IDictionary<string, int> interactables) where T : World
		{
			Debug.Log("World.Create");
			T t = gameWorld.gameObject.AddComponent<T>();
			Singleton<T>.Create(t);
			t.method_0(interactables);
			gameWorld.vmethod_0(t);
			return t;
		}

		// Token: 0x06007C8F RID: 31887 RVA: 0x001CB2B2 File Offset: 0x001C94B2
		public IEnumerable<WorldInteractiveObject> WorldInteractiveObjects()
		{
			return this.dictionary_1.Values;
		}

		// Token: 0x06007C90 RID: 31888 RVA: 0x0046BC64 File Offset: 0x00469E64
		public void method_0(IDictionary<string, int> interactables = null)
		{
			WorldInteractiveObject[] array = LocationScene.GetAllObjects<WorldInteractiveObject>(false).ToArray<WorldInteractiveObject>();
			List<WorldInteractiveObject> list = new List<WorldInteractiveObject>();
			if (interactables == null)
			{
				this.dictionary_0 = new Dictionary<string, int>();
				foreach (WorldInteractiveObject worldInteractiveObject in array)
				{
					if (this.dictionary_0.ContainsKey(worldInteractiveObject.Id))
					{
						Debug.LogError("interactiveObject id already exists: " + worldInteractiveObject.Id, worldInteractiveObject);
					}
					else
					{
						this.dictionary_0.Add(worldInteractiveObject.Id, worldInteractiveObject.NetId);
						list.Add(worldInteractiveObject);
					}
				}
			}
			else
			{
				foreach (WorldInteractiveObject worldInteractiveObject2 in array)
				{
					int netId;
					if (interactables.TryGetValue(worldInteractiveObject2.Id, out netId))
					{
						worldInteractiveObject2.NetId = netId;
						list.Add(worldInteractiveObject2);
					}
					else
					{
						Debug.LogWarning("Interactables does not contain key [" + worldInteractiveObject2.Id + "]");
					}
				}
			}
			this.worldInteractiveObject_0 = list.ToArray();
			this.dictionary_1 = new Dictionary<string, WorldInteractiveObject>();
			foreach (WorldInteractiveObject worldInteractiveObject3 in list)
			{
				this.RegisterWorldInteractionObject(worldInteractiveObject3);
			}
		}

		// Token: 0x06007C91 RID: 31889 RVA: 0x0046BDA8 File Offset: 0x00469FA8
		public void RegisterWorldInteractionObject(WorldInteractiveObject worldInteractiveObject)
		{
			WorldInteractiveObject context;
			if (this.dictionary_1.TryGetValue(worldInteractiveObject.Id, out context))
			{
				Debug.LogErrorFormat(context, "multiple interactive objs has same id {0} (first appeared)", new object[]
				{
					worldInteractiveObject.Id
				});
				Debug.LogErrorFormat(worldInteractiveObject, "multiple interactive objs has same id {0}", new object[]
				{
					worldInteractiveObject.Id
				});
				return;
			}
			this.dictionary_1.Add(worldInteractiveObject.Id, worldInteractiveObject);
		}

		// Token: 0x06007C92 RID: 31890 RVA: 0x0046BE14 File Offset: 0x0046A014
		public WorldInteractiveObject FindDoor(string doorId)
		{
			if (string.IsNullOrEmpty(doorId))
			{
				return null;
			}
			WorldInteractiveObject result;
			if (!this.dictionary_1.TryGetValue(doorId, out result))
			{
				Debug.LogError("Door with doorId " + doorId + " not found!");
			}
			return result;
		}

		// Token: 0x06007C93 RID: 31891 RVA: 0x001CB2BF File Offset: 0x001C94BF
		public virtual void AddLampChangeStatePacket(int netId, Turnable.EState state)
		{
		}

		// Token: 0x06007C94 RID: 31892 RVA: 0x001CB2C1 File Offset: 0x001C94C1
		public virtual void OnExfiltrationPointUpdate(ExfiltrationPoint point)
		{
		}

		// Token: 0x06007C95 RID: 31893 RVA: 0x001CB2C3 File Offset: 0x001C94C3
		public virtual void SubscribeToBorderZones(BorderZone[] zones)
		{
		}

		// Token: 0x06007C96 RID: 31894 RVA: 0x001CB2C5 File Offset: 0x001C94C5
		public virtual void OnDestroy()
		{
			this.gstruct164_0.Dispose();
		}

		// Token: 0x06007C97 RID: 31895 RVA: 0x001CB2D2 File Offset: 0x001C94D2
		public World()
		{
		}

		// Token: 0x040069D4 RID: 27092
		protected readonly int[] int_0 = new int[]
		{
			4,
			8,
			10
		};

		// Token: 0x040069D5 RID: 27093
		protected const int int_1 = 2700;

		// Token: 0x040069D6 RID: 27094
		public const int SERIALIZATION_BUFFER_SIZE = 59392;

		// Token: 0x040069D7 RID: 27095
		private Dictionary<string, int> dictionary_0;

		// Token: 0x040069D8 RID: 27096
		protected WorldInteractiveObject[] worldInteractiveObject_0;

		// Token: 0x040069D9 RID: 27097
		private Dictionary<string, WorldInteractiveObject> dictionary_1;

		// Token: 0x040069DA RID: 27098
		protected GStruct164 gstruct164_0 = GStruct164.Create();
	}
}

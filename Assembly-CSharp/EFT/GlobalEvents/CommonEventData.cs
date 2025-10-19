using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.GlobalEvents
{
	// Token: 0x02001B7A RID: 7034
	public class CommonEventData : GInterface464, GInterface463, IDisposable
	{
		// Token: 0x17002477 RID: 9335
		// (get) Token: 0x0600D5DD RID: 54749 RVA: 0x00205865 File Offset: 0x00203A65
		// (set) Token: 0x0600D5DE RID: 54750 RVA: 0x0020586D File Offset: 0x00203A6D
		public bool IsUpdated { get; set; }

		// Token: 0x17002478 RID: 9336
		// (get) Token: 0x0600D5DF RID: 54751 RVA: 0x00205876 File Offset: 0x00203A76
		public Type Outgoing
		{
			get
			{
				return typeof(GInterface451);
			}
		}

		// Token: 0x17002479 RID: 9337
		// (get) Token: 0x0600D5E0 RID: 54752 RVA: 0x00205882 File Offset: 0x00203A82
		public Type Incoming
		{
			get
			{
				return typeof(GInterface452);
			}
		}

		// Token: 0x0600D5E1 RID: 54753 RVA: 0x00576984 File Offset: 0x00574B84
		public CommonEventData()
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				foreach (Type type in assemblies[i].GetTypes())
				{
					if (typeof(GInterface450).IsAssignableFrom(type) && type.IsClass && !type.IsAbstract)
					{
						this.Add(type);
					}
				}
			}
		}

		// Token: 0x0600D5E2 RID: 54754 RVA: 0x0020588E File Offset: 0x00203A8E
		public void Add<T>() where T : GInterface450
		{
			this.Add(typeof(T));
		}

		// Token: 0x0600D5E3 RID: 54755 RVA: 0x00576A3C File Offset: 0x00574C3C
		public void Add(Type type)
		{
			if (!this.Pools.ContainsKey(type))
			{
				GClass835<GInterface450> value = new GClass835<GInterface450>(20, () => (GInterface450)Activator.CreateInstance(type), null, null);
				this.Pools.Add(type, value);
			}
			if (!this.NameEventMap.ContainsKey(type.Name))
			{
				this.NameEventMap.Add(type.Name, type);
			}
			if (type.IsClass)
			{
				int hashCode = type.Name.GetHashCode();
				if (!this.SerializeSentEventMap.ContainsKey(type) && this.Outgoing.IsAssignableFrom(type))
				{
					this.SerializeSentEventMap.Add(type, hashCode);
				}
				if (!this.DeserializeSentEventMap.ContainsKey(hashCode) && this.Incoming.IsAssignableFrom(type))
				{
					this.DeserializeSentEventMap.Add(hashCode, type);
				}
			}
		}

		// Token: 0x0600D5E4 RID: 54756 RVA: 0x002058A0 File Offset: 0x00203AA0
		public T Create<T>() where T : GClass3542
		{
			T t = (T)((object)this.Create(typeof(T)));
			t.ID = this.NextEventID;
			this.NextEventID++;
			return t;
		}

		// Token: 0x0600D5E5 RID: 54757 RVA: 0x002058D6 File Offset: 0x00203AD6
		public GInterface450 Create(Type type)
		{
			if (!this.Pools.ContainsKey(type))
			{
				this.Add(type);
			}
			return this.Pools[type].Withdraw();
		}

		// Token: 0x0600D5E6 RID: 54758 RVA: 0x00576B50 File Offset: 0x00574D50
		public void Dispatch(Dictionary<string, object> eventData)
		{
			object value;
			eventData.TryGetValue("Event", out value);
			string text = Convert.ToString(value);
			if (this.NameEventMap.ContainsKey(text))
			{
				Type type = this.NameEventMap[text];
				GInterface450 ginterface = this.Create(type);
				ginterface.ParseParams(eventData);
				this.Dispatch(type, ginterface);
				return;
			}
			Debug.LogError("Not found event from Json, key: " + text);
		}

		// Token: 0x0600D5E7 RID: 54759 RVA: 0x002058FE File Offset: 0x00203AFE
		public void Dispatch<T>(T eventObject) where T : GInterface450
		{
			this.Dispatch(typeof(T), eventObject);
		}

		// Token: 0x0600D5E8 RID: 54760 RVA: 0x00576BB8 File Offset: 0x00574DB8
		public void Dispatch(Type type, GInterface450 eventObject)
		{
			if (!this.EventsToApply.ContainsKey(type))
			{
				this.EventsToApply.Add(type, new List<GInterface450>
				{
					eventObject
				});
				return;
			}
			if (this.EventsToApply[type] == null)
			{
				this.EventsToApply[type] = new List<GInterface450>
				{
					eventObject
				};
				return;
			}
			this.EventsToApply[type].Add(eventObject);
		}

		// Token: 0x0600D5E9 RID: 54761 RVA: 0x00205916 File Offset: 0x00203B16
		public bool TryGet<T>(out List<T> eventList) where T : GInterface450
		{
			return this.TryGet<T>(typeof(T), out eventList);
		}

		// Token: 0x0600D5EA RID: 54762 RVA: 0x00205929 File Offset: 0x00203B29
		public bool TryGet(string eventName, out List<GInterface450> eventList)
		{
			return this.TryGet<GInterface450>(this.NameEventMap[eventName], out eventList);
		}

		// Token: 0x0600D5EB RID: 54763 RVA: 0x00576C28 File Offset: 0x00574E28
		public bool TryGet<T>(Type type, out List<T> eventList)
		{
			List<GInterface450> list;
			if (!this.Events.TryGetValue(type, out list))
			{
				eventList = null;
				return false;
			}
			if (list.Count == 0)
			{
				eventList = null;
				return false;
			}
			eventList = new List<T>(list.Count);
			foreach (GInterface450 ginterface in list)
			{
				T item = (T)((object)ginterface);
				eventList.Add(item);
			}
			return true;
		}

		// Token: 0x0600D5EC RID: 54764 RVA: 0x00576CB0 File Offset: 0x00574EB0
		public void Apply()
		{
			foreach (KeyValuePair<Type, List<GInterface450>> keyValuePair in this.EventsToApply)
			{
				if (this.SerializeSentEventMap.ContainsKey(keyValuePair.Key))
				{
					List<GInterface450> value = keyValuePair.Value;
					if (value != null && value.Count > 0)
					{
						this.IsUpdated = true;
					}
				}
				if (this.Events.ContainsKey(keyValuePair.Key))
				{
					this.Events[keyValuePair.Key].AddRange(keyValuePair.Value);
				}
				else
				{
					this.Events.Add(keyValuePair.Key, new List<GInterface450>(keyValuePair.Value));
				}
				List<GInterface450> value2 = keyValuePair.Value;
				if (value2 != null)
				{
					value2.Clear();
				}
			}
		}

		// Token: 0x0600D5ED RID: 54765 RVA: 0x00576D9C File Offset: 0x00574F9C
		public void Clear()
		{
			foreach (KeyValuePair<Type, List<GInterface450>> keyValuePair in this.Events)
			{
				foreach (GInterface450 t in keyValuePair.Value)
				{
					GClass835<GInterface450> gclass;
					if (this.Pools.TryGetValue(keyValuePair.Key, out gclass))
					{
						gclass.Return(t);
					}
				}
				List<GInterface450> value = keyValuePair.Value;
				if (value != null)
				{
					value.Clear();
				}
			}
		}

		// Token: 0x0600D5EE RID: 54766 RVA: 0x00576E58 File Offset: 0x00575058
		public void Serialize(ref GInterface131 writerStream, bool isFullUpdate = false)
		{
			List<GInterface453> list = new List<GInterface453>();
			foreach (KeyValuePair<Type, List<GInterface450>> keyValuePair in this.Events)
			{
				if (this.SerializeSentEventMap.ContainsKey(keyValuePair.Key) && keyValuePair.Value.Count > 0)
				{
					foreach (GInterface450 ginterface in keyValuePair.Value)
					{
						list.Add(ginterface as GInterface453);
					}
				}
			}
			foreach (GInterface453 ginterface2 in list)
			{
				writerStream.Write(true);
				int value = this.SerializeSentEventMap[ginterface2.GetType()];
				writerStream.Write(value);
				ginterface2.Serialize(ref writerStream);
			}
			writerStream.Write(false);
		}

		// Token: 0x0600D5EF RID: 54767 RVA: 0x00576F88 File Offset: 0x00575188
		public void Deserialize(ref IDataReader readerStream, string sourcePlayerProfileId)
		{
			while (readerStream.ReadBool())
			{
				int key = readerStream.ReadInt32();
				if (this.DeserializeSentEventMap.ContainsKey(key))
				{
					Type type = this.DeserializeSentEventMap[key];
					GInterface453 ginterface = (GInterface453)this.Create(type);
					ginterface.Deserialize(ref readerStream);
					GInterface451 ginterface2 = ginterface as GInterface451;
					if (ginterface2 != null)
					{
						ginterface2.OriginProfileId = sourcePlayerProfileId;
					}
					GClass3542 gclass = ginterface as GClass3542;
					if (gclass != null)
					{
						gclass.Invoke();
					}
					else
					{
						this.Dispatch(type, ginterface);
					}
				}
			}
		}

		// Token: 0x0600D5F0 RID: 54768 RVA: 0x00577008 File Offset: 0x00575208
		public void Dispose()
		{
			foreach (KeyValuePair<Type, List<GInterface450>> keyValuePair in this.Events)
			{
				foreach (GInterface450 ginterface in keyValuePair.Value)
				{
					this.Pools[ginterface.GetType()].Dispose();
				}
				List<GInterface450> value = keyValuePair.Value;
				if (value != null)
				{
					value.Clear();
				}
			}
			this.Events.Clear();
			foreach (GClass835<GInterface450> gclass in this.Pools.Values)
			{
				gclass.Dispose();
			}
			this.Pools.Clear();
		}

		// Token: 0x0400A50A RID: 42250
		[NonSerialized]
		public const int POOL_SIZE = 20;

		// Token: 0x0400A50C RID: 42252
		[NonSerialized]
		public Dictionary<Type, List<GInterface450>> Events = new Dictionary<Type, List<GInterface450>>();

		// Token: 0x0400A50D RID: 42253
		[JsonIgnore]
		[NonSerialized]
		public Dictionary<Type, List<GInterface450>> EventsToApply = new Dictionary<Type, List<GInterface450>>();

		// Token: 0x0400A50E RID: 42254
		[JsonIgnore]
		[NonSerialized]
		public Dictionary<Type, GClass835<GInterface450>> Pools = new Dictionary<Type, GClass835<GInterface450>>();

		// Token: 0x0400A50F RID: 42255
		[JsonIgnore]
		[NonSerialized]
		public Dictionary<Type, int> SerializeSentEventMap = new Dictionary<Type, int>();

		// Token: 0x0400A510 RID: 42256
		[JsonIgnore]
		[NonSerialized]
		public Dictionary<int, Type> DeserializeSentEventMap = new Dictionary<int, Type>();

		// Token: 0x0400A511 RID: 42257
		[JsonIgnore]
		[NonSerialized]
		public Dictionary<string, Type> NameEventMap = new Dictionary<string, Type>();

		// Token: 0x0400A512 RID: 42258
		[NonSerialized]
		public int NextEventID;

		// Token: 0x0200326B RID: 12907
		[CompilerGenerated]
		public class Class2531
		{
			// Token: 0x06014457 RID: 83031 RVA: 0x002547BA File Offset: 0x002529BA
			public GInterface450 <Add>b__0()
			{
				return (GInterface450)Activator.CreateInstance(this.type);
			}

			// Token: 0x04010F07 RID: 69383
			public Type type;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EFT.DataProviding;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001C68 RID: 7272
public class GClass3670
{
	// Token: 0x17002638 RID: 9784
	// (get) Token: 0x0600DC5C RID: 56412 RVA: 0x00209C39 File Offset: 0x00207E39
	public static GClass3670 Instance
	{
		get
		{
			GClass3670 result;
			if ((result = GClass3670.Gclass3670_0) == null)
			{
				result = (GClass3670.Gclass3670_0 = new GClass3670());
			}
			return result;
		}
	}

	// Token: 0x17002639 RID: 9785
	// (get) Token: 0x0600DC5D RID: 56413 RVA: 0x00209C4F File Offset: 0x00207E4F
	public Dictionary<Type, GInterface463>.ValueCollection AllInitedData
	{
		get
		{
			return this.Gclass665_0.Values;
		}
	}

	// Token: 0x1700263A RID: 9786
	// (get) Token: 0x0600DC5E RID: 56414 RVA: 0x005841D4 File Offset: 0x005823D4
	public bool HasDataToTransfer
	{
		get
		{
			foreach (KeyValuePair<EDataLifeTime, List<GInterface464>> keyValuePair in this.Dictionary_4)
			{
				using (List<GInterface464>.Enumerator enumerator2 = keyValuePair.Value.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.IsUpdated)
						{
							return true;
						}
					}
				}
			}
			return false;
		}
	}

	// Token: 0x0600DC5F RID: 56415 RVA: 0x0058426C File Offset: 0x0058246C
	public GClass3670()
	{
		this.method_0();
	}

	// Token: 0x0600DC60 RID: 56416 RVA: 0x005842C8 File Offset: 0x005824C8
	public void method_0()
	{
		this.Dictionary_0.Clear();
		this.Dictionary_1.Clear();
		foreach (Type type in this.method_1<GInterface464>())
		{
			int hashCode = type.Name.GetHashCode();
			this.Dictionary_0.Add(hashCode, type);
			this.Dictionary_1.Add(type, hashCode);
		}
	}

	// Token: 0x0600DC61 RID: 56417 RVA: 0x00584354 File Offset: 0x00582554
	public List<Type> method_1<T>() where T : GInterface463
	{
		List<Type> list = new List<Type>();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			foreach (Type type in assemblies[i].GetTypes())
			{
				if (type.IsClass && !type.IsAbstract && type.GetInterfaces().Contains(typeof(T)))
				{
					list.Add(type);
				}
			}
		}
		return list;
	}

	// Token: 0x0600DC62 RID: 56418 RVA: 0x005843D4 File Offset: 0x005825D4
	public void Serialize(ref GInterface131 writerStream, bool isFullUpdate = false)
	{
		this.Int_0++;
		writerStream.Write(this.Int_0);
		foreach (GInterface463 ginterface in this.Gclass665_0.Values)
		{
			GInterface464 ginterface2 = ginterface as GInterface464;
			if (ginterface2 != null && (ginterface2.IsUpdated || isFullUpdate))
			{
				writerStream.Write(true);
				Type type = ginterface2.GetType();
				writerStream.Write(this.Dictionary_1[type]);
				writerStream.Write<EDataLifeTime>(this.Dictionary_2[type]);
				ginterface2.Serialize(ref writerStream, isFullUpdate);
				ginterface2.IsUpdated = false;
			}
		}
		writerStream.Write(false);
	}

	// Token: 0x0600DC63 RID: 56419 RVA: 0x005844A0 File Offset: 0x005826A0
	public void Deserialize(IDataReader readerStream, [CanBeNull] string sourcePlayerProfileId)
	{
		this.Int_0 = readerStream.ReadInt32();
		while (readerStream.ReadBool())
		{
			int num = readerStream.ReadInt32();
			Type type;
			if (!this.Dictionary_0.TryGetValue(num, out type))
			{
				Debug.LogError(string.Format("Failed to get type of event {0}", num));
				this.method_0();
				if (!this.Dictionary_0.ContainsKey(num))
				{
					return;
				}
				type = this.Dictionary_0[num];
			}
			EDataLifeTime dataLifeTime = readerStream.ReadEnum<EDataLifeTime>();
			this.method_2(type, dataLifeTime);
			GInterface464 ginterface = this.Gclass665_0.Get<GInterface464>(type);
			if (ginterface != null)
			{
				ginterface.Deserialize(ref readerStream, sourcePlayerProfileId);
			}
		}
	}

	// Token: 0x0600DC64 RID: 56420 RVA: 0x00209C5C File Offset: 0x00207E5C
	public static bool TryGetData<T>(out T dataContainer) where T : class, GInterface463
	{
		dataContainer = GClass3670.Instance.Gclass665_0.Get<T>();
		return dataContainer != null;
	}

	// Token: 0x0600DC65 RID: 56421 RVA: 0x00209C81 File Offset: 0x00207E81
	public static bool TryGetData(Type containerType, out GInterface463 dataContainer)
	{
		dataContainer = GClass3670.Instance.Gclass665_0.Get<GInterface463>(containerType);
		return dataContainer != null;
	}

	// Token: 0x0600DC66 RID: 56422 RVA: 0x00209C9A File Offset: 0x00207E9A
	public static T GetData<T>() where T : GInterface463
	{
		return GClass3670.Instance.Gclass665_0.Get<T>();
	}

	// Token: 0x0600DC67 RID: 56423 RVA: 0x00209CAB File Offset: 0x00207EAB
	public static bool CreateData<T>(EDataLifeTime dataLifeTime)
	{
		return GClass3670.Instance.method_2(typeof(T), dataLifeTime);
	}

	// Token: 0x0600DC68 RID: 56424 RVA: 0x0058453C File Offset: 0x0058273C
	public bool method_2(Type type, EDataLifeTime dataLifeTime)
	{
		bool flag = !this.Gclass665_0.ContainsType(type);
		if (flag)
		{
			GInterface463 ginterface = (GInterface463)Activator.CreateInstance(type);
			this.Gclass665_0.Add<GInterface463>(type, ginterface);
			this.Dictionary_2[type] = dataLifeTime;
			GInterface464 ginterface2 = ginterface as GInterface464;
			if (ginterface2 != null)
			{
				if (!this.Dictionary_4.ContainsKey(dataLifeTime))
				{
					this.Dictionary_4.Add(dataLifeTime, new List<GInterface464>());
				}
				this.Dictionary_4[dataLifeTime].Add(ginterface2);
			}
			if (!this.Dictionary_3.ContainsKey(dataLifeTime))
			{
				this.Dictionary_3.Add(dataLifeTime, new List<GInterface463>());
			}
			this.Dictionary_3[dataLifeTime].Add(ginterface);
		}
		return flag;
	}

	// Token: 0x0600DC69 RID: 56425 RVA: 0x005845F0 File Offset: 0x005827F0
	public void Dispose()
	{
		foreach (GInterface463 ginterface in this.Gclass665_0.Values)
		{
			IDisposable disposable = ginterface as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		if (this.Dictionary_3.ContainsKey(EDataLifeTime.Raid))
		{
			List<GInterface463> list = this.Dictionary_3[EDataLifeTime.Raid];
			for (int i = list.Count - 1; i >= 0; i--)
			{
				this.Gclass665_0.Remove(list[i]);
			}
			if (this.Dictionary_4.ContainsKey(EDataLifeTime.Raid))
			{
				this.Dictionary_4[EDataLifeTime.Raid].Clear();
				this.Dictionary_4.Remove(EDataLifeTime.Raid);
			}
			this.Dictionary_3[EDataLifeTime.Raid].Clear();
			this.Dictionary_3.Remove(EDataLifeTime.Raid);
		}
	}

	// Token: 0x0400A7DD RID: 42973
	[NonSerialized]
	public static GClass3670 Gclass3670_0;

	// Token: 0x0400A7DE RID: 42974
	[NonSerialized]
	public GClass665<GInterface463> Gclass665_0 = new GClass665<GInterface463>();

	// Token: 0x0400A7DF RID: 42975
	[NonSerialized]
	public Dictionary<int, Type> Dictionary_0 = new Dictionary<int, Type>();

	// Token: 0x0400A7E0 RID: 42976
	[NonSerialized]
	public Dictionary<Type, int> Dictionary_1 = new Dictionary<Type, int>();

	// Token: 0x0400A7E1 RID: 42977
	[NonSerialized]
	public Dictionary<Type, EDataLifeTime> Dictionary_2 = new Dictionary<Type, EDataLifeTime>();

	// Token: 0x0400A7E2 RID: 42978
	[NonSerialized]
	public Dictionary<EDataLifeTime, List<GInterface463>> Dictionary_3 = new Dictionary<EDataLifeTime, List<GInterface463>>();

	// Token: 0x0400A7E3 RID: 42979
	[NonSerialized]
	public Dictionary<EDataLifeTime, List<GInterface464>> Dictionary_4 = new Dictionary<EDataLifeTime, List<GInterface464>>();

	// Token: 0x0400A7E4 RID: 42980
	[NonSerialized]
	public int Int_0;
}

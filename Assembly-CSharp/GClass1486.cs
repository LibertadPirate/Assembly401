using System;
using System.Collections.Generic;
using System.Net;
using System.Reflection;

// Token: 0x02000E2B RID: 3627
public class GClass1486
{
	// Token: 0x060070C6 RID: 28870 RVA: 0x001C3959 File Offset: 0x001C1B59
	public void RegisterNestedType<T>() where T : struct, GInterface143
	{
		this.Dictionary_0.Add(typeof(T), new GClass1486.Class980<T>());
	}

	// Token: 0x060070C7 RID: 28871 RVA: 0x001C3975 File Offset: 0x001C1B75
	public void RegisterNestedType<T>(Func<T> constructor) where T : class, GInterface143
	{
		this.Dictionary_0.Add(typeof(T), new GClass1486.Class981<T>(constructor));
	}

	// Token: 0x060070C8 RID: 28872 RVA: 0x001C3992 File Offset: 0x001C1B92
	public void RegisterNestedType<T>(Action<GClass1484, T> writer, Func<GClass1482, T> reader)
	{
		this.Dictionary_0.Add(typeof(T), new GClass1486.Class982<T>(writer, reader));
	}

	// Token: 0x060070C9 RID: 28873 RVA: 0x001C39B0 File Offset: 0x001C1BB0
	public GClass1486() : this(0)
	{
	}

	// Token: 0x060070CA RID: 28874 RVA: 0x001C39B9 File Offset: 0x001C1BB9
	public GClass1486(int maxStringLength)
	{
		this.Int_0 = maxStringLength;
	}

	// Token: 0x060070CB RID: 28875 RVA: 0x0044AD4C File Offset: 0x00448F4C
	public GClass1486.Class978<T> method_0<T>()
	{
		if (GClass1486.Class978<T>.Instance != null)
		{
			return GClass1486.Class978<T>.Instance;
		}
		PropertyInfo[] properties = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty | BindingFlags.SetProperty);
		List<GClass1486.Class956<T>> list = new List<GClass1486.Class956<T>>();
		foreach (PropertyInfo propertyInfo in properties)
		{
			Type propertyType = propertyInfo.PropertyType;
			Type type = propertyType.IsArray ? propertyType.GetElementType() : propertyType;
			GClass1486.CallType type2 = propertyType.IsArray ? GClass1486.CallType.Array : GClass1486.CallType.Basic;
			if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
			{
				type = propertyType.GetGenericArguments()[0];
				type2 = GClass1486.CallType.List;
			}
			MethodInfo getMethod = propertyInfo.GetGetMethod();
			MethodInfo setMethod = propertyInfo.GetSetMethod();
			if (!(getMethod == null) && !(setMethod == null))
			{
				GClass1486.Class956<T> @class = null;
				if (propertyType.IsEnum)
				{
					Type underlyingType = Enum.GetUnderlyingType(propertyType);
					if (underlyingType == typeof(byte))
					{
						@class = new GClass1486.Class976<T>(propertyInfo, propertyType);
					}
					else
					{
						if (!(underlyingType == typeof(int)))
						{
							throw new GException13("Not supported enum underlying type: " + underlyingType.Name);
						}
						@class = new GClass1486.Class977<T>(propertyInfo, propertyType);
					}
				}
				else if (type == typeof(string))
				{
					@class = new GClass1486.Class975<T>(this.Int_0);
				}
				else if (type == typeof(bool))
				{
					@class = new GClass1486.Class974<T>();
				}
				else if (type == typeof(byte))
				{
					@class = new GClass1486.Class970<T>();
				}
				else if (type == typeof(sbyte))
				{
					@class = new GClass1486.Class971<T>();
				}
				else if (type == typeof(short))
				{
					@class = new GClass1486.Class966<T>();
				}
				else if (type == typeof(ushort))
				{
					@class = new GClass1486.Class967<T>();
				}
				else if (type == typeof(int))
				{
					@class = new GClass1486.Class964<T>();
				}
				else if (type == typeof(uint))
				{
					@class = new GClass1486.Class965<T>();
				}
				else if (type == typeof(long))
				{
					@class = new GClass1486.Class968<T>();
				}
				else if (type == typeof(ulong))
				{
					@class = new GClass1486.Class969<T>();
				}
				else if (type == typeof(float))
				{
					@class = new GClass1486.Class972<T>();
				}
				else if (type == typeof(double))
				{
					@class = new GClass1486.Class973<T>();
				}
				else if (type == typeof(char))
				{
					@class = new GClass1486.Class959<T>();
				}
				else if (type == typeof(IPEndPoint))
				{
					@class = new GClass1486.Class960<T>();
				}
				else
				{
					GClass1486.Class979 class2;
					this.Dictionary_0.TryGetValue(type, out class2);
					if (class2 != null)
					{
						@class = class2.Get<T>();
					}
				}
				if (@class == null)
				{
					throw new GException13("Unknown property type: " + propertyType.FullName);
				}
				@class.Init(getMethod, setMethod, type2);
				list.Add(@class);
			}
		}
		GClass1486.Class978<T>.Instance = new GClass1486.Class978<T>(list);
		return GClass1486.Class978<T>.Instance;
	}

	// Token: 0x060070CC RID: 28876 RVA: 0x001C39D3 File Offset: 0x001C1BD3
	public void Register<T>()
	{
		this.method_0<T>();
	}

	// Token: 0x060070CD RID: 28877 RVA: 0x0044B0A0 File Offset: 0x004492A0
	public T Deserialize<T>(GClass1482 reader) where T : class, new()
	{
		GClass1486.Class978<T> @class = this.method_0<T>();
		T t = Activator.CreateInstance<T>();
		T t2;
		try
		{
			@class.Read(t, reader);
			return t;
		}
		catch
		{
			t2 = default(T);
			t2 = t2;
		}
		return t2;
	}

	// Token: 0x060070CE RID: 28878 RVA: 0x0044B0E4 File Offset: 0x004492E4
	public bool Deserialize<T>(GClass1482 reader, T target) where T : class, new()
	{
		GClass1486.Class978<T> @class = this.method_0<T>();
		bool result;
		try
		{
			@class.Read(target, reader);
			return true;
		}
		catch
		{
			result = false;
		}
		return result;
	}

	// Token: 0x060070CF RID: 28879 RVA: 0x001C39DC File Offset: 0x001C1BDC
	public void Serialize<T>(GClass1484 writer, T obj) where T : class, new()
	{
		this.method_0<T>().Write(obj, writer);
	}

	// Token: 0x060070D0 RID: 28880 RVA: 0x001C39EB File Offset: 0x001C1BEB
	public byte[] Serialize<T>(T obj) where T : class, new()
	{
		if (this.Gclass1484_0 == null)
		{
			this.Gclass1484_0 = new GClass1484();
		}
		this.Gclass1484_0.Reset();
		this.Serialize<T>(this.Gclass1484_0, obj);
		return this.Gclass1484_0.CopyData();
	}

	// Token: 0x0400620A RID: 25098
	[NonSerialized]
	public GClass1484 Gclass1484_0;

	// Token: 0x0400620B RID: 25099
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400620C RID: 25100
	[NonSerialized]
	public Dictionary<Type, GClass1486.Class979> Dictionary_0 = new Dictionary<Type, GClass1486.Class979>();

	// Token: 0x020027F4 RID: 10228
	public enum CallType
	{
		// Token: 0x0400E711 RID: 59153
		Basic,
		// Token: 0x0400E712 RID: 59154
		Array,
		// Token: 0x0400E713 RID: 59155
		List
	}

	// Token: 0x020027F5 RID: 10229
	public abstract class Class956<T>
	{
		// Token: 0x06011E44 RID: 73284 RVA: 0x0023A5E9 File Offset: 0x002387E9
		public virtual void Init(MethodInfo getMethod, MethodInfo setMethod, GClass1486.CallType type)
		{
			this.Type = type;
		}

		// Token: 0x06011E45 RID: 73285
		public abstract void Read(T inf, GClass1482 r);

		// Token: 0x06011E46 RID: 73286
		public abstract void Write(T inf, GClass1484 w);

		// Token: 0x06011E47 RID: 73287
		public abstract void ReadArray(T inf, GClass1482 r);

		// Token: 0x06011E48 RID: 73288
		public abstract void WriteArray(T inf, GClass1484 w);

		// Token: 0x06011E49 RID: 73289
		public abstract void ReadList(T inf, GClass1482 r);

		// Token: 0x06011E4A RID: 73290
		public abstract void WriteList(T inf, GClass1484 w);

		// Token: 0x06011E4B RID: 73291 RVA: 0x0023A5F2 File Offset: 0x002387F2
		public Class956()
		{
		}

		// Token: 0x0400E714 RID: 59156
		public GClass1486.CallType Type;
	}

	// Token: 0x020027F6 RID: 10230
	public abstract class Class957<T, U> : GClass1486.Class956<T>
	{
		// Token: 0x06011E4C RID: 73292 RVA: 0x0023A5FA File Offset: 0x002387FA
		public override void ReadArray(T inf, GClass1482 r)
		{
			string str = "Unsupported type: ";
			Type typeFromHandle = typeof(U);
			throw new GException13(str + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + "[]");
		}

		// Token: 0x06011E4D RID: 73293 RVA: 0x0023A626 File Offset: 0x00238826
		public override void WriteArray(T inf, GClass1484 w)
		{
			string str = "Unsupported type: ";
			Type typeFromHandle = typeof(U);
			throw new GException13(str + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + "[]");
		}

		// Token: 0x06011E4E RID: 73294 RVA: 0x0023A652 File Offset: 0x00238852
		public override void ReadList(T inf, GClass1482 r)
		{
			string str = "Unsupported type: List<";
			Type typeFromHandle = typeof(U);
			throw new GException13(str + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + ">");
		}

		// Token: 0x06011E4F RID: 73295 RVA: 0x0023A67E File Offset: 0x0023887E
		public override void WriteList(T inf, GClass1484 w)
		{
			string str = "Unsupported type: List<";
			Type typeFromHandle = typeof(U);
			throw new GException13(str + ((typeFromHandle != null) ? typeFromHandle.ToString() : null) + ">");
		}

		// Token: 0x06011E50 RID: 73296 RVA: 0x00676728 File Offset: 0x00674928
		public U[] method_0(T inf, GClass1482 r)
		{
			ushort @ushort = r.GetUShort();
			U[] array = this.Func_1(inf);
			array = ((array == null || array.Length != (int)@ushort) ? new U[(int)@ushort] : array);
			this.Action_1(inf, array);
			return array;
		}

		// Token: 0x06011E51 RID: 73297 RVA: 0x0067676C File Offset: 0x0067496C
		public U[] method_1(T inf, GClass1484 w)
		{
			U[] array = this.Func_1(inf);
			w.Put((ushort)array.Length);
			return array;
		}

		// Token: 0x06011E52 RID: 73298 RVA: 0x00676794 File Offset: 0x00674994
		public List<U> method_2(T inf, GClass1482 r, out int len)
		{
			len = (int)r.GetUShort();
			List<U> list = this.Func_2(inf);
			if (list == null)
			{
				list = new List<U>(len);
				this.Action_2(inf, list);
			}
			return list;
		}

		// Token: 0x06011E53 RID: 73299 RVA: 0x006767D0 File Offset: 0x006749D0
		public List<U> method_3(T inf, GClass1484 w, out int len)
		{
			List<U> list = this.Func_2(inf);
			if (list == null)
			{
				len = 0;
				w.Put(0);
				return null;
			}
			len = list.Count;
			w.Put((ushort)len);
			return list;
		}

		// Token: 0x06011E54 RID: 73300 RVA: 0x0067680C File Offset: 0x00674A0C
		public override void Init(MethodInfo getMethod, MethodInfo setMethod, GClass1486.CallType type)
		{
			base.Init(getMethod, setMethod, type);
			if (type == GClass1486.CallType.Array)
			{
				this.Func_1 = (Func<T, U[]>)Delegate.CreateDelegate(typeof(Func<T, U[]>), getMethod);
				this.Action_1 = (Action<T, U[]>)Delegate.CreateDelegate(typeof(Action<T, U[]>), setMethod);
				return;
			}
			if (type != GClass1486.CallType.List)
			{
				this.Func_0 = (Func<T, U>)Delegate.CreateDelegate(typeof(Func<T, U>), getMethod);
				this.Action_0 = (Action<T, U>)Delegate.CreateDelegate(typeof(Action<T, U>), setMethod);
				return;
			}
			this.Func_2 = (Func<T, List<U>>)Delegate.CreateDelegate(typeof(Func<T, List<U>>), getMethod);
			this.Action_2 = (Action<T, List<U>>)Delegate.CreateDelegate(typeof(Action<T, List<U>>), setMethod);
		}

		// Token: 0x06011E55 RID: 73301 RVA: 0x0023A6AA File Offset: 0x002388AA
		public Class957()
		{
		}

		// Token: 0x0400E715 RID: 59157
		[NonSerialized]
		public Func<T, U> Func_0;

		// Token: 0x0400E716 RID: 59158
		[NonSerialized]
		public Action<T, U> Action_0;

		// Token: 0x0400E717 RID: 59159
		[NonSerialized]
		public Func<T, U[]> Func_1;

		// Token: 0x0400E718 RID: 59160
		[NonSerialized]
		public Action<T, U[]> Action_1;

		// Token: 0x0400E719 RID: 59161
		[NonSerialized]
		public Func<T, List<U>> Func_2;

		// Token: 0x0400E71A RID: 59162
		[NonSerialized]
		public Action<T, List<U>> Action_2;
	}

	// Token: 0x020027F7 RID: 10231
	public abstract class Class958<T, U> : GClass1486.Class957<T, U>
	{
		// Token: 0x06011E56 RID: 73302
		public abstract void vmethod_0(GClass1482 r, out U prop);

		// Token: 0x06011E57 RID: 73303
		public abstract void vmethod_1(GClass1484 w, ref U prop);

		// Token: 0x06011E58 RID: 73304 RVA: 0x006768D0 File Offset: 0x00674AD0
		public override void Read(T inf, GClass1482 r)
		{
			U arg;
			this.vmethod_0(r, out arg);
			this.Action_0(inf, arg);
		}

		// Token: 0x06011E59 RID: 73305 RVA: 0x006768F4 File Offset: 0x00674AF4
		public override void Write(T inf, GClass1484 w)
		{
			U u = this.Func_0(inf);
			this.vmethod_1(w, ref u);
		}

		// Token: 0x06011E5A RID: 73306 RVA: 0x00676918 File Offset: 0x00674B18
		public override void ReadArray(T inf, GClass1482 r)
		{
			U[] array = base.method_0(inf, r);
			for (int i = 0; i < array.Length; i++)
			{
				this.vmethod_0(r, out array[i]);
			}
		}

		// Token: 0x06011E5B RID: 73307 RVA: 0x0067694C File Offset: 0x00674B4C
		public override void WriteArray(T inf, GClass1484 w)
		{
			U[] array = base.method_1(inf, w);
			for (int i = 0; i < array.Length; i++)
			{
				this.vmethod_1(w, ref array[i]);
			}
		}

		// Token: 0x06011E5C RID: 73308 RVA: 0x0023A6B2 File Offset: 0x002388B2
		public Class958()
		{
		}
	}

	// Token: 0x020027F8 RID: 10232
	public class Class961<T, U> : GClass1486.Class957<T, U>
	{
		// Token: 0x06011E5D RID: 73309 RVA: 0x0023A6BA File Offset: 0x002388BA
		public Class961(Action<GClass1484, U> write, Func<GClass1482, U> read)
		{
			this.Action_3 = write;
			this.Func_3 = read;
		}

		// Token: 0x06011E5E RID: 73310 RVA: 0x0023A6D0 File Offset: 0x002388D0
		public override void Read(T inf, GClass1482 r)
		{
			this.Action_0(inf, this.Func_3(r));
		}

		// Token: 0x06011E5F RID: 73311 RVA: 0x0023A6EA File Offset: 0x002388EA
		public override void Write(T inf, GClass1484 w)
		{
			this.Action_3(w, this.Func_0(inf));
		}

		// Token: 0x06011E60 RID: 73312 RVA: 0x00676980 File Offset: 0x00674B80
		public override void ReadList(T inf, GClass1482 r)
		{
			int num;
			List<U> list = base.method_2(inf, r, out num);
			int count = list.Count;
			for (int i = 0; i < num; i++)
			{
				if (i < count)
				{
					list[i] = this.Func_3(r);
				}
				else
				{
					list.Add(this.Func_3(r));
				}
			}
			if (num < count)
			{
				list.RemoveRange(num, count - num);
			}
		}

		// Token: 0x06011E61 RID: 73313 RVA: 0x006769E4 File Offset: 0x00674BE4
		public override void WriteList(T inf, GClass1484 w)
		{
			int num;
			List<U> list = base.method_3(inf, w, out num);
			for (int i = 0; i < num; i++)
			{
				this.Action_3(w, list[i]);
			}
		}

		// Token: 0x06011E62 RID: 73314 RVA: 0x00676A1C File Offset: 0x00674C1C
		public override void ReadArray(T inf, GClass1482 r)
		{
			U[] array = base.method_0(inf, r);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i] = this.Func_3(r);
			}
		}

		// Token: 0x06011E63 RID: 73315 RVA: 0x00676A58 File Offset: 0x00674C58
		public override void WriteArray(T inf, GClass1484 w)
		{
			U[] array = base.method_1(inf, w);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				this.Action_3(w, array[i]);
			}
		}

		// Token: 0x0400E71B RID: 59163
		[NonSerialized]
		public Action<GClass1484, U> Action_3;

		// Token: 0x0400E71C RID: 59164
		[NonSerialized]
		public Func<GClass1482, U> Func_3;
	}

	// Token: 0x020027F9 RID: 10233
	public class Class962<T, U> : GClass1486.Class957<T, U> where U : struct, GInterface143
	{
		// Token: 0x06011E64 RID: 73316 RVA: 0x0023A704 File Offset: 0x00238904
		public override void Read(T inf, GClass1482 r)
		{
			this.Gparam_0.Deserialize(r);
			this.Action_0(inf, this.Gparam_0);
		}

		// Token: 0x06011E65 RID: 73317 RVA: 0x0023A72A File Offset: 0x0023892A
		public override void Write(T inf, GClass1484 w)
		{
			this.Gparam_0 = this.Func_0(inf);
			this.Gparam_0.Serialize(w);
		}

		// Token: 0x06011E66 RID: 73318 RVA: 0x00676A94 File Offset: 0x00674C94
		public override void ReadList(T inf, GClass1482 r)
		{
			int num;
			List<U> list = base.method_2(inf, r, out num);
			int count = list.Count;
			for (int i = 0; i < num; i++)
			{
				U u = default(U);
				u.Deserialize(r);
				if (i < count)
				{
					list[i] = u;
				}
				else
				{
					list.Add(u);
				}
			}
			if (num < count)
			{
				list.RemoveRange(num, count - num);
			}
		}

		// Token: 0x06011E67 RID: 73319 RVA: 0x00676AFC File Offset: 0x00674CFC
		public override void WriteList(T inf, GClass1484 w)
		{
			int num;
			List<U> list = base.method_3(inf, w, out num);
			for (int i = 0; i < num; i++)
			{
				U u = list[i];
				u.Serialize(w);
			}
		}

		// Token: 0x06011E68 RID: 73320 RVA: 0x00676B38 File Offset: 0x00674D38
		public override void ReadArray(T inf, GClass1482 r)
		{
			U[] array = base.method_0(inf, r);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i].Deserialize(r);
			}
		}

		// Token: 0x06011E69 RID: 73321 RVA: 0x00676B74 File Offset: 0x00674D74
		public override void WriteArray(T inf, GClass1484 w)
		{
			U[] array = base.method_1(inf, w);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i].Serialize(w);
			}
		}

		// Token: 0x0400E71D RID: 59165
		[NonSerialized]
		public U Gparam_0;
	}

	// Token: 0x020027FA RID: 10234
	public class Class963<T, U> : GClass1486.Class957<T, U> where U : class, GInterface143
	{
		// Token: 0x06011E6B RID: 73323 RVA: 0x0023A758 File Offset: 0x00238958
		public Class963(Func<U> constructor)
		{
			this.Func_3 = constructor;
		}

		// Token: 0x06011E6C RID: 73324 RVA: 0x00676BB0 File Offset: 0x00674DB0
		public override void Read(T inf, GClass1482 r)
		{
			U u = this.Func_3();
			u.Deserialize(r);
			this.Action_0(inf, u);
		}

		// Token: 0x06011E6D RID: 73325 RVA: 0x00676BE4 File Offset: 0x00674DE4
		public override void Write(T inf, GClass1484 w)
		{
			U u = this.Func_0(inf);
			if (u != null)
			{
				u.Serialize(w);
			}
		}

		// Token: 0x06011E6E RID: 73326 RVA: 0x00676C14 File Offset: 0x00674E14
		public override void ReadList(T inf, GClass1482 r)
		{
			int num;
			List<U> list = base.method_2(inf, r, out num);
			int count = list.Count;
			for (int i = 0; i < num; i++)
			{
				if (i < count)
				{
					list[i].Deserialize(r);
				}
				else
				{
					U u = this.Func_3();
					u.Deserialize(r);
					list.Add(u);
				}
			}
			if (num < count)
			{
				list.RemoveRange(num, count - num);
			}
		}

		// Token: 0x06011E6F RID: 73327 RVA: 0x00676C88 File Offset: 0x00674E88
		public override void WriteList(T inf, GClass1484 w)
		{
			int num;
			List<U> list = base.method_3(inf, w, out num);
			for (int i = 0; i < num; i++)
			{
				list[i].Serialize(w);
			}
		}

		// Token: 0x06011E70 RID: 73328 RVA: 0x00676CC0 File Offset: 0x00674EC0
		public override void ReadArray(T inf, GClass1482 r)
		{
			U[] array = base.method_0(inf, r);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i] = this.Func_3();
				array[i].Deserialize(r);
			}
		}

		// Token: 0x06011E71 RID: 73329 RVA: 0x00676D0C File Offset: 0x00674F0C
		public override void WriteArray(T inf, GClass1484 w)
		{
			U[] array = base.method_1(inf, w);
			int num = array.Length;
			for (int i = 0; i < num; i++)
			{
				array[i].Serialize(w);
			}
		}

		// Token: 0x0400E71E RID: 59166
		[NonSerialized]
		public Func<U> Func_3;
	}

	// Token: 0x020027FB RID: 10235
	public class Class964<T> : GClass1486.Class957<T, int>
	{
		// Token: 0x06011E72 RID: 73330 RVA: 0x0023A767 File Offset: 0x00238967
		public override void Read(T inf, GClass1482 r)
		{
			this.Action_0(inf, r.GetInt());
		}

		// Token: 0x06011E73 RID: 73331 RVA: 0x0023A77B File Offset: 0x0023897B
		public override void Write(T inf, GClass1484 w)
		{
			w.Put(this.Func_0(inf));
		}

		// Token: 0x06011E74 RID: 73332 RVA: 0x0023A78F File Offset: 0x0023898F
		public override void ReadArray(T inf, GClass1482 r)
		{
			this.Action_1(inf, r.GetIntArray());
		}

		// Token: 0x06011E75 RID: 73333 RVA: 0x0023A7A3 File Offset: 0x002389A3
		public override void WriteArray(T inf, GClass1484 w)
		{
			w.PutArray(this.Func_1(inf));
		}
	}

	// Token: 0x020027FC RID: 10236
	public class Class965<T> : GClass1486.Class957<T, uint>
	{
		// Token: 0x06011E77 RID: 73335 RVA: 0x0023A7BF File Offset: 0x002389BF
		public override void Read(T inf, GClass1482 r)
		{
			this.Action_0(inf, r.GetUInt());
		}

		// Token: 0x06011E78 RID: 73336 RVA: 0x0023A7D3 File Offset: 0x002389D3
		public override void Write(T inf, GClass1484 w)
		{
			w.Put(this.Func_0(inf));
		}

		// Token: 0x06011E79 RID: 73337 RVA: 0x0023A7E7 File Offset: 0x002389E7
		public override void ReadArray(T inf, GClass1482 r)
		{
			this.Action_1(inf, r.GetUIntArray());
		}

		// Token: 0x06011E7A RID: 73338 RVA: 0x0023A7FB File Offset: 0x002389FB
		public override void WriteArray(T inf, GClass1484 w)
		{
			w.PutArray(this.Func_1(inf));
		}
	}

	// Token: 0x020027FD RID: 10237
	public class Class966<T> : GClass1486.Class957<T, short>
	{
		// Token: 0x06011E7C RID: 73340 RVA: 0x0023A817 File Offset: 0x00238A17
		public override void Read(T inf, GClass1482 r)
		{
			this.Action_0(inf, r.GetShort());
		}

		// Token: 0x06011E7D RID: 73341 RVA: 0x0023A82B File Offset: 0x00238A2B
		public override void Write(T inf, GClass1484 w)
		{
			w.Put(this.Func_0(inf));
		}

		// Token: 0x06011E7E RID: 73342 RVA: 0x0023A83F File Offset: 0x00238A3F
		public override void ReadArray(T inf, GClass1482 r)
		{
			this.Action_1(inf, r.GetShortArray());
		}

		// Token: 0x06011E7F RID: 73343 RVA: 0x0023A853 File Offset: 0x00238A53
		public override void WriteArray(T inf, GClass1484 w)
		{
			w.PutArray(this.Func_1(inf));
		}
	}

	// Token: 0x020027FE RID: 10238
	public class Class967<T> : GClass1486.Class957<T, ushort>
	{
		// Token: 0x06011E81 RID: 73345 RVA: 0x0023A86F File Offset: 0x00238A6F
		public override void Read(T inf, GClass1482 r)
		{
			this.Action_0(inf, r.GetUShort());
		}

		// Token: 0x06011E82 RID: 73346 RVA: 0x0023A883 File Offset: 0x00238A83
		public override void Write(T inf, GClass1484 w)
		{
			w.Put(this.Func_0(inf));
		}

		// Token: 0x06011E83 RID: 73347 RVA: 0x0023A897 File Offset: 0x00238A97
		public override void ReadArray(T inf, GClass1482 r)
		{
			this.Action_1(inf, r.GetUShortArray());
		}

		// Token: 0x06011E84 RID: 73348 RVA: 0x0023A8AB File Offset: 0x00238AAB
		public override void WriteArray(T inf, GClass1484 w)
		{
			w.PutArray(this.Func_1(inf));
		}
	}

	// Token: 0x020027FF RID: 10239
	public class Class968<T> : GClass1486.Class957<T, long>
	{
		// Token: 0x06011E86 RID: 73350 RVA: 0x0023A8C7 File Offset: 0x00238AC7
		public override void Read(T inf, GClass1482 r)
		{
			this.Action_0(inf, r.GetLong());
		}

		// Token: 0x06011E87 RID: 73351 RVA: 0x0023A8DB File Offset: 0x00238ADB
		public override void Write(T inf, GClass1484 w)
		{
			w.Put(this.Func_0(inf));
		}

		// Token: 0x06011E88 RID: 73352 RVA: 0x0023A8EF File Offset: 0x00238AEF
		public override void ReadArray(T inf, GClass1482 r)
		{
			this.Action_1(inf, r.GetLongArray());
		}

		// Token: 0x06011E89 RID: 73353 RVA: 0x0023A903 File Offset: 0x00238B03
		public override void WriteArray(T inf, GClass1484 w)
		{
			w.PutArray(this.Func_1(inf));
		}
	}

	// Token: 0x02002800 RID: 10240
	public class Class969<T> : GClass1486.Class957<T, ulong>
	{
		// Token: 0x06011E8B RID: 73355 RVA: 0x0023A91F File Offset: 0x00238B1F
		public override void Read(T inf, GClass1482 r)
		{
			this.Action_0(inf, r.GetULong());
		}

		// Token: 0x06011E8C RID: 73356 RVA: 0x0023A933 File Offset: 0x00238B33
		public override void Write(T inf, GClass1484 w)
		{
			w.Put(this.Func_0(inf));
		}

		// Token: 0x06011E8D RID: 73357 RVA: 0x0023A947 File Offset: 0x00238B47
		public override void ReadArray(T inf, GClass1482 r)
		{
			this.Action_1(inf, r.GetULongArray());
		}

		// Token: 0x06011E8E RID: 73358 RVA: 0x0023A95B File Offset: 0x00238B5B
		public override void WriteArray(T inf, GClass1484 w)
		{
			w.PutArray(this.Func_1(inf));
		}
	}

	// Token: 0x02002801 RID: 10241
	public class Class970<T> : GClass1486.Class957<T, byte>
	{
		// Token: 0x06011E90 RID: 73360 RVA: 0x0023A977 File Offset: 0x00238B77
		public override void Read(T inf, GClass1482 r)
		{
			this.Action_0(inf, r.GetByte());
		}

		// Token: 0x06011E91 RID: 73361 RVA: 0x0023A98B File Offset: 0x00238B8B
		public override void Write(T inf, GClass1484 w)
		{
			w.Put(this.Func_0(inf));
		}

		// Token: 0x06011E92 RID: 73362 RVA: 0x0023A99F File Offset: 0x00238B9F
		public override void ReadArray(T inf, GClass1482 r)
		{
			this.Action_1(inf, r.GetBytesWithLength());
		}

		// Token: 0x06011E93 RID: 73363 RVA: 0x0023A9B3 File Offset: 0x00238BB3
		public override void WriteArray(T inf, GClass1484 w)
		{
			w.PutBytesWithLength(this.Func_1(inf));
		}
	}

	// Token: 0x02002802 RID: 10242
	public class Class971<T> : GClass1486.Class957<T, sbyte>
	{
		// Token: 0x06011E95 RID: 73365 RVA: 0x0023A9CF File Offset: 0x00238BCF
		public override void Read(T inf, GClass1482 r)
		{
			this.Action_0(inf, r.GetSByte());
		}

		// Token: 0x06011E96 RID: 73366 RVA: 0x0023A9E3 File Offset: 0x00238BE3
		public override void Write(T inf, GClass1484 w)
		{
			w.Put(this.Func_0(inf));
		}

		// Token: 0x06011E97 RID: 73367 RVA: 0x0023A9F7 File Offset: 0x00238BF7
		public override void ReadArray(T inf, GClass1482 r)
		{
			this.Action_1(inf, r.GetSBytesWithLength());
		}

		// Token: 0x06011E98 RID: 73368 RVA: 0x0023AA0B File Offset: 0x00238C0B
		public override void WriteArray(T inf, GClass1484 w)
		{
			w.PutSBytesWithLength(this.Func_1(inf));
		}
	}

	// Token: 0x02002803 RID: 10243
	public class Class972<T> : GClass1486.Class957<T, float>
	{
		// Token: 0x06011E9A RID: 73370 RVA: 0x0023AA27 File Offset: 0x00238C27
		public override void Read(T inf, GClass1482 r)
		{
			this.Action_0(inf, r.GetFloat());
		}

		// Token: 0x06011E9B RID: 73371 RVA: 0x0023AA3B File Offset: 0x00238C3B
		public override void Write(T inf, GClass1484 w)
		{
			w.Put(this.Func_0(inf));
		}

		// Token: 0x06011E9C RID: 73372 RVA: 0x0023AA4F File Offset: 0x00238C4F
		public override void ReadArray(T inf, GClass1482 r)
		{
			this.Action_1(inf, r.GetFloatArray());
		}

		// Token: 0x06011E9D RID: 73373 RVA: 0x0023AA63 File Offset: 0x00238C63
		public override void WriteArray(T inf, GClass1484 w)
		{
			w.PutArray(this.Func_1(inf));
		}
	}

	// Token: 0x02002804 RID: 10244
	public class Class973<T> : GClass1486.Class957<T, double>
	{
		// Token: 0x06011E9F RID: 73375 RVA: 0x0023AA7F File Offset: 0x00238C7F
		public override void Read(T inf, GClass1482 r)
		{
			this.Action_0(inf, r.GetDouble());
		}

		// Token: 0x06011EA0 RID: 73376 RVA: 0x0023AA93 File Offset: 0x00238C93
		public override void Write(T inf, GClass1484 w)
		{
			w.Put(this.Func_0(inf));
		}

		// Token: 0x06011EA1 RID: 73377 RVA: 0x0023AAA7 File Offset: 0x00238CA7
		public override void ReadArray(T inf, GClass1482 r)
		{
			this.Action_1(inf, r.GetDoubleArray());
		}

		// Token: 0x06011EA2 RID: 73378 RVA: 0x0023AABB File Offset: 0x00238CBB
		public override void WriteArray(T inf, GClass1484 w)
		{
			w.PutArray(this.Func_1(inf));
		}
	}

	// Token: 0x02002805 RID: 10245
	public class Class974<T> : GClass1486.Class957<T, bool>
	{
		// Token: 0x06011EA4 RID: 73380 RVA: 0x0023AAD7 File Offset: 0x00238CD7
		public override void Read(T inf, GClass1482 r)
		{
			this.Action_0(inf, r.GetBool());
		}

		// Token: 0x06011EA5 RID: 73381 RVA: 0x0023AAEB File Offset: 0x00238CEB
		public override void Write(T inf, GClass1484 w)
		{
			w.Put(this.Func_0(inf));
		}

		// Token: 0x06011EA6 RID: 73382 RVA: 0x0023AAFF File Offset: 0x00238CFF
		public override void ReadArray(T inf, GClass1482 r)
		{
			this.Action_1(inf, r.GetBoolArray());
		}

		// Token: 0x06011EA7 RID: 73383 RVA: 0x0023AB13 File Offset: 0x00238D13
		public override void WriteArray(T inf, GClass1484 w)
		{
			w.PutArray(this.Func_1(inf));
		}
	}

	// Token: 0x02002806 RID: 10246
	public class Class959<T> : GClass1486.Class958<T, char>
	{
		// Token: 0x06011EA9 RID: 73385 RVA: 0x0023AB2F File Offset: 0x00238D2F
		public override void vmethod_1(GClass1484 w, ref char prop)
		{
			w.Put(prop);
		}

		// Token: 0x06011EAA RID: 73386 RVA: 0x0023AB39 File Offset: 0x00238D39
		public override void vmethod_0(GClass1482 r, out char prop)
		{
			prop = r.GetChar();
		}
	}

	// Token: 0x02002807 RID: 10247
	public class Class960<T> : GClass1486.Class958<T, IPEndPoint>
	{
		// Token: 0x06011EAC RID: 73388 RVA: 0x0023AB4B File Offset: 0x00238D4B
		public override void vmethod_1(GClass1484 w, ref IPEndPoint prop)
		{
			w.Put(prop);
		}

		// Token: 0x06011EAD RID: 73389 RVA: 0x0023AB55 File Offset: 0x00238D55
		public override void vmethod_0(GClass1482 r, out IPEndPoint prop)
		{
			prop = r.GetNetEndPoint();
		}
	}

	// Token: 0x02002808 RID: 10248
	public class Class975<T> : GClass1486.Class957<T, string>
	{
		// Token: 0x06011EAF RID: 73391 RVA: 0x0023AB67 File Offset: 0x00238D67
		public Class975(int maxLength)
		{
			this.Int_0 = ((maxLength > 0) ? maxLength : 32767);
		}

		// Token: 0x06011EB0 RID: 73392 RVA: 0x0023AB81 File Offset: 0x00238D81
		public override void Read(T inf, GClass1482 r)
		{
			this.Action_0(inf, r.GetString(this.Int_0));
		}

		// Token: 0x06011EB1 RID: 73393 RVA: 0x0023AB9B File Offset: 0x00238D9B
		public override void Write(T inf, GClass1484 w)
		{
			w.Put(this.Func_0(inf), this.Int_0);
		}

		// Token: 0x06011EB2 RID: 73394 RVA: 0x0023ABB5 File Offset: 0x00238DB5
		public override void ReadArray(T inf, GClass1482 r)
		{
			this.Action_1(inf, r.GetStringArray(this.Int_0));
		}

		// Token: 0x06011EB3 RID: 73395 RVA: 0x0023ABCF File Offset: 0x00238DCF
		public override void WriteArray(T inf, GClass1484 w)
		{
			w.PutArray(this.Func_1(inf), this.Int_0);
		}

		// Token: 0x0400E71F RID: 59167
		[NonSerialized]
		public int Int_0;
	}

	// Token: 0x02002809 RID: 10249
	public class Class976<T> : GClass1486.Class956<T>
	{
		// Token: 0x06011EB4 RID: 73396 RVA: 0x0023ABE9 File Offset: 0x00238DE9
		public Class976(PropertyInfo property, Type propertyType)
		{
			this.PropertyInfo_0 = property;
			this.Type_0 = propertyType;
		}

		// Token: 0x06011EB5 RID: 73397 RVA: 0x0023ABFF File Offset: 0x00238DFF
		public override void Read(T inf, GClass1482 r)
		{
			this.PropertyInfo_0.SetValue(inf, Enum.ToObject(this.Type_0, r.GetByte()), null);
		}

		// Token: 0x06011EB6 RID: 73398 RVA: 0x0023AC24 File Offset: 0x00238E24
		public override void Write(T inf, GClass1484 w)
		{
			w.Put((byte)this.PropertyInfo_0.GetValue(inf, null));
		}

		// Token: 0x06011EB7 RID: 73399 RVA: 0x0023AC43 File Offset: 0x00238E43
		public override void ReadArray(T inf, GClass1482 r)
		{
			throw new GException13("Unsupported type: Enum[]");
		}

		// Token: 0x06011EB8 RID: 73400 RVA: 0x0023AC4F File Offset: 0x00238E4F
		public override void WriteArray(T inf, GClass1484 w)
		{
			throw new GException13("Unsupported type: Enum[]");
		}

		// Token: 0x06011EB9 RID: 73401 RVA: 0x0023AC5B File Offset: 0x00238E5B
		public override void ReadList(T inf, GClass1482 r)
		{
			throw new GException13("Unsupported type: List<Enum>");
		}

		// Token: 0x06011EBA RID: 73402 RVA: 0x0023AC67 File Offset: 0x00238E67
		public override void WriteList(T inf, GClass1484 w)
		{
			throw new GException13("Unsupported type: List<Enum>");
		}

		// Token: 0x0400E720 RID: 59168
		[NonSerialized]
		public PropertyInfo PropertyInfo_0;

		// Token: 0x0400E721 RID: 59169
		[NonSerialized]
		public Type Type_0;
	}

	// Token: 0x0200280A RID: 10250
	public class Class977<T> : GClass1486.Class976<T>
	{
		// Token: 0x06011EBB RID: 73403 RVA: 0x0023AC73 File Offset: 0x00238E73
		public Class977(PropertyInfo property, Type propertyType) : base(property, propertyType)
		{
		}

		// Token: 0x06011EBC RID: 73404 RVA: 0x0023AC7D File Offset: 0x00238E7D
		public override void Read(T inf, GClass1482 r)
		{
			this.PropertyInfo_0.SetValue(inf, Enum.ToObject(this.Type_0, r.GetInt()), null);
		}

		// Token: 0x06011EBD RID: 73405 RVA: 0x0023ACA2 File Offset: 0x00238EA2
		public override void Write(T inf, GClass1484 w)
		{
			w.Put((int)this.PropertyInfo_0.GetValue(inf, null));
		}
	}

	// Token: 0x0200280B RID: 10251
	public class Class978<T>
	{
		// Token: 0x06011EBE RID: 73406 RVA: 0x0023ACC1 File Offset: 0x00238EC1
		public Class978(List<GClass1486.Class956<T>> serializers)
		{
			this.Int_0 = serializers.Count;
			this.Class956_0 = serializers.ToArray();
		}

		// Token: 0x06011EBF RID: 73407 RVA: 0x00676D44 File Offset: 0x00674F44
		public void Write(T obj, GClass1484 writer)
		{
			for (int i = 0; i < this.Int_0; i++)
			{
				GClass1486.Class956<T> @class = this.Class956_0[i];
				if (@class.Type == GClass1486.CallType.Basic)
				{
					@class.Write(obj, writer);
				}
				else if (@class.Type == GClass1486.CallType.Array)
				{
					@class.WriteArray(obj, writer);
				}
				else
				{
					@class.WriteList(obj, writer);
				}
			}
		}

		// Token: 0x06011EC0 RID: 73408 RVA: 0x00676D98 File Offset: 0x00674F98
		public void Read(T obj, GClass1482 reader)
		{
			for (int i = 0; i < this.Int_0; i++)
			{
				GClass1486.Class956<T> @class = this.Class956_0[i];
				if (@class.Type == GClass1486.CallType.Basic)
				{
					@class.Read(obj, reader);
				}
				else if (@class.Type == GClass1486.CallType.Array)
				{
					@class.ReadArray(obj, reader);
				}
				else
				{
					@class.ReadList(obj, reader);
				}
			}
		}

		// Token: 0x0400E722 RID: 59170
		public static GClass1486.Class978<T> Instance;

		// Token: 0x0400E723 RID: 59171
		[NonSerialized]
		public GClass1486.Class956<T>[] Class956_0;

		// Token: 0x0400E724 RID: 59172
		[NonSerialized]
		public int Int_0;
	}

	// Token: 0x0200280C RID: 10252
	public abstract class Class979
	{
		// Token: 0x06011EC1 RID: 73409
		public abstract GClass1486.Class956<T> Get<T>();

		// Token: 0x06011EC2 RID: 73410 RVA: 0x0023ACE1 File Offset: 0x00238EE1
		public Class979()
		{
		}
	}

	// Token: 0x0200280D RID: 10253
	public class Class980<T> : GClass1486.Class979 where T : struct, GInterface143
	{
		// Token: 0x06011EC3 RID: 73411 RVA: 0x0023ACE9 File Offset: 0x00238EE9
		public override GClass1486.Class956<U> Get<U>()
		{
			return new GClass1486.Class962<U, T>();
		}
	}

	// Token: 0x0200280E RID: 10254
	public class Class981<T> : GClass1486.Class979 where T : class, GInterface143
	{
		// Token: 0x06011EC5 RID: 73413 RVA: 0x0023ACF8 File Offset: 0x00238EF8
		public Class981(Func<T> constructor)
		{
			this.Func_0 = constructor;
		}

		// Token: 0x06011EC6 RID: 73414 RVA: 0x0023AD07 File Offset: 0x00238F07
		public override GClass1486.Class956<U> Get<U>()
		{
			return new GClass1486.Class963<U, T>(this.Func_0);
		}

		// Token: 0x0400E725 RID: 59173
		[NonSerialized]
		public Func<T> Func_0;
	}

	// Token: 0x0200280F RID: 10255
	public class Class982<T> : GClass1486.Class979
	{
		// Token: 0x06011EC7 RID: 73415 RVA: 0x0023AD14 File Offset: 0x00238F14
		public Class982(Action<GClass1484, T> writer, Func<GClass1482, T> reader)
		{
			this.Action_0 = writer;
			this.Func_0 = reader;
		}

		// Token: 0x06011EC8 RID: 73416 RVA: 0x0023AD2A File Offset: 0x00238F2A
		public override GClass1486.Class956<U> Get<U>()
		{
			return new GClass1486.Class961<U, T>(this.Action_0, this.Func_0);
		}

		// Token: 0x0400E726 RID: 59174
		[NonSerialized]
		public Action<GClass1484, T> Action_0;

		// Token: 0x0400E727 RID: 59175
		[NonSerialized]
		public Func<GClass1482, T> Func_0;
	}
}

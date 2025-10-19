using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using FlyingWormConsole3.LiteNetLib;

// Token: 0x02000E28 RID: 3624
public class GClass1485
{
	// Token: 0x060070A7 RID: 28839 RVA: 0x001C3727 File Offset: 0x001C1927
	public GClass1485()
	{
		this.Gclass1486_0 = new GClass1486();
	}

	// Token: 0x060070A8 RID: 28840 RVA: 0x001C3750 File Offset: 0x001C1950
	public GClass1485(int maxStringLength)
	{
		this.Gclass1486_0 = new GClass1486(maxStringLength);
	}

	// Token: 0x060070A9 RID: 28841 RVA: 0x001C377A File Offset: 0x001C197A
	public virtual ulong GetHash<T>()
	{
		return GClass1485.Class947<T>.Id;
	}

	// Token: 0x060070AA RID: 28842 RVA: 0x0044AACC File Offset: 0x00448CCC
	public virtual GClass1485.SubscribeDelegate GetCallbackFromData(GClass1482 reader)
	{
		ulong @ulong = reader.GetULong();
		GClass1485.SubscribeDelegate result;
		if (!this.Dictionary_0.TryGetValue(@ulong, out result))
		{
			throw new GException14("Undefined packet in NetDataReader");
		}
		return result;
	}

	// Token: 0x060070AB RID: 28843 RVA: 0x001C3781 File Offset: 0x001C1981
	public virtual void WriteHash<T>(GClass1484 writer)
	{
		writer.Put(this.GetHash<T>());
	}

	// Token: 0x060070AC RID: 28844 RVA: 0x001C378F File Offset: 0x001C198F
	public void RegisterNestedType<T>() where T : struct, GInterface143
	{
		this.Gclass1486_0.RegisterNestedType<T>();
	}

	// Token: 0x060070AD RID: 28845 RVA: 0x001C379C File Offset: 0x001C199C
	public void RegisterNestedType<T>(Action<GClass1484, T> writeDelegate, Func<GClass1482, T> readDelegate)
	{
		this.Gclass1486_0.RegisterNestedType<T>(writeDelegate, readDelegate);
	}

	// Token: 0x060070AE RID: 28846 RVA: 0x001C37AB File Offset: 0x001C19AB
	public void RegisterNestedType<T>(Func<T> constructor) where T : class, GInterface143
	{
		this.Gclass1486_0.RegisterNestedType<T>(constructor);
	}

	// Token: 0x060070AF RID: 28847 RVA: 0x001C37B9 File Offset: 0x001C19B9
	public void ReadAllPackets(GClass1482 reader)
	{
		while (reader.AvailableBytes > 0)
		{
			this.ReadPacket(reader);
		}
	}

	// Token: 0x060070B0 RID: 28848 RVA: 0x001C37CE File Offset: 0x001C19CE
	public void ReadAllPackets(GClass1482 reader, object userData)
	{
		while (reader.AvailableBytes > 0)
		{
			this.ReadPacket(reader, userData);
		}
	}

	// Token: 0x060070B1 RID: 28849 RVA: 0x001C37E4 File Offset: 0x001C19E4
	public void ReadPacket(GClass1482 reader)
	{
		this.ReadPacket(reader, null);
	}

	// Token: 0x060070B2 RID: 28850 RVA: 0x001C37EE File Offset: 0x001C19EE
	public void Send<T>(GClass1477 peer, T packet, DeliveryMethod options) where T : class, new()
	{
		this.Gclass1484_0.Reset();
		this.Write<T>(this.Gclass1484_0, packet);
		peer.Send(this.Gclass1484_0, options);
	}

	// Token: 0x060070B3 RID: 28851 RVA: 0x001C3815 File Offset: 0x001C1A15
	public void SendNetSerializable<T>(GClass1477 peer, T packet, DeliveryMethod options) where T : GInterface143
	{
		this.Gclass1484_0.Reset();
		this.WriteNetSerializable<T>(this.Gclass1484_0, packet);
		peer.Send(this.Gclass1484_0, options);
	}

	// Token: 0x060070B4 RID: 28852 RVA: 0x001C383C File Offset: 0x001C1A3C
	public void Send<T>(GClass1476 manager, T packet, DeliveryMethod options) where T : class, new()
	{
		this.Gclass1484_0.Reset();
		this.Write<T>(this.Gclass1484_0, packet);
		manager.SendToAll(this.Gclass1484_0, options);
	}

	// Token: 0x060070B5 RID: 28853 RVA: 0x001C3863 File Offset: 0x001C1A63
	public void SendNetSerializable<T>(GClass1476 manager, T packet, DeliveryMethod options) where T : GInterface143
	{
		this.Gclass1484_0.Reset();
		this.WriteNetSerializable<T>(this.Gclass1484_0, packet);
		manager.SendToAll(this.Gclass1484_0, options);
	}

	// Token: 0x060070B6 RID: 28854 RVA: 0x001C388A File Offset: 0x001C1A8A
	public void Write<T>(GClass1484 writer, T packet) where T : class, new()
	{
		this.WriteHash<T>(writer);
		this.Gclass1486_0.Serialize<T>(writer, packet);
	}

	// Token: 0x060070B7 RID: 28855 RVA: 0x001C38A0 File Offset: 0x001C1AA0
	public void WriteNetSerializable<T>(GClass1484 writer, T packet) where T : GInterface143
	{
		this.WriteHash<T>(writer);
		packet.Serialize(writer);
	}

	// Token: 0x060070B8 RID: 28856 RVA: 0x001C38B7 File Offset: 0x001C1AB7
	public byte[] Write<T>(T packet) where T : class, new()
	{
		this.Gclass1484_0.Reset();
		this.WriteHash<T>(this.Gclass1484_0);
		this.Gclass1486_0.Serialize<T>(this.Gclass1484_0, packet);
		return this.Gclass1484_0.CopyData();
	}

	// Token: 0x060070B9 RID: 28857 RVA: 0x001C38ED File Offset: 0x001C1AED
	public byte[] WriteNetSerializable<T>(T packet) where T : GInterface143
	{
		this.Gclass1484_0.Reset();
		this.WriteHash<T>(this.Gclass1484_0);
		packet.Serialize(this.Gclass1484_0);
		return this.Gclass1484_0.CopyData();
	}

	// Token: 0x060070BA RID: 28858 RVA: 0x001C3924 File Offset: 0x001C1B24
	public void ReadPacket(GClass1482 reader, object userData)
	{
		this.GetCallbackFromData(reader)(reader, userData);
	}

	// Token: 0x060070BB RID: 28859 RVA: 0x0044AAFC File Offset: 0x00448CFC
	public void Subscribe<T>(Action<T> onReceive, Func<T> packetConstructor) where T : class, new()
	{
		GClass1485.Class948<T> @class = new GClass1485.Class948<T>();
		@class.packetConstructor = packetConstructor;
		@class.gclass1485_0 = this;
		@class.onReceive = onReceive;
		this.Gclass1486_0.Register<T>();
		this.Dictionary_0[this.GetHash<T>()] = new GClass1485.SubscribeDelegate(@class.method_0);
	}

	// Token: 0x060070BC RID: 28860 RVA: 0x0044AB4C File Offset: 0x00448D4C
	public void Subscribe<T, TUserData>(Action<T, TUserData> onReceive, Func<T> packetConstructor) where T : class, new()
	{
		GClass1485.Class949<T, TUserData> @class = new GClass1485.Class949<T, TUserData>();
		@class.packetConstructor = packetConstructor;
		@class.gclass1485_0 = this;
		@class.onReceive = onReceive;
		this.Gclass1486_0.Register<T>();
		this.Dictionary_0[this.GetHash<T>()] = new GClass1485.SubscribeDelegate(@class.method_0);
	}

	// Token: 0x060070BD RID: 28861 RVA: 0x0044AB9C File Offset: 0x00448D9C
	public void SubscribeReusable<T>(Action<T> onReceive) where T : class, new()
	{
		GClass1485.Class950<T> @class = new GClass1485.Class950<T>();
		@class.gclass1485_0 = this;
		@class.onReceive = onReceive;
		this.Gclass1486_0.Register<T>();
		@class.reference = Activator.CreateInstance<T>();
		this.Dictionary_0[this.GetHash<T>()] = new GClass1485.SubscribeDelegate(@class.method_0);
	}

	// Token: 0x060070BE RID: 28862 RVA: 0x0044ABF0 File Offset: 0x00448DF0
	public void SubscribeReusable<T, TUserData>(Action<T, TUserData> onReceive) where T : class, new()
	{
		GClass1485.Class951<T, TUserData> @class = new GClass1485.Class951<T, TUserData>();
		@class.gclass1485_0 = this;
		@class.onReceive = onReceive;
		this.Gclass1486_0.Register<T>();
		@class.reference = Activator.CreateInstance<T>();
		this.Dictionary_0[this.GetHash<T>()] = new GClass1485.SubscribeDelegate(@class.method_0);
	}

	// Token: 0x060070BF RID: 28863 RVA: 0x0044AC44 File Offset: 0x00448E44
	public void SubscribeNetSerializable<T, TUserData>(Action<T, TUserData> onReceive, Func<T> packetConstructor) where T : GInterface143
	{
		GClass1485.Class952<T, TUserData> @class = new GClass1485.Class952<T, TUserData>();
		@class.packetConstructor = packetConstructor;
		@class.onReceive = onReceive;
		this.Dictionary_0[this.GetHash<T>()] = new GClass1485.SubscribeDelegate(@class.method_0);
	}

	// Token: 0x060070C0 RID: 28864 RVA: 0x0044AC84 File Offset: 0x00448E84
	public void SubscribeNetSerializable<T>(Action<T> onReceive, Func<T> packetConstructor) where T : GInterface143
	{
		GClass1485.Class953<T> @class = new GClass1485.Class953<T>();
		@class.packetConstructor = packetConstructor;
		@class.onReceive = onReceive;
		this.Dictionary_0[this.GetHash<T>()] = new GClass1485.SubscribeDelegate(@class.method_0);
	}

	// Token: 0x060070C1 RID: 28865 RVA: 0x0044ACC4 File Offset: 0x00448EC4
	public void SubscribeNetSerializable<T, TUserData>(Action<T, TUserData> onReceive) where T : GInterface143, new()
	{
		GClass1485.Class954<T, TUserData> @class = new GClass1485.Class954<T, TUserData>();
		@class.onReceive = onReceive;
		@class.reference = Activator.CreateInstance<T>();
		this.Dictionary_0[this.GetHash<T>()] = new GClass1485.SubscribeDelegate(@class.method_0);
	}

	// Token: 0x060070C2 RID: 28866 RVA: 0x0044AD08 File Offset: 0x00448F08
	public void SubscribeNetSerializable<T>(Action<T> onReceive) where T : GInterface143, new()
	{
		GClass1485.Class955<T> @class = new GClass1485.Class955<T>();
		@class.onReceive = onReceive;
		@class.reference = Activator.CreateInstance<T>();
		this.Dictionary_0[this.GetHash<T>()] = new GClass1485.SubscribeDelegate(@class.method_0);
	}

	// Token: 0x060070C3 RID: 28867 RVA: 0x001C3934 File Offset: 0x001C1B34
	public bool RemoveSubscription<T>()
	{
		return this.Dictionary_0.Remove(this.GetHash<T>());
	}

	// Token: 0x04006207 RID: 25095
	[NonSerialized]
	public GClass1486 Gclass1486_0;

	// Token: 0x04006208 RID: 25096
	[NonSerialized]
	public Dictionary<ulong, GClass1485.SubscribeDelegate> Dictionary_0 = new Dictionary<ulong, GClass1485.SubscribeDelegate>();

	// Token: 0x04006209 RID: 25097
	[NonSerialized]
	public GClass1484 Gclass1484_0 = new GClass1484();

	// Token: 0x020027EA RID: 10218
	public abstract class Class947<T>
	{
		// Token: 0x06011E2F RID: 73263 RVA: 0x006765E8 File Offset: 0x006747E8
		static Class947()
		{
			ulong num = 14695981039346656037UL;
			string text = typeof(T).ToString();
			for (int i = 0; i < text.Length; i++)
			{
				num ^= (ulong)text[i];
				num *= 1099511628211UL;
			}
			GClass1485.Class947<T>.Id = num;
		}

		// Token: 0x0400E6FB RID: 59131
		public static readonly ulong Id;
	}

	// Token: 0x020027EB RID: 10219
	// (Invoke) Token: 0x06011E31 RID: 73265
	public delegate void SubscribeDelegate(GClass1482 reader, object userData);

	// Token: 0x020027EC RID: 10220
	[CompilerGenerated]
	public class Class948<T> where T : class, new()
	{
		// Token: 0x06011E35 RID: 73269 RVA: 0x00676640 File Offset: 0x00674840
		public void method_0(GClass1482 reader, object userData)
		{
			T t = this.packetConstructor();
			this.gclass1485_0.Gclass1486_0.Deserialize<T>(reader, t);
			this.onReceive(t);
		}

		// Token: 0x0400E6FC RID: 59132
		public Func<T> packetConstructor;

		// Token: 0x0400E6FD RID: 59133
		public GClass1485 gclass1485_0;

		// Token: 0x0400E6FE RID: 59134
		public Action<T> onReceive;
	}

	// Token: 0x020027ED RID: 10221
	[CompilerGenerated]
	public class Class949<T, U> where T : class, new()
	{
		// Token: 0x06011E37 RID: 73271 RVA: 0x00676678 File Offset: 0x00674878
		public void method_0(GClass1482 reader, object userData)
		{
			T t = this.packetConstructor();
			this.gclass1485_0.Gclass1486_0.Deserialize<T>(reader, t);
			this.onReceive(t, (U)((object)userData));
		}

		// Token: 0x0400E6FF RID: 59135
		public Func<T> packetConstructor;

		// Token: 0x0400E700 RID: 59136
		public GClass1485 gclass1485_0;

		// Token: 0x0400E701 RID: 59137
		public Action<T, U> onReceive;
	}

	// Token: 0x020027EE RID: 10222
	[CompilerGenerated]
	public class Class950<T> where T : class, new()
	{
		// Token: 0x06011E39 RID: 73273 RVA: 0x0023A515 File Offset: 0x00238715
		public void method_0(GClass1482 reader, object userData)
		{
			this.gclass1485_0.Gclass1486_0.Deserialize<T>(reader, this.reference);
			this.onReceive(this.reference);
		}

		// Token: 0x0400E702 RID: 59138
		public GClass1485 gclass1485_0;

		// Token: 0x0400E703 RID: 59139
		public T reference;

		// Token: 0x0400E704 RID: 59140
		public Action<T> onReceive;
	}

	// Token: 0x020027EF RID: 10223
	[CompilerGenerated]
	public class Class951<T, U> where T : class, new()
	{
		// Token: 0x06011E3B RID: 73275 RVA: 0x0023A548 File Offset: 0x00238748
		public void method_0(GClass1482 reader, object userData)
		{
			this.gclass1485_0.Gclass1486_0.Deserialize<T>(reader, this.reference);
			this.onReceive(this.reference, (U)((object)userData));
		}

		// Token: 0x0400E705 RID: 59141
		public GClass1485 gclass1485_0;

		// Token: 0x0400E706 RID: 59142
		public T reference;

		// Token: 0x0400E707 RID: 59143
		public Action<T, U> onReceive;
	}

	// Token: 0x020027F0 RID: 10224
	[CompilerGenerated]
	public class Class952<T, U> where T : GInterface143
	{
		// Token: 0x06011E3D RID: 73277 RVA: 0x006766B8 File Offset: 0x006748B8
		public void method_0(GClass1482 reader, object userData)
		{
			T arg = this.packetConstructor();
			arg.Deserialize(reader);
			this.onReceive(arg, (U)((object)userData));
		}

		// Token: 0x0400E708 RID: 59144
		public Func<T> packetConstructor;

		// Token: 0x0400E709 RID: 59145
		public Action<T, U> onReceive;
	}

	// Token: 0x020027F1 RID: 10225
	[CompilerGenerated]
	public class Class953<T> where T : GInterface143
	{
		// Token: 0x06011E3F RID: 73279 RVA: 0x006766F4 File Offset: 0x006748F4
		public void method_0(GClass1482 reader, object userData)
		{
			T obj = this.packetConstructor();
			obj.Deserialize(reader);
			this.onReceive(obj);
		}

		// Token: 0x0400E70A RID: 59146
		public Func<T> packetConstructor;

		// Token: 0x0400E70B RID: 59147
		public Action<T> onReceive;
	}

	// Token: 0x020027F2 RID: 10226
	[CompilerGenerated]
	public class Class954<T, U> where T : GInterface143, new()
	{
		// Token: 0x06011E41 RID: 73281 RVA: 0x0023A591 File Offset: 0x00238791
		public void method_0(GClass1482 reader, object userData)
		{
			this.reference.Deserialize(reader);
			this.onReceive(this.reference, (U)((object)userData));
		}

		// Token: 0x0400E70C RID: 59148
		public T reference;

		// Token: 0x0400E70D RID: 59149
		public Action<T, U> onReceive;
	}

	// Token: 0x020027F3 RID: 10227
	[CompilerGenerated]
	public class Class955<T> where T : GInterface143, new()
	{
		// Token: 0x06011E43 RID: 73283 RVA: 0x0023A5C4 File Offset: 0x002387C4
		public void method_0(GClass1482 reader, object userData)
		{
			this.reference.Deserialize(reader);
			this.onReceive(this.reference);
		}

		// Token: 0x0400E70E RID: 59150
		public T reference;

		// Token: 0x0400E70F RID: 59151
		public Action<T> onReceive;
	}
}
